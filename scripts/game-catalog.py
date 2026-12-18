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
    worlds=json.loads((recipes/'worlds.json').read_bytes())
    anchors=json.loads((recipes/'anchors.json').read_bytes())
    for i,_,zone,mobs,*_ in rows('expeditions'):
        assert zone in worlds and [a[0] for a in anchors[i]]==list(map(int,mobs.split())),zone
    selection=json.loads((recipes/'landscape.json').read_bytes())
    for row in rows('landscape'):
        for key in row:
            zone,tile=selection[key]
            assert tile in worlds[zone]['tiles'],key
    print(f'Checked {len(names)} families, {len(art)+extra} paintings, {len(anchors)} encounter routes and {len(selection)} scenery IDs.')

if __name__=='__main__':
    if sys.argv[1:]!=['check'] or not __debug__:
        raise SystemExit('Run python scripts/game-catalog.py check with assertions enabled.')
    check()
