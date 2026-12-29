# Designing five elemental siblings

Use this with the [same-grade comparisons and spell studies](FAMILY-REFERENCES.md) and [U2 and U7b](PRODUCT-SPEC.md#collection) before approving a family or changing an existing member. These are design criteria. The current game still uses some family-wide rules. The [Scarlet examples](../tools/roster-map/design/SCARLET.md) are proposals.

## Start with the team choice

Most families should cover more than one job. Pick a shared theme, then write five answers to “What would make me take this one into a fight?” Include a credible offensive option in many families. It should be capable of earning the team's damage slot. A healer who deals incidental damage with a basic does not qualify. Leave room for specialists, including five attackers, five supports and hybrids. No family needs to fill a checklist of five different jobs.

A family is allowed to specialize when its siblings solve different problems. A team might want a fast opening hit, sustained damage against a boss, an answer to shields, a punishing counterattack or a finisher. All five can be attackers. Conversely, five different stat builds can still produce the same turn sequence and a disappointing family.

## Record these separately for every member

| Decision | Record | Test in battle |
|---|---|---|
| Scaling | Primary ATK, HP or DEF, secondary stats, formula and investment priority | Raise the declared stat at the same level. Check which damage, recovery or protection increases. Check fixed effects independently. |
| Primary job | The slot this member earns on a team, such as burst damage, sustained damage, bruiser, protector, controller, healer or enabler | Replace the team's regular holder of that job. Identify what improves and what becomes harder. |
| Secondary contribution | Only reliable contributions, such as DEF break, strip, Heal Block, cleanse, turn control, guard, buffs, recovery or revival | State the recipient, timing, reliability and what a teammate can do because of it. |
| Turn choice | First action, target, next action and what changes when the plan fails | Compare auto and manual play against immunity, resistance, a dead target or an unavailable ally. |
| Cost | The strongest relevant benefit a sibling has that this member lacks, plus an opposing answer | Swap siblings while keeping allies, enemies, affinity advantage and investment as comparable as possible. Find a second encounter where the preference reverses. |

**HP is a scaling stat.** An HP bruiser converts durability into repeated damage. An HP healer spends turns restoring teammates. A DEF attacker can be the team's main damage dealer. A tank earns that job through behavior such as provoking enemies, protecting an ally or intercepting damage. High personal durability alone cannot protect the back line.

**Support includes offensive setup.** A reliable strip before an ally's attack, DEF break, blocking healing or denying the enemy's next turn can earn a support slot with zero healing. Distinguish the main job from additional functions. An attacker can also be found through the DEF break or offensive support filters. A low-chance side effect on a long cooldown may deserve an effect tag without qualifying the member to replace a dedicated support. A self-only buff or self-heal supplies no direct team support.

Keep formula basis, job and effects separate in authoring data, journal filters and team recommendations. Keep shared moves consistent. Derive actual target, damage and healing behavior from the selected member and skill. A family-wide healer flag must not decide whether every sibling heals. A passive, leader or awakening can improve a job without turning every sibling into a second copy of the star performer.

## Three useful family patterns

| Pattern | When to use it | Review question |
|---|---|---|
| Mixed | A broad fantasy such as a priesthood, dragon flight or school of magic | Can the player replace a different team slot by choosing another element? |
| Specialist | A defining activity such as swordsmanship, protection or hunting | Even with one broad job, do target priority, timing, partners or counters change? |
| Hybrid | A shared core such as damage with debuffs | Which sibling maximizes damage, which makes allies stronger and which trades damage for reliability or survival? |

Never hardwire a job to a color across families. Rotate which elements carry damage, protection, healing and control. A high-grade member needs a recognizable payoff with an answer. Preserve cases where a lower-grade relative is the better pick. During review, remove the strongest effect from a member on paper. If several members still have the same best turn, target and counter, rework their branches before adding more bonuses.

## Reference check

The cached [SWARFARM monster export](https://swarfarm.com/api/v2/monsters/) contains 155 complete first-awakened families in our comparison. Count the five official type labels in each family. These labels are useful evidence of breadth. They cannot measure a kit's actual job by themselves.

| Distinct types across five members | Families |
|---|---:|
| One | 70 |
| Two | 58 |
| Three | 22 |
| Four | 5 |

Of the 70 uniform families, 34 are Attack, 18 Support, 11 HP and 7 Defense. The 85 mixed families are about 55% of the sample. Use the distribution for comparison, never as a quota.

- **Dragon** spans four types. In Fire, Water, Wind, Light and Dark order the labels are Attack, Defense, Support, HP and Attack.
- **Samurai and Cow Girl** each have five Attack labels. [Loren](https://swarfarm.com/api/v2/monsters/409/) illustrates the hybrid case. Her awakened kit combines attacking with slowing, stripping, blocking recovery, reducing attack bar and lowering DEF.
- **Desert Queen** has five Support labels. [Bastet](https://www.sw-database.com/bastet) enables an allied opening with buffs and protection. [Hathor](https://swarfarm.com/api/v2/monsters/942/) buys time by controlling enemies. The player needs a different follow-up for each.

## Review before production

1. Start with a five-row comparison using the fields above. Record which effects are shared, which are exclusive, and whether a tactical difference exists before awakening. Do not count appearance or rarity as an extra job.
2. Test at least two opposing situations. For damage, inspect priority-target kills or sustained damage over equal turns. For a bruiser, inspect damage delivered while surviving focus. For support, inspect the ally action enabled, damage prevented, healing denied or enemy turns lost. A single team win rate hides these differences.
3. Repeat after awakening and with comparable glyph investment. Compare teams of similar elemental advantage. Record the predicted choice and what actually happened separately. A specialist family passes when every sibling has a defensible use and the results explain the tradeoffs.
4. Across the roster, count scaling stats, primary jobs and secondary functions separately by grade and element. Investigate repeated combinations and gaps in affordable answers. Review the original 50 proposals again for role differences. Their different builds alone cannot establish five distinct jobs.
