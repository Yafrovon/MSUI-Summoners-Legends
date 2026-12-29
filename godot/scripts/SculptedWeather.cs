using Godot;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;
public partial class Valley
{
    // Preview outcomes are supplied by the tour, never rolled during rendering.
    public sealed record WeatherCase(int High,int Lowest,int? Weak,bool Trigger,bool Success,bool Awakened);
    public WeatherCase? WeatherStudy;

    void WeatherSlow(Casting c,Sculpt f,int m,float start)
    {
        var p=HcFoot(c,m)+SZ*.116f;
        var cold=new Color("83defd");
        for(int j=0;j<3;j++){
            var a=SX.Rotated(SZ,Mathf.Tau*j/3);
            var arc=Brief(f.Streak("Brake",p+a,p+a*.49f+SZ*.81f,.574f,cold,.971f,Surface.Slipstream),start+.031f*j,.661f);
            arc.Travel=-a*.327f;
        }
        var whirl=Brief(f.Floor("Slow",p,3.251f,cold,Surface.Accretion,.951f),start,.769f,.784f);
        whirl.SpinDegreesPerSecond=-104;whirl.Natural=true;
        var waist=HcChest(c,m)+HcCam(c)*.728f;
        var frost=Brief(f.Add("Brake ring",Shape.Torus,waist,.816f,.816f,cold,Surface.Plain,default,.95f),start,.764f,1.183f);
        frost.Thickness=.086f;frost.Travel=-SZ*.558f;frost.Natural=true;
    }

    float QuietEye(Casting c)
    {
        c.Beats(.51f,.757f,1.234f,2.19f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var (hand,d,left)=HcFrame(c);
        var pearl=new Color("ffefb1");var slate=new Color("665677");
        var eye=SZ*1.29f;var wind=HcBend(hand,eye,left*1.27f+SZ*.41f);
        HcCharge(f,c,hand,slate,pearl,.326f);
        HcWake(f,"Whistle",wind,.042f,.261f,13,1.246f,pearl,slate);
        Brief(f.Light("Air",eye,3.39f,pearl,Surface.Corona,.73f),.196f,.657f,.01f);
        var turbine=f.Hub("Still air",eye);
        turbine.Sizes.AddRange([(0,.001f),(.231f,.001f),(.515f,.89f),(.757f,.91f),(1.056f,1.21f),(1.426f,1.38f)]);
        turbine.Animate=(part,t)=>{
            float angle=MathF.Pow(Ease(t,.207f,1.053f),1.5f)*9.23f;
            var size=part.Node.Scale;
            part.Node.Basis=new Basis(SZ,angle);
            part.Node.Scale=size;
        };
        for(int i=0;i<6;i++){
            float a=i*Mathf.Tau/6;
            Vector3 Vane(int j)=>eye+SX.Rotated(SZ,a+.163f*j)*(.72f+.194f*j)+SZ*(.042f*j);
            for(int j=0;j<8;j++){
                var v=Vane(j); var w=Vane(j+1);
                var rim=On(f.Limb("Wind blade",v,w,.238f-.019f*j,j<3?pearl:slate,Surface.Mint),turbine);
                Brief(rim,.242f+.019f*j,1.12f).FadeOut=.284f;
                rim.Path.AddRange([v,v,v+(w-v)*1.76f]);
                rim.PathAt.AddRange([0,.851f,.997f]);
                var gust=On(f.Streak("Wake",v,w,.781f,pearl,.71f,Surface.Slipstream),turbine);
                Brief(gust,.264f+.021f*j,1.114f,.876f).Travel=(v-eye)*.19f;
            }
        }
        var calm=Brief(f.Floor("Silence",SZ*.113f,2.24f*c.Spread,pearl,Surface.Wave,.874f),.752f,.943f,.092f);
        calm.GrowTo=1.29f;
        foreach(int m in c.Marks){
            var p=HcChest(c,m);
            var air=Brief(f.Streak("Pressure",eye,p,1.33f,pearl,.962f,Surface.Slipstream),.811f,.517f,.098f);
            air.Travel=(p-eye)*.18f;
            Brief(f.Light("Stop",p,2.712f,pearl,Surface.Spark,.912f),1.018f,.286f);
            HcBurst(c,HcWorld(m),1.05f,1.063f,5);
            if(WeatherStudy?.Weak==m){
                for(int j=0;j<2;j++){
                    float start=j==0?.066f:1.172f;
                }
            }
        }
        f.Lasts(2.19f);
        return .301f;
    }

    // The fire front travels on a curved sheet. The eclipse uses an upright
    // sail so a pressure wave at the feet and a tear overhead read separately.
    static void WeatherFront(Sculpt f,int mode,Func<float,float,Vector3> point,Func<float,Transform3D> move)
    {
        using var st=new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);
        for(int j=0;j<=24;j++)for(int i=0;i<=40;i++){
            float u=i/40f,v=j/24f;
            st.SetUV(new Vector2(u,v));st.AddVertex(point(u,v));
            if(i*j==0)continue;
            int k=j*41+i;
            st.AddIndex(k-42);st.AddIndex(k-1);st.AddIndex(k);
            st.AddIndex(k-42);st.AddIndex(k);st.AddIndex(k-41);
        }
        var sheet=st.Commit();
        var haze=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/weather_front.gdshader")}.Worn();
        haze.SetShaderParameter("front",mode);
        var node=new MeshInstance3D{Mesh=sheet,MaterialOverride=haze,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
        f.Frame.AddChild(node);
        f.TreeExiting+=()=>{sheet.Dispose();haze.Dispose();};
        f.Rig=(_,t)=>{node.Transform=move(t);haze.SetShaderParameter("age",t);};
    }

    static void Discharge(Sculpt f,Vector3 a,Vector3 b,Vector3 x,float start,float span,Color tint,float width,int seed)
    {
        Vector3 last=a;
        for(int j=1;j<=9;j++){
            float u=j/9f;
            var next=a.Lerp(b,u)+x*(.426f*MathF.Sin(j*2.68f+seed)*Crest(u));
            float t=start+.0037f*j;
            var core=Brief(f.Limb("Channel",last,next,width,Colors.White,Surface.Plain,.988f),t,span,.406f);
            core.Blend=Blend.Additive;
            Brief(f.Streak("Arc light",last,next,width*5.42f,tint,.924f),t,span*1.17f);
            if(j is 3 or 6){
                var tip=next+(b-a)*.18f+x*(j==3?.773f:-.691f);
                Brief(f.Limb("Fork",next,tip,width*.672f,tint,Surface.Mint,.94f,Shape.Cone),t+.023f,span*.78f);
            }
            last=next;
        }
    }

    float ThunderRoll(Casting c)
    {
        c.Beats(.696f,1.019f,1.799f,2.817f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var (hand,d,side)=HcFrame(c);var face=HcCam(c);
        var hot=new Color("fff49a");var coal=new Color("60272a");var fire=new Color("ff6312");
        var start=hand+d*1.889f+SZ*.386f;
        var end=SZ*1.553f;
        FurnaceShot(c,c.Centre.Lerp(c.Source,.228f),10.37f,15.47f,1.188f,.826f);
        HcCharge(f,c,hand,fire,hot,.614f);
        HcWake(f,"Ignition",HcBend(hand,start,SZ*.457f),.046f,.234f,12,1.74f,hot,fire);
        Vector3 Roll(float t)=>start.Lerp(end,Ease(t,1.017f,1.677f))+d*(3.396f*Ease(t,1.596f,2.166f));
        float half=c.Spread+.325f;
        WeatherFront(f,0,(u,v)=>{
            float angle=v*6.12f;
            return side*((u*2-1)*half)+(d*MathF.Sin(angle)+SZ*MathF.Cos(angle))*(1.46f+.186f*MathF.Cos(15*u+2*angle));
        },t=>new Transform3D(Basis.Identity.Scaled(Vector3.One*Math.Max(.001f,Ease(t,.146f,.667f))),Roll(t)));
        var axle=HcTour(f,"Fire whirl",Roll,0,2.51f);
        HcSpin(axle,side,8.77f);
        HcLamp(axle,c,fire,8.52f,4.871f,.226f,2.299f);
        for(int j=-5;j<=5;j++){
            var p=start+side*(half*j*.153f);
            var r=SZ.Rotated(side,j*2.413f);
            float t=.173f+Math.Abs(j)*.078f;
            var gas=On(f.Light("Boil",p+r*1.02f,2.693f,fire,Surface.Flame,.831f),axle);
            Brief(gas,t,1.771f-t,.003f);
            var clinker=On(f.Ovoid("Ember",p+r*1.163f,side,.491f,1.297f,coal,Surface.Plasma,.822f),axle);
            Brief(clinker,t+.094f,1.836f-t,.013f);
            var tail=Brief(f.Light("Scorch",end+side*(half*j*.148f)-SZ*1.127f,2.213f,fire,Surface.Flame,.93f),1.572f,.854f,.081f);
            tail.Travel=d*(1.96f+MathF.Cos(j*2.1f))+SZ*.857f;
            tail.Sparks=(hot,9,2.196f,1.2f);
        }
        for(int j=0;j<5;j++){
            float t=.614f+.173f*j;
            var p=Roll(t);
            Discharge(f,p-side*(1.049f+.31f*j),p+side*2.292f+SZ*.741f,SZ,t,.133f,hot,.086f,j);
        }
        foreach(int m in c.Marks){
            var p=HcChest(c,m);
            Discharge(f,p-d*1.55f+SZ*1.419f,p,side,1.565f,.286f,hot,.148f,4);
            HcBurst(c,HcWorld(m),1.6f,1.481f,9);
            Brief(f.Floor("Heat",HcFoot(c,m)+SZ*.157f,4.992f,fire,Surface.Fracture,.904f),1.532f,1.017f,.198f);
        }
        var home=HcChest(c,c.Who.Id);
        HcWake(f,"Draft",HcBend(end,home,face*1.711f),1.608f,.364f,16,1.195f,hot,fire);
        f.Lasts(2.817f);
        return 1.019f;
    }

    float StormAnvil(Casting c)
    {
        c.Beats(.715f,1.217f,1.768f,2.76f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        int m=c.Marks[0];var p=HcChest(c,m);
        var (hand,d,_)=HcFrame(c);var face=HcCam(c);var x=SZ.Cross(face);
        var ink=new Color("252342");var dusk=new Color("637ea6");var arc=new Color("7ad6ff");
        var roof=p+SZ*3.31f-face*.436f;
        FurnaceShot(c,Places[m],6.27f,12.918f,2.639f,.457f);
        HcCharge(f,c,hand,arc,dusk,.386f);
        var rise=HcBend(hand,roof,SZ*1.416f+face*1.53f);
        HcWake(f,"Climbing leader",rise,.06f,.331f,19,1.393f,arc,dusk);
        var lead=HcRide(f,"Fireball",rise,0,.062f,.329f);
        Brief(On(f.Light("Current",hand,2.64f,arc,Surface.Spark,.974f),lead),.031f,.624f,.05f);
        HcLamp(lead,c,arc,5.463f,3.211f,.095f,.682f);
        for(int j=0;j<32;j++){
            float z=(j%3)*.303f;float u=MathF.Sqrt((j+.5f)/32);
            var r=x.Rotated(SZ,j*2.4f);
            var q=roof+r*2.159f*u+SZ*(z-.149f*u);
            float t=.252f+.529f*u;
            var shade=j%3==1?dusk:ink;
            var cloud=Brief(f.Light("Billow",q,3.061f-u*.639f,shade,Surface.Smoke,.982f),t,2.47f-t-.29f*u,.021f);
            cloud.Blend=Blend.Alpha;cloud.SpinDegreesPerSecond=34+11*(j%3);
            cloud.Path.AddRange([roof,q,q+SZ*.133f,q+r*1.496f+SZ*.381f]);
            cloud.PathAt.AddRange([0,.238f,1.56f-t,2.47f-t-.29f*u]);
            float rain=.855f+(j%9)*.086f;
            for(int k=0;k<2;k++){
                var a=q+face*(.219f*k);
                var drop=Brief(f.Limb("Rain",a,a-SZ*(.566f+.148f*k),.036f,arc,Surface.Plain,.733f),rain+k*.608f,.428f);
                drop.Travel=-SZ*3.726f-d*.37f;
            }
        }
        for(int j=0;j<3;j++){
            float t=.69f+j*.229f;
            Discharge(f,roof-x*1.81f,roof+x*1.977f+SZ*.312f,SZ,t,.123f,arc,.081f,j);
            Brief(f.Light("Cloud pulse",roof,5.873f,arc,Surface.Spark,.857f),t,.172f);
        }
        var meet=p+SZ*.983f+x*.338f;
        Discharge(f,roof,meet,x,1.302f,.353f,arc,.122f,2);
        Discharge(f,p,meet,x,1.471f,.227f,arc,.072f,3);
        Discharge(f,roof,p,x,1.559f,.284f,arc,.284f,1);
        HcBurst(c,HcWorld(m),1.6f,1.623f,12);
        Brief(f.Light("Return stroke",p,5.284f,arc,Surface.Starburst,.996f),1.575f,.269f).Sparks=(arc,62,3.24f,1.56f);
        var foot=HcFoot(c,m)+SZ*.144f;
        Brief(f.Floor("Fulgurite",foot,4.636f,ink,Surface.Fracture,.989f),1.542f,1.184f,.196f).Blend=Blend.Alpha;
        Brief(f.Floor("Flood",foot,4.84f,arc,Surface.Wave,.87f),1.682f,.927f,.137f);
        var bar=HcChest(c,m)+face*.35f;
        for(int j=-2;j<=2;j++){
            var q=bar+(x*MathF.Cos(j*1.2566f)+face*MathF.Sin(j*1.2566f))*1.12f+SZ*(.16f*j);
            var pip=Brief(f.Limb("Charge",q-SZ*.19f,q+SZ*.19f,.27f,arc,Surface.Mint),.584f+.054f*(j+2),1.62f);
            pip.Path.AddRange([q,q,foot+x*(.311f*j)]);
            float at=1.677f-.584f-.054f*(j+2)-.036f*j;
            pip.PathAt.AddRange([0,at,at+.246f]);
        }
        return .321f;
    }

    float WindRunner(Casting c)
    {
        c.Beats(.799f,1.043f,1.73f,2.71f);
        if(WeatherStudy is not {Trigger:true} data)return 0;
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var (hand,d,side)=HcFrame(c);var face=HcCam(c);
        var mint=new Color("adffcb");var shade=new Color("177968");var edge=new Color("fff9b5");
        int m=data.High;
        var p=HcChest(c,m);
        Play(c.Who.Id,"AttackUnarmed",1.54f,.043f);
        var idle=CreateTween();idle.TweenInterval(c.Clock.Real(1.296f));idle.TweenCallback(Callable.From(()=>Play(c.Who.Id,"Stand")));
        var launch=hand+d*1.776f+face*.66f;
        HcWake(f,"Exhale",HcBend(hand,launch,face*.931f),.238f,.292f,13,1.33f,edge,shade);
        Vector3 Track(float t){
            float u=Ease(t,1.043f,1.714f);
            return launch.Lerp(p+d*.431f,u)+face*(1.14f*Crest(u))+SZ*(.74f*Crest(u)-.216f*Crest((t-.693f)/.37f))+d*Ease(t,1.656f,2.101f)*1.81f;
        }
        var wolf=HcTour(f,"Running wind",Track,0,2.278f);
        wolf.Sizes.AddRange([(0,.001f),(.321f,.001f),(.823f,1),(1.165f,1.1f),(1.604f,.977f),(1.972f,.731f)]);
        wolf.Hinge=side;
        wolf.Turn.AddRange([(0,0),(.815f,0),(1.03f,11),(1.236f,-16),(1.49f,12),(1.663f,4)]);
        HcLamp(wolf,c,mint,6.373f,3.316f,.416f,1.826f);
        void Fur(Piece part,int j=0){
            var line=On(part,wolf);
            Brief(line,.34f+j*.029f,1.574f-j*.041f,.981f).FadeOut=.32f;
            line.Blend=Blend.Alpha;
        }
        Fur(f.Ovoid("Chest",launch,d,.912f,2.626f,shade,Surface.Plasma,.972f));
        Fur(f.Ovoid("Belly",launch-d*.334f-SZ*.184f,d,.526f,1.477f,mint,Surface.Mint,.944f),3);
        var head=launch+d*1.18f+SZ*.601f;
        Fur(f.Limb("Ruff",launch+d*.511f,head,.938f,shade,Surface.Plasma,.955f),2);
        Fur(f.Ovoid("Head",head,d,.743f,.982f,mint,Surface.Mint,.89f),4);
        Fur(f.Limb("Snout",head,head+d*.812f-SZ*.17f,.532f,mint,Surface.Plasma,.968f,Shape.Cone),5);
        foreach(int k in new[]{1,-1}){
            var ear=head+side*.225f*k-d*.184f+SZ*.224f;
            Fur(f.Limb("Ear",ear,ear+SZ*.573f-d*.151f,.342f,shade,Surface.Mint,.98f,Shape.Cone),6);
            Fur(f.Ovoid("Eye",head+side*k*.303f+d*.172f,SZ,.157f,.144f,edge,Surface.Mint),7);
            foreach(int a in new[]{-1,1}){
                var hip=launch+d*(a*.749f)+side*.237f*k;
                var leg=On(f.Hub("Stride",hip),wolf);leg.Hinge=side;
                leg.Turn.AddRange([(0,0),(.51f,0),(.783f,k*41),(.984f,-k*32),(1.236f,-a*56),(1.499f,k*33),(1.711f,-k*37)]);
                var knee=hip-SZ*.421f+d*a*.226f;
                var paw=knee-SZ*.531f-d*a*.163f;
                Brief(On(f.Limb("Thigh",hip,knee,.416f,shade,Surface.Plasma,.96f),leg),.461f,1.323f).FadeOut=.235f;
                Brief(On(f.Limb("Shin",knee,paw,.215f,mint,Surface.Mint,.93f),leg),.519f,1.29f).FadeOut=.25f;
                Brief(On(f.Ovoid("Foot",paw+d*.121f,d,.241f,.406f,edge,Surface.Mint,.93f),leg),.547f,1.244f).FadeOut=.24f;
            }
        }
        for(int i=0;i<11;i++){
            var a=head+side*(.366f*MathF.Cos(i*2.37f))+SZ*(.361f*MathF.Sin(i*2.37f));
            var b=a-d*(3.348f+.61f*MathF.Cos(i*1.13f))+SZ*.499f;
            Fur(f.Streak("Mane",a,b,.514f,i%2==0?edge:mint,.825f,Surface.Slipstream),i%5+1);
        }
        HcWake(f,"Low rush",u=>Track(1.043f+.565f*u)-SZ*.516f,1.043f,.565f,23,1.482f,mint,shade);
        HcBurst(c,HcWorld(m),1.6f,1.372f,8);
        Brief(f.Light("Shoulder",p,3.752f,edge,Surface.Starburst,.932f),1.56f,.281f);
        for(int j=0;j<13;j++){
            var q=p+side*((j-6)*.13f)+SZ*(.628f*MathF.Sin(j*1.63f));
            var gust=Brief(f.Streak("Release",q,q+d*1.902f,.774f,mint,.883f,Surface.Slipstream),1.601f+.016f*j,.641f);
            gust.Travel=d*1.71f+side*(.337f*(j-6))+SZ*.48f;
        }
        f.Lasts(2.71f);
        return 1.043f;
    }

    float SolarSquall(Casting c)
    {
        c.Beats(.745f,1.156f,2.047f,2.856f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var (hand,d,side)=HcFrame(c);var face=HcCam(c);var x=SZ.Cross(face);
        var gold=new Color("ffc348");var white=new Color("fff9d0");var fire=new Color("ff7414");
        int chosen=WeatherStudy?.High??c.Marks[0];
        var p=HcChest(c,chosen);
        var sun=face*.571f+x*.243f+SZ*(c.K<.99f?3.661f:4.968f);
        FurnaceShot(c,c.Centre,7.471f,14.18f,2.65f,.663f);
        HcCharge(f,c,hand,gold,white,.401f);
        var shot=HcBend(hand,sun,SZ*1.688f);
        HcWake(f,"Dawn",shot,.053f,.391f,17,1.461f,white,gold);
        for(int j=-2;j<=2;j++){
            var a=HcCrown(c,chosen)+x*j*.283f+SZ*.118f;
            Brief(f.Limb("Lead",a,a+SZ*.432f,.211f,gold,Surface.Mint),.032f+.061f*(j+2),1.278f,.068f);
        }
        Brief(f.Light("Dawn",sun,5.119f,white,Surface.Spark,.982f),.283f,.961f,.011f);
        var disc=f.Hub("Sun",sun);
        disc.Sizes.AddRange([(0,.001f),(.362f,.001f),(.773f,.841f),(.988f,.75f),(1.536f,.908f),(1.671f,.882f),(1.942f,.006f)]);
        HcSpin(disc,face,2.417f);
        HcLamp(disc,c,gold,9.83f,5.331f,.388f,1.946f);
        On(f.Ovoid("Photosphere",sun,face,2.361f,1.613f,gold,Surface.Mint),disc);
        On(f.Light("Glare",sun+face*.731f,3.341f,white,Surface.Spark,.893f),disc);
        for(int j=0;j<15;j++){
            var a=SZ.Rotated(face,j*Mathf.Tau/15);
            var b=SZ.Rotated(face,(j+.89f)*Mathf.Tau/15);
            var r=sun+a*1.116f;var crown=sun+b*(1.832f+.324f*(j%2));
            var plume=On(f.Hub("Flare",r),disc);
            plume.Hinge=face;
            plume.Turn.AddRange([(0,0),(.443f+.024f*j,0),(1.162f,-24),(1.612f,-9),(1.89f,47)]);
            On(f.Limb("Ray",r,crown,.371f,fire,Surface.Mint,kind:Shape.Cone),plume);
            On(f.Streak("Filament",r,crown,.71f,white,.945f,Surface.Slipstream),plume);
        }
        foreach(int m in c.Marks){
            var to=HcChest(c,m);
            for(int j=-3;j<=3;j++){
                var q=sun+x*(.126f*j);
                var at=to+x*j*.423f;
                var beam=Brief(f.Streak("Light fan",q,at,.981f,j%2==0?gold:white,.919f,Surface.Slipstream),1.165f+.037f*Math.Abs(j),.648f,.05f);
                beam.UvScroll=new(0,3.763f);
                var knot=Brief(f.Light("Glint",q,1.354f,white,Surface.Spark,.941f),1.169f+.028f*Math.Abs(j),.521f);
                knot.Path.AddRange([q,at,at]);knot.PathAt.AddRange([0,1.593f-knot.StartAt,.52f]);
            }
            HcBurst(c,HcWorld(m),1.6f,1.236f,7);
            Brief(f.Light("Sear",to,3.181f,white,Surface.Starburst,.943f),1.561f,.246f);
            Brief(f.Floor("Scorch",HcFoot(c,m)+SZ*.121f,3.453f,fire,Surface.Fracture,.866f),1.568f,.929f);
        }
        var path=HcBend(sun,p,SZ*.229f);
        var lance=HcRide(f,"Concentration",path,0,1.699f,.271f,d);
        lance.Sizes.AddRange([(0,.001f),(1.681f,.001f),(1.776f,1),(1.97f,.883f),(2.083f,.001f)]);
        On(f.Limb("Shaft",sun-d*3.31f,sun,.616f,white,Surface.Mint,kind:Shape.Cone),lance);
        On(f.Light("Focus",sun,2.737f,white,Surface.Spark,.959f),lance);
        HcWake(f,"Solar wind",path,1.699f,.271f,11,.951f,white,gold);
        Brief(f.Light("Second strike",p,3.687f,gold,Surface.Starburst,.992f),1.946f,.293f).Sparks=(gold,47,2.694f,1.281f);
        HcBurst(c,HcWorld(chosen),1.97f,.873f,4);
        if(WeatherStudy is {Awakened:true,Success:true} result){
            var death=Figures[chosen].CreateTween();
            death.TweenInterval(c.Clock.Real(1.97f));
            death.TweenCallback(Callable.From(()=>Fall(chosen,(int)MathF.Round(1/c.K))));
            Quake(c,1.97f,.097f,.129f);
            var ally=HcChest(c,result.Lowest);
            HcWake(f,"Return",HcBend(p,ally,x*1.272f+SZ*1.474f),2.017f,.289f,15,1.134f,gold,fire);
        }else FuryReaction(c,chosen,1.97f,.097f);
        f.Lasts(2.983f);
        return 1.156f;
    }

    float BlackSky(Casting c)
    {
        c.Beats(.789f,1.079f,1.739f,2.809f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var (hand,d,side)=HcFrame(c);var face=HcCam(c);var x=SZ.Cross(face);
        var dark=new Color("100e21");var purple=new Color("923fff");var pale=new Color("eabfff");
        var moon=SZ*(c.K<.99f?3.273f:4.043f)-face*.267f;float half=c.Spread+1.786f;
        FurnaceShot(c,c.Centre,6.961f,13.16f,2.638f,.592f);
        HcCharge(f,c,hand,purple,dark,.52f);
        HcWake(f,"Umbra",HcBend(hand,moon,SZ*1.128f-x*1.416f),.046f,.457f,22,1.993f,purple,dark);
        var shadow=Brief(f.Floor("Night",SZ*.126f,half*2.42f,dark,Surface.Veil,.961f),.092f,2.43f,.011f);
        shadow.Blend=Blend.Alpha;
        shadow.Path.AddRange([W(c.Source-c.Centre)+SZ*.126f,SZ*.126f,SZ*.126f]);shadow.PathAt.AddRange([0,.891f,2.42f]);
        var eclipse=f.Hub("Eclipse",moon);
        eclipse.Sizes.AddRange([(0,.001f),(.338f,.001f),(.776f,1),(1.543f,1.172f),(1.717f,.591f),(1.936f,.001f)]);
        On(f.Light("Umbra",moon,5.91f,purple,Surface.Spark,.844f),eclipse);
        On(f.Ovoid("Rim",moon,face,2.719f,.482f,pale,Surface.Mint),eclipse);
        var disc=On(f.Ovoid("Shadow",moon+face*.482f,face,2.743f,.753f,dark,Surface.Runestone),eclipse);
        disc.Path.AddRange([moon-x*.963f+face*.471f,moon-x*.219f+face*.481f,moon+face*.486f]);
        disc.PathAt.AddRange([0,.831f,1.576f]);
        for(int j=0;j<13;j++){
            var r=x.Rotated(face,j*Mathf.Tau/13);
            var q=moon+r*1.289f;
            var haze=Brief(f.Light("Scud",q,2.171f,dark,Surface.Smoke,.971f),.497f+.03f*j,1.62f-.021f*j,.083f);
            haze.Blend=Blend.Alpha;haze.Travel=r*.874f;
        }
        WeatherFront(f,1,(u,v)=>x*(2*u-1)*half+SZ*(.17f+4.352f*v+1.09f*MathF.Sin(u*Mathf.Pi)-.859f*MathF.Cos(14.27f*u)*(1-v))+
                face*(-.91f+.695f*MathF.Sin(16.74f*u+v*1.57f)),
            t=>new Transform3D(Basis.Identity,face*(.419f*MathF.Sin(t*6))));
        for(int j=-5;j<=5;j++){
            var a=x*(half*j*.162f)+SZ*4.13f;
            var b=a-SZ*(2.281f+.591f*MathF.Cos(j*3.71f));
            var shard=Brief(f.Streak("Tatter",a,b,1.28f,j%2==0?purple:dark,.937f,Surface.Slipstream),1.547f+.033f*Math.Abs(j),.695f,.164f);
            shard.Travel=x*Math.Sign(j)*1.493f+SZ*.681f;
        }
        foreach(int m in c.Marks){
            var p=HcChest(c,m);var foot=HcFoot(c,m);
            Discharge(f,moon,p,x,1.556f,.249f,pale,.173f,m);
            Brief(f.Light("Rip",p,3.645f,purple,Surface.Starburst,.956f),1.559f,.366f).Sparks=(pale,32,1.931f,1.384f);
            HcBurst(c,HcWorld(m),1.6f,1.269f,8);
            if(WeatherStudy is {Success:true} r&&r.High==m){
                var stuck=Figures[m].CreateTween();
                stuck.TweenInterval(c.Clock.Real(1.662f));stuck.TweenCallback(Callable.From(()=>Reel(m,false)));
            }
            Brief(f.Floor("Penumbra",foot+SZ*.127f,3.529f,dark,Surface.Accretion,.909f),1.587f,1.063f).Blend=Blend.Alpha;
        }
        f.Lasts(2.809f);
        return 1.079f;
    }
}
