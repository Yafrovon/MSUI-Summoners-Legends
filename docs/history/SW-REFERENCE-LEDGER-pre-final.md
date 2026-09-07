# Summoners War reference ledger

Captured 2026-09-04. The approved direction is [ALPHA-SPEC.md](ALPHA-SPEC.md).
Source retrieval dates do not establish a Com2uS patch version. Unknown versions
stay unknown. Modern Abyss and second-awakening data must not silently replace
the intended earlier dungeon/first-awakening references.

## Implemented equation references

`content/rules/combat-reference.json` holds the coefficients used by `CombatMath`
and `BattleSession`. These are community-documented mechanics, not a claim to
possess Com2uS server code.

| Rule | Implemented reference |
| --- | --- |
| Ordinary defense reduction | `1000 / (1140 + 3.5 × DEF)` |
| Ignore defense | Evaluate that expression at zero DEF; retain the constant term |
| Effect landing | Separate activation roll, then `max(15, RES − ACC)` resistance roll |
| Hit selection | Glance, then crit, then crushing; mutually exclusive |
| Attribute crit adjustment | +15 / −15 percentage points |
| Disadvantage glance | 50% chance; glance multiplier 0.7, additional disadvantage factor 0.84 |
| Advantage crushing | 35% conditional chance, multiplier 1.3 |
| Ordinary damage variation | ±2.5%, configurable |
| Ordinary attack-bar tick | `SPD × 0.07`; preserve overflow; tick after each ordinary turn |
| Turn ties | Team position first, attacking side on the remaining tie |
| Leader percentages | Apply to base stats, persist independently of leader survival |

Sources: [damage research](https://elliabot.neocities.org/game_mechanics/damage_calculations/),
[attack-bar research](https://elliabot.neocities.org/game_mechanics/attack_bar/),
[effect research](https://elliabot.neocities.org/game_mechanics/status_effects/),
[accuracy testing](https://www.reddit.com/r/summonerswar/comments/4emmhv/accuracy_testing_results_2000_harmful_effects/).
The effects page contains an ACC−RES sign typo in its displayed formula; its own
examples describe RES−ACC. Our formula uses RES−ACC and has an explicit regression
for 100 RES versus zero ACC, as well as the irreducible 15% floor.

Our `CritDamage = 150` means a total 1.5× critical multiplier; SW's displayed
50% bonus means the same thing. Imported numbers must account for that convention.
Skill damage bonuses add to the critical term rather than multiplying it twice.
The fallback attack is a project training attack, not a universal SW skill multiplier.

## Captured dungeon benchmarks

Raw per-wave stat snapshots are in `content/references/swarfarm/2026-09-04`:
30 levels and 18 referenced monster records. `manifest.json` records level URLs,
IDs, dungeon/floor identities and SHA-256 hashes. Monster records retain only the
fields needed to interpret stats and skill IDs, with individual provenance URLs.

`content/rules/dungeon-benchmarks.json` maps all B1–B10 boss stat references to
the approved Azeroth activity concepts. Bosses are identified by monster ID,
not by guessing which final-wave unit has the largest HP pool.

| Azeroth concept | Source | B10 HP | ATK | DEF | SPD | RES |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| Deadmines | [Giant's Keep, level 364](https://swarfarm.com/api/v2/levels/364/) | 238620 | 7328 | 2208 | 90 | 69 |
| Blackrock Spire | [Dragon's Lair, level 374](https://swarfarm.com/api/v2/levels/374/) | 265545 | 7515 | 3605 | 163 | 80 |
| Scholomance | [Necropolis, level 384](https://swarfarm.com/api/v2/levels/384/) | 189615 | 6904 | 1449 | 109 | 69 |

Source stats remain immutable references. Separate HP/ATK/DEF/SPD mapping factors
start at 1.0. Those factors require balance calibration for our 17-slot gear economy.
The reference loader does not imply these dungeons, their bosses' special mechanics,
their 3D scenes or their rewards are already playable. Scenario enemy power remains
a separate provisional model; it is not labeled as imported dungeon stats.

## Deliberate adaptations and pending verification

- 1–6 stars have level caps 10–60; this differs from SW's level caps.
- EXP requirements, growth curves, starter grants, gold costs and rewards in
  `alpha-progression.json` are provisional project tuning. The 80–120-hour target
  is not yet measured or established by those numbers.
- Four authored active/passive slots, optional fifth, race/sex/class families with authored names and
  element/spec members are our adaptation. The existing catalogue is not yet a
  verified conversion of the complete intended SW staple roster.
- Belladeon/Shannon/Bernard mappings still require version-pinned skill snapshots
  and audited effect timing before they are described as faithful implementations.
- Rare boss immunities, scripted phases, special scaling, shields, retaliation,
  and multi-party raid timing need encounter-specific contracts and tests.
- The initial tactical engine covers the current effect vocabulary. Exact edge
  ordering of simultaneous DOT/death/passive/reflection effects still requires
  additional reference cases; passing general tests is not proof of all SW behavior.

Invented awakened names are authored per catalogue member. Duplicates share the
catalogue name, while owned instance IDs, levels, equipment and skill state differ.
The unawakened display name remains element plus family until awakening.
