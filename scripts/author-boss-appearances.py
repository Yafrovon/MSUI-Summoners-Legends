"""Boss art mappings use verified vanilla creature template display IDs; combat stats remain SW adaptations."""
import json
from pathlib import Path
root = Path(__file__).resolve().parents[1]
path = root / "content/rules/activities.json"
data = json.loads(path.read_text())
bosses = {
    "deadmines": (642, 1269, "Sneed's Shredder"),
    "blackrock-spire": (9568, 8711, "Overlord Wyrmthalak"),
    "scholomance": (10508, 7919, "Ras Frostwhisper"),
    "onyxia-raid": (10184, 8570, "Onyxia"),
    "azuregos": (6109, 11460, "Azuregos"),
}
for activity in data["activities"]:
    if activity["id"] not in bosses: continue
    entry, display, name = bosses[activity["id"]]
    activity["bossName"] = name
    activity["bossVisual"] = dict(assetId=f"models/vanilla/creature/{display}", displayId=display, sourceEra="vanilla")
path.write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")
records = [dict(activity=id_, creatureEntry=entry, displayId=display, name=name,
                source="https://github.com/mangoszero/database/blob/master/World/Setup/FullDB/creature_template.sql")
           for id_, (entry, display, name) in bosses.items()]
(root / "content/planning/boss-appearances.json").write_text(json.dumps(dict(schemaVersion=1, bosses=records), indent=2) + "\n", encoding="utf-8")
