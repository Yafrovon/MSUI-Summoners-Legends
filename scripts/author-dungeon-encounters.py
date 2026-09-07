"""Map every archived B1-B10 wave's stats into authored Azeroth encounters."""
from pathlib import Path
import json, urllib.request
ROOT=Path(__file__).resolve().parents[1]
def read(p):return json.loads((ROOT/p).read_text(encoding='utf-8-sig'))
def write(p,x):(ROOT/p).write_text(json.dumps(x,indent=2)+'\n',encoding='utf-8')
floors=[]
roles={1417:'attackCrystal',1420:'defenseCrystal',1440:'poisonCrystal',1441:'immunityCrystal'}
members={'deadmines':['orc-male-warrior-earth','dwarf-female-priest-earth','troll-male-hunter-earth'],
         'blackrock-spire':['orc-female-warrior-fire','undead-male-warlock-fire','undead-female-warlock-fire'],
         'scholomance':['undead-male-warlock-dark','undead-female-rogue-dark','undead-male-rogue-dark']}
for activity,first,kind in [('deadmines',355,'giant'),('blackrock-spire',365,'dragon'),('scholomance',375,'lich')]:
    for floor in range(1,11):
        source=read(f'content/references/swarfarm/2026-09-04/level-{first+floor-1}.json')
        waves=[]
        for wi,wave in enumerate(source['waves']):
            fighters=[]
            for i,enemy in enumerate(wave['enemies']):
                monster_path=f"content/references/swarfarm/2026-09-04/monster-{enemy['monster']}.json"
                if not (ROOT/monster_path).exists():
                    raise FileNotFoundError("Archive the required SWARFARM reference before authoring: " + monster_path)
                monster=read(monster_path)
                boss=wi==len(source['waves'])-1 and i==0
                role='boss' if boss else roles.get(enemy['monster'],'foe') if wi==len(source['waves'])-1 else 'foe'
                stats=dict(maxHealth=enemy['hp'],attack=enemy['attack'],defense=enemy['defense'],speed=enemy['speed'],resistance=enemy['resist'],critRate=min(100,(monster.get('crit_rate') or 0)+enemy['crit_bonus']),critDamage=max(100,100+(monster.get('crit_damage') or 0)-enemy['crit_damage_reduction']),hit=min(100,(monster.get('accuracy') or 0)+enemy['accuracy_bonus']))
                source_element=str(monster['element']).lower()
                element={'wind':'earth','pure':'earth'}.get(source_element,source_element)
                member=members[activity][0 if boss else 1+i%2].rsplit('-',1)[0]+'-'+element
                fighters.append(dict(memberId=member,stats=stats,role=role,sourceMonsterId=enemy['monster'],neutralAffinity=source_element=='pure'))
            waves.append(fighters)
        floors.append(dict(activityId=activity,floor=floor,sourceUrl=source['url'],boss=dict(kind=kind,counterHits=7,barrierHits=min(7,3+(floor-1)//2),speedCap=130,rageHealthPercent=30,rageAttackPercent=100,damagePerDebuffPercent=30,drainPercent=50,attackGrowthPercent=5,destroyPercent=30,revivePercent=50,reviveCooldown=9,releaseHealthPercent=50),waves=waves))
write('content/rules/dungeon-encounters.json',dict(schemaVersion=1,revision='six-inscription-dungeons-2026-09-07',maximumFloorHealthAttackScale=.7,adaptationNote='All wave stats copied from archived SWARFARM levels. Source boss formulas and tower roles; Azeroth models and regular kits are adaptations. Barrier floor curve, 25% rockslide stun, 100% rage attack, 30% per-debuff damage and 5% lich attack growth are explicit provisional project coefficients. These are not claimed verified SW numerical constants.',floors=floors))
a=read('content/rules/activities.json')
for activity in a['activities']:
    if activity.get('benchmarkActivityId'):
        activity['waves']=4
write('content/rules/activities.json',a)
import runpy
runpy.run_path(str(ROOT/'scripts/author-boss-kits.py'))
print('Authored 30 dungeon floors with complete benchmark waves and editable boss kits.')
