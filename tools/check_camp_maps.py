"""Compare each local home window against the player's unmodified world tiles."""
import argparse
from collections import Counter
from hashlib import sha256
import json
from pathlib import Path

import numpy as np

from camp_maps import HOMES, SIZE, document


def streams(data):
    doc,raw=document(data)
    for mesh in doc["meshes"]:
        for prim in mesh["primitives"]:
            digest=sha256(doc["materials"][prim["material"]]["name"].encode())
            attrs=prim["attributes"]
            for index in [attrs[name] for name in sorted(attrs)]+[prim["indices"]]:
                a=doc["accessors"][index]
                v=doc["bufferViews"][a["bufferView"]]
                width={"VEC3":3,"VEC2":2,"SCALAR":1}[a["type"]]*{5123:2,5125:4,5126:4}[a["componentType"]]
                start=v.get("byteOffset",0)+a.get("byteOffset",0)
                digest.update(np.ndarray((a["count"],width),np.uint8,raw,start,(v.get("byteStride",width),1)).tobytes())
            yield digest.digest()


def verify(work,media):
    # A complete manifest can still describe white scenery if a model kept
    # the streaming world's external material names. Check the actual GLBs.
    models=0
    for line in (media/'manifest.sha256').read_text(encoding='utf8').splitlines():
        name=line[66:]
        if not name.endswith('.glb'):continue
        with (media/name).open('rb') as stream:
            header=stream.read(20)
            if header[:4]!=b'glTF' or header[16:20]!=b'JSON':
                raise ValueError(f'Invalid GLB header: {name}')
            doc=json.loads(stream.read(int.from_bytes(header[12:16],'little')))
        if any(m.get('name','').startswith('tex:') for m in doc.get('materials',[])):
            raise ValueError(f'Unresolved streamed material in {name}')
        if any('uri' in im and not im['uri'].startswith('data:') for im in doc.get('images',[])):
            raise ValueError(f'External image reference in {name}')
        models+=1
    print(f'Checked {models} standalone models')
    for h,(world,north,west,_) in enumerate(HOMES):
        folder=work/"world"/("kalimdor" if world else "azeroth-full")
        home=json.loads((media/f"home-{h}.json").read_bytes())
        if home["origin"]!=[north,west] or len(set(map(tuple,home["sites"])))!=20:
            raise ValueError(f"Home {h} center or sites")
        tiles={t["key"]:t for t in home["land"]}
        expected=set()
        checked=0
        for col in range(int(32-(west+139)/SIZE),int(32-(west-139)/SIZE)+1):
            for row in range(int(32-(north+139)/SIZE),int(32-(north-139)/SIZE)+1):
                path=folder/f"tile_{col}_{row}"/"manifest.json"
                assets=json.loads(path.read_bytes())["assets"]
                index={a["id"]:a for a in assets}
                region=json.loads((folder/assets[0]["objectPath"]).read_bytes())
                dx=(col-32)*SIZE+west
                dz=(row-32)*SIZE+north
                for p in region["placements"]:
                    pos=[p["position"][0]+dx,p["position"][1],p["position"][2]+dz]
                    expected.add((index[p["assetId"]]["sha256"][:20],*pos,*p["rotation"],*p["scale"]))
                key=f"home-{h}-{col}-{row}"
                if key not in tiles:continue
                tile=tiles.pop(key)
                if (tile["x"],tile["z"])!=(dx,dz):raise ValueError(key+" offset")
                terrain=region["terrain"]
                original=Counter(streams((folder/index[terrain["assetId"]]["objectPath"]).read_bytes()))
                selected=Counter(streams((media/(key+".glb")).read_bytes()))
                if not selected or selected-original:raise ValueError(key+" altered geometry")
                checked+=sum(selected.values())
                for name in [tile["alpha"],*(n for layers in tile["layers"].values() for n in layers)]:
                    digest=sha256((media/(name+".png")).read_bytes()).hexdigest()
                    if digest not in {a["sha256"] for a in assets}:raise ValueError(key+" altered texture")
        for p in home["props"]:
            if (p["key"].removeprefix("local-"),*p["pos"],*p["rot"],*p["scale"]) not in expected:
                raise ValueError(f"Home {h} changed placement {p['name']}")
        if tiles or not checked or not home["props"]:raise ValueError(f"Home {h} missing tiles or props")
        print(f"Home {h:02}  {north:6} {west:6}   {checked:3} source surfaces   {len(home['props']):3} source placements")
    print("MAP SOURCE PASS")


if __name__=="__main__":
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source",nargs="?",type=Path,default=Path(__file__).resolve().parents[1]/"_work/extracted")
    verify(parser.parse_args().source,Path(__file__).resolve().parents[1]/"_work/war-media")
