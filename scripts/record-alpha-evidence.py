"""Record completed local build evidence; never run a game or read/write profiles."""
from datetime import datetime, timezone
import hashlib
import json
import re
from pathlib import Path

root = Path(__file__).resolve().parents[1]
logs = root / '_work/alpha-build-logs'
read = lambda name: json.loads((logs / name).read_text(encoding='utf-8-sig'))
mode, raid, pacing, inventory = [read(name + '.json') for name in ('mode', 'alpha', 'pacing', 'inventory')]
fingerprints = {data['contentFingerprint'] for data in (mode, raid, pacing, inventory)}
assert len(fingerprints) == 1, 'Audits are from different content builds'
assert not mode['coverage']['uncleared'], 'A mode has no tested clear'
tests = (logs / 'full-tests.log').read_text(encoding='utf-8-sig')
counts = re.findall(r'Passed:\s+(\d+),\s+Skipped:\s+0,\s+Total:\s+(\d+)', tests)
assert len(counts) == 3 and all(a == b for a, b in counts), 'Incomplete test evidence'
assert 'Verified 54 packs; 0 failed.' in (logs / 'all-packs.log').read_text(encoding='utf-8-sig')
artifacts = []
for configuration, log in [('Debug', 'godot-build.log'), ('Release', 'godot-release-build.log')]:
    text = (logs / log).read_text(encoding='utf-8-sig')
    assert '0 Warning(s)' in text and '0 Error(s)' in text, log
    path = root / f'godot/.godot/mono/temp/bin/{configuration}/ScrollsAndSlots.M0.dll'
    artifacts.append(dict(configuration=configuration, path=path.relative_to(root).as_posix(),
                          sha256=hashlib.sha256(path.read_bytes()).hexdigest(), bytes=path.stat().st_size))
report = dict(date=datetime.now(timezone.utc).date().isoformat(), status='built-alpha-candidate-live-qa-partial',
              contentFingerprint=fingerprints.pop(), testsPassed=sum(int(a) for a, _ in counts),
              packsVerified=54, modeCoverage=mode['coverage'], raidBattles=sum(r['trials'] for r in raid['raids']),
              pacingAssumptions=pacing['assumptions'], farmingHours=pacing['xpHours'],
              optimisticHoursWithGoldFeeding=pacing['optimisticHoursWithSurplusGoldFeeding'],
              artifacts=artifacts, runtimeAcceptance='Partial live QA completed on isolated profiles. See docs/LIVE-QA-2026-09-05.md; latest visual corrections await a permitted restart.')
(root / 'docs/alpha-build-evidence.json').write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
print(f'Recorded {report["testsPassed"]} tests, 54 packs and both build hashes.')
