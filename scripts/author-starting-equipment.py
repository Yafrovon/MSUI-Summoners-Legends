"""Portable basic loadouts; every grant is a 1-star Common +0 owned item."""
import json
from pathlib import Path
root = Path(__file__).resolve().parents[1]
p = root/'content/families/families.json'
data = json.loads(p.read_text(encoding='utf-8-sig'))
creatures = {'family-kobold':'04', 'family-defias':'02', 'family-defias-wizard':'07', 'family-defias-outlaw':'08', 'family-northshire-guard':'02'}
for family in data['families']:
    source = family['source']
    weapon = creatures.get(family['id'])
    if source['kind'] == 'playerClass':
        kind = source['playerClass']
        weapon = ('09' if kind == 'Hunter' else '08' if kind == 'Rogue' else
                  '04' if kind == 'Shaman' or kind == 'Warrior' and source.get('playerRace') == 'Orc' else
                  '02' if kind == 'Warrior' else '06' if kind == 'Paladin' else '07')
    family['startingWeaponId'] = 'elwynn-main-hand-'+weapon if weapon else None
p.write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
print('Authored starting weapons for',sum(f['startingWeaponId'] is not None for f in data['families']),'families.')
