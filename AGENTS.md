# MSUI: Summoner's Legends

Read [the current product specification](docs/PRODUCT-SPEC.md) and
[delivery and verification](docs/VERIFICATION.md) before game work.
For a fresh checkout, packaging or a Git handoff, follow
[the install guide](INSTALL-AGENT.md). Keep the 23 original ability sheets,
launcher icon and their import settings under version control. Run
`python scripts/repository-guard.py --history` against the staged tree
before publication. Never stage local MPQ data or generated media.
The September HTML concept and desktop prototype describe older rules.
Keep decisions, provisional tuning and verified behavior distinct. Update
the relevant rule and its verification evidence as the game changes.

Before building or changing a spell, read the [basic quality rules for
sculpted spells](docs/PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells)
and add to them when a review yields a rule that applies beyond one spell.

Design for touch-first Android and PC together. Preserve saves during
schema changes. Keep player-provided client data and generated packs local.
Record simulation, screenshots and measured device performance separately.

Take as many QA captures as needed. Follow the [capture retention
guide](docs/VERIFICATION.md#capture-retention) for disposable frames and
preserve important evidence outside the cleanup folder.
