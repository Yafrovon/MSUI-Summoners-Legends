"""Offline stereo edits for the live battle bank. Sources are private 48 kHz WAVs."""
from functools import lru_cache
import json
import sqlite3

import numpy as np

from render import ROOT, pcm, lead_seconds

RATE = 48000
WORK = ROOT / "_work/vineyard-sfx"
RAW = WORK / "raw"
FANFARE = WORK / "clear/victory/music-4s-86d6e62e00d5.wav"
REPLACE = {"fall", "poison", "held", "crest", "boss", "step", "victory", "defeat"}
EXTRA = {"triumph", "encore", "spoils", "prize", "star1", "star2", "star3",
         "finish1", "finish2", "finish3"}


def frame(t):
    return round(RATE*t)


def track(t):
    return np.zeros((frame(t), 2), np.float32)


def envelope(x):
    # Channel power in 4 ms blocks. Don't lose wide stereo transients to cancellation.
    n = frame(.004)
    return np.sqrt(np.mean(x[:len(x)//n*n].reshape(-1, n*2)**2, axis=1))


@lru_cache(maxsize=192)
def source(take):
    a = pcm(RAW/(take+".wav"))
    a -= a.mean(axis=0)
    env = envelope(a)
    if env.max() < 6:
        raise ValueError("Silent source "+take)
    # Keep the leading edge of the loud event, including its first few ms of air.
    start = np.argmax(env > .32*env.max())
    while start and env[start-1] > .065*env.max():
        start -= 1
    a = a[max(0, start-1)*frame(.004):]
    return a / np.sqrt(np.mean(np.sort(env)[-8:]**2))


def layer(out, take, at, db, rate=1., pan=0., attack=.001, fade=.09, span=None):
    """Fit only this gesture. Preserve the following gesture's independent timing."""
    src = source(take) if isinstance(take, str) else take
    pos = frame(at)
    n = min(len(out)-pos, int((len(src)-1)/rate), frame(span) if span else len(out))
    if n < 4:
        return
    if rate == 1:
        y = src[:n].copy()
    else:
        t = np.arange(n, dtype=np.float32)*rate
        i = t.astype(np.int32)
        f = (t-i).astype(np.float32)
        y = src[i]*(1-f[:, None])+src[i+1]*f[:, None]
    y *= np.array([1-pan, 1+pan], np.float32) * 10**(db/20)
    up, down = min(n, frame(attack)), min(n, frame(fade))
    y[:up] *= np.linspace(0, 1, up, dtype=np.float32)[:, None]
    y[-down:] *= np.linspace(1, 0, down, dtype=np.float32)[:, None]
    out[pos:pos+n] += y


def master(x, target, contact=False):
    # Short reflections off opposite walls. No allpass widening, so small mono
    # speakers retain the direct sound. Measure before limiting sharp edges.
    for ms, gain in ((.027, .14), (.049, .085), (.085, .055)):
        i = frame(ms)
        x[i:] += x[:-i, ::-1]*gain
    edge = frame(.024)
    x[-edge:] *= np.linspace(1, 0, edge, dtype=np.float32)[:, None]
    env = envelope(x)
    rms = np.sqrt(np.convolve(env**2, np.ones(25)/25, mode="valid"))
    level = max(rms[0], .72*rms.max()) if contact else rms.max()
    if not np.isfinite(level) or level < .0001:
        raise ValueError("Empty battle gesture")
    x *= 10**(target/20)/level
    return (32767*.81*np.tanh(x/.81)).astype("<i2").tobytes()


# Two preparatory sounds, the last sweep, the core, and the material left
# behind. The last values are seconds from contact at 1x and relative level.
# Leave space between the strike and the material responding to it.
STAGE = {
    "blade": ("mail", "battle-draw", "axe-swing", "battle-rivet", "mail", .172, -3),
    "wood": ("vine", "battle-socket", "gust", "battle-socket", "battle-splinter", .142, -2),
    "stone": ("rumble", "grit", "gust", "battle-breach", "rumble", .224, -3),
    "body": ("hide", "foot", "axe-swing", "battle-punch", "rush-hit", .104, -5),
    "fang": ("sniff", "claw", "axe-swing", "battle-bite", "battle-splinter", .104, -3),
    "storm": ("storm", "spark-cast", "battle-pressure", "battle-discharge", "spark-hit", .184, -3),
    "flame": ("ember", "fire", "gust", "battle-brand", "ember", .246, -3),
    "ice": ("frost", "gem", "gust", "battle-cold", "frost", .188, -2),
    "water": ("tide-rise", "tide-splash", "gust", "battle-surge", "tide", .215, -4),
    "dark": ("veil", "pulse", "battle-pressure", "battle-curse", "veil", .245, -4),
    "ward": ("mail", "battle-standard", "gust", "battle-seal", "chain", .155, -4),
    "life": ("veil", "pulse", "wings", "pulse", "bloom", .245, -9),
    "grove": ("leaf", "vine", "wings", "vine", "flutter", .168, -5),
    "beast": ("sniff", "hide", "wings", "foot", "sniff", .217, -5),
    "herd": ("hoof", "rumble", "gust", "foot", "hoof", .122, -4),
    "breeze": ("flutter", "cloth", "wings", "wings", "flutter", .198, -6),
    "spring": ("tide-rise", "veil", "wings", "pulse", "splash", .192, -9),
    "halo": ("veil", "flutter", "gust", "pulse", "light", .161, -10),
    "wind": ("wings", "flutter", "gust", "gust", "wings", .145, -4),
    "arcane": ("gem", "spark-cast", "battle-pressure", "spark-hit", "gem", .188, -5),
}
# Particular scenes that need an extra physical action distinct from their dry take.
# A, B are positions in the wind-up. C, D are offsets from the blow in seconds.
# The final sound is a consequence (debris, ripples, a ratchet releasing).
SCENES = {
    "kind:0:0": ("blade", ("mail-2", .07, -3, .82), ("axe-swing-3", .62, 0, .87),
                 ("axe-strike-3", 0, 0, .88), ("battle-splinter-1", .163, -4, .86)),
    "basic:Fang": ("fang", ("rush-snarl-4", .02, 0, 1.13), ("rush-charge-1", .13, -5, 1.29),
                   ("rush-hit-4", .005, 0, .79), ("battle-bite-1", .098, -2, .83)),
    "rule:Rally": ("ward", ("cloth-1", .03, -2, .74), ("battle-standard-2", .36, 1, 1.11),
                   ("battle-kettle-2", .009, 1, .81), ("battle-muster-1", .115, -5, 1.06)),
    "kind:22:2:Execute": ("blade", ("chain-1", .03, 0, .81), ("battle-draw-1", .48, -2, .72),
                         ("axe-strike-4", .012, 1, .74), ("battle-splinter-1", .175, -2, .78)),
    "kind:6:1:Mend": ("life", ("tide-rise-3", .01, -2, 1.15), ("tide-release-2", .43, -3, .72),
                      ("tide-release-4", .005, -3, .59), ("tide-rise-3", .196, -8, 1.13)),
    "kind:55:1:Roar": ("herd", ("veil-2", .06, -4, .92), ("rush-charge-2", .28, 0, .83),
                         ("battle-kettle-2", 0, -2, .87), ("hoof-3", .142, -2, .82)),
    "kind:51:1:Rally": ("grove", ("cloth-2", .03, -1, 1.09), ("gust-4", .37, -3, .89),
                          ("battle-medal-1", 0, -3, 1.21), ("battle-laurel-2", .18, -3, .94)),
    "kind:69:1:Mend": ("halo", ("veil-1", .02, -3, .91), ("flutter-3", .31, -4, 1.28),
                       ("tide-release-3", 0, -3, .86), ("bloom-1", .192, -6, 1.18)),
    "kind:84:2:Execute": ("wind", ("wings-2", .02, -3, .76), ("flutter-2", .36, -3, 1.15),
                           ("battle-punch-1", 0, 1, .85), ("battle-draw-2", .141, -3, .8)),
    "kind:6": ("water", ("tide-rise-3", .02, -3, .73), ("tide-release-4", .38, 0, .54),
               ("tide-splash-4", .045, -4, .81), ("tide-release-2", .245, -2, .63)),
    "kind:4:2:Ambush": ("ice", ("rush-snarl-3", .04, 0, .82), ("rush-charge-2", .38, -3, 1.16),
                         ("rush-hit-1", .008, 0, .92), ("wolf-answer-4", .206, -4, 1.08)),
    "kind:0:2:Execute": ("blade", ("gear-4", .02, -6, .8), ("axe-raise-2", .19, -2, 1.14),
                          ("battle-punch-2", 0, 0, .71), ("battle-laurel-1", .19, -3, .81)),
    "kind:0:2:Bastion": ("stone", ("grit-1", .04, -6, .74), ("battle-standard-2", .44, -3, .91),
                          ("battle-seal-2", .01, 0, .75), ("battle-seal-1", .274, -1, .87)),
    "kind:0:3": ("ward", ("chain-1", .08, -2, .88), ("battle-draw-1", .45, -3, .74),
                 ("battle-kettle-2", .015, 0, .76), ("battle-seal-2", .16, -1, .94)),
    "boss:2353": ("dark", ("rush-snarl-4", .03, 0, .69), ("wolf-answer-4", .33, 0, .83),
                   ("battle-discharge-1", .004, 0, .75), ("wolf-answer-1", .192, -1, .78)),
    "boss:3222": ("dark", ("battle-grave-2", .03, -4, .88), ("veil-3", .28, -1, .7),
                   ("battle-surge-1", .01, 0, .83), ("battle-grace-2", .218, -6, .55)),
    "boss:12110": ("flame", ("chain-1", .02, 0, .65), ("fire-1", .29, 0, .75),
                    ("battle-seal-1", 0, 0, .68), ("chain-3", .224, -2, .73)),
    "boss:11121": ("stone", ("fire-1", .04, -1, .66), ("battle-discharge-1", .43, -3, .77),
                    ("battle-brand-1", .01, 0, .9), ("axe-fault-3", .274, 0, .77)),
}


def material(key, lead, accent, friendly, subject):
    if key in SCENES:
        return SCENES[key][0]
    words = set(subject.lower().replace("-", " ").split())
    for name, match in (
        ("blade", "cutlass dagger sword sabres knife guillotine sickle blade spear"),
        ("ice", "ice snow glacier icicle rime hail frost"),
        ("flame", "fire flame magma ember volcanic lava burning searing"),
        ("ward", "shield rampart banner standard armour"),
        ("water", "reef water pool spray tidal wave surf rain"),
        ("stone", "stone slate shale granite boulder crater earth rock"),
        ("storm", "lightning thunder storm"),
        ("arcane", "crystal stars comet star prism gem"),
        ("wood", "twig thorns bark beam stockade trunk branch bow")):
        if words.intersection(match.split()):
            return name
    if friendly:
        if accent in ("ward", "crest", "mail", "held"):
            return "ward"
        if words & {"hoof", "herd", "stampede", "gallop"} or "hoof" in (accent, lead):
            return "herd"
        if lead in ("leaf", "vine") or words & {"sproutlings", "seedlings", "tree", "bud", "canopy"}:
            return "grove"
        if lead in ("tide", "splash") or accent == "splash":
            return "spring"
        if lead in ("wings", "flutter", "gust") or accent in ("flutter", "wings"):
            return "breeze"
        if lead in ("sniff", "hide", "bone") or key.endswith((":Roar", ":Howl", ":Embolden")):
            return "beast"
        if lead in ("light", "veil", "gem", "swoop"):
            return "halo"
        return "life"
    for family, names in (
        ("ice", {"frost"}), ("flame", {"ember", "fire"}), ("storm", {"storm"}),
        ("water", {"splash", "tide"}), ("dark", {"curse", "veil", "venom", "poison", "warp"}),
        ("stone", {"rock", "grit", "rumble"}), ("fang", {"sniff", "claw", "bone", "chitin"}),
        ("blade", {"steel", "mail", "edge", "gear", "chain", "forge"}),
        ("wood", {"vine", "bow", "leaf", "break"}), ("ward", {"ward", "crest"}),
        ("wind", {"gust", "wings", "flutter"}), ("arcane", {"gem", "light", "bloom"})):
        if lead in names or accent in names:
            return family
    return "body"


@lru_cache(maxsize=24)
def weight_pulse(pitch, large):
    # A non-musical shock with a fast downward pitch bend. A little drive keeps
    # the initial knock audible above the low end on small speakers.
    t = np.arange(frame(.36 if large else .225), dtype=np.float32)/RATE
    phase = (pitch*t+3.7*(1-np.exp(-39*t)))*2*np.pi
    decay = np.exp(-t*(13 if large else 21))
    knock = np.tanh(1.6*(np.sin(phase)+.29*np.sin(phase*2.07))*decay)
    return np.stack([knock, knock], axis=1)


@lru_cache(maxsize=96)
def direct(take):
    """Let a soft pickup belong to the windup. Land the body on the HP event."""
    audio = source(take)
    power = envelope(audio)
    first = np.argmax(power > power.max()*.42)
    return audio[max(0, first-2)*frame(.004):]


def edit(row, take, mode, slot, weight):
    code, _, _, key, lead, accent, subject = row
    seed = int(code[1:])
    firm = weight > 0
    heavy = slot >= 2
    boss = key.startswith("boss:")
    close = mode == "Close" and not boss
    contact = lead_seconds(key, mode, (.85, 1.05, 1.45)[min(slot, 2)])
    family = material(key, lead, accent, not firm, subject)
    grip, build, motion, body, release, after, release_db = STAGE[family]
    scene = SCENES.get(key)

    def fx(name, offset=0):
        return f"{name}-{1+(seed+offset)%(2 if name.startswith('battle-') else 4)}"

    colour = .9+.033*(seed % 7)
    depth = (.84 if heavy else .96)*colour
    side = .24 if seed % 2 else -.24
    metallic = family in {"ward", "blade"}
    for speed in (1, 2, 3):
        length = (.81, 1.08, 1.48)[min(slot, 2)]*(.19+.81/speed)
        y = track(length)
        # Pair a close, dry edge with a deeper body. If the named take is a slow
        # texture, this keeps the contact from moving late.
        diffuse = family in {"wind", "breeze"} and (lead == "gust" or accent == "wings")
        layer(y, direct(take), 0, -1 if diffuse else 0, fade=.19,
              span=.54 if diffuse else None)
        layer(y, direct(fx(body)), .004, -4.5 if firm else -6.5, depth, fade=.22)
        if firm or metallic:
            layer(y, weight_pulse((48 if heavy else 67)+seed%11, heavy), .009,
                  -2 if firm else -6, fade=.07)
        elif not firm:
            layer(y, weight_pulse(90+seed%9, False), .008, -8, fade=.075)
        if scene:
            for j, (sound, at, db, pitch) in enumerate(scene[3:]):
                layer(y, sound, at/speed, db, pitch, -side if j else 0, fade=.19)
        if key == "kind:6:1:Mend":
            layer(y, take, .171/speed, -3.3, 1.29, -.23)
            layer(y, take, .316/speed, -7, 1.52, .32)
        # Brief recoil, then a distinctly different sound that travels away.
        delay = after*(1 if heavy else .77)/speed
        if accent != body:
            soft = accent in {"swoop", "brass", "crest", "heal", "warp", "light"}
            layer(y, fx(accent, 1), .048/speed, -13 if soft else -6, colour, side,
                  fade=.14, span=.49 if soft else .72)
        layer(y, fx(release, 2), delay, release_db-(3 if scene else 0),
              .86*colour, side, .005, .21)
        if heavy or boss:
            # A pressure wave and fragments are different from another hit.
            wake = "gust" if firm else "tide-release" if family=="water" else "veil"
            layer(y, fx(wake, 1), delay*.43, -5.3, .68, -side, .085/speed, .28)
            layer(y, fx(release, 3), delay*1.78, release_db-5.2, 1.19*colour, -side, .028, .29)
        elif not scene:
            layer(y, take, .148/speed, -10, .75, -side, .042, .18)
        if not firm and family in {"life", "spring", "halo", "grove"}:
            layer(y, direct(take), .214/speed, -7, 1.27, -side, .017, .26)
        level = (-15.8 if slot == 0 else -15 if slot == 1 else -14) if firm else -17.1
        yield key+(":hit" if speed == 1 else f":hit{speed}"), master(y, level, True)

        for wide in range(1+int(heavy)):
            span = (contact+.3*wide)/speed
            x = track(span)
            # Separate grip or breath, tension in the middle, then a stroke that
            # grows in speed and crosses the stereo field into a short gap.
            if scene:
                for j, (sound, at, db, pitch) in enumerate(scene[1:3]):
                    layer(x, sound, at*span, db, pitch, side if j else -side,
                          .018, span*.14, span*(.94-at))
            else:
                layer(x, fx(grip, 2), span*.035, -3, .82*colour, -side, .01, span*.16, span*.56)
                layer(x, fx(build, 1), span*(.34 if heavy else .24), -4,
                      .92*colour, side, span*.045, span*.12, span*.52)
            if lead not in {grip, build, "swoop"}:
                layer(x, fx(lead), .11*span, -6, colour, -side, .016, span*.16, span*.57)
            if close:
                layer(x, fx("foot"), .10*span, -6, 1.03, side, span=span*.4)
            if heavy:
                layer(x, fx("gust" if firm else "veil"), .14*span, -4, .58, .03,
                      span*.19, span*.21, span*.67)
            sweep = min(.52 if heavy else .31, span*.55)
            clip = source(take)[:frame(sweep)][::-1]
            layer(x, clip, span-sweep-.018, -4, 1., -side, .51*sweep, .024, sweep)
            move = min(.42 if heavy else .26, .49*span)
            # Two passes in different registers, neither a pitched-up impact.
            layer(x, fx(motion, 1), span-move-.017, -1, depth, side,
                  move*.09, move*.16, move)
            whip = "axe-swing-2" if firm else "gust-4"
            layer(x, whip, span-move*.69-.018, -2 if firm else -5, 1.12*colour, -side,
                  move*.04, .023, move*.69)
            part = "wide" if wide else "rise"
            yield f"{key}:{part}{speed}", master(x, level-(3.1 if heavy else 4.5))


def casts(recipes, retained, select, selected, pending, arrangements, dedicated):
    with sqlite3.connect((ROOT/"_work/atlas/casts.sqlite").as_uri()+"?mode=ro", uri=True) as db:
        # Some common rules have no slot in casts. Their active members do.
        timing = {key: (mode, slot, weight) for key, mode, slot, weight in db.execute("""
            select distinct c.key, c.staging, coalesce(m.slot,c.slot), c.weight
            from casts c left join members m on c.key=m.cast_key where c.status!='shelved'""")}
    for row in recipes:
        name, seconds, prompt, key, _, _, subject = row
        if (RAW/(name+"-1.wav")).is_file():
            if (RAW/(name+"-2.wav")).is_file():
                select(name, role=key)
            else:
                selected[key] = name+"-1"
        elif name in retained and retained[name][1] == key and (RAW/(retained[name][0]+".wav")).is_file():
            selected[key] = retained[name][0]
        else:
            if dedicated or name not in arrangements or arrangements[name][2] != subject:
                raise FileNotFoundError(name)
            select(arrangements[name][0], role=key)
            pending.append([name, key, subject, seconds, prompt])
        if key not in timing and key.startswith("boss:"):
            timing[key] = ("Stand", int(key.split(":")[-1]), .14)
        yield from edit(row, selected[key], *timing[key])


def events():
    # The final fall bridges the existing hold into the title, at each speed.
    for speed in (1, 2, 3):
        t = 1.06/speed
        x = track(t+.19)
        layer(x, "fall-2", 0, -1, .9, span=t)
        layer(x, "battle-punch-1", .012, 0, .8)
        layer(x, "battle-breach-2", .04/speed, -5, .95)
        layer(x, "battle-standard-2", t*.42, -3, .97, -.16, .02, .12)
        clip = source("battle-kettle-2")[:frame(t*.57)][::-1]
        layer(x, clip, t-len(clip)/RATE-.02, -4, attack=t*.27, fade=.017)
        yield f"event:finish{speed}", master(x, -16.3, True)

    # Weight underneath the title. Keep the fabric transient short enough for
    # the first brass phrase to speak. The party answers only on a first clear.
    for short in (False, True):
        x = track(.81 if short else 1.89)
        layer(x, "battle-standard-2", 0, -5, 1.26, -.11, .007, .16, .48)
        layer(x, "battle-kettle-2", .012, 0, 1.04 if short else .88)
        if not short:
            layer(x, "battle-muster-1", .24, -9, 1.02, .09, .15, .57)
            layer(x, "battle-kettle-1", 1.27, -4, .86, fade=.26)
        yield "event:"+("encore" if short else "victory"), master(x, -19 if short else -17)

    # The orchestral recording already has its own dynamics and room sound.
    # Retain the natural decay and allow headroom for the separately timed UI.
    music = pcm(FANFARE)
    peak = np.max(np.abs(music))
    if len(music) != frame(4.) or peak < 6:
        raise ValueError("Expected the complete four-second victory theme")
    music *= (32767*.70)/peak
    music[-frame(.035):] *= np.linspace(1, 0, frame(.035))[:, None]
    yield "event:triumph", music.astype("<i2").tobytes()

    # The player may earn fewer than three stars. Each seats independently
    # with the same low, dry sound. No pitched ladder competing with the tune.
    for i in range(3):
        x = track(.17)
        pan = (i-1)*.17
        layer(x, "cloth-3", 0, -2, 1.35, pan, .008, .065)
        layer(x, "hide-3", .009, -6, .78, pan, .002, .08, .123)
        yield f"event:star{i+1}", master(x, -26, True)
    effects = {
        "spoils": (.42, -25, [("page-1", 0, -3, .96), ("cloth-2", .036, -1, 1.13)]),
        "prize": (.75, -23, [("open-1", 0, -7, .84), ("cloth-2", .025, -3, 1.22),
                              ("battle-kettle-1", .045, -4, 1.08)]),
        "defeat": (2.8, -16, [("battle-kettle-1", 0, -1, .72), ("battle-grave-2", .016, 0, .86),
                               ("chain-1", .12, -7, .81), ("battle-seal-1", .41, -6, .63),
                               ("gust-2", .45, -9, .67)]),
        "fall": (.84, -17, [("fall-2", 0, 0, .92), ("battle-punch-2", .012, -2, .82),
                              ("mail-2", .086, -5, .81)]),
        "held": (.55, -17, [("chain-2", 0, 0, 1.1), ("held-2", .025, -2, .9)]),
        "poison": (.6, -17, [("venom-3", 0, 0, .93), ("poison-1", .02, -2, 1.05),
                              ("battle-curse-1", .04, -5, 1.13)]),
        "crest": (1.04, -15, [("battle-standard-1", 0, -2, 1.1), ("battle-kettle-1", .07, 0, 1.1),
                                ("battle-draw-1", .14, -3, .92)]),
        "boss": (2., -16, [("battle-breach-1", 0, -1, .85), ("boss-1", .08, 0, .94),
                             ("battle-grave-1", .23, -5, .67), ("rumble-1", .18, -4, .91)]),
        "step": (1.87, -17, [("step-1", 0, 0, .93), ("step-2", .13, -3, 1.12),
                               ("mail-3", .17, -7, .94), ("cloth-2", .48, -6, .87)]),
    }
    for name, (duration, db, parts) in effects.items():
        x = track(duration)
        for i, (take, at, gain, pitch) in enumerate(parts):
            layer(x, take, at, gain, pitch, (0., -.10, .13, -.18, .08)[i], fade=.18)
        yield "event:"+name, master(x, db)
