using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record FuryOutcome(int Attacker,bool Success,bool Vulnerable,bool Awakened);
    public FuryOutcome? FuryStudy;

    void FuryReaction(Casting c,int m,float t,float weight)
    {
        var recoil=Figures[m].CreateTween();
        recoil.TweenInterval(c.Clock.Real(t));
        recoil.TweenCallback(Callable.From(()=>Play(m,"CombatWound",1.74f,.036f)));
        Quake(c,t,weight,.14f);
    }

    float FangSaw(Casting c)
    {
        c.Beats(.36f,.535f,.93f,1.61f);
        int m=c.Marks[0];var d=K9Dir(c);var aim=HcWorld(m);
        var steel=new Color("331f29");var fang=new Color("ffc369");var ember=new Color("ff5724");
        var s=QuarryGrip(c,2.23f,(t,hand)=>{
            var lift=hand+d*1.04f+Vector3.Up*1.84f;
            var end=aim+Vector3.Up*(1-Ease(t,.55f,.83f))*1.49f;
            return lift.Lerp(end,Ease(t,.533f,.773f)).Lerp(hand+d*1.86f-Vector3.Up*.43f,Ease(t,.793f,.972f));
        });
        var saw=s.Hub("Fang",default);
        saw.Sizes.AddRange([(0,.001f),(.104f,.001f),(.36f,1),(.886f,1),(1.124f,.001f)]);
        Brief(s.Light("Grip",SZ*.17f,1.78f,ember,Surface.Spark,.98f),.02f,.48f);
        On(s.Limb("Leather",default,SZ*.57f,.21f,steel,Surface.Bark),saw);
        Vector3 Spine(float u)=>SZ*(.35f+1.92f*u)+SX*(.28f*u*u);
        Forged(s,saw,"Curved steel",[Spine(0),Spine(.34f),Spine(.68f),Spine(1)],SY,'K',.28f,steel,Surface.Bronze);
        for(int i=0;i<6;i++){
            var q=Spine(.162f+i*.152f);
            var tooth=On(s.Limb("Fang",q,q-SX*(.61f+.049f*i)+SZ*.193f,.36f,fang,Surface.Ivory,kind:Shape.Cone),saw);
            HcSprout(tooth,.12f+i*.028f,.079f);
            Brief(On(s.Light("Grinding",q,.81f,ember,Surface.Spark,.88f),saw),.916f-i*.018f,.197f);
        }
        var back=Brief(s.Light("Reclaimed",SZ*.037f,2.23f,fang,Surface.Corona,.95f),.922f,.56f);
        back.GrowTo=.31f;
        var f=c.Stage(0,c.Centre,0,1/BasicScale);
        var p=HcChest(c,m)+HcCam(c)*.48f;
        Brief(f.Streak("Carve",p+SZ*1.17f,p-SZ*.74f,.82f,fang,.99f),.734f,.21f);
        Slivers(f,p,W(d),.92f,8,ember,.786f,.13f);
        HcBurst(c,aim,.78f,1.19f,6);
        return .535f;
    }

    float WarBrands(Casting c)
    {
        c.Beats(.42f,.565f,1.25f,2.09f);
        var f=c.Stage(0,c.Centre);var face=HcCam(c);var x=SZ.Cross(face);
        var hot=new Color("ffe287");var flame=new Color("ff4f0c");var coal=new Color("421a15");
        var root=HcChest(c,c.Who.Id)+face*.58f+SZ*.14f;
        Brief(f.Light("Kindle",root,2.45f,flame,Surface.Corona,.85f),.03f,.68f).Sparks=(hot,25,1.48f,1.23f);
        int j=-1;
        foreach(int m in c.Marks){
            var self=m==c.Who.Id;
            var to=HcChest(c,m)+face*.48f+SZ*.57f;
            var tip=root+x*j*.415f+SZ*.29f;
            var route=HcBend(tip,to,SZ*(self?1.98f:1.37f)+x*(self?-1.43f:.25f*j));
            var stick=HcRide(f,"Thrown fire",route,0,.565f,.485f);
            stick.Hinge=face;
            stick.Turn.AddRange([(0,0),(.45f,j*29),(.94f,357),(1.27f,360)]);
            stick.Sizes.AddRange([(0,.001f),(.135f,.001f),(.42f,1),(1.045f,1),(1.317f,.001f)]);
            On(f.Limb("Pitch",tip-SZ*.84f,tip+SZ*.32f,.194f,coal,Surface.Plank),stick);
            for(int i=0;i<3;i++){
                var r=tip+SZ*(.12f+i*.108f);
                On(f.Ovoid("Wrap",r,SZ,.39f,.123f,hot,Surface.Bronze),stick);
                On(f.Limb("Lick",r,r+SZ*(.96f-.187f*i)+x*(i-1)*.36f,.38f,i==0?hot:flame,Surface.Plasma,.8f,Shape.Cone),stick);
            }
            HcLamp(stick,c,flame,4.1f,1.76f,.18f,1.33f);
            HcWake(f,"Sparks",route,.565f,.485f,9,.73f,hot,flame);
            var fire=Brief(f.Light("Catch",to,2.41f,flame,Surface.Spark,.98f),1.012f,.57f);
            fire.Sparks=(hot,26,2.5f,1.3f);fire.Travel=SZ*.48f;
            var foot=HcFoot(c,m)+SZ*.103f;
            Brief(f.Floor("Vigor",foot,2.52f,flame,Surface.Wave,.86f),1.021f,.57f);
            if(self){
                Brief(f.Floor("Bar",foot,3.14f,hot,Surface.Accretion,.99f),1.299f,.593f).GrowTo=.13f;
            }
            j++;
        }
        return .565f;
    }

    float BloodTethers(Casting c)
    {
        c.Beats(.54f,.692f,1.31f,2.19f);
        int m=c.Marks[0];var f=c.Stage(0,c.Centre);f.Tone=null;
        var face=HcCam(c);var x=SZ.Cross(face);var p=HcChest(c,m)+face*.21f;
        var red=new Color("e92735");var steel=new Color("332438");var edge=new Color("9feafd");
        var actor=Figures[c.Who.Id];
        var grip=actor.GetChild<Node3D>(0).FindChild("Attachment_1",true,false) as Node3D;
        Vector3 Fist()=>W((grip?.GlobalPosition??actor.GlobalPosition+Vector3.Up)-c.Centre);
        f.Rig=(_,_)=>{};
        var pilot=Brief(f.Light("Uncoil",default,1.97f,red,Surface.Spark,.94f),.03f,.64f);
        pilot.Animate=(piece,t)=>piece.Node.Position=Fist();
        for(int i=-1;i<=1;i+=2){
            int sign=i;float hit=i<0?.98f:1.24f;
            var bend=x*i*1.27f+SZ*(i<0?.91f:1.93f);
            Vector3 At(float t){
                var u=Ease(t,.326f,hit);
                return (Fist().Lerp(p,u)+bend*Crest(u)).Lerp(Fist(),Ease(t,hit+.036f,hit+.241f));
            }
            var axe=f.Hub("Hatchet",default);
            axe.Animate=(a,t)=>{
                a.Node.Position=At(t);
                float r=Ease(t,.138f,.54f)*(1-Ease(t,hit+.043f,hit+.232f));
                a.Node.Basis=new Basis(face,sign*(-.73f+Ease(t,.471f,hit)*6.94f)).Scaled(Vector3.One*Math.Max(.0001f,r));
            };
            On(f.Limb("Haft",-SZ*.72f,SZ*.32f,.169f,steel,Surface.Bark),axe);
            Forged(f,axe,"Biting edge",[-x*.62f*sign+SZ*.68f,-x*.81f*sign+SZ*.21f,-x*.56f*sign-SZ*.34f],face,'K',.238f,edge,Surface.Mint);
            On(f.Limb("Axe head",x*.16f*sign+SZ*.22f,-x*.72f*sign+SZ*.17f,.51f,steel,Surface.Bronze),axe);
            On(f.Light("Rivet",face*.17f+SZ*.24f,1.18f,red,Surface.Spark,.92f),axe);
            HcLamp(axe,c,red,3.11f,1.57f,.22f,hit+.2f);
            var cord=HcSpan(f.Limb("Red cord",default,SZ,.104f,red,Surface.Plasma,.94f),.15f,hit+.234f,.08f);
            cord.Animate=(part,t)=>{
                var span=At(t+.15f)-Fist();part.Node.Position=Fist();
                var n=span.Length()>.001f?span.Normalized():SZ;
                var a=n.Cross(Math.Abs(n.Z)>.94f?SX:SZ).Normalized();
                part.Node.Basis=new(a,n.Cross(a),n*Math.Max(.001f,span.Length()));
            };
            Brief(f.Light("Bite",p,3.26f,edge,Surface.Starburst,.92f),hit-.034f,.213f).Sparks=(red,31,1.84f,1.2f);
            HcBurst(c,HcWorld(m),hit,1.13f,6);
        }
        FuryReaction(c,m,1.24f,.096f);
        if(FuryStudy?.Success==true){
            for(int j=0;j<7;j++){
                var b=Brief(f.Light("Toxin",p+x*MathF.Cos(j)*.56f,1.22f,new Color("94f23c"),Surface.Spark,.94f),1.27f+j*.05f,.633f);
                b.Travel=SZ*(.39f+j*.152f);
            }
            Brief(f.Floor("Slow",SZ*.12f,2.54f,edge,Surface.Accretion,.99f),1.29f,.844f).SpinDegreesPerSecond=-85;
        }
        return .692f;
    }

    float FuryCombo(Casting c)
    {
        c.Beats(.681f,.915f,2.09f,2.85f);
        var f=c.Stage(0,c.Centre);var m=c.Marks[0];var p=HcChest(c,m);
        var face=HcCam(c);var x=SZ.Cross(face);
        var d=K9Dir(c);var side=d.Cross(Vector3.Up);
        FurnaceShot(c,Places[m]-d*.64f,5.21f,9.6f,1.22f,.82f);
        var red=new Color("c21520");var brass=new Color("f7a349");var hot=new Color("ffe587");
        var chest=HcChest(c,c.Who.Id)+face*.57f;
        var drain=Brief(f.Light("Blood price",chest,2.78f,red,Surface.Corona,.96f),.04f,.56f);
        drain.GrowTo=.19f;
        Brief(f.Light("Critical focus",chest+SZ*.53f,2.53f,hot,Surface.Starburst,.96f),.49f,.45f).Travel=SZ*.71f;
        float Punch(float t,float at)=>Crest((t-at+.116f)/.232f);
        Vector3 Run(float t){
            float u=Ease(t,.898f,1.53f);
            float drive=Punch(t,1.6f)+Punch(t,1.82f)+Punch(t,2.06f);
            var strike=Places[m]-d*(2.65f-.324f*drive)+Vector3.Up*(.52f*Punch(t,2.104f));
            var at=c.Source.Lerp(strike,u)+side*(.61f*Crest(u))-Vector3.Up*.17f*Crest(t/.79f);
            return at.Lerp(c.Source,Ease(t,2.117f,2.726f))+Vector3.Up*.72f*Crest((t-2.117f)/.609f);
        }
        Basis Twist(float t)=>new Basis(Vector3.Up,.47f*(Punch(t,1.6f)-Punch(t,1.82f)+Punch(t,2.06f)))*
            new Basis(side,.44f*Crest(t/.674f)-.28f*Punch(t,2.072f));
        Perform(c,2.77f,Run,Twist);HuntingStride(c,.89f,1.38f,1.93f);
        int j=0;
        foreach(float hit in new[]{1.6f,1.82f,2.06f}){
            int idx=j++;int sign=idx==1?-1:1;
            Vector3 Guard(float t){
                var offset=W(side)*sign*.83f+W(d)*.82f+SZ*(idx==2?.76f:1.43f);
                var carried=W(Run(t)-c.Centre)+offset;
                var target=p+face*.32f+(idx==2?SZ*(Ease(t,1.93f,2.111f)*1.59f-.96f):x*.17f*sign);
                return chest.Lerp(carried,Ease(t,.194f+idx*.061f,.65f)).Lerp(target,Ease(t,hit-.162f,hit));
            }
            var fist=HcTour(f,"Blood knuckles",Guard,0,hit+.1f);
            fist.Sizes.AddRange([(0,.001f),(.178f+.066f*idx,.001f),(.654f,.986f),(hit,1.24f),(hit+.09f,.001f)]);
            var o=fist.Origin;
            On(f.Ovoid("Clenched",o,W(d),.62f,.83f,red,Surface.Runestone),fist);
            for(int b=-1;b<=1;b++){
                var q=o+SZ*.193f*b+W(d)*.29f;
                On(f.Ovoid("Stud",q,W(side),.249f,.61f,brass,Surface.Bronze),fist);
                On(f.Limb("Spike",q,q+W(d)*.46f,.162f,hot,Surface.Bronze,kind:Shape.Cone),fist);
            }
            On(f.Light("Heat",o,1.73f,red,Surface.Spark,.79f),fist);
            HcLamp(fist,c,brass,3.62f,1.69f,.35f,hit+.06f);
            HcWake(f,"Hook",u=>Guard(hit-.187f+.187f*u),hit-.187f,.187f,8,.97f,hot,red);
            var at=Guard(hit);
            Brief(f.Light("Smash",at,idx==2?4.23f:2.81f,hot,Surface.Starburst,.96f),hit-.036f,.19f);
            Slivers(f,at,idx==2?x:W(d),1.35f,idx==2?12:5,brass,hit,.149f);
            if(idx!=0)FuryReaction(c,m,hit,idx==2?.195f:.13f);
            HcBurst(c,HcWorld(m),hit,idx==2?1.44f:.94f,4);
            var attack=Figures[c.Who.Id].CreateTween();
            attack.TweenInterval(c.Clock.Real(hit-.16f));
            attack.TweenCallback(Callable.From(()=>Play(c.Who.Id,"AttackUnarmed",2.63f,.017f)));
        }
        Brief(f.Floor("Lift",SZ*.083f,3.9f,red,Surface.Wave,.99f),2.06f,.53f);
        return 1.6f;
    }

    float BloodReprisal(Casting c)
    {
        c.Beats(.79f,1.16f,1.96f,2.75f);
        if(FuryStudy is not {Success:true} state)return 0;
        var f=c.Stage(0,c.Centre);f.Tone=null;
        int m=state.Attacker;int id=c.Who.Id;
        var face=HcCam(c);var x=SZ.Cross(face);var a=HcChest(c,id)+face*.49f;var b=HcChest(c,m)+face*.3f;
        var red=new Color("b50828");var white=new Color("ffe3af");var pink=new Color("ff5143");
        var bolt=HcBend(b,a,SZ*.52f);
        HcWake(f,"Bolt",bolt,.105f,.385f,16,.83f,white,pink);
        var spear=HcRide(f,"Incoming",bolt,0,.105f,.385f,SX);
        spear.Sizes.AddRange([(0,.001f),(.105f,1),(.49f,1),(.557f,.001f)]);
        On(f.Limb("Point",b-SX*.82f,b+SX*.56f,.42f,white,Surface.Bronze,kind:Shape.Cone),spear);
        Brief(f.Light("Fire",b,2.43f,white,Surface.Spark,.93f),0,.326f);
        Play(m,"AttackUnarmed",1.85f,.04f);
        FuryReaction(c,id,.49f,.087f);
        var reset=Figures[id].CreateTween();
        reset.TweenInterval(c.Clock.Real(.883f));
        reset.TweenCallback(Callable.From(()=>{Play(m,"Stand");Play(id,"AttackUnarmed",1.63f,.057f);}));
        reset.TweenInterval(c.Clock.Real(1.953f)-c.Clock.Real(.883f));
        reset.TweenCallback(Callable.From(()=>Play(id,"Stand")));
        Brief(f.Light("Open wound",a,3.53f,red,Surface.Corona,.96f),.454f,.756f).Sparks=(pink,34,2.2f,1.25f);
        for(int j=0;j<2;j++){
            float hit=j==0?1.6f:1.87f;
            int i=j==0?-1:1;
            Vector3 Tip(float t){
                float u=Ease(t,1.16f+.162f*j,hit);
                var offset=SZ*(i<0?-.11f:1.54f)+x*i*.59f;
                var q=a.Lerp(b,u)+offset*(Crest(u)+.59f*(1-u))*Ease(t,.513f,.79f);
                return q.Lerp(a,Ease(t,hit+.041f,2.327f));
            }
            var barb=HcTour(f,"Blood barb",Tip,0,2.35f);
            barb.Sizes.AddRange([(0,.001f),(.49f,.001f),(.79f,1),(hit,1.16f),(2.275f,.44f),(2.341f,.001f)]);
            var o=barb.Origin;
            On(f.Ovoid("Drop",o,x,.64f,1.27f,red,Surface.Runestone),barb);
            On(f.Limb("Thorn",o+x*.49f,o-x*.44f+SZ*.691f*i,.314f,pink,Surface.Bronze,kind:Shape.Cone),barb);
            On(f.Light("Pulse",o,1.57f,pink,Surface.Spark,.93f),barb);
            HcLamp(barb,c,pink,4,1.94f,.58f,2.34f);
            int lane=j;
            Vector3 Curve(float t,float s){
                float w=Ease(t,.52f,.79f)*(1-Ease(t,hit+.04f,2.3f));
                float u=Ease(t,1.16f+.162f*lane,hit);
                var q=a.Lerp(b,u)+(SZ*(i<0?-.11f:1.54f)+x*i*.59f)*(Crest(u)+.59f*(1-u))*Ease(t,.513f,.79f);
                q=q.Lerp(a,Ease(t,hit+.041f,2.327f));
                return a.Lerp(q,s)+SZ*i*((i<0?.46f:1.47f)*Crest(s)*w*(.7f+.3f*MathF.Sin(t*13+s*5)));
            }
            for(int k=0;k<14;k++){
                int seg=k;
                var link=f.Limb("Sinew",default,SZ,.259f-.008f*k,k%4==1?pink:red,Surface.Runestone);
                link.Animate=(part,t)=>{
                    var start=Curve(t,seg/14f);var end=Curve(t,(seg+1)/14f);
                    var v=end-start;
                    part.Node.Position=start;
                    var n=v.Length()<.001f?SZ:v.Normalized();var side=n.Cross(face).Normalized();
                    float w=Math.Max(.001f,Ease(t,.513f,.77f)*(1-Ease(t,2.193f,2.33f)));
                    part.Node.Basis=new(side*w,n.Cross(side)*w,n*(.015f+v.Length()));
                };
            }
            Brief(f.Light("Crack",b,3.18f,pink,Surface.Starburst,.96f),hit-.031f,.211f).Sparks=(red,31,2.44f,.83f);
            HcBurst(c,HcWorld(m),hit,1.13f,6);
        }
        FuryReaction(c,m,1.87f,.148f);
        Brief(f.Light("Repaid",a,2.96f,pink,Surface.Spark,.95f),2.176f,.531f).GrowTo=.18f;
        Brief(f.Floor("Bar",HcFoot(c,id)+SZ*.094f,3.14f,white,Surface.Wave,.97f),2.203f,.498f).GrowTo=.24f;
        return 1.16f;
    }

    float SlateCharge(Casting c)
    {
        c.Beats(.57f,.79f,1.77f,2.74f);
        var f=c.Stage(0,c.Centre);var d=K9Dir(c);var side=d.Cross(Vector3.Up);
        var face=HcCam(c);var x=SZ.Cross(face);var m=c.Marks[0];
        bool hurt=c.Who.Hp*2<c.Who.Max;
        var slate=new Color("495566");var stripe=new Color("c79c58");var dirt=new Color("885c39");
        FurnaceShot(c,Places[m]-d*.48f,5.6f,10.4f,1.11f,.824f);
        Vector3 Body(float t){
            float v=Math.Clamp((t-.7f)/.9f,0,1);
            float slide=Ease(t,1.61f,1.947f);
            var at=c.Source.Lerp(Places[m]-d*2.18f,v*v*(1.44f-.44f*v))-d*(slide*1.39f+.31f*Crest(t/.7f));
            return at.Lerp(c.Source,Ease(t,1.98f,2.639f))+Vector3.Up*.66f*Crest((t-1.98f)/.659f);
        }
        Basis Lean(float t)=>new Basis(side,-.43f*Ease(t,.33f,1.19f)+.43f*Ease(t,1.61f,1.89f))*
            new Basis(Vector3.Up,-.47f*Crest((t-.42f)/1.54f));
        Perform(c,2.68f,Body,Lean);HuntingStride(c,.653f,1.427f,1.94f);
        var source=HcChest(c,c.Who.Id)+face*.49f;
        if(hurt)Brief(f.Light("Below half",source,2.78f,new Color("e51e23"),Surface.Corona,.97f),.054f,.526f).Natural=true;
        var at=W(Body(1.6f)-c.Centre);
        var tear=c.Stage(1.32f,c.Centre);
        Ground(tear,at+W(d)*.89f,5.93f,dirt,stripe,false,1.35f);tear.Lasts(1.35f);
        for(int k=-2;k<=2;k++){
            int i=k;
            float t0=.11f+.063f*(i+2);
            Vector3 Plate(float t){
                var q=W(Body(t)-c.Centre)+W(d)*(1.73f-.086f*i*i)+SZ*(1.14f+i*.38f)+face*.239f;
                var split=at+W(d)*(1.73f-.086f*i*i)+SZ*(1.14f+i*.38f)+face*.239f;
                var u=Ease(t,1.6f,2.343f);
                var rest=at+W(d)*(.79f+.28f*i)+W(side)*(i%2==0?1.15f:-1.08f)-SZ*.64f;
                return t<1.6f?q:split.Lerp(rest,u)+SZ*.87f*Crest(u);
            }
            var rock=HcTour(f,"Mantle",Plate,0,2.437f);
            rock.Hinge=face;
            rock.Turn.AddRange([(0,-16*i),(1.6f,-16*i),(2.326f,239+i*51)]);
            rock.Sizes.AddRange([(0,.001f),(t0,.001f),(t0+.2f,1)]);
            On(f.Add("Slate",Shape.BevelBlock,rock.Origin,.891f,.47f,slate,Surface.Masonry,new(0,0,17)),rock);
            On(f.Ovoid("Vein",rock.Origin+face*.432f,SZ,.754f,.118f,stripe,Surface.Bronze),rock);
            Brief(f.Light("Gather",Plate(t0),1.93f,stripe,Surface.Spark,.81f),t0-.066f,.371f);
        }
        for(int i=0;i<12;i++){
            float t=.739f+i*.074f;
            var toe=W(Body(t)-c.Centre)+SZ*.093f;
            Brief(f.Floor("Gouge",toe,1.86f,dirt,Surface.Fracture,.91f),t,.92f).Blend=Blend.Alpha;
            var dust=Brief(f.Light("Plough",toe,1.63f,dirt,Surface.Smoke,.83f),t,.59f);
            dust.Travel=W(side)*(i%2==0?1.21f:-1.21f)+SZ*.543f-W(d)*.34f;
            if(i%3==1)Slivers(f,toe,W(side),.79f,5,dirt,t,.136f);
        }
        var p=HcChest(c,m)+face*.39f;
        Brief(f.Light("Crush",p,hurt?4.64f:3.21f,stripe,Surface.Starburst,.97f),1.555f,.341f);
        Slivers(f,p,x,1.66f,14,slate,1.602f,.248f);
        HcBurst(c,HcWorld(m),1.6f,hurt?1.96f:1.21f,9);
        return 1.6f;
    }

    float FeastCrescents(Casting c)
    {
        c.Beats(.66f,.96f,1.79f,2.78f);
        var f=c.Stage(0,c.Centre);var face=HcCam(c);var x=SZ.Cross(face);
        var gold=new Color("fac149");var coal=new Color("411322");var light=new Color("fff196");
        int id=c.Who.Id;var heart=HcChest(c,id)+face*.37f;
        FurnaceShot(c,c.Centre.Lerp(c.Source,.35f),8.14f,16.38f,1.17f,.94f);
        Brief(f.Light("Draw",heart,2.99f,gold,Surface.Corona,.98f),.025f,.905f).Sparks=(gold,28,1.6f,.84f);
        Brief(f.Floor("Coals",HcFoot(c,id)+SZ*.091f,3.47f,coal,Surface.Fracture,.87f),.08f,1.17f).Blend=Blend.Alpha;
        foreach(int m in c.Marks){
            int i=m==c.Marks[0]?1:-1;
            var p=HcChest(c,m)+face*.39f;var spread=heart+x*i*1.33f+SZ*.26f;
            var bend=HcBend(spread,p,SZ*(i==1?.183f:1.879f)+face*.27f*i);
            Vector3 Path(float t)=>t<.96f?heart.Lerp(spread,Ease(t,.14f,.734f)):bend(Math.Clamp((t-.96f)/.64f,0,1));
            var blade=HcTour(f,"Crescent",Path,0,1.78f);
            blade.Sizes.AddRange([(0,.001f),(.174f,.001f),(.66f,1),(1.596f,1.23f),(1.734f,.001f)]);
            blade.Hinge=face;blade.Turn.AddRange([(0,-58*i),(.69f,0),(.96f,0),(1.6f,i*348)]);
            Vector3 Edge(float angle)=>x*i*(.92f*MathF.Cos(angle)-.39f)+SZ*1.31f*MathF.Sin(angle);
            var points=Enumerable.Range(-5,11).Select(k=>Edge(k*.35f)).ToArray();
            Forged(f,blade,"Hot edge",points,face,'J',.284f,gold,Surface.Bronze);
            for(int j=-3;j<=3;j++){
                var a=heart+Edge(j*.35f);
                On(f.Limb("Serration",a,a-x*i*.467f-SZ*.153f,.27f,coal,Surface.Runestone,kind:Shape.Cone),blade);
            }
            On(f.Light("Gilt",heart,2.33f,gold,Surface.Spark,.76f),blade);
            HcLamp(blade,c,gold,4.39f,2.4f,.23f,1.74f);
            HcWake(f,"Sweep",bend,.96f,.64f,15,.89f,light,gold);
            Brief(f.Light("Harvest",p,3.12f,light,Surface.Starburst,.94f),1.562f,.252f);
            HcBurst(c,HcWorld(m),1.6f,1.34f,7);
            for(int j=0;j<3;j++){
                var arc=HcBend(p,heart,SZ*(.53f+.45f*j)+face*i*(1.11f+.334f*j));
                var blood=Brief(f.Ovoid("Droplet",p,x,.263f,.438f,gold,Surface.Bronze),1.63f,.58f,.13f);
                for(int k=0;k<=12;k++)blood.Path.Add(arc(k/12f));
                HcWake(f,"Stream",arc,1.63f,.58f,12,.71f,light,gold);
            }
        }
        Brief(f.Light("Feed",heart,3.41f,light,Surface.Corona,.96f),2.139f,.59f).GrowTo=.24f;
        Kits.Particles(this,139,"impact",0,5,Places[id]+Vector3.Up*.42f,c.Clock.Real(2.21f),c.K,c.Tone);
        return .96f;
    }

    float ReckoningHook(Casting c)
    {
        c.Beats(.69f,1.12f,1.76f,2.78f);
        int m=c.Marks[0];var f=c.Stage(0,c.Centre);
        var p=HcChest(c,m);var face=HcCam(c);var x=SZ.Cross(face);
        var iron=new Color("1f172e");var rasp=new Color("8c6886");var edge=new Color("ffaf69");
        var (hand,d,_)=HcFrame(c);
        FurnaceShot(c,Places[m],7.41f,13.17f,1.68f,1.014f);
        bool weak=FuryStudy?.Vulnerable==true;
        if(weak)Brief(f.Floor("Under half",SZ*.11f,2.29f,edge,Surface.Accretion,.93f),.017f,1.697f).SpinDegreesPerSecond=-54;
        var hilt=hand+d*.81f+SZ*.49f;
        Brief(f.Light("Forge",hilt,3.86f,rasp,Surface.Smoke,.94f),.051f,.968f);
        Brief(f.Light("Quench",hilt,2.56f,edge,Surface.Spark,.93f),.152f,.673f).Sparks=(edge,24,1.9f,1.26f);
        var arc=HcBend(hilt,p+face*.33f,SZ*1.48f+face*1.627f);
        var forge=c.Stage(1.214f,c.Centre);
        Ground(forge,face*.29f,4.73f,iron,rasp,false,1.523f);forge.Lasts(1.523f);
        for(int k=-1;k<=1;k+=2){
            int sign=k;
            Vector3 Hook(float t){
                var q=arc(Ease(t,1.12f,1.605f));
                return q+x*sign*.693f*(1-Ease(t,.183f,.669f))-SZ*(.73f*Ease(t,1.598f,1.733f)+3.22f*Ease(t,1.879f,2.352f));
            }
            var part=HcTour(f,"Cleaver",Hook,0,2.439f);
            part.Sizes.AddRange([(0,.001f),(.215f,.001f),(.593f,1)]);
            part.Hinge=face;part.Turn.AddRange([(0,51*sign),(.69f,-41),(1.12f,-32),(1.39f,25),(1.6f,0)]);
            Vector3[] line=sign<0?[new(-1.28f,.86f,0),new(-.62f,.84f,0),new(.29f,.95f,0)]:
                [new(.12f,.95f,0),new(1.18f,1.14f,0),new(1.07f,-.48f,0),new(.26f,-.917f,0)];
            Vector3[] form=line.Select(q=>q.X*x+q.Y*SZ).ToArray();
            Forged(f,part,"Iron",form,face,'K',sign<0?.238f:.477f,iron,Surface.Runestone);
            Forged(f,part,"Bevel",form.Select(q=>q+face*.226f).ToArray(),face,'V',.105f,edge,Surface.Bronze);
            foreach(var v in form)On(f.Ovoid("Stud",part.Origin+v+face*.31f,face,.29f,.29f,rasp,Surface.Bronze),part);
            if(sign<0)HcLamp(part,c,edge,5,2.08f,.352f,1.947f);
        }
        HcWake(f,"Black wind",arc,1.12f,.48f,14,1.29f,rasp,iron);
        Brief(f.Light("Cleft",p+face*.58f,weak?4.51f:3.38f,edge,Surface.Starburst,.97f),1.562f,.24f);
        HcBurst(c,HcWorld(m),1.6f,weak?1.68f:1.32f,7);
        Slivers(f,SZ*.16f,x,1.61f,16,iron,1.628f,.199f);
        for(int j=-2;j<=2;j++){
            var smoke=Brief(f.Light("Spent iron",SZ*.39f+x*j*.53f,2.57f,rasp,Surface.Smoke,.914f),1.74f+.043f*j,.867f);
            smoke.Travel=SZ*.533f;smoke.GrowTo=.34f;
        }
        return 1.12f;
    }
}
