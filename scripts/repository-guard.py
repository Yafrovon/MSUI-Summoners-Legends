"""Reject assets, archives, saves and obvious credentials even when force-added to Git.

Default scans the complete staged index. --history additionally scans all reachable blobs.
No rejected file contents or secret values are printed.
"""
import argparse
import io
import hashlib
import json
from pathlib import PurePosixPath, Path
import re
import subprocess
import sys

ROOT=Path(__file__).resolve().parents[1]
ART_PATHS={'godot/icon.png',*(f'godot/art/abilities/abilities-{i:02}.png' for i in range(23))}
SCREENSHOTS={f'docs/screenshots/{name}.png' for name in (
    'dragon-guardian','northshire','elwynn-forest','senjin-village','warrior-water','molten-core')}
RETIRED_SCREENSHOTS={f'docs/screenshots/{name}.png' for name in (
    'collection','warrior-dark','shadowfang-keep')}
APPROVED=json.loads((ROOT/'scripts/approved-art.json').read_bytes())
ALLOWED={'.cs','.csproj','.sln','.json','.jsonl','.md','.py','.ps1','.mjs','.js','.css','.html',
         '.uid','.godot','.tscn','.gdshader','.gdshaderinc','.cfg','.config','.svg','.yml','.yaml','.txt','.sh','.csv','.tsv'}
# Authored roster and sound tables, plus the offline colour study renderer.
TABLE_DIRS = {'tools/roster-map/design', 'tools/roster-map/design/books',
              'tools/roster-map/design/visuals', 'tools/sound'}
STUDY_SCRIPTS = {'tools/colour-studies/ink.cjs', 'tools/colour-studies/studio.cjs'}
NAMES={'LICENSE','.gitignore','.gitattributes','.editorconfig','pre-commit','pre-push'}
PRIVATE_PARTS={'.venv','venv','outputs','gamedata','_work','builds','bin','obj','node_modules','.godot','.mono','.vs','.claude','.codex','.agents','profiles','saves'}
MAGIC=(b'MPQ\x1a',b'MPQ\x1b',b'BLP1',b'BLP2',b'WDBC',b'WDB2',b'MD20',b'MD21',b'glTF',b'RIFF',b'OggS',b'ID3',
       b'\x89PNG',b'\xff\xd8\xff',b'PK\x03\x04',b'\x1f\x8b',b'SQLite format 3',b'MZ',b'\x7fELF')
SECRETS=[re.compile(p) for p in [r'-----BEGIN (?:RSA |EC |OPENSSH )?PRIVATE KEY-----',
            r'\bgh[pousr]_[A-Za-z0-9]{30,}\b',r'\bgithub_pat_[A-Za-z0-9_]{40,}\b',
            r'\bAKIA[0-9A-Z]{16}\b',r'\bxox[baprs]-[A-Za-z0-9-]{20,}\b']]

def violations(name, data, mode='100644', *, historical=False):
    path=PurePosixPath(name); reasons=[]
    if mode not in ('100644','100755'): reasons.append('symlink, submodule or non-file entry')
    if any(p.lower() in PRIVATE_PARTS for p in path.parts): reasons.append('local/private/generated directory')
    if name.startswith(('docs/qa/','docs/data/','tools/game-atlas/dist/','tools/game-atlas/qa/','Scrolls & Slots')):
        reasons.append('local visual/reference export')
    if name in ART_PATHS or name in SCREENSHOTS or (historical and name in RETIRED_SCREENSHOTS):
        if not data.startswith(b'\x89PNG\r\n\x1a\n') or hashlib.sha256(data).hexdigest() not in APPROVED.get(name,[]):
            reasons.append('unreviewed image in a project artwork slot')
        return reasons
    importer=name.endswith('.import') and name[:-7] in ART_PATHS | {'godot/icon.svg'}
    table = path.suffix == '.psv' and str(path.parent) in TABLE_DIRS
    if table and b'|' not in data.partition(b'\n')[0]:
        reasons.append('missing pipe-delimited header')
    if not (importer or table or name == '.play.cmd' or name in STUDY_SCRIPTS or path.name in NAMES or path.suffix.lower() in ALLOWED):
        reasons.append('non-source file type')
    if path.name.lower().startswith('chronicle-v') or path.name.lower() in {'machine.json','export_credentials.cfg'}:
        reasons.append('save or machine-specific configuration')
    if path.name.startswith('.env') or any(x in path.name.lower() for x in ['credentials','keystore','id_rsa','id_ed25519']): reasons.append('credential filename')
    if len(data)>25*1024*1024: reasons.append('source file exceeds 25 MiB review boundary')
    if data.startswith(MAGIC): reasons.append('archive/client/media/database/executable signature')
    try: text=data.decode('utf-8-sig')
    except UnicodeDecodeError: text=''; reasons.append('non-UTF-8 binary payload')
    if '\0' in text: reasons.append('binary NUL payload')
    if any(pattern.search(text) for pattern in SECRETS): reasons.append('credential-like content')
    if re.search(r'data:(?:image/(?!svg\+xml)[\w.+-]+|audio/[\w.+-]+|application/octet-stream);base64,[A-Za-z0-9+/]{100,}',text):
        reasons.append('embedded media payload')
    return reasons

def git(*args):
    return subprocess.check_output(['git',*args],cwd=ROOT)

def main():
    parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('--history',action='store_true');args=parser.parse_args()
    entries=[]
    for line in git('ls-files','--stage','-z').split(b'\0'):
        if not line: continue
        metadata,name=line.split(b'\t',1);mode,oid,stage=metadata.decode().split()
        if stage!='0': raise ValueError('Resolve index conflicts before publishing.')
        entries.append((oid,name.decode('utf-8'),mode))
    present={name for _,name,_ in entries}
    for name in sorted(ART_PATHS | SCREENSHOTS):
        if name not in present or (name in ART_PATHS and name+'.import' not in present):
            print('Missing reviewed image or importer: '+name,file=sys.stderr)
            return 1
    if git('show',':scripts/approved-art.json') != (ROOT/'scripts/approved-art.json').read_bytes().replace(b'\r\n',b'\n'):
        print('Review and stage the approved art manifest before checking the index.',file=sys.stderr)
        return 1
    if args.history:
        for line in git('rev-list','--objects','--all').decode().splitlines():
            oid,_,name=line.partition(' ')
            if name: entries.append((oid,name,'100644'))
    objects=list(dict.fromkeys(oid for oid,_,_ in entries))
    result=subprocess.run(['git','cat-file','--batch'],input=('\n'.join(objects)+'\n').encode(),stdout=subprocess.PIPE,check=True,cwd=ROOT)
    stream=io.BytesIO(result.stdout);blobs={}
    for oid in objects:
        header=stream.readline().decode().strip().split()
        if len(header)!=3: raise ValueError('Missing Git object '+oid)
        data=stream.read(int(header[2]));stream.read(1)
        if header[1]=='blob':blobs[oid]=data
    failures=[];checked=set()
    for oid,name,mode in entries:
        if oid not in blobs or (oid,name,mode) in checked:continue
        checked.add((oid,name,mode))
        reasons=violations(name,blobs[oid],mode,historical=name not in present)
        if reasons:failures.append(name+': '+', '.join(reasons))
    if failures:
        print('Repository boundary check failed:\n'+'\n'.join(sorted(set(failures))),file=sys.stderr);return 1
    print(f'Repository boundary passed: {len(checked)} source, metadata and approved art versions; no prohibited payloads detected.');return 0

if __name__=='__main__':sys.exit(main())
