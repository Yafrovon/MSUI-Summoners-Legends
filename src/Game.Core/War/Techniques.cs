namespace War;

// Rules can be reused between families. Each move also owns a name and a painting.
public enum Technique {
    Blight, Dig, Guard, Gust, Howl, Mend, Nova, Pounce, Rally, Web,
    Bash, Mark, Rip, Drain, Volley, Plague, Strip, Shield, Roar, Purify, Pulse,
    Break, Freeze, Storm, Seal, Frenzy, Venom, Execute, Ambush, DrainLife,
    Snare, Prison, Meteor, Bastion, Renew, Revive, Haven,
    // The support package. Second skills first, then signatures.
    Embolden, Aegis, Riposte, Mirror, Quicken, Prolong, Dazzle, Brand, Hush,
    StandFast, SoulWard, WarSong, Sanctum, TimeBomb, Forget, Thieve
}

public static class Techniques {
    public static bool IsSecond(this Technique rule)=>rule<=Technique.Pulse||rule is >=Technique.Embolden and <=Technique.Hush;
    public static bool Healing(this Technique rule)=>rule is Technique.Renew or Technique.Revive or Technique.Haven;
    /// <summary>A second skill that only helps the unit's own side.</summary>
    public static bool Buff(this Technique rule)=>rule is Technique.Rally or Technique.Guard or Technique.Howl or Technique.Shield or Technique.Roar
        or Technique.Embolden or Technique.Aegis or Technique.Riposte or Technique.Mirror or Technique.Quicken or Technique.Prolong;
    /// <summary>A signature that only helps the unit's own side and strikes nobody.</summary>
    public static bool Supportive(this Technique rule)=>rule is Technique.StandFast or Technique.SoulWard or Technique.WarSong or Technique.Sanctum;
    /// <summary>The strongest effects of the support package. They follow the fourth slot's rarity rule.</summary>
    public static bool Rare(this Technique rule)=>rule is Technique.StandFast or Technique.SoulWard or Technique.Sanctum or Technique.Forget or Technique.Thieve;
    /// <summary>Turns a signature rests after use.</summary>
    public static int Rest(this Technique rule)=>rule switch{Technique.Sanctum=>5,Technique.StandFast or Technique.SoulWard=>4,_=>3};
    public static bool Single(this Technique rule)=>rule is Technique.Execute or Technique.Ambush or Technique.Forget;
    public static string Effect(this Technique rule)=>rule switch{
        Technique.Bash=>"One foe • 85% stun and drain 25% bar",
        Technique.Mark=>"Provoke all • weaken ATK for 2 turns",
        Technique.Rip=>"Two strikes • poison and slow one foe",
        Technique.Drain=>"Steal 45% attack bar from one foe",
        Technique.Volley=>"Two hits on all • 60% slow",
        Technique.Plague=>"Poison all and block healing",
        Technique.Strip=>"Strip one foe and break DEF",
        Technique.Shield=>"Team shield • raise DEF for 2 turns",
        Technique.Roar=>"Team haste • advance bars by 15%",
        Technique.Purify=>"Heal team • remove debuffs",
        Technique.Pulse=>"Heal team • boost bars by 20%",
        Technique.Renew=>"Cleanse, heal and regenerate",
        Technique.Haven=>"Heal, shield and protect from debuffs",
        Technique.Revive=>"Revive, cleanse and heal the party",
        Technique.Break=>"Two hits on all • break DEF",
        Technique.Freeze=>"Hit all • 70% freeze",
        Technique.Storm=>"Hit all • drain 40% bar and gain haste",
        Technique.Seal=>"Silence all • delay signatures",
        Technique.Venom=>"Poison all • block healing",
        Technique.Frenzy=>"Three hits • gain crit rate",
        Technique.Execute=>"One foe • bonus under half HP",
        Technique.Ambush=>"Strip then strike one foe twice • stun",
        Technique.DrainLife=>"Hit all • recover 25% max HP",
        Technique.Snare=>"Slow all and drain 30% bar",
        Technique.Prison=>"Hit all • stun and delay skills",
        Technique.Meteor=>"Heavy area damage • weaken ATK",
        Technique.Bastion=>"Hit all • raise team DEF",
        Technique.Mend=>"Heal, regenerate and grant immunity",
        Technique.Rally=>"Raise party attack",
        Technique.Howl=>"Raise party critical rate",
        Technique.Guard=>"Raise party defense",
        Technique.Pounce=>"Heavy strike • 75% stun",
        Technique.Web=>"Put enemies to sleep",
        Technique.Nova=>"Freeze enemies",
        Technique.Blight=>"Block enemy healing",
        Technique.Dig=>"Provoke enemies",
        Technique.Gust=>"Slow and drain attack bars",
        Technique.Embolden=>"Raise party critical damage for 2 turns",
        Technique.Aegis=>"Take half the damage aimed at the weakest ally • shield it",
        Technique.Riposte=>"Party counterattacks for 2 turns",
        Technique.Mirror=>"Party reflects 30% of damage for 2 turns",
        Technique.Quicken=>"Allies' skills ready a turn sooner • advance bars by 15%",
        Technique.Prolong=>"Party buffs last a turn longer • small heal",
        Technique.Dazzle=>"One foe • blind for 2 turns • pass it one of your debuffs",
        Technique.Brand=>"One foe • brand it to take 25% more damage",
        Technique.Hush=>"Hit all • block their buffs • their debuffs last a turn longer",
        Technique.StandFast=>"Cleanse • 15% bar • shield and Endure for one turn",
        Technique.SoulWard=>"Cleanse • heal • 30% bar • ward revives at 30% HP",
        Technique.WarSong=>"Raise party attack and speed • foes must aim at the singer",
        Technique.Sanctum=>"Party takes no damage for a turn • cleanse and heal",
        Technique.TimeBomb=>"Hit all • plant a bomb that bursts in 2 turns and stuns",
        Technique.Forget=>"Strip one foe and switch off its passive for 2 turns",
        Technique.Thieve=>"Hit all • take up to two buffs from each foe",
        _=>throw new ArgumentOutOfRangeException(nameof(rule))
    };
    public static string Cast(this Technique rule)=>rule switch{
        Technique.Bash=>"A bronze bell drops over the target as the blow lands, tolls and lifts away.",
        Technique.Mark=>"An iron brazier flares beside the caster and a toothed target ring burns in under each foe.",
        Technique.Rip=>"Thorned canes whip up around the target and constrict twice before they wither.",
        Technique.Drain=>"An hourglass rises beside the target, flips, and its glowing sand runs back to the caster.",
        Technique.Volley=>"A timber catapult snaps its arm forward and a stone lands on each foe, then a second.",
        Technique.Plague=>"A black cauldron boils over and a low cloud rolls onto every foe.",
        Technique.Strip=>"A horseshoe magnet swings over the target and pulls its wards and plates away.",
        Technique.Shield=>"Horn plates rise around the party and fold into a tortoise-shell dome.",
        Technique.Roar=>"A war drum is beaten three times and each beat sends a ring across the party.",
        Technique.Purify=>"A tiered stone fountain rises from a pool and an arc of water leaps to each ally.",
        Technique.Pulse=>"A tall iron lantern swells three times and each pulse washes light over the party.",
        Technique.Execute=>"A timber frame rises around the target and its weighted blade drops and splits the floor.",
        Technique.Ambush=>"Bushes spring up around the target, eyes open in the leaves and two thorned boughs lash across it.",
        Technique.DrainLife=>"A great bat forms over the caster, swoops along the enemy line and carries a red light from each foe back.",
        Technique.Snare=>"A weighted net is thrown, opens over the enemy and drops. Pegs pin it down.",
        Technique.Prison=>"Wooden stocks rise around each foe and slam shut under a padlock.",
        Technique.Meteor=>"A burning rock hangs over a warning ring, falls at an angle and stays half buried in its crater.",
        Technique.Bastion=>"A ring wall and four towers rise around the enemy and a portcullis drops inside.",
        Technique.Haven=>"A carved timber totem opens its wings and sends a geyser up under each ally.",
        Technique.Revive=>"A phoenix breaks from its egg in an ash nest, spreads its wings and bursts into feathers of light.",
        Technique.Renew=>"Three saplings twine into a blossoming canopy that sheds petals and dew on the party.",
        Technique.Embolden=>"A whetstone wheel spins up beside the party and throws a fan of sparks across every ally.",
        Technique.Aegis=>"A tall tower shield plants itself in front of the weakest ally and a chain links it back to the caster.",
        Technique.Riposte=>"A rack of crossed sabres rises behind the party and one blade swings out to stand guard by each ally.",
        Technique.Mirror=>"A standing mirror in a brass frame turns to face the enemy and a pane of light settles before each ally.",
        Technique.Quicken=>"A brass clock tower rises, its hands whirl forward a full turn and a chime ring rolls across the party.",
        Technique.Prolong=>"A great candle burns beside the party, is turned over like a sandglass and burns tall again.",
        Technique.Dazzle=>"A signal lamp swings open its shutters at the target and a hard white flare bursts in its face.",
        Technique.Brand=>"A branding iron glows in a brazier, swings out and stamps a burning sigil that stays on the target.",
        Technique.Hush=>"A great bell with a wrapped clapper swings silently over the enemy line and a grey ring settles on each foe.",
        Technique.StandFast=>"A ring of spears and locked shields rises around the party and plants itself in the ground.",
        Technique.SoulWard=>"A paper lantern rises over the weakest ally, hangs there and keeps a small flame alight.",
        Technique.WarSong=>"A great war horn on a carved stand sounds three times and banners unfurl behind the party.",
        Technique.Sanctum=>"Four standing stones rise around the party and a dome of pale light closes over them.",
        Technique.TimeBomb=>"A round iron bomb with a sparking fuse rolls to the feet of each foe and sits there, hissing.",
        Technique.Forget=>"A stone basin of still water rises under the target and its reflection drains away into it.",
        Technique.Thieve=>"A many-armed brass idol rises behind the enemy line and its hands lift a light from each foe.",
        _=>throw new ArgumentOutOfRangeException(nameof(rule))
    };
}

public sealed partial class Fighter {
    public bool IndependentBoss=>(Boss||MidBoss)&&Model is 3222 or 2353 or 12110 or 11121;
    public Book.Kit Kit=>Book.Kits[Kind][(int)School];
    public Technique Second=>Kit.Second.Rule;
    public Technique Signature=>Kit.Signature.Rule;
    public bool Helps(int slot)=>!IndependentBoss&&(slot==1&&(Second.Buff()||Family.Role=="Healer")||slot==2&&(Signature.Healing()||Signature.Supportive()));
    /// <summary>What this member is: its family's role, or Support when its kit is a team buff with a team signature.
    /// The role is the member's own, as its build is. Stats still follow the family.</summary>
    public string Role=>IndependentBoss?Family.Role:Book.Role(Kind,School);
    public bool Alternate(int slot)=>!IndependentBoss&&(slot==1&&Kit.Second.Alternate||slot==2&&Kit.Signature.Alternate);
    // A move with a cast of its own is described by that cast. The rest share a description by rule or by family.
    public string Motion(int slot)=>slot==3?Fourth?.Effect??"":!IndependentBoss&&Book.Casts.TryGetValue((Family.Name,slot,slot==0?"basic":(slot==1?Second:Signature).ToString()),out var own)?own.Cast:
        Alternate(slot)?(slot==1?Second:Signature).Cast():Book.Motion(Kind,slot,IndependentBoss?Model:0);
    // Encounter power stays fixed. Player and arena kits use the same coefficients
    // as the design catalog. Power is a percentage per hit, before mitigation.
    public (int Hits,int Power) SignaturePower(bool wounded=false)=>Signature switch{
        _ when Helps(2)=>(0,0),
        Technique.Break=>(2,92),Technique.Frenzy=>(3,Encounter?108:127),Technique.Ambush=>(2,152),
        Technique.Execute=>(1,Encounter?(wounded?440:290):(wounded?480:345)),
        Technique.Meteor=>(1,209),Technique.Bastion=>(1,Encounter?160:189),
        Technique.TimeBomb=>(1,100),Technique.Forget=>(1,Encounter?240:315),
        Technique.Thieve=>(1,Encounter?120:145),
        Technique.Seal or Technique.Storm or Technique.Snare or Technique.Prison=>(1,Encounter?175:149),
        Technique.Freeze=>(1,Encounter?175:158),
        Technique.Venom or Technique.DrainLife=>(1,Encounter?175:190),
        _=>(1,175)};
    public (int Hits,int Power) SecondPower(){
        if(Helps(1))return (0,0);
        if(!Alternate(1)){
            int form=Awakened?Style:-1;
            if(Second==Technique.Pounce)return (1,form==3?260:220);
            return (1,form==16?140:form==19?145:115);
        }
        return Second switch{
            Technique.Rip=>(2,110),Technique.Volley=>(2,65),Technique.Hush=>(1,90),
            Technique.Dazzle or Technique.Brand=>(1,180),
            Technique.Mark or Technique.Plague=>(1,115),_=>(1,205)};
    }
    // A second drain from the family rider is worth 20 points on its own.
    public int StormDrain=>Encounter?400:Variant?.Effect=="Stagger"?100:250;
    public int SetupRefund=>!Encounter&&Second is Technique.Howl or Technique.Rally or Technique.Embolden?350:0;
    string SecondDescription()=>!Encounter&&Second==Technique.Howl?
        "Raise party critical rate • allies already focused also gain critical damage":
        !ImprovedSecond?Second.Effect():Second switch{
        Technique.Bash=>"One foe • 100% stun attempt and drain 25% bar",
        Technique.Drain=>"Steal up to 55% attack bar from one foe",
        Technique.Volley=>"Two hits on all • 75% slow",
        Technique.Roar=>"Team haste • advance bars by 20%",
        Technique.Pulse=>"Heal team • boost bars by 25%",
        Technique.Quicken=>"Allies' skills ready a turn sooner • advance bars by 20%",
        Technique.Embolden=>"Raise party critical damage for 3 turns",
        Technique.Dazzle=>"One foe • blind for 3 turns • pass it one of your debuffs",
        _=>Second.Effect()+" • "+SecondUpgrade()
    };
    public (int Slot,string Change) Gift{
        get{
            var gift=Book.Awakenings[Family.Name];
            if(gift.Slot!=1||!Alternate(1))return gift;
            return (1,Skill(1)+" • "+SecondUpgrade()+".");
        }
    }
    string SecondUpgrade()=>Second switch{
                Technique.Rip or Technique.Plague=>"poison lasts 3 turns",
                Technique.Bash=>"100% stun attempt",
                Technique.Strip=>"100% DEF break attempt",
                Technique.Drain=>"steal up to 55% attack bar",
                Technique.Volley=>"75% slow attempt",
                Technique.Hush=>"95% buff block attempt",
                Technique.Mark=>"95% provoke attempt",
                Technique.Brand=>"brand lasts 3 turns",
                Technique.Dazzle=>"blind lasts 3 turns",
                Technique.Shield or Technique.Aegis=>"shield rises to 16% of support power",
                Technique.Purify=>"heal rises to 45% of healing power",
                Technique.Pulse=>"team gains 25% attack bar",
                Technique.Roar or Technique.Quicken=>"team gains 20% attack bar",
                Technique.Embolden=>"crit damage lasts 3 turns",
                Technique.Prolong=>Family.Role=="Healer"?"heal rises to 25% of healing power":"heal rises to 15% of support power",
                _=>throw new InvalidDataException("Missing alternate upgrade for "+Second)
            };
}
