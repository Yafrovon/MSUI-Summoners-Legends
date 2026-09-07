> Historical record. The current approved requirements are in [ALPHA-SPEC](ALPHA-SPEC.md); current implementation and verification are in [IMPLEMENTATION-STATUS](IMPLEMENTATION-STATUS.md). Earlier progress counts and pending-work statements below are superseded.

> Later correction (2026-09-04): family identity includes race, sex and class; sex is not merely cosmetic. Player-facing names are authored archetypes (Human Fighter, Orc Brute), not raw class labels. See [FAMILY-SEMANTIC-PLAN.md](FAMILY-SEMANTIC-PLAN.md). Earlier C05/race-class-only statements below are superseded.

# Alpha decisions — owner answers 1–104

> Approval update: [ALPHA-SPEC.md](ALPHA-SPEC.md) is the consolidated baseline approved after C01–C40, including Heroic naming, optional fifth skills, armor parity and fallible co-op helpers. Earlier pending language below is historical. [IMPLEMENTATION-STATUS.md](IMPLEMENTATION-STATUS.md) separates source foundations from playable completion.

Recorded 2026-09-04. This is a design record, not an implementation report.
Source: Nico's numbered answers to the 200-question alpha questionnaire.

Explicit answers here supersede conflicting older prose in DIRECTION.md,
SYSTEMS-MAP.md, the HTML concept, and the authoring references. Unanswered
conflicts are not settled by choosing whichever document is newer: propose the
resolution and ask Nico. A response of “#57”, “semantic”, or “SW” authorizes
research and a concrete recommendation for confirmation, not silently making
that recommendation a requirement. See ALPHA-QUESTIONS.md for that review.

## 1. Completion and scope (answers 1–10)

- Every intended gameplay system must work end to end with limited content;
  adding further content should be authoring work, not a fresh project design.
- Required experience includes summoning; leveling, power-up and evolution to
  6 stars/max level; scenario; raids; Trial of Ascension; arena; shops; a complete
  rune-manager-style gear manager; and owned summons walking in a home hub.
- The first team of five 6-star, maximum-level summons should require weeks of
  ordinary play and many dozens of hours, including auto-battle. Exact target
  hours and overnight farming assumptions remain proposals.
- Reference is an earlier, less layered Summoners War, but INCLUDING gear gems.
  The previous blanket exclusion of gem rolls is revoked. Exact inclusion of
  grindstones versus sockets versus full reappraisal needs confirmation.
- Selected modern conveniences are intentional, including guaranteed gear
  upgrades and evolution without max-level requirements or level reset.
- Narrative quest work is deferred. Achievement/milestone objectives, rewards,
  and feature unlocks (such as unlocking rifts) are included.
- No additional exclusion was requested in answer 8. This does not automatically
  import every later Summoners War feature or settle networking/guild scope.
- WoW UI presentation is a release requirement: real client-derived FrameXML
  button/frame artwork, including red buttons, composed for this game's UI.
  A generic fantasy skin is insufficient. Exact Lua/XML reuse is an implementation
  question; importing art does not imply running WoW's interface runtime.

## 2. Assets, world and hubs (11–20)

- Vanilla 1.12 only for alpha. No Wrath-client requirement. TBC-style gem fiction
  does not imply requiring TBC assets; use verified available vanilla artwork
  unless Nico explicitly expands the asset source later.
- At least one full continent must be playable. Which continent, its chapter
  coverage and the route need a concrete proposal.
- There is no player faction. Both factions' races may be summoned and mixed.
- Northshire and Valley of Trials are freely accessible starting homes; more
  hubs can unlock later. Location changes are immediate, Summoners War style.
- Activities use 3D environments. Geography and progression must be separated:
  continent/zone/subzone identity cannot depend on a temporary numbered route.

## 3. Owned summons, gear and storage (21–30)

- Each owned summon is an individual with progression and its own equipment.
- A gear item is equipped to one summon or in the shared backpack. Unequipped
  characters return to simple clothes where the body supports that appearance.
- Duplicate ownership is allowed without a duplicate-count limit. Active/storage
  capacities still exist; separate monster storage and an unlimited summoning
  shrine/holding concept are wanted. Exact holding behavior needs confirmation.
- Duplicate team members must be separate owned instances. Ordinary content
  permits them; specific encounters may disallow duplicates or impose other rules.
- There are no general race, faction or element party restrictions.
- No player renaming. Generate authored awakened names; whether uniqueness means
  per catalogue member (recommended) rather than per owned duplicate is to confirm.
- Lock, favorite, consumption protection, active/storage separation, and full
  collection filtering, sorting, comparison and acquisition information are required.
- Team presets should follow SW conventions. Equipment stays with its owner until
  changed; do not implicitly move it when selecting a team preset.

## 4. Correct family semantics (31–40)

**Human Warrior is a family.** Human Warrior Protection is its Earth member;
Human Warrior Fury its Fire member; Human Warrior Arms its Water member.
Orc Warrior is a DIFFERENT family with its own combat identity, even when its
members use corresponding specs and elements. Spec is not an independent family,
and element is not a disconnected cosmetic axis.

- Map each race/class family's three ordinary members to class specs. Light/Dark
  are curated hybrids drawing from multiple specs/concepts. The remaining class
  mappings need proposals, not arbitrary global assumptions about spell schools.
- Preserve a family skill backbone: e.g. Heroic Strike may be shared by four of
  the five warriors. Spec identity does not mean every member gets four unrelated
  skills. The earlier “identical every slot; only L/D slot 3 may change” rule is
  superseded; precise sharing is authored per family.
- The four skill positions may contain passives. Leader skills are separate.
- Natural grades may differ between members of a family. Mixed-grade leader
  budgets follow Nico's direction: lower-grade members can have stronger leaders
  than the higher-grade member, and a mixed family's higher-grade leader is weaker
  than a comparable pure-grade family's. This is a requested balance policy,
  not an independently verified universal rule of SW.
- At least one family per vanilla playable race: eight race families minimum,
  plus fodder and any extra families needed for gameplay coverage.
- Plan the full family catalogue ahead of production, even when only some are
  implemented initially. At least some 2-star and 3-star members remain valuable
  staples, with higher-grade alternatives rather than universal obsolescence.
- Begin with real SW staple kits: record their version, skills, formulas,
  cooldowns, effects and team purpose, then map those mechanics to WoW names,
  icons, animations and race/class identities. Do not invent a vaguely similar
  WoW rotation and label it a semantic copy.
- Low-grade silver-star-style creatures such as kobolds can fight and equip gear;
  they primarily serve as fodder. Visible equipment capability requires a model
  audit and is separate from eligibility to equip stat-bearing items.

## 5. Acquisition (41–50)

- Guaranteed introductory summons; derive the starter lineup from staple-role
  mapping, rather than the current five mock starters.
- Catalogue all scroll categories in the selected reference scope, even if some
  are unavailable in alpha. Unavailable means visible/documented status as decided,
  not a promise that unavailable content is implemented.
- Propose pool rules, source/exclusivity mapping and targeted acquisition.
- Pity is wanted; duplicate protection is not. Keep all rates and pity settings
  centrally organized and editable.
- Mystical-style natural-5-star base rate: 0.5% (one in 200 per independent pull).
  Pity increases the realized rate; “one in 200” is not a guarantee by pull 200.
- Targeted acquisition/pieces are wanted in principle; exact routes need review.
- Answer 50 rejects the proposed batch-summon/reveal-skip/immediate-duplicate
  handling convenience bundle. Do not add it by default.

## 6. Progression (51–60)

- Maximum levels by current grade: 1-star 10, 2-star 20, 3-star 30,
  4-star 40, 5-star 50, 6-star 60.
- EXP goes to fielded participants, including defeated participants. Max-level
  participants still consume their share. No bench EXP for now.
- Evolution uses same-grade fodder, does NOT require maximum level, and does NOT
  reset level. Exact fodder count and costs are proposed using SW semantics.
- Same-family duplicates across elements provide skill-ups. Choice/randomness,
  universal materials and caps remain concrete SW-derived proposals.
- Awakening effects, grade-stat relationships and material equivalents are to be
  inferred from the selected reference and offered for confirmation. The older
  fixed “four skills plus a fifth awakened skill” is not silently resolved.

## 7. Combat and observability (61–80)

- Manual skill/target control with optional auto-battle; inspect skills/effects
  before committing. Full selected effect vocabulary is required.
- A leader's death does not remove its leader bonus.
- Answer 67 says no party or leader changes between waves OR floors. Floor scope
  needs clarification for ToA; do not silently assume SW-style free team changes
  between separate floor attempts.
- Targeting, attack-bar timing, ties, transitions, surrender, defeat, boss rules,
  reactions, turn ticks and stat caps require a sourced SW-derived rules proposal.
- Detailed logs are required outside the battle HUD, with enough provenance to
  explain results and retune the game. Include rules/content versions, seeds,
  actions, targets, source effects, random rolls, modifiers and rewards.
- Balance values, rates, curves, costs and policy switches must be organized for
  later tuning/customization. Logging must be bounded and configurable; do not
  let auto-battle create unbounded files.

## 8. Equipment and management (81–100)

- Armor classes are exclusive: plate users start in plate, not lower armor tiers.
  Weapon proficiency follows a proposed vanilla class matrix. Weapon types add
  no extra combat systems beyond existing appearance/proficiency/stat rules.
- The existing team-armor-band idea remains desired unless Nico accepts a better
  SW-compatible alternative. Do not quietly remove it while proposing one.
- One item belongs to one gameplay set. Team-wide sets use Fight-style stacking
  as the semantic reference; exact thresholds across 17 slots need approval.
- Innate stat lines can occur at every quality, including Common/white; they are
  never guaranteed, including on Legendary. Chances are editable.
- +12 cap and +3/+6/+9/+12 milestone rolls remain. Upgrades always succeed.
  Default action is next milestone, with a +1 option too.
- Gold is the favored upgrade currency, pending final economy confirmation.
- Selling is required; salvage/destruction may be proposed.
- Equip/unequip/transfer is free initially. Preserve configurable cost policy for
  later changes. Saved equipment presets are NOT required now; future support is.
- Inventory capacity must be very generous. Full filter/search, lock, comparison,
  bulk-management and a suggest-gear feature are required in alpha.

## 9. Scenario (101–104)

- Stage counts and target slots vary by zone. Do not force 17 regular stages plus
  a boss into every zone. Early zones omit neck, rings and trinkets; progressively
  introduce all 17 slots around the tenth progression chapter, pending proposal.
- The 17-slot inventory has 12 non-accessory slots and 5 accessories. Therefore
  12 slot-targeted regular stages plus a boss gives an initial 13-stage chapter;
  this arithmetic is a proposal, not a newly accepted count.
- Previous stage and previous-zone boss gate campaign entry. No fresh-profile
  skipping directly to a boss. Exact graph branches and Hard unlock rules await review.
- Wave composition and difficulty behavior follow concrete SW-derived proposals.

## 10. Changes the code will eventually need (not performed in this pass)

- Member-level natural grade, authored family sharing and passive skills require
  changes to existing family/kit models and loader constraints.
- Variable stages and slot pools require replacing hard-coded 18-stage/17-slot
  validation, not just changing zone JSON.
- Owned summons, equipment ownership, storage and persistence must be connected.
- UI artwork extraction and dynamic gear rendering need production coverage;
  the current fixed Human Male proof is not general equipment rendering.
- No build, runtime launch, deployment, save conversion or gameplay-code mutation
  is part of this specification review.

## Reference discipline

The old systems map is a code/content snapshot plus mixed-confidence research.
“Certain” without a traceable source is not verification. Separate reference-era
facts, explicit owner decisions, pending adaptation proposals and actual runtime
status. Store the source/version for every borrowed kit; do not blend first- and
second-awakened or modern skill revisions into an alleged early-game kit.
