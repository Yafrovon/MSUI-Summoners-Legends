"""Read-only source API retrieval; writes versioned reference files inside this repository."""
import hashlib
import json
from pathlib import Path
from urllib.request import urlopen

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / 'content/references/swarfarm/2026-09-04/staples'
OUT.mkdir(parents=True, exist_ok=True)
manifest = []

def get(url, filename):
    path = OUT / filename
    if not path.exists():
        with urlopen(url, timeout=30) as response:
            raw = response.read()
        path.write_bytes(raw)
    raw = path.read_bytes()
    if not any(x['path'] == filename for x in manifest):
        manifest.append(dict(path=filename, url=url, sha256=hashlib.sha256(raw).hexdigest()))
    return json.loads(raw)

for name in ('Shannon', 'Belladeon', 'Bernard', 'Konamiya', 'Lapis', 'Sigmarus'):
    found = get('https://swarfarm.com/api/v2/monsters/?name=' + name, name.lower() + '-search.json')
    monster = next(x for x in found['results'] if x['name'] == name and x['awaken_level'] == 1)
    get(monster['url'], f"monster-{monster['id']}.json")
    if monster['awakens_from']:
        get(f"https://swarfarm.com/api/v2/monsters/{monster['awakens_from']}/", f"monster-{monster['awakens_from']}.json")
    for skill in monster['skills']:
        get(f'https://swarfarm.com/api/v2/skills/{skill}/', f'skill-{skill}.json')
    print(name, monster['id'], monster['skills'], monster['max_lvl_hp'], monster['max_lvl_attack'], monster['max_lvl_defense'])

(OUT / 'manifest.json').write_text(json.dumps(dict(schemaVersion=1, retrieved='2026-09-04',
    selection='First awakening only; second awakening is excluded.', files=manifest), indent=2) + '\n', encoding='utf-8')
