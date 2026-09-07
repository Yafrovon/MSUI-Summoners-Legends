"""Project weapon proficiencies; focus items reuse verified vanilla display assets."""
import json
from pathlib import Path
root = Path(__file__).resolve().parents[1]
path = root / "content/rules/gear-systems.json"
rules = json.loads(path.read_text())
rules["weaponProficiencies"] = {
    "Warrior": ["Sword1H", "Sword2H", "Axe1H", "Axe2H", "Mace1H", "Mace2H", "Staff", "Dagger", "Fist", "Bow"],
    "Paladin": ["Sword1H", "Sword2H", "Axe1H", "Axe2H", "Mace1H", "Mace2H", "Focus"],
    "Hunter": ["Sword1H", "Sword2H", "Axe1H", "Axe2H", "Staff", "Dagger", "Fist", "Bow"],
    "Shaman": ["Axe1H", "Axe2H", "Mace1H", "Mace2H", "Staff", "Dagger", "Fist", "Focus"],
    "Rogue": ["Sword1H", "Mace1H", "Dagger", "Fist", "Bow"],
    "Druid": ["Mace1H", "Mace2H", "Staff", "Dagger", "Fist", "Focus"],
    "Priest": ["Mace1H", "Staff", "Dagger", "Wand", "Focus"],
    "Mage": ["Sword1H", "Staff", "Dagger", "Wand", "Focus"],
    "Warlock": ["Sword1H", "Staff", "Dagger", "Wand", "Focus"]
}
for class_name in rules["weaponProficiencies"]:
    rules["weaponProficiencies"][class_name].extend(["FishingPole", "Tool"])
for class_name in ["Warrior", "Hunter", "Rogue"]:
    rules["weaponProficiencies"][class_name].extend(["Gun", "Crossbow", "Thrown"])
for class_name in ["Warrior", "Hunter", "Paladin"]:
    rules["weaponProficiencies"][class_name].append("Polearm")
rules["shieldClasses"] = ["Warrior", "Paladin", "Shaman"]
rules["dualWieldClasses"] = ["Warrior", "Hunter", "Rogue"]
path.write_text(json.dumps(rules, indent=2) + "\n", encoding="utf-8")
path = root / "content/items/elwynn-northshire-items.json"
data = json.loads(path.read_text())
wand = next(x for x in data["items"] if x.get("visual", {}).get("weaponClass") == "Wand")
for suffix, name in [("01", "Apprentice's Focus"), ("02", "Warden's Channeling Focus")]:
    id_ = "focus-off-hand-" + suffix
    if not any(x["id"] == id_ for x in data["items"]):
        focus = json.loads(json.dumps(wand))
        focus.update(id=id_, displayName=name, slot="offHand", occupiesBothHands=False, delivery=None,
                     source="Project focus using the verified vanilla wand display; focus classification is an adaptation.")
        focus["visual"]["weaponClass"] = "Focus"
        data["items"].append(focus)
path.write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")
