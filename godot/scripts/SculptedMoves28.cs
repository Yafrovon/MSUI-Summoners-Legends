using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The family moves of the Plainstrider (84), the Moon Owl (85) and the
// Frostsaber (86): their own basics, second skills and alternate signatures.
// Each is written in the colours of its subject. The caster's element regrades
// them, except the moves only one element owns, which are drawn for it outright.
public partial class Valley
{
    // A world point in the axes of a stage that stands at origin with the given yaw.
    static Vector3 F84Local(Vector3 origin,float yaw,Vector3 world)
    {
        var g=(world-origin).Rotated(Vector3.Up,-yaw);
        return new(g.X,-g.Z,g.Y);
    }
    // A unit's height, kept inside what a prop built around it can follow.
    float F84Tall(int m)=>Math.Clamp(bodies.GetValueOrDefault(m,1.8f),1.2f,2.6f);

    // ── Ruff Lash · quill ruff ───────────────────────────────────────────────
    // A ruff of stiff pink quills flares open at neck height beside the strider,
    // snaps forward round the target on the blow and folds flat.
    float F84RuffLash(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color pink=Rgb(.86f,.36f,.5f),horn=Rgb(.8f,.66f,.28f),slate=Rgb(.3f,.34f,.42f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.34f),snap=hit-born;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            float neck=F84Tall(m)*.68f;
            var s=c.Stage(born,Places[m]-dir*.75f,Heading(dir));
            s.Floor("Stain",new(.75f,0,.05f),2.2f,Rgb(.03f,.02f,.03f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var collar=s.Add("Collar",Shape.Torus,new(0,0,neck),.62f,.62f,horn,Surface.Ivory,Aim(SX));
            collar.Thickness=.22f;collar.GrowFrom=.3f;collar.Duration=.1f;
            for(int i=0;i<9;i++){
                float a=i*MathF.Tau/9+.2f;
                var radial=new Vector3(0,MathF.Cos(a),MathF.Sin(a));
                var knuckle=new Vector3(0,0,neck)+radial*.3f;
                // Each quill turns about the tangent of the collar: folded forward, flared, snapped shut, folded.
                var hinge=s.Hub($"Quill hinge {i}",knuckle);
                hinge.Hinge=new(0,MathF.Sin(a),-MathF.Cos(a));
                hinge.Turn.AddRange([(0,80),(.1f,-12),(snap-.07f,-12),(snap,58),(snap+.14f,58),(snap+.3f,86)]);
                hinge.StartAt=.005f*i;
                var quill=On(s.Limb($"Quill {i}",knuckle,knuckle+radial*(.8f+.12f*(i%2)),.15f,pink,Surface.Ivory,kind:Shape.Cone),hinge);
                quill.Segments=6;
                if(i%2==0){
                    var sheath=On(s.Limb($"Sheath {i}",knuckle,knuckle+radial*.3f,.2f,slate,Surface.Runestone),hinge);
                    sheath.Segments=6;sheath.Lavish=i%4==2;
                }
            }
            Brief(s.Light("Snap",new(.75f,0,neck),2.2f,light,Surface.Starburst,.95f),snap-.02f,.24f,.3f);
            Brief(s.Floor("Ring",new(.75f,0,.09f),2.6f,main,Surface.Wave,.85f),snap,.4f,.2f);
            for(int i=0;i<3;i++){
                var plume=K9Card(s,$"Loose plume {i}",new(.55f,.3f*(i-1),neck),.2f,.55f,pink,Surface.Plank,new(40*i-40,0,70*i));
                Brief(plume,snap+.02f*i,.42f);plume.Travel=new(.6f,.5f*(i-1),.5f);plume.SwingDegrees=200;plume.Lavish=i>0;
            }
            s.Lasts(snap+.45f);
        }
        return hit;
    }

    // ── Feather Flurry · feather dust-devil ──────────────────────────────────
    // A column of straw, twigs and long pink plumes spins up from the dust beside
    // the caster, walks through the enemy line and tugs a thread of light off each
    // foe as it passes. It unwinds and the plumes drift down.
    float F84FeatherFlurry(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color pink=Rgb(.86f,.36f,.5f),straw=Rgb(.8f,.68f,.3f),chaff=Rgb(.62f,.5f,.24f),sky=Rgb(.45f,.7f,.95f),twig=Rgb(.42f,.3f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),run=hit-.45f-born,gone=hit+.35f-born;
        c.Beats(formed:born+.4f,act:born+run,settle:hit+.3f,end:hit+1.45f);
        var dir=K9Dir(c);
        float yaw=Heading(dir);
        var s=c.Stage(born,c.Source,yaw);
        var spots=c.Marks.ToDictionary(m=>m,m=>F84Local(c.Source,yaw,Places[m]));
        var home=new Vector3(1.3f,1,0);
        var far=new Vector3(Math.Max(home.X+2,spots.Values.Max(p=>p.X)+1.3f),0,0);
        s.Floor("Dust shade",home+SZ*.04f,2.8f,Rgb(.04f,.03f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
        Brief(s.Floor("Stirred dust",home+SZ*.08f,3.2f,straw,Surface.Wave,.8f),0,.5f,.2f);
        var devil=s.Hub("Devil",home);
        devil.Path.AddRange([home,home,far,far]);devil.PathAt.AddRange([0,run,gone,gone+.45f]);
        // It turns faster as it sets off, and winds down to nothing where it stops.
        devil.Animate=(p,t)=>{
            float k=Mathf.SmoothStep(0,.35f,t)*(1-Mathf.SmoothStep(gone+.05f,gone+.42f,t));
            p.Node.Basis=new Basis(SZ,t*(6+5*Mathf.SmoothStep(0,run,t))).Scaled(Vector3.One*Math.Max(.02f,k));
        };
        Piece D(Piece p)=>On(p,devil);
        for(int j=0;j<5;j++){
            float d=1+.56f*j;
            var whorl=D(s.Add($"Whorl {j}",Shape.Torus,home+new Vector3(.08f*(j%2*2-1),.06f*j-.1f,.35f+.6f*j),d,d,j%2==0?straw:chaff,Surface.Ivory));
            whorl.Thickness=.07f;whorl.Segments=20;whorl.StartAt=.05f*j;whorl.GrowFrom=.2f;whorl.Duration=.25f;
        }
        for(int i=0;i<8;i++){
            float a=i*2.4f,r=.55f+.11f*i;
            var plume=D(K9Card(s,$"Plume {i}",home+new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),.45f+.33f*i),.26f,1,pink,Surface.Plank,
                Aim(new Vector3(-MathF.Sin(a),MathF.Cos(a),.4f))));
            plume.StartAt=.04f*i;plume.FadeIn=.12f;plume.Lavish=i%3==2;
        }
        for(int i=0;i<6;i++){
            float a=i*1.9f+.7f,r=.4f+.2f*(i%3),z=.3f+.45f*i;
            var foot=home+new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),z);
            var stick=D(s.Limb($"Twig {i}",foot,foot+new Vector3(-.4f*MathF.Sin(a),.4f*MathF.Cos(a),.15f),.06f,i%2==0?twig:straw,Surface.Bark));
            stick.Segments=6;stick.StartAt=.05f*i;stick.Lavish=i%2==1;
        }
        D(s.Streak("Draught",home+SZ*.1f,home+SZ*3.3f,1.5f,sky,.55f,Surface.Helix)).FadeIn=.3f;
        for(int i=0;i<3;i++){
            var haze=D(s.Light($"Dust {i}",home+SZ*(.5f+.9f*i),1.6f+.5f*i,Rgb(.6f,.55f,.45f),Surface.Smoke,.4f));
            haze.FadeIn=.25f;haze.Lavish=i==1;
        }
        D(s.Floor("Scour",home+SZ*.07f,2.4f,straw*.7f,Surface.Stud,.4f)).FadeIn=.2f;
        foreach(int m in c.Marks){
            var spot=spots[m];
            float share=Math.Clamp((spot.X-home.X)/(far.X-home.X),0,1),pass=run+share*(gone-run);
            var chest=spot+SZ*1.1f;
            var core=home.Lerp(far,Math.Clamp(share+.18f,0,1))+SZ*1.6f;
            Brief(s.Streak($"Thread {m}",chest,core,.3f,light,.85f),pass-.05f,.3f,.4f);
            var tug=s.Light($"Tug {m}",chest,.9f,light,Surface.Spark,1);
            tug.Path.AddRange([chest,chest.Lerp(core,.5f)+SZ*.5f,core]);Brief(tug,pass-.05f,.32f);
            Brief(s.Light($"Buffet {m}",chest,1.8f,sky,Surface.Starburst,.8f),pass-.02f,.22f,.3f);
            Brief(s.Floor($"Ruffle {m}",spot+SZ*.09f,2.6f,main,Surface.Wave,.8f),pass,.4f,.2f).Lavish=true;
        }
        // What it carried comes down where it stopped.
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.4f;
            var drift=K9Card(s,$"Drifting plume {i}",far+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),2.1f+.2f*(i%3)),.24f,.8f,i%3==2?straw:pink,Surface.Plank,new(70,0,60*i));
            Brief(drift,gone+.12f+.03f*i,.75f);drift.Travel=new(.35f*MathF.Cos(a),.35f*MathF.Sin(a),-1.9f);drift.SwingDegrees=120;drift.Lavish=i%2==1;
        }
        s.Lasts(gone+1);
        var fx=Sparks(c,c.Centre,hit);
        Scatter(fx,c.Pal,Up*.8f,0,.7f,20);
        return born+run;
    }

    // ── Talon Kick · two-toed foot ───────────────────────────────────────────
    // A giant scaled leg stands beside the strider, cocks at the knee and kicks
    // the target twice. The spur leaves a green scratch each time.
    float F84TalonKick(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color hide=Rgb(.36f,.44f,.56f),dark=Rgb(.2f,.25f,.34f),horn=Rgb(.82f,.68f,.3f),venom=Rgb(.4f,.9f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.45f),first=hit-born,second=first+.22f;
        var dir=K9Dir(c);
        var aside=dir.Cross(Vector3.Up).Normalized();
        if(aside.Z>0)aside=-aside;
        foreach(int m in c.Marks){
            var stand=Places[m]-dir*1.5f+aside*.7f;
            var aim=Places[m]-stand;
            float size=Math.Clamp(F84Tall(m)/1.8f,.85f,1.3f),reach=aim.Length()/size;
            var s=c.Stage(born,stand,Heading(aim),size);
            var prey=new Vector3(reach,0,0);
            s.Floor("Stain",prey+SZ*.05f,2.6f,Rgb(.02f,.03f,.03f),Surface.Veil,.6f).Blend=Blend.Alpha;
            Vector3 hip=new(-.15f,0,2.3f),knee=new(.5f,0,1.5f),ankle=new(.2f,0,.6f);
            var thigh=s.Hub("Hip",hip);
            thigh.Hinge=SY;thigh.Turn.AddRange([(0,8),(first-.1f,10),(first,-16),(first+.1f,4),(second-.08f,10),(second,-16),(second+.3f,6)]);
            thigh.GrowFrom=.25f;thigh.Duration=.14f;
            Piece H(Piece p)=>On(p,thigh);
            H(s.Ovoid("Haunch",hip,new(.5f,0,-.6f),.8f,1.1f,hide,Surface.Plasma));
            H(s.Limb("Thigh",hip,knee,.44f,hide,Surface.Plasma));
            // The shank swings from the knee: cocked back, out to the target, back, and out again.
            var shank=H(s.Hub("Knee",knee));
            shank.Hinge=SY;shank.Turn.AddRange([(0,30),(first-.1f,42),(first,-60),(first+.08f,-20),(second-.08f,40),(second,-60),(second+.12f,-10),(second+.3f,20)]);
            Piece K(Piece p)=>On(p,shank);
            K(s.Ovoid("Knee joint",knee,SY,.5f,.5f,dark,Surface.Runestone));
            K(s.Limb("Shank",knee,ankle,.26f,hide,Surface.Plasma));
            for(int j=0;j<3;j++){
                var band=K(s.Add($"Scute {j}",Shape.Torus,knee.Lerp(ankle,.3f+.25f*j),.34f,.34f,j==1?horn:dark,Surface.Ivory,Aim(ankle-knee)));
                band.Thickness=.3f;band.Segments=12;band.Lavish=j==2;
            }
            K(s.Ovoid("Ankle",ankle,SY,.36f,.36f,dark,Surface.Runestone));
            for(int toe=-1;toe<=1;toe+=2){
                var tip=new Vector3(.95f,toe*.22f,.32f);
                K(s.Limb($"Toe {toe}",ankle,tip,.22f,hide,Surface.Plasma));
                var claw=K(s.Limb($"Claw {toe}",tip,new Vector3(1.32f,toe*.26f,.2f),.18f,horn,Surface.Ivory,kind:Shape.Cone));
                claw.Segments=6;
            }
            var spur=K(s.Limb("Spur",ankle,new Vector3(-.12f,0,.22f),.16f,horn,Surface.Ivory,kind:Shape.Cone));
            spur.Segments=6;
            K(s.Light("Spur venom",new Vector3(1.3f,0,.22f),.6f,venom,Surface.Spark,.9f));
            for(int n=0;n<2;n++){
                float at=n==0?first:second,lean=n==0?1:-1;
                Brief(s.Streak($"Scratch {n}",prey+new Vector3(-.3f,.38f*lean,1.65f),prey+new Vector3(.3f,-.38f*lean,.6f),.5f,venom,.9f),at,.5f,.5f);
                Brief(s.Light($"Kick {n}",prey+SZ*1.1f,2.3f,light,Surface.Starburst,.95f),at-.02f,.22f,.3f);
                Brief(s.Floor($"Ring {n}",prey+SZ*.09f,2.8f,main,Surface.Wave,.85f),at,.4f,.2f).Lavish=n==1;
            }
            var fume=s.Light("Venom fume",prey+SZ*1,1.6f,venom,Surface.Smoke,.45f);
            Brief(fume,second+.04f,.5f,.5f);fume.Travel=SZ*.6f;fume.Lavish=true;
            s.Lasts(second+.55f);
        }
        Quake(c,hit+.22f,.05f,.2f);
        return hit;
    }

    // ── Swift Dash · stick nest ──────────────────────────────────────────────
    // A ring nest of sticks appears beside the target. The strider streaks past,
    // a bright plate is plucked off the target and dropped in the nest, and two
    // kicks follow. The nest stays, glinting, and fades.
    float F84SwiftDash(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color straw=Rgb(.74f,.62f,.3f),stick=Rgb(.44f,.31f,.18f),pink=Rgb(.86f,.36f,.5f),steel=Rgb(.4f,.52f,.72f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),pluck=hit-.28f-born,first=hit-born,second=first+.2f;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            var seat=K9Open(Places[m]+dir*1.2f+new Vector3(0,0,-.5f),.9f,new Vector3(0,0,-1));
            var s=c.Stage(born,seat);
            var prey=F84Local(seat,0,Places[m]);
            var along=F84Local(Vector3.Zero,0,dir);
            s.Floor("Nest shade",new(0,0,.04f),2.6f,Rgb(.04f,.03f,.02f),Surface.Veil,.65f).Blend=Blend.Alpha;
            s.Floor("Prey shade",prey+SZ*.04f,2.4f,Rgb(.03f,.02f,.03f),Surface.Veil,.55f).Blend=Blend.Alpha;
            Brief(s.Floor("Settle",new(0,0,.08f),2.8f,straw,Surface.Wave,.8f),0,.45f,.2f);
            var bed=s.Add("Straw bed",Shape.Torus,new(0,0,.14f),1.5f,1.5f,straw,Surface.Ivory);
            bed.Thickness=.3f;bed.Segments=20;bed.GrowFrom=.2f;bed.Duration=.2f;
            s.Floor("Lining",new(0,0,.1f),1.5f,straw*.6f,Surface.Stud,.5f).FadeIn=.2f;
            for(int i=0;i<14;i++){
                float a=i*MathF.Tau/14,r=.74f-.08f*(i%2);
                var mid=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),.18f+.12f*(i%2));
                var lie=new Vector3(-MathF.Sin(a),MathF.Cos(a),.12f*(i%3-1));
                var twig=s.Limb($"Stick {i}",mid-lie*.5f,mid+lie*.5f,.08f,i%3==0?straw:stick,Surface.Bark);
                twig.Segments=6;twig.StartAt=.02f*i;twig.GrowFrom=.2f;twig.Duration=.2f;twig.Lavish=i%4==3;
            }
            for(int i=0;i<3;i++){
                float a=i*2.1f+.6f;
                var plume=K9Card(s,$"Tucked plume {i}",new(.7f*MathF.Cos(a),.7f*MathF.Sin(a),.2f),.2f,.7f,pink,Surface.Plank,
                    Aim(new Vector3(MathF.Cos(a),MathF.Sin(a),.9f)));
                plume.StartAt=.3f+.04f*i;plume.FadeIn=.1f;plume.Lavish=i==2;
            }
            // The pass: a wake through the target, the plate torn off and carried to the nest.
            Brief(s.Streak("Dash",prey-along*2.4f+SZ*.9f,prey+along*1.4f+SZ*.9f,1.1f,pink,.7f),pluck-.12f,.3f,.4f);
            Brief(s.Light("Pluck",prey+SZ*1.1f,1.9f,steel.Lerp(Colors.White,.3f),Surface.Starburst,.9f),pluck-.02f,.2f,.3f);
            var plate=s.Add("Plate",Shape.BevelBlock,default,.5f,.34f,steel,Surface.Bronze,new(20,10,40));
            Arc(plate,prey+SZ*1.1f,new Vector3(0,0,.32f),1.3f,10);
            plate.StartAt=pluck;plate.Duration=.26f;plate.SwingDegrees=540;
            var glint=s.Light("Glint",new(0,0,.5f),.9f,light,Surface.Spark,.95f);
            glint.StartAt=pluck+.26f;glint.FlashEvery=.22f;glint.FlashOn=.11f;
            for(int n=0;n<2;n++){
                float at=n==0?first:second;
                for(int toe=-1;toe<=1;toe+=2)
                    Brief(s.Streak($"Kick {n}/{toe}",prey-along*.5f+new Vector3(0,0,1.7f)+SY*(.2f*toe),prey+along*.4f+new Vector3(0,0,.5f)+SY*(.12f*toe),.42f,toe<0?light:straw,.95f),at-.02f,.28f,.5f);
                Brief(s.Light($"Blow {n}",prey+SZ*1.1f,2.4f,light,Surface.Starburst,.95f),at-.02f,.22f,.3f);
                Brief(s.Floor($"Ring {n}",prey+SZ*.09f,3,main,Surface.Wave,.85f),at,.4f,.2f).Lavish=n==0;
            }
            var dust=s.Light("Dust",prey+SZ*.4f,2,Rgb(.6f,.55f,.45f),Surface.Smoke,.45f);
            Brief(dust,first,.7f,.5f);dust.Travel=SZ*.7f;dust.Lavish=true;
            s.Lasts(second+.95f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        }
        Quake(c,hit+.2f,.07f,.2f);
        return hit;
    }

    // ── Beak Dive · giant flight feather ─────────────────────────────────────
    // Light only. A white flight feather as long as a lance, its quill tipped in
    // gold, hangs over the target, drops point-first through it and stands
    // quivering in a split floor.
    float F84BeakDive(Casting c)
    {
        c.Tone=null;
        Color vane=Rgb(.62f,.62f,.6f),rib=Rgb(.5f,.52f,.56f),gold=Rgb(.95f,.74f,.25f),sky=Rgb(.7f,.88f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),drop=hit-.12f-born,land=hit-born,gone=land+.8f;
        var dir=K9Dir(c);
        float yaw=Heading(dir);
        foreach(int m in c.Marks){
            float tall=F84Tall(m);
            var s=c.Stage(born,Places[m],yaw);
            var hang=new Vector3(-.7f,0,tall+1.1f);
            // The hub sits at the floor where the quill goes in. The point reaches 0.45 below it.
            var feather=s.Hub("Feather",Vector3.Zero);
            feather.Path.AddRange([hang+SZ*3,hang,hang,Vector3.Zero,Vector3.Zero,-SZ*4.6f]);
            feather.PathAt.AddRange([0,.3f,drop,land,gone,gone+.3f]);
            feather.Animate=(p,t)=>{
                float lean=-10+(t>land?7*MathF.Exp(-(t-land)*5)*MathF.Sin((t-land)*42):0);
                p.Node.Basis=new Basis(SY,Mathf.DegToRad(lean));
            };
            Piece F(Piece p)=>On(p,feather);
            var nib=F(s.Limb("Quill point",new Vector3(0,0,.7f),new Vector3(0,0,-.45f),.24f,gold,Surface.Bronze,kind:Shape.Cone));
            nib.Segments=10;
            var ferrule=F(s.Add("Ferrule",Shape.Torus,new(0,0,.72f),.3f,.3f,gold,Surface.Bronze));
            ferrule.Thickness=.3f;ferrule.Segments=14;
            F(s.Limb("Shaft",new Vector3(0,0,.7f),new Vector3(0,0,3.95f),.11f,rib,Surface.Ivory)).Segments=8;
            for(int k=0;k<2;k++)
                F(s.Add($"Vane {k}",Shape.Rect,new(0,0,2.4f),1.15f,3.2f,vane,Surface.Plank,new(0,0,90*k))).FadeIn=.12f;
            F(s.Streak("Sheen",new(0,0,.9f),new(0,0,3.95f),.5f,sky,.55f));
            F(s.Light("Crown light",new(0,0,3.9f),1.6f,sky,Surface.Corona,.6f));
            F(s.Light("Gold glint",new(0,0,.72f),.8f,gold,Surface.Spark,.9f));
            Brief(s.Streak("Shaft of day",new(0,0,7),new(0,0,.3f),.4f,sky,.6f),.3f,Math.Max(.1f,drop-.3f),.5f);
            Brief(s.Streak("Plunge",hang+SZ*3.6f,new(0,0,1),.8f,sky,.7f),drop,.2f,.5f);
            Brief(s.Light("Strike",new(0,0,1),3.4f,Colors.White.Lerp(gold,.3f),Surface.Starburst,1),land-.02f,.3f,.3f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.5f;
                var fleck=K9Card(s,$"Down {i}",new(.4f*MathF.Cos(a),.4f*MathF.Sin(a),1.4f+.2f*(i%3)),.16f,.42f,vane,Surface.Plank,new(60,0,70*i));
                Brief(fleck,land+.03f*i,.8f);fleck.Travel=new(.7f*MathF.Cos(a),.7f*MathF.Sin(a),-.9f);fleck.SwingDegrees=160;fleck.Lavish=i>1;
            }
            s.Lasts(gone+.35f);
            var ground=c.Stage(hit,Places[m],yaw,.55f);
            Fissures(ground,gold,sky);
            ground.Lasts(1.2f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up,0,.5f,6);
            Scatter(fx,c.Pal,Up*.3f,0,.9f,36,true);
        }
        return hit;
    }

    // ── Crescent Quill · sickle feather ──────────────────────────────────────
    // A curved pinion feather is flung spinning like a throwing stick. It clips
    // the target with a pale flash and drifts down beyond it.
    float F85CrescentQuill(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color cream=Rgb(.58f,.55f,.46f),moon=Rgb(.5f,.66f,.9f),amber=Rgb(.9f,.6f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.4f),fly=hit-born;
        c.Beats(formed:born+.08f,act:born+.1f,settle:hit+.08f,end:hit+.85f);
        var s=c.Stage(born,Vector3.Zero);
        foreach(int m in c.Marks){
            var hand=W(c.Source)+SZ*1.3f;
            var mark=W(Places[m])+SZ*1.1f;
            var flight=mark-hand;
            var onward=new Vector3(flight.X,flight.Y,0).Normalized();
            var bow=new Vector3(-onward.Y,onward.X,0)*.8f;
            var stick=s.Hub($"Feather {m}",hand);
            for(int k=0;k<=10;k++){
                float u=k/10f,arch=MathF.Sin(u*MathF.PI);
                stick.Path.Add(hand.Lerp(mark,u)+bow*arch+SZ*(.5f*arch));stick.PathAt.Add(fly*u);
            }
            var rest=mark+onward*.9f+bow*.3f;
            rest.Z=.15f;
            stick.Path.Add(mark+onward*.5f+SZ*.3f);stick.PathAt.Add(fly+.25f);
            stick.Path.Add(rest);stick.PathAt.Add(fly+.6f);
            // A flat spin while it flies, a slow turn as it settles.
            stick.Animate=(p,t)=>p.Node.Basis=new Basis(SZ,t<fly?t*30:fly*30+(t-fly)*6);
            // The crescent lies flat: three vanes along an arc, a quill through them and an amber point.
            Vector3 Bend(float degrees)=>hand+new Vector3(.5f*MathF.Cos(Mathf.DegToRad(degrees)),.5f*MathF.Sin(Mathf.DegToRad(degrees))-.25f,0);
            for(int k=0;k<3;k++){
                Vector3 a=Bend(30+40*k),b=Bend(70+40*k),d=b-a;
                var vane=On(s.Add($"Vane {m}/{k}",Shape.Rect,(a+b)*.5f,.26f,d.Length()*1.5f,cream,Surface.Plank,
                    new(90,0,Mathf.RadToDeg(MathF.Atan2(d.X,-d.Y)))),stick);
                vane.FadeIn=.06f;
                On(s.Limb($"Rib {m}/{k}",a,b,.06f,k==1?moon:cream,Surface.Ivory),stick).Segments=6;
            }
            var point=On(s.Limb($"Quill point {m}",Bend(30),Bend(30)+new Vector3(.2f,-.16f,0),.1f,amber,Surface.Bronze,kind:Shape.Cone),stick);
            point.Segments=6;
            var gleam=s.Light($"Gleam {m}",hand,1.1f,moon,Surface.Spark,.8f);
            gleam.Path.AddRange(stick.Path);gleam.PathAt.AddRange(stick.PathAt);
            gleam.Duration=fly+.6f;gleam.EndAtDuration=true;gleam.FadeOut=.3f;
            var floor=mark with{Z=0};
            Brief(s.Light($"Clip {m}",mark,2.2f,light.Lerp(Colors.White,.3f),Surface.Starburst,.95f),fly-.02f,.24f,.3f);
            Brief(s.Floor($"Ring {m}",floor+SZ*.08f,2.4f,main,Surface.Wave,.8f),fly,.4f,.2f);
            for(int i=0;i<3;i++){
                var fleck=s.Light($"Fleck {m}/{i}",mark+new Vector3(.2f*(i-1),.15f*(1-i),.1f),.4f,i==1?amber:cream,Surface.Spark,.9f);
                Brief(fleck,fly+.03f*i,.5f);fleck.Travel=new(.3f*(i-1),.2f,-.7f);fleck.Lavish=i>0;
            }
        }
        s.Lasts(fly+.75f);
        return born+.02f;
    }

    // ── Jade Egg · jade egg ──────────────────────────────────────────────────
    // A large pale-green egg rises in a ring of down among the party and glows
    // from within. It cracks along its seam, the upper half lifts on a hinge, and
    // soft light and down float out to every ally.
    float F85JadeEgg(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color jade=Rgb(.42f,.72f,.5f),deep=Rgb(.24f,.48f,.36f),down=Rgb(.6f,.57f,.46f),amber=Rgb(1,.7f,.25f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),open=hit-.42f-born,send=hit-.26f-born,heal=hit-born,sink=heal+.6f;
        c.Beats(formed:born+.42f,act:born+open,settle:hit+.1f,end:hit+1.35f);
        var seat=K9Open(c.Centre,1.6f,new Vector3(0,0,-1));
        var s=c.Stage(born,seat);
        // A soft roost for it to come from: shade, a warm glow and one stir of the floor.
        s.Floor("Roost shade",new(0,0,.04f),3.2f,Rgb(.02f,.04f,.03f),Surface.Veil,.6f).Blend=Blend.Alpha;
        var warm=s.Floor("Roost glow",new(0,0,.06f),3,main*.5f,Surface.Stud,.45f);
        warm.FadeIn=.2f;warm.GrowFrom=.3f;warm.Duration=.3f;
        Brief(s.Floor("Stir",new(0,0,.08f),3.4f,light,Surface.Wave,.7f),0,.5f,.2f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.2f,.03f,.34f,sink,.32f);
        Piece R(Piece p)=>On(p,rise);
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;
            var tuft=R(s.Ovoid($"Down {i}",new(.85f*MathF.Cos(a),.85f*MathF.Sin(a),.14f),new(MathF.Cos(a),MathF.Sin(a),.5f),.34f,.5f,i%2==0?down:down*.8f,Surface.Ivory));
            tuft.StartAt=.03f*i;tuft.Lavish=i%3==2;
        }
        R(s.Ovoid("Lower shell",new(0,0,.62f),SZ,1.3f,1.1f,jade,Surface.Ivory));
        var seam=R(s.Add("Seam",Shape.Torus,new(0,0,.9f),1.24f,1.24f,deep,Surface.Ivory));
        seam.Thickness=.07f;seam.Segments=24;
        // The upper half is hinged at the back of the seam.
        var lid=R(s.Hub("Lid",new(-.6f,0,.9f)));
        lid.Hinge=SY;lid.Turn.AddRange([(0,0),(open,0),(open+.16f,-68),(heal+.4f,-68),(heal+.58f,0)]);
        On(s.Ovoid("Upper shell",new(0,0,1.22f),SZ,1.16f,1.1f,jade,Surface.Ivory),lid);
        for(int i=0;i<3;i++){
            float a=i*2.1f+.4f;
            var speck=On(s.Ovoid($"Speckle {i}",new(.44f*MathF.Cos(a),.44f*MathF.Sin(a),1.5f),new(MathF.Cos(a),MathF.Sin(a),.8f),.2f,.08f,deep,Surface.Ivory),lid);
            speck.Lavish=i==2;
        }
        var yolk=R(s.Light("Yolk light",new(0,0,.98f),1.7f,amber,Surface.Corona,.8f));
        yolk.StartAt=.3f;yolk.FadeIn=.3f;yolk.Sizes.AddRange([(0,.6f),(open-.3f,1),(open+.16f,1.9f),(heal+.4f,1.4f)]);
        var white=R(s.Add("Glow within",Shape.Disc,new(0,0,.93f),1.5f,1.5f,amber,Surface.Stud,new(90,0,0),.9f));
        white.StartAt=open;white.FadeIn=.12f;
        for(int i=0;i<3;i++){
            float a=i*2.1f;
            var crack=R(s.Streak($"Crack {i}",new(.62f*MathF.Cos(a),.62f*MathF.Sin(a),.9f),new(.62f*MathF.Cos(a+.9f),.62f*MathF.Sin(a+.9f),.96f),.3f,amber,.9f));
            Brief(crack,open-.16f+.03f*i,.16f);crack.FlashEvery=.05f;crack.FlashOn=.03f;crack.JitterDegrees=14;
        }
        Brief(s.Light("Hatch",new(0,0,1.1f),3.6f,light,Surface.Starburst,.9f),open+.1f,.3f,.3f);
        foreach(int m in c.Marks){
            var to=F84Local(seat,0,Places[m])+SZ*1.1f;
            var warmth=s.Light($"Warmth {m}",default,1.3f,amber,Surface.Spark,1);
            Arc(warmth,new Vector3(0,0,1.25f),to,1.1f,10);Brief(warmth,send,heal-send);
            var feather=K9Card(s,$"Down feather {m}",default,.18f,.5f,down,Surface.Plank,new(60,0,40));
            feather.Path.AddRange(warmth.Path);Brief(feather,send+.03f,heal-send);feather.SwingDegrees=220;feather.Lavish=true;
            var mend=c.Stage(hit,Places[m]);
            Brief(mend.Floor("Nestle",new(0,0,.08f),2.6f,main,Surface.Wave,.85f),0,.6f,.2f);
            Brief(mend.Light("Mended",new(0,0,1.1f),2.3f,amber.Lerp(Colors.White,.4f),Surface.Starburst,.8f),0,.4f,.4f);
            for(int i=0;i<5;i++){
                float a=i*2.399963f;
                var fleck=mend.Light($"Fleck {i}",new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.3f),.4f,i%2==0?jade:amber,Surface.Spark,.9f);
                Brief(fleck,.05f*i,.7f);fleck.Travel=SZ*(1.6f+.2f*(i%3));fleck.Lavish=i>2;
            }
            mend.Lasts(.9f);
        }
        s.Lasts(sink+.4f);
        return born+open;
    }

    // ── Night Flight · feather mobile ────────────────────────────────────────
    // A hoop hung with three moonstone crescents and long feathers lowers over
    // the party on a cord and spins up. Each crescent chimes in turn and sends a
    // ring of light down over the allies.
    float F85NightFlight(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color silver=Rgb(.55f,.66f,.85f),cream=Rgb(.58f,.55f,.46f),plum=Rgb(.45f,.2f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),spin=hit-.7f-born,pulse=hit-born,away=pulse+.55f;
        c.Beats(formed:born+.4f,act:born+spin,settle:hit+.1f,end:hit+1.25f);
        float hoop=Math.Clamp(c.Spread*.5f,1.1f,1.7f),high=c.Who.Enemy?2.9f:3.3f;
        var s=c.Stage(born,c.Centre);
        var hung=new Vector3(0,0,high);
        var mobile=s.Hub("Mobile",hung);
        mobile.Path.AddRange([hung+SZ*3.4f,hung,hung,hung+SZ*3.8f]);mobile.PathAt.AddRange([0,.36f,away,away+.35f]);
        mobile.Animate=(p,t)=>p.Node.Basis=new Basis(SZ,.8f*t+4.5f*MathF.Pow(Math.Max(0,t-spin),2));
        Piece M(Piece p)=>On(p,mobile);
        var rim=M(s.Add("Hoop",Shape.Torus,hung,2*hoop,2*hoop,silver,Surface.Bronze));
        rim.Thickness=.035f;rim.Segments=28;
        var knot=hung+SZ*.9f;
        M(s.Limb("Cord",knot,hung+SZ*4.6f,.05f,plum,Surface.Plain)).Segments=6;
        M(s.Ovoid("Knot",knot,SZ,.2f,.2f,plum,Surface.Plain));
        var crescents=new Vector3[3];
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3;
            var edge=hung+new Vector3(hoop*MathF.Cos(a),hoop*MathF.Sin(a),0);
            var across=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            M(s.Limb($"Strut {i}",edge,knot,.03f,plum,Surface.Plain)).Segments=6;
            M(s.Limb($"Thread {i}",edge,edge-SZ*.4f,.025f,silver,Surface.Plain)).Segments=6;
            var heart=edge-SZ*.75f;
            crescents[i]=heart;
            // A crescent of five beads on an arc, thickest in the middle.
            for(int j=-2;j<=2;j++){
                float bend=Mathf.DegToRad(50*j);
                var bead=M(s.Ovoid($"Crescent {i}/{j}",heart+across*(.3f*MathF.Cos(bend))+SZ*(.3f*MathF.Sin(bend)),
                    -across*MathF.Sin(bend)+SZ*MathF.Cos(bend),.26f-.07f*Math.Abs(j),.34f,silver,Surface.Ivory));
                bead.Lavish=Math.Abs(j)==2&&i>0;
            }
        }
        for(int i=0;i<6;i++){
            float a=(i+.5f)*MathF.Tau/6;
            var root=hung+new Vector3(hoop*MathF.Cos(a),hoop*MathF.Sin(a),0);
            var feather=M(K9Card(s,$"Feather {i}",root,.24f,1+.2f*(i%2),i%2==0?cream:plum.Lerp(cream,.4f),Surface.Plank,
                new(180,0,Mathf.RadToDeg(a)+90)));
            feather.FadeIn=.15f;feather.Lavish=i%3==2;
        }
        for(int i=0;i<3;i++){
            float land=pulse-.3f+.15f*i,start=land-.4f;
            Brief(M(s.Light($"Chime {i}",crescents[i],1.3f,light,Surface.Starburst,.95f)),start-.02f,.22f,.3f);
            var peal=s.Add($"Peal {i}",Shape.Torus,hung-SZ*.3f,2*hoop,2*hoop,i==1?light:main,Surface.Plain,default,.55f);
            peal.Thickness=.03f;peal.Segments=28;
            Brief(peal,start,.42f);peal.Travel=SZ*(.5f-high);peal.GrowTo=1.5f;peal.FadeOut=.2f;
            Brief(s.Floor($"Wash {i}",new(0,0,.08f+.01f*i),3.2f*hoop+1.5f,i==1?light:main,Surface.Wave,.8f),land,.45f,.3f).Lavish=i==0;
        }
        s.Lasts(away+.4f);
        foreach(int m in c.Marks){
            var lift=c.Stage(hit,Places[m]);
            Brief(lift.Floor("Ring",new(0,0,.08f),2.4f,main,Surface.Wave,.85f),0,.5f,.2f);
            Brief(lift.Light("Lifted",new(0,0,1.1f),2.2f,light,Surface.Starburst,.8f),0,.36f,.4f);
            Brief(lift.Streak("Quickened",new(0,0,.3f),new(0,0,2.1f),.6f,silver,.8f),.02f,.42f,.5f);
            for(int i=0;i<3;i++){
                var mote=lift.Light($"Mote {i}",new(.45f*MathF.Cos(i*2.1f),.45f*MathF.Sin(i*2.1f),.3f),.4f,i==1?plum.Lerp(Colors.White,.4f):silver,Surface.Spark,.9f);
                Brief(mote,.05f*i,.6f);mote.Travel=SZ*1.7f;mote.Lavish=i>0;
            }
            lift.Lasts(.8f);
        }
        return born+spin;
    }

    // ── Moon Bath · obsidian birdbath ────────────────────────────────────────
    // Dark only. A basin of black glass on a twisted stand rises from a dark pool
    // beside the party, its water lit fel green. One wine-dark feather falls into
    // it, rings spread across every ally and their grime lifts off as motes that
    // sink into the bowl.
    float F85MoonBath(Casting c)
    {
        c.Tone=null;
        Color glass=Rgb(.08f,.07f,.11f),sheen=Rgb(.2f,.16f,.3f),wine=Rgb(.5f,.08f,.2f),fel=Rgb(.45f,1,.35f),soot=Rgb(.14f,.1f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),fall=hit-.6f-born,splash=hit-.26f-born,wash=hit-born,sink=wash+.65f;
        c.Beats(formed:born+.42f,act:born+fall,settle:hit+.1f,end:hit+1.4f);
        var seat=K9Open(c.Centre+new Vector3(0,0,-2.3f),1.2f,new Vector3(0,0,-1));
        var s=c.Stage(born,seat);
        Ground(s,Vector3.Zero,2.8f,wine,fel,true,sink+.6f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.6f,.05f,.36f,sink,.32f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Add("Foot",Shape.Cylinder,new(0,0,.1f),1,.2f,glass,Surface.Runestone)).Segments=20;
        for(int i=0;i<6;i++){
            var twist=R(s.Add($"Twist {i}",Shape.BevelBlock,new(0,0,.31f+.2f*i),.36f-.02f*i,.22f,i%2==0?glass:sheen,Surface.Runestone,new(0,0,24*i)));
            twist.StartAt=.02f*i;
        }
        var basin=R(s.Add("Basin",Shape.Cone,new(0,0,1.7f),2,.6f,glass,Surface.Runestone,new(180,0,0)));
        basin.Segments=24;
        var lip=R(s.Add("Lip",Shape.Torus,new(0,0,2),2,2,sheen,Surface.Runestone));
        lip.Thickness=.06f;lip.Segments=28;
        var water=R(s.Add("Water",Shape.Disc,new(0,0,1.98f),2.8f,2.8f,fel,Surface.Stud,new(90,0,0),.85f));
        water.StartAt=.35f;water.FadeIn=.2f;
        var lit=R(s.Light("Fel light",new(0,0,2.15f),2.4f,fel,Surface.Corona,.6f));
        lit.StartAt=.35f;lit.FadeIn=.3f;
        // The feather sways down into the water.
        var feather=K9Card(s,"Feather",new(0,0,2.05f),.3f,.9f,wine,Surface.Plank,new(-70,0,30));
        feather.Path.AddRange([new(.3f,0,5),new(-.3f,0,4),new(.25f,0,3.1f),new(0,0,2.05f)]);
        feather.PathAt.AddRange([0,.11f,.23f,splash-fall]);
        feather.StartAt=fall;feather.Duration=splash-fall+.1f;feather.EndAtDuration=true;feather.FadeOut=.1f;
        Brief(s.Floor("Splash",new(0,0,2.01f),2.2f,fel,Surface.Wave,.9f),splash,.35f,.15f);
        Brief(s.Light("Drop",new(0,0,2.1f),2.2f,fel.Lerp(Colors.White,.3f),Surface.Starburst,.9f),splash-.02f,.24f,.3f);
        float reach=c.Marks.Max(m=>new Vector2(Places[m].X-seat.X,Places[m].Z-seat.Z).Length())+1.4f;
        Brief(s.Floor("Wash",new(0,0,.1f),2*reach,fel,Surface.Wave,.8f),splash+.04f,wash-splash+.1f,.1f);
        Brief(s.Floor("Second wash",new(0,0,.11f),2*reach,wine,Surface.Wave,.7f),splash+.16f,wash-splash+.1f,.1f).Lavish=true;
        foreach(int m in c.Marks){
            var chest=F84Local(seat,0,Places[m])+SZ*1.1f;
            for(int i=0;i<3;i++){
                var grime=s.Ovoid($"Grime {m}/{i}",default,SZ,.22f-.04f*i,.22f-.04f*i,soot,Surface.Runestone);
                Arc(grime,chest+new Vector3(.15f*(i-1),.1f*i,.1f*i),new Vector3(.2f*(i-1),0,2),1.2f+.3f*i,10);
                Brief(grime,wash+.05f*i,.5f);grime.Lavish=i==2;
            }
            var wisp=s.Light($"Wisp {m}",default,.7f,fel,Surface.Spark,.9f);
            Arc(wisp,chest,new Vector3(0,0,2),1.2f,10);Brief(wisp,wash,.5f);
            var clean=c.Stage(hit,Places[m]);
            Brief(clean.Floor("Ring",new(0,0,.08f),2.6f,fel,Surface.Wave,.85f),0,.55f,.2f);
            Brief(clean.Light("Cleansed",new(0,0,1.1f),2.2f,fel.Lerp(Colors.White,.4f),Surface.Starburst,.8f),0,.36f,.4f);
            var shed=clean.Light("Shed",new(0,0,.9f),1.8f,wine,Surface.Smoke,.4f);
            Brief(shed,.04f,.6f,.5f);shed.Travel=SZ*.8f;shed.Lavish=true;
            clean.Lasts(.8f);
        }
        s.Lasts(sink+.6f);
        return born+fall;
    }

    // ── Silent Wings · pinion screens ────────────────────────────────────────
    // Two tall folding screens of overlapping giant feathers rise either side of
    // the party and swing shut behind it on their hinges. Warm light rises under
    // each ally inside, and the screens stand as a ward before they fold away.
    float F85SilentWings(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color cream=Rgb(.6f,.57f,.47f),dun=Rgb(.48f,.44f,.4f),bark=Rgb(.36f,.24f,.14f),moon=Rgb(.5f,.68f,.95f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),shut=hit-.44f-born,ward=hit-born,fold=ward+.6f,sink=fold+.3f;
        c.Beats(formed:born+.62f,act:born+shut,settle:hit+.1f,end:hit+1.6f);
        float wide=Math.Clamp(c.Spread*.78f,1.9f,2.9f),tall=c.Who.Enemy?2.3f:2.6f;
        var s=c.Stage(born,c.Centre);
        for(int side=-1;side<=1;side+=2){
            var post=new Vector3(side*wide,-.3f*wide,0);
            var elbow=new Vector3(side*wide*.72f,wide*.78f,0);
            var meet=new Vector3(side*.06f,wide*1.08f,0);
            Ground(s,post,1.5f,main,light,false,sink+.6f);
            var rise=K9Rise(s,$"Rise {side}",post,3.2f,.04f,.42f,sink,.34f);
            // The first leaf turns on the post, the second on the first. They stand folded and swing shut.
            var near=On(s.Hub($"Near leaf {side}",post),rise);
            near.Hinge=SZ;near.Turn.AddRange([(0,-side*38),(shut,-side*38),(shut+.34f,0),(fold,0),(fold+.26f,-side*38)]);
            var outer=On(s.Hub($"Far leaf {side}",elbow),near);
            outer.Hinge=SZ;outer.Turn.AddRange([(0,side*122),(shut+.08f,side*122),(shut+.42f,0),(fold,0),(fold+.24f,side*122)]);
            var stile=On(s.Limb($"Post {side}",post,post+SZ*(tall+.2f),.14f,bark,Surface.Bark),rise);
            stile.Segments=8;
            void Leaf(Piece hinge,Vector3 a,Vector3 b,string tag){
                var run=b-a;
                float turn=Mathf.RadToDeg(MathF.Atan2(run.Y,run.X)),span=run.Length();
                On(s.Limb($"Top rail {tag}",a+SZ*tall,b+SZ*tall,.09f,bark,Surface.Bark),hinge).Segments=6;
                var sill=On(s.Limb($"Sill {tag}",a+SZ*.12f,b+SZ*.12f,.08f,bark,Surface.Bark),hinge);
                sill.Segments=6;sill.Lavish=true;
                On(s.Limb($"Stile {tag}",b,b+SZ*(tall+.15f),.11f,bark,Surface.Bark),hinge).Segments=6;
                for(int k=0;k<4;k++){
                    var pinion=On(K9Card(s,$"Pinion {tag}/{k}",a.Lerp(b,(k+.5f)/4)+SZ*.1f,span*.38f,tall-.05f+.12f*(k%2),k%2==0?cream:dun,Surface.Plank,
                        new((k%2*2-1)*3,0,turn)),hinge);
                    pinion.FadeIn=.12f;
                }
            }
            Leaf(near,post,elbow,$"{side}a");
            Leaf(outer,elbow,meet,$"{side}b");
            var lamp=On(s.Light($"Moonstone {side}",elbow+SZ*(tall+.3f),1.1f,moon,Surface.Spark,.9f),near);
            lamp.StartAt=shut+.3f;lamp.FadeIn=.15f;
        }
        Brief(s.Light("Seal",new(0,wide*1.08f,tall*.6f),3.6f,light,Surface.Starburst,.95f),ward-.03f,.3f,.3f);
        Brief(s.Floor("Ward ring",new(0,.25f*wide,.1f),2*wide+2.2f,moon,Surface.Wave,.85f),ward,.6f,.3f);
        var hush=s.Floor("Hush",new(0,.25f*wide,.07f),2*wide+1.4f,moon,Surface.Corona,.5f);
        Brief(hush,ward,fold-ward+.25f,.6f);hush.SpinDegreesPerSecond=20;
        s.Lasts(sink+.6f);
        foreach(int m in c.Marks){
            var rest=c.Stage(hit,Places[m]);
            Brief(rest.Floor("Warm floor",new(0,0,.07f),2.6f,moon*.7f,Surface.Stud,.5f),0,.9f,.4f);
            Brief(rest.Floor("Ring",new(0,0,.09f),2.8f,main,Surface.Wave,.85f),.02f,.55f,.2f).Lavish=true;
            Brief(rest.Streak("Rising light",new(0,0,.2f),new(0,0,2.3f),.9f,light,.7f),0,.6f,.5f);
            var shell=rest.Add("Ward",Shape.Sphere,new(0,0,1.1f),2.4f,2.6f,moon,Surface.Plasma,default,.2f);
            shell.Segments=24;Brief(shell,.04f,.8f,.5f);shell.UvScroll=new(.1f,.2f);
            Brief(rest.Light("Sheltered",new(0,0,1.2f),2.3f,light,Surface.Starburst,.75f),0,.4f,.4f);
            rest.Lasts(1);
        }
        return born+shut;
    }

    // ── Icicle Bite · icicle fang ────────────────────────────────────────────
    // A length of upper jaw comes down beside the saber with one long icicle
    // fang. It stabs once and the fang snaps off in the target. The stump melts.
    float F86IcicleBite(Casting c,bool study=false)
    {
        if(study)c.Beats(.39f,.61f,.88f,1.49f);
        Color main=c.Main,light=c.Light;
        // The jaw is a dusk blue: dark pine was lost against the grass.
        Color ice=Rgb(.5f,.72f,.95f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.3f),stab=hit-born;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            float tall=F84Tall(m);
            var s=c.Stage(born,Places[m],Heading(dir));
            s.Floor("Rime shade",new(0,0,.05f),2.2f,Rgb(.02f,.04f,.06f),Surface.Veil,.6f).Blend=Blend.Alpha;
            // The fang points forward and a little down. Its point ends in the target and its root is in the jaw.
            // A basic is enlarged about the target's feet, so the jaw is kept low and on the saber's side: over
            // the target's head it stood behind the name plate and past the top edge, and the frame fit shrank it.
            var thrust=study?new Vector3(.992f,0,-.12f):new Vector3(.94f,0,-.342f);
            float length=study?1.23f:1.5f;
            var bite=new Vector3(-.15f,0,study?.86f:tall*.42f);
            var seat=bite-thrust*length;
            var raised=study?seat-thrust*.15f:seat-thrust*.5f+SZ*.2f;
            var jaw=s.Hub("Jaw",seat);
            if(study){
                s.Scale=Vector3.One/BasicScale;
                s.Tone=null;
                Brief(s.Light("Frost on muzzle",raised,1.79f,ice,Surface.Smoke,.86f),0,.39f,.4f);
                jaw.StartAt=.057f;
            }
            float arrival=stab-jaw.StartAt;
            jaw.Path.AddRange([raised,raised,seat,seat-thrust*.2f+SZ*.15f,raised+SZ*.15f]);
            jaw.PathAt.AddRange([0,arrival-.08f,arrival,arrival+.14f,arrival+.4f]);
            jaw.GrowFrom=.3f;jaw.Duration=.12f;
            Piece J(Piece p)=>On(p,jaw);
            // The jaw itself is not drawn: on film a loose gum read as a rock hanging beside the target. The saber
            // is already there with its own head, so the cast shows only the icicle fang it bites with.
            for(int side=-1;side<=1;side+=2){
                var root=seat+new Vector3(.2f,side*.26f,-.05f);
                var tooth=J(s.Limb($"Tooth {side}",root,root+thrust*.5f,.2f,ice,Surface.Plasma,kind:Shape.Cone));
                tooth.Segments=6;
            }
            var fang=J(s.Add("Fang",Shape.FacetedBlade,seat+thrust*(length*.5f),.6f,length,ice,Surface.Plasma,Aim(thrust)));
            Brief(fang,0,stab+.03f);fang.FadeOut=0;
            var chill=J(s.Add("Fang chill",Shape.FacetedBlade,seat+thrust*(length*.5f),.56f,length+.06f,main,Surface.Plasma,Aim(thrust),.35f));
            Brief(chill,0,stab+.03f);
            // What is left: a stump on the jaw that melts and the broken length in the target.
            var stump=J(s.Add("Stump",Shape.FacetedBlade,seat+thrust*.2f,.46f,.4f,ice,Surface.Plasma,Aim(thrust)));
            stump.StartAt=stab+.03f;stump.Sizes.AddRange([(0,1),(.12f,1),(.36f,.2f)]);
            var broken=s.Add("Snapped fang",Shape.FacetedBlade,bite-thrust*.5f,.4f,1.1f,ice,Surface.Plasma,Aim(thrust+new Vector3(0,0,-.3f)));
            Brief(broken,stab+.03f,.45f);broken.FadeOut=.15f;broken.Sizes.AddRange([(0,1),(.2f,1),(.45f,.3f)]);
            if(study){
                broken.Sizes.Clear();
                broken.EndAtDuration=true;broken.Duration=.127f;broken.FadeOut=0;
                Slivers(s,bite-thrust*.44f,thrust,.97f,8,ice,stab+.14f,.127f);
                for(int i=0;i<3;i++)
                    Brief(s.Streak("Kick",seat+SY*(i-1)*.32f,seat-SX*2+SY*(i-1)*.48f,.35f,light,.89f),stab+.08f+i*.04f,.31f).Travel=-SX*.93f;
            }
            Brief(s.Light("Snap",bite,2.1f,light,Surface.Starburst,.95f),stab-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.09f),2.6f,main,Surface.Wave,.85f),stab,.4f,.2f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.5f;
                var chip=s.Add($"Chip {i}",Shape.FacetedBlade,default,.16f,.42f,ice,Surface.Plasma,new(i*50,30,i*80));
                Arc(chip,bite,bite+new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),-bite.Z+.1f),.5f,8);
                Brief(chip,stab+.02f*i,.4f);chip.SwingDegrees=300;chip.Lavish=i>0;
            }
            var drip=s.Light("Meltwater",seat+thrust*.3f,.5f,ice,Surface.Spark,.9f);
            Brief(drip,stab+.2f,.32f);drip.Travel=-SZ*.7f;drip.Lavish=true;
            s.Lasts(stab+.55f);
        }
        return hit;
    }

    // ── Drift Pounce · snowdrift ─────────────────────────────────────────────
    // A snowdrift heaps up in the saber's path. It bursts through in its leap,
    // the drift breaks into blocks and the heaviest lands on the target and
    // buries it to the knees.
    float F86DriftPounce(Casting c,bool study=false)
    {
        if(study){c.Beats(.46f,.72f,1.08f,1.86f);GiantLens(c,false);}
        Color main=c.Main,light=c.Light;
        Color snow=Rgb(.5f,.58f,.7f),shade=Rgb(.38f,.46f,.6f),pine=Rgb(.14f,.36f,.22f),rust=Rgb(.72f,.4f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),burst=hit-.26f-born,land=hit-born;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m]-dir*2.2f,Heading(dir));
            if(study){
                s.Tone=null;
                snow=new Color("e7f9ff");shade=new Color("92bfdf");
                Brief(s.Light("Drifting powder",SZ*.56f,3.1f,snow,Surface.Smoke,.89f),0,.67f,.4f);
            }
            var prey=new Vector3(2.2f,0,0);
            s.Floor("Drift shade",new(0,0,.04f),3.4f,Rgb(.02f,.04f,.07f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var frost=s.Floor("Hoarfrost",new(0,0,.06f),3.2f,snow*.7f,Surface.Stud,.4f);
            frost.FadeIn=.2f;frost.GrowFrom=.3f;frost.Duration=.3f;
            Brief(s.Floor("Heave",new(0,0,.08f),3.4f,light,Surface.Wave,.7f),0,.5f,.2f);
            (Vector3 At,float Wide,float High)[] heap=[(new Vector3(0,0,.45f),1.7f,1),(new Vector3(-.5f,.4f,.3f),1.1f,.7f),
                (new Vector3(.45f,-.45f,.32f),1.2f,.75f),(new Vector3(-.3f,-.55f,.25f),.9f,.55f),(new Vector3(.5f,.5f,.25f),.9f,.55f)];
            for(int i=0;i<heap.Length;i++){
                var mound=s.Ovoid($"Mound {i}",heap[i].At,SZ,heap[i].Wide,heap[i].High,i%2==0?snow:shade,Surface.Ivory);
                mound.StartAt=.05f*i;mound.Duration=burst-.05f*i;mound.EndAtDuration=true;mound.FadeOut=0;
                mound.Sizes.AddRange([(0,.1f),(.25f,1)]);
                if(study){
                    mound.Sizes.Clear();
                    mound.Path.AddRange([heap[i].At-SZ*1.1f,heap[i].At]);
                    mound.PathAt.AddRange([0,.3f]);
                }
            }
            // A pine sprig stands in the drift and dead grass shows round its foot.
            for(int j=0;j<2;j++){
                var sprig=s.Limb($"Sprig {j}",new Vector3(-.15f,.1f,.85f+.3f*j),new Vector3(-.15f,.1f,1.45f+.3f*j),.5f-.16f*j,pine,Surface.Bark,kind:Shape.Cone);
                sprig.Segments=7;sprig.StartAt=.2f;sprig.Duration=burst-.2f;sprig.EndAtDuration=true;sprig.FadeOut=0;sprig.GrowFrom=.3f;
            }
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.3f;
                var foot=new Vector3(1.05f*MathF.Cos(a),1.05f*MathF.Sin(a),0);
                var blade=s.Limb($"Dead grass {i}",foot,foot+new Vector3(.12f*MathF.Cos(a),.12f*MathF.Sin(a),.42f),.09f,rust,Surface.Bark,kind:Shape.Cone);
                blade.Segments=6;blade.StartAt=.04f*i;blade.GrowFrom=.2f;blade.Duration=.2f;blade.Lavish=i%2==1;
            }
            // The burst: powder, tumbling blocks and the one that matters.
            var powder=s.Light("Powder",new(0,0,.8f),3.4f,Rgb(.75f,.82f,.95f),Surface.Smoke,.6f);
            Brief(powder,burst,.55f,.5f);powder.Travel=SZ*.6f;
            Brief(s.Light("Break",new(0,0,.8f),2.6f,light,Surface.Starburst,.8f),burst-.02f,.22f,.3f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.2f,reach=1.3f+.3f*(i%3);
                var block=s.Add($"Block {i}",Shape.BevelBlock,default,.34f+.06f*(i%3),.3f,i%2==0?snow:shade,Surface.Ivory,new(i*40,20,i*70));
                Arc(block,new Vector3(0,0,.5f),new Vector3(reach*MathF.Cos(a),reach*MathF.Sin(a),.15f),1,8);
                Brief(block,burst+.01f*i,.5f);block.SwingDegrees=240;block.Lavish=i>3;
            }
            var flung=s.Limb("Flung sprig",default,new Vector3(0,0,.5f),.3f,pine,Surface.Bark,kind:Shape.Cone);
            Arc(flung,new Vector3(-.15f,.1f,1.1f),new Vector3(-1.2f,1.1f,.1f),1.3f,8);
            Brief(flung,burst,.55f);flung.SwingDegrees=400;flung.Lavish=true;
            var slab=s.Add("Slab",Shape.BevelBlock,default,.95f,.7f,snow,Surface.Ivory,new(0,20,30));
            Arc(slab,new Vector3(.2f,0,.7f),prey+SZ*.45f,1.5f,10);
            slab.StartAt=burst;slab.Duration=land-burst;slab.SwingDegrees=200;
            slab.Sizes.AddRange([(0,1),(land-burst+.35f,1),(land-burst+.7f,.3f)]);
            if(study){
                slab.Sizes.Clear();slab.EndAtDuration=true;slab.FadeOut=0;
                var blowing=Brief(s.Light("Breaking lip",SZ*.64f,2.74f,snow,Surface.Smoke,.9f),burst,.44f,.44f);
                Arc(blowing,SZ*.64f,prey+SZ*.37f,1.49f,9);
                Slivers(s,prey+SZ*.39f,SX,1.44f,10,snow,land-.015f,.195f);
            }
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.6f;
                var bank=s.Ovoid($"Bank {i}",prey+new Vector3(.4f*MathF.Cos(a),.4f*MathF.Sin(a),.25f),SZ,.9f,.6f,i==1?shade:snow,Surface.Ivory);
                bank.StartAt=land;bank.Sizes.AddRange([(0,.3f),(.08f,1),(.4f,1),(.7f,.3f)]);bank.Lavish=i==2;
                if(study){
                    bank.Sizes.Clear();
                    bank.Path.AddRange([bank.Origin-SZ*.6f,bank.Origin,bank.Origin,bank.Origin-SZ*.71f]);
                    bank.PathAt.AddRange([0,.08f,.34f,.63f]);
                }
            }
            Brief(s.Light("Thump",prey+SZ*.8f,2.6f,light,Surface.Starburst,.95f),land-.02f,.26f,.3f);
            Brief(s.Floor("Ring",prey+SZ*.09f,3.2f,main,Surface.Wave,.85f),land,.45f,.2f);
            var spray=s.Light("Spray",prey+SZ*.5f,2.4f,Rgb(.75f,.82f,.95f),Surface.Smoke,.5f);
            Brief(spray,land,.6f,.5f);spray.Travel=SZ*.7f;spray.Lavish=true;
            s.Lasts(land+.8f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up*.8f,0,.4f,4);
        }
        return hit;
    }

    // ── Ice Fangs · crossing ice sabres ──────────────────────────────────────
    // Two sabre teeth of blue ice, taller than the target, thrust up from the
    // snow either side of it and cross through it, the left and then the right.
    // Rime creeps from both wounds as the teeth sink back.
    float F86IceFangs(Casting c,bool study=false)
    {
        if(study)c.Beats(.45f,.79f,1.31f,2.02f);
        Color main=c.Main,light=c.Light;
        Color glacier=Rgb(.4f,.62f,.9f),violet=Rgb(.36f,.28f,.6f),venom=Rgb(.4f,.9f,.3f),snow=Rgb(.5f,.58f,.7f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.5f),first=hit-born,second=first+.22f,sink=second+.42f;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            float tall=F84Tall(m);
            var s=c.Stage(born,Places[m],Heading(dir));
            s.Floor("Snow shade",new(0,0,.04f),3.8f,Rgb(.02f,.04f,.07f),Surface.Veil,.6f).Blend=Blend.Alpha;
            s.Floor("Snowfield",new(0,0,.06f),3.6f,snow*.7f,Surface.Stud,.4f).FadeIn=.15f;
            if(study){
                s.Tone=null;
                glacier=new Color("9fffff");
                s.Rotation=new(0,Heading(Camera.Position-Places[m]),0);
                s.Scale=Vector3.One*1.19f;
            }
            for(int n=0;n<2;n++){
                int side=n==0?1:-1;
                float at=n==0?first:second;
                var foot=new Vector3(-.1f*side,side*1.05f,0);
                // The tooth curves in over the target and ends past its far shoulder.
                Vector3[] curve=[foot-SZ*.3f,new(-.08f*side,side*.8f,tall*.35f),new(0,side*.3f,tall*.72f),new(.05f,-side*.2f,tall*.98f),new(.05f,-side*.6f,tall+.45f)];
                var tooth=s.Hub($"Tooth {n}",foot);
                if(study){
                    for(int j=0;j<curve.Length;j++)curve[j].Y*=1.41f;
                    foot=curve[0] with {Z=0};
                    tooth.Origin=foot;
                    Brief(s.Floor("Opened snow",foot+SZ*.1f,2.25f,light,Surface.Fracture,.95f),at-.31f,1.25f,.15f);
                    for(int j=0;j<4;j++){
                        var ridge=T(s.Streak("Blue edge",curve[j]+SX*.27f,curve[j+1]+SX*.27f,.48f,glacier,.99f));
                        ridge.Natural=true;
                    }
                }
                tooth.Path.AddRange([foot-SZ*(tall+1.6f),foot-SZ*(tall+1.6f),foot,foot,foot-SZ*(tall+1.8f)]);
                tooth.PathAt.AddRange([0,at-(study?.17f:.09f),at,sink,sink+.25f]);
                Piece T(Piece p)=>On(p,tooth);
                for(int j=1;j<curve.Length;j++){
                    var length=T(s.Limb($"Sabre {n}/{j}",curve[j-1],curve[j],.52f-.09f*j,glacier,Surface.Plasma,kind:j==curve.Length-1?Shape.Cone:Shape.Cylinder));
                    length.Segments=8;
                    if(j<curve.Length-1)T(s.Ovoid($"Shadow {n}/{j}",curve[j],SZ,.5f-.09f*j,.5f-.09f*j,violet,Surface.Plasma)).Lavish=j==2;
                }
                T(s.Streak($"Edge {n}",curve[1],curve[4],.4f,light,.7f));
                // The floor gives where it comes up, and the wound it leaves frosts over green.
                for(int k=0;k<2;k++){
                    var heap=s.Ovoid($"Snow heap {n}/{k}",foot+new Vector3(.3f*(k*2-1),.1f*side,.14f),SZ,.8f,.4f,snow,Surface.Ivory);
                    heap.StartAt=at-.06f;heap.Sizes.AddRange([(0,.2f),(.08f,1)]);heap.Lavish=k==1;
                    if(study){
                        heap.Path.AddRange([heap.Origin,heap.Origin,heap.Origin-SZ*.58f]);
                        heap.PathAt.AddRange([0,sink-at+.06f,sink-at+.35f]);
                    }
                }
                Brief(s.Floor($"Heave {n}",foot+SZ*.09f,2.2f,main,Surface.Wave,.85f),at-.04f,.4f,.2f);
                var wound=new Vector3(0,side*.1f,tall*.62f);
                Brief(s.Light($"Wound {n}",wound,2.3f,light,Surface.Starburst,.95f),at-.02f,.22f,.3f);
                Brief(s.Streak($"Gash {n}",wound+new Vector3(-.1f,side*.5f,-.35f),wound+new Vector3(.1f,-side*.5f,.35f),.5f,study&&n==0?glacier:venom,.9f),at,.55f,.5f);
                var rime=s.Floor($"Rime {n}",new(0,side*.2f,.08f+.01f*n),3,light.Lerp(Colors.White,.3f),Surface.Fracture,.8f);
                rime.StartAt=at+.05f;rime.FadeIn=.1f;rime.GrowFrom=.2f;rime.Duration=.5f;
                var taint=s.Light($"Taint {n}",wound,1.6f,venom,Surface.Smoke,.45f);
                Brief(taint,at+.05f,.6f,.5f);taint.Travel=SZ*.6f;taint.Lavish=true;
                if(study)taint.StartAt=second+.05f;
                for(int i=0;i<3;i++){
                    float a=i*2.1f+n;
                    var chip=s.Add($"Shard {n}/{i}",Shape.FacetedBlade,default,.12f,.36f,glacier,Surface.Plasma,new(i*50,30,i*80));
                    Arc(chip,foot+SZ*.3f,foot+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.7f,8);
                    Brief(chip,at+.01f*i,.42f);chip.SwingDegrees=300;chip.Lavish=i>0;
                }
            }
            s.Lasts(sink+.4f);
        }
        Quake(c,hit+.22f,.06f,.2f);
        return hit;
    }

    // ── Snow Blind · snow ledge ──────────────────────────────────────────────
    // A rock ledge rises beyond the target with a heavy lip of snow hanging over
    // it. The lip breaks off and dumps on the target, knocking its plates away,
    // and two strikes come out of the white from the ledge.
    float F86SnowBlind(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color snow=Rgb(.56f,.6f,.7f),drift=Rgb(.44f,.5f,.62f),rock=Rgb(.4f,.37f,.48f),dark=Rgb(.27f,.25f,.34f),amber=Rgb(.98f,.66f,.2f),steel=Rgb(.5f,.56f,.66f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.05f),crack=hit-.32f-born,dump=hit-.12f-born,first=hit-born,second=first+.2f,sink=second+.5f;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            var seat=K9Open(Places[m]+dir*1.6f,.8f,dir);
            var toward=Places[m]-seat;
            float gap=Math.Max(1.1f,toward.Length());
            var s=c.Stage(born,seat,Heading(toward));
            var prey=new Vector3(gap,0,0);
            Ground(s,Vector3.Zero,3,main,light,false,sink+.7f);
            s.Floor("Prey shade",prey+SZ*.04f,2.6f,Rgb(.02f,.04f,.07f),Surface.Veil,.55f).Blend=Blend.Alpha;
            var rise=K9Rise(s,"Rise",Vector3.Zero,3.4f,.05f,.4f,sink,.34f);
            Piece R(Piece p)=>On(p,rise);
            // Four courses of rock, each stepping out over the one below.
            for(int i=0;i<4;i++){
                var course=R(s.Add($"Course {i}",Shape.BevelBlock,new(-.35f+.26f*i,0,.36f+.66f*i),1.8f-.1f*i,.72f,i%2==0?rock:dark,Surface.Runestone,new(0,0,90+6*(i%2*2-1))));
                course.StartAt=.02f*i;
            }
            for(int side=-1;side<=1;side+=2){
                var crag=R(s.Limb($"Crag {side}",new Vector3(-.5f,side*.95f,0),new Vector3(-.4f,side*1.05f,1.5f),.8f,dark,Surface.Runestone,kind:Shape.Cone));
                crag.Segments=6;crag.Lavish=side>0;
            }
            R(s.Ovoid("Snow cap",new(.3f,0,2.74f),SZ,1.8f,.5f,snow,Surface.Ivory));
            R(s.Ovoid("Back drift",new(-.35f,0,2.5f),SZ,1.3f,.5f,drift,Surface.Ivory)).Lavish=true;
            // The lip hangs on a hinge at the edge, sags, and lets go.
            var edge=new Vector3(.75f,0,2.72f);
            var lip=R(s.Hub("Lip",edge));
            lip.Hinge=SY;lip.Turn.AddRange([(0,0),(crack-.25f,0),(crack,15)]);
            var mass=On(s.Ovoid("Snow lip",edge+new Vector3(.45f,0,-.12f),SX,1,1.3f,snow,Surface.Ivory),lip);
            Brief(mass,0,crack);mass.FadeOut=0;
            for(int i=0;i<3;i++){
                var root=edge+new Vector3(.4f+.2f*i,.3f*(i-1),-.4f);
                var icicle=On(s.Limb($"Icicle {i}",root,root-SZ*(.4f+.1f*(i%2)),.12f,drift,Surface.Plasma,kind:Shape.Cone),lip);
                icicle.Segments=6;Brief(icicle,0,crack);icicle.FadeOut=0;icicle.Lavish=i==1;
            }
            Brief(s.Streak("Crack",edge+new Vector3(0,-.7f,.05f),edge+new Vector3(0,.7f,.05f),.3f,light,.9f),crack-.1f,.14f,.5f);
            var fall=s.Ovoid("Avalanche",default,SX,1.1f,1.3f,snow,Surface.Ivory);
            fall.Path.AddRange([edge+new Vector3(.45f,0,-.2f),edge.Lerp(prey,.6f)+SZ*.3f,prey+SZ*1]);
            Brief(fall,crack,dump-crack+.02f);fall.FadeOut=0;
            // The white: powder over the target, clods, and its plates knocked away.
            var white=s.Light("Whiteout",prey+SZ*1,4.2f,Rgb(.78f,.84f,.96f),Surface.Smoke,.7f);
            Brief(white,dump-.02f,.75f,.4f);white.Travel=SZ*.4f;
            Brief(s.Light("Dump",prey+SZ*.9f,3,light,Surface.Starburst,.85f),dump-.02f,.26f,.3f);
            Brief(s.Floor("Dump ring",prey+SZ*.09f,3.6f,main,Surface.Wave,.85f),dump,.45f,.2f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.3f,reach=1+.3f*(i%3);
                var clod=s.Add($"Clod {i}",Shape.BevelBlock,default,.3f+.06f*(i%3),.26f,i%2==0?snow:drift,Surface.Ivory,new(i*40,20,i*70));
                Arc(clod,prey+SZ*.9f,prey+new Vector3(reach*MathF.Cos(a),reach*MathF.Sin(a),.12f),.8f,8);
                Brief(clod,dump+.01f*i,.5f);clod.SwingDegrees=240;clod.Lavish=i>2;
            }
            for(int side=-1;side<=1;side+=2){
                var plate=s.Add($"Plate {side}",Shape.BevelBlock,default,.5f,.34f,steel,Surface.Bronze,new(20,10,40*side));
                Arc(plate,prey+SZ*1.1f,prey+new Vector3(.5f,side*1.5f,.12f),1.3f,10);
                Brief(plate,dump,.55f);plate.SwingDegrees=side*520;
            }
            for(int i=0;i<2;i++){
                var bank=s.Ovoid($"Bank {i}",prey+new Vector3(.3f*(i*2-1),.25f*(1-i*2),.22f),SZ,1,.55f,i==0?snow:drift,Surface.Ivory);
                bank.StartAt=dump;bank.Sizes.AddRange([(0,.3f),(.08f,1),(.6f,1),(.9f,.3f)]);
            }
            // Two amber eyes open on the ledge and the strikes come from there.
            for(int side=-1;side<=1;side+=2){
                var eye=R(s.Light($"Eye {side}",new Vector3(.55f,side*.18f,3.05f),.5f,amber,Surface.Spark,1));
                eye.StartAt=dump-.05f;eye.FadeIn=.06f;
            }
            for(int n=0;n<2;n++){
                float at=n==0?first:second;
                for(int k=-1;k<=1;k++){
                    var claw=s.Streak($"Claw {n}/{k}",new Vector3(.9f,.3f*k,2.7f),prey+new Vector3(-.05f,.22f*k+.15f*(n*2-1),.6f),.45f,k==0?amber:light,.95f);
                    Brief(claw,at-.03f,.26f,.5f);claw.Lavish=k==1;
                }
                Brief(s.Light($"Blow {n}",prey+SZ*1.1f,2.6f,light,Surface.Starburst,.95f),at-.02f,.22f,.3f);
                Brief(s.Floor($"Ring {n}",prey+SZ*.1f,3.2f,main,Surface.Wave,.85f),at,.4f,.2f).Lavish=n==0;
            }
            s.Lasts(sink+.7f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up,0,.4f,5);
            Scatter(fx,c.Pal,Up*.4f,0,.8f,30,true);
        }
        Quake(c,born+.05f,.06f,.3f);Quake(c,hit-.12f,.08f,.25f);Quake(c,hit+.2f,.07f,.2f);
        return hit;
    }

    // ── Sabertooth · obsidian great-fang ─────────────────────────────────────
    // Dark only. A single tooth of dark volcanic glass hangs point-down at a slant
    // beside the target on a wine-red sinew, fel-green light running down its
    // edge. On the bite the sinew parts and the fang drops through the target and
    // stands buried in a split floor.
    float F86Sabertooth(Casting c)
    {
        c.Tone=null;
        // The glass is lifted to a dusk violet: true black lost its shape against the grass.
        Color glass=Rgb(.27f,.19f,.42f),facet=Rgb(.44f,.35f,.64f),wine=Rgb(.55f,.08f,.18f),fel=Rgb(.45f,1,.35f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),cut=hit-.1f-born,land=hit-born,gone=land+.75f;
        const float height=2.8f,lean=30;
        var dir=K9Dir(c);
        float yaw=Heading(dir);
        // The tooth keeps to the side the saber does not come from: screen right of an enemy, screen left of the party.
        float side=c.Who.Enemy?-1:1;
        foreach(int m in c.Marks){
            // This stage is square to the view: x is screen right and y is upstage. There is no room over an
            // enemy's head, so the tooth hangs at a slant beside the target, clear of its name plate, with its
            // point leaning in. It falls along its own length, through the target, and stands behind its feet.
            var s=c.Stage(born,Places[m]);
            var axis=new Vector3(side*.5f,0,.866f);
            var foot=new Vector3(side*.2f,.3f,0);
            // The hub is the middle of the tooth. Planted, its point is 0.55 under the floor.
            var planted=foot+axis*(height*.5f-.55f);
            var hung=new Vector3(side*.95f,-.4f,.75f)+axis*(height*.5f);
            var hungCrown=hung+axis*(height*.5f);
            // Riders are laid out upright about the hub. The hub's hinge leans them along the axis.
            var crown=planted+SZ*(height*.5f);
            var tip=planted-SZ*(height*.5f);
            var tooth=s.Hub("Tooth",planted);
            // Every solid part stays under the top edge, so the frame fit leaves the tooth at full size.
            tooth.Path.AddRange([hung+SZ*.2f,hung,hung,planted,planted,planted-axis*(height+.4f)]);
            tooth.PathAt.AddRange([0,.34f,cut,land,gone,gone+.3f]);
            tooth.GrowFrom=.35f;tooth.Duration=.3f;
            // It sways on the sinew until the sinew goes.
            tooth.Hinge=SY;
            tooth.Turn.AddRange([(0,side*(lean+5)),(cut*.35f,side*(lean-4)),(cut*.7f,side*(lean+3)),(cut,side*lean)]);
            Piece T(Piece p)=>On(p,tooth);
            T(s.Add("Fang",Shape.FacetedBlade,planted,1.15f,height,glass,Surface.Runestone,Aim(-SZ)));
            T(s.Add("Facet",Shape.FacetedBlade,planted+SZ*.05f,.75f,height*.92f,facet,Surface.Runestone,new(0,180,90)));
            T(s.Ovoid("Root",crown,SZ,.8f,.4f,wine,Surface.Plasma));
            for(int j=0;j<2;j++){
                var wrap=T(s.Add($"Binding {j}",Shape.Torus,crown-SZ*(.3f-.22f*j),1.25f-.2f*j,1.25f-.2f*j,wine*.7f,Surface.Plasma));
                wrap.Thickness=.3f;wrap.Segments=14;
            }
            T(s.Streak("Edge",crown-SX*(side*.5f),tip,.5f,fel,.85f));
            // A light runs down the edge again and again.
            var runner=T(s.Light("Edge light",crown-SX*(side*.45f),.8f,fel,Surface.Spark,.95f));
            runner.Animate=(p,t)=>{float f=t*2.4f%1;p.Node.Position+=new Vector3(side*.45f*f,0,-f*height);};
            T(s.Light("Point",tip,.9f,fel,Surface.Spark,.9f));
            // The sinew is a painted line, bright at the root, so it can run off the top of the view.
            var sinew=T(s.Streak("Sinew",crown+SZ*3.6f,crown+SZ*.1f,.3f,wine,.9f));
            sinew.Blend=Blend.Alpha;Brief(sinew,0,cut);sinew.FadeOut=0;
            Brief(s.Streak("Parted sinew",hungCrown+axis*.3f,hungCrown+axis*3.4f,.5f,wine,.8f),cut,.25f,.5f);
            Brief(s.Light("Part",hungCrown+axis*.2f,1.6f,wine.Lerp(Colors.White,.3f),Surface.Starburst,.85f),cut-.02f,.2f,.3f);
            Brief(s.Streak("Plunge",hungCrown,foot+SZ*.3f,.9f,fel,.7f),cut,.2f,.5f);
            Brief(s.Light("Bite",new(0,0,1),3.6f,fel.Lerp(Colors.White,.3f),Surface.Starburst,1),land-.02f,.3f,.3f);
            var seep=s.Floor("Fel seep",foot+SZ*.13f,2.4f,fel,Surface.Corona,.7f);
            Brief(seep,land,gone-land+.2f,.4f);seep.SpinDegreesPerSecond=-30;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var chip=s.Add($"Glass chip {i}",Shape.FacetedBlade,default,.2f,.5f,i%2==0?glass:facet,Surface.Runestone,new(i*50,30,i*80));
                Arc(chip,foot+SZ*.3f,foot+new Vector3(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.1f),.9f,8);
                Brief(chip,land+.01f*i,.5f);chip.SwingDegrees=320;chip.Lavish=i>1;
            }
            s.Lasts(gone+.35f);
            var ground=c.Stage(hit,Places[m],yaw,.6f);
            Fissures(ground,wine,fel);
            ground.Lasts(1.2f);
            var fx=Sparks(c,Places[m],hit);
            Flash(fx,c.Pal,Up,0,.5f,6);
            Scatter(fx,c.Pal,Up*.3f,0,.9f,36,true);
        }
        return hit;
    }

    // ── table ──
    static Sculptor[] Moves28Table()=>[
        new("kind:86:0","icicle fang",(v,c)=>v.F86IcicleBite(c),.06f,CastMode.Close),
        new("kind:86:1:Pounce","snowdrift",(v,c)=>v.F86DriftPounce(c),.12f,CastMode.Close),
        new("kind:86:1:Rip","crossing ice sabres",(v,c)=>v.F86IceFangs(c),.1f,CastMode.Close),
        new("kind:86:2:Ambush","snow ledge",(v,c)=>v.F86SnowBlind(c),.16f,CastMode.Close),
        new("kind:86:2:Execute","obsidian great-fang",(v,c)=>v.F86Sabertooth(c),.26f,CastMode.Close),
        new("kind:84:0","quill ruff",(v,c)=>v.F84RuffLash(c),.05f,CastMode.Close),
        new("shelf:kind:84:1:Gust","feather dust-devil",(v,c)=>v.F84FeatherFlurry(c),.08f),
        new("kind:84:1:Rip","two-toed foot",(v,c)=>v.F84TalonKick(c),.1f,CastMode.Close),
        new("kind:84:2:Ambush","stick nest",(v,c)=>v.F84SwiftDash(c),.15f,CastMode.Close),
        new("kind:84:2:Execute","giant flight feather",(v,c)=>v.F84BeakDive(c),.25f,CastMode.Close),
        new("shelf:kind:85:0","sickle feather",(v,c)=>v.F85CrescentQuill(c),.04f),
        new("kind:85:1:Mend","jade egg",(v,c)=>v.F85JadeEgg(c),0),
        new("kind:85:1:Pulse","feather mobile",(v,c)=>v.F85NightFlight(c),0),
        new("shelf:kind:85:1:Purify","obsidian birdbath",(v,c)=>v.F85MoonBath(c),0),
        new("kind:85:2:Haven","pinion screens",(v,c)=>v.F85SilentWings(c),0)];
}
