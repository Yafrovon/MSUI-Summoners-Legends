# MSUIClient login port — 2026-09-06

Intent: use MSUIClient's Vanilla login presentation with one local Play button. Preserve the original authored scene, close framing, colors and motion rather than approximating it with generic Godot lighting.

## Completed working orders

- [x] Read MSUIClient's `Engine/GlueScene.cs`, `GameLoop/Scene/GameLoop.Net.cs` and `Engine/UI/WowSkin.cs`; inspect the local Vanilla `UI_MainMenu.m2` and source textures. MSUIClient and server data remain read-only.
- [x] Correct the camera: source diagonal FOV divided by `sqrt(1 + aspect²)`, vertical projection, original eye/target and clipping. At 16:9 the vertical FOV is 42.1625 degrees.
- [x] Port the authored lighting: source ambient with neutral 0.03 floor; per-vertex point illumination; bone-axis directional SH illumination; gamma-space lighting saturation before texture modulation; original warm distance fog. Preserve authored unlit, additive, alpha-key and two-sided material behavior.
- [x] Animate source material color/alpha and UV translations. Export 57 emitter bones and 28 source emitters, with original textures, colors, sizes, lifetimes and emission tracks. Continuous login emitters retain their longer source lifetimes; combat effects retain their existing bounded emission windows.
- [x] Restore the original top-left logo and bottom-center artwork. Remove the large center title. Use one Play button at MSUIClient's offline-button position, including its 1.086 height multiplier.
- [x] Rebuild the source UI pack and Android package; test actual desktop and Pixel UI, animation, Play navigation, runtime logs and player-save integrity.

## Evidence

All 294 tests passed: 237 core, 26 format, 31 importer. This includes installed-client login tests with `WOW_VANILLA_DATA=C:/WoW Vanilla/Data`, a directional bone-axis regression fixture, and malformed-light-table rejection. Debug and Release builds completed with zero warnings/errors.

The final desktop session is `_work/live-qa/login-20260906/control-133529794`: one Play button, successful hub transition and no runtime errors. An extended preceding login capture measured 60 FPS.

Pixel evidence is `_work/live-qa/login-20260906/pixel`: captures `0001.png` and `0002.png` show the animated login, and `0003.png` shows the hub after actual Play input. The sustained login sample measured 60 FPS, 16.64 ms mean / 20.57 ms p95 over 180 frames, with 56 draw calls. 834,503 RGB pixels changed between the login captures. The device runtime audit found no shader errors, unhandled exceptions or fatal errors. QA used the separate `login-pixel-qa` profile and was closed after testing.

The main save retains every prior gear record, summon, stage clear and its original profile identity. A byte comparison detected one newer stage completion and rewards; the main save timestamp is 13:33:48, before the APK installation at 13:35:27. That newer player progress was preserved without restoration or replacement. The normal player launch was restored after isolated QA.

## Delivery

Installed on Pixel 8 as **0.6.1 / version code 7**. All **24,900** transferred files passed device SHA-256 verification.

- APK: `builds/android/superui-summoners-legends-debug.apk`
- APK SHA-256: `db2e0e80c39e53adc3ad616eba421d4ae12e9664e5d6ea9604eb991d5b9fa888`
- UI pack: `sha256:64481c8e9e261ee303df80f4f4f9d22a836b9233ac4cc4049bc2b2bbd8ac3ad1`
- Delivery record: `builds/android/login-20260906/delivery.json`
- Device audit: `builds/android/login-20260906/pixel-qa.json`
- Full asset verification: `builds/android/device-assets-verification.txt`

The camera, material equations and layout are ported from the inspected MSUIClient source. Visual checks were performed in SuperUI-War on desktop and Pixel; MSUIClient itself was not launched for a synchronized pixel-difference comparison. Godot's CPU particles reproduce the source emitter data through the existing game adapter.
