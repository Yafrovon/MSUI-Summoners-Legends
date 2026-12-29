using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    bool fromCollection,ownedView;
    int elementFilter,collectionOffset,collectionFilter,focused,memberType,memberEffect,memberStars,memberForm;
    int[] memberKeys=[];
    IEnumerable<Ally> MemberPool()
    {
        IEnumerable<Ally> entries=ownedView
            ?p.Units.Where(a=>elementFilter<0||(int)a.School==elementFilter)
            :CollectionIndex.Families.Select(kind=>new Ally{
                Kind=kind,School=(School)elementFilter,Stars=Book.Families[kind].Stars,Awakened=catalogAwake});
        var copies=p.Units.GroupBy(a=>Profile.Entry(a.Kind,a.School)).ToDictionary(g=>g.Key,g=>g.Count());
        int Count(Ally a)=>copies.GetValueOrDefault(Profile.Entry(a.Kind,a.School));
        return entries.Where(a=>collectionFilter switch{
            1=>ownedView?a.Locked:Count(a)>0,2=>ownedView?Count(a)>1:Count(a)==0,3=>p.Skins.Contains(a.Kind),_=>true});
    }
    bool catalogAwake;
    const int FamilyStride=144,FamilyColumns=6;
    void OpenCollection(bool owned)
    {
        ownedView=owned;memberType=memberEffect=memberStars=memberForm=collectionFilter=collectionOffset=0;catalogAwake=false;
        elementFilter=owned?-1:schoolIndex;
        focused=-1;
        Collection();
    }
    void Collection()=>Collection(false);
    void Collection(bool followSelection)
    {
        fromCollection=true;
        bool reuse=page=="collection";
        Reset("collection",reuse);
        if(reuse)valley.ClearActors(false);
        else{Scene(p.Camp,portrait:true);valley.PortraitLighting();}
        MenuBar();
        Button("‹  Camp",22,14,132,50,Home);
        Text("Collection",182,ownedView?12:4,196,ownedView?55:42,31,Gold);
        if(!ownedView)Text($"{p.Discoveries.Count} / {Book.Families.Length*5} discovered",182,43,197,29,16,Dim);
        Button("My allies",384,14,158,50,()=>OpenCollection(true),ownedView,size:19);
        Button("All families",553,14,183,50,()=>OpenCollection(false),!ownedView,size:19);
        Resources();

        var owned=p.Units.GroupBy(a=>Profile.Entry(a.Kind,a.School)).ToDictionary(g=>g.Key,g=>g.Count());
        int Count(Ally a)=>owned.GetValueOrDefault(Profile.Entry(a.Kind,a.School));
        int Key(Ally a)=>ownedView?a.Id:a.Kind;
        var list=MemberPool().Where(a=>Matches(a,memberType,memberEffect,memberStars,memberForm)).Ranked().ToArray();
        int previous=Array.IndexOf(memberKeys,focused);
        memberKeys=list.Select(Key).ToArray();
        int index=Array.IndexOf(memberKeys,focused);
        if(index<0&&list.Length!=0){index=0;focused=memberKeys[0];}
        // Changing colors or forms should not pull a scrolled-away selection back into view.
        if(followSelection&&index>=0&&index!=previous){
            int top=index/FamilyColumns*FamilyStride;
            collectionOffset=Math.Clamp(collectionOffset,Math.Max(0,top-FamilyStride*2),top);
        }
        Inlay(393,95,865,607);
        int tabs=Enum.GetValues<School>().Length+(ownedView?1:0);
        for(int i=0;i<tabs;i++){
            int value=ownedView?i-1:i,w=829/tabs,x=414+w*i;
            bool active=elementFilter==value;
            var e=(School)value;
            var b=Button("",x,115,w-6,49,()=>{
                elementFilter=value;
                if(!ownedView)schoolIndex=value;
                Collection(true);
            },active);
            if(value>=0){
                RewardArt(new(RewardKind.Shard,1,e),x+9,124,31);
                Text(e.ToString(),x+42,115,w-54,49,19,Tint(e),true);
            }else Text("All",x,115,w-6,49,20,Cream,true);
            if(active)b.AddThemeStyleboxOverride("normal",Style(new("382f27"),value<0?Gold:Tint(e),2));
        }
        if(list.Length==0){
            Text("No allies match these filters",464,302,717,73,27,Gold,true);
            Button("Clear filters",699,398,246,54,()=>{
                collectionFilter=memberType=memberEffect=memberStars=memberForm=collectionOffset=0;
                if(ownedView)elementFilter=-1;
                Collection();
            },true);
            Wash(0,342,393,378,"020c1700","04101ffb");
            Button("Summoning circle",41,612,314,61,Summon,true);
        }else{
            BrowseCards(new(414,178,830,432),list.Length,FamilyColumns,FamilyStride,collectionOffset,px=>collectionOffset=px,first=>{
                for(int i=first;i<Math.Min(first+FamilyColumns,list.Length);i++){
                    var a=list[i];var k=Key(a);
                    int x=i%FamilyColumns*136,y=4;
                    bool chosen=k==focused,found=Count(a)>0;
                    Color hue=Tint(a.School);
                    var tile=Button("",x,y,130,135,()=>{
                        if(focused==k){InspectMember(a);return;}
                        focused=k;Collection();
                    });
                    tile.AddThemeStyleboxOverride("normal",Style(new(chosen?"31302c":"0d1e30"),chosen?Gold:hue.Darkened(.44f),chosen?3:1,5));
                    Wash(x+4,y+4,122,85,hue.Darkened(.48f).ToHtml(),"0c1a2c00");
                    Portrait(a.Kind,x+23,y+4,84,a.School,a.Awakened);
                    if(!found)Fill(x+4,y+4,122,84,new("07112274"));
                    Fill(x+4,y+69,122,22,new(a.Awakened?"50285bf5":"041225db"));
                    if(a.Awakened)Drawing(x+16,y+80,c=>Diamond(c,Vector2.Zero,4,8,new("f0bdff")));
                    StarRow(x+65-(a.Stars-1)*7.5f,y+79,a.Stars,6);
                    RewardArt(new(RewardKind.Shard,1,a.School),x+5,y+6,22);
                    string badge=ownedView?$"{a.Level}":found?"×"+Count(a):"";
                    if(badge!=""){
                        Box(x+91,y+6,33,24,"081420ef","ad915e",4);
                        Text(badge,x+91,y+5,33,25,15,Gold,true);
                    }
                    if(ownedView&&a.Locked)ImageAt("mark-lock",x+6,y+35,21,21);
                    Text(a.Name,x+4,y+89,122,44,a.Name.Length>=16?13:15,found?Cream:Dim,true).AutowrapMode=TextServer.AutowrapMode.WordSmart;
                    if(chosen||a.Stars>=5)Trim(x+3,y+3,124,129,20);
                }
            });
            FocusMember(list[index],Count(list[index]));
        }
        string[] filters=ownedView?["All allies","Locked","Duplicates","Raid looks"]:["Status","Owned","Missing","Raid looks"];
        Button(filters[collectionFilter]+"  ›",414,623,199,54,()=>{collectionFilter=(collectionFilter+1)%4;collectionOffset=0;Collection();},collectionFilter!=0,size:18);
        bool activeFilters=memberEffect+memberType+memberStars+memberForm>0;
        string summary=memberEffect!=0?CollectionIndex.Effects[memberEffect]:memberType!=0?CollectionIndex.Types[memberType]:
            memberStars>0?memberStars+" stars":memberForm>0?"Form":"Type & effect";
        Button(summary+"   ›",624,623,213,54,OpenMemberFilters,activeFilters,size:18);
        string noun=ownedView?(list.Length==1?"ally":"allies"):(list.Length==1?"family":"families");
        Text($"{list.Length} {noun}",850,623,186,54,19,Gold,true);
        if(list.Length>FamilyColumns*3)
            Button("↑   Top",1054,623,181,54,()=>{cardScroll!.Stop();cardScroll.Move(0);},size:18);
    }
    void InspectMember(Ally a)
    {
        if(ownedView){unit=a.Id;Roster();}
        else {schoolIndex=(int)a.School;journalKind=a.Kind;OpenJournal(catalogAwake?1:0);}
    }
    void FocusMember(Ally a,int count)
    {
        var f=Fighter.Create(a,ownedView?p.Worn(a.Id):[]);
        valley.AddUnit(1,a.Model,a.School,Vector3.Zero,1.59f,1.96f);
        valley.Figures[1].GetChild<Node3D>(1).Hide();
        float height=Math.Clamp(valley.FigureHeight(1)*.39f,.7f,1.25f);
        float distance=a.Kind is 10 or 16 or 43 or 60 or 74 or 75?12.4f:9.2f;
        valley.Camera.Position=new(0,height+1.2f,distance);
        valley.Camera.LookAt(new(0,height,0));
        valley.Camera.HOffset=distance*.368f;
        Wash(0,80,394,173,"061324f9","06132400");
        Wash(0,390,394,330,"04122100","041220ff");
        Text(a.Name,12,97,371,47,a.Name.Length>=22?21:27,Tint(a.School),true);
        Text($"{a.School}   •   {f.Job}",10,140,376,35,19,Cream,true);
        StarRow(196-(a.Stars-1)*11,192,a.Stars,9);
        if(memberEffect!=0){
            int slot=f.MatchSlot(CollectionIndex.Effects[memberEffect]);
            Button("",28,392,340,51,()=>ShowMatch(f,slot));
            Ability(f,slot==3?4:slot,36,398,39);
            Text(f.Skill(slot)+"   ›",82,392,276,50,18,Aqua,true);
        }
        Box(23,454,350,147,"091b2bf4","ac8750");
        Trim(28,459,340,137,20);
        if(ownedView){
            Text($"{(a.Awakened?"Awakened":"Unawakened")}   •   Lv {a.Level}   •   {p.Worn(a.Id).Count()}/6 glyphs",35,464,326,40,17,a.Awakened?new("efbbff"):Gold,true);
            Text($"HP  {f.Max:N0}     •     ATK  {f.Atk:N0}",34,503,328,36,19,Cream,true);
            Text($"DEF  {f.Def:N0}     •     Speed  {f.Speed}",34,539,328,37,19,Cream,true);
            Button("Details",26,622,162,58,()=>InspectMember(a),true);
            Button("Glyphs",201,622,169,58,()=>{unit=a.Id;OpenGear(Collection);});
        }else{
            int seen=p.Discoveries.Count(k=>k%5==(int)a.School);
            Text($"{a.School}   •   {seen} / {Book.Families.Length} found",36,462,323,40,19,Gold,true);
            Fill(58,508,280,6,new("223449"));Fill(58,508,280f*seen/Book.Families.Length,6,Tint(a.School));
            Text(count>0?$"Owned   ×{count}":p.Discoveries.Contains(Profile.Entry(a.Kind,a.School))?"Previously owned":"Undiscovered",
                32,520,330,32,18,count>0?Green:Dim,true);
            Button("Unawakened",33,548,161,47,()=>{catalogAwake=false;Collection(true);},!catalogAwake,size:17);
            Button("Awakened",200,548,161,47,()=>{catalogAwake=true;Collection(true);},catalogAwake,size:17);
            Button("View journal   ›",26,622,344,58,()=>InspectMember(a),true);
        }
    }
}
