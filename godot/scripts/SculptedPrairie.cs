using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    // Outcome fixtures come from the study tour. A later turn or a destruction
    // event is a separate action. Never spend a totem on the placement turn.
    public int[] ExtendedStudy=[];
    public bool FlintBreak;

    float KnapStone(Casting c)
    {
        c.Beats(.29f,.39f,.83f,1.32f);
        var f=c.Stage(0,c.Centre);
        var (hand,d,side)=HcFrame(c);
        var top=hand+SZ*.28f;
        var p=HcChest(c,c.Marks[0]);
        var gold=new Color("ffb54d");
        var slate=new Color("534841");
        var vein=Brief(f.Light("Flint spark",top,1.96f,gold,Surface.Starburst,.87f),.01f,.48f,.09f);
        vein.Sparks=(gold,31,1.44f,.69f);
        var course=HcLob(top,p,.49f);
        var head=HcRide(f,"Flint",course,.09f,.39f,.33f,d,3.45f);
        for(int i=0;i<3;i++){
            var ray=side.Rotated(d,i*MathF.Tau/3);
            var plate=Forged(f,head,"Knap",[-d*1.24f+ray*.32f,-d*.81f+ray*.24f,d*.11f],ray.Cross(d),'J',.23f,slate.Lerp(gold,.12f*i),Surface.Masonry);
            HcGrow(plate,.097f+.043f*i,.12f,.738f,.02f);
            HcGrow(On(f.Streak("Hot seam",top-d*1.32f+ray*.59f,top,.52f,gold,.99f),head),.09f,.2f,.77f,.03f);
        }
        ShotLight(f,c,head,default,gold,.05f,.76f,1.16f);
        Brief(f.Light("Strike",p+HcCam(c)*.6f,2.87f,gold,Surface.Starburst,.96f),.706f,.29f,.11f);
        HcWake(f,"Chips",course,.39f,.33f,9,.54f,gold,slate);
        if(FlintBreak){
            var face=HcCam(c);var x=SZ.Cross(face);
            Brief(f.Light("Guard glint",p+face*.31f,2.55f,gold,Surface.Corona,.77f),.26f,.55f,.11f);
            for(int i=-1;i<=1;i+=2){
                var a=p+face*.36f+x*.28f*i;
                var guard=Brief(f.Add("Plate",Shape.BevelBlock,a,.54f,1.04f,new Color("94867b"),Surface.Bronze),.46f,.78f);
                guard.Sizes.AddRange([(0,.12f),(.15f,1)]);
                guard.Path.AddRange([a,a,a+x*.75f*i+SZ*.46f,(a+x*1.31f*i) with {Z=-.87f}]);
                guard.PathAt.AddRange([0,.26f,.38f,.76f]);guard.FadeOut=.05f;
                guard.Hinge=face;guard.Turn.AddRange([(.26f,0),(.69f,i*157)]);
            }
        }
        Slivers(f,p,d,1.36f,9,slate,.714f,.18f);
        HcBurst(c,HcWorld(c.Marks[0]),.72f,.95f,7);
        return .39f;
    }

    float BisonCall(Casting c)
    {
        c.Beats(.43f,.72f,1.22f,1.86f);
        var f=c.Stage(0,c.Centre);
        var home=W(c.Source-c.Centre);
        var face=HcCam(c);var x=SZ.Cross(face);
        var ember=new Color("f55727");var hot=new Color("ffd06d");
        var brow=home+SZ*2.57f+face*.66f;
        Brief(f.Light("Breath",brow,3.09f,ember,Surface.Smoke,.88f),.025f,1.04f,.13f);
        for(int i=-1;i<=1;i+=2){
            Vector3 Curve(float u)=>brow+x*i*(.22f+2.1f*u-.53f*u*u)+SZ*(.39f*Crest(u)+1.36f*u*u*u*u);
            for(int j=0;j<12;j++){
                var a=Curve(j/12f);var b=Curve((j+1)/12f);
                HcGrow(f.Limb("Spirit horn",a,b,.45f-.028f*j,hot,Surface.Plasma,.91f),.14f+.026f*j,.1f,1.34f-.021f*j,.18f);
                Brief(f.Streak("Fringe",a,b,.48f,ember,.95f),.13f+.026f*j,.91f-.021f*j);
            }
            Brief(f.Streak("Eye",brow+x*i*.34f,brow+x*i*.71f+SZ*.21f,.34f,hot,.99f),.32f,.73f);
            Scored(f,"Muzzle",[brow+x*.88f*i+SZ*.21f,brow+x*.32f*i-SZ*.81f,brow-SZ*.96f],.15f,ember,.21f,.26f,.6f,Surface.Plasma);
        }
        foreach(int m in c.Marks){
            var foot=W(Places[m]-c.Centre)+SZ*.101f;
            HcWake(f,"Bellow",HcBend(brow,foot,face*.68f),.66f,.39f,8,.85f,hot,ember);
            for(int i=-1;i<=1;i+=2){
                var hoof=foot+x*(i*.42f);
                Brief(f.Floor("Hoof",hoof,1.52f,hot,Surface.Stud,.94f),1.01f,.66f,.14f);
                Brief(f.Streak("Force",hoof,hoof+x*i*.73f+SZ*1.75f,.52f,ember,.95f),1.05f,.59f,.21f);
            }
            Brief(f.Floor("Stamp",foot,3.78f,ember,Surface.Wave,.99f),1.03f,.55f,.11f);
        }
        Brief(f.Light("Caller",home+SZ*1.51f,2.41f,hot,Surface.Flame,.83f),1.28f,.52f,.17f).Travel=SZ*.86f;
        return .72f;
    }

    float SpiritRain(Casting c)
    {
        c.Beats(.37f,.64f,1.19f,1.88f);
        var f=c.Stage(0,c.Centre);
        var water=new Color("65b7fb");var foam=new Color("ddffdf");
        var from=W(c.Source-c.Centre)+W(c.Facing)*.81f+SZ*1.56f;
        foreach(int m in c.Marks){
            var foot=W(Places[m]-c.Centre)+SZ*.11f;
            var cloud=foot+SZ*3.55f;
            HcWake(f,"Mist",HcLob(from,cloud,.93f),.02f,.48f,11,.69f,foam,water);
            for(int j=0;j<17;j++){
                var ray=SX.Rotated(SZ,j*2.4f)*(.61f+.23f*(j%4));
                if(j%3==0)Brief(f.Light("Cloud",cloud+ray*.77f,1.65f,water,Surface.Smoke,.46f),.35f+.013f*j,.79f,.22f);
                var start=cloud+ray;
                var drop=Brief(f.Streak("Rain",start,start+SZ*.74f,.22f,new("4a9cf4"),.91f),.64f+.016f*j,.47f);
                drop.Path.AddRange([start,start-SZ*.91f,foot+ray]);
                drop.PathAt.AddRange([0,.22f,.41f]);drop.FadeOut=.08f;
                Brief(f.Floor("Drop",foot+ray,.93f,new("8ccbff"),Surface.Wave,.82f),1.05f+.016f*j,.38f,.12f);
            }
            Brief(f.Floor("Pool",foot,3.37f,water,Surface.Accretion,.95f),1.034f,.76f,.25f);
            Brief(f.Light("Renew",foot+SZ*.47f,2.17f,foam,Surface.Spark,.92f),1.04f,.67f,.16f).Travel=SZ*1.26f;
            Kits.Particles(this,139,"impact",0,5,Places[m]+Vector3.Up*.44f,c.Clock.Real(1.06f),c.K,c.Tone);
            if(ExtendedStudy.Contains(m))
                Brief(f.Floor("Extra turn",foot+SZ*.15f,3.06f,foam,Surface.Wave,.98f),1.21f,.62f,.49f).Travel=SZ*1.86f;
        }
        return .64f;
    }

    // The floor contact is separate from the persistent body. A temporary
    // opening closes after the plant, the planted object retains its shadow.
    (Sculpt F,Vector3 Eye,Vector3 X,Vector3 Palm) PrairieSite(Casting c,float push,float swing)
    {
        var point=K9Open(c.Source+c.Facing*4.21f,1.08f,c.Facing);
        var f=c.Stage(0,point);f.Lasts(5.8f);
        var sight=Camera.Position-point;sight.Y=0;sight=sight.Normalized();
        var near=W(sight);
        var hand=W(c.Source-point)+W(c.Facing)*.79f+SZ*1.68f;
        f.Floor("Contact shade",SZ*.047f,2.93f,new Color("1d1613"),Surface.Veil,.53f).Blend=Blend.Alpha;
        foreach(var part in f.Pieces){part.FadeIn=.34f;part.StartAt=.26f;}
        if(!c.Clock.Fast){
            var initial=Camera.Transform;
            var tween=Camera.CreateTween();
            tween.TweenMethod(Callable.From<float>(time=>{
                float t=c.Clock.Map(time);
                var target=point.Lerp(c.Source,.31f)+Vector3.Up*1.27f;
                float blend=Ease(t,.02f,1.08f)*(1-Ease(t,1.72f,2.64f));
                var view=target+sight*push+sight.Cross(Vector3.Up)*(swing*(Ease(t,.31f,2.24f)-.5f))+Vector3.Up*6.36f;
                Camera.Transform=initial.InterpolateWith(new Transform3D(Basis.Identity,view).LookingAt(target,Vector3.Up),blend);
            }),0f,c.Clock.Real(2.64f),c.Clock.Real(2.64f));
            tween.TweenCallback(Callable.From(()=>Camera.Transform=initial));
        }
        return (f,near,SZ.Cross(near),hand);
    }

    float BloodDrum(Casting c)
    {
        c.Beats(.62f,1.06f,1.81f,2.68f);
        var (f,eye,x,palm)=PrairieSite(c,10.74f,-2.5f);
        var red=new Color("cd1b20");var warm=new Color("ff9541");
        var oak=new Color("5e2924");var raw=new Color("bb724b");
        HcWake(f,"Blood",HcLob(palm,SZ*.09f,.51f),.05f,.43f,12,1.11f,warm,red);
        Brief(f.Floor("Fissure",SZ*.09f,4.41f,red,Surface.Fracture,.93f),.36f,1.85f,.09f);
        var kettle=K9Rise(f,"Kettle",default,2.7f,.52f,.81f,8,.6f);
        On(f.Ovoid("Shell",SZ*1.11f,SZ,2.77f,1.59f,oak,Surface.Bark),kettle).Natural=true;
        On(f.Limb("Rim seat",SZ*1.34f,SZ*1.94f,2.58f,oak,Surface.Plank),kettle).Natural=true;
        Rim(f,kettle,SZ*2.02f,SZ,2.65f,.087f,raw);
        Rim(f,kettle,SZ*1.79f,SZ,2.74f,.102f,warm);
        Rim(f,kettle,SZ*.86f,SZ,2.36f,.12f,red);
        for(int i=0;i<14;i++){
            var r=eye.Rotated(SZ,i*MathF.Tau/14);
            var next=r.Rotated(SZ,MathF.PI/14);
            if(i%2==0)Vane(f,kettle,"Foot",[r*1.47f-SZ*.09f,r*1.19f+SZ*.33f,r*1.03f+SZ*1.33f],r.Cross(SZ),.17f,oak,Surface.Bark);
            var tie=On(f.Limb("Lace",r*1.24f+SZ*.83f,next*1.41f+SZ*1.78f,.095f,raw,Surface.Ivory),kettle);
            HcGrow(tie,.95f+i*.028f,.21f,5.8f).Natural=true;
            var stud=On(f.Ovoid("Peg",next*1.36f+SZ*1.78f,SZ,.17f,.22f,warm,Surface.Bronze),kettle);
            stud.Natural=true;
        }
        var hide=On(f.Ovoid("Membrane",SZ*1.81f,SZ,2.62f,.19f,raw,Surface.Ivory),kettle);
        hide.Natural=true;
        hide.Path.AddRange([SZ*1.97f,SZ*1.97f,SZ*2.11f,SZ*2.01f,SZ*2.09f,SZ*2.065f]);
        for(int i=0;i<14;i++){
            var r=eye.Rotated(SZ,i*MathF.Tau/14);
            Brief(f.Streak("Draw",r*1.24f+SZ*2.11f,r*.16f+SZ*2.2f,.24f,warm,.92f),1.32f+i*.008f,.39f,.11f);
            var pulse=Brief(f.Streak("Tension",r*.51f+SZ*2.18f,r*1.92f+SZ*2.28f,.36f,red,.89f),1.61f,.41f,.5f);
            pulse.Travel=r*1.23f;
        }
        hide.PathAt.AddRange([0,1.28f,1.55f,1.6f,1.7f,1.79f]);
        Brief(f.Floor("Head shock",SZ*2.17f,4.5f,red,Surface.Wave,.99f),1.58f,.61f,.11f);
        Slivers(f,SZ*.13f,x,2.21f,13,oak,.87f,.18f);
        for(int i=0;i<5;i++){
            float at=1.58f+i*.83f;
            Brief(f.Floor("Pulse",SZ*2.22f,2.37f,red,Surface.Corona,.96f),at,.5f,.26f);
            HcLamp(f.Hub("Ember",SZ*2.51f),c,red,4.25f,2.55f,at,at+.49f);
        }
        return .54f;
    }

    float RiverStone(Casting c)
    {
        c.Beats(.53f,.92f,1.77f,2.69f);
        var (f,eye,x,palm)=PrairieSite(c,13.42f,-2.39f);
        var wet=new Color("49c2cf");var white=new Color("d2fbfa");
        var slate=new Color("354d61");
        HcWake(f,"Water",HcBend(palm,SZ*.09f,-eye*.81f),.025f,.31f,11,.81f,white,wet);
        var pool=c.Stage(.28f,f.Position);
        Ground(pool,default,4.15f,wet,white,true,2.14f);pool.Lasts(2.21f);
        for(int i=-1;i<=1;i+=2){
            var m=f.Hub("Broken half",default);
            var a=x*i*1.32f;
            m.Path.AddRange([a-SZ*4.08f,a-SZ*4.08f,a+SZ*.51f,a*.63f,SZ*.07f,default]);
            m.PathAt.AddRange([0,.49f+.092f*i,1.09f,1.41f,1.595f,1.72f]);
            m.Hinge=eye;
            m.Turn.AddRange([(0,-i*14),(1.09f,-i*12),(1.59f,0)]);
            for(int j=0;j<5;j++){
                float shift=MathF.Sin(3*j)*.153f;
                var pos=x*(i*(.55f-.034f*j)+shift)+SZ*(.38f+.59f*j);
                var block=On(f.Add("Slab",Shape.BevelBlock,pos,1.22f-.058f*j,.86f,slate.Lerp(wet,j*.068f),Surface.Runestone,new(5,-3,11*j)),m);
                block.Natural=true;
                var spot=pos+eye*(.63f-.028f*j);
                On(f.Limb("Inlay",spot-x*.39f,spot+x*.39f+SZ*.17f*i,.064f,white,Surface.Mint),m);
            }
            Vector3 Curl(float u)=>a*(1.3f-u)+SZ*(.1f+2.53f*Crest(u))+eye*(1.42f*MathF.Sin(u*5));
            HcWake(f,"Crest",Curl,.52f,.99f,18,1.06f,white,wet);
            for(int j=0;j<17;j++)
                Brief(f.Streak("Current",Curl(j/18f),Curl((j+2)/18f),.47f,wet,.93f),.53f+j*.054f,.49f);
            for(int j=0;j<6;j++){
                var drop=Brief(f.Light("Drop",default,.47f,white,Surface.Spark,.87f),1.6f+j*.026f,.71f);
                Arc(drop,SZ*1.57f+eye*.61f,a*(1+.1f*j)+eye*(.32f*j)+SZ*.1f,.59f+.18f*j,9);
            }
        }
        var split=Enumerable.Range(0,8).Select(j=>x*(.17f*MathF.Sin(2*j))+SZ*(.13f+.42f*j)+eye*.72f).ToArray();
        Scored(f,"Join",split,.113f,wet,1.57f,.21f,3.97f,Surface.Mint);
        Brief(f.Light("Weld",eye*.71f+SZ*1.57f,3.47f,white,Surface.Starburst,.91f),1.54f,.57f,.11f);
        HcLamp(f.Hub("Seam",eye+SZ),c,wet,3.55f,2.45f,1.59f,2.25f);
        return .48f;
    }

    float RunningDrum(Casting c)
    {
        c.Beats(.62f,1.08f,1.82f,2.67f);
        var (f,eye,x,palm)=PrairieSite(c,13.18f,3.9f);
        var mint=new Color("7de3bd");var raw=new Color("e5cb89");
        var gold=new Color("d1944c");var bark=new Color("623535");
        var start=x*2.73f+SZ*1.13f;
        HcWake(f,"Wind",HcBend(palm,start,eye*1.21f),.02f,.47f,12,.96f,mint,raw);
        for(int i=-1;i<=1;i+=2){
            var a=x*(i*1.4f);
            Brief(f.Floor("Stake hole",a+SZ*.094f,1.82f,mint,Surface.Fracture,.95f),.26f,1.72f,.1f);
            var post=K9Rise(f,"Post",a,3.27f,i<0?.53f:1.34f,i<0?.47f:.24f,8,.33f);
            On(f.Limb("Upright",a-SZ*.39f,a+SZ*2.81f,.29f,bark,Surface.Bark),post).Natural=true;
            On(f.Limb("Hook",a+SZ*2.45f,a+SZ*3.12f+x*.26f*i,.36f,gold,Surface.Bronze,kind:Shape.Cone),post).Natural=true;
            for(int j=0;j<3;j++)Rim(f,post,SZ*(.28f+j*.97f),SZ,.35f,.26f,gold);
            var nail=a+SZ*1.64f;
            var peg=On(f.Limb("Catch",nail-x*i*.31f,nail+x*i*.44f,.22f,gold,Surface.Bronze),post);
            peg.Travel=-x*i*.41f;peg.StartAt=i<0?1.52f:1.66f;peg.Duration=.09f;
        }
        for(int i=0;i<3;i++){
            var whirl=Brief(f.Light("Whirl",start+SZ*(i*.44f-.55f),2.48f,mint,Surface.Accretion,.94f),.26f+.08f*i,.84f,.14f);
            whirl.SpinDegreesPerSecond=490;
        }
        var wheel=f.Hub("Hoop",start);
        wheel.Path.AddRange([start,start,SZ*1.21f+x*.48f,SZ*1.79f,SZ*1.58f,SZ*1.67f,SZ*1.63f]);
        wheel.PathAt.AddRange([0,.91f,1.33f,1.52f,1.6f,1.69f,1.76f]);
        wheel.Hinge=eye;
        wheel.Turn.AddRange([(.67f,-164),(1.56f,13),(1.76f,0)]);
        wheel.Sizes.AddRange([(0,.001f),(.41f,.001f),(.86f,1)]);
        var skin=On(f.Ovoid("Face",start,eye,2.27f,.44f,raw,Surface.Ivory),wheel);
        skin.Natural=true;
        Rim(f,wheel,default,eye,2.26f,.14f,bark);
        Rim(f,wheel,eye*.18f,eye,1.87f,.069f,gold);
        for(int j=0;j<12;j++){
            var ray=x.Rotated(eye,j*MathF.Tau/12);
            var bead=start+ray*1.16f+eye*.14f;
            On(f.Ovoid("Stud",bead,eye,.14f,.22f,gold,Surface.Bronze),wheel).Natural=true;
            var edge=bead-start+SZ*1.66f;
            var feather=Brief(f.Streak("Streamer",edge,edge+ray*.81f,.41f,mint,.91f),1.57f+j*.012f,.63f);
            feather.Travel=ray*1.35f+SZ*.7f;
        }
        var vane=eye*.273f;
        Vane(f,wheel,"Quill",[vane-x*.46f-SZ*.75f,vane,vane+x*.36f+SZ*.74f],eye,.067f,bark);
        for(int k=0;k<6;k++){
            var shaft=vane+(x*.35f+SZ*.74f)*(.18f*k-.52f);
            for(int i=-1;i<=1;i+=2)
                Vane(f,wheel,"Feather",[shaft,shaft+(x*i*.26f+SZ*(.23f-.1f*i))*(1-.08f*k)],eye,.066f,bark);
        }
        Brief(f.Light("Catch impact",SZ*1.66f+eye*.34f,3.17f,mint,Surface.Corona,.97f),1.59f,.39f,.26f);
        return .43f;
    }

    float RainStick(Casting c)
    {
        c.Beats(.54f,.86f,1.73f,2.66f);
        var (f,eye,x,palm)=PrairieSite(c,10.23f,1.74f);
        var glow=new Color("ffde67");var reed=new Color("a05c29");var shell=new Color("b27949");
        HcWake(f,"Dust",HcLob(palm,SZ*.1f,1.36f),.03f,.39f,13,.57f,glow,reed);
        Brief(f.Floor("Dust bowl",SZ*.11f,2.61f,glow,Surface.Accretion,.91f),.31f,1.93f,.12f);
        var foot=K9Rise(f,"Socket",default,1.01f,.44f,.42f,8,.3f);
        On(f.Limb("Collar",SZ*-.22f,SZ*.47f,1.23f,reed,Surface.Masonry),foot).Natural=true;
        Rim(f,foot,SZ*.48f,SZ,1.18f,.159f,glow);
        var rod=f.Hub("Cane",default);
        rod.Path.AddRange([-SZ*4.23f,-SZ*4.23f,SZ*.46f,SZ*.49f,default]);
        rod.PathAt.AddRange([0,.46f,.96f,1.48f,1.6f]);
        rod.Hinge=eye;
        rod.Turn.AddRange([(.84f,0),(1.13f,37),(1.39f,22),(1.60f,-3),(1.72f,0)]);
        On(f.Limb("Hollow reed",default,SZ*3.94f,.47f,reed,Surface.Bark),rod).Natural=true;
        for(int i=0;i<7;i++){
            float h=.51f+i*.54f;
            Rim(f,rod,SZ*h,SZ,i==6?.83f:.54f,.18f,i%2==0?glow:shell);
            var mote=On(f.Light("Seed",SZ*3.75f+eye*.34f,.63f,glow,Surface.Spark,.97f),rod);
            mote.StartAt=.91f+.067f*i;mote.Travel=-SZ*(3.06f-i*.14f);mote.Duration=.52f;
        }
        for(int i=-1;i<=1;i+=2){
            var horn=SZ*3.49f+x*i*.83f;
            Vane(f,rod,"Fork",[SZ*2.88f,horn-SZ*.39f,horn+SZ*.18f],eye,.146f,shell,Surface.Ivory);
            On(f.Limb("Tassel",horn,horn-SZ*.95f,.11f,glow,Surface.Bronze),rod).Natural=true;
            On(f.Ovoid("Teardrop",horn-SZ*1.03f,SZ,.29f,.67f,new Color("518493"),Surface.Mint),rod).Natural=true;
        }
        Brief(f.Light("Seat",SZ*.53f,2.97f,glow,Surface.Starburst,.91f),1.57f,.53f,.12f).Sparks=(shell,26,1.51f,.82f);
        return .41f;
    }

    float OldRoots(Casting c)
    {
        c.Beats(.59f,.93f,1.76f,2.7f);
        var (f,eye,x,palm)=PrairieSite(c,9.85f,-4.56f);
        var sap=new Color("b2ff7b");var oak=new Color("60432e");var leaf=new Color("6baa45");
        Func<float,Vector3> tumble=u=>palm.Lerp(SZ*.17f,u)+SZ*(.48f*MathF.Abs(MathF.Sin(u*7))*Crest(u));
        var seed=HcRide(f,"Seed",tumble,.06f,.15f,.48f);
        Brief(f.Light("Germ",palm,1.67f,sap,Surface.Spark,.92f),.01f,.4f,.13f);
        HcGrow(On(f.Ovoid("Nut",palm,SZ,.49f,.66f,oak,Surface.Bark),seed),.09f,.11f,.91f);
        HcWake(f,"Seed trail",tumble,.15f,.48f,10,.61f,sap,leaf);
        Brief(f.Floor("Loam",SZ*.11f,4.66f,leaf,Surface.Fracture,.94f),.48f,2.01f,.12f);
        var tree=f.Hub("Trunk",default);
        tree.Hinge=SZ;
        tree.Turn.AddRange([(.64f,-151),(1.52f,6),(1.71f,0)]);
        tree.Animate=(p,t)=>{
            float width=Ease(t,.57f,1.44f),height=Ease(t,.68f,1.54f);
            p.Node.Scale=new(.001f+width,.001f+width,.001f+height);
        };
        Brief(f.Light("Seed flare",SZ*.31f,2.83f,sap,Surface.Smoke,.79f),.49f,.91f,.15f);
        for(int i=0;i<7;i++){
            var r=eye.Rotated(SZ,i*MathF.Tau/7);
            var curl=r.Cross(SZ);
            var a=r*1.05f+SZ*.31f;
            Vane(f,tree,"Root",[r*2.21f-SZ*.31f,a+curl*.39f,r*.34f+SZ*1.28f,-r*.27f+SZ*2.14f],curl,.32f,oak,Surface.Bark);
            Slivers(f,a,r,1.26f,4,oak,1.21f+.034f*i,.14f);
        }
        for(int i=-1;i<=1;i+=2){
            var b=x*i;
            var fork=SZ*2.95f+b*.95f;
            Vane(f,tree,"Bough",[-SZ*.56f,b*.22f+SZ*.92f,SZ*1.58f,b*.83f+SZ*1.97f,fork,fork-b*.54f+SZ*.63f],eye,.31f,oak,Surface.Bark);
            Vane(f,tree,"Branch",[fork-SZ*.74f,fork+b*.72f,fork+b*1.16f+SZ*.51f],eye,.16f,oak,Surface.Bark);
            for(int j=0;j<7;j++){
                var at=fork+b*(j*.22f-.23f)+eye*(.37f*MathF.Cos(j*2))+SZ*(.29f*MathF.Sin(j*4)+j*.046f);
                var twig=On(f.Ovoid("Bud",at,b+SZ*(.73f*MathF.Sin(j*2)),.54f,.86f,leaf.Lerp(sap,.13f*(j%3)),Surface.Bark),tree);
                HcGrow(twig,1.21f+j*.048f,.26f,5.75f).Natural=true;
                var falling=Brief(f.Ovoid("Leaf",at,SZ,.16f,.43f,leaf,Surface.Leaf),1.56f+j*.04f,.92f);
                Arc(falling,at,b*2.11f+eye*(.23f*j),.34f,9);falling.SpinDegreesPerSecond=356;
            }
        }
        var heart=SZ*2.61f;
        Brief(f.Light("Budlight",heart,2.38f,sap,Surface.Smoke,.83f),1.23f,.68f,.13f);
        HcGrow(f.Ovoid("Sap",heart,SZ,.95f,1.17f,sap,Surface.Plasma,.94f),1.35f,.26f,5.7f).Natural=true;
        HcLamp(f.Hub("Living",heart),c,sap,4.39f,1.59f,1.58f,5.71f);
        return .16f;
    }
}
