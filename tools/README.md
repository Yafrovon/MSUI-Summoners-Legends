# Summoner's Legend · Game tools

- `python tools/game_media.py` installs the original cinematics and audio. Use `--check` for a read-only verification or `--offline` with the [cached releases](../INSTALL-AGENT.md#cinematics-and-sound).
- `doctor.ps1 -RequireAndroid` checks .NET, Godot, SDK, JDK and ADB.
- `./tools/build-game.ps1 -ClientData 'D:\Games\Vanilla\Data'` builds both the private media and Windows client. See [installation](../INSTALL-AGENT.md) for options and troubleshooting.
- `python tools/extract.py --client-data <Data>` reads MPQs with the Release build of `tools/extractor/Arpg.PackBuilder`. `python tools/prepare-media.py --client-data <Data>` assembles the prepared outputs. Run `./tools/verify-war.ps1 -Tours portraits` after assembly.
- `run-game.ps1` opens camp. Optional screen names include `campaign`, `battle`, `roster`, `summon`, `glyphs`, `modes` and `chronicle`. Stages run from 1 to 7. Use `-MediaPath` to override the art root and `-ImportProfile` for a first-run v1 import.
- `capture-game.ps1 -Screen battle -Headless -Output _work/review/kept/fight.png` renders an isolated QA profile with a hardware viewport off-screen. `atlas` and `preview` are also available.
- `export-windows.ps1` produces the Windows client under `builds/windows`. Use `verify-war.ps1 -Release` for pointer input, repeat, signature and clearance checks. Use `-Tours performance,farm` separately for timing. Omit `-Release` to use the editor build.
- `dotnet run --project tools/Game.Sim -- --expedition` walks a fresh profile through the campaign. `--balance 9` measures glyph acquisition given a nine-second attempt. The positional `content 1 Normal 1` syntax runs legacy rules.
- `export-android.ps1` exports and checks the debug APK. `deploy-android.ps1` requires PowerShell with System.Formats.Tar, an authorized USB device, and prepared media. It installs the APK, copies private media with run-as and launches the app.

## Separate Asset Lab

- `validate-pack.ps1 -PackPath <dir>` checks a PackBuilder manifest and its object hashes.
- `run-godot.ps1 -PackPath <dir> [-AssetId <id>] [-Animation Run] [-Element fire|water|earth|light|dark]` launches the separate real-pack Asset Lab with a PackBuilder output directory.
- `import-godot.ps1` performs a headless Godot import/build check.
- `smoke-test.ps1` creates a temporary, synthetic triangle GLB pack and exercises validator plus runtime loading. It does not use game assets.
- `capture.ps1 -PackPath <dir> [-AssetId <id>] [-Animation Run] [-Element fire] [-Output <png>]` captures the technical asset proof. Explicit animation, element, material, and geoset mismatches fail the capture.

- `clean-review-captures.ps1` previews eligible disposable images. Use `-Apply` for the scoped three-hour cleanup. See [capture retention](../docs/VERIFICATION.md#capture-retention).

Set `GODOT_CONSOLE` to your installed Godot 4.6.3 .NET console executable. Set `GODOT_EDITOR` if you use a separate GUI editor. Android export uses Godot's configured templates and requires `ANDROID_HOME` or `ANDROID_SDK_ROOT` plus `JAVA_HOME`.
