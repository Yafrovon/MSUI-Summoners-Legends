"""Write editable boss skill definitions alongside their source-mapped floor contracts."""
from pathlib import Path
import json
ROOT=Path(__file__).resolve().parents[1]
def read(p):return json.loads((ROOT/p).read_text(encoding='utf-8-sig'))
path='content/rules/dungeon-encounters.json';data=read(path)
def effect(id,chance,turns,magnitude=None):
    x=dict(effectId=id,chancePercent=chance,applyTo='target',durationTurns=turns)
    if magnitude is not None:x['magnitude']=magnitude
    return x
def attack(id,name,slot,multiplier,source,spell,icon,cooldown=0,flat=0,effects=None):
    return dict(id=id,displayName=name,slot=slot,referenceSkillId=source,sourceSpellId=spell,icon='Interface\\Icons\\'+icon,
        delivery='spell',cooldownTurns=cooldown,hitCount=1,target=dict(scope='allEnemies',count=1),
        damage=dict(stat='attack',multiplierPercent=multiplier,flatBonus=flat,perHit=True),effects=effects or [])
giant=[attack('boss-rockslide','Cavern Collapse',1,540,1783,78,'Ability_Warrior_PunishingBlow',effects=[effect('stun',25,1)]),
       attack('boss-earthquake','Great Earthquake',2,810,1788,6673,'Ability_Warrior_WarCry',cooldown=4,flat=120,effects=[effect('speed-down',100,3)])]
dragon=[attack('boss-dragon-roar','Enraged Flame',1,340,1795,133,'Spell_Fire_FlameBolt',effects=[effect('continuous-damage',100,3,5)])]
lich=[attack('boss-exploit-soul','Soul Siphon',1,250,1862,686,'Spell_Shadow_ShadowBolt'),
      dict(id='boss-imprison-soul',displayName='Imprison Soul',slot=2,referenceSkillId=1867,sourceSpellId=605,icon='Interface\\Icons\\Spell_Shadow_Possession',delivery='spell',hitCount=1,cooldownTurns=4,target=dict(scope='singleEnemy',count=1),effects=[])]
source=read('content/families/families.json')['families'][0]['source']
source['sourceTable']='SWARFARM archived boss skills; Azeroth spell presentation mapping'
data['kits']={kind:dict(id='boss-'+kind,displayName=kind.title(),source=source,skills=skills) for kind,skills in [('giant',giant),('dragon',dragon),('lich',lich)]}
for floor in data['floors']:
    floor['boss'].update(counterMultiplierPercent=800,disasterMultiplierPercent=2400,disasterFlatDamage=720)
(ROOT/path).write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
