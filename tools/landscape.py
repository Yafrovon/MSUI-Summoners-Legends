"""Resolve art by original terrain and object IDs across both continents."""
import json
from pathlib import Path
def landscape(work,out,prepared,export):
    table=Path(__file__).resolve().parents[1]/'content/war/landscape.txt'
    keys={k for row in table.read_text().splitlines() if row and not row.startswith('#') for k in row.split('|')}
    # Pin the source tile so a larger local world cache cannot change the selection.
    loc=json.loads((Path(__file__).parent/'extractor/recipes/landscape.json').read_bytes())
    for key in sorted(keys):
        zone,tile=loc[key]
        path=work/'world'/zone/('tile_'+tile.replace(',','_'))/'manifest.json'
        items=json.loads(path.read_bytes())['assets']
        cat={a['id']:a for a in items}
        item=next(a for a in items if a['id'].split('/')[-1]==key
                  and a['metadata'].get('role') in ('wmo','doodad','tileset'))
        export('world/'+zone,item,'land-'+key,cat)
