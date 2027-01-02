# Summoner's Legend · Delivery and verification

[Product specification](PRODUCT-SPEC.md) · [Economy tests](#economy-tests) · [Visual and device tests](#visual-and-device-tests) · [Capture retention](#capture-retention)

> **Old films deleted, 23 December.** Nico had the old review videos and the superseded spell films, sounds and backups deleted to free 52 GB. That covers every `.avi`, the story, voice, region and combat recordings, and the `before-…`, `First…`, `Second…` and `Three…` spell versions under `_work/review`. This page still names some of them as the record of what was looked at. Still images, the current film of every cast at each speed and `before-merge/source` and `before-merge/last-versions` remain. See [what must stay](#capture-retention).

## Battle cooldowns

**1 January 2027 · F3, W6, W11 and combat C7.** Windows x64 client assembly `399E575DE0E2` on base `1764902`, Godot 4.6.3 .NET, Quadro RTX 4000, 1280 × 720, isolated seed 173, dummy audio, 3× combat at fixed 30 fps. The release build passed with warnings treated as errors. The installed client completed Northshire in 12 actions across three waves. The isolated release copy also cleared the boss route. The combat tour checked the visible number against each slot and tapped cooling icons without selecting a move or spending a turn. Manual aiming, cancel, Back and confirmation passed.

Under `_work/review/kept/Cooldowns/`, compare `Cooldown-opening-6.png` and `Cooldown-opening-8.png` for Howl going from one turn left to ready and Moon rush dropping from three to two. The log `installed-opening.log` confirms Howl cast again. See `Cooldown-opening-7.png` for Rally and Worldsplitter at two beside a ready Last Bastion. Timed passive rests, silence, provoke, physical Android touch and player review remain unverified.

## Original media installation

**1 January 2027 · Windows, Godot 4.6.3 .NET.** Installed the two media-v1 ZIPs into an empty directory and verified all 408 files against the release inventory. The 43 paintings, 364 WAV files and effects index matched the current local manifest. The separate archive holds seven earlier paintings and 80 retired voice clips. The normal installer ignores it.

With the clean files and the locally extracted font, the packaged client rendered the painted Southshore opening with captions and Skip intro. Its sound tour read 5,205 keys across 712 casts and 1,520 member slots. See `_work/media-release-v1/intro-full.png` and `sound.log`. These checks used dummy audio. They do not establish listening quality or Android performance. The release excludes the client-derived Mara texture, UI click, background track, other client data, test overrides and saves.

## Title screen and launcher

### Separate opening skips

**1 January 2027 · Windows · C3, F6 and W11 in part.** The packaged opening tour used disposable seed 173. Skip intro reached Northshire Abbey at beat 1, which survived a save round trip. Skip cinematic reached the assembled trio at beat 6. The three starters, six Arcane scrolls, summon count and summon seed stayed intact. Using Back twice on journal replay returned to the trio and left the serialized profile unchanged on return to the journal. The run also passed the seven Elwynn stages and entry to Westfall. Reviewed the buttons in Call-pass.png, Call-guard.png and Call-skip-intro.png beside opening.log in `_work/review/kept/OpeningSkips/`. The packaged title tour passed. Physical Android input and player review remain open.

### Title music and startup

**Title music · 1 January 2027 · C3, F6 and W11 in part.** A pending prologue used to defer the camp theme even while the title was visible. Repeated the same Windows fresh launch at 30 fps with an isolated empty profile. The first 100 frames went from digital silence to −48.42 dBFS RMS. The packaged title tour with effects off checked the player on Continue, in camp, on a fresh Begin, paused for the prologue and playing again after leaving it. With both settings off, all 99,200 stereo frames were silent. Use Godot movie output with `-- --tour title --sound off`, then add `--music off` for the muted check. Dummy output alone skips the player assertions. See `_work/review/kept/Title/audio/` for levels.txt and the before, after, transition and muted logs. Godot reported its Android shutdown diagnostic at export and an ObjectDB warning on the forced 100-frame exit. Both normal tour exits passed. These are offline mix checks. Speaker listening and physical Android testing remain open.

**1 January 2027 · Windows · F6 and W11 in part.** Tested Godot 4.6.3 .NET, OpenGL compatibility on Quadro RTX 4000, working tree based on 406e4c1. The client built with warnings treated as errors. All 150 .NET tests passed. The Windows export completed with the known Android editor shutdown diagnostic. The packaged game passed the title and library checks.

Run `./tools/verify-war.ps1 -Release -Tours title,library`. The title tour uses disposable seed 173. A click reached camp, Enter opened the prologue and a click resumed beat 4 with three starter units. Exit reached shutdown. See `_work/review/release-title.log` and `_work/review/release-library.log`. The ordinary launcher also reached Begin in an isolated empty user directory and quit without writing a profile.

Local evidence in `_work/review/kept/Title/` includes `Fresh.log`, `export.log` and two captures launched via `.play.cmd` from another directory. Reviewed `Windows.png` at 1280×720 and `Fallback.png` at 960×540 with just the map and font. Removed the square around the crystal and checked both backgrounds. The game kept its existing save path. Full interruption and reload coverage, physical Android input and performance, and player review remain open.

## Stage-clear theme

**29 December 2026 · Windows · In review.** [Checklist](../ONGOING_SPEC.md#current-evidence-and-review-boundary) F4, C4, R3, R4, R8 and W10 in part. [Listening plan](../tools/sound/BATTLE-REVIEW.md#stage-clear-revision) · [Mix](../tools/sound/battle.py) · [Music and effects](../godot/scripts/BattleAudio.cs) · [Rewards](../godot/scripts/Rewards.cs). This revision replaces the earlier title, repeat, star and drop sounds described below. Local evidence lives in `_work/review/kept/StageClear/`. All playthroughs used disposable progress.

**Direction and listening.** The supplied gameplay clip moves from combat into a buoyant orchestral phrase at about 4.5 seconds. Nico asked for a little more weight. Sound generated a new four-second theme. The first take felt light. The selected take gives the brass a lower foundation and holds the final chord. A drum and banner mark the title. The party cheers and a second drum reinforces the chord on first clear. Repeating keeps the tune 2 dB quieter. Wooden taps still competed with it, so each earned star gets a short brush of cloth and hide. Paper replaces the coin noise and a rare drop adds a latch and a low drum. The level sound sits under the tune. Music controls the theme and the score drops 19 dB under it. Sound controls the separate accents.

**Picture and timing.** Watch `Victory.mp4` for eight seconds from the last attack through the first reward screen. `Party-Victory.wav` and `Party-Victory.mp3` isolate the first-clear mix from the installed bank using the recorded frame offsets, without the battle score. In `First.log` the title and phrase start on frame 1,381, stars at 1,388, 1,393 and 1,399, drop at 1,405 and level at 1,408. The 3× replay starts on frame 485 with the same spacing. Reviewed both at 30 fps and listened through the return of the score. `Raid.log` has one prize and no stars. `Skip.log` has no late stars or loot and the test checked the score reset. `Effects.log`, `Score.log`, `Silent.log` and `Loss.log` cover separate switches, fully silent output and defeat alone. All eight recordings decoded. The highest sample peak across them was −1.12 dBFS. See `check.log` for offsets and levels.

**Regression and limits.** `install.log` shows eight changed events out of 5,205. All 5,197 other clips matched the preceding bank byte for byte, including Worldsplitter. `Coverage.log` checked 712 actions and 1,520 member slots. `Rewards.log` passed first equip, XP, skip, repeat, raid, defeat and inventory cases. `Batch.log` confirms 20 low-power wins and 20 drops. No real-time device measurements follow from these offline recordings. The three Windows exports share managed client hash prefix `BD5C2D7C5DE5`. The editor reported its Android shutdown diagnostic after export. The packaged Windows runs passed. The .NET suites passed 128 game, 17 pack and 5 format tests. All 11 sound tests and the repository guard on the existing index passed. One- and two-star recordings, player approval and Android hardware playback remain open.

## Live battle sound

**29 December 2026 · Windows.** [Checklist](../ONGOING_SPEC.md#current-evidence-and-review-boundary) W5, W6, W10, C4, F4, R3, R4, R7 and R8 in part. [Listening plan and references](../tools/sound/BATTLE-REVIEW.md) · [Offline mix](../tools/sound/battle.py) · [Runtime](../godot/scripts/WarSoundBank.cs) · [Results](../godot/scripts/BattleAudio.cs). The ordinary game, phase 1 and first-call exports use the same managed client, SHA-256 prefix `9EA9E84A4A46`. The normal profile, save format, rewards and combat rules are unchanged. All captures use disposable accounts.

**Sources.** The five pilot casts keep their masters. The other 707 use 188 prior cast recordings, 128 same-action dry recordings from Spellcraft and 391 new dedicated recordings. The new material and reward sheet supplied 44 more takes. The 435 ElevenLabs sound effect receipts total 898.493475 credits. Sound supplied a 3.6-second original fanfare. Local private media only. The PCM archives grew from about 126 to 798 MiB. The client reads individual clips on demand. The old bank still has the unsuffixed hit and single-result paths. Rebuilding from private inputs is described in the [sound guide](../tools/sound/README.md#live-battle-sound).

**Pack and timing checks.** Local evidence in `_work/review/kept/BattleSound/`. See `installed.log`, `levels.log`, `metrics.json`, `Sound.log`, `ReleaseSound.log` and `CampaignSound.log`. The checker read 5,205 non-silent clips with 712 different impacts per speed. All 39 pilot clips matched the previous pack byte for byte. The runtime checked 1,520 member slots and twelve boss actions at three speeds against the actual normal and signature-camera timings. The first timing check incorrectly counted the pilot’s 640 ms ring past contact as a late arrival. The corrected test allows exactly that overlap divided by speed on those five casts. In the 707 reworked actions, first 100 ms RMS ranged from −20.82 to −14.33 dBFS. Every impact crossed the onset threshold in the first two 10 ms windows. Fold-down lost at most 4.01 dB. These are digital measurements.

**Listening and pictures.** Compare `Before.mp4`, `Opening.mp4`, `Double.mp4` and `Repeat.mp4`. The last three show the same 12-action Northshire win at 1×, 2× and 3×. The old clip and the two fast runs omit the score. `Battle-Sound.mp4` is the final 19.7 seconds of the 1× run with the score. `Sampler.mp4` covers Sunder, Fang, Mend by two casters, Cutlass Fall, a Last Bastion proc, Overload, Herd Call, Last Rampart, Pack Ambush, Worldsplitter and Arugal’s Curse. The eleven active attack callbacks in `Sampler.log` landed within a frame at 30 fps. The passive played at its trigger. Adjusted the skill click, shortened the Rally buildup to its 1.05-second contact, separated the bodily strike from the breaking material, replaced the repeated support bell and removed a hiss covering Mend. Checked the revised sample again. This is a live audio check. Individual Spellcraft visual reviews and player approval remain separate.

**Results.** `Opening.log` records the title and fanfare at frame 1,381, stars at 1,388, 1,393 and 1,399, and loot at 1,405. `Boss.mp4` shows a one-turn boss win. `Raid.mp4` contains five waves, the title and prize without campaign stars. `Repeat.mp4` uses the shorter repeat cue. `Defeat.mp4` has the loss cue alone. `Skip.mp4` stops the reveal before any star with the background level restored. `Score.mp4` retains music and fanfare alone. `Mute.mp4` has zero signal. `film-check.log` records unclipped output, with the highest sample peak at −1.12 dBFS. All twelve MP4s decoded. `Rewards.log` covers grants, first equip, skip, defeat, raid and full storage. `Batch.log` reports twenty low-power wins and twenty drops. The latter two regression runs used the same client before the final support mix correction.

**Source checks and limits.** The solution passed 128 tests, workflow passed 5, visual tooling passed 53 and sound passed 10. The catalogue and repository guard passed on the existing index. The Release extractor built with a NuGet metadata warning, and the client built cleanly. Exports finished with the editor's Android shutdown diagnostic. The packaged audio checks passed. Unverified items include individual listening for every live key, one- and two-star films, Android hardware playback, latency, storage and device performance. Status remains in review.

## Source checks for 29 December 2026

A clean export of the staged files passed all 150 .NET tests across Game.Core (128), PackBuilder (17) and WowFormats (5). The Godot client built with warnings treated as errors. The Release extractor, RosterMap, ArmorScan and three-bodies built without warnings. The [catalog check](../scripts/game-catalog.py) covered 100 families, 817 paintings, 25 routes and 273 scenery IDs. The [repository guard](../scripts/repository-guard.py) checked the index and reachable history, including the reviewed art and screenshots.

Run the [source checks](../INSTALL-AGENT.md#3-run-source-checks) and the two additional suites below from the repository root with the Python dependencies installed.

~~~powershell
python -m unittest discover -s tools/roster-map/design/visuals
python -m unittest discover -s tools/sound
~~~

All 64 Python tests passed in the review workspace. The clean export passed 63 and skipped the 16-spell picture comparison because its private examples stay local. The 236 spell keys from the merged routes and first family matched the old local assignment list. The review now checks these keys without the private CSV.

This check covers source and build readiness only. U7b through U7d and W6 remain in review. No new playthrough, spell approval, media extraction, Android package or device measurements were part of this check. Links under `_work` and `outputs` refer to local evidence. Older review folders may have a different name from the default `outputs/roster-map`.

## Adventure menus

**24 December 2026 · W8, W11 and parts of G2, R2, R6, W7 and W12.** [Product rules](PRODUCT-SPEC.md#world) · [Scenario and navigation](../godot/scripts/Adventure.cs) · [Atlas and raids](../godot/scripts/WorldCharts.cs) · [Dungeons](../godot/scripts/DungeonMenu.cs) · [Sanctuaries and challenges](../godot/scripts/Challenges.cs). The local Windows build is in `builds/adventure` with PCK digest starting `82EBBBEF4487` and client DLL digest starting `DE1583F91B95`. Launch `Try Adventure.cmd` for an in-memory account with 98 Normal clears, all seven Normal raids open and Shadowfang B12 available. The executable without preview arguments uses the ordinary save.

**Rendered navigation.** [Adventure tour](../godot/scripts/AdventureTour.cs) with seed 173, Godot 4.6.3 .NET, Windows Quadro RTX 4000 compatibility renderer, fixed 30 fps and dummy audio. The release passed in 1280×720 and 960×432 windows. The latter produced a 768×432 game viewport with the project's fixed aspect ratio. Tested the first stage marker, the stage list lock, one 14-star claim and an attempted duplicate, Stories, both continents, a later region and Continue. Checked drag without selection, wheel to the last dungeon, return from party selection to B10, all seven raid sites, the Normal and prior-tier gates, squad return, Water Sanctuary, Arena, tower, world boss and return to camp. The [journey](../godot/scripts/WarFight.cs) cleared the first battle. The [floor test](../godot/scripts/DepthTour.cs) used the retained earned profile, cleared Shadowfang B12 over four waves, inspected stats, returned to B12 and selected Hell in Scenario. The [menu tour](../godot/scripts/MenuTour.cs) also passed. Final release game logs contain no errors or warnings.

**Visual corrections.** Routed the last Elwynn leg below stage four, covered the map seam under the list, separated the Blackrock labels, moved Arugal below the heading and reframed the dragons and the wide Temple model. The first Windows export showed flat rectangles under the bosses. The [presets](../godot/export_presets.cfg) omitted 326 shader resources including both ground marker shaders. Included the project shaders and their shared includes, re-exported and reviewed the corrected frames. The exporter itself logged an Android ADB shutdown setting error at exit after saving the Windows pack. The package ran successfully.

**Evidence.** Local `_work/review/kept/Adventure-1280x720` and `Adventure-960x432` hold `release-adventure.log`, `Adventure-region.png`, `Adventure-atlas.png`, `Adventure-dungeons.png`, `Adventure-raids.png`, the other six boss views and the sanctuary and challenge screens. See the larger folder for `Preview.png`, `release-full.log`, `release-depths.log`, `release-menus.log` and the Ladder captures. Reproduce the navigation test with `./tools/verify-war.ps1 -Tours adventure`. Separately, 126 core tests, four workflow tests and the catalog check passed. No save schema or progression changes. Player review, exhaustive geography and source-link review, touch and Back on a physical Android device, safe areas and measured performance remain open.

## Spellcraft visual review

**Phase 6 · U7b–d and W6.** [Reproduction and evidence guide](../tools/roster-map/design/visuals/README.md) · [direction and shelf checks](../tools/roster-map/design/visuals/register.py) · [timing and capture tour](../godot/scripts/SculptTour.cs) · [offline listening queue](../tools/sound/README.md#spellcraft-sound-pass).

The local design join covered 150 families, 750 members, 2,280 placements and both forms. It found 997 keeps, 13 scaling checks, 31 contact checks, six restagings, 468 replacements, 760 new placements and five initial Scarlet studies. Each signature has a separate key and written motion. Of the 750 signatures, 261 lead with magic, 181 with physical action, 161 combine magic with a subject, 110 lead with an object and 37 use an existing subject. The shelf holds 325 already shelved subjects including the organ and wrist prototypes, 259 displaced selections still available to current kits, 863 superseded compositions and 313 superseded drawings. All 1,760 parked entries retain source references. Four boss subjects remain reserved separately. No shelf entry is proposed for use.

The Windows build completed with zero warnings or errors. The compatibility renderer on a Quadro RTX 4000 recorded 1,309 silent masters at 20 fps. The gallery substitutes the local sound versions where available. The [reel](../tools/roster-map/design/visuals/reel.py) retains 72 frames per cast and two stills at approach and contact. An additional Lucienne film shows interruption. The 1× and 3× headless tours completed 1,309 keys at 5 fps. See local `_work/review/kept/Spellcraft` for Timing.log, FastFinal.log, reel logs and GiantFast.log for the final eight revised cases. Chrome passed the 1,350 and 375 CSS pixel checks for search, proxy labels on the revised families, filtering, opening frames, navigation, synchronized playback, half speed and shelf count. These runs check execution. They do not measure device performance.

The [motion comparison](../tools/roster-map/design/visuals/motion_review.py) decoded 94,248 frames. 100 casts had a nearest motion match at 0.89 or above, covering 57 distinct pairs and including 15 of the 213 natural 5★ signatures. [Frame comparison](../tools/roster-map/design/visuals/compare.py) flagged 73 pairs at the broad threshold and none at 0.965 or above. The gallery combines these closer pairs with motion and 45 vocabulary matches. Caster motion alone can dominate these tests. Check synchronized playback before closing a similarity flag. The comparison covers the whole battlefield. It is particularly sensitive to camera movement.

**Pair review.** In the first renders the Harvest Reaper obscured the weapon and the Hive Oracle's two gold attacks read as similar marks on the ground. The [preview spacing](../godot/scripts/Valley.cs) now gives the piston room and curves the approach of the flywheel. [Blinding Eye and Royal Decree](../godot/scripts/SculptedOracle.cs) now use a suspended iris with branching rays and a jade tablet that turns and stamps. See clips 505, 507, 563 and 565. The first [Summit Dive](../godot/scripts/SculptedSummit.cs) cropped a wing. The revision lowers the flight path and lifts the camera. Winter Lock arrests a turning wheel and uses the Frost Wyrm's local 16033 body in place of the Peak Drake. Compare clips 771 and 1088. Conditional outcomes in these studies are examples. Check the target list, successful thefts and slow prerequisite against combat before promotion.

**Revision evidence.** The [loft tool](../godot/scripts/SculptLoft.cs) builds geometry from [854 individual drawings](../tools/roster-map/design/visuals/forms.psv). Twenty-nine of those have separate staging methods, including [Sunwell](../godot/scripts/SculptedWells.cs) and [Pale Breath](../godot/scripts/SculptedFrostline.cs). [Anchor Blow](../godot/scripts/SculptedBreakers.cs) carries a forged anchor through an extended windup, impact and extraction. The first revision used two breakers and a chain on [Mooring](../godot/scripts/SculptedMooring.cs). The player still found the pair underwhelming for a 5★. Preserve 51-Mooring and 52-Anchor as evidence of that rejected direction. The next study gives the signature its own [camera move and shackled creature](../godot/scripts/SculptedUndertow.cs) and [whirlpool](../godot/shaders/drowned_gate.gdshader). The basic has a shorter push in. At 3× both retain the static battle camera. Review corrected a camera step caused by an integer tween start, the top crop on the cuffed arm and the waves competing with the target. The conditional shield stays out of the initial cast. See gallery clips 1133 and 1136, plus 53-FromBelow, 54-Anchor and 55-HighSpeed in the kept directory. All eight Sea Giant previews used the local 4945 body in the latest reel. Its native skin is provisional. The Cliff Giant remains a fallback for machines without the local file.

**Staging follow-up.** Compare the [plans](../tools/roster-map/design/visuals/signature-direction.md) to films 308, 905–906, 947–948, 1025 and 1134–1135, 1137–1140. The [party spells](../godot/scripts/SculptedTides.cs) initially hid the outer pipes and put the moon too close to the party. Recheck their delayed pieces in local time. Their nearest motion scores are now 0.720 and 0.507. The [ship](../godot/scripts/SculptedShipwright.cs) sends only its lantern back. The [chain locker](../godot/scripts/SculptedLocker.cs) pays out in opposing directions. [Deep Anchor](../godot/scripts/SculptedMoorings.cs) heaves stone up on a jet and Weigh Anchor pulls its tether through a [wind funnel](../godot/shaders/windlass.gdshader). The shared camera still makes Oros and Drel a 0.953 match. The subjects diverge visibly in the synchronized films. Leave the framing comparison open. [Chimaera](../godot/scripts/SculptedFork.cs) sends horned jaws on separate paths and distinguishes slow from freeze. [Rotor Rush and Strip Rivets](../godot/scripts/SculptedRivets.cs) fell from 0.981 similarity to 0.800 after separating the returning blade from the piston and correcting Rotor Rush to two contacts.

The [study model plan](../tools/roster-map/design/visuals/study_bodies.py) supplied 25 additional models for 200 recaptured casts. The next capture replaced stand-ins in another 138 films using 13 humanoid and five expansion displays. See the local reel logs and the gallery's loaded rig labels. Corrected the black multiply layer on four bodies, added the missing [Wisp heart](../godot/shaders/wisp_study.gdshader) and allowed extra melee reach on nine bodies. Compare local SizeReviewA–C with the new reel. Confirm weapon fit, variant skins and actual contact again before production. Chrome filtering found 213 five-star signatures and correctly isolated Groll from the four 4★ Ogre Magus siblings. Shared skills retain per-member grades.

**Open.** The gallery counts 441 retained casts, 327 individually built studies and 541 drawn casts sharing animation routines. Rule 11 player review, rule 17 individual motion and depth, rules 33–34 scale, impact and framing, final appearances including the remaining five proxy families, live skill and AI behavior, both forms in battle, status and HP synchronization, full sound coverage, Android and device performance remain open. R8, W7, W9 and W11 remain open for progression, preparation, collection and in-game interface checks. The review gallery is an external tool.

### Verification before player review

The [ten tests](../tools/roster-map/design/visuals/criteria.psv) cover intent, entrance, formation, travel, impact, exit, recovery, identity, sound and speed. For U7b–d and W6 use the [procedure](../tools/roster-map/design/visuals/README.md#before-showing-a-spell) and [revision check](../tools/roster-map/design/visuals/verify_cast.py). A missing plan, a failure or incomplete evidence blocks the preview. [Negative tests](../tools/roster-map/design/visuals/test_verify_cast.py) cover a missing step, failed step, changed evidence, missing brief, missing sound and incomplete or errored Earth Warden body results. Indexing the most recent branch capture per slot once per review run produced an identical 13,090-row CSV to the per-cast search. A partial recapture requires its own current log. Chrome at 1,350 and 375 CSS pixels showed 593 ready previews, ten passes under Last Appeal and 716 casts still needing an exit check. The [inspection notes](../tools/roster-map/design/visuals/cast-checks.psv) cover all 327 individual studies and 266 retained keys including the [hunt](../godot/scripts/SculptedHunt.cs) and [vault](../godot/scripts/SculptedTreasury.cs) sequences. SQLite and CSV contain ten rows per key. The [Frostsaber](../godot/scripts/SculptedSnow.cs) recheck used an enemy fall for the scent trigger and a marked target for the flying fang. The [Tauren Shaman](../godot/scripts/SculptedPrairie.cs) study holds each totem through the end of the reel, at all three speeds. Spirit Rain used the local Renew impact emitter 0 on three allies. See films 846–854 and 981–988, especially the terminal frames and the KIT lines in the second reel log. For the [Jungle Tiger](../godot/scripts/SculptedJungle.cs) and [Laughing Hyena](../godot/scripts/SculptedCackle.cs) check films 855–872. Rip Cover uses the battle stun spiral after the second claw, Running Leap clears the other soldier and Pack Frenzy waits for the second bite before the retreat even at 3×. The two healing streams in Split the Spoils end on the caster and the most injured other ally in the surviving-target example. See films 828–836 for the [Cave Trogg](../godot/scripts/SculptedQuarry.cs) recheck. Parenting to the hand socket corrected the club lag during fast approach and withdrawal. The counter rock now falls on the attacker after the first wound. In films 837–845 the [Flamewalker](../godot/scripts/SculptedKiln.cs) uses the local 116 impact on the frozen guard and 133 on the [lava breach](../godot/shaders/lava_track.gdshader). The hot pour strips before contact. The two steam vessels show two lights apiece without dealing damage. The burning wick takes the outer lane and leaves one charge. See 0837-0846 and 0844-0845 in the three local reel folders. Films 766–770 and 773–775 show the [Peak Drake](../godot/scripts/SculptedRidgeline.cs) recheck. Moving the glass ahead of the muzzle freed the face. See [Berserker](../godot/scripts/SculptedBloodwork.cs) films 820–827 for the wider melee spacing, the return to the caster in Battle Feast and the lash now clear of the ground. PassiveOff1–3.log in the local evidence folder show Murg, Valthok, Drazel, Tazjin, Grendel, Hemlock, Galeheart, Dorvian, Yew, Lumi, Vezara, Galerock, Burr and Veil suppressed together with Kharzul still playing.

The [alternate captures](../tools/roster-map/design/visuals/README.md#conditional-casts) for [Alpine Wendigo](../godot/scripts/SculptedAlpine.cs) films 812–819 and [Thorn Lasher](../godot/scripts/SculptedBramble.cs) films 803–811 are under the local branches folder. Compare the shortened three-speed Summit Blow landing without its bonus, the returning whip after the shield comes off, the two versus one dose result on Thorn Rain, the cleanse before the awakened nectar heal and Catchweed with or without a successful theft. The off branch leaves the pitcher closed and silent. See check-Hemlock.log and the [per-test notes](../tools/roster-map/design/visuals/cast-checks.psv). [Tempest](../godot/scripts/SculptedWeather.cs) films 794–802 separate the critical third lance from the two primary hits and the awakened return after a kill. Compare branches/off/0800 and branches/awakened/0801 by film number. [Scale Warden](../godot/scripts/SculptedPhalanx.cs) films 785–793 include the repeat grip checks in Close785, Close790 and Close793. The first fork now reaches both guards, leaves the broken rim on one and strikes again before retreat. Compare branches/off for the plain pike, branches/resist for the intact guard and branches/awakened for cleansing before Closed Ranks. See check-Belrak.log.

Films 776–784 show the [Sapling](../godot/scripts/SculptedSapling.cs) revision with leaf stems fixed to the base and an awakened shield following revival. Films 757–765 show [Hatchling](../godot/scripts/SculptedHatchling.cs). First Flame now keeps both ends of the [breath](../godot/shaders/hatch_fire.gdshader) in frame. In Wing Dust, compare the falling gauge and its missing tick in the resist branch. See check-Yew.log, check-Oxi.log and Test761–763.

The [Flame Channeler](../godot/scripts/SculptedChanneler.cs) recheck covers films 747–756. Compare Close750 to R2Test750 for the visible ink and R2Test755–756 for the white strike after the shield falls and the [mirror](../godot/shaders/channel_heat.gdshader) return clear of the bystander. The awakened Searing Line capture shows two broken guards, two cuts and one gauge rise. See check-Vezara.log and the off, resist and awakened folders.

[Bog Giant](../godot/scripts/SculptedBog.cs) films 729–737 use a [breaking wave and paired drains](../godot/shaders/mire.gdshader). Compare the single, off and awakened versions of Drowning Blow with the two-return base. The wet fist now clears the other guard, and the spores open below the top frame edge. The failed observations remain in the [inspection notes](../tools/roster-map/design/visuals/cast-checks.psv). See check-Peat.log and the 0729-0747 reel logs.

[Ancient Protector](../godot/scripts/SculptedHeartwood.cs) films 718–719 show the corrected melee spacing and Guard's softer wood resonance. Compare FirstOak0718.mp4 and FirstOak0719.mp4 with the final pair. In branches/resist, Rend loses the penalty while keeping its single hit. In branches/awakened the wheel grants three extra shells. See HeartwoodListen1–3.log and check-Guard.log. Films 720–722 add [Forest Cry, Branch Swipe and Sheltering Bough](../godot/scripts/SculptedOverstory.cs). The [squirrels](../godot/scripts/SculptedHandCasts21.cs) keep their fur color across elements, the club reaches the single guard and the bough now grows beside the wolf before folding overhead. Compare FirstOak0720 and FirstOak0722 with the revised films. The off branch of 722 shields the lone caster, while the awakened branch adds a bright band around the wolf. See check-Aegis.log.

[Films 723–728](../godot/scripts/SculptedOldGrowth.cs) finish the Ancient Protector preview. Compare FirstOak0723–0728 in the local evidence folder. Lowering the near staves frees the smaller allies in Barkskin. The rolling soil in Root Tide precedes the sharp crest. Sunlit Grove keeps both warded bodies in view and Last Acorn plants clear of the caption. Compare the off films for 725–727 and the resisted challenge in 728 against the [sound branches](../tools/sound/spellcraft.py) at all three speeds. See check-3.log and the [failed and revised observations](../tools/roster-map/design/visuals/cast-checks.psv). Guard expiry and a later lethal hit on the planted ward still require combat tests.

#### Equipped weapon review

U7b–d and W6. The [Bandit exchange](../godot/scripts/SculptedHighwaymen.cs) also covers [thirteen more melee studies](../godot/scripts/SculptedArmory.cs). The starting weapon must be visible from battle distance. It folds into the light over the hand while the attack weapon grows and returns as that weapon recedes. The Trogg keeps the club throughout Belly Slam. Compare 48, 52, 54, 630, 634, 638, 785, 790, 793, 828–830, 833 and 834 with the earlier BeforeGrip films in the local Spellcraft evidence folder. The first Scale Warden correction still hid the mace against the leg. Changing the base spear missed the actual 8310 body. The [revised grip](../godot/scripts/SculptedWardenGrip.cs) angles its mace beyond the shoulder for these three previews. Compare LowGrip0785, LowGrip0790 and LowGrip0793. Other outfits and live scaling remain separate.

Rechecked the [films and sounds](../tools/roster-map/design/visuals/cast-checks.psv) at all three speeds including the resisted or conditional versions of 48, 52, 54, 630, 634, 638, 785, 790 and 793. Sunder and Spear Line drop the armor crack on resist. The [playback probe](../godot/scripts/SculptTour.cs) with `--grip-test yes` restored visibility and scale on all 15 equipped examples including the Bandit in GripProbe1.log. It removes a test stage mid-draw and repeats the exchange on the same fighter, checking again after normal recovery. It exercises the attachment callback separately from a full interruption or consecutive casts in live combat. Those live tests and player review remain open.

### Sound judged by measurement

On 22 December the owner asked for the remaining casts to be finished without their listening to them, with the agent judging whether each passes. The agent cannot hear. [measure_spellcraft.py](../tools/sound/measure_spellcraft.py) compares each mix at 1×, 2× and 3× with the range covered by casts that had already passed: first sound, contact against the approach and the whole cast, tail, cut ending, peak and loudness. Every conditional mix must differ from its base. A figure outside the range is a failure. This cannot show whether a sound is pleasant or suits its subject. Observations judged this way begin **Measured, not heard**.

### Rule 58 screening of the lead's share

U7b–d and W6. Nico set [quality rule 58](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells) on 22 December, while the lead was building: the object itself must look magical. It was written only in agent Two's copy, so the lead's casts were built and passed without it. **All 243 have since been judged on it**, 128 in [a first pass](#magical-material-and-ground-for-the-leads-128) and 115 in [a second](#movement-ground-and-material-for-the-leads-share).

A first look on 23 December at two frames per cast found **128 plain props, 45 unclear and 70 that look enchanted**. The [list](../tools/roster-map/design/visuals/rule58-screen.csv) gives every cast and marks the ones since rebuilt. The frames are kept in `_work/review/kept/Spellcraft/Rule58`. Forest Grell, Cloud Serpent, Clockwork Walker, Cliff Giant, Treant and Timbermaw were weakest. Brine Hydra, Plague Walker and Human Wizard held up best. This was a screening at normal size. The rule's own test hides every glow, ring and spark, and has not been run.

The ten checks do not ask this question. For the lead's 243 casts `verify_cast.py` now does. For every other cast a ready count means ten passes, not a pass on rule 58.

### Magical material and ground for the lead's 128

U7b–d and W6. Nico asked on 23 December for all 128 plain props to be rebuilt, then pointed out that they rose from and sank into bare turf against [rule 1](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells). Both are done. **All 128 pass the ten checks, rule 1 and rule 58 on their current version.**

- **Material.** Each cast has its own design in the `Enchanted*.cs` files. The object arrives dark, light travels through its grain, seams or veins as the spell gathers, and leaves it when the spell is spent. Solids stay solid.
- **Ground.** 115 casts open a ground of their own in the `Ground*.cs` files, such as a grave, a hot pit, an iris or a pool. It opens before the body, falls dim while the body stands, wakes to take it back and shuts after it. The other 13 never touch the turf and [say so](../tools/roster-map/design/visuals/lead_matter.psv).
- **Coverage.** The headless audit found 4,673 moments where a body appears or vanishes at the turf. 4,270 are inside an open ground, 395 are small bits outside one and 8 are larger parts left outside on purpose. Those 8 are Conradin's leaf spring, Torvald's critical cut, two chips in Mischief Dust and three ruff quills of the Plainstrider's first strike.
- **Judging.** All 128 were viewed on film at 1×, 2× and 3×, with 133 conditional films, and held against Human Wizard's Spark. Each has a hand-written note and a still with the ground hidden in `_work/review/kept/Spellcraft/lead-matter`. The [gate](../tools/roster-map/design/visuals/lead_matter.py) blocks a cast if its material, ground, still or judgement is missing or out of date, and has [its own tests](../tools/roster-map/design/visuals/test_lead_matter.py).
- **Corrected on review.** The first grounds stayed as bright as the object and swamped it, so all now dim. Ogg's scrap bundle appeared in the air and now rises through an iris. The fires under the friends in Roasting Spit were too large and are now embers.
- **Sound.** Motion and timing did not change. All 3,325 sound files are byte for byte the same. [Measured, not heard](#sound-judged-by-measurement). Flintlock, Brace and Dreadlord's first strike miss one limit at 2× or 3× by 0.01 s or under 0.5 dB. Their notes say so.

The earlier version of the films and records is kept in `_work/review/kept/Spellcraft/before-enchant`.

### Movement, ground and material for the lead's share

U7b–d and W6. On 23 December Nico asked for the other 115 as well, and said the fights look passive because so few casters go up and attack. [Rule 9](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells) now asks most attacks to leave their place. **All 175 changed casts pass the ten checks on their current version**, and the lead's 243 pass rules 1 and 58. The full check finds 836 of 836 finished casts ready.

| Casts aimed at a foe | Total | Left their place before | Now |
|---|--:|--:|--:|
| Lead's 243 | 176 | 60 (34%) | 139 (79%) |
| Earlier 593 | 413 | 143 (35%) | 171 (41%) |

- **Movement.** 107 casters have a way of their own in the `Roads*.cs` files: 79 in the lead's share and 28 dragons from the earlier families. They run in, stalk, leap, charge through, dive, tunnel or step through a door of light, or they cast from the middle or from the air. Dragons lift off, breathe down on the foes and glide home. [CasterRoads.cs](../godot/scripts/CasterRoads.cs) lays the way over a finished cast. Its contact and length do not change.
- **Still standing.** 37 of the 176 stay home: rifle shots, long bolts and spells whose subject stands beside its caster. 242 of the earlier 413 also stood after this pass and were taken up [in the next one](#ground-material-edges-and-movement-for-the-earlier-593). This page first said 262 and 151, from a flag in the code. Following each body on a headless run corrected them. The 171 includes 11 that run could not measure.
- **Material and ground for the 115.** 65 have new light in their material and 78 open a ground of their own, both in the `Kindled*.cs` files. The other 50 keep a material that already held up. The 37 without a new ground hang in the air, are thrown or worn, or bring their own water. The [record](../tools/roster-map/design/visuals/lead_matter.psv) says which for each cast.
- **Judging.** All 175 were filmed at 1×, 2× and 3×, with 166 conditional and no-trigger cases, 1,023 films in all. Each was viewed at several moments of every speed. All 525 headless playbacks passed. No two of them look alike. The highest motion score is 0.92, for Searing Line and Wing Dust, and comes from the camera move they share. Sound was [measured, not heard](#sound-judged-by-measurement). The three .NET suites passed 147 tests.
- **Corrected on review.** Halden's fire pit hid half the near side and is now a ring of small burning mouths. The graves in Guard looked like gold logs twice and are now black with a gold rim. Bertram's flat blue puddle is now a lit moat. Maud's pool was a size too wide. Scruff, Gnaw, Septic Touch, Gust, Pelagos and Kuul had their ways changed so that the caster is seen or does not spin round. The notes gave the moment a ground begins to close as the moment it has shut. Every such note, including those of the first 128, now gives the later time, 0.34 s on.
- **Not covered.** These are preview casts. Battle still plays its own builders for shared kinds, so the new ways, grounds and materials are not in live fights yet. No Android measurement. Landings have no sound of their own beyond the existing impact.

The version before this pass is kept in `_work/review/kept/Spellcraft/before-roads`.

### Ground, material, edges and movement for the earlier 593

U7b–d and W6. On 23 December Nico asked for a review of every cast that no pass had touched, and for magical energy that blends the hard edges of objects, "sometimes!". All 593 earlier previews were looked at against rules [1, 9, 58 and 59](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells). **561 changed and pass the ten checks on their current version.** The other 32 were already made of light, water or flame and stay as they were. The full check finds 836 of 836 finished casts ready.

| Earlier casts aimed at a foe | Before this pass | Now |
|---|--:|--:|
| Go up to the foe | 134 | 238 |
| Cast from part of the way | 8 | 119 |
| Attack from the air | 18 | 53 |
| Stand still | 242 | 3 |
| Total | 413 | 413 |

The first column also has 11 whose way could not be measured. Every number comes from [following the caster's body](../godot/scripts/HallowedWork.cs) on a headless run, with `--probe-caster`.

- **Movement.** 251 casters have a new way: a run, a leap, a charge, a dive, a tunnel or a few steps to the middle. The three that stay are Deep Roots, whose tree is rooted by its own spell, Mooring, whose caster holds the chain from home, and Territorial Roar. Its caster Grond does walk out on film. The probe starts too late to see it.
- **Edges.** 546 casts have energy on the edge of their conjured bodies: flame, frost, smoke, static, motes, bloom or tide. Some bodies made of cloud, water or spirit have no hard surface left. Nearly every cast keeps something crisp, such as steel, bone, worked stone or a carved tool.
- **Material and ground.** 309 have new light in their material. 51 open a ground of their own. The rest that rise from the turf already had one.
- **Edges compared.** Agent Three found bodies listed as soft that had never changed, so all 547 designs here were filmed again with the energy on and off (`--crisp-edges`) and measured frame by frame. The 105 with the smallest difference were looked at side by side. Closed balls and drums do change here, because the wisps sit on a grown shell around the outline. Three casts had no edge at all, since the parts they named are light and have no outline: Glacial Teeth, Lava Track and Pack Frenzy. Half of Royal Decree was missing for the same reason. Another 18 were too small or too faint to see in daylight. 21 now have [a new edge](../godot/scripts/HallowedRelit.cs) that shows. Pack Frenzy is light all through and stays as it is. The edge on Stampede is still the faintest, because it lies flat on the turf. All 21 were filmed again in every version at the three speeds, viewed and recorded.
- **Straight cuts.** A sheet of light that faces the camera is cut in a straight line where it meets the turf. A scan of all 836 films flagged 49, and most were shadows, gauges and rocks. 13 casts showed it plainly and now [thin out over the turf](../godot/scripts/HallowedFeather.cs), among them Molten Ward, Searing Wind and Frozen Haul. The scan is quiet on those lights now. Two small dust puffs, in Fatal Stride and Firecracker, still show a faint line when magnified. The addition is in [rule 57](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells). Frostsaber's Pounce also lost its last plain white blocks.
- **Judging.** Every changed cast was filmed at 1×, 2× and 3×, with its awakened, resisted, off and single versions: 3,468 films. Each cast has a hand-written note on what its body looks like. All playbacks passed at the three speeds without an engine error. The closest pair is Oros and Drel at 0.94. They share a giant and a camera move, and one raises a sunken porthole while the other opens a chained chest.
- **Sound.** Contact and length did not change, so the mixes are the same files. [Measured, not heard](#sound-judged-by-measurement).
- **Not covered.** These are preview casts. Live battle still plays its own builders for shared kinds. No Android measurement: the new edges draw up to four more passes on a body, which matters on a phone. Landings have no sound of their own. Player review remains open.

The code is in the `Hallowed*.cs` files. The version before this pass is kept in `_work/review/kept/Spellcraft/before-hallowed`. It also holds the older films and records.

**Checks.** 836 of 836 ready, 147 .NET tests, 42 Python tests, 4,761 sound mixes, the gallery build and the repository guard passed on 23 December, after the edges were drawn again.

### Recordings swapped

The lead had chosen 136 recordings from other owners' rows in `Sound-split.csv`, against [team rule 6](SPELLCRAFT-TEAM.md#rules-that-keep-the-merge-possible). Agent Three had used 65 of the same ones, so the merge would have been refused.

Those 65 casts now use recordings from the lead's own share. All 195 speed mixes meet the measured limits. The first choice for Static Lock was replaced because its hiss did not survive film compression. The whole bank was read back: 4,761 mixes and 837 films, minimum waveform correlation 0.9522. Playback passed for all 65 at three speeds. The silent films and cast code did not change, so the nine visual observations carry over and Sound was judged again. Sound was [measured, not heard](#sound-judged-by-measurement).

The other 71 stay with the lead: 62 from Two and 9 that Three left unused. `Sound-reassigned.csv` beside the split gives Two 101 unused lead recordings in return.

### Three workspaces merged

U7b–d and W6. Nico asked on 23 December for the work of agents Two and Three to be merged. **All 1,309 previews are in this workspace and pass the ten checks on their current version:** 836 from the lead, 236 from [Two](SPELLCRAFT-TWO.md) and 237 from [Three](SPELLCRAFT-THREE.md).

- **Code and lists.** Every check row, material row, plan and mix of both agents is here. Two's wording of rules 1 and 9 was left out because the lead's covers the same points.
- **Recordings.** 69 were claimed by two casts. Each of those casts now has an unused one, listed in `Sound-reassigned.csv`. Nefri, Mekhet and Thura had no sound that fitted and now have one. No recording is shared between casts. Sound was [measured, not heard](#sound-judged-by-measurement). Bulbhorn's 1× tail ends 1.6 dB above the limit, as it did in Three's version. Pinball, saloon doors and diving helmets do not rise above what precedes them at 2× or 3×.
- **Bodies.** 87 casts of 13 humanoid families were filmed again on bodies that wear one outfit and one hairstyle. Their old bodies wore every hairstyle at once, one with a missing texture. All 87 were looked at beside the old films, and 504 faster and conditional films were compared by measurement. The spells are the same.
- **Playback.** All 1,309 played without a window at 1×, 2× and 3×. One of the 3,927 plays logged `Handle is not initialized` while loading a shader for Yzora at 2×. The cast still finished, and three repeats were clean. Three met the same fault in `WeaponGlow.cs`. It is [fixed for every script](#shaders-stay-in-memory).
- **Closest motion.** Dig and Mark (0.939), Lorne and Melandor (0.935), and the retained first strikes of kinds 86 and 88 (0.932) are the most alike.

**Checks.** 1,309 of 1,309 ready, 147 .NET tests, 46 Python tests, 7,743 sound mixes, 1,310 decoded sound films with a minimum waveform correlation of 0.9507, the gallery build, the Godot build and the repository guard passed on 23 December. The code from before the merge and the last versions of each agent's hand-written files are in `_work/review/kept/Spellcraft/before-merge`. Live battle, Android and player approval were not part of this.

### Shaders stay in memory

U7b–d. 23 December. Godot 4.6 can fail with `Handle is not initialized` when a script asks for a shader in the moment the garbage collector is taking it away. 37 scripts loaded shaders that way. [EngineCalls.cs](../godot/scripts/EngineCalls.cs) now stands in for `GD` in all of them and keeps each shader once it is loaded. It covers live fights as well as previews. No cast file changed.

- **Cause and fix.** A small separate project that loads and drops shaders under constant collection showed 15 faults across four runs. The same project keeping its shaders showed none in four.
- **In the game.** All 1,309 casts played at 1×, 2× and 3× without an engine error. 1,309 of 1,309 are still ready. 20 casts were filmed again and compared with their films by measurement, three of them by eye. They look the same.
- **Build.** No errors. A full rebuild shows 22 old warnings about unused names in cast files. An incremental build hides them.
- **Not measured:** shader memory on Android. Shaders used in a session now stay until the game closes.

### Status symbols taken off

U7b–d and W6. Nico asked on 23 December what the symbols over the heads add when the fight display already shows every effect. They add nothing, so they were taken off the 473 spells built by Agents Two and Three. [Rule 60](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells) now forbids them. The table below covers those 473. The lead's own spells followed on 24 December.

| Check | Result |
|---|---|
| Source | 1,143 calls that drew symbols, turn dots or bars removed. A second search found hand-made ones: an aim ring, an hourglass and a row of grain ears used as a hit counter |
| Replaced, not removed | Where the symbol was part of the action, light leaves one body and enters another, or the object goes into the fighter |
| Films | All 473 filmed again at 1×, 2× and 3×, with every awakened, off, resisted and single version |
| Looked at | Sampled frames of every normal film at all three speeds and of the other versions at 1×. No symbol, dot or bar was seen |
| Bare object, rule 58 | Agent Two's 236 filmed with the glow hidden and judged again. Sheets `two-matter/signfree-00` to `-09` in the local review folder |
| Readiness | 1,309 of 1,309 pass the ten checks |
| Playback | 3,927 headless plays, three speeds each, no errors |
| Sound | Measured, not heard. No recording changed. 7,743 mixes and 1,310 films, lowest waveform match .9507. The Vexi clip is packed at 320 kbit/s because it fell to .938 at 192 |
| Tests | 147 .NET and 46 Python tests pass. The repository guard passes |

Some awakened, off or resisted versions now look the same as the normal one, because only a symbol told them apart. The fight display reports the difference. The spells are still previews. Their fit with the fight display has not been seen in a live fight, and no Android device was measured.

**The lead's 836, 24 December.** 710 of them drew symbols, turn dots or bars, and all were removed. This part is **not finished**, and the 1,309 of 1,309 above no longer holds.

| Check | Result |
|---|---|
| Films at 1× | All 710 filmed again and looked at in sampled frames. No symbol, dot or bar was seen |
| Self-heal and self-shield light | It stayed behind when the caster moved. Corrected in the code 96 spells share. Five were filmed after the correction and looked right. The other 91 were not |
| Films at 2× and 3× | Stopped partway on purpose, because the [colour work](SPELL-COLOUR.md) will replace many of them |
| Bare object, rule 58 | Not judged again for the changed spells |
| Readiness | **62 of 1,309** pass on the current code. The rest need their checks recorded again |
| Playback | 3,927 headless plays, three speeds each, no errors |
| Tests | 147 .NET and 46 Python tests pass. The repository guard passes |

### Colour check, stage 1

24 December 2026 · Phase 6 · U7b–d and W6. Only the check was built. No spell, colour or sound was changed. [Results, error rate and limits](SPELL-COLOUR.md#stage-1-the-check).

| Check | Result |
|---|---|
| Read without a window | 2,280 of 2,280 pairs, no errors |
| Drawn alone on black | 2,280 of 2,280 pairs, three windows, 9 minutes 18 seconds |
| Colours | **1,827 of 2,280 pairs fail**, in 1,060 of 1,309 spells |
| Blind look at 30 passes and 30 failures | 1 pass wrong by eye, 5 failures right by eye, 6 of 6 hidden pictures caught |
| Readiness | **0 of 1,309.** Rule 13 alone blocks the 62 that passed before |
| Tests | 51 Python tests pass in four files: 14 colour, 14 readiness, 19 and 4 for the ground and material notes. 147 .NET tests pass in three projects. The repository guard passes. The full list was not run |
| Files changed | Of 1,233 files compared with a copy from before: `SculptTour.cs` (only while reading colours), `verify_cast.py` and its test. New: `SpellColourProbe.cs`, `spell_colour.py`, its test and its lists |

### Colour check, stages 2 and 3

24 December 2026 · Phase 6 · U7b–d and W6. Colours were repaired. [What changed, how it was looked at and what is unsure](SPELL-COLOUR.md#stages-2-and-3-the-repair).

| Check | Result |
|---|---|
| Read without a window | 2,280 of 2,280 pairs, no errors |
| Drawn alone on black and in the scene | 2,280 of 2,280 pairs, three windows, 6 minutes 26 seconds |
| Colours | **0 of 2,280 pairs fail.** 1,827 did before |
| Looked at by eye | 2,280 of 2,280 pairs, in stills. One seen wrong, Beak Strike in Light. Unchanged pictures kept an earlier look |
| Filmed | [40 of 2,280 pairs](SPELL-COLOUR.md#stage-4-a-sample-of-40-films), varied, three windows, 75 seconds. 38 in their element, 1 seen wrong, 1 showed no spell |
| Only colours changed | Pieces, shaders, sizes, times and settings the same in 2,280 of 2,280 pairs. 322 shaders differ only in the colour step. No sound file changed |
| Playback | 3,927 headless plays, three speeds each, no errors |
| Readiness | **0 of 1,309.** Colour blocks one. The older films and the ten older checks are from before the repair |
| Tests | 53 Python tests pass in four files: 15 colour, 15 readiness, 19 and 4 for the ground and material notes. 147 .NET tests pass in three projects. The repository guard passes. The full list was not run |
| Not checked | Beyond the 40 films: motion, awakened, off, resisted and single versions, 2× and 3× speed. Not at all: live battle, Android cost |

### Ground markers

24 December 2026 · C7a, W6, W11 and part of W5. The plain hoops under units became [three styles with nine strengths](PRODUCT-SPEC.md#combat). Code: [FootMark.cs](../godot/scripts/FootMark.cs), [MarkMenu.cs](../godot/scripts/MarkMenu.cs), [foot_mark.gdshader](../godot/shaders/foot_mark.gdshader) and [foot_light.gdshader](../godot/shaders/foot_light.gdshader). Pictures are in `_work/review/kept/Markers`.

| Check | Result |
|---|---|
| Options page | Real buttons pressed and sliders dragged with a mouse: three styles, giving units the turn, three sliders, Back. Each style showed its own values |
| Fights looked at in stills | Vineyard, Goldshire, Alther's Mill, Hogger, Shadowfang Keep and Molten Core. Whose turn, hooks on foes, rune bands on bosses and the steady hooks in Auto all show |
| Motion | Two clips, 30 frames each at ten a second: the options page and one Keep fight. The rim moves to the unit in turn, a fallen unit loses its marker and the marks hide while the party runs |
| Run-throughs | 9 of 9 played to the end pass: boss, keep, raid, tower, vineyard, menus, rewards, library and frontier. They ran before the one-line Wisp fix. Forest was only played in part. Menus and rewards need 30 frames a second. At 60 they stop on their own timing |
| Saves | One new test: older saves load, damaged values are repaired, nine values are kept and Restore resets one style |
| Tests | 148 .NET tests pass in three projects, 53 Python tests in four files and the repository guard |
| Drawing cost on this PC | Six markers in one fight: 0.973 ms a frame shown, 0.960 ms hidden, middle of 564 frames each |
| Spell colours | **The same in 2,280 of 2,280 pairs**, read without a window. The run also found a crash in the Wisp preview, whose extra part took the marker's place. It is fixed |
| Not checked | Android speed and look, sliders by touch, the green marks on allies in a real fight, and Restore pressed on the page |

Nico stopped the picture run for the spell colours: "we odnt need to keep f ilimg all this. were good". 842 of 2,280 pairs had been drawn. The spell alone was unchanged in the 400 compared closely. The dated results in `spell-colour.psv` still belong to the code from before the markers, so the readiness check will call them out of date.

### Forest Grell

U7b–d and W6. Films 479–487 use the [Forest Grell casts](../godot/scripts/SculptedMischief.cs). **All ten checks pass on all nine.** All nine were plain props at first and have since been [rebuilt](#magical-material-and-ground-for-the-leads-128). Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: the poured brew was pale grey and is now plum. The earthstar's peel was pink and is now tan. The moth covered the status signs and now flies clear first. The cradle's hands were too small and its strings too thin, so both grew and turned to the camera. The boot's laces were smeared by a glow at its mouth. The jug's face was illegible, and its beard then looked like teeth, so it is now a forked grey beard. The cork floated inside the shield sign and now arrives later. The signpost's boards were ragged and are now smooth with one clear arrow. The footprints clumped and now follow a spaced curve. The honey stick covered the ring and now stays clear.

Weaker spots kept: the ladle's thin handle blurs into the background. The moth leaves over the top edge of the screen. The net's strings read as striped cord.

Resisted, awakened and no-trigger films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 836 of 836 finished keys ready.

### Cloud Serpent

U7b–d and W6. Films 470–478 use the [Cloud Serpent casts](../godot/scripts/SculptedSkyfair.cs). **All ten checks pass on all nine.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: the kite covered the weight sign and now climbs away first. The chimes were stubby with glowing white ends, and are now long bronze tubes. The wind sack looked like a chequered airship, and is now a slumped sack with folds and sewn patches. Its clouds crossed the left foe at the hit and now pass at knee height. The lion's smoke stood beside the foe like a striped bucket, and now lies over his eyes. The endless knot looked like chain links in blue and white, and is now plain red cord. The plan rows were corrected to match.

Weaker spots kept: the chimes are small and dark against the grass. The wind out of the sack covers the foes for about a tenth of a second after it lands.

Resisted, awakened and no-trigger films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 827 of 827 finished keys ready.

### Clockwork Walker

U7b–d and W6. Films 461–469 use the [Clockwork Walker casts](../godot/scripts/SculptedClockyard.cs). **All ten checks pass on all nine.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: the tunnel machine's face was cream and orange like a sweet, and is now steel with bright picks and furnace light between the arms. The iron cuckoo was too small to read. The wrench hung above the foe's head and now drops round his shoulders. The parasols covered the lower half of the shield signs, so the signs stand above them. The rust looked like tartan, then like red flowers, and now follows plain noise in brown.

Weaker spots kept: the wrench's loose jaw is hard to see at the moment it shuts, because the flash is in front of it. The mainspring hides the foe's head for about a fifth of a second.

Resisted, awakened and no-trigger films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 818 of 818 finished keys ready.

### Cliff Giant

U7b–d and W6. Films 452–460 use the [Cliff Giant casts](../godot/scripts/SculptedHighpass.cs). **All ten checks pass on all nine.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: the flint axe looked like an ice-cream cone, then like a pine cone, and now has uneven flake scars. The bighorn was seen from behind with its horns like a tower, so it now faces the camera and rears up to strike. The basalt columns stood on the wolf. The mountain looked like a frosted cake. The shale leaves looked like camera lenses. The blue ice hung on the foe's head after it landed. The vulture carried gold wings although the haste sign is two blue chevrons. Two plan rows were corrected to match the new ram and the haste sign.

Weaker spots kept: the landslip is green on green and is the hardest of the nine to read, its pine passes close behind the foe, and the giant's own body covers part of the foe in both close casts.

Resisted, awakened and no-trigger films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 809 of 809 finished keys ready.

### Treant

U7b–d and W6. Films 444–451 use the [Treant casts](../godot/scripts/SculptedOldwood.cs). **All ten checks pass on all eight.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: the leaf heart was a shiny green pepper and is now laid over with small matte leaves. The hedge knight looked like camouflage cloth and its shield like animal hide, so the leaves and the weave were painted again. The stump stood on top of a foe and now stands beside them. The pine cone's scales were shown edge on and now face the camera. The sour face on the taproot was underground. The kept stone looked like a football.

Weaker spots kept: the stump's face is small and nearly disappears without colour, health bars cross the bridge and the knight, and the running sap is short.

Resisted, awakened and no-trigger films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 800 of 800 finished keys ready.

### Timbermaw

U7b–d and W6. Films 434–443 use the [Timbermaw casts](../godot/scripts/SculptedTimberden.cs). **All ten checks pass on all ten.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: the ghost paw read as a striped hood and was carved again as an open forepaw with five separate claws. The clan stamp's rim looked like a car tyre and is now bark. The nesting bears were too shiny and are now worn paint. The fish drum's turf rolls were flat sheets and are now cracked humps of earth. The twist drum stood on top of a friend, the cups' water glowed white, and the ram's frame hid the foe.

Weaker spots kept: the ram's teal head is hard to tell from the trunk without colour, the first turf rolls are small, and one shield sign covers part of the breathing bear.

Resisted, awakened and no-trigger films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 792 of 792 finished keys ready.

### Lost Banshee

U7b–d and W6. Films 416–423 use the [Lost Banshee casts](../godot/scripts/SculptedManor.cs). **All ten checks pass on all eight.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: the scent bottle glowed like a lamp and its spray could hardly be seen. The harp stood on top of a foe and now stands on open turf. The organ's cries were small white dots and are now twice the size. The white roses floated above their stems and looked like ragged feathers, so the bloom was carved again as one winding petal. The scissors' finger rings were cut off by their mesh box, and the ward they cut looked like a tub.

Weaker spots kept: the scent is faint against the grass, the clock's top touches the foe's turn bar, and the harp's lines are thin at this distance.

Resisted, awakened, no-blessing and no-trigger films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 782 of 782 finished keys ready.

### Jungle Silverback

U7b–d and W6. Films 407–415 use the [Jungle Silverback casts](../godot/scripts/SculptedMistwood.cs). **All ten checks pass on all nine.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: moss covered the temple stone so evenly that the hammerstone, ball and pestle looked like green rubber, so the stone is now grey and chipped with moss only on top. The running mounds looked like vegetables and are now earth. The leaf wreaths vanished against the grass and are now autumn coloured. The three small apes were hidden behind the silverback and blended together, so they sit in front in jade, amber and blue. The frogs' long end note rang past the film and was shortened.

Weaker spots kept: the frog chorus is crowded by its three turn bars, the silverback hides part of the nut at the blow, and the bridge's boards are thin at this distance.

Resisted, awakened, already hurt and no-trigger films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 774 of 774 finished keys ready.

### Highland Wyvern

U7b–d and W6. Films 399–406 use the [Highland Wyvern casts](../godot/scripts/SculptedHighcrag.cs). **All ten checks pass on all eight.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: the wind gauge was lost among the wyvern's wings, the windsock looked like a traffic cone, the throwing horn was small and hidden behind the body, and the snow and cloud were too white. Killing Dive's main film showed the above-half version instead of the kill. The mix of Twin Stings fell just under the film match limit of .95, so its wing beats were lowered and it was filmed again.

One correction to an earlier record: the plan for Spoiled Meat said that the ghoul sniffs when no foe is healed. Its film shows nothing at all, which is the rule for a passive with no trigger. The text was corrected, the films were looked at again and the ten observations were recorded for that version.

Weaker spots kept: the wyvern's own bars and heal cross overlap its wings, the glass hornets are bright and a little like toys, and the cloud's curls can look like spikes at small size.

Resisted, awakened, above-half and no-trigger films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 765 of 765 finished keys ready.

### Grave Ghoul

U7b–d and W6. Films 382–389 use the [Grave Ghoul casts](../godot/scripts/SculptedCharnel.cs). **All ten checks pass on all eight.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: the wing's feathers were thin as a comb and the stone feathers too small, the lash's handle was too big, the bagpipes hid the ghoul and their howls looked like fish, the grave gas was first invisible and then hid the foes, the false teeth were mostly gum, and the cut of meat was hollow.

Claw Flay had a fault that only showed at double and triple speed: the ghoul was on its way home before the second lash landed. [The run home](../godot/scripts/Valley.cs) now waits for it. Six older casts with a late second blow were looked at again at triple speed. Their objects stay at the foe and strike without the body, so they are unchanged.

Weaker spots kept: the bone strings of the lash are thin at normal viewing size, one flying howl can cover a friend's bar for a moment, and the shadowed side of the marble wing is close to the grass in greyscale.

Resisted, awakened, clean-foe, above-half and no-trigger films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 757 of 757 finished keys ready.

### Brine Hydra

U7b–d and W6. Films 363–372 use the [Brine Hydra casts](../godot/scripts/SculptedFathoms.cs). **All ten checks pass on all ten.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: water and foam washed out to white, acid was neon green and got lost against the grass, the acid coat hid the foe's head, the globe looked like a cup, streams were flat ribbons, the shallow sea was a leaf shape with a pole in it, claws were hidden behind the foes, the skull covered the lost voice sign, and the shouts looked like a wireless signal.

Weaker spots kept: the closed sea hides the foes' heads for half a second, the acid coat partly blends with the grass, the claws stay mostly hidden until the pull, the steam is faint, and the shouts still read a little like a signal icon at the far foe.

Resisted, awakened and not-silenced films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 749 of 749 finished keys ready.

### Ogre Brute

U7b–d and W6. Films 313–321 use the [Ogre Brute casts](../godot/scripts/SculptedOgrehold.cs). **All ten checks pass on all nine.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: the millstone had no visible rope and rolled behind the ogre, the hoops looked like lifebuoys, the griddle floated above the head, its note stood edge-on, the paunch looked like a glass bauble and went off the top of the screen, Belly Flop's counted hit came 0.4 seconds before it landed, slate and grass were too bright, and the clay hands had fused fingers.

Weaker spots kept: loose slabs read as one clump in mid-slide, the hoops crowd the ogre at the start, and the patchwork wall partly hides behind the ward signs. Headbutt shares the running ogre body with the unfinished Ogre Magus Stagger (.88), which needs another motion when it is built.

Resisted, awakened and healthy-caster films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 739 of 739 finished keys ready.

### Human Wizard

U7b–d and W6. Films 292–302 use the [Human Wizard casts](../godot/scripts/SculptedObservatory.cs). **All ten checks pass on all eleven.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: ice and comet washed out to white, the frost star hid the foe, the spikes read as a skirt, the gauntlet's fingers were tiny beads, the cloud read as cracked balls and covered the signs, the wave read as a smooth mound, the stars had rings round them, craters were too white, the letters crowded the foe, and the copper fingers stayed shut over the face.

Weaker spots kept: on its way out the wave reads as a mound with foam, the cloud heads look slightly rocky, the slow weight sits against the attack bar in Static Lock, and the gauntlet covers part of the foe while it grips.

Resisted, awakened and untriggered films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 730 of 730 finished keys ready.

### Felhound Keeper

U7b–d and W6. Films 283–291 use the [Felhound Keeper casts](../godot/scripts/SculptedFelpack.cs). **All ten checks pass on all nine.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: collars, yoke and muzzle stayed behind when a foe was shoved, Durmak's collar went for the keeper instead of the foe, the paw's cut end showed, tracks, bowl and windlass were washed out by the sun, straps were white, and the guard passed on by awakened Kennel Raid showed for an instant only.

Weaker spots kept: Blight's smoke looks like low dark growth in some frames, the tracks run together near the post, the open muzzle reads as a hoop until it shuts, the soul plaits are close to white in the sun, and the hounds cover part of the keeper at the end.

`SculptedKennel.cs`, a recorded file of another family, was overwritten by mistake during this work. It was restored from `_work/spellcraft-base` at once. The two sibling trees held the same copy, and the full check found every earlier key unchanged.

Resisted, awakened, nothing to steal, nothing to strip and no immunity films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 719 of 719 finished keys ready.

### Dreadlord

U7b–d and W6. Films 274–282 use the [Dreadlord casts](../godot/scripts/SculptedNightcourt.cs). **All ten checks pass on all nine.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: the wax seal hid the foe and ran in long legs, the rent in the air looked like a flower and the arm came out behind it, the bats were pale and too large, the mares looked like green seahorses, the contract was overexposed and its pen was a white shape, and the thrones' eyes could not be seen.

Weaker spots kept: the flames on Sathrion's bare frame are plain leaf shapes, bat wings cover part of each foe while they cling, the nearer mare is dark in the hedge's shade, and the back row's signs cover the lower edge of the contract.

Resisted, awakened, nothing to strip, nothing to cleanse and no counter films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 710 of 710 finished keys ready.

### Quillboar Scout

U7b–d and W6. Films 245–253 use the [Quillboar Scout casts](../godot/scripts/SculptedRazorfen.cs). **All ten checks pass on all nine.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: the boar's head looked like torn paper and was carved again in one piece, the green cloak hid the foe, the cactus looked like balloons, the violet thorn was a lumpy crystal, and the hedgehog's two signs overlapped.

Weaker spots kept: the throwing rack's timber is pale in full sun, the burr passes in front of the weakness sign, the walking hedgehog is faint in greyscale, the bow's lower limb is dark against the grass, and Zurg's two signs stand only for a short time.

Resisted, awakened, nothing to steal, attack not weakened and no direct hit films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 701 of 701 finished keys ready.

### Orc Raider

U7b–d and W6. Films 235–244 use the [Orc Raider casts](../godot/scripts/SculptedRaidcamp.cs). **All ten checks pass on all ten.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: the tusk wheel looked like a starfish, the wolf axe looked like a fish, the axe blades broke up at the tips, the wagon sat inside the hedge, and an old weapon glow drew a yellow shape across the chariot scene.

Weaker spots kept: the totem's three faces are hard to make out at normal size, the drum's painted sun fades while the drum glows, the wagon's right end is close to the hedge, and the catch in the axe relay falls outside the close view.

Resisted, awakened, nothing to steal and above half health films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 692 of 692 finished keys ready.

### Jungle Stalker

U7b–d and W6. Films 207–215 use the [Jungle Stalker casts](../godot/scripts/SculptedCanopy.cs). **All ten checks pass on all nine.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: the fang ended as a round yellow ball, the paw looked like a log, the river fish looked like strawberries, the mantis was yellow on yellow grass, and the foe killed by the log stood up again before the scene ended. A killed foe now falls and stays down at all three speeds.

Weaker spots kept: the bent canes look a little like palm trees, the stone cat is dim against the hedge until its marks light, the log starts partly outside the frame, and the blow that wakes the mantis is mostly outside the close view.

Resisted, awakened, no guard, foe survives and no trigger films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 682 of 682 finished keys ready.

### Bone Guard

U7b–d and W6. Films 173–181 use the [Bone Guard casts](../godot/scripts/SculptedCrypt.cs). **All ten checks pass on all nine.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: the shoulder blades and the mousetrap showed only their edges, the foe slid out of the ribs before they were hauled, the breastplate looked like paper, and the spade was lost against the hedge.

Weaker spots kept: a frozen foe still bends from the hit and leans through the coffin lid, and the wreath post is close to the edge of the frame when the camera follows the foes.

Resisted, awakened, not provoked and no fallen friend films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 673 of 673 finished keys ready.

### Riverpaw Gnoll

U7b–d and W6. Films 164–172 use the [Riverpaw Gnoll casts](../godot/scripts/SculptedRiverpaw.cs). **All ten checks pass on all nine.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: the anvil and the rake rose out of the frame, the gnoll hid the paw that treads on the rake, the wheel never fell over, the light at the throat sat on the chest, and the straw burst in an even ring.

Weaker spots kept: at triple speed the rake's first knock is one frame, and the flail covers the gnoll on its third blow.

Resisted, awakened, plain third blow, above half health, no kill and no weakness films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 664 of 664 finished keys ready.

### Risen Watchman

U7b–d and W6. Films 155–163 use the [Risen Watchman casts](../godot/scripts/SculptedNightwatch.cs). **All ten checks pass on all nine.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: the falchion swung edge-on to the camera, the helm looked like a barrel and its halves stopped in the air, several objects blew out to white, the pike looked like a dagger, and the pike and the barrier arm struck while the caster stood at home. The caster now runs in for both.

A passive that never triggers has no cast and no sound, so its mix must not list an `off` version.

Resisted, awakened, empty bar and unbroken shield films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 655 of 655 finished keys ready.

### Plainstrider

U7b–d and W6. Films 139–146 use the [Plainstrider casts](../godot/scripts/SculptedStrider.cs). **All ten checks pass on all eight.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: the ruff and the neck slid off the running bird at double and triple speed, the caster's gained bar was drawn off the screen, the burning steps looked like sausages from the side, the clods made a ring of green balls, and the kicking leg covered its own signs.

Two rules for later casts. Basic attacks are enlarged 1.45 times about the foe, so one that also draws on the caster must opt out by setting `Rig`. Anything worn by a running body must be posed after the body moves, as `AfterBodies` does.

Resisted, awakened, nearly empty bar, above half health and no-blessing films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 646 of 646 finished keys ready.

### Plague Walker

U7b–d and W6. Films 130–138 use the [Plague Walker casts](../godot/scripts/SculptedPestilence.cs), whose dead flesh, bone, lead and fungus are cut with the new [carving tool](../godot/scripts/SculptCarve.cs). **All ten checks pass on all nine.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: inner lights were blown white, the dead hand ended in a cut-off forearm lying on the grass, the rolled head wrapped its hair round the caster, the boot moulds hid the foe, the lungs burst into a neat ring of lumps, and Blight Carrier's rings all vanished at once. Resisted, awakened, warded, nearly empty bar and no-trigger films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 638 of 638 finished keys ready.

### Scarlet Inquisitor

U7b–d and W6. Films 82–84 use the [Inquisitor casts](../godot/scripts/SculptedTribunal.cs). **All ten checks pass on all three.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: Censure's struck line read as a sausage, Accuse's pages were blank with a loose clasp stone beside them, and Absolution washed a red curse out of a white plastic ewer. Resisted, awakened and clean-target films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 629 of 629 finished keys ready.

### Scarlet Commander

U7b–d and W6. Films 74–81 use the [Commander casts](../godot/scripts/SculptedMarshal.cs). **All ten checks pass on all eight.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Corrections made before recording: Roderic's wax read as balloons, March's greaves as caterpillars, Brace's collar as a tub and Baldwin's horse as plastic, Edmund's pennons leaned the wrong way, and the Mace Drill head was hidden. Brace's collar halves also crossed on the way in, so they now swing in from the sides and meet in front. Three mixes were still sounding when the clip ended and their late layers were shortened. Resisted, awakened and clean-target films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

The [full check](../tools/roster-map/design/visuals/verify_cast.py) reports 626 of 626 finished keys ready.

### Scarlet Champion

U7b–d and W6. Films 66–73 use the [great axe casts](../godot/scripts/SculptedRavager.cs). **All ten checks pass on all eight.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

The Champion now [carries a two-handed axe](../godot/scripts/GreatArms.cs) with his own helm and shoulders and rests in the two-handed stance. Each cast drives the body through its swing frame by frame, and the [measured path of the axe head](../godot/scripts/GreatSwings.cs) places every [blade trail](../godot/shaders/blade_wake.gdshader). The clip position matched the intended position on every frame checked. The earlier films are in FirstChampion in the local evidence folder.

Corrections made before recording: trails sat a unit away from the axe, one swing lagged where it joined the next, Halden's crescent read as a tyre and his furrow as beads, the ram covered his head, Ulric's ward was opaque, Bastian's trail followed him home, Conradin's spring read as a barrel and Gervais's bells as pedestals. Gervais's third bell was still ringing when the clip ended at 3×, so his later strokes now gather pace at speed in both picture and sound. Resist, awakened, no-shield, no-trigger, low-health and lone-target films are recorded at three speeds. These films show studio staging. They do not test battle rules or device performance.

A rebuild of the [cast catalogue](../tools/cast_catalogue.py) lost the source of nine kept casts whose methods take a second argument, which stopped the whole check. The pattern now accepts them. All 610 earlier casts still pass.

### Study bodies wear one outfit

The local humanoid study bodies held every hair, beard, glove, sleeve and robe variant at once. The live game already removes the unselected ones. [study_bodies.py](../tools/roster-map/design/visuals/study_bodies.py) now does the same. Thirteen bodies were trimmed and the Tauren Shaman films were taken again and rechecked. The untrimmed bodies and the earlier Shaman films are in UntrimmedBodies in the local evidence folder. A workspace that copied its bodies before 22 December must run the `--dress` command before filming a humanoid family. See [the body notes](../tools/roster-map/design/visuals/README.md#local-112-accents).

### Dwarf Rifleman

U7b–d and W6. Films 22–29 use the [long gun casts](../godot/scripts/SculptedMusketry.cs). **All ten checks pass on all eight.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

The dwarf used to swing an invisible one-handed weapon. He now [carries a scoped rifle](../godot/scripts/GunArms.cs), stands at the low ready, levels it, and kicks when it fires. The body was rebuilt with the client's ReadyRifle and AttackRifle clips. Both the body and the rifle, display 8095, stay in the local book-fauna pack and must be rebuilt from the player's client on another machine. The compiler bakes the clips when the pack is named book-riflemen. The earlier films and body are in FirstRifleman in the local evidence folder.

Corrections made before recording: iris leaves opened outward, the keg and the carried thorn were drawn at the wrong place, the auger read as spikes, the horn hid the dwarf, the keg blast looked like balloons and then burned out to white, the second bite was lost in smoke, and Keldan's plates still stood when the ball landed. Hold Fire and Last Warning show their answer to a heal as a promise and never fire it. Resist, clean, awakened and no-trigger films are recorded at three speeds. Watchtower stays still and silent without its trigger. These films show studio staging. They do not test battle rules or device performance.

### Grove Dryad

U7b–d and W6. Films 390–398 use the [amber wand casts](../godot/scripts/SculptedPollen.cs). **All ten checks pass on all nine.** Sound was [measured, not heard](#sound-judged-by-measurement). See the [observations](../tools/roster-map/design/visuals/cast-checks.psv).

Compare the current films with FirstDryad in the local evidence folder. The first Evergreen and Dew Drop stood in front of the murloc and now rise on open ground. The first Dew Drop leaf read as a ladder. Spark's moth was buried by the shared white weapon trail, which its own stage now ends. Light and resin lagged the wand by a frame until the stage rode the hand. Health bars blinked out just before each heal. Spring Step's turn track ran into the neighbour's health. Headless playback at 2× and 3× also found an exception when a slow frame skipped Spark's perch. Resist, awakened, clean, single and exact-threshold films are recorded at three speeds.

Each mix is dedicated and the engine played all nine at three speeds. Contact in Spark, Mend, Dew Drop and Morning Dew was masked by the main recording and was raised. Evergreen lost the end of its last leaf at 2× and was shortened.

#### Marsh Crocolisk

[Marsh](../godot/scripts/SculptedMarsh.cs) films 216–223 complete the family alongside 224. Views29 covers 807, 925 and 2850. Compare the [recorded failures and fixes](../tools/roster-map/design/visuals/cast-checks.psv) against FirstMarsh, SecondMarsh and ThirdMarsh in the local Spellcraft folder. The [moving wake](../godot/shaders/wake.gdshader) now follows the body. [Water](../godot/shaders/marsh.gdshader) opens before the teeth, ambush or footprints rise and persists until they sink. Checked two bites and four status outcomes on Lockjaw, nine, three and zero cells on Undertow, three closures through triple speed and the injured versus full-health result on Death Roll. Cold Blood only strips regeneration on improved freeze. Drag Under debits the chosen guard even if neither is slowed. Reversed the attacker and patient in Bank Watch, checked the silent control and raised the export bitrate after a 0.9424 waveform correlation. Rechecked all 69 speed mixes. This covers U7b–d and W6 in preview only.

#### Centaur Skirmisher

U7b–d and W6. [Steppe](../godot/scripts/SculptedSteppe.cs) films 373–381 cover the nine [cast records](../tools/roster-map/design/visuals/cast-checks.psv). Compare FirstSteppe and the current files in the local Spellcraft evidence folder. Views28 shows displays 172, 9419 and 9435 with the [equipped lance](../godot/scripts/SteppeArms.cs). Lance1–3.log record a forced interruption followed by a complete thrust on the same grip, with the tip within 0.000002 world units of the target at contact. Rechecked two volleys against both enemies, the haste exception, the clock left unchanged on the rider, switched bar and speed order, the empty passive and the final lap around the half-health boundary. The last hoof now meets the sound and the reaction at 1.6. This checks the staged exchange. Full fights on device remain open.

#### Scarlet Inquisitor

The timing change reopened films 0–4. Compare BeforeSleep, OpaqueRenew and BrightRenew in the evidence folder. [Scarlet studies](../godot/scripts/SculptedCathedral.cs) now show one or two sleep ticks and the selected sleeper losing six of twelve cells. Rechecked the alternate guard, non-sleeper, resistance, clean party and cut revival at all three speeds with seven additional mixes per speed. Opaque light maps left black squares over Sanctuary and the first additive pass left bright squares. The [edge mask](../godot/shaders/book_light.gdshader) corrected both. Reviewed the other 17 affected films against BeforeBlend, including [Pale Breath](../godot/scripts/SculptedFrostline.cs) on display 16033. Compare FirstRill1087, ThinRill1087 and UnevenRill1087. The rectangular pair has given way to a jaw-bound fan with separate frost breaks at both guards. The earlier method remains in [Wells](../godot/scripts/SculptedWells.cs).

#### Carrion Kite

U7b–d and W6. [Leeward](../godot/scripts/SculptedLeeward.cs) and [inspection results](../tools/roster-map/design/visuals/cast-checks.psv). Compare films 0190–0197 with LeewardFirst and LeewardSecond, Views27 and kiteListen1–3 in the local evidence folder. The horn and split fork track the head. Increased the visible hook and shifted the credit chime forward at triple. Delayed Rufus’s return until his talons release, moved Ragwing’s basket off the impact and reviewed kill versus survival. Checked one hit per defender on Draft, with six cells removed only from the faster one. Changed the killer for Second Helpings, checked seven cells on that ally and silent off. Eight alternate ElevenLabs recordings and 45 speed mixes. The current 576 previews, 13 verification tests, six sound tests and gallery at 375 and 1350 passed. Battle and device verification remain open.

#### Reef Crab

U7b–d and W6. [Tidepool](../godot/scripts/SculptedTidepool.cs) and [results](../tools/roster-map/design/visuals/cast-checks.psv). Compare local films 0147–0154 to FirstTidepool, body views 342, 981 and 1307, the resist, awakened and off reels and reefListen1–3. Lowered the barnacles so the middle ally stays visible and lifted the three pearls clear of the screens. Reduced the pitched cluster on Guard, moved the stun coil away from the depleted rail and checked five cells lost even without stun, limited to three on low bar. Compared equal 13% wards to improved Guard at 8% and improved Cold Clamp at 9% only on failed freeze. Checked two provocation ticks, the silent ordinary-hit control and the stronger second squeeze with prior break. Eight previously unused ElevenLabs takes, 51 speed mixes. All 568 keys passed, 13 review and six mix tests passed and the 375 and 1350 galleries played with audio. Preview evidence only.

#### Bristleback

U7b–d and W6. The first [Herd Rush](../godot/scripts/SculptedSounder.cs) incorrectly targeted one guard. The [spellbook](../tools/roster-map/design/books/batch-03.psv) specifies both. Compare FirstSounder0188 with the final film and the split and resisted trials. [Rule 56](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells) now requires checking target scope. The [verifier](../tools/roster-map/design/visuals/verify_cast.py) reads the newest normal recording log for each slot and checks the number of direct recipients for active casts, plus both enemies in standard all-foes branches. Single fixtures and separate passive controls retain their dedicated tests. All 560 current playback records loaded at each speed. Counts included 251 single-foe, 135 all-foes and 85 party casts. The [observations](../tools/roster-map/design/visuals/cast-checks.psv) cover 0182–0189, including the third stud at high speed, the axle through the log, two visible cuts in the hide, uneven turf and a gap between the roots at impact. See Views24.log, SecondSounder0186–0187 and final films. Preview only.

#### Sunscale Raptor

U7b–d and W6. Compare [the raptor casts](../godot/scripts/SculptedSunclaw.cs) and [results](../tools/roster-map/design/visuals/cast-checks.psv) with Views21.log and local films 0254–0262. FirstRaptor shows the obscured crest and back lane. SecondRaptor shows the early return in the pin. The final crest follows the head, the charge crosses in front and the pin holds through the toe release. Check the 22-point bar, all four poison and slow outcomes, the three-burden cap and the distinct threshold trials. Only the two buff signs cross back in 0262. Compared 72 speed mixes including the separate slow-only branch. Preview tests do not establish combat timing.

#### Troll Magi

U7b–d and W6. See [Hex through Venom Pact](../godot/scripts/SculptedVoodoo.cs), [observations](../tools/roster-map/design/visuals/cast-checks.psv) and local films 0342–0352. Compare FirstTroll and SecondTroll to the final Puffer and Eclipse. The eyes now read against the fish and the feathers stay in frame. Blood Rite separates the rising heal from the gauge and refunds only the improved empty cast. Spirit Siphon turns back to the caster. Mute Chorus cuts the pitched tail before the two dry taps at all three speeds. The isolated clean guard did not trigger Venom Pact. Body views, split results, controlled failures, timing and gallery were checked in the preview. Live fights and device playback remain open.

#### Thorn Satyr

For U7b–d and W6 compare the [ten casts](../godot/scripts/SculptedWildOrchard.cs) in films 332–341 with the [intent](../tools/roster-map/design/visuals/cast-intent.psv) and [results](../tools/roster-map/design/visuals/cast-checks.psv). Views20.log and the matching body sequences cover all three clawed displays. FirstThorn and SecondThorn preserve the earlier versions in local evidence. The new horn curls toward the camera, the canes fold under their own weight and a pale winding seam keeps the lash visible to the claw. Listen for fewer notes on the four-cell Spirit Tap, then check the returning bar after the gourd clears. The third pass keeps the pan pipe bindings on the reeds and leaves room above the swapped slow gauge. Check poison counts in the pollen cloud, the single longer dose in Wilt and the one-target harvest against all three fruit counts and the empty awakening. The [fixture test](../tools/roster-map/design/visuals/test_verify_cast.py) requires exactly one recipient in the one-dose film. These are staged outcomes. Combat routing and device performance remain unverified.

#### Stone Basilisk

Films 424–433 show [Hex through Creeping Stone](../godot/scripts/SculptedSlateEyes.cs) and the [recorded observations](../tools/roster-map/design/visuals/cast-checks.psv). Compare FirstBasil and SecondBasil in local evidence. The paired rays of Stone Gaze now pass below the green bystander. On resist the eligible weakness transfers and the bomb stays behind. Hex leaves the legs free. Only a successful Petrify closes the carved shell. Compare the critical return with and without a freeze and the silent no-trigger control at 431. For Cracking Gaze check when the red shield splits in relation to the flinch. Swap slow recipients at 433 and watch which signature clock advances. The three-speed pass includes 81 audible mixes.

#### Naga Siren

Films 303–307 and 309–312 show [Spark through Dissonance](../godot/scripts/SculptedCanticle.cs). Compare the [checks](../tools/roster-map/design/visuals/cast-checks.psv) with local SeaFirst and SeaTwo versions. Coral Chorus at 308 already passed. Check the split pearl, higher chimes, slashed heal sign on a blocked ally and the three individual recovery levels after the two washes. In 310 the wolf loses immunity with the broken shield. The awakened refund follows only the two intact expiries. In 311 the fallen actor's own mesh darkens under the rising water and returns in place. The earlier human-shaped reflection is gone. In 312 the opposing notes split from a broken shield. Check the off film in isolation and the 57 speed mixes for this group.

#### Storm Harpy

[Spark Fork through Caged Thunder](../godot/scripts/SculptedGales.cs) cover five retained and five individual studies. In [the checks](../tools/roster-map/design/visuals/cast-checks.psv), compare the FirstGale and GaleTwo through GaleFive attempts with local films 0322–0331. On Wind Theft, framing the high return arc scaled the flight away from its victim. Anchor it to the recipient, follow the catch through the empty lane and check both gauges above the wing line. Quill Storm has two physical reactions before the slow. The leading gold feathers break protection before the main wing arrives in Featherstorm. Storm Signal returns to one ally in both lineups. The [body camera](../godot/scripts/BodyViews.cs) includes the hovering actor's head. The three forms were checked separately.

#### Mine Spider

[Hex through Wrapped Prey](../godot/scripts/SculptedSpool.cs) use five retained casts and five individual studies. The [observations](../tools/roster-map/design/visuals/cast-checks.psv) cover all ten. FirstSilk and SilkTwo preserve failed versions in the local Spellcraft evidence. Egg Burst now hangs from a spun tether. The shell opens, draws back and shows separate poison and healing outcomes at both guards. A longer dose changes the poison ticks alone. Silk Siphon has a brighter rattle when more bar returns. A five-cell supply transfers only five. Bobbin stays silent at half health. Only a kill returns five cells in Wrapped Prey. Check films 0120–0129 and their branch and speed cuts.

#### Forest Bear

[Rend through Wounded Pride](../godot/scripts/SculptedHoney.cs) cover films 198–206. Reviewed 1006, 1007 and 1082, slow and normal close views, fast playback in grey, alternate outcomes and film and speed sound. Raised the pawprints clear of the caption, picked out both faces of the slate and tore the boughs off the trunk on the second blow. Checked defense with and without shield capacity, three and four bar cells, the failed stun with drain and the short bar, both, one and neither guard broken between blows. Opened Winter Den so the heal precedes the sleep mark in view. Defense comes only on the upgraded wake. Raised the guard tether above the bystander.

River Maul needed both a new approach and the correct close timing. The early film had sound on export while the engine rejected the mix against a standing contact. Confirmed [the charging binding](../godot/scripts/SculptedScores.cs) at 1.2 in Listen1–3.log and no return heal on absorption. The red counter needed five passes to keep both edges between the allies and the other guard. Compared success, resistance and a silent half-health control. See [conditions](../tools/roster-map/design/visuals/cast-intent.psv) and [each correction](../tools/roster-map/design/visuals/cast-checks.psv). The two-frame contrast flag for kind:48:1:Pounce outside this set remains open.

#### Murloc Tidecaller

[Spark through Mud Bubble](../godot/scripts/SculptedLowWater.cs) cover films 225–234. Inspected 1079, 1773 and 1005, normal and accelerated playback, close and slow strips, grey values and both film and speed audio. Lowered the orbit below the clock hands and changed its closing notes to splashes, cleared the sponge from the middle bar, added rain beneath the conch, joined the passing fins with a curved web and lifted the mud plug clear of the ground. Compared resisted slow, five stepping clocks and one fixed, both bar gains, both cleanse counts and a clean team. A poisoned bystander stayed poisoned when Murlo’s lowest friend was clean. Two qualifying wounds brought only one shield. The threshold control was silent.

Pearl Diver originally raised a standing friend while leaving the wolf prone. The party included two Tidecallers. [SculptTour](../godot/scripts/SculptTour.cs) now follows the same fighter by ID at setup, targeting and contact. The close strip shows the fallen blue ally under the pearl and the same ally standing with five green cells over zero blue. Moved the diver back, extended the striped tow and brought the pearl note above the wash. All eleven book revival previews passed the target assertions at three speeds. That regression checks target selection only. See [plans](../tools/roster-map/design/visuals/cast-intent.psv) and [failures and repeat observations](../tools/roster-map/design/visuals/cast-checks.psv).

#### Wind Spirit

[Spark through Quiet Eye](../godot/scripts/SculptedSkyward.cs) cover films 353–362 with [per-stage observations](../tools/roster-map/design/visuals/cast-checks.psv). Compared the air, stone and fire bodies and used 10315 in these previews only. Retested the shuttle route past green, the caster’s fixed second dial, upgraded boosts, the old debuff under immunity, the weakest living friend before [Second Wind](../outputs/roster-map/Spellcraft-frames/cast-0358-sound.mp4), single Endure, three, one and zero actual cleanses for bar, stun, freeze and an isolated inactive Backdraft. Fitted the storm to the outer allies and kept the choir for revival after listening to the group. Refilmed [Thorn Lasher Hex](../godot/scripts/SculptedHandCasts18.cs) from the shared source with and without the new resisted sound branch. All speeds reviewed. No change to roster or battle behavior.

#### Kobold Miner

[Sunder through Claim Jumper](../godot/scripts/SculptedPithead.cs) cover studies 111–119 with [results](../tools/roster-map/design/visuals/cast-checks.psv). Checked bodies 10911, 10912 and 139, the winding pick, the folding door, split provokes including the shield on double failure, the difference between lost bar and a stun, roof and seam closures and the exact half-health counter boundary. Raised three shield tracks out of the caption and separated shield from defense. Compared the two wick mixes again after easing the rush. Followed ore leaving the short skip and both detached wheels on [Runaway Cart](../outputs/roster-map/Spellcraft-frames/cast-0117-sound.mp4) in the local gallery. Reviewed normal, double and triple speed including alternate outcomes. Standalone evidence only.

#### Defias Bandit

[Nine Bandit studies](../godot/scripts/SculptedHighwaymen.cs) passed 90 [checks](../tools/roster-map/design/visuals/cast-checks.psv) on the second armed pass. The first pass hid the sword for the whole film. The five ranged techniques now use the free hand. The four close techniques exchange the ordinary weapon inside grip flares, with the stage attached to the moving wrist. Checked start and finish on all nine, the turn at triple speed, bowing the cloth before two of five scales open, the height of the folding rail, the stolen buff and its audible catch before either cut, and both negative controls on the low health bonus. Preview verification covers three speeds and the conditional mixes. Interrupted weapon restoration and consecutive live casts still need a battle test.

#### Hive Grub

[Hex through Earwig](../godot/scripts/SculptedChrysalis.cs) passed 80 checks after retiming the jaw fold on retreat, separating the two healing locks and changing the bomb's ticks. The two jaws stay with the moving grub in Sour Bite. Hex throws its own grinding wheel. The two raised charges on the bomb describe a delay without a recoil. Molt breaks along the back after the first hit only. Checked the Dark exception to the longer Fire poison, partial and empty bar, one blocked heal out of two, and the loss of bar only on successful awakened silence. Reviewed three speeds, slow motion, grey frames and alternate sound endings. [Evidence](../tools/roster-map/design/visuals/cast-checks.psv) covers previews only.

#### Cave Bat

[Fang through After Sound](../godot/scripts/SculptedEcholocation.cs) use displays 1954, 4735 and 7894. The first take exposed the free hinge, faint return rings, two overlaps on the wrong guard and masked accents. Compare local FirstEcho0085–0093 with the [current review](../tools/roster-map/design/visuals/cast-checks.psv). The hinge follows the mouth, the hollow surrounds only its target and the donor drop curves around the other guard. Checked 25 cases including the empty fork, solo donor, split poison and block, changed selection and stolen or retained haste. Idle has no passive playback. The 75 audio tracks use separate [archived takes](../tools/sound/spellcraft.py) and new mixes.

#### Phoenix second skills

[Sun Spark, New Dawn and Ash Rain](../godot/scripts/SculptedDaybreak.cs) on display 17765 complete the Phoenix set. Two arcs and separated ground ticks replace the indistinct opening. The rising half disk clears the red sign. Smaller airborne flecks and lower fire keep all three heal crosses visible. Verified 58–60 with success, resistance, clean, spent, Calida and awakened controls as applicable. First films retained locally as FirstDaybreak0058–0060. See the [observations](../tools/roster-map/design/visuals/cast-checks.psv) for the superseded and passing revisions.

#### Grove Hippogryph

[Grove Hippogryph](../godot/scripts/SculptedAerie.cs) films 39–47 use displays 3210, 6756 and 10891. Compare Views62.log, FirstAerie0039–0047 and SecondAerie0040 to the [current controls](../tools/roster-map/design/visuals/README.md#before-showing-a-spell). The egg is clear of the outside weakness marks and the raised wing starts in frame. Only the caller receives the seven-cell refund on Skyward Cry. Spirit Feathers respects each ally's cleanse result. Sky Ferry keeps the patient visible, including the half-life case without haste or bar. Wing Shelter spans the outer feet and provides one shield per ally. Nest Watch hangs from the roots, with an idle track if safe. The perch now draws three cells from the caller and returns only the missing figure through a distinct gilded feather. The awakened bonus adds one defense turn to the return.

#### Core Hound

[Core Hound](../godot/scripts/SculptedFurnace.cs) films 5–12 use one body with two animated heads. Run the [body camera](../godot/scripts/BodyViews.cs) with `--study-family "Core Hound"` for the rig in the proposed roster. See Body12168.log, FirstFurnace0005–0012 and SecondFurnace0009–0010 in the local evidence folder. The first masks crowded the wards. Both masks now rise in front of them and the two braziers shed separate flickers. Exactly one injured ward triggers retaliation after the turn marker. The awakened return clears the injured ally's weakness. Split Trail now forks in two molten streams around a lower divider. Separate wounds give one six-cell transfer, simultaneous wounds give none. Guard the Den now separates the attack buff on the lower-life ally from the other ally's remaining poison. Hungry Twins answers only the first break. See the [controls](../tools/roster-map/design/visuals/README.md#before-showing-a-spell).

#### Dire Wolf

[Dire Wolf](../godot/scripts/SculptedDen.cs) films 13–21 cover displays 10209, 11412 and 11414. Compare FirstDen0013–0021, SecondDen0019–0021 and ThirdDen0019–0020 with the final controls in the local evidence folder. Fang and Throat Grip had 0.982 silhouette similarity. The revised bite grants 22% on an exact strip, and the collar has a bright side pull with two distinct hits. The longer poison is exclusive to awakened Varg. Howl grants the 35% refund to the caster, plus 15% to each living ally on awakening. Pack Ambush moves the first snowdrift clear of the real wolf. Night Feast restores six cells to Varg and three to the weakest ally only on slowed prey. Moon Rush now dissipates from tail to head at full size. White Sentinel no longer bunches its ridge at one end or sends the intercepted half through the middle ally. See the [controls](../tools/roster-map/design/visuals/README.md#before-showing-a-spell).

#### Feral Worgen

[Feral Worgen](../godot/scripts/SculptedMoonhunt.cs) films 30–38 cover displays 1098, 11179 and 11181. Compare FirstMoonhunt0030–0038 and SecondMoonhunt0038 in the local evidence folder. The revised links turn in the wrist light. The two barn doors swing clear of both strikes. The paw now leaves room to see two red pips become three on the first critical hit only. Run to Ground has three connected trenches, one strike at 75 bar or two at 80, with haste denial only after awakened drain. Full Moon has two later allied wounds, only one bar advance after Howl and none without Howl. Cornered Beast separates the early sight and fang cues from the opening growl and the two late rewards from the last lash. See the [controls](../tools/roster-map/design/visuals/README.md#before-showing-a-spell) and [review notes](../tools/roster-map/design/visuals/cast-checks.psv).

#### Human Warrior

BeforeRefund0049, BeforeRefund0786 and FirstMoonhunt0031 exposed a mistake in the earlier review. [Battle](../src/Game.Core/War/Battle.cs) applies the [setup refund](../src/Game.Core/War/Techniques.cs) to the caller. The revised Rally, [Scale Warden gong](../godot/scripts/SculptedMoves25.cs) and Worgen Howl each show one seven-cell fill and three separate party effects. The earlier passing observations are retained in the failed revisions. Rechecked films 48–57, 786 and 788 after the shared changes.

[Human Warrior](../godot/scripts/SculptedVanguard.cs) films 48–57 cover displays 10151, 10291 and 10324. Compare FirstVanguard0048–0057, SecondVanguard0052–0055 and 0057, ThirdVanguard0056 and its resist film with the finished reels in the local evidence folder. The first view looked down Challenge’s cuff, hiding the finger. The second let overlapping lights obscure both Last Rampart targets. A closer view of awakened Black Standard hid green’s reaction behind the cloth. Moving the pole exposed the reactions, but the new line to blue crossed green’s head. Compare FourthVanguard0056 with the final low trail and vertical strike. Worldsplitter’s short handle now channels the head through a twisting shaft of light that stays joined until the axe sinks into the fault.

[Checks and repairs](../tools/roster-map/design/visuals/cast-checks.psv) include both shield passives with no trigger, stun with and without removal, two sides of half life, partial Challenge and awakened Black Standard with two removals or no buffs to take. A shrill call over Rally’s cloth gave way to a latch, plant and three rising notes. [Source checks](../tools/sound/test_spellcraft.py) reject borrowing another action’s foreground take or an alternate already used in a detail track. These remain offline demonstrations.

#### Hive Sentinel

Films 568–576 pair the [Sentinel studies](../godot/scripts/SculptedSentinel.cs) with [90 final observations](../tools/roster-map/design/visuals/cast-checks.psv). Compare the local FirstHive and SecondHive studies to the retained masters. At 572 the low front panels now leave both initial recoils exposed before the break and the outward fracture. At 573 the life drop precedes the smaller airborne guardian. Separate 0573-0574 off logs show no cue or reaction. The first egg clipped to white, then split into two separate coils. The final bands meet at one seam and part at healing. A full-health ward keeps the guard and returns no bar. Hive Alarm slices a single recorded scrape for each descent. The final five prompts produced six takes before the ElevenLabs daily cap, with a usable recording for every spell. No request was resubmitted.

#### Plains Kodo

Films 577–585 use the [Kodo studies](../godot/scripts/SculptedHerd.cs) and [spirit shader](../godot/shaders/herd.gdshader). The [record](../tools/roster-map/design/visuals/cast-checks.psv) covers 90 checks on the final films. Compare FirstHerd0578, FirstHerd0582 and SecondHerd0579 in the local evidence directory. The early dust hid the two charging bodies and the original expanding stamp crossed allies before dying short. The larger hostile herd now separates in front of the caller, the three smaller spirits approach from behind, and the irregular grass crest travels out from the three-toed stone foot to both guards. A separate 0585-0586 idle control confirms that an unprovoked wolf causes no counter or sound at all three speeds. The 584 controls separate the cure from the always present guard and bar gain and from awakened defense. Stampede Call includes the second horn recording after the first set yielded only the hollow knock. These are offline observations.

#### Sand Scarab

Films 586–594 passed 90 [checks](../tools/roster-map/design/visuals/cast-checks.psv) including the revised [Sand Scarab effects](../godot/scripts/SculptedScarab.cs). FirstScarab0586–0594 show the prior takes. The bellows now return into the same golden vortex that formed them. The tomb has an opening to see the guard. Gilded Husk clears both ailments and grants a two-turn shield on the wolf. Buried Trap tugs the victim off balance only in a triggered cast.

[Awakening correction](../tools/roster-map/design/books/awaken.psv) for Sefu, still a design proposal. The earlier bonus required a steal available only on Djet. Scatter Sand now grants a single turn of self defense after landing at least one blind while awakened. The 4,560-slot design compilation passed. Compare 592 normal, awakened success on both enemies and the awakened full resistance control. Live kits stay separate.

#### Spineback

[Films 595–602](../godot/scripts/SculptedSpineback.cs) passed 80 [checks](../tools/roster-map/design/visuals/cast-checks.psv). FirstSpine0595–0602 preserve the original takes and SecondSpine0599–0600 show the remaining contact problems before correction. A dark clay bed and stretched shadow replace the blown-out ground strips. Both volleys resolve twice per guard. Only the close fans attempt a guard break between hits. The rolling actor comes in to the side of the target, exposing the recoil. The crest rake now has individual teeth at contact. Check the awakened cleanse before the healing note, the failed strip and the silent idle control for Raised Spines.

#### Swarm Gladiator

Films 603–610 cover the [pit studies](../godot/scripts/SculptedPit.cs) and [recorded checks](../tools/roster-map/design/visuals/cast-checks.psv). Compare local FirstPit0603–0610 against the current takes. Pincer Dance keeps the defense marker on the attacker and leaves half of the enemy plate. Split the Guard lifts the plate before the two bites. Bloodsport uses lighter contact on a glance and reserves the shield for three clean hits in the awakened version. The solo control doubles healing. Crowd Favorite distinguishes an ally's trigger, a survivor and a kill. The idle case stays silent. All 80 checks passed at the current revisions with the gallery at 375 and 1,350 CSS pixels.

#### Thunder Lizard

Films 611–615, 617 and 619–620 use the [storm studies](../godot/scripts/SculptedStormhide.cs). Keep Gorum and Banto in 616 and 618 on their earlier verified casts. See all 80 new [observations](../tools/roster-map/design/visuals/cast-checks.psv), the local FirstThunder films and SecondThunder0619. Spark and Static Charge now follow the dipping head and bend below the untouched guard. Only the latter has a leader before its hit. Gust loses the extra rims and drains both bars even on slow resist. Thunder Tail turns the animal before the club lands. Count two volleys on both targets. Charged Air needed two retakes to replace the opaque dome with open arcs and separate the two bright notes from the air. Discharge now runs through the feet and a branching fissure. Off stays silent. Rechecked the three speeds, half speed, grayscale, conditional films, WAV and muxed playback and both gallery widths. Closest motion match within the group was Spark and Static Charge at 0.80836.

#### Winged Battleguard

Films 621–629 use the [wing studies](../godot/scripts/SculptedCarapace.cs). All 90 [observations](../tools/roster-map/design/visuals/cast-checks.psv) passed after retakes. Review the local FirstWing0621–0629, SecondWing0625 and 0627 and ThirdWing0627 beside the current films. The lance needed room to extend. Rally needed one brass chord when both mouths open. The fan guards a second body or shields the caster alone. Wing Wall lost depth so both teams and the brass ribs stay legible. Pinning Spear Rain to both guards corrected the miss, then lowering the lead and changing the approach kept the second rank in frame. The rescue precedes the missile and stays idle without a trigger. The split tablet now shows its seal before the strike. Listen for extra weight only when avenging the missing ally. Checked normal and half speed, grayscale, 2× and 3×, resistance, solo, expiry, idle and ordinary damage controls, the audio mixes and gallery at 1350 and 375 pixels. The largest nearest motion match was 0.71305. These are staged outcomes.

#### Briar Champion

[Briar Champion](../godot/scripts/SculptedBriars.cs) uses films 630–639. At half speed check the hand sockets through the last chip, both strokes in Hack and Split Branch, the raised pennant passing green and the single arrow on the outside of Thorn Shield. Alternate takes cover misses, the extra haste only after a successful awakened brand, a shield without a shot, two strikes without existing wards and the inactive Blood Price. Compare local FirstBriar0630–0639, FirstBriar0639-off at each speed and SecondBriar0635 and 0638. The first passive control was silent but still showed the effect. [The preview](../godot/scripts/SculptTour.cs) now suppresses the cast itself before dispatch. The hand absorbs the haft, the lower shoots leave the second swing visible and the red return now trails droplets. All 100 [checks](../tools/roster-map/design/visuals/cast-checks.psv) passed at the final revisions. The 375 and 1,350 pixel gallery tests passed. Player acceptance remains open.

#### Cinder Imp

Films 640–648 cover [the nine Cinder Imp studies](../godot/scripts/SculptedKindling.cs). Compare the two groups of three in 643 with the single seam opening in 647. Check the low front on both guards in 644, the difference between fresh and previous breaks in 645, Nix at zero, one and three poisons in 646 and the separate heal and bar recipients in 648. The first takes hid the guards and caster, interrupted the oil line and buried the second gain. The grate needed a new falling coal sound and a higher bitrate to survive export. Local comparisons are FirstFire0640–0648 and SecondFire0645 under the kept Spellcraft folder. All 90 [checks](../tools/roster-map/design/visuals/cast-checks.psv) pass on the current films including alternate results and listening at all three rates. Desktop and phone-width gallery checks passed. Player review remains open.

#### Crypt Weaver

Films 649–657 cover [Crypt Weaver](../godot/scripts/SculptedLoom.cs). Compare FirstLoom0651 with the current Brood Burst for the open gap between the jar and the nearer guard. FirstLoom0655 shows the larva masking the other guard's face. The steeper arc now clears him. Compare SecondLoom0653 with the final Brood Bomb for the two timed clicks. The off version of Early Hatch plants instead of detonating. Final Clutch follows the opposing cleanser and its off clip is silent. See the [recorded failures and rechecks](../tools/roster-map/design/visuals/cast-checks.psv) and [rule 46](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells).

#### Deep Snapper

Films 658–665 cover [Deep Snapper](../godot/scripts/SculptedBreakwater.cs). The [inspection results](../tools/roster-map/design/visuals/cast-checks.psv) include the two impacts of Shell Crack, the pull and release of Hook and Drag, the paired defense crests and the separate quarter gauge on the wounded wolf. Ice Tongs and Pearl Trap share the local 116 impact emitter. Check the off film and log for 664 for silence, then compare the ordinary strike on 665 off with its heavier provoked break. Only the awakened kill removes the crossed blade. See [branch controls](../tools/roster-map/design/visuals/README.md#before-showing-a-spell).

#### Plague Hound

Films 666–674 cover [Plague Hound](../godot/scripts/SculptedKennel.cs). Compare FirstKennel0671 and FirstKennel0672-single with the current films for the direction of the peel and number of runners. SecondKennel0667 shows the square light removed by restricting plasma to the solid cloud shapes. See [inspection results](../tools/roster-map/design/visuals/cast-checks.psv), [rule 45](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells) and the [recipient tests](../tools/roster-map/design/visuals/test_verify_cast.py). Fever Run on a lone foe now records one recipient at all speeds. Lullaby retains two targets with just one sleep in its single control. The off film for Sickbed has no response. The second bite of Festering Bite precedes the new marks.

#### Restless Spirit

For films 675–683 see [the nine studies](../godot/scripts/SculptedVigil.cs) and [individual results](../tools/roster-map/design/visuals/cast-checks.psv). The [body adjustment](../godot/scripts/RestlessSpiritBody.cs) and [cloth shader](../godot/shaders/spirit_body.gdshader) keep the body readable and suppress the untextured black ball. Display69.jpg in the local evidence folder covers ten poses each for 146, 10701 and 10771. Compare FirstVigil0678–0683 with the current films for the fill direction, thinner mist and rounder glints. The small blue ally comes back in the lantern light. The off control keeps the locket closed in 682 and suppresses Vigil completely in 683. Spark and film 488 have similar timing. Synchronized viewing separates the braided tail and two hanging weights from the other shot's bent frame.

#### Stitched Horror

Films 684–691 cover the [Stitched Horror](../godot/scripts/SculptedSutures.cs). Compare FirstSuture0687.mp4 against the revised throw and SecondSuture0690–0691 against the final apertures beneath the bodies. The [preview approach](../godot/scripts/Valley.cs) stops short of the target and returns after contact. The [checks](../tools/roster-map/design/visuals/cast-checks.psv) include the idle control, healing recipients and withdrawal at all three speeds.

#### Tunnel Worm

For U7b–d and W6 compare films 692–700 with the [plans](../tools/roster-map/design/visuals/cast-intent.psv) and [inspection log](../tools/roster-map/design/visuals/cast-checks.psv). The [nine casts](../godot/scripts/SculptedBurrows.cs) use the three worm bodies from Views60.log. Display60.jpg covers the two angles of each pose. Look for the mouth staying with the moving head in Sunder and for the last fang diving back through the vent in Breach. Resist leaves the guard without a spiral. The awakened Breach example breaks guard instead. The awakened Dig example shields Molar after the two challenges.

In [Cave Flood](../godot/shaders/gullet.gdshader) the water now falls below the faces as the guards recoil. Compare the one-foe recording in branches/single to the two returns in the base. Listen for one lock per pearl. Buried Splinters strikes at 1.60 and 1.96 on both branches. The second hit remains on resist. Compare the three silent Sinkhole controls in branches/off with the triggered hit and the resisted stun. The [negative test](../tools/roster-map/design/visuals/test_verify_cast.py) rejects missing controls, a wrong trigger, a playback line or an engine error. FirstBurrow0692–0700.mp4, SecondBurrow0692.mp4 and HighWater0697.mp4 preserve earlier failures under the local evidence directory. These are preview fixtures. Live trigger behavior and player acceptance remain open.

#### Veil Dancer

[Films 701–704](../godot/scripts/SculptedRibbons.cs) show the four shared casts. Compare Display66 and Views66.log to the moving hand at attachment 21. FirstSilk0701–0704 and SecondSilk0703 preserve the earlier studies. The blindfold now has two distinct eyes. The parasol spins above both heads and the broad veil lets both bodies show through. The clatter in Unmask requires falling porcelain. Web has one bell, two awakened and none on resistance. Compare the corresponding branch films at all three speeds and check-Hush.log in the local evidence folder. The [notes](../tools/roster-map/design/visuals/cast-checks.psv) retain the failures as well as the revisions.

[Films 705–709](../godot/scripts/SculptedRecital.cs) cover the five signatures. Compare the retained FirstDance0705–0709, SecondDance0705 and 0709 and ThirdDance0705 with the final reels. Follow the lifting pin in Sealed Lips and both tracks in Slow Dance. Lullaby has separate branches for one sleeper and full resistance. Curtain Call returns to the caster on resistance and sends the awakened bonus to the injured wolf on success. Midnight Kiss sounds a ring after the palm strike only against the sleeping guard. See RecitalListen1–3.log, check-Vesper.log and the [sound conditions](../tools/sound/spellcraft.py). Combat still needs to supply the actual status, gauge, damage and cooldown changes.

#### Wandering Shade

[Films 710–717](../godot/scripts/SculptedNightfall.cs) use the family’s intact 10553 appearance in the [study tour](../godot/scripts/SculptTour.cs). In display 4870 the base uses the same faint image as the luminous detail. The maximum texture alpha was 68 of 255. The local 10553 mesh attributes, triangle indices, nodes and animation samples matched 4870. Compare the local FirstShadeBody and FirstShade0710–0717 with Display68, Views68.log and the new films. The near-invisible 4870 remains a live appearance issue. The [review check](../tools/roster-map/design/visuals/verify_cast.py) requires the visible rig at all three speeds and a silent no-trigger control for Veil.

See the [inspection log](../tools/roster-map/design/visuals/cast-checks.psv), check-Veil.log and PassiveOff1–3.log. Compare the resisted grabs, poison, sleep, stun and silence, the awakened transfer, Dark Web and Haunting, and the blocked heal and absent passive under branches. SecondShade0716 and SecondShade0717 show the rejected route across a bystander and the narrow opening over the caster. The revised thread passes below the green guard and the runner enters beside the Shade. Recheck the actual bar and healing amounts, status durations and slot changes in combat. The full-frame comparison also flagged low contrast on retained:kind:48:1:Pounce outside this group. Its review remains open.

#### Earth Warden body

The three local Earth Warden displays combine a living rig with shatter pieces in the same geoset. [Body selection](../godot/scripts/EarthWardenBody.cs) switches at the first separation during Death and restores the live pair on revival. This also applies outside previews through the shared model loader. [Regression tour](../godot/scripts/WardenBodyTest.cs) with `--tour sculpt --key book:Dawnrock --warden-test yes` passed spawn, idle, run, attack, wound, shatter, fallen pose and revival on 171, 8550 and 11712 at 1×, 2× and 3×. Compare the local SingleBody.log, DoubleBody-745.mp4 and the rerendered film 745 as the caster leans over. The [two-sided camera check](../godot/scripts/BodyViews.cs) recorded front and rear views of idle, run, reach, fallen pose and restored idle for all three displays in each of Earth Warden, Ancient Protector and Bog Giant. See Views79.log, Views81.log and Views83.log and the corresponding body images under the local evidence folder. All nine displays showed one body. Other families still need their own review.

[Earth Warden](../godot/scripts/SculptedMantle.cs) films 738–746 use the hand effect attachment and [flowing ground](../godot/shaders/mantle.gdshader). Check Close738-3 and Close741-3 for contact, R2Test742 for the second lift and R2Test746 for transfer before the shear. See check-Duskrock.log, branches/resist for Sunder and Stone Hammer and branches/awakened for Dig and Earth Shelter. Future-turn triggers and other conditional branches still need live tests. Earlier work has no retroactive passes.

#### Last Appeal, film 1073

[Plan](../tools/roster-map/design/visuals/cast-intent.psv) · [observations](../tools/roster-map/design/visuals/cast-checks.psv) · [implementation](../godot/scripts/SculptedAppeal.cs). Nico preferred Gallows Step, film 1075. The earlier detached cuff remains under `shelf:wrist:book:Neth`. The next attempt obscured a bystander. Testing close to the hand also exposed a rectangular plasma texture. The new orb has a spherical mesh, carries the iron to the open flank and consumes the last plate before releasing vapor. The final study passed ten internal checks for the staged single hit. See local `_work/review/kept/Spellcraft` for ArmRound, ImpactClose, HalfExit, Half-1073, the reel-2x and reel-3x clips and Listen1–3 logs. The 3× release follows the shortened recovery. Combat still needs the actual counter trigger, awakened penalty, damage and status checks. Player acceptance remains open.

### Spellcraft audio review

U7b–d and W6 remain in review. The [sound brief](../tools/sound/spellcraft.psv), [extra layers](../tools/sound/spellcraft-layers.psv) and [mix decisions](../tools/sound/spellcraft.py) cover 593 preview casts. The bank through Marsh Crocolisk includes 1,554 local ElevenLabs takes for 394 prompts including retired material. 81 dedicated cues were drawn from the [original recordings](../tools/sound/casts.txt). Worldsplitter, Dire Wolf Howl and Moon Rush retain their [Vineyard recordings](../tools/vineyard/mix.py). [Alternate performances](../tools/sound/README.md#alternate-performances) draw from previously unused takes and do not increase the raw source count. The [playback tour](../godot/scripts/SculptTour.cs) loaded 593 of 593 at each of 1×, 2× and 3× plus the interrupted Arise test. See Listen1–3.log and ListenCut.log plus Interrupt2.mp4 and Interrupt3.mp4 in the local evidence folder. The [export check](../tools/sound/check_spellcraft.py) found 3,324 distinct speed mixes with signal at contact, including Summit Blow without the conditional chime and Pike Thrust without the reinforcement lock. All 594 AAC films decoded with a minimum waveform correlation of 0.9522 to the timed WAV. The interrupted channel loses its release at 1.18 authored seconds. The fixed-fps tour now stops the previous stream between cases and lets the headless mixer finish releasing the last one before shutdown. See MixerExit1–3.txt for the three-case replay with no leaked playback warning and Listen1–3.log for the full load check. Chrome at 1,350 and 375 CSS pixels opened both the normal and interrupted films with audio. Comparison pairs stay muted.

Listening led to removing the whistle under the wind and rotor, adding the bellow and vault slam, changing the static layer in both Thunder Lizard actions and lowering repeated healing tones. The cobble now breaks dry. A valve release replaced a vocal burp, and the furnace mixes separate glass, molten stone, steam and fuse sounds. Two distinct woody strikes replace the elastic hatchet bounce. Thin Air uses a glass stop with a shorter return ping. The rope creak and clay droplet replaced an animal sound and a high whistle in the Lasher takes. The full sound inventory contains 593 internally checked preview mixes, 103 existing cues to check and 884 actions needing dedicated sound. The 712-entry live action mapping is unchanged. Player review, native accents in context, live mixing, speakers, headphones and Android remain open.

**Next sound pass.** The local inventory covers 712 existing action keys plus 868 proposals. 519 borrow focus recordings. 188 have dedicated source files and five have the original mixes. Queue the 519 loans and 868 proposals for dedicated cues and the other 193 for a fit check. The separate event list covers 26 bank entries and nine local growth mixes. No provider request, audio generation or installation was part of the inventory.

## Spellbook design review

All 15 batches compiled from read-only inputs through [the design compiler](../tools/roster-map/design/books/build.py). The design register contains 150 families, 750 members and 4,560 slot records across two forms. Checks passed for SQLite integrity and foreign keys, same-grade reference joins, five elements, a shared basic, different signature rules, title uniqueness within a kit, HP scaling and the declared form change or trait unlock. The original Inquisitor constraints still hold for Sleep and Arise.

**Batches 11–15 · Phase 6, U7b–d.** The final 250 members have individual cast or trigger rules, play priorities and counters. Each family has five distinct jobs and a [comparison trial](../tools/roster-map/design/books/trials.psv). Of 250 awakenings, 32 improve S1, 42 improve S2, 95 improve S3, 55 unlock [individual passives](../tools/roster-map/design/books/traits.psv) and 26 unlock leaders. Thirty members have a passive third slot. Counting passive third slots and new passive traits together gives 84 distinct members across 41 families. We kept shared early moves to preserve the existing cast library and put the main sibling choices in signatures and awakenings. Same-grade references are design comparisons. The new trials have no measured outcomes yet.

**Regression check.** Compared the prior review archive against the rebuilt export by SQL rows. The first 500 members, 3,060 skill records, 506 traits, 500 reference records and all ten prior Markdown batches were unchanged. The remaining 1,000 base and awakened S1 and S2 records were unchanged as well. Counts of different rules and jobs measure coverage only.

Among the first 100 families, 85 have a passive third slot on at least one sibling, 95 use more than one reward category and 26 have exactly two second-skill names. Compared with the [earlier survey](AWAKENING-MAP.md), second-skill sharing is still less common. We retained existing second moves for the first review. The 500 rewards include 85 S1 improvements, 313 S2 improvements, 94 S3 improvements, five signature additions, two passive unlocks and one leader unlock. The sample of 475 existing members includes 37 high or low earlier team scores. None measures the new proposals.

The offline review was exercised in headless Chrome across both forms of all 750 members at widths of 1,350 and 375 px. Checked all three batch groups, individual batches, passive search, form switch, reset and the five-member comparison with a trial for each of the final 50 families. These design and layout checks inform R8, W1, W6, W7, W9 and W11. The corresponding runtime and touch checks remain open. The [batch scenarios](../tools/roster-map/design/books/tests.psv) describe expected behavior for future playtests. No new battle simulation, runtime abilities, AI, motion, audio or device measurements are claimed.

## Awakened names

[U1d](PRODUCT-SPEC.md#collection) uses the explicit [playable names](../content/war/awakened-names.txt). The final Release Game.Core run passed 125 tests. Checked base and awakened names for 500 members, trophy and level stability, the Water Warrior save round trip and the Wind Inquisitor assignment. The exported 500 rows differ only in 490 display names. Earth Warden and Stone Gargoyle retain their two sets. The original 150-family atlas rebuild changed those 490 plus 26 draft names. Stats, abilities, match results and review rows compared equal. Used a disposable copy to check migration of an existing note and rejection of an unknown renamed member. No fresh combat trial was needed for these display changes.

The proposed 150-family list includes both new Scarlet families. All 750 names are distinct, also across the ten additional reserve members. The longest is ten characters. Checked the names against the local reference unit list and exact spell names. In headless Chrome, checked 750 links, 500 playable and 250 proposed names, Scarlet and apostrophe searches, Agatha's comparison link, Oswin's search result, reset and page width at 375 px. Repeated all 750 comparison selections. These are browser and core checks. In-game typography, packaged builds and physical device use remain unverified for this change.

## Family comparison register

Rebuilt [Legends-Cousins](FAMILY-REFERENCES.md) from the read-only atlas and local export. Checked 150 proposed families plus two isolated reserves, 104 distinct primary reference families and 750 member pairs. All match natural grade. 695 match color within the family, four use same-color premium peers and 51 use another color. Each family focus resolves to a real effect on the pinned reference skill. The 26 individual trials include 15 Scarlet members, all nine flagged existing kits in the proposed five-star group and two other specialists. No individual trial crosses grades.

The database contains 481 distinct comparison members, 1,409 skill records and 2,446 effect records. Checked the Wind Desert Queen S3 area Sleep, two-turn quantity and seven-to-five cooldown against [the published kit](https://swarena.gg/monster/hathor). Raw effect metadata can disagree with skill text. The 54 linked Season 39 observations cover 87 pairs because reference members repeat. Local validation covers the 500 existing kits. The 240 retained design members and ten new Scarlet proposals have no scores.

Headless Chrome rendered 750 selections at 1350 px and checked 150 family layouts for horizontal overflow at 375 px. Exercised grade, high / low, spell study, element substitution, premium, RTA, reserve and Whitemane filters. This checks an offline design viewer. No gameplay, new simulation, balance result or physical device test is implied.

## Family role design

[Role review](FAMILY-ROLES.md) uses the local SWARFARM index. Group the First sheet by family, require one first awakening per element and count distinct archetypes. Of 155 complete families, 70 have one type, 58 have two, 22 have three and five have four. The raw base sample includes an additional complete family without five first awakenings. Keep those denominators separate.

In Legends-150.sqlite group the roster view by status and family. Of 100 playable families, 53 mix primary stats, 99 mix builds and 22 mix role labels. All 50 drafts mix builds and primary stats, but each inherits one role label across the family. These measures do not establish actual play styles. Rules.cs and Scaling.cs still use family-level healer checks. Review those before implementing a healer beside a non-healer.

The [Whitemane proposal](../tools/roster-map/design/SCARLET.md) has five jobs across three scaling stats. Checked the design rows for area Sleep on Wind, single-target Sleep on Dark and revival only on Light. Combat behavior, AI, numerical tuning and sibling swap results remain unverified.

## Mixed natural grades

Ran [grade-review.sql](../tools/roster-map/design/grade-review.sql) against the read-only atlas. The optional scenario preserved 150 families with five distinct elements each. Natural grades 1–5 counted 30, 70, 194, 243 and 213 members. Whitemane had five fives, Herod five fours and Mograine three fours and two fives. Summing the modeled per-member chances recovered all nine published grade rates and 100% per scroll. This tests the planning views only. The game still rolls using uniform family grades. Roster seat choices, premium elements and combat kits await review.

## Humanoid armor register

[Recipes and rebuild instructions](../tools/roster-map/design/ARMOR.md) accompany the local SQLite register. The Release scanner built successfully. The vanilla client tables and world export yielded 36 eligible tier sets and 31 different helmet and shoulder combinations. The 40 proposed outfits contain 262 visible assignments across 258 distinct display IDs. All 80 requested standalone model paths were present using exact race and sex suffixes for helmets. Fourteen raid combinations are reserved and 17 unclaimed. Scarlet Inquisitor, Champion and Commander use local NPC references 3977, 3975 and 3976. Their base uniforms share four displays. Champion and Commander have no live family IDs. The Inquisitor reference uses the female human helmet fit.

The full Scarlet chain was accepted for two trio members in a test copy. Assigning the same chest to the Orc Raider was rejected. On in-memory test copies, a second Might reservation, AQ plate alias, T0.5 reservation, duplicate Defias mask shape and a human helmet on the Dwarf Rifleman all failed validation as intended. Fit, texture coverage, dye treatment, animation, clipping and in-game silhouettes remain unreviewed.

## Member balance and family atlas

See the [design guide, queries and commands](../tools/roster-map/design/README.md). The scope is combat rules, effective spellbooks and a planning database. The 50 added families have no reward entries or combat simulation.

| Check | Observed |
|---|---|
| Automated | 124 Game.Core, 17 PackBuilder and 5 WowFormats tests passed. A transient PackBuilder directory move failed in sandbox temp. The complete suite passed with a workspace temp directory. Godot C# and Release RosterMap builds succeeded. |
| Formula audit | Increased the declared stat across both forms of 500 playable members. Verified strikes, stock and healer recovery improved. Checked the 254 alternate upgrades across 18 rules, actual Drain transfers, stacked Storm and Howl with and without Focus. |
| Catalog | 150 families, 750 distinct names, 1,500 sheets and 4,560 skill records. Matched 1,000 playable stat lines to an independent calculation. All elements match a reference. Checked SQLite integrity and foreign keys, no-op export, one edited row, stale hash, changed baseline and rejected design stats. Rebuilt from both source snapshots and a prior database, compared all non-review rows and verified review migration on unchanged and changed tuning. |
| Viewer | Headless Chrome rendered all 750 selections. Exercised filtering, forms, sibling navigation and reset. Checked 1,320 px desktop and 375 px mobile layouts. No game footage, device playback or frame-time claims. |

Controlled 3v3 auto combat places the awakened six-star level 60 candidate third, without glyphs or training. Use the same two allies, three enemies and combat seeds for every candidate in each round, then reverse sides. Compositions are drawn with replacement. A double wipe or unresolved fight at 180 turns scores half. Initial tuning used 192,000 fights with seed 172901. The comparison sample informed late adjustments to overlapping drain and buff turn cost. The validation sample was run after those decisions.

| Sample | Seed | Battles | Below 35% | 35% to below 65% | At least 65% |
|---|---:|---:|---:|---:|---:|
| Before | 77581 | 128,000 | 58 | 377 | 65 |
| After | 77581 | 128,000 | 32 | 448 | 20 |
| Fresh validation | 834257 | 384,000 | 16 | 461 | 23 |

These are **team scores**. The middle range is a diagnostic for this sample. It does not define rarity or a tier list. Fresh results still favor Priests and Wardens (61.9% and 61.6%) over Strikers (44.2%). Revisit Fire Sapling (79.43%), Wind Cave Bat (78.13%), Fire Felhound Keeper (30.08%) and Water Laughing Hyena (30.79%) with matched team roles. Campaign, dungeons, runed teams, manual play, other match sizes and the 250 proposed members remain unverified.

## Character progression

Use the [direction sheet](PROGRESSION.md) before evaluating the recording. Run `builds/first-call/Try Growth.cmd` after the First Call export for a disposable party. Try Awaken on the wolf, Evolve on the dragon and Train skills on the wizard. Reset preview restores the fixtures. Other allies are on the arrows. In normal play open an individual ally. The local review files are under `_work/review/kept/Growth`.

| Intent | Observed in the Windows review | Check against the quality bar |
|---|---|---|
| Know what will change | Both forms can be inspected. The Dire Wolf keeps its level and grade. With this build its HP goes from 2,565 to 2,928. The Wind upgrade adds 15% attack bar to Howl. | R8, W1, W11. Show the improved move, balance and destination when short. Actual equipped comparisons, no spending on preview. Moved the grade away from the model’s feet. |
| Recognize the same companion | Wind, Fire, Dark, Light and Water each start with the owned body. Five shards gather, the light breaks at 4.04 s, the new body settles and the result panel arrives. | S3, S4, R8. 6.50 s within the 5–10 s target. Removed eight stationary summoning crystals that read as extra shards. Extended the forest where the rotating camera saw beyond it. Family resemblance varies with the existing rigs. |
| Know which star was earned | Galestride moves from two to three. Dragon Guardian moves from five to six, stays level 50 and can reach 60. The existing stars remain as the new one drops into place. | U3, R8. The new star strikes at 2.49 s or 3.25 s. Final grade gets the longer build and ring. Both keep the same model. |
| Feel one rank of progress | Murloc Tidecaller gains its first rank. The wizard reaches +6. Trainer and eligible copy are distinct options. | W1, R8. 2.14 s, with a strike at 1.04 s. Increased contrast on the sockets, pulled the camera back for the leap and started the overhead swing earlier. Basic power is a scaling input, separate from damage dealt. |
| Leave safely | Compare, cancel a named copy, consume it, skip, replay, return, awaken, try the improved move, return to the correct ally, run out of shards and visit the map. | W11. Compared serialized profiles across previews and replay. Locked, assigned, equipped, last and stale copies refuse the transaction. Saving is disabled in the disposable tour. Persistence is checked separately through serialization. |

**Simulation.** `dotnet test ScrollsAndSlots.sln --no-restore` passed 119 game, 17 pack builder and 5 format tests. GrowthTests exercises the 500 member previews with gear, unchanged speed and fourth ability, increasing basic power, ranks one to six, all five promotions, copy protection, capped and underfunded actions, and profile round trips. These are data checks. No battle tuning changed.

**Capture.** Run the exported game with `-- --tour growth --film show --evidence <folder>`. For recording add `--fixed-fps 30 --write-movie <movie.avi>` before the separator. The local 1280 × 720 review `Progression.mp4` has nine chapters. Compared with the event start frame divided by 30 plus GrowthTiming. For each cue the loudest 10 ms stereo RMS window from −80 to +220 ms around impact was within 25 ms of the target. The source movie with music peaked at −4.56 dBFS with zero clipped samples. See `timing.txt`. This measures the rendered mix only. The nine growth tracks reuse local recordings and are in the private media manifest.

**Repeatable checks.** Use `--film checks` for the transaction path, `--film forms` for both models per family in one representative element and `--film show --cuts off --shake off --sound off --music off` for the quieter path. The circle and menus tours cover ordinary summoning, promotion, glyph enhancement, collection and shop regressions. The first catalog pass exposed a black emitter on the two translucent families and some tiny or low flyers. Changed the growth view and spirit materials. The first release lacked the new shader, so both export lists and the Android package check now include it. The repeated Windows release tour captured 200 previews across 100 families, including both spirit pairs. The checks, show, muted show, menus and circle tours passed. See `Release/`, `Spirits.jpg`, `Review.jpg`, `Release-checks.log`, `Catalog.log`, `Progression.log`, `Steady.log`, `Menu.log` and `Summon.log`.

**Open review.** Individual family gestures and visual continuity, new passive or signature designs, handheld layout, actual device audio latency and sustained frame rate remain open. Godot reports an Android editor setting lookup during headless Windows export shutdown. Check the running build and the log for each tour separately.

### Awakening appearance study

Run the debug project with `--fixed-fps 30 --write-movie <review.avi> -- --tour growth --film aura --evidence <folder>`. The silent comparison in `_work/review/kept/Growth/Awakening-Concepts.mp4` shows the same awakened model under the same lighting in all four columns. Read the [intent for each column](PROGRESSION.md#after-the-ceremony--exploratory). Wind wolf, Fire warrior, Dark wizard, Water tidecaller and Light bear each take five seconds. The final five seconds isolate the warrior's equipment. Review these at full size. This debug study uses a fixed orthographic camera. Its depth effect assumes this particular framing and needs separate treatment for combat, targeting and phones. No permanent appearance or combat change is implied.

**Follow-up on Windows.** Add `--look subtle` after `--film aura`. The debug project built with zero warnings or errors. The 1280 × 720, 30 fps silent capture `_work/review/kept/Growth/Awakened-Presence.mp4` compares Wind Dire Wolf, Light Forest Bear and Fire Human Warrior for five seconds each. Column one is the current awakened form. The last column combines the changes. Reviewed idle, step, turn and gear frames. The first bear breath appeared below the jaw. Replaced the neck anchor with the moving skull and adjusted each model. Reduced bright paw highlights. Thin facial marks are clearest at full resolution and weapon visibility depends on the angle. The larger study halo stays out of this pass. This checks the proposed look in the review camera. Full party, handheld clarity and performance remain open.

### Awakening map

On 21 December 2026, exported 500 effective previews and 1,530 skill slots from Game.Core. See [scope and interpretation](AWAKENING-MAP.md) and [reproduction](../tools/roster-map/README.md). The local data has 105 basic and 395 second-move changes, including 254 generic personal bar boosts. No signature upgrades. Counted 790 reciprocal non-material first awakenings, 85 second awakenings and 617 changed slot records. Reviewed the 77 listed upgrades of existing moves individually and linked each note to the source pair. The reference includes 3,162 forms and 5,448 skill IDs. Checked the reopened workbook, 17 worksheets, 14 filtered tables, 630 formulas, all 275 matched cells, summary totals and both sets of integer projections. Treat effect tags as approximate and separate this data audit from playtesting or device measurement.

## Campaign rewrite

### The Long Way Home

**25 December 2026 · Windows review.** D1, D2, D4, D7, D8, F6, F7, C1–C5, C7, G3, W8 and W11 in part. [Region plans and witness limits](LONG-WAY-HOME.md) · [Live script and notes](../content/war/journeys.txt) · [Recording sheet](CAST.md#the-long-way-home--regions-1140) · [Local evidence](../_work/review/kept/LongRoad/). The player chose release, survival and accountability for Voss with the cause of his lost control left unnamed. His later bargain and the route are working story choices. The original prologue, playable Northshire and the first ten incidents remain in place.

**Play.** On a first Normal visit, enter stage one, then defeat the seventh stage for the return. Use **Stories** on the region map for replay. The Windows preview in `builds/first-call` uses disposable progress. [Watch The Long Way Home](../builds/first-call/Watch%20The%20Long%20Way%20Home.cmd) starts at Durotar and plays onward without battles. Stories or Back returns to the book. [Try The Long Way Home](../builds/first-call/Try%20The%20Long%20Way%20Home.cmd) and [Try The Ending](../builds/first-call/Try%20The%20Ending.cmd) open the book at 11 and 40. Watch from here is confined to this viewer. The new dialogue clocks add up to 22 min 42 s, with individual scenes from 19.09 to 30.61 s. The full 80-scene clock is 31 min 8 s before loads, the opening and play time.

#### Picture and sound review

Reviewed the rough cut as rendered frames in route order, then sampled six points in each of the 60 new scenes. [Board log](../_work/review/kept/LongRoad/newBoards.log). The additional films below cover selected scenes at normal playback speed. The frame captures seek to cues and can catch the animation blend at the start of a gesture. Movies use Godot recording at 1280 × 720 and 30 fps. Changes and evidence are recorded in screen order.

| Regions | Observations and corrections |
|---|---|
| 11–14 | [Durotar](../_work/review/kept/LongRoad/Durotar-preview.mp4) holds the brother on one knee until the seal fails. His first steps and both voices are audible. [Continuous preview](../_work/review/kept/LongRoad/Crossing.jpg) advanced into the Barrens. The first camera lost the calf at the bottom. [Lower view](../_work/review/kept/LongRoad/Herd.jpg) keeps both animals in frame. [Moved the well and mill marks](../_work/review/kept/LongRoad/West.jpg) to clear blocked tracks and show the survey. |
| 15–19 | The initial Desolace script put a ferry exchange at the well. Replaced both captions and performances with the dusk truce, checked the transition to Fenn and kept the ferry incident in Feralas. [Fork](../_work/review/kept/LongRoad/Fork.jpg) and [shore](../_work/review/kept/LongRoad/Shore.jpg) show the guide, landing, lift crew, coins, horse and expedition. The actual dive, lift repair and hunt are reported. |
| 20–24 | A ridge obscured the man in the distance. Shortened his path and aimed at his moving position. [Silithus](../_work/review/kept/LongRoad/Witness2.jpg) cuts from witness to the memory, then returns to Mara. [Theramore through Ashenvale](../_work/review/kept/LongRoad/Garden.jpg) and [revised Auberdine](../_work/review/kept/LongRoad/Salve.jpg) show the approach, spoiled seeds and new growth. The garden and eggs use simple prop models. |
| 25–30 | [First review](../_work/review/kept/LongRoad/Heights.jpg) caught Voss blocking the bird. Follow the [released bird](../_work/review/kept/LongRoad/LetHerGo.jpg) directly. Heard the change of delivery on the memory of his hand in [Moonglade](../_work/review/kept/LongRoad/Sleep.jpg). The winter trail and pilot earn the return. Mara’s staff crossed her face in [Deadwind](../_work/review/kept/LongRoad/Price.jpg). Both speakers now keep their hands free in these exchanges. [Correction](../_work/review/kept/LongRoad/Door.mp4) holds on the door and writing before the accusation. Earlier memories share the opening paintings and dissolve back into the world. |
| 31–36 | Moved the [Harborage path](../_work/review/kept/LongRoad/Village.jpg) clear of the stakes. Checked the horse and collar at [Nethergarde](../_work/review/kept/LongRoad/Forge.jpg), centered the [bent key](../_work/review/kept/LongRoad/Keys.jpg) and checked the ore beside the load. [Aerie Peak](../_work/review/kept/LongRoad/Flight.jpg) now faces an open flight path. The bird uses the available hippogryph model. |
| 37–40 | [Silverpine and Brill](../_work/review/kept/LongRoad/Irons.jpg) separate collar and seal. Moved the prisoner clear of the cart in the revised [road shot](../_work/review/kept/LongRoad/Flight.jpg). [Andorhal](../_work/review/kept/LongRoad/Chapel.jpg) uses a second actor for the relay. [Packaged ending](../_work/review/kept/LongRoad/Homecoming.mp4) reaches the book again after the release, spoken surrender and two calls. The four new oil panels animate with camera movement, brush reveals, drifting light and threads. The hand opens across painted poses. |

[Ground check](../_work/review/kept/LongRoad/paths.log) sampled 64 points on each of 104 ground segments across the 30 new locations using the private placement grid. Moved seven sets of marks and shortened paths where blocked cells or roofs intersected the walks. The final sampled centerlines cleared the mask. This does not certify the full actor footprints, flying paths or every camera frame. The grid and rendered observations have different limits.

#### Checks and limits

- [Voice audit](../_work/review/kept/LongRoad/audio-check.log) matched 240 different lines to directions, request voice IDs and indices. All 240 mono 24 kHz files have signal with headroom and total 983.66 seconds. All 4,573 private inventory hashes passed. The 243 submitted takes include a declined take and two replaced performances. Recorded gross generation prices total about 8,492 credits against the 12,000 limit. Quotes totaled about 9,635. The balance after any refunds was not independently verified. No credentials, raw service responses, client files or rendered media staged.
- [Windows build](../_work/review/kept/LongRoad/windows.log) and [preview](../_work/review/kept/LongRoad/PreviewExport.log) both exported and ran. Godot logged an Android ADB editor-settings error on exit after packing. [Debug client](../_work/review/kept/LongRoad/build.log) built with 29 warnings in other scripts. [Opening](../_work/review/kept/LongRoad/SteadyOpening.log) passed scripted resume, starter checks, inspection, skip, replay, seven fights, shared claims and Westfall with sound, music and camera cuts off. [Adventure](../_work/review/kept/LongRoad/Destinations.log) passed map, Stories and destination navigation.
- Run `--tour chapters --film voices --stills off` with movie audio active to check Next, Skip and Back. [Packaged replay](../_work/review/kept/LongRoad/FinalVoices.log) reached 80 scenes, 320 voice starts and identical serialized progress. [Steady replay](../_work/review/kept/LongRoad/SteadyAll.log) with `--film steady --cuts off --music off --sound off --stills off` reached 80 scenes, zero starts and unchanged progress. [Finale viewer](../_work/review/kept/LongRoad/EndBook.log) used `--tour storybook --region 40 --play through`. Use `--tour chapters --film reel --region 30 --count 1` for a natural two-scene film. These are test profiles.
- [150 .NET tests](../_work/review/kept/LongRoad/suite.log) passed, including 281 possible clear counts on the previous itinerary, earlier accounts with gaps, moved last trips, claims, scene flags, repeats and the 280-stage traversal with 40 boss repeats and region reloads. The traversal used a geared level-60 test roster. An earlier ungeared fixture lost at Ambermill. Corrected a remapping error where partial clears followed a new slot. [Tests](../tests/Game.Core.Tests/WarTests.cs) cover progression wiring independently of the difficulty curve.
- [Repository boundary](../_work/review/kept/LongRoad/guard.log), [catalog](../_work/review/kept/LongRoad/catalog.log) and [four workflow tests](../_work/review/kept/LongRoad/workflow.log) passed. History and index checks cover the existing index. No publication or staging performed.
- Still open for review are ordinary-strength progression and every possible first-visit interruption, loss, difficulty and repeat combination in the live game. No complete fresh-player screening or line-by-line listening pass, physical Android touch or performance measurement. The shared live camera and rigs repeat across several conversations. Some events occur off screen and some motion uses held poses. No player acceptance of these scenes is assumed.

### Inked prologue studies

**22 December 2026 · Standalone Windows renders.** D4, F1, C2–C4 in part. [Premises and shot plan](OPEN-HAND.md#colour-and-motion-studies--22-december). The player declined the simplified art in the first pass. The revised experiment uses generated inked key poses, sequential drawings and animated overlays. The playable film and cast remain unchanged. No approval of the new look is assumed.

| Local film and sampled frames | Review and corrections |
|---|---|
| Southshore (film deleted) · [Sequence](../_work/review/kept/Ink/Southshore-review.jpg) · [Rescue](../_work/review/kept/Ink/Southshore-ending.jpg) | Checked the flock, pointing direction, wave line and rowers. The hull passed over the rocks in the first ink pass. Moved the shot away from the rocks and hid the keel behind the crest. Added separate drawings for reach, grasp, lift and recovery before Voss finds Nell. These are cuts between poses. |
| Two Notes (film deleted) · [Sequence](../_work/review/kept/Ink/Two-Notes-review.jpg) · [Exchange](../_work/review/kept/Ink/Two-Notes-ending.jpg) | Checked the open fingers before flight, the transition from the window to the meadow and the separate running cycles. Adjusted foot height on the path. Replaced a laughing pose on the whispered line with Nell leaning in, Mara listening and Nell waiting. Checked both whistle cues against the recording. |

Both final files decoded through 720 frames in exactly 30 seconds each, 1920 × 1080 at 24 fps with stereo 48 kHz AAC. Peak levels were −6.3 and −4.2 dBFS respectively. Listened to the mixes and checked the embedded English tracks against their source captions, nine cues and ten cues. Corrected a draft that included dialogue from the following live scene. No unrelated Northshire cues remain.

Run the [renderer](../tools/colour-studies/studio.cjs) from the repository root with Node, `@napi-rs/canvas` 0.1.100 and FFmpeg on PATH or in `FFMPEG`. Use `node tools/colour-studies/studio.cjs sea` or replace `sea` with `sun`. [Timing and staging](../tools/colour-studies/ink.cjs) use local art sheets under `_work/review/kept/Ink/art/` and the three private `muster-memory` tracks in `_work/war-media/`. Generated art, movies and audio stay out of version control.

Sampled visual review and audio checks only. Close-ups use held expressions with limited animation. No full lip sync, uninterrupted fresh-viewer screening, game integration, phone performance, input, replay or save checks. The Hyjal study remains a proposal.

### The Open Hand · Windows review, 21 December 2026

[Premises, incoming cause, story links and staging](OPEN-HAND.md) · [Cast and local rebuild](CAST.md) · [Current direction](CAMPAIGN-DIRECTION.md)

Review scope covers D1–D2, D7–D8, F1–F7, C1–C7, S1 and S4 in part. The developer review used game renders, selected frames and audio excerpts, plus scripted input and simulation. The user authorized extending the work after personal review through Hogger. [Elwynn review](OPEN-HAND.md#elwynn-review-before-expansion) records the issue found and the change made before expanding the route. No audience verdict or measured device performance is implied.

Private evidence is in `_work/review/kept/Ash/`. Watch `The-Open-Hand.mp4` (13 min 43 s, 28 chapter markers). The review edit joins the opening at the party decision to the story viewer and omits the intervening battles. `Opening.mp4` keeps the live handoff through the first combat input. `Kingdom.mp4` and `Highlands.mp4` cover the two sets of five regions. `Try Opening.cmd` and `Try Campaign Stories.cmd` in `builds/first-call/` use disposable progress.

#### Observations in story order

| Place | Entrance or first part | Return or consequence |
|---|---|---|
| Southshore and Karazhan | The rescue leads from the gulls to Nell, then to her father’s question. The closed door and years of study precede Mara’s invitation. | The summer signal sounds in both directions. The lesson of the open hand precedes its failure. See `StoryA.jpg`. |
| Hyjal | The lower crossing and the heights are identified before the collapse. The debris has a sound and a pause before the watcher. | The rite precedes Voss’s failed command at 197 s. Impact cuts to black, dawn and Nell’s body. Mara’s question gets no reply. The paintings convey the change primarily through Voss’s face and the failed command. Check independent comprehension of the geography and hand gesture with a fresh viewer. |
| Northshire | The mare, fleeing workers, armed line and advancing reinforcements occupy the same lane. The first camera crossed Tom’s shoulder during Mara’s call. `CallBefore.jpg` and `CallAfter.jpg` show the correction. | The bear emerges in front of the line. Wind, Water and Fire each form and burst before inspection. The first combat input is still on the player’s side. See `Muted.jpg` for the steady alternative and `Played.jpg` for the journal. |
| 1 · Elwynn | A shoe leads into a tracking shot. `Find.jpg` shows the girl wave from the cart after the first cut ended on a wheel. | Tom’s sister survives. A purse and the talk about the masons lead to the empty wagon. Checked the recovered claim and Westfall map in the playable run. |
| 2 · Westfall | Edwin refuses the purse beside a working farm. The horse crosses and the voice turns from dry humor to his brother. | The rescued brother bakes. Edwin’s second brother explains why we deliver food east. The loaves are described in dialogue. |
| 3 · Duskwood | The knock pattern and the visible knot precede the rescue. Fixed a seal that disappeared into the sloped ground. | The seal fades and the man leaves the graveyard. Mara names the technique. The cart, rather than an accusation, motivates the trip. See `Knot.jpg`. |
| 4 · Redridge | Lakeshire’s shoreline frames Hale’s breathless account of unsuccessful crossings. The far bank is outside the frame. | A survivor crosses behind the pair. Hale counts six and jokes about his own rescue. The ram mark prompts a return by tram. |
| 5 · Dun Morogh | Bren runs into the snow scene at Kharanos. The camera descends to dwarf height. | Changed the first double of the returning child. The pair walk together while Bren reports the broken die. The stamped crate predates the destruction. |
| 6 · Loch Modan | The blue line is legible on the survey after clearing the staff from the close shot. Aldis explains the lower gate. | The freed workers and one extra shackle explain the trap. The flood warning motivates travel through Dun Algaz. |
| 7 · Wetlands | Shifted the harbor angle beyond a flat wall. Hale recognizes the party. The runner stays off the Alliance street. | The pause before the boy’s fate is audible. Hale describes the dive and gives the warning. This is reported action, not a staged boat rescue. |
| 8 · Arathi | Guards hold the refuge behind Bren. His permission expires at sundown. No civilian enters Hammerfall. | The camera finds the rescued witness when Bren describes the buyer. A watcher and Southshore connect the sale to Mara. |
| 9 · Hillsbrad | Finn’s herring debt returns us to the docks and establishes familiarity. The loft is a nearby destination. | Finn initially blocked the healer for the exact duration of the whistle. `Port.jpg` and `Whistle.jpg` show the corrected reverse. The sound matches Nell’s original two notes. |
| 10 · Alterac | The offer is readable through Mara’s spoken response to the letter. Changed the gesture that lifted the staff over her face. The party divides the rescue. | Replaced the exposed guard likeness with a cloaked figure at a distance. Moved a wheel out of the shot and reframed the last exchange. `Release.jpg` shows the departure, breaking seal and prisoner approaching Mara. No controller is named. |

#### Reproduction and boundaries

- In the Windows export use `--tour opening` and repeat with `--cuts off --sound off --music off`. `Playtest.log` and `Steady.log` reached the seven-stage pass, reload, inspection, shared claim, voluntary replay and Westfall. The opening and ending played exactly twice in total across the first seven battles. The opening’s three grants and random state survived replay.
- Use Godot movie recording at 30 fps with `--tour opening --film elwynn` or `--tour chapters --film south` and `--tour chapters --film north`. `Kingdom.log` and `Highlands.log` each logged ten completed scenes, forty voice starts and unchanged serialized progress. The quicker navigation check uses `--tour chapters --film voices` with movie audio enabled. `After.log` passed 20 scenes and 80 starts with tap, Next, Skip and Back. A dummy audio driver without movie capture suppresses starts. The earlier `Voices.log` records that invalid setup.
- The .NET suite passed 138 tests (116 game, 17 pack builder, 5 formats). `TenZoneTraversalKeepsFirstWinsAndEachBossOnItsOwnMap` exercised 70 campaign fights with level-60 allies, 10 boss repeats, region reloads, glyph sets and Normal gates. This checks wiring independently of difficulty. `OldDurotarClearsNeverBecomeWestfallClears` checks an earlier account with 14 clears, a chest, medals, scene flag and last boss. Previous credits survive. A repeat whose old party exceeds the moved region’s cap stops at its summary with settled rewards retained.
- `manifest.log` verified all 3,821 local media hashes and nonempty, unclipped voice files for all 80 lines. Local generation receipts total 111 new performances and about 4,258 ElevenLabs credits. Some approved takes are reused. No media or account files are staged. `export.log` records Godot’s editor shutdown warning about Android ADB settings after the Windows pack completed. The executable ran successfully.
- Open checks include normal-strength progression beyond Elwynn, phone performance and touch, human feedback on the painted viewpoint and pacing, and a complete real-time review with a fresh player. The later stories remain unapproved. The ten-zone viewer intentionally excludes the retired route. Existing battles continue beyond it.

### Earlier design review

**21 December 2026 · Design review only.** D1, D2, D7, D8, F1, F2, F6, F7 and C1–C7. [Campaign direction](CAMPAIGN-DIRECTION.md) governs new work. The [archived board](LAST-MUSTER-ARCHIVE.md) and playback tests below belong to the previous story. No new cinematic, route, media, migration, performance measurement or player approval is implied by this entry.

| Next review | Evidence to collect | Reject the cut if… |
|---|---|---|
| Read the opening without images | Ask a fresh reader why Voss wanted a place at Karazhan, why he taught Mara, what he saw and what he chose. Record what they believe happened to each character. | The incantation seems involuntary from the outset, the demon appears loyal, Nell is merely missing, or the controller is named as fact. |
| Watch Hyjal silently | Sketch both groups and the watcher’s line of sight. Mark the cost, loss of control, last thing Mara sees, blackout and discovery at dawn. | Viewers place Nell inside the sacrifice or give Mara knowledge from Voss’s private viewpoint. |
| Play Northshire through the first fight | Record overhead paths and an uninterrupted player view. Repeat with a steady camera and with muted captions. Check close ground detail, equipment in motion, background activity, enemy distance, the guard line and the wolf’s destination. | The pair seem to know one another, the player cannot tell why both summon, the wolf runs toward the abbey, or the first fight repeats the introduction. |
| Check the first-time contract | Play naturally, skip at each handoff, interrupt, reload, lose, retry, clear, repeat and manually replay. Compare roster, claims, random state and seen flags. | Any grant repeats, a starter is lost, a completed scene auto-plays, or replay changes progress. |
| Before extending the route | Personally review the complete Northshire sequence through Hogger. Then map the next travel leg, controlling faction, access and incentive. Compare rewards, difficulty and unlocks before and after remapping an existing save. | Prior tests of the old route are the only evidence, a friendly meeting ignores faction control, or a moved region inherits another’s progress. |

Record the verdict and corrections against each open [checklist item](../ONGOING_SPEC.md#cinematics). Keep full-speed PC and Android captures separate from simulated results.

## Playtest evidence

### The Last Muster

#### Voiced regional scenes · 21 December 2026

**Windows First Call** · managed DLL prefix `7F03A9F31E63BBA5`. See [J2a](PRODUCT-SPEC.md), [C3](../ONGOING_SPEC.md#cinematics), [cast](CAST.md#regional-dialogue) and [direction](STORYBOARD-SPEC.md#directing-a-region). Local review folder `_work/review/kept/Voices`.

- **Coverage.** Each of 20 regions has a four-line opening and a four-line ending. Reused the 20 recorded closing performances. Matched 140 new ElevenLabs generation receipts to their prompts and voice IDs. They total 5,969.403 credits. The full set has 160 distinct PCM files and 809.8 seconds of recorded dialogue. The new mono files add about 31.2 MiB. Checked all 3,807 manifest hashes. See `audit.log`. Raw takes and receipts stay private.
- **Timing and mix.** Both speakers use the waveform envelope on rigs with a jaw bone. The next line waits for recorded speech, a reaction interval and minimum caption reading time. The score eases down 5.5 dB during the exchange. A line advance stops the previous voice and resumes the ambience. Listening checks covered a sample of each new role, Elwynn in the game mix and the two-note revelation. Check individual accents and inflections with the player before treating the new cast as approved.
- **Review.** Capture the release with `--fixed-fps 30 --disable-vsync --write-movie <path.avi> -- --tour chapters --film cast --evidence <directory>` for five early scenes. Use `--film yes` for a selection across the campaign or `--film voices` to exercise all 40 replay buttons and advance every line. The movie driver enables sound in the automated checks. The silent driver alone can check the envelopes and timings without audio output.
- **Results.** The first capture ran ahead of the final region's audio delivery. After the complete install, `Replay.log` recorded 160 playback starts across 40 scenes via Next, Back and Skip, with an unchanged profile. Scheduled scene time is 17 min 43 s. `First-scenes.mp4` and `Campaign.mp4` ran five and seven scenes respectively at normal story pace, covering ten distinct scenes. The final logs are free of runtime errors. The remaining thirty scenes were checked with rapid advancement. This does not replace a real-time listening pass.
- **Regression.** All 136 .NET tests and the release Elwynn opening tour passed. The editor still logged the Android ADB settings error on shutdown after the Windows pack was written. The captures use fixed-rate Windows playback. Android mix, performance and playback on physical phone speakers are unverified.

#### Two scenes per region · 20 December 2026

**Current review build.** [J2a](PRODUCT-SPEC.md), [C5](../ONGOING_SPEC.md) and [Directing a region](STORYBOARD-SPEC.md#directing-a-region). Windows First Call managed DLL hash prefix `74DDE2F7654697D0`. Local evidence in `_work/review/kept/Region`. The campaign section below this entry describes the superseded per-stage prototype.

- **First visit.** The release `opening` tour completed seven Elwynn battles, skipping both the arrival before the vineyard and the ending after beating Hogger. The tour checks that another opening request during stage one declines, that settlement precedes the ending, and that exactly two region scenes fired. It round-tripped the profile, checked only stage index zero was marked seen, and continued through the Lunar claim to Durotar. See `release-opening.log` and [OpeningTour](../godot/scripts/OpeningTour.cs). This used in-memory saves. A forced process exit, loss followed by a live retry and a repeat boss fight remain manual checks.
- **Replay.** The release `chapters` tour tapped both replay buttons in each region and all nineteen page advances. All 40 returns preserved the serialized profile. The tour sampled six views per scene, including returns via Back and Skip. The separate movie pass let seven scenes play to the end and checked the profile on return. See `release-chapters.log`, `Chapters.log`, `Region-Book.png`, `Region-01-0.png` through `Region-40-5.png` and `Chapters.mp4`. The schedule totals 17 min 49 s excluding loading, 22.90–31.33 s per scene. All 20 ending voice tracks reported a positive duration. Other exchanges have captions, music and effects. The review reel includes later story reveals.
- **Location and performance.** The local bake used 52 existing world tiles for 20 bounded locations. Verified the tile selections against the local Azeroth Quest manifests. The regular extractor adds 35 tiles to the base recipes for an independent build. The new full extraction from scratch remains untested. Scout captures preceded final actor marks. Checked the Dolanaar tree sightline, Kharanos snow exposure, the mended horn and the witness close-up. The pack has 18 separate speaker models and 3,667 verified manifest entries. See `Scout.log`, `bake.log`, `cast.log` and the check sheets. This work covers the cinematics. Combat still uses its existing arena sets.
- **Prologue.** The painted road and Mara’s new take replace the fever letter. Checked the footsteps, refugee cart, warning, sight of the undead and transition to the Scourge in `The-road-south.mp4`. One new voice generation used approximately 67 credits. `The-Last-Muster-and-Three-Calls.mp4` combines the new opening capture with the previously recorded starter sequence from `Place/Trio.avi`. The 4 min 43.53 s file decoded end to end. See `Master.log` and `Complete.log`.
- **Checks and limits.** All 136 .NET tests passed (17 compiler, 5 format and 114 game). The editor logged an Android ADB settings error on shutdown after saving the Windows pack. The exported opening and chapter logs were clean. The tours ran at fixed 30 fps on Windows. They do not measure frame rate or load times. Still check Android memory, load time, readability, both camera modes, natural playback of the remaining scenes and uninterrupted progression beyond Elwynn.

#### Southshore to Arathi · earlier prototype · 20 December 2026

**Review scope.** [F1, F2, F6, F7, C1–C4, S1 and S4](../ONGOING_SPEC.md). Read the [storyboard](STORYBOARD-SPEC.md), [first chapter](FIRST-CHAPTER.md) and [voice record](CAST.md). The Windows DLL SHA-256 starts with `39E588056CDEFD63`. Run `builds/first-call/Try Opening.cmd` for a disposable playthrough. Use `Try Campaign Stories.cmd` for an unlocked viewer with spoilers through Arathi. The ordinary game unlocks scenes through play. The new direction and dialogue await player review.

**Picture and sound.** The 237-second memory keeps the landslide and the live Northshire handoff. Eight new painted elements cover the Southshore rescue, apprenticeship, whistle, defenders, shield and empty seat. The horn starts at 129.65 s. At 149.14 s Mara moves over for Nell. The revised framing keeps Mara’s hand and the empty bench visible. Reused Nell and Mara’s two-note interval for the mended horn and final whistle. The local ElevenLabs receipts total approximately 1,548 credits for this revision including discarded takes and the twenty aftermaths. No media is generated at runtime. Checked 2,948 local manifest entries against the files.

**Starter reveal.** A scripted tap on each call triggers light gathering, the burst at 1.04 s, entrance and individual star hits. The next line and skill inspection appear after landing. Checked the rendered video and audio of all three. `--tour opening --film trio` asserts three companions, zero summons and ten Normal plus six Arcane scrolls. The ordinary circle tour covered Normal rare, Arcane 4/5, Lunar, skip, ten, repeat, inspect, awakening, evolution and enhancement. The steady, muted opening tour reached the wolf and displayed sound captions. The opening capture, muted pass and circle pass preceded the final region-only staging and replay-test edits.

**Campaign.** `--tour opening` exercises the starter checkpoint, inspection, skip, replay, the first manual action, seven actual Elwynn fights, the first-clear scene, all seven seen flags after reload, claims and Durotar. `--tour chapters` drives the story buttons and nineteen region advances. Sampled 140 introductions and 20 aftermaths and compared the serialized profile after each return. All 20 voice lengths were positive. Combined scheduled time is about 27 minutes 27 seconds. A separate real-time sequence in movie mode samples 14 scenes across the route. The exchanges are subtitled with foley and score. Only the aftermaths have recorded readings in this part of the campaign. The encounters use eight recurring staging patterns. Do a full uninterrupted playtest beyond Elwynn, check individual gestures against the lines and test on Android before sign-off.

**Evidence.** Local only under `_work/review/kept/Place/`. `The-Last-Muster-and-Three-Calls.mp4` joins matching game captures at the second Abbey beat and includes scripted taps. It decodes to 8,506 frames at 1280×720, fixed 30 fps, 283.53 s, −3.4 dBFS peak. `Starter-Calls.mp4` is the 21.63-second excerpt with all three calls. `Chapters.mp4` is the campaign sample. Check `Flock.jpg`, `Held.jpg`, `Starter.jpg`, `Review.jpg`, `Art-direction.md`, the tour logs and `tests.log`. Single-worker .NET tests passed 17 pack, 5 format and 113 core tests including two new profile checks. The editor still reports an Android ADB setting error at shutdown after the Windows export. No measured device performance or Android interruption results in this pass.

#### Earlier cut

**20 December 2026 · The unanswered horn.** [F1, F2, F6, F7 and C1–C4](../ONGOING_SPEC.md#cinematics). The player liked the rockslide and asked for more space before and after it, a reason for the gryphon, the connection between the two armies, an explanation of the circle, the player’s four years away, a younger face for Mara and a new Nell audition. The earlier [opening treatment](LAST-MUSTER-ARCHIVE.md) and [cast list](CAST.md) are in review. Run `builds/first-call/Try Opening.cmd` with the updated local pack. The Windows DLL SHA-256 starts with `8D6806BB87A39E35`.

**Pacing and audio.** In the 237-second memory, 31 illustrated shots include 14 new paintings. The horn starts at 129.65 s. After the wait and Mara’s recollection, hear the first clash at 140.15 s. Mara describes the ridge and the absence of relief before the mountain line at 158.16 s. Keep the original relative timings from there through the answering whistle. The dawn exchange finishes near 187 s. A separate sequence follows Voss, Mara and the player into the first call. Reviewed the mix including Nell’s new performance, the battlefield, the slide and the wolf. ElevenLabs MCP generation records total 995.73 credits for 14 lines and two effects. Nothing is generated during play.

**Appearance and pack.** `war-mara` reads display 10129 from the player’s Vanilla data, keeping skin 2, hairstyle 15 and hair color 9. Compared the available faces and selected 8 in place of 13. The new atlas differs only within the two face regions (x 0–127, y 160–255). The wizard GLB keeps its previous hash. Six body materials receive local overrides in Northshire. See `faces.png`, `Mara-before.jpg`, `Mara.jpg`, `face-build.log`, `face.log` and `audit.txt`. Verified all 2,910 entries in the local manifest against the pack. The compiler built without warnings.

**Checks.** The release opening tour passed resume, inspection, skip, replay, unchanged claims, the first battle, seven stages and Durotar. The fixed-camera film tour with sound and music off reached the wolf with both early whistles, combat, rockfall, Mara’s reply and the wolf captioned. All 65 memory captions are ordered without overlap. The first review caught the last word of “Burning Legion” clipped in the caption. Split the line and added a width check to the opening tour. See `release-opening.log`, `muted.log` and `tests.log`. Single-worker tests passed 17 pack, 5 format and 111 core tests. The Godot editor logged the Android ADB setting error after completing the Windows export. Android hardware, realtime pacing and interruption on device remain unverified.

**Final captures.** In `_work/review/kept/Answer/`, `The-Last-Muster.mp4` includes eleven chapter markers, the illustrated sequence, Northshire and a scripted tap on Call the wind. The live game waits for input. `The-Unanswered-Horn.mp4` isolates the goodbye through the title. Windows capture at fixed 30 fps decoded to 8,095 frames at 1280×720 over 269.84 s, peak −3.5 dBFS. Use the film command below with a limit of 8,450 frames. See `Master.log`, `decoded.log`, `Film.jpg`, `Art-direction.md` and the `Check` stills at 79, 81, 84, 201 and 231 seconds. Verified the two captions in full, the sanctuary and the return to Northshire. Listened back to the fighting in the final excerpt. Both film runs reached the first response with no logged runtime errors or caption width warnings.

#### Earlier 105-second memory

**20 December 2026 · Two notes at Hyjal.** [F1, F2, F6, F7 and C1–C4](../ONGOING_SPEC.md#cinematics). The player liked Mara’s voice, the illustrated style and Northshire. The revision expands the 35-second memory to 105 seconds and keeps the interactive sequence. Run `builds/first-call/Try Opening.cmd` with the local media installed. The Windows release DLL hash starts with `2ACDF6D27B1AC5AA`. Use the film tour command below with a 4,600 frame limit if setting a timeout.

**Second cut.** See `_work/review/kept/TwoNotes/`. The Windows export rendered the prologue and Northshire through the scripted first response at fixed 30 fps. `Two-Notes.mp4` covers only the memory (3,150 frames, 105 s, peak −5.7 dBFS). `The-Last-Muster.mp4` includes Northshire (4,135 frames, 137.84 s, peak −4.9 dBFS). Both decoded at 1280×720. See `memory-decoded.log`, `decoded.log`, `Release.log`, `Art-direction.md`, `Sequence.jpg` and `End.jpg`. Checked the 17 compositions, reframed the goodbye to keep both faces visible and added a close-up of Voss for his question. These are offline captures. They do not establish realtime pacing.

**Listening review.** The [cast sheet](CAST.md) records the eleven additional dialogue takes and four effects. Their ElevenLabs records total 621.27 credits. The original Mara and horn recordings remain in use. Replaced a metallic ring in the slide with stone impacts. Listened to the exported meeting, whistle lesson, collapse and final exchange. Check the break around 1:20 and the whistle around 1:27. The score, voices and effects are separate local stems. The revised story, Nell and Voss are pending player review.

**Checks.** The Windows release passed `--tour opening` (resume, starters, inspection, skip, replay, battle, seven stages, Durotar and shared claims) and both film runs. With `--sound off --music off --cuts off` the captions included both whistles, the horn and the rockfall. No runtime errors appeared in `release-opening.log`, `Release.log` or `muted.log`. The Godot editor logged the Android ADB setting error at shutdown after completing the Windows pack. The single-worker test run passed 17 pack, 5 format and 111 core tests (`tests.log`). Physical Android and interruption on device remain open.

#### Earlier 35-second memory

**20 December 2026 · Windows review.** [F1, F2, F6, F7, C1–C4](../ONGOING_SPEC.md#cinematics). Use `builds/first-call/Try Opening.cmd` for a disposable player. The release DLL SHA-256 starts with `72FE8A2FBE1E6A5F`. In the game, use the Elwynn journal to replay. The first two sequences lead into Call the wind. Keep the starter order, claim counts and scroll stock unchanged.

**Rendered evidence.** In `_work/review/kept/LastMuster/`, `The-Last-Muster.mp4` contains the opening and a scripted tap for the first starter. Captured in the Windows export at fixed 30 fps with game audio. The clip fades out at the end. Decoding yielded 2,035 frames at 1280×720 in 67.84 s with a peak of −4.8 dBFS. Use `--fixed-fps 30 --disable-vsync --write-movie <movie.avi> -- --tour opening --film yes --evidence <directory>`. See `Release.log`, `decoded.log`, `Overview.jpg`, `road-coverage.jpg`, `Call-journal.png`, and `Art-direction.md`. A first pass had a banner in front of Mara, vines in the lane, a tracking shot obscuring Tom, a ribbon fold triangulation error and an overlong journal header. Reframed, restaged and checked the replacement capture. Illustrations, the chestnut and audio stay in the local pack.

**Audio.** Listened to the six source recordings and the mix. ElevenLabs MCP generation records show 361.46385 credits in total. [Cast and reference prompts](CAST.md). The [offline mixer](../tools/sound/muster.py) uses separate voice, score and effects stems. The jaw follows speech energy on the available human rigs. Precise phoneme animation, voice casting approval and the later starter dialogue are open.

**Checks.** The Windows release opening tour passed, including a profile round trip at the Abbey and Tidecaller, inspection, skip, untouched replay, guided target selection, seven stages and the Durotar handoff. The automatic film tour also reached the starter with sound, music and cuts switched off using the dummy driver. The circle and sound tours passed before the final adjustment to the pursuit camera and guard timing. See `release-opening.log`, `muted.log`, `release-circle.log` and `release-sound.log`. The first parallel test run stalled. The single-worker run of `dotnet test ScrollsAndSlots.sln --no-restore -m:1` passed 133 tests. See `tests-single.log`. Godot printed the known Android ADB setting error on editor shutdown after writing the Windows package. Runtime checks logged no errors. Physical Android, realtime frame pacing, OS interruption on device and player review remain open.

### Arcane Surge

**20 December 2026 · Brighter buildup.** The player approved the visuals and requested a more cheerful buildup for [S1 and S2](../ONGOING_SPEC.md). The [U5b](PRODUCT-SPEC.md#collection) trial uses a major chord and soft, rising notes that move between the ribbons. In the installed Windows sound pack, only `veil`, `surge` and `breach` changed. The remaining 2,890 PCM clips matched the previous pack byte for byte. The packaged sound tour and all six summoning tests passed.

**Recordings.** See `_work/review/kept/Sunrise/` for `Three-star-scrolls.mp4` (Normal, Arcane, Lunar), `Arcane-4-and-5.mp4`, `scroll-tests.log`, `clips.log` and `playback-checks.txt`. All five fixed-rate Windows captures passed. Normal 3★ used the full 4.2 s surge. Arcane and Lunar 3★ shared the short audio and revealed at 1.8 s. Arcane 4★ and 5★ shared the first 126 ritual frames. All 243 and 300 decoded frames respectively matched the earlier Lunar ribbons pass. The player accepted the brighter mix for now and requested a return to the story and opening. Android playback remains open.

**20 December 2026 · Lunar ribbons, star presentation and sound.** [S1 and S2](../ONGOING_SPEC.md) and [U5b](PRODUCT-SPEC.md#collection) remain in review. A dry unroll gives way to a light burn, then a glassy onset at 1.2 seconds and moving air around the orb. The disc, gold transition and reveal use overlapping tails. Each strike sits over the reveal chord. The two Lunar spirals stay violet and white during the golden surge. The single 4★ and 5★ result uses larger beveled stars arranged in an arch. Other menus retain the compact medal.

**Windows evidence.** In `_work/review/kept/CircleSound/`, compare `Arcane-and-Lunar.mp4` or individual Arcane 3/4/5, Lunar 4/5 and Normal 3 movies. These use game audio. Each 4★ and 5★ pair shared 126 decoded opening frames and 4.209 s of audio, followed by 42 distinct frames during the 5★ extension. See both comparison text files. The build and Windows preview export passed with the Android ADB editor shutdown message. The release circle and sound tours passed including skip, ten, repeat, inspection, growth screens, 712 casts, 1,520 slots and 2,893 cues. Recorded at fixed 30 fps. Player sound review, live frame pacing and Android checks remain open.

**20 December 2026 · Orb and sound revision.** [S1 and S2](../ONGOING_SPEC.md) and [U5b](PRODUCT-SPEC.md#collection) now use a moving ball of light. The earlier hooded figure and silent hold below are superseded. The packaged Windows preview passed the circle tour including skip, ten, repeat, inspection and growth screens. Its sound tour reported 2,893 cues, 712 casts and 1,520 slots. The local pack validator also counted 712 distinct impacts. The Windows export included `circle_orb.gdshader`. The editor logged its Android ADB shutdown setting error after writing the package. The idle export console had to be closed after the editor exited, so the wrapper returned a failure. Applied the launcher icon separately with `Set-WindowsLauncherIcon`, checked the preview command, then reran both tours successfully on the packaged executable. The runtime tour logs had no errors.

**Motion and mix evidence.** See `_work/review/kept/Orb/` for the Arcane 3★, 4★ and 5★ movies with direct game audio, Normal 3★ and Lunar 5★ captures, `comparison.txt`, `sound.txt`, and the release logs. Use the capture commands below. With the twelve lead frames excluded, the 4★ and 5★ movies had 126 identical decoded frames and matching audio through 4.209 s. The golden surge had 42 distinct frames in 1.4 s, with sound in each 100 ms window. The 5★ reveal occurs at 5.6 s. The scroll rustles through ignition. A short steel resonance accompanies each drum and latch, with a longer last hit. This checks fixed-rate playback and timing. Player judgment of the mix, live frame pacing and Android behavior remain open.

**20 December 2026 · Earlier Windows playtest with silhouette.** Checked parts of [S1–S3, R1, R2, R8, W1, W2, W9, W11 and W13](../ONGOING_SPEC.md) against [U5a and U5b](PRODUCT-SPEC.md#collection). [The scroll table](../src/Game.Core/War/Summoning.cs) drives both prices in scrolls and displayed probabilities. The old standard balance now buys Arcane calls. Normal uses separate stock. The [reward catalog](../content/war/reward-icons.txt) extracted 51 distinct icons. The final Normal parchment has a green background and the two premium scrolls use gold corners.

**Preview.** Run `./tools/export-windows.ps1 -FirstCall` with refreshed local symbols and the [local sound pack](../tools/sound/README.md). Open `builds/first-call/Try Arcane Surge.cmd`. The top three buttons rehearse Arcane grades with selected seeds in memory. The bottom three buttons demonstrate awakening, evolution and glyph enhancement. The right panel spends disposable stock with ordinary rolls. The rehearsal controls never appear in a regular profile. Use the 4★ and 5★ buttons in succession with sound on and again muted.

**Checks.** Windows managed DLL prefix `68A77D397DBEEE3F`. Passed all 133 solution tests including [grade bounds, ten singles versus ten together and rejection at zero stock](../tests/Game.Core.Tests/SummoningTests.cs). The roster source test covers the 500 family and school combinations including the expanded Light and Dark Sanctuary pools. The Windows `circle`, `full`, `menus`, `opening`, `rewards`, `sound` and `library` tours passed. The new [tour](../godot/scripts/CircleTour.cs) uses real taps for scroll choice, ten at once, reveal all, skip, summon again and inspection. It selects seeds for specific reveals and calls the growth routines on prepared allies and a glyph. The first Windows export omitted the new shaders. Both platforms now list the five resources and the revised Windows export includes them. Godot still prints the known Android ADB setting message at editor shutdown after packaging. Windows runtime logs for the corrected build were clean.

**Evidence.** Local folder `_work/review/kept/Surge/` includes `Arcane-Surge.mp4`, individual recordings for Arcane 3/4/5, Normal 3 and Lunar 5, preview and growth frames, and `compare.log`. Reproduce with `--fixed-fps 30 --write-movie <path.avi> -- --tour circle --kind Arcane --case 4 --evidence <directory>`, then repeat with case 5. The raw videos have a 12-frame lead. The first differing decoded frame was index 138, giving 126 identical ritual frames, or 4.2 s. Raw audio first differed at 4.6094 s including the lead. The extra hold was silent for 0.6 s. The seven new local mixes use existing ElevenLabs takes. All 2,891 cues passed validation, including the previous 712 distinct cast impacts.

**Player review.** The player accepted this pass for now and approved moving on. The presentation remains open to later refinement. Entrances follow flying, hunter and other movement groups. More individual acting, additional ceremonies including fusion, longer-term economy, phone input and measured device performance remain open. Fixed-fps capture is presentation evidence only.

### Scrolling the collection

**20 December 2026 · Windows.** [W9 and W11](../ONGOING_SPEC.md) and [U8](PRODUCT-SPEC.md#collection). Families begin at one star. My allies and the available party members use current stars in ascending order, with unawakened copies first within each tier. The saved lineup and leader stay in their original order.

**Review route.** Open `builds/first-call/Try Menus.cmd` → Journal. Scroll over the cards, drag the gold scrollbar to the last row, switch elements, select a five-star family and open its journal. Scroll the sidebar, return and try Top. In My allies, drag from a portrait and check that a swipe leaves the selection alone.

**Evidence.** Windows DLL `11E5A3A841BA3214` passed the 100-step `menus` tour, `library`, `full` and `opening`. The additional `--tour menus --browse yes` run at 30 fixed fps checked two bursts of wheel input, inspection and restoration at the final row. The menu preview launched and all 127 solution tests passed. Local captures under `_work/review/kept/Scroll/` include `Browse.mp4`, `Menu-catalog.png`, `Menu-owned.png`, `Menu-scroll.png`, `Menu-last.png`, `Menu-journal-last.png` and `Menu-party-scroll.png`. The clip uses scripted input. Physical touch, trackpad feel and Android performance remain unverified. Godot logged the known Android ADB setting error on editor shutdown after export. The Windows runtime checks logged no warnings or errors.

### Family catalog

**20 December 2026 · Windows follow-up to First Call.** [W9 and W11](../ONGOING_SPEC.md) and [U8](PRODUCT-SPEC.md#collection). The player clarified that the family catalog must always have one active element. This supersedes the combined catalog search in the previous review. My allies still includes an All tab for every owned copy. Discovery credit remains per family and element. The change does not modify profile data.

**Review route.** Open `builds/first-call/Try Menus.cmd` → Journal. Compare Fire and Water, select a family and switch elements inside its journal. Try a skill filter, then change colors. Use My allies to see every owned copy together. Reproduce with the `menus` and `library` tours. Evidence stays under `_work/review/kept/FamilyCatalog/`.

**Results.** Windows DLL `06DE250F96F5F226` passed the 90-step menu tour and the library tour. The test checked 100 unique families in each of the five elements, kept the same family through all five detail tabs and returned to the catalog. It also checked the owned roster count and active healer and skill filters after changing elements. Reviewed `Menu-catalog.png`, `Menu-water.png`, `Menu-owned.png` and `Menu-journal.png`. Godot logged the known Android ADB setting error on editor shutdown after packaging. Android remains untested.

### First Call and collection search

**20 December 2026 · Windows review.** Checked [F1–F7, C1–C3, S1, S4, G1–G3, W2, W9, W11 and R5](../ONGOING_SPEC.md). These goals remain open for player review and further work. [The chapter notes](FIRST-CHAPTER.md) distinguish this implementation from the intended final treatment.

**Launch.** Update the local portraits using [the media instructions](../INSTALL-AGENT.md) and run `./tools/export-windows.ps1 -FirstCall`. In `builds/first-call`, `Try Opening.cmd` starts a new disposable account at the prologue. `Try Menus.cmd` starts a populated one at camp. Both launch arguments reached their expected screens. A plain launch uses the real profile. Existing saves default to finished. Use Chronicle → Elwynn journal → Replay opening to revisit the story. Earlier clients enforce strict JSON, so avoid downgrading after saving. No real profile was used for testing.

**Core checks.** The serial solution run passed 105 core, 17 builder and 5 format tests. [Collection tests](../tests/Game.Core.Tests/CollectionTests.cs) cover rank and form order without profile mutation, old saves missing the checkpoint, round trips at all seven beats, the starter trio and unchanged scrolls and summon seed. For all 100 families × 5 elements × 2 forms the search test checks valid skill references and reachability of all 39 effect labels. Coverage includes named skills, specific fourth slots, family effects and awakening changes. This is a lookup of capabilities. It does not predict proc odds or simulate each encounter.

**Portrait review.** The local Godot tour rendered ten 1280×1280 sheets. Five families initially had identical head crops across forms. The wider recruit view now distinguishes Storm Harpy, Felhound Keeper, Dreadlord, Jungle Stalker and Ogre Brute. Verified all ten manifest hashes and ten different decoded portrait tiles within every family. Old packs fall back to awakened portraits until refreshed.

**Release tours.** Managed DLL hash prefix `3B5BE8B6601D280C`. Editor equivalents are `./tools/verify-war.ps1 -Tours opening,menus,library,rewards,full,batch`. For a release tour use the First Call executable with `--fixed-fps 30 --audio-driver Dummy -- --tour opening --evidence <existing directory>`. [Opening](../godot/scripts/OpeningTour.cs) checks the illustrated and live scenes, three starter IDs, inspection, a save round trip during the second call, a fresh skip, returning to camp, read-only replay, choosing Howl and confirming an ally, then 3× Auto. The seeded trio cleared all seven stages and earned 21 stars. The tour opens the regional journal between stages, checks a shared Path claim, receives one Lunar scroll after Hogger and opens Durotar. This uses scripted navigation and in-memory reloads, with no simulated OS termination. The previous [menus tour](../godot/scripts/MenuTour.cs) checked 77 steps including Water healing skills, both forms, a healer type restriction, all elements, skill explanation and return. Existing library, reward, full journey, batch, village and spell checks also passed.

**Local evidence.** `_work/review/kept/FirstCall/` includes 18 Call frames, 38 Menu frames, the reward comparisons, and logs. Compare `Menu-filters.png`, `Menu-all-elements.png`, `Menu-match.png`, `Menu-restored.png`, `Menu-shop-glyph.png` and `05-pair.png`. The 20-second `FirstCall.mp4` is a shortened 1280×720 preview with stereo audio. The edit removes the test’s skill inspection and repeat of the water call. All 600 frames decoded. The capture stopped with a frame limit and Godot logged an ObjectDB leak warning on that exit. The completed opening tour exited cleanly. Windows export produced the editor’s shutdown errors for Android SDK and ADB settings after packaging.

**Open review.** The bell and flock use animated vector artwork. The scene still needs painted detail, more interaction between the actors and a timing and sound review. Elwynn currently tells later beats through journal entries. Further chapters, achievement separation, additional contextual routes, a unique end prize, the 20–30-hour guidance target and device testing remain open. The fixed-frame runs establish neither performance nor player pacing.

### Menu and merchant review

**20 December 2026 · Windows.** Checked [R1, R2, R5, G2, W2, W7, W9, W11 and W13](../ONGOING_SPEC.md). The player likes the current victory treatment and wants to leave it in place. Review the six-slot inspection, active set feedback, elemental portraits, navigation, Lunar scroll treatment and merchant next.

**Play locally.** Follow [the media instructions](../INSTALL-AGENT.md), then run `./tools/export-windows.ps1 -Menus`. In `builds/menus`, use `Try Menus.cmd` for a disposable camp with 28 allies, 68 glyphs, two completed set bonuses and 84,000 gold. The preview uses the current clock. `Try Northshire.cmd` begins with the three starters. Both discard changes on exit. Launching the executable directly uses the normal profile. Older strict readers reject new save fields. Avoid opening an updated save in earlier builds. QA used separate in-memory accounts.

**Rules.** The serial solution run passed 102 core, 17 builder and 5 format tests. [Market tests](../tests/Game.Core.Tests/MarketTests.cs) remove both new fields from a serialized profile, load it, check discovery from owned copies, retain past discoveries after removal and verify read-only browsing. Old profiles cannot supply the history of copies already consumed. Tests cover UTC hour and Monday boundaries, stale offers, rollback after purchase, save and reload, duplicate orders, full storage, insufficient gold, every offer, previewed rolls and unchanged summon and battle seeds. Rotation uses the local device clock. Price balance, long-term scroll supply and the opportunity cost of purchases remain open.

**Artwork.** Ran the portrait tour against the existing local media, installed five 1280×1280 sheets, verified their manifest hashes and compared all 100 sets of five decoded 128×128 tiles. Each family has five distinct images. The thumbnails depict awakened forms. The live model shows the owned ally’s current form. A legacy pack with one sheet falls back to Water until refreshed. Private media and evidence stay local.

**Interaction and captures.** Reproduce with `./tools/verify-war.ps1 -Tours menus,rewards,library` in the editor or use the exported client with `--fixed-fps 30 --audio-driver Dummy -- --tour menus --evidence <existing directory>`. The [66-step menu tour](../godot/scripts/MenuTour.cs) combines pointer events with direct navigation for secondary screen captures. An initial check assumed that browsing a second ally left the first equipped ally selected. The revised route reselects the owner through the roster, verifies the ID, removes and restores slot 2, cancels a transfer and checks both available and locked empty-slot destinations with a fresh profile. It also checks paging, family selection across elements, filters, canceling a purchase, buying a Lunar scroll, attempting a repeat order, buying a pack and returning to Summon. QA stock uses a fixed clock.

Local evidence under `_work/review/kept/Menus` includes 33 menu frames and the adjacent reward flow. Look at `Menu-restored.png`, `Menu-types.png`, `Menu-empty.png`, `Menu-move.png`, `05-pair.png`, `26-equipped-slot.png`, `Menu-owned.png`, `Menu-dark.png`, `Menu-hourly.png`, `Menu-weekly.png`, `Menu-pack.png` and `Menu-summon.png`. Windows client `8F7EEDF1D90A2BF2` passed menus, rewards, library, full journey, 20-win batch, village and spells. After a text-only adjustment for currency totals, singular labels and clear counts, the final managed DLL hash starts with `CB78E9B0ED5935B7`. The final build passed menus, rewards and library again. The disposable launcher arguments reached camp in a separate capture. `Menus-overview.png` combines six final frames at original resolution. The editor logs the existing Android ADB settings error after packaging Windows. These fixed-frame checks establish behavior and provide stills. Android input, device performance, long-name coverage across all languages, continuous pacing and player approval remain open.

### Icons and post-battle rewards

**20 December 2026 · Windows review, phases 1 and 2.** Checked against [F4, R1–R8, G2, W1, W2, W10 and W11](../ONGOING_SPEC.md). [The inventory and usage notes](FIRST-CHAPTER.md#replacement-inventory) cover phase 1. [Results behavior](PRODUCT-SPEC.md#combat) covers phase 2. See the menu review above for the player’s initial verdict.

**Run the preview.** Refresh local artwork using [the install instructions](../INSTALL-AGENT.md), then run `./tools/export-windows.ps1 -Rewards`. From `builds/rewards`, open `Try Northshire.cmd` or run `./Summoners-Legend.exe -- --reward-preview northshire`. This starts at party preparation with Auto at 2× and an in-memory profile. Exit to discard. A plain executable launch uses the normal profile. Existing v2 reports and unfinished repeats load with empty defaults for previously untracked data. Old binaries enforce strict JSON fields, so avoid switching back to an earlier build with a newer save. QA did not open the player's profile.

**Artwork.** Extracted all 50 keys to an empty temporary directory from 14 local Vanilla archives using the Release pack builder. Verified 50 different decoded 64×64 RGBA images and all 50 SHA-256 entries in the existing media manifest. No missing reward artwork. The installed source and legacy skill PNG comparison covered 500 images. No source or aura matches remain. Two optional legacy skill PNGs share pixels with the coin and Coldridge pick. The current ability sheet renders Cutpurse and Deep Delver using independent paintings at tiles 334 and 317. No client files, generated images, packs or sound recordings belong in source control. This was a clean icon extraction and incremental media refresh. A full rebuild of the world from scratch was outside this pass.

**Rules checks.** `dotnet test ScrollsAndSlots.sln --no-restore -m:1 -p:UseSharedCompilation=false` passed 98 core, 17 pack builder and 5 format tests. The parallel solution invocation stalled without output. The serial run finished. [Reward tests](../tests/Game.Core.Tests/RewardTests.cs) cover old v2 fields, save round trips, single settlement, first clear, lower scores after three stars, replacing a slot, cap behavior, all five shard schools, recruits, nine raid participants, exact appearance IDs, protected and stale sales, and loss. The sanctuary test uses the original repeat team even as the roster grows.

**Release interaction.** The managed client SHA-256 begins with `E33FB2AF719F24E5`. The Windows export completed before the known Godot editor shutdown message about Android ADB settings. Run the release executable with `--fixed-fps 30 --audio-driver Dummy -- --tour rewards --evidence <existing local directory>` or use `./tools/verify-war.ps1 -Tours rewards` on the editor build. The [pointer tour](../godot/scripts/RewardTour.cs) drove the real seeded opening with three starters, no starter gear, 3× Auto. Checked an intermediate level during the XP animation, XP and material inspection, selection of two wearers, locking, protection, first equip and a claim. Continued directly to the mine, skipped during reveal, completed Fortitude, claimed the second reward, returned from stats and round-tripped the profile. The Warrior gained 13 ATK from slot 1. Slot 2 gave 3 Speed. The pair changed HP from 1,482 to 1,704 at level 5. These are seed 173 observations. The second main stat varies.

The same tour tested a one-ally Arena loss with actual damage, team editing, 20 low-power wins, canceling and confirming a sale, page return, raid XP, appearance cycling and full-bag routing. The Molten Core fixture uses nine capped awakened allies with increased combat stats. Recruit inspection and a full bag use explicit fixtures. The release full journey, batch, pace, audio, Vineyard, rooms, spells and library checks also passed. Recorded checks use fixed simulation frames and scripted inputs.

**Local visuals.** `_work/review/kept/Rewards/` holds 25 named review screens, the preview launch, proof logs, `icon-check.txt` and `Northshire.mp4`. The 67-second clip covers two actual battles and the reward decisions with stereo audio. Reproduce with `--fixed-fps 30 --write-movie <local.avi> -- --tour rewards --evidence <existing local directory>`. Decoded the MP4 end to end and checked the XP transitions frame by frame. Compare 01, 03, 05, 06 and 24 for the progression lesson, 14 and 15 for loss and repeat, 16 for all marks at 28 and 48 pixels, and 17–21 for endgame and special cases. Five-digit HP clipping and an early whole-number animation jump were corrected during review.

**Still open.** Verify on touch hardware, including long names, color-independent recognition, physical target size, resume under OS interruption, performance and power. Review timing and the model poses with the player. This pass does not deliver the new opening, broader Chronicle changes, progression ceremonies outside battle, new prizes or the full chapter movie.

### First chapter planning audit

**20 December 2026 · Source and local art inspection only.** See [the chapter proposal](FIRST-CHAPTER.md) and [ongoing checklist](../ONGOING_SPEC.md). D3’s starting grades are already present in the new-profile code and family data. The existing launch opens Home. The first ordinary scroll objective awards the same Water healer already in the starting roster. No reward migration or new onboarding flow has been implemented in this planning pass.

For R1 and R2, 28 source IDs resolved to 27 distinct images by decoded RGBA pixels. All 27 matched the private icon catalog. The Allies and Frenzy icons share pixels despite using different IDs. Checked the header and reward assignments and visually inspected 20 candidates. The catalog held 6,633 entries including 14 Vanilla-tagged coin entries and 10 scroll entries by primary name. Candidate availability in a clean extract, readability on a phone and new UI behavior still require verification. The audit added no assets to the source tree.

### Combat rollout

**20 December 2026 · Windows, main game.** Run `./tools/export-windows.ps1 -CombatPass` to keep this build separate from the previous reviews. Open `builds/combat/Summoners-Legend.exe` with the existing local media. A regular launch uses the campaign profile. QA tours start with an in-memory profile. The managed release client SHA-256 begins with `BAB3A52FD425B689`. Godot again logged an EditorSettings error about Android debug services at editor shutdown, after writing the Windows package.

**Manual checks.** Start with Auto off. Tap a body before selecting a move. Switch from an attack to Howl and try an enemy. Neither should spend the turn. Confirm Howl on any green ally. For Worldsplitter, choose either red target to hit both. Test Cancel, Back, the plate, the arrow, and the model. With Auto on, priority can be changed for the next action. Try switching Auto and speed during a cast. Check the health change against the first impact, the second Worldsplitter hit, the fall and the hold. Verify that the party runs through Northshire and that the camera settles before input resumes. In separate rooms look for the short fade at the midpoint of the run. Check boss framing and the return to ordinary play with cuts on and off. Inspect the reward, stats and next destination.

**Recorded evidence.** The folder `_work/review/kept/CombatPass/` holds `Combat.mp4` (32 seconds) and three uncut release captures at 30 FPS. All four MP4s decoded successfully. Reproduce the pointer tests by passing `--fixed-fps 30 --audio-driver Dummy -- --tour combat --route opening --speed 1` to the executable. Substitute `--write-movie <local.avi>` for the dummy driver to capture audio and video. Use `--cuts off` after the user argument separator for a fixed travel view. The later routes use strengthened QA parties to reach the last room. The raid fixture also increases party speed, damage and health. These captures check presentation and input, not difficulty or device speed.

| Recording | Speed | Waves | Actions | Observations |
|---|---:|---:|---:|---|
| `Play-opening.mp4` | 1× | 3 | 11 | Party, single and area confirmation. Worldsplitter starts on frame 222, hits on 280, then the party starts running on 346. |
| `Play-keep.mp4` | 2× | 4 | 10 | Five allies, room changes and introductions for Silverlaine and Arugal. |
| `Play-raid.mp4` | 3× | 5 | 20 | Enemy moves first. Squads change for waves 3 and 5. The entry to Garr's room now keeps the runners on basalt. |

**Coverage.** The main combat tour validates input through viewport taps, checks turns on invalid selections, compares HP and trail widths before contact, and checks the win count. The solution passed 114 tests, including all playable kits and forced targets. Android touch, thermal behavior and timing on a physical device remain unmeasured.

**Release checks.** In the main game, `--tour combat --speed 3 --cuts off` passed with `--route` set to each of `opening`, `forest`, `keep`, `raid`, `tower` and `boss`. The full journey progressed through the two-tap fight, equipping the drop and claiming the reward. The clearance tour tested 453 scenes and 1,151 formations, covering 20,082,537 camera and obstacle pairs. That test samples fixed formations and combat camera positions. The three movies provide separate evidence for travel and boss framing.

### Phase 1 game audio

**20 December 2026 · Windows campaign.** Nico approved the five-spell sound direction for a full first pass. At this stage the other Vineyard experiments remained separate. Open `builds/phase1/Summoners-Legend.exe` in place with the local media installed. This is an ordinary game launch with the normal profile. The [build notes](../tools/sound/README.md) explain the local sources and how to rebuild. The final managed client SHA-256 starts with `394AFC247D28EBE9`.

**Recordings.** The new ElevenLabs SFX v3 batch returned 969 takes covering 188 dedicated cast prompts and 60 material or event prompts. Generation metadata sums to 1,937.223325 credits for this batch. The service returned `daily_generation_limit_reached`. Including the five approved mixes, 193 casts have dedicated source recordings. The other 519 have individual arrangements of shared takes, with their own prompts retained for later recording. The local `_work/vineyard-sfx/pack/pending.json` tracks those arrangements. `Coverage.csv` in the evidence folder links each move to its cast key, materials and source type.

**Automated checks.** The catalogue covers 1,520 roster slots with 700 distinct casts plus 12 moves for four named bosses. The Windows sound tour resolved all 712 keys at 1×, 2× and 3× and read 2,884 clips including 17 event cues. The PCM checks found 712 distinct impact hashes at 1×. Individual clip peaks ranged from −24.84 to −1.65 dBFS. The three installed files matched the rendered files and the local media manifest. The Windows release passed the journey, 20-battle repeat, pace, spells and library tours. All 114 solution tests passed. Godot reported an EditorSettings error about stopping Android debug services on editor shutdown after Windows export. The exported client ran the checks successfully.

**Picture and sound.** Under `_work/review/kept/SoundPass/`, `Phase-1.mp4` shows twelve labeled casts from the release at 30 FPS. The hit events in `film.log` matched the animation's target frame within one frame. Broadside and Rocket Salvo received a second edit after playback. `Combat-1.mp4`, `Combat-2.mp4` and `Combat-3.mp4` show the same opening fight at each speed with cuts off. Each won in ten actions. The final captures hold the results screen for the victory cue and close without the earlier playback cleanup warning. All four MP4s decoded successfully. The reel peaked at −2.0 dBFS and the fights at −1.4, −1.7 and −1.2 dBFS respectively. QA recordings omit background music. Individual listening review across the full roster, Android playback, hardware latency and device performance remain open.

### Five-spell sound review

**20 December 2026 · Approved sound pilot.** Open `builds/vineyard/MSUI-Vineyard.exe` and choose **Spell sounds → Five spells**. The mix button switches between Original and ElevenLabs. Audition plays at 1×. Return to Encounters to hear the selected mix with the action. Use Howl, Spark, Worldsplitter and Moon rush in Northshire. Life Current is on the Light Tidecaller in The fallen protector. The original pilot covered these five spells. The wider rollout is documented above.

**Source and scope.** ElevenLabs SFX v3 generated four variations of each of [14 prompts](../tools/vineyard/prompts.json) at the default prompt influence of 0.3. The estimate was 453.2 credits. The 56 completed generation records reported 137.3196 credits in total. This is the provider's per-output metadata, not a statement of the account balance. The pilot uses portions of 30 takes. Raw media and the take manifest stay local. No account credentials or remote generation are needed at runtime.

**Build.** With the original 48 kHz, 16-bit stereo WAV takes in `_work/vineyard-sfx/raw/<layer>-<take>.wav`, run `python tools/vineyard/mix.py` with NumPy installed. It renders 39 local files in `builds/vineyard/SpellAudio` for three speeds, including separate signature windups for camera cuts. Keep this folder beside the preview. Missing or incomplete media falls back to the original score. The original mix can also be selected with `-- --vineyard menu --mix original`. Use the Vineyard export below. The managed client SHA-256 prefix for this review is `23CED946A948F810`.

**Observed.** Under `_work/review/kept/Vineyard/`, `Five-Spells.mp4` contains the five revised casts. `Five-Comparison.mp4` pairs each original with its replacement. Both use the Windows release movie writer at 30 FPS with sound, then H.264 and stereo AAC. Both files decoded without errors. The new reel peaked at −2.0 dBFS. The five individual WAVs and `takes.json` are in `ElevenLabs/`. The manifest links source filenames, prompts, IDs and file hashes. The first mix had an overpowering metallic rise and water that masked the resurrection. Revised mixes softened the rise, moved the bell to the emerging figure and brought up the paws.

**Runtime checks.** The 1× recordings loaded all 39 files and exercised the mix toggle. On the first occurrence of each spell the logged impact and HP event shared a frame. See `FiveMix.log` at frames 399, 483, 598 and 830 and `FiveRevive.log` at 254. Both original and revised recordings ended in the same 11-action and 18-action wins. The 2× and 3× pointer tests passed in both encounters, with cuts disabled at 3×. Those faster runs used the dummy audio driver and verified cue selection and timing, not speaker output. Android and live device latency remain untested.

### Vineyard preview

**20 December 2026 · Original Windows review slice.** Use the local media already installed. Run `./tools/export-windows.ps1 -Vineyard` and open `builds/vineyard/MSUI-Vineyard.exe` in place. Keep the PCK and data folder beside it. The normal export has its own directory. For the editor, build the Godot project and pass `-- --vineyard menu`. The preview starts in memory, uses seed 173 and never loads or writes the campaign save. Each new encounter resets that preview party. Speed, cuts and sound carry between encounters in the same preview session.

| Playable case | What to judge |
|---|---|
| Northshire Vineyards | Try Fang, switch to Howl and tap a party member. Confirm Spark on one bandit, then Worldsplitter on either. Watch the health drain, secondary rupture, fall and two continuous approaches. Compare 1× and 3× with cuts off. |
| Riverpaw camp | The level 7 party is a review fixture. Check the entrance, boss bar and body selection, escorts and camera return. |
| The fallen protector | The protector starts down. Choose Life Current on the Light Tidecaller’s turn, then tap the fallen ally. Use Sheltering Bough on a different ally or Heartwood Seed on the caster. |
| Lone warrior | Select Rally and tap the warrior. This intentionally outnumbered party can lose. Review defeat and retry. |
| Spell sounds | Four tabs expose 28 individual active moves. Compare the three different Rend casts. Buildup and impact use separate synthesized stereo voices. Check these in combat too. Last Bastion, movement, falling, selection, the outdoor bed, boss entrance and victory have separate cues. |

**Reproduce.** Use `./tools/verify-war.ps1 -Tours vineyard` with the editor. For a release run, pass `--fixed-fps 30 --audio-driver Dummy -- --tour vineyard --vineyard play --speed 1` to the preview executable. Substitute `menu`, `ward`, `solo`, `auto` or `boss`. For sound recording replace the dummy driver with `--write-movie <local.avi>`. For timing omit fixed FPS and movie flags, keep the dummy driver and append `--measure on`. The test uses viewport pointer events and includes both model and plate confirmation. The auto case enables automatic play, disables it during the first cast and finishes manually.

**Audit.** The original command went straight from the skill button to resolution. The original UI held the old HP until a full redraw, and end-of-turn cleanup could hide a two-second fall early. The old arrival began after replacing the scene. A shared element cue supplied the hit. This describes the comparison build before the rollout. The preview uses the same seeded combat, progression and reward rules, with manual ward choice isolated from automatic targeting. The later combat rollout is documented above.

**Review findings.** Early footage showed the targeting caption over the wolf, a wave band across the running party, the edge of the floor in the boss shot, and a camera that left the raised axe before the swing. The revised layout reserves the lower right for targeting, keeps the wave title high and moves the camera with the swing. An initial defeat hint required a healer absent from the solo team. The solo hint now uses its actual kit. A fixed-step run also exposed an audio playback cleanup warning. Silent tests now skip playback and the movie writer keeps its own audio clock.

**Automated checks.** 114 solution tests passed, including four new manual targeting tests. The kit sweep checks every available active slot on 500 elemental members. These are simulation assertions. The catalog and four workflow tests passed. No physical Android device appeared in ADB. Phone input, audio hardware, sustained performance, suspend and thermal acceptance remain open.

**Release checks.** Windows x64, Godot 4.6.3 .NET. SHA-256 prefixes were `906236C7B3F469A6` for the EXE, `B15454818071CB3B` for the PCK, `5A4837EB8E93CF83` for the managed client and `22A16E63F332F4E9` for the core. Export logged the known EditorSettings shutdown message after packing. The standard journey, repeat (20 wins and 20 drops), pacing and spell tours passed. At 1×, 2× and 3× (cuts off at 3×) the preview produced the same ordered sequence of 11 casts, a win, one drop and 856 gold. Turning Auto off during its opening cast left the cast intact and returned control for a 10-action win.

**Captured play.** Evidence is local in `_work/review/kept/Vineyard/`. The movie writer rendered pointer-driven encounters at 1280 × 720, 30 FPS, with stereo audio. `Review.mp4` combines 26 seconds of the four cases. The continuous recordings and matching logs are below. These fixtures use temporary rewards.

| Recording | Speed | Observed |
|---|---|---|
| `Vineyards.mp4` | 1× | Four sound tabs, change of target side, two Worldsplitter hits, falls, two advances and victory in 11 actions. |
| `Solo.mp4` | 2× | Self confirmation, defeat in 16 actions and zero loot. |
| `Protector.mp4` | 2× | Fallen model and marker, revive, ally shield and victory in 18 actions. |
| `Riverpaw.mp4` | 1× | Boss approach, group confirmation, victory in 8 actions and 892 gold. |

**PC timing.** One separate real-time 1× run on a Quadro RTX 4000, driver 596.71, OpenGL compatibility, offscreen window and dummy audio. No movie or screenshots. In `final-timing.log`, battle readiness was 2,026 ms. Across 2,230 frame intervals through results, the median was 16.47 ms, p95 was 29.89 ms and p99 was 32.09 ms. Eighteen frames exceeded 33 ms and four exceeded 50 ms. The slowest frame took 88 ms on entry to results. Both wave starts took about 41 ms. Peak process working set was 343 MiB. The hitches remain open. This run does not measure live audio output or sustained device performance.

### 20 December 2026 · Title and save compatibility

On Windows, the exported client's window title matched **Summoner's Legend**. In a temporary profile, Godot resolved `user://chronicle-v2.json` to the same path with the previous and current project settings. The release passed the journey, Journal and 4,085 icon render checks. All 110 .NET tests passed.

Android SDK inspection of the exported debug APK confirmed the same launcher label and the existing package ID `com.yafrovon.superuiwar`. Installation over a prior build on a physical phone remains untested.

### 20 December 2026 · Windows and Android export check

Built a clean copy of the Git index with Godot 4.6.3 .NET and the installed SDKs. All 110 .NET tests and four repository workflow tests passed. The extractor and Godot client compiled. The catalog checked 817 paintings across 23 sheets, including the 72 support moves. Both export presets now include sheets 21 and 22 and the skill halo shader.

The Windows release used existing local game media and a temporary profile. The Journal opened, the journey finished, repeat battle returned 20 wins and 20 drops, and the pacing and spell checks passed. The workshop reported `KITS PASS 708`. The color check rendered 817 tiles in five schools (4,085 renders), and the gallery built from all 46 capture pages.

The Android debug APK passed package inspection for all 23 imported sheets and the required shaders. Godot logged its known EditorSettings shutdown message after export. This check did not include a phone run, a fresh MPQ extraction or a device performance measurement.

### 20 December 2026 · Cast spells: subjects named twice, resolved

Editor build on the test PC. Evidence paths start in `_work/review`.

**Request.** To my question whether the subjects named twice should be put right next, Nico: "Resolve duplicates".

**What counted as a duplicate.** Two casts in play whose subject is the same thing to name: a trident and a trident, a hive and a hive. A material or an adjective in common did not count (obsidian, storm, silk). The twenty-five pairs recorded on 19 December were the start; a word-by-word search of all 704 subjects in play found ten more of the same kind that the first list had missed (skull, cage, jaws, pearl, urchin, bow, the Hatchling's two eggs, the Harpy's two feathers, the Cloud Serpent's two clouds, the Gnoll's jaws beside the shared ones). The search is now part of the catalogue: `python tools/cast_catalogue.py --twins`.

**What was done.** Thirty-five hand-built casts were given a new subject and built again, each written for its move, in `godot/scripts/SculptedHandCasts18.cs` to `SculptedHandCasts23.cs`. The table of old and new subjects is in [the product spec](PRODUCT-SPEC.md#cast-spells--19-december-2026). The casts that gave way stay compiled under `shelf:hand:` keys and their descriptions are in `content/war/shelf.txt` (308 rows). The Dragon Guardian's nova was renamed `frost crystal cluster` with no change to what it shows. Catalogue after the pass: 704 casts in use, 323 shelved.

**Filmed.** Every one of the 35 by key, in montages `disposable/routine-dup18*.jpg` to `routine-dup23*.jpg`; `SCULPT PASS` each time, no `NONFINITE` line. Kept: `kept/Hand-casts-new-subjects-1-1x.mp4` (18 casts, `SCULPT PASS 18 of 18`) and `kept/Hand-casts-new-subjects-2-1x.mp4` (17 casts, `SCULPT PASS 17 of 17`).

**What the frames showed, and what was changed for it.**

- Foam horse: built of glowing water it was a white blob. Its body is now solid and only the mane and hooves glow (quality rule 24).
- Leaping frog: as big as the foe's body where it landed; three quarters the size.
- Pea pod: its lid opened upward and hid the peas from a raised camera; it now opens flat, away from the camera.
- Amber hourglass and horseshoe lodestone: hidden behind a tall caster and its name plate; both stand half a unit further toward the enemy (rule 24).
- Crucible: its pour was behind the foe's name plate; it now stops short of the foe, lower, and tips toward it.
- Clashing cymbals: edge-on to the camera; the line they meet on is turned half toward it, and they are a third larger.
- Slate bullroarer: small against the giant; half as big again.
- Storm lassos: the rope was a hairline and only its beads showed; twice as thick.
- Storm kite: built and filmed, then found to share its subject with the Cloud Serpent's own kite net; replaced by the storm pagoda and filmed again.
- The other twenty-six read at first filming.

**Weakest by my own reading.** The omen tablets are small on screen and their mark is hard to see at normal speed. The bursting tailcoat reads as a dark coat and a flying hat, but its split halves are hard to follow. The bullroarer is still slight beside a giant. The lassos read as beaded loops more than as rope. **Nico has judged none of the 35.**

**Not resolved, by decision or for Nico's call.** Motifs that several families use in different builds (eyes in eight subjects, hands in seven, wings in seven, claws in nine, horns in eleven, and so on down the `--twins` list, 235 shared words in all, most of them materials and adjectives). Themes kept on purpose: the Dreadlord's bats beside the shared bat, the Tidecaller's two fish, the Moon Owl's feathers and feather mobile, the Thorn Satyr's ram horn. Pairs among the older object casts: two whips, the Reef Myrmidon's two tridents, two eclipses, two branding irons.

**Regression on the finished build** (`./tools/verify-war.ps1 -Tours full,spells,batch,pace,spellkits,colors,skins,infusion,sculpt`): `QA JOURNEY complete True gold=14856 drops=1`, `SPELL PASS`, `BATCH True wins=20 drops=20`, `PACE PASS speed=1 actions=10 frames=668 win=True`, `KITS PASS 708`, `COLORS PASS 817 tiles, 4085 renders`, `SKINS PASS 100 bakes=1069`, `INFUSION PASS`, `SCULPT SHELVED 305`, `SCULPT PASS 705 of 705`, with no `SCULPT NONFINITE` line. 110 unit tests pass (88 core, 17 pack builder, 5 formats). `python scripts/repository-guard.py --history` passes on the staged tree. Nothing was committed.

**Not checked.** Enemy casters, 2x and 3x speed, five-unit lines, bosses, Android and the release build, and frame time: several of the new casts carry 80 or more parts (the squirrels, the hail, the lassos and the tailcoat most).

### 19 December 2026 · Cast spells: ten weak ones reworked

Editor build on the test PC. Evidence paths start in `_work/review`.

**Request.** Nico, to the list of casts I had called weak: "Fix the weak ones".

**What changed** is in [the specification](PRODUCT-SPEC.md#cast-spells--19-december-2026): the breaker, the Banshee's ghosts, the Plague Hound's cloud, the Wyvern's wing, the Cliff Giant's horn, the Moon Owl's feathers, and four basics enlarged (crescent, antlered spark, eye-bolas, trident).

**How it was checked.** Each filmed by key with `batch.ps1`, `SCULPT PASS` every time, montages `disposable/routine-weak*.jpg`. First pass: the breaker read as water, the feathers as feathers, the four basics were plainly bigger, the ghosts as pale figures. Three did not pass and were done again: the cloud read as biscuits on a plate (heaps of a second colour on a dark base; now one colour, quality rule 22); the wing was out of the top of the frame, and once lowered turned out to have been swinging down under the grass since batch 07, so that it was never in any frame taken after its beat (its stroke now ends level); the horn's bell ran off the bottom edge (moved toward the enemy). Second pass: all three read. Two films for Nico, `kept/Hand-casts-reworked-ten-1x.mp4` and `-half-speed.mp4`, `SCULPT PASS 10 of 10` both.

**What I still think is the weakest of the ten:** the ghosts, which are figures now but soft ones, and the antlered spark, whose antlers are lost in its own glow. **Nico has not judged them.**

**Regression after the rework:** `QA JOURNEY complete True gold=14856 drops=1`, `SPELL PASS`, `BATCH True wins=20 drops=20`, `PACE PASS speed=1 actions=10 frames=668 win=True`, `KITS PASS 708`. The full cast tour, the colour, skin and infusion tours were not run again after these ten changes; they passed on the build before them (entry below). The 88 core tests pass; the pack-builder and format tests were not run again.

### 19 December 2026 · Cast spells: the other 127

Editor build on the test PC. Evidence paths start in `_work/review`.

**Request.** Nico, after the starter party's five: "Build all 127. You have the means. You know the criteria. Make it happen."

**What was built.** 127 cast spells in sixteen files, `SculptedHandCasts02.cs` to `SculptedHandCasts17.cs`, one function a cast and no shared builder of looks ([the register](PRODUCT-SPEC.md#cast-spells--19-december-2026)). `tools`-side: `_work/design/adopt_cast.py` shelves the object cast each one replaces, writes its register row from the comment over its function and reports what is left; it ended `built 136, left 0`. The catalogue lists 992 casts, 704 in use and 288 on the shelf.

**How each batch was checked.** Eight casts at a time: build, then `_work/review/sculpt/batch.ps1` films each cast by key and tiles four frames of it (eight and two before contact, two and eight after) into `disposable/routine-bNN-*.jpg`. Every batch ended `SCULPT PASS`. I looked at every montage and changed what did not read before writing the next batch. Three films for Nico at normal speed: `kept/Hand-casts-batches-02-06-1x.mp4` (40 casts, `SCULPT PASS 40 of 40`), `-07-11-1x.mp4` and `-12-17-1x.mp4`.

**What the frames showed and what was changed.**

- Batch 02: the Bear's rings were fat hoops (thinner tube, lower light); the Harpy's feather read as a centipede (round barbs replaced by a flat vane of overlapping blades); the Worgen's stalking head was a faint wisp (made solid and larger).
- Batch 03: clouds, cage bars, tongues and a rift all failed in the same way, parts that vanished early or never grew. Cause: quality rule 20. Fixed in the kit (`HcGrow`, `HcSprout`) and in every file, including the Wizard's missiles, whose noses, tails and fins had been vanishing since they were approved; they now show. The Dreadlord's rift stood between the camera and its own hand and was moved.
- Batch 05: the Basilisk's eye read as a dark mushroom; rebuilt twice (brighter ball, lids that slide apart).
- Batch 06: arrows too thin to see (thickened); ghosts read as cones (fuller heads, a second sheet).
- Batch 07: the Cloud Serpent's roll cloud was a row of balls (one thick roll with fourteen unequal heaps round it).
- Batch 11: the Veil Dancer's silk was a row of stepping stones (24 overlapping panes); the Plague Hound's cloud ring filled the frame (quality rule 21).
- Batches 04, 08, 09, 10, 12 to 17: read at first filming; no change beyond sizes.

**What is still weak**, by my own reading of the frames: the Tidecaller's breaker, the Plague Hound's ring of cloud, the Wyvern's wing, the Cliff Giant's horn, the Banshee's ghosts, the Moon Owl's falling feathers (lumpy), and the smallest basics. **Nico has judged none of the 127.**

**Subjects named twice (rule 7).** Resolved on 20 December, entry above; the list as it stood then: New cast beside a cast still in play: thorn whip / barbed vine whip and reed thorn whip; water trident / barbed and parrying tridents; flytrap on a vine / flytrap; hanging hive / hive; scorpion in a cloud / scorpion; eye-bolas / bolas; ribcage of breath / ribcage; wailing mask / mask, owl mask; conch horn / conch; coiled ram horn, drinking horn, long horn / eight other horns; spindle and thread / silk spindle; overflowing chalice / the boss's chalice; burning handprint / fire handprint; sun disc and spikes / sun disc; eclipse / eclipse orb; pinwheel star / pinwheel; sand drill / auger drill; whirling seed / winged seed; open gauntlet / black gauntlet, thorn gauntlet; pounding fists / pounding forearms; rocket / rocket rack; hypnotic wheel / trance wheel; bark staves / bark-slab stockade; melting helm / horned helm, pot helm; moth in cupped hands / night moth, clasping hands.

**Regression on the finished build** (all 136 in, `./tools/verify-war.ps1 -Tours full,spells,batch,pace,spellkits,colors,skins,infusion,sculpt`): `QA JOURNEY complete True gold=14856 drops=1`, `SPELL PASS`, `BATCH True wins=20 drops=20`, `PACE PASS speed=1 actions=10 frames=668 win=True`, `KITS PASS 708`, `COLORS PASS 817 tiles, 4085 renders`, `SKINS PASS 100 bakes=1069`, `INFUSION PASS`, `SCULPT SHELVED 270`, `SCULPT PASS 705 of 705`, with no `SCULPT NONFINITE` line. 110 unit tests pass (88 core, 17 pack builder, 5 formats). The repository guard passes on the staged tree; nothing was committed.

**Not checked.** Enemy casters, 2x and 3x, a five-unit line, a boss fight, Android, a release build, and frame time: several of these casts carry 80 or more parts and nothing was measured.

### 19 December 2026 · Cast spells: a withdrawn attempt and nine built by hand

Editor build on the test PC, as below. Evidence paths start in `_work/review`.

**Request.** Nico asked which moves could become cast spells with their icons kept and their object casts retired, then said of the list in [CAST-CANDIDATES.md](CAST-CANDIDATES.md): "Build all 136".

**What went wrong.** I built all 136 the same day on eight shared builders, began filming them and had looked at 30 when Nico stopped it: "many of the spells are copy between families ... (they are very flat)". Both were true. The frames I had looked at showed it and I had read them as acceptable: bolts of one element differ by a paint and a few motes, and nearly every piece was a light card. I withdrew all 136, put the 134 object casts they had replaced back in play and restored their descriptions. The 136 are kept under `shelf:flat:` keys.

**What is built now.** The Human Wizard's four cast spells, each written for the move ([the specification](PRODUCT-SPEC.md#cast-spells--19-december-2026)). Filmed with `--tour sculpt --keys`, `SCULPT PASS 4 of 4`, frames kept as `kept/Hand-casts-human-wizard.jpg`: the comet shows a shard head, layered tails and splinters left standing in the grass; the nova shows six rows of ice spikes round the foes; the spectral hand shows at the target and on its way home. Nico watched them (`kept/Hand-casts-human-wizard-1x.mp4` and `-half-speed.mp4`): "they are close, but the missile is especially weak. think about frostbolt in the world ... they still need a bit more depth." The missiles were rebuilt larger, banking along their course, and all four were given a lamp that travels with them, a hanging wake, particles, a charge at the caster and a hit with a real flash and debris. The first wake burned out to white round six missiles and was redrawn as smoke over a soft glow. Filmed again, `SCULPT PASS 4 of 4`; Nico: "Much better. That's the standard."

**Checks.** 110 tests pass. `QA JOURNEY complete True gold=14856 drops=1`, `SPELL PASS`, `BATCH True wins=20 drops=20`, `PACE PASS speed=1 actions=10 frames=668 win=True`, `KITS PASS 708`. The catalogue lists 860 casts, 704 in use and 156 on the shelf. The full cast tour on that build, before the pass for depth, ended `SCULPT SHELVED 139`, `SCULPT PASS 705 of 705`.

**Five more, the starter party's.** The Murloc Tidecaller's Spark, Mend, Tide Rush and Salt Wash and the Dire Wolf's Howl, built one by one to the approved standard ([the specification](PRODUCT-SPEC.md#cast-spells--19-december-2026)); their five object casts went to the shelf. Filmed with `--tour sculpt --keys` at normal and half speed, `SCULPT PASS 5 of 5` both times: `kept/Hand-casts-starter-party-1x.mp4`, `-half-speed.mp4` and ten frames in `kept/Hand-casts-starter-party.jpg`. From the frames: the bubble shows its fish and pops in a ring; the cupped fins and the parted drops read; the pearl stands over its scallop and throws beads to each ally; the moon, the two spirit heads and the hoops of the howl read at a glance. Changed after the first frames: the bubble and the fins were too small, the moon stood off the left edge (rule 12), the salt wash showed nothing on the allies, and the breaker was rebuilt three times (rule 19). **The breaker still reads as clay more than water and is the weakest.** Nico has been sent the two videos and has not judged them.

**Checks after the five.** 88 core tests pass. `QA JOURNEY complete True gold=14856 drops=1`, `SPELL PASS`, `BATCH True wins=20 drops=20`, `PACE PASS speed=1 actions=10 frames=668 win=True`, `KITS PASS 708`. The catalogue lists 865 casts, 704 in use and 161 on the shelf. **Not run on this build:** the full cast tour (the nine hand-built casts were filmed by key), the colour, skin and infusion tours, any speed but 1x and 0.5x, a five-unit line, and Android.

**One thing I should not have done.** To free the engine after stopping the filming run I ended Godot by its program name and not by the process I had started. If Nico had his own Godot window open on this PC, that command would have closed it too.

### 19 December 2026 · Support package

Editor build on the test PC, Godot 4.6.3 Mono, OpenGL compatibility, Quadro RTX 4000, fixed 30 FPS, dummy audio. Evidence paths start in `_work/review`.

**Request.** Nico asked for an audit of buffs and debuffs against the genre and a proposal, then decided: a sixth Support role, the twelve effects, both balance changes, and an icon prompt for him to paint from. He corrected the first plan: the stat base is each member's, not the family's. The rules are in [the specification](PRODUCT-SPEC.md#support-package--19-december-2026) and the icon request in [ICON-PROMPT.md](ICON-PROMPT.md).

**Research.** Effect lists and values were read from Plarium's official list of buffs and debuffs for Raid and the Summoners War wiki's Abilities page. The per-member type was checked on a Summoners War database page: Fairy is Attack for Fire and Dark and Support for Water, Wind and Light.

**Simulation.** 88 rule tests pass, 14 of them new in `SupportTests.cs`, with the 5 format and 17 pack-builder tests. The new ones show:

| Test | What it proves |
|---|---|
| Provoke | A provoked unit strikes its provoker and not the Guard beside it. The effect ends when the provoker falls. |
| Lost turn | A stunned unit keeps both rests, and they run down on its next free turn. |
| Poison | Three doses burn 12% in one turn, the short dose runs out alone, a poisoner never reaches a fourth, a heal signature clears them all. |
| Glance and Blind | Over 120 turns a blinded Warrior's glancing basic never broke defence and its clean hits did. |
| Fury, Brand | Same seed, with and without: a critical hit grows by Fury's 30 points and a branded foe takes a quarter more. |
| Endure, Soul Ward, Invincible | A unit at 5 health stays at 1, stands up at 30%, or takes nothing. |
| Defend, Counter, Reflect, Threat | Half the strike goes to the defender, the struck unit answers, 30% comes back, the attack is drawn away. |
| Buff Block, Bomb | A buff is refused and a debuff is not. A bomb bursts through a shield for the rest and stuns. A cleansed bomb does not burst. |
| Oblivion | Last Bastion shields a Warrior struck below half health, and does not when it has Oblivion. |
| Nine second skills, seven signatures | Each of the sixteen moves is cast by a member that has it and its effect is read back, with the longer rests of Stand Fast, Soul Ward and Sanctum. |
| Roles and bases | Every member is Attack, HP or Defense. 45 to 70 Supports, none in a healer family, no family all Supports. The rare moves sit only where the rarity rule allows. Three icon cells are pinned to their moves. |

Three older tests changed with the rules: the painting register now ends with 72 added tiles, a family may have up to four moves in a slot, and a rest check allowed one more turn.

**Progression simulation.** `dotnet run --project tools/Game.Sim -c Release -- --ladder 64 20 _work/review/support-ladder`, 64 seeds, against the run kept in `_work/review/all-repeats` from 18 December. That older run also predates the fourth slots, so the difference is not the support package's alone.

| Measure | 18 December | Now |
|---|---:|---:|
| Campaign stage wins | 67.84% of 414,720 | 68.52% |
| Campaign turns per win | 26.5 | 22.8 |
| Dungeon floor attempts for 15,360 clears | 16,337 | 15,591 |
| Arena wins | 60.3% | 59.3% |
| Sanctuary wins | 91.1% | 90.7% |
| Tower wins | 59.4% | 57.9% |
| World boss wins | 77.7% | 74.9% |
| Raid wins | 69.2% | 67.0% |
| Farming batches lost | 106 of 3,839 | 68 of 3,840 |
| Fights stopped at the turn limit | 0 | 0 |

Every story stage and dungeon floor was still cleared on every seed. Fights are a little shorter, the campaign and dungeons slightly easier and the other modes one to three points harder. Nothing was retuned.

**A mistake caught by the tours.** The first placement changed the Water Tidecaller, a starter: its heal became Rip Current and its signature moved. The cast tour stopped on it, and the pace fight had grown from 10 actions to 15. The three starters and the units met on the reference routes are now locked in the placement script and the moves were placed again.

**Tours.** On the corrected placement: `QA JOURNEY complete True gold=14856 drops=1`, `SKINS PASS 100 bakes=1069`, `INFUSION PASS`, `SPELL PASS`, `BATCH True wins=20 drops=20`, `PACE PASS speed=1 actions=10 frames=668 win=True`, the same pace as before the package, and `KITS PASS 708 unpainted=72`. The kits tour now plays 708 distinct moves, 72 more than before, and counts the 72 whose paintings have not arrived in place of failing on them; its frame limit went from 24,000 to 30,000. The cast tour then passed on the corrected placement: `SCULPT PASS 640 of 640`, with no non-finite pose. Eight older shared casts that had no caster are in use again as borrowed casts, and eight remain unused.

**Icons.** Nico painted `abilities-21.png` and `abilities-22.png` from the prompt, both 1254 px square. I looked at each of the 72 cells beside the move it belongs to: all 72 show the requested motif, in the requested order, with no text and nothing crossing a seam. The sheets were imported with the same settings as the other 21 (mipmaps, 768 px limit).

**Casts.** Nico: "build the casts ... and then remember to color palette them for their respective mons". All 72 placements now have a cast of their own, built by this session alone on four shared skeletons. Each was filmed with `--tour sculpt --keys` and three frames of it looked at: before the hit, at it and after. Every batch printed `SCULPT PASS n of n`.

What the frames showed, and what was changed:

| Seen | Change |
|---|---|
| Solids painted with the feather surface were see-through | Solids use opaque surfaces only |
| The first six a fifth too small beside the units | Every support cast is drawn 1.22 times larger |
| A ring raised round the party broke the floor open under its feet | A subject centred on the party stands over a pool of light |
| The water wall hid its shields and read as stacked pillows | A thin translucent sheet behind the shields |
| Thrown spells and per-foe objects were specks | Thrown spells are drawn 1.7 times larger where they stand. Bombs and padlocks are built on a stage of their own at the foe, 1.5 to 1.7 times life size |
| The thrown flasks landed far past their targets | A carrier's origin is where its riders rest, not where its path starts |
| The honeycomb coffer showed the camera a blank back | Cells on both faces |
| The thorn cuirass read as a green ball and the chitin wall as a crate | Larger thorns; plates as lenses |

Weak after the fixes, by my own reading: the ape on its bough reads as a dark figure more than a silverback; the standing stones are slabs and larger than meant; the dreadlord's fog is faint; the fel tendrils show as dashes. The frames are kept as `kept/Support-casts-*.jpg`, eleven montages.

**Element colours.** Icons: the colours tour renders every icon in all five elements and checks each render's dominant colour, the 72 new ones included. Casts: three of the new casts were filmed in each of the five elements, `kept/Support-casts-five-elements.jpg`. The drums, their rings and the fused flasks take red and orange for Fire, blue for Water, green for Wind, pale gold for Light and violet-grey for Dark, as every other cast does.

**Rules.** 110 tests pass (88 rule, 5 format, 17 pack builder). Tours on the build with all 72 casts and both sheets: `COLORS PASS 817 tiles, 4085 renders`, `QA JOURNEY complete True gold=14856 drops=1`, `SKINS PASS 100 bakes=1069`, `INFUSION PASS`, `SPELL PASS`, `BATCH True wins=20 drops=20`, `PACE PASS speed=1 actions=10 frames=668 win=True` and `KITS PASS 708`, with no painting missing. The full cast tour then passed: `SCULPT PASS 705 of 705`, with no non-finite pose and fifteen shelved shared casts left out. Nico then approved the two new sheets ("Okay, add them"): git's whitelist and the guard's art list now run to sheet 22, their hashes are in `scripts/approved-art.json`, and both sheets are staged with their import settings. `python scripts/repository-guard.py` and `--history` pass on the staged tree with 451 files. Nothing is committed.

**Catalogue.** Nico asked that casts we stop using be kept and listed. `python tools/cast_catalogue.py` wrote `_work/atlas/casts.sqlite`: 720 casts, each with its file, method and line, 704 in use and 16 shelved, and 1,520 rows saying which cast each member's each move plays. No cast is borrowed any more.

**Not checked.** Balance beyond the fixed fights and the simulation: enemies using the new moves on the party. A plate carrying more than five effects. 2x and 3x. Android and release builds. The new casts with five units a side, against a boss, or cast by the enemy. Nico has not seen any of it in motion.

### 19 December 2026 · One cast for every move

Editor build on the test PC, Godot 4.6.3 Mono, OpenGL compatibility, Quadro RTX 4000, fixed 30 FPS, dummy audio. Evidence paths start in `_work/review`.

**Request.** Nico: "I say build all the families. No point to do 10 at a time." The design is [SPELL-DESIGN.md](SPELL-DESIGN.md). During the build he also asked for the skill bar to follow the acting unit, for a lit border on the skill in use, for a size list per family and for a fourth skill or active passive in a few families, and then told this session to stop using other agents and do the rest itself.

**What was built.** 504 casts in `SculptedMoves00.cs` to `SculptedMoves32.cs`, about 34,000 lines, written by 33 parallel copies of this session, three families each, from a rules file and a brief generated from the design table. They built nothing; the parent registered the tables and built. The whole set compiled after two one-line fixes in one file. A move now looks for its own cast first (`kind:N:0`, `kind:N:1:Rule`, `kind:N:2:Rule`) and falls back to the shared cast of its rule. The spellbook text of each move comes from `content/war/casts.txt`, generated from the design.

**Cost.** About 22 million agent tokens: design 1.6, builders 16.5, eleven frame reviewers 1.4, twelve fixers 1.8, one re-review 0.2 and three second-round fixers stopped within minutes. The estimate given to Nico beforehand was about 10 million. Each builder carried the whole session with it and cost about 500,000 tokens for about 15 casts.

**Review.** Every one of the 504 was filmed as six frames and read by a reviewer agent from pages of three frames a cast, with the design sentence beside it. They reported about 50 clear faults and could not judge about 15 basics at that frame size. The commonest fault was a subject over the enemy running off the top of the screen; then subjects too small or hidden behind a unit or its name plate; then subjects hiding a unit; a few blown white or misbuilt.

**Fixes.** Two rules went into the code for the two systemic faults. `FitToFrame` shrinks a stage whose solid parts would pass the top edge; on a re-film of sixteen such casts it brought the clock, the helm, the clasping hands and the falling stone head into frame and was not enough for six that were then fixed by hand. Run-in family basics are enlarged by 1.45; close-ups of eight basics before and after show the pauldron, the stone block, the quill ruff and the wake going from specks to readable props ([after](../_work/review/kept/Family-moves-basics.jpg)). A first version also enlarged thrown basics, which would have carried each shot past its target; it was caught from a fixer's note before any film and limited to run-in basics. 48 casts were then fixed one by one by twelve fixer agents and re-filmed ([pages 0 to 5](../_work/review/kept/Family-moves-after-fix-0.jpg)).

**Known faults left.** A reviewer's verdict on the 48 after the fix: 31 fixed, 12 partly, 1 not fixed, 4 with a new fault. A second round by three more fixers was stopped almost at once when Nico ended agent use; one of them had already moved the Earth Warden's chisel clear of the enemy. The session then fixed the other 17 itself, one method at a time, rebuilt and re-filmed them ([page 0](../_work/review/kept/Family-moves-last-fixes-0.jpg), [1](../_work/review/kept/Family-moves-last-fixes-1.jpg), [2](../_work/review/kept/Family-moves-last-fixes-2.jpg)). By eye on those frames eleven now read: Kingslayer's crown hangs in front of the target under its name plate, the ape stands clear of both enemies, the estoc and its ring of jewels hang beside the target, the mantlet is tipped whenever it is at the enemy line, the twister is see-through, the tambourine is an open hoop, the comb shows its tines, the pail is unit-sized, the arrow has no white bar, the Frostsaber's basic is a single fang and the crocolisk's wake is back to a wave. Six are better and still weak:

| Cast | As last filmed |
|---|---|
| `kind:10:1:Volley` Storm Harpy, quills | the bar reads in front of the line; the quills on it are hard to make out |
| `kind:53:1:Bash` Winged Battleguard, forewing | still behind the name plates while it waits; reads only at the blow |
| `kind:66:2:Snare` Veil Dancer, hoops | a dark roll by the caster and thin lines to the foes |
| `kind:70:2:Bastion` Stitched Horror, hides | the flying hides are smaller and duller but still flat squares |
| `kind:13:1:Purify` Wind Spirit, cloud | the sun and beams read; the cloud lid does not |
| `kind:8:0` Mine Spider basic | sling and bead are larger and still slight |

The basics the reviewers could not judge were not looked at one by one after the enlargement, apart from the eight in the close-up. The 456 casts that had no reported fault were seen once, by a reviewer agent, on three small frames each.

**Skill bar.** A film of the opening fight shows the bar changing from Dire Wolf to Murloc Tidecaller to Human Warrior with each action, so it already followed the acting unit; the review films did not, and now do. The border on the skill in use went through three versions on frames: a translucent panel that Nico called dim, a style-box glow whose shadow filled the whole button, and the present shader, which lights only the border (clip (film deleted)). Its first shader build failed to compile on a reserved function name and showed a white box on the frame; fixed and re-filmed. Seen on six enlarged frames only. Nico has not seen it.

**Films.** The moves of the three starter families at normal speed (film deleted), 16 casts. No reel of all 504 was made; it would run about 40 minutes. `--tour sculpt --keys kind:12:,kind:13:` films the casts of chosen families.

**Regression.** The first full run on the finished casts failed: the cast tour played 628 of 628 and the spell-book previews 636, but Godot reported a part given a transform that was not a number, once in the first and twice in the second. Nothing crashed. The cause was in the kit: a streak takes its tilt from an arcsine, and rounding put the ratio a hair past one for a streak pointing straight up. `Streak` now clamps it and a scripted pose that is not finite hides its part for that frame and prints `SCULPT NONFINITE` once. After that, from the final build, `./tools/verify-war.ps1 -Tours skins,infusion,spells,full,batch,pace,spellkits,sculpt` passed with a clean exit: 100 families in five elements, the pointer journey, 20 low-power wins with 20 drops, the opening fight at 668 frames, 636 preview casts and 628 of 628 forced casts, with 16 shared casts reported as having no caster and no `SCULPT NONFINITE` line in any log. 91 unit tests passed. The build has no warnings. The repository guard passed. The tours check that a cast builds, plays and leaves nothing behind, not how it looks.

**Unit sizes.** Nico then said to apply the size list. One factor per family now scales the fit in fights and in camp ([UNIT-SIZES.md](UNIT-SIZES.md)). Thirty of the most-changed families were filmed as party lead beside the murloc and the wolf ([a](../_work/review/kept/Unit-sizes-a.jpg), [b](../_work/review/kept/Unit-sizes-b.jpg)): by eye the kobold, murloc, grell, imp and hatchling are clearly smaller, the dragon, drake, giants, kodo, thunder lizard and hydra clearly larger with a slight overlap into the next unit, and the worm, bat, owl, kite and wyvern, which were specks, are visible. No factor was changed after the look. With the sizes in, all eight tours passed again with a clean exit and the same counts, and the 91 unit tests passed.

**Fourth skills and passives.** Nico then asked for these to be built, and after seeing the list gave a rarity rule: a fourth slot only on natural 4-star families and up, on 3-star families only for Light and Dark members, with Last Bastion kept on the Warrior. The first build had twelve families, among them a new passive on the 2-star Dire Wolf and eight older passives shown on families from 2 to 4 stars. It was cut to six families: Blood Scent moved to the 4-star Frostsaber and the six older passives below 4 stars lost their slot and kept their rules. The rules are in `Battle.cs` under each name and the data in `content/war/fourth.txt`. Five unit tests cover them: the data has six families, none below 4 stars but the Warrior, and the rule function gives a slot at 4 stars and up, at 3 stars to Light and Dark only and never below; Hoard's Wrath damages every foe, hastens the party and rests five turns; Deep Roots is chosen when unshielded, shields, guards and rests four; Last Bastion fires below half health, does not fire while resting and fires again once rested; Blood Scent fires on an ally's kill for the Frostsaber, not again while resting, and the Dire Wolf has no slot. Two of the five failed at first on the tests' own timing assumptions, not on the rules. Filmed: [Hoard's Wrath](../_work/review/kept/Fourth-Hoards-Wrath.jpg) and [Deep Roots](../_work/review/kept/Fourth-Deep-Roots.jpg) with the four-button bar and the lit fourth slot, and [the Warrior's and the Frostsaber's passive casts](../_work/review/kept/Fourth-passive-casts.jpg) with a slot that reads "Ready" in green. By eye the hoard, its chest, the flung coins and the ingots read; the roots stand as a ring of posts round a very large Ancient; the tower shield reads as three steel planks; the scent wisps are slight. The first regression with the fourth slot failed: the pointer play-through stalled in its first fight because it tapped skills by fixed position and the Warrior's bar now has four buttons. It now taps where the suggested skill's button is. The regression on the build with the rarity rule then passed all eight tours: `QA JOURNEY complete True gold=14856 drops=1`, `SKINS PASS 100 bakes=1069`, `INFUSION PASS`, `SPELL PASS`, `BATCH True wins=20 drops=20`, `PACE PASS speed=1 actions=10 frames=668 win=True`, `KITS PASS 636` and `SCULPT PASS 633 of 633`, with no non-finite pose and fifteen older shared casts unused. Not seen: a passive firing in a real fight, the "Rests N" label, an always-on passive lighting its slot, enemies using a fourth skill, and the bar on a narrow phone screen with four buttons.

**Element advantage.** Nico asked whether the triangle and the Light and Dark rule exist. They do, read from `Book.Affinity` and the strike rule in `Battle.cs` and not changed: Fire over Wind over Water over Fire, Light and Dark over each other, a glance half the time into a disadvantage, a crush half the time and 15 more critical chance with the advantage. No test was added for it.

**Not checked.** Any of the 504 at 2x or 3x, cast by an enemy at the party, on five-unit lines, on giant bosses or in caves. Any of them in an element other than the one its tour case uses. Frame pacing and memory with 644 casts registered. Whether a cast shows its rule: the reviewers looked for faults, not for meaning. Android and release exports. The other seventy families at their new size, any family on the enemy side, five-unit lines and the camp with the new sizes. The fourth-skill proposal is a document only.

```powershell
./tools/verify-war.ps1 -Tours sculpt,skins,infusion,spells,full,batch,pace,spellkits
dotnet test ScrollsAndSlots.sln --no-restore
```

### 19 December 2026 · Element palettes on casts

Editor build on the test PC, Godot 4.6.3 Mono, OpenGL compatibility, Quadro RTX 4000, fixed 30 FPS, dummy audio. Evidence paths start in `_work/review`.

**Request.** Nico asked whether spells are colour-shifted per element like the units, as a palette and not "just purple". They were not: only the light of a cast followed the element. [Element palettes on casts](PRODUCT-SPEC.md#element-palettes-on-casts--19-december-2026) records the decision and the method.

**What was done.** `ElementTones.cs` regrades every piece colour of a sculpted cast when its stage is built. No cast was rewritten. The first version folded all hues into one arc and was read on frames of ten casts as pink and purple washes, which Nico also reported as flat. It was replaced by two ramps of twelve colours for each element, one for lights and one for lit parts. A second pass moved the element's second colour off the lit parts after a gold temple came out as a green temple for a Dark caster.

**Seen on frames.** Ten casts were filmed in all five elements with `--tour sculpt --key K --element N`, one frame with the subject formed and one at the hit: wolf, boulders, conch, dice, star, owl, temple, scorpion, windmill and two shared moves. [Six of them in five elements](../_work/review/kept/Element-palettes-on-casts.jpg). By eye every one reads as its element. The conch, temple and scorpion keep two or three separate colours. The wolf and the owl are one colour and its shade in every element, because they were written that way.

**Regression.** From the final build `./tools/verify-war.ps1 -Tours sculpt,skins,infusion,spells,full,batch,pace,spellkits` passed with a clean exit: 140 of 140 forced casts, 100 families in five elements, the pointer journey, 20 low-power wins with 20 drops, the opening fight at 668 frames and 636 preview casts. 91 unit tests passed. The build has no warnings. The repository guard passed.

**Kit comb-over.** A count over `branches.txt`, `families.txt` and the cast registry: 624 named moves and 136 casts. 100 basics share 5 casts, 100 family second skills share 10, 160 alternate second skills share 11, 164 alternate signatures share 10 and the 100 family-original signatures have one each. Element splits are 3-2 with 2-2-1 for 76 families and 2-2-1 with 2-2-1 for 20.

**Design table.** [SPELL-DESIGN.md](SPELL-DESIGN.md) was drafted by five parallel copies of this session, 20 families each, for about 1.6 million tokens, then merged. A script checked it against `branches.txt` and `families.txt`: 624 rows, every move present once with its owners, no subject twice, no new subject equal to a built one, one claimant for each claimed shared cast. Sixteen exact repeats between designers and two near repeats were rewritten by hand. Three families were read in full. The other 97 were not read, and nothing in the table has been built or judged for whether it can be built well.

**Not checked.** The other 130 casts in other elements than the one their tour case uses. Any cast in motion in a second element. The 21 older boss and effect casts, which already took their colours from the element. Whether fel green, sea foam and pale sky appear often enough to matter, since they need a light written in a colour from the far side of the wheel. Nico has not seen any of it.

### 19 December 2026 · Family signatures and element colours

Editor build on the test PC, Godot 4.6.3 Mono, OpenGL compatibility, Quadro RTX 4000, fixed 30 FPS, dummy audio. Evidence paths start in `_work/review`.

**Request.** Nico approved the proposed subject list ("Yes, build them"), then during the work asked for every unit and its gear to be colour-shifted toward its element. [Coverage](PRODUCT-SPEC.md#coverage-of-the-full-rework--19-december) and [element colours](PRODUCT-SPEC.md#element-colours-on-units--19-december-2026) record the decisions.

**How the signatures were built.** Ten parallel copies of this session each wrote one file of nine or ten pieces, `SculptedKinds1.cs` to `SculptedKinds10.cs`, about 10,000 lines, and built nothing. All ten compiled without a change. They used about 1.8 million tokens. Every family now has a sculpted original signature, so the registry holds 140 casts: 100 family originals, 21 alternates, 5 basics, 10 second skills and 4 boss signatures. 32 of the 91 new pieces have the caster run in.

**Tuning after the first film.** Every piece was filmed once as a 16-frame burst and read by eye. Twelve were changed: the Wind Spirit's wings were dimmed and moved upstage because they hid the party; the Sun Priest's temple was shrunk from a ring around the party to a rotunda upstage of it; the Tempest's windmill stood off the bottom-left of the frame and was moved upstage of the caster; the Plague Walker's skull and the Moon Owl were darkened from blown white and the skull turned toward the camera; the Cave Bat's roof was lowered into frame; the Restless Spirit's water was shrunk; the scorpion, weathervane, retort and prism were given a clear-floor search. The other 79 are as first written. Group four changed its file after its film and was filmed again.

**Weaker pieces as filmed.** The Corsair's ship reads as a dark leaning wall with a small shot. The Stitched Horror's hook and the Quillboar's quill ball are small. The Laughing Hyena's bone, the bolas and the tumbleweeds are slight for a signature. The Treant's roots and the lightning rods are thin. The Peak Drake's summit leaves the top of the frame. The stag, the hydra, the trellis and the scorpion stand close enough to a party member to overlap it on screen. The Reef Crab's wave and the coral flash near white at the hit.

**Later blows.** Several two-hit and three-hit pieces add a small rumble on each later blow. Rule 2 now allows it. Nobody has judged the feel.

**Element colours.** `ElementSkins.cs` was written by one more copy of this session after a read-only study of both sibling projects, tuned first on about 110 models' textures outside the game. In the game the `skins` tour draws every family's awakened form in all five elements: [000](../_work/review/kept/Element-colours-000.png), [020](../_work/review/kept/Element-colours-020.png), [040](../_work/review/kept/Element-colours-040.png), [060](../_work/review/kept/Element-colours-060.png), [080](../_work/review/kept/Element-colours-080.png). By eye on those stills the Human Warrior is red, blue, green, gold and violet with skin and face unchanged, and most creatures read as their element. Weak: Bone Guard and Risen Watchman barely change, the Thorn Satyr, centaur, Lost Banshee, Carrion Kite, Plainstrider and the white cats take only a light tint, and orc and ogre skin is tinted a little. Enemies shift too, which the cast films show. Named bosses are passed as natural and were not looked at.

**Found by the regression.** With element colours on, the full run ended with Godot reporting textures still allocated at exit, which the script counts as a failure. The colour code was not the holder. Baking colours uses enough memory that .NET collects in the middle of a fight, and that exposed an older fault: Godot never releases the two lighting maps of a sky that is freed before it has been drawn or freed from the collector's thread, and every scene made its own sky. A scene replaced in the frame it was made, and each indoor dungeon, which discards its sky at once, left two maps behind. A probe that only allocated memory reproduced it with colours off, and removing the sky removed it. Fixes: every scene now shares one sky, released once at shutdown; each sculpted cast frees its own piece materials when it ends; the model loader, the room builder and the colour code let go of their handles on shared model materials at once; the baked colour copies are freed at shutdown.

**Regression.** From the final build, `editor-sculpt.log`, `editor-skins.log`, `editor-infusion.log`, `editor-spells.log`, `editor-full.log`, `editor-batch.log`, `editor-pace.log` and `editor-spellkits.log` passed with a clean exit: 140 of 140 forced casts, 100 families drawn in five elements with 1,069 textures baked, the pointer journey, 20 low-power wins with 20 drops, the opening fight at 668 frames and 636 preview casts. 91 unit tests passed. The build has no warnings. The repository guard passed. The tours check that a cast builds, plays and leaves nothing behind, not how it looks.

**Films.** All 91 new signatures at normal speed (film deleted) and [one frame of each near its hit](../_work/review/kept/Family-signatures-sheet.jpg). Units in these films wear their element colours.

**Not checked.** Any of the 91 at 2x or 3x, on a five-enemy line, on a giant boss or in a cave. Any of them cast by an enemy at the party. Frame pacing and memory with 140 casts and baked colours. The pause when a model is first shown in an element, in particular a camp with forty residents. Android. Release exports. Nico has not seen the 91, the 36 shared moves, the shake or the colours in motion.

```powershell
./tools/verify-war.ps1 -Tours sculpt,skins,infusion,spells,full,batch,pace,spellkits
dotnet test ScrollsAndSlots.sln --no-restore
```

### 19 December 2026 · Shared moves of the full rework

Editor build on the test PC, Godot 4.6.3 Mono, OpenGL compatibility, Quadro RTX 4000, fixed 30 FPS, dummy audio. Evidence paths start in `_work/review`.

**Request.** Nico asked for shake that varies with each spell's visual impact, then for the entire set of skills for all families and elements, then during the work for more attacks where the unit moves and for visible stuns. [Coverage](PRODUCT-SPEC.md#coverage-of-the-full-rework--19-december) records what is built and what is proposed.

**How it was built.** The dispatch became a registry keyed by family, rule, basic and boss, each entry declaring its subject, its shake weight and whether the caster closes in. The five basics were written directly. The 31 shared second skills and alternate signatures were written by six parallel copies of this session, one file each, from a written design per piece, without building or running anything. All six files compiled on the first build. Every piece was then filmed as a frame burst and looked at once. Three are ports of Workshop pieces Nico approved: the keep, the totem and the tree.

**Tuning after the burst.** The basics got shorter talons and jaws and larger thrown objects. The carapace's plates were narrowed and lowered because the first version hid the whole party. The ad-hoc stun stars were removed from three pieces. No other piece was changed after its first film, which is less than the one to three rounds the Workshop gives its own.

**Weaker pieces as filmed.** The bramble and flagstones are small. The catapult and cauldron stand close to a party member. The totem's geysers are near white. The tree's bark is pale and striped. The phoenix's flash clips the top of the frame. The carapace's plates are still large. None of the 36 has been checked against a five-enemy line, a giant boss, a cave or the phone tier, or at 2x and 3x by eye. Several run 0.2 to 0.4 seconds past the end of their turn.

**Shake.** A cast's declared weight now drives its hit shake, scaled by the share of health removed, critical hits, kills and boss casters. Tours run clean. Nobody has watched it in motion, so every weight is a first guess.

**Physical attacks.** Run-in is now declared per cast. Close: the three melee basics, Pounce, Bash, Rip, Execute, Ambush and Wild hunt. Frame bursts show the caster running to the guillotine, the thicket and the paw's target and home again. Before this change every rebuilt signature kept its caster in place.

**States.** The prepared models carry no stun clip and no stun swirl. The extractor knows clip 14 as Stun but the export omits it. The mark here is built in the game: a dark overlay, slowed animation and a spiral around the crown of the head for stun, freeze and sleep, driven by the unit's real status after each hit and each action. A close-up shows a stunned bandit darkened under a gold spiral. The first version sat behind the name plate and was invisible. It was only seen on a forced cast in the review tour. A real fight that lands a stun, the freeze and sleep colours, and removal when the status ends were not watched.

**Regression.** `editor-infusion.log`, `editor-spells.log`, `editor-full.log`, `editor-batch.log`, `editor-pace.log`, `editor-spellkits.log` and `editor-sculpt.log` passed: the pointer journey, 20 low-power wins with 20 drops, the opening fight at 668 frames, 636 preview casts with recovery to the home position and 49 forced casts, with no engine errors or warnings. The 91 .NET tests passed after the cast descriptions changed. Frame pacing, memory, release exports and Android were not measured. A cast can now hold more than a hundred nodes per target, so those measurements matter more than before.

**Films.** All 36 shared moves at normal speed (film deleted) and [one frame of each](../_work/review/kept/Shared-moves-sheet.jpg). The slice films above predate the run-in change to Wild hunt.

```powershell
./tools/verify-war.ps1 -Tours infusion,spells,full,batch,pace,spellkits,sculpt
dotnet test ScrollsAndSlots.sln --no-restore
```

### 19 December 2026 · Impact, ground and Sulfuras after review

Editor build on the test PC, Godot 4.6.3 Mono, OpenGL compatibility, Quadro RTX 4000, fixed 30 FPS, dummy audio. Evidence paths start in `_work/review`.

**Review.** Nico watched the slice reel. His favourites, the three faults he named and the missing screen shake are recorded with the [basic quality rules](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells). He has not seen the changes below.

**Impact.** The camera now shakes on every landed hit in a fight and in the cast preview. Strength follows the skill slot, critical hits and boss casters. A critical hit or a signature also holds the fight for 0.045 to 0.07 seconds, divided by battle speed. Low-power repeats wait the same time. Sculpted casts add rumbles before the hit. The camp preferences gain a Screen shake switch, stored as a new profile field that defaults to on for older saves. Verified only by the tours running clean: shake cannot be judged from stills and nobody has watched it in motion. The right strength is a matter of feel and is provisional.

**Ground.** The conch, clam, chalice and volcano now rise from and sink into a ground that opens first and fades last, and the wolf forms on a pool of moonlight. Frame bursts of the conch, clam and volcano show the pool or the cracks before the subject, under it, and for about a third of a second after it has gone. The chalice and the wolf were changed the same way and were only seen in the reel.

**Sulfuras.** Rebuilt with a 3.4 second turn and the hit at 2.05. The frame burst shows the brand ring, the cracked floor, a cone about a third larger than before, lava brightening in its gullies, the eruption with spatter, a bomb landing on each of three targets and the molten flood that stays while the cone sinks. The cone's base reaches the nearest party member. The column of fire is hard to read in stills.

**Regression.** `editor-infusion.log`, `editor-spells.log`, `editor-full.log`, `editor-batch.log`, `editor-pace.log`, `editor-spellkits.log` and `editor-sculpt.log` passed with these changes: the pointer journey, 20 low-power wins with 20 drops, 636 casts with recovery and 13 forced signatures, with no engine errors or warnings. The opening fight takes 668 frames at 1x with the holds on heavy hits, against 660 before. The 91 .NET tests passed, including the save round trips. The slow-film window of the sculpt tour was lengthened afterwards and that tour was rerun. Not checked: an older save loading on this build by hand, the new switch by pointer, release exports and Android.

**Films.** Normal speed (film deleted), half speed (film deleted) and [the sheet](../_work/review/kept/Sculpted-slice-sheet.jpg) were filmed again from this build and replace the earlier ones.

### 19 December 2026 · Reference-route slice of sculpted signatures

Editor build on the test PC, Godot 4.6.3 Mono, OpenGL compatibility, Quadro RTX 4000, fixed 30 FPS, dummy audio. Evidence paths start in `_work/review`.

**Approval.** Nico watched the Worldsplitter clip on 19 December, said it was good and asked for the rest of [the slice](PRODUCT-SPEC.md#sculpted-spells--19-december-2026). He has not seen the other twelve.

**What was built.** Twelve more signatures, a held beat for Worldsplitter, joints, timed paths, an animate hook and the speed clock in the kit, and a `sculpt` tour that forces one cast per signature on its own route: Northshire Vineyards for four, Shadowfang Keep waves 1, 2 and 4 for four, Molten Core waves 1, 3 and 5 for five. The tour sets the caster's school so the family original is the cast shown. Three-hit signatures get one target and the rest get the whole opposing side.

**Rendered review.** Normal speed (film deleted), half speed (film deleted) and [a sheet with the formed and hit frames of each](../_work/review/kept/Sculpted-slice-sheet.jpg). Each signature was built, filmed as a frame burst and given one tuning round, except the star, the moon, the paw and the ribcage, which were kept as first filmed apart from colour. Worldsplitter, the dice and the wolf were also filmed at 3x: the arrival compresses, the formed hold stays near a quarter second, the action plays at real speed and the last fade runs into the next turn. These are fixed-step captures judged by frame stepping. No one has reviewed them in motion at full speed.

**Known weaknesses.** The wolf's smooth coat reads flatter than the Workshop's bull. The shackles and the volcano are low in contrast against Molten Core's floor. The chalice stands close to the Baron and its siphon lights are small. The paw was only filmed against one target after the first burst, where five overlapping paws were unreadable. Solid parts still leave with a short screen-door fade. Not checked: the critical camera cut, five-enemy lines for the party casts, giant bosses as targets, the cast preview at slow speed, 2x by eye, the phone tier and frame pacing.

**Regression.** `editor-infusion.log`, `editor-spells.log`, `editor-full.log`, `editor-batch.log`, `editor-pace.log`, `editor-spellkits.log` and `editor-sculpt.log` passed with all thirteen in place: the pointer journey, 20 low-power wins with 20 drops, 636 casts with recovery to the home position and 13 forced signatures, with no engine errors or warnings. The last cosmetic change was followed by a rerun of every tour except the journey and the batch. The opening fight now takes 660 frames at 1x because Moon rush uses the ranged signature timing. The 91 .NET tests passed. Release exports, Android and the other tours were not rerun.

```powershell
./tools/verify-war.ps1 -Tours infusion,spells,full,batch,pace,spellkits,sculpt
dotnet test ScrollsAndSlots.sln --no-restore
```

### 19 December 2026 · First sculpted signature

Editor build on the test PC, Godot 4.6.3 Mono, OpenGL compatibility, Quadro RTX 4000, fixed 30 FPS, dummy audio. Evidence paths start in `_work/review`.

**Source of the method.** Read the Workshop's `SPELL_WORKSHOP_HANDOFF.md`, `SPELL_STUDIO_SPELLBOOK.md`, `StudioSketch.Signatures.cs`, `StudioSketch.SetPieces.cs`, `SketchSolids.cs` and `StudioSurfaces.cs`, and its contact sheets under `scratch/sig5/r3`. The Workshop session answered a written list of questions on 19 December. Its reply arrived after Worldsplitter was built. The [rules and preferences](PRODUCT-SPEC.md#sculpted-spells--19-december-2026) taken from it are recorded in the specification. It had not seen this game, so its diagnosis of the older casts rests on a written description. Nico has approved the Workshop's first five sculpted signatures. Its eleven later ones were unreviewed on that date.

**Kit.** [Sculpt](../godot/scripts/Sculpt.cs), [the surfaces](../godot/scripts/SculptSurfaces.cs) and three shaders are new. Shapes, facings, carriers, paths, swing, grow and fade follow the Workshop's piece model. Triangle winding is corrected per face for Godot. Both export presets list the three shaders. Not ported yet: ribbon trails, hinges, looping flights and the Workshop's stock images.

**Worldsplitter.** Clip at normal and half speed (film deleted) and [contact sheet](../_work/review/kept/Worldsplitter-sculpted.jpg), from the opening Northshire fight at 1x. The axe forms over the weapon hand, stays in frame through the lift, lands on the two bandits on the logged contact frame and leaves a fractured floor with a rupture under each target. Checked in motion by frame stepping only. Nico has not reviewed it. The swing has no separate formed hold before the blow, and the stage stretches uniformly with battle speed. Not checked: the critical camera cut beyond one still, large bosses, a five-enemy line, caves, 2x and 3x by eye, and the phone tier. The axe uses the first target set's centre, so a single distant target gets the same full-length swing.

**Regression.** `editor-infusion.log`, `editor-spells.log`, `editor-full.log`, `editor-batch.log`, `editor-pace.log` and `editor-spellkits.log` passed with the new cast in place, including 636 casts with recovery and no engine errors or warnings on exit. The 91 .NET tests passed. The headless import that created the new id files logged the known EditorSettings shutdown message. Release exports, Android and the remaining tours were not rerun. Every other signature is still light-only.

### 19 December 2026 · Turn pacing

Editor build on the test PC, Godot 4.6.3 Mono, OpenGL compatibility, Quadro RTX 4000, fixed 30 FPS, dummy audio. Evidence paths start in `_work/review`.

**Rule.** [Battle pacing](PRODUCT-SPEC.md#battle-pacing--19-december-2026) replaces the 0.67 to 1.18 second actions. The earlier code played the attack clip during the approach, slid the unit about 9.5 units in a quarter second and started the next unit on the same frame.

**Rendered fights.** The new `pace` tour plays the opening Northshire fight automatically and logs each presented action. The same seed took 10 actions at every speed and won. It lasted 651 frames at 1x, 360 at 2x and 259 at 3x, or 21.7, 12.0 and 8.6 seconds including the opening delay, the wave change and the result. See `pace/pace-1x.log`, `pace-2x.log` and `pace-3x.log`. The 1x recording (film deleted) and [a melee contact sheet](../_work/review/kept/Turn-pacing-melee.jpg) show the turn toward the target, the run, the hit on contact, the run home and the turn back. These are fixed-step captures of one fight. They make no claim about feel on a phone or about interactive frame pacing.

**Regression.** `editor-infusion.log`, `editor-spells.log`, `editor-full.log`, `editor-batch.log`, `editor-pace.log` and `editor-spellkits.log` record the weapon infusion, five forced signatures, the pointer journey, 20 low-power wins with 20 drops and 636 casts at triple speed with recovery to the home position. The 91 .NET tests passed. The infusion check now compresses its beat so contact stays between its two samples. The cast sweep uses 36 frames per cast for the longer beats. The journey limit rose from 2,000 to 4,000 frames. Release exports, the other tours and Android were not rerun.

**Open.** Units without a ready stance stand still during the short wait before a melee signature. Ranged units still use a weapon swing as their cast animation because the prepared models carry no spell-cast clips. Hit reactions, knock-back and hit-stop are unchanged. Repeat farming at 3x now takes roughly as long per fight as 1x did before, which changes the measured farm times above.

```powershell
./tools/verify-war.ps1 -Tours infusion,spells,full,batch,pace,spellkits
dotnet test ScrollsAndSlots.sln --no-restore
```

### 18 December 2026 · Source checkout and private media build

Use [INSTALL-AGENT.md](../INSTALL-AGENT.md) to reproduce the build. Paths under `_work` and local media links throughout this log refer to developer evidence and will be absent from a clone.

**Source boundary.** The staged tree includes a reviewed launcher painting and 21 original ability sheets. The three workflow tests exercise the approved file hashes, rejected substitutions, renamed client binaries, embedded media, private directories and symlinks. The repository guard scans the index and reachable history. Generated packs, proofs, workbooks, video and platform exports stay local.

**Independent extraction.** A new directory populated from the Git index had no game data or import caches. The run used the test PC's installed SDKs, templates and dependency caches, and a local Vanilla Data directory with patches through patch-6. It used neither a sibling checkout nor a vMaNGOS database. The four-worker run in `_work/first-run.log` built 165 selected tiles across 28 worlds. The 487 creature GLBs matched the prior build's hashes. All equipment selections matched. The same eight display IDs had unresolved attachments in both builds, recorded in the local equipment audit. The 91 .NET tests passed.

**Repeat builds.** Both extractor DLLs had identical SHA-256 hashes after clean Release builds with two different Git revision stamps. An invalid input directory left the shell's original media override intact, including when it was absent. The Windows rooms tour passed with a whitespace-only override, using the executable's default media path.

**Render verification.** The first room capture exposed white scenery in Northshire. The new standalone check rejected the old assembly at `abbeygate01.glb`. The corrected builder resolves texture references from the originating tile. A repeat assembly using the fresh extraction checked 1,881 GLBs and all twelve camp surfaces. The private media manifest after portrait generation contains 2,338 files. The standalone workflow skips the obsolete private fallback icon catalog and unused supplemental map previews. The original item and status icons still come from the client.

The Windows smoke run exercised the campaign, twelve homes and reference rooms. The clearance tour passed 453 scenes, 1,151 formations and 20,036,637 camera and obstacle comparisons. The renderer reported two 349,524-byte texture leaks on shutdown after one long sweep. The inspection covers the current room stills and the stated checks, with no assertion of hardware performance on a new machine.

**Launcher.** The exported Windows template contains a six-size `GODOT_ICON` resource group. The Android debug APK has standard, adaptive and themed launchers from the same source image. Resource inspection and the local archive check do not establish physical Android behavior. Godot still logs its EditorSettings lookup on shutdown after successful exports.

### 18 December 2026 · Portrait journal and elemental skill combinations

**Collection.** Journal recording (film deleted) · [Human Warrior](../_work/review/kept/Journal-Warrior.png) · [Compare all](../_work/review/kept/Journal-Compare.png) · [Family sheet](../_work/review/kept/family-portraits.png) · [Recruit](../_work/review/kept/Models-0.png) · [Awakened](../_work/review/kept/Models-1.png) · [Raid appearances](../_work/review/kept/Models-2.png)

The Windows client rendered 100 portrait tiles from the local awakened models. It uses a single atlas in the browser and a single live actor in the selected preview. The models tour captures each of the 300 family and appearance combinations. Some models recur across appearances. The camera accounts for hovering, wings and large bodies. The sheets show one point in the idle animation. The library tour checks mouse rotation, five-element comparison, selection of the Water warrior's Shield Bash, workshop return, appearance switching, the Wind wolf, the last family, its signature and the raid selector. The serialized profile matched before and after browsing. Ownership marks count current allies. Lifetime discovery history is still separate work.

**Combat.** [Ability gallery](../_work/review/kept/Abilities.html) · [Self-contained gallery](../_work/review/kept/Abilities-Offline.html) · B12 recording (film deleted) · [Progression](../_work/review/kept/Progression.html)

The [assignment table](../content/war/branches.txt) gives each family a shared basic and five distinct pairs of second skill and signature, checked using combat rules without colors, names or stat scaling. 36 families have three second skills and two signatures, 40 have two and three, and 24 have three of each. The provisional awakening bonus for an alternate second skill that replaces an upgraded move is 15% attack bar. Effects and choreography use shared combat and animation patterns across families. The spellbook flags 164 new signatures for individual visual comparison. A successful cast check alone cannot establish visual uniqueness.

The roster uses 100 basic, 260 second skill and 264 signature paintings. With 100 leaders, nine passives and 12 encounter moves the total is 745. The color tour exercises 3,725 renders, including test palettes for encounters. The cast tour checks impact and recovery for 636 active moves at accelerated speed using one representative per move. Chrome tested 2,057 selectable icons, 42 image pages and seven widths from 320 to 1,024 pixels in each gallery. The workbook export reimported 500 members, 1,500 skill assignments, 264 signature review rows and the first six columns of all 745 icon rows. The latest .NET test run passed 69 game, 17 pack and five format tests.

**Simulation.** In `_work/review/branch-proof`, 64 fresh accounts using the scripted strategy cleared 53,760 campaign stages, 15,360 dungeon floors and 7,616 other destinations. Separate frozen-team probes ran 2,851,840 attempts with zero timeouts. Across 25,600 B12 trials at each checkpoint the win rates were 14.56% after Normal, 77.91% after Hard, 96.41% after Hell and 99.31% after the dungeon climb. In the earned repeat tests, 1,280 of 1,280 batches reached twenty victories on each of B10 and B11 and 1,196 of 1,280 on B12. These figures supersede the prior build's results below. They measure the scripted teams only.

**Builds.** SHA-256 prefixes are `C7EE9378359E305F` for the Windows client DLL, `940B4FBFF24A45B8` for the combat DLL, `29A2E174F1275DF0` for the PCK, `F5813491560B455E` for the arm64 debug APK and `3248BC6A27AF1B33` for the private manifest. Godot logged its EditorSettings shutdown lookup after packing. The APK passed shader and 21 compiled texture checks. Archive preparation verified 2,802 local media files. The Windows clips use fixed 30 FPS. Physical Android performance and touch remain unmeasured.

**Release checks.** `_work/review/kits-ui.log` records all ten Windows tours passing. This includes the 300 model previews, library navigation, B12 and its Light warrior replay, color and cast sweeps, introductory campaign, 20 wins with 20 drops, reference rooms, spell playback and weapon infusion. Separate results are in `branch-tests-latest.log`, `branch-proof.log` and `kits-deploy.log` in the same directory.

**Reproduction.** From the repository root after media preparation and Godot import, generate the private sheet before deployment. The following checks use the current platform exports and store logs in `_work/review`.

```powershell
./tools/verify-war.ps1 -Tours portraits
dotnet test ScrollsAndSlots.sln --no-restore
dotnet run --project tools/Game.Sim -c Release -- --ladder 64 20 _work/review/branch-proof
python tools/ladder_report.py _work/review/branch-proof _work/review/kept/Progression.html
dotnet run --project tools/Game.Sim -c Release -- --roles _work/atlas/roles.json
./tools/verify-war.ps1 -Release -Tours models,library,depths,colors,spellkits,full,batch,rooms,spells,infusion
python tools/ability_gallery.py _work/atlas/roles.json _work/review/kept/Abilities.html
python tools/ability_gallery.py _work/atlas/roles.json _work/review/kept/Abilities-Offline.html --standalone
./tools/deploy-android.ps1 -CheckOnly
```

### 18 December 2026 · Earlier build with 421 symbols

The [ability gallery](../_work/review/kept/Abilities.html), Shadowfang Keep B12 recording (film deleted) and [interactive progression report](../_work/review/kept/Progression.html) are local. Keep the gallery beside its `abilities` folder. All evidence paths below start in `_work/review` unless specified.

**Roles and art.** The combat data covers 500 playable members across 100 families. Attack includes 130 ATK and 67 speed attackers. HP has 92 max-HP attackers. Defense has 76 DEF attackers and 22 protectors. Support includes 63 controllers and 50 healers. `depth-unit.log` records 67 game, 17 pack and five format tests passing. Checks include 1,500 active skill assignments, combat stat mutations, shields, healing, floor gates, drop rates, repeat rewards, and migration of old saves.

The original paintings comprise 300 family actives, 100 leaders, nine passives and 12 skills for four encounter kits. The first Windows export omitted the sheets and shader. Both presets now include them, and the Android export checks all 12 compiled textures and the shader. The Windows colors tour reads rendered pixels for 421 symbols across five palettes, checking dominant channels and rejecting missing art. The 24 captures include the four extra test palettes for each boss skill. The gallery uses the boss's encounter element and displays all five variants of each family. Chrome checks exercised 2,057 selectable symbols, decoded all 24 pages, searched by name and ability and checked widths from 320 to 1,024 pixels. These checks cannot judge artistic quality or whether two motions look too similar. `Spellbook-Combat.xlsx` records the skill formulas, cast descriptions, comparisons, art coordinates, motifs and original fallback keys.

**Progression.** The run in `combat-proof` reproduced all eight CSV files in `matched` byte for byte. Extending the repeat tests to all 20 dungeons in `all-repeats` retained every previous batch result and reproduced the seven other CSVs byte for byte. Each seed starts with the tutorial party and six normal summons. The strategy spends earned currency, levels and equips members, rotates leaders, farms when blocked and trains additional allies for raids. All 64 accounts finished 840 stages, 240 dungeon floors and 119 other encounters apiece. The totals are 53,760 stage clears, 15,360 floor clears and 7,616 other clears including 1,344 raid clears. This establishes a viable path for the tested strategy.

Separate trials reuse an earned team and the same random seeds across difficulties. They include locked encounters without granting progression or loot. There were 2,150,400 dungeon, 414,720 campaign and 286,720 other trials with zero timeouts. Each cell below averages 25,600 attempts across 20 dungeons. These are local balance measurements. Exact comparative player win rates for other games are unknown.

| Account at checkpoint | B1 | B3 | B5 | B7 | B9 | B10 | B11 | B12 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Normal region 1 | 99.0% | 34.2% | 0% | 0% | 0% | 0% | 0% | 0% |
| Normal region 5 | 100% | 100% | 95.4% | 22.5% | 0% | 0% | 0% | 0% |
| Normal region 15 | 100% | 100% | 100% | 99.2% | 67.8% | 17.2% | 0.7% | 0% |
| Normal complete | 100% | 100% | 100% | 100% | 99.6% | 83.4% | 55.4% | 18.1% |
| Hard complete | 100% | 100% | 100% | 100% | 100% | 99.8% | 96.5% | 75.4% |
| Hell complete | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 95.9% |
| After dungeon climb | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 98.4% |

- At Normal region 15 the same squads won 96.6%, 81.5% and 34.1% of sampled Normal, Hard and Hell battles respectively. The comparison uses stages 6 and 7 in nine regions. First victories in the progressing run averaged 18.7, 27.8 and 45.3 actions. Retries totaled 99, 44 and 714. Hard has fewer retries than Normal for teams coming out of the full Normal campaign.
- Across 3,839 eligible low-power batches in 20 dungeons, 1,280/1,280 B10, 1,279/1,280 B11 and 1,174/1,279 B12 batches reached 20 victories. Seed 82313 had yet to clear Razorfen Kraul B12 at the repeat checkpoint. It later won with the expanded roster on attempt 13. Each batch stops on loss, reloads after win ten and reconciles gold and drops. Shadowfang B12 reached 20 in all 64 batches, Maraudon in 22. Single-fight success can overstate farming reliability.
- The same nine allies at Hell raids won 1.4% before reserve training and 95.8% after additional training and farming. `floor-economy.log` uses a separate 45-second attempt assumption with 5% losses. Median targeted Epic-or-better times over 10,000 histories were 1.05 hours for Haste, 3.54 for Ruin and 3.59 for Insight. Ruin and Insight exceeded 11 hours at the 90th percentile.
- `colored-b12.log` covers a fixed-step, 1,097-frame editor recording at 30 FPS from earned seed 534. The four waves end in a six-star Epic Ruin drop. The recording includes the result breakdown, Hell map, journal and skill preview.

**Windows and Android.** Godot 4.6.3 Mono, NVIDIA Quadro RTX 4000, OpenGL compatibility. SHA-256 prefixes are `1CBFC22E31159B4A` for the Windows client DLL, `B8B594D47BD5E96F` for the combat DLL, `7A324344D85A0743` for the PCK and `E296E0CC3FCF0A0D` for the signed arm64 debug APK. The export tool logs an EditorSettings lookup on shutdown after packing. The Android package passed the embedded shader and texture checks and `lru-deploy.log` records 2,801 verified private media files and archive generation. No physical Android device was attached for performance or touch testing.

- `lru-sweep.log` records the colors and B12 tours, 453 scenes with 1,151 formations and 20,036,637 camera and obstacle comparisons, and 235 waves with 1,589,808 further checks. The earlier eviction policy could discard the most recently loaded tile on successive requests. The replacement tracks the 48 most recently used local images independently from ability sheets. The clearance sweep recorded 356 local texture loads and no shutdown warning. The frontier sweep passed its gameplay checks but the GLES driver still reported two 349,524-byte textures at shutdown. The cause remains open.
- `lru-release.log` covers the campaign journey, low-power 20-win batch and 20 drops, library, reference rooms, infusion and spell checks, the village controls, all 12 homes and 312 fast casts with impact and recovery checks. Shadowfang's approach lane measured 24.5% of the viewport on wave one and 18.5% on wave four. These fixed-step runs are separate from the timing tests.
- `lru-memory.csv` samples Windows process counters every two seconds during overlapping fixed-step sweeps. The highest observed process peak working set was 658.92 MiB during the homes test. The largest sampled private allocation was 1,802.98 MiB during the cast test, falling to 1,040.72 MiB by the last sample. These figures exclude the beginning of the sweep and provide no measurement of Android, GPU memory or sustained thermal load.

**Frame pacing.** The off-screen Windows release ran each scenario three times with automatic skills, dummy audio, no screenshot capture and no fixed FPS after the other tests ended. `lru-perf.log` measures intervals between process ticks, including transitions between fights. The dungeon test uses a prepared level 60 party with +12 glyphs. It is independent of the B12 recording.

| Test | Frames | Median | p95 | p99 | Above 33 ms | Above 50 ms | Longest |
|---|---:|---:|---:|---:|---:|---:|---:|
| Starting campaign | 1,195 | 16.67 ms | 17.24 ms | 26.93 ms | 6 | 2 | 67.82 ms |
| Dungeon farming | 1,273 | 16.67 ms | 17.07 ms | 26.58 ms | 11 | 4 | 57.66 ms |

**Reproduce from the repository root** with the local media and current platform exports in place.

```powershell
dotnet test ScrollsAndSlots.sln --no-restore
dotnet run --project tools/Game.Sim -c Release -- --ladder 64 20 _work/review/all-repeats
dotnet run --project tools/Game.Sim -c Release -- --balance 45
python tools/ladder_report.py _work/review/all-repeats _work/review/kept/Progression.html
dotnet run --project tools/Game.Sim -c Release -- --roles _work/atlas/roles.json
./tools/verify-war.ps1 -Release -Tours colors,depths,full,batch,library,rooms,infusion,spells,village,homes
./tools/verify-war.ps1 -Release -Tours clearance,frontier,spellkits
./tools/verify-war.ps1 -Release -Tours performance,farm
python tools/ability_gallery.py _work/atlas/roles.json _work/review/kept/Abilities.html
python tools/ability_gallery.py _work/atlas/roles.json _work/review/kept/Abilities-Offline.html --standalone
```

### 18 December 2026 · Original map homes and collection

The local Windows x64 build uses Godot 4.6.3 Mono, OpenGL compatibility and a Quadro RTX 4000. SHA-256 prefixes are `E61E8F5B9651EE2D` for the client DLL, `6C2AEC2963AFEBF3` for its PCK, `77D3C602112BEB6D` for the Android debug APK and `87BEB92241528715` for the media manifest. Evidence paths below start in `_work/review` unless noted otherwise.

| Check | Evidence and limits |
|---|---|
| Map sources | `tools/camp_maps.py` selects sections from 22 continent tiles across 12 locations. `python tools/check_camp_maps.py` compared all 981 included terrain surfaces and the 2,617 included native scenery placements with the original tiles. See `map-source.log`. It preserves the source vertices, blend masks, textures and world transforms. Camp services, local lighting and water treatment are game additions. The maps are bounded. Booty Bay uses its land entrance, Winterspring uses Everlook. No free travel across the continents is implied. |
| Controls | `kept/Twelve-Camps.mp4` shows all twelve camps with 40 residents. `kept/Northshire-World.mp4` shows the 40-resident input test, including dragging, a simulated two-finger pinch, overview, moving the summoning service and undo. `release-village.log` records 598 connected walking spaces. Use `./tools/verify-war.ps1 -Release -Tours village,homes,frontier,clearance` to repeat the camp, encounter and collision checks. |
| Release | `windows-maps.log` records completed village, homes, library and gameplay tours. The default 40-resident layouts used in the homes tour had 410–720 connected spaces. `windows-clear.log` records 453 scenes, 1,151 formations and 19,552,653 obstacle and camera comparisons. Each formation gets its own render frame. Two 349,524-byte texture leaks were reported by Godot on exit from the long sweep. This remains unresolved. |
| Additional coverage | Before the final Bloodhoof starting angle and clearance test pacing changes, `grounds-journey.log` recorded the 235-wave tour, reference rooms, weapon infusion and critical casts. `grounds-release.log` recorded 20 low-power wins and 20 drops. These are fixed-step execution checks. |
| Map QA | The homes tour checks 25 pan positions at each of three angles and three zoom levels for 12 homes, or 2,700 sampled positions. It checks 216 site targets for overlap and visibility, then moves one service in each home and undoes the change. The camera check compares lens height against a sampled map and building height field. It does not detect every possible obstruction between the lens and the player. |
| Regressions | A previous camera test hid the entire Booty Bay entrance when its large bounds touched the camera ray. Native buildings now stay in place. A decorated Lakeshire test had 43 connected spaces. The revised waterfront center provides 415 in its default layout. Roaming uses the largest connected component. Sightlines to foreground trees are checked separately from building collision. A sampled grid cannot certify every moving limb, edge or camera path. |
| Game logic | `frontier-unit.log` has 54 game tests, 17 pack tests and five format tests. Added save round trips for exchanging and moving services, validation of new signature pairs, effect compatibility and self buffs. |
| Progression | The old fixed-team strategy stopped at Heroic Altar of Storms (`maps-sim.log`). The revised simulation uses earned trainers and rotates the lead after unsuccessful farming cycles. Seed 534 cleared all 840 stages with 953 wins including 88 dungeon clears, 22 losses and 43,174 actions (`maps-team-sim.log`). This is one strategy and seed. |
| Roster | `Spellbook-Maps.xlsx` records 100 families, 500 members, 1,500 active assignments, 100 leaders, nine personal passives, 115 instance wave lineups, four independent boss kits and 421 distinct assigned icons. Workbook reimport found no formula errors. `library` checks page six, the last family, its workshop, and the raid gallery. |
| Casts | `release-spellkits.log` recorded 312 fast casts. `reel4.log` records 107 chapters in `kept/Spell-Workshop-v4.mp4`. `artcheck.log` and `paircheck.log` cover the assignment browser and 104 paired chapter seeks in Chrome. Distinct combinations of 16 openings and 16 finishes still share visual components. Playback does not establish visual parity or certify a human comparison. |
| Equipment | `world-pack.log` records 487 displays, 183 equipment requests and eight unresolved source references on displays 1693, 5327, 6103, 7534, 9169, 10546, 11383 and 12350. See `_work/npc-recipes/audit.json`. |
| Android | Both exports completed. Godot reported an EditorSettings lookup during shutdown after packing. `./tools/deploy-android.ps1 -CheckOnly` verified hashes and archive generation for 2,801 private media files, about 866 MiB. ADB listed no device. Android interaction, loading time, frame pacing, memory and thermal behavior remain unmeasured. |

### Earlier world build

**18 December 2026 · World and formation pass.** Windows x64, Godot 4.6.3 Mono, OpenGL compatibility, Quadro RTX 4000. SHA-256 prefixes are `1BEE7D1B18F0ACFE` for the Windows client DLL, `DAB01F9D9DEDEB85` for its PCK, `F1EDF92E1FB45C87` for the arm64 debug APK and `D314EF23BE5F2E61` for the media manifest. All review paths below are relative to `_work/review` unless stated otherwise.

| Check | Evidence and limits |
|---|---|
| Formation | The released `rooms` tour measured a 9.60-unit minimum center distance on Shadowfang wave 1 and 9.43 on wave 4. The vertical gap between the nearest rows of projected feet was 24.5% and 18.5% of viewport height. The check fails below 9.59 or 9.42 units respectively or below 17% of viewport height. See `release-rooms.log` and `kept/Spacing-comparison.png`, previous views on the left. |
| World tour | The Windows release passed `frontier` with 40 residents in all twelve camps, a check for completed strides and separation, zoom, tapping a moving ally, pinning, upgrading, collecting and switching camps. It rendered 235 waves including all 115 instance waves and the first stage in each region. See `kept/frontier`, `release-frontier.log` and `spaced-release.log`. The last run emitted no texture cleanup errors. Long names can truncate in overhead plates and wide flying bosses such as Onyxia still need individual size adjustments. |
| Clearance | `wide-clear.log` records 453 scenes, 1,151 formations and 19,571,553 camera and obstacle samples in the editor after widening the lane. Camp checks now use a single fixed camera per sample. Earlier passes emitted shutdown texture errors. The editor rerun after managed resource cleanup had none. The bounds checks do not assess every animated limb, label or cinematic frame. |
| Campaign and combat | `frontier-unit.log` records 52 game, 17 pack and 5 format tests. `world-sim.log` records three campaign difficulties, 901 wins, nine losses, 36 dungeon clears and 20,554 actions using the simulator's automated progression and reload policy. This is a single simulated path. The final Windows build passed the normal journey, infusion, rooms and forced spell tours. |
| Spell records | `content/war/motions.txt` and `awakening.txt` supply the written directions and upgrade rules. The local `Spellbook-World.xlsx` covers 24 families, 120 members, 360 elemental skill assignments, four independent boss kits, 117 icons and 115 patrols. The previous world build passed 84 Workshop casts at accelerated timing and the 20-win repeat. The 31 chapters of `kept/Spell-Workshop-v3.mp4` play from the icon board. Checked all 28 suggested pairs in `_work/icon-source/compare.html`. Pause and use the frame slider for exact comparisons since browser playback can drift. Gnoll and wolf share pursuit, and several basics and second skills share motion. No blanket uniqueness or Workshop parity approval. |
| Locations | 106 new prepared views across 25 entrances supplement the nine Shadowfang and Core views. The other campaign regions use regional art arranged around the combat floor. These are staged compositions. See `_work/npc-recipes/views.json` for source distances. Zul'Farrak wave 1 has the largest anchor offset at 107.64 units. Some Ruins of Ahn'Qiraj and Dire Maul views also require location review. Onyxia repeats warders and whelps. |
| Asset scope | Equipment audit covers 274 displays with 140 requests for equipment. Six unresolved references remain on 1693, 6103, 9169, 10546, 11383 and 12350. See `_work/npc-recipes/audit.json`. Both exports finished with Godot's editor shutdown diagnostic about the Android adb setting. Verified hashes and archive generation for 1,411 media files. ADB reported no connected device. No phone performance or installation result. |

### Prior Workshop and slice builds

**18 December 2026 · Spell Workshop review.** Windows x64 release, Godot 4.6.3 Mono, OpenGL compatibility, Quadro RTX 4000, driver 596.71. SHA-256 prefixes are `1d31de5c4e5d3f7a` for the Windows PCK, `046b62fa85225c1f` for the Android arm64 debug APK and `2787abec4500f4a3` for the private media manifest.

| Check | Result |
|---|---|
| Local catalog | Indexed the named icon assets and DBC references in 79 MPQs across five local client trees, plus the prepared Quest and War libraries. After decoding, 75,191 references yielded 6,633 distinct RGBA images by dimensions and pixels. The browser, tables and 31 unresolved spell icon names are under `_work/icon-source`. The search excludes missing images. Coverage depends on archive lists, cross-probed names, client tables and prepared folders. |
| Assignment | 72 family actions, 12 encounter actions, 24 leader icons and 9 personal passives. All 117 assigned images have explicit tags and distinct pixel keys. Verified the catalog files, selected art against the deployed images, manifest hashes, search by spell ID, filters and thumbnails. Remaining tags are inferred. Colors describe the pixels. The same skill uses the same art across the five schools. |
| Motion | `_work/review/kept/Spell-Workshop-v2.mp4` shows 22 live previews with staged single-recipient hits. The workbook `Spellbook-Workshop.xlsx` includes time offsets, shared paths and proposed treatments. References include MSUIClient Infuse, Mending Rain, Signatures and FE8 and the Azeroth Quest VFX primitives. Visual acceptance and paired uniqueness checks remain open. Riverpaw Gnoll and Dire Wolf share pursuit choreography. Nine families outside these routes still use the fallback signature. |
| Combat | All 69 solution tests passed in `_work/review/slice-tests.log` (47 gameplay, 17 pack, 5 format). Packaged Windows passed `spellkits`, `infusion`, `spells`, `full` and `rooms` in `_work/review/spells-verified.log`. The kit test uses pointer input to open the roster preview, browse, slow down, replay and return. It renders 57 skills across 15 families and four encounter bosses using 3× combat timing, checking icon presence, effect creation, discharge and return to position. This test covers a representative school per kit. |
| Full fights | `Northshire-v14.mp4`, `Shadowfang-v14.mp4` and `Molten-Core-v14.mp4` in `_work/review/kept` show the same winning lineups and seeds as the earlier clears below. All three reached the rewards screen. The recording harness supplies leveled teams for the instances. All four MP4s decoded to the end. These 1280 × 720 fixed-step 60 fps movies do not measure interactive performance. |
| Platform | Rebuilt both targets and verified the necessary shader entries in the APK. The Godot editor still emits the shutdown settings message described below. No Android handset or thermal measurements in this pass. |
| Playback | Chrome opened all 22 chapter buttons in `picks.html` and sought the local v2 movie to the matching cast. Checked half speed and advancing from Eclipse to Wild hunt. The preview controls are available when the local MP4 is present. |
| Recorder | The first movie harness reported audio playback and graphics resources at exit after recording. Explicitly stopping music, releasing the stage and allowing the queue to drain before quitting cleared the warnings in a 60 fps Molten Core repeat. See `_work/review/verbose-core-clean.log`. This was a recorder change only. |

**18 December 2026 · Earlier three-route build.** The user’s private media and clips stay on this machine.

| Check | Result |
|---|---|
| Combat | 68 tests passed in `_work/review/slice-tests.log`, including 46 gameplay, 17 pack and 5 format tests. New cases cover scoped and global leadership, defense, once-only shields, raid handoffs, cooldown retention and both offensive boss signatures. |
| Release | Rebuilt Windows x64 and Android arm64 debug. Corrected a failed export that omitted the two new shaders. Packaged Windows passed `rooms`, `infusion` and the pointer-driven `full` tour. Both new shaders were found in the APK. Godot reports an editor settings message on headless export shutdown. No Android device or mobile performance validation in this pass. |
| Routes | `_work/review/kept/Twelve-rooms-v11.png` shows Northshire Vineyards (3), Shadowfang Keep (4) and Molten Core (5). Elwynn uses staged local props and terrain materials. Keep and Core use clipped sections of their instance geometry with controlled playing surfaces. A short entrance runs after a scene change. Continuous travel, all other zones and all other instances still need art direction. |
| Clears | Local 1280 × 720, 60 fps movie recordings with audio in `_work/review/kept`. `Northshire-v11.mp4` used level 1, seed 198. `Shadowfang-v12.mp4` used level 50, seed 176. `Molten-Core-v12.mp4` used level 48, seed 194. Recording harness selected winning seeds and supplied leveled teams for the instances. These are offline auto-battle demonstrations, not frame-rate or difficulty measurements. |
| Status and effects | Both bosses and both mid-bosses have individual kits. See `Buildup-v12.png` and `Hit-v12.png` for isolated, forced casts. Ordinary units have overhead health bars. The top boss bar includes timed effects. Crit close-ups can crop peripheral models and nameplates can overlap during crowded casts. Shared signature patterns remain under review. |
| Geometry | Editor tour checked 413 scenes, 1,111 formations and 46,549,116 sampled camera and prop pairs. Screens cover the three routes. This is a collision sample, not a frame-by-frame guarantee. The editor’s first clearance run logged graphics-resource cleanup errors on shutdown. The rerun passed. |
| Data | `_work/npc-recipes/audit.json` covers 149 display IDs, including 67 with equipment requests. Display 1693 has no main-hand attachment and head display 15676 on 9169 supplies no separate model. Shared template choices still need review. Arugal 2353 has helm 11258, both shoulders 11432 and staff 6322 (display 11259). |
| Catalog | `Spellbook.xlsx` covers 24 active families, 120 members, 360 active skill assignments, 24 squad leaders, 9 personal passives and 12 boss moves. The 124 candidate groups are a survey only. No family has passed a paired visual uniqueness review. New awakening branches, the full roster, ten camps and 30–40 roaming residents remain design targets. |
| Other tours | The editor journey, five spell studies and 20-win batch passed. The weapon check asserts that the shell is active during the wind-up and removed after contact. It also captures leader and passive presentation. |

**17 December 2026 · playable, acceptance open.** Windows x64 release, Godot 4.6.3 Mono, OpenGL compatibility, Quadro RTX 4000, driver 596.71, 1280 × 720 off-screen. SHA-256 prefixes identify the Windows client `0D6C2CBC9C5F0322`, shared rules `820D72B078F4E2EC`, PCK `1650AA47B911F01E` and arm64 debug APK `3D3CF3FAB2EB73ED`. Local evidence lives under `_work/review/`. See [commands](../INSTALL-AGENT.md#4-build-the-game).

| Check | Observed result |
|---|---|
| Solution | 63 passed, including 41 core, 17 pack and 5 format tests. Includes backup recovery, v1 fixture, deterministic replay, six-slot rules, repeat loss on run seven, full bag, fusion, appearance entitlement, practice defense and a solo three-squad raid. See `windows-tests.txt`. |
| Rendered journey | Seed 173. Pointer events tapped Summon, roster, map, atlas, formation, manual skills, results, equip and claim. JSON round-trip preserved the wearer and rejected a repeated claim. See `release-full.log`. This tour uses an isolated in-memory account. File replacement has separate tests. |
| Repeats | Low-power run returned to camp, summoned, resumed and finished with 20 wins and 20 drops. Fixed simulation step, dummy audio. See `release-batch.log`. |
| Stage clearance | Transformed mesh bounds include branches and crowns. Decoration placement reserves the combat space through the camera. The release tour checked 413 setups, 1,077 formations and 45,949,392 camera/obstacle pairs. It tests feet, torso and head rays with nine positions along each focus path. Coverage includes every wave of 280 Heroic campaign stages, 27 Normal instances, 60 floors, 20 rivals, five sanctuaries, the world boss and 20 camp arrangements. See `release-clearance.log`. This test checks scenery, not collisions between animated limbs, weapons or units. |
| Effects | Five scripted critical signatures, two captures each. Review `kept/spell-*-*.png`, `kept/camp.png` and `kept/fight.png`. Capture timing is independent of real-time profiling. |
| Progression | Seed 534. The expedition simulation started from normal resources and cleared all 840 campaign stages, with 48 dungeon and 25 sanctuary wins, 12 defeats and 23,605 actions. It chooses and upgrades drops automatically, discards surplus and serializes at each region. See `expedition.txt`. This is one scripted route. |
| Android | Debug export and archive entry checks passed for the scene, shader includes and arm64 rules. Both exports logged a Godot EditorSettings shutdown diagnostic after packing. ADB listed no devices. Private media deployment, physical play, touch, resume, battery and thermal tests remain open. |

The local pack manifest begins with SHA-256 `185FB3414DD2E387`. The Android deployment dry run read and hashed 339 files (205 MiB) and built the tar stream without a device. Only listed assets enter the archive. The last media pass removed an incorrect reflection layer from gear. The armor preview, spell captures, clearance and dungeon timing were repeated afterward. The other tours used the same executable before this art correction.

### Windows timing

Each timing tour ran three automatic victories at 2×, real time, no screenshots and dummy audio. The farm used five awakened level 60 units with six +12 campaign glyphs each. The opening tour used the original three-unit party. Frame intervals start after the first scene setup, include transitions between runs and exclude initial process launch. Ready means the first camp setup returned, before presentation.

| Release tour | Ready | Samples | Median | p95 | p99 | Over 33 ms | Worst frame |
|---|---:|---:|---:|---:|---:|---:|---:|
| Northshire Vineyards | 671 ms | 1,657 | 16.67 ms | 17.52 ms | 25.94 ms | 2 | 52.31 ms |
| Heroic Deadmines | 682 ms | 1,484 | 16.67 ms | 17.39 ms | 26.48 ms | 1 | 57.84 ms |

One frame in each tour exceeded 50 ms. Deadmines ended at 8.964, 17.871 and 25.882 seconds after launch. The earlier editor farm reached 161.75 ms before preloading and party preservation. These are separate builds. No controlled speedup claim follows from the comparison. Logs are `release-performance.log` and `release-farm.log`.

### Acquisition sample

`--balance 9` ran 10,000 histories per Heroic farm, a nine-second fixed attempt, 5% simulated losses, 14,000 starting gold, actual per-win gold and +12 costs. The same history tracks a five-star-or-better matching slot/main, the target and its Epic-or-better subset. Seeds are 100,000 × history index + attempt. Values beyond 12,000 attempts are censored. See `balance.txt` and [the predicates](../tools/Game.Sim/Balance.cs).

| Farm and six-star target at +12 | Usable median | Target median | 90th percentile | By 4 h | Censored | Epic+ median |
|---|---:|---:|---:|---:|---:|---:|
| Deadmines · Haste II, Speed and three specified lines | 17 runs | 0.91 h | 2.97 h | 95.75% | 0 | 1.40 h |
| Shadowfang · Ruin IV, Crit Damage, Speed ≥10 and Crit | 23 runs | 3.45 h | 11.27 h | 55.11% | 21 | 4.69 h |
| Blackfathom · Insight VI, Accuracy, Speed ≥10 and Health % | 21 runs | 3.46 h | 11.38 h | 55.28% | 19 | 4.66 h |

1,029 of 100,000 standard summons rolled five stars. Inventory review time, variable clear times, actual defeat rates, lunar acquisition and overall grind reduction remain unmeasured. The 90th percentile for Ruin and Insight still exceeds ten hours.

### Remaining acceptance work

The [route](../content/war/routes.txt) and [instance](../content/war/instances.txt) tables establish playable entrances. The 100–150 family target, more independent boss kits, grouped wings, authored phases, location review, camp social interactions, raid outfit polish and expanded TBC/Wrath appearances remain open. Arena uses local rivals and practice defense. Remote defense sharing and cooperative play are absent. The v1 importer archives retired records without awarding replacement glyphs. Longer hardware soak, crash interruption during commit, hands-on audio, full memory profiling and physical Android checks remain open.

## Historical baseline · start of 17 December 2026

The following table describes the desktop prototype before this implementation.

| Existing evidence | Gap to close |
|---|---|
| [Game canvas](../godot/scripts/GameCanvas.cs) draws the prototype screens. The model viewer is separate. | Render real units and environments in the playable camp, battle and roster. |
| [Combat](../src/Game.Core/Combat.cs) is a seeded speed-order mock with basic damage. | Implement manual commands, action bars, kits, reactions and replayable AI. |
| [Gear](../src/Game.Core/Gear.cs) and [roll tables](../content/rules/gear-roll-tables.json) still describe worn equipment. | Separate combat glyphs from visual outfits. |
| [Zones](../content/zones/zones.json) enable one region with 49 placeholder rows. [Layout](../content/zones/stage-layout.json) describes 18 encounters. | Replace slot-driven equipment maps with six glyph stages and a boss. Inventory actual Vanilla destinations. |
| [Saves](../src/Game.Core/Saves.cs) validate a strict v1 format. | Preserve old saves during a versioned migration. |
| [Pack builder](../src/PackBuilder/Cli/PackBuilderCli.cs) and the local human proof use Vanilla data. | Verify additional TBC/Wrath inputs per format and asset type. |
| [Android tools](../tools/README.md) provide export and device entry points. | Verify the complete game on physical target-class Android hardware. |

## Work sequence

Use the evidence above to track each gate. Keep acceptance open until the associated behavior is demonstrated.

| Order | Deliverable | Passing evidence |
|---|---|---|
| 1 | Establish PC and Android baselines | Capture current timings, hardware, renderer, build, memory, cold boot and screen transitions. Verify asset imports on both. |
| 2 | Versioned core and data | Load a real or fixture v1 profile safely. Validate six glyph positions, five elements, seven stages and new IDs in content, schemas, saves and tests. |
| 3 | First playable journey | New profile → living camp → summon → three-unit manual fight → reward → equip → Chronicle claim → reload. Real 3D models, sounds and touch input in the game. |
| 4 | Full first region | All seven Elwynn stages, native recruit, boss, camp upgrade, second camp switch, dungeon access, four- and five-unit battles, awakening and a complete 20-run batch. |
| 5 | Collection and endgame | Test evolution to 60, duplicates, fusion, elemental sanctuaries, set dungeons, tower, Arena bots, world boss, three-squad raid and a skin on compatible forms. |
| 6 | World coverage and release | Reconcile the Vanilla destination inventory, all set sources, chapter rewards and difficulty curves. Run progression, soak and device checks on representative early and late accounts. |

### Migration and save safety

- Add a new schema version and a repeatable migration fixture. Preserve the original save before writing an upgraded copy. Reject unsupported versions clearly. Never reset a profile silently.
- Map Earth to Wind consistently across game IDs, visuals, advantages and serialized data. Isolate legacy asset names behind a mapping where required.
- Define an explicit table for old stage IDs to new region progress. A previous Hogger clear should retain boss credit. Prevent duplicate first-clear grants.
- Decide compensation for retired equipment before converting inventories. Preserve legacy item records and the prior seed until conversion is verified. Do not invent a one-to-one mapping of 17 slots to six.
- Save roster identities, skills, awakening, glyph ownership, presets, team assignments, layouts, camp unlocks, claims and the last committed battle. Interrupt writes during tests and verify a recoverable profile with no duplicated loot.

### Gameplay checks

| Rules | Minimum test |
|---|---|
| J1–J4, H1–H2 | Start fresh. Earn an objective before viewing it. Claim twice across a reload. Confirm one award. Switch and edit homes, restore one default and verify the other layout and all account services survive. |
| W1–W5 | Enumerate the destination inventory, campaign nodes and actual loot tables. Prove each set is reachable and each region has slots I–VI plus a boss. Check every difficulty, reward source and override for illegal Epic or Legendary grants. Check native recruits are grades 1–3. |
| U1–U6 | Inspect a beast and a humanoid, all five elements, an awakened transformation, skill-ups and cap at every star. Preview a raid skin before ownership. Confirm eligible current and future members unlock it with identical combat stats. |
| G1–G5 | Enumerate main-stat legality. Exercise all qualities through +15. Verify distinct lines, stat ranges, unchanged innate, per-step gold, no failure and identical seeded results for bulk and single upgrades. Apply a conflicting preset and ensure no partial transfer. |
| C1–C4 | Replay identical inputs through manual commands, AI replay, accelerated presentation, disabled cinematics and low-power display. Compare ordered combat events, resulting state and rewards. Check tie cases, debuffs, immunities, counters, revived actors and transitions between waves. |
| R1–R3 | Count exactly 20 wins and 20 rewards. Repeat with failure on run 7, full bag, manual stop and suspension during reward commit. Check summary, resume point, no lost grants, no duplicate grants and no hidden extra run. |
| W5, G5 | Complete a raid alone. Reject duplicate active unit and glyph IDs across teams. Confirm Arena bots and all progression work without a network. |

## Economy tests

**G6 · Define success before running simulations.** A usable off-set item and a very good targeted piece are different events. Report both. Start with the following provisional benchmarks and publish any changes with the results.

1. Pick a real eligible endgame farm, an achievable team and a repeatable route. Measure seconds per attempt, failures, transitions, inventory pauses, gold income and upgrade costs.
2. Example target A is a six-star Haste II with SPD main and at least three of HP%, DEF%, ATK% and Accuracy among the regular lines at +12. Example B is a six-star Ruin IV with CRIT Damage main, SPD of at least 10 and CRIT Rate at +12. Include another role before generalizing. Report Epic-or-better subsets separately.
3. Simulate the actual drop and enhancement code over at least 10,000 independent player histories per target. Use recorded seeds, a declared keep rule and a realistic gold balance. Count search time through the qualifying upgrade. Report median, 90th percentile, fraction successful by four hours and unfinished runs. Retain censored histories in the analysis.
4. Target a median of 3–4 hours for a very good targeted piece. Also inspect usable drops at 5–15 minutes, good pieces at 30–60 minutes and exceptional results at 10–20 hours as provisional checkpoints. Tune set pool, grade frequency, gold and roll weights before adding currencies or guarantees.

**Sanity check.** With independent attempts of fixed duration, success chance per attempt for a 50% chance by attempt N is `1 − 0.5^(1/N)`. At one minute per attempt, 180–240 attempts imply approximately 0.38%–0.29% per attempt, including failures. This is a check on the combined probability of the final result. Simulation must still model costs and variable time.

**U3–U5 · Collection.** Validate that each pool sums to 100%, Arcane and Lunar allocate 1% to natural five-stars, and Normal allocates 3% to natural three-stars. With independent draws at that rate, approximately 63.4% of accounts see one or more by 100 draws. Record expected draws and the long tail. Measure actual scroll income per hour by source, including one-time rewards separately. Test Light/Dark effort across equivalent grades, first and sixth six-star costs, time to a useful skill-up and native recruit rates. For the 60–65% reduction target, compare with a declared baseline at matching milestones. Until one is established, report absolute times only.

## Visual and device tests

Use the sibling projects as engineering and art references. Their tests do not establish results in this game. Paths below are relative to each project's root.

| Project | Read or review | Application |
|---|---|---|
| MSUIClient | `shared_docs/SPELL_WORKSHOP_HANDOFF.md`, `shared_docs/SPELL_STUDIO_SPELLBOOK.md`, `MSUIClient/Creator/Sketch/StudioSketch.Signatures.cs` | Compare Basics, Tomes and Signatures in motion. Use the revised Tome reel and review page under `scratch/studio-1215` when available. |
| SuperUI-ARPG / Azeroth Quest | `docs/ABILITY-PRESENTATION.md`, `docs/VERIFICATION.md`, `godot/scripts/Vfx/` and `godot/scripts/World/` | Investigate phase timing, reused resources, first-use stalls, animation and bounded scene loading. Profile changes locally. |

- **Motion.** Record idle, approach, anticipation, contact, recovery and return to play at normal and accelerated speed. Review a basic hit, heal, layered area spell, signature crit, boss, awakening and skin in the actual game camera. Verify readable damage, no invisible hits, no clipping and no lingering effects.
- **Performance.** Record device, resolution, renderer, quality, thermal state and build. Separate cold entry, first cast and repeated casts. Report median, p95 and p99 frame times, frames above 33 and 50 ms, memory high-water mark and scene-switch growth. A 60 FPS target allows about 16.7 ms per frame. Keep screenshot readbacks outside timed runs.
- **Android.** Use a physical Pixel 10-class or newer phone for acceptance. Exercise touch targets, safe areas, back, suspend, wake and low-power controls. Run enough repeated 20-battle batches for a 30-minute thermal check. Compare normal and low-power elapsed time, rewards, temperature and battery behavior. Document missing hardware as unverified.
- **Evidence.** Record date, build identifier, content revision, device, input or seed, observed result, paths to retained evidence and remaining defects. Distinguish simulation, rendered capture and hands-on play.

## Capture retention

Take as many review images as needed. Put disposable intermediate frames directly in `_work/review/disposable/` with names such as `routine-elwynn-000123.png`. Use unique names. Keep references, failures, milestones, before/after comparisons, selected clips and linked evidence elsewhere, for example `_work/review/kept/`. Existing screenshots and audit folders are outside cleanup.

A local three-hour reminder runs [the cleanup helper](../tools/clean-review-captures.ps1) on this device. It processes only direct children matching `routine-<letters, digits, underscores or hyphens>.png`, `.jpg` or `.webp`. It retains the newest 12, all files from the last three hours and images with adjacent `.keep` markers such as `routine-01.png.keep`. A `.keep` in the disposable folder, review folder or `_work` suspends cleanup. It skips links and never traverses capture subfolders. Leave uncertain material outside the disposable folder.

Preview manually with `.\tools\clean-review-captures.ps1`. Add `-Apply` to prune eligible images. Use the same helper during long sessions if the scheduled run is unavailable. Never broaden cleanup to source art, existing screenshots, saves, packs, build outputs or unrelated projects.

**What must stay.** The ready check reads these, and a cast without them has to be filmed again: `Spellcraft-frames` in the output folder, and in `_work/review/kept/Spellcraft` the folders `reel`, `reel-2x`, `reel-3x`, `branches`, `lead-matter` and `two-matter`, all logs, `10-Interrupted.mp4`, `Interrupt2.mp4` and `Interrupt3.mp4`. Before a large cleanup, move the files aside, run the full check, then delete.
