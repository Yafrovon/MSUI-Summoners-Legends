import fs from 'node:fs/promises';
import { Workbook, FileBlob, SpreadsheetFile } from '@oai/artifact-tool';
const data=JSON.parse(await fs.readFile('index.json','utf8'));
const dir='../../outputs/roster-map';
const output=dir+'/Awakening-Atlas.xlsx';
await fs.mkdir(dir,{recursive:true});
const {tables:t,cats}=data;
const wb=Workbook.create({defaultFont:'Helvetica Neue'});
const navy='#14344B',teal='#12645D',grey='#D4E2E6',light='#E4F0F1',ink='#19364A';
const order=['Overview','Kits','Families','Spread','Legends','Moves','First','Strengthen','Changes','Second','Mix','Slots','Effects','Training','Forms','Skills','Method'];
const sheets=Object.fromEntries(order.map(n=>[n,wb.worksheets.add(n)]));
const col=n=>n>26?col(Math.floor((n-1)/26))+String.fromCharCode(65+(n-1)%26):String.fromCharCode(64+n);
const cell=(s,addr,v)=>{s.getRange(addr).values=[[v]]};
const fx=(s,addr,f)=>{s.getRange(addr).formulas=[['='+f]]};
function band(s,row,label,last){
  s.getRange('A'+row).format.rowHeight=21;
  cell(s,'B'+row,label);
  const r=s.getRange('B'+row+':'+last+row);
  r.format.fill=light;r.format.borders={preset:'outside',color:grey,style:'thin'};
  r.format.font={bold:true,color:teal,size:10};r.format.rowHeight=21;
}
function header(r){
  r.format.fill=navy;r.format.font={bold:true,size:10,color:'#FFFFFF'};r.format.horizontalAlignment='center';
  r.format.borders={insideVertical:{style:'thin',color:'#FFFFFF'}};
  r.format.wrapText=true;r.format.rowHeight=33;
}
function title(n,txt,widths,h){
  let s=sheets[n], last=col(widths.length+1);
  s.showGridLines=false;s.tabColor=teal;
  const area=s.getRange('A1:'+last+h);
  area.format.font={name:'Helvetica Neue',size:10,color:ink};area.format.rowHeight=17;area.format.verticalAlignment='center';
  s.getRange('A:A').format.columnWidth=2;
  widths.forEach((w,i)=>s.getCell(0,i+1).format.columnWidth=w);
  cell(s,'B2',txt);cell(s,'B3',n);
  const h2=s.getRange('B2:'+last+'2');
  h2.format.borders={bottom:{color:grey,style:'thin'}};h2.format.rowHeight=26;
  s.getRange('B2').format.font={size:14,bold:true,color:navy};
  s.getRange('B3').format.font={size:10,color:teal};s.getRange('B4').format.rowHeight=7;
  return s;
}
function headings(s,row,labels){
 let r=s.getRangeByIndexes(row-1,1,1,labels.length);r.values=[labels];header(r);
}
function dataTab(n,matrix){
  let s=sheets[n],N=matrix.length,k=matrix[0].length,last=col(k);
  const grid=s.getRangeByIndexes(0,0,N,k);
  const clean=v=>typeof v==='string'&&v.startsWith('=')?"'"+v:v;
  for(let i=0;i<N;i+=500){
    const batch=matrix.slice(i,i+500).map(r=>r.map(clean));
    s.getRangeByIndexes(i,0,batch.length,k).values=batch;
  }
  const table=s.tables.add('A1:'+last+N,true,'Map'+n);
  table.showFilterButton=true;
  table.style='TableStyleLight1';
  grid.format.font={name:'Helvetica Neue',size:10,color:ink};
  grid.format.verticalAlignment='center';
  grid.format.rowHeight=17;
  let lines=1;
  for(let i=0;i<k;i++){
    let values=matrix.slice(1).map(r=>r[i]).filter(x=>x!==null&&x!=='');
    const numeric=values.every(x=>typeof x==='number');
    let length=Math.max(...values.map(x=>String(x).length),0);
    let width=numeric?Math.max(13,Math.ceil(matrix[0][i].length*.7)+5):Math.max(15,Math.min(63,Math.ceil(length*1.12)+4),Math.min(24,matrix[0][i].length+4));
    const body=s.getRangeByIndexes(1,i,N-1,1);
    body.format.columnWidth=width;
    body.format.horizontalAlignment=numeric?'right':'left';
    if(!numeric&&length>width-4){body.format.wrapText=true;lines=Math.max(lines,Math.ceil(length/(width-8)))}
    if(numeric&&!/ID|key|model|Old skill|New skill|Game ID|Family ID/i.test(matrix[0][i]))body.setNumberFormat('#,##0');
  }
  if(lines>1){
    s.getRangeByIndexes(1,0,N-1,k).format.rowHeight=32;
    matrix.forEach((row,j)=>{
      let longest=Math.max(...row.map(x=>String(x??'').length));
      if(longest>96)s.getCell(j,0).format.rowHeight=16*Math.ceil(longest/46);
    });
  }
  if(n==='Effects')s.getRange('K2:L'+N).setNumberFormat('0.0');
  if(n==='Spread')s.getRange('F2:F'+N).setNumberFormat('0.0%');
  if(n==='Mix')s.getRange('I2:I'+N).setNumberFormat('0.00');
  header(s.getRange('A1:'+last+'1'));
  s.freezePanes.freezeRows(1);
  s.freezePanes.freezeColumns(['Families','Moves','Legends','Changes','First','Second','Forms','Skills'].includes(n)?2:1);
  console.log(n,N,k);
}
for(let n of order)if(t[n])dataTab(n,t[n]);
function range(n,c){return n+'!$'+c+'$2:$'+c+'$'+t[n].length}
const mix=sheets.Mix;
let calc=[];
for(let i=2;i<=t.Mix.length;i++){
 calc.push(['=IF(C'+i+'=0,G'+i+'*D'+i+'/COUNTIFS('+range("First","C")+',A'+i+'),G'+i+'*D'+i+'/C'+i+')']);
}
mix.getRange('I2:I'+t.Mix.length).formulas=calc;
const spread=sheets.Spread;
spread.getRange('F2:F'+t.Spread.length).formulas=t.Spread.slice(1).map((_,i)=>['=D'+(i+2)+'/E'+(i+2)]);
const s=title('Overview','Awakening rewards across 100 families',[29,13,13,14,14,15,15,16,15],40);
cell(s,'B5','Each member has one listed first-awakening reward. Matched counts use our natural stars and elements.');
headings(s,7,['Primary reward','SW count','SW share','Flat 500','Matched 500','Our count','Our minus matched','Flat remainder','Matched remainder']);
for(let [i,name] of cats.entries()){
 const j=i+8;
 cell(s,'B'+j,name);
 fx(s,'C'+j,'COUNTIFS('+range('First','E')+',$B'+j+')');
 fx(s,'D'+j,'C'+j+'/$C$19');
 fx(s,'G'+j,'COUNTIFS('+range('Legends','E')+',$B'+j+')');
 fx(s,'H'+j,'G'+j+'-F'+j);
 fx(s,'I'+j,'ROUND(D'+j+'*$G$19-INT(D'+j+'*$G$19),10)');
 fx(s,'J'+j,'ROUND(D'+(j+18)+'-INT(D'+(j+18)+'),10)');
 for(let [out,tail,v] of [['E','I','D'+j+'*$G$19'],['F','J','D'+(j+18)]]){
    let rem=tail+j,slots=tail==='I'?'$I$20':'$J$20';
    fx(s,out+j,'INT('+v+')+IF(COUNTIFS($'+tail+'$8:$'+tail+'$18,">"&'+rem+')+COUNTIFS($'+tail+'$8:'+rem+','+rem+')<='+slots+',1,0)');
 }
}
cell(s,'B19','Total members');
for(let c of 'CDEFGH')fx(s,c+'19','SUM('+c+'8:'+c+'18)');
s.getRange('B19:H19').format.fill=light;s.getRange('B19:H19').format.font.bold=true;
cell(s,'B20','Round up this many rows');
for(let c of 'IJ')fx(s,c+'20','ROUND(SUM('+c+'8:'+c+'18),0)');
s.getRange('C8:J20').format.horizontalAlignment='right';
s.getRange('D8:D19').setNumberFormat('0.0%');
s.getRange('I8:J18').setNumberFormat('0.000');
s.getRange('H8:H19').setNumberFormat('+#,##0;-#,##0;0');
band(s,22,'What changes for our members','J');
cell(s,'B23','The two benchmarks distribute whole members by largest remainder. Positive gaps mean more of our members use this reward.');
cell(s,'B24','The fractions below show how much each star tier contributes before rounding. See Mix for the individual elements.');
headings(s,25,['Primary reward','Flat exact','Matched exact','1 star','2 stars','3 stars','4 stars','5 stars']);
for(let j=26;j<=36;j++){
 fx(s,'B'+j,'B'+(j-18));fx(s,'C'+j,'D'+(j-18)+'*$G$19');fx(s,'D'+j,'SUM(E'+j+':I'+j+')');
 for(let k=1;k<=5;k++)fx(s,col(4+k)+j,'SUMIFS('+range('Mix','I')+','+range('Mix','F')+',$B'+j+','+range('Mix','A')+','+k+')');
}
s.getRange('C26:I36').setNumberFormat('0.00');
cell(s,'B38','Use Kits to compare post-awakening abilities. See Strengthen for all 77 existing skill upgrades and Legends for our 500 rewards.');
cell(s,'B39','Only one eligible one-star family appears in the sample. Its 4 members supply all 30 one-star estimates. See Method for details.');
const kit=title("Kits","Abilities after the first awakening",[40,14,17,18,14,18,19],36);
cell(kit,'B5','Rows count members unless labeled slots. These measures overlap. Matched values are expectations before rounding.');
headings(kit,7,['Measure','SW total','Flat 500','Matched 500','Our total','Our minus matched','Basis']);
for(let [i,[name,sw,mix,our]] of data.measures.entries()){
 const j=8+i;
 kit.getRange('B'+j+':H'+j).values=[[name,sw,null,mix,our,null,i>=10?'Approximate':i===1?'Includes traits':'Slot or field']];
 fx(kit,'D'+j,'C'+j+'*Overview!$G$19/Overview!$C$19');
 fx(kit,'G'+j,'F'+j+'-E'+j);
}
kit.getRange('C8:H20').format.horizontalAlignment='right';kit.getRange('D8:E20').setNumberFormat('#,##0.0');
kit.getRange('G8:G20').setNumberFormat('+#,##0.0;-#,##0.0;0.0');
band(kit,22,'How five siblings share skills','H');
cell(kit,'B23','Each row uses complete families only. Distinct names can share combat rules. Spread includes the full distribution from zero to five.');
headings(kit,25,['Pattern','SW families','All full SW','SW share','Our families','All full local','Our share']);
for(let [i,[label,key,quantity]] of [
 ['One basic name','S1 names',1],['Two second names','S2 names',2],['Five signature names','S3 names',5],['Five named kits','Named kits',5],['One reward type','Reward categories',1],['Five leaders','Leader holders',5],['No passive holders','Passive holders',0]].entries()){
 let j=i+26;cell(kit,'B'+j,label);
 for(let [base,game] of [[3,'SW'],[6,'Legends']]){
   let row=t.Spread.findIndex(x=>x[0]===game&&x[1]===key&&x[2]===quantity)+1;
   for(let k=0;k<3;k++)fx(kit,col(base+k)+j,'Spread!'+col(k+4)+row);
 }
}
kit.getRange('C26:H32').format.horizontalAlignment='right';
for(let c of ['E','H'])kit.getRange(c+'26:'+c+'32').setNumberFormat('0.0%');
cell(kit,'B34','Compare leader ownership here with leader unlocks on Overview. An existing leader can be moved to awakening without adding another.');
cell(kit,'B35','A passive can occupy an earlier slot. Count each passive-bearing member once even if the same trait also has a fourth slot.');
const method=title('Method','Scope, data and matching rules',[27,29,29,29,29],51);
band(method,5,'How to read the reference','F');
const rows=[
 ['Snapshot',data.date+'   SWARFARM community data. Balance changes after retrieval are outside this snapshot.'],
 ['Primary population','790 obtainable combat base forms with a direct, reciprocal first awakening link. One row per family and element.'],
 ['Excluded','10 material pairs, 46 combat forms without awakening, 293 standalone awakened forms and unavailable records.'],
 ['Link exception','Light Low Elemental 1168 is unavailable. Varis 163 points back to it and gains general resistance +15%. Excluded from rates.'],
 ['Family counts','164 families have a first awakening. 155 include all five elements. Use family ID to separate shared skill groups.'],
 ['Second awakening','85 additional transitions. All three skill IDs can change. A new identifier alone does not establish stronger gameplay.'],
 ['Forms','All 3,162 records, including materials, alternates and unavailable entries. IDs in the workbook use SWARFARM keys.'],
 ['Skills','All 5,448 skill records. Match a skill ID from Changes or the ordered list in Forms. Other denotes a nonstandard slot.'],
 ['Changes','Only different skill IDs. Numbers list percentages and turn or hit counts in text order. Check conditions at the source.'],
 ['Effects','144 reference tags. Each count is the number of members with that tag anywhere in their kit. Tags can overlap.'],
 ['Local effects','Nearest matches use the collection search index. Unmapped entries need review. Zero tagged effects can mean missing tags.'],
 ['Training','A level step is one recorded upgrade. Amounts are percentages except cooldown and harmful effect turns.'],
 ['Our data','The game exports effective kits through Fighter.Create, Gift, Fourth, Trait and MatchSlot with no gear or profile changes.'],
 ['Moves','Rest is the configured cooldown. Hits count direct strikes per target. Party and all foes count as area in our data.'],
 ['Scope of tags','Area, random and multi-hit use reference flags. Local equivalents use primary targeting and exclude incidental reactions.'],
 ['Passive holders','Counts include local innate traits and triggers. Passive slots exclude innate traits outside the fourth slot.'],
 ['Stars','Use natural grade. Each matched pool contains the same star and element. Light one-star uses the pooled star tier.'],
 ['Mix','SW count is the reference category count in that pool. Multiply its share by our cohort size. Avoid summing repeated sizes.'],
 ['Rounding','For each 500-member view, floor each category then assign leftover seats by descending fraction. Ties use row order.'],
 ['Limits','One-star evidence comes from one family. Recheck the 30 implied leader unlocks before using them for design.'],
 ['Index coverage','The Skills table includes non-playable records. The slot and training cohorts use only the stated combat population.'],
 ['Stat deltas','First and Second show observed max-level differences, including normal growth. The listed bonus can be smaller than the delta.'],
 ['Families','Name counts refer to occupied skill slots. Compare the rule column in Moves before treating names as different mechanics.'],
 ['Targets','An observed distribution is a starting point for design. The workbook does not reassign or rebalance any character.']
];
for(let [i,[key,detail]] of rows.entries()){
 cell(method,'B'+(i+6),key);cell(method,'C'+(i+6),detail);
}
band(method,31,'Public records and local rules','F');
let sources=[
 ['Monster data','SWARFARM monsters','https://swarfarm.com/api/v2/monsters/'],
 ['Skill data','SWARFARM skills','https://swarfarm.com/api/v2/skills/'],
 ['Status catalog','SWARFARM effects','https://swarfarm.com/api/v2/skill-effects/'],
 ['Reverse link','Varis record','https://swarfarm.com/api/v2/monsters/163/'],
 ['Base record','Low Elemental record','https://swarfarm.com/api/v2/monsters/1168/'],
 ['Worked example','Fire Anubis','https://swarfarm.com/bestiary/20402-fire-anubis-khmun/'],
 ['Awakening rules','Com2uS game guide','https://sw.com2us.com/en/skyarena/game']];
for(let [i,[domain,label,url]] of sources.entries()){
 let j=i+32;cell(method,'B'+j,domain);fx(method,'C'+j,'HYPERLINK("'+url+'","'+label+'")');
 method.getRange('C'+j).format.font={color:'#166798',underline:'single',size:10};
 cell(method,'D'+j,url);
}
cell(method,'B43','Strengthen');cell(method,'C43','Reviewed gameplay changes for the 77 existing skills. The primary label is editorial. Chance is activation before resistance.');
cell(method,'B44','Matched effects');cell(method,'C44','Based on each first-awakened member’s tags, weighted by our star and element mix. Treat gaps as prompts to check the skill.');
cell(method,'B40','Game rules');cell(method,'C40','Summoner’s Legends collection rules U2, U3 and U7. Battle and ability definitions come from the game project.');
cell(method,'B41','Refresh');cell(method,'C41','Regenerate the complete snapshot for a new balance patch. Precomputed profile statistics use data at the snapshot date.');
wb.worksheets.setActiveWorksheet('Overview');
console.log('calculating');
wb.recalculate();
console.log((await wb.inspect({kind:'table',range:'Overview!B7:H19',include:'values,formulas',tableMaxRows:13,tableMaxCols:7,maxChars:500})).ndjson);
console.log('results',s.getRange('E8:H19').values);
const errors=await wb.inspect({kind:'match',searchTerm:'#REF!|#DIV/0!|#VALUE!|#NAME\\?|#N/A|#NUM!|#NULL!|#SPILL!|#CALC!',options:{useRegex:true,maxResults:10},summary:'Formula scan',maxChars:450});
console.log(errors.ndjson);
console.log('exporting');
const file=await SpreadsheetFile.exportXlsx(wb);
await file.save(output);
console.log('saved',output);
for(let n of order){
  let range=n==='Overview'?'A1:J39':n==='Kits'?'A1:H35':n==='Method'?'A1:F44':('A1:'+col(Math.min(9,t[n][0].length))+'7');
  let picture=await wb.render({sheetName:n,range,scale:1,format:'png'});
  await fs.writeFile(n+'.png',new Uint8Array(await picture.arrayBuffer()));
}
console.log('review ready');