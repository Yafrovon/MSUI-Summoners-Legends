"""Agent Three's casts, read from the tables in the SculptedThree sources."""
import re
from functools import lru_cache
from pathlib import Path

ROOT=Path(__file__).resolve().parents[4]
SCRIPTS=ROOT/'godot/scripts'
# The placement, matter and travelling magic helpers these casts call. All are finished files that nobody edits.
SHARED=['ThreeGround','ThreeGrounds','ThreeKit','ThreeEssence','ThreeLoft','ThreeCarve','Vanguard','Moonhunt','Sunclaw','Den','Vigil','Performance','HandKit','HandCasts00',
        'Bloodwork','Steppe','Carapace','Quarry']

@lru_cache
def tables():
    found={}
    for path in sorted(SCRIPTS.glob('SculptedThree*.cs')):
        code=path.read_text('utf8')
        for key,method in re.findall(r't\["([^"]+)"\]=\(\(v,c\)=>v\.(\w+)\(c\)',code):
            if key in found:raise ValueError(('Cast routed twice',key))
            beats=re.search(r'float '+method+r'\(Casting c\)\s*\{\s*c\.Beats\(([^)]*)\)',code)
            if not beats:raise ValueError(('Beats must open the cast',key,method))
            found[key]=(path.stem.removeprefix('Sculpted'),method,tuple(float(x.strip().rstrip('f')) for x in beats[1].split(',')))
    return found

def three_casts():
    return {key:(file,method) for key,(file,method,_) in tables().items()}

def three_files(key):
    if key not in tables():return []
    return ([SCRIPTS/f'Sculpted{name}.cs' for name in SHARED]+[SCRIPTS/'EnchantedMatter.cs',SCRIPTS/'CasterRoads.cs',SCRIPTS/'SculptedThreeMatter.cs',SCRIPTS/three_works()[key],SCRIPTS/'SculptedThreeEdge.cs',SCRIPTS/three_edges()[key]]
        +[ROOT/'godot/shaders'/name for name in ('three_matter.gdshader','three_worked.gdshader','enchant.gdshaderinc','enchanted_flesh.gdshader','enchanted_solid.gdshader','enchanted_core.gdshader',
            'three_hem.gdshaderinc','three_hem_out.gdshader','three_hem_in.gdshader','three_hem_dark.gdshader','three_hem_soft.gdshader','three_hem_melt.gdshader','three_hem_flame.gdshader','three_hem_drift.gdshader','three_hem_open.gdshader')])

@lru_cache
def three_works():
    """key -> the file that designs its magical material, quality rule 58. A cast without one is blocked."""
    found={}
    for path in sorted(SCRIPTS.glob('SculptedThreeMatter*.cs')):
        for key in re.findall(r'\bWork\("([^"]+)"',path.read_text('utf8')):
            if key in found:raise ValueError(('Two material designs',key))
            found[key]=path.name
    missing=sorted(set(tables())-set(found))
    if missing:raise ValueError(('No magical material',len(missing),missing[:5]))
    return found

@lru_cache
def three_edges():
    """key -> the file that decides which of its edges are crisp, edged or soft, quality rule 59."""
    found={}
    for path in sorted(SCRIPTS.glob('SculptedThreeEdges*.cs')):
        for key in re.findall(r'\bThreeEdge\("([^"]+)"',path.read_text('utf8')):
            if key in found:raise ValueError(('Two edge designs',key))
            found[key]=path.name
    missing=sorted(set(tables())-set(found))
    if missing:raise ValueError(('No edge design',len(missing),missing[:5]))
    return found

# Passives of mine with a silent control film.
THREE_PASSIVES={'book:Mord':'Mord with no plate or no direct hit',
    'book:Bryn':'Bryn with no direct hit','book:Rusk':'Rusk with no direct hit','book:Cairn':'Cairn with no direct hit','book:Orin':'Orin with no direct hit','book:Slate':'Slate with no direct hit',
    'book:Ixi':'Ixi with no foe hasted','book:Nelra':'Nelra with no foe hasted','book:Zephi':'Zephi with no foe hasted','book:Aven':'Aven with no foe hasted','book:Vusk':'Vusk with no foe hasted',
    'book:Luxis':'Luxis with no rest shortened','book:Rune':'Rune with no rest shortened','book:Vint':'Vint with no rest shortened','book:Lazuli':'Lazuli with no rest shortened','book:Noct':'Noct with no rest shortened','book:Knell':'Knell with no direct blow','book:Rook':'Rook with no direct blow','book:Grist':'Grist with no direct blow','book:Cair':'Cair with no direct blow','book:Varn':'Varn with no direct blow'}
