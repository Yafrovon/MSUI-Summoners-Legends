# Family atlas • version 1

For the new same-grade comparisons open **Legends-Cousins.html**. See the [reference guide](../../../docs/FAMILY-REFERENCES.md) for the builder, SQL and evidence rules. The family and member comparisons below describe the older atlas.

Open **Legends-150.html** locally. It starts with the 50 proposals, sorted by natural grade. Reset shows all 150. The left column gives the range across matching siblings on the fresh arena sample. A filter narrows the element buttons as well. Use the formula key under a member for the calculation order.

Open **Legends-150.sqlite** in a SQLite editor for the complete dataset. Preserve a master copy before recording proposals. The HTML is a snapshot. No player data, local client files or media are embedded.

See the [proposed grade changes](GRADE-PLAN.md) and [model reservations](model-plan.psv) with the [humanoid gear briefs](humanoid-gear.psv) before production. These override the original survey examples for art review. The current database retains the original grades. Run [grade-review.sql](grade-review.sql) against it for a session-only comparison.

For equippable families, check the [armor register](ARMOR.md) before admitting a new member. The registered items take precedence over early silhouette sketches.

For mixed natural stars see the [Scarlet design brief](SCARLET.md). The grade review script also creates temporary member and scroll views for the proposed lineup.

Run the [five-member role review](../../../docs/FAMILY-ROLES.md) before approving a kit. The exported build and role columns describe the existing snapshot. They cannot establish tactical variety on their own.

## Spellbook batches

Read [the combat design rules](books/README.md) and open Legends-Spellbooks.html. The default view covers batches 11–15. Choose the first 100 or the full 150 from the same selector. Use Compare five to see the role, skill, awakening and counter together. To regenerate all three editions, use the atlas and the latest named comparison export from the same roster. Run from the repository root.

```powershell
python tools/roster-map/design/books/build.py path/to/Legends-150.sqlite path/to/Legends-Cousins.sqlite
```

This replaces generated Legends-Spellbooks.html, Legends-Spellbooks.sqlite and Spellbook-batches/*.md beside the comparison export. Use `--out` to choose a different directory. The sources are read-only. The SQLite `books` view includes resolved forms. `review` summarizes coverage per batch. See `reference_spell` for the linked timing comparison and `trait` for passive and leader details.

Edit the batch files for signature rules and member jobs. Each row supplies the entire signature including its target. Keep the original book as evidence. Scarlet basics, second skills and scaling are in the builder. The first batch carries the Scarlet awakening deltas directly. Other explicit signature upgrades live in [awaken.psv](books/awaken.psv) or the row's awakening column, never both. The remaining rewards inherit from the atlas with individual [passive unlocks](books/traits.psv) for batches 11–15. The [sibling tests](books/trials.psv) in these batches are proposed experiments and are exported as family_trial. An inherited leader or passive is recorded separately from the active skills. A corresponding fourth slot is displayed only once.

## Awakened names

Open **Awakened-Names.html** beside **Legends-Cousins.html** after running [the comparison builder](../../../docs/FAMILY-REFERENCES.md#reading-and-maintaining-the-map). Search by family, Scarlet reference or personal name. Select a name for that member's comparison. Use `comparisons.awakened_name` for the proposed lineup in Legends-Cousins.sqlite. The original Legends-150 files remain historical.

The [playable register](../../../content/war/awakened-names.txt) feeds the game. The [expansion names](expansion.psv) and [two new Scarlet families](scarlet-names.psv) are proposals. Keep Fire, Water, Wind, Light, Dark in that order. [member_names.py](member_names.py) checks uniqueness across both rosters including the two reserves. The [original atlas names](atlas-v1-names.psv) are frozen migration data. The builder accepts those former names only for their original family and element and verifies the current name against its source. Re-export the live catalog before rebuilding after a name change.

## Decisions and limits

* 100 playable families retain their original indices, attacks, artwork keys and five elements. Member ID is five times the family index plus 0 through 4 for Fire, Water, Wind, Light and Dark. Slots here start at 1. The game indexes them from 0.
* The first 50 families from the expansion survey occupy planning indices 100–149. They add seven two-star, eighteen three-star, eighteen four-star and seven five-star families. Each has a distinct signature, five names, two second-skill paths, build and grade choices, an answer for the opponent and an awakening. Their stat budgets are estimates. Client availability is scouting information. No design member is in a summon pool or an arena sample.
* [current.psv](current.psv) names the intended job and comparison for existing families. [expansion.psv](expansion.psv) holds the proposed spellbooks in the same elemental order. Keep existing rows in place. The builds, second-skill choices, elemental additions and awakening assignments resolve in [catalog.py](catalog.py). Review the resolved element in the catalog when changing these shared rules.
* Read the [SWARFARM export](https://swarfarm.com/api/v2/monsters/) as a set of comparisons. Each family maps to one of 92 reference families, with an individual counterpart per element. Multiple families may share a role or silhouette. The matches are editorial and allow different grades, skills and stat types. The four additional comparisons link to official RAID champion pages in `raid_example`. Names from the other games stay in reference data.
* An example of the design direction is Dwarf Rifleman. A precision shot marks an enemy healer. A small interrupt precedes a heal if the target casts too soon. The opponent can cleanse the mark or wait. Core Hound instead guards a pair. Attack both wards to deny its retaliatory bite. These are experiments in different decisions a player can make.
* Performance is provisional. Use [verification](../../../docs/VERIFICATION.md#member-balance-and-family-atlas) for scope. Check focused teams, glyph and training extremes, opening order, actual hands-on play and other modes before setting a tier. Preserve niche uses and accessible counters at low grades. A good arena mean cannot excuse an incoherent build.

## Finding a member

`roster` joins family, member, awakened sheet stats, comparison and awakening. `stats` and `spellbook` hold both forms. `trait` includes leader scope and passive unlock. A named passive can also occupy a fourth slot. Count that effect once. `ability` stores the technique, target, rest, per-hit percentage, conditional execute power, effect and additions. A conditional design may specify several hits directly in the effect instead of a single unconditional number. Read the formula, effect and extra together. The catalog describes the rules. Combat execution still lives in Game.Core.

```sql
SELECT family, element, awakened_name, build, signature, sw_member
FROM roster WHERE status='Design' AND primary_stat='HP' ORDER BY stars, family, id;

SELECT form, slot, name, rule, target, cooldown, formula, effect, extra
FROM spellbook WHERE family='Murloc Tidecaller' AND element='Water'
ORDER BY form DESC, slot;

SELECT c.family, c.element, c.before_pct, c.after_pct, v.score_pct, v.band
FROM comparison c JOIN validation v USING(id)
WHERE v.band <> 'Middle' ORDER BY v.score_pct;
```

## Combat and tuning

The sheet value is calculated after gear and build bonuses. [balance.txt](../../../content/war/balance.txt) applies a percentage only to the declared stat and adds flat speed. A neutral cell is `100/0`. The initial estimate came from 192 paired lineups per member with seed 172901. With d equal to 46 minus the team score in percentage points, use round(100 + 0.35d) clamped to 94–111 and round(0.24d) clamped to −4 through +6, with a −3 minimum for Skirmisher. The center was the approximate midpoint of that fixed schedule. New samples are for review. Do not apply the estimate repeatedly.

| Pool | Rule |
|---|---|
| HP strike | Basic uses 35% ATK + 12% max HP + 5 per training. Heavy uses 18% max HP + 8 per training. |
| DEF strike | Basic uses 35% ATK + 150% DEF + 5 per training. Heavy uses 230% DEF + 8 per training. |
| ATK strike | Effective ATK. A Skirmisher's later strikes multiply by 0.55 + 0.0035 × current speed. |
| S | Support stock uses own max HP, 11 × DEF or 5 × ATK according to the primary stat. |
| R | Medic takes floor((3 × own max HP + 2 × recipient max HP) / 5). Warden uses own max HP. Priest uses floor(5 × effective ATK). |
| P | Per-strike power before the coefficient. Use the formula table for mitigation, crit, glance, resist and recovery. |

Example with a 7,600 HP Medic and a 20,000 HP ally. The recovery pool is 12,560 and a half-pool heal restores 6,280 before fatigue and missing HP limits. Fixed durations, percentage self-costs, revival thresholds and situational riders retain their named bases. A 100% attempt can still be resisted.

## Editing

Change proposals in `review`. Missing values keep the current tuning. Store qualitative notes there for either stage. The preview exporter validates the original file hash, names, IDs, elements, ranges and every original value. Only playable numeric proposals are exportable.

```sql
UPDATE review SET proposed_pct=106, proposed_speed=0, notes='Test one slower opener'
WHERE member_id=0;
SELECT * FROM pending;
```

From the repository root, substituting your paths, use a new output filename for each export.

```powershell
python tools/roster-map/design/propose.py Legends-150.sqlite balance.proposed.txt
git diff --no-index content/war/balance.txt balance.proposed.txt
python tools/roster-map/design/browse.py Legends-150.sqlite review.html
```

Review the diff before changing the source file. The preview does not update saves or apply edits to the game. For an ability change update the runtime rule, description and [catalog export](../LiveCatalog.cs) together, or the proposal sources for design families. Rebuild, rerun the arena samples and check both forms. Keep the previous SQLite file for notes and baseline data.

## Rebuilding the local report

Pass the previous SQLite file as `--baseline` to reuse its reference names, survey metadata, original control fights and notes. The old and new member identities must agree. A changed runtime tuning hash moves unapplied numeric proposals into the notes for review. The new combat results always come from fresh exports. A new comparison family outside the stored 92 requires the full export.

For an initial build without `--baseline`, keep the original `_work/family-survey/control.json` from the pre-change executable, survey `tables.json` and `_work/sw-index/index.json` reference snapshot. The control used the same trial command and seed as tuned. Do not replace it with a fresh run of the current executable.

```powershell
New-Item -ItemType Directory -Force _work/family-survey | Out-Null
dotnet build tools/roster-map/RosterMap.csproj -c Release
$tool = 'tools/roster-map/bin/Release/net9.0/RosterMap.dll'
dotnet $tool catalog > _work/family-survey/live.json
dotnet $tool trial 128 77581 > _work/family-survey/tuned.json
dotnet $tool trial 384 834257 > _work/family-survey/independent.json
python tools/roster-map/design/catalog.py next.sqlite --baseline Legends-150.sqlite
python tools/roster-map/design/browse.py next.sqlite next.html
dotnet test ScrollsAndSlots.sln
```
