# Family comparisons and balance decisions

**Use the same natural stars for the power comparison.** Pick a specific spell to study separately. A five-star deserves a fight where spending that roster slot feels exceptional. Players should be able to explain what the opponent could have done about it.

This is a design rule. The [family matches](../tools/roster-map/design/cousins.psv), [individual studies](../tools/roster-map/design/studies.psv) and [proposed grades](../tools/roster-map/design/GRADE-PLAN.md) are review material. No trial listed here has run in combat.

## Before changing a kit

1. Read the existing spellbook in both forms. Write what the player wants to do on the first two turns and the decision that makes this family recognizable. Preserve working spells. Check the [sibling choice](FAMILY-ROLES.md) and the [spell quality rules](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells).
2. Choose a reference family by shared play pattern. Use the member's recruitment grade, including elemental exceptions. Prefer the same element. If that grade is missing in the reference color, identify the substitution. For a premium sibling, choose a different family at its actual grade when needed. Two Legends families can study the same spell when the resulting choices differ.
3. Identify the exact move worth studying, including source member, form and slot. It can come from another family or color. If an off-grade mechanic is ever proposed, retain a separate equal-grade comparison and explain the adjustment. A shared family reference never assigns a signature to all five.
4. Record the trigger, target, sequence, hits, chance per attempt, resistance, duration, wake or break rules, base and trained cooldown, scaling and passive interactions. Preserve useful mechanics, including targeting and turn counts where they work. Translate them into actual lost actions, damage windows or saves in our game. Write our own abilities, names, descriptions, animations, sound, visual cues and story.
5. Write the payoff, cost, preferred ally, accessible counter and failure case. A premium controller can decide a fight with a good opening. The player who brought immunity, held a cleanse or interrupted the cast should see their preparation matter. Keep common counters obtainable at lower grades.
6. Specify a control kit and one trial. Predict which measurable decision should change. Verify the effect in battle, log the result, then update the design. Leave missing observations blank.

## Worked example · Scarlet Inquisitor

The **Desert Queen** is the family comparison. Each element has an equal-color 5★ peer. The move that best explains a particular sibling can be elsewhere. These are proposed mechanics from the [Scarlet brief](../tools/roster-map/design/SCARLET.md), with an additional Wind trial.

| Member | Grade comparison | Spell to study | What we keep and what the player decides |
|---|---|---|---|
| Fire | Sekhmet | Sekhmet S2 | Keep two turns of healing denial. Concentrate it on the victim of a burst. Wait for an ally to strip or take the opening now. |
| Water | Bastet | Ariel S3 | Cleanse before recovery. Hold the heal until debuffs land because only cleansed allies recover. |
| Wind | Hathor | Hathor S3 | Keep a possible two-turn mass Sleep. Choose a priority target for the shorter alternative below. |
| Light | Isis | Eladriel S3 | A costly revival becomes a visible, interruptible channel over one fallen ally. The caster risks losing the turn. |
| Dark | Nephthys | Hathor S2 | Keep the two-turn isolation window. Pick one sleeper and fight someone else to earn the HP-based bonus. |

[Hathor’s third skill](https://swarena.gg/monster/hathor) combines two turns of area Sleep with a selected bar reset, passive suppression and a 30% bar cut elsewhere. Its seven-turn cooldown trains down to five. That package has several different ways to keep an enemy from acting.

**A · Existing proposal.** Attempt one turn of Sleep per foe. Only the selected sleeper loses 30 bar points. **B · Closer duration trial.** Attempt two turns of Sleep per foe with no bar change. Both versions deal no damage, respect immunity and resistance, allow waking through damage, omit passive suppression and rest five turns. Keep A as the documented baseline. Try B before shortening control by instinct.

Face a protected healer and two threats. Run with a single-target finisher, then with Herod's sweep. Repeat against a fast cleanser, opening immunity and a lone boss. Record resisted attempts, actions actually lost, early wakes, the first meaningful reply, priority kills before recovery and whether the team can repeat control before a reply. Swap Dark into the same teams. If Wind displaces Dark even when the team wants one sustained isolation, revisit the difference in timing or opportunity cost. Save both manual and auto results.

## How to identify a balance problem

[SWARFARM](https://swarfarm.com/api/v2/monsters/) supplies grade and skill facts. [Swarena](https://swarena.gg/faq) samples selected public real-time arena battles. The [Season 39 observations](../tools/roster-map/design/arena39.json) include source links, display-rounded play, win and ban rates. Match counts were unavailable in the recorded summaries. A displayed zero may be rounded. Avoid inferring weakness, confidence, ownership or strength across modes from those percentages.

For example, [Teshar](https://swarena.gg/monster/teshar) shows 0.01% play and 35% wins in this snapshot. A [Giants farming guide](https://www.sw-database.com/teshar) values that same member for clearing waves and damaging the boss. Treat that as a lead to test farming, with clear time and success rate as the measures. A guide is a qualitative assessment. One low-use color cannot condemn a family.

| Observation | Investigation | First decision |
|---|---|---|
| Strong in one mode or matchup | Swap in an equal-grade alternative on the same team. Repeat against a practical counter. | Preserve the standout when the swap costs something meaningful and an answer works. |
| Rare or weak in arena | Check farming, bosses, campaign progression, manual timing, team requirements and availability. | Leave the member ungraded until a relevant comparison exists. |
| Loses its intended slot in every tested matchup | Check targeting, AI sequence, dead conditions, stat scaling and ability order before coefficients. Include a cheaper replacement. | Repair the smallest failure. Retest its best case and the counter. |
| Wins across unrelated jobs or beats its intended counter | Measure action denial, repeated resets, protection uptime and free turns. | Keep the memorable cast. Open a response window, narrow a trigger or cap repetition first. |
| Several elements fail in the same way | Isolate shared moves and scaling. Check all five in their intended jobs. | Change a shared rule only with shared evidence. Retest the strongest sibling too. |

**Our first review queue.** Filter the viewer by 5★ and High / low score. Of 115 existing kits in the proposed five-star group, nine fall outside the earlier arena diagnostic range. The [prior test](VERIFICATION.md#member-balance-and-family-atlas) used awakened six-star teams, independent of proposed recruitment stars. Six high scores involve party protection. Investigate overlap before lowering healing globally. Light Feral Worgen scored 32.29% and Wind Grove Hippogryph 75.52%. The former needs a test of setup time, the latter a measurement of how much of the second shield actually absorbs damage. Each of the nine has a separate test in the viewer.

For any balance decision, compare the original and proposed spell under the same seeds, allies, gear, opponents and sides. Include a stronger and a cheaper substitute, the best matchup, its counter and a second mode. Check both forms and training extremes. Record patch, sample size, uncertainty, turn logs and the tradeoff. Repeat on fresh seeds before promoting a change. Do not optimize every unit toward a 50% average.

## Reading and maintaining the map

Run from the repository root with the existing atlas and local SWARFARM cache.

```powershell
python tools/roster-map/design/cousins.py path/to/Legends-150.sqlite --cache _work/sw-index
```

The builder reads the atlas in read-only mode, applies the proposed grade views in memory and regenerates Legends-Cousins.sqlite and Legends-Cousins.html alongside it. Use `--out` to select a different output directory. Edit the source registers, as rebuilding replaces the generated comparison files. The original atlas retains its earlier silhouette and role comparisons. Use this map for grade and spell review.

* **anchors** records a proposed experiment and a specific skill per family. The two reserves are outside the 150. **comparisons** records the proposed grade, peer, reason and earlier atlas kit. A repeated peer counts once in external statistics. **study** holds reviewed individual spell proposals. A missing study means the member still needs kit design.
* **reference_member** uses base natural stars and first awakening where available. **reference_spell** includes slot, hit count, flags and cooldowns. **reference_effect** keeps individual effect rows, raw chances and quantities. Conditional alternatives can share a tag. Only selected turn tags have a duration column. Never sum conditional rows or assume a raw zero means an effect cannot land. Verify the linked skill text and upgrade order. For instance, Angela S2 lists a 20% shield in the description while the export's shield quantity is 15.
* **arena39** is keyed by reference member. Counts of comparisons with an observation can exceed the number of observed units. Links may display a later season. The atlas score is a separate local team result.

```sql
SELECT c.family, c.element, c.stars, c.peer, c.atlas_signature, c.atlas_score_pct,
       r.name AS spell_reference, s.name AS spell, s.base_cd, s.trained_cd, t.trial
FROM comparisons c
JOIN study t USING (family, element)
JOIN reference_member r ON r.id=t.donor_id
JOIN reference_spell s ON s.member_id=r.id AND s.skill_id=t.skill_id
WHERE c.stars=5 AND c.atlas_band IN ('Low','High')
ORDER BY c.atlas_score_pct;
```
