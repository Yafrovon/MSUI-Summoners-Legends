"""Quality rule 13: a spell wears the colours of the element of whoever casts it.

Two sources are judged for every pair of a spell and an element that uses it.
  drawn   the spell alone on black, sixteen moments. This is what the player sees, whatever made the colour.
  read    the final colour of every piece, material, spark, ground, lamp and overlay, without a window. It names the
          piece that is wrong and how its colour got past the palette, and it catches a lamp or an overlay on a fighter.
The colours come from godot/scripts/SpellColourProbe.cs. See docs/SPELL-COLOUR.md.

    python tools/roster-map/design/visuals/spell_colour.py read [KEY ...]             read without a window
    python tools/roster-map/design/visuals/spell_colour.py draw [KEY ...] --windows 3  draw it, three windows at most
    python tools/roster-map/design/visuals/spell_colour.py judge [KEY ...]            judge what was read and drawn
    python tools/roster-map/design/visuals/spell_colour.py show KEY                   what is wrong, piece by piece

judge writes spell-colour.psv, one row for each spell and element. verify_cast.py keeps a spell blocked until every
element that uses it has a row that passes for the code as it is now, and a person has looked at the picture and
written down the colours in spell-colour-looks.psv. A piece that keeps a colour of its own is listed with its reason
in spell-colour-exceptions.psv. A glowing piece is refused there.
"""
import argparse
import hashlib
import json
import os
import re
import sqlite3
import subprocess
import sys
import time
from collections import defaultdict
from functools import lru_cache
from pathlib import Path

ROOT = Path(__file__).resolve().parents[4]
HERE = Path(__file__).resolve().parent
HOME = ROOT/'_work/review/kept/Spellcraft/colour'
ELEMENTS = ('Fire', 'Water', 'Wind', 'Light', 'Dark')

# Where each element's colours lie on the wheel, from the palette table in docs/PRODUCT-SPEC.md and the two ramps in
# ElementTones.cs: (from, to, most saturation, most brightness, least saturation). A window with a limit is the element's pale or dull
# second colour: a pale sky in Light is right and a royal blue is not, a dull steel blue in Dark is right and ice is not. Crimson in Fire is
# strong, and a pale pink there is no flame.
WINDOWS = {
    'Fire':  [(352, 420, 1, 1), (334, 352, 1, 1, .5)],
    'Water': [(156, 249, 1, 1)],
    'Wind':  [(43, 172, 1, 1)],
    'Light': [(11, 64, 1, 1), (184, 220, .56, 1)],
    'Dark':  [(238, 348, 1, 1), (92, 146, 1, 1), (192, 238, .66, .72)],
}
# The element's own colours, as opposed to its second one. Fel green belongs in a Dark spell and may not be all of it.
MAIN = {
    'Fire':  [(332, 420)],
    'Water': [(156, 249)],
    'Wind':  [(43, 172)],
    'Light': [(11, 64)],
    'Dark':  [(238, 348)],
}


def belongs(element, h, s, v=0, windows=WINDOWS):
    """h in degrees, s and v from 0 to 1. Works on numbers and on arrays."""
    ok = False
    for window in windows[element]:
        a, b = window[:2]
        most, bright, least = (*window[2:], *(1, 1, 0)[len(window)-2:])
        inside = ((h >= a) & (h <= b)) | ((h+360 >= a) & (h+360 <= b))
        ok = ok | (inside & (s <= most) & (s >= least) & (v <= bright))
    return ok


def outside(element, h):
    """How many degrees a hue lies from the nearest colour of the element, whatever its strength."""
    import numpy as np
    best = np.full(np.shape(h), 360.)
    for a, b, *_ in WINDOWS[element]:
        middle, half = (a+b)/2, (b-a)/2
        best = np.minimum(best, np.maximum(0, np.abs((h-middle+180) % 360-180)-half))
    return best


def hsv(rgb):
    """Hue in degrees, saturation, value and chroma of an array whose last axis is r, g, b from 0 to 1."""
    import numpy as np
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    top, low = rgb.max(-1), rgb.min(-1)
    c = top-low
    d = np.where(c > 1e-6, c, 1)
    h = np.where(top == r, ((g-b)/d) % 6, np.where(top == g, (b-r)/d+2, (r-g)/d+4))*60
    return np.where(c > 1e-6, h, 0), np.where(top > 1e-6, c/np.maximum(top, 1e-6), 0), top, c


def file_name(key, element):
    return re.sub('[^A-Za-z0-9]+', '_', key)+'-'+element


# ── The spell as drawn ────────────────────────────────────────────────────
LIT = .10        # A point of the picture counts once its brightest channel passes this.
VIVID = .17      # Below this much colour a point reads as stone, bone, iron, wood or smoke.
FAR = 20         # Degrees past the element's last colour.


def drawn(path, element, excuse=()):
    """What share of the spell's colour is outside its element, over the whole cast and in its worst moment."""
    import numpy as np
    from PIL import Image
    sheet = np.asarray(Image.open(path).convert('RGB'), np.float32)/255
    frames = np.stack([sheet[y*108:(y+1)*108, x*192:(x+1)*192] for y in range(4) for x in range(4)])
    h, s, v, c = hsv(frames)
    lit = v > LIT
    vivid = lit & (c > VIVID)
    right = belongs(element, h, s, v)
    for hue in excuse:
        right = right | (np.abs((h-hue+180) % 360-180) < 14)
    main = belongs(element, h, s, v, MAIN)
    wrong = vivid & ~right
    # A colour from across the wheel is seen in smaller amounts than one just past the edge.
    far = wrong & (outside(element, h) > FAR)
    # Dark or dusty, and still plainly of another element: a violet pit in a Light spell.
    lean = lit & ~vivid & (s > .34) & (c > .055) & (outside(element, h) > FAR)
    points = lit.sum((1, 2))
    # A vivid point weighs its colour. A quiet one weighs a little, so a grey spell with one red bead is not "all red".
    weight = np.where(vivid, c, .06)*lit
    whole = float(weight.sum())
    if whole < 1:
        return dict(points=int(points.sum()), wrong=0., worst=0., spots=0, far=0., far_worst=0., far_spots=0, lean=0., colour=0., main=0., hues=[], stray=[], tones=0)
    each = (weight*wrong).sum((1, 2))/np.maximum(weight.sum((1, 2)), 1e-6)
    big = points >= max(25, points.max()*.2)
    each_far = (weight*far).sum((1, 2))/np.maximum(weight.sum((1, 2)), 1e-6)
    ring = np.histogram(h[vivid], 36, (0, 360), weights=c[vivid])[0]
    ring = ring/max(ring.sum(), 1e-6)
    stray = np.histogram(h[wrong], 36, (0, 360), weights=c[wrong])[0]
    stray = [int(i*10+5) for i in np.argsort(-stray)[:3] if stray[i] > .12*stray.sum()]
    # Tones: how much the vivid colours differ in hue, or in depth when they share a hue.
    tones = 0
    if vivid.sum() > 40:
        turn = np.exp(1j*np.deg2rad(h[vivid]))
        w = c[vivid]
        middle = np.angle((turn*w).sum())
        off = np.abs(np.angle(turn*np.exp(-1j*middle)))*180/np.pi
        order = np.argsort(off)
        spread = off[order][np.searchsorted(np.cumsum(w[order]), .8*w.sum())]
        depth = np.percentile(v[vivid], 90)-np.percentile(v[vivid], 10)
        pale = float(((lit & ~vivid & (v > .55)).sum())/max(1, lit.sum()))
        tones = float(spread/20+depth/.45+pale/.2)
    return dict(points=int(points.sum()), wrong=float((weight*wrong).sum()/whole),
                worst=float(each[big].max()) if big.any() else 0., spots=int(wrong.sum((1, 2)).max()),
                far=float((weight*far).sum()/whole), far_worst=float(each_far[big].max()) if big.any() else 0.,
                far_spots=int(far.sum((1, 2)).max()), lean=float(lean.sum()/max(1, lit.sum())), colour=float(vivid.sum()/max(1, lit.sum())),
                main=float((weight*(vivid & main)).sum()/max(float((weight*vivid).sum()), 1e-6)),
                hues=[int(i*10) for i in np.argsort(-ring)[:3] if ring[i] > .08], stray=stray, tones=round(tones, 2))


# ── The spell as read ─────────────────────────────────────────────────────
SHADERS = ROOT/'godot/shaders'
PLAIN = ('sculpt_solid', 'sculpt_glow', 'sculpt_mask')
ROUTES = {1: 'palette off for the whole spell', 2: 'palette off for this piece', 3: 'colour handed to the material',
          4: 'colour written in the shader file', 5: 'lamp, spark or native effect'}


@lru_cache(None)
def shader_code(name):
    path = SHADERS/(name+'.gdshader')
    if not path.is_file():
        return ''
    code = path.read_text('utf8')
    for more in re.findall(r'#include "([^"]+)"', code):
        inside = SHADERS/Path(more).name
        code += '\n'+inside.read_text('utf8') if inside.is_file() else ''
    return re.sub(r'//[^\n]*|/\*.*?\*/', '', code, flags=re.S)


@lru_cache(None)
def used(shader, name):
    """A colour a shader declares and never reads cannot be seen."""
    code = re.sub(r'\buniform\b[^;]*;', '', shader_code(shader))
    return not code or re.search(rf'\b{re.escape(name.split("~")[0])}\b', code) is not None


@lru_cache(None)
def fixed(shader):
    """The vivid colours written into a shader file. One that puts the element on last cannot let them out."""
    if 'elem_wear(ALBEDO' in shader_code(shader):
        return []
    code = re.sub(r'\buniform\b[^;]*;', '', shader_code(shader))
    out = set()
    for match in re.findall(r'vec3\(\s*(\d*\.?\d+)\s*,\s*(\d*\.?\d+)\s*,\s*(\d*\.?\d+)\s*\)', code):
        rgb = [float(x) for x in match]
        if all(x in (0, 1) for x in rgb):      # A step in a noise pattern and not a colour.
            continue
        top = max(rgb)
        if .12 < top <= 3 and top-min(rgb) > max(VIVID, .25*top):
            out.add(tuple(round(min(1, x/max(1, top)), 3) for x in rgb))
    return sorted(out)


def one(rgb):
    import colorsys
    top = max(max(rgb[:3]), 1)
    h, s, v = colorsys.rgb_to_hsv(*[max(0, x)/top for x in rgb[:3]])
    return h*360, s, v


def foreign(element, rgb):
    h, s, v = one(rgb)
    return s*v > VIVID and not bool(belongs(element, h, s, v))


def pieces_wrong(record):
    """Every colour in the spell that is outside the element, with the piece that carries it and its route."""
    found = {}
    for p in record['pieces']:
        shader, name = p['s'], re.sub(r'[\d/. ]+$', '', p['n'].split('@')[0]) or p['n']
        route = 5 if p['k'] in ('lamp', 'sparks') or shader.startswith('standard') else \
            (2 if p['nat'] else 1) if shader in PLAIN else 3
        for slot, rgb in p['c'].items():
            if shader not in PLAIN and shader != 'lamp' and not shader.startswith('standard') and not used(shader, slot):
                continue
            if not foreign(record['element'], rgb):
                continue
            key = (name, p['k'], shader, slot.split('~')[0], tuple(round(x, 2) for x in rgb[:3]), route)
            row = found.setdefault(key, [0, 0])
            row[0] += p['sum']
            row[1] += 1
        if shader not in PLAIN and shader != 'lamp':
            for rgb in fixed(shader):
                if foreign(record['element'], rgb):
                    row = found.setdefault((name, p['k'], shader, 'written in the file', tuple(round(x, 2) for x in rgb), 4), [0, 0])
                    row[0] += p['sum']
                    row[1] += 1
    return sorted(((v[0], v[1], *k) for k, v in found.items()), key=lambda r: -r[0])


def lamps_wrong(record):
    """Lamps that light the lawn and the party in a colour outside the element, as a share of all the lamplight."""
    lamps = [p for p in record['pieces'] if p['k'] == 'lamp']
    total = sum(p['sum'] for p in lamps)
    bad = sum(p['sum'] for p in lamps if foreign(record['element'], p['c'].get('light', [0, 0, 0])))
    return (bad/total if total else 0), bad


def overlays_wrong(record):
    """A tint laid over a fighter by the spell."""
    return [(p['n'], p['s'], slot, rgb, p['seen']) for p in record['pieces'] if p['k'] == 'overlay'
            for slot, rgb in p['c'].items() if p['seen'] > 1 and used(p['s'], slot) and foreign(record['element'], rgb)]


def readings(folder):
    out = {}
    # The newest run wins. By name read-9 would come after read-12.
    for path in sorted(Path(folder).glob('read-*.jsonl'), key=lambda p: int(p.stem[5:])):
        with path.open(encoding='utf8') as stream:
            for line in stream:
                r = json.loads(line)
                out[r['key'], r['element']] = r
    return out


# ── Which code a result belongs to ────────────────────────────────────────
SCRIPTS = ROOT/'godot/scripts'
MEMBER = re.compile(r'^    (?:(?:public|private|internal|static|readonly|sealed|partial|async|const|delegate|ref)\s+)*'
                    r'(?:[\w<>\[\],?.]+|\([^)\n]*\))\s+(\w+)\s*(?:<\w+>)?\s*[\(={;]|\b(?:class|record|struct|enum)\s+(\w+)', re.M)
TYPE = re.compile(r'^(?:public |internal |static |sealed |abstract |partial )*(?:class|record|struct|enum)\s+(\w+)', re.M)
CALL = re.compile(r'(?<![\w.])([A-Z]\w+)\s*(?=[\(.<;,)\]])')


@lru_cache(1)
def code_map():
    """For every spell file, the other files it really calls into. One edit then reopens the spells it can touch."""
    raw = {f.name: f.read_bytes() for f in SCRIPTS.glob('*.cs')}
    # Menus, maps and tours are WarGame and nothing else. They call spells and spells do not call them.
    raw = {n: b for n, b in raw.items() if set(TYPE.findall(b.decode('utf8'))) != {'WarGame'}}
    sums = {n: hashlib.sha256(b).hexdigest() for n, b in raw.items()}
    # Texts, keys and remarks are not calls.
    code = {n: re.sub(r'//[^\n]*|"(?:[^"\\\n]|\\.)*"', '""', b.decode('utf8')) for n, b in raw.items()}
    declared = defaultdict(set)
    for n, c in code.items():
        for m in MEMBER.finditer(c):
            declared[m[1] or m[2]].add(n)
    calls = {n: {f for w in set(CALL.findall(c)) & declared.keys() if n not in declared[w] for f in declared[w]}
             for n, c in code.items()}
    return sums, calls


def spell_homes(rows):
    return {Path(source.rsplit(':', 1)[0]).name for source in rows}


@lru_cache(None)
def reach(home, homes):
    """The spell files a spell file is built from, and every shared file those lead to."""
    _, calls = code_map()
    seen, todo = {home}, [home]
    while todo:
        at = todo.pop()
        for f in calls.get(at, ()):
            # The table that lists every spell leads everywhere, so a shared file never opens a door to a spell file.
            if f not in seen and (f not in homes or at in homes):
                seen.add(f)
                todo.append(f)
    return frozenset(seen)


@lru_cache(None)
def shader_sum(name):
    return hashlib.sha256(shader_code(name).encode()).hexdigest()


def stamp(home, homes, shaders):
    """Changes when anything changes that can colour this spell."""
    sums, _ = code_map()
    parts = [f'{n} {sums[n]}' for n in sorted(reach(home, homes)) if n in sums]
    parts += [f'{n} {shader_sum(n)}' for n in sorted(shaders) if shader_code(n)]
    return hashlib.sha256('\n'.join(parts).encode()).hexdigest()[:16]


# ── Lists kept by hand and by judge() ─────────────────────────────────────
RESULTS = ('key', 'element', 'stamp', 'result', 'why', 'wrong', 'worst', 'spots', 'main', 'tones', 'shaders', 'picture')
LOOKS = ('key', 'element', 'stamp', 'picture', 'colours', 'result')
EXCEPTIONS = ('key', 'piece', 'reason', 'real')


def table(path, fields):
    if not path.is_file():
        return []
    lines = path.read_text('utf8').splitlines()
    if not lines or tuple(lines[0].split('|')) != fields:
        raise ValueError(f'{path.name} header')
    out = []
    for line in lines[1:]:
        cells = line.split('|')
        if len(cells) != len(fields):
            raise ValueError(f'{path.name}: {line}')
        out.append(dict(zip(fields, cells)))
    return out


def exceptions(path=HERE/'spell-colour-exceptions.psv'):
    out = defaultdict(dict)
    for row in table(path, EXCEPTIONS):
        if not row['reason'].strip() or not row['real'].strip():
            raise ValueError(f"{row['key']} / {row['piece']}: an exception needs its reason and why it is no conjured thing")
        out[row['key']][row['piece']] = row
    return out


def glows(piece):
    """Light, sparks, lamps and any material with a glow of its own."""
    return piece['k'] != 'piece' or piece['s'] not in ('sculpt_solid', 'standard') or 'emission' in piece['c']


def excused(record, listed):
    """The hues of the pieces that keep a colour of their own. Refuses a piece that glows or that is not there."""
    hues = []
    for name in listed:
        own = [p for p in record['pieces'] if p['n'].split('@')[0] == name]
        if not own:
            raise ValueError(f"{record['key']}: no piece called {name}")
        if any(glows(p) for p in own):
            raise ValueError(f"{record['key']} / {name}: a glowing piece cannot be an exception")
        hues += [one(rgb)[0] for p in own for rgb in p['c'].values()]
    return hues


# ── The verdict ───────────────────────────────────────────────────────────
WHOLE = .08       # Share of the spell's colour, over the whole cast, that may lie outside the element.
MOMENT = .25      # The same for one moment, once at least SPOTS points of it are wrong.
SPOTS = 30        # Points of 192 by 108: a patch about 22 points wide on a 768 point screen.
ACROSS = .04      # The same two limits for a colour from across the wheel.
GLIMPSE = .12
DOTS = 10
PATCH = 40        # This many points of it are seen however big the rest of the spell is: a gong, a light under the feet.
LEAN = .10        # Share of the lit picture that is dark or dusty and plainly of another element.
TONES = 1.1       # Under this the whole spell is one flat wash.
COLOURLESS = .05  # Share of the lit picture that has any colour. White and grey alone wear no element, except Light.
LAMPS = .3


def judge(record, picture, listed=()):
    """(passes, why, numbers) for one spell in one element."""
    element = record['element']
    seen = drawn(picture, element, excused(record, listed))
    why = []
    if seen['points'] < 40:
        why.append('nothing to see, so nothing was checked')
    if (seen['wrong'] > WHOLE or seen['worst'] > MOMENT and seen['spots'] >= SPOTS
            or seen['far'] > ACROSS or seen['far_worst'] > GLIMPSE and seen['far_spots'] >= DOTS or seen['far_spots'] >= PATCH):
        blame = '; '.join(culprits(record, seen['stray'], listed))
        why.append(f"{round(100*seen['wrong'])}% of its colour is outside {element}, {round(100*seen['worst'])}% at its worst"+(f' ({blame})' if blame else ''))
    if seen['colour'] < COLOURLESS and element != 'Light' and seen['points'] >= 40:
        why.append(f'it is white and grey and wears no colour of {element}')
    if seen['lean'] > LEAN:
        why.append(f"{round(100*seen['lean'])}% of the picture is dark or dusty in another element's colour")
    if seen['tones'] < TONES and seen['points'] >= 40:
        why.append('one flat wash of a single colour')
    share, bad = lamps_wrong(record)
    if share > LAMPS and bad > 40:
        why.append(f'{round(100*share)}% of its lamplight is outside {element}')
    for name, shader, slot, rgb, _ in overlays_wrong(record)[:2]:
        why.append(f'it tints a fighter outside {element} ({shader} {slot})')
    return not why, why, seen


def apart(a, b):
    return abs((a-b+180) % 360-180)


def culprits(record, stray, listed=()):
    """The pieces whose colours match what is wrong in the picture, and the way each got past the palette."""
    out, had = [], set()
    for area, count, name, kind, shader, slot, rgb, route in pieces_wrong(record):
        if name in listed or stray and min(apart(one(rgb)[0], h) for h in stray) > 28 or (name, route) in had:
            continue
        had.add((name, route))
        out.append((route == 4, -area, f'{name}: {ROUTES[route]}'+(f' {shader}' if route in (3, 4) else '')))
    if not out and stray:
        # No colour given to any piece matches, so it is made inside a shader. Name the biggest pieces that have one.
        for p in sorted(record['pieces'], key=lambda p: -p['sum']):
            if shader_code(p['s']) and p['s'] not in PLAIN and p['s'] not in had:
                had.add(p['s'])
                out.append((True, -p['sum'], f"{p['n'].split('@')[0]}: made inside the shader file {p['s']}"))
    return [text for _, _, text in sorted(out)[:3]]


# ── The blocker verify_cast.py asks ───────────────────────────────────────
@lru_cache(1)
def judged(path=HERE/'spell-colour.psv'):
    return {(r['key'], r['element']): r for r in table(path, RESULTS)}


@lru_cache(1)
def looked(path=HERE/'spell-colour-looks.psv'):
    return {(r['key'], r['element']): r for r in table(path, LOOKS)}


def blocks(key, elements, home, homes, results=None, looks=None):
    """What keeps a spell from being ready. Empty only when it is right in every element that uses it."""
    results = judged() if results is None else results
    looks = looked() if looks is None else looks
    out = []
    for element in sorted(elements, key=ELEMENTS.index):
        row = results.get((key, element))
        if row is None:
            out.append(f'Rule 13: colours not checked in {element}')
            continue
        now = stamp(home, homes, [x for x in row['shaders'].split() if x])
        if row['stamp'] != now:
            out.append(f'Rule 13: the code changed since its colours were checked in {element}')
        elif row['result'] != 'Pass':
            out.append(f"Rule 13: wrong in {element}: {row['why']}")
        else:
            look = looks.get((key, element))
            if look is None or look['stamp'] != now or look['picture'] != row['picture'] or not look['colours'].strip():
                out.append(f'Rule 13: look at its picture in {element} and write down the colours')
            elif look['result'] != 'Pass':
                out.append(f"Rule 13: seen wrong in {element}: {look['colours']}")
    return out


# ── Running it ────────────────────────────────────────────────────────────
def pairs():
    """Every spell and every element that uses it: (key, tour key, element, source file)."""
    folder = os.environ.get('SPELLCRAFT_DIR')
    book = (Path(folder) if folder else ROOT/'outputs/roster-map')/'Spellcraft.sqlite'
    if not folder and not book.is_file():
        # Existing reviews may use an older, per-workspace output directory.
        matches = list((ROOT/'outputs').glob('*/Spellcraft.sqlite'))
        if len(matches) == 1:
            book = matches[0]
    if not book.is_file():
        raise FileNotFoundError('Set SPELLCRAFT_DIR to the directory containing Spellcraft.sqlite')
    with sqlite3.connect(book.resolve().as_uri()+'?mode=ro', uri=True) as db:
        tour = {k: (t, Path(s.rsplit(':', 1)[0]).name) for k, t, s in db.execute('select proposed_key,tour_key,source from review')}
        return sorted({(k, tour[k][0], e, tour[k][1]) for k, e in db.execute('select proposed_key,element from direction')})


def snapshot():
    files = [*SCRIPTS.glob('*.cs'), *SHADERS.glob('*.gdshader*')]
    return {f.name: hashlib.sha256(f.read_bytes()).hexdigest() for f in sorted(files)}


def open_windows():
    ask = ("Get-CimInstance Win32_Process -Filter \"Name like 'Godot%'\" | ? { $_.CommandLine -match [regex]::Escape($env:SPELLCRAFT_ROOT) -and "
           "$_.CommandLine -notmatch '--headless' -and $_.Name -notmatch 'console' } | measure | % Count")
    return int(subprocess.run(['powershell', '-NoProfile', '-Command', ask], env={**os.environ, 'SPELLCRAFT_ROOT': str(ROOT)}, capture_output=True, text=True, check=True).stdout.strip() or 0)


def play(wanted, folder, windows=0, workers=12):
    """Plays the pairs for the reader and says exactly which came back. Never opens a fourth window."""
    if windows and (windows > 3 or open_windows()+windows > 3):
        raise SystemExit('Refused: this project may have three game windows open at once and no more.')
    start = snapshot()
    game = ROOT/'godot/.godot/mono/temp/bin/Debug/ScrollsAndSlots.M0.dll'
    late = [f.name for f in SCRIPTS.glob('*.cs') if f.stat().st_mtime > game.stat().st_mtime]
    if late:
        raise SystemExit(f'Refused: build the game first. Newer than the build: {late[:4]}')
    ask = '. ./tools/common.ps1; Use-WorkspaceGodotUserDirectory; Resolve-GodotConsole; $env:APPDATA'
    godot, home = subprocess.run(['powershell', '-NoProfile', '-Command', ask], capture_output=True, text=True, cwd=ROOT).stdout.split('\n')[:2]
    env = dict(os.environ, APPDATA=home.strip())
    folder.mkdir(parents=True, exist_ok=True)
    slots = windows or workers
    size = max(1, min(190, -(-len(wanted)//slots)))
    jobs = []
    for number, element in enumerate(ELEMENTS):
        keys = [t for _, t, e, _ in wanted if e == element]
        jobs += [(number, keys[i:i+size]) for i in range(0, len(keys), size)]
    todo = sorted(jobs, key=lambda j: -len(j[1]))
    # Runs are numbered after the ones already there, so a second go never writes over the first.
    first = 1+max((int(p.stem[5:]) for p in folder.glob('read-*.jsonl')), default=-1)
    todo = [(first+i, *j) for i, j in enumerate(todo)]
    live, came, problems, began = [], set(), [], time.time()
    while todo or live:
        while todo and len(live) < slots:
            run, number, keys = todo.pop(0)
            log = folder/f'read-{run}.log'
            command = [godot.strip(), *([] if windows else ['--headless']), '--path', 'godot', '--position', '-32000,-32000',
                       '--resolution', '768x432', '--audio-driver', 'Dummy', '--disable-vsync', '--fixed-fps', '10',
                       '--log-file', str(log), '--', '--tour', 'sculpt', '--books', 'all', '--silent', 'yes',
                       '--element', str(number), '--colour-read', str(folder), '--colour-run', str(run), '--playlist', ','.join(keys)]
            live.append((run, number, keys, log, subprocess.Popen(command, cwd=ROOT, env=env, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)))
        for job in live[:]:
            run, number, keys, log, process = job
            if process.poll() is None:
                continue
            live.remove(job)
            # Windows that share one shader cache file say this and compile the shader themselves.
            text = re.sub(r'ERROR: Condition "br != variant_size".*\n', '', log.read_text('utf8', errors='replace'))
            came |= set(re.findall(r'^COLOUR READ (.+)\|(\w+)\|', text, re.M))
            faults = re.findall(r'.*(?:ERROR:|NONFINITE|Exception).*', text)
            if process.returncode or faults:
                problems.append((run, process.returncode, faults[:2]))
        time.sleep(.2)
    lost = [(t, e) for _, t, e, _ in wanted if (t, e) not in came or windows and not (folder/(file_name(t, e)+'.webp')).is_file()]
    same = snapshot() == start
    keep(folder, start, same and not lost and not problems, len(wanted) == len(pairs()))
    print(f'{len(wanted)-len(lost)} of {len(wanted)} pairs in {time.time()-began:.0f} s. Problems: {problems or "none"}. Missing: {lost[:5] or "none"}.'
          +('' if same else ' THE CODE CHANGED DURING THE RUN, so do not use it.'))
    return not lost and not problems and same


def keep(folder, code, sound, whole):
    """Notes which code the folder was made with. Doing a few spells again does not make the older ones beside them new."""
    path = folder/'code.json'
    if sound and (whole or not path.is_file()):
        path.write_text(json.dumps(code, indent=0), 'utf8')


def current(folder):
    """Raw readings are only worth judging while the code that made them is still the code."""
    path = folder/'code.json'
    return path.is_file() and json.loads(path.read_text('utf8')) == snapshot()


def judge_one(job):
    record, picture, listed = job
    return judge(record, picture, listed)


def judge_all(wanted, read, draw, workers=16):
    from concurrent.futures import ProcessPoolExecutor
    records, own = readings(read), exceptions()
    lost = [(t, e) for _, t, e, _ in wanted if (t, e) not in records or not (draw/(file_name(t, e)+'.webp')).is_file()]
    if lost:
        raise SystemExit(f'{len(lost)} pairs were not read and drawn: {lost[:5]}')
    homes = frozenset(h for *_, h in pairs())
    with ProcessPoolExecutor(workers) as pool:
        found = list(pool.map(judge_one, [(records[t, e], draw/(file_name(t, e)+'.webp'), tuple(own.get(k, ()))) for k, t, e, _ in wanted], chunksize=24))
    rows = []
    for (key, tour, element, home), (ok, why, seen) in zip(wanted, found):
        shaders = sorted({p['s'] for p in records[tour, element]['pieces'] if shader_code(p['s'])})
        rows.append(dict(key=key, element=element, stamp=stamp(home, homes, shaders), result='Pass' if ok else 'Fail',
                         why='. '.join(why).replace('|', '/'), wrong=f"{seen['wrong']:.3f}", worst=f"{seen['worst']:.3f}", spots=str(seen['spots']),
                         main=f"{seen['main']:.2f}", tones=f"{seen['tones']:.2f}", shaders=' '.join(shaders), picture=file_name(tour, element)+'.webp'))
    return rows


def write(rows, path=HERE/'spell-colour.psv'):
    kept = {(r['key'], r['element']): r for r in table(path, RESULTS)}
    kept.update({(r['key'], r['element']): r for r in rows})
    lines = ['|'.join(RESULTS), *('|'.join(kept[k][f] for f in RESULTS) for k in sorted(kept))]
    path.write_text('\n'.join(lines)+'\n', 'utf8')


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument('step', choices=['read', 'draw', 'judge', 'show'])
    parser.add_argument('keys', nargs='*')
    parser.add_argument('--windows', type=int, default=3)
    parser.add_argument('--read', type=Path, default=HOME/'read')
    parser.add_argument('--draw', type=Path, default=HOME/'draw')
    a = parser.parse_args()
    wanted = [p for p in pairs() if not a.keys or p[0] in a.keys or p[1] in a.keys]
    if not wanted:
        raise SystemExit('No such spell.')
    if a.step == 'read':
        raise SystemExit(not play(wanted, a.read))
    if a.step == 'draw':
        raise SystemExit(not play(wanted, a.draw, a.windows))
    if a.step == 'show':
        records = readings(a.read)
        for key, tour, element, _ in wanted:
            ok, why, seen = judge(records[tour, element], a.draw/(file_name(tour, element)+'.webp'), tuple(exceptions().get(key, ())))
            print(key, element, 'Pass' if ok else 'Fail', *why, {k: v for k, v in seen.items() if k != 'stray'})
            for area, count, name, kind, shader, slot, rgb, route in pieces_wrong(records[tour, element])[:12]:
                print(f'   {name} x{count} {shader} {slot}', '#%02x%02x%02x' % tuple(int(255*min(1, max(0, x))) for x in rgb), f'route {route}: {ROUTES[route]}')
        return
    if not current(a.read) or not current(a.draw):
        raise SystemExit('Refused: the code changed since these were read or drawn. Read and draw again.')
    rows = judge_all(wanted, a.read, a.draw)
    write(rows)
    bad = [r for r in rows if r['result'] != 'Pass']
    print(f"{len(rows)} pairs judged. {len(bad)} fail, {len(rows)-len(bad)} pass. Spells with a failing pair: {len({r['key'] for r in bad})} of {len({r['key'] for r in rows})}.")


if __name__ == '__main__':
    main()
