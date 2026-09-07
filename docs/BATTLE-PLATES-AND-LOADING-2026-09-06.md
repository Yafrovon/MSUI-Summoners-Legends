# Battle plates and home preview correction — 2026-09-06

## Changes

- Battle plates project a cached upright model envelope instead of rotating their anchor with the fighter. The overlay samples once per update, after the camera's normal process, and draws that snapshot.
- Removed the per-frame whole-viewport collision search and leader lines. A deterministic local search selects the nearest free position above the fighter; display easing is kept separate from collision inputs to avoid feedback oscillation. Formation order remains stable. In formations too dense for this bounded search, ownership takes priority over moving a plate elsewhere on screen.
- Status icons are 20 logical pixels, arranged in up to two rows of five with turn counts and an overflow count. HP uses green for both sides, a bevel/highlight, and a thin blue attack bar; element level badges and target-affinity arrows remain.
- Gear previews always place the selected character at the current home's terrain location. Old battle coordinates are no longer interpreted in a different region origin.
- Returning to a different home region first submits an opaque cover, loads the region, waits for physics registration, places the preview, and renders settling frames before revealing it. This protects the transition; region import itself remains synchronous.
- Adapted ARPG's decoded-texture reuse: SHA-256 + mipmap-policy keys, LRU eviction, 64 MiB Android / 192 MiB desktop ownership budgets, and CPU-side byte accounting. Oversized textures bypass retention; eviction does not destroy resources held by live materials.

## ARPG inspection

Reviewed `C:/Users/nico/Desktop/SuperUI-ARPG/docs/MSUICLIENT-LOADING-AUDIT.md` and its `AssetCache`, `PackGltfCache`, and world-loading implementation. Applied texture reuse and readiness-before-reveal here. War uses bounded region scenes, so the ARPG continent streamer, worker adoption queues, CPU collision reader, and actor-streaming system were not copied wholesale. No claim is made that synchronous cold loads or all driver hitches have been eliminated.

## References

Retrieved from the [official Com2uS battle guide](https://summonerswar.com/en/skyarena/game), September 6, 2026:

- [Battle screenshot](https://event-fn.qpyou.cn/event/brand/smon_v2/home/game/scene/scene_1_1.jpg): HP/attack-bar proportions, green HP on both teams, circular attribute/level badge. Archived under `_work/references/summoners-war-20260906/battle.jpg`.
- [Official clip](https://event-fn.qpyou.cn/event/brand/smon_v2/home/game/game_vdo.mp4): archived as `gameplay.mp4`, with a timed frame sheet. Inspection shows cinematic battle footage without usable HUD timing; it does not prove nameplate motion parity.
- [Gameplay walkthrough video reference](https://www.youtube.com/watch?v=pbDD8bLrE7U) was located, but could not be played by the browser tools. The official `intro_vdo_1.mp4` endpoint returned AccessDenied.

The visual treatment follows the retrieved reference. Exact frame-for-frame / pixel-for-pixel Summoners War parity is not established.

## Verification

Evidence directory: `_work/live-qa/nameplate-20260906`. Only its copied `session.qa.json` was used. Normal player profiles were untouched.

- Debug and Release builds: zero warnings/errors.
- Core regression suite: 237 passed, zero failed. TRX: `test-results/nameplate-core.trx`.
- Real Northshire encounter: victory, 34 turns, three waves, 120 gold settled in the isolated fixture. Exercised 1x, 2x, and 3x playback. `completed-fight-result.json`.
- Clicked Collection from that victory screen: correct home region, terrain support present, zero ground error. `post-victory-gear-result.json`, `0016.png`.
- Warm samples at 1280×720: 1x average 16.66 ms / p95 16.96 ms, 2x average 16.66 ms / p95 16.99 ms, 3x average 16.67 ms / p95 16.99 ms. These are bounded PC observations, not a phone or endurance benchmark.
- Repeated battle-region → gear return reused textures without new decodes in the isolated return check (42 hits, 60 misses before further gameplay). Actual post-victory totals: 101 hits / 99 misses, about 27.2 MiB retained.
- Crowded ten-unit fixture samples 120 idle frames and checks movement, overlaps and viewport containment. Final result is recorded in `status-audit.json` and `acceptance-status-result.json`.

An intermediate audit caught a collision/easing feedback oscillation; it was corrected before final acceptance. Two earlier UI-driver clicks referenced buttons replaced by normal combat UI refreshes; the real fight used observed pointer coordinates afterward. These driver failures are retained in intermediate logs and are not counted as game errors.

### Final acceptance rerun

The final layout passed the ten-unit stress fixture with zero idle movement, no overlapping rectangles, and all rectangles inside the viewport (`0019.png`, `acceptance-status-result.json`). Its 180-frame warm sample averaged 16.62 ms, p95 16.95 ms, worst 17.47 ms.

The final build then completed another real campaign fight through observed UI controls, including 1x/2x/3x playback, and returned via Collection to the grounded home preview. See `final-fight-result.json`, `final-gear-result.json`, and normal-battle capture `0022.png`. The final runtime error log (`release-qa-errors.log`) is empty. The isolated game was asked to quit after this check.

Cold return imports can still stall a frame behind the opaque cover (the final return sample includes a 1.15-second load frame). The readiness cover fixes premature reveal; texture reuse does not make synchronous region import asynchronous. Artifact hashes are in `artifacts.json`.

The subsequent buff consistency correction is documented in [BUFF-CONSISTENCY-2026-09-06](BUFF-CONSISTENCY-2026-09-06.md). The latest Debug/Release assembly hashes are under _work/live-qa/buffs-20260906/artifacts.json.
