# Implemented armor, inscription and combat audit

Implemented 2026-09-07. The game now uses six armor inscriptions, all 23 Summoners War rune types, reference-based grade growth, an awakening glow and floor-specific dungeon guides. The source audit covers 11,498 items, 240 source-set identities, 105 named tier sets, all 140 members and every authored dungeon floor.

## Equipment decision

Keep the 17-slot paper doll. **Hands, Feet, Chest, Head, Legs and Shoulders are inscriptions 1–6**; only these six contribute set pieces. A four-piece set plus a two-piece set, or three two-piece sets, is valid. Helm + shoulders + gloves is a visual grouping, not an additional mechanical three-piece bonus. Mix appearance families freely to complete an inscription. For example, helm + shoulders + gloves can be three Fury pieces; add a Fury chest to activate Fatal, then use Vitality boots + legs for Energy. The three-piece visual group alone grants no bonus.

| Rune | Armor | Main stat |
| --- | --- | --- |
| 1 | Hands | Flat ATK; DEF and DEF% excluded from secondary rolls |
| 2 | Feet | HP/ATK/DEF flat or percent, or SPD |
| 3 | Chest | Flat DEF; ATK and ATK% excluded from secondary rolls |
| 4 | Head | HP/ATK/DEF flat or percent, or CR/CD |
| 5 | Legs | Flat HP |
| 6 | Shoulders | HP/ATK/DEF flat or percent, or ACC/RES |

Each core piece contributes 90% of its raw rolls. Eleven auxiliary slots share the remaining 0.6 of six total equivalent roll budgets: 5.4545% each. Two-handed weapons already carry doubled rolls and are counted once. Aggregate stats round once, with a minimum contribution of one for a positive weighted total. Weapons/accessories contribute stats and appearance, but never set pieces. Full set bonuses remain unweighted. Six-star +12 main ceilings match the reference full-upgrade ceilings; the project keeps twelve upgrade steps, not fifteen.

## Complete effect map

Values and activation limits mirror runtime data. Percent stat bonuses use base stats; team sets contribute to allies. Behavior details and caps follow the table.

| SW type | Armor inscription | Pieces | Max activations | Per activation | Scope |
| --- | --- | ---: | ---: | --- | --- |
| Energy | Vitality (`vitality`) | 2 | 3 | 15% HP | Wearer |
| Fatal | Fury (`fury`) | 4 | 1 | 35% ATK | Wearer |
| Blade | Precision (`precision`) | 2 | 3 | 12% CR | Wearer |
| Swift | Celerity (`celerity`) | 4 | 1 | 25% base SPD | Wearer |
| Focus | Focus (`focus`) | 2 | 3 | 20% ACC | Wearer |
| Guard | Bulwark (`bulwark`) | 2 | 3 | 15% DEF | Wearer |
| Endure | Resolve (`resolve`) | 2 | 3 | 20% RES | Wearer |
| Rage | Devastation (`devastation`) | 4 | 1 | 40% CD | Wearer |
| Fight | Warband (`warband`) | 2 | 3 | 8% ATK | Team |
| Enhance | Fortitude (`fortitude`) | 2 | 3 | 8% HP | Team |
| Determination | Vigilance (`vigilance`) | 2 | 3 | 8% DEF | Team |
| Accuracy | Insight (`insight`) | 2 | 3 | 10% ACC | Team |
| Tolerance | Solidarity (`solidarity`) | 2 | 3 | 10% RES | Team |
| Will | Freedom (`freedom`) | 2 | 3 | 1 turn(s) of opening immunity | Wearer |
| Shield | Aegis (`aegis`) | 2 | 3 | 15 % HP opening shield | Wearer |
| Vampire | Leech (`leech`) | 4 | 1 | 35 % lifesteal | Wearer |
| Violent | Onslaught (`onslaught`) | 4 | 1 | 22 % initial extra-turn chance | Wearer |
| Despair | Dread (`dread`) | 4 | 1 | 25 % stun chance | Wearer |
| Revenge | Reprisal (`reprisal`) | 2 | 3 | 15 % counterattack chance | Wearer |
| Nemesis | Retribution (`retribution`) | 2 | 3 | 4 % attack bar per 7% HP lost | Wearer |
| Destroy | Ruin (`ruin`) | 2 | 3 | 30 % of damage destroys maximum HP (capped) | Wearer |
| Seal | Binding (`binding`) | 2 | 3 | 15 % Seal chance | Wearer |
| Intangible | Echo (`echo`) | 1 | 1 | 1 wildcard completion (no standalone bonus) | Wearer |

Binding/Seal rolls 15% per activation on the first landed hit, lasts one turn, is cleansable and is blocked by immunity. This project applies no ACC/RES check to Seal. It suppresses Vampire, Violent, Despair, Revenge, Nemesis, Destroy and Seal triggers. Static stat bonuses and existing opening Shield/Will effects remain. Suppression also covers the turn-end extra-turn decision when the seal expires on that turn.

Echo/Intangible allows one equipped item. It completes exactly one eligible near-complete set. When two different sets are equally eligible, it completes neither; it never grants two bonuses. Equip validation and comparison suggestions enforce the one-Echo limit.

Will duration stacks. Other retained project adaptations include Shield using equipped maximum HP, diminishing consecutive Violent chance (0.55 multiplier), Destroy excluding bosses, and Lich disabling attack-bar manipulation. These are explicit project rules, not a claim to reproduce every current SW PvP mode or patch edge case. Ancient quality and artifacts are separate systems, outside the 23-type mapping.

## Appearance and acquisition

A requested inscription now takes precedence over an appearance family's default. Auxiliary pieces have no inscription. Every gear dungeon floor supplies all six core slots for Cloth, Leather, Mail and Plate through deterministic fallback appearances when necessary; all classes can build every advertised effect. Head and shoulder access starts at the first tier. Crafting separates appearance choice from inscription choice.

The committed `(sourceEra, sourceSetId)` mapping replaces substring classification. Undead Slayer sets no longer become T6 because their name contains “Slayer”; Doomcaller maps to Leech. The original 21 effect IDs and all 11,498 item IDs remain stable; Binding and Echo add two new IDs. The source authoring output has 105 named tiers and 240 total source-set groups. Appearance defaults cover ten effects; gameplay acquisition covers all 23 without forcing the defaults.

## Growth and encounter calibration

95 mapped members now use archived SWARFARM raw growth, normalized across each grade's project cap (10–60). At grade six, `SW level = 1 + (War level - 1) × 39 / 59`: War 1/30/60 correspond to SW 1/20.1695/40. Grade start/end stats round before exponential interpolation, HP uses the source factor of 15, and explicit family rarity budgets apply afterward.

The independent audit checked **47,850 legal states**, including **32,100 mapped states with zero budgeted HP/ATK/DEF mismatches**, plus 18/18 captured source endpoint checks. This is budgeted curve agreement, not identical final combat stats: rarity adaptations range roughly 0.833–1.2 and equipment uses our 90/10 split. Lapis's natural-four to natural-two ratio is 0.9/1.08, not 0.9. The 45 unmapped members retain their existing six-star endpoints with inferred growth, without invented source identities. Evolution does not reset level.

The smaller equipment budget required gear-dungeon recalibration. A fixed linear HP/ATK multiplier stays 1.0 at B1 and reaches 0.7 at B10, applied after existing boss mapping factors to all enemies in the three gear dungeons. DEF, SPD and mechanics stay unchanged. Essence, tower and raid tuning is separate. The curve never reads player strength. Raw source records remain untouched.

See [combat results](COMBAT-RESULTS.md) for measured successes and failures, and [dungeon guide](DUNGEON-GUIDE.md) for mechanics, named teams and farming choices. Targeted equipment changes results substantially; a max-level generic build is not an endgame-ready build.

## Save compatibility

`RuneGearRevision = 2` migrates old profiles and V1 saves exactly once. Item IDs, definition IDs, ownership, stars, quality, upgrade level, roll seed, lock state and gem index remain stable. Illegal new main stats map to the first legal stat; secondary types stay when legal, otherwise map deterministically to unused legal types. Values scale by old/new roll means; mains recompute at the new ceiling. Grinds map and clamp where valid. Auxiliary inscriptions are removed.

This deliberately changes active roll values and may change stat types. **Original main/sub/innate/grind/set data remains in `LegacyRolls`** for inspection. Malformed originals fail validation. Interrupted encounters/replays with incompatible fingerprints are cancelled instead of resumed under changed rules. The QA used isolated profiles; no normal player save was opened or rewritten.

## Presentation and validation

The roster groups and numbers the six inscription slots, separates auxiliary equipment and displays active bonuses. Item details separate appearance family, inscription, raw roll weight and migrated-roll notice. Every gear and essence floor has a “Boss guide & starter teams” screen derived from its live encounter contract.

Awakening adds steady element-colored internal light and a restrained rim using existing per-instance materials, with a graphics toggle and a textual Awakened label. See [presentation evidence](AWAKENING-PRESENTATION.md). No new extracted art is required: Seal reuses the exact existing Oblivion spell/icon pair through a validated fallback.

The complete inventory is in [ARMOR-RUNE-INVENTORY](ARMOR-RUNE-INVENTORY.md). [PROPOSED-RUNE-MAPPING.json](PROPOSED-RUNE-MAPPING.json) retains its old filename for links but now records the implemented mapping. Raw synthetic builds, seeds, events and all comparison rows remain under ignored `_work/rune-implementation/final-*` directories. Reproduction commands are in the combat report.

## Reference provenance

- [Official rune catalogue](https://summonerswar.com/en/skyarena/game?r=p1) and [RELOADED rune announcement](https://summonerswar.com/en/skyarena/news/list/4225): type inventory and new rune concepts.
- Archived SWARFARM JSON and hashes in `content/references/swarfarm`, plus its public growth implementation pinned by the audit script: source endpoints and independent curve.
- [RuneManager roll implementation](https://github.com/RuneManager/RuneManager/blob/master/RuneClasses/swar/Rune.Properties.cs): secondary roll bounds; main ceilings cross-checked against [Spokland's stat table](https://summonerswar.spokland.com/rune/stat).
- [Project reference ledger](../SW-REFERENCE-LEDGER.md): exact source facts versus project adaptations.
