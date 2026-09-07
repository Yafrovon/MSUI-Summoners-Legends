"""Carry archived dungeon levels into presentation; raid levels are explicit project tuning."""
import json
from urllib.parse import urlsplit
from pathlib import Path
root=Path(__file__).resolve().parents[1]
p=root/'content/rules/dungeon-encounters.json';data=json.loads(p.read_text(encoding='utf-8-sig'))
for floor in data['floors']:
    source_id=urlsplit(floor['sourceUrl']).path.rstrip('/').split('/')[-1]
    ref=root/'content/references/swarfarm/2026-09-04'
    ref=ref/'essences'/f'levels-{source_id}.json' if floor['activityId'].startswith('essence-') else ref/f'level-{source_id}.json'
    source=json.loads(ref.read_text(encoding='utf-8-sig'))
    for wave, original in zip(floor['waves'],source['waves'],strict=True):
        for fighter, enemy in zip(wave,original['enemies'],strict=True):fighter['level']=enemy['level']
p.write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
p=root/'content/rules/raid-encounters.json';data=json.loads(p.read_text(encoding='utf-8-sig'))
for floor in data['floors']:floor['level']=30+floor['floor']*10
note=' Display levels 40/50/60/70/80 are project-authored raid tiers; they do not rescale the existing boss stats.'
if note not in data['adaptationNote']:data['adaptationNote']+=note
p.write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
print('Authored exact archived dungeon levels and explicit raid display levels.')
