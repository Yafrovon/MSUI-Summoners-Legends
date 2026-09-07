"""Regenerate source-backed equipment from the committed metadata library.
No MPQs, extracted DBCs, database snapshots, network, or player profiles are required.
Gameplay stats use War's stars/quality/roll tables; source levels describe provenance.
"""
from pathlib import Path
import argparse,json,re,collections
parser=argparse.ArgumentParser()
parser.add_argument('--root',type=Path,default=Path(__file__).resolve().parents[1],help='Workspace containing content; useful for isolated regeneration review')
args=parser.parse_args();root=args.root.resolve();src=root/'_work/sources';src.mkdir(parents=True,exist_ok=True)
reference=json.loads((root/'content/planning/authoring/equipment-source.json').read_text(encoding='utf-8'))
if reference['schemaVersion']!=1:raise ValueError('Unsupported equipment metadata schema')
vanilla=reference['records']['vanilla'];tbc=reference['records']['tbc']
maps={int(k):v for k,v in reference['maps'].items()}
tbc_maps={269,532,534,540,542,543,544,545,546,547,548,550,552,553,554,555,556,557,558,560,564,565,568,580,585}
assert tbc_maps<=maps.keys()
junk=re.compile(r'^\s*$|^\d|^Monster\s*-|^OLD[A-Z]|^zz|\bTEST\b|^Deprecated|\[PH\]|\bPH\b|\(DND\)|DO NOT USE|^Unused\b|^QA Test|\bEpic Warrior\b|Item Properties Test|^NPC\b',re.I)
slots={1:'head',2:'neck',3:'shoulder',5:'chest',6:'waist',7:'legs',8:'feet',9:'wrist',10:'hands',11:'ring1',12:'trinket1',13:'mainHand',14:'offHand',15:'mainHand',16:'back',17:'mainHand',19:'tabard',20:'chest',21:'mainHand',22:'offHand',23:'offHand',25:'mainHand',26:'mainHand',28:'trinket1'}
weapons={0:'Axe1H',1:'Axe2H',2:'Bow',3:'Gun',4:'Mace1H',5:'Mace2H',6:'Polearm',7:'Sword1H',8:'Sword2H',10:'Staff',11:'Sword2H',13:'Fist',14:'Tool',15:'Dagger',16:'Thrown',18:'Crossbow',19:'Wand',20:'FishingPole'}
armors={0:'Cloth',1:'Cloth',2:'Leather',3:'Mail',4:'Plate',6:'Shield'}
tiers={
 'T0':['Magister','Devout','Dreadmist','Shadowcraft','Wildheart','Beaststalker','The Elements','Lightforge','Valor'],
 'T0.5':['Heroism','Darkmantle','Feralheart','Virtuous','Beastmaster','Soulforge','Sorcerer','Deathmist','Five Thunders'],
 'T1':['Arcanist','Prophecy','Felheart','Nightslayer','Cenarion','Giantstalker','Earthfury','Lawbringer','Might'],
 'T2':['Netherwind','Transcendence','Nemesis','Bloodfang','Stormrage','Dragonstalker','Ten Storms','Judgement','Wrath'],
 'T2.5':['Conqueror','Avenger','Striker','Stormcaller','Deathdealer','Genesis','Oracle','Enigma','Doomcaller'],
 'T3':['Dreadnaught','Redemption','Cryptstalker','Earthshatter','Bonescythe','Dreamwalker','Faith','Frostfire','Plagueheart'],
 'T4':['Warbringer','Justicar','Demon Stalker','Demonstalker','Cyclone','Netherblade','Malorne','Incarnate','Aldor','Voidheart'],
 'T5':['Destroyer','Crystalforge','Rift Stalker','Riftstalker','Cataclysm','Deathmantle','Nordrassil','Avatar','Tirisfal','Corruptor'],
 'T6':['Onslaught','Lightbringer','Gronnstalker','Skyshatter','Slayer','Thunderheart','Absolution','Tempest','Malefic']}
def tier(name):
 if any(x in name for x in ['Gladiator','Warlord','Marshal','Champion','Commander']):return None
 for key,words in tiers.items():
  if any(w.lower() in name.lower() for w in words):return key
 return None
def effect(name,armor):
 n=name.lower()
 for words,fx in [('onslaught wrath might dreadnaught','reprisal'),('lightforge soulforge lawbringer judgement redemption justicar crystalforge lightbringer','aegis'),('dreadmist deathmist felheart nemesis plagueheart voidheart corruptor malefic','leech'),('magister sorcerer arcanist netherwind enigma frostfire aldor tirisfal tempest','dread'),('devout virtuous prophecy transcendence faith incarnate avatar absolution oracle','freedom'),('shadowcraft darkmantle nightslayer bloodfang bonescythe netherblade deathmantle slayer deathdealer','onslaught'),('wildheart feralheart cenarion stormrage dreamwalker malorne nordrassil thunderheart genesis','vitality'),('beaststalker beastmaster giantstalker dragonstalker cryptstalker gronnstalker demonstalker riftstalker','precision'),('elements thunders earthfury storms earthshatter cyclone cataclysm skyshatter stormcaller','focus')]:
  if any(w in n for w in words.split()):return fx
 return {'Cloth':'dread','Leather':'celerity','Mail':'precision','Plate':'bulwark','Shield':'aegis'}.get(armor,'fury')
rules=json.loads((root/'content/rules/activities.json').read_text());activity_sets={a['id']:a['gearSets'] for a in rules['activities'] if a['kind']=='dungeon'}
zones=json.loads((root/'content/zones/zones.json').read_text())['zones']
oldfile=root/'content/items/elwynn-northshire-items.json';out=json.loads(oldfile.read_text());old=[x for x in out['items'] if not x['id'].startswith(('source-vanilla-','source-tbc-'))]
exclusions=json.loads((root/"content/planning/equipment-source-exclusions.json").read_text(encoding="utf-8"))
ledger=[];items=[];intent={};official_ids={r['entry'] for r in vanilla}
for era,records in [('vanilla',vanilla),('tbc',tbc)]:
 for r in records:
  entry=r['entry'];name=r['name'];inv=r['InventoryType'];setid=r['sourceSetId'];setname=r['sourceSetName'];t=tier(setname)
  sm=set(r['sourceMaps']); expansion_drops=sm&tbc_maps
  reason=exclusions.get(f"source-{era}-{entry}")
  if era=='tbc' and entry in official_ids:continue
  if era=="vanilla" and entry in [192,6174,7170]:reason="Internal GM/test source weapon"
  if reason:pass
  elif junk.search(name):reason='Internal/test/placeholder source record'
  elif inv not in slots:reason='Non-combat inventory type (shirt/bag/ammunition); retained in source ledger'
  elif era=='vanilla' and r['RequiredLevel']>60:reason='Beyond Vanilla level-60 source scope'
  elif era=='tbc' and not expansion_drops and t not in ['T4','T5','T6']:reason='Outside TBC dungeon/heroic/raid scope'
  elif not r['displayAvailable']:reason='Display missing from source client'
  elif r['class']==2 and r['subclass'] not in weapons:reason='Unsupported source weapon category'
  row={'era':era,'entry':entry,'name':name,'displayId':r['displayid'],'sourceSetId':setid or None,'sourceSet':setname or None,'sourceTier':t,'sourceMaps':[{'id':m,**maps.get(m,{'name':str(m),'kind':0})} for m in sorted(sm)],'heroic':r['heroic'],'status':'excluded' if reason else 'prepared','reason':reason}
  ledger.append(row)
  if reason:continue
  armor=armors.get(r['subclass'],'Cloth') if r['class']==4 else None
  weapon=weapons.get(r['subclass']) if r['class']==2 else 'Focus' if inv==23 else None
  if weapon:armor=None
  fx=effect(setname,armor) if setname else None
  activities=[];minimum=1
  if t or expansion_drops or any(maps.get(m,{}).get('kind') in [1,2] for m in sm):
   if fx:activities=[a for a,fs in activity_sets.items() if fx in fs]
   if not activities:activities=[{'Cloth':'scholomance','Leather':'deadmines','Mail':'blackrock-spire','Plate':'blackrock-spire','Shield':'blackrock-spire'}.get(armor,'deadmines')]
   minimum=1 if t in ['T0','T0.5',None] else 5 if t in ['T1','T4'] else 6 if t in ['T2','T5'] else 8
   if not t:
    if era=='tbc':minimum=8 if any(maps[m]['kind']==2 for m in expansion_drops) else 5 if r['heroic'] else 3
    else:minimum=max(1,min(5,r['RequiredLevel']//10))
   if t in ['T2.5','T3','T5','T6'] or era=='tbc' and any(maps[m]['kind']==2 for m in expansion_drops):activities.append('onyxia-raid')
  scenario=[]
  if era=='vanilla' and not t:
   for z in zones:
    band=min(60,10+8*(z.get('progressionTier',1)-1))
    if (z['hub']['mapId'] in sm or not sm) and max(0,band-18)<=r['RequiredLevel']<=band:scenario.append(z['id'])
  if not scenario and not activities:
   # Kalimdor currently has only its introductory chapter. Preserve its source provenance
   # while making higher-band pieces farmable in the corresponding existing activity.
   activities=['onyxia-raid'] if r['RequiredLevel']>=55 else [{'Cloth':'scholomance','Leather':'deadmines','Mail':'blackrock-spire','Plate':'blackrock-spire','Shield':'blackrock-spire'}.get(armor,'deadmines')]
   minimum=max(1,min(8,(r['RequiredLevel']+7)//8))
  visual={'inventoryType':inv,'displayId':r['displayid'],'sourceEra':era,'armorClass':armor,'weaponClass':weapon,'setId':setid or None}
  item={'id':f'source-{era}-{entry}','displayName':name,'slot':slots[inv],'occupiesBothHands':inv==17 or weapon in ['Bow','Gun','Crossbow'],'sourceItemEntry':entry,'source':('CMaNGOS Classic official snapshot + VMaNGOS source loot' if era=='vanilla' else 'CMaNGOS TBC world database + original 2.4.3 client'),'visual':visual,'gearSetId':fx,'acquisition':{'sourceSetName':setname or None,'sourceTier':t,'sourceLevel':r['RequiredLevel'],'sourceMaps':sorted(sm),'scenarioZones':scenario,'activities':activities,'minimumFloor':minimum,'maximumFloor':10}}
  if weapon:item['delivery']='ranged' if weapon in ['Bow','Gun','Crossbow','Wand','Thrown'] else 'melee'
  items.append(item)
  if setname and t:intent[(era,setid)]={'era':era,'sourceSetId':setid,'name':setname,'tier':t,'armor':armor,'effectId':fx,'activities':activities,'minimumFloor':minimum,'maximumFloor':10}
out['items']=old+items;oldfile.write_text(json.dumps(out,indent=2)+'\n',encoding='utf-8')
(root/'content/planning/equipment-intent-map.json').write_text(json.dumps({'revision':'source-sets-2026-09-06','sets':list(intent.values())},indent=2)+'\n',encoding='utf-8')
(src/'equipment-source-ledger.json').write_text(json.dumps({'records':ledger},indent=2)+'\n',encoding='utf-8')
summary={'sourceRows':len(ledger),'preparedVanilla':sum(x['era']=='vanilla' and x['status']=='prepared' for x in ledger),'preparedTbc':sum(x['era']=='tbc' and x['status']=='prepared' for x in ledger),'authoredItems':len(out['items']),'tierSets':len(intent),'excluded':dict(collections.Counter(x['reason'] for x in ledger if x['reason']))}
(src/'equipment-source-summary.json').write_text(json.dumps(summary,indent=2)+'\n');print(json.dumps(summary,indent=2))
