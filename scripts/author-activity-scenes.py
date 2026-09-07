"""Bounded vanilla activity scenes; coordinates derive from the archived MaNGOS Zero reference."""
import argparse
import json
import math
import re
from pathlib import Path
root = Path(__file__).resolve().parents[1]
args = argparse.ArgumentParser(); args.add_argument("--require-surveys", action="store_true"); options = args.parse_args()
anchors = json.loads((root / "content/planning/authoring/world-anchors.json").read_text())["anchors"]
teleports = {name: (a["x"], a["y"], a["z"], a["yaw"], a["mapId"]) for name, a in anchors.items()}
activities = json.loads((root / "content/rules/activities.json").read_text())
zones = {z["id"]: z for z in json.loads((root / "content/zones/zones.json").read_text())["zones"]}
specific = {"deadmines": "Moonbrook", "blackrock-spire": "BlackrockStronghold", "scholomance": "CaerDarrow",
            "gurubashi-arena": "GurubashiArena", "onyxia-raid": "Onyxia'sLair", "azuregos": "Azshara"}
existing = {"essence-fire": "burning-steppes", "essence-water": "wetlands", "essence-earth": "badlands",
            "essence-light": "tirisfal-glades", "essence-dark": "deadwind-pass", "essence-common": "deadwind-pass", "trial-medivh": "deadwind-pass"}
interiors = json.loads((root / "content/planning/authoring/activity-interiors.json").read_text())
requests = []
for activity in activities["activities"]:
    id_ = activity["id"]
    if id_ in interiors:
        authored = interiors[id_]
        activity["scene"] = authored["scene"]
        requests.append(authored["pack"])
        if options.require_surveys and not (root / "_work/packs" / authored["scene"]["regionId"] / "manifest.json").exists():
            raise RuntimeError("Missing interior pack " + authored["scene"]["regionId"])
        continue
    if id_ in specific:
        name = specific[id_]; x, y, z, yaw, mapid = teleports[name]
        region = "activity-" + id_
        source = "MaNGOS Zero vanilla game_tele: " + name
        requests.append(dict(regionId=region, map="Azeroth" if mapid == 0 else "Kalimdor", worldX=x, worldY=y, worldZ=z, halfExtent=120, source=source))
    else:
        region = existing[id_]; hub = zones[region]["hub"]
        x, y, z, yaw, mapid = hub["worldX"], hub["worldY"], hub["worldZ"], 0, 0
        source = "Shared authored chapter region: " + region
    manifest_path = root / "_work/packs" / region / "manifest.json"
    if manifest_path.exists():
        manifest = json.loads(manifest_path.read_text())
        asset = next(a for a in manifest["assets"] if a["id"] == "data/vanilla/regions/" + region)
        data = json.loads((manifest_path.parent / asset["objectPath"]).read_text())
        arenas = data.get("arenas", [])
        if arenas:
            arena = sorted(arenas, key=lambda a: (a.get("obstructionFraction", 0), -a.get("score", 0)))[0]
            world = arena["world"]
            x, y, z = world
            yaw = math.radians(arena["viewYawDegrees"])
            source += "; local pack arena survey"
        elif id_ == "gurubashi-arena":
            source += "; structural arena floor anchor; runtime WMO collision supplies surface height"
        elif options.require_surveys:
            raise RuntimeError("No arena survey for " + region)
    elif options.require_surveys:
        raise RuntimeError("Missing pack " + region)
    activity["scene"] = dict(regionId=region, worldX=x, worldY=y, worldZ=z, viewYawDegrees=math.degrees(yaw), source=source)
    if id_ in existing and activity["waves"] > 1:
        candidates = [s["arena"] for s in zones[region]["stages"] if s.get("arena")]
        chosen = [candidates[0]]
        while len(chosen) < activity["waves"]:
            remaining = [a for a in candidates if a not in chosen]
            chosen.append(max(remaining, key=lambda a: min((a["worldX"]-b["worldX"])**2+(a["worldY"]-b["worldY"])**2 for b in chosen)))
        names = ["Outer grounds", "Inner ward", "Keeper's circle"] if id_ != "trial-medivh" else ["The approach", "Arcane ward", "Medivh's trial"]
        activity["scene"]["rooms"] = [dict(name=names[i], **{k:a[k] for k in ["worldX","worldY","worldZ","viewYawDegrees"]}) for i,a in enumerate(chosen)]
        activity["scene"].update({k:chosen[0][k] for k in ["worldX","worldY","worldZ","viewYawDegrees"]})

(root / "content/rules/activities.json").write_text(json.dumps(activities, indent=2) + "\n", encoding="utf-8")
(root / "content/planning/activity-regions.json").write_text(json.dumps(dict(schemaVersion=1, regions=requests), indent=2) + "\n", encoding="utf-8")
print(f"Authored {len(activities['activities'])} scenes; {len(requests)} additional region packs")
