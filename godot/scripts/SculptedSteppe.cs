using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record SteppeCase(string State,bool Improved,int Fast,int Slow,int Last,int Blue,int[] Allies)
    {
        public bool Off=>State=="off";
        public bool Miss=>State=="resist";
    }
    public SteppeCase? SteppeStudy;


    // Keep the same weapon and the same hand from idle to idle. The lance
    // pivots about its grip. Only the steel and its spine broaden on the draw.
    float ReedPoint(Casting c)
    {
        c.Beats(.497f,.655f,.927f,1.794f);
        var spear=weapons[c.Who.Id];
        var anchor=spear.GetParent<Node3D>();
        var rest=spear.Transform;
        var blade=spear.GetChildren().OfType<MeshInstance3D>().Where(a=>a.Name.ToString() is "Shoulder" or "Point" or "Spine").ToArray();
        var scales=blade.Select(a=>a.Scale).ToArray();
        var f=DrillFloor(c,1.794f);
        var world=HcWorld(c.Marks[0]);var d=K9Dir(c);
        f.Socket=anchor;
        var pose=f.Rig!;
        f.Rig=(owner,t)=>{
            pose(owner,t);
            var v=anchor.ToLocal(world);float thrust=Ease(t,.491f,.78f)*(1-Ease(t,.864f,1.09f));
            float lift=Ease(t,.107f,.454f)*(1-Ease(t,1.031f,1.263f));
            var angle=HcTurnTo(Vector3.Right,v);
            var aligned=Basis.Identity.Slerp(angle,lift);
            var len=Mathf.Lerp(1,v.Length()/2.549f,thrust);
            spear.Basis=aligned.ScaledLocal(new(Math.Max(.3f,len),1,1));
            for(int i=0;i<blade.Length;i++)blade[i].Scale=scales[i]*new Vector3(1+lift*1.135f,1,1+.746f*lift);
        };
        f.TreeExiting+=()=>{
            if(!GodotObject.IsInstanceValid(spear))return;
            spear.Transform=rest;
            for(int i=0;i<blade.Length;i++)blade[i].Scale=scales[i];
        };
        Vector3 Tip()=>W(spear.ToGlobal(Vector3.Right*2.493f)-c.Centre);
        SocketLight(f,Tip,.089f,.479f,LionGold);
        SocketLight(f,Tip,1.033f,1.333f,new("5ee6d2"));
        Slivers(f,HcFoot(c,c.Who.Id),-W(d),1.662f,8,new Color("e8643a"),.063f,.104f);
        Slivers(f,HcChest(c,c.Marks[0]),SZ.Cross(W(d)),2.543f,12,LionGold,.767f,.121f);
        HcBurst(c,world,.78f,3.817f,12);
        return .78f;
    }
    public void CheckSteppeReturn(War.Fighter owner,int target,float speed)
    {
        const string key="retained:kind:28:0";
        var spear=weapons[owner.Id];
        var rest=spear.Transform;
        var blade=spear.GetChildren().OfType<MeshInstance3D>().ToDictionary(a=>a,a=>a.Scale);
        void CheckRest(){
            if(!spear.Visible||!spear.Transform.IsEqualApprox(rest)||blade.Any(p=>!p.Key.Scale.IsEqualApprox(p.Value)))
                throw new InvalidDataException("Lance failed to return");
        }
        CheckRest();
        for(int i=0;i<2;i++){
            var cast=NewCasting(owner,[target],BookTiming(key),1/speed);
            ReedPoint(cast);
            var grip=cast.Stages.First();
            var anchor=grip.Socket!;
            anchor.AddChild(grip);
            grip.Rig!(grip,.78f);
            float error=spear.ToGlobal(Vector3.Right*2.549f).DistanceTo(HcWorld(target));
            if(error>.03f)throw new InvalidDataException("Lance missed by "+error);
            if(i==1){grip.Rig!(grip,1.39f);CheckRest();}
            anchor.RemoveChild(grip);
            foreach(var stage in cast.Stages)stage.QueueFree();
            CheckRest();
            GD.Print("LANCE RESTORED ",speed,"x trial ",i+1," distance ",error);
        }
    }
    float ManePole(Casting c)
    {
        var t=F28HorsetailStandard(c);
        var f=DrillFloor(c,2.124f);
        var pole=c.Stages[0];var spot=W(pole.Position-c.Centre);
        DenTrail(f,HcChest(c,c.Who.Id),spot,SZ*1.116f,LionGold,.013f,.219f);
        Brief(f.Floor("Post hole",spot+SZ*.083f,3.243f,LionGold,Surface.Fracture,.821f),.107f,1.969f);
        var post=pole.Pieces.Single(p=>p.Name=="Pole");
        post.Path[0]=post.Path[1]=SZ*1.309f;
        post.Sizes.AddRange([(0,.006f),(.102f,1)]);
        Brief(pole.Light("Arrival",SZ*2.041f,3.657f,LionGold,Surface.Corona,.964f),0,.361f);
        var wheel=pole.Pieces.Single(p=>p.Name=="Wheel");
        wheel.Path[0]-=SZ*1.533f;
        wheel.Sizes.AddRange([(0,.002f),(.151f,1)]);
        Brief(pole.Light("Head",SZ*4.09f,3.573f,WhiteEdge,Surface.Corona,.931f),.163f,.376f);
        return t;
    }
    float GrassRain(Casting c)
    {
        var t=F28HcBarbedRain(c);
        var f=DrillFloor(c,2.134f);
        var rain=c.Stages[0];
        foreach(var arrow in rain.Pieces.Where(p=>p.Name.StartsWith("Arrow ")&&p.Path.Count==3)){
            var rest=arrow.Path[1];
            // Settle below the broken soil instead of fading in the air.
            arrow.Path[2]=rest-SZ*3.473f;
            arrow.Path.Insert(2,rest);
            arrow.PathAt.Insert(2,arrow.PathAt[2]-.198f);
        }
        foreach(var child in rain.Pieces.Where(p=>p.Parent?.Name.StartsWith("Arrow ")==true))
            child.FadeOut=.041f;
        foreach(int m in c.Marks){
            FuryReaction(c,m,.866f,.065f);
            Slivers(f,HcFoot(c,m),W(c.Facing),1.558f,9,new Color("d0a263"),1.439f,.092f);
        }
        return t;
    }
    float SpurClock(Casting c)
    {
        var t=F28Gallop(c);
        var f=DrillFloor(c,2.118f);var wheel=c.Stages[0];
        var right=SZ.Cross(HcCam(c));
        var move=right*2.155f+HcCam(c)*1.403f;
        wheel.Position+=new Vector3(move.X,move.Z,-move.Y);
        wheel.Scale*=1.209f;
        var hub=W(wheel.Position-c.Centre);

        c.Stages[1].Pieces.RemoveAll(p=>p.Name.StartsWith("Thread "));
        var axle=wheel.Pieces.Single(p=>p.Name=="Wheel");
        axle.Sizes.AddRange([(0,.01f),(.302f,1),(1.381f,1),(1.666f,.036f)]);
        DenTrail(f,HcFoot(c,c.Who.Id),hub,SZ*.47f,LionGold,.012f,.295f);
        foreach(var piece in c.Stages[0].Pieces.Where(p=>p.Name.StartsWith("Strike ")))piece.Lavish=false;
        for(int i=0;i<4;i++)
            DenTrail(f,hub,HcFoot(c,c.Marks[i%c.Marks.Length]),SZ*.412f,LionGold,.519f+.131f*i,.231f);
        return t;
    }
    float BendHorn(Casting c)
    {
        var t=F28WarHorn(c);var f=DrillFloor(c,2.741f);
        foreach(var stage in c.Stages)stage.Pieces.RemoveAll(p=>p.Name.StartsWith("Threat"));
        var horn=W(c.Stages[0].Position-c.Centre);
        DenTrail(f,HcChest(c,c.Who.Id),horn+SZ*.821f,SZ*.979f,LionGold,.009f,.417f,1.567f);
        var bell=c.Stages[0];
        foreach(var piece in bell.Pieces.Where(p=>p.Name.StartsWith("Curl ")))
            piece.Sizes.AddRange([(0,1),(1.627f-piece.StartAt,1),(1.89f-piece.StartAt,.018f)]);
        Brief(f.Light("Last breath",horn+SZ*2.883f,4.591f,LionGold,Surface.Corona,.954f),1.861f,.691f);
        return t;
    }

    static void SteppePrint(Sculpt f,Vector3 q,Vector3 d,float at,float size,Color hue,bool upright)
    {
        var x=SZ.Cross(d);
        var y=upright?SZ:d;
        var print=f.Hub("Shoe",q);
        print.Sizes.AddRange([(0,.002f),(at,.002f),(at+.083f,size),(at+.271f,size),(at+.439f,.002f)]);
        for(int i=0;i<10;i++){
            Vector3 Arch(int j)=>q+x*(.575f*MathF.Sin((j-5)*.452f))+y*(.753f*MathF.Cos((j-5)*.452f));
            On(f.Limb("Shoe",Arch(i),Arch(i+1),.204f,hue,Surface.Mint),print);
        }
        Brief(f.Light("Dust",q,2.56f*size,hue,Surface.Smoke,.73f),at-.017f,.461f).Travel=SZ*.585f;
    }
    float CanterThree(Casting c)
    {
        // The second and last step need a real gap even on the fastest clock.
        c.Beats(.401f,.623f,1.369f,2.516f);
        var f=DrillFloor(c,2.516f);int m=c.Marks[0];var d=W(K9Dir(c));var x=SZ.Cross(d);
        bool swift=!SteppeStudy!.Off;
        var root=HcFoot(c,m);
        DenTrail(f,HcFoot(c,c.Who.Id),root-d*2.28f,SZ*.46f,LionGold,.024f,.372f);
        for(int i=0;i<3;i++){
            float hit=.639f+i*.2805f;
            bool strong=swift&&i==2;
            var dust=root-d*(2.152f-i*.521f)+x*(i==1?-.497f:.412f)+SZ*.113f;
            var blow=root+SZ*(.474f+i*.552f)+HcCam(c)*.392f;
            float scale=strong?1.57f:.915f;
            SteppePrint(f,dust,d,hit-.213f,scale,LionGold,false);
            DenTrail(f,dust,blow,-d*.086f,MoonRed,hit-.145f,.145f,scale);
            SteppePrint(f,blow,HcCam(c),hit-.044f,scale,strong?WhiteEdge:LionGold,true);
            HcBurst(c,HcWorld(m),hit,strong?4.119f:2.654f,strong?17:6);
            if(i<2)FuryReaction(c,m,hit,.071f);
            Slivers(f,blow,x,1.821f*scale,strong?15:6,BrassLug,hit,.141f);
        }
        return .701f;
    }
    float RushShot(Casting c)
    {
        c.Beats(.668f,1.143f,1.749f,2.783f);
        var f=DrillFloor(c,2.783f);var s=SteppeStudy!;int m=c.Marks[0];
        var d=W(K9Dir(c));var x=SZ.Cross(d);var cam=HcCam(c);
        var q=HcChest(c,m);var hand=DrillHand(c,0);
        var bow=HcChest(c,c.Who.Id)+d*1.319f+cam*.461f;
        var down=HcFoot(c,c.Who.Id)+d*1.323f;
        SocketLight(f,hand,.024f,.482f,MoonHeal);
        DenTrail(f,HcChest(c,c.Who.Id),bow,SZ*.496f,MoonHeal,.087f,.283f);
        for(int i=-4;i<4;i++){
            Vector3 P(int k)=>bow+SZ*.376f*k-d*(.067f*k*k);
            HcGrow(f.Limb("Bent cane",P(i),P(i+1),.164f,LionGold,Surface.Bark),.273f+Math.Abs(i)*.047f,.16f,1.761f,.321f);
        }
        Brief(f.Light("Winnow",bow,3.982f,MoonHeal,Surface.Corona,.861f),1.393f,.515f);
        if(!s.Off){
            DenTrail(f,bow,q,SZ*1.442f,MoonHeal,.494f,.398f,1.035f);

        }
        float bar=s.Miss?.1f:.7f;
        for(int j=0;j<2;j++){
            float hit=1.242f+j*.358f;
            var path=bow+SZ*(j==0?.45f:-.248f);
            var point=q+SZ*(j==0?.21f:-.169f);
            var bolt=f.Hub("Rush",path);
            bolt.Animate=(p,t)=>{
                float u=Ease(t,hit-.348f,hit);
                p.Node.Position=path.Lerp(point,u)+x*((hit<1.5f?1:-1)*Crest(u)*.744f);
                Seat(p,t,.337f,.617f,hit,hit+.096f,Basis.Identity);
            };
            On(f.Limb("Reed",path-d*1.989f,path,.149f,new Color("b09c46"),Surface.Bark),bolt);
            On(f.Limb("Dart",path-d*.639f,path,.364f,WhiteEdge,Surface.Ivory,kind:Shape.FacetedBlade),bolt);
            On(f.Streak("Wake",path-d*2.862f,path,.49f,MoonHeal,.781f),bolt);
            Slivers(f,point,x,2.316f,9,LionGold,hit,.107f);
            HcBurst(c,HcWorld(m),hit,3.724f,10);
            if(j==0)FuryReaction(c,m,hit,.083f);
        }
        for(int i=0;i<8;i++){
            var a=down+d*(.816f*i);
            var tilt=f.Limb("Grass",a,a+SZ*(.531f+i%3*.212f),.169f,MoonHeal,Surface.Mint,kind:Shape.Cone);
            tilt.Hinge=x;tilt.Turn.AddRange([(0,0),(.148f,61),(.35f,-11),(.589f,0)]);
            HcGrow(tilt,.71f+i*.067f,.087f,1.676f+i*.073f);
        }
        return .947f;
    }
    float PaleRun(Casting c)
    {
        c.Beats(.822f,1.196f,1.741f,2.843f);
        var f=DrillFloor(c,2.843f);var s=SteppeStudy!;
        var sender=s.Allies.First(a=>a!=c.Who.Id&&a!=s.Last);
        foreach(int m in s.Allies){
            if(sender!=m)DenTrail(f,HcChest(c,sender),HcChest(c,m),SZ*.633f,MoonIce,.043f,.352f);
        }
        var start=HcFoot(c,c.Who.Id)+SZ*.112f;
        var end=HcFoot(c,s.Last)+SZ*.112f;
        var forward=(end-start).Normalized();var side=SZ.Cross(forward);
        Vector3 Track(float u)=>start.Lerp(end,u)+HcCam(c)*(1.622f*Crest(u))+side*.216f*MathF.Sin(u*MathF.Tau);
        for(int j=0;j<18;j++){
            float t=.617f+j*.054f;var a=Track(j/18f);var b=Track((j+1)/18f);
            foreach(int k in new[]{1,-1}){
                var offset=side*(.28f*k);
                Brief(f.Streak("Lane",a+offset,b+offset,.444f,MoonIce,.852f),t,.594f);
            }
            if(j%3==0)SteppePrint(f,a,forward,t,.694f,WhiteEdge,false);
            Brief(f.Light("Beacon",a,1.274f,LionGold,Surface.Corona,.848f),t,.143f).Travel=b-a;
        }
        Brief(f.Floor("Arrival",end,3.727f,MoonIce,Surface.Wave,.961f),1.564f,.636f);
        return .914f;
    }
    float LastCircuit(Casting c)
    {
        c.Beats(.651f,1.204f,1.774f,2.963f);
        int m=c.Marks[0];var s=SteppeStudy!;
        bool hurt=!s.Off;bool kill=hurt&&!s.Miss;
        var f=DrillFloor(c,2.963f);
        var d=W(K9Dir(c));var x=SZ.Cross(d);var centre=HcFoot(c,m)+SZ*.082f;
        var hit=HcChest(c,m);
        var origin=centre-d*2.453f;
        DenTrail(f,HcFoot(c,c.Who.Id),origin,SZ*.139f,MoonViolet,.022f,.581f);
        Vector3 Lap(float u)=>centre-d*(2.453f*MathF.Cos(u*MathF.Tau))+x*(1.89f*MathF.Sin(u*MathF.Tau));
        for(int i=0;i<24;i++){
            float u=i/24f;float t=.548f+.037f*i;
            var a=Lap(u);var b=Lap((i+1)/24f);
            Brief(f.Streak("Orbit",a,b,.761f,MoonViolet,.938f),t,.512f);
            Brief(f.Light("Dust",a,1.406f,MoonViolet,Surface.Smoke,.836f),t,.398f).Travel=SZ*.758f;
            if(i%3==0)SteppePrint(f,a,(b-a).Normalized(),t,.741f,WhiteEdge,false);
        }
        DenTrail(f,origin,hit,SZ*1.211f,MoonViolet,1.39f,.213f,1.993f);
        SteppePrint(f,hit+HcCam(c)*.397f,HcCam(c),1.546f,hurt?1.635f:.861f,hurt?TornSeal:WhiteEdge,true);
        HcBurst(c,HcWorld(m),1.6f,hurt?4.473f:2.96f,hurt?18:8);
        Slivers(f,hit,x,hurt?3.151f:1.981f,13,MoonViolet,1.637f);
        if(kill){
            var death=Figures[m].CreateTween();
            death.TweenInterval(c.Clock.Real(1.661f));
            death.TweenCallback(Callable.From(()=>Fall(m,(int)MathF.Round(1/c.K))));
            if(s.Improved){
                DenTrail(f,hit,HcChest(c,s.Slow),SZ*1.247f,LionGold,1.869f,.396f);
            }
        }
        return 1.157f;
    }
}
