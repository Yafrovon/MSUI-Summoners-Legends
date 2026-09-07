"""One-time extraction of small original authoring inputs from this working checkout."""
import csv, json, re
from pathlib import Path
root=Path(__file__).resolve().parents[1]
out=root/'content/planning/authoring';out.mkdir(parents=True,exist_ok=True)
def write(name,data): (out/name).write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
ids={78,7386,6673,871,20271,853,635,1022,585,527,596,17,133,116,1449,1463,5176,770,740,22812,75,1978,5118,19263,403,8042,1064,974,686,172,5740,6789,1752,53,5171,5277}
rows=list(csv.DictReader((root/'_work/dbc/spells.tsv').open(encoding='utf-8-sig'),delimiter='\t'))
write('spell-bindings.json',dict(schemaVersion=1,source='Local vanilla 1.12 Spell.dbc; identifier/name/icon-path bindings only, no client art.',spells=[{k:r[k] for k in ['id','name','icon']} for r in rows if int(r['id']) in ids]))
teleports={}
for m in re.finditer(r"\((\d+),([-\d.]+),([-\d.]+),([-\d.]+),([-\d.]+),(\d+),'((?:\\'|[^'])*)'\)", (root/'_work/authoring/game_tele-reference.sql').read_text(encoding='utf-8-sig')):
    _,x,y,z,yaw,mapid,name=m.groups();teleports[name.replace("\\'", "'")]=dict(x=float(x),y=float(y),z=float(z),yaw=float(yaw),mapId=int(mapid))
needed=set()
for file in ['campaign-regions.json','activity-regions.json']:
    for region in json.loads((root/'content/planning'/file).read_text())['regions']:
        if 'game_tele: ' in region['source']: needed.add(region['source'].split('game_tele: ')[1])
write('world-anchors.json',dict(schemaVersion=1,source='https://github.com/mangoszero/database/blob/master/World/Setup/FullDB/game_tele.sql',anchors={k:teleports[k] for k in sorted(needed)}))
write('northshire-seed.json',json.loads((root/'_work/authoring/northshire-pre-campaign.json').read_text()))
print('Prepared portable spell bindings, world anchors and original Northshire authoring seed.')
