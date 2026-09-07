"""Audit every portable spell recipe against the locally exported animation/effect packs.
Optional --runtime points at the live QA audit.json, which adds measured checks.
"""
import argparse, collections, json, struct
from pathlib import Path
root = Path(__file__).resolve().parents[1]
parser = argparse.ArgumentParser()
parser.add_argument('--runtime', type=Path)
parser.add_argument('--output', type=Path, default=root / 'docs/spell-animation-coverage.json')
args = parser.parse_args()
packs = root / '_work/packs'
models = {}
for manifest_path in packs.glob('*/manifest.json'):
    manifest = json.loads(manifest_path.read_text(encoding='utf-8'))
    for asset in manifest['assets']:
        if asset['kind'] != 'model' or not asset['id'].startswith('models/vanilla/'):
            continue
        if not ('/creature/' in asset['id'] or asset.get('metadata', {}).get('race')):
            continue
        blob = (manifest_path.parent / asset['objectPath']).read_bytes()
        length = struct.unpack_from('<I', blob, 12)[0]
        gltf = json.loads(blob[20:20+length])
        models[asset['id']] = [x['name'] for x in gltf.get('animations', [])]
pack = packs / 'vanilla-spell-visuals'
manifest = json.loads((pack / 'manifest.json').read_text())
index = json.loads((pack / next(a['objectPath'] for a in manifest['assets'] if a['id'] == 'data/vanilla/spell-visuals')).read_text())
source_spells = {s['spellId']: s for s in index['spells']}
families = json.loads((root / 'content/families/families.json').read_text())['families']
members = {m['id']: m for f in families for m in f['members']}
variants = json.loads((root / 'content/visuals/spell-variants.json').read_text())['variants']
runtime = {x['skillId']: x for x in json.loads(args.runtime.read_text())} if args.runtime else {}
rows = []
for recipe in variants:
    member = members[recipe['memberId']]
    names = models.get(member['visual']['assetId'], [])
    chosen = next((n for n in recipe['action']['animations'] if n in names), None)
    phases = {}
    for phase in ['precast', 'cast', 'travel', 'impact', 'aura']:
        source = recipe.get('phaseSources', {}).get(phase, recipe['sourceSpellId'])
        binding = source_spells.get(source, {}).get(phase, {})
        effects = [index['models'][x['effect']] for x in binding.get('effects', [])]
        phases[phase] = dict(sourceSpellId=source, models=sum('model' in e for e in effects),
                             emitters=sum(len(e['emitters']) for e in effects), sounds=len(binding.get('sounds', [])))
    measured = runtime.get(recipe['skillId'])
    rows.append(dict(skillId=recipe['skillId'], memberId=recipe['memberId'], element=recipe['element'],
        style=recipe['action']['style'], preferredClip=chosen,
        fallbackBodyMotion=chosen == 'Stand', phases=phases,
        runtime=None if measured is None else {k: measured[k] for k in ['passed','chosen','clips','moved','returnError','facingError','visualPeak','particlePeak']},
        passed=chosen is not None and recipe['sourceSpellId'] in source_spells and
               (not args.runtime or measured is not None and measured['passed'])))
report = dict(catalogueSkills=len(rows), sourceSpells=len(source_spells), models=len(models),
              failures=sum(not x['passed'] for x in rows),
              styles=dict(collections.Counter(x['style'] for x in rows)),
              runtimeCases=len(runtime), runtimeFailures=sum(not x['passed'] for x in runtime.values()),
              boundary='Static source/clip coverage plus optional runtime node, movement, return and clip checks. Pixel appearance is assessed from the separately captured in-game frames; node counts alone do not prove visual quality.',
              skills=rows)
args.output.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
print(json.dumps({k:v for k,v in report.items() if k != 'skills'}))
raise SystemExit(1 if report['failures'] or report['runtimeFailures'] else 0)
