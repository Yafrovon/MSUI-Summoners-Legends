"""Make the local, offline battle review from a completed Godot proof run."""
import hashlib
import json
from pathlib import Path
import re
import shutil
import sqlite3
import sys
from register import ROOT, HERE, require
from compile_scores import PROXIES
from study_bodies import MODELS

def build(folder, evidence, captures, reel=False):
    with sqlite3.connect((folder/'Spellcraft.sqlite').resolve().as_uri()+'?mode=ro',uri=True) as db:
        db.row_factory=sqlite3.Row
        rows=[dict(r) for r in db.execute("""select * from review order by batch,family,
           case element when 'Fire' then 0 when 'Water' then 1 when 'Wind' then 2 when 'Light' then 3 else 4 end,slot""")]
        shelf=[dict(r) for r in db.execute('select key,subject,file,method,line,plan from shelf order by plan desc,subject')]
        pairs=[list(r) for r in db.execute('select * from overlap order by first,second')]
        if db.execute("select 1 from sqlite_master where name='motion_review'").fetchone():
            motion={}
            for a,b,score in db.execute("select cast_key,nearest,similarity from motion_review where similarity>=0.89 order by similarity desc"):
                motion[tuple(sorted((a,b)))]=score
            pairs[:0]=[[a,b,f'Motion similarity {s:.1%}'] for (a,b),s in motion.items()]
    keys={r["tour_key"] for r in rows}
    log=(evidence/'Gallery.log').read_text(encoding='utf8')
    require(f'SCULPT PASS {len(keys)} of {len(keys)}' in log,'incomplete proof')
    require(not re.search(r'ERROR:|NONFINITE|Exception',log),'runtime diagnostics')
    seen=re.findall(r'^BOOK STUDY (.*?) · (.*?) · (\d+) recipients', log, re.M)
    ids={key:i for i,(key,title,count) in enumerate(seen)}
    require(set(ids)==keys and len(seen)==len(ids),'wrong playlist')
    media=folder/'Spellcraft-frames'
    media.mkdir(exist_ok=True)
    for i,(key,title,count) in enumerate(seen):
        require(int(count)>0,key)
        for frame in range(2):
            file=captures/f'routine-book-{i:04}-{frame}.jpg'
            require(file.stat().st_size>4096,file)
            shutil.copyfile(file,media/f'{i}-{frame}.jpg')
    for r in rows:
        r['image']=ids[r['tour_key']]
        r['castAs']=seen[r['image']][1]
        r['proxy']=r['family'] in PROXIES
    if '--compare' in sys.argv:
        from compare import compare
        compare(folder)
        with sqlite3.connect(folder/'Spellcraft.sqlite') as db:
            pairs[:0]=[[a,b,f'Frame similarity {score:.1%}'] for score,a,b in
                       db.execute('select * from silhouette where similarity>=0.965 order by similarity desc')]
    clips={}
    mixes={}
    if reel or '--reel' in sys.argv:
        audio=ROOT/'_work/packs/spellcraft-audio/mixes.json'
        mixes=json.loads(audio.read_text('utf8')) if audio.exists() else {}
        completed={}
        rigs={}
        for stamp in sorted((evidence/'reel').glob('*.json'),key=lambda p:p.stat().st_mtime_ns):
            batch=json.loads(stamp.read_text('utf8'))
            for i,key in enumerate(batch['keys'],batch['first']):
                require(ids[key]==i,(i,key))
                completed[key]=i
                rigs[key]=batch.get('rigs',{}).get(key)
        require(set(completed)==keys,'Missing reel entries')
        expected={'Sea Giant':4945,'Frost Wyrm':16033,'Wandering Shade':10553,'Wind Spirit':10315,**MODELS}
        for r in rows:
            if rigs[r['tour_key']]:
                require(str(expected[r['family']])==rigs[r['tour_key']],r['tour_key'])
                r['proxy']=False
                r['castAs']=r['castAs'].replace('proxy rig','study rig')
            name=f"cast-{r['image']:04}.mp4"
            require((media/name).stat().st_size>12000,name)
            mix=mixes.get(r['tour_key'])
            r['sound']=False
            if mix and mix['clip']==name.replace('.mp4','-sound.mp4') and (media/mix['clip']).is_file():
                if hashlib.sha256((media/name).read_bytes()).hexdigest()==mix['sha256']:
                    name=mix['clip']
                    r['sound']=True
            clips[r['proposed_key']]=[name]
    if (evidence/'10-Interrupted.mp4').is_file():
        shutil.copyfile(evidence/'10-Interrupted.mp4',media/'10-Interrupted.mp4')
        alt='10-Interrupted.mp4'
        if (media/'10-Interrupted-sound.mp4').exists() and mixes.get('book:Lucienne',{}).get('cut')==hashlib.sha256((media/alt).read_bytes()).hexdigest():
            alt='10-Interrupted-sound.mp4'
        clips.setdefault('book:Lucienne',[]).append(alt)
    reasons={}
    for a,b,why in pairs:
        reasons.setdefault(tuple(sorted([a,b])),[]).append(why)
    pairs=[[a,b,' · '.join(why)] for (a,b),why in reasons.items()]
    from verify_cast import compile_review
    review=compile_review(folder,rows,clips,mixes)
    payload=json.dumps(dict(rows=rows,shelf=shelf,pairs=pairs,clips=clips,**review),ensure_ascii=False,separators=(',',':')).replace('<',r'\u003c')
    html=(HERE/'gallery.html').read_text('utf8').replace('/*REGISTER*/',payload)
    (folder/'Spellcraft.html').write_text(html,encoding='utf8')
    standins={r['family'] for r in rows if r['proxy']}
    print(f'{len(keys)} casts, {len(keys)*2} frames, {len(shelf)} parked, {sum(map(len,clips.values()))} films, {len(standins)} families with proxies')
    return review

if __name__=='__main__':
    build(Path(sys.argv[1]),ROOT/'_work/review/kept/Spellcraft',ROOT/'_work/review/disposable')
