"""Export current authored data and exact acquisition relationships; never reads a player save.
Run: python scripts/export-game-atlas.py
"""
import csv, hashlib, json, shutil
from collections import Counter, defaultdict
from datetime import datetime, timezone
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]; C=ROOT/'content'; OUT=ROOT/'docs/data/game-atlas'
OUT.mkdir(parents=True,exist_ok=True)
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def write(name,value):
 p=OUT/name;p.parent.mkdir(parents=True,exist_ok=True);p.write_text(json.dumps(value,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
raw={}
for folder in ['rules','items','families','skills','zones','starter','visuals','planning']:
 for p in (C/folder).rglob('*.json'):
  if folder=='planning' and 'authoring' in p.parts:continue
  key=p.relative_to(C).as_posix();raw[key]=read(p);write('raw/'+key,raw[key])
items=raw['items/elwynn-northshire-items.json'];zones=raw['zones/zones.json']['zones'];rules=raw['rules/alpha-progression.json'];difficulty=raw['rules/difficulties.json']['difficulties'];training=raw['rules/training.json'];summons=raw['rules/summoning.json'];account=raw['rules/account-services.json'];gear=raw['rules/gear-systems.json'];activities=raw['rules/activities.json'];families=raw['families/families.json']['families'];kits=raw['skills/skills.json']['kits'];worldboss=raw['rules/world-boss.json'];selection=raw['rules/selection-summoning.json']
nodes={};edges=[];stages=[];sources=[]
def node(id,kind,name,**data):
 if id not in nodes:nodes[id]=dict(id=id,kind=kind,name=name,**data)
 return id
def material(id):return node('item:'+id,'currency' if id in ['gold','glory','guild-points','ancient-coins'] else 'material',id.replace('-',' ').title(),itemId=id)
def source(id,kind,name,**data):
 key=node('source:'+id,kind,name,**data);sources.append(nodes[key]);return key
def edge(a,b,relationship,**data):edges.append(dict(source=a,target=b,relationship=relationship,**data))
def reward(src,mat,count=1,**data):edge(src,material(mat),'produces',quantity=count,**data)
def cost(src,mat,count=1,**data):edge(material(mat),src,'consumes',quantity=count,**data)
for item in items['items']:node('item:'+item['id'],'gear',item['displayName'],**{k:v for k,v in item.items() if k not in ['id','displayName']},itemId=item['id'],unlockTier=rules['gearSlotUnlockTiers'].get(item['slot'],1))
for x in raw['visuals/item-icons.json']['materials']:material(x['id'])
regular={x['id']:x['candidatesBySlot'] for x in items['regularLootPools']};boss={x['id']:x['candidatesBySlot'] for x in items['bossLootPools']}
for z in zones:
 zid=node('zone:'+z['id'],'zone',z['displayName'],tier=z['progressionTier'],prerequisites=z.get('prerequisites',[]),hub=z['hub'],enabled=z['enabled'])
 for parent in z.get('prerequisites',[]):edge('zone:'+parent,zid,'unlocks',condition='Clear prerequisite chapter final stage on Normal; all parents required.')
 for t,st in zip(z['stageTemplates'],z['stages']):
  for d,band in difficulty.items():
   if not band['enabled']:continue
   db=band['bossDrops' if t['kind']=='boss' else 'regularDrops'];pool=boss[z['bossLootPoolId']] if t['kind']=='boss' else {t['targetSlot']:regular[z['regularLootPoolId']][t['targetSlot']]}
   gold=round((rules['stageGoldBase']+t['number']*rules['stageGoldPerStage']+(z['progressionTier']-1)*rules['stageGoldPerTier'])*(rules.get(d+'GoldMultiplier',1)))
   xp=round((rules['stageExperienceBase']+t['number']*rules['stageExperiencePerStage']+(z['progressionTier']-1)*rules['stageExperiencePerTier'])*rules.get(d+'ExperienceMultiplier',1))
   sid=source(f"stage:{z['id']}:{d}:{t['number']}",'campaign-stage',f"{z['displayName']} {t['number']} • {d}",zoneId=z['id'],number=t['number'],difficulty=d,waveEnemyCounts=[len(w['enemies']) for w in st['waves']],waves=st['waves'],arena=st['arena'],targetSlot=t['targetSlot'],gold=gold,sharedExperience=xp,dropBand=db,gearSetIds=[x['id'] for x in gear['sets']],condition='Victory. Previous stage on same difficulty; all prerequisite chapter finales on Normal. Hard requires own Normal finale; Heroic requires own Hard finale.',sourceCode='rules-source/Encounters.cs; Loot.cs; CampaignRewards.cs')
   edge(zid,sid,'contains');reward(sid,'gold',gold);stages.append(nodes[sid])
   for slot,candidates in pool.items():
    counts=Counter(candidates)
    for item,multiplicity in counts.items():edge(sid,'item:'+item,'produces',quantity=1,probability=multiplicity/(len(pool)*len(candidates)),probabilityFormula=f'{multiplicity}/({len(pool)} eligible slots × {len(candidates)} candidates in slot)',condition='Conditional on victory; exactly one gear item. Stars uniform inclusive; quality weighted; set uniform across all gameplay sets.',dropBand=db)
for a in activities['activities']:
 aid=node('activity:'+a['id'],'activity',a['displayName'],activityKind=a['kind'],**{k:v for k,v in a.items() if k not in ['id','displayName','kind']})
 if a['kind']=='worldBoss':continue # Its score service bypasses ordinary victory loot.
 for floor in range(1,a['floors']+1):
  for d in (['normal','hard'] if a['kind']=='tower' else ['normal']):
   sid=source(f"activity:{a['id']}:{d}:{floor}",'activity-floor',f"{a['displayName']} {floor} • {d}",activityId=a['id'],floor=floor,difficulty=d,minimumTeamLevel=a.get('minimumTeamLevel',1),teamSize=a['teamSize'],prerequisiteZone=a.get('prerequisiteZone'),scene=a.get('scene'),condition='All team members meet minimum level. Previous floor cleared, except arena. Tower progress/rewards reset by UTC month; rewards only on first clear in that month/difficulty.',sourceCode='rules-source/Encounters.cs; Activities.cs')
   edge(aid,sid,'contains');reward(sid,'gold',a['goldReward'])
   nodes[sid]['sharedExperience']=a['experienceReward'];nodes[sid]['experienceRule']='Integer division by participating profile team count.'
   if a.get('materialReward'):reward(sid,a['materialReward'],a['materialCount'],probability=1,condition='Victory; tower first clear only.')
   if a['kind']=='tower' and floor%10==0:reward(sid,'mystical-scroll',1,probability=1,condition='First clear of this floor/month/difficulty only.')
   if a['gearDrop']:
    low=min(5,max(1,1+floor//2));nodes[sid]['gearRoll']=dict(stars=[low,min(6,low+1)],qualities=['uncommon','rare','epic','legendary'],qualityProbability=.25,setIds=a['gearSets'] or [x['id'] for x in gear['sets']],definitionSelection='Uniform among all definitions with unlocked gear slots; not a dungeon-specific item table.')
    for item in items['items']:edge(sid,'item:'+item['id'],'produces',quantity=1,probability=None,probabilityFormula='1 / count(GearProgression.AvailableItems(profile, content))',condition=f"Victory and item slot unlocked. {item['slot']} needs accessible tier {rules['gearSlotUnlockTiers'].get(item['slot'],1)} chapter.")
for rank in worldboss['ranks']:
 sid=source('world-boss:'+rank['id'],'world-boss-rank','Azuregos • '+rank['id'],minimumScore=rank['minimumScore'],formula=worldboss,condition='Highest rank whose minimum score is met; claimed through WorldBossService.Settle. No combat-loot roll or gear reward.',sourceCode='rules-source/WorldBoss.cs')
 reward(sid,'gold',rank['gold'])
 for m,n in rank['materials'].items():reward(sid,m,n)
for rank in activities['arenaRanks']:
 sid=source('arena-week:'+rank['id'],'weekly-reward','Arena week • '+rank['id'],minimumPeakRating=rank['minimumRating'],condition='Completed ISO UTC week, best achieved rank, once per week.',sourceCode='rules-source/ArenaRewards.cs');reward(sid,'gold',rank['weeklyGold']);reward(sid,'glory',rank['weeklyGlory'])
for m in account['milestones']:
 sid=source('milestone:'+m['id'],'milestone',m['name'],requirement=m,condition='Claim once after threshold is met.',sourceCode='rules-source/AccountServices.cs');reward(sid,'gold',m['reward']['gold'])
 for k,v in m['reward']['materials'].items():reward(sid,k,v)
for offer in summons['offers']:
 sid=source('merchant:'+offer['id'],'merchant',offer['displayName'],vendor='Material Merchant',condition='Unlimited purchases when affordable.',sourceCode='rules-source/Summoning.cs');cost(sid,'gold',offer['goldCost']);reward(sid,offer['materialId'],offer['quantity'])
for offer in account['offers']:
 sid=source('vendor:'+offer['id'],'vendor',offer['name'],offer=offer,rotationHours=account['rotationHours'],rotatingSlots=account['rotatingSlots'],condition='Stock resets each UTC epoch-aligned rotation period. Rotating offers must be in that period’s seeded shuffle selection.',sourceCode='rules-source/AccountServices.cs');cost(sid,offer['currency'],offer['cost']);reward(sid,offer['material'],offer['quantity'])
sid=source('new-game','starting-grant','New game',sourceCode='rules-source/ProfileActions.cs');reward(sid,'gold',rules['startingGold'])
for k,v in summons['starterMaterials'].items():reward(sid,k,v)
for item in items['items']:
 sid=source('craft:'+item['id'],'crafting','Craft '+item['displayName'],slot=item['slot'],unlockTier=rules['gearSlotUnlockTiers'].get(item['slot'],1),stars=[4,6],qualities=['rare','epic','legendary'],qualityProbability=1/3,setSelection='Player chooses any authored gameplay set.',sourceCode='rules-source/GearSystems.cs');cost(sid,'gold',gear['craftGoldCost']);cost(sid,'arcane-dust',gear['craftDustCost']);edge(sid,'item:'+item['id'],'produces',quantity=1,probability=1)
 sid=source('salvage:'+item['id'],'salvage','Salvage '+item['displayName'],condition='Item must be unequipped and unlocked; consumed permanently.',sourceCode='rules-source/GearSystems.cs');edge('item:'+item['id'],sid,'consumes',quantity=1);reward(sid,'arcane-dust',None,quantityFormula='stars × (qualityIndex + 1); Common=0, Uncommon=1, Rare=2, Epic=3, Legendary=4')
 sid=source('sell:'+item['id'],'sale','Sell '+item['displayName'],condition='Unequipped and unlocked; enters bounded buyback list.',sourceCode='rules-source/GearSystems.cs');edge('item:'+item['id'],sid,'consumes',quantity=1);reward(sid,'gold',None,quantityFormula=f"{rules['saleGoldPerStar']} × stars × (upgradeLevel + 1)")
for id,mat,gold in [('gem','enchanting-gem',gear['gemGoldCost']),('grind','grindstone',gear['grindGoldCost'])]:
 sid=source(id,'refinement',id.title()+' an existing substat',rules=gear,sourceCode='rules-source/GearSystems.cs');cost(sid,mat);cost(sid,'gold',gold)
for upgrade in account['upgrades']:
 for level,n in enumerate(upgrade['costs'],1):
  sid=source(f"upgrade:{upgrade['id']}:{level}",'account-upgrade',f"{upgrade['name']} Lv {level}",upgrade=upgrade,level=level,sourceCode='rules-source/AccountServices.cs');cost(sid,upgrade['currency'],n)
members=[];skillups=[]
for f in families:
 for m in f['members']:
  grade=m.get('naturalGrade',f['naturalGrade']);mid=node('member:'+m['id'],'summon',m['displayName'],familyId=f['id'],naturalGrade=grade,element=m['element'],skillKitId=m['skillKitId']);members.append(dict(m, familyId=f['id'],naturalGrade=grade,startingWeaponId=f.get('startingWeaponId')))
  if f.get('startingWeaponId'):edge(mid,'item:'+f['startingWeaponId'],'grants-starting-weapon',quantity=1,stars=1,quality='common',upgradeLevel=0,condition='Once per claimed summon. Main hand empty, inventory has capacity; automatically equipped. No gameplay set on starter grant.')
  if m['id'] in training['awakenings']:
   sid=source('awaken:'+m['id'],'awakening','Awaken '+m['displayName'],memberId=m['id'],resultName=m['awakenedName'],growth=training['awakenings'][m['id']],condition='Claimed, unawakened summon. Cost uses natural grade, not evolved grade.',sourceCode='rules-source/Summoning.cs');cost(sid,'gold',grade*summons['awakeningGoldPerNaturalGrade']);cost(sid,'essence-common',grade*summons['awakeningCommonEssencePerNaturalGrade']);cost(sid,'essence-'+m['element'],grade*summons['awakeningElementEssencePerNaturalGrade']);edge(sid,mid,'awakens')
  sid=source('pieces:'+m['id'],'piece-summon','Assemble '+m['displayName'],sourceCode='rules-source/SummonTraining.cs');cost(sid,'pieces-'+m['id'],training['piecesByNaturalGrade'][grade-1]);edge(sid,mid,'produces',quantity=1)
for kit in kits:
 for skill in kit['skills']:
  skillups.append(dict(skillId=skill['id'],kitId=kit['id'],name=skill['displayName'],slot=skill['slot'],baseSkill=skill,maxLevel=len(training['skills'][skill['id']])+1,steps=[dict(level=i+2,**step) for i,step in enumerate(training['skills'][skill['id']])],provenance='Archived source skill upgrades where referenceSkillId is present; project-authored/adapted otherwise. Elemental heal variants retain their recovery component.',recoveryFormula='floor(maxHP × baseHealingPercent × (100 + sumRecoveryBonusPercent) / 10000)',damageFormula='Runtime DamageBonusPercent adds all trained damage steps before CombatMath damage calculation.'))
sid=source('skill-up','training','Raise a random unfinished skill',condition='One tome raises one randomly selected unfinished skill by one step. Same-family fed duplicates each grant one step. No spend when all skills complete.',sourceCode='rules-source/SummonTraining.cs');cost(sid,'training-tome',1)
for f in training['fusions']:
 sid=source('fusion:'+f['id'],'fusion',f['displayName'],ingredients=f['ingredients'],sourceCode='rules-source/SummonTraining.cs');cost(sid,'gold',f['goldCost']);edge(sid,'member:'+f['resultMemberId'],'produces',quantity=1)
 for ingredient in f['ingredients']:edge('member:'+ingredient['memberId'],sid,'consumes',quantity=1,requirements=ingredient)
for pool in summons['pools']:
 sid=source('summon:'+pool['id'],'summoning',pool['displayName'],pool=pool,condition='Enabled pool; sufficient gold and one scroll; inventory/shrine capacity.',sourceCode='rules-source/Summoning.cs');cost(sid,'gold',pool['goldCost']);cost(sid,pool['materialId'],1)
 total=sum(g['weight'] for g in pool['grades']);prob=defaultdict(float)
 bands=pool.get('outcomeBands') or [dict(grade=g['grade'],weight=g['weight'],elements=pool['elements']) for g in pool['grades']]
 for band in bands:
  eligible=[m for m in members if m['naturalGrade']==band['grade'] and m['element'] in band['elements']]
  for m in eligible:prob[m['id']]+=band['weight']/total/len(eligible)
 for m,p in prob.items():edge(sid,'member:'+m,'produces',quantity=1,probability=p,condition='Base chance before hard pity; grade/band weighted, member uniform among eligible members. No duplicate protection.')
for id,mat,gold,count in [('divination',selection['choiceMaterial'],selection['choiceGoldCost'],1),('exclusive',selection['exclusiveMaterial'],selection['exclusiveGoldCost'],selection['exclusiveStoneCost'])]:
 sid=source(id,'special-summoning',id.title()+' summoning',rules=selection,condition='Dynamic choice/rotation eligibility; see SelectionSummoning.cs. Do not present ordinary-pool per-member rates as exclusive rates.',sourceCode='rules-source/SelectionSummoning.cs');cost(sid,mat,count);cost(sid,'gold',gold)
# Include every currency sink and concrete dungeon formations, beyond drop edges.
sid=source('gear-enhancement','enhancement','Enhance owned gear',maximumLevel=raw['rules/gear-roll-tables.json']['maximumUpgradeLevel'],condition='Deterministic enhancement, no failure chance; the item must be eligible.',sourceCode='rules-source/ProfileActions.cs; Gear.cs')
cost(sid,'gold',None,quantityFormula=f"{rules['upgradeGoldPerStar']} × stars × sum(nextLevel..targetLevel)")
sid=source('feed-experience','training','Feed summons for experience',experienceByGrade=training['feedExperienceByGrade'],condition='Distinct, claimed, unprotected fodder outside the team; consumed equipment returns to the backpack.',sourceCode='rules-source/SummonTraining.cs')
cost(sid,'gold',None,quantityFormula=f"{training['feedGoldPerGrade']} × sum(fodder current grades)")
for grade,price in enumerate(rules['evolutionGoldByGrade'],1):
 sid=source('evolve:'+str(grade),'evolution',f'Evolve grade {grade} to {grade+1}',condition=f'Claimed target below grade 6; {grade} distinct unprotected same-grade fodder outside team. Current level is preserved.',sourceCode='rules-source/ProfileActions.cs');cost(sid,'gold',price)
for f in raw['rules/dungeon-encounters.json']['floors']:
 sid=f"source:activity:{f['activityId']}:normal:{f['floor']}"
 if sid in nodes:nodes[sid].update(waveEnemyCounts=[len(w) for w in f['waves']],enemyWaves=f['waves'],bossContract=f['boss'])

# Portable PNGs already extracted from the owned client. Never fetch remote art.
pack=ROOT/'_work/packs/vanilla-spell-icons';manifest=read(pack/'manifest.json');icons={}
for a in manifest['assets']:
 if not a['id'].startswith('textures/items/'):continue
 id=a['metadata']['itemId'];target=OUT/'icons'/f'{id}.png';target.parent.mkdir(exist_ok=True);shutil.copyfile(pack/a['objectPath'],target);icons[id]=dict(path='icons/'+target.name,**a['metadata'])
for n in nodes.values():
 if n.get('itemId') in icons:n['icon']=icons[n['itemId']]
# Explicitly report things that exist but have no obtainable source.
incoming=defaultdict(list);outgoing=defaultdict(list)
for i,e in enumerate(edges):incoming[e['target']].append(i);outgoing[e['source']].append(i)
coverage=[]
for n in nodes.values():
 if n['kind'] not in ['gear','material','currency']:continue
 src=[i for i in incoming[n['id']] if edges[i]['relationship'] in ['produces','grants-starting-weapon']]
 uses=[i for i in outgoing[n['id']] if edges[i]['relationship']=='consumes']
 coverage.append(dict(id=n['id'],name=n['name'],kind=n['kind'],sourceEdgeIds=src,useEdgeIds=uses,obtainable=bool(src),hasIcon=bool(n.get('icon'))))
for e in edges:assert e['source'] in nodes and e['target'] in nodes,e
source_files=['Encounters.cs','Activities.cs','Loot.cs','GearProgression.cs','GearSystems.cs','Gear.cs','Progression.cs','CampaignRewards.cs','Summoning.cs','SummonTraining.cs','SelectionSummoning.cs','StarterEquipment.cs','AccountServices.cs','ArenaRewards.cs','WorldBoss.cs','ProfileActions.cs','AlphaRuleSet.cs','CombatMath.cs','BattleSession.cs','DungeonEncounters.cs','TowerEncounters.cs','RaidEncounters.cs','ContentModels.cs']
provenance=[]
for name in source_files:
 p=ROOT/'src/Game.Core'/name
 if not p.exists():continue
 dest=OUT/'rules-source'/name;dest.parent.mkdir(exist_ok=True);shutil.copyfile(p,dest);provenance.append(dict(path='rules-source/'+name,sha256=hashlib.sha256(p.read_bytes()).hexdigest()))
write('atlas.json',dict(schemaVersion=1,generatedUtc=datetime.now(timezone.utc).isoformat(),nodes=list(nodes.values()),edges=edges))
write('stages.json',stages);write('items.json',items['items']);write('members.json',members);write('skill-ups.json',skillups);write('item-coverage.json',coverage);write('icons.json',icons)
write('manifest.json',dict(schemaVersion=1,counts=dict(nodes=len(nodes),edges=len(edges),gear=len(items['items']),materials=sum(n['kind'] in ['material','currency'] for n in nodes.values()),members=len(members),skills=len(skillups),campaignStages=len(stages),zones=len(zones),activities=len(activities['activities'])),sourceFiles=provenance,rawContentHashes={k:hashlib.sha256(json.dumps(v,sort_keys=True).encode()).hexdigest() for k,v in raw.items()},unobtainableItems=[x['id'] for x in coverage if not x['obtainable']],itemsWithoutIcons=[x['id'] for x in coverage if not x['hasIcon']]))
with (OUT/'item-sources.csv').open('w',encoding='utf-8-sig',newline='') as f:
 w=csv.writer(f);w.writerow(['item_id','item_name','source_id','source_name','quantity','quantity_formula','probability','probability_formula','condition'])
 for e in edges:
  if e['relationship'] in ['produces','grants-starting-weapon'] and e['target'].startswith('item:'):w.writerow([e['target'],nodes[e['target']]['name'],e['source'],nodes[e['source']]['name'],e.get('quantity'),e.get('quantityFormula'),e.get('probability'),e.get('probabilityFormula'),e.get('condition',nodes[e['source']].get('condition',''))])
# Write a repeatable integrity report for consumers of this export.
import math
probability_sums=defaultdict(float)
for e in edges:
 if e['relationship']=='produces' and e.get('probability') is not None and nodes[e['source']]['kind'] in ['campaign-stage','summoning'] and (e['target'].startswith('member:') or nodes[e['target']]['kind']=='gear'):
  probability_sums[e['source']]+=e['probability']
assert all(math.isclose(v,1,abs_tol=1e-10) for v in probability_sums.values()), probability_sums
assert all((OUT/x['path']).is_file() for x in icons.values())
write('VALIDATION.json',dict(edgeEndpointsValid=True,probabilityGroups=len(probability_sums),probabilitySumsValid=True,allIconsResolve=True,
 waveLengths=sorted({len(s['waveEnemyCounts']) for s in stages}),enemyCounts=sorted({n for s in stages for n in s['waveEnemyCounts']})))

print(json.dumps(read(OUT/'manifest.json')['counts']));print('Unobtainable',len([x for x in coverage if not x['obtainable']]),'Missing icons',[x['id'] for x in coverage if not x['hasIcon']])
