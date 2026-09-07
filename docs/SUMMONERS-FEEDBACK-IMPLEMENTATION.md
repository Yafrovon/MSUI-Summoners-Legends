# Summoners War feedback implementation

Implemented in SuperUI-War on 2026-09-05.

- Each manual turn starts with S1 selected. An available selected skill overrides it; inspecting a cooldown skill keeps the current valid choice. Direct target clicks submit actual `BattleCommand` inputs to `BattleSession`.
- Cooldown icons stay dark in normal, hover, pressed, and focused states. A high-contrast remaining-turn number overlays the icon. The wave counter is upper-right, with no central wave banner.
- All 24 campaign chapters now support actual authored 3–5 enemy formations and 3–5-wave regular encounters. The opening introduction and distinct boss finales remain. The engine uses each wave's actual enemy count; content validation checks the permitted maximum. Regeneration preserves surveyed arenas.
- All 560 skill-up tracks were audited. Fixed 64 ineffective recovery upgrades by retaining the adapted skill's heal alongside its elemental rider. Recovery bonuses round at final HP calculation. Existing skill levels and caps are preserved. The training menu lists every upgrade, and content validation rejects ineffective steps.
- Added 241 inventory icons: 78 gear definitions and 163 resource/piece currencies. Gear uses ItemDisplayInfo inventory artwork or a documented slot fallback. Scroll types have distinct source art. Equipped slots, gear lists, patterns, merchant items, resource costs, pieces, and rewards show item icons.
- Added the functional Summonhenge: an owned vanilla warlock shrine, six stone pillars, a raised rune seal, textured stone, and local ritual lighting. It opens summoning from the refuge and surrounds actual summon reveals. The reveal remains zoomed out and supports repeat summoning.
- Exported the full current data graph: 2,401 nodes and 16,925 relationships, plus raw rules, original source references, item icons, reverse-source CSV, skill-up tracks, and webpage-building instructions. Missing acquisition sources are explicitly flagged.

## Validation

Debug and Release builds pass without warnings. Full regression suite: 266 passing tests (213 core, 22 formats, 31 packaging). This includes a check that every authored skill-up changes its runtime skill, exact healing precision checks, and actual formation sizes.

Content and schema audits pass. All 58 local packs pass integrity verification. Every exported icon resolves; every graph edge resolves; probabilities sum to one for 1,038 campaign/ordinary-summon sources. The existing twenty-menu QA route was rendered and reviewed, with follow-up fixes for equipped-slot icons and multi-resource cost rows.

In-game checks use isolated QA profiles. Direct enemy clicks recorded S1 without touching its button. Selecting S2 recorded S2; the next actor returned to S1. A four-turn cooldown was visually verified on the darkened S3 icon. Clicking that cooldown icon to inspect it, then clicking an enemy, recorded S1 correctly. A five-wave real battle completed in 22 turns. A four-wave battle completed in 47 turns; its single-character party was used to keep cooldown counters visible for inspection.

Evidence lives under `_work/live-qa/`: `cooldown-final.jpg`, `five-wave-result.json`, `five-wave-proof.json`, `cooldown-inspection-s1.log`, and the dated game captures referenced there. No normal player save or external server was changed.

The export and next-agent instructions are in [game-atlas/README.md](data/game-atlas/README.md). Its [FINDINGS.md](data/game-atlas/FINDINGS.md) distinguishes the implemented 78-item catalogue from the full MMO database and identifies five unsourced scroll types plus 139 unsourced piece currencies.
