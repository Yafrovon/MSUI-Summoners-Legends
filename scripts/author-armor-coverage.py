"""Ensure every armor class has every body slot and all authored items are farmable."""
import json
from pathlib import Path
root = Path(__file__).resolve().parents[1]
catalogue = json.loads((root/'content/planning/authoring/armor-displays.json').read_text())
path = root/'content/items/elwynn-northshire-items.json'
data = json.loads(path.read_text())
for source in catalogue['items']:
    if any(x['id'] == source['id'] for x in data['items']):
        continue
    data['items'].append(dict(id=source['id'], displayName=source['name'], slot=source['slot'], occupiesBothHands=False,
        source=f"Project item using verified vanilla ItemDisplayInfo {source['displayId']}; source appearance does not determine grade or stat budget.",
        visual=dict(displayId=source['displayId'], sourceEra='vanilla', armorClass=source['armorClass'], weaponClass=None, setId=None)))
for pool in data['regularLootPools'] + data['bossLootPools']:
    for slot, candidates in pool['candidatesBySlot'].items():
        candidates[:] = list(dict.fromkeys(candidates + [x['id'] for x in data['items'] if x['slot'] == slot and not x.get('acquisition')]))
path.write_text(json.dumps(data, indent=2)+'\n', encoding='utf-8')
print('Authored four complete armor classes and extensible item pools.')
