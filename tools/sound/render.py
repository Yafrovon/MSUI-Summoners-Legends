"""Build the private sound pack from local ElevenLabs takes (Python + NumPy).

Each prompt gets numbered 48 kHz WAVs in _work/vineyard-sfx/raw. Mix the
distinct subject of each cast over two hand-picked materials. All output
stays outside the repository. A local JSON index maps events to PCM ranges
within two playable WAVs. Runtime does no synthesis or time stretching.
"""
import argparse
import json
import sqlite3
import sys
import wave
from functools import lru_cache
from pathlib import Path

import numpy as np

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
sys.path.insert(0, str(HERE.parent))
from vineyard import mix
import ritual

FIVE = {"kind:0": "axe", "kind:4:1:Howl": "wolf", "kind:4": "rush",
        "kind:6:0": "spark", "kind:6:2:Revive": "tide"}
WORLD = ["fall", "step", "poison", "held", "boss", "select", "page", "coin",
         "equip", "forge", "summon", "victory", "defeat", "open", "rank", "foot", "crest"]
# Mono recipes for older source sets without the two custom portal recordings.
RITUAL = {
    "unseal": (1.2, [("page",0,-16,.78),("cloth",.08,-21,1.2),("bloom",.13,-20,1.1),
                     ("gem",.43,-22,1.16),("warp",.60,-19,1.3)]),
    "surge": (3., [("rumble",0,-16,.65),("veil",0,-17,.61),("gem",.14,-22,.74),
                   ("gust",.24,-18,.82),("light",.56,-20,.77),("swoop",.85,-19,.95),
                   ("gust",1.1,-19,1.2),("warp",1.21,-16,1.09),("gem",1.53,-21,1.35),
                   ("drum",2.17,-16,.85),("bloom",2.21,-20,1.3),("pulse",2.34,-19,1.0)]),
    "veil": (.6, [("veil",0,-20,1.3),("swoop",.1,-18,1.15)]),
    "breach": (1.4, [("pulse",0,-18,.9),("gem",.05,-21,.83),("warp",.19,-15,1.18),
                     ("rumble",.27,-16,1.04),("veil",.37,-19,1.36)]),
    "dawn": (2.5, [("drum",0,-14,.72),("break",.01,-19,.91),("gust",0,-16,.66),
                   ("light",0,-17,.65),("heal",.16,-16,.78),("rank",.70,-20,.84)]),
    "arrival": (1.9, [("drum",.02,-18,1.18),("gust",0,-19,1.12),("heal",.06,-18,1.08),
                      ("bloom",.09,-22,.94)]),
    "twinkle": (.37, [("coin",0,-23,1.32),("heal",0,-21,1.74)]),
}
RATE = 24000


def rows(name):
    for line in (HERE/name).read_text(encoding="utf8").splitlines():
        if line.strip() and not line.startswith("#"):
            yield line.split("|")


def catalogue():
    # Read the same registry and method keys as the art catalogue.
    import cast_catalogue
    casts = cast_catalogue.registered()[0]
    by_key = {key: (subject, mode) for key, subject, _, _, mode in casts}
    recipes = list(rows("casts.txt"))
    prompts = list(rows("foley.txt"))
    layers = {key for key, _, _ in prompts}
    keys = set(FIVE)
    for name, length, prompt, key, lead, body, subject in recipes:
        if key in keys or lead not in layers or body not in layers:
            raise ValueError("Duplicate key or missing layer on " + key)
        if key in by_key:
            if by_key[key][0] != subject:
                raise ValueError("Artwork changed for " + key)
        elif not key.startswith("boss:"):
            raise ValueError("Unknown cast " + key)
        keys.add(key)
    if not set(WORLD) <= layers:
        raise ValueError("Missing interface or environmental layers")
    if len(keys) != 712 or len({r[0] for r in recipes+prompts}) != len(recipes+prompts):
        raise ValueError("Unexpected number of unique cues")
    return by_key, recipes, prompts


def database_check(keys):
    path = ROOT / "_work/atlas/casts.sqlite"
    with sqlite3.connect(path.as_uri()+"?mode=ro", uri=True) as db:
        live = {k for k, in db.execute("select key from casts where status!='shelved'")}
        for model in (3222, 2353, 11121, 12110):
            live.update([f"boss:{model}:0", f"boss:{model}:1"])
        if live != keys:
            raise ValueError("Sound and art disagree " + str(live ^ keys))
        print("Coverage", len(keys), "unique actions,",
              db.execute("select count(*) from members").fetchone()[0], "member slots")


def pcm(path):
    with wave.open(str(path)) as f:
        if f.getframerate() != 48000 or f.getsampwidth() != 2 or f.getnchannels() != 2:
            raise ValueError("Expected 48 kHz stereo PCM " + str(path))
        raw = f.readframes(min(f.getnframes(), path.stat().st_size//4))
        a = np.frombuffer(raw, "<i2").astype(np.float32).reshape(-1, 2)
    # Rolling capture files can have an unspecified frame count in the header.
    return a


def prepare(path, rise):
    a = pcm(path).mean(axis=1)
    # Low-pass before downsampling. Use a short symmetric kernel to keep
    # hard transients in the same place.
    a = np.convolve(a-a.mean(), FILTER, mode="same")[::2].astype(np.float32)
    block = RATE//200
    n = len(a)//block
    env = np.sqrt(np.mean(a[:n*block].reshape(-1, block)**2, axis=1))
    peak = env.max()
    if peak < 6:
        raise ValueError("Silent take " + str(path))
    t = np.flatnonzero(env > peak*(.035 if rise else .16))
    a = a[max(0, t[0]-1)*block:]
    env = env[t[0]:]
    # Prefer clear attacks and an audible decay over clipped starts,
    # long silence, unbroken noise, or a much louder second event.
    onset = np.max(env[:17])/peak
    active = np.mean(env > .10*peak)
    noise = np.mean(env[-9:])/peak
    clipping = np.mean(abs(a)>32750)
    rank = ((0 if rise else .70*onset) - abs(active-(.61 if rise else .38))
            - .40*noise - 12*clipping + .06*min(1, peak/1500))
    a /= np.sqrt(np.mean(np.sort(env)[-6:]**2))
    return rank, a


def fit(src, length, rate=1.0, offset=0):
    size = max(0, min(round((len(src)-offset)/rate), length))
    return np.interp(np.arange(size)*rate+offset, np.arange(len(src)), src)


def place(dst, wavelet, time, db, rate=1., attack=.002, release=.07, offset=0):
    at = max(0, round(time*RATE))
    y = fit(wavelet, len(dst)-at, rate, int(offset*RATE))
    n = len(y)
    if n < 3:
        return
    t = np.arange(n)
    y *= np.minimum(1, np.minimum(t/(RATE*attack), (n-t-1)/(RATE*release)))
    dst[at:at+n] += y * 10**(db/20)


def finish(a):
    peak = abs(a).max()
    if not np.isfinite(peak) or peak < .01:
        raise ValueError("Empty or invalid mix")
    a = .83*np.tanh(a/.83)
    return (32767*a).astype("<i2").tobytes()


def lead_seconds(key, mode, seconds):
    if key == "boss:11121":
        return 2.05
    close = mode == "Close"
    if seconds < 1:
        return .78 if close else .72
    if seconds < 1.3:
        return .98 if close else 1.05
    return 1.2 if close else 1.6


def composite(focus, lead, accent, seconds, contact, key, mode, motion):
    # Light, quiet moves get room for their ringing tails. For attacks the
    # subject arrives first, reinforced by a shorter, lower physical accent.
    quiet = accent[0] in ("heal","bloom","light","veil","leaf","flutter")
    basic = seconds < 1
    signature = seconds > 1.3
    attack_db = -16 if quiet else -13 if basic else -10.8 if signature else -12
    y = np.zeros(round(RATE*(seconds+.10)), dtype=np.float32)
    rate, count, interval = {
        "one": (1,1,0), "low": (.735,1,0), "quick": (1.18,1,0),
        "tiny": (1.34,1,0), "long": (.84,1,0), "air": (1.08,1,0),
        "twin": (.96,2,.128), "three": (.99,3,.109),
        "rain": (1.16,5,.074), "roll": (.81,4,.143)
    }[motion]
    if motion == "tiny":
        focus = focus[:int(.46*RATE)]
        attack_db -= 2
    if motion == "air":
        attack_db -= 3
    for i in range(count):
        place(y, focus, interval*i, attack_db-i*2.7-(1.5 if count>1 else 0),
              rate*(1+.057*i), release=.17 if quiet else .11)
    if motion in ("long","air"):
        place(y, focus, .185, attack_db-9, rate*.88, attack=.052, release=.32)
    place(y, accent[1], .024 if quiet else .009, attack_db-6, .91 if signature else 1.03,
          release=.18)
    # Cross the material over the contact point. A lead made of links should
    # still rattle underneath a strike even when the subject is a blade.
    place(y, lead[1], .051, attack_db-11, .86, attack=.013, release=.15)
    # The same animation determines the wind-up time in workshop and combat.
    # Pull a short reverse swell out of this cast's own recording so that the
    # anticipation already contains the voice of the object about to land.
    yield key+":hit", finish(y)
    for speed in (1, 2, 3):
        x = np.zeros(round(RATE*contact/speed), dtype=np.float32)
        span = len(x)/RATE
        rate = .91 if signature else 1.04
        start = .04*span
        source = lead[1]
        if len(source)<RATE*span*.72:
            start = .19*span
        place(x, source, start, -21 if basic else -19, rate, min(.065,.13*span), .16*span)
        sweep = min(.53 if signature else .34, span*.58)
        clip = focus[:int(sweep*RATE)][::-1]
        place(x, clip, span-len(clip)/RATE, -21 if quiet else -19,
              attack=sweep*.6, release=.024)
        place(x, accent[1][::-1], span*.29, -27, 1.05,
              attack=span*.44, release=.04, offset=max(0,len(accent[1])/RATE-span*.71))
        if mode=="Close" and speed==1:
            place(x, footstep, .015, -26, 1.17, release=.15)
        yield key+f":rise{speed}", finish(x)


# Pre-approved sounds retain full stereo fidelity.
def originals():
    for key, name in FIVE.items():
        for speed in (1, 2, 3):
            base = mix.CONTACT[name]
            x,y = mix.render(name, speed, base/speed)
            encode = lambda a: (np.clip(a, -1, 1)*32767).astype("<i2").tobytes()
            yield key+f":rise{speed}", encode(x)
            yield key+f":hit{speed}", encode(y)
            if base == 1.6:
                yield key+f":wide{speed}", encode(mix.render(name, speed, 1.9/speed)[0])


def archive(folder, clips, wide, index):
    filename = "effects-stereo.wav" if wide else "effects.wav"
    with wave.open(str(folder/filename), "wb") as f:
        f.setparams((2 if wide else 1, 2, 48000 if wide else RATE, 0, "NONE", ""))
        offset = 44
        for key, data in clips:
            if key in index or not data:
                raise ValueError(key)
            index[key] = [offset, len(data), int(wide)]
            f.writeframesraw(data)
            offset += len(data)
    assert (folder/filename).stat().st_size == offset


def main():
    global footstep
    parser = argparse.ArgumentParser(description=__doc__)
    work = ROOT/"_work/vineyard-sfx"
    raw = work/"raw"
    parser.add_argument("--output", type=Path, default=work/"pack")
    parser.add_argument("--dedicated", action="store_true", help="Require all dedicated takes")
    parser.add_argument("--check", action="store_true", help="Check the cast catalogue only")
    args = parser.parse_args()
    by_key, recipes, layers = catalogue()
    keys = set(FIVE) | {r[3] for r in recipes}
    database_check(keys)
    if args.check:
        return
    folder = args.output
    folder.mkdir(parents=True, exist_ok=True)
    index, selected, pending = {}, {}, []
    arrangements = {name:(focus, motion, subject) for name, focus, motion, subject in rows("arrangements.txt")}
    picks = dict(rows("picks.txt"))

    @lru_cache(maxsize=300)
    def ranked(name, rise):
        choices = [p for i in range(1, 5) if (p:=raw/f"{name}-{i}.wav").is_file()]
        if not choices:
            raise FileNotFoundError(name)
        candidates = [(p.stem, *prepare(p, rise)) for p in choices]
        return sorted(candidates, key=lambda c: -c[1])

    def pick(name, rise=False, variant=0, role=""):
        candidates = ranked(name, rise)
        take, _, a = candidates[variant % len(candidates)]
        if name in picks:
            take, _, a = next(x for x in candidates if x[0]==f"{name}-{picks[name]}")
        selected[role or name+("-rise" if rise else "")] = take
        return a

    stereo_circle = all((raw / f"ritual-{name}-1.wav").exists() for name in ("rift", "undertow"))

    import battle
    new_mix = (raw/"battle-kettle-1.wav").is_file()
    if new_mix and not battle.FANFARE.is_file():
        # A missing score must never silently downgrade the whole battle bank.
        raise FileNotFoundError(battle.FANFARE)
    retained = {name:(take,key) for name,take,key in rows("retained.txt")}

    def stereo_clips():
        yield from originals()
        if stereo_circle:
            for name, data in ritual.render(raw):
                yield "event:" + name, data
        if new_mix:
            yield from battle.events()
            yield from battle.casts(recipes, retained, pick, selected, pending, arrangements, args.dedicated)

    footstep = pick("foot")
    def clips():
        for name in WORLD:
            if new_mix and name in battle.REPLACE:
                continue
            src = pick(name)
            y = np.zeros(len(src), dtype=np.float32)
            place(y,src,0,-13 if name in ("boss","fall","defeat") else -15,
                  release=min(.22,len(src)/RATE*.22))
            yield "event:"+name, finish(y)
        for name, (duration, layers) in RITUAL.items():
            if stereo_circle and name in ritual.EVENTS:
                continue
            y = np.zeros(round(duration*RATE), dtype=np.float32)
            for layer, at, level, speed in layers:
                place(y, pick(layer), at, level, speed, release=.14)
            yield "event:"+name, finish(y)
        if new_mix:
            return
        uses = {}
        for name, seconds, prompt, key, lead, accent, subject in recipes:
            source, motion = name, "one"
            if not (raw/(name+"-1.wav")).exists():
                if args.dedicated or name not in arrangements:
                    raise FileNotFoundError(name)
                source, motion, expected = arrangements[name]
                if subject != expected:
                    raise ValueError("Arrangement changed: "+name)
                pending.append([name, key, subject, seconds, prompt])
            mode = by_key.get(key, ("", "Stand"))[1]
            contact = lead_seconds(key, mode, float(seconds))
            variant = uses.get(source, 0)+1 if source != name else 0
            if variant:
                uses[source] = variant
            yield from composite(pick(source,variant=variant,role=key), (lead,pick(lead,True)), (accent,pick(accent)),
                                 float(seconds), contact, key, mode, motion)

    archive(folder, clips(), False, index)
    archive(folder, stereo_clips(), True, index)
    (folder/"effects.json").write_text(json.dumps(index, separators=(",",":")), encoding="utf8")
    (folder/"selected.json").write_text(json.dumps(selected, indent=1), encoding="utf8")
    (folder/"pending.json").write_text(json.dumps(pending, indent=1), encoding="utf8")
    print(len(pending),"arrangements using shared takes")
    print(len(index),"cues", sum(v[1] for v in index.values())//1048576,"MiB")


FILTER = np.sinc(np.arange(-16,17)*.46)*np.hanning(33)
FILTER /= FILTER.sum()
if __name__ == "__main__":
    main()
