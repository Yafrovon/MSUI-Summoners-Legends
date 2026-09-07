# Alpha implementation status

**2026-09-05: SuperUI Summoner's Legends alpha candidate built; live QA partially completed.**

The gameplay systems in [ALPHA-SPEC](ALPHA-SPEC.md) are implemented and connected to the desktop UI with limited content. This is not a claim that the running game has passed visual/network/performance acceptance. Local Godot QA instances have been launched with isolated starter/endgame profiles under `_work/live-qa`. Startup, Play, home switching, campaign entry, a manual attack, saved encounter resume and the icon skill inspector have live evidence. See [LIVE-QA-2026-09-05](LIVE-QA-2026-09-05.md) for precise boundaries and the successful restart verification in the fresh task.

## Verification

| Check | Result |
| --- | --- |
| Solution tests | **249 passed**: 199 Game.Core, 31 PackBuilder, 19 WowFormats; none skipped |
| Godot Debug and Release builds | **0 warnings, 0 errors** |
| PackDoctor self-tests | Passed, including data-only packs and integrity rejection cases |
| Local asset pack validation | **54 packs passed, 0 failed** |
| Content/asset cross-check | 46 required model IDs, 560 icon recipes, 78 source spell IDs, all region/gear/refuge bindings present |
| JSON contracts | 28 exported schemas; 26 current gameplay JSON files validated |
| Complete mode audit | **11,000 battles**, 300 distinct dungeon/essence/arena/tower floor-difficulty combinations; every combination had at least one tested clear |
| Raid audit | 400 battles across five tiers and four party configurations; both wins and losses |
| Portable authoring | Full regeneration succeeds; immediate repeat changes **zero JSON files** |
| QA fixture validation | Starter/endgame fixtures validated in memory; isolated QA files subsequently generated for live testing |

Latest battle-presentation build hashes and verification: [spell-build-evidence.json](spell-build-evidence.json). Earlier mode/balance audit: [alpha-build-evidence.json](alpha-build-evidence.json).

Gameplay content fingerprint: `3536028811edba135494fe50e86484c47a74163352eb5a70918b33abdc9a554a`.

The complete mode audit uses the September 2026 rotation and five seeds per eligible party/floor. Seven parties have fixed Rare six-star +12 gear; one uses legal selected Legendary rolls and Onslaught/Reprisal. The duplicate-member party is excluded where duplicates are prohibited. A clear establishes a viable tested combination, not universal team viability or a guaranteed farming success rate.

All 560 catalogue skills and 11 boss actions now have recorded presentation coverage; see [SPELL-ANIMATION-AUDIT](SPELL-ANIMATION-AUDIT.md) for source gestures, elemental effects, equipped casting and movement/return verification.

## Implemented scope

- 20 initial race/sex/class player families, 100 player members, eight creature families, 140 members total; invented awakening names and 560 per-skill presentation records.
- Individual summons, active/storage/shrine holding, appearance selection, saved ordered teams and exclusive equipment ownership.
- Random, pity, guaranteed, selective and exclusive summoning; fusion/pieces; feeding/tomes, awakening and six-star/level-60 development.
- Shared manual/auto combat, scoped leaders/passives, effects, multi-hit behaviors, boss scripts, replayable auto priorities and real repeat battles.
- Seventy-eight item definitions, including all eight body slots for each armor class; extensible farmable loot tables, seventeen gear slots, 21 sets, random milestone substats, innates, gems/grinds, proficiency, visible worn items, search/filter/compare/suggestions/bulk services and buyback.
- Twenty-four campaign chapters and 343 stages in three difficulties, a full Eastern Kingdoms route, both starting homes, progressive slots and source-derived 3D locations.
- Three gear dungeons, six essence halls, five raid tiers with finite helpers, private co-op transport/contracts, NPC arena, 100 Normal + 100 Hard Trial floors and a 20-summon world boss expedition.
- Persistent shops, crafting, five account upgrade tracks, milestones, atomic profiles, migrations, backup recovery and bounded diagnostics.
- Actual FrameXML-associated textures, 16 character identities, natural appearance layers, owned armor/attachments, 3D summon/home/battle flows, source spell visuals and audio.
- Direct 3D unit targeting, elemental arrows, a closer formation, three saved camera views, mirrored handedness, compact battle controls without top navigation, and distinct skill artwork within every character.
- Exterior Light DBC color/time/zone blending, source-style directional shading and fog, plus scene-only bloom adapted from MSUIClient. Sky/cloud and FX rendering remain adaptations rather than complete renderer parity.
- A portable authoring/build pipeline and a separate owner-operated QA fixture generator.

See [SYSTEMS-MAP](SYSTEMS-MAP.md) for UI/code/data connections and [CONTENT-AUTHORING](CONTENT-AUTHORING.md) for the tuning directory.

## Balance and performance evidence

The raid's unprepared test party loses all 100 attempts. The developing party clears R1 18/20 and higher tiers 0/20. The developed player with fixed helpers and the three-developed-party configuration each clear every tier 20/20. Helpers remain finite: they do not carry the unprepared or developing player through the upper tiers. These results include the completed cloth/leather/mail/plate catalogue; older partial-armor audit results are superseded.

The first-five-max-unit pacing model gives **85.1 farming hours**, or **77.2 optimistic hours with surplus-gold feeding**. It assumes unlocked farming candidates and endpoint strength per level band; real progression, equipment acquisition and human playtime remain unmeasured.

A synthetic 2,003-summon / 10,000-item profile validated in 9.4 ms, searched in 3.2 ms, serialized in 77.8 ms, deserialized in 283.5 ms and produced ten head-slot suggestions in 87.6 ms in one local run. These are isolated core measurements, not renderer FPS evidence.

Reference hardware recorded read-only: Intel i7-12800H, NVIDIA RTX A2000 8GB Laptop GPU plus Intel Iris Xe, approximately 48 GiB installed memory (47.7 GiB reported). A sampled 1920x1080 battle with source lighting and bloom reached about 60 fps (180 frames, average 16.57 ms, p95 16.88 ms, worst 33.52 ms). This is one scene, not broad performance or endurance acceptance.

## Artifacts

- Godot assemblies: `godot/.godot/mono/temp/bin/Debug/ScrollsAndSlots.M0.dll` and `godot/.godot/mono/temp/bin/Release/ScrollsAndSlots.M0.dll`.
- External client-derived packs: `_work/packs`.
- Build, pack, simulation and hardware evidence: `_work/alpha-build-logs`.
- Isolated QA fixture generator: built Game.Sim, `--write-owner-qa`; generated profiles remain under ignored `_work/live-qa`.
- Source rules and recipes: `content`; no client artwork is required in the source distribution.

## Remaining acceptance and known limits

[ALPHA-OWNER-ACCEPTANCE](ALPHA-OWNER-ACCEPTANCE.md) is the runtime gate. The project explicitly permits agent-operated local QA with isolated profiles. Interactive visual, network and performance results must still be recorded; the prior runtime-permission blockage is resolved.

Known presentation limits: source FX use a reduced track/particle adaptation without complete ribbon, skeletal and UV animation fidelity; helmet handling hides hair generically; non-player creature rigs cannot display player armor atlases, though supported hand sockets can carry equipment; environments are authored slices with limited content and rendering fidelity. These do not remove the gear or combat rules, but require visual judgment in the alpha.

Private co-op has deterministic protocol/validation tests, but no two- or three-client socket session has been run here. Fresh-start playthrough, long-session UI responsiveness, interrupted-save recovery and measured progression remain unverified. Clean restart/resume of an active encounter has passed.

The remaining 60 planned player families, broader regional encounter variety and more boss lineups are content expansion. Narrative quests and the explicitly deferred systems remain outside this alpha. No claim of a polished or runtime-accepted v1.0 is made.
