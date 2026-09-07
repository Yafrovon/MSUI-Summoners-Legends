# Scrolls & Slots

Scrolls & Slots is a desktop-first vertical slice backed by real game rules,
editable content data, and a 3D world cut from the player's own vanilla
1.12.1 client. It starts at the title screen, enters the real Northshire
valley as a summon hub (terrain, abbey, doodads), exposes an 18-stage
campaign whose stages are fought at surveyed open spots across that valley
against real kobold, wolf, and gnoll models, replays each deterministic
battle in 3D, awards rolled equipment, and shows the complete 17-slot gear
model. The Asset Lab remains as the technical proof for a single model.

The design source is [`Scrolls & Slots.html`](Scrolls%20%26%20Slots.html);
the standing interaction and feedback direction that every agent must follow
is [`docs/DIRECTION.md`](docs/DIRECTION.md).
The current target is PC verification; a phone build is deliberately not a
requirement for this version.

## Play the desktop slice

Requirements are a .NET 9-capable SDK, Godot 4.6 Mono, and a legally
obtained vanilla 1.12.1 client for the world packs.

```powershell
dotnet restore ScrollsAndSlots.sln
.\tools\build-northshire.ps1 -ClientData "C:\path\to\WoW\Data"
.\tools\run-game.ps1
```

`build-northshire.ps1` runs three PackBuilder commands into the ignored
`_work\packs` directory: `vanilla-region` (the Northshire terrain slice with
splat tilesets, the abbey and other WMOs, every doodad, and a survey of open
arenas), `vanilla-creatures` (kobolds, the young wolf, and Hogger with combat
clips), and `vanilla-human-male` (the summon model with combat clips). The
game looks for those three packs by default; `-RegionPackPath`,
`-CreaturePackPath`, and `-PackPath` (or the `SCROLLS_SLOTS_REGION_PACK`,
`SCROLLS_SLOTS_CREATURE_PACK`, and `SCROLLS_SLOTS_PACK` variables) point it
elsewhere. Without packs the game falls back to its original painted
placeholder screens. Useful direct starts are:

```powershell
.\tools\run-game.ps1 -Screen hub
.\tools\run-game.ps1 -Screen campaign -Stage 18 -Difficulty Normal
.\tools\run-game.ps1 -Screen battle -Stage 18 -Difficulty Hard
.\tools\run-game.ps1 -Screen gear
```

The implemented slice includes:

- A title screen and a 3D Northshire hub cut from the real client: splatted
  terrain, the abbey, fences, carts and trees, with five natural-skinned
  Human summons in element armor that can be selected and walked across the
  ground. Right-drag orbits, the wheel zooms, WASD pans.
- A scenario screen in the Summoners War shape: the real Eastern Kingdoms
  map from the client with zone markers, and the chosen zone's 18 stages
  listed on the right with Normal/Hard tabs and a Start button.
- A monster roster: the summon list on the left, the chosen summon standing
  in 3D in the middle, its 17 gear slots and the selected item on the right.
- 3D battle stages at surveyed arenas around the valley (the abbey
  courtyard, the vineyards, the meadows), replaying the deterministic combat
  log with attack, wound, and death clips on real kobold and gnoll models,
  wave banners, camera moves between waves, and floating damage numbers.
- Normal and Hard campaign rules, 18 stages, stages 1-17 mapped to the 17
  equipment slots, and Hogger as the stage-18 boss.
- Three-wave regular-stage and single-wave boss combat, with deterministic
  seeded loot suitable for tests, replays, and later authoritative simulation.
- Common/white through legendary/orange item qualities. Every quality upgrades to
  +12; +3/+6/+9/+12 add a missing substat or improve an existing substat once
  all four are present.
- A broad boss pool with two authored candidates per eligible slot. Normal
  regular stages are mostly common with uncommon possible; Normal Hogger is
  uncommon-or-better with rare as its ceiling.
- Game-owned JSON definitions and schemas for difficulty, slot/main-stat and
  substat rules, stages, zones, starter summons, items, loot pools, map
  references, and visual references. These are meant to be tuned without
  recompiling the client.
- A 50-zone data scaffold: Northshire is the enabled authored slice and 49
  zones are explicit future content entries.

## Verify rules and content

```powershell
dotnet restore ScrollsAndSlots.sln
dotnet test ScrollsAndSlots.sln --no-restore

dotnet run --project tools/Game.Sim -- content 1 Normal 1
dotnet run --project tools/Game.Sim -- content 18 Normal 1

.\tools\capture-game.ps1 -Screen start -Output _work\screenshots\game-start.png
.\tools\capture-game.ps1 -Screen hub -Output _work\screenshots\game-hub.png
.\tools\capture-game.ps1 -Screen campaign -Stage 18 -Output _work\screenshots\game-campaign.png
.\tools\capture-game.ps1 -Screen battle -Stage 18 -Output _work\screenshots\game-battle.png
.\tools\capture-game.ps1 -Screen gear -Output _work\screenshots\game-gear.png
```

## Build and inspect the real vanilla asset proof

Give PackBuilder the `Data` directory from a legally obtained vanilla client:

```powershell
dotnet run --project src/PackBuilder -- vanilla-human-male `
  --client-data "C:\path\to\WoW\Data" `
  --output "_work\packs\vanilla-human-male"

dotnet run --project src/PackBuilder -- verify `
  --pack "_work\packs\vanilla-human-male"

.\tools\run-godot.ps1 `
  -PackPath "_work\packs\vanilla-human-male" `
  -Animation Run `
  -Element water
```

The proof uses the exact MSUIClient character appearance and equipment-atlas
logic: a naturally colored Human Male body, the selected hair/facial layers,
Battlegear of Might armor layers and geosets, and five armor-only element
variants. Fire, water, earth, light, and dark are properties of the wearer and
recolor equipped armor; they never turn the Human body blue, red, or another
element color. The pack contains Stand, Walk, Run, Walkbackwards, JumpStart,
Jump, JumpEnd, and Fall tracks and retains M2 material-pass ordering and global
sequence animation data needed by the runtime.

Rebuilding unchanged source data is content-addressed and idempotent. Use
`--force` only when intentionally replacing a different pack at that output
path. Converted Blizzard assets stay under ignored `_work`; none are committed
or baked into the game.

## Repository layout

- `content`: editable game definitions and JSON schemas.
- `src/Game.Core`: deterministic gear, loot, progression, save, and combat
  rules shared by the game and simulations.
- `src/WowFormats`: curated vanilla MPQ, DBC, BLP, M2, ADT, WDT, WMO,
  animation, terrain, and GLB conversion code, plus the WoW-to-pack
  coordinate conventions in `World/WorldPlacement.cs`.
- `src/PackBuilder`: deterministic external-pack compiler, the Human
  Male/Battlegear proof recipe, the `vanilla-region` world-slice compiler,
  and the `vanilla-creatures` extractor.
- `godot`: the playable desktop slice (`scripts/World` holds the region
  loader, splat terrain, orbit camera, summons, and battle replay) plus the
  external-pack Asset Lab.
- `tests`: asset-free format, pack, gameplay, and content contract tests.
- `tools`: desktop run/capture, simulation, validation, smoke, and optional
  Android utilities.
- `_work`: ignored derived packs, captures, local caches, and verification
  evidence.

## Intentional boundary

This is a playable systems-and-presentation foundation, not 50 finished WoW
zones. Northshire is the authored campaign slice; the remaining zones are data
scaffolds. The world slice renders terrain, buildings, and doodads but not
liquid, ground clutter, or baked interior lighting; stage arenas come from
the pack's survey until the zone content authors positions per stage. The
Human Male proof demonstrates body-atlas armor and animation; attached
helms, shoulder models, capes, weapons, and further races are the next
asset-coverage step. Mobile export tooling remains available, but PC is the
acceptance target for this version.

The source is GPL v2; see `LICENSE` and `THIRD_PARTY_NOTICES.md`.
