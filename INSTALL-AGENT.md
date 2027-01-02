# Summoner's Legend · Installation guide for AI assistants

**For players** — Open the project folder in Codex or another AI coding assistant on your Windows PC. Paste this prompt with your own folder path. Keep the MPQ files on your PC.

```text
Follow INSTALL-AGENT.md to install and verify Summoner's Legend on Windows.
My Vanilla 1.12.1 Data folder is D:\Games\Vanilla\Data.
Keep my files local, preserve my saves and show me how to launch the game.
```

If you haven't downloaded the project yet, use the [prompt that includes the repository address](README.md#start-here). For a manual install, [follow the Windows instructions](README.md#manual-windows-setup).

**For the assistant** — Build and verify Summoner's Legend in **PowerShell 7.3+ on Windows x64**. Preserve the player's saves, installed game, MPQs and signing credentials. Build Android only when requested.

If the project is already open, use its root directory and keep any local changes. For a new installation, run these commands from a writable parent folder using the player's existing GitHub access.

```powershell
git clone https://github.com/Yafrovon/MSUI-Summoners-Legends.git
Set-Location MSUI-Summoners-Legends
```

## 1. Identify the checkout and inputs

- Keep existing checkout folders in place. The executable is now `Summoners-Legend.exe`. The Windows save folder remains `%APPDATA%\Godot\app_userdata\Scrolls & Slots`, and the Android package remains `com.yafrovon.superuiwar`. Leave these identifiers and the internal `ScrollsAndSlots` project names intact when updating an installation.
- Verify that `tools/build-game.ps1`, `tools/extract.py` and `godot/art/abilities/abilities-22.png` exist. The current build is on `main`. If the checkout predates these files, preserve local work and use a separate checkout of `main`.
- Get the user's own **Vanilla 1.12.1** Data directory outside the checkout. Use the directory that directly contains `base.MPQ`, `dbc.MPQ`, `model.MPQ`, `texture.MPQ`, `terrain.MPQ`, `wmo.MPQ`, sound and patch archives. Use a consistent client set. The 30 December 2026 extraction used build 5875 with `patch.MPQ` and `patch-2.MPQ`. An earlier test used patches through `patch-6.MPQ`. Patch sets can change appearances or omit assets.
- For Windows and Android, pass only the Vanilla directory to `-ClientData`. If you find `common.MPQ` and `expansion.MPQ` but no `base.MPQ`, switch to your Vanilla installation. Keep expansion clients in separate directories.
- **Optional development work.** [Spellcraft model previews](tools/roster-map/design/visuals/README.md#optional-preview-models) use five models from **The Burning Crusade 2.4.3**. Ask for it only when preparing those previews. The separate Wrath model tool is also outside the game build.
- Do not obtain client archives from Git, a previous pack, a private server or a download mirror. No sibling source repository, SQL import or remote service is required for this build.
- Install Git, the .NET **9 SDK**, Python 3.12 x64, Godot **4.6.3 .NET** and its matching export templates. Keep the full Godot distribution, including the GodotSharp directory. A graphical Windows session is needed for the off-screen render tests. Use a short path such as `C:\src\MSUI-Summoners-Legends`.
- If user data is unavailable, run the source checks below and report that playable media still needs the Data folder. Leave any existing working media intact.

## 2. Configure the shell

Replace the two paths in this example. The environment variables here only affect the current shell. Keep the venv local.

```powershell
$ErrorActionPreference = 'Stop'
$client = 'D:\Games\Vanilla\Data'
$env:GODOT_CONSOLE = 'C:\Tools\Godot\Godot_v4.6.3-stable_mono_win64_console.exe'
git status --short --branch
git config core.hooksPath .githooks
dotnet --list-sdks
& $env:GODOT_CONSOLE --version
python --version
if (!(Test-Path .venv\Scripts\python.exe)) { python -m venv .venv }
$env:Path = "$PWD\.venv\Scripts;$env:Path"
python -m pip install -r requirements.txt
.\tools\doctor.ps1
```

Use `GODOT_EDITOR` to select a separate GUI editor if desired. The console is sufficient for the build. Install templates from the .NET editor's **Manage Export Templates** dialog under the same Windows account as the build.

For a persistent per-checkout fallback, save the full path of your trusted Godot console executable on one line in `_work/godot-console.txt`. Explicit environment variables and the `godot` command on PATH take precedence.

## 3. Run source checks

These run without MPQs or an installed game. In a Git checkout the first command checks the index and reachable history. Run it again after staging changes. Treat any failure or nonzero exit code as a failed check.

```powershell
python scripts/repository-guard.py --history
python scripts/game-catalog.py check
python -m unittest discover -s tests/workflow -v
dotnet test ScrollsAndSlots.sln
dotnet build tools/extractor/Arpg.PackBuilder -c Release
dotnet build godot/ScrollsAndSlots.M0.csproj
```

The Godot client and the private extractor have separate project files outside the main solution. NuGet and pip need network access for packages missing from local caches.

## 4. Build the game

```powershell
.\tools\build-game.ps1 -ClientData $client
```

For more parallelism, add `-Jobs 4`. Use `-Jobs 1` on a memory-constrained machine. The script defaults to two concurrent worlds. The first run can take several minutes. Avoid overlapping builds in the same checkout.

| Phase | Input | Success check |
| --- | --- | --- |
| Extract | Local archives and [selectors](tools/extractor/recipes) | `_work/extracted/logs` contains successful stages for interface, gear, 488 creature displays, maps and 28 worlds. The story cast is built separately during media assembly. |
| Game media | GitHub release or cached ZIPs | The installer verifies the original media unless `-SkipGameMedia` is set. |
| Assemble | Compiled packs and map tiles | `_work/war-media/manifest.sha256` lists actor models, gear, textures, UI, sound, floor and scenery data. |
| Check maps | Local terrain and placements | `MAP SOURCE PASS` after twelve home comparisons. |
| Reward symbols | `content/war/reward-icons.txt` and the Release pack builder | `war-icons` extracts 51 images. Media assembly indexes them as `mark-*.png`. To refresh only these files in an existing pack, rebuild the Release extractor and run `python tools/reward_icons.py --client-data "<Vanilla Data folder>"`. |
| Import and render | Godot .NET and a graphics viewport | `PORTRAITS PASS 100 families, 1000 elemental portraits` and ten local sheets in the media manifest. Water uses `family-portraits.png` for awakened forms and `recruit-portraits.png` for recruits. Other sheets add `-fire`, `-wind`, `-light` or `-dark`. For an existing pack run `./tools/verify-war.ps1 -Tours portraits` to render and install both forms before testing menus. |
| Export and playtest | Windows templates and the prepared media | `builds/windows/Summoners-Legend.exe`, its PCK and data directory, then `LIBRARY PASS` in `_work/review/release-library.log`. |

For broader verification, run the following from the same shell. These tests use isolated profiles.

```powershell
.\tools\verify-war.ps1 -Release -Tours full,homes,rooms,clearance
.\tools\verify-war.ps1 -Release -Tours models,colors,spellkits,depths
```

Double-click `.play.cmd` in the project root for normal play. It starts `./builds/windows/Summoners-Legend.exe`. The editor and release client use `WAR_MEDIA` when it is set. Remove that variable from the current shell if it points at another checkout. Keep `user://chronicle-v2.json` and its backup out of Git. Verification must never use the player's profile as a test fixture.

### Cinematics and sound

The standard build installs [media-v1](https://github.com/Yafrovon/MSUI-Summoners-Legends/releases/tag/media-v1) before assembling the game data. Allow about 1 GB for downloads and 1.2 GB for installed files. The game plays offline. The original packs contain no Vanilla client data.

- **Existing Windows install** — Close the game, update the source and run `python tools/game_media.py` from the project root. Check with `python tools/game_media.py --check`. No re-export is needed for a compatible Windows build. For Android, run the normal build and deployment to refresh the media manifest.
- **Offline media install** — Put `summoners-legend-cinematics.zip` and `summoners-legend-effects.zip` into `_work/media-cache/media-v1/`. Run `python tools/game_media.py --offline` or use the normal build with these ZIPs cached. The separate archive contains earlier artwork and retired dialogue. Leave it out of the game directory.
- **Custom mixes** — The installer stops if local files differ from the published versions. Back up and move aside the files you want replaced, or pass `-SkipGameMedia` to `tools/build-game.ps1` to keep local versions and skip downloads. Without the packs, the opening can fall back to a title card and custom voices and effects may be absent.
- **Verification** — The [manifest](tools/game-media.json) pins the size and SHA-256 of both ZIPs and the SHA-256 of each installed file. If a cached ZIP fails verification, move it aside before retrying. Never upload the combined `_work/war-media` directory.

## 5. Optional Android build

Install the Android SDK and platform tools, compatible build tools, **JDK 17**, the .NET Android workload and matching Godot .NET templates. Configure Godot's Android SDK, Java and debug signing settings on the PC. Use a private debug keystore. For an existing installation, keep its signing key so the package can update in place.

```powershell
$env:JAVA_HOME = 'C:\Tools\jdk-17'
$env:ANDROID_HOME = "$env:LOCALAPPDATA\Android\Sdk"
.\tools\doctor.ps1 -RequireAndroid
.\tools\build-game.ps1 -ClientData $client -Android
```

The signed arm64 debug APK is `builds/android/summoners-legend-debug.apk`. The build validates the APK contents and runs `deploy-android.ps1 -CheckOnly` to check hashes and archive construction. It does not install anything on a phone. When deployment is requested, connect a single authorized device and run `.\tools\deploy-android.ps1`. The script streams only the listed private media to the app over USB. Keep the APK and client-derived files out of GitHub releases.

## Finish the installation

Report the checks that passed and give the player the full path to `builds\windows\Summoners-Legend.exe`. Confirm the launcher shows **Summoner's Legend**. If the build failed, identify the failing step and log. For Android, distinguish a verified APK from a working install on a phone. Installation requires no commits or pushes.

## Troubleshooting

| Symptom | Action |
| --- | --- |
| Godot SDK or template missing | Verify the .NET edition, version and template installation. Run `tools/import-godot.ps1` in a separate PowerShell session if diagnosing imports. |
| An extraction stage fails | Inspect the named file under `_work/extracted/logs`. Check the Data folder and available space. Re-run the build to resume. |
| An asset hash, tile or model is missing | Check local patches. Use `-Rebuild` to regenerate the packs and encounter cache. Avoid mixing client versions. |
| A portrait is missing or a family changed | Regenerate the local sheet with `./tools/verify-war.ps1 -Tours portraits` after updating the media. For Android, redeploy the media. |
| The game reports a missing art pack | Check the executable location, `WAR_MEDIA`, `friz.ttf` and the manifest. On Android deploy the private files alongside the APK. |
| A model lacks a weapon | Inspect `_work/npc-recipes/audit.json` for a missing mesh or socket before changing its recipe. |
| Previous build tools reference another checkout | Use this branch's `tools/build-game.ps1`. The icon catalog and older Asset Lab are optional tools. |

## Verified client versions

On 30 December 2026, a clean source export of `5c47874` used Vanilla **1.12.1 (5875)** alone. The Windows release passed the Journal check after rendering 1,000 portraits. The Android debug export passed its package checks and `-CheckOnly` verified all 3,490 files in that build's media manifest. This check did not run the game on a phone.

A separate run of `study_bodies.py` added **TBC 2.4.3 (8606)** to the Vanilla input. It produced 40 Vanilla models and all five TBC models for Spellcraft. Both game builds ran without those preview packs.

## Publishing boundary

Keep [ability sheets](godot/art/abilities), `godot/icon.png`, import settings, game definitions, shader code, effect parameters, recipes and tests in Git. Only the six reviewed [README screenshots](docs/screenshots) belong in Git. Keep other captures, client media, conversions, generated packs, databases, saves, credentials and local outputs private. Avoid putting raw data in source files, compressed archives or Git LFS.

The pre-commit and pre-push hooks run the repository guard and game data checks. A PNG is accepted only at a reviewed path with an approved SHA-256. After reviewing original replacement art, append its digest to the corresponding list in `scripts/approved-art.json` and retain previous reviewed hashes for history checks. Never approve extracted art. Regenerate derived launcher sizes by exporting each platform from the same source PNG.

Check `git diff --cached --stat`, `git diff --cached --check` and `python scripts/repository-guard.py --history`. Report the exact revision and checks run, distinguishing source validation, local Windows execution, APK packaging and on-device testing. Preparing a local commit does not publish it.
