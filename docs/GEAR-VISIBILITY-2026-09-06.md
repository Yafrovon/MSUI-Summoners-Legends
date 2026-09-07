# Equipment visibility verification — 2026-09-06

The reported visibility problem was real. The dwarf staff was present in the hand socket, but previous checks only established node/socket existence. They did not catch the incorrect stowing angles, dark equipment layers, or unbound capes.

## Corrections

- Static M2 equipment material names use `_b3_` / `_b4_`; the importer previously recognized only the skinned `_blend3_` / `_blend4_` spelling. Restoring additive blending removes black overlays from swords, staff tips, and other layered equipment.
- Legacy packs do not carry a complete item sheath transform. Stowed weapons now use the character's body axes and actual mesh bounds instead of one arbitrary rotation in differently oriented race sockets. Hip blades retain their grip anchor; the downward angle adapts to short rigs. Back weapons lie across the back. Shields use the outward-facing back plane, preserving the native wrist attachment when held.
- Added source HoldBow (109) and HoldRifle (110) clips to all 16 playable character packs. Ranged combat idle uses these raised aiming poses; returning to hub selects Stand and stows equipment.
- Unbound cape passes had lost their texture-slot identity and retained a transparent black tint. Exports now retain the slot in their material name; runtime binding restores the texture, white tint, and authored opaque/cutout state. A cape-geoset fallback also handles existing packs with the old placeholder names.

## Live verification

Isolated profile and agent-owned local Godot instances only. The audit rendered frozen poses at front, rear, and both sides, then hid each attached item and compared rendered pixels. It also captured body armor and three cape variants for visual review. The stage was deliberately isolated against the sky for these close-ups.

- 16 playable race/sex rigs.
- 50 distinct items; 257 equipment/rig combinations.
- 14 weapon families: sword 1H/2H, axe 1H/2H, mace 1H/2H, staff, bow, dagger, polearm, gun, crossbow, fist, wand.
- Cloth, leather, mail, and plate outfits, covering head, shoulders, chest, legs, boots, gloves, wrists, and waist.
- Three cape shapes; shield tests; complete armor + cape + staff and armor + cape + sword/shield combinations.
- 1,544 captures in the full corrected pass; 256 additional captures repeating all 32 shield combinations after the final shield orientation fix.
- No tested attached item had fewer than 100 changed pixels at every sampled angle in either tested state. A rear-mounted item being occluded from the front is expected; the metric is a missing-item check, not proof that arbitrary combinations cannot clip.
- Front/rear armor sheets, weapon-family sheets, cape sheets, and shield sheets were visually reviewed. The comparison image records five reproduced defects and their resulting appearance.
- Return-to-gear check passed: world ready, terrain support true, ground error 0, no fatal error.

This is representative coverage of 50 items, not an exhaustive claim about every catalog item or every animation frame. Native race-specific aiming/ready poses and large weapon proportions remain intentional.

## Build and regression checks

Debug and Release Godot builds: 0 warnings/errors. WowFormats: 27 tests passed, including the new unbound-cape slot identity regression. PackBuilder: 31 tests passed. All 16 refreshed character packs passed PackDoctor integrity verification; every previous animation was retained and both aiming clips were added.

## Evidence and reproduction

Evidence directory: `_work/live-qa/gear-visibility-20260906/`.

- `equipment-before-after.jpg`: human sword, dwarf staff material, troll bow stance, cape texture, shield orientation.
- `summary.json`: coverage and exact item IDs.
- `gear-1/`: original three-character baseline.
- `gear-5/`: initial 225-case investigation, including the black cape failures.
- `gear-7/audit.json`: full 257-case pass with individual captures and pixel differences.
- `gear-9/audit.json`: final shield correction rerun, superseding shield cases in gear-7.
- `0010.png`: normal gear-screen return after the audit.

Live QA command: `{ "sequence": 1, "action": "gear-visibility-audit", "quick": false }`.
Optional `filter` selects labels (for example `shield`); `quick: true` selects the three starter cases. Use only an isolated QA profile. Source code is in `WorldStage.GearVisibilityQa.cs` and the existing LiveQa adapter.
