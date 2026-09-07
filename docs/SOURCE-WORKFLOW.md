# Source, game definitions and local asset workflow

The private GitHub repository is `Yafrovon/SuperUI-War`. Git contains the game's source, complete authored definitions, source IDs, metadata, schemas, authoring plans and tools. Each PC compiles the visual/audio assets from its own client installation. A private repository is still subject to the same source-only boundary.

## What travels with Git

| Location | Purpose |
| --- | --- |
| `content/items`, `families`, `skills`, `zones`, `rules`, `starter`, `visuals` | Authoritative playable definitions: IDs, names, appearance bindings, skills, stat/roll tables, encounters, shops, progression, rewards and presentation recipes |
| `content/planning/authoring/equipment-source.json` | Portable scalar equipment reference facts and input hashes; no SQLite/DBC bytes |
| `content/planning`, `content/references` | Source plans, curated authoring inputs and reference metadata |
| `src/Game.Core` | Executable game rules, stat calculations, acquisition eligibility, costs and simulation |
| `catalog` | Generated, searchable index pointing to exact definitions; source fingerprints detect stale exports |
| `src/WowFormats`, `src/PackBuilder` | Readers and local client-asset compilers |

MPQ files, extracted DBCs, textures, models, music, fonts, screenshots, compiled packs, APKs, executable builds, databases, saves, credentials and local paths stay outside Git. `.gitignore` excludes them; `scripts/repository-guard.py` inspects staged/history blobs to reject prohibited types, signatures and obvious secrets even if force-added. These checks are practical guardrails, not a guarantee against every possible encoding of a secret or asset.

The original graphical Game Atlas export under `docs/data/game-atlas`, its ZIP, and `tools/game-atlas/dist` remain local because they contain extracted icons. Its viewer/export source remains in Git. The `catalog` directory is the portable, source-only meaning list.

## New PC: inspect or develop without client files

Install Git, Python 3.12+ and .NET SDK 9. For the PowerShell helpers, use PowerShell 7. Python and .NET commands also work directly on other platforms. Node.js is only required for the optional local graphical atlas.

```powershell
gh repo clone Yafrovon/SuperUI-War
cd SuperUI-War
pwsh -File tools/configure-workspace.ps1 -Restore
python scripts/game-catalog.py check
python scripts/game-catalog.py search "Netherwind" --kind item
python scripts/game-catalog.py show item source-vanilla-16914
pwsh -File tools/check-source.ps1 -SkipRestore
```

`configure-workspace` enables the checked-in Git hooks, installs the pinned Python validation dependency and restores .NET dependencies when `-Restore` is supplied. It does not launch the game or deploy anything. The source checks and catalogue work without client archives, extracted packs, a local database, or any live server connection. Godot's C# SDK restores from NuGet; running/exporting the game additionally requires the Godot 4.6.3 Mono application.

## New PC: compile local assets and play

The only external game-content inputs needed for a normal rebuild are your Vanilla 1.12.1 and TBC 2.4.3 MPQ archives in their client Data directories. No local database, extracted files, previous packs or player save is required. Install the development tools listed above, including Godot Mono, first. Keep the Vanilla 1.12.1 client Data folder and TBC 2.4.3 Data folder locally available. TBC assets are needed for the current imported TBC equipment. Set machine-specific paths once:

```powershell
pwsh -File tools/configure-workspace.ps1 `
  -ClientData 'D:\Games\Vanilla\Data' `
  -TbcClientData 'D:\Games\TBC\Data' `
  -GodotConsole 'D:\Tools\Godot\Godot_v4.6.3-stable_mono_win64_console.exe' `
  -GodotEditor 'D:\Tools\Godot\Godot_v4.6.3-stable_mono_win64.exe'
pwsh -File tools/build-alpha.ps1
pwsh -File tools/run-game.ps1
```

The clone already contains playable definitions, archived scalar references, equipment metadata, the stable source-set map and legacy gear migration tables. Normal builds consume these files directly; do not use `-Reauthor` merely to rebuild the game.

Paths are stored only in ignored `_work/machine.json`; they are never shared with another PC. `GODOT_EDITOR`/`GODOT_CONSOLE` or a `godot` executable on PATH can also select the engine. Explicit build arguments override saved Data paths. All extracted/converted outputs go under ignored `_work/packs`. Nothing downloads or distributes client assets, operates a server, or restores a database.

For Android, the existing local export tools remain separate. Do not distribute compiled client-derived packs with a source release. This workflow does not install an APK or copy client assets to another device.

## Normal update loop: change the game's meaning

1. Pull before editing: `git pull --ff-only`. Resolve local edits before switching PCs.
2. Edit the authoritative files in `content/` or `src/Game.Core/`. Use [CONTENT-AUTHORING](CONTENT-AUTHORING.md) to find each rule. Keep stable item/member/zone IDs so existing saves retain identity.
3. Run `python scripts/game-catalog.py refresh`. This indexes the entire current game and updates its hashes; it does **not** regenerate or overwrite gameplay definitions.
4. Run `pwsh -File tools/check-source.ps1`. It validates the metadata workflow, all source tests and semantic content contracts without needing assets.
5. If appearance/audio/region/compiler inputs changed, run `pwsh -File tools/build-alpha.ps1 -RebuildAssets`, or rebuild the affected pack with PackBuilder `--force`. With current packs, `-SkipAssets` runs source and asset integrity verification. Add `-BalanceAudits` to run the optional alpha/mode/pacing/inventory simulations; these can return a failure for an uncleared encounter even when the game builds correctly. Playtest changed behavior using an isolated local QA profile.
6. Review `git diff`, then commit and push:

```powershell
git add -A
python scripts/repository-guard.py
git diff --cached --stat
git commit -m "Describe the gameplay or definition change"
git push
```

Git hooks check the source boundary and catalogue freshness. GitHub Actions repeats those checks, workflow tests, solution tests and semantic content validation using no client assets. The workflow will fail when a definition/code change is pushed without a refreshed catalogue.

On the other PC, `git pull --ff-only`, run `configure-workspace.ps1 -Restore` if dependencies changed, validate the catalogue, and rebuild affected local packs. Saves and client installations are independent of Git; this workflow does not synchronize player progress.

## Regenerate authored content intentionally

Normal tuning edits should not invoke `author-alpha.py`: that command deliberately replaces authored JSON with generator output. To regenerate only source-backed equipment from the committed metadata library:

```powershell
python scripts/author-source-equipment.py
python scripts/game-catalog.py refresh
```

It works on a fresh clone with no `_work/sources` inputs. The initial portable snapshot was checked by regenerating in an isolated workspace and comparing the complete item document: all 11,498 item definitions were identical. Provenance ledgers and summaries are written under ignored `_work/sources`.

For the full authored recipe pipeline, first build region packs, then deliberately run `python scripts/author-alpha.py --require-surveys`. Missing region packs or the metadata library now fail before generators start. Review every resulting content diff, refresh the catalogue and rebuild content-dependent assets. Hand tuning may be replaced; Git provides the reviewable before/after history.

## Refresh the source equipment reference library

This is a separate maintenance action, not required for routine tuning or a fresh PC. Item names/entries, source set memberships and source loot provenance do not all live in MPQs; item-template/loot metadata comes from local source-database snapshots, while display/set/map bindings come from the local client. War's effective stats come from its own gameplay tables, not the source MMO item level.

`scripts/import-equipment-metadata.py --source-root <local snapshot folder>` reads only local files, opens SQLite with `mode=ro`, and writes a scalar-whitelisted JSON library. It never connects to SQL/RA/SSH or operates a live database. By default it writes `content/planning/authoring/equipment-source.json`; use `--output <review-path.json>` to review a candidate before accepting it.

Expected local inputs, retained outside Git:

- `classicmangos.sqlite`, with `item_template` columns `entry,name,class,subclass,displayid,Quality,InventoryType,ItemLevel,RequiredLevel,itemset`.
- `tbc-items.tsv` with the same column names.
- For each era `vanilla`/`tbc`: `<era>-reference-loot.tsv` and `<era>-creature-loot.tsv` (`entry,item,mincountOrRef`); `<era>-creature-maps.tsv` (`id,map`); `<era>-creatures.tsv` (`entry,loot_id` for Vanilla, `Entry,LootId,HeroicEntry` for TBC).
- `tbc-heroics.tsv` (`Entry,HeroicEntry`), `tbc-gameobject-loot.tsv` (`entry,item,mincountOrRef`), `tbc-gameobject-maps.tsv` (`lootId,map`). Extra TSV columns are ignored.
- `vanilla-dbc/ItemSet.dbc`, `vanilla-dbc/ItemDisplayInfo.dbc`; `tbc-dbc/ItemSet.dbc`, `tbc-dbc/ItemDisplayInfo.dbc`, `tbc-dbc/Map.dbc`.

The existing local extraction tool can create the DBC inputs:

```powershell
dotnet run --project tools/Source.Catalog -- 'D:\Games\Vanilla\Data' '_work/sources/vanilla-dbc'
dotnet run --project tools/Source.Catalog -- 'D:\Games\TBC\Data' '_work/sources/tbc-dbc'
python scripts/import-equipment-metadata.py --source-root _work/sources
python scripts/author-source-equipment.py
python scripts/game-catalog.py refresh
```

The metadata library records hashes of its local input files, never their absolute paths or contents. Review changes to that library, `equipment-source-exclusions.json`, generated items and `equipment-intent-map.json` together. Current acquisition policy remains in the authoring code and editable gameplay definitions; adding a source item does not automatically make every source item obtainable.

## Coverage and interpretation

The catalogue currently indexes items, families, summons, skill kits/skills, effects, 24 zones, 343 campaign stages, activities, sets, shops, summoning pools and milestones. All other rule/configuration objects remain available in the fingerprinted source documents. `show` returns the full object at its JSON pointer; item results include the stat-table and calculation-source references.

Narrative quests are not implemented in this game. Campaign unlocks, summoner progression and milestones are included; the catalogue explicitly states this distinction. Future quest definition files under `content/quests` will be discovered by catalogue refresh, but implementing quest gameplay still requires game-code/content-schema work.

## Publish verification: 2026-09-07

The inscription update was validated from an isolated checkout exported from the actual Git index. It started without packs, extracted source files, databases, normal saves or machine configuration. The documented dependency restore succeeded; all 312 source/workflow tests and the Release game build passed. Source equipment authoring reproduced all 11,498 committed definitions exactly after normalizing Windows line endings.

Using only the owner-provided Vanilla and TBC MPQs as external content inputs, that checkout compiled the updated 12,259-asset spell/item icon pack, and PackDoctor validated its hashes and structure. The main workspace also completed `build-alpha.ps1 -SkipAssets`, including all 58 existing packs and complete asset coverage. This verifies the staged source and a fresh content-dependent pack; it does not claim that every terrain/audio pack was re-extracted in this publish run.

The index contains source, metadata, schemas, authoring inputs and documentation only. MPQs, compiled/extracted assets, build outputs and QA artifacts remain ignored locally.
