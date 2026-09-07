import {load,DATA,assetURL,canEnter,canAcquire,presetClears,skillResult,gearValues,percent,edgeProbability} from './model.mjs';
const $=id=>document.getElementById(id);
const el=(tag,attrs={},...children)=>{
  const n=document.createElement(tag);
  for(const [k,v] of Object.entries(attrs)) {
    if(k==='class') n.className=v;
    else if(k.startsWith('on')) n.addEventListener(k.slice(2),v);
    else if(v!=null) n.setAttribute(k,String(v));
  }
  for(const child of children.flat(Infinity)) if(child!=null) n.append(child instanceof Node?child:document.createTextNode(String(child)));
  return n;
};
const pretty=s=>s==null?'—':String(s).replace(/([a-z])([A-Z])/g,'$1 $2').replace(/[-_]/g,' ').replace(/^./,s=>s.toUpperCase());
const tag=(text,cls='')=>el('span',{class:'tag '+cls},text);
const notice=(text,warn=false)=>el('div',{class:'notice'+(warn?' warn':'')},text);
const section=(title,...children)=>el('section',{class:'detail-section'},el('h3',{},title),children);
const raw=(title,value)=>el('details',{},el('summary',{},title),el('pre',{},JSON.stringify(value,null,2)));
const facts=entries=>el('dl',{class:'facts'},entries.filter(([,v])=>v!=null).map(([k,v])=>el('div',{},el('dt',{},k),el('dd',{},v))));
const navs=[['items','◈','Items & materials'],['sources','◇','Sources & rewards'],['zones','⌘','Zone progression'],['summons','✧','Summons & skill-ups'],['coverage','◉','Coverage & gaps']];
let d,clears,view='items',selected='',page=1,filter={},searchTimer;
const pageSize=12;
const group=n=>n.id.startsWith('item:')?'items':n.kind==='summon'?'summons':n.kind==='zone'?'zones':'sources';
const href=n=>`#${group(n)}/${encodeURIComponent(n.id)}`;
const link=(id,label)=>{const n=d.nodes.get(id);return n?el('a',{href:href(n)},label??n.name):el('span',{},label??id);};
function icon(n){const i=n.icon??d.icons[n.itemId];return i?el('img',{src:assetURL(i.path),alt:'',class:'item-icon',loading:'lazy',title:i.provenance}):el('span',{class:'glyph '+(n.element??''),'aria-hidden':'true'},n.kind==='summon'?'✧':n.kind==='zone'?'⌘':'◇');}
const selectControl=(label,values,value,onchange)=>{const select=el('select',{'aria-label':label,onchange:e=>onchange(e.target.value)},values.map(v=>{const [id,name]=Array.isArray(v)?v:[v,pretty(v)];return el('option',{value:id},name);}));select.value=String(value);return el('label',{},label,select);};
function status(n) {
  if(n.kind==='gear'&&!canAcquire(d,clears,n.slot)) return tag('Slot locked','warn');
  if(n.kind==='campaign-stage') return tag(canEnter(d,clears,n.zoneId,n.difficulty,n.number)?'Entry unlocked':'Locked',canEnter(d,clears,n.zoneId,n.difficulty,n.number)?'':'warn');
  if(n.kind==='zone') {const z=d.zones.find(z=>'zone:'+z.id===n.id);const yes=canEnter(d,clears,z.id,'normal',z.stages[0].number);return tag(yes?'Entry unlocked':'Locked',yes?'':'warn');}
  if(n.kind==='crafting'&&!canAcquire(d,clears,n.slot)) return tag('Slot locked','warn');
  if(n.kind==='activity-floor') return tag('Entry requirements','gold');
  const c=d.coverageById.get(n.id);return c?tag(c.obtainable?'Source configured':'No source',c.obtainable?'':'warn'):null;
}
function stats(){return el('div',{class:'stats'},[[d.coverage.length.toLocaleString(),'Items & currencies'],[d.stages.length.toLocaleString(),'Stage / difficulty records'],[d.members.length.toLocaleString(),'Summon members'],[d.skills.length.toLocaleString(),'Skill-up tracks']].map(([num,name])=>el('div',{class:'stat'},el('strong',{},num),el('span',{},name))));}
function renderNav(){ $('nav').replaceChildren(...navs.map(([id,glyph,name])=>el('a',{href:'#'+id,class:view===id?'active':'','aria-current':view===id?'page':null},el('b',{},glyph),name)));}
function setRoute(){const [v,...parts]=location.hash.slice(1).split('/');const next=navs.some(n=>n[0]===v)?v:'items';if(next!==view){page=1;filter={};}view=next;try{selected=decodeURIComponent(parts.join('/'));}catch{selected='';}render();}
function render(){
  renderNav();const titles={items:['Items & materials','Find an item. Follow its sources. Inspect its actual rules.'],sources:['Sources & rewards','Campaign encounters, activities, shops, recipes and account rewards.'],zones:['Zone progression','24 chapters · 343 stage locations · Normal finales unlock the next chapter.'],summons:['Summons & skill-ups','140 members and every authored skill upgrade, in training order.'],coverage:['Coverage & gaps','What exists in this snapshot, where it comes from, and what is missing.']};
  $('title').textContent=titles[view][0];$('subtitle').textContent=titles[view][1];$('summary').replaceChildren(stats());
  $('profile-info').textContent=`${d.items.filter(i=>canAcquire(d,clears,i.slot)).length} / ${d.items.length} gear definitions eligible`;
  renderFilters();renderContent();
}
function candidates(){return d.graph.nodes.filter(n=>view==='items'?n.id.startsWith('item:'):view==='summons'?n.kind==='summon':view==='zones'?n.kind==='zone':view==='coverage'?d.coverageById.has(n.id):n.id.startsWith('source:')||n.kind==='activity');}
function renderFilters(){
  const fields=el('div',{class:'filters'});
  const input=el('input',{type:'search',placeholder:'Search names or IDs…','aria-label':'Search names or IDs',oninput:e=>{filter.q=e.target.value;clearTimeout(searchTimer);searchTimer=setTimeout(()=>{page=1;renderContent();},100);}});input.value=filter.q??'';
  fields.append(el('label',{},'Search catalogue',input));
  const add=(key,label,values)=>fields.append(selectControl(label,[['','All'],...values],filter[key]??'',v=>{filter[key]=v;page=1;renderContent();}));
  if(view==='items'||view==='coverage') {add('kind','Item type',['gear','material','currency']);add('slot','Equipment slot',Object.keys(d.rolls.slots));add('availability','Acquisition',[['yes','Source configured'],['no','No source'],['eligible','Slot eligible'],['locked','Slot locked']]);add('provenance','Identity provenance',[['imported','Database-linked'],['authored','Project-authored']]);add('source','Source type',[...new Set(d.graph.nodes.filter(n=>n.id.startsWith('source:')).map(n=>n.kind))].sort());}
  if(view==='sources'){add('kind','Source type',[...new Set(candidates().map(n=>n.kind))].sort());add('difficulty','Difficulty',['normal','hard','heroic']);add('floor','Floor',[...new Set(candidates().map(n=>n.floor).filter(Boolean))].sort((a,b)=>a-b).map(n=>[String(n),String(n)]));}
  if(['sources','zones','items'].includes(view)){add('zone','Chapter',d.zones.map(z=>[z.id,z.displayName]));add('tier','Progression tier',Array.from({length:10},(_,i)=>[String(i+1),String(i+1)]));}
  if(view==='summons'){add('element','Element',['fire','water','earth','light','dark']);add('grade','Natural grade',[1,2,3,4,5].map(n=>[String(n),`${n}★ natural`]));}
  fields.append(el('button',{onclick:()=>{filter={};page=1;render();}},'Reset'));$('filters').replaceChildren(fields);
}
function filtered(){return candidates().filter(n=>{
  const member=d.membersById.get(n.id.replace(/^member:/,''));
  if(filter.q&&!`${n.name} ${n.id} ${member?.awakenedName??''} ${member?.familyId??''} ${n.sourceItemEntry??''} ${member?d.skills.filter(t=>t.kitId===member.skillKitId).map(t=>t.name+' '+t.skillId).join(' '):''}`.toLowerCase().includes(filter.q.toLowerCase()))return false;
  for(const key of ['kind','slot','difficulty','floor','element']) if(filter[key]&&String(n[key])!==filter[key])return false;
  if(filter.grade&&String(n.naturalGrade)!==filter.grade)return false;
  const cov=d.coverageById.get(n.id);
  if(filter.availability==='no'&&cov?.obtainable!==false||filter.availability==='yes'&&!cov?.obtainable)return false;
  if(filter.availability==='eligible'&&(n.kind!=='gear'||!canAcquire(d,clears,n.slot))||filter.availability==='locked'&&(n.kind!=='gear'||canAcquire(d,clears,n.slot)))return false;
  if(filter.provenance&&(n.kind!=='gear'||(filter.provenance==='imported')!==!!n.sourceItemEntry))return false;
  const sourceNodes=(d.incoming.get(n.id)??[]).filter(e=>['produces','grants-starting-weapon'].includes(e.relationship)).map(e=>d.nodes.get(e.source));
  if(filter.source&&!sourceNodes.some(s=>s.kind===filter.source))return false;
  const zones=n.id.startsWith('item:')?sourceNodes.map(s=>s.zoneId):[n.zoneId??(n.kind==='zone'?n.id.slice(5):null)];
  if(filter.zone&&!zones.includes(filter.zone))return false;
  if(filter.tier&&!zones.some(id=>d.zones.find(z=>z.id===id)?.progressionTier===Number(filter.tier)))return false;
  return true;
}).sort((a,b)=>a.name.localeCompare(b.name,undefined,{numeric:true})||a.id.localeCompare(b.id));}
function catalogue(rows){
  const pages=Math.max(1,Math.ceil(rows.length/pageSize));page=Math.min(page,pages);
  return el('section',{class:'catalogue','aria-label':'Catalogue results'},el('div',{class:'list-top'},`${rows.length.toLocaleString()} results`,el('span',{},'NAME / TYPE')),
    rows.length?rows.slice((page-1)*pageSize,page*pageSize).map(n=>el('a',{class:'item-row'+(n.id===selected?' selected':''),href:href(n)},icon(n),el('span',{class:'row-copy'},el('strong',{},n.name),el('small',{},n.slot?`${pretty(n.slot)} · ${n.visual?.weaponClass??n.visual?.armorClass??'Equipment'}`:n.kind==='summon'?`${pretty(n.element)} · ${n.naturalGrade}★ natural`:pretty(n.kind))),status(n))):el('p',{class:'empty'},'No matching records. Try clearing a filter.'),
    el('div',{class:'pager'},el('button',{disabled:page<=1?'':null,onclick:()=>{page--;renderContent();}},'← Previous'),`Page ${page} / ${pages}`,el('button',{disabled:page>=pages?'':null,onclick:()=>{page++;renderContent();}},'Next →')));
}
function renderContent(){
  const rows=filtered();
  if(view==='zones'&&!selected){$('content').replaceChildren(zoneOverview(rows));return;}
  const n=selected?d.nodes.get(selected):rows[0];
  const browser=el('div',{class:'browser'+(selected?' has-selection':'')},catalogue(rows),n?detail(n):el('section',{class:'detail'},el('p',{class:'empty'},selected?'This record does not exist in the snapshot.':'Select a record to inspect it.')));
  $('content').replaceChildren(...(view==='coverage'?[coverageIntro()]:[]),browser);
}
function detail(n){return el('article',{class:'detail','aria-label':'Record details'},el('div',{class:'detail-head'},el('div',{class:'linkbar'},el('a',{href:'#'+view},'← Browse '+(view==='summons'?'summons':view)),status(n)),el('div',{class:'detail-name'},icon(n),el('div',{},el('h2',{},n.name),el('span',{class:'id'},n.id))),el('p',{},pretty(n.kind))),
  n.id.startsWith('item:')?itemDetail(n):n.kind==='summon'?summonDetail(n):n.kind==='zone'?zoneDetail(n):sourceDetail(n),section('Source record',raw('Inspect normalized record',n)));
}
function edgeList(title,edges,direction='source') {
  const host=section(`${title} · ${edges.length}`),body=el('div');host.append(body);let p=1;const size=6;
  const update=()=>{
    body.replaceChildren(...edges.slice((p-1)*size,p*size).map(e=>{const n=d.nodes.get(e[direction]),prob=edgeProbability(d,e,clears);return el('div',{class:'edge'},el('div',{class:'edge-title'},n.icon?el('img',{src:assetURL(n.icon.path),alt:'',loading:'lazy'}):null,link(n.id),status(n)),el('p',{},pretty(e.relationship),e.quantity!=null?` · Quantity: ${e.quantity}`:''),('probability' in e||prob.formula)?el('p',{class:'formula'},`Chance: ${percent(prob.value)}`,prob.formula?` · ${prob.formula}`:''):null,e.quantityFormula?el('p',{class:'formula'},`Quantity formula: ${e.quantityFormula}`):null,(e.condition||d.nodes.get(e.source)?.condition)?el('p',{},e.condition??d.nodes.get(e.source).condition):null,raw('All relationship rules',e));}));
    if(!edges.length)body.append(el('p',{},'No configured relationships in this snapshot.'));
    if(edges.length>size)body.append(el('div',{class:'pager'},el('button',{disabled:p===1?'':null,onclick:()=>{p--;update();}},'← Previous'),`${p} / ${Math.ceil(edges.length/size)}`,el('button',{disabled:p*size>=edges.length?'':null,onclick:()=>{p++;update();}},'Next →')));
  };update();return host;
}
function itemDetail(n){
  const cov=d.coverageById.get(n.id),incoming=d.incoming.get(n.id)??[],outgoing=d.outgoing.get(n.id)??[];
  return [section('Item identity',facts([['Category',pretty(n.kind)],['Slot',n.slot?pretty(n.slot):null],['Vanilla item entry',n.sourceItemEntry??(n.kind==='gear'?'Project-authored identity':null)],['Display ID',n.visual?.displayId],['Acquisition gate',n.kind==='gear'?`Accessible campaign tier ${n.unlockTier??1}`:null],['Hand occupancy',n.kind==='gear'?(n.occupiesBothHands?'Both hands':'One slot'):null]]),n.source?el('p',{},n.source):null,n.icon?el('p',{},`Art: ${n.icon.provenance} · ${n.icon.sourcePath}`):null,!cov?.obtainable?notice('No acquisition source is configured. This item exists in the rules but cannot currently be obtained through the exported sources.',true):null),
  edgeList('Where to get it',incoming.filter(e=>e.relationship==='produces')),
  incoming.some(e=>e.relationship==='grants-starting-weapon')?edgeList('Starting weapon grants',incoming.filter(e=>e.relationship==='grants-starting-weapon')):null,
  edgeList('What consumes it',outgoing.filter(e=>e.relationship==='consumes'),'target'),
  n.kind==='gear'?gearInspector(n):null];
}
function gearInspector(n){
  const host=section('Gear roll inspector',notice('Item identities do not have fixed rolled stats. These are authored possibilities; one gear reward grants one item from its pool.'));
  let stars=1,quality='common',set=d.gear.sets[0].id,upgrade=0,main=d.rolls.slots[n.slot].allowedMainStats[0];
  const body=el('div');host.append(body);
  const draw=()=>{
    const v=gearValues(d,n,stars,upgrade,main),s=d.gear.sets.find(s=>s.id===set);
    body.replaceChildren(el('div',{class:'controls'},selectControl('Gear stars',[1,2,3,4,5,6].map(i=>[i,`${i}★`]),stars,x=>{stars=Number(x);draw();}),selectControl('Quality',Object.keys(d.rolls.qualityStartingSubstats),quality,x=>{quality=x;draw();}),selectControl('Gameplay set',d.gear.sets.map(s=>[s.id,s.displayName]),set,x=>{set=x;draw();}),selectControl('Enhancement',Array.from({length:13},(_,i)=>[i,`+${i}`]),upgrade,x=>{upgrade=Number(x);draw();}),selectControl('Main stat',d.rolls.slots[n.slot].allowedMainStats,main,x=>{main=x;draw();})),
      facts([['Main stat',`${pretty(main)} +${v.main}`],['Formula',`${v.base} base + ${upgrade} × ${v.increment} per enhancement`],['Starting substats',String(d.rolls.qualityStartingSubstats[quality])],['Hand magnitude',`${v.magnitude}× (already applied to shown values)`],['Set',`${s.displayName} · ${s.pieces} pieces`],['Set effect',s.stat?`${pretty(s.stat)} +${s.value}${s.baseSpeedPercent?'% of base speed':''}${s.team?' · team bonus':''}`:`${pretty(s.behavior)} · authored value ${s.value}`]]),
      el('p',{},`At +${d.rolls.upgradeMilestones.join(', +')}, add a distinct substat until there are ${d.rolls.maximumSubstats}; then improve an existing substat. Main stat and innate cannot be repeated. Innate chance: ${d.gear.innateChancePercent}%.`),
      table(['Eligible substat','Initial / upgrade roll range'],v.substats.map(s=>[pretty(s.stat),`${s.min}–${s.max}`])),
      raw('Exact selected set definition',s),raw('Exact authored star tables',Object.fromEntries(Object.entries(d.rolls.stats).filter(([k])=>k===main||v.substats.some(s=>s.stat===k)))),
      el('p',{},'Stars, quality, set and upgrade are independent instance properties. These controls do not promise that every source supplies this combination.'));
  };draw();return host;
}
function table(headings,rows){return el('div',{class:'table-wrap'},el('table',{},el('thead',{},el('tr',{},headings.map(h=>el('th',{scope:'col'},h)))),el('tbody',{},rows.map(row=>el('tr',{},row.map(v=>el('td',{},v)))))));}
function requirementText(n){
  if(n.kind==='campaign-stage')return n.condition;
  const a=n.kind==='activity'?n:d.nodes.get('activity:'+n.activityId);
  if(!a)return n.condition;
  const list=[`At most ${a.teamSize} team members; every member must be level ${a.minimumTeamLevel??n.minimumTeamLevel??1} or higher.`];
  if(a.uniqueMembers)list.push('No duplicate members.');
  if(a.prerequisiteZone)list.push(`Clear ${d.nodes.get('zone:'+a.prerequisiteZone)?.name??a.prerequisiteZone} finale on Normal.`);
  if(!['arena','worldBoss'].includes(a.activityKind)&&n.floor>1)list.push(`Clear floor ${n.floor-1} first.`);
  if(a.activityKind==='tower')list.push('Normal and Hard progress separately. Progress resets each UTC month; rewards require a first clear in that month and difficulty.');
  if(a.activityKind==='arena')list.push('Exactly four active summons. No previous-floor gate. Weekly rewards use peak rank in a completed ISO UTC week.');
  if(a.activityKind==='worldBoss')list.push('Roster scoring expedition; rewards settle by rank rather than ordinary combat drops.');
  return list.join(' ');
}
function sourceDetail(n){
  const out=d.outgoing.get(n.id)??[],inc=d.incoming.get(n.id)??[];
  const parent=n.zoneId?'zone:'+n.zoneId:n.activityId?'activity:'+n.activityId:null;
  const result=[section('Requirements & rules',parent?el('p',{},'Part of ',link(parent)):null,requirementText(n)?notice(requirementText(n)):null,
    facts(Object.entries(n).filter(([k,v])=>!['id','kind','name','condition','sourceCode','zoneId','activityId'].includes(k)&&typeof v!=='object').map(([k,v])=>[pretty(k),v])),
    n.kind==='crafting'?notice(canAcquire(d,clears,n.slot)?'Pattern acquisition gate is open in this hypothetical profile. Currency costs still apply.':'This pattern is locked in this hypothetical profile.',!canAcquire(d,clears,n.slot)):null)];
  if(n.pool){const p=n.pool,total=p.grades.reduce((sum,b)=>sum+b.weight,0);result.push(section('Summon probabilities',notice('Base rates before hard pity. Eligible members are selected uniformly within their weighted grade and attribute bands.'),table(['Natural grade','Weight','Base band chance'],p.grades.map(b=>[`${b.grade}★`,b.weight,percent(b.weight/total)])),facts([['Allowed elements',p.elements.map(pretty).join(', ')],['Hard pity',p.hardPity?`${p.hardPity} summons; pity grade ${p.pityGrade}★`:'None'],['Shared pity group',p.pityGroup??'None']]),raw('Complete pool rules',p)));}
  if(n.kind==='special-summoning')result.push(section('Selection rules',notice('Choices and weekly exclusive rosters are dynamic. Ordinary per-member probabilities do not describe an exclusive roster.'),raw('Exact selection parameters',n.rules),sourceLinks(n)));
  if(n.offer)result.push(section('Vendor stock',facts(Object.entries(n.offer).filter(([,v])=>typeof v!=='object').map(([k,v])=>[pretty(k),v])),notice(`${n.rotationHours}-hour UTC epoch-aligned periods; ${n.rotatingSlots} rotating slots. Stock is per offer, and rotating availability follows the seeded selection.`)));
  if(n.dropBand||n.gearRoll)result.push(dropInspector(n));
  if(n.kind==='campaign-stage'||n.kind==='activity-floor')result.push(formationPanel(n));
  if(n.scene||n.arena||n.hub)result.push(section('Rooms & coordinates',n.scene?.rooms?table(['Room','World X / Y / Z','View yaw'],n.scene.rooms.map(r=>[r.name,`${r.worldX} / ${r.worldY} / ${r.worldZ}`,r.viewYawDegrees])):null,raw('Authored location',n.scene??n.arena??n.hub)));
  if(n.bossContract)result.push(section('Boss mechanics',raw('Authored boss contract',n.bossContract)));
  if(n.formula)result.push(section('World-boss scoring',notice(n.formula.formulaStatus),raw('Exact provisional coefficients and ranks',n.formula)));
  if(n.growth)result.push(section('Awakening growth',facts(Object.entries(n.growth).map(([k,v])=>[pretty(k),v]))));
  if(n.ingredients)result.push(section('Fusion ingredients',table(['Member','Current grade','Level','Awakened'],n.ingredients.map(i=>[link('member:'+i.memberId),`${i.grade}★`,i.level,String(i.awakened)]))));
  result.push(edgeList('Produces / rewards',out.filter(e=>e.relationship==='produces'),'target'),edgeList('Costs / consumed inputs',inc.filter(e=>e.relationship==='consumes')));
  if(out.some(e=>e.relationship==='awakens'))result.push(edgeList('Awakens',out.filter(e=>e.relationship==='awakens'),'target'));
  if(out.some(e=>e.relationship==='contains'))result.push(edgeList('Floors & encounters',out.filter(e=>e.relationship==='contains'),'target'));
  result.push(section('Calculation sources',sourceLinks(n)));return result;
}
function sourceLinks(n){const names=(n.sourceCode??'').split(';').map(s=>s.trim()).filter(Boolean).map(s=>s.startsWith('rules-source/')?s:'rules-source/'+s);return el('div',{class:'linkbar'},names.map(p=>el('a',{href:assetURL(p),target:'_blank'},p.split('/').at(-1))));}
function dropInspector(n){
  const band=n.dropBand,roll=n.gearRoll,starBand=band?[band.minStars,band.maxStars]:roll.stars,qualities=band?band.qualities:roll.qualities.map(q=>({quality:q,weight:1})),total=qualities.reduce((s,q)=>s+q.weight,0),sets=n.gearSetIds??roll.setIds;
  const host=section('Gear reward',notice('Victory produces exactly one gear item. Each listed identity is a candidate, not an additional guaranteed reward.'),facts([['Gear stars',`${starBand[0]}–${starBand[1]}★; uniform inclusive band`],['Gameplay set',`Uniform across ${sets.length} listed sets`],['Item selection',band?(n.targetSlot?'Uniform within target slot '+pretty(n.targetSlot):'Uniform slot, then uniform item within that slot'):'Uniform among all profile-eligible definitions']]),table(['Quality','Weight','Chance'],qualities.map(q=>[pretty(q.quality),q.weight,percent(q.weight/total)])),el('p',{},sets.map(id=>d.gear.sets.find(s=>s.id===id)?.displayName??id).join(' · ')));
  let opened=false;const calc=el('div');host.append(el('button',{onclick:()=>{opened=!opened;calc.hidden=!opened;}},'Inspect a specific combined outcome'),calc);calc.hidden=true;
  const edges=(d.outgoing.get(n.id)??[]).filter(e=>e.relationship==='produces'&&d.nodes.get(e.target)?.kind==='gear');
  if(!edges.length)return host;
  let item=edges[0].target,stars=starBand[0],quality=qualities[0].quality,set=sets[0];
  const draw=()=>{const edge=edges.find(e=>e.target===item),p=edgeProbability(d,edge,clears),ps=1/(starBand[1]-starBand[0]+1),pq=qualities.find(q=>q.quality===quality).weight/total,pt=1/sets.length;
    calc.replaceChildren(el('div',{class:'controls'},selectControl('Item identity',edges.map(e=>[e.target,d.nodes.get(e.target).name]),item,x=>{item=x;draw();}),selectControl('Stars',Array.from({length:starBand[1]-starBand[0]+1},(_,i)=>[starBand[0]+i,`${starBand[0]+i}★`]),stars,x=>{stars=Number(x);draw();}),selectControl('Quality',qualities.map(q=>q.quality),quality,x=>{quality=x;draw();}),selectControl('Set',sets.map(s=>[s,pretty(s)]),set,x=>{set=x;draw();})),notice(`Conditional on victory: ${percent(p.value==null?null:p.value*ps*pq*pt)}. Identity ${percent(p.value)} × star ${percent(ps)} × quality ${percent(pq)} × set ${percent(pt)}. ${p.formula??edge.probabilityFormula??''}`),el('p',{},'These are independent authored selections. This is not a chance to win; source entry and item acquisition gates still apply.'));
  };draw();return host;
}
function formationPanel(n){
  const a=d.nodes.get('activity:'+n.activityId),host=section('Encounter formations');
  const foe=(id,extra)=>{const member=d.membersById.get(id);const z=d.zones.find(z=>z.id===n.zoneId),enemy=z?.stageEnemies?.find(e=>e.id===id);return el('div',{class:'foe'},member?link('member:'+id):enemy?.displayName??(z?.bossId===id?z.bossDisplayName:id),el('small',{},extra??id));};
  const wavesPanel=waves=>el('div',{},waves.map((wave,i)=>el('div',{class:'wave'},el('h4',{},`WAVE ${i+1} · ${wave.length} ENEMIES`),el('div',{class:'formation'},wave.map(e=>typeof e==='string'?foe(e):el('div',{},foe(e.memberId,`${pretty(e.role)} · level ${e.level}${e.neutralAffinity?' · neutral affinity':''}`),raw('Combat stats',e.stats)))))));
  if(n.waves){host.append(wavesPanel(n.waves.map(w=>w.enemies)));return host;}
  if(n.enemyWaves){host.append(wavesPanel(n.enemyWaves));return host;}
  if(a?.activityKind==='tower'){
    const input=el('input',{type:'month','aria-label':'Tower UTC month',value:new Date().toISOString().slice(0,7)}),body=el('div');
    const draw=()=>{if(!/^\d{4}-\d{2}$/.test(input.value))return;const [year,month]=input.value.split('-').map(Number);const r=d.tower,floor=r.floors.find(f=>f.floor===n.floor),themes=Array.from({length:3},(_,w)=>r.themes[(year*12+month+n.floor*3+w)%r.themes.length]);body.replaceChildren(notice(`UTC ${input.value}. Theme index = (year × 12 + month + floor × 3 + wave index) modulo ${r.themes.length}. ${r.adaptationNote}`),wavesPanel(themes.map(t=>t.members)),floor.boss?notice(`Wave 3, first enemy becomes ${floor.bossName}; boss kit ${pretty(floor.boss)}. Barrier hits: ${(n.difficulty==='hard'?r.hardBarrierBase:r.normalBarrierBase)+Math.floor(n.floor/r.barrierFloorsPerHit)}.`):null,raw('Floor and scaling rules',{floor,normalStatScale:r.normalStatScale,hardScale:r.hardBaseScale+(n.floor-1)*r.hardFloorGrowth,hardGrade:6,hardLevel:60,hardGearStars:6,hardGearUpgrade:12}));};input.addEventListener('change',draw);host.append(el('div',{class:'controls'},el('label',{},'UTC month',input)),body);draw();return host;
  }
  if(a?.activityKind==='arena') {const defense=d.arena.defenses.find(x=>x.index===n.floor);if(defense)host.append(el('p',{},defense.name),wavesPanel([defense.members]),raw('Authored defense',defense));return host;}
  if(a?.activityKind==='raid'){host.append(notice('Single boss encounter with finite helper parties and authored raid phases.'),el('div',{class:'wave'},el('h4',{},'WAVE 1 · 1 BOSS'),a.bossName??a.name),raw('Raid tier',d.raid.floors.find(f=>f.floor===n.floor)),raw('Helpers',{members:a.helperMembers,grade:a.helperGrade,level:a.helperLevel}),raw('Raid phase rules',d.raid));return host;}
  if(a?.activityKind==='worldBoss'){host.append(notice('This is a roster score expedition. There are no ordinary combat waves.'));return host;}
  host.append(notice('No concrete formation is exported for this encounter. See its exact calculation source; no generic waves have been substituted.'),sourceLinks(n));return host;
}
function summonDetail(n){
  const m=d.membersById.get(n.id.slice(7)),inc=d.incoming.get(n.id)??[],out=d.outgoing.get(n.id)??[];
  const host=section('Skills & training',notice('Choose a hypothetical skill level to see trained steps and resulting mechanics. This does not train a player’s summon.'));
  const tracks=d.skills.filter(t=>t.kitId===m.skillKitId).sort((a,b)=>a.slot-b.slot);
  for(const t of tracks)host.append(skillCard(m,t));
  return [section('Summon identity',facts([['Awakened name',m.awakenedName],['Natural grade',`${m.naturalGrade}★`],['Element',pretty(m.element)],['Family',m.familyId],['Specialization',m.specIdentity]]),el('p',{},'Natural grade is the summoning grade. Evolved grade and character level are separate progression systems.'),raw('Base authored stats',m.stats)),host,edgeList('Summoning sources',inc.filter(e=>e.relationship==='produces')),edgeList('Awakening recipe',inc.filter(e=>e.relationship==='awakens')),edgeList('Starting weapon',out.filter(e=>e.relationship==='grants-starting-weapon'),'target'),raw('Full member appearance and identity',m)];
}
function skillCard(member,t){
  const card=el('article',{class:'skill'});let level=1,awakened=true,maxHP=10000;
  const draw=()=>{
    const b=t.baseSkill,r=skillResult(d,t,level,awakened,maxHP),sem=d.semantics.members.find(m=>m.memberId===member.id),exact=!!b.referenceSkillId&&!!sem?.exactSourceSlots?.includes(t.slot);
    const hp=el('input',{type:'number',min:1,max:10000000,value:maxHP,'aria-label':`${t.name} hypothetical maximum HP`,onchange:e=>{maxHP=Math.max(1,Math.min(10000000,Math.floor(Number(e.target.value)||1)));draw();}});
    card.replaceChildren(el('h3',{},`${t.slot}. ${t.name}`),el('span',{class:'id'},t.skillId),el('p',{},exact?`Source track · reference skill ${b.referenceSkillId} · ${sem.sourceMonster}`:b.referenceSkillId?`Project adaptation of reference skill ${b.referenceSkillId}`:'Project-authored / adapted track'),
      el('div',{class:'controls'},selectControl(`${t.name} skill level`,Array.from({length:t.maxLevel},(_,i)=>[i+1,`Level ${i+1}${i+1===t.maxLevel?' · max':''}`]),level,v=>{level=Number(v);draw();}),selectControl(`${t.name} awakening`,[['yes','Awakened'],['no','Unawakened']],awakened?'yes':'no',v=>{awakened=v==='yes';draw();}),el('label',{},'Hypothetical target max HP',hp)),
      b.requiresAwakening&&!awakened?notice('This skill is unavailable until awakening. The track below remains visible for reference.',true):null,
      facts([['Damage bonus',`+${r.damage}% (trained steps)`],['Recovery bonus',`+${r.recovery}% (healing components only)`],['Effect chance bonus',`+${r.chance} percentage points; cap 100%`],['Cooldown',`${r.cooldown} turns`],['Delivery',pretty(b.delivery)],['Target',pretty(b.target?.scope)],['Hits',b.hitCount],['Passive',b.isPassive?pretty(b.passiveTrigger):'No']]),
      table(['Skill level','Upgrade','Training state'],[[1,'Base mechanics',el('span',{class:'trained'},'Learned')],...t.steps.map(s=>[s.level,Object.entries(s).filter(([k])=>k!=='level').map(([k,v])=>`${pretty(k)} ${k==='cooldownReduction'?'−':'+'}${v}${k==='cooldownReduction'?' turn(s)':k==='effectChance'?' points':'%'}`).join(' · '),el('span',{class:s.level<=level?'trained':'untrained'},s.level<=level?'Trained':'Untrained')])]),
      r.effects.map(e=>el('div',{class:'effect'},el('strong',{},`${e.name} · ${e.chance}% effect chance`),el('p',{},`${pretty(e.applyTo)}${e.duration!=null?' · '+e.duration+' turns':''} · magnitude ${e.base}. ${e.description??''}`),e.healing!=null?el('p',{class:'formula'},`Healing before missing-HP cap: floor(${maxHP} × ${e.base} × (100 + ${e.recovery}) / 10000) = ${e.healing} HP${e.behavior==='recoveryOverTime'?' per recovery tick':''}.`):null)),
      el('p',{},t.damageFormula+' Effect chance is the application roll before target immunity/resistance checks. Recovery bonuses apply before final integer HP rounding.'),raw('Complete base damage and mechanics',b),raw('Skill track provenance',{provenance:t.provenance,semanticMapping:sem??null}));
  };draw();return card;
}
function zoneDetail(n){
  const z=d.zones.find(z=>'zone:'+z.id===n.id),controls=el('div',{class:'controls'});
  for(const diff of ['normal','hard','heroic']){const highest=Math.max(0,...z.stages.filter(s=>clears.has(`${z.id}:${diff}:${s.number}`)).map(s=>s.number));controls.append(selectControl(`${pretty(diff)} cleared through`,[[0,'None'],...z.stages.map(s=>[s.number,`Stage ${s.number}`])],highest,v=>{for(const s of z.stages){const key=`${z.id}:${diff}:${s.number}`;if(s.number<=Number(v))clears.add(key);else clears.delete(key);}$('progress').value='custom';render();}));}
  return [section('Chapter rules',notice('All prerequisite chapter finales must be cleared on Normal. Hard requires this chapter’s Normal finale; Heroic requires its Hard finale. Stages require the previous stage in that same difficulty.'),facts([['Progression tier',n.tier],['Stage locations',z.stages.length],['Enabled',String(n.enabled)]])),section('Hypothetical stage clear history',el('p',{},'Set the last cleared stage in each difficulty. Entry checks use these exact clears, including all chapter prerequisites.'),controls),edgeList('Prerequisite chapters',(d.incoming.get(n.id)??[]).filter(e=>e.relationship==='unlocks')),edgeList('Unlocks chapters',(d.outgoing.get(n.id)??[]).filter(e=>e.relationship==='unlocks'),'target'),edgeList('Stages',(d.outgoing.get(n.id)??[]).filter(e=>e.relationship==='contains'),'target'),section('Chapter location',raw('Authored location',n.hub))];
}

function zoneOverview(rows){return el('div',{},notice('Progression tier is a chapter gate, not account level, character level, natural grade, evolved grade or gear stars.'),Array.from({length:10},(_,i)=>i+1).filter(t=>rows.some(n=>n.tier===t)).map(t=>el('div',{class:'tier'},el('div',{class:'tier-label'},`TIER ${String(t).padStart(2,'0')}`),el('div',{class:'zone-grid'},rows.filter(n=>n.tier===t).map(n=>el('article',{class:'panel zone-card'},el('h3',{},link(n.id)),status(n),el('div',{class:'parents'},el('p',{},n.prerequisites.length?'Requires all Normal finales:':'Starting chapter · no prerequisites'),n.prerequisites.map(id=>el('p',{},'↳ ',link('zone:'+id))))))))));}
function coverageIntro(){const gaps=d.coverage.filter(c=>!c.obtainable);return el('section',{class:'panel wide-panel'},el('h2',{},`${gaps.length} items have no acquisition source`),el('p',{},'Five scroll currencies and 139 member-piece currencies have no configured grant, drop or purchase. The current gear catalogue contains 78 identities; it is not the full vanilla level 1–60 item database.'),el('button',{onclick:()=>{filter.availability='no';page=1;render();}},'Show missing sources'),el('div',{class:'linkbar'},el('a',{href:assetURL('FINDINGS.md'),target:'_blank'},'Snapshot findings'),el('a',{href:assetURL('item-sources.csv'),download:''},'Download source CSV'),el('a',{href:assetURL('manifest.json'),target:'_blank'},'Export manifest')));}
try {
  d=await load();clears=presetClears(d,$('progress').value);
  $('snapshot-status').replaceChildren(`Exported ${new Date(d.graph.generatedUtc).toLocaleString()} · ${d.snapshot.id.slice(0,12)}`,el('p',{},d.snapshot.stale.length?`Older snapshot: ${d.snapshot.stale.length} current game files differ.`:'Export hashes verified.'));
  $('progress').addEventListener('change',()=>{clears=presetClears(d,$('progress').value);render();});
  window.addEventListener('hashchange',setRoute);setRoute();
} catch(error){$('content').replaceChildren(notice(error.message,true));$('snapshot-status').textContent='Snapshot could not be loaded.';console.error(error);}
