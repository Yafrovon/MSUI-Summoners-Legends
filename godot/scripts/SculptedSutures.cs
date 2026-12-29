using Godot;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;
public partial class Valley
{
    public sealed record SutureCase(int Ally,bool Hurt,bool Success,bool Trigger,bool Awake);
    public SutureCase? SutureStudy;
    static readonly Color RawCut=new("ba2833"),MarrowTip=new("ffe4a1"),BlackIron=new("343547"),
        HotEdge=new("ff773d"),CuredHide=new("a75b37"),SourFog=new("b9d53b"),SewGreen=new("61f39d");

    // The cleaver and chain are already skinned onto this body. Bind the
    // extensions to the two effect points and preserve the model at rest.
    Sculpt SutureSocket(Casting c,int socket,float life,out Func<Vector3> hand)
    {
        var grip=Figures[c.Who.Id].GetChild<Node3D>(0).FindChild("Attachment_"+socket,true,false) as Node3D
            ??throw new InvalidDataException("Stitched Horror needs both arm sockets");
        hand=()=>W(grip.GlobalPosition-c.Centre);
        var f=c.Stage(0,default);
        f.Socket=grip;f.Tone=null;f.AimAfterMotion=true;f.Lasts(life);
        var axes=f.Frame.Basis;
        f.Rig=(_,_)=>f.Frame.GlobalTransform=new(axes,c.Centre);
        return f;
    }

    // A chain or cord is sampled at both ends of every moving section.
    // Iron alternates edge-on and face-on links. Rope follows the same
    // moving endpoints without the gaps between links.
    static void RunningLine(Sculpt f,Func<float,float,Vector3> route,int count,float width,
        Color tint,float at,float end,bool chain=false)
    {
        for(int j=0;j<count;j++){
            float u=(float)j/count,v=(j+1f)/count;
            var link=f.Add(chain?"Link":"Twist",chain?Shape.Torus:Shape.Cylinder,default,1,1,
                chain&&j%2==0?BlackIron:tint,chain?Surface.Bronze:Surface.Folio);
            link.Thickness=.339f;link.Segments=chain?12:7;
            HcSpan(link,at,end,.047f);
            bool twist=j%2==0;
            link.Animate=(p,s)=>{
                float t=s+at;
                var a=route(t,u);var b=route(t,v);float length=a.DistanceTo(b);
                if(length<.006f){p.Node.Visible=false;return;}
                var z=(b-a)/length;
                var x=z.Cross(MathF.Abs(z.Z)>.94f?SY:SZ).Normalized();
                if(twist)x=x.Rotated(z,1.271f);
                var y=z.Cross(x);
                float w=Math.Min(length*1.8f,width);
                p.Node.Position=(a+b)*.5f;
                p.Node.Basis=chain?new Basis(z*length*1.181f,x*w,y*w):
                    new Basis(x*w,y*w,z*(length+.019f));
            };
        }
    }

    float AbattoirChop(Casting c)
    {
        c.Beats(.424f,.598f,.899f,1.674f);
        int m=c.Marks[0];var face=HcCam(c);var x=HcAcross(face);
        var f=SutureSocket(c,21,1.674f,out var hand);
        var target=HcChest(c,m)+face*.322f;
        var edge=f.Hub("Edge",default);
        edge.Animate=(p,t)=>{
            float lockIn=Ease(t,.544f,.77f)*(1-Ease(t,.871f,1.041f));
            float grow=Ease(t,.133f,.427f)*(1-Ease(t,1.092f,1.316f));
            var a=hand();
            var b=(a+SZ*1.74f+x*.487f).Lerp(target,lockIn);
            var longAxis=(b-a).LimitLength(3.84f);
            var z=longAxis.Normalized();
            var across=z.Cross(face).Normalized().Rotated(z,.913f*Ease(t,.859f,1.161f));
            p.Node.Position=a;
            p.Node.Basis=new Basis(across,z.Cross(across),longAxis).Scaled(Vector3.One*Math.Max(.001f,grow));
        };
        var fire=Brief(f.Light("Edge light",target,2.502f,HotEdge,Surface.Accretion,.895f),.034f,1.369f);
        fire.Animate=(p,t)=>p.Node.Position=hand();
        On(f.Limb("Tang",default,SZ*.849f,.177f,BlackIron,Surface.Bronze),edge);
        for(int i=0;i<7;i++){
            var a=SX*(i-3)*.204f+SZ*.389f;
            float tip=i switch{1=>.791f,5=>.83f,_=>1-.011f*Math.Abs(3-i)};
            var b=a with{Z=tip};
            On(f.Limb("Steel",a,b,.267f,i==0?RawCut:new Color("68748c"),Surface.Bronze),edge).Segments=6;
            On(f.Limb("Hone",b-SZ*.083f,b,.298f,MarrowTip,Surface.Mint),edge);
            if(i%2==0)On(f.Ovoid("Stud",a+SZ*.078f+SY*.107f,SY,.132f,.073f,HotEdge,Surface.Bronze),edge);
        }
        HcBurst(c,HcWorld(m),.78f,4.928f,11);
        Brief(f.Light("Bite",target,2.399f,HotEdge,Surface.Starburst,.86f),.773f,.321f);
        if(SutureStudy?.Success==true)PlateLoss(f,c,m,.883f,HotEdge);
        return .598f;
    }

    // Use one growth curve. The ground must cover the rising edge before
    // the lid or either post is visible, including on the first fast frame.
    static void SuturePit(Sculpt f,Vector3 p,float size,float at,float end,Color hue)
    {
        var floor=Brief(f.Floor("Cut",p+SZ*.092f,size,BlackIron,Surface.Veil,.938f),at,end-at);
        floor.Blend=Blend.Alpha;
        var lip=Brief(f.Floor("Spill",p+SZ*.107f,size*1.083f,hue,Surface.Fracture,.901f),at,end-at);
        foreach(var piece in new[]{floor,lip}){
            piece.Sizes.AddRange([(0,.153f),(.096f,1),(end-at-.174f,1),(end-at,.108f)]);
            piece.FadeOut=.182f;
        }
    }

    float PailDrop(Casting c)
    {
        c.Beats(.373f,.686f,1.226f,2.069f);
        var f=SutureSocket(c,22,2.069f,out var hand);
        var face=HcCam(c);var x=HcAcross(face);
        var pit=HcFoot(c,c.Who.Id).Lerp(default,.343f)+face*.527f;
        SuturePit(f,pit,3.373f,.002f,2.063f,SourFog);
        Vector3 Bucket(float t){
            float shift=Ease(t,.253f,.487f)*(1-Ease(t,.498f,.709f));
            float height=-2.41f+2.501f*Ease(t,.104f,.392f)+1.362f*shift-2.441f*Ease(t,1.317f,1.816f);
            return pit+SZ*height+x*1.081f*shift;
        }
        var pot=f.Hub("Pail",pit);
        pot.Animate=(p,t)=>p.Node.Position=Bucket(t);
        On(f.Limb("Bucket",pit,pit+SZ*1.216f,1.509f,BlackIron,Surface.Bronze),pot).Segments=11;
        for(int i=0;i<11;i++){
            var ray=SX.Rotated(SZ,i*Mathf.Tau/11);
            var p=pit+ray*.742f;
            On(f.Limb("Rib",p+SZ*.162f,p+SZ*1.027f,.129f,i==7?BlackIron:CuredHide,Surface.Bronze),pot);
        }
        foreach(float z in new[]{.122f,1.111f})Rim(f,pot,SZ*z,SZ,1.566f,.135f,MarrowTip);
        var pivot=pit+SZ*1.212f+x*.748f;
        var lid=On(f.Hub("Lid",pivot),pot);
        lid.Hinge=face;lid.Turn.AddRange([(.657f,0),(.832f,109),(1.079f,83),(1.218f,0),(1.251f,14),(1.323f,0)]);
        var center=pivot-x*.748f;
        On(f.Limb("Cover",center,center+SZ*.126f,1.663f,BlackIron,Surface.Bronze),lid);
        On(f.Ovoid("Pull",center+SZ*.193f,SZ,.341f,.273f,MarrowTip,Surface.Bronze),lid);
        RunningLine(f,(t,u)=>{
            var anchor=hand();var point=Bucket(t)+SZ*.994f+face*.719f;
            float length=Ease(t,.063f,.308f)*(1-Ease(t,1.354f,1.765f));
            return anchor.Lerp(point,u*length)-SZ*.397f*MathF.Sin(u*MathF.PI)*length;
        },12,.266f,MarrowTip,.025f,1.805f,true);
        Brief(f.Light("Vapor",pit+SZ*1.358f,2.664f,SourFog,Surface.Smoke,.495f),.69f,.738f).Travel=SZ*.784f;
        foreach(int m in c.Marks){
            var goal=HcFoot(c,m)+SZ*.344f;
            var arc=HcBend(pit+SZ*1.311f,goal,-SZ*.705f+x*(m==c.Marks[0]?1.058f:-1.058f));
            HcWake(f,"Acid",arc,.714f,.336f,15,1.273f,SourFog,new Color("627036"));
            for(int i=0;i<10;i++)
            {
                var smoke=Brief(f.Light("Fumes",arc(i/9f),2.231f,SourFog,Surface.Smoke,.484f),.721f+.035f*i,.602f);
                smoke.Travel=SZ*.626f;smoke.Blend=Blend.Alpha;
            }
            HcBurst(c,HcWorld(m,.227f),1.05f,3.694f,6);
        }
        return .686f;
    }

    float RailHaunch(Casting c)
    {
        c.Beats(.412f,.653f,1.185f,2.089f);
        var f=SutureSocket(c,22,2.089f,out var hand);
        var face=HcCam(c);var x=HcAcross(face);
        var baseAt=HcFoot(c,c.Who.Id).Lerp(default,.293f)-face*.632f;
        SuturePit(f,baseAt,4.117f,.005f,2.086f,RawCut);
        var stand=K9Rise(f,"Gambrel",baseAt,3.934f,.099f,.346f,1.276f,.536f);
        var beam=baseAt+SZ*3.156f;
        for(int i=-1;i<=1;i+=2){
            var d=x*1.434f*i;
            SuturePit(f,baseAt+d,1.343f,.009f,2.052f,RawCut);
            On(f.Limb("Timber",baseAt+d,beam+d,.328f,CuredHide,Surface.Bark),stand);
            On(f.Limb("Brace",beam+d-SZ*.743f,beam+d*.53f,.158f,BlackIron,Surface.Bronze),stand);
            On(f.Limb("Spike",beam+d,beam+d+SZ*.433f,.299f,MarrowTip,Surface.Ivory,kind:Shape.Cone),stand);
        }
        On(f.Limb("Rail",beam-x*1.773f,beam+x*1.773f,.254f,BlackIron,Surface.Bronze),stand);
        var hook=On(f.Hub("Hook",beam),stand);hook.Hinge=x;
        hook.Turn.AddRange([(.409f,-14),(.591f,11),(.796f,-48),(1.081f,28),(1.324f,-15),(1.616f,0)]);
        Rim(f,hook,default,x,.455f,.382f,MarrowTip);
        On(f.Limb("Shank",beam,beam-SZ*2.193f,.287f,MarrowTip,Surface.Ivory),hook);
        On(f.Ovoid("Haunch",beam-SZ*1.421f,SZ,1.139f,1.597f,new Color("951c29"),Surface.Folio),hook);
        for(int j=0;j<3;j++)Rim(f,hook,-SZ*(1.111f+j*.291f),SZ,1.017f,.093f,MarrowTip);
        var slap=beam-SZ*1.443f;
        RunningLine(f,(t,u)=>hand().Lerp(slap,u*Ease(t,.392f,.576f)*(1-Ease(t,.614f,.779f))),
            10,.182f,HotEdge,.359f,.791f,true);
        Brief(f.Light("Slap",slap,2.939f,HotEdge,Surface.Starburst,.883f),.588f,.236f);
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m);
            var arc=HcBend(beam-SZ*1.391f-face*.959f,foot+SZ*.141f,x*(m==c.Marks[0]?1.296f:-1.296f));
            HcWake(f,"Brine",arc,.679f,.371f,14,.956f,RawCut,HotEdge);
            var slug=HcRide(f,"Brine shot",arc,.668f,.679f,.371f);
            var pearl=On(f.Ovoid("Blood",arc(0),SZ,.543f,.474f,RawCut,Surface.Plasma),slug);
            HcGrow(pearl,.688f,.072f,1.092f,.067f);
            var arcLight=On(f.Light("Highlight",arc(0),1.397f,HotEdge,Surface.Spark,.839f),slug);
            Brief(arcLight,.672f,.496f);
            var spot=Brief(f.Floor("Meat bait",foot+SZ*.084f,3.743f,RawCut,Surface.Wave,.989f),1.034f,.831f);
            spot.GrowFrom=.267f;
            HcBurst(c,HcWorld(m,.29f),1.05f,3.847f,8);
            if(SutureStudy?.Success!=true)continue;
        }
        return .653f;
    }

    float RankRake(Casting c)
    {
        c.Beats(.615f,.866f,1.661f,2.503f);
        var f=SutureSocket(c,22,2.503f,out var hand);
        var face=HcCam(c);var x=HcAcross(face);
        foreach(int m in c.Marks){
            var p=HcChest(c,m)+face*.256f;var side=m==c.Marks[0]?-x:x;
            float Grip(float t)=>Ease(t,.298f,.871f)*(1-Ease(t,1.683f,2.211f));
            Vector3 Hook(float t){
                float sweep=Ease(t,.873f,1.374f);
                float back=Ease(t,1.403f,1.728f);
                float outside=1.518f-2.098f*sweep+1.099f*back;
                var goal=p+side*outside+SZ*(.883f*(1-sweep)-.331f*back);
                return hand().Lerp(goal,Grip(t));
            }
            RunningLine(f,(t,u)=>hand().Lerp(Hook(t),u)+
                (side*.677f-SZ*(.167f+.938f*(1-Ease(t,.601f,1.168f)+Ease(t,1.608f,2.031f))))*
                MathF.Sin(u*MathF.PI)*Grip(t),21,.268f,MarrowTip,.166f,2.213f,true);
            var hook=f.Hub("Butcher hook",default);
            hook.Animate=(piece,t)=>piece.Node.Position=Hook(t);
            hook.Hinge=face;
            float d=m==c.Marks[0]?-1:1;
            hook.Turn.AddRange([(.355f,-108*d),(.879f,7*d),(1.213f,51*d),(1.563f,-44*d),(1.862f,-121*d)]);
            hook.Sizes.AddRange([(.121f,.006f),(.661f,1),(1.859f,1),(2.214f,.011f)]);
            Rim(f,hook,default,face,.409f,.449f,HotEdge);
            var a=SZ*.041f;
            for(int j=0;j<9;j++){
                float ang=j*.414f;
                var b=SZ*(.556f+.596f*MathF.Sin(ang))+side*(.512f-.512f*MathF.Cos(ang));
                On(f.Limb("Iron",a,b,.268f,j%3==0?MarrowTip:HotEdge,Surface.Bronze),hook);
                On(f.Ovoid("Knuckle",b,face,.279f,.256f,MarrowTip,Surface.Bronze),hook);
                a=b;
            }
            On(f.Limb("Barb",a,a-side*.504f-SZ*.531f,.361f,MarrowTip,Surface.Ivory,kind:Shape.Cone),hook);
            Brief(f.Light("Catch",p,3.247f,RawCut,Surface.Starburst,.823f),1.19f,.202f);
            HcBurst(c,HcWorld(m),1.2f,4.446f,9);
            if(SutureStudy?.Success==true)PlateLoss(f,c,m,1.288f,HotEdge);
            HcBurst(c,HcWorld(m,.716f),1.57f,4.697f,11);
            FuryReaction(c,m,1.57f,.071f);
        }
        var kindle=Brief(f.Light("Forge",default,2.847f,HotEdge,Surface.Accretion,.944f),.039f,2.277f);
        kindle.Animate=(p,t)=>p.Node.Position=hand();
        return .866f;
    }

    static void SutureHeal(Sculpt f,Vector3 p,Vector3 face,float at)
    {
        // Stitches of green light draw in from both sides and close.
        var x=HcAcross(face);
        for(int j=0;j<8;j++){
            var from=p+x*((j%2==0?1:-1)*(1.27f-.06f*j))+SZ*(.23f*(j-3.5f));var knot=Lit(f.Limb("Mend",from,from-x*((j%2==0?1:-1)*.34f),.09f,SewGreen,Surface.Mint),.9f);
            Brief(knot,at-.03f+.021f*j,.41f);knot.FadeOut=.13f;var mid=knot.Origin;knot.Path.AddRange([mid,mid.Lerp(p,.62f)+SZ*.21f,p.Lerp(mid,.13f)]);
        }
        Brief(f.Light("Pulse",p,3.154f,SewGreen,Surface.Corona,.788f),at-.047f,.599f);
    }

    float RunningKnot(Casting c)
    {
        c.Beats(.777f,1.153f,1.79f,2.743f);
        var f=SutureSocket(c,22,2.743f,out var hand);
        var face=HcCam(c);var x=HcAcross(face);int m=c.Marks[0];
        var arm=HcChest(c,m)+x*.267f+face*.188f;
        var home=HcChest(c,c.Who.Id)+face*.851f;
        StrataShot(c,c.Centre.Lerp(c.Source,.44f),17.116f);
        if(SutureStudy is {Hurt:true} test){
            var pain=HcChest(c,test.Ally);
            Brief(f.Light("Blood loss",pain,2.41f,RawCut,Surface.Starburst,.96f),.008f,.447f);
            HcWake(f,"Claim",HcLob(pain,home,1.391f),.086f,.442f,13,.873f,RawCut,MarrowTip);
            SutureHeal(f,HcChest(c,c.Who.Id)+face*.373f,face,2.146f);
        }
        var spool=Brief(f.Light("Wax",home,2.83f,MarrowTip,Surface.Accretion,.891f),.036f,2.39f);
        spool.SpinDegreesPerSecond=269;
        float Loop(float t)=>Ease(t,.139f,1.276f)*(1-Ease(t,1.722f,2.198f));
        Vector3 Eye(float t)=>home.Lerp(arm,Loop(t))+(face*2.018f-x*.895f)*MathF.Sin(Loop(t)*MathF.PI);
        float Radius(float t)=>Ease(t,.109f,.868f)*(1-Ease(t,1.903f,2.281f))*(1.48f-1.139f*Ease(t,1.278f,1.589f));
        Vector3 Ring(float t,float u){
            float phase=u*Mathf.Tau;
            var tilt=face.Rotated(x,.321f+.998f*Ease(t,.744f,1.453f));
            return Eye(t)+x.Rotated(tilt,phase)*Radius(t);
        }
        RunningLine(f,(t,u)=>hand().Lerp(Ring(t,0),u*Ease(t,.102f,.421f)*(1-Ease(t,2.144f,2.353f)))
            -SZ*(1.237f-.991f*Ease(t,.923f,1.601f))*MathF.Sin(MathF.PI*u)*Loop(t),27,.131f,CuredHide,.083f,2.397f);
        RunningLine(f,Ring,36,.174f,MarrowTip,.102f,2.341f);
        for(int j=0;j<4;j++){
            float phase=1.571f*j;
            var knot=f.Ovoid("Wax knot",home,x,.412f,.611f,j==0?HotEdge:RawCut,Surface.Folio);
            knot.Animate=(p,t)=>p.Node.Position=Ring(t,phase/Mathf.Tau);
            knot.Sizes.AddRange([(.113f,.005f),(.512f,1),(1.773f,1),(2.276f,.005f)]);
        }
        HcBurst(c,HcWorld(m),1.6f,4.174f,8);
        Brief(f.Light("Cinch",arm,2.181f,HotEdge,Surface.Spark,.878f),1.591f,.255f);
        return 1.153f;
    }


    float WardPatch(Casting c)
    {
        c.Beats(.687f,1.141f,1.806f,2.784f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.784f);
        var face=HcCam(c);var x=HcAcross(face);int m=c.Marks[0];
        if(m==c.Who.Id)throw new InvalidDataException("Spare Skin needs another ally");
        var place=face*.631f;
        var clasp=place+SZ*1.19f;
        var home=HcChest(c,c.Who.Id);
        var route=HcBend(home,place,SZ*.617f+x*.779f);
        HcWake(f,"Eyelets",route,.024f,.488f,13,1.223f,SewGreen,MarrowTip);
        SuturePit(f,place,4.247f,.211f,2.679f,SewGreen);
        StrataShot(c,c.Centre.Lerp(c.Source,.295f),15.311f);
        foreach(int sign in new[]{-1,1}){
            var d=sign*x;
            var leather=f.Hub("Hide",place);
            var boss=place+d*.481f+SZ*1.156f;
            var pad=On(f.Ovoid("Stretched hide",boss,face,1.755f,.692f,CuredHide,Surface.Folio),leather);
            pad.Animate=(p,_)=>p.Node.Basis=Basis.FromScale(new Vector3(1,1,1.238f))*p.Node.Basis;
            for(int h=0;h<6;h++){
                var stitch=place+d*.633f+SZ*(.562f+.243f*h)+face*.339f;
                On(f.Limb("Hem",stitch-d*.119f,stitch+d*.119f+SZ*.069f,.081f,MarrowTip,Surface.Ivory),leather);
            }
            leather.Animate=(p,t)=>{
                float lift=Ease(t,.364f,.871f)*(1-Ease(t,1.876f,2.414f));
                p.Node.Position=place+d*(.457f*(1-Ease(t,1.086f,1.578f)))-SZ*2.665f*(1-lift);
            };
            leather.Hinge=face;
            leather.Turn.AddRange([(.378f,sign*19),(.916f,sign*13),(1.578f,0),(1.868f,0),(2.317f,-34*sign)]);
            for(int i=0;i<7;i++){
                float z=.211f+i*.299f;
                var a=place+SZ*z+d*.074f;
                var b=a+d*(.992f-.041f*(i-3)*(i-3));
                On(f.Limb("Tanned strip",a,b,.414f,new Color("753022"),Surface.Folio),leather);
                On(f.Ovoid("Rivet",b+face*.148f,face,.196f,.195f,MarrowTip,Surface.Bronze),leather);
            }
            for(int j=0;j<5;j++){
                var a=clasp+SZ*((j-2)*.301f)+face*.456f;
                int index=j;
                RunningLine(f,(t,u)=>StitchUsingIndex(t,u,index),3,.109f,MarrowTip,.867f+j*.116f,1.962f);
                Vector3 StitchUsingIndex(float t,float u,int i){
                    float s=Ease(t,.871f+i*.116f,.992f+i*.116f);
                    float w=.237f+.571f*(1-Ease(t,1.093f,1.592f));
                    return a+d*w*(1-2*u*s)+SZ*.279f*sign*(.5f-u*s);
                }
            }
        }
        var mark=clasp+face*.737f;
        WardShell(f,c,c.Who.Id,SewGreen,1.602f,2.7f);
        RunningLine(f,(t,u)=>home.Lerp(mark,u*Ease(t,1.596f,1.784f)*(1-Ease(t,2.281f,2.568f)))+SZ*.667f*MathF.Sin(u*MathF.PI),
            23,.118f,SewGreen,1.604f,2.564f);
        Brief(f.Light("Seal",clasp,3.371f,SewGreen,Surface.Starburst,.733f),1.593f,.812f);
        return 1.141f;
    }

    float BellyShout(Casting c)
    {
        c.Beats(.767f,1.118f,1.809f,2.781f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.781f);
        var face=HcCam(c);var x=HcAcross(face);
        var belly=HcChest(c,c.Who.Id);
        var center=belly.Lerp(SZ*1.962f,.253f)+SZ*.369f+face*.349f;
        var root=center with{Z=.076f};
        StrataShot(c,c.Centre.Lerp(c.Source,.492f),16.444f);
        Brief(f.Light("Hunger",belly,3.823f,HotEdge,Surface.Accretion,.878f),.016f,2.61f).SpinDegreesPerSecond=117;
        Rift(f,root,4.716f,.136f,2.617f,RawCut);
        // Smoke carries the mouth from belly to shadow. Ash streams along
        // the outside of each cheek so the center stays clear for the cry.
        Vector3 Maw(float t)=>belly.Lerp(center,Ease(t,.095f,.674f)*(1-Ease(t,1.917f,2.361f)));
        for(int i=0;i<18;i++){
            float u=i/17f;
            var ember=Brief(f.Light("Blood mist",belly,1.421f+.733f*u,i%3==0?HotEdge:RawCut,Surface.Smoke,.42f),.052f+u*.074f,2.441f-u*.186f,.131f);
            ember.Blend=Blend.Alpha;
            ember.SpinDegreesPerSecond=94+i*3;
            ember.Animate=(p,s)=>{
                float t=s+p.StartAt;
                float pulse=Ease(t,.076f,.711f)*(1-Ease(t,1.747f,2.367f));
                var place=Maw(t)+(x*1.145f-face*.367f)*pulse;
                var tendril=(SZ*MathF.Sin(u*8.82f+t*5.18f)*.652f-face*.611f)*MathF.Sin(u*MathF.PI);
                p.Node.Position=belly.Lerp(place,u)+tendril*pulse;
            };
        }
        var mask=f.Hub("Rib cage",center);
        for(int d=-1;d<=1;d+=2){
            var cheek=center+x*d*1.33f;
            On(f.Ovoid("Socket",cheek,face,1.156f,1.277f,RawCut,Surface.Runestone),mask);
            for(int j=-1;j<=1;j++){
                var p=cheek+SZ*j*.284f;
                On(f.Limb("Horn",p,p+x*d*.721f+SZ*.42f,.294f,HotEdge,Surface.Bronze,kind:Shape.Cone),mask);
            }
        }
        mask.Animate=(p,t)=>p.Node.Position=Maw(t);
        mask.Sizes.AddRange([(.111f,.009f),(.716f,.919f),(1.204f,1.095f),(1.762f,1),(2.397f,.007f)]);
        var voidMouth=On(f.Ovoid("Throat",center,face,2.517f,.762f,new Color("311425"),Surface.Plasma),mask);
        voidMouth.Sizes.AddRange([(.391f,.166f),(1.041f,.924f),(1.683f,.898f),(1.927f,.141f)]);
        for(int sign=-1;sign<=1;sign+=2){
            var jaw=On(f.Hub("Ribs",center),mask);
            jaw.Path.AddRange([center,center+SZ*sign*1.095f,center+SZ*sign*.914f,center]);
            jaw.PathAt.AddRange([.509f,1.107f,1.651f,1.939f]);
            for(int j=-4;j<=4;j++){
                float u=j/4f;
                var a=center+x*u*1.425f+SZ*sign*(.343f-u*u*.369f)+face*(.624f-u*u*.449f);
                var bone=a+SZ*sign*(.367f-.163f*MathF.Abs(u));
                On(f.Ovoid("Gum",a,face,.667f,.661f,RawCut,Surface.Runestone),jaw);
                On(f.Limb("Rib",bone,bone+SZ*.462f*sign+x*.419f*u,.294f,CuredHide,Surface.Bronze,kind:Shape.Cone),jaw);
                var tip=a+face*.217f;
                On(f.Limb("Ivory",tip,tip+face*.159f-SZ*sign*(.383f+.212f*(j%2==0?1:0)+.258f*u*u),.382f,
                    MarrowTip,Surface.Ivory,kind:Shape.Cone),jaw);
            }
        }
        Brief(On(f.Light("Roar",center+face*.826f,5.221f,HotEdge,Surface.Corona,.896f),mask),.879f,.749f);
        foreach(int m in c.Marks){
            var p=HcChest(c,m);
            var dir=(p-center).Normalized();
            var path=HcBend(center,p,x*(m==c.Marks[0]?-.438f:.438f));
            for(int j=0;j<4;j++){
                float at=1.099f+.064f*j;
                var carrier=HcRide(f,"Howl",path,at,at+.008f,1.6f-at);
                var ring=On(f.Add("Echo",Shape.Torus,center,2.191f,2.191f,j%2==0?HotEdge:MarrowTip,Surface.Mint,Aim(dir)),carrier);
                ring.Thickness=.097f;
                HcGrow(ring,at,.234f,1.689f,.096f);
            }
            HcBurst(c,HcWorld(m),1.6f,4.391f,9);
        }
        WardShell(f,c,c.Who.Id,MarrowTip,1.836f,2.7f);
        return 1.118f;
    }

    float SeamRiposte(Casting c)
    {
        if(SutureStudy is not {Trigger:true} test)return 0;
        c.Beats(.701f,1.123f,1.748f,2.766f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.766f);
        var face=HcCam(c);var x=HcAcross(face);int m=c.Marks[0];
        var wound=HcChest(c,c.Who.Id)+face*.765f;
        var source=HcChest(c,m);
        var signo=HcChest(c,c.Who.Id)+face*.414f;
        StrataShot(c,c.Centre.Lerp(c.Source,.523f),17.82f);
        HcWake(f,"Crit",HcLob(source,wound,.533f),.007f,.287f,16,1.357f,RawCut,HotEdge);
        FuryReaction(c,c.Who.Id,.303f,.087f);
        Brief(f.Light("Wound",wound,3.572f,RawCut,Surface.Starburst,.942f),.281f,.312f);
        foreach(int d in new[]{1,-1}){
            var a=wound+x*d*.439f;
            Scored(f,"Torn",[a-SZ*.711f,a-x*d*.179f,a+SZ*.771f],.179f,RawCut,.296f,.114f,1.871f);
        }
        var axisOut=(source-wound).Normalized();
        var launch=wound+axisOut*2.381f+SZ*.533f;
        Brief(f.Light("Temper",wound,2.717f,HotEdge,Surface.Accretion,.874f),.353f,.581f);
        Brief(f.Light("Melt",wound,2.993f,MarrowTip,Surface.Corona,.722f),1.842f,.439f);
        Vector3 Point(float t){
            var a=wound.Lerp(launch,Ease(t,.398f,.792f));
            float fire=Ease(t,1.121f,1.603f);
            float back=Ease(t,1.647f,2.144f);
            return a.Lerp(source,fire).Lerp(wound,back)+SZ*(.968f*MathF.Sin(fire*MathF.PI)-.793f*MathF.Sin(back*MathF.PI));
        }
        // Aim along the same axis as the extending thread.
        var needle=f.Hub("Needle",default);
        needle.Animate=(p,t)=>p.Node.Position=Point(t);
        needle.Sizes.AddRange([(.396f,.007f),(.792f,1),(1.939f,1),(2.162f,.006f)]);
        On(f.Limb("Bodkin",-axisOut*1.862f,default,.287f,MarrowTip,Surface.Ivory,kind:Shape.Cone),needle);
        Rim(f,needle,-axisOut*2.004f,face,.361f,.354f,HotEdge);
        RunningLine(f,(t,u)=>{
            float size=Ease(t,.396f,.792f)*(1-Ease(t,1.939f,2.162f));
            var end=Point(t)-axisOut*size*2.001f;
            return wound.Lerp(end,u)+(SZ*MathF.Sin(9*u+7*t)*.441f+face*.591f)*MathF.Sin(u*MathF.PI)*size;
        },32,.133f,RawCut,.421f,2.169f);
        HcBurst(c,HcWorld(m),1.6f,4.176f,9);
        HcWake(f,"Draw",HcLob(source,wound,-.794f),1.659f,.463f,19,1.318f,RawCut,MarrowTip);
        for(int j=0;j<4;j++){
            var a=wound+SZ*(j*.369f-.617f)+face*.16f;
            foreach(int d in new[]{1,-1})
                Scored(f,"Suture",[a+x*.464f+SZ*.146f*d,a-x*.464f-SZ*.145f*d],.106f,MarrowTip,1.96f+.079f*j,.082f,.478f);
        }
        SutureHeal(f,signo,face,2.159f);
        return 1.123f;
    }
}
