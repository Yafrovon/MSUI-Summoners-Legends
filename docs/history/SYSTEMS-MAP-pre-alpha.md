> Later correction (2026-09-04): family identity includes race, sex and class; sex is not merely cosmetic. Player-facing names are authored archetypes (Human Fighter, Orc Brute), not raw class labels. See [FAMILY-SEMANTIC-PLAN.md](FAMILY-SEMANTIC-PLAN.md). Earlier C05/race-class-only statements below are superseded.

# Semantic systems map — Summoners War vs. Scrolls & Slots

> Approval update: [ALPHA-SPEC.md](ALPHA-SPEC.md) is the consolidated baseline approved after C01–C40, including Heroic naming, optional fifth skills, armor parity and fallible co-op helpers. Earlier pending language below is historical. [IMPLEMENTATION-STATUS.md](IMPLEMENTATION-STATUS.md) separates source foundations from playable completion.

Reference document and implementation snapshot. Standing direction is in
`docs/DIRECTION.md`; Nico's explicit alpha answers in
[ALPHA-DECISIONS.md](ALPHA-DECISIONS.md) supersede conflicting older conclusions.
[ALPHA-QUESTIONS.md](ALPHA-QUESTIONS.md) contains pending proposals, not decisions.

## Alpha revision notice — 2026-09-04

This map is NOT a fully reconciled v1.0 specification yet. Preserve its observed
implementation gaps, but apply these accepted target changes before planning:

- Arena and Trial of Ascension are required, alongside raids, shops and the full
  collection/gear/progression loop. They are not candidates for silent removal.
- Gems are included. Grindstone scope, sockets and full reappraisal are distinct
  decisions. Old claims that raid rewards are pointless because gems are excluded
  are superseded, not reasons to invent unrelated reward systems.
- Family means race + class; elemental members express specs, with L/D hybrids.
  Shared skill backbones replace identical-slots/slot-3-only constraints. Passives
  and mixed natural grades are allowed. Existing data validation predates this.
- Level caps are 10/20/30/40/50/60. Evolution uses same-grade fodder, does not
  require max level and does not reset level. SW's old table is reference only.
- Vanilla 1.12, no player faction, Northshire and Valley of Trials starting homes,
  3D environments and actual FrameXML-associated art/red buttons are required.
- At least one playable continent; variable stage counts and gradual equipment
  slot introduction. Missing early accessories are allowed design, not automatically bugs.
- Innates may occur at every quality and are never guaranteed. Gear is individually
  equipped or in a large shared backpack; transfers initially cost nothing.
- Five 6-star/max-level units take weeks/many dozens of hours. Gold is favored but
  the exact economy/pity curves await confirmation. Mystical nat-5 base chance is
  0.5%, with pity and no duplicate protection.
- Reward/unlock milestones are included while narrative quests are deferred.

Source correction: many older SW statements below were recollection, including
some marked “certain”. Those labels are not proof. Source and version each
borrowed mechanic before implementation. Do not mix current/2A kits with early
kits. Research factual gaps independently; ask Nico about adaptation choices.

Historical rows below describe the pre-answer code/content snapshot. Accepted
target changes do not imply that code has changed or a system has shipped.

Ordered by the sequence a player meets each system. Every row that names a Summoners War
quantity carries its confidence inline. Every claim about our code carries a real path.

Written 2026-09-04 against the tree at `C:\Users\nico\Desktop\SuperUI-War`.

---

## How to read this

**Status**

| Status | Means |
|---|---|
| `SHIPPED` | Implemented and reachable by a player in the running build. |
| `PARTIAL` | Exists in `src/Game.Core` or `content/` but is incomplete, or is complete but not wired into `godot/scripts/`. |
| `ABSENT` | Does not exist. The "Where it lives" cell names the file it *would* live in, marked `(new)`. |
| `EXCLUDED` | An older exclusion: check ALPHA-DECISIONS.md first. The gem exclusion is revoked; artifacts and monetization remain outside the target. |

**Confidence on Summoners War facts** — `certain` / `likely` / `uncertain`, inline.
Absence of a marker was intended to mean certain, but is not evidence of verification.
Implementation requires a source and reference version. Quantities marked `unverified`
must not be treated as facts or hard-coded.

**A file path marked `(new)`** does not exist yet. Everything else was checked to exist.

**Element mapping.** Our five elements are fire, water, earth, light, dark
(`src/Game.Core/Domain.cs:3`). **Earth occupies the slot Summoners War calls Wind.**
Everywhere below, "Wind" in a Summoners War cell means "Earth" in ours.

**One structural note that dominates the whole map.** `GameContentLoader.Load`
(`src/Game.Core/GameContentLoader.cs`) reads and hard-validates nine content files and
exposes ten collections on `GameContent` (`src/Game.Core/ContentModels.cs:501-536`).
The Godot app consumes six of them. It never references `Effects`, `SkillKits` or
`Families`. So a large share of rows below read `PARTIAL — authored, validated, tested,
inert`. That is not the same problem as `ABSENT` and should not be planned as if it were.

---

## 1. Monsters & Acquisition

**The loop this closes in Summoners War.** Acquisition is the game's front door and its
gacha. Scrolls and stones convert into monsters; most are junk, and the junk is not waste
because it becomes evolution fodder and duplicate skill-ups. Four fully prepared monsters
go into the Fusion Hexagram to *guarantee* a natural 5★ the gacha would never give,
which is the free player's only deterministic path to the top of the roster.

**Our nearest Azeroth analogue.** The player's own vanilla 1.12 client is the monster
pool: creature families extracted from the client (`content/families/families.json`) with
five elemental members each, summoned rather than tamed. The word "Scrolls" in the game's
title currently has no mechanic behind it.

| # | Summoners War | What it does | Our equivalent | Status | Where it lives | Notes |
|---|---|---|---|---|---|---|
| 1 | Summonhenge | Single building where every scroll and stone is consumed; the summon animation telegraphs grade before reveal | None | `ABSENT` | `src/Game.Core/Summoning.cs` `(new)`; hub UI in `godot/scripts/GameApp.cs` | The 67 `Summon` hits in `godot/scripts` are the 3D `Summon` class = a rendered party member (`godot/scripts/World/WorldStage.cs`), a camera/selection concept, not an acquisition action |
| 2 | Tutorial starter monster | Scripted free monster so the player has a party before any pull | 5 hardcoded mock units | `PARTIAL` | `content/starter/starter-team.json` | Verified: exactly 5 units, one per element, `visual: null`, no skill kit, no family link. Read by `godot/scripts/GameApp.Roster.cs:22`. Which monster SW hands out and at what grade: `uncertain`, and it changed across eras |
| 3 | Unknown Scroll | Common ticket → natural 1★–3★. Never Light/Dark, never 4★/5★ | None | `ABSENT` | `src/Game.Core/Summoning.cs` `(new)` | Grade band 1★–3★ `certain`. The commonly cited 25/50/25 split is `unverified` |
| 4 | Mystical Scroll | Premium standard ticket → natural 3★–5★, full pool | None | `ABSENT` | `src/Game.Core/Summoning.cs` `(new)` | Band 3★–5★ `certain`. Rates (~91.5 / 8 / 0.5) `unverified` and changed over the game's life. Whether Light/Dark can appear at all: `unverified` |
| 5 | Elemental scrolls (Fire/Water/Wind) | Attribute-locked Mystical Scroll | None | `ABSENT` | `src/Game.Core/Summoning.cs` `(new)` | For us these become Fire / Water / **Earth** scrolls. No Light/Dark member of this family exists |
| 6 | Light & Darkness Scroll | Guarantees a Light or Dark monster — the only reliable route to the rarest pair | None | `ABSENT` | `src/Game.Core/Summoning.cs` `(new)` | Band `likely` 3★–5★. Light-vs-Dark split `unverified` |
| 7 | Legendary Scroll | Guarantees natural 4★ or 5★ including Light/Dark; a milestone payout, not a farm | None | `ABSENT` | `src/Game.Core/Summoning.cs` `(new)` | 4★–5★ band `likely`. 5★ share (5–10%) `unverified` |
| 8 | Summoning Stones | Earned-not-bought ticket from arena/guild, drawing on its own restricted pool | None | `ABSENT` | `src/Game.Core/Summoning.cs` `(new)` | `uncertain` that the currency exists under this name and that its pool is genuinely disjoint. Structurally the most worth copying, because it is earned |
| 9 | Social Summon | Free low-grade summon paid with friend points | None | `EXCLUDED` | — | A social-graph retention hook. Single-player WoW-asset game has no use for it |
| 10 | Monster families | A family is one creature in five elemental variants sharing one kit shape | 9 families, 45 members, exactly 5 per family one per element | `PARTIAL` | `content/families/families.json`; loader `src/Game.Core/GameContentLoader.cs:421-422` | Verified by parsing: 9 families, 45 members. Grade spread: 1×grade1, 3×grade2, 4×grade3, 1×grade4. **No natural 5★ family exists.** Never reachable in the build — `godot/scripts/` has zero references to `Families` |
| 11 | Natural grade 1★–5★ | The monster's innate rarity; never changes, gates everything | `NaturalGrade` field 1–5 | `PARTIAL` | `src/Game.Core/ContentModels.cs:461` | Authored and validated; drives the per-grade stat envelope in data. Nothing at runtime reads it — there is no owned-monster instance to carry it |
| 12 | Archetype (Attack / Defense / HP / Support) | Classifies a monster; later systems key off it | `FamilyArchetype` enum | `PARTIAL` | `src/Game.Core/Domain.cs:212`, field at `src/Game.Core/ContentModels.cs:462` | **Declared only.** Nothing reads it mechanically anywhere in `src/Game.Core` |
| 13 | Skill kit (3 actives + separate leader skill) | The monster's whole active kit | **4 actives** + separate leader skill | `PARTIAL` | `content/skills/skills.json`; four-slot rule at `src/Game.Core/GameContentLoader.cs:364-365` | Deliberate divergence, recorded in `docs/DIRECTION.md`: four WoW abilities read better than three. Verified: 45 kits × 4 = 180 skills. Slot 1 must be cooldown 0, slots 2–4 must not be |
| 14 | One kit shape per family | Family members share the skill shape, differing in effect/chance/multiplier | Same rule, with Light/Dark allowed to swap slot 3 only | `SHIPPED (content)` | `content/skills/skills.json` | e.g. warrior Light swaps slot 3 to "Retaliation", Dark to "Sweeping Strikes". The rule is in `docs/DIRECTION.md` |
| 15 | Leader skill | Flat team-wide bonus active only while that monster leads; never stacks | 25 leader skills on the 5 families of grade ≥ 3 | `PARTIAL` | `src/Game.Core/ContentModels.cs:419-427`; rule enforced at `src/Game.Core/GameContentLoader.cs:446-448` | All 25 are `allAllies`, 19–27%, over attack/maxHealth/defense/critRate/resistance/speed. `SameElement` exists in the enum (`src/Game.Core/Domain.cs`) and no content uses it. **Never applied to a team** — `src/Game.Core/Combat.cs` does not reference `LeaderSkillDefinition` |
| 16 | Duplicate feeding (skill-up) | Feeding an exact duplicate raises one random unmaxed skill by +1 | None | `ABSENT` | `src/Game.Core/MonsterProgression.cs` `(new)` | +1 per duplicate `certain`. Whether the skill chosen is random or player-picked: `likely` random, not certain |
| 17 | Devilmon | Universal skill-up food; the scarcest non-premium resource | None | `ABSENT` | `src/Game.Core/MonsterProgression.cs` `(new)` | One Devilmon = one skill level `certain`. Devilmon needed to max a nat-5★ (~10–12) `unverified`. Note our kits are 4 actives + leader, so any skill-up economy must be re-costed |
| 18 | Fusion Hexagram | Fixed recipes: 4 fully prepared monsters + mana → one otherwise-unobtainable monster | None | `ABSENT` | `src/Game.Core/Fusion.cs` `(new)` | 4 materials per recipe `likely`. 500,000 / 100,000 mana for 5★/4★ `unverified`. Recipe lists `unverified`. The single most important system in the acquisition section: it is the free player's guaranteed 5★ |
| 19 | Veromos (flagship 5★ fusion) | The named first-months goal every new player is pointed at | None | `ABSENT` | `content/fusion/recipes.json` `(new)` | 5★ Dark `likely`. Its four materials `unverified`. Worth naming because it shows the design intent: a *named goal* reachable by grinding |
| 20 | Secret Dungeon | Time-limited, shareable dungeon dropping one named monster's pieces | None | `ABSENT` | `content/zones/` + `src/Game.Core/Dungeons.cs` `(new)` | Stage count (~5), pieces per summon, open duration, entry limits: all `unverified`. Era note: direct monster drops were original; the pieces system came later |
| 21 | Monster Pieces | Per-monster shards; enough pieces = summon that monster outright, no RNG | None | `ABSENT` | `src/Game.Core/Summoning.cs` `(new)` | Post-launch system `likely`. Pieces required per monster `unverified`. This is SW's answer to gacha frustration and converts every points currency into roster power |
| 22 | Hall of Heroes | Monthly limited dungeon awarding copies of one specific monster | None | `ABSENT` | `content/zones/` `(new)` | Frequency (~monthly), entry limits, copies per clear: `unverified`. Existed to solve the duplicate problem for 3★/4★ monsters |
| 23 | Angelmon / Rainbowmon | Purpose-built EXP fodder; 5★ Rainbowmon doubles as evolution fodder | None | `ABSENT` | `src/Game.Core/MonsterProgression.cs` `(new)` | Rainbowmon grades (3★–5★) `likely`. EXP values `unverified`. **Their sources are the weakest recall in the whole reference** — no researcher could pin them down |
| 24 | Crystal purchase of scrolls | Real money → premium scrolls; the entire rate table exists to sell this | None | `EXCLUDED` | — | `docs/DIRECTION.md:15-16`. Consequence: scroll scarcity must be tuned for a paid-nothing player, not inherited |

**Blunt summary.** The 9 families, 45 members, 180 skills and 25 leader skills are
authored, schema-checked, unit-tested and **unreachable**. There is no
`MonsterInstance` / `OwnedUnit` record anywhere in `src/Game.Core` — `FamilyMember` is a
content definition and the player owns no collection of them. The roster screen iterates
the 5 mock units in `content/starter/starter-team.json`
(`godot/scripts/GameApp.Roster.cs:22-24`).

---

## 2. Progression & Campaign

**The loop this closes in Summoners War.** The campaign is the engine: energy converts
into mana, low-grade runes, essences, scrolls and farmable low-grade monsters. Three
difficulty tabs re-gate the same regions so a stage cleared in week one is still worth
auto-repeating in month six for fodder XP. The outputs are not the reward — they are the
raw material every other system consumes.

**Our nearest Azeroth analogue.** The Eastern Kingdoms world map from the player's own
client: click a zone, get a right-hand stage list. Elwynn/Northshire is the one built
zone; 49 more are placeholder shells waiting on their own region packs.

| # | Summoners War | What it does | Our equivalent | Status | Where it lives | Notes |
|---|---|---|---|---|---|---|
| 25 | Scenario campaign | Linear chain of regions, each a numbered stage list; the master key that unlocks nearly everything | 50 zones, one enabled | `PARTIAL` | `content/zones/zones.json`; count guarded 45–55 at `src/Game.Core/GameContentLoader.cs:173-174` | Verified: 50 zones, exactly one enabled (`elwynn-northshire`), enforced at `GameContentLoader.cs:285-286`. The other 49 are `placeholder-zone-NN` shells: 0 stages, 0 enemies, no boss, no loot pools |
| 26 | Region sequence (Garen Forest → Chiruka Remains) | ~12 regions in a fixed order, each unlocked by the previous | Continent map with zone highlight regions | `PARTIAL` | `godot/scripts/Ui/ContinentMap.cs`, `godot/scripts/GameApp.Scenario.cs` | SW region *order* `likely`; region count (12 original, Chiruka Remains added later) `likely`; ~7 stages per region `unverified`. Our map is shipped and uses the client's `WorldMapArea` windows and `{Zone}Highlight.blp` silhouettes, per `docs/DIRECTION.md` |
| 27 | Stages per region | Numbered list, 3–5 waves each, boss at the end | **18 stages per zone**, 3 waves × 3 enemies, stage 18 is a 1-wave boss | `SHIPPED` | `content/zones/stage-layout.json` (`scenario-standard-v1`); count enforced at `src/Game.Core/GameContentLoader.cs:144`, shape at `:145-163` | Deliberate divergence from SW's ~7. Stages 1–17 each target one gear slot in `GearSlots.All` order (`src/Game.Core/Domain.cs:36-54`); stage 18 has no target slot |
| 28 | Three difficulties (Normal / Hard / Hell) | Same stages re-gated; higher mana, better rune grades, better essences | Normal / Hard / Hell | `PARTIAL` | `src/Game.Core/Domain.cs:58-63`, `content/rules/difficulties.json` | Verified multipliers: ×1.0 / ×1.75 / ×2.75. **Hell is `enabled: false` and the loader *requires* it disabled** (`GameContentLoader.cs:108-109`); the UI hardcodes a disabled HELL button (`godot/scripts/GameApp.Scenario.cs:101`) |
| 29 | Per-region difficulty unlock | Hard needs the region cleared on Normal; Hell needs Hard | `CampaignProgress.CanEnter` — stage N needs N−1 on the same difficulty; Hard needs Normal 18; Hell needs Hard 18 | `PARTIAL` | `src/Game.Core/Progression.cs:17-36` | The rule is written and tested. **It is never applied in the game.** `CampaignProgress` is referenced only by `tests/Game.Core.Tests/CombatProgressionTests.cs`; `godot/scripts/` never instantiates it, so every stage row is clickable from a fresh boot (`godot/scripts/GameApp.Scenario.cs:115-153`) |
| 30 | Enemy power ramp | Enemy level rises with region index and stage number | `EnemyPower = zone.BaseEnemyPower + stage.PowerOffset` | `SHIPPED` | `src/Game.Core/GameContentLoader.cs:257` | Northshire: base 10, offsets 0,2,4…32 then 58 for the boss |
| 31 | Authored enemy rosters | Each stage has its own enemies | 12 authored stage enemies with `creatureTemplateId`, level range, rank, WoW display id, `familyId` (12/12 populated) | `SHIPPED` | `content/zones/zones.json`; validated `src/Game.Core/GameContentLoader.cs:290-330` | Enemy *stats* are not authored — see row 51 |
| 32 | Per-stage battle location | Each stage fought in a slightly different spot | 18 distinct `StageArenaReference`s with world XYZ + `viewYawDegrees` | `SHIPPED` | `src/Game.Core/ContentModels.cs:204-212`; distinctness enforced `GameContentLoader.cs:323-327` | This is `docs/DIRECTION.md` open item #2, done |
| 33 | Account level | Second gate running parallel to scenario progress; also raises energy cap | None | `ABSENT` | `src/Game.Core/Account.cs` `(new)` | SW thresholds are the weak point of recall: World Boss at 40 `likely`, Arena at 10–15 `likely`, both `unverified`. The energy-cap half is `EXCLUDED` anyway |
| 34 | Monster level & EXP | Level rises with battle EXP and with fed fodder; drives base stats | **Nothing** | `ABSENT` | `src/Game.Core/MonsterProgression.cs` `(new)` | **There is no level and no experience concept anywhere in the game domain.** Grepping `src/Game.Core` for `Level` returns only `ItemInstance.UpgradeLevel` and `EncounterUnitTemplate.LevelMin/LevelMax` (`src/Game.Core/ContentModels.cs:300-301`) — the *WoW client's* spawn levels, used only for `PowerScale` (`:311-313`). `Experience`/`Exp`: zero hits. See ranked gaps |
| 35 | Level cap by star grade (15/20/25/30/35/40) | Hard gate that paces the roster and unlocks Evolve | None | `ABSENT` | `src/Game.Core/MonsterProgression.cs` `(new)` | The 1★=15 … 6★=40 table is `certain` |
| 36 | Auto-battle + auto-repeat | Unattended farming; the most-used interaction in the game | None | `ABSENT` | `godot/scripts/GameApp.cs` | Battles are already auto-resolved (`src/Game.Core/Combat.cs`), so this is a UI loop, not a combat change. SW's repeat halts on energy, full inventory or a loss — with energy `EXCLUDED`, only the other two remain as limiters |
| 37 | Energy cost per run | The hard cap on daily farming; refillable with premium currency | None | `EXCLUDED` | — | `docs/DIRECTION.md:15-16`. `Stamina`: zero hits in `src/Game.Core`. **Load-bearing consequence:** every SW drop rate was tuned against an energy budget. Ported verbatim into an uncapped loop they will be far too generous |
| 38 | Faimon Volcano Hell (the XP farm) | One stage the community runs thousands of times; the campaign's endgame role | None (Hell disabled, no XP concept) | `ABSENT` | — | Named because it shows what a campaign is *for* after its story is spent. 8 energy per run `likely`, XP/mana per run `unverified` |
| 39 | First-clear rewards, stage stars, region completion rewards | Milestone payouts on top of drops | None | `ABSENT` | `src/Game.Core/Progression.cs` | Contents `unverified` |

---

## 3. Gear / Runes

**The loop this closes in Summoners War.** Runes are the central loop and the only
meaningful power curve after level and awakening: fight a floor → it drops runes → better
runes clear a deeper floor → which drops better runes. It is doubly closed on currency,
because almost every drop is fodder sold for mana, and mana is exactly what upgrading the
keepers consumes. Farming funds its own refinement.

**Our nearest Azeroth analogue.** The WoW paper doll. Instead of 6 numbered rune slots we
have 17 equipment slots with real vanilla items pulled from the client's `item_template`,
main stats restricted per slot the way SW restricts them per rune slot.

| # | Summoners War | What it does | Our equivalent | Status | Where it lives | Notes |
|---|---|---|---|---|---|---|
| 40 | Rune (item) | Stat-only equipment; carries no skill, no element | `ItemInstance` — stat-only, no element | `SHIPPED` | `src/Game.Core/Gear.cs:3-30` (instance), `src/Game.Core/Domain.cs:253-262` (definition) | `ItemsNeverStoreAnElement()` is an enforced test; visual element comes from the wearer |
| 41 | 6 rune slots, one rune each | Set-bonus counting happens across these six | **17 gear slots** | `SHIPPED` | `src/Game.Core/Domain.cs:13-32`, ordered list `:36-54` | Head, Shoulder, Chest, Wrist, Hands, Waist, Legs, Feet, Back, Tabard, Neck, Ring1, Ring2, Trinket1, Trinket2, MainHand, OffHand. Deliberate WoW divergence |
| 42 | Odd slots 1/3/5 — fixed main stat | Slot 1 flat ATK, 3 flat DEF, 5 flat HP, invariant | Per-slot allowed main stats | `SHIPPED` | `content/rules/gear-roll-tables.json` `slots.*.allowedMainStats` | Verified: head→`hit` only; chest/legs→`hitPoints`; back→`speed`; hands/mainHand→`attackPower`; shoulder/feet/offHand→`defense` |
| 43 | Even slots 2/4/6 — rolled main stat | Slot 2 is the only SPD source, 4 the only CRIT source, 6 the only ACC/RES source; the biggest build decision | Multi-option slots: wrist/waist/tabard→the three percent stats; neck→7 options; rings→critRate/critDamage/atk%; trinkets→hit/resistance/hp% | `SHIPPED` | `content/rules/gear-roll-tables.json` | We reproduce the *shape* (scarce stats concentrated in specific slots) across 17 slots rather than 3 |
| 44 | Rune grade 1★–6★ | Sets the main-stat ceiling and the size of every substat roll | 1–6 stars per item | `SHIPPED` | `src/Game.Core/Gear.cs:9`, range enforced at `:145`; roll tables have one value per star in `content/rules/gear-roll-tables.json` (`initialMin/Max`, `mainBase`, `mainUpgrade` `ByStars`, 6 entries each) | Verified |
| 45 | Rune quality (Normal/Magic/Rare/Hero/Legend) | Sets **only** how many substats the rune has at drop: 0/1/2/3/4 | Common/Uncommon/Rare/Epic/Legendary → 0/1/2/3/4 | `SHIPPED` | `src/Game.Core/Domain.cs:65-84`, mirrored in `content/rules/gear-roll-tables.json` `qualityStartingSubstats` | **We match SW exactly.** Note the corrected fact: quality does NOT set roll ranges — *grade* does. So a Normal-quality 6★ is not automatically worse per roll, and 6★ Hero runes are kept routinely. Model quality as a distribution advantage, not a tier gate |
| 46 | Substats (max 4, no duplicate of the main stat) | Where most of a good rune's value sits | Max 4 substats, main stat excluded from the pool | `SHIPPED` | `src/Game.Core/Gear.cs:84-113`; `maximumSubstats: 4` in `content/rules/gear-roll-tables.json` | All 17 slots allow 9–11 of the 11 substats |
| 47 | 11 substat kinds | flat/% HP, ATK, DEF + SPD, CR, CD, ACC, RES | Same 11: AttackPower, AttackPowerPercent, HitPoints, HitPointsPercent, Defense, DefensePercent, Speed, CritRate, CritDamage, Hit, Resistance | `SHIPPED` | `src/Game.Core/Domain.cs:87-100` | 1:1 with SW's pool. "Hit" is our name for Accuracy |
| 48 | Upgrade +0 → +15, substat rolls at +3/+6/+9/+12 | Four roll events; each adds a missing substat or stacks onto an existing one. +15 raises main stat only | **+0 → +12**, milestones +3/+6/+9/+12 | `SHIPPED` | `src/Game.Core/Gear.cs:71-137`; `maximumUpgradeLevel: 12`, `upgradeMilestones: [3,6,9,12]` in `content/rules/gear-roll-tables.json` | Divergence: our cap is +12, so the last milestone *is* the cap. SW keeps three more levels of pure main-stat gain after the last roll. Ours gains `MainUpgrade` every level (`Gear.cs:118-122`), which SW also does |
| 49 | Upgrade failure | **Removed from the live game.** Since v8.0.0 (2023-06-30) power-up cannot fail: pick a target of 3/6/9/12/15, pay a fixed mana price by grade, done | No failure | `SHIPPED (matches current SW)` | `src/Game.Core/Gear.cs:71-137` | Com2uS's own dev note: the fun is "checking which sub-properties have been enhanced", not success/failure. **Legacy only, do not build against:** pre-v8 failure began at +3→+4 (not +5), consumed mana only, never destroyed or downgraded the rune; the per-level curve was never officially published and community tables (~85% at +4 → ~25–30% at +15) are `unverified` |
| 50 | Main-stat ceilings at 6★ +15 | The numbers every stat calculator is built on | Our own much smaller table | `SHIPPED (different numbers)` | `content/rules/gear-roll-tables.json` `stats.*.mainBaseByStars` / `mainUpgradeByStars` | SW's confirmed 6★ +15 table: HP% 63, ATK% 63, DEF% 63, SPD 42, CR 58, CD 80, ACC 64, RES 64, flat HP 2448, flat ATK 160, flat DEF 160. **There is no per-grade multiplier** — each stat has its own irregular curve; implement as data, never as `6★ value × coefficient`. Ours is a different scale entirely: e.g. speed 6★ is `mainBase 8 + 12×1 = 20` at +12 |
| 51 | Substat roll sizes at 6★ | Roll magnitude is set by grade, not quality | `initialMinByStars` / `initialMaxByStars` per stat | `SHIPPED (different numbers)` | `content/rules/gear-roll-tables.json` | SW 6★ per-roll **maxima confirmed**: SPD +6, CR +6, CD +7, HP%/ATK%/DEF% +8, ACC/RES +8, flat ATK +20, flat DEF +20, flat HP +375. Cross-check: initial roll uses the same range, so a maxed substat = 5× the per-roll max (SPD 30, CD 35, ATK% 40) — which reproduces the published caps exactly. **Minima are single-source and provisional**: SPD 4, CR 4, CD 4, HP%/ATK%/DEF% 5, ACC/RES 4, flat ATK 10, flat DEF 10, flat HP 135. Distribution inside each range (uniform or weighted) is **not established** — do not assume uniform when modelling EV |
| 52 | Innate substat | A pre-rolled stat in a distinct colour, outside the four slots, never upgraded | None | `ABSENT` | `src/Game.Core/Gear.cs` | Rune anatomy is: main stat + optional innate + up to 4 substats. Cheap to add and it materially changes rune-grading heuristics |
| 53 | **Set bonuses (2-piece and 4-piece)** | Each rune belongs to a set; the bonus fires only at the required count. Sets combine 4+2 or 2+2+2. This is the entire build vocabulary of the game | **Nothing** | `ABSENT` | `src/Game.Core/Domain.cs` + `src/Game.Core/Gear.cs` | `setId` exists only as `ItemVisualMetadata.SetId` (`src/Game.Core/Domain.cs:275`), inside a record documented as "Optional source-catalog identity. Rules use only ids/classifications". The loader checks it is `>0` if present (`GameContentLoader.cs:604`) and nothing else reads it. There is no `SetBonus` type, no set-count aggregation in `LoadoutStats.Apply`, no set field on `ItemInstance`. **Verified by parsing: all 44 authored items have `setId: null`.** See ranked gaps |
| 54 | Percentage stats scale off base stats | HP%/ATK%/DEF% apply to the monster's own base, not its runed total | Same rule | `SHIPPED` | `src/Game.Core/Gear.cs:256-285` (`LoadoutStats.Apply`) | Flat rolls add; the three percent kinds scale the unit's own base; Speed/CritRate/CritDamage/Hit/Resistance are flat-only and clamped. Called at `godot/scripts/GameApp.cs:303` and used in the real fight at `:310` |
| 55 | The basic stat sets (Energy, Guard, Blade, Focus, Endure, Fatal, Rage, Swift) | Energy HP+15, Guard DEF+15, Blade CR+12, Focus ACC+20, Endure RES+20 (2pc); Fatal ATK+35, Rage CD+40, Swift SPD+25 (4pc) | None | `ABSENT` | `content/rules/gear-sets.json` `(new)` | Those eight percentages are `certain`. These are the sets that drop broadly from scenario and all three Cairos dungeons |
| 56 | Violent (4pc, 22% extra turn) | The most valuable set in the game — extra turns compound into more of everything | None | `ABSENT` | `content/rules/gear-sets.json` `(new)` | Base 22% `certain`. The diminishing multiplier on *chained* procs, and whether it resets between turns, is `unverified`. Source: Dragon's Lair; explicitly **not** Giant's Keep |
| 57 | Will (2pc, 1-turn Immunity at battle start) | The defining answer to first-strike stun; half of the standard PvP page | None | `ABSENT` | `content/rules/gear-sets.json` `(new)` | Effect `certain`. Source Dragon's Lair `likely` (one researcher says Necropolis — see open questions) |
| 58 | Despair (4pc, 25% stun on attack) | The strongest control set; scales with Accuracy so always built with Focus | None | `ABSENT` | `content/rules/gear-sets.json` `(new)` | 25% `likely`. Source Necropolis `likely` |
| 59 | Vampire (4pc, heal 35% of damage dealt) | Turns a damage dealer into a self-sustaining solo farmer | None | `ABSENT` | `content/rules/gear-sets.json` `(new)` | 35% `likely`. Source Necropolis `likely` |
| 60 | Revenge (2pc, 15% counterattack) | Pairs with Vampire (counter → heal → repeat) | None | `ABSENT` | `content/rules/gear-sets.json` `(new)` | 15% `likely`, source `unverified` |
| 61 | Nemesis (2pc, attack bar +4% per 7% HP lost) | Defensive tempo — the more it is hit, the sooner it acts | None | `ABSENT` | `content/rules/gear-sets.json` `(new)` | The 4%/7% pairing is `likely`, not certain. Source `unverified` |
| 62 | Shield (2pc, team-wide shield at battle start) | One wearer shields the whole team off its own Max HP | None | `ABSENT` | `content/rules/gear-sets.json` `(new)` | 15% of the **wearer's** Max HP for 3 turns is `likely`; whose Max HP and whether two wearers stack are `unverified` |
| 63 | Destroy (2pc, permanent Max-HP removal) | Anti-tank / anti-heal | None | `ABSENT` | `content/rules/gear-sets.json` `(new)` | `uncertain`: the numbers 30% and 4% are the right pair but **which is the damage multiplier and which is the per-hit cap is not resolved.** Verify before implementing |
| 64 | Team-wide 2pc sets (Fight, Determination, Enhance, Accuracy, Tolerance) | Raise ATK / DEF / HP / ACC / RES of the whole team from one wearer | None | `ABSENT` | `content/rules/gear-sets.json` `(new)` | Later-era. 8/8/8/10/10% figures are `uncertain` recollection. Stacking behaviour `unverified`. Source attributed to Rift Beasts with **low** confidence — one researcher instead places them in Giant's Keep's pool. Unresolved |
| 65 | Selling runes for mana | The fodder economy — farm many, keep few, melt the rest; funds upgrading | None (no currency exists) | `ABSENT` | `src/Game.Core/Economy.cs` `(new)` | Mechanical detail worth copying exactly: rune power-up consumes **mana only** — runes are never fed to other runes. Sale values `unverified` |
| 66 | Rune inventory cap | Forces keep-or-sell triage; expansions sold for premium currency | None | `EXCLUDED (paid half) / ABSENT (the cap itself)` | `src/Game.Core/Saves.cs` | The triage *pressure* is worth keeping via a generous fixed cap; the paid expansion is excluded. Base cap and increments `unverified` |
| 67 | Ancient / Immemorial runes | Late-era parallel rune tiers above the ordinary 6★ system | None | `EXCLUDED` | — | Late-era power-ceiling raise. Note for row 51: Ancient Runes raise the *initial* substat range only, so the 5× identity does not hold for them |
| 68 | Artifacts | A second gear layer worn alongside runes (element + archetype pieces, own substats) | None | `EXCLUDED` | — | Named explicitly in `docs/DIRECTION.md:15-16`. Gear here is runes and nothing else |
| 69 | Grindstones / Enchanted Gems | Add to, or replace, a substat on a finished rune — an open-ended reroll treadmill | None | `EXCLUDED` | — | "gem rolls" in `docs/DIRECTION.md:15-16`. **Consequence:** in current SW these are what make a +15 6★ Legend a *starting point* rather than the ceiling. Excluding them means our "4 rolls and done" model is the 2015 game — which is the intended choice, but should be a knowing one |
| 70 | Reappraisal Stone / reforging | Re-roll a rune's substats or convert it to a higher tier | None | `EXCLUDED` | — | Details `uncertain`; excluded alongside gems |

**Item content today.** 44 item definitions in one file, `content/items/elwynn-northshire-items.json`
(verified by parsing): 2 per armour/accessory slot, 10 mainHand, 4 offHand, 4 two-handers.
Two-handers double main-stat and substat magnitudes and fill MainHand+OffHand as one item
(`src/Game.Core/Gear.cs:33,50,61,99,110,121,216-217`). **8 items are unreachable** —
`elwynn-main-hand-04, -06, -07, -08, -09, -10, elwynn-off-hand-03, -04` are catalogued but
referenced by no loot pool, so `RollStageDrop` can never produce them.

---

## 4. Dungeons & Raids

**The loop this closes in Summoners War.** A three-stage chain: the campaign unlocks a
dungeon, the dungeon drops the one material that raises team power, and that power clears
the next dungeon. Halls give essences → essences awaken monsters → awakened monsters clear
Giant's Keep → Giant's Keep gives runes → runes clear Dragon's Lair and Necropolis → those
sets open the Rift. Mana runs underneath the whole chain as the throttle.

**Our nearest Azeroth analogue.** Vanilla's own instanced dungeons — Deadmines,
Stockades, Scarlet Monastery — already sit inside the zones the campaign walks through,
already have named bosses and already have loot tables. See "What Azeroth gives us for free".

| # | Summoners War | What it does | Our equivalent | Status | Where it lives | Notes |
|---|---|---|---|---|---|---|
| 71 | Cairos Dungeon (hub) | The dungeon menu; every entry is a B1–B10 floor list where floor number sets difficulty and reward grade | None | `ABSENT` | `content/dungeons/dungeons.json` `(new)` | `Dungeon`: zero hits repo-wide. `StageKind` is only `Regular`/`Boss` (`src/Game.Core/Domain.cs:102-106`). Unlock trigger for Cairos `unverified` |
| 72 | Hall of Magic | First dungeon a player farms; drops the element-neutral half of every awakening cost | None | `ABSENT` | `content/dungeons/dungeons.json` `(new)` | B1–B10 `likely`. Grade-by-floor table `unverified` |
| 73 | Hall of Fire / Water / **Wind → our Earth** | One essence dungeon per element | None | `ABSENT` | `content/dungeons/dungeons.json` `(new)` | B1–B10 `likely` for each |
| 74 | Hall of Light / Hall of Dark | The scarce pair; Light/Dark essences are rarer by design | None | `ABSENT` | `content/dungeons/dungeons.json` `(new)` | Whether they unlock later, ran a more restricted rotation, or are one combined hall: `uncertain` |
| 75 | Hall rotation by day of week | Each day opens a subset, so awakening is paced by the real-world calendar | None | `ABSENT` | `content/dungeons/dungeons.json` `(new)` | **`uncertain`.** Confident: Sunday opens everything, and Light/Dark share one scarce day. Not confident: the Mon/Fri Magic placement or the Tue/Wed/Thu element order. Later updates loosened it, so modern recollection differs from launch. A real-world weekly gate also sits close to the excluded "time pressure" line — a deliberate decision either way |
| 76 | Giant's Keep (B1–B10, later B11–B12) | The first *dedicated rune* dungeon and the classic early-account wall | None | `ABSENT` | `content/dungeons/dungeons.json` `(new)` | Corrected: **not the first rune source** — scenario drops runes from stage one. Defined best by exclusion: it does NOT drop Violent, Will, Vampire or Despair, and that exclusion is why the three dungeons form a ladder. Team archetype: def-break + attack-break + HP-scaling AoE + a cleanser. B11/B12 added ~2019 era (`unverified` patch), so the modern target is "B10 then B12", not B10 as terminal. 6★ from ~B7: `unverified` |
| 77 | Dragon's Lair (B1–B10, later B11–B12) | The account's second milestone; punishes teams without cleanse or immunity | None | `ABSENT` | `content/dungeons/dungeons.json` `(new)` | The canonical Violent source (`certain` that it is not Giant's Keep). Also Swift `likely`, Will `likely`. Rest of its pool `uncertain`. "Can you clear DB10" is the standard measure of an early-to-mid account |
| 78 | Necropolis (B1–B10, later B11–B12) | The third rune dungeon; the Lich's control effects punish teams that cannot cleanse or resist | None | `ABSENT` | `content/dungeons/dungeons.json` `(new)` | Post-launch addition, not in the original release. Vampire and Despair `likely`. **The exact set list is the single biggest gap in the rune reference** |
| 79 | Floor depth → rune grade and quality | Deeper floors drop higher grade and better quality; the whole progression shape | Difficulty tabs → `DropBand` | `PARTIAL` | `content/rules/difficulties.json`; `src/Game.Core/Loot.cs:63-74` | We express the same idea across three difficulties instead of ten floors. Verified bands: Normal regular 1–3★ 85/15; Normal boss 2–4★ 80/20; Hard regular 3–5★ 60/35/5; Hard boss 4–6★ 65/30/5; Hell (disabled) 5–6★ / 6★ |
| 80 | Trial of Ascension (Normal, 100 floors) | Endurance tower — damage carries between floors, so it tests roster *depth*, not one perfect team | None | `ABSENT` | `content/dungeons/toa.json` `(new)` | 100 floors `certain`; boss every 10 `likely`; monthly reset `likely`. Which floors give Devilmon and how many: `unverified`. Checkpoint healing and revive rules: `unverified`. It is the main reason to level a wide bench |
| 81 | Trial of Ascension (Hard) | Later-added harder parallel tower | None | `ABSENT` | `content/dungeons/toa.json` `(new)` | 100 floors `likely`; whether the two share a monthly reset `unverified` |
| 82 | Rift of Worlds (hub) | Second dungeon hub; drops **crafting materials** rather than finished runes | None | `ABSENT` | `content/dungeons/rift.json` `(new)` | Five elemental Rift Beasts + Raid `certain`. Unlock gate `unverified`. Corrected note: Rift Beasts also drop 6★ runes and sets absent from Cairos, so a Cairos-only set model is wrong |
| 83 | Elemental Rift Beasts | Five timed, *graded* damage races (one per element) — a weak team still gets a low grade's reward, a deliberately softer wall than Cairos | None | `ABSENT` | `content/dungeons/rift.json` `(new)` | Grade ladder (C–SSS vs B–SSS) `uncertain`; party size (solo to 3) `likely`; time limit `unverified`. **The graded-not-binary reward shape is the most portable idea here** |
| 84 | Raid of Dimension (R1–R5) | 3-player co-op with a protection objective and split roles | None | `ABSENT` | `content/dungeons/rift.json` `(new)` | R1–R5 `certain`; three players `likely`; mechanic detail `unverified`. **Its primary payout (grindstones and gems) lands in our excluded column, so Raid needs a different reward before it is worth porting at all** |
| 85 | Steel Fortress (B1–B10) | Late-era mechanical boss gated on composition, not stats | None | `ABSENT` | `content/dungeons/dungeons.json` `(new)` | `uncertain` throughout. Its reward loop also runs entirely into the excluded reforging system. Its value as a reference is the *mechanic-gated boss*, not its economy |
| 86 | Punisher's Crypt (B1–B10) | Newest Cairos dungeon; punishes wrong play directly — a puzzle with a stat floor | None | `ABSENT` | `content/dungeons/dungeons.json` `(new)` | `uncertain`. Same excluded-reward problem as Steel Fortress |
| 87 | World Boss | Roster-wide damage check: submit ~20 monsters, get a letter grade | None | `ABSENT` | `content/dungeons/worldboss.json` `(new)` | Squad of 20 `likely`; F–SSS grading `likely`; level-40 gate `likely`; entry charges and reward table `unverified`. The only system that rewards a wide bench over a narrow one |
| 88 | Dimensional Hole / Second Awakening | Separate hub with its own energy pool feeding a second awakening | None | `EXCLUDED` | — | Late progression, excluded. See row 100 for why the *idea* is still interesting |

---

## 5. Awakening & Evolution

**The loop this closes in Summoners War.** Two beats alternating. Level a monster to its
grade's cap, then spend N fodder monsters of grade N to add a star, which resets it to
level 1 with a bigger envelope — so every star costs a pyramid of farmed monsters.
Running beside it and independent of it, awakening is bought purely with essences and pays
out a stat line, a new or upgraded skill, and a new name. Skill levels are the third axis,
bought only with duplicates or Devilmon.

**Our nearest Azeroth analogue.** Awakening is already half-built as the two-name
convention: `Fire Human Warrior` → `Aldric Lionguard`. In WoW terms it is the moment a
mob becomes a named character.

| # | Summoners War | What it does | Our equivalent | Status | Where it lives | Notes |
|---|---|---|---|---|---|---|
| 89 | Power-Up circle | Feed up to 5 fodder monsters + mana for EXP; same-element fodder gives bonus | None | `ABSENT` | `src/Game.Core/MonsterProgression.cs` `(new)` | 5 slots `certain`; same-element bonus exists `likely`, multiplier `unverified`; mana costs `unverified`. It is also the single delivery point for Devilmon, Angelmon and Rainbowmon |
| 90 | Evolution (star-up) | At max level, consume N monsters of grade N to reach N+1; resets to level 1, preserves awakening and skills; **natural grade never changes** | None | `ABSENT` | `src/Game.Core/MonsterProgression.cs` `(new)` | Fodder counts are `certain`: 1/2/3/4/5. `Evolv` — zero hits repo-wide. Our stars are `NaturalGrade` on the *definition* (`src/Game.Core/ContentModels.cs:461`); there is no per-instance grade to raise |
| 91 | The 6★ investment wall | Five 5★ fodder, each built from four 4★, and so on — a pyramid of dozens of monsters | None | `ABSENT` | — | Follows arithmetically from the certain 1/2/3/4/5 counts. Total fodder per 6★ `unverified` (depends how much is bought with Rainbowmon). This is *why* the choice of who to 6★ is the biggest decision in the game |
| 92 | Awakening | One-time, irreversible: a stat bonus, a new/upgraded skill, a proper name, new art. **No level or grade requirement** | **Name only** | `PARTIAL` | `FamilyMember.AwakenedName`, `src/Game.Core/ContentModels.cs:449-450`; enforced to differ from the display name at `src/Game.Core/GameContentLoader.cs:430-434` | `docs/DIRECTION.md` acknowledges this explicitly. Awakening bonus set (`likely`, values `unverified`): +15 SPD, +25% ACC, +25% RES, +15% CR, +15% HP, +15% ATK, +15% DEF. **Whether awakening changes the base stat table or only adds the bonus on top is `unverified`** and materially changes how we model it |
| 93 | Awakening essences | 6 families (Magic + 5 elements) × 3 tiers (Low/Mid/High) = 18 items. Cost = Magic + the monster's own element | None | `ABSENT` | `src/Game.Core/Materials.cs` `(new)` | 18 distinct items `certain`. Our Wind hall is the **Earth** hall |
| 94 | Awakening cost by natural grade | The bill scales with *natural* grade, not current stars | None | `ABSENT` | `content/rules/awakening.json` `(new)` | Shape `likely`: nat 1★/2★ = Low only; nat 3★ = Low+Mid; nat 4★ = Low+Mid+High; nat 5★ = the full bill at largest quantities. **Exact quantities `unverified` — do not guess these; it is a concrete published table** |
| 95 | Essence tier conversion | Combine lower tiers upward so surplus Low is not dead weight | None | `ABSENT` | `content/rules/awakening.json` `(new)` | `uncertain` — the 10:1 ratio is a guess, and it may not have existed at launch |
| 96 | Per-grade stat envelope | Grade buys a consistent step in base stats | Authored per-grade ranges | `SHIPPED (content)` | `content/families/families.json`; test `GradeBuysAConsistentStepInEveryFamily()` in `tests/Game.Core.Tests/` | Grade 1: hp 1562–1938 / atk 70–91. Grade 2: ~1900–3000 / 105–200. Grade 3: 3000–3700 / 240–310. Grade 4: 4500–5500 / 252–322. Note the three grade-3 families share *identical* ranges — `certain` that the data is this, `likely` that it was intentional |
| 97 | Skill levels | Each skill has its own level and cap; each level applies one printed improvement. **Cooldown −1 is the big one** — a 4-turn skill can become 2-turn | None | `ABSENT` | `src/Game.Core/MonsterProgression.cs` `(new)` | Max skill levels are per-skill data, commonly +3 to +5, `unverified`. Whether passives and awakened-granted skills are upgradable at all: `unverified`. A max-skilled monster is a categorically different unit, not a marginally better one |
| 98 | Duplicate / Devilmon skill-up | The only two routes to skill levels | None | `ABSENT` | `src/Game.Core/MonsterProgression.cs` `(new)` | Whether the upgraded skill is player-chosen or random: `likely` random, not certain |
| 99 | Elemental affinity | Fire > Wind > Water > Fire; Light ↔ Dark mutually advantaged | Fire > Earth > Water > Fire; Light ↔ Dark | `SHIPPED` | `src/Game.Core/Combat.cs:117-142` | ×1.20 advantage / ×0.80 disadvantage, applied in `RollDamage`. Plus a 20% crushing (+30%) / glancing (−30%) roll |
| 100 | Second Awakening | Post-launch catch-up: gives selected low-grade families reworked kits and much better base stats, so farmable families stay competitive with nat-5★s | None | `EXCLUDED` | — | Excluded as late progression. **Worth flagging as an idea, not a system:** our WoW low-grade families otherwise have no endgame at all. Requirements (`likely` awakened + 6★ + max level) and eligible-family list are `unverified` |

---

## 6. Economy & Shops

**The loop this closes in Summoners War.** One economy with three interlocking rings.
Content drops raw inputs; buildings and crafting convert them into permanent power; rate
limiters decide how fast. Mana is deliberately the *only* universal currency, so every
faucet drains to the same place, and rune power-up is sized to be bottomless so mana never
stops mattering. Each content pillar then mints its own points currency spendable in its
own fixed-catalogue shop, with the catalogues overlapping heavily so a player can
specialise in whichever pillar they enjoy and still reach the same power.

**Our nearest Azeroth analogue.** None yet — **we have no currency of any kind.** In
Azeroth terms the obvious mana analogue is gold, and the obvious "black market" is the
Magic Shop re-skinned as a goblin auctioneer.

| # | Summoners War | What it does | Our equivalent | Status | Where it lives | Notes |
|---|---|---|---|---|---|---|
| 101 | Mana Stones | The universal soft currency and the spine of the economy: rune power-up, monster power-up, evolution, buildings, shop | **Nothing** | `ABSENT` | `src/Game.Core/Economy.cs` `(new)`; must be added to `GameSaveV1` in `src/Game.Core/Saves.cs` | Zero hits for `Currency`, `Gold`, `Mana`, `Crystal`, `Coin` in `src/Game.Core`. (The 11 `Gold` hits in `godot/scripts` are the UI accent colour `#e3ad54`, `godot/scripts/GameApp.cs:24`.) Earn/spend rates `unverified` throughout |
| 102 | Crystals (premium) | Buys back time: energy, invitations, storage, build/craft skips, shop rerolls, premium scrolls | None | `EXCLUDED` | — | `docs/DIRECTION.md:15-16`. The currency with no counterpart, because none of its sinks are being copied |
| 103 | In-game store (real money) | Where every rate limiter in the game cashes out | None | `EXCLUDED` | — | Documented so that when a system elsewhere in this map looks arbitrarily restrictive, the reason is visible: it was designed to terminate here |
| 104 | Magic Shop | Rotating randomly-rolled stock (runes, scrolls, stones) bought with mana; auto-rerolls on a timer, manual reroll for crystals. Because the roll ignores dungeon progression it can supply *sets* the player cannot yet farm | None | `ABSENT` | `src/Game.Core/Shops.cs` `(new)` | Corrected: it does **not** supply slots the player cannot farm — every rune dungeon drops all six slots from the start, so slot access is never gated. Practical value as a rune source is marginal (skews low grade/quality). Refresh interval (hourly commonly reported), stock size, reroll price, unlock gate: all `unverified`. **This is the archetype to re-skin if we want a "black market" — there is no system by that name in SW** |
| 105 | Glory Points + Glory Shop (Arena) | Arena currency; the shop's important stock is the permanent account-wide stat buildings, plus Devilmon and Rainbowmon | None | `ABSENT` | `src/Game.Core/Shops.cs` `(new)` | ~6–8 arena buildings `likely`; the full list, bonuses and costs `unverified`. One of the cleanest "PvP feeds PvE" loops in the game |
| 106 | Guild Points + Guild Shop | Structural twin of the Glory Shop, same catalogue, different pillar | None | `ABSENT` | `src/Game.Core/Shops.cs` `(new)` | Catalogue, prices and limits `unverified`. Attacks per day (~2) `unverified`. **The redundancy is intentional** — two shops, two currencies, one catalogue |
| 107 | Ancient Coins + Ancient Coin Shop (Rift) | Third points pillar; stock skewed late-game (gems, craft materials, Monster Pieces) | None | `ABSENT` | `src/Game.Core/Shops.cs` `(new)` | Catalogue, prices, purchase limits `unverified`; whether Devilmon appear there `unverified` |
| 108 | Island stat buildings | Built once with mana, upgraded through numbered levels for permanent team-wide percentage bonuses; separate PvE and PvP families | None | `ABSENT` | `content/buildings/buildings.json` `(new)` | Recalled names (Sky Tribe Totem, Crystal Altar, Guardstone, Ancient Sword, Arcane Booster Tower, Sanctum of Energy, Fallen Ancient Guardian) are `likely` as *names* with **no confidence in the name-to-effect mapping**, and every percentage, cost and build duration is `unverified`. This is the system that makes mana feel scarce mid-game |
| 109 | Monster & rune storage caps | Reaching the cap blocks summoning and drops, forcing sell-or-feed | None (no inventory cap) | `ABSENT` | `src/Game.Core/Saves.cs` | Base capacity, increments, crystal slot prices `unverified`. The pressure that makes a player interact with the economy instead of hoarding |
| 110 | Energy | The primary rate limiter and the reason drop rates are what they are | None | `EXCLUDED` | — | `docs/DIRECTION.md:15-16`. Regeneration interval (5–8 min) and the 30-crystal refill are `unverified` and deliberately not researched. **See "the throttle problem" in the loop section** |
| 111 | Arena Invitations | The second energy bar, gating the second currency | None | `EXCLUDED` | — | Cap (~10) and interval (~30 min) `unverified` |
| 112 | Costumes | Cosmetic monster skins sold for premium currency | None | `EXCLUDED (as monetization)` | — | Worth one line: our monsters are WoW creature models, where a comparable cosmetic axis (armour and weapon display variants) exists **for free** if it is ever wanted as an earned reward |
| 113 | Loot: what a battle pays out | Runes, mana, essences, scrolls, fodder monsters, materials — a table, sometimes empty | **Exactly one `ItemInstance`, always** | `PARTIAL` | `src/Game.Core/Loot.cs:5-61` | Verified. It cannot fail to drop (no drop-chance roll, no "no drop" outcome, no drop count). It cannot drop anything that is not gear — no currency, materials, monsters, scrolls or consumables; the return type is `ItemInstance`. On a regular stage the slot is *fixed* by `stage.TargetSlot` (`Loot.cs:49`); on a boss stage a random eligible slot from the boss pool (`:26-39`). Exactly 2 candidates per slot, enforced (`Loot.cs:53-54`) |
| 114 | Save state | Everything above persists | 5 fields: `SchemaVersion`, `ProfileId`, `NextSeed`, `Inventory`, `EquipmentByUnit`, `ClearedStages` | `PARTIAL` | `src/Game.Core/Saves.cs:7-16` | Strict v1: unknown fields rejected, atomic temp-file write, cross-validated against content. **No currency, no materials, no monster collection, no account level, no timestamps.** `EquipmentByUnit` is keyed by an arbitrary unit-id string with no owned-unit record behind it. **And the app never saves** — `GameSaveService` appears only in `tests/Game.Core.Tests/SaveTests.cs`; the build regenerates its inventory each boot in `BuildDemoInventory()` (`godot/scripts/GameApp.cs:92-108`) and battle rewards are appended in memory (`:314`) and lost on exit |

---

## 7. Crafting

**The loop this closes in Summoners War.** Crafting is the one system in the whole game
where a player converts raw materials into a **chosen, deterministic output** — everything
else is RNG. It is what gives Rift and deep-Cairos material drops a purpose, and the
deterministic counterweight to rune-upgrade gambling. That is exactly why it is the most
interesting system for this project to copy: it survives the removal of monetization intact.

**Our nearest Azeroth analogue.** Vanilla professions — Blacksmithing, Leatherworking,
Tailoring, Enchanting — are already a chosen-output crafting system with real recipes,
real reagents and real trainers sitting in the client data.

| # | Summoners War | What it does | Our equivalent | Status | Where it lives | Notes |
|---|---|---|---|---|---|---|
| 115 | Craft Building | Consumes materials to produce a rune of a chosen grade and set, with random slot, main stat, quality and substats | None | `ABSENT` | `src/Game.Core/Crafting.cs` `(new)` | `Craft` — zero hits repo-wide. Material types and costs per grade `unverified`. Whether the crafted set is chosen or rolled: `unverified` (the two researchers disagree — one says chosen set/grade with the rest random, one says fully chosen output type) |
| 116 | Craft recipe shape | Pick an output (type + stat + rarity), see a fixed ingredient bill + mana cost, commit, item enters a timed queue; higher rarity multiplies bill and timer; crystals skip the timer | None | `ABSENT` | `src/Game.Core/Crafting.cs` `(new)` | **This is the template to copy.** The load-bearing property: the output *type* is chosen, only the rolled *value* inside it is random. Quantities, costs and durations `unverified`. Drop the crystal skip; decide separately whether a timer survives at all with monetization removed |
| 117 | Symbols of Harmony / Transcendance / Chaos | Bulk craft ingredients from the deepest Cairos floors | None | `ABSENT` | `src/Game.Core/Materials.cs` `(new)` | The three *names* are `likely`. **The mapping of symbol → dungeon is a guess** (Harmony→Giant's, Transcendance→Dragon's, Chaos→Necropolis) and one researcher flags it as unverified outright. Also corrected: craft materials drop from Cairos dungeons *generally*, so per-dungeon material tables should not be written from recollection |
| 118 | Elemental Rift crystals | Element-tagged materials paired with Symbols in recipes; one per beast, so all five rifts have a reason to exist | None | `ABSENT` | `src/Game.Core/Materials.cs` `(new)` | `uncertain` — the *mechanic* is recalled clearly, the **in-game names are not**. Do not invent names |
| 119 | Grindstone | Adds to an existing substat on a finished rune; cannot create one | None | `EXCLUDED` | — | `docs/DIRECTION.md:15-16` ("gem rolls"). Rarity ladder mirrors rune quality; ranges `unverified` |
| 120 | Enchanted Gem | Replaces one substat with a different stat at a rolled value | None | `EXCLUDED` | — | Same exclusion. Note it *can* roll worse than the original |
| 121 | The consequence of excluding both | — | — | — | — | Rows 84, 85, 86 (Raid, Steel Fortress, Punisher's Crypt) pay out almost entirely into 119/120. Excluding gems does not just remove a treadmill; **it removes the reward loop of three whole dungeons.** Any of those ported here needs a new payout designed first |

---

## 8. Competitive modes

**The loop this closes in Summoners War.** PvP is the same loop turned sideways. Arena and
Guild War convert dungeon-built teams into Glory and Guild Points, which buy permanent
account-wide stat buildings and Devilmon, which make the next *dungeon* clearable. The two
halves feed each other rather than competing, which is why a purely PvE account still
plays arena.

**Our nearest Azeroth analogue.** None obvious and none required — this is the section
most likely to be cut or re-themed for a single-player game. The interesting salvage is
the *shape*: a second activity that mints a currency buying permanent account-wide power.

| # | Summoners War | What it does | Our equivalent | Status | Where it lives | Notes |
|---|---|---|---|---|---|---|
| 122 | Arena | Asynchronous PvP: attack another account's defence, keep your own defence up. 4 monsters a side, leader skills active | None | `ABSENT` | `src/Game.Core/Arena.cs` `(new)` | Four a side `certain`. Six rank tiers (Beginner → Legend) `likely`, division counts `unverified`. Unlock (~level 10–15) `unverified`. In this codebase "Arena" means a **camera vantage point** (`StageArenaReference`, `src/Game.Core/ContentModels.cs:204-212`), not PvP |
| 123 | Arena rank rewards | Weekly settlement in crystals, scrolls, mana | None | `ABSENT` | `src/Game.Core/Arena.cs` `(new)` | Reward table `unverified` |
| 124 | Guild War | Older, smaller guild-vs-guild format over a short window | None | `ABSENT` | — | Attack allowance and matchmaking `unverified` |
| 125 | Guild Siege Battle | Later, larger multi-day format contesting buff-granting bases; largely superseded Guild War | None | `ABSENT` | — | Cycle length and base count `unverified`. Recall here mixes the two eras |
| 126 | World Boss | Submit ~20 monsters for a graded roster-wide damage check | None | `ABSENT` | `content/dungeons/worldboss.json` `(new)` | See row 87. The only system rewarding a wide bench |
| 127 | Friends / representative monster borrowing | Borrow a friend's leader as a battle ally, earning social points | None | `EXCLUDED` | — | A social-graph mechanic with no single-player counterpart |

---

## The loop diagram in words

### How Summoners War's chain closes

```
                 ┌──────────────── energy (EXCLUDED here) ────────────────┐
                 v                                                        │
  SCENARIO ──> mana ──────────────────────────────────> rune power-up ────┤
     │  │                                                     ^           │
     │  ├──> low-grade runes ──> sold for mana ───────────────┘           │
     │  ├──> Unknown Scrolls ──> fodder monsters ──┐                      │
     │  └──> low essences ─┐                       │                      │
     │                     │                       v                      │
     │                     │           POWER-UP / EVOLUTION ──> star grade │
     │                     │                       │                      │
     v                     v                       v                      │
  HALLS (rotation) ──> essences ──> AWAKENING ──> stat bonus + 5th skill   │
                                          │                               │
                                          v                               │
                              GIANT'S KEEP ──> basic sets + craft symbols  │
                                          │                               │
                                          v                               │
                              DRAGON'S LAIR ──> Violent, Swift, Will       │
                                          │                               │
                                          v                               │
                              NECROPOLIS ──> Vampire, Despair, utility     │
                                          │                               │
                                          v                               │
                              RIFT OF WORLDS ──> craft materials ──> CRAFT │
                                          │                               │
                    ┌─────────────────────┴──────────┐                    │
                    v                                v                    │
                 ARENA ──> Glory Points ──┐      GUILD ──> Guild Points ──┐│
                                          v                              v│
                              account-wide stat buildings + DEVILMON ─────┘│
                                          │                                │
                                          v                                │
                                    skill levels ──> clears deeper floors ──┘

  FUSION HEXAGRAM: 4 prepared monsters ──> a guaranteed 5★ the gacha won't give
```

Read the shape rather than the arrows: **nothing in Summoners War is a dead end.** Junk
monsters become fodder, junk runes become mana, PvP participation becomes PvE power,
duplicates become skill levels, and surplus materials become chosen items. Every faucet
has a drain and every drain has a faucet.

### What our chain looks like today

```
  WORLD MAP ──> pick a zone (1 of 50, 49 empty) ──> pick a stage (unlock rule not applied)
        │
        v
  AUTO-RESOLVED BATTLE: 5 mock starter units, auto-attacks only, lowest-HP targeting
        │
        v
  EXACTLY ONE GEAR ITEM, always, of a slot the stage dictates
        │
        v
  IN-MEMORY INVENTORY ──> lost on exit (the app never calls GameSaveService)

  [ authored, validated, tested, NEVER EXECUTED: ]
    9 families · 45 members · 180 skills · 32 effects · 237 effect applications
    25 leader skills · CampaignProgress unlock rules · GameSaveV1
```

### Where the chain is broken, link by link

| Broken link | Detail |
|---|---|
| **No currency at all** | The SW loop is *closed on mana*. We have no mana, so gear can only ever be found, never refined, never melted, never bought. Rows 65, 101 |
| **No monster instances** | There is nothing to level, evolve, awaken, skill up or fuse, because the player owns no monsters. `FamilyMember` is a content definition; `EquipmentByUnit` is keyed by an arbitrary string. Rows 10, 11, 114 |
| **No level or EXP** | The rung SW uses to alternate with evolution simply does not exist. A monster's stats are a fixed authored block. Row 34 |
| **No set bonuses** | The gear loop has drops and upgrades but no *build vocabulary*, so every item is judged on raw stats alone. Row 53 |
| **Skills authored but unrun** | 152 skills carry a damage expression and 177 carry effect applications; `src/Game.Core/Combat.cs` executes one hardcoded auto-attack. Every fight in the game is the same fight |
| **Loot pays only gear** | So dungeons, essences, crafting and shops have nothing to drop even if they existed. Row 113 |
| **Nothing persists** | Progression cannot be a loop when the state is discarded at exit. Row 114 |
| **The unlock rule is written but unused** | The campaign has no gating in practice; stage 18 on Hard is reachable from a fresh boot. Row 29 |
| **The throttle problem** | This one is a *design* debt, not a code debt. Every SW drop rate in this document was tuned against a hard cap on runs per day. Energy is excluded — correctly — but nothing replaces it. Until someone decides the intended runs-per-session budget, no drop rate can be set honestly. Candidate limiters that are not time pressure: bounded daily dungeon entries, diminishing returns per stage per day, a generous inventory cap forcing triage, or simply accepting unbounded grinding and tuning yields down to match. **This decision blocks tuning of rows 55–64, 71–86 and 113** |

---

## Biggest gaps, ranked

Ranked by how much the absence changes what the game *is*, not by implementation cost.

**1. No monster instances — the player owns no monsters.**
There is no `MonsterInstance` / `OwnedUnit` record in `src/Game.Core`. Nine families, 45
members and 180 skills are loaded and then never touched by `godot/scripts/`
(zero references to `Families`, `SkillKits`, `Kit(`, `LeaderSkill`, `Awakened`). Everything
in sections 1 and 5 — summoning, fusion, levelling, evolution, awakening, skill-ups — is
blocked behind this one record. A collection game with no collection is not a collection
game.

**2. No level and no experience concept.**
`src/Game.Core` has zero hits for `Experience`/`Exp` as a game concept, and `Level` only
as `ItemInstance.UpgradeLevel` and the WoW client's `EncounterUnitTemplate.LevelMin/Max`
(`src/Game.Core/ContentModels.cs:300-301`). Summoners War's core rhythm is
*level to the cap → spend fodder → star up → level again*; without a level axis there is
no rhythm, only gear. This is also what makes fodder monsters valuable, which is what makes
the campaign worth repeating.

**3. No set bonus system.**
`setId` exists only as cosmetic WoW metadata on `ItemVisualMetadata`
(`src/Game.Core/Domain.cs:275`), explicitly documented as source-catalog identity that the
rules do not read — and **all 44 authored items have it null**. Sets are the entire build
vocabulary of Summoners War: players say "Violent/Will" and "Fatal/Blade", not "63% ATK".
Without them, gear has quantity but no *kind*, and the difference between two 6★ Legendary
items is a number rather than a decision.

**4. The effect engine — 32 effects and 237 applications that never run.**
`src/Game.Core/Combat.cs` contains zero references to `SkillDefinition`, `SkillKit`,
`EffectDefinition`, `EffectApplication`, `EffectBehavior` or `LeaderSkillDefinition`.
Authored and inert: all 32 `EffectBehavior` values covered (enforced,
`GameContentLoader.cs:349-353`), 237 applications across 177 of 180 skills, 152 damage
expressions, target scopes `allEnemies` (37) / `randomEnemy` (8) / `allAllies` (4) /
`self` (5) / `singleAlly` (1), cooldowns 2–5, hit counts 1–5, 25 leader skills. The
simulator lands one hit on the lowest-HP enemy with a hardcoded formula
(`Combat.cs:84-88, 218-241`). Missing scaffolding: no attack-bar (ATB) representation, no
buff/debuff container on `Fighter` (`Combat.cs:243-269` holds only
Id/Element/Stats/Side/Order/Health/NextTurn), no turn-start/end tick phase, no out-of-turn
reactions (counterattack/reflect/endure), no revive. The one forward hook that exists is
`StageCombatSimulator.ResolveAccuracyResistance` (`Combat.cs:148-160`), whose own comment
says basic attacks do not use it yet. This is `docs/DIRECTION.md` open item #1.

**5. No currency, so the economy has no circulation.**
Zero hits for `Currency`/`Gold`/`Mana`/`Crystal`/`Coin` in `src/Game.Core`. Mana is what
makes SW's loop *close*: drops fund upgrades, upgrades consume drops. Without it, gear
found is gear kept, nothing is ever melted or bought, and rows 65, 89, 101, 104–108 and
115–118 all have no input.

**6. Nothing persists.**
`GameSaveV1` is complete, strict, atomic and cross-validated (`src/Game.Core/Saves.cs`),
and referenced only by `tests/Game.Core.Tests/SaveTests.cs`. The build rebuilds its 17
demo items each boot (`godot/scripts/GameApp.cs:92-108`) and drops rewards on exit
(`:314`). Every other gap on this list is unmeasurable until this one is closed — you
cannot observe a progression loop across a single session.

**7. Enemies are generated from a number, not from their authored selves.**
12 stage enemies are authored with real creature template ids, levels, ranks and display
ids — and `CreateEnemies` (`src/Game.Core/Combat.cs:182-190`) derives every stat from
`power`: `health = 90 + power*16`, `attack = 14 + power*2`, `defense = 8 + power`,
`speed = 75 + power`, boss ×3 HP / ×1.2 ATK / ×1.5 DEF. The authored roster contributes
only `PowerScale`, element, name and model. So a wolf and a Defias wizard with the same
level fight identically, and the family data on enemies (12/12 populated) buys nothing.

**8. Loot cannot pay anything but gear, and cannot fail.**
`RollStageDrop` returns exactly one `ItemInstance` on every call
(`src/Game.Core/Loot.cs:5-61`). No drop chance, no drop count, no non-gear outcome. Every
dungeon, essence, material and crafting system in this map needs the loot layer to become
a *table* before it can exist at all. Cheapest structural unblock on this list.

**9. No dungeon concept.**
`Dungeon` — zero hits repo-wide; `StageKind` is only `Regular`/`Boss`
(`src/Game.Core/Domain.cs:102-106`). In SW the dungeon tier is where sets, essences and
materials are gated, and it is what turns "clear the campaign" into "farm the campaign for
a purpose". Ranked below the above because dungeons need levels, sets and currency to
exist first.

**10. The campaign is one zone wide and its unlock rule is unenforced.**
49 of 50 zones are empty shells, Hell is loader-forced off, and `CampaignProgress` is never
instantiated outside tests. The unlock rule already exists and is tested
(`src/Game.Core/Progression.cs:17-36`) — wiring it into `godot/scripts/GameApp.Scenario.cs`
is close to free and immediately makes the campaign a progression rather than a menu.

**11. Awakening is a name.**
`AwakenedName` is authored and validated for all 45 members
(`src/Game.Core/GameContentLoader.cs:430-434`) and nothing else about awakening exists.
`docs/DIRECTION.md` already acknowledges this. Ranked low only because it is blocked behind
gaps 1 and 2.

**12. The 8 orphaned weapons and the boss pool's 12-of-17 slots.**
`elwynn-main-hand-04/06/07/08/09/10` and `elwynn-off-hand-03/04` are catalogued but in no
loot pool, so they are unreachable; Northshire's boss pool omits neck/ring/trinket. Small,
but it is content that exists and cannot be seen. Content bug, not a design gap.

---

## What Azeroth gives us for free

Places where WoW's own content is a *better* fit for a Summoners War system than a
re-skin would be — because the structure already exists in the client data.

| SW system | Azeroth already has | Why it fits better than a re-skin |
|---|---|---|
| Cairos rune dungeons (rows 76–78) | **Vanilla instanced dungeons** — Deadmines, Stockades, Scarlet Monastery, Uldaman, Sunken Temple | SW's dungeons are abstract floor stacks named after their boss. Vanilla dungeons already sit *inside* the zones the campaign walks through, already have named bosses with real mechanics, and already have per-boss loot tables in the client. A "Deadmines B1–B10" is a worse idea than "Deadmines, four wings, Van Cleef at the end". Note also that our stage layout already distinguishes a boss stage (`content/zones/stage-layout.json`, stage 18) |
| Rune **sets** (rows 53–64) | **Vanilla item sets** — the `ItemSet` table, dungeon blues (Defias Leather, Embrace of the Viper) and tier sets | The single largest gap in this map has its content already authored by Blizzard: named sets with 2/3/5/8-piece thresholds and real bonus text, keyed by the `setId` field we already carry on `ItemVisualMetadata` (`src/Game.Core/Domain.cs:275`) but never populate. SW's 2pc/4pc thresholds map onto WoW's tiered thresholds directly. **Our 17 slots are an advantage here, not a problem** — they allow 2/4/6/8-piece tiers where SW only ever gets 2 and 4 |
| The 4-piece vs 2-piece split | **Armour class + slot families** | WoW already separates "the five armour pieces" from "the accessories", which is a natural home for a big set bonus on armour and small utility bonuses on jewellery |
| Awakening (row 92) | **Named elites and rare spawns** — Hogger, Mor'Ladim, Narillasanz | Our two-name convention already does this (`Fire Human Warrior` → `Aldric Lionguard`). Azeroth's mob-to-named-character promotion is exactly the fiction awakening wants, and stage 18 already fights Hogger plus the two Defias leaders per `docs/DIRECTION.md` |
| Crafting (rows 115–118) | **Professions** — Blacksmithing, Leatherworking, Tailoring, Alchemy, Enchanting, plus trainers and recipe items | SW's Craft Building is one anonymous workshop with an invented material vocabulary that no researcher could even name reliably (row 118). Professions give us named reagents, named recipes, a skill-up ladder, trainer NPCs and a reason for materials to drop from specific mobs — all already in the client. This is the clearest "take Azeroth's version instead" call in the document |
| Craft materials / Symbols (row 117) | **Trade goods** — Linen Cloth, Light Leather, Copper Bars, Malachite | Real names, real drop associations, a real tier ladder. Do not invent Symbols of Harmony equivalents |
| Glory / Guild / Ancient Coin shops (rows 105–107) | **Reputation quartermasters** — Stormwind, Ironforge, Argent Dawn, Thorium Brotherhood | A reputation bar is a points currency with a fixed-catalogue vendor and rank-gated stock. That is structurally identical to SW's three points shops and needs no PvP to justify it — which matters because rows 122–127 are the likeliest to be cut. **This is the single best replacement for the excluded competitive pillar** |
| Island stat buildings (row 108) | **Class trainers, capital cities, the player's own faction hub** | Account-wide permanent bonuses want a *place*. We already load a 3D hub per enabled zone (`src/Game.Core/ContentModels.cs:279-290`) and already render summons walking in it (`godot/scripts/World/WorldStage.cs`) |
| Leader skills (row 15) | **Class auras and party buffs** — Paladin auras, Battle Shout, Trueshot Aura | Our 25 leader skills are already flat team-wide stat bonuses on the SW model; WoW's aura vocabulary supplies the names, icons and fiction at no cost |
| Elemental affinity (row 99) | **Vanilla school/creature-type relationships** | Already shipped (`src/Game.Core/Combat.cs:117-142`); the point is that our fire/water/earth mapping reads naturally in Azeroth without explanation |
| Secret Dungeons / Hall of Heroes (rows 20, 22) | **Rare spawns and their spawn timers** | Azeroth's answer to "a temporary place where one specific creature can be obtained" is already a rare spawn — a fiction that needs no invented UI |
| Scenario region chain (row 26) | **The levelling zone path** — Elwynn → Westfall → Redridge → Duskwood → Stranglethorn | Blizzard already ordered the world by difficulty. Our world map already reads the client's `WorldMapArea` windows and `{Zone}Highlight.blp` silhouettes (`godot/scripts/Ui/ContinentMap.cs`), so the region order is free and correct |
| Costumes (row 112) | **Weapon and armour display variants** | The cosmetic axis SW monetizes exists here as free client data — usable as an earned reward rather than a purchase |

---

## Open questions

Nothing below is settled. Do not build a number from this section without checking it
first. Grouped by where a wrong answer would do the most damage.

### Blocks tuning of the whole game

1. **What replaces energy as the throttle?** Every SW drop rate in this document was tuned
   against a hard daily cap on runs. Energy is excluded by `docs/DIRECTION.md`. Nothing has
   been chosen to replace it. Until the intended runs-per-session budget is decided, no
   drop rate, mana yield or material cost can be set honestly. **This is a decision we owe
   ourselves, not a fact to look up.**
2. **Should the day-of-week Hall rotation be copied at all?** It is SW's most
   schedule-shaping rule (row 75), and it is real-world time pressure, which sits close to
   the excluded line. Copying it, replacing it, or dropping it are all defensible — but it
   should be a decision, not an omission.

### Rune sets and their sources — the largest factual gap

3. **The complete set-to-dungeon table.** High confidence: Violent is Dragon's Lair and not
   Giant's Keep; the basic stat sets drop broadly. Unresolved: whether Swift drops in
   Giant's Keep as well as Dragon's Lair; whether Despair and Vampire come from Dragon's
   Lair or only Necropolis; and which of Will, Nemesis, Shield, Revenge and Destroy come
   from Necropolis versus elsewhere. **Two researchers place Will in different dungeons.**
4. **Where the five team-wide 2-piece sets come from.** One researcher attributes Fight,
   Determination, Enhance, Accuracy and Tolerance to Rift Beast dungeons with low
   confidence; another places them in Giant's Keep's pool. Their percentages
   (8/8/8/10/10) are recollection, and whether the effects stack across multiple wearers is
   unknown.
5. **Destroy's wording.** Both numbers (30% and 4%) are probably right and **their roles are
   not known**: is it 30% of damage dealt capped at 4% of the target's Max HP per hit, or
   the reverse?
6. **Violent's diminishing chance on chained procs.** Base 22% is solid; the reduction
   applied to consecutive extra turns, and whether it resets between turns, is not.
7. **Shield's wording.** Whether the 15% is of the wearer's or the recipient's Max HP,
   whether the duration is 3 turns, and whether two Shield wearers stack.

### Rune numbers

8. **Per-floor drop tables** for Giant's Keep, Dragon's Lair and Necropolis: which grades
   and qualities appear on which floor. The only landmark is the widely repeated claim that
   6★ runes begin around B7 — **and B7 vs B8 is genuinely contested**. Look it up against a
   current in-game drop table before anything depends on it.
9. **6★ substat roll minima.** The maxima are confirmed and cross-check cleanly against the
   published 5× caps. The minima (SPD 4, CR 4, CD 4, HP%/ATK%/DEF% 5, ACC/RES 4, flat ATK
   10, flat DEF 10, flat HP 135) are single-source and provisional. Also unknown: **the
   distribution inside each range** — do not assume uniform when modelling expected value.
10. **Main-stat values at intermediate upgrade levels**, and per-grade tables for stats
    other than the confirmed +15 table. Reminder: there is no per-grade multiplier; the
    curves are irregular and must be data.
11. **Rune sale values** by grade and quality, and whether current upgrade level factors in.
12. **Whether unequipping a rune costs mana**, and whether that cost scales with level.
    Vaguely recalled, not verified.
13. **The exact fixed power-up mana price per grade** in the current (post-v8.0.0) system.
    The old ~894k-to-+15 figure is a community estimate built on unverified failure rates
    and should not be reused.

### Monsters, awakening and progression

14. **Awakening essence quantities per natural grade** — the concrete published table of
    Magic/element essence at Low/Mid/High per grade. Only the shape is known.
15. **Awakening bonus values.** The set is probably +15 SPD, +25% ACC, +25% RES, +15% CR,
    +15% HP, +15% ATK, +15% DEF; the percentages are unconfirmed, and whether Critical
    Damage is among them is unknown.
16. **Does awakening change the base stat table, or only add the bonus on top?** This
    materially changes how awakened stats are modelled.
17. **Is the skill upgraded by a duplicate or Devilmon player-chosen or random?**
18. **Per-skill max skill levels**, and whether passives and awakened-granted skills are
    upgradable at all.
19. **Essence tier conversion** — does it exist, at what ratio, and was it in the launch
    game?
20. **Angelmon and Rainbowmon sources.** No researcher could pin these down. Also: whether
    Angelmon have any skill-up role (believed EXP only), and Rainbowmon's grades and EXP
    values.
21. **Mana costs** for power-up per fodder grade and for evolution per target grade.
22. **EXP curve** per level and per star grade — the actual tables, not just the caps
    (15/20/25/30/35/40, which are certain).
23. **Do leader skills ever change on awakening?**
24. **Devilmon:** whether any monsters are excluded from its use, and the typical count to
    max-skill a nat-5★.

### Acquisition

25. **Every summon rate table.** Unknown Scroll 1/2/3★ split; Mystical 3/4/5★ split;
    Legendary 4-vs-5★ split; Light & Darkness grade split. All community recollection, and
    published rates changed over the game's life.
26. **Whether Mystical Scrolls can produce Light/Dark at all**, and at what rate.
27. **Summoning Stones** — whether the currency exists under that name, which families its
    pool holds, its grade band, and the cost per summon. This is the route most worth
    copying (earned, not bought), so it is the one most worth verifying.
28. **The complete Fusion Hexagram recipe list** — which monsters are fusion-only and the
    exact four materials plus mana cost for each. Veromos and Chow can be named; their
    ingredients cannot. Fusion mana costs (500k / 100k) are recollection.
29. **Whether the Hexagram gained non-monster recipes** (Rainbowmon, scrolls) post-launch.
30. **Monster Pieces** — how many per monster, whether it scales with natural grade, and
    piece prices in each shop.
31. **Secret Dungeons** — how the opening drops, how long it stays open, entry limits for
    owner and guests, drop rate per run, and when direct monster drops gave way to pieces.
32. **The tutorial starter monster** — which, what grade, and how much it changed by era.

### Dungeons, economy and crafting

33. **Exact unlock gates.** The *order* in this document is confident; the specific trigger
    for each dungeon is not. Giant's Keep around Mt. Siz/Tamor Desert and Dragon's Lair
    around Faimon Volcano are recollections. Rift, ToA and Arena gates are unverified.
34. **Floor counts outside the original three.** Giant's/Dragon's/Necropolis are certainly
    B1–B10 (+B11/B12 later). That the Halls, Steel Fortress and Punisher's Crypt are also
    ten floors is likely and unverified. One researcher recalls Giant's Keep as B1–B12
    baseline — an era artefact.
35. **Trial of Ascension** — which floors give Devilmon and how many, checkpoint healing,
    revive rules, reset cycle length, and whether Normal and Hard share a reset.
36. **Raid of Dimension** — team size per player, the exact protection objective, whether
    R1–R5 differ structurally or only in stats, and the R5 reward table.
37. **Rift Beasts** — the grade ladder (C–SSS or B–SSS), party size, time limit, and
    whether monster summoning pieces drop there.
38. **World Boss** — exact squad size, level gate, entry charges and reward table per grade.
39. **Arena** — invitation cap and recharge, divisions per rank tier, and the complete
    Glory Shop building list with bonuses and costs.
40. **Guild content** — Guild War attack allowance and matchmaking, Siege cycle length and
    base count, and actual shop stock. Recall here mixes the Guild War and Siege eras.
41. **Craft recipes** — every ingredient quantity, mana cost and duration; whether the
    building had a queue-depth or parallel-craft limit; and **whether the crafted set is
    chosen by the player or rolled** (the researchers disagree).
42. **The real in-game names of the element-tagged Rift materials.** The mechanic is
    recalled clearly, the naming is not. Do not invent them.
43. **Symbol-to-dungeon mapping.** Harmony→Giant's, Transcendance→Dragon's,
    Chaos→Necropolis is a guess; the three names are probably right.
44. **Magic Shop** — refresh interval (hourly commonly reported), stock size, manual-reroll
    price, whether Rift-only sets appear in its pool, max grade offered and how it scales,
    and the unlock gate.
45. **Island buildings** — the name-to-effect mapping (currently zero confidence), bonus
    percentages, mana curves, unlock levels, build durations, and whether construction is
    gated by a builder slot or only by mana and time.
46. **Storage** — base monster and rune capacity and per-upgrade increments.

### Era separation

47. **Which systems were in the launch game.** Necropolis, the five team sets, B11/B12
    floors, grindstones and gems, Craft Building, Rift of Worlds, Ancient Coins, Hall of
    Heroes, Monster Pieces and Second Awakening are all believed post-launch, but no
    researcher could date them relative to one another. The strong impression is that the
    launch game was: mana, crystals, social points, Magic Shop, Summonhenge, Power-Up
    Circle, island buildings, Cairos and Arena. **A launch-shaped rune set list is most
    likely Energy, Guard, Swift, Blade, Rage, Focus, Endure, Fatal, Despair, Vampire,
    Violent — and that boundary is itself unverified.** If we want to build the
    launch-shaped game, this ordering needs checking before it is used to plan our build
    sequence.
48. **Later-era rune sets beyond this list.** Names half-recalled include Seal and
    Intangible. Not confident enough to specify, and not needed for a launch-shaped game —
    recorded only so a later reader knows the set list above is not the modern complete one.

### About our own codebase

49. All counts in this document (9 families, 45 members, 180 skills, 32 effects, 50 zones,
    44 items, 17 slots, 25 leader skills, 12 stage enemies, 18 arenas) were computed by
    parsing the JSON, not recalled. Claims of absence rest on case-sensitive greps over
    `src/`, `godot/scripts/` and `content/`. A system hiding under a name nobody guessed is
    possible but unlikely given the small surface.
50. **Whether the three grade-3 families sharing identical hp/atk ranges in
    `content/families/families.json` is intentional.** The data is certainly that way; the
    intent is not recorded anywhere.
