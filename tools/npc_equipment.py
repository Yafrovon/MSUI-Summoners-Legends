"""Resolve local appearance data, including non-lootable monster weapons."""
import json
import pathlib
import sqlite3
import subprocess

def equipment(work, out, prepared, creatures, client, export, read_object, rebuild=False):
    tools=pathlib.Path(__file__).resolve().parent
    recipes_dir=tools/'extractor/recipes'
    hands=json.loads((recipes_dir/'hands.json').read_bytes())
    source_db=work/'vmangos-export/world.sqlite'
    db=sqlite3.connect(source_db.as_uri()+'?mode=ro', uri=True) if source_db.is_file() else None
    recipes = {}
    actors = {}
    audit = {}
    names = {2353:'Archmage Arugal',3222:'Baron Silverlaine',3229:'Haunted Servitor'}
    for line in (pathlib.Path(__file__).resolve().parents[1]/'content/war/patrols.txt').read_text(encoding='utf8').splitlines():
        if not line or line.startswith('#'):continue
        for entry in line.split('|')[2:]:
            model,_,label=entry.split(',')
            names.setdefault(int(model),label)
    for display in sorted(int(f.stem) for f in prepared if f.stem.isdigit() and f.suffix=='.glb'):
        meta = creatures[display]['metadata']
        body = meta.get('characterAppearance') or {}
        # A single display can have several outfits. Prefer the named encounter
        # over similarly dressed NPCs. Keep the source identity for audit.
        rows = db.execute("""select t.entry,t.name,e.item1,e.item2 from creature_template t
            left join creature_equip_template e on t.equipment_id=e.entry
            where ? in (t.display_id1,t.display_id2,t.display_id3,t.display_id4)
            order by t.name=? desc,t.display_id1=? desc,t.patch desc,e.patch_max desc,t.entry""",
            (display,names.get(display,''),display)).fetchall() if db else []
        gear = [(e['slot'],e['displayId'],e['inventoryType']) for e in meta.get('equipment',[])
                if e['slot'] in ('Head','Shoulder') and e['displayId']]
        if not db:
            gear.extend(hands.get(str(display), []))
        if rows:
            for slot,item in zip(('MainHand','OffHand'),rows[0][2:]):
                if not item:continue
                row=db.execute('select display_id,inventory_type from item_template where entry=? order by patch desc limit 1',(item,)).fetchone()
                if not row:raise ValueError((display,item))
                gear.append((slot,*row))
        audit[display] = dict(source=rows[0] if rows else None,templates=len(set(r[0] for r in rows)),gear=gear,missing=[])
        for slot,visual,kind in gear:
            code=f'source-{slot.lower()}-{visual}'
            recipes[code]=dict(id=code,displayName=code,slot=slot,visual=dict(displayId=visual,
                inventoryType=kind,armorClass='Shield' if kind==14 else None))
            actors.setdefault(display,[]).append((code,body))
    if db:db.close()
    local=out.parent/'npc-recipes'
    local.mkdir(exist_ok=True)
    recipe=local/'gear.json'
    content=json.dumps({'items':list(recipes.values())},sort_keys=True)
    pack=local/'compiled'
    cli=tools/'extractor/Arpg.PackBuilder/bin/Release/net9.0/Arpg.PackBuilder.dll'
    version=(work/'version.sha256').read_text() if (work/'version.sha256').is_file() else 'external'
    if rebuild or not (pack/'manifest.json').exists() or not recipe.exists() or recipe.read_text()!=content or not (local/'ok').exists() or (local/'ok').read_text()!=version:
        recipe.write_text(content)
        (local/'ok').unlink(missing_ok=True)
        with (local/'compile.log').open('w') as log:
            subprocess.run(['dotnet',str(cli),'vanilla-presentation','--kind','gear','--client-data',str(client),
                '--recipes',str(local),'--output',str(pack),'--force'],stdout=log,stderr=subprocess.STDOUT,check=True)
        (local/'ok').write_text(version)
    library={a['id']:a for a in json.loads((pack/'manifest.json').read_bytes())['assets']}
    _,data=read_object(pack,library['data/vanilla/equipment'])
    items={i['id']:i for i in json.loads(data)['items']}
    for display,links in actors.items():
        _,data=read_object('packs/world-creatures',creatures[display])
        gltf=json.loads(data[20:20+int.from_bytes(data[12:16],'little')])
        anchors={n.get('name') for n in gltf['nodes']}
        for code,body in links:
            count=0
            for m in items[code]['models']:
                if m.get('race'):
                    race=['','Human','Orc','Dwarf','Night Elf','Undead','Tauren','Gnome','Troll'][body['raceId']]
                    if m['race']!=race or m['sex']!=['Male','Female'][body['sexId']]:continue
                if 'Attachment_'+str(m['socket']) not in anchors:continue
                export(pack,library[m['assetId']],f"npc-{display}-{m['socket']}")
                count+=1
            if not count:audit[display]['missing'].append(code)
    (local/'audit.json').write_text(json.dumps(audit,indent=2))
    print('Actor displays:',len(audit),'with equipment:',len(actors),'unresolved:',{k:x['missing'] for k,x in audit.items() if x['missing']})
