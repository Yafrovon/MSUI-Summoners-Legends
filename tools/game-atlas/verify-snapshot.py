"""Validate the exporter's Python canonical JSON hashes without rewriting its dump."""
import hashlib, json
from pathlib import Path
root=Path(__file__).resolve().parents[2]
data=root/'docs/data/game-atlas'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def digest(v): return hashlib.sha256(json.dumps(v,sort_keys=True).encode()).hexdigest()
stale=[]
for name,expected in read(data/'manifest.json')['rawContentHashes'].items():
    if digest(read(data/'raw'/name)) != expected:
        raise ValueError('Snapshot raw hash mismatch: '+name)
    current=root/'content'/name
    if not current.exists() or digest(read(current)) != expected: stale.append('content/'+name)
print(json.dumps(stale))
