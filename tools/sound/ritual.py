"""Render the summoning circle offline. Times are in seconds, gains in dBFS."""
import wave
from functools import lru_cache

import numpy as np

RATE = 48000
EVENTS = ("unseal", "surge", "veil", "breach", "arrival", "dawn", "star", "star-final")


def index(seconds):
    return round(seconds * RATE)


def filt(y, lo, hi):
    hz = np.fft.rfftfreq(len(y), 1 / RATE)
    rolloff = np.sqrt((1 + (hz / hi)**8) * (1 + (lo / (hz + .001))**8))
    return np.fft.irfft(np.fft.rfft(y, axis=0) / rolloff[:, None], n=len(y), axis=0)


def render(raw):
    """Build short, independently triggered stereo voices from the same local bank as casts."""
    def blank(seconds):
        return np.zeros((index(seconds), 2))

    def encode(y):
        # Keep the contrast between the parchment, spiral and burst across file boundaries.
        return (.89 * np.tanh(y / .89) * 32767).astype("<i2").tobytes()

    @lru_cache(None)
    def take(key, lo, hi):
        with wave.open(str(raw / (key + ".wav")), "rb") as source:
            if (source.getnchannels(), source.getsampwidth(), source.getframerate()) != (2, 2, RATE):
                raise ValueError("Expected 48 kHz stereo PCM for " + key)
            y = np.frombuffer(source.readframes(source.getnframes()), "<i2")
        return filt(y.reshape(-1, 2) / 32768., lo, hi)

    def add(at, y):
        start = index(at)
        count = min(len(y), len(mix) - start)
        if count > 0:
            mix[start:start + count] += y[:count]

    def cue(key, at, duration, gain, speed=1, pan=0, lo=65, hi=11000, offset=0,
            attack=.004, release=.08, reverse=False):
        source = take(key, lo, hi)
        if reverse:
            source = source[::-1]
        positions = np.arange(index(offset), len(source) - 1, speed)[:index(duration)]
        if len(positions) < 10:
            raise ValueError("Empty summoning layer " + key)
        samples = np.arange(len(source))
        y = np.column_stack([np.interp(positions, samples, channel) for channel in source.T])
        t = np.arange(len(y)) / RATE
        y *= np.minimum(1, np.minimum(t / attack, (t[-1] - t) / release))[:, None]
        # Match the loudest 60 ms of each layer without flattening the initial strike.
        window = min(len(y), index(.06))
        power = (y[:len(y) // window * window].reshape(-1, 2 * window)**2).mean(1)
        y *= 10**(gain / 20) / np.sqrt(power.max() + 1e-10)
        p = np.linspace(*pan, len(y)) if isinstance(pan, tuple) else np.full(len(y), pan)
        add(at, y * np.sqrt(np.column_stack([1 - p, 1 + p])))

    def parchment():
        # Paper stretched between the rods, then one light snap at full extension.
        cue("page-1", .014, .49, -22, .95, -.12, 145, 11400, .116, .012, .12)
        cue("leaf-1", .05, .49, -29, .78, (-.24, .24), 430, 8800, .03, .05, .14)
        cue("cloth-2", .19, .415, -29, 1.29, .1, 175, 4200, .024, .04, .09)
        cue("page-4", .195, .475, -30, 1.18, .13, 90, 9300, .01, .07, .074)
        # The moving burn edge takes over where the paper stops.
        cue("fire-1", .637, .565, -31, 1.38, 0, 280, 9100, .141, .074, .099)
        cue("spark-cast-2", .646, .55, -35, 1.16, (.27, -.21), 730, 12000, .147, .09, .093)
        cue("leaf-4", .692, .428, -32, 1.38, -.2, 1270, 11900, .11, .026, .115)
        cue("storm-2", .89, .304, -36, 1.1, .13, 350, 8700, .4, .12, .049)

    def room(seconds, level):
        # A short diffuse stone room connects the highlights with the moving air.
        n = index(seconds)
        rng = np.random.default_rng(511)
        t = np.arange(n) / RATE
        ir = rng.normal(size=(n, 2)) * (np.minimum(1, t / .033) * np.exp(-5.7*t/seconds))[:, None]
        ir[:index(.013)] = 0
        ir /= np.sqrt((ir**2).sum(axis=0))
        length = 1 << (len(mix) + n - 1).bit_length()
        wet = np.fft.rfft(filt(mix, 250, 8000), n=length, axis=0) * np.fft.rfft(ir, n=length, axis=0)
        mix[:] += level * np.fft.irfft(wet, n=length, axis=0)[:len(mix)]
        tail = index(min(.14, seconds*.18))
        mix[-tail:] *= np.linspace(1, 0, tail)[:, None]

    def radiance(at, duration, base, peak, motion, seed):
        # Several bands of resonating air turn past the listener. Each swells
        # slightly out of phase so the source moves even when the camera stops.
        t = np.arange(index(duration)) / RATE
        u = t / duration
        rng = np.random.default_rng(seed)
        y = np.zeros((len(t), 2))
        grid = np.arange(0, duration + .02, .02)
        for band, ratio in enumerate([1, 1.5, 2, 3, 4, 6, 8]):
            phase = rng.uniform(0, 2*np.pi)
            turn = phase + u*motion
            drift = .032*np.sin(turn) + .019*np.sin(2.6*turn)
            hz = base*ratio*(1 + drift)
            for side in range(4):
                # Slight independent pitch flutter disperses the upper partials.
                jitter = np.interp(t, grid, rng.normal(0, .016, len(grid)))
                phase = np.cumsum(hz * (1 + jitter + (side-1.5)*.007)) * 2*np.pi/RATE
                pan = .56*np.sin(turn + side)
                body = np.sin(phase + rng.uniform(0, 6.28)) * (.63+.37*np.cos(turn + side*.42))
                y += body[:, None] * np.sqrt(np.column_stack([1-pan, 1+pan])) / (1 + .34*band)
        envelope = np.interp(u, [0, .12, .54, .84, 1], [0, .72, .56, 1, 0])
        add(at, y * envelope[:, None] * (10**(peak/20) / np.sqrt(np.mean(y*y))))

    def vortex(at, duration, level, seed):
        # Sweeping bands inside a broad breath. Overlap the windows to avoid
        # audible steps as the ribbons accelerate and curl back to the center.
        rng = np.random.default_rng(seed)
        n = 4096
        taper = np.hanning(n)[:, None]
        f = np.fft.rfftfreq(n, 1 / RATE)
        air = blank(duration)
        for offset in range(0, len(air) - n, n // 4):
            u = (offset + n/2) / len(air)
            theta = 2*np.pi*(u + .54*u*u)
            freq = 870 + 660*u + 182*np.sin(theta)
            bands = np.zeros_like(f)
            for ratio, width, volume in [(1, .14, 1), (1.54, .11, .62), (2.07, .08, .41), (3.2, .23, .21)]:
                bands += volume * np.exp(-((f / freq - ratio) / (width*1.74))**2)
            noise = rng.normal(size=(len(f), 2)) + 1j*rng.normal(size=(len(f), 2))
            noise[:, 1] += .52*noise[:, 0]
            pan = .61*np.sin(theta + 1.5)
            frame = np.fft.irfft(noise*bands[:, None], axis=0)
            air[offset:offset+n] += frame*taper*np.sqrt([1-pan, 1+pan])
        shape = np.interp(np.linspace(0, 1, len(air)), [0, .14, .39, .77, .9, 1], [0, 1, .54, 1, .92, 0])
        add(at, air*shape[:, None]*(10**(level/20) / np.sqrt(np.mean(air*air))))

    def ground(at, span, f0, strength):
        t=np.arange(index(span))/RATE
        # Falling drum pressure plus saturated harmonics for small drivers.
        f=f0+98*np.exp(-t/.032)+28*np.exp(-t/.17)+2.5*np.sin(t*14)
        ph=np.cumsum(f)*np.pi*2/RATE
        tail=np.exp(-4.4*t/span)*np.minimum(1, t/.003)*np.minimum(1, (span-t)/.04)
        core=np.sin(ph)+.42*np.sin(2*ph+.15)+.31*np.sin(3*ph+.7)+.17*np.sin(4*ph)
        y=strength*np.tanh(1.5*core)*tail
        add(at, y[:, None])

    def cloud(at, dur, notes, points):
        t=np.arange(index(dur))/RATE
        volume=10**(np.interp(t, *zip(*points))/20)
        rng=np.random.default_rng(323)
        y=np.zeros((len(t), 2))
        for i, f in enumerate(notes):
            for j in range(4):
                phase=rng.uniform(-3, 3)
                ph=2*np.pi*f*t*(1+rng.uniform(-.005, .005))+.43*np.sin(t*rng.uniform(3, 13)+phase)+phase
                body=np.sin(ph)+.24*np.sin(2*ph+phase)+.11*np.sin(3*ph)
                pan=(j-1.5)*.31 if f>120 else 0
                y+=body[:, None]*np.sqrt([1-pan, 1+pan])/(1+.27*i)
        add(at, y*volume[:, None]/np.sqrt(np.mean(y*y)))

    def glints(notes):
        # A loose rising figure passes between the two coils. Soft attacks let
        # the notes overlap in the air without competing with the star strikes.
        for at, midi, pan, level in notes:
            hz = 440 * 2**((midi - 69) / 12)
            t = np.arange(index(.98)) / RATE
            body = np.zeros((len(t), 2))
            for ratio, strength, life, width in [(1, 1, .245, 0), (1.003, .41, .28, .23),
                                                 (2.001, .46, .16, -.16), (3.004, .19, .094, .13),
                                                 (4.02, .075, .063, -.26)]:
                phase = 2*np.pi*hz*ratio*t + .13*np.sin(32*t)
                tone = np.sin(phase) * np.exp(-t/life) * strength
                body += tone[:, None] * np.sqrt([1-pan-width, 1+pan+width])
            env = (1 - np.exp(-t/.018)) * np.minimum(1, (.98-t)/.12)
            add(at, body * env[:, None] * 10**((level - 2)/20))

    def ignition():
        # A small, bright C major bloom as the first point of light appears.
        vortex(0, .73, -35, 715)
        ground(0, .48, 90, .099)
        cue("ward-1", .006, .78, -34, .79, .13, 380, 10000, .015, .002, .36)
        cue("c026-1", 0, .79, -36, 1.07, .02, 390, 12900, .112, .003, .32)
        cue("gust-1", 0, .86, -29, 1.39, (-.18, .42), 160, 8100, .39, .014, .26)
        cue("spark-cast-2", .04, .81, -34, 1.1, (.55, -.53), 510, 11900, .1, .08, .22)
        glints([(.008, 76, -.15, -24), (.066, 79, .18, -26), (.16, 84, .33, -28)])

    def spiral():
        ignition()
        vortex(.22, 2.16, -36, 913)
        radiance(.04, 2.92, 261.63, -33, 10, 52)
        # The major third stays audible while the two ribbons cross, then
        # the sixth and upper octave open out with the disc.
        cloud(0, 3.36, [261.63, 329.63, 392, 523.25, 659.25],
              [(0, -70), (.17, -30), (1.14, -33), (2.19, -28), (2.81, -30), (3.36, -85)])
        glints([(.44, 81, .46, -31), (.71, 79, .24, -30), (.93, 76, -.2, -32),
                (1.22, 79, -.49, -29), (1.42, 84, -.28, -30), (1.59, 88, .06, -32),
                (1.85, 86, .37, -33), (2.2, 84, 0, -25), (2.24, 88, -.2, -29),
                (2.32, 91, .26, -32), (2.68, 88, .32, -34)])
        cue("ritual-undertow-1", .04, 2.91, -38, .57, (.47, -.46), 94, 790, .3, .46, .4)
        cue("gust-1", .16, 1.55, -31, .94, (.71, -.73), 220, 7400, .1, .23, .4)
        cue("gem-3", .35, 1.59, -37, .78, (-.62, .62), 1100, 13200, .04, .19, .33)
        cue("ember-1", .88, 1.29, -31, .86, (-.68, .53), 280, 10000, .0, .18, .35)
        cue("storm-2", 1.14, 1.07, -29, 1.13, (.52, -.38), 320, 8800, .075, .21, .08)
        cue("gust-4", 1.9, 1.14, -30, 1.05, (.29, -.49), 180, 6400, .06, .19, .31)
        ground(2.20, .72, 65, .144)
        cue("ritual-rift-1", 2.20, .73, -31, 1.79, 0, 290, 8300, .25, .004, .29)
        cue("c026-2", 2.20, .76, -37, 1.08, .13, 400, 12000, .115, .006, .31)
        cue("light-3", 1.37, 1.8, -34, 1, 0, 320, 4800, .04, .44, .35)
        cue("gust-1", 2.37, .61, -30, 1.22, (.51, -.43), 110, 5600, .06, .34, .067)

    def amber():
        vortex(.01, 1.43, -37, 990)
        radiance(.06, 1.32, 392, -33, 7, 53)
        ground(0, .61, 65, .147)
        cue("fire-1", 0, 1.33, -32, .92, (.48, -.53), 165, 9700, .0, .04, .19)
        cue("gem-3", .03, 1.23, -36, .94, (.52, -.37), 900, 12800, .06, .09, .27)
        cue("gust-1", .17, 1.2, -28, .94, (-.69, .64), 100, 6700, 0, .16, .12)
        cue("storm-2", .45, .88, -29, 1.24, (.53, -.56), 440, 11500, .14, .24, .068)
        glints([(.008, 79, -.24, -25), (.107, 83, -.42, -28), (.22, 86, -.29, -29),
                (.37, 91, .16, -32), (.66, 86, .47, -29), (.84, 88, .22, -30),
                (.99, 91, -.09, -31), (1.16, 95, -.29, -33)])
        cloud(0, 1.5, [196, 246.94, 293.66, 392, 493.88, 587.33],
              [(0, -70), (.16, -30), (1.19, -27), (1.5, -80)])

    def reveal(five):
        # Air and fragments radiate from one short pressure front. The wider
        # chord persists behind the portrait as the stars settle into it.
        vortex(.009, 1.13, -39, 772)
        ground(0, 1.16, 51, .31 if five else .27)
        cue("c009-1", 0, .51, -24, .98, 0, 92, 3950, 0, .001, .24)
        cue("ritual-rift-1", 0, 1.87, -19, 1.12, 0, 58, 7200, .238, .002, .65)
        cue("c021-1", .032, .73, -26, 1.38, (-.54, .47), 900, 11600, .01, .002, .25)
        cue("c026-2", 0, 1.59, -35, .74, .05, 310, 12300, .086, .004, .52)
        cue("light-3", .01, 2.61, -26, .5, 0, 120, 6100, .43, .052, .76)
        cue("light-3", .05, 1.51, -34, 1, -.25, 180, 6800, .18, .22, .66)
        cue("gem-3", .03, 1.55, -35, .76, (.71, -.67), 1050, 12900, 0, .09, .45)
        radiance(.013, 1.91, 261.63, -31, 5, 260)
        cloud(.045, 2.25, [130.81, 196, 261.63, 329.63, 392],
              [(0,-68), (.17,-27), (.88,-30), (1.48,-31), (2.25,-88)])

    def impact(last):
        # Seat the star with a felt low hit. Carry its highlight with a much
        # lighter ring so successive hits don't obscure the reveal chord.
        at = .026
        ground(at, .53 if last else .285, 65 if last else 79, .19 if last else .143)
        cue("equip-2", at, .14, -28, .91, 0, 130, 3900, .21, .002, .076)
        cue("forge-2", at+.005, .27, -31, .98, 0, 410, 11200, .009, .002, .17)
        cue("ward-2", at, .43, -30, .91, -.08, 1200, 11800, 0, .001, .21)
        cue("brass-4", at+.012, .52, -35, 1.19, .16, 370, 10600, .016, .005, .34)
        if last:
            cue("rock-4", at, .48, -25, 1.09, 0, 46, 550, .002, .003, .29)
            cue("c026-3", at, .77, -39, 1.31, .06, 480, 10500, .12, .002, .43)
            cue("rank-3", at+.018, .91, -34, .73, -.12, 710, 11700, .038, .005, .46)

    mix = blank(1.2)
    parchment()
    yield "unseal", encode(mix)
    mix = blank(3.52)
    spiral()
    room(1.24, .49)
    yield "surge", encode(mix)
    mix = blank(.89)
    ignition()
    cloud(.01, .82, [261.63, 329.63, 392, 523.25], [(0, -70), (.15, -30), (.52, -28), (.82, -80)])
    room(.43, .23)
    yield "veil", encode(mix)
    mix = blank(1.83)
    amber()
    room(1.12, .48)
    yield "breach", encode(mix)
    for five in (False, True):
        mix = blank(2.7 if five else 2.12)
        reveal(five)
        room(1.35, .46)
        yield "dawn" if five else "arrival", encode(mix)
    for last in (False, True):
        mix = blank(1.1 if last else .53)
        impact(last)
        room(.78, .33)
        yield "star-final" if last else "star", encode(mix)
