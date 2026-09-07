# Battle feedback refinement — 2026-09-05

This pass uses the real `BattleSession` calculation shared by manual play, auto play, and replay. Equipped stats, skill formulas, defenses, elemental relationships, status effects, and seeded combat rolls determine results. Presentation consumes those results; it does not decide kills or wave outcomes.

## Changes

- Combat health/status snapshots now arrive at their corresponding visible impact. Stable fighter IDs include the enemy wave. The next wave waits for the previous action's recovery, then fades out, moves to the next authored location, and fades in over approximately one second.
- Damage followed by a debuff no longer causes two attack gestures. One action can update multiple status records at the original impact.
- Source spell materials retain their authored blend settings instead of forcing additive blending onto every mesh. The source skeletal motion, particles, ribbons, and camera-facing source particles remain supported. A billboard spark is intentional source artwork; it is not a replacement for the entire effect.
- Opening campaign enemies now use HP `590 + power * 16` and DEF `48 + power`. This replaces the obsolete pre-skill-multiplier baseline. There is no player-dependent stat scaling.
- Every member selected for Deadmines, Blackrock Spire, or Scholomance must be at least level 8. The entry menu shows the reason when locked, and the same rule is enforced by the encounter calculation.
- Status icons are 32 pixels with contrasting beneficial/harmful frames and outlined duration counts above HP bars. Harmful effects take priority in crowded layouts. Level circles remain rounded, and creature names remain absent from combat.
- Deadmines uses its actual instance map: mine chamber, foundry, docks, and Defias ship. Blackrock Spire and Scholomance each use four actual interior rooms; Onyxia uses her instance. The global-WMO path now supports terrainless instance maps. Existing boss identities and combat rules are retained.
- Elemental and tower activities use three distinct surveyed locations from their authored regions. They retain their outdoor themes. All multiwave activities have one location per wave.
- Collection uses actual character portrait cards with level, stars, and team membership. Summoning separates scroll selection from one primary summon action; the merchant has a separate menu. Gear lists, training selections, activity rows, and shared controls have larger text. Gear suggestions scroll and display character names. Their attack metric explicitly includes critical-hit expectation.

## Evidence

- Debug and Release Godot builds: zero warnings/errors.
- Tests: 208 Game.Core, 22 WowFormats, 31 PackBuilder; 261 passed.
- All 571 action checks passed: 560 elemental skill variants and 11 boss actions. Every action captured release, impact, and side views, with movement/return, facing, source effects, and weapon restoration checked. Reviewed all variant impact sheets and the distinct source effects from the alternate angle.
- Real fresh-team campaign check: the third target survived a basic attack and all three enemies remained on wave one. That encounter subsequently completed three waves in 34 turns.
- Real level-eight Deadmines check: normal starter gear, three starter characters, seed 1742. The third enemy fell from 570 HP to 268 HP after a basic hit; all four wave-one enemies remained alive. Normal auto controls then played 71 turns through all four rooms. The team cleared three waves and lost to the final boss. Saved event records show all enemies at 0 HP at the end of each cleared wave. HP, cooldowns, and statuses persisted between rooms.
- Reviewed 20 primary/secondary menu captures, 13 instance-room captures, and 21 elemental/tower location captures. Corrected furnace intersection and three Blackrock camera/formation issues after rendering them in-game.
- Crowded status check: ten units, no overlapping label bounds.
- Four new instance packs and rebuilt spell pack passed PackDoctor integrity checks. Content/asset coverage passed: 58 packs, 46 model references, 560 skill icons, 78 source spells, 26 validated content schemas.

Reference: the user's supplied Summoners War battle image and Com2uS's official battle guide, https://summonerswar.com/en/skyarena/game . Searches also covered collection and menu reference images. No claim is made to a video walkthrough review.

## Local artifacts

- `godot/.godot/mono/temp/bin/Debug/ScrollsAndSlots.M0.dll`
- `godot/.godot/mono/temp/bin/Release/ScrollsAndSlots.M0.dll`
- `content/planning/authoring/activity-interiors.json` preserves the interior room coordinates; `scripts/author-activity-scenes.py` regenerates scenes and build requests.
- `_work/live-qa/deadmines-real-battle.jpg` shows the four rooms reached by actual combat.
- `_work/live-qa/rooms-corrected.jpg` shows the corrected foundry and Blackrock placements.
- `_work/live-qa/spell-review/` contains source-angle and complete variant contact sheets.
- `_work/live-qa/menu-final-1.jpg` through `menu-final-5.jpg` capture the twenty menus before the final suggestion-list overflow correction.
- `_work/live-qa/level8-full-battle.json` and the isolated `battle-feedback-fixtures/dungeon-level8.qa.json` retain real encounter evidence.

All gameplay testing used explicitly isolated local QA profiles. Normal player saves, the phone installation, and external servers/databases were not modified. These artifacts were verified locally; this pass does not claim phone validation.
