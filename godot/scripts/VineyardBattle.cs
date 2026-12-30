using Godot;
using War;

namespace ScrollsAndSlots;

public partial class WarGame
{
    // The review runs in memory. The default launch, repeats and saves never opt in.
    string previewMode="";
    bool Pilot=>previewMode!="";
    int selectedSlot=-1;
    bool committing,leaveAfterCast;
    float crossing,intro,travelTime;
    readonly Dictionary<int,Meter> meters=[];
    sealed record Meter(ColorRect Hp,ColorRect Trail,Label? Digits,float Width,int Before,
        Vector2 Anchor,(Control Node,Vector2 Origin)[] Parts);

    void StartPreview()
    {
        bool boss=previewMode=="boss";
        var preferences=(p.Speed,p.Cinema,p.Sound);
        p=Profile.Start(173);
        (p.Speed,p.Cinema,p.Sound)=preferences;
        OutdoorSound(true);
        if(boss){
            p.Progress[0]=6;
            foreach(var ally in p.Units)ally.Level=7;
        }
        if(previewMode=="ward"){
            p.Units[1].School=School.Light;
            // A guard, a reviver and a fallen ally for the targeting study.
            var guard=p.Units[0];
            guard.Kind=Array.FindIndex(Book.Families,f=>f.Name=="Ancient Protector");
            guard.School=School.Dark;
        }
        trip=new Trip(Stage:boss?7:1);
        editTeam=previewMode=="solo"?[1]:[1,2,3];
        paused=false;crossing=intro=0;
        StartFight();
        WarmPreview();
        if(previewMode=="ward"){
            fight!.Fighters[0].Hp=0;valley.FallenPose(1);BattleUI();
        }
        delay=0;
        if(boss&&p.Cinema){
            Reset("battle",true);
            intro=2.15f;
            valley.Introduce(-1,intro);
            TitleBeat("ELWYNN FOREST",trip.Title,intro);
            if(!EventSound("boss",-5))SoundAt("entrance");
        }
    }

    void WarmPreview()
    {
        // First use builds these procedural masks pixel by pixel. Cache them
        // during encounter setup, before the first selectable frame.
        foreach(var surface in Enum.GetValues<Surface>())Surfaces.Texture(surface);
        void Art(Fighter f){
            for(int slot=0;slot<3;slot++)media.AbilityArt(f.Icon(slot));
            if(f.Slots>3)media.AbilityArt(f.FourthIcon);
            media.SchoolArt(f.School);
        }
        foreach(var f in fight!.Fighters)Art(f);
        if(trip.Boss)return;
        var bandit=fight.Fighters.First(f=>f.Enemy);
        foreach(var school in new[]{School.Light,School.Dark}){
            Art(new Fighter{Kind=bandit.Kind,School=school});
            // The player-provided textures are recoloured on first use.
            var copy=media.Model(bandit.Model.ToString(),school);
            copy.Free();
        }
    }

    bool Automatic=>p.Auto||p.Repeat!=null;
    bool CanAim=>page=="battle"&&!paused&&!suspended&&!Automatic&&pending==null&&crossing<=0&&intro<=0
        &&fight is {Finished:false,Cleared:false,Actor:{Enemy:false,Disabled:false}};

    Button? autoButton;
    void AutoButton()
    {
        autoButton=Button(Automatic?"Auto on":"Auto",1094,609,162,84,()=>{
            focusId=0;p.Auto=!p.Auto;Save();
            // Preserve the pre-impact meters even though Act has already
            // advanced the simulation to the next fighter.
            if(pending==null)BattleUI();
            else autoButton!.Text=p.Auto?"Auto on":"Auto";
        },Automatic,p.Repeat==null);
    }

    void SelectMove(Fighter actor,int slot)
    {
        if(!CanAim||actor!=fight!.Actor||fight.Preview(slot).Targets.Length==0)return;
        selectedSlot=slot;
        BattleUI();
    }

    void AimPrompt(Battle b)
    {
        var (scope,targets)=b.Preview(selectedSlot);
        bool hostile=scope is Aim.Enemy or Aim.Enemies;
        string hint=scope switch{
            Aim.Enemy when targets.Length==1&&b.Fighters.Count(f=>f.Enemy&&f.Alive)>1=>"Forced target",
            Aim.Enemy=>"Tap one enemy",
            Aim.Enemies=>"Tap any enemy  •  All foes",
            Aim.Ally=>"Tap one ally",
            Aim.Fallen=>"Tap a fallen ally  •  Revive all",
            Aim.Self=>"Tap the caster",
            _=>"Tap any ally  •  Whole party"
        };
        var a=b.Actor;
        string description=selectedSlot==1&&a.Second==Technique.Aegis?"Shield your ally and take half their damage":
            selectedSlot==2&&a.Signature==Technique.SoulWard?"Heal and ward an ally • rise at 30% HP":a.Describe(selectedSlot);
        const int x=795;
        Box(x,473,461,99,"081422f5",hostile?"e88657":"72d6ac");
        Text(hint,x+18,481,428,33,21,hostile?new("ffaf89"):Green);
        Text(description,x+18,511,426,51,17,Cream).AutowrapMode=TextServer.AutowrapMode.WordSmart;
        MarkSkill(a,selectedSlot);
    }

    void AimAt(Fighter f,int actor,int slot,Vector2 feet,Vector2 head,Rect2 bar)
    {
        bool boss=f.Boss||f.MidBoss;
        float x=feet.X, y=boss?Math.Max(100,head.Y-8):bar.Position.Y-9;
        int rows=(f.Effects.Count+4)/5;
        if(!boss)y-=rows*23;
        if(y<46){x=bar.End.X+21;y=bar.End.Y-4;}
        var arrow=Put(new Control{MouseFilter=MouseFilterEnum.Ignore},x,y,0,0);
        Color light=new(f.Enemy?"ff8453":"8effc9"),dark=new(f.Enemy?"e12122":"0ec384");
        arrow.Draw+=()=>{
            Vector2[] points=[new(-22,-33),new(0,-25),new(22,-33),new(0,0),new(-22,-33)];
            arrow.DrawPolyline(points,new("061321"),7,true);
            arrow.DrawColoredPolygon([points[0],points[1],points[3]],light);
            arrow.DrawColoredPolygon([points[2],points[1],points[3]],dark);
            arrow.DrawPolyline(points,new("fff3cb"),1.6f,true);
            arrow.DrawPolyline([new(-12,-41),new(0,-37),new(12,-41)],light,3,true);
        };
        var floatArrow=arrow.CreateTween().SetLoops().SetTrans(Tween.TransitionType.Sine);
        floatArrow.TweenProperty(arrow,"position:y",y+6,.42);
        floatArrow.TweenProperty(arrow,"position:y",y,.42);
        void Pad(Rect2 r){
            var button=Put(new Button{Flat=true,FocusMode=FocusModeEnum.None,MouseDefaultCursorShape=CursorShape.PointingHand},
                r.Position.X,r.Position.Y,r.Size.X,r.Size.Y);
            foreach(string state in new[]{"hover","pressed","normal"})button.AddThemeStyleboxOverride(state,new StyleBoxEmpty());
            button.Pressed+=()=>{
                if(CanAim&&selectedSlot==slot&&fight!.Actor.Id==actor&&fight.Preview(slot).Targets.Contains(f))
                    Perform(slot,f.Id);
            };
        }
        Pad(bar);
        Pad(new(x-32,y-51,64,64));
        float width=boss?144:112;
        Pad(new(feet.X-width/2,Math.Min(head.Y,feet.Y-68),width,Math.Max(68,feet.Y-head.Y)+14));
    }

    void BindMeter(Fighter f,int first,ColorRect hp,ColorRect trail,Label? digits,float span,Vector2 head,bool valid)
    {
        var parts=Enumerable.Range(first,ui.GetChildCount()-first).Select(i=>ui.GetChild<Control>(i)).ToArray();
        if(selectedSlot>=0&&!valid)
            foreach(var node in parts)node.Modulate=new(1,1,1,.55f);
        meters[f.Id]=new(hp,trail,digits,span,f.Hp,head,parts.Select(n=>(n,n.Position)).ToArray());
    }

    void DirectCast(Fighter actor,ActionLog move,bool cinematic)
    {
        var key=Pilot?VoiceKey(actor,move):null;
        if(tour=="vineyard"&&move.Name is not ("Poison" or "Controlled")&&
            (!score.ContainsKey(key+".rise")||!score.ContainsKey(key+".hit")))
            throw new InvalidDataException("Missing audio for "+move.Name);
        if(!CastSound(actor,move,strikeSpeed,false,cinematic,contact)&&key!=null)
            SpellSound(key+".rise",strikeSpeed,cinematic&&move.Skill==2,contact);
        if(cinematic)valley.TrackSignature(actor,move.Name);
        foreach(var (id,m) in meters)
            if((cinematic||id==actor.Id)&&m.Digits==null)
                foreach(var part in m.Parts)part.Node.Modulate=new(1,1,1,0);
        if(cinematic){
            foreach(var c in ui.GetChildren().OfType<Control>().Where(c=>c.Position.Y>=584&&c!=autoButton))
                c.CreateTween().TweenProperty(c,"modulate:a",0,.16/strikeSpeed);
            Box(437,640,406,58,"071423e2","c19b5b");
            Text(move.Name,439,638,402,60,28,Gold,true);
        }
        if(tour is "vineyard" or "combat")GD.Print($"CAST {frames} {actor.Name} {move.Name} {key} contact={contact:F2}");
    }

    void ResolveContact(Fighter actor,ActionLog move)
    {
        var key=Pilot?VoiceKey(actor,move):null;
        if(!CastSound(actor,move,strikeSpeed,true)){
            if(key!=null)SpellSound(key+".hit",strikeSpeed);
            else if(move.Hits.Count>0)Cue(move.Hits.Any(h=>h.Amount<0)?5:(int)actor.School,move.Skill>=2);
        }
        bool lethal=false;
        float fallDelay=0;
        foreach(var f in fight!.Fighters){
            if(!meters.TryGetValue(f.Id,out var m)){
                if(f.Alive){
                    valley.Figures[f.Id].Visible=true;
                    valley.Figures[f.Id].GetChild<Node3D>(1).Visible=true;
                    var body=valley.Figures[f.Id].GetChild<Node3D>(0);
                    body.Rotation=new(0,body.Rotation.Y,0);
                    valley.Play(f.Id,"Stand");
                    var heal=valley.Camera.UnprojectPosition(valley.Places[f.Id]+Vector3.Up*1.55f);
                    var raised=Text($"+{f.Hp:N0}",heal.X-90,heal.Y-38,180,50,30,Green,true);
                    raised.AddThemeConstantOverride("outline_size",5);
                    raised.AddThemeColorOverride("font_outline_color",new("0b101c"));
                    raised.CreateTween().TweenProperty(raised,"position:y",heal.Y-78,.44/strikeSpeed);
                }
                continue;
            }
            var hits=move.Hits.Where(h=>h.Target==f.Id).ToArray();
            int loss=m.Before-f.Hp;
            if(hits.Length==0&&loss==0)continue;
            foreach(var part in m.Parts)part.Node.Modulate=Colors.White;
            float next=m.Width*f.Hp/f.Max;
            var blows=hits.Where(h=>h.Amount>0).ToArray();
            bool rupture=move.Name=="Worldsplitter"&&blows.Length==2&&loss>blows[0].Amount;
            float follow=rupture?.2f/strikeSpeed:0;
            var drain=m.Hp.CreateTween().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
            int middle=rupture?m.Before-blows[0].Amount:m.Before;
            if(rupture)drain.TweenProperty(m.Hp,"size:x",m.Width*middle/f.Max,follow);
            drain.TweenProperty(m.Hp,"size:x",next,.18/strikeSpeed);
            if(loss>0)m.Trail.CreateTween().TweenProperty(m.Trail,"size:x",next,.34/strikeSpeed).SetDelay(.14/strikeSpeed+follow);
            if(m.Digits!=null){
                var count=m.Digits.CreateTween();
                var change=Callable.From<float>(v=>m.Digits.Text=$"{v:N0}  /  {f.Max:N0}");
                if(rupture)count.TweenMethod(change,(float)m.Before,(float)middle,follow);
                count.TweenMethod(change,(float)middle,(float)f.Hp,.18/strikeSpeed);
            }
            string result=string.Join("  ",hits.Select(h=>h.Message).Where(s=>s!=""&&s!="Hit"&&s!="Heal"&&s!=move.Name).Distinct().Take(2));
            void Readout(int amount,string message,bool crit,int offset){
                var pt=valley.Camera.UnprojectPosition(valley.Figures[f.Id].Position+Vector3.Up*.95f);
                float x=Math.Clamp(pt.X+offset,112,1168);
                string number=amount==0?"":(amount<0?"+":"")+Math.Abs(amount).ToString("N0");
                var ink=amount<0?Green:crit?Gold:amount==0?Cream:f.Enemy?Cream:new Color("ff9375");
                var big=Text(number,x-108,pt.Y-28,216,54,crit?39:31,ink,true);
                var small=Text(message,x-112,pt.Y+13,224,30,17,ink,true);
                foreach(var label in new[]{big,small}){
                    label.AddThemeConstantOverride("outline_size",5);label.AddThemeColorOverride("font_outline_color",new("0b101c"));
                    var t=label.CreateTween().SetParallel();
                    t.TweenProperty(label,"position:y",label.Position.Y-43,.48/strikeSpeed).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
                    t.TweenProperty(label,"modulate:a",0,.22/strikeSpeed).SetDelay(.51/strikeSpeed);
                }
            }
            if(rupture){
                Readout(blows[0].Amount,blows[0].Message,blows[0].Critical,-46);
                ui.CreateTween().TweenCallback(Callable.From(()=>Readout(middle-f.Hp,blows[1].Message,blows[1].Critical,46))).SetDelay(follow);
            }else if(loss!=0||hits.Length>0)Readout(loss,result!=""?result:loss==0?hits[0].Message:"",hits.Any(h=>h.Critical),0);
            if(!f.Alive){
                lethal=true;
                if(rupture){
                    valley.Play(f.Id,"CombatWound",strikeSpeed,.04f);
                    ui.CreateTween().TweenCallback(Callable.From(()=>valley.Fall(f.Id,strikeSpeed))).SetDelay(follow);
                    fallDelay=follow;
                }else valley.Fall(f.Id,strikeSpeed);
                foreach(var part in m.Parts)part.Node.CreateTween().TweenProperty(part.Node,"modulate:a",0,.22/strikeSpeed).SetDelay(.58/strikeSpeed+follow);
            }else if(loss>0)valley.Play(f.Id,"CombatWound",strikeSpeed,.04f);
        }
        if(lethal){
            delay=Math.Max(delay,1.92f/strikeSpeed+fallDelay);
            bool last=fight.Finished&&fight.Won&&!fight.Practice&&p.Repeat==null;
            int speed=strikeSpeed;
            ui.CreateTween().TweenCallback(Callable.From(()=>{
                if(last&&EventSound($"finish{speed}",-3))return;
                if(!EventSound("fall",-6))SoundAt("fall");
            })).SetDelay(.86/strikeSpeed+fallDelay);
        }
        if(tour is "vineyard" or "combat")GD.Print($"HIT {frames} lethal={lethal}");
    }

    void TitleBeat(string over,string main,float seconds)
    {
        bool boss=intro>0;
        int x=boss?390:32,y=boss?562:29,width=boss?500:440;
        Box(x,y,width,92,"071320e0","c79c59");
        Text(over,x,y+7,width,28,16,Gold,true);
        Text(main,x,y+31,width,55,main.Length>25?22:main.Length>19?26:32,Cream,true);
        ui.Modulate=new(1,1,1,0);
        var t=ui.CreateTween();
        t.TweenProperty(ui,"modulate:a",1,seconds*.2);
        t.TweenInterval(seconds*.57);
        t.TweenProperty(ui,"modulate:a",0,seconds*.22);
    }

    ColorRect? threshold;
    int destination;
    void ResetPresentation()
    {
        selectedSlot=-1;renderedTurn=-1;leaveAfterCast=false;
        crossing=intro=0;destination=0;threshold=null;meters.Clear();
    }
    float EntranceTime=>p.Cinema?2.15f/MathF.Sqrt(p.Speed):0;
    bool BeginEntrance()
    {
        var boss=fight!.Fighters.FirstOrDefault(f=>f.Enemy&&(f.Boss||f.MidBoss)&&f.Alive);
        if(boss==null)return false;
        EventSound("boss",-6);
        if(!p.Cinema)return false;
        Reset("battle",true);
        intro=EntranceTime;delay=0;
        valley.Introduce(boss.Id,intro);
        TitleBeat(boss.MidBoss?"MID-BOSS":trip.Title.ToUpperInvariant(),boss.Name,intro);
        return true;
    }
    float CrossingTime=>2.54f/MathF.Sqrt(p.Speed);
    void AdvanceFormation()
    {
        var b=fight!;
        focusId=0;renderedTurn=-1;lastMove="";
        if(page!="battle"){
            b.NextWave();delay=CrossingTime;
            if(b.Fighters.Any(f=>f.Enemy&&(f.Boss||f.MidBoss)))delay+=EntranceTime;
            if(page=="low")ReviewBatch();
        }else if(valley.Vineyard){
            b.NextWave();
            ShowWave(true);
        }else BeginCrossing();
    }
    void BeginCrossing()
    {
        Reset("battle",true);
        var b=fight!;
        crossing=travelTime=CrossingTime;
        delay=0;
        destination=valley.Vineyard?b.Wave:b.Wave+1;
        foreach(var dead in b.Fighters.Where(f=>!f.Alive&&!f.Enemy))valley.Figures[dead.Id].Visible=false;
        valley.StartRun(valley.Vineyard);
        threshold=valley.Vineyard?null:Put(new ColorRect{Color=Colors.Transparent},0,0,1280,720);
        var title=Valley.HasRoute(trip)?Valley.Landmark(trip,destination):trip.Title;
        string squad=trip.Mode==Mode.Raid?$"    •    SQUAD  {trip.Squad(destination)+1}":"";
        TitleBeat($"WAVE  {destination}  /  {trip.Waves}"+squad,title,travelTime);
        if(!EventSound("step",Pilot?-6:-10)&&Pilot)SoundAt("steps",travelTime);
        if(tour is "vineyard" or "combat")GD.Print($"RUN {frames} wave={destination}");
    }

    bool UpdatePresentation(float dt)
    {
        if(intro>0){
            intro-=dt;
            if(intro<=0){BattleUI();ShowStates();}
            return true;
        }
        if(crossing>0){
            crossing=Math.Max(0,crossing-dt);
            float progress=1-crossing/travelTime;
            var b=fight!;
            if(threshold!=null){
                // Separate room meshes share no corridor. Change rooms once
                // under a brief dip in light, preserving the party's stride.
                float shade=1-Mathf.SmoothStep(0,.135f,Math.Abs(.5f-progress));
                threshold.Color=new Color(.025f,.044f,.075f,shade);
                if(progress>=.5f&&b.Wave<destination){
                    b.NextWave();
                    ShowWave(true);
                }
            }
            valley.FollowRun(b.Wave,progress,travelTime,p.Cinema,threshold!=null&&b.Wave==destination);
            if(crossing==0){
                threshold=null;
                foreach(var dead in b.Fighters.Where(f=>!f.Alive))valley.FallenPose(dead.Id);
                if(!BeginEntrance()){BattleUI();ShowStates();}
            }
            return true;
        }
        if(page=="battle"&&pending!=null){
            foreach(var (id,meter) in meters){
                if(meter.Digits!=null)continue;
                var anchor=valley.Camera.UnprojectPosition(valley.Figures[id].Position+Vector3.Up*valley.HeadHeight[id]);
                var offset=anchor-meter.Anchor;
                offset.Y=Math.Max(offset.Y,51-meter.Parts[0].Origin.Y);
                foreach(var (node,origin) in meter.Parts)node.Position=origin+offset;
            }
        }
        return false;
    }
}
