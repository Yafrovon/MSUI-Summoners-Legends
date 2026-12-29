using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    public bool OldGrowthBonus;
    public int[] OldGrowthWards=[];
    static readonly Color HeartCoal=new("361710"),FernGreen=new("428744"),MoonMist=new("73e1f5"),
        PlumSap=new("bc8aff"),GoldenSun=new("fff396");

    static void AmberSkin(Sculpt f,Vector3 p,Color color,float diameter,float from,float until)
    {
        var dome=Brief(f.Ovoid("Bark ward",p,SZ,diameter,diameter*1.048f,color,Surface.Mint,.375f),from,until-from,.137f);
        dome.Blend=Blend.Alpha;dome.FadeOut=.263f;
        var hoop=f.Add("Shell edge",Shape.Torus,p,diameter,diameter,color,Surface.Mint);
        hoop.Thickness=.044f;hoop.Segments=36;
        Brief(hoop,from+.052f,until-from-.071f,.142f);
    }

    float SpiralCork(Casting c)
    {
        c.Beats(.873f,1.237f,1.782f,2.819f);
        var f=c.Stage(0,c.Centre);f.Lasts(2.819f);f.Tone=null;
        var cam=HcCam(c);var hand=HcFrame(c).Hand;
        StrataShot(c,c.Centre,12.8f);
        HcCharge(f,c,hand,LavaVein,GoldenSun,.593f);
        foreach(int m in c.Marks){
            var ground=HcFoot(c,m);var chest=HcChest(c,m);
            float r=m==c.Who.Id?1.71f:1.19f;
            var start=ground+SZ*.114f;
            HcWake(f,"Ember",HcBend(hand,start,cam*.956f),.193f,.402f,17,1.023f,Sunstone,CorkBrown);
            Rift(f,ground,r*2.473f,.426f,2.681f,Sunstone);
            var carrier=f.Hub("Spiral",ground);
            carrier.Hinge=SZ;carrier.Turn.AddRange([(0,-97),(.598f,-97),(1.239f,-39),(1.616f,11),(1.912f,11),(2.477f,-129)]);
            for(int i=0;i<5;i++){
                var n=SX.Rotated(SZ,i*Mathf.Tau/5);
                var side=SZ.Cross(n);var at=ground+n*r;
                float h=(m==c.Who.Id?.943f:.389f)+.108f*((i*3)%4);
                if(n.Dot(cam)>.4f)h*=.69f;
                var rib=On(K9Rise(f,"Stave",at,h+.342f,.551f+.076f*i,.487f,1.918f+.059f*i,.392f),carrier);
                rib.Hinge=side;
                rib.Turn.AddRange([(0,18),(1.188f,18),(1.602f,-16),(1.861f,-16),(2.178f,26)]);
                for(int k=-1;k<=1;k++){
                    var a=at+side*(k*.339f*r);
                    var b=a+SZ*(h-.168f*k*k)+side*.234f;
                    var stave=On(f.Limb("Cork",a-SZ*.296f,b,.391f*r,k==0?CorkBrown:HeartCoal,Surface.Bark),rib);
                    stave.Segments=6;
                    On(f.Limb("Ember edge",a+n*.209f*r,b+n*.209f*r,.084f,Sunstone,Surface.Mint),rib);
                    On(f.Limb("Splinter",b-SZ*.146f,b+SZ*.291f+side*.068f,.347f*r,CorkBrown,Surface.Bark,kind:Shape.Cone),rib);
                }
            }
            var spray=Brief(f.Light("Furnace",start,3.821f,Sunstone,Surface.Spark,.959f),1.513f,.724f);
            spray.Sparks=(Sunstone,37,2.12f,.52f);
            HcLamp(spray,c,Sunstone,4.2f,1.9f,0,.492f);
            AmberSkin(f,chest,Sunstone,r*2.234f,1.569f,2.776f);
        }
        return 1.237f;
    }

    float LotusCanopy(Casting c)
    {
        c.Beats(.688f,1.003f,1.777f,2.852f);
        int m=c.Marks[0];var f=c.Stage(0,c.Centre);f.Lasts(2.852f);f.Tone=null;
        var cam=HcCam(c);
        var start=HcCrown(c,c.Who.Id)+cam*.537f;var p=HcChest(c,m);
        var top=HcFoot(c,m)+SZ*3.158f;
        StrataShot(c,Places[m],11.49f);
        var course=HcLob(start,top,.774f);
        Brief(f.Light("Dew",start,3.258f,MoonMist,Surface.Corona,.869f),.034f,.739f)
            .Sparks=(MoonMist,27,1.412f,.57f);
        var bloom=HcRide(f,"Lily",course,.148f,.663f,.802f);
        bloom.Path.AddRange([top,top-SZ*.347f,top+SZ*.743f]);
        bloom.PathAt.AddRange([1.395f,1.549f,2.389f]);
        bloom.Sizes.AddRange([(0,.011f),(.417f,.957f),(1.918f,1),(2.266f,.076f),(2.402f,.001f)]);
        bloom.Hinge=SZ;bloom.Turn.AddRange([(0,0),(1.341f,80),(1.966f,97),(2.257f,151)]);
        On(f.Ovoid("Heart",start,SZ,.763f,1.144f,MoonMist,Surface.Mint),bloom);
        for(int i=0;i<12;i++){
            var d=SX.Rotated(SZ,i*Mathf.Tau/12);
            var petal=On(f.Hub("Petal",start),bloom);
            petal.Hinge=SZ.Cross(d);
            float angle=i%2==0?12:-18;
            petal.Turn.AddRange([(0,78),(.402f+.028f*i,78),(1.131f+.017f*i,angle),(1.684f,angle),(2.123f-.014f*i,78)]);
            var end=d*(i%2==0?2.483f:1.826f);
            foreach(int k in new[]{-1,1})
                SapBlade(f,petal,start,end,SZ.Cross(d)*k,SZ,.514f,i%2==0?new Color("1a787b"):new Color("70b4ce"),MoonMist,.198f);
            var drop=top+d*1.526f;
            var line=Brief(f.Streak("Curtain",drop,drop-SZ*2.857f,.413f,MoonMist,.695f,Surface.Slipstream),1.443f+.013f*i,.784f);
            line.UvScroll=new(0,2.569f);
        }
        HcWake(f,"Dew trail",course,.631f,.843f,21,.942f,MoonMist,new Color("174677"));
        HcWake(f,"Tether",HcLob(HcFrame(c).Hand,p,1.051f),1.212f,.388f,19,.926f,MoonMist,FernGreen);
        WardShell(f,c,m,MoonMist,1.588f,2.762f);
        Brief(f.Floor("Shade",HcFoot(c,m)+SZ*.13f,4.71f,MoonMist,Surface.Wave,.914f),1.519f,1.039f,.156f);
        Brief(f.Light("Lift",top+SZ*.661f,3.922f,MoonMist,Surface.Spark,.957f),2.119f,.636f)
            .Sparks=(MoonMist,34,1.638f,.347f);
        return 1.003f;
    }

    float BraidedHeave(Casting c)
    {
        c.Beats(.634f,.906f,1.807f,2.794f);
        var f=c.Stage(0,c.Centre);f.Lasts(2.794f);f.Tone=null;
        var cam=HcCam(c);var x=HcAcross(cam);
        var start=W(c.Source-c.Centre);var dir=-start.Normalized();
        var across=dir.Cross(SZ).Normalized();
        StrataShot(c,c.Centre,13.521f,true);
        Rift(f,start,4.817f,.041f,1.673f,BudGreen);
        // A moving front bows first at the center. The roots break ground
        // through its back while the leading soil falls forward.
        for(int j=-5;j<=5;j++){
            float lane=j*.527f;
            Vector3 Travel(float t){
                var u=Ease(t,.249f,1.622f);
                var point=start.Lerp(dir*.359f,u)+across*lane*(.511f+.647f*u)-dir*(.037f*j*j);
                float height=Ease(t,.241f,.674f)*(1-Ease(t,1.646f,1.987f));
                return point+SZ*(-1.761f+height*(2.101f+.238f*Mathf.Sin(t*9+j)));
            }
            var roller=HcTour(f,"Swell",Travel,0,2.123f);
            HcSpin(roller,across,-5.37f);
            var basePoint=Travel(0);
            On(f.Ovoid("Raised soil",basePoint,across,1.912f,1.149f,j%2==0?HeartCoal:CorkBrown,Surface.Bark),roller);
            for(int l=0;l<3;l++){
                var d=dir.Rotated(across,l*2.095f+j*.417f);
                var p=basePoint+d*.856f;
                On(f.Ovoid("Turf",p,across,.568f,1.093f,FernGreen,Surface.Folio),roller);
                On(f.Limb("Leaf tip",p,p+d*.668f,.314f,BudGreen,Surface.Folio,kind:Shape.Cone),roller);
            }
        }
        for(int i=0;i<3;i++){
            float offset=i-1;
            Vector3 Coil(float u){
                float angle=u*13.7f+i*Mathf.Tau/3;
                float open=Ease(u,.45f,.951f);
                return start.Lerp(dir*1.57f,u)+across*(offset*(.621f+open*2.181f)+.831f*MathF.Cos(angle))+
                    SZ*(.574f+.639f*MathF.Sin(angle)+open*.868f);
            }
            for(int j=0;j<18;j++){
                float u=j/17f;var a=Coil(u);var b=Coil(u+.069f);
                float t=.184f+.413f*u+.788f*u*u;
                var at=a with{Z=0};
                var carrier=K9Rise(f,"Surge",at,3.294f,t,.226f,t+.522f,.239f);
                On(f.Limb("Braid",a,b,.826f-.233f*u,i==1?Strata:CorkBrown,Surface.Bark),carrier).Segments=8;
                On(f.Limb("Moss",a+SZ*.364f,b+SZ*.364f,.21f,BudGreen,Surface.Folio),carrier);
                if(j%3==0){
                    Rift(f,at,2.946f,t-.102f,t+.961f,FernGreen);
                    Brief(f.Light("Earth",at+SZ*.362f,2.118f,Strata,Surface.Smoke,.783f),t+.105f,.574f).Sparks=(Strata,12,2.622f,.474f);
                }
            }
        }
        foreach(int m in c.Marks){
            var crown=HcCrown(c,m);var q=HcFoot(c,m);var p=HcChest(c,m);
            if(OldGrowthBonus&&m==c.Marks[0]){
                HcWake(f,"Unwind",HcLob(crown,q,.476f),1.173f,.307f,11,.932f,BudGreen,CorkBrown);
            }
            Rift(f,q,3.949f,1.267f,2.587f,BudGreen);
            var hook=K9Rise(f,"Heave",q,2.677f,1.412f,.188f,1.984f,.388f);
            for(int j=-1;j<=1;j++){
                var a=q+x*.546f*j;var b=p+x*.662f*j+SZ*.951f;
                On(f.Limb("Barb",a-SZ*.214f,b,.684f,CorkBrown,Surface.Bark,kind:Shape.Cone),hook);
                On(f.Limb("Budding tip",b-SZ*.419f,b+SZ*.192f,.239f,BudGreen,Surface.Folio,kind:Shape.Cone),hook);
            }
            Brief(f.Light("Heave",p,3.487f,BudGreen,Surface.Starburst,.923f),1.567f,.354f);
            Slivers(f,p,dir,1.617f,16,Strata,1.588f,.266f);
        }
        return .906f;
    }

    float SolarClearing(Casting c)
    {
        c.Beats(.857f,1.219f,1.756f,2.873f);
        var f=c.Stage(0,c.Centre);f.Lasts(2.873f);f.Tone=null;
        var cam=HcCam(c);var x=HcAcross(cam);var hand=HcFrame(c).Hand;
        var sky=SZ*3.895f+cam*.392f;
        // Keep the party and both shafts in view for the reflected strike.
        var flare=Brief(f.Light("High sun",sky,5.386f,GoldenSun,Surface.Spark,.949f),1.333f,.684f);
        HcLamp(flare,c,GoldenSun,10.224f,4.34f,.12f,.538f);
        HcCharge(f,c,hand,SapGold,GoldenSun,.48f);
        var flight=HcLob(hand,sky,.888f);
        HcWake(f,"Sun",flight,.137f,.576f,26,1.432f,GoldenSun,Sunstone);
        var seed=HcRide(f,"Daybreak",flight,.051f,.137f,.576f);
        var sun=Brief(On(f.Light("Sun disc",hand,4.508f,GoldenSun,Surface.Corona,.981f),seed),.051f,2.31f,.161f);
        sun.Sparks=(SapGold,27,1.642f,.51f);
        HcLamp(seed,c,GoldenSun,8.581f,3.156f,.089f,2.131f);
        var iris=f.Hub("Oculus",sky);
        iris.Sizes.AddRange([(0,.001f),(.592f,.001f),(.984f,1),(1.814f,1),(2.265f,.001f)]);
        iris.Hinge=SZ;iris.Turn.AddRange([(0,0),(.591f,0),(1.328f,101),(1.819f,121),(2.219f,228)]);
        for(int j=0;j<14;j++){
            var dir=x.Rotated(SZ,j*Mathf.Tau/14);
            var side=SZ.Cross(dir);
            var a=sky+dir*1.138f;
            var tip=a+dir*1.494f+side*.972f;
            On(f.Limb("Filigree",a,tip,.177f,CorkBrown,Surface.Bark),iris);
            On(f.Limb("Gilding",a+SZ*.098f,tip+SZ*.098f,.077f,SapGold,Surface.Mint),iris);
            On(f.Limb("Ray",tip,tip+dir*.934f,.287f,GoldenSun,Surface.Mint,kind:Shape.FacetedBlade),iris);
            On(f.Ovoid("Leaf",a.Lerp(tip,.587f)+side*.214f,tip-a,.472f,1.352f,j%2==0?FernGreen:BudGreen,Surface.Folio),iris);
        }
        var band=On(f.Add("Solstice",Shape.Torus,sky,2.47f,2.47f,Sunstone,Surface.Bronze),iris);
        band.Thickness=.124f;band.Segments=48;
        foreach(int m in c.Marks){
            var q=HcFoot(c,m);var p=HcChest(c,m);
            var hole=sky+q*.681f;
            var rim=On(f.Add("Aperture",Shape.Torus,hole,1.391f,1.391f,Sunstone,Surface.Mint),f.Hub("Locus",hole));
            rim.Thickness=.09f;rim.Segments=32;Brief(rim,.912f,1.21f,.218f);
            Brief(f.Floor("Target",q+SZ*.101f,2.788f,GoldenSun,Surface.Sundial,.932f),.933f,1.298f,.159f);
            for(int k=0;k<5;k++){
                var shift=x.Rotated(SZ,k*Mathf.Tau/4)*.431f;
                var a=hole+(k==0?Vector3.Zero:shift);
                var b=q+(k==0?Vector3.Zero:shift*1.733f)+SZ*.111f;
                var ray=HcGrow(f.Limb("Sunshaft",a,b,k==0?.737f:.153f,k==0?GoldenSun:Sunstone,Surface.Mint,.823f),
                    1.213f,.385f,2.117f,.061f);
                ray.Sizes.AddRange([(.593f,1),(.875f,.001f)]);
                ray.UvScroll=new(0,-3.413f);
            }
            var scorch=Brief(f.Floor("Scorch",q+SZ*.089f,3.384f,HeartCoal,Surface.Fracture,.968f),1.581f,1.138f,.031f);
            scorch.Blend=Blend.Alpha;scorch.FadeOut=.532f;
            Brief(f.Light("Flare",p,4.88f,GoldenSun,Surface.Starburst,.976f),1.566f,.417f,.074f).Sparks=(SapGold,42,3.11f,.55f);
            HcBurst(c,Places[m],1.6f,3,9);
        }
        for(int i=0;i<OldGrowthWards.Length;i++){
            int m=OldGrowthWards[i];var p=HcChest(c,m);var a=HcFoot(c,c.Marks[i%c.Marks.Length])+SZ*.29f;
            AmberSkin(f,p,Sunstone,2.548f,.044f,2.699f);
            var reflection=HcLob(a,p,1.257f);
            HcWake(f,"Reflection",reflection,1.659f,.342f,18,1.081f,Sunstone,GoldenSun);
            Brief(f.Light("Redirection",p,2.712f,GoldenSun,Surface.Spark,.951f),1.986f,.538f);
        }
        return 1.219f;
    }

    float LastSeed(Casting c)
    {
        c.Beats(.671f,.953f,1.766f,2.931f);
        int m=c.Marks[0];
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.931f);
        var cam=HcCam(c);var x=HcAcross(cam);var hand=HcFrame(c).Hand+SZ*.54f;
        var ground=HcFoot(c,m)+cam*.112f-x*1.219f;
        StrataShot(c,Places[m],12.633f);
        var amber=new Color("d78136");
        var path=HcLob(hand,ground+SZ*.774f,1.363f);
        Brief(f.Light("Sap",hand,3.056f,PlumSap,Surface.Spark,.966f),.037f,.943f).Sparks=(PlumSap,31,1.585f,.562f);
        var acorn=HcRide(f,"Last seed",path,.156f,.953f,.647f);
        acorn.Sizes.AddRange([(0,.009f),(.474f,1)]);
        acorn.Path.AddRange([ground+SZ*.638f,ground+SZ*.711f,ground-SZ*2.542f]);
        acorn.PathAt.AddRange([1.532f,1.641f,2.142f]);
        acorn.Hinge=cam;acorn.Turn.AddRange([(0,-43),(.757f,-22),(1.429f,9),(1.615f,0)]);
        On(f.Ovoid("Kernel",hand,SZ,1.616f,2.143f,amber,Surface.Carving),acorn);
        On(f.Limb("Point",hand-SZ*.649f,hand-SZ*1.238f,.97f,amber,Surface.Carving,kind:Shape.Cone),acorn);
        On(f.Ovoid("Cup",hand+SZ*.693f,SZ,1.873f,1.175f,HeartCoal,Surface.Bark),acorn);
        for(int j=0;j<14;j++){
            var dir=x.Rotated(SZ,j*Mathf.Tau/14);
            var a=hand+dir*.849f+SZ*.527f;
            On(f.Ovoid("Scale",a,dir+SZ,.429f,.692f,j%2==0?CorkBrown:Strata,Surface.Bark),acorn);
            if(j%2==0)On(f.Limb("Vein",hand+dir*.82f+SZ*.313f,hand+dir*.636f-SZ*.666f,.076f,PlumSap,Surface.Mint),acorn);
        }
        On(f.Limb("Stem",hand+SZ*1.151f,hand+SZ*1.597f+x*.307f,.219f,CorkBrown,Surface.Bark),acorn);
        On(f.Ovoid("Bud",hand+SZ*1.466f-x*.138f,SZ-x,.367f,.823f,BudGreen,Surface.Folio),acorn);
        HcWake(f,"Orbit",path,.964f,.633f,21,1.307f,PlumSap,HeartCoal);
        Rift(f,ground,3.976f,.71f,2.818f,PlumSap);
        for(int i=0;i<9;i++){
            var dir=x.Rotated(SZ,i*Mathf.Tau/9);
            var at=ground+dir*1.193f;
            var lip=K9Rise(f,"Hollow",at,1.166f,.842f+i*.03f,.312f,2.273f+i*.015f,.308f);
            lip.Hinge=SZ.Cross(dir);
            lip.Turn.AddRange([(0,24),(1.902f,24),(2.304f,-55)]);
            On(f.Limb("Cup wall",at-SZ*.33f,at+SZ*.961f,.816f,HeartCoal,Surface.Bark),lip).Segments=7;
            On(f.Ovoid("Edge",at+SZ*.893f,SZ,.794f,.207f,PlumSap,Surface.Mint),lip);
        }
        if(OldGrowthBonus){
            var bad=HcChest(c,m)+HcCam(c)*.42f;
            Brief(f.Light("Cleanse",bad,2.326f,MoonMist,Surface.Spark,.973f),1.199f,.348f);
        }
        Brief(f.Light("Seat",ground+SZ*.829f,3.378f,PlumSap,Surface.Corona,.988f),1.559f,.945f).Sparks=(PlumSap,26,1.657f,.519f);
        var shoot=HcGrow(f.Limb("Life",ground,ground+SZ*1.216f,.161f,BudGreen,Surface.Folio),2.251f,.206f,2.892f,.196f);
        shoot.Sizes.AddRange([(.426f,1),(.63f,.02f)]);
        for(int j=-1;j<=1;j++){
            var a=ground+SZ*(1.423f-.229f*Math.Abs(j))+x*.568f*j+cam*.446f;
            var bud=HcGrow(f.Ovoid("Three turns",a,SZ+x*j,.368f,.646f,BudGreen,Surface.Mint),1.983f+.136f*j,.121f,2.857f,.172f);
            bud.Travel=SZ*.416f;
            Brief(f.Light("Glow",a,1.343f,GoldenSun,Surface.Spark,.921f),1.98f+.136f*j,.624f);
        }
        return .953f;
    }

    float RootBastion(Casting c)
    {
        c.Beats(.879f,1.203f,1.824f,2.883f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.883f);
        var trunk=W(c.Source-c.Centre);var cam=HcCam(c);var x=HcAcross(cam);
        Rift(f,trunk,5.837f,.036f,2.772f,SapGold);
        foreach(int m in c.Marks){
            var q=HcFoot(c,m);
            Scored(f,"Stress",[trunk+SZ*.119f,trunk.Lerp(q,.341f)+x*.561f+SZ*.139f,trunk.Lerp(q,.614f)-x*.446f+SZ*.158f,q+SZ*.123f],
                .138f,Sunstone,.258f,.741f,.921f);
            HcWake(f,"Challenge",HcLob(trunk+SZ*.83f,HcChest(c,m),.729f),1.193f,.407f,17,1.097f,LavaVein,Strata);
        }
        for(int i=0;i<8;i++){
            var d=x.Rotated(SZ,i*Mathf.Tau/8);
            var a=trunk+d*1.866f;
            var root=K9Rise(f,"Knee",a,3.547f,.311f+i*.059f,.519f,2.047f+.025f*i,.373f);
            root.Hinge=SZ.Cross(d);
            root.Turn.AddRange([(0,24),(1.211f,24),(1.593f,-4),(1.711f,3),(1.843f,0),(2.123f,27)]);
            var b=a+SZ*1.096f+d*.337f;
            var elbow=b+SZ*.987f-d*.142f;
            var tip=elbow-d*.691f+SZ*.754f;
            On(f.Limb("Buttress",a-SZ*.223f,b,.691f,CorkBrown,Surface.Bark),root);
            On(f.Ovoid("Joint",b,SZ,.829f,.773f,Strata,Surface.Bark),root);
            On(f.Limb("Rib",b,elbow,.542f,CorkBrown,Surface.Bark),root);
            On(f.Limb("Thorn",elbow,tip,.526f,Strata,Surface.Bark,kind:Shape.Cone),root);
            On(f.Limb("Sap",b+d*.307f,elbow+d*.212f,.139f,Sunstone,Surface.Mint),root);
        }
        var front=trunk+(cam+x*.446f).Normalized()*2.071f;
        var plate=K9Rise(f,"Boss",front,2.187f,.711f,.496f,2.281f,.383f);
        for(int j=-1;j<=1;j++){
            var a=front+x*j*.531f;
            On(f.Limb("Plate",a-SZ*.156f,a+SZ*(1.827f-.393f*j*j),.614f,Strata,Surface.Bark),plate).Segments=6;
        }
        On(f.Ovoid("Core",front+SZ*.937f+cam*.327f,cam,.741f,.516f,Sunstone,Surface.Mint),plate);
        Brief(f.Light("Lock",front+SZ*.944f+cam*.617f,3.216f,Sunstone,Surface.Spark,.924f),1.568f,.457f);
        AmberSkin(f,trunk+SZ*1.259f,Sunstone,4.119f,1.592f,2.796f);
        return 1.203f;
    }
}
