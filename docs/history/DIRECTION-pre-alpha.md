# Direction and feedback log

This is the living companion to the concept document (`Scrolls & Slots.html`).
The concept establishes the initial vision; this file records standing direction.
Nico's explicit alpha answers in [ALPHA-DECISIONS.md](ALPHA-DECISIONS.md) supersede
conflicting older prose here, in the concept, and in the systems map. Unanswered
conflicts require a concrete proposal and Nico's confirmation, not assumed document
precedence. [ALPHA-SPEC.md](ALPHA-SPEC.md) is now the approved consolidated implementation baseline;
ALPHA-QUESTIONS.md remains the historical review list.

## Reference

**Summoners War is the interaction reference.** Wherever this game has an
interface, a flow, or a combat mechanic, the answer to "how should this
work?" is "the way Summoners War does it", re-skinned with Azeroth. Do not
invent new UI patterns or new combat mechanics when Summoners War already has
one. Monetization, spending-driven energy pressure and artifacts are not copied.
**Gear gems ARE included** by Nico's alpha answer 4, superseding the earlier gem-roll
exclusion. The approved scope is substat replacement gems and bounded grind/enchant improvements,
without a separate socket-stat layer or whole-item reappraisal. Alpha uses
vanilla 1.12 assets, including appropriate available gem artwork.

## Alpha completion and presentation

Approved refinements: Normal/Hard/Heroic; 4/8-piece sets; no separate team armor
band and no inherent cloth/plate Defense difference under equivalent gear rules.
Raids require co-op support, initially tested with finite, fallible helper partners.
Arena is NPC 4v4 manual/auto, not live RTA. ToA permits team changes between floors,
never between the waves/stages of an encounter. See ALPHA-SPEC.md.

- All intended gameplay systems work end to end with limited content and persistent
  state; later breadth should be authoring rather than project redesign.
- Scenario, raids, arena, Trial of Ascension, shops, summoning, six-star/level-60
  progression and a complete gear manager are required. At least one full continent
  is playable. Story quests are deferred; reward/unlock milestones are included.
- There is no player faction. Northshire and Valley of Trials are freely accessible
  starting homes, with immediate travel and 3D environments.
- Use real vanilla FrameXML-associated artwork: red buttons, frames, borders and
  related controls. Preserve SW interaction semantics in a recognizably WoW UI.

## Hub and roster (2026-09-04 feedback, picture 1)

- The starting hubs are 3D Northshire and Valley of Trials slices. The player's summons ("monsters" in
  Summoners War terms) live in it, walk around, and are clicked there.
- Roster/Gear must follow Summoners War's monster screen: a scrollable
  **list of monsters** (portrait, name, element, grade stars, level); clicking
  one opens **that monster's view**, which is **3D**: the model itself, in its
  element armor, with its gear ("runes") arranged around it. Clicking a gear
  slot shows the item's main stat, substats, upgrade level, and set.
- The painted 2D avatar and the flat 17-button grid do not meet this bar and
  are to be replaced, not tweaked.

## Scenario map (2026-09-04 feedback, picture 2)

- The campaign screen is a **world map**, not a grid of 18 buttons. The
  player sees the continent (Eastern Kingdoms first), clicks a zone
  (Elwynn), and a **right-hand panel** lists that zone's authored stages with the
  Normal/Hard/Heroic difficulty tabs above and a Start button, exactly like
  Summoners War's scenario region panel.
- Stage counts vary by zone and introduce equipment slots gradually. Early zones
  omit neck, rings and trinkets; the universal 18-stage target is superseded.
- Each stage is fought in a slightly different spot of the zone's
  3D slice. The progression itself is the numbered list; the map is where the
  player chooses the zone.
- The map image comes from the player's client (the vanilla world-map tiles)
  through the pack builder, never from the repository. Zone markers are
  placed from the client's `WorldMapArea` table so they land where the zones
  really are.

## Battle presentation (2026-09-04 feedback)

- Fights are turn based and auto-resolved today, with no skills. That is a
  temporary state. See Skills below.
- Every wave needs a **quick transition**: a short banner ("Wave 2"), the
  camera moving a little to a fresh angle, the new enemies arriving. No hard
  cut with the old corpses vanishing in place.
- **Melee attacks close the distance.** A unit using a physical attack runs
  up to its target, strikes, and returns to its mark, the way Summoners War
  animates melee. Ranged and spell attacks fire from the line. This is part
  of the battle presentation contract, to be implemented with the skill
  system (not yet built; recorded 2026-09-04 from the second playtest).
- **The camera must never be obstructed** by trees, walls, or props. The
  arena survey must score view lines, not just flat ground, and the runtime
  must pick the vantage with the clearest line of sight. Stage 1 of the
  first playtest had a tree in front of the camera; that is a bug class, not
  a tuning issue.

## Skills and effects (2026-09-04 feedback)

- Use **Summoners War's combat mechanics as they are**: the same effect
  vocabulary and rules (attack break / armor break, attack power up and
  down, defense up and down, speed up and down, glancing hit rate up,
  critical rate up and down, stun, freeze, sleep, silence, provoke,
  continuous damage, heal block / unrecoverable, brand, oblivion, shield,
  invincibility, immunity, endure, reflect damage, counterattack, recovery
  over time, beneficial effect strip and steal, cleanse, attack bar
  push/pull, revive, and so on), with the same durations, stacking limits,
  and turn-based timing conventions.
- Four skill positions may include passives; an explicitly authored fifth is supported
  for exceptions. Leaders are separate. Awakening can unlock/modify a skill without
  automatically adding a fifth to every member. Derive mechanics, math and purpose from sourced SW kits, then map WoW
  names/icons/animations onto them.
- **Internal family = race + sex + class; player-facing names are authored.**
  Human Fighter and Orc Brute are examples. Male and female are separate mechanical
  families. Human male Fighter maps Protection/Earth, Fury/Fire, Arms/Water.
  Light/Dark are curated spec hybrids. See FAMILY-SEMANTIC-PLAN.md.
- **Families share a recognizable skill backbone.** Heroic Strike might be shared
  by four of five warriors. Neither five unrelated kits nor the superseded
  identical-slots/Light-Dark-slot-3-only restriction describes the target.
- Natural grade is per member; mixed-grade families are allowed. Leader budgets
  follow ALPHA-DECISIONS.md. A leader's death does not remove its bonus.
- **Two names per member.** Unawakened a member is `<Element> <Family>` ("Fire
  Human Fighter"); awakening replaces that with a unique proper name. Content
  carries both from the start. Awakening's stat bonus and extra skill are not
  modelled yet — only the name is.
- Elements keep the Summoners War triangle and the light/dark pair, with
  glancing/crushing hits already implemented in `Game.Core`.

## Status of the feedback items

Done on 2026-09-04, same day as the feedback:

- Scenario map screen: `vanilla-worldmap` pack (stitched continent maps +
  `WorldMapArea` zone windows), zone markers matched to content by the hub's
  world position, right-hand stage list with Normal/Hard/Heroic tabs and a
  Start button (`godot/scripts/GameApp.Scenario.cs`).
- Roster screen: monster list, 3D close-up of the chosen summon in the hub,
  gear slots and item detail on the right (`godot/scripts/GameApp.Roster.cs`,
  `WorldStage.ShowMonster`).
- Wave transitions: "WAVE n" banner, the party runs forward to the next
  group with the camera following, corpses cleared as the next wave engages.
  View-line scoring: the arena survey now records the clearest camera yaw per
  arena (`viewYawDegrees`) and the stage camera uses it.
- Second-round feedback (same day): the map must behave like the client's
  world map (the M key), with zones as highlight regions rather than dots.
  Done: the pack carries each zone's `{Zone}Highlight.blp` silhouette
  (`godot/scripts/Ui/ContinentMap.cs`); hovering lights the zone, clicking a
  zone with content selects it, zones without content light dimly with a
  "later content" caption.

## Open items the next agent should take, in order

This is the earlier implementation backlog, not permission to skip alpha design
alignment. Arena authoring below is reported complete in SYSTEMS-MAP.md: verify
before treating it as new work. Current scope is in ALPHA-DECISIONS.md.

1. Effect engine in `Game.Core` mirroring Summoners War, then skill kits in
   content, then battle presentation of skills (see Skills and effects).
2. Authored per-stage arenas in content instead of dealing surveyed arenas
   out by bearing; the survey output gives real world coordinates to pick.
3. Roster polish toward the Summoners War screen: grade stars and level on
   the list rows, gear slots drawn around the model rather than in a grid,
   set indicators.
4. Further zones on the map: each needs its own `vanilla-region` slice and
   creature pack; the marker logic already lights any zone whose hub sits in
   a client zone window.

## Decision log

- **2026-09-04 (alpha baseline approved)** — Nico approved the recommendations with
  Heroic terminology, four skills plus optional exceptional fifth, equal underlying
  armor-class stat rules, co-op with fallible early helpers, NPC 4v4/no live arena,
  and team changes between tower floors only. Consolidated in ALPHA-SPEC.md.

- **2026-09-04 (alpha answers 1–104)** — Explicit answers recorded in
  ALPHA-DECISIONS.md. Gems, race/class/spec families, mixed grades, passives,
  no-reset evolution, level caps 10–60, variable stage counts, two starting homes,
  individual ownership/storage and WoW frame/button artwork supersede earlier
  conflicting directions. ALPHA-QUESTIONS.md contains proposals awaiting review.

- **2026-09-04 (content review)** — Family, skill and stage content reviewed
  against `_work/authoring/SW-FAMILIES.md`. Decisions taken: four actives plus
  a separate leader skill (see Skills and effects); the two-name convention with
  `awakenedName` in the schema; natural grade drives base stats on the
  Summoners War per-grade envelope rather than a single flat band, so grade is
  the progression axis on Hard; the invented `unrecoverable` effect folded back
  into `heal-block`, which is renamed "Unrecoverable" after the Summoners War
  effect; the natural-1★ line is the critter fodder line, not a real family,
  which is how Summoners War uses 1★; and no gnoll family, because no gnoll
  exists in the extracted creature data. Stage 18 is Hogger plus the two Defias
  leaders instead of a lone target.
- **2026-09-04 (later)** — Second playtest. Nico: the scenario map must work
  like the client's M-key world map (zone regions that highlight on hover and
  click, no dots), and wave transitions must move the party forward through
  the terrain rather than swap enemies in place. Both implemented same day.
- **2026-09-04** — First 3D playtest. Nico: the interface must mimic
  Summoners War interaction (monster list → 3D monster with gear; world map →
  zone → stage list), battles need wave transitions and unobstructed camera,
  and combat mechanics must copy Summoners War's effect system rather than
  invent one. Recorded above; this file created as the standing direction
  document.
