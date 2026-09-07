"""Author varied campaign formations without replacing surveyed arenas or boss identities."""
import json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
p=root/'content/zones/zones.json'
data=json.loads(p.read_text(encoding='utf-8-sig'))
for zone in data['zones']:
 for stage, template in zip(zone['stages'],zone['stageTemplates']):
  if template['kind']=='boss': continue
  n=stage['number']; count=3 if n<=2 else 4 if n<=4 else 5
  original=stage['waves']; template['waveCount']=count; template['enemyCountPerWave']=5
  stage['waves']=[]
  for w in range(count):
   size=3 if n==1 else 3+(w+n-2)%3
   source=original[w%len(original)]['enemies']
   stage['waves'].append(dict(number=w+1,enemies=[source[i%len(source)] for i in range(size)]))
p.write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
print('Authored 3–5 waves and 3–5 enemies per wave across all campaign chapters.')
