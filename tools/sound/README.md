# Building the local effects pack

For normal play, [install the released cinematics and sound](../../INSTALL-AGENT.md#cinematics-and-sound). The steps below are for producing new mixes from the original recordings.

The mixer works offline. Keep the generated media, private source records and rendered packs under `_work`. A normal client without this optional pack can use its existing sounds. The game makes no ElevenLabs requests.

## Inputs

- [casts.txt](casts.txt) maps each new prompt to the same key as the spell animation. The final columns specify the windup, the impact accent and the visible subject. Seconds are the requested source duration.
- [foley.txt](foley.txt) supplies reusable materials and event sounds. [picks.txt](picks.txt) can pin a preferred take in place of automatic attack and decay scoring.
- [ritual.py](ritual.py) uses the four numbered foley variations, cast takes and two local portal recordings (`ritual-undertow-1.wav` and `ritual-rift-1.wav`). It renders eight stereo cues. The shared 1.2 s unroll and 3 s spiral are followed immediately by the reveal or a 1.4 s golden surge. These are animation intervals. Allow the resonance at the end of each recording to overlap the next trigger and keep the trigger times aligned with `RitualTiming`. The star impacts play independently of the reveal. Older source sets without the two portal recordings use the mono recipes in [render.py](render.py).
- Run `python tools/sound/growth.py` with the local ritual and foley inputs before `tools/prepare-media.py` to include nine optional stereo mixes for character growth. The five awakening tracks transform at 4.04 s. The two promotions seat the new star at 2.49 s and 3.25 s. The two training cues strike at 1.04 s. Keep these aligned with `GrowthTiming` and review with music enabled. The normal game falls back to a short effect when a mix is missing.
- [arrangements.txt](arrangements.txt) identifies the recording and articulation for a cast whose dedicated take is still pending. Once the dedicated recording is present it takes priority. Listen again to casts sharing the same material after a change.
- The five approved mixes keep their [layer prompts](../vineyard/prompts.json) and [stereo edits](../vineyard/mix.py).
- Put the local 16-bit stereo 48 kHz PCM takes in `_work/vineyard-sfx/raw`, named by asset and variation, starting at `c001-1.wav` or `steel-1.wav`. Each set starts at 1 and can have up to four variations.

## Live battle sound

Use the [listening plan](BATTLE-REVIEW.md) and [verification record](../../docs/VERIFICATION.md#live-battle-sound), including the [revised stage-clear theme](../../docs/VERIFICATION.md#stage-clear-theme). The first battle kettle recording selects the stereo mixer in [battle.py](battle.py). A missing victory theme then stops the render. Keep two recordings per [battle stem](battle.txt) as `battle-<stem>-1.wav` and `battle-<stem>-2.wav` in the raw folder. Keep the four-second Sound recording at `_work/vineyard-sfx/clear/victory/music-4s-86d6e62e00d5.wav`. The mixer also needs the four existing Vineyard takes per material. [retained.txt](retained.txt) maps 128 previously recorded dry subjects back to the exact same actions. A dedicated numbered cast file takes precedence. The retained table contains no provider IDs or media. The older source set still builds the original mono arrangements.

Use `python tools/sound/render.py --dedicated` to require every subject. Keep a private copy of the last good pack and pass its folder with `python tools/sound/check.py --baseline _work/vineyard-sfx/before-battle-pass --install` to compare all five pilot mixes. Check the installed ranges and normal and cinematic timings with `--tour sound`. The stereo bank retains the earlier unsuffixed 1× hit keys. Each other speed has a shorter release. The five pilot mixes keep their numbered 1× hits and 640 ms of overlap at normal speed.

Use `--tour combat --route opening --speed 1 --music on --cuts off` for the score mix. Compare `--clear repeat`, `--clear skip`, `--music off` and `--sound off` on disposable progress. Ordinary play uses the saved Music and Effects preferences. Do not count a successful timing test as a listening review.

## Regional dialogue

Follow the [cast and recording sheet](../../docs/CAST.md#regional-dialogue). Store one take per line in `_work/vineyard-sfx/raw/road-{region}-{line}.wav` as 48 kHz stereo PCM16. Regions run from 1 to 20 and lines from 0 to 6. The eighth take is the existing `muster-road{region}.wav` ending. Match the caption whenever you change a take and check the performance before approving it. Keep raw recordings, provider receipts and private links out of Git. Reviewed final mixes are distributed through release assets.

Run `python tools/sound/roads.py` after mixing the prologue, then rebuild the media manifest through the normal media preparation step. The dialogue mixer preserves pauses and matches the active level of the existing endings. The seven new clips per region are 24 kHz mono PCM16. The endings, signal, whistle and foley remain stereo. The game reads the length and mouth movement from each file at scene entry. No additional timing file is required.

## Rebuild

From the repository root, with Python 3.11+ and NumPy installed, run the following commands after preparing the ordinary local game media.

```powershell
python tools/cast_catalogue.py
python tools/sound/render.py
python tools/sound/check.py --install
./tools/export-windows.ps1 -SoundPass
```

Use `render.py --check` for catalogue coverage alone and `check.py` without the install flag to inspect a render before installation. The checker verifies PCM ranges, signal levels, unique impacts and the cast mapping. It does not measure perceived similarity or animation sync. The install step updates the three local media files and their manifest entries. Avoid installing while the game has them open.

The renderer records source choices in `_work/vineyard-sfx/pack/selected.json`. For a later generation pass, use only entries still listed in `pending.json`. Each entry contains the asset ID, cast key, subject, requested duration and prompt. Retain the previous mixes for comparison. Run `render.py --dedicated` when all dedicated recordings have arrived.

## Spellcraft sound pass

Pair each completed [visual study](../roster-map/design/visuals/README.md) with its audio. The user has authorized ElevenLabs sound effects. Check the connected ElevenLabs MCP tools first. A missing environment key does not determine MCP availability. Use the game asset guide and account usage, then estimate the SFX v3 nodes before generation. Keep each exact prompt and requested duration in the [cue sheet](spellcraft.psv) or [supporting layer sheet](spellcraft-layers.psv). Inspect the active sessions before submitting another request. When the queue is full, check each node for existing generations and use the available takes. Keep signed links, receipts, downloaded originals and WAVs private. No in-game network access is needed.

Use the established private input format above with filenames `sc-<id>-<take>.wav`. Take numbering is local. Keep the take order with the original prompts. Preserve the earlier masters. A c### take can serve as the dedicated recording only for its original key in [casts.txt](casts.txt). Recheck it against the new action, edit the timing and listen to all three speeds. Use the exact tour key including `retained:` for retained actions in Listen1–3. [The mixer](spellcraft.py) uses the selected takes, per-action offsets and existing foley layers. Listen to the dry take and then check the timed mix. The output goes in `_work/packs/spellcraft-audio`. The gallery plays a separate muxed copy only when its recorded silent master hash still matches. Recheck timing and rebuild edited clips. Use the same Godot and FFmpeg paths as the [reel guide](../roster-map/design/visuals/README.md#build-and-inspect).

```powershell
python tools/sound/spellcraft.py $out $ff
python tools/sound/check_spellcraft.py $out $ff
python tools/sound/plan_spellcraft.py $out
python tools/roster-map/design/visuals/gallery.py $out --compare --reel
& $g --path $script:GodotProject -- --tour sculpt --key book:Balmar --speed 1
& $g --path $script:GodotProject -- --tour sculpt --key book:Lucienne --interrupt yes
```

For review use 1×, 2× and 3×, or `--silent yes` to watch the visual alone. The study mix takes precedence over local spell kit audio for those previews. A normal game continues to use the live bank. See [the run record](../../docs/VERIFICATION.md#spellcraft-audio-review).

 Run `python tools/sound/plan_spellcraft.py $out` after the timing tour. This reads local metadata only. It writes Sound-Pass.csv and Sound-Events.csv beside the review. The inventory is disposable. Store listening decisions separately by exact cast_key and the approved revision of its visual.

1. Filter for **Needs unique cue** across proposed, retained, current-only and boss actions. A loan with different articulation still needs an individual focus recording. Keep any successful supporting layers and native accents. Check whether a parked key is still played by a live kit before budgeting a recording for it. Preserve every take when a cast moves onto the shelf.
2. Watch the action with its actual recipient at normal speed. Verify the cue sheet against both forms. Name the visible source, material, direction, energy, trigger, number of contacts and release. The timing tour reports the presentation's nominal first contact and action length. Inspect the frames for actual early, late and conditional beats. Mark windup, each contact, tail, interruption and passive variants separately.
3. Write a prompt and requested length per missing performance only after that review. Record the onset and distance, tonal character, texture, acceleration, impact weight and decay. Avoid an identical lead or a loud continuous bed across cousins. Keep speech and music out of the effects. Use ElevenLabs for the individual effects as the visual work clears review. Retain source IDs and generated media privately.
4. Listen to the **Review fit** group as well. File presence and bank keys do not establish timing, quality or uniqueness. Reuse an existing recording only if it describes the final visual. Match sibling loudness in context with music, falls, simultaneous allies, counterattacks and wave movement. A successful channel and a cancellation must produce different endings.
5. Audit the event sheet separately for status triggers, travel, menus, rewards, summoning and growth. Add any game events with no bank entry during the screen walkthrough. Preserve approved mixes where the action still matches. Run the existing pack checks plus new-book coverage checks after the new keys are wired. Recheck 1×, 2× and 3×, volume settings, speakers, headphones and Android.

### Alternate performances

Keep a dedicated cast recording on its original action. For a previously unused take from a Spellcraft session, listen alongside its siblings before assigning it. Enter the actual raw stem in `ARCHIVE` in [the mixer](spellcraft.py) and use the original prompt in the recipe. Keep the raw file in place. Run `python tools/sound/test_spellcraft.py` to check that the chosen take is free in both the main and detail tracks. The mixer records resolved source names under `focus` for these assignments. Worldsplitter keeps its own four Vineyard axe recordings. Hearing a different performance of the same prompt still requires checking the final picture and mix.

## Review

Open `builds/phase1/Summoners-Legend.exe` in place for ordinary play. For automated coverage use `./tools/verify-war.ps1 -Tours sound` with the installed pack. For a specific comparison append `-- --tour sculpt --playlist "kind:95,kind:40:1:Volley" --speed 1` to the executable command. The playlist uses exact animation keys in the supplied order. Compare individual casts with normal fights at 1×, 2× and 3×. Check that a loud hit still leaves room for falls, passive triggers and the next action.
