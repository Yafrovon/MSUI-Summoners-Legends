# Weapons, authored liquids and optional painterly rendering

September 6, 2026. Implemented and tested in SuperUI-War local desktop QA. MSUIClient was inspected read-only; no server or normal player profile was modified.

## Weapon state

CharacterInstance owns the idle/weapon state. Home and monster views stow held gear on the exported hip/back sockets. Entering a battle draws it into the correct hand or shield wrist socket and selects Ready1H, Ready2H/Ready2HL, ReadyBow, ReadyRifle or ReadyUnarmed. Returning from attacks, spell casts, wounds and movement goes through that same idle resolver. Leaving combat restores stowed gear, including items temporarily hidden by casting.

Legacy starter equipment recorded inventory type zero. PackGear now resolves missing weapon families from game content before attachment. Hip/back mounts receive an explicit stow angle for the rigid exported item basis. Unsupported animation families fall back to the available unarmed/stand clip.

Reference: `C:/Users/nico/source/repos/MSUIClient/MSUIClient/World/Units/AttachedItemRenderer.cs`, especially its native attachment identifiers and ResolveAttachment. Legacy packs do not carry the Item.dbc sheath byte, so stow selection uses inventory family. This is an adaptation for the exported rigs, not a claim of identical raw-M2 equipment rendering.

## Authored liquids

The existing ADT reader already parsed MCLQ and the WMO reader already parsed MLIQ; region packs discarded both. VanillaLiquidExporter now retains visible cells, original elevations, terrain-relative depths, substance types, region origins and placed-WMO transforms. Hidden cells stay hidden. Shader types translate WMO water/ocean/magma/slime into 4/1/6/3, matching MSUIClient.

LiquidTextureExporter imports the original numbered lake_a, ocean_h, lava and slime BLP frames into atlases. RegionScene renders independently culled surface meshes, interpolated source animation frames, gentle wave relief, shoreline transparency, depth coloring and region fog. Depth travels in floating-point UVs to preserve shallow shore transitions. Liquids do not introduce collision floors or change arena placement.

All 34 existing region packs were refreshed: 541 surfaces and 19,972 visible cells. Some bounded regions are dry; no arbitrary sea plane is added. Both outdoor and instance packs participate. The fresh-region build path exports the same data and textures. Existing manifests are saved as manifest.json.before-liquids; replaced region objects are retained under each pack's liquid-backup directory. Updated manifests and content objects use the normal canonical hashing scheme.

Maintenance command (local packs only):

```
dotnet src/PackBuilder/bin/Debug/net9.0/ScrollsAndSlots.PackBuilder.dll refresh-liquids <client-Data-directory> <local-packs-directory>
```

Reference: MSUIClient World/LiquidRenderer.cs, World/Wmo/WmoRenderer.cs and Shaders/water.vert / water.frag. This implements the relevant stationary-world surface path; it does not port the client's moving-player wakes, underwater gameplay, planar reflections or authored WMO magma UV flow.

## Painterly options

Open GRAPHICS at the hub, or MENU > GRAPHICS in battle. Painterly world and square interface frames are independent and default off. Sixteen live sliders expose value bands, band strength, texture detail, boundary ink, ink threshold, silhouettes, distance softness/start/end, saturation, contrast, midtone lift, split-tone warmth, grain, dithering and canvas height. Reset restores the source-inspired parameter profile while preserving the mode toggles. Original Look turns both modes off.

Preferences are saved atomically beside the selected profile in .graphics.json, with debounced slider writes and an exit flush. Battle simulation waits at the current action while graphics options are open, keeping the panel usable. Closing restores the normal encounter flow.

The principal color pass follows glow and an explicit screen copy, so water and transparent spells are included and subsequent UI remains sharp. Detail uses a guarded high-frequency residual, rather than an oil-paint averaging filter. A separate spatial depth pass supplies silhouette ink and distance softening. The canvas slider adjusts the illustration sampling grid; it does not lower the underlying 3D renderer resolution. Godot's mip-chain low-frequency sample replaces MSUIClient's explicit Gaussian framebuffers.

Reference: MSUIClient Engine/PainterlyPass.cs, Engine/GameSettings.cs and GameLoop/Hud/GameLoop.PainterlyUi.cs.

## Verification

Evidence: `_work/live-qa/world-polish-20260906`.

- Final Debug and Release game builds: zero warnings/errors.
- Existing tests: 237 core, 31 pack builder, 26 formats; 294 passed.
- All 34 refreshed region packs passed strict verification (`pack-verification.txt`).
- A fresh 24-yard source-region export containing water built and verified (`exported-water`).
- Human sword, dwarf staff and troll bow: stow -> ready -> stow, with correct sockets and Ready1H / Ready2HL / ReadyBow (`polish-62/weapons.json`, screenshots).
- Northshire stream, Redridge lake and Blackrock instance lava rendered from actual packs (`polish-62/water.json`, screenshots).
- All 16 sliders changed through pointer drags (`slider-interactions.json`). Reset and independent square frames were checked visually. Saved painterly enabled state and settings reloaded after restart (`graphics-reloaded.json`).
- The actual battle MENU > GRAPHICS path stayed open through a 600-frame auto-combat check (`battle-graphics-panel.json`). Original Look restored disabled defaults.
- A normal encounter completed and COLLECTION returned to supported home terrain with ground error 0 (`battle-complete.json`, `post-fight-gear.json`).
- Steady 1280x720 combat samples averaged about 16.7 ms with p95 around 17 ms on this PC. The return sample includes an 876 ms loading frame behind the existing home-loading cover; this is not a claim of eliminated loading stalls or phone performance.
- Final game logs contain no shader/engine errors. Test profiles and game instances were isolated; owned instances were closed.
