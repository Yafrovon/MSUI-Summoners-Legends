# Alpha runtime acceptance

The build candidate is undergoing runtime review. Nico has explicitly authorized agents to launch, interact with, close and restart SuperUI-War local test instances using isolated QA profiles. Preserve normal player saves and unrelated processes; external server deployment/databases remain owner-only. Current results and the resolved historical approval-review blockage are recorded in [LIVE-QA-2026-09-05](LIVE-QA-2026-09-05.md).

Record the content fingerprint, build date, client source and hardware with each test. Current build evidence is in [IMPLEMENTATION-STATUS](IMPLEMENTATION-STATUS.md).

## Isolated QA setup

Two synthetic fixtures are available through an isolated-fixture command. It refuses a nonempty destination and never replaces an existing file. The endgame fixture grants every initial member at six-star/level-60, worn gear, materials/gold and unlocked content for the current rotation. It is for system inspection, not economy measurement.

Nico can run:

```powershell
dotnet tools/Game.Sim/bin/Debug/net9.0/ScrollsAndSlots.Game.Sim.dll --write-owner-qa content _work/owner-qa
.\tools\run-game.ps1 -ProfilePath _work/owner-qa/starter.qa.json
```

For endgame checks, Nico closes the previous game instance, then runs:

```powershell
.\tools\run-game.ps1 -ProfilePath _work/owner-qa/endgame.qa.json
```

Do not copy either fixture over `main.json`. For independent co-op peers, generate fixtures separately into new empty directories: each generation gets a unique profile identity. Do not run two processes against the same profile file. A later monthly rotation needs a newly generated fixture to pre-unlock that month's floors.

The normal production start is `.\tools\run-game.ps1`, using the existing `user://profiles/main.json`. The launcher redirects Godot's user directory under `_work/godot-user`. The optional `-ProfilePath` selects the fixture explicitly.

The fixture factory has already been validated in memory. Isolated QA files have since been generated and the starter fixture has been launched; see the live QA record.

## Acceptance checklist

| Area | Owner action | Required observation |
| --- | --- | --- |
| Startup | Open starter fixture, then production profile separately | Correct profile, no pack/content errors, no implicit reset |
| Battle controls/camera | Select skills then models; inspect cooldowns; switch handedness and all three cameras; restart | Readable unit names, model targeting and no top navigation; correct legal-target arrows; no accidental turns; saved layout/camera; readable framing |
| WoW presentation | Inspect title, service panels, dialogs and buttons | Actual FrameXML red-button/frame art, readable scaled UI, no placeholder world mistaken for a loaded pack |
| Two homes | Visit Northshire and Valley of Trials | Immediate travel, proper 3D environment, source service props, walking/selectable summons |
| Catalogue | Inspect all races, both sexes, representative elements and creature families | Correct authored names/models, separate mechanical families, no male model substituted for a female |
| Appearance | Change face/skin/hair/facial choices, cancel once, apply once, reopen | Natural body colors, valid choices, changes persist only on apply; stats/identity unchanged |
| Acquisition | Use ordinary, element, L&D, guaranteed, divination, exclusive, pieces and fusion flows | Costs/seed/ownership commit once, reveal matches acquired member, queued units can be claimed |
| Pity | Use endgame fixture's next eligible pull, then inspect subsequent pulls | Guaranteed grade at the configured threshold, pity resets correctly, no duplicate protection |
| Development | On a newly acquired low-grade unit, feed, train, awaken and evolve | Correct costs and names; same-family skill-up; no level reset/max-level prerequisite; protected/team units rejected as fodder |
| Collection / teams | Search, move units between active/storage, save/load teams, store one saved member | Order/leader preserved; missing or stored members produce a clear rejection; no equipment transfer |
| Equipment | Equip/remove body armor, head/shoulders, weapons, shield/focus, two-hander, cloak and tabard on both sexes of each supported race | Exactly one owner; correct proficiency; transparent edges and attachments; simple clothes when unequipped |
| Gear workshop | Filter/search/compare, upgrade +1 and milestone, gem/grind, suggest, bulk sell/salvage and buy back | Stats/costs/ownership correct, protected items safe, suggestions explain their score and do not auto-equip |
| Scenario | Use starter for normal progression; endgame fixture for regional sampling | Previous-stage/chapter gates, Normal/Hard/Heroic names, gradual accessory slots, distinct surveyed arenas |
| Battle | Manual skills/targets, auto/pause, three speeds, three target priorities, repeat/stop/abandon | Same tactical outcomes and valid turns, melee approach/return, source FX/sound, health/death/capture updates, no repeated rewards |
| Boss mechanics | Play each dungeon B1 and B10; six essence B10s | Giant counters, Dragon towers/DOT/rage, Lich barrier/capture/rescue, cleanseable delayed bombs and appropriate essence counters |
| Raid helpers | Run weak and developed parties across tiers | Visible finite helper grade/level/gear, ordinary AI and genuine failure; no player-dependent stat rescue |
| Arena | Choose opponents, inspect defense stats, fight manually/automatically | NPC 4v4, rating/W-L changes, persisted weekly reward claims |
| Trial | Enter early, middle, boss and final floors in both modes | Three waves, floor locks, no team changes inside a floor, changes allowed between floors; correct monthly track |
| World boss | Choose/suggest up to 20 eligible units, begin, reopen during expedition, collect | Correct saved roster, actual wait, 3D contribution sequence, stable score/result and exactly-once reward |
| Economy | Merchant rotation/stock, fixed vendors, craft, account upgrades and milestones | Correct currencies, no repeated claims, upgrade bonus applies once and hub presentation changes |
| Reopen / recovery | On a disposable fixture, reopen during an encounter and pending summon choice; exercise recovery on owner-created copies | Same reserved outcome, no reroll/refund exploit, explicit restore/new choice, rejected file preserved |
| Endurance | Repeats, many gear operations and home/scene changes for an extended session | No unbounded UI/log growth, stuck input, duplicate summons/rewards or accumulating scene objects |

Do not use the boosted fixture to claim the 80–120-hour pacing target. Measure that on a fresh production-style progression profile.

## Private co-op

On two or three independently controlled game instances with separate profile files:

1. Nico chooses Onyxia's Brood → Private co-op, a tier, and hosts a room.
2. Other owner-operated peers join the host IPv4 address on TCP port 28742 using the displayed room code.
3. Compare the ready party previews. Empty seats must show the fixed helper teams.
4. Start the raid; mix manual actions and auto turns across peers. Confirm the same wave, actor, health, phase and result on all peers.
5. Nico disconnects one peer through the UI. Confirm the advertised helper/AI continuation, then repeat with a clean reconnect/new room.
6. Repeat a completed round and confirm old round/action messages do not advance the new encounter or award another result.

The alpha transport is a private IPv4 room with room-code challenge authentication and bounded messages. It has no public matchmaking or TLS and is not a production internet service. No listener/network session was exercised by the agent. Do not expose the port publicly as part of this acceptance checklist.

## Performance record

Target: 1920×1080, 60fps. Record the active GPU, renderer, window/display scaling and power mode. The inspected reference laptop has an i7-12800H, RTX A2000 8GB Laptop GPU, Intel Iris Xe and about 48 GiB RAM.

Measure startup, both home scenes, a full active roster, collection and 10,000-item gear searches, a busy multi-hit battle, a raid and the world boss. Record average and worst frame time, memory trend and any visible hitch during atlas/scene loading. An isolated sub-millisecond/millisecond core benchmark does not establish 60fps.

## Report and source fixes

For each failure, capture the exact action, expected/actual behavior, content fingerprint, selected profile fixture and scene/activity. Attach an owner-created screenshot or log excerpt when useful. Battle diagnostics are bounded under the selected profile's diagnostics location; exclude private peer/profile data from public bug reports.

Keep a result for each checklist row: pass, fail with reproduction, or not tested. Runtime acceptance is complete only when the required rows have evidence and material failures have been fixed and retested. Source/build success alone does not close this gate.
