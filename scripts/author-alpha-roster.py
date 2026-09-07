"""Compile editable alpha family choices into the strict runtime catalogue.

The first three slots of each named staple retain the archived first-awakening
coefficients. Element riders and fourth-slot racial techniques are Azeroth tuning.
No client assets or upstream icon images are copied into distributable content.
"""
import copy
import csv
import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
C = ROOT / 'content'
REF = C / 'references/swarfarm/2026-09-04/staples'
def read(path): return json.loads(path.read_text(encoding='utf-8-sig'))
def write(path, value): path.write_text(json.dumps(value, indent=2, ensure_ascii=False) + '\n', encoding='utf-8')
def clone(value): return copy.deepcopy(value)
spells = {int(x['id']): x for x in read(C / 'planning/authoring/spell-bindings.json')['spells']}
icon_overrides = read(C / 'planning/authoring/skill-icon-overrides.json')['icons']
plan = read(C / 'planning/family-plan.json')
families = read(C / 'families/families.json')
kits = read(C / 'skills/skills.json')
training = read(C / 'rules/training.json')
visuals = read(C / 'visuals/spell-variants.json')

# Identity, source role, natural grade, member retaining all three source skills.
choices = {
 'human-female-warrior': ('Bernard', 3, 'earth'),
 'human-male-paladin': ('Belladeon', 3, 'water'),
 'human-female-paladin': ('Konamiya', 4, 'water'),
 'orc-male-warrior': ('Sigmarus', 4, 'fire'),
 'orc-female-warrior': ('Bernard', 3, 'water'),
 'dwarf-male-priest': ('Belladeon', 3, 'light'),
 'dwarf-female-priest': ('Konamiya', 2, 'water'),
 'gnome-male-mage': ('Sigmarus', 5, 'water'),
 'gnome-female-mage': ('Lapis', 2, 'water'),
 'night-elf-male-druid': ('Shannon', 2, 'earth'),
 'night-elf-female-druid': ('Belladeon', 3, 'water'),
 'troll-male-hunter': ('Bernard', 3, 'earth'),
 'troll-female-hunter': ('Sigmarus', 4, 'water'),
 'tauren-male-shaman': ('Konamiya', 2, 'water'),
 'tauren-female-shaman': ('Shannon', 3, 'earth'),
 'undead-male-warlock': ('Sigmarus', 5, 'fire'),
 'undead-female-warlock': ('Belladeon', 4, 'dark'),
 'undead-male-rogue': ('Bernard', 3, 'earth'),
 'undead-female-rogue': ('Sigmarus', 4, 'fire'),
}
# Spell IDs are looked up in the installed vanilla DBC export, including icons.
class_spells = {
 'Warrior': [78, 7386, 6673, 871], 'Paladin': [20271, 853, 635, 1022],
 'Priest': [585, 527, 596, 17], 'Mage': [133, 116, 1449, 1463],
 'Druid': [5176, 770, 740, 22812], 'Hunter': [75, 1978, 5118, 19263],
 'Shaman': [403, 8042, 1064, 974], 'Warlock': [686, 172, 5740, 6789],
 'Rogue': [1752, 53, 5171, 5277],
}
def eff(effect, chance=100, turns=None, magnitude=None, apply='target'):
    return dict(effectId=effect, chancePercent=chance, durationTurns=turns, magnitude=magnitude, applyTo=apply, perHit=False)

def mechanics(name, slot):
    if name == 'Lapis':
        return [dict(mult=50,hits=3,finalHitAllEnemies=True,finalHitMultiplierPercent=400,effects=[eff('attack-bar-decrease',50,magnitude=25)|dict(perHit=True)]),
          dict(mult=190,hits=4,seekLowestHealth=True,effects=[eff('defense-down',70,2)|dict(perHit=True)]),
          dict(mult=400,scope='allEnemies',drainDamagePercent=100,effects=[eff('attack-bar-absorb',magnitude=25)])][slot]
    if name == 'Shannon':
        return [dict(mult=360, flat=20, effects=[eff('glancing-rate-up',50,2)]),
          dict(mult=210, scope='allEnemies', effects=[eff('speed-down',80,2)]),
          dict(scope='allAllies', effects=[eff('attack-up',turns=3),eff('defense-up',turns=3)])][slot]
    if name == 'Belladeon':
        return [dict(mult=370,effects=[eff('defense-down',turns=2)]),
          dict(mult=550,effects=[eff('strip-beneficial',magnitude=0)]),
          dict(scope='allAllies',effects=[eff('attack-bar-increase',magnitude=30),eff('heal',magnitude=30)])][slot]
    if name == 'Bernard':
        return [dict(mult=100,speedOffset=90,speedDivisor=55),
          dict(mult=510,effects=[eff('attack-down',turns=2),eff('defense-down',turns=2)]),
          dict(scope='allAllies',effects=[eff('attack-bar-increase',magnitude=30),eff('speed-up',turns=2)])][slot]
    if name == 'Konamiya':
        return [dict(mult=370,flat=-15,effects=[eff('stun',24,1)]),
          dict(scope='singleAlly',effects=[eff('attack-bar-increase',magnitude=100),eff('attack-up',turns=1)]),
          dict(scope='allAllies',effects=[eff('cleanse',magnitude=0),eff('heal',magnitude=15)])][slot]
    return [dict(mult=420,effects=[eff('stun',18,1)]),
      dict(mult=450,targetMaxHealthPercent=8,effects=[eff('freeze',turns=1)]),
      dict(mult=330,targetMaxHealthPercent=15,scope='allEnemies',effects=[eff('attack-down',turns=2),eff('freeze',turns=1)])][slot]

def stats(monster):
    return dict(maxHealth=monster['max_lvl_hp'], attack=monster['max_lvl_attack'], defense=monster['max_lvl_defense'],
      speed=monster['speed'], critRate=monster['crit_rate'], critDamage=100+monster['crit_damage'],hit=monster['accuracy'],resistance=monster['resistance'])

new_ids = {'family-'+x for x in choices}
removed_kits = {m['skillKitId'] for f in families['families'] if f['id'] in new_ids for m in f['members']}
removed_skills = {s['id'] for k in kits['kits'] if k['id'] in removed_kits for s in k['skills']}
families['families'] = [f for f in families['families'] if f['id'] not in new_ids]
kits['kits'] = [k for k in kits['kits'] if k['id'] not in removed_kits]
visuals['variants'] = [v for v in visuals['variants'] if v['familyId'] not in new_ids]
training['skills'] = {k:v for k,v in training['skills'].items() if k not in removed_skills}
ledger = []
colors = dict(fire='#e66339',water='#489de4',earth='#71af56',light='#f1d78d',dark='#af6cdb')
effect_ids = {e['id'] for e in read(C/'skills/effects.json')['effects']}
for index, family_plan in enumerate(x for x in plan['families'] if x['initialAlpha'] and x['id'] in choices):
    key = family_plan['id']; name, grade, exact = choices[key]
    reference = next(x for x in read(REF/(name.lower()+'-search.json'))['results'] if x['awaken_level']==1)
    unawakened = read(REF/f"monster-{reference['awakens_from']}.json")
    source = dict(kind='playerClass',creatureEntries=[],playerRace=family_plan['race'],playerSex=family_plan['sex'],
      playerClass=family_plan['playerClass'],sourceTable='vanilla 1.12 Spell.dbc; source mechanics in planning/semantic-kit-map.json')
    family = dict(id='family-'+key,displayName=family_plan['displayName'],naturalGrade=grade,
      archetype='attack' if name=='Sigmarus' else 'support',source=source,members=[])
    for entry in family_plan['members']:
        element=entry['element']; member_id=key+'-'+element; kit_id='kit-'+member_id
        maximum=stats(unawakened); awakened=stats(reference)
        # Family-grade differences are explicit project budget adjustments, not source facts.
        ratio = {2:.90,3:1.,4:1.08,5:1.15}[grade] / {2:.90,3:1.,4:1.08,5:1.15}[reference['natural_stars']]
        for endpoint in (maximum,awakened):
            for stat in ('maxHealth','attack','defense'): endpoint[stat]=round(endpoint[stat]*ratio)
        anchor_fraction=[.0818,.1364,.2273,.375,.6136,1][grade-1]
        base=clone(maximum)
        for stat in ('maxHealth','attack','defense'): base[stat]=round(base[stat]*anchor_fraction)
        visual=dict(assetId='models/vanilla/'+family_plan['race'].lower().replace(' ','-')+'-'+family_plan['sex'].lower(),sourceEra='vanilla',
          appearance=dict(race=family_plan['race'],sex=family_plan['sex'],skinId=0,faceId=0,hairStyleId=0,hairColorId=0,facialHairId=0),defaultAnimation='Stand')
        member=dict(id=member_id,displayName=element.capitalize()+' '+family['displayName'],awakenedName=entry['awakenedName'],
          naturalGrade=grade,element=element,stats=base,maxLevelStats=maximum,awakenedMaxLevelStats=awakened,
          referenceMonster=name,specIdentity=entry['specIdentity'],visual=visual,skillKitId=kit_id,
          referenceGrowth=dict(base=dict(hitPoints=unawakened["raw_hp"],attack=unawakened["raw_attack"],defense=unawakened["raw_defense"]),
            awakened=dict(hitPoints=reference["raw_hp"],attack=reference["raw_attack"],defense=reference["raw_defense"]),budgetMultiplier=ratio))
        family['members'].append(member)
        kit=dict(id=kit_id,displayName=member['displayName'],source=source|dict(playerSpec=entry['specIdentity']),skills=[])
        for slot in range(4):
            spell_id=class_spells[family_plan['playerClass']][slot]; spell=spells[spell_id]
            skill=dict(id='skill-'+member_id+'-'+str(slot+1),displayName=spell['name'],sourceSpellId=spell_id,icon=icon_overrides.get(str(spell_id), spell['icon']),
              slot=slot+1,cooldownTurns=4,delivery='melee' if family_plan['playerClass'] in ('Warrior','Rogue','Paladin') else 'spell',
              target=dict(scope='singleEnemy',count=1),hitCount=1,effects=[])
            if slot<3:
                upstream=read(REF/f"skill-{reference['skills'][slot]}.json")
                data=mechanics(name,slot)
                skill['hitCount']=data.get('hits',1)
                for field in ('finalHitAllEnemies','finalHitMultiplierPercent','seekLowestHealth','drainDamagePercent'):
                    if field in data: skill[field]=data[field]
                skill['referenceSkillId']=upstream['id']; skill['cooldownTurns']=upstream['cooltime'] or 0
                skill['target']['scope']=data.get('scope','singleEnemy');skill['effects']=data.get('effects',[])
                if 'mult' in data:
                    skill['damage']=dict(stat='attack',multiplierPercent=data['mult'],flatBonus=data.get('flat',0),perHit=True,
                      targetMaxHealthPercent=data.get('targetMaxHealthPercent',0),speedOffset=data.get('speedOffset',0),speedDivisor=data.get('speedDivisor',0))
                steps=[]
                for upgrade in upstream['upgrades']:
                    field={'Damage +{0}%':'damagePercent','Effect Rate +{0}%':'effectChance','Recovery +{0}%':'recoveryPercent','Cooltime Turn -{0}':'cooldownReduction'}[upgrade['effect']]
                    steps.append({field:upgrade['amount']})
                if name=='Belladeon' and slot==0: skill['unawakenedEffectChance']=50
                if name=='Shannon' and slot==2: skill['requiresAwakening']=True
                # Ordinary elements share the first two spells; slot three supplies the member rider.
                if element!=exact and slot==2:
                    rider={'fire':eff('attack-up',turns=2),'water':eff('heal',magnitude=20),'earth':eff('defense-up',turns=2),
                      'light':eff('immunity',turns=2),'dark':eff('cleanse',magnitude=0)}[element]
                    if skill['target']['scope']=='allEnemies': rider=eff({'fire':'brand','water':'speed-down','earth':'defense-down','light':'glancing-rate-up','dark':'heal-block'}[element],80,2)
                    skill['effects']=[rider]+[e for e in data.get('effects',[]) if e['effectId']=='heal' and rider['effectId']!='heal'];skill.pop('referenceSkillId',None);skill.pop('requiresAwakening',None)
            else:
                # The approved fourth slot is an explicit racial technique, separate from SW's three-slot staple.
                skill['target']['scope']='self';skill['cooldownTurns']=4+(index%2)
                racial=['shield','recovery-over-time','counterattack','immunity','defense-up','attack-up'][index%6]
                skill['effects']=[eff(racial,turns=2,magnitude=15 if racial in ('shield','recovery-over-time') else None)]
                if index%3==0: skill['effects'].append(eff('attack-bar-increase',magnitude=15+index))
                steps=[dict(cooldownReduction=1)]
            assert all(e['effectId'] in effect_ids for e in skill['effects']), skill
            training['skills'][skill['id']]=steps
            kit['skills'].append(skill)
            variant=clone(visuals['variants'][0]); variant.update(id='visual-'+member_id+'-'+str(slot+1),familyId=family['id'],memberId=member_id,
              skillId=skill['id'],sourceSpellId=spell_id,playerRace=source['playerRace'],playerSex=source['playerSex'],playerClass=source['playerClass'],element=element)
            color=colors[element]; variant['icon'].update(sourcePath=skill['icon'],targetColor=color,strength=round(.6+index*.012,3),lightnessMultiplier=round(.92+index*.012,3))
            variant['emitters'][0].update(birthColor=color,midColor=color,intensity=round(.8+index*.027+slot*.04,3),sizeMultiplier=round(.85+index*.018,3))
            visuals['variants'].append(variant)
        if grade>=3:
            leader_spell=spells[class_spells[family_plan['playerClass']][2]]
            kit['leaderSkill']=dict(displayName=family['displayName']+' Command',sourceSpellId=int(leader_spell['id']),icon=leader_spell['icon'],
              stat=['maxHealth','attack','defense','speed'][index%4],percent={3:15,4:21,5:24}[grade],condition='allAllies')
        kits['kits'].append(kit)
        training['awakenings'][member_id]=dict(healthPercent=0,attackPercent=0,defensePercent=0,speed=0,accuracy=0,resistance=0,critRate=0)
        ledger.append(dict(memberId=member_id,sourceMonster=name,sourceMonsterId=reference['id'],sourceAwakeningLevel=1,
          sourceSkills=reference['skills'],exactSourceSlots=([2,3] if element==exact else [2]) if name=='Lapis' else ([1,2,3] if element==exact else [1,2]),
          additions=('Lapis final-sweep 2.0 ATK is provisional: archived base hits are 0.5 ATK and the stronger sweep coefficient is not exposed. Absorption transfers actual removed ATB. ' if name=='Lapis' else '')+'Fourth racial technique; other elements replace non-healing slot-three effects and retain healing. Grade budget multiplier '+str(round(ratio,4)),
          sourceUrl='https://swarfarm.com/bestiary/'+reference['bestiary_slug']+'/',sourceMaximumStats=stats(reference)))
    families['families'].append(family)
    family_plan['skillMappingStatus']='runtime-source-staple-with-authored-element-and-racial-adaptations'

write(C/'families/families.json',families); write(C/'skills/skills.json',kits)
training['revision']='alpha-training-3-effective-recovery';write(C/'rules/training.json',training)
visuals['revision']='alpha-spell-art-2-expanded-roster';write(C/'visuals/spell-variants.json',visuals)
write(C/'planning/family-plan.json',plan)
write(C/'planning/semantic-kit-map.json',dict(schemaVersion=1,revision='staple-mapping-1',baseline='First awakening; no second awakening',members=ledger))
print(f"Catalogue: {len(families['families'])} families, {sum(len(f['members']) for f in families['families'])} members, {len(visuals['variants'])} presentation recipes")
