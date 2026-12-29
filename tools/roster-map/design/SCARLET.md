# Scarlet Monastery and natural grades by element

## Decisions and proposed details

Natural grade belongs to the **family and element together**. It is the grade at recruitment. Evolution changes current stars. Awakening, equipment and skins never change natural grade. Most families can use a default. Author exceptions individually where the move and counterplay justify the cost. A rare color alone does not justify another star.

| Family | Reference | Fire | Water | Wind | Light | Dark |
|---|---|---:|---:|---:|---:|---:|
| Scarlet Inquisitor | High Inquisitor Whitemane | 5★ | 5★ | 5★ | 5★ | 5★ |
| Scarlet Commander | Scarlet Commander Mograine | 4★ | 4★ | 4★ | 5★ | 5★ |
| Scarlet Champion | Herod | 4★ | 4★ | 4★ | 4★ | 4★ |

Whitemane and Herod have fixed grades across all five elements. Mograine has exactly two natural five-stars. **Light and Dark are the provisional choices.** The other three retain the complete protection mechanic. Allow premium Fire, Water or Wind siblings elsewhere. The [armor register](ARMOR.md) records the shared monastery wardrobe and distinct source weapons.

See the [same-grade review](../../../docs/FAMILY-REFERENCES.md) and [individual spell trials](studies.psv) for the 15 comparison moves. The two-turn Wind area Sleep experiment is pending alongside the one-turn baseline below.

## Combat direction for review

### Whitemane · Five natural five-stars

The common thread is the Inquisitor's staff, her casting pose and **Censure**, a single-target basic that attempts ATK down. The [Wind Desert Queen, Hathor](https://swarfarm.com/api/v2/monsters/942/) informs one control specialist. The earlier Hell Lady comparison describes the live kit. Only two proposed siblings can inflict Sleep. Only one can put a whole team to sleep.

The following builds are proposed under the [family role rules](../../../docs/FAMILY-ROLES.md). A shared basic uses the member's own strike formula. Use the corresponding attack, HP or DEF investment for damage. Increased stats do not increase Sleep duration or grant extra control attempts.

| Element | Stat and team job | Second move | Signature and reason to choose her | What she gives up |
|---|---|---|---|---|
| Fire | ATK striker · burst and healing denial | Accuse | **Sentence of Flame** delivers a heavy single-target strike with a bonus against an unbuffed enemy and attempts two turns of Heal Block. Strip first or burst immediately when an ally already stripped. | She needs a kill window. Shield the target or cleanse Heal Block. She cannot delay a turn. |
| Water | HP healer · team cleanse | Absolution | **Sanctuary** cleanses the team and restores HP to each ally who lost a debuff. Hold it until poison or curses land. | Limited recovery into raw damage. Force the cleanse early. She cannot revive a fallen ally. |
| Wind | ATK controller · speed and accuracy priority | Accuse | **Hush the Cathedral** attempts one turn of Sleep on each enemy without damage. Reduce the selected enemy's bar by 30 points only if it falls asleep. Stop an opening rush. | Five turns of rest. Check immunity and resistance per foe. An awake cleanser can undo the opening. She gives up Fire's burst. |
| Light | DEF protector · recovery and revival | Absolution | **Arise** begins a visible channel over one fallen ally. If uninterrupted at the start of her next turn, return that ally at 30% max HP and zero bar. Until the first death, protect a vulnerable ally with Absolution. | Once per wave. No free turn or built-in protection during the channel. Interrupt, silence or defeat her. She cannot cleanse the whole party. |
| Dark | HP bruiser · sustained damage and isolation | Accuse | **Private Confession** attempts two turns of Sleep on one chosen enemy without damage. Her passive adds an own-max-HP damage bonus to Censure against an awake foe while a different enemy sleeps. Isolate the healer, then keep hitting the carry. | Four turns of rest. No area control or bar drain. Cleanse or wake the sleeper to remove her bonus. Against a lone foe she relies on normal HP scaling. |

**Accuse** attempts to strip one buff from one foe without dealing damage. **Absolution** cleanses one debuff from one ally and gives a small shield using support stock (own max HP for Water, 11 × DEF for Light). Water's team heal uses her own max HP. Light's revival percentage remains fixed. Both moves are useful when the signature has no valid target. Preserve the split through awakening, passives and fourth slots. No other move grants Sleep. Keep resurrection exclusive to Light. The three non-sleeping members must earn their place even against a sleep-immune encounter.

**Playtest the choice.** With the same allies against a protected healer and carry, Fire should be the stronger choice for an immediate kill after a teammate strips. Dark should earn the slot in a longer fight where she can stay alive and isolate the healer. Measure priority kills before the first heal, then damage dealt through three enemy attacks. Compare Water and Light against repeated curses and a single lethal hit. Record successful cleanses and whether a revived ally survives to act.

Against a fast enemy team with a cleanser, Wind can gamble on stopping all three. Dark can isolate the cleanser for longer while allies focus another enemy. A damaging whirlwind can wake either one's targets. Compare manual targeting and auto behavior with Herod on the team. Test immunity, early wake-up, interrupted resurrection and the cost of a wasted signature. Check each element before and after awakening. Sibling value depends on the matchup, not a fixed ordering of strength.

**Mograine.** Every sibling can protect a named ally with his mace. Fire retaliates once when the guarded ally takes a hit. Water cleanses the guarded ally. Wind advances the guarded ally after the first interception. Light may intercept one lethal hit for the ward at real cost to his own HP. Dark may bank intercepted damage for a capped, single-target riposte on his next action. Break the guard or control the Commander before he acts. Verify both premium variants are worthwhile without Whitemane.

**Herod.** All five remain natural four-stars. Try a specialist family where all five can earn the damage slot. Compare a finisher against a wounded target, a shield breaker, repeated hits against a boss, a retaliation after being struck and an opening sweep that sets up allied damage. Require a different best target, partner or moment to commit in each case. Plant the feet, draw the two-handed axe back past the single shoulder and telegraph the whirlwind. An opponent can control him before it resolves. Allow different secondary payoffs without making any color a five-star. Spinning immediately can wake the entire enemy side. With Wind or Dark, wait for the sleeping foe to lose a turn or deliberately trade control for a kill. With Light, he can attack during her channel.

All skill names, values, element assignments within the split, counters and animation beats above are proposals. None are running in combat yet.

## Grade rules for implementation

- Resolve a member's grade once from its family default and element override. Check the same result in recruitment, guaranteed grants, previews, discovery, rarity gates and rewards. Keep IDs and existing investment stable. A natural grade is independent of an owned unit's current stars.
- For scrolls draw the published grade first, then choose uniformly among eligible **members** of that grade and scroll's schools. Never roll an ineligible element and silently change the grade. A family with one eligible sibling gets one entry. A family with three gets three. Reject empty advertised pools before shipping. Normal 3★ and Arcane or Lunar 4★–5★ surges still use the actual result.
- Keep one family row per selected element in the journal. Sort by that member's natural stars. When the player switches element, keep the selected family and update the grade, sources and position. Use the member's grade to determine fourth-skill eligibility and rare effects. Preserve the Human Warrior exception and starter trio.
- Test one deliberate 3★/4★ split and one 4★/5★ split outside the trio. Make at least one premium sibling a standard element. The planning view tries a Wind 4★ Dwarf Rifleman with a second interrupt opportunity and a Fire 5★ Ogre Magus whose echo can change target after a kill. Both are optional test cases. Never increase the count merely to mimic the reference distribution.
- For each split show the five natural grades, the five jobs, one practical counter per premium sibling and the reason each cheaper sibling remains useful. Test natural-grade acquisition and equal-investment performance separately.

## What fits in 150

The prior plan already includes the Scarlet Inquisitor. The other two need seats. The optional [member review](grade-review.sql) models a 150-family scenario with Arakkoa and Warp Stalker deferred because both require later-client extraction. Their designs are retained. No existing character, save, or roster row is removed. This is a planning choice pending review. The unchanged 150-family comparison remains available as `grade_review`.

In this scenario, `member_grade_review` applies the three Scarlet rows and two trial splits. Use `scroll_member_review` to audit legal outcomes and probabilities. The star mix and named-unit odds must be counted from eligible members rather than multiplying family totals by five.
