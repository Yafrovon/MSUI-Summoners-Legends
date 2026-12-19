namespace War;

// Rules can be reused between families. Each move also owns a name and a painting.
public enum Technique {
    Blight, Dig, Guard, Gust, Howl, Mend, Nova, Pounce, Rally, Web,
    Bash, Mark, Rip, Drain, Volley, Plague, Strip, Shield, Roar, Purify, Pulse,
    Break, Freeze, Storm, Seal, Frenzy, Venom, Execute, Ambush, DrainLife,
    Snare, Prison, Meteor, Bastion, Renew, Revive, Haven
}

public static class Techniques {
    public static bool IsSecond(this Technique rule)=>rule<=Technique.Pulse;
    public static bool Healing(this Technique rule)=>rule is Technique.Renew or Technique.Revive or Technique.Haven;
    public static bool Buff(this Technique rule)=>rule is Technique.Rally or Technique.Guard or Technique.Howl or Technique.Shield or Technique.Roar;
    public static bool Single(this Technique rule)=>rule is Technique.Execute or Technique.Ambush;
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
        _=>throw new ArgumentOutOfRangeException(nameof(rule))
    };
}

public sealed partial class Fighter {
    public bool IndependentBoss=>(Boss||MidBoss)&&Model is 3222 or 2353 or 12110 or 11121;
    public Book.Kit Kit=>Book.Kits[Kind][(int)School];
    public Technique Second=>Kit.Second.Rule;
    public Technique Signature=>Kit.Signature.Rule;
    public bool Helps(int slot)=>!IndependentBoss&&(slot==1&&(Second.Buff()||Family.Role=="Healer")||slot==2&&Signature.Healing());
    public bool Alternate(int slot)=>!IndependentBoss&&(slot==1&&Kit.Second.Alternate||slot==2&&Kit.Signature.Alternate);
    public string Motion(int slot)=>Alternate(slot)?(slot==1?Second:Signature).Cast():Book.Motion(Kind,slot,IndependentBoss?Model:0);
    public (int Slot,string Change) Gift{
        get{
            var gift=Book.Awakenings[Family.Name];
            if(gift.Slot!=1||!Alternate(1))return gift;
            return (1,Skill(1)+" also grants 15% attack bar.");
        }
    }
}
