"""Compile design sheets only. All input databases are opened read-only."""
from collections import Counter
from pathlib import Path
import argparse
import csv
import json
import sqlite3

HERE = Path(__file__).resolve().parent
COLORS = ['Fire', 'Water', 'Wind', 'Light', 'Dark']
FORMS = ['Base', 'Awakened']
TITLES = [
    'The monastery and the hunt', 'Early allies', 'Pack tactics', 'Magic and denial',
    'The wild frontier', 'Machines and monuments', 'Brood and herd', 'Curses and spirits',
    'Flights and roots', 'Night hunters', 'The high road', 'Heirs and oaths',
    'Devices and bargains', 'Seeds and signals', 'Bones and bonds',
]
SCARLET = {
    'Scarlet Inquisitor': ('Striker Medic Controller Protector Bruiser',
        ('Censure','75% chance of ATK down for 2 turns.'),
        'Accuse Absolution Accuse Absolution Accuse'),
    'Scarlet Commander': ('Bruiser Protector Vanguard Bruiser Vanguard',
        ('Mace Drill','75% chance of DEF break for 2 turns.'),
        'March Brace March Brace March'),
    'Scarlet Champion': ('Striker Vanguard Skirmisher Bruiser Striker',
        ('Axe Hook','70% chance of slow for 2 turns.'),
        'Shoulder_Check Split_Mail Split_Mail Shoulder_Check Split_Mail'),
}
SECONDS = {
    'Accuse': ('One foe','Remove one buff without damage.'),
    'Absolution': ('One ally','Cleanse one debuff and shield for 10% S for 2 turns.'),
    'March': ('One ally','Advance one ally by 25 bar and grant DEF up for 2 turns.'),
    'Brace': ('One ally','Shield for 18% S for 2 turns and grant immunity for 1 turn.'),
    'Shoulder Check': ('One foe','185% P. Attempt Stun at 80% for 1 turn.'),
    'Split Mail': ('One foe','190% P. Attempt DEF break at 80% for 2 turns.'),
}
# Job defaults apply only after the signature's explicit trigger and target tests.
PLAY = {
 'Burst': ('Commit when a damage window opens.', 'Shield or weaken the attacker before impact.'),
 'Finisher': ('Hold for lethal damage or the stated bonus.', 'Heal or guard the intended victim.'),
 'Guard': ('Cover the next enemy burst.', 'Strip protection or wait it out.'),
 'Breaker': ('Look for the removable defense first.', 'Delay the important ward until after the strip.'),
 'Disrupt': ('Prioritize a ready enemy signature.', 'Open with a basic or cleanse before the key action.'),
 'Bruiser': ('Trade hits with a durable enemy.', 'Use damage denial or concentrated fire.'),
 'Tempo': ('Change who gets the next meaningful action.', 'Slow the caster or protect the lead runner.'),
 'Control': ('Stop the next unprotected threat.', 'Lead with immunity and keep a second cleanser awake.'),
 'Cleanse': ('Wait for control or at least two harmful effects.', 'Force a cleanse before the dangerous debuff.'),
 'Peel': ('Pull pressure off the most vulnerable ally.', 'Use a second attacker or remove provoke.'),
 'Rescue': ('Save the ally at risk of dying first.', 'Bait the rescue and switch targets.'),
 'Sustain': ('Recover after meaningful damage.', 'Use Heal Block or finish the target before recovery.'),
 'Revival': ('Preserve the unit that can restore the fallen.', 'Use revival denial or threaten the caster first.'),
 'Pursuit': ('Follow the first opening with a kill.', 'Deny the trigger or protect the likely victim.'),
 'Counter': ('Invite the triggering action.', 'Bait the response with a low-cost action.'),
 'Setup': ('Act before the main damage dealer.', 'Strip the buff or cleanse the exposed target.'),
 'Denial': ('Act before the opposing support.', 'Delay the threatened skill until the effect expires.'),
 'Poison': ('Choose enemies that survive long enough to take ticks.', 'Cleanse before the next tick.'),
 'Interrupt': ('Mark the healer before it moves.', 'Spend a turn on a basic.'),
 'Heal denial': ('Mark the self-healer.', 'Hold recovery until the mark expires.'),
 'Boss damage': ('Prefer long single-target fights.', 'Break the wind-up or remove the enabling debuff.'),
}
# Resolve the inherited text to the actual form. The formula already contains
# the exported damage, shield and heal coefficients for the selected member.
def inherited_effect(s, gift):
    rule=s['rule']
    improved = '•' in gift
    effects = {
        'Rend': f"{100 if gift else 75}% ATK down for 2 turns.",
        'Spark': f"{85 if gift else 60}% slow for 2 turns.",
        'Hex': f"80% poison for {3 if gift else 2} turns.",
        'Fang': f"Gain {35 if gift else 22} bar.",
        'Sunder': ('100%' if 'always' in gift or '100%' in gift else '80%')+' DEF break for 2 turns.',
        'Rip': f"After hit two, 90% poison for {3 if improved else 2} turns and 80% slow for 2 turns.",
        'Strip': f"Strip one buff before striking. {100 if improved else 90}% DEF break for 2 turns.",
        'Hush': f"Extend existing non-control debuffs except bombs by 1 turn. Attempt buff block at {95 if improved else 80}% for 2 turns.",
        'Mark': f"{95 if improved else 80}% provoke for 1 turn and 75% ATK down for 2 turns.",
        'Plague': f"85% poison for {3 if improved else 2} turns and 75% Heal Block for 2 turns.",
        'Brand': f"90% Brand for {3 if improved else 2} turns. Target takes 25% more damage.",
        'Nova': f"{100 if 'chance' in gift else 75}% freeze for 1 turn.",
        'Web': f"75% Sleep for {2 if 'two turns' in gift else 1} turn(s) after damage.",
        'Dig': '75% provoke for 1 turn.',
        'Gust': f"75% slow for {2 if 'two turns' in gift else 1} turn(s). Remove {50 if '50%' in gift else 35} bar.",
        'Blight': f"75% Heal Block for {2 if 'two turns' in gift else 1} turn(s).",
        'Mend': f"Heal and grant regeneration for 2 turns. Immunity for {3 if 'three turns' in gift else 2} turns.",
        'Aegis': 'Guard the chosen other ally and shield it for 2 turns. Alone, shield self.',
        'Guard': 'Raise party DEF for 2 turns.',
        'Quicken': f"Reduce allied S2 and S3 rest by 1 except this skill. Advance bars by {20 if improved else 15}.",
        'Purify':'Cleanse each ally, then heal.',
        'Dazzle': f"90% blind for {3 if improved else 2} turns and transfer one eligible non-control debuff except bombs.",
    }
    detail = effects.get(rule,s['effect'].split(' / ')[0])
    if rule in ('Bash','Pounce') and 'stun' in detail:
        detail=detail.replace('stun','stun for 1 turn')
    if gift and ('also' in gift or gift.startswith(('Howl adds','Web removes','Guard adds'))) and gift not in detail:
        detail+=' '+gift
    if s['extra'] and s['extra']!=s['formula'] and rule not in ('Guard','Dig'):
        detail+=' '+s['extra']
    return detail.replace('1 turn(s)','1 turn').replace('2 turn(s)','2 turns')


SQL = """
CREATE TABLE member(
 name TEXT PRIMARY KEY COLLATE NOCASE, family TEXT, element TEXT, stars INTEGER, batch INTEGER,
 job TEXT, build TEXT, stat TEXT, power TEXT, stock TEXT, recovery TEXT,
 intent TEXT, play TEXT, answer TEXT, awakening TEXT, change TEXT, previous TEXT,
 reference TEXT, study TEXT, benchmark TEXT, score REAL, UNIQUE(family,element));
CREATE TABLE skill(
 member TEXT REFERENCES member, form TEXT, slot INTEGER, title TEXT, kind TEXT,
 target TEXT, rest INTEGER, formula TEXT, effect TEXT, rule TEXT, icon TEXT,
 PRIMARY KEY(member,form,slot));
CREATE TABLE reference_spell(member TEXT PRIMARY KEY REFERENCES member, source_id INTEGER,
 url TEXT, base_cd INTEGER, trained_cd INTEGER, area INTEGER, hits INTEGER, passive INTEGER);
CREATE TABLE trait(member TEXT REFERENCES member, kind TEXT, name TEXT, effect TEXT, unlock TEXT, scope TEXT);
CREATE TABLE family_trial(family TEXT PRIMARY KEY, trial TEXT NOT NULL CHECK(length(trim(trial))>0));
CREATE VIEW books AS SELECT m.*,s.* FROM member m JOIN skill s ON m.name=s.member;
CREATE VIEW review AS SELECT batch,count(DISTINCT family) families,count(*) members,
 count(DISTINCT job) jobs,count(DISTINCT title) signatures,
 sum(kind='Passive') passive_s3, count(DISTINCT awakening) reward_types
 FROM books WHERE form='Awakened' AND slot=3 GROUP BY batch;
"""


def read(path):
    with path.open(encoding='utf8') as f:
        return list(csv.DictReader(f, delimiter='|'))


def require(condition, why):
    if not condition:
        raise ValueError(why)


def add(db, table, *values):
    db.execute('INSERT INTO '+table+' VALUES('+','.join('?' for x in values)+')', values)


def bases(build):
    stat = ('HP' if build in ('Medic','Warden','Bruiser') else
            'DEF' if build in ('Vanguard','Protector') else 'ATK')
    power = {'HP':'18% max HP + 8 × rank','DEF':'230% effective DEF + 8 × rank',
             'ATK':'effective ATK'}[stat]
    if build == 'Skirmisher':
        power += ' × (0.55 + 0.0035 × current SPD)'
    stock = {'HP':'own max HP','DEF':'11 × DEF','ATK':'5 × ATK'}[stat]
    recovery = {'Medic':'60% own max HP + 40% recipient max HP',
                'Priest':'5 × effective ATK'}.get(build, stock)
    return stat, power, stock, recovery


def monastery(data, index, form, db, stat):
    name = data['name']
    _, (basic, effect), second = SCARLET[data['family']]
    move = second.split()[index].replace('_',' ')
    target, detail = SECONDS[move]
    first = data['awakening'].startswith(basic)
    strike = {'ATK':'ATK','HP':'35% ATK + 12% max HP + 5 × rank',
              'DEF':'35% ATK + 150% DEF + 5 × rank'}[stat]
    for slot, title, to, rest, formula, text in [
        (1,basic,'One foe',0,'125% of ('+strike+')',effect),
        (2,move,target,2,'See effect',detail),
    ]:
        if form == 'Awakened' and slot == (1 if first else 2):
            text += ' '+data['awakening']
        add(db,'skill',name,form,slot,title,'Active',to,rest,formula,text,title,None)


def inherit(db, data, form, prior, custom):
    name = data['name']
    for s in prior:
        if s['slot']==3 or s['form']!=('Base' if custom else form):
            continue
        rule = s['rule']
        upgraded = form=='Awakened' and not custom and s['slot']==data['gift_slot']
        detail = inherited_effect(s,data['gift'] if upgraded else '')
        add(db,'skill',name,form,s['slot'],s['name'],s['kind'],s['target'],s['cooldown'],
            s['formula'],detail,rule,s['icon'])


def build(db, source):
    db.executescript(SQL)
    for r in read(HERE/'trials.psv'):
        add(db,'family_trial',r['family'],r['trial'])
    upgrades = {r['name']:r['change'] for r in read(HERE/'awaken.psv')}
    traits = {r['member']:r for r in read(HERE/'traits.psv')}
    comparisons = {r['awakened_name']:dict(r) for r in source.execute("""
        SELECT c.*, a.focus, a.proposal, a.donor, a.donor_element, a.slot, a.spell, a.source spell_url,
        ref.name study_name, rs.slot study_slot, rs.name study_spell, rs.source study_url,
        t.pattern,t.trial FROM cmp.comparisons c JOIN cmp.anchors a USING(family)
        LEFT JOIN cmp.study t USING(family,element)
        LEFT JOIN cmp.reference_member ref ON ref.id=t.donor_id
        LEFT JOIN cmp.reference_spell rs ON rs.member_id=t.donor_id AND rs.skill_id=t.skill_id""")}
    timings = {r['source']:r for r in source.execute('SELECT * FROM cmp.reference_spell')}
    for batch in range(1,16):
        rows = read(HERE/f'batch-{batch:02}.psv')
        require(len(rows)==50 and len({x['family'] for x in rows})==10, f'Batch {batch}')
        for x in rows:
            family, color, name = x['family'],x['element'],x['name']
            c = comparisons.pop(name)
            require((family,color)==(c['family'],c['element']) and c['stars']==c['peer_stars'],name)
            i=c['atlas_id']
            legacy = source.execute('SELECT * FROM roster WHERE id=?',(i,)).fetchone()
            if legacy:
                require((family,color)==(legacy['family'],legacy['element']),name+' atlas drift')
            prior = list(source.execute('SELECT * FROM ability WHERE member_id=?',(i,)))
            idx = COLORS.index(color)
            scarlet = family in SCARLET
            build = SCARLET[family][0].split()[idx] if scarlet else legacy['build']
            stat, power, stock, recovery = bases(build)
            upgrade = upgrades.pop(name,None)
            if not scarlet and x['awakening']:
                require(not upgrade, name+' conflicting signature upgrades')
                upgrade = x['awakening']
            if scarlet:
                gift = x['awakening']
                category = 'Improve S1' if gift.startswith(SCARLET[family][1][0]) else 'Improve S2'
            elif upgrade:
                category,gift = 'Improve S3',upgrade
            else:
                category,gift = legacy['category'],legacy['improvement']
                x['gift_slot'] = source.execute('SELECT slot FROM awakening WHERE member_id=?',(i,)).fetchone()[0]
                x['gift'] = gift
            target, effect = x['target'],x['effect']
            kind = 'Passive' if target=='Passive' else 'Active'
            if batch > 10:
                require(category != 'Branch' and '. ' in x['play'], name+' incomplete review')
                if category == 'Passive':
                    trait = traits.pop(name)
                    gift = trait['name']+' • '+trait['effect']
            ai,answer=PLAY[x['job']]
            if x['play']:
                ai,_,answer=x['play'].partition('. ')
                ai+='.'
            if kind=='Passive':
                ai='Automatic. '+ai
            if c['study_name']:
                ref=f"{c['study_name']} S{c['study_slot']} · {c['study_spell']}"
                benchmark=c['pattern']+' Test plan · '+c['trial']
            else:
                ref=f"{c['donor']} S{c['slot']} · {c['spell']} (family)"
                benchmark=c['proposal']
            timing=timings[c['study_url'] or c['spell_url']]
            if timing['base_cd'] is not None:
                ref+=f" · reference rest {timing['base_cd']} → {timing['trained_cd']} trained"
            if timing['passive']:
                ref+=' · passive'
            add(db,'member',name,family,color,c['stars'],batch,x['job'],build,stat,power,stock,recovery,
                x['intent'],ai,answer,category,gift,legacy['signature'] if legacy else None,
                f"{c['peer']} · {c['peer_element']} {c['peer_family']} · {c['peer_stars']}★",ref,benchmark,c['atlas_score_pct'])
            add(db,'reference_spell',name,timing['skill_id'],timing['source'],timing['base_cd'],
                timing['trained_cd'],timing['area'],timing['hits'],timing['passive'])
            if not scarlet:
                fourth = {s['name'] for s in prior if s['slot']==4}
                for t in source.execute('SELECT * FROM trait WHERE member_id=?',(i,)):
                    if batch > 10 and t['kind']=='Passive' and t['unlock']=='Awakened':
                        require(category=='Passive',name+' unexpected passive')
                        add(db,'trait',name,'Passive',trait['name'],trait['effect'],'Awakened',t['scope'])
                    elif t['name'] not in fourth:
                        add(db,'trait',name,t['kind'],t['name'],t['effect'],t['unlock'],t['scope'])
            for form in FORMS:
                if scarlet:
                    monastery(x,idx,form,db,stat)
                else:
                    inherit(db,x,form,prior,upgrade)
                text=effect
                if form=='Awakened' and category in ('Branch','Improve S3'):
                    text+=' '+gift
                add(db,'skill',name,form,3,x['signature'],kind,target,int(x['rest']),
                    'See effect',text,x['signature'],None)
    require(not upgrades and not comparisons and not traits, 'Unassigned names, traits or upgrades')

def verify(db):
    for sql in [
        'SELECT family FROM member GROUP BY family HAVING count(*)<>5 OR count(distinct batch)<>1 OR count(distinct element)<>5 OR count(distinct job)<2',
        'SELECT family,form FROM books WHERE slot=1 GROUP BY family,form HAVING count(distinct title)<>1',
        'SELECT title FROM skill WHERE slot=3 AND (title IN (SELECT name FROM member) OR title IN (SELECT title FROM skill WHERE slot!=3))',
        'SELECT title FROM skill WHERE slot=3 AND form="Base" GROUP BY title HAVING count(*)>1',
        'SELECT effect FROM skill WHERE slot=3 GROUP BY form,effect HAVING count(*)>1',
        'SELECT member,form FROM skill GROUP BY member,form HAVING count(distinct title)<>count(*) OR count(*)<3',
        'SELECT member FROM skill WHERE rest<0 OR NOT length(effect) OR NOT length(target)',
        'SELECT member FROM skill WHERE slot=3 AND (effect GLOB "*None*" OR target="Original")',
        'SELECT name FROM member WHERE NOT length(answer) OR NOT length(change) OR NOT length(play)',
        'SELECT change FROM member WHERE batch>10 AND awakening="Passive" GROUP BY change HAVING count(*)<>1',
        'SELECT family FROM member WHERE batch>10 EXCEPT SELECT family FROM family_trial',
        'SELECT family FROM family_trial EXCEPT SELECT family FROM member WHERE batch>10',
        'SELECT name FROM trait WHERE member IN (SELECT name FROM member WHERE batch>10) AND kind="Passive" AND name IN (SELECT title FROM skill)',
        'SELECT t.member FROM trait t JOIN member m ON m.name=t.member WHERE m.batch>10 AND t.kind="Passive" AND t.unlock="Awakened" AND m.change<>(t.name || " • " || t.effect)',
        'SELECT family FROM books WHERE slot=3 AND form="Base" GROUP BY family HAVING count(distinct effect)<>5',
        'SELECT member FROM skill WHERE form="Awakened" AND slot IN (1,2,3) GROUP BY member HAVING count(*)<>3',
        'PRAGMA foreign_key_check',
    ]:
        bad=db.execute(sql).fetchall()
        require(not bad, sql+' '+str([tuple(r) for r in bad][:20]))
    for member in db.execute("SELECT * FROM member"):
        if member['stat']=='HP':
            require('max HP' in member['power'] and 'max HP' in member['stock'],member['name']+' HP')
        rows=db.execute('SELECT form,slot,effect,formula,rest FROM skill WHERE member=? ORDER BY slot',(member['name'],)).fetchall()
        diffs={r['slot'] for r in rows if r['form']=='Awakened' and
               any(b['form']=='Base' and tuple(b)[1:]!=tuple(r)[1:] and b['slot']==r['slot'] for b in rows)}
        category=member['awakening']
        if category in ('Leader','Passive'):
            require(not diffs and db.execute("SELECT 1 FROM trait WHERE member=? AND kind=? AND unlock='Awakened'",(member['name'],category)).fetchone(),member['name'])
        else:
            require(diffs=={3 if category=='Branch' else int(category[-1])},f"{member['name']} {category} {diffs}")
    require(db.execute('PRAGMA integrity_check').fetchone()[0]=='ok','Integrity')
    require(db.execute('SELECT count(*) FROM member').fetchone()[0]==750,'Member count')
    for form in FORMS:
        for key, expected in [('sleep',{'Agatha','Severine'}),('return the chosen ally',{'Lucienne'})]:
            actual={r[0] for r in db.execute('SELECT name FROM books WHERE family=? AND lower(effect) LIKE ? AND form=?',
                                    ('Scarlet Inquisitor','%'+key+'%',form))}
            require(actual==expected,key+' '+str(actual))
        require(db.execute("SELECT target FROM books WHERE name='Agatha' AND slot=3 AND form=?",(form,)).fetchone()[0]=='All foes','Agatha')
        require(db.execute("SELECT target FROM books WHERE name='Severine' AND slot=3 AND form=?",(form,)).fetchone()[0]=='One foe','Severine')
    for row in db.execute('SELECT * FROM review ORDER BY batch'):
        print(*row)
    print('Skills',db.execute('SELECT count(*) FROM skill').fetchone()[0])


def publish(db,dest):
    records=[]
    trials=dict(db.execute('SELECT family,trial FROM family_trial'))
    for row in db.execute("SELECT * FROM member ORDER BY rowid"):
        u=dict(row)
        u['trial']=trials.get(u['family'])
        u['skills']=[dict(s) for s in db.execute("SELECT * FROM skill WHERE member=? ORDER BY slot",(row['name'],))]
        u['url']=db.execute('SELECT url FROM reference_spell WHERE member=?',(row['name'],)).fetchone()[0]
        u['traits']=[dict(t) for t in db.execute("SELECT * FROM trait WHERE member=?",(row['name'],))]
        records.append(u)
    html=(HERE/'review.html').read_text(encoding='utf8')
    tests=read(HERE/'tests.psv')
    require([int(x['batch']) for x in tests]==list(range(1,16)),'Missing batch test')
    data=json.dumps([TITLES,records,tests],separators=(',',':'),ensure_ascii=False).replace('<',r'\u003c')
    dest.with_suffix('.html').write_text(html.replace('/*BOOKS*/',data),encoding='utf8')
    for ix in range(1,16):
        folder=dest.parent/'Spellbook-batches'
        folder.mkdir(exist_ok=True)
        rows=[u for u in records if u['batch']==ix]
        with (folder/f'{ix:02}.md').open('w',encoding='utf8') as f:
            def line(text):
                print(text+'\n',file=f)
            line(f"# {ix:02} · {TITLES[ix-1]}")
            line('Design proposal · not implemented or battle tested. See the accompanying Rules.md for shared conventions.')
            test=tests[ix-1]
            line('**Playtest** · '+test['case'])
            line('**Expected** · '+test['expected'])
            line('**Reject if** · '+test['reject'])
            for i,r in enumerate(rows):
                if i%5==0:
                    line('## '+r['family'])
                    line(r['intent'])
                    if r['trial']:
                        line('**Sibling playtest** · '+r['trial'])
                line(f"### {r['name']} · {r['element']} {r['stars']}★ · {r['job']}")
                line(f"{r['build']} · {r['stat']} · P = {r['power']} · S = {r['stock']} · R = {r['recovery']}")
                line(r['play']+' '+r['answer'])
                for s in r['skills']:
                    if s['form']=='Base':
                        line(f"**S{s['slot']} · {s['title']}** · {s['kind']} · {s['target']} · rest {s['rest']}  "
                             +chr(10)+(s['formula']+' · ' if s['formula'] not in ('See effect','Fixed effect',s['effect']) else '')+s['effect'])
                line(f"**Awakening · {r['awakening']}** · {r['change']}")
                for t in r['traits']:
                    line(' · '.join(str(x) for x in [t['kind'],t['name'],t['scope'],t['unlock'],t['effect']] if x))
                line(f"Comparison · {r['reference']} · [{r['study']}]({r['url']})")
                line(r['benchmark'])
    (folder/'Rules.md').write_bytes((HERE/'README.md').read_bytes())


def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('atlas',type=Path)
    p.add_argument('comparisons',type=Path)
    p.add_argument('--out',type=Path)
    args=p.parse_args()
    dest=(args.out or args.comparisons.parent)/'Legends-Spellbooks'
    require(dest.with_suffix('.sqlite').resolve() not in [args.atlas.resolve(),args.comparisons.resolve()],'Separate output required')
    db=sqlite3.connect(':memory:')
    db.row_factory=sqlite3.Row
    db.execute('PRAGMA foreign_keys=ON')
    with sqlite3.connect(args.atlas.resolve().as_uri()+'?mode=ro',uri=True) as src:
        src.row_factory=sqlite3.Row
        src.execute('ATTACH DATABASE ? AS cmp',(args.comparisons.resolve().as_uri()+'?mode=ro',))
        build(db,src)
    db.commit()
    verify(db)
    dest.parent.mkdir(parents=True,exist_ok=True)
    with sqlite3.connect(dest.with_suffix('.sqlite')) as out:
        db.backup(out)
    publish(db,dest)


if __name__=='__main__':
    main()
