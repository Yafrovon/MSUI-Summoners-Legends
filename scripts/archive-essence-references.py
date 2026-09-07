"""Archive public essence-hall records for deterministic, version-visible authoring."""
import hashlib, json
from pathlib import Path
from urllib.request import urlopen
from concurrent.futures import ThreadPoolExecutor
root = Path(__file__).resolve().parents[1]
out = root / 'content/references/swarfarm/2026-09-04/essences'
out.mkdir(parents=True, exist_ok=True)
def get(kind, id):
    path = out / f'{kind}-{id}.json'
    if not path.exists():
        with urlopen(f'https://swarfarm.com/api/v2/{kind}/{id}/', timeout=30) as response: path.write_bytes(response.read())
    return json.loads(path.read_bytes())
with ThreadPoolExecutor(max_workers=6) as pool:
    levels = list(pool.map(lambda id: get('levels', id), range(295, 355)))
    ids = sorted({e['monster'] for level in levels for wave in level['waves'] for e in wave['enemies']})
    monsters = list(pool.map(lambda id: get('monsters', id), ids))
    skills = list(pool.map(lambda id: get('skills', id), sorted({s for m in monsters for s in m['skills']})))
for level in levels[9::10]:
    print('Level', level['id'], 'dungeon', level['dungeon'])
    for e in level['waves'][-1]['enemies']:
        m = next(m for m in monsters if m['id'] == e['monster'])
        print(m['id'], m['name'], {k:e[k] for k in ['hp','attack','defense','speed']}, m['skills'])
        for s in skills:
            if s['id'] in m['skills']: print(s['id'], s['name'], s.get('description'), s.get('multiplier_formula'))
manifest = []
for p in sorted(out.glob('*.json')):
    if p.name == 'manifest.json': continue
    kind, id = p.stem.rsplit('-', 1)
    manifest.append(dict(path=p.name, url=f'https://swarfarm.com/api/v2/{kind}/{id}/', sha256=hashlib.sha256(p.read_bytes()).hexdigest()))
(out / 'manifest.json').write_text(json.dumps(dict(schemaVersion=1, sources=manifest), indent=2)+'\n', encoding='utf-8')
