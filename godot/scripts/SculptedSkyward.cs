using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record WindCase(string Mode,bool Awake,int Weak,int Wolf){
        public bool Clean=>Mode=="off";
        public bool Partial=>Mode=="resist";
    }
    public WindCase? WindStudy;
    static readonly Color HighSky=new("63e1ff"),BlueRidge=new("3952bb"),HazeViolet=new("812858"),SunShaft=new("ffe077");

    // Keep a stain attached until the actual removal. A ward can prevent
    // fresh debuffs while an old one stays visible beneath it.
    void WindKnot(Sculpt f,Casting c,int m,float release,float until,float shift,Vector3 drift)
    {
        var face=HcCam(c);var side=SZ.Cross(face);
        var a=HcChest(c,m)+face*.862f+side*shift;
        var b=a+drift;
        var knot=f.Hub("Snarl",a);
        if(release>0){
            knot.Path.AddRange([a,a,a.Lerp(b,.3f)+SZ*.25f,b]);
            knot.PathAt.AddRange([0,release,release+.115f,until]);
            knot.Sizes.AddRange([(0,1),(release,1),(until-.06f,.55f),(until,.03f)]);
            Brief(f.Light("Clear",b,1.79f,SunShaft,Surface.Starburst,.79f),until-.086f,.213f);
        }
        HcGrow(On(f.Ovoid("Burden",a,SZ,.646f,.766f,FlagInk,Surface.Runestone),knot),0,.07f,until);
        for(int k=0;k<9;k++){
            float turn=k*2.4f,lift=1-k*.247f;float wide=MathF.Sqrt(MathF.Max(0,1-lift*lift));
            var way=(side*(MathF.Cos(turn)*wide)+face*(MathF.Sin(turn)*wide)+SZ*lift).Normalized();
            On(HcGrow(f.Limb("Burr",a+way*.21f,a+way*(.52f+.07f*(k%3)),.21f,k%3==0?HazeViolet:FlagInk,Surface.Bark,kind:Shape.Cone),.02f,.09f,until),knot);
        }
        On(HcGrow(f.Light("Sour light",a,1.17f,HazeViolet,Surface.Corona,.47f),.03f,.11f,until,.09f),knot);
    }
    float RacingCork(Casting c)
    {
        float go=F13HcShuttlecock(c,1.842f);
        return go;
    }
    float Sunbreak(Casting c)
    {
        float go=F13HcClearSkies(c,false);
        var f=DrillFloor(c,2.123f);
        foreach(int m in c.Marks){
            if(WindStudy?.Clean!=true)WindKnot(f,c,m,.631f,1.001f,0,SZ*1.899f-HcCam(c)*.556f);
            GreenRise(f,c,m,c.Contact);
        }
        return go;
    }
    float QuillRush(Casting c)
    {
        c.Beats(formed:.336f,act:.531f,settle:1.19f,end:2.17f);
        var f=DrillFloor(c,2.19f);var n=HcCam(c);var x=SZ.Cross(n);
        var pool=-x*3.106f+SZ*.112f+n*.21f;
        Brief(f.Floor("Ruffle",pool,3.041f,HighSky,Surface.Accretion,.861f),0,1.25f,.25f).SpinDegreesPerSecond=201;
        var o=pool+SZ*2.018f;var d=(x*.894f+SZ*.462f).Normalized();var v=n.Cross(d);
        Vector3 Path(float u)=>o+x*(u*6.636f)+SZ*(.148f*Crest(u)-.622f*u)+n*1.842f*u;
        var quill=HcRide(f,"Flight feather",Path,.024f,.498f,.708f);
        quill.Sizes.AddRange([(0,.028f),(.312f,1),(.861f,1),(1.09f,.82f),(1.29f,.012f)]);
        quill.Animate=(a,t)=>{var size=a.Node.Scale;a.Node.Basis=new Basis(n,.121f*MathF.Sin(21*t));a.Node.Scale=size;};
        Piece Plume(Piece p,float at)=>On(HcGrow(p,at,.112f,1.339f),quill);
        Plume(f.Limb("Spine",o-d*1.993f,o+d*1.683f,.113f,SunShaft,Surface.Mint),.04f);
        for(int i=0;i<15;i++){
            float u=i/14f;var p=o+d*(-1.48f+u*2.944f);
            foreach(int s in new[]{1,-1}){
                if((i==3&&s==1)||(i==9&&s<0))continue;
                var end=p+d*(.658f-.317f*u)+v*s*(.115f+.567f*Crest(u));
                Plume(f.Limb("Barb",p,end,.212f,i%4==0?HighSky:s==1?WhiteEdge:BlueRidge,Surface.Mint,kind:Shape.Cone),.052f+.013f*i);
                if(i%3==1)DenTrail(f,Path(1)+end-o,Path(1)+end-o+x*.893f+v*s*.641f,SZ*.396f,HighSky,1.161f,.356f,.51f);
            }
        }
        for(int i=-1;i<=1;i++)DenTrail(f,o-d*1.8f+v*i*.451f,Path(.65f)+v*i*.46f,SZ*.633f,HighSky,.268f+i*.093f,.562f,.757f);
        return .498f;
    }
    float CrossingWind(Casting c)
    {
        float go=F13HcFairWind(c,true);
        var f=DrillFloor(c,2.161f);
        foreach(int m in c.Marks){
            GreenRise(f,c,m,1.05f);
        }
        return go;
    }
    float LeafHelix(Casting c)
    {
        float go=F13HcMend(c);
        var f=DrillFloor(c,2.173f);
        bool clear=WindStudy?.Awake==true;
        foreach(int m in c.Marks){
            var basePoint=HcFoot(c,m)+SZ*.11f;
            for(int j=0;j<3;j++){
                var coil=HaloLoop(f,basePoint,SZ,.96f+.26f*j,.111f,j==1?HighSky:Vow,.707f+.064f*j,1.558f+.066f*j);
                coil.Travel=SZ*(.88f+.65f*j);
                coil.SpinDegreesPerSecond=165;
            }
            WindKnot(f,c,m,clear?.69f:0,clear?1.002f:2.035f,-.724f,SZ*1.694f);
            GreenRise(f,c,m,1.05f);
        }
        return go;
    }
    float StillEye(Casting c)
    {
        float go=F13QuietEye(c,.442f);
        var f=DrillFloor(c,2.841f);
        foreach(int m in c.Marks){
            GreenRise(f,c,m,1.601f);
        }
        return go;
    }

    float FirstBreath(Casting c)
    {
        c.Beats(formed:.738f,act:1.229f,settle:1.793f,end:2.861f);
        int m=c.Marks[0];var n=HcCam(c);var x=SZ.Cross(n);
        var foot=HcFoot(c,m);var heart=foot+SZ*2.417f;
        var f=DrillFloor(c,2.882f);
        if(WindStudy is {} w){
            if(!w.Clean){
                WindKnot(f,c,w.Weak,w.Awake?.799f:0,w.Awake?1.236f:2.671f,0,SZ*2.571f);
                if(w.Awake)DenTrail(f,HcChest(c,c.Who.Id),HcChest(c,w.Weak),SZ*3.021f,Vow,.214f,.584f);
            }
        }
        var bed=Brief(f.Floor("Still breath",foot+SZ*.109f,4.94f,BlueRidge,Surface.Accretion,.79f),0,2.258f,.29f);
        bed.SpinDegreesPerSecond=-74;
        var throat=heart+SZ*2.427f;
        DenTrail(f,HcChest(c,c.Who.Id),throat,SZ*1.368f,WhiteEdge,.085f,.494f,1.434f);
        DenTrail(f,throat,heart,SZ*.188f,SunShaft,.57f,.544f,1.826f);
        HcGrow(f.Limb("Breath",throat,heart-SZ*1.18f,.222f,SunShaft,Surface.Mint),.475f,.274f,1.723f,.21f);
        foreach(int s in new[]{-1,1}){
            var lung=f.Hub("Bellows",heart);
            lung.Animate=(p,t)=>{
                var full=Mathf.SmoothStep(.351f,1.334f,t);
                var press=Mathf.SmoothStep(1.393f,1.639f,t);
                p.Node.Scale=new Vector3(.113f+full*.954f-.971f*press,.113f+full*.954f-.971f*press,.228f+.761f*full-.723f*press);
                p.Node.Position=heart-SZ*(1-full)*1.853f-SZ*press*.963f;
            };
            var mid=heart+x*s*1.245f;
            var lobe=On(f.Ovoid("Air",mid,SZ,2.071f,3.417f,HighSky,Surface.Plasma),lung);
            lobe.Blend=Blend.Alpha;lobe.Alpha=.314f;HcGrow(lobe,.361f,.212f,1.689f);
            for(int i=0;i<6;i++){
                float z=1.381f-i*.512f,width=1.449f+.934f*Crest(i*.15f);
                var a=heart+SZ*(z+.258f);
                var b=heart+SZ*(z-.535f)+x*(s*width);
                Vector3 Arc(float u)=>a.Lerp(b,u)+Crest(u)*(SZ*.351f+n*1.086f);
                for(int k=0;k<8;k++){
                    var rib=f.Limb("Rib",Arc(k*.125f),Arc((k+1)*.125f),.134f,k==0||k==7?SunShaft:HighSky,Surface.Mint);
                    HcGrow(On(rib,lung),.368f+i*.074f+k*.019f,.116f,1.667f);
                }
                var plume=Arc(.813f);
                DenTrail(f,plume,heart-SZ*1.13f,-n*.862f,WhiteEdge,1.321f+.017f*i,.272f,.742f);
                DenTrail(f,foot+SZ*.727f,plume+SZ*(.687f+.214f*i)+x*(s*(.58f+.086f*i))+n*.78f,x*s*1.331f,SunShaft,1.62f+i*.031f,.583f,.72f);
            }
            for(int i=0;i<4;i++)DenTrail(f,heart+x*s*3.24f+SZ*(.31f*i),mid,SZ*(1.41f-.25f*i),HighSky,.689f+.079f*i,.429f,.889f);
        }
        HcBurst(c,HcWorld(m),1.6f,6,0);
        Brief(f.Light("Revival",foot+SZ*1.29f,5.794f,WhiteEdge,Surface.Starburst,.988f),1.558f,.468f,.2f).Sparks=(SunShaft,61,2.67f,2.349f);
        var pulse=Brief(f.Floor("Pulse",foot+SZ*.13f,1.811f,SunShaft,Surface.Wave,.95f),1.572f,.71f,.18f);
        pulse.GrowTo=4.332f;
        GreenRise(f,c,m,1.613f);
        return .536f;
    }
    float AirPocket(Casting c)
    {
        c.Beats(formed:.678f,act:1.167f,settle:1.79f,end:2.802f);
        var f=DrillFloor(c,2.818f);int m=c.Marks[0];
        var n=HcCam(c);var x=SZ.Cross(n);var p=HcFoot(c,m)+SZ*1.597f+n*.32f;
        DenTrail(f,HcChest(c,c.Who.Id),p,SZ*1.581f,HighSky,.029f,.428f);
        if(WindStudy?.Clean!=true)WindKnot(f,c,m,1.062f,1.529f,.41f,SZ*2.077f+x*1.893f);
        var pocket=f.Hub("Lung",p);
        pocket.Sizes.AddRange([(0,.001f),(.397f,.023f),(.859f,.972f),(1.404f,.893f),(1.637f,1.012f),(1.859f,.971f),(2.136f,1.053f)]);
        var wall=On(f.Ovoid("Wall",p,SZ,3.347f,3.347f,HighSky,Surface.Plasma),pocket);
        wall.Blend=Blend.Alpha;wall.Alpha=.245f;HcGrow(wall,.394f,.192f,2.131f,.369f);
        foreach(int s in new[]{-1,1}){
            On(HaloLoop(f,p,(n+x*(s*.35f)).Normalized(),3.375f,.086f,HighSky,.406f,2.135f),pocket);
            for(int i=0;i<11;i++){
                float t=i*.282f+.09f;
                Vector3 Rim(float v)=>p+1.726f*(x*s*MathF.Sin(v)+SZ*MathF.Cos(v));
                var a=Rim(t);
                var b=Rim(t+.237f);
                On(HcGrow(f.Limb("Pressure",a,b,.217f,i%4==0?WhiteEdge:BlueRidge,Surface.Mint),.532f+i*.038f,.095f,1.969f-.018f*i),pocket);
                var q=p+(a-p)*1.037f;
                var drop=HaloLoop(f,q,n,.21f+.094f*(i%3),.07f,HighSky,1.92f-i*.017f,2.52f-.008f*i);
                drop.Travel=SZ*(.951f+i*.114f)+x*(s*.514f);
            }
        }
        Brief(f.Light("Exhale",p,4.169f,Glowglass,Surface.Corona,.91f),1.547f,.586f,.19f);
        GreenRise(f,c,m,1.6f);
        return .437f;
    }

    float CloudComb(Casting c)
    {
        c.Beats(formed:.428f,act:.773f,settle:1.781f,end:2.879f);
        var f=DrillFloor(c,2.917f);var n=HcCam(c);var x=SZ.Cross(n);
        int count=0;
        var origin=HcChest(c,c.Who.Id);
        for(int k=0;k<8;k++){
            var a=-x*4.63f+n*(.31f*MathF.Sin(k)) + SZ*(.332f+.323f*k);
            var b=a+x*9.614f;
            float at=.129f+k*.038f;
            var blade=f.Streak("Wind tooth",a,a+x*2.029f,.342f,k%2==0?Glowglass:Vow,.828f,Surface.Slipstream);
            HcGrow(blade,at,.327f,1.721f,.298f);
            blade.Path.AddRange([a,a,b-x*2.029f,b]);blade.PathAt.AddRange([0,.631f-at,1.417f-at,1.717f-at]);
            DenTrail(f,a,b,SZ*.161f,k%2==0?Vow:Glowglass,.578f+.012f*k,.931f,.607f);
        }
        foreach(int m in c.Marks.OrderBy(m=>HcChest(c,m).Dot(x))){
            var a=HcChest(c,m);float t=.594f+Math.Clamp((a.Dot(x)+4.63f)/9.614f,.19f,.786f)*.924f;
            GreenRise(f,c,m,1.606f);
            if(WindStudy is {Clean:true}||WindStudy is {Partial:true} w&&m!=w.Wolf)continue;
            foreach(int s in new[]{-1,1})WindKnot(f,c,m,t,t+.346f,s*.537f,x*2.754f+SZ*(.588f+.447f*s));
            var start=a+SZ*.972f+x*2.757f;
            DenTrail(f,start,origin,SZ*(1.734f+.492f*count),SunShaft,1.547f+.087f*count,.497f,1.026f);
            Brief(f.Light("Receipt",origin,2.127f,SunShaft,Surface.Starburst,.861f),2.016f+.087f*count,.196f);
            count++;
        }
        return .596f;
    }
    float WindReversal(Casting c)
    {
        c.Beats(formed:.69f,act:1.047f,settle:1.738f,end:2.788f);
        var f=DrillFloor(c,2.807f);int m=c.Marks[0];
        var n=HcCam(c);var x=SZ.Cross(n);var p=HcChest(c,m);var a=HcChest(c,c.Who.Id);
        bool ice=WindStudy?.Partial==true;
        if(ice)for(int i=-2;i<=2;i++){
            var h=HcFoot(c,m)+x*(i*.441f)+n*.41f;
            HcGrow(f.Limb("Rime",h,h+SZ*(2.254f-.414f*Math.Abs(i))+x*(.228f*i),.652f,i%2==0?HighSky:WhiteEdge,Surface.Mint,kind:Shape.Cone),.023f+.037f*(i+2),.174f,1.578f);
        }
        var axis=(p-a).Normalized();
        for(int j=0;j<7;j++){
            var center=a.Lerp(p,.091f+.13f*j)+SZ*(.887f*Crest(j/6f));
            var ring=HaloLoop(f,center,axis,.842f+.137f*j,.121f,j%2==0?SunShaft:AmberShine,.27f+j*.066f,1.986f-.067f*j);
            ring.SpinDegreesPerSecond=96;
            var end=center+axis*.492f;
            ring.Path.AddRange([center,end,center-axis*.442f]);
            ring.PathAt.AddRange([0,.977f-.067f*j,1.473f-.084f*j]);
        }
        DenTrail(f,a,p,SZ*.947f,SunShaft,.291f,.642f,1.482f);
        for(int j=-1;j<=1;j++)DenTrail(f,p+x*j*.409f,a,SZ*(1.611f+.549f*j),ice?HighSky:SunShaft,1.224f+.081f*j,.659f,1.024f);
        Brief(f.Light("Snap",p,3.891f,WhiteEdge,Surface.Starburst,.924f),1.548f,.433f,.21f).Sparks=(ice?HighSky:SunShaft,36,1.585f,1.843f);
        return .32f;
    }
}
