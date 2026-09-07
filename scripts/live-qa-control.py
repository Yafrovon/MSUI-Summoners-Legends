"""Drive the opt-in Godot QA adapter; only disposable _work/live-qa profiles.

The adapter dispatches real viewport mouse input for button clicks and emits
the regular control events for text/option edits. Captures are rendered frames.
"""
import argparse
import json
import time
from pathlib import Path

root = Path(__file__).resolve().parents[1]
parser = argparse.ArgumentParser()
parser.add_argument('action', choices=['inspect', 'click', 'select', 'fill', 'scroll'])
parser.add_argument('--text')
parser.add_argument('--path')
parser.add_argument('--x', type=float)
parser.add_argument('--y', type=float)
parser.add_argument('--index', type=int)
parser.add_argument('--value', type=int)
parser.add_argument('--submit', action='store_true')
parser.add_argument('--frames', type=int, default=12)
parser.add_argument('--control')
args = parser.parse_args()
meta = json.loads((root/'_work/live-qa/current.json').read_text(encoding='utf-8-sig'))
control = Path(args.control) if args.control else Path(meta['directory'])/'control'
control = control.resolve()
assert control.is_relative_to((root/'_work/live-qa').resolve()), 'QA directory outside workspace'
result_path, command_path = control/'result.json', control/'command.json'
previous = json.loads(result_path.read_text(encoding='utf-8-sig')) if result_path.exists() else {}
sequence = max(previous.get('sequence', 0), json.loads(command_path.read_text(encoding='utf-8-sig')).get('sequence', 0) if command_path.exists() else 0)+1
command = dict(sequence=sequence, action=args.action, frames=args.frames)
if args.action != 'inspect':
    types = {'click': ['Button', 'CheckButton', 'CheckBox'], 'select': ['OptionButton'], 'fill': ['LineEdit'], 'scroll': ['ScrollContainer']}[args.action]
    candidates = [c for c in previous.get('controls', []) if c['type'] in types
                  and (args.path is None or c['path'] == args.path)
                  and (args.x is None or abs(c['x']-args.x) < 2)
                  and (args.y is None or abs(c['y']-args.y) < 2)
                  and (args.action != 'click' or args.text is None or c['text'].startswith(args.text))]
    assert len(candidates) == 1, f'Ambiguous/missing observed control: {[(c["text"],c["x"],c["y"]) for c in candidates]}'
    assert not candidates[0]['disabled'], 'Observed control is disabled'
    command['path'] = candidates[0]['path']
for key in ['index', 'value', 'text', 'submit']:
    value = getattr(args, key)
    if value is not None: command[key] = value
temporary = command_path.with_suffix('.tmp')
temporary.write_text(json.dumps(command), encoding='utf-8')
temporary.replace(command_path)
deadline = time.monotonic()+45
while time.monotonic() < deadline:
    try:
        result = json.loads(result_path.read_text(encoding='utf-8-sig'))
        if result['sequence'] == sequence: break
    except (OSError, ValueError): pass
    time.sleep(.2)
else: raise TimeoutError('Game did not respond to live QA command')
(control/f'{sequence:04}.json').write_text(json.dumps(result, indent=2), encoding='utf-8')
profile = result.get('profile', {})
print(json.dumps({k:result.get(k) for k in ['sequence','view','failure','fatalError','worldReady','message','rendering','capture']}))
print(json.dumps({k:profile.get(k) for k in ['Gold','summons','gear','HomeZoneId','selected']}))
print('encounter:', {k:profile['encounter'].get(k) for k in ['ActivityId','ZoneId','Floor','Commands']} if profile.get('encounter') else None)
outcome=profile.get('outcome')
print('outcome:', {k:outcome.get(k) for k in ['EncounterId','Victory','Gold','Turns']} if outcome else None)
for item in result.get('controls', []):
    if item['type'] != 'Label' and 0 <= item['y'] < 720 and item['x'] < 1280:
        print(json.dumps({k:item.get(k) for k in ['path','type','text','disabled','x','y','options','selected']}))
if result.get('failure') or result.get('fatalError'): raise SystemExit(1)
