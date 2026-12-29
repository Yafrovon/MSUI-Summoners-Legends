"""Mix only Agent Two's cues, several at a time. Same recipe and checks as spellcraft.build, which stays the full build."""
import argparse
import hashlib
import json
import sqlite3
import subprocess
import wave
from concurrent.futures import ProcessPoolExecutor, ThreadPoolExecutor
from pathlib import Path

import numpy as np

import spellcraft as s


def one(job):
    label,key,layers,i,tour,hit,duration,folder,ff=job
    variants=s.BRANCH_OMISSIONS.get(label,{})
    digests=[]
    for speed in (1,2,3):
        for variant in (None,*variants):
            omit=variants[variant] if variant else s.BASE_OMISSIONS.get(label,set())
            chosen=' '.join(x for x in layers.split() if x.split(',')[0] not in omit)
            buf=s.mix(label,chosen,hit,duration,speed,False,omit,False)
            assert abs(buf.astype(float)).max()<30000,(label,speed,variant)
            trigger=hit/speed
            window=buf[round((trigger-.055)*s.RATE):round((trigger+.14)*s.RATE)].astype(float)
            assert np.sqrt(np.mean(window**2))>=40,('Empty contact',label,speed,variant)
            digests.append(hashlib.sha256(buf).hexdigest())
            name=label+('-'+variant if variant else '')+f'-{speed}.wav'
            with wave.open(str(s.OUT/name),'wb') as dst:
                dst.setparams((2,2,s.RATE,0,'NONE','NONE'));dst.writeframes(buf.tobytes())
    media=Path(folder)/'Spellcraft-frames';video=media/f'cast-{i:04}.mp4';mux=media/f'cast-{i:04}-sound.mp4'
    subprocess.run([ff,'-v','error','-y','-i',video,'-i',s.OUT/f'{label}-1.wav','-map','0:v','-map','1:a',
        '-af','adelay=350:all=1,apad','-c:v','copy','-c:a','aac','-b:a','320k','-t','3.6',mux],check=True)
    raw=np.frombuffer(subprocess.run([ff,'-v','error','-xerror','-i',mux,'-vn','-ac','2','-ar',str(s.RATE),'-f','s16le','pipe:1'],
        stdout=subprocess.PIPE,check=True).stdout,'<i2').reshape(-1,2)
    src=s.pcm(s.OUT/f'{label}-1.wav');got=raw[round(s.RATE*.35):][:len(src)]
    rho=float(np.corrcoef(got.ravel(),src[:len(got)].ravel())[0,1])
    row=dict(id=label,clip=mux.name,sha256=hashlib.sha256(video.read_bytes()).hexdigest(),takes=[x[0] for x in s.CUTS[label]],
             contact=hit,detail=s.DETAIL.get(label,[]))
    if any((label,t) in s.ARCHIVE for t,*_ in s.CUTS[label]):row['focus']=[s.focus_name(label,t) for t,*_ in s.CUTS[label]]
    if variants:row['variants']=sorted(variants)
    return tour,row,digests,rho


def build(folder,ff,only):
    recipes=list(s.rows('spellcraft.psv'));s.validate_layers(recipes);s.validate_archive(s.ARCHIVE,s.CUTS,s.DETAIL)
    details={r[0]:r[1] for r in s.rows('spellcraft-layers.psv')}
    hits={}
    for line in (s.ROOT/'_work/review/kept/Spellcraft/Timing.log').read_text('utf8').splitlines():
        if line.startswith('BOOK TIMING '):
            key,hit,length,*_=line[12:].split('|');hits[key]=(float(hit),float(length))
    jobs=[]
    with sqlite3.connect((folder/'Spellcraft.sqlite').resolve().as_uri()+'?mode=ro',uri=True) as db:
        for label,key,_,start,_,layers in recipes:
            if not label.startswith('two') or only and label not in only:continue
            i,tour=db.execute('select id,tour_key from motion_review join preview on cast_key=key where cast_key=?',(key,)).fetchone()
            assert s.CUTS[label][0][1]==float(start),label
            assert all(details[r[0]]==key for r in s.DETAIL.get(label,[])),('Detail without its row',label)
            jobs.append((label,key,layers,i,tour,*hits[tour],str(folder),str(ff)))
    with ProcessPoolExecutor(6) as pool:done=list(pool.map(one,jobs))
    mixes=json.loads((s.OUT/'mixes.json').read_text('utf8'))
    mine={x for *_,d,_ in done for x in d}
    assert len(mine)==sum(len(d) for *_,d,_ in done),'Two of my mixes are identical'
    made={j[0] for j in jobs}
    def others(p):
        base=p.stem.split('-')[0]
        return None if base in made else hashlib.sha256(s.pcm(p).tobytes()).hexdigest()
    with ThreadPoolExecutor(8) as pool:rest=set(pool.map(others,s.OUT.glob('*.wav')))
    assert not mine&rest,'A mix repeats an earlier one'
    for tour,row,_,rho in done:
        assert rho>=.95,(tour,rho)
        mixes[tour]=row;print(row['id'],round(rho,4),' '.join(row.get('variants',[])))
    (s.OUT/'mixes.json').write_text(json.dumps(mixes,indent=2),encoding='utf8')
    print(len(mine),'mixes for',len(done),'casts')


if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('folder',type=Path);p.add_argument('ffmpeg',type=Path);p.add_argument('labels',nargs='*')
    a=p.parse_args();build(a.folder,a.ffmpeg,set(a.labels))
