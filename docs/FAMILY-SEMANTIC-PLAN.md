# Player-family semantic plan

Revision vanilla-race-sex-class-family-plan-2. Nico's latest corrections supersede
the earlier C05 proposal: sex is part of family identity, and family names are
authored archetypes rather than raw class labels.

**Internal identity: race × sex × class. Member identity: specialization/element.**
There are 40 vanilla race/class combinations, two sex-specific families each:
80 player families and 400 elemental members before creature/fodder families.
Every entry in `content/planning/family-plan.json` has an explicit sex, internal
class, authored family name, five spec/element identities and five invented
awakened names. The plan does not claim those kits/models are all implemented.

| Internal example | Player-facing family |
| --- | --- |
| Human / Male / Warrior | Human Fighter |
| Human / Female / Warrior | Human Duelist |
| Orc / Male / Warrior | Orc Brute |
| Orc / Female / Warrior | Orc Reaver |
| Night Elf / Male / Warrior | Night Elf Bladeguard |
| Night Elf / Female / Warrior | Night Elf Sentinel |

Human Fighter and Orc Brute are Nico's examples; the other labels and invented
names are authored proposals. Sex-specific families have distinct kits and
progression identities, not just a cosmetic model swap. Their shared Warcraft
class remains useful source metadata, never an automatically generated title.

| Race | Internal class coverage, each with Male and Female families |
| --- | --- |
| Human | Warrior, Paladin, Rogue, Priest, Mage, Warlock |
| Dwarf | Warrior, Paladin, Hunter, Rogue, Priest |
| Gnome | Warrior, Rogue, Mage, Warlock |
| Night Elf | Warrior, Hunter, Rogue, Priest, Druid |
| Orc | Warrior, Hunter, Rogue, Shaman, Warlock |
| Troll | Warrior, Hunter, Rogue, Priest, Shaman, Mage |
| Tauren | Warrior, Hunter, Shaman, Druid |
| Undead | Warrior, Rogue, Priest, Mage, Warlock |

The original ten production race/class concepts remain marked as the first
cohort, now represented by both sex-specific entries (20 planned families):
Human Warrior, Orc Warrior, Dwarf Priest, Gnome Mage, Night Elf Druid,
Troll Hunter, Tauren Shaman, Undead Warlock, Human Paladin and Undead Rogue.
These are internal coverage labels; their actual titles are in the JSON.

Human male Fighter: Fury/Fire, Arms/Water, Protection/Earth; Light and Dark blend
spec concepts. Shared basic attacks and overlapping skills are deliberate within
each family. Neither a spec nor an element implies four unrelated skills.
Other class/spec assignments in the plan are explicit starting proposals.

Awakening reveals a permanent, invented proper name. `Fire Human Fighter`
becomes `Aldric Lionguard`. Duplicates share the catalogue name but retain
separate owned IDs, equipment and progression. Existing member/save IDs such as
`warrior-fire` remain stable despite the corrected display label.

The runtime Human Fighter now declares Human/Male/Warrior metadata and an
explicit male model; female entries cannot silently point to that same model.
All 20 initial player families now have kits, names, progression, proficiency and matching models. All 16 vanilla race/sex asset packs compile. The remaining 60 planned player families still need content authoring; they are not enabled as placeholder kits.

Creature families remain separate: Kobold, Wolf, Defias Bandit, Woodland Critter,
Defias Wizard, Defias Outlaw, Stray Cat and Northshire Guard are not relabeled
as player families.

For the remaining 60 planned families, authoring includes source/version-specific SW skill equivalence,
natural-grade/leader budgets, awakening changes, proficiency, base-stat anchors,
verified model/equipment appearances, and early-game role. See
[ALPHA-SPEC.md](ALPHA-SPEC.md) and [SW-REFERENCE-LEDGER.md](SW-REFERENCE-LEDGER.md).
