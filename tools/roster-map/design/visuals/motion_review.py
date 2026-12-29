"""Audit delivered clips in motion, suppressing stationary actors and UI.
Run after reel.py. A review candidate is not a judgment of art quality.
"""
import argparse
from concurrent.futures import ThreadPoolExecutor
import csv
import hashlib
from pathlib import Path
import re
import sqlite3
import subprocess
import tempfile
import numpy as np
from register import ROOT,require

def decode(item):
    ffmpeg,first,media,n=item
    with tempfile.TemporaryDirectory(dir=ROOT/'_work/review/disposable') as temp:
        manifest=Path(temp)/'clips.ffconcat'
        files=[media/f'cast-{i:04}.mp4' for i in range(first,first+n)]
        manifest.write_text("ffconcat version 1.0\n"+''.join(f"file '{file.as_posix()}'\n" for file in files),encoding='utf8')
        data=subprocess.check_output([ffmpeg,'-v','error','-xerror','-threads','2','-f','concat','-safe','0','-i',manifest,
            '-an','-filter_threads','1','-vf','scale=96:54:flags=area,format=gray','-fps_mode','passthrough','-f','rawvideo','-'])
    require(len(data)==n*72*96*54,('frame count',first,len(data)))
    full=np.frombuffer(data,dtype=np.uint8).reshape(n,72,54,96)
    area=full[:,:,1:45,4:92].astype('float32')
    require(np.min(area.mean(axis=(2,3)))>12,('black frame',first))
    # Compare to each cast's own lead-in. Ignore slight changes from film grain.
    base=np.median(area[:,2:6],axis=1)
    changes=np.maximum(np.abs(area-base[:,None])-15,0)
    # Sample energy across the entire body and aftermath, ignoring captions.
    energy=np.linalg.norm(changes.reshape(n,72,-1),axis=-1)
    active=(energy>60).sum(axis=1)
    peak=energy.max(axis=1)
    # Temporal and spatial max pooling preserve small fast projectiles.
    features=changes[:,8:64].reshape(n,7,8,22,2,44,2).max(axis=(2,4,6))
    return features.reshape(n,-1),active,peak

def cached_decode(item,version):
    # Only reuse image measurements. Recompute every nearest neighbour on
    # every run, since a single new film can change the entire pair list.
    _,first,media,n=item
    folder=ROOT/'_work/review/disposable/motion-features'
    folder.mkdir(parents=True,exist_ok=True)
    path=folder/f'{first:04}.npz'
    digest=hashlib.sha256(version)
    for i in range(first,first+n):
        digest.update(hashlib.sha256((media/f'cast-{i:04}.mp4').read_bytes()).digest())
    key=digest.hexdigest()
    if path.exists():
        try:
            with np.load(path,allow_pickle=False) as cached:
                if cached['key'].item()==key:
                    return cached['features'],cached['active'],cached['peak']
        except (OSError,ValueError,KeyError):
            pass
    features,active,peak=decode(item)
    with tempfile.NamedTemporaryFile(dir=folder,delete=False) as output:
        np.savez(output,key=key,features=features,active=active,peak=peak)
    Path(output.name).replace(path)
    return features,active,peak

def review(folder,ffmpeg,incremental=False):
    log=(ROOT/'_work/review/kept/Spellcraft/Gallery.log').read_text('utf8')
    order=re.findall(r'^BOOK STUDY (.*?) · ',log,re.M)
    db=sqlite3.connect(folder/'Spellcraft.sqlite')
    keys=dict(db.execute('select tour_key,key from preview'))
    require(len(order)==len(keys)==len(set(order)), 'Reel order')
    media=folder.resolve()/'Spellcraft-frames'
    groups=[(ffmpeg,i,media,min(20,len(order)-i)) for i in range(0,len(order),20)]
    measure=decode
    if incremental:
        version=Path(__file__).read_bytes()+hashlib.sha256(ffmpeg.read_bytes()).digest()+np.__version__.encode()
        measure=lambda item:cached_decode(item,version)
    with ThreadPoolExecutor(max_workers=5) as workers:
        vectors,spans,peaks=map(np.concatenate,zip(*workers.map(measure,groups)))
    vectors/=np.maximum(1,np.linalg.norm(vectors,axis=1,keepdims=True))
    similarity=vectors@vectors.T
    np.fill_diagonal(similarity,0)
    report=[]
    for index,tour in enumerate(order):
        other=int(similarity[index].argmax())
        report.append((index,keys[tour],int(spans[index]),round(float(peaks[index]),2),
                       keys[order[other]],round(float(similarity[index,other]),5)))
    db.execute('drop table if exists motion_review')
    db.execute('create table motion_review(id integer primary key,cast_key text unique,active_frames integer,peak real,nearest text,similarity real)')
    db.executemany('insert into motion_review values(?,?,?,?,?,?)',report)
    db.commit()
    db.close()
    with (folder/'Spellcraft-motion.csv').open('w',encoding='utf-8-sig',newline='') as handle:
        writer=csv.writer(handle)
        writer.writerow(['clip','key','active_frames','peak','nearest','similarity'])
        writer.writerows(report)
    print('Compared' if incremental else 'Decoded',len(report)*72,'frames.',len(report),'clips. Weakest movement:')
    for row in sorted(report,key=lambda r:r[3])[:5]:print(*row)
    print('Closest:')
    for row in sorted(report,key=lambda r:-r[-1])[:8]:print(*row)
    require(min(spans)>0,'Static cast')

if __name__=='__main__':
    parser=argparse.ArgumentParser()
    parser.add_argument('folder',type=Path)
    parser.add_argument('ffmpeg',type=Path)
    parser.add_argument('--incremental',action='store_true',help='Reuse measurements for byte-identical films and decoder')
    args=parser.parse_args()
    review(args.folder,args.ffmpeg,args.incremental)
