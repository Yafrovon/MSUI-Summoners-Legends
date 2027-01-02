using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    Battle? fight;
    bool paused,suspended;
    float delay,contact;
    int focusId;
    ActionLog? pending;
    string lastMove="";
    void StartFight()
    {
        if(BeforeBattle())return;
        ResetPresentation();
        if(p.Repeat==null)p.SaveParty(trip,editTeam??p.Party(trip));
        fight=p.Begin(trip,p.Party(trip));Save();
        if(!Pilot&&fight.Fighters.All(f=>!f.Boss&&!f.MidBoss))EventSound("crest",-12);
        delay=.55f;focusId=0;lastMove="";pending=null;
        ShowWave();
    }
    void BeginBatch(bool low)
    {
        if(!p.Wins.Contains(trip.Key))return;
        if((trip.Instance||trip.Scenario)&&p.Bag.Count>=p.Storage){Toast("Bag full. Sell a glyph first.");return;}
        ResetPresentation();pending=null;delay=.55f;focusId=0;
        p.SaveParty(trip,editTeam??p.Party(trip));
        p.Repeat=new(trip,p.Party(trip),0,0,[],low);
        fight=null;
        Save();ReviewBatch();
    }
    void ReviewBatch()
    {
        if(p.Repeat==null){Home();return;}
        var b=p.Repeat;
        trip=b.Trip;
        if(b.Lost||b.Done>=20 || (b.Trip.Scenario||b.Trip.Instance)&&p.Bag.Count>=p.Storage){Summary();return;}
        fight??=p.Begin(b.Trip,b.Team);
        if(b.Low){
            Reset("low");Engine.MaxFps=15;
            Fill(0,0,1280,720,new("04070b"));
            Text("LOW POWER     /     "+trip.Title.ToUpperInvariant(),269,204,742,56,23,Dim,true);
            Text($"{b.Done}  /  20",343,270,594,102,65,Gold,true);
            Text($"{b.Gold:N0} gold     •     {b.Drops.Count} glyphs",340,394,600,48,23,Dim,true);
            Text($"{p.Storage-p.Bag.Count} slots free   /   Wave {fight.Wave} of {trip.Waves}",270,442,740,38,18,Dim,true);
            Text(string.Join("   •   ",b.Team.Select(id=>p.Unit(id).Name)),38,133,1204,44,19,Dim,true);
            Button("Wake",397,507,220,59,()=>{p.Repeat=b with{Low=false};Save();ReviewBatch();});
            Button("Stop",656,507,220,59,Summary);
            Button("Camp",506,586,270,54,Home);
        }else {Engine.MaxFps=OS.HasFeature("android")?60:120;ShowWave();}
    }
    void Summary()
    {
        Engine.MaxFps=OS.HasFeature("android")?60:120;
        var b=p.Repeat!;
        string reason=b.Done==20?"Complete":b.Lost?"Defeat":(b.Trip.Instance||b.Trip.Scenario)&&p.Bag.Count>=p.Storage?"Bag full":"Stopped";
        fight=null;pending=null;p.Repeat=null;Save();
        OpenSummary(b,reason);
    }
    void ShowWave(bool arriving=false,Valley.StudyBody? studyBody=null)
    {
        var b=fight!;
        bool walking=arriving&&valley.Vineyard;
        if(walking)
            valley.ClearActors(true);
        else{
            if(b.Wave==1)media.Warm(b.Models());
            if(arriving){
                // Keep the wave title and transition on the HUD while the room changes.
                RemoveChild(valley);valley.QueueFree();
            }else Reset("battle");
            Scene(b.Trip.Area,cave:b.Trip.Instance||b.Trip.Scenario&&b.Trip.Stage is 2 or 4);
        }
        foreach(bool enemy in new[]{false,true}){
            var units=b.Fighters.Where(x=>x.Enemy==enemy).ToArray();
            for(int i=0;i<units.Length;i++){
                var f=units[i];
                if(valley!.Figures.ContainsKey(f.Id))continue;
                float height=f.Boss&&b.Trip.Instance?b.Trip.Mode==Mode.Raid?6.12f:5.45f:f.MidBoss?3.95f:f.Boss?2.8f:1.86f;
                if(enemy)height*=f.Boss&&b.Trip.Instance?1.035f:1.13f;
                float yaw=.87f;
                bool final=b.Trip.Instance&&b.Wave==b.Trip.Waves;
                var position=Formation(enemy,units.Length,i,units[0].Boss||units[0].MidBoss,final);
                valley!.AddUnit(f.Id,f.Model,f.School,position,(enemy?.16f:3.0f)+yaw,height,f.Boss||f.MidBoss,study:studyBody);
                FootMark.Of(valley.Figures[f.Id]).Crown(f.Boss||f.MidBoss);
                if(!f.Alive)valley.Figures[f.Id].Visible=false;
            }
        }
        if(walking){BeginCrossing();return;}
        if(valley.Vineyard)valley.PlaceVineyard(b.Wave);
        if(arriving){valley.StartRun(false);return;}
        if(!Pilot&&pending==null&&!paused&&b.Wave==1&&b.Turns==0&&BeginEntrance())return;
        if(b.Wave>1)foreach(var dead in b.Fighters.Where(f=>!f.Enemy&&!f.Alive))valley.FallenPose(dead.Id);
        BattleUI();
    }
    // Both ranks run down and to the right in camera space. Stagger the
    // second row between the gaps in the first. The boss sits behind its line.
    static Vector3 Formation(bool enemy,int count,int i,bool boss,bool final){
        if(enemy){
            if(boss&&count<=3)return i switch{
                0=>new(3.85f,0,-8.1f),1=>new(-.38f,0,-7.69f),_=>new(6.89f,0,-5.02f)};
            (float lateral,float depth)[] ranks=count switch{
                2=>[(4.68f,5.31f),(.79f,7.24f)],
                3=>[(5.83f,5.36f),(2.48f,6.64f),(-1.12f,7.94f)],
                4=>[(5.94f,4.73f),(3.57f,7.14f),(1.03f,5.98f),(-1.64f,8.05f)],
                _=>[(6.86f,6.21f),(4.55f,4.29f),(2.66f,7.17f),(.42f,5.62f),(-1.92f,8.05f)]};
            var mark=ranks[i];
            return new(mark.lateral,0,-mark.depth);
        }
        (float x,float z)[] layout=count switch{
            1=>[(3.16f,2.87f)],
            2=>[(4.49f,2.13f),(1.35f,3.53f)],
            3=>[(5.08f,1.85f),(2.48f,2.83f),(-.13f,3.69f)],
            4=>[(4.87f,1.03f),(1.62f,2.07f),(3.22f,2.97f),(-.14f,3.76f)],
            _=>[(4.65f,1.29f),(1.43f,2.13f),(5.98f,2.73f),(2.93f,3.26f),(-.18f,3.73f)]};
        var (x,z)=layout[i];
        return new(-x,0,final?z-.45f:z);
    }
    // In the order of Aura: seven older buffs, seven from the support package, ten older debuffs, five new ones.
    static readonly int[] AuraIcons=[6673,871,2983,5171,527,1022,740, 20271,26573,17,8647,5176,7328,20230,
        99,7386,116,1978,703,122,853,5277,2139,78, 772,974,2812,6510,1463];
    // The light under a unit shows whose turn it is and what the chosen skill can reach. The foe that automatic play
    // goes for first keeps steady hooks, so it never looks like the unit in turn.
    void Ground(Fighter f,Fighter actor,bool valid)
    {
        bool priority=Automatic&&f.Id==focusId;
        FootMark.Of(valley.Figures[f.Id]).Show(f==actor,valid?f.Enemy?1:2:priority?1:0,priority);
    }
    void Plates(Battle b){
        var aim=selectedSlot>=0?b.Preview(selectedSlot):default;
        meters.Clear();
        foreach(var f in b.Fighters.Where(f=>f.Alive||aim.Targets?.Contains(f)==true)){
            int firstChild=ui.GetChildCount();
            var feet=valley.Camera.UnprojectPosition(valley.Places[f.Id]);
            bool boss=f.Boss||f.MidBoss;
            var head=valley.Camera.UnprojectPosition(valley.Places[f.Id]+Vector3.Up*(boss?4.5f:valley.HeadHeight[f.Id]));
            float x=boss?18:Math.Clamp(head.X-57,1,1164),y=boss?9:Math.Max(85,head.Y-39);
            bool valid=aim.Targets?.Contains(f)==true;
            bool chosen=f==b.Actor||f.Id==focusId;
            float w=boss?1244:114,h=boss?44:37;
            Box(x,y,w,h,"081322e8",valid?f.Enemy?"ff7556":"63ffc1":chosen?"ffe198":boss?"e1b35e":"84704b",5);
            float left=x+(boss?237:5),span=w-(boss?249:10),top=y+(boss?8:21);
            int edge=f.Enemy&&!b.Actor.Enemy?Book.Affinity(b.Actor.School,f.School):0;
            string prefix=boss?(f.MidBoss?"MID   ":""):(edge>0?"+ ":edge<0?"− ":"");
            Text(f.Alive?prefix+f.Name:"Fallen",x+3,y+1,boss?230:w-6,boss?40:19,boss?21:13,boss?Gold:Tint(f.School),true);
            Fill(left,top,span,boss?20:7,new("453536"));
            var trail=Put(new ColorRect{Color=new("ffdf8f"),MouseFilter=MouseFilterEnum.Ignore},left,top,span*f.Hp/f.Max,boss?20:7);
            var hp=Put(new ColorRect{Color=boss?new("d9962b"):f.Enemy?new("ef6750"):new("85d95d"),MouseFilter=MouseFilterEnum.Ignore},left,top,span*f.Hp/f.Max,boss?20:7);
            Fill(left,top+(boss?24:9),span*Math.Min(f.Bar/1000f,1),boss?5:3,new("52def0"));
            if(f.Shield>0)Fill(left,top,span*Math.Min(1,(float)f.Shield/f.Max),3,new("fff0ac"));
            var digits=boss?Text($"{f.Hp:N0}  /  {f.Max:N0}",left,top-2,span,23,16,Cream,true):null;
            int j=0;
            foreach(var (a,ticks) in f.Effects.OrderByDescending(k=>k.Key)){
                float u=boss?370+j%4*111:x+j%5*23,v=boss?59+j/4*32:y-24-j/5*23;
                Box(u,v,boss?109:23,boss?30:23,"0a1623ed",a>=Aura.Weak?"ff5734":"60dfb5",3);
                ImageAt("source-"+AuraIcons[(int)a],u+2,v+2,boss?26:19,boss?26:19);
                // Poison shows how many doses are burning in place of its turns.
                bool doses=a==Aura.Poison&&f.Doses.Count>1;
                Text(boss?$"{a} {(doses?"x"+f.Doses.Count:ticks)}":doses?"x"+f.Doses.Count:ticks.ToString(),u+(boss?31:doses?6:9),v+(boss?0:6),boss?77:doses?18:15,boss?30:17,boss?13:12,doses?Gold:Cream);
                j++;
            }
            Ground(f,b.Actor,valid);
            BindMeter(f,firstChild,hp,trail,digits,span,head,valid);
            if(valid)AimAt(f,b.Actor.Id,selectedSlot,feet,head,new(x,y,w,h));
            if(!f.Enemy||!Automatic)continue;
            void Target(float px,float py,float width,float height){
                var target=Put(new Button{Flat=true,FocusMode=FocusModeEnum.None},px,py,width,height);
                target.Pressed+=()=>{
                    if(!Automatic||!f.Alive)return;
                    focusId=f.Id;
                    // The battle has already moved on to the next turn while an action is still being shown.
                    var acting=pending==null?fight!.Actor:fight!.Fighters.Single(o=>o.Id==pending.Actor);
                    foreach(var other in fight.Fighters.Where(o=>o.Alive))Ground(other,acting,false);
                    if(pending==null)BattleUI();
                    else Toast("Priority   •   "+f.Name);
                };
            }
            Target(x,y,w,h);Target(feet.X-(boss?76:44),head.Y,boss?152:88,Math.Max(50,feet.Y-head.Y));
        }
    }
    void BattleUI()
    {
        var b=fight!;
        Reset("battle",true);
        bool major=b.Fighters.Any(f=>f.Alive&&(f.Boss||f.MidBoss));
        int top=major?58:12;
        Box(18,top,342,65);
        Text(b.Trip.Title+"   •   "+b.Wave+"/"+b.Trip.Waves,31,top,318,32,18,Gold);
        var line=Valley.HasRoute(b.Trip)?Valley.Landmark(b.Trip,b.Wave)+"   •   ":"";
        line+="Turn "+(b.Turns+1);
        if(b.Trip.Mode==Mode.Raid)line+="   •   Seals "+b.BrokenSeals+"/2";
        Text(line,31,top+29,318,30,15,Dim);
        if(b.Trip.MidEncounter(b.Wave))
            Text(b.Trip.Mode==Mode.Raid?"Each escort blocks 25% damage":"Each escort heals the mid-boss 10% per turn",21,top+67,420,28,16,Gold);
        else if(b.Trip.Mode==Mode.Dungeon&&b.Wave==4&&b.Trip.Floor>=4)
            Text(b.Trip.Challenge.Name+(b.Enraged?"   •   Enraged":""),21,top+67,420,28,16,Gold);
        else if(b.Trip.Mode==Mode.Raid&&b.Wave==5)
            Text(Battle.RaidPhases[b.Trip.Area-20].Split('•')[0]+(b.Enraged?"  •  Triggered":"  •  At half health"),21,top+67,340,28,16,Gold);
        if(b.Fatigue>0)Text($"Fatigue   /   Healing −{b.Fatigue*10}%   •   Damage +{b.Fatigue*10}%",375,top+67,515,28,17,Gold);
        Button(Pilot?"Menu":"Camp",1162,top,100,45,Back,size:17);
        Button? speedButton=null,cutsButton=null;
        speedButton=Button($"{p.Speed}x",1087,top,68,45,()=>{
            p.Speed=p.Speed%3+1;Save();speedButton!.Text=$"{p.Speed}x";
        },size:17);
        cutsButton=Button(p.Cinema?"Cuts on":"Cuts off",983,top,98,45,()=>{
            p.Cinema=!p.Cinema;Save();cutsButton!.Text=p.Cinema?"Cuts on":"Cuts off";
        },size:17);
        if(p.Repeat is {} repeat){
            Button("Stop",902,top,76,45,Summary,size:16);
            Button("Dim",821,top,76,45,()=>{p.Repeat=repeat with{Low=true};Save();ReviewBatch();},size:16);
            Text($"Repeat {repeat.Done}/20   •   {repeat.Drops.Count} drops",26,top+98,295,28,17,Dim);
        }
        Plates(b);
        if(!Pilot&&lastMove!=""&&!committing&&selectedSlot<0)Text(lastMove,16,540,330,38,20,Gold);
        Box(0,590,1280,130,"0c1724f5","bc9153",0);
        // The bar belongs to the unit whose turn it is. A review tour that forces a cast names its caster here.
        var actor=shownActor is {} forced&&b.Fighters.Contains(forced)?forced:b.Actor;
        Text(actor.Name,26,604,270,39,24,Tint(actor.School));
        Text(actor.Enemy?"Enemy turn":actor.Disabled?"Controlled":Automatic?"Automatic":committing?"Casting":selectedSlot>=0?"Choose a target":"Choose a skill",26,644,274,38,19,Dim);
        for(int i=0;i<actor.Slots;i++){
            int k=i;
            var (x,w)=SkillBox(actor,i);
            Button("",x,608,w,87,()=>SelectMove(actor,k),selectedSlot==k,actor.Can(i)&&!actor.Enemy&&!actor.Disabled&&!Automatic&&!committing);
            int turns=actor.Cool[i];
            bool passive=i==3&&actor.Fourth!.Kind!=Book.FourthKind.Active;
            bool blocked=turns>0||(!passive&&!actor.Can(i));
            Box(x+9,618,64,64,"0a1422",blocked?"546070":Tint(actor.School).ToHtml(false),5);
            if(i<3)Ability(actor,i,x+12,621,58);
            else if(media.Texture(actor.FourthIcon) is {} tile)
                Put(new TextureRect{Texture=tile,TextureFilter=CanvasItem.TextureFilterEnum.LinearWithMipmaps,Material=media.SchoolArt(actor.School),
                    ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,MouseFilter=MouseFilterEnum.Ignore},x+12,621,58,58);
            if(blocked)Fill(x+12,621,58,58,new("030711ae"));
            if(turns>0){
                var count=Text(turns.ToString(),x+12,621,58,58,36,Colors.White,true);
                count.AddThemeColorOverride("font_outline_color",Colors.Black);
                count.AddThemeConstantOverride("outline_size",5);
            }
            var title=Text(actor.Skill(i),x+80,617,w-88,40,w<200?15:17,blocked?Dim:Cream);
            if(w<200)title.AutowrapMode=TextServer.AutowrapMode.WordSmart;
            string state=passive?(actor.Fourth!.Kind==Book.FourthKind.Passive?"Always on":turns==0?"Ready":$"Rests {turns}"):
                turns>0?(turns==1?"1 turn left":$"{turns} turns left"):
                blocked?(actor.Has(Aura.Silence)?"Silenced":"Provoked"):actor.StatLabel(i);
            Text(state,x+80,656,w-91,25,15,passive?Green:Gold);
        }
        if(selectedSlot>=0){
            Button("Cancel",1094,609,162,84,()=>{selectedSlot=-1;BattleUI();});
            AimPrompt(b);
        }else{
            AutoButton();
            if(!Pilot&&!actor.Enemy&&!actor.Disabled&&!Automatic&&!committing&&trip==new Trip()&&!p.Wins.Contains(trip.Key)){
                string tip=actor.Kind switch{
                    4 when actor.Can(1)=>"Choose Howl, then tap an ally to boost everyone’s critical rate.",
                    6 when actor.Can(1)&&b.Fighters.Any(v=>!v.Enemy&&v.Alive&&v.Hp<v.Max)=>"Choose Mend, then tap an ally to heal the whole party.",
                    0 when actor.Can(2)&&b.Fighters.Any(v=>v.Enemy&&v.Alive&&v.Has(Aura.Break))=>"Defense broken! Use Worldsplitter and tap any enemy.",
                    0=>"Choose Sunder, then tap a foe to try to break its defense.",
                    _=>"Choose a skill first. Tap a marked target to cast."};
                Box(347,535,885,47,"091827ef","927447");Text(tip,358,536,862,44,19,Gold,true);
            }
        }
    }
    void Perform(int skill=-1,int target=0)
    {
        if(paused||suspended||fight==null||pending!=null||fight.Finished||fight.Cleared)return;
        var actor=fight.Actor;
        if(page=="battle"){
            selectedSlot=-1;committing=true;
            try{BattleUI();}finally{committing=false;}
        }
        var alive=fight.Fighters.Where(f=>f.Alive).ToArray();
        pending=skill>=0?fight.Confirm(actor.Id,skill,target):fight.Act(skill,actor.Enemy?0:focusId);
        bool cinematic=p.Cinema&&pending.Hits.Any(h=>h.Critical)&&pending.Skill>=(p.SignatureCutsOnly?2:1);
        if(Pilot&&p.Cinema&&pending.Skill==2&&pending.Name==actor.Skill(2))cinematic=true;
        var beat=Valley.Timing(actor,pending,cinematic);
        float length=beat.Length/p.Speed;
        // A short breath after each action keeps the turn order readable.
        delay=length+Valley.Pause/p.Speed;
        contact=beat.Contact/p.Speed;
        strikeSpeed=p.Speed;
        // Size the hold once, even in low power or if the player leaves the
        // repeat screen between cast and impact.
        foreach(var dead in alive.Where(f=>!f.Alive)){
            float follow=pending.Name=="Worldsplitter"&&pending.Hits.Count(h=>h.Amount>0&&h.Target==dead.Id)==2?.2f:0;
            delay=Math.Max(delay,contact+(1.92f+follow)/strikeSpeed);
        }
        if(page=="battle"){
            MarkSkill(actor,pending.Skill);
            valley.Strike(actor,pending,length,cinematic);
            DirectCast(actor,pending,cinematic);
        }
    }
    Fighter? shownActor;
    // Marks the skill the acting unit is using until the bar is drawn for the next turn. Only the border is
    // lit, so the icon and the name stay clear: see skill_halo.gdshader for the two lights that circle it.
    // Where a skill sits on the bar. A unit with a fourth slot has four narrower buttons in the same span.
    static (float X,float W) SkillBox(Fighter actor,int slot)=>actor.Slots==4?(300+slot*198,190):(300+slot*263,251);
    static Shader? haloShader;
    void MarkSkill(Fighter actor,int skill)
    {
        if(skill<0||skill>=actor.Slots)return;
        var (left,width)=SkillBox(actor,skill);
        var tint=Tint(actor.School);
        haloShader??=GD.Load<Shader>("res://shaders/skill_halo.gdshader");
        const float inset=16;
        var size=new Vector2(width+2*inset,87+2*inset);
        var material=new ShaderMaterial{Shader=haloShader};
        material.SetShaderParameter("size",size);
        material.SetShaderParameter("inset",inset);
        material.SetShaderParameter("tint",tint.Lerp(new Color(1,.86f,.45f),.35f));
        material.SetShaderParameter("intro",0f);
        var halo=Put(new ColorRect{MouseFilter=MouseFilterEnum.Ignore,Material=material},left-inset,608-inset,size.X,size.Y);
        halo.CreateTween().TweenMethod(Callable.From<float>(v=>material.SetShaderParameter("intro",v)),0f,1f,.3f)
            .SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
        // The game lets go of what it makes, on the main thread, when the bar is redrawn.
        halo.TreeExiting+=material.Dispose;
    }
    void FadePanels(float duration)
    {
        var tween=ui.CreateTween();
        tween.TweenProperty(ui,"modulate:a",.05f,duration*.2);
        tween.TweenInterval(duration*.58);
        tween.TweenProperty(ui,"modulate:a",1f,duration*.2);
    }
    void ShowHit()
    {
        if(page!="battle"||pending==null)return;
        valley.Discharge();
        lastMove=pending.Name;
        var caster=fight!.Fighters.Single(a=>a.Id==pending.Actor);
        // A passive that fired in this action: its owner shows its cast, and its slot lights if its bar is up.
        foreach(var hit in pending.Hits){
            if(fight.Fighters.FirstOrDefault(f=>f.Id==hit.Target) is not {Fourth:{} fourth} owner||hit.Message!=fourth.Name)continue;
            valley.Proc(owner,1f/strikeSpeed);
            if(owner.Fourth!.Kind!=Book.FourthKind.Active&&
                !ImpactSound(Valley.CastKey(owner,3),strikeSpeed,-6)&&Pilot&&owner.Kind==0)SoundAt("bastion");
            if(owner==caster&&owner.Fourth!.Kind!=Book.FourthKind.Active)MarkSkill(owner,3);
        }
        ResolveContact(caster,pending);
        float jolt=Jolt(pending,caster);
        valley.Shake(jolt,Tremor(jolt));
        ShowStates();
    }
    // Stun, freeze and sleep each cost a unit its turns and show the same way.
    static int Held(Fighter f)=>!f.Alive?0:f.Has(Aura.Stun)?1:f.Has(Aura.Freeze)?2:f.Has(Aura.Sleep)?3:0;
    void ShowStates()
    {
        if(fight==null||page!="battle")return;
        foreach(var f in fight.Fighters)valley.Mark(f.Id,Held(f));
    }
    // How hard a landed action shakes the view. A rebuilt cast declares its own
    // weight. Older casts go by slot. Either way a hit that takes a large share of
    // its target's health lands harder, as do critical hits and bosses. Heals and
    // misses stay still.
    float Jolt(ActionLog log,Fighter caster)
    {
        var blows=log.Hits.Where(h=>h.Amount>0).ToArray();
        if(blows.Length==0||fight==null)return 0;
        float force=Valley.Weight(caster,log.Skill)??(log.Skill==2?.2f:log.Skill==1?.11f:.06f);
        float share=blows.Max(h=>fight.Fighters.FirstOrDefault(f=>f.Id==h.Target) is {} t?(float)h.Amount/Math.Max(1,t.Max):0);
        force*=.8f+Math.Min(.6f,share*1.5f);
        if(blows.Any(h=>h.Critical))force*=1.3f;
        if(blows.Any(h=>fight.Fighters.FirstOrDefault(f=>f.Id==h.Target) is {Alive:false}))force*=1.15f;
        return caster.Boss||caster.MidBoss?force*1.25f:force;
    }
    // A heavier shake also lasts longer.
    static float Tremor(float force)=>.18f+force*1.5f;
    // Heavy hits hold the fight for a moment. Low power waits the same time so both modes keep one clock.
    float hitStop;
    const float StopScale=.1f;
    void Hold(ActionLog log)
    {
        if(!p.Shake||!log.Hits.Any(h=>h.Amount>0))return;
        bool critical=log.Hits.Any(h=>h.Critical);
        if(log.Skill<2&&!critical)return;
        float seconds=(critical?.07f:.045f)/strikeSpeed;
        if(page=="battle"){hitStop=seconds;Engine.TimeScale=StopScale;}
        else delay+=seconds*(1-StopScale);
    }
    void UpdateFight(float delta)
    {
        if(suspended||paused||fight==null||page!="battle"&&p.Repeat==null)return;
        if(UpdatePresentation(delta))return;
        if(pending!=null && contact>0 && (contact-=delta)<=0){Hold(pending);ShowHit();}
        if((delay-=delta)>0)return;
        if(pending!=null){
            pending=null;
            if(page=="battle"){
                foreach(var f in fight.Fighters){
                    valley.Figures[f.Id].Visible=f.Alive;
                    if(!f.Enemy&&!f.Alive)valley.FallenPose(f.Id);
                    if(f.Alive&&Held(f)==0)valley.Play(f.Id,"Stand");
                }
                ShowStates();
            }
        }
        if(fight.Finished){
            if(fight.Practice){
                string verdict=fight.Won?"Attackers won":"Defense held";
                fight=null;Arena();Toast(verdict+"    /    no rating change");return;
            }
            var batch=p.Repeat;
            if(batch==null&&!Pilot)RememberGoals();
            var result=p.Settle(fight);
            if(batch==null){scorecard=fight.Party.ToArray();lastTurns=fight.Turns;}
            fight=null;Save();
            if(batch==null){
                if(Pilot){Results();RewardReveal();}
                else AfterBoss(result);
                return;
            }
            if(!result.Win||p.Repeat!.Done==20||((batch.Trip.Scenario||batch.Trip.Instance)&&p.Bag.Count>=p.Storage)){Summary();return;}
            ResetPresentation();fight=p.Begin(batch.Trip,batch.Team);delay=.55f;focusId=0;
            if(page is "battle" or "low")ReviewBatch();
            return;
        }
        if(leaveAfterCast&&page=="battle"){
            leaveAfterCast=false;BattleUI();Back();return;
        }
        if(fight.Cleared){
            AdvanceFormation();
            return;
        }
        if(page=="battle" && renderedTurn!=fight.Turns){BattleUI();renderedTurn=fight.Turns;}
        if(fight.Actor.Enemy||fight.Actor.Disabled||Automatic)Perform();
    }
    int renderedTurn=-1,paceTurn=-1,paceEnd;
    Fighter[] scorecard=[];
    int lastTurns;
    void Breakdown(){
        Reset("breakdown",true);Fill(0,0,1280,720,new("04101be6"));
        Box(32,25,1216,664,"081a29f7");
        Text(trip.Title+"    /    "+lastTurns+" actions",62,33,954,48,26,Gold);
        if(p.Records.TryGetValue(trip.Key,out var record)&&record.Fastest>0)
            Text($"Best clear   {record.Fastest} actions     •     Best streak   {record.BestStreak}     •     Wins   {record.Victories} / {record.Runs}",64,78,940,28,17,Aqua);
        Button("Rewards",1044,40,176,57,Results,true);
        Text("ALLY",73,112,339,34,16,Dim);
        string[] labels=["ACTIONS","DAMAGE","HEALING","DEBUFFS","HP LOST","ABSORBED"];
        for(int i=0;i<labels.Length;i++)Text(labels[i],409+i*134,112,129,34,16,Dim,true);
        int row=0;
        foreach(var f in scorecard){
            int y=151+row*49;
            Fill(55,y,1172,46,row%2==0?new("152e42"):new("102539"));
            Ability(f,2,63,y+3,40);
            string squad=trip.Mode==Mode.Raid?(1+row/3)+"   ":"";
            Text(squad+f.Name,111,y,164,45,17,Tint(f.School));
            Text(f.Job,268,y,146,45,15,Cream);
            int[] stats=[f.Actions,f.Dealt,f.Recovered,f.Debuffs,f.Taken,f.Absorbed];
            for(int j=0;j<stats.Length;j++)
                Text(stats[j].ToString("N0"),409+j*134,y,129,45,19,j==2?Green:j==1?Gold:Cream,true);
            row++;
        }
        Text("Direct damage includes counters and excludes overkill. HP lost includes poison. Absorbed counts damage stopped by shields.\nHealing counts HP restored. Regeneration goes to the recipient. Debuffs count successful applications.",68,599,1145,72,16,Dim);
    }
    void Results()
    {
        Reset("results",true);var r=p.Last!;
        if(Pilot){ReviewResults(r);return;}
        ShowRewards(false);
    }
    int audited,formations;
    int journeyStep;
    void Tap(string screen,float x,float y)
    {
        if(page!=screen)throw new InvalidOperationException($"Step {journeyStep} expected {screen}, reached {page}");
        Vector2 at=new(x,y);
        foreach(bool down in new[]{true,false}){
            using var clickEvent=new InputEventMouseButton{
                Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=down,
                ButtonMask=down?MouseButtonMask.Left:0};
            GetViewport().PushInput(clickEvent,true);
        }
    }
    ulong previousTick;
    readonly List<double> intervals=[];
    long checks;
    void Tour()
    {
        if(tour=="title"){TitleTour();return;}
        if(tour=="chapters"){ChapterTour();return;}
        if(tour=="growth"){GrowthTour();return;}
        if(tour=="circle"){CircleTour();return;}
        if(tour=="opening"){OpeningTour();return;}
        if(tour=="menus"){MenuTour();return;}
        if(tour=="rewards"){RewardTour();return;}
        if(tour=="sound"){SoundTour();return;}
        if(tour=="combat"){CombatTour();return;}
        if(tour=="vineyard"){VineyardTour();return;}
        if(tour is "village" or "homes"){VillageTour();return;}
        if(tour=="library"){LibraryTour();return;}
        if(tour=="models"){ModelTour();return;}
        if(tour=="skins"){SkinTour();return;}
        if(tour=="portraits"){PortraitTour();return;}
        if(tour=="colors"){ArtTour();return;}
        if(tour=="adventure"){AdventureTour();return;}
        if(tour=="depths"){DepthTour();return;}
        if(tour=="frontier"){Frontier();return;}
        if(tour=="showcase"){TourWorkshop();return;}
        if(tour=="spellkits"){TourKits();return;}
        if(tour=="infusion"){
            paused=true;
            if(frames==1){
                trip=new Trip();fight=p.Begin(trip,p.Party(trip));ShowWave();
                var actor=fight.Fighters.First(f=>f.Kind==0&&!f.Enemy);
                // Compress the beat so contact stays at 0.43 s, between the two checks below.
                ActionLog sunder=new(actor.Id,0,"Sunder",[new(-1,135,"Critical",true)]);
                var beat=Valley.Timing(actor,sunder,true);
                valley.Strike(actor,sunder,beat.Length*.43f/beat.Contact,true);
            }
            if(frames is 10 or 17){
                if(valley.Infused!=(frames==10))throw new InvalidDataException("Infusion timing");
                using var shot=GetViewport().GetTexture().GetImage();
                if(shot.SavePng(Path.Combine(Arg("evidence"),$"sunder-{frames}.png"))!=Error.Ok)GetTree().Quit(2);
            }
            if(frames==36)Roster();
            if(frames==50)Prepare();
            if(frames is 48 or 64){
                using var shot=GetViewport().GetTexture().GetImage();
                if(shot.SavePng(Path.Combine(Arg("evidence"),$"traits-{frames}.png"))!=Error.Ok)GetTree().Quit(2);
            }
            if(frames==65){GD.Print("INFUSION PASS");GetTree().Quit();}
            return;
        }
        if(tour=="rooms"){
            paused=true;
            int step=(frames-1)/12;
            if(step==12){GD.Print("ROOMS PASS");GetTree().Quit();return;}
            if((frames-1)%12==0){
                p.Progress[0]=280;
                while(p.Units.Count<9)p.Recruit(p.Units.Count,School.Wind);
                trip=step<3?new Trip():step<7?new Trip(Mode.Dungeon,3):new Trip(Mode.Raid,20);
                fight=p.Begin(trip,p.Party(trip));
                while(fight.Wave<step-(step<3?0:step<7?3:7)+1){
                    foreach(var f in fight.Fighters.Where(x=>x.Enemy))f.Hp=0;
                    fight.NextWave();
                }
                ShowWave();
                if(step is 3 or 6){
                    var party=valley.Places.Where(pair=>pair.Key>0).Select(pair=>pair.Value).ToArray();
                    var foes=valley.Places.Where(pair=>pair.Key<0).Select(pair=>pair.Value).ToArray();
                    float gap=party.Min(a=>foes.Min(e=>a.DistanceTo(e)));
                    float Row(Vector3 feet)=>valley.Camera.UnprojectPosition(feet).Y/GetViewportRect().Size.Y;
                    float lane=party.Min(Row)-foes.Max(Row);
                    GD.Print($"KEEP SPACING wave={fight.Wave} nearest={gap:F2} lane={lane:P1}");
                    if(gap<(step==3?9.59f:9.42f)||lane<.17f)
                        throw new InvalidDataException("Shadowfang formation lost its open approach");
                }
                GD.Print($"{trip.Title} {fight.Wave} {valley.CheckSightLines()}");
            }
            if(frames%12==0){
                using var frame=GetViewport().GetTexture().GetImage();
                if(frame.SavePng(Path.Combine(Arg("evidence"),$"room-{step}.png"))!=Error.Ok)GetTree().Quit(2);
            }
            return;
        }
        if(tour is "performance" or "farm"){
            if(frames==1){
                p.Auto=true;p.Speed=2;trip=new();
                if(tour=="farm"){
                    p.Progress[0]=280;
                    p.Recruit(1,School.Fire);p.Recruit(2,School.Wind);
                    foreach(var ally in p.Units){
                        ally.Level=60;ally.Stars=6;ally.Awakened=true;
                        for(int s=1;s<=6;s++){
                            var g=Glyph.Drop(new(Mode.Campaign,30,s,2),p.NextId++,(ulong)(100*ally.Id+s));
                            p.Bag.Add(g);p.Equip(g.Id,ally.Id);int budget=50000;g.Enhance(12,ref budget);
                        }
                    }
                    trip=new Trip(Mode.Dungeon,1,1,2);
                    p.Wins.Add((trip with{Tier=1}).Key);
                }
                StartFight();
            }
            if(frames>2){
                ulong tick=Time.GetTicksUsec();
                if(previousTick>0)intervals.Add((tick-previousTick)/1000.0);
                previousTick=tick;
            }
            if(page=="results"){
                GD.Print($"Measured run {p.Battles} {p.Last!.Win} {Time.GetTicksMsec()}ms");
                if(!p.Last.Win){GetTree().Quit(1);return;}
                if(p.Battles==3){
                    intervals.Sort();
                    double P(double q)=>intervals[(int)((intervals.Count-1)*q)];
                    GD.Print($"PERF PASS n={intervals.Count} p50={P(.5):F2} p95={P(.95):F2} p99={P(.99):F2} above33={intervals.Count(d=>d>33)} above50={intervals.Count(d=>d>50)} max={intervals.Last():F2} ms");
                    GetTree().Quit();return;
                }
                StartFight();
            }
            return;
        }
        if(tour=="sculpt"){SculptTour();return;}
        if(tour=="pace"){
            // One automatic opening fight at the requested speed. Reports the
            // presented seconds per action for the timing record.
            if(frames==1){
                p.Auto=true;p.Speed=Math.Clamp(int.Parse(Arg("speed","1")),1,3);p.Cinema=Arg("cuts")=="on";
                trip=new();StartFight();
            }
            if(fight!=null&&pending!=null&&paceTurn!=fight.Turns){
                paceTurn=fight.Turns;
                var beat=Valley.Timing(fight.Fighters.Single(f=>f.Id==pending.Actor),pending,false);
                GD.Print($"PACE {frames,5} {pending.Name,-14} skill={pending.Skill} runs={beat.Runs} length={beat.Length/p.Speed:F2} contact={beat.Contact/p.Speed:F2}");
            }
            if(page=="results"){
                if(paceEnd==0){
                    GD.Print($"PACE PASS speed={p.Speed} actions={lastTurns} frames={frames} win={p.Last!.Win}");
                    // Let the result cue finish before closing the movie.
                    paceEnd=frames+(string.IsNullOrEmpty(Engine.GetWriteMoviePath())?0:60);
                }
                if(frames>=paceEnd)CloseGame();
            }
            return;
        }
        if(tour=="batch"){
            if(frames==1){trip=new();p.Speed=3;p.Wins.Add(trip.Key);BeginBatch(true);}
            if(frames==15){Home();p.Summon(ScrollKind.Arcane);}
            if(frames==28)ReviewBatch();
            if(page=="summary"){
                bool valid=p.Batches==1&&p.Battles==20&&p.Bag.Count==29;
                GD.Print($"BATCH {valid} wins={p.Battles} drops={p.Bag.Count-9}");
                GetTree().Quit(valid?0:1);
            }
            return;
        }
        if(tour=="spells"){
            paused=true;
            int tick=(frames-1)%60,number=(frames-1)/60;
            if(number==5){GD.Print("SPELL PASS");GetTree().Quit();return;}
            if(tick==0){
                int[] actors=[0,1,1,10,13];
                p.Progress[0]=280;var a=p.Recruit(actors[number],(School)number);
                a.Awakened=true;
                trip=new Trip(Mode.Campaign,new[]{0,1,3,5,2}[number],7);
                fight=p.Begin(trip,[a.Id,1,3]);ShowWave();
                var actor=fight.Fighters[0];
                var hit=Valley.Support(actor,2)?new Hit(actor.Id,-155,"Cleanse"):new Hit(-1,155,"Critical",true);
                valley.Strike(actor,new(actor.Id,2,actor.Skill(2),[hit]),1.38f,true);
                FadePanels(1.38f);
            }
            if(tick is 13 or 28){
                using var shot=GetViewport().GetTexture().GetImage();
                string folder=Path.GetFullPath(Arg("evidence",Path.Combine(media.Root,"..","review","kept")));
                Directory.CreateDirectory(folder);
                if(shot.SavePng(Path.Combine(folder,$"spell-{number}-{(tick==13?13:24)}.png"))!=Error.Ok){
                    GetTree().Quit(2);return;
                }
            }
            return;
        }
        if(tour=="clearance"){
            // Exercise each formation through a render frame before releasing
            // its meshes. Building a whole dungeon in one tick skips the GPU
            // lifetime of every room except the last one.
            if(frames%2!=0)return;
            int encounters=Book.Regions.Length*7;
            Trip[] extras=[new(Mode.World),..Enumerable.Range(0,20).Select(i=>new Trip(Mode.Arena,i)),
                ..Enumerable.Range(0,5).Select(i=>new Trip(Mode.Sanctuary,i)),
                ..Enumerable.Range(0,60).Select(i=>new Trip(Mode.Tower,i))];
            int camps=Book.Camps.Length*5;
            if(audited>=encounters+Book.Instances.Length+camps+extras.Length){
                GD.Print($"CLEARANCE PASS {audited} scenes, {formations} formations, {checks} camera and obstacle pairs, {media.TextureLoads} local texture loads");
                CloseGame();return;
            }
            p.Progress=[280,280,280];p.Tower=60;
            while(p.Units.Count<9)p.Recruit(p.Units.Count,School.Fire);
            if(audited<camps){
                p.Camp=audited/5;
                p.Decorations[p.Camp]=audited%4;
                p.Layouts[p.Camp]=Enumerable.Range(0,5).Select(i=>new Placement(i,(i+audited)%5)).ToList();
                Home();
            }else{
                int n=audited-camps;
                int instance=n-encounters;
                trip=instance<0?new Trip(Mode.Campaign,n/7,n%7+1,2):
                    instance<Book.Instances.Length?new Trip(Book.Instances[instance].Mode,instance):
                    extras[instance-Book.Instances.Length];
                if(fight==null)fight=p.Begin(trip,p.Party(trip));
                else{
                    foreach(var f in fight.Fighters.Where(a=>a.Enemy))f.Hp=0;
                    fight.NextWave();
                }
                ShowWave();
                paused=true;
            }
            checks+=valley.CheckSightLines();formations++;
            if(fight!=null&&fight.Wave<trip.Waves)return;
            fight=null;audited++;
            GD.Print($"CHECK {audited}  {trip.Title}  {Time.GetTicksMsec()}ms");
            return;
        }
        if(frames>4000)throw new TimeoutException($"Journey stalled on {page}");
        if(frames%5!=0)return;
        switch(journeyStep){
            case 0:var pt=homeLabels[0].button.Position;Tap("home",pt.X+60,pt.Y+24);break;
            case 1:Tap("summon",842,538);break;
            case 2:Tap("ritual",1168,49);Tap("ritual",307,660);break;
            case 3:Tap("roster",80,53);break;
            case 4:Tap("home",1030,655);break;
            case 5:Tap("map",97,123);break;
            case 6:Tap("atlas",377,657);break;
            case 7:Tap("map",489,311);break;
            case 8:Tap("party",1002,481);break;
            case 9:
                if(page=="battle"&&fight is {} b){
                    // The tap goes where the suggested skill's button is, which depends on how many slots the unit has.
                    if(CanAim&&delay<=0){
                        if(selectedSlot<0){
                            var (left,width)=SkillBox(b.Actor,b.Suggest());
                            Tap("battle",left+width*.4f,646);
                        }else{
                            var target=b.Preview(selectedSlot).Targets.MinBy(f=>f.Hp)!;
                            var bar=meters[target.Id].Parts[0].Node;
                            var point=bar.Position+bar.Size/2;Tap("battle",point.X,point.Y);
                        }
                    }
                    return;
                }
                if(revealing){Tap("results",503,548);return;}
                Tap("results",918,228);break;
            case 10:Tap("drop",850,621);break;
            case 11:Tap("results",80,667);break;
            case 12:Tap("home",150,550);break;
            case 13:Tap("chronicle",1080,239);break;
            case 14:
                p=Profiles.Decode(Profiles.Encode(p));
                bool ok=p.Summons==1&&p.Last!.Win&&p.Worn(unit).Single().Id==p.Last.GlyphId&&p.Claimed.Contains(1)&&!p.Claim(1);
                GD.Print($"QA JOURNEY complete {ok}   gold={p.Gold}  drops={p.Bag.Count}");
                GetTree().Quit(ok?0:1);
                break;
        }
        journeyStep++;
    }
}
