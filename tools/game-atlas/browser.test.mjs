import {createRequire} from 'node:module';
import {pathToFileURL} from 'node:url';
import {mkdir,writeFile} from 'node:fs/promises';
import path from 'node:path';
const require=createRequire(import.meta.url);
const packageRoot=process.env.ATLAS_NODE_MODULES??'C:/Users/nico/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules';
const {chromium}=require(path.join(packageRoot,'playwright'));
const browser=await chromium.launch({headless:true,channel:'chrome'});
const page=await browser.newPage({viewport:{width:1440,height:1050}});
try {
const errors=[];page.on('pageerror',e=>{errors.push(e.message);console.log('PAGE ERROR',e.message);});
await page.goto(pathToFileURL(path.resolve('tools/game-atlas/dist/Game Atlas.html')).href);
await page.getByRole('heading',{name:'Items & materials',exact:true}).waitFor();
await page.locator('.list-top').filter({hasText:'241 results'}).waitFor();
await mkdir('tools/game-atlas/qa',{recursive:true});
await page.screenshot({path:'tools/game-atlas/qa/desktop.png',fullPage:false});
console.log('Desktop loaded.');
await page.getByRole('searchbox',{name:'Search names or IDs'}).fill('Worn Fishing Hat');
await page.locator('.list-top').filter({hasText:/^1 results/}).waitFor();
await page.getByRole('link',{name:/Worn Fishing Hat.*Head/}).click();
await page.getByRole('heading',{name:'Gear roll inspector'}).waitFor();
await page.getByLabel('Gear stars',{exact:true}).selectOption('6');
await page.getByLabel('Quality',{exact:true}).selectOption('legendary');
await page.getByLabel('Enhancement',{exact:true}).selectOption('12');
await page.locator('#progress').selectOption('6');
console.log('Item search, detail and gear controls passed.');
await page.evaluate(()=>location.hash='#sources/source%3Astage%3Aelwynn-northshire%3Anormal%3A5');
await page.getByRole('heading',{name:'Encounter formations',exact:true}).waitFor();
if(await page.locator('.wave').count()!==5)throw Error('Stage 5 did not render five waves');
await page.getByRole('button',{name:'Inspect a specific combined outcome'}).click();
await page.getByLabel('Item identity',{exact:true}).selectOption({index:1});
console.log('Five-wave formation and combined probability controls passed.');
await page.evaluate(()=>location.hash='#summons/member%3Adwarf-male-priest-light');
await page.getByRole('heading',{name:'Skills & training',exact:true}).waitFor();
const skills=page.locator('.skill');if(await skills.count()!==4)throw Error('Expected four skill tracks');
await skills.first().locator('select').first().selectOption({index:2});
await skills.first().locator('select').nth(1).selectOption('no');
await page.screenshot({path:'tools/game-atlas/qa/skills.png',fullPage:true});
console.log('Summon skill tracks passed.');
await page.evaluate(()=>location.hash='#zones');
await page.getByText('TIER 10',{exact:true}).waitFor();
if(await page.locator('.zone-card').count()!==24)throw Error('Expected 24 zone cards');
await page.evaluate(()=>location.hash='#coverage');
await page.getByRole('button',{name:'Show missing sources'}).click();
await page.locator('.list-top').filter({hasText:'144 results'}).waitFor();
console.log('Zone graph and coverage gap filters passed.');
await page.setViewportSize({width:390,height:844});
await page.evaluate(()=>location.hash='#items');
await page.locator('.list-top').filter({hasText:'241 results'}).waitFor();
if(await page.evaluate(()=>document.documentElement.scrollWidth>innerWidth))throw Error('Phone viewport has horizontal overflow');
await page.screenshot({path:'tools/game-atlas/qa/phone-list.png',fullPage:true});
await page.locator('.item-row').first().click();
await page.locator('.browser.has-selection').waitFor();
if(await page.locator('.catalogue').isVisible())throw Error('Phone detail did not hide the list');
if(await page.evaluate(()=>document.documentElement.scrollWidth>innerWidth))throw Error('Phone detail has horizontal overflow');
await page.screenshot({path:'tools/game-atlas/qa/phone-detail.png',fullPage:false});
const images=await page.locator('img').evaluateAll(imgs=>imgs.filter(i=>i.complete&&i.naturalWidth===0).map(i=>i.src));
if(images.length)throw Error('Broken images: '+images.length);
console.log('Checking every item and summon detail plus all source types.');
const rendered=await page.evaluate(async()=>{
  const graph=JSON.parse(new TextDecoder().decode(Uint8Array.from(atob(globalThis.atlasEmbedded.encoded['atlas.json']),c=>c.charCodeAt(0))));
  const seen=new Set();const records=graph.nodes.filter(n=>n.id.startsWith('item:')||n.kind==='summon'||(!seen.has(n.kind)&&seen.add(n.kind)));
  for(const n of records){
    const group=n.id.startsWith('item:')?'items':n.kind==='summon'?'summons':n.kind==='zone'?'zones':'sources';
    location.hash='#'+group+'/'+encodeURIComponent(n.id);
    await new Promise(r=>requestAnimationFrame(()=>requestAnimationFrame(r)));
    if(!document.querySelector('.detail-head .id')?.textContent.includes(n.id))throw Error('Detail failed: '+n.id);
  }
  return records.length;
});
console.log('Rendered '+rendered+' records without exceptions.');
if(errors.length)throw Error(errors.join('\n'));
await writeFile('tools/game-atlas/qa/browser-results.json',JSON.stringify({desktop:[1440,1050],phone:[390,844],pageErrors:errors,brokenImages:images,passed:true},null,2));

console.log('Desktop and phone QA passed with no page errors or missing images.');

} catch(error) { console.log((await page.locator("body").innerText()).slice(0,5000)); throw error; } finally {await browser.close();}
