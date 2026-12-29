using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record GroveCase(bool Awakened,bool Success,bool Rescue,int[] Guarded,Dictionary<int,int> Penalties);
    public GroveCase? GroveStudy;
    static readonly Color GrovePith=new("faffbf"), GroveSap=new("a7eb4f"), GroveBark=new("653c28"),
        GroveMoss=new("397c40"), GroveLight=new("70f9bd"), GroveWater=new("83deff");

    // All measures are in the stage's space. Move the light on the same
    // curve as the seed so even the rear row sees where it came from.
    static void SapDrop(Sculpt f,Vector3 a,Vector3 b,Vector3 curl,float start,float land,float size,Color hue)
    {
        var arc=HcBend(a,b,curl);
        var drop=HcRide(f,"Drop",arc,start,start,land-start);
        var core=On(f.Ovoid("Heart",a,SZ,size,size,GrovePith,Surface.Mint),drop);
        HcSpan(core,start,land+.032f,.032f);
        Brief(On(f.Light("Light",a,size*4,hue,Surface.Spark,.936f),drop),start,land-start+.17f);
        for(int i=0;i<7;i++)
            Brief(f.Light("Dew",arc(i/7f),size*2.16f,hue,Surface.Spark,.769f),start+i*(land-start)/7,.233f).GrowTo=.17f;
    }

    void SapMend(Casting c,Sculpt f,int m,float t,Color hue,float scale=1)
    {
        var p=HcChest(c,m)+HcCam(c)*.452f;
        var seed=Brief(f.Light("Restored",p,2.742f*scale,hue,Surface.Spark,.987f),t-.02f,.472f,.342f);
        seed.Sparks=(GrovePith,18,1.572f,.793f);
        foreach(bool up in new[]{true,false}){
            var cross=Brief(f.Limb("Health",p-(up?SZ:HcAcross(HcCam(c)))*.478f*scale,
                p+(up?SZ:HcAcross(HcCam(c)))*.478f*scale,.218f*scale,GrovePith,Surface.Mint,.924f),t,.56f,.312f);
            cross.Travel=SZ*.753f;
        }
    }

    static void SapWard(Sculpt f,Vector3 p,float t,float end,Color edge)
    {
        var guard=HcSpan(f.Ovoid("Ward",p,SZ,2.118f,2.584f,edge,Surface.Plasma,.394f),t,end,.282f);
        guard.Sizes.AddRange([(0,.281f),(.165f,1.09f),(.243f,1)]);
        Brief(f.Light("Seal",p+SZ*.94f,1.816f,GrovePith,Surface.Starburst,.941f),t+.063f,.439f);
    }

    float PodSling(Casting c)
    {
        c.Beats(.27f,.424f,.826f,1.475f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(1.475f);
        var (hand,d,left)=HcFrame(c);var target=c.Marks[0];var chest=HcChest(c,target);
        var at=hand+d*.94f+SZ*.24f;var cam=HcCam(c);
        Brief(f.Light("Sap",hand,2.156f,GroveSap,Surface.Spark,.967f),.008f,.563f);
        var hinge=f.Hub("Hinge",hand);
        hinge.Sizes.AddRange([(0,.001f),(.04f,.001f),(.261f,1),(.786f,1),(1.052f,.001f)]);
        On(f.Limb("Stem",hand,at-d*.643f,.138f,GroveMoss,Surface.Bark),hinge);
        for(int sign=-1;sign<=1;sign+=2){
            var start=at-d*.716f;
            var lid=On(f.Hub("Lid",start),hinge);lid.Hinge=left;
            lid.Turn.AddRange([(0,0),(.271f,0),(.397f,sign*35),(.529f,sign*28),(.816f,sign*11),(.998f,sign*76)]);
            On(f.Ovoid("Hull",at+SZ*sign*.12f,d,.491f,1.723f,sign<0?GroveMoss:GroveSap,Surface.Folio),lid);
            On(f.Limb("Piping",start+cam*.19f,at+cam*.21f+d*.822f,.079f,GrovePith,Surface.Mint),lid);
        }
        Brief(f.Light("Recall",hand,2.344f,GroveSap,Surface.Spark,.938f),.688f,.665f,.52f);
        Brief(f.Light("Launch",at,2.321f,GrovePith,Surface.Starburst,.972f),.389f,.258f);
        var path=HcBend(at,chest,SZ*.947f+left*.68f);
        var pea=HcRide(f,"Pea",path,.151f,.424f,.296f);
        pea.Sizes.AddRange([(0,.01f),(.192f,1)]);
        HcSpan(On(f.Ovoid("Pea skin",at,SZ,.641f,.641f,GroveSap,Surface.Mint),pea),.151f,.739f,.02f);
        Brief(On(f.Light("Sun side",at,1.812f,GrovePith,Surface.Spark,.863f),pea),.381f,.46f);
        HcWake(f,"Curve",path,.424f,.296f,8,.583f,GroveSap,GroveMoss);
        Brief(f.Light("Split",chest+cam*.41f,2.94f,GrovePith,Surface.Starburst,.914f),.704f,.287f).Sparks=(GroveSap,17,2.81f,.981f);
        var floor=HcFoot(c,target);
        foreach(int side in new[]{-1,1}){
            var half=f.Ovoid("Cotyledon",chest,left,.37f,.238f,GroveSap,Surface.Folio);
            Arc(half,chest,floor+HcAcross(cam)*side*.896f-SZ*.38f,.43f,8);
            Brief(half,.72f,.411f);half.SwingDegrees=231*side;
        }
        if(GroveStudy?.Success==true){
            var sap=Brief(f.Floor("Sticky sap",floor+SZ*.116f,2.538f,GroveSap,Surface.Accretion,.76f),.806f,.669f,.13f);
            sap.SpinDegreesPerSecond=-86;
        }
        HcBurst(c,HcWorld(target),.72f,.779f,3);
        return .424f;
    }

    float TwinSprouts(Casting c)
    {
        c.Beats(.532f,.764f,1.242f,2.12f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.12f);
        var cam=HcCam(c);var x=HcAcross(cam);var hand=HcFrame(c).Hand;
        Brief(f.Light("Sow",hand,1.778f,GroveSap,Surface.Spark,.936f),0,.39f);
        int i=0;
        foreach(int m in c.Marks){
            float plant=.183f+.047f*i++;
            var spot=HcFoot(c,m)-x*1.126f+cam*.249f;
            SapDrop(f,hand,spot,SZ*.778f,.025f,plant,.194f,GroveSap);
            var bed=c.Stage(plant-.07f,c.Centre);
            Ground(bed,spot,1.619f,GroveMoss,GrovePith,false,1.79f);bed.Lasts(1.79f);
            var stem=K9Rise(f,"Sprout",spot,2.151f,plant,.312f,1.319f,.379f);
            stem.Hinge=cam;stem.Turn.AddRange([(0,0),(.542f,0),(.771f,23),(.911f,-9),(1.156f,4),(1.369f,0)]);
            for(int j=-1;j<=1;j+=2){
                var bud=spot+SZ*1.241f+x*j*.326f;
                On(f.Limb("Stem",spot-SZ*.36f,bud,.137f,GroveMoss,Surface.Bark),stem);
                On(f.Ovoid("Ear",bud-SZ*.389f+x*j*.177f,x*j+SZ*.26f,.356f,.867f,GroveSap,Surface.Folio),stem);
                On(f.Ovoid("Bud",bud,SZ,.532f,.642f,GroveSap,Surface.Mint),stem);
                On(f.Ovoid("Eye",bud+cam*.254f,SZ,.105f,.15f,GroveBark,Surface.Plain),stem);
            }
            var flower=spot+SZ*1.321f+x*.481f;
            Brief(f.Light("Cast pollen",flower,2.163f,GrovePith,Surface.Spark,.887f),.697f,.364f).Sparks=(GroveSap,24,1.063f,.487f);
            SapDrop(f,flower,HcChest(c,m),SZ*.622f,.764f,1.05f,.249f,GrovePith);
            SapMend(c,f,m,1.05f,GroveLight);
            var pulse=Brief(f.Floor("Second leaf",HcFoot(c,m)+SZ*.083f,2.248f,GroveLight,Surface.Wave,.928f),1.268f,.748f,.309f);
            pulse.Travel=SZ*.716f;
            SapWard(f,HcChest(c,m),1.342f,2.011f,GrovePith);
        }
        return .764f;
    }

    float YearPulse(Casting c)
    {
        c.Beats(.53f,.776f,1.228f,2.076f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.076f);
        var p=HcFoot(c,c.Who.Id)+W(c.Facing)*3.974f;
        var hand=HcFrame(c).Hand;var honey=new Color("ffbd55");
        SapDrop(f,hand,p,SZ*.483f,.011f,.234f,.26f,honey);
        var bed=c.Stage(.128f,c.Centre);bed.Lasts(1.91f);
        Ground(bed,p,3.711f,GroveBark,honey,false,1.91f);
        var root=K9Rise(f,"Stump",p,1.991f,.235f,.295f,1.367f,.354f);
        On(f.Limb("Heartwood",p,p+SZ*1.257f,2.364f,GroveBark,Surface.Bark),root);
        var cut=p+SZ*1.259f;
        On(f.Limb("Cut",cut,cut+SZ*.093f,2.213f,new Color("d79d63"),Surface.Plank),root);
        for(int j=0;j<9;j++){
            var v=new Vector3(MathF.Cos(j*MathF.Tau/9),MathF.Sin(j*MathF.Tau/9),0);
            On(f.Limb("Root",p+v*.877f+SZ*.651f,p+v*1.687f-SZ*.154f,.529f,GroveBark,Surface.Bark,kind:Shape.Cone),root);
            On(f.Ovoid("Moss",cut+v*1.063f,SZ,.484f,.271f,GroveMoss,Surface.Folio),root);
        }
        for(int j=0;j<4;j++){
            float width=.285f+j*.478f;
            var year=On(f.Add("Year",Shape.Torus,cut+SZ*.134f,width,width,GroveBark,Surface.Carving),root);
            year.Thickness=.072f;
            if(j==3)year.Sizes.AddRange([(0,.001f),(.558f,.001f),(.772f,1)]);
        }
        var flash=Brief(f.Floor("Time",cut+SZ*.193f,2.288f,honey,Surface.Wave,.977f),.536f,.675f,.094f);
        flash.GrowTo=1.497f;
        foreach(int m in c.Marks){
            var pt=HcChest(c,m);
            SapDrop(f,cut+SZ*.21f,pt,SZ*.48f,.776f,1.05f,.207f,honey);
            SapMend(c,f,m,1.05f,GroveLight,.797f);
            if(GroveStudy?.Guarded.Contains(m)==true){
                var baseRing=HcFoot(c,m)+SZ*.196f;
                foreach(int i in new[]{0,1}){
                    var band=Brief(f.Add("Duration",Shape.Torus,baseRing+SZ*i*.311f,1.789f,1.789f,i==0?GroveWater:honey,Surface.Mint,default,.894f),
                        i==0?.014f:1.127f,i==0?1.924f:.811f,.417f);
                    band.Thickness=.088f;band.FadeOut=.321f;
                }
            }
        }
        return .776f;
    }

    // Keep the count on the same side of the body in both cleanse shots.
    // Only the penalty actually removed gets drawn into the wash.
    void RinseMarks(Casting c,Sculpt f,int m,bool rinseAll)
    {
        var cam=HcCam(c);var x=HcAcross(cam);
        int count=GroveStudy?.Penalties.GetValueOrDefault(m)??0;
        for(int k=0;k<count;k++){
            bool washed=rinseAll||k==0;
            float start=rinseAll?.791f+.068f*k:1.247f;
            float end=washed?start+.158f:2.572f;
            var p=HcChest(c,m)+cam*.436f+x*(k==0?-.263f:.263f)+SZ*.122f;
            if(!washed)continue;
            var stain=HcSpan(f.Hub("Burden",p),.034f,end,.064f);HcSpan(On(f.Light("Grime",p,1.13f,new Color("fa225c"),Surface.Smoke,.89f),stain),.034f,end,.068f);HcSpan(On(f.Ovoid("Grime bead",p,SZ,.29f,.36f,new Color("8c1636"),Surface.Mint),stain),.034f,end,.068f);
            {
                stain.Path.AddRange([p,p,p-SZ*.842f]);stain.PathAt.AddRange([0,start-.034f,end-.034f]);
                Brief(f.Light("Rinsed",p-SZ*.725f,1.342f,GroveWater,Surface.Spark,.964f),start+.049f,.182f);
            }
        }
    }

    float TinnedRain(Casting c)
    {
        c.Beats(.451f,.538f,1.202f,2.058f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.058f);
        var tin=new Color("b8ced0");var rim=new Color("324b62");
        var cam=HcCam(c);var x=HcAcross(cam);
        var p=SZ*3.812f-x*1.106f;
        var hand=HcFrame(c).Hand;
        SapDrop(f,hand,p,SZ*.731f,.009f,.208f,.37f,GroveWater);
        var swirl=Brief(f.Light("Gather",p,3.63f,GroveWater,Surface.Spark,.978f),.153f,.442f,.431f);
        swirl.Sparks=(GroveWater,25,1.378f,.841f);
        var can=f.Hub("Watering can",p);can.Hinge=cam;
        can.Turn.AddRange([(0,0),(.404f,0),(.547f,52),(1.077f,52),(1.322f,0)]);
        can.Sizes.AddRange([(0,.001f),(.173f,.001f),(.425f,1),(1.399f,1),(1.736f,.001f)]);
        On(f.Limb("Tin",p-SZ*.655f,p+SZ*.655f,1.403f,tin,Surface.Runestone),can);
        foreach(int i in new[]{-1,1}){
            var band=On(f.Add("Seam",Shape.Torus,p+SZ*i*.563f,.724f,.724f,rim,Surface.Bronze),can);
            band.Thickness=.091f;
        }
        On(f.Limb("Emblem",p+cam*.661f-SZ*.083f,p+cam*.683f+SZ*.082f,.298f,GroveWater,Surface.Mint),can);
        var handle=On(f.Add("Loop",Shape.Torus,p-x*.773f+SZ*.088f,.554f,.554f,rim,Surface.Bronze,Aim(cam)),can);
        handle.Thickness=.091f;
        var spout=x*1.849f+SZ*.583f;
        On(f.Limb("Neck",p+x*.594f-SZ*.441f,p+spout,.216f,tin,Surface.Runestone),can);
        On(f.Limb("Brace",p+x*.63f+SZ*.364f,p+x*1.314f+SZ*.117f,.081f,rim,Surface.Bronze),can);
        On(f.Ovoid("Rose",p+spout,x+SZ*.696f,.68f,.412f,rim,Surface.Runestone),can);
        var nozzle=p+new Basis(cam,Mathf.DegToRad(52))*spout;
        Brief(f.Light("Flow",nozzle,1.276f,GroveWater,Surface.Spark,.933f),.518f,.644f);
        int n=0;
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m);
            RinseMarks(c,f,m,true);
            float go=.544f+n++*.051f;
            for(int j=0;j<11;j++){
                var to=foot+SpScatter(j,.551f)+SZ*.14f;
                float at=go+j*.033f;
                var arc=HcBend(nozzle,to,x*.38f+SZ*.432f);
                var carrier=HcRide(f,"Spray",arc,at,at,.34f,SZ);
                var bead=On(f.Ovoid("Bead",nozzle,SZ,.113f,.372f,new Color("268eb0"),Surface.Mint),carrier);
                HcSpan(bead,at,at+.347f,.034f);
                var glint=On(f.Ovoid("Edge",nozzle+cam*.058f,SZ,.062f,.328f,GroveWater,Surface.Mint,.834f),carrier);
                HcSpan(glint,at,at+.344f,.041f);
            }
            SapMend(c,f,m,1.05f,GroveLight);
            Brief(f.Floor("Splash",foot+SZ*.084f,2.618f,GroveWater,Surface.Accretion,.723f),go+.283f,.942f,.29f);
        }
        Brief(f.Light("Drain",p,3.9f,GroveWater,Surface.Spark,.947f),1.278f,.751f,.481f);
        for(int j=0;j<15;j++){
            float a=j*MathF.Tau/15;
            var q=p+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*1.106f;
            SapDrop(f,q,p-SZ*1.146f,(q-p).Cross(SZ)*.747f,1.306f+j*.022f,1.91f,.134f,GroveWater);
        }
        return .538f;
    }

    float SeedMantle(Casting c)
    {
        c.Beats(.698f,.939f,1.829f,2.627f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.627f);
        var cam=HcCam(c);var x=HcAcross(cam);var m=c.Marks[0];
        var p=HcFrame(c).Hand+SZ*.428f;
        var honey=new Color("ffa964");var bark=new Color("ab5528");
        var dest=HcChest(c,m);
        FurnaceShot(c,Places[m],5.88f,10.78f,.968f);
        var shell=HcRide(f,"Cotyledons",HcLob(p,dest,1.34f),0,.939f,.477f);
        var seed=Brief(On(f.Light("Fire nut",p,3.273f,honey,Surface.Spark,.965f),shell),.01f,1.826f,.34f);
        seed.Sparks=(GrovePith,22,1.158f,.81f);
        for(int j=-1;j<=1;j+=2){
            var wing=On(f.Hub("Half",p),shell);
            wing.Path.AddRange([p-SZ*.62f,p,p,p+x*j*1.402f+SZ*.436f,p+x*j*.951f,p+x*j*.822f]);
            wing.PathAt.AddRange([.192f,.686f,1.049f,1.337f,1.593f,1.849f]);
            wing.Hinge=cam;
            wing.Turn.AddRange([(.174f,-j*63),(.633f,j*14),(.914f,j*14),(1.32f,-j*32),(1.582f,0)]);
            wing.Sizes.AddRange([(0,.001f),(.161f,.001f),(.612f,.739f),(1.441f,1),(1.619f,1),(1.885f,.001f)]);
            for(int k=-2;k<=2;k++){
                var v=p+x*j*(.391f-.071f*k*k)+SZ*k*.411f;
                On(f.Ovoid("Shell",v,cam,.621f,1.343f,bark,Surface.Bark),wing);
                On(f.Ovoid("Raised lip",v+x*j*.219f,cam,.224f,1.251f,honey,Surface.Bronze),wing);
            }
            Brief(f.Light("Fuse",dest+x*j*.898f+cam*.233f,2.407f,honey,Surface.Spark,.932f),1.524f,.624f);
        }
        SapWard(f,dest,1.558f,2.613f,honey);
        Brief(f.Floor("Immunity",HcFoot(c,m)+SZ*.111f,2.609f,GrovePith,Surface.Wave,.798f),1.648f,.871f,.313f).Travel=SZ*.346f;
        return .939f;
    }

    float RainVeils(Casting c)
    {
        c.Beats(.692f,.854f,1.784f,2.671f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.671f);
        var hand=HcFrame(c).Hand;var x=HcAcross(HcCam(c));
        var cloud=new Color("4a74cc");
        var lift=Brief(f.Light("Mist",hand,2.183f,GroveWater,Surface.Smoke,.86f),.007f,.783f,.38f);
        lift.Travel=SZ*1.928f;
        int lane=0;
        foreach(int m in c.Marks){
            var p=HcFoot(c,m);var sky=p+SZ*(3.286f+.143f*lane);
            HcWake(f,"Gather",HcLob(hand+SZ*.293f,sky,.681f),.099f,.392f,7,1.119f,GroveWater,cloud);
            RinseMarks(c,f,m,false);
            for(int j=-3;j<=3;j++){
                var puff=Brief(f.Light("Shower",sky+x*j*.235f+SZ*(j%2*.125f),1.361f,GroveWater.Lerp(cloud,.5f+j*.123f),Surface.Smoke,.855f),
                    .451f+Math.Abs(j)*.036f,1.837f,.15f);
                puff.Blend=Blend.Alpha;puff.GrowTo=1.436f;puff.FadeOut=.541f;
                puff.Path.AddRange([puff.Origin,puff.Origin,puff.Origin+x*(j*.266f+.661f)+SZ*.166f]);
                puff.PathAt.AddRange([0,1.13f,1.837f]);
            }
            for(int j=0;j<37;j++){
                var v=SpScatter(j,.868f);
                float time=.814f+lane*.043f+j*.023f;
                var drop=Brief(f.Streak("Streak",sky+v,sky+v-SZ*.664f,.314f,j%3==0?GrovePith:GroveWater,.984f,Surface.Wake),time,.423f);
                drop.Path.AddRange([drop.Origin,drop.Origin-SZ*3.15f]);drop.PathAt.AddRange([0,.422f]);
                drop.FadeOut=.057f;drop.Lavish=j%3==2;
            }
            var water=Brief(f.Floor("Drip",p+SZ*.136f,2.573f,GroveWater,Surface.Wave,.773f),1.193f,1.271f,.219f);
            water.SpinDegreesPerSecond=-59;
            SapMend(c,f,m,1.6f,GroveLight);
            lane++;
        }
        return .854f;
    }

    float UnfurlDew(Casting c)
    {
        c.Beats(.891f,1.21f,1.753f,2.675f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.675f);
        int m=c.Marks[0];var x=HcAcross(HcCam(c));var face=HcCam(c);
        var soil=HcFoot(c,m)-x*1.645f;var chest=HcChest(c,m);var sun=new Color("ffea6a");
        FurnaceShot(c,Places[m],5.683f,10.691f,1.42f);
        SapDrop(f,HcFrame(c).Hand,soil,SZ*1.152f,.019f,.417f,.359f,sun);
        var bed=c.Stage(.305f,c.Centre);Ground(bed,soil,3.041f,GroveMoss,GroveSap,false,2.318f);bed.Lasts(2.318f);
        var root=K9Rise(f,"Crozier",soil,4.133f,.448f,.515f,1.827f,.484f);
        // Each joint straightens in order. Sample the same joint angles for the
        // dew release, so the bead starts on the moving lip of the fiddlehead.
        const int count=15;
        const float len=.267f;
        Piece last=root;
        var release=soil;float bend=0;
        for(int j=0;j<count;j++){
            var v=soil+SZ*len*j;
            var node=On(f.Hub("Furl",v),last);
            node.Hinge=face;
            float tucked=j<4?0:31;
            float unfurled=j==0?-16:j<9?1.287f:13.1f;
            float flick=j>=9?5.643f:0;
            float open=.461f+.026f*j,fold=1.922f-.018f*j;
            node.Turn.AddRange([(0,tucked),(open,tucked),(open+.244f,unfurled),(1.134f,unfurled),
                (1.21f,unfurled+flick),(1.389f,unfurled-3),(fold,unfurled),(fold+.314f,tucked)]);
            bend+=unfurled+flick;
            release+=new Basis(face,Mathf.DegToRad(bend))*SZ*len;
            On(f.Limb("Stipe",v-SZ*.052f,v+SZ*len,.233f-j*.007f,GroveMoss,Surface.Bark),node);
            if(j is >=2 and <=12){
                var side=(j%2==0?1:-1);
                var axis=(x*side+SZ*.446f+face*.269f).Normalized();
                var pin=On(f.Hub("Growth",v),node);
                pin.Sizes.AddRange([(0,.002f),(open,.002f),(open+.274f,1),(fold,1),(fold+.235f,.002f)]);
                On(f.Ovoid("Pinna",v+axis*.417f,axis,.348f,1.038f,GroveMoss.Lerp(GroveSap,j*.061f),Surface.Folio),pin);
                On(f.Limb("Vein",v+face*.105f,v+axis*.885f+face*.105f,.068f,GrovePith,Surface.Mint),pin);
            }
            last=node;
        }
        var tip=soil+SZ*len*count;
        Brief(On(f.Light("Nectar",tip,2.11f,sun,Surface.Spark,.948f),last),.837f,.633f,.04f);
        SapDrop(f,release,chest,x*.47f+SZ*.346f,1.21f,1.6f,.394f,sun);
        SapMend(c,f,m,1.6f,GroveLight);
        for(int i=0;i<2;i++)for(int side=-1;side<=1;side+=2){
            var p=chest+face*.783f+SZ*(.12f+i*.433f);
            var wing=Brief(f.Limb("Advance",p+x*side*.446f,p+SZ*.331f,.178f,sun,Surface.Mint,.948f),1.663f+i*.089f,.737f);
            wing.Travel=SZ*.981f;
        }
        return 1.21f;
    }

    // Each side is a separate pleated surface. Both faces need normals as
    // the underside becomes visible when the blade rolls up.
    static void SapBlade(Sculpt f,Piece parent,Vector3 basePoint,Vector3 axis,Vector3 side,Vector3 normal,
        float width,Color body,Color veins,float rise)
    {
        using var st=new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);
        Vector3 Point(float t,float r){
            float crest=MathF.Pow(Math.Max(.0001f,MathF.Sin(t*MathF.PI)),.77f);
            float fluting=.038f*MathF.Sin(16*MathF.PI*t)*r*crest;
            return axis*t+side*(width*crest*r)+normal*(rise*crest*(1-r*r)+fluting-.107f*t*t);
        }
        void Vertex(float t,float r){
            st.SetUV(new(t,r));
            st.AddVertex(Point(t,r));
        }
        for(int i=0;i<32;i++)for(int j=0;j<4;j++){
            float a=i/32f,b=(i+1)/32f,r=j/4f,s=(j+1)/4f;
            Vertex(a,r);Vertex(b,r);Vertex(a,s);
            Vertex(b,r);Vertex(b,s);Vertex(a,s);
            Vertex(a,s);Vertex(b,r);Vertex(a,r);
            Vertex(a,s);Vertex(b,s);Vertex(b,r);
        }
        st.GenerateNormals();
        var blade=On(f.Add("Blade",Shape.Rect,basePoint,width,axis.Length(),body,Surface.Folio),parent);
        // Rect supplies only the pivot. Unlike the default alpha card, both
        // folded faces have to write depth and contribute to the shadow.
        blade.Loft=st.Commit();blade.Blend=Blend.Solid;blade.FadeOut=.071f;
        for(int i=0;i<12;i++){
            var a=basePoint+Point(i/12f,0);
            On(f.Limb("Midrib",a,basePoint+Point((i+1)/12f,0),.068f,veins,Surface.Mint),parent);
        }
        for(int i=1;i<=6;i++){
            float start=i/8.562f;
            Vector3 Rib(float r)=>basePoint+Point(start+.139f*r,r)+normal*.025f;
            for(int j=0;j<4;j++)
                On(f.Limb("Branch",Rib(j*.217f),Rib((j+1)*.217f),.047f-.006f*j,veins,Surface.Mint),parent);
        }
    }

    float SplitRoot(Casting c)
    {
        c.Beats(.816f,1.054f,1.882f,2.677f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.677f);
        int m=c.Marks[0];var face=HcCam(c);var x=HcAcross(face);var p=HcFoot(c,m);
        var ivory=new Color("fff6d6");var gold=new Color("ffbd62");
        FurnaceShot(c,Places[m],5.96f,10.899f,1.149f);
        var hand=HcFrame(c).Hand;
        Brief(f.Floor("Vacant",p+SZ*.102f,2.445f,ivory,Surface.Wave,.784f),0,1.638f);
        SapDrop(f,hand,p+SZ*.17f,SZ*1.382f,.006f,.519f,.371f,ivory);
        var bed=c.Stage(.381f,c.Centre);Ground(bed,p,4.342f,GroveBark,gold,false,2.274f);bed.Lasts(2.274f);
        var baseRoot=K9Rise(f,"Root",p,3.329f,.466f,.384f,1.962f,.411f);
        for(int j=-1;j<=1;j+=2){
            var origin=p+x*j*.513f;
            var root=On(f.Hub("Door",origin),baseRoot);root.Hinge=face;
            root.Turn.AddRange([(0,0),(.79f,0),(1.187f,42*j),(1.665f,47*j),(1.926f,57*j)]);
            On(f.Limb("Split bark",origin-SZ*.261f,origin+SZ*1.568f,.698f,GroveBark,Surface.Bark,kind:Shape.Cone),root);
            var vein=origin+SZ*.611f;
            foreach(int side in new[]{-1,1})
                SapBlade(f,root,vein+face*.214f,SZ*2.216f-x*.279f*j,x*side,face,.716f,
                    side==j?ivory:new Color("f1d58a"),GroveBark,.222f);
        }
        var spirit=f.Hub("Return",p);
        spirit.Path.AddRange([p-SZ*1.62f,p,p]);spirit.PathAt.AddRange([.974f,1.5f,1.734f]);
        Brief(On(f.Ovoid("Body",p+SZ*.742f,SZ,.625f,1.268f,ivory,Surface.Plasma,.732f),spirit),1.03f,.62f);
        Brief(On(f.Ovoid("Face",p+SZ*1.502f,SZ,.49f,.489f,ivory,Surface.Plasma,.853f),spirit),1.03f,.62f);
        Brief(f.Light("Return light",p+SZ*.882f,3.943f,gold,Surface.Starburst,.958f),1.482f,.418f,.237f);
        Kits.Particles(this,2006,"impact",0,7,Places[m]+Vector3.Up*.176f,c.Clock.Real(1.6f),c.K,c.Tone);
        var bar=p+face*.851f+SZ*2.413f;
        HcSpan(f.Limb("Spent",bar-x*.751f,bar+x*.751f,.138f,new Color("192c3c"),Surface.Bronze),1.618f,2.528f,.281f);
        for(int i=-1;i<=1;i+=2)
            HcSpan(f.Ovoid("Stop",bar+x*i*.741f,SZ,.155f,.304f,ivory,Surface.Mint),1.618f,2.528f,.281f);
        if(GroveStudy?.Awakened==true)SapWard(f,HcChest(c,m),1.769f,2.599f,gold);
        return 1.054f;
    }

    float NightCanopy(Casting c)
    {
        if(GroveStudy?.Rescue!=true)return 0;
        c.Beats(.73f,.909f,1.844f,2.694f);
        var f=c.Stage(0,c.Centre);f.Tone=null;f.Lasts(2.694f);
        int m=c.Marks[0];var p=HcFoot(c,m);var face=HcCam(c);var x=HcAcross(face);
        var jade=new Color("358578");var ink=new Color("3a2055");var lilac=new Color("daaeff");
        var source=HcFrame(c).Hand+SZ*1.354f;
        var shade=p+SZ*2.537f;
        FurnaceShot(c,Places[m],6.326f,10.816f,1.315f,.544f);
        var hurt=Brief(f.Floor("Falling",p+SZ*.085f,2.512f,new Color("e22a53"),Surface.Wave,.927f),.004f,1.617f);
        hurt.GrowTo=.459f;
        SapDrop(f,HcFrame(c).Hand,source,x*.613f,.046f,.371f,.241f,lilac);
        Brief(f.Light("Shade",source,3.613f,lilac,Surface.Smoke,.819f),.234f,.583f,.414f).Blend=Blend.Alpha;
        var leaf=HcRide(f,"Yew",HcLob(source,shade,.936f),0,.909f,.583f);
        leaf.Hinge=face;
        leaf.Turn.AddRange([(0,75),(.317f,75),(.753f,27),(1.29f,-12),(1.529f,0),(1.922f,0),(2.374f,82)]);
        leaf.Sizes.AddRange([(0,.001f),(.298f,.001f),(.716f,1),(2.06f,1),(2.369f,.001f)]);
        On(f.Limb("Rachis",source+x*1.416f,source+x*1.993f,.139f,lilac,Surface.Mint),leaf);
        for(int j=-1;j<=1;j+=2){
            var half=On(f.Hub("Pleat",source),leaf);half.Hinge=x;
            half.Turn.AddRange([(0,82*j),(.453f,82*j),(.739f,14*j),(1.339f,0),(1.583f,-27*j),(1.893f,-18*j),(2.147f,81*j)]);
            SapBlade(f,half,source+x*1.461f,-x*3.486f,face*j,SZ,1.276f,
                jade.Lerp(ink,j==1?.391f:.212f),lilac,.278f);
        }
        var pool=Brief(f.Floor("Canopy",p+SZ*.103f,3.108f,ink,Surface.Veil,.86f),1.292f,.926f,.373f);
        pool.Blend=Blend.Alpha;
        SapDrop(f,shade,HcChest(c,m),face*.267f,1.465f,1.6f,.262f,GroveLight);
        SapMend(c,f,m,1.6f,GroveLight);
        var regen=Brief(f.Floor("Regenerate",p+SZ*.148f,2.411f,GroveLight,Surface.Wave,.917f),1.873f,.778f,.341f);
        regen.Travel=SZ*.851f;
        var dissolve=Brief(f.Light("Fold",shade,3.894f,lilac,Surface.Spark,.898f),2.036f,.649f,.232f);
        dissolve.Sparks=(lilac,32,1.891f,1.183f);
        return .909f;
    }
}
