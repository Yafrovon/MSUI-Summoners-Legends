"""Build an offline comparison. Requires the local SWARFARM cache and the original atlas."""
import argparse
import csv
import json
import sqlite3
from collections import defaultdict
from pathlib import Path
from member_names import register

HERE = Path(__file__).resolve().parent
COLORS = ['Fire', 'Water', 'Wind', 'Light', 'Dark']
PREMIUM = {
    ('Dwarf Rifleman', 'Wind'): 'Sniper Mk.I',
    ('Ogre Magus', 'Fire'): 'Twin Angels',
    ('Scarlet Commander', 'Light'): 'Paladin',
    ('Scarlet Commander', 'Dark'): 'Paladin',
}
# Only these reviewed tags are shown in turns. Other quantities have mixed units.
TURN_TAGS = {'Sleep', 'Freeze', 'Stun', 'Provoke', 'Silence', 'Oblivion',
             'Unrecoverable', 'Continuous DMG', 'Beneficial Effects Blocked',
             'Decrease DEF', 'Decrease ATK', 'Decrease ATK SPD', 'Brand'}

SCHEMA = """
CREATE TABLE reference_member(
 id INTEGER PRIMARY KEY, family TEXT, name TEXT, element TEXT, stars INTEGER,
 archetype TEXT, form TEXT, source TEXT);
CREATE TABLE reference_spell(
 member_id INTEGER REFERENCES reference_member, skill_id INTEGER, slot INTEGER,
 name TEXT, area INTEGER, passive INTEGER, hits INTEGER, base_cd INTEGER, trained_cd INTEGER,
 source TEXT, PRIMARY KEY(member_id,skill_id));
CREATE TABLE reference_effect(
 member_id INTEGER, skill_id INTEGER, effect TEXT, area INTEGER, self INTEGER,
 single_target INTEGER, chance_raw INTEGER, quantity_raw INTEGER, duration_turns INTEGER,
 on_crit INTEGER, on_death INTEGER, random INTEGER,
 FOREIGN KEY(member_id,skill_id) REFERENCES reference_spell);
CREATE TABLE arena39(
 member_id INTEGER PRIMARY KEY REFERENCES reference_member, win_pct REAL, play_pct REAL,
 ban_pct REAL, season INTEGER CHECK(season=39), source TEXT);
CREATE TABLE family_plan(
 family TEXT PRIMARY KEY, pool TEXT, default_stars INTEGER, focus TEXT, donor_id INTEGER,
 skill_id INTEGER, proposal TEXT, FOREIGN KEY(donor_id,skill_id) REFERENCES reference_spell);
CREATE TABLE member_plan(
 family TEXT REFERENCES family_plan, element TEXT, stars INTEGER, peer_id INTEGER REFERENCES reference_member,
 awakened_name TEXT NOT NULL UNIQUE COLLATE NOCASE, match TEXT, atlas_id INTEGER, atlas_status TEXT, atlas_signature TEXT, atlas_build TEXT,
 atlas_score_pct REAL, atlas_games INTEGER, atlas_band TEXT,
 PRIMARY KEY(family,element));
CREATE TABLE study(
 family TEXT, element TEXT, donor_id INTEGER, skill_id INTEGER, pattern TEXT, trial TEXT,
 PRIMARY KEY(family,element), FOREIGN KEY(family,element) REFERENCES member_plan,
 FOREIGN KEY(donor_id,skill_id) REFERENCES reference_spell);
CREATE VIEW anchors AS
 SELECT f.family, f.pool, f.default_stars, r.family peer_family, r.name donor, r.element donor_element,
 s.slot, s.name spell, f.focus, s.base_cd, s.trained_cd, s.passive, s.area, s.hits,
 f.proposal, s.source, f.donor_id, f.skill_id FROM family_plan f
 JOIN reference_member r ON r.id=f.donor_id
 JOIN reference_spell s ON s.member_id=r.id AND s.skill_id=f.skill_id;
CREATE VIEW comparisons AS
 SELECT m.*, r.family peer_family, r.name peer, r.element peer_element, r.stars peer_stars,
 r.archetype, r.source, a.win_pct, a.play_pct, a.ban_pct, a.season, a.source arena_url
 FROM member_plan m JOIN reference_member r ON m.peer_id=r.id
 LEFT JOIN arena39 a ON a.member_id=r.id;
"""


def require(ok, reason):
    if not ok:
        raise ValueError(reason)


def cached(root, key):
    result = {}
    for path in sorted(root.glob(key + '-*.json')):
        for row in json.loads(path.read_bytes())['results']:
            result[row['id']] = row
    require(result, f'Missing {key} in {root}')
    return result


def build(db, atlas, cache):
    db.executescript(SCHEMA)
    atlas.executescript((HERE / 'grade-review.sql').read_text(encoding='utf8'))
    monsters = cached(cache, 'monsters')
    skills = cached(cache, 'skills')
    by_family = defaultdict(list)
    for m in monsters.values():
        if m['obtainable'] and m['archetype'] != 'Material' and m['awaken_level'] == 0:
            by_family[m['name']].append(m)
    observations = {(o['name'], o['e'], o['stars']): o for o in
                    json.loads((HERE / 'arena39.json').read_bytes())}
    recorded = set()

    def record(base):
        unit = monsters[base['awakens_to']] if base['awakens_to'] else base
        uid = unit['id']
        if uid in recorded:
            return uid
        recorded.add(uid)
        name, grade, color = unit['name'], base['natural_stars'], base['element']
        db.execute('INSERT INTO reference_member VALUES(?,?,?,?,?,?,?,?)',
                   (uid, base['name'], name, color, grade, unit['archetype'],
                    'First' if unit != base else 'Base', unit['url']))
        obs = observations.pop((name, color, grade), None)
        if obs:
            db.execute('INSERT INTO arena39 VALUES(?,?,?,?,?,?)',
                       (uid, obs['win'], obs['play'], obs['ban'], obs['season'], obs['url']))
        for sid in unit['skills']:
            s = skills[sid]
            cd = s['cooltime']
            cut = sum(u['amount'] for u in s['upgrades'] if u['effect'] == 'Cooltime Turn -{0}')
            trained = cd - cut if cd is not None else None
            db.execute('INSERT INTO reference_spell VALUES(?,?,?,?,?,?,?,?,?,?)',
                       (uid, sid, s['slot'], s['name'], s['aoe'], s['passive'], s['hits'],
                        cd, trained, f'https://swarfarm.com/api/v2/skills/{sid}/'))
            for e in s['effects']:
                tag, q = e['effect']['name'], e['quantity']
                turns = q if tag in TURN_TAGS and q and 0 < q <= 5 else None
                db.execute('INSERT INTO reference_effect VALUES(?,?,?,?,?,?,?,?,?,?,?,?)',
                           (uid, sid, tag, e['aoe'], e['self_effect'], e['single_target'],
                            e['chance'], q, turns, e['on_crit'], e['on_death'], e['random']))
        return uid

    names = register()
    grades = dict(atlas.execute('SELECT name, proposed_stars FROM grade_review'))
    plan = defaultdict(dict)
    for family, color, default, grade, _ in atlas.execute('SELECT * FROM member_grade_review'):
        grades[family] = default
        plan[family][color] = grade
    baseline = {(r['family'], r['element']): tuple(r)[2:] for r in atlas.execute("""
        SELECT r.family,r.element,r.id,r.status,r.signature,r.build,v.score_pct,v.games,v.band
        FROM roster r LEFT JOIN validation v USING(id)""")}
    with (HERE / 'cousins.psv').open(encoding='utf8') as f:
        rows = list(csv.DictReader(f, delimiter='|'))
    require({r['family'] for r in rows} == grades.keys(), 'Incomplete family register')
    require({k[0] for k in names} == grades.keys(), 'Incomplete naming register')
    for row in rows:
        family, peer = row['family'], row['peer']
        default = grades[family]
        sid = int(row['source_skill'])
        donors = [m for m in by_family[peer] if m['element'] == row['source_element']
                  and m['natural_stars'] == default]
        require(len(donors) == 1, f'Check donor for {family}')
        donor = record(donors[0])
        require(db.execute('SELECT 1 FROM reference_effect WHERE member_id=? AND skill_id=? AND effect=?',
                           (donor, sid, row['effect'])).fetchone(), f'Check skill tag for {family}')
        db.execute('INSERT INTO family_plan VALUES(?,?,?,?,?,?,?)',
                   (family, 'Plan' if family in plan else 'Reserve', default,
                    row['effect'], donor, sid, row['legends_test']))
        if family not in plan:
            continue
        for color in COLORS:
            grade = plan[family][color]
            cohort = PREMIUM.get((family, color), peer)
            options = [m for m in by_family[cohort] if m['natural_stars'] == grade]
            require(options, f'No equal-grade peer for {family} {color}')
            # Prefer the pinned reference over an arbitrary sibling if color is unavailable.
            member = min(options, key=lambda m: (m['element'] != color,
                         m['element'] != row['source_element'], COLORS.index(m['element'])))
            reason = 'Premium peer' if cohort != peer else 'Same element'
            if member['element'] != color:
                reason = 'Different element'
            snapshot = baseline.get((family, color), (None, 'New proposal') + (None,) * 5)
            db.execute('INSERT INTO member_plan VALUES(?,?,?,?,?,?,?,?,?,?,?,?,?)',
                       (family, color, grade, record(member), names[family, color], reason, *snapshot))
    with (HERE / 'studies.psv').open(encoding='utf8') as f:
        for row in csv.DictReader(f, delimiter='|'):
            family, color = row['family'], row['element']
            sid = int(row['source_skill'])
            donors = db.execute("""
                SELECT r.id FROM reference_member r JOIN reference_spell s ON r.id=s.member_id
                WHERE s.skill_id=? AND r.stars=?""", (sid, plan[family][color])).fetchall()
            require(len(donors) == 1, f'Check study donor for {family} {color}')
            db.execute('INSERT INTO study VALUES(?,?,?,?,?,?)',
                       (family, color, donors[0][0], sid, row['pattern'], row['trial']))
    require(not observations, f'Unmatched RTA records {list(observations)}')
    require(len(plan) == 150 and all(set(v) == set(COLORS) for v in plan.values()), 'Roster coverage')
    require(not db.execute('SELECT 1 FROM comparisons WHERE stars<>peer_stars').fetchone(), 'Grade drift')
    require(db.execute('SELECT count(atlas_score_pct) FROM comparisons').fetchone()[0] == 500, 'Atlas drift')
    require(not db.execute('PRAGMA foreign_key_check').fetchall(), 'Invalid relationship')
    require(db.execute('PRAGMA integrity_check').fetchone()[0] == 'ok', 'Invalid database')


def write_names(db, path):
    groups = {}
    for row in db.execute("""SELECT family,element,awakened_name,stars,atlas_status,default_stars
                             FROM member_plan JOIN family_plan USING(family)"""):
        group = groups.setdefault(row['family'], {
            'family': row['family'], 'grade': row['default_stars'],
            'pool': 'Playable' if row['atlas_status'] == 'Playable' else 'Proposed',
            'members': [None] * len(COLORS),
        })
        group['members'][COLORS.index(row['element'])] = [row['awakened_name'], row['stars']]
    page = (HERE / 'names.html').read_text(encoding='utf8')
    data = json.dumps(list(groups.values()), ensure_ascii=False).replace('<', r'\u003c')
    path.write_text(page.replace('/*NAMES*/', data), encoding='utf8')


def write_page(db, path):
    def rows(sql):
        return [dict(r) for r in db.execute(sql)]

    page = (HERE / 'cousins.html').read_text(encoding='utf8')
    data = {
        'families': rows('SELECT * FROM anchors ORDER BY default_stars,family'),
        'members': rows('SELECT * FROM comparisons'),
        'spells': rows("""SELECT s.*,r.name donor,r.element color,r.family peer,
                group_concat(e.effect || coalesce(' '||e.duration_turns||'t',''), ' · ') tags
            FROM reference_spell s JOIN reference_member r ON r.id=s.member_id
            LEFT JOIN reference_effect e USING(member_id,skill_id)
            GROUP BY s.member_id,s.skill_id ORDER BY s.slot"""),
        'studies': rows('SELECT * FROM study'),
    }
    payload = json.dumps(data, ensure_ascii=False, separators=(',', ':')).replace('<', r'\u003c')
    path.write_text(page.replace('/*DATA*/', payload), encoding='utf8')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('atlas', type=Path)
    parser.add_argument('--cache', type=Path, default=Path('_work/sw-index'))
    parser.add_argument('--out', type=Path, help='Output directory, defaults to atlas folder')
    args = parser.parse_args()
    dest = (args.out or args.atlas.parent) / 'Legends-Cousins'
    require(dest.with_suffix('.sqlite').resolve() != args.atlas.resolve(), 'Choose a different source')
    with sqlite3.connect(args.atlas.resolve().as_uri() + '?mode=ro', uri=True) as atlas:
        atlas.row_factory = sqlite3.Row
        db = sqlite3.connect(':memory:')
        db.row_factory = sqlite3.Row
        db.execute('PRAGMA foreign_keys=ON')
        build(db, atlas, args.cache)
        db.commit()
    for query in ['SELECT match,count(*) FROM comparisons GROUP BY match',
                  'SELECT count(*),count(distinct peer_family) FROM anchors WHERE pool="Plan"',
                  'SELECT count(*) FROM arena39', 'SELECT count(*) FROM reference_spell']:
        print([tuple(r) for r in db.execute(query)])
    dest.parent.mkdir(parents=True, exist_ok=True)
    with sqlite3.connect(dest.with_suffix('.sqlite')) as output:
        db.backup(output)
    write_page(db, dest.with_suffix('.html'))
    write_names(db, dest.with_name('Awakened-Names.html'))


if __name__ == '__main__':
    main()
