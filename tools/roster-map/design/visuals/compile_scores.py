"""Compile the art department's explicit part lists for the off-line Godot review."""
import csv
import json
from pathlib import Path
import re
import sqlite3
import sys
from register import ROOT, HERE, rows, require, index, drawings
from study_bodies import MODELS, FIT

# Staging bodies only. These never enter the collection or a player's saved party.
PROXIES=dict(zip("""Scarlet Commander|Scarlet Champion|Core Hound|Dwarf Rifleman|Phoenix|Faerie Dragon|Chimaera|Goblin Shredder|Tauren Shaman|Felhunter|Anubisath Sentinel|Night Elf Druid|Devilsaur|Obsidian Destroyer|Water Elemental|Human Paladin|Orc Warlock|Troll Headhunter|Night Elf Sentinel|Forsaken Apothecary|Gryphon|Voidwalker|Ogre Magus|Infernal|Sea Giant|Gnome Tinker|Ethereal|Magnataur|Frost Wyrm|Doomguard|Great Stag|Wisp|Goblin Sapper|Troll Witch Doctor|Centaur Windcaller|Tuskarr|Nether Ray|Dragonhawk|Pterrordax|Mountain Ram|Skeletal Mage|Bone Golem|Necromancer|Void Terror|Arcane Devourer|Sporeling|Tauren Spiritwalker|Dwarf Shieldbreaker|Mammoth|Silithid Drone""".split('|'),
 [0,0,67,97,27,74,34,40,31,67,41,30,21,46,13,0,14,2,97,72,62,68,19,79,42,22,66,28,75,15,84,13,5,2,28,31,43,10,38,55,11,70,73,15,46,45,31,0,55,48],strict=True))
def compile_scores(folder):
    scores=index([r for i in range(1,5) for r in rows(f'score-{i}.psv')],['family','title'])
    forms=drawings()
    live=[line.split('|')[0] for line in (ROOT/'content/war/families.txt').read_text(encoding='utf8').splitlines() if line and not line.startswith('#')]
    joined=sqlite3.connect((folder/'Spellcraft.sqlite').resolve().as_uri()+'?mode=ro',uri=True)
    joined.row_factory=sqlite3.Row
    lines=['// Compiled by tools/roster-map/design/visuals/compile_scores.py from the four score sheets.',
           'using War;', 'namespace ScrollsAndSlots;', 'public partial class Valley', '{','    static void InstallScores()','    {']
    keys=set()
    for batch in range(1,16):lines.append(f'        ScoreBatch{batch}();')
    lines.append('    }')
    modes=set()
    for batch in range(1,16):
        lines.extend([f'    static void ScoreBatch{batch}()', '    {'])
        for r in joined.execute("select * from direction where batch=? order by family,slot,case element when 'Fire' then 0 when 'Water' then 1 when 'Wind' then 2 when 'Light' then 3 else 4 end",(batch,)):
            key=r['proposed_key']
            if key in keys or r['decision']=='Staged preview':continue
            keys.add(key)
            family=r['family']
            score=scores.pop((family,r['title']),None)
            if score:
                path,a,b,palette=[score[k] for k in ('path','primary','secondary','material')]
                seq=(path,a.rstrip("0123456789"),b.rstrip("0123456789"))
                require(seq not in modes,seq)
                modes.add(seq)
            else:
                require(key==r['old_key'],key)
            role=r['target']
            active=r['kind']=='Active'
            allies=role in ('Party','One ally','Two allies','Self','Fallen ally')
            if not active:
                # Incoming attack is the default preview event. An owner-only effect must not face a foe.
                allies=not bool(re.search(r'counter|attacker|strike|hit the|bite|chase|retaliat|damage to|foe for|enemy for|steal|provoke|reduc.*bar|block buffs on|former bearer|anchor|source for|hostile follow',r['base'],re.I))
            limit={'All foes':99,'Party':99,'Two foes':2,'Two allies':2}.get(role,1)
            if not active and allies and re.search('party|all allies',r['base'],re.I):limit=99
            kind=live.index(family) if family in live else PROXIES[family]
            caption=family+'   /   '+r['element']+'   •   '+r['target']
            if family not in live:caption+='   •   proxy rig'
            flags=(1 if allies else 0)|(2 if not active else 0)|(4 if role=='Self' else 0)
            if role in ('Fallen ally','Two allies') or 'another ally' in r['base']:flags|=8
            if role=='Fallen ally':flags|=16
            title=r['title']
            def q(t):return json.dumps(t,ensure_ascii=False)
            args=f'{q(key)}, {kind}, School.{r["element"]}, {r["slot"]}, {q(title)}, {q(caption)}, {flags}, {limit}'
            hit=re.search(r'\b(two|three|[234]) (?:hits of [0-9]|times for )',r['base'],re.I)
            hits={'two':2,'three':3,'2':2,'3':3,'4':4}[hit[1].lower()] if hit else 2 if re.search(r'twice for \d+% P',r['base']) else 1
            if r['slot']<3 and not allies and re.search(r'\btwo hits\b',r['base'],re.I):hits=2
            if key=='catalog:Goblin Shredder:2:Rotor Rush':
                require(r['base'].startswith('2 × '),key)
                hits=2
            if score:
                sketch=forms.pop((family,title),None)
                model=f', {q(sketch["sculpt"])}, {q(sketch["contact"])}' if sketch else ''
                lines.append(f'        Score({args}, {q(path)}, {q(a)}, {q(b)}, {q(palette)}, {hits}{model});')
            else:lines.append(f'        Retain({args});')
        lines.append('    }')
    require(not forms, list(forms)[:10])
    require(not scores, list(scores)[:10])
    lines.append('    internal static (string, float) StudyModel(string? family) => family switch {')
    for family,i in sorted(MODELS.items()):
        lines.append(f'        "{family}" => ("../packs/book-fauna/{i}", {FIT[family]}f),')
    lines.append('        _ => ("", 1f) };')
    lines.append('}')
    path=ROOT/'godot/scripts/BookScores.cs'
    path.write_text('\n'.join(lines)+'\n',encoding='utf8',newline='\n')
    print('Compiled',len(modes),'shelved compositions and',len(keys)-len(modes),'existing cast bindings')
if __name__=='__main__':
    compile_scores(Path(sys.argv[1]))
