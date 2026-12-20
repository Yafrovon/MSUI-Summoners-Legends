using War;
using Xunit;
namespace ScrollsAndSlots.Game.Core.Tests;

// The support package: four rule fixes, twelve effects, sixteen moves and the member's own role and stat base.
public class SupportTests
{
    static Fighter Of(int id,int kind,School school=School.Fire,int stars=5)=>
        Fighter.Create(new Ally{Id=id,Kind=kind,School=school,Stars=stars,Level=40},[]);
    // A practice fight: the first party member acts first, against two foes no action can fell.
    static (Battle B,Fighter A,Fighter Ally,Fighter D1,Fighter D2) Fight(Fighter a,ulong seed=7,int foeKind=5){
        var ally=Of(2,5);var d1=Of(-1,foeKind);var d2=Of(-2,5);
        a.Speed=600;
        foreach(var d in new[]{d1,d2})d.Max=d.Hp=10_000_000;
        return (new Battle(new Trip(Mode.Arena),[a,ally],seed,[d1,d2]),a,ally,d1,d2);
    }
    static Fighter Holder(Technique rule){
        for(int kind=0;kind<Book.Families.Length;kind++)
            foreach(var school in Enum.GetValues<School>()){
                var kit=Book.Kits[kind][(int)school];
                if(kit.Second.Rule==rule||kit.Signature.Rule==rule)return Of(1,kind,school);
            }
        throw new InvalidDataException("No member has "+rule);
    }
    static ActionLog Use(Battle b,Fighter a,Technique rule,int target=0)=>b.Act(rule.IsSecond()?1:2,target);
    // Debuffs can be resisted, so a debuff is shown to land on at least one of the first forty seeds.
    static void Lands(Func<ulong,bool> scene)=>Assert.Contains(Enumerable.Range(1,40),seed=>scene((ulong)seed));

    [Fact]
    public void ProvokePointsAtWhoeverProvokedAndEndsWhenTheyFall(){
        var (b,a,ally,d1,d2)=Fight(Of(1,3));
        // The first foe is a Guard family. The old rule sent every provoked unit at it.
        a.Buff(Aura.Provoke);a.Taunter=d2.Id;
        var log=b.Act(0,d1.Id);
        Assert.Contains(log.Hits,h=>h.Target==d2.Id&&h.Amount>0);
        Assert.DoesNotContain(log.Hits,h=>h.Target==d1.Id);
        // The provoker falls to another unit's strike and the provoked unit is free again.
        (b,a,ally,d1,d2)=Fight(Of(1,3));
        ally.Buff(Aura.Provoke,5);ally.Taunter=d2.Id;d2.Hp=1;
        b.Act(0,d2.Id);
        Assert.False(d2.Alive);Assert.False(ally.Has(Aura.Provoke));
    }
    [Fact]
    public void ALostTurnDoesNotRestSkills(){
        var (b,a,_,_,_)=Fight(Of(1,3));
        a.Cool[1]=2;a.Cool[2]=3;a.Buff(Aura.Stun,1);
        Assert.Equal("Controlled",b.Act().Name);
        Assert.Equal((2,3),(a.Cool[1],a.Cool[2]));
        while(b.Actor!=a)b.Act();
        b.Act(0);
        Assert.Equal((1,2),(a.Cool[1],a.Cool[2]));
    }
    [Fact]
    public void PoisonBurnsByTheDoseAndHoldsThreeAtMost(){
        var (b,a,_,d1,_)=Fight(Of(1,3));
        a.Doses.AddRange([2,2,1]);a.Effects[Aura.Poison]=2;
        int before=a.Hp;
        var log=b.Act(0);
        Assert.Equal(a.Max/25*3,log.Hits.Single(h=>h.Message=="Poison").Amount);
        Assert.Equal(before-a.Max/25*3,a.Hp);
        // The short dose ran out. The other two are a turn older.
        Assert.Equal([1,1],a.Doses);Assert.Equal(1,a.Effects[Aura.Poison]);
        // A poisoner's basic adds a dose each time it lands and never a fourth.
        var (c,hexer,_,foe,_)=Fight(Of(1,2));
        int most=0;
        for(int i=0;i<60;i++){
            foreach(var f in c.Party)f.Hp=f.Max;
            if(c.Actor==hexer)c.Act(0,foe.Id);else c.Act();
            Assert.InRange(foe.Doses.Count,0,Fighter.MaxDoses);
            Assert.Equal(foe.Doses.Count>0,foe.Has(Aura.Poison));
            most=Math.Max(most,foe.Doses.Count);
        }
        Assert.InRange(most,2,Fighter.MaxDoses);
        // Cleansing takes every dose.
        foe.Doses.Add(2);foe.Effects[Aura.Poison]=2;
        var (h,healer,sick,_,_)=Fight(Of(1,6,School.Water));
        sick.Doses.AddRange([2,2]);sick.Effects[Aura.Poison]=2;sick.Hp=sick.Max/2;
        h.Act(2);
        Assert.Empty(sick.Doses);Assert.False(sick.Has(Aura.Poison));
    }
    [Fact]
    public void AGlancingHitCannotLandADebuffAndBlindMakesHitsGlance(){
        // The Warrior's basic breaks defence. Blinded, half its hits glance and those never break.
        var (b,a,_,d1,_)=Fight(Of(1,0,School.Light));
        int glances=0,breaks=0;
        for(int i=0;i<120;i++){
            foreach(var f in b.Party)f.Hp=f.Max;
            if(b.Actor!=a){b.Act();continue;}
            a.Buff(Aura.Blind,3);d1.Effects.Remove(Aura.Break);
            var log=b.Act(0,d1.Id);
            bool glance=log.Hits.Any(h=>h.Target==d1.Id&&h.Message=="Glance");
            if(glance){glances++;Assert.False(d1.Has(Aura.Break));}
            else if(d1.Has(Aura.Break))breaks++;
        }
        Assert.True(glances>3&&breaks>3,$"{glances} glances, {breaks} breaks");
    }
    [Fact]
    public void FuryAndBrandRaiseDamageByTheirShare(){
        int Hit(Action<Fighter,Fighter> prepare){
            var (b,a,_,d1,_)=Fight(Of(1,3));
            a.Crit=100;prepare(a,d1);
            return b.Act(0,d1.Id).Hits.First(h=>h.Target==d1.Id).Amount;
        }
        int plain=Hit((_,_)=>{}),fury=Hit((a,_)=>a.Buff(Aura.Fury)),brand=Hit((_,d)=>d.Buff(Aura.Brand));
        var striker=Of(1,3);
        // A critical hit multiplies by 1 + critical damage. Fury adds 30 points of it.
        double expected=plain*(1+(striker.Damage+30)*.01)/(1+striker.Damage*.01);
        Assert.InRange(fury,(int)expected-2,(int)expected+2);
        Assert.Equal(plain+plain/4,brand);
    }
    [Fact]
    public void EndureSoulWardAndInvincibleKeepAUnitStanding(){
        var (b,a,_,d1,_)=Fight(Of(1,3));
        d1.Hp=5;d1.Buff(Aura.Endure,9);
        b.Act(0,d1.Id);
        Assert.Equal(1,d1.Hp);
        (b,a,_,d1,_)=Fight(Of(1,3));
        d1.Hp=5;d1.Buff(Aura.SoulWard,9);
        var log=b.Act(0,d1.Id);
        Assert.Equal(d1.Max*30/100,d1.Hp);Assert.False(d1.Has(Aura.SoulWard));
        Assert.Contains(log.Hits,h=>h.Target==d1.Id&&h.Message=="SoulWard");
        (b,a,_,d1,_)=Fight(Of(1,3));
        d1.Buff(Aura.Invincible,9);
        log=b.Act(0,d1.Id);
        Assert.Equal(d1.Max,d1.Hp);Assert.Contains(log.Hits,h=>h.Target==d1.Id&&h.Message=="Blocked");
    }
    [Fact]
    public void DefendCounterReflectAndThreatAnswerAStrike(){
        var (b,a,_,d1,d2)=Fight(Of(1,3));
        d1.Buff(Aura.Defend,9);d1.Guardian=d2.Id;
        var log=b.Act(0,d1.Id);
        int kept=log.Hits.First(h=>h.Target==d1.Id).Amount,shared=log.Hits.Single(h=>h.Message=="Defend").Amount;
        Assert.Equal(d2.Id,log.Hits.Single(h=>h.Message=="Defend").Target);
        Assert.InRange(kept-shared,0,1);Assert.Equal(d2.Max-shared,d2.Hp);
        // The defender falls and its ward is alone again.
        d2.Hp=0;
        (b,a,_,d1,d2)=Fight(Of(1,3));
        d1.Buff(Aura.Counter,9);
        log=b.Act(0,d1.Id);
        Assert.Contains(log.Hits,h=>h.Target==a.Id&&h.Message=="Counter"&&h.Amount>0);
        (b,a,_,d1,d2)=Fight(Of(1,3));
        d1.Buff(Aura.Reflect,9);
        log=b.Act(0,d1.Id);
        int dealt=log.Hits.First(h=>h.Target==d1.Id).Amount;
        Assert.Equal(dealt*30/100,log.Hits.Single(h=>h.Message=="Reflect").Amount);
        Assert.Equal(a.Max-dealt*30/100,a.Hp);
        (b,a,_,d1,d2)=Fight(Of(1,3));
        d2.Buff(Aura.Threat,9);
        log=b.Act(0,d1.Id);
        Assert.Contains(log.Hits,h=>h.Target==d2.Id&&h.Amount>0);Assert.DoesNotContain(log.Hits,h=>h.Target==d1.Id);
    }
    [Fact]
    public void BuffBlockRefusesBuffsAndABombBurstsWhenItRunsOut(){
        var f=Of(1,3);
        f.Buff(Aura.BuffBlock);
        Assert.False(f.Buff(Aura.Power));Assert.False(f.Has(Aura.Power));
        Assert.True(f.Buff(Aura.Weak));
        var (b,a,_,_,_)=Fight(Of(1,3));
        a.Buff(Aura.Bomb,1);a.Charge=500;a.Shield=100;
        var log=b.Act(0);
        Assert.Equal(400,log.Hits.Single(h=>h.Message=="Bomb").Amount);
        Assert.Equal(a.Max-400,a.Hp);Assert.True(a.Has(Aura.Stun));Assert.False(a.Has(Aura.Bomb));
        // A cleansed bomb never bursts.
        (b,a,_,_,_)=Fight(Of(1,6,School.Water));
        a.Buff(Aura.Bomb,1);a.Charge=500;
        log=b.Act(2);
        Assert.DoesNotContain(log.Hits,h=>h.Message=="Bomb");Assert.Equal(0,a.Charge);
    }
    [Fact]
    public void OblivionSwitchesAPassiveOff(){
        // Last Bastion shields the Warrior when a strike leaves it below half health.
        foreach(bool forgotten in new[]{false,true}){
            var (b,a,_,d1,_)=Fight(Of(1,3),7,0);
            d1.Max=d1.Hp=4000;d1.Hp=d1.Max/2;
            if(forgotten)d1.Buff(Aura.Oblivion,9);
            b.Act(0,d1.Id);
            Assert.True(d1.Alive);
            Assert.Equal(!forgotten,d1.Shield>0);
        }
    }
    [Fact]
    public void BuffingSecondSkillsHelpTheParty(){
        var (b,a,ally,_,_)=Fight(Holder(Technique.Embolden));
        Use(b,a,Technique.Embolden);
        Assert.True(a.Has(Aura.Fury)&&ally.Has(Aura.Fury));
        (b,a,ally,_,_)=Fight(Holder(Technique.Riposte));
        Use(b,a,Technique.Riposte);
        Assert.True(a.Has(Aura.Counter)&&ally.Has(Aura.Counter));
        (b,a,ally,_,_)=Fight(Holder(Technique.Mirror));
        Use(b,a,Technique.Mirror);
        Assert.True(a.Has(Aura.Reflect)&&ally.Has(Aura.Reflect));
        (b,a,ally,_,_)=Fight(Holder(Technique.Aegis));
        ally.Hp=ally.Max/3;
        Use(b,a,Technique.Aegis);
        Assert.True(ally.Has(Aura.Defend));Assert.Equal((a.Id,a.Stock(12)),(ally.Guardian,ally.Shield));
        Assert.False(a.Has(Aura.Defend));
        (b,a,ally,_,_)=Fight(Holder(Technique.Quicken));
        ally.Cool[1]=2;ally.Cool[2]=3;
        Use(b,a,Technique.Quicken);
        Assert.Equal((1,2),(ally.Cool[1],ally.Cool[2]));
        // The caster's own second skill keeps its full rest.
        Assert.Equal(2,a.Cool[1]);
        (b,a,ally,_,_)=Fight(Holder(Technique.Prolong));
        ally.Buff(Aura.Power,2);ally.Buff(Aura.Invincible,1);ally.Hp=ally.Max/2;
        Use(b,a,Technique.Prolong);
        Assert.Equal((3,1),(ally.Effects[Aura.Power],ally.Effects[Aura.Invincible]));
        Assert.True(ally.Hp>ally.Max/2);
    }
    [Fact]
    public void DebuffingSecondSkillsLandTheirEffects(){
        Lands(seed=>{
            var (b,a,_,d1,_)=Fight(Holder(Technique.Dazzle),seed);
            a.Buff(Aura.Weak,2);
            var log=Use(b,a,Technique.Dazzle,d1.Id);
            // The caster's own weakness leaves with the flare whether or not the foe resists it.
            Assert.False(a.Has(Aura.Weak));
            Assert.Contains(log.Hits,h=>h.Target==d1.Id&&h.Amount>0);
            return d1.Has(Aura.Blind)&&d1.Has(Aura.Weak);
        });
        Lands(seed=>{
            var (b,a,_,d1,_)=Fight(Holder(Technique.Brand),seed);
            Use(b,a,Technique.Brand,d1.Id);
            return d1.Has(Aura.Brand);
        });
        Lands(seed=>{
            var (b,a,_,d1,d2)=Fight(Holder(Technique.Hush),seed);
            d1.Buff(Aura.Slow,2);d1.Buff(Aura.Stun,1);
            Use(b,a,Technique.Hush);
            // Weakening effects last a turn longer. A lost turn does not.
            Assert.Equal((3,1),(d1.Effects[Aura.Slow],d1.Effects[Aura.Stun]));
            return d1.Has(Aura.BuffBlock)&&d2.Has(Aura.BuffBlock)&&!d1.Buff(Aura.Power);
        });
    }
    [Fact]
    public void SupportSignaturesProtectThePartyAndRestLonger(){
        var (b,a,ally,d1,_)=Fight(Holder(Technique.StandFast));
        var log=Use(b,a,Technique.StandFast);
        Assert.True(a.Has(Aura.Endure)&&ally.Has(Aura.Endure));
        Assert.True(ally.Shield>=a.Stock(15));Assert.Equal(4,a.Cool[2]);
        Assert.DoesNotContain(log.Hits,h=>h.Target<0&&h.Amount>0);
        (b,a,ally,_,_)=Fight(Holder(Technique.SoulWard));
        ally.Hp=ally.Max/4;
        Use(b,a,Technique.SoulWard);
        Assert.Equal(3,ally.Effects[Aura.SoulWard]);Assert.False(a.Has(Aura.SoulWard));
        Assert.True(ally.Hp>ally.Max/4);Assert.Equal(4,a.Cool[2]);
        (b,a,ally,d1,_)=Fight(Holder(Technique.WarSong));
        Use(b,a,Technique.WarSong);
        Assert.True(ally.Has(Aura.Power)&&ally.Has(Aura.Haste)&&a.Has(Aura.Power)&&a.Has(Aura.Threat));
        Assert.False(ally.Has(Aura.Threat));Assert.Equal(3,a.Cool[2]);
        (b,a,ally,_,_)=Fight(Holder(Technique.Sanctum));
        ally.Buff(Aura.Weak);ally.Hp=ally.Max/2;
        Use(b,a,Technique.Sanctum);
        Assert.True(a.Has(Aura.Invincible)&&ally.Has(Aura.Invincible));
        Assert.False(ally.Has(Aura.Weak));Assert.True(ally.Hp>ally.Max/2);Assert.Equal(5,a.Cool[2]);
    }
    [Fact]
    public void HexSignaturesBombForgetAndSteal(){
        Lands(seed=>{
            var (b,a,_,d1,d2)=Fight(Holder(Technique.TimeBomb),seed);
            Use(b,a,Technique.TimeBomb);
            Assert.All(new[]{d1,d2},d=>Assert.Equal(d.Has(Aura.Bomb),d.Charge>0));
            return d1.Has(Aura.Bomb)&&d2.Has(Aura.Bomb)&&d1.Charge==(int)(a.Strength(2)*1.2);
        });
        Lands(seed=>{
            var (b,a,_,d1,d2)=Fight(Holder(Technique.Forget),seed);
            d1.Buff(Aura.Power);d1.Shield=50;d2.Buff(Aura.Power);
            Use(b,a,Technique.Forget,d1.Id);
            // One foe is stripped and struck. The other is left alone.
            Assert.False(d1.Has(Aura.Power));Assert.True(d2.Has(Aura.Power));Assert.Equal(d2.Max,d2.Hp);
            return d1.Has(Aura.Oblivion);
        });
        var (c,thief,_,rich,poor)=Fight(Holder(Technique.Thieve));
        rich.Buff(Aura.Power,2);rich.Buff(Aura.Haste,2);rich.Buff(Aura.Focus,2);
        var log=Use(c,thief,Technique.Thieve);
        Assert.Equal(1,rich.Effects.Keys.Count(e=>e<Aura.Weak));
        Assert.Equal(2,new[]{Aura.Power,Aura.Haste,Aura.Focus}.Count(thief.Has));
        Assert.Contains(log.Hits,h=>h.Target==poor.Id&&h.Amount>0);
    }
    [Fact]
    public void EveryMemberHasAStatBaseAndSupportIsTheMembersOwnRole(){
        int supports=0;var mixed=new List<string>();var bases=new HashSet<Base>();
        for(int kind=0;kind<Book.Families.Length;kind++){
            var roles=new HashSet<string>();var built=new HashSet<Base>();
            foreach(var school in Enum.GetValues<School>()){
                var f=Of(1,kind,school);
                Assert.Contains(f.Category,new[]{"Attack","HP","Defense"});
                Assert.True(f.Stock(10)>0);
                built.Add(f.Base);roles.Add(f.Role);
                Assert.Equal(f.Role,new Ally{Kind=kind,School=school}.Role);
                if(f.Role!="Support")continue;
                supports++;
                // A Support helps with both skills and is never a healer family's member.
                Assert.True(f.Helps(1));
                Assert.True(f.Signature.Supportive()||f.Signature==Technique.Bastion);
                Assert.NotEqual("Healer",f.Family.Role);
            }
            bases.UnionWith(built);
            if(roles.Count>1)mixed.Add(Book.Families[kind].Name);
            // A healer family is all healers. No other family is all Supports.
            if(Book.Families[kind].Role=="Healer")Assert.Equal(["Healer"],roles);else Assert.True(roles.Count>1||!roles.Contains("Support"));
        }
        Assert.Equal(3,bases.Count);
        Assert.InRange(supports,45,70);
        Assert.InRange(mixed.Count,20,40);
        // The strongest effects are as rare as a fourth slot: 4 stars and up, or Light and Dark at 3 stars.
        for(int kind=0;kind<Book.Families.Length;kind++)
            foreach(var school in Enum.GetValues<School>()){
                var kit=Book.Kits[kind][(int)school];int stars=Book.Families[kind].Stars;
                if(kit.Second.Rule.Rare()||kit.Signature.Rule.Rare())
                    Assert.True(stars>=4||stars==3&&school is School.Light or School.Dark,$"{Book.Families[kind].Name} {school}");
            }
        // The new paintings are counted in the order of additions.txt, from sheet 21, cell 0, as the icon request lists them.
        Assert.Equal(("Plains Kodo","Stampede Call"),(Book.Artwork["skill-branch-756"].Family,Book.Artwork["skill-branch-756"].Skill));
        Assert.Equal(("Restless Spirit","Unfinished Business"),(Book.Artwork["skill-branch-792"].Family,Book.Artwork["skill-branch-792"].Skill));
        Assert.Equal(("Spellbinder","Spell Lock"),(Book.Artwork["skill-branch-827"].Family,Book.Artwork["skill-branch-827"].Skill));
        // Every one of the sixteen moves is on some member.
        foreach(var rule in Enum.GetValues<Technique>().Where(t=>t>=Technique.Embolden))Holder(rule);
    }
}
