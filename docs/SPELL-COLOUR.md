# Spell colours that break the element rule

The [prompt for the agent doing this work](SPELL-COLOUR-PROMPT.md) sets the stages and where to stop.

**24 December 2026 · Phase 6 · U7b–d and W6 · stages 1 to 3 finished, and a sample of 40 filmed**

Nico, 24 December: "a number of spells have the wrong color to their element? as in, why does a fire element cast blue spells". The rule was already written. On 19 December Nico decided that a spell follows the element of whoever casts it, never as a flat wash of one hue. It is [rule 13](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells), with the [palette table](PRODUCT-SPEC.md#element-palettes-on-casts--19-december-2026).

The spells broke it because none of the ten checks tested colour. Three agents built spells against the rule and all 1,309 were still reported as ready.

## Stages 2 and 3: the repair

| Result, 24 December | Before | Now | Checked |
|---|---|---|---|
| **Pairs the check fails** | 1,827 | **0** | 2,280 of 2,280, read and drawn on the final code |
| **Pictures looked at by eye** | 0 | **2,280, one seen wrong** | See [how they were looked at](#how-the-pictures-were-looked-at) |
| **Spells blocked by colour** | 1,309 | **1** | 1,309 |
| **Spells ready for review** | 0 | **0** | Every older film shows the old colours |

2,134 pairs in 1,223 spells look different from before. All were looked at in stills, and [40 were filmed](#stage-4-a-sample-of-40-films).

### What was changed

- **One shared last step.** [worn.gdshaderinc](../godot/shaders/worn.gdshaderinc) turns a colour to the caster's element where it leaves the shader, so no route can pass it. 322 spell shaders end with it. [ElementWear.cs](../godot/scripts/ElementWear.cs) does the same for lamps and sparks. A colour that already belongs is not touched, named bosses are left alone and stone, bone, iron and smoke only lean.
- **The second colour stays second.** In 120 pairs an element's second colour had taken over, and the spell read as another element. The lists in `ElementWear.cs` hold them to the main colours: 26 Fire led by gold, 3 Water by green, 24 Wind by yellow, 25 Light by sky or deep amber, 42 Dark by green.
- **A few spells in their own files,** where one colour was left or a tone was wrong: Quiet Eye, Spirit Rain, Slam, Blinding Screech, Herd Call, Nova's steam, Void Current, Sour Harvest and Sunscale Brace.

No line that switches the palette off was deleted. 59 scripts and 322 shaders differ from the copy made before stage 2.

### Proof that only colours changed

| Compared with the copy from before | Result |
|---|---|
| Pieces, shaders, sizes, times and settings | The same in 2,280 of 2,280 pairs |
| Drawn outline | Middle difference 0.0004 of the shape, largest 0.084 in Snowbank. It is measured by brightness, so a new colour moves it a little |
| Shaders | 322 differ in the include and the last colour step only |
| Sound files | None changed |

### How the pictures were looked at

Every pair was looked at on sheets that show the spell alone and in the scene, and its colours were written down. After each repair the new pictures were compared with the ones already seen. A pair whose colours had moved was looked at again. One that had not kept its earlier look, although its file is newer. The written colours were then tested against the final pictures, and 150 notes that no longer fitted were corrected after another look.

**The check alone was not enough.** It passed about 120 pairs in which a second colour led, such as a Dark spell that was green all over. The eye found those. A sheet per element of the spells nearest to its neighbour found the last 51.

### Faults found in the check itself

- When a spell was read twice, an older reading could win over a newer one. Stage 1 read each pair once, so its numbers stand.
- After drawing a few spells again, the older pictures beside them counted as new. Now only a full run does that.
- The ten older checks did not expire when the shared colour step changed. They do now.

The limits it judges by are the ones measured in stage 1.

### Not sure about

- **Fel green in Dark.** Dark spells are now led by violet, with green as the accent. If a Dark spell may be mostly green, a line in the list brings it back.
- **The ground mixes in.** Thin light takes the colour behind it. Violet looks peach or reddish over yellow grass and the red path (`book:Kazrun`, `kind:75:0`), and Nova's thin steam looks cream there. The colours themselves are right.
- **Pale gold in Fire.** `book:Shara`, `kind:88:1:Howl`, `catalog:Sporeling:2:Spore Mist` and `catalog:Wisp:1:Mote` are still pale gold as white heat.
- **The 19 December palette.** Light in Dark no longer goes to wine red, and light in Light no longer goes to orange, because both read as Fire over grass. Solid parts keep them.
- **Squirrels.** The Ancient Protector's squirrels follow the element.

**After the ground markers, 24 December.** [New markers under units](VERIFICATION.md#ground-markers) changed a file that every spell passes through, so the dated results count as old. All 2,280 pairs were read again without a window and their pieces and colours are identical. They were not drawn again, because Nico asked to stop filming. The results in this file still hold, but the tool will ask for a new drawing before it calls them current.

There are no exceptions in the list. Not checked beyond the sample: motion, awakened, off, resisted and single versions, and 2× and 3× speed. Not checked at all: live battle and the cost of the extra shader step on Android.

### Stage 4: a sample of 40 films

Nico, 24 December: "pick a small sample but varied, and make this < 20 mins. We dont need gigs of video". Filming all spells is off.

40 of 2,280 pairs were filmed: 8 Fire, 9 Water, 8 Wind, 8 Light and 7 Dark, from 40 families and 40 script files. 13 were chosen by hand because they were repaired or doubtful. The other 27 were drawn at random. The sample has three awakened, three off, three resisted and one single version, and three each at 2× and 3×. It took 75 seconds with three windows and 26 MB. Eight moments of every film were looked at, and 12 films were looked at in large crops with only the light the spell adds.

| Result | Films |
|---|---|
| **In their element from start to end** | 38 |
| **Reads as another element** | 1: `catalog:Gryphon:1:Beak Strike` in Light. Its wings are deep amber over dark panes and look orange brown |
| **Showed no spell** | 1: `catalog:Troll Magi:4:Venom Pact`, off. The spell does not trigger in that version, so its colour was not tested |

Beak Strike had passed the check and my look at its still, noted as dull gold. It is now recorded as seen wrong. The 40 most amber of the other Light stills were looked at again, and about 10 have the same orange brown look, such as `book:Kizzi`, `book:Caladormu`, `book:Greeble`, `book:Mellor`, `book:Estelle`, `kind:39:0` and `kind:48:0`. Amber is in the approved Light palette, so whether they turn gold is for Nico. Another 141 amber Light stills were not looked at again.

Readiness still asks for a film of every spell at three speeds, so it stays at 0 of 1,309. Nobody has changed that rule.

## Stage 1: the check

This is the record from stage 1. Its counts are from before the repair.

[spell_colour.py](../tools/roster-map/design/visuals/spell_colour.py) judges every spell in every element that uses it. It uses two sources:

- **Drawn.** The spell alone on black at sixteen moments. This sees every colour, including those written in shader files.
- **Read.** The final colour of every piece, material, spark, lamp and overlay, without a window. This names the piece that is wrong and its route.

| Result, 24 December | Fail | Checked |
|---|---|---|
| **Spell and element pairs** | **1,827** | 2,280 |
| **Spells with at least one wrong element** | **1,060** | 1,309 |
| Fire | 289 | 456 |
| Water | 385 | 456 |
| Wind | 398 | 456 |
| Light | 339 | 456 |
| Dark | 416 | 456 |
| Spells shared by several elements | 412 | 420 |

915 spells are wrong in every element that uses them and 145 only in some. 19 pairs fail as one flat wash and 8 for having no colour at all.

| Route past the palette | Failing pairs | Spells |
|---|---|---|
| 1. Palette off for the whole spell | 1,342 | 806 |
| 2. Palette off for one piece | 856 | 514 |
| 3. Colour handed to a material | 1,378 | 808 |
| 4. Colour written in a shader file | 623 | 394 |
| 5. Lamp, spark or native effect | 321 | 216 |

Most failing pairs use more than one route, so the rows add up to more than the total. Turning `Tone` back on would settle only the 102 pairs where route 1 is alone.

### How often the check is wrong

It fails all six known bad spells and passes ten good ones, two per element, chosen by eye before the check was run. [Fourteen tests](../tools/roster-map/design/visuals/test_spell_colour.py) hold it to that.

Pictures were drawn at random and mixed. The colours were written down before the check's answer was shown, with six clearly wrong pictures hidden among them.

| Look | 30 passes | 30 failures | Hidden pictures caught |
|---|---|---|---|
| First, on an earlier version of the check | 6 wrong by eye | 3 right by eye | 5 of 6, so one sheet of 11 pictures does not count |
| Second, on the check as it is now, all new pictures | **1 wrong by eye** | **5 right by eye** | 6 of 6 |

The check was tightened after the first look and has not changed since the second. Enlarged, the five were two real faults the eye had missed (`book:Yzora`, `book:Sable`), two false alarms (`book:Grendel`, `kind:18:1:Rip` in Light) and one borderline (`book:Orlok`).

One miss in 30 can still mean up to about one in six. No spell is therefore ready on the check alone. Someone must also look at its picture and write down the colours.

Two spells were known to pass wrongly, `book:Groll` and `book:Kiri`, both Fire with small blue parts. Both are repaired and were looked at again.

### How it blocks

[verify_cast.py](../tools/roster-map/design/visuals/verify_cast.py) needs a pass and a recorded look in every element that uses the spell. Both expire when the spell's own code, shared spell code or a shader it uses changes. 62 spells were ready before, and rule 13 alone blocked all 62. A [test](../tools/roster-map/design/visuals/test_verify_cast.py) proves that a wrong-coloured spell is blocked when everything else passes. With the new line taken out, that test fails.

```powershell
python tools/roster-map/design/visuals/spell_colour.py read
python tools/roster-map/design/visuals/spell_colour.py draw --windows 3
python tools/roster-map/design/visuals/spell_colour.py judge
python tools/roster-map/design/visuals/spell_colour.py show book:Vorga
```

Reading all pairs takes about a minute without a window. Drawing all takes about 6½ minutes with three windows, and it refuses a fourth. Give spell keys to do only those. Results are in `spell-colour.psv`, looks in `spell-colour-looks.psv` and exceptions in `spell-colour-exceptions.psv`. There are no exceptions yet. The check refuses a glowing piece there.

### Not covered

- Awakened, resisted, off and single versions, and 2× and 3× speed.
- Whether any preview is a named boss that keeps its own colours.
- Changes to the native media packs do not reopen a spell.

### Spell rules that no check tests

There are 60 numbered [rules](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells). This list comes from reading the code of the checks.

| How it is checked | Rules |
|---|---|
| **Nothing tests it and nobody is asked (28)** | 2 Impact, 6 Assembly and motion, 7 Variety, 8 Weight, 9 Attacks move, 10 States, 12 Placement, 14 Fit, 15 Basics read, 17 Still modelled and its own, 18 Shelved, not deleted, 19 Seen from the side, 20 Growing a part, 21 A cast that hangs over is small, 22 One cloud, one colour, 23 Name the subject first, 24 A glow makes a part light, 30 Attached effects, 31 Plan the mix, 38 Edge of the light, 42 Verify the rig, 45 Edges of every light, 49 An awakening can trigger, 53 Armed between actions, 54 One fighter through an outcome, 57 Particle borders, 59 Energy softens an edge, 60 The display reports |
| **Only a question, any typed answer passes (18)** | 3 Weight matches the caster, 4 Subject, 5 Beats, 25 Sound follows the action, 26 Sound matches the material, 32 What actually moves, 33 Weight against the body, 34 Give the signature room, 36 What makes and removes an object, 39 Grip on the fastest frames, 40 Time the last piece, 41 Both ends of a weapon, 46 False contacts, 48 Keep the hit fixed, 50 Trace each reward, 51 Last joint at full extension, 52 Path past bystanders, 55 Both endpoints after framing |
| **Partly tested (11)** | 1 Ground and 58 Magical object (479 of 1,309 spells, with a note and a still), 11 Review (films exist, approval is not tested), 16 Numbers stay numbers (1× only), 27 Follow the object (a record exists), 28 Actual member (a few numbers), 29 Interrupted actions (only where a cut sound is listed), 35 Each recipient (the count only), 43 Count bodies (three casters), 44 Count the consequences (listed films exist), 47 Inactive passive (listed passives) |
| **Tested and blocking (3)** | 13 Element, 37 Verify first, 56 Target column |

## The first rough count

This came before the check and is replaced by it. A first script compared the colours in each 1× film with the element of its caster. It is a rough count. Six of the worst were also looked at, and all six were wrong.

| Preview element | Clash | Previews |
|---|---|---|
| Dark | 105 | 180 |
| Water | 105 | 264 |
| Fire | 83 | 456 |
| Wind | 45 | 216 |
| Light | 12 | 193 |
| **Total** | **350** | **1,309** |

Another 256 are doubtful and 703 look mostly right. By builder, 201 of the clashes are the lead's, 76 are Agent Two's and 73 are Agent Three's. "Clash" means under 30% of the strong colour in the film belongs to the element. "Doubtful" means under 50%.

Known limits of the script: brown wood and stone count as orange, a moving caster adds its own body colours, and it cannot tell conjured matter from real matter. It is not good enough to pass a spell.

**The previews hide part of the problem.** 420 spells are shared by two to five elements, but each has one film in one element. 128 of those are in the clash list. Counting each element that uses each spell gives 2,280 pairs to check, not 1,309.

## Known bad spells

Any colour check must fail all six.

| Spell | Caster's element | What it shows |
|---|---|---|
| `catalog:Water Elemental:1:Droplet` | Fire in the film, used by all five | Bright blue water |
| `catalog:Water Elemental:2:Rainfall` | Fire in the film, used by Fire, Light and Water | Pale blue cloud, blue pools |
| `book:Brakk` | Water | Glowing lava parasol and shield |
| `book:Grumm` | Dark | Blue bear from a blue pool |
| `book:Vorga` | Dark | Ice-blue coils |
| `retained:kind:19:1:Roar` | Water | Lava pits and burning rings |

`book:Cobalt` is a different case. It is a Water hound and its spell is blue, which is right. In the preview its body still looks like fire. Check whether the body skips its element colour there.

## How colours got past the palette

`Sculpt.Toned` in [Sculpt.cs](../godot/scripts/Sculpt.cs) passes a piece's colour through [ElementTones.cs](../godot/scripts/ElementTones.cs). There are at least four ways round it, all found by reading the source:

1. **Switched off for the whole spell.** `Tone=null` appears on 337 lines in 84 of the lead's files. A comment in [SculptedMoves14.cs](../godot/scripts/SculptedMoves14.cs) allows it when one element owns the move and the move is drawn in that element's colours. Many are not drawn that way.
2. **Switched off for one piece.** `Natural=true` skips the palette. Agent Three's files use it heavily. Rule 13 allows it only when the colour is the piece's identity.
3. **Colours handed straight to a material.** [EnchantedMatter.cs](../godot/scripts/EnchantedMatter.cs), [HallowedWork.cs](../godot/scripts/HallowedWork.cs), [EnchantedGround.cs](../godot/scripts/EnchantedGround.cs), `TwoCoat`, `TwoGround` and [SculptedThreeMatter.cs](../godot/scripts/SculptedThreeMatter.cs) set glow, core, base and soil colours from fixed values. Turning `Tone` back on does not reach these.
4. **Colours written inside a shader file.** These never pass through C# at all.

The [counts](#stage-1-the-check) are above. The check adds a fifth route for lamps, sparks and native effects. Named bosses keep their own colours by design (`NativeBoss`).

## State of the project before stage 1

- **Only 62 of 1,309 spells pass the ten checks on the current code.** The other 1,247 are not known to be broken. Taking the status symbols off changed shared files, so their earlier reviews no longer count.
- 710 of the lead's spells changed when the symbols came off. Every normal-speed film was made again. The 2× and 3× films were stopped partway, because the colour work will replace many of them. `refilmed-fast.txt` lists the 807 of 1,356 jobs that finished. Treat every other 2× or 3× film of those spells as old or cut short.
- 96 spells share the self-heal and self-shield light. It was corrected after their last films, and only five have been filmed since. The rest are in `users7t.txt`.
- New observation texts for the 710 are drafted in `lead-notes.json` and not recorded. The matching plans are already in `cast-intent.psv`.
- The build has no errors. 147 .NET tests pass. 3,927 headless plays ran with no errors.
- Nothing is committed. The spells are previews and are not in live fights.

## Tools kept for this work

In `_work/review/kept/Spellcraft/colour-handoff/`, which Git ignores. Run them from the project root.

| File | Use |
|---|---|
| `spell-colours.csv` | Every spell with its film number, builder, elements, share in its element and result |
| `measure_colour.py` | The rough measurement above. Give it spell keys to measure only those |
| `shot.py NAME key@1.2,1.7` | Stills at chosen seconds, one row per spell, into `look/` |
| `refilm4.py WORKERS` | Films a list. Set `LIST`, `DONE` and `SPEEDS`. Each worker is a game window |
| `headless.py` | Plays all 1,309 at three speeds without drawing. About 3½ minutes, six processes |
| `full_check.py` | Counts how many spells pass on the current code |
| `recordlead.py LIST NOTES` | Records ten observations per spell. Add `--write` to save |

`--tour sculpt --key K --element 0..4` plays a spell in Fire, Water, Wind, Light or Dark. `reel.py` has no element option yet.
