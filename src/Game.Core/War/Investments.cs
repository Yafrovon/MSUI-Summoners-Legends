namespace War;

public enum Investment { Awakening, Evolution, Training }

// The preview is a snapshot. Never mutate an owned ally just to render a look.
public sealed record GrowthPreview(Investment Kind,Ally Before,Ally After,Fighter Was,Fighter Now,
    int Cost,int Available,string Requirement)
{
    public bool Ready=>Requirement.Length==0;
    public int Slot=>Kind==Investment.Awakening?Now.Gift.Slot:0;
    public bool FinalStar=>Kind==Investment.Evolution&&After.Stars==6;
}

public sealed partial class Profile
{
    public GrowthPreview PreviewInvestment(Ally a,Investment kind,Ally? copy=null){
        if(!Units.Contains(a))throw new InvalidOperationException("Ally no longer in roster");
        if(copy!=null&&(kind!=Investment.Training||copy==a||copy.Kind!=a.Kind||!Units.Contains(copy)||Protected(copy)))
            throw new InvalidOperationException("Protected duplicate");
        var before=a.AtLevel(a.Level);
        var after=a.AtLevel(a.Level);
        int cost,available;
        string need="";
        switch(kind){
            case Investment.Awakening:
                cost=5;available=Shards[(int)a.School];
                if(a.Awakened)need="Already awakened";
                else if(available<cost)need=$"Need {cost-available} more {a.School} shards";
                after.Awakened=true;
                break;
            case Investment.Evolution:
                cost=3*a.Stars;available=Essence;
                if(a.Stars>=6)need="At the highest grade";
                else {
                    after.Stars++;
                    if(a.Level!=a.Stars*10)need=$"Reach level {a.Stars*10} first";
                    else if(available<cost)need=$"Need {cost-available} more growth stones";
                }
                break;
            case Investment.Training:
                cost=1;available=copy==null?Trainers:1;
                if(a.Training>=6)need="Fully trained";
                else {
                    after.Training++;
                    if(available<1)need="Choose an eligible copy or earn a trainer";
                }
                break;
            default:throw new ArgumentOutOfRangeException(nameof(kind));
        }
        var gear=Worn(a.Id).ToArray();
        return new(kind,before,after,Fighter.Create(before,gear),Fighter.Create(after,gear),cost,available,need);
    }

    public GrowthPreview Invest(Ally a,Investment kind,Ally? copy=null){
        var plan=PreviewInvestment(a,kind,copy);
        if(!plan.Ready)throw new InvalidOperationException(plan.Requirement);
        switch(kind){
            case Investment.Awakening:Shards[(int)a.School]-=plan.Cost;break;
            case Investment.Evolution:Essence-=plan.Cost;break;
            case Investment.Training:
                if(copy==null)Trainers--;
                else Units.Remove(copy);
                break;
        }
        a.Awakened=plan.After.Awakened;
        a.Stars=plan.After.Stars;
        a.Training=plan.After.Training;
        return plan;
    }
}
