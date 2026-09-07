// Pure adapter and calculations; the atlas export is never modified.
export const DATA = '/data/';
const blobCache = new Map();
export function assetURL(path) {
  const encoded=globalThis.atlasEmbedded?.encoded[path];
  if(!encoded)return DATA+path;
  if(!blobCache.has(path)) {
    const bytes=Uint8Array.from(atob(encoded),c=>c.charCodeAt(0));
    const type=path.endsWith('.png')?'image/png':path.endsWith('.json')?'application/json':'text/plain;charset=utf-8';
    blobCache.set(path,URL.createObjectURL(new Blob([bytes],{type})));
  }
  return blobCache.get(path);
}
export const files = ['atlas.json','manifest.json','items.json','stages.json','members.json','skill-ups.json','item-coverage.json','icons.json','raw/zones/zones.json','raw/rules/difficulties.json','raw/rules/alpha-progression.json','raw/rules/gear-roll-tables.json','raw/rules/gear-systems.json','raw/skills/effects.json','raw/rules/tower-encounters.json','raw/rules/raid-encounters.json','raw/rules/arena-encounters.json','raw/planning/semantic-kit-map.json'];
export function adapt(values) {
  const [graph,manifest,items,stages,members,skills,coverage,icons,zones,difficulties,alpha,rolls,gear,effects,tower,raid,arena,semantics] = values;
  const nodes = new Map(graph.nodes.map(n=>[n.id,n])), incoming = new Map(), outgoing = new Map();
  graph.edges.forEach((e,index)=>{
    if(!nodes.has(e.source)||!nodes.has(e.target)) throw Error(`Unresolved edge ${index}`);
    const edge={...e,index};
    if(!incoming.has(e.target)) incoming.set(e.target,[]);
    if(!outgoing.has(e.source)) outgoing.set(e.source,[]);
    incoming.get(e.target).push(edge); outgoing.get(e.source).push(edge);
  });
  return {tower,raid,arena,semantics,graph,manifest,items,stages,members,skills,coverage,icons,zones:zones.zones,difficulties:difficulties.difficulties,alpha,rolls,gear,effects:new Map(effects.effects.map(e=>[e.id,e])),nodes,incoming,outgoing,coverageById:new Map(coverage.map(c=>[c.id,c])),membersById:new Map(members.map(m=>[m.id,m]))};
}
export async function load() {
  if(globalThis.atlasEmbedded) {
    const {snapshot,encoded}=globalThis.atlasEmbedded;
    const values=files.map(path=>JSON.parse(new TextDecoder().decode(Uint8Array.from(atob(encoded[path]),c=>c.charCodeAt(0))).replace(/^\uFEFF/,'')));
    return {...adapt(values),snapshot};
  }
  const response=await fetch('/snapshot.json',{cache:'no-store'});
  if(!response.ok) throw Error('Build the atlas before opening it.');
  const snapshot=await response.json();
  const values=await Promise.all(files.map(async path=>{
    const r=await fetch(DATA+path,{cache:'no-store'}); if(!r.ok) throw Error(`Cannot load ${path}`);
    const bytes=await r.arrayBuffer();
    const hash=Array.from(new Uint8Array(await crypto.subtle.digest('SHA-256',bytes)),b=>b.toString(16).padStart(2,'0')).join('');
    if(snapshot.hashes[path]!==hash) throw Error(`Export changed: ${path}. Rebuild the atlas to load a consistent snapshot.`);
    return JSON.parse(new TextDecoder().decode(bytes).replace(/^\uFEFF/,''));
  }));
  return {...adapt(values),snapshot};
}
export function canEnter(d,clears,zoneId,difficulty,stageNumber) {
  const z=d.zones.find(z=>z.id===zoneId);
  if(!z?.enabled||!d.difficulties[difficulty]?.enabled||!z.stages.some(s=>s.number===stageNumber)) return false;
  const cleared=(id,diff,n)=>clears.has(`${id}:${diff}:${n}`);
  const finale=id=>Math.max(...d.zones.find(z=>z.id===id).stages.map(s=>s.number));
  if((z.prerequisites??[]).some(id=>!cleared(id,'normal',finale(id)))) return false;
  if(difficulty==='hard'&&!cleared(zoneId,'normal',finale(zoneId))) return false;
  if(difficulty==='heroic'&&!cleared(zoneId,'hard',finale(zoneId))) return false;
  const previous=z.stages.filter(s=>s.number<stageNumber).sort((a,b)=>b.number-a.number)[0];
  return !previous||cleared(zoneId,difficulty,previous.number);
}
export function canAcquire(d,clears,slot) {
  const tier=d.alpha.gearSlotUnlockTiers[slot]??1;
  return tier<=1||d.zones.some(z=>z.enabled&&z.progressionTier>=tier&&canEnter(d,clears,z.id,'normal',z.stages[0].number));
}
export function presetClears(d,tier) {
  const clears=new Set();
  // A reproducible hypothetical history: all stages/difficulties below this tier.
  for(const z of d.zones.filter(z=>z.progressionTier<Number(tier)))
    for(const difficulty of ['normal','hard','heroic']) for(const s of z.stages) clears.add(`${z.id}:${difficulty}:${s.number}`);
  return clears;
}
export function skillResult(d,track,level,awakened=true,maxHP=10000) {
  const trained=track.steps.filter(s=>s.level<=level);
  const sum=key=>trained.reduce((n,s)=>n+(s[key]??0),0);
  const b=track.baseSkill;
  return {damage:sum('damagePercent'),recovery:sum('recoveryPercent'),chance:sum('effectChance'),cooldown:b.cooldownTurns-sum('cooldownReduction'),effects:(b.effects??[]).map(e=>{
    const def=d.effects.get(e.effectId), recovery=['heal','recoveryOverTime'].includes(def?.behavior)?sum('recoveryPercent'):0;
    const base=e.magnitude??def?.magnitude??0;
    return {...e,name:def?.displayName??e.effectId,behavior:def?.behavior,description:def?.description,chance:Math.min(100,(!awakened&&b.unawakenedEffectChance!=null?b.unawakenedEffectChance:e.chancePercent)+sum('effectChance')),base,recovery,healing:['heal','recoveryOverTime'].includes(def?.behavior)?Math.max(0,Math.floor(maxHP*base*(100+recovery)/10000)):null,duration:e.durationTurns??def?.defaultDurationTurns};
  })};
}
export function gearValues(d,item,stars,upgrade,main) {
  const magnitude=item.occupiesBothHands?2:1, i=stars-1, table=d.rolls.stats[main];
  return {magnitude,main:(table.mainBaseByStars[i]+upgrade*table.mainUpgradeByStars[i])*magnitude,base:table.mainBaseByStars[i]*magnitude,increment:table.mainUpgradeByStars[i]*magnitude,substats:d.rolls.slots[item.slot].allowedSubstats.filter(s=>s!==main).map(stat=>({stat,min:d.rolls.stats[stat].initialMinByStars[i]*magnitude,max:d.rolls.stats[stat].initialMaxByStars[i]*magnitude}))};
}
export const percent=n=>n==null?'Conditional / not numerically specified':`${Number((n*100).toPrecision(6))}%`;
export function edgeProbability(d,e,clears) {
  const source=d.nodes.get(e.source),target=d.nodes.get(e.target);
  if(source?.kind==='activity-floor'&&source.gearRoll&&target?.kind==='gear') {
    const eligible=d.items.filter(i=>canAcquire(d,clears,i.slot));
    return {value:canAcquire(d,clears,target.slot)?1/eligible.length:0,formula:`Hypothetical profile: ${canAcquire(d,clears,target.slot)?1:0} / ${eligible.length} eligible item definitions. Conditional on victory and entry requirements.`};
  }
  return {value:e.probability,formula:e.probabilityFormula};
}
