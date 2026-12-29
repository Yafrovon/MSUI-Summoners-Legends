"""Render a self-contained, searchable copy of the SQLite design catalog."""
import argparse
import json
import sqlite3
from pathlib import Path

parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument("database",type=Path)
parser.add_argument("output",type=Path)
args=parser.parse_args()
with sqlite3.connect(args.database.resolve().as_uri()+"?mode=ro",uri=True) as db:
    db.row_factory=sqlite3.Row
    def rows(sql):
        return [dict(x) for x in db.execute(sql)]
    roster=rows("""SELECT r.*,m.family_id,f.source,f.availability,p.url,p.s1,p.s2,p.s3,p.s4,
        c.before_pct,c.after_pct,v.score_pct,coalesce(v.band,'Untested') band,
        d.champion,d.comparison,d.difference,d.url raid_url
        FROM roster r JOIN member m ON m.id=r.id JOIN family f ON f.id=m.family_id
        JOIN peer p ON p.sw_id=m.peer_id LEFT JOIN raid_example d ON d.family_id=f.id
        LEFT JOIN comparison c ON c.id=r.id LEFT JOIN validation v ON v.id=r.id ORDER BY r.id""")
    by_id={x['id']:x for x in roster}
    for m in roster:
        m.update(stats={},moves={'Base':[],'Awakened':[]},traits=[])
    for t in rows("SELECT * FROM stats"):
        by_id[t['member_id']]['stats'][t['form']]=t
    for a in rows("SELECT * FROM ability ORDER BY member_id,form,slot"):
        by_id[a['member_id']]['moves'][a['form']].append(a)
    for t in rows("SELECT * FROM trait"):
        by_id[t['member_id']]['traits'].append(t)
    data=json.dumps([roster,rows("SELECT * FROM formula")],ensure_ascii=False,separators=(',',':'))
html=Path(__file__).with_name("viewer.html").read_text(encoding="utf8")
with args.output.open("x",encoding="utf8") as out:
    out.write(html.replace("/*CATALOG*/",data.replace('<',r'\u003c')))
