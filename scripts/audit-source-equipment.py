"""Verify the once-imported source library and live-palette contract without running a game."""
from pathlib import Path
import json,collections
root=Path(__file__).resolve().parents[1]
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
items={x['id']:x for x in read(root/'content/items/elwynn-northshire-items.json')['items']}
def pack(name):
 p=root/'_work/packs'/name;m=read(p/'manifest.json');return p,{a['id']:a for a in m['assets']},m
p,assets,manifest=pack('vanilla-gear');gear=read(p/assets['data/vanilla/equipment']['objectPath'])
compiled={x['id']:x for x in gear['items']};assert items.keys()<=compiled.keys()
groups=collections.defaultdict(list)
for id,item in items.items():
 g=compiled[id];v=item.get('visual') or {}
 assert g.get('displayId',0)==(v.get('displayId') or 0),id
 assert all(k in ['Male/natural','Female/natural'] for k in g['layers']),id
 for asset in list(g['layers'].values())+[m['assetId'] for m in g['models']]+([g['cloak']] if 'cloak' in g else []):assert asset in assets,(id,asset)
 if g['slot'] in ['Head','Shoulder','MainHand','OffHand']:assert g['models'],id
 key=(v.get('sourceEra'),v.get('displayId'),item['slot'],v.get('armorClass'),v.get('weaponClass'),v.get('inventoryType'))
 groups[key].append(g)
for key,values in groups.items():
 shapes=[{k:v for k,v in x.items() if k!='id'} for x in values]
 assert all(x==shapes[0] for x in shapes),key
ip,icons,im=pack('vanilla-spell-icons')
assert all('textures/items/'+id in icons for id in items)
gaps=read(ip/icons['data/inventory/source-gaps']['objectPath'])
ledger=read(root/'_work/sources/equipment-source-ledger.json')['records']
prepared={f"source-{x['era']}-{x['entry']}" for x in ledger if x['status']=='prepared'}
assert prepared=={id for id in items if id.startswith('source-')}
summary=dict(items=len(items),sourceVanilla=sum(x.startswith('source-vanilla-') for x in items),sourceTbc=sum(x.startswith('source-tbc-') for x in items),
             appearanceGroups=len(groups),sharedIdentities=sum(len(x)-1 for x in groups.values()),gearPack=manifest['contentId'],iconPack=im['contentId'],
             bakedElementLayers=0,missingContentAppearances=[],explicitIconFallbacks=gaps,
             excludedSourceAppearances=read(root/'content/planning/equipment-source-exclusions.json'),passed=True)
out=root/'_work/sources/equipment-coverage-verified.json';out.write_text(json.dumps(summary,indent=2)+'\n',encoding='utf-8')
print(json.dumps(summary,indent=2))
