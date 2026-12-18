namespace War;

public sealed partial class Profile
{
    // Slots 0..4 retain their original meaning for all existing saves.
    public const int SiteCount=18;
    public void PlaceBuilding(int landmark,int site){
        if(landmark is <0 or >=5||site is <0 or >=SiteCount)throw new ArgumentOutOfRangeException();
        var layout=Layout();
        int other=layout.FindIndex(l=>l.Position==site);
        if(other>=0)layout[other]=new(other,layout[landmark].Position);
        layout[landmark]=new(landmark,site);
    }
    public int[] Buildings=[0,0,0,0,0];
    public long CampMinute;
    public int BankedGold,BankedExperience;
    public int Storage=>Capacity+Buildings[2]*100;
    public int IncomeCap=>3000+Buildings[1]*1500;
    public int TrainingCap=>600+Buildings[3]*300;
    public int Cost(int id)=>2000*(1<<Buildings[id]);
    public static string Benefit(int id,int rank)=>id switch{
        0=>$"+{rank*5}% battle XP",
        1=>$"{5+rank*3} gold/min, cap {3000+rank*1500}",
        2=>$"{Capacity+rank*100} glyph slots",
        3=>$"{1+rank} XP/min, cap {600+rank*300}",
        _=>$"+{rank*5}% battle gold"
    };
    public bool ValidBuildings()=>Buildings is {Length:5}&&Buildings.All(i=>i is >=0 and <=3)&&
        CampMinute>=0&&BankedGold>=0&&BankedGold<=IncomeCap&&BankedExperience>=0&&BankedExperience<=TrainingCap;
    public void Accrue(long minute){
        if(minute<=CampMinute)return;
        long minutes=CampMinute==0?0:Math.Min(1440,minute-CampMinute);
        CampMinute=minute;
        BankedGold=Math.Min(IncomeCap,BankedGold+(int)minutes*(5+3*Buildings[1]));
        BankedExperience=Math.Min(TrainingCap,BankedExperience+(int)minutes*(1+Buildings[3]));
    }
    public void UpgradeBuilding(int id,long minute){
        if(id<0||id>=Buildings.Length||Buildings[id]>=3||Gold<Cost(id))throw new InvalidOperationException("Check rank and gold");
        Accrue(minute);
        Gold-=Cost(id);Buildings[id]++;
    }
    public void Collect(long minute){
        Accrue(minute);
        Gold+=BankedGold;BankedGold=0;
        var trainees=DisplayParty().Where(a=>a.Level<a.Stars*10).Take(3).ToArray();
        if(trainees.Length==0)return;
        foreach(var a in trainees)a.Gain(BankedExperience);
        BankedExperience=0;
    }
}
