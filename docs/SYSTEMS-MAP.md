# Semantic systems map — alpha candidate

Reconciled 2026-09-05 against the approved [alpha specification](ALPHA-SPEC.md). This replaces the pre-answer snapshot, preserved in [history](history/SYSTEMS-MAP-pre-alpha.md).

“Implemented” below means source, reachable UI, persistence where needed, editable content and build/test evidence. It does **not** mean an owner has accepted the running presentation. See [implementation status](IMPLEMENTATION-STATUS.md) for the exact verification boundary.

## Identity and rules

The game borrows SW's collection, progression and tactical roles, then expresses them through Azeroth names, models, equipment and locations. Earth occupies SW's Wind position. Source spell IDs select assets; they do not import WoW damage or class balance.

A player family is **race × sex × class**. Male and female are distinct mechanical families. Family titles are authored archetypes such as Human Fighter, Human Duelist, Orc Brute and Orc Reaver. Ordinary elemental members express specializations; Light/Dark use hybrids. A shared skill backbone is intentional. Awakening reveals an invented catalogue name; duplicate summons share that name but have separate owned instance IDs and equipment.

There is no player faction. Both starting homes and both factions' summon families belong to the same collection. Narrative quests are deferred; achievement-like unlock/reward milestones remain part of progression.

## Player-facing systems

| SW meaning | Azeroth implementation and UI | Rules and persistence |
| --- | --- | --- |
| Island and walking collection | Northshire / Valley of Trials refuges, wandering 3D summons, clickable client-derived service props | `HomeActions`, `RefugePresentation`; home zone and account upgrades persist |
| Monster catalogue | 20 player families / 100 members plus 8 creature families / 40 members | `families.json`, `PlayerFamilyIdentity`; 80 player families / 400 members planned separately |
| Owned monster | Individually owned summon, current grade/level/EXP/awakening/skill tracks, protection flags | `OwnedSummon`, `PlayerProfile`; stable instance identity |
| Monster storage | Active collection, storage and unclaimed shrine holding; searchable paginated collection | Editable 200 / 2,000 / unlimited capacities |
| Summoning circle | Shrine ritual and 3D reveal; claim from shrine before use | Nine random pools, deterministic saved seed, material/gold transaction |
| Mystical / elemental scrolls | Ordinary Fire/Water/Earth pools; 0.5% natural-five base chance | Ordinary and elemental pulls share hard pity 400; no duplicate protection |
| Light & Dark scrolls | Separate pool and currency | Separate hard pity 500; base rates are versioned pool data |
| Guaranteed / selective summons | Saved pending ten-choice divination; deterministic guaranteed pools | Selection survives reopening; no new random roll on selection |
| Exclusive summoning | Rotating member selection and limited offers | Weekly selection/stock and ordinary pity policy are explicit data |
| Fusion / pieces | Binding rituals and member-specific summon pieces | Validate owned ingredients, consume once, return worn gear, reveal acquired unit |
| Power-up | Feed eligible fodder or spend training tomes; paginated fodder search | Gold and EXP costs, same-family random eligible skill-up; protected/team units cannot be consumed |
| Evolution | Raise current grade through six stars | N same-grade fodder plus gold; no max-level requirement, no level reset |
| Awakening | Essence-funded stat/skill development and permanent invented proper name | Per-member awakening rules; no automatic fifth skill |
| Skill-ups | Duplicate family members and tomes | Authored damage/proc/recovery/cooldown steps; four normal slots, optional fifth |
| Leader skill | First team member supplies separately scoped team benefit | Applies to base stats; survives leader death |
| Saved teams | Collection → Teams | Up to 32 named ordered instance lists; loading preserves gear and rejects missing/stored members |
| Rune ownership | Equipment belongs to one summon or the backpack | Single item registry plus exclusive owner-slot references; two-hander occupies both hands |
| Rune manager | Collection / gear workshop: filters, comparisons, bulk sale/salvage/protection, buyback and suggestions | 10,000-item default capacity; suggestions explain scores and never auto-equip |
| Rune sets | 21 named Azeroth sets | Small/large sets require 4/8 pieces; 8+4+4 plus a flexible slot; party scope for team sets |
| Rune enhancement | +1 or next milestone, through +12 | Always succeeds; substat randomness at +3/+6/+9/+12; innate possible at every quality |
| Enchantment gems / grinds | Gear-bound substat replacement and bounded improvements | One replaceable position per item; no extra socket-stat layer, artifacts or full reappraisal |
| Equipment visuals | Natural appearance plus worn atlas layers, geosets, helms, shoulders, cloaks and hand models | Armor proficiency, hand constraints and visuals are separate from stat budgets |
| Armor type | Cloth/leather/mail/plate proficiency and visual identity | All four classes cover eight body slots and are farmable from the opening chapter; equal roll budgets, no hidden plate advantage |
| Appearance choice | Collection → Appearance | Legal skin/face/hair/facial choices; family race and sex remain fixed |
| Shop and crafting | Rotating merchant, fixed vendors, arena vendor, gear crafting | Persistent stock, gold/material sinks, deterministic item rolls and protected transactions |
| Glory buildings | Refuge/account improvements | Five ten-level upgrade tracks; bonuses apply once and service props show progress |
| Challenge rewards | Milestones for campaign, dungeon, roster, arena and world boss | One-time claims, stable IDs and explicit reward wallets |

## Combat meaning

| Reference concept | Implemented behavior | Editable source / implementation |
| --- | --- | --- |
| Turn order | Speed-based attack-bar ticks, overflow and deterministic ties; extra turns separately resolved | `combat-reference.json`, `BattleSession` |
| Damage and resistance | Community-documented SW defense equation, crit/glance rules, separate activation and resistance rolls | `CombatMath`; exact conventions in [SW-REFERENCE-LEDGER](SW-REFERENCE-LEDGER.md) |
| Modern hit behavior | Crushing disabled, Despair checks first hit even on glance, bar absorption transfers only what was removed | Combat rules and focused regressions; explicit modern-rule selection |
| Effects | 35 effect definitions including buffs, breaks, control, DOT, immunity, shield, cleanse/strip, revive, bar effects and delayed bombs | `effects.json`; durations, magnitudes and skill applications are data |
| Shared / passive skills | Authored backbones, active/passive slots, trigger timing, optional fifth positions | `skills.json`, `SummonTraining`, `BattleSession` |
| Manual battle | Choose a legal skill and target; actor/skill/target validation uses the same engine as auto | `BattleChoice`, persisted `BattleCommand`, encounter UI |
| Auto battle | Deterministic skill scoring and lowest-health / boss / support target priorities | Chosen priority is part of the saved command; Lich AI accounts for barriers and blocked bar effects |
| Repeat battle | Real encounters and rewards at 1x/2x/3x presentation speed | Current UI offers 1/5/10/25 runs; defeat, capacity and Legendary stop condition end repeats |
| Multi-wave stages | HP/status/cooldown state carries between waves; team is fixed for the encounter | `ActiveEncounter`, seeded replay; scene transitions follow the same event stream |
| Multi-hit mechanics | Individual hits consume barriers; retargeting/final sweeps, actual-damage drain and counters | Lapis mapping and boss/set regression tests |
| Visual feedback | Per-skill cast/strike/shot gestures, terrain-following approach/return, equipment-aware casting, elemental source effects/sound and timed hits | `BattleActionPresentation`, `WorldStage.Choreography`, `PackSpellVisuals`; [571-action audit](SPELL-ANIMATION-AUDIT.md) |

The underlying engine is SW-inspired and source-referenced; it is not Com2uS server code. Unknown patch versions, project coefficients, racial additions and incomplete visual fidelity are labeled rather than presented as exact reproductions.

## World, encounters and rewards

| SW activity | Azeroth location / alpha content | Core contract |
| --- | --- | --- |
| Scenario | 23 Eastern Kingdoms chapters plus Valley of Trials; 343 authored stages, three difficulties | Stable geographic IDs, prerequisite graph and surveyed 3D encounter positions |
| Scenario difficulty | Normal / Hard / **Heroic** | Previous stage and preceding chapter boss gates; Normal boss → Hard, Hard boss → Heroic; old “Hell” save spelling migrates |
| Progressive rune slots | Start with 12 ordinary gear stages plus boss | Neck at tier 3, rings at 5/6, trinkets at 8/10; branches share progression tiers |
| Giant's Keep | Deadmines / Sneed's Shredder, B1–B10 | Complete source wave-stat records; seventh-hit counter and tower interactions |
| Dragon's Lair | Blackrock Spire / Overlord Wyrmthalak, B1–B10 | DOT, immunity/cleanse tower, low-health rage and retaliation against tower killers |
| Necropolis | Scholomance / Ras Frostwhisper, B1–B10 | Multi-hit barrier, speed/bar restriction, captured soul/rescue, drain/growth, destruction and resurrection |
| Attribute / magic halls | Five elemental sanctums plus Arcane Confluence, B1–B10 each | 60 source-stat floors; keeper and authored crystal roles; common and elemental essence rewards |
| Rift raid | Onyxia's Brood in Wyrmbog, five tiers | Three finite parties, first two slots frontline, source-derived skill contracts and explicit project boss stats |
| Private co-op | Activities → Onyxia → Private co-op | Owner-hosted IPv4 TCP room, three seats, shared deterministic seed, per-seat turns, room proof and round/revision checks |
| Helper partners | Empty seats / disconnected partners use finite authored teams | Fixed grade, level and real gear; ordinary AI, no hidden scaling or guaranteed success |
| Arena | Gurubashi, ten authored defenses with deterministic weekly equipment | NPC 4v4, manual/auto offense, rating/ranks, weekly claims; no live/RTA arena |
| Trial of Ascension | Trial of Medivh, vanilla Deadwind exterior slices | 100 Normal + 100 Hard floors, three waves each, seven monthly themes, boss every tenth |
| Trial bosses | Giant/Dragon/Lich echoes; arcane keepers on 90 and 100 | Authored level/gear curves, immunities and boss tuning; final boss Echo of Medivh; change teams between floors only |
| World boss | Azuregos expedition in Azshara | Up to 20 eligible summons, weighted roster contribution, persisted 30-second expedition, ranks/rewards and 3D presentation |

Eastern Kingdoms coverage means its campaign route is playable through authored slices. It does not mean every original zone quest, city interior, NPC, encounter or square kilometer has been reproduced. Stage enemies and tower themes deliberately reuse the initial catalogue. Additional Kalimdor/world entries remain planned content. Narrative quest chains and guild competition have not been silently counted as implemented.

## The staple-to-class bridge

Full per-member details live in `content/planning/semantic-kit-map.json`: source monster and skill IDs, first-awakening endpoint stats, source URL, exact source slots and authored additions.

| Source tactical role | Initial Azeroth examples | Shared intent |
| --- | --- | --- |
| Belladeon | Light Dwarf Hearthpriest; Water Human Vindicator | Defense break, strip, team healing and tempo |
| Shannon | Earth Night Elf Grovekeeper; Earth Tauren Spiritcaller | Glancing pressure, slow, team attack/defense support |
| Bernard | Earth Troll Headhunter; Earth Human Duelist | Speed-based attack, breaks and team tempo |
| Konamiya | Water Dwarf Runekeeper; Water Tauren Earthspeaker | Control, ally turn support, team cleanse/heal |
| Sigmarus | Water Gnome Arcanist; Water Troll Spearstalker | Control and enemy-max-health damage |
| Lapis | Water Gnome Spellweaver | Multi-hit opening/final sweep, retargeted defense breaks, actual-damage drain/bar absorption |

These are gameplay mappings, not a claim that every elemental variant exactly copies all three source skills. Other elements replace selected riders, family grades can change budgets, and fourth racial skills are authored adaptations. Lapis's last-sweep coefficient is explicitly provisional. The original Human Fighter and simple creature kits use the shared SW-style engine without being advertised as exact named-staple conversions.

The [family plan](FAMILY-SEMANTIC-PLAN.md) names/specifies all 80 intended player families. Sixty of those families remain future content authoring; the alpha does not pretend that unbuilt kits are playable.

## Persistence, diagnostics and extension

`GameContentLoader` loads and cross-validates the rules, families, skills, visuals, activities and progression graph. Twenty-eight generated JSON schemas describe serialization contracts; the runtime adds cross-reference, range and gameplay validation.

`PlayerProfile` owns inventory, summons, teams, progression, currencies, stock, milestones and encounter state. Entry reserves a seed; commands replay deterministically; settlement grants rewards once. Atomic save replacement keeps a backup. Recovery requires an explicit choice in the owner-operated UI and preserves the rejected file. Content changes cancel stale encounters without reusing their reserved seed.

Diagnostics keep rule/content fingerprints, commands and bounded battle evidence outside the normal HUD. See `BattleDiagnostics`, `ProfileSaveService` and `GameApp.Profile`. Private-room snapshots contain only the selected party, worn gear and relevant account stat upgrades; currency, reserve collection and saved teams are excluded.

Use [CONTENT-AUTHORING](CONTENT-AUTHORING.md) for the tuning directory and regeneration/build order. Adding content within these systems should require new data and source asset bindings, rather than another gameplay architecture project. New kinds of gameplay mechanics still require code and tests.

## Remaining acceptance

The source/build candidate must pass [owner acceptance](ALPHA-OWNER-ACCEPTANCE.md): actual 3D/UI appearance, all race/sex equipment combinations, interactive networking, interrupted-session recovery and measured performance. Current presentation limitations include simplified source FX tracks/ribbons, generic helmet hair hiding, unsupported armor atlases on non-player creature rigs and limited environment fidelity. These are documented limitations, not a claim of visual parity with the full WoW client.
