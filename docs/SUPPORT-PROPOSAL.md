# Support, buffs and debuffs: audit and proposal

Status: **decided on 19 December 2026 and built the same day, with changes.** What was built, and where it differs from this proposal, is in [the product specification](PRODUCT-SPEC.md#support-package--19-december-2026). The main change: Support and the stat base belong to each member, not to ten whole families. The text below is the proposal as Nico read it.

Original status: proposal, 19 December 2026. Nico: "with 100 families, we've missed the mark then. Support classes should be healing, debuffing, and buffing. Any meta summoner game (be it Summoners War, Raid Shadow Legends, etc) has said mechanics. It's part of the basic turn based package. Please see all buffs/debuffs we do have, study the wider internet, and come back with a proposal."

## 1. What we have

Seventeen effects that sit on a unit for a number of turns, counted from `Battle.cs` and `Scaling.cs`. Durations are two turns unless a move says otherwise. Nothing stacks: a second application only refreshes the time.

| Kind | Effect | What it does | Notes |
|---|---|---|---|
| Buff | Power | Attack +50% | |
| Buff | Guard | Defence +60% | |
| Buff | Haste | Speed +30% | |
| Buff | Focus | Critical chance +30 | |
| Buff | Immunity | Blocks every debuff | |
| Buff | Regen | Heals 12.5% of health on its turn | |
| Buff | Invincible | Takes no damage | In the rules, but **no move gives it** |
| Debuff | Weak | Attack −45% | |
| Debuff | Break | Defence −65% | |
| Debuff | Slow | Speed −29% | |
| Debuff | Poison | Loses 8.3% of health on its turn | One at a time |
| Debuff | Heal Block | Cannot be healed | |
| Debuff | Stun, Freeze, Sleep | Loses its turn. Sleep ends on damage | **Cooldowns keep running** while held |
| Debuff | Silence | Basic attack only | |
| Debuff | Provoke | Basic attack only, at a forced target | The target is the first Guard on the other side, **not whoever provoked** |

Instant effects, which leave nothing on the unit: heal, shield, cleanse all debuffs, strip all buffs and the shield, push or drain the attack bar, add a turn to an enemy cooldown, revive. Rune sets add lifesteal, a counterattack chance, an extra turn chance and a stun chance. Accuracy against resistance decides whether a debuff lands, with a floor of 15% to resist.

## 2. Who brings it

Counted over the 500 members (100 families in five elements) from `families.txt` and `branches.txt`.

| Role | Families | Members who help allies | What they do for allies |
|---|---:|---:|---|
| Guard | 31 | 79 of 155 | 56 members have a party buff as their second skill (Guard, Roar, Rally, Shield). 42 raise party defence as a rider on a damage signature (Bastion). |
| Hunter | 27 | 27 of 135 | They have a party buff as their second skill (Howl, Rally, Roar). |
| Mage | 13 | 0 of 65 | **Nothing.** Every skill of all 65 members is damage or a debuff. |
| Hex | 19 | 1 of 95 | **Nothing**, but for one member with Bastion. Every other skill is damage or a debuff. |
| Healer | 10 | 50 of 50 | All heal, cleanse, give regen or immunity, or revive. **None gives a stat buff.** |

That is the miss:

- **No family is a buffer.** Every stat buff in the game is the side skill of a bruiser. There is no unit you bring because it makes the others stronger.
- **Healers only heal.** A healer cannot raise attack, speed or defence, protect one ally, or do anything to the enemy.
- **343 of 500 members give their allies nothing at all**: every Mage, all but one Hex, 108 of 135 Hunters and 76 of 155 Guards.
- **Debuffs are present but shallow.** Attack, defence and speed down, poison, heal block, three kinds of lost turn, silence and provoke are spread over many members. What is missing are the debuffs that make a debuffer a specialist (section 3).
- **Only four buffs matter in practice**: attack, defence, speed and critical chance, plus immunity and regen from healers.

## 3. What the genre has

Read from the official Raid: Shadow Legends effect list and the Summoners War wiki's ability page (sources at the end). "Us" is today.

| Effect | Summoners War | Raid | Us |
|---|---|---|---|
| Attack, defence, speed up | 50%, 70%, 30% | 25/50%, 30/60%, 15/30% | yes |
| Critical chance up | 30% | 15/30% | yes |
| Critical damage up | – | 15/30% | **no** |
| Critical resist up | 50% | – | **no** |
| Accuracy or resistance up | – | 25/50% each | **no** |
| Heal over time | 15% | 7.5/15% | yes, 12.5% |
| Immunity (block debuffs) | yes | yes | yes |
| Invincible (block damage) | yes | yes | in rules, unused |
| Shield | yes | yes | yes, as a number |
| Endure / Unkillable (cannot drop below 1) | yes | yes | **no** |
| Counterattack | 75% of attack | 75% of the basic | rune set and bosses only |
| Reflect damage | 30% | 15/30% | **no** |
| Defend / Ally Protection (take an ally's damage) | 50% | 25/50% | **no** |
| Protect Soul / Revive on Death | revive at 30% | revive at 30% | **no** |
| Threat / Taunt (must be targeted) | yes | yes | **no** |
| Damage taken down (Strengthen) | – | 15/25% | **no** |
| Veil (cannot be targeted) | – | yes | no |
| Attack, defence, speed down | 50%, 70%, 30% | two tiers | yes |
| Glancing chance up / accuracy down | +50% glancing | −25/50% accuracy | **no** |
| Critical chance or damage down | – | 15/30%, 15/25% | **no** |
| Continuous damage | 5% a turn, stacks | poison 2.5/5%, stacks | 8.3%, one only |
| HP Burn (hurts the whole team) | – | 3% each | no |
| Heal block | yes | 50/100% | yes |
| Buff block | yes | yes | **no** |
| Bomb (delayed, ignores defence) | yes, also stuns | yes | **no** |
| Brand / Weaken (takes more damage) | +25% | +15/25% | **no** |
| Oblivion / block passives | yes | – | **no** |
| Silence (block cooldown skills) | yes | yes | yes |
| Provoke | at whoever applied it | at whoever applied it | at any Guard |
| Stun, freeze, sleep | cooldowns paused | cooldowns paused | cooldowns run |
| Fear (half the time the skill fails) | – | yes | no |
| Leech (attackers heal off the target) | – | 18% | no |
| Resistance down | – | 25/50% | no |
| Block revive | – | yes | no |
| Attack bar up or down | yes | yes | yes |
| Strip buffs, cleanse debuffs | yes | yes | yes, all at once |
| Steal buffs, move debuffs to the enemy | yes | yes | **no** |
| Lengthen or shorten effects | yes | yes | **no** |
| Lower an ally's cooldowns | yes | yes | **no** |

Both games also build their support units the same way, which the Summoners War guides state plainly: a debuffer breaks defence so the attacker hits harder, a support gives immunity or cleanses so the attackers work safely, and a stripper moves before the debuffer so immunity is gone first. Supports there carry buffs, attack-bar pushes, cleanses and heals in the same kit.

## 4. Proposal

Four parts. Each can be approved alone. All numbers would be provisional tuning.

### 4.1 Fix four rules that differ from the genre

1. **Provoke points at the provoker.** A provoked unit must use its basic on whoever provoked it. Today it picks any Guard, so provoking with a non-Guard does not protect anyone.
2. **A lost turn pauses cooldowns.** Stun, freeze and sleep stop the held unit's cooldowns from running, as in both games. Today a stunned unit wakes with its skills ready, which makes crowd control weaker than it looks.
3. **Poison stacks, to three.** Each application is its own poison, so a poisoner is worth bringing against a boss.
4. **A glancing hit cannot land a debuff.** This is the Summoners War rule. It gives the element triangle and the new Blind (below) real weight.

### 4.2 Twelve new effects, and one we already have unused

| Kind | Effect | What it does | Counter to it |
|---|---|---|---|
| Buff | Fury | Critical damage +30% | strip |
| Buff | Endure | Cannot drop below 1 health | strip, or outlast it |
| Buff | Defend | The giver takes half the damage aimed at this ally | kill the giver |
| Buff | Counter | Answers each attack with its basic at 75% | lost-turn effects, big single hits |
| Buff | Reflect | Sends 30% of damage taken back | strip, damage over time |
| Buff | Soul Ward | Dies and stands up again at 30% health, once | strip, heal block |
| Buff | Threat | Single-target attacks must go to this unit | area attacks |
| Buff | Invincible | Takes no damage (already in the rules) | strip, wait |
| Debuff | Blind | Its hits glance half the time | cleanse, immunity |
| Debuff | Brand | Takes 25% more damage | cleanse |
| Debuff | Buff Block | Cannot receive buffs | cleanse |
| Debuff | Bomb | After two turns: damage that ignores defence, and a stun | cleanse before it goes off |
| Debuff | Oblivion | Its passive and its fourth-slot passive stop working | cleanse |

Left for a later round because they add less: critical resist, accuracy and resistance buffs, damage-taken-down, veil, fear, leech, HP burn, resistance down, block revive.

Five new instant effects: steal a buff, move your side's debuffs onto the enemy, lengthen your side's buffs by a turn, lengthen the enemy's debuffs by a turn, lower allies' cooldowns by one.

### 4.3 Roles: a Support role, and wider healer and hex kits

- **A sixth role, Support: ten families whose job is to make the others stronger.** Moved from the two largest roles, picked for what the creature already is. Proposed: Plains Kodo, Winged Battleguard, Scale Warden, Timbermaw, Reef Myrmidon, Jungle Silverback (from Guard) and Centaur Skirmisher, Farstrider, Laughing Hyena, Corsair (from Hunter). The roster becomes Guard 25, Hunter 23, Hex 19, Mage 13, Healer 10, Support 10.
- **Healers buff too.** Each of the ten healer families gets one of the new buff moves as a second skill on two of its elements, so a healer is a reason to win and not only a reason not to lose.
- **Hex gets the specialist debuffs.** Blind, Brand, Buff Block, Bomb and Oblivion go to Hex families as alternates, with the steal and transfer effects. A hexer then does something no Guard's side skill does.
- **Mages get one utility each.** Each mage family gets Brand or Buff Block on one element, so a mage sets up the kill and does not only deal it.
- **Rarity follows the fourth-slot rule in spirit.** The strongest of these (Invincible, Soul Ward, Endure for the party, Oblivion, steal) go to natural 4-star families and up, or to Light and Dark members of 3-star families. Fury, Blind, Brand, Threat and the cooldown push can go lower.

Target after the change, against today:

| Measure over 500 members | Today | Target |
|---|---:|---:|
| Members who give allies anything | 157 | 230 or more |
| Members whose main job is buffing | 0 | 50 (the Support role) |
| Healers who also buff | 0 of 50 | 20 of 50 |
| Hex and Mage members with a specialist debuff | 0 of 160 | 60 or more |
| Different buffs a party can hold | 6 | 14 |
| Different debuffs | 10 | 15 |

### 4.4 Sixteen new moves to carry them

Names are working names.

| Slot | Move | Effect | Goes to |
|---|---|---|---|
| S2 | Embolden | Party Fury for 2 turns | Support, Healer |
| S2 | Aegis | Defend the weakest ally for 2 turns, small shield on it | Support, Guard |
| S2 | Riposte | Party Counter until each has answered once | Support |
| S2 | Mirror | Party Reflect for 2 turns | Support, Guard |
| S2 | Quicken | Allies' cooldowns −1, attack bar +15% | Support, Healer |
| S2 | Prolong | Lengthen every ally buff by a turn, small heal | Healer |
| S2 | Blind | One foe struck and blinded for 2 turns | Hex, Hunter |
| S2 | Brand | One foe struck and branded for 2 turns | Hex, Mage |
| S2 | Hush | All foes buff-blocked for 2 turns | Hex, Mage |
| S3 | Stand Fast | Party Endure for 1 turn and a shield | Support |
| S3 | Soul Ward | One ally warded for 3 turns and healed | Healer, Support |
| S3 | War Song | Party attack and speed up, Threat on the singer | Support |
| S3 | Sanctuary | Party Invincible for 1 turn, long cooldown | Healer (4-star and up) |
| S3 | Time Bomb | A bomb on every foe | Hex |
| S3 | Forget | Strip one foe and give it Oblivion for 2 turns | Hex |
| S3 | Thieve | Take up to two buffs from each foe for the party | Hex (4-star and up) |

## 5. What building it takes

| Part | Work | Risk |
|---|---|---|
| 4.1 rule fixes | Small changes in `Battle.cs`, a unit test each | They change balance: stun gets stronger, provoke gets useful. The low-power batch and the journey must still pass. |
| 4.2 effects | Twelve new entries in the effect list, each with its rule, a unit test and a plate icon. The plate icons come from the player's own client data, as today's do, so no new art. | The enemy AI must learn when to use and when to strip them. |
| 4.3 roles | A new role in `families.txt`, new rows in `branches.txt`, the party builder and the AI's use of buffs | It changes the kit of units players already own. No save changes, since a kit is read from family and element. |
| 4.4 moves | Sixteen rules, AI choices and tests | **Each move needs an icon painting.** The alternates' icons live on painted sheets. I cannot paint new tiles. Either the moves borrow client spell icons, as the plate icons do, or Nico supplies paintings. |
| Casts | Under the one-move-one-look rule every family that takes a move needs its own cast. About 60 placements means about 60 casts. | I build these alone now, a few per sitting. |

Suggested order: 4.1 and 4.2 first (rules and tests only, visible at once on the plates), then 4.3 with 4.4 for the ten Support families and the ten Healer families, then Hex and Mage.

## 6. Decisions for Nico

1. A sixth Support role by moving ten families, or keep five roles and spread the buffs through existing kits?
2. The first tranche of effects: the twelve in 4.2, or a different cut?
3. The two balance changes in 4.1: cooldowns pause while stunned, and provoke points at the provoker. Yes to both?
4. Icons for sixteen new moves: borrow client spell icons, or wait for paintings?

## Sources

- [Raid: Shadow Legends, official list of buffs and debuffs (Plarium)](https://plariumplay-support.plarium.com/hc/en-us/articles/8032334929052-List-of-Buffs-and-Debuffs)
- [Summoners War Sky Arena wiki, Abilities: all buffs and debuffs with values](https://summonerswar.fandom.com/wiki/Abilities)
- [Summoners War monster role synergy guide (ludo.guide)](https://www.ludo.guide/guide/summoners-war/characters-builds/monster-role-synergy-guide)
- [HellHades, Raid buffs, debuffs and instant effects](https://hellhades.com/raid-shadow-legends-debuffs-buffs/)
