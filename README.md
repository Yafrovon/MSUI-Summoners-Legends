<img src="godot/icon.png" width="104" align="right" alt="Gold summoning sigil around a blue crystal">

# SuperUI-War

**Scrolls & Slots** is a turn-based collector RPG for Windows and Android. Build a party from 100 families and five elements, equip six glyphs, and progress through 40 campaign regions, 20 dungeons with twelve floors each and seven raids.

[Install on another PC](INSTALL-AGENT.md) · [Product specification](docs/PRODUCT-SPEC.md) · [Verification](docs/VERIFICATION.md) · [Tool guide](tools/README.md)

## Build on a new Windows PC

The repository includes the game, the original ability paintings and launcher artwork, visual effects, shaders, balance tables, local extractor and build recipes. You supply a Vanilla **1.12.1** client. The builder reads your local MPQs and generates private media on your PC. You can build with this checkout alone, without an Azeroth Quest checkout, a database server or a previous installation.

### 1. Install the tools

| Tool | What to install |
| --- | --- |
| Git and PowerShell | Git for Windows and PowerShell 7.3 or later. Use `pwsh` for the commands below. |
| .NET | .NET 9 SDK, including the build tools |
| Python | 64-bit Python 3.12 recommended, with pip and venv |
| Godot | Godot 4.6.3 **.NET** for Windows x64 and matching .NET export templates |
| Local game data | A separate, complete Vanilla 1.12.1 `Data` directory containing the MPQ files |

Open the .NET editor once and install its matching export templates through **Editor → Manage Export Templates**. Use a short writable checkout path and keep the client outside it. Allow several GB for private intermediate files, imports and exports. The first restore needs access to NuGet and PyPI, or populated local package caches.

### 2. Clone and build

Use the branch containing this README. The following commands target the rebuild branch once published. From an existing checkout, start at the environment variable.

```powershell
git clone --branch war-rebuild https://github.com/Yafrovon/SuperUI-War.git
Set-Location SuperUI-War
$env:GODOT_CONSOLE = 'C:\Tools\Godot\Godot_v4.6.3-stable_mono_win64_console.exe'
python -m venv .venv
$env:Path = "$PWD\.venv\Scripts;$env:Path"
python -m pip install -r requirements.txt
git config core.hooksPath .githooks
.\tools\build-game.ps1 -ClientData 'D:\Games\Vanilla\Data'
```

Replace both example paths with your own. Set `GODOT_CONSOLE` and prepend the venv to `Path` again in a new shell. A `godot` command on PATH also works if it points to the matching .NET editor.

The command tests the game rules, builds the extractor, compiles client assets, checks camp geometry, imports Godot, renders local portraits, exports the game and runs the Journal test. Keep a working graphics driver available. The off-screen portrait pass requires a GPU viewport. Progress and per-stage logs are in `_work/extracted/logs`. Use `-Jobs 1` to reduce concurrent world builds or `-Rebuild` to regenerate cached assets.

### 3. Play

```powershell
.\builds\windows\ScrollsAndSlots.exe
```

Keep the EXE, PCK and data directory together under `builds/windows`. The client resolves `_work/war-media` relative to the executable. To use a different local media directory, point `WAR_MEDIA` at the folder containing `manifest.sha256`. To play from the Godot project, run `.\tools\run-game.ps1`.

Start in Northshire. **Summon** opens a scroll and **Adventure** takes you into the campaign. Tap an enemy to focus it. Choose your skills or enable **Auto**. Equip a drop through **Glyphs** and claim milestones at the **Chronicle**.

In **Journal**, select a portrait and element, then drag the 3D model to turn it. Tap a skill to replay its cast or **Compare all** to see how every element shares and changes moves. Recruit, awakened and raid appearances are available for inspection before you own them.

## Android

Install a JDK 17, Android SDK with build tools and platform tools, the .NET Android workload and the Godot .NET export templates. Set `JAVA_HOME` and `ANDROID_HOME` and configure the Java and Android SDK paths and a debug keystore in Godot's Android export settings. Keep keys and passwords local.

```powershell
.\tools\build-game.ps1 -ClientData 'D:\Games\Vanilla\Data' -Android
```

This produces `builds/android/superui-war-debug.apk` and checks the media archive. For a connected, authorized arm64 device, run `.\tools\deploy-android.ps1` to install the debug APK and stream the separately prepared media into private app storage. Reinstalling just the APK on a new device leaves it without the client data.

## What belongs in Git

| Included | Generated or kept locally |
| --- | --- |
| [Rules and combat](src/Game.Core/War), [content tables](content/war), [effects](godot/scripts) and [shaders](godot/shaders) | MPQs, raw DBCs, extracted textures, models, sounds, fonts and terrain |
| [21 original ability sheets](godot/art/abilities), [application icon](godot/icon.png), icon assignments and import settings | Original client UI and item icons, character portraits and the optional private icon catalog |
| [Extractor code and recipes](tools/extractor), [tests](tests) and build tools | `_work/`, `builds/`, `outputs/`, saves, screenshots, videos, signing material and local configuration |

The Git guard checks staged bytes, including artwork hashes. Run `python scripts/repository-guard.py --history` before sharing a branch. [INSTALL-AGENT.md](INSTALL-AGENT.md) covers asset-free validation, cache repair, source updates and the handoff checklist.

The current save is `user://chronicle-v2.json`. Keep the backup alongside it. To import a supported v1 profile before creating a new account, run `.\tools\run-game.ps1 -ImportProfile 'D:\Backups\v1.json'`. Preserve the original save. This build has its own game rules and save format. Compatibility with every older desktop alpha profile has not been verified.

## License

Source is licensed under [GPL v2](LICENSE). See [third-party notices](THIRD_PARTY_NOTICES.md) for attribution and dependencies. The project does not distribute the game client's assets.
