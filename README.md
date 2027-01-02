<img src="godot/icon.png" width="104" align="right" alt="Gold summoning sigil around a blue crystal">

# Summoner's Legend

Summon your first three allies at Northshire Abbey and fight alongside Mara in a turn-based RPG for **Windows and Android**. Follow her story through 40 regions, from Elwynn Forest to the Eastern Plaguelands.

Choose from **100 families across five elements**. A Water Human Warrior can stun a foe with Shield Bash, while the Dark version can draw attacks with Challenge. Awaken your allies, equip glyph sets and build squads for 20 dungeons and seven raids.

[Start here](#start-here) · [Manual Windows setup](#manual-windows-setup) · [Android setup](#android) · [Play](#play) · [Troubleshooting](INSTALL-AGENT.md#troubleshooting)

## Screenshots

These Windows captures show the game on 30 December 2026. Select an image to open it at full size.

| Five-star summon · Dragon Guardian | Northshire Vineyards · Worldsplitter |
| :---: | :---: |
| [![A Water Dragon Guardian appears under five gold stars in the summoning circle](docs/screenshots/dragon-guardian.png)](docs/screenshots/dragon-guardian.png) | [![The Fire Human Warrior lands a critical hit and a glancing blow against two Defias Bandits](docs/screenshots/northshire.png)](docs/screenshots/northshire.png) |
| **Elwynn Forest · Campaign route** | **Sen’jin Village · Camp** |
| [![Seven stages lead to Hogger, with star rewards and the local recruit shown below the map](docs/screenshots/elwynn-forest.png)](docs/screenshots/elwynn-forest.png) | [![Allies roam between the summoning circle, roster and glyph stations in Sen’jin Village](docs/screenshots/senjin-village.png)](docs/screenshots/senjin-village.png) |
| **Journal · Oswin, the Water Human Warrior** | **Molten Core · The Firelord’s pool** |
| [![Oswin in his awakened form with Shield Bash and Worldsplitter in the Journal](docs/screenshots/warrior-water.png)](docs/screenshots/warrior-water.png) | [![A Forest Bear, Murloc Tidecaller and Mine Spider face Ragnaros in the last wave of Molten Core](docs/screenshots/molten-core.png)](docs/screenshots/molten-core.png) |

## Start here

Build either version on a Windows PC with your own **World of Warcraft Vanilla 1.12.1** `Data` folder. The extractor reads the MPQ archives locally. You can play without a server.

**Cinematics and sound** come with the standard build. It downloads about 1 GB from [GitHub Releases](https://github.com/Yafrovon/MSUI-Summoners-Legends/releases/tag/media-v1) for the painted prologue, voices across 40 regions, original score and 5,205 sound cues. It verifies the files and reuses them on later builds. [Offline setup and existing installs](INSTALL-AGENT.md#cinematics-and-sound) are also supported.

**Do I need The Burning Crusade?** Only for five optional [Spellcraft model previews](tools/roster-map/design/visuals/README.md#optional-preview-models). Keep the **TBC 2.4.3** archives separate. Use the Vanilla folder for the game build on both platforms.

> [!TIP]
> **Using Codex or another AI coding assistant? [Go straight to the AI install guide →](INSTALL-AGENT.md)**
>
> Use an assistant that can run commands on your PC and access this repository. Copy the prompt below and replace the example folder with yours. Share the path and keep the MPQ files on your PC.

```text
Install Summoner's Legend on this Windows PC. Use the existing project folder
or clone https://github.com/Yafrovon/MSUI-Summoners-Legends.git from main.
Read INSTALL-AGENT.md in the project root and follow it.
My Vanilla 1.12.1 Data folder is D:\Games\Vanilla\Data.
Build the game, verify it launches and tell me which file to open.
Keep my client data local and preserve existing saves.
```

For Android, add “Also build and verify the Android debug APK.” The [Android instructions](#android) cover installing the APK and its game data on your phone.

## Manual Windows setup

### 1. Install the tools

| Tool | What to install |
| --- | --- |
| Git and PowerShell | Git for Windows and PowerShell 7.3 or later. Use `pwsh` for the commands below. |
| .NET | .NET 9 SDK, including the build tools |
| Python | 64-bit Python 3.12 recommended, with pip and venv |
| Godot | Godot 4.6.3 **.NET** for Windows x64 and matching .NET export templates |
| Local game data | Your Vanilla 1.12.1 `Data` directory with `base.MPQ`, `dbc.MPQ`, `model.MPQ`, `terrain.MPQ` and the remaining client archives |

Open the .NET editor once and install its matching export templates through **Editor → Manage Export Templates**. Use a short writable checkout path and keep the client outside it. Allow several GB for private intermediate files, imports and exports. The first restore needs access to NuGet and PyPI, or populated local package caches.

### 2. Clone and build

Open PowerShell 7 in the folder where you want to keep the project. If you already have the repository, open PowerShell in its root and skip the first two commands.

```powershell
git clone https://github.com/Yafrovon/MSUI-Summoners-Legends.git
Set-Location MSUI-Summoners-Legends
```

In the same window, change the two paths below to match your Godot executable and Vanilla `Data` folder, then run the block.

```powershell
$env:GODOT_CONSOLE = 'C:\Tools\Godot\Godot_v4.6.3-stable_mono_win64_console.exe'
$client = 'D:\Games\Vanilla\Data'
python -m venv .venv
$env:Path = "$PWD\.venv\Scripts;$env:Path"
python -m pip install -r requirements.txt
git config core.hooksPath .githooks
.\tools\build-game.ps1 -ClientData $client
```

The first build can take several minutes. It extracts your game data, checks the maps, renders portraits, builds the Windows app and opens the Journal off screen. Look for **`LIBRARY PASS`** to confirm the game loaded.

Keep a graphical Windows session available for portrait rendering. If a step fails, see [Troubleshooting](INSTALL-AGENT.md#troubleshooting). Extraction logs are in `_work/extracted/logs`. Use `-Jobs 1` to reduce memory use or `-Rebuild` to regenerate cached assets.

## Play

Double-click `.play.cmd` in the project root. Choose **Begin** for a new adventure or **Continue** to resume. Enter and Space also work. To launch the Windows build directly, run the following command.

```powershell
.\builds\windows\Summoners-Legend.exe
```

Keep the EXE, PCK and data directory together under `builds/windows`. The client resolves `_work/war-media` relative to the executable. To use a different local media directory, point `WAR_MEDIA` at the folder containing `manifest.sha256`. To play from the Godot project, run `.\tools\run-game.ps1`.

**Upgrading an existing installation?** Use the root launcher after rebuilding. Your current save stays in its original folder. On Android, use the same signing key and install over the existing app to keep your progress.

Your first three summons are guaranteed and cost no scrolls. In battle, select a skill and tap a target, or turn on **Auto**. After a win, inspect the glyph on the results screen and equip it directly.

From camp, open **Adventure** to choose a campaign stage, dungeon or raid. **Journal** lets you browse every family, while **Allies** shows the copies you own. Visit the **Chronicle** to claim milestones.

In the Journal, choose an element and a portrait, then drag the 3D model to turn it. Tap a skill to replay its cast or **Compare all** to see how every element shares and changes moves. Recruit, awakened and raid appearances are available for inspection before you own them.

## Android

Start with [Manual Windows setup](#manual-windows-setup). Install JDK 17, the Android SDK with build tools and platform tools, and the .NET Android workload. [Configure the Android SDK and signing key](INSTALL-AGENT.md#5-optional-android-build), then run this in the same PowerShell window. You can use this command in place of the Windows build command to build both at once.

```powershell
.\tools\build-game.ps1 -ClientData $client -Android
```

This produces `builds/android/summoners-legend-debug.apk`. **The APK needs the local game data too.** Connect one arm64 Android device over USB, authorize USB debugging and run the following command to install both the app and its data.

```powershell
.\tools\deploy-android.ps1
```

## Development

[Product specification](docs/PRODUCT-SPEC.md) · [Verification](docs/VERIFICATION.md) · [Tool guide](tools/README.md)

For another build in a new PowerShell window, set `GODOT_CONSOLE`, `$client` and the virtual environment's `Path` again. A `godot` command on PATH also works if it points to the matching .NET editor.

### What belongs in Git

The original media ZIPs are GitHub release assets. Git tracks the [installer](tools/game_media.py) and [checksums](tools/game-media.json). Keep the combined local game folder private because it also contains extracted client data.

| Included | Generated or kept locally |
| --- | --- |
| [Rules and combat](src/Game.Core/War), [content tables](content/war), [effects](godot/scripts) and [shaders](godot/shaders) | MPQs, raw DBCs, extracted client textures, models, sounds, fonts and terrain |
| [23 original ability sheets](godot/art/abilities), [application icon](godot/icon.png), icon assignments and import settings | Original client UI and item icons, character portraits and the optional private icon catalog |
| [Extractor code and recipes](tools/extractor), [tests](tests), build tools and [reviewed README screenshots](docs/screenshots) | `_work/`, `builds/`, `outputs/`, saves, other captures, videos, signing material and local configuration |

The Git guard checks staged bytes, including artwork hashes. Run `python scripts/repository-guard.py --history` before sharing a branch. [INSTALL-AGENT.md](INSTALL-AGENT.md) covers asset-free validation, cache repair, source updates and the handoff checklist.

The current save is `user://chronicle-v2.json`. Keep the backup alongside it. To import a supported v1 profile before creating a new account, run `.\tools\run-game.ps1 -ImportProfile 'D:\Backups\v1.json'`. Preserve the original save. This build has its own game rules and save format. Compatibility with every older desktop alpha profile has not been verified.

## License

Source is licensed under [GPL v2](LICENSE). See [third-party notices](THIRD_PARTY_NOTICES.md) for attribution and dependencies. The project does not distribute the game client's assets.
