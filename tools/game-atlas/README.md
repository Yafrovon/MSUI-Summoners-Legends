# Local Game Atlas

Open [Game Atlas.html](dist/Game%20Atlas.html) in a desktop browser. It is a complete, self-contained page: all data, icons, scripts, and styles are embedded. It needs no server, installation, account, or internet connection. The project-root `Open Game Atlas.html` is a small shortcut to the same file.

The viewer includes item/currency and source browsers, reverse acquisition and consumption links, exact campaign formations and activity rooms, progression prerequisites, all summons and 560 ordered skill-up tracks, and coverage gaps. Search names, item IDs, original item entries, and skill names/IDs. Filters include source type, slots, chapter/tier, difficulty, floor, element, natural grade, acquisition, and identity provenance. Lists and edge groups are paginated.

The hypothetical campaign selector changes acquisition eligibility only in the page. Chapter details also allow an exact last-cleared stage per difficulty. The adapter ports `CampaignProgress.CanEnter` and `GearProgression.CanAcquire`; it never reads a player profile. Activity entry conditions that need team or floor history stay labeled rather than being guessed.

Gear controls show actual tables, including doubled two-handed stats. Combined-outcome calculations are opt-in and conditional on victory. Skill controls sum trained steps, cap chance at 100, account for awakening, and calculate healing before final HP rounding. Tower formations use the selected UTC month. Provisional world-boss and dynamic exclusive-roster rules are labeled explicitly.

## Build and verify

From the game repository root, with Node.js and Python 3 available:

```powershell
node tools/game-atlas/build.mjs
node --test tools/game-atlas/atlas.test.mjs
```

The build reads `docs/data/game-atlas` without modifying it, validates canonical raw JSON hashes and exact source-file hashes, checks every reverse index and icon, and emits both the standalone page and the multi-file application under `dist`. It labels an export whose authoritative snapshot differs from current game files. Never mix export versions. After an intentional game-data change, regenerate using `python scripts/export-game-atlas.py`, then build this viewer again.

Optional owner-operated local server:

```powershell
node tools/game-atlas/server.mjs
```

This serves only the built viewer and its fingerprinted snapshot at `http://127.0.0.1:4318`. It refuses changed or unrecognized data files. Set `ATLAS_PORT` to choose another port. No player profiles or other project directories are served. Runtime permissions still follow the owner's AGENTS.md rules; the standalone HTML avoids this requirement entirely.

Optional browser acceptance suite:

```powershell
node tools/game-atlas/browser.test.mjs
```

This requires Playwright and an installed Chrome. `ATLAS_NODE_MODULES` may point to a directory containing Playwright; the default is the bundled local Codex runtime. It launches an isolated headless test browser, opens only the standalone file, and closes that browser afterward. It checks desktop and 390px phone layouts, search, filters, source links, gear controls, skill controls, formations, coverage, every item and summon detail, and representative source kinds. Screenshots and machine-readable results are written to `qa`.

The client-derived icons and generated standalone page are for local owner review. They are not public-site assets. Source code remains separate from the immutable exported data; no game balance, saves, or runtime files are changed by building the atlas.
