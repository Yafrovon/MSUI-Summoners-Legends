import {execFileSync} from 'node:child_process';
import {readFile,writeFile,mkdir,copyFile,readdir} from 'node:fs/promises';
import {createHash} from 'node:crypto';
import {fileURLToPath} from 'node:url';
import path from 'node:path';
import {adapt,files} from './model.mjs';
export const root=fileURLToPath(new URL('../../',import.meta.url));
export const dataDir=path.join(root,'docs/data/game-atlas');
export const appDir=fileURLToPath(new URL('.',import.meta.url));
export const hash=bytes=>createHash('sha256').update(bytes).digest('hex');
export const json=async p=>JSON.parse((await readFile(p,'utf8')).replace(/^\uFEFF/,''));
export async function snapshotHashes(dir=dataDir,prefix='') {
  const out={};
  for(const e of await readdir(dir,{withFileTypes:true})) {
    const rel=prefix+e.name;
    if(e.isDirectory()) Object.assign(out,await snapshotHashes(path.join(dir,e.name),rel+'/'));
    else if(e.isFile()) out[rel]=hash(await readFile(path.join(dir,e.name)));
  }
  return Object.fromEntries(Object.entries(out).sort(([a],[b])=>a.localeCompare(b)));
}
export async function build() {
  const values=await Promise.all(files.map(f=>json(path.join(dataDir,f))));
  const d=adapt(values),hashes=await snapshotHashes(),stale=[];
  for(const entry of d.manifest.sourceFiles) {
    if(hashes[entry.path]!==entry.sha256) throw Error(`Snapshot source hash mismatch: ${entry.path}`);
    try {if(hash(await readFile(path.join(root,'src/Game.Core',path.basename(entry.path))))!==entry.sha256) stale.push('src/Game.Core/'+path.basename(entry.path));} catch {stale.push('Missing current source: '+entry.path);}
  }
  stale.push(...JSON.parse(execFileSync(process.env.ATLAS_PYTHON??'python',[path.join(appDir,'verify-snapshot.py')],{encoding:'utf8',windowsHide:true})));
  for(const i of Object.values(d.icons)) if(!hashes[i.path]) throw Error('Missing icon: '+i.path);
  for(const c of d.coverage) {
    const sources=d.graph.edges.map((e,i)=>e.target===c.id&&['produces','grants-starting-weapon'].includes(e.relationship)?i:-1).filter(i=>i>=0);
    if(JSON.stringify(sources)!==JSON.stringify(c.sourceEdgeIds)) throw Error('Reverse-source mismatch: '+c.id);
    const uses=d.graph.edges.map((e,i)=>e.source===c.id&&e.relationship==='consumes'?i:-1).filter(i=>i>=0);
    if(JSON.stringify(uses)!==JSON.stringify(c.useEdgeIds)) throw Error('Reverse-use mismatch: '+c.id);
  }
  const snapshot={id:hash(JSON.stringify(hashes)),generatedUtc:d.graph.generatedUtc,hashes,stale,counts:d.manifest.counts};
  const dist=path.join(appDir,'dist');await mkdir(dist,{recursive:true});
  for(const file of ['index.html','style.css','app.mjs','model.mjs']) await copyFile(path.join(appDir,file),path.join(dist,file));
  await writeFile(path.join(dist,'snapshot.json'),JSON.stringify(snapshot,null,2)+'\n');
  const encoded={};
  for(const file of Object.keys(hashes)) encoded[file]=(await readFile(path.join(dataDir,file))).toString('base64');
  const model=(await readFile(path.join(appDir,'model.mjs'),'utf8')).replace(/^export /gm,'');
  const app=(await readFile(path.join(appDir,'app.mjs'),'utf8')).replace(/^import .*?;\r?\n/,'');
  const css=await readFile(path.join(appDir,'style.css'),'utf8');
  const script=`globalThis.atlasEmbedded=${JSON.stringify({snapshot,encoded})};\n${model}\n${app}`.replace(/<\/script/gi,'<\\/script');
  let standalone=await readFile(path.join(appDir,'index.html'),'utf8');
  standalone=standalone.replace('<link rel="stylesheet" href="/style.css">',`<style>${css}</style>`).replace('<script type="module" src="/app.mjs"></script>',()=>`<script type="module">${script}</script>`);
  await writeFile(path.join(dist,'Game Atlas.html'),standalone);
  console.log(`Built Game Atlas: ${d.graph.nodes.length} nodes, ${d.graph.edges.length} edges, ${Object.keys(d.icons).length} icons. Snapshot ${snapshot.id.slice(0,12)}.`);
  if(stale.length) console.log(`Snapshot differs from ${stale.length} current game files; the viewer will label it as an older snapshot.`);
  return snapshot;
}
if(process.argv[1]&&path.resolve(process.argv[1])===fileURLToPath(import.meta.url)) await build();
