"""Optional preview models from the player's local client. Never install into game media."""
import json
from pathlib import Path
import struct
import subprocess
import sys
from register import rows, require, ROOT

# Scale the shared combat box to the silhouette, accounting for wings and tails.
FIT={
    'Chimaera':2.02,'Faerie Dragon':1.38,'Core Hound':1.79,'Goblin Shredder':1.43,
    'Felhunter':1.32,'Anubisath Sentinel':1.64,'Devilsaur':2.04,'Obsidian Destroyer':1.94,
    'Water Elemental':1.23,'Gryphon':1.72,'Voidwalker':1.24,'Ogre Magus':1.42,
    'Infernal':1.64,'Doomguard':1.74,'Great Stag':1.15,'Wisp':.66,
    'Centaur Windcaller':1.43,'Pterrordax':1.74,'Mountain Ram':1.05,
    'Skeletal Mage':1.08,'Bone Golem':1.52,'Necromancer':1.11,'Void Terror':1.84,
    'Arcane Devourer':1.23,'Silithid Drone':1.22,
}
PEOPLE={
    'Dwarf Rifleman':.96,'Tauren Shaman':1.39,'Night Elf Druid':1.19,'Human Paladin':1.08,
    'Orc Warlock':1.11,'Troll Headhunter':1.18,'Night Elf Sentinel':1.15,'Forsaken Apothecary':1.08,
    'Gnome Tinker':.83,'Goblin Sapper':.87,'Troll Witch Doctor':1.18,
    'Tauren Spiritwalker':1.42,'Dwarf Shieldbreaker':.96,
    'Scarlet Champion':1.16,'Scarlet Commander':1.16,
}
TBC={'Phoenix':1.83,'Dragonhawk':1.69,'Ethereal':1.19,'Sporeling':.91,'Nether Ray':1.54}
FIT.update(TBC)
FIT.update(PEOPLE)
MODELS={r['family']:int(r['display_ids']) for r in rows('../model-plan.psv')
        if r['family'] in FIT and r['source']=='Design'
        and r['first_source']==('TBC' if r['family'] in TBC else 'Vanilla')}
require(FIT.keys()==MODELS.keys() and len(set(MODELS.values()))==len(FIT),'Check body plan')
# Built by tools/three-bodies from a 3.3.5 client. The shared builder cannot read that format.
THREE_WRATH={'Magnataur':1.95,'Tuskarr':1.12,'Mammoth':1.9}
FIT.update(THREE_WRATH)
MODELS.update({r['family']:int(r['display_ids']) for r in rows('../model-plan.psv')
               if r['family'] in THREE_WRATH and r['source']=='Design' and r['first_source']=='Wrath'})
require(FIT.keys()==MODELS.keys() and len(set(MODELS.values()))==len(FIT),'Check Wrath body plan')

def dress(data,visible):
    """Keep the one outfit the display selects, as prepare-media.py does for live bodies."""
    if not visible:return data
    visible=set(visible)|{0}
    if not any(0<v<100 for v in visible):visible.add(1)
    size=struct.unpack_from('<I',data,12)[0]
    doc=json.loads(data[20:20+size])
    for node in doc['nodes']:
        if 'mesh' not in node:continue
        mesh=doc['meshes'][node['mesh']]
        missing=all(doc['materials'][p['material']]['name'].startswith('unbound_transparent') for p in mesh['primitives'])
        if missing or mesh['name'].startswith('Geoset_') and int(mesh['name'].split('_')[1]) not in visible:
            node.pop('mesh');node.pop('skin',None)
    block=json.dumps(doc,separators=(',',':')).encode()
    block+=b' '*(-len(block)%4)
    body=struct.pack('<I4s',len(block),b'JSON')+block+data[20+size:]
    return struct.pack('<4sII',b'glTF',2,12+len(body))+body

def install(folder,only=None):
    """Dress every body of a built local pack and place it beside the other study rigs."""
    for r in json.loads((folder/'manifest.json').read_text(encoding='utf-8-sig'))['assets']:
        i=r['metadata']['displayId']
        if only and i not in only:continue
        path=(folder/r['objectPath']).resolve()
        require(path.is_relative_to(folder.resolve()) and path.suffix=='.glb' and
                'Stand' in r['metadata']['animations'],str(i))
        (folder.parent/'book-fauna'/f'{i}.glb').write_bytes(dress(path.read_bytes(),r['metadata'].get('visibleGeosets')))
        print(i,r['metadata']['wowPath'])

def prepare(builder,client,tbc=False,people=False):
    folder=ROOT/'_work/packs'/('book-tbc' if tbc else 'book-humanoids' if people else 'book-fauna')
    subset={k:v for k,v in MODELS.items() if (k in TBC)==tbc and (k in PEOPLE)==people}
    subset={k:v for k,v in subset.items() if k not in THREE_WRATH}
    subprocess.run([builder,'vanilla-creatures','--output',folder,'--pack-id',folder.name,
                    '--displays',','.join(map(str,subset.values())),'--client-data',client],check=True)
    assets=json.loads((folder/'manifest.json').read_text(encoding='utf8'))['assets']
    bodies={r['metadata']['displayId']:r for r in assets}
    for family,i in subset.items():
        r=bodies[i]
        path=(folder/r['objectPath']).resolve()
        require(path.is_relative_to(folder.resolve()) and path.suffix=='.glb' and
                'Stand' in r['metadata']['animations'],family)
        (folder.parent/'book-fauna'/f'{i}.glb').write_bytes(dress(path.read_bytes(),r['metadata'].get('visibleGeosets')))
        print(family,i,r['metadata']['wowPath'])

# These bodies need the rifle or two-handed clips, which the compiler adds by pack name.
ARMED={'book-riflemen':[3761],'book-greatarms':[2041,2042]}

# Weapons, helms and shoulders the client keeps as separate models: slot, inventory type, displays.
GEAR={'rifle':('MainHand',26,(8095,)),'arm':('MainHand',17,(15576,2466)),
      'helm':('Head',1,(15562,8068)),'shoulder':('Shoulder',3,(15575,15754))}

def forge(builder,client):
    """Build the held and worn pieces and place them beside the study rigs."""
    source=ROOT/'_work/packs/book-gear-recipes';source.mkdir(parents=True,exist_ok=True)
    pack=ROOT/'_work/packs/book-gear'
    items=[dict(id=f'source-{kind}-{i}',displayName=f'{kind} {i}',slot=slot,visual=dict(displayId=i,inventoryType=seat))
           for kind,(slot,seat,ids) in GEAR.items() for i in ids]
    (source/'gear.json').write_text(json.dumps(dict(items=items)),encoding='utf8')
    subprocess.run([builder,'vanilla-presentation','--kind','gear','--client-data',client,
                    '--recipes',source,'--output',pack,'--force'],check=True)
    for r in json.loads((pack/'manifest.json').read_text(encoding='utf-8-sig'))['assets']:
        name,_,variant=r['id'].removeprefix('models/vanilla/gear/').partition('/')
        # Helms come in one shape for each race and gender. These bodies are human men, the first of them.
        side={'0-0':'-right','0-1':'-left'}.get(variant) if 'shoulder' in name else '' if variant=='0-0' else None
        if not name.startswith('source-') or side is None:continue
        path=(pack/r['objectPath']).resolve()
        require(path.is_relative_to(pack.resolve()) and path.suffix=='.glb',name)
        (ROOT/'_work/packs/book-fauna'/f'{name}{side}.glb').write_bytes(path.read_bytes());print(name+side)

if __name__=='__main__' and sys.argv[1:2]==['--gear']:
    forge(sys.argv[2],sys.argv[3])
elif __name__=='__main__' and sys.argv[1:]==['--dress']:
    # Re-dress bodies from packs that are already built. No client needed.
    packs=ROOT/'_work/packs'
    install(packs/'book-humanoids',set(MODELS.values())-{i for v in ARMED.values() for i in v})
    for name in ARMED:install(packs/name)
elif __name__=='__main__':
    prepare(Path(sys.argv[1]),Path(sys.argv[2]))
    prepare(Path(sys.argv[1]),Path(sys.argv[2]),people=True)
    for name,ids in ARMED.items():
        subprocess.run([sys.argv[1],'vanilla-creatures','--output',ROOT/'_work/packs'/name,'--pack-id',name,
                        '--displays',','.join(map(str,ids)),'--client-data',sys.argv[2]],check=True)
        install(ROOT/'_work/packs'/name)
    if len(sys.argv)>3:
        prepare(Path(sys.argv[1]),Path(sys.argv[3]),True)
