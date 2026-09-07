# Combat results and reproduction

Completed 2026-09-07 with the real Game.Core battle engine. **112,200 final-calibration logic battles**, all with content fingerprint `1046f6442408f21bd4d80d9eb7d40d64d5f6e9bab4b620ab80d3c72829a6e829`. Synthetic profiles and deterministic seeds isolate every run from normal saves. No live combat victory is claimed.

## Coverage

| Run | Cases | Battles | Wins | Turn-limit outcomes |
| --- | ---: | ---: | ---: | ---: |
| Generic progression | 3,240 | 64,800 | 35,989 | 70 |
| Starter progression | 1,080 | 21,600 | 12,502 | 0 |
| Targeted maximum builds | 720 | 14,400 | 13,915 | 18 |
| Raid with default helpers | 20 | 400 | 218 | 0 |
| Tower / arena / dungeon mode matrix | 2,200 | 11,000 | 10,629 | Not separately recorded by this runner |

- Generic progression: 90 floors × three parties × six progression bands × two auto target priorities × 20 seeds = 64,800.
- Starter progression: the actual opening trio plus two recruits, same floor/band/priority/seed matrix = 21,600.
- Targeted max builds: four parties × 90 floors × two priorities × 20 seeds = 14,400.
- Raid: four recorded planned player parties with default helpers × five floors × 20 seeds = 400.
- Modes: eight configured parties where legal, 300 unique activity/difficulty/floor combinations (90 dungeon/essence + 100 Normal tower + 100 Hard tower + ten arena), five seeds = 11,000. Duplicate-member fixtures are skipped where forbidden.

All nine dungeons and every B1–B10 floor were exercised. Across generic and targeted fixtures, each of the 90 floors had an observed winning run. The mode audit alone left Blackrock B10 uncleared: that is a real result for its fixtures, not a missing simulation. Targeted starter gear separately produced 20/20 there. Do not reinterpret either as guaranteed farming reliability.

Timeouts are 10,000-turn stalemates recorded as failures. Lower enemy damage can prolong an underpowered party's stalemate; it does not make the run a win. Mean/p95 turns include failures. Rune audit rows preserve first failure seed, last events, mechanic event counts, survivors and Wilson intervals. The mode runner preserves failure diagnostics but does not separately label capped runs.

## Progression bands and interpretation

| Band | Grade / level | Gear stars / upgrade | Awakened | Fully skilled |
| --- | --- | --- | --- | --- |
| Entry | 3 / 10 | 2 / +3 | No | No |
| Early | 3 / 20 | 3 / +6 | No | No |
| Awakened | 3 / 30 | 3 / +9 | Yes | No |
| Developing | 4 / 40 | 4 / +9 | Yes | No |
| Advanced | 5 / 50 | 5 / +12 | Yes | No |
| Maximum | 6 / 60 | 6 / +12 | Yes | Yes |

A member's natural grade is the minimum: a natural-five member is not illegally reduced to grade three in the early synthetic fixture. Accessories join at the developing band; all six core slots are available from entry. Fixtures bypass recruit acquisition, unlocks, costs and training time. Early parties deliberately face every high floor, so aggregate losses are not an estimate of normal early-player success.

Generic equipment uses one legal Rare roll per slot, seed 77621, with Vitality/Bulwark assignment. Targeted equipment selects each core slot from 256 Rare rolls using the fixed `PlannedRuneBuild` role policy, without gems, grinds or account upgrades. Mode parties 1–7 use their separate seed 99271 fixture; party 8 selects from 96 Legendary rolls with four Onslaught and two Reprisal core pieces. Party 8 was rerun after correcting the old allocation heuristic; its earlier 1,500 diagnostic battles are excluded from the final count. It is a diagnostic fixture, not proof of optimal equipment. Actual set activation always uses the new six-slot rules.

Each 20-seed rate is conditional on one recorded gear build. Wilson intervals describe combat-seed variation only, not roll/acquisition/composition uncertainty. A 20/20 result has an approximately 84–100% interval. Comparing two target priorities adds selection uncertainty. The [dungeon guide](DUNGEON-GUIDE.md) shows B10 rates and names for all four parties, plus the complete raid table.

## Number alignment

The independent progression sweep contains 47,850 unique legal states across 140 members. It compares 32,100 states from 95 mapped members against the pinned SWARFARM formula after explicit family budgets: **zero HP/ATK/DEF mismatches**. All 18 captured source endpoint checks pass. Repeated sweeps from separate runners are not counted as additional coverage. The remaining 45 members have no claimed named source counterpart.

At grade six, project levels 1–60 span reference 1–40. Each lower grade similarly spans its source grade cap. Explicit rarity budgets, the six-core/eleven-auxiliary stat split, project skill adaptations and dungeon calibration mean this is not byte-for-byte SW combat parity.

Existing arithmetic remains explicit in `CombatMath`: damage defense factor is `1000 / (1140 + 3.5 × DEF)`; ordinary-effect resistance chance is `max(15, RES - ACC)`; crit damage is stored as a total multiplier (150 means +50%). Skill expressions and elemental modifiers still come from the authored kit and combat-reference file. Seal bypassing the ordinary ACC/RES check is a deliberate documented exception.

The selected gear-dungeon calibration linearly scales enemy HP and ATK from 1.0 at B1 to 0.7 at B10 after original boss mapping. DEF/SPD and mechanics remain unchanged. The exploratory 1.0/0.85/0.7 balance probe and earlier pre-calibration matrices remain under `_work/rune-implementation`; their trials are **excluded** from the final 112,200 count. The previous 97,800-battle pre-implementation audit is historical and is not mixed into these rates.

## Reproduce

From the repository root, use isolated output paths. The following commands do not load a player save:

```powershell
dotnet build tools/Game.Sim --no-restore -o _work/rune-repro/bin
dotnet _work/rune-repro/bin/ScrollsAndSlots.Game.Sim.dll --rune-combat-audit content _work/rune-repro/combat
dotnet _work/rune-repro/bin/ScrollsAndSlots.Game.Sim.dll --rune-starter-audit content _work/rune-repro/starter
dotnet _work/rune-repro/bin/ScrollsAndSlots.Game.Sim.dll --rune-planned-audit content _work/rune-repro/planned
dotnet _work/rune-repro/bin/ScrollsAndSlots.Game.Sim.dll --mode-audit content _work/rune-repro/modes.json
dotnet _work/rune-repro/bin/ScrollsAndSlots.Game.Sim.dll --rune-guide-audit content _work/rune-repro/guides _work/rune-repro/planned/builds.json
python scripts/audit-rune-semantics.py --output _work/rune-repro/combat
pwsh -File tools/check-source.ps1 -SkipRestore
```

`--mode-audit` returns 1 when its fixtures leave a combination uncleared; inspect the JSON rather than treating this as a runner crash. The rune/raid runners report losses and return success when their full matrix completes. Raw files are ignored local evidence; source tools and this report are portable.

## Verification beyond simulations

The required source check passed: 246 Game.Core tests, 27 format tests, 31 pack tests, eight workflow tests and semantic validation of 28 families, 24 chapters, 13 activities and 90 dungeon floors. The catalogue is refreshed and 30 serialization schemas are exported. All 58 existing local packs passed integrity checks. An initial local icon-pack rebuild failed its atomic directory move. The later publish verification rebuilt all 12,259 icons successfully from MPQs in an isolated staged-source checkout and passed PackDoctor. Existing packs also support Seal through the matching Oblivion icon/spell pair.

Local desktop QA verified eight awakening body/armor cases, the graphics toggle, the readable dungeon guide, the six-slot roster grouping and independent crafting selection. Crafting Doomcaller's Circlet with Binding persisted Binding although the appearance default is Leech. The QA game was closed cleanly and normal saves were not used. Mobile rendering, human progression time, every monthly rotation and exhaustive team/equipment combinations remain outside this run.
