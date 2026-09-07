"""Keep Northshire as the refuge; introductory fights use surveyed forest positions."""
from pathlib import Path
import json,copy,math
root=Path(__file__).resolve().parents[1]
p=root/'content/zones/zones.json'; d=json.loads(p.read_text(encoding='utf-8-sig'))
home=next(z for z in d['zones'] if z['id']=='elwynn-northshire')
forest=next(z for z in d['zones'] if z['id']=='elwynn-forest')
home['backdrop']=copy.deepcopy(forest['backdrop'])
for i,stage in enumerate(home['stages']):
 stage['arena']=copy.deepcopy(forest['stages'][i%len(forest['stages'])]['arena'])
 stage.pop('backdrop',None)
for zone in d['zones']:
 for stage in zone['stages']:
  a=stage.get('arena')
  if a and zone['hub'].get('mapId')==0:
   distance=math.hypot(a['worldX']-home['hub']['worldX'],a['worldY']-home['hub']['worldY'])
   assert distance>=250,(zone['id'],stage['number'],distance)
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
print('Every Eastern Kingdoms stage is at least 250 yards outside the Northshire hub.')
