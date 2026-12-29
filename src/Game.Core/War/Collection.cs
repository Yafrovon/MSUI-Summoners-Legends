namespace War;

// Roster browsing is independent of deployment order, team saves and summoning order.
public static class CollectionIndex
{
    public static IOrderedEnumerable<Ally> Ranked(this IEnumerable<Ally> allies)=>allies
        .OrderBy(a=>a.Stars).ThenBy(a=>a.Awakened).ThenByDescending(a=>a.Level)
        .ThenBy(a=>a.Kind).ThenBy(a=>a.School).ThenBy(a=>a.Id);
    public static readonly int[] Families=Enumerable.Range(0,Book.Families.Length)
        .OrderBy(k=>Book.Families[k].Stars).ThenBy(k=>k).ToArray();
    public static readonly string[] Types=["Any type","ATK base","DEF base","HP base","Support","Healer","Controller","Attacker","Shielder"];
    public static bool Fits(this Fighter f,int type)=>type switch{
        0=>true,1=>f.Base==Base.ATK,2=>f.Base==Base.DEF,3=>f.Base==Base.HP,4=>f.Role=="Support",
        5=>f.Role=="Healer"||f.Build is Build.Medic or Build.Priest or Build.Warden,
        6=>f.Build==Build.Controller,7=>f.Build is Build.Striker or Build.Bruiser or Build.Vanguard or Build.Skirmisher,
        8=>f.Build==Build.Protector,_=>false};

    // Named skill effects only. Never infer a match from flavor text or from equipped gear.
    public static readonly string[] Effects=["Any effect","Heal","Cleanse","Revive","Shield","Immunity","Regen","Invincible",
        "ATK up","DEF up","Haste","Crit up","Crit DMG up","Bar boost","Counter","Reflect","Shorten CDs","Extend buffs","Endure","Soul ward",
        "DEF break","ATK down","Slow","Bar drain","Stun","Freeze","Sleep","Provoke","Silence","Poison","Block healing","Strip",
        "Blind","Brand","Block buffs","Bomb","Oblivion","Delay skills","Steal buffs","Threat"];
    static readonly Dictionary<Technique,string[]> Tags=new(){
        [Technique.Blight]=["Block healing"],[Technique.Dig]=["Provoke"],[Technique.Guard]=["DEF up"],
        [Technique.Gust]=["Slow","Bar drain"],[Technique.Howl]=["Crit up","Crit DMG up","Bar boost"],[Technique.Mend]=["Heal","Regen","Immunity"],
        [Technique.Nova]=["Freeze"],[Technique.Pounce]=["Stun"],[Technique.Rally]=["ATK up","Bar boost"],[Technique.Web]=["Sleep"],
        [Technique.Bash]=["Stun","Bar drain"],[Technique.Mark]=["Provoke","ATK down"],[Technique.Rip]=["Poison","Slow"],
        [Technique.Drain]=["Bar drain","Bar boost"],[Technique.Volley]=["Slow"],[Technique.Plague]=["Poison","Block healing"],
        [Technique.Strip]=["Strip","DEF break"],[Technique.Shield]=["Shield","DEF up"],[Technique.Roar]=["Haste","Bar boost"],
        [Technique.Purify]=["Heal","Cleanse"],[Technique.Pulse]=["Heal","Bar boost"],[Technique.Break]=["DEF break"],
        [Technique.Freeze]=["Freeze"],[Technique.Storm]=["Bar drain","Haste"],[Technique.Seal]=["Silence","Delay skills"],
        [Technique.Frenzy]=["Crit up"],[Technique.Venom]=["Poison","Block healing"],[Technique.Execute]=[],
        [Technique.Ambush]=["Strip","Stun"],[Technique.DrainLife]=["Heal"],[Technique.Snare]=["Slow","Bar drain"],
        [Technique.Prison]=["Stun","Delay skills"],[Technique.Meteor]=["ATK down"],[Technique.Bastion]=["DEF up"],
        [Technique.Renew]=["Cleanse","Heal","Regen"],[Technique.Revive]=["Heal","Cleanse","Revive"],
        [Technique.Haven]=["Heal","Cleanse","Shield","Immunity"],[Technique.Embolden]=["Crit DMG up","Bar boost"],
        [Technique.Aegis]=["Shield"],[Technique.Riposte]=["Counter"],[Technique.Mirror]=["Reflect"],
        [Technique.Quicken]=["Shorten CDs","Bar boost"],[Technique.Prolong]=["Extend buffs","Heal"],
        [Technique.Dazzle]=["Blind"],[Technique.Brand]=["Brand"],[Technique.Hush]=["Block buffs"],
        [Technique.StandFast]=["Endure","Shield","Cleanse","Bar boost"],[Technique.SoulWard]=["Soul ward","Heal","Cleanse","Bar boost"],
        [Technique.WarSong]=["Haste","ATK up","Threat","Shield"],[Technique.Sanctum]=["Invincible","Cleanse","Heal"],
        [Technique.TimeBomb]=["Bomb","Stun"],[Technique.Forget]=["Strip","Oblivion"],[Technique.Thieve]=["Strip","Steal buffs"]};

    public static int MatchSlot(this Fighter f,string effect)
    {
        if(effect==(f.Skill(0) switch{"Sunder"=>"DEF break","Rend"=>"ATK down","Hex"=>"Poison","Spark"=>"Slow","Fang"=>"Bar boost",_=>""}))return 0;
        if(Tags[f.Second].Contains(effect))return 1;
        if(f.Awakened){
            if(f.Style==11&&effect=="Heal")return 0;
            if(!f.Alternate(1)&&(effect==(f.Style switch{4=>"Bar boost",5 or 7=>"Shield",8 or 22=>"Bar drain",9=>"Haste",
                13=>"Cleanse",14=>"Strip",23=>"Block healing",_=>""})||f.Style==22&&effect=="Bar boost"))return 1;
        }
        if(Tags[f.Signature].Contains(effect)||effect=="Strip"&&f.Family.Role=="Hex"&&!f.Signature.Supportive()||
           effect=="Shield"&&f.Build==Build.Protector)return 2;
        bool strikes=!f.Signature.Supportive()&&!f.Signature.Healing();
        if((strikes||f.Signature.Supportive())&&effect==(f.Variant?.Effect switch{
            "Stagger"=>"Bar drain","Rupture"=>"DEF break","Mire"=>"Slow","Blunt"=>"ATK down","Blight"=>"Block healing",
            "Venom"=>"Poison","Seal"=>"Silence","Knock"=>"Stun","Rush"=>"Bar boost","Siphon"=>"Heal",
            "Armor"=>"DEF up","Shell"=>"Shield","Frenzy"=>"Crit up",_=>""}))return 2;
        if(!strikes&&effect==(f.Variant?.Effect switch{"Tempo"=>"Bar boost","Grace"=>"Regen","Shelter"=>"Shield",_=>""}))return 2;
        if(strikes&&(f.Kind,effect) is (10,"ATK down") or (11,"Shield") or (18,"Bar boost") or (20,"Heal"))return 2;
        if((f.Fourth?.Name,effect) is ("Last Bastion","Shield") or ("Deep Roots","Provoke" or "Shield" or "DEF up")
            or ("Hoard's Wrath","Haste") or ("Blood Scent","Bar boost") or ("Static Lock","Bar drain"))return 3;
        return -1;
    }
}
