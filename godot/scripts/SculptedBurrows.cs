using Godot;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;
public partial class Valley
{
    public bool BurrowSuccess=true,BurrowAwake,BurrowTriggered;
    static readonly Color BurrowRock=new("56342b"),DesertGold=new("ffc056"),Fossil=new("ffe2a2"),
        WormHide=new("882f2b"),WormBlood=new("fd5438"),Grotto=new("302030");

    void BurrowStun(Casting c,int m,float at)
    {
        var cue=Figures[m].CreateTween();
        cue.TweenInterval(c.Clock.Real(at));
        cue.TweenCallback(Callable.From(()=>Reel(m,false)));
    }

    // Filings and clods settle inside the open cut. The second smaller arc
    // keeps a chip in the scene past first ground contact.
    static void BurrowChips(Sculpt f,Vector3 start,float at,float radius,Color edge,int count)
    {
        for(int j=0;j<count;j++){
            var ray=SX.Rotated(SZ,2.4f*j+.19f);
            var end=(start+ray*radius*(.56f+.19f*(j%3))) with{Z=.113f};
            float hang=.218f+.039f*(j%5);
            var arc=HcLob(start,end,.384f+.15f*(j%4));
            var chip=HcRide(f,"Debris",arc,at,at+.01f,hang);
            chip.Path.AddRange([end+ray*.21f+SZ*.226f,end+ray*.317f-SZ*.436f]);
            chip.PathAt.AddRange([hang+.084f,hang+.252f]);
            HcSpin(chip,ray,11+j);
            On(f.Add("Chip",Shape.BevelBlock,start,.203f,.217f+.07f*(j%3),
                j%3==0?edge:BurrowRock,Surface.Runestone),chip);
        }
    }

    float RaspWheel(Casting c)
    {
        c.Beats(.386f,.624f,.902f,1.691f);
        int m=c.Marks[0];var face=HcCam(c);var x=HcAcross(face);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(1.691f);
        var nose=Figures[c.Who.Id].GetChild<Node3D>(0).FindChild("Attachment_17",true,false) as Node3D
            ??throw new InvalidDataException("Missing burrower head point");
        var lip=HcChest(c,m)+face*.486f-SZ*.217f;
        var wheel=f.Hub("Tooth print",lip);
        // Follow the mouth through the actor tween, then transfer to the
        // chest in world space. Chips and guard damage stay at the impact.
        f.Socket=nose;f.Position=default;f.AimAfterMotion=true;
        var axes=f.Frame.Basis;
        var head=lip;
        f.Rig=(_,t)=>{
            f.Frame.GlobalTransform=new(axes,c.Centre);
            head=W(nose.GlobalPosition-c.Centre);
        };
        wheel.Animate=(p,t)=>p.Node.Position=head.Lerp(lip,Ease(t,.453f,.764f));
        wheel.Hinge=face;
        wheel.Turn.AddRange([(.244f,-49),(.715f,4),(.788f,21),(1.1f,47)]);
        wheel.Sizes.AddRange([(0,.013f),(.154f,.169f),(.553f,.551f),(.681f,.746f),(.832f,.579f),(1.085f,.008f)]);
        var glow=Brief(On(f.Light("Mouth",lip,3.36f,WormBlood,Surface.Accretion,.928f),wheel),.019f,1.214f);
        Brief(f.Light("Ember",lip,2.421f,WormBlood,Surface.Corona,.823f),.797f,.412f);
        glow.SpinDegreesPerSecond=261;
        var gum=On(f.Add("Gum",Shape.Torus,lip,2.126f,2.126f,WormHide,Surface.Plasma,Aim(face)),wheel);
        gum.Thickness=.26f;gum.Segments=28;
        HcSpan(gum,.133f,1.135f);
        for(int j=0;j<8;j++){
            var r=x.Rotated(face,j*MathF.PI/4);
            var a=lip+r*.967f;
            var joint=On(f.Hub("Iris",a),wheel);
            joint.Hinge=face.Cross(r);
            joint.Turn.AddRange([(.295f,76),(.612f+j*.011f,76),(.779f,0),(.919f,32),(1.11f,82)]);
            On(f.Limb("Ivory",a,a-r*.928f,.389f,Fossil,Surface.Ivory,kind:Shape.Cone),joint);
            On(f.Ovoid("Socket",a,face,.428f,.334f,BurrowRock,Surface.Bronze),joint);
        }
        HcBurst(c,HcWorld(m),.78f,4.07f,8);
        BurrowChips(f,lip,.781f,1.442f,Fossil,8);
        if(BurrowSuccess)PlateLoss(f,c,m,.925f,DesertGold);
        return .624f;
    }

    float ForkedBurrow(Casting c)
    {
        c.Beats(.421f,.649f,1.194f,2.081f);
        var f=c.Stage(0,c.Centre);f.Lasts(2.081f);f.Tone=null;
        var source=HcFoot(c,c.Who.Id);var face=HcCam(c);var x=HcAcross(face);
        Rift(f,source,2.596f,.011f,1.362f,DesertGold);
        var fork=source.Lerp(default,.377f)-face*1.17f;
        void Furrow(Vector3 a,Vector3 b,int steps,float at,float span,float bend){
            var path=HcBend(a,b,x*bend);
            for(int j=0;j<steps;j++){
                float t=at+span*j/steps;
                var p=path((j+.5f)/steps);
                var line=Brief(f.Floor("Crease",p+SZ*.079f,1.391f,Grotto,Surface.Veil,.937f),t,.764f,.192f);
                line.Blend=Blend.Alpha;
                var dir=(b-a).Normalized().Cross(SZ);
                for(int d=-1;d<=1;d+=2){
                    var root=p+dir*d*.337f;
                    var stone=f.Add("Ridge",Shape.BevelBlock,root,.624f,.562f,j%2==0?BurrowRock:new Color("925439"),Surface.Masonry,new(j*37,26*d,51));
                    stone.StartAt=t;
                    stone.Path.AddRange([root-SZ*.677f,root+SZ*(.213f+.199f*(j%2)),root+dir*d*.126f,root-SZ*.676f]);
                    stone.PathAt.AddRange([0,.121f,.287f,.519f]);
                }
                Brief(f.Light("Grit",p,1.717f,DesertGold,Surface.Smoke,.42f),t,.49f).Travel=SZ*.758f;
            }
        }
        Furrow(source,fork,6,.128f,.329f,0);
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m);
            Furrow(fork,foot,8,.457f,.595f,m==c.Marks[0]?-1.188f:1.188f);
            Rift(f,foot,2.586f,.888f,1.984f,DesertGold);
            HcBurst(c,HcWorld(m,.189f),1.05f,3.936f,8);
            BurrowChips(f,foot+SZ*.241f,1.057f,1.131f,Fossil,10);
        }
        if(BurrowAwake){
            WardShell(f,c,c.Who.Id,DesertGold,1.403f,2.049f);
            Brief(f.Light("Shell",source+SZ*.931f,3.424f,DesertGold,Surface.Corona,.789f),1.346f,.617f);
        }
        return .649f;
    }

    float TusksUp(Casting c)
    {
        c.Beats(.462f,.752f,1.141f,2.102f);
        int m=c.Marks[0];var face=HcCam(c);
        var f=c.Stage(0,c.Centre);f.Lasts(2.102f);f.Tone=null;
        var p=face*.375f;var cold=new Color("4dc8ce");
        Rift(f,p,3.632f,.251f,2.052f,cold);
        var cap=f.Hub("Battering crown",p);
        var low=p-SZ*2.152f;
        cap.Path.AddRange([low,p-SZ*1.022f,p-SZ*.804f,p+SZ*.162f,p,p-SZ*.36f,low]);
        cap.PathAt.AddRange([.293f,.59f,.826f,.994f,1.104f,1.27f,1.559f]);
        cap.Hinge=HcAcross(face);cap.Turn.AddRange([(.332f,19),(.95f,0),(1.44f,-22)]);
        On(f.Ovoid("Bronze dome",p,SZ,2.121f,1.918f,new Color("305868"),Surface.Bronze),cap);
        On(f.Ovoid("Brow",p+SZ*.459f,SZ,1.903f,1.372f,cold,Surface.Runestone),cap);
        for(int i=0;i<10;i++){
            var r=SX.Rotated(SZ,i*.628319f);
            var root=p+r*.836f;
            On(f.Limb("Tusk",root,root+r*.421f+SZ*1.216f,.348f,Fossil,Surface.Ivory,kind:Shape.Cone),cap);
            var a=p+r*1.366f;var b=p+r*.882f;
            var stone=f.Add("Collar",Shape.BevelBlock,a,.627f,.613f,BurrowRock,Surface.Masonry,new(12,17,36*i));
            stone.Path.AddRange([a-SZ*.87f,a+SZ*.25f,b+SZ*.195f,b-SZ*.783f]);
            stone.PathAt.AddRange([.838f,1.066f,1.473f,1.831f]);
        }
        HcBurst(c,HcWorld(m,.39f),.98f,4.86f,14);
        BurrowChips(f,p+SZ*.721f,.981f,1.869f,cold,12);
        if(BurrowSuccess){
            BurrowStun(c,m,1.071f);
        }
        return .752f;
    }

    float BaitLight(Casting c)
    {
        c.Beats(.491f,.799f,1.198f,2.102f);
        var face=HcCam(c);var x=HcAcross(face);
        var f=c.Stage(0,c.Centre);f.Lasts(2.102f);f.Tone=null;
        var basePoint=HcFoot(c,c.Who.Id).Lerp(default,.316f)-face*.56f;
        Rift(f,basePoint,3.15f,.013f,2.073f,DesertGold);
        var rise=K9Rise(f,"Root",basePoint,3.238f,.115f,.401f,1.363f,.41f);
        Vector3 Elbow(float t,int i){
            float w=Ease(t,.267f,.68f)*(1-Ease(t,1.021f,1.507f));
            float angle=.651f*MathF.Sin(11*t)*w+.511f*Ease(t,.712f,.891f);
            var a=basePoint+SZ*1.239f;
            var b=a+SZ.Rotated(face,-.304f+angle)*1.213f;
            var tip=b+(x*.988f+SZ*.329f).Rotated(face,angle);
            return i switch{0=>basePoint-SZ*.221f,1=>a,2=>b,3=>tip,
                _=>tip-SZ.Rotated(face,angle*.715f)*.814f};
        }
        for(int j=1;j<=4;j++){
            int index=j;
            var joint=On(f.Ovoid("Joint",basePoint,SZ,.428f,.463f,j==4?DesertGold:BurrowRock,Surface.Bronze),rise);
            joint.Animate=(p,t)=>p.Node.Position=Elbow(t,index)-basePoint;
            var bar=On(f.Add("Spine",Shape.Cylinder,basePoint,j==4?.081f:.286f,1,
                j==4?DesertGold:new Color("c58e58"),j==4?Surface.Mint:Surface.Ivory),rise);
            bar.Animate=(p,t)=>{
                var a=Elbow(t,index-1);var b=Elbow(t,index);
                p.Node.Position=(a+b)*.5f-basePoint;
                p.Node.Basis=HcTurnTo(SZ,b-a)*Basis.FromScale(new(1,1,a.DistanceTo(b)));
            };
            if(j!=4){
                for(int k=0;k<3;k++){
                    float u=.182f+.321f*k;
                    var band=On(f.Add("Filigree",Shape.Cylinder,basePoint,k==1?.344f:.427f,k==1?.091f:.203f,
                        k==1?Fossil:DesertGold,k==1?Surface.Mint:Surface.Bronze),rise);
                    band.Animate=(p,t)=>{
                        var a=Elbow(t,index-1);var b=Elbow(t,index);
                        p.Node.Position=a.Lerp(b,u)-basePoint;
                        p.Node.Basis=HcTurnTo(SZ,b-a);
                    };
                }
                continue;
            }
            for(int k=0;k<7;k++){
                var d=x.Rotated(face,k*.8976f);
                On(f.Limb("Glint",basePoint,basePoint+d*.727f,.239f,DesertGold,Surface.Mint,kind:Shape.Cone),joint);
            }
            Brief(On(f.Light("Beacon",basePoint,3.744f,Fossil,Surface.Starburst,.997f),joint),.694f,.59f);
        }
        foreach(int m in c.Marks){
            var pos=HcChest(c,m);var foot=HcFoot(c,m);
            var path=HcBend(Elbow(.798f,4),pos,m==c.Marks[0]?SZ*2.071f-face*1.042f:SZ*.317f+face*.665f);
            HcWake(f,"Bait",path,.797f,.252f,13,.913f,DesertGold,Fossil);
            var flash=HcRide(f,"Ray",path,.795f,.799f,.251f);
            HcGrow(On(f.Ovoid("Mote",path(0),SZ,.416f,.486f,Fossil,Surface.Mint),flash),.795f,.037f,1.129f);
            HcBurst(c,HcWorld(m),1.05f,3.771f,8);
            Brief(f.Floor("Dust ring",foot+SZ*.093f,3.671f,DesertGold,Surface.Wave,.926f),1.047f,.691f);
            if(!BurrowSuccess)continue;
        }
        return .799f;
    }

    float SideBreach(Casting c)
    {
        c.Beats(.735f,1.176f,1.817f,2.876f);
        int m=c.Marks[0];var face=HcCam(c);var x=HcAcross(face);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.876f);
        StrataShot(c,c.Centre,15.958f,true);
        var vent=-x*2.548f-face*.463f;
        var start=HcFoot(c,c.Who.Id);
        var line=HcBend(start,vent,-face*1.008f);
        for(int j=0;j<16;j++){
            var p=line(j/16f);float t=.04f+j*.046f;
            var slab=f.Add("Fault",Shape.BevelBlock,p,.867f,.531f,BurrowRock,Surface.Runestone,new(17,32,j*27));
            slab.Path.AddRange([p-SZ,p+SZ*.093f,p-SZ]);slab.PathAt.AddRange([t,t+.156f,t+.46f]);
            Brief(f.Light("Steam",p,1.418f,WormBlood,Surface.Smoke,.717f),t,.381f).Travel=SZ*.661f;
        }
        Rift(f,vent,4.703f,.61f,2.864f,WormBlood);
        var cap=K9Rise(f,"Cap",vent,1.681f,.702f,.311f,1.084f,.18f);
        On(f.Ovoid("Mound",vent,SZ,2.373f,1.562f,BurrowRock,Surface.Masonry),cap);
        BurrowChips(f,vent+SZ*.24f,1.076f,2.12f,Fossil,16);
        var throat=HcChest(c,m)-face*.216f-x*1.476f;
        Vector3 Arch(float t){
            float lunge=Ease(t,1.243f,1.612f)*(1-Ease(t,1.725f,2.157f));
            float rise=Ease(t,.744f,1.331f)*(1-Ease(t,2.082f,2.644f));
            return (vent+SZ*(-2.448f+5.612f*rise)).Lerp(throat,lunge);
        }
        var skull=f.Hub("Skull",vent);
        skull.Animate=(p,t)=>p.Node.Position=Arch(t);
        skull.Hinge=face;
        skull.Turn.AddRange([(.81f,-79),(1.287f,-26),(1.563f,4),(1.759f,4),(2.238f,-74)]);
        for(int i=1;i<=9;i++){
            float z=i/10f;float w=1.809f-z*.739f;
            var scale=f.Hub("Coil",vent);
            scale.Animate=(p,t)=>{
                var peak=Arch(t);
                var floor=vent-SZ*1.219f;
                float lean=Ease(t,1.14f,1.541f)*(1-Ease(t,1.75f,2.078f));
                p.Node.Position=peak.Lerp(floor,z)+(SZ*2.004f-x*.688f)*MathF.Sin(z*MathF.PI)*lean;
            };
            On(f.Ovoid("Segment",vent,SZ,w,1.374f,i%2==0?WormHide:Grotto,Surface.Runestone),scale);
            On(f.Limb("Spine",vent,vent-x*w*.869f+SZ*.372f,.481f,Fossil,Surface.Ivory,kind:Shape.Cone),scale);
        }
        On(f.Ovoid("Head",vent,x,1.89f,1.983f,WormHide,Surface.Runestone),skull);
        var eye=vent+face*.864f+SZ*.354f+x*.286f;
        On(f.Limb("Eye",eye-x*.251f+SZ*.132f,eye+x*.243f-SZ*.033f,.218f,DesertGold,Surface.Mint),skull);
        On(f.Limb("Slit",eye+face*.129f-SZ*.096f,eye+face*.128f+SZ*.168f,.067f,Grotto,Surface.Bronze),skull);
        On(f.Limb("Brow",eye-x*.567f+SZ*.387f,eye+x*.463f+SZ*.056f,.265f,WormBlood,Surface.Runestone),skull);
        for(int i=-1;i<=1;i+=2){
            var jaw=On(f.Hub("Hinge",vent),skull);
            jaw.Hinge=face;
            jaw.Turn.AddRange([(1.064f,0),(1.413f,-33*i),(1.604f,0),(1.996f,-17*i),(2.207f,0)]);
            var a=vent+SZ*i*.312f;var b=a+x*1.637f;
            On(f.Limb("Mandible",a,b,.532f,WormBlood,Surface.Plasma),jaw);
            On(f.Limb("Carapace",a+SZ*i*.192f,b+SZ*i*.132f,.514f,WormHide,Surface.Runestone),jaw);
            for(int j=0;j<4;j++){
                var pin=a+x*(.724f+j*.281f)+face*.239f;
                On(f.Limb("Tooth",pin,pin-SZ*i*(j==3?.697f:.451f)+x*.133f,.273f,Fossil,Surface.Ivory,kind:Shape.Cone),jaw);
            }
            var fang=a+x*.895f+face*.44f+SZ*i*.169f;
            var bend=fang+x*.612f+SZ*i*.228f;
            On(f.Limb("Tusk",fang,bend,.307f,DesertGold,Surface.Ivory),jaw);
            On(f.Limb("Hook",bend,bend+x*.444f-SZ*i*.689f,.322f,Fossil,Surface.Ivory,kind:Shape.Cone),jaw);
        }
        for(int i=0;i<8;i++){
            var e=SX.Rotated(SZ,2.4f*i);
            var dust=Brief(f.Light("Sulfur",vent+e*.832f,1.39f,WormBlood,Surface.Smoke,.587f),.978f+i*.123f,.643f);
            dust.Travel=SZ*1.88f+e*.351f;
        }
        HcBurst(c,HcWorld(m),1.6f,6.32f,17);
        if(BurrowAwake)PlateLoss(f,c,m,1.773f,DesertGold);
        else if(BurrowSuccess)BurrowStun(c,m,1.704f);
        BurrowChips(f,vent+SZ*.114f,2.158f,1.417f,DesertGold,11);
        return 1.176f;
    }

    static void GulletWave(Casting c,Vector3 start,Vector3 dir,Func<float,Vector3> course)
    {
        var wave=c.Stage(0,c.Centre);wave.Lasts(2.353f);
        const int cuts=32;
        using var tool=new SurfaceTool();
        tool.Begin(Mesh.PrimitiveType.Triangles);
        for(int i=0;i<=cuts;i++)for(int j=0;j<=cuts;j++){
            tool.SetUV(new Vector2((float)i/cuts,(float)j/cuts));
            tool.AddVertex(start);
        }
        for(int i=0;i<cuts;i++)for(int j=0;j<cuts;j++){
            int a=i*(cuts+1)+j,b=a+cuts+1;
            tool.AddIndex(a);tool.AddIndex(b);tool.AddIndex(a+1);
            tool.AddIndex(a+1);tool.AddIndex(b);tool.AddIndex(b+1);
        }
        var mesh=tool.Commit();
        var water=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/gullet.gdshader")}.Worn();
        water.SetShaderParameter("route",course(1)-start);
        water.SetShaderParameter("bend",course(.5f)-start.Lerp(course(1),.5f));
        water.SetShaderParameter("across",dir.Cross(SZ));
        wave.Frame.AddChild(new MeshInstance3D{Mesh=mesh,MaterialOverride=water,ExtraCullMargin=20,
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
        wave.Rig=(_,t)=>water.SetShaderParameter("age",t);
        wave.TreeExiting+=()=>{mesh.Dispose();water.Dispose();};
    }

    float GulletSpill(Casting c)
    {
        c.Beats(.767f,1.091f,1.752f,2.694f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.694f);
        var face=HcCam(c);var x=HcAcross(face);
        StrataShot(c,c.Centre.Lerp(c.Source,.414f),16.57f);
        var source=HcFoot(c,c.Who.Id);
        var boil=source.Lerp(default,.265f)-face*.84f;var foam=new Color("fff1b8");
        Rift(f,boil,3.444f,.019f,2.384f,FenIce);
        FenPool(f,boil,2.937f,.205f,2.332f,FenIce);
        FenSpray(f,boil+SZ*.336f,-face*.437f,.379f,16,1.081f);
        var gem=HcCrown(c,c.Who.Id)+SZ*.65f;
        int n=0;
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m);
            float side=m==c.Marks[0]?-1:1;
            var path=HcBend(boil,foot,x*side*1.671f);
            var dir=(foot-boil).Normalized();
            GulletWave(c,boil,dir,path);
            for(int j=0;j<7;j++){
                float u=(j+1)/8f;
                var spray=path(u);
                FenSpray(f,spray+SZ*(.623f+.397f*MathF.Sin(u*3.14f)),dir*.421f,.509f+1.042f*u,4,.705f);
            }
            FenPool(f,foot,3.637f,1.404f,2.458f,foam);
            FenSpray(f,foot+SZ*.717f,dir*.512f,1.605f,21,1.669f);
            HcBurst(c,HcWorld(m,.35f),1.6f,4.6f,4);
            if(n>=3)continue;
            float t=1.684f+n*.193f;
            var end=gem+x*(n-(Math.Min(c.Marks.Length,3)-1)*.5f)*1.343f;
            var arc=HcLob(foot+SZ*.762f,end,1.162f+n*.772f);
            HcWake(f,"Spindrift",arc,t,.422f,16,.761f,FenIce,foam);
            var bead=HcRide(f,"Pearl",arc,t,t+.009f,.412f);
            HcGrow(On(f.Ovoid("Drop",arc(0),SZ,.491f,.612f,FenIce,Surface.Mint),bead),t,.046f,t+.469f);
            HcGrow(f.Ovoid("Pearl of ice",end,SZ,.62f,.77f,FenIce,Surface.Plasma,.71f),t+.416f,.11f,2.673f,.19f);
            n++;
        }
        return 1.091f;
    }

    float TimberFault(Casting c)
    {
        c.Beats(.773f,1.174f,2.02f,2.756f);
        var face=HcCam(c);var x=HcAcross(face);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.756f);
        StrataShot(c,c.Centre,15.9f);
        var sap=new Color("8ded5f");var oak=new Color("683718");
        var source=HcFoot(c,c.Who.Id)+SZ*.137f;
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m);var outward=x*(m==c.Marks[0]?-1:1);
            var socket=foot+outward*.961f-face*.168f;
            HcWake(f,"Sap",HcBend(source,socket,outward*1.01f),.072f,.693f,22,1.631f,sap,oak);
            Rift(f,socket,3.927f,.671f,2.713f,sap);
            var timber=K9Rise(f,"Split log",socket,3.816f,.898f,.689f,1.96f,.293f);
            timber.Hinge=SZ.Cross(outward);
            timber.Turn.AddRange([(.917f,23),(1.381f,21),(1.6f,-24),(1.769f,17),(1.964f,-61)]);
            var tip=socket+SZ*2.718f;
            On(f.Limb("Beam",socket-SZ*.746f,tip,.776f,oak,Surface.Bark),timber).Segments=5;
            for(int k=0;k<6;k++){
                var r=SX.Rotated(SZ,k*1.0472f);
                var a=tip+r*.284f-SZ*.329f;
                On(f.Limb("Fray",a,a+r*.321f+SZ*(.517f+.162f*(k%3)),.251f,Fossil,Surface.Bark,kind:Shape.Cone),timber);
                On(f.Limb("Grain",a-SZ*1.967f+r*.077f,a+r*.104f,.069f,sap,Surface.Mint),timber);
            }
            foreach(float height in new[]{.778f,2.132f}){
                var p=socket+SZ*height;
                On(f.Limb("Band",p,p+SZ*.201f,.881f,Grotto,Surface.Bronze),timber).Segments=6;
            }
            HcBurst(c,HcWorld(m),1.6f,3.721f,5);
            if(BurrowSuccess)PlateLoss(f,c,m,1.742f,sap);
            HcBurst(c,HcWorld(m,.38f),1.96f,4.66f,8);
            FuryReaction(c,m,1.96f,.076f);
            var shatter=foot+SZ*.814f;
            for(int k=0;k<13;k++){
                var r=SX.Rotated(SZ,k*2.399f);
                var arc=HcLob(shatter,foot+r*(1.178f+.356f*(k%4))-SZ*.752f,.441f+.252f*(k%5));
                var flying=HcRide(f,"Shards",arc,1.96f,1.968f,.436f+.052f*(k%5));
                HcSpin(flying,r,10+k);
                On(f.Limb("Splinter",shatter-SZ*.334f,shatter+SZ*.491f,.197f,k%2==0?Fossil:oak,Surface.Bark,kind:Shape.Cone),flying);
            }
        }
        return 1.174f;
    }

    float DrawUnder(Casting c)
    {
        c.Beats(.515f,.899f,1.368f,2.458f);
        var face=HcCam(c);var x=HcAcross(face);int m=c.Marks[0];
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.458f);
        var center=face*.26f-x*.312f;
        Rift(f,center,4.331f,.181f,2.387f,DesertGold);
        var actor=Figures[m];var home=actor.Position;
        f.Rig=(_,t)=>{
            float pull=Ease(t,.762f,1.198f)*(1-Ease(t,1.366f,1.778f));
            actor.Position=home+new Vector3(center.X,0,-center.Y)*pull
                -Vector3.Up*(.63f*Ease(t,1.097f,1.239f)*(1-Ease(t,1.32f,1.724f)));
        };
        for(int k=0;k<3;k++){
            float angle=k*2.0944f;
            for(int j=0;j<12;j++){
                float u=j/11f;
                float t0=.163f+u*.326f,fall=1.177f+(1-u)*.535f;
                Vector3 Coil(float t){
                    float rise=Ease(t,t0,t0+.271f);
                    float sink=Ease(t,fall,fall+.344f);
                    float radius=(2.414f-u*1.457f)*(1-.348f*Ease(t,.804f,1.204f))*(1-sink);
                    var spin=SX.Rotated(SZ,angle+u*2.81f-5.021f*t);
                    return center+spin*radius+SZ*(-1.142f+rise*(1.255f+.182f*u)-sink*1.367f);
                }
                var carrier=HcTour(f,"Whorl",Coil,0,2.166f);
                On(f.Ovoid("Scale",carrier.Origin,SZ,.674f,.502f,j%2==0?BurrowRock:WormHide,Surface.Masonry),carrier);
                var tooth=On(f.Limb("Fang",carrier.Origin,carrier.Origin+SZ*(.391f+.296f*u),.287f,Fossil,Surface.Ivory,kind:Shape.Cone),carrier);
                tooth.Animate=(p,time)=>p.Node.Basis=HcTurnTo(SZ,(center-carrier.Node.Position).Normalized()*.596f+SZ);
            }
        }
        HcBurst(c,HcWorld(m,.29f),1.2f,4.778f,13);
        Brief(f.Light("Exhale",center,3.544f,DesertGold,Surface.Smoke,.719f),1.791f,.602f).Travel=SZ*1.215f;
        return .899f;
    }

    float TurnCollapse(Casting c)
    {
        if(!BurrowTriggered)return 0;
        c.Beats(.694f,1.219f,1.805f,2.615f);
        if(c.Marks.Length!=1||c.Marks[0]==c.Who.Id)throw new InvalidDataException("Sinkhole requires the extra-turn enemy");
        int m=c.Marks[0];var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.615f);
        var dark=new Color("613572");var lilac=new Color("b273ed");
        Rift(f,default,4.984f,.466f,2.594f,lilac);
        var body=Figures[m];var rest=body.Position;
        f.Rig=(_,t)=>body.Position=rest-Vector3.Up*(.734f*Ease(t,1.46f,1.627f)*(1-Ease(t,1.727f,2.107f)));
        for(int ring=0;ring<3;ring++){
            float extent=2.061f-ring*.724f;
            float fall=1.174f+.176f*ring;
            float rebuild=2.008f-.13f*ring;
            for(int j=0;j<14;j++){
                var ray=SX.Rotated(SZ,j*Mathf.Tau/14+ring*.25f);
                var a=ray*extent;float h=.213f+.165f*((j+ring)%3);
                var ledge=f.Add("Shale",Shape.BevelBlock,a,.967f,.862f,j%2==0?Grotto:dark,Surface.Runestone,new(6,7,j*360f/14));
                ledge.Path.AddRange([a-SZ,a-SZ*(.459f-h),a-SZ*(.423f-h),a-SZ*.914f,a-SZ*.221f,a-SZ]);
                ledge.PathAt.AddRange([.474f+.02f*j,.927f+.014f*j,fall,fall+.139f,rebuild,rebuild+.309f]);
                if(ring==0){
                    var seam=Brief(f.Streak("Crack",ray*.335f,ray*2.47f,.087f,lilac,.937f),.496f+j*.03f,.691f);
                    seam.Travel=SZ*.117f;
                }
            }
        }
        HcBurst(c,HcWorld(m,.188f),1.6f,4.79f,10);
        BurrowChips(f,SZ*.159f,1.582f,1.837f,lilac,16);
        if(BurrowSuccess)BurrowStun(c,m,1.741f);
        return 1.219f;
    }
}
