# Summoner progression, scenario rewards and supply packs

The account now has a summoner level independent of character levels. The hub account card opens the rewards list, and victory results show summoner XP and level-ups. Victories across scenarios and activities award XP; world-boss expeditions also contribute. Losses, abandoned encounters and already-exhausted tower repeats award none. The initial cap is level 50.

Existing saves receive account XP credit for their recorded unique scenario clears. Already-completed zones remain eligible for the new completion rewards. This compatibility path does not rewrite the player save merely by loading it, or invent unrecorded repeat victories.

## Scenario and level rewards

Every enabled scenario has a separate, once-only completion reward for Normal, Hard and Heroic. Every stage in that zone/difficulty must be cleared. The scenario screen previews the reward and offers a claim button; the Milestones page lists all zone rewards too.

| Completion | Scrolls | Gear pack | Other rewards |
| --- | --- | --- | --- |
| Normal | 1 Mystical + 3 Recruitment | Scout: three 2–3★ Uncommon/Rare pieces | Gold and Aether Shards |
| Hard | 2 Mystical | Adventurer: three 3–4★ Rare/Epic pieces | More gold and Aether Shards |
| Heroic | 3 Mystical; +1 Legendary for tier 5+ zones | Champion: three 4–5★ Epic/Legendary pieces | Highest zone-completion gold and shards |

Gold scales as `(1,500 + 500 × zone tier) × difficulty multiplier`, with multipliers 1/2/3. Shards scale as `5 + 2 × zone tier + 10 × difficulty index`, with indices 0/1/2. Summoner milestones are at levels 2, 5, then every five levels through 50. Each grants gold, shards, scrolls and a gear pack; every tenth level also grants a Legendary Scroll. Rewards and exact contents are visible before claiming.

Gear rewards are stored as pack tokens until opened through **Shop → Supply Packs**. Opening requires three free inventory slots and atomically consumes one token and grants three pieces. It uses unlocked appearance patterns, preserves source set identity, and rolls stars/quality within the advertised pack range. A failed opening keeps the pack and its roll seed. The reveal shows all three awarded items.

## Shop options

The hourly shop continues to refresh four material/scroll offers and four actual gear pieces. One gear slot is reserved for an accessible starter weapon; the remaining slots explore the source catalogue. Daily and weekly offers retain their own stock and reset ledgers.

The new **Supply Packs** tab is unlimited and costs earned gold:

| Pack | Contents | Cost |
| --- | --- | ---: |
| Recruit Bundle | 5 Recruitment Scrolls | 6,000 gold |
| Worn Gear Satchel | Three 1–2★ Common/Uncommon gear pieces | 9,000 gold |
| Field Supplies | 3 Recruitment Scrolls + 5 Arcane Dust | 7,500 gold |
| Mystical Bundle | 3 Mystical Scrolls | 50,000 gold |

These have lower power/value than limited rewards and rotating deals. For example, three hourly Mystical Scrolls cost 36,000 gold versus 50,000 for the always-available bundle. The worn satchel's maximum unupgraded resale value is 300 gold, so repeated buying/selling cannot generate gold. Individual materials remain available through the Gold Merchant at the bottom of this tab.

## Intent references

The design adapts Summoners War's [first scenario-clear rewards](https://summonerswar.fandom.com/wiki/Scenario), [basic shop packages](https://summonerswar.fandom.com/wiki/Shop), [rotating rune shop](https://summonerswar.fandom.com/wiki/Magic_Shop), and [summoner-level achievement rewards](https://summonerswar.com/en/skyarena/news/list/4502). Pack prices, XP curve and reward quantities are authored for this game's earned-currency economy.

## Validation and Pixel delivery

Implementation tests pass: **291 total** (237 core, 23 format, 31 importer). New checks cover all zone/difficulty reward definitions, incomplete and duplicate claims, independent difficulty claims, legacy-save XP, active-encounter save compatibility, real battle XP, level thresholds/cap, unlimited purchases, deterministic pack results, capacity failures and appearance unlock gates. Debug and Release builds pass with zero warnings/errors.

Desktop live verification completed a zone claim, a three-wave victory awarding 48 summoner XP and advancing level 4 → 5, a level-five milestone claim, two consecutive Recruit Bundle purchases, drag scrolling and a three-item Scout Pack reveal. Captures and raw results are under `_work/live-qa/journey-20260906` and the desktop-session path recorded there.

Pixel 8 delivery completed and passed the device checks. The [delivery record](../builds/android/journey-20260906/delivery.json) verifies the installed APK hash against the final local build. Version **0.6.0**, version code **6**, includes the complete previous equipment/hub/combat update and these rewards. The asset bundle contains **24,893 verified files**. The update uses installation-in-place and retains player profiles and backups; phone QA uses only `files/live-qa/session.qa.json`.


On Pixel, the completed-zone claim added its advertised rewards; the account milestone claimed once; two Recruit Bundles added ten scrolls; dragging revealed the owned packs; opening a Scout Pack consumed one token and added three gear items. The ordinary player save and backup were verified byte-for-byte unchanged before and after these isolated tests. The QA instance was closed and the normal player launch restored.

The measured reward/shop screens reported 60 FPS with approximately 16.5 ms average frame times at the game's 1920×1080 viewport. The gear reveal measured 16.34 ms average; its rolling FPS counter included the transition/capture delay. These are device samples for the new flow, not a claim about every combat effect.

Reviewed captures: [Pixel zone reward](qa/journey-2026-09-06/pixel-zone-reward.png), [Pixel milestones](qa/journey-2026-09-06/pixel-milestones.png), [Pixel supply options](qa/journey-2026-09-06/pixel-supply-packs.png), [Pixel pack reveal](qa/journey-2026-09-06/pixel-gear-pack.png), [battle account level-up](qa/journey-2026-09-06/summoner-level-up.png).
