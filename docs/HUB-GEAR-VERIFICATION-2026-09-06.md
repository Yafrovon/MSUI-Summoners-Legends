# Hub, equipment and combat verification — 6 September 2026

Implemented and verified in the local SuperUI-War game. The [working orders](HUB-GEAR-WORKING-ORDERS-2026-09-06.md) and [107-set intent map](EQUIPMENT-RUNE-INTENT-MAP.md) record the requested systems and their Summoners War equivalents.

## Result

- Northshire remains the home hub, with compact edge resources, five bottom actions, a selected-unit card and a clickable imported merchant awning. A bounded roaming roster keeps large collections from crowding the hub; every owned summon remains available in the collection.
- The world merchant has eight hourly offers, separate from daily and weekly shops. Stock is deterministic within the hour and stays unchanged when progression unlocks more patterns. Purchases persist, sold stock cannot be bought twice, locked source patterns remain gated, and stale/backdated requests are rejected. Gold and the rarer Aether Shards are earned in play; campaign/activity victories and world-boss rewards award shards for the limited shop.
- Summon lightning occurs for natural 4★+ on all scrolls and natural 3★+ on Recruitment scrolls. The jagged, forked flash is a presentation effect; the summon result is committed normally.
- Intro scenarios now load the forest outside Northshire. The scene pack covers the arena approaches, and waves travel to distinct positions while retaining the fade/blend. Campaign progress and reward identities remain valid.
- Gear power uses stars, quality, upgrades and rolled stats. Duplicate source appearances can roll different quality. Source item level is retained only for provenance and drop-curve authoring. Wrath is T2 and Onslaught is T6; both have Revenge-style set effects.
- Existing and new gear recolor LIVE from original textures. The dominant hue family shifts while neutral metal, secondary hues, shading and alpha remain. No elemental equipment textures are baked. Shared appearance identities reference the same imported assets.
- Combat retains the existing button style, enlarged item/status icons, corrected Fire/Water/Earth scroll colors, drag scrolling from controls inside Summonhenge, viewer-facing spell presentation, source mesh/particle/ribbon detail, smoother release/return motion and health feedback. The lighting uses MSUIClient’s 1.12 ambient/diffuse and directional-intensity behavior, including readable night lighting.

## Source equipment coverage

| Included content | Count |
| --- | ---: |
| Vanilla armor and weapons through level 60 | 9,218 |
| TBC dungeon, heroic and raid armor/weapons | 2,202 |
| Existing game items retained | 78 |
| Total item definitions with compiled appearances and icons | 11,498 |
| Appearance groups | 9,749 |
| Additional identities sharing those appearance references | 1,749 |
| Tier 0 / 0.5 through Tier 6 set assignments | 107 |
| Missing included appearances / baked element layers | 0 / 0 |

The [coverage result](../_work/sources/equipment-coverage-verified.json) checks every included definition against its compiled display, natural body layers, visible models, aliases and icon. The [source ledger](../_work/sources/equipment-source-ledger.json) records preparation or an explicit exclusion reason for each examined source row. Internal GM/test items, noncombat equipment and content outside the requested scope are excluded by the catalogue policy.

Four original appearance records are unusable and deliberately excluded: 3522 Black Night Elf Breastplate, 3526 Black Night Elf Gloves and 3527 White Night Elf Breastplate reference absent body textures; 3579 Ornate Copper Shoulders has neither models nor body layers. Primitive Robe 6128 has one explicit icon fallback (missing INV_Robe_02 → INV_Chest_Cloth_21); its equipment appearance is preserved. See [source exceptions](../content/planning/equipment-source-exclusions.json).

The importer follows MSUI’s source component-slot rules, gender fallback and compatible helm variants; absent optional source components are recorded in the import log. It does not manufacture missing original models. Imported source identities retain their Vanilla/TBC era even though the shared runtime gear pack keeps its existing `vanilla-gear` name for compatibility.

Acquisition uses source creature/chest loot, nested reference loot, heroic variants and tier tokens. Floor bands are normalized to ten progression steps: the current five-floor raid maps with `ceil(floor × 10 / 5)`, so the 8–10 late band is reachable on raid floors 4–5. Fifty-seven higher-level Kalimdor pieces lack a matching authored campaign chapter and are routed to existing level-appropriate activities while retaining their original source provenance.

## Verification

| Check | Result |
| --- | --- |
| Automated tests | 281 passed: 227 Game.Core, 23 WowFormats, 31 PackBuilder |
| Final core retest after hourly-stock stabilization | 227 passed |
| Godot Debug and Release builds | Both succeeded; zero warnings/errors |
| PackDoctor integrity | 58 packs verified; zero failed |
| Source equipment coverage | All 11,498 included items passed |
| Content contract | 28 families, 24 chapters, 13 activities, 90 dungeon floors |
| Schema / asset coverage | 27 content schema files validated; asset coverage passed |
| Standard alpha / mode / pacing / inventory audits | Passed through `tools/build-alpha.ps1 -SkipAssets` |
| Rendered spell audit | 571/571 passed in the corrected forest scene; release and side captures recorded |
| Source gear renders | 40 combinations: four armor classes × T2/T6 × five elements, including compatible TBC weapons |
| Summon threshold renders | Five cases passed: Recruitment 2/3★, Mystical 3/4★, Legendary 5★ |
| Menus | All 20 captured again on the final build |
| Status readability | Ten populated combat panels; no overlap |
| Wave traversal | Actual three-wave victory; consecutive destinations moved approximately 54 and 42 yards |
| Drag scrolling | Summonhenge scroll moved 0 → 307 when dragging from a contained button, without activating it |
| Save behavior | Actual gear purchase persisted across QA process restart; actual natural 4★ summon persisted |

At 1920×1080 on the RTX A2000 laptop GPU, the final 180-frame hub sample averaged 16.657 ms (60 FPS). The final 180-frame populated forest sample averaged 16.639 ms, p95 16.914 ms, worst 17.238 ms (60 FPS, 1,179 draw calls). These are local steady-scene measurements, not a performance guarantee for every device or effect. The full spell audit performs PNG readback/compression during playback, so its capture-heavy timings are not used as a gameplay FPS benchmark. Cold startup with the complete library took roughly two minutes on the final launch.

Raw evidence is under [`_work/live-qa/hub-gear-20260906`](../_work/live-qa/hub-gear-20260906). Use `control-110755473/spells-7/audit.json` for the corrected full forest spell run, `control-104204900/source-gear-audit-16/audit.json` for source gear, and `control-114924958/0009.json` for final steady combat metrics. Earlier preview captures that used the wrong terrain slice were superseded by the corrected run. One final QA pointer attempt used physical instead of logical coordinates and was rejected by the adapter; the subsequent logical-coordinate merchant click succeeded.

## Reviewed captures

| Hub and market | Combat and equipment |
| --- | --- |
| [Day hub](qa/hub-gear-2026-09-06/hub-day.png) | [Crowded combat status](qa/hub-gear-2026-09-06/combat-status.png) |
| [Midnight hub](qa/hub-gear-2026-09-06/hub-night.png) | [Water spell](qa/hub-gear-2026-09-06/water-spell.png) |
| [Hourly merchant](qa/hub-gear-2026-09-06/hourly-shop.png) | [Rare-summon lightning](qa/hub-gear-2026-09-06/summon-lightning.png) |
| [T6 plate, Water](qa/hub-gear-2026-09-06/plate-t6-water.png) | [Same source plate, Fire](qa/hub-gear-2026-09-06/plate-t6-fire.png) |

## Sources, artifacts and reproduction

MSUIClient’s `WorldAtmosphere.cs` and MangosSuperUI’s `PaletteSwapService.cs` / `LegacyArmorImporter.cs` supplied the lighting, selective palette and import behavior references. Vanilla client archives came from `C:/WoW Vanilla/Data`; TBC archives and source queries were copied read-only using the existing MSUI SSH connection to `wowvmangos@192.168.0.2`. The official CMaNGOS Classic DB snapshot distinguishes original Vanilla records from server-custom content. No external source project, server process or live database was changed. All game interactions used isolated local QA profiles; normal player saves were preserved.

- [Debug game DLL](../godot/.godot/mono/temp/bin/Debug/ScrollsAndSlots.M0.dll)
- [Release game DLL](../godot/.godot/mono/temp/bin/Release/ScrollsAndSlots.M0.dll)
- Gear pack: `sha256:6f54a308b8caec2d6cab96209c15b8ac4455e27bcbfd38c246aff4130ddbdd2f` (24,430 assets).
- Icon pack: `sha256:a13527940e118549e2350a482d94c2050bdc9a43c4ae60f42b3d408f22347a15` (12,258 assets).
- Forest pack: `sha256:9b9be43bfe730ad1e1ba2218cc4fc67260e552bbf7d8907912b0c58a66fd55a1` (227 assets).

Run `tools/build-alpha.ps1 -SkipAssets` for the standard build and verification sequence, and `python scripts/audit-source-equipment.py` for the exhaustive included-item coverage check. Asset builds accept `-ClientData 'C:/WoW Vanilla/Data' -TbcClientData '_work/sources/tbc-client'`; the gear/icon importer selects the correct source-era archive and DBC layout automatically. `-Reauthor` preserves the source catalogue, hub merchant and campaign-boundary authoring steps.
