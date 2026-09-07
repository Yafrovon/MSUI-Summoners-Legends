# SW reference and adaptation ledger

Updated 2026-09-05. Reference retrieval dates are recorded, but do not establish a Com2uS patch version. Raw references stay separate from editable project mappings. This project uses selected first-awakening/B1–B10 content with explicitly selected modern convenience/hit rules; it does not claim to reproduce one complete historical SW patch.

## Combat equations

`content/rules/combat-reference.json` contains the coefficients used by `CombatMath` and `BattleSession`.

| Mechanic | Selected rule |
| --- | --- |
| Ordinary defense reduction | `1000 / (1140 + 3.5 × DEF)` |
| Ignore defense | Evaluate the expression at zero DEF; the constant remains |
| Debuff landing | Separate activation roll, followed by `max(15, RES − ACC)` resistance |
| Attribute critical adjustment | +15 / −15 percentage points |
| Disadvantage glance | 50%; 0.7 glance multiplier and 0.84 additional disadvantage factor |
| Critical damage convention | Our 150 means 1.5× total damage, equivalent to SW's displayed +50% |
| Skill damage growth | Adds to the critical term rather than multiplying that bonus again |
| Random damage range | ±2.5%, editable |
| Ordinary attack-bar tick | SPD × 0.07, preserving overflow |
| Raid tick | SPD × 0.045, explicitly separate raid setting |
| Ties | Team order, then attacking side |
| Leaders | Percentages apply to base stats and persist after the leader dies |
| Crushing | Disabled in current rules; optional old formula remains configurable |
| Despair | First hit checks even on glance |
| Bar absorption | Transfer only the amount actually removed |

Equation/behavior sources: [damage research](https://elliabot.neocities.org/game_mechanics/damage_calculations/), [attack-bar research](https://elliabot.neocities.org/game_mechanics/attack_bar/), [effect research](https://elliabot.neocities.org/game_mechanics/status_effects/), and the [official RELOADED notice](https://summonerswar.com/en/skyarena/news/list/4225).

The official notice supports the modern crushing removal, Despair and bar-absorption choices. The formulas otherwise come from community observation, not access to proprietary server code. The community effects page has an ACC−RES sign typo contradicted by its examples; implementation uses RES−ACC and tests the 15% floor and high-resistance case.

Auto skill scoring and target priorities are project AI, not reverse-engineered SW AI. They do not change combat statistics. The Lich disables skill and Nemesis bar manipulation; auto accounts for its barrier and disabled effects. Capture rescue is prioritized before ordinary enemy targeting.

## First-awakening staples

Archived JSON under `content/references/swarfarm/2026-09-04/staples` supplies monster endpoints and skill records. `content/planning/semantic-kit-map.json` records each mapped member, source skill IDs, exactly retained slots and authored changes.

| Staple | Source skills | Intended role |
| --- | --- | --- |
| [Shannon](https://swarfarm.com/bestiary/10303-wind-pixie-shannon/) | 164 / 1474 / 171 | Glance, slow, team attack/defense buffs |
| [Belladeon](https://swarfarm.com/bestiary/11004-light-inugami-belladeon/) | 502 / 510 / 512 | Defense break, strip, team heal/bar |
| [Bernard](https://swarfarm.com/bestiary/11503-wind-griffon-bernard/) | 408 / 417 / 418 | Speed damage, breaks, team tempo |
| [Konamiya](https://swarfarm.com/bestiary/10901-water-garuda-konamiya/) | 75 / 81 / 82 | Control, ally turn, cleanse/heal |
| [Sigmarus](https://swarfarm.com/bestiary/14501-water-phoenix-sigmarus/) | 1172 / 1178 / 1179 | Max-health damage and control |
| [Lapis](https://swarfarm.com/bestiary/19801-water-magic-knight-lapis/) | 1920 / 778 / 780 | Multi-hit/retarget/drain/bar absorption |

The table is an index, not a declaration that all five elemental variants copy the entire source kit. Ordinary source-element members retain the selected backbone; other elements alter riders, fourth skills are racial adaptations, and natural-grade changes apply explicit stat budgets.

Lapis maps to the Gnome Spellweaver family. The Water member has three first-skill hits with a final all-enemy sweep, a four-hit lowest-health retargeting second skill, and a 4×ATK all-enemy third skill with actual-damage healing and 25% bar absorption. The first skill's final-sweep coefficient is **project tuning**, because the retrieved description does not establish it precisely. It is excluded from `exactSourceSlots`. Her original natural-four reference is adapted to a natural-two family with a 0.9/1.08 (0.8333333) relative stat budget; this is deliberately not presented as source rarity parity.

The original Human Fighter and simple creature kits use SW-style mechanics without a claimed exact named-staple identity. The remaining 60 planned player families still need content authoring; they are not fabricated as complete source conversions.

## Gear dungeon source facts and mappings

Thirty original B1–B10 level records plus referenced monster records are archived directly under `content/references/swarfarm/2026-09-04`. The manifest records URLs and SHA-256 hashes. Tests verify source HP/ATK/DEF/SPD/RES against the archived final-wave boss identified by monster ID.

| Mapping | Source B10 | Source HP / ATK / DEF / SPD | Current project HP / ATK / DEF scales |
| --- | --- | --- | --- |
| Deadmines → Giant | [Level 364](https://swarfarm.com/api/v2/levels/364/) | 238620 / 7328 / 2208 / 90 | 1 / 1 / 1 |
| Blackrock Spire → Dragon | [Level 374](https://swarfarm.com/api/v2/levels/374/) | 265545 / 7515 / 3605 / 163 | 1 / 0.6 / 0.8 |
| Scholomance → Lich | [Level 384](https://swarfarm.com/api/v2/levels/384/) | 189615 / 6904 / 1449 / 109 | 0.3 / 0.3 / 0.75 |

A subsequent fixed dungeon-budget multiplier applies to HP and ATK after these mappings: 1.0 at B1, falling linearly to 0.7 at B10, including regular enemies. Thus the table shows source-to-boss mapping factors before that extra budget adjustment. Speed mapping remains 1.0. These factors apply to the corresponding B1–B10 boss references. `SourceStats` and raw wave records remain unchanged; the encounter applies `MappedStats` at construction. Regular-wave visuals and player-family kits are Azeroth adaptations rather than exact copies of every source trash monster.

Boss skills are separately archived under `boss-skills` and authored in `dungeon-encounters.json`:

- Giant: 5.4×ATK area rockslide, 8.1×ATK+120 earthquake, seventh-hit retaliation, attack/defense crystal interactions.
- Dragon: 3.4×ATK area attack with DOT, source tower-killer retaliation at 24×ATK+720, immunity/cleanse and poison crystals.
- Lich: 2.5×ATK area drain attack, damage-leader soul capture/rescue, hit barrier, speed/bar restrictions, health destruction and cooldown-bound resurrection.

Barrier progression, activation chances, Dragon rage/debuff amplification, Lich drain/growth/destruction/release percentages and mapping scales are exposed project coefficients wherever the source is incomplete. Lich attack growth is now 5% per drain action; this is calibrated project tuning, not a claimed SW constant. See the JSON adaptation notes for the complete distinction.

The latest rune audit reports measured clear rates by fixture and floor; it does not establish a desired farming success rate. Scholomance B10 remains demanding and benefits from multi-hit, healing denial, sustain and reaction sets. Further balance work should preserve the raw references and adjust the separate mappings.

## Essence / magic halls

Sixty source levels (295–354) and their monster/skill records are archived under `essences`, with provenance hashes. Five element challenges and the common-essence Arcane Confluence use the archived stats directly.

| B10 essence | HP | ATK | DEF | SPD |
| --- | ---: | ---: | ---: | ---: |
| Dark | 231375 | 2727 | 1630 | 114 |
| Fire | 231375 | 3186 | 1630 | 114 |
| Water | 277650 | 1998 | 694 | 114 |
| Earth / source Wind | 148080 | 2835 | 1630 | 114 |
| Common / source Magic | 222120 | 2052 | 1630 | 114 |
| Light | 61080 | 2970 | 5871 | 114 |

Keeper Purification uses the sourced `ATK × (10.5 − 7 × living-enemy fraction)` interpretation; Glare uses 6×ATK with DOT. The source formula's wizard-life variable is interpreted as the surviving party fraction, an explicit adaptation. Annihilate grants an extra turn on a keeper kill.

Crystal mechanics include fixed delayed bombs, stun, heal block, full boss recovery, immunity/cleanse, invincibility, defense/attack support, DOT and fixed max-health damage. Source descriptions support their roles, while missing activation probabilities use labeled project values. Boss control immunities do not silently make the essence keepers DOT-immune.

## Raid, tower, arena and world boss

The raid archive contains Chaos Beast skills 1889/1892/1895/1898, including the defense-dependent Crush expression:

`ATK × (5.18096805633874 × 0.85^(0.01 × DEF) + 1.2)`

Breath, frontline targeting, roar/cleanse, beneficial-effect exclusion on Crush, damage growth and a protected 50%-health transition are implemented. One Onyxia body replaces the source three-head presentation. The retrieved raid level records 617–621 have no usable wave stats. **Every Onyxia floor stat is therefore project tuning**, recorded in `raid-encounters.json`; none is labeled a sourced boss stat.

Helpers use actual grade-five, level-40 awakened units and generated four-star Rare +6 equipment. Empty/disconnected seats use finite AI parties. Simulations include losses, and stronger parties are not promised a guaranteed clear.

Trial of Medivh is a project monthly lineup using seven themes across 100 Normal/100 Hard floors. It reuses Giant/Dragon/Lich mechanics, with arcane keeper encounters at 90/100. Level, gear, scale, barrier and boss curves are editable project data, not a claimed SW ToA monthly lineup. NPC arena defenses likewise use authored members and deterministic weekly gear.

Azuregos uses a transparent project scoring formula over up to 20 eligible summons, with a persisted timed expedition. SW's proprietary world-boss scoring formula has not been established or reproduced.

## Progression and economy evidence

Level caps 10–60, no-reset same-grade evolution, six inscription slots with 2/4-piece thresholds, a fixed 90% core / 10% auxiliary equipment budget, free initial equipment transfers, no energy and no offline gains are approved adaptations. The other eleven paper-doll slots never count toward sets. All 23 rune types are mapped; see [implemented rune audit](audits/RUNE-COMBAT-AUDIT.md).

EXP, gold, feeding, pity thresholds, shop stock, account upgrades and rewards are editable project rules. The pre-inscription-rebalance isolated pacing audit estimated **85.1 farming hours** for five six-star level-60 units, or **77.2 optimistic hours** if all surplus gold funds fodder feeding after evolution costs.

Those historical estimates have not been recalibrated for the new growth/equipment rules and must not be presented as current pacing. They are modeled bounds, not measured human playtime: candidate chapters are assumed unlocked, each level band uses endpoint strength, gear/awakening acquisition is additional, and timing assumes auto at 3x with an entry/result allowance. The approved 80–120-hour target still needs owner play measurement.

Repeatable evidence: `Game.Sim --alpha-audit`, `--mode-audit`, `--pacing-audit`, `--inventory-audit`; see [CONTENT-AUTHORING](CONTENT-AUTHORING.md). All tests and simulations are isolated from live profiles and network runtime.
