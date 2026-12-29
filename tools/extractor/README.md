# Private media compiler

Run [the build script](../build-game.ps1) from the repository root. See [INSTALL-AGENT.md](../../INSTALL-AGENT.md) for the tested input format and software.

`Arpg.Formats` reads MPQ archives, tables, maps, textures and models. `Arpg.PackBuilder` compiles selected assets to private packs. The code is derived from the GPL v2 Azeroth Quest toolchain identified in [third-party notices](../../THIRD_PARTY_NOTICES.md). The `war-maps` command stitches continent and region maps from the user's client.

The `war-mara` command builds the guide’s body atlas from the player’s human wizard appearance and the character face layers. Media preparation writes it to `_work/war-media/muster-mara.png`. Mara uses this appearance at Northshire and on the road. Keep the local atlas and client textures outside version control.

## Regional scenes

[Locations](../../content/war/locations.txt) lists the map, north/west coordinates in yards, optional water level, landmark and staging reason in campaign order. The extractor adds only the ADT tiles intersecting each choice to the existing world recipes. The normal build uses the player's client and works independently of a separate Azeroth Quest checkout. [Camp maps](../camp_maps.py) bakes small terrain windows, textures, placement transforms and ground heights for the Godot renderer. Set the local actor marks and view bearings in [StoryLocation](../../godot/scripts/StoryLocation.cs) after scouting.

For a local refresh with a prepared media manifest, the current Release pack builder and matching extracted world tiles, run `python tools/prepare-media.py --client-data <Data-directory> --locations-only <extracted-root>`. The root contains `world/azeroth-full` and `world/kalimdor`. Use the full build after changing tile coverage. The [cast list](recipes/story-cast.json) selects the separate speaker models with dialogue and reaction clips. Both builds generate these from client data. Keep the tiles, models, paintings and recordings local.

Run `--tour chapters --scout yes --evidence <directory>` to compare eight bearings and one overhead per set. Repeat with `--tour chapters --evidence <directory>` for the actual framed shots and replay checks. Follow the [directing checklist](../../docs/STORYBOARD-SPEC.md#directing-a-region).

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
