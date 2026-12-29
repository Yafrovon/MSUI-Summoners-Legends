using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    const int JournalStride=94;
    int journalForm=1,journalScroll;
    bool comparing,turning;
    float facing;
    void OpenJournal()=>OpenJournal(0);
    void OpenJournal(int form){
        journalScroll=Math.Max(0,Array.IndexOf(CollectionIndex.Families,journalKind)/3-2)*JournalStride;
        journalForm=form;comparing=false;facing=0;Journal();EventSound("page",-7);
    }
    void TurnJournalModel(InputEvent input){
        // Touch taps and drags already generate these mouse events.
        if(input is InputEventMouseButton {ButtonIndex:MouseButton.Left} b)
            turning=b.Pressed&&new Rect2(310,150,500,431).HasPoint(b.Position);
        if(turning&&input is InputEventMouseMotion m&&m.ButtonMask.HasFlag(MouseButtonMask.Left)){
            facing+=m.Relative.X*.012f;
            valley.Figures[1].Rotation=new(0,facing,0);
        }
    }
    Fighter JournalMember(School school,int form)=>Fighter.Create(new Ally{
        Id=1,Kind=journalKind,Stars=Book.Families[journalKind].Stars,
        School=school,Awakened=form>0,Trophy=form==2},[]);

    void Journal(){
        bool reuse=page=="journal";
        Reset("journal",reuse);turning=false;
        if(reuse)valley.ClearActors(false);
        else {Scene(p.Camp,portrait:true);valley.PortraitLighting();}
        var school=(School)schoolIndex;
        var actor=JournalMember(school,journalForm);
        var family=actor.Family;
        valley.Visible=!comparing;
        if(!comparing){
            valley.AddUnit(1,actor.Model,school,Vector3.Zero,1.31f,2.55f);
            // Keep the turntable centre fixed while rotating the actor.
            valley.Figures[1].Rotation=new(0,facing,0);
            // Idle flight height and wing spans can extend far beyond the bind pose.
            float height=Math.Clamp(valley.FigureHeight(1)*.5f,.81f,1.32f);
            (float center,float distance)=journalKind switch{
                10=>(3.22f,12.3f),
                16 when journalForm==0=>(2.25f,9.6f),
                27 or 63 or 85=>(1.63f,9.8f),
                38 or 46=>(1.42f,9.8f),
                43=>(1.97f,12.8f),
                60=>(1.65f,11.5f),
                53=>(1.74f,10.6f),
                68 or 69=>(2.27f,9.95f),
                74=>(2.53f,10.5f),
                75=>(1.88f,11.9f),
                13 or 34 or 49 or 54 or 79 or 83 or 94=>(height,10.35f),
                26 or 29=>(.55f,7.64f),
                7 or 24 or 33 or 36 or 41 or 92 or 93=>(height-.07f,9.55f),
                _=>(height,9.12f)};
            float offset=distance*.0655f;
            valley.Camera.Position=new(offset,center+1.14f,distance);
            valley.Camera.LookAt(new(offset,center,0));
            // Translucent spirits need a clean silhouette against the foliage.
            if(journalKind is 68 or 69){
                valley.Camera.Environment=new Godot.Environment{
                    BackgroundMode=Godot.Environment.BGMode.Color,BackgroundColor=new("121932"),
                    AmbientLightSource=Godot.Environment.AmbientSource.Color,AmbientLightColor=new("c9e0ff"),AmbientLightEnergy=.63f,
                    FogEnabled=true,FogMode=Godot.Environment.FogModeEnum.Depth,FogDepthBegin=12,FogDepthEnd=16,
                    FogDensity=1,FogLightColor=new("152541")};
            }else valley.Camera.Environment=null;
        }
        MenuBar();
        Button("‹  Allies",14,13,111,52,()=>{if(fromCollection)Collection();else OpenCollection(false);},size:18);
        Text("Journal",145,6,176,38,27,Gold);
        Text($"{p.Units.DistinctBy(a=>(a.Kind,a.School)).Count()} / {Book.Families.Length*5} owned",146,41,178,29,17,Dim);
        for(int i=0;i<5;i++){
            var e=(School)i;
            int x=326+142*i;
            Button("",x,13,131,51,()=>{schoolIndex=(int)e;comparing=false;Journal();});
            Text(e.ToString(),x,13,131,51,21,Tint(e),true);
            if(e==school)Fill(x+15,62,101,3,Tint(e));
        }
        Button(comparing?"View model":"Compare all",1053,13,209,51,()=>{comparing=!comparing;Journal();},comparing);
        FamilyGrid();
        if(comparing){JournalComparison();return;}

        Fill(310,78,500,84,new("0a1724c7"));
        Text(actor.Name,317,80,486,45,31,Tint(school),true);
        for(int i=0;i<family.Stars;i++){
            var star=new Polygon2D{Color=Gold,Position=new Vector2(789-18*i,101),
                Polygon=Enumerable.Range(0,10).Select(n=>Vector2.Up.Rotated(n*Mathf.Pi/5)*(n%2==0?9f:4.5f)).ToArray()};
            ui.AddChild(star);
        }
        string name=journalForm==0?school.ToString():family.Name;
        Text($"{name}     /     {actor.Job}",316,122,488,33,19,Cream,true);
        Fill(310,553,500,167,new("0a1724e5"));
        Text("‹    Drag to rotate    ›",324,554,472,35,17,Dim,true);
        for(int i=0;i<3;i++){
            int form=i;
            Button(new[]{"Recruit","Awakened","Raid look"}[i],325+i*159,593,151,52,()=>{journalForm=form;Journal();},form==journalForm,true,19);
        }
        string raid=Book.Instances[Book.SkinSource(journalKind)].Name;
        Text((p.Skins.Contains(journalKind)?"Raid look unlocked   •   ":"Raid look   •   ")+raid,320,652,480,46,17,Gold,true);
        JournalSkills(actor);
    }
    void FamilyGrid(){
        var order=CollectionIndex.Families;
        Box(0,77,310,643,"0a1522","856c45",0);
        var sheet=PortraitAtlas((School)schoolIndex,journalForm!=0);
        if(tour is "library" or "models" or "skins" && (sheet==null||sheet.GetSize()!=new Vector2(1280,1280)))
            throw new InvalidDataException("Render the local sheet with verify-war.ps1 -Tours portraits");
        BrowseCards(new(9,86,297,624),order.Length,3,JournalStride,journalScroll,px=>journalScroll=px,first=>{
            for(int i=first;i<Math.Min(first+3,order.Length);i++){
                int k=order[i],x=i%3*94,y=3;
                bool selected=k==journalKind;
                string title=Book.Families[k].Name;
                var button=Button(sheet==null?title:"",x,y,89,88,()=>{journalKind=k;facing=0;Journal();},selected,true,13);
                button.TooltipText=title;
                if(sheet!=null){
                    var tile=new AtlasTexture{Atlas=sheet,FilterClip=true,Region=new Rect2(
                        k%PortraitColumns*PortraitSize+1,k/PortraitColumns*PortraitSize+1,PortraitSize-2,PortraitSize-2)};
                    Put(new TextureRect{Texture=tile,ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,
                        TextureFilter=CanvasItem.TextureFilterEnum.LinearWithMipmaps,MouseFilter=MouseFilterEnum.Ignore},x+4,y+4,81,80);
                }
                if(selected){
                    var frame=Put(new Panel{MouseFilter=MouseFilterEnum.Ignore},x,y,89,88);
                    var border=Style(Colors.Transparent,Gold,4,5);border.ShadowSize=0;
                    frame.AddThemeStyleboxOverride("panel",border);
                }
                Fill(x+3,y+56,83,16,new("081421da"));
                StarRow(x+44-(Book.Families[k].Stars-1)*6,y+64,Book.Families[k].Stars,4.5f);
                foreach(var e in p.Units.Where(u=>u.Kind==k).Select(u=>u.School).Distinct()){
                    int dot=x+6+16*(int)e;
                    Fill(dot,y+73,13,10,new("081421"));
                    Fill(dot+1,y+74,11,8,Tint(e));
                }
            }
        });
    }
    void JournalSkills(Fighter actor){
        Box(810,77,470,643,"0b1826","856c45",0);
        Text("Abilities",830,84,170,41,25,Gold);
        Text("Tap to see a cast",1022,86,235,38,17,Dim,true);
        for(int i=0;i<3;i++){
            int slot=i,y=132+i*90;
            Button("",825,y,439,84,()=>{reviewFromJournal=true;Workshop(actor,slot);});
            Ability(actor,i,835,y+10,64);
            Text(actor.Skill(i),912,y+4,224,30,20,Cream);
            Text(actor.StatLabel(i),1136,y+5,119,28,15,Tint(actor.School),true);
            Text(actor.Describe(i),912,y+32,339,47,16,Dim).AutowrapMode=TextServer.AutowrapMode.WordSmart;
        }
        var t=actor.Trait;
        void TraitLine(int y,int slot,string title,string body){
            Ability(actor,slot,837,y+8,54);
            Text(title,908,y+1,350,30,18,slot==3?Green:Gold);
            Text(body,908,y+30,350,43,15,Cream).AutowrapMode=TextServer.AutowrapMode.WordSmart;
        }
        TraitLine(408,3,"Leader   •   "+t.Name,t.Activity+"     /     "+t.Bonus);
        if(t.Passive!="")TraitLine(489,4,"Passive   •   "+t.Passive,t.Trigger);
        int giftY=t.Passive==""?502:570;
        Fill(830,giftY-2,428,1,new("455767"));
        Text((actor.Awakened?"Awakened   •   ":"Upon awakening   •   ")+actor.Gift.Change,831,giftY,428,63,16,Gold,true)
            .AutowrapMode=TextServer.AutowrapMode.WordSmart;
        var member=p.Units.FirstOrDefault(u=>u.Kind==journalKind&&u.School==actor.School);
        int source=Array.FindIndex(Book.Regions,r=>r.Native==journalKind&&(int)Book.NativeSchool(Array.IndexOf(Book.Regions,r))==schoolIndex);
        bool sanctuary=Book.SanctuaryPool(actor.School).Contains(journalKind);
        var where=source>=0?Book.Regions[source].Name:sanctuary?actor.School+" Sanctuary":
            schoolIndex>=3?"Lunar scroll":actor.Family.Stars==2?"Normal scroll":"Arcane scroll";
        Button(member==null?"Find   •   "+where:"Roster   •   "+member.Name,826,648,437,55,()=>{
            if(member!=null){unit=member.Id;Roster();}
            else if(source>=0){area=source;tier=0;Map();}
            else if(sanctuary)Choose(new Trip(Mode.Sanctuary,schoolIndex));
            else Summon();
        },member!=null,true,19);
    }
    void JournalComparison(){
        Fill(310,78,970,642,new("0b1724"));
        Text(Book.Families[journalKind].Name,337,87,350,51,27,Gold);
        Text("Choose a member to see its model and abilities.",722,90,536,46,18,Dim);
        string[] columns=["Awakened","Basic","Second skill","Signature"];
        for(int i=0;i<4;i++)Text(columns[i],344+i*229,145,220,36,18,Gold);
        for(int i=0;i<5;i++){
            var e=(School)i;
            var f=JournalMember(e,1);
            int y=187+i*104;
            Button("",328,y,934,94,()=>{schoolIndex=(int)e;comparing=false;journalForm=1;Journal();});
            if(i==schoolIndex)Fill(329,y+5,4,84,Tint(e));
            Portrait(journalKind,341,y+21,48,e);
            Text(f.Name,398,y+10,167,35,19,Tint(e));
            Text($"{e}   •   {f.Job}",398,y+45,170,35,14,Dim);
            for(int slot=0;slot<3;slot++){
                int x=573+slot*229;
                Ability(f,slot,x,y+20,54);
                Text(f.Skill(slot),x+62,y+8,160,48,17,Cream).AutowrapMode=TextServer.AutowrapMode.WordSmart;
                Text(f.StatLabel(slot),x+62,y+55,157,25,15,Tint(e));
            }
        }
    }
}
