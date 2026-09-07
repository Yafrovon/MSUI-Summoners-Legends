# Alpha implementation status

2026-09-04. Approved design: [ALPHA-SPEC.md](ALPHA-SPEC.md).
The full alpha request is **in progress**. This is not a declaration of completion
or a runtime playtest. Source/build work continues under Nico's owner-only runtime rule.

## Implemented and connected

- Owned summon identities, ordered teams, active/storage/unlimited shrine,
  locks/favorites, exclusive equipment, materials, pity and deterministic seeds.
- Strict schema-2 profiles, explicit v1 migration, atomic save/backup, persisted
  encounter entry/actions/replay/settlement and profile locking during encounters.
  Content changes cancel stale encounters without rewards and preserve spent seeds.
- EXP, 1–6 stars / level 10–60, evolution without level reset, same-family skill-ups,
  fodder feeding, training tomes, functional awakening, fusion and member pieces.
- 20 initial race/sex/class player families plus eight creature families:
  140 members, 560 skill/icon presentation bindings and unique awakened names.
  The full 80-player-family / 400-member plan remains separate.
- Archived first-awakening source records for Shannon, Belladeon, Bernard,
  Konamiya, Lapis and Sigmarus. Source coefficients/stat endpoints support the
  first five; Lapis mechanics are not yet mapped. The semantic map explicitly
  distinguishes source slots from authored elemental riders and fourth skills.
- Three new-profile starters: Human Fighter, Dwarf healer/dispeller, Troll tempo
  support. Nine working random summon categories, including rare and guaranteed
  pools, source probability bands, shared ordinary/elemental pity400 and LD pity500.
- 17-slot gear, +12 upgrades, 21 sets including combat triggers, innates,
  single-position gems, bounded grinds, crafting, sell/salvage/buyback and protection.
  Search/filter, bulk actions, equipment comparisons and non-mutating suggestions.
- Manual/auto shared combat, 1/2/3 speed, real repeat runs, stop conditions,
  cooldowns/effects/passives, wave persistence and scoped helper-party support.
- Activity rules and entry/reward flows for three benchmark dungeons, five essence
  challenges, 100-floor Normal and Hard Trial, NPC 4v4 arena, finite raid helpers
  and a preliminary world-boss battle. Boss scripts/private co-op/broad-roster
  scoring and complete environment/presentation are still required.
- Actual local FrameXML buttons/frames. Scrollable shrine/merchant, gear workshop,
  power-up, fusion/pieces, activities and persisted manual encounter controls.
- All 16 vanilla race/sex character packs build from the local client.
  Owned gear now supplies per-summon atlas layers, real helmet/shoulder/weapon
  attachments, cloak channels and simple clothes when armor is absent.
  This renderer compiles; its visual behavior requires owner-operated runtime QA.
- Local icon pack rebuilt for all 560 variants; recipes include source spell IDs,
  race/sex/class, emitter settings and icon recoloring. Original spell-emitter import
  and playback remain unfinished.

## Verified

- Full solution: **167 tests passed** — 118 core, 31 pack builder, 18 formats.
- Godot Debug build: **0 warnings, 0 errors**.
- Six client-derived FrameXML textures; 560 recolored spell icons.
- All 16 character packs built. Equipment pack contains 219 assets.
- Deterministic combat/set behavior, source-stat endpoints, awakening changes,
  summon pools/pity, saved replay, rewards, protection and transparent armor edges
  have targeted tests.
- No game/server runtime was launched or controlled; no live profile/save was edited.

Built assembly: `godot/.godot/mono/temp/bin/Debug/ScrollsAndSlots.M0.dll`.
Local packs: `_work/packs`. Asset compilation logs: `_work/alpha-build-logs`.

## Work still required

The alpha is not complete. Remaining work includes the complete continent with
progressive slot unlocks and both homes; proper 3D manual combat and source spell
effects/sound; boss mechanics, tuned raid helpers and private co-op; broad-roster
world boss; rotating shops, account upgrades and milestones; selective/exclusive
summoning; complete proficiency and appearance edge cases; source-consistent
family/leader tuning and first-five-six-star pacing; bounded diagnostics, recovery
UX, performance and integration coverage. Narrative quests remain deferred.

See [ALPHA-BUILD-JOURNAL.md](ALPHA-BUILD-JOURNAL.md) for the continuation checkpoint.
