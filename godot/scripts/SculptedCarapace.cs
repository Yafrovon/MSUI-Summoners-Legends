using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record WingCase(int Enemy,int Lost,bool Awake,bool Success,bool Solo,bool Vengeance);
    public WingCase? WingStudy;
    static readonly Color ResinGold=new("f29224"),ShellWine=new("72283c"),LanternIvory=new("fff3a9"),
        HiveBlue=new("3549be"),WingSteel=new("2d374a"),AmberShine=new("ffca44");

    // A shield is a skin of light round the body. The one that lets nothing through is amber and burns brighter.
    void ShellSeal(Sculpt f,Casting c,int m,float at,float end,bool invincible,Color? own=null,Color? later=null)
    {
        var hue=own??(invincible?AmberShine:Glowglass);var chest=HcChest(c,m);
        bool goes=m==c.Who.Id;
        var seat=f.Floor("Shell seat",HcFoot(c,m)+SZ*.07f,invincible?3.31f:2.87f,hue,Surface.Wave,.81f);Brief(goes?On(seat,Carried(f,c,m,true)):seat,at-.06f,.62f,.17f);
        var body=f.Ovoid(invincible?"Invincible":"Shell of light",chest,SZ,2.535f,3.098f,hue,Surface.Plasma,invincible?.308f:.217f);
        var shell=HcGrow(goes?On(body,Carried(f,c,m,false)):body,at-.041f,.127f,end,.173f);
        shell.UvScroll=new(.73f,-.452f);
        // One shade from start to end reads as a flat wash, so this one can warm from its first colour to a second.
        if(later is {} warm)shell.Animate=(p,t)=>p.Material?.SetShaderParameter("tint",hue.Lerp(warm,Ease(t,.35f*(end-at),.8f*(end-at))));
    }

    float ShellPike(Casting c)
    {
        c.Beats(.376f,.573f,.963f,1.789f);
        var f=SutureSocket(c,21,1.789f,out var hand);
        var face=HcCam(c);var x=SZ.Cross(face);int m=c.Marks[0];
        var hit=HcChest(c,m)+face*.273f;
        var cuff=f.Hub("Cuff",default);
        cuff.Animate=(p,t)=>{
            p.Node.Position=hand();
            var forward=(hit-hand()).Normalized();
            Seat(p,t,.008f,.189f,1.305f,1.551f,HcTurnTo(SZ,forward));
        };
        Rim(f,cuff,default,SZ,1.026f,.179f,ResinGold);
        ShotLight(f,c,cuff,default,AmberShine,.015f,1.469f,1.772f);
        for(int j=0;j<6;j++){
            int idx=j;
            float r=.858f-.097f*j;
            var section=f.Hub("Scale",default);
            section.Animate=(p,t)=>{
                var a=hand();
                var aim=(a+SZ*1.371f+x*1.038f).Lerp(hit,Ease(t,.503f,.768f)*(1-Ease(t,.846f,1.18f)));
                float outAt=.263f+.053f*idx,inAt=.909f+.043f*(5-idx);
                float u=Ease(t,outAt,outAt+.249f)*(1-Ease(t,inAt,inAt+.168f));
                var d=SZ.Rotated(face,((idx-2.5f)*.449f));
                p.Node.Position=a+(aim-a)*u*idx/6f+d*((1-u)*.381f);
                float length=aim.DistanceTo(a)/6f;
                var axis=d.Lerp((aim-a).Normalized(),u).Normalized();
                var b=HcTurnTo(SZ,axis);
                Seat(p,t,.072f+idx*.032f,.271f+idx*.024f,inAt+.061f,inAt+.209f,new Basis(b.X,b.Y,b.Z*length));
            };
            On(f.Limb("Shell",default,SZ*1.074f,r,j%2==0?ResinGold:ShellWine,Surface.Carving,kind:j==5?Shape.Cone:Shape.Cylinder),section);
            Rim(f,section,SZ*.083f,SZ,r+.028f,.176f,LanternIvory);
            On(f.Limb("Ridge",SY*r*.434f,SZ+SY*r*.451f,.122f,AmberShine,Surface.Mint),section);
        }
        Brief(f.Light("Pierce",hit,2.523f,LanternIvory,Surface.Starburst,.888f),.759f,.267f);
        HcBurst(c,HcWorld(m),.78f,4.226f,7);
        Slivers(f,hit,-x,1.146f,6,ResinGold,.827f);
        if(WingStudy!.Success){
            PlateLoss(f,c,m,.897f,Binding);
        }
        return .573f;
    }

    float HornPair(Casting c)
    {
        c.Beats(.526f,.778f,1.235f,2.138f);
        var f=WakeRoom(c,2.138f);var face=HcCam(c);var x=SZ.Cross(face);
        var a=HcChest(c,c.Who.Id);var p=a+SZ*2.842f+x*1.536f;
        foreach(int s in new[]{-1,1}){
            Vector3 Air(float u)=>a.Lerp(p,u)+x*s*(.42f+1.16f*Crest(u))*MathF.Cos(3.127f*u)+face*.671f*Crest(u);
            HcWake(f,"Air",Air,.012f,.434f,12,1.272f,AmberShine,HiveBlue);
            HcWake(f,"Return",u=>Air(1-u),1.474f,.419f,10,1.178f,Wick,ResinGold);
            var root=f.Hub("Trumpet",p);
            root.Animate=(q,t)=>{
                float spread=Ease(t,.619f,.896f)*(1-Ease(t,1.37f,1.633f));
                q.Node.Position=Air(Ease(t,.026f,.464f)*(1-Ease(t,1.446f,1.891f)))+face*s*.168f;
                Seat(q,t,.271f,.526f,1.584f,1.883f,new Basis(face,s*(.442f-1.49f*spread)));
            };
            On(f.Limb("Brass",p,p+SZ*2.335f,.243f,AmberShine,Surface.Mint),root);
            On(f.Limb("Flare",p+SZ*3.153f,p+SZ*1.658f,1.144f,ResinGold,Surface.Carving,kind:Shape.Cone),root);
            foreach(float up in new[]{.107f,.431f,1.347f,1.803f,2.886f,3.123f})
                Rim(f,root,SZ*up,SZ,up>2?.996f:.337f,.176f,LanternIvory);
            On(f.Ovoid("Bell",p+SZ*3.148f,SZ,.878f,.083f,ShellWine,Surface.Bronze),root);
            for(int j=0;j<6;j++){
                var pole=p+SZ*(.92f+j*.148f);
                var flag=On(f.Limb("Silk",pole,pole+x*s*(1.183f-j*.098f)+SZ*.143f,.182f,j%5==0?Wick:Binding,Surface.Folio),root);
                HcGrow(flag,.482f+.031f*j,.125f,1.562f-.023f*j);
                flag.Sizes.AddRange([(.711f,1),(.907f,.09f)]);
            }
            for(int j=0;j<3;j++){
                var bell=Rim(f,root,SZ*3.16f,SZ,1.178f,.089f,LanternIvory);
                Brief(bell,1.019f+.077f*j,.419f);
                bell.Travel=SZ*1.24f;bell.GrowTo=2.1f;
            }
        }
        return .778f;
    }

    float AmberDoor(Casting c)
    {
        c.Beats(.478f,.751f,1.207f,2.129f);
        var f=WakeRoom(c,2.129f);var face=HcCam(c);var x=SZ.Cross(face);
        int m=c.Marks[0];var a=HcFrame(c).Hand;var b=HcFoot(c,m)+x*1.272f+face*.492f+SZ*.117f;
        var path=HcLob(a,b,1.045f);
        var pit=HcRide(f,"Resin",path,.011f,.109f,.269f);
        HcSpan(On(f.Ovoid("Seed",a,SZ,.489f,.752f,ResinGold,Surface.Mint),pit),.017f,.479f);
        HcWake(f,"Amber",path,.109f,.269f,10,.867f,AmberShine,ResinGold);
        Brief(f.Floor("Hinge",b,1.944f,AmberShine,Surface.Fracture,.866f),.299f,1.719f);
        var hinge=f.Hub("Socket",b);
        hinge.Hinge=SZ;hinge.Turn.AddRange([(0,94),(.723f,94),(1.05f,0),(1.46f,0),(1.814f,73)]);
        hinge.Path.AddRange([b-SZ*3.893f,b-SZ*3.893f,b,b,b-SZ*3.893f]);
        hinge.PathAt.AddRange([0,.33f,.703f,1.527f,1.943f]);
        for(int j=0;j<7;j++){
            var vane=On(f.Hub("Cell",b),hinge);
            vane.Hinge=face;
            float angle=(.095f+.205f*j)*57.296f;
            vane.Turn.AddRange([(0,0),(.467f,0),(.866f,angle),(1.298f,angle),(1.657f-.022f*j,0)]);
            float h=3.114f+.48f*MathF.Sin(j*.791f)-j*.084f;
            On(f.Limb("Vein",b,b+SZ*h,.137f,ShellWine,Surface.Carving),vane);
            var film=On(f.Ovoid("Amber cell",b+SZ*h*.538f,SZ,.548f,h*.888f,ResinGold,Surface.Plasma,.658f),vane);
            film.UvScroll=new(.287f,.512f);
            On(f.Limb("Tip",b+SZ*h*.835f,b+SZ*h,.184f,LanternIvory,Surface.Mint,kind:Shape.Cone),vane);
            for(int k=1;k<4;k++){
                var start=b+SZ*h*(k*.187f);
                On(f.Limb("Web",start,start-x*.434f+SZ*.479f,.066f,AmberShine,Surface.Mint),vane);
            }
        }
        Brief(f.Light("Latch",b-SZ*.061f,2.692f,Wick,Surface.Starburst,.827f),1.031f,.28f);
        if(!WingStudy!.Solo)
            Scored(f,"Guard",Enumerable.Range(0,17).Select(j=>path(j/16f)).ToArray(),.142f,Glowglass,1.096f,.166f,.698f);
        ShellSeal(f,c,m,1.082f,2.077f,false);
        return .751f;
    }

    float WingSlap(Casting c)
    {
        c.Beats(.452f,.686f,1.157f,2.119f);
        var f=SutureSocket(c,21,2.119f,out var wrist);
        int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var foot=HcFoot(c,m);var hit=HcChest(c,m)+face*.416f-SZ*.345f;
        var fan=f.Hub("Paddle",default);
        fan.Animate=(p,t)=>{
            float down=Ease(t,.714f,.974f)*(1-Ease(t,1.027f,1.344f));
            var a=wrist();
            var span=(SZ*2.872f+x*.968f).Lerp(hit-a,down);
            var z=span.Normalized();
            var left=z.Cross(face).Normalized().Rotated(z,1.26f*down);
            p.Node.Position=a;
            Seat(p,t,.137f,.459f,1.373f,1.702f,new Basis(left,z.Cross(left),span));
        };
        var edge=Brief(f.Light("Elbow",default,1.873f,AmberShine,Surface.Accretion,.821f),.014f,1.885f,.217f);
        edge.Animate=(q,t)=>q.Node.Position=wrist();
        for(int j=-4;j<=4;j++){
            var end=SZ*(1.131f-.023f*j*j)+SX*j*.267f;
            On(f.Limb("Spar",default,end,.222f,ShellWine,Surface.Bark),fan);
            HcGrow(On(f.Limb("Cell",end*.374f,end,.311f,j%2==0?AmberShine:ResinGold,Surface.Carving),fan),
                .223f+.027f*Math.Abs(j),.116f,1.547f);
            On(f.Ovoid("Stud",end,SY,.226f,.161f,LanternIvory,Surface.Mint),fan);
        }
        Brief(f.Floor("Seat",foot+SZ*.078f,4.373f,WingSteel,Surface.Fracture,.869f),.55f,1.412f);
        for(int i=0;i<10;i++){
            var d=x.Rotated(SZ,i*.6283f);var origin=foot+d*.45f;
            var slab=f.Hub("Flagstone",origin);
            slab.Hinge=d.Cross(SZ);
            slab.Turn.AddRange([(0,0),(.98f,0),(1.117f,28+i%3*13),(1.438f,4),(1.532f,14),(1.662f,0)]);
            slab.Path.AddRange([origin-SZ*.464f,origin-SZ*.464f,origin,origin,origin-SZ*.471f]);
            slab.PathAt.AddRange([0,.534f,.849f,1.626f,1.867f]);
            On(f.Limb("Paving",origin,origin+d*1.249f,.417f,i%2==0?WingSteel:new Color("897d6a"),Surface.Masonry,kind:Shape.BevelBlock),slab);
            On(f.Limb("Split",origin+SZ*.221f,origin+SZ*.221f+d*1.08f,.078f,AmberShine,Surface.Mint),slab);
        }
        Brief(f.Floor("Impact",foot+SZ*.087f,4.91f,AmberShine,Surface.Wave,.762f),.969f,.331f);
        HcBurst(c,HcWorld(m,.389f),.98f,5.681f,12);
        Slivers(f,hit,x,1.923f,13,WingSteel,.981f);
        if(WingStudy!.Success){
            var p=HcCrown(c,m)+SZ*1.376f;
        }
        return .686f;
    }

    float SawWall(Casting c)
    {
        c.Beats(.639f,1.047f,1.781f,2.883f);
        var f=WakeRoom(c,2.883f);var face=HcCam(c);var x=SZ.Cross(face);
        var a=HcFrame(c).Hand;
        var middle=c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(v,p)=>v+p)/c.Marks.Length+W(c.Facing)*3.647f-face*1.063f;
        for(int j=-1;j<=1;j++){
            var stop=middle+x*j*2.036f+SZ*.097f;
            var path=HcLob(a,stop,.368f);
            HcWake(f,"Pressure",path,.031f,.587f,12,1.358f,LanternIvory,HiveBlue);
            var bank=f.Hub("Serrations",stop);
            var far=stop+x*j*.934f;
            var open=far-SZ*4.072f;
            bank.Path.AddRange([open,open,far,far,stop,stop,far,open]);
            bank.PathAt.AddRange([0,.484f+.066f*(j+1),1.009f,1.23f,1.6f,1.969f,2.252f,2.686f]);
            Brief(f.Floor("Wind",far,4.282f,Glowglass,Surface.Wave,.672f),.413f,2.391f,.21f);
            for(int i=-3;i<=3;i++){
                var q=stop+x*(.307f*i)+face*.137f*(i%2);
                var top=q+SZ*(2.263f+.446f*(i%2)+.254f*(1-Math.Abs(j))-.22f*Math.Abs(i))-x*(.316f*j);
                var vane=On(f.Hub("Plates",q),bank);
                vane.Hinge=face;
                vane.Turn.AddRange([(0,j*41),(.755f,j*41),(1.248f,0),(2.148f,0),(2.481f,j*47)]);
                On(f.Limb("Scale",q-SZ*.271f,top,.362f,i%2==0?WingSteel:HiveBlue,Surface.Carving),vane).Segments=6;
                On(f.Limb("Flute",q+face*.26f,top+face*.26f,.073f,AmberShine,Surface.Mint),vane);
                On(f.Limb("Serration",top,top+SZ*.622f,.478f,ResinGold,Surface.Bronze,kind:Shape.Cone),vane);
                for(int k=0;k<2;k++)On(f.Ovoid("Rivet",q+face*.316f+SZ*(.479f+k*.814f),face,.161f,.144f,LanternIvory,Surface.Mint),vane);
            }
            Brief(f.Light("Lock",stop+SZ*1.338f,2.809f,Wick,Surface.Starburst,.89f),1.578f,.36f);
        }
        foreach(int s in new[]{-1,1}){
            var bend=HcBend(middle+SZ*1.527f,middle+x*s*5.879f+SZ*.293f,face*1.152f);
            HcWake(f,"Divert",bend,1.613f,.432f,14,1.492f,Glowglass,HiveBlue);
        }
        foreach(int m in c.Marks){
            ShellSeal(f,c,m,1.604f,2.814f,false);
        }
        return .216f;
    }

    float AmberSplit(Casting c)
    {
        c.Beats(.559f,.984f,1.784f,2.877f);
        var f=WakeRoom(c,2.877f);
        int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var a=HcFrame(c).Hand;var p=HcFoot(c,m);
        CurseBand(f,c,m,.003f,1.264f,1.357f);
        foreach(int s in new[]{1,-1}){
            var start=p+face*.757f+x*s*.264f;
            HcWake(f,"Thread",HcBend(a,start,x*s*.867f+SZ*.761f),.054f,.461f,12,.931f,LanternIvory,ResinGold);
            var door=f.Hub("Track",start);
            var open=p+x*s*1.732f;
            door.Path.AddRange([start-SZ*3.251f,start-SZ*3.251f,start,start,open,open-face*1.041f,open-face*1.041f-SZ*3.251f]);
            door.PathAt.AddRange([0,.417f,.848f,.986f,1.291f,1.702f,2.143f]);
            for(int i=0;i<6;i++){
                var foot=start-face*i*.414f;
                float height=2.875f-.287f*i;
                On(f.Limb("Prism",foot,foot+SZ*height,.392f,i%2==0?ResinGold:AmberShine,Surface.Carving),door).Segments=5;
                On(f.Limb("Cap",foot+SZ*height,foot+SZ*(height+.35f),.395f,LanternIvory,Surface.Mint,kind:Shape.Cone),door);
                On(f.Limb("Line",foot+SZ*.034f,foot+SZ*height,.097f,LanternIvory,Surface.Mint),door);
            }
            Brief(f.Floor("Rail",open+SZ*.072f,2.888f,AmberShine,Surface.Fracture,.644f),.387f,1.93f);
        }
        var light=Brief(f.Floor("Pass",p-face*2.012f+SZ*.109f,2.917f,LanternIvory,Surface.Wave,.957f),.934f,.779f);
        light.Travel=face*3.336f;
        ShellSeal(f,c,m,1.56f,2.206f,true);
        if(WingStudy!.Awake){
            Brief(f.Light("Last seal",HcChest(c,m),2.183f,Glowglass,Surface.Corona,.787f),2.176f,.413f);
            ShellSeal(f,c,m,2.261f,2.849f,false);
        }
        return .318f;
    }

    float QuillRank(Casting c)
    {
        c.Beats(.533f,.893f,1.732f,2.789f);
        var f=c.Stage(0,default);f.Tone=null;f.Lasts(2.789f);
        // FitToFrame would move the impacts off the two marked bodies to fit the feathers.
        var axes=f.Frame.Basis;f.Rig=(_,_)=>f.Frame.GlobalTransform=new(axes,c.Centre);
        var face=HcCam(c);var x=SZ.Cross(face);var a=HcFrame(c).Hand;
        foreach(int m in c.Marks){
            var floor=HcFoot(c,m);
            var high=floor+SZ*2.417f-x*1.416f+face*1.768f;
            HcWake(f,"Lift",HcLob(a,high,.544f),.021f,.498f,18,1.353f,AmberShine,WingSteel);
            Brief(f.Floor("Sand",floor+SZ*.089f,3.773f,SapSand(),Surface.Fracture,.749f),.185f,2.293f);
            for(int j=0;j<2;j++){
                float at=j==0?1.202f:1.6f;
                for(int k=-2;k<=2;k++){
                    var offset=x*k*.446f+face*(.323f+.113f*(k%2));
                    var start=high+offset+x*(j*1.18f+k*.094f)+SZ*(j*.343f+.073f*Math.Abs(k))-face*.173f*j;
                    var end=floor+offset-SZ*1.759f;
                    var dir=(end-start).Normalized();
                    float launch=at-.346f+.024f*Math.Abs(k);
                    var needle=f.Hub("Needle",start);
                    float born=.383f+.096f*j+.039f*(k+2);
                    needle.Sizes.AddRange([(0,.002f),(born,.002f),(born+.237f,1)]);
                    needle.Path.AddRange([start,start,floor+offset+SZ*1.278f,end]);
                    needle.PathAt.AddRange([0,launch,at,at+.176f]);
                    On(f.Limb("Point",start-dir*1.164f,start,.204f,j==0?AmberShine:Glowglass,Surface.Mint,kind:Shape.Cone),needle);
                    On(f.Limb("Spine",start-dir*1.629f,start-dir*.439f,.127f,WingSteel,Surface.Bronze),needle);
                    foreach(int s in new[]{1,-1}){
                        var quill=start-dir*1.328f;
                        HcSpan(On(f.Limb("Vane",quill,quill-dir*.412f+x*s*.216f,.156f,ResinGold,Surface.Folio),needle),born+.117f,at+.126f);
                        var q=floor+offset+SZ*.531f;
                        var fin=Brief(f.Ovoid("Shear",q,x,.174f,.53f,AmberShine,Surface.Carving),at+.109f,.576f);
                        Arc(fin,q,floor+offset+x*s*.846f-SZ*.174f,.497f);
                        fin.SpinDegreesPerSecond=s*347;
                    }
                    Brief(f.Streak("Scratch",start,floor+offset,.243f,LanternIvory,.733f),launch+.174f,.228f);
                }
                HcBurst(c,HcWorld(m),at,3.488f,5);
                var dust=Brief(f.Light("Dust",floor+SZ*.345f,2.991f,SapSand(),Surface.Smoke,.62f),at,.661f);
                dust.Blend=Blend.Alpha;dust.Travel=face*.758f+SZ*.411f;
            }
            FuryReaction(c,m,1.202f,.074f);
            if(WingStudy!.Success){
                PlateLoss(f,c,m,1.316f,Binding);
            }
        }
        return .893f;
        static Color SapSand()=>new("c5a472");
    }

    float WingDive(Casting c)
    {
        c.Beats(.497f,.976f,1.761f,2.841f);
        var f=WakeRoom(c,2.841f);
        int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var from=HcChest(c,WingStudy!.Enemy);var p=HcChest(c,m)+SZ*.292f;
        var d=(from-p).Normalized();var edge=p+d*1.593f;
        var slot=Places[m]+(Places[WingStudy.Enemy]-Places[m]).Normalized()*3.01f+x.X*Vector3.Right*.391f;
        var delta=slot-c.Source;
        Vector3 Route(float t){
            float u=Ease(t,.319f,1.554f),v=Ease(t,1.934f,2.715f);
            float z=1.334f*Crest(u)+.815f*Crest(v)-.217f*(u-v);
            return c.Source+delta*(u-v)+Vector3.Up*z;
        }
        Perform(c,2.784f,Route,t=>new Basis(Vector3.Forward,.579f*(Crest(Ease(t,.294f,1.606f))-Crest(Ease(t,1.887f,2.711f)))));
        foreach(int s in new[]{-1,1}){
            var stream=Enumerable.Range(0,23).Select(i=>W(Route(.31f+i*.056f)-c.Centre)+x*s*.758f+SZ*1.301f).ToArray();
            Scored(f,"Slip",stream,.103f,AmberShine,.319f,1.216f,.264f);
        }
        var incoming=HcLob(from,edge,1.478f);
        var bolt=HcRide(f,"Bolt",incoming,0,.635f,1.157f,SZ);
        bolt.Sizes.AddRange([(0,.007f),(.291f,1),(1.791f,1),(1.855f,.008f)]);
        On(f.Limb("Bolt",from-SZ*1.651f,from,.213f,ShellWine,Surface.Bronze),bolt);
        On(f.Limb("Head",from-SZ*.654f,from,.472f,Binding,Surface.Mint,kind:Shape.Cone),bolt);
        ShotLight(f,c,bolt,default,Binding,.001f,1.831f,1.393f);
        HcWake(f,"Air",incoming,.635f,1.157f,21,.831f,Binding,ShellWine);
        ShellSeal(f,c,m,1.593f,2.771f,true);
        Brief(f.Light("Halt",edge,2.846f,Wick,Surface.Starburst,.914f),1.784f,.287f);
        Slivers(f,edge,d,1.666f,11,ShellWine,1.792f,.213f);
        return .976f;
    }

    float VowStone(Casting c)
    {
        c.Beats(.581f,.915f,1.771f,2.849f);
        var f=WakeRoom(c,2.849f);var face=HcCam(c);var x=SZ.Cross(face);
        var a=HcFrame(c).Hand+SZ*.978f+x*1.128f;
        int m=c.Marks[0];var p=HcChest(c,m)+face*.438f-SZ*.593f;
        bool revenge=WingStudy!.Vengeance;
        if(revenge){
            var rest=HcFoot(c,WingStudy.Lost)+SZ*.113f;
            Brief(f.Floor("Fallen",rest,2.329f,ShellWine,Surface.Fracture,.831f),.008f,1.612f);
            HcGrow(f.Light("Fallen glow",rest+SZ*.42f,1.63f,Binding,Surface.Corona,.74f),.016f,.138f,1.439f,.24f);
            HcWake(f,"Remember",HcBend(rest,p,face*1.487f),.066f,.646f,17,.994f,Binding,ShellWine);
        }
        HcWake(f,"Etch",HcLob(HcFrame(c).Hand,a,.223f),.047f,.235f,10,1.164f,Wick,ResinGold);
        var route=HcBend(a,p,face*3.523f-SZ*.286f);
        foreach(int s in new[]{-1,1}){
            var half=HcRide(f,"Tablet",route,0,.915f,.685f);
            half.Sizes.AddRange([(0,.003f),(.227f,.003f),(.581f,1),(1.341f,1),(1.58f,.771f)]);
            half.Hinge=face;
            float spread=revenge?2.279f:1.274f;
            half.Turn.AddRange([(0,-s*26),(.557f,0),(1.586f,0),(2.237f,-s*81)]);
            half.Path.AddRange([p+x*s*.836f,p+x*s*spread+SZ*.477f,p+x*s*spread*1.077f-SZ*4.131f]);
            half.PathAt.AddRange([1.645f,1.817f,2.322f]);
            for(int j=0;j<9;j++){
                float h=(j-4)*.322f;
                var root=a+SZ*h+x*(j%2==0?.163f:-.068f);
                var outside=a+x*s*(1.069f-.191f*Math.Max(0,j-6))+SZ*h;
                // BevelBlock uses X for length. A long Z limb also thickens its depth and buries the seal.
                On(f.Add("Graven",Shape.BevelBlock,(root+outside)*.5f,root.DistanceTo(outside),.354f,
                    j%2==0?WingSteel:new Color("564e64"),Surface.Masonry,new Vector3(0,0,Mathf.RadToDeg(MathF.Atan2(x.Y,x.X)))),half);
                On(f.Limb("Inlay",root+face*.266f,root+face*.266f+SZ*.358f,.167f,LanternIvory,Surface.Mint),half);
                On(f.Ovoid("Stud",outside+face*.203f,face,.173f,.157f,ResinGold,Surface.Bronze),half);
                if(j%2==0)On(f.Limb("Script",root+x*s*.337f+face*.221f,outside-x*s*.249f+face*.221f,.073f,AmberShine,Surface.Mint),half);
            }
            var q=p+x*s*spread;
            Brief(f.Floor("Grind",q with{Z=.092f},2.949f,WingSteel,Surface.Fracture,.841f),1.719f,.911f);
            Slivers(f,q,x*s,1.212f,revenge?16:7,WingSteel,1.883f);
            var dust=Brief(f.Light("Stone dust",q,2.671f,ShellWine,Surface.Smoke,.582f),1.861f,.754f);
            dust.Travel=-SZ*.774f;dust.Blend=Blend.Alpha;
        }
        var coin=HcRide(f,"Seal",route,0,.915f,.685f);
        coin.Sizes.AddRange([(0,.001f),(.484f,.001f),(.709f,1)]);
        coin.Path.AddRange([p+SZ*.964f,p-SZ*1.211f,p-SZ*.718f,p-SZ*2.81f]);
        coin.PathAt.AddRange([1.791f,2.081f,2.248f,2.543f]);
        coin.Hinge=x;coin.Turn.AddRange([(0,0),(1.592f,0),(2.537f,522)]);
        Rim(f,coin,face*.339f,face,.993f,.21f,ResinGold);
        On(f.Ovoid("Seal",a+face*.397f,face,.812f,.235f,Binding,Surface.Carving),coin);
        HcWake(f,"Inscription",route,.915f,.685f,17,1.308f,AmberShine,WingSteel);
        HcBurst(c,HcWorld(m),1.6f,revenge?6.732f:3.824f,revenge?18:6);
        if(revenge)Brief(f.Floor("Vengeance",HcFoot(c,m)+SZ*.117f,5.533f,Binding,Surface.Fracture,.901f),1.592f,.749f);
        return .915f;
    }
}
