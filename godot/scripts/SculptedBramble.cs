using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record ThornOutcome(int Foe,int Patient,bool Poisoned,bool Slowed,bool Transfer,bool Haste,bool Success,bool Awakened);
    public ThornOutcome? ThornStudy;



    float WiltGarden(Casting c)
    {
        c.Beats(.52f,.723f,1.178f,2.19f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        var face=HcCam(c);var x=SZ.Cross(face);var sick=new Color("adc549");var rot=new Color("351833");var rust=new Color("aa394b");
        var root=face*1.18f;
        var plant=c.Stage(.084f,c.Centre);plant.Tone=null;
        Ground(plant,root,4.33f,rot,sick,false,2.065f);plant.Lasts(2.065f);
        HcWake(f,"Spore trail",HcBend(SpMouth(c),root,face*.52f),.032f,.267f,13,1.04f,sick,rust);
        var stem=K9Rise(f,"Stem",root,3.75f,.211f,.314f,1.24f,.596f);
        var joint=root+SZ*1.52f;
        On(f.Limb("Sick stalk",root-SZ*.32f,joint,.332f,sick,Surface.Bark),stem);
        for(int i=-1;i<=1;i+=2)
            On(f.Ovoid("Wilted leaf",root+SZ*.693f+x*i*.426f,x*i+SZ*.391f,.53f,1.53f,rot,Surface.Folio),stem);
        var jointHub=On(f.Hub("Softening",joint),stem);
        jointHub.Hinge=x;
        jointHub.Turn.AddRange([(0,-18),(.688f,-18),(.891f,122),(1.211f,139)]);
        On(f.Ovoid("Rotten core",joint+SZ*.859f,SZ,1.286f,1.715f,rot,Surface.Runestone),jointHub);
        for(int j=0;j<7;j++){
            var r=x.Rotated(SZ,Mathf.Tau*j/7);
            var v=joint+r*.243f;
            var petal=On(f.Hub("Peel",v),jointHub);
            petal.Hinge=SZ.Cross(r);
            petal.Turn.AddRange([(0,11),(.71f,11),(.921f,56),(1.314f,89),(1.72f,31)]);
            On(f.Ovoid("Bruise",v+SZ*.69f,SZ,.71f,1.589f,j%2==0?sick:rust,Surface.Folio),petal);
            On(f.Limb("Tip",v+SZ*1.253f,v+SZ*1.856f,.379f,rot,Surface.Ivory,kind:Shape.Cone),petal);
        }
        var spill=root-face*.716f+SZ*.828f;
        Brief(f.Light("Rot",spill,3.41f,rust,Surface.Smoke,.956f),.797f,.749f).Blend=Blend.Alpha;
        foreach(int m in c.Marks){
            var p=HcChest(c,m);var end=HcFoot(c,m)+SZ*.081f;
            var route=HcLob(spill,p,.51f);
            HcWake(f,"Gall",route,.856f,.194f,10,.758f,sick,rot);
            for(int j=0;j<4;j++){
                var drop=Brief(f.Ovoid("Gush",spill,x,.319f,.411f,rot,Surface.Mint),.826f+.013f*j,.247f);
                Arc(drop,spill,p,.53f+.133f*j);
            }
            Brief(f.Floor("Mould",end,2.97f,rot,Surface.Veil,.91f),1.014f,1.081f).Blend=Blend.Alpha;
            Brief(f.Light("Puff",p,2.87f,sick,Surface.Spark,.96f),1.023f,.347f).Sparks=(sick,26,2.4f,.97f);
            HcBurst(c,HcWorld(m),1.05f,1.04f,5);
        }
        return .429f;
    }

    float HookedBriar(Casting c)
    {
        c.Beats(.454f,.667f,1.19f,2.04f);
        var f=c.Stage(0,c.Centre);f.Tone=null;
        int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var stem=new Color("38483a");var edge=new Color("e9bc88");var leaf=new Color("9ab64e");var ice=new Color("62dcee");
        var mouth=SpMouth(c);var p=HcChest(c,m)+face*.309f;
        Brief(f.Light("Wind",mouth,2.047f,leaf,Surface.Corona,.94f),.029f,.72f);
        Brief(f.Ovoid("Ward",p,SZ,1.83f,2.45f,ice,Surface.Plasma,.378f),.033f,.782f);
        var lifted=Brief(f.Ovoid("Strip",p,SZ,.71f,.93f,ice,Surface.Plasma,.829f),.707f,.372f);
        lifted.Path.AddRange([p,p,p+x*.83f+SZ*1.341f,p+x*1.57f+SZ*1.83f]);
        lifted.PathAt.AddRange([0,.05f,.179f,.372f]);
        Vector3 Point(float t,float s){
            var u=Ease(t,.117f,.763f)*(1-Ease(t,1.094f,1.626f));
            float wave=1.371f*MathF.Sin(t*8.06f-5.36f*s);
            return mouth.Lerp(p,s*u)+SZ*(u*wave*Crest(s)*(1-Ease(t,.842f,1.057f)))+
                face*(1.256f*Crest(s)*Crest((t-.151f)/1.379f))+
                SZ*(s*u*1.38f*Crest((t-.762f)/.288f)+.77f*Crest(s)*MathF.Sin(11*s-15*t)*Crest((t-1.06f)/.55f));
        }
        for(int j=0;j<21;j++){
            float u=j/21f;
            var branch=f.Hub("Whip",default);
            branch.Animate=(part,t)=>{
                var a=Point(t,u);var b=Point(t,u+1/21f);var v=b-a;
                part.Node.Position=a;
                var n=v.LengthSquared()>.00001f?v.Normalized():SX;
                var side=(Math.Abs(n.Z)>.94f?face:SZ).Cross(n).Normalized();
                float r=Ease(t,.064f+.013f*u,.406f)*(1-Ease(t,1.083f+.217f*(1-u),1.64f-.172f*u));
                part.Node.Basis=new(side*Math.Max(.001f,r),n.Cross(side)*Math.Max(.001f,r),n*(v.Length()+.021f)*Math.Max(.001f,r));
            };
            On(f.Limb("Cane",default,SZ,.251f-.093f*u,stem,Surface.Bark),branch);
            if(j%2==0){
                var tip=SY*(j%4==0?.584f:-.513f);
                On(f.Limb("Hook",SZ*.614f,tip-SZ*.12f,.239f,edge,Surface.Ivory,kind:Shape.Cone),branch);
            }else On(f.Ovoid("Blade",SX*.14f,SX+SZ,.196f,.646f,leaf,Surface.Folio),branch);
        }
        Brief(f.Light("Peel",p,2.64f,ice,Surface.Starburst,.89f),.74f,.207f);
        Brief(f.Light("Strike",p,3.29f,edge,Surface.Starburst,.99f),1.024f,.277f).Sparks=(leaf,32,2.27f,1.25f);
        HcBurst(c,HcWorld(m),1.05f,1.136f,7);
        if(ThornStudy is {Success:true} or {Awakened:true})PlateLoss(f,c,m,1.174f,ice);
        Brief(f.Light("Coil",mouth,2.23f,leaf,Surface.Spark,.89f),1.389f,.54f).GrowTo=.19f;
        f.Lasts(2.039f);
        return .667f;
    }

    float GoldenPod(Casting c)
    {
        c.Beats(.46f,.64f,1.198f,2.13f);
        int m=c.Marks[0];var f=c.Stage(0,c.Centre);f.Tone=null;
        var face=HcCam(c);var x=SZ.Cross(face);
        var gold=new Color("fac45a");var hot=new Color("fffca8");var red=new Color("d03160");var violet=new Color("3f1c58");
        var mouth=SpMouth(c)+face*.25f;
        var p=HcFoot(c,m)+SZ*SpEyes(m)+face*.36f;
        var toss=HcBend(mouth,p,SZ*1.23f+face*.51f);
        var pod=HcRide(f,"Pod",toss,0,.64f,.41f);
        Brief(f.Light("Open",mouth,2.28f,gold,Surface.Spark,.987f),.087f,.724f);
        pod.Sizes.AddRange([(0,.001f),(.178f,.001f),(.46f,1),(1.059f,1.062f),(1.198f,.001f)]);
        HcLamp(pod,c,gold,4.27f,2.241f,.168f,1.22f);
        for(int j=0;j<8;j++){
            var r=face.Rotated(SZ,Mathf.Tau*j/8);
            var q=mouth+r*.438f;
            var shell=On(f.Hub("Split",q),pod);
            shell.Hinge=SZ.Cross(r);
            shell.Turn.AddRange([(0,0),(.977f,0),(1.086f,107)]);
            On(f.Ovoid("Pollen",q,SZ,.547f,1.437f,j%2==0?gold:hot,Surface.Ivory),shell);
            On(f.Ovoid("Petal",q-SZ*.614f,r-SZ*.39f,.314f,1.16f,red,Surface.Folio),shell);
        }
        if(ThornStudy?.Transfer==true){
            var route=HcBend(mouth+SZ*.918f,mouth+face*.698f,face*.114f);
            Vector3 Penalty(float t)=>t<.64f?route(Ease(t,.087f,.444f)):t<1.05f?toss((t-.64f)/.41f)+face*.698f:
                (p+face*.698f).Lerp(p+face*.21f,Ease(t,1.055f,1.32f));
            var bad=HcTour(f,"Weakness",Penalty,0,2.031f);
            var seed=bad.Origin;
            On(f.Light("Spite",seed,1.36f,violet,Surface.Corona,.93f),bad);On(f.Ovoid("Spite seed",seed,SZ,.24f,.31f,violet,Surface.Runestone),bad);
            bad.Sizes.AddRange([(0,.398f),(.099f,1),(1.79f,1),(2.033f,.001f)]);
        }
        HcWake(f,"Trail",toss,.64f,.41f,9,.861f,hot,gold);
        HcBurst(c,HcWorld(m,.956f),1.05f,1.1f,3);
        for(int j=0;j<14;j++){
            var r=x.Rotated(face,j*2.4f);
            var dust=Brief(f.Light("Powder",p+r*.36f,1.578f,gold,Surface.Smoke,.639f),1.025f+j*.005f,.677f);
            dust.Blend=Blend.Alpha;dust.Travel=r*(1.16f+.199f*(j%3));dust.Sparks=(hot,7,1.359f,.96f);
        }
        if(ThornStudy?.Success==true){
            SpBlinded(f,m,HcFoot(c,m),1.151f,violet);
        }
        f.Lasts(2.13f);
        return .64f;
    }

    float SeedRain(Casting c)
    {
        c.Beats(.74f,1.14f,1.735f,2.766f);
        var f=c.Stage(0,c.Centre);var mouth=SpMouth(c);var face=HcCam(c);var x=SZ.Cross(face);
        var red=new Color("93292a");var edge=new Color("ffd084");var dark=new Color("452416");
        var fan=mouth+SZ*.86f;
        FurnaceShot(c,c.Centre,7.81f,14.44f,1.973f,.687f);
        Brief(f.Light("Burr",mouth,3.195f,red,Surface.Corona,.96f),.033f,.946f).Sparks=(edge,26,1.271f,.91f);
        var hub=f.Hub("Burr stem",mouth);
        hub.Sizes.AddRange([(0,.001f),(.12f,.001f),(.389f,1),(.74f,1),(.983f,.001f)]);
        On(f.Limb("Stem",mouth,fan,.319f,dark,Surface.Bark),hub);
        On(f.Ovoid("Heart",fan,SZ,1.317f,.793f,red,Surface.Runestone),hub);
        foreach(int m in c.Marks){
            bool slow=ThornStudy is {Slowed:true} state&&state.Foe==m;
            var p=HcChest(c,m);var foot=HcFoot(c,m)+SZ*.126f;
            if(slow)Brief(f.Floor("Slow",foot,2.81f,new Color("65cef7"),Surface.Accretion,.974f),.014f,1.91f).Natural=true;
            for(int j=-3;j<=3;j++){
                var direction=SZ.Rotated(face,j*.39f+(m==c.Marks[0]?.126f:-.073f));
                var start=fan+direction*.652f;
                float scatter=MathF.Sin(2.37f*j+(slow?.63f:2.135f));
                var peak=p+x*(j*.524f+.171f*scatter)+face*(.23f+.922f*scatter)+SZ*(2.89f+.51f*MathF.Cos(j*1.69f)+.212f*scatter);
                var to=p+x*(j*.17f)+face*(j%2==0?.162f:-.166f);
                var sweep=HcBend(start,peak,SZ*1.07f+face*.52f*j);
                var fall=HcBend(peak,to,x*.085f*j);
                float stop=1.098f+.024f*Math.Abs(j)+.063f*scatter;
                Vector3 Where(float t)=>t<stop?sweep(Ease(t,.728f,stop)):fall(MathF.Pow(Ease(t,stop,1.6f),1.16f));
                var dart=HcTour(f,"Seed dart",Where,0,1.744f);
                dart.Hinge=face;
                dart.Turn.AddRange([(0,0),(.687f,0),(stop,155-27.35f*j+scatter*18),(1.479f,180-30.35f*j),(1.627f,180-30.35f*j)]);
                dart.Sizes.AddRange([(0,.001f),(.239f+.056f*(j+3),.001f),(.738f,1),(1.608f,1),(1.733f,.001f)]);
                On(f.Limb("Point",start-direction*.63f,start+direction*.91f,.324f,dark,Surface.Bark,kind:Shape.Cone),dart);
                On(f.Limb("Tip",start+direction*.158f,start+direction*.953f,.198f,edge,Surface.Ivory,kind:Shape.Cone),dart);
                On(f.Ovoid("Venom",start-direction*.22f,direction,.356f,.723f,red,Surface.Mint),dart);
                var wing=face.Cross(direction);
                for(int k=-1;k<=1;k+=2){
                    var fin=wing*k*.314f-direction*.597f;
                    On(f.Limb("Barb",start-direction*.214f,start-direction*.214f+fin,.253f,k<0?edge:red,Surface.Folio,kind:Shape.Cone),dart);
                }
                if(j%2==0){
                    HcWake(f,"Fall",u=>Where(stop+u*(1.6f-stop)),stop,1.6f-stop,6,.496f,edge,red);
                    var tip=Brief(f.Limb("Broken",to,to+direction*.58f,.178f,red,Surface.Bark,kind:Shape.Cone),1.618f,.487f);
                    Arc(tip,to,foot+x*j*.339f,.497f);tip.SwingDegrees=173;
                }
            }
            Brief(f.Light("Splinter",p,3.14f,edge,Surface.Starburst,.96f),1.573f,.299f).Sparks=(red,33,1.768f,1.14f);
            Brief(f.Floor("Sap",foot,2.674f,red,Surface.Fracture,.95f),1.554f,.87f);
            HcBurst(c,HcWorld(m),1.6f,1.27f,6);
        }
        return .728f;
    }

    float BarkLariat(Casting c)
    {
        c.Beats(.79f,1.06f,1.841f,2.743f);
        int m=c.Marks[0];var f=c.Stage(0,c.Centre);
        var mouth=SpMouth(c);var p=HcChest(c,m);var face=HcCam(c);var x=SZ.Cross(face);
        var bark=new Color("754937");var sap=new Color("7bedd4");var tip=new Color("f5dca2");
        FurnaceShot(c,Places[m].Lerp(c.Source,.416f),7.13f,15.42f,1.436f,.991f);
        var origin=mouth+SZ*.852f;
        var target=mouth-SZ*.31f;
        Brief(f.Light("Split",mouth,2.681f,sap,Surface.Spark,.97f),.016f,.73f).Sparks=(sap,25,1.67f,1.133f);
        var toss=HcBend(origin,p+SZ*.87f,SZ*1.421f+face*.617f);
        var pull=HcBend(p,target,face*2.12f);
        for(int i=-1;i<=1;i+=2){
            int sign=i;
            Vector3 At(float t)=>t<=1.397f?toss(Ease(t,1.004f,1.397f)):
                t<1.6f?p+SZ*.87f*(1-Ease(t,1.397f,1.6f)):pull(Ease(t,1.661f,2.128f));
            var loop=HcTour(f,"Noose",At,0,2.613f);
            loop.Sizes.AddRange([(0,.001f),(.131f,.001f),(.762f,1),(1.448f,1.046f),(1.6f,.491f),(1.73f,.384f),(2.127f,.86f),(2.347f,.897f),(2.6f,.001f)]);
            loop.Hinge=x;
            loop.Turn.AddRange([(0,0),(.71f,59),(1.06f,59),(1.407f,12),(1.629f,0),(1.992f,73*sign),(2.117f,0)]);
            Vector3 Ring(float angle)=>x*(MathF.Sin(angle)*1.464f*sign)+face*(MathF.Cos(angle)*1.327f)+SZ*.158f*MathF.Sin(angle*6);
            for(int j=0;j<9;j++){
                var a=Ring(j*Mathf.Pi/9);var b=Ring((j+1)*Mathf.Pi/9);
                On(f.Limb("Hemp",origin+a,origin+b,.361f,bark,Surface.Bark),loop);
                On(f.Ovoid("Lashing",origin+a,b-a,.389f,.286f,sap,Surface.Mint),loop);
                On(f.Limb("Thorn",origin+a,origin+a*.732f+SZ*.29f,.217f,tip,Surface.Ivory,kind:Shape.Cone),loop);
                var panel=On(f.Ovoid("Bark plate",origin+a,SZ,.515f,1.79f,bark,Surface.Bark),loop);
                HcSprout(panel,2.002f+.017f*j,.176f);
            }
            HcLamp(loop,c,sap,3.38f,1.91f,.422f,2.546f);
            var tie=origin+Ring(0);
            var braid=On(f.Add("Knot",Shape.Torus,tie,.635f,.635f,tip,Surface.Bark,Aim(x+face*.61f*sign)),loop);
            braid.Thickness=.219f;
            var end=tie+x*sign*.271f-SZ*.65f;
            On(f.Limb("Twine",tie,end,.181f,bark,Surface.Bark),loop);
            On(f.Limb("Fang",end,end+x*sign*.194f+SZ*.49f,.239f,tip,Surface.Ivory,kind:Shape.Cone),loop);
        }
        HcWake(f,"Cast",toss,1.004f,.393f,17,.83f,tip,bark);
        HcWake(f,"Recall",pull,1.661f,.467f,16,.931f,sap,bark);
        Brief(f.Light("Snap",p+face*.372f,3.62f,sap,Surface.Starburst,.94f),1.561f,.267f);
        HcBurst(c,HcWorld(m),1.6f,1.214f,7);
        Brief(f.Ovoid("Self shield",target,SZ,3.22f,3.19f,sap,Surface.Plasma,.527f),2.043f,.681f,.68f);
        Brief(f.Light("Husk",target,3.96f,sap,Surface.Corona,.96f),2.249f,.479f).GrowTo=.161f;
        return 1.016f;
    }

    float WeedSnare(Casting c)
    {
        c.Beats(.713f,1.103f,1.764f,2.81f);
        var f=c.Stage(0,c.Centre);var x=SZ.Cross(HcCam(c));
        var dark=new Color("354022");var reed=new Color("849930");var leaf=new Color("d2ed62");var red=new Color("d23154");
        var toe=HcFoot(c,c.Who.Id);
        FurnaceShot(c,c.Centre,6.95f,13.86f,1.231f,.563f);
        foreach(int m in c.Marks){
            int sign=m==c.Marks[0]?1:-1;
            var p=HcFoot(c,m);var trail=HcBend(toe,p,x*(sign*.914f));
            for(int j=0;j<13;j++){
                float t=.027f+j*.039f;
                var at=trail(j/12f)+SZ*.081f;
                Brief(f.Floor("Seed",at,1.736f,dark,Surface.Fracture,.85f),t,.829f).Blend=Blend.Alpha;
                Brief(f.Light("Crack",at,.947f,leaf,Surface.Spark,.816f),t,.421f);
                if(j%3==1)Slivers(f,at,x,.548f,4,dark,t,.096f);
            }
            var bed=c.Stage(.393f,c.Centre);
            Ground(bed,p,3.458f,dark,reed,false,2.367f);bed.Lasts(2.393f);
            var root=K9Rise(f,"Weed",p,2.641f,.374f,.697f,1.929f,.527f);
            root.Hinge=SZ;
            root.Turn.AddRange([(0,0),(.713f,0),(1.428f,sign*386),(1.602f,sign*463),(1.909f,sign*463),(2.456f,sign*137)]);
            Vector3 Coil(float j)=>p+SX.Rotated(SZ,sign*j*.624f)*(.98f-.014f*j)+SZ*(.108f*j-.211f);
            for(int j=0;j<19;j++){
                var a=Coil(j);var b=Coil(j+1);var r=(a-p) with{Z=0};
                On(f.Limb("Bind",a,b,.262f,j%2==0?dark:reed,Surface.Bark),root);
                var v=On(f.Ovoid("Leaf",a+r*.144f,r+SZ*.69f,.326f,.774f,leaf,Surface.Folio),root);
                v.Sizes.AddRange([(0,.31f),(1.387f,.76f),(1.598f,1),(1.961f,.986f),(2.34f,.11f)]);
                if(j%4==3)On(f.Ovoid("Bud",b,SZ,.376f,.57f,red,Surface.Mint),root);
            }
            Brief(f.Light("Tighten",p+SZ*.64f,3.16f,leaf,Surface.Spark,.966f),1.574f,.321f);
            HcBurst(c,HcWorld(m,.41f),1.6f,1.236f,6);
            Brief(f.Floor("Slow",p+SZ*.127f,3.22f,leaf,Surface.Accretion,.967f),1.676f,1.131f).SpinDegreesPerSecond=-127;
        }
        return .487f;
    }

    float HoneyBell(Casting c)
    {
        c.Beats(.727f,1.16f,1.81f,2.78f);
        var f=c.Stage(0,c.Centre);var face=HcCam(c);var x=SZ.Cross(face);
        var (mouth,d,_)=HcFrame(c);mouth=SpMouth(c);
        int m=c.Marks[0];var p=HcChest(c,m);
        var ivory=new Color("fff0bf");var honey=new Color("ffaf22");var green=new Color("678243");
        int patient=ThornStudy?.Patient??c.Who.Id;
        var ally=HcChest(c,patient)+face*.491f;
        bool wash=ThornStudy is {Poisoned:true,Awakened:true};
        var below=HcFoot(c,patient)+SZ*.115f;
        Brief(f.Floor("Injured",below,2.59f,new Color("bc272f"),Surface.Wave,.976f),.023f,2.166f).Natural=true;
        var v=mouth+d*2.18f+SZ*.91f;
        var bloom=f.Hub("Nectar horn",mouth);
        bloom.Sizes.AddRange([(0,.001f),(.109f,.001f),(.664f,1),(1.62f,1),(2.061f,.001f)]);
        Brief(f.Light("Sap",mouth,2.83f,honey,Surface.Spark,.96f),.035f,.781f);
        On(f.Limb("Tube",mouth,v,.438f,green,Surface.Bark),bloom);
        On(f.Ovoid("Cup",v,d,1.112f,.944f,honey,Surface.Bronze),bloom);
        for(int j=0;j<7;j++){
            var r=SZ.Rotated(d,Mathf.Tau*j/7);
            var q=v+r*.232f;
            var open=On(f.Hub("Petal",q),bloom);
            open.Hinge=d.Cross(r);
            open.Turn.AddRange([(0,0),(.384f,0),(.746f,69),(1.657f,69),(1.933f,0)]);
            On(f.Ovoid("Petal blade",q+d*.687f,d,.618f,1.689f,j%2==0?ivory:honey,Surface.Ivory),open);
            On(f.Streak("Vein",q,q+d*1.268f,.317f,honey,.957f),open);
        }
        HcLamp(bloom,c,honey,4.87f,2.26f,.387f,1.94f);
        var pierce=f.Hub("Stamen",v);
        pierce.Animate=(part,t)=>{
            float u=Math.Max(.001f,Ease(t,.672f,.93f)*.142f+Ease(t,1.16f,1.6f)*.858f-Ease(t,1.616f,1.818f));
            float w=Math.Max(.001f,Ease(t,.639f,.814f)*(1-Ease(t,1.616f,1.808f)));
            var n=(p-v).Normalized();
            var a=n.Cross(SZ).Normalized();
            part.Node.Basis=new Basis(a*w,n.Cross(a)*w,n*u*(p-v).Length());
        };
        On(f.Limb("Filament",v,v+SZ,.285f,honey,Surface.Bronze),pierce);
        Vector3 Filigree(int j)=>v+SZ*(j/24f)+SX.Rotated(SZ,j*.761f)*(.223f-.005f*j);
        for(int j=0;j<21;j++)
            On(f.Limb("Spiral",Filigree(j),Filigree(j+1),.112f,ivory,Surface.Mint),pierce);
        for(int j=0;j<9;j++){
            var stamen=SZ.Rotated(d,Mathf.Tau*j/9);
            var end=v+d*(.858f+.129f*(j%2))+stamen*.643f;
            var stalk=On(f.Limb("Pistil",v,end,.097f,green,Surface.Folio),bloom);
            var tip=On(f.Ovoid("Pollen",end,d,.216f,.368f,honey,Surface.Mint),bloom);
            HcSprout(stalk,.546f+.021f*j,.129f);HcSprout(tip,.629f+.021f*j,.116f);
        }
        On(f.Limb("Needle",v+SZ*.803f,v+SZ*1.041f,.468f,ivory,Surface.Mint,kind:Shape.Cone),pierce);
        Brief(f.Light("Puncture",p,2.911f,honey,Surface.Starburst,.989f),1.581f,.359f).Sparks=(honey,27,1.42f,.84f);
        HcBurst(c,HcWorld(m),1.6f,1.122f,5);
        var arc=HcBend(p,ally,SZ*1.873f+x*1.248f);
        var gift=HcRide(f,"Nectar",arc,0,1.699f,.561f,SX);
        gift.Sizes.AddRange([(0,.001f),(1.6f,.001f),(1.742f,1),(2.246f,1),(2.396f,.001f)]);
        On(f.Ovoid("Drop",p,SX,.713f,.941f,honey,Surface.Mint),gift);
        On(f.Limb("Tail",p,p-SX*1.01f,.557f,honey,Surface.Mint,kind:Shape.Cone),gift);
        On(f.Light("Gloss",p,1.59f,ivory,Surface.Spark,.91f),gift);
        HcLamp(gift,c,honey,4.11f,2.31f,1.644f,2.337f);
        HcWake(f,"Drizzle",arc,1.699f,.561f,16,.824f,honey,ivory);
        Brief(f.Light("Withdraw",mouth,2.63f,ivory,Surface.Corona,.936f),1.764f,.537f).GrowTo=.12f;
        if(wash)Brief(f.Light("Clean",HcCrown(c,patient),2.661f,ivory,Surface.Starburst,.921f),1.932f,.281f).Travel=SZ*.69f;
        Brief(f.Light("Sip",ally,3.16f,honey,Surface.Corona,.96f),2.214f,.563f).Sparks=(ivory,37,1.42f,.988f);
        Kits.Particles(this,139,"impact",0,5,Places[patient]+Vector3.Up*.39f,c.Clock.Real(2.261f),c.K,c.Tone);
        return 1.16f;
    }

    float HungerCup(Casting c)
    {
        c.Beats(.738f,1.084f,1.811f,2.794f);
        if(ThornStudy is not {Haste:true} data)return 0;
        var f=c.Stage(0,c.Centre);f.Tone=null;
        int m=data.Foe;
        var face=HcCam(c);var p=HcChest(c,m)+face*.31f;
        var plum=new Color("5e2147");var green=new Color("8ad22c");var ivory=new Color("edd896");var blue=new Color("59d9fb");
        var mouth=SpMouth(c);var d=(HcChest(c,m)-mouth).Normalized();
        var throat=mouth+d*1.86f+SZ*.584f;
        var open=f.Hub("Trap",mouth);
        open.Sizes.AddRange([(0,.001f),(.238f,.001f),(.738f,1),(2.043f,1),(2.398f,.001f)]);
        Brief(f.Light("Awake",mouth,2.611f,green,Surface.Spark,.91f),.166f,.73f);
        On(f.Limb("Calyx",mouth,throat,.627f,plum,Surface.Bark),open);
        for(int i=-1;i<=1;i+=2){
            var q=throat+SZ*i*.121f;
            var lips=On(f.Hub("Lips",q),open);
            lips.Hinge=d.Cross(SZ);
            lips.Turn.AddRange([(0,0),(.34f,1),(.738f,39*i),(1.455f,49*i),(1.602f,0),(1.773f,0),(1.914f,27*i),(2.048f,0)]);
            On(f.Ovoid("Pouch",q+d*.641f+SZ*i*.353f,d,.889f,2.254f,plum,Surface.Folio),lips);
            On(f.Ovoid("Lip",q+d*.821f,d,.288f,2.023f,green,Surface.Mint),lips);
            for(int j=0;j<5;j++){
                var tooth=q+d*(.391f+.274f*j);
                On(f.Limb("Barb",tooth,tooth-d*.16f-SZ*i*(.387f-.029f*j),.199f,ivory,Surface.Ivory,kind:Shape.Cone),lips);
                var radial=MathF.Sqrt(1-MathF.Pow((.274f*j-.25f)/1.127f,2));
                var ridge=tooth+SZ*i*(.335f+.429f*radial);
                var cheek=tooth+SZ*i*.345f+d.Cross(SZ).Normalized()*.424f*radial;
                On(f.Limb("Vein",ridge,cheek,.128f,green,Surface.Folio),lips);
                On(f.Limb("Rib",cheek,tooth+d*.119f,.133f,green,Surface.Folio),lips);
                On(f.Limb("Spur",ridge,ridge-d*.174f+SZ*i*(.42f-.05f*j),.182f,ivory,Surface.Bark,kind:Shape.Cone),lips);
                if(j%2==0)On(f.Ovoid("Dew",cheek,SZ,.211f,.219f,blue,Surface.Mint),lips);
            }
        }
        Play(c.Who.Id,"AttackUnarmed",1.28f,.042f);
        var end=Figures[c.Who.Id].CreateTween();
        end.TweenInterval(c.Clock.Real(1.779f));end.TweenCallback(Callable.From(()=>Play(c.Who.Id,"Stand")));
        var tug=HcBend(p,throat,SZ*2.62f-face*.89f);

        HcWake(f,"Pull",tug,1.084f,.516f,17,.846f,blue,plum);
        Brief(f.Light("Seal",throat+d*.82f,2.85f,data.Success?blue:plum,Surface.Spark,.92f),1.562f,.341f);
        var path=HcBend(throat+d*1.44f,HcChest(c,m),face*1.23f);
        var seed=HcRide(f,"Seed",path,0,1.836f,.389f,d);
        seed.Sizes.AddRange([(0,.001f),(1.75f,.001f),(1.86f,1),(2.229f,1),(2.337f,.001f)]);
        var spit=seed.Origin;
        On(f.Ovoid("Pip",spit,d,.581f,.944f,green,Surface.Mint),seed);
        On(f.Light("Juice",spit,1.52f,green,Surface.Spark,.948f),seed);
        HcWake(f,"Venom",path,1.836f,.389f,12,.816f,green,plum);
        Brief(f.Light("Closed",mouth,2.863f,plum,Surface.Corona,.936f),2.04f,.592f).GrowTo=.24f;
        return 1.084f;
    }
}
