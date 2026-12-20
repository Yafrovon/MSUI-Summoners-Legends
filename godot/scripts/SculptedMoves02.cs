using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Family moves for the Murloc Tidecaller, the Forest Bear and the Mine Spider:
// each family's own basic, its second skills and its alternate signatures.
// A subject is written in its natural colours and the caster's element regrades
// it. A move that only one element owns is written in that element's colours
// and switches the regrade off.
public partial class Valley
{
    static Sculptor[] Moves02Table()=>[
        new("shelf:kind:6:0","pufferfish bubble",(v,c)=>v.F6BubbleBolt(c),.04f),
        new("shelf:kind:6:1:Mend","glass float",(v,c)=>v.F6Dewdrop(c),0),
        new("shelf:kind:6:1:Pulse","driftwood waterwheel",(v,c)=>v.F6TideRush(c),0),
        new("shelf:kind:6:1:Purify","salt crystals",(v,c)=>v.F6SaltWash(c),0),
        new("kind:6:2:Haven","anemone bed",(v,c)=>v.F6BubbleReef(c),0),
        new("kind:6:2:Revive","great flying fish",(v,c)=>v.F6LifeCurrent(c),0),
        new("kind:7:0","claw-torn bark",(v,c)=>v.F7BearSwipe(c),.06f,CastMode.Close),
        new("kind:7:1:Guard","bough shield",(v,c)=>v.F7BoughShield(c),0),
        new("kind:7:1:Bash","slate slab",(v,c)=>v.F7PawSlam(c),.13f,CastMode.Close),
        new("shelf:kind:7:1:Roar","hollow log",(v,c)=>v.F7DeepGrowl(c),0),
        new("kind:7:2:DrainLife","leaping salmon",(v,c)=>v.F7SavageMaul(c),.18f,CastMode.Close),
        new("kind:7:2:Bastion","stone den",(v,c)=>v.F7DenKeeper(c),.2f),
        new("kind:8:0","venom sling",(v,c)=>v.F8VenomSling(c),.04f),
        new("kind:8:1:Plague","hanging egg sac",(v,c)=>v.F8EggBurst(c),.07f),
        new("kind:8:1:Drain","beaded dragline",(v,c)=>v.F8SilkSiphon(c),.06f),
        new("kind:8:2:Prison","silk coils",(v,c)=>v.F8SilkTomb(c),.16f),
        new("kind:8:2:Execute","widow fangs",(v,c)=>v.F8WidowKiss(c),.24f)];

    // Open floor upstage of a point for a party caster, or between the lines for an enemy one.
    Vector3 F6Spot(Casting c,Vector3 near,float back,float reach=1.2f)=>c.Who.Enemy
        ?K9Open(near+c.Facing*back,reach,c.Facing)
        :K9Open(near+new Vector3(0,0,-back),reach,new Vector3(0,0,-1));

    // ── Murloc Tidecaller · Bubble Bolt · pufferfish bubble ──────────────────
    // A bubble swells round a spiny pufferfish between the fins, is flicked at
    // the target and pops on it in a ring of spray.
    float F6BubbleBolt(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color teal=Rgb(.14f,.6f,.58f),pearl=Rgb(.6f,.57f,.52f),spine=Rgb(.95f,.48f,.1f),eye=Rgb(.05f,.05f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.6f),land=hit-born,flick=land-.24f;
        c.Beats(formed:born+.2f,act:hit-.24f,settle:hit+.06f,end:hit+.62f);
        float reach=Math.Max(1.5f,c.Line.Length());
        var s=c.Stage(born,c.Source,Heading(c.Line));
        Vector3 start=new(.75f,.3f,1.25f),end=new(reach,0,1.05f);
        Brief(s.Floor("Puddle",new(.75f,.3f,.06f),1.5f,main,Surface.Wave,.6f),0,.5f,.3f);
        var fish=s.Hub("Fish",start);
        fish.Path.AddRange([start,start,end]);fish.PathAt.AddRange([0,flick,land]);
        fish.Sizes.AddRange([(0,.15f),(.2f,1)]);
        fish.Duration=land;fish.EndAtDuration=true;
        fish.Animate=(p,t)=>{if(t<flick)p.Node.Position+=SZ*(.05f*MathF.Sin(t*18));};
        Piece R(Piece p){On(p,fish);p.EndAtDuration=true;p.Duration=land-p.StartAt;p.FadeOut=0;return p;}
        R(s.Ovoid("Body",start,SX,.4f,.5f,teal,Surface.Ivory));
        R(s.Ovoid("Belly",start-SZ*.07f,SX,.36f,.42f,pearl,Surface.Ivory));
        R(s.Limb("Tail",start-SX*.45f,start-SX*.2f,.24f,spine,Surface.Ivory,kind:Shape.Cone)).Segments=6;
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;
            var d=new Vector3(.25f*MathF.Cos(a*2.3f),MathF.Cos(a),MathF.Sin(a)).Normalized();
            var quill=R(s.Limb($"Spine {i}",start+d*.17f,start+d*.37f,.07f,spine,Surface.Ivory,kind:Shape.Cone));
            quill.Segments=6;quill.Lavish=i%2==1;
        }
        for(int side=-1;side<=1;side+=2){
            R(s.Ovoid($"Eye {side}",start+new Vector3(.17f,side*.11f,.07f),SX,.07f,.07f,eye,Surface.Plain));
            R(s.Limb($"Fin {side}",start+new Vector3(0,side*.18f,0),start+new Vector3(-.1f,side*.34f,.04f),.14f,spine,Surface.Ivory,kind:Shape.Cone)).Segments=6;
        }
        var bubble=R(s.Ovoid("Bubble",start,SZ,.95f,.95f,light,Surface.Plasma,.22f));
        bubble.UvScroll=new(.1f,.2f);bubble.Segments=24;
        R(s.Light("Sheen",start+new Vector3(.2f,0,.3f),.3f,Colors.White,Surface.Spark,.8f));
        R(s.Light("Rim",start,1.25f,main,Surface.Corona,.6f));
        var wake=s.Streak("Wake",start-SX*1.2f,start-SX*.25f,.45f,main,.7f);
        wake.StartAt=flick;R(wake);wake.FadeIn=.06f;
        s.Lasts(land+.05f);

        foreach(int m in c.Marks){
            var pop=c.Stage(hit,Places[m],Heading(c.Line));
            Brief(pop.Light("Pop",new(0,0,1.05f),2.2f,light,Surface.Starburst,.95f),-.02f,.24f,.3f);
            var ring=pop.Add("Spray ring",Shape.Torus,new(0,0,1.05f),.5f,.5f,light,Surface.Plain,new(0,90,0),.6f);
            ring.Thickness=.06f;ring.Segments=24;
            Brief(ring,0,.4f,.4f);ring.GrowTo=3.4f;
            Brief(pop.Floor("Splash",new(0,0,.08f),2.6f,main,Surface.Wave,.8f),0,.5f,.25f);
            for(int i=0;i<7;i++){
                float a=i*MathF.Tau/7+.4f;
                var drop=pop.Add($"Drop {i}",Shape.Sphere,default,.13f,.13f,i%2==0?light:teal,Surface.Plasma,default,.9f);
                Arc(drop,new(0,0,1.05f),new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.5f+.15f*(i%3),8);
                Brief(drop,.01f*i,.42f);drop.Lavish=i>3;
            }
            for(int i=0;i<3;i++){
                float a=i*2.1f+.8f;
                var loose=pop.Add($"Loose spine {i}",Shape.Cone,default,.07f,.24f,spine,Surface.Ivory,new(40*i,30,70*i));
                Arc(loose,new(0,0,1.05f),new(-.7f*MathF.Cos(a),.8f*MathF.Sin(a),.08f),.7f,8);
                Brief(loose,.01f*i,.45f);loose.SwingDegrees=300;loose.Lavish=i>0;
            }
            pop.Lasts(.6f);
        }
        return born+flick;
    }

    // ── Murloc Tidecaller · Dewdrop · glass float ────────────────────────────
    // A green glass fishing float in a net of knotted cord rises from a pool
    // beside the party and lights from inside. Its dew lifts off bead by bead
    // and settles on each ally.
    float F6Dewdrop(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color glass=Rgb(.18f,.6f,.4f),cord=Rgb(.42f,.3f,.17f),pearl=Rgb(.6f,.58f,.56f),cork=Rgb(.55f,.38f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),give=hit-born;
        c.Beats(formed:born+.38f,act:hit-.4f,settle:hit+.3f,end:hit+1);
        var seat=F6Spot(c,c.Centre,2.1f);
        const float size=1.1f;
        var s=c.Stage(born,seat,Heading(K9Dir(c)),size);
        Ground(s,Vector3.Zero,2.6f,main,light,true,give+.95f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,1.9f,.04f,.3f,give+.5f,.3f);
        rise.Animate=(p,t)=>p.Node.Position+=SZ*(.05f*MathF.Sin(t*5));
        Piece R(Piece p)=>On(p,rise);
        var centre=new Vector3(0,0,.95f);
        var ball=R(s.Ovoid("Float",centre,SZ,1.3f,1.3f,glass,Surface.Plasma));
        ball.Segments=24;
        for(int i=-1;i<=1;i++){
            float z=.38f*i,wide=2*MathF.Sqrt(.67f*.67f-z*z)+.04f;
            var band=R(s.Add($"Cord ring {i}",Shape.Torus,centre+SZ*z,wide,wide,cord,Surface.Ivory));
            band.Thickness=.07f;band.Segments=20;band.StartAt=.03f*(i+1);
        }
        for(int i=0;i<3;i++){
            var loop=R(s.Add($"Cord loop {i}",Shape.Torus,centre,1.38f,1.38f,cord,Surface.Ivory,new(90,0,i*60)));
            loop.Thickness=.06f;loop.Segments=24;loop.StartAt=.02f*i;
        }
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            R(s.Ovoid($"Knot {i}",centre+new Vector3(.7f*MathF.Cos(a),.7f*MathF.Sin(a),0),SZ,.15f,.15f,cork,Surface.Ivory)).Lavish=i%2==1;
        }
        R(s.Limb("Stopper",centre+SZ*.6f,centre+SZ*.86f,.24f,cork,Surface.Ivory));
        var becket=R(s.Add("Becket",Shape.Torus,centre+SZ*.97f,.3f,.3f,cord,Surface.Ivory,new(90,0,0)));
        becket.Thickness=.2f;
        R(s.Ovoid("Seal",centre+SZ*.88f,SZ,.2f,.12f,pearl,Surface.Ivory));
        var lit=R(s.Ovoid("Lit glass",centre,SZ,1.4f,1.4f,light,Surface.Plasma,.4f));
        lit.StartAt=.32f;lit.FadeIn=.2f;lit.UvScroll=new(.05f,.12f);
        var heart=R(s.Light("Float light",centre,2.4f,light,Surface.Corona,.7f));
        heart.StartAt=.32f;heart.FadeIn=.2f;
        // Dew beads sit on the glass until they lift off.
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.5f;
            var bead=R(s.Ovoid($"Bead {i}",centre+new Vector3(.45f*MathF.Cos(a),.45f*MathF.Sin(a),.5f),SZ,.16f,.16f,pearl,Surface.Ivory));
            bead.StartAt=.2f+.03f*i;bead.EndAtDuration=true;bead.Duration=.3f+.06f*i;bead.FadeOut=.05f;bead.Lavish=i>2;
        }
        s.Lasts(give+.85f);

        var dew=c.Stage(born,Vector3.Zero);
        var top=W(seat)+SZ*(1.6f*size);
        int n=0;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            var chest=feet+SZ*1.15f;
            for(int i=0;i<3;i++){
                var drop=dew.Add($"Dew {m}/{i}",Shape.Sphere,top,.2f,.26f,pearl,Surface.Plasma,default,.95f);
                Arc(drop,top,chest,1.1f+.3f*i,10);
                Brief(drop,.5f+.1f*i+.03f*n,.36f,.6f);drop.Lavish=i==2;
                var shine=dew.Light($"Dew light {m}/{i}",top,.6f,light,Surface.Spark,.85f);
                shine.Path.AddRange(drop.Path);Brief(shine,drop.StartAt,drop.Duration,.6f);shine.Lavish=true;
            }
            Brief(dew.Floor($"Settle {m}",feet+SZ*.08f,2.4f,main,Surface.Wave,.8f),give,.6f,.25f);
            Brief(dew.Light($"Mended {m}",chest,2.2f,light,Surface.Starburst,.7f),give-.02f,.4f,.4f);
            n++;
        }
        dew.Lasts(give+.75f);
        return born+.5f;
    }

    // ── Murloc Tidecaller · Tide Rush · driftwood waterwheel ─────────────────
    // A driftwood waterwheel rises from a pool upstage of the party, spins up
    // on its axle and flings an arc of water off its paddles over each ally in
    // turn.
    float F6TideRush(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color wood=Rgb(.46f,.44f,.4f),dark=Rgb(.3f,.28f,.26f),turq=Rgb(.1f,.72f,.7f),star=Rgb(.95f,.45f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),give=hit-born,fling=give-.3f;
        c.Beats(formed:born+.42f,act:hit-.3f,settle:hit+.25f,end:hit+1.05f);
        var seat=F6Spot(c,c.Centre,2.6f);
        const float size=1.1f;
        var s=c.Stage(born,seat,Heading(K9Dir(c)),size);
        Ground(s,Vector3.Zero,3.4f,main,light,true,give+.95f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.2f,.04f,.34f,give+.55f,.34f);
        Piece R(Piece p)=>On(p,rise);
        var axle=new Vector3(0,0,1.55f);
        for(int side=-1;side<=1;side+=2)
            for(int leg=-1;leg<=1;leg+=2){
                var post=R(s.Limb($"Post {side}/{leg}",new(leg*.8f,side*.5f,-.2f),axle+SY*(side*.5f),.16f,leg<0?wood:dark,Surface.Bark));
                post.StartAt=.02f*(leg+1);
            }
        R(s.Limb("Axle",axle-SY*.62f,axle+SY*.62f,.18f,dark,Surface.Bark));
        R(s.Ovoid("Trough",new(0,0,.08f),SZ,2.3f,.22f,turq,Surface.Plasma)).UvScroll=new(.2f,0);
        var wheel=R(s.Hub("Wheel",axle));
        wheel.Hinge=SY;
        wheel.Turn.AddRange([(0,0),(.3f,0),(fling,260),(give+.3f,1100),(give+.6f,1300)]);
        Piece Wh(Piece p)=>On(p,wheel);
        for(int side=-1;side<=1;side+=2){
            var rim=Wh(s.Add($"Rim {side}",Shape.Torus,axle+SY*(side*.3f),2.5f,2.5f,wood,Surface.Bark,new(90,0,0)));
            rim.Thickness=.05f;rim.Segments=24;
        }
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            var d=new Vector3(MathF.Cos(a),0,MathF.Sin(a));
            Wh(s.Limb($"Spoke {i}",axle,axle+d*1.22f,.1f,i%2==0?wood:dark,Surface.Bark)).StartAt=.03f*i;
            var paddle=Wh(s.Limb($"Paddle {i}",axle+d*1.2f-SY*.4f,axle+d*1.2f+SY*.4f,.26f,wood,Surface.Bark));
            paddle.Segments=6;paddle.StartAt=.03f*i;
            var water=Wh(s.Limb($"Paddle water {i}",axle+d*1.3f-SY*.36f,axle+d*1.3f+SY*.36f,.2f,turq,Surface.Plasma,.6f));
            water.StartAt=.3f;water.Lavish=i%2==1;
        }
        // A starfish clings to each face of the hub and turns with it.
        for(int face=-1;face<=1;face+=2){
            Wh(s.Ovoid($"Starfish {face}",axle+SY*(face*.36f),SY,.3f,.12f,star,Surface.Ivory));
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.3f;
                var arm=Wh(s.Limb($"Arm {face}/{i}",axle+SY*(face*.36f),axle+new Vector3(.46f*MathF.Cos(a),face*.36f,.46f*MathF.Sin(a)),.17f,star,Surface.Ivory,kind:Shape.Cone));
                arm.Segments=6;arm.Lavish=face<0;
            }
        }
        var spray=R(s.Light("Spray",axle+SZ*1.3f,1.8f,light,Surface.Smoke,.5f));
        spray.StartAt=fling-.15f;spray.FadeIn=.15f;spray.Sparks=(light,30,2,1.4f);
        s.Lasts(give+.9f);

        var arcs=c.Stage(born,Vector3.Zero);
        var top=W(seat)+SZ*(2.8f*size);
        int n=0;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            var chest=feet+SZ*1.15f;
            float at=fling+.08f*n;
            for(int i=0;i<4;i++){
                var drop=arcs.Add($"Water {m}/{i}",Shape.Sphere,top,.3f-.04f*i,.3f-.04f*i,i%2==0?turq:light,Surface.Plasma,default,.9f);
                Arc(drop,top,chest,1.5f,10);
                Brief(drop,at+.04f*i,.3f,.7f);drop.Lavish=i>1;
            }
            var sheet=arcs.Light($"Sheet {m}",top,1.3f,main,Surface.Smoke,.5f);
            Arc(sheet,top,chest,1.5f,10);Brief(sheet,at+.02f,.32f,.6f);
            Brief(arcs.Floor($"Splash {m}",feet+SZ*.08f,2.8f,main,Surface.Wave,.85f),at+.3f,.6f,.25f);
            Brief(arcs.Light($"Quickened {m}",chest,2.4f,light,Surface.Starburst,.75f),at+.28f,.4f,.4f);
            for(int side=-1;side<=1;side+=2){
                var lift=arcs.Streak($"Lift {m}/{side}",feet+new Vector3(.4f*side,.3f*side,.2f),feet+new Vector3(.4f*side,.3f*side,1.9f),.5f,light,.8f);
                Brief(lift,at+.34f,.45f,.5f);lift.Lavish=side>0;
            }
            n++;
        }
        arcs.Lasts(give+.95f);
        return born+fling;
    }

    // ── Murloc Tidecaller · Salt Wash · salt crystals (Dark) ─────────────────
    // A cluster of dark salt crystals grows out of a brine pool among the party
    // and bursts a spray over every ally. Flecks of grime are drawn back out of
    // them into the crystals, which darken and sink.
    float F6SaltWash(Casting c)
    {
        c.Tone=null;
        Color brine=Rgb(.4f,.1f,.3f),foam=Rgb(.75f,.35f,.6f),wine=Rgb(.5f,.08f,.2f),rose=Rgb(.85f,.25f,.4f),obsidian=Rgb(.09f,.07f,.13f),fel=Rgb(.45f,1,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),give=hit-born,burst=give-.3f;
        c.Beats(formed:born+.45f,act:hit-.3f,settle:hit+.3f,end:hit+1.05f);
        var seat=K9Open(c.Centre,1.8f,new Vector3(0,0,-1));
        var s=c.Stage(born,seat,Heading(K9Dir(c)));
        Ground(s,Vector3.Zero,3,brine,foam,true,give+1);
        var sink=s.Hub("Sink",default);
        sink.Path.AddRange([Vector3.Zero,Vector3.Zero,-SZ*2.6f]);sink.PathAt.AddRange([0,give+.5f,give+.9f]);
        Piece R(Piece p)=>On(p,sink);
        (float X,float Y,float Tall,float Wide)[] spikes=[(0,0,2.1f,.62f),(.5f,.15f,1.4f,.46f),(-.4f,.36f,1.5f,.44f),(-.2f,-.5f,1.2f,.42f),(.35f,-.4f,1,.36f),(-.62f,-.1f,.8f,.32f),(.1f,.6f,.9f,.34f)];
        for(int i=0;i<spikes.Length;i++){
            var (x,y,tall,wide)=spikes[i];
            var foot=new Vector3(x,y,-.1f);
            var tip=foot+new Vector3(x*.5f,y*.5f,tall);
            var crystal=R(s.Limb($"Crystal {i}",foot,tip,wide,i%2==0?wine:rose*.7f,Surface.Runestone,kind:Shape.FacetedBlade));
            Sprout(crystal,.05f+.04f*i,.3f);
            if(i<4){
                var core=R(s.Limb($"Crystal light {i}",foot,tip,wide*1.12f,rose,Surface.Plasma,.35f,Shape.FacetedBlade));
                core.StartAt=.08f+.04f*i;core.Sizes.AddRange([(0,.08f),(.3f,1)]);
                core.EndAtDuration=true;core.Duration=burst+.5f-core.StartAt;core.FadeOut=.3f;
            }
            // The grime drawn in turns the cluster dark.
            var soot=R(s.Limb($"Darkened {i}",foot,tip,wide*1.06f,obsidian,Surface.Runestone,kind:Shape.FacetedBlade));
            soot.StartAt=give+.2f+.03f*i;soot.FadeIn=.25f;soot.Lavish=i>3;
        }
        Brief(s.Light("Burst",new(0,0,1.6f),5,rose,Surface.Starburst,1),burst-.03f,.36f,.3f);
        Brief(s.Floor("Brine wave",new(0,0,.12f),Math.Max(6,c.Spread*2.4f),foam,Surface.Wave,.9f),burst,.65f,.12f);
        Brief(s.Streak("Geyser",new(0,0,.6f),new(0,0,4.4f),1.6f,foam,.8f),burst-.02f,.45f,.4f);
        var salt=s.Light("Salt haze",new(0,0,1.4f),3.2f,foam,Surface.Smoke,.4f);
        Brief(salt,burst,.9f,.6f);salt.Travel=SZ*.8f;salt.Lavish=true;
        s.Lasts(give+.95f);

        var wash=c.Stage(born,Vector3.Zero);
        var crown=W(seat)+SZ*1.9f;
        int n=0;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            var chest=feet+SZ*1.15f;
            for(int i=0;i<3;i++){
                var drop=wash.Add($"Brine {m}/{i}",Shape.Sphere,crown,.24f,.24f,i==1?rose:foam,Surface.Plasma,default,.9f);
                Arc(drop,crown,chest,1.4f+.3f*i,10);
                Brief(drop,burst+.04f*i+.02f*n,.26f,.6f);drop.Lavish=i==2;
            }
            Brief(wash.Light($"Washed {m}",chest,2.4f,foam,Surface.Starburst,.8f),give-.02f,.36f,.4f);
            Brief(wash.Floor($"Rinse {m}",feet+SZ*.08f,2.8f,brine,Surface.Wave,.85f),give,.6f,.25f);
            for(int i=0;i<3;i++){
                var fleck=wash.Add($"Grime {m}/{i}",Shape.Sphere,chest,.17f,.17f,fel,Surface.Plasma,default,.95f);
                Arc(fleck,chest+new Vector3(.3f*(i-1),.2f*(1-i),.2f*i),crown-SZ*.6f,1+.25f*i,10);
                Brief(fleck,give+.06f+.07f*i+.02f*n,.36f,.8f);fleck.Lavish=i==2;
                var tail=wash.Light($"Grime light {m}/{i}",chest,.6f,fel,Surface.Spark,.8f);
                tail.Path.AddRange(fleck.Path);Brief(tail,fleck.StartAt,fleck.Duration,.7f);tail.Lavish=true;
            }
            n++;
        }
        wash.Lasts(give+.8f);
        return born+burst;
    }

    // ── Murloc Tidecaller · Bubble Reef · anemone bed ────────────────────────
    // A tide pool wells up under the party and an anemone opens beside each
    // ally with its tentacles waving. Each blows a bubble that rises and closes
    // over its ally as a dome.
    float F6BubbleReef(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rose=Rgb(.9f,.36f,.5f),deep=Rgb(.62f,.2f,.36f),teal=Rgb(.1f,.6f,.58f),sand=Rgb(.8f,.62f,.26f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),give=hit-born,blow=give-.55f;
        c.Beats(formed:born+.7f,act:hit-.55f,settle:hit+.15f,end:hit+1.15f);
        // The pool is a dim oval: as wide as the party, shallow from upstage to downstage and set a little
        // upstage, so its near shore stays in view. A few faint layers keep the anemones and domes readable.
        float wide=1.6f,narrow=1.2f;
        foreach(int m in c.Marks){
            var apart=Places[m]-c.Centre;
            wide=Math.Max(wide,Math.Abs(apart.X)+1.7f);narrow=Math.Max(narrow,Math.Abs(apart.Z)+1.1f);
        }
        narrow=Math.Min(narrow,1.7f);
        // Its centre leans toward the side the anemones stand on, so the bed holds them as well as the allies.
        var pool=c.Stage(born,c.Centre+(c.Who.Enemy?c.Facing*.6f:new Vector3(.7f,0,0))+new Vector3(0,0,-.3f));
        Piece Oval(Piece p,float size){p.Width=2*wide*size;p.Height=2*narrow*size;return p;}
        var dark=Oval(pool.Floor("Pool shadow",SZ*.04f,1,Rgb(.01f,.05f,.08f),Surface.Veil,.8f),1.1f);
        dark.Blend=Blend.Alpha;dark.FadeIn=.2f;
        var water=Oval(pool.Floor("Pool",SZ*.055f,1,main*.5f,Surface.Stud,.4f),1.1f);
        water.FadeIn=.2f;water.GrowFrom=.3f;water.Duration=.35f;
        Oval(pool.Floor("Shore",SZ*.07f,1,main,Surface.Wave,.35f),1).FadeIn=.25f;
        for(int i=0;i<2;i++)
            Brief(Oval(pool.Floor($"Ripple {i}",SZ*.08f,1,light*.7f,Surface.Wave,.3f),1.2f),.1f+.6f*i,.8f,.3f).Lavish=i==1;
        pool.Lasts(give+1.1f);
        int n=0;
        foreach(int m in c.Marks){
            // Each anemone stands in the gap to screen right of its ally, clear of the ally's body and name plate.
            var spot=c.Who.Enemy?K9Open(Places[m]+c.Facing*1.3f,.6f,c.Facing):K9Open(Places[m]+new Vector3(1.45f,0,.25f),.5f,new Vector3(1,0,0));
            float wait=.05f*n;
            var s=c.Stage(born,spot);
            s.Floor("Tide stain",new(0,0,.05f),2.6f,Rgb(.01f,.05f,.07f),Surface.Veil,.7f).Blend=Blend.Alpha;
            Brief(s.Floor("Welling",new(0,0,.08f),2.6f,main,Surface.Wave,.45f),wait,.6f,.3f);
            // As tall as a unit: every part rides this carrier and grows with it about the floor.
            var rise=K9Rise(s,"Rise",Vector3.Zero,2.5f,.05f,.3f,give+.55f-wait,.3f);
            rise.StartAt=wait;rise.Scale=1.6f;
            Piece A(Piece p)=>On(p,rise);
            A(s.Ovoid("Foot",new(0,0,.1f),SZ,1,.3f,sand,Surface.Ivory));
            A(s.Limb("Column",new(0,0,.05f),new(0,0,.72f),.62f,rose,Surface.Plasma));
            A(s.Ovoid("Collar",new(0,0,.4f),SZ,.7f,.2f,deep,Surface.Plasma));
            A(s.Ovoid("Mouth",new(0,0,.74f),SZ,.5f,.16f,teal,Surface.Plasma));
            for(int i=0;i<8;i++){
                float a=i*MathF.Tau/8;
                var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var root=radial*.27f+SZ*.7f;
                var sway=A(s.Hub($"Sway {i}",root));
                sway.Hinge=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
                sway.StartAt+=.015f*i;
                float puff=Math.Max(.56f,blow-sway.StartAt),done=puff+.55f;
                sway.Turn.AddRange([(0,-34),(.12f,-34),(.3f,40),(.4f,22),(puff-.1f,36),(puff+.05f,52),(puff+.35f,26),(done+.3f,36),(done+.55f,-34)]);
                var tip=root+radial*.1f+SZ*.62f;
                var arm=On(s.Limb($"Tentacle {i}",root,tip,.15f,i%2==0?rose:deep,Surface.Plasma),sway);
                arm.Lavish=i%2==1&&n>1;
                On(s.Ovoid($"Tentacle tip {i}",tip,SZ,.13f,.13f,sand,Surface.Ivory),sway).Lavish=i%2==1;
            }
            // The bubble leaves the mouth small, crosses to the ally and swells into a dome over it.
            var ally=W(Places[m]-spot);
            var mouth=new Vector3(0,0,1.5f);
            var dome=s.Add("Bubble",Shape.Sphere,mouth,2.5f,2.7f,light,Surface.Plasma,default,.3f);
            dome.Segments=24;dome.UvScroll=new(.08f,.15f);
            dome.Path.AddRange([mouth,mouth+SZ*.5f,ally+SZ*1.15f]);dome.PathAt.AddRange([0,.3f,give-blow]);
            dome.StartAt=blow+.03f*n;dome.Sizes.AddRange([(0,.06f),(.3f,.32f),(give-blow,1)]);
            dome.FadeIn=.1f;dome.FadeOut=.3f;
            var rim=s.Floor("Dome rim",ally+SZ*.09f,2.9f,light*.7f,Surface.Corona,.4f);
            rim.StartAt=give;rim.FadeIn=.12f;rim.SpinDegreesPerSecond=30;
            Brief(s.Light("Sheltered",ally+SZ*1.2f,2.2f,light*.8f,Surface.Starburst,.45f),give-.02f,.4f,.4f);
            Brief(s.Floor("Dome ring",ally+SZ*.1f,3,main,Surface.Wave,.4f),give,.5f,.3f).Lavish=true;
            s.Lasts(give+1.05f);
            n++;
        }
        return born+blow;
    }

    // ── Murloc Tidecaller · Life Current · great flying fish (Light) ─────────
    // A shaft of light opens over a pale pool upstage of the party and a great
    // fish leaps up it, spreads its wing-fins at the top and sheds scales of
    // light that drift down onto each ally.
    float F6LifeCurrent(Casting c)
    {
        c.Tone=null;
        Color gold=Rgb(.95f,.72f,.2f),deepGold=Rgb(.72f,.48f,.1f),marble=Rgb(.6f,.59f,.56f),sky=Rgb(.5f,.76f,.98f),pale=Rgb(.6f,.6f,.55f),glow=Rgb(1,.93f,.65f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.45f),give=hit-born,shed=give-.5f;
        c.Beats(formed:born+.85f,act:hit-.5f,settle:hit+.15f,end:hit+1.15f);
        var seat=F6Spot(c,c.Centre,2.8f);
        const float size=1.1f;
        var s=c.Stage(born,seat,Heading(K9Dir(c)),size);
        Ground(s,Vector3.Zero,3.4f,sky,glow,true,give+1.1f);
        s.Floor("Pale water",new(0,0,.1f),3,Rgb(.75f,.88f,1),Surface.Stud,.5f).FadeIn=.3f;
        var kerb=s.Add("Pool rim",Shape.Torus,new(0,0,.1f),3.3f,3.3f,marble,Surface.Masonry);
        kerb.Thickness=.08f;kerb.Segments=28;kerb.FadeIn=.15f;
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;
            var stone=s.Add($"Rim stone {i}",Shape.BevelBlock,new(1.66f*MathF.Cos(a),1.66f*MathF.Sin(a),.14f),.5f,.26f,i%2==0?marble:pale,Surface.Masonry,new(0,0,Mathf.RadToDeg(a)+90));
            stone.StartAt=.03f*i;stone.GrowFrom=.3f;stone.Duration=.2f;stone.Lavish=i%2==1;
        }
        var shaft=s.Streak("Shaft",new(0,0,.2f),new(0,0,7),2.6f,glow,.45f);
        shaft.StartAt=.15f;shaft.FadeIn=.3f;
        var halo=s.Light("Shaft head",new(0,0,3.6f),4.2f,glow,Surface.Corona,.5f);
        halo.StartAt=.2f;halo.FadeIn=.3f;
        // The fish rides one carrier up the shaft, hangs and dives back.
        var top=new Vector3(0,0,3.2f);
        var leap=s.Hub("Leap",top);
        leap.Path.AddRange([top-SZ*5,top,top+SZ*.12f,top,top-SZ*5.2f]);
        leap.PathAt.AddRange([.35f,.72f,shed,shed+.5f,shed+.9f]);
        Piece F(Piece p)=>On(p,leap);
        F(s.Ovoid("Body",top,SZ,.72f,1.9f,gold,Surface.Ivory));
        F(s.Ovoid("Belly",top+new Vector3(.12f,0,-.1f),SZ,.56f,1.5f,pale,Surface.Ivory));
        F(s.Ovoid("Head",top+SZ*.72f,SZ,.58f,.8f,deepGold,Surface.Ivory));
        for(int j=0;j<4;j++){
            var band=F(s.Add($"Scale band {j}",Shape.Torus,top+SZ*(.35f-.3f*j),.74f-.06f*j,.74f-.06f*j,deepGold,Surface.Ivory));
            band.Thickness=.12f;band.Segments=18;band.Lavish=j%2==1;
        }
        for(int side=-1;side<=1;side+=2){
            F(s.Ovoid($"Eye {side}",top+new Vector3(.2f,side*.17f,.86f),SX,.1f,.1f,Rgb(.06f,.07f,.12f),Surface.Plain));
            F(s.Limb($"Tail {side}",top+new Vector3(0,side*.5f,-1.75f),top-SZ*.85f,.5f,sky,Surface.Ivory,kind:Shape.Cone)).Segments=8;
            // Each wing-fin lies folded down the flank and swings out level at the top of the leap.
            var wing=F(s.Hub($"Wing {side}",top+new Vector3(0,side*.3f,.3f)));
            wing.Hinge=SX;
            int fold=-side*82;
            wing.Turn.AddRange([(0,fold),(.72f,fold),(.84f,side*12),(Math.Max(.88f,shed-.05f),-side*6),(shed+.06f,side*16),(shed+.3f,-side*4),(shed+.48f,side*8),(shed+.62f,fold)]);
            for(int k=0;k<3;k++){
                var root=top+new Vector3(-.12f*k,side*.3f,.3f-.12f*k);
                var far=root+new Vector3(-.3f*k,side*(1.7f-.3f*k),.2f-.1f*k);
                On(s.Limb($"Fin ray {side}/{k}",root,far,.16f-.03f*k,sky,Surface.Ivory,kind:Shape.Cone),wing).Segments=6;
            }
            On(K9Card(s,$"Fin web {side}",top+new Vector3(-.1f,side*.3f,.25f),1.1f,1.7f,sky,Surface.Feather,new(-90*side,0,0),.55f),wing);
        }
        F(s.Limb("Dorsal",top+new Vector3(-.3f,0,.4f),top+new Vector3(-.62f,0,.1f),.3f,sky,Surface.Ivory,kind:Shape.Cone)).Segments=6;
        F(s.Ovoid("Scale shine",top,SZ,.8f,2,glow,Surface.Plasma,.3f)).UvScroll=new(0,.3f);
        var wake=F(s.Streak("Leap wake",top-SZ*3,top-SZ*.6f,1.1f,glow,.7f));
        wake.StartAt=.35f;wake.EndAtDuration=true;wake.Duration=.5f;wake.FadeOut=.2f;
        Brief(s.Floor("Leap ring",new(0,0,.12f),4.4f,glow,Surface.Wave,.85f),.4f,.5f,.25f);
        Brief(s.Light("Shed",top,6,glow,Surface.Starburst,1),shed-.03f,.4f,.3f);
        s.Lasts(give+1.05f);

        var fall=c.Stage(born,Vector3.Zero);
        var high=W(seat)+SZ*(3.2f*size);
        int n=0;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            var chest=feet+SZ*1.15f;
            for(int i=0;i<5;i++){
                float a=i*2.399963f+n;
                var over=chest+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),1.9f);
                var flake=fall.Light($"Scale {m}/{i}",high,.5f,i%2==0?gold:glow,Surface.Spark,.95f);
                flake.Path.AddRange([high,over,chest+new Vector3(.2f*MathF.Cos(a),.2f*MathF.Sin(a),0)]);
                flake.PathAt.AddRange([0,.26f,.5f+.03f*i]);
                Brief(flake,shed+.02f*i+.02f*n,.56f+.03f*i);flake.FlashEvery=.1f;flake.FlashOn=.08f;flake.Lavish=i>2;
            }
            Brief(fall.Streak($"Raised {m}",feet+SZ*.1f,feet+SZ*3.6f,1.5f,glow,.7f),give-.04f,.6f,.5f);
            Brief(fall.Light($"Risen {m}",chest,3,glow,Surface.Starburst,.85f),give-.02f,.45f,.4f);
            var blessing=fall.Floor($"Blessing {m}",feet+SZ*.09f,3,gold,Surface.Corona,.85f);
            Brief(blessing,give,.9f,.4f);blessing.SpinDegreesPerSecond=40;
            Brief(fall.Floor($"Ripple {m}",feet+SZ*.1f,3.6f,sky,Surface.Wave,.7f),give+.05f,.6f,.3f).Lavish=true;
            n++;
        }
        fall.Lasts(give+1);
        return born+shed;
    }

    // ── Forest Bear · Bear Swipe · claw-torn bark ────────────────────────────
    // A tall slab of pine bark stands behind the target for an instant as the
    // swipe lands and is ripped into four strips that fly apart.
    float F7BearSwipe(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color umber=Rgb(.36f,.24f,.14f),dark=Rgb(.24f,.15f,.09f),sap=Rgb(.95f,.6f,.14f),moss=Rgb(.3f,.52f,.16f);
        float hit=c.Contact;
        const float lead=.14f;
        foreach(int m in c.Marks){
            var s=c.Stage(hit-lead,Places[m],Heading(c.Line));
            s.Floor("Stain",new(.6f,0,.05f),2.4f,Rgb(.03f,.02f,.01f),Surface.Veil,.65f).Blend=Blend.Alpha;
            Brief(s.Floor("Root ring",new(.6f,0,.08f),2.6f,main,Surface.Wave,.8f),lead,.45f,.3f);
            for(int i=0;i<4;i++){
                float y=(i-1.5f)*.38f,side=i<2?-1:1;
                var foot=new Vector3(.75f,y,0);
                var strip=s.Hub($"Strip {i}",foot);
                var far=foot+new Vector3(.5f+.2f*(i%2),side*(.7f+.45f*MathF.Abs(i-1.5f)),.5f+.2f*(i%2));
                strip.Path.AddRange([foot-SZ*2.5f,foot,foot,far,far-SZ*.4f]);
                strip.PathAt.AddRange([0,.09f,lead,lead+.3f,lead+.5f]);
                strip.Hinge=SX;strip.Turn.AddRange([(0,0),(lead,0),(lead+.45f,side*(60+25*(i%2)))]);
                var bark=On(s.Limb($"Bark {i}",foot,foot+SZ*(2.1f-.15f*(i%2)),.4f,i%2==0?umber:dark,Surface.Bark),strip);
                bark.Segments=6;
                On(s.Ovoid($"Moss {i}",foot+new Vector3(-.12f,0,1.5f-.4f*(i%3)),SX,.3f,.14f,moss,Surface.Plasma),strip).Lavish=i%2==1;
                On(s.Ovoid($"Sapwood {i}",foot+new Vector3(-.16f,0,.9f),SX,.22f,.08f,sap*.8f,Surface.Plasma),strip).Lavish=true;
            }
            for(int i=0;i<4;i++)
                Brief(s.Streak($"Claw {i}",new(.5f,.85f,2.3f-.34f*i),new(.5f,-.8f,1.25f-.34f*i),.4f,i%2==0?light:sap,.95f),lead-.03f+.01f*i,.3f,.5f);
            Brief(s.Light("Blow",new(.4f,0,1.2f),2.6f,light,Surface.Starburst,.95f),lead-.02f,.22f,.3f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.5f;
                bool drip=i%2==0;
                var bit=drip?s.Add($"Sap {i}",Shape.Sphere,default,.13f,.13f,sap,Surface.Plasma)
                    :s.Add($"Chip {i}",Shape.BevelBlock,default,.24f,.12f,dark,Surface.Bark,new(i*40,25,i*70));
                Arc(bit,new(.6f,0,1.1f),new(.6f+1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.08f),.8f+.2f*(i%3),8);
                Brief(bit,lead+.01f*i,.42f);bit.SwingDegrees=drip?0:280;bit.Lavish=i>2;
            }
            var dust=s.Light("Bark dust",new(.6f,0,.7f),2,Rgb(.5f,.42f,.34f),Surface.Smoke,.45f);
            Brief(dust,lead,.6f,.5f);dust.Travel=SZ*.6f;
            s.Lasts(lead+.62f);
        }
        return hit;
    }

    // ── Forest Bear · Bough Shield · bough shield ────────────────────────────
    // Green boughs weave themselves into a round shield as tall as the bear in
    // front of the party, and a smaller one buds off it and swings round to
    // cover each ally.
    float F7BoughShield(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color leaf=Rgb(.24f,.56f,.16f),fresh=Rgb(.42f,.7f,.2f),bark=Rgb(.36f,.24f,.14f),berry=Rgb(.85f,.1f,.14f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),give=hit-born,bud=give-.4f;
        c.Beats(formed:born+.5f,act:hit-.4f,settle:hit+.12f,end:hit+1);
        var front=c.Facing.Normalized();
        var seat=K9Open(c.Centre+front*2.3f,1.2f,front);
        var s=c.Stage(born,seat,Heading(front));
        var boss=new Vector3(0,0,1.5f);
        s.Floor("Leaf shade",new(0,0,.05f),3,Rgb(.02f,.04f,.01f),Surface.Veil,.6f).Blend=Blend.Alpha;
        var roots=s.Floor("Root ring",new(0,0,.08f),3.2f,main,Surface.Corona,.7f);
        roots.FadeIn=.2f;roots.SpinDegreesPerSecond=25;
        for(int j=0;j<3;j++){
            float wide=2.7f-.75f*j;
            var hoop=s.Add($"Hoop {j}",Shape.Torus,boss,wide,wide,j==1?bark*.8f:bark,Surface.Bark,new(0,90,0));
            hoop.Thickness=.05f+.015f*j;hoop.Segments=24;Sprout(hoop,.04f*j,.3f,.2f);
        }
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8+.2f;
            var d=new Vector3(0,MathF.Cos(a),MathF.Sin(a));
            var skew=d.Rotated(SX,.39f);
            Sprout(s.Limb($"Bough {i}",boss,boss+d*1.36f,.1f,bark,Surface.Bark),.1f+.03f*i,.24f);
            Sprout(s.Ovoid($"Leaf {i}",boss+d*1.42f,d,.3f,.62f,i%2==0?leaf:fresh,Surface.Plasma),.26f+.02f*i,.2f);
            Sprout(s.Ovoid($"Inner leaf {i}",boss+skew*.86f,skew,.24f,.5f,i%2==0?fresh:leaf,Surface.Plasma),.3f+.02f*i,.2f).Lavish=i%2==1;
            if(i%2==0)Sprout(s.Ovoid($"Berry {i}",boss+d.Rotated(SX,.2f)*1.15f+SX*.08f,SX,.17f,.17f,berry,Surface.Plasma),.36f+.02f*i,.15f);
        }
        Sprout(s.Ovoid("Boss",boss,SX,.7f,.3f,bark,Surface.Bark),.2f,.2f);
        Sprout(s.Ovoid("Boss berry",boss+SX*.14f,SX,.3f,.2f,berry,Surface.Plasma),.3f,.2f);
        var sheen=s.Light("Green ward",boss,3.6f,light,Surface.Corona,.5f);
        sheen.StartAt=.35f;sheen.FadeIn=.2f;
        Brief(s.Light("Woven",boss,4,light,Surface.Starburst,.7f),.45f,.3f,.4f);
        s.Lasts(give+.85f);

        // A small shield leaves the big one for each ally and stands before it.
        var buds=c.Stage(born,Vector3.Zero);
        var from=W(seat)+SZ*1.5f;
        var fw=W(front);
        var across=fw.Cross(SZ).Normalized();
        int n=0;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            var stand=W(Places[m]+front*.85f)+SZ*1.1f;
            var carry=buds.Hub($"Bud {m}",from);
            Arc(carry,from,stand,.9f,10);
            carry.StartAt=bud+.03f*n;carry.Duration=.4f-.03f*n;carry.GrowFrom=.3f;
            Piece B(Piece p)=>On(p,carry);
            var hoop=B(buds.Add($"Bud hoop {m}",Shape.Torus,from,1,1,bark,Surface.Bark,Aim(fw)));
            hoop.Thickness=.1f;hoop.Segments=18;
            B(buds.Ovoid($"Bud boss {m}",from,fw,.42f,.18f,fresh,Surface.Plasma));
            B(buds.Ovoid($"Bud berry {m}",from+fw*.08f,fw,.18f,.14f,berry,Surface.Plasma));
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.6f;
                var d=across*MathF.Cos(a)+SZ*MathF.Sin(a);
                B(buds.Ovoid($"Bud leaf {m}/{i}",from+d*.52f,d,.2f,.4f,i%2==0?leaf:fresh,Surface.Plasma)).Lavish=i%2==1;
            }
            Brief(buds.Light($"Warded {m}",stand,2.4f,light,Surface.Starburst,.75f),give-.02f,.36f,.4f);
            Brief(buds.Floor($"Ward ring {m}",feet+SZ*.09f,3,main,Surface.Wave,.8f),give,.5f,.3f);
            var guard=buds.Floor($"Guard mark {m}",feet+SZ*.08f,2.6f,light,Surface.Corona,.7f);
            guard.StartAt=give;guard.FadeIn=.12f;
            n++;
        }
        buds.Lasts(give+.85f);
        return born+bud;
    }

    // ── Forest Bear · Paw Slam · slate slab (Dark) ───────────────────────────
    // The bear slams both forepaws down and a slab of black slate levers up out
    // of the floor on one edge behind the target, slaps flat onto it and cracks
    // in three.
    float F7PawSlam(Casting c)
    {
        c.Tone=null;
        Color slate=Rgb(.09f,.08f,.12f),edge=Rgb(.16f,.14f,.2f),moss=Rgb(.45f,.07f,.16f),fel=Rgb(.45f,1,.3f),wine=Rgb(.6f,.1f,.24f);
        float hit=c.Contact;
        const float slam=.3f;
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies[m]/1.7f,1f,1.5f);
            var s=c.Stage(hit-slam,Places[m],Heading(c.Line),girth);
            s.Floor("Pit",new(2.1f,0,.05f),3,Rgb(.02f,.01f,.03f),Surface.Veil,.8f).Blend=Blend.Alpha;
            Brief(s.Floor("Pit cracks",new(2.1f,0,.08f),3.2f,fel,Surface.Fracture,.9f),.02f,.9f,.4f);
            Brief(s.Floor("Paw shock",new(-1.1f,0,.1f),2.6f,wine,Surface.Wave,.85f),0,.4f,.2f);
            // The slab is three hexagonal flags on one hinge along its near edge.
            var lever=s.Hub("Lever",new(1,0,.1f));
            lever.Hinge=SY;lever.Turn.AddRange([(0,0),(.13f,-88),(.2f,-96),(slam,-150),(slam+.05f,-146),(slam+.5f,-150)]);
            for(int k=0;k<3;k++){
                var at=new Vector3(1.6f+.74f*k,k==1?.08f:-.05f,.1f);
                var plate=On(s.Add($"Slate {k}",Shape.Cylinder,at,1.75f-.12f*k,.22f,k==1?edge:slate,Surface.Runestone,new(0,0,30*k)),lever);
                plate.Segments=6;
                var apart=at+new Vector3(.2f*(k-1),.14f*(k-1),0);
                plate.Path.AddRange([at,at,apart]);plate.PathAt.AddRange([0,slam,slam+.1f]);
                for(int side=-1;side<=1;side+=2){
                    var lift=new Vector3(.2f*side,.4f*side,.13f*side);
                    var tuft=On(s.Ovoid($"Moss {k}/{side}",at+lift,SZ,.5f,.12f,moss,Surface.Plasma),lever);
                    tuft.Path.AddRange([at+lift,at+lift,apart+lift]);tuft.PathAt.AddRange([0,slam,slam+.1f]);
                    tuft.Lavish=side>0;
                }
                if(k>0){
                    float gap=1.6f+.74f*k-.37f;
                    var seam=On(s.Streak($"Crack {k}",new(gap,-.9f,.12f),new(gap,.9f,.12f),.5f,fel,.95f),lever);
                    seam.StartAt=slam;seam.FadeIn=.05f;
                }
            }
            Brief(s.Light("Slap",new(-.1f,0,.9f),3.4f,fel,Surface.Starburst,1),slam-.02f,.26f,.3f);
            Brief(s.Floor("Slap ring",new(0,0,.12f),3.8f,wine,Surface.Wave,.9f),slam,.45f,.15f);
            Brief(s.Floor("Fel cracks",new(0,0,.1f),3,fel,Surface.Fracture,.95f),slam,.7f,.4f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.4f;
                var chip=s.Add($"Slate chip {i}",Shape.BevelBlock,default,.26f,.12f,i%2==0?slate:edge,Surface.Runestone,new(i*50,20,i*80));
                Arc(chip,new(0,0,.8f),new(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.1f),.9f,8);
                Brief(chip,slam+.01f*i,.45f);chip.SwingDegrees=300;chip.Lavish=i>2;
            }
            var dust=s.Light("Slate dust",new(0,0,.6f),2.4f,Rgb(.3f,.22f,.34f),Surface.Smoke,.5f);
            dust.Blend=Blend.Alpha;Brief(dust,slam,.7f,.5f);dust.Travel=SZ*.7f;dust.Lavish=true;
            s.Lasts(slam+.75f);
        }
        Quake(c,hit-.28f,.05f,.15f);
        return hit;
    }

    // ── Forest Bear · Deep Growl · hollow log (Wind) ─────────────────────────
    // A great hollow log lies upstage of the bear like a horn, its far end to
    // the party. The bear growls into it three times, the log booms and each
    // growl blows a gust of leaves out of the far end across the party.
    float F7DeepGrowl(Casting c)
    {
        c.Tone=null;
        Color wood=Rgb(.6f,.54f,.34f),rind=Rgb(.46f,.4f,.24f),hollow=Rgb(.07f,.09f,.05f),jade=Rgb(.2f,.62f,.42f),leaf=Rgb(.36f,.72f,.18f),gust=Rgb(.75f,1,.6f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1),give=hit-born;
        c.Beats(formed:born+.36f,act:hit-.5f,settle:hit+.12f,end:hit+1);
        var seat=F6Spot(c,c.Source,2);
        var toward=c.Centre-seat;toward.Y=0;
        var dir=toward.Length()>.5f?toward.Normalized():c.Facing.Normalized();
        float reach=Math.Max(2.5f,toward.Length()+1.2f);
        var s=c.Stage(born,seat,Heading(dir));
        Ground(s,Vector3.Zero,3,Rgb(.3f,.6f,.3f),gust,false,give+.9f);
        var mid=new Vector3(0,0,.55f);
        var log=K9Rise(s,"Log",mid,1.6f,.04f,.28f,give+.5f,.3f);
        float[] growls=[give-.5f,give-.25f,give];
        // The whole log swells on each growl.
        log.Sizes.AddRange([(0,1),(growls[0]-.03f,1),(growls[0]+.03f,1.12f),(growls[0]+.15f,1),(growls[1]-.03f,1),(growls[1]+.03f,1.12f),(growls[1]+.15f,1),(growls[2]-.03f,1),(growls[2]+.03f,1.16f),(growls[2]+.18f,1)]);
        Piece L(Piece p)=>On(p,log);
        var trunk=L(s.Limb("Trunk",mid-SX*1.35f,mid+SX*1.35f,1.05f,wood,Surface.Bark));
        trunk.Segments=12;
        for(int end=-1;end<=1;end+=2){
            var lip=L(s.Add($"Lip {end}",Shape.Torus,mid+SX*(1.35f*end),1.08f,1.08f,rind,Surface.Bark,new(0,90,0)));
            lip.Thickness=.14f;lip.Segments=18;
            L(s.Ovoid($"Hollow {end}",mid+SX*(1.34f*end),SX,.86f,.1f,hollow,Surface.Plain));
        }
        (float X,float A)[] patches=[(-.7f,.3f),(.1f,-.5f),(.75f,.2f)];
        for(int i=0;i<patches.Length;i++){
            var up=new Vector3(0,MathF.Sin(patches[i].A),MathF.Cos(patches[i].A));
            L(s.Ovoid($"Moss {i}",mid+SX*patches[i].X+up*.5f,up,.62f,.16f,jade,Surface.Plasma));
        }
        L(s.Limb("Stub",mid+new Vector3(-.4f,.3f,.4f),mid+new Vector3(-.55f,.62f,.86f),.2f,rind,Surface.Bark,kind:Shape.Cone)).Segments=6;
        L(s.Ovoid("Sprig",mid+new Vector3(-.58f,.68f,.95f),new(.3f,.5f,.8f),.2f,.44f,leaf,Surface.Plasma));
        L(s.Limb("Knot",mid+new Vector3(.5f,-.4f,.3f),mid+new Vector3(.55f,-.6f,.42f),.26f,rind,Surface.Bark));
        var mouth=mid+SX*1.4f;
        for(int k=0;k<3;k++){
            float at=growls[k];
            Brief(s.Light($"Boom {k}",mouth,2.2f+.4f*k,gust,Surface.Starburst,.8f),at-.02f,.24f,.3f);
            Brief(s.Streak($"Gust {k}",mouth,mouth+new Vector3(reach,0,.3f),1.5f,gust,.5f),at,.36f,.5f);
            var puff=s.Add($"Growl ring {k}",Shape.Torus,mouth,1,1,gust,Surface.Plain,new(0,90,0),.5f);
            puff.Thickness=.06f;puff.Segments=24;
            Brief(puff,at,.42f,.5f);puff.GrowTo=2.8f;puff.Travel=SX*reach;
            Brief(s.Floor($"Thump {k}",new(0,0,.1f),3.4f,jade,Surface.Wave,.7f),at,.4f,.3f).Lavish=k==1;
            for(int i=0;i<6;i++){
                float y=(i-2.5f)*.5f,z=.4f+.25f*(i%3);
                var blown=s.Add($"Leaf {k}/{i}",Shape.Rect,mouth,.3f,.5f,i%2==0?leaf:jade,Surface.Leaf,new(30*i,20+40*k,70*i));
                blown.Path.AddRange([mouth,mouth+new Vector3(reach*.5f,y*.6f,z+.5f),mouth+new Vector3(reach+.6f*(i%3),y,z)]);
                Brief(blown,at+.015f*i,.5f);blown.SwingDegrees=360;blown.Lavish=i%2==1;
            }
        }
        s.Lasts(give+.85f);

        var party=c.Stage(born,Vector3.Zero);
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            for(int k=0;k<3;k++)
                Brief(party.Floor($"Stirred {m}/{k}",feet+SZ*.08f,2.4f+.3f*k,k==2?gust:jade,Surface.Wave,.75f),growls[k]+.12f,.4f,.3f).Lavish=k==0;
            Brief(party.Light($"Roused {m}",feet+SZ*1.2f,2.4f,gust,Surface.Starburst,.7f),give+.1f,.36f,.4f);
            for(int side=-1;side<=1;side+=2){
                var lift=party.Streak($"Haste {m}/{side}",feet+new Vector3(.35f*side,.3f*side,.2f),feet+new Vector3(.35f*side,.3f*side,2),.5f,gust,.8f);
                Brief(lift,give+.14f,.45f,.5f);lift.Lavish=side>0;
            }
        }
        party.Lasts(give+.8f);
        return born+growls[0];
    }

    // ── Forest Bear · Savage Maul · leaping salmon ───────────────────────────
    // The bear charges along the enemy line raking each foe, and from every foe
    // a red salmon leaps out in an arc and back into the bear's jaws.
    float F7SavageMaul(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color crimson=Rgb(.82f,.15f,.13f),dusk=Rgb(.5f,.08f,.1f),teal=Rgb(.1f,.5f,.5f),bark=Rgb(.36f,.24f,.14f),belly=Rgb(.6f,.5f,.46f);
        float hit=c.Contact;
        var dir=K9Dir(c);
        var jaws=W(Places[c.Marks[0]]-dir*1.4f)+SZ*1.35f;
        var run=c.Stage(hit-.05f,Vector3.Zero);
        if(c.Marks.Length>1){
            var first=W(Places[c.Marks[0]]);
            var last=W(Places[c.Marks[^1]]);
            if((last-first).Length()>.5f)Brief(run.Streak("Charge",first+SZ*.3f,last+SZ*.3f,1.8f,main,.7f),.03f,.45f,.4f);
        }
        int n=0;
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*1.05f;
            var flat=jaws-chest;
            float yaw=Mathf.RadToDeg(MathF.Atan2(flat.Y,flat.X));
            // The fish rides one carrier that noses up out of the foe and down into the jaws.
            var fish=run.Hub($"Salmon {m}",chest);
            Arc(fish,chest,jaws,1.9f+.3f*(n%3),12);
            fish.Facing=Facing.Custom;fish.Euler=new(0,-55,yaw);
            fish.StartAt=.1f+.07f*n;fish.Duration=.5f;fish.EndAtDuration=true;fish.SwingDegrees=110;
            fish.GrowFrom=.4f;
            Piece S(Piece p){On(p,fish);p.EndAtDuration=true;p.Duration=.5f;p.FadeOut=.06f;return p;}
            S(run.Ovoid($"Body {m}",chest,SX,.46f,1.35f,crimson,Surface.Ivory));
            S(run.Ovoid($"Back {m}",chest+SZ*.09f,SX,.32f,1.1f,teal,Surface.Ivory));
            S(run.Ovoid($"Belly {m}",chest-SZ*.09f,SX,.3f,.9f,belly,Surface.Ivory)).Lavish=true;
            S(run.Limb($"Hooked jaw {m}",chest+SX*.55f,chest+new Vector3(.82f,0,.08f),.2f,dusk,Surface.Ivory,kind:Shape.Cone)).Segments=6;
            S(run.Limb($"Dorsal {m}",chest+new Vector3(-.05f,0,.2f),chest+new Vector3(-.25f,0,.46f),.24f,teal,Surface.Ivory,kind:Shape.Cone)).Segments=6;
            for(int side=-1;side<=1;side+=2){
                S(run.Limb($"Tail {m}/{side}",chest+new Vector3(-1.05f,0,side*.3f),chest-SX*.6f,.36f,dusk,Surface.Ivory,kind:Shape.Cone)).Segments=6;
                S(run.Ovoid($"Eye {m}/{side}",chest+new Vector3(.45f,side*.14f,.06f),SX,.08f,.08f,Rgb(.05f,.04f,.05f),Surface.Plain)).Lavish=true;
            }
            S(run.Ovoid($"Life light {m}",chest,SX,.7f,1.6f,light,Surface.Plasma,.35f)).UvScroll=new(.4f,0);
            S(run.Streak($"Leap trail {m}",chest-SX*2.4f,chest-SX*.5f,.7f,main,.8f));
            Brief(run.Light($"Gulp {m}",jaws,2.2f,crimson,Surface.Starburst,.9f),fish.StartAt+.48f,.24f,.3f);
            n++;

            var rake=c.Stage(hit,Places[m],Heading(c.Line));
            rake.Floor("River stain",new(0,0,.05f),2.8f,Rgb(.01f,.05f,.06f),Surface.Veil,.7f).Blend=Blend.Alpha;
            Brief(rake.Floor("River ring",new(0,0,.09f),3.2f,teal,Surface.Wave,.85f),0,.5f,.2f);
            Brief(rake.Floor("Gouge",new(0,0,.1f),2.6f,light,Surface.Fracture,.9f),0,.6f);
            Brief(rake.Light("Rake",new(0,0,1.1f),2.6f,light,Surface.Starburst,.95f),-.02f,.24f,.3f);
            for(int i=-1;i<=1;i++)
                Brief(rake.Streak($"Claw {i}",new(-.8f,.3f*i,2),new(.8f,.3f*i+.1f,.5f),.5f,i==0?light:main,.95f),.02f*(i+1),.3f,.5f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.3f;
                bool wet=i%2==0;
                var bit=wet?rake.Add($"Spray {i}",Shape.Sphere,default,.16f,.16f,teal,Surface.Plasma,default,.9f)
                    :rake.Add($"Bark {i}",Shape.BevelBlock,default,.26f,.13f,bark,Surface.Bark,new(i*40,25,i*70));
                Arc(bit,new(0,0,.5f),new(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.1f),.9f,8);
                Brief(bit,.01f*i,.45f);bit.SwingDegrees=wet?0:280;bit.Lavish=i>2;
            }
            rake.Lasts(.7f);
        }
        Brief(run.Light("Fed",jaws,3,light,Surface.Corona,.7f),.55f,.5f,.4f);
        run.Lasts(1.1f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,30,true);
        return hit;
    }

    // ── Forest Bear · Den Keeper · stone den (Light) ─────────────────────────
    // A domed den of pale stone heaves up upstage of the bear with its arched
    // mouth facing the enemy. A shock ring rolls out of the mouth through the
    // enemy line and the den stands over the party's side a moment longer.
    float F7DenKeeper(Casting c)
    {
        c.Tone=null;
        Color marble=Rgb(.6f,.58f,.54f),shade=Rgb(.46f,.45f,.44f),gold=Rgb(.85f,.64f,.18f),sky=Rgb(.55f,.8f,1),dark=Rgb(.05f,.07f,.12f),glow=Rgb(1,.93f,.65f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),give=hit-born,blast=give-.3f;
        c.Beats(formed:born+.7f,act:hit-.3f,settle:hit+.14f,end:hit+1.2f);
        var dir=K9Dir(c);
        var seat=F6Spot(c,c.Source,2.6f);
        const float size=1.05f;
        var s=c.Stage(born,seat,Heading(dir),size);
        Ground(s,Vector3.Zero,5,gold,glow,false,give+1.15f);
        var rise=K9Rise(s,"Heave",Vector3.Zero,3,.06f,.44f,give+.7f,.4f);
        rise.Animate=(p,t)=>{if(t>.06f&&t<.5f)p.Node.Position+=SX*(.04f*MathF.Sin(t*70));};
        Piece D(Piece p)=>On(p,rise);
        var dome=D(s.Ovoid("Dome",default,SZ,3.8f,5.2f,marble,Surface.Masonry));
        dome.Segments=28;
        for(int j=0;j<3;j++){
            float z=.6f+.68f*j,r=1.9f*MathF.Sqrt(1-z*z/(2.6f*2.6f));
            var course=D(s.Add($"Course {j}",Shape.Torus,new(0,0,z),2*r+.06f,2*r+.06f,shade,Surface.Masonry));
            course.Thickness=.05f;course.Segments=28;course.StartAt=.04f*j;
        }
        D(s.Ovoid("Capstone",new(0,0,2.6f),SZ,.9f,.3f,shade,Surface.Masonry));
        var mouth=new Vector3(1.72f,0,.85f);
        D(s.Ovoid("Mouth",mouth,SX,1.5f,.8f,dark,Surface.Plain));
        for(int i=0;i<7;i++){
            float a=MathF.PI*i/6;
            var stone=D(s.Add($"Arch stone {i}",Shape.BevelBlock,mouth+new Vector3(.12f,.86f*MathF.Cos(a),.86f*MathF.Sin(a)),.42f,.34f,i%2==0?marble:shade,Surface.Masonry,new(Mathf.RadToDeg(a),0,90)));
            stone.StartAt=.3f+.02f*i;
        }
        var lamp=D(s.Light("Mouth light",mouth+SX*.3f,2,sky,Surface.Corona,.8f));
        lamp.StartAt=.5f;lamp.FadeIn=.2f;
        lamp.Sizes.AddRange([(0,1),(blast-.65f,1.2f),(blast-.5f,2.2f),(blast-.1f,1.1f)]);
        (float Lon,float Lat)[] patches=[(2.2f,.5f),(3.4f,.8f),(-2.3f,.4f),(1.2f,1.05f),(-1.1f,.9f),(2.9f,.25f)];
        for(int i=0;i<patches.Length;i++){
            float lon=patches[i].Lon,lat=patches[i].Lat;
            var normal=new Vector3(MathF.Cos(lat)*MathF.Cos(lon),MathF.Cos(lat)*MathF.Sin(lon),MathF.Sin(lat));
            var patch=D(s.Ovoid($"Moss {i}",new(1.9f*normal.X,1.9f*normal.Y,2.6f*normal.Z),normal,.9f,.2f,gold,Surface.Plasma));
            patch.StartAt=.2f+.03f*i;patch.Lavish=i>3;
        }
        // The bellow: a ring on the floor and a hoop in the air roll from the mouth to the enemy line.
        float far=Math.Max(3,(c.Centre-seat).Length()/size);
        Brief(s.Light("Bellow",mouth+SX*.4f,5,sky,Surface.Starburst,1),blast-.03f,.36f,.3f);
        var shock=s.Floor("Shock ring",new(1.9f,0,.12f),3,sky,Surface.Wave,.95f);
        Brief(shock,blast,.5f,.4f);shock.GrowTo=2.6f;shock.Travel=SX*(far-1.9f);
        var roll=s.Add("Rolling ring",Shape.Torus,mouth,1.5f,1.5f,sky,Surface.Plain,new(0,90,0),.6f);
        roll.Thickness=.07f;roll.Segments=28;
        Brief(roll,blast,.42f,.6f);roll.GrowTo=2.4f;roll.Travel=SX*(far-1.7f);
        Brief(s.Streak("Breath",mouth,mouth+SX*far,1.6f,glow,.6f),blast,.4f,.5f);
        Brief(s.Floor("Den ring",new(0,0,.1f),6.2f,gold,Surface.Wave,.8f),blast,.5f,.5f).Lavish=true;
        s.Lasts(give+1.12f);

        foreach(int m in c.Marks){
            var struck=c.Stage(hit,Places[m],Heading(dir));
            Brief(struck.Light("Struck",new(0,0,1.1f),2.8f,sky,Surface.Starburst,.95f),-.02f,.28f,.3f);
            Brief(struck.Floor("Struck ring",new(0,0,.12f),3.4f,glow,Surface.Wave,.9f),0,.45f,.2f);
            Brief(struck.Floor("Cracked",new(0,0,.1f),2.6f,gold,Surface.Fracture,.9f),0,.7f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var chip=struck.Add($"Chip {i}",Shape.BevelBlock,default,.28f,.2f,i%2==0?marble:shade,Surface.Masonry,new(i*50,20,i*80));
                Arc(chip,new(-.3f,0,.4f),new(1.3f*MathF.Cos(a)+.4f,1.3f*MathF.Sin(a),.12f),1,8);
                Brief(chip,.02f*i,.5f);chip.SwingDegrees=300;chip.Lavish=i>1;
            }
            struck.Lasts(.75f);
        }
        // Every unit on the caster's side is marked as kept. Enemy units carry negative ids.
        var ward=c.Stage(born,Vector3.Zero);
        foreach(var (id,place) in Places){
            if((id<0)!=c.Who.Enemy)continue;
            var feet=W(place);
            var kept=ward.Floor($"Kept {id}",feet+SZ*.09f,2.6f,gold,Surface.Corona,.75f);
            Brief(kept,give+.1f,.9f,.4f);kept.SpinDegreesPerSecond=30;
            Brief(ward.Light($"Kept light {id}",feet+SZ*1.1f,2,glow,Surface.Starburst,.6f),give+.1f,.36f,.4f).Lavish=true;
        }
        ward.Lasts(give+1.05f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.45f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,34,true);
        Quake(c,born+.08f,.07f,.4f);Quake(c,born+blast,.08f,.3f);
        return born+blast;
    }

    // ── Mine Spider · Venom Sling · venom sling ──────────────────────────────
    // The spider whirls a bead of venom overhand in a sling of silk thread,
    // lets one end go and the bead splashes on the target.
    float F8VenomSling(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color venom=Rgb(.66f,.9f,.14f),silk=Rgb(.6f,.6f,.62f),chitin=Rgb(.36f,.18f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.62f),land=hit-born,loose=land-.2f;
        c.Beats(formed:born+.12f,act:hit-.2f,settle:hit+.06f,end:hit+.62f);
        float reach=Math.Max(1.5f,c.Line.Length());
        var s=c.Stage(born,c.Source,Heading(c.Line));
        // The sling whirls in front of the spider, clear of its body and name plate, with a bead, a cradle
        // and threads thick enough to read. A thrown basic is not enlarged by the game, so these are final sizes.
        const float sling=1f,chest=.85f;
        var pivot=new Vector3(1,0,1.3f);
        // Two and a half turns forward over the top, so the bead leaves at the top going forward.
        var whirl=s.Hub("Whirl",pivot);
        whirl.Hinge=SY;whirl.Turn.AddRange([(0,0),(.12f,150),(loose,900)]);
        whirl.EndAtDuration=true;whirl.Duration=loose;whirl.GrowFrom=.6f;
        Piece Wr(Piece p){On(p,whirl);p.EndAtDuration=true;p.Duration=loose;p.FadeOut=.04f;return p;}
        var cup=pivot-SZ*sling;
        for(int side=-1;side<=1;side+=2)
            Wr(s.Limb($"Thread {side}",pivot,cup+SY*(.17f*side),.14f,silk,Surface.Ivory));
        Wr(s.Ovoid("Cradle",cup-SZ*.06f,SZ,.7f,.34f,chitin,Surface.Plasma));
        Wr(s.Ovoid("Bead",cup+SZ*.1f,SZ,.6f,.6f,venom,Surface.Plasma));
        Wr(s.Light("Bead glow",cup+SZ*.1f,1.1f,venom,Surface.Spark,.7f));
        Wr(s.Ovoid("Grip",pivot,SZ,.2f,.2f,chitin,Surface.Plasma));
        var top=pivot+SZ*sling;
        var shot=s.Add("Shot",Shape.Sphere,top,.65f,.65f,venom,Surface.Plasma);
        // The stage stands at the caster with no scale, so the flight is measured in world units to the target.
        Arc(shot,top,new(Math.Max(pivot.X+.4f,reach-.3f),0,chest),.35f,10);
        Brief(shot,loose,land-loose);shot.FadeOut=0;
        var shine=s.Light("Shot glow",top,1.3f,venom,Surface.Spark,.7f);
        shine.Path.AddRange(shot.Path);Brief(shine,loose,land-loose);
        var tail=s.Light("Shot tail",top,.9f,light,Surface.Spark,.6f);
        tail.Path.AddRange(shot.Path);Brief(tail,loose+.03f,land-loose);tail.Lavish=true;
        // The loose thread whips forward and the held one drops.
        Brief(s.Streak("Loose thread",pivot,pivot+new Vector3(1.1f,0,.5f),.4f,silk,.8f),loose,.22f,.5f);
        Brief(s.Limb("Held thread",pivot,pivot+new Vector3(.3f,0,-.7f),.1f,silk,Surface.Ivory),loose,.25f);
        s.Lasts(land+.05f);

        foreach(int m in c.Marks){
            var pop=c.Stage(hit,Places[m],Heading(c.Line));
            // The side of the target that faces the spider, where the lump lands.
            var struck=new Vector3(-.3f,0,chest);
            pop.Floor("Venom stain",new(0,0,.05f),2,Rgb(.03f,.06f,.02f),Surface.Veil,.7f).Blend=Blend.Alpha;
            Brief(pop.Floor("Splat",new(0,0,.08f),2.4f,venom,Surface.Starburst,.7f),0,.6f,.6f);
            Brief(pop.Light("Splash",struck,2.4f,venom,Surface.Starburst,.9f),-.02f,.34f,.5f);
            Brief(pop.Floor("Hex ring",new(0,0,.1f),2.8f,main,Surface.Wave,.8f),0,.4f,.25f).Lavish=true;
            // The lump flattens on the target, clings and oozes down while its drops are thrown out round it.
            var gob=pop.Ovoid("Gob",struck,SX,.75f,.45f,venom,Surface.Plasma);
            Brief(gob,0,.55f,.6f);gob.FadeOut=.1f;gob.Travel=-SZ*.25f;
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.3f;
                var drop=pop.Add($"Drop {i}",Shape.Sphere,default,.32f,.32f,i%3==0?chitin:venom,Surface.Plasma);
                Arc(drop,struck,new(struck.X+1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.1f),.5f+.15f*(i%3),8);
                Brief(drop,.01f*i,.5f);drop.Lavish=i>3;
            }
            var fume=pop.Light("Fume",new(0,0,.7f),2,chitin,Surface.Smoke,.5f);
            Brief(fume,.05f,.55f,.5f);fume.Travel=SZ*.7f;
            pop.Lasts(.62f);
        }
        return born+loose;
    }

    // ── Mine Spider · Egg Burst · hanging egg sac ────────────────────────────
    // A swollen egg sac lowers over the enemy on a silk stalk, splits along its
    // seam and lets a green mist fall on every foe.
    float F8EggBurst(Casting c)
    {
        Color main=c.Main;
        Color sick=Rgb(.45f,.75f,.2f),silk=Rgb(.5f,.52f,.5f),pale=Rgb(.6f,.6f,.56f),yolk=Rgb(.95f,.8f,.2f),mist=Rgb(.5f,.9f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),give=hit-born,split=give-.4f;
        c.Beats(formed:born+.42f,act:hit-.4f,settle:hit+.12f,end:hit+1.05f);
        float hang=c.Who.Enemy?2.5f:2.9f;
        var over=c.Centre+new Vector3(0,0,-.5f);
        var s=c.Stage(born,over,Heading(c.Line));
        var knot=new Vector3(0,0,hang+.75f);
        var lower=s.Hub("Lower",knot);
        lower.Path.AddRange([knot+SZ*3.4f,knot,knot,knot+SZ*3.6f]);
        lower.PathAt.AddRange([0,.34f,give+.55f,give+.9f]);
        // It swells until the seam gives, then hangs slack.
        lower.Sizes.AddRange([(0,1),(.36f,1),(split-.12f,1.12f),(split,1.22f),(split+.2f,1),(give+.5f,.8f)]);
        Piece E(Piece p)=>On(p,lower);
        E(s.Limb("Stalk",knot+SZ*4.2f,knot,.08f,pale,Surface.Ivory));
        E(s.Ovoid("Stalk knot",knot,SZ,.24f,.2f,silk,Surface.Ivory));
        var heart=knot-SZ*.75f;
        E(s.Ovoid("Yolk",heart,SZ,.78f,1.05f,yolk,Surface.Plasma)).UvScroll=new(.1f,.2f);
        for(int side=-1;side<=1;side+=2){
            var half=E(s.Hub($"Half {side}",knot));
            half.Hinge=SX;
            half.Turn.AddRange([(0,0),(split-.04f,0),(split+.08f,side*34),(split+.16f,side*26),(give+.4f,side*30),(give+.6f,side*6)]);
            On(s.Ovoid($"Sac {side}",heart+SY*(.1f*side),SZ,1.1f,1.5f,side<0?silk:pale,Surface.Ivory),half);
            for(int j=0;j<3;j++)
                On(s.Ovoid($"Egg {side}/{j}",heart+new Vector3(.3f*(j-1),side*.5f,.3f-.35f*j),SY,.36f,.2f,sick,Surface.Plasma),half).Lavish=j==1;
        }
        var seam=E(s.Streak("Seam",heart-SZ*.75f,heart+SZ*.7f,.5f,yolk,.9f));
        seam.StartAt=split-.3f;seam.FadeIn=.25f;seam.EndAtDuration=true;seam.Duration=.45f;seam.FadeOut=.1f;
        for(int j=0;j<2;j++){
            var band=E(s.Add($"Binding {j}",Shape.Torus,heart+SZ*(.3f-.5f*j),1.14f-.1f*j,1.14f-.1f*j,pale,Surface.Ivory));
            band.Thickness=.06f;band.Segments=20;band.EndAtDuration=true;band.Duration=split;band.FadeOut=.04f;
        }
        Brief(s.Light("Split",new(0,0,hang),3.4f,yolk,Surface.Starburst,.95f),split-.03f,.3f,.3f);
        var shadow=s.Floor("Sac shadow",new(0,0,.05f),3.4f,Rgb(.02f,.04f,.01f),Surface.Veil,.6f);
        shadow.Blend=Blend.Alpha;shadow.FadeIn=.3f;
        s.Lasts(give+.95f);

        var fall=c.Stage(born,Vector3.Zero);
        var sac=W(over)+SZ*hang;
        int n=0;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            var chest=feet+SZ*1.05f;
            for(int i=0;i<3;i++){
                var puff=fall.Light($"Mist {m}/{i}",sac,1.6f+.3f*i,i==1?sick:mist,Surface.Smoke,.55f);
                puff.Path.AddRange([sac,sac.Lerp(chest,.5f)+new Vector3(.3f*(i-1),.2f*(1-i),.2f),chest+SZ*(.2f*i)]);
                Brief(puff,split+.04f*i+.02f*n,.38f,.5f);puff.Lavish=i==2;
            }
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+n;
                var from=chest+new Vector3(.4f*MathF.Cos(a),.4f*MathF.Sin(a),1.6f);
                var drip=fall.Streak($"Drip {m}/{i}",from+SZ*.5f,from,.16f,mist,.9f);
                drip.Path.AddRange([from,from-SZ*1.9f]);
                Brief(drip,split+.2f+.04f*i,.24f);drip.Lavish=i>1;
            }
            var cloud=fall.Light($"Plague cloud {m}",chest-SZ*.3f,2.4f,sick,Surface.Smoke,.5f);
            Brief(cloud,give,.9f,.6f);cloud.Travel=SZ*.6f;
            Brief(fall.Light($"Sickened {m}",chest,2.2f,mist,Surface.Starburst,.8f),give-.02f,.3f,.3f);
            var stain=fall.Floor($"Blight stain {m}",feet+SZ*.05f,2.6f,Rgb(.03f,.07f,.02f),Surface.Veil,.65f);
            stain.Blend=Blend.Alpha;stain.StartAt=give-.05f;stain.FadeIn=.15f;
            Brief(fall.Floor($"Spore ring {m}",feet+SZ*.09f,3,main,Surface.Wave,.8f),give,.5f,.25f);
            n++;
        }
        fall.Lasts(give+.95f);
        return born+split;
    }

    // ── Mine Spider · Silk Siphon · beaded dragline (Light) ──────────────────
    // The spider casts one thick dragline that sticks to the target's chest.
    // Glowing beads run down the line back to the spider, which reels it in
    // on a spool and snips it.
    float F8SilkSiphon(Casting c)
    {
        c.Tone=null;
        Color silk=Rgb(.6f,.6f,.57f),thread=Rgb(.95f,.95f,.85f),gold=Rgb(.95f,.74f,.2f),venom=Rgb(.4f,.85f,.25f),glow=Rgb(1,.93f,.65f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.8f),give=hit-born;
        c.Beats(formed:born+.3f,act:hit-.25f,settle:hit+.3f,end:hit+.95f);
        var s=c.Stage(born,Vector3.Zero);
        var from=W(c.Source)+SZ*.95f;
        var first=W(Places[c.Marks[0]])+SZ*1.1f;
        var side=(first-from).Cross(SZ);
        side=side.Length()>.01f?side.Normalized():SY;
        foreach(int m in c.Marks){
            var to=W(Places[m])+SZ*1.1f;
            // One uniform scale takes the line out from the spinneret and back in.
            var line=s.Limb($"Dragline {m}",from,to,.1f,silk,Surface.Ivory);
            line.Sizes.AddRange([(0,.03f),(.18f,1),(give+.42f,1),(give+.62f,.03f)]);
            line.EndAtDuration=true;line.Duration=give+.64f;line.FadeOut=.03f;
            var sheen=s.Streak($"Line light {m}",from,to,.3f,thread,.5f);
            sheen.StartAt=.18f;sheen.FadeIn=.08f;sheen.EndAtDuration=true;sheen.Duration=give+.25f;sheen.FadeOut=.15f;
            Brief(s.Light($"Stuck {m}",to,1.8f,glow,Surface.Starburst,.85f),.17f,.24f,.3f);
            var pad=s.Ovoid($"Pad {m}",to,from-to,.34f,.12f,silk,Surface.Ivory);
            pad.StartAt=.18f;pad.EndAtDuration=true;pad.Duration=give+.3f;pad.FadeOut=.05f;
            var glob=s.Ovoid($"Glue {m}",to,SZ,.18f,.18f,venom,Surface.Plasma);
            glob.StartAt=.18f;glob.EndAtDuration=true;glob.Duration=give+.3f;glob.FadeOut=.05f;
            for(int i=0;i<6;i++){
                var bead=s.Add($"Bead {m}/{i}",Shape.Sphere,to,.2f,.2f,gold,Surface.Plasma);
                bead.Path.AddRange([to,from]);
                Brief(bead,give-.25f+.07f*i,.3f);bead.FadeOut=.03f;bead.Lavish=i%2==1;
                var lit=s.Light($"Bead light {m}/{i}",to,.7f,glow,Surface.Spark,.9f);
                lit.Path.AddRange([to,from]);Brief(lit,bead.StartAt,.3f);lit.Lavish=i%2==1;
            }
            Brief(s.Floor($"Drained {m}",W(Places[m])+SZ*.09f,2.8f,gold,Surface.Wave,.8f),give,.5f,.25f);
            Brief(s.Light($"Tug {m}",to,2.2f,glow,Surface.Starburst,.8f),give-.02f,.3f,.3f);
        }
        // The spool beside the spider turns while the line comes in.
        var spool=from+SZ*.35f;
        var reel=s.Hub("Reel",spool);
        reel.Hinge=side;reel.Turn.AddRange([(0,0),(.18f,-200),(give-.25f,-200),(give+.62f,-1400)]);
        reel.GrowFrom=.2f;reel.Duration=.15f;
        Piece Sp(Piece p)=>On(p,reel);
        Sp(s.Limb("Bobbin",spool-side*.2f,spool+side*.2f,.36f,silk,Surface.Ivory));
        for(int e=-1;e<=1;e+=2){
            Sp(s.Ovoid($"Flange {e}",spool+side*(.22f*e),side,.6f,.08f,gold,Surface.Ivory));
            for(int k=0;k<3;k++){
                float a=k*MathF.Tau/3;
                Sp(s.Ovoid($"Stud {e}/{k}",spool+side*(.27f*e)+(SZ*MathF.Cos(a)+side.Cross(SZ)*MathF.Sin(a))*.2f,side,.1f,.06f,venom,Surface.Plasma)).Lavish=e>0;
            }
        }
        // Two venom-green blades close on the line at the spider's end.
        var cut=from+(first-from).Normalized()*.6f;
        for(int k=-1;k<=1;k+=2){
            var hilt=cut+SZ*(.45f*k);
            var blade=s.Limb($"Snip {k}",hilt,cut-SZ*(.04f*k),.16f,venom,Surface.Plasma,kind:Shape.Cone);
            blade.Segments=6;blade.Path.AddRange([hilt+SZ*(.4f*k),hilt]);
            Brief(blade,give+.48f,.2f);blade.FadeOut=.05f;
        }
        Brief(s.Light("Snipped",cut,1.6f,glow,Surface.Starburst,.9f),give+.62f,.2f,.3f);
        s.Lasts(give+.85f);
        return born+.04f;
    }

    // ── Mine Spider · Silk Tomb · silk coils ─────────────────────────────────
    // A silk rope drops from overhead onto each foe. Coils of thread spin down
    // round it ring by ring from head to foot and pull tight, and a dew bead
    // locks the top knot.
    float F8SilkTomb(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color silk=Rgb(.6f,.6f,.6f),grey=Rgb(.46f,.47f,.5f),dew=Rgb(.3f,.62f,.95f),amber=Rgb(.92f,.56f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),snap=hit-born;
        c.Beats(formed:hit-.27f,act:hit-.1f,settle:hit+.1f,end:hit+1.05f);
        int n=0;
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies[m]/1.7f,1f,1.6f),wait=.04f*n;
            var s=c.Stage(born,Places[m],0,girth);
            s.Floor("Shade",new(0,0,.05f),2.6f,Rgb(.02f,.02f,.03f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var web=s.Floor("Web",new(0,0,.06f),3.2f,main,Surface.Web,.8f);
            web.StartAt=wait;web.FadeIn=.2f;web.GrowFrom=.4f;web.Duration=.3f;web.SpinDegreesPerSecond=20;
            var rope=s.Limb("Rope",new(0,0,2.25f),new(0,0,7),.1f,silk,Surface.Ivory);
            rope.Path.AddRange([new Vector3(0,0,6.5f),new Vector3(0,0,2.25f)]);rope.PathAt.AddRange([0,.22f]);
            rope.StartAt=wait;
            var twist=s.Streak("Spinning thread",new(0,0,.2f),new(0,0,2.3f),1.7f,light,.5f,Surface.Helix);
            twist.StartAt=.28f+wait;twist.FadeIn=.1f;twist.EndAtDuration=true;twist.Duration=Math.Max(.2f,snap-.28f-wait);twist.FadeOut=.1f;twist.UvScroll=new(0,1.2f);
            for(int j=0;j<6;j++){
                float z=2-.32f*j,start=.3f+.09f*j+wait,cinch=Math.Max(.26f,snap-start);
                var coil=s.Add($"Coil {j}",Shape.Torus,new(0,0,z),1.3f,1.3f,j%2==0?silk:grey,Surface.Ivory);
                coil.Thickness=.1f;coil.Segments=20;
                coil.Path.AddRange([new Vector3(0,0,2.25f),new Vector3(0,0,z)]);coil.PathAt.AddRange([0,.16f]);
                coil.StartAt=start;coil.FadeIn=.05f;
                // Each ring drops loose to its height and is pulled tight with the rest.
                coil.Sizes.AddRange([(0,.5f),(.16f,1.3f),(cinch-.08f,1.3f),(cinch,.92f),(cinch+.06f,1)]);
            }
            var knot=s.Ovoid("Top knot",new(0,0,2.3f),SZ,.34f,.28f,amber,Surface.Plasma);
            knot.StartAt=snap-.12f;knot.GrowFrom=.2f;knot.Duration=.1f;
            var bead=s.Ovoid("Dew bead",new(0,0,2.52f),SZ,.24f,.24f,dew,Surface.Plasma);
            bead.Path.AddRange([new Vector3(0,0,5),new Vector3(0,0,2.52f)]);bead.PathAt.AddRange([0,.14f]);
            bead.StartAt=snap-.14f;
            s.Light("Dew light",new(0,0,2.52f),.9f,dew,Surface.Spark,.9f).StartAt=snap;
            Brief(s.Light("Locked",new(0,0,2.4f),3,light,Surface.Starburst,.95f),snap-.02f,.3f,.3f);
            Brief(s.Light("Cinched",new(0,0,1.1f),2.6f,light,Surface.Starburst,.8f),snap-.02f,.26f,.3f);
            Brief(s.Floor("Cinch ring",new(0,0,.1f),3.4f,main,Surface.Wave,.85f),snap,.45f,.2f);
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.5f;
                var guy=s.Streak($"Guy line {i}",new(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.05f),new(0,0,2.2f),.14f,silk,.8f);
                guy.StartAt=snap;guy.FadeIn=.06f;guy.Lavish=true;
            }
            var dust=s.Light("Silk dust",new(0,0,1.2f),2.2f,Rgb(.6f,.62f,.66f),Surface.Smoke,.4f);
            Brief(dust,snap,.7f,.6f);dust.Travel=SZ*.6f;dust.Lavish=true;
            s.Lasts(snap+.95f);
            n++;
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,5);
        Scatter(fx,c.Pal,Up,0,.7f,30);
        return hit-.1f;
    }

    // ── Mine Spider · Widow Kiss · widow fangs (Dark) ────────────────────────
    // Two giant glossy fangs hinge down out of the dark above the target with a
    // bead of venom at each tip, stab into the floor either side of it and
    // close together through a red hourglass mark.
    float F8WidowKiss(Casting c)
    {
        c.Tone=null;
        Color fang=Rgb(.07f,.06f,.1f),gloss=Rgb(.2f,.16f,.28f),root=Rgb(.32f,.05f,.13f),wine=Rgb(.7f,.08f,.2f),fel=Rgb(.45f,1,.3f),murk=Rgb(.05f,.03f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),bite=hit-born,stab=bite-.45f;
        c.Beats(formed:born+.45f,act:hit-.67f,settle:hit+.1f,end:hit+1);
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies[m]/1.7f,1f,1.35f);
            var s=c.Stage(born,Places[m],Heading(c.Line),girth);
            float roof=(c.Who.Enemy?3.3f:3.7f)/girth,len=roof-.1f,close=Mathf.RadToDeg(MathF.Asin(Math.Min(.9f,1/len)));
            var stain=s.Floor("Mark stain",new(0,0,.05f),3,Rgb(.04f,0,.02f),Surface.Veil,.75f);
            stain.Blend=Blend.Alpha;stain.FadeIn=.2f;
            var mark=s.Floor("Red mark",new(0,0,.08f),2.6f,wine,Surface.Web,.9f);
            mark.FadeIn=.2f;mark.SpinDegreesPerSecond=-30;mark.GrowFrom=.4f;mark.Duration=.3f;
            s.Floor("Mark ring",new(0,0,.07f),3.2f,root,Surface.Corona,.8f).FadeIn=.25f;
            // The widow's hourglass lies on the floor along the line of the bite.
            for(int k=-1;k<=1;k+=2){
                var glass=s.Limb($"Hourglass {k}",new(.62f*k,0,.02f),new(0,0,.02f),.6f,wine,Surface.Plasma,kind:Shape.Cone);
                glass.Segments=6;Sprout(glass,.1f,.2f);
            }
            for(int i=0;i<3;i++){
                var cloud=s.Light($"Dark {i}",new(-.5f+.5f*i,.6f*(i-1),roof+.3f),3.2f,murk,Surface.Smoke,.75f);
                cloud.Blend=Blend.Alpha;cloud.FadeIn=.25f;cloud.StartAt=.03f*i;cloud.Lavish=i==1;
            }
            for(int side=-1;side<=1;side+=2){
                // Each fang hangs from its root on one hinge: out and up, straight down, then in.
                var seat=new Vector3(0,side*1f,roof);
                var jaw=s.Hub($"Fang {side}",seat);
                jaw.Hinge=SX;
                jaw.Turn.AddRange([(0,side*74),(stab-.22f,side*74),(stab,0),(stab+.05f,side*3),(bite-.12f,side*2),(bite,-side*close),(bite+.45f,-side*close),(bite+.75f,side*74)]);
                jaw.GrowFrom=.3f;jaw.Duration=.3f;
                Piece Fg(Piece p)=>On(p,jaw);
                Fg(s.Ovoid($"Root {side}",seat+SZ*.1f,SZ,.9f,.8f,root,Surface.Plasma));
                var upper=seat-SZ*.2f;
                var elbow=seat+new Vector3(0,-side*.12f,-len*.4f);
                var wrist=seat+new Vector3(0,-side*.2f,-len*.75f);
                var tip=seat-SZ*len;
                Fg(s.Limb($"Fang upper {side}",upper,elbow,.56f,fang,Surface.Plasma));
                Fg(s.Ovoid($"Fang joint {side}",elbow,SZ,.5f,.5f,gloss,Surface.Plasma));
                Fg(s.Limb($"Fang mid {side}",elbow,wrist,.44f,fang,Surface.Plasma));
                Fg(s.Limb($"Fang point {side}",wrist,tip,.4f,gloss,Surface.Plasma,kind:Shape.Cone));
                Fg(s.Streak($"Gloss {side}",upper+SX*.3f,wrist+SX*.24f,.2f,Rgb(.7f,.6f,.9f),.6f));
                Fg(s.Ovoid($"Venom {side}",tip+SZ*.06f,SZ,.24f,.3f,fel,Surface.Plasma)).StartAt=.3f;
                Fg(s.Light($"Venom glow {side}",tip+SZ*.06f,.9f,fel,Surface.Spark,.9f)).StartAt=.3f;
                Brief(s.Floor($"Stab {side}",new(0,side*1f,.1f),1.8f,fel,Surface.Fracture,.95f),stab,.8f,.4f);
                Brief(s.Light($"Stab flash {side}",new(0,side*1f,.3f),1.6f,fel,Surface.Starburst,.9f),stab-.02f,.22f,.3f);
                for(int i=0;i<2;i++){
                    var drip=s.Add($"Venom drip {side}/{i}",Shape.Sphere,default,.12f,.16f,fel,Surface.Plasma,default,.9f);
                    drip.Path.AddRange([new Vector3(0,side*1f,.9f+.5f*i),new Vector3(0,side*1f,.1f)]);
                    Brief(drip,stab+.08f+.1f*i,.2f);drip.Lavish=true;
                }
            }
            Brief(s.Light("Kiss",new(0,0,1),4,wine,Surface.Starburst,1),bite-.03f,.34f,.3f);
            Brief(s.Light("Venom burst",new(0,0,.8f),2.6f,fel,Surface.Starburst,.9f),bite,.3f,.3f);
            Brief(s.Floor("Kiss ring",new(0,0,.12f),4,wine,Surface.Wave,.9f),bite,.5f,.15f);
            Brief(s.Floor("Venom cracks",new(0,0,.1f),3,fel,Surface.Fracture,.95f),bite,.8f,.4f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.3f;
                var drop=s.Add($"Venom drop {i}",Shape.Sphere,default,.15f,.15f,i%3==0?wine:fel,Surface.Plasma,default,.9f);
                Arc(drop,new(0,0,.9f),new(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.08f),.8f,8);
                Brief(drop,bite+.01f*i,.45f);drop.Lavish=i>2;
            }
            var fume=s.Light("Fume",new(0,0,1),2.6f,Rgb(.2f,.3f,.12f),Surface.Smoke,.5f);
            fume.Blend=Blend.Alpha;Brief(fume,bite+.05f,.8f,.6f);fume.Travel=SZ*.8f;fume.Lavish=true;
            s.Lasts(bite+.95f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,40,true);
        Quake(c,born+stab,.07f,.2f);
        return hit-.6f;
    }
}
