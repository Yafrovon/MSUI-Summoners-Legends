# v1.0 alpha — approved implementation baseline

Approved by Nico on 2026-09-04 following answers 1–104 and C01–C40.
This file consolidates those decisions. It overrides older conflicting design
prose. ALPHA-DECISIONS.md and ALPHA-QUESTIONS.md retain the discussion history.
Approval of a design does not mean it is implemented or source-verified.

## Completion contract

All intended gameplay systems work end to end, using limited authored content.
Further breadth is content production, not a new architecture/design project.
Required: owned summons, acquisition/pity/fusion/pieces, EXP/power-up/evolution/
awakening/skill-ups, combat/effects, equipment/sets/refinement, gear management,
persistent economy/shops/crafting/account improvements, scenario, dungeons,
elemental challenges, raids, ToA, NPC arena, auto-battle, milestone rewards and
save/recovery/diagnostics. Narrative quests are deferred. World-boss-style roster
content is included. Actual guild/social competition is not a reason to block
the initial single-player foundation; its detailed scope remains unspecified.

Use vanilla 1.12 assets only. No player faction. Northshire and Valley of Trials
are freely accessible homes; additional homes unlock later. Travel is immediate.
Eastern Kingdoms is the first complete playable continent, represented by 3D
scenario/activity slices; cities serve as hubs. Not a seamless open-world promise.

Use actual client-derived FrameXML-associated red buttons, frames and other UI
art. Import via the external pack pipeline; do not check Blizzard art into source.
The UI follows SW interactions with visibly WoW presentation. Required presentation
includes walking home summons, individual equipment appearance on supported rigs,
melee approach/return, ranged delivery, effects, transitions, clear cameras and sound.

## Combat and roster

- Internal family identity = race + sex + class. Ordinary members map specs to
  Fire/Water/Earth; Light/Dark are curated hybrids. Male/female are separate
  mechanical families. Player-facing names are authored archetypes: Human Fighter,
  Orc Brute, etc.; never automatically '<race> <class>'. Human male Fighter maps
  Fury/Fire, Arms/Water, Protection/Earth. Share a recognizable skill backbone.
  See FAMILY-SEMANTIC-PLAN.md: 80 planned player families / 400 members.
- Source real SW staple kits and their selected patch, equations, timing and team
  purpose, then map WoW skill names/visuals onto them. No fabricated reference math.
- Normally four active/passive skill positions; allow explicitly authored fifth
  positions for exceptions. Awakening may unlock/modify a skill; it never blindly
  adds a fifth to every unit. Leader skill is separate and survives the leader's death.
- Natural grade is per member, including mixed-grade families. Apply the agreed
  mixed-family leader budget. Low-grade staples remain useful. Silver-star material
  creatures can equip/fight/evolve but have simple kits and no awakening by default.
- Initial production: Human Warrior, Orc Warrior, Dwarf Priest, Gnome Mage,
  Night Elf Druid, Troll Hunter, Tauren Shaman, Undead Warlock, Human Paladin,
  Undead Rogue, plus fodder. These are internal coverage concepts; plan both sexes
  as separate families with authored names. The original ten concepts therefore
  identify 20 sex-specific planned families in the first production cohort.
- Nico's later sex/family-name corrections override the earlier C05 visual-only
  proposal. Race/sex/class metadata must agree with each member's model and kit.
- Each owned summon has a unique instance id, member id, current stars, level,
  EXP, skill levels, awakening and protection flags. No player renaming; awakened
  names belong to catalogue members and are shared by duplicates.
- Caps: 10/20/30/40/50/60 at current stars 1–6. Evolution uses N same-grade fodder
  plus gold, does not require maximum level, and preserves level/awakening.
- EXP is for all fielded participants, including defeated units; max-level units
  consume their share. Same-family duplicates provide random eligible skill-ups.
- Level 60 and 17 items must preserve comparable finished-unit stat budgets to
  the chosen SW reference, not multiply its six-slot numbers indiscriminately.
- Team changes allowed BETWEEN tower floors; never between waves/stages WITHIN
  a floor or scenario encounter. A separate scenario entry can select a new team.

## Acquisition and pacing

Three guaranteed introductory role-covering summons; further staples earned via
milestones/farms. Belladeon/Shannon/Bernard semantic roles anchor the early plan.
The current member/source-slot mappings and authored deviations are recorded in
content/planning/semantic-kit-map.json and SW-REFERENCE-LEDGER.md.

Scroll catalogue covers ordinary/elemental/L&D/legendary/guaranteed/selective/
all-attribute types and pieces, including unavailable reference entries. Ordinary
Mystical pools are F/W/E natural 3–5, L&D separate. No duplicate protection.
Initial Mystical nat-5 base chance 0.5%, hard pity 400 eligible pulls, shared with
ordinary elemental scrolls. No soft pity initially. Separate L&D policy with 500
pull hard pity; source its base grade rates before tuning. Guaranteed/fusion/pieces
do not manipulate random-pull pity. No batch summoning by default.

Initial target: 80–120 actual battle/farming hours for five 6-star level-60 units,
not including perfect equipment and complete skill-ups. Weeks are typical play
habits, not enforced waits. No energy bar, closed-app gains or daily farming caps.
Auto-battle runs real combat at 1x/2x/3x with repeat counts and stop conditions.

## Equipment and economy

- Armor class restricts proficiency and appearance, not extra inherent Defense.
  Equivalent cloth/plate gear follows the SAME slot/star/quality/roll rules. Actual
  rolls and set effects may differ; no automatic plate bonus and no team armor gate.
- Seventeen slots. Gear is on exactly one summon or in the shared backpack.
  Initial transfers are free; retain a configurable cost policy for later.
- One gameplay set per item, mapped to Azeroth visual sets across armor classes.
  Small/large thresholds are 4/8; typical 8+4+4 plus one flexible slot. Two-handers
  count as two for sets but their already-doubled item stats are applied once.
- OffHand main stat Attack Power; defensive identity uses ordinary stats/sets.
- +12, always-successful upgrades. +3/+6/+9/+12 roll substats. +1 and next-milestone
  actions. Innates may occur at every quality and are never guaranteed.
- Gems replace one chosen substat position; grind/enchant materials improve eligible
  substats to bounded ceilings. No extra socket-stat layer, artifacts, or whole-item
  reappraisal. Use vanilla gem/enchant art, no TBC dependency.
- Gold pays upgrades, summon services, evolution and shops. Sell or salvage unwanted
  gear; protect locked/equipped items and provide sale buyback.
- Initial editable capacities: 200 active summons, 2,000 storage, 10,000 gear;
  unlimited unclaimed shrine holding. Claim before using/feeding a queued summon.
- Complete filtering/search/comparison/bulk operations and explained build suggestions.
  Do not automatically move suggested equipment. Saved equipment presets later;
  team presets preserve equipment ownership.
- Rotating gold merchant, fixed material vendor, arena vendor, milestone rewards,
  permanent hub/account improvements. Hub changes do not duplicate account bonuses.
- Professions are recipe-based hub services, not an extra profession-level tree;
  choose slot/set within recipe constraints, roll remaining properties, craft instantly.

## World and activities

- Difficulty names: **Normal, Hard, Heroic**. Heroic replaces Hell everywhere in the
  product; old save terminology must migrate rather than silently disappear.
- Previous stage and previous chapter boss gate progress. Normal boss unlocks Hard;
  Hard boss unlocks Heroic. Use actual authored last stage, not a hard-coded 18.
- Opening route Elwynn/Westfall/Redridge/Duskwood; northern branches and later
  convergence toward Blackrock/Plaguelands. Stable geography separate from route order.
- Start at 10 ordinary gear stages plus boss. Helmets and shoulders enter campaign
  pools at tier 6; crafting and activity rewards unlock when a tier 6 or higher
  chapter opens. Existing owned gear remains usable. Introduce Neck/Ring1/Ring2/Trinket1/
  Trinket2 around progression tiers 3/5/6/8/10. Equivalent branches share unlocks.
- Gear-dungeon mappings: Deadmines basic sustain, Blackrock Spire cleanse/immunity,
  Scholomance multi-hit/composition. Increasing encounter tiers, not every original room.
- Element essences available daily; graded elemental challenges provide materials/
  refinements. Five elemental challenges plus common-essence Arcane Confluence now
have source-stat floors and compiled vanilla scene bindings; owner visual acceptance remains.
- **Co-op is wanted.** Early raid testing uses bot/helper partners through the same
  party/action/result contracts as human partners. Helpers have finite visible gear,
  stats and AI; no invulnerability, hidden scaling, guaranteed success or compensation
  for a weak player. Underpowered teams must lose. Solo+helpers is an early testing
  phase, not a claim that real co-op is complete. Private/direct co-op remains scope.
- Arena: NPC authored/generated defenses, 4v4, manual/auto offense, AI defense,
  visible/selectable opponents, ranks and weekly rewards. **No live/RTA arena now.**
- Trial of Medivh: 100 Normal and 100 Hard encounter floors, boss every tenth,
  monthly reset; fresh encounter state per floor and team changes between floors.
  Use audited vanilla Deadwind/Karazhan-adjacent spaces; no TBC interior dependency.

## Persistence, evidence and authoring

Offline local profiles, atomic transactions/saves, backups/recovery, stable random
outcomes, migrations and bounded replay logs. Persist rule/content versions alongside
seeds, actions, effects, rolls, derived stats and reward transactions. Keep tuning in
documented versioned data with validation and reports. A graphical content editor and
controller support are later; mouse/keyboard and scalable UI are alpha requirements.
Record the reference PC for the 1080p/60fps target before claiming performance proof.

## Work sequence and completion evidence

1. Persistent owned summons, single-owner equipment, save contracts/migration and
   progression gates. No shared demo loadout masquerading as a collection.
2. Member/spec/grade catalogue, full family plan, source-versioned staple skills,
   effect/timing engine, passive and optional fifth-slot support.
3. Summoning/pity, EXP/evolution/awakening/skill-ups, gold/materials and reward tables.
4. Gear sets/refinement/manager and real item appearance; FrameXML asset UI.
5. Scenario/slot graph and continent authoring; dungeons/essences/milestones.
6. Raid contracts, fallible helper AI, repeatable failure/success tests, real private
   co-op; NPC arena; tower; broad-roster activity; shops/crafting/account bonuses.
7. Whole-profile endurance, recovery, balance and owner playtesting.

“Implemented” means reachable UI, correct rules, persistence, data authorability
and appropriate verification; a type/schema alone is only foundation work. Tests
must include losses, ownership errors, duplicate instances, interrupted transactions
and restart continuation, not just a successful happy-path battle.

SuperUI-War explicitly permits agent-operated local launches, UI interaction, isolated
QA profiles and closing/restarting agent-owned test instances. Preserve normal player
saves and unrelated processes. External server deployment and server saves remain
owner-only; the global AGENTS.md records this project exception.


## Spell and icon presentation correction (2026-09-04)

Reusing a source spell requires distinct authoring by race/sex/class family and member.
Keep emitter selection, colors, intensity and icon recoloring in versioned source data
linked to the original spell ID and a unique variant ID. Ship our recipes with source;
resolve client artwork locally. See [SPELL-PRESENTATION.md](SPELL-PRESENTATION.md) for
the contract and explicit implementation/visual-audit status.

## Battle presentation corrections (2026-09-05)

- Select a skill, then click the 3D unit. Show readable unit names beside the
  health bars; names do not intercept model clicks. Hide top navigation during battle. Skill inspection does not spend a turn; unavailable
  skills disarm a previous selection. Validate the current legal target at commit.
- Show health/attack bars and element badges above units, with matchup arrows:
  green advantage, yellow neutral, red disadvantage; friendly targets green.
- Skills sit on the right by default, menu/speed/auto on the left. A persistent
  left-handed preference mirrors both groups. Keep repeat and targeting settings
  in the battle menu.
- Use a closer camera and tighter small-party formation so the models are visible.
  Provide three saved views: SW angle (default diagonal), Close (behind the team),
  and Tactical (higher/wider). Retain room for five-unit teams and larger raids.
- Follow MSUIClient's exterior lighting reference, with locally compiled Light DBC
  colors, zone/time interpolation, directional shading, fog and scene-only bloom.
  Record renderer adaptations and visual acceptance separately from source parity.
- Every skill on the SAME character must have distinct artwork. Recoloring a
  repeated image is insufficient. Validate source path aliases and rendered image
  duplicates per member; preserve original source spell metadata when an authored
  presentation override is needed.
