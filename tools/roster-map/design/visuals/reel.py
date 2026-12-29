"""Render the ordered book playlist. Each MP4 is a complete cast at normal speed."""
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path
import argparse
import json
import re
import subprocess
import tempfile
import time
from register import ROOT,require

def main():
    cmd=argparse.ArgumentParser()
    cmd.add_argument('folder',type=Path)
    cmd.add_argument('engine',type=Path)
    cmd.add_argument('ffmpeg',type=Path)
    cmd.add_argument('--start',type=int,default=0)
    cmd.add_argument('--speed',type=int,choices=(1,2,3),default=1)
    cmd.add_argument('--variant',choices=('base','awakened','off','resist','single'),default='base',
                     help='Separate branch evidence. Only base writes gallery footage and stills.')
    cmd.add_argument('--end',type=int,default=1309)
    cmd.add_argument('--batch',type=int,default=24)
    cmd.add_argument('--workers',type=int,default=1)
    cmd.add_argument('--fauna',action='store_true',help='Recapture families using the optional book-fauna pack')
    cmd.add_argument('--missing-rigs',action='store_true',help='Only replace previews that still use a temporary body')
    args=cmd.parse_args()
    media=args.folder.resolve()/'Spellcraft-frames'
    review=ROOT/'_work/review/kept/Spellcraft'
    dest=review/'reel'
    if args.speed!=1:
        dest=review/f'reel-{args.speed}x'
        media=dest
    branch={'base':[], 'awakened':['--awakened','yes'],
            'off':['--condition','off'], 'resist':['--condition','resist'],'single':['--condition','single']}[args.variant]
    if branch:
        dest=media=review/'branches'/args.variant/f'{args.speed}x'
    dest.mkdir(parents=True,exist_ok=True)
    media.mkdir(exist_ok=True)
    proof=ROOT/'_work/review/disposable'
    proof.mkdir(exist_ok=True)
    order=[m.split(' · ')[0][11:] for m in (review/'Gallery.log').read_text('utf8').splitlines() if m.startswith('BOOK STUDY ')]
    require(len(order)==len(set(order))==1309,'Order')
    start=time.monotonic()
    selected=range(args.start,args.end)
    if args.fauna or args.missing_rigs:
        import sqlite3
        from study_bodies import MODELS
        with sqlite3.connect(args.folder/'Spellcraft.sqlite') as db:
            families=dict(db.execute('select distinct tour_key,family from review'))
        selected=[i for i in selected if families[order[i]] in MODELS]
        if args.missing_rigs:
            from verify_cast import capture_index
            current=capture_index(review)[args.speed]
            selected=[i for i in selected if current.get(i)!=(order[i],str(MODELS[families[order[i]]]))
                      and (ROOT/'_work/packs/book-fauna'/f'{MODELS[families[order[i]]]}.glb').is_file()]
            print('Replacing',len(selected),'temporary bodies',flush=True)
    spans={}
    for i in selected:
        if not spans or first+spans[first]!=i or spans[first]>=args.batch:
            first=i
            spans[first]=0
        spans[first]+=1
    def run(first):
        n=spans[first]
        stamp=f'{first:04}-{first+n:04}'
        log=dest/(stamp+'.log')
        with tempfile.TemporaryDirectory(dir=proof,prefix='spell-reel-') as tmp:
            work=Path(tmp)
            avi=work/'sculpt.avi'
            with (dest/(stamp+'-run.txt')).open('w') as out:
                subprocess.run([args.engine,'--path',ROOT/'godot','--position','-32000,-32000','--resolution','768x432',
                   '--fixed-fps','20','--disable-vsync','--log-file',log,'--write-movie',avi,'--quit-after',str(n*72+8),'--',
                   '--tour','sculpt','--books','reel','--speed',str(args.speed),'--from',str(first),'--count',str(n),'--proof',work,'--evidence',dest,*branch],
                   stdout=out,stderr=subprocess.STDOUT,check=True)
            text=log.read_text('utf8')
            require(f'SCULPT PASS {n} of 1309' in text and not re.search(r'ERROR:|NONFINITE|Exception',text),log)
            keys=re.findall(r'^BOOK STUDY (.*?) · ',text,re.M)
            require(keys==order[first:first+n],(stamp,keys))
            subprocess.run([args.ffmpeg,'-loglevel','error','-xerror','-y','-i',avi,'-frames:v',str(n*72),'-an','-pix_fmt','yuv420p',
                '-c:v','libx264','-threads','4','-crf','18','-preset','veryfast','-g','72','-keyint_min','72','-sc_threshold','0',
                '-f','segment','-segment_time','3.6','-reset_timestamps','1','-segment_start_number',str(first),work/'cast-%04d.mp4'],check=True)
            for i in range(first,first+n):
                name=f'cast-{i:04}.mp4'
                require((work/name).stat().st_size>12000,name)
                (work/name).replace(media/name)
                for k in range(2):
                    jpg=f'routine-book-{i:04}-{k}.jpg'
                    if args.speed==1 and not branch:
                        (work/jpg).replace(proof/jpg)
            rigs=dict(re.findall(r'^BOOK RIG (.*?)\|(\d+)',text,re.M))
            if args.fauna or args.missing_rigs:
                require(all(rigs.get(key)==str(MODELS[families[key]]) for key in keys),stamp)
            (dest/(stamp+'.json')).write_text(json.dumps(dict(first=first,keys=keys,rigs=rigs)),encoding='utf8')
        print(stamp,n,round(time.monotonic()-start,1),flush=True)
    with ThreadPoolExecutor(max_workers=args.workers) as jobs:
        list(jobs.map(run,spans))

if __name__=='__main__':main()
