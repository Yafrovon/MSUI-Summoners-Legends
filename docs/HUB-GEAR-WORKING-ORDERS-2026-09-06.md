# Hub, collection and gear working orders

Status: implemented and verified. Source exceptions and measured results are recorded in the [verification report](HUB-GEAR-VERIFICATION-2026-09-06.md).

## Intent map

| Player intent | Summoners War system | SuperUI-War implementation contract |
| --- | --- | --- |
| A home worth returning to | Island buildings and compact edge controls | Northshire is the home hub. Compact account/resources at the edges, a bottom action dock, and clickable world services replace the crowded top navigation. Preserve existing button styling. |
| A shop to revisit | Magic Shop hourly stock; separate limited shops | A recognizable imported merchant object opens deterministic hourly offers. Sold stock and currency survive saves/restarts. Daily and weekly offers remain separate. Currency is earned in play. |
| Exciting rare summons | Lightning before exceptional summon reveals | Lightning for natural 4★+, and natural 3★+ from low-grade Recruitment scrolls. Visual celebration never changes summon odds/results. |
| Adventures leave home | Scenario stages outside the island | All scenario stage anchors and wave destinations exclude the immediate Northshire hub area. |
| Collect recognizable MMO equipment | Rune identity, grade and random quality | Source appearance/name and thematic set identify an item. Stars and random quality/stat rolls determine its power. Duplicate appearances can roll Rare/Epic/Legendary independently. No equipment level requirements. |
| Farm a chosen build | Rune sets and dungeon-specific drop pools | Tier 0/0.5 through Tier 6 appearance sets map to combat effects such as Revenge/Despair across cloth/leather/mail/plate. Early/late floor appearance families may share an effect while remaining distinct source sets. |
| Source-appropriate rewards | Scenario farming and Giant/Dragon/Necropolis progression | Open-world and dungeon items follow source drop provenance; curated dungeon/raid families unlock by activity/floor. Attractive raid art can occur on 3–4★ items; original MMO item level is provenance only. |
| Keep authored material detail | Distinct element identity without flattening art | Import each appearance only once; recolor existing and new gear LIVE using the MSUI color theory None approach: shift dominant material colors, preserving metal, trim, secondary colors, shading and alpha. |
| Complete equipment library | Long-term rune collection | Inventory every eligible Vanilla armor/weapon through level 60 and TBC dungeon/heroic/raid armor/weapon; import supported appearances through the existing pipeline; produce a coverage ledger for every source item. |
| High-fidelity combat | Readable, layered skill effects | Preserve source meshes/particles/ribbons, use viewer-facing effect planes, and improve release/impact timing and effect detail with actual capture review. |

The user's screenshot is the primary hub layout reference. System references: [Magic Shop](https://summonerswar.fandom.com/wiki/Magic_Shop), [official rune/event descriptions](https://summonerswar.com/en/skyarena/news?r=p1). These are inspiration; balance numbers and armor-family assignments are authored for this game.

## Working orders

- [x] WO-01: Audit game systems, local Vanilla/TBC clients, MMO source records and MSUI import/recolor code. Record exact sources and coverage counts. Use only read-only access to CMaNGOS and MSUI; do not modify external projects/services/databases.
- [x] WO-02: Author the appearance → source tier → armor class → rune effect → activity/floor intent map. Keep Wrath (T2) and Onslaught (T6) correctly named, while allowing independently rolled duplicate pieces.
- [x] WO-03: Replace hub top-bar clutter with compact edge resources and a bottom dock; keep other views usable and world services clickable.
- [x] WO-04: Import/place a suitable merchant object, connect its service, implement hourly rotating stock and persistent single-stock purchases, and retain daily/weekly markets.
- [x] WO-05: Add threshold-based summon lightning and verify low/high-grade scroll results without changing RNG or rewards.
- [x] WO-06: Move scenario anchors and wave routes out of the hub exclusion area; verify all campaign positions and live transitions.
- [x] WO-07: Prepare a complete source equipment catalogue and import Vanilla ≤60 and TBC dungeon/heroic/raid appearance assets. Track missing/unusable sources explicitly, never silently substitute or mark incomplete assets as imported.
- [x] WO-08: Implement source set identity, rune-effect assignments, independent stars/quality rolls, and source/activity/floor drop pools. Keep existing saves valid and gear free of level gates.
- [x] WO-09: Port selective primary-color recoloring into the live renderer; original source assets are imported once, without baked element copies; compare representative cloth, leather, mail, plate and weapons visually.
- [x] WO-10: Improve spell detail and presentation; validate representative projectiles, ground effects, auras, melee strikes and boss effects.
- [x] WO-11: Run meaningful core/import/content checks, build Debug/Release, and exercise the final UI/game on isolated QA profiles. Verify hourly rollover, purchase persistence, summon thresholds, source loot, duplicate quality rolls, hub exclusion and visual readability.
- [x] WO-12: Record final source coverage, test results, captures, artifact paths and any remaining concrete limitations. Close only agent-owned QA instances.

## Evidence and decisions

All twelve orders are complete within the included source catalogue. The four unusable original appearance records and one icon fallback are explicitly documented, rather than represented as successful imports.

WO-01/02/07/08: 11,420 source pieces, 107 mapped tier sets, source ledger, coverage audit, quality/set/acquisition tests and source-equipped renders.

WO-03/04/05/06/09/10: final hub/market captures, persistent purchase, five lightning threshold cases, actual three-wave travel, forty live-palette renders and 571 corrected-scene spell checks.

WO-11/12: 281 tests passed, Debug/Release built, 58 packs validated, twenty final menus captured, steady combat measured at 60 FPS, and all agent-owned QA instances closed. Full paths and evidence are in the verification report.

The earlier combat request is also carried through: MSUI 1.12 night lighting, moving wave blends, enlarged icons, corrected elemental scroll ink, button-origin drag scrolling, earned Aether rewards, and viewer-facing spell detail. These are verified alongside the hub and equipment orders.

## Follow-up working orders

- [x] WO-13: Scenario completion rewards, summoner levels/milestones, gear packs, unlimited basic supply options, and rotating shop equipment; see [reward verification](SUMMONER-REWARDS-2026-09-06.md).
- [x] WO-14: Port the MSUIClient login camera, lighting, animation and artwork with one Play button; verify and install on Pixel 8. See [login verification](LOGIN-MSUI-PARITY-2026-09-06.md).
