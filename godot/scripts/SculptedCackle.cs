using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    // Gallery fixtures. No roll is made by a visual. The split study has a
    // surviving enemy, so it never shows the awakened kill-only cleanse.
    public sealed record PackOutcome(int Helper,int Hurt,int[] Focused,bool Weak,bool Success);
    public PackOutcome? PackStudy;


    float Acacia(Casting c)
    {
        c.Beats(.45f,.6f,.93f,1.56f);
        var f=c.Stage(0,c.Centre,0,1/BasicScale);
        var face=HcCam(c);var x=SZ.Cross(face);
        var p=HcChest(c,c.Marks[0])+face*.43f;
        var start=p-x*.67f+face*.36f+SZ*.24f;
        var end=p+x*.43f-SZ*.32f;
        var bark=new Color("592722");var wood=new Color("d69654");var hot=new Color("ffe489");
        var limb=f.Hub("Acacia",start);
        limb.Hinge=face;limb.Turn.AddRange([(0,-65),(.57f,-43),(.8f,26),(.86f,32)]);
        limb.Path.AddRange([start,start,p,end]);limb.PathAt.AddRange([0,.57f,.78f,.86f]);
        Brief(f.Light("Sap",start,2.15f,hot,Surface.Spark,.86f),.18f,.48f,.19f);
        for(int i=-1;i<2;i+=2){
            var fork=On(f.Hub("Fork",start),limb);
            fork.Hinge=face;fork.Turn.AddRange([(0,0),(.77f,0),(.9f,56*i)]);
            for(int j=0;j<3;j++){
                var a=start+x*(i*.4f*j)+SZ*(j%2*.13f);
                var b=start+x*(i*.4f*(j+1))+SZ*((j+1)%2*.13f);
                var barb=a.Lerp(b,.72f);
                HcGrow(On(f.Limb("Bark",a,b,.198f-j*.034f,bark,Surface.Bark),fork),.27f+.04f*j,.11f,.92f,.047f);
                HcGrow(On(f.Limb("Thorn",barb,barb+SZ*(.51f-.07f*j)-x*i*.15f,.163f,wood,Surface.Ivory,kind:Shape.Cone),fork),.3f+.041f*j,.14f,.91f,.06f);
                Slivers(f,end+x*i*.29f*j,x*i,.69f,4,wood,.836f+.007f*j,.125f);
            }
        }
        Brief(f.Streak("Bite",start,end,.97f,hot,.98f),.64f,.35f,.13f);
        Brief(f.Light("Crack",end,2.44f,hot,Surface.Starburst,.96f),.765f,.28f);
        Brief(f.Light("Wood dust",end,2.64f,wood,Surface.Smoke,.7f),.81f,.66f).Travel=-SZ*.53f;
        return .6f;
    }

    float MummersCap(Casting c)
    {
        c.Beats(.49f,.64f,1.24f,2.17f);
        var f=c.Stage(0,c.Centre);var face=HcCam(c);var x=SZ.Cross(face);
        var root=SpMouth(c)+SZ*.39f;
        var m=c.Marks[0];var seat=HcFoot(c,m)+SZ*(SpEyes(m)*.98f);
        var gold=new Color("ffce4d");var felt=new Color("4a1428");var red=new Color("db4230");var ice=new Color("8efcfa");
        var throwPath=HcBend(root,seat,SZ*.52f+face*3.38f+x*1.73f);
        var home=HcBend(seat,root,face*2.37f-SZ*.38f+x*1.41f);
        Vector3 Hat(float t)=>t<.64f?root:t<1.05f?throwPath((t-.64f)/.41f):t<1.32f?seat:home(Ease(t,1.32f,1.86f));
        var hat=HcTour(f,"Motley",Hat,0,1.89f);
        hat.Hinge=SZ;hat.Turn.AddRange([(0,-24),(.64f,0),(1.05f,360),(1.14f,334),(1.23f,371),(1.32f,360),(1.86f,830)]);
        hat.Sizes.AddRange([(0,.001f),(.12f,.001f),(.46f,1.12f),(1.02f,1.12f),(1.07f,.89f),(1.21f,1),(1.74f,1)]);
        Brief(f.Light("Conjure",root,3.04f,gold,Surface.Spark,.92f),.028f,.71f,.22f);
        void Sew(Piece piece,float at)=>HcSpan(On(piece,hat),at,1.855f,.082f);
        Sew(f.Ovoid("Velvet",root+SZ*.21f,SZ,1.37f,.81f,red,Surface.Folio),.14f);
        var brim=f.Add("Braid",Shape.Torus,root,.66f,.66f,gold,Surface.Bronze);
        brim.Thickness=.13f;brim.Segments=26;Sew(brim,.16f);
        for(int j=-1;j<=1;j++){
            var d=j==0?-face:x*j;
            var a=root+SZ*.41f;var b=a+d*.52f+SZ*(j==0?.68f:.44f);
            var tip=b+d*.51f-SZ*(j<0?.76f:.55f);
            var ear=On(f.Hub("Points",a),hat);
            ear.Hinge=face;ear.Turn.AddRange([(0,0),(.62f,-j*21),(1.045f,j*39),(1.16f,-j*18),(1.31f,j*4),(1.77f,-j*24)]);
            void Ear(Piece p,float t)=>HcSpan(On(p,ear),t+.032f*j,1.82f,.081f);
            Ear(f.Limb("Fold",a,b,.57f,j>0?red:felt,Surface.Folio),.24f);
            Ear(f.Limb("Tip",b,tip,.45f,j==0?red:gold,Surface.Folio,kind:Shape.Cone),.27f);
            Ear(f.Ovoid("Jingle",tip,SZ,.334f,.334f,gold,Surface.Bronze),.32f);
            Ear(f.Limb("Bell slit",tip-x*.1f+face*.154f,tip+x*.1f+face*.154f,.052f,felt,Surface.Runestone),.33f);
        }
        HcWake(f,"Jingle",throwPath,.64f,.41f,11,1.04f,gold,red);
        Brief(f.Light("Clap",seat,2.98f,gold,Surface.Starburst,.96f),1.033f,.29f);
        HcBurst(c,HcWorld(m),1.05f,1.21f,6);
        for(int j=0;j<18;j++){
            float t=1.29f+.031f*j;
            var stream=Brief(f.Streak("Thread",Hat(t),Hat(t+.095f),.87f,j%2==0?red:gold,.94f),t,.39f);
            stream.Travel=SZ*.32f;
        }
        if(PackStudy?.Success==true){
            HcWake(f,"Wits",home,1.16f,.67f,17,1.12f,ice,gold);
            Brief(f.Floor("Haste",HcFoot(c,c.Who.Id)+SZ*.08f,3.3f,ice,Surface.Wave,.96f),1.76f,.44f);
        }
        Brief(f.Light("Unspool",root,4.81f,gold,Surface.Spark,.94f),1.675f,.53f,.19f);
        Slivers(f,root,x,.73f,10,red,1.8f,.105f);
        return .64f;
    }

    float LaughSpots(Casting c)
    {
        c.Beats(.25f,.4f,1.19f,2.04f);
        var f=c.Stage(0,c.Centre);var mouth=SpMouth(c);
        var dark=new Color("332024");var tawny=new Color("eba32c");var sun=new Color("fff8cb");
        var face=HcCam(c);var x=SZ.Cross(face);var flank=HcChest(c,c.Who.Id)+face*.39f;
        for(int i=-1;i<=1;i++){
            float t=.39f+.16f*i;
            var n=(SZ+x*(.73f*i)).Normalized();
            var path=Enumerable.Range(0,7).Select(k=>mouth+n*(.33f*k)+x*(k==0?0:k%2==0?.18f:-.18f)).ToArray();
            Scored(f,"Cackle",path,.117f,tawny,t,.12f,.28f);
            Brief(f.Light("Breath",mouth,1.69f,sun,Surface.Starburst,.89f),t,.25f);
        }
        Brief(f.Light("Coat",flank,2.64f,tawny,Surface.Spark,.91f),.05f,.77f);
        foreach(int m in c.Marks){
            var p=HcChest(c,m)+face*.55f;
            for(int j=0;j<5;j++){
                var to=p+(x*MathF.Cos(j*1.257f)+SZ*MathF.Sin(j*1.257f))*.71f;
                var from=flank+x*(.23f*j-.46f);
                var path=HcLob(from,to,1.82f-.22f*j);
                float go=.28f+.093f*j;
                var spot=HcRide(f,"Freckle",path,.092f,go,1.05f-go);
                spot.Hinge=SZ;spot.Turn.AddRange([(0,0),(.97f,360)]);
                spot.Sizes.AddRange([(0,.04f),(.14f,1),(.96f,1.16f),(1.27f,1.03f)]);
                HcSpan(On(f.Ovoid("Rim",from,face,.52f,.13f,tawny,Surface.Mint),spot),.09f,1.46f);
                HcSpan(On(f.Ovoid("Ink",from+face*.068f,face,.39f,.09f,dark,Surface.Runestone),spot),.09f,1.42f);
                HcWake(f,"Whistle",path,go,1.05f-go,6,.61f,sun,dark);
                Brief(f.Streak("Sink",to,p,.72f,tawny,.92f),1.29f+.013f*j,.41f);
            }
            Brief(f.Light("Focus",p,2.4f,sun,Surface.Starburst,.9f),1.02f,.28f);
            if(PackStudy?.Focused.Contains(m)==true)
                Brief(f.Light("Double",p+SZ*.88f,3.37f,tawny,Surface.Starburst,.98f),1.28f,.56f).SpinDegreesPerSecond=162;
        }
        var draw=Brief(f.Floor("Return",HcFoot(c,c.Who.Id)+SZ*.09f,3.1f,sun,Surface.Wave,.91f),1.38f,.59f,.14f);
        draw.GrowTo=.18f;
        return .4f;
    }

    float BandedHorns(Casting c)
    {
        c.Beats(.58f,.82f,1.33f,2.19f);
        var face=HcCam(c);var x=SZ.Cross(face);var f=c.Stage(0,c.Centre);
        var gold=new Color("f1a839");var ivory=new Color("bda78e");var black=new Color("3e1d16");
        Ground(f,default,3.52f,black,gold,false,2.19f);
        foreach(int i in new[]{-1,1}){
            var o=x*1.03f*i+face*.26f;
            var horn=f.Hub("Gazelle",o);
            horn.Path.AddRange([o-SZ*2.87f,o-SZ*2.87f,o,o,o-SZ*2.96f]);
            horn.PathAt.AddRange([0,.24f,.58f,1.47f,1.83f]);
            horn.Hinge=face;
            horn.Turn.AddRange([(0,-9*i),(.82f,-9*i),(.98f,48*i),(1.1f,-5*i),(1.22f,53*i),(1.41f,-6*i),(1.73f,0)]);
            for(int j=0;j<7;j++){
                Vector3 At(int k)=>o+SZ*(k*.36f)+x*i*(.39f*MathF.Sin(k*.68f));
                var a=At(j);var b=At(j+1);var thick=.52f-.057f*j;
                On(f.Limb("Horn",a,b,thick,j%2==0?ivory:black,Surface.Ivory,kind:j==6?Shape.Cone:Shape.Cylinder),horn);
                if(j<6)On(f.Ovoid("Fillet",b,b-a,thick*1.12f,.16f,gold,Surface.Bronze),horn);
            }
        }
        var p=HcChest(c,c.Marks[0]);
        foreach(float t in new[]{.98f,1.22f}){
            Brief(f.Light("Clack",p+face*.54f,2.92f,gold,Surface.Starburst,.96f),t-.028f,.19f);
            HcBurst(c,HcWorld(c.Marks[0]),t,1.1f,5);
        }
        Quake(c,1.22f,.08f,.12f);
        if(PackStudy?.Success==true){
            for(int j=0;j<6;j++){
                var bubble=Brief(f.Light("Bile",p+face*.47f+x*MathF.Sin(j)*.52f,1.58f,new Color("a5e838"),Surface.Spark,.9f),1.23f+.062f*j,.55f);
                bubble.Travel=SZ*(.82f+.12f*j);bubble.Natural=true;
            }
            Brief(f.Floor("Slow",SZ*.11f,2.39f,gold,Surface.Accretion,.94f),1.27f,.86f).SpinDegreesPerSecond=-126;
        }
        f.Lasts(2.21f);
        return .82f;
    }

    float SentinelJaws(Casting c)
    {
        c.Beats(.54f,.89f,1.17f,1.97f);
        var f=c.Stage(0,c.Centre);var face=HcCam(c);var x=SZ.Cross(face);
        var mouth=SpMouth(c);var plum=new Color("603244");var fang=new Color("e9d093");var haze=new Color("ae83ff");
        Brief(f.Light("Snarl",mouth,2.32f,haze,Surface.Spark,.94f),.03f,.48f);
        foreach(int m in c.Marks){
            var chest=HcChest(c,m);var p=chest+SZ*.72f-face*.77f;
            HcWake(f,"Call",HcLob(mouth,p,.74f),.04f,.31f,9,.79f,haze,fang);
            Brief(f.Light("Smoke",p,2.88f,haze,Surface.Smoke,.94f),.19f,1.42f,.19f);
            foreach(int i in new[]{-1,1}){
                var hinge=p-x*.78f;
                var jaw=f.Hub("Guard",hinge);jaw.Hinge=face;
                jaw.Turn.AddRange([(0,0),(.36f,0),(.69f,-32*i),(.91f,-37*i),(1.05f,-2*i),(1.18f,-9*i),(1.34f,0)]);
                jaw.Sizes.AddRange([(0,.001f),(.31f,.001f),(.58f,1)]);
                void Set(Piece a,float t)=>HcSpan(On(a,jaw),t,1.43f,.116f);
                Set(f.Ovoid("Muzzle",p+SZ*(.21f*i),x,.61f,1.86f,plum,Surface.Carving),.33f);
                for(int j=0;j<5;j++){
                    var a=p+x*(.26f*j-.41f)+SZ*(.081f*i)+face*.19f;
                    Set(f.Limb("Tooth",a,a-SZ*i*(j==4?.48f:.28f),.209f,fang,Surface.Ivory,kind:Shape.Cone),.354f+.03f*j);
                }
            }
            Brief(f.Streak("Snap",p-x*.56f,p+x*1.05f,1.06f,fang,.99f),1.027f,.24f);
            Brief(f.Light("Swallow",p,3.16f,haze,Surface.Spark,.99f),1.22f,.49f,.16f);
            HcWake(f,"Counter",HcBend(p,chest,x*1.11f),1.34f,.46f,13,1.23f,fang,haze);
        }
        return .89f;
    }

    // The two linked attacks exchange roles. The assisting ally owns the
    // ranged attack. The timing and bonus hit belong to the staged trigger.
    void PackAssist(Casting c,Sculpt f,int m,float launch,float hit,bool critical)
    {
        var a=HcChest(c,m);var b=HcChest(c,c.Marks[0]);
        var face=HcCam(c);var gold=new Color("ffdb67");var white=new Color("fffde6");
        var shot=HcBend(a,b,face*2.14f+SZ*.79f);
        var pose=Figures[m].CreateTween();
        pose.TweenInterval(c.Clock.Real(launch-.25f));
        pose.TweenCallback(Callable.From(()=>Play(m,"AttackUnarmed",1.65f,.05f)));
        pose.TweenInterval(c.Clock.Real(hit+.2f)-c.Clock.Real(launch-.25f));
        pose.TweenCallback(Callable.From(()=>Play(m,"Stand",1,.14f)));
        Brief(f.Light("Answer",a,1.99f,gold,Surface.Spark,.91f),launch-.34f,.48f);
        for(int j=0;j<15;j++)
            Brief(f.Streak("Assist",shot(j/16f),shot((j+2)/16f),.83f,j%2==0?gold:white,.95f),launch+(hit-launch)*j/16,.28f,.13f);
        Brief(f.Light("Ally strike",b+face*.48f,critical?3.67f:2.8f,white,Surface.Starburst,.95f),hit-.035f,.26f);
        HcBurst(c,HcWorld(c.Marks[0]),hit,1.33f,7);
        Quake(c,hit,.084f,.128f);
        var wound=Figures[c.Marks[0]].CreateTween();
        wound.TweenInterval(c.Clock.Real(hit));
        wound.TweenCallback(Callable.From(()=>Play(c.Marks[0],"CombatWound",1.45f,.04f)));
    }

    float PackFrenzy(Casting c)
    {
        c.Beats(.63f,.93f,1.97f,2.61f);
        var face=HcCam(c);var x=SZ.Cross(face);var f=c.Stage(0,c.Centre);
        var p=HcChest(c,c.Marks[0])+face*.45f;var call=SpMouth(c);
        var blood=new Color("8e2412");var fang=new Color("ffbc59");
        if(PackStudy is {Weak:true} state){
            HcWake(f,"Rally",HcLob(call,HcChest(c,state.Helper),1.42f),.17f,.73f,16,.93f,fang,blood);
            PackAssist(c,f,state.Helper,1.51f,1.89f,false);
        }
        Brief(f.Light("Bark",call,2.19f,fang,Surface.Spark,.93f),.05f,.42f);
        for(int i=-1;i<=1;i+=2){
            float hit=i<0?1.2f:1.47f;
            Vector3 Hook(float u)=>p+x*i*(1.72f*Crest(u)-.11f)+face*(1.24f*(1-u))+SZ*(.39f*MathF.Sin(u*5.6f)*i);
            for(int k=0;k<13;k++){
                var a=Hook(k/14f);var b=Hook(Math.Min(1,(k+3)/14f));
                float at=hit-.284f+.02f*k;
                Brief(f.Streak("Hook",a,b,1.29f,fang,.99f),at,.28f,.17f);
                var stain=Brief(f.Limb("Venation",a,b,.21f,blood,Surface.Mint,.96f),at,.27f,1);
                stain.Blend=Blend.Alpha;
            }
            Brief(f.Light("Crunch",p,2.77f,fang,Surface.Starburst,.94f),hit-.023f,.193f);
            Slivers(f,p,x*i,1.01f,7,blood,hit,.104f);
            HcBurst(c,HcWorld(c.Marks[0]),hit,1.06f,5);
        }
        Quake(c,1.47f,.085f,.12f);
        return .93f;
    }

    float SplitSpoils(Casting c)
    {
        c.Beats(.65f,.82f,1.36f,2.61f);
        var f=c.Stage(0,c.Centre);var face=HcCam(c);var x=SZ.Cross(face);
        var p=HcChest(c,c.Marks[0])+face*.54f;
        var red=new Color("a42143");var ice=new Color("77efff");var mint=new Color("96ffae");
        var start=SpMouth(c);
        for(int d=-1;d<=1;d+=2){
            Vector3 Line(float u)=>start.Lerp(p,u)+face*(1.22f*Crest(u))+
                (x*MathF.Cos(u*14)+SZ*MathF.Sin(u*14))*(.62f*d*Crest(u));
            for(int j=0;j<24;j++){
                var thread=Brief(f.Streak("Plait",Line(j/25f),Line((j+2)/25f),.95f,d>0?ice:red,.98f),.39f+.031f*j,.39f);
                thread.Natural=true;
            }
        }
        Brief(f.Light("Knot",p,2.58f,red,Surface.Spark,.97f),.84f,.67f).Natural=true;
        Brief(f.Light("Rend",p,3.21f,ice,Surface.Starburst,.95f),1.17f,.25f);
        HcBurst(c,HcWorld(c.Marks[0]),1.2f,1.52f,9);
        if(PackStudy is {} state){
            foreach(int id in new[]{c.Who.Id,state.Hurt}){
                var to=HcChest(c,id);int d=id==c.Who.Id?-1:1;
                var path=HcBend(p,to,SZ*.96f+x*(d*1.32f+.77f)+face*3.66f);
                HcWake(f,"Share",path,1.29f,.79f,18,1.14f,mint,ice);
                var orb=HcRide(f,"Spoils",path,1.23f,1.29f,.79f);
                var light=On(f.Light("Share",p,1.78f,mint,Surface.Spark,.97f),orb);
                HcGrow(light,1.23f,.13f,2.14f);light.Natural=true;
                Brief(f.Floor("Heal",HcFoot(c,id)+SZ*.08f,2.96f,mint,Surface.Wave,.93f),2.04f,.57f).Natural=true;
                Kits.Particles(this,139,"impact",0,5,Places[id]+Vector3.Up*.42f,c.Clock.Real(2.08f),c.K,c.Tone);
                for(int j=-1;j<=1;j++)
                    Brief(f.Streak("Lift",to+x*.39f*j-SZ*.63f,to+x*.39f*j+SZ*.74f,1.02f,mint,.93f),2.045f+.051f*j,.48f).Natural=true;
            }
        }
        return .82f;
    }

    float HuntCall(Casting c)
    {
        c.Beats(.62f,.92f,1.89f,2.61f);
        var f=c.Stage(0,c.Centre);var face=HcCam(c);var x=SZ.Cross(face);
        var basePt=HcFoot(c,c.Who.Id)+SZ*.12f;
        var lime=new Color("b2eb4d");var cream=new Color("ffec93");var ink=new Color("10544d");
        Brief(f.Light("Stamp",basePt,2.58f,cream,Surface.Smoke,.84f),.05f,.58f);
        foreach(int m in c.Marks){
            bool focused=PackStudy?.Focused.Contains(m)==true;
            var toe=HcFoot(c,m)+SZ*.12f;
            var head=HcChest(c,m)+SZ*.65f+face*.29f;
            if(focused)Brief(f.Floor("Focused",toe,2.44f,cream,Surface.Accretion,.9f),.12f,1.62f).SpinDegreesPerSecond=118;
            float lane=m==c.Who.Id?-1:focused?0:1;
            var start=basePt+x*(.59f*lane);
            Vector3 Path(float u){
                if(u<.59f)return start.Lerp(toe,u/.59f)+face*((1.44f+.62f*lane)*Crest(u/.59f))+SZ*.19f;
                float v=(u-.59f)/.41f;
                return toe.Lerp(head,v)+face*(.89f*Crest(v))+x*(.66f*MathF.Sin(v*5.2f));
            }
            for(int j=0;j<24;j++){
                var a=Path(j/25f);var b=Path((j+2)/25f);
                float at=.53f+.043f*j;
                Brief(f.Streak("Wind",a,b,1.61f,lime,.97f),at,.49f,.21f);
                var edge=Brief(f.Limb("Ridge",a,b,.219f,ink,Surface.Mint,.91f),at,.45f,1);
                edge.Blend=Blend.Alpha;
            }
            Brief(f.Light("Call",head,2.57f,cream,Surface.Starburst,.93f),1.56f,.31f);
            for(int i=-1;i<=1;i++)
                Brief(f.Light("Shred",head+x*(.24f*i),.79f,lime,Surface.Smoke,.89f),1.67f+.07f*i,.68f).Travel=SZ*1.07f+x*(.64f*i);
            if(focused){
                var extra=Brief(f.Floor("Second wind",toe,1.69f,cream,Surface.Wave,.97f),1.93f,.59f,.14f);
                extra.GrowTo=2.41f;
                HcWake(f,"Advance",HcBend(toe-x*1.24f,toe+x*1.28f,face*.83f),1.97f,.35f,12,1.25f,lime,cream);
            }
        }
        return .92f;
    }

    float LastLaugh(Casting c)
    {
        c.Beats(.41f,.95f,1.78f,2.56f);
        var f=c.Stage(0,c.Centre);var face=HcCam(c);var x=SZ.Cross(face);
        var p=HcChest(c,c.Marks[0])+face*.36f;var a=SpMouth(c);
        var coal=new Color("361535");var sun=new Color("ffda60");var gold=new Color("ff9929");
        if(PackStudy is not {Weak:true} s)return .95f;
        PackAssist(c,f,s.Helper,.49f,.86f,true);
        var course=HcBend(a,p,face*2.56f+SZ*.82f);
        var carrier=HcRide(f,"Grin",course,.89f,1.13f,.47f);
        Brief(f.Light("Chuckle",a,2.86f,sun,Surface.Spark,.91f),.87f,.53f);
        HcWake(f,"Whoop",course,1.13f,.47f,15,1.24f,sun,coal);
        for(int d=-1;d<=1;d+=2){
            Vector3 Edge(int j)=>a+x*((j-5)*.262f)+SZ*(.028f*(j-5)*(j-5)-.32f);
            for(int j=0;j<10;j++){
                var b=Edge(j);var end=Edge(j+1);
                var tooth=On(f.Hub("Grin",b),carrier);
                tooth.Path.AddRange([b,b+SZ*(d*.56f),b+SZ*(d*.91f),b,b]);
                tooth.PathAt.AddRange([0,1.1f,1.46f,1.6f,1.86f]);
                HcGrow(On(f.Limb("Lip",b,end,.215f,coal,Surface.Mint),tooth),.94f+.012f*j,.124f,1.94f,.21f);
                HcGrow(On(f.Limb("Light",b,b-SZ*d*(j is 1 or 8?.56f:.32f),.246f,sun,Surface.Ivory,kind:Shape.Cone),tooth),.96f+.014f*j,.16f,1.78f,.12f);
            }
        }
        Brief(f.Light("Crush",p,3.47f,gold,Surface.Starburst,.98f),1.56f,.27f);
        HcBurst(c,HcWorld(c.Marks[0]),1.6f,1.48f,8);
        Brief(f.Light("Ash",p,3.56f,coal,Surface.Smoke,.87f),1.67f,.83f).Blend=Blend.Alpha;
        for(int j=-5;j<=5;j++){
            var chip=Brief(f.Light("Ember",p+x*.256f*j+SZ*(.029f*j*j-.32f),.76f,sun,Surface.Spark,.93f),1.78f+.008f*j,.51f);
            chip.Travel=x*(.29f*j)+SZ*(.61f+.33f*(j%3));
        }
        return .95f;
    }

    float CacklingChorus(Casting c)
    {
        c.Beats(.59f,.89f,1.76f,2.67f);
        var f=c.Stage(0,c.Centre);var face=HcCam(c);var x=SZ.Cross(face);var source=SpMouth(c);
        var violet=new Color("bd6feb");var night=new Color("211231");var ember=new Color("ff6721");
        Brief(f.Light("Throat",source,2.4f,violet,Surface.Spark,.86f),.07f,.81f);
        for(int i=0;i<c.Marks.Length;i++){
            int m=c.Marks[i];float side=i%2==0?1:-1;
            var p=HcChest(c,m)+face*.37f;
            var corner=source+x*side*1.36f+SZ*(.76f+i*.14f);
            HcWake(f,"Echo",HcLob(source,corner,.41f),.11f+.09f*i,.39f,11,1.37f,violet,night);
            var road=HcBend(corner,p,x*side*1.14f+face*1.87f);
            for(int n=0;n<3;n++){
                float begin=.71f+.16f*n;
                var echo=HcRide(f,"Pressure",road,.43f+.09f*n,begin,1.6f-begin);
                float size=1.27f-.24f*n;
                Vector3 Tooth(int j)=>corner+face*.21f*n+x*((j-5)*size*.23f)+SZ*(size*(.021f*(j-5)*(j-5)+(j%2==0?.16f:-.13f)));
                for(int j=0;j<10;j++){
                    var a=Tooth(j);var b=Tooth(j+1);
                    float t=.46f+.08f*n+.024f*MathF.Abs(j-5);
                    var lip=On(f.Limb("Saw",a,b,.231f,night,Surface.Wake),echo);
                    lip.Blend=Blend.Alpha;lip.Natural=true;
                    HcGrow(lip,t,.19f,1.76f);
                    HcSpan(On(f.Streak("Note",a,b,.86f,violet,.95f),echo),t,1.78f);
                }
                HcWake(f,"Wake",road,begin,1.6f-begin,16,1.64f,violet,night);
            }
            Brief(f.Light("Break",p,3.09f,violet,Surface.Starburst,.93f),1.564f,.27f);
            HcBurst(c,HcWorld(m),1.6f,1.04f,6);
            for(int j=-1;j<=1;j++){
                var smoke=Brief(f.Light("Echo smoke",p+x*(.57f*j),1.54f,night,Surface.Smoke,.53f),1.58f,.78f);
                smoke.Travel=x*j*1.51f+SZ*1.65f;smoke.Blend=Blend.Alpha;
            }
            if(i==0&&PackStudy?.Success==true){
                var brand=p+face*.38f;
                foreach(int k in new[]{-1,1}){
                    var line=Brief(f.Streak("Sear",brand+x*k*.54f+SZ*.64f,brand-x*k*.54f-SZ*.64f,1.09f,ember,.99f),1.86f,1.12f);
                    line.Natural=true;
                }
                Brief(f.Light("Kindle",brand,2.12f,ember,Surface.Spark,.77f),1.736f,.84f).Natural=true;
            }
        }
        return .89f;
    }
}
