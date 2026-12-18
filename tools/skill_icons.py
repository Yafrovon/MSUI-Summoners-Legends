"""Publish only pinned icon art to the game and record each selection in the browser."""
import csv,json,shutil
from collections import defaultdict
from pathlib import Path

def compare(root):
    def table(name):
        return [s.split('|') for s in (root/'content/war'/name).read_text(encoding='utf8').splitlines() if s and not s.startswith('#')]
    names={r[0]:r[6] for r in table('families.txt')}
    bosses={'3222':('Baron Silverlaine','Haunted Feast'),'2353':('Archmage Arugal','Arugal’s Curse'),
            '12110':('Garr','Magma Shackles'),'11121':('Ragnaros','Sulfuras')}
    casts=[]
    for key,_,_,motion,chapter,other in table('motions.txt'):
        who,skill=bosses[key] if key in bosses else (key,names[key])
        casts.append(dict(who=who,skill=skill,motion=motion,chapter=int(chapter),other=other))
    if any(c['other'] not in names for c in casts) or len({c['chapter'] for c in casts})!=len(casts):
        raise ValueError('Check comparison partners and reel chapters in motions.txt')
    source=root/'_work/icon-source'
    template=(root/'tools/IconIndex/compare.html').read_text(encoding='utf8')
    (source/'compare.html').write_text(template.replace('/*CASTS*/[]',json.dumps(casts)),encoding='utf8')
    chapters={0:'Sunder',6:'Nova',15:'Shadow Bind'}
    chapters.update({cast['chapter']:cast['skill'] for cast in casts})
    if set(chapters)!=set(range(len(casts)+3)):raise ValueError('Missing video chapter')
    picks=(root/'tools/IconIndex/picks.html').read_text(encoding='utf8')
    (source/'picks.html').write_text(picks.replace('/*CHAPTERS*/[]',json.dumps(
        [chapters[i] for i in range(len(chapters))])),encoding='utf8')

if __name__=='__main__':
    compare(Path(__file__).resolve().parents[1])

def assign(root,out,prepared):
    source=root/'_work/icon-source'
    if not (source/'catalog.js').exists():raise FileNotFoundError('Run tools/IconIndex and tools/IconIndex/catalog.py first')
    art=json.loads((source/'catalog.js').read_text(encoding='utf8').removeprefix('window.ICONS=').strip().removesuffix(';'))
    lookup=defaultdict(list)
    for r in art:
        for n in r['names']:lookup[n].append(r)
    def table(name):
        return [s.split('|') for s in (root/'content/war'/name).read_text(encoding='utf8').splitlines() if s and not s.startswith('#')]
    kits={r[0]:r[-3:] for r in table('families.txt')}
    for row in table('traits.txt'):
        kits[row[0]] += ['Leader • '+row[1]] + (['Passive • '+row[5]] if row[5] else [])
    kits.update({'3222':['Spectral Cut','Veil of Shadow','Haunted Feast'],'2353':['Void Bolt','Shadow Bind','Arugal’s Curse'],
        '12110':['Stone Fist','Eruption','Magma Shackles'],'11121':['Magma Blast','Lava Surge','Sulfuras']})
    bosses={'3222':'Baron Silverlaine','2353':'Archmage Arugal','12110':'Garr','11121':'Ragnaros'}
    usage={}
    records=[]
    for family,*names in table('skill-icons.txt'):
        for slot,(name,skill) in enumerate(zip(names,kits[family],strict=True),1):
            if not lookup[name]:raise ValueError(name)
            r=max(lookup[name],key=lambda a:('Wrath' in a['clients'],len(a['clients']),a['key']))
            if r.get('tagSource')!='Reviewed':raise ValueError(f'Review the selected icon in tools/IconIndex/curated.txt and rebuild the catalog: {name}')
            if r['key'] in usage:raise ValueError((family,name,usage[r['key']]))
            who=bosses.get(family,family)
            usage[r['key']]=[who+' • '+skill]
            dest=out/('skill-'+name+'.png')
            shutil.copyfile(source/'art'/r['file'],dest)
            prepared.add(dest)
            records.append([who,slot,skill,name,r['key'],', '.join(r['tags']),r['colors']])
    with (source/'assignments.csv').open('w',newline='',encoding='utf-8-sig') as file:
        writer=csv.writer(file)
        writer.writerow(['Caster','Slot','Skill','Asset','Art key','Tags','Color'])
        writer.writerows(records)
    (source/'usage.js').write_text('window.USAGE='+json.dumps(usage)+';')
    compare(root)
    print(len(usage),'distinct skill icons')
