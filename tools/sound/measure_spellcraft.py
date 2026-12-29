"""Judge spell mixes by measurement when nobody can listen.

The limits come from the casts that already hold ten passes, not from taste. A mix
passes when every figure sits inside the range those casts cover. This cannot tell
whether a sound is pleasant or fits its subject. Say so in the observation.

    python tools/sound/measure_spellcraft.py <output folder> [mix label ...]
"""
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path
import json
import sqlite3
import sys
import wave
import numpy as np

ROOT = Path(__file__).resolve().parents[2]
BANK = ROOT/'_work/packs/spellcraft-audio'
STEP = .01
# figure: (which side can fail, percentile of the passed casts used as the limit)
LIMITS = dict(start=('high', 97), rise=('low', 5), contact=('low', 5), tail=('low', 3), stop=('high', 97), peak=('high', 100), loudness=('low', 3))


def load(path):
    with wave.open(str(path)) as src:
        rate = src.getframerate()
        return rate, np.frombuffer(src.readframes(src.getnframes()), '<i2').reshape(-1, 2).astype(float)


def figures(label, contact, speed, variant=None):
    rate, pcm = load(BANK/(f'{label}-{variant}-{speed}.wav' if variant else f'{label}-{speed}.wav'))
    size = int(rate*STEP)
    count = len(pcm)//size
    level = np.sqrt((pcm[:count*size].reshape(count, -1)**2).mean(1))+1
    db = 20*np.log10(level/32768)
    heard = np.where(db > -50)[0]
    hit = round(contact/speed/STEP)
    before = level[max(0, hit-14):max(1, hit-2)].mean()
    after = level[max(0, hit-1):hit+10].mean()
    last = heard[-1] if len(heard) else 0
    return dict(
        start=heard[0]*STEP if len(heard) else 9.,          # first audible moment, seconds
        rise=20*np.log10(after/before),                     # does the contact stand out, dB
        contact=20*np.log10(after/32768)-db[heard].mean(),  # contact against the whole cast, dB
        tail=(last-hit)*STEP,                               # sound after the contact, seconds
        stop=db[max(0, count-3):].mean(),                   # still loud at the end means a cut, dB
        peak=20*np.log10(abs(pcm).max()/32768),
        loudness=20*np.log10(np.sqrt((pcm**2).mean())/32768))


def main(folder, wanted):
    mixes = json.loads((BANK/'mixes.json').read_text('utf8'))
    with sqlite3.connect((folder/'Spellcraft.sqlite').resolve().as_uri()+'?mode=ro', uri=True) as db:
        ready = {r[0] for r in db.execute(
            "select distinct p.tour_key from cast_check c join preview p on p.key=c.cast_key where c.readiness like 'Ready%'")}
    jobs = [(key, row['id'], row['contact'], speed) for key, row in mixes.items() for speed in (1, 2, 3)]
    with ThreadPoolExecutor(8) as pool:
        results = list(pool.map(lambda j: figures(*j[1:]), jobs))
    limits = {}
    for speed in (1, 2, 3):
        passed = [r for j, r in zip(jobs, results) if j[3] == speed and j[0] in ready and j[1] not in wanted]
        for name, (side, point) in LIMITS.items():
            limits[speed, name] = np.percentile([r[name] for r in passed], point)
        if speed == 1:
            print(len(passed), 'passed casts set the limits')
        print(f'{speed}x limits', ' '.join(f"{n}{'<=' if LIMITS[n][0]=='high' else '>='}{limits[speed, n]:.2f}" for n in LIMITS))

    def outside(result, speed):
        return [n for n, (side, _) in LIMITS.items()
                if (result[n] > limits[speed, n]+1e-6 if side == 'high' else result[n] < limits[speed, n]-1e-6)]
    failed = 0
    for (key, label, contact, speed), result in zip(jobs, results):
        if label not in wanted:
            continue
        bad = outside(result, speed)
        failed += bool(bad)
        print(f'{label} {speed}x', ' '.join(f'{n} {v:.2f}' for n, v in result.items()), 'FAIL '+','.join(bad) if bad else 'ok')
    for key, row in mixes.items():
        if row['id'] not in wanted:
            continue
        for variant in row.get('variants', []):
            _, base = load(BANK/f"{row['id']}-1.wav")
            rate, other = load(BANK/f"{row['id']}-{variant}-1.wav")
            n = min(len(base), len(other))
            gap = np.where(abs(base[:n]-other[:n]).max(1) > 60)[0]
            print(f"  {row['id']} {variant}", f'differs {gap[0]/rate:.2f}-{gap[-1]/rate:.2f} s' if len(gap) else 'SAME AS BASE')
            failed += not len(gap)
    return failed


if __name__ == '__main__':
    raise SystemExit(bool(main(Path(sys.argv[1]), set(sys.argv[2:]))))
