"""Flag similar in-engine silhouettes for human inspection. Requires Pillow and NumPy."""
from pathlib import Path
import sqlite3
import sys
import re
import csv
import numpy as np
from PIL import Image
from register import ROOT

def compare(folder):
    log=(ROOT/'_work/review/kept/Spellcraft/Gallery.log').read_text('utf8')
    keys=re.findall(r'^BOOK STUDY (.*?) · ',log,re.M)
    db=sqlite3.connect(folder/'Spellcraft.sqlite')
    info=dict(db.execute("select tour_key,key from preview"))
    if set(keys)!=set(info):raise ValueError('playlist mismatch')
    # Omit UI, use paired frames and suppress background shared by all previews.
    # This is a coarse screen-space check. Caster poses can dominate small moves.
    shots=[]
    for i,key in enumerate(keys):
        pair=[]
        for k in (0,1):
            with Image.open(folder/'Spellcraft-frames'/f'{i}-{k}.jpg') as image:
                pair.append(np.asarray(image.crop((32,12,468,238)).resize((72,38)),dtype=np.float32))
        shots.append(pair)
    shots=np.array(shots)
    scene=np.median(shots[::17],axis=0)
    silhouette=np.maximum(0,np.linalg.norm(shots-scene,axis=-1)-31)
    vectors=silhouette.reshape(len(keys),-1)
    norm=np.linalg.norm(vectors,axis=1)
    vectors/=np.maximum(1,norm[:,None])
    sim=np.triu(vectors@vectors.T,1)
    high=np.argwhere(sim>.88)
    rivals=sorted([(float(sim[i,j]),info[keys[i]],info[keys[j]]) for i,j in high],reverse=True)
    print('Review candidates',len(rivals),'low contrast',int((norm<100).sum()))
    for row in rivals[:7]:print(round(row[0],3),*row[1:])
    db.execute('drop table if exists silhouette')
    db.execute('create table silhouette(similarity real, first text, second text)')
    db.executemany('insert into silhouette values(?,?,?)',rivals)
    db.commit()
    db.close()
    with (folder/'Spellcraft-contrast.csv').open('w',encoding='utf-8-sig',newline='') as f:
        writer=csv.writer(f)
        writer.writerow(['tour_key','two_frame_contrast'])
        writer.writerows(zip(keys,norm))

if __name__=='__main__':compare(Path(sys.argv[1]))
