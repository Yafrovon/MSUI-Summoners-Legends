# Spellcraft review

This is an offline staging library for the [150 proposed families](../books/README.md). Keep the game on its existing action and sound keys until the simulation can emit the outcomes being shown. These previews are deliberately separate from the player's save. The [sculpted spell rules](../../../../docs/PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells) still apply before acceptance.

## Before showing a spell

Use the [same ten tests](criteria.psv) on every cast before offering it for player review. Start with its key, both forms of its rules and the list of recipients. Write a concrete expected result for each column in [cast-intent.psv](cast-intent.psv) before building. Start with what the player should understand, then describe the actual motion and sounds that will demonstrate it. For a physical hit, trace the stance, grip and recovery. For a conjuration, trace the source through the first and last solid frame. For a passive, name its trigger and show what happens when it fires. Do not waive a step because the spell lacks a projectile or damage.

1. Frame the spell against its neighbors at real battle scale. Capture normal footage with the reel tool below. Repeat the same range with `--speed 2` and `--speed 3`. Those films go to the local evidence folder and leave the normal master intact. Inspect the approach, each contact and the exit without sound, then at half speed. Check an uncolored comparison and any interruption.
2. Mix the matching sources, run the [sound checks](../../../../docs/VERIFICATION.md#spellcraft-audio-review) and listen with the picture. Rebuild the gallery with `--reel`. On a new version the command below prints the revision and fails until every check passes.
3. Record each **Pass** or **Fail** with an observable detail and timing where applicable in [cast-checks.psv](cast-checks.psv). Keep the failed revision, repair the cause, recapture and repeat. The revision covers the brief, criteria, source file, visuals, speed mixes and sound film. Rebuild after changes to shared runtime code. A hash cannot judge motion, sound or game behavior.
4. Run the command for every key being presented. Only a zero exit permits a handoff for player review. The gallery's **Ready for player review** filter and `#ready` use the same result. **Incomplete** includes missing plans, missing evidence and unchecked criteria. The gallery and CSV include the full backlog. A pass is limited to the staged cast. Battle integration, device tests and player acceptance remain separate.
5. Check the colours in every element that uses the spell with [spell_colour.py](spell_colour.py), steps `read`, `draw` and `judge`. Then look at each picture and write its colours in `spell-colour-looks.psv`. Compare it with the neighbouring element, because the check passes a spell led by its element's second colour. The command above blocks a spell until both are there. The [colour page](../../../../docs/SPELL-COLOUR.md#stage-1-the-check) explains the results.

```powershell
python tools/roster-map/design/visuals/test_verify_cast.py
python tools/roster-map/design/visuals/verify_cast.py $out book:Neth
```

Use `Spellcraft-checklist.csv` or join `cast_check.cast_key` to `review.proposed_key` in Spellcraft.sqlite to find missing parts. Edit the two source sheets above. The exports are regenerated. Never assign passes to older casts in bulk.

### Inspect the actor before staging

Use the [body camera](../../../../godot/scripts/BodyViews.cs) with the Godot executable, project and local evidence directory from the capture setup below. Run `--tour sculpt --family 79 --body-views $d` after the engine's `--` separator, replacing 79 with the family index. Use a graphical renderer. Review the ten images per display in order, two sides each at idle, run, attack, death and restored idle. Check a real moving cast as well. For Earth Warden run `--tour sculpt --key book:Dawnrock --warden-test yes` with the engine option `--log-file "$d/SingleBody.log"`. The nine [animation checks](../../../../godot/scripts/WardenBodyTest.cs) must pass for Earth Warden previews to qualify.

Repeat the body check at battle distance in the actual light of the first and last frames. For the [Wandering Shade](../../../../docs/VERIFICATION.md#wandering-shade) compare family 68 displays 4870 and 10553. Match the named casting body in all reel logs. Recheck after a model or material change. The Dark awakened Web example uses `--variant awakened`. For Stolen Shadow, run film 717 with `--variant off` at all speeds and include `book:Veil` in the no-trigger playback logs. A control spell should remain audible.

For the [Tunnel Worm](../../../../docs/VERIFICATION.md#tunnel-worm) check displays 7549, 12335 and 15386. Capture resist for films 692–696 and 698–700, awakened for 693 and 696, and single for 697. For the Stitched Horror check displays 1061, 10006 and 15961. Capture resist for 684–687, off for 688 and awakened for 691. The off branch of 688 still has an attack.

For 49, 786 and 31, keep the shared team effect on all three and the seven filled setup cells on the caster alone. Compare with the extra team increase in the awakened Plague Hound control.

For the three Phoenix basics and second skills inspect study display 17765. In 58 run resist and awakened Veyra. In 59 off starts clean. In 60 compare first eligible Wind with off for spent, resist for Light Calida without the Wind passive and awakened for Wash. Only the eligible Wind weakest ally gets an extra three cells. The second skill still heals on all four tracks.

For the weapon check start before the action and watch the hand after the return. Include 48, 52, 54, 630, 634, 638, 785, 790, 793, 828–830, 833 and 834. Compare 833, which keeps its club, with the weapons that actually exchange at the socket. On a playlist of equipped fighters, including the Bandit, use --grip-test yes to exercise interruption and a second draw on the same attachment. This checks restoration callbacks separately from watching the full casts.

For Scarlet Inquisitor check the carried staff at rest and on the return in 0–4 and 82–84. Run off on 0–2, resist on 0–1 and 3 and single on 0. On 0 check both sleep rolls and select the other guard in single. In off the chosen one misses while the other sleeps. Only the chosen sleeper loses six cells. Compare the one turn markers to 3 with two turns and no bar loss. Compare 1 on protected and bare targets and without heal block. On 2 compare no cleanse to two cleanses. On 4 compare 30 percent and empty bar with a cancelled channel at each speed.

For Grove Dryad check the equipped amber twig on 876, 2722 and 11714 before casting. Keep the proxy druid outside this equipment test. Compare resistance on 390, improved variants on 391, 392 and 396 and clean controls on 392–394 and 396. Swap the lowest recipient in 396 and 398. Verify the same fallen ally rises in 397 and that 398 off remains still and silent at the threshold. Inspect both living and restored figures beside the wand.

For Marsh Crocolisk inspect 807, 925 and 2850 in Views29. Compare the two refund lengths in 216, resisted stun in 217, the four independent effect combinations after the second bite in 218 and the 9, 3 and 0 cell transfers in 219. Check all three rolls with and without a heal in 220. Separate the freeze and the removal of regeneration on 221. Switch the selected debit and try a two-cell guard with 222. Swap both attacker and patient for 223 and isolate its no-trigger control. Keep the earlier Gulch film 224 as a comparison.

For Centaur Skirmisher inspect 172, 9419 and 9435 with the lance in Views28. Capture awakened for 374–376 and 381, resist 374–375, 379 and 381, off 375–381 and single 380–381. Isolate 380 off. Follow the equipped spear and the same grip through the thrust. Compare the two turns on Rally, seven cells only on its caster, two volleys hitting both foes, all six Gallop clocks including the exception, four cells going to the fastest on War Horn without threat, the third hoof with and without haste, loss of one boon before the two rush shots, switched low bars and the half HP boundary. Only an improved kill rewards the slowest ally on 381.

For Carrion Kite inspect 388, 490 and 507. Capture resist 191–193, awakened 191–192 and 194, off 191–192 and 194–197 and single 194 and 196. Check 22 bar at 190. Compare split slow on off with both rolls lost or landed in 191. In 192 resist is the Water control with unchanged theft. Compare ordinary and improved Wind against Dark with limited bar. Track the head during tear, fork and pluck. In 194 check transfer before contact including improved solo fallback. Swap fastest in 195 and killer in 196. Isolate the no-kill passive. In 197 compare the kill with survival and no return.

For Reef Crab inspect 342, 981 and 1307. Compare resist 147–149 and 151–152, off 148–149, 151, 153, 154 and awakened 148–149 and 151. In 148 off shows Water and resist blocks one defense grant. No setup refund. In 149 check the debit even on missed stun and a low starting bar. Compare the capacity bars in 148, 150 and 151. Only off in 151 is an improved miss. Check both turns of provoke in 152. Isolate the ordinary hit control in 153. Only the final squeeze in 154 deals damage.

For Bristleback inspect 193, 3026 and 8869. Compare resist 182–185 and 188–189, off 184–189 with 189 in isolation, awakened 183–184 and single 184–185. Count three rolling studs at all rates. Check the ram chain anchors and swing back. Follow the two tears and test poison and slow independently. In 185 check first critical at hit one, two, three or none. In 186 compare the caster just below half and at the boundary. In 187 check shield loss before the blow, then the reward. In 188 both guards must react. Check the split on off, both challenges on base and neither on resist. Check the target column of the new book before composing any scene. The normal all-foes recording and each full-row branch must report two recipients at all speeds. In 189 check the attacker just over half, never the defender.

For Sunscale Raptor inspect 11315, 11316 and 11317. Compare resist 255–258, off 255–262, awakened 255–257 and 262 and single on 256 and 258. Rip compares both, neither on resist, poison only on Dark and slow only on single. Isolate the passive off at 261. Check 22 percent in 254, the debit even when both resist 255, alternate Dark in 256 and both volleys in 257. Count three rakes in 258 at zero, one, three and four burdens. In 259 make stun depend on prior slow. Compare one percentage point below and exactly at the thresholds in 260 and 261. Follow the haste and critical buffs but never the shield in 262.

For Troll Magi inspect displays 10171, 10357 and 10434 with their weapons. Capture resist for 342–348, off for 343–352 and awakened for 343, 345, 346 and 348. Isolate 352 off to check silence without poison. In 343 split the poison and healing denial. Compare the two forms of 346 and the alternate Dark caster. In 347 leave one spare buff. In 348 remove a secondary buff alone, then none before and after awakening. Check three versus eight stolen cells in 349, swap delay in 350 and cap the debit in 351.

For Thorn Satyr check 10032, 10035 and 1013. Film off for 332–341, resist on 332–334, 336 and 339, single for 341, awakened on 332 and 341. The dark 332 keeps two poison ticks. Check the moving claw in 334 through withdrawal. In 335 cap theft to four cells on the low bar. Extend only eligible burdens in 336. Swap initial slow in 337–338 and primary target in 340. Distinguish separate poison rolls in 339 and inspect the zero, one and two doses in 341 against the empty awakening.

For Stone Basilisk inspect 141, 4906 and 11713. Run resist on 424–431, off on 425–427 and 431–433, awakened on 425–426, 428 and 432. Keep the 431 no-trigger run separate. Look for a bomb that stays behind when blind fails, ward loss before the spit, separate poison and heal block rolls, sleep after damage and no imprisonment after resisted petrification. Compare both action bars, critical response and the order of break versus hit. Switch which enemy is slowed before checking the signature delay.

For Naga Siren inspect 11259, 11260 and 11261. Leave the previous Coral Chorus study at 308 intact. Check resisted slow on 303. Compare 304–307 awakened, 305–307 off for blocked healing or no burdens. Drop only the heal on the blocked ally. In 309 compare removals of zero, one and two with the clean party control. In 310 break one shield, let the others expire and compare the awakened return. In 311 confirm one body rises at its own spot. Check 312 off separately in silence.

For Storm Harpy inspect 10282, 10869 and 10870 in flight. Capture resist for 322, 324–327, 329 and 331, off for 323–324 and 328–330, awakened for 323–326 and 328. Check capped theft in 323 and the retained bomb in 324. Count two strikes before slow in 325. In 326 debit even on missed slow. Compare the attack extension only after real gain in 328. In 329 look for strip before damage then slow. Move the 330 return to the other ally in off. Separate the stun spiral and added signature turn in 331.

For Mine Spider inspect 1087, 1088 and 1157. Capture resist for 120–123 and 125–127, awakened for 121–124 and 129, off for 122–124, 126 and 128–129. In 121 awakened leave green awake and debit both. Split 122 on resist, miss both on off. Pass weakness despite failed blind in 123, retain the bomb. Limit 124 to five cells in off. In 126 compare two, one and no doses. In 128 run the no-trigger control alone. Check the return from 129 only after the awakened kill.

For Forest Bear inspect 1006, 1007 and 1082. Capture resist 198, 201–202 and 206, awakened 199–201 and 203, off 201–202, 204 and 206. In 201 resist the improved attempt, drain only two cells on off. Split 202 on resist and fail both on off. Watch defense arrive after the sleeper wakes. Absorb River Maul on off and withhold its recovery. Check 206 alone at the threshold without any counter cue.

For Murloc Tidecaller inspect equipment on 1079, 1773 and 1005. Capture 225 resist, 226, 228–229 and 231 awakened, 229–231 and 234 off. Check 230 with two burdens and none. Off on 231 leaves poison on a healthier friend and none on the lowest in the awakened version. Compare Glippa’s empty track to Scirocco’s ten cells. Verify only the first hit below half receives a shield. Capture 234 at the boundary separately with no reply or skill cue.

For Wind Spirit compare 10315, 1068 and 1070. Film these studies with the air body 10315. Capture resist on 353 and 360–361, awakened on 355–358 and off on 354, 358–361. Off on 358 means upgraded with no stain to remove. Check the weakest living ally before raising the fallen one. Count returns by friends actually cleansed on 360. Resist there means one dirty friend. Resist on 361 is a freeze in place of stun. Off has neither control nor reply. Check two turns of immunity on 357 and one on 362.

For Kobold Miner check 10911, 10912 and 139. Capture 111–113 and 115–117 resist, 112–114 awakened and 112–113, 117, 119 off. Split the two provokes on resist and fail both on awakened off. On 113 resist the awakened stun but keep the bar loss. Off has a short bar. Compare exact shield fractions on the three friends. Limit and then exhaust the bar on 117. Only the wolf gets the spare candle. No counter or skill cue at the half health threshold.

For Defias Bandit check 5035, 2357 and 2342, including both wrist attachments. Record 94–97 and 99–102 resist, 95–97 and 99–102 off, 95–97 and 101 awakened. Compare armor break alone and strip alone on 95. Off on 96 is a short bar on awakened Hobbes with no stun. Separate poison and slow on 97. Check the final bypass on 98, the failed steal and clean case on 99, two cells and empty on 100, failed awakened and ordinary brand on 101, exactly half and shielded low health on 102.

For Hive Grub check 7571, 7898 and 12346. Record 103 and 110 awakened. Record 103–108 and 110 resist, 103–105 off and 109 off by itself. Off uses awakened Dark on 103, full resistance on 104 and empty bar on 105. Resist is split on 104 and reduced bar on 105. Confirm planting 107 does no immediate damage. On 109 the spent trigger must stay silent. On 110 resist uses awakened Muck so the bar change must be absent too.

For Cave Bat check 1954, 4735 and 7894. In 86–88 run awakened, resist and off. Resist stands for four available cells, one slow and split ailments respectively. Off is empty, no slows or no ailments. In 89 off blocks self recovery. Run 90 solo with single. In 91–93 run resist and off. Compare one bar loss with none on 91, no brand with a different target on 92, failed theft with idle on 93. Record 93 off alone at each speed for the silence check.

For Grove Hippogryph check 3210, 6756 and 10891. Film 39 with resist, 40–42 and 47 awakened, 43–44 and 46 off. On 40 the cleanse precedes the heal. Only the caller gains setup in 42. On 43 only allies actually cleansed gain a shield. In 44 check the patient's life before the lift. In 46 run the safe group alone. On 47 the offering comes from the caller and only the missing ally returns.

For Core Hound confirm both heads on a single moving body. Use the body viewer with `--study-family "Core Hound"` to inspect 12168. Film 5 with resist and awakened Furnace. Confirm shield alone on 6 single. In 8–10 off means neither ally takes a hit, resist means both take hits together. In 11 off means both clean, resist means only one afflicted. For 9 and 11 check the additional awakened cleanse and attack respectively. On 12 check the first break and absence of a second response, then run off alone without a break.

For Dire Wolf check 10209, 11412 and 11414. Run 14–15, 17 and 20 awakened, 14 and 16–19 resist, 14–18 and 20–21 off. The longer poison on 14 belongs to Dark Varg. Off keeps poison only. On 15 compare one refund to the additional awakened team advance and a fresh party. On 16 off splits the two effects across guards. On 17 off is low clean prey and resist is poisoned at exactly half. On 18 resist preserves the buff and off strips without stun. On 19 both guards keep their bars on resist. The intercept in 20 requires a direct attack on a different ally below 40%. Check both forms and an idle control. In 21 off removes slow and only the smaller shared heal.

For Feral Worgen check bodies 1098, 11179 and 11181. Render 30 resist, 31 off, 32 off and resist, 33–35 resist, 35–38 off, 36 awakened and resist, 38 resist and single. Compare the fresh team with the already focused wolf on 31. Separate poison alone and neither on 32. For 35 use two crits, no crit and no prior weakness. In 36 off and resist use 75 bar in base and awakened. Normal and awakened use 80. In 37 both subsequent teammate wounds grant just one advance after Howl and none without it. In 38 off means low health, resist means prior focus and single combines both conditions on one target. No immune outcome is implied by the control name.

For Human Warrior check 10151, 10291 and 10324. Resist on 48, 50–52 and 56, off on 51, 53–54 and 56–57, awakened on 53 and 56. Use separate idle runs on 53 and 57. In 50 a resisted stun still drains a quarter. The partial challenge on 51 leaves weakness without provoke. Two cuts on 52 must enclose the defense break. The stun on 53 ends after the bash in awakened only. In 54 compare both sides of half life. In 56 compare a marked guard, neither marked, both marked without a buff to lose on awakened, and two removals with one awakened reward.

For Hive Sentinel check 3195, 11084 and 11099. Resist on 568, 571–572, awakened on 569–570 and 576, single on 570 and off on 571 and 573–576. In 570 the lone caster can only shield. Compare both effects per enemy on 571 with split effects and neither. In 572 look for a break between two hits. In 573 the wolf must survive a hit before gaining Endure, with a silent separate control. In 574 clean allies still get both wards. In 575 a full ward gives no return. In 576 check shallow contact without Endure, deeper with it and an extension only on awakened Endure.

For Plains Kodo inspect displays 1230, 1232 and 10914. Use resist on 577, 579 and 582–583, awakened on 578–579 and 584, off on 584–585. The herd travels through friends on 578 and into enemies on 582. Check three and four track segments for Herd Call. Stampede Call leaves its own rest alone. In 584 use the wolf in all three cases. Only awakened removal grants the caller defense. In 585 provoke on the wolf triggers a counter at the source. No provocation leaves a quiet control.

For Sand Scarab compare displays 7470, 11093 and 15464. Use resist on 586–592 and 594, awakened on 588 and 592, off on 594. Horn Ram drains a quarter even without stun. Check all three bellows squeezes precede one wound. Failed Dune Slide theft returns no bar. Scatter Sand uses awakened Sefu in the full resist control. Only landing blind in awakened form grants one defense. In 593 both ailments clear from the same ally before its shield settles. In 594 a glancing attack triggers the single return and the off control stays silent.

For Spineback check displays 8509, 8510 and 13209. Resist on 595–598 and 600–601, awakened on 597 and 599, off on 599 and 602. Count two hits per enemy in each volley, with the defense break between hits on 598. Compare the actual rolling body on 599 with and without broken guard. The awakened take should cure before healing. In 601 resisted stun still lowers attack. In 602 the incoming hit and reply must involve the same two actors. Only the three allies gain defense. No trigger means no effects or audio.

For Swarm Gladiator check displays 15340, 15376 and 15738. Awakened on 604–605 and 608. Resist on 605 and 609–610. Off on 606–608 and 610. Single on 608. In 606 compare the enemy below half with a healthy one. The two cuts in 609 follow the attempted theft. The 608 off test stages an awakened glancing strike, single leaves one ally against two foes. In 610 resist means the opponent survives the reply. Only a kill earns bar. Off has neither the triggering attack nor its answer.

For Thunder Lizard check displays 1532, 2179 and 5289. Resist on 611–615, awakened on 612–613 and off on 620. Confirm 612 only adds a third turn for awakened Unka, 613 removes bar even on slow resist and 614 brings the tail to the target as the body pivots. Count two reactions per enemy for the two groups of three in 615. The source of the hostile reduction is the only target of 620. Keep the earlier 616 and 618 controls.

For Winged Battleguard check displays 15354, 15465 and 15583. Resist on 621, 624 and 627, single on 623, awakened on 626, off on 628–629. Verify 623 with a single living friendly body. Shield the caster only in that case. Freeze 627 between ranks to check when the guard splits. Confirm 628 protects the low wolf before contact and 629 only gets the larger fracture when the killer is responsible for a fallen ally.

For Briar Champion check displays 4644, 6104 and 11383. Resist on 630, 632, 634 and 635, awakened on 635, off on 636 and 638–639. Rally pays only its caster. Briar Banner still raises attack on a resisted brand. Thorn Shield without a test shot still grants protection. Split Branch always has two hits per guard with any shield removed between. Blood Price stays silent without a branded action.

For Cinder Imp check displays 4449, 7552 and 10815. Capture resist on 640–644, awakened on 642 and 645, off on 645–648 and single on 646. Flash Paper hits one guard in all three conditions. Look for half, one quarter and no gain for three, one and zero poisons. Watch the two separate triplets in 643 and both reactions per target. Keep the firework in 647 to one hit.

For Crypt Weaver check displays 3004, 6841 and 7845. Record resist on 649–653, awakened on 650 and 655, off on 655 and 657. On 655 off the target starts with no bomb, takes a hit and keeps a fresh charge. The ordinary explosion gains haste only in the awakened take. The cleanser and original bomb carrier in 657 must be distinct enemies.

For Deep Snapper check displays 1246, 1818 and 11371. Use resist on 658 and 660, awakened on 658 and 665 and off on 664 and 665. The unprovoked 665 is still a damaging attack. Compare the crack and attack reduction with the awakened kill.

For Plague Hound check displays 3916, 8180 and 15964. Capture awakened on 667–669 and 672, resist on 668–669, 672 and 674, and single on 672. The awakened Fever Run fixture resists both poisons for one shield. Its single-target control needs one running body, one impact and one recovery. Check the number of recipients in the corresponding log.

For Restless Spirit, inspect the hood, hands and trailing cloth on displays 146, 10701 and 10771. Check the stray black ball stays hidden through all ten poses. Capture resist for Spark (675), awakened for Spirit Walk and Lingering Song (678 and 681), and off for Soul Ward (682). In the latter the locket stays closed. Check that it opens only after a lethal follow-up in the regular film.

Record separate one-film off controls at all three speeds for Lamp Oil (648), Final Clutch (657), Pearl Trap (664), Sickbed (673), Vigil (683), Sinkhole (700) and Mend the Seam (691). Keep each control in its own run so the log can reject any audio. Watch the caster, intended enemy and camera for a stray reaction. Keep the triggered sound in the ordinary playback tour.

### Conditional casts

Run the same range and speeds with `reel.py --variant awakened`, `--variant off`, `--variant single` (one slowed foe for Drowning Blow) or `--variant resist` where the study has a matching fixture in [SculptTour.cs](../../../../godot/scripts/SculptTour.cs). Each variant has a separate folder under `_work/review/kept/Spellcraft/branches`. Only the base recording replaces a gallery master. Inspect the alternate clips alongside the base. Read the trigger and audio lines in each log. A missing passive trigger must suppress motion, shake, reaction **and** sound. A missed bonus on a real attack still needs its normal impact.

For a conditional layer, define the omissions for that variant in [spellcraft.py](../../../sound/spellcraft.py), rebuild the mixes and capture the branch again. The check includes each variant WAV and film in the revision and looks for actual variant playback on the same rig at all three speeds. See Summit Blow, key `book:Hrundi`, at indices `--start 818 --end 819`. The normal shot rings before the leap. The off variant has the jump, crush and landing only. The visual fixtures exercise a single representative member. Verify actual rules and other members separately before live use.

## How to read one family

Start with [the signature plans](signature-direction.md). Use Natural grade and Spell slot on either Families or Films. Grades come from the individual spellbooks. The five-star reel opens at `Spellcraft.html#five-star` and the full Sea Giant comparison at `Spellcraft.html#sea-giant`. An early shared skill can show multiple grades. A member's signature always shows that member's natural grade.

Open the locally generated Spellcraft.html. Choose **With sound only** or open `Spellcraft.html#sound` to hear the new mixes. Compare mode stays muted. See the [audio check](../../../../docs/VERIFICATION.md#spellcraft-audio-review). Search for a member, an effect or a family. Reset the filters to see all siblings. The two pictures are sampled 200 ms apart around nominal contact. Click a picture to enlarge it or use Play cast to watch a 3.6 second film at 20 fps. Half speed is presentation playback of the same recording. The interruption example is a separate film. Click the arrows to move between casts. Similar motifs supports synchronized playback. Siblings can share an early cast. Its detail lists each placement, its base and awakened rules and the previous key. The picture uses one representative member. Every third slot has an individual direction.

- **Retained** uses the old sculpt. Keep means the title, type, rule, target and both scaling formulas matched. Check scaling flags a formula difference. Check contact and Restage are provisional assignments for signatures. Compare the actual hit list in both forms before shipping. A proxy is a temporary casting body.
- **Individual** has its own C# construction. Check the aim, contact, timing, cancellation, decay, camera clearance and the defensive response. The Scarlet Inquisitor studies predate the composition sheets. The Phoenix and four weather revisions have earlier versions on the shelf.
- **Drawn** has a [separate drawing](forms.psv) for the cast and its release. Each row uses a shared 3D loft tool and timing library. The old paired shapes are still compiled under shelf keys. Open a clip to judge the moving silhouette and check whether the action reads as intended. Neither the use of an individual drawing nor a passing tour grants final approval.
- **Shelf** preserves previously unused subjects, studies that lost their place and visuals absent from the proposed books. Those still used by a live book continue to play. Check the four boss keys independently.
- **Similar motifs** combines two uncommon terms in common with image candidates above a high threshold. Each image pair uses the battlefield crop, subtracts the median background and compares the remaining outlines with cosine similarity. Caster size, facing, pose and the number of recipients can dominate it. Treat these as prompts to watch the actual casts together. The SQLite silhouette table includes weaker matches above 0.88. The gallery shows scores at least 0.965. A second comparison subtracts the opening background of each cast and examines motion in seven time windows. See Spellcraft-motion.csv. The gallery shows nearest matches at 0.89 and above. These thresholds are review filters only. During repairs, use `motion_review.py` with `--incremental` to reuse measurements for unchanged footage in the disposable folder. It checks the exact film bytes, decoder, script and NumPy version and still recomputes all pair distances. Omit the flag for a full decode.

## Build and inspect

Use the directory containing Legends-150.sqlite and Legends-Spellbooks.sqlite as `$out`. The default location for the colour review is `outputs/roster-map`. For an existing review elsewhere, set `$env:SPELLCRAFT_DIR` to the folder containing Spellcraft.sqlite. Compile the artwork after regenerating the register. Keep local media and the entire review output outside version control.

```powershell
python tools/cast_catalogue.py
python tools/roster-map/design/visuals/register.py $out
python tools/roster-map/design/visuals/compile_scores.py $out
dotnet build godot --no-restore
. ./tools/common.ps1
Use-WorkspaceGodotUserDirectory
$g = Resolve-GodotConsole
$d = (New-Item -Force -ItemType Directory _work/review/kept/Spellcraft).FullName
$proof = (New-Item -Force -ItemType Directory _work/review/disposable).FullName
& $g --path $script:GodotProject -- --tour sculpt --key "book:Agatha"
& $g --resolution 768x432 --path $script:GodotProject --audio-driver Dummy --fixed-fps 5 --disable-vsync --log-file "$d/Gallery.log" -- --tour sculpt --books all --evidence $d --proof $proof
$ff = (Get-ChildItem _work/film-deps/imageio_ffmpeg/binaries -Filter *.exe | Select-Object -First 1).FullName
python tools/roster-map/design/visuals/reel.py $out $g $ff --batch 38 --workers 4
python tools/roster-map/design/visuals/motion_review.py $out $ff
python tools/roster-map/design/visuals/gallery.py $out --compare --reel
& $g --headless --path $script:GodotProject --fixed-fps 5 --log-file "$d/Timing.log" -- --tour sculpt --books all --evidence $d
python tools/sound/plan_spellcraft.py $out
```

Use `--key` with a tour_key from the review view. For example `book:Lucienne --interrupt yes`, `book:Kalar --charges 0`, or `book:Gorum --slow yes`. The normal cases assume a completed channel, three stored charges and a valid repeat target respectively. Elya uses zero, one and two removed poisons in party order. These are scripted conditions. Royal Decree shows two successful thefts. Winter Lock stages the clock stopping with the slow prerequisite assumed. Summit Dive uses the primary target for the dive and the other opposing actors for the wing sweep. Balmar's signature shows the application only. Play it at normal speed and at 3× to check the camera and static views. The passive branch selects a representative recipient and can need correction once the real action log exists. To inspect a shared move use `--element` with the desired school number. Use `--books all --from N --count 1` for sparse recaptures only with an unchanged playlist. Copy important frames via the gallery builder before routine cleanup. Use Pillow and NumPy for --compare. For a correction to a single cast with an unchanged playlist, use reel.py --start N --end N+1 with the actual numbers. Repeat motion_review.py and gallery.py. The movie writer runs in a temporary directory, keeps no raw movies and leaves compressed clips in Spellcraft-frames. The local reel logs record the order. Check the movie labels against their keys after any registry edit.

## Editing a form

Read the member’s base effect, awakened change, counter and intent first. The score sheet supplies the overall travel and material. For an updated move the earlier two shapes only describe its parked model. The [form sheet](forms.psv) supplies the moving parts, their attachment positions, directions and a separate impact drawing. Do not generate these lines from slot, name, role or element. [The compiler](compile_scores.py) requires every authored row to be used. [The register](register.py) compares paths with order, materials and symmetry stripped out.

Each word describes one part of a model. The initial capital selects a section and joint treatment. Lowercase points draw its spine, starting at its pivot. A single point places a bead. Read the following grid from the top left. The centre is m. Each step is roughly half a game unit before scale. Profiles include depth, bevels or rounding, twist and taper. The tool offsets layers along the view axis. On a moving joint the inlay and raised details inherit its transform.

```text
a b c d e
f g h i j
k l m n o
p q r s t
u v w x y
```

A leading * reflects the path on the other side. + repeats by quarter turns and ^ repeats by sixth turns. For example, *Wqfa draws two hinged pinions from the lower inside toward the upper edge. Do not treat symmetry as a new subject.

| Sections | Intended construction |
| --- | --- |
| B K P S U | binding, plate, plank, rock, cloth |
| F H J M N | fang, horn, jaw, muscle, pin |
| A I W Y V | cutting arc, crystal, feather, leaf, stem |
| O G D | bulb, gem, droplet |
| R C | rope, linked strand |
| Q T L E X Z | curl, flame, lightning, filament, fracture, slash |

The tooling lives in [SculptLoft.cs](../../../../godot/scripts/SculptLoft.cs). A profile cannot replace a special event such as a falling wheel, an interrupted revival, a second attack from a stored charge or a collapsing stack of logs. Write that movement explicitly. Compare early assembly, held shape, contact and residue against siblings and nearest matches before approval. Preserve every superseded study. Keep live rules distinct from scripted outcomes.

<a id="local-112-accents"></a>

## Optional preview models

The game build uses **Vanilla 1.12.1**. The [study tool](study_bodies.py) prepares extra models for the Spellcraft review tour under `_work/packs`. These models stay separate from `_work/war-media` and the playable roster. A tour can show a stand-in when a model is missing.

| Source | Models used by the preview tools |
| --- | --- |
| Vanilla 1.12.1 | 25 creatures and 15 humanoids |
| The Burning Crusade 2.4.3 | Phoenix, Dragonhawk, Ethereal, Sporeling and Nether Ray |
| Wrath 3.3.5 | Magnataur, Tuskarr and Mammoth use the separate [three-bodies tool](../../../three-bodies/Program.cs) |

Run this from the repository root in PowerShell with your own client folders. For the 40 Vanilla models alone, omit `$tbc` from the final command. Keep the MPQs in their respective directories.

```powershell
$vanilla = 'D:\Games\Vanilla\Data'
$tbc = 'D:\Games\World of Warcraft 2.4.3\Data'
$builder = 'tools/extractor/Arpg.PackBuilder/bin/Release/net9.0/Arpg.PackBuilder.exe'
dotnet build tools/extractor/Arpg.PackBuilder -c Release
python tools/roster-map/design/visuals/study_bodies.py $builder $vanilla $tbc
```

With both clients, check for five entries in `_work/packs/book-tbc/manifest.json` and 45 numbered model files in `_work/packs/book-fauna`. The rifle and two-handed packs update three of those models with additional clips.

For existing packs, `--dress` reapplies the hair, gloves, sleeves and robes selected by the display. Use `--gear` to prepare separate weapons, helmets and shoulders. If you have a completed review in `$out`, refresh the affected films, then repeat the motion and gallery comparisons.

```powershell
python tools/roster-map/design/visuals/study_bodies.py --dress
python tools/roster-map/design/visuals/study_bodies.py --gear $builder $vanilla
python tools/roster-map/design/visuals/reel.py $out $g $ff --missing-rigs --workers 4
```

The optional Sea Giant and Frost Wyrm studies use displays 4945 and 16033 from the player's local data. The spell tour uses unmodified skins for scale and motion. Production appearances and equipment remain open. Without the file the tour labels the stand-in. The reel records the rig actually used. Keep both packs outside version control.

```powershell
foreach ($id in 4945,16033) {
    $pack = if ($id -eq 4945) { 'book-creatures' } else { 'book-wyrm' }
    $dir = "_work/packs/$pack"
    tools/extractor/Arpg.PackBuilder/bin/Release/net9.0/Arpg.PackBuilder.exe vanilla-creatures --output $dir --pack-id $pack --displays $id --client-data '../WoW Vanilla/Data'
    if ($LASTEXITCODE) { throw "Study extraction failed for $id" }
    $item = (Get-Content "$dir/manifest.json" -Raw | ConvertFrom-Json).assets[0]
    Copy-Item (Join-Path $dir $item.objectPath) "$dir/$id.glb"
}
```

The optional pack uses [the local recipe](spells.json). Rebuild against the player's own client data with the existing pack builder. The samples are unavailable in a clean export without the private pack.

```powershell
tools/extractor/Arpg.PackBuilder/bin/Release/net9.0/Arpg.PackBuilder.exe vanilla-presentation --kind spells --recipes tools/roster-map/design/visuals --client-data '../WoW Vanilla/Data' --output _work/packs/book-spells
```

Check KIT lines for actual emitter use. The recipe includes exploratory IDs. Silence breath, the Smite flash, Resurrection, Renew, Remove Curse, Charge, Frostbolt, Fireball, Chain Lightning and the shadow impact were observed during the review. The effects use selected emitters and locally available audio as accents. Preserve the original media locally.

## Next pass

Read the [sound plan](../../../sound/README.md#spellcraft-sound-pass). Use the preview key to watch the animation and the action key to look up audio. Keep the intent sheets, shelf, current combat, future casts and sound register in sync. The preview table links every book key to its method or sheet row. The library table holds the old code locations and the individually built studies. The review view joins the proposed slots to the previews.
