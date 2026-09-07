"""Regenerate editable alpha content from portable plans and archived references.

Does not read MPQs, run the game, operate a server, or touch profile saves.
Run after building region packs to use their surveys; --require-surveys rejects missing packs.
"""
import argparse, subprocess, sys
from pathlib import Path
root=Path(__file__).resolve().parents[1]
parser=argparse.ArgumentParser();parser.add_argument('--require-surveys',action='store_true');args=parser.parse_args()
if not (root/'content/planning/authoring/equipment-source.json').is_file():
    parser.error('Missing portable equipment metadata; restore it from Git before regeneration.')
if args.require_surveys:
    import json
    names={'elwynn-northshire'}
    for plan in ['campaign-regions.json','activity-regions.json']:
        names.update(x['regionId'] for x in json.loads((root/'content/planning'/plan).read_text())['regions'])
    missing=sorted(name for name in names if not (root/'_work/packs'/name/'manifest.json').is_file())
    if missing: parser.error('Build local region packs before regeneration: '+', '.join(missing))
for script in ['author-alpha-roster.py','author-spell-diversity.py','author-alpha-summoning.py','author-equipment-proficiencies.py','author-armor-coverage.py',
               'author-alpha-campaign.py','author-activity-scenes.py','author-boss-appearances.py','author-dungeon-encounters.py',
               'author-essences.py','author-raids.py','author-arena.py','author-tower.py','author-account-services.py','author-battle-presentation.py','author-starting-equipment.py','author-battle-levels.py','author-encounter-variety.py','author-campaign-boundaries.py','author-hub-market.py']:
    command=[sys.executable,str(root/'scripts'/script)]
    if args.require_surveys and script in ['author-alpha-campaign.py','author-activity-scenes.py']:command.append('--require-surveys')
    subprocess.run(command,cwd=root,check=True)
subprocess.run([sys.executable,str(root/'scripts/author-source-equipment.py')],cwd=root,check=True)
print('Alpha authoring complete. Rebuild icon, spell, equipment and appearance packs when their source bindings change.')
