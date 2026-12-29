"""Export approved stat proposals as a separate file for diffing. Never write the game."""
import argparse
import hashlib
import sqlite3
from pathlib import Path


def preview(catalog, source):
    original = source.read_bytes()
    lines = original.decode('utf-8-sig').splitlines()
    with sqlite3.connect(catalog.resolve().as_uri()+'?mode=ro', uri=True) as db:
        expected = db.execute("SELECT value FROM metadata WHERE key='balance_hash'").fetchone()
        if expected != (hashlib.sha256(original).hexdigest(),):
            raise ValueError('Runtime tuning changed. Rebase the review against a fresh catalog.')
        rows = db.execute("""SELECT m.id, f.name, m.element, m.primary_pct, m.speed_adjust,
                            r.proposed_pct, r.proposed_speed
                            FROM member m JOIN review r ON m.id=r.member_id
                            JOIN family f ON f.id=m.family_id WHERE f.status='Playable' ORDER BY m.id""").fetchall()
        if len(rows)!=500 or len(lines)!=101:
            raise ValueError('Expected 500 playable review entries and 100 tuning rows')
        if db.execute("""SELECT 1 FROM pending WHERE status='Design' AND
                        (proposed_pct IS NOT NULL OR proposed_speed IS NOT NULL)""").fetchone():
            raise ValueError('Design proposals have no runtime tuning row')
    for i,(key,family,element,base,spd,pct,speed) in enumerate(rows):
        row,col=divmod(i,5)
        values=lines[row+1].split('|')
        if (key,family,element,base,spd)!=(i,values[0],['Fire','Water','Wind','Light','Dark'][col],
                                          *map(int,values[col+1].split('/'))):
            raise ValueError(f'Invalid member identity or modified baseline at {i}')
        pct=base if pct is None else pct
        speed=spd if speed is None else speed
        if not (isinstance(pct,int) and 85<=pct<=115 and isinstance(speed,int) and -8<=speed<=8):
            raise ValueError(f'Invalid proposal at {i}')
        values[col+1]=f'{pct}/{speed}'
        lines[row+1]='|'.join(values)
    nl='\r\n' if b'\r\n' in original else '\n'
    return (nl.join(lines)+(nl if original.endswith(b'\n') else '')).encode('utf8')


if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('database',type=Path)
    p.add_argument('preview',type=Path)
    args=p.parse_args()
    data=preview(args.database,Path('content/war/balance.txt'))
    with args.preview.open('xb') as out:
        out.write(data)
