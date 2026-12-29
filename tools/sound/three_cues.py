"""Agent Three's cues. One line each in three-cues.psv:

label|cast key|focus takes|foley layers|branches

A focus take is name-n,peak,moment,dB,rate,pan. `peak` is the second inside the recording
that must land on `moment` of the cast. Branches name the accents a condition removes;
`base:` names those only a condition adds.
"""
import sys
from pathlib import Path
import wave

HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[1]
sys.path.insert(0,str(HERE.parent/'roster-map/design/visuals'))
from three_casts import tables

def cues():
    path=HERE/'three-cues.psv'
    for line in path.read_text('utf8').splitlines() if path.exists() else []:
        if not line.strip() or line.startswith('#'):continue
        label,key,takes,layers,branches=line.split('|')
        if not label.startswith('three'):raise ValueError(label)
        focus=[]
        for i,item in enumerate(takes.split(';'),1):
            name,peak,at,db,rate,pan=item.split(',')
            start=round(float(at)-float(peak)/float(rate),3)
            focus.append((name,(i,start,float(db),float(rate),float(pan))))
        drop={}
        for part in filter(None,branches.split(';')):
            variant,_,names=part.partition(':')
            drop[variant]=set(filter(None,names.split(',')))
        used={x.split(',')[0] for x in layers.split()}
        for variant,names in drop.items():
            if names-used:raise ValueError((label,variant,'names no accent',names-used))
        yield label,key,focus,layers,drop

def install(mixer):
    beats=tables()
    for label,key,focus,_,drop in cues():
        mixer['ARCHIVE'].update({(label,cut[0]):'sc-'+name for name,cut in focus})
        mixer['CUTS'][label]=[cut for _,cut in focus]
        mixer['BEATS'][label]=beats[key][2]
        base=drop.pop('base',set())
        if base:mixer['BASE_OMISSIONS'][label]=base
        if drop:mixer['BRANCH_OMISSIONS'][label]=drop

def write_rows(prompts):
    """Rewrites my own lines at the end of the shared recipe list and leaves every other line alone."""
    path=HERE/'spellcraft.psv'
    old=path.read_text('utf8')
    kept=[line for line in old.split('\n') if not line.startswith('three')]
    while kept and not kept[-1]:kept.pop()
    for label,key,focus,layers,_ in cues():
        name=focus[0][0]
        with wave.open(str(ROOT/f'_work/vineyard-sfx/raw/sc-{name}.wav')) as src:seconds=src.getnframes()/src.getframerate()
        prompt=prompts['sc-'+name].replace('|','/').strip()
        kept.append(f'{label}|{key}|{seconds:.2f}|{focus[0][1][1]}|{prompt}|{layers}')
    path.write_text('\n'.join(kept)+'\n','utf8',newline='\n')
