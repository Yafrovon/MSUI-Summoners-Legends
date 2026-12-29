using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    static bool Matches(Ally a,int type,int effect,int stars,int form){
        if(stars>0&&stars!=a.Stars||form>0&&a.Awakened!=(form==2))return false;
        var f=new Fighter{Kind=a.Kind,School=a.School,Awakened=a.Awakened};
        return f.Fits(type)&&(effect==0||f.MatchSlot(CollectionIndex.Effects[effect])>=0);
    }
    void ShowMatch(Fighter f,int slot){
        Reset("match",true);
        Fill(0,0,1280,720,new("020918ce"));
        Inlay(254,99,772,524);
        Text(f.Name+"    •    "+f.School,289,137,702,50,30,Tint(f.School),true);
        Text($"Skill {slot+1}    /    "+CollectionIndex.Effects[memberEffect],285,196,710,36,20,Amber,true);
        JewelLine(640,257,316);
        Ability(f,slot==3?4:slot,309,291,100);
        Text(f.Skill(slot),443,277,523,48,26,Gold);
        Text(f.Describe(slot),443,332,515,94,20,Cream).AutowrapMode=TextServer.AutowrapMode.WordSmart;
        string bonus=slot==2?f.Bonus:"";
        Text(bonus!=""?bonus:f.Awakened&&slot==f.Gift.Slot?f.Gift.Change:"",303,425,674,67,18,Aqua,true)
            .AutowrapMode=TextServer.AutowrapMode.WordSmart;
        Button("Back to matches",439,519,400,64,Collection,true);
    }
    void OpenMemberFilters()=>MemberFilters(memberType,memberEffect,memberStars,memberForm);
    void MemberFilters(int type,int effect,int stars,int form){
        Reset("member-filters");Header("Find companions",Collection);
        Text("TYPE",35,94,179,49,19,Gold);
        for(int i=0;i<CollectionIndex.Types.Length;i++){
            int k=i;
            Button(CollectionIndex.Types[i],136+124*i,96,118,48,()=>MemberFilters(k,effect,stars,form),i==type,size:17);
        }
        Text("STARS",35,153,104,48,19,Gold);
        for(int i=0;i<=(ownedView?6:5);i++){
            int k=i;
            Button(i==0?"All":i.ToString(),136+69*i,155,63,46,()=>MemberFilters(type,effect,k,form),i==stars,size:19);
        }
        if(ownedView){
            for(int i=0;i<3;i++){
                int k=i;
                Button(new[]{"Both forms","Unawakened","Awakened"}[i],703+i*183,155,175,46,
                    ()=>MemberFilters(type,effect,stars,k),i==form,size:18);
            }
        }else Text($"{(School)elementFilter}    •    {(catalogAwake?"Awakened":"Unawakened")}",673,150,543,58,21,Tint((School)elementFilter),true);
        Text("SKILL EFFECT",35,207,222,44,19,Gold);
        Text("Matches the selected form’s skills, including the fourth slot.",266,207,950,44,17,Dim);
        for(int i=0;i<CollectionIndex.Effects.Length;i++){
            int k=i,x=34+i%8*152,y=256+i/8*65;
            var b=Button(CollectionIndex.Effects[i],x,y,146,57,()=>MemberFilters(type,k,stars,form),i==effect,size:17);
            if(i!=effect&&i>0)Fill(x+12,y+51,122,2,i<20?new("3d8b80"):new("97574f"));
        }
        JewelLine(640,602,601);
        Button("Reset",38,625,205,60,()=>MemberFilters(0,0,0,0),size:20);
        string text=CollectionIndex.Types[type]+"    /    "+CollectionIndex.Effects[effect];
        Text(text,261,626,629,58,20,Cream,true);
        int count=MemberPool().Count(a=>Matches(a,type,effect,stars,form));
        Button((count==1?"Show 1 match":$"Show {count} matches")+"   ›",912,625,329,60,()=>{
            memberType=type;memberEffect=effect;memberStars=stars;memberForm=form;
            focused=-1;collectionOffset=0;Collection();
        },true);
    }
}
