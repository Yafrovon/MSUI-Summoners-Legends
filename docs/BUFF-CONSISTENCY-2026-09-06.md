# Buff orientation and attachment consistency — 2026-09-06

The hunter Aspect effect exposed two shared source-axis mistakes and missing recipient rig attachments. The fixes apply to the shared spell renderer rather than individual race or spell exceptions.

## Corrected paths

- The exported hunter head effect (`5118`, `aspectcheetah_impact_head.m2`) has camera-facing cards whose normal is +X and vertical axis is +Y. The old X-axis quarter-turn kept their normal along camera-right, rendering thin edge-on strips. Camera-facing bones now map source +X to camera +Z while preserving vertical orientation.
- Non-billboard source visuals also face +X. Generic effect roots and socket followers previously used Godot's -Z-facing LookAt convention directly. The corrected quarter-turn makes these effects face the viewer too; visual review identified Defensive Stance and the shield as affected examples.
- Impact/aura effects receive their recipient character rig. Native hand/head sockets are used where available. Chest/base and socketless placements derive from the rig's visible body bounds, excluding equipped gear; they no longer assume human height.
- Followers update immediately before rendering, after animated BoneAttachment positions publish. Child billboard bones are solved again in that final attachment frame. This avoids lag on first-use/slow frames and when the view changes.
- Existing QA presentation actions now wait for the home-loading transition introduced by the gear-background fix, and interrupted choreography audits fail within a bound instead of waiting indefinitely.

## Verification and evidence

Only `_work/live-qa/buffs-20260906/session.qa.json`, copied from the isolated nameplate fixture, was used.

- Baseline hunter images: `buffs-2/5118-0-1.jpg` and the alternate angle reproduce the edge-on strips.
- Final catalog pass: `buffs-9/audit.json`. All 26 distinct source/phase bindings used by the 185 self/ally-targeted variants were sampled on human, dwarf, and troll, from two camera angles at four times. All 26 passed. This is 208 captured frames containing the three rigs.
- Final billboard facing dot minimum: 0.9999998. Source-root facing minimum: 0.9999999. Maximum attachment-position error: 0.000137 world units. Every checked transform remained finite and upright.
- Contact sheets: `buffs-9/contact-0.jpg`, `buffs-9/contact-1.jpg`. Individual screenshots remain alongside the audit for full-resolution review.
- The actual hunter cast is exercised separately through normal choreography (`SpellCastOmni` → `Stand`), including a camera angle change. Its final report is `spells-10/audit.json`.
- Debug and Release compile with zero warnings/errors. Core gameplay was unchanged by this follow-up; the preceding 237-test core run remains recorded in the nameplate QA directory.

The 26-source comparison uses the three rigs from the reported example and representative recolors. It is not exhaustive verification of every creature, outfit, or device. Source cards remain intentionally camera-facing artwork; no source effects were replaced with arbitrary 3D geometry.

Final casting check passed: SpellCastOmni and Stand observed, six mesh visuals and six particle emitters, zero return/facing error. The final runtime error log is empty. Before/after comparison: _work/live-qa/buffs-20260906/aspect-before-after.jpg. Final assembly hashes: artifacts.json in that QA directory.
