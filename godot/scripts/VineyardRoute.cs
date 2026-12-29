using Godot;
using War;

namespace ScrollsAndSlots;

public partial class Valley
{
    public bool Vineyard;
    const float Leg=16;
    Node3D road=null!;
    readonly Dictionary<int,float> runFacing=[];
    float tracking,trackLength;
    bool overhead;
    Vector3 trackFrom,trackTo;

    void BuildVineyard(Godot.Environment env,MeshInstance3D floor)
    {
        road=new Node3D();AddChild(road);
        floor.Reparent(road);
        floor.Position=Vector3.Forward*14;
        if(floor.MaterialOverride is ShaderMaterial land)land.SetShaderParameter("vineyard",true);
        env.FogDensity=.0048f;env.FogLightColor=new("9db2bb");
        env.AmbientLightColor=new("bed8ff");env.AmbientLightEnergy=.54f;
        var sun=GetChildren().OfType<DirectionalLight3D>().Single();
        sun.LightEnergy=.73f;sun.RotationDegrees=new(-42,48,0);sun.LightColor=new("ffe5be");
        // Keep the inner edge of each transformed mesh outside the running lane,
        // even for offset pivots, overhanging roofs and tree crowns.
        void Dress(string key,float x,float depth,float height,float angle=0){
            var n=media.Model(key);road.AddChild(n);
            n.Rotation=new(0,angle,0);
            n.Scale=Vector3.One*(height/Math.Max(.1f,Bounds(n).Size.Y));
            var box=Bounds(n);
            var edge=x<0?box.End.X:x>0?box.Position.X:box.GetCenter().X;
            n.Position+=new Vector3(x-edge,-box.Position.Y,-depth-(x==0?box.End.Z:box.GetCenter().Z));
            var actual=Bounds(n);
            if(actual.End.Z> -43&&actual.Position.X<7.35f&&actual.End.X> -7.35f)
                throw new InvalidDataException("Vineyard lane obstructed by "+key);
            vineyardProps.Add((key,actual));
        }
        for(int side=-1;side<=1;side+=2){
            for(int i=0;i<12;i++){
                Dress(i%3==1?"elwynnpine01":"elwynntreemid01",side*(9+i%4),i*4.6f-5,10+i%5,i*.71f);
                Dress("elwynnbush09",side*(7.95f+.5f*Mathf.Cos(i)),i*4.4f-4,1.1f+i%4*.29f,i);
            }
            for(int i=0;i<4;i++)Dress("elwynnvineyard01",side*7.45f,1+i*3,1.85f,side*1.4f);
            Dress("elwynncliffrock01",side*8.6f,22,4.7f,side*1.17f);
            for(int i=0;i<4;i++)Dress("elwynnwoodfence01",side*7.5f,13+i*3,1.2f,1.57f);
            Dress("stormwindlionbanner",side*7.5f,37,5,1.63f);
            for(int i=0;i<3;i++){
                float depth=24+i*7;
                Dress("lamppost",side*7.5f,depth,4.6f,side*1.55f);
                road.AddChild(new OmniLight3D{Position=new(side*7.4f,3,-depth),LightColor=new("ffb25d"),LightEnergy=3,OmniRange=6});
            }
        }
        Dress("westfallshed",-8.2f,13,6,.3f);
        Dress("westfallscarecrow",7.5f,10,3.7f,.15f);
        Dress("westfallwagon01",7.9f,19,3.8f,1.3f);
        Dress("nsabbey",0,45,18,1.27f);
        Dress("elwynntreemid01",7.8f,44,13,.52f);
        for(int i=-5;i<=5;i++)if(Math.Abs(i)>1)Dress("elwynntreemid01",i*2.5f,51,14+i%3,i);
    }

    readonly List<(string Name,Aabb Bounds)> vineyardProps=[];
    public void PlaceVineyard(int wave)
    {
        road.Position=Vector3.Back*(Leg*(wave-1));
        scenery.Clear();
        foreach(var (name,bounds) in vineyardProps)
            scenery.Add((name,new Aabb(bounds.Position+road.Position,bounds.Size)));
    }

    public void StartRun(bool placeAhead=true)
    {
        focus=tracking=0;
        runFacing.Clear();
        foreach(var (id,n) in Figures){
            if(id<0){
                if(placeAhead)n.Position=Places[id]+Vector3.Forward*Leg;
                continue;
            }
            if(!n.Visible)continue;
            Mark(id,0);
            var body=n.GetChild<Node3D>(0);
            runFacing[id]=body.Rotation.Y;
            n.GetChild<Node3D>(1).Visible=false;
            Play(id,"Run",1,.14f);
            if(players.TryGetValue(id,out var player))player.Seek(.08*(id%3),true);
        }
    }

    // Ramp in and out with constant cruise velocity. Keep formations in local
    // arena space by rebasing once, at rest, with the camera and all actors.
    public void FollowRun(int wave,float t,float seconds,bool follow,bool incoming=false)
    {
        const float ramp=.16f;
        float distance=t<ramp?t*t/(2*ramp):t>1-ramp?1-ramp-(1-t)*(1-t)/(2*ramp):t-ramp/2;
        var distanceAlong=Leg*distance/(1-ramp);
        var advance=Vector3.Forward*(distanceAlong-(incoming?Leg:0));
        float lean=Mathf.SmoothStep(0,1,Math.Min(t,1-t)*4.8f);
        foreach(var (id,yaw) in runFacing){
            var n=Figures[id];
            n.Position=Places[id]+advance;
            n.GetChild<Node3D>(0).Rotation=new(0,Mathf.LerpAngle(yaw,Mathf.Pi/2,lean),0);
            if(players.TryGetValue(id,out var player))
                player.SpeedScale=(.62f+.58f*lean)*(2.54f/seconds)*(id%3==2?1.13f:1);
        }
        float arc=MathF.Pow(MathF.Sin(MathF.PI*t),2);
        // Match both sides of a room boundary on the runners. A boss room
        // has a wider resting view, so ease into that framing on arrival.
        var travelEye=follow?new Vector3(-3.1f,6.15f,12.1f):new Vector3(0,9.3f,14.7f);
        var travelLook=follow?new Vector3(-2.05f,.67f,.65f):new Vector3(-.2f,.57f,0);
        Camera.Position=eye.Lerp(travelEye,arc)+advance;
        Camera.LookAt(look.Lerp(travelLook,arc)+advance);
        if(t<1)return;
        if(Vineyard)PlaceVineyard(wave);
        foreach(var (id,n) in Figures){
            n.Position=Places[id];
            if(!runFacing.TryGetValue(id,out var yaw))continue;
            n.GetChild<Node3D>(0).Rotation=new(0,yaw,0);
            n.GetChild<Node3D>(1).Visible=true;
            if(players.TryGetValue(id,out var player))player.SpeedScale=1;
            Play(id,"Stand",1,.19f);
        }
        Camera.Position=eye;Camera.LookAt(look);
    }

    public void FallenPose(int id)
    {
        var n=Figures[id];
        n.Visible=true;
        n.GetChild<Node3D>(1).Visible=false;
        if(!players.TryGetValue(id,out var player)||player.GetAnimationList().FirstOrDefault(k=>k.EndsWith("Death")) is not {} clip){
            n.GetChild<Node3D>(0).Rotation=new(0,n.GetChild<Node3D>(0).Rotation.Y,-1.5f);
            return;
        }
        player.Play(clip,0);
        player.Seek(Math.Max(0,player.GetAnimation(clip).Length-.04),true);
        player.Pause();
    }

    public void Fall(int id,int speed)
    {
        Mark(id,0);
        var n=Figures[id];
        n.GetChild<Node3D>(1).Visible=false;
        Play(id,"CombatWound",1.55f*speed,.035f);
        var sequence=n.CreateTween();
        sequence.TweenInterval(.18/speed);
        sequence.TweenCallback(Callable.From(()=>{
            if(players.TryGetValue(id,out var player)&&player.GetAnimationList().FirstOrDefault(k=>k.EndsWith("Death")) is {} clip){
                var anim=player.GetAnimation(clip);
                anim.LoopMode=Animation.LoopModeEnum.None;
                player.Play(clip,.07/speed,(float)anim.Length*speed/1.12f);
            }else{
                n.GetChild<Node3D>(0).CreateTween().TweenProperty(n.GetChild(0),"rotation:z",-1.5,.65/speed)
                    .SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
            }
        }));
    }

    public void Introduce(int id,float duration)
    {
        float scale=Math.Clamp(bodies[id]/2.85f,1,2.25f);
        var target=Places[id]+Vector3.Up*(1.3f*scale);
        var lens=target+new Vector3(-2.3f,3.48f,6.4f)*scale;
        Camera.Position=lens;Camera.LookAt(target);
        Play(id,"AttackUnarmed");
        var t=Camera.CreateTween();
        t.TweenMethod(Callable.From<float>(v=>{
            Camera.Position=lens.Lerp(eye,v);Camera.LookAt(target.Lerp(look,v));
        }),0f,1f,duration).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.InOut);
        t.TweenCallback(Callable.From(()=>Play(id,"Stand")));
    }

    public void TrackSignature(Fighter actor,string move)
    {
        if(focus<=0)return;
        focus=0;tracking=trackLength=focusLength;
        trackFrom=Places[actor.Id];trackTo=impact;
        overhead=move=="Worldsplitter";
    }

    void FrameSignature(float dt)
    {
        tracking=Math.Max(0,tracking-dt);
        float phase=1-tracking/trackLength;
        float arc=Mathf.SmoothStep(0,1,phase/.34f)*(1-Mathf.SmoothStep(0,1,(phase-.62f)/.38f));
        var centre=trackFrom.Lerp(trackTo,.55f+.38f*Mathf.SmoothStep(.16f,.62f,phase));
        var offset=new Vector3(Mathf.Lerp(-2.1f,1.6f,phase),7.7f,12.6f);
        if(overhead){
            // The shaft telescopes just before the first impact. Hold the
            // head and the hand together through the top of that arc.
            float strike=Mathf.SmoothStep(.46f,.68f,phase);
            centre=trackFrom.Lerp(trackTo,.35f+.47f*strike)+Vector3.Up*(1.38f*(1-strike));
            offset=new Vector3(-2.3f+strike*3,8.8f-strike*.9f,14.95f-2.4f*strike);
        }
        Camera.Position=eye.Lerp(centre+offset,arc*.7f);
        Camera.LookAt(look.Lerp(centre+Vector3.Up*1.04f,arc*.7f));
    }
}
