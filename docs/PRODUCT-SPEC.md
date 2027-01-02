# Summoner's Legend · Product specification

**Revision 2 · Campaign direction updated 21 December 2026**

This is the current design reference for the whole game. Use the [ongoing quality checklist](../ONGOING_SPEC.md) before work and at handoff. The September concept and the runnable desktop prototype describe an earlier design. See [delivery and verification](VERIFICATION.md) for what exists, how to migrate it and what counts as finished.

[Player journey](#player-journey) · [Camps](#camps) · [World](#world) · [Collection](#collection) · [Glyphs](#glyphs) · [Combat](#combat) · [Repeat battles](#repeat-battles) · [Presentation](#presentation) · [Decisions to validate](#decisions-to-validate)

**How to read this document.** Unmarked requirements record the agreed direction. A **default** is a working design choice that can be tested and revised. **Targets** describe the desired experience to measure. **Examples** illustrate content that still needs authoring. When a decision changes, update the affected rule here and its test in the verification plan together.

## Source and installation

The source distribution contains authored rules, game values, spells, effects, original ability art and matching launcher art for Windows and Android. Install the original cinematic paintings, voices, score and effects from the versioned GitHub release during the build. Build portraits, UI and item artwork, models, terrain, client audio, fonts and other client media on the player's machine from their own MPQ archives. Keep that media outside the source distribution and application packages. A clean installation must work with the [included extractor](../tools/extractor), independent of a sibling checkout or a running database. See [the install guide](../INSTALL-AGENT.md).

## Player journey

Build a landscape, touch-first, turn-based collector RPG for modern Android and PC. Keep the clarity, tactical depth and sense of discovery of early-2020s Summoners War. Use Azeroth's inhabitants, landscapes, settlements and dungeon identities to make the world worth collecting and revisiting. Every reward is earned in play. No real-money economy.

**Title screen.** On normal startup, show Summoner’s Legend with one primary action. Both Begin and Continue play the camp theme at its usual level when Music is enabled. Keep it running into camp, pause it for the prologue score and resume it after the cinematic. Begin starts the prologue on a fresh profile. Continue resumes the saved opening beat or enters camp for an established player. Use touch, click, Enter or Space. Exit, Escape and Android Back close the title. Leave the first save until the player enters the game. Direct previews and verification tours retain their own starting screens. Keep the Windows save directory and Android application ID stable across the rename.

**J1 · The core loop.** Return to a living camp, choose a goal, field a team, watch or direct the fight, then decide what the rewards change. A new summon can solve a boss mechanic. A better glyph can change the order the team acts. A raid victory can change how a favorite unit looks. Keep the next useful action accessible from the results screen.

**J2 · First session direction, 21 December.** Tell an original story with recurring characters, adversaries and a reason to summon. Stage most sequences in the game, interleaved with short original illustrated animation. Address the player as the unseen summoner. The player begins Alliance-aligned and first meets Mara at Northshire. Give each new account three guaranteed companions, two natural 2★ allies and one natural 3★ ally. Show the player summoning them at the circle. Opening gifts consume no scrolls or ordinary summon rolls. See U5 for the three scroll pools.

**First chapter review.** Let the player inspect the trio, play a guided vineyard fight, equip the first glyph from victory and see the improvement. In camp show the same companions, the next objective and a chapter prize. Lead through Hogger to the next region. A later goal can bring a starter back to awaken in full armor. See the [opening treatment and first reward flow](FIRST-CHAPTER.md) for proposed scenes and acceptance checks.

**J2 story · Campaign rewrite.** Follow the [campaign direction](CAMPAIGN-DIRECTION.md) and [Northshire benchmark](FIRST-CHAPTER.md#opening-treatment). Voss’s failed bid to help protect Azeroth informs his decision to mentor Mara. His sacrifice at Hyjal costs him control and fails to save Nell. Mara withdraws from summoning. The player’s first attempt and her return to magic protect different people in the same attack. Teach summoning through adventures tied to major vanilla threats. Let the player suspect Voss is acting freely. Keep the power behind him unresolved.

Preserve Mara’s approved voice and young white-haired appearance, the illustrated style and the live handoff at Call the wind. Show the gathering orb, scatter, entrance and ringing stars even at two stars. Keep the [cast record](CAST.md), caption key sounds, respect music, sound and steady-camera settings, and support the map and text fallback. Keep raw inputs private and make no generation requests in play.

**First Call review rules, 20 December.** Start the prologue for fresh profiles only. Use the three existing grants in reveal order Wind Dire Wolf, Water Murloc Tidecaller and Fire Human Warrior. Store the current scene before presentation. Skip intro ends the illustrated prologue and starts Northshire Abbey from its first shot. Skip cinematic in Northshire leads to the assembled trio. Escape and Android Back follow the same boundaries, including during replay. Keep inspection, leaving for camp and voluntary replay from the Elwynn journal available without new grants. Older profiles default to completed. A replay uses the starter versions without changing the live roster, scrolls or random streams. On the first manual vineyard run, give context-specific prompts and defer to legal target previews. Keep automatic combat available.

**J2a · The Open Hand and The Long Way Home, in review.** Each of the 40 regions has a single opening and aftermath. Start with the [scene plans](OPEN-HAND.md) and [directing guide](STORYBOARD-SPEC.md#directing-a-region). Reconcile [dialogue](../content/war/chapters.txt), [locations](../content/war/locations.txt), [notes and closing lines](../godot/scripts/CampaignScript.cs) and actual combat. The first ten zones stay in the Eastern Kingdoms. [Book.SourceArea](../src/Game.Core/War/Rules.cs) maps difficulty slots to existing art, geography, encounter data and stable save IDs. [The continuation](LONG-WAY-HOME.md) takes the party to Kalimdor in regions 11–28 and back to the Eastern Kingdoms in 29–40. [Journeys](../content/war/journeys.txt) binds each source ID to its two scenes, performance directions and seven exchanges. Each native recruit keeps its previous element. Enemy level and party size follow the new position. Preserve the original and 21 December itineraries on load, including gaps, won stages, claim keys and the last destination. Resume at the earliest unfinished stage. Keep access already earned. Frame a real landmark, bring the camera close for a conversation and give the audience time to see a choice or discovery. The same location can mean something different after a victory. Voice every spoken line in both scenes. Preserve [casting continuity](CAST.md#regional-dialogue), captions, silent play and time for reactions. Leave optional field notes as written entries. Keep a threat out of arm’s reach unless an attack is happening. Use selected terrain and placements from the local Vanilla world with the game’s own lighting and palette. Reserve moving paintings for major turns in the story.

On the first Normal visit show the opening before stage one. Watching or skipping records the entry in SeenScenes for that stage. Old saves retain any prior stage flags. A cleared stage or prior win also suppresses the opening. Stages two through seven start directly. Only the first Normal boss win earns the ending, after settlement and before victory presentation. Retries, batch runs and higher difficulties never replay scenes. The player can tap Stories on the region map to replay either unlocked scene or read optional notes. A replay cannot start a battle, grant an item or change progression. The disposable Windows viewer unlocks all 40 regions. Watch from here plays both scenes for each remaining region, omitting battles and grants. Stories or Back ends the continuous viewing session on that region’s page.

Four brief passages use the opening’s oil treatment. Recall Hyjal from the audience’s point of view after Silithus and from Voss’s after Moonglade. Return to the tower door on the approach to Deadwind. At Light’s Hope, show the open hand and the released column before Voss goes with the guard. The final call receives a living pupil’s answer. The force behind the loss of control remains unnamed. The [review record](VERIFICATION.md#the-long-way-home) distinguishes the chosen ending from provisional plot details.

**J2b · Starter summons.** The call itself supplies charge, contraction, burst, scattering light, physical entrance and a ringing strike for each star, even at two stars. Leave out the scroll and rarity flourish on a guaranteed starter call. Do not consume a scroll or roll a summon. Keep the three original starter grants and existing skip, resume and skill inspection behavior.

**J3 · Adventurer's Chronicle.** A permanent account guide links each objective to the screen that advances it. Show current count, completion, preview, claim state and next destination. Count prior accomplishments where the objective permits. Credit completed actions even when the chapter is hidden. Persist claims atomically so retries and reloads award each prize once. Keep the guide available without forcing experienced players through repeated tutorials.

**First playable grouping.** Six Path chapters reference the same 36 goals as the Chronicle. Let players visit any chapter, including later chapters with earned progress. Use the same underlying claims from victory, Path, Chronicle and Elwynn. The regional journal tracks seven Normal stages with stars. Hogger awards the existing Lunar scroll once. Hogger’s bounty and the empty flour wagon lead to Westfall. The first version does not add new grants, mandatory visits, unrelated collection requirements or region locks.

**Guide structure, 20 December.** Organize the Chronicle into a teaching path, regional quest journals and permanent achievements. Gradually reduce prompts over the first 20–30 hours, a target to measure. Keep the collection journal dedicated to companions and their sources. Preserve existing claims and previously earned entitlements. The [proposed chapters](../ONGOING_SPEC.md#proposed-path-chapters) and examples below guide tuning. A guaranteed starter is granted only once.

| Milestone | What the player learns | Example prize |
|---|---|---|
| Settle in | Visit the circle, summon, inspect and form a party | Guaranteed starter trio through the opening ritual |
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

**W1a · Campaign route.** Establish geography, faction access and a reason to travel before balancing the route. Let the Alliance player earn cooperation with individual Horde characters gradually. Follow the [travel and allegiance checks](CAMPAIGN-DIRECTION.md#travel-and-allegiance) when reordering zones, rewards and difficulty. Preserve progress and replay flags across changes.

**W2 · Navigation.** One straightforward campaign route. The continent map shows progress and a clear next region. A regional map needs seven readable encounter points, their rewards and an obvious boss. A milestone unlocks a separate dungeon menu with a choice of farming destinations. Return directly to the last farmed stage or use a set's source link. Keep story order independent of which camp is active.

**Destination menus · 24 December, in review.** Keep Scenario, Dungeons, Raids, Sanctuaries and Challenges one tap apart. The two camp shortcuts enter Scenario and Dungeons directly. Show the seven scenario stages in order beside the regional map. Either a marker or its row opens the same party. Keep difficulty, set, recruit, earned stars, both star prizes and the story link in reach. The atlas locates the listed regions on each continent and offers a shortcut to the campaign frontier.

Let players inspect a locked destination and see its requirement. Keep dungeon selection, the boss, all twelve floors, odds, records and auto orders together. Show all seven raids on a two-continent map, with the selected boss, phase change, squad requirement and drops. Place the tower, world boss and Arena under Challenges. Back from party selection returns to the activity and encounter being prepared. Opening these menus does not change the campaign route, save format, rewards or access rules.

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

**U7a · Recognizable awakened forms.** Use [radiant edges and sparse, class-specific motes](PROGRESSION.md#selected-direction--after-the-ceremony). Keep the stronger aura and wing silhouettes available for earned cosmetics. Favor a coherent equipment set for humanoids where the rig permits it. For beasts, test lit eyes, luminous markings, energized claws, magical breath and a short movement trail. Check anatomy and legibility at idle, in motion and among a full party before applying a treatment to a family.

**U7b · Variety review.** Use the [awakening and ability map](AWAKENING-MAP.md) when designing or reviewing a family. Compare all five members, the effective combat rules, the reward, and the role of each ability before and after awakening. Count leader ownership, unlocking a leader, innate traits, new passives, strengthened moves and training separately. Reference frequencies are provisional design comparisons. Record the gameplay reason for sharing or diverging.

**U7c · Same-grade comparisons.** Follow the [family reference and balance review](FAMILY-REFERENCES.md). Match each member by natural stars and prefer the same element. Record a precise source spell separately from the family comparison. Carry over a useful mechanic and its timing when justified. Give it our own implementation, presentation and team decision. Preserve exceptional specialists with accessible answers. Verify weak or oppressive kits by matchup and mode before changing them. Review the five siblings together. The reference map and trials are provisional.

**U7d · Spellbook review.** Read the [batch rules](../tools/roster-map/design/books/README.md) with the proposed member and both forms before production. The design register covers 15 batches of ten families. For batches 11–15 use the [sibling trials](../tools/roster-map/design/books/trials.psv) and [passive triggers](../tools/roster-map/design/books/traits.psv). Require an attainable trigger, a counter and a defined outcome with a missing second target or interrupted effect. Preserve the current cast library and compare the existing move before a replacement. A numerical proposal, a source cooldown and an observed game value are separate facts. Choose one testable change at a time and verify targeting, turn order, interrupted actions, scaling, legal AI choices and sibling tradeoffs. The game continues to use its current kits until an implementation is verified.

**Jobs within a family.** Use the [elemental role review](FAMILY-ROLES.md) for every new or revised family. Most families should span multiple jobs. A specialist family may have five attackers, five supports or five hybrids when each earns a place for a different reason. Give many families a member capable of carrying the team's damage. Do not force one healer, one tank or a fixed job per color. Author the scaling stat, primary team job and secondary functions separately for each member. HP can power a bruiser, protector or healer. Support includes setting up damage, removing buffs, controlling turns and denying healing. Let players find these functions even on an attacker. Check the actual skill behavior across both forms.

**Sibling choice test.** Assign signature effects deliberately. Keep a shared basic and related secondary moves where appropriate. For each element, write down a matchup where the player would choose it, which sibling they would leave out, what advantage they give up and how the opponent can answer. Compare all five in the same encounter before and after awakening. If switching elements changes only the numbers, color or targeting radius without changing a decision, revisit the kits. Check that passives and upgrades preserve those tradeoffs.

**U1 · Families.** Collect inhabitants of Azeroth, including humanoids, beasts, monsters and unusual creatures. A family has a recognizable silhouette, combat theme and five members — Fire, Water, Wind, Light and Dark. A Human Wizard and a Troll Magi deserve different tactics, animation, personality and spell design. Changing the model alone does not establish a new family.

**Family identity and model reuse.** Give each creature family a distinct underlying body across recruit, awakened and trophy forms. Whelp and hatchling are one juvenile dragon family. Colors, effects and display IDs alone cannot establish a second family. A humanoid that can wear a full equipment set may share its race model with another family when it has a different combat job, a distinguishing equipment silhouette and its own stance or attack motion. A faction uniform or rank alone stays within a family. Apply the creature rule to a fixed humanoid model that cannot support those changes.

Compare the [model plan](../tools/roster-map/design/model-plan.psv) and [humanoid gear briefs](../tools/roster-map/design/humanoid-gear.psv) at battle distance. Hide labels, stars and spell effects. Compare unawakened peers first, then awakened peers. Each should be identifiable in both comparisons and retain its identity through the upgrade. Verify the actual attachments in motion. A missing model or gear set requires review before release.

**U1b · Armor availability limits humanoid families.** Before admitting another equipment-capable family, claim two coherent looks in the [armor register](../tools/roster-map/design/ARMOR.md). Reserve each distinctive armor shape globally across races, classes and forms. Share its elemental recolors inside the family. Prefer T1, T2, T2.5 and T3 for awakening. Exclude T0 and T0.5. Count shared AQ meshes once per armor type. Consider non-tier dungeon gear for a natural three-star, and deliberate level 30–59 ensembles built around one theme. Record each addition and its purpose. Hold proposals that lack a distinct set. The Scarlet Monastery trio may share original dungeon gear, including overlapping pieces. Use Whitemane, Herod and Scarlet Commander Mograine as the references for the Inquisitor, Champion and Commander. Preserve their distinct weapons, stances and encounter roles. Keep the latter two in reserve pending roster review. This exception does not release other families' tier reservations.

**U1a · Natural grade and silhouette.** Judge rarity on the unawakened model at summon and combat distance. Consider size, age, equipment, stance and movement. An ordinary dragon whelp belongs at 3★. A large creature may also be common. For a small 4★ or 5★, show what makes it exceptional without reveal effects and name the specific decision its kit creates. An elemental tint, inflated scale or future awakening cannot carry the grade. Check the [provisional grade plan](../tools/roster-map/design/GRADE-PLAN.md) before producing a family. The live Dragon Guardian still starts as a whelp and needs an adult base review.

**U1c · Mixed natural grades.** Natural grade belongs to a family and element pair. Use a family default with deliberate exceptions where a sibling's kit warrants crossing a grade boundary. Allow different grades among Fire, Water and Wind too. Preserve worthwhile lower-grade siblings. Show the chosen member's grade in the journal, summons and sources. Use that grade for rarity gates and initial recruitment. Keep natural grade separate from evolution. See the [Scarlet trio and grade checks](../tools/roster-map/design/SCARLET.md).

**Scarlet decisions.** High Inquisitor Whitemane is a natural 5★ in all elements. Limit Sleep to one or two siblings. The proposed split gives Wind the sole area Sleep inspired by Hathor, Dark a longer single-target Sleep and Fire, Water and Light separate roles without Sleep. See the [five kits](../tools/roster-map/design/SCARLET.md#whitemane--five-natural-five-stars). Herod is a natural 4★ in all elements. Scarlet Commander Mograine has three natural 4★ members and two natural 5★ members. Light and Dark for the latter two are provisional. The spell designs and roster seats are pending implementation.

**U1d · Awakened names.** Give each family and element a short, memorable name that a player can call out in a team discussion. Use personal names for most siblings. Draw on the culture, sound and history of the creature. An animal can earn a nickname, an invention can carry a workshop name and a spirit can carry a title. Reserve matching elemental compounds for a few deliberate sets, currently Earth Warden and Stone Gargoyle. Write all five explicitly. Never generate names from a universal list of elemental prefixes.

Read the five names aloud together, then compare against the rest of the roster, the story cast and ability names. Avoid rhymes and spelling variants that make two picks easy to confuse. Keep names distinct ignoring case and apostrophes. Check the shortest labels in battle and the Journal. Before awakening use the family name. Copies, levels, gear and trophies retain the same member name after awakening. Lookup uses the family and element. A rename must preserve save identity, combat behavior and review notes. See the [name register](../tools/roster-map/design/README.md#awakened-names).

**U2 · Member design.** Define natural stars, attainable sources, role, base stats and growth, kit, AI preferences, awakening, presentation and a personal awakened name for each member. Share a recognizable family basic. Let groups of elements share a second move or signature in overlapping combinations. The five members should have distinct tactical kits. A palette, name or scaling change alone does not count. Give a shared move the same name, symbol, core effect and motion across elements. Keep elemental coloring, affinity, role scaling and upgrades explicit. Add a fourth skill or leader effect where it improves the kit. Awakening can improve a skill, add a passive or change a stat. Keep useful natural three-stars viable in endgame teams.

| Example | Shared family idea | Fire | Water | Wind | Light | Dark |
|---|---|---|---|---|---|---|
| Human Wizard | Build arcane charges | Multi-hit burst | Freeze | Shield | Cleanse | Steal buffs |
| Troll Magi | Mark enemies with hexes | Detonate marks | Suppress healing | Spread poison | Spirit revival | Health exchange |
| Riverpaw Gnoll | Hunt a weakened target | Bleed | Slow | Chase | Guard | Ambush |

**U3 · Stars, levels and investment.** Natural grade records starting rarity forever. Current stars control the level cap. One through six stars cap at 10, 20, 30, 40, 50 and 60. Evolution, awakening and skill levels are separate. Keep evolution costs predictable and the effort meaningful, with little repetitive preparation. Duplicates and a rare universal skill-up creature improve skills.

**U3 and U7 · Growth presentation.** Use the [intent and review plan](PROGRESSION.md) for the cost preview, ceremony and return to the ally. Show both models for awakening, the actual affected move for this element and equipped stat gains from the same calculation as combat. Show the new level cap and carried level for evolution. Show skill rank and basic power before damage modifiers for training. Let players choose a universal trainer or identify and confirm a specific eligible copy. Recheck eligibility before spending. Save before the reveal. Skipping and replaying only affect presentation. Never announce a passive, speed increase or ability unlock unless that member actually gains it.

**Default.** Use a simple published evolution cost by current star tier, bulk selection of eligible fodder and earned evolution materials. Avoid chains of manually raised fodder. Protect locked, favorited, equipped, assigned and last-owned members from automatic consumption. Show a preview, cost, exclusions and exact result before consuming anything. Family duplicates can feed skills across elements. Validate costs and level carryover before making either permanent.

**U4 · Special families.** Design a few multicolor legendary families with a memorable route to a specific member, for example an early fusion whose cleanse makes a new boss accessible. Other colors should have distinct kits and sources. **Default.** Use original family members for collection and keep famous named figures available for story and encounters. Specific named playable exceptions remain open.

**U5 · Summoning economy.** Target **1% natural five-star probability per Arcane or Lunar summon**. Show the actual pool and odds before spending scrolls. Tune scroll supply alongside probabilities. Light/Dark members should be meaningfully rarer and attainable through regular play. Interpret the suggested 50% rarity difference provisionally as about **1.5 times the expected effort** for a comparable grade, including scroll supply. Measure earned opportunities per hour separately from conditional odds. Avoid penalizing both sources at once. See [economy tests](VERIFICATION.md#economy-tests).

**U5a · The summoning circle.** The three scrolls, their star ranges and the shared surge are player decisions. The specific percentages and supply below are first-playtest tuning. Display the selected rates and eligible schools before spending. Draw a grade, then uniformly select among the eligible family and element pairs of that grade. This matches the existing two-step family and school draw while grades are uniform within families. Update the runtime pool before enabling mixed families. Charge and save all results once before presenting one or ten allies. Reveal all, skipping and inspection cannot draw again. Track discoveries per family and element.

| Scroll | Schools | 1★ | 2★ | 3★ | 4★ | 5★ | Surge |
|---|---|---|---|---|---|---|---|
| Normal | Fire, Water, Wind | 70% | 27% | 3% | — | — | 3★ |
| Arcane | Fire, Water, Wind | — | — | 88% | 11% | 1% | 4★ and 5★ |
| Lunar | Light, Dark | — | — | 88% | 11% | 1% | 4★ and 5★ |

Start with ten Normal and six Arcane. Normal has a 1/5 drop roll on wins and a five-scroll hourly offer. Arcane uses the former standard sources including first boss wins, milestones, packs and a 1/18 win roll. Lunar retains its 1/27 win roll and its own sources. Each Sanctuary has a 12% local recruit chance. Light and Dark draw from 1★ and 2★ there, the other three from 1★. The Journal links to valid sources.

**U5b · Reveal direction.** Follow the moving spindles with dry paper, then let the burn edge hiss and crackle as it dissolves. Give the first point of light a distinct sound. Aim for cheerful anticipation as the orb grows. Keep the moving air and let a warm, rising harmony lead into the impact. Carry its resonance through the moving streams, the disc and the reveal, leaving room for each star to land. A ball of light gathers inside the twisting streams and contracts. The Lunar scroll uses one violet and one white stream for both schools, including around the golden 5★ core. Scatter it outward on the reveal so the actual summon emerges from the center. Frame 4★ and 5★ results with an arch of raised gold stars, larger toward the middle. Keep the compact stars on other grades and collection screens. Each star lands with a low impact and a short metallic ring. The last strike resonates longer. Keep 4★ and 5★ motion, camera and audio identical within a scroll type until the first contraction. Continue moving through the second golden surge on 5★, with no frozen interval. Current timing targets are a 1.8 second reveal for ordinary pulls, 4.2 seconds for a surge and 5.6 seconds for 5★. Settle the result at 3, 6 and 7.9 seconds respectively. Allow Skip and a batch summary. Reserve forced outcomes for disposable previews. Awakening switches between the actual models. Evolution shows the gained star and level cap. Both show measured stat changes. Glyph enhancement reveals main value and each substat roll in order.

**U8 · Collection menus.** Allies opens each owned copy with its actual level, lock, form and equipment. Journal opens the family catalog by element. Keep the selected family in view when comparing elements. Show current ownership, duplicate count and discoveries separately. Discovery begins on recruitment and survives training. Existing profiles receive credit for all members still owned. Never infer previously consumed members from unrelated progress. Show the lowest star tier first and increase stars as the player scrolls down. Use natural stars in the family catalog and journal, current stars in the roster and party pool. Within a rank place unawakened copies before awakened ones, then higher levels first. Use a continuous vertical list with wheel, swipe, drag and a position indicator. Keep tabs and filters in place and restore the scroll position after inspection. Open the catalog in unawakened form and offer the awakened view second. Keep stored IDs, saved team order and leader assignments intact. Use a portrait of the matching form and element. The owned model also reflects raid looks. In All families, show only Fire, Water, Wind, Light and Dark tabs. Each tab lists each family once in that element. Keep the family selected when switching elements, including in the journal detail view. Only My allies offers an All tab across elements. Search the current view by exact stars, type and a named effect. Allow form filtering of owned copies. Show the matching skill, with its actual elemental rules and applicable awakening changes. Keep equipment bonuses out of skill search.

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
| Common | White | 0 | Campaign, eligible dungeons and raids, starter rewards, merchant stock |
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

**G7 · Inspection.** Arrange six selectable positions clockwise from slot 1 at the top. Picking a position shows its equipped piece and filters the inventory. Let the player narrow by set type, see each type’s effect and matching count, then compare main stat, potential at +15, innate, secondary rolls, stat changes and set thresholds. Confirm transfers from another ally and show consequences for that ally. When no items match, show possible main stats and a route to a source. During a reward comparison, distinguish the incoming glyph from what is worn. Opening a position inspects the actual item there without changing the wearer or spending resources.

**G8 · Visible substats.** Give the glyph bag, reward comparison, equipped-slot inspection and merchant the same four substat positions. Show each rolled value, the count out of four and the enhancement milestone for each empty position. List a fixed innate independently. A Common +0 drop has no initial regular substats. Its first line unlocks at +3. See G2–G4 for rolls and enhancement.

**G6 · Value of a run.** Target three to four hours for a very good, intentionally targeted endgame piece. Functional sets arrive much sooner. Perfect rolls remain a long pursuit. Include unwanted drops, enhancement costs, travel between runs and failed attempts in this measurement. Monitor the unlucky tail as well as the median.

## Combat

**C7 · Manual commands (20 December, agreed direction).** Select an available active skill first. Show its effect, highlight the skill, mark eligible enemies with red arrows or eligible allies with green arrows, and wait for a separate tap on a combatant, its marker or its plate. A tap on the field before selection, changing skills, an invalid target, Cancel and Back spend no turn. Back clears a selection first. This applies even if the caster is the only choice. Passives and turns lost to control never request manual confirmation. Keep automatic play independent.

**C7 · Skill availability.** Darken a cooling skill’s art and center a large outlined count of the owner’s remaining turns on it. Restore the bright icon and stat line at zero. Show timed passive rests the same way while keeping the passive label. Silence and provoke alone dim affected skills with a reason and no cooldown number. Changing targets, Auto and enemy turns must never create a countdown.

**C7a · Ground markers (Nico, 24 December).** Every unit stands on a marker in its own element. Nico called the old plain hoops "really crude" and chose **Living ground** at full strength as the starting look: embers in cracked earth for Fire, ripples for Water, curling gusts for Wind, a burst of rays for Light and a slow violet swirl for Dark. **Carved seal** and **Soft light** are the other two styles.

- **What it tells the player.** Whose turn it is gets a bright rim with two lights running round it and a low curtain of light. An enemy that can be chosen gets orange-red hooks pointing in. An ally that can be chosen gets green marks pointing out. The shape differs as well as the colour, so it does not rely on telling red from green. A priority target in Auto keeps steady hooks. Bosses and mid-bosses have a wider ring with a band of runes.
- **What the player can change.** Camp & preferences › Ground markers has the three styles and three sliders: Waiting units, Whose turn it is, and Targets. Each runs from 0 to 150%. Every style remembers its own three, nine in all. Restore resets only the style on show. The page shows five real units, one per element.
- **When it is hidden.** In camp, on a fallen unit, while the party runs and while a unit has left its spot.
- **Safety.** A missing or damaged marker setting falls back to its starting value. It must never stop a save from loading.

**Default.** Every slider starts at 100%, except Waiting units under Carved seal at 45%, which looked too busy at full strength. The floating arrows over targets stay, so setting Targets to 0 still leaves a cue.

**Target scope.** A single strike obeys provoke and threat. An area attack marks every living foe and any one confirms the group. A party effect marks living allies including the caster. Aegis defends a selected other ally, or shields the caster when alone. Soul Ward can name any living ally. Auto keeps the weakest-ally rules. The existing revive also heals the party. While anyone is down, mark only fallen allies for confirmation and revive all of them. Otherwise show the living party for the heal. Validate the recipient again at commitment.

**P11 · Contact and travel (20 December, agreed direction).** Resolve the turn once. Keep pre-hit health visible through anticipation. On contact, show the actual HP change, a delayed damage trail and a reaction. Give a lethal hit time to drain, play the fall once and hold the settled pose. Finish the last fall before the party moves. Surviving models run forward, the view follows through continuous scenery, and the next formation comes into view before input returns. Keep basic actions quick. Give signatures and boss arrivals a distinct shot with a cuts-off option.

**Combat rollout · 20 December.** The [main game](VERIFICATION.md#combat-rollout) uses the Vineyard confirmation controls, health trail, death animation and forward travel. Show the selected skill and legal targets until a second tap confirms. Allow priority targeting during Auto. A speed change applies to the next action. Keep inputs locked during travel and boss introductions. The cuts preference controls the boss camera, travel arc and existing critical camera. The original preview still stages every signature with cuts enabled. Keep normal saves, battle stats, inventory and reward destinations in the main game.

**Provisional timing.** At 1×, drain HP over 0.18 seconds and finish the damage trail by 0.48 seconds. Allow at least 1.92 seconds after lethal contact for the fall and hold, including extra time for Worldsplitter’s second hit. Run 16 world units over 2.54 seconds on the approach. Divide travel and the 2.15-second boss introduction by the square root of battle speed. Northshire Vineyards uses one continuous road. For distinct rooms, follow the outgoing formation to the midpoint, briefly darken the view during the room change and finish the approach with the incoming team. Show the squad number on raids and change teams only at the designated handoffs.

**C5 · Leadership and passives.** The designated leader supplies one stated squad bonus. Scope may be global, a specified activity or a subset of allies. List eligible activities and recipients, show active or inactive before entry, and show the reason an effect is inactive. The first slot of each raid squad leads only that squad. Use the same eligibility on attack, defense and auto. Apply once, never once per wave. Passives belong to their bearer independently of leadership. Expose triggers, targets, thresholds, limits, timing, awakening requirements and feedback on activation.

**C6 · Encounter pacing.** Standard dungeons have four encounters with a mid-boss in the second. Standard raids have five with a mid-boss in the third. Squads cover waves 1–2, 3–4 and 5. Carry HP, shields and cooldowns within each squad and score seals only on handoff. In Shadowfang Keep, each living escort heals Baron Silverlaine for 10% on his turn. In Molten Core, each living escort absorbs 25% of Garr’s incoming strike damage. Both mid-bosses resist hard control. Give other instances their own mechanics as they are authored.

**P7 · Boss framing.** Reserve roughly three quarters of the open battle height for the final boss. Move the escorts, camera and hit targets to fit. Keep the full silhouette and party feet readable around the HUD. Mid-bosses must stand out immediately, with a visible rule and their own entourage. Review the entire route as one sequence with different scenery, ground, architecture and local enemies at each stop. A second view of the same clearing is insufficient.

**P8 · Formation and battle HUD.** Frame the party from above and behind on a diagonal. Stagger the front and rear ranks across the lower foreground. Leave a clear approach to the enemy group in the upper right. Put the boss furthest back with escorts ahead and to either side. Give each ordinary combatant a compact health and attack bar above the model. Bosses and mid-bosses use a single wide top health bar with their name, health, turn progress, shield and visible status icons with remaining turns. Preserve target selection on both the model and the bar.

**P9 · Equipment coverage.** Use the local vMaNGOS creature and equipment templates and the client appearance data for every eligible display, including ordinary enemies, mid-bosses, bosses, summons and alternate forms. Bind standalone head, shoulder and hand meshes to the correct sockets, retaining the baked outfit. Check template identity when multiple NPCs share a display. Record missing sockets and source meshes. Only use an authored fallback where it suits the unit. Creatures without separate gear retain their original body and natural attacks.

**J5 · Loot.** Every reward presentation pairs the icon with a readable name, quantity and description of its use or effect. Show a distinct emblem for each glyph set, rarity frame, star count, slot, main stat and access to substats. Include recruits, shards, currencies, consumables, skins and Chronicle claims. Show individual drops in repeat summaries. Neither color nor a row of stars alone identifies an item.

**J5 · Results implementation, 20 December.** [The local artwork list](../content/war/reward-icons.txt) fixes each interface symbol independently of the ability sheets. Use the same grant for the Chronicle label, picture and payout. Keep player-provided pixels in the local media manifest. Recruitment uses a family portrait and the particular earned ally. Raid rewards enumerate only newly unlocked families and show their trophy models.

A completed battle settles and saves before the celebration. Store this run’s stars, best stars, victory or loss evidence, the participants’ XP and level endpoints, the glyph ID and individual grant identities. The first clear keeps the normal gold and XP bonuses. The XP detail counts only progress up to the cap and compares stats using the same gear on both sides of the level change. Skipping, viewing stats and returning cannot roll loot. A loss pays nothing and retains the normal Arena rating penalty. Name the leading damage dealer in the last wave fought. Direct damage alone cannot establish the killing blow.

**J5 · Stage-clear sound, in review.** Bring in a short, cheerful orchestral phrase as the victory title appears. Give the downbeat weight with a drum. Keep the melody clear through the last chord by lowering the background score, then ease the score back in. Play the same phrase more quietly on repeat wins. Music controls the tune. Sound controls the drum, the first-clear cheer, earned stars, level changes and drops. Give each earned star a soft brush of cloth. Keep the reveal skippable, restore the score on exit and leave low-power farming quiet. See the [Windows review](VERIFICATION.md#stage-clear-theme).

Preview equipment using the roster's combat calculations without leader effects. Replacing a slot returns the old item to the bag. Show whole-set changes, the affected stats and the guaranteed main value at +15. Secondary rolls are unknown until enhanced. Equip only a still-owned bag item on a participant. Recheck all sale protections on confirmation. Use the roster to move an already worn item. Keep confirmed sales final. Suggest a wearer who can finish a set, then an empty slot. Show a newly completed Chronicle goal before previously waiting claims.

The first Northshire glyph gives flat attack. Fortitude requires a second matching piece on that wearer. Echo Ridge Mine gives slot 2 and its main stat varies. Compare the actual resulting HP, including any HP main or secondary stat. Preserve retry, party preparation, regional milestones, next available floor or stage, and a route to free space when full. Repeat summaries order available items by rarity then stars. This order helps inspection and does not estimate power for a given ally. A stopped repeat keeps the grants from settled runs only.

**C1 · Tactical identity.** Teams of three, four or five as specified per encounter. Display enemy intentions where relevant, attack bars, HP, elemental relationships, status icons, remaining turns and skill cooldowns. Allow manual skill and target selection, automatic play, priority targeting and speed controls. A player must be able to understand who goes next and why a setup worked or failed. Raid encounters can coordinate three teams.

**C2 · Deterministic resolution.** Speed fills attack bars. A unit reaching readiness acts, spends its bar, resolves skills and enters cooldown. Persist a stable tie-break rule. Fire beats Wind, Wind beats Water, Water beats Fire. Light and Dark each have advantage against the other. Support glancing, ordinary, crushing and critical hits, plus resistible and guaranteed effects. Resolve each hit and each status attempt explicitly. Separate activation chances from Accuracy versus Resistance. Show immunity, resistance, misses and prevented damage distinctly.

**C3 · Required toolkit.** Attack up/down, defense up/break, speed up/slow, critical buffs, shields, immunity, invulnerability, cleanse, dispel, heal block, healing, damage over time, stun, freeze, sleep, provoke, silence, attack-bar manipulation, cooldown changes, counters, extra turns, revival, leader effects and triggered passives. Keep scope and duration on each effect. Bosses disclose immunities and meaningful alternative strategies. Ensure counters and extra turns cannot recurse indefinitely.

**Default sequencing.** Apply eligible leader and opening set effects before the first bar advance. Resolve turn-start effects, control, action, per-hit damage and effects, reactive events, deaths or revival, then turn-end clocks and the next eligible actor. Give same-event triggers a stable ordering. Specify exceptions in skill data. Preserve team HP and cooldowns between waves by default. Tune exact multipliers, bar overflow, resistance floor, trigger limits and cooldown timing against replayable examples before locking them.

**C4 · Presentation follows the result.** Ordinary attacks are quick. Characters close distance, plant, make contact and recover. Reserve the longer camera cuts for critical moments, with a frequency setting and an off switch. Avoid a separate cut for each hit of a multi-hit spell. Signature skills remain identifiable in condensed mode. Crit decisions, damage timing, drops and the next turn come from the simulation. Camera, frame rate and animation speed cannot change them.

## Repeat battles

**R1 · Twenty runs.** Offer a 20-battle batch on eligible cleared content. Display the team, destination, run count, progress, stop button, space remaining and cumulative loot. Let the player review drops and return to camp during the batch. Inspect the team without mutating an active fight. Stop safely at the limit, on a loss, on insufficient storage or on request. Explain the reason and retain all earned rewards.

**R2 · Low power.** Offer a dim, minimal display with reduced frame rate and suspended expensive world and spell rendering. Show run number, state and a deliberate wake control. Use identical combat rules, timing and rewards. Check actual device power and thermal behavior. **Default.** Run while the game is active. Save the last committed result and pause safely on OS suspension. Resume without lost or duplicated loot. Closed-app farming remains undecided.

**R3 · Economy.** Keep currency purposes simple. Gold pays for upgrades, scrolls grant summons and materials support awakening and growth. No paid acceleration. **Default.** Allow unrestricted runs during tuning. Energy limits and rested bonuses remain open until the team measures progression with twenty-run batches.

**R4 · Merchant’s hall.** Offer optional hourly and weekly stock and fully disclosed packs for earned gold only. Show price, quantity, remaining balance and storage constraints before purchase. Recheck at confirmation. Each slot can sell once per period. Keep the most recent purchase period across saves and clock rollback. Browsing and purchases must leave battle and summoning rolls alone. No paid currency, randomized pack contents or purchase requirement.

**Playtest defaults, 20 December.** Six hourly offers refresh on the UTC hour. Six weekly offers and three fixed bundles refresh Monday at 00:00 UTC. Rotate glyphs and shard elements. Use Normal and Hard campaign tables for the hourly and weekly glyphs respectively. Cap quality at Rare. First expedition costs 4,100 gold, Five shrines 6,500 and Moonrise 14,500. [Stock and pricing](../src/Game.Core/War/Market.cs) are provisional. Measure how often a player can buy scrolls and still enhance equipment, including players who never check hourly stock.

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
- **W4, U5 · Superseded by U5a.** Both scrolls used to roll 25% two-star, 63% three-star, 11% four-star and 1% five-star. The standard pool draws Fire, Water or Wind. Lunar draws Light or Dark. Regular repeat wins roll a standard scroll at 1/18 and a lunar at 1/27, with additional first clears and milestones. Regional recruits roll at 6%. Sanctuaries have a 12% one-star recruit chance to make all five colors of the two non-scroll families available.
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

**U2 · Elemental assignments.** Each pair in [branches.txt](../content/war/branches.txt) selects the second move and signature for one member. Read Fire, Water, Wind, Light, Dark from left to right. Zero selects the family original in that slot. One and two select the alternatives for that slot in order. Use two or three options per slot in the first build. The support package adds at most one more per slot, in [additions.txt](../content/war/additions.txt), read the same way. Test the five pairs by their combat rules and by their artwork. Do not change a saved unit's family or school to update its skills.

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

## Element palettes on casts · 19 December 2026

**Decision (Nico, 19 December).** A family's spell follows the element of the member who casts it. It "should be color palleted in each elements direction, and in some cases, that means changing up the overall spell color mix". A flat wash of one hue is a fault.

**Before.** Only the light of a cast followed the element: glows, rings and ground cracks took two palette colours. The subject kept its authored colours, so a wolf was the same pale blue for all five members.

**Method.** [ElementTones.cs](../godot/scripts/ElementTones.cs) holds a palette for each element and `Sculpt` passes every piece colour through it as a stage is built, so no cast was rewritten. Each element has a ramp of twelve colours for lights and another for lit parts, indexed by the authored hue and blended as colours. A subject that has three colours of its own therefore keeps three different colours in every element. Lit parts stay nearer the element's home colours and the second colour is carried by light. Dark lit parts lean to one end of the element and bright ones to the other. Greys, bone, rock and smoke take a dark or a light neutral of the element at low saturation.

| Element | Home colours | Lights from the far side of the wheel | Parts from the far side | Darks to lights |
|---|---|---|---|---|
| Fire | crimson, red, orange, gold | white heat | dark ember red | crimson to gold |
| Water | royal blue, azure, teal, aqua | sea foam | pearl, driftwood | indigo to aqua |
| Wind | leaf green, lime, jade | pollen yellow | straw, mint | pine to lime |
| Light | amber, gold, ivory | pale sky | white marble, peach | amber to pale gold |
| Dark | indigo, violet, purple, wine | fel green | pewter, plum | indigo to orchid |

All values are provisional tuning. Named bosses keep their authored colours. The first version folded every hue into one arc around the element's hue and was replaced the same day because it gave pink and purple washes.

**Limit.** The regrade cannot invent a mix. A subject written in one colour, such as the wolf, comes out in one colour and its shade. Nico saw this as flat. The fix for those belongs to the redesign below, where a move is drawn for the elements that own it.

**Decision · unique looks per family (Nico, 19 December).** The combat rules already gave each family two or three second skills and two or three signatures, split across its five elements as 2-2-1 or 3-2, each with its own name and icon painting in [branches.txt](../content/war/branches.txt). The casts did not follow: 624 named moves were drawn by 136 casts, so Kingslayer, Bone Picker, Widow Kiss and Headtaker were one guillotine. Nico asked for the design of all 100 families and then for all of it to be built ("I say build all the families"). [SPELL-DESIGN.md](SPELL-DESIGN.md) is that design and it is built: 504 new casts in `SculptedMoves00.cs` to `SculptedMoves32.cs`, keyed `kind:N:0` for a family's basic, `kind:N:1:Rule` for a second skill and `kind:N:2:Rule` for an alternate signature. A move falls back to the shared cast of its rule only where the design handed that cast to the family. When two or three elements of a family have the same move it is one cast, regraded per element. Each move's description in the spellbook comes from [casts.txt](../content/war/casts.txt). Still open: the proposed names for the 100 basics and 100 family second skills are not applied, because the rules look moves up by name; and 16 shared casts have no caster left and are kept in the code until Nico says to drop them. Nico has not reviewed the 504 in motion.

## Battle bar · 19 December 2026

**What it shows.** The bar at the bottom belongs to the unit whose turn it is, enemy turns included, and is redrawn for the next unit when an action ends. That was already so in a fight. The review films forced one cast after another outside the turn order and never redrew it, which is what Nico saw as "the same bottom skills … regardless of who's attacking". The films now show the caster's bar.

**Skill in use (Nico, 19 December).** The skill being used is marked on the bar while it plays. Nico rejected a wash over the button ("making it dim … doesn't feel like good design") and a filled halo ("the halo is full button. it should be around the border, with a rotating border kind of animation … triple AAA polish. Huge part of the feel"). It is now [skill_halo.gdshader](../godot/shaders/skill_halo.gdshader): nothing over the face of the button, a thin rim in the caster's element colour, two lights that circle the border with white-gold heads and long tails, a few motes shed behind them, and a short flash on arrival. Provisional tuning; Nico has not seen this version.

## Sizes and fourth slots · 19 December 2026

**Unit sizes (applied, Nico 19 December: "Apply the sizes").** Every unit used to be fitted into one box, so a murloc stood as tall as a human and winged or long creatures were shrunk to about 0.4 tall. [UNIT-SIZES.md](UNIT-SIZES.md) gives one factor per family, kept in [sizes.txt](../content/war/sizes.txt): 23 stay, 62 grow and 15 shrink, in fights and in camp. Bosses keep their own sizes, single-unit views keep the plain fit and an enlarged enemy is held to the room above it. Provisional tuning.

**Fourth skills and passives (built; Nico, 19 December).** Nico: "some are always on passives, others have CDs once activated by some given thing", and then the rarity rule: "passives that can be active should be only on 4* and up, the 4th skills or active passives should only go at best 3* light and dark. Keeps things rare/interesting", with "keep last bastion on the warrior".

**Rarity rule.** A fourth slot belongs to every member of a natural 4-star or 5-star family, and only to the Light and Dark members of a natural 3-star family. No family below 3 stars may have one. Last Bastion on the Human Warrior is the one named exception and every Warrior keeps it. The data loader refuses a row that breaks the rule and `Book.HasFourth` decides it per member. No 3-star family has a row yet, so the Light and Dark case is allowed for and unused.

Six families have a fourth slot, listed in [fourth.txt](../content/war/fourth.txt). All numbers are provisional tuning.

| Family | Stars | Kind | Name | Rule |
|---|---:|---|---|---|
| Dragon Guardian | 5 | active, cooldown 5 | Hoard's Wrath | Strikes every foe at 150% and gives the living party haste. The unit chooses it when it faces more than one foe. |
| Ancient Protector | 5 | active, cooldown 4 | Deep Roots | 85% chance to provoke each foe for a turn; shields itself for a fifth of its health and gains guard. The unit chooses it when it has no shield. |
| Frostsaber | 4 | fires, then rests 2 turns | Blood Scent | When its side fells a foe it gains half an attack bar. New. First built on the 2-star Dire Wolf and moved here under the rarity rule. |
| Human Warrior | 3, exception | fires, then rests 6 turns | Last Bastion | A strike that leaves it below half health gives it a shield of 15% of its health. It was once a battle before; it now rests and can fire again. |
| Human Wizard, Troll Magi | 4 | always on | Static Lock, Venom Pact | Unchanged rules, now shown in the slot. |

The six older passives of families below 4 stars (Cull, Cornered, Disarray, Ossify, Second Wind, Siphon) work exactly as before and have no slot on the bar.

- **Rules.** A fighter has four cooldowns. Rests run down on the owner's own turns, as cooldowns do. A passive can never be chosen. Silence and provoke block a fourth skill as they block any skill but the basic. Enemies of these families have the same slot.
- **Bar.** A unit with a fourth slot shows four narrower buttons in the span of three. The fourth says "Always on", "Ready" or "Rests N" in green for a passive, and its stat or cooldown for a skill. It lights with the same border when it fires on its owner's own turn.
- **Casts.** Hoard's Wrath is a gold hoard with a chest that is thrown open and an ingot for each foe. Deep Roots is a ring of roots round the caster holding a bark shield, with a root fist that beckons each foe. Last Bastion drops a steel tower shield in front of the warrior. Blood Scent runs three red wisps to the saber's muzzle over a paw mark. The two firing passives' casts play at their owner the moment they fire, outside any turn. The always-on passives have no cast of their own.
- **Icons.** Each fourth slot shows the family's painted passive tile, or its leader tile where it has none (Frostsaber, Dragon Guardian, Ancient Protector). No new art.
- **Not done.** The journal, roster and spell book still list three skills and show the passive on its own line as before. The two new skills have no awakening change. Balance was not studied beyond the regression.

**Element advantage (checked for Nico, 19 December; unchanged).** Fire beats Wind, Wind beats Water, Water beats Fire, and Light and Dark each have the advantage over the other. Light and Dark are neutral against the three. Attacking into a disadvantage, half the strikes glance for 65% damage and a glancing strike cannot be critical. Attacking with the advantage adds 15 points of critical chance, and half the strikes that are not critical crush for 130%. A neutral strike never glances or crushes, so Light and Dark never glance against each other. There is no effect that raises the chance to glance.

## Support package · 19 December 2026

**Decisions (Nico, 19 December).** After the [audit and proposal](SUPPORT-PROPOSAL.md): "Add a sixth support role. That doesn't mean that other classes don't have some buffs/debuffs, as the genre does, just that we are saying 'THAT'S A SUPPORT'. But every mon must be HP/att/def based - that's the genre." The twelve effects as listed. Yes to both balance changes. Icons: "Provide me with a prompt for the spell icons, after you've named and decided, and I'll go make them." He then corrected the first plan, which gave each family one stat base: "no, not each family. Some families have mons that don't share."

**Every member is built on HP, attack or defence.** The base is the member's own, read from its build in [builds.txt](../content/war/builds.txt): Striker, Skirmisher, Controller and Priest are attack, Bruiser, Warden and Medic are HP, Vanguard and Protector are defence. 273 members are attack, 129 HP and 98 defence, and 53 families mix bases. No member's stat line reads "Support" any more. A Medic's basic now scales with attack and HP as a Warden's does. This matches Summoners War, where the Fairy family is Attack for Fire and Dark and Support for Water, Wind and Light.

**Member balance and the 150-family plan.** Keep the 100 live family IDs, kits, art keys and five elements stable. The [next 50](../tools/roster-map/design/README.md) are proposals. Their existence in a planning table never enables a drop. Start with the role and an opponent's response, then choose the build. Raising the member's listed stat must improve each direct strike and its normal healing or shield pool. Leave fixed buffs and conditional utility explicit. Medics use 60% own and 40% recipient maximum HP. Wardens use their own maximum HP. Priests use five times effective attack. Alternate second skills have individual upgrades. Keep the primary percentage and flat speed in [balance.txt](../content/war/balance.txt) provisional until the remaining modes have been checked.

**Current Support label, before the broader role review.** The existing game labels a non-healer Support when its second skill buffs the team and its signature helps allies, including Bastion. This implementation misses offensive setup and some hybrids. Use U7b for the intended design. 48 members of 22 families are Supports: 26 on defence, 12 on HP and 10 on attack. Their siblings keep the family's role, and no family is all Supports. Base stats still follow the family, so no owned unit's numbers changed with its label. The roster shows base, job and role. The party picker has a Support filter.

**Four rule changes.**

| Rule | Before | Now |
|---|---|---|
| Provoke | The provoked unit struck the first Guard on the other side | It strikes whoever provoked it. The effect ends when that unit falls. |
| Lost turn | Skills kept resting while stunned, frozen or asleep | A unit that loses its turn does not rest its skills. |
| Poison | One poison, 8.3% of max HP a turn | Up to three doses, each 4% a turn with its own time left. The plate shows the count. |
| Glancing hit | Could land a debuff | Cannot land a debuff. |

Nico approved the first two by name. The last two were in the same part of the proposal and are built with them; they are his to strike.

**Twelve new effects, and Invincible in use.** All last two turns unless a move says otherwise. A buff is refused while Buff Block is on the unit.

| Kind | Effect | What it does |
|---|---|---|
| Buff | Fury | Critical damage +30 points |
| Buff | Endure | Health cannot drop below 1 |
| Buff | Defend | The giver takes half of each strike aimed at this unit. Ends when the giver falls. |
| Buff | Counter | Answers each enemy action that strikes it, once, with its basic at 75% |
| Buff | Reflect | Sends back 30% of the health a strike takes |
| Buff | Soul Ward | Falls, then stands up at 30% health, once |
| Buff | Threat | Every single-target attack goes to this unit. A provoked attacker still goes for its provoker. |
| Buff | Invincible | Takes no damage |
| Debuff | Blind | Half its hits glance, at 65% damage and with no debuff |
| Debuff | Brand | Takes 25% more damage |
| Debuff | Buff Block | Cannot receive buffs |
| Debuff | Bomb | When it runs out: damage equal to 120% of the planter's skill strength, ignoring defence, then a lost turn. A cleansed bomb never bursts. |
| Debuff | Oblivion | Its passive and its fourth-slot passive do nothing |

Instant effects added: steal buffs, pass a debuff to a foe, lengthen the party's buffs, lengthen a foe's debuffs, and rest allies' skills a turn sooner. The plates use spell icons already in the local pack. All numbers here are provisional tuning.

**Sixteen moves on 72 placements.** Each placement has its own name and motif in [additions.txt](../content/war/additions.txt). 111 members hold a new move, 21 to 23 in each element. Every earlier move is still used by a member. The three starters and the units met on the reference routes keep their kits.

| Slot | Rule | Effect | Members |
|---|---|---|---:|
| S2 | Embolden | Party Fury | 8 |
| S2 | Aegis | Defend the weakest ally and shield it | 3 |
| S2 | Riposte | Party Counter | 2 |
| S2 | Mirror | Party Reflect | 3 |
| S2 | Quicken | Allies' skills ready a turn sooner, bars +15% | 7 |
| S2 | Prolong | Party buffs last a turn longer, small heal | 6 |
| S2 | Dazzle | Strike one foe, Blind, pass it one of the caster's debuffs | 16 |
| S2 | Brand | Strike one foe, Brand | 16 |
| S2 | Hush | Strike all, Buff Block, their debuffs last a turn longer | 14 |
| S3 | Stand Fast | Party Endure for a turn and a shield. Rests 4. | 4 |
| S3 | Soul Ward | Ward the weakest ally for 3 turns and heal it. Rests 4. | 5 |
| S3 | War Song | Party attack and speed up, Threat and a shield on the singer | 12 |
| S3 | Sanctum | Party Invincible for a turn, cleanse and heal. Rests 5. | 4 |
| S3 | Time Bomb | Strike all and plant a bomb on each | 8 |
| S3 | Forget | Strip and strike one foe, Oblivion | 5 |
| S3 | Thieve | Strike all, take up to two buffs from each | 4 |

Fifteen Guard and Hunter families took a buff and a support signature, ten healer families one buff or ward, nineteen Hex families one specialist debuff and thirteen Mage families one. A shield or small heal from these moves is a share of the caster's own base stat. **Stand Fast, Soul Ward, Sanctum, Forget and Thieve follow the fourth slot's rarity rule**: natural 4-star families and up, or Light and Dark members of 3-star families. The loader refuses any other placement.

**Against the proposal's targets.** Supports 48 of the 50 aimed for. Healers who also buff or ward: 20 of 50, as aimed. Hex and Mage members with a specialist debuff: 63, against 60. Different buffs 14 and debuffs 15, as aimed. **Members who give allies anything: 166, against a target of 230. Not met.** The package mostly turned members that already helped a little into Supports. Reaching 230 needs a second round of placements.

**Icons.** Nico painted both sheets from [ICON-PROMPT.md](ICON-PROMPT.md) the same day. All 72 cells were checked by eye against their moves and match, in order. The sheets are imported with the settings of the other 21. Icons are tinted to the unit's element by the same shader as every other skill icon.

**Casts.** Each of the 72 placements has a cast of its own, in `SculptedSupport0.cs` to `SculptedSupport4.cs`, on four shared skeletons: a subject that rises beside the party, one that rises facing the enemy, one that stands with a single ally, and a spell thrown from the hands (rule 17). 40 are party-side subjects, 11 are objects aimed at the enemy and 21 are hand-cast spells: silk, gaze beams, thrown dust, a screech, mist, a soot ball, brine, claw crescents, acid, lightning, a fire handprint, a fire trail, a veil, a rot wave, counter bolts, a downdraft, a storm eye, closing fog, a wail, a peeled shadow and fel tendrils. Every cast is written in its own colours and regraded by the caster's element like the rest (rule 13). The borrowing table in `SculptedSpells.cs` stays as the fallback for any future move that has no cast yet. The casts they borrowed are shelved again (rule 18).

**Still owed.** Nico's review of all 72 in motion. The enemy side uses the same kits and has not been tuned against them.

## Cast spells · 19 December 2026

**Decision (Nico, 19 December).** "Lets now have you go through and identify which skills we can move to casts. No need for us to change the icons ... we can retire the spell effect but keep it for later", and on the list of 136: "Build all 136".

**First attempt, withdrawn.** All 136 were built the same day on eight shared builders (bolt, volley, nova, blast, voice, drain, mist, ray), each move taking colours, paints and small details from the words of its icon. Nico saw them and objected: copies between families, and flat. He was right on both counts (rule 17 records why). The 136 are registered under `shelf:flat:` and play for no move. **The 134 object casts they had replaced are back in play**, with their descriptions.

**What is live.** All 136 cast spells of the A list, built one by one. The first nine are described here; the other 127 are listed below. The Human Wizard's four are the approved standard ([SculptedHandCasts00.cs](../godot/scripts/SculptedHandCasts00.cs)):

| Move | Body | What it does |
|---|---|---|
| Spark | A crystal comet: five shards that lock into a head inside two turning rings | Thrown with three tails, sheds splinters that stand in the grass, bursts into a six-armed frost star |
| Nova | An ice seed, a double pyramid with a violet core | Lobbed into the enemy; six rows of ice spikes grow out of the floor from where it sinks, then crack and fall |
| Arcane Missiles | Three finned crystal darts with lit cores, on a rack of light | Leave one by one on curving courses and splinter; three more follow |
| Spellsteal | A spectral hand with a cuff, four two-jointed fingers and a thumb | Crosses to the foe, closes on a golden coil of its magic, pulls it out and carries it home |

The three object casts these replace (snowflake, crystal missiles, tome) are on the shelf, and the shared dart has no user. After a pass for depth (rule 17) Nico approved them as the standard for the rest.

The starter party's five followed to the same standard ([SculptedHandCasts01.cs](../godot/scripts/SculptedHandCasts01.cs)). Nico has not judged these yet.

| Move | Body | What it does |
|---|---|---|
| Murloc Tidecaller · Spark | A wobbling bubble inside two hoops with a silver fish turning in it | Lobbed, raining drops; pops, a crown of water stands up round the target and the fish flops away |
| Murloc Tidecaller · Mend | Two webbed fins cupped round one great dewdrop | The fins open, the drop parts into one for each ally, each lands on a head and runs down it in rings |
| Murloc Tidecaller · Tide Rush | A breaker in two swept wings with a nose of foam | Rears up behind the party, rolls through it and lifts each ally as it passes |
| Murloc Tidecaller · Salt Wash | A lumpy yellow sea sponge full of holes, in two halves that twist against each other (it replaced a pearl in a scallop on 20 December, because the Naga Siren's basic is a pearl too) | It swells and drips, is wrung like a cloth, and a jet of water goes to each ally; crusts of salt fall off them |
| Dire Wolf · Howl | A cratered moon, and two spirit wolves' heads with ears, eyes and jaws that open | The wolf howls three hoops of breath, the spirits throw their heads back and answer, moonlight puts a crescent over each ally |

Their five object casts (pufferfish bubble, glass float, waterwheel, salt crystals, fang cord) are on the shelf. **The breaker is the weakest of the five**: three shapes were tried (a row of swells read as a caterpillar, a comb of cones as a scaled back, a tall roll hid the party) and the fourth reads as a wave but as clay more than water.

**The other 127.** Nico: "Build all 127. You have the means. You know the criteria. Make it happen." Built in sixteen batches ([SculptedHandCasts02.cs](../godot/scripts/SculptedHandCasts02.cs) to `SculptedHandCasts17.cs`), each cast written for its move, filmed and corrected before the next batch. The object cast each one replaces is on the shelf (rule 18); their full descriptions are in [casts.txt](../content/war/casts.txt). Placing and timing helpers that decide nothing about a spell's look are in [SculptedHandKit.cs](../godot/scripts/SculptedHandKit.cs).

| Family | Move: body |
|---|---|
| Troll Magi | Blight: venom puffer |
| Riverpaw Gnoll | War Yip: flung haunches |
| Forest Bear | Deep Growl: golden breath and pawprints |
| Storm Harpy | Wind Theft: taloned foot; Gust: driven hail; Siren Shriek: storm lassos |
| Feral Worgen | Manhunter: stalking eyes; Howl: bursting tailcoat |
| Wind Spirit | Spark: shuttlecock; Mend: rising coils; Fair Wind: twin twisters; Clear Skies: parted clouds |
| Felhound Keeper | Hex: horned yoke; Blight: sickle claws in smoke; Soul Leech: leeching tongues |
| Dreadlord | Mind Thief: hand through a rift; Carrion Breath: flight of bats |
| Dragon Guardian | Spark: orb in three scales; Nova: frost crystal cluster |
| Naga Siren | Spark: storm pearl in coral; Surf Dance: notes on wavelets; Pearl Song: sea-glass chimes |
| Jungle Stalker | Night Prowl: shadow panther |
| Ogre Brute | Belly Laugh: bouncing hoops of laughter |
| Thorn Satyr | Hex: coiled ram horn; Spirit Tap: stoppered gourd |
| Sunscale Raptor | Gust: tail fan and wind crescents; Sun Spikes: burning glass |
| Scarlet Inquisitor | Hex: empty hood; Nova: morning star |
| Stone Basilisk | Hex: lidded eye; Stone Spit: mouthful of gravel |
| Carrion Kite | Gust: turning wing |
| Centaur Skirmisher | Barbed Rain: falling barbed arrows |
| Grove Dryad | Spark: firefly |
| Lost Banshee | Hex: brass snuffer; Echo Theft: stolen notes; Nova: ring of fleeing ghosts |
| Jungle Silverback | Chest Beat: clashing cymbals |
| Brine Hydra | Spark: water lance; Nova: brine globe; Caustic Spray: three streams of acid; Brine Spit: lobbed drops |
| Grave Ghoul | Howl: bagpipe of skin |
| Highland Wyvern | Gust: wing of pale light |
| Cliff Giant | Mountain Call: slate bullroarer |
| Cloud Serpent | Spark: lightning serpent; Gust: roll cloud; Arc Spines: storm pagoda |
| Forest Grell | Hex: leaping frog; Spore Pouch: puffball; Sap Feast: swelling mosquito |
| Stone Gargoyle | Howl: moonlit window |
| Glade Keeper | Spark: antlered spark; Mend: leaf bud; Forest Wind: stream of leaves |
| Sand Scarab | Sand Blast: sand bellows |
| Swarm Gladiator | Rally: laurel crowns |
| Hive Oracle | Hex: swarm of facets; Blight: omen tablets; Mind Tap: amber hourglass |
| Dune Scorpid | Hex: flung sting; Blight: barrel cactus |
| Plains Kodo | Herd Call: spirit herd |
| Thunder Lizard | Gust: opened frill; Volt Spines: spined sail |
| Alchemist Slime | Ooze Tap: bounding slimelet; Dissolve: melting portcullis |
| Hive Grub | Hex: gnawing ring |
| Grove Hippogryph | Spark: gold-tipped quill; Swift Flight: soaring wings |
| Cave Bat | Gust: wing clap |
| Cinder Imp | Spark: burning coal; Nova: popping chestnuts; Firecrackers: string of firecrackers; Flame Feed: swallowed fire-soul |
| Veil Dancer | Hex: winding silk |
| Plague Hound | Howl: fume column and cloud cap; Rot Breath: breath full of bones |
| Wandering Shade | Hex: hand with an eye; Essence Theft: thieving magpie |
| Restless Spirit | Spark: plaited orb; Mend: circling wisps; Spirit Walk: walking footprints |
| Plague Walker | Blight: rolling head; Septic Touch: unfolding bone arm |
| Hatchling | Spark: flame dragonet; Nova: fire balloon; Spark Spit: bouncing flames |
| Peak Drake | Spark: thrown thunderbolt; Thin Air: bell jar; Nova: burst snowball; Wing Buffet: ram of air |
| Flame Channeler | Spark: caged flame; Nova: struck match; Cinder Bolts: fan of burning knives |
| Tempest | Spark: storm top; Eye of Wind: cyclone seen from above; Gust: blown dandelion |
| Sapling | Spark: pea pod; Mend: sproutlings; Fresh Rain: watering can |
| Ancient Protector | Forest Cry: squirrels |
| Thorn Lasher | Hex: bursting blackberry |
| Bog Giant | Rot Spores: drifting spore jellies |
| Plainstrider | Gust: rolling plume wheel |
| Moon Owl | Spark: crescent and star; Moon Bath: falling white feathers |
| Laughing Hyena | Mockery: fool's cap; Howl: cackle and thrown spots |
| Jungle Tiger | Howl: roared stripes |
| Sea Serpent | Spark: foam horse; Gust: fin in a bow wave; Sea Spears: wedge of water spears |
| Flamewalker | Hex: lava eye amulet; Nova: magma dome; Sulfur Cloud: fumarole; Molten Touch: crucible in tongs |
| Alpine Wendigo | Snow Roar: snowflakes and fur ruffs |
| Berserker | Rally: thrown firebrands |
| Sun Priest | Spark: sun and pillar; Mend: suns carried in two hands; Sun Bath: sunflower |
| Farstrider | Split Shot: emptying quiver |
| Spellbinder | Spark: sentence of rune stones; Nova: split geode |
| Spellbreaker | Mana Burn: horseshoe lodestone |

**Weak ones, reworked.** Ten read poorly in my first frames and Nico asked for them to be fixed ("Fix the weak ones"). What changed: the Tidecaller's breaker is glass over a solid swell, with lace, glints and small broken foam, where it had been three opaque rolls; the Plague Hound's cloud is one cap of a single colour (`fume column and cloud cap`), where it had been a ring of heaps; the Highland Wyvern's wing is a `wing of pale light` half as big again as the wyvern's own, ahead of it, and its beat ends level with the ground (it had been ending under the grass); the Cliff Giant's horn stands out in front of the giant with a bell twice the size; the Banshee's ghosts are figures with a hood, shoulders, arms and three rags, not cones; the Moon Owl's feathers have a smooth vane of fourteen blades; and the crescent, antlered spark, eye-bolas and trident are about half as big again. Nico has judged none of the 127, reworked or not.

**Subjects named twice, resolved (20 December).** Rule 7 asks for no subject type twice. When the 127 were done about twenty-five of them shared a noun with an object cast still in play, and Nico asked for that to be put right ("Resolve duplicates"). A search of every subject in play, word by word, found ten more of the same kind, so thirty-five casts were given a new subject and built again to the standard of rule 17, in [SculptedHandCasts18.cs](../godot/scripts/SculptedHandCasts18.cs) to `SculptedHandCasts23.cs`. In every pair the newcomer gave way: the object cast was there first and is often the family's signature. What each became:

| Was | Clashed with | Is now |
|---|---|---|
| Thorn Lasher's thorn whip | its own barbed vine whip, the Thorn Satyr's reed whip | bursting blackberry |
| Sea Serpent's water trident | the Reef Myrmidon's two tridents | foam horse |
| Forest Grell's eye-bolas | the Riverpaw Gnoll's bolas | leaping frog |
| Forest Grell's flytrap on a vine | the Thorn Lasher's flytrap | swelling mosquito |
| Lost Banshee's wailing mask | the Troll Magi's mask, the Moon Owl's owl mask | brass snuffer |
| Wind Spirit's pinwheel star | the Flame Channeler's pinwheel | shuttlecock |
| Sapling's whirling seed | the Grove Dryad's winged seed | pea pod |
| Thorn Satyr's drinking horn | its own ram horn and the blown horns | stoppered gourd |
| Cliff Giant's long horn | five blown horns on stands | slate bullroarer |
| Naga Siren's conch horn | the Tidecaller's conch | sea-glass chimes |
| Hive Oracle's spindle and thread | the Crypt Weaver's silk spindle | amber hourglass |
| Hive Oracle's hanging hive | the Hive Wasp's hive | omen tablets |
| Spellbreaker's open gauntlet | the Human Warrior's and the Briar Champion's gauntlets | horseshoe lodestone |
| Laughing Hyena's hypnotic wheel | the Hive Oracle's trance wheel | fool's cap |
| Wandering Shade's moth in cupped hands | the Glade Keeper's moth, the Banshee's hands, its own hand with an eye | thieving magpie |
| Flamewalker's burning handprint | the Cinder Imp's fire handprint | crucible in tongs |
| Sand Scarab's sand drill | the Clockwork Walker's auger drill | sand bellows |
| Alchemist Slime's melting helm | the Dreadlord's and the Risen Watchman's helms | melting portcullis |
| Sun Priest's overflowing chalice | a named boss's chalice | sunflower |
| Grave Ghoul's ribcage of breath | the Bone Guard's ribcage | bagpipe of skin |
| Feral Worgen's eclipse | the Hive Sentinel's eclipse orb, the Sun Priest's eclipsed sun | bursting tailcoat |
| Jungle Silverback's pounding fists | its own pounding forearms | clashing cymbals |
| Ancient Protector's bark staves | its own bark-slab stockade | squirrels |
| Dune Scorpid's scorpion in a cloud | its own scorpion | barrel cactus |
| Sunscale Raptor's sun disc and spikes | the Sun Priest's sun disc | burning glass |
| Flame Channeler's rocket | the Clockwork Walker's rocket rack | struck match |
| Troll Magi's bubbling skull | the Plague Walker's skull | venom puffer |
| Riverpaw Gnoll's snapping jaws | the shared jaws the Dire Wolf bites with | flung haunches |
| Storm Harpy's cages of sound | the Wandering Shade's cage | storm lassos |
| Storm Harpy's great feather | its own feather fan | driven hail |
| Murloc Tidecaller's pearl in spray | the Naga Siren's storm pearl | sea sponge |
| Cinder Imp's obsidian urchin | the Deep Snapper's sea urchin | popping chestnuts |
| Hatchling's hatching egg | its own speckled egg | fire balloon |
| Farstrider's drawn bow | the Jungle Stalker's bow | emptying quiver |
| Cloud Serpent's forked storm cloud | its own roll cloud | storm pagoda |

Three of these changed twice on the way. The Cliff Giant was first to have a row of ringing stones, which would have hung and been struck exactly as the Naga's chimes are; the Cloud Serpent was given a storm kite and filmed before the word search showed that its own Snare is a net carried by kites; and the Ancient Protector's squirrels carried acorns until the same search showed its signature is acorns, so they carry walnuts. The Dragon Guardian's "crystal heart" was renamed `frost crystal cluster`, which is what it shows; it was never a heart, and only its name clashed with the Wyvern's obsidian heart. The thirty-five casts that gave way are kept on the shelf under `shelf:hand:` with what they showed (rule 18).

**What still recurs.** Thirty-five rebuilds do not make 704 subjects all different, and three kinds of repeat remain, counted by `python tools/cast_catalogue.py --twins`. *Motifs*: a body part or a thing in the sky that several families use in different builds, among the new casts and the old alike (eyes in eight subjects, hands in seven, wings in seven, claws in nine, horns in eleven with five of them blown horns on stands, fangs in eight, quills in eight, eggs in six, coils in six, suns in five with four of them the Sun Priest's, stars in four, orbs in four, feathers in four, lances in four, arrows in four). *Themes kept on purpose*: the Dreadlord's flight of bats beside the shared bat the Cave Bat drains with; the Tidecaller's fish in a bubble beside its great flying fish; the Moon Owl's falling feathers beside its feather mobile; the Thorn Satyr's ram horn. *Pairs among the older object casts*, which this pass did not touch: the Thorn Lasher's and the Thorn Satyr's whips, the Reef Myrmidon's two tridents, the two eclipses, the two branding irons. Whether the motifs are to be thinned is Nico's call; none of the thirty-five has been judged by him.

**Still owed.** Nico's review of the 127. The 68 B-list moves. Enemy casters, 2x and 3x, and five-unit lines have not been filmed for any of the 136, and frame time with these casts has not been measured: several carry 80 or more parts.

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

1. **Ground.** Anything that rises from the ground or sinks back into it has a ground of its own. It opens before the subject arrives, reaches past the subject's footprint and outlasts it, so the subject has somewhere to come from and go back to. Earth breaks into glowing cracks over a hot stain. Water is a dark pool with a slow whirl and ripples. Use `Ground` in [SculptedSpells.cs](../godot/scripts/SculptedSpells.cs) and let the stage run about 0.3 seconds after the subject is gone. Nico, 19 December: the rock pile has it and the clam, conch and volcano lacked it, and it "really makes a huge difference in quality". Nico, 23 December, on 128 rebuilt casts: they were popping "out of the ground without a ground magical effect. this is part of the rules." The opening gives its light to the body: brightest as the subject rises, dimmer than the subject while it stands, awake again to take it back. A ground that stays bright swamps the object. Its floor and rim belong to the subject, so a grave, a pool and a hot crack each look like themselves. Debris thrown from a hit and things that never touch the turf need none. Measure it: [EnchantedProbe.cs](../godot/scripts/EnchantedProbe.cs) with `--probe-ground` logs where and when each body meets the turf and where the ground is open. See [the ground](VERIFICATION.md#magical-material-and-ground-for-the-leads-128).
2. **Impact.** Every landed hit shakes the camera, scaled by skill slot, critical hits and boss casters, and a critical hit or a signature holds the fight for a few hundredths of a second. The battle loop does this for every skill. A sculpted cast adds its own rumbles for what happens before the hit, such as a rise, a roll or an eruption, with `Quake`. The declared weight covers the first hit, so a move with later blows may add a small `Quake` on each. Heals and misses stay still. Players can turn it off in the camp preferences.
3. **Weight matches the caster.** A named boss's signature must be the largest thing in its fight. Give it more turn time, a bigger subject and an aftermath that covers the party. Nico found the first volcano "a bit weak for an icon".
4. **Subject.** One subject that can be named in one noun, built from solid parts, with light as the last layer and its own colour. Write it once in the natural colours of the subject. The caster's element then regrades every colour (rule 13).
5. **Beats.** Arrive, stand formed for a held beat, perform one decisive action, leave an aftermath, fade. Declare them with `Beats` so every battle speed keeps the hold and the action.
6. **Assembly and motion.** Stagger construction by 20 to 50 ms per piece. Prefer joints that move, such as jaws, knuckles and lids, to more particles.
7. **Variety.** No floating weapons for new pieces and no subject type twice. Class and theme colour matter.
8. **Weight.** Each cast declares how hard its hit shakes the view, from 0 for a heal to about 0.3 for the heaviest landing, in its table entry. A light roll of dice must not shake like a falling rock. The battle loop scales that weight by the share of health the hit removes, by critical hits, kills and boss casters, and a heavier shake lasts longer. Nico, 19 December: shake should vary with the visual impact of the spell.
9. **Attacks move.** A fight where everyone stands and casts feels passive. Most attacks on a foe leave their place in one of four ways: **strike** (run, stalk, leap or charge in, land the blow, run home), **middle** (go part of the way, cast from there, go home), **air** (a flyer lifts off, attacks downward and glides back, or dives through the foe) and **between** (through the ground or through a door of light, each with its own opening under rule 1). Every melee basic is a strike. Every dragon and wyvern uses the air. Stay home only for a rifle, a long bolt, a subject that stands beside its caster, or a passive that answers someone else. Support casts may stay. Count the moving share for every family and say it. Design each way for its body: speed, distance, side, height and weight. The blow lands on the cast's own contact, and only the trip home is hurried at 3×. A caster that stands where its own subject arrives is hidden, so give it a side. A long body backs home facing the foe. A mouth in the air needs the breath to form at that height. The code is [CasterRoads.cs](../godot/scripts/CasterRoads.cs). Nico, 19 December: keep the fight from turning into casts only. Nico, 23 December: "We seem to have very little skills/spells that we go up and attack. Feels very passive".
10. **States.** Stun, freeze and sleep are shown on the unit for as long as they last and only when they landed: the model darkens and slows and a spiral turns around the crown of its head, gold for stun, pale blue for freeze, violet for sleep. A cast never draws its own stun stars. Nico, 19 December: the stun was not visible.
11. **Review.** Film a frame burst with `./tools/verify-war.ps1 -Tours sculpt` or one case with `--tour sculpt --case N`, tune from the frames, then film normal and half speed for Nico. Mark a spell reviewed only after he has seen it.
12. **Placement.** A subject stands on open floor and inside the frame. The space behind the caster's own party is off the bottom-left of the view and the space around the party fills the near half of it, so stand a caster-side subject upstage of the caster or between the lines, and keep a subject near the party below about four units tall. Pick the spot with a clear-floor search such as `K9Open` and never by a fixed offset from a unit. Pale stone, bone, snow and feathers are tinted to about 0.6 or below, because the lit shader lifts them to white.
13. **Element.** A cast takes its colours from the element of its caster, as a palette and never as one hue. Every colour of every piece passes through `ElementTones` when its stage is built: lights and lit parts have separate ramps, dark and bright parts lean to different ends of the element, and stone, bone and smoke keep little colour so they stay the contrast. A subject written in one colour still comes out in two tones at most, so give a new subject at least three colours of its own that sit apart on the wheel. Set `Natural` on a piece only when its colour is its identity. Named bosses are not regraded. Check a new piece with `--tour sculpt --key K --element 0..4`. Nico, 19 December: casts should be "color palleted in each elements direction" without being "just purple", and one-tone casts look flat. This applies to every route a colour can take, including materials, ground and shader files. **The [colour check](SPELL-COLOUR.md#stage-1-the-check) tests this in every element that uses a spell and blocks the spell until all are right. It failed 1,827 of 2,280 spell and element pairs on 24 December and [fails none since the repair](SPELL-COLOUR.md#stages-2-and-3-the-repair).** Every spell shader ends with the colour step in `worn.gdshaderinc`, and a new one must too. The second colour is an accent and never leads: gold in Fire, sea foam in Water, pollen yellow in Wind, sky or deep amber in Light, fel green in Dark. A spell led by it reads as another element, and the check does not see that, so compare it with the neighbouring element. Judge the colour over grass and over the red path as well as on black, because light and thin smoke take on the ground behind them.
14. **Fit.** A subject stays inside the frame. The enemy stands near the top of the view: about three units above its feet is the top edge, and its name plate covers what is 1.9 to 2.4 units up. Build what goes over an enemy under three units, or beside it. As a net under this, `FitToFrame` shrinks a stage whose solid parts would pass the top edge, about the floor under it and to no less than six tenths. It reads rest poses and paths, not hinges or scripted poses, and a part that only passes through the sky on its way in still counts, so let tall parts grow in place.
15. **Basics read.** A basic is the move a player sees most. Its prop must read at a glance beside the target: at least half a unit across, a colour that stands off grass, and on the camera's side of the unit or beside it, never behind its name plate. A run-in family basic is enlarged by 1.45 about its own place on the floor. Review frames on 19 December showed the first 100 as specks.
16. **Numbers stay numbers.** A part's place and turn must be finite on every frame and for every layout. A streak between two points gets its angle from an arcsine, which is not a number when rounding puts the ratio a hair past one, as for a streak that points straight up; `Streak` now clamps it and gives a streak with no length a direction. A scripted pose that divides by a distance must allow for that distance being zero. The first full regression of the family moves failed on this with three renderer errors and no crash.

17. **A cast spell is still modelled, and still its own.** A move may be thrown, breathed, shouted or reached out with, so that nothing stands on the floor; rule 1 then asks for no ground. Every other rule holds, rule 4 and rule 7 above all: **one body per move, built from solid parts, with light as the last layer.** The first attempt broke both. To build 136 in a sitting it ran every move of a kind through one shared builder and drew it with camera-facing light cards and streaks, so two bolts were one cast in two colours, and all of them were flat. Nico, 19 December: "many of the spells are copy between families. How does that actually follow our uniqueness rule and fidelity prompt? (they are very flat)". They were withdrawn the same day. What a cast spell needs: a solid body whose parts assemble at the caster (shards that lock, a hand with jointed fingers, a finned dart); a tail or wake in layers; things it sheds on the way that land and stay; light on the floor under it; a hit that breaks into pieces and leaves a mark; and a size that reads beside a unit, about half a unit for the body at least. No shared builder decides what a move looks like: helpers may place and time, the parts are written for the move. **Depth.** Nico judged the first hand-built four "close" but wanting depth: "think about frostbolt in the world, and how this isn't there". Four things closed the gap and are now required of every cast spell, each one call: a real lamp that rides the missile and lights the grass and the units (`HcLamp`); a wake with volume that hangs after the missile has passed, a lit cloud inside a darker one (`HcWake`); particles left in the air behind it (`Sparks` on the core); and a hit the world sees, a lamp that flares and real debris (`HcBurst`); with a charge at the caster first, a rune on the floor, motes winding to the hand and a lamp coming up (`HcCharge`). Keep the wake drawn as smoke over a soft glow: added light in a row burns out to white. He approved the result on 19 December: "Much better. That's the standard." Model: the Human Wizard's four in [SculptedHandCasts00.cs](../godot/scripts/SculptedHandCasts00.cs). Which moves could become casts is listed in [CAST-CANDIDATES.md](CAST-CANDIDATES.md).
18. **A cast that loses its last user is shelved, not deleted.** Its code stays in the scripts and stays compiled. `python tools/cast_catalogue.py` writes a SQLite catalogue to `_work/atlas/casts.sqlite` with one row a cast: key, subject, family, slot, rule, file, method, line, weight, staging, status (in use, borrowed or shelved), users, and what it shows, and a second table of which cast every member's every move plays. A cast retired by hand keeps its registration with `shelf:` before its key (`shelf:hand:` for a hand-built cast spell that gave its move to another, `shelf:flat:` for the withdrawn shared-builder ones, so that two retired casts of one move never share a key), and what it showed is kept in [shelf.txt](../content/war/shelf.txt). `--twins` lists every word that two subjects in play share (rule 23). The database is a local index rebuilt from the code and is not checked in. Nico, 19 December: "dont throw away spells we stop using ... some kind of sqlite table that says what we have, where (the actual spell code), and keep it for use later".
19. **Seen from the side, and never a string of equals.** The camera stands to one side of the line between the two parties, raised (I first wrote that it stands behind the party; the frames of batch 02 showed otherwise). A face, an eye or a flat disc that must be seen is built toward the camera or half toward it, with `HcCam`, and not toward the enemy, where it is edge-on. Anything that travels from the party toward the enemy shows the viewer its side and its top, so what names it goes there: a wave's foam on its crest, not on its face. A row of equal parts reads as a creature and not as the thing meant (a caterpillar, a scaled back, a string of beads): vary size, spacing and height, or make it one long body.
20. **Growing a part does not set its end.** A part's `Duration` drives its growth, its untimed path, its travel and its swing together. `Sprout` followed by `SpUntil` therefore stretches the growing over the part's whole life, and `Sprout` after `SpUntil` ends the part when the growing ends: the Wizard's missiles lost their noses, tails and fins that way and nobody saw it until batch 03 showed tongues that never thickened. Use `HcGrow` (start, time to grow, end) or `HcSprout` on a part whose end is already set. The same goes for a carrier: an `Animate` that sets a part's basis must put its scale back.
21. **A cast that hangs over the party or the enemy is small.** What hangs in the air above a line of units is nearer the camera than they are and covers them and their plates. A ring of cloud three units across filled the frame. Keep such a body under two units across unless it is a boss's.
22. **One cloud is one colour, and a stroke ends where it can be seen.** Heaps of a second colour laid on a base read as things on a dish; give a mass one colour and let only its underside be dark. And follow a moving part to the end of its stroke: a wing that beats down past level is under the grass for every frame after the beat, which is when the frames are taken.
23. **Name the subject against the catalogue before building it.** Thirty-five hand-built casts had to be built twice because their subject was chosen from the family's theme alone and another cast in play already had it. Before a subject is settled, run `python tools/cast_catalogue.py --twins` or search [casts.txt](../content/war/casts.txt) for its noun, and read the family's own other casts and its signature first: two of one thing on one unit is the worst case, because both are seen in one fight. A material or an adjective in common is not a clash (obsidian, storm, silk); the thing named is. Compare the motion too: a row of stones hung from a beam and struck in turn is the chimes again, whatever it is called. When two do clash, the newcomer gives way and goes on the shelf.
24. **A glow makes a part light, and a held thing stands clear of its holder.** A part given a glow value is drawn as added light, and where such parts overlap they burn out to white: a horse built of glowing water was a white blob until its body was made solid and only its foam left to glow. Build bodies without a glow and keep it for flame, sparks and the last layer. And a thing held at the caster's hand is hidden by a tall caster and by its name plate: stand it half a unit further toward the enemy than the hand, and keep what is done over a foe below its plate or on the camera's side of its chest. Two discs that face each other show the camera their edges; turn the line between them half toward it (rule 19).

25. **Sound follows the action.** Author the buildup and impact separately for each move. Fit the buildup to the actual contact time, including cinematic timing, and trigger the impact from the same event as health loss. When accelerating, shorten the spacing of layers before shifting pitch. Listen to the same move in isolation and in the fight. Check that footsteps, UI cues and repeated variants remain distinct from attack transients. Use Worldsplitter as the [depth reference](VERIFICATION.md#live-battle-sound). Listen for the gesture that sets the object in motion, the contact itself and what the contact changes. Give the pieces room to answer one another. Compare a physical hit, a spell and a recovery in sequence on both stereo and folded mono. A follow-through must not suggest a damage event the animation and combat log lack.
26. **Match the sound to the visible material.** Review the cast at normal speed before writing prompts. Spark carries water, the wolf puts paws on earth and Life Current reveals a golden figure above the pool. Give separate moving parts their own editable takes. Trim silence before impacts and keep secondary strikes aligned with the visible follow-up. Compare revisions against the same animation and include the fall in the review.
27. **Follow the object through the whole cast.** Use the same cast key as the animation. Two moves with the same name can show different objects. Listen for the action that delivers the hit, too. The ship in Broadside fires a cannon volley, so waves and breaking timbers alone miss its main action. Check the number and spacing of impacts at battle speed. Track shared recordings separately from dedicated takes and keep a listening review distinct from an automated sound check.

28. **Check the actual member.** For every reused spell, check the equipped member's target, hit count, buff or damage, and awakening in both forms. Compare the displayed effect with a combat log. A shared animation can hide differences in the underlying move. Use [MemberBalanceTests](../tests/Game.Core.Tests/MemberBalanceTests.cs) for numeric checks and record the visual review separately.

29. **Interrupted actions.** A wind-up or revival channel has a start, a pending state and either a release or a cancellation. Keep the subject tied to its caster and intended target. On cancellation clear the pending indicator and stop the buildup, with a short release of tension and no impact flash, damage number or victory sound. Test the same shot completed, interrupted and with its target gone. Never queue impact feedback solely from elapsed animation time.
30. **Attached effects.** Track the source and bearer separately. A spear stays on its host until recall or removal. A charge has visibly different endings for defusal, cleanse and detonation. Show one payoff per spent effect, even in a multi-hit action. Check replacement, missing owners and simultaneous breaks. The sound must end with the same outcome as the impact, and so must the icon on the fight display. The spell never draws that icon itself (rule 60).
31. **Plan the mix before sculpting.** Lay out each family and its neighbors together. Include substantial direct spellcraft (breath, distortion, directed currents, material transformations), physical actions, conjured objects and hybrids where magic changes what the subject can do. Do not fill a family with five rising props or five colored missiles. Name the source, path, moment of contact and residue. Test the silhouette without bloom and the motion without color. Check the player's local 1.12 spell kits for a fitting launch, trail, contact or recovery. Keep a native component only where its scale, timing, target and school serve the action. Record its provenance and keep client media local.
32. **Compare what actually moves.** Compare the source, travelling silhouette, contact and recovery against the nearest sibling and the closest other family. A changed palette, part count or arrangement code is insufficient. Exclude the caster pose and labels when judging near matches. For a collision, change the action itself. A fork that jumps between foes and a current travelling underfoot must be legible even in grayscale. Keep displaced work on the shelf and flag any shared focus recording for the [sound pass](../tools/sound/README.md#spellcraft-sound-pass).
33. **Test weight against the casting body.** A large caster can hide its own action and make a human-sized weapon read as a fleck. Check the actual rig, hand height, planted reach and target space at normal battle zoom before judging the effect. Watch the windup, contact and recovery with audio off. For a giant, look for visible resistance in the swing, displaced material at contact and time to pull free. A rare signature should change the scene in a way the basic cannot, while keeping the victim and the number of targets clear. Leave conditional effects out until their trigger fires. See [the Sea Giant review](VERIFICATION.md#spellcraft-visual-review).
34. **Give the signature room.** Storyboard the change in the battlefield and what only this caster can do. If a bigger weapon and a brighter splash still leave the viewer watching a tiny corner, rethink the shot. Keep the caster in the windup, follow the action to the correct victim and leave a beat to see the result. Check the top of the subject, the screen edge, any foreground ally and the return to the battle camera. Watch the same effect at speed with a steady camera. Preserve a quick basic and save the full reveal for the signature. See [Balmar's close view](../godot/scripts/SculptedUndertow.cs).
35. **Follow each recipient through the whole spell.** Write down who receives which effect at contact and who has to wait. Test mixed outcomes together. A cleanse can leave a closed bud for later while a neighbor gets an immediate bloom. A slow can bind the ankles while a second enemy freezes. Time a moving assembly and each attached piece from their actual start. Watch the outermost and last parts as carefully as the first. Check again at speed for a missing arc, clipped recovery or a reward arriving before its condition. See the [signature plans](../tools/roster-map/design/visuals/signature-direction.md) and [review evidence](VERIFICATION.md#spellcraft-visual-review).

36. **Show what makes a conjured object and what takes it away.** Watch the first and last solid frame, then the frames on either side at battle zoom. Follow the same magic into, around and out of the material. An orb can gather at a hand, fly, draw in plates, carry them through the hit and consume them in a visible burst. A gate can open first and swallow its structure before the floor heals. Choose a cause that belongs to the spell. A size tween or fade in empty air fails even if the strike looks good. Compare Gallows Step and the withdrawn wrist draft of Last Appeal in the [five-star review](../tools/roster-map/design/visuals/five-star-review.md).
37. **Verify before showing a spell.** Use the [ten checks](../tools/roster-map/design/visuals/criteria.psv) as the test procedure. Write a pass condition for each step before construction. Inspect the films and listen. Record what happened at each step. A failed step requires a repair and a new review. Follow [the handoff procedure](../tools/roster-map/design/visuals/README.md#before-showing-a-spell) before sending any cast for player review. Rule 11 still governs player acceptance.
38. **Check the edge of the light.** During Formation and Exit inspect the brightest frames against dark grass at normal scale and on a crop. A bright rectangle or a stencilled dot pattern around magic fails. Use radial falloff such as `Surface.Spark` or `Surface.Starburst` on a camera-facing glow. The wrapping texture `Surface.Plasma` belongs on a volume. Trace the silhouette beneath the light as well. The flash must leave the contact and any status visible. See the [Laughing Hyena studies](../godot/scripts/SculptedCackle.cs).
39. **Check the grip on the fastest frames.** Watch the reach, strike and first step back frame by frame at 3×. A tool still held must follow the live hand through changes of pose and direction. Use the actual weapon socket when available. Sampling a hand position once per frame left the Cave Trogg holding empty air for two frames. Trace thrown tools from the last held frame through release and catch. See [Rock Club and Pry Bar](../godot/scripts/SculptedQuarry.cs) and the [failed and repeated checks](../tools/roster-map/design/visuals/cast-checks.psv).
40. **Time the last piece on its own stage.** A cast can have several stages, including one on a moving hand. The renderer does not infer a stage's lifetime from the last pose, size key, path point or scripted callback. Set `Lasts` on that stage through its last visible motion and allow the receiving effect to outlive it. Scrub both sides of the last solid frame, even when the rest of the spell continues. See the [Summit Blow](../godot/scripts/SculptedAlpine.cs) travel check in the [review log](../tools/roster-map/design/visuals/cast-checks.psv).
41. **Check both ends of an aimed weapon on the rendered frame.** A handle can stay in the fist while the animated wrist sends the point above the victim. Check the approach for an early touch, then inspect the point and the grip together through every impact, recoil and withdrawal at each speed. Resolve aim when the hand transform changes, including changes after the ordinary update. Leave a visible gap until the thrust. Test every branch of a forked weapon against its actual recipient. See [Spear Line and Pike Thrust](../godot/scripts/SculptedPhalanx.cs) and the [failed contact checks](../tools/roster-map/design/visuals/cast-checks.psv).
42. **Verify the rig before attaching a prop.** Check the available attachments and the animated hand on every model used by the family. If the ordinary weapon socket is absent, locate the actual striking joint or redesign the action. An actor origin can make a hand effect appear to come from the belly. Fail the preview if a required grip is missing. Check the fist at full extension in a close crop and in the complete frame. See the [Earth Warden](../godot/scripts/SculptedMantle.cs) and [Sunder and Stone Hammer failures](../tools/roster-map/design/visuals/cast-checks.psv).
43. **Count bodies before judging a cast.** At the opening hold, maximum reach and final idle, check a close crop from front and rear. A single actor can contain two independently animated bodies. Look for a second head, stray wrists or an idle torso inside a swinging one. Check the bones driving each mesh, retain the complete silhouette that owns the working attachments and verify all display variants. See the [Earth Warden body selection](../godot/scripts/EarthWardenBody.cs). Check the opposite failure too. In a bright arena, verify the torso, hands and feet remain legible at battle zoom before the first effect fires. Identical bones and meshes can hide a missing base texture. Compare the [Wandering Shade films](VERIFICATION.md#wandering-shade) and inspect texture opacity when only a floating accessory survives.
44. **Let the player count the consequences.** Compare a full hit with one fewer target and with a resisted effect where applicable. Keep each recipient's reaction visible at contact. When a reward is per hit, match every return to a visible origin and a distinct sound. Lower or part the effect as it breaks and listen for quieter rewards under its tail at all speeds. See the [Cave Flood crest and shield lock corrections](VERIFICATION.md#tunnel-worm).
45. **Check the edges of every light.** Look for the outline of a rectangle when the core moves off center, turns or fades. A scrolling texture on a solid can expose all four corners on a flat glow. Keep the light's own falloff, and target surface overrides by geometry as well as name. Compare the first [Restless Spirit](VERIFICATION.md#restless-spirit) key, heart and flame with their revised frames. Check again in grayscale.
46. **Check for false contacts at battle zoom.** Follow the moving tip and its tail past every uninvolved body. A projectile can clear a guard in world space and still appear to hit them on screen. Check the line to the actual victim in grayscale and at every speed. Leave space under timers and raised props so players can see who reacts. Compare [Early Hatch and the first Brood Burst](VERIFICATION.md#crypt-weaver).
47. **Watch the inactive passive.** When the trigger is absent, suppress the cast before its first visual, audio or reaction. Check the idle control at every speed against normal body motion. A silent log alone missed the visible thorn and defense gain in the first [Blood Price](VERIFICATION.md#briar-champion) film. Keep conditional bonuses separate. A shield with no attacker still needs to appear.
48. **Keep the hit fixed when framing a cast.** Check both outside targets after fitting a tall subject into the camera. Scaling a whole formation about its middle can put the outer blows on empty ground. Keep the contacts in world space and adjust the shape or approach above them. For engraved props, check the actual depth at full extension so the front face never swallows its lettering or seal. See [Spear Rain and the split tablet](VERIFICATION.md#winged-battleguard).
49. **Check that an awakening can actually trigger.** Trace the stated prerequisite to a specific action in the member's own kit or to an explicit outside event. If it belongs to a sibling, resolve the design mismatch before staging a reward. Test the awakened cast with the prerequisite absent as well as present. Count the rewards on area casts. [Sefu](../tools/roster-map/design/books/awaken.psv) earns one defense increase for landing any blind in Scatter Sand. Djet owns the bar theft.
50. **Trace each reward to its own recipient.** A party effect and a refund on the same action may have different recipients. Check the exact assignment in [Battle](../src/Game.Core/War/Battle.cs) against the [formula](../src/Game.Core/War/Techniques.cs) before drawing bars or writing the sound cue. For Rally, Howl and Embolden the caller alone gets the 35% setup refund. A separate group increase from awakening is additional. Check the other two allies for an unwanted gauge as carefully as the caster for the right amount. See the [Rally correction](VERIFICATION.md#human-warrior).
51. **Check the last moving joint at full extension.** Pause once during travel and once immediately after it stops. A rider's local position already subtracts the parent origin. Verify the first, middle and last pieces against their own joints when the animation hands back to the ordinary pose. A correct start and finish can hide a row of pieces bunching at one end in between. Follow a solid object through its release at half speed. Show the force breaking it, returning it to its source or burning it away at full size. See [White Sentinel and Moon Rush](VERIFICATION.md#dire-wolf).
52. **Trace the path past bystanders.** Check the whole silhouette, trail and sound pan in the battle camera on both the outward and return trips. Pause where each passes closest to a body that receives nothing. If the shot looks like it clips a bystander, curve it clear or reduce the spread even when the simulation hits the right target. Swap the selected enemy for a second test of a targeted effect within an area hit. See [Donor, Echo Map and After Sound](VERIFICATION.md#cave-bat).
53. **Keep an armed humanoid armed between actions.** Start the film before the cast and follow the return to idle. Keep the equipped weapon for casting with the free hand. When a special grip needs the same hand, visibly exchange the weapon at its socket and restore it as the prop leaves. Check interrupted cleanup, a second cast and the fastest turn. Inspect the whole fighter at battle scale as well as the hand crop. The Bandit lost his sword for the whole film because the preview freed a hand once at setup. See the [first Bandit checks](../tools/roster-map/design/visuals/cast-checks.psv).
54. **Follow one fighter through an outcome.** For revival, put two members of one family in the party. Choose the fallen ally by fighter ID and check that the body on the ground, the spell target and the fighter who gets back up are the same individual. Check the pose before contact, the impact and the restored health and turn bar over that body. See [Pearl Diver](VERIFICATION.md#murloc-tidecaller).
55. **Check both endpoints after framing.** A high arc can trigger automatic scaling around the average position of all the pieces, shifting the impact away from the selected body. Pause at launch, the closest pass to each bystander, contact and the return. If the carrier moves off target, anchor it to the actual recipient and reshape its route within the available space. Check every child, the wake and the cargo together. See [Wind Theft](VERIFICATION.md#storm-harpy).

56. **Read the target column before drafting the action.** The effect text can omit the scope and a replacement can change it. Herd Rush replaces a single-target move and hits all foes. Compare the intended recipients with the capture log and watch every fighter respond. A successful blow and a failed provoke can happen together. Check a split outcome as well as both extremes. The [preview check](../tools/roster-map/design/visuals/verify_cast.py) rejects a normal all-foes film with only one recipient.

57. **Check particle borders after the flash.** Freeze the release against grass, a shadow and the recipient. Look beyond the bright center for a rectangular edge as the light falls away. A fully opaque light map with black corners needs its additive blend. Preserve real alpha on cutouts and animated sheets. Check the same emitter on other spells and at accelerated rates. Look where the light meets the turf too. A sheet that faces the camera is cut in a straight line where it goes into the ground, and a bright flame or thick cloud shows it. Thin its foot out with `Feather` in [HallowedFeather.cs](../godot/scripts/HallowedFeather.cs). `--plain-feather` films it without. See [Sanctuary and the original light maps](VERIFICATION.md#scarlet-inquisitor).

58. **The object itself is magical.** Magic belongs in the body of the subject as well as around it. A solid conjured thing that could be a balloon, a toy or a stage prop fails, however well it is modelled and moved. Give the material its own evidence of the spell: power that travels through veins, grain or cracks, an inner light seen through thin places, a surface that changes as the spell gathers and spends itself, edges that are still being made or unmade. Break up smooth, evenly shiny rounds with structure at more than one scale. Keep the body solid (rule 24) and let its light move with a purpose, toward the contact and out to each recipient. Test it on a still from the held beat with every surrounding glow, ring and spark hidden: the object alone must look enchanted. Nico, 22 December, on the first Glade Keeper casts: "THese looks like balloon props" and "the objects themselves must be magical in feel".
59. **Energy takes the hardness off an edge, sometimes.** A conjured body may shade into the energy around it, so it looks made of the spell instead of cut out and pasted on the grass. Choose one of three for each body. **Crisp:** steel, worked stone, a tool or a number the eye has to count. **Edged:** wisps of its own element leave the outline and the turning edge burns off into them. Flame climbs, frost sinks, static jumps, motes break away. **Soft:** cloud, water, flame and spirit have no surface at all, thick in the middle and gone at the rim. Keep something crisp in most casts, because softness only reads beside it. The edge belongs to the subject, never the same glow on everything, and it lives and fades with the body. Keep the material under it dark and sparse. Lit lines over the whole form make every object look the same. Look for a double outline on smooth round bodies and for a fringe that hides the silhouette at battle scale. The code is [HallowedWork.cs](../godot/scripts/HallowedWork.cs), and `--crisp-edges` films a cast without it. Compare the two films: an edge that cannot be seen at battle scale is not there. Name a solid part, because light has no outline to hang it on, and pale wisps drawn as added light vanish in daylight. Nico, 23 December: "emphasize magical aura/engergy blending hard edges of objects (sometimes!, not lawyas) so that things feel fully magical".
60. **The fight display reports, the spell performs.** A spell never draws a status symbol, turn dots, or a health, shield or turn bar over a fighter. The [fight display](../godot/scripts/WarFight.cs) already shows small icons with the turns left above each health bar, which is what players of Summoners War and Raid expect, so a second set in the spell adds clutter and no information. Say it with the action. A shield is a body around the ally. Stolen strength leaves one fighter as light and sinks into another. A cleansed harm is pulled out of the body and falls apart. If a resisted and a landed cast then look the same, give the resist its own action or leave the difference to the icons, and write down which. Marks that belong to the subject stay: pips on a die, writing on a scroll, numbers on a clock, a rune ring in the ground. Nico, 23 December: "the status symbol per toon is already in our game no? so what does this gain?"

**Review of the slice (Nico, 19 December).** Favourites, as the standard to match: Arugal's moon and its blast, the Flamewaker's rock pile ("absolutely stunning", his top pick for quality and theme), and the two casts in Garr's fight. Lucifron's clam fits its theme. The clam, the conch and the volcano needed ground, which they now have, as do the chalice and the wolf. Sulfuras was rebuilt larger with a longer turn of 3.4 seconds: the hammer's brand, a rising cone, an eruption, a molten flood under the party and a bomb for each foe. He had not yet seen these changes when this was written.

### Coverage of the full rework · 19 December

Nico asked for every skill of every family and element to be rebuilt. A member's kit is one family basic, one second skill and one signature, and its element selects which second skill and signature it has. The first version of this rework shared one cast by rule across families, and only the family-original signatures were unique. Nico rejected that the same day. [SPELL-DESIGN.md](SPELL-DESIGN.md) now gives every named move its own cast and all of them are built: the registry holds 644 casts, which are the 100 family signatures, 504 family moves and the 40 older shared casts, of which 20 are still used by the family each was handed to, 4 are named bosses' and 16 have no caster left. The table below is the state before that and is kept for the record.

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
