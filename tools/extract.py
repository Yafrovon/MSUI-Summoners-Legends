"""Build the private inputs used by prepare-media.py from a local 1.12.1 Data folder."""
import argparse
from concurrent.futures import ThreadPoolExecutor
import hashlib
import json
from pathlib import Path
import subprocess
import sys
import time

root = Path(__file__).resolve().parents[1]
recipes = root / 'tools/extractor/recipes'
builder = recipes.parent / 'Arpg.PackBuilder/bin/Release/net9.0/Arpg.PackBuilder.dll'
work = root / '_work/extracted'
logs = work / 'logs'


def displays():
    ids = {'2405'}  # Northshire's riderless chestnut
    for name in ('families', 'patrols', 'bosses'):
        for row in (root / f'content/war/{name}.txt').read_text(encoding='utf8').splitlines():
            if not row or row.startswith('#'):
                continue
            fields = row.split('|')
            if name == 'families':
                ids.update(fields[1].split())
            elif name == 'patrols':
                ids.update(m.split(',')[0] for m in fields[2:])
            else:
                ids.update(row.split())
    return ','.join(str(n) for n in sorted(map(int, ids)))


def fingerprint(files):
    digest = hashlib.sha256()
    for path in files:
        digest.update(path.name.encode())
        with path.open('rb') as src:
            digest.update(hashlib.file_digest(src, 'sha256').digest())
    return digest.hexdigest()


def extract(client, rebuild, jobs):
    archives = sorted(p for p in client.iterdir() if p.suffix.lower()=='.mpq' and p.is_file())
    if not archives:
        raise SystemExit('Supply the Vanilla 1.12.1 Data folder containing the MPQ archives.')
    if client.is_relative_to(root) or root.is_relative_to(client):
        raise SystemExit('Keep the client Data folder outside the checkout.')
    logs.mkdir(parents=True, exist_ok=True)
    ids = work / 'displays.txt'
    ids.write_text(displays(), encoding='ascii')
    print('Checking local archives and recipes...', flush=True)
    version = fingerprint([*archives, builder, builder.with_name('Arpg.Formats.dll'),
                           Path(__file__),root/'content/war/locations.txt',root/'tools/camp_maps.py',ids, *sorted(recipes.glob('*.json'))])

    def stage(name, args, required):
        log = logs / (name + '.log')
        stamp = log.with_suffix('.sha256')
        if not rebuild and stamp.exists() and stamp.read_text()==version and all(p.is_file() for p in required):
            print('Cached',name,flush=True)
            return
        print('Building',name,flush=True)
        stamp.unlink(missing_ok=True)
        with log.open('w') as output:
            result = subprocess.run(['dotnet', builder, *args], cwd=root, stdout=output, stderr=subprocess.STDOUT)
        missing = [p for p in required if not p.is_file()]
        if result.returncode or missing:
            print(log.read_text(encoding='utf8', errors='replace')[-1500:],file=sys.stderr)
            raise SystemExit(f'Failed {name}. Missing {missing[:3]}. See {log}')
        stamp.write_text(version)

    shared = ['--client-data',client,'--force']
    for kind, name in [('ui','vanilla-ui'),('spell-icons','vanilla-spell-icons'),('gear','vmangos-gear')]:
        output = work / 'packs' / name
        stage(name,['vanilla-presentation','--kind',kind,'--recipes',recipes,'--output',output,*shared],
              [output/'manifest.json'])
    creatures = work/'packs/world-creatures'
    stage('creatures',['vanilla-creatures','--output',creatures,'--pack-id','world-creatures',
                       '--displays-file',ids,*shared],[creatures/'manifest.json'])
    stage('maps',['war-maps',client,work/'maps'],[work/'maps/azeroth.png',work/'maps/kalimdor.png'])
    worlds=json.loads((recipes/'worlds.json').read_bytes())
    from camp_maps import story_tiles
    for name, tile in story_tiles():
        if tile not in worlds[name]['tiles']:
            worlds[name]['tiles'].append(tile)
    def build_world(name):
        world=worlds[name]
        output=work/'world'/name
        tiles=world['tiles']
        stage(name,['vanilla-world','--output',output,'--map',world['map'],'--tiles',';'.join(tiles),
                    '--max-tiles',str(max(1,len(tiles))),*shared],
              [output/'world.json',*(output/('tile_'+t.replace(',','_'))/'manifest.json' for t in tiles)])
    with ThreadPoolExecutor(max_workers=jobs) as pool:
        list(pool.map(build_world, sorted(worlds, key=lambda k:-len(worlds[k]['tiles']))))
    (work/'version.sha256').write_text(version)


if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--client-data',required=True,type=Path)
    parser.add_argument('--rebuild',action='store_true')
    parser.add_argument('--jobs',type=int,choices=range(1,5),default=2)
    args=parser.parse_args()
    start=time.monotonic()
    extract(args.client_data.resolve(strict=True),args.rebuild,args.jobs)
    print(f'Local extraction complete in {time.monotonic()-start:.1f}s.')
