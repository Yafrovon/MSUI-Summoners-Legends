namespace War;

// The family supplies the kit and animations. Each elemental member has its
// own build. Encounter enemies keep encounter stats even with inflated boss HP.
public enum Build { Striker, Skirmisher, Bruiser, Vanguard, Protector, Controller, Medic, Warden, Priest }
public enum SkillBasis { ATK, HP, DEF, Speed, Guard, Vital, Buff, Recipient, Caster, Faith, Shared }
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
    public Book.Tuning Tuning=>Book.Balance[Kind][(int)School];
    public bool ImprovedSecond=>Awakened&&Alternate(1)&&Gift.Slot==1;
    public SkillBasis Scaling(int slot){
        if(slot is <0 or >3)throw new ArgumentOutOfRangeException(nameof(slot));
        if((Boss||MidBoss)&&Model is 2353 or 3222 or 11121 or 12110)return SkillBasis.ATK;
        if(slot==2&&Signature.Supportive())return SkillBasis.Buff;
        // A fourth skill scales as a striking signature does.
        if(slot==3)slot=2;
        if(slot==1&&Second.Buff())return SkillBasis.Buff;
        if(slot>0&&Family.Role=="Healer")return Encounter?SkillBasis.Recipient:Build switch{
            Build.Priest=>SkillBasis.Faith,Build.Warden=>SkillBasis.Caster,_=>SkillBasis.Shared};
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
        SkillBasis.Faith=>"Caster ATK",SkillBasis.Shared=>"Both HP",SkillBasis.Buff=>UtilityLabel(slot),_=>Scaling(slot).ToString()};
    // Fixed effects have no power multiplier. Name the stat only on actual heals or wards.
    string UtilityLabel(int slot){
        if(slot==1&&Second is Technique.Shield or Technique.Aegis or Technique.Prolong||
           slot==2&&Signature.Supportive()){
            if(Family.Role=="Healer"&&(slot==1&&Second==Technique.Prolong||
               slot==2&&Signature is Technique.Sanctum or Technique.SoulWard))
                return Build switch{Build.Priest=>"Caster ATK",Build.Medic=>"Both HP",_=>"Caster HP"};
            return Base+" support";
        }
        return "Party buff";
    }
    public string SupportFormula=>Base switch{Base.HP=>"max HP",Base.DEF=>"11 × DEF",_=>"5 × ATK"};
    public string HealingFormula=>Build switch{
        Build.Medic=>"60% caster HP + 40% ally HP",Build.Warden=>"caster max HP",
        Build.Priest=>"5 × effective ATK",_=>SupportFormula};
    public string Formula(int slot)=>Scaling(slot) switch{
        SkillBasis.Vital=>"35% ATK + 12% max HP + 5 per rank",SkillBasis.HP=>"18% max HP + 8 per rank",
        SkillBasis.DEF=>"230% DEF + 8 per rank",SkillBasis.Guard=>"35% ATK + 150% DEF + 5 per rank",
        SkillBasis.Speed=>"ATK × (0.55 + 0.0035 × current SPD)",
        SkillBasis.Shared=>HealingFormula,
        SkillBasis.Buff=>UtilityLabel(slot)=="Party buff"?"Fixed buff":
            Family.Role=="Healer"&&!(slot==1&&Second is Technique.Shield or Technique.Aegis)?HealingFormula:SupportFormula,SkillBasis.Recipient=>"Recipient max HP",
        SkillBasis.Caster=>"Caster max HP",SkillBasis.Faith=>"5 × caster ATK",_=>"ATK"};
    double Attack=>Atk*(Has(Aura.Power)?1.5:1)*(Has(Aura.Weak)?.55:1);
    double Armor=>Def*(Has(Aura.Guard)?1.6:1)*(Has(Aura.Break)?.35:1);
    public double Strength(int slot)=>Scaling(slot) switch{
        SkillBasis.Vital=>Attack*.35+Max*.12+Training*5,
        SkillBasis.HP=>Max*.18+Training*8,
        SkillBasis.DEF=>Armor*2.3+Training*8,
        SkillBasis.Guard=>Attack*.35+Armor*1.5+Training*5,
        SkillBasis.Speed=>Attack*(.55+.0035*Pace),
        SkillBasis.ATK=>Attack,_=>0};
    // By build and not by the signature's scaling, so a healer whose signature is a ward still heals as its build does.
    public int RecoveryPool(Fighter recipient)=>Family.Role!="Healer"||Encounter||IndependentBoss?recipient.Max:Build switch{
        Build.Priest=>(int)(5*Attack),Build.Warden=>Max,Build.Medic=>(int)((3L*Max+2L*recipient.Max)/5),_=>recipient.Max};
}
