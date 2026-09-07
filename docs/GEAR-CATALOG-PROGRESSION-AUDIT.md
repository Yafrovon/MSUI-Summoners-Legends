# Gear catalog and progression gap — 2026-09-05

The current implementation does not meet the requested broad vMaNGOS 1–60 equipment progression. This audit changes no gameplay, player saves, database data or phone state.

## Verified current state

- 78 authored equipment definitions; 34 retain source item entries and 44 are project definitions using vanilla displays. There are 66 distinct referenced display IDs.
- Ten main-hand and six off-hand definitions. Every campaign chapter reuses the same ten main-hand candidates. Armor/body slots have six definitions each; several accessory slots have only two.
- The original item_template extract has 1,319 rows and required levels 0–15. It is not a full 1–60 import, and a pinned vMaNGOS database revision is not recorded in current content.
- Main stats, substats, sets, quality and stars come from project/SW-style roll tables. Original required level, item level, base stats and drop ownership do not drive runtime equipment progression.
- Normal drops 1–3 stars (boss 2–4), Hard 3–5 (boss 4–6), Heroic 5–6 (boss 6). These bands depend on difficulty, not chapter tier.
- Higher dungeon floors increase stars and choose an activity set, but draw item identities from the same global catalog after slot gating.
- Campaign tiers increase enemy power and gold/XP and unlock slots. They are not character-level bands. Both Northshire and Valley of Trials are unlocked starting homes; only Northshire leads into the implemented campaign graph.

## Required correction

1. Import a versioned, read-only vMaNGOS equipment catalog with original entry, name, display, required level, item level, rarity, inventory type, proficiency/class restrictions, stats, set and spell references. Retain provenance and exclusion reasons. Never write a live server database.
2. Target nearly all legitimate player-equippable vanilla gear, across leveling and endgame. Exclude test/GM/deprecated/non-equippable rows; retain distinct item identities even when they share art. Check missing/invalid visuals explicitly.
3. Import or derive zone, creature/boss, dungeon/raid, quest and vendor acquisition associations, including referenced loot tables, rather than copying one pool to every chapter.
4. Author explicit campaign level bands and endgame tiers. Combine content tier with difficulty for the available item pool and roll budget; high difficulty in an opening zone must not grant the full endgame catalog.
5. Keep MMO item identity, baseline rarity and source progression distinct from SW-style stars, upgrades and randomized secondary rolls. Translate original stats and effects into supported combat mechanics rather than assuming raw MMO numbers are balanced here.
6. Preserve existing owned item IDs and inventory/equipment references through migration. Extend asset compilation lazily or by required chapter; validate representative appearances, all item references, drop reachability and monotonic progression.
7. Report coverage by slot, armor/weapon class, source level band, zone and dungeon; identify excluded items and shared displays. A large random-roll count must not be mistaken for many distinct base items.

The zone prerequisite graph is exported in GEAR-CATALOG-PROGRESSION-AUDIT.json. The existing tier graph has deliberate but non-MMO level ordering (for example Dun Morogh and Tirisfal after Elwynn Forest), tier skips (Loch Modan directly unlocks Badlands), and AND gates at Hinterlands, Burning Steppes, Deadwind Pass and Eastern Plaguelands. These need explicit review when assigning the requested 1–60 progression.
