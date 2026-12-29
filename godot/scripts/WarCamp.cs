using Godot;
using War;
namespace ScrollsAndSlots;
public partial class WarGame
{
    readonly List<(Button button,int lot)> homeLabels=[];
    bool panning,dragged;
    Vector2 startDrag;
    readonly Dictionary<int,Vector2> fingers=[];
    readonly Dictionary<int,Valley.HomeView> views=[];
    readonly List<(Button button,int site)> emptySites=[];
    (List<Placement> lots,int decor)? homeUndo;
    Button? works,overview;
    int shownCamp;
    bool arranging;
    long Minute=>qa&&!menuPreview?1000:DateTimeOffset.UtcNow.ToUnixTimeSeconds()/60;
    void RememberHome()=>homeUndo=(p.Layout().ToList(),p.Decorations.GetValueOrDefault(p.Camp));
    void LeaveCamp(){
        if(page=="home"&&valley!=null&&!arranging)views[shownCamp]=valley.CurrentView;
        fingers.Clear();emptySites.Clear();overview=null;
    }
    public override void _Input(InputEvent input){
        if(cancelDialog==null&&cardScroll?.Handle(input)==true){GetViewport().SetInputAsHandled();return;}
        if(page=="journal"&&!comparing){TurnJournalModel(input);return;}
        if(page!="home"||move>=0)return;
        // The first finger is handled by Godot's normal touch-to-mouse path.
        // A second finger cancels the tap and anchors zoom at the midpoint.
        if(input is InputEventScreenTouch touch){
            if(touch.Pressed)fingers[touch.Index]=touch.Position;else fingers.Remove(touch.Index);
            if(fingers.Count>=2){panning=false;dragged=true;}
        }else if(input is InputEventScreenDrag drag&&fingers.TryGetValue(drag.Index,out var last)){
            fingers[drag.Index]=drag.Position;
            if(fingers.Count!=2)return;
            var other=fingers.First(f=>f.Key!=drag.Index).Value;
            float old=last.DistanceTo(other),now=drag.Position.DistanceTo(other);
            if(old>18&&now>18){
                var mid=(last+other)*.5f;
                valley.ZoomAt(mid,old/now);
                valley.Pan(mid,(drag.Position+other)*.5f);
            }
        }
    }
    public override void _GuiInput(InputEvent input){
        if(page!="home"||move>=0||fingers.Count>=2)return;
        if(input is InputEventMouseButton b){
            if(b.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown){
                if(b.Pressed)valley.ZoomAt(b.Position,b.ButtonIndex==MouseButton.WheelUp?.87f:1.15f);
                return;
            }
            if(b.ButtonIndex!=MouseButton.Left)return;
            if(b.Pressed){startDrag=b.Position;panning=true;dragged=false;}
            else if(panning){
                panning=false;
                if(!dragged){
                    var id=valley.SelectResident(b.Position);
                    if(id>0){unit=id;Roster();return;}
                    var point=valley.GroundAt(b.Position);
                    for(int k=0;k<5;k++)if(point.DistanceTo(valley.BuildingsAt[k])<3.1f){Operate(k);return;}
                }
            }
        }
        if(input is InputEventMouseMotion m&&panning){
            if(m.Position.DistanceTo(startDrag)>7)dragged=true;
            if(dragged)valley.Pan(m.Position-m.Relative,m.Position);
        }
    }
    void Operate(int i){
        switch(i){case 0:Summon();break;case 1:Chronicle();break;case 2:OpenGear(null);break;case 3:OpenCollection(true);break;case 4:Modes();break;}
    }
    void UpdateHome(){
        if(p.CampMinute<Minute&&works!=null&&IsInstanceValid(works)){
            p.Accrue(Minute);works.Text=$"Camp works   •   {p.BankedGold} gold";
        }
        bool far=valley.CurrentView.Zoom>1.8f;
        if(overview!=null)overview.Text=far?"Return":"Overview";
        for(int id=0;id<homeLabels.Count;id++){
            var (button,lot)=homeLabels[id];
            bool compact=far||valley.CurrentView.Zoom>1.32f;
            if((button.Text=="")!=compact){
                button.Text=compact?"":button.TooltipText;
                button.IconAlignment=compact?HorizontalAlignment.Center:HorizontalAlignment.Left;
                button.Size=new(compact?53:155,46);
            }
            var point=valley.Lots[lot]+Vector3.Up*(compact?1.1f:valley.Roof[id]+.18f);
            var at=valley.Camera.UnprojectPosition(point);
            button.Visible=!valley.Camera.IsPositionBehind(point)&&at.X>0&&at.X<1280&&at.Y>42&&at.Y<542;
            button.Position=new(Math.Clamp(at.X-button.Size.X*.5f,7,1273-button.Size.X),Math.Clamp(at.Y-(compact?48:21),92,475));
        }
        foreach(var (button,site) in emptySites){
            var at=valley.Camera.UnprojectPosition(valley.Lots[site]);
            button.Position=at-button.Size*.5f;
        }
        if(arranging)SeparateLabels();
    }
    // On a steep slope or a narrow street, projected labels can meet even
    // though the props are well separated. Use the nearest free hit target.
    void SeparateLabels(){
        var placed=new List<Rect2>();
        foreach(var b in homeLabels.Select(item=>item.button).Concat(emptySites.Select(item=>item.button))){
            var pos=b.Position;
            float best=float.PositiveInfinity;
            for(int radius=0;radius<=7;radius++){
                if(radius*12>best)break;
                for(int k=0;k<Math.Max(1,8*radius);k++){
                    var delta=Vector2.Right.Rotated(k*Mathf.Tau/Math.Max(1,8*radius))*radius*12;
                    var point=(pos+delta).Clamp(new Vector2(8,96),new Vector2(1219,492));
                    float distance=point.DistanceTo(pos);
                    if(distance>=best)continue;
                    var rect=new Rect2(point,b.Size).Grow(2);
                    if(placed.Any(box=>box.Intersects(rect)))continue;
                    best=distance;b.Position=point;
                }
            }
            placed.Add(new(b.Position,b.Size));
        }
    }
    readonly Dictionary<int,Valley.HomeView> closeViews=[];
    void ToggleOverview(){
        if(valley.CurrentView.Zoom>1.8f){
            if(closeViews.TryGetValue(p.Camp,out var previous))valley.RestoreView(previous);else valley.ViewHome(0,0,reset:true);
        }else{
            closeViews[p.Camp]=valley.CurrentView;
            valley.RestoreView(Valley.Overview);
        }
    }
    void SetSite(int site){
        if(move is <0 or >=5)return;
        if(p.Layout()[move].Position!=site){
            RememberHome();p.PlaceBuilding(move,site);Save();
        }
        move=5;Home();
    }
    void BuildHome(){
        shownCamp=p.Camp;arranging=move>=0;
        p.Accrue(Minute);
        if(arranging)valley.RestoreView(Valley.Overview);
        else if(views.TryGetValue(p.Camp,out var view))valley.RestoreView(view);
        string[] names=["Summon","Chronicle","Glyphs","Roster","Expeditions"];
        foreach(var node in p.Layout()){
            int i=node.Landmark;
            valley.LandmarkAt(i,node.Position,p.Buildings[i],p.Camp);
            var b=Button(names[i],0,0,155,46,()=>{
                if(move<0){Operate(i);return;}
                if(move==5){move=i;Home();return;}
                SetSite(node.Position);
            },move==i,true,arranging?16:18);
            b.Icon=media.Texture(LandmarkIcon(i));
            b.ExpandIcon=true;b.AddThemeConstantOverride("icon_max_width",31);
            b.TooltipText=names[i];
            homeLabels.Add((b,node.Position));
        }
        if(move is >=0 and <5){
            for(int i=0;i<Profile.SiteCount;i++){
                if(p.Layout().Any(x=>x.Position==i))continue;
                int site=i;
                emptySites.Add((Button("+",0,0,52,46,()=>SetSite(site),size:26),site));
            }
        }
        int decor=p.Decorations.GetValueOrDefault(p.Camp);
        if(decor>0)valley.CampDecor(new[]{"","elwynnvineyard01","westfallcrate","stormwindlionbanner"}[decor],-1);
        if(p.RaidWins>0)valley.CampDecor("stormwindlionbanner",1);
        valley.Populate(p.DisplayParty().ToArray());
        UpdateHome();
        Box(22,16,374,73,"101c29ee");
        ImageAt("mark-camp-"+p.Camp,34,27,50,50);
        Text(Book.Camps[p.Camp],100,19,286,40,27,Gold);
        Text($"{valley.Figures.Count} RESIDENTS    /    {p.Units.Count} ALLIES",102,56,280,25,15,Dim);
        if(move>=0)return;
        Button("‹",435,534,55,51,()=>valley.ViewHome(-.16f,0),size:29);
        Button("›",495,534,55,51,()=>valley.ViewHome(.16f,0),size:29);
        Button("−",555,534,55,51,()=>valley.ViewHome(0,.21f),size:29);
        Button("+",615,534,55,51,()=>valley.ViewHome(0,-.21f),size:29);
        Button("Center",675,534,96,51,()=>valley.ViewHome(0,0,reset:true),size:17);
        overview=Button("Overview",776,534,125,51,ToggleOverview,size:17);
        works=Button("Camp works   •   "+p.BankedGold+" gold",930,528,325,58,Buildings,p.BankedGold>=p.IncomeCap,size:19);
    }
    void Buildings(){
        Reset("buildings");Header("Camp works",Home);
        p.Accrue(Minute);
        string[] titles=["Summoning circle","Chronicle treasury","Glyph storage","Training grounds","Arena spoils"];
        for(int i=0;i<5;i++){
            int n=i,tier=p.Buildings[i],y=110+84*i;
            Box(38,y,1204,75);
            ImageAt(LandmarkIcon(i),52,y+11,53,53);
            Text(titles[i],122,y+5,278,39,23,Gold);
            Text($"Rank {tier+1} of 4",123,y+42,222,25,16,Dim);
            Text(Profile.Benefit(i,tier),404,y+9,290,55,18);
            if(tier<3)Text("›   "+Profile.Benefit(i,tier+1),693,y+9,296,55,18,Green);
            Button(tier<3?$"Upgrade   {p.Cost(i):N0}g":"Max rank",985,y+10,240,55,()=>{
                Confirm(titles[n],$"Spend {p.Cost(n):N0} gold for {Profile.Benefit(n,tier+1)} in all camps?",()=>{
                    p.UpgradeBuilding(n,Minute);Buildings();EventSound("forge",-7);
                },Buildings);
            },false,tier<3&&p.Gold>=p.Cost(i),18);
        }
        string group=string.Join(", ",p.DisplayParty().Where(a=>a.Level<a.Stars*10).Take(3).Select(a=>a.Name));
        ImageAt("mark-gold",49,545,40,40);
        Text($"{p.BankedGold:N0} / {p.IncomeCap:N0} gold",101,542,312,46,22,Gold);
        ImageAt("mark-xp",434,545,40,40);
        Text($"{p.BankedExperience} / {p.TrainingCap} XP each",487,542,379,46,22,Aqua);
        Text(group==""?"All residents at cap. Training XP stays banked.":"Training   "+group,49,594,862,42,19);
        Text("Pin residents to put them first in line. All camps share the same stores.",49,645,900,37,17,Dim);
        Button("Collect all",930,559,290,78,()=>{p.Collect(Minute);Save();Buildings();EventSound("coin",-8);},true,p.BankedGold>0||group!=""&&p.BankedExperience>0);
    }
}
