"""Offline Godot preview mixes. Reads local stereo PCM takes. No network access."""
from functools import lru_cache
from pathlib import Path
import wave

import numpy as np

ROOT = Path(__file__).resolve().parents[2]
WORK = ROOT / "_work/vineyard-sfx"
PACK = ROOT / "builds/vineyard/SpellAudio"
RATE = 48000
CONTACT = {"axe": 1.60, "wolf": 1.05, "spark": .72, "tide": 1.60, "rush": 1.60}


def write(path, audio):
    with wave.open(str(path), "wb") as f:
        f.setparams((2, 2, RATE, 0, "NONE", ""))
        f.writeframes((np.clip(audio, -1, 1) * 32767).astype("<i2").tobytes())


@lru_cache(None)
def take(key):
    with wave.open(str(WORK / "raw" / (key + ".wav"))) as f:
        assert (f.getnchannels(), f.getframerate(), f.getsampwidth()) == (2, RATE, 2)
        # A piped WAV can advertise a 4 GiB data chunk. Read only this file.
        raw = f.readframes(min(f.getnframes(), (WORK / "raw" / (key + ".wav")).stat().st_size//4))
        a = np.frombuffer(raw, "<i2").reshape(-1, 2).astype(float)
    a -= a.mean(axis=0)
    # Match short-term power so a distant call and close strike can be placed
    # by ear without depending on the generator's arbitrary output levels.
    rms = np.sqrt((a[:len(a)//960*960].reshape(-1, 1920)**2).mean(axis=1))
    return a / max(rms.max(), 1)


class Mix:
    def __init__(self, seconds):
        self.audio = np.zeros((round(seconds*RATE), 2))

    def add(self, key, start, db, *, rate=1, offset=0, span=None, pan=0,
            attack=.004, fade=.055, reverse=False):
        a = take(key)
        if reverse:
            a = a[::-1]
        # Starting partway through a take lets a heavy swing still end at
        # contact at 3x. Never pitch the whole cue up by the battle speed.
        length = (len(a)/RATE-offset)/rate
        if span is not None:
            length = min(length, span)
        lo = max(0, round(start*RATE))
        hi = min(len(self.audio), round((start+length)*RATE))
        if hi <= lo:
            return
        t = np.arange(lo, hi)/RATE-start
        pos = (offset+t*rate)*RATE
        idx = np.clip(pos.astype(int), 0, len(a)-2)
        frac = np.clip(pos-idx, 0, 1)[:, None]
        y = a[idx]*(1-frac)+a[idx+1]*frac
        envelope = np.minimum((t-max(0, -start))/attack, ((hi-lo)/RATE-(t-t[0]))/fade)
        y *= np.clip(envelope, 0, 1)[:, None] * 10**(db/20)
        self.audio[lo:hi] += y * np.sqrt([1-pan, 1+pan])

    def finish(self):
        # Short, low reflections give mono takes a shared outdoor space.
        a = self.audio
        y = a.copy()
        for dt, gain in [(.041, .095), (.069, .076), (.108, .051), (.158, .032)]:
            for ch in range(2):
                n = round((dt+(.009 if ch else 0))*RATE)
                y[n:, ch] += a[:-n, 1-ch]*gain
        y[-1920:] *= np.linspace(1, 0, 1920)[:, None]
        return .87*np.tanh(y/.87)


def render(spell, speed, lead):
    # Overlap continuous sounds with the hit. Impulsive sounds always start
    # on Godot's contact event, even when the animation is a frame late.
    x = Mix(lead+.64/speed)
    y = Mix(1.85/speed**.52)
    pre, hit = x.add, y.add
    if spell == "axe":
        pre("axe-raise-3", 0, -24, rate=.43, offset=.21 if speed==1 else .43,
            span=lead, attack=lead*.36, fade=lead*.35)
        pre("axe-fault-4", lead*.05, -19, rate=.73, offset=.34,
            reverse=True, span=lead*.84, attack=.18, fade=.09)
        pre("axe-fault-3", lead*.15, -20, rate=.51, pan=-.16, span=lead*.72)
        pre("axe-strike-4", lead*.31, -19, rate=.65, offset=.105)
        pre("axe-raise-2", lead*.25, -27, rate=.79, offset=.14, pan=.42, span=lead*.56)
        pre("axe-swing-3", lead-.38, -14, rate=.72, pan=-.12, span=.42)
        pre("axe-swing-2", lead-.275, -13, rate=1.03, span=.30, fade=.023)
        hit("axe-strike-4", 0, -11, offset=.105, attack=.001)
        hit("axe-strike-3", 0, -12, offset=.109, rate=.71, attack=.001)
        hit("axe-fault-2", .20/speed, -11, rate=.86, attack=.0005)
        hit("axe-fault-1", .23/speed, -19, rate=.94, pan=.32)
    elif spell == "wolf":
        pre("rush-snarl-4", 0, -26, offset=.12, span=.49/speed, fade=.17)
        pre("wolf-call-2", .055/speed, -16, rate=.88, pan=-.13, fade=.39/speed,
            offset=0 if speed==1 else .08, attack=.035)
        hit("wolf-answer-1", 0, -21, pan=.37, attack=.06, fade=.33)
        hit("wolf-answer-4", .071, -25, rate=.89, pan=-.45, attack=.125, fade=.34)
        hit("axe-swing-3", 0, -23, rate=.66, offset=.04)
    elif spell == "spark":
        pre("tide-rise-3", 0, -24, offset=.42, span=lead, attack=.035)
        pre("spark-cast-2", 0, -22, offset=max(0, .61-lead), span=lead,
            rate=.91, attack=.07, fade=.045, pan=-.16)
        pre("axe-swing-2", lead-.236, -23, rate=1.19, span=.25, fade=.023)
        hit("spark-hit-3", 0, -14, rate=1.08, offset=.019, attack=.001)
        hit("spark-hit-4", .018, -17, rate=.87, offset=.01, pan=.21)
        hit("spark-cast-1", .025, -25, rate=.83)
    elif spell == "tide":
        pre("tide-rise-3", 0, -24, offset=.17, span=lead*.68, attack=.13, fade=.32)
        pre("tide-release-2", lead*.47, -23, offset=.022, rate=.42, attack=.04, fade=.33)
        pre("tide-release-4", lead*.54, -27, rate=.63, attack=.06, pan=.32, fade=.34)
        pre("tide-release-2", 0, -21, rate=.61, offset=1.72-lead*.61, span=lead,
            reverse=True, attack=lead*.65)
        pre("tide-splash-3", lead*.38, -26, rate=.76, span=lead*.68, attack=lead*.43)
        hit("tide-release-2", 0, -18, rate=.59, offset=.026, fade=.32)
        hit("tide-release-2", .11/speed, -25, rate=.882, pan=.34, attack=.035)
        hit("tide-rise-2", .01, -30, rate=1.08, offset=.09, fade=.46, pan=-.18)
        hit("tide-release-3", .037, -25, rate=.395, attack=.045, fade=.43, pan=-.23)
        hit("tide-splash-4", .015, -25, span=1.02/speed**.5, fade=.46)
    elif spell == "rush":
        pre("rush-snarl-4", 0, -15, rate=.94, offset=max(0,1.53-lead*.94),
            span=lead+.22, pan=-.1, attack=.075, fade=.21)
        pre("rush-charge-2", lead-1.4, -12, offset=.08, attack=lead*.19, span=1.38)
        pre("rush-charge-1", lead-1.59, -16, rate=.96, offset=.05, span=1.55, pan=.18)
        pre("axe-swing-3", lead-.31, -17, rate=.75, span=.36)
        hit("rush-hit-1", 0, -10, offset=.153, rate=.84, attack=.001)
        hit("rush-hit-4", .07/speed, -15, offset=.149, pan=.27)
        hit("rush-snarl-3", 0, -19, offset=.5, rate=.89, fade=.28)
    return x.finish(), y.finish()


if __name__ == "__main__":
    PACK.mkdir(parents=True, exist_ok=True)
    for spell, base in CONTACT.items():
        for speed in (1, 2, 3):
            rise, impact = render(spell, speed, base/speed)
            write(PACK / f"{spell}-{speed}-hit.wav", impact)
            write(PACK / f"{spell}-{speed}-rise.wav", rise)
            if base == 1.6:
                base_lead = 1.9
                rise, _ = render(spell, speed, base_lead/speed)
                write(PACK / f"{spell}-{speed}-wide.wav", rise)
            else:
                base_lead = base
            if speed == 1:
                t = round(base_lead*RATE)
                mix = np.zeros((t+len(impact), 2))
                mix[:len(rise)] += rise
                mix[t:] += impact
                print(spell, "peak dBFS", round(20*np.log10(abs(mix).max()), 2))
                write(WORK / "raw" / f"{spell}.wav", mix)
