"""Offline planning inventory only. No synthesis, prompt submission, mixing or installation."""
from pathlib import Path
from collections import Counter, defaultdict
import csv
import hashlib
import json
import sqlite3
import sys
import render

ROOT=Path(__file__).resolve().parents[2]
MEDIA=ROOT/'_work/war-media'
RAW=ROOT/'_work/vineyard-sfx/raw'

def plan(folder):
    # Source identity matters. Changing articulation, pitch or a mix does not
    # make a borrowed focus recording a dedicated performance.
    _,recipes,_=render.catalogue()
    prompts={key:(name,seconds,subject) for name,seconds,_,key,_,_,subject in recipes}
    loans={name:recording for name,recording,*_ in render.rows('arrangements.txt')}
    bank=json.loads((MEDIA/'effects.json').read_text('utf8')) if (MEDIA/'effects.json').is_file() else {}
    study=ROOT/'_work/packs/spellcraft-audio'
    mixes=json.loads((study/'mixes.json').read_text(encoding='utf8')) if (study/'mixes.json').exists() else {}
    old=set(prompts)|set(render.FIVE)
    placed=defaultdict(list)
    db=sqlite3.connect((folder/'Spellcraft.sqlite').resolve().as_uri()+'?mode=ro',uri=True)
    db.row_factory=sqlite3.Row
    for r in db.execute('select * from review order by batch,slot,member'):
        placed[r['proposed_key']].append(r)
    live={r['key']:r for r in db.execute("select * from library where status='in use'")}
    db.close()
    log=(ROOT/'_work/review/kept/Spellcraft/Timing.log').read_text(encoding='utf8')
    if 'SCULPT PASS 1309 of 1309' not in log:raise ValueError('Run the complete timing tour first')
    timing={}
    for line in log.splitlines():
        if line.startswith('BOOK TIMING '):
            key,contact,length,mode,hits=line[12:].split('|')
            timing[key]=(contact,length,mode)
    if len(timing)!=len(placed):raise ValueError('Timing coverage mismatch')
    data=[]
    for key in sorted(set(placed)|old|set(live)):
        rows=placed.get(key,[])
        r=rows[0] if rows else None
        name,seconds,subject=prompts.get(key,(render.FIVE.get(key,''),'',''))
        if key in render.FIVE:
            status='Five original mixes'
        elif not name:
            status='No dedicated recipe'
        elif (RAW/(name+'-1.wav')).is_file():
            status='Dedicated source present'
        elif name in loans and (RAW/(loans[name]+'-1.wav')).is_file():
            status='Borrowed source'
        else:
            status='Missing source'
        hit=':hit1' if key in render.FIVE else ':hit'
        mounted=all(key+suffix in bank for suffix in [':rise1',':rise2',':rise3',hit])
        if r:
            contact,length,mode=timing[r['tour_key']]
            scope='Retained' if key in old else 'Proposed'
        else:
            mode=live[key]['staging'] if key in live else ''
            contact=render.lead_seconds(key,mode,float(seconds)) if seconds and mode else ''
            length=''
            scope='Current only' if key in live else 'Boss action'
        priority='Review fit' if mounted and status in ('Five original mixes','Dedicated source present') else 'Needs unique cue'
        if r and (record:=mixes.get(r['tour_key'])):
            label=record['id']
            film=folder/'Spellcraft-frames'/record['clip']
            raw=film.with_name(film.name.replace('-sound.mp4','.mp4'))
            if all((study/f'{label}-{n}.wav').is_file() for n in (1,2,3)) and film.exists() and raw.exists() and hashlib.sha256(raw.read_bytes()).hexdigest()==record['sha256'] and abs(float(contact)-record['contact'])<.001:
                priority='Listen in preview'
                status='Dedicated study mix'
                name=label
        data.append([priority,scope,key,status,'yes' if mounted else 'no',name,loans.get(name,'') if status=='Borrowed source' else '',
            seconds,contact,length,mode,r['tour_key'] if r else key,r['family'] if r else '',
            ', '.join(x['member'] for x in rows),r['title'] if r else subject,
            r['motion'] if r else subject,r['target'] if r else '',r['base'] if r else '',r['awakened'] if r else ''])
    if len(live)!=704 or len(old)!=712 or len(data)!=1580:raise ValueError((len(live),len(old),len(data)))
    header=['queue','scope','cast_key','source_status','bank_entry','recipe','borrowed_from','source_seconds',
            'nominal_contact_1x','preview_length_1x','staging','tour_key','family','members','title','intent','target','base','awakened']
    with (folder/'Sound-Pass.csv').open('w',encoding='utf-8-sig',newline='') as f:
        w=csv.writer(f)
        w.writerow(header)
        w.writerows(sorted(data))
    with (folder/'Sound-Events.csv').open('w',encoding='utf-8-sig',newline='') as f:
        w=csv.writer(f)
        w.writerow(['event','inventory','review'])
        for k in sorted(bank):
            if k.startswith('event:'):w.writerow([k,'Bank entry','Check in context'])
        for path in sorted(MEDIA.glob('growth-*.wav')):w.writerow([path.stem,'Local mix','Check in context'])
    for field in range(1,5):
        if field!=2:print(header[field],dict(Counter(x[field] for x in data)))
    print('Queue',dict(Counter(x[0] for x in data)))

if __name__=='__main__':plan(Path(sys.argv[1]))
