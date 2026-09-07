import test from 'node:test';
import assert from 'node:assert/strict';
import {readFile,stat} from 'node:fs/promises';
import path from 'node:path';
import {adapt,files,canEnter,canAcquire,presetClears,skillResult,gearValues,edgeProbability,percent} from './model.mjs';
import {dataDir,json,snapshotHashes} from './build.mjs';
const d=adapt(await Promise.all(files.map(f=>json(path.join(dataDir,f)))));
test('every node, edge and reverse item index agrees',()=>{
  assert.equal(d.nodes.size,d.graph.nodes.length);
  assert.equal(d.coverage.length,d.items.length+d.manifest.counts.materials);
  for(const c of d.coverage){
    assert.deepEqual((d.incoming.get(c.id)??[]).filter(e=>['produces','grants-starting-weapon'].includes(e.relationship)).map(e=>e.index),c.sourceEdgeIds);
    assert.deepEqual((d.outgoing.get(c.id)??[]).filter(e=>e.relationship==='consumes').map(e=>e.index),c.useEdgeIds);
    assert.equal(c.obtainable,c.sourceEdgeIds.length>0);
  }
  assert.equal(d.coverage.filter(c=>!c.obtainable).length,144);
});
test('every supplied icon is a real PNG; snapshot fingerprints cover every file',async()=>{
  const snapshot=await json(new URL('./dist/snapshot.json',import.meta.url));assert.deepEqual(await snapshotHashes(),snapshot.hashes);
  for(const icon of Object.values(d.icons)){const bytes=await readFile(path.join(dataDir,icon.path));assert.equal(bytes.subarray(0,8).toString('hex'),'89504e470d0a1a0a');}
});
test('all enabled ordinary summon pools and campaign gear distributions sum to one',()=>{
  for(const n of d.graph.nodes.filter(n=>n.kind==='campaign-stage'||n.kind==='summoning'&&n.pool.enabled)) {
    const edges=(d.outgoing.get(n.id)??[]).filter(e=>e.relationship==='produces'&&(d.nodes.get(e.target).kind==='gear'||e.target.startsWith('member:')));
    assert.ok(edges.length>0,n.id);assert.ok(Math.abs(edges.reduce((sum,e)=>sum+e.probability,0)-1)<1e-10,n.id);
  }
});
test('fresh profile and accessible tier 6 match exact acquisition gates',()=>{
  const fresh=presetClears(d,1),tier6=presetClears(d,6);
  assert.equal(canAcquire(d,fresh,'head'),false);assert.equal(canAcquire(d,fresh,'shoulder'),false);
  assert.equal(canAcquire(d,tier6,'head'),true);assert.equal(canAcquire(d,tier6,'shoulder'),true);
  for(const slot of Object.keys(d.rolls.slots).filter(s=>!['head','shoulder'].includes(s)))assert.equal(canAcquire(d,fresh,slot),true,slot);
  assert.equal(canEnter(d,fresh,'elwynn-northshire','normal',1),true);
  assert.equal(canEnter(d,fresh,'durotar-valley-of-trials','normal',1),true);
  assert.equal(canEnter(d,fresh,'elwynn-northshire','normal',2),false);
  fresh.add('elwynn-northshire:normal:1');assert.equal(canEnter(d,fresh,'elwynn-northshire','normal',2),true);
  assert.equal(canEnter(d,fresh,'elwynn-northshire','hard',1),false);
  const z=d.zones.find(z=>z.id==='elwynn-northshire');fresh.add(`${z.id}:normal:${Math.max(...z.stages.map(s=>s.number))}`);
  assert.equal(canEnter(d,fresh,z.id,'hard',1),true);assert.equal(canEnter(d,fresh,'elwynn-forest','normal',1),true);
  assert.equal(canEnter(d,fresh,z.id,'heroic',1),false);
});
test('multiple prerequisite chapters use AND and Normal finales specifically',()=>{
  const z=d.zones.find(z=>z.prerequisites?.length>1),clears=new Set();
  const parents=z.prerequisites.map(id=>d.zones.find(p=>p.id===id));
  for(const p of parents)clears.add(`${p.id}:hard:${Math.max(...p.stages.map(s=>s.number))}`);
  assert.equal(canEnter(d,clears,z.id,'normal',1),false);
  for(const p of parents.slice(0,-1))clears.add(`${p.id}:normal:${Math.max(...p.stages.map(s=>s.number))}`);
  assert.equal(canEnter(d,clears,z.id,'normal',1),false);
  const p=parents.at(-1);clears.add(`${p.id}:normal:${Math.max(...p.stages.map(s=>s.number))}`);assert.equal(canEnter(d,clears,z.id,'normal',1),true);
});
test('activity identity probabilities enumerate profile eligibility, including locked headgear',()=>{
  const source=d.graph.nodes.find(n=>n.kind==='activity-floor'&&n.gearRoll);
  for(const tier of [1,6]){
    const clears=presetClears(d,tier),edges=d.outgoing.get(source.id).filter(e=>d.nodes.get(e.target).kind==='gear');
    assert.ok(Math.abs(edges.reduce((s,e)=>s+edgeProbability(d,e,clears).value,0)-1)<1e-12);
    const helmet=edges.find(e=>d.nodes.get(e.target).slot==='head');assert.equal(edgeProbability(d,helmet,clears).value===0,tier===1);
  }
  assert.match(percent(null),/Conditional/);assert.equal(percent(0),'0%');
});
test('every skill level preserves arithmetic and capped effect chances',()=>{
  assert.equal(d.skills.length,560);
  for(const track of d.skills){assert.equal(track.maxLevel,track.steps.length+1);for(let lv=1;lv<=track.maxLevel;lv++){
    const r=skillResult(d,track,lv,true,1379),steps=track.steps.filter(s=>s.level<=lv);
    assert.equal(r.damage,steps.reduce((n,s)=>n+(s.damagePercent??0),0));
    assert.equal(r.cooldown,track.baseSkill.cooldownTurns-steps.reduce((n,s)=>n+(s.cooldownReduction??0),0));assert.ok(r.cooldown>=0);
    for(const e of r.effects){assert.ok(e.chance<=100);if(e.healing!=null)assert.equal(e.healing,Math.floor(1379*e.base*(100+e.recovery)/10000));}
  }}
});
test('recovery rounds only after full multiplication and unawakened effects use their base chance',()=>{
  const track={baseSkill:{cooldownTurns:4,unawakenedEffectChance:20,effects:[{effectId:'heal',chancePercent:95,magnitude:13}]},steps:[{level:2,recoveryPercent:10,effectChance:10,cooldownReduction:1}]};
  const effects=new Map([['heal',{behavior:'heal',magnitude:13}]]);const r=skillResult({effects},track,2,false,1379);
  assert.equal(r.effects[0].healing,197);assert.equal(r.effects[0].chance,30);assert.equal(r.cooldown,3);
  assert.equal(skillResult({effects},track,2,true,1379).effects[0].chance,100);
});
test('all gear controls use star tables, exclude main stat, and double both-hand values',()=>{
  for(const item of d.items)for(let stars=1;stars<=6;stars++)for(const main of d.rolls.slots[item.slot].allowedMainStats){
    const v=gearValues(d,item,stars,12,main),m=item.occupiesBothHands?2:1,t=d.rolls.stats[main];
    assert.equal(v.main,(t.mainBaseByStars[stars-1]+12*t.mainUpgradeByStars[stars-1])*m);
    assert.ok(v.substats.every(s=>s.stat!==main&&s.min<=s.max));
  }
  assert.deepEqual(Object.values(d.rolls.qualityStartingSubstats),[0,1,2,3,4]);
});
test('all authored campaign formations agree, including four and five waves',()=>{
  assert.deepEqual([...new Set(d.stages.map(s=>s.waves.length))].sort(),[1,3,4,5]);
  for(const s of d.stages){assert.deepEqual(s.waves.map(w=>w.enemies.length),s.waveEnemyCounts);assert.deepEqual(s,d.nodes.get(s.id));}
});
test('standalone HTML has no external scripts, styles, or data dependencies',async()=>{
  const html=await readFile(new URL('./dist/Game Atlas.html',import.meta.url),'utf8');
  assert.ok(html.includes('globalThis.atlasEmbedded='));assert.ok(!/<script[^>]+src=/.test(html));assert.ok(!/<link[^>]+rel="stylesheet"/.test(html));
  const encoded=JSON.parse(html.split('globalThis.atlasEmbedded=')[1].split(';\nconst blobCache')[0].split(';\n// Pure adapter')[0]);
  for(const file of files)assert.ok(encoded.encoded[file]);
  for(const i of Object.values(d.icons))assert.ok(encoded.encoded[i.path]);
});
