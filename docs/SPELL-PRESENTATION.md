# Spell effects and icon variants

The alpha has **560 member/skill recipes**, 560 compiled recolored icons and 1,680 phased emitter selections. Each recipe is attached to its source spell ID and its own family/member/skill identity. Race, sex, class and element are explicit for player families.

## Identity and separation

`content/visuals/spell-variants.json` is distributable authored data. A source spell may be reused, but each member/skill gets its own recipe and hash. `GameContent.Presentation(memberId, skillId)` resolves it. The loader rejects inconsistent family/sex/model metadata, missing recipes, overlapping emitter selectors and duplicate icon paths within one member (including case/.blp aliases).

Visual changes never alter combat damage, proc chances or AI. The source spell ID refers to vanilla art, not WoW combat rules. Awakened names do not replace stable member/skill identity.

## Source effect pipeline

`VanillaSpellVisualPackCompiler` follows the local client's Spell → SpellVisual → SpellVisualKit → SpellVisualEffectName chain, resolves M2 models/textures and sound records, and emits external pack data. The current pack covers **78 source spells and 110 source effect models**, including the extra boss/raid spells.

`PackSpellVisuals` consumes source meshes, particle definitions and sound in the 3D battle/summoning presentation. Supported audio is converted or retained in the locally compiled pack. The implementation uses a reduced source-track adaptation; full ribbon emitters, skeletal effect animation and UV-animation fidelity are not implemented.

Recipes author cast, travel, impact or aura selections. Null `emitterIndex` applies to every resolved emitter of that phase; an explicit nonnegative index selects one. Each selection includes birth/mid/death colors, intensity and emission-rate, size, lifetime and speed multipliers.

Current binding status remains `pending-client-visual-audit`: source resolution and playback code are implemented, but actual appearance has not been owner-playtested. This status is deliberately not changed to “visually verified” by a successful pack build.

## Icon recoloring

Each icon recipe records source path, algorithm version, target color, strength, saturation/lightness, neutral-pixel preservation, hue mask and alpha policy. Every skill on the same character requires different underlying artwork; recoloring duplicate art is insufficient. Icon compilation and the pack audit also reject duplicate decoded source artwork and identical rendered images within a member, even when a different recoloring recipe would disguise reuse.

The ten Troll Hunter members previously bound Auto Shot and Deterrence to Ability_Whirlwind. Auto Shot now uses Ability_Marksmanship through `content/planning/authoring/skill-icon-overrides.json`; original Spell.dbc bindings remain unchanged. The roster generator honors this override. All 560 rebuilt icons pass the per-character uniqueness checks.

`hsl-masked-tint-v1` shifts selected hues, adjusts saturation/lightness and blends by strength. It preserves source alpha, optional neutral details and pixels outside the mask. Hue masks can wrap across zero. Isolated tests cover alpha, neutral preservation, wraparound, zero strength and deterministic PNG output.

The icon pack carries the recipe, source spell ID and recipe hash. The hash includes identity, emitter settings, icon settings and binding status; the runtime and asset audit reject stale icon recipes. SHA-256 object hashes cover the actual PNG/model/audio bytes separately.

## Authoring and distribution

Edit the recipe JSON, or intentionally regenerate it through `scripts/author-spell-diversity.py`. Then rebuild relevant packs:

```powershell
dotnet src/PackBuilder/bin/Debug/net9.0/ScrollsAndSlots.PackBuilder.dll vanilla-spell-icons --client-data '<local Data>' --content content --output _work/packs/vanilla-spell-icons --force
dotnet src/PackBuilder/bin/Debug/net9.0/ScrollsAndSlots.PackBuilder.dll vanilla-spell-visuals --client-data '<local Data>' --content content --output _work/packs/vanilla-spell-visuals --force
```

Our numeric recipes, source IDs/paths, schemas and implementation belong in the source distribution. Original or converted client textures, audio, models and packs remain local under ignored `_work`. New future-family skills must have real source bindings before they are enabled; no placeholder source spell IDs are invented for the 60 unbuilt player families.

Owner visual acceptance must compare reused spells across race/sex/class identities for readable color and intensity differences, distinct icons, correct phase attachment, restrained brightness, audible timing and acceptable performance. Build coverage proves the inputs exist; it does not prove the final composition looks right.
