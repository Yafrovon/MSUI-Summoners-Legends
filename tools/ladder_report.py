"""Build an offline, interactive combat audit from Game.Sim --ladder logs."""
import csv
import json
from collections import defaultdict
from pathlib import Path
import sys

root = Path(__file__).resolve().parents[1]
folder = Path(sys.argv[1])
target = Path(sys.argv[2])
def rows(name):
    with (folder / (name + '.csv')).open(encoding='utf-8-sig') as file:
        yield from csv.DictReader(file)

def names(name):
    return [s.split('|')[0] for s in (root / 'content/war' / (name+'.txt')).read_text(encoding='utf8').splitlines()
            if s and not s.startswith('#')]

def collect(name, key, metrics):
    totals = defaultdict(lambda:[0]*len(metrics))
    for r in rows(name):
        a = totals[key(r)]
        for i,metric in enumerate(metrics):
            a[i] += int(metric(r) if callable(metric) else r[metric])
    return totals

def step(r):
    return int(r['Snapshot'][:2])-1

def group(r):
    a,t=int(r['Area']),int(r['Tier'])
    return r['Mode']+' '+str(1+(a if r['Mode'] in ('Tower','Arena') else t))

data = dict(
    zones=names('routes'), instances=names('instances'),
    accounts=len(set(r['Seed'] for r in rows('story'))),
    floors=collect('snapshots',lambda r:f"{step(r)}-{r['Area']}-{r['Floor']}",
        ['Runs','Wins','WinTurns','Timeout','Loss1','Loss2','Loss3','Loss4']),
    paired=collect('comparison',lambda r:f"{step(r)}-{r['Tier']}",['Runs','Wins','Timeout','WinTurns']),
    story=collect('story',lambda r:f"{r['Tier']}-{(int(r['Stage'])-1)//7}",
        [lambda r:1,lambda r:r['Attempts']=='1',lambda r:r['Stars']=='3','ClearTurns','Attempts']),
    modes=collect('modes',lambda r:f"{group(r)}-{step(r)}",['Runs','Wins','Timeout']),
    repeats=collect('batches',lambda r:f"{r['Area']}-{r['Floor']}",
        [lambda r:1,lambda r:r['Done']=='20','Done']),
    climbs=sum(int(r['Wins'])>0 for r in rows('climbs')),
    other=sum(int(r['Clear']) for r in rows('other')))
target.parent.mkdir(parents=True,exist_ok=True)
html="""<!doctype html><html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>Combat progression · MSUI: Summoner's Legends</title>
<style>
*{box-sizing:border-box}body{margin:0 auto;padding:3.6vw;max-width:1290px;background:#0b1724;color:#f7f1e7;font:16px/1.55 system-ui}
h1,h2{font-family:Georgia,serif;font-weight:400;margin:8px 0}h1{font-size:clamp(32px,5vw,60px)}h2{font-size:29px}
p,details{color:#b6cbda;max-width:82ch}b,summary{color:#ffcf81}section{margin:34px 0 10px}
nav,aside{display:flex;flex-wrap:wrap;gap:6px;margin:16px 0}button,select{font:inherit;cursor:pointer;color:inherit;background:#193145;border:1px solid #42647a;padding:9px 14px;border-radius:6px}
button.on{color:#0b1724;background:#ffcf81}article{overflow:auto;padding-bottom:8px}
table{border-spacing:3px;width:100%;font-variant-numeric:tabular-nums;font-size:14px;white-space:nowrap;text-align:right}td,th{background:#122637;padding:6px 9px;border-radius:3px}th{font-weight:550;color:#c0d6e4}td:first-child,th:first-child{text-align:left;position:sticky;left:0}td[data-tip]{cursor:pointer}td[data-tip]:focus{outline:2px solid white}
header{font-size:13px;font-weight:600;letter-spacing:2px;color:#86d7c7}aside span{padding:10px 22px 12px 0;color:#b6cbda}aside b{display:block;font-size:27px}
#info{min-height:48px;border-left:3px solid #efb655;padding:6px 12px;color:#ffdfab;background:#192c3a;position:sticky;top:0;z-index:1}summary{cursor:pointer}
</style><header>MSUI: Summoner's Legends &nbsp; / &nbsp; COMBAT TESTS</header>
<h1>From first victory to repeat clears</h1><aside id="overview"></aside>
<p>Every account starts with the same three allies and six standard summons. The player earns each level, awakening, recruit and glyph. The route permits farming, changing leaders and training reserves after losses.</p>
<section><h2>Dungeon clear rates</h2><p>Choose a point in the campaign. Select a cell for its win count, average actions and losses by wave. Each test uses a copy of the earned party, even on locked floors. These fights give no rewards.</p>
<nav id="steps"></nav><div id="info" aria-live="polite"></div><article id="heat"></article></section>
<section><h2>Twenty consecutive wins</h2><p>Each eligible account starts with the same save after its dungeon climb. Each batch awards drops, reloads after ten victories and stops on the first loss. Only accounts that cleared the floor may repeat it.</p><nav id="metric"></nav><article id="repeat"></article></section>
<section><h2>Campaign difficulty</h2><p>Every row tests the same frozen party, gear and combat seeds at all three difficulties. This comparison covers stages 6 and 7 in regions 1, 5, 10, 15, 20, 25, 30, 35 and 40.</p><article id="paired"></article><h2>First campaign clears</h2><p>These parties keep growing. After Normal, even the first Hard stages can be easier for the stronger team. Three stars require a clean victory within par or with at most two surviving participants and no losses.</p><nav id="tiers"></nav><article id="campaign"></article></section>
<section><h2>Other challenges</h2><p>Single-fight win rates with the same earned parties. The last three rows compare four newly summoned reserves with those same allies after training, awakening attempts and equipment upgrades.</p><article id="modes"></article></section>
<details><summary>Test method and limits</summary><p>Deterministic seeds start at 534 and increase by 1,543. Each milestone preserves the current five allies, leader, tactics and gear. The first three checkpoints follow regions 1, 5 and 15 on Normal. The next three follow complete campaign routes. The last checkpoint follows the first dungeon climb, before recruiting reserves. The same combat seeds recur across milestones so observations are paired. Colors describe local simulated win rates. They cannot measure player skill, wall-clock play time or the win rates in other games.</p></details>
<script>
const d=DATA, $=id=>document.getElementById(id), sum=(a,i)=>Object.values(a).reduce((s,x)=>s+x[i],0), fmt=n=>n.toLocaleString('en-US');
const marks=['Region 1','Region 5','Region 15','Normal','Hard','Hell','After climb'],tiers=['Normal','Hard','Hell'],floors=Array.from({length:12},(_,i)=>i+1);
function percentage(x,n){return n===0?'—':x===n?'100%':!x?'0%':x/n>.999?'>99.9%':x/n<.001?'<0.1%':(100*x/n).toFixed(1)+'%'}
function cell(v,tip=''){
 if(!Array.isArray(v))return '<td>'+v+'</td>';
 let [n,w]=v,c=w/n;
 return '<td style="background:'+(c>=.95?'#115a54':c>=.75?'#244861':c>=.5?'#664b28':c>0?'#633535':'#202b39')+'" '+(tip?'tabindex="0" data-tip="'+tip+'"':'')+'>'+percentage(w,n)+'</td>';
}
function table(id,heads,rows){
 $(id).innerHTML='<table><thead><tr>'+heads.map(x=>'<th>'+x+'</th>').join('')+'</tr></thead><tbody>'+rows.map(row=>'<tr>'+row.map(v=>typeof v==='string'&&v.startsWith('<td')?v:cell(v)).join('')+'</tr>').join('')+'</tbody></table>';
}
function tabs(id,labels,current,draw){
 $(id).innerHTML=labels.map(x=>'<button>'+x+'</button>').join('');
 let nodes=[...$(id).children];nodes.forEach((b,i)=>b.onclick=()=>{nodes.forEach(el=>el.classList.toggle('on',el===b));draw(i)});nodes[current].click();
}
$('overview').innerHTML=[[d.accounts,'fresh accounts'],[sum(d.story,0),'stage clears'],[d.climbs,'floor clears'],[d.other,'other destinations cleared'],[sum(d.floors,0)+sum(d.modes,0)+sum(d.paired,0),'paired trials'],[sum(d.floors,3)+sum(d.modes,2)+sum(d.paired,2),'timeouts']].map(([n,label])=>'<span><b>'+fmt(n)+'</b>'+label+'</span>').join('');
tabs('steps',marks,3,m=>{
 table('heat',['Dungeon',...floors.map(f=>'B'+f)],d.instances.slice(0,20).map((name,a)=>[name,...floors.map(f=>{
  let v=d.floors[[m,a,f].join('-')], [n,w,t]=v;
  return cell(v,name+' B'+f+'   /   '+w+' of '+n+' wins. '+(w?(t/w).toFixed(1)+' actions per win. ':'')+'Losses on waves 1–4   /   '+v.slice(4).join('  ·  '));
 })]));
 let cells=$('heat').querySelectorAll('[data-tip]');
 cells.forEach(el=>el.onclick=el.onfocus=el.onmouseenter=()=>$('info').textContent=el.dataset.tip);cells[47].click();
});
tabs('metric',['Completed batches','Completion rate','Mean wins per batch'],1,metric=>{
 const areas=d.instances.slice(0,20);
 table('repeat',['Dungeon','B10','B11','B12'],['All dungeons',...areas].map((label,i)=>[label,...[10,11,12].map(f=>{
  const values=areas.map((_,a)=>d.repeats[a+'-'+f]||[0,0,0]);
  const [n,w,total]=i?values[i-1]:[0,1,2].map(j=>sum(values,j));
  if(!n)return '—';
  return metric===0?fmt(w)+' of '+fmt(n):metric===1?[n,w]:(total/n).toFixed(2);
 })]));
});
table('paired',['Party after',...tiers],marks.slice(0,6).map((label,i)=>[label,...tiers.map((_,t)=>d.paired[i+'-'+t])]));
tabs('tiers',tiers,2,t=>{
 let grid=d.zones.map((z,i)=>d.story[t+'-'+i]);
 table('campaign',['Region','First try','Three stars','Actions per win','Retries'],['All regions',...d.zones].map((z,i)=>{
 let [n,w,s,a,r]=i?grid[i-1]:grid[0].map((_,k)=>sum(grid,k));return [z,[n,w],[n,s],(a/n).toFixed(1),r-n]}));
});
let keys=[...new Set(Object.keys(d.modes).map(k=>k.split('-')[0]))].sort((a,b)=>a.localeCompare(b,'en',{numeric:true}));
table('modes',['Challenge',...marks,'Reserves','Trained'],keys.map(k=>[k.replace(/(Sanctuary|World|Raid) (.)/,(_,m,t)=>m+' '+tiers[t-1]),...Array.from({length:9},(_,i)=>d.modes[k+'-'+i]||'—')]));
</script></html>"""
target.write_text(html.replace('const d=DATA','const d='+json.dumps(data,ensure_ascii=False)),encoding='utf8')
print(target, data['accounts'], data['climbs'], data['other'])
