"""Build a local designer register from client DBCs and the vMaNGOS item export."""
import argparse
import csv
from pathlib import Path
import sqlite3
import struct
import subprocess

HERE = Path(__file__).resolve().parent
WORK = Path('_work/armor-review')
SCAN = 'tools/armor-scan/bin/Release/net9.0/ArmorScan.dll'
CLASSES = ['Mage','Priest','Warlock','Rogue','Druid','Hunter','Shaman','Paladin','Warrior']
TIERS = {
    'T0': range(181,190),
    'T0.5': [517,514,518,512,513,515,519,516,511],
    'T1': range(201,210),
    'T2': range(210,219),
    'T2.5': [503,507,499,497,493,509,501,505,496],
    'T3': [526,525,529,524,521,530,527,528,523],
}
SCARLET={'Scarlet Inquisitor':3977,'Scarlet Champion':3975,'Scarlet Commander':3976}
NPC_SLOTS=['Head','Shoulder','Shirt','Chest','Waist','Legs','Feet','Wrist','Hands','Tabard']
SLOTS = {13:'Weapon',1:'Head',3:'Shoulder',4:'Shirt',5:'Chest',6:'Waist',7:'Legs',8:'Feet',
         9:'Wrist',10:'Hands',14:'Shield',19:'Tabard',20:'Chest',21:'Weapon',17:'Weapon',26:'Weapon'}
SCHEMA = """
PRAGMA foreign_keys=ON;
CREATE TABLE family(name TEXT PRIMARY KEY, atlas_id INTEGER UNIQUE, status TEXT, fit TEXT, art_note TEXT);
CREATE TABLE kit(id INTEGER PRIMARY KEY, owner TEXT REFERENCES family, form TEXT CHECK(form IN ('Base','Awakened')),
                 label TEXT, recipe TEXT, UNIQUE(owner,form));
CREATE TABLE piece(item INTEGER PRIMARY KEY,display INTEGER,name TEXT,slot TEXT,level INTEGER,
                   head TEXT,left_shoulder TEXT,right_shoulder TEXT,body_textures TEXT);
CREATE TABLE worn(kit_id INTEGER REFERENCES kit,item INTEGER REFERENCES piece,PRIMARY KEY(kit_id,item));
CREATE TABLE tier(set_id INTEGER PRIMARY KEY,tier TEXT,profession TEXT,label TEXT,look TEXT,policy TEXT);
CREATE TABLE tier_piece(set_id INTEGER REFERENCES tier,item INTEGER REFERENCES piece,PRIMARY KEY(set_id,item));
CREATE TABLE claim(feature TEXT,kit_id INTEGER REFERENCES kit,PRIMARY KEY(feature,kit_id));
CREATE TABLE npc_reference(kit_id INTEGER PRIMARY KEY REFERENCES kit,entry INTEGER,source_name TEXT,display INTEGER,appearance INTEGER);
CREATE VIEW overlaps AS SELECT feature,group_concat(owner || ' ' || form, ', ') AS users FROM claim JOIN kit ON kit_id=id GROUP BY feature HAVING count(*)>1;
CREATE TABLE model_check(kit_id INTEGER REFERENCES kit,path TEXT,present INTEGER,PRIMARY KEY(kit_id,path));
CREATE VIEW outfits AS SELECT f.atlas_id,f.name,f.status,f.fit,k.form,k.label,k.recipe,f.art_note,
    (SELECT count(*) FROM model_check m WHERE m.kit_id=k.id AND m.present=0) missing_model_paths
    FROM kit k JOIN family f ON f.name=k.owner;
CREATE VIEW wardrobe AS SELECT k.owner,k.form,k.label,CASE WHEN p.item>0 THEN p.item END AS item,p.display,p.name,p.slot,p.level,p.head,p.left_shoulder,p.right_shoulder,p.body_textures FROM kit k JOIN worn w ON w.kit_id=k.id
    JOIN piece p ON p.item=w.item;
CREATE VIEW availability AS SELECT t.*,k.owner,k.form,
    CASE WHEN t.policy='Exclude' THEN 'Excluded' WHEN k.id IS NULL THEN 'Unclaimed'
         WHEN EXISTS (SELECT 1 FROM tier_piece tp JOIN worn w ON tp.item=w.item
                      WHERE tp.set_id=t.set_id AND w.kit_id=k.id) THEN 'Reserved'
         ELSE 'Shared shape reserved' END AS state
    FROM tier t LEFT JOIN claim c ON c.feature='look:'||t.look LEFT JOIN kit k ON c.kit_id=k.id;
"""

def dbc(name,fields):
    data=(WORK/(name+'.dbc')).read_bytes()
    n,c,size=struct.unpack_from('<3I',data,4)
    if data[:4]!=b'WDBC' or c!=fields or size!=4*c:
        raise ValueError('Unexpected vanilla table layout for '+name)
    s=data[20+size*n:]
    return ({r[0]:r for r in struct.iter_unpack('<%di'%c,data[20:20+n*size])},
            lambda i:s[i:s.index(b'\0',i)].decode('utf8'))

def scan(client,paths=()):
    result=subprocess.run(['dotnet',SCAN,str(client)],input=''.join(x+'\n' for x in paths),
                          text=True,capture_output=True)
    if result.returncode:
        raise RuntimeError(result.stderr)
    return set(result.stdout.splitlines())

def read(name):
    with (HERE/(name+'.psv')).open(encoding='utf8') as f:
        return list(csv.DictReader(f,delimiter='|'))

def register(db,world,client):
    scan(client)
    displays,txt=dbc('ItemDisplayInfo',23)
    sets,title=dbc('ItemSet',45)
    db.executescript(SCHEMA)
    creatures,_=dbc('CreatureDisplayInfo',12)
    extras,_=dbc('CreatureDisplayInfoExtra',19)
    query='SELECT entry,name,inventory_type,display_id,required_level FROM item_template WHERE entry=? ORDER BY patch DESC LIMIT 1'
    def piece(i):
        result=world.execute(query,(i,)).fetchone()
        if i<0:
            index,display=divmod(-i,1000000)
            slot=NPC_SLOTS[index]
            result=(i,'NPC '+slot+' display '+str(display),None,display,None)
        if not result:
            raise ValueError(f'Unknown item {i}')
        _,name,typ,display,level=result
        r=displays[display]
        if typ is not None:
            slot=SLOTS[typ]
        # Vanilla uses one helm, even when the unused second field contains stale data.
        head=txt(r[1]) if slot=='Head' else ''
        shoulders=[txt(r[j]) for j in (1,2)] if slot=='Shoulder' else ['','']
        left=next((s for s in shoulders if s.lower().startswith('lshoulder')),'')
        right=next((s for s in shoulders if s.lower().startswith('rshoulder')),'')
        if sorted(filter(bool,shoulders))!=sorted(filter(bool,(left,right))):
            raise ValueError(f'Unknown shoulder side for {i}')
        textures='|'.join(txt(j) for j in r[14:22]).strip('|')
        db.execute('INSERT OR IGNORE INTO piece VALUES(?,?,?,?,?,?,?,?,?)',
                   (i,display,name,slot,level,head,left,right,textures))
        return slot,display,head,left,right,textures,txt(r[1])

    def members(s):
        # Only canonical client set members. Exclude invisible jewelry and custom server copies.
        return [i for i in sets[s][10:27] if i and world.execute(query,(i,)).fetchone()[2] in SLOTS]
    tier_looks={}
    excluded=set()
    banned_meshes=set()
    for tier,group in TIERS.items():
        for role,s in zip(CLASSES,group,strict=True):
            native=members(s)
            parts={v[0]:v for v in map(piece,native)}
            look=' / '.join([parts['Head'][2],*parts['Shoulder'][3:5]]).lower()
            skip=tier in ('T0','T0.5')
            if skip:
                excluded.update(native)
                banned_meshes.update(Path(m).stem.lower() for m in (parts['Head'][2],*parts['Shoulder'][3:5]) if m)
            tier_looks[s]=look
            db.execute('INSERT INTO tier VALUES(?,?,?,?,?,?)',
                       (s,tier,role,title(sets[s][1]),look,'Exclude' if skip else 'Review'))
            db.executemany('INSERT INTO tier_piece VALUES(?,?)',[(s,i) for i in native])

    atlas={r['family']:i for i,r in enumerate(read('current')+read('expansion'))}
    bodies={r['family']:r['body_keys'].split()[0] for r in read('model-plan')}
    races={'human':'Hu','dwarf':'Dw','troll':'Tr','tauren':'Ta','nightelf':'Ni','orc':'Or','gnome':'Gn','scourge':'Sc'}
    fit={race+sex:code+sex[0].upper() for race,code in races.items() for sex in ('male','female')}
    expected={name:fit[b] for name,b in bodies.items() if b in fit}
    expected.update({'Scarlet Inquisitor':'HuF','Scarlet Champion':'HuM','Scarlet Commander':'HuM'})
    monastery_displays=set()
    for entry in SCARLET.values():
        model=world.execute('SELECT display_id1 FROM creature_template WHERE entry=? ORDER BY patch DESC LIMIT 1',(entry,)).fetchone()[0]
        monastery_displays.update(extras[creatures[model][3]][8:18])
    monastery_displays.discard(0)
    # Reviewed dungeon pieces and actual equipment from the three encounters.
    # Extend with verified monastery items, never with an entire raid tier.
    monastery_items={*members(163),23192,7711,7712,7717,7718,7719,7720,7721,7723,7724,7726,7728,19507,22405}
    monastery_items.update(world.execute("""SELECT e.item1 FROM creature_template t
        JOIN creature_equip_template e ON t.equipment_id=e.entry WHERE t.entry=? ORDER BY t.patch DESC,e.patch_max DESC LIMIT 1""",
        (entry,)).fetchone()[0] for entry in SCARLET.values())
    monastery_displays.update(piece(i)[1] for i in monastery_items)
    if set(expected)!={r['family'] for r in read('armor-plan')}:
        raise ValueError('Armor plan must cover all equipment-capable candidate rigs')
    requests=[]
    allowed=set()
    def reserve(feature,k,shared=False):
        prior=db.execute('SELECT owner,form FROM claim JOIN kit ON kit.id=claim.kit_id WHERE feature=?',(feature,)).fetchone()
        if prior and not (shared and feature in allowed):
            raise ValueError(f'{feature} already used by {prior[0]} {prior[1]}')
        if shared: allowed.add(feature)
        db.execute('INSERT INTO claim VALUES(?,?)',(feature,k))
    for row in read('armor-plan'):
        family=row['family']
        if family not in atlas and family not in SCARLET:
            raise ValueError('Unregistered family '+family)
        if expected[family]!=row['fit']:
            raise ValueError('Check body and helmet fit for '+family)
        status='Proposed' if family in atlas else 'Reserve only'
        db.execute('INSERT INTO family VALUES(?,?,?,?,?)',
                   (family,atlas.get(family),status,row['fit'],row['intent']))
        for form,label in [('Base','base'),('Awakened','awakening')]:
            recipe=row[form.lower()+'_pieces']
            k=db.execute('INSERT INTO kit(owner,form,label,recipe) VALUES(?,?,?,?)',
                         (family,form,row[label],recipe)).lastrowid
            ids=[]
            if recipe.startswith('npc:'):
                entry=int(recipe[4:])
                if SCARLET.get(family)!=entry or form!='Awakened':
                    raise ValueError('Unexpected monastery source')
                name,model,weapon=world.execute("""SELECT t.name,t.display_id1,e.item1
                    FROM creature_template t JOIN creature_equip_template e ON e.entry=t.equipment_id
                    WHERE t.entry=? ORDER BY t.patch DESC,e.patch_max DESC LIMIT 1""",(entry,)).fetchone()
                extra=extras[creatures[model][3]]
                if extra[1]!=1 or row['fit']!=('HuF' if extra[2] else 'HuM'):
                    raise ValueError('Reference rig mismatch')
                db.execute('INSERT INTO npc_reference VALUES(?,?,?,?,?)',(k,entry,name,model,extra[0]))
                # Internal negative keys encode slot and display when no wearable item exists.
                ids=[-(index*1000000+v) for index,v in enumerate(extra[8:18]) if v]+[weapon]
            for part in ([] if recipe.startswith('npc:') else recipe.split()):
                if part.startswith('@'):
                    s=int(part[1:])
                    ids.extend(members(s))
                    reserve('set:'+str(s),k,family in SCARLET and s==163)
                else:
                    ids.append(int(part))
            if set(ids)&excluded:
                raise ValueError('T0 and T0.5 are excluded')
            occupied=set()
            reserved_tiers=set()
            for i in ids:
                slot,display,head,left,right,textures,main=piece(i)
                if slot in occupied:
                    raise ValueError(f'{family} {form} repeats {slot}')
                occupied.add(slot)
                for s, in db.execute('SELECT set_id FROM tier_piece WHERE item=?',(i,)):
                    if s not in reserved_tiers:
                        reserve('look:'+tier_looks[s],k)
                        reserved_tiers.add(s)
                shared=family in SCARLET and display in monastery_displays and (i<0 or i in monastery_items)
                reserve('display:'+str(display),k,shared)
                if slot=='Chest' and textures:
                    reserve('torso:'+textures.lower(),k,shared)
                db.execute('INSERT INTO worn VALUES(?,?)',(k,i))
                for model in filter(bool,(head,left,right,main if slot in ('Shield','Weapon') else '')):
                    stem=Path(model).stem
                    if stem.lower() in banned_meshes:
                        raise ValueError('Excluded dungeon tier mesh '+stem)
                    reserve('shape:'+stem.lower(),k,shared)
                    suffix='_'+row['fit'] if slot=='Head' else ''
                    requests.append((k,fr'Item\ObjectComponents\{slot}\{stem}{suffix}.m2'))
            if 'Chest' not in occupied and not (recipe.startswith('npc:') and 'Shirt' in occupied):
                raise ValueError('Missing torso for '+family)
    present=scan(client,sorted({path for k,path in requests}))
    db.executemany('INSERT INTO model_check VALUES(?,?,?)',
                   [(k,path,int(path in present)) for k,path in requests])
    if missing:=set(path for _,path in requests)-present:
        raise ValueError('Missing equipment models: '+str(sorted(missing)))
    if db.execute('PRAGMA foreign_key_check').fetchall() or db.execute('PRAGMA integrity_check').fetchone()!=('ok',):
        raise ValueError('Invalid armor register')
    db.commit()

if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('output',type=Path)
    parser.add_argument('--world',type=Path,default=Path.home()/'source/repos/SuperUI-ARPG/_work/vmangos-export/world.sqlite')
    parser.add_argument('--client',type=Path,default=Path.home()/'Desktop/WoW Vanilla/Data')
    args=parser.parse_args()
    if args.output.exists():
        parser.error('Use a fresh filename')
    with sqlite3.connect(':memory:') as db,sqlite3.connect(args.world.resolve().as_uri()+'?mode=ro',uri=True) as world:
        register(db,world,args.client)
        print('Tier rows',list(db.execute('SELECT state,count(*) FROM availability GROUP BY state')))
        print('Distinct raid shapes',db.execute("SELECT count(distinct look) FROM tier WHERE policy='Review'").fetchone()[0])
        print('Outfit pieces',db.execute('SELECT count(*) FROM wardrobe').fetchone()[0])
        print('Exact paths',list(db.execute('SELECT present,count(*) FROM model_check GROUP BY present')))
        print('Missing',list(db.execute('SELECT k.owner,m.path FROM model_check m JOIN kit k ON m.kit_id=k.id WHERE m.present=0')))
        args.output.parent.mkdir(parents=True,exist_ok=True)
        with sqlite3.connect(args.output) as out:
            db.backup(out)
