> Historical record. The current approved requirements are in [ALPHA-SPEC](ALPHA-SPEC.md); current implementation and verification are in [IMPLEMENTATION-STATUS](IMPLEMENTATION-STATUS.md). Earlier progress counts and pending-work statements below are superseded.

# Ongoing alpha build checkpoint — 2026-09-04

The user's instruction is to complete the whole alpha without another partial final.
Continue implementation; this checkpoint is not a stopping point. No subagents are
authorized. Owner-only runtime control applies: build/test assets and source, but
never launch/control/install the game/server or modify a live save.

## Latest completed changes

- Core: GearSystems, SummonTraining, Activities, Encounters and BattleSession.Gear.
  Gear sets, refine, feed/skillups/awakening/fusion/pieces and saved manual/auto
  encounters now have Godot UI paths. Existing scenario FightStage uses Encounters.
- GearMigration converts old Defense-main offhands into Attack-main while preserving
  rolls/ownership. Malformed migration input rejected; stale-content encounters cancel.
- SourceRosterTests verify the approved 20 player families, all race/sex identities,
  three starters, exact Belladeon/Shannon/Bernard first-awakening six-star stat
  endpoints mapped to level60, awakening effects and enabled summon pools.
- Source retrieval: scripts/archive-staple-references.py, local hashed records under
  content/references/swarfarm/2026-09-04/staples. Retrieval cache is idempotent.
- scripts/author-alpha-roster.py creates 19 player families in addition to legacy
  Human male Fighter. 28 total families / 140 members / 560 skills and recipes.
  It is deterministic/idempotent. Human male's old kit still needs source audit.
  Five source kit templates: Shannon, Belladeon, Bernard, Konamiya, Sigmarus.
  Fourth racial skills and other-element slot3 riders are deliberate project tuning.
  Lapis archived but not implemented. Source mappings in planning/semantic-kit-map.json.
- MaxLevelStats/AwakenedMaxLevelStats endpoints prevent new families overshooting
  source six-star stats; legacy families retain old growth. Grade/EXP pacing still
  needs calibration. Damage expressions now support speed and target-max-HP terms.
- scripts/author-alpha-summoning.py enables nine pools and three role starters.
  LD corrected to93.65/6/.35. All-attribute uses separate grade/element bands.
  Source: https://elliabot.neocities.org/game_mechanics/summoning/ . Pity is project
  policy, not attributed to SW. Selective and exclusive summons still absent.
- Shrine scrolls all pools and shows odds/pity. Encounter result error handling no
  longer recurses indefinitely. Actual tactical UI currently hides the 3D world.
- VanillaCharacterPackCompiler now supports all races/sexes via immutable
  VanillaPlayerAppearance. CLI vanilla-character --race 'Night Elf' --sex Female
  --client-data <Data> --output <pack>. --preview-armor optional; default base body.
  Tauren optional missing facial/scalp decals are logged; required textures remain
  strict. Hair texture read only when model has type6. Extra skin uses type8.
- VanillaGearPackCompiler CLI vanilla-gear builds all44 item records, transparent
  male/female body layers, helmets16variants, shoulders/weapons/shields and cloaks.
  Tabards were missing visuals: bound to actual6255Stormwind and3865Crusader.
  Layer alpha compositor fixed; female textures useF beforeU.
- PackGear applies exclusive owned GearVisualIds to the natural atlas, default
  neutral vest/pants where armor absent, exact per-race cape material slots,
  equipment geosets, animated Attachment_* nodes and bounded128-atlas cache.
  PackCharacter.Instantiate takes optional gear/definitionIDs. WorldStage roster
  identity comparison includes gear so changing equipment rebuilds the appearance.
  All16 model packs and219-asset gear pack build; runtime visual QA not performed.

## Current verification

Full solution167passed: Core118 / PackBuilder31 / WowFormats18. Godot Debug clean.
Icon pack560assets: sha256:fef708eaf5dfc712db3178cd0e80cf97e3629921cf14d2405bf30fce6679c86b.
Gear219assets: sha256:b36e29e97447709bcca99698b71fe9244eb5ee3666a89d9bf98faf566788dfa5.
The last character rebuild includes capeTextureSlots metadata; inspect build logs
and running tool session before continuing if this file is read immediately.

## Immediate continuation priorities

1. Finish/check current16-character rebuild. Update reference ledger with new
   first-awakening snapshots and exact-vs-adapted mechanics; schemas need new fields.
2. Replace hidden-world tactical UI with actual 3D live battle snapshots and event
   playback. Old WorldStage.BeginBattle consumes a whole precomputed BattleResult;
   use a new incremental session/snapshot interface, including activity enemy models.
   BattleSession currently exposes views but not templates; add a safe template view.
   Commands must remain saved before presentation; don't replay/reward twice.
3. Spell visual importer and recipe application, melee approach/return, ranged
   travel, healing/revive/death and sound. Existing PlayEvent treats every event as
   damage and misses support. Do not claim emitter recipes are already applied.
4. Whole EK scenario graph, variable stage layouts/progressive17slots, Heroic,
   both freely accessible homes, actual region slices and walking/placement.
   Current zones contain50planned entries but only18-stage Northshire enabled.
5. Boss contracts: Giant7-hit counter, Dragon immunity/rage, Necro hit shield/soul
   capture, raid phases/party scopes and45% tick policy. Current benchmark boss
   stats are loaded but boss skills remain regular-family kits. Helper raid scale120
   prevents weakcarry; prove a legitimate geared team can win, tune accordingly.
6. Private co-op room/state protocol and owner-operated testing UI; broad-roster20
   world-boss score/reward system; arena defense/weekly-claim rollover edge case.
7. Economy/account improvements/rotatingmerchant/milestones, selective summoning,
   additional fusion recipes and crafting, tuning/diagnostics/recovery/performance.

## Known edge cases to resolve

- Offhand proficiency: CanWear currently only armor hierarchy; shields/weapons
  still need class restrictions and enough compatible patterns.
- Ornate Copper Shoulders display3747 has no geometry/layers; decide a sourced
  replacement appearance. Helm hair hiding is broad; apply HelmetGeosetVisData
  masks, verify socket orientation and skin/cloth rendering in owner runtime QA.
- Creature equipment: gear stats work but PackGear currently applies only player
  rigs with race/sex metadata; humanoid creature rigs and model compatibility need
  explicit rules. The skin/hair appearance contract isn't fully exposed to players.
- Gear suggestions validate/copy per candidate and UI can spawn10krows: optimize
  inventory caches, virtualize/paginate and include team-set value in comparisons.
- Arena week tracking can blend weeks unless the previous reward is claimed first.
- Current WorldBossRosterLimit20 is unused; ordinary team fight is insufficient.
- LastEncounter stores the full event log (up to10000turns); bounded diagnostics
  and long-profile performance remain work.
- Classic CombatMath crush remains enabled although SW removed crushing in2023;
  pick/document selected baseline or set chance0 in alpha rules. Violent chain
  multiplier .55 and Destroy caps are project policies until source verified.
- Source skill first-slot growth and source anchors tested; full simultaneous
  effect timing and elemental rider skillup consistency still need validation.

## Tool/workspace notes

Windows sandbox reads/edits often ACL-fail; require_escalated shell calls have been
approved for scoped source/build work. No auto-review policy rejection occurred.
Use rg --files then correct paths (compiler under src/PackBuilder/Vanilla).
Never dump one-line pack manifests: parse/select fields. Scripts can use Python3.12.
PowerShell commands have a length limit; chunk edits. New files apply_patch works.
No git repository. No game runtime launched. Build artifacts are local development
outputs, not installed/deployed server artifacts.

## Continuation checkpoint — campaign and dungeon mechanics

This supersedes the earlier immediate-priority list for these areas.
- All24chapters enabled:23EasternKingdoms chapters plus ValleyofTrials;367stages.
  Stable geographic IDs, validated prerequisite DAG, 12ordinaryslots+boss opening,
  accessories tier3/5/6/8/10. Heroic enabled; previousboss/difficulty/stage gates tested.
- All23additionalregionpacks compiled under _work/packs/{chapterId}; sourcecoordinates
  from MaNGOS Zero game_tele reference (_work/authoring/game_tele-reference.sql).
  Eachchapter has distinct arenas from its compiled terrain survey. New script
  scripts/author-alpha-campaign.py --require-surveys reauthors idempotently; it relies
  on _work/authoring/northshire-pre-campaign.json to preserve original starter waves.
- WorldStage.TravelTo loads selectedchapterpack; persistent HomeZoneId switches two
  startingrefuges. Chapterdropdown resolves multiplechapters within same maparea.
  Authoredworldpositions/yaw now used; runtimevisualQA still owner-operated.
- Savedprofiles now CampaignRevision1. Missingfield means explicit original18stage
  Northshire migration:1..10same,16->11,17->12,18->13,removedaccessoryclearsdropped.
  Campaigntests covercompletegraph, slotgates, migrationroundtrip, home persistence.
- Incremental3Dbattle presentation implemented WorldStage.LiveBattle.cs. Useractions
  saved beforepresentation; meleeapproach/return, rangedprojectiles, casting/healing/
  death, recipeGPUimpacts. Resumeskipsalreadyplayedhistory. Input/repeatwaitsplayback.
  Originalclient spellM2/particle/audioimport still missing; GPUeffects areprovisional.
- All16characterpacks rebuilt withcaster/ranged/twohandclips from AnimationData.dbc.
  Raw readonly clienttables extracted _work/dbc includingSpellVisual* forfutureimport.
- DungeonEncounters.cs + BattleSession.Bosses.cs + dungeon-encounters.json nowload
  all4sourcewavesfor30B1–B10floors, notjustbossstats. Basecrit+encounterbonus, baseACC+
  bonus, CDdisplayconversion, neutralcrystals retained. Bossstat equality tested.
- Giant7individualhits->8ATKcounter; quake+rockslide andATK/DEFtowers.
  DragonAOEDOT/debuffscaling,ragebelow30%,DOT+cleanse/immunitytowers,24ATK+720retaliation.
  Lichperturnhitbarrier,baseSPDcap130andATB-effectblocking,damageleadercapturehostileAI,
  rescueat50%,source50%drain,permanentATKgrowth,30%MAXHPdestruction,50%revive9turnCD.
  Bossdeathendsremainingtowerobjective. Exactconstantsvsprovisional documented in
  dungeon-encounters.json AdaptationNote. Spellkits/reactionmultipliers noweditabledata.
- New BossMechanicTests7 covercounterhitcount,barrierrenewal,ATBcap,capture/rescue,
  Dragonretaliation,towervictory,andall30statanchors.
- Latestcoretests:133passed. LatestGodotbuild beforelastsmallbossdatarefactor clean.
  Fullsolutionlast167tests outdated: nowexpected182=133Core+31PackBuilder+18Formats.
- scripts/author-dungeon-encounters.py currently overwrites kits: MUST subsequently
  run scripts/author-boss-kits.py (fix combinedscriptworkflow next).
- No runningbuild/toolcells now. Characterbuild76222 andregionbuild95578 finished.
- Remainingimportant: activityspecific3Dlocations/bossmodels, originalspellFX/sound,
  tunedraidphases/helpergear andactualprivateTCPco-op, broadrosterworldboss,account
  improvements/milestones/rotatingstore/selective/exclusivesummons,proficiency/
  managerperformance,statbudget/pacing,sourcefamilybalance,diagnostics/recovery.
- Pendingbossedges: capturedunits showHOSTILE/barriercountUI butvisualneedstune;
  bossfactorydata validators should be hardened; mappedbossScale factorscurrently
  bypassed by raw DungeonFighter Stats inCreate (must use MappedStats forboss).
  Genericregularenemykits areAzerothadaptations,notclaimedSWenemykits.
