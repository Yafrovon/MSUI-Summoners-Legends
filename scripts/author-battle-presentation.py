"""Author every catalogue action by source ability, then adapt to its SW target role.
Run after roster authoring. Contains recipes only; never edits client assets.
"""
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
path = ROOT / 'content/visuals/spell-variants.json'
data = json.loads(path.read_text(encoding='utf-8-sig'))
kits_path = ROOT / 'content/skills/skills.json'
kits = json.loads(kits_path.read_text(encoding='utf-8-sig'))
skills = {s['id']: s for k in kits['kits'] for s in k['skills']}
shoot = {75, 1978}
throws = {4164, 6510, 7272}
shouts = {6673, 8715, 99}
channels = {5143, 740, 5740, 1064}
auras = {871, 1022, 17, 1463, 22812, 5118, 19263, 974, 5171, 5277, 4149}
magic = {20271, 635, 853, 26573}
for v in data['variants']:
    s = skills[v['skillId']]
    source = s['sourceSpellId']
    scope = s['target']['scope']
    ally = scope in ('self', 'singleAlly', 'allAllies')
    style = ('shoot' if source in shoot else 'throw' if source in throws else
             'shout' if source in shouts else 'channel' if source in channels else
             'aura' if source in auras else 'cast' if source in magic or s['delivery'] == 'spell' else
             'sweep' if scope == 'allEnemies' else 'melee')
    if ally and style in ('melee', 'sweep', 'shoot', 'throw'):
        style = 'aura'
    if s.get('isPassive'):
        style = 'aura'
    # These labels drive presentation only; SW damage/target/effect definitions stay authored.
    s['delivery'] = 'ranged' if style in ('shoot', 'throw') else 'melee' if style in ('melee', 'sweep') else 'spell'
    if source == 974 and s['displayName'] == 'zzDONOTREUSE':
        s['displayName'] = 'Earth Ward'
    omni = ally or scope == 'allEnemies' or style in ('shout', 'aura')
    animations = (['AttackBow', 'AttackRifle', 'AttackThrown', 'SpellCastDirected', 'AttackUnarmed', 'Stand'] if style == 'shoot' else
                  ['AttackThrown', 'SpellCastDirected', 'AttackUnarmed', 'Stand'] if style == 'throw' else
                  ['Attack1H', 'Attack2H', 'Attack2HL', 'AttackUnarmed', 'Stand'] if style in ('melee', 'sweep') else
                  ['EmoteShout', 'SpellCastOmni', 'SpellCastDirected', 'AttackUnarmed', 'Stand'] if style == 'shout' else
                  ['SpellCastOmni', 'SpellCastDirected', 'Stand'] if omni else
                  ['SpellCastDirected', 'SpellCastOmni', 'Stand'])
    special = {78: 'Special1H', 53: 'Attack1HPierce', 8676: 'Attack1HPierce',
               6673: 'BattleRoar', 8715: 'BattleRoar', 99: 'BattleRoar', 2577: 'EmoteWork', 6343: 'SpellCastOmni'}
    if source in special and style in ('melee', 'sweep', 'shout'):
        animations.insert(0, special[source])
    v['action'] = dict(style=style, animations=animations, windup=.42 if style == 'channel' else .32,
                       hitSpacing=.26, recovery=.32, runSpeed=16, projectileSeconds=.28)
    # Arcane Missiles' wrapper has no directly exported effect; use the local bolt's
    # source geometry/emitters with this member's elemental recipe, per phase.
    v['phaseSources'] = {phase: 686 for phase in ('precast', 'cast', 'travel', 'impact')} if source == 5143 else {}
    # In-game audit: large overlapping head glows obscured the healed model.
    # Derive from the unchanged travel recipe so repeated authoring is idempotent.
    if source in (635, 596):
        base = dict(next(e for e in v['emitters'] if e['phase'] == 'travel'))
        base.update(phase='impact', intensity=round(base['intensity'] / .85, 4),
                    sizeMultiplier=round(base['sizeMultiplier'] / .85, 4))
        count, large = (12, set(range(6, 12))) if source == 635 else (6, {2, 3, 4})
        v['emitters'] = [e for e in v['emitters'] if e['phase'] != 'impact']
        for index in range(count):
            e = dict(base, emitterIndex=index)
            e['intensity'] = round(base['intensity'] * (.5 if index in large else .8), 4)
            if index in large:
                e['sizeMultiplier'] = round(base['sizeMultiplier'] * .32, 4)
                e['emissionRateMultiplier'] = round(base['emissionRateMultiplier'] * .3, 4)
                e['lifetimeMultiplier'] = round(base['lifetimeMultiplier'] * .65, 4)
            v['emitters'].append(e)

data['revision'] = 'alpha-battle-choreography-1'
path.write_text(json.dumps(data, indent=2) + '\n', encoding='utf-8')
kits_path.write_text(json.dumps(kits, indent=2) + '\n', encoding='utf-8')
schema_path = ROOT / 'content/schemas/spell-variants.schema.json'
schema = json.loads(schema_path.read_text(encoding='utf-8-sig'))
props = schema['properties']['variants']['items']['properties']
props['action'] = {'type': 'object', 'additionalProperties': False, 'properties': {
    'style': {'enum': ['melee','sweep','cast','channel','shoot','throw','shout','aura']},
    'animations': {'type': 'array', 'minItems': 1, 'items': {'type':'string'}},
    **{k: {'type':'number'} for k in ('windup','hitSpacing','recovery','runSpeed','projectileSeconds')}}}
props['phaseSources'] = {'type':'object','additionalProperties':{'type':'integer','minimum':1}}
schema_path.write_text(json.dumps(schema, indent=2) + '\n', encoding='utf-8')
print(f'Authored {len(data["variants"])} spell action recipes.')
