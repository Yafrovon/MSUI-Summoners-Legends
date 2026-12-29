"""Mixes only Agent Three's cues and merges them into the local registry.

python tools/sound/three_sound.py <outputs folder> <ffmpeg> [label...]
"""
import csv
import json
import sys
from pathlib import Path
import three_cues

folder=Path(sys.argv[1]).resolve()
owned={}
with (folder/'Sound-split.csv').open(encoding='utf-8-sig') as f:
    for r in csv.DictReader(f):
        if r['owner']=='Three':owned[r['take']]=r['original_prompt']
spent={}
for label,_,focus,_,_ in three_cues.cues():
    for name,_ in focus:
        take='sc-'+name
        if take not in owned:raise SystemExit(f'{take} is not mine')
        if take in spent:raise SystemExit(f'{take} used by {spent[take]} and {label}')
        spent[take]=label
three_cues.write_rows(owned)
import spellcraft
wanted=set(sys.argv[3:]) or {c[0] for c in three_cues.cues()}
every=spellcraft.rows
spellcraft.rows=lambda name:[r for r in every(name) if name!='spellcraft.psv' or r[0] in wanted]
bank=spellcraft.OUT/'mixes.json'
before=json.loads(bank.read_text('utf8'))
spellcraft.build(folder,sys.argv[2])
before.update(json.loads(bank.read_text('utf8')))
bank.write_text(json.dumps(before,indent=2),encoding='utf8')
print(len(before),'registered mixes,',len(spent),'of',len(owned),'recordings used')
