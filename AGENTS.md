# SuperUI-War source workflow

Read `docs/SOURCE-WORKFLOW.md` before changing authoring, imports, packaging or Git publishing.

- `content/` and `src/Game.Core/` are authoritative. `catalog/` is generated with `python scripts/game-catalog.py refresh`; check freshness before committing definitions or gameplay-code changes.
- Keep item, member, zone and activity IDs stable. Report save/replay compatibility changes explicitly.
- Never stage MPQs, raw DBCs, extracted textures/models/audio/fonts, compiled packs, screenshots, builds, databases, player profiles, credentials or machine-local configuration. They belong under ignored local paths. Run `python scripts/repository-guard.py` against the actual Git index before publishing; do not bypass the hooks to force assets through.
- Normal catalogue refresh must not regenerate or overwrite gameplay definitions. Full authoring is an intentional replacement operation; use it only when requested, and review the generated diff. Source equipment generation uses the committed metadata library, not the presence of files on a particular PC.
- Use `tools/configure-workspace.ps1` for local paths and dependency restore. No new absolute developer-machine paths in build/runtime defaults. Per-PC paths belong in ignored `_work/machine.json`.
- Source-only validation: `tools/check-source.ps1`. Asset changes also require the appropriate local pack rebuild and integrity checks. Do not claim a clean-machine or live-game result unless actually tested.
- Local SuperUI-War gameplay QA may use agent-owned instances and isolated profiles. Preserve normal saves and unrelated processes. Server build/install/deployment, process/service control and database/worldstate restore remain owner-operated; this project workflow performs none of those actions.

Do not include client-derived assets in a GitHub release merely because the repository is private. Ship source and metadata; users extract and compile from their own local client data.
