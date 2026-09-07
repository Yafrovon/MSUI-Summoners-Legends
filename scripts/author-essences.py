"""Map all six archived essence halls, preserving per-floor stats and crystal roles."""
import copy, json
from pathlib import Path
root = Path(__file__).resolve().parents[1]
ref = root / 'content/references/swarfarm/2026-09-04/essences'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def write(p, v): p.write_text(json.dumps(v, indent=2)+'\n', encoding='utf-8')
path = root / 'content/rules/dungeon-encounters.json'; data = read(path)
data['floors'] = [f for f in data['floors'] if not f['activityId'].startswith('essence-')]
roles = {1899:'lifeCrystal',1901:'shockCrystal',1903:'wardCrystal',1905:'assaultCrystal',1908:'healBlockCrystal',1909:'healingCrystal',1910:'poisonCrystal',1911:'bombCrystal',1912:'invincibleCrystal',1913:'immunityCrystal'}
halls = [('dark',295,'undead-male-warlock'),('fire',305,'undead-female-warlock'),('water',315,'gnome-female-mage'),
         ('earth',325,'night-elf-male-druid'),('common',335,'gnome-male-mage'),('light',345,'human-male-paladin')]
for element, first, family in halls:
    for floor in range(1,11):
        level = read(ref / f'levels-{first+floor-1}.json'); waves=[]
        for wi, wave in enumerate(level['waves']):
            fighters=[]
            for i, e in enumerate(wave['enemies']):
                m = read(ref / f"monsters-{e['monster']}.json")
                boss = wi == len(level['waves'])-1 and i == 0
                role = 'boss' if boss else next((roles[s] for s in m['skills'] if s in roles), 'foe') if wi == len(level['waves'])-1 else 'foe'
                attr = {'wind':'earth','pure':'earth'}.get(m['element'].lower(),m['element'].lower())
                stats = dict(maxHealth=e['hp'], attack=e['attack'], defense=e['defense'], speed=e['speed'], resistance=e['resist'],
                    critRate=min(100,(m.get('crit_rate') or 0)+e['crit_bonus']), critDamage=max(100,100+(m.get('crit_damage') or 0)-e['crit_damage_reduction']), hit=min(100,(m.get('accuracy') or 0)+e['accuracy_bonus']))
                fighters.append(dict(memberId=family+'-'+attr,stats=stats,role=role,sourceMonsterId=e['monster'],neutralAffinity=m['element'].lower()=='pure'))
            waves.append(fighters)
        data['floors'].append(dict(activityId='essence-'+element,floor=floor,sourceUrl=f'https://swarfarm.com/api/v2/levels/{first+floor-1}/',boss=dict(kind='keeper'),waves=waves))
source=copy.deepcopy(data['kits']['dragon']['source'])
def effect(id,chance=100,turns=None): return dict(effectId=id,chancePercent=chance,applyTo='target',durationTurns=turns)
def skill(id,name,sourceId,reference,slot,mult,effects,cd):
    return dict(id=id,displayName=name,sourceSpellId=sourceId,referenceSkillId=reference,icon='Interface\\Icons\\Spell_Shadow_AbominationExplosion',slot=slot,cooldownTurns=cd,delivery='spell',target=dict(scope='allEnemies',count=1),hitCount=1,damage=dict(stat='attack',multiplierPercent=mult,perHit=True,flatBonus=0),effects=effects)
data['kits']['keeper']=dict(id='boss-essence-keeper',displayName='Rift Keeper',source=source,skills=[
    skill('boss-keeper-purification','Rift Purification',133,1773,1,350,[effect('stun',25,1)],0),
    skill('boss-keeper-glare','Withering Glare',172,1778,2,600,[effect('continuous-damage',75,3)],4)])
data['revision']='archived-nine-dungeons-2026-09-04'
note=' Essence halls use archived B1–B10 stats, keeper multipliers and crystal roles. Living-party fraction interprets TARGET_WIZARD_LIFE_RATE; 25% stun, 75% glare activation and 100% crystal activation are provisional because source effect arrays are empty. Common essence uses Hall of Magic. Crystal bomb is fixed 99999 after three affected turns, heal 100%, life crystal fixed 20% target MAX HP. Keeper kill extra turn is the source passive; no player-dependent scaling.'
if note not in data['adaptationNote']: data['adaptationNote'] += note
write(path,data)
path=root/'content/rules/activities.json'; activities=read(path)
if not any(a['id']=='essence-common' for a in activities['activities']):
    a=copy.deepcopy(next(a for a in activities['activities'] if a['id']=='essence-fire'))
    a.update(id='essence-common',displayName='Arcane Confluence',location='Deadwind Pass — leyline breach',bossName='Keeper of the Confluence',
        materialReward='essence-common',enemyMembers=['gnome-male-mage-earth','gnome-male-mage-water','gnome-male-mage-dark'])
    a['scene']=copy.deepcopy(next(a for a in activities['activities'] if a['id']=='trial-medivh')['scene'])
    activities['activities'].insert(8,a)
for a in activities['activities']:
    if a['kind']=='elemental':
        a['waves']=3
        a['bossImmuneEffects']=['stun','freeze','sleep','provoke','silence','oblivion']
        # Essence guardians retain damage-over-time vulnerability: cleanse/strip/heal-block teams matter.
activities['revision']='alpha-activities-2-six-essence-halls'
write(path,activities)
path=root/'content/skills/effects.json'; effects=read(path)
if not any(e['id']=='delayed-bomb' for e in effects['effects']):
    bomb=copy.deepcopy(next(e for e in effects['effects'] if e['id']=='continuous-damage'))
    bomb.update(id='delayed-bomb',displayName='Living Bomb',behavior='delayedBomb',defaultDurationTurns=3,magnitude=99999,magnitudeUnit='flat',maxStacks=1,
        description='Explodes after three affected turns. Cleanse removes it; immunity prevents application. Fixed damage ignores defense.')
    effects['effects'].append(bomb)
write(path,effects)
print('Authored 60 essence floors, keeper kit, crystals and common-essence activity.')
