using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Family-original signatures, families 54 to 62: scorpion, bull, weathervane,
// spines, flask, brood eggs, worm, pincers and dreamcatcher. Each keeps its own
// colours. The element tints light only. Times are 1x turn seconds.
public partial class Valley
{
    static Sculptor[] Kinds6Table()=>[
        new("kind:54","scorpion",(v,c)=>v.SculptDuneScorpid(c),.1f),
        new("kind:55","bull",(v,c)=>v.SculptPlainsKodo(c),.22f),
        new("kind:56","weathervane",(v,c)=>v.SculptThunderLizard(c),.16f),
        new("kind:57","spines",(v,c)=>v.SculptSpineback(c),.24f,CastMode.Close),
        new("kind:58","flask",(v,c)=>v.SculptAlchemistSlime(c),.08f),
        new("kind:59","brood eggs",(v,c)=>v.SculptHiveGrub(c),.08f),
        new("kind:60","worm",(v,c)=>v.SculptTunnelWorm(c),.26f),
        new("kind:61","pincers",(v,c)=>v.SculptDeepSnapper(c),.2f),
        new("kind:62","dreamcatcher",(v,c)=>v.SculptGroveHippogryph(c),0)];

    // The flat direction from the caster to its marks, or its facing when they stand together.
    static Vector3 K6Dir(Casting c)
    {
        var flat=new Vector3(c.Line.X,0,c.Line.Z);
        return flat.LengthSquared()>.25f?flat.Normalized():c.Facing.Normalized();
    }
    // The world point of a Workshop-frame point inside a turned, scaled stage.
    static Vector3 K6World(Vector3 at,float yaw,float scale,Vector3 local)=>
        at+new Vector3(local.X,local.Z,-local.Y).Rotated(Vector3.Up,yaw)*scale;
    // The widest spread of the marked line, for subjects that run along it.
    Vector3 K6Along(Casting c)
    {
        var widest=c.Marks.SelectMany(a=>c.Marks.Select(b=>Places[b]-Places[a])).MaxBy(d=>d.LengthSquared());
        widest.Y=0;
        if(widest.LengthSquared()<.5f)widest=K6Dir(c).Cross(Vector3.Up);
        return widest.Normalized();
    }
    static Piece K6Glass(Piece part,float alpha){part.Blend=Blend.Alpha;part.Alpha=alpha;part.FadeOut=.15f;return part;}
    // Loose bits thrown out in a ring from one point.
    static void K6Chips(Sculpt stage,string name,int count,Vector3 from,float reach,float height,float size,Color tint,Surface surface,float start,float life,float? glow=null)
    {
        for(int i=0;i<count;i++){
            float a=i*MathF.Tau/count+.4f;
            var chip=stage.Add($"{name} {i}",glow.HasValue?Shape.Sphere:Shape.BevelBlock,default,size*(1+.25f*(i%3)),size*(1+.2f*(i%2)),tint,surface,new(i*47,25,i*71),glow);
            Arc(chip,from,new Vector3(from.X+reach*MathF.Cos(a),from.Y+reach*MathF.Sin(a),.1f),height*(1+.2f*(i%3)),8);
            Brief(chip,start+.012f*i,life+.05f*(i%3));
            if(!glow.HasValue)chip.SwingDegrees=280;
            chip.Lavish=i>=(count+1)/2;
        }
    }
    // Venom landing on one foe: a stain, a film that turns, a splash, drops and fumes.
    void K6Venom(Casting c,int m,float moment)
    {
        Color main=c.Main,light=c.Light;
        var pool=c.Stage(moment,Places[m]);
        pool.Floor("Venom stain",new(0,0,.05f),2.6f,Rgb(.02f,.04f,.02f),Surface.Veil,.7f).Blend=Blend.Alpha;
        Brief(pool.Floor("Venom pool",new(0,0,.08f),2.4f,main*.6f,Surface.Stud,.5f),0,1,.3f);
        var film=pool.Floor("Venom film",new(0,0,.1f),2.6f,main,Surface.Web,.8f);
        Brief(film,0,.95f,.4f);film.SpinDegreesPerSecond=60;
        Brief(pool.Floor("Splash ring",new(0,0,.12f),3,light,Surface.Wave,.85f),0,.4f,.2f);
        Brief(pool.Light("Splash",new(0,0,1),2.4f,light,Surface.Starburst,.9f),-.02f,.24f,.3f);
        K6Chips(pool,"Venom drop",5,new(0,0,1),.85f,.5f,.13f,main,Surface.Plasma,0,.4f,.9f);
        for(int i=0;i<3;i++){
            var fume=pool.Light($"Fume {i}",new(.35f*MathF.Cos(i*2.1f),.35f*MathF.Sin(i*2.1f),.6f+.3f*i),1.7f,main,Surface.Smoke,.5f);
            Brief(fume,.06f+.07f*i,.8f,.5f);fume.Travel=SZ*.7f;fume.Lavish=i==2;
        }
        pool.Lasts(1.05f);
    }

    // ── Dune Scorpid · Scorpion venom · scorpion ─────────────────────────────
    // A great scorpion climbs out of the sand before the caster with its tail
    // arched over its back. The tail draws back, flicks, and a drop of venom
    // from the sting lands on every foe.
    float SculptDuneScorpid(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color chitin=Rgb(.56f,.4f,.2f),plate=Rgb(.36f,.24f,.12f),dark=Rgb(.16f,.1f,.06f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),T=hit-born,flick=T-.2f;
        c.Beats(formed:born+.55f,act:born+flick-.1f,settle:hit+.1f,end:hit+1.15f);
        var dir=K6Dir(c);
        const float size=1.25f;
        var spot=K9Open(c.Source+dir*2.9f,1.8f,dir);
        float yaw=Heading(dir);
        var s=c.Stage(born,spot,yaw,size);
        Ground(s,Vector3.Zero,3.4f,main,light,false,T+1.2f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*1.7f,Vector3.Zero,Vector3.Zero,-SZ*1.9f]);
        rise.PathAt.AddRange([.05f,.36f,T+.55f,T+.9f]);
        Piece R(Piece part)=>On(part,rise);
        R(s.Ovoid("Head shield",new(.6f,0,.5f),SX,1,1.05f,chitin,Surface.Plasma));
        R(s.Ovoid("Brow",new(.92f,0,.62f),SY,.3f,.7f,plate,Surface.Plasma));
        for(int i=0;i<4;i++)
            R(s.Ovoid($"Back plate {i}",new(.08f-.32f*i,0,.5f),SX,.98f-.09f*i,.56f,i%2==0?plate:chitin,Surface.Plasma)).StartAt=.02f*i;
        for(int side=-1;side<=1;side+=2){
            R(s.Light($"Eye {side}",new(1.04f,side*.18f,.72f),.3f,light,Surface.Spark,.95f));
            for(int i=0;i<4;i++){
                float x=.55f-.3f*i;
                var hip=new Vector3(x,side*.36f,.45f);
                var knee=new Vector3(x+.06f,side*1.02f,.82f);
                var foot=new Vector3(x+.14f-.08f*i,side*1.42f,.02f);
                R(s.Limb($"Thigh {side}/{i}",hip,knee,.14f,chitin,Surface.Plasma)).StartAt=.02f*i;
                R(s.Limb($"Shin {side}/{i}",knee,foot,.1f,plate,Surface.Plasma,kind:Shape.Cone)).StartAt=.02f*i;
                R(s.Ovoid($"Knee {side}/{i}",knee,SZ,.16f,.16f,plate,Surface.Plasma)).StartAt=.02f*i;
            }
            // A claw: arm, a fat hand, one fixed finger and one that opens toward the body.
            var shoulder=new Vector3(.9f,side*.34f,.5f);
            var elbow=new Vector3(1.42f,side*.82f,.56f);
            R(s.Limb($"Arm {side}",shoulder,elbow,.22f,chitin,Surface.Plasma));
            R(s.Ovoid($"Elbow {side}",elbow,SZ,.26f,.26f,plate,Surface.Plasma));
            R(s.Ovoid($"Claw {side}",new(1.78f,side*.84f,.56f),new(1,-side*.12f,0),.5f,.86f,chitin,Surface.Plasma));
            R(s.Limb($"Fixed finger {side}",new(2.05f,side*.96f,.56f),new(2.6f,side*.8f,.56f),.2f,plate,Surface.Plasma,kind:Shape.Cone));
            var knuckle=new Vector3(2.05f,side*.72f,.56f);
            var finger=R(s.Hub($"Finger {side}",knuckle));
            float wide=-side*30;
            finger.Hinge=SZ;
            finger.Turn.AddRange([(0,wide*.3f),(flick-.3f,wide*.3f),(flick-.08f,wide),(flick,0),(flick+.3f,wide*.3f)]);
            On(s.Limb($"Moving finger {side}",knuckle,new(2.58f,side*.72f,.56f),.18f,plate,Surface.Plasma,kind:Shape.Cone),finger);
        }
        // The tail rides one joint at its root: back for the wind-up, forward for the flick.
        Vector3[] tail=[new(-1,0,.55f),new(-1.45f,0,1.05f),new(-1.5f,0,1.7f),new(-1.2f,0,2.25f),new(-.65f,0,2.5f),new(-.1f,0,2.38f)];
        var whip=R(s.Hub("Tail",tail[0]));
        whip.Hinge=SY;
        whip.Turn.AddRange([(0,0),(flick-.3f,0),(flick-.08f,-16),(flick,22),(flick+.16f,6),(flick+.5f,0)]);
        for(int j=1;j<tail.Length;j++){
            On(s.Limb($"Tail {j}",tail[j-1],tail[j],.34f-.035f*j,j%2==0?plate:chitin,Surface.Plasma),whip).StartAt=.1f+.03f*j;
            On(s.Ovoid($"Tail joint {j}",tail[j],SZ,.36f-.035f*j,.36f-.035f*j,plate,Surface.Plasma),whip).StartAt=.1f+.03f*j;
        }
        var bulb=tail[^1];
        var sting=new Vector3(.38f,0,2);
        On(s.Ovoid("Bulb",bulb,new(1,0,-.3f),.46f,.6f,dark,Surface.Plasma),whip).FadeIn=.2f;
        var sac=On(s.Ovoid("Venom sac",bulb,new(1,0,-.3f),.54f,.68f,main,Surface.Plasma,.55f),whip);
        sac.FadeIn=.4f;sac.UvScroll=new(.2f,.1f);
        sac.Sizes.AddRange([(0,1),(flick-.3f,1),(flick-.08f,1.35f),(flick+.05f,.8f),(flick+.4f,1)]);
        On(s.Limb("Sting",bulb+new Vector3(.2f,0,-.1f),sting,.16f,dark,Surface.Runestone,kind:Shape.Cone),whip).FadeIn=.2f;
        var bead=On(s.Light("Sting bead",sting,.6f,light,Surface.Spark,.95f),whip);
        bead.FadeIn=.4f;
        bead.Sizes.AddRange([(0,.6f),(flick-.25f,.7f),(flick-.04f,1.8f),(flick+.04f,.3f),(flick+.4f,.6f)]);
        Brief(s.Streak("Lash",new(-.6f,0,2.6f),new(.9f,0,1.7f),.7f,light,.8f),flick-.04f,.22f,.5f);
        Brief(s.Light("Sand burst",new(0,0,.5f),3.4f,Rgb(.7f,.6f,.42f),Surface.Smoke,.5f),.05f,.7f,.4f).Travel=SZ*.6f;
        s.Lasts(T+1.2f);

        // One drop for each foe leaves the sting on the flick and lands on the hit.
        var shots=c.Stage(born,Vector3.Zero);
        var mouth=W(K6World(spot,yaw,size,sting));
        int n=0;
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*1.1f;
            var drop=shots.Hub($"Drop {m}",mouth);
            Arc(drop,mouth,chest,1.4f+.3f*(n%3),10);
            for(int k=0;k<=10;k++)drop.PathAt.Add(.2f*k/10f);
            drop.StartAt=flick;drop.Duration=.2f;drop.EndAtDuration=true;
            var venom=On(shots.Ovoid($"Venom {m}",mouth,SZ,.3f,.42f,main,Surface.Plasma,.9f),drop);
            venom.Duration=.2f;venom.EndAtDuration=true;venom.FadeOut=0;
            var glint=On(shots.Light($"Venom light {m}",mouth,1,light,Surface.Spark,.9f),drop);
            glint.Duration=.2f;glint.EndAtDuration=true;glint.FadeOut=0;
            K6Venom(c,m,hit);
            n++;
        }
        shots.Lasts(T+.1f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.35f,3);
        Quake(c,born+.05f,.05f,.3f);
        return born+flick;
    }

    // ── Plains Kodo · Prairie thunder · bull ─────────────────────────────────
    // The Workshop's Bloodhorn. A burning bull kindles in the lane, paws the
    // ground, then runs it to the enemy line, and two great horns gore up
    // through the floor as it arrives.
    float SculptPlainsKodo(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color hide=Rgb(.4f,.15f,.11f),soot=Rgb(.1f,.07f,.07f),brass=Rgb(1,.76f,.28f),ridge=Rgb(.42f,.31f,.22f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),run=hit-.45f-born,pass=hit-born;
        c.Beats(formed:born+.4f,act:born+run,settle:hit+.14f,end:hit+1.25f);
        var dir=K6Dir(c);
        const float size=1.15f;
        float yaw=Heading(dir);
        float far=Math.Max(5,new Vector3(c.Line.X,0,c.Line.Z).Length()/size);
        var s=c.Stage(born,c.Source,yaw,size);
        var home=new Vector3(3.1f,0,0);
        Vector3 P(float x,float y,float z)=>home+new Vector3(x,y,z+.04f);
        Ground(s,home,3.6f,main,light,false,pass+.45f);
        var stride=s.Hub("Stride",home);
        stride.Path.AddRange([home,home,new(far,0,0),new(far+3.8f,0,0)]);
        stride.PathAt.AddRange([0,run,pass,pass+.3f]);
        stride.GrowFrom=.25f;stride.Duration=.26f;
        // It lowers its head while it paws, then rocks with the gallop.
        stride.Animate=(part,t)=>part.Node.Position+=t<run?-SZ*(.08f*Mathf.SmoothStep(.15f,.35f,t)):
            new Vector3(.05f*MathF.Cos((t-run)*MathF.Tau*2.6f),0,.1f*MathF.Sin((t-run)*MathF.Tau*2.6f));
        Piece R(Piece part)=>On(part,stride);
        R(s.Ovoid("Barrel",P(-.35f,0,1.05f),SX,1.25f,2.3f,hide,Surface.Plasma));
        R(s.Ovoid("Hump",P(.45f,0,1.44f),new(.3f,0,1),1.12f,1.2f,hide,Surface.Plasma));
        R(s.Ovoid("Brisket",P(.58f,0,.95f),SZ,1.08f,1.14f,hide,Surface.Plasma));
        R(s.Ovoid("Haunch",P(-1.25f,0,1.1f),SZ,1.04f,1.12f,hide,Surface.Plasma));
        R(s.Ovoid("Furnace",P(-.35f,0,1.05f),SX,1.31f,2.37f,main,Surface.Plasma,.44f)).UvScroll=new(.34f,.12f);
        R(s.Ovoid("Banked coals",P(.45f,0,1.44f),new(.3f,0,1),1.18f,1.26f,light,Surface.Plasma,.3f)).UvScroll=new(-.21f,.16f);
        R(s.Limb("Neck",P(.72f,0,1.32f),P(1.3f,0,1.03f),.74f,hide,Surface.Plasma));
        R(s.Ovoid("Skull",P(1.47f,0,.99f),new(.8f,0,-.6f),.64f,.92f,hide,Surface.Plasma));
        R(s.Limb("Muzzle",P(1.62f,0,.87f),P(2.02f,0,.56f),.45f,hide,Surface.Plasma));
        R(s.Ovoid("Nose",P(2.03f,0,.54f),SZ,.42f,.4f,soot,Surface.Runestone));
        var ring=R(s.Add("Nose ring",Shape.Torus,P(2.1f,0,.4f),.3f,.3f,brass,Surface.Runestone,new(0,90,0)));
        ring.Thickness=.19f;ring.Segments=14;
        for(int side=-1;side<=1;side+=2){
            Vector3[] horn=[P(1.4f,side*.27f,1.22f),P(1.5f,side*.72f,1.39f),P(1.82f,side*.98f,1.63f),P(2.34f,side*.9f,1.8f)];
            for(int j=1;j<horn.Length;j++)
                R(s.Limb($"Horn {side}/{j}",horn[j-1],horn[j],.3f-.055f*j,Bone,Surface.Ivory,kind:j==3?Shape.Cone:Shape.Cylinder));
            R(s.Limb($"Hot tip {side}",horn[2],horn[3],.2f,light,Surface.Plasma,.72f,Shape.Cone));
            R(s.Light($"Horn light {side}",horn[3],.7f,light,Surface.Starburst,.95f));
            var eye=P(1.7f,side*.31f,1.1f);
            R(s.Light($"Eye {side}",eye,.5f,light,Surface.Spark,1));
            // Painted wakes show only while it runs.
            var hornWake=R(s.Streak($"Horn wake {side}",horn[3]-new Vector3(1.9f,0,-.06f),horn[3],.36f,main,.8f));
            hornWake.StartAt=run-.05f;hornWake.FadeIn=.1f;
            var eyeFire=R(s.Streak($"Eye fire {side}",eye-new Vector3(.95f,0,-.14f),eye,.24f,light,.85f));
            eyeFire.StartAt=run-.05f;eyeFire.FadeIn=.1f;
            R(s.Light($"Nostril {side}",P(2.14f,side*.12f,.53f),.36f,light,Surface.Spark,.9f));
            R(s.Streak($"Flank fire {side}",P(-1.9f,side*.34f,1.45f),P(.8f,side*.3f,1.72f),.56f,side<0?main:light,.7f));
            // The legs keep their pose and ride two out-of-phase loops, lifting on the reach.
            for(int pair=0;pair<2;pair++){
                var hip=P(pair==0?.78f:-1.22f,side*.4f,pair==0?1:1.05f);
                var leg=R(s.Hub($"Gait {side}/{pair}",hip));
                float phase=pair*MathF.PI+(side>0?.7f:0);
                bool paws=side<0&&pair==0;
                var rest=hip-home;
                leg.Animate=(part,t)=>{
                    if(t<run){
                        if(!paws||t<.35f)return;
                        float scrape=(t-.35f)*MathF.Tau*2.4f;
                        part.Node.Position=rest+new Vector3(.12f-.22f*MathF.Cos(scrape),0,.16f*Math.Max(0,MathF.Sin(scrape)));
                        return;
                    }
                    float beat=phase+(t-run)*MathF.Tau*2.6f;
                    part.Node.Position=rest+new Vector3(.42f*MathF.Cos(beat),0,.24f*Math.Max(0,-MathF.Sin(beat)));
                };
                var knee=hip+new Vector3(.1f,0,-.52f);
                On(s.Limb($"Thigh {side}/{pair}",hip,knee,.4f,hide,Surface.Plasma),leg);
                On(s.Limb($"Shank {side}/{pair}",knee,hip+new Vector3(0,0,-.9f),.2f,hide,Surface.Plasma),leg);
                On(s.Add($"Hoof {side}/{pair}",Shape.BevelBlock,hip+new Vector3(.05f,0,-.96f),.3f,.17f,soot,Surface.Runestone),leg);
            }
        }
        R(s.Streak("Mane",P(-2.3f,0,1.78f),P(1.05f,0,2),.74f,main,.86f));
        R(s.Limb("Tail",P(-1.72f,0,1.32f),P(-2.2f,0,1.76f),.13f,hide,Surface.Plasma));
        R(s.Limb("Tail end",P(-2.2f,0,1.76f),P(-2.58f,0,1.6f),.1f,hide,Surface.Plasma));
        var tuft=R(s.Streak("Tuft",P(-3.5f,0,1.46f),P(-2.5f,0,1.62f),.5f,light,.82f));
        tuft.StartAt=run-.05f;tuft.FadeIn=.1f;
        var shadow=R(s.Floor("Shadow",P(-.2f,0,0),3.5f,Rgb(.03f,.012f,.02f),Surface.Veil,.58f));
        shadow.Blend=Blend.Alpha;
        var heat=R(s.Floor("Scorched track",P(-.6f,0,.02f),3.3f,main,Surface.Wave,.46f));
        heat.Sparks=(light,30,1.4f,1.5f);
        for(int i=0;i<3;i++){
            var dust=R(s.Light($"Hoof dust {i}",P(-1.3f-.75f*i,i==1?.3f:-.26f,.3f+.12f*i),1.3f+.4f*i,main.Lerp(Rgb(.6f,.5f,.42f),.7f),Surface.Smoke,.5f));
            dust.StartAt=run+.08f*i;dust.FlashEvery=.25f;dust.FlashOn=.15f;
        }
        Brief(s.Light("Kindle",P(0,0,1.2f),5,light,Surface.Spark,.6f),0,.5f,.3f);
        Brief(s.Floor("Charge ring",P(.4f,0,.06f),6,light,Surface.Wave,.8f),run,.5f,.2f);
        s.Lasts(pass+.42f);

        // Gore: the floor breaks and a horn thrusts up either side of the line's centre.
        var gore=c.Stage(hit,c.Centre,yaw,Math.Clamp(c.Spread/3,.85f,1.25f));
        Fissures(gore,main,light);
        for(int side=-1;side<=1;side+=2){
            var root=new Vector3(0,side*1.12f,0);
            var hub=gore.Hub($"Horn {side}",root);
            // Thrust up from below while the pair rocks forward, stand, then sink.
            hub.Path.AddRange([root-SZ*3.9f-SX*.5f,root,root,root-SZ*4.1f]);
            hub.PathAt.AddRange([0,.17f,.74f,1.02f]);
            hub.Duration=.17f;hub.SwingDegrees=16;
            Vector3[] horn=[new(0,side*1.12f,-.25f),new(.08f,side*1.58f,1.05f),new(.25f,side*1.5f,2.2f),new(.55f,side*1.02f,3.1f),new(.98f,side*.4f,3.62f)];
            for(int j=1;j<horn.Length;j++){
                float width=.7f-.11f*j;
                On(gore.Limb($"Horn {side}/{j}",horn[j-1],horn[j],width,Bone,Surface.Ivory,kind:j==4?Shape.Cone:Shape.Cylinder),hub);
                if(j==4)continue;
                On(gore.Ovoid($"Knuckle {side}/{j}",horn[j],SZ,width-.06f,width-.06f,Bone,Surface.Ivory),hub);
                // Growth rings across the horn.
                var band=On(gore.Add($"Ridge {side}/{j}",Shape.Torus,horn[j-1].Lerp(horn[j],.55f),width+.06f,width+.06f,ridge,Surface.Runestone,Aim(horn[j]-horn[j-1])),hub);
                band.Thickness=.2f;band.Segments=14;
            }
            var mound=gore.Add($"Mound {side}",Shape.Cone,new(0,side*1.2f,.22f),1.7f,.7f,main*.45f,Surface.Plasma);
            mound.Segments=7;Sprout(mound,0,.14f,.3f);
            On(gore.Limb($"Hot tip {side}",horn[3],horn[4],.31f,light,Surface.Plasma,.75f,Shape.Cone),hub);
            On(gore.Light($"Point {side}",horn[4],1.5f,light,Surface.Starburst,1),hub);
            Brief(gore.Streak($"Rip {side}",new(.2f,side*1.3f,.1f),new(.8f,side*.7f,4.4f),1.3f,side<0?main:light,.9f),.02f,.4f,.5f);
        }
        gore.Lasts(1.25f);
        foreach(int m in c.Marks){
            var jolt=c.Stage(hit,Places[m],yaw);
            Brief(jolt.Light("Gored",new(0,0,1),2.6f,light,Surface.Starburst,.95f),-.02f,.26f,.3f);
            Brief(jolt.Floor("Jolt ring",new(0,0,.14f),3.2f,main,Surface.Wave,.85f),0,.45f,.15f).Lavish=true;
            K6Chips(jolt,"Clod",4,new(0,0,.3f),1.2f,.9f,.2f,main*.55f,Surface.Plasma,0,.45f);
            jolt.Lasts(.6f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.5f,6);
        Scatter(fx,c.Pal,Up*.2f,0,.9f,44,true);
        Quake(c,born+.05f,.05f,.25f);Quake(c,born+run,.08f,.45f);
        return born+run;
    }

    // ── Thunder Lizard · Walking storm · weathervane ─────────────────────────
    // A tall iron weathervane rises beside the caster with a lizard riding its
    // arrow. The vane spins faster as the charge builds and throws a bolt to
    // every foe on the hit.
    float SculptThunderLizard(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.2f,.21f,.24f),brass=Rgb(.78f,.6f,.24f),copper=Rgb(.3f,.56f,.46f),white=Colors.White.Lerp(light,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),T=hit-born;
        c.Beats(formed:born+.45f,act:hit-.12f,settle:hit+.1f,end:hit+1.1f);
        var dir=K6Dir(c);
        const float size=1.1f;
        var spot=K9Open(c.Source+dir*2.5f,1.8f,dir);
        float yaw=Heading(dir);
        var s=c.Stage(born,spot,yaw,size);
        Ground(s,Vector3.Zero,2.4f,main,light,false,T+1.15f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*4.6f,Vector3.Zero,Vector3.Zero,-SZ*4.8f]);
        rise.PathAt.AddRange([.03f,.36f,T+.5f,T+.88f]);
        Piece R(Piece part)=>On(part,rise);
        var foot=R(s.Add("Footing",Shape.Cylinder,new(0,0,.12f),1,.24f,iron,Surface.Runestone));
        foot.Segments=20;
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.4f;
            R(s.Limb($"Brace {i}",new(.42f*MathF.Cos(a),.42f*MathF.Sin(a),.2f),new(0,0,.95f),.07f,iron,Surface.Runestone)).StartAt=.02f*i;
        }
        R(s.Limb("Post",new(0,0,.2f),new(0,0,3),.14f,iron,Surface.Runestone));
        for(int i=0;i<2;i++){
            var collar=R(s.Add($"Collar {i}",Shape.Torus,new(0,0,.95f+1.25f*i),.3f,.3f,brass,Surface.Runestone));
            collar.Thickness=.32f;collar.Segments=14;
        }
        // The compass: two crossed rods with a block at each point.
        R(s.Limb("Rod east",new(-.82f,0,2.3f),new(.82f,0,2.3f),.07f,iron,Surface.Runestone));
        R(s.Limb("Rod north",new(0,-.82f,2.3f),new(0,.82f,2.3f),.07f,iron,Surface.Runestone));
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4;
            var at=new Vector3(.94f*MathF.Cos(a),.94f*MathF.Sin(a),2.3f);
            R(s.Add($"Letter {i}",Shape.BevelBlock,at,.28f,.28f,brass,Surface.Runestone,new(0,0,i*90))).StartAt=.1f+.03f*i;
            var rune=R(s.Add($"Letter mark {i}",Shape.BevelBlock,at,.3f,.3f,light,Surface.ThunderSigil,new(0,0,i*90),.8f));
            rune.StartAt=.3f+.03f*i;rune.Lavish=i%2==1;
        }
        R(s.Ovoid("Ball",new(0,0,2.75f),SZ,.3f,.3f,brass,Surface.Runestone));
        R(s.Limb("Spindle",new(0,0,2.9f),new(0,0,3.2f),.07f,iron,Surface.Runestone));
        // The vane turns on the spindle: slowly at first, a blur by the hit, then winds down.
        var top=new Vector3(0,0,3.15f);
        var vane=R(s.Hub("Vane",top));
        // A whole number of turns by the hit leaves the arrow pointing at the enemy line.
        float turns=MathF.Max(2,MathF.Round(2.4f*T)),rate=.4f+3*(turns-.4f*T)/T;
        float Spin(float t){
            if(t<=T)return MathF.Tau*(.4f*t+(turns-.4f*T)*t*t*t/(T*T*T));
            float over=Math.Min(t-T,.65f);
            return MathF.Tau*(turns+rate*over-rate/1.3f*over*over);
        }
        vane.Animate=(part,t)=>part.Node.Basis=new Basis(SZ,Spin(t));
        Piece V(Piece part)=>On(part,vane);
        V(s.Limb("Shaft",new(-1,0,3.15f),new(1,0,3.15f),.07f,iron,Surface.Runestone));
        V(s.Limb("Arrowhead",new(1,0,3.15f),new(1.46f,0,3.15f),.3f,brass,Surface.Runestone,kind:Shape.Cone));
        for(int side=-1;side<=1;side+=2)
            V(s.Limb($"Fletch {side}",new(-.75f,0,3.15f),new(-1.22f,0,3.15f+side*.3f),.13f,brass,Surface.Runestone,kind:Shape.Cone));
        // The lizard stands on the shaft, nose to the arrowhead, plates along its back.
        V(s.Ovoid("Lizard",new(0,0,3.5f),SX,.3f,1.05f,copper,Surface.Plasma));
        V(s.Ovoid("Lizard head",new(.62f,0,3.57f),SX,.25f,.42f,copper,Surface.Plasma));
        V(s.Limb("Lizard horn",new(.78f,0,3.62f),new(.92f,0,3.82f),.09f,brass,Surface.Runestone,kind:Shape.Cone));
        V(s.Limb("Lizard tail",new(-.45f,0,3.5f),new(-1.12f,0,3.74f),.17f,copper,Surface.Plasma,kind:Shape.Cone));
        for(int i=0;i<4;i++)
            V(s.Limb($"Back plate {i}",new(.32f-.24f*i,0,3.62f),new(.26f-.24f*i,0,3.94f-.04f*i),.15f,brass,Surface.Runestone,kind:Shape.Cone)).Segments=6;
        for(int side=-1;side<=1;side+=2)
            for(int pair=0;pair<2;pair++)
                V(s.Limb($"Lizard leg {side}/{pair}",new(pair==0?.3f:-.3f,side*.09f,3.42f),new(pair==0?.34f:-.34f,side*.11f,3.18f),.07f,copper,Surface.Plasma));
        V(s.Light("Lizard eye",new(.72f,0,3.64f),.24f,light,Surface.Spark,.95f));
        var charge=V(s.Light("Charge",new(1.46f,0,3.15f),.8f,light,Surface.Spark,.95f));
        charge.FadeIn=.3f;
        charge.Sizes.AddRange([(0,.4f),(T*.5f,.8f),(T-.1f,1.6f),(T,3.2f),(T+.12f,.6f),(T+.5f,.4f)]);
        // Static crawls up the post while the charge builds.
        for(int i=0;i<3;i++){
            float a=i*2.1f;
            var crawl=R(s.Streak($"Static {i}",new(.14f*MathF.Cos(a),.14f*MathF.Sin(a),.4f+.7f*i),new(.2f*MathF.Cos(a+1),.2f*MathF.Sin(a+1),1.5f+.7f*i),.3f,light,.85f));
            crawl.StartAt=.45f+.05f*i;crawl.FlashEvery=.16f-.03f*i;crawl.FlashOn=.06f;crawl.JitterDegrees=22;crawl.Lavish=i==1;
        }
        var corona=R(s.Light("Storm crown",top,2.2f,main,Surface.Corona,.7f));
        corona.FadeIn=.4f;
        corona.Sizes.AddRange([(0,.5f),(T-.12f,1.2f),(T,2.2f),(T+.3f,.8f)]);
        var arrow=new Vector3(1.46f,0,3.15f);
        Brief(s.Light("Discharge",arrow,6,white,Surface.Starburst,1),T-.03f,.3f,.3f);
        Brief(s.Floor("Earthing",new(0,0,.12f),4,light,Surface.Wave,.8f),T,.45f,.15f);
        s.Lasts(T+1.15f);

        // The bolts: a thick twisted stroke and a white core to each foe, with a fork that jumps.
        var bolts=c.Stage(born,Vector3.Zero);
        var crown=W(K6World(spot,yaw,size,arrow));
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*1.1f;
            Brief(bolts.Streak($"Bolt {m}",crown,chest,1.1f,main,.95f,Surface.Helix),T-.03f,.3f,.6f);
            Brief(bolts.Streak($"Bolt core {m}",crown,chest,.4f,white,1),T-.03f,.22f,.6f);
            var fork=bolts.Streak($"Fork {m}",crown.Lerp(chest,.35f)+SZ*.5f,chest+new Vector3(.3f,.2f,.6f),.5f,light,.9f);
            Brief(fork,T,.24f);fork.FlashEvery=.08f;fork.FlashOn=.045f;fork.JitterDegrees=18;fork.Lavish=true;
            var struck=c.Stage(hit,Places[m]);
            struck.Floor("Scorch",new(0,0,.05f),2.4f,Rgb(.03f,.02f,.03f),Surface.Veil,.7f).Blend=Blend.Alpha;
            Brief(struck.Floor("Ground strike",new(0,0,.09f),2.8f,light,Surface.Fracture,.95f),0,.7f);
            Brief(struck.Floor("Strike ring",new(0,0,.13f),3.4f,main,Surface.Wave,.85f),0,.45f,.15f);
            Brief(struck.Light("Struck",new(0,0,1.1f),3,white,Surface.Starburst,1),-.02f,.26f,.3f);
            K6Chips(struck,"Arc spark",4,new(0,0,1),.9f,.5f,.1f,light,Surface.Plasma,0,.34f,.95f);
            for(int i=0;i<2;i++){
                var crackle=struck.Streak($"Crackle {i}",new(-.3f+.6f*i,.2f-.4f*i,.2f),new(.25f-.5f*i,-.2f+.4f*i,1.7f),.34f,light,.85f);
                Brief(crackle,.08f+.1f*i,.3f);crackle.FlashEvery=.07f;crackle.FlashOn=.04f;crackle.Lavish=i==1;
            }
            struck.Lasts(.8f);
        }
        bolts.Lasts(T+.4f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.4f,5);
        Scatter(fx,c.Pal,Up,0,.6f,26);
        Quake(c,born+.03f,.05f,.3f);
        return hit-.05f;
    }

    // ── Spineback · Spinal ridge · spines ────────────────────────────────────
    // As the spineback's blow lands, a ridge of amber dorsal plates tears up
    // through the floor along the whole enemy line, tallest in the middle.
    // A second, lower row breaks through beside it for the second hit.
    float SculptSpineback(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color amber=Rgb(.66f,.42f,.15f),horn=Rgb(.42f,.26f,.1f),tip=Rgb(.86f,.7f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.45f),T=hit-born;
        c.Beats(formed:hit-.2f,act:hit-.06f,settle:hit+.3f,end:hit+1.25f);
        var along=K6Along(c);
        float reach=Math.Max(2.4f,c.Spread*.95f);
        float yaw=Heading(along);
        var s=c.Stage(born,c.Centre,yaw);
        Ground(s,Vector3.Zero,reach*1.5f,main,light,false,T+1.25f);
        Brief(s.Streak("Rift",new(-reach-.6f,0,.14f),new(reach+.6f,0,.14f),1,light,.9f),0,T+.25f,.3f);
        const int half=5;
        for(int i=-half;i<=half;i++){
            float x=i*reach/half,rank=1-.55f*Math.Abs(i)/half;
            float tall=2.7f*rank+.18f*(Math.Abs(i*7+11)%3),lean=.12f*(Math.Abs(i*5+7)%3-1);
            float at=T+.014f*Math.Abs(i);
            var hub=s.Hub($"Spine {i}",new(x,0,0));
            hub.Path.AddRange([new Vector3(x,0,-tall-.9f),new(x,0,0),new(x,0,0),new(x,0,-tall-1.1f)]);
            hub.PathAt.AddRange([at-.02f,at+.09f,T+.74f,T+1]);
            On(s.Add($"Plate {i}",Shape.FacetedBlade,new(x+lean*.5f,0,tall*.5f-.2f),.95f*rank+.3f,tall+.5f,i%2==0?amber:horn,Surface.Runestone),hub);
            On(s.Add($"Plate glow {i}",Shape.FacetedBlade,new(x+lean*.5f,0,tall*.5f-.2f),1.05f*rank+.34f,tall+.56f,main,Surface.Plasma,default,.32f),hub);
            On(s.Limb($"Point {i}",new(x+lean*.6f,0,tall*.62f),new(x+lean,0,tall+.45f),.34f*rank+.12f,tip,Surface.Ivory,kind:Shape.Cone),hub).Segments=6;
            for(int side=-1;side<=1;side+=2){
                var thorn=On(s.Limb($"Thorn {i}/{side}",new(x,side*.18f,-.2f),new(x+.1f,side*(.5f+.2f*rank),tall*.48f),.34f,horn,Surface.Runestone,kind:Shape.Cone),hub);
                thorn.Segments=6;thorn.Lavish=Math.Abs(i)%2==1;
            }
            On(s.Light($"Root light {i}",new(x,0,.3f),1.3f,light,Surface.Spark,.7f),hub).Lavish=Math.Abs(i)%2==1;
            Brief(s.Light($"Break {i}",new(x,0,.7f),1.8f+rank,light,Surface.Starburst,.9f),at-.01f,.2f,.3f).Lavish=Math.Abs(i)%2==1;
            var dust=s.Light($"Spine dust {i}",new(x,.3f,.4f),1.6f+rank,Rgb(.52f,.45f,.38f),Surface.Smoke,.45f);
            Brief(dust,at,.8f,.5f);dust.Travel=SZ*.9f;dust.Lavish=Math.Abs(i)%2==0;
        }
        // The second row is lower and stands off on the side away from the caster.
        float off=K6World(Vector3.Zero,yaw,1,SY).Dot(K6Dir(c))>=0?.9f:-.9f;
        for(int j=-3;j<=3;j++){
            float x=(j+.5f)*reach/3.8f,rank=1-.5f*Math.Abs(j)/3f,tall=1.5f*rank+.3f;
            float at=T+.2f+.014f*Math.Abs(j);
            var hub=s.Hub($"Second spine {j}",new(x,off,0));
            hub.Path.AddRange([new Vector3(x,off,-tall-.8f),new(x,off,0),new(x,off,0),new(x,off,-tall-1)]);
            hub.PathAt.AddRange([at-.02f,at+.08f,T+.78f,T+1.02f]);
            On(s.Add($"Second plate {j}",Shape.FacetedBlade,new(x,off,tall*.5f-.2f),.7f*rank+.26f,tall+.5f,j%2==0?horn:amber,Surface.Runestone),hub);
            On(s.Limb($"Second point {j}",new(x,off,tall*.6f),new(x+.06f,off,tall+.4f),.26f*rank+.1f,tip,Surface.Ivory,kind:Shape.Cone),hub).Segments=6;
            On(s.Add($"Second glow {j}",Shape.FacetedBlade,new(x,off,tall*.5f-.2f),.78f*rank+.3f,tall+.56f,main,Surface.Plasma,default,.3f),hub).Lavish=Math.Abs(j)%2==1;
        }
        Brief(s.Floor("Molten rift",new(0,0,.1f),reach*2.5f,light,Surface.Fracture,1),T,.7f);
        Brief(s.Floor("Shock",new(0,0,.15f),reach*2.9f,main,Surface.Wave,.95f),T,.6f,.1f);
        Brief(s.Floor("Second shock",new(0,off,.17f),reach*2.4f,light,Surface.Wave,.8f),T+.2f,.6f,.1f).Lavish=true;
        Brief(s.Light("Upheaval",new(0,0,1.2f),reach*1.6f+2,light,Surface.Starburst,1),T-.02f,.32f,.3f);
        K6Chips(s,"Shard",8,new(0,0,.4f),reach*.7f+.8f,1.3f,.24f,horn,Surface.Runestone,T,.55f);
        s.Lasts(T+1.25f);
        foreach(int m in c.Marks){
            var thrown=c.Stage(hit,Places[m],yaw);
            Brief(thrown.Light("Impaled",new(0,0,1),2.6f,light,Surface.Starburst,.95f),-.02f,.26f,.3f);
            Brief(thrown.Light("Second blow",new(0,.4f,.9f),2.2f,light,Surface.Starburst,.9f),.2f,.24f,.3f);
            Brief(thrown.Floor("Thrown ring",new(0,0,.14f),3,main,Surface.Wave,.85f),0,.45f,.15f).Lavish=true;
            K6Chips(thrown,"Splinter",4,new(0,0,.4f),1.1f,.9f,.16f,tip,Surface.Ivory,0,.45f);
            thrown.Lasts(.65f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.2f,0,.9f,48,true);
        Quake(c,born,.07f,Math.Max(.1f,T));
        return hit;
    }

    // ── Alchemist Slime · Vitriol · flask ────────────────────────────────────
    // A giant retort on an iron ring stand rises beside the caster over its
    // burner. The brew boils, the retort tips forward and a sheet of glowing
    // acid runs across the floor and eats at every foe.
    float SculptAlchemistSlime(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.2f,.2f,.22f),brass=Rgb(.7f,.52f,.22f),glass=Rgb(.78f,.92f,.88f),cork=Rgb(.5f,.36f,.22f),fire=Rgb(1,.62f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),T=hit-born,pour=T-.3f;
        c.Beats(formed:born+.5f,act:born+pour,settle:hit+.1f,end:hit+1.15f);
        var dir=K6Dir(c);
        const float size=1.25f;
        var spot=K9Open(c.Source+dir*2.6f,1.8f,dir);
        float yaw=Heading(dir);
        float lane=Math.Max(3,(new Vector3(c.Line.X,0,c.Line.Z).Length()-2.6f)/size);
        var s=c.Stage(born,spot,yaw,size);
        Ground(s,Vector3.Zero,2.8f,main,light,false,T+1.15f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*3.4f,Vector3.Zero,Vector3.Zero,-SZ*3.6f]);
        rise.PathAt.AddRange([.03f,.36f,T+.62f,T+.92f]);
        Piece R(Piece part)=>On(part,rise);
        var plateBase=R(s.Add("Base plate",Shape.Cylinder,new(0,0,.06f),1.6f,.1f,iron,Surface.Runestone));
        plateBase.Segments=20;
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.5f;
            R(s.Limb($"Leg {i}",new(.72f*MathF.Cos(a),.72f*MathF.Sin(a),.08f),new(.52f*MathF.Cos(a),.52f*MathF.Sin(a),1.15f),.08f,iron,Surface.Runestone)).StartAt=.03f*i;
            R(s.Ovoid($"Leg foot {i}",new(.72f*MathF.Cos(a),.72f*MathF.Sin(a),.12f),SZ,.18f,.12f,iron,Surface.Runestone)).StartAt=.03f*i;
        }
        var cradle=R(s.Add("Ring",Shape.Torus,new(0,0,1.15f),1.06f,1.06f,iron,Surface.Runestone));
        cradle.Thickness=.09f;cradle.Segments=24;
        // The burner and its flame keep their own colour.
        R(s.Add("Burner",Shape.Cylinder,new(0,0,.32f),.34f,.44f,brass,Surface.Runestone)).Segments=12;
        var collar=R(s.Add("Burner collar",Shape.Torus,new(0,0,.52f),.36f,.36f,brass,Surface.Runestone));
        collar.Thickness=.2f;collar.Segments=12;
        var flame=R(s.Light("Flame",new(0,0,.86f),.8f,fire,Surface.Flame,.95f));
        flame.StartAt=.3f;flame.FlashEvery=.11f;flame.FlashOn=.09f;
        R(s.Light("Flame heart",new(0,0,.7f),.5f,Colors.White.Lerp(fire,.4f),Surface.Spark,.9f)).StartAt=.3f;
        // The retort rides one joint at the ring and tips its long neck to the floor ahead.
        var tilt=R(s.Hub("Tilt",new(0,0,1.15f)));
        tilt.Hinge=SY;
        tilt.Turn.AddRange([(0,0),(pour-.02f,0),(pour+.2f,42),(T+.4f,42),(T+.6f,0)]);
        Piece F(Piece part)=>On(part,tilt);
        var belly=F(s.Ovoid("Belly",new(0,0,1.75f),SZ,1.25f,1.2f,glass,Surface.Plain));
        K6Glass(belly,.32f);belly.Segments=24;
        var brew=F(s.Ovoid("Brew",new(0,0,1.62f),SZ,1.06f,.82f,main,Surface.Plasma,.7f));
        brew.UvScroll=new(.1f,.25f);
        brew.Sizes.AddRange([(0,.9f),(pour-.3f,1),(pour,1.12f),(pour+.25f,.6f),(T+.5f,.5f)]);
        var heart=F(s.Light("Brew light",new(0,0,1.7f),1.7f,light,Surface.Corona,.7f));
        heart.FadeIn=.4f;
        heart.Sizes.AddRange([(0,.7f),(pour,1.3f),(pour+.3f,.6f)]);
        var throat=new Vector3(.36f,0,2.2f);
        var bend=new Vector3(1.2f,0,2.7f);
        var lip=new Vector3(1.9f,0,2.35f);
        K6Glass(F(s.Limb("Neck",throat,bend,.34f,glass,Surface.Plain)),.34f);
        K6Glass(F(s.Limb("Spout",bend,lip,.24f,glass,Surface.Plain,kind:Shape.Cone)),.34f);
        K6Glass(F(s.Ovoid("Elbow",bend,SZ,.36f,.36f,glass,Surface.Plain)),.34f);
        var rim=F(s.Add("Neck collar",Shape.Torus,new(.3f,0,2.16f),.44f,.44f,brass,Surface.Runestone,Aim(bend-throat)));
        rim.Thickness=.18f;rim.Segments=14;
        F(s.Add("Cork",Shape.Cylinder,new(-.1f,0,2.42f),.3f,.24f,cork,Surface.Bark)).Segments=10;
        K6Glass(F(s.Limb("Stopper neck",new(-.06f,0,2.26f),new(-.1f,0,2.36f),.26f,glass,Surface.Plain)),.34f);
        F(s.Light("Sheen",new(-.34f,-.3f,2.02f),.5f,Colors.White,Surface.Spark,.8f));
        var band=F(s.Add("Fill line",Shape.Torus,new(0,0,1.86f),1.04f,1.04f,light,Surface.Plain,default,.5f));
        band.Thickness=.03f;band.Segments=24;
        // Bubbles climb through the brew, faster as it comes to the boil.
        for(int i=0;i<7;i++){
            float a=i*2.4f,start=.4f+(pour-.4f)*i/7f;
            var bubble=F(s.Add($"Bubble {i}",Shape.Sphere,new(.3f*MathF.Cos(a),.3f*MathF.Sin(a),1.36f),.12f+.03f*(i%3),.12f+.03f*(i%3),light,Surface.Plain,default,.8f));
            Brief(bubble,start,.3f,.5f);bubble.Travel=SZ*.55f;bubble.Lavish=i%2==1;
        }
        for(int i=0;i<3;i++){
            var steam=s.Light($"Steam {i}",lip+SZ*.1f,1.1f+.2f*i,main.Lerp(Colors.White,.5f),Surface.Smoke,.45f);
            Brief(steam,.55f+.14f*i,.7f,.5f);steam.Travel=new Vector3(.3f,0,.9f);steam.Lavish=i==1;
        }
        // The pour: a stream off the lip, then a sheet that runs the lane to the line.
        // Tipped, the lip hangs about (2.2, 0, .8) and the brew falls to the floor below it.
        var mouth=new Vector3(2.3f,0,.1f);
        Brief(s.Streak("Stream",new(2.2f,0,.85f),mouth,.5f,light,.95f),pour+.12f,T-pour+.2f,.4f);
        Brief(s.Light("Hiss",mouth+SZ*.3f,2,light,Surface.Starburst,.8f),pour+.16f,.3f,.3f);
        var sheet=s.Streak("Acid sheet",mouth,new(lane,0,.1f),2.2f,main,.9f);
        Brief(sheet,pour+.14f,T-pour+.45f,.2f);sheet.FadeIn=.12f;
        var front=s.Floor("Acid front",mouth,2.4f,light,Surface.Stud,.6f);
        front.Path.AddRange([mouth,new(lane,0,.1f)]);front.PathAt.AddRange([0,T-pour-.16f]);
        Brief(front,pour+.16f,T-pour-.1f,.3f);
        for(int i=0;i<4;i++){
            var sizzle=s.Light($"Sizzle {i}",new(2.5f+(lane-2.5f)*(i+.5f)/4f,.3f-.2f*(i%3),.4f),1.5f,main,Surface.Smoke,.5f);
            Brief(sizzle,pour+.2f+.05f*i,.7f,.5f);sizzle.Travel=SZ*.8f;sizzle.Lavish=i%2==1;
        }
        s.Lasts(T+1.15f);

        // Where the sheet ends it spreads under the whole line.
        var spill=c.Stage(hit,c.Centre,yaw);
        spill.Floor("Etched floor",new(0,0,.05f),c.Spread*2.5f,Rgb(.02f,.04f,.02f),Surface.Veil,.75f).Blend=Blend.Alpha;
        Brief(spill.Floor("Acid pool",new(0,0,.08f),c.Spread*2.3f,main*.6f,Surface.Stud,.5f),-.05f,1.05f,.3f);
        var seethe=spill.Floor("Seethe",new(0,0,.1f),c.Spread*2.5f,light,Surface.Accretion,.7f);
        Brief(seethe,-.03f,1,.4f);seethe.SpinDegreesPerSecond=-50;
        Brief(spill.Floor("Spill ring",new(0,0,.13f),c.Spread*2.9f,main,Surface.Wave,.85f),0,.5f,.15f);
        spill.Lasts(1.1f);
        foreach(int m in c.Marks)K6Venom(c,m,hit);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.6f,0,.35f,3);
        Quake(c,born+.03f,.05f,.3f);
        return born+pour;
    }

    // ── Hive Grub · Hatch · brood eggs ───────────────────────────────────────
    // A clutch of amber eggs pushes up through slime before the enemy line,
    // each with a dark curled shape inside. They pulse, burst together, and
    // the grubs that tumble out spatter venom over every foe.
    float SculptHiveGrub(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color amber=Rgb(.95f,.68f,.28f),resin=Rgb(.6f,.38f,.14f),larva=Rgb(.84f,.78f,.6f),dark=Rgb(.2f,.12f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.15f),T=hit-born,burst=T-.18f,pulse=burst*.6f;
        c.Beats(formed:born+.5f,act:born+burst-.14f,settle:hit+.1f,end:hit+1.15f);
        var dir=K6Dir(c);
        const float size=1.15f;
        var spot=c.Centre-dir*1.3f;
        float yaw=Heading(dir);
        var s=c.Stage(born,spot,yaw,size);
        Ground(s,Vector3.Zero,3,main,light,true,T+1.15f);
        (float X,float Y,float S)[] clutch=[(0,0,1),(.72f,.36f,.8f),(-.62f,.5f,.86f),(.46f,-.62f,.76f),(-.5f,-.56f,.9f),(-.04f,.96f,.7f)];
        var tops=new List<Vector3>();
        for(int i=0;i<clutch.Length;i++){
            var egg=clutch[i];
            float tall=.95f*egg.S,wide=.72f*egg.S,late=.04f*i;
            var foot=new Vector3(egg.X,egg.Y,0);
            var middle=foot+SZ*(tall*.5f+.05f);
            tops.Add(foot+SZ*(tall*.8f));
            var hub=s.Hub($"Egg {i}",foot);
            hub.Path.AddRange([foot-SZ*(tall+.3f),foot,foot,foot-SZ*(tall+.4f)]);
            hub.PathAt.AddRange([late,.3f+late,T+.55f,T+.9f]);
            hub.Sizes.AddRange([(0,1),(pulse-.1f,1),(pulse,1.1f),(pulse+.12f,1),(burst-.14f,1),(burst-.02f,1.16f),(burst+.05f,1)]);
            // Whole until the burst: a clear shell, a sheen, the curled grub and its glow.
            var shell=On(s.Ovoid($"Shell {i}",middle,SZ,wide,tall,amber,Surface.Plain),hub);
            K6Glass(shell,.42f);shell.EndAtDuration=true;shell.Duration=burst;shell.FadeOut=0;
            var sheen=On(s.Ovoid($"Sheen {i}",middle,SZ,wide*1.04f,tall*1.03f,main,Surface.Plasma,.24f),hub);
            sheen.EndAtDuration=true;sheen.Duration=burst;sheen.FadeOut=0;sheen.UvScroll=new(.06f,.1f);
            for(int k=0;k<3;k++){
                var curl=On(s.Ovoid($"Curl {i}/{k}",middle+new Vector3(.1f*MathF.Cos(k*1.9f)*egg.S,0,(.14f-.14f*k)*egg.S),SX,.2f*egg.S,.3f*egg.S,dark,Surface.Runestone),hub);
                curl.EndAtDuration=true;curl.Duration=burst;curl.FadeOut=0;
            }
            var core=On(s.Light($"Egg light {i}",middle,.95f*egg.S,light,Surface.Spark,.8f),hub);
            core.EndAtDuration=true;core.Duration=burst;core.FadeOut=0;
            core.Sizes.AddRange([(0,.6f),(pulse-.1f,.7f),(pulse,1.4f),(pulse+.12f,.8f),(burst-.14f,.9f),(burst-.01f,2)]);
            // What is left: the lower cup, sunk with the clutch.
            var cup=On(s.Ovoid($"Cup {i}",foot+SZ*(.14f*egg.S),SZ,wide*.98f,.32f*egg.S,resin,Surface.Plain),hub);
            K6Glass(cup,.55f);
            On(s.Add($"Rim {i}",Shape.Torus,foot+SZ*(.24f*egg.S),wide*.9f,wide*.9f,resin,Surface.Runestone),hub).Thickness=.1f;
            Brief(s.Light($"Burst {i}",middle,2.1f*egg.S,light,Surface.Starburst,.95f),burst-.02f,.24f,.3f).Lavish=i%2==1;
            for(int k=0;k<3;k++){
                float a=k*2.1f+i;
                var shard=s.Ovoid($"Shell shard {i}/{k}",middle,SX,.2f*egg.S,.34f*egg.S,amber,Surface.Plain);
                K6Glass(shard,.5f);
                Arc(shard,middle,foot+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.08f),.6f,8);
                Brief(shard,burst+.01f*k,.42f);shard.SwingDegrees=260;shard.Lavish=k>0;
            }
            // The grub hops out, lands, wriggles away and burrows when the clutch sinks.
            var den=foot+SZ*.3f;
            var grub=s.Hub($"Grub {i}",den);
            float crawl=T+.85f-burst,heading=i==0?.6f:MathF.Atan2(egg.Y,egg.X),girth=egg.S,wave=i*1.3f;
            grub.StartAt=burst;grub.Duration=crawl;grub.EndAtDuration=true;grub.Lavish=i%2==1;
            grub.Animate=(part,t)=>{
                float hop=Math.Min(1,t/.22f),sink=Math.Max(0,t-(crawl-.3f));
                part.Node.Position=den+new Vector3(MathF.Cos(heading),MathF.Sin(heading),0)*(.25f+.7f*hop+.25f*t)
                    +SZ*(2*hop*(1-hop)-.18f*hop-1.6f*sink);
                part.Node.Basis=new Basis(SZ,heading+.35f*MathF.Sin(t*14+wave)).Scaled(Vector3.One*girth);
            };
            for(int k=0;k<4;k++)
                On(s.Ovoid($"Grub ring {i}/{k}",den+SX*(.16f-.14f*k),SX,.25f-.025f*k,.2f,k%2==0?larva:larva*.86f,Surface.Ivory),grub).Lavish=i%2==1;
            On(s.Ovoid($"Grub head {i}",den+SX*.3f,SX,.19f,.2f,dark,Surface.Runestone),grub).Lavish=i%2==1;
            for(int side=-1;side<=1;side+=2)
                On(s.Limb($"Mandible {i}/{side}",den+new Vector3(.36f,side*.05f,0),den+new Vector3(.48f,side*.02f,-.02f),.06f,resin,Surface.Runestone,kind:Shape.Cone),grub).Lavish=true;
        }
        Brief(s.Floor("Slime splash",new(0,0,.12f),4.4f,light,Surface.Wave,.85f),burst,.5f,.15f);
        K6Chips(s,"Slime",6,new(0,0,.5f),1.5f,.8f,.14f,main,Surface.Plasma,burst,.45f,.9f);
        for(int i=0;i<3;i++){
            var reek=s.Light($"Reek {i}",new(.5f*MathF.Cos(i*2.1f),.5f*MathF.Sin(i*2.1f),.7f),2,main,Surface.Smoke,.45f);
            Brief(reek,burst+.05f*i,.9f,.5f);reek.Travel=SZ*.9f;reek.Lavish=i==1;
        }
        s.Lasts(T+1.15f);

        // A gob of venom leaves the clutch for each foe as it bursts and lands on the hit.
        var gobs=c.Stage(born,Vector3.Zero);
        int n=0;
        foreach(int m in c.Marks){
            var from=W(K6World(spot,yaw,size,tops[n%tops.Count]));
            var chest=W(Places[m])+SZ*1.05f;
            var gob=gobs.Hub($"Gob {m}",from);
            Arc(gob,from,chest,1.1f+.25f*(n%3),10);
            for(int k=0;k<=10;k++)gob.PathAt.Add(.18f*k/10f);
            gob.StartAt=burst;gob.Duration=.18f;gob.EndAtDuration=true;
            var blob=On(gobs.Ovoid($"Gob body {m}",from,SZ,.3f,.4f,main,Surface.Plasma,.9f),gob);
            blob.Duration=.18f;blob.EndAtDuration=true;blob.FadeOut=0;
            var shine=On(gobs.Light($"Gob light {m}",from,.9f,light,Surface.Spark,.9f),gob);
            shine.Duration=.18f;shine.EndAtDuration=true;shine.FadeOut=0;
            K6Venom(c,m,hit);
            n++;
        }
        gobs.Lasts(T+.1f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.6f,0,.35f,3);
        Quake(c,born+.04f,.04f,.3f);
        return born+burst;
    }

    // ── Tunnel Worm · Deep breach · worm ─────────────────────────────────────
    // The ground swells before the enemy line and a giant ringed worm bursts
    // out of it on the hit, arcs over the line segment by segment and dives
    // back in beyond. Its body passing overhead is the second blow.
    float SculptTunnelWorm(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color flesh=Rgb(.52f,.2f,.16f),fleshDark=Rgb(.38f,.13f,.11f),ringDark=Rgb(.2f,.08f,.07f),earth=Rgb(.24f,.17f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),T=hit-born;
        c.Beats(formed:born+.45f,act:hit-.06f,settle:hit+.25f,end:hit+1.3f);
        var dir=K6Dir(c);
        float yaw=Heading(dir);
        // High enough that the body clears the heads it passes over.
        float R=Math.Max(2.8f,c.Spread+1),H=4.1f;
        var s=c.Stage(born,c.Centre,yaw);
        var entry=new Vector3(-R,0,0);
        var leave=new Vector3(R,0,0);
        Ground(s,entry,3.2f,main,light,false,T+1.2f);
        // The floor heaves before it gives way.
        var bulge=s.Ovoid("Bulge",entry,SZ,2.4f,1.3f,earth,Surface.Plasma);
        bulge.EndAtDuration=true;bulge.Duration=T+.03f;bulge.FadeOut=0;
        bulge.Sizes.AddRange([(0,.15f),(T*.55f,.8f),(T-.14f,.92f),(T,1.3f)]);
        var seam=s.Ovoid("Bulge seam",entry,SZ,2.46f,1.36f,main,Surface.Plasma,.3f);
        seam.EndAtDuration=true;seam.Duration=T+.03f;seam.FadeOut=0;seam.UvScroll=new(.1f,.06f);
        seam.Sizes.AddRange([(0,.15f),(T*.55f,.8f),(T-.14f,.92f),(T,1.3f)]);
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.3f;
            var pebble=s.Add($"Pebble {i}",Shape.BevelBlock,default,.18f,.14f,earth,Surface.Runestone,new(i*40,20,i*60));
            Arc(pebble,entry+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.2f),entry+new Vector3(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),.1f),.4f,6);
            Brief(pebble,T*.35f+.08f*i,.3f);pebble.Lavish=i%2==1;
        }
        // Ten segments ride the same arc one after another, each turned along its travel.
        const int count=10;
        const float gap=.042f,travel=.52f;
        Vector3 Reach(float u)=>new(-R+2*R*u,0,4*u*(1-u)*H-.9f);
        var o=Reach(0);
        for(int i=0;i<count;i++){
            float girth=i==0?1.3f:1.15f-.07f*i;
            var seg=s.Hub($"Segment {i}",o);
            seg.StartAt=T-.03f+gap*i;seg.Duration=travel;seg.EndAtDuration=true;
            seg.Animate=(part,t)=>{
                float u=Math.Clamp(t/travel,0,1);
                var tangent=new Vector3(2*R,0,4*H*(1-2*u)).Normalized();
                part.Node.Position=Reach(u);
                part.Node.Basis=new Basis(tangent,SY,tangent.Cross(SY));
            };
            On(s.Ovoid($"Ring {i}",o,SX,girth,1.05f,i%2==0?flesh:fleshDark,Surface.Plasma),seg);
            for(int k=-1;k<=1;k+=2){
                var rib=On(s.Add($"Rib {i}/{k}",Shape.Torus,o+SX*(.26f*k),girth*1.02f,girth*1.02f,ringDark,Surface.Runestone,Aim(SX)),seg);
                rib.Thickness=.12f;rib.Segments=16;rib.Lavish=k>0&&i%2==1;
            }
            On(s.Light($"Belly light {i}",o-SZ*(girth*.5f),.6f,light,Surface.Spark,.7f),seg).Lavish=true;
            if(i==0){
                // The head: a ring of lips, a lit throat and teeth that point inward.
                var lips=On(s.Add("Lips",Shape.Torus,o+SX*.5f,1.05f,1.05f,ringDark,Surface.Runestone,Aim(SX)),seg);
                lips.Thickness=.24f;lips.Segments=18;
                On(s.Ovoid("Throat",o+SX*.42f,SX,.8f,.5f,main,Surface.Plasma,.6f),seg);
                On(s.Light("Maw",o+SX*.6f,1.5f,light,Surface.Spark,.8f),seg);
                for(int k=0;k<8;k++){
                    float a=k*MathF.Tau/8;
                    On(s.Limb($"Tooth {k}",o+new Vector3(.64f,.42f*MathF.Cos(a),.42f*MathF.Sin(a)),o+new Vector3(.5f,.12f*MathF.Cos(a),.12f*MathF.Sin(a)),.14f,Bone,Surface.Ivory,kind:Shape.Cone),seg);
                }
                for(int k=0;k<4;k++){
                    float a=k*MathF.Tau/4+.4f;
                    On(s.Limb($"Hook {k}",o+new Vector3(.3f,.6f*MathF.Cos(a),.6f*MathF.Sin(a)),o+new Vector3(.78f,.74f*MathF.Cos(a),.74f*MathF.Sin(a)),.16f,Bone,Surface.Ivory,kind:Shape.Cone),seg).Lavish=k%2==1;
                }
            }
            if(i==count-1)
                On(s.Limb("Tail tip",o-SX*.3f,o-SX*1.25f,girth*.8f,fleshDark,Surface.Plasma,kind:Shape.Cone),seg);
        }
        Brief(s.Light("Breach",entry+SZ*.8f,6,light,Surface.Starburst,1),T-.03f,.36f,.3f);
        Brief(s.Streak("Spray",entry+SZ*.2f,entry+new Vector3(.8f,0,3.4f),1.6f,main,.85f),T-.02f,.4f,.5f);
        for(int i=0;i<4;i++){
            var plume=s.Light($"Breach dust {i}",entry+new Vector3(.7f*MathF.Cos(i*1.6f),.7f*MathF.Sin(i*1.6f),.5f),2.6f,Rgb(.5f,.42f,.36f),Surface.Smoke,.5f);
            Brief(plume,T+.03f*i,1,.5f);plume.Travel=SZ*1.2f;plume.Lavish=i%2==1;
        }
        // The far side opens just before the head reaches it.
        float dive=T+travel-.12f;
        var hole=s.Floor("Dive stain",leave+SZ*.05f,3.4f,Rgb(.035f,.015f,.01f),Surface.Veil,.8f);
        hole.Blend=Blend.Alpha;hole.StartAt=dive-.1f;hole.FadeIn=.12f;
        Brief(s.Floor("Dive cracks",leave+SZ*.08f,3.8f,main,Surface.Fracture,.95f),dive,.9f);
        Brief(s.Floor("Dive ring",leave+SZ*.13f,4.4f,light,Surface.Wave,.85f),dive+.08f,.5f,.15f);
        K6Chips(s,"Dive clod",5,leave+SZ*.3f,1.4f,1,.2f,earth,Surface.Runestone,dive+.08f,.5f);
        for(int i=0;i<3;i++){
            var puff=s.Light($"Dive dust {i}",leave+new Vector3(.6f*MathF.Cos(i*2.1f),.6f*MathF.Sin(i*2.1f),.4f),2.2f,Rgb(.5f,.42f,.36f),Surface.Smoke,.5f);
            Brief(puff,dive+.1f+.04f*i,.9f,.5f);puff.Travel=SZ;puff.Lavish=i==1;
        }
        s.Lasts(T+gap*count+travel+.35f);
        var blast=c.Stage(hit,K6World(c.Centre,yaw,1,entry),yaw,.8f);
        Fissures(blast,main,light);
        blast.Lasts(1.2f);
        foreach(int m in c.Marks){
            var struck=c.Stage(hit,Places[m],yaw);
            Brief(struck.Light("Thrown",new(0,0,1),2.6f,light,Surface.Starburst,.95f),-.02f,.26f,.3f);
            Brief(struck.Floor("Thrown ring",new(0,0,.14f),3.2f,main,Surface.Wave,.85f),0,.45f,.15f).Lavish=true;
            // The second blow as the body passes over.
            Brief(struck.Light("Body blow",new(0,0,1.3f),2.4f,light,Surface.Starburst,.9f),.22f,.24f,.3f);
            Brief(struck.Streak("Whip",new(-1.2f,0,2.2f),new(1.2f,0,.7f),.8f,main,.9f),.2f,.26f,.5f);
            K6Chips(struck,"Grit",4,new(0,0,.3f),1.1f,.8f,.16f,earth,Surface.Runestone,0,.45f);
            struck.Lasts(.7f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.2f,0,.9f,48,true);
        Quake(c,born+.05f,.08f,Math.Max(.2f,T-.1f));
        return hit-.1f;
    }

    // ── Deep Snapper · Twin claws · pincers ──────────────────────────────────
    // Two colossal scarlet pincers rise from pools at either end of the enemy
    // line, open wide and snap shut across it. Brine stiffens where they met.
    float SculptDeepSnapper(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color shell=Rgb(.78f,.16f,.12f),deep=Rgb(.5f,.08f,.08f),pale=Rgb(.95f,.82f,.7f),brine=light.Lerp(Colors.White,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),T=hit-born;
        c.Beats(formed:born+.7f,act:hit-.09f,settle:hit+.12f,end:hit+1.2f);
        var along=K6Along(c);
        float R=Math.Max(2.9f,c.Spread*.95f+.8f),g=Math.Clamp(R/3.4f,.85f,1.25f);
        var s=c.Stage(born,c.Centre,Heading(along));
        for(int side=-1;side<=1;side+=2){
            float late=side<0?0:.07f;
            // Measured from the claw's own root: how far in toward the centre, and how high.
            Vector3 Q(float dx,float dz)=>new(side*(R-dx*g),side*.32f,dz*g);
            var foot=Q(0,0);
            Ground(s,foot,2.6f,main,light,true,T+1.2f);
            var root=s.Hub($"Root {side}",foot);
            root.Path.AddRange([foot-SZ*(4.1f*g),foot,foot,foot-SZ*(4.3f*g)]);
            root.PathAt.AddRange([late+.04f,late+.36f,T+.58f,T+.92f]);
            // The whole claw leans out to open and swings in on its root to shut. The
            // finger tips sit at about (2.6, 2.35) from the root, which a 22 degree swing
            // carries to the middle of the line at chest height.
            float shut=-side*22;
            root.Hinge=SY;
            root.Turn.AddRange([(0,side*4),(late+.4f,side*4),(late+.62f,side*12),(T-.09f,side*12),(T,shut),(T+.06f,shut+side*3),(T+.36f,shut),(T+.58f,0)]);
            Piece A(Piece part)=>On(part,root);
            var elbow=Q(.1f,1.5f);
            var wrist=Q(.5f,2.6f);
            A(s.Limb($"Upper arm {side}",Q(0,-.4f),elbow,.76f*g,shell,Surface.Plasma));
            A(s.Ovoid($"Elbow {side}",elbow,SY,.8f*g,.8f*g,deep,Surface.Plasma));
            A(s.Limb($"Forearm {side}",elbow,wrist,.64f*g,shell,Surface.Plasma));
            A(s.Ovoid($"Wrist {side}",wrist,SY,.7f*g,.7f*g,deep,Surface.Plasma));
            A(s.Ovoid($"Hand {side}",Q(1.1f,2.95f),new(-side,0,-.12f),1.1f*g,1.7f*g,shell,Surface.Plasma));
            var wet=A(s.Ovoid($"Wet sheen {side}",Q(1.1f,2.95f),new(-side,0,-.12f),1.17f*g,1.77f*g,main,Surface.Plasma,.22f));
            wet.UvScroll=new(.05f,.12f);
            // Knobs along the outer edge of the arm and the top of the hand.
            for(int k=0;k<5;k++){
                var at=k<2?Q(-.2f+.1f*k,.5f+.6f*k):Q(.6f+.4f*(k-2),3.4f);
                var knob=A(s.Limb($"Knob {side}/{k}",at,at+new Vector3(side*.26f*g,0,.2f*g),.26f*g,deep,Surface.Runestone,kind:Shape.Cone));
                knob.Segments=6;knob.Lavish=k%2==1;
            }
            // The lower finger is part of the hand. The upper one opens on a joint.
            var lowRoot=Q(1.6f,2.6f);
            var lowTip=Q(2.6f,2.2f);
            A(s.Limb($"Fixed finger {side}",lowRoot,lowTip,.54f*g,shell,Surface.Plasma,kind:Shape.Cone));
            var joint=Q(1.55f,3.2f);
            var highTip=Q(2.6f,2.5f);
            var finger=A(s.Hub($"Finger {side}",joint));
            finger.Hinge=SY;
            finger.Turn.AddRange([(0,side*12),(late+.45f,side*12),(late+.62f,side*40),(T-.09f,side*40),(T-.01f,-side*4),(T+.07f,0),(T+.4f,side*20)]);
            On(s.Limb($"Moving finger {side}",joint,highTip,.46f*g,shell,Surface.Plasma,kind:Shape.Cone),finger);
            On(s.Ovoid($"Finger joint {side}",joint,SY,.5f*g,.5f*g,deep,Surface.Plasma),finger);
            for(int k=0;k<3;k++){
                float f=.3f+.2f*k;
                var low=lowRoot.Lerp(lowTip,f);
                A(s.Limb($"Low tooth {side}/{k}",low+SZ*(.12f*g),low+SZ*(.34f*g),.16f*g,pale,Surface.Ivory,kind:Shape.Cone)).Lavish=k==1;
                var high=joint.Lerp(highTip,f);
                On(s.Limb($"High tooth {side}/{k}",high-SZ*(.1f*g),high-SZ*(.32f*g),.16f*g,pale,Surface.Ivory,kind:Shape.Cone),finger).Lavish=k==1;
            }
            A(s.Light($"Tip gleam {side}",lowTip,.8f,light,Surface.Spark,.8f));
            // Water runs off as it clears the pool.
            for(int k=0;k<3;k++){
                var from=Q(.3f+.7f*k,1.2f+.6f*k);
                var drip=s.Streak($"Drip {side}/{k}",from,from-SZ*1.1f,.3f,brine,.8f);
                Brief(drip,late+.3f+.08f*k,.4f);drip.Travel=-SZ*.5f;drip.Lavish=k>0;
            }
            var foam=s.Light($"Foam {side}",foot+SZ*.4f,2.6f,brine,Surface.Smoke,.5f);
            Brief(foam,late+.05f,.7f,.4f);foam.Travel=SZ*.5f;
            Brief(s.Floor($"Surge {side}",foot+SZ*.13f,4,light,Surface.Wave,.8f),late+.06f,.5f,.2f);
        }
        // Where they meet: a clack, two rings and a crust of salt that grows out of the floor.
        Brief(s.Light("Clack",new(0,0,1.2f*g),5,brine,Surface.Starburst,1),T-.02f,.3f,.3f);
        Brief(s.Floor("Snap ring",new(0,0,.14f),R*2.2f,light,Surface.Wave,.9f),T,.6f,.12f);
        Brief(s.Floor("Second ring",new(0,0,.16f),R*1.7f,main,Surface.Wave,.75f),T+.12f,.6f,.12f).Lavish=true;
        var crust=s.Floor("Brine crust",new(0,0,.09f),R*1.9f,brine,Surface.Fracture,.85f);
        crust.StartAt=T;crust.FadeIn=.08f;
        var chill=s.Floor("Cold pool",new(0,0,.07f),R*1.8f,main*.5f,Surface.Stud,.4f);
        chill.StartAt=T;chill.FadeIn=.1f;
        for(int i=0;i<7;i++){
            float a=i*MathF.Tau/7+.2f,far=.5f+.35f*(i%3);
            var salt=s.Add($"Salt {i}",Shape.FacetedBlade,new(far*MathF.Cos(a),far*MathF.Sin(a),.3f),.26f,.7f+.15f*(i%3),brine,Surface.Runestone,new(8*(i%3-1),10*(i%2),i*40));
            Sprout(salt,T+.02f*i,.12f,.1f);salt.Lavish=i%2==1;
        }
        K6Chips(s,"Brine drop",6,new(0,0,1.2f*g),1.6f,.8f,.13f,brine,Surface.Plasma,T,.45f,.9f);
        s.Lasts(T+1.2f);
        foreach(int m in c.Marks){
            var caught=c.Stage(hit,Places[m]);
            Brief(caught.Light("Pinched",new(0,0,1.1f),2.6f,brine,Surface.Starburst,.95f),-.02f,.26f,.3f);
            Brief(caught.Floor("Pinch ring",new(0,0,.14f),3,light,Surface.Wave,.85f),0,.45f,.15f);
            var rime=caught.Floor("Brine film",new(0,0,.08f),2.6f,brine,Surface.Fracture,.7f);
            Brief(rime,.02f,.9f);rime.Lavish=true;
            K6Chips(caught,"Spray",4,new(0,0,1),.9f,.5f,.11f,brine,Surface.Plasma,0,.4f,.9f);
            caught.Lasts(.95f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.6f,0,.45f,5);
        Scatter(fx,c.Pal,Up,0,.7f,32);
        Quake(c,born+.05f,.06f,.35f);
        return hit-.05f;
    }

    // ── Grove Hippogryph · Spirit feathers · dreamcatcher ────────────────────
    // A great dreamcatcher comes down over the party on its cord: a willow
    // hoop, a web, beads and three long feathers. It turns slowly, the three
    // feathers light, and a feather of light settles on every ally.
    float SculptGroveHippogryph(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color willow=Rgb(.5f,.36f,.2f),sinew=Rgb(.9f,.88f,.8f),quill=Rgb(.92f,.88f,.78f),turquoise=Rgb(.2f,.72f,.68f),coral=Rgb(.8f,.24f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),T=hit-born;
        c.Beats(formed:born+.5f,act:hit-.25f,settle:hit+.1f,end:hit+1.15f);
        // No turn on the stage: the hoop is built to face the camera.
        var s=c.Stage(born,c.Centre);
        const float radius=.9f;
        var middle=new Vector3(0,0,4.2f);
        var hang=s.Hub("Hang",default);
        hang.Path.AddRange([SZ*2.6f,Vector3.Zero,Vector3.Zero,SZ*2.8f]);
        hang.PathAt.AddRange([0,.45f,T+.62f,T+.98f]);
        hang.Animate=(part,t)=>part.Node.Basis=new Basis(SZ,Mathf.DegToRad(22)*MathF.Sin(t*1.5f));
        Piece D(Piece part){On(part,hang);part.FadeIn=Math.Max(part.FadeIn,.25f);return part;}
        var hoop=D(s.Add("Hoop",Shape.Torus,middle,radius*2,radius*2,willow,Surface.Bark,new(90,0,0)));
        hoop.Thickness=.075f;hoop.Segments=32;
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8+.2f;
            var at=middle+new Vector3(radius*MathF.Cos(a),0,radius*MathF.Sin(a));
            var wrap=D(s.Add($"Binding {i}",Shape.Torus,at,.2f,.2f,i%2==0?coral:sinew,Surface.Runestone,Aim(new(-MathF.Sin(a),0,MathF.Cos(a)))));
            wrap.Thickness=.4f;wrap.Segments=10;wrap.Lavish=i%2==1;
        }
        var web=D(s.Add("Web",Shape.Disc,middle+SY*.02f,radius*2.1f,radius*2.1f,sinew,Surface.Web));
        web.FadeIn=.35f;
        var webLight=D(s.Add("Web light",Shape.Disc,middle+SY*.03f,radius*2.1f,radius*2.1f,light,Surface.Web,default,.4f));
        webLight.FadeIn=.5f;
        var eye=D(s.Add("Eye ring",Shape.Torus,middle,.34f,.34f,willow,Surface.Bark,new(90,0,0)));
        eye.Thickness=.14f;eye.Segments=14;
        D(s.Ovoid("Stone",middle,SY,.2f,.12f,turquoise,Surface.Plasma));
        D(s.Light("Stone light",middle,.7f,light,Surface.Spark,.8f));
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.5f,far=radius*(.42f+.22f*(i%2));
            D(s.Ovoid($"Bead {i}",middle+new Vector3(far*MathF.Cos(a),-.03f,far*MathF.Sin(a)),SZ,.12f,.12f,i%3==0?turquoise:i%3==1?coral:Bone,Surface.Ivory)).Lavish=i>3;
        }
        D(s.Limb("Cord",middle+SZ*radius,middle+SZ*(radius+1.5f),.03f,sinew,Surface.Runestone));
        // Three feathers hang on cords from the lower rim and sway on their knots.
        var hung=new List<Vector3>();
        for(int k=-1;k<=1;k++){
            float x=k*.6f*radius,cord=k==0?.4f:.26f,plume=.8f;
            var knot=middle+new Vector3(x,0,-MathF.Sqrt(radius*radius-x*x));
            var end=knot-SZ*cord;
            hung.Add(end-SZ*(plume*.5f));
            var sway=D(s.Hub($"Sway {k}",knot));
            float lag=k*1.1f;
            sway.Animate=(part,t)=>part.Node.Basis=new Basis(SY,Mathf.DegToRad(9)*MathF.Sin(t*2.2f+lag));
            Piece S(Piece part){On(part,sway);part.FadeIn=Math.Max(part.FadeIn,.25f);return part;}
            S(s.Limb($"Hanging cord {k}",knot,end,.025f,sinew,Surface.Runestone));
            S(s.Ovoid($"Cord bead {k}/0",knot-SZ*(cord*.35f),SZ,.1f,.1f,turquoise,Surface.Ivory));
            S(s.Ovoid($"Cord bead {k}/1",knot-SZ*(cord*.75f),SZ,.09f,.09f,coral,Surface.Ivory)).Lavish=true;
            S(s.Limb($"Quill {k}",end,end-SZ*(plume*.55f),.03f,Bone,Surface.Ivory));
            var feather=S(s.Add($"Feather {k}",Shape.Rect,end-SZ*(plume*.5f)+SY*.02f,.36f,plume,quill,Surface.Feather));
            feather.FadeIn=.3f;
            var lit=S(s.Add($"Feather light {k}",Shape.Rect,end-SZ*(plume*.5f)+SY*.03f,.44f,plume*1.08f,light,Surface.Feather,default,.85f));
            lit.StartAt=T-.25f+.04f*(k+1);lit.FadeIn=.22f;
            var star=S(s.Light($"Feather star {k}",end-SZ*(plume*.5f),1.2f,light,Surface.Starburst,.8f));
            star.StartAt=T-.2f+.04f*(k+1);star.FadeIn=.15f;
        }
        // The light it casts on the floor: a soft pool and the shadow of the web.
        var dapple=s.Floor("Dapple",new(0,0,.05f),3.6f,main*.5f,Surface.Stud,.35f);
        dapple.FadeIn=.4f;
        var cast=s.Floor("Web shadow",new(0,0,.07f),3.2f,light,Surface.Web,.35f);
        cast.FadeIn=.5f;cast.SpinDegreesPerSecond=20;
        Brief(s.Floor("Blessing ring",new(0,0,.1f),Math.Max(4,c.Spread*2.2f),light,Surface.Wave,.7f),T-.02f,.7f,.2f);
        Brief(s.Light("Kindling",middle,3.4f,light,Surface.Corona,.6f),T-.22f,.6f,.5f);
        s.Lasts(T+1.15f);

        // A feather of light leaves one of the three for each ally and settles on it at the hit.
        var gifts=c.Stage(born,Vector3.Zero);
        var over=W(c.Centre);
        int n=0;
        foreach(int m in c.Marks){
            var from=over+hung[n%hung.Count];
            var chest=W(Places[m])+SZ*1.5f;
            float flight=.3f,leaves=T-flight;
            var drift=gifts.Add($"Gift {m}",Shape.Rect,from,.34f,.74f,light,Surface.Feather,default,.95f);
            Arc(drift,from,chest,.35f,10);
            for(int k=0;k<=10;k++)drift.PathAt.Add(flight*k/10f);
            drift.StartAt=leaves;drift.Duration=flight;drift.EndAtDuration=true;drift.FadeOut=.05f;drift.FadeIn=.06f;
            var glint=gifts.Light($"Gift light {m}",from,.9f,light,Surface.Spark,.8f);
            glint.Path.AddRange(drift.Path);glint.PathAt.AddRange(drift.PathAt);
            glint.StartAt=leaves;glint.Duration=flight;glint.EndAtDuration=true;glint.FadeOut=.05f;glint.Lavish=true;
            var blessed=c.Stage(hit,Places[m]);
            Brief(blessed.Floor("Rest pool",new(0,0,.07f),2.6f,main*.55f,Surface.Stud,.4f),0,1,.3f);
            var halo=blessed.Floor("Rest ring",new(0,0,.1f),2.8f,light,Surface.Corona,.6f);
            Brief(halo,0,.95f,.4f);halo.SpinDegreesPerSecond=40;
            Brief(blessed.Light("Settled",new(0,0,1.5f),2.2f,light,Surface.Starburst,.7f),-.02f,.4f,.4f);
            var rest=blessed.Add("Settled feather",Shape.Rect,new(0,-.1f,1.5f),.4f,.86f,light,Surface.Feather,default,.9f);
            Brief(rest,0,.75f);rest.Travel=-SZ*.35f;rest.SwingDegrees=14;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+n;
                var mote=blessed.Light($"Mote {i}",new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.4f),.4f,light,Surface.Spark,.9f);
                Brief(mote,.06f*i,.7f);mote.Travel=SZ*(1.3f+.2f*(i%2));mote.Lavish=i>1;
            }
            blessed.Lasts(1.05f);
            n++;
        }
        gifts.Lasts(T+.1f);
        return hit-.2f;
    }
}
