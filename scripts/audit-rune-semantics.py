"""Rebuild the item semantics and independent SW growth comparison for the audit.
Run after Game.Sim --rune-combat-audit. Outputs scalar metadata only; never edits content.
"""
import argparse, collections, hashlib, json, math
from pathlib import Path

parser = argparse.ArgumentParser()
parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parents[1])
parser.add_argument("--output", type=Path, default=Path("_work/rune-audit"))
args = parser.parse_args()
root = args.root.resolve()
out = args.output if args.output.is_absolute() else root / args.output
out.mkdir(parents=True, exist_ok=True)
def read(path): return json.loads((root / path).read_text(encoding="utf-8-sig"))
def write(name, obj): (out / name).write_text(json.dumps(obj, indent=2) + "\n", encoding="utf-8")
items = read("content/items/elwynn-northshire-items.json")["items"]
sets = read("content/rules/gear-systems.json")["sets"]
intents = read("content/planning/equipment-intent-map.json")["sets"]
activities = read("content/rules/activities.json")["activities"]
families = read("content/families/families.json")["families"]
members = {m["id"]: (f, m) for f in families for m in f["members"]}
rules = read("content/rules/gear-systems.json")
set_by = {s["id"]: s for s in sets}
core_slots = {"hands","feet","chest","head","legs","shoulder"}
groups = collections.defaultdict(list)
for i in items:
    v = i.get("visual") or {}
    if v.get("setId"):
        groups[(v.get("sourceEra"), v["setId"])].append(i)
def slots_of(seq):
    result = {i["slot"] for i in seq if i["slot"] in core_slots}
    return sorted(result)
armor_rows = []
for s in intents:
    group = groups[(s["era"], s["sourceSetId"])]
    slots = slots_of(group)
    fx = set_by[s["effectId"]]
    armor_rows.append({**s, "itemCount": len(group), "uniqueSlots": slots,
        "requiredPieces": fx["pieces"], "standaloneActivations": len(slots) // fx["pieces"],
        "referenceSet": fx["referenceSet"], "implementedSixSlotThreshold": fx["pieces"],
        "itemIds": sorted(i["id"] for i in group)})
item_map = [{"id": i["id"], "name": i["displayName"], "slot": i["slot"],
    "sourceEra": (i.get("visual") or {}).get("sourceEra"),
    "sourceSetId": (i.get("visual") or {}).get("setId"),
    "sourceSetName": (i.get("acquisition") or {}).get("sourceSetName"),
    "armor": (i.get("visual") or {}).get("armorClass"),
    "appearanceDefault": i.get("gearSetId"), "defaultReferenceSet": set_by[i["gearSetId"]]["referenceSet"] if i.get("gearSetId") else None,
    "setAssignment": "requested inscription wins; source identity supplies a default" if i["slot"] in core_slots else "auxiliary; no inscription contribution",
    "acquisition": i.get("acquisition")} for i in items]
write("all-items.json", item_map)
write("armor-map.json", armor_rows)
write("all-source-sets.json", [{"era": era, "sourceSetId": sid, "names": sorted({(i.get("acquisition") or {}).get("sourceSetName") or "unknown" for i in group}), "slots": slots_of(group), "effects": sorted({i.get("gearSetId") or "unbound" for i in group}), "itemIds": sorted(i["id"] for i in group)} for (era, sid), group in sorted(groups.items())])
coverage = []
for s in sets:
    locked = [i for i in items if i.get("gearSetId") == s["id"]]
    coverage.append({"id": s["id"], "reference": s["referenceSet"], "pieces": s["pieces"],
        "suggestedItems": len(locked), "namedTierSets": sum(a["effectId"] == s["id"] for a in intents),
        "suggestedArmor": sorted({(i.get("visual") or {}).get("armorClass") or "weapon" for i in locked}),
        "dungeons": [a["id"] for a in activities if s["id"] in a.get("gearSets", [])]})
# Definition-level access: generic unlocked identities can receive each listed dungeon effect.
# This is eligibility, not drop probability or guaranteed class-compatible rewards.
class_rows = []
for cls, weapons in rules["weaponProficiencies"].items():
    tier = 4 if cls in ["Warrior", "Paladin"] else 3 if cls in ["Hunter", "Shaman"] else 2 if cls in ["Rogue", "Druid"] else 1
    def wearable(i):
        v = i.get("visual") or {}
        armor, weapon = v.get("armorClass"), v.get("weaponClass")
        if {"Cloth":1, "Leather":2, "Mail":3, "Plate":4}.get(armor, 0) > tier: return False
        if armor == "Shield": return cls in rules["shieldClasses"]
        if not weapon: return True
        return weapon in weapons and (i["slot"] != "offHand" or weapon == "Focus" or cls in rules["dualWieldClasses"])
    for a in activities:
        if a["kind"] != "dungeon": continue
        pool = [i for i in items if a["id"] in (i.get("acquisition") or {}).get("activities", []) and wearable(i)]
        for sid in a["gearSets"]:
            eligible = [i for i in pool if i["slot"] in core_slots]
            for armor in ["Cloth", "Leather", "Mail", "Plate"][:tier]:
                for slot in core_slots:
                    if not any(i["slot"] == slot and (i.get("visual") or {}).get("armorClass") == armor for i in eligible):
                        fallback = sorted((i for i in items if i["slot"] == slot and (i.get("visual") or {}).get("armorClass") == armor and i.get("acquisition") is None),key=lambda i:i["id"])
                        if not fallback: fallback=sorted((i for i in items if i["slot"]==slot and (i.get("visual") or {}).get("armorClass")==armor and (i.get("acquisition") or {}).get("minimumFloor",1)<=10),key=lambda i:i["id"])
                        eligible.append(fallback[0])
            fixed = [i for i in eligible if i.get("gearSetId") == sid]
            class_rows.append({"class":cls,"activity":a["id"],"set":sid,
                "eligibleAtB10":len(eligible), "suggestedItems":len(fixed),
                "possibleSlots":slots_of(eligible), "suggestedSlots":slots_of(fixed)})
write("class-access.json", class_rows)
summary = {"items":len(items), "definitionLockedItems":0,"sourceSuggestedEffects":sum(bool(i.get("gearSetId")) for i in items),
    "namedTierSets":len(intents), "sourceSetGroupsIncludingNonTier":len(groups), "gameplaySets":len(sets),
    "tierEffects":len({s["effectId"] for s in intents}),
    "standaloneInactiveNamedSets":len([x for x in armor_rows if x["standaloneActivations"] == 0]),
    "coverage":coverage,
    "incompleteClassDungeonEffects":[x for x in class_rows if len(x["possibleSlots"]) < 6]}
write("items-summary.json", summary)
# SWARFARM's public calculator, pinned at cf852e.../bestiary/models/monsters.py:198.
# Independent formula; no import/execute of downloaded code. At fractional normalized
# levels we interpolate the exponential curve. Integer SW levels use its rounding.
multipliers = [(1,1.9958),(1.9958,3.03050646),(3.03050646,4.364426603),
    (4.364426603,5.941390935),(5.941390935,8.072330795),(8.072330795,10.97901633)]
def sw_stat(raw, grade, coordinate, hp=False):
    start, end = [round(raw * n) for n in multipliers[grade-1]]
    value = round(start * math.exp(math.log(end / start) * (coordinate - 1) / (9 + 5 * grade)))
    return value * (15 if hp else 1)
mapping = {m["memberId"]:m for m in read("content/planning/semantic-kit-map.json")["members"]}
states = json.loads((out/"progression.json").read_text())["rows"]
curve_rows, endpoints, source_checks = [], [], []
source_dir = root / "content/references/swarfarm/2026-09-04/staples"
for sid in sorted({m["sourceMonsterId"] for m in mapping.values()}):
    raw = json.loads((source_dir/f"monster-{sid}.json").read_text())
    for key, source_key, hp in [("hp","max_lvl_hp",True),("attack","max_lvl_attack",False),("defense","max_lvl_defense",False)]:
        calculated = sw_stat(raw["raw_"+key],6,40,hp)
        source_checks.append({"monster":sid,"stat":key,"calculated":calculated,"captured":raw[source_key],"match":calculated == raw[source_key]})
for row in states:
    m = mapping.get(row["member"])
    if not m: continue
    sid = m["sourceMonsterId"]
    raw = json.loads((source_dir/f"monster-{sid}.json").read_text())
    if not row["awakened"]:
        sid = raw["awakens_from"]
        raw = json.loads((source_dir/f"monster-{sid}.json").read_text())
    comparisons = {}
    for key, swkey, hp in [("MaxHealth","hp",True),("Attack","attack",False),("Defense","defense",False)]:
        expected = sw_stat(raw["raw_"+swkey],row["grade"],row["swLevelCoordinate"],hp)
        actual = row["stats"][key]
        budget = members[row["member"]][1]["referenceGrowth"]["budgetMultiplier"]
        budgeted = round(expected * budget)
        comparisons[key] = {"war":actual,"sw":expected,"budgetMultiplier":budget,"expectedBudgeted":budgeted,"budgetedDelta":actual-budgeted,"ratio":round(actual/expected,5)}
    record = {k:row[k] for k in ["member","grade","level","awakened","swLevelCoordinate"]}
    secondary = {key: {"war": row["stats"][key], "sw": raw[swkey] + offset, "delta": row["stats"][key] - raw[swkey] - offset} for key, swkey, offset in [("Speed", "speed", 0), ("CritRate", "crit_rate", 0), ("CritDamage", "crit_damage", 100), ("Hit", "accuracy", 0), ("Resistance", "resistance", 0)]}
    record.update(sourceMonster=sid, sourceName=raw["name"], comparisons=comparisons, secondaryDeltas=secondary)
    curve_rows.append(record)
    if row["grade"] == 6 and row["level"] == 60: endpoints.append(record)
write("reference-curve.json", {"formulaSource":"https://github.com/swarfarm/swarfarm/blob/cf852e1047fec81aa8b4d1ad705fb822bc80aad5/bestiary/models/monsters.py#L198",
    "method":"Community calculator, not official Com2uS server. Normalized per-grade coordinate; fractional coordinates explicitly interpolated. Raw endpoints independently checked.", "sourceChecks":source_checks,"rows":curve_rows})
write("reference-endpoints.json", endpoints)
assert all(v["budgetedDelta"] == 0 for r in curve_rows for v in r["comparisons"].values()), "Growth diverges from the independently budgeted reference curve"
assert all(x["match"] for x in source_checks), "Independent calculator does not reproduce the captured source endpoints"
assert len({(r["member"], r["grade"], r["level"], r["awakened"]) for r in states}) == len(states), "Duplicate progression states"
assert all(r["stats"][k] > 0 for r in states for k in ["MaxHealth", "Attack", "Defense", "Speed"]), "Nonpositive progression stat"
curve_summary = []
for grade in range(1,7):
    for level in sorted({1,grade*10//2,grade*10}):
        selection = [r for r in curve_rows if r["grade"]==grade and r["level"]==level and r["awakened"]]
        if not selection: continue
        ratios = [v["ratio"] for r in selection for v in r["comparisons"].values()]
        curve_summary.append({"grade":grade,"warLevel":level,"swCoordinate":selection[0]["swLevelCoordinate"],
            "minRatio":min(ratios),"maxRatio":max(ratios),"samples":len(selection)})
write("reference-summary.json", {"allStates":len(states),"mappedStates":len(curve_rows),"mappedMembers":len(mapping),"budgetedPrimaryMismatches":sum(v["budgetedDelta"] != 0 for r in curve_rows for v in r["comparisons"].values()),
    "sourceChecks":source_checks,"curve":curve_summary,"unmappedMembers":sorted(set(members)-set(mapping))})
docs = root/"docs/audits"
docs.mkdir(parents=True,exist_ok=True)
lines = ["# Armor appearance to rune semantics: complete tier-set inventory", "",
    "Generated by `scripts/audit-rune-semantics.py`. Implemented six-slot inscriptions. Counts combine across appearance families; a requested effect overrides the source default. Standalone counts only the six core armor slots. Complete all-item and non-tier indices are generated beside the simulation results.", "",
    "| Source identity | Tier / armor | Rune → War effect | Items / distinct slots | Current threshold | Alone active? | Earliest source floor |",
    "| --- | --- | --- | --- | --- | --- | --- |"]
for a in armor_rows:
    lines.append(f"| {a['name']} ({a['era']}:{a['sourceSetId']}) | {a['tier']} / {a['armor']} | {a['referenceSet']} → {a['effectId']} | {a['itemCount']} / {len(a['uniqueSlots'])} | {a['requiredPieces']} | {'Yes' if a['standaloneActivations'] else 'No: mix appearances'} | {a['minimumFloor']} |")
(docs/"ARMOR-RUNE-INVENTORY.md").write_text("\n".join(lines)+"\n",encoding="utf-8")
print(json.dumps({k:v for k,v in summary.items() if k not in ["coverage","incompleteClassDungeonEffects"]},indent=2))
print("Incomplete class/effect pools:",len(summary["incompleteClassDungeonEffects"]))
print("Reference states:",len(curve_rows),"source endpoint checks:",sum(x["match"] for x in source_checks),"/",len(source_checks))
print(json.dumps(curve_summary[-3:],indent=2))
