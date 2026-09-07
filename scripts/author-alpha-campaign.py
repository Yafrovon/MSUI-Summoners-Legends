"""Author stable geography, prerequisite routes, progressive loot, and surveyed arenas.

Coordinates: MaNGOS Zero vanilla game_tele reference; encounters/names are project fiction.
Run once before region compilation, then with --require-surveys after all packs build.
"""
import copy, hashlib, json, re, sys
from pathlib import Path
ROOT = Path(__file__).resolve().parents[1]
def read(path): return json.loads((ROOT / path).read_text(encoding='utf-8-sig'))
def write(path, value):
    p = ROOT / path
    p.parent.mkdir(parents=True, exist_ok=True)
    p.write_text(json.dumps(value, indent=2, ensure_ascii=False) + '\n', encoding='utf-8')

reference = ROOT / 'content/planning/authoring/world-anchors.json'
coords = {name: (a['x'], a['y'], a['z'], a['mapId']) for name, a in json.loads(reference.read_text())['anchors'].items()}
# Stable geographic ids do not encode unlock order; branches share progression tiers.
routes = [
 ('durotar-valley-of-trials','Valley of Trials','ValleyOfTrials',1,[], 'orc-male-warrior','troll-male-hunter','Kargan Ashfist'),
 ('elwynn-forest','Elwynn Forest','ElwynnForest',2,['elwynn-northshire'], 'human-female-warrior','human-male-paladin','Renn Blackbriar'),
 ('westfall','Westfall','Westfall',3,['elwynn-forest'], 'human-female-warrior','human-female-paladin','Marla Redwake'),
 ('redridge-mountains','Redridge Mountains','RedridgeMountains',4,['westfall'], 'orc-male-warrior','orc-female-warrior','Gorun Cinderjaw'),
 ('duskwood','Duskwood','Duskwood',5,['redridge-mountains'], 'undead-male-rogue','undead-male-warlock','Veyra Gravesong'),
 ('dun-morogh','Dun Morogh','DunMorogh',3,['elwynn-forest'], 'dwarf-male-priest','gnome-male-mage','Brom Coldstone'),
 ('loch-modan','Loch Modan','LochModan',4,['dun-morogh'], 'dwarf-female-priest','orc-male-warrior','Thorga Flintbane'),
 ('wetlands','Wetlands','Wetlands',5,['loch-modan'], 'orc-female-warrior','troll-male-hunter','Marn Fenwalker'),
 ('tirisfal-glades','Tirisfal Glades','TirisfalGlades',3,['elwynn-forest'], 'undead-male-rogue','undead-female-warlock','Cael Rotwhisper'),
 ('silverpine-forest','Silverpine Forest','SilverpineForest',4,['tirisfal-glades'], 'undead-female-rogue','undead-male-warlock','Ressa Hollowbark'),
 ('hillsbrad-foothills','Hillsbrad Foothills','HillsbradFoothills',5,['silverpine-forest'], 'human-female-warrior','undead-male-rogue','Darrin Greybrand'),
 ('alterac-mountains','Alterac Mountains','AlteracMountains',6,['hillsbrad-foothills'], 'human-female-warrior','gnome-male-mage','Orlan Frostmantle'),
 ('arathi-highlands','Arathi Highlands','ArathiHighlands',6,['wetlands'], 'troll-male-hunter','orc-female-warrior','Zulven Stonefang'),
 ('the-hinterlands','The Hinterlands','TheHinterlands',7,['arathi-highlands','alterac-mountains'], 'troll-male-hunter','troll-female-hunter','Veshka Stormfeather'),
 ('stranglethorn-vale','Stranglethorn Vale','StranglethornVale',6,['duskwood'], 'troll-female-hunter','troll-male-hunter','Kazuli Thornblood'),
 ('swamp-of-sorrows','Swamp of Sorrows','SwampOfSorrows',7,['duskwood'], 'orc-female-warrior','troll-male-hunter','Ishra Mireheart'),
 ('blasted-lands','Blasted Lands','BlastedLands',8,['swamp-of-sorrows'], 'orc-male-warrior','undead-male-warlock','Drazek Riftkeeper'),
 ('badlands','Badlands','Badlands',7,['loch-modan'], 'orc-male-warrior','dwarf-female-priest','Korr Dusthammer'),
 ('searing-gorge','Searing Gorge','SearingGorge',8,['badlands'], 'dwarf-female-priest','dwarf-male-priest','Branna Embervein'),
 ('burning-steppes','Burning Steppes','BurningSteppes',9,['searing-gorge','redridge-mountains'], 'orc-male-warrior','orc-female-warrior','Morgal Blackflame'),
 ('deadwind-pass','Deadwind Pass','DeadwindPass',9,['duskwood','blasted-lands'], 'undead-male-warlock','undead-female-warlock','Selene Duskveil'),
 ('western-plaguelands','Western Plaguelands','WesternPlaguelands',9,['the-hinterlands'], 'undead-male-rogue','undead-female-warlock','Corvin Ashgrief'),
 ('eastern-plaguelands','Eastern Plaguelands','EasternPlaguelands',10,['western-plaguelands','burning-steppes','deadwind-pass'], 'undead-female-rogue','undead-male-warlock','Maerith Palehand'),
]
zones = read('content/zones/zones.json')
north = next(z for z in zones['zones'] if z['id'] == 'elwynn-northshire')
layout = read('content/zones/stage-layout.json')
original = copy.deepcopy(layout['stages'])
# A stable authoring copy lets this script run repeatedly after the migration.
snapshot = ROOT / 'content/planning/authoring/northshire-seed.json'
north = json.loads(snapshot.read_text(encoding='utf-8'))
families = {f['id']: f for f in read('content/families/families.json')['families']}
items = read('content/items/elwynn-northshire-items.json')
regular = next(p for p in items['regularLootPools'] if p['id'] == 'elwynn-northshire-regular')['candidatesBySlot']
for definition in items['items']:
    slot = definition['slot']
    if slot not in regular:
        regular[slot] = [d['id'] for d in items['items'] if d['slot'] == slot][:2]
boss = next(p for p in items['bossLootPools'] if p['id'] == 'elwynn-northshire-boss')['candidatesBySlot']
base = ['head','shoulder','chest','wrist','hands','waist','legs','feet','back','tabard','mainHand','offHand']
extras = [(3,'neck'),(5,'ring1'),(6,'ring2'),(8,'trinket1'),(10,'trinket2')]
slot_unlocks = read('content/rules/alpha-progression.json')['gearSlotUnlockTiers']
def slots(tier): return [slot for slot in base if tier >= slot_unlocks.get(slot, 1)] + [slot for minimum, slot in extras if tier >= minimum]
def templates(tier):
    result = [dict(number=i+1, kind='regular', targetSlot=slot, waveCount=3, enemyCountPerWave=3, powerOffset=i*2) for i,slot in enumerate(slots(tier))]
    result.append(dict(number=len(result)+1, kind='boss', targetSlot=None, waveCount=1, enemyCountPerWave=3, powerOffset=len(result)*2+16))
    return result
def pools(z):
    tier = z['progressionTier']; key = z['id']
    z['regularLootPoolId'] = key + '-regular'; z['bossLootPoolId'] = key + '-boss'
    newregular.append(dict(id=z['regularLootPoolId'], candidatesBySlot={s:regular[s] for s in slots(tier)}))
    newboss.append(dict(id=z['bossLootPoolId'], candidatesBySlot={s:boss.get(s,regular[s]) for s in slots(tier)}))

north['stageTemplates'] = templates(1)
north['prerequisites'] = []; north['progressionTier'] = 1; north['isHome'] = True
# Retain the opening encounter sequence independently of the changed gear order.
north['stages'] = [dict(copy.deepcopy(north['stages'][i]) if t['kind']=='regular' else copy.deepcopy(north['stages'][-1]), number=t['number']) for i,t in enumerate(north['stageTemplates'])]
newzones = [north]; requests = []; newregular=[]; newboss=[]; pools(north)
for idx,(key,name,tele,tier,parents,front,support,bossname) in enumerate(routes):
    x,y,z,mapid = coords[tele]; element=['fire','water','earth','light','dark'][idx%5]
    scene = dict(assetId='data/vanilla/regions/'+key, preset=key, mapId=mapid, mapName='Azeroth' if mapid==0 else 'Kalimdor', gridX=int(32-x/533.33333),gridY=int(32-y/533.33333),worldX=x,worldY=y,worldZ=z)
    roster=[]
    for role,fid in enumerate([front,support]):
        family = families['family-'+fid]; member=next(m for m in family['members'] if m['element']==element)
        roster.append(dict(id=key+'-enemy-'+str(role+1),displayName=name+' '+('Ravager' if role==0 else 'Invoker'), element=element, source='Project encounter fiction; vanilla player model and source-mapped family kit',familyId=family['id'],visual=member['visual']))
    chapter=dict(id=key,displayName=name,enabled=True,stageLayoutId=layout['id'],stageTemplates=templates(tier),progressionTier=tier,prerequisites=parents,isHome=(tier==1),baseEnemyPower=10 if tier==1 else 15+tier*tier*3,enemyElement=element,bossId=key+'-warden',bossDisplayName=bossname,bossSource='Project authored awakened adversary',bossFamilyId=roster[0]['familyId'],hub=scene,backdrop=scene,stageEnemies=roster,bossVisual=roster[0]['visual'],stages=[])
    request=dict(regionId=key,map=scene['mapName'],worldX=x,worldY=y,worldZ=z,halfExtent=400 if key=='elwynn-forest' else 180,source='MaNGOS Zero vanilla game_tele: '+tele)
    requests.append(request)
    for t in chapter['stageTemplates']:
        waveids = [roster[0]['id'],roster[0]['id'],roster[1]['id']]
        if t['kind']=='boss': waveids[0]=chapter['bossId']
        chapter['stages'].append(dict(number=t['number'],roster=[r['id'] for r in roster],waves=[dict(number=w+1,enemies=waveids) for w in range(t['waveCount'])],arena=dict(arenaIndex=t['number']-1,worldX=x,worldY=y,worldZ=z,viewYawDegrees=0,source='Pending local region survey')))
    manifestpath=ROOT/'_work/packs'/key/'manifest.json'
    if manifestpath.exists():
        manifest=json.loads(manifestpath.read_text(encoding='utf-8-sig'))
        asset=next(a for a in manifest['assets'] if a['id']==scene['assetId'])
        # Pack object path is content-addressed; read its manifest binding.
        regionpath=manifestpath.parent / asset['objectPath']
        region=json.loads(regionpath.read_text(encoding='utf-8-sig'))
        ranked=sorted(enumerate(region['arenas']),key=lambda p:(p[1]['viewObstruction'],p[1]['score']))
        if len(ranked)<len(chapter['stages']): raise ValueError(key+': insufficient surveyed arenas')
        for stage,(ai,arena) in zip(chapter['stages'],ranked):
            wx,wy,wz=arena['world']
            stage['arena']=dict(arenaIndex=ai,worldX=wx,worldY=wy,worldZ=wz,viewYawDegrees=arena['viewYawDegrees'],source=key+' region survey')
    elif '--require-surveys' in sys.argv: raise ValueError('Missing region pack: '+key)
    pools(chapter);newzones.append(chapter)
zones['zones']=newzones
items['regularLootPools']=newregular; items['bossLootPools']=newboss
write('content/zones/zones.json',zones);write('content/items/elwynn-northshire-items.json',items)
difficulties=read('content/rules/difficulties.json'); difficulties['difficulties']['heroic']['enabled']=True
write('content/rules/difficulties.json',difficulties)
write('content/planning/campaign-regions.json',dict(schemaVersion=1,coordinateReference='https://github.com/mangoszero/database/blob/master/World/Setup/FullDB/game_tele.sql',referenceSha256=hashlib.sha256(reference.read_bytes()).hexdigest(),regions=requests))
print(f'Authored {len(newzones)} chapters, {sum(len(z["stages"]) for z in newzones)} stages, 3 difficulties, 2 starting homes.')
