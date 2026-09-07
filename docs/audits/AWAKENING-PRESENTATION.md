# Implemented awakening presentation

Awakened members carry a steady element-colored glow from the torso, with a thin rim. It is intentionally restrained so faces, armor texture, spell effects and selection remain readable. Fire is warm, Water blue, Earth green, Light pale gold and Dark violet. The roster also labels the member Awakened; color is not the sole state indicator.

The existing character shader receives per-instance amount, color, mesh-to-root transform, center and extent. A root-space ellipsoid keeps separate armor meshes aligned with the body. No extra geometry, particle emitter, light, texture asset or animation is required. Materials are unique per instance; the unawakened peer keeps zero glow. The effect applies to roster models, battle units and portraits. Graphics → Awakening glow disables it independently of the painterly setting. There is no flashing or timed pulse.

The file-driven local QA exercised four body types (human, dwarf, gnome and tauren), each both naked and armored. All eight cases changed visible pixels when enabled (2,164–10,359 pixels), had zero changed pixels between two frozen enabled captures, and had zero unawakened material leaks. No shader error appeared. Human and gnome armored screenshots were visually inspected; the dungeon guide and graphics toggle were also inspected in the running game.

Evidence: `_work/live-qa/rune-final-control/awakening-1/audit.json`, paired off/on/steady JPEGs, and game logs. These are ignored local artifacts, not distributable source assets. This establishes local desktop rendering; mobile GPU performance and every one of the 140 character/armor combinations were not individually rendered.

The reusable diagnostic is `WorldStage.AwakeningQa.cs`, invoked by the opt-in `awakening-audit` live-QA action. Normal gameplay never runs it. The QA profile is isolated under `_work/live-qa`.
