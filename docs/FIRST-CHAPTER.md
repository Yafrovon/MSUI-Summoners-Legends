# From the first summons to Hogger

[Ongoing checklist](../ONGOING_SPEC.md) · [Player journey](PRODUCT-SPEC.md#player-journey) · [Verification](VERIFICATION.md)

**The Open Hand · Windows review.** Read the [live production book](OPEN-HAND.md) with [campaign direction](CAMPAIGN-DIRECTION.md). The [earlier opening](LAST-MUSTER-ARCHIVE.md) is archived. In the current cut the returning mare introduces the alarm, the player steadies a ward, Mara calls a bear and the player calls three allies. Tom supplies a shoe. His sister waves beside the cart at the end of the wolf’s run. The seven fights lead through Hogger to an empty wagon bound for Westfall. The benchmark below includes proposed refinements beyond what is visible in the [recorded build](VERIFICATION.md#campaign-rewrite).

## Icon and reward review build

**20 December 2026 · Phases 1 and 2.** The following reward flow now runs in the main game and a disposable Northshire preview. [Reproduction and evidence](VERIFICATION.md#icons-and-post-battle-rewards) track the implementation separately from player approval. At that point the opening, narrative and new guidance were proposals. The source audit further down is a snapshot taken before these changes.

## Reward design reference

Prove one complete reward decision using a real Northshire victory. When the player taps the first Fortitude glyph, let them choose a starter, see the actual change, equip it and discover where the second piece comes from. At Echo Ridge Mine, let them finish the set and see their maximum HP change. The point of the reward becomes visible in the next fight.

This is a good first implementation for R1–R6, R8, G2, W1, W2 and W11. The two drops, set calculation, party, gear comparisons and stage destinations already exist. The work also establishes the icons, reward details and destination links that the opening and journal will reuse. Build this with a disposable profile and keep ordinary play intact until review.

### One victory, three decisions

1. **What did I earn?** Keep the party in view. Reveal the result, stars earned this run, personal best, time in actions, gold and the XP earned by each participant. Let a tap finish the reveal. A level-up shows old and new level. Show capped allies accurately. The principal drop has a large set emblem, rarity frame, slot, stars, main stat and full details on tap.
2. **Who should use it?** Show the three participating companions with the affected stats and any replaced glyph. Calculate the comparison with the same build rules as inventory. Explain the change in plain language. Slot 1 grants flat ATK. The first Fortitude piece alone grants no set HP. Show **Fortitude 1/2** only on a wearer who has one qualifying piece. Offer Equip, Lock and Sell with existing ownership, favorite, saved-build and confirmation safeguards.
3. **Where next?** After equipping the first piece, show **Find slot 2 at Echo Ridge Mine**. Open that stage’s party preparation. On earning the second piece, show which wearer can complete the set. On equip, display the actual HP delta and **Fortitude 2/2 · HP +15%**. Surface the completed objective once. Keep replay, stats and return available.

Use one settlement record for every replay of the presentation. Capture per-ally progression before and after settlement, stars for this run, and explicit reward identities with quantities and item or ally IDs. Current formatted prize strings lose information. Use them for reading legacy results where necessary. Showing a reward, inspecting it or skipping a celebration must never call settlement again.

## Opening treatment

Begin with the [illustrated story through Hyjal](CAMPAIGN-DIRECTION.md#the-opening). Use moving paintings for formative memories, scale and loss. Return to a live scene at Northshire. The following is a proposed way to stage the approved beats. Time it from the acting and the physical journey.

### Northshire benchmark

**Map first.** Mark the abbey door, sheltered side of the gate, road junction, vineyard rows, blocked escape and rescue destination on a local map. Walk the actual route with the camera at wolf height. Draw three arrows on a scout capture. Civilians run toward shelter, the attackers advance from the fields and the rescue party runs toward the vines. Check every reverse angle against these landmarks.

| Beat | Live action and sound | What must read in the shot |
|---|---|---|
| A broken harvest | Open among vines at worker height. A dropped basket rolls across a wheel rut and stops against a boot. Hear shouting from the next row. Follow a worker sprinting toward the abbey. | The ground has worn paths, grass, tracked soil and scattered fruit. We can point back to where others are trapped. |
| The road closes | An armed guard waves people behind the gate. Another draws steel. Show a group cutting off the pickers while more attackers come through the rows. Tom reaches the defenders with his sister’s shoe. | Several attackers keep the guards occupied while a second group blocks escape. Establish the whole threat before cutting close. Let distance, cover and defenders buy the time for speech. |
| A first meeting | Mara catches a falling worker. A ward she struggles to hold briefly steadies near the unseen player. She looks at the ward, then directly at us. Let her test whether we felt it too. | Give her visible evidence of the player’s gift. She has never met us. Let the camera show what she noticed without assigning the player a face, class or history. |
| Two jobs | The gate begins to give. Mara reaches for her staff, hesitates and calls protection to hold the entrance. She asks the player to call help for the people stranded in the vines. | Show her summoned ally doing useful work. Make the cost of trying again visible in her performance. She cannot leave the gate. The player has a reason to act now. |
| The calls | Hold for *Call the wind* with the defenders in a sustainable position. Give all three starters a job in the rescue. Let the wolf take the scent before the party leaves. | The player initiates the calls. Mara’s defender is separate from the three grants. The battlefield cannot appear to freeze while someone reads or inspects an ally. |
| Into the vineyard | Start the wolf facing the outgoing trail. Follow its nose to disturbed grass at the fork. It takes the path **away from the abbey** and toward the trapped workers. Show the same fence or broken cart in the approach to the fight. | Follow a real route around obstacles. The abbey recedes. Paws meet ground and footfalls change with the surface. The destination is visible before the cut. No unexplained reversal or running into a wall. |

Use this attack as the new player’s Elwynn introduction. Avoid a second setup that repeats the shoe, the requests or the calls before the first fight. Define what a player who skipped the prologue needs to see, and where a returning save should resume. Keep the same grants and optional replay available through either path.

### Three calls, one party

| Reveal | Companion | Entrance and lesson |
|---|---|---|
| 1 | Wind Dire Wolf · 2★ | Grass folds toward the circle. A paw lands just outside it. The wolf sniffs the trail, turns and howls. Use Howl to teach a party effect. |
| 2 | Water Murloc Tidecaller · 2★ | Water gathers between the stones. A fin breaks the surface. The healer goes to the wounded defender first. Use Spark to teach enemy selection and Mend when healing matters. |
| 3 | Fire Human Warrior · 3★ | An incoming strike silhouettes a shield. A boot slides back on the road and holds. The warrior looks to the player for an order. Teach Sunder and Worldsplitter when available. |

The existing profile creates the Warrior first, Tidecaller second and Wolf third. Presentation order can differ from stored order. Use the existing guaranteed grants for the ritual and leave the ten Normal and six Arcane scrolls untouched. Make the first Normal scroll a separate optional lesson with published odds. Avoid promising a specific result. Let the player return to an unfinished lesson without replaying completed grants.

### The first regional journal

| Stage | Proposed story beat | Useful next action |
|---|---|---|
| 1 · Northshire Vineyards | Find Milly’s grape pickers. The Defias have cut off their escape. | Equip Fortitude slot 1 and find slot 2. |
| 2 · Echo Ridge Mine | A picker saw someone collecting gold in the occupied mine. | Complete the set on one ally and inspect the HP gain. |
| 3 · Goldshire Outskirts | A carter connects the collections to a second mine. | Compare the slot 3 drop. Inspect a local recruit in the collection journal. |
| 4 · Fargodeep Mine | Follow the cart to the loading platform. | Teach enhancement and the cost before spending gold. |
| 5 · Crystal Lake | A waterlogged ledger points across the lake to the Collector. | Try a support move, inspect turn order and see a useful counter. |
| 6 · Brackwell Patch | The warrior recognizes the Collector’s stonemason ring. | Preview Hogger, the escorts and the star conditions. Let the player adjust the party. |
| 7 · Hogger | Collect the bounty and hear how long the warrior’s father waited for pay. Give someone we helped a concrete reason to travel onward. | Reveal the chapter reward, show a repaired feature in camp and open the next earned route. Offer optional local cleanup. |

Keep native recruitment and all 21 stars optional. The current normal campaign roll for a native ally is 6% per win. Random recruitment should never prevent the story from advancing. Foreground the next meaningful action even when the player has several unrelated claimable rewards.

## Historical source audit before the first review

| Area | Observed behavior and source | Consequence |
|---|---|---|
| Launch | [Profile.Start](../src/Game.Core/War/Profile.cs) grants Fire family 0, Water family 6 and Wind family 4. [Family data](../content/war/families.txt) gives those families 3★, 2★ and 2★. [WarGame](../godot/scripts/WarGame.cs) normally opens Home. | D3 already matches mechanically. Present the trio without reordering the roster or making an extra random pull. |
| Summoning | [WarRoster](../godot/scripts/WarRoster.cs) saves the pull, redraws the screen with the new model visible, then calls Reveal. | Retain the safe save timing. Hide the result until the entrance, and separate the guaranteed ritual from paid-in-scroll pulls. |
| Chronicle | [Profile.Journey and Claim](../src/Game.Core/War/Profile.cs) hold 36 goals. First light requires a scroll and gives another Water Tidecaller. [WarMap](../godot/scripts/WarMap.cs) uses list indices for routes, and [WarGame](../godot/scripts/WarGame.cs) favors unclaimed completions on the home card. | Preserve old claim IDs and earned entitlements. Decide on a useful replacement for the duplicate on new profiles. Keep the pinned lesson visible alongside claim notifications. |
| Rewards | [Profile.Settle](../src/Game.Core/War/Profile.cs) updates XP, medals and inventory, then returns a Report with joined prize text. [WarFight](../godot/scripts/WarFight.cs) shows the best campaign stars and sends the player to inventory for glyph actions. | Distinguish this run from the personal best. Give each drop an identity and each participating ally a progress line. |
| Gear | [Routes](../content/war/routes.txt) and [Glyph.Drop](../src/Game.Core/War/Rules.cs) already assign Fortitude slots 1 and 2 to the first two stages. [WarRoster](../godot/scripts/WarRoster.cs) calculates comparisons and protects saved gear. | The first two-stage lesson works without changing drop rates, power or progression. |

## First icon audit

Before the replacement pass, the header, results, Chronicle, navigation and building buttons reused spell art. [WarGame](../godot/scripts/WarGame.cs), [WarFight](../godot/scripts/WarFight.cs), [WarMap](../godot/scripts/WarMap.cs) and [WarCamp](../godot/scripts/WarCamp.cs) contain the assignments. The table records the old local source IDs and initial candidates.

| Meaning | Current art | First candidate or direction |
|---|---|---|
| Gold | 1022 protection seal in header, 921 red bag in rewards | `inv_misc_coin_02`, stacked gold coins |
| Standard scroll | 1449 magic burst in header and Summon building, 5143 Starfall in rewards | `inv_scroll_03`, rolled parchment and red seal |
| Lunar scroll | 172 red burst in header, 5740 Rain of Fire in rewards | `inv_scroll_05`, blue glow and violet seal. Add a distinct crescent mark for small sizes. |
| Ally XP | 585 Holy Smite | Progress bar with a clearly labeled XP mark and ally portrait |
| Growth stone | 974 Seal of Fire | `inv_misc_gem_crystal_02`, a single faceted stone |
| Elemental shard | 116 Frostbolt for every school | Distinct fragment shapes with the corresponding school symbol, name and amount |
| Universal trainer | 20154 hammer, also used for Adventure | `inv_misc_book_03`, a training manual with a recognizable spine |
| Raid appearances | 19263 Whirlwind | Portrait of each unlocked appearance, with preview |
| Recruits and other unmatched prizes | 7328 Resurrection fallback | Family portrait with element and stars for a recruit. Require an explicit identity for each new reward. |

**Other collisions.** The header’s gold image also represents Sanctuary. The navigation and building glyph symbol is the same as Resolve. The Dungeons button uses Ruin. Expeditions uses Dominion. Journal and Chronicle share a symbol despite different jobs. Allies (5118) and Frenzy (5217) have different source IDs but identical pixels. All 14 glyph sets need a legibility pass in the bag, stage previews, victory, repeats and gear comparisons.

**Asset constraint.** The private catalog contains candidates outside the prepared runtime pack. Even the local coin icon is currently associated with a legacy ability selection. Pin reward assets separately, resolve them through the supported local extraction path, include them in the media manifest and test from a clean extraction. Never rely on a developer-only catalog, rename a shared spell asset in place or commit client imagery.

### Replacement inventory

[The machine-readable inventory](../content/war/reward-icons.txt) lists all 50 keys, their Vanilla Interface/Icons source names and intended use. [Runtime mappings](../godot/scripts/RewardIcons.cs) keep the set and element name independent of enum position. The build decodes the client archives directly and rejects missing, malformed and duplicate pictures.

| Group | Use and reuse after the audit |
|---|---|
| Gold, scroll, Lunar | Wallet, regional prizes, Chronicle and loot. Gold also marks sale value and banked income. The two scrolls use a ribbon and a glowing seal, with the pool named on the circle. |
| Growth, training, experience, fusion | Crystal for evolution, closed manual for a trainer, bound tome for XP and multiple gems for fusion. A duplicate consumes a companion, so that action uses the Allies symbol. |
| Five shards | School-specific gem cut plus a written school in Sanctuaries, loot and awakening. Replaced the similar amethyst and ruby silhouettes during review. |
| Fourteen sets | The same emblem appears on the region, expedition, party, result, comparison, equipped slot, bag and repeat row. Fortitude uses a bloodstone. Bulwark and Aegis use plain steel and a gold crest. Changed the Frenzy claw after finding a match with a legacy source image. |
| Recruits and appearances | The journal atlas identifies a family, backed by a horn if the atlas is unavailable. Inspect the actual recruited model, school, stars and role. The cape groups new raid looks and opens a browsable selection of 3D previews. |
| Camp and navigation | Twelve named home emblems. Settings, Journal, Allies, Glyphs, Expeditions and Adventure have separate identities. The circle, treasury, storage, training and arena building assignments follow their destination in camp and its upgrade list. Protection uses a key and Arena rating uses a crown. |
| Text and direct controls | Keep paging, back, claims, movement, targeting, difficulty, encounter names, levels, toggles and values readable as text or directional controls. Map medals and equipment stars are drawn shapes. Combat status and ability art remain separate. |

The earlier crescent overlay was a candidate. The shipped review uses a different scroll silhouette, seal and text. Check those at phone scale before deciding whether a separate badge would help. The PC passes do not settle small-screen legibility.

## Handoff checks

- Fresh profile, skipped opening, interrupted opening and old save all lead to exactly the intended roster, scroll balance and claim state. Verify every reveal boundary and re-entry after a forced close.
- Run the first two stages without requiring a particular random roll. Check first equip, replacement, a completed set, a protected item, a sale, full storage and return to the next stage.
- Check a lower-star replay after an earlier three-star clear, defeat, a capped ally, first clear, repeat summary, shards, recruits and raid unlocks. No action duplicates rewards or bypasses a lock.
- Check small icons with labels and color removed, then verify names, quantities and hit areas in context on phone and PC. Review quiet play with subtitles and test the existing camera preferences.
- Record simulation separately from the uninterrupted first-chapter movie and device measurements. Keep the rest of the [quality checklist](../ONGOING_SPEC.md) open until its own evidence is available.
