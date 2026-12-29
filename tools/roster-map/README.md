# Roster comparison

See [design conclusions](../../docs/AWAKENING-MAP.md). Run from the repository root with .NET 9, Python 3.10+, Node and the workspace spreadsheet package `@oai/artifact-tool`. Everything under `_work/sw-index` and the output workbook stays local. The game does not load this tool or the reference data.

## Input snapshot

For a repeat of the same review, reuse the cached input pages. For a new review, save all pages of the public [SWARFARM v2 API](https://swarfarm.com/api/v2/) in a clean cache. Keep the old snapshot separately. Use the first response's count and page length to check the expected number of pages. The numbers below are for the 21 December 2026 sample. Fetch each endpoint until its next URL is null.

```powershell
New-Item -ItemType Directory -Force _work/sw-index | Out-Null
curl.exe -fsSL --retry 2 "https://swarfarm.com/api/v2/monsters/?page=[1-32]" -o "_work/sw-index/monsters-#1.json"
curl.exe -fsSL --retry 2 "https://swarfarm.com/api/v2/skills/?page=[1-55]" -o "_work/sw-index/skills-#1.json"
curl.exe -fsSL --retry 2 "https://swarfarm.com/api/v2/skill-effects/?page=[1-2]" -o "_work/sw-index/effects-#1.json"
dotnet run --project tools/roster-map/RosterMap.csproj -p:NuGetAudit=false -p:UseSharedCompilation=false > _work/sw-index/legends.json
python tools/roster-map/index.py
```

The console exporter uses a temporary, unequipped profile for every recruit. No save, pack or server is necessary. Keep build messages out of the JSON. The index checks record counts, IDs, first links, second coverage, category weights and review notes. It saves a SHA-256 manifest of source pages in `index.json`. Keep the sample date in the workbook aligned with acquisition when rerunning later.

## Review and export

Compare changed skill pairs to the public source when a hash fails. Write the tactical difference and choose a primary category in `strengthen.tsv`. The hash is the first 16 hex characters of SHA-256 over the UTF-8 encoding of Python's `json.dumps([before, after], sort_keys=True)`. Review the entire record before updating it. A changed effect tag alone can be a data correction. Review the local reach rules against Battle.cs when the game adds a move. Update the dated counts and exception notes in the workbook and design map on each refresh.

Run the spreadsheet builder from the cache so it resolves the workspace Node dependencies and keeps previews out of the source tree.

```powershell
Copy-Item tools/roster-map/workbook.mjs _work/sw-index/workbook.mjs -Force
Push-Location _work/sw-index
node --max-old-space-size=7750 workbook.mjs
Pop-Location
python tools/roster-map/verify.py
```

The builder writes to `outputs/roster-map/Awakening-Atlas.xlsx` and reports the local path. Inspect the saved previews. The independent verifier reads the exported XML without changing it, checks all data tabs for filters and frozen headers, rejects saved formula errors and compares the results with the normalized roster. Run it with the workbook path as an argument for another output directory. Summary formulas rely on fixed snapshot ranges. Regenerate the full index after a roster change.
