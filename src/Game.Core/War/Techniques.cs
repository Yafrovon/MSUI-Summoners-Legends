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
        Technique.Bash=>"A shield of light slams sideways. Stone splinters fan out from the impact.",
        Technique.Mark=>"A targeting seal tightens around each foe as two arcs cross through its center.",
        Technique.Rip=>"Two offset cuts cross the target in quick succession, leaving a diagonal wound.",
        Technique.Drain=>"A spiral draws three threads of power out of the target and back to the caster.",
        Technique.Volley=>"Two ranks of darts arc out in a fan and converge on each enemy.",
        Technique.Plague=>"A pulsing cloud erupts into a web of falling droplets.",
        Technique.Strip=>"A shell cracks under a rising slash. A second sweep strips it away.",
        Technique.Shield=>"An inscribed disc rises inside a luminous protective dome.",
        Technique.Roar=>"Three expanding sound waves lift a spiral of light around the party.",
        Technique.Purify=>"Rings cascade down from a star, washing away the marks below.",
        Technique.Pulse=>"Paired motes race along a rising helix to the ally, followed by a pulse.",
        Technique.Execute=>"A great blade drops vertically through a starburst and splits the ground.",
        Technique.Ambush=>"Two trails race in from opposing flanks and slash across the target twice.",
        Technique.DrainLife=>"A siphon coils around each victim and carries sparks back to the caster.",
        Technique.Snare=>"Barbed strands draw inward and bind each foe at the feet.",
        Technique.Prison=>"Chains rise into a cage. A flash seals it over the target.",
        Technique.Meteor=>"A burning projectile falls diagonally and blasts rocks from the crater.",
        Technique.Bastion=>"A ridge of stone surges forward under a dome of light.",
        Technique.Haven=>"Two protective shells flower around a slowly turning ward.",
        Technique.Revive=>"A star lifts from the ground on three rising trails, then breaks into rays.",
        Technique.Renew=>"Three winding shoots unfold above rippling pools of light.",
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
