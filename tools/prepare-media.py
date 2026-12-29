"""Assemble local extractor outputs into private desktop and mobile media."""
import argparse
import hashlib
import json
from pathlib import Path
import shutil
import struct
import subprocess

root = Path(__file__).resolve().parents[1]
parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("--locations-only",action="store_true")
parser.add_argument("--rebuild",action="store_true")
parser.add_argument("--client-data",type=Path,required=True)
parser.add_argument("source", type=Path, nargs="?", default=root/"_work/extracted")
args=parser.parse_args()
work = args.source.resolve()
out = root/"_work/war-media"
out.mkdir(parents=True, exist_ok=True)
prepared = set()


def assets(folder):
    return json.loads((work/folder/"manifest.json").read_bytes())["assets"]


def read_object(folder, item):
    file = (work/folder/item["objectPath"]).resolve()
    if not any(file.is_relative_to(base.resolve()) for base in (work,out.parent/'npc-recipes/compiled',out.parent/'story-source/actors')):
        raise ValueError(file)
    data = file.read_bytes()
    if hashlib.sha256(data).hexdigest() != item["sha256"]:
        raise ValueError("Asset hash mismatch " + item["id"])
    return file, data


def export(folder, item, key, texture_index=None):
    file, data = read_object(folder, item)
    if file.suffix == ".glb":
        if b'"tex:' in data:
            # Streamed Azeroth Quest scenery has shared tex: bindings. Resolve
            # those into embedded PNGs for the small offline mobile scenes.
            size = struct.unpack_from("<I", data, 12)[0]
            doc = json.loads(data[20:20+size])
            chunk = bytearray(data[28+size:])
            for mat in doc["materials"]:
                if not mat["name"].startswith("tex:"):
                    continue
                if not texture_index or mat["name"][4:] not in texture_index:
                    raise ValueError(f"Unresolved texture in {key}: {mat['name']}")
                asset = texture_index[mat["name"][4:]]
                _, png = read_object(folder, asset)
                view = len(doc["bufferViews"])
                doc["bufferViews"].append({"buffer":0, "byteLength":len(png), "byteOffset":len(chunk)})
                chunk.extend(png)
                chunk.extend(b"\0" * (-len(chunk)%4))
                images = doc.setdefault("images", [])
                images.append({"bufferView":view, "mimeType":"image/png"})
                textures = doc.setdefault("textures", [])
                textures.append({"source":len(images)-1})
                mat["pbrMetallicRoughness"]["baseColorTexture"] = {"index":len(textures)-1}
                mat["name"] = asset["sha256"][:16]
            doc["buffers"][0]["byteLength"] = len(chunk)
            block = json.dumps(doc, separators=(",", ":")).encode()
            block += b" " * (-len(block)%4)
            body = struct.pack("<I4s",len(block),b"JSON")+block+struct.pack("<I4s",len(chunk),b"BIN\0")+chunk
            data = struct.pack("<4sII",b"glTF",2,12+len(body))+body
        # Animated environment maps on M2 gear need generated reflection
        # coordinates. Ordinary glTF UVs would paint a dark duplicate over
        # the blade and pauldrons. Use the base skin and Godot lighting.
        if folder == "packs/vmangos-gear" or key.startswith("npc-"):
            size = struct.unpack_from("<I", data, 12)[0]
            doc = json.loads(data[20:20+size])
            for node in doc["nodes"]:
                if "mesh" not in node:
                    continue
                mesh = doc["meshes"][node["mesh"]]
                if all("_b6_" in doc["materials"][part["material"]]["name"] for part in mesh["primitives"]):
                    node.pop("mesh")
                    node.pop("skin", None)
            block = json.dumps(doc, separators=(",", ":")).encode()
            block += b" " * (-len(block) % 4)
            body = struct.pack("<I4s", len(block), b"JSON") + block + data[20+size:]
            data = struct.pack("<4sII", b"glTF", 2, 12+len(body)) + body
        # Match PackCharacter's baked outfit visibility before importing the skin.
        visible = item.get("metadata", {}).get("visibleGeosets")
        if visible:
            visible = set(visible) | {0}
            if not any(0 < v < 100 for v in visible):
                visible.add(1)
            size = struct.unpack_from("<I", data, 12)[0]
            doc = json.loads(data[20:20+size])
            for node in doc["nodes"]:
                if "mesh" not in node:
                    continue
                mesh = doc["meshes"][node["mesh"]]
                name = mesh["name"]
                missing = all(doc["materials"][p["material"]]["name"].startswith("unbound_transparent")
                              for p in mesh["primitives"])
                if missing or (name.startswith("Geoset_") and int(name.split("_")[1]) not in visible):
                    node.pop("mesh")
                    node.pop("skin", None)
            block = json.dumps(doc, separators=(",", ":")).encode()
            block += b" " * (-len(block) % 4)
            body = struct.pack("<I4s", len(block), b"JSON") + block + data[20+size:]
            data = struct.pack("<4sII", b"glTF", 2, 12+len(body)) + body
    target = out/(key+file.suffix)
    target.write_bytes(data)
    prepared.add(target)


from camp_maps import camp_maps, story_locations

def story_maps():
    places = story_locations()
    camp_maps(work,out,prepared,read_object,export,range(len(places)),places)

def story_cast():
    # Keep the dramatic clips separate from the globally cached combat models.
    cast = root/"_work/story-source"
    builder = root/"tools/extractor/Arpg.PackBuilder/bin/Release/net9.0/Arpg.PackBuilder.dll"
    ids = json.loads((root/"tools/extractor/recipes/story-cast.json").read_bytes())
    cast.mkdir(parents=True,exist_ok=True)
    selector = cast/"displays.txt"
    selector.write_text(",".join(map(str,ids)))
    subprocess.run(["dotnet",builder,"vanilla-creatures","--output",cast/"actors","--pack-id","story-cast",
                    "--displays-file",selector,"--client-data",args.client_data.resolve(),"--force"],check=True)
    actors = {x["metadata"]["displayId"]:x for x in assets(cast/"actors")}
    for model in ids:
        export(cast/"actors",actors[model],f"speaker-{model}")


story_cast()
if args.locations_only:
    story_maps()
    # Retain the existing verified inventory when refreshing only this subset.
    manifest = out/"manifest.sha256"
    prior = {n:h for h,n in (line.split("  ",1) for line in manifest.read_text().splitlines())
             if not n.startswith("story-")}
    prior.update({p.name:hashlib.sha256(p.read_bytes()).hexdigest() for p in prepared})
    manifest.write_text("".join(h+"  "+n+"\n" for n,h in sorted(prior.items())),encoding="utf8",newline="\n")
    raise SystemExit

creatures = {x["metadata"]["displayId"]: x for x in assets("packs/world-creatures")}
if 2405 in creatures:
    export("packs/world-creatures", creatures[2405], "2405")
for row in (root/"content/war/families.txt").read_text(encoding="utf8").splitlines():
    if row and not row.startswith("#"):
        for model in row.split("|")[1].split():
            export("packs/world-creatures", creatures[int(model)], model)
for row in (root/"content/war/patrols.txt").read_text().splitlines():
    for mob in row.split('|')[2:] if not row.startswith('#') else []:
        model = mob.split(',')[0]
        export("packs/world-creatures", creatures[int(model)], model)
for row in (root/"content/war/bosses.txt").read_text().splitlines():
    for model in row.split():
        export("packs/world-creatures", creatures[int(model)], model)
from npc_equipment import equipment as prepare_equipment
prepare_equipment(work,out,prepared,creatures,args.client_data.resolve(),export,read_object,args.rebuild)
gear = "packs/vmangos-gear"
library = {entry["id"]:entry for entry in assets(gear)}
equipment = json.loads((work/gear/library["data/vanilla/equipment"]["objectPath"]).read_bytes())
for item in equipment["items"]:
    if item["id"] in ("plate-shoulder-01", "cloth-shoulder-01", "db-18832-0", "db-19356-0",
                      "db-19364-0", "elwynn-main-hand-01", "elwynn-off-hand-01"):
        for binding in item["models"]:
            export(gear, library[binding["assetId"]], item["id"]+"-"+str(binding["socket"]))
tile = "world/azeroth-full"
props = """elwynnpine01 elwynntreecanopy01 elwynntreemid01 elwynnbush09 elwynncliffrock01
elwynnwoodfence01 lamppost humantentlarge abbeygate01 nsabbey westfallwagon01
generalweaponrack01 stormwindlionbanner stormwindwoodendummy01 well stormwindvendorawning01
gnolltent03 westfallcrate elwynnvineyard01 redridge_stable elwynnwidebridge abbeygate02
westfallshed westfallscarecrow elwynnstonefence westfallbarrel01 elwynntreestump01 gemminecar02""".split()
elwynn = {entry["id"]: entry for entry in assets(tile+"/tile_32_48")}
for item in elwynn.values():
    name = item["id"].split("/")[-1]
    if item["kind"] == "model" and name in props:
        export(tile, item, name, elwynn)
    if item["metadata"].get("role") == "tileset":
        export(tile, item, item["metadata"]["wowPath"].split("\\")[-1].split(".")[0])
for region, tile_id, names in [
    ("shadowfang-keep","27_32","shadowfangbanner01 shadowfangbanner02 shadowfangtable02 shadowfangchair01 generalcandelabra01 humanbraziermagic stormwindfountain01 generalbookstacktall01 shadowfangbench01"),
    ("molten-core","32_32","volcanicventlarge01 volcanicventmed01 blackrocklavafalls01 blackrocklavafalls02"),
    ("kalimdor", "40_31", "DurotarDirt DurotarRoad orctent02 durotarcliffrock01 durotarbush01 hordebanner02"),
    ("kalimdor", "31_13", "KalidarFerns KalidarRoad kalidartree01 kalidarbush02 kalidarstreetlamp01 furbolgtent"),
    ("azeroth-full", "30_30", "SilverPineBlight SilverPineDirt silverpinetree01 silverpinebush01 tirisfallstreetlamp01"),
    ("azeroth-full", "32_42", "IronForgeSnow01solid IronForgePineNeedles ironforgesnowtree01 ironforgebush01"),
    ("kalimdor", "34_32", "BarrensBaseGrass BarrensRoad01 barrenstree01 barrensbush03"),
    ("kalimdor", "34_45", "FeralasBrush FeralasDirt feralastree01"),
    ("kalimdor", "34_24", "FelwoodDirt FelwoodRoad felwoodtree02"),
]:
    index = {entry["id"]:entry for entry in assets("world/"+region+"/tile_"+tile_id)}
    for item in index.values():
        name = item["id"].split("/")[-1]
        if item["metadata"].get("role") == "tileset":
            name = item["metadata"]["wowPath"].split("\\")[-1].split(".")[0]
        if name in names.split():
            export("world/"+region, item, name, index)
for item in assets("packs/vanilla-ui"):
    key = item["id"].split("/")[-1]
    if key in ("friz", "2523-0", "852-0", "833-0"):
        export("packs/vanilla-ui", item, key)
for item in assets("packs/vanilla-spell-icons"):
    if item["mediaType"] == "image/png":
        export("packs/vanilla-spell-icons", item, item["id"].split("/")[-1])
for path in (work/"maps").glob("*.png"):
    shutil.copyfile(path, out/path.name)
    prepared.add(out/path.name)
from battle_rooms import room_sections
room_sections(assets, read_object, export, out, prepared)
from expeditions import expeditions
expeditions(work,out,prepared,read_object,args.rebuild)
from landscape import landscape
landscape(work,out,prepared,export)
camp_maps(work,out,prepared,read_object,export)
story_maps()
# Ability paintings ship with Godot. The private legacy icon catalog is optional.
if (out.parent / 'icon-source/catalog.js').is_file() and work != root/'_work/extracted':
    from skill_icons import assign
    assign(root,out,prepared)
if (out / "family-portraits.png").is_file():
    prepared.add(out / "family-portraits.png")
    for form in ("family", "recruit"):
        for suffix in ("", "-fire", "-wind", "-light", "-dark"):
            sheet = out / f"{form}-portraits{suffix}.png"
            if sheet.is_file():
                prepared.add(sheet)
else:
    print("Finish the collection journal by running ./tools/verify-war.ps1 -Tours portraits")
effects = [out/name for name in ("effects.wav", "effects-stereo.wav", "effects.json")]
if all(path.is_file() for path in effects):
    prepared.update(effects)
# Locally authored opening art and stereo stems stay outside the checkout.
# A private material override keeps the collectible Human Wizard unchanged.
mara = out / "muster-mara.png"
subprocess.run(["dotnet", root / "tools/extractor/Arpg.PackBuilder/bin/Release/net9.0/Arpg.PackBuilder.dll",
                "war-mara", args.client_data.resolve(), mara], check=True)
prepared.add(mara)
for part in ("homecoming","threshold","watcher","price","silence","point", "skiff", "rescued", "invite", "waitpath", "shield", "braced", "bench",
             "refugees", "plague", "ruin", "breach",
             "depart", "solitude", "roam", "wolfpact", "winter", "reunion", "harbor", "meeting", "lesson", "friends", "flight", "legion", "farewell", "slide", "reply", "father",
             "pass", "road", "bugler", "sky", "watch", "stand", "marshal", "ashes", "horn", "dawn"):
    painting = out / f"muster-{part}.png"
    if painting.is_file():
        prepared.add(painting)
for beat in ("memory", 1, 2):
    for track in ("voice", "score", "foley"):
        stem = out / f"muster-{beat}-{track}.wav"
        if stem.is_file():
            prepared.add(stem)
for cue in out.glob("growth-*.wav"):
    prepared.add(cue)
dialogue = [f"{area}-{line}" for area in range(1,11) for line in range(7)]
dialogue += [f"home-{area}-{line}" for area in range(11,41) for line in range(8)]
for tag in ["call-3","call-4","call-5","call-6",*dialogue, *range(1, 11), "knock", "reply", "mail-1", "leaf-1", "cloth-1", "bow-2", "edge-3",
            "heal-1", "foot-1", "foot-3", "muster-quay", "gust-1", "fire-3", "ward-2"]:
    cue = out / f"road-{tag}.wav"
    if cue.is_file():
        prepared.add(cue)
from reward_icons import prepare_icons
prepared.update(prepare_icons(root,args.client_data.resolve(),out))
required = {"friz.ttf", "kalimdor.png", "azeroth.png", "2523-0.mp3", "852-0.wav"}
for row in (root/"content/war/routes.txt").read_text(encoding="utf8").splitlines():
    if row and not row.startswith("#"):
        required.add(row.split("|")[1]+".png")
missing = required - {file.name for file in prepared}
if missing:
    raise ValueError(f"Missing local media: {sorted(missing)}")
with (out/"manifest.sha256").open("w", encoding="utf8", newline="\n") as index:
    for file in sorted(prepared):
        index.write(f"{hashlib.sha256(file.read_bytes()).hexdigest()}  {file.name}\n")
print(f"Local pack at {out} ({len(prepared)} files, {sum(p.stat().st_size for p in prepared)//1048576} MiB)")
