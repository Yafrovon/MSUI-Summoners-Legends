# Spellcraft in three workspaces

> **Finished, 23 December.** Both workspaces are [merged](VERIFICATION.md#three-workspaces-merged), their folders were deleted with Nico's approval, and the main checkout now contains all 1,309 previews. See the [colour review](SPELL-COLOUR.md) for their current status. The rest of this page is the record of how the work was divided.

**22 December 2026 · divides the 716 previews left in the [handoff](SPELLCRAFT-HANDOFF.md)**

The handoff still sets the method and the quality bar. This page only says who builds what and how the work comes back together. Where the two differ, this page wins: the handoff's "work solo" now means one agent per workspace, without subagents.

| Owner | Workspace | Films | Families | Previews |
| --- | --- | --- | --- | --- |
| Lead | `SuperUI-War` | 390–398, then 22–487 | Grove Dryad, then Dwarf Rifleman through Forest Grell | 243 |
| Two | `SuperUI-War-Two` | 488–1052 | Glade Keeper through Orc Warlock | 236 |
| Three | `SuperUI-War-Three` | 1053–1308 | Troll Headhunter through Void Terror | 237 |

Films inside a range that are already ready stay as they are. `Spellcraft-split.csv` in the output folder lists the exact keys. `Sound-split.csv` beside it assigns every unused recording.

## Rules that keep the merge possible

1. **Stay in your workspace.** Never write to another one. All three began from the same checkpoint. A copy of its sources is in the lead's `_work/spellcraft-base`.
2. **New code goes in new files.** Name them `SculptedTwo….cs` or `SculptedThree….cs`, with shaders `two_….gdshader` or `three_….gdshader`. Everything is one partial class, so start every new method, record, field, colour and helper with `Two` or `Three`. The lead uses ordinary names.
3. **Never edit an existing cast file, helper or shader.** Ready casts are bound to the exact bytes of those files, so one edit can reopen dozens of them. To revise a retained cast, build the new version in your own file and route to it. If a shared helper has a real fault, report it to the lead.
4. **Shared lists take additions only.** These are `SculptedScores.cs`, `SculptTour.cs`, `register.py`, `verify_cast.py`, `spellcraft.py`, `spellcraft.psv`, `spellcraft-layers.psv`, `cast-intent.psv` and `cast-checks.psv`. Add your own lines or statements. Do not extend the long one-line lists, reorder, reformat or change another owner's entries.
5. **Keep the playlist at 1,309 in its present order.** Film numbers are how the footage is matched.
6. **Use only your recordings.** Choose from your rows in `Sound-split.csv`. A c-number take still belongs only to its original key. New cue labels start with `two` or `three`, and so do new recordings (`sc-two…-1`). The daily ElevenLabs limit is shared by all three. If nothing assigned fits and generation is unavailable, leave the Sound test open and say so.
7. **Leave the shared documents alone.** Agents Two and Three write their results in `docs/SPELLCRAFT-TWO.md` or `docs/SPELLCRAFT-THREE.md`. The lead updates the verification record, the ongoing checklist and the handoff.
8. **No commits, pushes, publishing, live installation or cleanup** in any workspace.
9. **Share the machine.** Render with one worker. Stop only the programs you started.

## Lessons from the first family

- Mix a new family before filming its conditional cases. The engine logs the sound only when the mix exists, and the check rejects a branch film without that line.
- In the lead workspace `spellcraft.py … --only label` rebuilds named mixes and keeps the rest of the record. Always follow it with `check_spellcraft.py`, which reads the whole bank.
- Run the headless playback at 2× and 3× even when the films are clean. Its slow frames expose poses that assume an earlier frame was drawn.
- The owner will not listen to every cast. An agent that cannot hear judges Sound with `tools/sound/measure_spellcraft.py`, fixes anything outside the range and starts the observation with **Measured, not heard**. Never describe a measured sound as heard.

## Changes on 23 December

- **[Rule 58](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells) applies to all three owners:** the object itself must look magical. Say so in each plan and compare a held still with an approved cast. The ten checks do not test it. The [screening of the lead's share](VERIFICATION.md#rule-58-screening-of-the-leads-share) found 128 plain props out of 243, since [rebuilt](VERIFICATION.md#magical-material-and-ground-for-the-leads-128).
- **[Rule 1](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells) applies to all three owners too:** whatever rises from or sinks into the turf needs a magical ground that opens before it and shuts after it. Let the ground fall dim while the body stands. The lead's helpers are [EnchantedMatter.cs](../godot/scripts/EnchantedMatter.cs) for material and [EnchantedGround.cs](../godot/scripts/EnchantedGround.cs) for the ground. Copy them as they are and design each cast in your own file. The [gate](../tools/roster-map/design/visuals/lead_matter.py) covers only the lead's 243 for now.
- **[Rule 9](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells) changed and applies to all three owners:** most attacks leave their place. They strike close, cast from the middle, attack from the air, or go through the ground. Dragons lift off, breathe down and glide home. Count your moving share before and after and put both numbers in your results page. The lead's [CasterRoads.cs](../godot/scripts/CasterRoads.cs) moves the caster over a finished cast without changing its contact. The `Roads*.cs` files show it in use. Copy the first as it is and write your own ways in your own file.
- **[Rule 59](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells) is new and applies to all three owners:** energy takes the hardness off an edge, sometimes. Decide for each body whether it stays crisp, gets an edge of its own element or loses its surface, and keep something crisp in most casts. The lead's helper is [HallowedWork.cs](../godot/scripts/HallowedWork.cs). The lead has been [through the earlier 593](VERIFICATION.md#ground-material-edges-and-movement-for-the-earlier-593) on rules 1, 9, 58 and 59, so leave those to the lead. Rule 57 has an addition about light cut straight by the turf. Film each edged cast with and without its edge and compare. The lead and Three both found edges that were listed and never drawn.
- **[Rule 60](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells) is new and applies to all three owners:** a spell never draws status symbols, turn dots or bars over a head. The fight display already shows them. Stolen, cleansed or passed effects move as light from body to body ([SculptedThreeEssence.cs](../godot/scripts/SculptedThreeEssence.cs)), healing warms the body ([SculptedTwoMending.cs](../godot/scripts/SculptedTwoMending.cs)) and a resist runs off the chest (`ThreeShrug` in [SculptedThreeKit.cs](../godot/scripts/SculptedThreeKit.cs)).
- **`Sound-reassigned.csv` changes the sound split.** The lead used 62 of Two's recordings and 9 that Three left unused. Two must not use those 62 and gets 101 unused lead recordings instead. Nothing Three used is affected.
- **Trim the humanoid bodies first.** The lead's [study_bodies.py](../tools/roster-map/design/visuals/study_bodies.py) removes overlapping outfit parts with `--dress`. Two still needs it before filming Human Paladin, Orc Warlock, Night Elf Sentinel, Forsaken Apothecary and Night Elf Druid. Three filmed Troll Headhunter, Gnome Tinker, Goblin Sapper, Troll Witch Doctor, Tauren Spiritwalker and Dwarf Shieldbreaker with different body files, so those films need a look at the merge.

## Handing back

Finish whole families. A family is ready to merge when each of its keys has ten current passes, its conditional and no-trigger films are recorded at all three speeds, and the full check of earlier keys still passes. In your results page record the families and keys finished, failures found and fixed, anything open, the new files, the shared files touched and the recordings used.

The lead merges the shared lists against the checkpoint, copies new files, films and logs, appends the listening logs, rebuilds the mixes and repeats the complete check. A cast counts as ready in the main workspace only after that. Player approval, live play and Android performance stay separate.

## Merging Three

Three reported all 237 ready on 23 December, 830 of 830 in its own workspace. This is its report and has not been repeated here. Its notes are in `docs/SPELLCRAFT-THREE.md` of that workspace, under "For the lead". A read-only comparison on 23 December found:

- 102 new scripts and 11 new shaders, with no name taken twice.
- Six shared scripts differ and need a merge by hand: `BodyViews.cs`, `BookScores.cs` (generate it again), `SculptTour.cs`, `SculptedCathedral.cs`, `SculptedScores.cs` and `Valley.cs`. The lead's `cast-checks.psv`, `cast-intent.psv`, `register.py`, `study_bodies.py`, `verify_cast.py` and the visuals README differ too.
- Call `ThreeWorks();` and `ThreeEdging();` in the constructor, the second after `InstallMatter()`. Add `ThreeRoads();` to `PlanRoads()` and leave out `SculptedThreeStandin.cs`.
- Three's films stopped twice with `Handle is not initialized` while `WeaponGlow.cs` loaded its shader. No log of the lead's films from 23 December has that error. Look for it again after the merge.
