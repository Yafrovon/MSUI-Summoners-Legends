# SuperUI Summoner's Legends

Private source repository: `Yafrovon/SuperUI-War`. Start with the **[source and cross-PC workflow](docs/SOURCE-WORKFLOW.md)** and the **[game meaning catalogue](catalog/README.md)**. Git contains source, IDs, definitions and authoring metadata; every PC compiles its own client assets locally. MPQs, extracted assets, compiled packs and player saves are excluded.

A desktop collection RPG with Summoners War gameplay semantics and locally compiled Azeroth 1.12.1 assets. The current build is an **alpha candidate**: gameplay systems and their UI are implemented, with limited authored content. Live verification has begun on isolated QA profiles; broad visual, networking and performance acceptance remains outstanding. See [live QA evidence](docs/LIVE-QA-2026-09-05.md).

The approved scope is [ALPHA-SPEC](docs/ALPHA-SPEC.md). Start with the current [systems map](docs/SYSTEMS-MAP.md), [implementation evidence](docs/IMPLEMENTATION-STATUS.md), and [reference/tuning ledger](docs/SW-REFERENCE-LEDGER.md). Earlier Northshire-only descriptions are archived under [docs/history](docs/history).

## Included

- Owned summons, invented awakened names, race × sex × class families, appearance choices, active/storage/shrine locations and saved teams.
- Summoning pools and pity, selective/exclusive summons, fusion, pieces, feeding, skill training, awakening and evolution through 6★ / level 60.
- Manual and auto turn-based combat, effects, passives, leaders, boss mechanics, 1x/2x/3x playback, repeat battles and selectable auto target priorities.
- Seventeen equipment slots, 21 sets, +12 upgrades, gems/grinds, proficiency, individual appearance, a searchable gear manager, comparisons, suggestions and bulk services.
- Twenty-four campaign chapters: the Eastern Kingdoms route plus Valley of Trials, 343 stages in Normal/Hard/Heroic, progressive slot unlocks and two freely accessible starting homes.
- Three ten-floor gear dungeons, six ten-floor essence challenges, five raid tiers with finite helpers and private co-op, NPC 4v4 arena, 100 Normal + 100 Hard Trial floors, and a 20-summon world boss expedition.
- Shops, crafting, account upgrades, milestone rewards, atomic profiles, backup/recovery UI and bounded diagnostic logs.
- Classic client login model, font and music, one Play button, actual FrameXML red-button/frame artwork, bottom-left skill icons with press-to-inspect descriptions; 16 race/sex character packs; 560 spell/icon variants; source spell effects and sound; zone music, shop/menu cues and separate audio volume controls ([audio details](docs/AUDIO-2026-09-07.md)); 3D home, travel, summoning and combat presentation.

Narrative quests, live/RTA arena, artifacts, second awakening, monetized energy and seamless world exploration are outside this alpha. The 80-family / 400-member player plan is larger than the initial 20-player-family / 100-member production catalogue; eight creature families bring the initial total to 140 members.

## Build and verify

Requirements: .NET 9 SDK, Godot 4.6.3 **Mono**, Python 3 with `jsonschema`, and the local Data directory from a vanilla 1.12.1 client. The Godot SDK needs its own restore in addition to the solution restore.

```powershell
dotnet restore ScrollsAndSlots.sln
dotnet restore godot/ScrollsAndSlots.M0.csproj
dotnet restore tools/PackDoctor/PackDoctor.csproj
python -m pip install jsonschema
.\tools\build-alpha.ps1 -ClientData 'C:\path\to\WoW\Data'
```

The build script compiles source, builds missing asset packs, runs tests, validates every pack, checks content/asset coverage, exports schemas and runs isolated balance/inventory simulations. It **does not launch the game, a server or a network listener**. It writes build products and logs under the workspace.

With all packs already present:

```powershell
.\tools\build-alpha.ps1 -SkipAssets
```

Use `-RebuildAssets` when client assets or compiler inputs change. Use `-Reauthor` only when intentionally regenerating authored content; ordinary tuning edits do not require regeneration. See [CONTENT-AUTHORING](docs/CONTENT-AUTHORING.md).

Debug and Release configurations are built and checked. Primary built assembly: `godot/.godot/mono/temp/bin/Debug/ScrollsAndSlots.M0.dll`. This is a Godot project build, not an installed standalone game. Local asset packs live under `_work/packs`; verification evidence lives under `_work/alpha-build-logs`.

## Playtest

Launch your normal profile with:

```powershell
.\tools\run-game.ps1
```

If Godot is installed elsewhere, set `GODOT_EDITOR` to its Mono editor executable. The launcher redirects Godot's user directory under `_work/godot-user`. The game uses `user://profiles/main.json` and a sibling `.bak`; it does not reset existing progress on startup. The display name changed, but the stable `Scrolls & Slots` user-data directory is preserved. Agents have an explicit SuperUI-War exception for local QA instances and isolated profiles; normal player saves and unrelated processes must be preserved. Follow the [acceptance checklist](docs/ALPHA-OWNER-ACCEPTANCE.md), including private co-op and a measured 1080p/60fps check.

## Source layout

| Directory | Purpose |
| --- | --- |
| `content` | Editable rules, gameplay definitions, schemas, semantic plans and archived reference facts |
| `src/Game.Core` | Deterministic gameplay, persistence and co-op contracts |
| `src/WowFormats` | MPQ/DBC/BLP/M2/world readers and conversion |
| `src/PackBuilder` | External client asset compiler |
| `godot/Scripts` | Desktop UI, 3D world, equipment, animation and private-room transport integration |
| `tests` | Isolated gameplay, persistence, format and pack tests |
| `tools/Game.Sim` | Content contracts, schemas and reproducible simulations |
| `tools/PackDoctor` | Runtime-format pack integrity checks |
| `scripts` | Portable content authoring and reference/asset audits |
| `_work` | Ignored local packs, logs and generated artifacts |

The source distribution includes our code, authored rules and numeric spell/icon recoloring recipes. Client-derived textures, audio, models, compiled packs, profiles and local build products must stay out of it. See `LICENSE` and `THIRD_PARTY_NOTICES.md`.
