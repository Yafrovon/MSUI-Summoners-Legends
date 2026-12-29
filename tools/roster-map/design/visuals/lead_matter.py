"""Quality rules 1 and 58 for the lead's rebuilt casts: a ground of its own, and an object that is itself magical.

The ten checks do not ask this. A cast listed in lead_matter.psv stays blocked until its row says what is magical in
the material, what builds it and what consumes it, which approved cast it was held against, what opens in the ground
and closes over it, and records a pass for the current revision on a kept still.
"""
import re
from functools import lru_cache
from pathlib import Path

ROOT=Path(__file__).resolve().parents[4]
HERE=Path(__file__).resolve().parent
SCRIPTS=ROOT/'godot/scripts'
STILLS=ROOT/'_work/review/kept/Spellcraft/lead-matter'
FIELDS=['key','material','builds','consumes','compared','revision','still','result','observation','ground']
# A cast that never meets the lawn says so. Anything else names what opens and what closes.
ALOFT='Stays off the ground: '
# A cast whose first material already passed the comparison keeps it, and the note says what that material is.
OWN='Its own: '
ENGINE=['EnchantedMatter.cs','EnchantedWork.cs','EnchantedGround.cs','EnchantedKerbs.cs','SculptStand.cs']
SHADERS=['enchant.gdshaderinc','enchanted_flesh.gdshader','enchanted_solid.gdshader','enchanted_core.gdshader',
         'enchanted_ground.gdshader','enchanted_shaft.gdshader']
# What lays a way of its own under the caster, and the doors some of them go through.
WALK=['CasterRoads.cs','EnchantedGround.cs','EnchantedKerbs.cs']
# The casts finished before rules 1, 9, 58 and 59 keep their ten checks. What the review added to them is drawn by these.
HALLOWED=['HallowedWork.cs','EnchantedMatter.cs']
HEMS=['hem.gdshaderinc','hem_in.gdshader','hem_out.gdshader','hem_dark.gdshader','hem_soft.gdshader']
FEATHERS=['feather_glow.gdshader','feather_mask.gdshader']


@lru_cache(4)
def records(path=HERE/'lead_matter.psv'):
    if not path.is_file():return {}
    lines=path.read_text('utf8').splitlines()
    if lines[0].split('|')!=FIELDS:raise ValueError('lead_matter.psv header')
    out={}
    for line in lines[1:]:
        cells=line.split('|')
        if len(cells)!=len(FIELDS):raise ValueError(line)
        out[cells[0]]=dict(zip(FIELDS,cells))          # the last row for a key is the current one
    return out


@lru_cache(8)
def homes(call):
    """key -> source file that designs its material (Work), its ground (Ground), its soft edge (Edge), a light that thins out over the turf (Feather), an edge drawn again (Relit) or its caster's way (Go)."""
    out={}
    globs={'Work':('Enchanted*.cs','Kindled*.cs','Hallowed*.cs'),'Ground':('Ground*.cs','Kindled*.cs','Hallowed*.cs'),
           'Go':('Roads*.cs','Hallowed*.cs'),'Edge':('Hallowed*.cs',),'Feather':('Hallowed*.cs',),'Relit':('Hallowed*.cs',)}[call]
    for path in [p for g in globs for p in sorted(SCRIPTS.glob(g))]:
        for key in re.findall(call+r'\("([^"]+)"',path.read_text('utf8')):
            if key in out:raise ValueError(f'two {call} designs for {key}')
            out[key]=path.name
    return out


def bare(key):
    return key.removeprefix('retained:')


def depends(key):
    """Files a rebuilt cast is drawn by, so that a change to any of them reopens its checks."""
    key=bare(key);names=[]
    if key in records():
        built=[home[key] for home in (homes('Work'),homes('Ground')) if key in home]
        if built:names=[*ENGINE,*built]
        if any(name.startswith('Kindled') for name in built):names.append('KindledWork.cs')
    shaders=list(SHADERS) if names else []
    given=[homes(call).get(key,'') for call in ('Work','Ground','Edge')]
    if any(name.startswith('Hallowed') for name in given):
        names+=[*HALLOWED,*(name for name in given if name)]
        if given[0]:shaders+=SHADERS[:4]
        if given[1]:names+=ENGINE;shaders+=SHADERS
        if given[2]:shaders+=HEMS
    if key in homes('Feather'):names.append(homes('Feather')[key]);shaders+=FEATHERS
    if key in homes('Relit'):names.append(homes('Relit')[key])
    if key in homes('Go'):names+=[*WALK,homes('Go')[key]]
    return [SCRIPTS/name for name in dict.fromkeys(names)]+[ROOT/'godot/shaders'/name for name in dict.fromkeys(shaders)]


def blocks(key,revision,rows=None,grounds=None):
    key=bare(key);rows=records() if rows is None else rows
    if key not in rows:return []
    row=rows[key];grounds=homes('Ground') if grounds is None else grounds;issues=[]
    for field in ('material','builds','consumes','compared','observation'):
        if not row[field].strip():issues.append(f'Rule 58: {field} is not written')
    if key not in homes('Work') and not row['material'].startswith(OWN):issues.append('Rule 58: no enchanted material in the build')
    if row['result']!='Pass' or row['revision']!=revision:issues.append('Rule 58: judge the current version against an approved cast')
    if not row['still'].strip() or not (STILLS/row['still']).is_file():issues.append('Rule 58: keep the still')
    if row['ground'].startswith(ALOFT):
        if key in grounds:issues.append('Rule 1: the note says it stays off the ground but the cast opens it')
    elif not row['ground'].strip():issues.append('Rule 1: say what opens in the ground and what closes it')
    elif key not in grounds:issues.append('Rule 1: the ground in the note is not in the cast')
    return issues
