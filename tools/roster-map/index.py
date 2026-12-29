"""Build the normalized design index from cached SWARFARM v2 pages and live War kits.
Run from repo root. Snapshot inputs and workbook stay local. See README.md.
"""
import json, re, math, hashlib
from pathlib import Path
from collections import Counter, defaultdict
from fractions import Fraction
from datetime import date

cache=Path('_work/sw-index')
manifest={}
def load(name):
    rows={}
    pages=json.loads((cache/f'{name}-1.json').read_bytes())
    n=pages['count']
    for i in range(1,math.ceil(n/len(pages['results']))+1):
        path=cache/f'{name}-{i}.json'
        raw=path.read_bytes()
        manifest[path.name]=hashlib.sha256(raw).hexdigest()
        page=json.loads(raw)
        assert page['count']==n
        for r in page['results']:
            assert r['id'] not in rows
            rows[r['id']]=r
    assert len(rows)==n
    return rows
mon=load('monsters')
skills=load('skills')
fx=load('effects')
local=json.loads((cache/'legends.json').read_text(encoding='utf-8-sig'))
assert all(i in skills for m in mon.values() for i in m['skills'])
assert all(e['effect']['id'] in fx for s in skills.values() for e in s['effects'])
elements=['Fire','Water','Wind','Light','Dark']
def order(m):return (m['name'],elements.index(m['element']))
def playable(m):return m['obtainable'] and m['archetype']!='Material'
first=sorted([m for m in mon.values() if playable(m) and m['awaken_level']==0 and m['awakens_to']],key=order)
def after(m):return mon[m['awakens_to']]
for x in first:
    y=after(x)
    assert playable(y) and y['awakens_from']==x['id'] and y['awaken_level']==1 and x['element']==y['element']
second=[after(x) for x in first if after(x)['awakens_to']]
assert {after(x)['id'] for x in second}=={m['id'] for m in mon.values() if playable(m) and m['awaken_level']==2}
def kit(m):
    pairs={skills[i]['slot']:skills[i] for i in m['skills']}
    assert len(pairs)==len(m['skills'])
    return pairs
def join(items):return ', '.join(str(x) for x in items if x is not None)
def tags(s):return {t['effect']['name'] for t in s.get('effects',[])}
def effects(m):return set().union(*(tags(skills[i]) for i in m['skills']))
def plus(n):return f'{n:+d}'
def slot(s):return 'S'+str(s)
def leader(m):
    l=m['leader_skill']
    return '' if not l else f"{l['element'] or l['area']} {l['attribute']} +{l['amount']}%"
def diff(x,y):
    a,b=kit(x),kit(y)
    return [j for j in sorted(a.keys()|b.keys()) if a.get(j)!=b.get(j)]
def describe(s):
    return 'Passive' if s['passive'] else 'Active'
stats={'Increases Accuracy by 25%':'Accuracy +25%', 'Increases Resistance by 25%':'Resistance +25%',
       'Increases SPD by 15':'Speed +15','Increases CRI Rate by 15%':'Crit rate +15%','Increases CRI Dmg by 20%':'Crit damage +20%'}
cats=['New leader','New active','New passive','Improve S1','Improve S2','Improve S3',*stats.values()]
def reward(x):
    y=after(x)
    a,b=kit(x),kit(y)
    r=x['awaken_bonus'].split(':')[0]
    if r=='Leader Skill':return 'New leader',leader(y),None
    if r in stats:return stats[r],stats[r],None
    if r=='Gain new skill':
        j,=b.keys()-a.keys()
        return 'New '+describe(b[j]).lower(),slot(j)+' '+b[j]['name'],j
    assert r=='Strengthen Skill'
    j,=diff(x,y)
    return 'Improve '+slot(j),b[j]['name'],j
def scope(m):
    if m['archetype']=='Material':return 'Material'
    if not m['obtainable']:return 'Outside obtainable set'
    if m['awaken_level']==2:return 'Second awakening'
    if m['awaken_level']==0:return 'Base' if m['awakens_to'] else 'No awakening'
    if not m['awakens_from']:return 'Standalone awakened'
    return 'First awakening' if mon[m['awakens_from']]['awakens_to']==m['id'] else 'Reverse link only'
def uniq(keys):return list(dict.fromkeys(keys))
def snames(m):return [i['name'] for i in kit(m).values()]
def arr(m):
    b=kit(m)
    return [b.get(i,{}).get('name','') for i in range(1,5)]
def upgrade_text(s):
    return join(u['effect'].replace('{0}',str(u['amount'])).replace('Cooltime Turn','CD').replace('Effect Rate','Chance').replace('Attack Bar Recovery','ATB') for u in s['upgrades'])
def numbers(s):
    d=s.get('description','')
    return join(re.findall(r'\d+(?:\.\d+)?%|\d+ (?:turn|time)s?',d))
def delta(a,b):
    if not a:return 'Added '+describe(b).lower()
    if not b:return 'Removed'
    changed=[]
    if a['passive']!=b['passive']:changed.append(describe(b))
    for key,label in [('hits','Hits'),('cooltime','CD'),('aoe','Area'),('max_level','Max level')]:
        if a[key]!=b[key]:changed.append(f"{label} {a[key] or 0} to {b[key] or 0}")
    if a['multiplier_formula_raw']!=b['multiplier_formula_raw']:changed.append('Scaling')
    if a['effects']!=b['effects']:changed.append('Effect records')
    if a['upgrades']!=b['upgrades']:changed.append('Skill levels')
    if a['description']!=b['description']:changed.append('Text')
    return join(changed) or 'ID or name only'
def yn(flag):return 'Yes' if flag else 'No'
def table(head,rows):return [head.split('|'),*rows]
tables={}
tables['First']=table('Family|Element|Stars|Awakened|Reward|Reward detail|Changed IDs|Base ID|Result ID|Class|S1|S2|S3|S4|Active|Passive|Leader after|Leader before|Base HP gain at max|ATK gain at max|DEF gain at max|Speed gain|Crit rate gain|Crit DMG gain|Accuracy gain|Resist gain|Skill ups after|New effects|Lost effects|Family ID|Group ID|Transforms to',[
 [x['name'],x['element'],x['natural_stars'],y['name'],r,detail,join(map(slot,diff(x,y))),x['id'],y['id'],y['archetype'],*arr(y),
  sum(not v['passive'] for v in kit(y).values()),sum(v['passive'] for v in kit(y).values()),leader(y),leader(x),
  *[y[k]-x[k] for k in ['max_lvl_hp','max_lvl_attack','max_lvl_defense','speed','crit_rate','crit_damage','accuracy','resistance']],
  y['skill_ups_to_max'],join(sorted(effects(y)-effects(x))),join(sorted(effects(x)-effects(y))),x['family_id'],x['skill_group_id'],y['transforms_to']]
 for x in first for y in [after(x)] for r,detail,j in [reward(x)]])
tables['Second']=table('Family|Element|Stars|Name|First ID|Second ID|Changed IDs|S1|S2|S3|S4|New effects|Lost effects|Before leader|After leader|HP gain at max|ATK gain at max|DEF gain at max|Speed gain|Skill ups after',[
 [mon[x['awakens_from']]['name'],x['element'],x['natural_stars'],y['name'],x['id'],y['id'],join(map(slot,diff(x,y))),*arr(y),join(sorted(effects(y)-effects(x))),join(sorted(effects(x)-effects(y))),leader(x),leader(y),
 *[y[k]-x[k] for k in ['max_lvl_hp','max_lvl_attack','max_lvl_defense','speed']],y['skill_ups_to_max']] for x in second for y in [after(x)]])
changes=[]
for stage,units in [('First',first),('Second',second)]:
    for x in units:
        y=after(x)
        for j in diff(x,y):
            a,b=kit(x).get(j,{}),kit(y).get(j,{})
            focus=stage=='First' and j==reward(x)[2]
            changes.append([stage,x['name'] if stage=='First' else mon[x['awakens_from']]['name'],x['element'],y['name'],slot(j),
                'Listed reward' if focus else 'Compare' if stage=='Second' else 'Other ID change',
                a.get('id'),b.get('id'),a.get('name'),b.get('name'),delta(a,b),join(sorted(tags(b)-tags(a))),join(sorted(tags(a)-tags(b))),
                numbers(a),numbers(b),x['id'],y['id']])
tables['Changes']=table('Stage|Family|Element|Result|Slot|Context|Old skill|New skill|Before|After|Fields changed|Added tags|Lost tags|Before numbers|After numbers|From ID|To ID',changes)
# Verify the reviewed mechanical summaries against BOTH ends of each pair.
review={}
for line in Path(__file__).with_name('strengthen.tsv').read_text(encoding='utf8').splitlines()[1:]:
    key,kind,note,checksum=line.split('\t')
    review[int(key)]=(kind,note,checksum)
notes=[]
for row in changes:
    if row[5]!='Listed reward' or not row[6]:continue
    a,b=row[6:8]
    kind,note,checksum=review.pop(b)
    assert hashlib.sha256(json.dumps([skills[a],skills[b]],sort_keys=True).encode()).hexdigest()[:16]==checksum, ('Review again',a,b)
    notes.append([*row[1:5],kind,note,row[9],a,b,row[10],row[11],row[12]])
assert not review
tables['Strengthen']=table('Family|Element|Awakened|Slot|Primary change|Design reading|Ability|Before ID|After ID|Fields changed|Added tags|Lost tags',notes)
tables['Forms']=table('Monster ID|Name|Element|Scope|Family ID|Skill group|Stars|Class|Level|From ID|To ID|Transform ID|Skills in order|Leader|Skill ups|HP at max|ATK at max|DEF at max|Speed|Crit rate|Crit DMG|Accuracy|Resistance|Game ID',[
 [m['id'],m['name'],m['element'],scope(m),m['family_id'],m['skill_group_id'],m['natural_stars'],m['archetype'],m['awaken_level'],m['awakens_from'],m['awakens_to'],m['transforms_to'],join(m['skills']),leader(m),m['skill_ups_to_max'],
 *[m[k] for k in ['max_lvl_hp','max_lvl_attack','max_lvl_defense','speed','crit_rate','crit_damage','accuracy','resistance','com2us_id']]] for m in mon.values()])
def effect_detail(s):
    return join(t['effect']['name']+(' '+str(t['chance'])+'%' if t['chance'] is not None else '')+
        (' (self)' if t['self_effect'] else ' (area)' if t['aoe'] else '') for t in s['effects'])
def upcode(u):
    return {'Damage +{0}%':'Damage','Effect Rate +{0}%':'Effect chance','Cooltime Turn -{0}':'Cooldown reduction',
       'Recovery +{0}%':'Recovery','Attack Bar Recovery +{0}%':'Bar recovery','Shield +{0}%':'Shield',
       'Harmful Effect Rate +{0} Turns':'Harmful effect turns'}[u['effect']]
tables['Skills']=table('Skill ID|Ability|Slot|Kind|Area|Random|Hits|Base CD|Max level|Scales with|Effect records|Skill ups in order|Progression types|Other skill ID|Game ID|Multiplier|Effects tagged',[
 [i,s['name'],slot(s['slot']) if s['slot']>0 else 'Other',describe(s),yn(s['aoe']),yn(s['random']),s['hits'],s['cooltime'],s['max_level'],
 join(s['scales_with']),effect_detail(s),upgrade_text(s),join(uniq(upcode(u) for u in s['upgrades'])),s['other_skill'],s['com2us_id'],s['multiplier_formula'],len(s['effects'])] for i,s in skills.items()])
def local_reward(x):return 'Improve S'+str(x['upgrade'])
def trait(x):return bool(x['passive']) or any(i['type']!='Active' for i in x['slots'])
tables['Legends']=table('Family|Element|Stars|Awakened|Reward|Improved skill|Current change|Generic bar gain|Role|Build|S1|S2|S3|S4|Fourth type|Passive trait|Leader|Activity|Leader stat|Bonus points|Search effects|New search tags|Family key|Original model|New model',[
 [x['family'],x['element'],x['stars'],x['name'],local_reward(x),x['slots'][x['upgrade']-1]['name'],x['detail'],yn(x['fallback']),x['role'],x['build'],
 *[y['name'] for y in x['slots'][:3]],x['slots'][3]['name'] if len(x['slots'])>3 else '',x['slots'][3]['type'] if len(x['slots'])>3 else '',
 x['passive'],x['leader'],x['area'],x['leaderStat'],x['leaderPct'],join(x['after']),join(sorted(set(x['after'])-set(x['before']))),x['id'],x['original'],x['model']] for x in local])
tables['Moves']=table('Family|Element|Awakened|Stars|Slot|Move|Kind|Rule|Rest|Basis|Effect|Signature bonus text|Awakening change|Alternate',[
 [x['family'],x['element'],x['name'],x['stars'],slot(i['slot']),i['name'],i['type'],i['rule'],i['rest'],i['basis'],i['effect'].replace(' • ','. '),i['bonus'],x['detail'] if i['slot']==x['upgrade'] else '',yn(i['alternate'])]
 for x in local for i in x['slots']])
cross={'Increase ATK':'ATK up','Increase DEF':'DEF up','Increase CRI Rate':'Crit up','Increase ATK SPD':'Haste','Recovery':'Regen','Counter':'Counter','Immunity':'Immunity','Invincible':'Invincible','Reflect DMG':'Reflect','Shield':'Shield','Endure':'Endure','Defend':'Defend','Soul Protection':'Soul ward','Increase ATB':'Bar boost','Increase Glancing Hit Chance':'Blind','Decrease ATK':'ATK down','Decrease DEF':'DEF break','Decrease ATK SPD':'Slow','Beneficial Effects Blocked':'Block buffs','Bomb':'Bomb','Provoke':'Provoke','Sleep':'Sleep','Continuous DMG':'Poison','Freeze':'Freeze','Stun':'Stun','Unrecoverable':'Block healing','Silence':'Silence','Brand':'Brand','Oblivion':'Oblivion','Decrease ATB':'Bar drain','Cleanse':'Cleanse','Heal':'Heal','Revive':'Revive','Remove Buff':'Strip','Steal Buff':'Steal buffs','Reduce Cooltime':'Shorten CDs','Increase Cooltime':'Delay skills','Increase Buff Duration':'Extend buffs','Threat':'Threat','Increase Critical Damage':'Crit DMG up'}
def sheetFx(group):
    return Counter(v for x in group for v in {t['effect']['id'] for i in x['skills'] for t in skills[i]['effects']})
ef0,ef1,ef2=map(sheetFx,[first,list(map(after,first)),list(map(after,second))])
efS=Counter(t for s in skills.values() for t in {t['effect']['id'] for t in s['effects']})
def countFx(key):return Counter(t for x in local for t in x[key])
l0,l1=countFx('before'),countFx('after')
tables['Effects']=table('Effect|Group|SW base|SW first|SW second|All skill IDs|Nearest local tag|Our base|Our awakened|Effect ID',[
 [e['name'],e['type'],ef0[i],ef1[i],ef2[i],efS[i],t or 'Unmapped',l0[t] if t else None,l1[t] if t else None,i] for i,e in fx.items() for t in [cross.get(e['name'])]])
tables['Effects']+= [[None,'Local only',None,None,None,None,t,l0[t],l1[t],None] for t in sorted(l1.keys()-set(cross.values()))]
def sid(x):return (x['natural_stars'],x['element'])
def lid(x):return (x['stars'],x['element'])
swCount=Counter(map(sid,first))
ourCount=Counter(map(lid,local))
def rollup(pool,fn,sz):
    return {k:Fraction(sum(fn(x)==k for x in pool)*sz,len(pool)) for k in cats}
# One thin cell in the reference has no obtainable base. Pool by grade for it.
def bucket(g):
    return [x for x in first if sid(x)==g] or [x for x in first if sid(x)[0]==g[0]]
def award(x):return reward(x)[0]
def weights(g):return rollup(bucket(g),award,ourCount[g])
def apportion(d):
    f={k:math.floor(v) for k,v in d.items()}
    left=int(sum(d.values()))-sum(f.values())
    for k in sorted(d,key=lambda k:f[k]-d[k])[:left]:f[k]+=1
    return f
raw=rollup(first,award,len(local))
matched={k:sum(weights(g)[k] for g in ourCount) for k in cats}
assert sum(matched.values())==sum(raw.values())==500
actual=Counter(map(local_reward,local))
totals=Counter(map(award,first))
print('rewards',[(k,totals[k],apportion(raw)[k],apportion(matched)[k],actual[k]) for k in cats])
tables['Mix']=table('Stars|Element|SW base|Our members|Reference pool|Reward|SW count|Our count|Expected',[
 [g[0],g[1],swCount[g],n,'Same element' if swCount[g] else 'All elements',k,sum(award(x)==k for x in bucket(g)),sum(local_reward(x)==k and lid(x)==g for x in local),float(weights(g)[k])]
 for g,n in ourCount.items() for k in cats])
def swskill(x):return [s for s in kit(after(x)).values()]
swmeasures={
 'Members with a leader':lambda x:bool(after(x)['leader_skill']),
 'Members with a passive':lambda x:any(t['passive'] for t in swskill(x)),
 'Members with a fourth slot':lambda x:4 in kit(after(x)),
 'Members with a fourth active':lambda x:4 in kit(after(x)) and not kit(after(x))[4]['passive'],
 'Members with a fourth passive':lambda x:4 in kit(after(x)) and kit(after(x))[4]['passive'],
 'Members with two active slots':lambda x:sum(not i['passive'] for i in swskill(x))==2,
 'Members with three active slots':lambda x:sum(not i['passive'] for i in swskill(x))==3,
 'Active slots':lambda x:sum(not i['passive'] for i in swskill(x)),
 'Passive slots':lambda x:sum(i['passive'] for i in swskill(x)),
 'Members with a transformation':lambda x:bool(after(x)['transforms_to']),
 'Members with an area flag':lambda x:any(i['aoe'] for i in swskill(x)),
 'Members with a multi-hit flag':lambda x:any((i['hits'] or 0)>1 for i in swskill(x)),
 'Members with random targeting':lambda x:any(i['random'] for i in swskill(x)),
}
def fourth(x):return x['slots'][3]['type'] if len(x['slots'])==4 else ''
def active(x):return 3+int(fourth(x)=='Active')
ourmeasures=[lambda x:bool(x['leader']),trait,lambda x:bool(fourth(x)),lambda x:fourth(x)=='Active',lambda x:fourth(x) in ['Trigger','Passive'],lambda x:active(x)==2,lambda x:active(x)==3,active,lambda x:fourth(x) in ['Trigger','Passive'],lambda x:False]
# Primary targets and direct strikes. Party, reactive and incidental effects do not count as extra hits.
def reach(t):
    r=t['rule']
    if t['type']!='Active':return 'Passive',0
    if t['slot']==1:return 'One foe',1
    if r in ['Aegis','SoulWard']:return 'One ally',0
    if r in 'Mend Rally Howl Guard Shield Roar Purify Pulse Embolden Riposte Mirror Quicken Prolong Renew Revive Haven StandFast SoulWard WarSong Sanctum'.split():return 'Party',0
    one=r in 'Bash Strip Rip Drain Dazzle Brand Pounce Execute Ambush Forget Frenzy'.split()
    return ('One foe' if one else 'All foes'),({'Frenzy':3,'Break':2,'Ambush':2,'Rip':2,'Volley':2,'Deep Roots':0}.get(r,1))
def targets(x):return [reach(t) for t in x['slots']]
ourmeasures.extend([lambda x:any(t in ['Party','All foes'] for t,n in targets(x)),lambda x:any(n>1 for t,n in targets(x)),lambda x:False])
tables['Moves'][0].extend(['Primary target','Hits per target'])
for row,skill in zip(tables['Moves'][1:],(t for x in local for t in x['slots']),strict=True):
    row.extend(reach(skill))
def compare(fn):
    return [sum(fn(x) for x in first),sum(sum(fn(x) for x in bucket(g))*n/len(bucket(g)) for g,n in ourCount.items())]
tables['Effects'][0].extend(['Matched first','Our minus matched'])
by_group={g:sheetFx(map(after,bucket(g))) for g in ourCount}
for row in tables['Effects'][1:]:
    target=sum(by_group[g][row[9]]*n/len(bucket(g)) for g,n in ourCount.items()) if row[9] else None
    row.extend([target,row[8]-target if row[8] is not None and target is not None else None])
measures=[[k,*compare(fn),sum(ourmeasures[i](x) for x in local) if i<len(ourmeasures) else None] for i,(k,fn) in enumerate(swmeasures.items())]
print('measures',measures)
def familyrows():
    groups=defaultdict(list)
    for x in first:groups['SW',x['name']].append(x)
    for x in local:groups['Legends',x['family']].append(x)
    for (game,f),xs in groups.items():
        sw=game=='SW'
        rows={x['element']:x for x in xs}
        rewards=[(award(rows[e]) if sw else local_reward(rows[e])) if e in rows else '' for e in elements]
        def names(i):
            return [arr(after(x))[i] if sw else (x['slots'][i]['name'] if len(x['slots'])>i else '') for x in xs]
        yield [game,f,len(xs),join(sorted(set(x['natural_stars' if sw else 'stars'] for x in xs))),*rewards,len(set(rewards)-{''}),
           *[len(set(names(i))-{''}) for i in range(4)],len(set(zip(*(names(i) for i in range(4))))),
           sum(bool(after(x)['leader_skill']) if sw else bool(x['leader']) for x in xs),
           sum(swmeasures['Members with a passive'](x) if sw else trait(x) for x in xs),
           sum(x['fallback'] for x in xs) if not sw else None]
tables['Families']=table('Roster|Family|Members|Star tiers|Fire|Water|Wind|Light|Dark|Reward types|S1 names|S2 names|S3 names|S4 names|Named kits|Leaders|Passives|Fallbacks',list(familyrows()))
kinds=list(dict.fromkeys(upcode(u) for s in skills.values() for u in s['upgrades']))
upgrades=[]
for name in kinds:
    def nup(s):return [u for u in s['upgrades'] if upcode(u)==name]
    def measure(ms):return sum(any(nup(skills[i]) for i in m['skills']) for m in ms)
    upgrades.append([name,measure(first),measure(map(after,first)),measure(map(after,second)),sum(bool(nup(s)) for s in skills.values()),sum(len(nup(s)) for s in skills.values()),join(sorted({u['amount'] for s in skills.values() for u in nup(s)}))])
tables['Training']=table('Level bonus|SW base|SW first|SW second|Skill IDs|Level steps|Observed amounts',upgrades)
distribution=[]
for title,filterfn in [('All',lambda x: True)]+[(str(i)+' stars',lambda x,i=i:x['natural_stars']==i) for i in range(1,6)]+[(e,lambda x,e=e:x['element']==e) for e in elements]:
    cohort=list(filter(filterfn,first))
    for i in range(1,5):
        ss=[kit(after(x))[i] for x in cohort if i in kit(after(x))]
        distribution.append([title,slot(i),len(cohort),len(ss),sum(not s['passive'] for s in ss),sum(s['passive'] for s in ss),sum(s['aoe'] for s in ss),sum(s['random'] for s in ss),sum((s['hits'] or 0)>1 for s in ss),sum((s['cooltime'] or 0)>0 for s in ss),sum(bool(s['upgrades']) for s in ss),sum(not s['effects'] for s in ss)])
tables['Slots']=table('Cohort|Slot|Members|Present|Active|Passive|Area|Random|Multi-hit|Cooldown|Trainable|Untagged',distribution)
# Relative variety within complete families, excluding 1-4 member reference families.
fam=[]
for roster in ['SW','Legends']:
    group=[r for r in tables['Families'][1:] if r[0]==roster and r[2]==5]
    print(roster,len(group),[Counter(r[j] for r in group) for j in (9,10,11,12,14)])
    for i,name in [(9,'Reward categories'),(10,'S1 names'),(11,'S2 names'),(12,'S3 names'),(13,'S4 names'),(14,'Named kits'),(15,'Leader holders'),(16,'Passive holders')]:
        for n in range(6):
            fam.append([roster,name,n,sum(r[i]==n for r in group),len(group)])
tables['Spread']=table('Roster|Measure|Per family|Families|Full families|Share', [r+[r[3]/r[4]] for r in fam])
# Separate the unmatched, reverse-only record from the direct benchmark.
others=[]
for x in mon.values():
    if scope(x)=='Reverse link only':
        b=mon[x['awakens_from']]
        others.append([x['id'],x['name'],x['element'],b['id'],b['name'],leader(x)])
print('reverse only',others)
assert all(x['gearBefore']==x['gearAfter'] for x in local)
assert len({(x['name'],x['element']) for x in first})==len(first)
assert sum(1 for r in changes if r[5]=='Listed reward')==totals['New active']+totals['New passive']+sum(totals[k] for k in cats if k.startswith('Improve'))
assert sum(totals.values())==len(first)
assert all(sum(weights(g).values())==ourCount[g] for g in ourCount)
assert len(set((x['id'],x['element']) for x in local))==len(local)==500
assert len({x['id'] for x in local})==100
assert all(len(row)==len(t[0]) for t in tables.values() for row in t)
data=dict(others=others,tables=tables,cats=cats,date=date.today().isoformat(),scope=Counter(map(scope,mon.values())),manifest=manifest,measures=measures,
          raw=apportion(raw),matched=apportion(matched),actual=actual,source=totals)
(cache/'index.json').write_text(json.dumps(data,ensure_ascii=False),encoding='utf8')
print(data['scope'],[(k,len(t)-1) for k,t in tables.items()])
