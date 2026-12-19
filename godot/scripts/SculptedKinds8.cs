using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Family-original signatures for kinds 72 to 81: skull, watchtower, whelp, peak,
// scales, pinwheel, windmill, columns, seedlings and acorns. Each is one subject
// in its own colours. The element palette tints light only. Times are 1x turn seconds.
public partial class Valley
{
    static Sculptor[] Kinds8Table()=>[
        new("kind:72","skull",(v,c)=>v.SculptPlagueWalker(c),.1f),
        new("kind:73","watchtower",(v,c)=>v.SculptRisenWatchman(c),.2f,CastMode.Close),
        new("kind:74","whelp",(v,c)=>v.SculptHatchling(c),.2f),
        new("kind:75","peak",(v,c)=>v.SculptPeakDrake(c),.24f),
        new("kind:76","scales",(v,c)=>v.SculptScaleWarden(c),.22f,CastMode.Close),
        new("kind:77","pinwheel",(v,c)=>v.SculptFlameChanneler(c),.22f),
        new("kind:78","windmill",(v,c)=>v.SculptTempest(c),.16f),
        new("kind:79","columns",(v,c)=>v.SculptEarthWarden(c),.24f,CastMode.Close),
        new("kind:80","seedlings",(v,c)=>v.SculptSapling(c),0),
        new("kind:81","acorns",(v,c)=>v.SculptAncientProtector(c),.2f)];

    // The level direction from the caster to its targets, or the way it faces when they are its own side.
    static Vector3 K8Dir(Casting c)
    {
        var flat=new Vector3(c.Line.X,0,c.Line.Z);
        return flat.LengthSquared()>.25f?flat.Normalized():c.Facing.Normalized();
    }
    // Euler degrees (roll, pitch, yaw) of the rotation whose columns are x, y and z.
    static Vector3 K8Euler(Vector3 x,Vector3 y,Vector3 z)=>
        new Vector3(MathF.Atan2(y.Z,z.Z),-MathF.Asin(Math.Clamp(x.Z,-1,1)),MathF.Atan2(x.Y,x.X))*(180/MathF.PI);
    // A square-hewn timber between two points.
    static Piece K8Beam(Sculpt s,string name,Vector3 a,Vector3 b,float thick,Color tint,Surface surface=Surface.Plank)
    {
        var d=b-a;
        float len=Math.Max(.01f,d.Length());
        var euler=new Vector3(0,-Mathf.RadToDeg(MathF.Asin(Math.Clamp(d.Z/len,-1,1))),Mathf.RadToDeg(MathF.Atan2(d.Y,d.X)));
        return s.Add(name,Shape.BevelBlock,(a+b)*.5f,len,thick,tint,surface,euler);
    }
    // A flat card whose width runs along one direction and whose height runs along another.
    static Piece K8Card(Sculpt s,string name,Vector3 centre,Vector3 across,Vector3 up,float w,float h,Color tint,Surface surface,float? glow=null)
    {
        var x=across.Normalized();
        var z=(up-up.Dot(x)*x).Normalized();
        return s.Add(name,Shape.Rect,centre,w,h,tint,surface,K8Euler(x,z.Cross(x),z),glow);
    }
    // The first of a few candidate spots near a point with clear floor, or the clearest of them.
    // Callers list the spots away from the camera first, so a tall subject hides no unit.
    Vector3 K8Spot(Vector3 near,params Vector3[] offsets)
    {
        var best=near+offsets[0];
        float room=-1;
        foreach(var offset in offsets){
            var at=near+offset;
            float clear=Places.Values.Min(v=>v.DistanceTo(at));
            if(clear>=1.35f)return at;
            if(clear>room){room=clear;best=at;}
        }
        return best;
    }

    // ── Last breath · skull ──────────────────────────────────────────────────
    // A huge cracked skull shoulders up out of grave earth before the caster,
    // facing the enemy. Its eyes kindle, its jaw drops and one long breath of
    // vapour rolls over the whole line.
    float SculptPlagueWalker(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bone=Rgb(.47f,.45f,.37f),shadow=Rgb(.07f,.06f,.06f),earth=Rgb(.25f,.19f,.13f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),gasp=hit-born;
        c.Beats(formed:born+.48f,act:hit-.3f,settle:hit+.12f,end:hit+1.3f);
        var dir=K8Dir(c);
        const float size=1.45f;
        float reach=Math.Max(3.4f,c.Line.Length()),forward=Math.Min(2.7f,reach*.34f);
        var s=c.Stage(born,K9Open(c.Source+dir*forward,1.2f,dir),Heading((dir+new Vector3(0,0,.35f)).Normalized()),size);
        float far=(reach-forward)/size;
        Ground(s,Vector3.Zero,3.3f,main,light,false,gasp+1.25f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*3,Vector3.Zero,Vector3.Zero,-SZ*3.2f]);
        rise.PathAt.AddRange([.05f,.42f,gasp+.7f,gasp+1]);
        rise.Animate=(part,time)=>{if(time<.5f)part.Node.Position+=SY*(.03f*MathF.Sin(time*60));};
        Piece R(Piece p)=>On(p,rise);
        var crown=new Vector3(-.2f,0,1.55f);
        Vector3 Dome(float lon,float lat)=>crown+new Vector3(1.12f*MathF.Cos(lat)*MathF.Cos(lon),.97f*MathF.Cos(lat)*MathF.Sin(lon),.97f*MathF.Sin(lat));
        R(s.Ovoid("Cranium",crown,SX,1.9f,2.2f,bone,Surface.Ivory));
        R(s.Ovoid("Brow",new(.66f,0,1.52f),SY,.46f,1.75f,bone,Surface.Ivory));
        R(s.Ovoid("Upper jaw",new(.72f,0,.74f),SY,.5f,1.34f,bone,Surface.Ivory));
        R(s.Limb("Nose",new(1,0,.84f),new(.96f,0,1.14f),.36f,shadow,Surface.Runestone,kind:Shape.Cone)).Segments=6;
        // Cracks run over the dome, dark in the bone and lit from inside.
        (float Lon,float Lat)[][] cracks=[[(.5f,1.2f),(.2f,.95f),(.45f,.7f),(.25f,.45f)],[(-.9f,1.1f),(-1.3f,.8f),(-1.1f,.55f)],[(2.4f,1),(2.8f,.7f),(2.6f,.45f)]];
        for(int k=0;k<cracks.Length;k++){
            for(int j=1;j<cracks[k].Length;j++)
                R(s.Limb($"Crack {k}/{j}",Dome(cracks[k][j-1].Lon,cracks[k][j-1].Lat),Dome(cracks[k][j].Lon,cracks[k][j].Lat),.07f,shadow,Surface.Runestone));
            var seam=R(s.Streak($"Crack light {k}",Dome(cracks[k][0].Lon,cracks[k][0].Lat),Dome(cracks[k][^1].Lon,cracks[k][^1].Lat),.3f,main,.55f));
            seam.StartAt=.45f+.05f*k;seam.FadeIn=.3f;seam.Lavish=k==2;
        }
        for(int side=-1;side<=1;side+=2){
            R(s.Ovoid($"Socket {side}",new(.86f,side*.42f,1.3f),SX,.52f,.34f,shadow,Surface.Runestone));
            R(s.Ovoid($"Cheek {side}",new(.62f,side*.74f,1),SX,.4f,.72f,bone,Surface.Ivory));
            R(s.Ovoid($"Temple {side}",new(.05f,side*.9f,1.22f),SY,.5f,.2f,shadow,Surface.Runestone)).Lavish=true;
            var ember=R(s.Light($"Eye glow {side}",new(1.04f,side*.42f,1.3f),.5f,main,Surface.Spark,.6f));
            ember.StartAt=.4f;ember.FadeIn=.2f;
            ember.Sizes.AddRange([(0,1),(gasp-.74f,1),(gasp-.5f,2.4f),(gasp+.2f,1.7f)]);
        }
        for(int k=-3;k<=3;k++){
            var root=new Vector3(.97f-.035f*k*k,k*.17f,.6f);
            R(s.Limb($"Upper tooth {k}",root,root-SZ*(k==0?.3f:.26f),.16f,Bone,Surface.Ivory,kind:Shape.Cone));
        }
        // The jaw hangs from a joint behind the cheeks and drops for the breath.
        var hinge=new Vector3(-.3f,0,.66f);
        var jaw=R(s.Hub("Jaw",hinge));
        jaw.Hinge=SY;
        jaw.Turn.AddRange([(0,0),(gasp-.3f,0),(gasp-.16f,30),(gasp-.08f,26),(gasp+.55f,24),(gasp+.75f,3)]);
        On(s.Ovoid("Chin",new(.8f,0,.16f),SY,.38f,1.24f,bone,Surface.Ivory),jaw);
        for(int side=-1;side<=1;side+=2){
            On(s.Limb($"Ramus {side}",new(-.3f,side*.8f,.7f),new(.6f,side*.62f,.2f),.3f,bone,Surface.Ivory),jaw);
            On(s.Ovoid($"Condyle {side}",new(-.3f,side*.8f,.7f),SZ,.36f,.36f,bone,Surface.Ivory),jaw);
        }
        for(int k=-3;k<=3;k++){
            var root=new Vector3(.95f-.035f*k*k,k*.17f,.28f);
            On(s.Limb($"Lower tooth {k}",root,root+SZ*.24f,.15f,Bone,Surface.Ivory,kind:Shape.Cone),jaw);
        }
        var throat=R(s.Light("Throat",new(.72f,0,.48f),1.5f,main,Surface.Corona,.7f));
        throat.StartAt=gasp-.3f;throat.FadeIn=.15f;
        // Grave earth is shouldered aside as the skull comes up.
        for(int i=0;i<7;i++){
            float turn=i*MathF.Tau/7+.3f;
            var out7=new Vector3(MathF.Cos(turn),MathF.Sin(turn),0);
            var clod=s.Ovoid($"Clod {i}",out7*1.5f+SZ*.12f,SZ,.5f+.08f*(i%3),.34f,earth,Surface.Plasma);
            clod.StartAt=.06f+.02f*i;clod.FadeIn=.08f;clod.Travel=out7*.32f;clod.Duration=.4f;clod.Lavish=i%2==1;
        }
        // The breath leaves the mouth, crosses the lane and spreads over the line.
        var mouth=new Vector3(1.05f,0,.5f);
        float blow=gasp-.2f,wide=c.Spread/size*.7f;
        Brief(s.Streak("Breath",mouth,new(far+1.2f,0,.7f),2.6f,main,.75f),blow,.85f,.35f);
        Brief(s.Streak("Breath core",mouth,new(far+.4f,0,.6f),1.2f,light,.6f),blow+.04f,.6f,.35f).Lavish=true;
        for(int i=0;i<8;i++){
            float lane=((i%4)-1.5f)/1.5f*wide;
            var cloud=s.Light($"Vapour {i}",mouth,2.2f+.3f*(i%3),i%2==0?main:main.Lerp(Rgb(.2f,.24f,.16f),.5f),Surface.Smoke,.6f);
            cloud.Path.AddRange([mouth,new(far*.55f,lane*.5f,.8f),new(far+.3f*(i%3),lane,.7f+.15f*(i%2)),new(far+1.4f,lane*1.2f,1.1f)]);
            cloud.PathAt.AddRange([0,.14f,.3f,.9f]);
            Brief(cloud,blow+.045f*i,.95f,.35f);cloud.Lavish=i>4;
        }
        s.Lasts(gasp+1.28f);
        foreach(int m in c.Marks){
            var each=c.Stage(hit-.02f,Places[m]);
            each.Floor("Blight stain",new(0,0,.05f),2.6f,Rgb(.03f,.05f,.02f),Surface.Veil,.7f).Blend=Blend.Alpha;
            Brief(each.Floor("Blight ring",new(0,0,.1f),3,main,Surface.Wave,.8f),0,.5f,.2f);
            Brief(each.Light("Choke",new(0,0,1.1f),2,light,Surface.Starburst,.6f),0,.3f,.3f);
            for(int i=0;i<3;i++){
                var fume=each.Light($"Fume {i}",new(.3f*MathF.Cos(i*2.1f),.3f*MathF.Sin(i*2.1f),.9f+.25f*i),1.9f,main,Surface.Smoke,.55f);
                Brief(fume,.05f*i,.95f,.5f);fume.Travel=SZ*.7f;fume.Lavish=i==2;
            }
            for(int i=0;i<5;i++){
                float turn=i*MathF.Tau/5;
                var drip=each.Add($"Drip {i}",Shape.Sphere,new(.45f*MathF.Cos(turn),.45f*MathF.Sin(turn),1.7f+.1f*(i%3)),.12f,.2f,main,Surface.Plasma,default,.9f);
                drip.Travel=-SZ*1.5f;Brief(drip,.12f+.06f*i,.45f);drip.Lavish=i>2;
            }
            each.Lasts(1.1f);
        }
        Quake(c,born+.06f,.06f,.35f);
        return hit-.3f;
    }

    // ── Bone splinters · watchtower ──────────────────────────────────────────
    // As the watchman closes, a rickety timber watchtower stands up beside the
    // enemy line, sways, and comes down across it on the blow. Its roof and bell
    // break loose and land a moment later for the second hit.
    float SculptRisenWatchman(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color timber=Rgb(.42f,.3f,.19f),dark=Rgb(.25f,.18f,.12f),shingle=Rgb(.32f,.27f,.25f),bronze=Rgb(.62f,.46f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),crash=hit-born;
        c.Beats(formed:born+.42f,act:hit-.3f,settle:hit+.25f,end:hit+1.15f);
        var dir=K8Dir(c);
        var lateral=dir.Cross(Vector3.Up).Normalized();
        // It stands on the far side of the line, so it falls toward the camera.
        if(lateral.Z>0)lateral=-lateral;
        float away=c.Spread*.7f+1.3f,tall=Math.Min(5,away+c.Spread*.5f),deck=tall*.72f;
        var s=c.Stage(born,c.Centre+lateral*away,Heading(-lateral));
        Ground(s,Vector3.Zero,2.8f,main,light,false,crash+1.1f);
        var tower=s.Hub("Tower",default);
        tower.Hinge=SY;
        tower.Turn.AddRange([(0,0),(.3f,-3),(.5f,2.5f),(crash-.3f,-2),(crash-.16f,14),(crash-.06f,52),(crash,86),(crash+.06f,82),(crash+.14f,87)]);
        tower.Path.AddRange([Vector3.Zero,Vector3.Zero,-SZ*2.2f]);
        tower.PathAt.AddRange([0,crash+.55f,crash+.9f]);
        Piece T(Piece p)=>On(p,tower);
        Vector3 Leg(int sx,int sy,float f)=>new Vector3(sx*.78f,sy*.78f,0).Lerp(new Vector3(sx*.52f,sy*.52f,deck),f);
        (int X,int Y)[] corners=[(-1,-1),(1,-1),(1,1),(-1,1)];
        for(int q=0;q<4;q++){
            var corner=corners[q];var next=corners[(q+1)%4];
            var post=T(s.Limb($"Post {q}",Leg(corner.X,corner.Y,0)-SZ*.2f,Leg(corner.X,corner.Y,1),.2f,timber,Surface.Bark));
            Sprout(post,.03f*q,.24f,.06f);
            for(int level=0;level<2;level++){
                float low=.08f+.46f*level,high=low+.4f;
                var brace=T(K8Beam(s,$"Brace {q}/{level}",Leg(corner.X,corner.Y,low),Leg(next.X,next.Y,high),.1f,dark));
                brace.StartAt=.22f+.03f*q+.05f*level;brace.FadeIn=.1f;
                if(level==1)continue;
                var cross=T(K8Beam(s,$"Cross {q}",Leg(next.X,next.Y,low),Leg(corner.X,corner.Y,high),.1f,dark));
                cross.StartAt=.26f+.03f*q;cross.FadeIn=.1f;cross.Lavish=q%2==1;
            }
            var girt=T(K8Beam(s,$"Girt {q}",Leg(corner.X,corner.Y,.5f),Leg(next.X,next.Y,.5f),.11f,timber));
            girt.StartAt=.24f+.03f*q;girt.FadeIn=.1f;
            // Above the deck the corner posts carry a rail and the roof.
            var stub=new Vector3(corner.X*.52f,corner.Y*.52f,deck+.1f);
            var far=new Vector3(next.X*.52f,next.Y*.52f,deck+.1f);
            var roofPost=T(s.Limb($"Roof post {q}",stub,stub+SZ*.86f,.11f,timber,Surface.Bark));
            roofPost.StartAt=.4f+.02f*q;roofPost.FadeIn=.1f;
            var rail=T(K8Beam(s,$"Rail {q}",stub+SZ*.42f,far+SZ*.42f,.08f,dark));
            rail.StartAt=.44f+.02f*q;rail.FadeIn=.1f;rail.Lavish=q%2==1;
        }
        for(int j=0;j<5;j++){
            float y=-.6f+.3f*j;
            var plank=T(K8Beam(s,$"Deck {j}",new Vector3(-.74f,y,deck),new Vector3(.74f,y,deck),.27f,j%2==0?timber:dark));
            plank.StartAt=.34f+.02f*j;plank.FadeIn=.1f;
        }
        for(int rail=0;rail<2;rail++){
            float y=rail==0?-.2f:.2f;
            var stile=T(s.Limb($"Ladder stile {rail}",new(.98f,y,0),new(.66f,y,deck),.06f,dark,Surface.Bark));
            stile.StartAt=.3f;stile.FadeIn=.1f;
        }
        for(int j=0;j<6;j++){
            float f=(j+1)/7f;
            var rung=T(s.Limb($"Rung {j}",new Vector3(.98f,-.2f,0).Lerp(new Vector3(.66f,-.2f,deck),f),new Vector3(.98f,.2f,0).Lerp(new Vector3(.66f,.2f,deck),f),.045f,timber,Surface.Bark));
            rung.StartAt=.32f+.02f*j;rung.FadeIn=.1f;rung.Lavish=j%2==1;
        }
        // The roof and its bell ride their own carrier, which breaks loose on the crash.
        var eave=new Vector3(0,0,deck+.96f);
        var roof=T(s.Hub("Roof",eave));
        roof.Path.AddRange([eave,eave,eave+new Vector3(-.5f,0,.7f),eave+new Vector3(-.15f,0,1.1f)]);
        roof.PathAt.AddRange([0,crash,crash+.1f,crash+.2f]);
        roof.Hinge=SY;roof.Turn.AddRange([(0,0),(crash,0),(crash+.2f,-48),(crash+.3f,-40)]);
        var hung=eave-SZ*.34f;
        var shingles=On(s.Add("Shingles",Shape.Cone,eave+SZ*.45f,2.1f,.9f,shingle,Surface.Masonry),roof);
        shingles.Segments=6;
        var eaves=On(s.Add("Eaves",Shape.Torus,eave+SZ*.02f,2,2,dark,Surface.Runestone),roof);
        eaves.Thickness=.05f;eaves.Segments=6;eaves.Lavish=true;
        On(s.Limb("Finial",eave+SZ*.88f,eave+SZ*1.22f,.09f,dark,Surface.Runestone,kind:Shape.Cone),roof);
        On(K8Beam(s,"Yoke",eave+new Vector3(-.5f,0,-.06f),eave+new Vector3(.5f,0,-.06f),.1f,dark),roof);
        var bell=On(s.Add("Bell",Shape.Cone,hung,.56f,.5f,bronze,Surface.Runestone),roof);
        bell.Segments=14;
        var lip=On(s.Add("Bell lip",Shape.Torus,hung-SZ*.25f,.56f,.56f,bronze,Surface.Runestone),roof);
        lip.Thickness=.14f;
        On(s.Ovoid("Clapper",hung-SZ*.3f,SZ,.13f,.13f,dark,Surface.Runestone),roof);
        On(s.Limb("Bell rope",hung+SZ*.25f,eave-SZ*.06f,.04f,dark,Surface.Bark),roof).Lavish=true;
        foreach(var piece in s.Pieces.Where(x=>x.Parent==roof)){piece.StartAt=.46f;piece.FadeIn=.1f;}
        var lamp=On(s.Light("Watch lamp",hung,.9f,light,Surface.Spark,.8f),roof);
        lamp.StartAt=.5f;lamp.FadeIn=.1f;
        s.Lasts(crash+1.08f);

        // Where it comes down: a stain, a break in the floor, dust and flying timber.
        float spread=Math.Max(1,c.Spread/3);
        var wreck=c.Stage(hit,c.Centre,Heading(-lateral),spread);
        wreck.Floor("Wreck stain",new(0,0,.05f),6.2f,Rgb(.04f,.03f,.02f),Surface.Veil,.8f).Blend=Blend.Alpha;
        Late(wreck.Floor("Split floor",new(0,0,.09f),5.8f,main,Surface.Fracture,.9f),0).FadeIn=.06f;
        Brief(wreck.Floor("Crash ring",new(0,0,.14f),7.6f,main,Surface.Wave,.95f),0,.6f,.12f);
        Brief(wreck.Light("Crash",new(0,0,.8f),4.8f,light,Surface.Starburst,1),-.02f,.32f,.3f);
        Brief(wreck.Streak("Fall line",new(-3.2f,0,.3f),new(2.6f,0,.3f),1.5f,light,.8f),-.02f,.36f,.3f);
        for(int i=0;i<12;i++){
            float turn=i*2.399963f,toss=1.4f+.5f*(i%3);
            var chip=wreck.Add($"Splinter {i}",Shape.BevelBlock,default,.5f+.12f*(i%3),.09f,i%2==0?timber:dark,Surface.Plank,new(i*40,25,i*70));
            Arc(chip,new(.4f*MathF.Cos(turn),.4f*MathF.Sin(turn),.4f),new(toss*MathF.Cos(turn),toss*MathF.Sin(turn),.1f),.9f+.3f*(i%4),8);
            Brief(chip,.02f*(i%5),.5f+.06f*(i%4));chip.FadeOut=.08f;chip.SwingDegrees=300;chip.Lavish=i>5;
        }
        for(int i=0;i<6;i++){
            float turn=i*MathF.Tau/6+.4f;
            var dust=wreck.Light($"Dust {i}",new(1.8f*MathF.Cos(turn),1.8f*MathF.Sin(turn),.5f),2.6f,Rgb(.55f,.48f,.4f),Surface.Smoke,.5f);
            Brief(dust,.04f*i,1,.5f);dust.Travel=SZ*1.1f;dust.Lavish=i%2==1;
        }
        // The second hit: the roof lands past the line and the bell rings once.
        var landed=new Vector3((deck+2.06f-away)/spread,0,.4f);
        var toll=wreck.Add("Toll",Shape.Torus,landed,1,1,light,Surface.Plain,default,.7f);
        toll.Thickness=.06f;toll.Segments=24;Brief(toll,.2f,.5f,.4f);toll.GrowTo=3.4f;
        Brief(wreck.Light("Clang",landed,3,light,Surface.Starburst,.95f),.19f,.28f,.3f);
        Brief(wreck.Floor("Second ring",new(landed.X,0,.16f),5,light,Surface.Wave,.8f),.2f,.5f,.15f).Lavish=true;
        wreck.Lasts(1.1f);
        foreach(int m in c.Marks){
            var each=c.Stage(hit,Places[m]);
            Brief(each.Light("Blow",new(0,0,1.1f),2.6f,light,Surface.Starburst,.95f),-.02f,.26f,.3f);
            Brief(each.Light("Second blow",new(0,0,1),2.1f,main,Surface.Starburst,.9f),.19f,.26f,.3f);
            var puff=each.Light("Grit",new(0,0,.5f),2,Rgb(.55f,.48f,.4f),Surface.Smoke,.5f);
            Brief(puff,.02f,.8f,.5f);puff.Travel=SZ*.8f;puff.Lavish=true;
            each.Lasts(.9f);
        }
        Quake(c,born+.05f,.05f,.3f);
        return hit;
    }

    // ── Hatching fire · whelp ────────────────────────────────────────────────
    // A dragon whelp gathers beside the caster, flies out over the enemy line and
    // breathes a sheet of fire across it, puffs once more, then wheels away.
    float SculptHatchling(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color hide=Rgb(.55f,.2f,.14f),belly=Rgb(.78f,.6f,.36f),horn=Rgb(.8f,.74f,.6f),web=Rgb(.82f,.38f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),over=hit-born;
        c.Beats(formed:born+.3f,act:hit-.2f,settle:hit+.3f,end:hit+1.15f);
        var dir=K8Dir(c);
        float far=Math.Max(3,c.Line.Length());
        var s=c.Stage(born,c.Source,Heading(dir));
        var home=new Vector3(.9f,1.1f,1.6f);
        float leave=Math.Min(.55f,over*.42f);
        var flight=s.Hub("Flight",home);
        flight.Path.AddRange([home,home,new(far*.45f,1.2f,3.1f),new(far-1.5f,.2f,2.7f),new(far-.9f,0,2.5f),new(far+2.4f,-1.6f,3.3f),new(far*.5f,-2.4f,3.9f),new(far*.2f,-1.6f,3.4f)]);
        flight.PathAt.AddRange([0,leave,leave+.34f,over-.12f,over+.26f,over+.55f,over+.82f,over+1]);
        // It turns to follow its own flight, and noses down at the line while it breathes.
        var last=home;var heading=SX;
        flight.Animate=(part,time)=>{
            var now=part.Node.Position;
            var move=now-last;last=now;
            if(move.LengthSquared()>.0004f)heading=heading.Lerp(move.Normalized(),.35f).Normalized();
            var look=time>over-.14f&&time<over+.3f?new Vector3(1,0,-.5f).Normalized():heading;
            var left=SZ.Cross(look);
            left=left.LengthSquared()<.01f?SY:left.Normalized();
            float grown=Mathf.Lerp(.2f,1,Math.Clamp(time/.26f,0,1))*Math.Clamp((over+1-time)/.15f,0,1);
            part.Node.Basis=new Basis(look,left,look.Cross(left)).Scaled(Vector3.One*Math.Max(.001f,grown));
        };
        Piece F(Piece p)=>On(p,flight);
        Vector3 H(float x,float y,float z)=>home+new Vector3(x,y,z);
        F(s.Ovoid("Body",H(0,0,0),SX,.7f,1.2f,hide,Surface.Plasma));
        F(s.Ovoid("Belly",H(.05f,0,-.14f),SX,.56f,1,belly,Surface.Ivory));
        F(s.Limb("Neck",H(.45f,0,.12f),H(.95f,0,.42f),.3f,hide,Surface.Plasma));
        F(s.Ovoid("Head",H(1.12f,0,.5f),new(1,0,-.15f),.42f,.6f,hide,Surface.Plasma));
        F(s.Limb("Snout",H(1.25f,0,.5f),H(1.62f,0,.42f),.24f,hide,Surface.Plasma));
        F(s.Limb("Crest",H(.7f,0,.5f),H(.25f,0,.44f),.12f,horn,Surface.Ivory,kind:Shape.Cone)).Lavish=true;
        var jaw=F(s.Hub("Jaw",H(1.2f,0,.42f)));
        jaw.Hinge=SY;jaw.Turn.AddRange([(0,0),(over-.16f,0),(over-.08f,26),(over+.3f,24),(over+.42f,0)]);
        On(s.Limb("Lower jaw",H(1.22f,0,.4f),H(1.58f,0,.3f),.16f,belly,Surface.Ivory),jaw);
        var throat=F(s.Light("Throat fire",H(1.66f,0,.36f),1.2f,light,Surface.Spark,.9f));
        throat.StartAt=over-.2f;throat.FadeIn=.1f;
        for(int side=-1;side<=1;side+=2){
            int flank=side;
            F(s.Limb($"Horn {side}",H(1,side*.14f,.68f),H(.72f,side*.22f,.98f),.12f,horn,Surface.Ivory,kind:Shape.Cone));
            F(s.Light($"Eye {side}",H(1.3f,side*.15f,.6f),.28f,light,Surface.Spark,.95f));
            // Each wing is an arm, three finger struts and two skins, on a shoulder joint that beats.
            var shoulder=H(.15f,side*.3f,.26f);
            var wing=F(s.Hub($"Wing {side}",shoulder));
            wing.Animate=(part,time)=>part.Node.Basis=new Basis(SX,flank*Mathf.DegToRad(12+30*MathF.Sin(time*MathF.Tau*4.4f)));
            var wrist=H(.32f,side*1.05f,.46f);
            On(s.Limb($"Wing arm {side}",shoulder,wrist,.1f,hide,Surface.Plasma),wing);
            Vector3[] tips=[H(.05f,side*2,.4f),H(-.5f,side*1.7f,.34f),H(-.8f,side*1.15f,.3f)];
            for(int j=0;j<tips.Length;j++)
                On(s.Limb($"Strut {side}/{j}",wrist,tips[j],.06f,hide,Surface.Plasma,kind:Shape.Cone),wing);
            var skin=On(K8Card(s,$"Wing skin {side}",H(-.1f,side*1.3f,.38f),SX,SY*side,1.05f,1.6f,web,Surface.Leaf),wing);
            skin.Blend=Blend.Alpha;
            var inner=On(K8Card(s,$"Inner skin {side}",H(-.42f,side*.92f,.33f),new(.9f,-side*.35f,0),SY*side,.95f,1.25f,web*.8f,Surface.Leaf),wing);
            inner.Blend=Blend.Alpha;
            On(K8Card(s,$"Wing light {side}",H(-.1f,side*1.3f,.4f),SX,SY*side,1.1f,1.66f,main,Surface.Leaf,.25f),wing).Lavish=true;
        }
        for(int pair=0;pair<2;pair++)for(int side=-1;side<=1;side+=2){
            var hip=H(pair==0?.28f:-.36f,side*.24f,-.26f);
            var paw=hip+new Vector3(.14f,side*.05f,-.3f);
            F(s.Limb($"Leg {pair}/{side}",hip,paw,.15f,hide,Surface.Plasma));
            F(s.Limb($"Claw {pair}/{side}",paw,paw+new Vector3(.16f,0,-.08f),.08f,horn,Surface.Ivory,kind:Shape.Cone)).Lavish=true;
        }
        var tailRoot=H(-.52f,0,.02f);
        var tail=F(s.Hub("Tail",tailRoot));
        tail.Animate=(part,time)=>part.Node.Basis=new Basis(SZ,.3f*MathF.Sin(time*9));
        Vector3[] spine=[tailRoot,H(-1.02f,0,-.06f),H(-1.48f,0,.02f),H(-1.9f,0,.14f)];
        for(int j=1;j<spine.Length;j++)
            On(s.Limb($"Tail {j}",spine[j-1],spine[j],.3f-.07f*j,hide,Surface.Plasma,kind:j==spine.Length-1?Shape.Cone:Shape.Cylinder),tail);
        On(s.Add("Tail spade",Shape.FacetedBlade,spine[3]+new Vector3(-.12f,0,.04f),.34f,.4f,horn,Surface.Runestone,new(0,-90,0)),tail);
        // Where it gathers: a brief light and a warm patch on the floor.
        Brief(s.Light("Kindling",home,3,light,Surface.Corona,.7f),0,.42f,.3f).Sparks=(light,30,1.6f,1.3f);
        Brief(s.Floor("Warm floor",new(home.X,home.Y,.06f),2.4f,main*.6f,Surface.Stud,.45f),0,.6f,.3f);
        // The sheet of fire fans from its mouth down across the line, then a second puff.
        var maw=new Vector3(far-.9f,.1f,2.3f);
        float wide=c.Spread*.75f;
        Brief(s.Light("Fire breath",maw,3.2f,light,Surface.Starburst,.9f),over-.1f,.35f,.3f);
        for(int i=0;i<5;i++){
            float lane=(i-2)/2f*wide;
            Brief(s.Streak($"Fire sheet {i}",maw,new(far+.5f,lane,.25f),1.5f,i%2==0?light:main,.95f),over-.08f+.012f*i,.42f,.3f);
            var lick=s.Light($"Flame {i}",new(far+.4f,lane,.9f),2.3f,i%2==0?main:light,Surface.Flame,.95f);
            Brief(lick,over-.02f+.02f*i,.6f,.4f);lick.Lavish=i%2==1;
        }
        Brief(s.Light("Second breath",maw+SX*.3f,2.4f,light,Surface.Starburst,.8f),over+.14f,.3f,.3f);
        for(int i=0;i<3;i++){
            float lane=(i-1)*wide*.6f;
            Brief(s.Streak($"Second puff {i}",maw+SX*.3f,new(far+.9f,lane,.25f),1.1f,main,.9f),over+.15f+.012f*i,.34f,.3f);
        }
        s.Lasts(over+1.02f);
        var burn=c.Stage(hit,c.Centre,Heading(dir),c.Spread/3.2f);
        burn.Floor("Scorch",new(0,0,.06f),6.4f,Rgb(.04f,.015f,.01f),Surface.Veil,.85f).Blend=Blend.Alpha;
        Late(burn.Floor("Burnt floor",new(0,0,.1f),6.2f,main,Surface.Fracture,.95f),0).FadeIn=.06f;
        Brief(burn.Floor("Embers",new(0,0,.11f),6.2f,light,Surface.Fracture,1),0,.7f);
        Brief(burn.Floor("Heat ring",new(0,0,.15f),8,main,Surface.Wave,.9f),0,.6f,.12f);
        Brief(burn.Floor("Second heat",new(0,0,.17f),6.4f,light,Surface.Wave,.8f),.2f,.5f,.15f).Lavish=true;
        burn.Lasts(1.1f);
        foreach(int m in c.Marks){
            var each=c.Stage(hit,Places[m]);
            Brief(each.Light("Scald",new(0,0,1.1f),2.8f,light,Surface.Starburst,1),-.02f,.28f,.3f);
            Brief(each.Light("Burning",new(0,0,.95f),2.1f,main,Surface.Flame,.95f),0,.7f,.5f);
            Brief(each.Light("Second scald",new(0,0,1),2.2f,light,Surface.Starburst,.9f),.19f,.26f,.3f);
            var again=each.Light("Burning again",new(.2f,-.2f,.9f),1.7f,light,Surface.Flame,.9f);
            Brief(again,.2f,.6f,.5f);again.Lavish=true;
            each.Lasts(.95f);
        }
        return born+leave-.05f;
    }

    // ── Sky fire · peak ──────────────────────────────────────────────────────
    // A snow-capped peak thrusts up behind the enemy line. Its snow catches
    // fire, and a burning avalanche pours down its face over the line, then a
    // second, smaller slide. The peak sinks back into the broken ground.
    float SculptPeakDrake(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rock=Rgb(.36f,.37f,.42f),crag=Rgb(.26f,.27f,.32f),snow=Rgb(.86f,.9f,.96f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),slide=hit-born,kindle=slide-.62f;
        c.Beats(formed:born+.55f,act:hit-.3f,settle:hit+.28f,end:hit+1.3f);
        var dir=K8Dir(c);
        float size=Math.Clamp(c.Spread/2.8f,1,1.22f),back=c.Spread*.62f+1.9f;
        // It stands behind the line. Where that would put it between the camera and
        // the targets, it stands beside the line on the far side instead.
        var behind=dir;
        if(dir.Z>.2f){behind=dir.Cross(Vector3.Up).Normalized();if(behind.Z>0)behind=-behind;}
        // Workshop +X runs from the peak toward the line.
        var s=c.Stage(born,c.Centre+behind*back,Heading(-behind),size);
        float far=back/size,wide=c.Spread/size*.75f;
        Ground(s,Vector3.Zero,4.8f,main,light,false,slide+1.25f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*5,Vector3.Zero,Vector3.Zero,-SZ*5.2f]);
        rise.PathAt.AddRange([.08f,.5f,slide+.62f,slide+.98f]);
        rise.Animate=(part,time)=>{if(time<.56f)part.Node.Position+=SY*(.04f*MathF.Sin(time*66));};
        Piece R(Piece p)=>On(p,rise);
        var summit=R(s.Add("Summit",Shape.Cone,new(0,0,2.2f),3.4f,4.4f,rock,Surface.Runestone));
        summit.Segments=7;
        for(int i=0;i<3;i++){
            float turn=i*2.1f+.6f;
            var spur=R(s.Limb($"Shoulder {i}",new(.95f*MathF.Cos(turn),.95f*MathF.Sin(turn),-.1f),new(.6f*MathF.Cos(turn),.6f*MathF.Sin(turn),2.3f+.3f*(i%2)),1.5f,crag,Surface.Runestone,kind:Shape.Cone));
            spur.Segments=6;
        }
        for(int k=0;k<10;k++){
            float high=.5f+.33f*k,turn=k*2.4f,out4=1.7f*(1-high/4.4f)+.08f;
            var at=new Vector3(out4*MathF.Cos(turn),out4*MathF.Sin(turn),high);
            var block=R(s.Add($"Crag {k}",Shape.BevelBlock,at,.95f-.06f*k,.5f-.025f*k,k%2==0?rock:crag,Surface.Runestone,new(k*37,18,Mathf.RadToDeg(turn))));
            block.StartAt=.1f+.02f*k;block.FadeIn=.08f;
            if(k%2==1)continue;
            var ledge=R(s.Ovoid($"Ledge {k}",at+SZ*(.27f-.012f*k),SZ,.8f-.05f*k,.2f,snow,Surface.Ivory));
            ledge.StartAt=.14f+.02f*k;ledge.FadeIn=.08f;
        }
        R(s.Add("Snow cap",Shape.Cone,new(0,0,3.78f),1.36f,1.4f,snow,Surface.Ivory)).Segments=7;
        for(int j=0;j<3;j++){
            var head=new Vector3(.4f,(j-1)*.3f,3.2f);var toe=new Vector3(1.3f,(j-1)*.75f,1.15f);
            R(s.Limb($"Snow gully {j}",head,toe,.36f,snow,Surface.Ivory,kind:Shape.Cone));
            // The snow turns to fire from the top down.
            var burn=R(s.Streak($"Fire gully {j}",head+SX*.12f,toe+SX*.14f,.62f,j==1?light:main,.9f));
            burn.StartAt=kindle+.06f*j;burn.FadeIn=.3f;
        }
        var fireCap=R(s.Add("Fire cap",Shape.Cone,new(0,0,3.8f),1.5f,1.5f,light,Surface.Plasma,default,.75f));
        fireCap.Segments=7;fireCap.StartAt=kindle;fireCap.FadeIn=.35f;fireCap.UvScroll=new(0,.5f);
        var beacon=R(s.Light("Summit glow",new(0,0,4.3f),3.6f,main,Surface.Corona,.65f));
        beacon.StartAt=kindle;beacon.FadeIn=.3f;beacon.Sparks=(light,40,2.6f,1.6f);
        for(int i=0;i<3;i++){
            var blaze=R(s.Light($"Summit flame {i}",new(.15f*(i-1),.2f*(i-1),4.5f+.2f*(i%2)),1.7f,i==1?light:main,Surface.Flame,.95f));
            blaze.StartAt=kindle+.08f*i;blaze.FadeIn=.25f;
            blaze.Sizes.AddRange([(0,.6f),(.5f,1.2f),(.62f,1.7f),(1,1.1f)]);blaze.Lavish=i==2;
        }
        // The avalanche: burning lumps tumble down the face and out over the line, twice.
        for(int wave=0;wave<2;wave++){
            int count=wave==0?9:5;
            float start=slide-.3f+.25f*wave,land=slide+.2f*wave,run=land-start;
            for(int i=0;i<count;i++){
                float lane=(i-(count-1)/2f)/((count-1)/2f)*wide;
                var top=new Vector3(.55f,lane*.18f,3.3f-.3f*wave);
                var foot=new Vector3(1.75f,lane*.45f,.35f);
                var rest=new Vector3(far+.3f*(i%3)-.2f,lane,.3f);
                var lump=s.Hub($"Slide {wave}/{i}",top);
                lump.StartAt=start+.012f*i;lump.Duration=run+.22f;lump.EndAtDuration=true;lump.SwingDegrees=420+60*(i%3);
                lump.Path.AddRange([top,foot,rest,rest+new Vector3(1.1f,lane*.15f,0)]);
                lump.PathAt.AddRange([0,run*.42f,run,run+.22f]);
                float girth=(wave==0?.62f:.46f)+.08f*(i%3);
                var cinder=On(s.Ovoid($"Cinder {wave}/{i}",top,new(1,.3f,.2f),girth,girth*1.2f,crag,Surface.Runestone),lump);
                cinder.EndAtDuration=true;cinder.Duration=lump.Duration;cinder.FadeOut=0;
                var shell=On(s.Ovoid($"Cinder fire {wave}/{i}",top,new(1,.3f,.2f),girth*1.14f,girth*1.34f,main,Surface.Plasma,.6f),lump);
                shell.EndAtDuration=true;shell.Duration=lump.Duration;shell.FadeOut=.05f;
                var flare=s.Light($"Slide fire {wave}/{i}",top,girth*2.6f,i%2==0?light:main,Surface.Flame,.9f);
                flare.Path.AddRange(lump.Path);flare.PathAt.AddRange(lump.PathAt);
                flare.StartAt=lump.StartAt;flare.Duration=lump.Duration;flare.EndAtDuration=true;flare.FadeOut=.08f;flare.Lavish=i%2==1;
            }
            Brief(s.Streak($"Fire slide {wave}",new(1.2f,0,1.7f),new(far+1.2f,0,.4f),wave==0?3.2f:2.2f,wave==0?main:light,.85f),start+.1f,.62f,.3f);
        }
        s.Lasts(slide+1.28f);
        var crater=c.Stage(hit,c.Centre,Heading(dir),c.Spread/3.2f);
        Fissures(crater,main,light);
        var flood=crater.Floor("Molten flood",new(0,0,.12f),7.4f,light,Surface.Fracture,1);
        Brief(flood,.03f,1.05f);flood.FadeOut=.5f;
        Brief(crater.Floor("Heat sheet",new(0,0,.09f),7,main*.6f,Surface.Stud,.4f),.03f,.9f,.3f);
        crater.Lasts(1.25f);
        foreach(int m in c.Marks){
            var each=c.Stage(hit,Places[m]);
            Brief(each.Light("Buried",new(0,0,1.1f),3,light,Surface.Starburst,1),-.02f,.3f,.3f);
            Brief(each.Light("Burning",new(0,0,.95f),2.2f,main,Surface.Flame,.95f),0,.75f,.5f);
            Brief(each.Light("Second slide",new(0,0,1),2.3f,light,Surface.Starburst,.9f),.19f,.26f,.3f);
            Brief(each.Floor("Second ring",new(0,0,.14f),3.4f,main,Surface.Wave,.85f),.2f,.45f,.15f).Lavish=true;
            each.Lasts(.95f);
        }
        Quake(c,born+.08f,.08f,.45f);
        Quake(c,born+kindle,.04f,.3f);
        return hit-.32f;
    }

    // ── Brood bulwark · scales ───────────────────────────────────────────────
    // As the warden closes, a row of great dragon scales hangs over the enemy
    // line, slams down point-first like a wall on the blow, then fans open
    // toward the enemy for the second hit.
    float SculptScaleWarden(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color plate=Rgb(.2f,.3f,.34f),ridge=Rgb(.36f,.48f,.5f),horn=Rgb(.64f,.62f,.52f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.75f),slam=hit-born;
        c.Beats(formed:born+.34f,act:hit-.12f,settle:hit+.3f,end:hit+1.2f);
        // The row follows the widest spread of the line and stands just behind it,
        // on the side away from the camera, so the wall hides no target.
        var along=c.Marks.SelectMany(a=>c.Marks.Select(b=>Places[b]-Places[a])).MaxBy(d=>d.LengthSquared());
        along.Y=0;
        if(along.LengthSquared()<.5f)along=K8Dir(c).Cross(Vector3.Up);
        along=along.Normalized();
        var leftWorld=new Vector3(along.Z,0,-along.X);
        float near=leftWorld.Z<-.05f?1:leftWorld.Z>.05f?-1:leftWorld.Dot(c.Source-c.Centre)>0?-1:1;
        var s=c.Stage(born,c.Centre,Heading(along));
        var floor=c.Stage(hit-.14f,c.Centre+leftWorld*near,Heading(along));
        const int count=7;
        const float tall=2.6f;
        float half=c.Spread*.85f,pitch=2*half/(count-1),broad=Math.Clamp(pitch*1.5f,1.1f,1.9f);
        Ground(floor,Vector3.Zero,half*2.1f,main,light,false,1.3f);
        floor.Lasts(1.32f);
        for(int i=0;i<count;i++){
            float x=-half+pitch*i,late=.03f*MathF.Abs(i-3),drop=slam-.07f+.012f*MathF.Abs(i-3);
            var bed=new Vector3(x,near,-.22f);
            var hang=bed+SZ*2.85f;
            var hub=s.Hub($"Scale {i}",bed);
            hub.Path.AddRange([hang+SZ*.5f,hang,hang,bed,bed,bed-SZ*3.2f]);
            hub.PathAt.AddRange([late,late+.2f,drop-.1f,drop,slam+.78f,slam+1.02f]);
            hub.Sizes.AddRange([(0,.3f),(late,.3f),(late+.2f,1)]);
            // After the slam each plate leans over the line and away from the middle of the row.
            var lean=new Vector3(18*near,11f*(i-3),0);
            float fan=lean.Length();
            hub.Hinge=lean;
            hub.Turn.AddRange([(0,0),(slam+.14f,0),(slam+.2f,fan*1.12f),(slam+.3f,fan),(slam+.78f,fan)]);
            On(s.Add($"Plate {i}",Shape.FacetedBlade,bed+SZ*(tall*.5f),broad,tall,plate,Surface.Runestone,new(180,0,0)),hub);
            for(int faceSide=-1;faceSide<=1;faceSide+=2)
                On(s.Limb($"Ridge {i}/{faceSide}",bed+new Vector3(0,faceSide*.2f,.5f),bed+new Vector3(0,faceSide*.25f,tall),.12f,ridge,Surface.Runestone),hub);
            On(s.Ovoid($"Top edge {i}",bed+SZ*tall,SX,.34f,broad*1.02f,horn,Surface.Ivory),hub);
            for(int barbSide=-1;barbSide<=1;barbSide+=2)
                On(s.Limb($"Barb {i}/{barbSide}",bed+new Vector3(barbSide*broad*.45f,0,tall-.1f),bed+new Vector3(barbSide*broad*.62f,0,tall+.35f),.2f,horn,Surface.Ivory,kind:Shape.Cone),hub).Lavish=barbSide>0;
            foreach(var piece in s.Pieces.Where(rider=>rider.Parent==hub)){piece.StartAt=late;piece.FadeIn=.12f;}
            var sheen=On(s.Add($"Scale light {i}",Shape.FacetedBlade,bed+SZ*(tall*.5f),broad*1.06f,tall*1.03f,main,Surface.Plasma,new(180,0,0),.3f),hub);
            sheen.StartAt=drop-.1f;sheen.FadeIn=.08f;sheen.Lavish=i%2==1;
            var glint=On(s.Light($"Point {i}",bed+SZ*.2f,.9f,light,Surface.Spark,.9f),hub);
            glint.StartAt=late+.1f;glint.Lavish=i%2==0;
        }
        // The slam along the row.
        Brief(s.Streak("Slam line",new(-half-.6f,near,.15f),new(half+.6f,near,.15f),1.2f,light,.9f),slam-.02f,.35f,.3f);
        Brief(s.Floor("Slam ring",new(0,near*.5f,.14f),half*3.2f,main,Surface.Wave,.95f),slam,.55f,.15f);
        for(int i=0;i<3;i++)
            Brief(s.Light($"Slam {i}",new((i-1)*half*.7f,near,.5f),3,light,Surface.Starburst,1),slam-.02f+.01f*i,.3f,.3f);
        for(int i=0;i<8;i++){
            float x=-half+2*half*i/7f;
            var chip=s.Add($"Chip {i}",Shape.BevelBlock,default,.24f+.05f*(i%3),.16f,Rgb(.24f,.22f,.2f),Surface.Runestone,new(i*45,20,i*70));
            Arc(chip,new(x,near,.2f),new(x+.3f*(i%3-1),near+near*(1+.2f*(i%3)),.1f),.8f+.2f*(i%3),8);
            Brief(chip,slam+.01f*(i%4),.5f);chip.FadeOut=.08f;chip.SwingDegrees=280;chip.Lavish=i>3;
            var dust=s.Light($"Dust {i}",new(x,near,.4f),2.2f,Rgb(.52f,.47f,.42f),Surface.Smoke,.45f);
            Brief(dust,slam+.03f*(i%4),.9f,.5f);dust.Travel=SZ*.9f;dust.Lavish=i%2==1;
        }
        // The fan: a gust off the opening plates sweeps over the line.
        for(int i=0;i<5;i++){
            float x=(i-2)*half*.42f;
            Brief(s.Streak($"Fan gust {i}",new(x,near*.8f,1.4f),new(x*1.25f,-near*1.9f,.9f),1.3f,i%2==0?main:light,.85f),slam+.18f+.01f*i,.34f,.4f).Lavish=i%2==1;
        }
        Brief(s.Floor("Fan ring",new(0,0,.16f),half*3.4f,light,Surface.Wave,.8f),slam+.2f,.5f,.15f);
        s.Lasts(slam+1.06f);
        foreach(int m in c.Marks){
            var each=c.Stage(hit,Places[m]);
            Brief(each.Light("Blow",new(0,0,1.1f),2.5f,light,Surface.Starburst,.95f),-.02f,.26f,.3f);
            Brief(each.Floor("Jolt",new(0,0,.13f),3,main,Surface.Wave,.85f),0,.42f,.15f).Lavish=true;
            Brief(each.Light("Swept",new(0,0,1),2.2f,main,Surface.Starburst,.9f),.19f,.26f,.3f);
            for(int edge=-1;edge<=1;edge+=2)
                Brief(each.Streak($"Edge {edge}",new(-.9f,edge*.3f,1.5f),new(.9f,edge*.3f,.7f),.5f,light,.9f),.2f,.26f,.5f).Lavish=edge>0;
            each.Lasts(.9f);
        }
        return hit;
    }

    // ── Cinder wheel · pinwheel ──────────────────────────────────────────────
    // A great spoked firework wheel on a tall post rises beside the caster, spins
    // up shedding sparks and flings an arc of fire off its rim at every foe, twice.
    float SculptFlameChanneler(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color wood=Rgb(.36f,.25f,.16f),iron=Rgb(.16f,.15f,.16f),paper=Rgb(.72f,.14f,.1f),gilt=Rgb(.9f,.72f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),fling=hit-born;
        c.Beats(formed:born+.46f,act:hit-.32f,settle:hit+.26f,end:hit+1.25f);
        var dir=K8Dir(c);
        var flank=dir.Cross(Vector3.Up).Normalized();
        if(flank.Z>0)flank=-flank;
        var spot=K8Spot(c.Source,dir*1.2f+flank*1.8f,flank*2.1f,dir*1.2f-flank*1.8f,-flank*2.1f);
        const float size=1.2f,axle=2.6f,rim=1.3f,spin=.46f;
        var s=c.Stage(born,spot,Heading(dir),size);
        Ground(s,Vector3.Zero,2.2f,main,light,false,fling+1.2f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*4.4f,Vector3.Zero,Vector3.Zero,-SZ*4.6f]);
        rise.PathAt.AddRange([.05f,.4f,fling+.62f,fling+.96f]);
        Piece R(Piece p)=>On(p,rise);
        R(s.Limb("Post",new(0,0,-.3f),new(0,0,axle+.15f),.24f,wood,Surface.Bark));
        for(int j=0;j<3;j++){
            float turn=j*MathF.Tau/3+.5f;
            R(s.Limb($"Strut {j}",new(.8f*MathF.Cos(turn),.8f*MathF.Sin(turn),0),new(0,0,.9f),.12f,wood,Surface.Bark));
        }
        for(int j=0;j<2;j++)
            R(s.Add($"Hoop {j}",Shape.Torus,new(0,0,.7f+1.3f*j),.3f,.3f,iron,Surface.Runestone)).Thickness=.25f;
        R(s.Limb("Axle",new(0,-.2f,axle),new(0,.5f,axle),.12f,iron,Surface.Runestone));
        // The wheel stands in the plane of the lane, so the top of its rim throws forward.
        var boss=new Vector3(0,.24f,axle);
        var wheel=R(s.Hub("Wheel",boss));
        wheel.Animate=(part,time)=>{
            float run=Math.Max(0,time-spin),ramp=Math.Max(.05f,fling-spin);
            // It speeds up to the hit, then coasts.
            float turns=run<ramp?1.9f*run*run/ramp:1.9f*ramp+3.8f*(run-ramp)*Math.Max(.25f,1-.45f*(run-ramp));
            part.Node.Basis=new Basis(SY,turns*MathF.Tau);
        };
        Piece Wh(Piece p)=>On(p,wheel);
        Wh(s.Limb("Nave",new(0,.08f,axle),new(0,.4f,axle),.46f,wood,Surface.Bark));
        Wh(s.Ovoid("Nave cap",new(0,.42f,axle),SY,.3f,.16f,iron,Surface.Runestone));
        var tyre=Wh(s.Add("Rim",Shape.Torus,boss,rim*2,rim*2,wood,Surface.Bark,new(90,0,0)));
        tyre.Thickness=.06f;tyre.Segments=32;
        var felloe=Wh(s.Add("Inner ring",Shape.Torus,boss,rim*1.2f,rim*1.2f,gilt,Surface.Runestone,new(90,0,0)));
        felloe.Thickness=.04f;felloe.Segments=24;felloe.Lavish=true;
        for(int k=0;k<8;k++){
            float turn=k*MathF.Tau/8;
            var tip=boss+new Vector3(rim*MathF.Cos(turn),0,rim*MathF.Sin(turn));
            // Exhaust trails behind each tube as the wheel turns.
            var trail=new Vector3(-MathF.Sin(turn),0,MathF.Cos(turn));
            var spoke=Wh(s.Limb($"Spoke {k}",boss,tip,.09f,wood,Surface.Bark));
            spoke.StartAt=.3f+.015f*k;spoke.FadeIn=.1f;
            var tube=Wh(s.Limb($"Fuse tube {k}",tip-trail*.28f,tip+trail*.28f,.17f,paper,Surface.Runestone));
            tube.StartAt=.36f+.015f*k;tube.FadeIn=.1f;
            var cap=Wh(s.Ovoid($"Tube cap {k}",tip-trail*.3f,trail,.19f,.12f,gilt,Surface.Runestone));
            cap.StartAt=.36f+.015f*k;cap.Lavish=true;
            var nozzle=tip+trail*.3f;
            var jet=Wh(s.Streak($"Jet {k}",nozzle+trail*1.1f,nozzle,.42f,k%2==0?light:main,.95f));
            jet.StartAt=spin+.04f*k;jet.FadeIn=.2f;
            var spark=Wh(s.Light($"Nozzle {k}",nozzle,.5f,light,Surface.Spark,.95f));
            spark.StartAt=spin+.04f*k;spark.Lavish=k%2==1;
        }
        var shed=R(s.Light("Sparks",boss,2.6f,light,Surface.Corona,.5f));
        shed.StartAt=spin;shed.FadeIn=.3f;shed.Sparks=(light,60,3.2f,1.6f);
        var ring=R(s.Add("Fire ring",Shape.Torus,boss,rim*2.25f,rim*2.25f,main,Surface.Plain,new(90,0,0),.55f));
        ring.Thickness=.08f;ring.Segments=32;ring.StartAt=Math.Max(spin,fling-.5f);ring.FadeIn=.4f;
        s.Lasts(fling+1.22f);

        // One arc of fire for each foe, off the top of the rim, and a second close behind it.
        var arcs=c.Stage(born,Vector3.Zero);
        var crest=W(spot)+SZ*((axle+rim)*size);
        int n=0;
        foreach(int m in c.Marks){
            var floorAt=W(Places[m]);
            var mark=floorAt+SZ*.7f;
            for(int volley=0;volley<2;volley++){
                float launch=fling-.32f+.2f*volley+.02f*(n%3),land=fling+.2f*volley,flight=land-launch,girth=volley==0?.62f:.46f;
                var ball=arcs.Add($"Fire {m}/{volley}",Shape.Sphere,crest,girth,girth,volley==0?light:main,Surface.Plasma,default,.95f);
                Arc(ball,crest,mark,1.5f+.4f*(n%3)-.5f*volley,12);
                for(int k=0;k<=12;k++)ball.PathAt.Add(flight*k/12f);
                ball.StartAt=launch;ball.Duration=flight;ball.EndAtDuration=true;ball.FadeOut=0;
                foreach(var (label,width,art,lag) in new[]{("Fire glow",1.9f,Surface.Spark,0f),("Fire tail",1.5f,Surface.Flame,.04f),("Fire wake",1.1f,Surface.Flame,.08f)}){
                    var tail=arcs.Light($"{label} {m}/{volley}",crest,width*(volley==0?1:.75f),lag>0?main:light,art,.9f);
                    tail.Path.AddRange(ball.Path);tail.PathAt.AddRange(ball.PathAt);
                    tail.StartAt=launch+lag;tail.Duration=flight;tail.EndAtDuration=true;tail.FadeOut=.05f;tail.Lavish=lag>.05f;
                }
                Brief(arcs.Light($"Burst {m}/{volley}",mark,volley==0?3.2f:2.4f,light,Surface.Starburst,1),land-.02f,.3f,.3f);
                Brief(arcs.Floor($"Burn {m}/{volley}",floorAt+SZ*(.1f+.01f*volley),volley==0?3.2f:2.4f,main,Surface.Fracture,.95f),land,.9f-.2f*volley);
                var lick=arcs.Light($"Lick {m}/{volley}",floorAt+SZ*.9f,1.9f,volley==0?main:light,Surface.Flame,.95f);
                Brief(lick,land,.55f,.5f);lick.Lavish=volley==1;
                Brief(arcs.Floor($"Burn ring {m}/{volley}",floorAt+SZ*.14f,3.6f-.8f*volley,volley==0?main:light,Surface.Wave,.85f),land,.45f,.15f).Lavish=true;
            }
            n++;
        }
        arcs.Lasts(fling+1.2f);
        Quake(c,born+.05f,.04f,.3f);
        return hit-.35f;
    }

    // ── Updraft · windmill ───────────────────────────────────────────────────
    // A post windmill rises behind the caster. Its four lattice sails spin up,
    // and a gale lifts dust and leaves along the enemy line and tugs at each foe.
    float SculptTempest(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color timber=Rgb(.46f,.34f,.22f),dark=Rgb(.27f,.19f,.12f),canvas=Rgb(.86f,.82f,.7f),shingle=Rgb(.3f,.24f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),gale=hit-born;
        c.Beats(formed:born+.5f,act:hit-.22f,settle:hit+.15f,end:hit+1.25f);
        var dir=K8Dir(c);
        var flank=dir.Cross(Vector3.Up).Normalized();
        if(flank.Z>0)flank=-flank;
        var spot=K9Open(c.Source+new Vector3(0,0,-2.6f)+dir*.3f,1.2f,new Vector3(0,0,-1));
        const float size=1.08f,turn=.5f;
        var s=c.Stage(born,spot,Heading(dir),size);
        Ground(s,Vector3.Zero,3,main,light,false,gale+1.2f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*4.6f,Vector3.Zero,Vector3.Zero,-SZ*4.8f]);
        rise.PathAt.AddRange([.05f,.45f,gale+.6f,gale+.95f]);
        Piece R(Piece p)=>On(p,rise);
        // The trestle: a king post, four quarter bars and crossed sills.
        R(s.Limb("King post",new(0,0,-.2f),new(0,0,1.15f),.34f,timber,Surface.Bark));
        for(int q=0;q<4;q++){
            float sx=q%2==0?1:-1,sy=q<2?1:-1;
            R(s.Limb($"Quarter bar {q}",new(sx*.9f,sy*.9f,.05f),new(0,0,.98f),.16f,dark,Surface.Bark));
        }
        R(K8Beam(s,"Sill 0",new Vector3(-1,-1,.08f),new Vector3(1,1,.08f),.18f,dark));
        R(K8Beam(s,"Sill 1",new Vector3(-1,1,.08f),new Vector3(1,-1,.08f),.18f,dark));
        // The body is a tall weatherboarded box with a door, a window and a shingled cap.
        R(s.Add("Body",Shape.BevelBlock,new(0,0,2.1f),2,1.3f,timber,Surface.Plank,new(0,-90,0)));
        for(int j=0;j<3;j++)for(int q=0;q<4;q++){
            float a=MathF.PI/4+q*MathF.PI/2,b=a+MathF.PI/2,z=1.35f+.62f*j;
            R(K8Beam(s,$"Board {j}/{q}",new Vector3(.93f*MathF.Cos(a),.93f*MathF.Sin(a),z),new Vector3(.93f*MathF.Cos(b),.93f*MathF.Sin(b),z),.07f,dark)).Lavish=j==1;
        }
        R(s.Add("Door",Shape.Rect,new(.69f,0,1.5f),.45f,.75f,dark,Surface.Plain,new(0,0,90)));
        R(s.Add("Window",Shape.Rect,new(.695f,0,2.52f),.3f,.3f,light,Surface.Stud,new(0,0,90),.8f));
        var cap=R(s.Add("Cap",Shape.Cone,new(0,0,3.52f),1.9f,.84f,shingle,Surface.Masonry));
        cap.Segments=6;
        R(s.Limb("Finial",new(0,0,3.9f),new(0,0,4.2f),.08f,dark,Surface.Runestone,kind:Shape.Cone)).Lavish=true;
        R(s.Limb("Tail pole",new(-.66f,0,1.6f),new(-1.7f,0,.3f),.1f,dark,Surface.Bark));
        for(int rail=0;rail<2;rail++)
            R(s.Limb($"Ladder stile {rail}",new(-.7f,rail==0?-.5f:-.2f,1.15f),new(-1.3f,rail==0?-.5f:-.2f,0),.05f,dark,Surface.Bark)).Lavish=true;
        R(s.Limb("Windshaft",new(.6f,0,2.95f),new(1.04f,0,2.95f),.2f,dark,Surface.Bark));
        // Four lattice sails on a hub that turns about the windshaft.
        var nose=new Vector3(1.04f,0,2.95f);
        var sails=R(s.Hub("Sails",nose));
        sails.Animate=(part,time)=>{
            float run=Math.Max(0,time-turn),ramp=Math.Max(.05f,gale-turn);
            float turns=run<ramp?1.1f*run*run/ramp:1.1f*ramp+2.2f*(run-ramp);
            part.Node.Basis=new Basis(SX,turns*MathF.Tau);
        };
        On(s.Ovoid("Poll end",nose,SX,.34f,.3f,dark,Surface.Runestone),sails);
        for(int k=0;k<4;k++){
            float lean=MathF.PI/4+k*MathF.PI/2;
            var d=new Vector3(0,MathF.Cos(lean),MathF.Sin(lean));
            var e=new Vector3(0,-MathF.Sin(lean),MathF.Cos(lean));
            var stock=On(s.Limb($"Stock {k}",nose,nose+d*1.62f,.1f,dark,Surface.Bark),sails);
            stock.StartAt=.4f+.03f*k;stock.FadeIn=.1f;
            var hem=On(s.Limb($"Hem {k}",nose+d*.36f+e*.34f,nose+d*1.6f+e*.34f,.05f,timber,Surface.Bark),sails);
            hem.StartAt=.44f+.03f*k;hem.FadeIn=.1f;
            for(int j=0;j<5;j++){
                var bar=On(s.Limb($"Sail bar {k}/{j}",nose+d*(.4f+.28f*j),nose+d*(.4f+.28f*j)+e*.34f,.045f,timber,Surface.Bark),sails);
                bar.StartAt=.46f+.03f*k+.01f*j;bar.FadeIn=.1f;bar.Lavish=j%2==1;
            }
            var cloth=On(K8Card(s,$"Sailcloth {k}",nose+d*.98f+e*.17f+SX*.02f,e,d,.36f,1.26f,canvas,Surface.Plain),sails);
            cloth.Alpha=.82f;cloth.StartAt=.48f+.03f*k;cloth.FadeIn=.12f;
            var tipLight=On(s.Light($"Sail tip {k}",nose+d*1.62f,.5f,light,Surface.Spark,.8f),sails);
            tipLight.StartAt=turn+.2f;tipLight.Lavish=true;
        }
        var draught=R(s.Light("Draught",nose,3.6f,main,Surface.Corona,.5f));
        draught.StartAt=turn+.2f;draught.FadeIn=.4f;
        Brief(s.Streak("Gale",nose+SX*.3f,nose+new Vector3(6,0,-1.6f),2.4f,Colors.White.Lerp(light,.5f),.6f),gale-.2f,.5f,.4f);
        s.Lasts(gale+1.22f);

        // The gale along the enemy line: streaks of wind, a swept floor, leaves and dust.
        var gust=c.Stage(hit-.16f,c.Centre,Heading(dir),c.Spread/2.6f);
        gust.Floor("Swept floor",new(0,0,.05f),6.6f,Rgb(.05f,.05f,.04f),Surface.Veil,.5f).Blend=Blend.Alpha;
        Brief(gust.Floor("Gale ring",new(0,0,.12f),7.4f,main,Surface.Wave,.85f),.14f,.55f,.15f);
        for(int i=0;i<7;i++){
            float lane=(i-3)*.55f,lift=.5f+.32f*(i%3);
            Brief(gust.Streak($"Wind {i}",new(-3.6f,lane,lift),new(3.4f,lane*1.15f,lift+.5f),.7f+.2f*(i%2),i%2==0?Colors.White.Lerp(light,.5f):main,.7f),.02f*i,.55f,.4f).Lavish=i>4;
        }
        for(int i=0;i<12;i++){
            float lane=((i*5)%7-3)*.5f;
            var leaf=gust.Add($"Leaf {i}",Shape.Rect,default,.3f,.44f,i%3==0?Rgb(.6f,.45f,.16f):Rgb(.36f,.6f,.24f),Surface.Leaf,new(i*40,30,i*70));
            Arc(leaf,new(-3+.3f*(i%4),lane,.3f),new(3.2f,lane*1.3f,1.4f+.25f*(i%4)),1.1f+.2f*(i%3),10);
            Brief(leaf,.02f*i,.7f+.05f*(i%4));leaf.SwingDegrees=540;leaf.Lavish=i>6;
        }
        for(int i=0;i<6;i++){
            float lane=(i-2.5f)*.6f;
            var dust=gust.Light($"Dust {i}",new(-2.2f+.4f*(i%3),lane,.45f),2.4f,Rgb(.6f,.56f,.48f),Surface.Smoke,.45f);
            Brief(dust,.04f*i,.9f,.5f);dust.Travel=new Vector3(3.6f,0,.9f);dust.Lavish=i%2==1;
        }
        gust.Lasts(1.15f);
        foreach(int m in c.Marks){
            var each=c.Stage(hit-.04f,Places[m]);
            Brief(each.Floor("Lift ring",new(0,0,.12f),3,main,Surface.Wave,.85f),.04f,.45f,.2f);
            Brief(each.Light("Buffet",new(0,0,1.1f),2.3f,light,Surface.Starburst,.8f),.02f,.26f,.3f);
            for(int i=0;i<3;i++){
                float around=i*MathF.Tau/3+.4f;
                Brief(each.Streak($"Updraft {i}",new(.5f*MathF.Cos(around),.5f*MathF.Sin(around),.1f),new(.7f*MathF.Cos(around),.7f*MathF.Sin(around),2.6f),.5f,i==1?light:main,.8f),.03f*i,.42f,.5f);
            }
            for(int i=0;i<4;i++){
                float phase=i*MathF.Tau/4;
                var whirl=each.Add($"Whirl leaf {i}",Shape.Rect,new(.75f,0,.4f),.26f,.38f,Rgb(.4f,.62f,.26f),Surface.Leaf,new(i*50,20,i*80));
                whirl.Animate=(part,time)=>{
                    float swirl=phase+time*9;
                    part.Node.Position=new Vector3(.75f*MathF.Cos(swirl),.75f*MathF.Sin(swirl),.4f+time*2.6f);
                };
                Brief(whirl,.03f*i,.7f);whirl.Lavish=i>1;
            }
            each.Lasts(.85f);
        }
        Quake(c,born+.05f,.05f,.35f);
        return hit-.25f;
    }

    // ── Bedrock · columns ────────────────────────────────────────────────────
    // As the warden closes, the tops of basalt columns show through cracked
    // ground under the enemy line. On the blow they punch up in a spreading
    // cluster of stepped heights, then a taller outer ring follows.
    float SculptEarthWarden(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color basalt=Rgb(.17f,.18f,.21f),face=Rgb(.27f,.28f,.32f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.7f),punch=hit-born;
        c.Beats(formed:born+.3f,act:hit-.1f,settle:hit+.3f,end:hit+1.25f);
        var dir=K8Dir(c);
        var s=c.Stage(born,c.Centre,Heading(dir),Math.Max(1,c.Spread/2.8f));
        Ground(s,Vector3.Zero,3.2f,main,light,false,punch+1.22f);
        for(int i=0;i<20;i++){
            bool outer=i>=9;
            float turn=i*2.399963f;
            float reach=outer?2.15f+.22f*((i*3)%4):i==0?0:.62f+.3f*((i*5)%3);
            float tall=outer?1.3f+.3f*((i*7)%4):.45f+.25f*((i*3)%4);
            float thick=outer?.74f:.62f,up=(outer?punch+.2f:punch)-.07f+.012f*(i%5),gone=punch+.78f+.012f*(i%5);
            var bed=new Vector3(reach*MathF.Cos(turn),reach*MathF.Sin(turn),0);
            // Each column shows its top first, then comes up to its full height.
            var peek=bed-SZ*(tall-.06f);
            var hub=s.Hub($"Column {i}",bed);
            hub.Path.AddRange([bed-SZ*(tall+.35f),peek,peek,bed,bed,bed-SZ*(tall+.4f)]);
            hub.PathAt.AddRange([.04f+.01f*i,.26f+.01f*i,up,up+.08f,gone,gone+.24f]);
            var shaft=On(s.Limb($"Shaft {i}",bed-SZ*.25f,bed+SZ*tall,thick,basalt,Surface.Runestone),hub);
            shaft.Segments=6;
            var top=On(s.Add($"Column top {i}",Shape.Cylinder,bed+SZ*(tall+.02f),thick*1.02f,.07f,face,Surface.Runestone),hub);
            top.Segments=6;
            var seam=On(s.Limb($"Heat {i}",bed+SZ*.02f,bed+SZ*(tall*.5f),thick*1.08f,main,Surface.Plasma,.4f),hub);
            seam.Segments=6;Brief(seam,up,.6f);seam.Lavish=i%2==1;
        }
        Brief(s.Floor("Shock",new(0,0,.15f),5.2f,main,Surface.Wave,.95f),punch,.55f,.12f);
        Brief(s.Light("Upthrust",new(0,0,1),4.6f,light,Surface.Starburst,1),punch-.02f,.32f,.3f);
        Brief(s.Floor("Second shock",new(0,0,.17f),7.6f,light,Surface.Wave,.85f),punch+.2f,.6f,.12f);
        Brief(s.Light("Second thrust",new(0,0,1.4f),5.4f,main,Surface.Starburst,.9f),punch+.18f,.3f,.3f);
        for(int i=0;i<10;i++){
            float turn=i*2.399963f+.5f,toss=1.6f+.5f*(i%3);
            bool second=i>5;
            var chip=s.Add($"Shard {i}",Shape.Cylinder,default,.22f+.05f*(i%3),.3f,i%2==0?basalt:face,Surface.Runestone,new(i*40,35,i*65));
            chip.Segments=6;
            Arc(chip,new(.5f*MathF.Cos(turn),.5f*MathF.Sin(turn),.6f),new(toss*MathF.Cos(turn),toss*MathF.Sin(turn),.1f),1+.3f*(i%3),8);
            Brief(chip,punch+(second?.2f:0)+.015f*(i%4),.5f+.05f*(i%3));chip.FadeOut=.08f;chip.SwingDegrees=320;chip.Lavish=i%2==1;
        }
        for(int i=0;i<6;i++){
            float turn=i*MathF.Tau/6+.3f;
            var dust=s.Light($"Dust {i}",new(1.7f*MathF.Cos(turn),1.7f*MathF.Sin(turn),.5f),2.4f,Rgb(.48f,.46f,.44f),Surface.Smoke,.5f);
            Brief(dust,punch+.04f*i,1,.5f);dust.Travel=SZ*1.1f;dust.Lavish=i%2==1;
        }
        s.Lasts(punch+1.2f);
        foreach(int m in c.Marks){
            var each=c.Stage(hit,Places[m]);
            Brief(each.Light("Blow",new(0,0,1.1f),2.6f,light,Surface.Starburst,.95f),-.02f,.26f,.3f);
            for(int edge=-1;edge<=1;edge+=2)
                Brief(each.Streak($"Jolt {edge}",new(edge*.3f,0,.1f),new(edge*.45f,0,2.3f),.6f,edge<0?main:light,.85f),0,.32f,.5f).Lavish=edge>0;
            Brief(each.Light("Second blow",new(0,0,1.3f),2.3f,main,Surface.Starburst,.9f),.19f,.26f,.3f);
            Brief(each.Floor("Second jolt",new(0,0,.14f),3.2f,light,Surface.Wave,.8f),.2f,.45f,.15f).Lavish=true;
            each.Lasts(.9f);
        }
        Quake(c,born+.04f,.06f,.5f);
        return hit;
    }

    // ── Green shoots · seedlings ─────────────────────────────────────────────
    // Beside each ally a seedling breaks the soil: a pale stem uncurls, two round
    // seed leaves fold open, then a second pair and a bud. Dew gathers and a
    // green light passes to the ally.
    float SculptSapling(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stem=Rgb(.74f,.88f,.56f),leaf=Rgb(.36f,.68f,.26f),vein=Rgb(.2f,.44f,.16f),soil=Rgb(.26f,.18f,.12f),husk=Rgb(.5f,.36f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),bloom=hit-born;
        c.Beats(formed:born+.86f,act:hit-.25f,settle:hit+.1f,end:hit+1.2f);
        int n=0;
        foreach(int m in c.Marks){
            float late=.04f*(n%4),girth=Math.Clamp(bodies.GetValueOrDefault(m,2)/2f,.85f,1.35f);
            // It stands a step toward the camera from its ally, never under it.
            var s=c.Stage(born,Places[m]+new Vector3(.6f,0,.85f),0,girth);
            Ground(s,Vector3.Zero,1.35f,main,light,false,bloom+1.15f);
            for(int i=0;i<5;i++){
                float around=i*MathF.Tau/5+.4f;
                var out5=new Vector3(MathF.Cos(around),MathF.Sin(around),0);
                var clod=s.Ovoid($"Clod {i}",out5*.24f+SZ*.07f,SZ,.22f+.04f*(i%2),.14f,soil,Surface.Plasma);
                clod.StartAt=late+.1f+.01f*i;clod.FadeIn=.06f;clod.Travel=out5*.2f;clod.Duration=.3f;clod.Lavish=i%2==1;
            }
            // The seed coat splits and its halves fall aside.
            for(int half=-1;half<=1;half+=2){
                var coat=s.Hub($"Seed coat {half}",new(0,0,.08f));
                coat.StartAt=late+.12f;
                coat.Hinge=SY;coat.Turn.AddRange([(0,0),(.06f,0),(.3f,half*74)]);
                On(s.Ovoid($"Husk {half}",new(half*.09f,0,.24f),SZ,.2f,.32f,husk,Surface.Ivory),coat).Lavish=true;
            }
            var root=s.Hub("Sprout",default);
            root.Path.AddRange([-SZ*.6f,Vector3.Zero,Vector3.Zero,-SZ*.3f]);
            root.PathAt.AddRange([late+.12f,late+.4f,bloom+.62f,bloom+.9f]);
            root.Sizes.AddRange([(0,1),(bloom+.62f,1),(bloom+.9f,.2f)]);
            // Four links, each on its own joint: curled into a hook at first, then straight.
            const float link=.3f;
            var joint=root;
            for(int j=0;j<4;j++){
                var at=new Vector3(0,0,link*j);
                var bend=On(s.Hub($"Bend {j}",at),joint);
                bend.Hinge=SY;
                bend.Turn.AddRange([(0,j==0?10:52),(late+.3f,j==0?10:52),(late+.7f+.04f*j,j==3?6:0)]);
                On(s.Limb($"Stem {j}",at,at+SZ*link,.11f-.014f*j,stem,Surface.Ivory),bend);
                On(s.Ovoid($"Node {j}",at+SZ*link,SZ,.1f-.012f*j,.1f-.012f*j,stem,Surface.Ivory),bend).Lavish=j%2==0;
                joint=bend;
            }
            var tip=new Vector3(0,0,link*4);
            for(int side=-1;side<=1;side+=2){
                // Folded up against each other, then open and a little drooped.
                var fold=On(s.Hub($"Seed leaf {side}",tip),joint);
                fold.Hinge=SY;
                fold.Turn.AddRange([(0,-side*82),(late+.6f,-side*82),(late+.86f,side*10),(late+.94f,side*4)]);
                On(s.Ovoid($"Seed blade {side}",tip+SX*(side*.3f),SZ,.5f,.08f,leaf,Surface.Ivory),fold);
                On(s.Limb($"Midrib {side}",tip+new Vector3(side*.04f,0,.045f),tip+new Vector3(side*.52f,0,.045f),.035f,vein,Surface.Ivory),fold).Lavish=true;
                var sheen=On(s.Ovoid($"Leaf light {side}",tip+SX*(side*.3f),SZ,.56f,.1f,main,Surface.Plasma,.3f),fold);
                sheen.StartAt=late+.6f;sheen.FadeIn=.2f;
            }
            // The second pair opens across the first, with a bud between them.
            var crown=tip+SZ*.1f;
            for(int side=-1;side<=1;side+=2){
                var second=On(s.Hub($"True leaf {side}",crown),joint);
                second.StartAt=bloom-.27f;second.GrowFrom=.2f;second.Duration=.2f;
                second.Hinge=SX;
                second.Turn.AddRange([(0,side*86),(.04f,side*86),(.24f,-side*12),(.32f,-side*6)]);
                var blade=On(K8Card(s,$"True blade {side}",crown+SY*(side*.45f),SX,SY*side,.42f,.9f,leaf,Surface.Leaf),second);
                blade.Blend=Blend.Alpha;
                On(s.Limb($"True rib {side}",crown,crown+SY*(side*.8f),.04f,vein,Surface.Ivory),second);
                On(K8Card(s,$"True light {side}",crown+SY*(side*.45f)+SZ*.01f,SX,SY*side,.46f,.95f,light,Surface.Leaf,.3f),second).Lavish=true;
            }
            var bud=On(s.Ovoid("Bud",crown+SZ*.16f,SZ,.2f,.32f,Rgb(.6f,.8f,.4f),Surface.Ivory),joint);
            Sprout(bud,bloom-.2f,.2f,.1f);
            Sprout(On(s.Limb("Bud tip",crown+SZ*.3f,crown+SZ*.46f,.09f,stem,Surface.Ivory,kind:Shape.Cone),joint),bloom-.16f,.18f,.1f);
            for(int i=0;i<3;i++){
                float around=i*2.1f+.7f;
                var bead=tip+new Vector3(.3f*MathF.Cos(around),.3f*MathF.Sin(around),.08f);
                Sprout(On(s.Ovoid($"Dew {i}",bead,SZ,.09f,.09f,Rgb(.85f,.95f,1),Surface.Ivory),joint),bloom-.02f+.03f*i,.12f,.1f);
                var glint=On(s.Light($"Dew glint {i}",bead+SZ*.03f,.34f,Colors.White,Surface.Starburst,.9f),joint);
                glint.StartAt=bloom+.03f*i;glint.Lavish=i>0;
            }
            Brief(s.Light("Green light",tip+SZ*.2f,2.2f,main,Surface.Corona,.8f),bloom-.05f,.5f,.4f);
            Brief(s.Light("Gleam",tip+SZ*.2f,1.6f,light,Surface.Starburst,.9f),bloom-.02f,.3f,.3f);
            s.Lasts(bloom+1.15f);
            // What the ally receives.
            var gift=c.Stage(hit,Places[m]);
            Brief(gift.Floor("Green ring",new(0,0,.1f),3,main,Surface.Wave,.8f),0,.6f,.2f);
            Brief(gift.Streak("Rising light",new(0,0,.1f),new(0,0,2.6f),1.1f,light,.6f),0,.5f,.5f);
            for(int i=0;i<6;i++){
                float around=i*MathF.Tau/6;
                var mote=gift.Light($"Mote {i}",new(.6f*MathF.Cos(around),.6f*MathF.Sin(around),.3f),.4f,i%2==0?light:main,Surface.Spark,.95f);
                Brief(mote,.05f*i,.7f);mote.Travel=SZ*(1.6f+.2f*(i%3));mote.Lavish=i>3;
            }
            gift.Lasts(1);
            n++;
        }
        return hit-.3f;
    }

    // ── Forest fortress · acorns ─────────────────────────────────────────────
    // A great oak bough grows in over the enemy line from the caster's side,
    // heavy with giant acorns. They swell, then one drops onto every foe and splits.
    float SculptAncientProtector(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bark=Rgb(.36f,.26f,.17f),twig=Rgb(.3f,.22f,.14f),leafy=Rgb(.3f,.5f,.2f),cup=Rgb(.42f,.3f,.18f),nut=Rgb(.74f,.5f,.22f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),fall=hit-born;
        c.Beats(formed:born+.8f,act:hit-.22f,settle:hit+.12f,end:hit+1.15f);
        var dir=K8Dir(c);
        var lat=dir.Cross(Vector3.Up).Normalized();
        float over=c.Spread*.8f+2;
        var foot=c.Centre-dir*over;
        // One stage in world axes: the bough is long and the acorns hang over each foe.
        var s=c.Stage(born,Vector3.Zero);
        Vector3 Q(float x,float y,float z)=>W(foot+dir*x+lat*y+Vector3.Up*z);
        Ground(s,Q(0,0,0),2.6f,main,light,false,fall+1.1f);
        // Everything on the bough shrinks back toward its own root once the acorns have fallen.
        void Wither(Piece p){float gone=fall+.5f-p.StartAt;p.Sizes.AddRange([(0,1),(gone,1),(gone+.3f,.05f)]);}
        Vector3[] limb=[Q(-.1f,0,-.4f),Q(.45f,0,1.7f),Q(over*.45f,0,3.25f),Q(over*.8f,0,3.95f),Q(over*1.08f,0,4.05f),Q(over*1.34f,0,3.7f)];
        for(int j=1;j<limb.Length;j++){
            var wood=s.Limb($"Bough {j}",limb[j-1],limb[j],.78f-.12f*j,bark,Surface.Bark,kind:j==limb.Length-1?Shape.Cone:Shape.Cylinder);
            Sprout(wood,.05f+.09f*(j-1),.2f,.05f);Wither(wood);
            if(j==limb.Length-1)continue;
            var knot=s.Ovoid($"Knot {j}",limb[j],SZ,(.78f-.12f*j)*1.06f,(.78f-.12f*j)*1.06f,bark,Surface.Bark);
            Sprout(knot,.12f+.09f*(j-1),.16f,.05f);Wither(knot);
            // Oak leaves cluster at every joint.
            for(int k=0;k<3;k++){
                float around=k*2.1f+j;
                var across=new Vector3(MathF.Cos(around),MathF.Sin(around),.2f);
                var rising=new Vector3(-MathF.Sin(around)*.5f,MathF.Cos(around)*.5f,.8f);
                var spray=K8Card(s,$"Leaf {j}/{k}",limb[j]+across*.45f+SZ*.3f,across,rising,.56f,.86f,k==1?leafy*1.2f:leafy,Surface.Leaf);
                spray.Blend=Blend.Alpha;
                Sprout(spray,.3f+.08f*j+.03f*k,.2f,.1f);Wither(spray);spray.Lavish=k==2;
            }
        }
        var root=s.Ovoid("Root flare",Q(0,0,.1f),SZ,1.3f,.6f,bark,Surface.Bark);
        Sprout(root,.04f,.2f,.1f);Wither(root);
        // An acorn: stalk, a ribbed cup with a nub, a glossy nut with a point.
        void Acorn(string id,Vector3 at,Piece carrier,float scale)
        {
            On(s.Limb($"Stalk {id}",at+SZ*(.5f*scale),at+SZ*(.3f*scale),.07f*scale,twig,Surface.Bark),carrier);
            On(s.Ovoid($"Nut {id}",at-SZ*(.22f*scale),SZ,.56f*scale,.86f*scale,nut,Surface.Ivory),carrier);
            On(s.Limb($"Nut point {id}",at-SZ*(.6f*scale),at-SZ*(.8f*scale),.12f*scale,nut,Surface.Ivory,kind:Shape.Cone),carrier);
            On(s.Ovoid($"Cup {id}",at+SZ*(.18f*scale),SZ,.66f*scale,.44f*scale,cup,Surface.Bark),carrier);
            for(int ring=0;ring<3;ring++){
                var rib=On(s.Add($"Cup rib {id}/{ring}",Shape.Torus,at+SZ*((.08f+.1f*ring)*scale),(.64f-.07f*ring)*scale,(.64f-.07f*ring)*scale,twig,Surface.Runestone),carrier);
                rib.Thickness=.1f;rib.Segments=16;rib.Lavish=ring==1;
            }
            On(s.Limb($"Cup nub {id}",at+SZ*(.36f*scale),at+SZ*(.46f*scale),.14f*scale,cup,Surface.Bark,kind:Shape.Cone),carrier);
            On(s.Ovoid($"Nut shine {id}",at-SZ*(.22f*scale),SZ,.62f*scale,.92f*scale,main,Surface.Plasma,.22f),carrier).Lavish=true;
            On(s.Light($"Nut glint {id}",at+new Vector3(.12f,0,-.1f)*scale,.4f*scale,light,Surface.Spark,.9f),carrier);
        }
        int n=0;
        foreach(int m in c.Marks){
            float head=Math.Clamp(bodies.GetValueOrDefault(m,2),1.2f,3);
            var onto=W(Places[m])+SZ*(head+.25f);
            var hang=W(Places[m])+SZ*Math.Min(3.4f,head+1.7f);
            int nearest=2;
            for(int j=3;j<limb.Length;j++)if(limb[j].DistanceTo(hang)<limb[nearest].DistanceTo(hang))nearest=j;
            var spur=s.Limb($"Spur {m}",limb[nearest],hang+SZ*.5f,.17f,twig,Surface.Bark);
            Sprout(spur,.42f+.03f*(n%4),.2f,.05f);Wither(spur);
            // It ripens, swells twice and falls.
            float ripe=.55f+.03f*(n%4),drop=fall-.22f+.01f*(n%3)-ripe,land=fall-ripe;
            var acorn=s.Hub($"Acorn {m}",hang);
            acorn.StartAt=ripe;acorn.Duration=land;acorn.EndAtDuration=true;
            acorn.Path.AddRange([hang,hang,hang.Lerp(onto,.28f),onto]);
            acorn.PathAt.AddRange([0,drop,drop+(land-drop)*.55f,land]);
            acorn.Sizes.AddRange([(0,.15f),(.2f,1),(drop-.3f,1),(drop-.16f,1.22f),(drop-.05f,1.1f),(drop,1.25f)]);
            Acorn(m.ToString(),hang,acorn,1);

            var each=c.Stage(hit,Places[m]);
            each.Floor("Fall stain",new(0,0,.05f),2.4f,Rgb(.04f,.03f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            Brief(each.Light("Crack",new(0,0,head),2.8f,light,Surface.Starburst,1),-.02f,.28f,.3f);
            Brief(each.Streak("Fall line",new(0,0,head+1.6f),new(0,0,head),.7f,main,.8f),-.06f,.2f,.5f);
            Brief(each.Floor("Thud ring",new(0,0,.13f),3.4f,main,Surface.Wave,.9f),0,.5f,.15f);
            // The nut splits in two and the cup spins off.
            for(int side=-1;side<=1;side+=2){
                var shell=each.Ovoid($"Nut half {side}",default,new(side,0,.4f),.5f,.46f,nut,Surface.Ivory);
                Arc(shell,new(side*.1f,0,head),new(side*.95f,side*.3f,.15f),.7f,8);
                Brief(shell,0,.5f);shell.FadeOut=.08f;shell.SwingDegrees=side*300;
            }
            var lid=each.Ovoid("Cup off",default,SZ,.66f,.44f,cup,Surface.Bark);
            Arc(lid,new(0,0,head+.3f),new(-.4f,.8f,.15f),1.2f,8);
            Brief(lid,0,.56f);lid.FadeOut=.08f;lid.SwingDegrees=420;
            for(int i=0;i<4;i++){
                float around=i*MathF.Tau/4+n;
                var crumb=each.Ovoid($"Kernel {i}",default,SZ,.16f,.2f,Rgb(.9f,.8f,.56f),Surface.Ivory);
                Arc(crumb,new(0,0,head),new(.9f*MathF.Cos(around),.9f*MathF.Sin(around),.1f),.6f,6);
                Brief(crumb,.01f*i,.42f);crumb.FadeOut=.08f;crumb.Lavish=i>1;
            }
            var chaff=each.Light("Chaff",new(0,0,head-.2f),1.9f,Rgb(.6f,.5f,.36f),Surface.Smoke,.45f);
            Brief(chaff,.02f,.7f,.5f);chaff.Travel=SZ*.6f;chaff.Lavish=true;
            each.Lasts(.85f);
            n++;
        }
        // The bough is heavy with more than it drops.
        for(int extra=0;extra<3;extra++){
            var at=limb[2+extra]-SZ*(.75f+.1f*extra)+W(lat*(extra%2==0?.5f:-.5f));
            var hung=s.Hub($"Hung acorn {extra}",at+SZ*.5f);
            hung.StartAt=.5f+.06f*extra;hung.Lavish=extra==1;
            float ripened=hung.StartAt;
            hung.Sizes.AddRange([(0,.15f),(.2f,1),(fall+.5f-ripened,1),(fall+.8f-ripened,.05f)]);
            // The others are shaken when their neighbours fall.
            hung.Hinge=W(dir);hung.Turn.AddRange([(0,0),(fall-ripened,0),(fall-ripened+.08f,16),(fall-ripened+.2f,-10),(fall-ripened+.34f,4)]);
            Acorn($"spare {extra}",at,hung,.7f);
        }
        for(int i=0;i<8;i++){
            float along=over*(.45f+.11f*i);
            var loose=s.Add($"Shaken leaf {i}",Shape.Rect,Q(along,(i%3-1)*.5f,3.4f),.4f,.6f,i%2==0?leafy:Rgb(.56f,.46f,.18f),Surface.Leaf,new(i*40,30,i*70));
            Brief(loose,fall+.02f*i,.8f);loose.Travel=-SZ*(2.2f+.3f*(i%3));loose.SwingDegrees=360;loose.Lavish=i>2;
        }
        s.Lasts(fall+1.12f);
        Quake(c,born+.05f,.04f,.3f);
        return hit-.25f;
    }
}
