"""Author editable alpha refuge upgrades, milestones and vendor inventory."""
import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
upgrades = []
for id_, name, stat, step, currency in [
    ("war-banner", "War Banner", "attackPowerPercent", 2, "glory"),
    ("ancestral-totem", "Ancestral Totem", "hitPointsPercent", 2, "glory"),
    ("stone-ward", "Stone Ward", "defensePercent", 2, "glory"),
    ("wind-shrine", "Wind Shrine", "speed", 1, "glory"),
    ("battle-standard", "Battle Standard", "critDamage", 2, "glory"),
]:
    upgrades.append(dict(id=id_, name=name, stat=stat, percentPerLevel=step, currency=currency,
                         costs=[20, 30, 45, 65, 90, 120, 160, 210, 270, 350]))
milestones = []
def milestone(id_, name, kind, target, gold, materials, activity=None):
    milestones.append(dict(id=id_, name=name, kind=kind, target=target, activityId=activity,
                           reward=dict(gold=gold, materials=materials)))
for count in [1, 5, 13, 30, 60, 100, 200, 367]:
    milestone(f"explore-{count}", f"Clear {count} campaign stages", "campaignClears", count,
              500 + count * 50, {"mystical-scroll": 1 if count < 30 else 3})
milestone("first-awakening", "Awaken a summon", "awakenedSummons", 1, 3000, {"training-tome": 1})
milestone("first-six-star", "Raise a summon to six stars", "sixStarSummons", 1, 10000, {"mystical-scroll": 3})
milestone("six-star-team", "Raise five summons to six stars", "sixStarSummons", 5, 25000, {"legendary-scroll": 1})
milestone("arena-first", "Win an arena challenge", "arenaWins", 1, 1000, {"glory": 20})
milestone("arena-veteran", "Win fifty arena challenges", "arenaWins", 50, 5000, {"glory": 100})
milestone("masterwork", "Own a fully upgraded piece of gear", "upgradedGear", 1, 3000, {"enchanting-gem": 1})
activities = json.loads((root / "content/rules/activities.json").read_text())["activities"]
for activity in activities:
    if activity["kind"] == "dungeon":
        for floor in [1, 5, 10]:
            milestone(f"{activity['id']}-{floor}", f"Clear {activity['displayName']} floor {floor}", "dungeonFloor", floor,
                      floor * 1000, {"mystical-scroll": 1 if floor < 10 else 3}, activity["id"])
    if activity["kind"] == "worldBoss":
        milestone("world-expedition", "Score 40,000 against the world boss", "worldBossScore", 40000, 5000,
                  {"mystical-scroll": 3}, activity["id"])
offers = []
def offer(id_, name, vendor, currency, cost, material, quantity, stock, rotating=False):
    offers.append(dict(id=id_, name=name, vendor=vendor, currency=currency, cost=cost, material=material,
                       quantity=quantity, stock=stock, rotating=rotating))
offer("glory-tome", "Training Tome", "Arena Quartermaster", "glory", 180, "training-tome", 1, 1)
offer("glory-scroll", "Mystical Scroll", "Arena Quartermaster", "glory", 80, "mystical-scroll", 1, 2)
offer("dust-essence", "Common Essences", "Artificer", "arcane-dust", 12, "essence-common", 3, 20)
offer("dust-gem", "Enchanting Gem", "Artificer", "arcane-dust", 80, "enchanting-gem", 1, 5)
offer("dust-grind", "Grinding Stone", "Artificer", "arcane-dust", 60, "grindstone", 1, 5)
for element in ["fire", "water", "earth", "light", "dark"]:
    offer(f"caravan-{element}", f"{element.title()} Essence Bundle", "Traveling Merchant", "gold", 5000,
          f"essence-{element}", 5, 3, True)
offer("caravan-scroll", "Discount Mystical Scroll", "Traveling Merchant", "gold", 24000, "mystical-scroll", 1, 2, True)
offer("caravan-tome", "Rare Training Tome", "Traveling Merchant", "gold", 120000, "training-tome", 1, 1, True)
offer("caravan-gem", "Enchanting Gem", "Traveling Merchant", "gold", 9000, "enchanting-gem", 1, 2, True)
offer("caravan-grind", "Grinding Stone", "Traveling Merchant", "gold", 7500, "grindstone", 1, 2, True)
offer("caravan-stones", "Summoning Stones", "Traveling Merchant", "gold", 25000, "summoning-stone", 50, 2, True)
offer("glory-divination", "Divination Scroll", "Arena Quartermaster", "glory", 350, "divination-scroll", 1, 1)
milestone("divination-unlocked", "Clear thirty campaign stages", "campaignClears", 30, 0, {"divination-scroll": 1, "summoning-stone": 50})
data = dict(schemaVersion=1, revision="alpha-account-services-1-provisional-economy", rotationHours=24,
            rotatingSlots=4, upgrades=upgrades, milestones=milestones, offers=offers)
weekly_path = root / "content/planning/weekly-market.json"
if weekly_path.exists():
    data["offers"].extend(json.loads(weekly_path.read_text(encoding="utf-8"))["offers"])
    data["revision"] = "earned-weekly-2026-09-06"
(root / "content/rules/account-services.json").write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")
