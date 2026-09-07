> Historical record. The current approved requirements are in [ALPHA-SPEC](ALPHA-SPEC.md); current implementation and verification are in [IMPLEMENTATION-STATUS](IMPLEMENTATION-STATUS.md). Earlier progress counts and pending-work statements below are superseded.

# Alpha implementation checkpoint

This checkpoint supersedes older partial counts in IMPLEMENTATION-STATUS.md and ALPHA-BUILD-JOURNAL.md. The complete alpha is still in progress. No game, server, network listener, or live profile has been launched or modified by the agent. Only source edits, local asset compilation, builds, and isolated tests have run.

## Verified at this checkpoint

- Full solution: 196 tests pass (147 Game.Core, 31 PackBuilder, 18 WowFormats).
- Godot Debug assembly builds with zero warnings and zero errors.
- Full campaign: 24 enabled chapters, 367 stages, Normal/Hard/Heroic; 23 Eastern Kingdoms chapters plus Valley of Trials. All regional packs are compiled; stage coordinates come from pack arena surveys. Both starting refuges are free and support travel.
- Thirty dungeon floors use four archived encounter waves and source stat anchors. Giant hit-count retaliation, Dragon tower retaliation/rage, and Necro barriers/capture/rescue/drain/revival are implemented and tested. Some mechanic constants remain explicitly provisional in dungeon-encounters.json.
- Private co-op: three finite parties; selected party snapshots; authenticated LAN transport source; host-authoritative ordered commands; deterministic client replay; independent rewards; disconnect recovery with fixed partner stats. Transport has not been exercised over live sockets. Round IDs now reject commands from previous raids; JSON rejects duplicate properties. Six existing co-op tests exercise in-memory replay and framing.
- Broad-roster world boss: up to twenty distinct owned summons, including storage, minimum level 15; manual selection and suggestions; saved entry seed; deterministic contribution report; ranked rewards; personal best; single settlement and recovery. Scoring is an explicitly provisional project model, not a claimed export of SW's unpublished formula. Its current presentation is a contribution sequence, not an imported boss cinematic.
- Account services: five permanent refuge stat upgrades; milestone claims; deterministic daily vendor rotation; stock/currency checks; stale/backdated purchase rejection. Combat bonuses propagate into private party snapshots. Vendor consumables use the actual training-tome and grindstone IDs.
- Special summons: saved ten-draw divination choice with one claim; weekly exclusive 8/5/3 grade roster, three alternatives; ordinary mystical rates and shared hard pity for exclusive. Divination rates/policy are a project adaptation. Vendors/milestones supply their materials.
- Weapon, shield, and dual-wield proficiencies are editable in gear-systems.json. Two project off-hand focuses reuse verified vanilla wand appearances. Older unrestricted equipment is returned to the backpack by an explicit equipment-revision migration.
- Gear manager displays 64 rows per page. Suggestions use small copied loadouts and score the whole selected party, including party sets and leader bonuses; they do not equip anything.
- 560 presentation recipes now have distinct deterministic family palettes and 1,680 cast/travel/impact emitter recipes. Runtime impact particles apply birth/mid/end color ramps. Original client spell meshes, particles, and sounds are still pending; the current effects use generated particles/projectiles.
- Revised icon pack: 560 assets, SHA256 3a8d9e7a6c8325d95909391a31a601c58a137dfccba942969756a3b105fdc022.
- Revised gear pack: 221 assets, SHA256 dc463d3d08e947946ef1b7547c195131e31634d33e243174a77d4c54c85db475.

## New authoring and implementation files

- WorldBoss.cs, AccountServices.cs, SelectionSummoning.cs and matching content/rules JSON files.
- GameApp.WorldBoss.cs, GameApp.AccountServices.cs, GameApp.SpecialSummons.cs.
- AccountAndWorldBossTests.cs (five tests), SelectionSummoningTests.cs (three tests).
- scripts/author-account-services.py, author-equipment-proficiencies.py, author-spell-diversity.py.
- CooperativeRaids.cs, CoopFraming.cs, Networking/PrivateRaidTransport.cs, GameApp.Cooperative.cs from the preceding checkpoint.

## Remaining substantial work

- Original spell visual model/particle/sound compilation and runtime use; spell-ID and client emitter bindings; owner visual verification.
- Activity-specific 3D regions/interiors, real boss appearances, summoning ritual presentation and visible refuge upgrades.
- Raid phase mechanics, authored helper gear and tuning; arena defense profiles/gear and weekly rollover behavior; tower encounter variety.
- Verify every spell/leader and map a source multihit staple such as Lapis for Necro. Current new-family fourth skills and mixed-grade leaders need balance review.
- Measure and tune the first five six-star max-level progression path against the 80–120-hour target. Economy values are still provisional.
- Source asset coverage for creature gear/helmet masks; appearance selection; remaining inventory performance checks.
- Bounded diagnostic storage, save recovery UI, content/migration edge cases, long-profile checks.
- Update main status/spec/ledger/presentation docs and all schemas; consolidate authoring scripts so regenerated data retains later changes and does not depend on ignored snapshots.
- Final build/test pass and an owner-operated runtime checklist. A successful build or isolated test does not establish visual or live-network correctness.
