using ScrollsAndSlots.Game.Core;

namespace War;

// Buffs come before Weak and debuffs from Weak on. Keep that order: cleansing, stripping and the plates rely on it.
public enum Aura { Power, Guard, Haste, Focus, Immunity, Invincible, Regen, Fury, Endure, Defend, Counter, Reflect, SoulWard, Threat,
    Weak, Break, Slow, Poison, HealBlock, Freeze, Stun, Sleep, Silence, Provoke, Blind, Brand, BuffBlock, Bomb, Oblivion }
public sealed partial class Fighter
{
    // Counts persist on the fighter when a wave ends or a raid squad hands off.
    public int Actions,Dealt,Taken,Recovered,Absorbed,Debuffs;
    public int Id,Kind,Model,Hp,Max,Atk,Def,Speed,Crit=15,Damage=50,Accuracy,Resist=15,Bar,Shield;
    public string Name="";
    public School School;
    public bool Enemy=>Id<0;
    public bool Alive=>Hp>0;
    public bool Boss,MidBoss,Awakened;
    // Turns until each slot is ready again. Slot 3 is the fourth skill, or the rest of a passive that has fired.
    public int[] Cool=[0,0,0,0];
    public Dictionary<Aura,int> Effects=[];
    public Dictionary<Set,int> Sets=[];
    /// <summary>Who provoked this unit and who defends it, by id. The damage a planted bomb will do.</summary>
    public int Taunter,Guardian,Charge;
    /// <summary>Turns left on each dose of poison, three at most. Each dose burns on its own.</summary>
    public List<int> Doses=[];
    public const int MaxDoses=3;
    public bool Has(Aura a)=>Effects.ContainsKey(a);
    /// <summary>Puts an effect on the unit, or refreshes it. False when a buff was refused by Buff Block.</summary>
    public bool Buff(Aura a,int ticks=2){
        if(a<Aura.Weak&&Has(Aura.BuffBlock))return false;
        Effects[a]=Math.Max(ticks,Effects.GetValueOrDefault(a));
        return true;
    }
    public bool Disabled=>Has(Aura.Freeze)||Has(Aura.Stun)||Has(Aura.Sleep);
    public int Pace=>Math.Max(1,Speed*(Has(Aura.Haste)?130:100)/(Has(Aura.Slow)?140:100));
    public Family Family=>Book.Families[Kind];
    public Book.Order? Variant=>Book.Variants[Kind];
    public string Bonus=>Variant is {} v?Book.Bonuses[v.Effect]:"";
    public int Style=>Variant?.Style??Kind;
    public string Skill(int i)=>(Boss||MidBoss?Model:0) switch{
        2353=>new[]{"Void Bolt","Shadow Bind","Arugal’s Curse"}[i],
        11121=>new[]{"Magma Blast","Lava Surge","Sulfuras"}[i],
        3222=>new[]{"Spectral Cut","Veil of Shadow","Haunted Feast"}[i],
        12110=>new[]{"Stone Fist","Eruption","Magma Shackles"}[i],
        _=>i==3?Fourth!.Name:i==2?Kit.Signature.Name:i==1?Kit.Second.Name:Family.Skills[i]};
    public Book.Trait Trait=>Book.Traits[Kind];
    public string Icon(int slot)=>IndependentBoss?Book.SkillIcon(Kind,slot,Model):slot switch{
        1=>Kit.Second.Icon,2=>Kit.Signature.Icon,_=>Book.SkillIcon(Kind,slot)};
    /// <summary>The tile of the fourth slot: the family's passive tile, or its leader tile when it has none.</summary>
    public string FourthIcon=>Book.SkillIcon(Kind,4);
    /// <summary>The family's fourth slot, if it has one. A named boss has its own kit and none.</summary>
    public Book.Fourth? Fourth=>!IndependentBoss&&Book.HasFourth(Book.Fourths[Kind],Family.Stars,School)?Book.Fourths[Kind]:null;
    public int Slots=>Fourth==null?3:4;
    public string Describe(int i)=>i==3?Fourth!.Effect:i==2&&Encounter&&Signature==Technique.StandFast?"Shield and Endure for one turn":
        i==2&&Encounter&&Signature==Technique.SoulWard?"Heal and ward one ally":
        i==2&&!Encounter&&Signature==Technique.Storm?$"Hit all • drain {StormDrain/10}% bar and gain haste":
        i==2?(Family.Role=="Hex"&&!Signature.Supportive()&&Signature is not (Technique.Thieve or Technique.Forget)?"Strip • ":"")+Signature.Effect():
        i==1?SecondDescription()+(SetupRefund>0?$" • regain {SetupRefund/10}% bar":""):Skill(i) switch{
            "Sunder"=>Awakened&&Style==0?"Single hit • 100% DEF break attempt":"Single hit • 80% defense break",
            "Rend"=>Awakened&&Style==12?"Single hit • 100% ATK down attempt":"Single hit • 75% attack down",
            "Hex"=>Awakened&&Style==20?"Poison for three turns":"Poison for two turns",
            "Spark"=>"60% chance to slow","Fang"=>Awakened&&Style==18?"Gain 35% attack bar":"Gain 22% attack bar",
            _=>throw new InvalidDataException(Skill(i))};
    public bool Can(int i)=>i is >=0 and <=3 && (i<3||Fourth?.Kind==Book.FourthKind.Active) && Cool[i]==0 && (i==0||(!Has(Aura.Silence)&&!Has(Aura.Provoke)));
    public static Fighter Create(Ally a,IEnumerable<Glyph> worn)
    {
        var stats=new int[11];
        var f=new Fighter{Id=a.Id,Training=a.Training,Kind=a.Kind,Model=a.Model,School=a.School,Name=a.Name,Awakened=a.Awakened};
        foreach(var g in worn){
            stats[(int)g.Main]+=g.Value;
            foreach(var line in g.Lines)stats[(int)line.Stat]+=line.Value;
            if(g.Innate!=null)stats[(int)g.Innate.Stat]+=g.Innate.Value;
            f.Sets[g.Set]=f.Sets.GetValueOrDefault(g.Set)+1;
        }
        foreach(var key in f.Sets.Keys)f.Sets[key]/=key.Pieces();
        int Count(Set s)=>f.Sets.GetValueOrDefault(s);
        int level=a.Level;
        int bonus=100+(a.Awakened?15:0)+a.Stars*3;
        int Scale(int value,int percent)=>(int)(value*bonus*(100L+percent)/10000);
        f.Hp=f.Max=Scale(620+level*90+(a.Family.Role=="Guard"?230+level*12:0),stats[5]+Count(Set.Fortitude)*15)+stats[2];
        f.Atk=Scale(120+level*18+a.Training*8,stats[3]+Count(Set.Wrath)*35+(a.Family.Role is "Hunter" or "Mage"?15:0))+stats[0];
        f.Def=Scale(50+level*8,stats[4]+Count(Set.Bulwark)*15)+stats[1];
        f.Speed=98+(a.Kind*7%17)+stats[6]+Count(Set.Haste)*25+(a.School==School.Wind?5:0);
        f.Crit+=stats[7]+Count(Set.Precision)*12;
        f.Damage+=stats[8]+Count(Set.Ruin)*40;
        f.Accuracy=stats[9]+Count(Set.Insight)*20;
        f.Resist+=stats[10]+Count(Set.Resolve)*20;
        switch(f.Build){
            case Build.Vanguard:case Build.Protector:f.Def+=f.Def/10;break;
            case Build.Warden:case Build.Bruiser:f.Max+=f.Max/10;f.Hp=f.Max;break;
            case Build.Skirmisher:f.Speed+=8;break;
            case Build.Controller:f.Accuracy+=20;break;
            case Build.Medic:f.Resist+=15;break;
            case Build.Priest:f.Atk+=f.Atk/10;break;
        }
        var tune=f.Tuning;
        switch(f.Base){
            case Base.HP:f.Hp=f.Max=f.Max*tune.Primary/100;break;
            case Base.DEF:f.Def=f.Def*tune.Primary/100;break;
            case Base.ATK:f.Atk=f.Atk*tune.Primary/100;break;
        }
        f.Speed+=tune.Speed;
        if(Count(Set.Sanctuary)>0)f.Buff(Aura.Immunity,Count(Set.Sanctuary));
        return f;
    }
}

public record Hit(int Target,int Amount,string Message,bool Critical=false);
public record ActionLog(int Actor,int Skill,string Name,List<Hit> Hits);

public sealed partial class Battle
{
    public Trip Trip {get;}
    public int[] TeamIds {get;}
    public ulong Token {get;}
    public IReadOnlyList<Fighter> Party=>team;
    public List<Fighter> Fighters {get;}=[];
    public int Wave {get;private set;}
    public int Turns {get;private set;}
    public int WaveActions {get;private set;}
    public int Fatigue=>Math.Clamp((WaveActions-50)/10,0,10);
    public bool Enraged {get;private set;}
    public bool LostAlly {get;private set;}
    public int CampaignStars=>!Won||!Trip.Scenario?0:LostAlly?1:
        TeamIds.Length<=2||Turns<=Trip.Par?3:2;
    public int EnemyRule=>Rule(Trip);
    public int BrokenSeals {get;private set;}
    public bool Practice=>defenders!=null;
    readonly Fighter[]? defenders;
    public static string Restriction(int floor)=>(floor%4) switch {
        0=>"Enemies start with Haste.",
        1=>"Enemies start with Immunity.",
        2=>"The party starts with Heal Block.",
        _=>"Enemies start with a shield."};
    static int Rule(Trip destination)=>(destination.Area+(int)destination.Mode)%5;
    public static string Threat(Trip destination)=>Rule(destination) switch {
        0=>"Allies protect the boss. Defeat them first.",
        1=>"The boss poisons the party. Bring a cleanse.",
        2=>"Every third hit triggers a counterattack.",
        3=>"The boss heals on its turn. Block healing.",
        _=>"The boss opens with a shield and immunity."};
    public static readonly string[] RaidPhases=[
        "Ignition • Burns the squad with poison",
        "Frenzy • Grants all enemies Haste",
        "Class call • Strips buffs and shields",
        "Blood siphon • Drains 25% attack bar",
        "Obsidian skin • Gains a 20% shield",
        "Dark glare • Silences the fastest ally",
        "Deep winter • Slows the squad"];
    int bossHits,bossTurns;
    bool resurrected,thorns=true;
    public Tactic Plan {get;}
    int Mechanic=>Trip.Mode==Mode.Dungeon&&Trip.Floor>=4?Trip.Area:-1;
    public bool Won=>Wave==Trip.Waves && Cleared && Fighters.Any(x=>!x.Enemy&&x.Alive);
    public bool Cleared=>!Fighters.Any(x=>x.Enemy&&x.Alive);
    public bool Finished=>Won||Turns>=600||!Fighters.Any(x=>!x.Enemy&&x.Alive);
    public Fighter Actor {get;private set;}=null!;
    readonly Fighter[] team;
    readonly DeterministicRng rng;
    bool extra;

    public Battle(Trip trip,Fighter[] party,ulong token,Fighter[]? defense=null,Tactic plan=Tactic.Automatic)
    {
        Plan=plan;
        defenders=defense;
        Trip=trip;Token=token;team=party;TeamIds=party.Select(x=>x.Id).ToArray();rng=new(token);
        NextWave();
    }
    public void NextWave()
    {
        if(Wave>0&&(!Cleared||Finished))throw new InvalidOperationException("Wave pending");
        bool handoff=Wave>0&&Trip.Squad(Wave+1)!=Trip.Squad(Wave);
        if(handoff&&Fighters.Where(x=>!x.Enemy).All(x=>x.Alive))BrokenSeals++;
        Wave++;extra=false;WaveActions=0;
        Fighters.Clear();
        Fighters.AddRange(Trip.Mode==Mode.Raid?team.Skip(Trip.Squad(Wave)*3).Take(3):team);
        void Inspire(IReadOnlyList<Fighter> side){
            int shield=side.Sum(x=>x.Sets.GetValueOrDefault(Set.Aegis)*x.Max/8);
            var leader=side[0].Trait;
            foreach(var a in side){
                a.Shield+=shield;
                if(!leader.Applies(Trip.Mode))continue;
                switch(leader.Stat){
                    case "SPD":a.Speed+=a.Speed*leader.Percent/100;break;
                    case "DEF":a.Def+=a.Def*leader.Percent/100;break;
                    case "ATK":a.Atk+=a.Atk*leader.Percent/100;break;
                    default:throw new InvalidDataException(leader.Name);
                }
            }
        }
        if(Wave==1||handoff)Inspire(Fighters);
        if(defenders!=null)Inspire(defenders);
        if(Trip.Mode==Mode.Tower&&Trip.Area%4==2)
            foreach(var a in Fighters.Where(x=>!x.Has(Aura.Immunity)))a.Buff(Aura.HealBlock);
        Fighters.AddRange(Enemies(Wave));
        Ready();
    }
    // Preview the same deterministic lineups without advancing combat or its RNG.
    public IEnumerable<int> Models()=>team.Select(x=>x.Model).Concat(
        Enumerable.Range(1,Trip.Waves).SelectMany(Enemies).Select(x=>x.Model)).Distinct();
    IEnumerable<Fighter> Enemies(int wave)
    {
        if(defenders!=null){
            foreach(var enemy in defenders)yield return enemy;
            yield break;
        }
        bool final=wave==Trip.Waves&&Trip.Boss;
        bool mid=Trip.MidEncounter(wave);
        int count=Trip.Mode==Mode.Arena?4:Trip.Mode==Mode.World?1:Trip.Scenario&&Trip.Index<2?2:3;
        if(!final && !mid && Trip.Count==5 && Trip.Level>=25 && Trip.Mode!=Mode.Arena)
            count=Trip.Level>=55?5:4;
        if(final && Trip.Scenario && Trip.Tier==2 && Trip.Level>=60)count=5;
        for(int i=0;i<count;i++){
            bool boss=final&&i==0;
            int family=Trip.Native;
            if(Trip.Scenario&&!boss){
                int index=Trip.Stage==7?6+(i-1)%2:Trip.Stage-1;
                if(i==2&&wave>1&&Trip.Stage<7)index=(index+1)%6;
                family=Book.Lineups[Trip.Area][index];
            }else if(i>0)family=(family+i*3+wave)%Book.Families.Length;
            Book.Spawn? spawn=null;
            if(Trip.Instance&&Book.Patrols.TryGetValue((Trip.Area,wave),out var pack)){
                spawn=pack[i==0?0:1+(i-1)%(pack.Length-1)];
                if(!boss)family=spawn.Kind;
            }
            var f=Book.Families[family];
            int level=Trip.Level;
            var e=new Fighter{Encounter=true,Id=-1-i,Kind=family,Model=boss?Trip.BossModel:spawn?.Model??f.Models[0],Name=boss?Trip.BossName:spawn?.Name??f.Name,
                Boss=boss,School=Trip.Mode==Mode.Dungeon?Trip.Challenge.School:Trip.Mode==Mode.Sanctuary?(School)Trip.Area:(School)((i+Trip.Area+wave)%5),
                Atk=52+level*14,Def=20+level*7,Speed=78+level/2+i*4,Resist=10+level/2,Accuracy=level/2};
            if(mid&&i==0)e.MidBoss=true;
            if(boss||e.MidBoss)e.School=e.Model switch{
                2353 or 3222=>School.Dark,11121 or 12110=>School.Fire,_=>e.School};
            e.Max=(230+level*66)*(boss?Trip.Mode==Mode.World?10:4:1);
            int pressure=Math.Max(0,level-25);
            if(Trip.Scenario)pressure+=Trip.Tier*Math.Max(0,level-40)/3;
            if(Trip.Mode==Mode.Dungeon)pressure+=Trip.Depth.Pressure;
            pressure+=Trip.Mode switch{
                Mode.Raid=>10+Trip.Tier*6,Mode.World=>Trip.Tier*14,
                Mode.Tower=>Trip.Area/4+(boss&&(Trip.Area+1)%10==0?12:0),
                Mode.Arena=>Trip.Area,_=>0};
            e.Max=e.Max*(100+pressure*2)/100;
            e.Atk=e.Atk*(100+pressure*2)/100;
            e.Speed+=pressure/2;
            if(boss){
                e.Atk+=e.Atk/2;
                e.Crit+=pressure/2;
                if(Trip.Tier>0)e.Speed+=12;
            }
            if(boss&&EnemyRule==4){e.Shield=e.Max/5;e.Buff(Aura.Immunity,2);}
            if(e.MidBoss){e.Max=e.Max*5/2;e.Atk+=e.Atk/5;}
            if(Trip.Mode==Mode.Raid&&wave<3)e.Atk+=level*2;
            if(Trip.Mode==Mode.Raid&&boss)e.Max=e.Max*(100-10*BrokenSeals)/100;
            if(Trip.Mode==Mode.Tower){
                switch(Trip.Area%4){
                    case 0:e.Buff(Aura.Haste);break;
                    case 1:e.Buff(Aura.Immunity);break;
                    case 3:e.Shield+=e.Max/3;break;
                }
            }
            if(Trip.Mode==Mode.Arena){e.Max*=2;e.Speed+=15;}
            e.Hp=e.Max;yield return e;
        }
    }
    void Ready()
    {
        var living=Fighters.Where(x=>x.Alive).ToArray();
        while(living.All(x=>x.Bar<1000))foreach(var x in living)x.Bar+=x.Pace;
        Actor=living.MaxBy(x=>x.Bar)!;
    }
    bool Chance(int p)=>rng.NextInt(100)<p;
    public int Suggest()
    {
        if(Actor.Disabled)return 0;
        if(!Actor.Enemy){
            var allies=Fighters.Where(x=>!x.Enemy).ToArray();
            if(Actor.Family.Role=="Healer"){
                bool urgent=allies.Any(x=>x.Alive&&(x.Hp*100<x.Max*(Plan==Tactic.Sustain?52:68)||
                    x.Effects.Keys.Any(e=>e>=Aura.Weak))||!x.Alive&&Actor.Signature==Technique.Revive);
                if(Actor.Can(2)&&urgent)return 2;
                if(Actor.Can(1)&&(Actor.Second switch{
                    Technique.Embolden=>!Actor.Has(Aura.Fury),
                    Technique.Quicken=>allies.Any(x=>x.Alive&&x!=Actor&&(x.Cool[1]>0||x.Cool[2]>0)),
                    Technique.Prolong=>allies.Any(x=>x.Alive&&(x.Hp*100<x.Max*82||x.Effects.Keys.Any(e=>e<Aura.Weak))),
                    _=>allies.Any(x=>x.Alive&&x.Hp*100<x.Max*82)}))return 1;
                return 0;
            }
            if(Actor.Can(1)&&(Actor.Second switch{
                Technique.Rally=>!Actor.Has(Aura.Power),Technique.Roar=>!Actor.Has(Aura.Haste),
                Technique.Shield=>Actor.Shield==0&&allies.Any(x=>x.Alive&&x.Hp<x.Max/2),
                Technique.Embolden=>!Actor.Has(Aura.Fury),Technique.Riposte=>!Actor.Has(Aura.Counter),
                Technique.Mirror=>!Actor.Has(Aura.Reflect),
                Technique.Aegis=>allies.Any(x=>x.Alive&&x!=Actor&&!x.Has(Aura.Defend)&&x.Hp*100<x.Max*70),
                Technique.Quicken=>allies.Any(x=>x.Alive&&x!=Actor&&(x.Cool[1]>0||x.Cool[2]>0)),
                _=>false}))return 1;
            if(Actor.Skill(0)=="Sunder"&&Fighters.FirstOrDefault(x=>x.Boss&&x.Alive) is {} boss&&
               !boss.Has(Aura.Break)&&!boss.Has(Aura.Immunity)&&
               (Fighters.Count(x=>x.Enemy&&x.Alive)==1||Focus(Actor,boss)))return 0;
        }
        // A fourth skill: the wall when the unit has no shield, the area strike when it has more than one foe to hit.
        if(Actor.Can(3)&&(Actor.Fourth!.Name=="Deep Roots"?Actor.Shield==0:Fighters.Count(x=>x.Enemy!=Actor.Enemy&&x.Alive)>1||!Actor.Can(2)))return 3;
        // A support signature waits for its moment. Every other signature is used as soon as it is ready.
        var side=Fighters.Where(x=>x.Enemy==Actor.Enemy&&x.Alive).ToArray();
        if(Actor.Can(2)&&(Actor.IndependentBoss||Actor.Signature switch{
            Technique.StandFast=>side.Any(x=>x.Hp*100<x.Max*(Actor.Encounter?55:80)),
            Technique.Sanctum=>side.Any(x=>x.Hp*100<x.Max*55),
            Technique.SoulWard=>side.Any(x=>!x.Has(Aura.SoulWard)&&x.Hp*100<x.Max*(Actor.Encounter?75:85)),
            Technique.WarSong=>!Actor.Has(Aura.Power),
            _=>true}))return 2;
        if(Actor.Can(1) && (Actor.IndependentBoss||Actor.Second switch{
            Technique.Mend or Technique.Prolong=>side.Any(x=>x.Hp<x.Max),
            Technique.Aegis=>side.Any(x=>x!=Actor&&!x.Has(Aura.Defend)),
            Technique.Quicken=>side.Any(x=>x!=Actor&&(x.Cool[1]>0||x.Cool[2]>0)),
            _=>true}))return 1;
        return 0;
    }
    bool Focus(Fighter actor,Fighter captain)=>Trip.Mode==Mode.Dungeon&&
        (Plan==Tactic.Captain||Plan!=Tactic.Escorts&&captain.Boss&&EnemyRule!=0&&
        Mechanic is not (0 or 5 or 17)&&(!captain.Has(Aura.Immunity)||actor.Family.Role=="Hex"));
    public ActionLog Act(int slot=-1,int target=0)
    {
        if(Finished||Cleared)throw new InvalidOperationException("No action");
        Fighter a=Actor;
        if(slot<0)slot=Suggest();
        if(!a.Can(slot))throw new InvalidOperationException("Skill unavailable");
        var foes=Fighters.Where(x=>x.Enemy!=a.Enemy&&x.Alive).ToArray();
        var allies=Fighters.Where(x=>x.Enemy==a.Enemy).ToArray();
        var victim=foes.FirstOrDefault(x=>x.Id==target)??foes.MinBy(x=>x.Hp)!;
        if(!a.Enemy&&target==0&&Trip.Mode==Mode.Dungeon){
            var captain=foes.FirstOrDefault(x=>x.Boss||x.MidBoss);
            if(captain!=null){
                bool focus=Focus(a,captain);
                victim=focus?captain:foes.Where(x=>x!=captain).MinBy(x=>x.Hp)??captain;
            }
        }
        if(target==0&&slot==2&&a.Signature==Technique.Execute)
            victim=foes.Where(x=>x.Hp*2<x.Max).MinBy(x=>x.Hp)??victim;
        // Threat draws every single-target attack. A provoked unit goes for whoever provoked it instead.
        victim=ForcedVictim(a,foes)??victim;
        var hits=new List<Hit>();
        // Foes this unit's last strike glanced off: a debuff cannot land on a glancing hit. Units that have countered this action.
        var glanced=new HashSet<Fighter>();
        var answered=new HashSet<int>();
        a.Bar=Math.Max(0,a.Bar-1000);
        Turns++;WaveActions++;a.Actions++;
        string name=a.Skill(slot);
        int form=a.Awakened?a.Style:-1;
        bool skip=a.Disabled;
        void Heal(Fighter f,int amount)
        {
            if(f.Has(Aura.HealBlock))return;
            int value=Math.Min(f.Max-f.Hp,amount*(10-Fatigue)/10);
            if(value>0){a.Recovered+=value;f.Hp+=value;hits.Add(new(f.Id,-value,"Heal"));}
        }
        void Inflict(Fighter f,Aura effect,int chance,int duration=2)
        {
            if(!f.Alive||glanced.Contains(f)||!Chance(chance))return;
            if(f.Has(Aura.Immunity)||(f.Boss||f.MidBoss) && effect is Aura.Stun or Aura.Freeze or Aura.Sleep or Aura.Provoke){
                hits.Add(new(f.Id,0,"Immune"));return;
            }
            if(Chance(Math.Clamp(f.Resist-a.Accuracy,15,100))){hits.Add(new(f.Id,0,"Resist"));return;}
            a.Debuffs++;f.Buff(effect,duration);hits.Add(new(f.Id,0,effect.ToString()));
            if(effect==Aura.Provoke)f.Taunter=a.Id;
            if(effect==Aura.Poison){
                // Each application is a dose of its own. A fourth replaces the dose closest to running out.
                if(f.Doses.Count<Fighter.MaxDoses)f.Doses.Add(duration);
                else f.Doses[f.Doses.IndexOf(f.Doses.Min())]=duration;
                f.Effects[Aura.Poison]=f.Doses.Max();
            }
        }
        // A buff with its line in the log. Buff Block turns it away.
        void Grant(Fighter f,Aura effect,int turns=2)=>hits.Add(new(f.Id,0,f.Buff(effect,turns)?effect.ToString():"Blocked"));
        static void Cleanse(Fighter f){
            foreach(var e in f.Effects.Keys.Where(e=>e>=Aura.Weak).ToArray())f.Effects.Remove(e);
            f.Doses.Clear();f.Charge=0;
        }
        // Takes health away. Endure holds the unit at 1 and a Soul Ward stands it up again, once.
        int Lose(Fighter to,int dmg){
            int actual=Math.Clamp(dmg,0,to.Hp-(to.Has(Aura.Endure)?1:0));
            to.Hp-=actual;to.Taken+=actual;
            if(!to.Alive&&to.Has(Aura.SoulWard)){
                to.Effects.Remove(Aura.SoulWard);to.Hp=Math.Max(1,to.Max*30/100);hits.Add(new(to.Id,0,"SoulWard"));
            }
            if(!to.Enemy&&!to.Alive)LostAlly=true;
            return actual;
        }
        bool Awake(Fighter f)=>!f.Has(Aura.Oblivion);
        // What a family's signature adds on top of its rule: on each foe, on the caster, or on each ally of a healer.
        void FoeRider(Fighter f){
            switch(a.Variant?.Effect){
                case "Stagger":f.Bar=Math.Max(0,f.Bar-200);break;
                case "Rupture":Inflict(f,Aura.Break,60);break;
                case "Mire":Inflict(f,Aura.Slow,60);break;
                case "Blunt":Inflict(f,Aura.Weak,60);break;
                case "Blight":Inflict(f,Aura.HealBlock,60);break;
                case "Venom":Inflict(f,Aura.Poison,60);break;
                case "Seal":Inflict(f,Aura.Silence,60);break;
                case "Knock":Inflict(f,Aura.Stun,35,1);break;
            }
        }
        void OwnRider(){
            switch(a.Variant?.Effect){
                case "Rush":a.Bar+=200;break;
                case "Siphon":Heal(a,a.Max*12/100);break;
                case "Armor":a.Buff(Aura.Guard);break;
                case "Shell":a.Shield+=a.Max*12/100;break;
                case "Frenzy":a.Buff(Aura.Focus);break;
            }
        }
        void AllyRider(Fighter f){
            switch(a.Variant?.Effect){
                case "Tempo":f.Bar+=100;break;
                case "Grace":f.Buff(Aura.Regen);break;
                case "Shelter":f.Shield+=a.Max*8/100;break;
            }
        }
        void Dispel(Fighter f){
            f.Shield=0;
            foreach(var e in f.Effects.Keys.Where(e=>e<Aura.Weak).ToArray())f.Effects.Remove(e);
        }
        void CheckHealth(Fighter to){
            // A fallen provoker frees those it provoked and a fallen defender no longer defends.
            if(!to.Alive)foreach(var f in Fighters.Where(x=>x.Enemy!=to.Enemy&&x.Taunter==to.Id||x.Enemy==to.Enemy&&x.Guardian==to.Id)){
                if(f.Enemy!=to.Enemy){f.Effects.Remove(Aura.Provoke);f.Taunter=0;}
                else {f.Effects.Remove(Aura.Defend);f.Guardian=0;}
            }
            if(to.Boss&&to.Alive&&!Enraged&&to.Hp*2<=to.Max&&Trip.Mode==Mode.Dungeon&&Trip.Floor>=10){
                Enraged=true;
                to.Bar+=300;
                if(Trip.Floor>=11){to.Effects.Remove(Aura.Break);to.Effects.Remove(Aura.Slow);}
                if(Trip.Floor==12)to.Buff(Aura.Power,2);
                hits.Add(new(to.Id,0,"Enraged"));
            }
            if(Mechanic==9&&to.Enemy&&!to.Alive&&!to.Boss&&Fighters.FirstOrDefault(x=>x.Alive&&x.Boss) is {} reaper)
                reaper.Bar+=200;
            if(to.Boss&&!to.Alive&&Trip.Mode==Mode.Dungeon)
                foreach(var guard in Fighters.Where(x=>x.Enemy&&x.Alive)){
                    guard.Hp=0;hits.Add(new(guard.Id,0,"Retreat"));
                }
            if(!to.Boss||!to.Alive||to.Hp*2>to.Max||Enraged||Trip.Mode!=Mode.Raid)return;
            Enraged=true;
            hits.Add(new(to.Id,0,RaidPhases[Trip.Area-20].Split('•')[0].Trim()));
            var squad=Fighters.Where(f=>!f.Enemy&&f.Alive).ToArray();
            switch(Trip.Area){
                case 20:foreach(var f in squad)Inflict(f,Aura.Poison,100);break;
                case 21:foreach(var f in Fighters.Where(x=>x.Alive&&x.Enemy))f.Buff(Aura.Haste);break;
                case 22:foreach(var f in squad)Dispel(f);break;
                case 23:foreach(var f in squad)f.Bar=Math.Max(0,f.Bar-250);break;
                case 24:to.Shield+=to.Max/5;break;
                case 25:if(squad.MaxBy(x=>x.Speed) is {} quick)Inflict(quick,Aura.Silence,100);break;
                case 26:foreach(var f in squad)Inflict(f,Aura.Slow,100);break;
            }
        }
        void Strike(Fighter from,Fighter to,int power,bool reaction=false)
        {
            if(!from.Alive||!to.Alive)return;
            int edge=Book.Affinity(from.School,to.School);
            bool glance=(edge<0||from.Has(Aura.Blind)) && Chance(50);
            if(from==a&&!reaction){if(glance)glanced.Add(to);else glanced.Remove(to);}
            bool crit=!glance && Chance(from.Crit+(edge>0?15:0)+(from.Has(Aura.Focus)?30:0));
            bool crush=!crit&&!glance&&edge>0&&Chance(50);
            double armor=to.Def*(to.Has(Aura.Break)?.35:1)*(to.Has(Aura.Guard)?1.6:1);
            double amount=from.Strength(reaction?0:slot)*power*.01*
                (crit?1+(from.Damage+(from.Has(Aura.Fury)?30:0))*.01:glance?.65:crush?1.3:1)*450/(450+armor)*(.94+rng.NextUnitDouble()*.12);
            int dmg=to.Has(Aura.Invincible)?0:Math.Max(1,(int)amount);
            dmg=dmg*(10+Fatigue)/10;
            if(to.Boss&&EnemyRule==0&&Fighters.Count(x=>x.Alive&&x.Enemy)>1)dmg/=2;
            if(from.Boss){
                if(Mechanic==0)dmg=dmg*(100+20*Fighters.Count(x=>x.Enemy&&!x.Boss&&x.Alive))/100;
                if(Mechanic==2&&to.Has(Aura.Sleep))dmg*=2;
                if(Mechanic==11&&to.Hp*2<to.Max)dmg=dmg*14/10;
                if(Mechanic==16&&from.Hp*2<from.Max)dmg=dmg*135/100;
                if(Mechanic==19)dmg=dmg*(100+15*Fighters.Count(x=>x.Enemy&&!x.Alive))/100;
            }
            if(to.Boss&&Mechanic==10&&to.Hp*2>to.Max&&!to.Has(Aura.Break))dmg=dmg*7/10;
            if(to.MidBoss&&Trip.Mode==Mode.Raid)
                dmg=dmg*(100-25*Fighters.Count(x=>x.Enemy&&x.Alive&&x!=to))/100;
            if(dmg>0&&Awake(from)){
                if(from.Kind==3&&to.Hp*2<to.Max){dmg+=dmg/3;Trigger(from);}
                if(from.Kind==2&&to.Has(Aura.Poison)){dmg+=dmg/4;Trigger(from);}
                if(from.Kind==7&&from.Hp*2<from.Max){dmg+=from.Def/2;Trigger(from);}
            }
            if(to.Has(Aura.Brand))dmg+=dmg/4;
            // A defender takes half of what is aimed at its ward.
            if(dmg>1&&to.Has(Aura.Defend)&&Fighters.FirstOrDefault(x=>x.Id==to.Guardian&&x.Enemy==to.Enemy&&x.Alive&&x!=to) is {} keeper){
                int share=dmg/2;dmg-=share;
                int held=Math.Min(keeper.Shield,share);keeper.Shield-=held;keeper.Absorbed+=held;
                from.Dealt+=Lose(keeper,share-held);hits.Add(new(keeper.Id,share-held,"Defend"));CheckHealth(keeper);
            }
            int blocked=Math.Min(to.Shield,dmg);to.Shield-=blocked;dmg-=blocked;
            int actual=Lose(to,dmg);
            from.Dealt+=actual;to.Absorbed+=blocked;
            if(dmg>0)to.Effects.Remove(Aura.Sleep);
            string label=dmg==0?"Blocked":reaction?"Counter":crit?"Critical":glance?"Glance":crush?"Crush":"";
            hits.Add(new(to.Id,dmg,label,crit));
            CheckHealth(to);
            // Last Bastion fires when a strike leaves its owner below half health, then rests.
            if(dmg>0&&Awake(to)&&to.Fourth is {Name:"Last Bastion"} bastion&&to.Cool[3]==0&&to.Alive&&to.Hp*2<to.Max){
                to.Cool[3]=bastion.Cooldown;to.Shield+=to.Max*15/100;Trigger(to);
            }
            // Blood Scent fires for every rested owner on the side that made the kill.
            if(actual>0&&!to.Alive)
                foreach(var hunter in Fighters.Where(x=>x.Alive&&x.Enemy==from.Enemy&&x.Cool[3]==0&&Awake(x)&&x.Fourth is {Name:"Blood Scent"})){
                    hunter.Bar+=500;hunter.Cool[3]=hunter.Fourth!.Cooldown;Trigger(hunter);
                }
            if(from.Sets.GetValueOrDefault(Set.Bloodthirst)>0)Heal(from,dmg/4);
            if(!reaction&&actual>0&&to.Has(Aura.Reflect)&&from.Alive){
                int back=Lose(from,actual*30/100);hits.Add(new(from.Id,back,"Reflect"));CheckHealth(from);
            }
            if(reaction||!to.Alive)return;
            if(from.Sets.GetValueOrDefault(Set.Dominion)>0)Inflict(to,Aura.Stun,20,1);
            if(to.Boss&&++bossHits%3==0){
                if(Mechanic==1){int take=Math.Min(150,from.Bar);from.Bar-=take;to.Bar+=take;}
                if(Mechanic==15)foreach(var guard in Fighters.Where(x=>x.Enemy&&!x.Boss&&x.Alive))guard.Bar+=250;
            }
            bool counter=to.Boss&&EnemyRule==2&&bossHits%3==0;
            if(to.Boss&&Mechanic==7&&thorns){counter=true;thorns=false;}
            // The Counter buff answers once an action with the basic at 75% of its strength.
            bool answer=to.Has(Aura.Counter)&&!to.Disabled&&answered.Add(to.Id);
            if(!to.Disabled && (counter||answer||Chance(15*to.Sets.GetValueOrDefault(Set.Retribution))))Strike(to,from,answer?94:85,true);
        }
        void Trigger(Fighter f){
            string passive=f.Fourth?.Name??f.Trait.Passive;
            if(!hits.Any(h=>h.Target==f.Id&&h.Message==passive))hits.Add(new(f.Id,0,passive));
        }
        // Each dose of poison burns 4% of max HP. A poison put on without a dose counts as one.
        if(!a.Has(Aura.Poison))a.Doses.Clear();
        int doses=a.Doses.Count;
        if(a.Has(Aura.Poison)&&!a.Has(Aura.Invincible)){int dmg=Lose(a,a.Max/25*Math.Max(1,doses));hits.Add(new(a.Id,dmg,"Poison"));CheckHealth(a);}
        if(a.Alive&&a.Has(Aura.Regen))Heal(a,a.Max/8);
        var expiring=a.Effects.ToArray();
        // A unit that loses its turn does not rest its skills.
        if(!skip)for(int j=1;j<=3;j++)a.Cool[j]=Math.Max(0,a.Cool[j]-1);
        if(!a.Alive||skip)name=skip?"Controlled":"Poison";
        else {
            if(a.Boss&&EnemyRule==3)Heal(a,a.Max/10);
            if(a.MidBoss&&Trip.Mode==Mode.Dungeon)Heal(a,a.Max/10*allies.Count(f=>f!=a&&f.Alive));
            if(a.Boss&&EnemyRule==1)foreach(var f in foes)Inflict(f,Aura.Poison,85);
            if(a.Boss&&Mechanic>=0){
                bossTurns++;thorns=true;
                switch(Mechanic){
                    case 2:Inflict(victim,Aura.Sleep,75,1);break;
                    case 3:Heal(a,a.Max*6*foes.Count(x=>x.Has(Aura.Silence))/100);break;
                    case 4:
                        foreach(var f in foes){
                            Inflict(f,Aura.Poison,70);
                            if(f.Has(Aura.Poison))f.Bar=Math.Max(0,f.Bar-150);
                        }
                        break;
                    case 5:foreach(var f in allies.Where(x=>x.Alive&&x!=a))f.Buff(Aura.Haste);break;
                    case 6 when bossTurns%3==0:a.Shield=Math.Max(a.Shield,a.Max/6);break;
                    case 8 when !resurrected&&!a.Has(Aura.HealBlock):
                        if(Fatigue<10&&allies.FirstOrDefault(x=>!x.Alive) is {} fallen){
                            fallen.Effects.Clear();fallen.Bar=0;Heal(fallen,fallen.Max*35/100);resurrected=true;
                        }
                        break;
                    case 12:a.Effects.Remove(a.Effects.Keys.FirstOrDefault(e=>e>=Aura.Weak,(Aura)(-1)));break;
                    case 13 when bossTurns%2==0:Inflict(foes.MaxBy(x=>x.Pace)!,Aura.Sleep,85,1);break;
                    case 14:if(!a.Has(Aura.Weak))a.Buff(Aura.Guard);break;
                    case 17:a.Shield=Math.Max(a.Shield,allies.Count(x=>x.Alive&&x!=a)*a.Max*8/100);break;
                    case 18 when bossTurns%2==0:foreach(var f in foes)Inflict(f,Aura.Silence,75,1);break;
                }
            }
            if(slot>0)a.Cool[slot]=slot==1?2:slot==2?(a.IndependentBoss?3:a.Signature.Rest()):a.Fourth!.Cooldown;
            if(slot==3){
                switch(a.Fourth!.Name){
                    case "Hoard's Wrath":
                        foreach(var f in foes){Strike(a,f,150);if(!a.Alive)break;}
                        if(a.Alive)foreach(var ally in allies.Where(x=>x.Alive))Grant(ally,Aura.Haste);
                        break;
                    case "Deep Roots":
                        foreach(var f in foes)Inflict(f,Aura.Provoke,85,1);
                        a.Shield+=a.Max/5;a.Buff(Aura.Guard);hits.Add(new(a.Id,0,"Shield"));
                        break;
                    default:throw new InvalidDataException(a.Fourth.Name);
                }
            }else if((a.Boss||a.MidBoss)&&a.Model is 2353 or 11121 or 3222 or 12110){
                if(slot==0){
                    Strike(a,victim,125);
                    Inflict(victim,a.School==School.Fire?Aura.Break:Aura.Weak,65);
                }else foreach(var f in foes){
                    Strike(a,f,slot==1?95:148);
                    if(!a.Alive)break;
                    if(slot==1)Inflict(f,a.School==School.Fire?Aura.Slow:Aura.HealBlock,75);
                    else switch(a.Model){
                        case 2353:Inflict(f,Aura.Silence,85,1);break;
                        case 11121:Inflict(f,Aura.Break,85);break;
                        case 3222:Inflict(f,Aura.Sleep,65,1);break;
                        case 12110:f.Bar=Math.Max(0,f.Bar-300);break;
                    }
                }
            }else if(slot==0){
                Strike(a,victim,125);
                if(name=="Sunder")Inflict(victim,Aura.Break,form==0?100:80);
                if(form==11&&a.Alive)Heal(a,a.Max*6/100);
                if(name=="Rend")Inflict(victim,Aura.Weak,form==12?100:75);
                if(name=="Hex")Inflict(victim,Aura.Poison,80,form==20?3:2);
                if(name=="Spark")Inflict(victim,Aura.Slow,60);
                if(name=="Fang")a.Bar+=form==18?350:220;
            }else if(slot==1){
                int power=a.SecondPower().Power;
                a.Bar+=a.SetupRefund;
                if(a.Alternate(1)){
                    bool improved=a.ImprovedSecond;
                    if(a.Second==Technique.Aegis){
                        // Manual orders name a ward. Auto protects the weakest other ally.
                        var ward=allies.FirstOrDefault(f=>f.Id==target&&f.Alive&&f!=a)
                            ??allies.Where(f=>f.Alive&&f!=a).MinBy(f=>f.Hp*100L/f.Max)??a;
                        ward.Shield+=a.Stock(improved?16:12);
                        if(ward!=a&&ward.Buff(Aura.Defend))ward.Guardian=a.Id;
                        hits.Add(new(ward.Id,0,name));
                    }else if(a.Helps(1)){
                        bool mender=a.Family.Role=="Healer";
                        foreach(var ally in allies.Where(f=>f.Alive)){
                            switch(a.Second){
                                case Technique.Roar:ally.Buff(Aura.Haste);ally.Bar+=improved?200:150;break;
                                case Technique.Shield:ally.Buff(Aura.Guard);ally.Shield+=a.Encounter?a.Max/8:a.Stock(improved?16:13);break;
                                case Technique.Purify:
                                    Cleanse(ally);Heal(ally,a.RecoveryPool(ally)*(improved?45:40)/100);break;
                                case Technique.Pulse:
                                    Heal(ally,a.RecoveryPool(ally)/3);ally.Bar+=improved?250:200;break;
                                case Technique.Embolden:ally.Buff(Aura.Fury,improved?3:2);break;
                                case Technique.Riposte:ally.Buff(Aura.Counter);break;
                                case Technique.Mirror:ally.Buff(Aura.Reflect);break;
                                case Technique.Quicken:
                                    // The caster's own second skill keeps its full rest.
                                    for(int j=ally==a?2:1;j<=2;j++)ally.Cool[j]=Math.Max(0,ally.Cool[j]-1);
                                    ally.Bar+=improved?200:150;break;
                                case Technique.Prolong:
                                    foreach(var key in ally.Effects.Keys.Where(e=>e<Aura.Weak&&e is not (Aura.Invincible or Aura.Endure)).ToArray())ally.Effects[key]++;
                                    Heal(ally,mender?a.RecoveryPool(ally)/(improved?4:5):a.Stock(improved?15:12));break;
                            }
                            hits.Add(new(ally.Id,0,name));
                        }
                    }else if(a.Second is Technique.Bash or Technique.Strip or Technique.Rip or Technique.Drain or Technique.Dazzle or Technique.Brand){
                        if(a.Second==Technique.Strip)Dispel(victim);
                        Strike(a,victim,power);
                        if(a.Alive)switch(a.Second){
                            case Technique.Dazzle:
                                Inflict(victim,Aura.Blind,90,improved?3:2);
                                // One of the caster's own weakening effects goes with the flare.
                                var burden=a.Effects.Keys.FirstOrDefault(e=>e>=Aura.Weak&&e is not (Aura.Stun or Aura.Freeze or Aura.Sleep or Aura.Provoke or Aura.Bomb),(Aura)(-1));
                                if((int)burden>=0){
                                    int left=a.Effects[burden];a.Effects.Remove(burden);
                                    if(burden==Aura.Poison)a.Doses.Clear();
                                    Inflict(victim,burden,100,left);
                                }
                                break;
                            case Technique.Brand:Inflict(victim,Aura.Brand,90,improved?3:2);break;
                            case Technique.Bash:
                                Inflict(victim,Aura.Stun,improved?100:85,1);victim.Bar=Math.Max(0,victim.Bar-250);break;
                            case Technique.Strip:Inflict(victim,Aura.Break,improved?100:90);break;
                            case Technique.Rip:
                                Strike(a,victim,power);Inflict(victim,Aura.Poison,90,improved?3:2);Inflict(victim,Aura.Slow,80);break;
                            case Technique.Drain:
                                int take=Math.Min(victim.Bar,improved?550:450);victim.Bar-=take;a.Bar+=take;break;
                        }
                    }else foreach(var foe in foes){
                        if(!a.Alive)break;
                        Strike(a,foe,power);
                        if(!a.Alive)break;
                        switch(a.Second){
                            case Technique.Hush:
                                // Weakening effects already on the foe last a turn longer. Lost turns do not.
                                foreach(var key in foe.Effects.Keys.Where(e=>e>=Aura.Weak&&e is not (Aura.Stun or Aura.Freeze or Aura.Sleep or Aura.Provoke or Aura.Bomb)).ToArray())foe.Effects[key]++;
                                for(int j=0;j<foe.Doses.Count;j++)foe.Doses[j]++;
                                Inflict(foe,Aura.BuffBlock,improved?95:80);break;
                            case Technique.Volley:Strike(a,foe,power);Inflict(foe,Aura.Slow,improved?75:60);break;
                            case Technique.Plague:Inflict(foe,Aura.Poison,85,improved?3:2);Inflict(foe,Aura.HealBlock,75);break;
                            case Technique.Mark:Inflict(foe,Aura.Provoke,improved?95:80,1);Inflict(foe,Aura.Weak,75);break;
                        }
                    }
                }else if(name is "Mend" or "Rally" or "Howl" or "Guard"){
                    foreach(var f in allies.Where(x=>x.Alive)){
                        if(name=="Mend"){
                            if(form==13)f.Effects.Remove(f.Effects.Keys.FirstOrDefault(key=>key>=Aura.Weak,(Aura)(-1)));
                            int pool=a.RecoveryPool(f);Heal(f,form==6?pool*2/5:pool/3);f.Buff(Aura.Regen);
                        }
                        if(name=="Howl"&&!a.Encounter&&f.Has(Aura.Focus))Grant(f,Aura.Fury);
                        if(form==4)f.Bar+=150;
                        if(form==7)f.Shield+=a.Encounter?a.Max*8/100:a.Stock(8);
                        if(form==9&&f==a)f.Buff(Aura.Haste);
                        var effect=name switch {"Mend"=>Aura.Immunity,"Howl"=>Aura.Focus,"Rally"=>Aura.Power,_=>Aura.Guard};
                        Grant(f,effect,form==17?3:2);
                    }
                }else if(name=="Pounce"){
                    Strike(a,victim,power);Inflict(victim,Aura.Stun,75,1);
                    if(form==22&&a.Alive){int take=Math.Min(victim.Bar,200);victim.Bar-=take;a.Bar+=take;}
                }else {
                  if(form==5)a.Shield+=a.Encounter?a.Max*12/100:a.Stock(12);
                  foreach(var f in foes){
                    if(!a.Alive)break;
                    if(form==14)f.Effects.Remove(f.Effects.Keys.FirstOrDefault(key=>key<Aura.Weak,(Aura)(-1)));
                    Strike(a,f,power);
                    var debuff=name switch {"Web"=>Aura.Sleep,"Nova"=>Aura.Freeze,"Blight"=>Aura.HealBlock,"Dig"=>Aura.Provoke,_=>Aura.Slow};
                    Inflict(f,debuff,form==1?100:75,form is 2 or 15 or 21?2:1);
                    if(form==23)Inflict(f,Aura.HealBlock,60,1);
                    if(form==8)f.Bar=Math.Max(0,f.Bar-200);
                    if(name=="Gust")f.Bar=Math.Max(0,f.Bar-(form==10?500:350));
                  }
                }
            }else if(a.Signature.Supportive()){
                var living=allies.Where(x=>x.Alive).ToArray();
                bool mender=a.Family.Role=="Healer";
                // A protector shields the party with its signature whatever the signature is.
                if(!a.Encounter&&a.Build==Build.Protector)foreach(var ally in living){
                    ally.Shield+=a.Def;hits.Add(new(ally.Id,0,"Shield"));
                }
                switch(a.Signature){
                    case Technique.StandFast:
                        foreach(var f in living){
                            if(!a.Encounter){Cleanse(f);f.Bar+=150;}
                            f.Shield+=a.Stock(a.Encounter?15:20);Grant(f,Aura.Endure,1);
                        }
                        break;
                    case Technique.WarSong:
                        foreach(var f in living){Grant(f,Aura.Power);Grant(f,Aura.Haste);}
                        a.Shield+=a.Stock(15);Grant(a,Aura.Threat);
                        break;
                    case Technique.Sanctum:
                        foreach(var f in living){
                            Cleanse(f);Heal(f,mender?a.RecoveryPool(f)/4:a.Stock(10));Grant(f,Aura.Invincible,1);
                        }
                        break;
                    case Technique.SoulWard:
                        var ward=living.FirstOrDefault(f=>f.Id==target)
                            ??living.Where(x=>!x.Has(Aura.SoulWard)).MinBy(x=>x.Hp*100L/x.Max)??living.MinBy(x=>x.Hp*100L/x.Max)!;
                        if(!a.Encounter){Cleanse(ward);ward.Bar+=300;}
                        Heal(ward,mender?a.RecoveryPool(ward)*3/10:a.Stock(25));Grant(ward,Aura.SoulWard,3);
                        break;
                }
                // The family's rider still holds on a signature that strikes nobody.
                foreach(var f in living)AllyRider(f);
                foreach(var f in foes)FoeRider(f);
                OwnRider();
            }else if(a.Family.Role=="Healer"){
                foreach(var f in allies){
                    if(!f.Alive&&a.Signature!=Technique.Revive)continue;
                    Cleanse(f);
                    Heal(f,a.RecoveryPool(f)/2);
                    if(!f.Alive)continue;
                    if(a.Signature==Technique.Haven){f.Buff(Aura.Immunity);f.Shield+=a.Encounter?a.Max/5:a.Stock(14);}
                    if(a.Signature==Technique.Renew)f.Buff(Aura.Regen);
                    AllyRider(f);
                    hits.Add(new(f.Id,0,"Cleanse"));
                }
            }else{
                if(!a.Encounter&&a.Build==Build.Protector)foreach(var ally in allies.Where(x=>x.Alive)){
                    ally.Shield+=a.Def;hits.Add(new(ally.Id,0,"Shield"));
                }
                foreach(var f in foes.OrderByDescending(x=>x==victim)){
                    if((a.Signature.Single()||a.Signature==Technique.Frenzy)&&f!=victim)continue;
                    if(!f.Alive)continue;
                    if(a.Signature==Technique.Thieve){
                        // The thief keeps what it takes, for the turns each buff had left.
                        foreach(var key in f.Effects.Keys.Where(e=>e<Aura.Weak&&e!=Aura.Defend).Take(2).ToArray()){
                            int left=f.Effects[key];f.Effects.Remove(key);
                            if(a.Buff(key,left))hits.Add(new(a.Id,0,key.ToString()));
                        }
                    }else if(a.Family.Role=="Hex"||a.Signature is Technique.Ambush or Technique.Forget)Dispel(f);
                    var (count,power)=a.SignaturePower(f.Hp*2<f.Max);
                    for(int j=0;j<count;j++)Strike(a,f,power);
                    if(!a.Alive)break;
                    if(Awake(a)){
                        if(a.Kind==1 && f.Has(Aura.Slow)){f.Bar=0;Trigger(a);}
                        if(a.Kind==10){Inflict(f,Aura.Weak,80);if(f.Has(Aura.Weak))Trigger(a);}
                        if(a.Kind==11){a.Shield+=Math.Clamp(a.Max/2-a.Shield,0,a.Def);Trigger(a);}
                        if(a.Kind==18&&f.Hp==0){a.Bar+=450;Trigger(a);}
                        if(a.Kind==20){int before=a.Hp;Heal(a,a.Max/12);if(a.Hp>before)Trigger(a);}
                    }
                    switch(a.Signature){
                        case Technique.TimeBomb:
                            // The burst is set when the bomb is planted and ignores defence when it goes off.
                            bool armed=f.Has(Aura.Bomb);
                            Inflict(f,Aura.Bomb,85);
                            if(f.Has(Aura.Bomb)&&(!armed||f.Charge==0))f.Charge=Math.Max(1,(int)(a.Strength(2)*1.2));
                            break;
                        case Technique.Forget:Inflict(f,Aura.Oblivion,90);break;
                        case Technique.Break:Inflict(f,Aura.Break,95);break;
                        case Technique.Freeze:Inflict(f,Aura.Freeze,70,1);break;
                        case Technique.Storm:f.Bar=Math.Max(0,f.Bar-a.StormDrain);a.Buff(Aura.Haste);break;
                        case Technique.Seal:Inflict(f,Aura.Silence,90);f.Cool[2]++;break;
                        case Technique.Venom:Inflict(f,Aura.Poison,95);Inflict(f,Aura.HealBlock,80);break;
                        case Technique.Frenzy:a.Buff(Aura.Focus);break;
                        case Technique.Ambush:Inflict(f,Aura.Stun,85,1);break;
                        case Technique.Snare:Inflict(f,Aura.Slow,90);f.Bar=Math.Max(0,f.Bar-300);break;
                        case Technique.Prison:Inflict(f,Aura.Stun,65,1);f.Cool[1]++;break;
                        case Technique.Meteor:Inflict(f,Aura.Weak,80);break;
                    }
                    FoeRider(f);
                }
                if(a.Alive&&a.Signature==Technique.DrainLife)Heal(a,a.Max/4);
                if(a.Alive&&a.Signature==Technique.Bastion)
                    foreach(var ally in allies.Where(x=>x.Alive))Grant(ally,Aura.Guard);
                if(a.Alive)OwnRider();
            }
        }
        foreach(var (key,initial) in expiring)
            if(a.Effects.TryGetValue(key,out int current)&&current==initial&&--a.Effects[key]==0){
                a.Effects.Remove(key);
                // A bomb that runs out bursts: damage that ignores defence, then a lost turn.
                if(key==Aura.Bomb&&a.Alive&&a.Charge>0){
                    int burst=a.Has(Aura.Invincible)?0:a.Charge;a.Charge=0;
                    int held=Math.Min(a.Shield,burst);a.Shield-=held;a.Absorbed+=held;
                    hits.Add(new(a.Id,Lose(a,burst-held),"Bomb"));CheckHealth(a);
                    if(a.Alive&&!a.Has(Aura.Immunity)&&!a.Boss&&!a.MidBoss)a.Buff(Aura.Stun,1);
                }
            }
        // The doses the unit carried into this turn are a turn older. Poison lasts as long as its longest dose.
        if(a.Doses.Count>0){
            for(int j=Math.Min(doses,a.Doses.Count)-1;j>=0;j--)if(--a.Doses[j]<=0)a.Doses.RemoveAt(j);
            if(a.Doses.Count==0)a.Effects.Remove(Aura.Poison);else a.Effects[Aura.Poison]=a.Doses.Max();
        }
        if(!Finished&&!Cleared){
            extra=!extra&&a.Alive&&!skip&&Chance(a.Sets.GetValueOrDefault(Set.Frenzy)*20);
            if(extra){a.Bar+=1000;hits.Add(new(a.Id,0,"Extra turn"));}
            else Ready();
        }
        return new(a.Id,slot,name,hits);
    }
}
