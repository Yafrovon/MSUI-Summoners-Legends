# Spellcraft handoff after Marsh Crocolisk

> **Update, 24 December.** All 1,309 previews are built, but none is ready now. Their [colours are repaired](SPELL-COLOUR.md#stages-2-and-3-the-repair) and their older films and checks are out of date. Nico does not want them all filmed again. Read that page first. Live battle, landing sounds and Android measurement come after it. The counts and queue below are from 22 December.

> **Update, 22 December.** Production resumed and the remaining 716 previews are split across three workspaces. Follow [the team rules](SPELLCRAFT-TEAM.md) where they differ from this page. The parked Dryad patch is applied. Do not apply it again. [Grove Dryad](VERIFICATION.md#grove-dryad), [Dwarf Rifleman](VERIFICATION.md#dwarf-rifleman), [Scarlet Champion](VERIFICATION.md#scarlet-champion), [Scarlet Commander](VERIFICATION.md#scarlet-commander), [Scarlet Inquisitor](VERIFICATION.md#scarlet-inquisitor), [Plague Walker](VERIFICATION.md#plague-walker), [Plainstrider](VERIFICATION.md#plainstrider), [Risen Watchman](VERIFICATION.md#risen-watchman), [Riverpaw Gnoll](VERIFICATION.md#riverpaw-gnoll), [Bone Guard](VERIFICATION.md#bone-guard), [Jungle Stalker](VERIFICATION.md#jungle-stalker), [Orc Raider](VERIFICATION.md#orc-raider), [Quillboar Scout](VERIFICATION.md#quillboar-scout), [Dreadlord](VERIFICATION.md#dreadlord), [Felhound Keeper](VERIFICATION.md#felhound-keeper), [Human Wizard](VERIFICATION.md#human-wizard), [Ogre Brute](VERIFICATION.md#ogre-brute), [Brine Hydra](VERIFICATION.md#brine-hydra), [Grave Ghoul](VERIFICATION.md#grave-ghoul), [Highland Wyvern](VERIFICATION.md#highland-wyvern), [Jungle Silverback](VERIFICATION.md#jungle-silverback), [Lost Banshee](VERIFICATION.md#lost-banshee), [Timbermaw](VERIFICATION.md#timbermaw), [Treant](VERIFICATION.md#treant), [Cliff Giant](VERIFICATION.md#cliff-giant), [Clockwork Walker](VERIFICATION.md#clockwork-walker), [Cloud Serpent](VERIFICATION.md#cloud-serpent) and [Forest Grell](VERIFICATION.md#forest-grell) are finished on the ten checks, for 836 ready keys. Their sound was [measured, not heard](VERIFICATION.md#sound-judged-by-measurement). The totals below describe the earlier checkpoint. The lead's 243 previews are built. **The 128 that looked like plain props have [new material and a ground of their own](VERIFICATION.md#magical-material-and-ground-for-the-leads-128).** The other 115 have been [through the same pass](VERIFICATION.md#movement-ground-and-material-for-the-leads-share), and 107 casters now leave their place to attack. The [earlier 593 have been reviewed](VERIFICATION.md#ground-material-edges-and-movement-for-the-earlier-593) for ground, material, soft edges and movement: 561 changed and 410 of their 413 attacks now move. Next in line are the previews of the other two workspaces and bringing the new work into live battle. See [lessons from the lead's share](#lessons-from-the-leads-share). Copies made before 22 December need [trimmed study bodies](VERIFICATION.md#study-bodies-wear-one-outfit) before filming a humanoid family.

**22 December 2026 · Phase 6 · U7b–d and W6 · Windows preview workspace**

Resume in the original preview workspace. Keep this exact working tree, including untracked files, recordings, generated packs and evidence. A clean checkout alone cannot reproduce this checkpoint. Do not reset, clean, stage media, publish or run capture cleanup. The user asked to pause here. Resume production when asked. Work solo. The prior subagent exception was for a read-only cleanup inventory.

## What to read first

1. [Agent rules](../AGENTS.md), [ongoing checklist](../ONGOING_SPEC.md), [product rules](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells), [verification and retention](VERIFICATION.md), [family roles](FAMILY-ROLES.md) and [the spell procedure](../tools/roster-map/design/visuals/README.md#before-showing-a-spell). Check the ongoing list again at handoff.
2. [Ten criteria](../tools/roster-map/design/visuals/criteria.psv), [intent](../tools/roster-map/design/visuals/cast-intent.psv), [revision observations](../tools/roster-map/design/visuals/cast-checks.psv) and [sound plan](../tools/sound/README.md#spellcraft-sound-pass). Use the actual member, element, slot, target, base and awakened rules in the review database. A shared key can serve several members.
3. On resumption the goal is to finish every outstanding preview individually including dedicated audio. Give the user occasional 3–4 second clips with sound **after** verification. Keep music, campaign, summoning and live installation separate.

## Verified checkpoint

The original 1,069 outstanding started at 240 ready. Another 353 cleared internal review. **593 ready and 716 blocked** out of 1,309 preview keys cover 2,280 placements, 750 members and 150 families. There are 327 ready proposed studies and 266 ready retained casts. Ready means ten current passes in a staged preview. Player approval, real combat and AI, all outfits and forms, Android performance and the five provisional family bodies remain open.

* [Local gallery](../outputs/roster-map/Spellcraft.html#ready) and [ordered queue](../outputs/roster-map/Spellcraft-remaining.csv) live beside Spellcraft.sqlite. Of 716 remaining, 541 are proposed and 175 retained. There are 86 families with work left, seven partially complete. Nine keys have written plans and zero checks passed. The other 707 need intent. The database has 5,930 passes, 90 unchecked tests and 7,070 unplanned tests. Preserve 1,760 shelf entries and all failed revisions.
* [Marsh Crocolisk](VERIFICATION.md#marsh-crocolisk) films 216–223 plus previously verified 224 finished the family. Compare [film 217](../outputs/roster-map/Spellcraft-frames/cast-0217-sound.mp4) to FirstMarsh, SecondMarsh and ThirdMarsh in the kept evidence folder. [Centaur Skirmisher](VERIFICATION.md#centaur-skirmisher) covers 373–381.
* After parking Dryad, the build had zero warnings or errors. All 593 keys passed the revision check, 13 verification tests and six sound tests passed. 3,324 speed mixes and 594 decoded sound movies including an interruption passed with minimum waveform correlation 0.9522. Chrome at 1,350 and 375 CSS pixels passed count, search, sound playback, half speed, exit filter and shelf checks. See [verification](VERIFICATION.md#verification-before-player-review) and [audio](VERIFICATION.md#spellcraft-audio-review).
* Keep [motion and contrast candidates](VERIFICATION.md#spellcraft-visual-review) open for human comparison. Nearest motion flagged 100 casts across 57 pairs, including 15 natural five-star signatures. Compare at battle scale. A score cannot decide artistic quality.

## Start here in PowerShell

Run from the repository root. Restore these variables in each new shell. Stop on nonzero native exit except for expected unchecked casts.

```powershell
$env:DOTNET_CLI_TELEMETRY_OPTOUT="1"
$env:DOTNET_NOLOGO="1"
$ErrorActionPreference="Stop"
. ./tools/common.ps1
Use-WorkspaceGodotUserDirectory
$g = Resolve-GodotConsole
$d = (Resolve-Path _work/review/kept/Spellcraft).Path
$ff = (Get-ChildItem _work/film-deps/imageio_ffmpeg/binaries -Filter *.exe | Select-Object -First 1).FullName
$out = (Resolve-Path outputs/roster-map).Path
$v = 'tools/roster-map/design/visuals'

function Assert-SpellcraftExit { if ($LASTEXITCODE -ne 0) { throw "Failed with $LASTEXITCODE" } }
git status --short
git apply --check "$out/Dryad-preview-draft.patch"
Assert-SpellcraftExit
python "$out/remaining.py"
Assert-SpellcraftExit
Import-Csv "$out/Spellcraft-remaining.csv" | Group-Object family | Sort-Object Name
Import-Csv "$out/Spellcraft.csv" | Where-Object family -eq 'Grove Dryad' |
    Format-List member,element,slot,title,proposed_key,tour_key,target,base,awakened
```

The local remaining.py reads the gallery database and Sound-Pass.csv and writes only Spellcraft-remaining.csv. If missing, select distinct keys from cast_check with readiness Blocked. Join review.proposed_key and motion_review.cast_key for family and film ID and Sound-Pass.csv by cast_key within Retained and Proposed. Group by key. Use **cast_key** in plans, observations and verification, **tour_key** in Godot, **film** for reel ranges. Recheck indexes after any playlist change.

## Next family · Grove Dryad

Only body inspection and intent are active. [GroveArms.cs](../godot/scripts/GroveArms.cs) is called from [BodyViews.cs](../godot/scripts/BodyViews.cs). See `$d/Views30.log` and `$d/poses-30.jpg`. Displays 876, 2722 and 11714 were checked in ten poses each. The first lacked a weapon and the others had small packaged weapons. Check the amber wand in actual motion and on restored idle. The old silent gallery masters are placeholders.

The local [draft patch](../outputs/roster-map/Dryad-preview-draft.patch) contains **unfinished** routing, fixtures, dependency checks and nine sound recipes using selected recordings. It passed git apply --check against this workspace. No new spell motion implementations, mixes, films or approvals. Inspect it first. Create `godot/scripts/SculptedPollen.cs` as partial Valley with `public sealed record PollenCase(string State, bool Improved, int Patient, int Enemy)`, nullable PollenStudy field of that type and the nine float methods below taking Casting c. When implementing these, recheck and then use `git apply "$out/Dryad-preview-draft.patch"` once. If the tree has changed reconcile its six files manually. Leave it parked while inspecting the checkpoint.

| Film | Key | Method | Required behavior |
| --- | --- | --- | --- |
| 390 | kind:30:0 | LampWing | Spark hits once. Resist removes only the two-turn slow. |
| 391 | rule:Mend | PondRose | Heal three, two turns of regeneration and immunity. Improved clears one per ally first. |
| 392 | kind:30:1:Prolong | PineBud | Heal 20% or improved 25%. Extend existing buffs by one. |
| 393 | kind:30:1:Purify | LeafCup | Cleanse fully before party healing. No grime on clean allies. |
| 394 | book:Calanthe | ResinWick | One injured friend, full cleanse then 45% S heal. |
| 395 | book:Nymira | TipRain | Party 20% S heal then two turns of regeneration. |
| 396 | book:Thessa | BudStep | Cleanse one per ally then 25% S party heal. Only cleansed allies get five cells. Improved lowest loses a second debuff. Swap lowest and check the sound omission. |
| 397 | book:Liora | BackBloom | Same fallen body rises at 35% HP with two turns of regeneration. |
| 398 | book:Bryony | BudLock | Strictly below 40% gives 22% S shield and one turn immunity. Swap patient. At threshold nothing moves or sounds. |

Use the full plans at the end of cast-intent.psv. Validate draft fixtures, variant layers and actual source dependencies in verify_cast.py. Keep the Grove Dryad caption guard because Night Elf Druid also uses kind 30. Track the Amber child of the equipped wand at Attachment_1. Old F30HcFirefly makes its own twig. Avoid two wands. Inspect SculptedHandCasts06, SculptedSecondsB, SculptedSupport1 and SculptedMoves10 before adapting 390–393. Keep superseded forms on the shelf. Expected contacts after onset are 0.72 s, 1.05 s for 391–393 and 1.60 s for 394–398. At 1× the film begins casting at 0.35 s. Verify against Timing.log.

After Dryad the suggested queue resumes in film order with Dwarf Rifleman 22–29. Filter by the family column. Keep shared moves together and avoid recapturing unrelated films across gaps.

## Production and verification loop

1. **Plan before building.** Specify Intent, Entrance, Formation, Travel, Impact, Exit, Recovery, Identity, Sound and Speed for each key. Inspect the actor with the [body camera](../tools/roster-map/design/visuals/README.md#inspect-the-actor-before-staging). Compare a named neighbor. Mix physical objects, pure spells and magical objects. Use fitting local 1.12 accents sparingly. Preserve spellbooks. Give rare signatures proportionate scale, depth and weight.
2. **Follow matter and weapons.** Compare Gallows Step (book:Urel) and revised Last Appeal (book:Neth). Open the source before a solid emerges. Show the path and every contact, then consume the last solid while its receiving surface or magic still exists. Reject pops, free fades, shrinking props and camera-hidden exits. Check double bodies, interrupt, recast and idle. See [Earth Warden](VERIFICATION.md#earth-warden-body) and [weapon review](VERIFICATION.md#equipped-weapon-review). The Bandit lost his sword because preview setup cleared the hand. Preserve the socket exchange in SculptedHighwaymen, SculptedArmory and SculptedWardenGrip. Other studies still use FreeQuarryHand. See GripProbe1.log and Lance1–3.log.
3. **Build and film.** Preserve earlier evidence under a named kept folder before recapture. Register source and branch dependencies in verify_cast.py. Register regeneration replaces the local database and derived review tables. Do this only for changed registration. Compile BookScores, rebuild, check playlist order and refresh timing. Recreate motion and gallery data. A changed playlist requires aligned recapture per [build and inspect](../tools/roster-map/design/visuals/README.md#build-and-inspect). Below assumes unchanged order, new Dryad registration and complete source. Range ends are exclusive.

```powershell
python $v/register.py $out
Assert-SpellcraftExit
python $v/compile_scores.py $out
Assert-SpellcraftExit
dotnet build godot --no-restore --disable-build-servers -p:UseSharedCompilation=false -v:q
Assert-SpellcraftExit
& $g --headless --path $script:GodotProject --fixed-fps 5 --log-file "$d/Timing.log" -- --tour sculpt --books all --evidence $d
Assert-SpellcraftExit
foreach ($s in 1,2,3) {
    python $v/reel.py $out $g $ff --start 390 --end 399 --speed $s
    Assert-SpellcraftExit
}
python $v/motion_review.py $out $ff --incremental
Assert-SpellcraftExit
```

4. **Sound before signoff.** Match the source to first motion, material, travel, each hit, conditional payoff and release. No borrowed placeholder or duplicate foreground performance can pass. The user authorized ElevenLabs sound effects. Use the installed sound-effects skill and MCP. Last daily_generation_limit_reached was 22 December at 08:33:50 local after 22 Hive Sentinel takes. Recheck availability when needed. This did not establish that credits were exhausted. Audition unused takes under `_work/vineyard-sfx/raw` against ARCHIVE, CUTS, DETAIL, spellcraft.psv and casts.txt. Respect original c-number key assignments. Keep credentials private. If no suitable take exists leave the check open.

   The full sound queue is 1,580 actions. Of 716 pending previews, 686 need unique cues and 30 have a source to assess. Outside previews are 263 current-only and eight boss actions. Track noncombat events separately in Sound-Events.csv. The full mixer rewrites all listed mixes and sound movies. Preserve `_work/packs/spellcraft-audio`, originals and existing sound movies first. Run only when all inputs are available. Recheck every changed revision.

```powershell
python tools/sound/spellcraft.py $out $ff
Assert-SpellcraftExit
python tools/sound/plan_spellcraft.py $out
Assert-SpellcraftExit
$cases = 'resist 390 391','awakened 391 393','off 392 395','off 396 397',
         'awakened 396 397','single 396 397','single 398 399','off 398 399'
foreach ($case in $cases) {
    $mode,$lo,$hi = $case.Split(' ')
    foreach ($s in 1,2,3) {
        python $v/reel.py $out $g $ff --start $lo --end $hi --variant $mode --speed $s
        Assert-SpellcraftExit
    }
}
python tools/sound/check_spellcraft.py $out $ff
Assert-SpellcraftExit
python $v/gallery.py $out --compare --reel
Assert-SpellcraftExit
```

5. **Watch and listen.** Review `$out/Spellcraft-frames/cast-NNNN-sound.mp4`, the silent master, `$d/reel-2x`, `$d/reel-3x`, `$d/branches/<variant>/<speed>x`, matching WAVs and logs. Synchronize each accelerated film with its own speed mix. Inspect muted, grayscale, half speed and frames before and after each contact. Check recipients, conditional omissions, camera, sound onset, punch and decay. Isolate no-trigger films at all speeds. A missed bonus keeps the underlying hit. Suppressed passives have no reaction, shake or sound. Also check the headless playlist. Logs cannot substitute for listening.

```powershell
$batch = @(Import-Csv "$out/Spellcraft-remaining.csv" | Where-Object family -eq 'Grove Dryad')
$tours = @($batch.tour_key)
$keys = @($batch.cast_key)
foreach ($s in 1,2,3) {
    & $g --headless --path $script:GodotProject --fixed-fps 5 --log-file "$d/DryadListen$s.log" -- --tour sculpt --books all --evidence $d --speed $s --from 0 --count $tours.Count --playlist ($tours -join ',')
    Assert-SpellcraftExit
    Select-String -Path "$d/DryadListen$s.log" -Pattern 'SCULPT PASS|ERROR:|instances leaked|STUDY AUDIO'
}
python $v/verify_cast.py $out @keys
```

6. **Record evidence.** The first verification should block unchecked work. Use the current revision printed by verify_cast.py or in cast_check. Append one observation per criterion as `key|revision|part|result|observation` in cast-checks.psv. Record a Fail on the failing revision before repairs. Keep old notes, fix, recapture, listen and check all ten again. Never bulk-mark passes, reuse stale hashes or relax a criterion. Shared changes can reopen prior keys. If the queue was refreshed during a batch, select original keys from plans or database.
7. **Gate and report.** Run the commands below. Split long argument lists if needed. Require a zero exit and ten current passes per key before showing a clip. Check gallery #ready at 1,350 and 375 px, search Last Appeal, play with sound, test half speed, incomplete Exit and shelf. Refresh [verification](VERIFICATION.md) and [ongoing checklist](../ONGOING_SPEC.md) with evidence, totals and open issues. Separate staged readiness, player acceptance, live installation and measured device performance.

```powershell
python $v/verify_cast.py $out @keys
Assert-SpellcraftExit
$all = @(Get-Content tools/sound/spellcraft.psv | Where-Object { $_ -and !$_.StartsWith('#') } |
    ForEach-Object { $_.Split('|')[1] })
python $v/verify_cast.py $out @all
Assert-SpellcraftExit
python $v/test_verify_cast.py
Assert-SpellcraftExit
python tools/sound/test_spellcraft.py
Assert-SpellcraftExit
python "$out/remaining.py"
Assert-SpellcraftExit
git diff --check -- godot/scripts/Valley.cs godot/scripts/SculptTour.cs docs/PRODUCT-SPEC.md ONGOING_SPEC.md docs/VERIFICATION.md
Assert-SpellcraftExit
```

## Lessons from the lead's share

- Read [quality rule 58](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells) before planning. Write what is magical in the material, what builds it and what consumes it. Compare a held still with an approved cast.
- Reread rule 1 before marking Entrance or Exit. Look at the turf just before the body shows and just after it is gone. All 243 of the lead's casts were first passed without a ground.
- Check the owner in `Sound-split.csv` before choosing a recording. A list of unused files does not show who owns them.
- Check that a filename is free before writing it. `SculptedKennel.cs` was overwritten once and restored byte for byte from `_work/spellcraft-base`.
- Run `verify_cast.py` before `record.py`. Correct a plan row before recording, never after.
- After `register.py`, run verification once, then the motion review, then the mixes.
- Use `OnBody` for a foe that is pushed, and `s.Foe` in passives. Film passives one at a time. A passive that does not trigger shows and plays nothing.
- An actor that runs to a foe needs `CastMode.Close` in slot three, and must run home before the cast ends. A late second blow needs a longer `leave`. A killed foe stays down.
- Basic attacks are enlarged 1.45 times unless `Rig` opts out.
- `Discharge()` switches off a weapon glow that other casts share.
- `Join` is a union, so overlapping shapes merge. Leave a margin around a carved mesh's box.
- Mint, ivory and lit surfaces wash out to white on grass.
- Steady hiss does not survive film compression. Choose a recording with a clear body.
- At the merge, change the motion of Ogre Magus Stagger (agent Three). It scores 0.88 against the lead's Headbutt.

## Cleanup remains on hold

Nothing was deleted. Report candidates to the user before any deletion. The inventory identified 54 routine screenshots (18.7 MiB) for possible cleanup. The cleanup tool would also flag 2,450 needed frames and 27 cited montages. Preserve the disposable folder's .keep and all 2,618 gallery originals. Matching filenames alone do not establish equivalent audio and video for 15.3 GiB of AVIs. Leave those and 1.9 GiB of rebuildable debug data alone. Keep MPQs, generated packs and review media local. For future publication follow [the install guide](../INSTALL-AGENT.md), keep the original 23 sheets, icon and import settings and run the required repository guard on the staged tree.
