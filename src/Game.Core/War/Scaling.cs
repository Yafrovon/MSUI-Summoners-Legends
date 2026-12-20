namespace War;

// The family supplies the kit and animations. Each elemental member has its
// own build. Encounter enemies keep encounter stats even with inflated boss HP.
public enum Build { Striker, Skirmisher, Bruiser, Vanguard, Protector, Controller, Medic, Warden, Priest }
public enum SkillBasis { ATK, HP, DEF, Speed, Guard, Vital, Buff, Recipient, Caster, Faith }
/// <summary>The stat a member is built on. Every member has one, whatever its role.</summary>
public enum Base { ATK, HP, DEF }
public sealed partial class Fighter
{
    public bool Encounter;
    public int Training;
    public Build Build=>Book.Archetypes[Kind][(int)School];
    public Base Base=>Build switch{
        Build.Vanguard or Build.Protector=>Base.DEF,
        Build.Bruiser or Build.Warden or Build.Medic=>Base.HP,
        _=>Base.ATK};
    public string Category=>Base switch{Base.DEF=>"Defense",Base.HP=>"HP",_=>"Attack"};
    public string Job=>Build switch{
        Build.Vanguard=>"DEF attacker",Build.Protector=>"DEF shielder",
        Build.Bruiser=>"HP attacker",Build.Striker=>"ATK attacker",Build.Skirmisher=>"Speed attacker",
        Build.Controller=>"ATK controller",Build.Medic=>"HP medic",Build.Warden=>"HP healer",_=>"ATK healer"};
    /// <summary>A shield or small heal a support move gives, as a share of the caster's own base stat.
    /// The three bases give about the same amount at equal level.</summary>
    public int Stock(int percent)=>Encounter?Max*percent/(Boss?400:100):Base switch{
        Base.HP=>Max*percent/100,Base.DEF=>Def*percent*11/100,_=>Atk*percent*5/100};
    public SkillBasis Scaling(int slot){
        if(slot is <0 or >3)throw new ArgumentOutOfRangeException(nameof(slot));
        if((Boss||MidBoss)&&Model is 2353 or 3222 or 11121 or 12110)return SkillBasis.ATK;
        if(slot==2&&Signature.Supportive())return SkillBasis.Buff;
        // A fourth skill scales as a striking signature does.
        if(slot==3)slot=2;
        if(slot==1&&Second.Buff())return SkillBasis.Buff;
        if(slot>0&&Family.Role=="Healer")return Encounter?SkillBasis.Recipient:Build switch{
            Build.Priest=>SkillBasis.Faith,Build.Warden=>SkillBasis.Caster,_=>SkillBasis.Recipient};
        if(Encounter)return SkillBasis.ATK;
        return Build switch{
            Build.Bruiser=>slot==0?SkillBasis.Vital:SkillBasis.HP,
            Build.Vanguard or Build.Protector=>slot==0?SkillBasis.Guard:SkillBasis.DEF,
            Build.Skirmisher=>slot==0?SkillBasis.ATK:SkillBasis.Speed,
            Build.Warden or Build.Medic=>SkillBasis.Vital,
            _=>SkillBasis.ATK};
    }
    public string StatLabel(int slot)=>Scaling(slot) switch{
        SkillBasis.Guard=>"ATK + DEF",SkillBasis.Vital=>"ATK + HP",SkillBasis.Speed=>"ATK + SPD",
        SkillBasis.HP=>"Max HP",SkillBasis.Recipient=>"Ally HP",SkillBasis.Caster=>"Caster HP",
        SkillBasis.Faith=>"Caster ATK",SkillBasis.Buff=>"Party buff",_=>Scaling(slot).ToString()};
    public string Formula(int slot)=>Scaling(slot) switch{
        SkillBasis.Vital=>"50% ATK + 8% max HP",SkillBasis.HP=>"16% max HP",
        SkillBasis.DEF=>"200% DEF",SkillBasis.Guard=>"50% ATK + 100% DEF",
        SkillBasis.Speed=>"ATK × (0.55 + 0.0035 × current SPD)",
        SkillBasis.Buff=>"Fixed buff",SkillBasis.Recipient=>"Recipient max HP",
        SkillBasis.Caster=>"Caster max HP",SkillBasis.Faith=>"5 × caster ATK",_=>"ATK"};
    double Attack=>Atk*(Has(Aura.Power)?1.5:1)*(Has(Aura.Weak)?.55:1);
    double Armor=>Def*(Has(Aura.Guard)?1.6:1)*(Has(Aura.Break)?.35:1);
    public double Strength(int slot)=>Scaling(slot) switch{
        SkillBasis.Vital=>Attack*.5+Max*.08+Training*4,
        SkillBasis.HP=>Max*.16+Training*8,
        SkillBasis.DEF=>Armor*2+Training*8,
        SkillBasis.Guard=>Attack*.5+Armor+Training*4,
        SkillBasis.Speed=>Attack*(.55+.0035*Pace),
        SkillBasis.ATK=>Attack,_=>0};
    // By build and not by the signature's scaling, so a healer whose signature is a ward still heals as its build does.
    public int RecoveryPool(Fighter recipient)=>Family.Role!="Healer"||Encounter||IndependentBoss?recipient.Max:Build switch{
        Build.Priest=>(int)(5*Attack),Build.Warden=>Max,_=>recipient.Max};
}
