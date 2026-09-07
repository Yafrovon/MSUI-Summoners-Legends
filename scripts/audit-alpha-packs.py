"""Read-only coverage and schema audit. Hash/content integrity is checked by PackDoctor."""
import json
from pathlib import Path
import jsonschema
root=Path(__file__).resolve().parents[1];packs=root/'_work/packs'
contract=json.loads((root/'_work/alpha-build-logs/content-contract.json').read_text())
manifests={p.parent.name:json.loads(p.read_text()) for p in packs.glob('*/manifest.json')}
assets={name:{a['id']:a for a in p['assets']} for name,p in manifests.items()}
def require(test,message):
    if not test: raise RuntimeError(message)
def data(pack,id):
    require(pack in assets and id in assets[pack],f'Missing {pack}/{id}')
    return json.loads((packs/pack/assets[pack][id]['objectPath']).read_text())
all_ids={id for entries in assets.values() for id in entries}
for id in contract['models']: require(id in all_ids,'Missing model '+id)
for region in contract['regions']: require('data/vanilla/regions/'+region in assets.get(region,{}),'Missing region '+region)
for icon in contract['icons']:
    a=assets.get('vanilla-spell-icons',{}).get(icon['id'],{})
    require(a.get('metadata',{}).get('recipeHash')==icon['hash'],'Missing or stale icon '+icon['id'])
member_images={}
member_sources={}
for asset in assets.get('vanilla-spell-icons',{}).values():
    member=asset.get('metadata',{}).get('presentation',{}).get('memberId')
    if not member: continue
    seen=member_images.setdefault(member,set())
    require(asset['sha256'] not in seen,'Duplicate rendered skill icon on '+member)
    seen.add(asset['sha256'])
    source=asset.get('metadata',{}).get('sourceArtworkHash')
    require(bool(source),'Missing original artwork fingerprint '+asset['id'])
    originals=member_sources.setdefault(member,set())
    require(source not in originals,'Duplicate underlying skill artwork on '+member)
    originals.add(source)
lighting=data('vanilla-ui','data/vanilla/exterior-lighting')
require(bool(lighting['Zones']) and bool(lighting['Settings']),'Missing exterior lighting tables')
require(all(len(x['Colors'])==18 and len(x['Scalars'])==6 for x in lighting['Settings'].values()),'Incomplete exterior lighting channels')
gear=data('vanilla-gear','data/vanilla/equipment')
require(set(contract['items'])<={i['id'] for i in gear['items']},'Missing gear appearance definitions')
gear_items={i['id']:i for i in gear['items']}
for item in contract['itemDisplays']:
    compiled=gear_items[item['id']]
    require(compiled.get('displayId',0)==item['displayId'],'Stale equipment display '+item['id'])
    if compiled['slot'] in ['Head','Shoulder','MainHand','OffHand']:
        require(bool(compiled['models']),'Missing visible equipment attachment '+item['id'])
appearance=data('vanilla-appearance','data/vanilla/appearance')
require({(x['Race'],x['Sex']) for x in contract['appearances']}=={(x['race'],x['sex']) for x in appearance['characters']},'Appearance identity coverage differs')
require(manifests['vanilla-appearance']['source']['fingerprint']=='sha256:'+contract['appearanceFingerprint'],'Stale appearance source fingerprint')
spells=data('vanilla-spell-visuals','data/vanilla/spell-visuals')
require(set(contract['spells'])<={x['spellId'] for x in spells['spells']},'Missing spell source bindings')
for prop in contract['refugeProps']:require(prop['id'] in assets.get(prop['pack'],{}),'Missing refuge prop '+prop['id'])
for id in contract['inventoryIcons']:require(id in assets.get('vanilla-spell-icons',{}),'Missing inventory icon '+id)
for role in ['button-up','button-down','button-disabled','button-highlight','dialog-background','dialog-border','action-slot']:
    require('textures/vanilla/ui/'+role in assets.get('vanilla-ui',{}),'Missing FrameXML artwork '+role)
for asset in ['models/vanilla/ui/login','data/vanilla/ui/login','fonts/vanilla/ui/friz','audio/vanilla/ui/login']:
    require(asset in assets.get('vanilla-ui',{}),'Missing classic login asset '+asset)

audio = data('vanilla-ui', 'data/vanilla/audio')
require(audio.get('schemaVersion') == 1, 'Missing game audio catalogue; rebuild vanilla-ui')
for cue in ['click', 'open', 'close', 'shop-open', 'shop-close']:
    kit = audio['kits'].get(str(audio['cues'].get(cue, 0)), {})
    require(bool(kit.get('variants')), 'Missing UI audio cue ' + cue)
for zone in json.loads((root/'content/zones/zones.json').read_text(encoding='utf-8-sig'))['zones']:
    area = 'northshire valley' if zone['displayName'] == 'Elwynn: Northshire' else zone['displayName'].lower()
    music = audio['music'].get(str(audio['areas'].get(area, 0)), {})
    for phase in ['day', 'night']:
        kit = audio['kits'].get(str(music.get(phase, 0)), {})
        require(bool(kit.get('variants')), 'Missing ' + phase + ' music for ' + zone['id'])
for kit in audio['kits'].values():
    require(0 <= kit['volume'] <= 1, 'Invalid source audio volume')
    for variant in kit['variants']:
        require(variant['asset'] in assets['vanilla-ui'], 'Missing audio bytes ' + variant['asset'])
        require(variant['weight'] > 0, 'Invalid audio variant weight')

login=data('vanilla-ui','data/vanilla/ui/login')
require(0 < login['nearClip'] < login['farClip'] and 0 < login['fieldOfViewRadians'] < 3.14,'Invalid classic login camera')
require('vanilla-worldmap' in manifests,'World map pack is missing')
mapping={'items/elwynn-northshire-items.json':'items','starter/starter-team.json':'starter-team'}
checked=0
for folder in ['rules','skills','families','zones','visuals','items','starter']:
    for file in (root/'content'/folder).glob('*.json'):
        name=mapping.get(file.relative_to(root/'content').as_posix(),file.stem)
        schema_path=root/'content/schemas'/(name+'.schema.json')
        require(schema_path.exists(),'Missing schema '+name)
        schema=json.loads(schema_path.read_text());jsonschema.Draft202012Validator.check_schema(schema)
        jsonschema.Draft202012Validator(schema).validate(json.loads(file.read_text(encoding='utf-8-sig')));checked+=1
result=dict(contentFingerprint=contract['contentFingerprint'],packs=len(manifests),models=len(contract['models']),icons=len(contract['icons']),spells=len(contract['spells']),schemasValidated=checked)
(root/'_work/alpha-build-logs/asset-coverage.json').write_text(json.dumps(result,indent=2)+'\n')
print(json.dumps(result))
