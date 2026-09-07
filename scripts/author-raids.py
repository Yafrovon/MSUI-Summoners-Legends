"""Author source-backed raid mechanics and explicitly provisional project stat tiers."""
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
def effect(name, turns=2):
    return dict(effectId=name, chancePercent=100, applyTo="target", durationTurns=turns)
def skill(key, name, source, spell, multiplier, slot=1, cooldown=0, effects=()):
    return dict(id=key, displayName=name, referenceSkillId=source, sourceSpellId=spell,
                icon="Interface\\Icons\\Spell_Fire_FlameBolt", slot=slot, cooldownTurns=cooldown,
                delivery="spell", hitCount=1, target=dict(scope="allEnemies", count=1),
                damage=dict(stat="attack", multiplierPercent=multiplier, perHit=True), effects=list(effects))
data = dict(schemaVersion=1, revision="alpha-raid-1-source-mechanics",
    sourceUrl="https://swarfarm.com/api/v2/dungeons/9007/",
    adaptationNote="Archived skills 1889/1892/1895/1898 supply 1.4 ATK breath, exponential DEF crush, 2.0 ATK roar every 16 enemy turns, and 3.0 ATK annihilation at 50% HP with two additional hits afterward. Archived R1-R5 records have empty waves: ALL floor stats, activation chances, healing per stripped buff, attack growth and phase stat growth below are provisional project tuning. One Onyxia replaces three linked heads; each party has two frontline slots and up to three backline slots. Allies and leaders remain party-local. Source effects and formulas are distinguished from Azeroth visuals.",
    frontlineSlots=2, enrageTurns=16, transitionHealthPercent=50, additionalHits=2,
    roarAttackGrowthPercent=10, healPerBuffPercent=0.1, transitionStatGrowthPercent=20,
    crushCoefficient=5.18096805633874, crushExponentialBase=0.85, crushDefenseFactor=0.01, crushOffset=1.2,
    helperGearStars=4, helperGearUpgrade=6,
    floors=[dict(floor=i+1, breathChancePercent=chance, stats=dict(maxHealth=hp, attack=atk, defense=df, speed=spd, critRate=15, critDamage=150, hit=25+i*10, resistance=30+i*10))
        for i,(hp,atk,df,spd,chance) in enumerate([(160000,750,350,115,30),(250000,1100,500,125,45),(400000,1600,650,135,60),(650000,2200,850,145,75),(1000000,3000,1100,155,100)])],
    kit=dict(id="raid-onyxia", displayName="Onyxia", source=dict(kind="creature", creatureEntries=[10184], sourceTable="Archived Chaos Beast skills; Azeroth Onyxia presentation"),
        skills=[skill("raid-breath", "Corrupting Flame", 1889, 133, 140, effects=[effect("attack-down"),effect("speed-down"),effect("oblivion")]),
                skill("raid-crush", "Wing Buffet", 1892, 7386, 100, slot=2, cooldown=3)]),
    roar=skill("raid-roar", "Bellowing Roar", 1895, 6673, 200, slot=3, effects=[effect("stun",1)]),
    transition=skill("raid-annihilation", "Deep Breath", 1898, 5740, 300, slot=4))
(ROOT/"content/rules/raid-encounters.json").write_text(json.dumps(data,indent=2)+"\n",encoding="utf-8")
path=ROOT/"content/rules/activities.json"
activities=json.loads(path.read_text(encoding="utf-8"))
raid=next(a for a in activities["activities"] if a["id"]=="onyxia-raid")
raid["enemiesPerWave"]=1
raid["helperMembers"]=["human-female-warrior-earth","human-male-paladin-light","dwarf-male-priest-light","tauren-female-shaman-water",
                       "orc-male-warrior-earth","human-female-paladin-light","dwarf-female-priest-light","tauren-male-shaman-water"]
path.write_text(json.dumps(activities,indent=2)+"\n",encoding="utf-8")
print("Authored five raid tiers, source skill contracts, and two finite helper rosters.")
