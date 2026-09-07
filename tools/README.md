# Desktop game and asset-proof entry points

- `doctor.ps1` checks the local .NET/Godot toolchain; add `-RequireAndroid` for SDK/JDK/ADB checks.
- `validate-pack.ps1 -PackPath <dir>` runs the same manifest and SHA-256 validator used by the game.
- `build-northshire.ps1 -ClientData <WoW/Data> [-Force]` builds the region, creature, and summon packs the game loads by default into `_work\packs`.
- `run-game.ps1 [-Screen start|hub|campaign|battle|gear] [-Stage 1..18] [-Difficulty Normal|Hard]` launches the playable desktop slice. `-RegionPackPath`, `-CreaturePackPath`, and `-PackPath` override the default `_work\packs` locations; `--cam-distance`, `--cam-yaw`, and `--cam-pitch` after `--` frame captures.
- `capture-game.ps1 -Screen <screen> [-Stage 1..18] [-Difficulty Normal|Hard] [-Output <png>]` captures a deterministic 1280×720 game state. `-Headless` uses an off-screen render window because Godot's true dummy headless rasterizer has no readable viewport texture.
- `dotnet run --project tools/Game.Sim -- <content-path> <stage> <difficulty> <seed>` runs the shared deterministic combat and loot rules without Godot.
- `run-godot.ps1 -PackPath <dir> [-AssetId <id>] [-Animation Run] [-Element fire|water|earth|light|dark]` launches the separate real-pack Asset Lab with a PackBuilder output directory.
- `import-godot.ps1` performs a headless Godot import/build check.
- `smoke-test.ps1` creates a temporary, synthetic triangle GLB pack and exercises validator plus runtime loading. It does not use game assets.
- `capture.ps1 -PackPath <dir> [-AssetId <id>] [-Animation Run] [-Element fire] [-Output <png>]` captures the technical asset proof. Explicit animation, element, material, and geoset mismatches fail the capture.
- `export-android.ps1` exports an arm64 debug APK; `deploy-android.ps1 -Serial <adb-device>` installs it, transfers all current content/packs into the app's private files directory, verifies every file checksum, and launches it without clearing player saves. Wireless devices must first be paired/connected with ADB.

Set `GODOT_CONSOLE` and optionally `GODOT_EDITOR` if the bundled CRPG-Ultum Godot 4.6 Mono binaries are not present. PC is the current verification target. The optional Android build uses Godot's configured export templates and requires `ANDROID_HOME`/`ANDROID_SDK_ROOT` plus `JAVA_HOME`.
