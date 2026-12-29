"""Check local Spellcraft films against the mixes that Godot loads."""
import argparse
import hashlib
import json
import sqlite3
import subprocess
from pathlib import Path

import numpy as np
from spellcraft import OUT, RATE, ROOT, pcm


def check(folder,ffmpeg):
    mixes=json.loads((OUT/'mixes.json').read_text(encoding='utf8'))
    films=folder/'Spellcraft-frames'
    with sqlite3.connect((folder/'Spellcraft.sqlite').resolve().as_uri()+'?mode=ro',uri=True) as db:
        individual={r[0] for r in db.execute("select tour_key from preview where execution='Individual'")}
    if individual-mixes.keys():
        raise ValueError(('Missing study sounds',sorted(individual-mixes.keys())))
    seen=set()
    correlations=[]
    for key,row in mixes.items():
        for variant in row.get('variants',[]):
            for speed in (1,2,3):
                source=pcm(OUT/f"{row['id']}-{variant}-{speed}.wav")
                digest=hashlib.sha256(source.tobytes()).digest()
                trigger=row['contact']/speed
                window=source[round((trigger-.055)*RATE):round((trigger+.14)*RATE)]
                if digest in seen or abs(source).max()>=30000 or not window.size or np.sqrt(np.mean(window**2))<40:
                    raise ValueError(('Invalid alternate mix',key,variant,speed))
                seen.add(digest)
        for cut in ([False,True] if 'cut' in row else [False]):
            label=row['id']+('-cut' if cut else '')
            video=films/('10-Interrupted-sound.mp4' if cut else row['clip'])
            original=video.with_name(video.name.replace('-sound.mp4','.mp4'))
            if hashlib.sha256(original.read_bytes()).hexdigest()!=row['cut' if cut else 'sha256']:
                raise ValueError(('Stale clip',video))
            for speed in (3,2,1):
                source=pcm(OUT/f'{label}-{speed}.wav')
                digest=hashlib.sha256(source.tobytes()).digest()
                if digest in seen or abs(source).max()>=30000:
                    raise ValueError(('Duplicate or overloaded',key,speed))
                seen.add(digest)
                trigger=(1.18 if cut else row['contact'])/speed
                window=source[round((trigger-.055)*RATE):round((trigger+.14)*RATE)]
                if not window.size or np.sqrt(np.mean(window**2))<40:
                    raise ValueError(('Empty contact',key,speed))
            proc=subprocess.run([ffmpeg,'-v','error','-xerror','-i',video,'-vn','-ac','2','-ar',str(RATE),
                                '-f','s16le','pipe:1'],stdout=subprocess.PIPE,check=True)
            decoded=np.frombuffer(proc.stdout,'<i2').reshape(-1,2)
            start=round(RATE*(.467 if cut else .35))
            sound=decoded[start:start+len(source)]
            rho=np.corrcoef(sound.ravel(),source[:len(sound)].ravel())[0,1]
            if not np.isfinite(rho) or rho<.95:raise ValueError((key,rho))
            correlations.append(rho)
    print(len(seen),'speed mixes with signal at contact,',len(correlations),
          'decoded films, minimum waveform correlation',round(min(correlations),4))


if __name__=='__main__':
    parser=argparse.ArgumentParser()
    parser.add_argument('folder',type=Path)
    parser.add_argument('ffmpeg',type=Path)
    args=parser.parse_args()
    check(args.folder,args.ffmpeg)
