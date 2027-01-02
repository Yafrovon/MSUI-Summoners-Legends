# Summoner's Legend

Every agent must read [the ongoing checklist](ONGOING_SPEC.md) before
starting work and check the result against it again before handoff. Identify
the relevant checklist IDs and any related screens or systems. At handoff,
report what was checked, what passed, and what remains unverified. Keep the
checklist current when decisions or status change. Link evidence for any
status change. Unrelated items stay open and do not expand the task.

Read [the current product specification](docs/PRODUCT-SPEC.md) and
[delivery and verification](docs/VERIFICATION.md) before game work.
For a fresh checkout, packaging or a Git handoff, follow
[the install guide](INSTALL-AGENT.md). Keep the 23 original ability sheets,
launcher icon and their import settings under version control. Run
`python scripts/repository-guard.py --history` against the staged tree
before publication. Never stage local MPQ data or generated media.
Distribute reviewed original art and audio through GitHub Releases. Only
the installer and checksums belong in Git. Exclude all client-derived
assets, raw takes, provider records, saves and local overrides from releases.
The September HTML concept and desktop prototype describe older rules.
Keep decisions, provisional tuning and verified behavior distinct. Update
the relevant rule and its verification evidence as the game changes.

Before campaign, journal, route, voice or cinematic work, read the
[campaign direction](docs/CAMPAIGN-DIRECTION.md) and the
[Northshire benchmark](docs/FIRST-CHAPTER.md#opening-treatment).
Use [The Open Hand](docs/OPEN-HAND.md) for the current ten regions.
Write each scene’s premise, incoming cause, connection to the main story,
staging and verification plan before producing it. Verify the rendered scene
and record corrections before extending the route.
Keep approved direction, working examples and open mysteries separate.
Treat the Last Muster boards as historical. Follow
[Directing a region](docs/STORYBOARD-SPEC.md#directing-a-region).
Check the complete story, faction access, travel and the actual paths actors
take through the environment. Use the [review plan](docs/VERIFICATION.md#campaign-rewrite)
at handoff.

Before building or changing a spell, read the [basic quality rules for
sculpted spells](docs/PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells)
and add to them when a review yields a rule that applies beyond one spell.
Use the [spell checklist](tools/roster-map/design/visuals/README.md#before-showing-a-spell)
as the verification procedure. Write the pass conditions before building.
Watch, listen, record each result, fix failures and run the check for the
current evidence before presenting a cast for player review. An unchecked
step blocks handoff. Keep internal readiness separate from player approval.

Design for touch-first Android and PC together. Preserve saves during
schema changes. Keep player-provided client data and generated packs local.
Record simulation, screenshots and measured device performance separately.

Take as many QA captures as needed. Follow the [capture retention
guide](docs/VERIFICATION.md#capture-retention) for disposable frames and
preserve important evidence outside the cleanup folder.
