# Battle and economy polish — September 6, 2026

This pass addresses stationary campaign waves, overly dark nights, abrupt combat animation, small icons, mismatched elemental scroll colors, difficult Summonhenge scrolling, and earned-currency weekly shops.

## Changes

- Campaign waves relocate to distinct nearby arenas. Survivors run forward, the camera travels with them, the existing fade covers relocation, and the party runs into the next formation. Activity encounters retain their authored rooms.
- Lighting follows MSUIClient's `Parity112`: never-setting directional light, hourly `World/dnc.db` maximum day/night intensity, unmodified zone colors, quadratic model lighting, and 0.25 character fill. Terrain retains zone ambient without the former hemisphere reduction.
- Animation blends from the outgoing pose, health/attack bars interpolate, camera presets glide, 4× MSAA smooths geometry, soft contact shadows ground units, and small enemies receive bounded enlargement. Battle entry preloads relevant spell models/textures. Existing red buttons remain.
- M2 billboard planes include the source-to-Godot orientation correction. Hand effects follow sockets while facing the viewer. Impact effects face the viewing side; ground effects remain grounded.
- Shops use 72-pixel artwork, Summonhenge 60-pixel icons, equipped slots 44-pixel icons, and statuses 34-pixel icons inside 40-pixel frames. Gear details use 80-pixel artwork.
- Scroll containers support dragging from child buttons with a movement threshold and momentum. A drag suppresses activation. Summonhenge preserves position after selection. Fire is red, Water blue, and Earth gold.
- Aether Shards are earned through successful battle settlement and world-boss rewards. Campaign grants 1/2/3 on Normal/Hard/Heroic; ordinary activities grant 2 + floor/3, arena 3, raids 8 + 2×tier, and world boss 10 + 5×rank-index. Repeated cleared Trial floors grant no shards when they grant no other rewards.
- Weekly Curios sell elemental scrolls, Mystical bundles, Legendary and Light & Dark scrolls, and a Training Tome for shards, plus a gold bundle. Weekly stock resets Monday 00:00 UTC. Daily/weekly purchase ledgers are separate and reject stale/backdated purchases. Purchases and rewards retain atomic persistence. The Gold Merchant remains accessible.

## References inspected

- Local MSUIClient: `World/WorldAtmosphere.cs`, `DayNightCycle.cs`, `ExteriorLighting.cs`, and `World/Units/CreatureRenderer.cs`, under `C:/Users/nico/source/repos/MSUIClient/MSUIClient`. No client source/runtime changed.
- [Summoners War battle interface](https://www.sw-database.com/post/how-to-play-summoners-war) and [combat screenshots](https://summonerswar.jeuxonline.info/article/13700/guide-debutant-partie-1) informed readable silhouettes, larger status icons, uncluttered framing and clear impacts.

## Verification record

All launches use isolated profiles under `_work/live-qa/polish-20260906`. Normal player profiles and unrelated processes were preserved. The Windows computer-use/image-reader helpers failed during sandbox ACL initialization; the existing opt-in Godot QA adapter supplied actual viewport mouse input and rendered captures.

| Check | Result |
| --- | --- |
| Solution tests | 269 passed: 216 core, 31 pack builder, 22 asset formats. |
| Final Godot builds | Debug and Release succeeded, zero warnings/errors. |
| Content/build checks | Doctor self-test, 58 packs, content contracts, 27 schemas, coverage, alpha and pacing checks passed. Mode audit: 300 combinations / 11,000 battles, no uncleared combinations. |
| Inventory scale | 2,003 summons and 10,000 gear items saved/read successfully. The build script's final inventory fixture initially failed because it discarded equipped starter items. The fixture now preserves those items; its rebuilt audit passed separately. The earlier failed log is retained. |
| Spell catalogue | 560 summon variants + 11 boss spells: all 571 passed. Checks cover animation availability, visible effects, release/side captures, return position/facing, and held-weapon restoration. |
| Normal speed | Water Mage and Light Priest representative casts passed at 1×. Fire/Water casters, late Rogue/Warlock effects and boss captures were also visually reviewed. |
| Status layout | Ten-unit crowded status test passed with no overlapping label bounds. |
| Midnight campaign | All three waves used distinct positions; departure, fade, arrival and camera travel were captured. Victory awarded 120 gold, gear and one shard. |
| Summonhenge | Actual mouse drag starting over a Fire pool button scrolled 0 → 332 without activating it. Selecting Earth preserved 332. |
| Purchases | Gold Merchant deducted 1,000 gold and added one Recruitment Scroll. Weekly Legendary purchase deducted 150 shards, added one scroll and disabled the sold-out offer. Both survived restart. |
| Final combat | Actual manual skill/target input recorded a command; 1× auto battle completed all three waves and won. |
| Final 1080p timing | Three 600-frame samples averaged 17.023, 16.990 and 16.740 ms. Their p95 values were 17.044, 17.002 and 16.962 ms. Isolated maxima were 145.279, 116.687 and 103.747 ms; this is not a hitch-free claim. |
| Final runtime log | No error/failure entries in the final restarted session. |

### Evidence

- [Machine-readable results](presentation-polish-evidence.json)
- [Midnight wave progression](../_work/live-qa/polish-20260906/night-wave-sheet.jpg)
- [Weekly shop after restart](../_work/live-qa/polish-20260906/control-231841790/0005.png)
- [Larger gear artwork](../_work/live-qa/polish-20260906/night-restart-231043/0004.png)
- [Representative spell captures](../_work/live-qa/polish-20260906/final-spell-sheet.jpg)
- [Full spell audit](../_work/live-qa/polish-20260906/control-225753922/spells-8/audit.json)
- [Final combat timing and manual input](../_work/live-qa/polish-20260906/control-231841790/final-combat-verification.json)

The tested artifacts are `godot/.godot/mono/temp/bin/Debug/ScrollsAndSlots.M0.dll` and the matching `Release` DLL. Their exact hashes are recorded in the evidence JSON. The port follows the inspected MSUIClient lighting laws; the Godot sky/effects remain adaptations. Screenshot review is representative; automated catalogue coverage does not establish that every effect has identical subjective polish to Summoners War.
