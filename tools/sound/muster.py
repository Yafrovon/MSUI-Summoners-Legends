"""Mix The Last Muster locally. No generation requests or credentials."""
from pathlib import Path
from functools import lru_cache
import wave
import numpy as np
from ritual import RATE, filt, index

ROOT = Path(__file__).resolve().parents[2]
RAW = ROOT / "_work/vineyard-sfx/raw"
OUT = ROOT / "_work/war-media"


@lru_cache(None)
def read(name):
    with wave.open(str(RAW / (name + ".wav")), "rb") as src:
        assert src.getparams()[:3] == (2, 2, RATE), name
        return np.frombuffer(src.readframes(min(src.getnframes(), (RAW / (name + '.wav')).stat().st_size // 4)), "<i2").reshape(-1, 2) / 32768.


def mix(beat, seconds):
    rng = np.random.default_rng(824 + beat)
    stems = {key: np.zeros((index(seconds), 2)) for key in ("voice", "foley", "score")}

    def lay(stem, y, at, db, attack=.008, fade=.08, pan=0):
        t = np.arange(len(y)) / RATE
        y = y * np.clip(np.minimum(t / attack, (t[-1] - t) / fade), 0, 1)[:, None]
        power = (y[:len(y)//2400*2400].reshape(-1, 4800)**2).mean(axis=1).max()
        y *= 10**(db / 20) / np.sqrt(power + 1e-12)
        y *= np.sqrt([1-pan, 1+pan])
        offset = index(at)
        stop = min(len(y), len(stems[stem])-offset)
        stems[stem][offset:offset+stop] += y[:stop]

    def line(name, at, start=0, end=None, level=-15.7, pan=0):
        y = read("muster-" + name)[index(start):None if end is None else index(end)]
        lay("voice", filt(y, 76, 14300), at, level, .017, .052, pan)

    def cue(name, at, db, rate=1, pan=0, attack=.014, fade=.13, hi=11500, stem="foley", duration=9):
        y = read(name)
        x = np.arange(len(y))
        p = np.arange(0, len(y)-1, rate)[:index(duration)]
        signal = np.column_stack([np.interp(p, x, side) for side in y.T])
        lay(stem, filt(signal, 39, hi), at, db, attack, fade, pan)

    def breeze(start, duration, level):
        y = filt(rng.standard_normal((index(duration), 2)), 85, 610)
        t = np.arange(len(y)) / RATE
        y *= (.65 + .18*np.sin(t*1.57) + .15*np.sin(t*2.17))[:, None]
        lay("foley", y, start, level, .95, .94)

    def strings(at, duration, notes, level, attack=1.28):
        # Stagger each desk, with independent bow drift and vibrato.
        t = np.arange(index(duration)) / RATE
        y = np.zeros((len(t), 2))
        for j, midi in enumerate(notes):
            f = 440*2**((midi-69)/12)
            for k in range(4):
                pitch = f*2**(rng.uniform(-9, 9)/1200)
                v = t*rng.uniform(25, 34) + rng.uniform(0, 6)
                phi = 2*np.pi*pitch*t + .004*pitch*np.sin(t*2.1+k)/3 + .0005*pitch*np.sin(v)
                phi += rng.uniform(0, 6)
                tone = sum(np.sin(h*phi+rng.uniform(0, 6)) / h**1.36 for h in range(1, 10))
                tone *= (.86+.14*np.sin(v*.18)) / (1+.29*j)
                pan = rng.uniform(-.78, .78)
                y += tone[:, None]*np.sqrt([1-pan, 1+pan])
        lay("score", y, at, level, attack, min(1.85, duration*.52))

    if beat == 0:
        # Mara remembers the same notes in three settings. The two fundamentals
        # of Nell's horn are 292 and 430 Hz. Echo them two octaves up, with
        # breath, a scooped attack and faltering pitch on the last reply.
        def whistle(at, falter=False):
            for j, (offset, length, pitch) in enumerate([(0, .55, 292), (.604, .98, 430)]):
                if falter:
                    offset *= 1.31
                    length *= 1.23
                t = np.arange(index(length)) / RATE
                u = t/length
                breath = filt(rng.standard_normal((len(t),2)), 970, 5900)
                wobble = np.sin(34*t+1.6*np.sin(6*t)) * (.009 if falter else .003)
                bend = 1 - .062*np.exp(-t*21) - (.053 if falter else .023)*u**6 + wobble
                phase = np.cumsum(2*np.pi*4*.896*pitch*bend/RATE)
                tone = np.sin(phase)+.041*np.sin(2*phase)+.008*np.sin(3*phase)
                if falter:
                    tone *= .68 + .2*np.sin(23*t) - .29*np.exp(-((u-.35)*14)**2)
                signal = tone[:,None]+breath*.116
                lay("foley", signal, at+offset, -26 if falter else -28, .091, .19, -.13)
                for k in range(3):
                    lay("foley", signal, at+offset+.22+.23*k, -40-k*4, .11, .29, .4*(-1)**k)

        line("gulls", 1.57)
        line("rocks",11.72)
        line("flock",18.90)
        line("cloaked",25.71,level=-16.5)
        line("chosen",30.74,pan=.08)
        line("pupils",39.73)
        line("bond",47.33)
        line("secret",57.3,1.52,level=-16,pan=-.14)
        line("southroad",65.34)
        line("invasion", 74.94)
        line("sanctuary", 83.39)
        line("enemy", 92.48)
        line("west", 99.08, 9.89, 13.86)
        line("west", 103.96, 13.87)
        line("cart", 108.22)
        line("stay", 112.44, pan=-.13)
        line("ridge", 121)
        line("stood", 135.18)
        line("witness", 145.39, 0, 2.32)
        line("room",149.14)
        line("witness", 153.06, 4.53)
        line("hyjal", 158.16, 12.4, 14.61)
        line("remains", 171.4, 0, 2.91)
        line("remains", 175.38, 2.94)
        line("question", 180.13, level=-15, pan=-.09)
        line("answer", 185.06, level=-16)
        line("maraafter", 193.08, 0, 4.16)
        line("maraafter", 198.12, 4.2)
        line("wanderer", 205.26, 0, 5.73)
        line("wanderer", 211.96, 5.75)
        line("trust", 216.47, 0, 2.87)
        line("trust", 220.05, 2.89)
        line("homecoming", 229.48)

        # The teacher and pupil share the same open fifth on the road.
        # Drop the score entirely while we listen for the relief column.
        for start, dur, chord, db in [
            (.25,8.7,[50,57,66,69],-31), (6.75,9,[43,50,59,62],-30),
            (14.5,7,[38,45,54,64],-30), (19.45,8.45,[35,42,50,57],-28),
            (26.6,9,[38,45,52,62],-30), (33.5,9,[43,50,59,66],-30),
            (40.5,7,[45,52,59,62],-29), (45.42,7.8,[38,45,54,64],-27),
            (51.4,8.2,[43,50,59,62],-33), (58.4,6,[45,52,59,62],-32),
            (64.8,7.4,[38,45,52,53],-30), (71.2,5.2,[33,40,46,52],-29),
            (75.29,8.5,[34,41,50,53],-29), (82,7,[38,45,53,60],-31),
            (87.31,7.6,[36,43,50,55],-30), (92.1,8.4,[34,41,50,53],-26),
            (98.28,8,[36,43,50,55],-27), (104,7.6,[38,45,53,60],-29),
            (109.8,9.4,[41,48,57,64],-31), (119.11,10,[33,40,46,52],-25),
            (127.4,5.2,[38,45,52],-33), (156.08,4.63,[33,40,46,52],-25),
            (170.29,9.3,[38,45,53,64],-30), (177.2,7,[34,41,50,57],-32),
            (185,8.2,[38,45,52,62],-27), (192,7,[34,41,50,57],-32),
            (197.8,7.2,[38,45,53,60],-32), (204.52,8.8,[38,45,52,62],-28),
            (211.34,8.8,[43,50,59,66],-31), (218.26,7,[35,42,50,57],-29),
            (224.07,7,[45,52,59,62],-29), (229.17,7.75,[38,45,54,64],-28)]:
            strings(start, dur, chord, db)

        cue("muster-quay",0,-24,.96,-.24,.31,.85)
        cue("muster-quay",7.89,-30,1.07,.23,.67,1.4)
        cue("flutter-2",4.58,-29,1.13,-.31)
        cue("flutter-1",7.46,-26,1.01,.41)
        cue("mail-1",10.85,-27,.86,.24)
        cue("cloth-2",14.54,-31,.69,-.21)
        breeze(15.1,19,-38)
        cue("tide-2",12.67,-28,.72,-.28)
        cue("tide-1",16.82,-28,.66,.24)
        for i in range(8):
            cue("flutter-"+str(1+i%3),18.54+i*.53,-31+(i%3)*2,.94+.07*(i%2),-.52+.14*i)
        cue("gust-2",21.02,-31,.59,.28)
        cue("muster-quay",22.41,-30,.91,.26,.63,1.22)
        cue("cloth-2",25.07,-29,.85,-.19)
        cue("mail-1",30.18,-35,.83,.26)
        cue("fire-1",41.92,-34,.57,-.42,.27,.57)
        cue("heal-1",43.64,-33,1.11)
        breeze(46,19,-42)
        cue("leaf-2",47.11,-35,.47,-.36,.33,.49)
        cue("leaf-1",57.65,-36,.48,.51,.35,.51)
        whistle(55.08)
        whistle(62.37)

        # Refugees on the road, plague, burning sanctuary and exodus.
        cue("muster-wagon",64.38,-32,.81,.28,.78,1.5,duration=6.8)
        for i in range(9):
            cue("foot-1" if i%2 else "foot-3",64.56+i*.53,-32+(i%3),.86+.034*i,.42-.098*i)
        cue("rumble-2",70.38,-30,.39,hi=450)
        cue("muster-host",72.71,-33,.77,.16,.45,1.8,hi=1800)
        cue("ember-1",78.6,-26,.7,-.26)
        cue("fire-3",81.62,-29,.44,.3)
        cue("tide-2",85.45,-25,.52,-.2)
        cue("tide-1",88.27,-29,.49,.29)
        cue("bow-2",90.4,-29,.59,-.24)
        cue("drum-1",91.9,-21,.69,stem="score")
        cue("muster-host",92.1,-25,.94,.29)
        cue("ember-1",94.83,-24,.82,-.26)
        cue("gust-2",98.52,-27,.54,.34)
        breeze(97,22.5,-37)
        for i in range(16):
            cue(f"fire-{1+i%3}",92+i*1.34,-34+i%2,.56,(-1)**i*.46,.41,.6)
        for i in range(7):
            cue("foot-"+str(1+i%4),103.53+i*.56,-30,.84,-.26)
        cue("mail-3",105.1,-27,.85,.35)
        cue("muster-wagon",106.42,-27,.92,.26,.21,.35)
        cue("hide-3",110.96,-29,.77,-.17)
        cue("cloth-1",112.22,-31,.79)
        cue("muster-wagon",114.39,-30,.86,.23,.31,.38)
        cue("muster-host",119.63,-26,.78,-.38)
        cue("drum-1",120.73,-23,.82,stem="score")
        for i in range(4):
            cue(f"edge-{1+i%3}",121.64+i*1.24,-28+i,.84,.37)
            cue(f"ward-{1+i%3}",122.24+i*1.21,-30,.85,-.39)
        cue("fire-3",124.48,-27,.4,.3)
        cue("cloth-1",127.69,-29,.7)
        # Match the two notes of the whistle. The close brass attack gives
        # way to the distant call as the angle moves to the defenders.
        cue("muster-signal",129.65,-19,.896,.16)
        cue("muster-cry",129.38,-18.5,.909,.08,.17,.24,duration=1.47)
        cue("muster-cry",130.56,-18.2,1.339,.08,.21,.51)
        cue("mail-1",133.46,-27,.77,-.41)
        cue("mail-3",133.97,-29,.92,.27)
        cue("muster-signal",130.16,-33,.894,-.49,hi=2450)
        breeze(131,29,-40)
        # In place of an answering horn, hear the shield wall collapse.
        cue("edge-3",140.15,-22,.89,-.32)
        cue("ward-2",140.43,-19,.78,.17)
        cue("muster-overrun",140.61,-19,.94,.08,.18,.87,hi=7400)
        cue("muster-overrun",141.06,-29,.81,-.39,.4,1.7,hi=2100)
        for i, hit in enumerate([141.17,141.54,142.7,143.05,144.86,147.47]):
            cue(f"steel-{1+i%3}",hit,-24-i*.84,.8+i*.045,.44*(-1)**i)
        cue("fall-1",144.23,-23,.74,-.12)
        cue("muster-wagon",147.94,-29,.81,.19,.42,1.17)
        cue("cloth-2",149.66,-33,.72,-.3)
        cue("hide-3",151.01,-34,.75,-.21)
        cue("gust-1",151.2,-34,.49,.35)
        cue("rumble-2",156.18,-30,.52,hi=460)
        cue("muster-rockslide",158.64,-31,.59,.28,attack=.45,hi=260,duration=1.76)
        # Separate the first shear from the later rolling front. Let the high
        # clatter travel across the stereo field before the dust clears.
        cue("break-2",160.22,-22,.59,-.29,hi=2850)
        cue("muster-rockslide",160.32,-13.9,.94,-.08,hi=10500)
        cue("rock-1",160.99,-21,.63,-.51)
        cue("rumble-3",161.07,-21,.41,hi=360)
        cue("rock-3",161.86,-21,.78,.48)
        cue("muster-rockslide",162.33,-19,.81,.38,hi=3950)
        cue("rock-1",163.01,-24,.45,-.45,hi=2000)
        cue("rock-2",164.79,-26,.89,.44)
        cue("rumble-2",165.35,-30,1.09,.24)
        breeze(166.12,32.7,-41)
        whistle(167.04, True)
        cue("mail-2",173.16,-34,.53,-.37)
        cue("muster-signal",188.41,-38,.896,-.19,hi=1470)
        for i in range(8):
            cue("foot-"+str(i%4+1),193.32+i*.74,-29-i*.89,.82,.24)
        cue("leaf-2",198.32,-38,.54,-.17)
        breeze(200,37,-41)
        cue("gust-1",204.65,-32,.72,.44)
        cue("cloth-3",211.53,-31,.79,-.36)
        cue("leaf-1",213.33,-34,.48,.43,.47,.53)
        cue("steel-1",217.76,-34,.91,.21,hi=3500)
        cue("gust-2",219.31,-30,.5,-.38)
        cue("heal-1",223.71,-32,.89)
        cue("muster-howl",225.9,-26,.98,.27,.26,.87)
        cue("leaf-2",229.04,-33,.49,-.36,.33,.49)
        cue("cloth-1",231.42,-32,.77)
        cue("flutter-1",234.83,-33,1.04,.38)
    elif beat == 1:
        line("mare", 3.46, level=-16)
        line("tom", 6.53, level=-16)
        line("guard", 10.7, level=-16)
        breeze(0, 14, -38)
        strings(.05, 6.5, [38,45,53], -29)
        strings(4.64, 6.72, [36,43,51,58], -27)
        strings(9.46, 4.52, [33,40,48,52], -25, .73)
        for i in range(5):
            cue("hoof-1", .06+i*.76, -21-i*.95, .83, -.34+i*.14, duration=.77)
            cue("hoof-3", .33+i*.76, -26-i*.83, .76, .27, duration=.59)
            cue("foot-2", .17+i*.76, -24-i*.87, .64, -.28+i*.09, hi=1700)
        cue("leaf-3", 1.74, -30, .61, .48)
        cue("flutter-3", 3.21, -30, .85, -.49)
        for i in range(12):
            cue("foot-"+str(i%4+1), 4.67+i*.27, -28+i*.45, 1.14, .22, duration=.32)
        for i in range(4):
            cue("mail-"+str(i+1), 5.02+i*.9, -28, 1.13, -.31)
        cue("steel-2", 7.37, -26, 1.07, -.24)
        cue("fall-1", 7.94, -25, 1.04)
        for i in range(4):
            cue("foot-"+str(i+1), 9.06+i*.29, -29, .94, -.38)
        cue("edge-3",10.32,-24,1.02)
        cue("ward-2",10.73,-22,.92,-.19)
        cue("edge-1",11.96,-28,1.15,.44)
        cue("ward-3",12.37,-24,1.11,.17)
        cue("mail-1",13.02,-27,.87)
    else:
        for at, start, stop in [(.28,0,3.7),(4.05,3.82,6.52),(7.65,6.56,9.82),(11.55,9.87,12.49)]:
            line("circle", at, start, stop)
        breeze(0, 15, -39)
        strings(.14, 6.3, [38,45,53,60], -31)
        strings(5.63, 6.14, [34,41,50,57], -28)
        strings(9.8, 5.62, [41,48,57,64], -27)
        for i in range(5):
            cue("ward-"+str(1+i%4), .58+i*2.6, -37, .79, .4, hi=2200)
        cue("leaf-3", 1.35, -33, .51, -.49)
        for i in range(3):
            cue(f"foot-{1+i}", 2.32+.51*i, -28, .91, -.2)
        cue("cloth-3", 2.37, -31, .58)
        cue("gust-1", 6.57, -27, .61, .27)
        cue("leaf-3", 7.02, -25, 1.13, .32)
        cue("bloom-1", 7.22, -31, .61, .36)
        cue("leaf-2", 10.53, -34, .62, -.37)

    # Early reflections stay under the dialogue. The echo is wider in the pass.
    dry = stems["voice"].copy()
    for i in range(46):
        delay = index(.038+rng.exponential(.165 if beat==0 else .087))
        stems["voice"][delay:] += dry[:-delay]*rng.uniform(.009,.036,(1,2))*np.exp(-delay/RATE*1.9)
    part = "memory" if beat == 0 else str(beat)
    for name, y in stems.items():
        y[-index(.32):] *= np.linspace(1,0,index(.32))[:,None]
        y[:] = .79*np.tanh(y/.79)
        with wave.open(str(OUT / f"muster-{part}-{name}.wav"), "wb") as target:
            target.setparams((2,2,RATE,0,"NONE",""))
            target.writeframes((y*32767).astype("<i2").tobytes())
    print(beat, "sum peak", np.max(np.abs(sum(stems.values()))))


if __name__ == "__main__":
    for number, length in enumerate((237,14,15.5)):
        mix(number, length)
