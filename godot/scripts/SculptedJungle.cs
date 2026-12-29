using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    public sealed record TigerOutcome(bool Success,bool Awakened,int[] Focused);
    public TigerOutcome? JungleStudy;

    float StripeRush(Casting c)
    {
        c.Beats(.61f,1.07f,2.12f,2.76f);
        var f=c.Stage(0,c.Centre);
        var dir=K9Dir(c);var side=dir.Cross(Vector3.Up);
        var red=new Color("dc4822");var gold=new Color("ffcf73");
        var across=SZ.Cross(HcCam(c));
        Vector3 Path(float t){
            float charge=Ease(t,.49f,1.6f);
            var r=c.Source.Lerp(c.Centre-dir*1.23f,charge);
            r+=side*(1.16f*Crest(charge)+.83f*MathF.Sin((t-1.6f)*14.96f)*Ease(t,1.56f,1.65f)*(1-Ease(t,1.99f,2.11f)));
            r+=Vector3.Up*(.56f*Crest((t-1.49f)/.32f)+.67f*Crest((t-1.81f)/.29f));
            return r.Lerp(c.Source,Ease(t,2.03f,2.69f));
        }
        if(!c.Clock.Fast){
            var opening=Camera.Transform;
            var camera=Camera.CreateTween();
            camera.TweenMethod(Callable.From<float>(time=>{
                float t=c.Clock.Map(time);
                var centre=c.Source.Lerp(c.Centre,.07f+.77f*Ease(t,.51f,1.56f))+Vector3.Up;
                var lens=centre+opening.Basis.Z*13.72f;
                float focus=Ease(t,.08f,1.08f)*(1-Ease(t,2.05f,2.66f));
                Camera.Transform=opening.InterpolateWith(new Transform3D(opening.Basis,lens),focus);
            }),0f,c.Clock.Real(2.69f),c.Clock.Real(2.69f));
            camera.TweenCallback(Callable.From(()=>Camera.Transform=opening));
        }
        Perform(c,2.71f,Path,t=>new Basis(Vector3.Up,MathF.PI*Ease(t,2.01f,2.17f)*(1-Ease(t,2.54f,2.68f))));
        HuntingStride(c,.41f,1.53f,1.61f);HuntingStride(c,2.06f,2.67f,1.87f);
        for(int j=-1;j<=1;j++){
            Vector3 Band(float t)=>W(Path(t)-c.Centre)+W(dir)*(.05f+.64f*j)+SZ*.77f+
                (SZ*MathF.Cos(t*8+j)+W(side)*MathF.Sin(t*8+j))*.64f;
            for(int k=0;k<21;k++){
                float t=.14f+.068f*k;
                Brief(f.Streak("Twist",Band(t),Band(t+.11f),.47f,j==0?red:gold,.93f),t,.31f,.14f);
            }
            float h=1.6f+(j+1)*.21f;
            var p=HcChest(c,c.Marks[0]);
            var axis=across.Rotated(HcCam(c),j*.92f);
            var contact=p+HcCam(c)*.71f;
            Scored(f,"Paint",[contact-axis*1.88f,contact,contact+axis*1.88f],.19f,red,h-.109f,.12f,.25f,Surface.Mint);
            Brief(f.Streak("Turn",contact-axis*1.78f,contact+axis*1.79f,1.31f,gold,.98f),h-.06f,.23f);
            Brief(f.Light("Blaze",p+HcCam(c)*.54f,2.83f,gold,Surface.Starburst,.96f),h-.042f,.17f,.29f);
            Brief(f.Streak("Paw",p-axis*1.63f,p+axis*1.63f,.97f,gold,.98f),h-.06f,.24f,.21f);
            Slivers(f,p,axis,.94f,6,red,h,.116f);
            HcBurst(c,HcWorld(c.Marks[0]),h,.91f,3);
            Quake(c,h,.073f,.1f);
        }
        if(JungleStudy is {Success:true} state){
            var here=W(c.Source-c.Centre);
            HcWake(f,"Rebound",HcLob(SZ*.9f,here+SZ*.72f,.96f),2.04f,.54f,13,1.14f,gold,red);
            if(state.Awakened)Brief(f.Light("Focus",here+SZ*1.46f,2.42f,gold,Surface.Starburst,.93f),2.49f,.43f);
        }
        return 1.07f;
    }

    float RipCover(Casting c)
    {
        c.Beats(.46f,.83f,1.56f,2.31f);
        var f=c.Stage(0,c.Centre);
        var front=HcCam(c);var x=SZ.Cross(front);
        var at=HcChest(c,c.Marks[0])+front*.52f;
        var mint=new Color("5ccf9c");var blue=new Color("175a7a");var hot=new Color("c6fffd");
        if(JungleStudy is {Success:true}){
            Brief(f.Light("Veil",at,3.46f,mint,Surface.Smoke,.89f),.06f,.78f,.21f);
            for(int i=-1;i<=1;i+=2){
                var foot=at+x*i*.74f-SZ*.81f;
                var guard=f.Hub("Frond",foot);
                guard.Hinge=front;
                guard.Turn.AddRange([(.29f,13*i),(.68f,18*i),(.98f,-43*i)]);
                guard.Path.AddRange([foot,foot,foot+x*i*.43f+SZ*1.19f+front*1.13f]);
                guard.PathAt.AddRange([0,.69f,1.054f]);
                guard.Sizes.AddRange([(0,.001f),(.14f,.001f),(.46f,1)]);
                guard.EndAtDuration=true;guard.Duration=1.059f;guard.FadeOut=0;
                Vane(f,guard,"Vein",[default,SZ*1.12f,SZ*2.24f],front,.099f,hot,Surface.Mint);
                for(int j=0;j<7;j++){
                    var stem=SZ*(.19f+j*.26f);
                    var curl=x*(.77f-.063f*j);
                    foreach(int s in new[]{-1,1}){
                        var tip=stem+curl*s+SZ*.44f;
                        Vane(f,guard,"Leaf",[stem,stem+curl*.57f*s+SZ*.14f,tip],front,.15f,s==i?blue:mint,Surface.Carving);
                        var torn=Brief(f.Add("Fragment",Shape.Rect,default,.25f,.54f,mint,Surface.Leaf),1.03f+j*.005f,.58f+.041f*j);
                        var end=foot+x*i*(.53f+.21f*j)+front*(1.47f+s*.58f);
                        Arc(torn,foot+x*i*(.51f+.16f*j)+SZ*(1.32f+.21f*j)+front,end with {Z=.1f},.18f+.066f*j,9);
                        torn.SwingDegrees=406;
                    }
                }
                Brief(f.Streak("Hook",at-SZ*.63f,foot+x*i*1.65f+SZ*1.81f,.59f,hot,.97f),.64f,.51f,.15f);
            }
            // The successful study uses the same persistent status as battle.
            var victim=c.Marks[0];
            var stun=Figures[victim].CreateTween();
            stun.TweenInterval(c.Clock.Real(1.56f));
            stun.TweenCallback(Callable.From(()=>Reel(victim,false)));
        }
        for(int j=-1;j<=1;j+=2){
            float h=j<0?1.2f:1.45f;
            for(int k=-1;k<=1;k++){
                var centre=at+x*(j*.29f+k*.26f);
                Scored(f,"Nail",[centre+SZ*1.32f-x*j*.48f,centre,centre-SZ*.73f+x*j*.45f],.113f,blue,h-.087f,.17f,.29f,Surface.Mint);
                var rake=Brief(f.Streak("Rake",centre+SZ*1.32f-x*j*.48f,centre-SZ*.73f+x*j*.45f,.52f,hot,.87f),h-.077f,.33f,.18f);
                rake.Travel=-SZ*.31f;
            }
            HcBurst(c,HcWorld(c.Marks[0]),h,.89f,5);
        }
        Quake(c,1.45f,.075f,.13f);
        return .83f;
    }

    float RunningLeap(Casting c)
    {
        c.Beats(.43f,.81f,1.38f,2.25f);
        var f=c.Stage(0,c.Centre);
        var (_,v,side)=HcFrame(c);
        var start=W(c.Source-c.Centre);
        var soil=new Color("98602c");var pale=new Color("fdedaf");
        var trail=-W(Vector3.Up.Cross(c.Line).Normalized())*1.47f;
        for(int k=0;k<14;k++){
            float u=k/14f;
            var takeoff=start.Lerp(-v*1.45f,u)+trail*Crest(u)+SZ*(.54f+7.76f*u*(1-u));
            var slip=Brief(f.Light("Turbulence",takeoff,.93f,pale,Surface.Smoke,.72f),.45f+.052f*k,.45f,.17f);
            slip.Travel=-v*.37f;
        }
        for(int i=-1;i<=1;i+=2){
            var paw=start+side*.39f*i;
            Brief(f.Floor("Press",paw+SZ*.09f,1.65f,pale,Surface.Pawprint,.86f),.16f,.61f,.29f);
            Slivers(f,paw,-v,1.52f,7,soil,.42f,.15f);
            Brief(f.Light("Spring",paw+SZ*.21f,2.19f,pale,Surface.Smoke,.78f),.39f,.54f,.14f).Travel=-v*1.47f;
        }
        var ground=SZ*.1f-v*.19f;
        Brief(f.Floor("Landing",ground+SZ*.026f,5.57f,pale,Surface.Wave,.98f),1.19f,.62f,.19f);
        Brief(f.Floor("Crush",ground,4.15f,soil,Surface.Fracture,.98f),1.16f,.89f,.19f).Blend=Blend.Alpha;
        for(int i=-4;i<=4;i++){
            var dir=v.Rotated(SZ,i*.36f);
            var at=ground+dir*.59f;
            var rolling=Brief(f.Light("Displaced soil",at+SZ*.23f,1.73f,pale,Surface.Smoke,.57f),1.21f,.68f,.17f);
            rolling.Travel=dir*2.14f+SZ*.47f;
            Scored(f,"Skid",[ground,at+dir*.72f,at+dir*1.96f],.144f,soil,1.21f,.19f,.38f,Surface.Masonry);
            Slivers(f,at,dir,1.51f,3,soil,1.22f,.21f);
        }
        HcBurst(c,HcWorld(c.Marks[0],.28f),1.2f,1.46f,12);
        HcWake(f,"Tail wind",HcBend(ground,start+SZ*.33f,side*.71f),1.54f,.41f,12,.8f,pale,soil);
        return .81f;
    }

    float HiddenClaws(Casting c)
    {
        c.Beats(.49f,.94f,1.81f,2.72f);
        var f=c.Stage(0,c.Centre);
        var (_,d,side)=HcFrame(c);
        var start=W(c.Source-c.Centre)+SZ*.81f;
        var gold=new Color("fcd55d");var black=new Color("412637");
        var at=HcChest(c,c.Marks[0]);
        Brief(f.Floor("Gain",start with {Z=.11f},3.42f,gold,Surface.Sundial,.92f),.06f,.82f,.19f);
        Brief(f.Light("Ready",start,1.96f,gold,Surface.Corona,.88f),.09f,.74f,.17f);
        var shot=HcBend(at,start,HcCam(c)*1.87f);
        HcWake(f,"Incoming",shot,.29f,.55f,14,.62f,gold,black);
        var bolt=HcRide(f,"Shot",shot,.23f,.29f,.55f);
        HcGrow(On(f.Light("Dart",at,1.64f,black,Surface.Plasma,.95f),bolt),.23f,.09f,.89f);
        var actor=Figures[c.Who.Id];var react=actor.CreateTween();
        react.TweenInterval(c.Clock.Real(.81f));
        react.TweenCallback(Callable.From(()=>Play(c.Who.Id,"CombatWound",1.65f,.03f)));
        react.TweenInterval(c.Clock.Real(1.06f)-c.Clock.Real(.81f));
        react.TweenCallback(Callable.From(()=>Play(c.Who.Id,"AttackUnarmed",1.51f,.07f)));
        react.TweenInterval(c.Clock.Real(1.93f)-c.Clock.Real(1.06f));
        react.TweenCallback(Callable.From(()=>Play(c.Who.Id,"Stand")));
        Brief(f.Light("Wound",start,2.27f,gold,Surface.Starburst,.91f),.8f,.27f,.2f);
        for(int i=-1;i<=1;i++){
            Vector3 Path(float u)=>start.Lerp(at,u)+Crest(u)*(side*i*.93f+SZ*(.83f-.23f*i*i)+HcCam(c)*2.13f);
            Scored(f,"Curved nail",Enumerable.Range(0,18).Select(k=>Path(k/17f)).ToArray(),.125f,gold,.91f,.67f,.22f,Surface.Mint);
            for(int j=0;j<16;j++){
                var beam=Brief(f.Streak("Counter",Path(j/17f),Path((j+2)/17f),.59f,gold,.98f),.91f+j*.04f,.39f,.16f);
                beam.Natural=true;
            }
        }
        HcBurst(c,HcWorld(c.Marks[0]),1.6f,1.21f,9);
        if(JungleStudy?.Success==true){
            var returnPath=HcBend(at,start,HcCam(c)*1.29f);
            var carrier=HcRide(f,"Theft",returnPath,.07f,1.68f,.65f);
            var token=On(f.Light("Enemy ward",at,1.15f,gold,Surface.Spark,.98f),carrier);
            HcGrow(token,.06f,.17f,2.41f);
            HcWake(f,"Return",returnPath,1.68f,.65f,14,.83f,gold,black);
            Brief(f.Floor("New buff",start with {Z=.076f},3.06f,gold,Surface.Wave,.94f),2.26f,.48f,.12f);
        }
        return .94f;
    }

    float LastStripe(Casting c)
    {
        c.Beats(.52f,.78f,1.34f,2.32f);
        var f=c.Stage(0,c.Centre);
        var (_,v,side)=HcFrame(c);
        var face=HcCam(c);var x=SZ.Cross(face);
        var night=new Color("210d27");var ash=new Color("ca85fc");
        bool alone=JungleStudy?.Success==true;
        float height=alone?3.85f:2.62f;
        var start=W(c.Source-c.Centre)+SZ*.81f;
        var foot=SZ*.13f;
        HcWake(f,"Gather",HcBend(start,-v*1.46f+SZ*1.15f,-side*.72f),.08f,.66f,17,.91f,ash,night);
        Vector3 Cut(float u)=>-v*(1.26f*(1-u))+SZ*(.14f+height*Crest(u*.93f+.07f))+x*(.98f*u-.66f);
        var strip=Enumerable.Range(0,22).Select(k=>Cut(k/21f)).ToArray();
        for(int k=0;k<21;k++){
            float width=(alone?.37f:.22f)*(.24f+.76f*Crest((k+.5f)/21f));
            var core=Brief(f.Limb("Last stripe",strip[k],strip[k+1],width,night,Surface.Plain,.94f),.69f+.023f*k,.4f);
            core.Natural=true;core.Blend=Blend.Alpha;
        }
        foreach(int i in new[]{-1,1})
            Scored(f,"Silver",strip.Select(p=>p+x*(i*.16f)+face*.1f).ToArray(),.093f,ash,.69f,.49f,.31f,Surface.Mint);
        for(int i=0;i<20;i++){
            var a=Cut(i/21f);var b=Cut((i+2)/21f);
            var edge=Brief(f.Streak("Edge",a,b,alone?1.48f:.94f,ash,.97f),.69f+.023f*i,.49f,.32f);
            edge.Natural=true;
            var ink=Brief(f.Streak("Shadow",a+face*.13f,b+face*.13f,alone?1.14f:.69f,night,.96f),.71f+.023f*i,.42f,.28f);
            ink.Blend=Blend.Alpha;ink.Natural=true;
        }
        for(int i=-2;i<=2;i++){
            var toe=foot+x*.21f*i;
            Brief(f.Streak("Tear",toe,toe+v*2.24f+x*i*.59f,.43f,night,.97f),1.21f,.88f,.21f).Blend=Blend.Alpha;
            Slivers(f,toe,v,.91f,4,night,1.21f,.13f);
            var strand=Brief(f.Light("Loose end",toe+SZ*.49f,1.19f,night,Surface.Smoke,.82f),1.29f+.044f*i,.61f);
            strand.Travel=x*i*.62f+SZ*1.42f;strand.Blend=Blend.Alpha;
        }
        HcBurst(c,HcWorld(c.Marks[0]),1.2f,alone?1.63f:.92f,8);
        HcWake(f,"Draw",HcLob(foot,start,.73f),1.52f,.58f,15,.63f,ash,night);
        return .78f;
    }
}
