"""Build the visual register alongside the books. No mutation of the playable roster."""
from pathlib import Path
from collections import Counter, defaultdict
import csv
import argparse
import re
import sqlite3
import sys

HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[3]
sys.path.insert(0,str(ROOT/'tools'))
import cast_catalogue
import two_matter

def rows(name):
    with (HERE/name).open(encoding='utf8') as source:
        return list(csv.DictReader(source,delimiter='|'))

def require(ok,why):
    if not ok:
        raise ValueError(why)

def index(data,fields):
    result={}
    for row in data:
        key=tuple(row[k] for k in fields)
        require(key not in result,key)
        result[key]=row
    return result

STYLES={'s':'Direct spell','p':'Physical','o':'Object','h':'Hybrid','=':'Existing subject'}
def drawings():
    forms=index([dict(r,source=f'forms.psv:{i}') for i,r in enumerate(rows('forms.psv'),2)],['family','title'])
    outlines=set()
    for pair,form in forms.items():
        body=form['sculpt'].split()
        require(len(body)>=3,pair)
        for part in [*body,form['contact']]:
            require(re.fullmatch('[*+^]?[A-Z][a-y]+',part) and not re.search(r'([a-y])\1',part), (pair,part))
        outline=tuple(sorted(re.sub('[A-Z*+^]','',part) for part in body))
        require(outline not in outlines,('same control paths',pair))
        outlines.add(outline)
    return forms

def register(folder):
    signatures=index([r for n in range(1,6) for r in rows(f'signatures-{n}.psv')],['family','element','member'])
    other=index(rows('other.psv'),['family','title'])
    require(len(signatures)==750,'signature count')
    motions=[r['motion'].casefold() for r in [*signatures.values(),*other.values()]]
    require(len(motions)==len(set(motions)) and all(motions),'repeated or missing motion')
    db=sqlite3.connect(':memory:',uri=True)
    db.row_factory=sqlite3.Row
    for path,alias in [(folder/'Legends-Spellbooks.sqlite','booksdb'),(folder/'Legends-150.sqlite','atlas'),(ROOT/'_work/atlas/casts.sqlite','live')]:
        db.execute(f'attach database ? as {alias}',(path.resolve().as_uri()+'?mode=ro',))
    db.executescript("""
        create table direction(batch integer,family,element,member,slot integer,title,kind,target,
            base,awakened,play,answer,style,motion,previous,old_key,old_target,old_hits,decision,proposed_key,
            stars integer not null check(stars between 1 and 5),primary key(member,slot));
        create table library as select *,cast(null as text) as plan from live.casts;
        create table shelf as select * from library where 0;
        create table overlap(first,second,words);
        create table preview(key text primary key, tour_key text unique, execution text,
            path text, main_part text, detail_part text, material text, source text);
        create table drawing(key text primary key, body text, contact text);
    """)
    art={r['key']:r for r in db.execute('select * from library')}
    motion_notes={r[0]:r[1:] for r in cast_catalogue.rows('motions')}
    seen=Counter()
    used=set()
    studies={r['key']:r for r in rows('studies.psv')}
    composed={(r['family'],r['title']) for i in range(1,5) for r in rows(f'score-{i}.psv')}
    for r in db.execute("""
        select b.*,a.effect improved,m.move,m.cast_key,o.target old_target,o.kind old_kind,
            o.rule old_rule,o.hits old_hits,o.formula old_scale,oa.formula old_awake,a.formula new_awake
        from booksdb.books b join booksdb.skill a on b.name=a.member and a.slot=b.slot and a.form='Awakened'
        left join live.members m on b.family=m.family and m.element=b.element and m.slot=b.slot-1
        left join atlas.roster l on l.family=b.family and l.element=b.element
        left join atlas.ability o on o.member_id=l.id and o.form='Base' and o.slot=b.slot
        left join atlas.ability oa on oa.member_id=l.id and oa.form='Awakened' and oa.slot=b.slot
        where b.form='Base' order by b.batch,b.family,b.slot
    """):
        f,e,n,k,title,old=(r[x] for x in ['family','element','name','slot','title','cast_key'])
        same=old and title==r['move'] and r['kind']==r['old_kind'] and r['rule']==r['old_rule'] and r['target']==r['old_target']
        proposed=None
        if k==3:
            brief=signatures.pop((f,e,n))
            style=STYLES[brief['style']]
            motion=brief['motion']
            if brief['candidate']:
                require(old and old==brief['candidate'],(n,old))
                proposed=old
                aligned=r['kind']==r['old_kind'] and r['target']==r['old_target']
                decision='Check contact' if aligned else 'Restage'
            else:
                decision='Replace' if old else 'New'
                proposed='book:'+n
        elif same:
            proposed=old
            current=art[old]
            style='Physical' if current['staging']=='Close' else 'Existing subject'
            note=current['note']
            if not note and old.count(':')==1 and old.startswith('kind:'):
                note=motion_notes[f][k-1]
            motion=current['subject']+' · '+(note or r['effect'])
            decision='Keep' if r['formula']==r['old_scale'] and r['old_awake']==r['new_awake'] else 'Check scaling'
        else:
            brief=other[(f,title)]
            used.add((f,title))
            style,motion=STYLES[brief['style']],brief['motion']
            proposed=f'catalog:{f}:{k}:{title}'
            decision='Replace' if old else 'New'
        if proposed in art:seen[proposed]+=1
        if proposed in studies and (f,title) not in composed:
            decision='Staged preview'
        args=(r['batch'],f,e,n,k,title,r['kind'],r['target'],r['formula']+' · '+r['effect'],
              r['new_awake']+' · '+r['improved'],r['play'],r['answer'],style,motion,r['move'],old,
              r['old_target'],r['old_hits'],decision,proposed,r['stars'])
        db.execute('insert into direction values('+','.join('?'*len(args))+')',args)
    require(not signatures and used==set(other),('unassigned',set(other)-used))
    for key,r in art.items():
        plan='Already shelved' if r['status']=='shelved' else 'Boss' if key.startswith('boss:') else 'Reserved' if seen[key] else 'Park for new books'
        db.execute('update library set plan=? where key=?',(plan,key))
    db.execute("insert into shelf select * from library where plan in ('Already shelved','Park for new books')")
    for key,r in studies.items():
        source=ROOT/r['file']
        code=source.read_text(encoding='utf8').splitlines()
        method=next(i+1 for i,s in enumerate(code) if 'float '+r['method']+'(Casting c' in s)
        require(f'new("{key}","{r["subject"]}"' in source.read_text(encoding='utf8'),key)
        shelf=key.startswith('shelf:')
        require(shelf or db.execute('select 1 from direction where proposed_key=?',(key,)).fetchone(),key)
        db.execute("insert into library(key,subject,file,method,line,status,note,plan) values (?,?,?,?,?,?,?,?)",
            (key,r['subject'],r['file'],r['method'],method,'shelved' if shelf else 'Study',r['intent'],'Already shelved' if shelf else 'Preview'))
        if shelf:db.execute('insert into shelf select * from library where key=?',(key,))
    scores=index([dict(r,source=f'score-{i}.psv:{j}') for i in range(1,5)
                  for j,r in enumerate(rows(f'score-{i}.psv'),2)],['family','title'])
    forms=drawings()
    for key,family,title in db.execute('select proposed_key,family,title from direction group by proposed_key'):
        spare=scores.pop((family,title),None)
        if spare:
            path,line=spare['source'].split(':')
            db.execute("insert into library(key,subject,file,method,line,status,note,plan) values(?,?,?,?,?,?,?,?)",
                ('shelf:'+key,title+' study',str((HERE/path).relative_to(ROOT).as_posix()),'RenderScore',int(line),'shelved',str(spare),'Earlier study'))
            db.execute("insert into shelf select * from library where key=?",('shelf:'+key,))
        if key in art or key in studies:
            ref=db.execute('select file, line from library where key=?',(key,)).fetchone()
            retouch={
                "kind:30:0":('Pollen','LampWing'),
                "rule:Mend":('Pollen','PondRose'),
                "kind:30:1:Prolong":('Pollen','PineBud'),
                "kind:30:1:Purify":('Pollen','LeafCup'),
                "kind:47:0":('TwoGlade','TwoAntlerSnare'),
                "kind:47:1:Mend":('TwoGlade','TwoBudMend'),
                "kind:47:1:Pulse":('TwoGlade','TwoLentLeaves'),
                "kind:47:2:Haven":('TwoGlade','TwoDreamMoth'),
                **two_matter.routes(),
                "kind:29:0":('Marsh','WakeBite'),
                "kind:29:1:Pounce":('Marsh','PadClap'),
                "kind:29:1:Rip":('Marsh','JadeTrap'),
                "kind:29:1:Drain":('Marsh','ReedFloat'),
                "kind:28:0":('Steppe','ReedPoint'),
                "kind:28:1:Rally":('Steppe','ManePole'),
                "kind:28:1:Volley":('Steppe','GrassRain'),
                "kind:28:1:Quicken":('Steppe','SpurClock'),
                "kind:28:2:WarSong":('Steppe','BendHorn'),
                "kind:27:0":('Leeward','KiteTear'),
                "kind:27:1:Gust":('Leeward','KiteSail'),
                "kind:27:1:Drain":('Leeward','KiteFork'),
                "kind:25:0":('Tidepool','PearlShears'),
                "kind:25:1:Guard":('Tidepool','PearlShelter'),
                "kind:25:1:Bash":('Tidepool','HeavyPincer'),
                "kind:24:0":('Sounder','StudCrash'),
                "kind:24:1:Pounce":('Sounder','IronPendulum'),
                "kind:24:1:Rip":('Sounder','HideScars'),
                "kind:21:0":('Sunclaw','RidgeRush'),
                "kind:21:1:Gust":('Sunclaw','FeatherWind'),
                "kind:21:1:Rip":('Sunclaw','GougingTip'),
                "kind:21:1:Volley":('Sunclaw','FirePrism'),
                "basic:Hex":('Voodoo','BoneFetish'),
                "rule:Plague":('Voodoo','StewingPot'),
                "kind:2:1:Blight":('Voodoo','BubbleFish'),
                "kind:2:1:Strip":('Voodoo','AxeOfTeeth'),
                "kind:2:1:Brand":('Voodoo','StrawPin'),
                "kind:2":('Voodoo','NoonMask'),
                "kind:2:2:DrainLife":('Voodoo','RedBasin'),
                "kind:2:2:Snare":('Voodoo','FenceOfBone'),
                "kind:20:0":('WildOrchard','RamAugur'),
                "kind:20:1:Blight":('WildOrchard','RoseCanker'),
                "kind:20:1:Strip":('WildOrchard','RiverCord'),
                "kind:20:1:Drain":('WildOrchard','RindCup'),
                "kind:20:1:Hush":('WildOrchard','BitterPipes'),
                "kind:20:2:Snare":('WildOrchard','HedgeGate'),
                "kind:26:0":('SlateEyes','VenomLook'),
                "kind:26:1:Dazzle":('SlateEyes','MarbleBlind'),
                "kind:26:1:Strip":('SlateEyes','QuarryShot'),
                "kind:26:1:Plague":('SlateEyes','TileBile'),
                "kind:26:1:Web":('SlateEyes','GraniteSleep'),
                "kind:26":('SlateEyes','StonyLikeness'),
                "kind:17:0":('Canticle','PinkPearl'),
                "kind:17:1:Embolden":('Canticle','AnthemShell'),
                "kind:17:1:Mend":('Canticle','KelpWound'),
                "kind:17:1:Purify":('Canticle','GlassChoir'),
                "kind:17:1:Pulse":('Canticle','SurfVoices'),
                "kind:10:0":('Gales','SparkFork'),
                "kind:10:1:Drain":('Gales','CloudTalon'),
                "kind:10:1:Dazzle":('Gales','CrackedCry'),
                "kind:10:1:Volley":('Gales','DoubleComb'),
                "kind:10:1:Gust":('Gales','SleetLine'),
                "kind:8:0":('Spool','PitchBead'),
                "rule:Web":('Spool','DrowseWeb'),
                "kind:8:1:Plague":('Spool','HatchFog'),
                "kind:8:1:Dazzle":('Spool','VeilShot'),
                "kind:8:1:Drain":('Spool','BeadReel'),
                "kind:7:0":('Honey','HoneyRend'),
                "kind:7:1:Guard":('Honey','BerryGuard'),
                "kind:7:1:Roar":('Honey','RoaringPads'),
                "kind:7:1:Bash":('Honey','BlackSlate'),
                "kind:7":('Honey','SplitTrunk'),
                "kind:6:0":('LowWater','SpittingFish'),
                "kind:6:1:Quicken":('LowWater','RingShoal'),
                "kind:6:1:Mend":('LowWater','FinsCup'),
                "kind:6:1:Pulse":('LowWater','ReefBreaker'),
                "kind:6:1:Purify":('LowWater','GoldSponge'),
                "kind:6":('LowWater','ForkedConch'),
                "kind:13:0":('Skyward','RacingCork'),
                "kind:13:1:Purify":('Skyward','Sunbreak'),
                "kind:13:1:Quicken":('Skyward','QuillRush'),
                "kind:13:1:Pulse":('Skyward','CrossingWind'),
                "kind:13:1:Mend":('Skyward','LeafHelix'),
                "kind:13:2:Haven":('Skyward','StillEye'),
                "kind:5:0":('Pithead','WedgeDriver'),
                "kind:5:1:Dig":('Pithead','TunnelCall'),
                "kind:5:1:Bash":('Pithead','TippingSkip'),
                "kind:5:1:Shield":('Pithead','WickCage'),
                "kind:22:0":('Highwaymen','HiltFan'),
                "kind:22:1:Strip":('Highwaymen','CopperHook'),
                "kind:22:1:Pounce":('Highwaymen','SackShot'),
                "kind:22:1:Rip":('Highwaymen','BottleKnives'),
                "kind:59:0":('Chrysalis','DrillGrind'),
                "kind:59:1:Blight":('Chrysalis','FallenRot'),
                "kind:59:1:Drain":('Chrysalis','StolenLeaf'),
                "kind:59:2:TimeBomb":('Chrysalis','ArmedBelly'),
                "kind:63:0":('Echolocation','RoostNeedles'),
                "kind:63:1:Drain":('Echolocation','StolenBeats'),
                "kind:63:1:Gust":('Echolocation','SonicClap'),
                "kind:63:1:Plague":('Echolocation','BlisterWax'),
                "kind:62:0":('Aerie','GroveQuill'),
                "kind:62:1:Mend":('Aerie','FeatherNest'),
                "kind:62:1:Pulse":('Aerie','WingPass'),
                "kind:62:1:Embolden":('Aerie','CrestCall'),
                "kind:62":('Aerie','PlumeWeave'),
                "kind:62:2:Haven":('Aerie','WingVault'),
                "kind:62:2:Revive":('Aerie','GildedReturn'),
                "basic:Fang":('Den','QuickCanines'),
                "kind:4:1:Rip":('Den','RivetThroat'),
                "kind:4:1:Howl":('Den','HowlingMoon'),
                "kind:4:1:Mark":('Den','RiseCairn'),
                "kind:4:2:Ambush":('Den','FromDrifts'),
                "kind:4":('Den','LowRunner'),
                "kind:4:2:DrainLife":('Den','SharedFeast'),
                "kind:12:0":('Moonhunt','ShackleRend'),
                "kind:12:1:Howl":('Moonhunt','SatinHowl'),
                "kind:12:1:Rip":('Moonhunt','ToothRavage'),
                "kind:12:1:Drain":('Moonhunt','FogHunter'),
                "kind:12:2:Ambush":('Moonhunt','FarmRush'),
                "kind:12":('Moonhunt','HuntPad'),
                "kind:12:2:DrainLife":('Moonhunt','MoonDraw'),
                "kind:0:0":('Vanguard','HalfPlate'),
                "rule:Rally":('Vanguard','ProudFlag'),
                "kind:0:1:Bash":('Vanguard','BossStrike'),
                "kind:0:1:Mark":('Vanguard','BlackDare'),
                "kind:0":('Vanguard','GreatDivide'),
                "kind:0:2:Execute":('Vanguard','RoyalFall'),
                "kind:0:2:Bastion":('Vanguard','GuardAdvance'),
                "kind:0:3":('Vanguard','TowerCatch'),
                "kind:49:0":('Sentinel','RakeLimb'),
                "kind:49:1:Guard":('Sentinel','EmeraldCases'),
                "kind:49:1:Aegis":('Sentinel','ScuteRow'),
                "kind:49:1:Mark":('Sentinel','HiveScrape'),
                "kind:55:0":('Herd','YokeBreak'),
                "kind:55:1:Roar":('Herd','SpiritRun'),
                "kind:55:1:Dig":('Herd','PillarNail'),
                "kind:55:1:Quicken":('Herd','CallTimber'),
                "kind:50:0":('Scarab','SpadeHead'),
                "kind:50:1:Bash":('Scarab','LapisRam'),
                "kind:50:1:Dig":('Scarab','ReturnBall'),
                "kind:50:1:Strip":('Scarab','PuffDome'),
                "kind:57:0":('Spineback','TailTeeth'),
                "kind:57:1:Volley":('Spineback','BlackQuills'),
                "kind:57:1:Dig":('Spineback','ClayBow'),
                "kind:57":('Spineback','ScuteFan'),
                "kind:51:0":('Pit','WristClick'),
                "kind:51:1:Rally":('Pit','BronzeLeaves'),
                "kind:51:1:Rip":('Pit','TwinSickle'),
                "kind:56:0":('Stormhide','SparkGap'),
                "kind:56:1:Brand":('Stormhide','SearingLeader'),
                "kind:56:1:Gust":('Stormhide','FrillBreath'),
                "kind:56:1:Bash":('Stormhide','SkyBone'),
                "kind:56:1:Volley":('Stormhide','SailSnap'),
                "kind:53:0":('Carapace','ShellPike'),
                "kind:53:1:Rally":('Carapace','HornPair'),
                "kind:53:1:Aegis":('Carapace','AmberDoor'),
                "kind:53:1:Bash":('Carapace','WingSlap'),
                "kind:65:0":('Briars','HedgeAxe'),
                "kind:65:1:Rally":('Briars','LeafOath'),
                "kind:65:1:Bash":('Briars','BriarFist'),
                "kind:65:1:Mirror":('Briars','GreenMail'),
                "kind:65:1:Rip":('Briars','SapBill'),
                "kind:64:0":('Kindling','ImpSpark'),
                "kind:64:1:Nova":('Kindling','ImpNova'),
                "kind:64:1:Brand":('Kindling','ImpPalm'),
                "kind:64:1:Volley":('Kindling','ImpFuse'),
                "kind:71:0":('Loom','GreySpindle'),
                "kind:71:1:Web":('Loom','SilkBed'),
                "kind:71:1:Plague":('Loom','SplitJar'),
                "kind:71:1:Strip":('Loom','GlassRake'),
                "kind:71:2:TimeBomb":('Loom','HangBrood'),
                'kind:61:0':('Breakwater','SaltHammer'),
                'kind:61:1:Guard':('Breakwater','CastShell'),
                'kind:61:1:Rip':('Breakwater','UrchinSplit'),
                'kind:67:0':('Kennel','WireFang'),
                'kind:67:1:Howl':('Kennel','FeverHowl'),
                'kind:67:1:Plague':('Kennel','RattleBreath'),
                'kind:67:1:Rip':('Kennel','RindBite'),
                'kind:69:0':('Vigil','SpiritSpark'),
                'kind:69:1:Purify':('Vigil','SpiritRelease'),
                'kind:69:1:Mend':('Vigil','SpiritMend'),
                'kind:69:1:Pulse':('Vigil','SpiritSteps'),
                'kind:70:0':('Sutures','AbattoirChop'),
                'kind:70:1:Dig':('Sutures','PailDrop'),
                'kind:70:1:Mark':('Sutures','RailHaunch'),
                'kind:70':('Sutures','RankRake'),
                'kind:60:0':('Burrows','RaspWheel'),
                'rule:Dig':('Burrows','ForkedBurrow'),
                'kind:60:1:Bash':('Burrows','TusksUp'),
                'kind:60:1:Mark':('Burrows','BaitLight'),
                'kind:60':('Burrows','SideBreach'),
                'kind:66:0':('Ribbons','EyeWeave'),
                'kind:66:1:Strip':('Ribbons','PorcelainPull'),
                'kind:66:1:Web':('Ribbons','PleatedSky'),
                'kind:66:1:Hush':('Ribbons','GauzeTide'),
                'kind:68:0':('Nightfall','SeerClaw'),
                'kind:68:1:Drain':('Nightfall','Keyhole'),
                'kind:68:1:Web':('Nightfall','HauntWeb'),
                'kind:81:3':('OldGrowth','RootBastion'),
                'kind:81:1:Roar':('Overstory','ForestCall'),
                'kind:81:1:Bash':('Overstory','BracketClub'),
                'kind:81:1:Aegis':('Overstory','UmbrellaBranch'),
                'kind:81:0':('Heartwood','AntlerRake'),
                'kind:81:1:Guard':('Heartwood','YearWheel'),
                'kind:83:0':('Bog','BogTalons'),
                'kind:83:1:Bash':('Bog','BankHammer'),
                'kind:83:1:Guard':('Bog','SedgeRampart'),
                'kind:83:1:Plague':('Bog','JellyBloom'),
                'basic:Sunder':('Mantle','KnuckleFault'),
                'kind:79:1:Dig':('Mantle','IronFurrow'),
                'kind:79:1:Mark':('Mantle','QuarryScript'),
                'kind:79:1:Bash':('Mantle','VitreousMaul'),
                'kind:79':('Mantle','MantleHeave'),
                'kind:77:0':('Channeler','Escapement'),
                'kind:77:1:Nova':('Channeler','ColdStrike'),
                'kind:77:1:Brand':('Channeler','FireScript'),
                'kind:77:1:Strip':('Channeler','VellumSeal'),
                'kind:77:1:Volley':('Channeler','CinderFan'),
                'kind:74:0':('Hatchling','Chirrup'),
                'kind:74:1:Dazzle':('Hatchling','SmutBall'),
                'kind:74:1:Volley':('Hatchling','TwinHiccup'),
                'kind:74:1:Nova':('Hatchling','FrozenBladder'),
                'kind:80:0':('Sapling','PodSling'),
                'kind:80:1:Mend':('Sapling','TwinSprouts'),
                'kind:80:1:Prolong':('Sapling','YearPulse'),
                'kind:80:1:Purify':('Sapling','TinnedRain'),
                'kind:76:0':('Phalanx','WyrmPick'),
                'kind:76:1:Rally':('Moves25','F76ScaleGong'),
                'kind:76:1:Mirror':('Phalanx','SilverScreen'),
                'kind:76:1:Mark':('Moves25','F76BroodCall'),
                'kind:78:0':('HandCasts14','F78HcStormTop'),
                'kind:78:1:Hush':('Weather','QuietEye'),
                'kind:78:1:Drain':('HandCasts14','F78HcEyeOfWind'),
                'kind:78:1:Gust':('HandCasts14','F78HcGust'),
                'kind:82:0':('HandCasts18','F82HcBlackberry'),
                'kind:82:1:Blight':('Bramble','WiltGarden'),
                'kind:82:1:Strip':('Bramble','HookedBriar'),
                'kind:82:1:Dazzle':('Bramble','GoldenPod'),
                'kind:92:0':('Alpine','HookClaws'),
                'kind:92:1:Guard':('Alpine','HornWatch'),
                'kind:92:1:Roar':('Alpine','SnowHowl'),
                'kind:94:0':('Bloodwork','FangSaw'),
                'kind:94:1:Rally':('Bloodwork','WarBrands'),
                'kind:94:1:Rip':('Bloodwork','BloodTethers'),
                'kind:75:0':('Ridgeline','HighSpark'),
                'kind:75:1:Nova':('Ridgeline','HailSplit'),
                'kind:75:1:Hush':('Ridgeline','Altitude'),
                'kind:75:1:Drain':('Ridgeline','BellVacuum'),
                'kind:75:1:Strip':('Ridgeline','WingPiston'),
                'kind:91:0':('Kiln','CinderEye'),
                'kind:91:1:Nova':('Kiln','QuenchedDome'),
                'kind:91:1:Plague':('Kiln','SulphurVent'),
                'kind:91:1:Strip':('Kiln','FoundryPour'),
                'kind:93:0':('Quarry','CobbleFist'),
                'kind:93:1:Bash':('Quarry','KnottedClub'),
                'kind:93:1:Dig':('Quarry','AntlerPick'),
                'kind:93:1:Mark':('Quarry','PaintSlab'),
                'kind:86:3':('Snow','ScentKill'),
                'kind:84:0':('Strider','QuillRuff'),
                'kind:84:1:Rip':('Strider','SpurKick'),
                'kind:84:1:Gust':('Strider','PlumeWheel'),
                'kind:45:0':('Mischief','BrewLadle'),
                'kind:45:1:Plague':('Mischief','Earthstar'),
                'kind:45:1:Dazzle':('Mischief','DustMoth'),
                'kind:45:1:Web':('Mischief','CatsCradle'),
                'kind:43:0':('Skyfair','StormKite'),
                'kind:43:1:Volley':('Skyfair','ArcChimes'),
                'kind:43:1:Gust':('Skyfair','WindSack'),
                'kind:43:1:Dazzle':('Skyfair','LionCenser'),
                'kind:40:0':('Clockyard','CuckooStrike'),
                'kind:40:1:Dig':('Clockyard','MoleDig'),
                'kind:40:1:Bash':('Clockyard','MonkeyWrench'),
                'kind:40:1:Volley':('Clockyard','TinFish'),
                'kind:42:0':('Highpass','FlintAxe'),
                'kind:42:1:Guard':('Highpass','BasaltSteps'),
                'kind:42:1:Bash':('Highpass','Bighorn'),
                'kind:42:1:Roar':('Highpass','MarmotCall'),
                'kind:35:0':('Oldwood','RootMaul'),
                'kind:35:1:Mark':('Oldwood','StumpReel'),
                'kind:35:1:Guard':('Oldwood','ConeGuard'),
                'kind:31:0':('Timberden','HiveClub'),
                'kind:31:1:Bash':('Timberden','RamSwing'),
                'kind:31:1:Guard':('Timberden','NestingBears'),
                'kind:31:1:Embolden':('Timberden','RubbingTree'),
                'kind:31:1:Mark':('Timberden','PawStamp'),
                'kind:32:0':('Manor','SourScent'),
                'kind:32:1:Drain':('Manor','StolenHours'),
                'kind:32:1:Nova':('Manor','IceChandelier'),
                'kind:33:0':('Mistwood','CrackNut'),
                'kind:33:1:Dig':('Mistwood','BuriedIdol'),
                'kind:33:1:Roar':('Mistwood','FrogChorus'),
                'kind:33:1:Embolden':('Mistwood','WarPaint'),
                'kind:38:0':('Highcrag','WindCups'),
                'kind:38:1:Gust':('Highcrag','CloudFace'),
                'kind:38:1:Plague':('Highcrag','ForkedTail'),
                'kind:38:2:Execute':('Highcrag','PlumbLine'),
                'basic:Rend':('Charnel','StoneWing'),
                'kind:36:1:Rip':('Charnel','BoneLash'),
                'kind:36:1:Howl':('Charnel','SkinPipes'),
                'kind:34:0':('Fathoms','SpitLance'),
                'kind:34:1:Brand':('Fathoms','HeadSpit'),
                'kind:34:1:Nova':('Fathoms','SaltNova'),
                'kind:34:1:Volley':('Fathoms','SixDrops'),
                'kind:34:1:Strip':('Fathoms','ThreeStreams'),
                'kind:19:0':('Ogrehold','RopedMillstone'),
                'kind:19:1:Dig':('Ogrehold','WrongStump'),
                'kind:19:1:Roar':('Ogrehold','LaughingQuoits'),
                'kind:19:1:Bash':('Ogrehold','GriddleBrow'),
                'kind:1:0':('Observatory','SparkComet'),
                'kind:1:1:Nova':('Observatory','SpikeNova'),
                'kind:1:1:Hush':('Observatory','StruckCircle'),
                'kind:1:1:Volley':('Observatory','FinnedMissiles'),
                'kind:1:1:Drain':('Observatory','CrystalGauntlet'),
                'kind:1':('Observatory','Thunderhead'),
                'kind:14:0':('Felpack','HornedYoke'),
                'kind:14:1:Blight':('Felpack','SmokePaw'),
                'kind:14:1:Mark':('Felpack','HuntPost'),
                'kind:14:1:Strip':('Felpack','SpellFeelers'),
                'kind:15:0':('Nightcourt','HornedSignetCast'),
                'kind:15:1:Web':('Nightcourt','FourPoster'),
                'kind:15:1:Drain':('Nightcourt','RentHand'),
                'kind:15:1:Plague':('Nightcourt','CarrionBats'),
                'kind:37:0':('Razorfen','DrillQuill'),
                'kind:37:1:Pounce':('Razorfen','CinchHoop'),
                'kind:37:1:Volley':('Razorfen','CrestRack'),
                'kind:37:1:Strip':('Razorfen','SnoutRush'),
                'kind:9:0':('Raidcamp','TuskWheel'),
                'kind:9:1:Rally':('Raidcamp','RaidTotem'),
                'kind:9:1:Rip':('Raidcamp','WolfAxe'),
                'kind:9:1:Roar':('Raidcamp','SiegeHorn'),
                'kind:9:1:Embolden':('Raidcamp','FuryStone'),
                'kind:9:2:WarSong':('Raidcamp','DrumSong'),
                'kind:18:0':('Canopy','ThongFang'),
                'rule:Pounce':('Canopy','TempleGuardian'),
                'kind:18:1:Mark':('Canopy','LeafStand'),
                'kind:18:1:Rip':('Canopy','TigerRake'),
                'kind:11:0':('Crypt','CoffinNail'),
                'kind:11:1:Mark':('Crypt','FuneralWreaths'),
                'kind:11:1:Guard':('Crypt','ShoulderWall'),
                'kind:11:1:Bash':('Crypt','DiggerSpade'),
                'kind:3:0':('Riverpaw','HexFork'),
                'kind:3:1:Pounce':('Riverpaw','AnvilDrop'),
                'kind:3:1:Rip':('Riverpaw','RuttedWheel'),
                'kind:3:1:Roar':('Riverpaw','PackSupper'),
                'kind:73:0':('Nightwatch','RustFalchion'),
                'kind:73:1:Guard':('Nightwatch','CrossedWatch'),
                'kind:73:1:Bash':('Nightwatch','RungHelm'),
                'kind:73:1:Shield':('Nightwatch','StoneKnights'),
                'kind:72:0':('Pestilence','PlagueClapper'),
                'kind:72:1:Hush':('Pestilence','FesteringHand'),
                'kind:72:1:Drain':('Pestilence','SepticReach'),
                'kind:72:1:Blight':('Pestilence','RolledHead'),
                'kind:87:0':('Cackle','Acacia'),
                'kind:87:1:Drain':('Cackle','MummersCap'),
                'kind:87:1:Howl':('Cackle','LaughSpots'),
                'kind:87:1:Rip':('Cackle','BandedHorns'),
                'kind:87:1:Riposte':('Cackle','SentinelJaws'),
            }
            if key in retouch:
                part,method=retouch[key]
                file=f'godot/scripts/Sculpted{part}.cs'
                ref=(file,next(i+1 for i,s in enumerate((ROOT/file).read_text('utf8').splitlines()) if f'float {method}(' in s))
            info=('Retained' if key in art else 'Individual',None,None,None,None,f'{ref[0]}:{ref[1]}')
        else:
            form=forms.pop((family,title))
            db.execute('insert into drawing values(?,?,?)',(key,form['sculpt'],form['contact']))
            # These studies keep their drafts in drawing and use a dedicated
            # assembly in the runtime. Link the actual construction in review.
            custom={
                "catalog:Scarlet Champion:1:Axe Hook":('Ravager','EmberCrook'),
                "catalog:Scarlet Champion:2:Shoulder Check":('Ravager','RamPauldron'),
                "catalog:Scarlet Champion:2:Split Mail":('Ravager','ParsedLinks'),
                "book:Halden":('Ravager','KindledCrescent'),
                "book:Ulric":('Ravager','CounterQuern'),
                "book:Bastian":('Ravager','ScarletCarpet'),
                "book:Conradin":('Ravager','BracedSpring'),
                "book:Gervais":('Ravager','RisingPeal'),
                "catalog:Scarlet Commander:1:Mace Drill":('Marshal','DrillCrown'),
                "catalog:Scarlet Commander:2:March":('Marshal','MarchingGreaves'),
                "catalog:Scarlet Commander:2:Brace":('Marshal','WhiteGorget'),
                "book:Roderic":('Marshal','ScaldingSeal'),
                "book:Edmund":('Marshal','CourierPennons'),
                "book:Baldwin":('Marshal','WindCharger'),
                "book:Leofric":('Marshal','RaisedHand'),
                "book:Mortimer":('Marshal','IronBalance'),
                "book:Pogo":('Strider','SkySteps'),
                "book:Wally":('Strider','ThrownSod'),
                "book:Dash":('Strider','DustRunner'),
                "book:Peep":('Strider','LongNeck'),
                "book:Scruff":('Strider','CrossedQuills'),
                "book:Fizbit":('Mischief','OldBoot'),
                "book:Glib":('Mischief','GreybeardJug'),
                "book:Noggle":('Mischief','Fingerpost'),
                "book:Puck":('Mischief','HoneyStick'),
                "book:Skritch":('Mischief','SprungBox'),
                "book:Arashi":('Skyfair','StormJunk'),
                "book:Isumi":('Skyfair','EndlessKnot'),
                "book:Hayate":('Skyfair','PaperCrane'),
                "book:Kohaku":('Skyfair','Pinwheels'),
                "book:Renmei":('Skyfair','RoofFalls'),
                "book:Hotshot":('Clockyard','GaugeBurst'),
                "book:Bilge":('Clockyard','BoringHead'),
                "book:Cogsworth":('Clockyard','CoalTrain'),
                "book:Sparky":('Clockyard','ValveParasols'),
                "book:Rivnut":('Clockyard','RustWorks'),
                "book:Rorik":('Highpass','CorniceFall'),
                "book:Haldur":('Highpass','ShaleFall'),
                "book:Sten":('Highpass','HillSlide'),
                "book:Einar":('Highpass','FirstLight'),
                "book:Vigdar":('Highpass','ScreeBird'),
                "book:Oakley":('Oldwood','RootBridge'),
                "book:Osier":('Oldwood','GreenHeart'),
                "book:Wendel":('Oldwood','MatPull'),
                "book:Hawthorn":('Oldwood','HedgeKnight'),
                "book:Grumble":('Oldwood','SapTap'),
                "book:Orok":('Timberden','FishDrum'),
                "book:Nenuk":('Timberden','EvenCups'),
                "book:Hamu":('Timberden','BeastPanels'),
                "book:Pala":('Timberden','TwistDrum'),
                "book:Grumm":('Timberden','MotherBear'),
                "book:Leonora":('Manor','BrokenHarp'),
                "book:Edith":('Manor','LockedAway'),
                "book:Odette":('Manor','PipesScream'),
                "book:Rosamund":('Manor','WhiteRoses'),
                "book:Sybil":('Manor','StorkScissors'),
                "book:Bondo":('Mistwood','RollingBall'),
                "book:Uba":('Mistwood','LogDrum'),
                "book:Kemba":('Mistwood','NightNest'),
                "book:Nuru":('Mistwood','BridgeFalls'),
                "book:Goro":('Mistwood','ApeChain'),
                "book:Toruk":('Highcrag','GlassHornets'),
                "book:Keela":('Highcrag','SwallowingSock'),
                "book:Azra":('Highcrag','EchoPeaks'),
                "book:Drask":('Highcrag','ComingBack'),
                "book:Gnaw":('Charnel','HoppingLedger'),
                "book:Fletcher":('Charnel','TombRobbers'),
                "book:Giblet":('Charnel','OtherTeeth'),
                "book:Grin":('Charnel','ChargingTable'),
                "book:Morsel":('Charnel','TurnedMeat'),
                "book:Krathos":('Fathoms','BoiledSea'),
                "book:Pelagos":('Fathoms','ClosingThroat'),
                "book:Vissara":('Fathoms','Undertow'),
                "book:Echara":('Fathoms','SilentWaterline'),
                "book:Kuul":('Fathoms','SevenDeep'),
                "book:Grok":('Ogrehold','TwoFists'),
                "book:Umbo":('Ogrehold','BellyFlop'),
                "book:Kragg":('Ogrehold','LooseLedge'),
                "book:Lug":('Ogrehold','GreatClap'),
                "book:Ogg":('Ogrehold','PatchworkLine'),
                "book:Maud":('Observatory','EbbAndFlow'),
                "book:Elowen":('Observatory','GlassCells'),
                "book:Sabine":('Observatory','FallenStars'),
                "book:Heloise":('Observatory','InvertedScript'),
                "catalog:Human Wizard:4:Static Lock":('Observatory','StaticHand'),
                "book:Korgul":('Felpack','KennelRaid'),
                "book:Vezran":('Felpack','SpellMuzzle'),
                "book:Durmak":('Felpack','SnappedLeash'),
                "book:Agreth":('Felpack','SoulBowl'),
                "book:Xorath":('Felpack','IronLeash'),
                "book:Sathrion":('Nightcourt','BurntPortrait'),
                "book:Malveth":('Nightcourt','StandingGlass'),
                "book:Orbazul":('Nightcourt','RearingMare'),
                "book:Valtheris":('Nightcourt','PaleContract'),
                "book:Nerazoth":('Nightcourt','EmptyThrones'),
                "book:Ruzka":('Razorfen','TripleBarb'),
                "book:Tukka":('Razorfen','ScoutHedgehog'),
                "book:Krik":('Razorfen','PinningQuill'),
                "book:Pokka":('Razorfen','PricklyPear'),
                "book:Zurg":('Razorfen','OpeningThorn'),
                "book:Drekul":('Raidcamp','AxeRelay'),
                "book:Hargan":('Raidcamp','PlunderStores'),
                "book:Moktar":('Raidcamp','SunChariot'),
                "book:Zurgash":('Raidcamp','RaidPillory'),
                "book:Kadjo":('Canopy','BentCanes'),
                "book:Mosi":('Canopy','RiverTeeth'),
                "book:Ruma":('Canopy','VineLog'),
                "book:Taji":('Canopy','GrassMantis'),
                "book:Baku":('Canopy','PitcherPride'),
                "book:Torren":('Crypt','RibGate'),
                "book:Osric":('Crypt','IceCoffins'),
                "book:Halvard":('Crypt','BoneTrap'),
                "book:Edrin":('Crypt','ReliquaryLine'),
                "book:Morcant":('Crypt','ManyElbows'),
                "book:Gnasher":('Riverpaw','ScrapFlail'),
                "book:Brugg":('Riverpaw','RiverHook'),
                "book:Riff":('Riverpaw','LooseScarecrow'),
                "book:Lops":('Riverpaw','TroddenRake'),
                "book:Grizzik":('Riverpaw','PawBrand'),
                "book:Vance":('Nightwatch','BoneMuster'),
                "book:Bertram":('Nightwatch','DrownedPike'),
                "book:Emmett":('Nightwatch','TurnpikeArm'),
                "book:Aldric":('Nightwatch','SentryLine'),
                "book:Wulfric":('Nightwatch','SpineLash'),
                "book:Clive":('Pestilence','FeverBreath'),
                "book:Otis":('Pestilence','LeadFeet'),
                "book:Wilf":('Pestilence','StaleLungs'),
                "book:Merry":('Pestilence','LastMeal'),
                "book:Barnaby":('Pestilence','SporeWind'),
                "catalog:Scarlet Inquisitor:1:Censure":('Tribunal','CensorsPen'),
                "catalog:Scarlet Inquisitor:2:Accuse":('Tribunal','ChainedLedger'),
                "catalog:Scarlet Inquisitor:2:Absolution":('Tribunal','SilverEwer'),
                "catalog:Dwarf Rifleman:1:Flintlock":('Musketry','LeadBall'),
                "catalog:Dwarf Rifleman:2:Sight In":('Musketry','ApertureShot'),
                "catalog:Dwarf Rifleman:2:Powder Shot":('Musketry','PaperWad'),
                "book:Bram":('Musketry','SecondRound'),
                "book:Keldan":('Musketry','BuckleBore'),
                "book:Flint":('Musketry','SkipTracer'),
                "book:Torvald":('Musketry','ShootingBlind'),
                "book:Dolm":('Musketry','PowderKeg'),
                "book:Calanthe":('Pollen','ResinWick'),
                "book:Nymira":('Pollen','TipRain'),
                "book:Thessa":('Pollen','BudStep'),
                "book:Liora":('Pollen','BackBloom'),
                "book:Bryony":('Pollen','BudLock'),
                "book:Lethan":('TwoGlade','TwoHawthornNave'),
                "book:Olyndor":('TwoGlade','TwoBirchScroll'),
                "book:Orestan":('TwoGlade','TwoRipeFurrow'),
                "book:Sylvar":('TwoGlade','TwoHeartHusk'),
                **two_matter.routes(),
                "book:Gorger":('Marsh','RollScute'),
                "book:Latch":('Marsh','StillPulse'),
                "book:Mako":('Marsh','BogPrint'),
                "book:Oldsnap":('Marsh','BankEyes'),
                "book:Borchu":('Steppe','CanterThree'),
                "book:Altai":('Steppe','RushShot'),
                "book:Yesun":('Steppe','PaleRun'),
                "book:Khasar":('Steppe','LastCircuit'),
                "book:Rufus":('Leeward','KiteShred'),
                "book:Croak":('Leeward','KiteLift'),
                "book:Quaver":('Leeward','KiteDraft'),
                "book:Lark":('Leeward','KiteShade'),
                "book:Ragwing":('Leeward','KiteBasket'),
                "book:Clack":('Tidepool','BarnacleGuard'),
                "book:Otto":('Tidepool','SaltLock'),
                "book:Skipper":('Tidepool','HeelSpur'),
                "book:Pearl":('Tidepool','CarapaceRiposte'),
                "book:Midge":('Tidepool','SplitNut'),
                "book:Grunter":('Sounder','RisingIvory'),
                "book:Bolo":('Sounder','SowFurrow'),
                "book:Nutter":('Sounder','PullStump'),
                "book:Oats":('Sounder','GhostHerd'),
                "book:Tusk":('Sounder','TurnBristle'),
                "book:Kiri":('Sunclaw','TripleRake'),
                "book:Tavo":('Sunclaw','ToeClamp'),
                "book:Zeka":('Sunclaw','SkimCut'),
                "book:Iksu":('Sunclaw','WoundTrail'),
                "book:Szik":('Sunclaw','EmberTheft'),
                "book:Volani":('Voodoo','PaintedBreath'),
                "book:Zanjal":('Voodoo','StolenSong'),
                "catalog:Troll Magi:4:Venom Pact":('Voodoo','PactVeins'),
                "book:Nyras":('WildOrchard','BinderRoots'),
                "book:Pheron":('WildOrchard','PollenWind'),
                "book:Ilthar":('WildOrchard','ScorchFlowers'),
                "book:Zathris":('WildOrchard','HungFruit'),
                "book:Selkir":('SlateEyes','Sediment'),
                "book:Drazzi":('SlateEyes','VeinMirror'),
                "book:Ithis":('SlateEyes','RayFault'),
                "book:Nesh":('SlateEyes','CrawlStone'),
                "book:Lyriss":('Canticle','BrineCouplet'),
                "book:Vashira":('Canticle','PumpReef'),
                "book:Ashalyn":('Canticle','AirBelow'),
                "book:Sythren":('Canticle','DissonantCry'),
                "book:Kestia":('Gales','CuttingSqualls'),
                "book:Ivara":('Gales','Sliptube'),
                "book:Shrike":('Gales','RakingFan'),
                "book:Aella":('Gales','ThunderGuide'),
                "book:Veskra":('Gales','CopperPeal'),
                "book:Crimp":('Spool','SnareKnot'),
                "book:Purl":('Spool','SpitGland'),
                "book:Skein":('Spool','LowTrip'),
                "book:Bobbin":('Spool','LifeThread'),
                "book:Spindle":('Spool','StayPress'),
                "book:Ursa":('Honey','SnowHollow'),
                "book:Barley":('Honey','RiverPaw'),
                "book:Mellor":('Honey','HangingHide'),
                "book:Orso":('Honey','BloodFan'),
                "book:Murlo":('LowWater','ShoalFins'),
                "book:Brrgl":('LowWater','BaitSphere'),
                "book:Glippa":('LowWater','PearlDiver'),
                "book:Oggle":('LowWater','MudSalve'),
                "book:Scirocco":('Skyward','FirstBreath'),
                "book:Mistral":('Skyward','AirPocket'),
                "book:Chinook":('Skyward','CloudComb'),
                "book:Etesia":('Skyward','WindReversal'),
                "book:Nibs":('Pithead','SplitRoof'),
                "book:Dipper":('Pithead','OreSeam'),
                "book:Pickles":('Pithead','LostAxle'),
                "book:Tupp":('Pithead','Votive'),
                "book:Soot":('Pithead','ClaimStamp'),
                "book:Redmond":('Highwaymen','RedSash'),
                "book:Hobbes":('Highwaymen','CutPouch'),
                "book:Kit":('Highwaymen','TripGate'),
                "book:Larkin":('Highwaymen','ChalkCross'),
                "book:Sly":('Highwaymen','RedWake'),
                "book:Grubbin":('Chrysalis','UnderSkin'),
                "book:Niblet":('Chrysalis','AcidPincers'),
                "book:Pudding":('Chrysalis','LarvalCast'),
                "book:Muck":('Chrysalis','SpiralEar'),
                "book:Squeak":('Echolocation','SanguineDive'),
                "book:Echo":('Echolocation','BloodDonor'),
                "book:Ziggy":('Echolocation','GlassFlutter'),
                "book:Pipistrel":('Echolocation','SoundMap'),
                "book:Murk":('Echolocation','SonicTrap'),
                "catalog:Phoenix:1:Sun Spark":('Daybreak','DaySkip'),
                "catalog:Phoenix:2:New Dawn":('Daybreak','LitHorizon'),
                "catalog:Phoenix:2:Ash Rain":('Daybreak','AshCarpet'),
                "book:Isarn":('Aerie','FerryWind'),
                "book:Aster":('Aerie','BranchRescue'),
                "catalog:Core Hound:1:Twin Maw":('Furnace','DoubleScissor'),
                "catalog:Core Hound:2:Cinder Collar":('Furnace','EmberBand'),
                "catalog:Core Hound:2:Twin Howl":('Furnace','ForkedCall'),
                "book:Furnace":('Furnace','KilnMaw'),
                "book:Cobalt":('Furnace','BlueWatch'),
                "book:Sinter":('Furnace','MagmaDivide'),
                "book:Aurex":('Furnace','LintelGuard'),
                "book:Slag":('Furnace','HungryTwins'),
                "book:Fenric":('Den','ThreadBite'),
                "book:Bracken":('Den','WhiteRidge'),
                "book:Merrick":('Moonhunt','PursuitFurrows'),
                "book:Silas":('Moonhunt','SpineFrenzy'),
                "book:Oswin":('Vanguard','OswinReturn'),
                "book:Rourke":('Vanguard','FieldOfAsh'),
                "book:Khezz":('Sentinel','CrackingGlaze'),
                "book:Othik":('Sentinel','VaultingBrood'),
                "book:Rekkis":('Sentinel','InterlockShell'),
                "book:Anukhet":('Sentinel','SilkenEgg'),
                "book:Vurz":('Sentinel','LowPiercer'),
                "book:Rumble":('Herd','WarBarding'),
                "book:Noma":('Herd','HerdBreak'),
                "book:Tamka":('Herd','DoubleHoof'),
                "book:Torob":('Herd','HideCarry'),
                "book:Dun":('Herd','CallReply'),
                "book:Djet":('Scarab','DuneCrest'),
                "book:Kheti":('Scarab','WetCap'),
                "book:Sefu":('Scarab','GritVeil'),
                "book:Aton":('Scarab','GoldHusk'),
                "book:Nebet":('Scarab','SandNoose'),
                "book:Ozu":('Spineback','RollScale'),
                "book:Rekk":('Spineback','RidgeTurn'),
                "book:Chako":('Spineback','DarkPin'),
                "book:Kraal":('Spineback','SpringCrest'),
                "book:Qar'zul":('Pit','ChalkFist'),
                "book:Vekris":('Pit','JawDance'),
                "book:Krixan":('Pit','BloodLash'),
                "book:Tal'qir":('Pit','PryGuard'),
                "book:Xoth":('Pit','PitClap'),
                "book:Unka":('Stormhide','ArcPoles'),
                "book:Kovu":('Stormhide','IonVeil'),
                "book:Drumm":('Stormhide','GroundBack'),
                "book:Razix":('Carapace','SawWall'),
                "book:Nekara":('Carapace','AmberSplit'),
                "book:Tishet":('Carapace','QuillRank'),
                "book:Qirasha":('Carapace','WingDive'),
                "book:Vel'keth":('Carapace','VowStone'),
                "book:Rhokkar":('Briars','RosePennon'),
                "book:Burga":('Briars','BarbWard'),
                "book:Tazok":('Briars','RootLash'),
                "book:Oggra":('Briars','BrokenFork'),
                "book:Kazrun":('Briars','DewPoint'),
                "book:Zippik":('Kindling','GroundBrush'),
                "book:Fizzle":('Kindling','IronEmbers'),
                "book:Nix":('Kindling','PaperWhite'),
                "book:Greeble":('Kindling','PaperBurst'),
                "book:Zob":('Kindling','OilRun'),
                "book:Nerubi":('Loom','FloorNursery'),
                "book:Thrix":('Loom','EarlyHatch'),
                "book:Akhen":('Loom','GraveSew'),
                "book:Zol'tek":('Loom','LastCluster'),
                'book:Krazik':('Breakwater','LineBeak'),
                'book:Ullo':('Breakwater','IcePliers'),
                'book:Drozz':('Breakwater','SeaRamp'),
                'book:Basha':('Breakwater','PearlHinge'),
                'book:Orlok':('Breakwater','CrustBreak'),
                'book:Brutus':('Kennel','SepticCord'),
                'book:Ripper':('Kennel','ShearVeil'),
                'book:Scab':('Kennel','RushPack'),
                'book:Bones':('Kennel','StrawTrap'),
                'book:Mottle':('Kennel','FrothJaw'),
                'book:Edwyn':('Vigil','LastWick'),
                'book:Elspeth':('Vigil','FogGate'),
                'book:Ansel':('Vigil','SeedChorus'),
                'book:Blythe':('Vigil','HeartWard'),
                'book:Marion':('Vigil','WatchFlame'),
                'book:Tallow':('Sutures','RunningKnot'),
                'book:Hitches':('Sutures','WardPatch'),
                'book:Buttons':('Sutures','BellyShout'),
                'book:Thread':('Sutures','SeamRiposte'),
                'book:Gullet':('Burrows','GulletSpill'),
                'book:Jib':('Burrows','TimberFault'),
                'book:Corkscrew':('Burrows','DrawUnder'),
                'book:Molar':('Burrows','TurnCollapse'),
                'book:Sathia':('Recital','KnotOfFire'),
                'book:Merise':('Recital','FrostSteps'),
                'book:Lilika':('Recital','EchoHarp'),
                'book:Estelle':('Recital','VelvetSun'),
                'book:Vesper':('Recital','TouchOfNight'),
                'book:Ellis':('Nightfall','ForgeSnare'),
                'book:Lorne':('Nightfall','BorrowedFaces'),
                'book:Hush':('Nightfall','BreathLock'),
                'book:Perrin':('Nightfall','LoomSoul'),
                'book:Veil':('Nightfall','ShadowFlight'),
                'book:Granthir':('OldGrowth','SpiralCork'),
                'book:Orroth':('OldGrowth','LotusCanopy'),
                'book:Melandor':('OldGrowth','BraidedHeave'),
                'book:Aurelon':('OldGrowth','SolarClearing'),
                'book:Tharnok':('OldGrowth','LastSeed'),
                'book:Boggart':('Bog','PitchCold'),
                'book:Sedge':('Bog','FenBreaker'),
                'book:Wicker':('Bog','SiltDrain'),
                'book:Burr':('Bog','RushBasket'),
                'book:Peat':('Bog','DrownPalm'),
                'book:Tiderock':('Mantle','Aqueduct'),
                'book:Galerock':('Mantle','ReturnShoulder'),
                'book:Dawnrock':('Mantle','ShelterVault'),
                'book:Duskrock':('Mantle','LateralSlip'),
                'book:Razhel':('Channeler','BoreThrough'),
                'book:Ithrys':('Channeler','HotFilament'),
                'book:Syrion':('Channeler','FoehnWind'),
                'book:Auron':('Channeler','SunPuncture'),
                'book:Vezara':('Channeler','LookingGlass'),
                'book:Piri':('Hatchling','PilotLight'),
                'book:Mizu':('Hatchling','FiredClay'),
                'book:Tavi':('Hatchling','DustLanes'),
                'book:Lumi':('Hatchling','WickerWard'),
                'book:Oxi':('Hatchling','CubRoar'),
                'book:Piproot':('Sapling','SeedMantle'),
                'book:Willow':('Sapling','RainVeils'),
                'book:Hazel':('Sapling','UnfurlDew'),
                'book:Birch':('Sapling','SplitRoot'),
                'book:Yew':('Sapling','NightCanopy'),
                'book:Skarven':('Phalanx','EmberEgg'),
                'book:Kalthos':('Phalanx','SpearLine'),
                'book:Oranth':('Phalanx','ClosedRanks'),
                'book:Dorvian':('Phalanx','SunBrace'),
                'book:Belrak':('Phalanx','PikeLunge'),
                'book:Cinderwake':('Weather','ThunderRoll'),
                'book:Cloudburst':('Weather','StormAnvil'),
                'book:Galeheart':('Weather','WindRunner'),
                'book:Sunshower':('Weather','SolarSquall'),
                'book:Duskfall':('Weather','BlackSky'),
                'book:Briar':('Bramble','SeedRain'),
                'book:Nettles':('Bramble','BarkLariat'),
                'book:Thistle':('Bramble','WeedSnare'),
                'book:Blossom':('Bramble','HoneyBell'),
                'book:Hemlock':('Bramble','HungerCup'),
                'book:Knut':('Alpine','DriftWall'),
                'book:Ulf':('Alpine','GlacialHaul'),
                'book:Ygvar':('Alpine','PowderFront'),
                'book:Hrundi':('Alpine','PeakHammer'),
                'book:Grendel':('Alpine','GrendelFault'),
                'book:Zul\'rok':('Bloodwork','FuryCombo'),
                'book:Tazjin':('Bloodwork','BloodReprisal'),
                'book:Jamba':('Bloodwork','SlateCharge'),
                'book:Akil':('Bloodwork','FeastCrescents'),
                'book:Jinzak':('Bloodwork','ReckoningHook'),
                'book:Kyranna':('Ridgeline','RidgeFlight'),
                'book:Solonar':('Ridgeline','RisingCrest'),
                'book:Drazel':('Ridgeline','CliffHunter'),
                'book:Kharzul':('Kiln','LavaTrack'),
                'book:Morvax':('Kiln','SteamVessels'),
                'book:Zarek':('Kiln','SearingWind'),
                'book:Ormaz':('Kiln','BurningFuse'),
                'book:Valthok':('Kiln','Backburn'),
                'book:Grubnak':('Quarry','FlintSkip'),
                'book:Drog':('Quarry','BellySlam'),
                'book:Bork':('Quarry','PryBar'),
                'book:Tugg':('Quarry','Heckle'),
                'book:Murg':('Quarry','LooseRock'),
                'book:Cackle':('Cackle','PackFrenzy'),
                'book:Zizi':('Cackle','SplitSpoils'),
                'book:Yip':('Cackle','HuntCall'),
                'book:Jinx':('Cackle','LastLaugh'),
                'book:Snicker':('Cackle','CacklingChorus'),
                'book:Rajesh':('Jungle','StripeRush'),
                'book:Devi':('Jungle','RipCover'),
                'book:Shani':('Jungle','RunningLeap'),
                'book:Ravi':('Jungle','HiddenClaws'),
                'book:Balin':('Jungle','LastStripe'),
                'catalog:Tauren Shaman:1:Stone Tip':('Prairie','KnapStone'),
                'catalog:Tauren Shaman:2:Bison Call':('Prairie','BisonCall'),
                'catalog:Tauren Shaman:2:Spirit Rain':('Prairie','SpiritRain'),
                'book:Hokan':('Prairie','BloodDrum'),
                'book:Naya':('Prairie','RiverStone'),
                'book:Tahu':('Prairie','RunningDrum'),
                'book:Oru':('Prairie','RainStick'),
                'book:Sela':('Prairie','OldRoots'),
                'book:Kaori':('Snow','EmberPounce'),
                'book:Sirael':('Snow','SnowSprint'),
                'book:Aluna':('Snow','WhiteFang'),
                'book:Vasha':('Snow','LongWinter'),
                'book:Velastrasz':('Treasury','SealVault'),
                'book:Orygos':('Treasury','RendVault'),
                'book:Theralis':('Treasury','ThiefScale'),
                'book:Caladormu':('Treasury','GildedPrison'),
                'book:Zerythia':('Treasury','VoidTithe'),
                'catalog:Devilsaur:1:Rake':('Hunt','OuterRake'),
                'catalog:Devilsaur:2:Quarry Cry':('Hunt','QuarryCry'),
                'catalog:Devilsaur:2:Slam':('Hunt','HipSlam'),
                'book:Gorak':('Hunt','ApexHunt'),
                'book:Noxis':('Hunt','JawAges'),
                'book:Razan':('Hunt','RaceBeast'),
                'book:Grond':('Hunt','Territory'),
                'book:Skarr':('Hunt','BoneKing'),
                'catalog:Doomguard:1:Glaive Rend':('Glaive','GlaiveRend'),
                'catalog:Doomguard:2:Execution Mark':('Glaive','ExecutionMark'),
                'catalog:Doomguard:2:Judgment':('Glaive','IronJudgment'),
                'book:Dravok':('Sentence','FinalSentence'),
                'book:Neth':('Appeal','LastAppeal'),
                'book:Kraz':('Sentence','SoulTax'),
                'book:Urel':('Sentence','GallowsStep'),
                'book:Vorash':('Sentence','Condemned'),
                'catalog:Goblin Shredder:2:Rotor Rush':('Rivets','RotorRush'),
                'catalog:Goblin Shredder:2:Strip Rivets':('Rivets','StripRivets'),
                'book:Syrak':('Fork','SplitHorizon'),
                'book:Rivra':('Fork','FrozenFork'),
                'book:Drel':('Locker','ChainLocker'),
                'book:Oros':('Moorings','DeepAnchor'),
                'book:Montero':('Moorings','WeighAnchor'),
                'catalog:Sea Giant:2:Keelhaul':('Shipwright','Keelhaul'),
                'catalog:Sea Giant:2:Deep Guard':('Shipwright','DeepGuard'),
                'book:Vidar':('Shipwright','Lifeboat'),
                'book:Sarissa':('Tides','CoralChorus'),
                'book:Ilyen':('Tides','MoonlitSpring'),
                'catalog:Sea Giant:1:Anchor Blow':('Breakers','AnchorBlow'),
                'book:Balmar':('Mooring','Mooring'),
                'book:Zareth':('Oracle','BlindingEye'),
                'book:Tharax':('Summit','SummitDive'),
                'book:Tharn':('Summit','WinterLock'),
                'book:Khuun':('Oracle','RoyalDecree'),
                'book:Gulch':('Mooring','MudTrap'),
                'book:Amelith':('Wells','Sunwell'),
                'catalog:Frost Wyrm:2:Pale Breath':('Frostline','Whiteout')
            }
            from three_casts import three_casts;custom.update(three_casts())
            source=form['source']
            if key in custom:
                sheet,number=source.split(':')
                db.execute("insert into library(key,subject,file,method,line,status,note,plan) values(?,?,?,?,?,?,?,?)",
                    ('shelf:drawn:'+key,title+' drawing',(HERE/sheet).relative_to(ROOT).as_posix(),'RenderScore',int(number),'shelved',str(form),'Earlier drawing'))
                db.execute("insert into shelf select * from library where key=?",('shelf:drawn:'+key,))
                file,method=custom[key]
                source=f'godot/scripts/Sculpted{file}.cs'
                code=(ROOT/source).read_text('utf8').splitlines()
                line=next(i+1 for i,s in enumerate(code) if 'float '+method+'(Casting c' in s)
                source+=f':{line}'
            info=('Individual' if key in custom else 'Drawn',spare['path'],form['sculpt'],form['contact'],spare['material'],source)
        db.execute('insert into preview values(?,?,?,?,?,?,?,?)',(key,'retained:'+key if key in art else key,*info))
    require(not forms and not scores and db.execute('select count(*) from preview').fetchone()[0]==1309,'preview gap')
    # A vocabulary overlap is a review prompt, never evidence of a duplicate by itself.
    by_word=defaultdict(set)
    for key,words in db.execute("""select key,subject from library where plan in ('Reserved','Boss','Preview')
        union select distinct proposed_key,motion from direction where decision in ('New','Replace')"""):
        for w in re.findall('[a-z]{4,}',words.lower()):
            by_word[w.rstrip('s')].add(key)
    pairs=defaultdict(list)
    for word,keys in by_word.items():
        if 1<len(keys)<10:
            for x in sorted(keys):
                for y in sorted(keys):
                    if x<y:pairs[x,y].append(word)
    db.executemany('insert into overlap values(?,?,?)',((x,y,' '.join(sorted(w))) for (x,y),w in sorted(pairs.items()) if len(w)>1))
    db.executescript("""
        create view families as select batch,family,count(distinct member) members,count(*) placements,
            count(distinct proposed_key) visuals,count(distinct style) styles from direction group by family;
        create view needs_work as select * from direction where decision not in ('Keep','Staged preview');
        create view review as select d.*,p.tour_key,p.execution,p.path,p.main_part,p.detail_part,p.material,p.source
            from direction d join preview p on p.key=d.proposed_key;
    """)
    require(db.execute('select count(*) from families where members=5').fetchone()[0]==150,'family gap')
    require(db.execute('select count(*) from direction').fetchone()[0]==2280,'slot gap')
    require(not db.execute('select proposed_key from direction where slot=3 group by proposed_key having count(*)>1').fetchall(),'shared signatures')
    require(not db.execute('select * from direction join shelf on proposed_key=key').fetchall(),'shelf still in use')
    for query in ['select decision,count(*),count(distinct proposed_key) from direction group by decision',
                  'select plan,count(*) from library group by plan','select style,count(*) from direction where slot=3 group by style']:
        for line in db.execute(query):print(*line)
    db.commit()
    with sqlite3.connect(folder/'Spellcraft.sqlite') as dest:
        db.backup(dest)
    with (folder/'Spellcraft.csv').open('w',encoding='utf-8-sig',newline='') as f:
        write=csv.writer(f)
        data=db.execute('select * from review order by batch,family,element,slot')
        write.writerow([column[0] for column in data.description])
        write.writerows(data)
    db.close()

if __name__=='__main__':
    p=argparse.ArgumentParser()
    p.add_argument('folder',type=Path)
    args=p.parse_args()
    register(args.folder)
