# Eight-area refinement review — 2026-09-05

Seven areas are implemented and locally verified. Pixel visual/touch/performance verification remains blocked by the lock screen and subsequent wireless-debugging disconnection. The first 0.5.0 APK and all 8,564 assets installed and verified; the final APK corrections still need installation.

| Area | Result | Evidence |
| --- | --- | --- |
| 1. Source spell fidelity | Added source ribbons, animated skinned meshes and billboard bones, material opacity/color brightness, UV animation, multi-key particle emission/motion, lifetime ramps and sprite animation. Corrected exact-key sampling and zero-scale billboard rotation. | 78 source spells, 110 effect models, 61 ribbons, 334 emitters, 81 animated meshes. Full 571-action sweep passes; final affected campaign rerun has no runtime errors. |
| 2. Movement/contact/impact | Acceleration/deceleration, bounds-aware contact distance, run clip rate, strike/release alignment, return position/facing, and weapon restoration. Multi-status buffs now cast once instead of once per status log entry. | 571 actions at 3x; 39 family/boss cases at 1x; real three-wave campaign victory. |
| 3. Pixel testing | Update transferred, save backed up, debug QA isolated from normal play. Final visual, touch, sustained frame-rate and intensity checks remain unverified. | Initial 0.5.0 install succeeded; 8,564 asset hashes verified. Device remained locked, then disappeared from ADB. |
| 4. Weapons/styles/appearance | Exercised every armed family, its legal main-hand classes, available offhands and action styles, rotating three battle cameras and default/extreme legal appearances. | 283/283 cases pass with attached weapons and restoration after casting. This is a representative appearance matrix, not every cosmetic combination or camera angle. |
| 5. Missing source attack clips | Small creatures use anticipation, forward body strike and recovery when their rig lacks an attack clip. | All 18 fallback actions visibly move their rigs; minimum measured displacement 0.334 world units. |
| 6. Repeated summoning | Pieces repeat directly; fusion repeats through fresh ingredient selection. Result panels show cost, remaining currency and disabled reasons. Existing pool, exclusive and divination repeat flows use the shared readiness checks. | Two consecutive pieces and two consecutive fusions through actual UI; zero pieces and exhausted ingredients correctly disable repeat. |
| 7. Summon and battlefield UI | Wider default reveal framing; rounded level circles; no creature names; compact source status icons, turn counts, overflow count and collision-aware placement. | 140/140 summon framings; ten-unit stress scene with no overlapping label groups; screenshots reviewed. |
| 8. Pacing and early balance | Replaced fixed 0.95-second action estimates with measured skill timing, real event grouping, multi-hit timing, movement fallback and 1x/3x delays. Re-ran progression with equipped starters and earned gear. | All three fresh-profile seeds clear through Duskwood without injected resources. Measured campaign: 17.36s at 3x; estimate including result allowance: 16.18s (7.3% difference). No combat stat/economy retune was justified by this early-progression check. |

## Validation and practical limits

257 automated tests pass (204 core, 31 pack builder, 22 formats); Debug/Release and Android builds pass. Full content validation passes. The source effect adapters deliberately bound particle density, effect lifetime and ribbon history for battle readability and mobile cost; this is not a claim of pixel-identical reproduction of every original client rendering feature. The 571 sweep was followed by targeted 1x, procedural-gesture, crowded-UI and real-campaign checks for later fixes.

The complete effect sweep covers approximately 7.7 minutes of action playback. The final measured real battle sampled about 16.6ms/frame on the desktop. These are desktop observations, not Pixel performance claims. Pacing simulations exclude manual management, exploration and gear/awakening acquisition time; farming-band estimates are optimistic, not promised playtime.

## Phone handoff still required

The player's normal save is backed up at `_work/live-qa/pixel-pre-refinement.json` (six summons, 9,700 gold). No normal save was replaced or cleared. The disconnected phone may still have the debug QA marker `files/live-qa/enable`; that marker selects a separate fixture and must be removed before returning it to normal play. The final APK makes QA activation one-launch-only as an additional safeguard.

Once the Pixel is unlocked and Wireless debugging reconnects, install `builds/android/superui-summoners-legends-debug.apk` with `adb install -r`, stop only this game's QA instance, remove only its `files/live-qa/enable` marker through `run-as`, and launch the normal game. Then verify the actual level badges, touch controls, spell intensity and frame rate. Do not clear app data or replace `files/profiles/main.json`.

Machine-readable details: [REFINEMENT-EVIDENCE.json](REFINEMENT-EVIDENCE.json), [early progression](REFINEMENT-EARLY-PACING.json), [broader pacing](REFINEMENT-PACING.json), [measured timing comparison](REFINEMENT-TIMING-CHECK.json).
