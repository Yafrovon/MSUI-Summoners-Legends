"""Build the private, offline art browser. Run from the project root after IconIndex."""
import collections, concurrent.futures, csv, json, struct, hashlib, pathlib, re, shutil
from PIL import Image
from colorsys import rgb_to_hsv

P=pathlib.Path
source=P('_work/icon-source')
quest=P('_work/extracted')
sources=collections.defaultdict(list)
refs=collections.defaultdict(set)
item=collections.defaultdict(set)
def dbc(path):
    dat=path.read_bytes()
    count,n,size,length=struct.unpack_from('<4I',dat,4)
    assert size==n*4 and 20+size*count+length==len(dat)
    rec=struct.Struct('<%dI'%n)
    def string(offset):
        pos=20+count*size+offset
        return dat[pos:dat.index(b'\0',pos)].decode('utf8','replace')
    for i in range(count):yield rec.unpack_from(dat,20+i*size),string

def stem(x):return x.replace('\\','/').split('/')[-1].split('.')[0].lower().strip()
allnames=set()
for path in sorted(source.glob('*-SpellIcon.dbc')):
    era=path.name.split('-')[0]
    names={r[0]:stem(s(r[1])) for r,s in dbc(path)}
    allnames.update(names.values())
    for r,s in dbc(source/(era+'-Spell.dbc')):
        k={173:117,216:124,234:133}[len(r)]
        for icon in r[k:k+2]:
            if icon in names and icon and r[k+3]:
                refs[names[icon]].add((r[0],s(r[k+3]).replace('\n',' ')))
    for r,s in dbc(source/(era+'-ItemDisplayInfo.dbc')):
        if r[5]:item[r[0]].add(stem(s(r[5])))

for row in csv.reader((source/'index.tsv').open(),delimiter='\t'):
    client,provider,path,local=row
    sources[source/'art'/local].append((client,provider,path,stem(path)))

def digest(path):return hashlib.sha256(path.read_bytes()).hexdigest()
for folder in [quest/'menu-icons',quest/'packs/vanilla-spell-icons.icon-source',P('_work/war-media')]:
    paths=sorted(folder.glob('source-*.png' if folder.name=='war-media' else '*.png'))
    cache=P('_work/'+folder.name+'.json')
    if not cache.exists() or len(paths)!=len(json.loads(cache.read_bytes())) or any(x.stat().st_mtime>cache.stat().st_mtime for x in paths):
        with concurrent.futures.ThreadPoolExecutor(max_workers=10) as pool:
            cache.write_text(json.dumps(list(zip(pool.map(digest,paths),[x.name for x in paths]))))
    unique={}
    for h,name in json.loads(cache.read_bytes()):
        p=unique.setdefault(h,folder/name)
        alias=name.removesuffix('.png').lower()
        if alias.startswith('ability-'):alias=alias[8:]
        if alias.startswith('display-') and alias[8:].isdigit():alias=next(iter(sorted(item[int(alias[8:])])),alias)
        sources[p].append(('War' if folder.name=='war-media' else 'Quest',folder.name,name,alias))

tags={
    'fire':'fire burn lava flame molten magma inferno blast heat sear ember pyro ignite immolat conflagr scorch blazing eruption sulfuras',
    'water':'water frost ice tide rain snow glaci freeze chill cold storm blizzard liquid stream wave winter torrent',
    'wind':'wind storm lightning electric spark gust cyclone thunder shock air tornado whirlwind tornado sky bolt',
    'light':'holy light divine sun radiance bless sacred righteous angel smite paladin seal sanct virtue dawn',
    'dark':'shadow curse dark corrupt night necro death demon void soul haunt drain hex fear doom pain haunt shade undead scourge plague',
    'nature':'nature claw root thorn grow bark beast wolf fang bear pet plant vine bite roar cat druid earth rejuven leaf bloom',
    'arcane':'arcane mana magic rune lunar teleport mage astral moon crystal eclipse void',
    'strike':'strike slash slam rend crush stab axe cleave hammer throw kick mutilate punch whirlwind bite claw pierce gore maul fist weapon dagger sword smash',
    'ranged':'arrow bow gun shot missile projectile throw volley bolt lance spear',
    'support':'heal mend regen cure renew life revive resurrection rebirth prayer relief restore leech drain gift hymn bless',
    'control':'stun sleep bind silence imprison slow freeze web root trap cripple chain mind fear interrupt hex hamstring snare charm',
    'guard':'shield protection protect block defen ward reflect resist fortitude absorb immunity armor armour barrier invuln evade parry shell bulwark tough',
    'frenzy':'fury power bloodlust enrage haste speed quick dash rage frenzy sprint fast rapid flurry berserk',
    'affliction':'venom poison bleed wound infect curse disease plague blight rot decay shatter weakness sunder break',
    'area':'nova storm wave quake eruption rain volley whirlwind blast explosion splash burst swarm thunderclap cleave howl shout',
    'beast':'wolf worg howl paw claws fang beast cat tiger hunterpet animal bite talon raptor roar fur bear',
    'summon':'summon totem spirit call servant minion companion guardian pet raise conjure elemental',
    'travel':'portal mount riding taxi vehicle flight travel teleport hearth horse',
    'craft':'trade profession cooking mining smithing engineering alchemy tailoring herbal skinning fishing enchant',
    'exclude':'questionmark placeholder unused unusedicon temp testicon missingicon dummy'
}
curated={name:labels.split() for name,labels in (
    line.split('|') for line in P(__file__).with_name('curated.txt').read_text(encoding='utf8').splitlines()
    if line and not line.startswith('#'))}
# Avoid finding ice in slice, air in repair, rage in storage, etc.
whole={'ice','air','cat','fur','pet','sun','axe','rage','bow','gun','sky','web','root','life','temp'}
patterns={k:re.compile('|'.join(r'\b'+word+r'\b' if word in whole else word
    for word in v.split())) for k,v in tags.items()}
def classify(n):
    return next((title for pre,title in [('customspell','Custom'),('ability','Ability'),('spell','Spell'),('inv','Inventory'),('achievement','Achievement'),('trade','Profession'),('racial','Racial'),('db-','Equipment'),('display-','Equipment'),('ui','Interface'),('slot','Interface'),('quest','Interface')] if n.startswith(pre)),'Other')
def describe(im):
    bins=collections.Counter()
    for (r,g,b,a),count in collections.Counter(im.getdata() if not hasattr(im,'get_flattened_data') else im.get_flattened_data()).items():
        if a<64 or max(r,g,b)<55:continue
        h,s,v=rgb_to_hsv(r/255,g/255,b/255)
        name='silver' if s<.2 else ['red','orange','gold','lime','green','teal','cyan','blue','indigo','purple','magenta','pink'][round(12*h)%12]
        bins[name]+=count*(.3+v*v)
    return bins.most_common(1)[0][0] if bins else 'black'
art={}
evidence=[]
for path,variants in sources.items():
    with Image.open(path) as src:im=src.convert('RGBA')
    key=hashlib.sha256(struct.pack('<II',*im.size)+im.tobytes()).hexdigest()[:20]
    if key not in art:
        local=path.name
        if path.parent!=source/'art' or path.suffix!='.png':
            local=key+'.png'
            if path.suffix=='.png':shutil.copyfile(path,source/'art'/local)
            else:im.save(source/'art'/local)
        art[key]=dict(key=key,file=local,colors=describe(im),names=set(),clients=set(),size='%d×%d'%im.size,count=0)
    row=art[key]
    for era,provider,original,alias in variants:
        row['count']+=1
        row['clients'].add(era)
        row['names'].add(alias)
        evidence.append((key,era,provider,original))
missing=sorted(allnames-{v[3] for vs in sources.values() for v in vs}-set(['']))
for row in art.values():
    names=sorted(row['names'],key=lambda n:(n.startswith(('db-','source-','display-')) or n.isdigit(),n))
    n=names[0]
    spells=sorted(set().union(*(refs[x] for x in names)))
    row.update(name=n,category=classify(n),clients=sorted(row['clients']),names=names,
               spells=sorted({s for i,s in spells}),ids=sorted({i for i,s in spells}))
    # Rank evidence by distinct names, not spell IDs. A generic icon can be
    # referenced by hundreds of unrelated NPC spells.
    txt=n.replace('_',' ')
    names_for_tags={re.sub('[0-9]+','',s.lower()).strip() for s in row['spells']}
    if len(names_for_tags)<=5:txt+=' '+' '.join(sorted(names_for_tags))
    else:
        common=collections.Counter(w for s in names_for_tags for w in set(re.findall('[a-z]{4,}',s)))
        txt+=' '+' '.join(w for w,num in common.items() if num/len(names_for_tags)>.23)
    txt=txt.replace('lightning','electric').replace('blight','plague').replace('deathknight','dk').replace('highlight','')
    txt=re.sub(r'\d+',' ',txt.replace('flight','travel').replace('damage','wound'))
    row['tags']=[k for k,p in patterns.items() if p.search(txt)]
    if n=='ability_warrior_savageblow':row['tags']=['strike','affliction','warrior']
    for klass in 'druid warrior rogue hunter paladin priest mage shaman warlock deathknight'.split():
        if klass in n and klass not in row['tags']:row['tags'].append(klass)
    reviewed=list(dict.fromkeys(tag for name in names for tag in curated.get(name,[])))
    row['tagSource']='Reviewed' if reviewed else 'Inferred'
    row['tags']=reviewed or row['tags'] or [row['category'].lower()]
    row['group']=re.sub('[0-9]+$','',n).rstrip('_-')
rows=sorted(art.values(),key=lambda r:(r['name'],r['key']))
with (source/'sources.csv').open('w',newline='',encoding='utf-8-sig') as f:
    c=csv.writer(f);c.writerow(['Art key','Library','Archive or folder','Original asset']);c.writerows(evidence)
with (source/'icons.csv').open('w',newline='',encoding='utf-8-sig') as f:
    c=csv.writer(f);cols=list(rows[0]);c.writerow(cols)
    for row in rows:c.writerow([' | '.join(map(str,v)) if isinstance(v,list) else v for v in row.values()])
(source/'catalog.js').write_text('window.ICONS='+json.dumps(rows,ensure_ascii=False,separators=(',',':'))+';\n',encoding='utf8')
(source/'missing.txt').write_text('\n'.join(missing))
if not (source/'usage.js').exists():(source/'usage.js').write_text('window.USAGE={};')
shutil.copyfile(P(__file__).with_name('browser.html'),source/'index.html')
shutil.copyfile(P(__file__).with_name('picks.html'),source/'picks.html')
print(len(evidence),'references',len(rows),'distinct images',len(missing),'unresolved DBC names')
print(collections.Counter(r['category'] for r in rows))
