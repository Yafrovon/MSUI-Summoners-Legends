using ScrollsAndSlots.Game.Core;

namespace War;

public enum Aura { Power, Guard, Haste, Focus, Immunity, Invincible, Regen, Weak, Break, Slow, Poison, HealBlock, Freeze, Stun, Sleep, Silence, Provoke }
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
    public int[] Cool=[0,0,0];
    public Dictionary<Aura,int> Effects=[];
    public Dictionary<Set,int> Sets=[];
    public bool Has(Aura a)=>Effects.ContainsKey(a);
    public void Buff(Aura a,int ticks=2)=>Effects[a]=Math.Max(ticks,Effects.GetValueOrDefault(a));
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
        _=>i==2?Kit.Signature.Name:i==1?Kit.Second.Name:Family.Skills[i]};
    public Book.Trait Trait=>Book.Traits[Kind];
    public string Icon(int slot)=>IndependentBoss?Book.SkillIcon(Kind,slot,Model):slot switch{
        1=>Kit.Second.Icon,2=>Kit.Signature.Icon,_=>Book.SkillIcon(Kind,slot)};
    public bool BastionUsed;
    public string Describe(int i)=>i==2?(Family.Role=="Hex"?"Strip • ":"")+Signature.Effect():
        i==1?Second.Effect():Skill(i) switch{
            "Sunder"=>Awakened&&Style==0?"Single hit • 100% DEF break attempt":"Single hit • 80% defense break",
            "Rend"=>Awakened&&Style==12?"Single hit • 100% ATK down attempt":"Single hit • 75% attack down",
            "Hex"=>Awakened&&Style==20?"Poison for three turns":"Poison for two turns",
            "Spark"=>"60% chance to slow","Fang"=>Awakened&&Style==18?"Gain 35% attack bar":"Gain 22% attack bar",
            _=>throw new InvalidDataException(Skill(i))};
    public bool Can(int i)=>i is >=0 and <=2 && Cool[i]==0 && (i==0||(!Has(Aura.Silence)&&!Has(Aura.Provoke)));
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
        if(Count(Set.Sanctuary)>0)f.Buff(Aura.Immunity,Count(Set.Sanctuary));
        return f;
    }
}

public record Hit(int Target,int Amount,string Message,bool Critical=false);
public record ActionLog(int Actor,int Skill,string Name,List<Hit> Hits);

public sealed class Battle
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
                if(Actor.Can(1)&&allies.Any(x=>x.Alive&&x.Hp*100<x.Max*82))return 1;
                return 0;
            }
            if(Actor.Can(1)&&(Actor.Second switch{
                Technique.Rally=>!Actor.Has(Aura.Power),Technique.Roar=>!Actor.Has(Aura.Haste),
                Technique.Shield=>Actor.Shield==0&&allies.Any(x=>x.Alive&&x.Hp<x.Max/2),
                _=>false}))return 1;
            if(Actor.Skill(0)=="Sunder"&&Fighters.FirstOrDefault(x=>x.Boss&&x.Alive) is {} boss&&
               !boss.Has(Aura.Break)&&!boss.Has(Aura.Immunity)&&
               (Fighters.Count(x=>x.Enemy&&x.Alive)==1||Focus(Actor,boss)))return 0;
        }
        if(Actor.Can(2))return 2;
        if(Actor.Can(1) && (Actor.Skill(1)!="Mend"||Fighters.Any(x=>x.Enemy==Actor.Enemy&&x.Hp<x.Max)))return 1;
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
        if(a.Has(Aura.Provoke))victim=foes.FirstOrDefault(x=>x.Family.Role=="Guard")??foes[0];
        var hits=new List<Hit>();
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
            if(!f.Alive||!Chance(chance))return;
            if(f.Has(Aura.Immunity)||(f.Boss||f.MidBoss) && effect is Aura.Stun or Aura.Freeze or Aura.Sleep or Aura.Provoke){
                hits.Add(new(f.Id,0,"Immune"));return;
            }
            if(Chance(Math.Clamp(f.Resist-a.Accuracy,15,100))){hits.Add(new(f.Id,0,"Resist"));return;}
            a.Debuffs++;f.Buff(effect,duration);hits.Add(new(f.Id,0,effect.ToString()));
        }
        static void Cleanse(Fighter f){
            foreach(var e in f.Effects.Keys.Where(e=>e>=Aura.Weak).ToArray())f.Effects.Remove(e);
        }
        void Dispel(Fighter f){
            f.Shield=0;
            foreach(var e in f.Effects.Keys.Where(e=>e<Aura.Weak).ToArray())f.Effects.Remove(e);
        }
        void CheckHealth(Fighter to){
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
            bool glance=edge<0 && Chance(50);
            bool crit=!glance && Chance(from.Crit+(edge>0?15:0)+(from.Has(Aura.Focus)?30:0));
            bool crush=!crit&&!glance&&edge>0&&Chance(50);
            double armor=to.Def*(to.Has(Aura.Break)?.35:1)*(to.Has(Aura.Guard)?1.6:1);
            double amount=from.Strength(reaction?0:slot)*power*.01*
                (crit?1+from.Damage*.01:glance?.65:crush?1.3:1)*450/(450+armor)*(.94+rng.NextUnitDouble()*.12);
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
            if(dmg>0){
                if(from.Kind==3&&to.Hp*2<to.Max){dmg+=dmg/3;Trigger(from);}
                if(from.Kind==2&&to.Has(Aura.Poison)){dmg+=dmg/4;Trigger(from);}
                if(from.Kind==7&&from.Hp*2<from.Max){dmg+=from.Def/2;Trigger(from);}
            }
            int blocked=Math.Min(to.Shield,dmg);to.Shield-=blocked;dmg-=blocked;
            int actual=Math.Min(to.Hp,dmg);
            from.Dealt+=actual;to.Taken+=actual;to.Absorbed+=blocked;
            to.Hp-=actual;
            if(!to.Enemy&&!to.Alive)LostAlly=true;
            if(dmg>0)to.Effects.Remove(Aura.Sleep);
            string label=dmg==0?"Blocked":reaction?"Counter":crit?"Critical":glance?"Glance":crush?"Crush":"";
            hits.Add(new(to.Id,dmg,label,crit));
            CheckHealth(to);
            if(dmg>0&&to.Kind==0&&!to.BastionUsed&&to.Alive&&to.Hp*2<to.Max){
                to.BastionUsed=true;to.Shield+=to.Max*15/100;Trigger(to);
            }
            if(from.Sets.GetValueOrDefault(Set.Bloodthirst)>0)Heal(from,dmg/4);
            if(reaction||!to.Alive)return;
            if(from.Sets.GetValueOrDefault(Set.Dominion)>0)Inflict(to,Aura.Stun,20,1);
            if(to.Boss&&++bossHits%3==0){
                if(Mechanic==1){int take=Math.Min(150,from.Bar);from.Bar-=take;to.Bar+=take;}
                if(Mechanic==15)foreach(var guard in Fighters.Where(x=>x.Enemy&&!x.Boss&&x.Alive))guard.Bar+=250;
            }
            bool counter=to.Boss&&EnemyRule==2&&bossHits%3==0;
            if(to.Boss&&Mechanic==7&&thorns){counter=true;thorns=false;}
            if(!to.Disabled && (counter||Chance(15*to.Sets.GetValueOrDefault(Set.Retribution))))Strike(to,from,85,true);
        }
        void Trigger(Fighter f){
            if(!hits.Any(h=>h.Target==f.Id&&h.Message==f.Trait.Passive))hits.Add(new(f.Id,0,f.Trait.Passive));
        }
        if(a.Has(Aura.Poison)&&!a.Has(Aura.Invincible)){int dmg=Math.Min(a.Hp,a.Max/12);a.Taken+=dmg;a.Hp-=dmg;hits.Add(new(a.Id,dmg,"Poison"));CheckHealth(a);}
        if(!a.Enemy&&!a.Alive)LostAlly=true;
        if(a.Alive&&a.Has(Aura.Regen))Heal(a,a.Max/8);
        var expiring=a.Effects.ToArray();
        for(int j=1;j<=2;j++)a.Cool[j]=Math.Max(0,a.Cool[j]-1);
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
            if(slot>0)a.Cool[slot]=slot==1?2:3;
            if((a.Boss||a.MidBoss)&&a.Model is 2353 or 11121 or 3222 or 12110){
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
                if(a.Alternate(1)){
                    if(a.Awakened&&a.Gift.Slot==1)a.Bar+=150;
                    if(a.Helps(1)){
                        foreach(var ally in allies.Where(f=>f.Alive)){
                            switch(a.Second){
                                case Technique.Roar:ally.Buff(Aura.Haste);ally.Bar+=150;break;
                                case Technique.Shield:ally.Buff(Aura.Guard);ally.Shield+=a.Max/8;break;
                                case Technique.Purify:
                                    Cleanse(ally);Heal(ally,a.RecoveryPool(ally)*2/5);break;
                                case Technique.Pulse:
                                    Heal(ally,a.RecoveryPool(ally)/3);ally.Bar+=200;break;
                            }
                            hits.Add(new(ally.Id,0,name));
                        }
                    }else if(a.Second is Technique.Bash or Technique.Strip or Technique.Rip or Technique.Drain){
                        if(a.Second==Technique.Strip)Dispel(victim);
                        Strike(a,victim,a.Second==Technique.Rip?110:205);
                        if(a.Alive)switch(a.Second){
                            case Technique.Bash:
                                Inflict(victim,Aura.Stun,85,1);victim.Bar=Math.Max(0,victim.Bar-250);break;
                            case Technique.Strip:Inflict(victim,Aura.Break,90);break;
                            case Technique.Rip:
                                Strike(a,victim,110);Inflict(victim,Aura.Poison,90);Inflict(victim,Aura.Slow,80);break;
                            case Technique.Drain:
                                int take=Math.Min(victim.Bar,450);victim.Bar-=take;a.Bar+=take;break;
                        }
                    }else foreach(var foe in foes){
                        if(!a.Alive)break;
                        Strike(a,foe,a.Second==Technique.Volley?65:115);
                        if(!a.Alive)break;
                        switch(a.Second){
                            case Technique.Volley:Strike(a,foe,65);Inflict(foe,Aura.Slow,60);break;
                            case Technique.Plague:Inflict(foe,Aura.Poison,85);Inflict(foe,Aura.HealBlock,75);break;
                            case Technique.Mark:Inflict(foe,Aura.Provoke,80,1);Inflict(foe,Aura.Weak,75);break;
                        }
                    }
                }else if(name is "Mend" or "Rally" or "Howl" or "Guard"){
                    foreach(var f in allies.Where(x=>x.Alive)){
                        if(name=="Mend"){
                            if(form==13)f.Effects.Remove(f.Effects.Keys.FirstOrDefault(key=>key>=Aura.Weak,(Aura)(-1)));
                            int pool=a.RecoveryPool(f);Heal(f,form==6?pool*2/5:pool/3);f.Buff(Aura.Regen);
                        }
                        if(form==4)f.Bar+=150;
                        if(form==7)f.Shield+=a.Max*8/100;
                        if(form==9&&f==a)f.Buff(Aura.Haste);
                        var effect=name switch {"Mend"=>Aura.Immunity,"Howl"=>Aura.Focus,"Rally"=>Aura.Power,_=>Aura.Guard};
                        f.Buff(effect,form==17?3:2);hits.Add(new(f.Id,0,effect.ToString()));
                    }
                }else if(name=="Pounce"){
                    Strike(a,victim,form==3?260:220);Inflict(victim,Aura.Stun,75,1);
                    if(form==22&&a.Alive){int take=Math.Min(victim.Bar,200);victim.Bar-=take;a.Bar+=take;}
                }else {
                  if(form==5)a.Shield+=a.Max*12/100;
                  foreach(var f in foes){
                    if(!a.Alive)break;
                    if(form==14)f.Effects.Remove(f.Effects.Keys.FirstOrDefault(key=>key<Aura.Weak,(Aura)(-1)));
                    Strike(a,f,form==16?140:form==19?145:115);
                    var debuff=name switch {"Web"=>Aura.Sleep,"Nova"=>Aura.Freeze,"Blight"=>Aura.HealBlock,"Dig"=>Aura.Provoke,_=>Aura.Slow};
                    Inflict(f,debuff,form==1?100:75,form is 2 or 15 or 21?2:1);
                    if(form==23)Inflict(f,Aura.HealBlock,60,1);
                    if(form==8)f.Bar=Math.Max(0,f.Bar-200);
                    if(name=="Gust")f.Bar=Math.Max(0,f.Bar-(form==10?500:350));
                  }
                }
            }else if(a.Family.Role=="Healer"){
                foreach(var f in allies){
                    if(!f.Alive&&a.Signature!=Technique.Revive)continue;
                    Cleanse(f);
                    Heal(f,a.RecoveryPool(f)/2);
                    if(!f.Alive)continue;
                    if(a.Signature==Technique.Haven){f.Buff(Aura.Immunity);f.Shield+=a.Max/5;}
                    if(a.Signature==Technique.Renew)f.Buff(Aura.Regen);
                    switch(a.Variant?.Effect){
                        case "Tempo":f.Bar+=100;break;
                        case "Grace":f.Buff(Aura.Regen);break;
                        case "Shelter":f.Shield+=a.Max*8/100;break;
                    }
                    hits.Add(new(f.Id,0,"Cleanse"));
                }
            }else{
                if(!a.Encounter&&a.Build==Build.Protector)foreach(var ally in allies.Where(x=>x.Alive)){
                    ally.Shield+=a.Def;hits.Add(new(ally.Id,0,"Shield"));
                }
                foreach(var f in foes.OrderByDescending(x=>x==victim)){
                    if((a.Signature.Single()||a.Signature==Technique.Frenzy)&&f!=victim)continue;
                    if(!f.Alive)continue;
                    if(a.Family.Role=="Hex"||a.Signature==Technique.Ambush)Dispel(f);
                    var (count,power)=a.Signature switch{
                        Technique.Break=>(2,92),Technique.Frenzy=>(3,108),Technique.Ambush=>(2,152),
                        Technique.Execute=>(1,f.Hp*2<f.Max?440:290),Technique.Meteor=>(1,209),
                        Technique.Bastion=>(1,160),_=>(1,175)};
                    for(int j=0;j<count;j++)Strike(a,f,power);
                    if(!a.Alive)break;
                    if(a.Kind==1 && f.Has(Aura.Slow)){f.Bar=0;Trigger(a);}
                    if(a.Kind==10){Inflict(f,Aura.Weak,80);if(f.Has(Aura.Weak))Trigger(a);}
                    if(a.Kind==11){a.Shield+=Math.Clamp(a.Max/2-a.Shield,0,a.Def);Trigger(a);}
                    if(a.Kind==18&&f.Hp==0){a.Bar+=450;Trigger(a);}
                    if(a.Kind==20){int before=a.Hp;Heal(a,a.Max/12);if(a.Hp>before)Trigger(a);}
                    switch(a.Signature){
                        case Technique.Break:Inflict(f,Aura.Break,95);break;
                        case Technique.Freeze:Inflict(f,Aura.Freeze,70,1);break;
                        case Technique.Storm:f.Bar=Math.Max(0,f.Bar-400);a.Buff(Aura.Haste);break;
                        case Technique.Seal:Inflict(f,Aura.Silence,90);f.Cool[2]++;break;
                        case Technique.Venom:Inflict(f,Aura.Poison,95);Inflict(f,Aura.HealBlock,80);break;
                        case Technique.Frenzy:a.Buff(Aura.Focus);break;
                        case Technique.Ambush:Inflict(f,Aura.Stun,85,1);break;
                        case Technique.Snare:Inflict(f,Aura.Slow,90);f.Bar=Math.Max(0,f.Bar-300);break;
                        case Technique.Prison:Inflict(f,Aura.Stun,65,1);f.Cool[1]++;break;
                        case Technique.Meteor:Inflict(f,Aura.Weak,80);break;
                    }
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
                if(a.Alive&&a.Signature==Technique.DrainLife)Heal(a,a.Max/4);
                if(a.Alive&&a.Signature==Technique.Bastion)
                    foreach(var ally in allies.Where(x=>x.Alive)){
                        ally.Buff(Aura.Guard);hits.Add(new(ally.Id,0,"Guard"));
                    }
                if(a.Alive)switch(a.Variant?.Effect){
                    case "Rush":a.Bar+=200;break;
                    case "Siphon":Heal(a,a.Max*12/100);break;
                    case "Armor":a.Buff(Aura.Guard);break;
                    case "Shell":a.Shield+=a.Max*12/100;break;
                    case "Frenzy":a.Buff(Aura.Focus);break;
                }
            }
        }
        foreach(var (key,initial) in expiring)
            if(a.Effects.TryGetValue(key,out int current)&&current==initial&&--a.Effects[key]==0)a.Effects.Remove(key);
        if(!Finished&&!Cleared){
            extra=!extra&&a.Alive&&!skip&&Chance(a.Sets.GetValueOrDefault(Set.Frenzy)*20);
            if(extra){a.Bar+=1000;hits.Add(new(a.Id,0,"Extra turn"));}
            else Ready();
        }
        return new(a.Id,slot,name,hits);
    }
}
