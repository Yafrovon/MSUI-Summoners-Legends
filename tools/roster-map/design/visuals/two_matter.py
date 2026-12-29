"""Quality rules 1 and 58 for Agent Two's casts: a ground of its own, and an object that is itself magical.

The ten checks do not ask this. A cast owned by Two stays blocked until two_matter.psv says what is magical in the
material, what builds it and what consumes it, names an approved cast it was compared with, and records a pass for
the current revision on a still with the surrounding light hidden.
"""
import re
from functools import lru_cache
from pathlib import Path

ROOT=Path(__file__).resolve().parents[4]
HERE=Path(__file__).resolve().parent
STILLS=ROOT/'_work/review/kept/Spellcraft/two-matter'
FIELDS=['key','material','builds','consumes','compared','revision','still','result','observation','ground']
# A cast that never meets the lawn says so. Anything else names what opens, what closes, and is drawn by TwoGround.
ALOFT='Stays off the ground: '


@lru_cache(1)
def owned():
    # The merged route table and first family are available even in a fresh clone.
    return frozenset(FIRST).union(routes())


def records(path=HERE/'two_matter.psv'):
    lines=path.read_text('utf8').splitlines()
    if lines[0].split('|')!=FIELDS:raise ValueError('two_matter.psv header')
    out={}
    for line in lines[1:]:
        cells=line.split('|')
        if len(cells)==len(FIELDS)-1:cells.append('')      # written before the ground was asked for
        if len(cells)!=len(FIELDS):raise ValueError(line)
        row=dict(zip(FIELDS,cells))
        out[row['key']]=row          # the last row for a key is the current one
    return out


# The first family is routed in the shared score list, not in the table.
FIRST={'kind:47:0':'TwoAntlerSnare','kind:47:1:Mend':'TwoBudMend','kind:47:1:Pulse':'TwoLentLeaves','book:Lethan':'TwoHawthornNave',
    'book:Olyndor':'TwoBirchScroll','book:Orestan':'TwoRipeFurrow','book:Sylvar':'TwoHeartHusk','kind:47:2:Haven':'TwoDreamMoth'}


def blocks(key,revision,rows=None,mine=None,body=None):
    if key not in (owned() if mine is None else mine):return []
    row=(records() if rows is None else rows).get(key)
    if row is None:return ['Rule 58: say what makes the object itself magical']
    missing=[x for x in ('material','builds','consumes','compared') if not row[x].strip()]
    if missing:return ['Rule 58: fill in '+', '.join(missing)]
    if row['revision']!=revision:return ['Rule 58: judge the bare object again for this version']
    if row['result']!='Pass' or not row['observation'].strip():return ['Rule 58: the bare object does not look enchanted yet']
    if not (STILLS/row['still']).is_file():return ['Rule 58: keep the bare still']
    return grounded(row['ground'],source(key) if body is None else body)


def grounded(note,body):
    """Rule 1. Plain broken turf is dirt, so it never counts as the ground of a conjured thing."""
    if 'TwoTurf(' in body:return ['Rule 1: loose turf is not a magical ground']
    opens='TwoGround(' in body
    if note.startswith(ALOFT):return ['Rule 1: the note says it stays off the ground but the cast opens it'] if opens else []
    if not note.strip():return ['Rule 1: say what opens in the ground and what closes it, or why it never meets the ground']
    return [] if opens else ['Rule 1: the ground in the note is not in the cast']


def source(key):
    """The method that draws a cast."""
    name=dict(FIRST,**{k:m for k,(_,m) in routes().items()}).get(key)
    for p in (ROOT/'godot/scripts').glob('SculptedTwo*.cs'):
        text=p.read_text('utf8');at=text.find(f'    float {name}(Casting c)')
        if at>=0:return text[at:text.index('\n    }',at)]
    return ''


def depends(key,path=HERE/'two_depends.psv'):
    """Files a Two cast is built from, so that a change to any of them reopens its checks."""
    for line in path.read_text('utf8').splitlines()[1:]:
        name,scripts,shaders=line.split('|')
        if name==key:
            return [ROOT/'godot/scripts'/x for x in scripts.split()]+[ROOT/'godot/shaders'/x for x in shaders.split()]+edges(key)
    return []


def edges(key,scripts=ROOT/'godot/scripts'):
    """Rule 59. A cast whose bodies end in energy is also made of the edge layer. One that is crisp all over is not."""
    rows=scripts/'SculptedTwoRimList.cs'
    if not rows.is_file() or 'Rim("'+key+'"' not in rows.read_text('utf8'):return []
    return [scripts/'SculptedTwoRims.cs']+[ROOT/'godot/shaders'/('two_hem'+x) for x in ('_out.gdshader','_in.gdshader','_dark.gdshader','_soft.gdshader')]


def routes():
    """key -> (file part, method) for every cast in the C# route table."""
    folder=ROOT/'godot/scripts';out={}
    homes={m:p.stem[len('Sculpted'):] for p in folder.glob('SculptedTwo*.cs') for m in re.findall(r'float (Two\w+)\(Casting c\)',p.read_text('utf8'))}
    for key,method in re.findall(r'\["([^"]+)"\]=\(\(v,c\)=>(?:TwoEarly\(c,[\d.]+f,)?v\.(\w+)[(),c]+',(folder/'SculptedTwoRoutes.cs').read_text('utf8')):
        if key in out:raise ValueError('two routes for '+key)
        out[key]=(homes[method],method)
    return out


def way(key,scripts=ROOT/'godot/scripts'):
    """The row that says how the caster crosses the field. A changed way reopens the checks of that cast only."""
    if key not in owned():return []
    quoted='"'+key+'"'
    lines=[]
    for name,start in (('SculptedTwoRoads.cs','Go('+quoted),('SculptedTwoRoutes.cs','['+quoted+']=new('),('SculptedTwoRimList.cs','Rim('+quoted)):
        if not (scripts/name).is_file():continue
        text=(scripts/name).read_text('utf8');at=text.find(start)
        if at>=0:lines.append(' '.join(text[at:text.index('),' if name.endswith('Routes.cs') else ';',at)].split()))
    return lines


def silent():
    """Passives whose no-trigger film must show no cast and play no sound."""
    text=(ROOT/'godot/scripts/SculptedTwoRoutes.cs').read_text('utf8')
    return frozenset(re.findall(r'"([^"]+)"',re.search(r'TwoSilent=\[(.*?)\];',text,re.S).group(1)))


def quiet(key,row,proof,video):
    """Films and problems for a passive that did not trigger, at all three speeds."""
    if key not in silent():return [],[]
    films,problems=[],[]
    for speed in (1,2,3):
        folder=proof/'branches'/'off'/f'{speed}x';films.append(folder/video)
        logs=[p for p in folder.glob('*.log') if (n:=re.fullmatch(r'(\d+)-(\d+)',p.stem)) and int(n[1])<=row['image']<int(n[2])]
        lines=max(logs,key=lambda p:p.stat().st_mtime).read_text('utf8').splitlines() if logs else []
        tour=row['tour_key']
        if (f'STUDY NO TRIGGER {tour}' not in lines or not any(x.startswith('SCULPT PASS ') for x in lines)
                or any(x.startswith((f'STUDY AUDIO {tour} ','ERROR:')) for x in lines)):
            problems.append(f'Check the untriggered passive at {speed}x')
    return films,problems
