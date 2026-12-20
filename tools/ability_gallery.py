"""Build an offline comparison browser beside the colors tour's abilities directory."""
import argparse
import base64
import json
import struct
from collections import defaultdict
from pathlib import Path

SCHOOLS = ['Fire', 'Water', 'Wind', 'Light', 'Dark']
BOSSES = {'Baron Silverlaine': ('3222', 'Dark'), 'Archmage Arugal': ('2353', 'Dark'),
          'Garr': ('12110', 'Fire'), 'Ragnaros': ('11121', 'Fire')}


def records(key):
    table = Path(__file__).resolve().parents[1] / 'content' / 'war' / (key + '.txt')
    for line in table.read_text(encoding='utf-8-sig').splitlines():
        if line.strip() and not line.startswith('#'):
            yield line.split('|')


def build(roles, output, standalone=False):
    traits = {key: row for key, *row in records('traits')}
    moves = {key: row[:3] for key, *row in records('motions')}
    cast = defaultdict(list)
    for actor in json.loads(roles.read_text(encoding='utf-8-sig')):
        cast[actor['Family']].append(actor)
    art = defaultdict(list)
    for index, _, owner, spell, motif in records('ability-art'):
        art[owner].append([int(index), spell, motif])
    if sorted(i for group in art.values() for i, *_ in group) != list(range(421)):
        raise ValueError('Missing or duplicate symbol')
    indexes = set()
    pages = []
    for page in range(46):
        file = output.parent / 'abilities' / f'abilities-{page:02}.png'
        with file.open('rb') as f:
            if struct.unpack('>II', f.read(24)[16:]) != (1280, 720):
                raise ValueError(f'Wrong size for {file}')
        if standalone:
            pages.append(base64.b64encode(file.read_bytes()).decode('ascii'))
    data = []
    for family, tiles in art.items():
        if family in BOSSES:
            display, school = BOSSES[family]
            members = [dict(Name=family, School=school, Category='Boss', Job='Boss',
                            Skills=[dict(Name=t[1], Formula='') for t in tiles])]
            effects = moves[display]
        else:
            members = cast[family]
            if [a['School'] for a in members] != SCHOOLS:
                raise ValueError(f'Missing elemental variant for {family}')
            leader, scope, stat, amount, passive, trigger = traits[family]
            effects = moves[family] + [f'{scope} · +{amount}% {stat} for the squad when leading.']
            if passive:
                effects.append(trigger)
            if [t[1] for t in tiles[3:]] != [s for s in (leader, passive) if s]:
                raise ValueError(f'Trait mapping for {family}')
            if len({tuple(s["Rule"] for s in a["Skills"]) for a in members}) != 5:
                raise ValueError(f'Duplicate kit in {family}')
            for a in members:
                for s in a["Skills"]:
                    entry = s["Art"]
                    if (entry["Family"], entry["Skill"]) != (family, s["Name"]):
                        raise ValueError(f'Active mapping for {family}')
                    indexes.add(entry["Tile"])
        if len(tiles) != len(effects):
            raise ValueError(f'Wrong tile count for {family}')
        data.append(dict(family=family, tiles=tiles, members=members, effects=effects))
    if indexes != set(range(300)) | set(range(432,828)):
        raise ValueError('Unassigned active icon')
    encoded = json.dumps(data, ensure_ascii=False).replace('<', r'\u003c')
    html = HTML.replace('__DATA__', encoded).replace('__PAGES__', json.dumps(pages))
    if standalone:
        html = html.replace(MOVIE, '')
    output.write_text(html, encoding='utf-8')


MOVIE = '<a href="Shadowfang-B12-Kits.mp4">Watch Shadowfang B12 ↗</a>'
HTML = """<!doctype html>
<html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>Ability gallery · MSUI: Summoner's Legends</title>
<style>
*{box-sizing:border-box}
body{margin:0;background:radial-gradient(ellipse at 70% 0,#163347,transparent 65%),#06111e;color:#eaf2fc;font:16px/1.45 system-ui;min-height:100vh}
main{max-width:1140px;padding:34px 24px;margin:auto}
h1,h2,p{margin:0}h1{font:38px Georgia;color:#ffdc99}h2{font:30px Georgia;margin:6px 0}
header,.controls,.title{display:flex;justify-content:space-between;align-items:center;gap:12px;flex-wrap:wrap}
a,small{color:#84d8ce}small{font:bold 11px system-ui;text-transform:uppercase;letter-spacing:1.5px}
header{padding-bottom:18px}header p,#count,.caption{color:#acbfd2;font-size:14px;margin-top:5px}
.controls{padding:15px 0;border-block:1px solid #304656}
input,select,button{border:1px solid #405a6c;border-radius:8px;background:#102232;color:inherit;font:inherit;min-height:44px;padding:8px 14px}
input,select{flex:1;min-width:0}input::placeholder{color:#abc1ce}
button,select{cursor:pointer}button:hover{background:#23435b}button:disabled{opacity:.4}
:focus-visible{outline:3px solid #43e2cd;outline-offset:3px}
.title{margin:22px 0 10px}
section{display:grid;grid-template-columns:minmax(0,1fr) minmax(295px,350px);gap:34px}
.row{display:grid;grid-template-columns:minmax(135px,1fr) repeat(5,76px);gap:10px;align-items:center;padding:10px 0;border-top:1px solid #263b4a}
.labels{font-size:13px;color:#b8c9da;text-align:center;border:0}.labels span:first-child{text-align:left}
.name{font-size:17px;font-weight:600}.job{font-size:13px;color:#b1c5d6}
.tile{padding:0;width:67px;height:67px;margin:auto;border:0;box-shadow:0 0 0 1px #526379;overflow:hidden}
.shared{outline:2px solid #84d8ce;outline-offset:2px}.moves{font-size:12px;color:#e3ddc9;margin-top:2px}.users{color:#84d8ce}
.tile[aria-pressed=true]{box-shadow:0 0 0 3px #ffdd9c,0 0 15px #e4b46161}
.sprite{display:block;width:67px;height:67px;flex:none}
aside{align-self:start;border:1px solid #395468;padding:22px;background:#102333;border-radius:16px}
aside .sprite{border-radius:8px;margin-bottom:20px}
aside p{padding:5px 0 14px}aside h2{font-size:25px}
#formula{color:#ffdb95;font-weight:bold}
#empty{padding:30px 0} [hidden]{display:none}
@media(max-width:1040px){section{grid-template-columns:1fr;gap:12px}.row{grid-template-columns:1fr repeat(5,76px)}aside .sprite{float:left;margin-right:20px}}
@media(max-width:650px){
main{padding:18px 12px}h1{font-size:30px}.controls{gap:6px}input{flex-basis:100%}button,select{padding:6px 8px}
.row{grid-template-columns:repeat(5,minmax(0,1fr));gap:7px 4px;padding:8px 0}
.labels{font-size:12px}.labels span:first-child{display:none}.person{grid-column:1/-1;display:flex;gap:7px;align-items:center;flex-wrap:wrap}
.name{font-size:14px}.tile{width:min(15vw,67px);height:min(15vw,67px);min-height:0}
.tile .sprite{transform-origin:top left;transform:scale(var(--shrink))}aside{padding:16px}.title{margin:12px 0 0}}
</style>
<main>
<header><div><small>MSUI: Summoner's Legends &nbsp; / &nbsp; Collection</small>
<h1>Ability gallery</h1><p>100 families · 4 boss kits · 817 symbols rendered in game</p></div>
""" + MOVIE + """</header>
<div class="controls"><input type="search" id="query" aria-label="Filter by family, member, ability or job" placeholder="Search family, member, skill or job">
<select id="family" aria-label="Family or boss"></select><button id="prev" aria-label="Previous family">←</button><button id="next" aria-label="Next family">→</button></div>
<p id="empty" hidden>No matches. Try a shorter name or clear the search.</p>
<div id="body"><div class="title"><h2 id="heading"></h2><span id="count"></span></div>
<section><div id="matrix"></div><aside aria-live="polite" id="detail"></aside></section>
<p class="caption">Select a symbol to see its scaling, cast or trait. Art descriptions refer to the original painting before elemental coloring.</p>
</div></main>
<script>
const data=__DATA__, schools=['Fire','Water','Wind','Light','Dark'], colors=['#ff9775','#79c7ff','#87ee9f','#ffdc82','#ce9cff'];
const labels=['Basic','Second','Signature','Leader','Passive'], el=id=>document.getElementById(id);
const pages=__PAGES__, urls=[];
function source(page){
 if(!pages.length)return 'abilities/abilities-'+String(page).padStart(2,'0')+'.png';
 if(!urls[page]){
  const bytes=Uint8Array.from(atob(pages[page]),c=>c.charCodeAt(0));
  urls[page]=URL.createObjectURL(new Blob([bytes],{type:'image/png'}));
  pages[page]=null;
 }
 return urls[page];
}
let matches=[],family=el('family');
function node(tag,parent,text,cls){
 const n=document.createElement(tag);if(cls)n.className=cls;
 if(text)n.textContent=text;parent.append(n);return n;
}
function sprite(parent,tile,j){
 // Capture pages are contiguous. The old atlas left 11 unused cells.
 const i=tile>=432?tile-11:tile;
 const n=node('span',parent,'','sprite'), k=i%18;
 n.style.backgroundImage='url('+source(Math.floor(i/18))+')';
 n.style.backgroundPosition=(-(48+(k%3*5+j)*80))+'px '+(-(87+Math.floor(k/3)*105))+'px';
}
function render(){
 const f=matches[family.selectedIndex],matrix=el('matrix');
 matrix.replaceChildren();el('heading').textContent=f.family;
 el('count').textContent=(family.selectedIndex+1)+' of '+matches.length+' · '+(f.members.length>1?'5 distinct kits':'Encounter kit');
 const header=node('div',matrix,'','row labels');
 for(const label of ['Member',...labels.slice(0,f.tiles.length)])node('span',header,label);
 for(const member of f.members){
  const row=node('div',matrix,'','row'),person=node('div',row,'','person'),j=schools.indexOf(member.School);
  node('div',person,member.Name,'name').style.color=colors[j];
  node('div',person,member.School+' · '+member.Job,'job');
  if(member.Job!=='Boss')node('div',person,member.Skills.slice(1).map(s=>s.Name).join(' / '),'moves');
  f.tiles.forEach(([i,base,motif],slot)=>{
    const skill=member.Skills[slot], name=skill?.Name||base;
    if(skill?.Art){i=skill.Art.Tile;motif=skill.Art.Motif}
    const b=node('button',row,'','tile');sprite(b,i,j);
    b.dataset.tile=i;b.title=member.School+' · '+member.Name+' · '+name;b.setAttribute('aria-label',b.title);
    b.setAttribute('aria-pressed','false');
    b.onclick=event=>{
     matrix.querySelector('[aria-pressed=true]')?.setAttribute('aria-pressed','false');
     b.setAttribute('aria-pressed','true');
     for(const icon of matrix.querySelectorAll('button'))icon.classList.toggle('shared',icon!==b&&icon.dataset.tile===String(i));
     const panel=el('detail');panel.replaceChildren();sprite(panel,i,j);
     node('small',panel,member.School+' / '+labels[slot]).style.color=colors[j];
     node('h2',panel,name);node('p',panel,member.Name+' · '+member.Job);
     if(member.Job!=='Boss'){
      const same=f.members.filter(m=>slot>2||m.Skills[slot].Art.Tile===i).map(m=>m.School);
      node('small',panel,'Used by');node('p',panel,same.join(' · '),'users');
     }
     if(skill?.Effect){
      node('small',panel,'Base effect');node('p',panel,[skill.Effect,skill.Extra,slot===2&&member.Build==='Protector'?'Shield each living ally for 100% of caster DEF.':''].filter(Boolean).join(" "));
      if(member.Gift.Slot===slot){node('small',panel,'Awakening');node('p',panel,member.Gift.Change);}
     }
     if(skill?.Formula)node('p',panel,skill.Formula).id='formula';
     node('small',panel,slot<3?'Cast':'Effect');node('p',panel,skill?.Motion||f.effects[slot]);
     node('small',panel,'Original motif');node('p',panel,motif);
     if(event.isTrusted&&innerWidth<=1040)panel.scrollIntoView({block:'nearest'});
    };
  });
 }
 matrix.querySelectorAll('button')[2].click();
}
function filter(){
 const q=el('query').value.trim().toLowerCase();
 matches=data.filter(f=>[f.family,...f.tiles.map(t=>t[1]),...f.members.flatMap(m=>[m.Name,m.Job,m.Category,...m.Skills.map(s=>s.Name)])].some(s=>s.toLowerCase().includes(q)));
 family.replaceChildren(...matches.map(f=>new Option(f.family)));
 el('body').hidden=!matches.length;el('empty').hidden=!!matches.length;
 el('prev').disabled=el('next').disabled=matches.length<2;
 if(matches.length)render();
}
function resize(){document.documentElement.style.setProperty('--shrink',Math.min(1,innerWidth*.15/67))}
addEventListener('resize',resize);resize();
el('query').oninput=filter;family.onchange=render;
function step(d){family.selectedIndex=(family.selectedIndex+d+matches.length)%matches.length;render()}
el('prev').onclick=()=>step(-1);el('next').onclick=()=>step(1);filter();
</script></html>"""

if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('roles', type=Path)
    parser.add_argument('output', type=Path)
    parser.add_argument('--standalone', action='store_true', help='Embed the captures for use on another device')
    build(**vars(parser.parse_args()))
