# Private media compiler

Run [the build script](../build-game.ps1) from the repository root. See [INSTALL-AGENT.md](../../INSTALL-AGENT.md) for the tested input format and software.

`Arpg.Formats` reads MPQ archives, tables, maps, textures and models. `Arpg.PackBuilder` compiles selected assets to private packs. The code is derived from the GPL v2 Azeroth Quest toolchain identified in [third-party notices](../../THIRD_PARTY_NOTICES.md). The `war-maps` command stitches continent and region maps from the user's client.

## Selector maintenance

| File | Purpose |
| --- | --- |
| `recipes/worlds.json` | Map identifiers and the required tile coordinates. The selection covers camps, environmental props, dungeon rooms and raid placements. |
| `recipes/landscape.json` | Maps each scenery key in `content/war/landscape.txt` to a world and tile. |
| `recipes/anchors.json` | Per-wave entry IDs and transformed world positions used to find the encounter geometry. The IDs must match `content/war/expeditions.txt`. |
| `recipes/hands.json` | Main-hand and off-hand selections by creature display. Each entry gives slot, display ID and inventory type. The builder resolves head and shoulder equipment from the local model metadata. |
| `recipes/gear.json` | The seven armor and weapon appearance recipes needed by the game. |
| `recipes/spell-icons.json` | Source paths for private client UI, item and status icons. Original project ability paintings are in `godot/art/abilities`. |

The actor list comes from `content/war/families.txt`, `patrols.txt` and `bosses.txt`. Run `python scripts/game-catalog.py check` after editing tables. Rebuild with `-Rebuild` after changing selection logic. Check `_work/npc-recipes/audit.json` and `views.json` for equipment and stage placement. Check every revised route in a live capture for occlusion. Keep all generated media and QA evidence local.

The standalone build reads the recipes here. Developers with an existing Azeroth Quest output directory can pass that absolute directory to `tools/prepare-media.py` as its optional positional argument to compare against a local `vmangos-export/world.sqlite`. That path is optional and reads the database in read-only mode. Supply `--client-data` for the equipment compiler in both workflows.
