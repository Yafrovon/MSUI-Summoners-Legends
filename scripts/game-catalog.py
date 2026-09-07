"""Versioned, asset-free index of the game. Uses only Python's standard library.

refresh/check: deterministic catalogue plus hashes of all definitions and gameplay source.
search/show: inspect identifiers and resolve the FULL definition, not a lossy stat summary.
"""
import argparse
from collections import Counter
import hashlib
import json
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[1]
RUNTIME = {'rules', 'items', 'families', 'skills', 'zones', 'starter', 'visuals', 'quests'}

def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))

def dump(value):
    return json.dumps(value, ensure_ascii=False, sort_keys=True, separators=(',', ':'))

def kind_for(file, pointer):
    parts = pointer.split('/')
    if file.startswith('content/items/') and len(parts) == 3 and parts[1] == 'items': return 'item'
    if 'members' in parts and file.startswith('content/families/'): return 'summon'
    if 'families' in parts and file.startswith('content/families/'): return 'family'
    if 'skills' in parts and file.startswith('content/skills/'): return 'skill'
    if 'kits' in parts and file.startswith('content/skills/'): return 'skill-kit'
    if file.startswith('content/zones/') and parts[1:2] == ['zones'] and len(parts) == 3: return 'zone'
    if 'activities' in parts: return 'activity'
    if 'milestones' in parts: return 'milestone'
    if 'quests' in parts or file.startswith('content/quests/'): return 'quest'
    if 'offers' in parts: return 'shop-offer'
    if 'sets' in parts: return 'set'
    if 'pools' in parts: return 'summoning-pool'
    if 'effects' in parts: return 'effect'
    return 'record'

def materialize(root=ROOT):
    sources = {}
    entities = []
    for path in sorted((root/'content').rglob('*.json')):
        file = path.relative_to(root).as_posix()
        section = path.relative_to(root/'content').parts[0]
        data = read(path)
        sources[file] = {'sha256': hashlib.sha256(path.read_bytes().replace(b'\r\n', b'\n')).hexdigest(),
                         'role': 'game-definition' if section in RUNTIME else 'schema' if section == 'schemas' else 'authoring-input' if section == 'planning' else 'reference'}
        # Runtime definitions alone form the entity index. Every other input remains fingerprinted above.
        if section not in RUNTIME: continue
        def walk(value, pointer=''):
            if isinstance(value, dict):
                identity = value.get('id')
                entity_kind = kind_for(file, pointer)
                if '/stages/' in pointer and len(pointer.split('/')) == 5 and file == 'content/zones/zones.json' and 'number' in value:
                    zone = data['zones'][int(pointer.split('/')[2])]
                    identity = zone['id']+':'+str(value['number'])
                    entity_kind = 'campaign-stage'
                if isinstance(identity, (str, int)):
                    record = {'kind': entity_kind, 'id': str(identity),
                              'name': value.get('displayName', value.get('name', str(identity))),
                              'file': file, 'pointer': pointer}
                    for key in ['sourceItemEntry', 'slot', 'element', 'skillKitId', 'naturalGrade']:
                        if key in value: record[key] = value[key]
                    if isinstance(value.get('visual'), dict):
                        record['appearance'] = {k: v for k, v in value['visual'].items() if k in ['displayId', 'sourceEra', 'assetId', 'inventoryType']}
                    entities.append(record)
                for key, child in value.items():
                    walk(child, pointer+'/'+str(key).replace('~', '~0').replace('/', '~1'))
            elif isinstance(value, list):
                for i, child in enumerate(value): walk(child, pointer+'/'+str(i))
        walk(data)
    for path in sorted((root/'src/Game.Core').glob('*.cs')):
        sources[path.relative_to(root).as_posix()] = {'sha256': hashlib.sha256(path.read_bytes().replace(b'\r\n', b'\n')).hexdigest(), 'role': 'gameplay-code'}
    entities.sort(key=lambda r: (r['kind'], r['id'], r['file'], r['pointer']))
    counts = dict(sorted(Counter(e['kind'] for e in entities).items()))
    manifest = {'schemaVersion': 1, 'sourceFingerprint': hashlib.sha256(dump(sources).encode()).hexdigest(),
                'counts': counts, 'sources': sources,
                'features': {'quests': 'defined' if counts.get('quest') else 'Narrative quests are not implemented. Campaign progression and milestones are implemented.'},
                'stats': {'rule': 'Equipment stats are generated from stars, quality, slot, sets and upgrades; source MMO item levels are provenance, not War stats.',
                          'definitions': ['content/rules/gear-roll-tables.json', 'content/rules/gear-systems.json', 'content/rules/alpha-progression.json'],
                          'implementation': ['src/Game.Core/Gear.cs', 'src/Game.Core/CombatMath.cs']},
                'assets': {'included': False, 'rebuild': 'tools/build-alpha.ps1', 'plans': 'content/planning', 'output': '_work/packs'}}
    summary = ['# Game meaning catalogue', '', 'Generated by `python scripts/game-catalog.py refresh`. Do not edit these generated files.', '',
               'The complete definitions live in `content/`; executable rules live in `src/Game.Core/`. The index points to exact JSON objects and never replaces those authoritative files.', '',
               '| Kind | Definitions |', '| --- | ---: |']
    summary += [f'| {kind} | {count:,} |' for kind, count in counts.items()]
    summary += ['', 'Every entry in `entities.jsonl` contains a repository-relative file and an RFC 6901 JSON pointer. `manifest.json` fingerprints all content, schemas, authoring inputs, references and gameplay C# files. A changed file or a newly added/deleted definition makes `check` fail until refreshed.', '',
                '```powershell', 'python scripts/game-catalog.py search "Netherwind" --kind item', 'python scripts/game-catalog.py show item source-vanilla-16914', 'python scripts/game-catalog.py check', '```', '',
                'Equipment entries carry source item/display IDs and acquisition metadata. Stats are governed by the roll tables, set rules and gameplay implementation listed in the manifest. No client archive or extracted artwork/audio/model is needed to inspect this catalogue.', '',
                manifest['features']['quests'], '', 'See [the source workflow](../docs/SOURCE-WORKFLOW.md) for fresh-PC setup, editing, regeneration, local asset builds and GitHub updates.', '']
    return {'catalog/manifest.json': json.dumps(manifest, ensure_ascii=False, indent=2, sort_keys=True)+'\n',
            'catalog/entities.jsonl': ''.join(dump(e)+'\n' for e in entities),
            'catalog/README.md': '\n'.join(summary)}, manifest, entities

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--root', type=Path, default=ROOT, help=argparse.SUPPRESS)
    sub = parser.add_subparsers(dest='command', required=True)
    sub.add_parser('refresh'); sub.add_parser('check')
    search = sub.add_parser('search'); search.add_argument('text'); search.add_argument('--kind'); search.add_argument('--limit', type=int, default=30)
    show = sub.add_parser('show'); show.add_argument('kind'); show.add_argument('id')
    args = parser.parse_args(); root = args.root.resolve()
    outputs, manifest, entities = materialize(root)
    if args.command in ['refresh', 'check']:
        changed = [name for name, text in outputs.items() if not (root/name).is_file() or (root/name).read_text(encoding='utf-8') != text]
        if args.command == 'check' and changed:
            print('Catalogue is stale: '+', '.join(changed)+'. Run python scripts/game-catalog.py refresh.', file=sys.stderr); return 1
        if args.command == 'refresh':
            for name in changed:
                (root/name).parent.mkdir(parents=True, exist_ok=True); (root/name).write_text(outputs[name], encoding='utf-8', newline='\n')
        print(json.dumps({'fingerprint': manifest['sourceFingerprint'], 'counts': manifest['counts'], 'updated': changed if args.command == 'refresh' else []})); return 0
    matches = [e for e in entities if (not args.kind or e['kind'] == args.kind) and
               (e['id'] == args.id if args.command == 'show' else args.text.casefold() in dump(e).casefold())]
    if args.command == 'search':
        print(json.dumps(matches[:max(1,args.limit)], indent=2, ensure_ascii=False)); return 0
    if not matches: print('No matching definition.', file=sys.stderr); return 1
    resolved = []
    for entry in matches:
        value = read(root/entry['file'])
        for key in entry['pointer'].split('/')[1:]:
            key=key.replace('~1','/').replace('~0','~'); value=value[int(key)] if isinstance(value,list) else value[key]
        resolved.append({'index': entry, 'definition': value, 'statRules': manifest['stats'] if args.kind == 'item' else None})
    print(json.dumps(resolved, ensure_ascii=False, indent=2)); return 0

if __name__ == '__main__': sys.exit(main())
