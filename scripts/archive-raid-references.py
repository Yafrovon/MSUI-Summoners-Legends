"""Archive public source raid levels and boss skills; never connects to the game runtime."""
import hashlib
import json
from pathlib import Path
from urllib.request import urlopen
root = Path(__file__).resolve().parents[1]
out = root / "content/references/swarfarm/2026-09-04/raid"
out.mkdir(parents=True, exist_ok=True)
manifest = []
def get(url, name):
    path = out / name
    if not path.exists():
        with urlopen(url, timeout=30) as response: path.write_bytes(response.read())
    raw = path.read_bytes()
    if not any(x["path"] == name for x in manifest): manifest.append(dict(path=name, url=url, sha256=hashlib.sha256(raw).hexdigest()))
    return json.loads(raw)
for floor, level_id in enumerate(range(617, 622), 1):
    level = get(f"https://swarfarm.com/api/v2/levels/{level_id}/", f"level-{level_id}.json")
    for wave in level["waves"]:
        for enemy in wave["enemies"]:
            monster = get(f"https://swarfarm.com/api/v2/monsters/{enemy['monster']}/", f"monster-{enemy['monster']}.json")
            for skill in monster["skills"]: get(f"https://swarfarm.com/api/v2/skills/{skill}/", f"skill-{skill}.json")
            print(f"R{floor}: {monster['name']} HP {enemy['hp']}, ATK {enemy['attack']}, DEF {enemy['defense']}, SPD {enemy['speed']}; skills {monster['skills']}")
for monster_id in [1093, 1094, 1095]:
    monster = get(f"https://swarfarm.com/api/v2/monsters/{monster_id}/", f"monster-{monster_id}.json")
    for skill_id in monster["skills"]:
        skill = get(f"https://swarfarm.com/api/v2/skills/{skill_id}/", f"skill-{skill_id}.json")
        print(skill_id, skill["name"], skill.get("description"), skill.get("multiplier_formula"))
(out / "manifest.json").write_text(json.dumps(dict(schemaVersion=1, sources=manifest), indent=2) + "\n", encoding="utf-8")
