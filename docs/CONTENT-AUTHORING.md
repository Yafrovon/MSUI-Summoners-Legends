# Content authoring and tuning

For GitHub updates, fresh-PC setup and the complete source-only meaning list, use [SOURCE-WORKFLOW](SOURCE-WORKFLOW.md) and `python scripts/game-catalog.py refresh`. Catalogue refresh does not overwrite authored gameplay JSON.

The normal edit loop is: change a gameplay JSON file, run the build-only verification, inspect its simulations, then test the running result on an isolated local QA profile. Do not re-run authoring generators just to tune JSON: they intentionally replace authored tables with their recipe output.

## Where to change a rule

| Concern | File under `content` |
| --- | --- |
| EXP, evolution, starting grants, caps, sale values | `rules/alpha-progression.json` |
| Damage, resistance, bar ticks, hit rules | `rules/combat-reference.json` |
| Summoning pools, probability weights, pity, material offers | `rules/summoning.json` |
| Selection/exclusive summoning | `rules/selection-summoning.json` |
| Feeding, skill-ups, awakening, fusion, pieces | `rules/training.json` |
| Slot main stats, stat roll ranges, upgrade milestones | `rules/gear-roll-tables.json` |
| Sets, grinds/gems, costs, proficiency | `rules/gear-systems.json` |
| Item identities and actual client display IDs | `items/elwynn-northshire-items.json` |
| Family identity, grade, elements, names, stats, source model | `families/families.json` |
| Skills, damage expressions, targets, passives, leader | `skills/skills.json` |
| Effect definitions and duration/magnitude rules | `skills/effects.json` |
| Chapter progression, stage enemies, arenas and loot slots | `zones/zones.json`, `zones/stage-layout.json` |
| Difficulty multipliers and loot quality | `rules/difficulties.json` |
| Activity entry, team limits, drops and scenes | `rules/activities.json` |
| Immutable boss reference facts plus editable mapping scales | `rules/dungeon-benchmarks.json` |
| Full dungeon/essence waves and boss/crystal contracts | `rules/dungeon-encounters.json` |
| Onyxia stats, phase and helper settings | `rules/raid-encounters.json` |
| Arena defenses / tower lineup and scaling | `rules/arena-encounters.json`, `rules/tower-encounters.json` |
| Shop stock, milestones, permanent account upgrades | `rules/account-services.json` |
| World-boss eligibility, duration and contribution formula | `rules/world-boss.json` |
| Refuge props/service bindings | `visuals/refuge.json` |
| Legal appearance choices / defaults | `visuals/player-appearance.json` |
| Per-spell emitter and icon recipes | `visuals/spell-variants.json` |

Source archives under `references` are evidence. Do not edit them to make a balance number look sourced. Update a mapping factor or authored rule and describe the adaptation instead.

## Regeneration

`python scripts/author-alpha.py --require-surveys` runs the alpha authoring scripts in dependency order. Its portable inputs are:

- The planned 80-family catalogue and semantic source records.
- `planning/authoring/spell-bindings.json`: unchanged source spell IDs/names/icon paths.
- `planning/authoring/skill-icon-overrides.json`: intentional presentation substitutions. Auto Shot uses Marksmanship artwork to distinguish it from Deterrence.
- `planning/authoring/world-anchors.json`: selected reference coordinates.
- `planning/authoring/northshire-seed.json`: stable opening chapter input.
- `planning/authoring/armor-displays.json`: 32 verified display bindings providing all eight body slots for each armor class.
- Archived reference monster/skill/level data.
- Existing compiled region survey data under `_work/packs`.

Source-backed equipment now uses the committed `planning/authoring/equipment-source.json` scalar metadata library on every PC, rather than conditionally reading machine-local snapshots. `scripts/import-equipment-metadata.py` is the separate explicit local-reference refresh step.

It does not require a machine-local SQL server, live database or a new network fetch. It does not launch the game. Reference download scripts are separate, explicit maintenance tools.

For a changed world route, first generate its region plan without `--require-surveys`, compile the planned regions, then regenerate with required surveys. The final build's `-Reauthor` option requires the needed packs and rebuilds content-dependent gear/icon/FX outputs.

`make-authoring-inputs.py` was a one-time migration helper from the original local research files. Older `wire-dungeon-mechanics.py`, `upgrade-campaign-code.py` and `update-campaign-tests.py` are historical code-migration scripts; they are **not** part of the normal authoring/build pipeline.

## Asset compilation

`tools/build-alpha.ps1 -ClientData '<local Data directory>'` builds missing packs using:

- `planning/campaign-regions.json` and `activity-regions.json`.
- All 16 vanilla player race/sex identities.
- `planning/creature-packs.json` for the 26 Northshire creature/ambient aliases.
- `planning/boss-appearances.json` for the five activity creature models.
- World map, actual FrameXML textures, legal appearance layers, owned equipment, icons and source spell visuals/audio.

All client-derived outputs remain under ignored `_work/packs`. Changed asset/compiler inputs require `-RebuildAssets` or the relevant individual PackBuilder command with `--force`. Reusing an existing directory alone does not establish freshness: the final coverage audit verifies member/model references, item display IDs, source spell coverage, appearance fingerprints and icon recipe hashes.

`vanilla-item-displays --client-data '<local Data directory>' --filter Raid --output '<metadata.json>'` exports matching ItemDisplayInfo IDs, asset paths and the source-table hash for authoring. It exports metadata only. The armor coverage generator uses these portable bindings and expands eligible loot tables to include every authored item for each available slot. Pools accept any nonempty set of distinct candidates; adding another item does not require code changes or expose slots before their campaign unlock.

A new spell variant requires a valid source spell, icon path, family/member/skill identity and explicit presentation recipe. Each character must have distinct artwork for every skill. Content validation rejects duplicate paths (including case and .blp aliases); icon compilation also rejects duplicate decoded source artwork and identical rendered PNGs within a character. Missing source assets fail the relevant build. A new visible head/shoulder/hand item must compile a real attachment; use a source item whose display has actual geometry. The former invisible Ornate Copper shoulder sample was replaced by the sourced Twain's Shoulder display while retaining the stable gameplay item ID.

## Validation and simulations

```powershell
.\tools\build-alpha.ps1 -SkipAssets
```

This runs the solution tests, in-memory QA fixture validation, Godot Debug/Release builds, PackDoctor self-tests, all-pack integrity validation, content contract export, schema export/validation and the four audits below.

| Audit | Evidence produced under `_work/alpha-build-logs` |
| --- | --- |
| `--alpha-audit` | `alpha.json`: five raid tiers, 20 seeds, weak/developing/developed/helper and three-party configurations |
| `--mode-audit` | `mode.json`: every dungeon/essence/arena/tower floor, fixed September rotation, five seeds, eight documented loadouts (duplicate party excluded where forbidden) |
| `--pacing-audit` | `pacing.json`: optimistic first-five-max-unit farming and feeding estimates |
| `--inventory-audit` | `inventory.json`: 2,003 synthetic summons / 10,000 items, validation/search/save serialization/suggestions |

Invoke an individual audit through the built `tools/Game.Sim/bin/Debug/net9.0/ScrollsAndSlots.Game.Sim.dll`, passing `content` and an output JSON filename. These operate on synthetic in-memory profiles and do not start game/network runtime. The complete mode audit fails verification if any tested floor/difficulty has no clear across the documented loadouts.

Twenty-eight schemas are exported from the actual .NET serialization contracts. Twenty-six current gameplay JSON files are checked against them; the other two schemas describe player profiles and co-op messages. Strict JSON shape validation is only one layer: `GameContentLoader` checks IDs, model/sex identity, skill/presentation coverage, range rules, proficiency, encounter contracts and progression dependencies.

## Compatibility and tuning discipline

Keep member, item, activity and geographic IDs stable. Names can change without replacing owned instances. A family race or sex is identity; appearance customization cannot change it.

Content fingerprints are embedded in encounters. Changing rules invalidates stale encounters without granting rewards or reusing the entry seed. Engine changes that affect deterministic outcomes must also update the relevant rule revision, so an old replay is not silently evaluated using new behavior.

Profiles normalize dictionary order but preserve team order. Team presets reference owned IDs and never move equipment. Consuming a saved member leaves a visibly invalid preset which must be repaired; it never substitutes a different duplicate.

After a tuning change, run the relevant audit and record its assumptions and results. Passing seeded battles is evidence of reachability, not a substitute for measured difficulty, player comprehension, network QA or renderer performance. Follow [owner acceptance](ALPHA-OWNER-ACCEPTANCE.md) for that final step.

## Later helmets and shoulders

`rules/alpha-progression.json` owns `gearSlotUnlockTiers` (Head/Shoulder: 6).
`author-alpha-campaign.py` excludes these slots from earlier chapter templates and
regular/boss pools. Re-run it with `--require-surveys`, followed by
`author-armor-coverage.py`, after changing this policy. There are now 343 stages.
`GearProgression` shares the chapter unlock with crafting and activity gear drops;
previously owned items and buyback remain usable. Campaign revision 2 migrates
revision-1 stage clears, retaining completed finales and inventory. The changed
content fingerprint cancels incompatible pending encounters without reward.

`Game.Sim --early-gear-audit content <report.json>` simulates the original three
starters through Duskwood with legal earned drops and affordable +3 upgrades. The
three tested seeds reach the unlock at 2.30, 2.97 and 3.31 modeled hours at 3x,
or 6.02–8.59 hours at 1x. This excludes manual decisions/management and does not
measure other routes, recruitment, feeding, or actual wall-clock playtime. The
requested 2–3 hours remains an approximate pacing target, not a waiting timer.

## Six-inscription authoring revision

Use `content/planning/authoring/source-set-mapping.json` for stable source-set appearance defaults. Requested item-instance inscriptions override those defaults. Never restore name-substring tier inference or count auxiliary equipment as set pieces. `legacy-gear-roll-tables.json` is a migration dependency: preserve its original values. Current main rolls use explicit `mainMaximumByStars` ceilings. Mapped members carry raw `referenceGrowth` plus an explicit family budget; `SummonGrowth` is the runtime calculation. Gear-dungeon floor HP/ATK budgets are explicit in `dungeon-encounters.json`, separate from archived source records. See [implemented audit](audits/RUNE-COMBAT-AUDIT.md) and its reproduction commands.
