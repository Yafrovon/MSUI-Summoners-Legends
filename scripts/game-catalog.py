"""Check the current game's editable tables, art layout and extraction selectors."""
import json
from pathlib import Path
import sys

ROOT=Path(__file__).resolve().parents[1]
data=ROOT/'content/war'
recipes=ROOT/'tools/extractor/recipes'

def rows(name):
    return [line.split('|') for line in (data/(name+'.txt')).read_text(encoding='utf8').splitlines()
            if line and not line.startswith('#')]

def check():
    families=rows('families')
    names={f[0] for f in families}
    assert len(names)==len(families)==100
    for key in ('branches','builds','awakening','traits'):
        assert {r[0] for r in rows(key)}==names, key
    art=rows('ability-art')
    assert {int(r[0]) for r in art}==set(range(421))
    extra=0
    for name,choices,_,*moves in rows('branches'):
        pairs=choices.split()
        assert len(set(pairs))==len(pairs)==5,name
        extra+=len(moves)
    assert len(art)+extra==745
    additions=rows('additions')
    assert len({row[0] for row in additions})==len(additions)
    support=0
    for name,choices,*moves in additions:
        pairs=choices.split()
        assert name in names and moves and len(set(pairs))==len(pairs)==5,name
        assert all(len(pair)==2 and pair.isdigit() for pair in pairs),name
        for move in moves:
            fields=move.split(':')
            assert len(fields)==3 and all(field.strip() for field in fields),move
        support+=len(moves)
    assert support==72
    # Resources loaded by path must be included explicitly on both platforms.
    project=ROOT/'godot'
    required={f'art/abilities/abilities-{i:02}.png' for i in range(23)}
    required.update(p.relative_to(project).as_posix() for p in (project/'shaders').rglob('*.gdshader'))
    presets=(project/'export_presets.cfg').read_text(encoding='utf8').splitlines()
    exports=[line for line in presets if line.startswith('export_files=')]
    assert len(exports)==2
    for path in sorted(required):
        assert (project/path).is_file() and all(f'"res://{path}"' in line for line in exports),path
    worlds=json.loads((recipes/'worlds.json').read_bytes())
    anchors=json.loads((recipes/'anchors.json').read_bytes())
    for i,_,zone,mobs,*_ in rows('expeditions'):
        assert zone in worlds and [a[0] for a in anchors[i]]==list(map(int,mobs.split())),zone
    selection=json.loads((recipes/'landscape.json').read_bytes())
    for row in rows('landscape'):
        for key in row:
            zone,tile=selection[key]
            assert tile in worlds[zone]['tiles'],key
    print(f'Checked {len(names)} families, {len(art)+extra+support} paintings, {len(anchors)} encounter routes and {len(selection)} scenery IDs.')

if __name__=='__main__':
    if sys.argv[1:]!=['check'] or not __debug__:
        raise SystemExit('Run python scripts/game-catalog.py check with assertions enabled.')
    check()
