using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Family-original signatures, kinds 36 to 44. Each is the cast that identifies
// its family. The subject keeps its own colours and only its light takes the
// caster's palette. Times are 1x turn seconds.
//   Grave Ghoul       a coffin thrusts up beyond the line and its lid swings open on a miasma
//   Quillboar Scout   a ball of quills rolls in beside the victim and fires three bursts
//   Highland Wyvern   a segmented tail arches over the line and its stinger rakes along it
//   Harvest Reaper    a reaping machine rolls through the victim three times
//   Clockwork Walker  a bronze field cannon rises ahead of the walker and fires twice
//   Granite Watcher   a ring of standing stones rises, its runes light and a cold flash joins them
//   Cliff Giant       a slab of red cliff rises behind the line and falls across it
//   Cloud Serpent     copper lightning rods spring up and a current forks between them
//   Reef Turtle       a ship's anchor drops on its chain into a pool and the sea stiffens
public partial class Valley
{
    static Sculptor[] Kinds4Table()=>[
        new("kind:36","coffin",(v,c)=>v.SculptGraveGhoul(c),.14f,CastMode.Close),
        new("kind:37","quill ball",(v,c)=>v.SculptQuillboarScout(c),.14f,CastMode.Close),
        new("kind:38","stinger",(v,c)=>v.SculptHighlandWyvern(c),.18f,CastMode.Close),
        new("kind:39","thresher",(v,c)=>v.SculptHarvestReaper(c),.2f,CastMode.Close),
        new("kind:40","cannon",(v,c)=>v.SculptClockworkWalker(c),.26f),
        new("kind:41","henge",(v,c)=>v.SculptGraniteWatcher(c),.18f),
        new("kind:42","cliff",(v,c)=>v.SculptCliffGiant(c),.28f),
        new("kind:43","lightning rods",(v,c)=>v.SculptCloudSerpent(c),.16f),
        new("kind:44","anchor",(v,c)=>v.SculptReefTurtle(c),.22f)];

    // Euler for a part whose own X runs along one direction and whose own Z leans toward another.
    static Vector3 K4Pose(Vector3 along,Vector3 up)
    {
        var x=along.Normalized();
        var z=up-up.Dot(x)*x;
        if(z.LengthSquared()<.0001f){z=MathF.Abs(x.Z)>.9f?SX:SZ;z-=z.Dot(x)*x;}
        z=z.Normalized();
        var y=z.Cross(x);
        return new Vector3(MathF.Atan2(y.Z,z.Z),-MathF.Asin(Math.Clamp(x.Z,-1,1)),MathF.Atan2(x.Y,x.X))*(180/MathF.PI);
    }
    // A square-hewn beam between two points.
    static Piece K4Beam(Sculpt s,string name,Vector3 a,Vector3 b,float section,Color tint,Surface surface=Surface.Bark)
    {
        var d=b-a;
        return s.Add(name,Shape.BevelBlock,(a+b)*.5f,d.Length(),section,tint,surface,K4Pose(d,MathF.Abs(d.Normalized().Z)>.9f?SX:SZ));
    }
    // A flat card. Its width runs across and the top of its artwork points up.
    static Piece K4Card(Sculpt s,string name,Vector3 centre,Vector3 across,Vector3 up,float w,float h,Color tint,Surface surface,float? glow=null)
        =>s.Add(name,Shape.Rect,centre,w,h,tint,surface,K4Pose(across,up),glow);
    // A ring about an axis. The tube is a fraction of the ring's radius.
    static Piece K4Ring(Sculpt s,string name,Vector3 at,Vector3 axis,float diameter,float tube,Color tint,Surface surface=Surface.Runestone,float? glow=null)
    {
        var p=s.Add(name,Shape.Torus,at,diameter,diameter,tint,surface,Aim(axis),glow);
        p.Thickness=tube;p.Segments=18;
        return p;
    }
    // A spoked wheel on its own carrier, so the caller can turn it about its axle.
    static Piece K4Wheel(Sculpt s,string id,Vector3 centre,Vector3 axle,float radius,Color wood,Color iron,int spokes=8)
    {
        var a=axle.Normalized();
        var across=a.Cross(SZ).Normalized();
        var hub=s.Hub($"Wheel {id}",centre);
        On(K4Ring(s,$"Felloe {id}",centre,a,radius*2,.13f,wood,Surface.Bark),hub);
        On(K4Ring(s,$"Tyre {id}",centre,a,radius*2+.1f,.05f,iron),hub);
        On(s.Ovoid($"Nave {id}",centre,a,radius*.42f,radius*.5f,iron,Surface.Runestone),hub);
        for(int k=0;k<spokes;k++){
            float turn=k*MathF.Tau/spokes;
            var d=SZ*MathF.Cos(turn)+across*MathF.Sin(turn);
            On(s.Limb($"Spoke {id}/{k}",centre+d*(radius*.15f),centre+d*(radius*.94f),radius*.11f,wood,Surface.Bark),hub).Segments=6;
        }
        return hub;
    }
    // The lane from the caster to its victims, flat.
    static Vector3 K4Dir(Casting c)
    {
        var d=c.Line;d.Y=0;
        return d.LengthSquared()>.01f?d.Normalized():c.Facing;
    }
    // The widest spread of the victims, flat, or the lane's side when they stand together.
    Vector3 K4Along(Casting c)
    {
        var widest=Vector3.Zero;
        foreach(int a in c.Marks)
            foreach(int b in c.Marks){
                var d=Places[b]-Places[a];d.Y=0;
                if(d.LengthSquared()>widest.LengthSquared())widest=d;
            }
        if(widest.LengthSquared()<.5f)widest=K4Dir(c).Cross(Vector3.Up);
        return widest.Normalized();
    }
    // Nudges a spot away from every unit so a subject never stands on one.
    // The guard is one more spot to keep clear: where a caster who runs in will stand.
    Vector3 K4Clear(Vector3 at,Vector3 away,float clearance,Vector3? guard=null)
    {
        bool Crowded(Vector3 spot)=>(guard is {} kept&&K4Flat(kept,spot)<clearance)||Places.Values.Any(unit=>K4Flat(unit,spot)<clearance);
        for(int tries=0;tries<6&&Crowded(at);tries++)at+=away*.6f;
        return at;
    }
    static float K4Flat(Vector3 a,Vector3 b)=>new Vector2(a.X-b.X,a.Z-b.Z).Length();
    // How close a spot comes to a straight run from one distance to another along a direction from a point.
    static float K4Gap(Vector3 spot,Vector3 through,Vector3 run,float from,float to)
    {
        var rel=spot-through;rel.Y=0;
        return (rel-run*Math.Clamp(rel.Dot(run),from,to)).Length();
    }
    // The flat direction from a point whose run passes farthest from the guard and from every unit but those named.
    Vector3 K4Open(Vector3 through,float from,float to,Vector3 guard,params int[] skip)
    {
        var best=Vector3.Right;
        float room=-1;
        for(int k=0;k<24;k++){
            var run=new Vector3(MathF.Cos(k*MathF.Tau/24),0,MathF.Sin(k*MathF.Tau/24));
            float tight=K4Gap(guard,through,run,from,to);
            foreach(var (id,spot) in Places)
                if(Array.IndexOf(skip,id)<0)tight=Math.Min(tight,K4Gap(spot,through,run,from,to));
            if(tight>room){room=tight;best=run;}
        }
        return best;
    }
    // Where a caster who runs in stands to strike its first victim.
    Vector3 K4Stand(Casting c)=>Places[c.Marks[0]]-K4Dir(c)*1.45f;

    // ── Grave Ghoul · Grave feast · coffin ───────────────────────────────────
    // As the ghoul closes, a rotten coffin thrusts upright out of grave earth on
    // the far side of the line, facing it. Its lid rattles, swings open and a
    // pale miasma pours across to settle on every foe.
    float SculptGraveGhoul(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color board=Rgb(.32f,.23f,.15f),rot=Rgb(.21f,.17f,.12f),iron=Rgb(.2f,.2f,.23f),pale=Rgb(.74f,.84f,.68f),dirt=Rgb(.25f,.19f,.13f),silk=Rgb(.82f,.82f,.76f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),pour=hit-born,swing=pour-.3f;
        c.Beats(formed:born+.36f,act:hit-.3f,settle:hit+.14f,end:hit+1.3f);
        var dir=K4Dir(c);
        // Beyond the line as the camera sees it, and off the lane the ghoul itself runs down.
        var flank=dir.Cross(Vector3.Up);
        if((Places[c.Marks[0]]-c.Centre).Dot(flank)>0)flank=-flank;
        var at=K4Clear(c.Centre+K4Far*2.5f+flank*1.3f,K4Far,1.3f,K4Stand(c));
        var face=c.Centre-at;face.Y=0;
        if(face.LengthSquared()<.01f)face=dir;
        face=face.Normalized();
        const float size=1.12f;
        var s=c.Stage(born,at,Heading(face),size);
        Ground(s,Vector3.Zero,2.6f,main,light,false,pour+1.25f);
        var rise=s.Hub("Rise",default);
        rise.Facing=Facing.Custom;rise.Euler=new(0,-7,0);
        rise.Path.AddRange([-SZ*3.5f,Vector3.Zero,Vector3.Zero,-SZ*3.7f]);
        rise.PathAt.AddRange([.03f,.3f,pour+.62f,pour+.96f]);
        Piece R(Piece p,float late=0){On(p,rise);p.StartAt=late;return p;}
        // A toe-pincher box: narrow at the foot, wide at the shoulder, lid toward +X.
        for(int side=-1;side<=1;side+=2){
            R(K4Beam(s,$"Side {side}",new(.02f,side*.42f,.12f),new(.02f,side*.74f,2.08f),.34f,side<0?board:rot));
            R(K4Beam(s,$"Shoulder {side}",new(.02f,side*.74f,2.08f),new(.02f,side*.48f,2.95f),.34f,side<0?rot:board),.02f);
            for(int k=0;k<3;k++)
                R(K4Beam(s,$"Back {side}/{k}",new(-.2f,side*(.12f+.24f*k),.16f),new(-.2f,side*(.12f+.24f*k),2.9f-.3f*k),.26f,k%2==0?board:rot),.03f*k);
        }
        R(K4Beam(s,"Foot board",new(.02f,-.42f,.14f),new(.02f,.42f,.14f),.34f,rot));
        R(K4Beam(s,"Head board",new(.02f,-.48f,2.94f),new(.02f,.48f,2.94f),.34f,board),.04f);
        R(K4Card(s,"Dark within",new(.05f,0,1.55f),SY,SZ,1.3f,2.7f,Rgb(.02f,.03f,.03f),Surface.Veil));
        R(K4Card(s,"Glow within",new(.08f,0,1.6f),SY,SZ,1.1f,2.3f,main,Surface.Smoke,.55f),.38f).FadeIn=.3f;
        for(int side=-1;side<=1;side+=2){
            var eye=R(s.Light($"Eye {side}",new(.14f,side*.17f,2.32f),.34f,light,Surface.Spark,1),.4f);
            eye.FlashEvery=.62f;eye.FlashOn=.5f;
        }
        // The lid hangs on its left edge. It rattles twice, then is flung wide.
        var lid=R(s.Hub("Lid",new(.3f,.88f,1.5f)));
        lid.Hinge=SZ;
        lid.Turn.AddRange([(0,0),(swing-.3f,0),(swing-.25f,7),(swing-.2f,0),(swing-.12f,9),(swing-.06f,0),(swing,0),(swing+.12f,106),(swing+.2f,97),(swing+.3f,102),(pour+.5f,102),(pour+.66f,0)]);
        Piece L(Piece p){On(p,lid);return p;}
        for(int k=0;k<5;k++){
            float y=.6f-.3f*k,low=k is 0 or 4?.95f:k==2?.16f:.34f,high=k is 0 or 4?2.5f:k==2?2.95f:2.85f;
            L(K4Beam(s,$"Lid plank {k}",new(.3f,y,low),new(.3f,y,high),.26f,k%2==0?board:rot));
        }
        float[] battens=[1.1f,2.3f],bands=[.6f,1.6f,2.5f];
        for(int k=0;k<battens.Length;k++)L(K4Beam(s,$"Batten {k}",new(.43f,-.7f,battens[k]),new(.43f,.7f,battens[k]),.13f,rot));
        for(int k=0;k<bands.Length;k++)L(K4Beam(s,$"Band {k}",new(.47f,k==0?-.5f:-.76f,bands[k]),new(.47f,k==0?.5f:.76f,bands[k]),.07f,iron,Surface.Runestone));
        L(K4Beam(s,"Cross post",new(.48f,0,1.72f),new(.48f,0,2.2f),.08f,iron,Surface.Runestone));
        L(K4Beam(s,"Cross arm",new(.48f,-.17f,2.05f),new(.48f,.17f,2.05f),.08f,iron,Surface.Runestone));
        L(K4Ring(s,"Handle",new(.53f,-.6f,1.45f),SX,.3f,.22f,iron));
        for(int k=0;k<6;k++)L(s.Ovoid($"Nail {k}",new(.46f,k%2==0?-.68f:.68f,1.1f+.6f*(k/2)),SX,.09f,.09f,iron,Surface.Runestone)).Segments=8;
        L(K4Card(s,"Cobweb",new(.47f,.28f,2.55f),SY,SZ,.8f,.8f,silk,Surface.Web)).Lavish=true;
        // Grave earth heaped at the foot, and dirt sliding off the head as it comes up.
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.3f;
            var clod=s.Ovoid($"Mound {i}",new(.95f*MathF.Cos(a),.95f*MathF.Sin(a),.12f),SZ,.5f+.1f*(i%3),.3f,dirt,Surface.Plasma);
            clod.StartAt=.05f+.03f*i;clod.GrowFrom=.2f;clod.Duration=.15f;clod.Lavish=i%2==1;
        }
        for(int i=0;i<5;i++){
            float a=i*2.4f;
            var crumb=s.Ovoid($"Falling dirt {i}",default,SZ,.2f,.16f,dirt,Surface.Plasma);
            Arc(crumb,new(.1f,-.4f+.2f*i,2.9f),new(.5f+.5f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.3f,6);
            Brief(crumb,.26f+.03f*i,.42f);crumb.FadeOut=.06f;crumb.Lavish=i>2;
        }
        Brief(s.Light("Lid burst",new(.7f,0,1.7f),3.6f,pale.Lerp(light,.5f),Surface.Starburst,.9f),swing+.06f,.3f,.3f);
        Brief(s.Streak("Breath",new(.3f,0,1.7f),new(3.2f,0,1.3f),1.6f,pale.Lerp(main,.5f),.7f),swing+.08f,.5f,.5f);
        s.Lasts(pour+1.25f);

        // The miasma crosses in world axes: out of the box, over to each foe, and it settles there.
        var air=c.Stage(born,Vector3.Zero);
        var mouth=W(at)+SZ*(1.7f*size)+W(face)*(.7f*size);
        var fog=pale.Lerp(main,.45f);
        for(int i=0;i<3;i++){
            var gust=air.Light($"Outpour {i}",mouth,2.4f+.5f*i,fog,Surface.Smoke,.6f);
            Brief(gust,swing+.1f+.06f*i,.6f,.4f);gust.Travel=W(face)*1.2f+SZ*.3f;gust.Lavish=i==2;
        }
        int order=0;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            var chest=feet+SZ*1.05f;
            for(int i=0;i<3;i++){
                var lobe=air.Light($"Miasma {m}/{i}",mouth,2+.35f*i,fog,Surface.Smoke,.6f);
                Arc(lobe,mouth,chest+SZ*(.25f*i),.5f+.25f*i,8);
                Brief(lobe,swing+.03f+.05f*i+.02f*order,.3f,.5f);lobe.Lavish=i==2;
            }
            var pall=air.Light($"Pall {m}",chest,2.7f,fog,Surface.Smoke,.55f);
            Brief(pall,pour+.08f,1,.6f);pall.Travel=SZ*.4f;
            var stain=air.Floor($"Rot {m}",feet+SZ*.06f,2.6f,Rgb(.03f,.06f,.03f),Surface.Veil,.7f);
            stain.Blend=Blend.Alpha;stain.StartAt=pour+.02f;stain.FadeIn=.2f;
            Brief(air.Floor($"Taint {m}",feet+SZ*.1f,3,main,Surface.Wave,.8f),pour+.04f,.5f,.2f).Lavish=true;
            Brief(air.Light($"Sickness {m}",chest,2,light,Surface.Starburst,.85f),pour,.24f,.3f);
            for(int i=0;i<5;i++){
                float a=i*2.4f+order;
                var top=chest+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.9f);
                var drip=air.Add($"Drip {m}/{i}",Shape.Sphere,top,.12f,.2f,main,Surface.Plasma,default,.9f);
                drip.Path.AddRange([top,top with{Z=.12f}]);
                Brief(drip,pour+.14f+.07f*i,.34f);drip.Lavish=i>2;
            }
            order++;
        }
        air.Lasts(pour+1.4f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,3);
        Quake(c,born+.03f,.06f,.3f);
        return hit;
    }

    // ── Quillboar Scout · Quill ambush · quill ball ──────────────────────────
    // As the scout closes, a bristling ball bursts from a scrape in the ground,
    // rolls in beside the victim and fires its quills in three rings, one for
    // each hit. Bare, it rolls back to its hole.
    float SculptQuillboarScout(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color hide=Rgb(.2f,.14f,.1f),band=Rgb(.42f,.28f,.15f),ivory=Rgb(.93f,.87f,.7f),litter=Rgb(.5f,.44f,.36f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.8f),first=hit-born;
        c.Beats(formed:born+.46f,act:hit-.06f,settle:hit+.46f,end:hit+1.15f);
        int victim=c.Marks[0];
        float size=Math.Clamp(bodies[victim]/2.1f,1,1.35f);
        // It comes in along the most open line to the victim, clear of the scout and of every other unit.
        // Stage +X runs from the victim out to the hole.
        var lane=K4Open(Places[victim],1,3.3f*size,K4Stand(c),victim,c.Who.Id);
        var s=c.Stage(born,Places[victim],Heading(lane),size);
        const float r=.5f;
        Vector3 rest=new(1.05f,0,r),hole=new(3.1f,0,r);
        Ground(s,hole with{Z=0},1.5f,main,light,false,first+1.3f);
        var shadow=s.Floor("Shadow",rest with{Z=.05f},2.2f,Rgb(.03f,.02f,.02f),Surface.Veil,.6f);
        shadow.Blend=Blend.Alpha;shadow.StartAt=.34f;shadow.Duration=first+.3f;shadow.EndAtDuration=true;shadow.FadeIn=.12f;shadow.FadeOut=.2f;
        var ball=s.Hub("Ball",rest);
        ball.Path.AddRange([hole-SZ*1.3f,hole,rest,rest,hole,hole-SZ*1.4f]);
        ball.PathAt.AddRange([.02f,.12f,.44f,first+.52f,first+.84f,first+.98f]);
        var axle=SZ.Cross((rest-hole).Normalized());
        float[] bursts=[first,first+.2f,first+.4f];
        // It turns as far as it has travelled, and bristles at each burst.
        ball.Animate=(p,t)=>{
            float puff=1;
            foreach(float burst in bursts)puff+=.28f*Math.Max(0,1-MathF.Abs(t-burst)/.07f);
            p.Node.Basis=new Basis(axle,(p.Node.Position-hole).Length()/r).Scaled(Vector3.One*puff);
        };
        On(s.Ovoid("Core",rest,SZ,r*1.7f,r*1.7f,hide,Surface.Plasma),ball);
        On(s.Ovoid("Ember within",rest,SZ,r*1.8f,r*1.8f,main,Surface.Plasma,.3f),ball).UvScroll=new(.2f,.1f);
        for(int i=0;i<28;i++){
            float lift=1-2*(i+.5f)/28,flat=MathF.Sqrt(1-lift*lift),turn=i*2.399963f,len=.5f+.12f*(i%4);
            var d=new Vector3(flat*MathF.Cos(turn),flat*MathF.Sin(turn),lift);
            Vector3 a=rest+d*(r*.78f),mid=a+d*(len*.5f),end=a+d*len;
            // A third of the quills go with each burst, so the ball is bare after the last.
            float gone=bursts[i%3];
            foreach(var quill in new[]{s.Limb($"Quill {i}",a,mid,.11f,band,Surface.Bark),s.Limb($"Quill tip {i}",mid,end,.1f,ivory,Surface.Ivory,kind:Shape.Cone)}){
                On(quill,ball);quill.EndAtDuration=true;quill.Duration=gone;quill.FadeOut=0;quill.Segments=6;
            }
        }
        for(int i=0;i<8;i++){
            float turn=i*MathF.Tau/8+.2f;
            var d=new Vector3(MathF.Cos(turn),MathF.Sin(turn),.5f-.25f*(i%3)).Normalized();
            On(s.Limb($"Stub {i}",rest+d*(r*.75f),rest+d*(r*.75f+.2f),.13f,band,Surface.Bark,kind:Shape.Cone),ball).Segments=6;
        }
        for(int i=0;i<4;i++){
            var trail=s.Light($"Roll dust {i}",hole.Lerp(rest,.2f+.25f*i) with{Z=.3f},1.3f,litter,Surface.Smoke,.45f);
            Brief(trail,.14f+.08f*i,.5f,.5f);trail.Travel=SZ*.5f;trail.Lavish=i%2==1;
        }
        for(int n=0;n<3;n++){
            float at=bursts[n];
            for(int k=0;k<10;k++){
                float turn=k*MathF.Tau/10+n*.31f;
                var d=new Vector3(MathF.Cos(turn),MathF.Sin(turn),.1f+.18f*(k%3)).Normalized();
                Vector3 from=rest+d*.55f,to=rest+d*(2.5f+.4f*(k%2));
                var shot=s.Limb($"Shot {n}/{k}",from,from+d*.75f,.1f,ivory,Surface.Ivory,kind:Shape.Cone);
                shot.Segments=6;shot.Path.AddRange([from,to]);
                Brief(shot,at,.2f);shot.FadeOut=.04f;shot.Lavish=k%2==1;
                if(k%3==0)Brief(s.Streak($"Shot wake {n}/{k}",from,to,.3f,main,.8f),at,.2f,.5f).Lavish=k!=0;
            }
            Brief(s.Light($"Burst {n}",rest,2.7f,light,Surface.Starburst,.95f),at-.02f,.2f,.3f);
            Brief(s.Floor($"Burst ring {n}",rest with{Z=.1f},3.6f,main,Surface.Wave,.8f),at,.36f,.2f).Lavish=n==1;
            // The quills that find the victim.
            Brief(s.Streak($"Volley {n}",rest with{Z=1},new(.1f,0,1+.15f*n),.7f,light,.95f),at,.16f,.5f);
            Brief(s.Light($"Stuck {n}",new(0,0,1.05f+.12f*n),2.2f,light,Surface.Starburst,.9f),at+.03f,.2f,.3f);
        }
        s.Lasts(first+1.3f);
        var fx=Sparks(c,Places[victim],hit);
        Flash(fx,c.Pal,Up,0,.3f,3);
        Scatter(fx,c.Pal,Up*.6f,0,.6f,18);
        Quake(c,born+.12f,.04f,.3f);
        return hit;
    }

    // ── Highland Wyvern · Stinger dive · stinger ─────────────────────────────
    // As the wyvern dives in, a great segmented tail breaks the ground behind
    // the enemy line, arches over it with its barb dripping, then whips down
    // at one end and rakes the whole length of the line on the hit.
    float SculptHighlandWyvern(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color chitin=Rgb(.3f,.17f,.3f),ridge=Rgb(.5f,.3f,.44f),horn=Rgb(.15f,.1f,.14f),gland=Rgb(.8f,.46f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),rake=hit-born;
        c.Beats(formed:born+.32f,act:hit-.16f,settle:hit+.12f,end:hit+1.25f);
        // Stage +X runs along the line and +Y is the side away from the camera, where the tail is rooted.
        var along=K4Along(c);
        if(Vector3.Up.Cross(along).Dot(K4Far)<0)along=-along;
        var across=Vector3.Up.Cross(along);
        float span=c.Marks.Max(m=>MathF.Abs((Places[m]-c.Centre).Dot(along)));
        float back=c.Marks.Max(m=>(Places[m]-c.Centre).Dot(across))+2.3f;
        var planted=K4Clear(c.Centre+across*back,across,1.4f,K4Stand(c))-c.Centre;
        var root=new Vector3(planted.Dot(along),planted.Dot(across),0);
        back=root.Y;
        var s=c.Stage(born,c.Centre,Heading(along));
        float near=-span-.3f,far=span+.4f;
        Ground(s,root,2.4f,main,light,false,rake+1.2f);
        // Where the barb is: poised over the line, drawn back to one end, down on the first foe, along the line, then recoiled.
        Vector3 poised=new(root.X*.4f,back*.35f,3.3f);
        (float At,Vector3 Tip)[] keys=[
            (0,poised),(rake-.34f,poised),(rake-.16f,new Vector3(near-.4f,back*.3f,3.9f)),
            (rake-.03f,new Vector3(near,0,.55f)),(rake+.1f,new Vector3(far,0,.5f)),(rake+.3f,new Vector3(far+.3f,back*.2f,1.1f)),
            (rake+.56f,poised),(rake+3,poised)];
        // The whole tail follows one curve from its root to the barb. It comes up
        // out of the ground and goes back the same way.
        Vector3 Curve(float t,float u,out Vector3 tangent,out Vector3 flank)
        {
            int k=1;
            while(k<keys.Length-1&&t>keys[k].At)k++;
            float f=Math.Clamp((t-keys[k-1].At)/Math.Max(.0001f,keys[k].At-keys[k-1].At),0,1);
            f=k==3?f*f:f*f*(3-2*f);
            var tip=keys[k-1].Tip.Lerp(keys[k].Tip,f);
            float sunk=t<.3f?1-t/.3f:Math.Clamp((t-rake-.62f)/.34f,0,1);
            sunk=sunk*sunk*(3-2*sunk)*5.4f;
            // The curve stays in the upright plane through the root and the barb.
            var reach=tip-root;reach.Z=0;reach=reach.Normalized();
            flank=SZ.Cross(reach);
            Vector3 a=root-SZ*.4f,b=a+SZ*3.3f-reach*.8f,d=tip-reach*1.4f+SZ*1.5f;
            float v=1-u;
            tangent=(b-a)*(3*v*v)+(d-b)*(6*v*u)+(tip-d)*(3*u*u);
            return a*(v*v*v)+b*(3*v*v*u)+d*(3*v*u*u)+tip*(u*u*u)-SZ*sunk;
        }
        void Ride(Piece hub,float u)
        {
            hub.Animate=(p,t)=>{
                var spot=Curve(t,u,out var heading,out var flank);
                var x=heading.Normalized();
                p.Node.Position=spot;
                p.Node.Basis=new Basis(x,flank,x.Cross(flank));
            };
        }
        const int joints=9;
        for(int i=0;i<joints;i++){
            float w=1-.055f*i,len=.98f-.02f*i;
            var hub=s.Hub($"Segment {i}",default);
            Ride(hub,(i+.5f)/(joints+.6f));
            On(s.Ovoid($"Shell {i}",default,SX,w,len,chitin,Surface.Plasma),hub);
            On(s.Ovoid($"Ridge {i}",new(0,0,w*.26f),SX,w*.74f,len*.8f,ridge,Surface.Runestone),hub);
            for(int side=-1;side<=1;side+=2)
                On(s.Limb($"Barb {i}/{side}",new(0,side*w*.38f,0),new(-.16f,side*(w*.38f+.36f),.1f),.17f,horn,Surface.Runestone,kind:Shape.Cone),hub).Segments=6;
            On(K4Ring(s,$"Joint {i}",new(-len*.46f,0,0),SX,w*.86f,.1f,main,Surface.Plasma,.5f),hub).Lavish=i%2==1;
        }
        var sting=s.Hub("Stinger",default);
        Ride(sting,1);
        On(s.Ovoid("Bulb",new(.25f,0,0),SX,.9f,1.15f,gland,Surface.Plasma),sting);
        On(s.Ovoid("Venom",new(.25f,0,0),SX,.98f,1.22f,main,Surface.Plasma,.4f),sting).UvScroll=new(.25f,.1f);
        On(s.Limb("Neck",new(.7f,0,-.05f),new(1.15f,0,-.3f),.36f,horn,Surface.Runestone),sting);
        On(s.Limb("Hook",new(1.15f,0,-.3f),new(1.3f,0,-1.05f),.32f,Bone,Surface.Ivory,kind:Shape.Cone),sting);
        On(s.Limb("Spur",new(.95f,0,-.3f),new(.85f,0,-.72f),.16f,Bone,Surface.Ivory,kind:Shape.Cone),sting).Segments=6;
        On(s.Light("Bead",new(1.3f,0,-1.05f),.7f,light,Surface.Spark,1),sting);
        On(s.Light("Venom glow",new(.3f,0,0),2,main,Surface.Corona,.6f),sting);
        // It drips while it hangs.
        for(int i=0;i<2;i++){
            var top=poised with{Z=1.9f};
            var drip=s.Add($"Drip {i}",Shape.Sphere,top,.14f,.24f,main,Surface.Plasma,default,.9f);
            drip.Path.AddRange([top,top with{Z=.1f}]);
            Brief(drip,.34f+.1f*i,.2f);drip.Lavish=i==1;
            Brief(s.Floor($"Spatter {i}",top with{Z=.08f},1.1f,main,Surface.Wave,.7f),.54f+.1f*i,.3f,.3f).Lavish=true;
        }
        Brief(s.Streak("Whip",new(near-.4f,back*.3f,3.6f),new(near,0,.6f),1,main,.8f),rake-.14f,.2f,.5f);
        Brief(s.Streak("Rake",new(near-.7f,0,.6f),new(far+.5f,0,.6f),1.4f,light,.95f),rake-.03f,.3f,.4f);
        // The Edge artwork runs up the card, so the card is laid flat with its height along the line.
        Brief(s.Add("Furrow",Shape.Rect,new((near+far)*.5f,0,.08f),1.3f,far-near+2,main,Surface.Edge,new(90,0,90),.85f),rake,.8f);
        for(int i=0;i<5;i++){
            var dust=s.Light($"Rake dust {i}",new(near+(far-near)*i/4f,0,.4f),2,Rgb(.5f,.45f,.42f),Surface.Smoke,.45f);
            Brief(dust,rake+.025f*i,.8f,.5f);dust.Travel=SZ*.8f;dust.Lavish=i%2==1;
        }
        s.Lasts(rake+1.2f);
        foreach(int m in c.Marks){
            // Each foe is cut as the barb reaches it.
            float order=Math.Clamp(((Places[m]-c.Centre).Dot(along)+span)/Math.Max(.5f,2*span),0,1);
            var cut=c.Stage(hit+.09f*order,Places[m],Heading(along));
            Brief(cut.Light("Sting",new(0,0,1.05f),2.6f,light,Surface.Starburst,.95f),-.02f,.24f,.3f);
            Brief(cut.Streak("Slash",new(-1.2f,0,1),new(1.3f,0,.9f),.8f,light,.95f),-.02f,.2f,.5f);
            Brief(cut.Floor("Gouge",new(0,0,.1f),2.6f,main,Surface.Fracture,.9f),0,.7f);
            Brief(cut.Floor("Ring",new(0,0,.14f),3.2f,main,Surface.Wave,.8f),0,.4f,.15f).Lavish=true;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.6f;
                var bead=cut.Add($"Venom bead {i}",Shape.Sphere,default,.14f,.14f,main,Surface.Plasma,default,.9f);
                Arc(bead,new(0,0,1),new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.5f,6);
                Brief(bead,.02f*i,.4f);bead.Lavish=i>1;
            }
            cut.Lasts(.75f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        Scatter(fx,c.Pal,Up*.3f,0,.7f,26,true);
        Quake(c,born+.02f,.07f,.3f);
        return hit;
    }

    // ── Harvest Reaper · Reaping blades · thresher ───────────────────────────
    // As the reaper closes, a harvesting machine heaves up out of a furrow
    // beside the victim, its reel turning. It rolls through the victim, back and
    // through again, one pass for each hit, and sinks into a furrow on the other side.
    float SculptHarvestReaper(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color wood=Rgb(.5f,.36f,.2f),old=Rgb(.34f,.24f,.14f),iron=Rgb(.22f,.22f,.25f),steel=Rgb(.64f,.67f,.72f),straw=Rgb(.9f,.76f,.36f),paint=Rgb(.6f,.17f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),pass=hit-born;
        c.Beats(formed:born+.3f,act:hit-.22f,settle:hit+.46f,end:hit+1.3f);
        int victim=c.Marks[0];
        // It runs along the most open line through the victim, clear of the reaper and of every
        // other unit. Stage +X is the first pass. The line is set a little off the victim, away from the reaper.
        var stand=K4Stand(c);
        var run=K4Open(Places[victim],-4,4,stand,victim,c.Who.Id);
        var off=Vector3.Up.Cross(run);
        if(off.Dot(stand-Places[victim])>0)off=-off;
        var s=c.Stage(born,Places[victim]+off*.35f,Heading(run),.85f);
        Vector3 home=new(-2.5f,0,0),beyond=new(2.5f,0,0),cross=Vector3.Zero;
        Ground(s,home,2.5f,main,light,false,pass+1.3f);
        // The furrow it leaves by opens only as it gets there.
        int before=s.Pieces.Count;
        Ground(s,beyond,2.5f,main,light,false,1);
        foreach(var later in s.Pieces.Skip(before))later.StartAt+=pass+.34f;
        // Machine axes: forward is the first pass, along +X. The axle runs along Y.
        Vector3 P(float forward,float across,float up)=>home+new Vector3(forward,across,up);
        var cart=s.Hub("Cart",home);
        cart.Path.AddRange([home-SZ*2.3f,home,home,cross,cross+SX*1.8f,cross,cross-SX*1.8f,cross,beyond,beyond,beyond-SZ*2.5f]);
        cart.PathAt.AddRange([.02f,.28f,pass-.22f,pass,pass+.1f,pass+.2f,pass+.3f,pass+.4f,pass+.62f,pass+.74f,pass+1.02f]);
        Piece C(Piece p){On(p,cart);return p;}
        C(K4Beam(s,"Axle",P(0,-1.05f,.62f),P(0,1.05f,.62f),.14f,iron,Surface.Runestone));
        foreach(int side in new[]{-1,1}){
            var wheel=C(K4Wheel(s,side<0?"near":"off",P(0,side*1.14f,.62f),SY,.62f,wood,iron));
            wheel.Animate=(p,t)=>p.Node.Basis=new Basis(SY,(cart.Node.Position.X-home.X)/.62f);
            C(K4Beam(s,$"Rail {side}",P(-.9f,side*.8f,.8f),P(1.3f,side*.8f,.8f),.16f,wood));
            C(s.Limb($"Reel arm {side}",P(.5f,side*.86f,.86f),P(1.3f,side,1.3f),.09f,iron,Surface.Runestone));
        }
        C(K4Beam(s,"Front beam",P(1.3f,-.8f,.8f),P(1.3f,.8f,.8f),.16f,old));
        C(K4Beam(s,"Rear beam",P(-.9f,-.8f,.8f),P(-.9f,.8f,.8f),.16f,old));
        C(K4Beam(s,"Tongue",P(-.9f,0,.78f),P(-2.2f,0,.5f),.13f,old));
        C(K4Beam(s,"Singletree",P(-2.2f,-.5f,.5f),P(-2.2f,.5f,.5f),.1f,wood));
        C(s.Limb("Seat post",P(-.5f,.3f,.86f),P(-.78f,.3f,1.5f),.08f,iron,Surface.Runestone));
        C(s.Ovoid("Seat",P(-.8f,.3f,1.55f),SZ,.56f,.16f,paint,Surface.Runestone));
        C(K4Card(s,"Apron",P(.5f,0,.56f),SY,SX,1.7f,1.5f,paint,Surface.Bark));
        // The reel: a shaft, two five-armed spiders and five slats, turning about the axle's direction.
        var reel=C(s.Hub("Reel",P(1.3f,0,1.3f)));
        reel.SpinDegreesPerSecond=780;
        On(s.Limb("Reel shaft",P(1.3f,-1,1.3f),P(1.3f,1,1.3f),.12f,iron,Surface.Runestone),reel);
        for(int k=0;k<5;k++){
            float turn=k*MathF.Tau/5;
            var arm=new Vector3(MathF.Cos(turn),0,MathF.Sin(turn))*.66f;
            foreach(int end in new[]{-1,1})
                On(s.Limb($"Spider {k}/{end}",P(1.3f,end*.92f,1.3f),P(1.3f,end*.92f,1.3f)+arm,.07f,wood,Surface.Bark),reel).Segments=6;
            On(K4Beam(s,$"Slat {k}",P(1.3f,-.96f,1.3f)+arm,P(1.3f,.96f,1.3f)+arm,.12f,k%2==0?wood:old),reel);
        }
        // The cutter bar, its guards, and the sickle that shuttles behind them.
        C(K4Beam(s,"Cutter bar",P(1.55f,-1.02f,.3f),P(1.55f,1.02f,.3f),.12f,iron,Surface.Runestone));
        for(int k=0;k<11;k++)
            C(s.Limb($"Guard {k}",P(1.55f,-.95f+.19f*k,.3f),P(1.96f,-.95f+.19f*k,.27f),.14f,steel,Surface.Runestone,kind:Shape.Cone)).Segments=6;
        var sickle=C(s.Hub("Sickle",P(1.6f,0,.34f)));
        sickle.Animate=(p,t)=>p.Node.Position+=SY*(.09f*MathF.Sin(t*64));
        for(int k=0;k<6;k++)
            On(s.Limb($"Knife {k}",P(1.6f,-.85f+.34f*k,.36f),P(1.92f,-.85f+.34f*k,.36f),.2f,light.Lerp(steel,.6f),Surface.Runestone,kind:Shape.Cone),sickle).Segments=6;
        var gleam=C(s.Light("Gleam",P(1.9f,0,.4f),1.2f,light,Surface.Starburst,.8f));
        gleam.StartAt=.3f;gleam.FlashEvery=.21f;gleam.FlashOn=.08f;
        // Wheel ruts, then chaff at each pass.
        for(int k=-1;k<=1;k+=2){
            // The Veil card is laid flat with its height along the run.
            var rut=s.Add($"Rut {k}",Shape.Rect,new(0,k*1.14f,.06f),.4f,6.4f,Rgb(.05f,.035f,.02f),Surface.Veil,new(90,0,90));
            rut.StartAt=pass-.2f;rut.FadeIn=.15f;
        }
        for(int n=0;n<3;n++){
            float at=pass+.2f*n,way=n%2==0?1:-1;
            Brief(s.Light($"Reaped {n}",new(0,0,1.05f),2.7f,light,Surface.Starburst,.95f),at-.02f,.2f,.3f);
            Brief(s.Streak($"Swathe {n}",new(-way*1.5f,-.3f,.5f),new(way*1.5f,-.3f,.5f),1,main,.9f),at-.03f,.2f,.5f);
            Brief(s.Floor($"Stubble ring {n}",new(0,0,.12f),3.4f,main,Surface.Wave,.8f),at,.36f,.2f).Lavish=n==1;
            var dust=s.Light($"Chaff dust {n}",new(way*.4f,0,.6f),2.2f,straw.Lerp(Rgb(.6f,.55f,.5f),.5f),Surface.Smoke,.45f);
            Brief(dust,at,.6f,.5f);dust.Travel=new Vector3(way*.8f,0,.7f);
            for(int k=0;k<9;k++){
                float turn=k*2.399963f;
                var stalk=s.Add($"Chaff {n}/{k}",Shape.BevelBlock,default,.5f,.05f,straw,Surface.Bark,new(k*40,30,k*70));
                Arc(stalk,new(0,-.2f,.8f),new(way*(1+.25f*(k%4))+.5f*MathF.Cos(turn),-.2f+.9f*MathF.Sin(turn),.08f),1.2f+.25f*(k%4),8);
                Brief(stalk,at+.01f*k,.5f+.04f*(k%3));stalk.FadeOut=.06f;stalk.SwingDegrees=420;stalk.Lavish=k>4;
            }
        }
        s.Lasts(pass+1.3f);
        var fx=Sparks(c,Places[victim],hit);
        Flash(fx,c.Pal,Up,0,.3f,4);
        Scatter(fx,c.Pal,Up*.5f,0,.7f,20,true);
        Quake(c,hit-.22f,.05f,.2f);
        return hit;
    }

    // ── Clockwork Walker · Siege pattern · cannon ────────────────────────────
    // A bronze field cannon on a wheeled carriage rises ahead of the walker, its
    // cogs turning. The barrel lifts, the fuse burns down, and it fires twice:
    // on the hit and a fifth of a second after.
    float SculptClockworkWalker(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bronze=Rgb(.78f,.54f,.24f),brass=Rgb(.92f,.74f,.32f),blue=Rgb(.18f,.3f,.56f),wood=Rgb(.36f,.26f,.16f),iron=Rgb(.2f,.2f,.24f),soot=Rgb(.08f,.07f,.07f),smoke=Rgb(.32f,.3f,.29f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),land=hit-born,fire=land-.08f,again=fire+.2f;
        c.Beats(formed:born+.45f,act:hit-.1f,settle:hit+.28f,end:hit+1.3f);
        var dir=K4Dir(c);
        // Ahead of the walker in the open ground between the lines, a step to the side away from the camera.
        var beside=Vector3.Up.Cross(dir);
        if(beside.Dot(K4Far)<0)beside=-beside;
        var at=K4Clear(c.Source+dir*2.3f+beside*1.1f,dir,1.4f);
        var aim=c.Centre-at;aim.Y=0;
        if(aim.LengthSquared()<.01f)aim=dir;
        const float size=1.1f;
        var s=c.Stage(born,at,Heading(aim),size);
        float range=Math.Max(3,aim.Length()/size);
        Ground(s,Vector3.Zero,3,main,light,false,land+1.25f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*2.5f,Vector3.Zero,Vector3.Zero,-SZ*2.7f]);
        rise.PathAt.AddRange([.04f,.34f,land+.62f,land+.96f]);
        Piece R(Piece p,float late=0){On(p,rise);p.StartAt=late;return p;}
        // Everything that jumps back with each shot rides the recoil.
        var kick=On(s.Hub("Recoil",default),rise);
        kick.Path.AddRange([Vector3.Zero,Vector3.Zero,-SX*.5f,-SX*.12f,-SX*.12f,-SX*.62f,-SX*.2f]);
        kick.PathAt.AddRange([0,fire,fire+.05f,fire+.19f,again,again+.05f,again+.42f]);
        Piece K(Piece p,float late=0){On(p,kick);p.StartAt=late;return p;}
        foreach(int side in new[]{-1,1}){
            float y=side*.44f;
            K(K4Beam(s,$"Cheek {side}",new(-.55f,y,.72f),new(.75f,y,.96f),.26f,wood));
            K(K4Beam(s,$"Capsquare {side}",new(-.05f,y,1.15f),new(.42f,y,1.15f),.1f,iron,Surface.Runestone),.05f);
            K(K4Beam(s,$"Cheek strap {side}",new(.05f,y+side*.15f,.72f),new(.05f,y+side*.15f,1.12f),.06f,brass,Surface.Runestone),.06f);
            var wheel=K(K4Wheel(s,side<0?"near":"off",new(0,side*1.02f,.62f),SY,.62f,wood,iron));
            wheel.Animate=(p,t)=>p.Node.Basis=new Basis(SY,kick.Node.Position.X/.62f);
        }
        K(K4Beam(s,"Axle",new(0,-.98f,.62f),new(0,.98f,.62f),.16f,iron,Surface.Runestone));
        K(K4Beam(s,"Trail",new(-.45f,0,.74f),new(-2,0,.18f),.3f,wood));
        K(K4Beam(s,"Spade",new(-2,-.24f,.15f),new(-2,.24f,.15f),.16f,iron,Surface.Runestone),.04f);
        K(K4Ring(s,"Lunette",new(-2.2f,0,.18f),SZ,.32f,.25f,iron),.05f);
        K(s.Add("Wedge",Shape.BevelBlock,new(-.5f,0,.92f),.5f,.2f,wood,Surface.Bark,new(0,-14,0)),.06f);
        // The clockwork: two meshed cogs on the near cheek and a winding key on the trail.
        (Vector3 At,float Radius,float Speed)[] cogs=[(new Vector3(.12f,-.64f,.8f),.27f,5.2f),(new Vector3(-.33f,-.64f,.93f),.2f,-7)];
        for(int g=0;g<cogs.Length;g++){
            var (centre,radius,speed)=cogs[g];
            var cog=K(s.Hub($"Cog {g}",centre),.08f);
            cog.Animate=(p,t)=>p.Node.Basis=new Basis(SY,t*speed);
            On(K4Ring(s,$"Cog rim {g}",centre,SY,radius*2,.34f,brass),cog);
            On(s.Ovoid($"Cog boss {g}",centre,SY,radius*.7f,.16f,blue,Surface.Runestone),cog);
            for(int k=0;k<8;k++){
                float turn=k*MathF.Tau/8;
                On(s.Ovoid($"Tooth {g}/{k}",centre+new Vector3(MathF.Cos(turn),0,MathF.Sin(turn))*(radius+.04f),SY,.1f,.12f,brass,Surface.Runestone),cog).Segments=8;
            }
        }
        var key=K(s.Hub("Winding key",new(-1.2f,0,.95f)),.1f);
        key.Animate=(p,t)=>p.Node.Basis=new Basis(SZ,t*4.5f);
        On(s.Limb("Key stem",new(-1.2f,0,.5f),new(-1.2f,0,.98f),.07f,brass,Surface.Runestone),key);
        foreach(int side in new[]{-1,1})On(K4Ring(s,$"Key bow {side}",new(-1.2f,side*.15f,1.1f),SX,.28f,.25f,brass),key);
        // The barrel turns on its trunnions: it lifts to aim and bucks at each shot.
        var barrel=K(s.Hub("Barrel",new(.18f,0,1.06f)));
        barrel.Hinge=SY;
        barrel.Turn.AddRange([(0,8),(.5f,8),(fire-.3f,-11),(fire,-11),(fire+.04f,-19),(fire+.18f,-11),(again,-11),(again+.04f,-19),(again+.22f,-11),(land+.5f,-11),(land+.62f,6)]);
        Piece B(Piece p,float late=0){On(p,barrel);p.StartAt=late;return p;}
        B(s.Limb("Chase",new(-.72f,0,1.06f),new(1.5f,0,1.06f),.44f,bronze,Surface.Bronze));
        B(s.Limb("Reinforce",new(-.72f,0,1.06f),new(.22f,0,1.06f),.55f,bronze,Surface.Bronze));
        (float X,float Wide)[] rings=[(-.7f,.62f),(.22f,.6f),(.86f,.52f)];
        for(int k=0;k<rings.Length;k++)B(K4Ring(s,$"Barrel ring {k}",new(rings[k].X,0,1.06f),SX,rings[k].Wide,.16f,brass),.04f);
        B(K4Ring(s,"Blue band",new(.55f,0,1.06f),SX,.5f,.2f,blue),.05f);
        B(s.Ovoid("Muzzle swell",new(1.46f,0,1.06f),SX,.62f,.42f,bronze,Surface.Bronze));
        B(K4Ring(s,"Muzzle ring",new(1.62f,0,1.06f),SX,.56f,.16f,brass),.05f);
        B(s.Ovoid("Bore",new(1.66f,0,1.06f),SX,.34f,.1f,soot,Surface.Plain));
        B(s.Ovoid("Cascabel",new(-.86f,0,1.06f),SX,.36f,.3f,bronze,Surface.Bronze));
        B(s.Ovoid("Knob",new(-1.04f,0,1.06f),SX,.22f,.22f,brass,Surface.Runestone));
        B(s.Limb("Trunnions",new(.18f,-.52f,1.06f),new(.18f,.52f,1.06f),.17f,bronze,Surface.Bronze));
        foreach(int side in new[]{-1,1})B(K4Ring(s,$"Dolphin {side}",new(.32f,side*.13f,1.31f),SY,.22f,.26f,brass),.06f);
        B(s.Limb("Vent",new(-.46f,0,1.3f),new(-.46f,0,1.44f),.1f,brass,Surface.Runestone,kind:Shape.Cone));
        var fuse=B(s.Light("Fuse",new(-.46f,0,1.46f),.6f,light,Surface.Spark,1),.5f);
        fuse.FlashEvery=.09f;fuse.FlashOn=.06f;fuse.Sparks=(light,24,1.2f,1.1f);
        fuse.EndAtDuration=true;fuse.Duration=again-.5f;
        for(int i=0;i<3;i++)R(s.Ovoid($"Shot {i}",new(-.95f+.3f*(i%2)+(i==2?.15f:0),.82f,i==2?.44f:.18f),SZ,.3f,.3f,iron,Surface.Runestone),.1f);
        R(s.Limb("Rammer",new(-1.5f,-.7f,.1f),new(-.3f,-.82f,1.1f),.06f,wood,Surface.Bark),.12f).Lavish=true;
        // Two reports: flash, flame, a ring of smoke rolling out and the shell's line to the enemy.
        var muzzle=new Vector3(1.66f,0,1.36f);
        var target=new Vector3(range,0,.7f);
        for(int n=0;n<2;n++){
            float at2=n==0?fire:again;
            Brief(s.Light($"Muzzle flash {n}",muzzle+SX*.3f,3.4f,Colors.White.Lerp(light,.4f),Surface.Starburst,1),at2,.16f,.3f);
            Brief(s.Light($"Muzzle fire {n}",muzzle+SX*.8f,2.2f,light,Surface.Flame,1),at2,.2f,.4f);
            Brief(s.Streak($"Blast {n}",muzzle,muzzle+new Vector3(2.6f,0,.5f),1.4f,light,.95f),at2,.14f,.5f);
            var hoop=K4Ring(s,$"Smoke ring {n}",muzzle+SX*.3f,SX,.8f,.14f,main,Surface.Plain,.55f);
            Brief(hoop,at2,.45f);hoop.GrowTo=2.8f;hoop.Travel=new Vector3(2,0,.4f);hoop.Lavish=n==1;
            for(int i=0;i<3;i++){
                var cloud=s.Light($"Powder smoke {n}/{i}",muzzle+SX*(.5f+.45f*i),1.7f+.45f*i,smoke,Surface.Smoke,.7f);
                cloud.Blend=Blend.Alpha;Brief(cloud,at2+.03f*i,.95f,.5f);cloud.Travel=new Vector3(.9f,0,.9f);cloud.Lavish=i==2;
            }
            var shell=s.Ovoid($"Shell {n}",muzzle,SX,.26f,.26f,iron,Surface.Runestone);
            shell.Path.AddRange([muzzle,target]);Brief(shell,at2,.08f);shell.FadeOut=0;
            Brief(s.Streak($"Shell wake {n}",muzzle,target,.5f,main,.85f),at2,.16f,1);
            Brief(s.Light($"Vent flash {n}",new(-.46f,0,1.6f),1.2f,light,Surface.Starburst,.9f),at2-.02f,.14f,.3f).Lavish=true;
        }
        s.Lasts(land+1.25f);

        var ground=c.Stage(hit,c.Centre,Heading(c.Line),c.Spread/3.2f);
        Fissures(ground,main,light);
        Brief(ground.Light("Shell burst",new(0,0,1),7,Colors.White.Lerp(light,.4f),Surface.Starburst,1),-.02f,.34f,.3f);
        Brief(ground.Light("Second burst",new(.6f,.5f,.9f),5.6f,light,Surface.Starburst,1),.18f,.3f,.3f);
        Brief(ground.Floor("Second ring",new(0,0,.18f),7,light,Surface.Wave,.85f),.2f,.5f,.12f);
        for(int i=0;i<4;i++){
            var pall=ground.Light($"Burst smoke {i}",new(1.2f*MathF.Cos(i*1.7f),1.2f*MathF.Sin(i*1.7f),.8f),2.6f,smoke,Surface.Smoke,.6f);
            pall.Blend=Blend.Alpha;Brief(pall,.04f*i+(i>1?.2f:0),1,.5f);pall.Travel=SZ*1.3f;pall.Lavish=i%2==1;
        }
        for(int i=0;i<8;i++){
            float a=i*2.399963f,flung=1.6f+.5f*(i%3);
            var shard=ground.Add($"Shrapnel {i}",Shape.BevelBlock,default,.24f,.12f,iron,Surface.Runestone,new(i*40,25,i*70));
            Arc(shard,new(0,0,.5f),new(flung*MathF.Cos(a),flung*MathF.Sin(a),.1f),1+.3f*(i%3),8);
            Brief(shard,(i%2==0?0:.2f)+.01f*i,.5f);shard.FadeOut=.06f;shard.SwingDegrees=360;shard.Lavish=i>3;
        }
        ground.Lasts(1.25f);
        foreach(int m in c.Marks){
            var echo=c.Stage(hit+.2f,Places[m]);
            Brief(echo.Light("Second shot",new(0,0,1),2.5f,light,Surface.Starburst,.9f),0,.26f,.3f);
            Brief(echo.Floor("Ring",new(0,0,.15f),3,main,Surface.Wave,.8f),0,.4f,.15f).Lavish=true;
            for(int i=0;i<3;i++){
                float a=i*2.1f+.4f;
                var chip=echo.Add($"Chip {i}",Shape.BevelBlock,default,.3f,.2f,soot*3f,Surface.Runestone,new(i*50,20,i*80));
                Arc(chip,new(0,0,.3f),new(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.12f),1,8);
                Brief(chip,.02f*i,.5f);chip.FadeOut=.06f;chip.SwingDegrees=300;chip.Lavish=i==2;
            }
            echo.Lasts(.6f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.2f,0,.9f,44,true);
        var report=Sparks(c,at+Vector3.Up*1.5f,born+fire);
        Flash(report,c.Pal,Vector3.Zero,0,.2f,5);
        Flash(report,c.Pal,Vector3.Zero,.2f,.2f,5);
        Quake(c,born+.04f,.06f,.3f);Quake(c,born+fire,.1f,.14f);
        return hit-.08f;
    }

    // ── Granite Watcher · Rampart · henge ────────────────────────────────────
    // A ring of tall grey stones, two pairs capped with lintels, rises around
    // the enemy line. Their runes light one after another, and at the hit a
    // cold flash joins them and frost climbs each foe.
    float SculptGraniteWatcher(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color granite=Rgb(.46f,.47f,.5f),weathered=Rgb(.36f,.37f,.41f),lichen=Rgb(.42f,.5f,.3f),frost=Rgb(.84f,.94f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),flash=hit-born;
        c.Beats(formed:born+.55f,act:hit-.1f,settle:hit+.12f,end:hit+1.3f);
        // The ring hugs the line: long along it, with +Y the side away from the camera.
        var along=K4Along(c);
        if(Vector3.Up.Cross(along).Dot(K4Far)<0)along=-along;
        var across=Vector3.Up.Cross(along);
        float wide=Math.Max(3.2f,c.Marks.Max(m=>MathF.Abs((Places[m]-c.Centre).Dot(along)))+1.9f);
        float deep=Math.Max(2.4f,c.Marks.Max(m=>MathF.Abs((Places[m]-c.Centre).Dot(across)))+1.7f);
        var s=c.Stage(born,c.Centre,Heading(along));
        Vector3 Site(float degrees)=>new(wide*MathF.Cos(Mathf.DegToRad(degrees)),deep*MathF.Sin(Mathf.DegToRad(degrees)),0);
        Ground(s,Site(90),2.4f,main,light,false,flash+1.25f);
        foreach(float pair in new[]{53f,127f})Ground(s,Site(pair),3.2f,main,light,false,flash+1.25f);
        // Two trilithons and the tall watcher stone stand behind the line. Lower stones close the ring in front.
        (float Angle,float Tall,float Girth)[] sites=[(8,2.5f,.8f),(42,3,.78f),(64,3,.78f),(90,3.5f,.95f),(116,3,.78f),(138,3,.78f),(172,2.5f,.8f),(212,1.9f,.72f),(270,1.7f,.7f),(328,1.9f,.72f)];
        int count=sites.Length;
        var runes=new Vector3[count];
        var carriers=new Piece[count];
        float sink=flash+.62f;
        for(int i=0;i<count;i++){
            var (angle,tall,girth)=sites[i];
            bool capped=tall==3,rooted=capped||angle==90;
            float late=.04f*i;
            var foot=Site(angle);
            var inward=(-foot).Normalized();
            var side=SZ.Cross(inward);
            var tint=i%2==0?granite:weathered;
            if(!rooted){
                var dark=s.Floor($"Footing {i}",foot+SZ*.05f,girth*3,Rgb(.035f,.02f,.02f),Surface.Veil,.8f);
                dark.Blend=Blend.Alpha;dark.StartAt=late;dark.FadeIn=.12f;
                var cracks=s.Floor($"Footing cracks {i}",foot+SZ*.07f,girth*3.4f,main,Surface.Fracture,.9f);
                cracks.StartAt=late;cracks.FadeIn=.1f;cracks.GrowFrom=.4f;cracks.Duration=.25f;
                Brief(s.Floor($"Footing break {i}",foot+SZ*.09f,girth*3.6f,light,Surface.Fracture,1),late,.6f,.4f);
                var dust=s.Light($"Footing dust {i}",foot+SZ*.35f,girth*1.6f,Rgb(.5f,.47f,.45f),Surface.Smoke,.45f);
                Brief(dust,late+.05f,.8f,.5f);dust.Travel=SZ*.7f;dust.Lavish=true;
            }
            var rise=s.Hub($"Stone {i}",foot);
            // The old stones lean. The trilithon uprights stand true under their lintels.
            if(!capped){rise.Facing=Facing.Custom;rise.Euler=new(i*37%7-3,i*53%7-3,0);}
            rise.Path.AddRange([foot-SZ*(tall+.9f),foot,foot,foot-SZ*(tall+1.1f)]);
            rise.PathAt.AddRange([late,late+.3f,sink+.02f*i,sink+.34f+.02f*i]);
            carriers[i]=rise;
            Piece R(Piece p,float extra=0){On(p,rise);p.StartAt=late+extra;return p;}
            R(K4Block(s,$"Monolith {i}",foot-SZ*.4f,foot+SZ*(tall*.74f),girth,tint,inward));
            R(K4Block(s,$"Shoulder {i}",foot+SZ*(tall*.62f)+side*.05f,foot+SZ*tall+side*.05f,girth*.82f,tint*.92f,inward+side*.25f));
            if(!capped)R(s.Add($"Tip {i}",Shape.BevelBlock,foot+SZ*(tall+.05f)-side*.08f,girth*.6f,girth*.5f,tint*.85f,Surface.Runestone,new(i*20,15,i*50)),.02f);
            R(s.Add($"Chock {i}",Shape.BevelBlock,foot+side*(girth*.6f)+SZ*.12f,.5f,.34f,weathered*.85f,Surface.Runestone,new(0,8,i*40)),.03f).Lavish=i%2==1;
            R(K4Card(s,$"Lichen {i}",foot-SY*(girth*.5f+.03f)+SZ*(tall*.28f)+SX*.1f,SX,SZ,girth*.6f,.7f,lichen,Surface.Smoke),.03f).Lavish=true;
            // The rune is cut on both broad faces so it shows from the party's side wherever the stone stands.
            float lit=.62f+.055f*i;
            runes[i]=foot+SZ*(tall*.56f);
            foreach(int face in new[]{1,-1}){
                var rune=R(K4Card(s,$"Rune {i}/{face}",runes[i]+inward*(face*(girth*.5f+.03f)),side,SZ,girth*.66f,girth*1.2f,light,Surface.ThunderSigil,.95f),lit-late);
                rune.FadeIn=.12f;
            }
            var kindle=R(s.Light($"Rune light {i}",runes[i],girth*2.4f,main,Surface.Corona,.55f),lit-late);
            kindle.FadeIn=.15f;
            Brief(s.Light($"Kindle {i}",runes[i],girth*3,light,Surface.Starburst,.9f),lit,.22f,.3f).Lavish=i%2==1;
        }
        foreach(int first in new[]{1,4}){
            Vector3 a=Site(sites[first].Angle),b=Site(sites[first+1].Angle),run=(b-a).Normalized();
            var lintel=On(K4Block(s,$"Lintel {first}",a-run*.45f+SZ*3.25f,b+run*.45f+SZ*3.25f,.6f,granite*.95f,SZ),carriers[first+1]);
            lintel.StartAt=.04f*(first+1);
            var moss=On(K4Card(s,$"Lintel moss {first}",(a+b)*.5f+SZ*3.3f-SY*.33f,run,SZ,1.1f,.45f,lichen,Surface.Smoke),carriers[first+1]);
            moss.StartAt=.04f*(first+1);moss.Lavish=true;
        }
        // The cold flash: every rune answers at once and light runs from stone to stone.
        for(int i=0;i<count;i++){
            Vector3 a=runes[i],b=runes[(i+1)%count];
            Brief(s.Streak($"Bond {i}",a,b,.7f,frost.Lerp(light,.4f),.95f),flash-.02f,.34f,.5f);
            Brief(s.Light($"Answer {i}",a,2.6f,frost,Surface.Starburst,1),flash-.03f,.26f,.3f);
            Brief(s.Streak($"Spoke {i}",a,new(0,0,1.2f),.5f,light,.8f),flash-.01f,.26f,.5f).Lavish=i%3!=0;
        }
        var hush=s.Floor("Cold ring",new(0,0,.12f),wide*2.3f,frost.Lerp(main,.3f),Surface.Wave,.9f);
        hush.Height=deep*2.3f;Brief(hush,flash,.6f,.35f);
        var hoar=s.Floor("Hoarfrost",new(0,0,.07f),wide*2.1f,frost,Surface.Fracture,.6f);
        hoar.Height=deep*2.1f;hoar.StartAt=flash;hoar.FadeIn=.1f;
        Brief(s.Light("Cold flash",new(0,0,1.4f),Math.Max(6,wide*1.6f),Colors.White.Lerp(frost,.5f),Surface.Starburst,.9f),flash-.02f,.3f,.3f);
        s.Lasts(flash+1.3f);
        foreach(int m in c.Marks){
            var ice=c.Stage(hit,Places[m],0,Math.Clamp(bodies[m]/2.1f,1,1.4f));
            Brief(ice.Light("Chill",new(0,0,1.05f),2.8f,frost,Surface.Starburst,.95f),-.02f,.28f,.3f);
            Brief(ice.Floor("Hoar",new(0,0,.1f),3,frost,Surface.Fracture,.9f),0,.9f,.5f);
            Brief(ice.Floor("Cold wave",new(0,0,.14f),3.4f,main,Surface.Wave,.8f),0,.45f,.2f).Lavish=true;
            // Frost climbs: shards crowd the feet and rings of rime rise over the body.
            for(int i=0;i<7;i++){
                float a=i*MathF.Tau/7+.3f,reach=.62f+.08f*(i%3),tall=.7f+.35f*(i%3);
                var foot=new Vector3(reach*MathF.Cos(a),reach*MathF.Sin(a),0);
                var shard=ice.Limb($"Frost {i}",foot,foot+new Vector3(.12f*MathF.Cos(a),.12f*MathF.Sin(a),tall),.26f,frost.Lerp(main,.25f),Surface.Ivory,kind:Shape.Cone);
                shard.Segments=6;Brief(shard,.02f*i,.8f);shard.FadeOut=.1f;
                shard.Sizes.AddRange([(0,.1f),(.16f,1),(.62f,1),(.8f,.3f)]);shard.Lavish=i>3;
            }
            for(int k=0;k<3;k++){
                var climb=K4Ring(ice,$"Climb {k}",new(0,0,.2f),SZ,1.5f-.15f*k,.07f,frost,Surface.Plain,.75f);
                Brief(climb,.04f+.09f*k,.5f);climb.Travel=SZ*(1.3f+.3f*k);climb.Lavish=k==1;
            }
            var veil=ice.Light("Frost veil",new(0,0,.9f),2.4f,frost,Surface.Smoke,.5f);
            Brief(veil,.04f,.8f,.6f);veil.Travel=SZ*.5f;
            ice.Lasts(.9f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.4f,5);
        Scatter(fx,c.Pal,Up*.5f,0,.7f,24);
        Quake(c,born+.04f,.06f,.4f);
        return hit-.1f;
    }

    // Toward the far side of the field as the camera sees it. A tall subject stands
    // on this side of its victims so it never hides them.
    static readonly Vector3 K4Far=new Vector3(.75f,0,-.67f).Normalized();
    // A square block between two points with one face turned toward a direction.
    static Piece K4Block(Sculpt s,string name,Vector3 a,Vector3 b,float section,Color tint,Vector3 face,Surface surface=Surface.Runestone)
        =>s.Add(name,Shape.BevelBlock,(a+b)*.5f,(b-a).Length(),section,tint,surface,K4Pose(b-a,face));

    // ── Cliff Giant · Rockslide · cliff ──────────────────────────────────────
    // A slab of layered red cliff heaves up behind the enemy line, strata on
    // strata with ledges and scrub. It leans, sheds pebbles, and falls forward
    // across the line on the hit, breaking into slabs.
    float SculptCliffGiant(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color[] reds=[Rgb(.62f,.3f,.2f),Rgb(.52f,.24f,.17f),Rgb(.7f,.4f,.26f),Rgb(.45f,.2f,.15f)];
        Color pale=Rgb(.8f,.56f,.38f),scrub=Rgb(.36f,.44f,.2f),dusty=Rgb(.62f,.46f,.38f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),land=hit-born,fall=land-.3f;
        c.Beats(formed:born+.5f,act:hit-.3f,settle:hit+.15f,end:hit+1.3f);
        // Stage +X runs along the line and +Y is the side away from the camera.
        var along=K4Along(c);
        if(Vector3.Up.Cross(along).Dot(K4Far)<0)along=-along;
        var across=Vector3.Up.Cross(along);
        float half=Math.Clamp(c.Marks.Max(m=>MathF.Abs((Places[m]-c.Centre).Dot(along)))+1.5f,2.4f,5);
        float back=c.Marks.Max(m=>(Places[m]-c.Centre).Dot(across))+2.3f;
        var s=c.Stage(born,c.Centre,Heading(along));
        int grounds=half>3.4f?3:2;
        for(int k=0;k<grounds;k++)
            Ground(s,new(-half+2*half*(k+.5f)/grounds,back,0),2.1f*half/grounds,main,light,false,land+1.25f);
        var seat=new Vector3(0,back,0);
        var slab=s.Hub("Cliff",seat);
        slab.Path.AddRange([seat-SZ*5.4f,seat,seat]);
        slab.PathAt.AddRange([.04f,.44f,land]);
        // It turns about its foot: a slow lean, then the fall, faster all the way down.
        slab.Animate=(p,t)=>{
            float tip=Math.Clamp((t-(fall-.34f))/.3f,0,1),go=Math.Clamp((t-fall)/(land-fall),0,1);
            p.Node.Basis=new Basis(SX,.14f*tip*tip*(3-2*tip)+1.2f*go*go);
        };
        // Every part of the standing cliff is gone the moment it breaks.
        Piece C(Piece p,float late=0){On(p,slab);p.StartAt=late;p.EndAtDuration=true;p.Duration=land-late;p.FadeOut=0;return p;}
        const float layer=.72f;
        int per=Math.Max(2,(int)MathF.Round(half/1.1f));
        for(int j=0;j<6;j++){
            float z=layer*(j+.5f),left=-half+.1f*j,right=half-.14f*j,jut=(j*7%3-1)*.1f;
            for(int k=0;k<per;k++){
                float f0=k==0?0:(k+(j%2)*.5f)/per,f1=k==per-1?1:(k+1+(j%2)*.5f)/per;
                C(K4Block(s,$"Stratum {j}/{k}",new(left+(right-left)*f0+.02f,back+jut,z),new(left+(right-left)*f1-.02f,back+jut,z),layer+.04f,reds[(j+k*3)%4],SZ));
            }
            if(j is 1 or 3 or 4)
                C(K4Block(s,$"Ledge {j}",new(left+.5f+.4f*j,back+jut-.42f,z+layer*.5f),new(left+2+.5f*j,back+jut-.42f,z+layer*.5f),.26f,pale,SZ),.02f);
        }
        for(int k=0;k<=per;k++){
            float x=-half+.6f+(2*half-1.6f)*k/per,z=6*layer+.18f+.1f*(k%2);
            C(K4Block(s,$"Rimrock {k}",new(x-.5f,back+.05f,z),new(x+.45f+.2f*(k%2),back+.05f,z),.5f+.14f*(k%2),k%2==0?pale:reds[0],SZ),.03f);
        }
        for(int i=0;i<5;i++){
            var spot=new Vector3(-half*.8f+half*.4f*i,i%2==0?back:back-.48f,i%2==0?6*layer+.5f:layer*(1+i)+.12f);
            C(s.Limb($"Scrub stem {i}",spot-SZ*.2f,spot+new Vector3(.05f,-.1f,.25f),.07f,Rgb(.3f,.22f,.14f),Surface.Bark),.04f).Lavish=i%2==1;
            C(s.Ovoid($"Scrub {i}",spot+new Vector3(.05f,-.1f,.32f),SZ,.5f,.36f,scrub,Surface.Plasma),.04f).Lavish=i%2==1;
        }
        var fault=C(K4Card(s,"Fault",new(0,back-.45f,2.3f),SX,SZ,half*1.9f,4.2f,light,Surface.Fracture,.9f),fall-.34f);
        fault.FadeIn=.25f;
        for(int i=0;i<6;i++){
            float x=-half*.8f+half*.32f*i;
            var pebble=s.Ovoid($"Pebble {i}",default,SZ,.2f+.05f*(i%3),.18f,reds[i%4],Surface.Runestone);
            Arc(pebble,new(x,back-.5f,4.2f-.5f*(i%3)),new(x+.2f,back-1.2f-.2f*(i%2),.1f),.2f,6);
            Brief(pebble,fall-.3f+.045f*i,.34f);pebble.FadeOut=.05f;pebble.Lavish=i%2==1;
        }
        // The break: strata slabs skid out over the line, a heap stays at the foot and dust rolls off.
        for(int i=0;i<12;i++){
            float x=-half+2*half*(i+.5f)/12,lay=back-4.1f+3.2f*(i*5%7)/7f;
            var piece=s.Add($"Slab {i}",Shape.BevelBlock,default,1+.12f*(i%4),.3f+.04f*(i%3),reds[i%4],Surface.Runestone,new(i*35,15+i*9,i*65));
            Arc(piece,new(x,lay,.5f+.1f*(i%3)),new(x*1.25f+(i%2==0?.3f:-.3f),lay-1.1f-.25f*(i%4),.12f),.7f+.25f*(i%4),8);
            Brief(piece,land+.008f*i,.5f+.05f*(i%4));piece.FadeOut=.06f;piece.SwingDegrees=160+30*(i%4);piece.Lavish=i>6;
        }
        for(int i=0;i<5;i++){
            var rest=new Vector3(-half*.8f+half*.4f*i,back-.5f-.3f*(i%2),.2f);
            var rock=s.Ovoid($"Heap {i}",rest,SX,.7f+.15f*(i%3),.9f+.2f*(i%2),reds[(i+1)%4],Surface.Runestone);
            rock.StartAt=land;rock.Path.AddRange([rest,rest,rest-SZ*.9f]);rock.PathAt.AddRange([0,.72f,1]);rock.Lavish=i%2==1;
        }
        for(int i=0;i<7;i++){
            var dust=s.Light($"Dust {i}",new(-half+2*half*i/6f,back-2.2f-.5f*(i%2),.6f),3,dusty,Surface.Smoke,.55f);
            Brief(dust,land+.03f*i,1.1f,.5f);dust.Travel=SZ*1.3f;dust.Lavish=i%2==1;
        }
        Brief(s.Light("Crash",new(0,back-2.2f,1),Math.Max(6,half*2.4f),Colors.White.Lerp(light,.35f),Surface.Starburst,1),land-.02f,.34f,.3f);
        var boom=s.Floor("Crash ring",new(0,back-2.2f,.14f),half*3.2f,main,Surface.Wave,.9f);
        boom.Height=7;Brief(boom,land,.6f,.2f);
        s.Lasts(land+1.25f);
        var ground=c.Stage(hit,c.Centre,Heading(along),Math.Max(.8f,half/2.8f));
        Fissures(ground,main,light);
        ground.Lasts(1.25f);
        foreach(int m in c.Marks){
            var blow=c.Stage(hit,Places[m],Heading(along));
            Brief(blow.Light("Struck",new(0,0,1.1f),3,light,Surface.Starburst,.95f),-.02f,.26f,.3f);
            Brief(blow.Floor("Thud",new(0,0,.14f),3.4f,main,Surface.Wave,.85f),0,.45f,.15f).Lavish=true;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f+m;
                var chunk=blow.Add($"Chunk {i}",Shape.BevelBlock,default,.6f+.1f*(i%2),.3f,reds[i%4],Surface.Runestone,new(i*40,20,i*70));
                Arc(chunk,new(0,.3f,1.5f),new(1.4f*MathF.Cos(a),-.5f+1.2f*MathF.Sin(a),.12f),.7f+.2f*(i%3),8);
                Brief(chunk,.01f*i,.5f+.05f*i);chunk.FadeOut=.06f;chunk.SwingDegrees=280;chunk.Lavish=i>1;
            }
            var puff=blow.Light("Rock dust",new(0,0,.6f),2.6f,dusty,Surface.Smoke,.5f);
            Brief(puff,.03f,1,.5f);puff.Travel=SZ;
            blow.Lasts(1.1f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.2f,0,.9f,44,true);
        Quake(c,born+.05f,.08f,.4f);Quake(c,hit-.62f,.05f,.25f);
        return hit-.3f;
    }

    // ── Cloud Serpent · Forked current · lightning rods ──────────────────────
    // Copper rods on stone feet spring up between the foes and past each end
    // of their line. A charge climbs every rod to its finial, and on the hit
    // the current forks from rod to rod through each foe in turn.
    float SculptCloudSerpent(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color copper=Rgb(.78f,.45f,.24f),bright=Rgb(.95f,.66f,.38f),verdigris=Rgb(.3f,.58f,.5f),stone=Rgb(.42f,.42f,.45f),dark=Rgb(.28f,.28f,.31f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),strike=hit-born;
        c.Beats(formed:born+.45f,act:hit-.12f,settle:hit+.2f,end:hit+1.25f);
        var along=K4Along(c);
        var order=c.Marks.OrderBy(m=>(Places[m]-c.Centre).Dot(along)).ToArray();
        // One rod between each pair of neighbours and one past each end of the line.
        var feet=new List<Vector3>{K4Clear(Places[order[0]]-along*1.7f,-along,1.2f)};
        for(int k=1;k<order.Length;k++)feet.Add(K4Clear((Places[order[k-1]]+Places[order[k]])*.5f,K4Far,1.2f));
        feet.Add(K4Clear(Places[order[^1]]+along*1.7f,along,1.2f));
        // Rods stand upright wherever they are, so this stage keeps world axes.
        var s=c.Stage(born,Vector3.Zero);
        var tops=new Vector3[feet.Count];
        for(int k=0;k<feet.Count;k++){
            var foot=W(feet[k]);
            float late=.045f*k,tall=3.3f+.3f*(k%2);
            tops[k]=foot+SZ*(tall+.2f);
            int before=s.Pieces.Count;
            Ground(s,foot,1.5f,main,light,false,strike+1.2f);
            foreach(var opened in s.Pieces.Skip(before))opened.StartAt+=late;
            // It springs up past its height and drops back into its socket.
            var rise=s.Hub($"Rod {k}",foot);
            rise.Path.AddRange([foot-SZ*(tall+1),foot+SZ*.14f,foot,foot,foot-SZ*(tall+1.2f)]);
            rise.PathAt.AddRange([late,late+.2f,late+.27f,strike+.6f+.02f*k,strike+.9f+.02f*k]);
            Piece R(Piece p,float extra=0){On(p,rise);p.StartAt=late+extra;return p;}
            R(K4Block(s,$"Plinth {k}",foot-SZ*.2f,foot+SZ*.3f,.95f,stone,SX,Surface.Masonry));
            R(K4Block(s,$"Socle {k}",foot+SZ*.3f,foot+SZ*.62f,.6f,dark,SX+SY,Surface.Masonry),.02f);
            R(s.Limb($"Socket {k}",foot+SZ*.6f,foot+SZ*.95f,.3f,copper,Surface.Bronze),.03f);
            R(s.Limb($"Shaft {k}",foot+SZ*.9f,foot+SZ*tall,.11f,copper,Surface.Bronze),.03f);
            for(int j=0;j<4;j++)
                R(K4Ring(s,$"Coil {k}/{j}",foot+SZ*(1.15f+.17f*j),SZ,.42f,.24f,bright,Surface.Bronze),.04f+.01f*j);
            R(K4Ring(s,$"Collar {k}",foot+SZ*(tall*.72f),SZ,.3f,.3f,verdigris),.05f);
            R(s.Ovoid($"Finial {k}",foot+SZ*(tall+.1f),SZ,.36f,.36f,bright,Surface.Bronze),.05f);
            R(s.Limb($"Spike {k}",foot+SZ*(tall+.22f),foot+SZ*(tall+.75f),.1f,bright,Surface.Bronze,kind:Shape.Cone),.06f).Segments=6;
            for(int j=0;j<3;j++){
                float a=j*MathF.Tau/3+k;
                R(s.Limb($"Stay {k}/{j}",foot+new Vector3(.4f*MathF.Cos(a),.4f*MathF.Sin(a),.3f),foot+SZ*1.05f,.05f,copper*.8f,Surface.Bronze),.05f).Lavish=true;
            }
            // The charge: a bright ring runs up the shaft, the coil warms and the finial starts to spit.
            float charged=.5f+.05f*k;
            for(int j=0;j<2;j++){
                var climb=K4Ring(s,$"Charge {k}/{j}",foot+SZ*.9f,SZ,.5f,.2f,light,Surface.Plain,.9f);
                climb.Path.AddRange([foot+SZ*.9f,foot+SZ*(tall+.1f)]);
                Brief(climb,charged+.14f*j,.36f);climb.FadeOut=.08f;climb.Lavish=j==1;
            }
            var warm=s.Light($"Coil glow {k}",foot+SZ*1.4f,1.2f,main,Surface.Corona,.5f);
            warm.StartAt=charged;warm.FadeIn=.2f;warm.Duration=strike+.3f-charged;warm.EndAtDuration=true;
            var glow=s.Light($"Finial glow {k}",tops[k],1.6f,main,Surface.Corona,.7f);
            glow.StartAt=charged+.34f;glow.FadeIn=.15f;glow.Duration=strike+.4f-glow.StartAt;glow.EndAtDuration=true;
            var spit=s.Light($"Crackle {k}",tops[k],1.3f,light,Surface.Spark,1);
            spit.StartAt=charged+.34f;spit.FlashEvery=.11f;spit.FlashOn=.06f;spit.JitterDegrees=70;
            spit.Duration=Math.Max(.1f,strike-spit.StartAt);spit.EndAtDuration=true;spit.FadeOut=0;
            Brief(s.Light($"Discharge {k}",tops[k],2.6f,Colors.White.Lerp(light,.4f),Surface.Starburst,1),strike-.03f,.22f,.3f);
        }
        // A jagged run of light between two points.
        void Bolt(string name,Vector3 a,Vector3 b,float at,int seed,bool lavish)
        {
            var d=b-a;
            var bend=d.Cross(SZ);
            bend=bend.LengthSquared()<.01f?SX:bend.Normalized();
            var from=a;
            for(int j=1;j<=3;j++){
                var to=j==3?b:a+d*(j/3f)+bend*(((seed+j)*37%7-3)*.11f)+SZ*((seed+j)%2==0?.18f:-.18f);
                var run=s.Streak($"{name}/{j}",from,to,.55f,light,1);
                Brief(run,at,.14f,.6f);run.Lavish=lavish;
                from=to;
            }
        }
        for(int k=0;k<order.Length;k++){
            int foe=order[k];
            var chest=W(Places[foe])+SZ*1.1f;
            Bolt($"Fork {foe}a",tops[k],chest,strike-.02f,k,false);
            Bolt($"Fork {foe}b",chest,tops[k+1],strike-.02f,k+3,false);
            Bolt($"Refork {foe}a",tops[k],chest,strike+.09f,k+5,true);
            Bolt($"Refork {foe}b",chest,tops[k+1],strike+.09f,k+8,true);
            var jolt=c.Stage(hit,Places[foe]);
            Brief(jolt.Light("Jolt",new(0,0,1.1f),3,Colors.White.Lerp(light,.4f),Surface.Starburst,1),-.02f,.24f,.3f);
            Brief(jolt.Light("Afterjolt",new(0,0,1.1f),2.2f,light,Surface.Starburst,.9f),.09f,.2f,.3f).Lavish=true;
            Brief(jolt.Floor("Earthing",new(0,0,.12f),3.2f,main,Surface.Wave,.85f),0,.4f,.15f);
            Brief(jolt.Floor("Scorch",new(0,0,.08f),2.6f,light,Surface.Fracture,.9f),0,.8f,.6f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+k;
                var arc=jolt.Light($"Arc {i}",new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.5f+.3f*i),.7f,light,Surface.Spark,1);
                Brief(arc,.03f*i,.36f);arc.FlashEvery=.09f;arc.FlashOn=.05f;arc.Lavish=i>2;
            }
            jolt.Lasts(.85f);
        }
        s.Lasts(strike+1.2f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.5f,0,.3f,6);
        Flash(fx,c.Pal,Up*1.5f,.09f,.2f,4);
        Scatter(fx,c.Pal,Up,0,.6f,26);
        Quake(c,born+.04f,.04f,.3f);
        return hit-.12f;
    }

    // ── Reef Turtle · Safe harbor · anchor ───────────────────────────────────
    // A pool of seawater opens behind the enemy line and a huge iron anchor is
    // lowered over it on its chain. It hangs and sways, the chain lets go, and
    // on the hit it plunges in. A ring of seawater bursts out and sets on each foe.
    float SculptReefTurtle(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.2f,.21f,.25f),rust=Rgb(.42f,.25f,.17f),worn=Rgb(.36f,.38f,.43f),weed=Rgb(.2f,.42f,.26f),shell=Rgb(.86f,.84f,.74f),sea=Rgb(.5f,.8f,.9f),rime=Rgb(.86f,.95f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),land=hit-born,drop=land-.15f;
        c.Beats(formed:born+.5f,act:hit-.15f,settle:hit+.15f,end:hit+1.3f);
        // The arms spread along the line so the camera sees the whole anchor.
        var along=K4Along(c);
        if(Vector3.Up.Cross(along).Dot(K4Far)<0)along=-along;
        var at=K4Clear(c.Centre,K4Far,1.5f);
        const float size=.86f;
        var s=c.Stage(born,at,Heading(along),size);
        Ground(s,Vector3.Zero,3.4f,main,light,true,land+1.25f);
        // The anchor is modelled resting on its crown and hangs from the eye at the top of the shank.
        var eye=new Vector3(0,0,4);
        var anchor=s.Hub("Anchor",eye);
        anchor.Path.AddRange([eye+SZ*9,eye+SZ*2.05f,eye+SZ*2.2f,eye+SZ*2.2f,eye-SZ*.3f,eye-SZ*.2f,eye-SZ*.2f,eye-SZ*5.6f]);
        anchor.PathAt.AddRange([.05f,.42f,.5f,drop,land,land+.07f,land+.62f,land+.97f]);
        Piece A(Piece p){On(p,anchor);return p;}
        A(s.Limb("Shank",new(0,0,.35f),new(0,0,3.75f),.34f,iron,Surface.Runestone));
        A(s.Limb("Shank foot",new(0,0,.3f),new(0,0,1.3f),.44f,iron,Surface.Runestone));
        A(s.Ovoid("Crown",new(0,0,.32f),SX,.7f,.9f,iron,Surface.Runestone));
        A(s.Ovoid("Eye",new(0,0,3.78f),SZ,.46f,.42f,iron,Surface.Runestone));
        A(K4Ring(s,"Ring",new(0,0,4.12f),SY,.9f,.16f,worn));
        A(K4Beam(s,"Stock",new(-1.15f,0,3.45f),new(1.15f,0,3.45f),.3f,rust));
        for(int side=-1;side<=1;side+=2){
            A(s.Ovoid($"Stock ball {side}",new(side*1.2f,0,3.45f),SX,.42f,.42f,iron,Surface.Runestone));
            A(K4Ring(s,$"Stock band {side}",new(side*.55f,0,3.45f),SX,.42f,.2f,iron));
            // Each arm curves out and up from the crown and ends in a broad fluke.
            var from=new Vector3(0,0,.25f);
            for(int j=1;j<=4;j++){
                float turn=j*.34f;
                var to=new Vector3(side*1.35f*MathF.Sin(turn),0,1.6f-1.35f*MathF.Cos(turn));
                A(s.Limb($"Arm {side}/{j}",from,to,.36f-.03f*j,iron,Surface.Runestone));
                A(s.Ovoid($"Arm knuckle {side}/{j}",to,SZ,.34f-.03f*j,.34f-.03f*j,iron,Surface.Runestone)).Segments=10;
                from=to;
            }
            var tip=new Vector3(side*.3f,0,.95f).Normalized();
            A(s.Add($"Fluke {side}",Shape.FacetedBlade,from+tip*.3f,.95f,1.15f,worn,Surface.Runestone,Aim(tip)));
            A(s.Limb($"Bill {side}",from+tip*.8f,from+tip*1.12f,.14f,light.Lerp(worn,.5f),Surface.Runestone,kind:Shape.Cone)).Segments=6;
        }
        for(int k=0;k<2;k++)A(K4Ring(s,$"Shank band {k}",new(0,0,1.5f+1.1f*k),SZ,.4f,.25f,rust));
        for(int i=0;i<6;i++){
            float a=i*2.4f;
            A(s.Ovoid($"Barnacle {i}",new(.12f*MathF.Cos(a),-.17f-.02f*(i%2),.6f+.45f*i),SZ,.16f,.12f,shell,Surface.Ivory)).Lavish=i%2==1;
        }
        for(int i=0;i<4;i++){
            float x=-.9f+.6f*i;
            A(s.Limb($"Weed {i}",new(x,-.14f,3.35f),new(x+.08f,-.18f,2.6f-.2f*(i%2)),.09f,weed,Surface.Bark,kind:Shape.Cone)).Lavish=i%2==0;
        }
        // The chain runs up out of sight. It stays plumb when the anchor heels over.
        var chain=A(s.Hub("Chain",new(0,0,4.5f)));
        for(int k=0;k<10;k++)
            On(K4Ring(s,$"Link {k}",new(0,0,4.72f+.4f*k),k%2==0?SX:SY,.54f,.24f,k%3==0?rust:iron),chain);
        float Heel(float t)=>t<land?0:.1f*Math.Min(1,(t-land)/.12f)*(1+.4f*MathF.Exp(-(t-land)*6)*MathF.Cos((t-land)*20));
        float Sway(float t)=>.08f*MathF.Sin(t*5.5f)*Math.Clamp((land-t)/.3f,0,1);
        anchor.Animate=(p,t)=>p.Node.Basis=new Basis(SY,Sway(t)+Heel(t));
        chain.Animate=(p,t)=>p.Node.Basis=new Basis(SY,-Heel(t));
        var shade=s.Floor("Anchor shadow",new(0,0,.1f),3,Rgb(.01f,.03f,.05f),Surface.Veil,.7f);
        shade.Blend=Blend.Alpha;shade.StartAt=.3f;shade.FadeIn=.2f;
        Brief(s.Streak("Plunge",new(0,0,5.5f),new(0,0,.6f),1.3f,light,.85f),drop,.2f,.6f);
        // The plunge: a crown of water, spray, foam and three rings that run out past the whole line.
        Brief(s.Light("Splash flash",new(0,0,.8f),5,Colors.White.Lerp(light,.4f),Surface.Starburst,.95f),land-.02f,.3f,.3f);
        float reach=Math.Max(7,c.Spread*2.3f)/size;
        for(int k=0;k<3;k++)
            Brief(s.Floor($"Sea ring {k}",new(0,0,.12f+.02f*k),reach,k==1?light:sea,Surface.Wave,.9f-.1f*k),land+.07f*k,.55f,.08f).Lavish=k==2;
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8,out_=1.1f+.2f*(i%2);
            var foot=new Vector3(out_*MathF.Cos(a),out_*MathF.Sin(a),0);
            var jet=s.Limb($"Jet {i}",foot,foot+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),1.9f+.5f*(i%3)),.5f,sea,Surface.Plasma,.75f,Shape.Cone);
            Brief(jet,land+.01f*i,.5f,.15f);jet.Lavish=i%2==1;
        }
        for(int i=0;i<10;i++){
            float a=i*2.399963f,far=2+.5f*(i%3);
            var bead=s.Add($"Spray {i}",Shape.Sphere,default,.16f,.22f,sea,Surface.Plasma,default,.9f);
            Arc(bead,new(0,0,.6f),new(far*MathF.Cos(a),far*MathF.Sin(a),.1f),1.3f+.4f*(i%3),8);
            Brief(bead,land+.012f*i,.5f+.06f*(i%3));bead.Lavish=i>4;
        }
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.4f;
            var foam=s.Light($"Foam {i}",new(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.5f),2.2f,Colors.White.Lerp(sea,.4f),Surface.Smoke,.5f);
            Brief(foam,land+.03f*i,.9f,.5f);foam.Travel=SZ*.9f;foam.Lavish=i%2==1;
        }
        s.Lasts(land+1.25f);
        foreach(int m in c.Marks){
            // The ring takes a moment to reach the far foes.
            float wait=Math.Min(.24f,.04f*Places[m].DistanceTo(at));
            var brine=c.Stage(hit+wait,Places[m],0,Math.Clamp(bodies[m]/2.1f,1,1.4f));
            Brief(brine.Floor("Wash",new(0,0,.1f),3.2f,sea,Surface.Wave,.9f),0,.45f,.3f);
            Brief(brine.Light("Brine",new(0,0,1),2.6f,light,Surface.Starburst,.9f),0,.24f,.3f);
            Brief(brine.Floor("Salt rime",new(0,0,.08f),2.8f,rime,Surface.Fracture,.8f),.12f,.8f,.6f);
            // The wave climbs as water and sets as hard spray.
            for(int i=0;i<7;i++){
                float a=i*MathF.Tau/7+.2f,ring=.62f+.08f*(i%3),tall=.7f+.3f*(i%3);
                var foot=new Vector3(ring*MathF.Cos(a),ring*MathF.Sin(a),0);
                var top=foot+new Vector3(.12f*MathF.Cos(a),.12f*MathF.Sin(a),tall);
                var lick=brine.Limb($"Lick {i}",foot,top+SZ*.3f,.34f,sea,Surface.Plasma,.7f,Shape.Cone);
                Brief(lick,.02f*i,.3f,.2f);lick.Lavish=i%2==1;
                var hard=brine.Limb($"Set spray {i}",foot,top,.24f,rime.Lerp(main,.2f),Surface.Ivory,kind:Shape.Cone);
                hard.Segments=6;Brief(hard,.14f+.02f*i,.7f);hard.FadeOut=.1f;
                hard.Sizes.AddRange([(0,.2f),(.12f,1),(.52f,1),(.7f,.3f)]);hard.Lavish=i>3;
            }
            brine.Lasts(.95f);
        }
        var fx=Sparks(c,at,hit);
        Flash(fx,c.Pal,Up,0,.4f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,30);
        Quake(c,born+.05f,.03f,.25f);
        return hit-.15f;
    }
}
