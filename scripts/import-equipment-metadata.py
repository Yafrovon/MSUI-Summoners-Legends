"""Import portable equipment facts from LOCAL read-only snapshots; never connects to a server.
Run only when intentionally refreshing the reference library. Normal authoring uses the committed JSON.
See docs/SOURCE-WORKFLOW.md for the expected snapshot files and extraction command.
"""
from pathlib import Path
import argparse,csv,json,struct,sqlite3,collections,hashlib
root=Path(__file__).resolve().parents[1]
parser=argparse.ArgumentParser()
parser.add_argument('--source-root',type=Path,default=root/'_work/sources')
parser.add_argument('--output',type=Path,default=root/'content/planning/authoring/equipment-source.json')
args=parser.parse_args();src=args.source_root.resolve()
def tsv(name):return list(csv.DictReader((src/name).open(encoding='utf-8'),delimiter='\t'))
def dbc(era,name):
 b=(src/f'{era}-dbc/{name}.dbc').read_bytes();n,f,z,_=struct.unpack_from('<4I',b,4);off=20+n*z
 def text(v):
  a=off+v
  return b[a:b.index(0,a)].decode('utf-8',errors='replace') if v and a<len(b) else ''
 return [struct.unpack_from('<'+str(f)+'I',b,20+i*z) for i in range(n)],text
sets={};itemsets={}
for era in ['vanilla','tbc']:
 rows,text=dbc(era,'ItemSet');start=9 if era=='vanilla' else 18
 for row in rows:
  sets[(era,row[0])]=text(row[1])
  for entry in row[start:start+17]:
   if entry:itemsets[(era,entry)]=row[0]
maprows,maptext=dbc('tbc','Map');maps={r[0]:{'name':maptext(r[4]),'kind':r[2]} for r in maprows}
tbc_maps={269,532,534,540,542,543,544,545,546,547,548,550,552,553,554,555,556,557,558,560,564,565,568,580,585}
assert tbc_maps<=maps.keys()
source_maps=collections.defaultdict(set);heroic_items=set()
def build_loot(era):
 refs=collections.defaultdict(list);loot=collections.defaultdict(list)
 for r in tsv(f'{era}-reference-loot.tsv'):refs[int(r['entry'])].append(r)
 for r in tsv(f'{era}-creature-loot.tsv'):loot[int(r['entry'])].append(r)
 def unpack(rows,seen=frozenset()):
  found=set()
  for r in rows:
   ref=int(r['mincountOrRef'])
   if ref<0 and -ref not in seen:found.update(unpack(refs[-ref],seen|{-ref}))
   elif ref>=0 and int(r['item'])>0:found.add(int(r['item']))
  return found
 spawn=collections.defaultdict(set)
 for r in tsv(f'{era}-creature-maps.tsv'):spawn[int(r['id'])].add(int(r['map']))
 for r in tsv(f'{era}-creatures.tsv'):
  entry=int(r.get('Entry',r.get('entry')));lid=int(r.get('LootId',r.get('loot_id')))
  for item in unpack(loot[lid]):source_maps[(era,item)].update(spawn[entry])
  if era=='tbc' and int(r.get('HeroicEntry',0)):
   heroic=int(r['HeroicEntry']);spawn[heroic].update(spawn[entry])
 if era=='tbc':
  byid={int(r['Entry']):r for r in tsv('tbc-creatures.tsv')}
  for r in tsv('tbc-heroics.tsv'):
   h=byid.get(int(r['HeroicEntry']))
   if h:
    for item in unpack(loot[int(h['LootId'])]):source_maps[(era,item)].update(spawn[int(r['Entry'])]);heroic_items.add(item)
  goloot=collections.defaultdict(list)
  for r in tsv('tbc-gameobject-loot.tsv'):goloot[int(r['entry'])].append(r)
  for r in tsv('tbc-gameobject-maps.tsv'):
   for item in unpack(goloot[int(r['lootId'])]):source_maps[(era,item)].add(int(r['map']))
build_loot('vanilla');build_loot('tbc')
db=sqlite3.connect('file:'+str(src/'classicmangos.sqlite')+'?mode=ro',uri=True);db.row_factory=sqlite3.Row
vanilla=[dict(r) for r in db.execute('SELECT entry,name,class,subclass,displayid,Quality,InventoryType,ItemLevel,RequiredLevel,itemset FROM item_template WHERE class IN (2,4)')]
tbc=[{k:(v if k=='name' else int(v)) for k,v in r.items()} for r in tsv('tbc-items.tsv')]

records={}
for era,rows in [('vanilla',vanilla),('tbc',tbc)]:
 displayrows,_=dbc(era,'ItemDisplayInfo');displays={r[0] for r in displayrows}
 records[era]=[]
 for row in rows:
  entry=row['entry'];setid=row['itemset'] or itemsets.get((era,entry),0)
  # Explicit scalar whitelist: no database row blobs or client payload bytes.
  fact={key:row[key] for key in ['entry','name','class','subclass','displayid','Quality','InventoryType','ItemLevel','RequiredLevel','itemset']}
  fact.update(sourceSetId=setid,sourceSetName=sets.get((era,setid),''),sourceMaps=sorted(source_maps[(era,entry)]),
              heroic=era=='tbc' and entry in heroic_items,displayAvailable=row['displayid'] in displays)
  records[era].append(fact)
inputs=[src/'classicmangos.sqlite']+sorted(src.glob('*.tsv'))
for era in ['vanilla','tbc']:
 inputs += [src/f'{era}-dbc/{name}.dbc' for name in ['ItemSet','ItemDisplayInfo']]
inputs.append(src/'tbc-dbc/Map.dbc')
fingerprints={p.relative_to(src).as_posix():hashlib.file_digest(p.open('rb'),'sha256').hexdigest() for p in inputs}
result=dict(schemaVersion=1,source='Local CMaNGOS Classic/TBC item and loot snapshots; original client display/set/map metadata',
            sourceHashes=fingerprints,maps={str(k):v for k,v in sorted(maps.items())},records=records)
args.output.parent.mkdir(parents=True,exist_ok=True)
args.output.write_text(json.dumps(result,ensure_ascii=False,separators=(',',':'))+'\n',encoding='utf-8')
db.close()
print(json.dumps({'output':str(args.output),'vanilla':len(vanilla),'tbc':len(tbc),'inputFiles':len(fingerprints)}))
