"""Compile a designer's SQLite file. Input data stays outside the shipped game."""
import argparse, csv, hashlib, json, sqlite3
from pathlib import Path
from member_names import original_names, register

here=Path(__file__).resolve().parent
work=Path('_work/family-survey')
elements=['Fire','Water','Wind','Light','Dark']
forms=['Base','Awakened']
fields=['Max','Atk','Def','Speed','Crit','Damage','Accuracy','Resist']
builds=dict(A='Striker',S='Striker',K='Skirmisher',B='Bruiser',V='Vanguard',C='Controller',
            M='Medic',W='Warden',H='Priest',P='Protector')
def load(path):
    return json.loads(Path(path).read_text(encoding='utf-8-sig'))
def read(name):
    with (here/(name+'.psv')).open(encoding='utf8') as stream:
        return list(csv.DictReader(stream,delimiter='|'))
def primary(b):
    if b in ('Vanguard','Protector'):return 'DEF'
    if b in ('Bruiser','Warden','Medic'):return 'HP'
    return 'ATK'
def stats(k,e,role,b,pct,spd,aw):
    # Independent, naked six-star L60 calculation cross-checked against Game.Core.
    factor=118+15*aw
    hp=(6020+950*(role=='Guard'))*factor//100
    atk=1200*factor*(115 if role in ('Mage','Hunter') else 100)//10000
    defense=530*factor//100
    if b in ('Warden','Bruiser'):hp+=hp//10
    if b=='Priest':atk+=atk//10
    if b in ('Vanguard','Protector'):defense+=defense//10
    raw=[hp,atk,defense,98+k*7%17+5*(e=='Wind')+8*(b=='Skirmisher')+spd,15,50,
         20*(b=='Controller'),15+15*(b=='Medic')]
    i=['HP','ATK','DEF'].index(primary(b))
    raw[i]=raw[i]*pct//100
    return raw

math={
 'ATK':('effective ATK','Standard attack power'),
 'HP':('0.18 × caster max HP + 8 × training','Heavy HP attack'),
 'Vital':('0.35 × effective ATK + 0.12 × caster max HP + 5 × training','HP basic'),
 'DEF':('2.30 × effective DEF + 8 × training','Heavy DEF attack'),
 'Guard':('0.35 × effective ATK + 1.50 × effective DEF + 5 × training','DEF basic'),
 'Speed':('effective ATK × (0.55 + 0.0035 × current SPD)','Speed attack'),
 'R':('Warden = max HP. Medic = floor((3 × own max HP + 2 × recipient max HP) / 5). Priest = floor(5 × effective ATK).','Heal pool by build'),
 'S':('HP = own max HP. DEF = 11 × DEF. ATK = 5 × ATK. Use sheet values before temporary effects.','Support pool by primary stat'),
 'P':('Use the row’s strike expression. Standard damage rules apply to each separate hit.','Strike pool'),
 'Effective':('ATK × 1.5 if Power × 0.55 if Weak. DEF × 1.6 if Guard × 0.35 if Break.','Apply active modifiers only. Rank in a skill expression means training.'),
 'Strike':('floor(P × per-hit % / 100 × hit type × 450 / (450 + effective target DEF) × [0.94, 1.06))','Before immunity, minimum, fatigue, riders, sharing and shields'),
 'Hit':('Crit = 1 + (crit damage + 30 if Fury) / 100. Glance = 0.65. Crush = 1.3. Normal = 1.','Mutually exclusive'),
 'Attack':('ATK × 1.5 if Power × 0.55 if Weak','Effective ATK'),
 'Defense':('DEF × 1.6 if Guard × 0.35 if Break','Effective DEF'),
 'Pace':('max(1, floor(SPD × (130 if haste else 100) / (140 if slow else 100)))','Current SPD'),
 'Resist':('After activation: clamp(target resistance - caster accuracy, 15, 100)% resist. Glance, immunity and boss exceptions apply.','Harmful effects'),
 'Recovery':('min(missing HP, floor(amount × (10 - fatigue) / 10)). Heal Block = 0.','Effective healing'),
 'Growth':('G = 100 + 3 × current stars + 15 if awakened. Scale(x,p) = floor(x × G × (100+p) / 10000).','Allies only. L = level. t = training.'),
 'MaxHP':('Scale(620 + 90L + (Guard family ? 230 + 12L : 0), HP% + 15 per Fortitude) + flat HP','Add 10% for Bruiser/Warden then HP tuning'),
 'SheetATK':('Scale(120 + 18L + 8t, ATK% + 35 per Wrath + 15 for Hunter/Mage family) + flat ATK','Add 10% for Priest then ATK tuning'),
 'SheetDEF':('Scale(50 + 8L, DEF% + 15 per Bulwark) + flat DEF','Add 10% for Vanguard/Protector then DEF tuning'),
 'SheetSPD':('98 + (7 × family id mod 17) + flat speed + 25 per Haste + 5 Wind + 8 Skirmisher + speed_adjust','Only apply relevant bonuses'),
 'Tuning':('floor(primary sheet stat × primary_pct / 100). Only touch the declared stat.','After build and before battle leader effects'),
 'Secondary':('Crit 15 + 12 per Precision. Crit damage 50 + 40 per Ruin. ACC 20 Controller + 20 per Insight. RES 15 + 15 Medic + 20 per Resolve. Add glyph values.','Points'),
}
def power(b,slot):
    return {'DEF':'Guard' if slot==1 else 'DEF','HP':'Vital' if slot==1 else 'HP'}.get(primary(b),
        'Speed' if b=='Skirmisher' and slot>1 else 'ATK')
def insert(db,table,*row):
    db.execute('INSERT INTO '+table+' VALUES ('+','.join('?' for _ in row)+')',row)
def ability(db,i,form,s):
    expr=s['basis'] if s['power'] else ''
    if expr:
        expr=f"{s['hits']} × {s['power']}% of ({expr})"
        if s['execute']:expr+=f" or {s['execute']}% below half HP"
    extra=s['utility']
    if not expr:expr=extra or (s['effect'] if s['slot']==4 else 'Fixed effect')
    insert(db,'ability',i,form,s['slot'],s['name'],s['rule'],s['kind'],s['target'],s['cd'],s['hits'],
           s['power'],s['execute'] or None,s['stat'] or None,expr,s['effect'],extra,s.get('icon'))
def live_member(db,x,peer):
    i=x['id']
    insert(db,'member',i,x['k'],x['element'],x['name'],x['role'],x['build'],x['primary'],x['bonus'],x['spd'],peer)
    insert(db,'trait',i,'Leader',x['leader'],f"{x['stat']} +{x['amount']}%",'Base',x['scope'],x['stat'],x['amount'])
    if x['passive']:insert(db,'trait',i,'Passive',x['passive'],x['trigger'],'Base',None,None,None)
    insert(db,'awakening',i,'Improve S'+str(x['giftSlot']),x['giftSlot'],x['gift'])
    for aw,form in enumerate(forms):
        t=x['after' if aw else 'before']
        arr=[t[z] for z in fields]
        assert arr==stats(x['k'],x['element'],x['familyRole'],x['build'],x['bonus'],x['spd'],aw),i
        insert(db,'stats',i,form,*arr)
        for s in t['skills']:
            s=s.copy()
            if aw and s['slot']==x['giftSlot'] and s['effect']==x['before']['skills'][s['slot']-1]['effect']:
                s['effect']+=' / '+x['gift']
            ability(db,i,form,s)

# Five options in each row give each sibling a tactical choice. Variants are
# distributed in the authored order below, independently of stat and S2.
offense=[
 ('Cauterize','On the first damaged foe attempt 1 turn of heal block at 75%.'),
 ('Undertow','Reduce the main target’s bar by 15% after damage.'),
 ('Pursuit','If a target was already slowed, gain 20% bar once.'),
 ('Breach','Strip one buff from the primary enemy before the first hit.'),
 ('Brand','After damage attempt a 1-turn brand on the primary target at 65%.'),
 ('Fracture','After damage attempt 1 turn of DEF break on the primary target at 70%.'),
 ('Predator','Against a primary target below 35% HP add one 55% P hit. No extra triggers.'),
 ('Reprisal','If hit since the previous turn, shield self for 11% S for 2 turns.'),
 ('Blind','After the hit attempt 1 turn of glancing on the primary target at 80%.'),
 ('Siphon','Restore 12% of actual HP damage to the lowest-health ally.')]
support=[
 ('Ember','Give the lowest HP ally ATK up for 1 turn.'),
 ('Wash','Remove one debuff from the lowest HP ally before the main effect.'),
 ('Tailwind','Advance the slowest living ally by 18% bar.'),
 ('Sanctuary','Shield the lowest HP ally for 10% S for 2 turns.'),
 ('Reprieve','If an ally is below 30% HP, restore 8% S to it once.'),
 ('Bulwark','Give the lowest HP ally DEF up for 1 turn.'),
 ('Momentum','If the party has no debuffs, gain 15% bar.'),
 ('Clarity','The fastest ally gains crit rate for 1 turn.'),
 ('Bloom','Grant one turn of regeneration to the lowest HP ally.'),
 ('Safeguard','Give the ally with the most debuffs immunity for 1 turn.')]
# Build-independent paths, including one use per trigger for passives.
patterns=['00101','01011','01100','10110','10001','11001','00110','01010']
boosts={'Sunder':'DEF break chance rises from 80% to 100%.','Rend':'Attack reduction chance rises from 75% to 100%.',
        'Fang':'Gain 35% bar instead of 22%.','Spark':'Slow chance rises from 60% to 85%.','Hex':'Poison lasts three turns instead of two.'}
def draft(db,x,k,e,peer,skills):
    j=elements.index(e)
    i=k*5+j
    b=builds[x['builds'][j]]
    branch=int(x['branch'])-1
    option='ab'[int(patterns[branch][j])]
    role=x['role']
    assert (role=='Healer')==(b in ('Priest','Medic','Warden'))
    assert int(x['stars'])>=4 or x['rule_'+option]!='Aegis'
    # Provisional starter budgets. No arena observations exist for drafts.
    pct={'Guard':101,'Hunter':102,'Mage':100,'Hex':99,'Support':100,'Healer':98}[role]
    spd={'Guard':-1,'Support':2,'Hunter':1,'Hex':0,'Mage':0,'Healer':0}[role]
    insert(db,'member',i,k,e,x['names'].split()[j],role,b,primary(b),pct,spd,peer)
    mode=x['pattern']
    options=offense if mode in ('snipe','cleave','fork') else support
    mod,addition=options[(branch+j*3)%len(options)]
    sig=x['signature']
    # Every family includes the signature from its first battle. Awakening can
    # unlock the secondary effect, strengthen an earlier slot or grant a trait.
    unlock=['Branch','Improve S1','Passive','Leader','Branch','Improve S2','Branch','Passive'][(branch+j*5)%8]
    if x['kind']=='Passive' and unlock=='Passive':unlock='Branch'
    family_lead={'Guard':('DEF',16),'Hunter':('ATK',15),'Mage':('ATK',15),'Hex':('SPD',8),'Healer':('HP',17),'Support':('SPD',8)}
    if unlock=='Leader' or j==branch%5:
        stat,amount=family_lead[role]
        scope=['Campaign','Dungeon','Arena','Tower','Raid'][j]
        insert(db,'trait',i,'Leader',sig+' oath',f'{stat} +{amount}%','Awakened' if unlock=='Leader' else 'Base',scope,stat,amount)
    if unlock=='Passive':
        talent,perk={
          'Guard':('Backstop','Once per wave when an ally falls below 30% HP shield it for 12% S for 2 turns.'),
          'Hunter':('Trail','Once per own turn gain 12% bar on killing a foe.'),
          'Mage':('Afterglow','On the first skill resist each round gain 10% bar.'),
          'Support':('Relay','Once per turn after buffing another ally advance the slowest ally by 8% bar.'),
          'Healer':('Second breath','Once per turn when a direct heal fills an ally, shield it for 7% S for 1 turn.'),
          'Hex':('Bad omen','Once per own turn the first successful debuff reduces that foe’s bar by 8%.')}[role]
        insert(db,'trait',i,'Passive',talent,perk,'Awakened',None,None,None)
        improvement=talent+' • '+perk
    elif unlock=='Branch':improvement=mod+' • '+addition
    elif unlock=='Improve S1':improvement=boosts[x['rule1']]
    elif unlock=='Improve S2':improvement='Reduce the second skill’s rest from 2 to 1 turn.'
    else:improvement=f'Unlock {scope} leader for {stat} +{amount}%.'
    slot={'Improve S1':1,'Improve S2':2,'Branch':3}.get(unlock)
    insert(db,'awakening',i,unlock,slot,improvement)
    for aw,form in enumerate(forms):
        insert(db,'stats',i,form,*stats(k,e,role,b,pct,spd,aw))
        for slot,label,rule in [(1,x['basic'],x['rule1']),(2,x['second_'+option],x['rule_'+option])]:
            s=skills[slot,rule].copy()
            s.update(name=label,icon=None,utility='')
            if s['power']:
                code=power(b,slot)
                s.update(stat=code,basis=math[code][0])
            else:
                s['utility']={'Aegis':'Shield 12% S','Shield':'Shield 13% S','Purify':'Heal 40% R',
                    'Mend':'Heal 1/3 R','Pulse':'Heal 1/3 R','Prolong':'Heal 12% S'}.get(rule,'')
            if s['utility'].endswith(' R'):
                s['stat']='R'
                s['utility']+=' where R = '+{'Medic':'floor(60% caster HP + 40% ally HP)','Warden':'own max HP','Priest':'5 × effective ATK'}[b]
            if s['utility'].endswith(' S'):
                s['stat']='S'
                s['utility']+=' where S = '+{'ATK':'5 × ATK','DEF':'11 × DEF','HP':'max HP'}[primary(b)]
            if aw and unlock=='Improve S1' and slot==1:s['effect']=improvement
            if aw and unlock=='Improve S2' and slot==2:s['cd']=1
            ability(db,i,form,s)
        active=aw or unlock!='Branch'
        label=sig+' · '+mod if active else sig
        code=power(b,3)
        mechanic=x['mechanic']
        detail=addition if active else ''
        if x['kind']=='Passive' and active:detail='Once on successful trigger. '+detail
        if b=='Protector':detail+=' Party shield equal to DEF on signature resolution.'
        expr=[]
        words=mechanic+' '+detail
        if '% P' in words:expr.append('P = '+math[code][0])
        if '% S' in words:expr.append('S = '+{'ATK':'5 × ATK','DEF':'11 × DEF','HP':'max HP'}[primary(b)])
        if '% R' in words:expr.append('R = '+{'Medic':'60% caster HP + 40% ally HP','Warden':'max HP','Priest':'5 × effective ATK'}[b])
        insert(db,'ability',i,form,3,label,sig,x['kind'],x['target'],int(x['rest']),None,None,None,
               code if '% P' in words else 'R' if '% R' in words else 'S' if '% S' in words else None,
               ' / '.join(expr) or 'Fixed effect',mechanic,detail.strip(),None)

raid={
    'Dwarf Rifleman':('Coldheart','Rare precision attacker with turn denial','Interrupt a heal instead of scaling off enemy HP.'),
    'Dwarf Shieldbreaker':('Armiger','Accessible attacker that uses DEF','Convert a destroyed shield into aid for a wounded teammate.'),
    'Troll Magi':('Kael','Poison enables sustained pressure','Use an existing poison as the condition for stronger hits.'),
    'Great Stag':('Stag Knight','Compare how one inexpensive move changes team choices','Move the payoff to healing several different allies.')}
def compile_to(db,baseline=None):
    db.executescript((here/'schema.sql').read_text(encoding='utf8'))
    for key,(expr,kind) in math.items():insert(db,'formula',key,expr,kind)
    for k,v in {
        'scope':'100 playable families. 50 design families. Five elements each. Design numbers are provisional.',
        'level':'Level 60 at six stars. No glyphs, leader, training or temporary effects in stats.',
        'reference':'SWARFARM first awakening, by matching element. Comparisons describe a role or silhouette. Different grade and mechanics are allowed.',
        'sample':'128 paired lineups per player member, 256 games each. Team scores with a half point per draw. No design units simulated.',
        'timing':'Durations and rest in turns. S3 additions resolve once per activation after the main effect unless specified. Lowest HP means lowest HP fraction.',
        'matchups':'Comparison seed 77581, 128 sets. Validation seed 834257, 384 sets. Both sides, third slot, 180-turn limit. No glyphs or training. Awakened six-star L60.',
        'balance_hash':hashlib.sha256(Path('content/war/balance.txt').read_bytes()).hexdigest(),
        'notes':'Edit review for proposed playable primary and speed changes. No direct write from this file to a save or the game.'
    }.items():insert(db,'metadata',k,v)
    if baseline:
        with sqlite3.connect(baseline.resolve().as_uri()+'?mode=ro',uri=True) as source:
            peers={(r[1],r[2]):r for r in source.execute('SELECT * FROM peer')}
            proposals=list(source.execute("""SELECT name,example_display,reference_reason FROM family
                                             WHERE status='Design' ORDER BY id"""))
            historical=list(source.execute("SELECT * FROM match_result WHERE sample='Before'"))
            prior={r[0]:r[1:] for r in source.execute("""SELECT m.id,f.name,m.element,m.awakened_name,
                q.proposed_pct,q.proposed_speed,q.notes FROM review q JOIN member m ON q.member_id=m.id
                JOIN family f ON f.id=m.family_id""")}
            unchanged=source.execute("SELECT value FROM metadata WHERE key='balance_hash'").fetchone()==db.execute(
                "SELECT value FROM metadata WHERE key='balance_hash'").fetchone()
    else:
        peers={(r[0],r[1]):(r[8],r[0],r[1],r[3],r[2],r[9],*r[10:14],r[4],r[16],
            f'https://swarfarm.com/api/v2/monsters/{r[8]}/') for r in load('_work/sw-index/index.json')['tables']['First'][1:]}
        proposals=[(p[1],p[12],p[9]) for p in load(work/'tables.json')['Candidates'][1:51]]
    authored = register()
    legacy = original_names() if baseline else {}
    live=load(work/'live.json')
    old=read('current')
    new=read('expansion')
    assert len(live)==500 and len(old)==100 and len(new)==50
    skills={(a['slot'],a['rule']):a for x in live for a in x['before']['skills'] if a['slot']<3}
    for k,x in enumerate(old+new):
        name=x['family']
        if k<100:
            f=live[5*k]
            assert f['family']==name
            insert(db,'family',k,name,'Playable',x['group'],f['familyRole'],f['grade'],x['sw_family'],
                x['design_goal'],'See individual target and condition in spellbook.','Game.Core','In game',f['models'][0],
                'Role or silhouette comparison. Preserve the existing moves and their art.')
        else:
            p=proposals[k-100]
            assert name==p[0]
            insert(db,'family',k,name,'Design',x['group'],x['role'],int(x['stars']),x['sw_family'],x['mechanic'],
                x['counter'],x['era'],x['motion'],p[1],p[2])
        if name in raid:
            champ,focus,delta=raid[name]
            insert(db,'raid_example',k,champ,focus,delta,'https://raidshadowlegends.com/champions/'+champ.lower().replace(' ','-')+'/')
        for j,e in enumerate(elements):
            i=5*k+j
            r=peers[x['sw_family'],e]
            pid=r[0]
            if not db.execute('select 1 from peer where sw_id=?',(pid,)).fetchone():
                insert(db,'peer',*r)
            if k<100:
                assert (live[i]['family'],live[i]['element'])==(name,e)
                live_member(db,live[i],pid)
            else:draft(db,x,k,e,pid,skills)
            actual=db.execute('SELECT awakened_name FROM member WHERE id=?',(i,)).fetchone()[0]
            if actual!=authored[name,e]:
                raise ValueError(f'Stale name at {name} {e}. Re-export the live catalog.')
            pct=spd=None
            notes=''
            if baseline:
                family,element,member,pct,spd,notes=prior[i]
                if (family,element)!=(name,e) or member not in (actual,legacy.get((name,e))):
                    raise ValueError(f'Cannot migrate a changed identity at member {i}')
                if not unchanged and (pct is not None or spd is not None):
                    notes+=f' [Earlier proposal, check against new tuning. Primary {pct}, speed {spd}]'
                    pct=spd=None
            insert(db,'review',i,pct,spd,notes)
    for label,filename in [('Before','control'),('After','tuned'),('Validation','independent')]:
        if baseline and label=='Before':
            for row in historical:insert(db,'match_result',*row)
            continue
        for row in load(work/(filename+'.json')):
            if row['games']!=(768 if label=='Validation' else 256):
                raise ValueError('Trial length differs from benchmark settings')
            insert(db,'match_result',row['member'],label,*[row[k] for k in ['games','wins','ties','moves','dealt','healed','absorbed','turns']])
    assert db.execute('PRAGMA integrity_check').fetchone()==('ok',)
    assert not db.execute('PRAGMA foreign_key_check').fetchall()
    for name,total in [('family',150),('roster',750),('stats',1500),('comparison',500),('validation',500),('spellbook',4560),('awakening',750)]:
        assert db.execute('SELECT count(*) FROM '+name).fetchone()[0]==total,name
    assert not db.execute('select 1 from roster group by family having count(distinct element)<>5').fetchall()
    assert not db.execute('select 1 from member m join peer p on m.peer_id=p.sw_id where m.element!=p.element').fetchall()
    assert not db.execute("select 1 from spellbook where primary_stat='HP' and per_hit_pct>0 and scale_code not in ('HP','Vital')").fetchall()
    assert not db.execute("select 1 from spellbook where primary_stat='DEF' and per_hit_pct>0 and scale_code not in ('Guard','DEF')").fetchall()
    assert not db.execute("select 1 from spellbook where primary_stat='HP' and slot=3 and instr(effect||extra,'% P')>0 and scale_code!='HP'").fetchall()
    assert not db.execute("select 1 from spellbook where primary_stat='DEF' and slot=3 and instr(effect||extra,'% P')>0 and scale_code!='DEF'").fetchall()
    assert not db.execute("select 1 from roster where status='Design' group by family having count(distinct signature)<>5").fetchall()
    print('150 families, 750 members, 4560 form/slot records, 500 before and after comparisons')
    print(db.execute('select band,count(*) from comparison group by band').fetchall())
    print(db.execute('select band,count(*) from validation group by band').fetchall())
    db.commit()

if __name__=='__main__':
    p=argparse.ArgumentParser()
    p.add_argument('output',type=Path)
    p.add_argument('--baseline',type=Path,help='Previous catalog with the original reference, control and review data')
    args=p.parse_args()
    if args.output.exists():p.error('Use a new filename to protect review notes')
    with sqlite3.connect(':memory:') as db:
        compile_to(db,args.baseline)
        args.output.parent.mkdir(parents=True,exist_ok=True)
        with sqlite3.connect(args.output) as dest:db.backup(dest)
