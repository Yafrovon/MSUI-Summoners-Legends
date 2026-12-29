using War;
using System.Text.Json;

static class LiveCatalog {
    // Coefficients below describe the non-damage parts of the live action.
    static string Utility(Fighter a,int slot){
        string s=a.SupportFormula,r=a.HealingFormula;
        int form=a.Awakened?a.Style:-1;
        bool up=a.ImprovedSecond,healer=a.Family.Role=="Healer";
        if(slot==0)return form==11?"Heal 6% caster max HP":"";
        if(slot==1)return a.Second switch{
            Technique.Mend=>form==6?$"Heal 40% of ({r})":$"Heal 1/3 of ({r})",
            Technique.Shield or Technique.Aegis=>$"Shield {(up?16:a.Second==Technique.Shield?13:12)}% of ({s})",
            Technique.Purify=>$"Heal {(up?45:40)}% of ({r})", Technique.Pulse=>$"Heal 1/3 of ({r})",
            Technique.Prolong=>healer?$"Heal {(up?25:20)}% of ({r})":$"Heal {(up?15:12)}% of ({s})",
            Technique.Guard when form==7=>$"Shield 8% of ({s})",
            Technique.Dig when form==5=>$"Shield 12% of ({s})",_=>""};
        if(slot==3)return a.Fourth!.Name=="Deep Roots"?"Self shield 20% max HP and 85% provoke attempt for 1 turn":"";
        string u=a.Signature switch{
            Technique.Haven=>$"Heal 50% of ({r}) and shield 14% of ({s})",
            Technique.Revive or Technique.Renew=>$"Heal 50% of ({r})",
            Technique.Sanctum=>healer?$"Heal 25% of ({r})":$"Heal 10% of ({s})",
            Technique.SoulWard=>healer?$"Heal 30% of ({r})":$"Heal 25% of ({s})",
            Technique.WarSong=>$"Self shield 15% of ({s})",
            Technique.StandFast=>$"Shield 20% of ({s})",
            Technique.TimeBomb=>"Bomb 120% of signature power ignoring defense",
            Technique.DrainLife=>"Self heal 25% caster max HP",_=>""};
        return string.Join(". ",new[]{u,a.Build==Build.Protector?"Party shield equal to DEF":"",a.Bonus}.Where(v=>v!=""));
    }
    static object Skill(Fighter a,int slot){
        string kind=slot==3?a.Fourth!.Kind.ToString():"Active";
        var (hits,power)=slot switch{0=>(1,125),1=>a.SecondPower(),2=>a.SignaturePower(),_=>a.Fourth!.Name=="Hoard's Wrath"?(1,150):(0,0)};
        string target=slot switch{
            0=>"One foe",1 when a.Helps(slot)=>a.Second==Technique.Aegis?"One ally":"Party",
            1=>a.Second is Technique.Bash or Technique.Strip or Technique.Rip or Technique.Drain or Technique.Dazzle or Technique.Brand or Technique.Pounce?"One foe":"All foes",
            2 when a.Helps(slot)=>a.Signature==Technique.SoulWard?"One ally":"Party",
            2=>a.Signature.Single()||a.Signature==Technique.Frenzy?"One foe":"All foes",
            _=>a.Fourth!.Name=="Deep Roots"?"Self and all foes":kind=="Active"?"All foes":"Trigger"};
        return new {slot=slot+1,name=a.Skill(slot),kind,target,
            rule=slot switch{1=>a.Second.ToString(),2=>a.Signature.ToString(),_=>a.Skill(slot)},
            cd=slot switch{0=>0,1=>2,2=>a.Signature.Rest(),_=>a.Fourth!.Cooldown},
            hits,power,execute=slot==2&&a.Signature==Technique.Execute?a.SignaturePower(true).Power:0,
            basis=power>0?a.Formula(slot):"",stat=power>0?a.Scaling(slot).ToString():"",
            effect=a.Describe(slot),utility=Utility(a,slot),icon=slot==3?a.FourthIcon:a.Icon(slot),
            alternate=slot<3&&a.Alternate(slot)};
    }
    public static void Export(){
        var all=new List<object>();
        foreach(int k in Enumerable.Range(0,Book.Families.Length))
        foreach(School school in Enum.GetValues<School>()){
            var ally=new Ally{Kind=k,School=school,Level=60,Stars=6};
            var b=Fighter.Create(ally,[]);
            ally.Awakened=true;
            var a=Fighter.Create(ally,[]);
            object Spec(Fighter f)=>new{f.Max,f.Atk,f.Def,f.Speed,f.Crit,f.Damage,f.Accuracy,f.Resist,
                skills=Enumerable.Range(0,f.Slots).Select(slot=>Skill(f,slot)).ToArray()};
            all.Add(new {id=k*5+(int)school,k,family=a.Family.Name,grade=a.Family.Stars,models=a.Family.Models,
                element=school.ToString(),name=a.Name,role=a.Role,familyRole=a.Family.Role,build=a.Build.ToString(),primary=a.Base.ToString(),
                bonus=a.Tuning.Primary,spd=a.Tuning.Speed,leader=a.Trait.Name,scope=a.Trait.Activity,stat=a.Trait.Stat,amount=a.Trait.Percent,
                passive=a.Trait.Passive,trigger=a.Trait.Trigger,giftSlot=a.Gift.Slot+1,gift=a.Gift.Change,
                before=Spec(b),after=Spec(a)});
        }
        Console.WriteLine(JsonSerializer.Serialize(all));
    }
}
