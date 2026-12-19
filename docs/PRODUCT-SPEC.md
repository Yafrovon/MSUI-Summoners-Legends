# SuperUI-War · Product specification

**Revision 1 · 17 December 2026 · Working title “Scrolls & Slots”**

This is the current design reference for the whole game. The September concept and the runnable desktop prototype describe an earlier design. See [delivery and verification](VERIFICATION.md) for what exists, how to migrate it and what counts as finished.

[Player journey](#player-journey) · [Camps](#camps) · [World](#world) · [Collection](#collection) · [Glyphs](#glyphs) · [Combat](#combat) · [Repeat battles](#repeat-battles) · [Presentation](#presentation) · [Decisions to validate](#decisions-to-validate)

**How to read this document.** Unmarked requirements record the agreed direction. A **default** is a working design choice that can be tested and revised. **Targets** describe the desired experience to measure. **Examples** illustrate content that still needs authoring. When a decision changes, update the affected rule here and its test in the verification plan together.

## Source and installation

The source distribution contains authored rules, game values, spells, effects, original ability art and matching launcher art for Windows and Android. Build portraits, UI and item artwork, models, terrain, audio, fonts and other client media on the player's machine from their own MPQ archives. Keep that media outside the source distribution and application packages. A clean installation must work with the [included extractor](../tools/extractor), independent of a sibling checkout or a running database. See [the install guide](../INSTALL-AGENT.md).

## Player journey

Build a landscape, touch-first, turn-based collector RPG for modern Android and PC. Keep the clarity, tactical depth and sense of discovery of early-2020s Summoners War. Use Azeroth's inhabitants, landscapes, settlements and dungeon identities to make the world worth collecting and revisiting. Every reward is earned in play. No real-money economy.

**J1 · The core loop.** Return to a living camp, choose a goal, field a team, watch or direct the fight, then decide what the rewards change. A new summon can solve a boss mechanic. A better glyph can change the order the team acts. A raid victory can change how a favorite unit looks. Keep the next useful action accessible from the results screen.

**J2 · First session example.** A recruit in mismatched gear greets the player in Northshire. Open a scroll at the circle, inspect the new ally and take a three-unit party to the vineyards. A defense break sets up the recruit's first big hit. Equip the first glyph from the victory screen. The Chronicle points to the next encounter and shows the chapter reward. At the regional boss, the player can return to a named stage for a missing slot or a native ally. A later Chronicle goal brings the player back to see that same recruit awaken in a full suit of armor.

**J3 · Adventurer's Chronicle.** A permanent account guide links each objective to the screen that advances it. Show current count, completion, preview, claim state and next destination. Count prior accomplishments where the objective permits. Credit completed actions even when the chapter is hidden. Persist claims atomically so retries and reloads award each prize once. Keep the guide available without forcing experienced players through repeated tutorials.

| Milestone | What the player learns | Example prize |
|---|---|---|
| Settle in | Visit the circle, summon, inspect and form a party | Guaranteed support ally |
| First expedition | Complete a region and recruit a native creature | Scrolls and gold |
| First build | Equip a two-piece set, compare stats, enhance and swap | Blue starter glyphs for missing slots |
| Turn the tide | Set up a debuff and use a counter to a boss mechanic | Skill-up material |
| Awaken an ally | Find the elemental sanctuaries and awaken | Camp improvement |
| Enter the dungeons | Win an eligible dungeon and inspect its set pool | Scrolls and a dungeon shortcut |
| Build a specialist | Reach six stars and level 60, save a team | Rare skill-up creature |
| Broaden the roster | Establish an Arena defense and climb the tower | Light/Dark scroll progress |
| Assemble a raid | Prepare three squads and complete a raid | Eligible family skin and camp trophy |

These are example chapter beats. Keep the guide's direct glyph rewards at blue or below. Dungeon milestones should take the player to the source of purple and orange drops.

**J4 · Long-term goals.** Give players reasons to build a fast farming team, a control team, a boss team and a deep raid roster. Track discovered family members, awakened forms, origins, skin unlocks and milestones in the collection journal. Missing entries should explain how to find them. Permanent achievements carry the progression. Keep daily chores, extra currencies and overlapping upgrade systems out of the critical path.

**Collection journal.** Render each family portrait from its awakened model. Mark owned elements on the portrait. Show one live, rotatable model alongside the selected member's abilities, scaling stats, leader scope, passive when present, and awakening change. Preview recruit, awakened and raid appearances without spending resources or unlocking them. Tap an ability to see the cast and return to the same selection. Compare all five awakened kits side by side by skill slot. Allow inspection before acquisition and link to the roster or an acquisition source. Distinguish current ownership from lifetime discovery.

## Camps

**H0 · Scale and population (18 December).** Offer at least ten unlockable homes. The first candidate list is Northshire, Valley of Trials, Shadowglen, Deathknell, Coldridge Valley, Bloodhoof Village, Lakeshire, Sen'jin Village, Booty Bay, Moonglade, Gadgetzan and Winterspring. Each home supports 30–40 simultaneous owned summons when the roster permits. Show actual individuals, never duplicate a favorite to fill space. Residents walk between landmarks, pause to rest, socialize or practice and react to nearby activity. Use appropriate ground and flight paths, personal space, recovery from blocked paths and a movable camera with pan, rotation and zoom. Keep taps aligned with moving units. Profile animation detail and culling at 40 residents on phone and PC.

**H3 · Building progression.** Keep upgrades focused on collecting and team building. Training grounds grant passive XP up to the current cap. Resource buildings accumulate gold to a visible cap. Storage, the summoning circle, defensive structures and elemental monuments gain visual tiers and useful capacity or clearly capped effects. Trophies, habitats and fountains give residents destinations. Use account-wide unlocks with per-home placement, a single collect action and clear upgrade cost and benefit previews. Avoid construction queues, upkeep, mandatory daily collections and settlement management as battle prerequisites.

**H1 · Home.** A bounded, live section of the actual in-game map is the player's home screen. Preserve its authored terrain elevations, paths, architecture and scenery. Use the available open ground. A camp's movable services and decorations sit on top of the original map. The camera may hide a foreground tree to reveal a resident or site. Keep buildings that cover terrain openings visible. Support dragging to pan, rotation controls, wheel and pinch zoom, centering and a reversible overview. Summons roam, idle and interact at recognizable landmarks. Tapping one opens its unit card. Buildings and a compact shortcut menu open the same services. Preserve a clear route to battle, roster, summons, glyphs and Chronicle on a phone.

**H2 · Choice and growth.** Unlock more settlements through campaign and account milestones. Switch freely among unlocked camps without losing services, progress, units or inventory. Each camp has its own authored layout and visual improvements as the account grows. A player who never edits anything gets a complete, attractive settlement. Optional editing supports placement, decorations, favorite residents, undo and restore to the current upgraded default. Persist layouts per camp. Prevent overlaps, unreachable services and units trapped by decorations.

**Default.** Start with Northshire. The Valley of Trials, Shadowglen and Deathknell are examples of later homes. A move changes scenery and residents' placement, with the same story route and access to account features. Open services as the player needs them.

| Landmark | Function |
|---|---|
| Summoning circle and barracks | Scrolls, roster, skills, awakening and evolution |
| Inscription table | Glyph comparison, builds and enhancement |
| War table | Campaign, unlocked dungeons, tower, world boss and raids |
| Library and monuments | Chronicle, journal, achievements and displayed trophies |
| Arena entrance | Defense setup, rivals, battles and standings |

## World

**W1 · Scope.** Cover the Vanilla-era Eastern Kingdoms and Kalimdor, their starting areas, zones, dungeons and raids. Use fitting TBC and Wrath models, equipment and visuals as an expanded art library. Expansion geographies and campaigns are outside this scope. Maintain an inventory of actual destinations and their playable entrances before claiming world coverage. Placeholder rows do not count.

**W2 · Navigation.** One straightforward campaign route. The continent map shows progress and a clear next region. A regional map needs seven readable encounter points, their rewards and an obvious boss. A milestone unlocks a separate dungeon menu with a choice of farming destinations. Return directly to the last farmed stage or use a set's source link. Keep story order independent of which camp is active.

**W3 · Seven encounters per region.** Stages 1–6 target slots I–VI in order. Stage 7 is a named regional boss with all six slots in its pool. Assign a regional set and make every glyph set farmable somewhere in campaign. Regular encounters can have multiple waves. Give the boss a mechanic that uses something the player just learned. Difficulty changes can improve stars, odds and challenges. The campaign quality ceiling always holds.

| Elwynn example | Stage identity | Glyph | Encounter lesson |
|---|---|---|---|
| 1 | Northshire Vineyards | I | Focus a target |
| 2 | Echo Ridge Mine | II | Speed changes turn order |
| 3 | Goldshire Outskirts | III | Protect a fragile ally |
| 4 | Fargodeep Mine | IV | Set up a critical hit |
| 5 | Crystal Lake | V | Survive a wave with healing |
| 6 | Brackwell Pumpkin Patch | VI | Land or resist control |
| 7 | Riverpaw camp · Hogger | I–VI | Break defense and handle adds |

**Default.** Use Normal, Hard and Hell. Start with a complete Normal route and unlock the dungeon menu early enough to improve the first real team. Stage details show team limit, enemy elements, possible drops, stars, quality ceiling and native recruits before battle.

**W4 · Native recruits.** Appropriate campaign stages can drop local natural one-, two- and three-star summons. List family, element and source in the journal. Reserve higher grades for other sources. Tune recruit frequency with measured runs per recruit. No exact borrowed probability has been established.

**W5 · Destinations beyond the route.** Every mode needs a distinct reason to return.

| Destination | Purpose and reward |
|---|---|
| Set dungeons | Focused pools of sets with escalating difficulty and access to Epic and Legendary glyphs |
| Elemental sanctuaries | Awakening materials, with clear family requirements and source links |
| Challenge tower | Changing tactical restrictions and milestone rewards for a varied roster |
| World boss | Reward investment across the collection |
| Raids | Multi-squad mechanics, high-grade glyph opportunities, trophies and cosmetic unlocks |
| Arena | Set a defense, fight AI-controlled opponents locally, climb standings and earn rewards |

Allow a solo player to supply all three raid teams. **Default.** Start with independent squad assignments and a shared boss objective. Prevent simultaneous reuse of a unit or glyph across squads. Reserve a small interface for optional friends, shared defenses and cooperative squads later. All progression remains playable locally with bots and without a server.

## Collection

**U0 · Scope and records (18 December).** Survey local models and spawn data first. Aim for 100–150 distinct families, each with five named elemental members. A different skin or color alone does not justify a family. Keep candidates separate from playable records. The Excel catalog must trace each member to family, role, grade, origin, appearance, five awakened names per family, ability slots, shared colors, leader effect, passives and awakening changes. Each spell needs its target, scaling, odds, cooldown, restrictions, choreography, audio and evidence. Mark deliberate reuse. Compare motion against the closest other family and record both clips, distinctions and outstanding similarities before marking uniqueness verified.

**U7 · Awakening.** Allow skill improvements, new passives, newly unlocked signatures and substantial kit transformations depending on the member. Show exactly what changes before spending shards. Memorable two- and three-star members can receive bespoke signatures. Sharing attacks within or across families is valid when documented with the tactical and visual reason.

**U1 · Families.** Collect inhabitants of Azeroth, including humanoids, beasts, monsters and unusual creatures. A family has a recognizable silhouette, combat theme and five members — Fire, Water, Wind, Light and Dark. A Human Wizard and a Troll Magi deserve different tactics, animation, personality and spell design. Changing the model alone does not establish a new family.

**U2 · Member design.** Define natural stars, attainable sources, role, base stats and growth, kit, AI preferences, awakening, presentation and a personal awakened name for each member. Share a recognizable family basic. Let groups of elements share a second move or signature in overlapping combinations. The five members should have distinct tactical kits. A palette, name or scaling change alone does not count. Give a shared move the same name, symbol, core effect and motion across elements. Keep elemental coloring, affinity, role scaling and upgrades explicit. Add a fourth skill or leader effect where it improves the kit. Awakening can improve a skill, add a passive or change a stat. Keep useful natural three-stars viable in endgame teams.

| Example | Shared family idea | Fire | Water | Wind | Light | Dark |
|---|---|---|---|---|---|---|
| Human Wizard | Build arcane charges | Multi-hit burst | Freeze | Shield | Cleanse | Steal buffs |
| Troll Magi | Mark enemies with hexes | Detonate marks | Suppress healing | Spread poison | Spirit revival | Health exchange |
| Riverpaw Gnoll | Hunt a weakened target | Bleed | Slow | Chase | Guard | Ambush |

**U3 · Stars, levels and investment.** Natural grade records starting rarity forever. Current stars control the level cap. One through six stars cap at 10, 20, 30, 40, 50 and 60. Evolution, awakening and skill levels are separate. Keep evolution costs predictable and the effort meaningful, with little repetitive preparation. Duplicates and a rare universal skill-up creature improve skills.

**Default.** Use a simple published evolution cost by current star tier, bulk selection of eligible fodder and earned evolution materials. Avoid chains of manually raised fodder. Protect locked, favorited, equipped, assigned and last-owned members from automatic consumption. Show a preview, cost, exclusions and exact result before consuming anything. Family duplicates can feed skills across elements. Validate costs and level carryover before making either permanent.

**U4 · Special families.** Design a few multicolor legendary families with a memorable route to a specific member, for example an early fusion whose cleanse makes a new boss accessible. Other colors should have distinct kits and sources. **Default.** Use original family members for collection and keep famous named figures available for story and encounters. Specific named playable exceptions remain open.

**U5 · Summoning economy.** Target **1% natural five-star probability per standard eligible summon**. Show the actual pool and odds before spending scrolls. Tune scroll supply alongside probabilities. Light/Dark members should be meaningfully rarer and attainable through regular play. Interpret the suggested 50% rarity difference provisionally as about **1.5 times the expected effort** for a comparable grade, including scroll supply. Measure earned opportunities per hour separately from conditional odds. Avoid penalizing both sources at once. See [economy tests](VERIFICATION.md#economy-tests).

### Appearance and raid skins

**U6 · Art direction.** Each member has an authored starting outfit or creature model and an unmistakable awakened form. A recruit can start in awkward hand-me-downs and awaken wearing Valor. Change equipment, silhouette, motion, magical details and effects as appropriate. Preserve recognizable proportions, skin and hair. Show the element through materials, trim, weapons, effects and readable icons: every unit's gear and every creature's hide is shifted toward its element, as [element colours on units](#element-colours-on-units--19-december-2026) describes. Glyph changes never alter appearance.

**Skin policy.** Use a small catalog of complete optional looks. Assign each skin to an explicit list of compatible families based on role, rig, weapon animations and visual identity. A warrior's raid plate can fit the Human Warrior and a compatible Orc fighter after review. It should never appear automatically on every biped. Offer beasts an equivalent trophy form such as a marked hide, spirit mane or fitted barding. Preserve the unit's element and readable silhouette. Test idle, cast, strike and defeat for clipping before adding a family to the list.

**Default.** First clear of a qualifying raid tier grants an account-wide appearance for eligible families, including later acquisitions. Preview recipients before entry. Apply to awakened members, switch back freely and preserve the selection per member. Skins carry zero stats. No per-piece wardrobe or armor proficiency is required for progression.

## Glyphs

**G1 · One equipment system.** Every unit has six universal positions. The same glyph can move from a wolf to a wizard. Each physical glyph has a unique identity, one position, one set, a star grade, a quality, a main stat, up to four regular substats, an optional innate and an enhancement level. Its name and art can recur across sets. Its set is fixed on acquisition. No other equipment contributes stats.

| Position | Allowed main stats |
|---|---|
| I | Flat ATK |
| II | ATK%, HP%, DEF%, SPD |
| III | Flat DEF |
| IV | ATK%, HP%, DEF%, CRIT Rate, CRIT Damage |
| V | Flat HP |
| VI | ATK%, HP%, DEF%, Accuracy, Resistance |

Exclude flat HP, ATK and DEF from variable main slots at every grade. SPD remains available on II. Keep main-stat curves and substat weights in editable data. Star grade controls magnitude. Quality controls how many regular substats are present at drop.

**G2 · Source and quality rules.**

| Quality | Color | Starting regular substats | Eligible sources |
|---|---|---:|---|
| Common | White | 0 | Campaign, eligible dungeons and raids, starter rewards |
| Uncommon | Green | 1 | Same |
| Rare | Blue | 2 | Same |
| Epic | Purple | 3 | Eligible dungeons and raids only |
| Legendary | Orange | 4 | Eligible dungeons and raids only |

Every set is available through campaign up to blue. Purple and orange require eligible dungeon or raid play, including for first clears. No campaign boss, difficulty, mailbox grant, crafting recipe or direct Chronicle reward bypasses that gate. An enhancement never changes quality. Dungeon pools should be focused enough to farm a chosen set. Avoid a new crafting economy until drop testing justifies it.

**G3 · Rolls.** Select distinct regular stats, excluding the main stat. A Legendary has strong starting rolls within the normal ceilings and can have a fixed innate line. The innate consumes no regular slot, can roll exceptionally well at creation and never receives enhancement rolls. **Default.** Exclude duplicate innate and regular stat types. Start the endgame substat pool with the following inclusive values. Apply them both to initial lines and increments. Lower-star ranges and Legendary weighting require testing.

| Endgame substat | One roll |
|---|---:|
| SPD | 4–6 |
| HP%, ATK%, DEF% | 6–8 percentage points |
| CRIT Rate | 4–6 percentage points |
| CRIT Damage | 5–7 percentage points |
| Accuracy, Resistance | 6–8 percentage points |

**G4 · Enhancement.** Spend gold for guaranteed success. Preview total cost and upgrade instantly to a chosen milestone. Increase the main stat to +15. At +3, +6, +9 and +12, add a missing regular line until four exist, then improve one existing regular line. At +15 improve the main stat only. Display each rolled change. An Epic adds its fourth line at +3 and upgrades existing lines three times. A Legendary upgrades existing lines four times. No failure, downgrade or paid retry.

**G5 · Builds.** Swapping and removing glyphs is free. Inspect before and after stats, broken and completed sets, speed order, current wearer and source. Provide inventory filters, locks, favorites, saved builds and team presets. Applying a preset previews affected teammates and missing pieces. Resolve ownership changes together so a failed apply leaves the old builds intact. One glyph may appear in multiple saved plans, but can only be worn by one unit at a time.

### Initial set catalog

**Default tuning.** Two- and four-piece combinations permit a 4+2 build or three pairs. Show counts and active effects. Repeated stat pairs stack additively. Define trigger limits, duration, stacking and boss interactions for special sets before shipping them.

| Set | Pieces | Initial effect |
|---|---:|---|
| Fortitude | 2 | +15% HP |
| Precision | 2 | +12 percentage points CRIT Rate |
| Bulwark | 2 | +15% DEF |
| Insight | 2 | +20 percentage points Accuracy |
| Resolve | 2 | +20 percentage points Resistance |
| Haste | 4 | +25% SPD |
| Wrath | 4 | +35% ATK |
| Ruin | 4 | +40 percentage points CRIT Damage |
| Bloodthirst | 4 | Heal from damage dealt |
| Retribution | 2 | Chance to counterattack |
| Frenzy | 4 | Chance to gain another turn |
| Sanctuary | 2 | Opening immunity |
| Aegis | 2 | Opening team shield |
| Dominion | 4 | Chance to stun |

**G6 · Value of a run.** Target three to four hours for a very good, intentionally targeted endgame piece. Functional sets arrive much sooner. Perfect rolls remain a long pursuit. Include unwanted drops, enhancement costs, travel between runs and failed attempts in this measurement. Monitor the unlucky tail as well as the median.

## Combat

**C5 · Leadership and passives.** The designated leader supplies one stated squad bonus. Scope may be global, a specified activity or a subset of allies. List eligible activities and recipients, show active or inactive before entry, and show the reason an effect is inactive. The first slot of each raid squad leads only that squad. Use the same eligibility on attack, defense and auto. Apply once, never once per wave. Passives belong to their bearer independently of leadership. Expose triggers, targets, thresholds, limits, timing, awakening requirements and feedback on activation.

**C6 · Encounter pacing.** Standard dungeons have four encounters with a mid-boss in the second. Standard raids have five with a mid-boss in the third. Squads cover waves 1–2, 3–4 and 5. Carry HP, shields and cooldowns within each squad and score seals only on handoff. In Shadowfang Keep, each living escort heals Baron Silverlaine for 10% on his turn. In Molten Core, each living escort absorbs 25% of Garr’s incoming strike damage. Both mid-bosses resist hard control. Give other instances their own mechanics as they are authored.

**P7 · Boss framing.** Reserve roughly three quarters of the open battle height for the final boss. Move the escorts, camera and hit targets to fit. Keep the full silhouette and party feet readable around the HUD. Mid-bosses must stand out immediately, with a visible rule and their own entourage. Review the entire route as one sequence with different scenery, ground, architecture and local enemies at each stop. A second view of the same clearing is insufficient.

**P8 · Formation and battle HUD.** Frame the party from above and behind on a diagonal. Stagger the front and rear ranks across the lower foreground. Leave a clear approach to the enemy group in the upper right. Put the boss furthest back with escorts ahead and to either side. Give each ordinary combatant a compact health and attack bar above the model. Bosses and mid-bosses use a single wide top health bar with their name, health, turn progress, shield and visible status icons with remaining turns. Preserve target selection on both the model and the bar.

**P9 · Equipment coverage.** Use the local vMaNGOS creature and equipment templates and the client appearance data for every eligible display, including ordinary enemies, mid-bosses, bosses, summons and alternate forms. Bind standalone head, shoulder and hand meshes to the correct sockets, retaining the baked outfit. Check template identity when multiple NPCs share a display. Record missing sockets and source meshes. Only use an authored fallback where it suits the unit. Creatures without separate gear retain their original body and natural attacks.

**J5 · Loot.** Every reward presentation pairs the icon with a readable name, quantity and description of its use or effect. Show a distinct emblem for each glyph set, rarity frame, star count, slot, main stat and access to substats. Include recruits, shards, currencies, consumables, skins and Chronicle claims. Show individual drops in repeat summaries. Neither color nor a row of stars alone identifies an item.

**C1 · Tactical identity.** Teams of three, four or five as specified per encounter. Display enemy intentions where relevant, attack bars, HP, elemental relationships, status icons, remaining turns and skill cooldowns. Allow manual skill and target selection, automatic play, priority targeting and speed controls. A player must be able to understand who goes next and why a setup worked or failed. Raid encounters can coordinate three teams.

**C2 · Deterministic resolution.** Speed fills attack bars. A unit reaching readiness acts, spends its bar, resolves skills and enters cooldown. Persist a stable tie-break rule. Fire beats Wind, Wind beats Water, Water beats Fire. Light and Dark each have advantage against the other. Support glancing, ordinary, crushing and critical hits, plus resistible and guaranteed effects. Resolve each hit and each status attempt explicitly. Separate activation chances from Accuracy versus Resistance. Show immunity, resistance, misses and prevented damage distinctly.

**C3 · Required toolkit.** Attack up/down, defense up/break, speed up/slow, critical buffs, shields, immunity, invulnerability, cleanse, dispel, heal block, healing, damage over time, stun, freeze, sleep, provoke, silence, attack-bar manipulation, cooldown changes, counters, extra turns, revival, leader effects and triggered passives. Keep scope and duration on each effect. Bosses disclose immunities and meaningful alternative strategies. Ensure counters and extra turns cannot recurse indefinitely.

**Default sequencing.** Apply eligible leader and opening set effects before the first bar advance. Resolve turn-start effects, control, action, per-hit damage and effects, reactive events, deaths or revival, then turn-end clocks and the next eligible actor. Give same-event triggers a stable ordering. Specify exceptions in skill data. Preserve team HP and cooldowns between waves by default. Tune exact multipliers, bar overflow, resistance floor, trigger limits and cooldown timing against replayable examples before locking them.

**C4 · Presentation follows the result.** Ordinary attacks are quick. Characters close distance, plant, make contact and recover. Reserve the longer camera cuts for critical moments, with a frequency setting and an off switch. Avoid a separate cut for each hit of a multi-hit spell. Signature skills remain identifiable in condensed mode. Crit decisions, damage timing, drops and the next turn come from the simulation. Camera, frame rate and animation speed cannot change them.

## Repeat battles

**R1 · Twenty runs.** Offer a 20-battle batch on eligible cleared content. Display the team, destination, run count, progress, stop button, space remaining and cumulative loot. Let the player review drops and return to camp during the batch. Inspect the team without mutating an active fight. Stop safely at the limit, on a loss, on insufficient storage or on request. Explain the reason and retain all earned rewards.

**R2 · Low power.** Offer a dim, minimal display with reduced frame rate and suspended expensive world and spell rendering. Show run number, state and a deliberate wake control. Use identical combat rules, timing and rewards. Check actual device power and thermal behavior. **Default.** Run while the game is active. Save the last committed result and pause safely on OS suspension. Resume without lost or duplicated loot. Closed-app farming remains undecided.

**R3 · Economy.** Keep currency purposes simple. Gold pays for upgrades, scrolls grant summons and materials support awakening and growth. No paid acceleration. **Default.** Allow unrestricted runs during tuning. Energy limits and rested bonuses remain open until the team measures progression with twenty-run batches.

## Presentation

**P5 · Acceptance order (18 December).** Establish three playable reference routes first, in Elwynn Forest, Shadowfang Keep and Molten Core. Use real location geometry with selective dressing and remastered lighting. Give each stage a recognizable landmark and each wave a distinct physical location. Show a brief run to the next encounter, keeping critical camera paths and the entire approach clear of props, ceilings and foliage. Use restrained tracking and the existing critical-cut controls. Review continuous clips with rewards before expanding this treatment to the wider world.

**P6 · Spell review.** Use MSUIClient's Workshop as a quality reference and reusable library, extending it with original effects. Armed attacks infuse the actual moving weapon silhouette, trail the swing and discharge the shell at contact. Unarmed, claw and caster actions need their own readable anticipation and impact. Compare Tome, FE8 and Signature studies in motion, including the condensed version. A palette swap alone never qualifies as unique. Retain a repeatable spell preview and mark shared visuals honestly until a side-by-side check is complete.

**P10 · Spell artwork and review scope.** Inventory and tag locally accessible icon art before assigning skills. Keep the source, aliases, pixel identity, color, spell associations and assignments searchable. Record unresolved references and exclude missing images from selection. Choose by caster, action and silhouette, including the leader and passive when present. Use original family artwork for abilities. Apply each school’s color to the symbol itself and retain the element name. Keep item, currency and loot art unchanged. Compare similar images side by side even when their pixels differ. Use Northshire Vineyards, Shadowfang Keep and Molten Core as the reference routes for the wider roster pass. Keep a written record of each cast, shared motifs, the closest comparison and any visual differences. Check the ability in isolation and in a full fight before marking it visually reviewed.

**P1 · Art target.** Render living 3D camps, authored regional arenas and full characters. Preserve recognizable silhouettes and proportions. Improve lighting, shadows, surface response, atmospheric depth, animation, impact and sound. Keep faces readable and avoid tinting natural skin to indicate element. A creature's hide counts as its material and does shift. Let the world and the units carry the scene. Use a restrained fantasy interface with legible type, clear selection, short transitions and a single obvious primary action per panel.

**P2 · Spell direction.** Study the reworked MSUIClient Spell Workshop in motion. Use Basics for readable everyday hits, Tomes for layered magic and Signatures for class identity. Review the revised FE8-inspired Tome studies and signature families as quality references. Author an original attack with a readable wind-up, travel or buildup, contact, impact and decay. Use 3D geometry, trails, lighting and sound timed to those phases.

| Review reference | What to evaluate in this game |
|---|---|
| Ice needle, Hot coal, Mending rain | Fast projectile readability, clear healing area and immediate contact |
| Vesper choir, Stormfront, Fimbulvetr | Converging light, branching paths, escalating ice and a distinct finish |
| Worldsplitter, Moonstring, Midnight fan | Weapon silhouette, class-specific motion and release timing |
| Boss and awakening sequences | Framing, anticipation, recognizable transformation and a clean return to play |

**P3 · Mobile and PC.** Landscape Android on Pixel 10-class hardware and newer is a primary target alongside desktop PC. Support touch, safe areas, reliable back behavior, drag alternatives and mouse controls. Use device-appropriate lighting, particle density, resolution and shadows. Preserve skill identity and timing on both platforms. Aim for sustained 60 FPS on the target phone in normal play and 60+ FPS on the documented PC test machine. Support higher desktop refresh rates where practical. Low-power repeat is deliberate reduced rendering.

**P4 · Engine direction.** Evaluate Azeroth Quest's Godot and .NET work for terrain and unit loading, animation, material reuse, prepared effects, caching, culling and first-cast measurement. Reuse verified pieces where suitable for small battle arenas. Bound memory across scene changes. Warm the next encounter's kit before control passes to the player. Verify on device instead of extrapolating PC measurements.

## Decisions to validate

| Question | Working position | Evidence needed |
|---|---|---|
| Farm pacing | 3–4 hours for a very good target, roughly 60–65% less overall grind than the reference experience | Timed runs and economy simulations with a declared comparison baseline |
| Light/Dark rarity | About 1.5× total effort for comparable grades | Scroll income, conditional odds and time-to-acquire distributions |
| Evolution | Predictable tier costs and bulk preparation | First and sixth six-star time, manual steps and duplicate pressure |
| Campaign tuning | Normal, Hard, Hell and early dungeon access | Play through the first difficulty wall on a fresh account |
| Energy and background play | Unlimited active play and safe pause | Android repeat tests and economy impact |
| Later systems | Named playable exceptions, guilds, professions, events and daily cadence remain open | Demonstrate a distinct gameplay benefit before adding complexity |

Keep these decisions visible during implementation. When changing a default, record the new value, date and reason in this document and the corresponding evidence in [verification](VERIFICATION.md).

## Historical playtest defaults · 17 December 2026

The 18 December changes below supersede the earlier tuning where they differ.

These are implementation choices for evaluation against the rules above.

- **H1, W2.** Start at Northshire. The unlock sequence below opens eleven more homes. Each has five movable services and thirteen other sites. The [route inventory](../content/war/routes.txt) alternates continents. Hard and Hell open per encounter after a clear at the previous difficulty. The [instance list](../content/war/instances.txt) groups wings under one entrance apart from the two Spires.
- **W4, U5.** Both scrolls roll 25% two-star, 63% three-star, 11% four-star and 1% five-star. The standard pool draws Fire, Water or Wind. Lunar draws Light or Dark. Regular repeat wins roll a standard scroll at 1/18 and a lunar at 1/27, with additional first clears and milestones. Regional recruits roll at 6%. Sanctuaries have a 12% one-star recruit chance to make all five colors of the two non-scroll families available.
- **U3, U4.** A star raises the level cap by ten. Evolution costs three growth stones per current star at cap. Awakening costs five matching shards. The first fusion consumes three shards of each element and ten stones for an awakened Light Wind Spirit. Duplicates cannot consume the last owned copy of a variant.
- **W5.** Three distinct raid squads enter in order. Each of the first two squads that survives intact reduces the final boss's maximum HP by 10%. Tower floors cycle opening Haste, Immunity, Heal Block and shields. Saved Arena parties can spar without using a reward roll.
- **G2–G6.** [Raid tuning](../content/war/glyphs.json) sets six-star chances at 25%, 65% and 100%. [Dungeon floors](../src/Game.Core/War/Depths.cs) have their own drop tables. Legendary pieces have a 25% innate roll. Campaign drops cap at five stars and Rare. The working bag limit is 600. The first [measured distribution](VERIFICATION.md#playtest-evidence) leaves Haste easier than the other two target pieces.
- **C4, R1.** Select all critical skills, critical signatures only or no camera cuts. Basics stay short. Low power caps rendering at 15 FPS and removes the scene until wake. Stop at 20, defeat or insufficient glyph space. Resume from the last committed reward after process exit.

## Map and collection playtest · 18 December 2026

**H1–H2 · Map sections.** [The twelve centers](../tools/camp_maps.py) use the player's compiled continent tiles. Keep map landmarks fixed at the original transforms. Pick service sites using the terrain, water level where applicable, slope and collision masks. Site 0–4 saves remain valid. Allow an occupied site to exchange services, or move to any open site. Preserve placements between visits and keep camera state per home for the session. Reuse the terrain while editing. Treat pan limits, site spacing and the choice of clearings as playtest tuning.

**U0 · Collection.** The current target is met in count with 100 families and 500 members. The [additional family table](../content/war/orders.txt) identifies shared kits, caster and impact motions, extra signature effects, raid sources and source rigs. The [bonus descriptions](../content/war/bonuses.txt) appear in the workshop. Combinations of reused components require comparison in motion. Never infer visual approval from a unique key or a passing cast test.

## Combat and progression · 18 December 2026

**Roster design.** Assign a combat type and job to every playable member in the [family and school matrix](../content/war/builds.txt). A family defines its animations and common skills. Individual members may use different stats. Attack includes ATK and speed attackers, HP includes max-HP attackers, Defense includes DEF attackers and protectors, and Support includes control and healing. Show the type, job, and stat for each skill before the player spends materials. The journal opens a variant's workshop even if it has yet to be summoned. Party selection filters by job and school.

**Scaling defaults.** [Skill power](../src/Game.Core/War/Scaling.cs) is multiplied by the skill's hit coefficient before armor and hit modifiers. Counters use the basic attack basis. Treat displayed HP as maximum HP for scaling. Encounter enemies use their encounter attack rating so boss size and HP multipliers cannot multiply their damage. Arena defenders built from owned allies use the same rules as attackers.

| Job | Basic | Damaging second and signature | Other effect |
| --- | --- | --- | --- |
| ATK attacker | ATK | ATK | Standard family kit |
| Speed attacker | ATK | ATK × (0.55 + 0.0035 × effective SPD) | +8 SPD |
| HP attacker | 50% ATK + 8% HP | 16% HP | +10% HP |
| DEF attacker and protector | 50% ATK + DEF | 200% DEF | +10% DEF. Protectors shield living teammates for their DEF on signature |
| Control | ATK | ATK | +20 accuracy |
| Party, HP and ATK healers | HP healers use the hybrid HP basic. Others use ATK | Mend and the signature heal from recipient HP, caster HP or 5 × caster ATK respectively | +15 resistance, +10% HP or +10% ATK respectively |

ATK includes training. Add another four power per skill level to hybrids and eight to purely HP- or DEF-based attacks. Buff skills retain their defined percentages. DEF buffs and breaks affect DEF attacks. The glyph suggestion evaluates complete kits with set bonuses, using the job's stats. Keep locked pieces fixed, skip reserved and favorite spares and never take another ally's equipment. Preview changes before applying. Show effective damage, healing, absorbed damage and debuff applications after individual battles.

**U2 · Elemental assignments.** Each pair in [branches.txt](../content/war/branches.txt) selects the second move and signature for one member. Read Fire, Water, Wind, Light, Dark from left to right. Zero selects the family original in that slot. One and two select the alternatives for that slot in order. Use two or three options per slot in this build. Test the five pairs by their combat rules and by their artwork. Do not change a saved unit's family or school to update its skills.

| Human Warrior | Basic | Second | Signature |
|---|---|---|---|
| Fire | Sunder | Rally | Worldsplitter |
| Water | Sunder | Shield Bash | Worldsplitter |
| Wind | Sunder | Rally | Kingslayer |
| Light | Sunder | Shield Bash | Last Rampart |
| Dark | Sunder | Challenge | Worldsplitter |

Worldsplitter hits all enemies twice and attempts DEF break. Rally improves team ATK, Shield Bash interrupts one target and Challenge provokes and weakens the opposing formation. Kingslayer rewards focusing a wounded opponent. Last Rampart raises team DEF and the Light protector adds a shield. Hold the Line and Last Bastion remain shared family traits.

**Ability art.** The [base painting register](../content/war/ability-art.txt) gives the original active, leader, passive and named encounter abilities their tiles and source fallbacks. The [elemental assignments](../content/war/branches.txt) contain the new custom-only paintings in sheet order starting on sheet 12. Pack 36 tiles per sheet. The renderer uses scarlet and orange for Fire, blue and cyan for Water, green for Wind, pale gold for Light and violet for Dark. Preserve dark silhouettes and bright highlights. Generic family lists may use the untinted source painting. Only skill keys enter the painting lookup. Keep inventory, glyph sets, currencies, status and loot icons on their existing paths.

**Campaign.** Seven stages per region across 40 regions and three difficulties. One star records a victory. Two require no allied deaths, including before revival. Three also require meeting the stage action par or fielding at most two allies. Award two regional chests, once each at 14 and 21 stars per region and difficulty. Save the best rating. Replays never lower it. Older victories start at one star. Par is independent of animation speed and uses both teams' actions. The small-team route draws on [Plarium's campaign criteria](https://raid-support.plarium.com/hc/en-us/articles/4411358560914-Campaign-Farm-FAQ).

**Dungeons.** Each of 20 destinations has a fixed affinity, 12 sequential floors, a per-dungeon party and an auto targeting or recovery plan. The first entrance opens after seven Normal clears. Each subsequent one needs two more. Keep four waves including the second-wave mid-boss. A dungeon-specific rule starts on B4. At half HP the final boss gains 30% bar from B10 onward, clears Slow and DEF break from B11, and gains ATK up on B12. Defeating the final boss drives off surviving escorts. Preserve previous Normal, Hard and Heroic victories through B1, B4 and B7, including paused runs. Never issue duplicate loot. Show rates, records, streaks and last failed wave.

**Tuning reference.** Use the [2020 B12 structure](https://summonerswar.spokland.com/game/update/v6.0.0_update_notice-2020-07-30) requested for this game. The [later floor revision](https://sw.com2us.com/en/skyarena/news/list/4226?category=update) uses different numbering. In this game B10 gives 40% six-star and 12% Legendary, independently. B12 gives exclusively six-star and 12% Legendary. That makes six-star Legendary drops 2.5 times as likely as on B10. Level, damage, actual win rates and farming times are local tuning. Compare checkpoints on identical teams as well as first clears with farming and true 20-run batches. Record losses and timeouts.

**Raids and other modes.** Seven raids each have three difficulties, five waves, three separate squads, two possible handoff bonuses and a named half-health phase. Each tenth tower boss has additional pressure. Arena rating gains scale with rival rank. Prolonged waves begin reducing healing and increasing damage after 60 actions in ten-action steps. Keep first-clear and repeat evidence separate.

## World playtest · 18 December 2026

**P8 · Approved spacing.** Keep both sides on parallel diagonals with open ground between the closest members. Use the five-member Shadowfang patrol and Arugal views as references. The nearest pair of centers is 9.60 world units apart on the patrol and 9.43 in the boss room. Check both the world distance and visible space between the two rows of feet. Keep the boss behind its escorts. Move the backdrop and lava boundary with the extended play area. Preserve short contact times.

**H0–H3 · Playtest defaults.** Normal campaign clear counts of 0, 7, 21, 42, 56, 70, 91, 112, 140, 175, 210 and 245 unlock the twelve homes in order. Each shows up to 40 owned residents, prioritizing its own pins. Each building starts at rank one. Upgrades cost 2,000, 4,000 and 8,000 gold and apply to the whole account. The treasury and training grounds bank up to their displayed limits. The first three residents below their level cap receive the stored XP each. Each storage rank adds 100 slots to the base 600. Building costs, income, the 36 Chronicle milestones and their rewards are provisional.

**U7 and P10 · Playtest defaults.** Use the [family awakening](../content/war/awakening.txt) when the member knows that move. When the affected second move has been replaced, its alternative grants 15% attack bar on cast after awakening. This is provisional tuning. Show the change before charging five shards. The [base motion register](../content/war/motions.txt) provides the original choreography, comparison and reel chapter. [Alternate techniques](../src/Game.Core/War/Techniques.cs) document the new cast patterns. Export each actual move, sharing group and motion from the combat rules for the gallery and spellbook. Ordinary patrols use the named family kit. Record any independent encounter kit by display ID. Sharing a cast remains a conscious design choice. Review its motion against the named comparison and keep visual approval separate from successful playback.

## Element colours on units · 19 December 2026

**Decision (Nico, 19 December).** "The different elements creatures and the humanoids and their gear should be color shifted towards that element … awakened human warrior water (tideward), cant be red like everyone else." It applies across the board: party, residents, journal, roster and enemies.

**Method.** `ElementSkins` bakes a recoloured copy of a model's textures the first time a model is shown in an element and shares it between every unit that uses it. The copy is made on the processor from the model file, so it needs no re-extraction and no shader. Each hue is pulled to the element's hue with a spread, so a many-coloured creature keeps its variety inside the element's range and a model already in its element barely changes. Greys take a part tint. Near-white and near-black hold. Equipped weapons and shoulders shift with their wearer.

**What holds.** On a humanoid rig the face is always held, hair is skipped, and skin is found as the colour the face shares with the body and held in patches. Named bosses and mid-bosses keep their own colours. Neither MSUIClient nor the web app recolours creatures: the client shows a school with glow shells and the web app recolours item textures before they reach the body, so this was built here.

**Provisional tuning.** Fire 8° with dull colours saturated, Water 212°, Wind 112° with saturation eased so fur does not turn neon, Light 40° with mid tones lifted toward ivory, Dark 272° with lightness reduced below the highlights. Spread 16° to 24°.

**Rule that came out of it.** Anything the game makes that Godot counts by reference, such as a material, texture, sky or environment, is let go by the code that made it, on the main thread, when its scene or cast ends. Leaving it to the .NET collector frees it from another thread at a time of the collector's choosing, which is how a sky's lighting maps were stranded. One sky is shared by every scene.

**Known weak spots.** Gear that is skin-coloured barely shifts (Defias trophy, Bone Guard), so skeletons read mostly through their ring and effects. Grey-skinned orcs and ogres take a light tint on the skin. Clockwork Walkers have a held face rectangle although they have no face. Whether enemies should shift as strongly as collected members is open.

## Battle pacing · 19 December 2026

**C4 · Turn length.** The 17 December action lengths of 0.67 to 1.18 seconds read as fast-forward and gave units no time to travel. One action now follows the pace of the reference game. The values below are seconds at 1x and are provisional tuning. Battle speed divides every value, so 3x is close to the earlier 1x. The simulation resolves the action first. These values only pace its presentation.

| Action | Length | Hit lands |
|---|---:|---:|
| Basic, attacker runs in | 1.65 | 0.78 |
| Second skill, attacker runs in | 1.95 | 0.98 |
| Signature, attacker runs in | 2.40 | 1.20 |
| Basic from range | 1.30 | 0.72 |
| Second skill from range or support | 1.90 | 1.05 |
| Signature from range or support | 2.70 | 1.60 |
| Ragnaros, Sulfuras | 3.40 | 2.05 |
| Critical camera cut | +0.50 | +0.30 |
| Poison tick or lost turn | 0.60 | 0.25 |

Add a 0.18 second pause after every action before the next unit moves. A unit that closes distance turns to its target, runs with its run animation, plants and swings so the blow lands on the contact time, then turns and runs home and faces the enemy again. A unit that stays in place holds its ready stance while the charge builds and releases with its attack animation. Play attack animations near their authored rate at 1x. The existing cast effects keep their shorter authored clock and are scheduled to finish on the shared contact time. The [timing table](../godot/scripts/Valley.cs) is the single source for fights, low-power repeats and the cast preview.

## Sculpted spells · 19 December 2026

**P2, P6 · Direction.** The 18 December casts are light only: ribbons, glows, rings and bursts recombined across families. Nico's review on 19 December was that the result leaves much to be desired and that the Workshop's quality should apply here. A Workshop signature is one nameable, modelled object with a readable silhouette. It is built from solid painted parts that write depth, with light as the last layer, and it arrives, acts once and leaves an aftermath. Build signatures here the same way. A recombination of trails and glows no longer qualifies as a signature.

**Kit.** [Sculpt](../godot/scripts/Sculpt.cs) holds named pieces in the Workshop's own frame, with its shapes, facings, carriers, paths, swings, grow and fade, so a Workshop builder ports almost as written. [The painted surfaces](../godot/scripts/SculptSurfaces.cs) use the Workshop's material maths. Solid parts are lit and write depth, lights are additive, stains and cut-outs blend. A stage takes a start delay and a pace, so it lands on the action's contact time at any battle speed.

**Scope and order.** Rebuild the Workshop signatures that fit this roster first, then author originals at the same fidelity. Start with the signatures seen on Northshire Vineyards, Shadowfang Keep and Molten Core, for the party and the bosses, and review them as a normal-speed and half-speed reel before going wider. Basics and second skills keep the existing kit for now and stay short. Mark each remaining signature as light-only until it is rebuilt.

**Worldsplitter.** The Human Warrior's original signature is the first rebuilt cast and follows the Workshop piece of the same name. A rune-bound double axe grows out of the live weapon hand, lifts overhead and comes down on the centre of the enemy line at the contact time. The landing scorches and fractures the floor under the whole formation, and a second rupture under each enemy marks the second hit. The older thrown axe and fracture rings remain for encounter kits that reuse them.

**Rules from the Workshop session (19 December).** These came in its written answers and apply to every rebuilt signature.

- One subject that can be named in one noun, an object or a creature. An energy shape does not count.
- Solid parts first and light last. A few additive billboards and streaks sit on the geometry and never form the body.
- The object carries its own colour, such as bone, wood or iron. The element palette tints the light only.
- Arrive, stand fully formed for a held beat, perform one decisive action, leave an aftermath, fade.
- Stagger construction by 20 to 50 ms per piece so the object assembles.
- Ground it with a dark stain underneath and dust where it meets the floor.
- Prefer articulation to particle count: jaws that hinge, knuckles that curl, a body that lunges.
- Tune from frame bursts, then film. Expect one to three rounds per spell.

**Nico's stated preferences, as the Workshop session quoted them.** New pieces should match the fidelity of the bow, gun, sword and hammers, should avoid floating weapons and should not repeat a type. He liked the castle, dice, bull and healing tree. He rejected a totem that read as an electrical transformer and asked for timber at the same size. Class colour matters: a protection effect should lean blue. Earlier, repeated orbiting half-moons prompted a variety pass. Worldsplitter is one of the earlier approved held weapons. Use other subjects for the next rebuilt signatures.

**Speed compression (default, 19 December).** Author a sculpted cast in 1x turn seconds and declare four beats: formed, start of the decisive action, its end and the last fade. [The clock](../godot/scripts/Sculpt.cs) maps real time onto them. At 2x and 3x it squeezes the arrival and the aftermath, keeps the decisive action at real speed and keeps a hold of up to 0.25 seconds where the subject stands formed. Pieces marked lavish are dropped at 3x, and the last fade may overlap the next turn by about a third of a second. Slow review stretches everything evenly. This follows the Workshop session's suggestion and was checked by eye on Worldsplitter, the dice and the wolf at 3x. The values are provisional.

**Reference-route slice (19 December).** Nico approved Worldsplitter as the bar and asked for the rest of the slice. The thirteen family originals and boss signatures that appear on the three routes are rebuilt, each on a different subject. A sculpted signature keeps its caster in place and uses the ranged signature timing. The caster swings on the release.

| Signature | Caster on the routes | Subject | What happens |
|---|---|---|---|
| Worldsplitter | Human Warrior | Axe | Grows from the grip, stands overhead, splits the line |
| Moon rush | Dire Wolf, Shadowfang worgs, Core hounds | Wolf | Forms, crouches, runs through the line and snaps |
| Rain song | Murloc Tidecaller | Conch | Rises on coral, sounds, rain falls on each ally |
| Crosscut | Defias Bandit | Dice | Thrown, settle on ones, pay out in coins |
| Wild hunt | Shadowfang worgen | Paw | Erupts open around the target and clenches three times |
| Last stand | Servitor | Ribcage | Ribs rise splayed and snap shut over the line |
| Haunted Feast | Baron Silverlaine | Chalice | Draws red light from each foe, tips to the Baron |
| Arugal’s Curse | Arugal | Moon | Climbs, hangs, pins each foe with red moonlight |
| Tide of life | Lucifron | Clam | Opens on a pearl that pulses a mending tide |
| Avalanche | Flamewaker, Golemagg | Boulders | Heaved up as a heap, roll through the line |
| Starfall | Firesworn, Firelord | Star | Forms overhead, plunges and shatters |
| Magma Shackles | Garr | Shackles | Jaws and chains rise open and snap shut on each foe |
| Sulfuras | Ragnaros | Volcano | Cone rises, smoulders, throws a bomb at each foe |

**Open decisions from the slice.**

- Crosscut now follows the Workshop's Snake eyes, which replaced a cast of the same name there. Its name and its painting of crossed daggers no longer match the dice. Rename and repaint it, or choose another subject.
- Sulfuras shows a volcano because new pieces avoid weapons, while its name and painting are the hammer.
- Each member's school selects a branch, so many enemies on these routes cast an alternate signature. Those alternates, every basic and every second skill are still the older light-only kind.
- Signatures hold the standard 2.7 second turn. The Workshop's own run 2 to 4.5 seconds.

### Basic quality rules for sculpted spells

Read these before building or changing a spell. Each comes from a review by Nico or from the Workshop session, and each has a helper so that following it is one call. Add to this list when a review yields a rule that applies beyond one spell.

1. **Ground.** Anything that rises from the ground or sinks back into it has a ground of its own. It opens before the subject arrives, reaches past the subject's footprint and outlasts it, so the subject has somewhere to come from and go back to. Earth breaks into glowing cracks over a hot stain. Water is a dark pool with a slow whirl and ripples. Use `Ground` in [SculptedSpells.cs](../godot/scripts/SculptedSpells.cs) and let the stage run about 0.3 seconds after the subject is gone. Nico, 19 December: the rock pile has it and the clam, conch and volcano lacked it, and it "really makes a huge difference in quality".
2. **Impact.** Every landed hit shakes the camera, scaled by skill slot, critical hits and boss casters, and a critical hit or a signature holds the fight for a few hundredths of a second. The battle loop does this for every skill. A sculpted cast adds its own rumbles for what happens before the hit, such as a rise, a roll or an eruption, with `Quake`. The declared weight covers the first hit, so a move with later blows may add a small `Quake` on each. Heals and misses stay still. Players can turn it off in the camp preferences.
3. **Weight matches the caster.** A named boss's signature must be the largest thing in its fight. Give it more turn time, a bigger subject and an aftermath that covers the party. Nico found the first volcano "a bit weak for an icon".
4. **Subject.** One subject that can be named in one noun, built from solid parts, with light as the last layer and its own colour. The palette tints the light only.
5. **Beats.** Arrive, stand formed for a held beat, perform one decisive action, leave an aftermath, fade. Declare them with `Beats` so every battle speed keeps the hold and the action.
6. **Assembly and motion.** Stagger construction by 20 to 50 ms per piece. Prefer joints that move, such as jaws, knuckles and lids, to more particles.
7. **Variety.** No floating weapons for new pieces and no subject type twice. Class and theme colour matter.
8. **Weight.** Each cast declares how hard its hit shakes the view, from 0 for a heal to about 0.3 for the heaviest landing, in its table entry. A light roll of dice must not shake like a falling rock. The battle loop scales that weight by the share of health the hit removes, by critical hits, kills and boss casters, and a heavier shake lasts longer. Nico, 19 December: shake should vary with the visual impact of the spell.
9. **Physical attacks.** Keep the fight from turning into casts only. A cast is either Stand, where the caster stays and the subject does the work, or Close, where the unit runs in, strikes and runs home and the subject is built around the blow. Every melee basic is Close. Give Hunters and Guards a Close signature unless the subject itself has to travel. Nico, 19 December.
10. **States.** Stun, freeze and sleep are shown on the unit for as long as they last and only when they landed: the model darkens and slows and a spiral turns around the crown of its head, gold for stun, pale blue for freeze, violet for sleep. A cast never draws its own stun stars. Nico, 19 December: the stun was not visible.
11. **Review.** Film a frame burst with `./tools/verify-war.ps1 -Tours sculpt` or one case with `--tour sculpt --case N`, tune from the frames, then film normal and half speed for Nico. Mark a spell reviewed only after he has seen it.
12. **Placement.** A subject stands on open floor and inside the frame. The space behind the caster's own party is off the bottom-left of the view and the space around the party fills the near half of it, so stand a caster-side subject upstage of the caster or between the lines, and keep a subject near the party below about four units tall. Pick the spot with a clear-floor search such as `K9Open` and never by a fixed offset from a unit. Pale stone, bone, snow and feathers are tinted to about 0.6 or below, because the lit shader lifts them to white.

**Review of the slice (Nico, 19 December).** Favourites, as the standard to match: Arugal's moon and its blast, the Flamewaker's rock pile ("absolutely stunning", his top pick for quality and theme), and the two casts in Garr's fight. Lucifron's clam fits its theme. The clam, the conch and the volcano needed ground, which they now have, as do the chalice and the wolf. Sulfuras was rebuilt larger with a longer turn of 3.4 seconds: the hammer's brand, a rising cone, an eruption, a molten flood under the party and a bomb for each foe. He had not yet seen these changes when this was written.

### Coverage of the full rework · 19 December

Nico asked for every skill of every family and element to be rebuilt. A member's kit is one family basic, one second skill and one signature, and its element selects which second skill and signature it has. Shared moves keep one cast across families, as U2 allows, so that the same rule looks the same wherever it appears. Only the family-original signatures are unique to a family.

| Part of a kit | Distinct casts | Rebuilt | Members' moves covered |
|---|---:|---:|---|
| Basic | 5 | 5 | 100 of 100 families |
| Second skill, family base | 10 | 10 | all |
| Second skill, alternate | 11 | 11 | all |
| Signature, alternate | 10 | 10 | 164 of 164 named alternates |
| Signature, family original | 100 | 100 | all 100 families |
| Named boss moves | 12 | 4 | the four signatures. Their basics and second skills are older casts |

| Move | Subject | Staging |
|---|---|---|
| Sunder, Rend, Fang | cleft, talons, jaws | Close |
| Hex, Spark | fetish, dart (a coal, icicle, leaf dart, sunstone or night shard by element) | Stand |
| Blight, Dig, Guard, Gust, Howl | toadstools, burrow, shield wall, bellows, grindstone | Stand |
| Mend, Nova, Rally, Web | lotus, geode, banner, web | Stand |
| Pounce, Bash, Rip | flagstones, bell, bramble | Close |
| Mark, Drain, Volley, Plague | beacon, hourglass, catapult, cauldron | Stand |
| Strip, Shield, Roar, Purify, Pulse | magnet, carapace, drum, fountain, lantern | Stand |
| Execute, Ambush | guillotine, thicket | Close |
| DrainLife, Snare, Prison, Meteor | bat, net, stocks, meteor | Stand |
| Bastion, Haven, Renew | keep, totem, tree, ported from the Workshop's Rampart, Wellspring and Heartwood | Stand |
| Revive | phoenix | Stand |

Wild hunt also moved to Close. The alternates share a cast by rule while each keeps its own name and painting, so 324 named alternates are drawn by 21 casts. That sharing is deliberate and is recorded here as U2 asks.

**Subjects of the family originals.** Nico approved this list on 19 December and all 91 are built, each chosen from its painting's motif and changed where a subject was already taken. He has not yet reviewed them in motion. C marks Close staging.

| Family · signature | Subject | | Family · signature | Subject | |
|---|---|---|---|---|---|
| Human Wizard · Stormfront | thundercloud | | Troll Magi · Eclipse | mask | |
| Riverpaw Gnoll · Pack hunt | bolas | C | Kobold Miner · Cave in | mineshaft | |
| Forest Bear · Earthquake | felled pine | C | Mine Spider · Venom rain | spider | |
| Orc Raider · Blade storm | barricade | C | Storm Harpy · Midnight fan | feather fan | |
| Wind Spirit · Vesper choir | wings | | Felhound Keeper · Doom | monolith | |
| Dreadlord · Nightfall | candelabra | | Jungle Stalker · Moonstring | bow, the Workshop's | |
| Thorn Satyr · Soul harvest | scarecrow | | Sunscale Raptor · Stampede | tar pit | C |
| Scarlet Inquisitor · Purging flame | censer | | Bristleback · Tusk charge | tusks | C |
| Reef Crab · Tidal clamp | wave | | Stone Basilisk · Petrifying gaze | statue | |
| Carrion Kite · Carrion dive | gibbet | C | Centaur Skirmisher · Outrider volley | hooves | C |
| Marsh Crocolisk · Death roll | tail | C | Grove Dryad · Spring garden | trellis | |
| Timbermaw · Totem stomp | idol | C | Lost Banshee · Mourning cry | stained glass | |
| Jungle Silverback · Drumbeat | palm | C | Brine Hydra · Three currents | hydra | |
| Treant · Root wall | roots | | Grave Ghoul · Grave feast | coffin | C |
| Quillboar Scout · Quill ambush | quill ball | C | Highland Wyvern · Stinger dive | stinger | C |
| Harvest Reaper · Reaping blades | thresher | C | Clockwork Walker · Siege pattern | cannon | |
| Granite Watcher · Rampart | henge | | Cliff Giant · Rockslide | cliff | |
| Cloud Serpent · Forked current | lightning rods | | Reef Turtle · Safe harbor | anchor | |
| Forest Grell · Tangle trap | trap | | Stone Gargoyle · Midnight swoop | pinnacles | C |
| Glade Keeper · Emerald dream | stag | | Hive Wasp · Hive frenzy | hive | |
| Hive Sentinel · Chitin vault | beetle | C | Sand Scarab · Burrow | sand pit | |
| Swarm Gladiator · Glass crescent | mantis arms | C | Hive Oracle · Hundred eyes | eyes | |
| Winged Battleguard · Amber blades | amber drop | C | Dune Scorpid · Scorpion venom | scorpion | |
| Plains Kodo · Prairie thunder | bull, the Workshop's Bloodhorn | | Thunder Lizard · Walking storm | weathervane | |
| Spineback · Spinal ridge | spines | C | Alchemist Slime · Vitriol | flask | |
| Hive Grub · Hatch | brood eggs | | Tunnel Worm · Deep breach | worm | |
| Deep Snapper · Twin claws | pincers | | Grove Hippogryph · Spirit feathers | dreamcatcher | |
| Cave Bat · Sonar | stalactites | | Cinder Imp · Kindling | bonfire | |
| Briar Champion · Razor axe | hedge | C | Veil Dancer · Enthrall | music box | |
| Plague Hound · Rabid bite | rats | C | Wandering Shade · Shadow prison | cage | |
| Restless Spirit · Homeward lights | ferry | | Stitched Horror · Meat hook | hook and chain | C |
| Crypt Weaver · Cocoon | cocoon | | Plague Walker · Last breath | skull | |
| Risen Watchman · Bone splinters | watchtower | C | Hatchling · Hatching fire | whelp | |
| Peak Drake · Sky fire | peak | | Scale Warden · Brood bulwark | scales | C |
| Flame Channeler · Cinder wheel | pinwheel | | Tempest · Updraft | windmill | |
| Earth Warden · Bedrock | columns | C | Sapling · Green shoots | seedlings | |
| Ancient Protector · Forest fortress | acorns | | Thorn Lasher · Briar bloom | flytrap | |
| Bog Giant · Quagmire | dead trees | | Plainstrider · Fleet kick | tumbleweeds | C |
| Moon Owl · Wingbeat | owl | | Frostsaber · Winter pounce | pack ice | C |
| Laughing Hyena · Pack cackle | bone | C | Jungle Tiger · Tiger rush | bamboo | C |
| Sea Serpent · Riptide | wreck | | Reef Myrmidon · Trident surge | coral | C |
| Flamewalker · Lava spouts | vents | | Alpine Wendigo · Snow squall | igloo | |
| Cave Trogg · Cavern roar | dolmen | C | Berserker · Berserk | anvil | C |
| Corsair · Broadside | ship | | Sun Priest · Sanctuary | temple | |
| Farstrider · Star volley | falcon | | Spellbinder · Mirror cage | mirrors | |
| Spellbreaker · Spell reflection | prism | | | | |

The nine family originals already rebuilt are Human Warrior, Dire Wolf, Murloc Tidecaller, Defias Bandit, Feral Worgen, Bone Guard, Naga Siren, Ogre Brute and Dragon Guardian.
