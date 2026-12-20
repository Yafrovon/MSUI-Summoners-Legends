using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The moves of families 69 to 71 that are their own. Restless Spirit: wayside
// things on a misty road. Stitched Horror: a butcher's yard. Crypt Weaver: a
// weaver's tools kept among the dead. Each subject is written in its own three
// colours and the caster's element regrades them. A move that one element owns
// is written in that element's colours and switches the regrade off.
public partial class Valley
{
    static Sculptor[] Moves23Table()=>[
        new("shelf:kind:69:0","wisp",(v,c)=>v.F69Wisp(c),.04f),
        new("shelf:kind:69:1:Mend","wayside shrine",(v,c)=>v.F69WaysideShrine(c),0),
        new("kind:69:1:Purify","skeleton key",(v,c)=>v.F69Release(c),0),
        new("shelf:kind:69:1:Pulse","obsidian stepping stones",(v,c)=>v.F69SpiritWalk(c),0),
        new("kind:69:2:Renew","fingerpost",(v,c)=>v.F69SafePassage(c),0),
        new("kind:70:0","notched cleaver",(v,c)=>v.F70CleaverChop(c),.07f,CastMode.Close),
        new("kind:70:1:Dig","offal pail",(v,c)=>v.F70SlopCall(c),.07f),
        new("kind:70:1:Mark","meat rail",(v,c)=>v.F70MeatBait(c),.07f),
        new("kind:70:2:Bastion","tanning frames",(v,c)=>v.F70Patchwork(c),.18f),
        new("kind:70:2:DrainLife","stitched maw",(v,c)=>v.F70Devour(c),.2f),
        new("kind:71:0","silk spindle",(v,c)=>v.F71SpindleCurse(c),.04f),
        new("kind:71:1:Web","silk hammocks",(v,c)=>v.F71SilkCradle(c),.06f),
        new("kind:71:1:Plague","burial urn",(v,c)=>v.F71BroodBurst(c),.08f),
        new("kind:71:1:Strip","obsidian carding comb",(v,c)=>v.F71Unravel(c),.07f),
        new("kind:71:2:Prison","crypt niches",(v,c)=>v.F71SilkGrave(c),.16f)];

    // The units on the caster's own side. Enemy units have negative ids.
    int[] F69Side(Casting c)=>Places.Keys.Where(id=>(id<0)==c.Who.Enemy).Take(5).ToArray();
    // A world point in the axes of an unscaled stage that stands at origin and is turned by yaw.
    static Vector3 F69Local(Vector3 origin,float yaw,Vector3 world)
    {
        var g=(world-origin).Rotated(Vector3.Up,-yaw);
        return new(g.X,-g.Z,g.Y);
    }
    // The height of the middle of a unit's head.
    float F69Head(int id)=>Math.Clamp(bodies.GetValueOrDefault(id,1.8f)*.85f,1,2.6f);
    // The flat direction of the widest spread of the targets, or across the line of attack for one target.
    Vector3 F69Row(Casting c)
    {
        var along=c.Marks.SelectMany(a=>c.Marks.Select(b=>Places[b]-Places[a])).MaxBy(d=>d.LengthSquared());
        along.Y=0;
        if(along.LengthSquared()<.5f)along=K9Dir(c).Cross(Vector3.Up);
        return along.Normalized();
    }

    // ── Restless Spirit · Wisp · wisp ────────────────────────────────────────
    // A wisp with a comet tail leaves the hand, bobs twice as if choosing and
    // darts into the target.
    float F69Wisp(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color pale=Rgb(.55f,.75f,.95f),marsh=Rgb(.35f,.75f,.4f),gold=Rgb(1,.8f,.35f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.6f),flight=hit-born;
        c.Beats(formed:born+.2f,act:hit-.16f,settle:hit+.08f,end:hit+.6f);
        var s=c.Stage(born,Vector3.Zero);
        var hand=W(c.Source)+SZ*1.2f;
        Brief(s.Light("Kindle",hand,1.3f,gold,Surface.Starburst,.8f),0,.25f,.3f);
        foreach(int m in c.Marks){
            var mark=W(Places[m])+SZ*1.05f;
            var way=mark-hand;
            var side=new Vector3(-way.Y,way.X,0).Normalized();
            Vector3[] path=[hand,hand+way*.2f+SZ*.45f,hand+way*.3f+side*.3f+SZ*.1f,hand+way*.38f-side*.25f+SZ*.55f,hand+way*.45f+SZ*.2f,mark];
            float[] times=[0,flight*.24f,flight*.4f,flight*.56f,flight*.7f,flight];
            var hub=s.Hub($"Wisp {m}",hand);
            hub.Path.AddRange(path);hub.PathAt.AddRange(times);
            hub.Duration=flight;hub.EndAtDuration=true;
            Piece R(Piece p){On(p,hub);p.EndAtDuration=true;p.Duration=flight;p.FadeOut=0;return p;}
            R(s.Ovoid($"Heart {m}",hand,SZ,.26f,.32f,pale,Surface.Plasma)).UvScroll=new(.3f,.5f);
            R(s.Light($"Halo {m}",hand,1.1f,gold,Surface.Corona,.75f));
            R(s.Light($"Marsh fire {m}",hand,.6f,marsh,Surface.Flame,.9f));
            // The tail is three motes that take the same road a moment later.
            for(int i=1;i<=3;i++){
                var mote=s.Light($"Tail {m}/{i}",hand,.62f-.13f*i,i==2?marsh:pale,Surface.Spark,.85f-.15f*i);
                mote.Path.AddRange(path);mote.PathAt.AddRange(times);
                mote.StartAt=.045f*i;mote.Duration=flight;mote.EndAtDuration=true;mote.FadeOut=.05f;mote.Lavish=i==3;
            }
            Brief(s.Light($"Burst {m}",mark,1.9f,light,Surface.Starburst,.95f),flight-.02f,.24f,.3f);
            Brief(s.Light($"Afterglow {m}",mark,1.2f,pale,Surface.Corona,.7f),flight,.4f,.6f);
            Brief(s.Floor($"Ring {m}",W(Places[m])+SZ*.08f,2.2f,main,Surface.Wave,.8f),flight,.4f,.2f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.4f;
                var fleck=s.Light($"Fleck {m}/{i}",mark,.3f,i%2==0?gold:marsh,Surface.Spark,.9f);
                Brief(fleck,flight+.01f*i,.35f);fleck.Travel=new Vector3(.7f*MathF.Cos(a),.7f*MathF.Sin(a),.5f);fleck.Lavish=i>1;
            }
        }
        s.Lasts(flight+.5f);
        return born;
    }

    // ── Restless Spirit · Wayside Shrine · wayside shrine ────────────────────
    // A small roofed stone shrine rises from mist before the party. The bowl in
    // its niche lights and a wisp circles out from it to each ally.
    float F69WaysideShrine(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.42f,.47f,.57f),shade=Rgb(.27f,.31f,.4f),moss=Rgb(.3f,.47f,.22f),gold=Rgb(1,.8f,.35f),brass=Rgb(.78f,.6f,.25f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.92f),bless=hit-born,lit=bless-.36f;
        c.Beats(formed:born+.42f,act:hit-.36f,settle:hit+.1f,end:hit+.9f);
        var seat=K9Open(c.Centre+c.Facing*2.3f,1.4f,c.Facing);
        var toward=c.Centre-seat;toward.Y=0;
        toward=toward.Length()>.3f?toward.Normalized():-c.Facing.Normalized();
        const float size=1.15f;
        var s=c.Stage(born,seat,Heading(toward),size);
        Ground(s,Vector3.Zero,2.6f,main,light,true,bless+.85f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.6f,.04f,.3f,bless+.45f,.3f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Add("Plinth",Shape.Cylinder,new(0,0,.14f),1.3f,.28f,shade,Surface.Masonry)).Segments=6;
        var pillar=R(s.Add("Pillar",Shape.Cylinder,new(0,0,.95f),.84f,1.34f,stone,Surface.Masonry));pillar.Segments=8;pillar.StartAt=.03f;
        R(s.Ovoid("Niche",new(.34f,0,1.02f),SX,.52f,.3f,Rgb(.08f,.1f,.14f),Surface.Runestone)).StartAt=.06f;
        var bowl=R(s.Add("Offering bowl",Shape.Cone,new(.47f,0,.9f),.36f,.2f,brass,Surface.Bronze,new(180,0,0)));bowl.Segments=12;bowl.StartAt=.08f;
        var eave=R(s.Add("Eave",Shape.Torus,new(0,0,1.64f),1.34f,1.34f,shade,Surface.Masonry));eave.Thickness=.1f;eave.StartAt=.09f;
        var roof=R(s.Add("Roof",Shape.Cone,new(0,0,1.98f),1.5f,.72f,moss,Surface.Plank,new(0,0,30)));roof.Segments=6;roof.StartAt=.1f;
        R(s.Ovoid("Finial",new(0,0,2.4f),SZ,.18f,.26f,brass,Surface.Bronze)).StartAt=.12f;
        for(int i=0;i<3;i++){
            float a=i*2.1f+.6f;
            var tuft=R(s.Ovoid($"Moss {i}",new(.6f*MathF.Cos(a),.6f*MathF.Sin(a),.3f),SZ,.34f,.2f,moss,Surface.Plasma));
            tuft.StartAt=.14f+.03f*i;tuft.Lavish=i==2;
        }
        var flame=R(s.Light("Offering",new(.5f,0,1.02f),.7f,gold,Surface.Flame,.95f));
        flame.StartAt=lit;flame.FadeIn=.12f;
        flame.Sizes.AddRange([(0,.6f),(.1f,1.5f),(.3f,1)]);
        Brief(s.Light("Kindled",new(.5f,0,1),2.4f,gold,Surface.Starburst,.85f),lit-.02f,.3f,.3f);
        for(int i=0;i<3;i++){
            var mist=s.Light($"Mist {i}",new(-.3f+.5f*i,.5f-.5f*i,.35f),2,Rgb(.6f,.72f,.85f),Surface.Smoke,.4f);
            Brief(mist,.05f+.1f*i,.9f,.6f);mist.Travel=new Vector3(.3f,0,.5f);mist.Lavish=i==1;
        }
        s.Lasts(bless+.85f);

        // The wisps: one turn round the shrine, then out to an ally each.
        var bowlAt=W(seat+toward*(.5f*size)+Vector3.Up*(1.02f*size));
        var walk=c.Stage(born,Vector3.Zero);
        int n=0;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            var chest=feet+SZ*1.05f;
            float leave=lit+.04f+.03f*n,span=bless-leave;
            var path=new List<Vector3>();
            var times=new List<float>();
            for(int k=0;k<=5;k++){
                float a=k*MathF.Tau/5+n,r=k==0||k==5?0:.55f;
                path.Add(bowlAt+new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),.1f*k));times.Add(span*.4f*k/5);
            }
            var top=path[^1];
            for(int k=1;k<=8;k++){
                float t=k/8f;
                path.Add(top.Lerp(chest,t)+SZ*(4*t*(1-t)*.9f));times.Add(span*(.4f+.6f*t));
            }
            var wisp=walk.Light($"Wisp {m}",bowlAt,.75f,gold,Surface.Spark,.95f);
            var trail=walk.Light($"Wisp tail {m}",bowlAt,.5f,light,Surface.Corona,.6f);
            foreach(var p in new[]{wisp,trail}){
                p.Path.AddRange(path);p.PathAt.AddRange(times);
                p.StartAt=leave+(p==trail?.04f:0);p.Duration=span;p.EndAtDuration=true;p.FadeOut=.06f;
            }
            trail.Lavish=true;
            Brief(walk.Floor($"Pool {m}",feet+SZ*.08f,2.6f,main,Surface.Wave,.85f),bless,.6f,.2f);
            Brief(walk.Light($"Mended {m}",chest,2.2f,gold,Surface.Starburst,.8f),bless-.02f,.36f,.4f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+n;
                var mote=walk.Light($"Ember {m}/{i}",feet+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.3f),.36f,i%2==0?gold:moss.Lerp(Colors.White,.3f),Surface.Spark,.9f);
                Brief(mote,bless+.05f*i,.6f);mote.Travel=SZ*1.5f;mote.Lavish=i>1;
            }
            n++;
        }
        walk.Lasts(bless+.85f);
        return hit-.36f;
    }

    // ── Restless Spirit · Release · skeleton key ─────────────────────────────
    // A great iron key forms above the party and turns once with a clunk. A cuff
    // falls open from each ally's wrist and breaks on the floor.
    float F69Release(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.3f,.4f,.56f),dark=Rgb(.18f,.24f,.36f),brass=Rgb(.8f,.62f,.25f),green=Rgb(.6f,.95f,.7f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),turn=hit-born;
        c.Beats(formed:born+.36f,act:hit-.24f,settle:hit+.1f,end:hit+.9f);
        var s=c.Stage(born,Vector3.Zero);
        var high=W(c.Centre+new Vector3(.2f,0,-.7f))+SZ*(c.Who.Enemy?2.9f:3.1f);
        var key=s.Hub("Key",high);
        key.Sizes.AddRange([(0,.15f),(.3f,1)]);
        key.Hinge=SX;key.Turn.AddRange([(0,0),(turn-.24f,0),(turn-.04f,196),(turn+.04f,180)]);
        key.Animate=(p,t)=>p.Node.Position+=SZ*(.06f*MathF.Sin(t*5));
        Piece K(Piece p)=>On(p,key);
        K(s.Limb("Shank",high-SX*1.05f,high+SX*1.1f,.17f,iron,Surface.Runestone));
        K(s.Limb("Point",high+SX*1.1f,high+SX*1.36f,.17f,iron,Surface.Runestone,kind:Shape.Cone));
        var bow=K(s.Add("Bow",Shape.Torus,high-SX*1.48f,.86f,.86f,brass,Surface.Bronze,new(90,0,0)));
        bow.Thickness=.24f;bow.Segments=20;
        K(s.Ovoid("Boss",high-SX*1.02f,SX,.34f,.2f,brass,Surface.Bronze));
        for(int i=0;i<2;i++)K(s.Ovoid($"Collar {i}",high+SX*(.2f+.22f*i),SX,.28f,.1f,brass,Surface.Bronze)).Lavish=i==1;
        // The bit: three wards of different lengths under the shank.
        for(int i=0;i<3;i++){
            float drop=i==1?.3f:.46f;
            K(s.Add($"Ward {i}",Shape.BevelBlock,high+new Vector3(.56f+.2f*i,0,-drop*.5f-.04f),drop,.15f,i==1?dark:iron,Surface.Runestone,new(0,90,0)));
        }
        K(s.Limb("Gleam",high-SX*1.05f,high+SX*1.3f,.3f,green,Surface.Plasma,.35f)).UvScroll=new(0,.6f);
        K(s.Light("Bow light",high-SX*1.48f,1.5f,light,Surface.Corona,.6f));
        Brief(s.Light("Forming",high,3.2f,light,Surface.Spark,.6f),0,.4f,.3f);
        Brief(s.Light("Clunk",high+SX*.8f,3,Colors.White.Lerp(green,.4f),Surface.Starburst,.95f),turn-.03f,.3f,.3f);
        var ring=s.Add("Unlocked",Shape.Torus,high+SX*.8f,1,1,green,Surface.Plain,new(0,90,0),.6f);
        ring.Thickness=.06f;ring.Segments=24;Brief(ring,turn,.45f,.4f);ring.GrowTo=3.2f;
        Brief(s.Floor("Release ring",W(c.Centre)+SZ*.09f,c.Spread*2+1.5f,main,Surface.Wave,.8f),turn,.6f,.15f);
        s.Lasts(turn+.6f);

        var locks=c.Stage(born,Vector3.Zero);
        int n=0;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            var wrist=feet+new Vector3(.28f,-.34f,1.02f);
            var rest=feet+new Vector3(.5f,-.55f,.1f);
            float worn=.1f+.03f*n,fall=turn-worn;
            var cuff=locks.Add($"Cuff {m}",Shape.Torus,wrist,.46f,.46f,dark,Surface.Runestone,new(70,0,20*n));
            cuff.Thickness=.3f;cuff.Segments=14;cuff.FadeIn=.15f;cuff.StartAt=worn;
            cuff.Path.AddRange([wrist,wrist,wrist.Lerp(rest,.5f)+SZ*.12f,rest]);
            cuff.PathAt.AddRange([0,fall,fall+.14f,fall+.26f]);
            cuff.Duration=fall+.28f;cuff.EndAtDuration=true;cuff.FadeOut=.04f;
            var chain=locks.Limb($"Chain {m}",wrist-SZ*.1f,wrist-SZ*.55f,.08f,iron,Surface.Runestone);
            Brief(chain,worn,fall+.02f);chain.FadeIn=.15f;chain.FadeOut=.04f;
            var rivet=locks.Ovoid($"Rivet {m}",wrist+SX*.22f,SX,.12f,.12f,brass,Surface.Bronze);
            Brief(rivet,worn,fall+.02f);rivet.FadeOut=.04f;rivet.Lavish=true;
            Brief(locks.Light($"Snap {m}",wrist,1.5f,green,Surface.Starburst,.9f),turn-.02f,.24f,.3f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+n;
                var shard=locks.Add($"Link {m}/{i}",Shape.Torus,default,.2f,.2f,i==1?iron:dark,Surface.Runestone,new(i*50,30,i*70));
                shard.Thickness=.32f;shard.Segments=8;
                Arc(shard,rest+SZ*.05f,rest+new Vector3(.6f*MathF.Cos(a),.6f*MathF.Sin(a),0),.4f,6);
                Brief(shard,turn+.26f+.01f*i,.34f);shard.SwingDegrees=300;shard.Lavish=i==2;
            }
            Brief(locks.Light($"Freed {m}",feet+SZ*1.1f,2,green,Surface.Corona,.6f),turn,.5f,.5f);
            var lift=locks.Light($"Lightness {m}",feet+SZ*.5f,.9f,light,Surface.Spark,.8f);
            Brief(lift,turn+.05f,.6f);lift.Travel=SZ*1.7f;lift.Lavish=true;
            n++;
        }
        locks.Lasts(turn+.75f);
        return hit-.26f;
    }

    // ── Restless Spirit · Spirit Walk · obsidian stepping stones ─────────────
    // Dark only. Black stepping stones rise one after another out of wine-dark
    // mist in a path through the party. Fel-green footprints walk across them
    // and each ally is lifted as the steps pass.
    float F69SpiritWalk(Casting c)
    {
        c.Tone=null;
        Color glass=Rgb(.07f,.06f,.1f),edge=Rgb(.2f,.14f,.26f),wine=Rgb(.42f,.05f,.16f),fel=Rgb(.5f,1,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),pass=hit-born;
        c.Beats(formed:born+.48f,act:hit-.42f,settle:hit+.12f,end:hit+.85f);
        var row=F69Row(c);
        if(row.X<0)row=-row;
        float half=c.Marks.Max(m=>MathF.Abs((Places[m]-c.Centre).Dot(row)))+1.1f,length=2*half;
        // The path runs just downstage of the party's feet.
        var start=c.Centre-row*half+new Vector3(0,0,.75f);
        var s=c.Stage(born,start,Heading(row));
        int count=Math.Clamp((int)MathF.Round(length/.85f),4,9);
        float walkFrom=pass-.42f,walkFor=.5f;
        for(int i=0;i<3;i++){
            var pool=s.Floor($"Wine mist {i}",new(length*(.2f+.3f*i),0,.05f),length*.55f+1,wine*.8f,Surface.Veil,.7f);
            pool.Blend=Blend.Alpha;pool.FadeIn=.25f;pool.StartAt=.04f*i;
            var drift=s.Light($"Mist {i}",new(length*(.15f+.35f*i),.2f,.35f),2.2f,wine,Surface.Smoke,.5f);
            Brief(drift,.05f+.12f*i,pass+.4f,.6f);drift.Travel=new Vector3(.5f,0,.3f);drift.Lavish=i==1;
        }
        for(int i=0;i<count;i++){
            float x=length*(i+.5f)/count,up=.03f+.05f*i;
            var at=new Vector3(x,i%2==0?.14f:-.14f,.1f);
            var stone=s.Add($"Stone {i}",Shape.Cylinder,at,.62f+.06f*(i%3),.2f,i%3==1?edge:glass,Surface.Runestone,new(0,0,i*37));
            stone.Segments=6;
            stone.Path.AddRange([at-SZ*.7f,at,at,at-SZ*.8f]);stone.PathAt.AddRange([up,up+.14f,pass+.45f,pass+.7f]);
            var rim=s.Floor($"Rim {i}",at+SZ*.02f,1.1f,wine,Surface.Corona,.7f);
            Brief(rim,up+.1f,pass+.45f-up);rim.FadeIn=.1f;rim.FadeOut=.15f;rim.Lavish=i%2==1;
            Brief(s.Floor($"Ripple {i}",new(x,at.Y,.07f),1.6f,wine.Lerp(Colors.White,.2f),Surface.Wave,.7f),up+.08f,.4f,.3f).Lavish=i%3==2;
            // A footprint lands on each stone in turn.
            float step=walkFrom+walkFor*i/(count-1);
            Brief(s.Floor($"Footprint {i}",at+new Vector3(0,i%2==0?.1f:-.1f,.13f),.5f,fel,Surface.Pawprint,1),step,.42f,.6f);
            Brief(s.Light($"Step light {i}",at+SZ*.3f,.9f,fel,Surface.Spark,.8f),step,.22f,.4f).Lavish=i%2==0;
        }
        s.Lasts(pass+.8f);

        var lift=c.Stage(born,Vector3.Zero);
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            float along=Math.Clamp((Places[m]-start).Dot(row)/length,0,1),moment=walkFrom+walkFor*along;
            Brief(lift.Floor($"Dark pool {m}",feet+SZ*.07f,2.4f,wine,Surface.Stud,.55f),moment-.1f,.7f,.4f);
            var hoop=lift.Add($"Lift {m}",Shape.Torus,feet+SZ*.2f,1.3f,1.3f,fel,Surface.Plain,default,.7f);
            hoop.Thickness=.05f;hoop.Segments=24;Brief(hoop,moment,.5f);hoop.Travel=SZ*1.9f;hoop.GrowTo=.7f;
            var echo=lift.Add($"Lift echo {m}",Shape.Torus,feet+SZ*.2f,1.5f,1.5f,wine.Lerp(Colors.White,.25f),Surface.Plain,default,.6f);
            echo.Thickness=.05f;echo.Segments=24;Brief(echo,moment+.1f,.5f);echo.Travel=SZ*1.5f;echo.Lavish=true;
            Brief(lift.Light($"Quickened {m}",feet+SZ*1.1f,2.2f,fel,Surface.Starburst,.8f),moment,.34f,.4f);
            for(int i=0;i<3;i++){
                var mote=lift.Light($"Rising {m}/{i}",feet+new Vector3(.4f*MathF.Cos(i*2.1f),.4f*MathF.Sin(i*2.1f),.2f),.34f,i==1?wine.Lerp(Colors.White,.4f):fel,Surface.Spark,.9f);
                Brief(mote,moment+.04f*i,.55f);mote.Travel=SZ*1.6f;mote.Lavish=i==2;
            }
        }
        lift.Lasts(pass+.8f);
        return hit-.42f;
    }

    // ── Restless Spirit · Safe Passage · fingerpost ──────────────────────────
    // A wooden fingerpost rises from mist upstage of the party. Its arms swing
    // round to point at each ally, and a light walks out along each arm and
    // drops onto them.
    float F69SafePassage(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color oak=Rgb(.45f,.34f,.22f),pale=Rgb(.58f,.46f,.3f),mist=Rgb(.55f,.68f,.85f),lamp=Rgb(1,.82f,.4f),iron=Rgb(.2f,.24f,.32f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),land=hit-born;
        c.Beats(formed:born+.5f,act:hit-.42f,settle:hit+.1f,end:hit+1.1f);
        // An enemy's party stands near the top of the view, so its post is smaller and closer.
        float size=c.Who.Enemy?.78f:1;
        var seat=K9Open(c.Centre+new Vector3(.2f,0,c.Who.Enemy?-1.8f:-2.4f),1.4f,new Vector3(0,0,-1));
        // Unturned, so stage x is world x and stage y is upstage.
        var s=c.Stage(born,seat,0,size);
        Ground(s,Vector3.Zero,2.8f,main,light,true,land+1.05f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,4.1f,.05f,.36f,land+.6f,.36f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Limb("Post",new(0,0,-.3f),new(0,0,3.3f),.26f,oak,Surface.Plank)).Segments=8;
        R(s.Add("Footing",Shape.Cylinder,new(0,0,.1f),.8f,.2f,Rgb(.36f,.4f,.46f),Surface.Masonry)).Segments=6;
        var collar=R(s.Add("Collar",Shape.Torus,new(0,0,.3f),.5f,.5f,iron,Surface.Runestone));collar.Thickness=.3f;
        R(s.Ovoid("Lamp",new(0,0,3.48f),SZ,.3f,.38f,lamp,Surface.Plasma)).StartAt=.1f;
        R(s.Limb("Lamp hood",new(0,0,3.62f),new(0,0,3.88f),.46f,iron,Surface.Runestone,kind:Shape.Cone)).Segments=6;
        R(s.Light("Lamp light",new(0,0,3.48f),1.7f,lamp,Surface.Corona,.8f)).StartAt=.3f;
        float walkAt=land-.42f,dropAt=land-.2f;
        int n=0;
        foreach(int m in c.Marks){
            float h=2.85f-.34f*n,from0=.12f+.04f*n;
            var feet=new Vector3(Places[m].X-seat.X,-(Places[m].Z-seat.Z),0)/size;
            float aim=Mathf.RadToDeg(MathF.Atan2(feet.Y,feet.X)),swingAt=land-.84f+.05f*n;
            var arm=R(s.Hub($"Arm {m}",new(0,0,h)));
            arm.Hinge=SZ;arm.Turn.AddRange([(0,aim+150),(swingAt,aim+150),(swingAt+.26f,aim-8),(swingAt+.34f,aim)]);
            Piece A(Piece p){On(p,arm);p.StartAt=Math.Max(p.StartAt,from0);return p;}
            A(s.Add($"Board {m}",Shape.BevelBlock,new(.82f,0,h),1.3f,.22f,n%2==0?pale:oak,Surface.Plank));
            A(s.Limb($"Finger {m}",new(1.44f,0,h),new(1.78f,0,h),.3f,n%2==0?pale:oak,Surface.Plank,kind:Shape.Cone)).Segments=6;
            A(s.Ovoid($"Nail {m}",new(.2f,-.12f,h),SY,.1f,.08f,iron,Surface.Runestone)).Lavish=true;
            // The light walks the arm, then drops from its finger.
            var walker=A(s.Light($"Walker {m}",new(.2f,0,h+.2f),.6f,lamp,Surface.Spark,.95f));
            walker.Path.AddRange([new Vector3(.2f,0,h+.2f),new Vector3(1.7f,0,h+.2f)]);
            walker.StartAt=walkAt;walker.Duration=dropAt-walkAt;walker.EndAtDuration=true;walker.FadeOut=0;
            float rad=Mathf.DegToRad(aim);
            var tip=new Vector3(1.7f*MathF.Cos(rad),1.7f*MathF.Sin(rad),h+.2f);
            var chest=feet+SZ*(1.05f/size);
            var drop=s.Light($"Drop {m}",tip,.8f,lamp,Surface.Spark,1);
            Arc(drop,tip,chest,.5f,8);
            drop.StartAt=dropAt;drop.Duration=land-dropAt;drop.EndAtDuration=true;drop.FadeOut=0;
            var tail=s.Light($"Drop tail {m}",tip,.5f,light,Surface.Corona,.6f);
            tail.Path.AddRange(drop.Path);tail.StartAt=dropAt+.03f;tail.Duration=land-dropAt;tail.EndAtDuration=true;tail.FadeOut=.05f;tail.Lavish=true;
            Brief(s.Floor($"Pool {m}",feet+SZ*.08f,2.8f,main,Surface.Wave,.85f),land,.7f,.2f);
            Brief(s.Light($"Home light {m}",chest,2.4f,lamp,Surface.Starburst,.85f),land-.02f,.4f,.4f);
            var halo=s.Floor($"Lamp ring {m}",feet+SZ*.1f,2.2f,lamp,Surface.Corona,.7f);
            Brief(halo,land,.95f,.5f);halo.SpinDegreesPerSecond=50;
            var shell=s.Add($"Lamp shell {m}",Shape.Sphere,chest,2.2f,2.5f,light,Surface.Plasma,default,.16f);
            shell.Segments=20;Brief(shell,land,.8f,.6f);shell.UvScroll=new(.1f,.2f);shell.Lavish=true;
            for(int i=0;i<5;i++){
                float a=i*2.399963f+n;
                var mote=s.Light($"Mote {m}/{i}",feet+new Vector3(.55f*MathF.Cos(a),.55f*MathF.Sin(a),.25f),.36f,i%2==0?lamp:mist,Surface.Spark,.9f);
                Brief(mote,land+.06f*i,.7f);mote.Travel=SZ*(1.5f+.2f*(i%3));mote.Lavish=i>2;
            }
            n++;
        }
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.5f;
            var puff=s.Light($"Mist {i}",new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.4f),2.3f,mist,Surface.Smoke,.42f);
            Brief(puff,.04f*i,1.1f,.6f);puff.Travel=new Vector3(.4f*MathF.Cos(a),.4f*MathF.Sin(a),.5f);puff.Lavish=i%2==1;
        }
        s.Lasts(land+1.05f);
        return hit-.42f;
    }

    // ── Stitched Horror · Cleaver Chop · notched cleaver ─────────────────────
    // A cleaver the size of a door swells on the downswing and sticks in the
    // target's guard, then wrenches free with a twist. Built at the target.
    float F70CleaverChop(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rust=Rgb(.45f,.27f,.18f),steel=Rgb(.32f,.43f,.36f),raw=Rgb(.62f,.14f,.12f);
        float hit=c.Contact;
        const float lead=.26f,tall=.25f;
        foreach(int m in c.Marks){
            var s=c.Stage(hit-lead,Places[m],Heading(c.Line));
            var grip=new Vector3(-1.95f,0,1.6f);
            // The swing turns about the grip. The twist that frees it turns about the blade's length.
            var swing=s.Hub("Swing",grip);
            swing.Hinge=SY;swing.Turn.AddRange([(0,-82),(.08f,-82),(lead,14),(lead+.24f,14),(lead+.34f,-30)]);
            swing.Sizes.AddRange([(0,.3f),(lead-.04f,1)]);
            var twist=On(s.Hub("Twist",grip),swing);
            twist.Hinge=SX;twist.Turn.AddRange([(0,0),(lead+.2f,0),(lead+.27f,38),(lead+.34f,-8)]);
            Piece B(Piece p){On(p,twist);p.FadeIn=.06f;return p;}
            B(s.Limb("Haft",grip-SX*.55f,grip+SX*.3f,.17f,rust,Surface.Plank));
            for(int i=0;i<2;i++){
                var wrap=B(s.Add($"Binding {i}",Shape.Torus,grip+SX*(-.38f+.3f*i),.24f,.24f,raw,Surface.Runestone,new(0,90,0)));
                wrap.Thickness=.3f;wrap.Segments=10;wrap.Lavish=i==1;
            }
            for(int i=0;i<3;i++)
                B(s.Add($"Blade {i}",Shape.BevelBlock,grip+new Vector3(1.12f,0,.2f-tall*i),1.62f,tall,i==0?rust:steel,Surface.Runestone));
            // The cutting course is in two lengths, which leaves the notch.
            B(s.Add("Edge heel",Shape.BevelBlock,grip+new Vector3(.74f,0,.2f-tall*3),.86f,tall,steel,Surface.Runestone));
            B(s.Add("Edge toe",Shape.BevelBlock,grip+new Vector3(1.66f,0,.2f-tall*3),.54f,tall,steel,Surface.Runestone));
            B(s.Streak("Whetted edge",grip+new Vector3(.3f,0,-.68f),grip+new Vector3(1.95f,0,-.68f),.2f,light,.8f));
            var stain=s.Floor("Stain",new(-.2f,0,.05f),2.4f,Rgb(.04f,.02f,.02f),Surface.Veil,.6f);
            stain.Blend=Blend.Alpha;stain.StartAt=lead;
            Brief(s.Light("Bite",new(-.1f,0,1.15f),2.4f,light,Surface.Starburst,.95f),lead-.02f,.24f,.3f);
            Brief(s.Floor("Jolt",new(0,0,.08f),2.8f,main,Surface.Wave,.8f),lead,.4f,.2f);
            Brief(s.Streak("Chop",new(-1.3f,0,2.5f),new(-.1f,0,1),.6f,raw.Lerp(Colors.White,.3f),.8f),lead-.1f,.2f,.5f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.5f;
                var chip=s.Add($"Rust flake {i}",Shape.BevelBlock,default,.16f,.1f,i==1?raw:rust,Surface.Runestone,new(i*50,20,i*80));
                Arc(chip,new(-.15f,0,1.1f),new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.08f),.6f,6);
                Brief(chip,lead+.01f*i,.4f);chip.SwingDegrees=280;chip.Lavish=i>0;
            }
            s.Lasts(lead+.5f);
        }
        return hit;
    }

    // ── Stitched Horror · Slop Call · offal pail ─────────────────────────────
    // A dented slop pail swings on its chain and slams down. The lid jumps and
    // a sour cloud rolls out low along the floor to every foe.
    float F70SlopCall(Casting c)
    {
        Color main=c.Main,light=c.Light;
        // Blue steel and a sour yellow: the old grey-green tin and olive cloud were lost against the grass.
        Color tin=Rgb(.5f,.62f,.8f),dent=Rgb(.3f,.4f,.58f),rust=Rgb(.72f,.36f,.14f),pink=Rgb(.85f,.45f,.5f),sour=Rgb(.8f,.72f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),reach=hit-born,slam=reach-.42f;
        c.Beats(formed:born+.22f,act:hit-.46f,settle:hit+.1f,end:hit+.8f);
        var dir=K9Dir(c);
        var spot=K9Open(c.Source+dir*2.1f,1,dir);
        // The whole pail is built at 1.6 times its drawn size, so it hangs as big as the horror that swings it.
        var s=c.Stage(born,spot,Heading(dir),2.3f);
        var stain=s.Floor("Slop stain",new(0,0,.05f),1.9f,Rgb(.05f,.05f,.03f),Surface.Veil,.7f);
        stain.Blend=Blend.Alpha;stain.StartAt=slam;stain.FadeIn=.1f;
        // A pendulum. The chain's top end comes forward and down with the swing, so the pail meets the floor.
        var hang=new Vector3(-.5f,0,2.05f);
        var swing=s.Hub("Swing",hang);
        swing.Hinge=SY;swing.Turn.AddRange([(0,8),(.2f,48),(slam,0)]);
        swing.Path.AddRange([hang,hang,hang+new Vector3(.5f,0,-.5f)]);swing.PathAt.AddRange([0,.2f,slam]);
        swing.Sizes.AddRange([(0,.4f),(.16f,1)]);
        Piece P(Piece p)=>On(p,swing);
        for(int k=0;k<4;k++){
            var link=P(s.Add($"Link {k}",Shape.Torus,hang-SZ*(.12f+.2f*k),.2f,.2f,k%2==0?dent:rust,Surface.Runestone,k%2==0?new(90,0,0):new(90,0,90)));
            link.Thickness=.3f;link.Segments=10;link.Lavish=k==2;
        }
        var bail=P(s.Add("Bail",Shape.Torus,hang-SZ*.98f,.62f,.62f,rust,Surface.Runestone,new(90,0,90)));bail.Thickness=.09f;bail.Segments=16;
        var pail=P(s.Add("Pail",Shape.Cylinder,hang-SZ*1.2f,.72f,.6f,tin,Surface.Bronze));pail.Segments=12;
        var rim=P(s.Add("Rim",Shape.Torus,hang-SZ*.9f,.76f,.76f,rust,Surface.Runestone));rim.Thickness=.1f;
        var hoop=P(s.Add("Hoop",Shape.Torus,hang-SZ*1.3f,.74f,.74f,dent,Surface.Runestone));hoop.Thickness=.08f;
        P(s.Ovoid("Dent",hang+new Vector3(.3f,.1f,-1.15f),SX,.3f,.12f,dent,Surface.Runestone));
        // The lid rides the pail and jumps when it lands.
        var seatOfLid=hang-SZ*.86f;
        var lid=P(s.Hub("Lid",seatOfLid));
        lid.Path.AddRange([seatOfLid,seatOfLid,hang+new Vector3(.1f,0,-.3f),hang+new Vector3(.16f,.05f,-.82f)]);
        lid.PathAt.AddRange([0,slam,slam+.16f,slam+.36f]);
        lid.Hinge=SY;lid.Turn.AddRange([(0,0),(slam,0),(slam+.16f,-28),(slam+.36f,10)]);
        var cover=On(s.Add("Cover",Shape.Cylinder,seatOfLid,.78f,.07f,dent,Surface.Bronze),lid);cover.Segments=12;
        On(s.Ovoid("Knob",hang-SZ*.78f,SZ,.16f,.14f,rust,Surface.Runestone),lid);
        var mouth=new Vector3(0,0,.62f);
        Brief(s.Light("Slam",new(0,0,.3f),1.8f,light,Surface.Starburst,.9f),slam-.02f,.26f,.3f);
        Brief(s.Floor("Slam ring",new(0,0,.09f),2.4f,main,Surface.Wave,.85f),slam,.45f,.2f);
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.7f;
            var gob=s.Ovoid($"Slop {i}",mouth,SZ,.28f,.36f,i%2==0?pink:pink*.7f,Surface.Plasma);
            Arc(gob,mouth,new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.08f),.7f,8);
            Brief(gob,slam+.02f*i,.42f);gob.Lavish=i>1;
        }
        s.Lasts(reach+.6f);

        // The cloud: three low puffs along the floor to each foe. They are blended, not added, so the sour
        // yellow keeps its colour over the grass and does not wash out to a pale patch.
        var cloud=c.Stage(born,Vector3.Zero);
        var well=W(spot)+SZ*.55f;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            var end=feet+SZ*.45f;
            for(int i=0;i<3;i++){
                var puff=cloud.Light($"Stench {m}/{i}",well,2.3f+.5f*i,i==1?pink.Lerp(sour,.5f):sour,Surface.Smoke,.7f);
                puff.Blend=Blend.Alpha;
                puff.Path.AddRange([well,well.Lerp(end,.5f)+new Vector3(0,(i-1)*.6f,.12f*i),end]);
                puff.StartAt=slam+.03f+.05f*i;puff.Duration=reach-puff.StartAt+.04f*i;puff.EndAtDuration=true;puff.FadeOut=.1f;puff.GrowFrom=.5f;
                puff.Lavish=i==2;
            }
            Brief(cloud.Floor($"Goad {m}",feet+SZ*.08f,3,main,Surface.Wave,.85f),reach,.5f,.2f);
            Brief(cloud.Light($"Gag {m}",feet+SZ*1.05f,2.2f,light,Surface.Starburst,.85f),reach-.02f,.28f,.3f);
            // The cloud that arrives stays low about the foe's legs, so the foe still shows above it.
            var reek=cloud.Light($"Reek {m}",feet+SZ*.5f,2.8f,sour,Surface.Smoke,.55f);
            reek.Blend=Blend.Alpha;
            Brief(reek,reach,.75f,.6f);reek.Travel=SZ*.5f;
            var fly=cloud.Light($"Fly {m}",feet+new Vector3(.3f,0,1.5f),.2f,pink,Surface.Spark,.9f);
            Brief(fly,reach+.05f,.6f);fly.Travel=new Vector3(-.5f,.3f,.3f);fly.Lavish=true;
        }
        cloud.Lasts(reach+.8f);
        Quake(c,born+slam,.05f,.2f);
        return hit-.5f;
    }

    // ── Stitched Horror · Meat Bait · meat rail ──────────────────────────────
    // A rail on two posts stands up beside the caster with a haunch swinging
    // from it. It is slapped, swings wide and a red ring opens under each foe.
    float F70MeatBait(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color raw=Rgb(.7f,.16f,.14f),iron=Rgb(.36f,.4f,.5f),suet=Rgb(.62f,.55f,.34f),dark=Rgb(.4f,.08f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.92f),lure=hit-born,slap=lure-.2f;
        c.Beats(formed:born+.4f,act:hit-.22f,settle:hit+.1f,end:hit+.85f);
        var dir=K9Dir(c);
        var spot=K9Open(c.Source+dir*1.7f,1.1f,dir);
        var s=c.Stage(born,spot,Heading(dir));
        Ground(s,Vector3.Zero,2.6f,main,light,false,lure+.8f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.8f,.04f,.26f,lure+.42f,.3f);
        Piece R(Piece p)=>On(p,rise);
        for(int side=-1;side<=1;side+=2){
            R(s.Limb($"Post {side}",new(0,side*.95f,-.2f),new(0,side*.95f,2.35f),.2f,iron,Surface.Runestone)).Segments=8;
            R(s.Add($"Foot {side}",Shape.Cylinder,new(0,side*.95f,.1f),.5f,.2f,iron*.7f,Surface.Runestone)).Segments=6;
            R(s.Ovoid($"Knuckle {side}",new(0,side*.95f,2.38f),SZ,.3f,.3f,iron,Surface.Runestone)).Lavish=side>0;
        }
        R(s.Limb("Rail",new(0,-1.05f,2.3f),new(0,1.05f,2.3f),.14f,iron*.8f,Surface.Runestone));
        // The haunch hangs from the middle of the rail and swings toward the enemy.
        var top=new Vector3(0,0,2.3f);
        var sway=R(s.Hub("Sway",top));
        sway.Hinge=SY;sway.Turn.AddRange([(0,6),(slap,6),(slap+.2f,-56),(slap+.44f,32),(slap+.64f,-16),(slap+.8f,0)]);
        Piece H(Piece p){On(p,sway);p.StartAt=Math.Max(p.StartAt,.2f);return p;}
        var hook=H(s.Add("Hook",Shape.Torus,top-SZ*.22f,.3f,.3f,iron,Surface.Runestone,new(90,0,90)));hook.Thickness=.22f;hook.Segments=12;
        H(s.Ovoid("Haunch",top-SZ*1,SZ,.66f,1.15f,raw,Surface.Plasma));
        H(s.Ovoid("Shank",top-SZ*.5f,SZ,.36f,.5f,dark,Surface.Plasma));
        H(s.Ovoid("Fat",top+new Vector3(.2f,0,-1.1f),new(1,0,.3f),.4f,.7f,suet,Surface.Ivory));
        H(s.Limb("Knuckle bone",top-SZ*1.5f,top-SZ*1.78f,.16f,suet*.8f,Surface.Ivory));
        H(s.Light("Blood shine",top-SZ*1,1.4f,raw,Surface.Corona,.4f));
        Brief(s.Light("Slap",top+new Vector3(-.3f,0,-1),1.8f,light,Surface.Starburst,.9f),slap-.02f,.22f,.3f);
        for(int i=0;i<3;i++){
            var drip=s.Ovoid($"Drip {i}",top+new Vector3(.2f*i,0,-1.6f),SZ,.1f,.16f,raw,Surface.Plasma);
            Brief(drip,slap+.05f+.08f*i,.3f);drip.Travel=new Vector3(.8f+.3f*i,.1f*(i-1),-1.5f);drip.Lavish=i>0;
        }
        s.Lasts(lure+.8f);

        foreach(int m in c.Marks){
            var bait=c.Stage(hit,Places[m]);
            var mat=bait.Floor("Blood stain",new(0,0,.05f),2.6f,Rgb(.1f,.01f,.02f),Surface.Veil,.6f);mat.Blend=Blend.Alpha;
            var target=bait.Floor("Bait ring",new(0,0,.1f),3,raw.Lerp(Colors.White,.15f),Surface.Sundial,.95f);
            Brief(target,0,.8f,.25f);target.SpinDegreesPerSecond=-60;target.FadeOut=.3f;
            Brief(bait.Floor("Lure",new(0,0,.12f),3.6f,main,Surface.Wave,.85f),0,.45f,.15f).Lavish=true;
            Brief(bait.Light("Scent",new(0,0,1.1f),2.2f,light,Surface.Starburst,.85f),-.02f,.26f,.3f);
            for(int side=-1;side<=1;side+=2)
                Brief(bait.Streak($"Hunger {side}",new(side*.3f,side*.3f,.2f),new(side*.2f,side*.2f,2.2f),.5f,raw,.8f),.03f,.4f,.5f).Lavish=side>0;
            bait.Lasts(.85f);
        }
        Quake(c,born+.04f,.05f,.25f);
        return hit-.22f;
    }

    // ── Stitched Horror · Patchwork · tanning frames ─────────────────────────
    // A timber frame stretched with stitched hide slams up through the floor
    // behind each foe. A curved needle as long as a spear darts along the row
    // through them, then the hides are cut free and one wraps each ally.
    float F70Patchwork(Casting c)
    {
        Color main=c.Main,light=c.Light;
        // Tanned orange leather, a teal patch and warm timber: the old pale tan and grey-green were lost on the grass.
        Color hide=Rgb(.52f,.36f,.22f),patch=Rgb(.2f,.5f,.46f),thread=Rgb(.8f,.13f,.13f),timber=Rgb(.52f,.33f,.16f),steel=Rgb(.45f,.55f,.72f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),stitch=hit-born;
        c.Beats(formed:born+.68f,act:hit-.32f,settle:hit+.14f,end:hit+1.1f);
        var dir=K9Dir(c);
        var row=F69Row(c);
        var order=c.Marks.OrderBy(m=>Places[m].Dot(row)).ToArray();
        var frames=new List<Vector3>();
        for(int i=0;i<order.Length;i++){
            var seat=Places[order[i]]+dir*.85f;
            frames.Add(seat);
            var s=c.Stage(born,seat,Heading(dir));
            float up=.3f+.05f*i,cut=stitch+.16f+.03f*i;
            // A short ground of its own for each frame.
            var stain=s.Floor("Torn floor",new(0,0,.05f),2.4f,Rgb(.04f,.03f,.02f),Surface.Veil,.7f);
            stain.Blend=Blend.Alpha;stain.StartAt=up-.12f;stain.FadeIn=.1f;
            Brief(s.Floor("Cracks",new(0,0,.08f),2.6f,main,Surface.Fracture,.9f),up-.06f,stitch-up+.9f,.4f).FadeOut=.3f;
            var rise=K9Rise(s,"Rise",Vector3.Zero,2.9f,up,.1f,stitch+.72f,.3f);
            Piece R(Piece p)=>On(p,rise);
            // The frame is wider than the foe before it, so its stiles and the stretched hide show on both sides.
            for(int side=-1;side<=1;side+=2)
                R(s.Limb($"Stile {side}",new(0,side*1.15f,-.2f),new(0,side*1.15f,2.35f),.26f,timber,Surface.Plank)).Segments=6;
            R(s.Limb("Head rail",new(0,-1.32f,2.28f),new(0,1.32f,2.28f),.24f,timber,Surface.Plank)).Segments=6;
            R(s.Limb("Foot rail",new(0,-1.15f,.3f),new(0,1.15f,.3f),.2f,timber,Surface.Plank)).Segments=6;
            // The hide hangs in the frame until the needle cuts it free.
            var skin=R(K9Card(s,"Hide",new(-.02f,0,.4f),2,1.75f,hide,Surface.Ivory,new(0,0,90)));
            Brief(skin,0,cut);skin.FadeOut=.05f;
            var mend=R(K9Card(s,"Patch",new(-.05f,.32f,.8f),.9f,.95f,patch,Surface.Ivory,new(0,0,90)));
            Brief(mend,0,cut);mend.FadeOut=.05f;
            var seam=R(s.Streak("Seam",new(-.07f,-.75f,.6f),new(-.07f,.8f,2),.2f,thread,.9f));
            Brief(seam,0,cut);seam.FadeOut=.05f;seam.Lavish=true;
            for(int k=0;k<2;k++){
                var corner=new Vector3(0,(k==0?-1:1)*1.15f,2.28f);
                var lace=R(s.Limb($"Lace {k}",corner,new(-.02f,corner.Y*.84f,2.1f),.1f,thread,Surface.Runestone));
                Brief(lace,0,cut);lace.FadeOut=.04f;lace.Lavish=k>0;
            }
            Brief(s.Light("Slam",new(0,0,1.2f),3,light,Surface.Starburst,.85f),up+.06f,.26f,.3f);
            for(int k=0;k<2;k++){
                float a=k*2.6f+i;
                var dust=s.Light($"Dust {k}",new(.7f*MathF.Cos(a),.7f*MathF.Sin(a),.35f),1.7f,Rgb(.5f,.45f,.4f),Surface.Smoke,.45f);
                Brief(dust,up+.03f*k,.8f,.5f);dust.Travel=SZ*.8f;dust.Lavish=k>0;
            }
            s.Lasts(stitch+1.05f);
        }

        // The needle runs the line of the foes and passes the middle of it on the hit.
        Vector3 first=Places[order[0]],last=Places[order[^1]];
        var run=last-first;run.Y=0;
        if(run.Length()<.6f){run=row;first-=row*1.2f;last+=row*1.2f;}
        float span=new Vector3(last.X-first.X,0,last.Z-first.Z).Length(),sewYaw=Heading(run);
        var sew=c.Stage(born,first,sewYaw);
        const float dartFor=.24f,poise=.45f,ahead=2.4f;
        float begin=stitch-poise-dartFor*.56f,total=span+1.6f*ahead;
        var rest=new Vector3(0,0,1.15f);
        var needle=sew.Hub("Needle",rest);
        needle.StartAt=begin;
        needle.Path.AddRange([new Vector3(-ahead-.6f,0,1.6f),new Vector3(-ahead,0,1.15f),new Vector3(span+.6f*ahead,0,1.15f)]);
        needle.PathAt.AddRange([0,poise,poise+dartFor]);
        needle.EndAtDuration=true;needle.Duration=poise+dartFor+.05f;
        Piece N(Piece p){On(p,needle);p.FadeIn=.1f;return p;}
        var eye=rest-SX*1.2f;
        N(sew.Limb("Shaft",eye,eye+new Vector3(1.3f,0,.12f),.15f,steel,Surface.Runestone));
        N(sew.Limb("Curve",eye+new Vector3(1.3f,0,.12f),eye+new Vector3(2,0,.02f),.14f,steel,Surface.Runestone));
        N(sew.Limb("Point",eye+new Vector3(2,0,.02f),eye+new Vector3(2.5f,0,-.14f),.14f,steel,Surface.Runestone,kind:Shape.Cone));
        var loop=N(sew.Add("Eye",Shape.Torus,eye-SX*.1f,.22f,.22f,steel,Surface.Runestone,new(90,0,0)));loop.Thickness=.3f;loop.Segments=10;
        N(sew.Streak("Thread",eye-SX*3.2f,eye,.16f,thread,.9f));
        N(sew.Light("Glint",eye+new Vector3(2.5f,0,-.14f),.7f,light,Surface.Spark,.9f));
        foreach(int m in order){
            var feet=F69Local(first,sewYaw,Places[m]);
            var chest=feet+SZ*1.1f;
            float moment=begin+poise+dartFor*(Math.Clamp(feet.X,0,span)+ahead)/total;
            Brief(sew.Light($"Stitched {m}",chest,2.6f,light,Surface.Starburst,.95f),moment-.02f,.26f,.3f);
            for(int k=-1;k<=1;k+=2)
                Brief(sew.Streak($"Cross stitch {m}/{k}",chest+new Vector3(-.5f,0,k*.45f),chest+new Vector3(.5f,0,-k*.45f),.3f,thread,.95f),moment,.5f,.5f).Lavish=k>0;
            Brief(sew.Floor($"Jolt {m}",feet+SZ*.1f,3,main,Surface.Wave,.85f),moment,.45f,.15f);
        }
        sew.Lasts(stitch+.6f);

        // The cut hides fly home and wrap the party.
        var fly=c.Stage(born,Vector3.Zero);
        var party=F69Side(c);
        for(int i=0;i<party.Length;i++){
            var feet=W(Places[party[i]]);
            var chest=feet+SZ*1.05f;
            var source=W(frames[i%frames.Count])+SZ*1.4f;
            float leave=stitch+.18f+.04f*i,land=leave+.42f;
            // Each cut hide is as big as the ally it wraps and carries its patch and its red seam, so it is not a blank square.
            var sheet=fly.Add($"Flying hide {i}",Shape.Rect,source,1.25f,1.4f,i%2==0?hide:hide.Lerp(patch,.3f),Surface.Ivory);
            sheet.Facing=Facing.FaceCamera;
            Arc(sheet,source,chest,1.3f,10);
            sheet.StartAt=leave;sheet.Duration=land-leave;sheet.EndAtDuration=true;sheet.FadeOut=.06f;sheet.GrowTo=.85f;
            // The patch and the seam ride a little toward the camera, so they draw over the hide.
            var near=new Vector3(.25f,-.3f,.2f);
            var sewn=fly.Add($"Flying patch {i}",Shape.Rect,source+near,.6f,.62f,patch,Surface.Ivory);
            sewn.Facing=Facing.FaceCamera;
            Arc(sewn,source+near,chest+near,1.3f,10);
            sewn.StartAt=leave;sewn.Duration=land-leave;sewn.EndAtDuration=true;sewn.FadeOut=.06f;sewn.GrowTo=.85f;
            var stitchAt=source+new Vector3(-.3f,-.35f,-.1f);
            var hem=fly.Streak($"Flying seam {i}",stitchAt-new Vector3(.5f,0,.55f),stitchAt+new Vector3(.5f,0,.55f),.2f,thread,.9f);
            Arc(hem,stitchAt,stitchAt+chest-source,1.3f,10);
            hem.StartAt=leave;hem.Duration=land-leave;hem.EndAtDuration=true;hem.FadeOut=.06f;
            var wrap=fly.Add($"Wrap {i}",Shape.Sphere,chest,1.5f,2.1f,hide,Surface.Plasma,default,.3f);
            wrap.Segments=16;Brief(wrap,land,.55f,1.4f);wrap.FadeOut=.25f;wrap.UvScroll=new(.1f,0);
            for(int k=0;k<2;k++){
                var band=fly.Add($"Stitch band {i}/{k}",Shape.Torus,feet+SZ*(.75f+.6f*k),1.4f,1.4f,thread,Surface.Plain,default,.85f);
                band.Thickness=.05f;band.Segments=20;Brief(band,land+.04f*k,.5f,1.5f);band.Lavish=k>0;
            }
            Brief(fly.Light($"Warded {i}",chest,2,light,Surface.Starburst,.75f),land-.02f,.3f,.4f);
            Brief(fly.Floor($"Ward ring {i}",feet+SZ*.08f,2.6f,main,Surface.Wave,.8f),land,.5f,.2f).Lavish=true;
        }
        fly.Lasts(stitch+1.2f);
        Quake(c,born+.3f,.1f,.3f);Quake(c,hit,.08f,.2f);
        return hit-.34f;
    }

    // ── Stitched Horror · Devour · stitched maw ──────────────────────────────
    // Dark only. The floor under the enemy splits along a line of fel-green
    // stitches into a wine-dark maw ringed with black glass teeth. The stitches
    // pop one by one, it gulps a light from each foe and sews itself shut as
    // the horror swells.
    float F70Devour(Casting c)
    {
        c.Tone=null;
        Color glass=Rgb(.06f,.05f,.09f),sheen=Rgb(.22f,.16f,.3f),wine=Rgb(.4f,.04f,.14f),deep=Rgb(.14f,.01f,.05f),fel=Rgb(.5f,1,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),gulp=hit-born,shut=gulp+.22f;
        const float open=.45f,half=2.7f;
        c.Beats(formed:born+.88f,act:hit-.14f,settle:hit+.12f,end:hit+.9f);
        var row=F69Row(c);
        var s=c.Stage(born,c.Centre,Heading(row),Math.Clamp(c.Spread/2.9f,1,1.5f));
        float Lip(float x)=>.82f*MathF.Sqrt(Math.Max(0,1-x*x/(half*half)));
        var scar=s.Floor("Scorched hide",new(0,0,.04f),2*half+2.2f,Rgb(.03f,.02f,.04f),Surface.Veil,.8f);
        scar.Blend=Blend.Alpha;scar.FadeIn=.2f;
        var crack=s.Floor("Fel cracks",new(0,0,.06f),2*half+1.6f,fel*.5f,Surface.Fracture,.6f);
        Brief(crack,open,shut-open+.4f,.4f);crack.FadeOut=.3f;
        Brief(s.Floor("Rip ring",new(0,0,.09f),2*half+3,wine.Lerp(Colors.White,.25f),Surface.Wave,.85f),open,.5f,.2f);
        // The gullet is a row of dark pools that open from the middle and close again.
        for(int i=-2;i<=2;i++){
            float x=i*1.05f,wide=1.25f+Lip(x)*.9f,opens=open+.03f*Math.Abs(i);
            var gullet=s.Floor($"Gullet {i}",new(x,0,.07f),wide,wine,Surface.Veil,.95f);
            gullet.Blend=Blend.Alpha;gullet.StartAt=opens;gullet.EndAtDuration=true;gullet.Duration=shut+.4f-opens;gullet.FadeOut=.08f;
            gullet.Sizes.AddRange([(0,.08f),(.26f,1),(shut-opens,1),(shut-opens+.36f,.06f)]);
            var throat=s.Floor($"Throat {i}",new(x,0,.08f),wide*.62f,deep,Surface.Veil,1);
            throat.Blend=Blend.Alpha;throat.StartAt=opens+.06f;throat.EndAtDuration=true;throat.Duration=shut+.24f-opens;throat.FadeOut=.08f;
            throat.Sizes.AddRange([(0,.08f),(.26f,1),(shut-opens-.1f,1),(shut-opens+.22f,.05f)]);
            throat.Lavish=i%2!=0;
        }
        var glow=s.Floor("Gullet glow",new(0,0,.085f),2*half,wine,Surface.Stud,.5f);
        Brief(glow,open+.1f,shut-open+.1f,.3f);glow.FadeIn=.2f;
        // Drawn tight first, popped as the maw opens, sewn again as it shuts.
        const int stitches=9;
        for(int i=0;i<stitches;i++){
            float x=-half+.4f+(2*half-.8f)*i/(stitches-1),tilt=i%2==0?.12f:-.12f,pop=open+.035f*i;
            var sewn=s.Streak($"Stitch {i}",new(x-tilt,-.34f,.12f),new(x+tilt,.34f,.12f),.16f,fel,.95f);
            sewn.StartAt=.04f*i;sewn.FadeIn=.06f;sewn.EndAtDuration=true;sewn.Duration=pop-sewn.StartAt;sewn.FadeOut=.03f;
            Brief(s.Light($"Pop {i}",new(x,0,.25f),.8f,fel,Surface.Spark,.9f),pop,.16f,.4f).Lavish=i%2==1;
            var again=s.Streak($"Restitch {i}",new(x+tilt,-.3f,.12f),new(x-tilt,.3f,.12f),.16f,fel,.95f);
            Brief(again,shut+.035f*i,.5f);again.FadeOut=.2f;
        }
        var seam=s.Streak("Seam",new(-half,0,.1f),new(half,0,.1f),.14f,wine,.9f);
        seam.EndAtDuration=true;seam.Duration=open+.1f;seam.FadeIn=.15f;
        Brief(s.Streak("Closed seam",new(-half,0,.1f),new(half,0,.1f),.14f,fel*.7f,.8f),shut+.3f,.45f);
        // Teeth on two jaws that gape, snap inward on the gulp and fold away.
        for(int side=-1;side<=1;side+=2){
            var jaw=s.Hub($"Jaw {side}",new(0,side*.8f,0));
            jaw.Hinge=SX;jaw.Turn.AddRange([(0,-side*18),(gulp-.14f,-side*18),(gulp,side*42),(gulp+.1f,side*30),(shut,side*30),(shut+.3f,side*75)]);
            for(int i=0;i<7;i++){
                float x=-half+.5f+(2*half-1)*i/6,tall=.62f+.22f*(i%2)+.12f*(3-Math.Abs(i-3))/3f,up=open+.1f+.03f*Math.Abs(i-3);
                var foot=new Vector3(x,side*Lip(x),.02f);
                var tooth=On(s.Limb($"Tooth {side}/{i}",foot,foot+new Vector3(0,0,tall),.3f,i%3==0?sheen:glass,Surface.Runestone,kind:Shape.Cone),jaw);
                tooth.Segments=6;
                tooth.Path.AddRange([foot-SZ*(tall+.2f),foot,foot,foot-SZ*(tall+.3f)]);
                tooth.PathAt.AddRange([up,up+.12f,shut+.1f,shut+.34f]);
                if(i%3!=1)continue;
                var glint=On(s.Light($"Glint {side}/{i}",foot+SZ*tall,.5f,fel,Surface.Spark,.8f),jaw);
                glint.StartAt=up+.12f;glint.EndAtDuration=true;glint.Duration=shut-up;glint.Lavish=true;
            }
        }
        s.Lasts(shut+.85f);

        // The gulp: a light goes down from each foe, and what it took goes home to the horror.
        var feed=c.Stage(born,Vector3.Zero);
        var belly=W(c.Source)+SZ*1.1f;
        int n=0;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            var chest=feet+SZ*1.1f;
            var pit=W(c.Centre+row*(Places[m]-c.Centre).Dot(row))+SZ*.15f;
            var mote=feed.Light($"Morsel {m}",chest,1.2f,fel,Surface.Spark,1);
            mote.Path.AddRange([chest,chest+SZ*.3f,pit]);mote.PathAt.AddRange([0,.08f,.2f]);
            mote.StartAt=gulp-.06f;mote.Duration=.22f;mote.EndAtDuration=true;mote.FadeOut=.04f;
            Brief(feed.Light($"Bitten {m}",chest,2.6f,wine.Lerp(Colors.White,.35f),Surface.Starburst,.95f),gulp-.02f,.28f,.3f);
            Brief(feed.Streak($"Swallowed {m}",chest,pit,.5f,fel,.8f),gulp,.3f,.5f).Lavish=true;
            Brief(feed.Floor($"Pallor {m}",feet+SZ*.11f,2.8f,wine.Lerp(Colors.White,.2f),Surface.Wave,.8f),gulp,.45f,.15f);
            var meal=feed.Light($"Meal {m}",pit,1,fel,Surface.Spark,.95f);
            Arc(meal,pit,belly,1.4f+.3f*(n%3),10);
            Brief(meal,gulp+.2f+.04f*n,.42f,.6f);meal.FadeOut=.05f;
            n++;
        }
        float fed=gulp+.62f;
        Brief(feed.Light("Swell",belly,3.4f,fel,Surface.Corona,.8f),fed,.5f,.4f);
        var gorge=feed.Add("Gorged",Shape.Sphere,belly,1.6f,2.2f,wine,Surface.Plasma,default,.3f);
        gorge.Segments=16;Brief(gorge,fed,.45f,.7f);gorge.GrowTo=1.35f;gorge.UvScroll=new(.1f,.2f);
        Brief(feed.Floor("Sated ring",W(c.Source)+SZ*.09f,3,fel,Surface.Wave,.7f),fed,.5f,.2f).Lavish=true;
        feed.Lasts(gulp+1.15f);
        Quake(c,born+open,.12f,.35f);Quake(c,hit,.1f,.25f);
        return hit-.2f;
    }

    // ── Crypt Weaver · Spindle Curse · silk spindle ──────────────────────────
    // A spindle wound with grey silk is thrown, unwinds twice around the
    // target's head as it passes and pulls tight with a puff of grave dust.
    float F71SpindleCurse(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color silk=Rgb(.6f,.57f,.5f),violet=Rgb(.56f,.45f,.72f),verd=Rgb(.3f,.62f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.56f),tight=hit-born,fly=tight*.45f,loops=tight*.5f;
        const float round=.48f;
        c.Beats(formed:born+.24f,act:hit-.3f,settle:hit+.08f,end:hit+.55f);
        var s=c.Stage(born,Vector3.Zero);
        var hand=W(c.Source)+SZ*1.25f;
        foreach(int m in c.Marks){
            var head=W(Places[m])+SZ*F69Head(m);
            var way=head-hand;
            float entry=MathF.Atan2(-way.Y,-way.X);
            var near=head+new Vector3(round*MathF.Cos(entry),round*MathF.Sin(entry),0);
            // Thrown in an arc, then twice round the head.
            var hub=s.Hub($"Spindle {m}",hand);
            for(int k=0;k<=6;k++){
                float t=k/6f;
                hub.Path.Add(hand.Lerp(near,t)+SZ*(4*t*(1-t)*.5f));hub.PathAt.Add(fly*t);
            }
            for(int k=1;k<=16;k++){
                float a=entry+k*MathF.Tau/8;
                hub.Path.Add(head+new Vector3(round*MathF.Cos(a),round*MathF.Sin(a),-.02f*k));hub.PathAt.Add(fly+loops*k/16f);
            }
            hub.Duration=fly+loops+.04f;hub.EndAtDuration=true;hub.SpinDegreesPerSecond=1100;
            Piece R(Piece p)=>On(p,hub);
            R(s.Limb($"Shaft {m}",hand-SZ*.34f,hand+SZ*.34f,.07f,verd,Surface.Bronze));
            R(s.Add($"Whorl {m}",Shape.Cylinder,hand-SZ*.22f,.28f,.07f,verd*.8f,Surface.Bronze)).Segments=10;
            R(s.Ovoid($"Cop {m}",hand+SZ*.04f,SZ,.22f,.4f,silk,Surface.Ivory));
            R(s.Light($"Spindle light {m}",hand,.8f,light,Surface.Corona,.5f));
            Brief(s.Streak($"Thread {m}",hand,head,.1f,silk,.7f),fly*.5f,loops+fly*.5f).FadeOut=.1f;
            for(int k=0;k<2;k++){
                float laid=fly+loops*(k==0?.5f:.9f);
                var wrap=s.Add($"Wrap {m}/{k}",Shape.Torus,head-SZ*(.06f+.14f*k),2*round,2*round,silk,Surface.Ivory);
                wrap.Thickness=.07f;wrap.Segments=20;
                wrap.StartAt=laid;wrap.EndAtDuration=true;wrap.Duration=tight-laid+.42f;wrap.FadeOut=.1f;
                wrap.Sizes.AddRange([(0,1),(tight-laid,1),(tight-laid+.05f,.55f),(tight-laid+.3f,.6f)]);
            }
            Brief(s.Light($"Cinch {m}",head,1.7f,light,Surface.Starburst,.9f),tight-.02f,.22f,.3f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.4f;
                var dust=s.Light($"Grave dust {m}/{i}",head+new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),0),1.1f,violet,Surface.Smoke,.5f);
                Brief(dust,tight+.02f*i,.5f,.4f);dust.Travel=new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.4f);dust.Lavish=i==2;
            }
            Brief(s.Floor($"Curse ring {m}",W(Places[m])+SZ*.08f,2.2f,main,Surface.Wave,.8f),tight,.4f,.2f);
        }
        s.Lasts(tight+.5f);
        return born;
    }

    // ── Crypt Weaver · Silk Cradle · silk hammocks ───────────────────────────
    // Two urn posts rise either side of each foe and a silk hammock slings up
    // between them at its feet. The hammocks rock twice and settle.
    float F71SilkCradle(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color silk=Rgb(.62f,.6f,.54f),stone=Rgb(.4f,.45f,.56f),shade=Rgb(.27f,.3f,.4f),moss=Rgb(.3f,.48f,.24f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),sling=hit-born;
        c.Beats(formed:born+.4f,act:hit-.16f,settle:hit+.1f,end:hit+.95f);
        var dir=K9Dir(c);
        int n=0;
        foreach(int m in c.Marks){
            float reach=Math.Clamp(bodies.GetValueOrDefault(m,1.8f)*.55f,.95f,1.4f);
            var s=c.Stage(born,Places[m],Heading(dir));
            var stain=s.Floor("Crypt dust",new(0,0,.05f),2*reach+1.4f,Rgb(.04f,.04f,.06f),Surface.Veil,.6f);
            stain.Blend=Blend.Alpha;stain.FadeIn=.15f;
            for(int side=-1;side<=1;side+=2){
                var foot=new Vector3(0,side*reach,0);
                float up=.04f+.05f*n+(side>0?.04f:0);
                Brief(s.Floor($"Break {side}",foot+SZ*.08f,1.5f,main,Surface.Fracture,.85f),up,sling+.6f-up,.4f).FadeOut=.3f;
                var rise=K9Rise(s,$"Rise {side}",foot,1.9f,up,.24f,sling+.62f,.28f);
                var post=On(s.Add($"Post {side}",Shape.Cylinder,foot+SZ*.55f,.34f,1.1f,stone,Surface.Masonry),rise);post.Segments=8;
                On(s.Ovoid($"Urn {side}",foot+SZ*1.32f,SZ,.46f,.54f,shade,Surface.Carving),rise);
                var lid=On(s.Limb($"Urn lid {side}",foot+SZ*1.56f,foot+SZ*1.76f,.22f,stone,Surface.Masonry,kind:Shape.Cone),rise);lid.Segments=8;lid.Lavish=true;
                On(s.Ovoid($"Moss {side}",foot+new Vector3(.14f,0,.16f),SZ,.3f,.18f,moss,Surface.Plasma),rise).Lavish=side>0;
            }
            // The hammock hangs from the two urns and rocks about the line between them.
            var cradle=s.Hub("Cradle",new(0,0,1.3f));
            cradle.StartAt=sling-.14f;cradle.Sizes.AddRange([(0,.2f),(.14f,1)]);
            cradle.Hinge=SY;cradle.Turn.AddRange([(0,0),(.14f,0),(.3f,15),(.48f,-12),(.66f,8),(.82f,-4),(.95f,0)]);
            On(s.Ovoid("Hammock",new(0,0,.34f),SY,.74f,2*reach-.2f,silk,Surface.Ivory),cradle);
            On(s.Ovoid("Hammock weave",new(0,0,.3f),SY,.82f,2*reach-.1f,moss.Lerp(silk,.5f),Surface.Web,.5f),cradle).Lavish=true;
            for(int side=-1;side<=1;side+=2)
                On(s.Limb($"Sling rope {side}",new(0,side*reach,1.3f),new(0,side*(reach-.25f),.5f),.06f,silk,Surface.Ivory),cradle);
            On(s.Light("Lull",new(0,0,.5f),2.2f,light,Surface.Corona,.5f),cradle);
            Brief(s.Light("Slung",new(0,0,.6f),2.6f,light,Surface.Starburst,.85f),sling-.02f,.26f,.3f);
            Brief(s.Floor("Hush",new(0,0,.09f),2*reach+1.6f,main,Surface.Wave,.8f),sling,.5f,.2f);
            s.Lasts(sling+.95f);
            n++;
        }
        return hit-.3f;
    }

    // ── Crypt Weaver · Brood Burst · burial urn ──────────────────────────────
    // A cracked burial urn rises before the enemy, rocks and splits down its
    // seam. Spiderlings pour out along the floor to every foe and climb.
    float F71BroodBurst(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color clay=Rgb(.7f,.36f,.22f),fired=Rgb(.5f,.24f,.16f),verd=Rgb(.3f,.62f,.5f),bone=Rgb(.6f,.56f,.46f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),swarm=hit-born,split=swarm-.5f;
        c.Beats(formed:born+.36f,act:hit-.5f,settle:hit+.1f,end:hit+.8f);
        var dir=K9Dir(c);
        var spot=K9Open(c.Centre-dir*2.2f,1.2f,-dir);
        var s=c.Stage(born,spot,Heading(dir),1.2f);
        Ground(s,Vector3.Zero,2.8f,main,light,false,swarm+.75f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.3f,.04f,.28f,swarm+.4f,.3f);
        // It rocks harder until it gives.
        rise.Animate=(p,t)=>{if(t>.3f&&t<split)p.Node.Position+=SX*(.05f*Math.Clamp((t-.3f)/Math.Max(.05f,split-.3f),0,1)*MathF.Sin(t*60));};
        Piece R(Piece p)=>On(p,rise);
        R(s.Add("Foot",Shape.Cylinder,new(0,0,.12f),.62f,.24f,fired,Surface.Carving)).Segments=10;
        // Two halves that stand together as one urn and fall open about its foot.
        for(int side=-1;side<=1;side+=2){
            var shell=R(s.Hub($"Half {side}",new(0,side*.1f,.2f)));
            shell.Hinge=SX;shell.Turn.AddRange([(0,0),(split,0),(split+.12f,-side*58),(split+.2f,-side*50)]);
            On(s.Ovoid($"Belly {side}",new(0,side*.16f,.88f),SZ,.98f,1.4f,clay,Surface.Carving),shell);
            var neck=On(s.Add($"Neck {side}",Shape.Cylinder,new(0,side*.1f,1.62f),.42f,.34f,fired,Surface.Carving),shell);neck.Segments=10;
            var lip=On(s.Add($"Lip {side}",Shape.Torus,new(0,side*.1f,1.8f),.5f,.5f,verd,Surface.Bronze),shell);lip.Thickness=.2f;lip.Segments=14;
            var band=On(s.Add($"Band {side}",Shape.Torus,new(0,side*.16f,.95f),1,1,verd,Surface.Bronze),shell);band.Thickness=.07f;band.Segments=18;
            var ear=On(s.Add($"Ear {side}",Shape.Torus,new(0,side*.62f,1.25f),.34f,.34f,fired,Surface.Carving,new(0,90,0)),shell);ear.Thickness=.24f;ear.Segments=10;ear.Lavish=true;
        }
        var crack=R(s.Streak("Crack",new(.5f,0,.3f),new(.5f,.05f,1.6f),.3f,bone.Lerp(Colors.White,.3f),.9f));
        crack.StartAt=.34f;crack.FlashEvery=.09f;crack.FlashOn=.05f;crack.JitterDegrees=10;crack.EndAtDuration=true;crack.Duration=Math.Max(.05f,split-.34f);
        Brief(s.Light("Split",new(0,0,.9f),3.4f,light,Surface.Starburst,.95f),split-.02f,.28f,.3f);
        Brief(s.Floor("Spill ring",new(0,0,.1f),3.4f,main,Surface.Wave,.85f),split,.45f,.2f);
        for(int i=0;i<3;i++){
            float a=i*2.1f+1;
            var sherd=s.Add($"Sherd {i}",Shape.BevelBlock,default,.24f,.16f,i==1?fired:clay,Surface.Carving,new(i*50,30,i*70));
            Arc(sherd,new(0,0,1),new(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.08f),.8f,8);
            Brief(sherd,split+.01f*i,.45f);sherd.SwingDegrees=300;sherd.Lavish=i>0;
        }
        s.Lasts(swarm+.75f);

        // The brood: a shadow and five spiderlings to each foe, which then climb it.
        var brood=c.Stage(born,Vector3.Zero);
        var nest=W(spot)+SZ*.1f;
        float crawl=swarm-split;
        int n=0;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            var way=feet-nest;
            var across=new Vector3(-way.Y,way.X,0).Normalized();
            var shadow=brood.Floor($"Carpet {m}",nest,1.6f,Rgb(.05f,.04f,.03f),Surface.Veil,.7f);
            shadow.Blend=Blend.Alpha;
            shadow.Path.AddRange([nest+SZ*.03f,feet+SZ*.06f]);
            shadow.StartAt=split+.02f;shadow.Duration=crawl;shadow.EndAtDuration=true;shadow.FadeOut=.1f;
            for(int i=0;i<5;i++){
                float lane=(i-2)*.22f;
                var mite=brood.Ovoid($"Spiderling {m}/{i}",nest,SX,.13f,.17f,i%2==0?bone:verd*.6f,Surface.Runestone);
                mite.Segments=6;
                var perch=feet+new Vector3(.25f*MathF.Cos(i*1.3f),.25f*MathF.Sin(i*1.3f),.5f+.22f*i);
                mite.Path.AddRange([nest,nest+way*.5f+across*(lane*1.6f)+SZ*.05f,feet+across*lane+SZ*.06f,perch]);
                mite.PathAt.AddRange([0,crawl*.5f,crawl,crawl+.26f]);
                mite.StartAt=split+.025f*i+.01f*n;mite.Duration=crawl+.3f;mite.EndAtDuration=true;mite.FadeOut=.06f;mite.Lavish=i>2;
            }
            Brief(brood.Floor($"Crawl ring {m}",feet+SZ*.09f,2.8f,main,Surface.Wave,.85f),swarm,.5f,.2f);
            Brief(brood.Light($"Bites {m}",feet+SZ*1,2.2f,light,Surface.Starburst,.85f),swarm-.02f,.28f,.3f);
            var taint=brood.Light($"Taint {m}",feet+SZ*.7f,2.2f,verd,Surface.Smoke,.5f);
            Brief(taint,swarm+.05f,.65f,.6f);taint.Travel=SZ*.8f;
            n++;
        }
        brood.Lasts(swarm+.8f);
        Quake(c,born+split,.06f,.25f);
        return hit-.5f;
    }

    // ── Crypt Weaver · Unravel · obsidian carding comb ───────────────────────
    // Dark only. A carding comb of black glass rakes once down the target and
    // its wards come away as wine-coloured threads, which wind onto a fel-green
    // bobbin beside the caster.
    float F71Unravel(Casting c)
    {
        c.Tone=null;
        Color glass=Rgb(.07f,.06f,.1f),sheen=Rgb(.24f,.18f,.32f),wine=Rgb(.5f,.06f,.2f),fel=Rgb(.5f,1,.3f),felGlass=Rgb(.22f,.6f,.18f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.82f),rake=hit-born;
        c.Beats(formed:born+.44f,act:hit-.22f,settle:hit+.08f,end:hit+.85f);
        var dir=K9Dir(c);
        // The bobbin stands on a pin beside the caster.
        var stand=K9Open(c.Source+dir*1.3f+new Vector3(0,0,-.9f),.8f,dir);
        var b=c.Stage(born,stand);
        var dark=b.Floor("Pin shadow",new(0,0,.05f),1.6f,Rgb(.03f,.02f,.04f),Surface.Veil,.7f);
        dark.Blend=Blend.Alpha;dark.FadeIn=.15f;
        Sculpt.Sprout(b.Limb("Pin",new(0,0,0),new(0,0,1.75f),.07f,glass,Surface.Runestone),0,.22f);
        var lower=b.Add("Lower flange",Shape.Cylinder,new(0,0,.95f),.56f,.07f,felGlass,Surface.Plasma);lower.Segments=14;lower.StartAt=.1f;
        var upper=b.Add("Upper flange",Shape.Cylinder,new(0,0,1.65f),.56f,.07f,felGlass,Surface.Plasma);upper.Segments=14;upper.StartAt=.14f;
        b.Ovoid("Core",new(0,0,1.3f),SZ,.2f,.66f,sheen,Surface.Runestone).StartAt=.12f;
        var wound=b.Ovoid("Wound thread",new(0,0,1.3f),SZ,.46f,.6f,wine,Surface.Plasma);
        wound.StartAt=rake+.2f;wound.UvScroll=new(1.4f,0);wound.Sizes.AddRange([(0,.3f),(.4f,1)]);
        b.Light("Fel shine",new(0,0,1.3f),1.5f,fel,Surface.Corona,.6f).StartAt=.15f;
        b.Lasts(rake+.82f);
        foreach(int m in c.Marks){
            float tall=Math.Clamp(bodies.GetValueOrDefault(m,1.8f),1.5f,2.6f);
            var s=c.Stage(born,Places[m],Heading(dir));
            var stain=s.Floor("Shadow",new(0,0,.05f),2.4f,Rgb(.03f,.02f,.04f),Surface.Veil,.65f);
            stain.Blend=Blend.Alpha;stain.FadeIn=.15f;
            // The comb forms on the caster's side of the target, below its name plate, and rakes down on the hit.
            // It is wider than the target and a violet that shows on the grass: black glass at its old size was
            // lost behind the plate.
            Color obsidian=Rgb(.3f,.18f,.5f),edge=Rgb(.7f,.56f,.92f);
            var top=new Vector3(-1,0,Math.Min(tall+.15f,2.1f));
            var comb=s.Hub("Comb",top);
            comb.StartAt=.12f;comb.Sizes.AddRange([(0,.2f),(.24f,1)]);
            float begin=rake-.22f-comb.StartAt;
            comb.Path.AddRange([top,top,new(-1,0,.6f),new(-1.35f,0,.85f)]);comb.PathAt.AddRange([0,begin,begin+.22f,begin+.42f]);
            comb.EndAtDuration=true;comb.Duration=begin+.56f;
            Piece T(Piece p)=>On(p,comb);
            T(s.Limb("Back",top+new Vector3(0,-1.05f,0),top+new Vector3(0,1.05f,0),.34f,obsidian,Surface.Plasma));
            T(s.Limb("Handle",top+new Vector3(-.1f,0,.05f),top+new Vector3(-1,0,.6f),.24f,edge,Surface.Runestone));
            T(s.Ovoid("Pommel",top+new Vector3(-1,0,.6f),SZ,.36f,.36f,felGlass,Surface.Plasma));
            for(int i=0;i<7;i++){
                float y=-.9f+.3f*i;
                // The tines hang down from the back, across the view, in a lighter violet: pointing at the target they were
                // end-on to the camera and the comb read as a plank.
                var tine=T(s.Limb($"Tine {i}",top+new Vector3(.06f,y,-.1f),top+new Vector3(.22f,y,-1.05f),.24f,edge,Surface.Plasma,kind:Shape.Cone));
                tine.Segments=6;tine.StartAt=.12f+.02f*i;
                if(i%3==0)T(s.Light($"Tine glint {i}",top+new Vector3(.22f,y,-1.05f),.6f,fel,Surface.Spark,.85f)).Lavish=true;
            }
            // The wards show as a pale shell, which the comb takes off.
            var chest=new Vector3(0,0,tall*.6f);
            var ward=s.Add("Ward",Shape.Sphere,chest,1.5f,tall+.3f,wine.Lerp(Colors.White,.3f),Surface.Plasma,default,.28f);
            ward.Segments=18;ward.StartAt=.2f;ward.FadeIn=.2f;ward.EndAtDuration=true;ward.Duration=rake-.14f;ward.FadeOut=.06f;ward.UvScroll=new(.1f,.15f);
            Brief(s.Light("Raked",chest,2.6f,wine.Lerp(Colors.White,.4f),Surface.Starburst,.95f),rake-.03f,.26f,.3f);
            for(int i=0;i<3;i++)
                Brief(s.Streak($"Rake line {i}",new(-.12f,-.4f+.4f*i,tall+.3f),new(-.12f,-.4f+.4f*i,.6f),.22f,i==1?fel:wine,.9f),rake-.16f+.02f*i,.3f,.5f).Lavish=i!=1;
            Brief(s.Floor("Bared",new(0,0,.09f),2.8f,wine.Lerp(Colors.White,.2f),Surface.Wave,.85f),rake,.45f,.2f);
            s.Lasts(rake+.5f);

            var pull=c.Stage(born,Vector3.Zero);
            var origin=W(Places[m])+SZ*(tall*.6f);
            var spool=W(stand)+SZ*1.3f;
            for(int i=0;i<5;i++){
                var start=origin+new Vector3(0,.25f*(i-2),.2f*(i-2));
                float leave=rake+.02f+.05f*i,lift=.9f+.25f*(i%3);
                var line=pull.Streak($"Thread {i}",start,start.Lerp(spool,.5f)+SZ*lift,.12f,wine,.8f);
                Brief(line,leave,.3f,.6f);line.Lavish=i%2==1;
                var knot=pull.Light($"Thread end {i}",start,.5f,i%2==0?wine.Lerp(Colors.White,.3f):fel,Surface.Spark,.95f);
                Arc(knot,start,spool,lift,10);
                Brief(knot,leave,.4f);knot.FadeOut=.05f;
            }
            Brief(pull.Light("Wound on",spool,1.8f,fel,Surface.Starburst,.8f),rake+.42f,.3f,.4f);
            pull.Lasts(rake+.8f);
        }
        return hit-.24f;
    }

    // ── Crypt Weaver · Silk Grave · crypt niches ─────────────────────────────
    // A wall of stone burial niches rises behind the enemy. A silk rope shoots
    // out of a niche to each foe and hauls taut, coils bind it where it stands
    // and a sheet of web seals the mouth of its niche.
    float F71SilkGrave(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.4f,.45f,.55f),shade=Rgb(.26f,.3f,.4f),silk=Rgb(.62f,.6f,.54f),lichen=Rgb(.72f,.68f,.28f),hollow=Rgb(.06f,.07f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),haul=hit-born;
        c.Beats(formed:born+.56f,act:hit-.36f,settle:hit+.12f,end:hit+1.05f);
        // Behind the enemy for the party's caster. An enemy's wall stands upstage of the party, where the view has room.
        var back=c.Who.Enemy?new Vector3(.3f,0,-1).Normalized():K9Dir(c);
        var seat=K9Open(c.Centre+back*(c.Who.Enemy?1.9f:1.5f),.7f,back);
        float yaw=Heading(-back);
        var s=c.Stage(born,seat,yaw);
        // One bay for each foe, with spare bays either side so the wall is never a single cell.
        int cols=c.Marks.Length switch{1=>3,2=>4,var count=>count};
        const float bay=1.12f;
        float wide=cols*bay+.3f;
        Ground(s,Vector3.Zero,Math.Min(wide+.8f,6.5f),main,light,false,haul+1);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.3f,.05f,.34f,haul+.62f,.34f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Add("Plinth",Shape.BevelBlock,new(0,0,.2f),wide,.44f,shade,Surface.Masonry,new(0,0,90)));
        R(s.Add("Cornice",Shape.BevelBlock,new(0,0,1.72f),wide+.16f,.36f,stone,Surface.Masonry,new(0,0,90))).StartAt=.08f;
        R(K9Card(s,"Hollows",new(-.1f,0,.4f),wide-.2f,1.2f,hollow,Surface.Plain,new(0,0,90))).StartAt=.04f;
        for(int j=0;j<=cols;j++){
            var pier=R(s.Add($"Pier {j}",Shape.BevelBlock,new(0,(j-cols*.5f)*bay,.98f),1.16f,.3f,j%2==0?stone:shade,Surface.Masonry,new(0,90,0)));
            pier.StartAt=.04f+.02f*j;
        }
        for(int i=0;i<3;i++){
            var growth=R(s.Ovoid($"Lichen {i}",new(.14f,(i-1)*wide*.3f+.2f,1.74f+.1f*(i%2)),SX,.3f+.08f*i,.1f,lichen,Surface.Plasma));
            growth.StartAt=.14f+.03f*i;growth.Lavish=i==1;
        }
        var bound=c.Marks.Select(m=>(Id:m,At:F69Local(seat,yaw,Places[m]))).OrderBy(x=>x.At.Y).ToArray();
        int spare=(cols-bound.Length)/2;
        // A bay no rope uses holds an urn.
        for(int k=0;k<cols;k++){
            if(k>=spare&&k<spare+bound.Length)continue;
            R(s.Ovoid($"Urn {k}",new(.02f,(k-(cols-1)*.5f)*bay,.78f),SZ,.42f,.6f,shade,Surface.Carving)).Lavish=true;
        }
        for(int j=0;j<bound.Length;j++){
            var (m,feet)=bound[j];
            float y=(j+spare-(cols-1)*.5f)*bay,shoot=haul-.3f+.02f*j,taut=haul-shoot;
            var mouth=new Vector3(.12f,y,1);
            var chest=feet+SZ*1.05f;
            // The rope grows out of its niche to the foe, then takes up the slack.
            var rope=s.Limb($"Rope {m}",mouth,chest,.08f,silk,Surface.Ivory);
            rope.StartAt=shoot;rope.EndAtDuration=true;rope.Duration=taut+.6f;rope.FadeOut=.1f;
            rope.Sizes.AddRange([(0,.04f),(taut,1),(taut+.1f,.92f),(taut+.24f,.95f)]);
            var glint=s.Light($"Rope end {m}",mouth,.5f,light,Surface.Spark,.9f);
            glint.Path.AddRange([mouth,chest]);glint.StartAt=shoot;glint.Duration=taut;glint.EndAtDuration=true;glint.FadeOut=0;glint.Lavish=true;
            for(int k=0;k<2;k++){
                var coil=s.Add($"Coil {m}/{k}",Shape.Torus,feet+SZ*(.7f+.55f*k),1.3f,1.3f,silk,Surface.Ivory);
                coil.Thickness=.06f;coil.Segments=18;
                Brief(coil,haul+.03f*k,.6f,1.6f);coil.FadeOut=.12f;coil.Lavish=k>0;
            }
            Brief(s.Light($"Yank {m}",chest,2.6f,light,Surface.Starburst,.95f),haul-.02f,.28f,.3f);
            var snare=s.Floor($"Floor web {m}",feet+SZ*.09f,2.8f,silk,Surface.Web,.85f);
            Brief(snare,haul,.9f,.3f);snare.FadeOut=.3f;
            var seal=R(K9Card(s,$"Seal {m}",new(.17f,y,.42f),bay-.3f,1.16f,silk,Surface.Web,new(0,0,90),.9f));
            seal.StartAt=haul+.12f+.03f*j;seal.Sizes.AddRange([(0,.2f),(.16f,1)]);
            Brief(s.Light($"Sealed {m}",new(.2f,y,1),1.6f,light,Surface.Spark,.7f),haul+.12f+.03f*j,.26f,.4f).Lavish=true;
        }
        s.Lasts(haul+1);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        Quake(c,born+.05f,.08f,.35f);Quake(c,hit,.08f,.2f);
        return hit-.4f;
    }
}
