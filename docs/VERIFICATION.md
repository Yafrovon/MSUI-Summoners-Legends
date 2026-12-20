# MSUI: Summoner's Legends · Delivery and verification

[Product specification](PRODUCT-SPEC.md) · [Economy tests](#economy-tests) · [Visual and device tests](#visual-and-device-tests) · [Capture retention](#capture-retention)

## Playtest evidence

### 20 December 2026 · Title and save compatibility

On Windows, the exported client's window title matched **MSUI: Summoner's Legends**. In a temporary profile, Godot resolved `user://chronicle-v2.json` to the same path with the previous and current project settings. The release passed the journey, Journal and 4,085 icon render checks. All 110 .NET tests passed.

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

**Skill bar.** A film of the opening fight shows the bar changing from Dire Wolf to Murloc Tidecaller to Human Warrior with each action, so it already followed the acting unit; the review films did not, and now do. The border on the skill in use went through three versions on frames: a translucent panel that Nico called dim, a style-box glow whose shadow filled the whole button, and the present shader, which lights only the border ([clip](../_work/review/kept/Skill-border.mp4)). Its first shader build failed to compile on a reserved function name and showed a white box on the frame; fixed and re-filmed. Seen on six enlarged frames only. Nico has not seen it.

**Films.** [The moves of the three starter families at normal speed](../_work/review/kept/Family-moves-starters-1x.mp4), 16 casts. No reel of all 504 was made; it would run about 40 minutes. `--tour sculpt --keys kind:12:,kind:13:` films the casts of chosen families.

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

**Films.** [All 91 new signatures at normal speed](../_work/review/kept/Family-signatures-1x.mp4) and [one frame of each near its hit](../_work/review/kept/Family-signatures-sheet.jpg). Units in these films wear their element colours.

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

**Films.** [All 36 shared moves at normal speed](../_work/review/kept/Shared-moves-1x.mp4) and [one frame of each](../_work/review/kept/Shared-moves-sheet.jpg). The slice films above predate the run-in change to Wild hunt.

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

**Films.** [Normal speed](../_work/review/kept/Sculpted-slice-1x.mp4), [half speed](../_work/review/kept/Sculpted-slice-half-speed.mp4) and [the sheet](../_work/review/kept/Sculpted-slice-sheet.jpg) were filmed again from this build and replace the earlier ones.

### 19 December 2026 · Reference-route slice of sculpted signatures

Editor build on the test PC, Godot 4.6.3 Mono, OpenGL compatibility, Quadro RTX 4000, fixed 30 FPS, dummy audio. Evidence paths start in `_work/review`.

**Approval.** Nico watched the Worldsplitter clip on 19 December, said it was good and asked for the rest of [the slice](PRODUCT-SPEC.md#sculpted-spells--19-december-2026). He has not seen the other twelve.

**What was built.** Twelve more signatures, a held beat for Worldsplitter, joints, timed paths, an animate hook and the speed clock in the kit, and a `sculpt` tour that forces one cast per signature on its own route: Northshire Vineyards for four, Shadowfang Keep waves 1, 2 and 4 for four, Molten Core waves 1, 3 and 5 for five. The tour sets the caster's school so the family original is the cast shown. Three-hit signatures get one target and the rest get the whole opposing side.

**Rendered review.** [Normal speed](../_work/review/kept/Sculpted-slice-1x.mp4), [half speed](../_work/review/kept/Sculpted-slice-half-speed.mp4) and [a sheet with the formed and hit frames of each](../_work/review/kept/Sculpted-slice-sheet.jpg). Each signature was built, filmed as a frame burst and given one tuning round, except the star, the moon, the paw and the ribcage, which were kept as first filmed apart from colour. Worldsplitter, the dice and the wolf were also filmed at 3x: the arrival compresses, the formed hold stays near a quarter second, the action plays at real speed and the last fade runs into the next turn. These are fixed-step captures judged by frame stepping. No one has reviewed them in motion at full speed.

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

**Worldsplitter.** [Clip at normal and half speed](../_work/review/kept/Worldsplitter-sculpted.mp4) and [contact sheet](../_work/review/kept/Worldsplitter-sculpted.jpg), from the opening Northshire fight at 1x. The axe forms over the weapon hand, stays in frame through the lift, lands on the two bandits on the logged contact frame and leaves a fractured floor with a rupture under each target. Checked in motion by frame stepping only. Nico has not reviewed it. The swing has no separate formed hold before the blow, and the stage stretches uniformly with battle speed. Not checked: the critical camera cut beyond one still, large bosses, a five-enemy line, caves, 2x and 3x by eye, and the phone tier. The axe uses the first target set's centre, so a single distant target gets the same full-length swing.

**Regression.** `editor-infusion.log`, `editor-spells.log`, `editor-full.log`, `editor-batch.log`, `editor-pace.log` and `editor-spellkits.log` passed with the new cast in place, including 636 casts with recovery and no engine errors or warnings on exit. The 91 .NET tests passed. The headless import that created the new id files logged the known EditorSettings shutdown message. Release exports, Android and the remaining tours were not rerun. Every other signature is still light-only.

### 19 December 2026 · Turn pacing

Editor build on the test PC, Godot 4.6.3 Mono, OpenGL compatibility, Quadro RTX 4000, fixed 30 FPS, dummy audio. Evidence paths start in `_work/review`.

**Rule.** [Battle pacing](PRODUCT-SPEC.md#battle-pacing--19-december-2026) replaces the 0.67 to 1.18 second actions. The earlier code played the attack clip during the approach, slid the unit about 9.5 units in a quarter second and started the next unit on the same frame.

**Rendered fights.** The new `pace` tour plays the opening Northshire fight automatically and logs each presented action. The same seed took 10 actions at every speed and won. It lasted 651 frames at 1x, 360 at 2x and 259 at 3x, or 21.7, 12.0 and 8.6 seconds including the opening delay, the wave change and the result. See `pace/pace-1x.log`, `pace-2x.log` and `pace-3x.log`. [The 1x recording](../_work/review/kept/Turn-pacing-1x.mp4) and [a melee contact sheet](../_work/review/kept/Turn-pacing-melee.jpg) show the turn toward the target, the run, the hit on contact, the run home and the turn back. These are fixed-step captures of one fight. They make no claim about feel on a phone or about interactive frame pacing.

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

**Collection.** [Journal recording](../_work/review/kept/Collection-Journal.mp4) · [Human Warrior](../_work/review/kept/Journal-Warrior.png) · [Compare all](../_work/review/kept/Journal-Compare.png) · [Family sheet](../_work/review/kept/family-portraits.png) · [Recruit](../_work/review/kept/Models-0.png) · [Awakened](../_work/review/kept/Models-1.png) · [Raid appearances](../_work/review/kept/Models-2.png)

The Windows client rendered 100 portrait tiles from the local awakened models. It uses a single atlas in the browser and a single live actor in the selected preview. The models tour captures each of the 300 family and appearance combinations. Some models recur across appearances. The camera accounts for hovering, wings and large bodies. The sheets show one point in the idle animation. The library tour checks mouse rotation, five-element comparison, selection of the Water warrior's Shield Bash, workshop return, appearance switching, the Wind wolf, the last family, its signature and the raid selector. The serialized profile matched before and after browsing. Ownership marks count current allies. Lifetime discovery history is still separate work.

**Combat.** [Ability gallery](../_work/review/kept/Abilities.html) · [Self-contained gallery](../_work/review/kept/Abilities-Offline.html) · [B12 recording](../_work/review/kept/Shadowfang-B12-Kits.mp4) · [Progression](../_work/review/kept/Progression.html)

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

The [ability gallery](../_work/review/kept/Abilities.html), [Shadowfang Keep B12 recording](../_work/review/kept/Shadowfang-B12-Combat.mp4) and [interactive progression report](../_work/review/kept/Progression.html) are local. Keep the gallery beside its `abilities` folder. All evidence paths below start in `_work/review` unless specified.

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

**17 December 2026 · playable, acceptance open.** Windows x64 release, Godot 4.6.3 Mono, OpenGL compatibility, Quadro RTX 4000, driver 596.71, 1280 × 720 off-screen. SHA-256 prefixes identify the Windows client `0D6C2CBC9C5F0322`, shared rules `820D72B078F4E2EC`, PCK `1650AA47B911F01E` and arm64 debug APK `3D3CF3FAB2EB73ED`. Local evidence lives under `_work/review/`. See [commands](../README.md#verify).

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

**U3–U5 · Collection.** Validate the standard pool sums to 100% and allocates 1% to natural five-stars. With independent draws at that rate, approximately 63.4% of accounts see one or more by 100 draws. Record expected draws and the long tail. Measure actual scroll income per hour by source, including one-time rewards separately. Test Light/Dark effort across equivalent grades, first and sixth six-star costs, time to a useful skill-up and native recruit rates. For the 60–65% reduction target, compare with a declared baseline at matching milestones. Until one is established, report absolute times only.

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
