using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Family-original signatures, third group. Each is the cast that identifies its
// family. The subject keeps its own colours and only its light takes the
// caster's palette. Times are 1x turn seconds.
//   Carrion Kite        a gibbet stands up by the line and its cage swings through every foe
//   Centaur Skirmisher  three great hooved forelegs stamp down on one foe in turn
//   Marsh Crocolisk     an armoured tail bursts from swamp water and sweeps the line
//   Grove Dryad         a rose trellis rises, blooms and sheds petals on the party
//   Timbermaw           a carved bear idol drops onto the middle of the line
//   Lost Banshee        a stained glass window rises behind the line and shatters over it
//   Jungle Silverback   a coconut palm is shaken and its nuts fall on every foe, twice
//   Brine Hydra         three serpent necks rise from a pool and spit brine across the lane
//   Treant              roots break out along the line, arch over it and lash down
public partial class Valley
{
    static Sculptor[] Kinds3Table()=>[
        new("kind:27","gibbet",(v,c)=>v.SculptCarrionKite(c),.16f,CastMode.Close),
        new("kind:28","hooves",(v,c)=>v.SculptCentaurSkirmisher(c),.16f,CastMode.Close),
        new("kind:29","tail",(v,c)=>v.SculptMarshCrocolisk(c),.18f,CastMode.Close),
        new("kind:30","trellis",(v,c)=>v.SculptGroveDryad(c),0),
        new("kind:31","idol",(v,c)=>v.SculptTimbermaw(c),.24f,CastMode.Close),
        new("kind:32","stained glass",(v,c)=>v.SculptLostBanshee(c),.1f),
        new("kind:33","palm",(v,c)=>v.SculptJungleSilverback(c),.22f,CastMode.Close),
        new("kind:34","hydra",(v,c)=>v.SculptBrineHydra(c),.18f),
        new("kind:35","roots",(v,c)=>v.SculptTreant(c),.18f)];

    static readonly Color K3Timber=Rgb(.44f,.32f,.2f),K3Dark=Rgb(.28f,.2f,.13f),K3Iron=Rgb(.2f,.2f,.24f),K3Dust=Rgb(.52f,.47f,.42f);

    // Euler for a part whose own X runs along one direction and whose own Z runs along another.
    static Vector3 K3Pose(Vector3 along,Vector3 up)
    {
        var x=along.Normalized();
        var z=up-up.Dot(x)*x;
        if(z.LengthSquared()<.0001f){z=MathF.Abs(x.Z)>.9f?SX:SZ;z-=z.Dot(x)*x;}
        z=z.Normalized();
        var y=z.Cross(x);
        return new Vector3(MathF.Atan2(y.Z,z.Z),-MathF.Asin(Math.Clamp(x.Z,-1,1)),MathF.Atan2(x.Y,x.X))*(180/MathF.PI);
    }
    // A square-hewn beam between two points.
    static Piece K3Beam(Sculpt s,string name,Vector3 a,Vector3 b,float section,Color tint,Surface surface=Surface.Bark)
    {
        var d=b-a;
        return s.Add(name,Shape.BevelBlock,(a+b)*.5f,d.Length(),section,tint,surface,K3Pose(d,MathF.Abs(d.Normalized().Z)>.9f?SX:SZ));
    }
    // A flat card. Its width runs across and the top of its artwork points up.
    static Piece K3Card(Sculpt s,string name,Vector3 centre,Vector3 across,Vector3 up,float w,float h,Color tint,Surface surface,float? glow=null)
        =>s.Add(name,Shape.Rect,centre,w,h,tint,surface,K3Pose(across,up),glow);
    // A point given in a stage's own Workshop axes, in the world.
    static Vector3 K3Out(Vector3 origin,float yaw,float scale,Vector3 point)=>
        origin+new Vector3(point.X,point.Z,-point.Y).Rotated(Vector3.Up,yaw)*scale;
    // A horseshoe print glowing on the floor, open toward -X.
    static void K3Shoe(Sculpt s,string name,Vector3 at,float radius,Color tint,float start,float life)
    {
        for(int k=0;k<7;k++){
            float a=-2.2f+k*4.4f/7,b=-2.2f+(k+1)*4.4f/7;
            var bar=s.Limb($"{name}/{k}",at+new Vector3(radius*MathF.Cos(a),radius*MathF.Sin(a),0),
                at+new Vector3(radius*MathF.Cos(b),radius*MathF.Sin(b),0),.1f,tint,Surface.Plain,.9f);
            Brief(bar,start,life);bar.FadeOut=life*.6f;bar.Lavish=k%2==1;
        }
    }
    // The direction the targets are strung out along, in the world.
    Vector3 K3Rank(Casting c)
    {
        var widest=Vector3.Zero;
        foreach(int first in c.Marks)foreach(int second in c.Marks){
            var gap=Places[second]-Places[first];
            if(gap.LengthSquared()>widest.LengthSquared())widest=gap;
        }
        widest.Y=0;
        if(widest.LengthSquared()<.5f){
            var line=c.Line.LengthSquared()>.01f?c.Line:c.Facing;
            widest=new Vector3(line.Z,0,-line.X);
        }
        return widest.Normalized();
    }
    bool K3Free(Vector3 at,float room)
    {
        foreach(var unit in Places.Values)if(new Vector2(unit.X-at.X,unit.Z-at.Z).Length()<room)return false;
        return true;
    }
    // The nearest open floor around a point, tried first in a preferred direction and kept in frame.
    Vector3 K3Spot(Vector3 around,Vector3 prefer,float least,float room)
    {
        prefer.Y=0;
        prefer=prefer.LengthSquared()>.01f?prefer.Normalized():Vector3.Right;
        float[] turns=[0,.6f,-.6f,1.2f,-1.2f,1.9f,-1.9f,2.6f,-2.6f,MathF.PI];
        for(float reach=least;reach<least+3.1f;reach+=.5f)
            foreach(float turn in turns){
                var at=around+prefer.Rotated(Vector3.Up,turn)*reach;
                if(MathF.Abs(at.X)<8.4f&&at.Z<4.4f&&at.Z>-10.5f&&K3Free(at,room))return at with{Y=0};
            }
        return (around+prefer*least) with{Y=0};
    }

    // Open floor just past one end of the line of targets, on the end nearer the middle of the field.
    Vector3 K3End(Casting c,float beyond,float room)
    {
        var rank=K3Rank(c);
        float reach=Math.Max(2.4f,c.Spread-1.6f+beyond);
        if(MathF.Abs((c.Centre-rank*reach).X-2.4f)<MathF.Abs((c.Centre+rank*reach).X-2.4f))rank=-rank;
        return K3Spot(c.Centre,rank,reach,room);
    }

    // ── Carrion dive · gibbet ────────────────────────────────────────────────
    // A gallows post climbs out of the ground just off the enemy line with its
    // arm over the middle. The iron cage on its chain is held drawn back, and
    // as the kite strikes it swings the length of the line and through every foe.
    float SculptCarrionKite(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rust=Rgb(.34f,.22f,.16f),chain=Rgb(.26f,.26f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.05f),land=hit-born;
        c.Beats(formed:born+.45f,act:hit-.2f,settle:hit+.2f,end:hit+1.4f);
        var rank=K3Rank(c);
        var left=new Vector3(rank.Z,0,-rank.X);
        // The post takes the first open floor beside the middle of the line, nearest the caster's side.
        float side=left.Dot(c.Source-c.Centre)>=0?1:-1,y0=side*2.1f;
        for(float off=1.9f;off<4.3f;off+=.4f){
            if(K3Free(c.Centre+left*(side*off),1.4f)){y0=side*off;break;}
            if(K3Free(c.Centre+left*(-side*off),1.4f)){y0=-side*off;break;}
        }
        float reach=Math.Clamp(c.Spread-.9f,1.5f,2.4f);
        const float top=4.7f,ring=.54f;
        var s=c.Stage(born,c.Centre,Heading(rank));
        var foot=new Vector3(0,y0,0);
        Ground(s,foot,2.3f,main,light,false,land+1.38f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*5.6f,Vector3.Zero,Vector3.Zero,-SZ*5.8f]);
        rise.PathAt.AddRange([.03f,.4f,land+.72f,land+1.08f]);
        Piece R(Piece part,float late=0){On(part,rise);part.StartAt=late;return part;}
        R(K3Beam(s,"Post",foot,foot+SZ*top,.36f,K3Timber));
        R(K3Beam(s,"Plinth",foot+new Vector3(-.55f,0,.14f),foot+new Vector3(.55f,0,.14f),.5f,K3Dark));
        R(s.Limb("Post cap",foot+SZ*top,foot+SZ*(top+.32f),.46f,K3Dark,Surface.Bark,kind:Shape.Cone),.02f).Segments=6;
        for(int brace=-1;brace<=1;brace+=2)
            R(s.Limb($"Foot brace {brace}",foot+new Vector3(brace*.9f,0,.2f),foot+new Vector3(brace*.1f,0,1.5f),.16f,K3Dark,Surface.Bark),.04f);
        for(int k=0;k<2;k++){
            var band=R(s.Add($"Post band {k}",Shape.Torus,foot+SZ*(1.2f+2.3f*k),.5f,.5f,K3Iron,Surface.Runestone),.05f);
            band.Thickness=.22f;band.Segments=12;
        }
        // The arm reaches from the post to a little past the middle of the line.
        float away=-MathF.Sign(y0);
        var armHigh=SZ*(top-.25f);
        R(K3Beam(s,"Arm",foot+armHigh,new Vector3(0,away*.4f,0)+armHigh,.28f,K3Timber),.06f);
        R(s.Limb("Knee brace",foot+SZ*(top-1.35f),new Vector3(0,y0*.42f,top-.32f),.16f,K3Dark,Surface.Bark),.08f);
        var pivot=new Vector3(0,0,top-.45f);
        var eye=R(s.Add("Hook eye",Shape.Torus,pivot+SZ*.04f,.3f,.3f,K3Iron,Surface.Runestone,new(0,90,0)),.1f);
        eye.Thickness=.3f;eye.Segments=10;
        // The chain and cage hang from the arm and swing along the line.
        var swing=R(s.Hub("Swing",pivot));
        swing.Hinge=SY;
        float back=Mathf.RadToDeg(MathF.Asin(Math.Clamp(reach/2.6f,.3f,.92f)));
        swing.Turn.AddRange([(0,back),(land-.2f,back),(land+.2f,-back),(land+.56f,back*.45f),(land+.9f,0)]);
        Piece P(Piece part){On(part,swing);return part;}
        for(int k=0;k<6;k++){
            var link=P(s.Add($"Link {k}",Shape.Torus,pivot-SZ*(.22f+.26f*k),.26f,.26f,chain,Surface.Runestone,k%2==0?new Vector3(90,0,0):new Vector3(90,0,90)));
            link.Thickness=.3f;link.Segments=10;
        }
        float hi=pivot.Z-1.8f,lo=pivot.Z-3.35f,waist=(hi+lo)*.5f;
        foreach(var (name,z,thick) in new[]{("Crown ring",hi,.1f),("Waist ring",waist,.07f),("Foot ring",lo,.1f)}){
            var hoop=P(s.Add(name,Shape.Torus,new(0,0,z),ring*2,ring*2,rust,Surface.Runestone));
            hoop.Thickness=thick;hoop.Segments=18;
        }
        for(int k=0;k<8;k++){
            float a=k*MathF.Tau/8;
            var bar=new Vector3(ring*MathF.Cos(a),ring*MathF.Sin(a),0);
            P(s.Limb($"Bar {k}",bar+SZ*lo,bar+SZ*hi,.07f,rust,Surface.Runestone));
            // Every other bar bends in to a point under the chain.
            if(k%2==0)P(s.Limb($"Dome {k}",bar+SZ*hi,new(0,0,hi+.45f),.06f,rust,Surface.Runestone));
        }
        P(s.Add("Cage floor",Shape.Cylinder,new(0,0,lo),ring*2,.07f,chain,Surface.Runestone)).Segments=16;
        P(s.Ovoid("Skull",new(.08f,.05f,lo+.26f),SX,.34f,.4f,Bone,Surface.Ivory));
        P(s.Ovoid("Jawbone",new(.2f,.05f,lo+.14f),SX,.2f,.24f,Bone,Surface.Ivory));
        for(int k=0;k<3;k++){
            P(s.Limb($"Bone {k}",new(-.3f+.12f*k,-.25f+.2f*k,lo+.08f),new(.1f+.1f*k,.2f-.22f*k,lo+.12f+.1f*k),.07f,Bone,Surface.Ivory));
            var rib=P(s.Add($"Rib {k}",Shape.Torus,new(-.12f,0,lo+.5f+.16f*k),.5f,.5f,Bone,Surface.Ivory,new(0,90,0)));
            rib.Thickness=.1f;rib.Segments=12;rib.Lavish=k==1;
        }
        P(s.Light("Ghost light",new(0,0,waist),1.7f,main,Surface.Smoke,.45f));
        P(s.Light("Lock glint",new(ring,0,waist),.5f,light,Surface.Spark,.8f));
        var wake=P(s.Streak("Swing wake",new(-1.7f,0,waist),new(.2f,0,waist),1.5f,main,.7f));
        wake.StartAt=land-.2f;wake.Duration=.45f;wake.EndAtDuration=true;wake.FadeIn=.08f;wake.FadeOut=.2f;
        s.Lasts(land+1.4f);

        foreach(int m in c.Marks){
            var burst=c.Stage(hit,Places[m],Heading(rank));
            Brief(burst.Light("Clang",new(0,0,1.3f),2.6f,light,Surface.Starburst,.95f),-.02f,.26f,.3f);
            Brief(burst.Floor("Rattle",new(0,0,.1f),3,main,Surface.Wave,.8f),0,.45f,.2f).Lavish=true;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var feather=K3Card(burst,$"Feather {i}",new(0,0,1.4f),SX,SZ,.26f,.7f,Rgb(.2f,.17f,.16f),Surface.Feather);
                Arc(feather,new(0,0,1.4f),new(1.1f+.5f*MathF.Cos(a),1.2f*MathF.Sin(a),.2f),.9f+.2f*i,8);
                Brief(feather,.02f*i,.7f+.08f*i);feather.SwingDegrees=200;feather.Lavish=i>1;
            }
            for(int i=0;i<3;i++){
                float a=i*2.1f;
                var chip=burst.Limb($"Bone chip {i}",default,new(.05f,0,.3f),.09f,Bone,Surface.Ivory,kind:Shape.Cone);
                Arc(chip,new(0,0,1.2f),new(.8f*MathF.Cos(a)+.6f,.9f*MathF.Sin(a),.1f),.7f,6);
                Brief(chip,.01f*i,.5f);chip.SwingDegrees=320;chip.Lavish=i==2;
            }
            var dust=burst.Light("Dust",new(0,0,.5f),2,K3Dust,Surface.Smoke,.45f);
            Brief(dust,.03f,.7f,.5f);dust.Travel=SZ*.6f;dust.Lavish=true;
            burst.Lasts(.95f);
        }
        Quake(c,born+.36f,.05f,.2f);
        var spark=Sparks(c,c.Centre,hit);
        Flash(spark,c.Pal,Up*1.2f,0,.4f,4);
        Scatter(spark,c.Pal,Up*.5f,0,.7f,24,true);
        return hit;
    }

    // ── Outrider volley · hooves ─────────────────────────────────────────────
    // Three great forelegs hang reared over the victim as the centaur closes,
    // then stamp down one after another. Each leaves a horseshoe in the floor.
    float SculptCentaurSkirmisher(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color hide=Rgb(.42f,.28f,.18f),horn=Rgb(.14f,.12f,.11f),hair=Rgb(.2f,.15f,.1f),steel=Rgb(.5f,.52f,.58f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.55f),first=hit-born;
        c.Beats(formed:born+.22f,act:hit-.14f,settle:hit+.1f,end:hit+1.3f);
        int m=c.Marks[0];
        float girth=Math.Clamp(bodies[m]/2.1f,1,1.35f);
        var s=c.Stage(born,Places[m],Heading(c.Line),girth);
        var stain=s.Floor("Trampled ground",new(0,0,.05f),3.6f,Rgb(.03f,.02f,.02f),Surface.Veil,.7f);
        stain.Blend=Blend.Alpha;stain.StartAt=first;stain.FadeIn=.06f;
        Brief(s.Floor("Shadow",new(0,0,.06f),3,Rgb(.02f,.02f,.03f),Surface.Veil,.6f),0,first,.4f).Blend=Blend.Alpha;
        (float X,float Y)[] stamps=[(-.62f,.56f),(-.58f,-.6f),(.2f,.05f)];
        for(int i=0;i<3;i++){
            float beat=first+.2f*i,gone=beat+.46f;
            var ground=new Vector3(stamps[i].X,stamps[i].Y,0);
            var high=ground+new Vector3(-.5f,0,3.4f+.25f*i);
            var leg=s.Hub($"Leg {i}",ground);
            leg.Path.AddRange([high,high+SZ*.25f,ground,ground,high]);
            leg.PathAt.AddRange([0,beat-.16f,beat,beat+.14f,beat+.44f]);
            leg.Duration=gone;leg.EndAtDuration=true;
            // The leg hangs bent and straightens into the blow.
            leg.Hinge=SY;leg.Turn.AddRange([(0,-26),(beat-.16f,-30),(beat,0),(beat+.14f,0),(beat+.44f,-20)]);
            Piece L(Piece part){On(part,leg);part.EndAtDuration=true;part.Duration=gone;part.FadeIn=.1f;part.FadeOut=.12f;return part;}
            L(s.Add($"Hoof {i}",Shape.Cylinder,ground+SZ*.2f,.66f,.4f,horn,Surface.Runestone)).Segments=12;
            L(s.Limb($"Hoof wall {i}",ground+SZ*.36f,ground+SZ*.66f,.6f,horn,Surface.Runestone,kind:Shape.Cone)).Segments=12;
            var iron=L(s.Add($"Shoe {i}",Shape.Torus,ground+SZ*.04f,.62f,.62f,steel,Surface.Runestone));
            iron.Thickness=.16f;iron.Segments=14;
            var fetlock=ground+new Vector3(-.08f,0,1.05f);
            var knee=ground+new Vector3(.06f,0,2.3f);
            var elbow=ground+new Vector3(-.5f,0,3.7f);
            L(s.Limb($"Pastern {i}",ground+SZ*.5f,fetlock,.3f,hide,Surface.Ivory));
            L(s.Ovoid($"Fetlock {i}",fetlock,SZ,.42f,.42f,hide,Surface.Ivory));
            for(int k=0;k<5;k++){
                float a=k*MathF.Tau/5;
                var tuft=fetlock+new Vector3(.2f*MathF.Cos(a),.2f*MathF.Sin(a),-.1f);
                L(s.Limb($"Feathering {i}/{k}",tuft,tuft+new Vector3(.16f*MathF.Cos(a),.16f*MathF.Sin(a),-.5f),.16f,hair,Surface.Bark,kind:Shape.Cone)).Lavish=k>2;
            }
            L(s.Limb($"Cannon {i}",fetlock,knee,.3f,hide,Surface.Ivory));
            L(s.Ovoid($"Knee {i}",knee,SZ,.46f,.5f,hide,Surface.Ivory));
            L(s.Limb($"Forearm {i}",knee,elbow,.56f,hide,Surface.Ivory));
            L(s.Ovoid($"Elbow {i}",elbow,SZ,.72f,.72f,hide,Surface.Ivory));
            L(s.Ovoid($"Chestnut {i}",(knee+elbow)*.5f+SX*.2f,SZ,.2f,.3f,horn,Surface.Runestone)).Lavish=true;
            var rush=L(s.Streak($"Stamp wake {i}",elbow+SZ*.4f,ground+SZ*.5f,.9f,main,.7f));
            rush.StartAt=beat-.16f;rush.Duration=.3f;rush.FadeIn=.04f;rush.FadeOut=.14f;

            Brief(s.Light($"Stamp {i}",ground+SZ*.4f,2.6f,light,Surface.Starburst,.95f),beat-.02f,.24f,.3f);
            Brief(s.Floor($"Stamp ring {i}",ground+SZ*.1f,3.2f,main,Surface.Wave,.85f),beat,.42f,.15f).Lavish=i==1;
            K3Shoe(s,$"Print {i}",ground+SZ*.07f,.36f,light,beat,first+1.1f-beat);
            for(int k=0;k<4;k++){
                float a=k*MathF.Tau/4+i;
                var clod=s.Add($"Clod {i}/{k}",Shape.Cone,default,.2f,.34f,Rgb(.3f,.24f,.2f),Surface.Runestone,new(k*40,30,k*70));
                clod.Segments=6;
                Arc(clod,ground+SZ*.15f,ground+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.7f,6);
                Brief(clod,beat+.01f*k,.42f);clod.SwingDegrees=260;clod.Lavish=k>1;
            }
            var puff=s.Light($"Dust {i}",ground+SZ*.4f,1.9f,K3Dust,Surface.Smoke,.5f);
            Brief(puff,beat,.7f,.5f);puff.Travel=SZ*.7f;
        }
        s.Lasts(first+1.2f);
        var spark=Sparks(c,Places[m],hit);
        Flash(spark,c.Pal,Up*.6f,0,.35f,4);
        Scatter(spark,c.Pal,Up*.2f,0,.7f,22,true);
        return hit;
    }

    // ── Death roll · tail ────────────────────────────────────────────────────
    // Swamp water opens at one end of the enemy line and an armoured tail heaves
    // out of it, cocked back behind the line. As the crocolisk strikes it sweeps
    // round along the line through every foe and the water it throws stiffens on them.
    float SculptMarshCrocolisk(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color hide=Rgb(.24f,.34f,.2f),belly=Rgb(.58f,.56f,.38f),scute=Rgb(.14f,.2f,.13f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),land=hit-born;
        c.Beats(formed:born+.4f,act:hit-.2f,settle:hit+.14f,end:hit+1.35f);
        var pool=K3End(c,1.2f,1.5f);
        var reach=c.Centre-pool;
        reach.Y=0;
        float yaw=Heading(reach),far=Math.Min(reach.Length()+c.Spread-1.3f,9);
        // It starts on the side away from the one who called it and stops short of them.
        float near=K3Out(Vector3.Zero,yaw,1,SY).Dot(c.Source-pool)>=0?1:-1;
        var s=c.Stage(born,pool,yaw);
        Ground(s,Vector3.Zero,3.2f,main,light,true,land+1.32f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*2.7f,Vector3.Zero,Vector3.Zero,-SZ*2.9f]);
        rise.PathAt.AddRange([.04f,.32f,land+.62f,land+.98f]);
        // The whole tail turns about its root. It passes the middle of the line on the hit.
        var sweep=On(s.Hub("Sweep",default),rise);
        sweep.Hinge=SZ;
        sweep.Turn.AddRange([(0,-near*70),(land-.2f,-near*78),(land,0),(land+.14f,near*14),(land+.5f,near*6),(land+.9f,-near*20)]);
        const int joints=10;
        // The tip trails behind the sweep and the tail arches off the water.
        Vector3 Spine(int index){
            float f=index/(float)joints;
            return new Vector3(.4f+(far-.4f)*f,-near*.13f*far*f*f,.7f+.6f*MathF.Sin(MathF.PI*Math.Min(1,f*1.15f))+.2f*(1-f));
        }
        Piece T(Piece part,int index){On(part,sweep);part.StartAt=.02f*index;return part;}
        T(s.Ovoid("Haunch",new(.2f,0,.6f),SX,1.8f,1.7f,hide,Surface.Plasma),0);
        for(int i=0;i<joints;i++){
            Vector3 a=Spine(i),b=Spine(i+1);
            float taper=i/(float)joints,thick=1.5f*(1-taper)+.26f,span=(b-a).Length();
            var along=(b-a).Normalized();
            var flankward=along.Cross(SZ).Normalized();
            var mid=(a+b)*.5f;
            T(s.Ovoid($"Tail {i}",mid,along,thick,span*1.5f,hide,Surface.Plasma),i);
            T(s.Ovoid($"Belly {i}",mid-SZ*(thick*.2f),along,thick*.82f,span*1.35f,belly,Surface.Ivory),i).Lavish=i%2==1;
            // A ridge of scutes down the back and a smaller row on each flank.
            T(s.Limb($"Scute {i}",mid+SZ*(thick*.36f),mid+SZ*(thick*.36f+.3f+.3f*(1-taper))-along*.14f,.2f+.3f*(1-taper),scute,Surface.Runestone,kind:Shape.Cone),i).Segments=6;
            for(int flank=-1;flank<=1;flank+=2){
                var outer=flankward*flank;
                var knob=T(s.Limb($"Flank scute {i}/{flank}",mid+outer*(thick*.34f)+SZ*(thick*.14f),mid+outer*(thick*.34f+.22f)+SZ*(thick*.3f),.16f+.2f*(1-taper),scute,Surface.Runestone,kind:Shape.Cone),i);
                knob.Segments=6;knob.Lavish=i%2==0;
            }
        }
        var wake=On(K3Card(s,"Sweep wake",new(far*.55f,-near*1.3f,1),SX,SY,far*.9f,2.6f,main,Surface.Edge,.4f),sweep);
        wake.StartAt=land-.2f;wake.Duration=.5f;wake.EndAtDuration=true;wake.FadeIn=.08f;wake.FadeOut=.25f;
        var spray=On(s.Light("Tail spray",Spine(joints),1.6f,light,Surface.Spark,.8f),sweep);
        spray.StartAt=land-.2f;spray.Duration=.5f;spray.EndAtDuration=true;spray.Sparks=(light,30,2.2f,1.4f);
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5;
            Brief(s.Streak($"Burst {i}",new(.7f*MathF.Cos(a),.7f*MathF.Sin(a),.1f),new(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),2.2f+.3f*(i%2)),.7f,i%2==0?main:light,.8f),.05f+.02f*i,.5f,.4f).Lavish=i>2;
        }
        // Reeds lean at the water's edge.
        for(int i=0;i<4;i++){
            float a=1.9f+i*.8f;
            var stand=new Vector3(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),0);
            var head=stand+new Vector3(.2f*MathF.Cos(a),.2f*MathF.Sin(a),1.3f+.2f*i);
            Sprout(s.Limb($"Reed {i}",stand,head,.06f,Rgb(.3f,.42f,.2f),Surface.Bark),.1f+.04f*i,.3f).Lavish=i%2==1;
            Sprout(s.Ovoid($"Cattail {i}",head,SZ,.14f,.44f,Rgb(.3f,.2f,.12f),Surface.Bark),.2f+.04f*i,.2f).Lavish=i%2==1;
        }
        s.Lasts(land+1.34f);

        foreach(int m in c.Marks){
            var splash=c.Stage(hit,Places[m],Heading(reach));
            Brief(splash.Light("Slap",new(0,0,1.1f),2.8f,light,Surface.Starburst,.95f),-.02f,.26f,.3f);
            Brief(splash.Floor("Wash",new(0,0,.1f),3.2f,main,Surface.Wave,.85f),0,.5f,.2f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.4f;
                var drop=splash.Add($"Drop {i}",Shape.Sphere,default,.16f,.22f,light,Surface.Plasma,default,.9f);
                Arc(drop,new(0,0,1.1f),new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.8f+.2f*(i%2),6);
                Brief(drop,.01f*i,.42f);drop.Lavish=i>2;
            }
            // The water stiffens where it lands.
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.7f;
                var seat=new Vector3(.55f*MathF.Cos(a),.55f*MathF.Sin(a),0);
                var peak=seat+new Vector3(.18f*MathF.Cos(a),.18f*MathF.Sin(a),.5f+.14f*i);
                var rime=splash.Limb($"Rime {i}",seat,peak,.24f,Rgb(.75f,.88f,.95f),Surface.Runestone,kind:Shape.Cone);
                rime.Segments=6;Sprout(rime,.06f+.03f*i,.14f,.1f);rime.Lavish=i>1;
                var gleam=splash.Limb($"Rime light {i}",seat,peak,.3f,light,Surface.Plasma,.4f,Shape.Cone);
                gleam.Segments=6;Sprout(gleam,.06f+.03f*i,.14f,.1f);gleam.Lavish=true;
            }
            var mist=splash.Light("Chill",new(0,0,.7f),2.4f,Rgb(.8f,.9f,1),Surface.Smoke,.45f);
            Brief(mist,.05f,.8f,.5f);mist.Travel=SZ*.6f;
            splash.Lasts(1);
        }
        Quake(c,born+.05f,.06f,.3f);
        var spark=Sparks(c,c.Centre,hit);
        Flash(spark,c.Pal,Up,0,.4f,4);
        Scatter(spark,c.Pal,Up*.6f,0,.8f,30);
        return hit;
    }

    // ── Spring garden · trellis ──────────────────────────────────────────────
    // A garden arch of lath rises beside the party. Climbing roses race up one
    // side, over the top and down the other, and bloom. On the hit they swell,
    // petals cross to every ally and a flower opens at their feet.
    float SculptGroveDryad(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color lath=Rgb(.74f,.76f,.66f),vine=Rgb(.24f,.42f,.18f),leafGreen=Rgb(.34f,.62f,.26f),rose=Rgb(.95f,.46f,.6f),heart=Rgb(1,.86f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),land=hit-born;
        c.Beats(formed:born+.84f,act:hit-.15f,settle:hit+.1f,end:hit+1.35f);
        // Off to the party's side, on the side away from the camera, on open floor.
        var aside=new Vector3(-c.Facing.Z,0,c.Facing.X);
        if(aside.Z>0)aside=-aside;
        var spot=K3Spot(c.Centre,aside,Math.Max(2.4f,c.Spread*.7f),1.7f);
        float yaw=Heading(c.Facing);
        var s=c.Stage(born,spot,yaw);
        Ground(s,Vector3.Zero,2.8f,main,light,false,land+1.32f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*3.9f,Vector3.Zero,Vector3.Zero,-SZ*4.1f]);
        rise.PathAt.AddRange([.03f,.36f,land+.62f,land+.98f]);
        Piece R(Piece part,float late=0){On(part,rise);part.StartAt=late;return part;}
        const float half=.95f,depth=.34f,wall=2.5f,crest=3.45f;
        // The arch as one run: up the right side, over the top, down the left.
        Vector3 Hoop(float u,float x){
            if(u<=1)return new Vector3(x,-half,wall*u);
            if(u>=2)return new Vector3(x,half,wall*(3-u));
            float turn=(u-1)*MathF.PI;
            return new Vector3(x,-half*MathF.Cos(turn),wall+(crest-wall)*MathF.Sin(turn));
        }
        for(int face=-1;face<=1;face+=2)
            for(int k=0;k<12;k++)
                R(s.Limb($"Rail {face}/{k}",Hoop(k*.25f,face*depth),Hoop((k+1)*.25f,face*depth),.09f,lath,Surface.Ivory),.015f*k);
        for(int k=1;k<12;k++)
            R(s.Limb($"Rung {k}",Hoop(k*.25f,-depth),Hoop(k*.25f,depth),.06f,lath,Surface.Ivory),.02f*k).Lavish=k%2==1;
        for(int wing=0;wing<2;wing++)
            for(int k=0;k<3;k++){
                float u=wing*2+k/3f;
                R(s.Limb($"Lattice {wing}/{k}",Hoop(u,-depth),Hoop(u+1/3f,depth),.05f,lath,Surface.Ivory),.2f+.03f*k);
                R(s.Limb($"Cross lattice {wing}/{k}",Hoop(u,depth),Hoop(u+1/3f,-depth),.05f,lath,Surface.Ivory),.22f+.03f*k).Lavish=true;
            }
        for(int post=0;post<4;post++)
            R(s.Ovoid($"Foot knob {post}",new((post%2*2-1)*depth,(post/2*2-1)*half,.08f),SZ,.2f,.2f,lath,Surface.Ivory));
        // The vine weaves between the two faces of the arch from the right foot to the left.
        const int nodes=16;
        const float race=.42f,ran=.4f;
        Vector3 Vine(int index){float u=3f*index/nodes;return Hoop(u,depth*MathF.Sin(u*4.2f));}
        for(int k=0;k<nodes;k++){
            float reached=race+ran*k/nodes;
            Vector3 a=Vine(k),b=Vine(k+1);
            var stem=R(s.Limb($"Vine {k}",a,b,.07f,vine,Surface.Bark),reached);
            stem.GrowFrom=.1f;stem.Duration=.08f;
            var away=new Vector3(0,b.Y,b.Z-1.5f).Normalized();
            var leaf=R(K3Card(s,$"Leaf {k}",b+away*.24f,SX,away,.34f,.5f,leafGreen,Surface.Leaf),reached+.04f);
            leaf.GrowFrom=.1f;leaf.Duration=.12f;leaf.Lavish=k%3==2;
            if(k%2==1)continue;
            // A cluster of three blooms opens where the vine has passed and swells on the hit.
            for(int j=0;j<3;j++){
                var bloom=R(s.Ovoid($"Rose {k}/{j}",b+away*(.2f+.06f*(j%2))+SX*(.16f*(j-1)),away,.3f,.22f,rose,Surface.Plasma),reached+.1f+.02f*j);
                bloom.GrowFrom=.05f;bloom.Duration=.16f;bloom.Lavish=j==2;
                float since=bloom.StartAt;
                bloom.Sizes.AddRange([(0,1),(land-.15f-since,1),(land-.03f-since,1.55f),(land+.2f-since,1.15f)]);
            }
            var shine=R(s.Light($"Rose light {k}",b+away*.26f,.8f,heart,Surface.Spark,.7f),reached+.14f);
            shine.Lavish=k%4==2;
        }
        Brief(s.Light("Bloom",new(0,0,2.2f),4.6f,light,Surface.Starburst,.7f),land-.14f,.4f,.4f);
        var scent=s.Add("Scent",Shape.Torus,new(0,0,1.8f),2,2,main,Surface.Plain,new(0,90,0),.5f);
        scent.Thickness=.04f;scent.Segments=28;Brief(scent,land-.12f,.6f,.5f);scent.GrowTo=2.6f;
        s.Lasts(land+1.34f);

        // Petals leave the top of the arch and reach each ally on the hit.
        var crown=W(K3Out(spot,yaw,1,new(0,0,crest)));
        var air=c.Stage(born,Vector3.Zero);
        foreach(int m in c.Marks){
            var head=W(Places[m])+SZ*1.5f;
            for(int i=0;i<3;i++){
                var petal=K3Card(air,$"Petal {m}/{i}",crown,SX,SY,.2f,.26f,rose,Surface.Leaf);
                Arc(petal,crown,head+new Vector3(.3f*(i-1),.2f*(i%2),0),1.1f+.3f*i,10);
                Brief(petal,land-.36f+.02f*i,.36f-.02f*i);petal.SwingDegrees=240;petal.FadeOut=.06f;petal.Lavish=i==2;
            }
        }
        air.Lasts(land+.2f);
        foreach(int ally in c.Marks){
            var bed=c.Stage(hit,Places[ally],yaw);
            Brief(bed.Floor("Green ring",new(0,0,.08f),2.8f,main,Surface.Wave,.8f),0,.7f,.2f);
            Brief(bed.Light("Blessing",new(0,0,1.2f),2.4f,light,Surface.Starburst,.7f),0,.4f,.4f);
            // A flower opens at their feet.
            var flowerAt=new Vector3(.75f,-.55f,0);
            var cup=flowerAt+SZ*.42f;
            Sprout(bed.Limb("Stalk",flowerAt,cup,.07f,vine,Surface.Bark),0,.14f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6;
                var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
                var hinge=bed.Hub($"Petal hinge {i}",cup);
                hinge.Hinge=tangent;hinge.StartAt=.06f;
                hinge.Turn.AddRange([(0,0),(.08f,0),(.32f,62)]);
                On(K3Card(bed,$"Flower petal {i}",cup+radial*.04f+SZ*.2f,tangent,SZ,.26f,.42f,rose,Surface.Leaf),hinge).Lavish=i%2==1;
            }
            Sprout(bed.Ovoid("Flower heart",cup+SZ*.08f,SZ,.16f,.14f,heart,Surface.Plasma),.2f,.14f);
            bed.Light("Flower light",cup+SZ*.14f,.9f,heart,Surface.Spark,.8f).StartAt=.24f;
            for(int i=0;i<5;i++){
                var mote=bed.Light($"Mote {i}",new(.5f*MathF.Cos(i*1.3f),.5f*MathF.Sin(i*1.3f),.3f),.34f,light,Surface.Spark,.9f);
                Brief(mote,.05f*i,.7f);mote.Travel=SZ*(1.5f+.2f*(i%3));mote.Lavish=i>2;
            }
            bed.Lasts(1.1f);
        }
        return hit-.1f;
    }

    // ── Totem stomp · idol ───────────────────────────────────────────────────
    // A carved bear's head hangs over the enemy line while its shadow spreads.
    // As the furbolg stomps it drops, lands on the hit and breaks the floor,
    // then sinks into the cracks it made.
    float SculptTimbermaw(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color wood=Rgb(.5f,.34f,.2f),deep=Rgb(.3f,.2f,.12f),paintRed=Rgb(.72f,.16f,.12f),paintTeal=Rgb(.16f,.5f,.5f),chalk=Rgb(.9f,.86f,.74f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),land=hit-born;
        c.Beats(formed:born+.3f,act:hit-.16f,settle:hit+.1f,end:hit+1.4f);
        float size=Math.Clamp(c.Spread/3.1f,.9f,1.25f);
        var lane=c.Line.LengthSquared()>.01f?c.Line.Normalized():c.Facing;
        // It lands on the open floor nearest the middle of the line and faces back down the lane.
        var seat=K3Spot(c.Centre,lane,0,1.45f);
        var s=c.Stage(born,seat,Heading(-lane),size);
        var warn=s.Floor("Falling shadow",new(0,0,.05f),4.4f,Rgb(.02f,.02f,.03f),Surface.Veil,.8f);
        warn.Blend=Blend.Alpha;warn.GrowFrom=.35f;warn.Duration=land;warn.FadeIn=.15f;warn.EndAtDuration=true;warn.FadeOut=.05f;
        var sign=s.Floor("Stomp sign",new(0,0,.07f),4.2f,light,Surface.Sundial,.7f);
        Brief(sign,0,land,.5f);sign.SpinDegreesPerSecond=50;sign.FadeOut=.06f;
        const float tall=2,wide=2.3f,aloft=3.1f;
        var drop=s.Hub("Drop",default);
        drop.Path.AddRange([SZ*aloft,SZ*(aloft+.2f),Vector3.Zero,Vector3.Zero,-SZ*(tall+.9f)]);
        drop.PathAt.AddRange([0,land-.16f,land,land+.6f,land+.98f]);
        drop.GrowFrom=.4f;drop.Duration=.28f;
        drop.Sizes.AddRange([(0,1),(land-.01f,1),(land+.05f,.93f),(land+.16f,1)]);
        Piece R(Piece part,float late=0){On(part,drop);part.StartAt=late;part.FadeIn=.12f;return part;}
        R(s.Add("Log",Shape.Cylinder,new(0,0,tall*.5f),wide,tall,wood,Surface.Carving)).Segments=20;
        R(s.Add("Cap",Shape.Cylinder,new(0,0,tall+.06f),wide*1.06f,.16f,deep,Surface.Bark)).Segments=20;
        var band=R(s.Add("Foot band",Shape.Torus,new(0,0,.12f),wide*1.02f,wide*1.02f,deep,Surface.Bark));
        band.Thickness=.1f;band.Segments=24;
        float face=wide*.5f;
        // Snout, nose, brow and jaw stand proud of the log on the side that faces the lane.
        R(s.Add("Snout",Shape.BevelBlock,new(face+.1f,0,tall*.42f),.7f,.9f,wood,Surface.Bark),.03f);
        R(s.Ovoid("Nose",new(face+.48f,0,tall*.56f),SY,.3f,.5f,Rgb(.12f,.09f,.08f),Surface.Runestone),.05f);
        R(K3Beam(s,"Brow",new(face-.05f,-.95f,tall*.8f),new(face-.05f,.95f,tall*.8f),.3f,deep),.04f);
        R(K3Beam(s,"Jaw",new(face+.02f,-.62f,tall*.13f),new(face+.02f,.62f,tall*.13f),.36f,deep),.04f);
        for(int side=-1;side<=1;side+=2){
            R(s.Ovoid($"Ear {side}",new(0,side*.82f,tall+.3f),SX,.62f,.34f,wood,Surface.Bark),.05f);
            R(s.Ovoid($"Inner ear {side}",new(.12f,side*.82f,tall+.3f),SX,.36f,.2f,paintRed,Surface.Ivory),.06f);
            var eye=new Vector3(face-.02f,side*.5f,tall*.64f);
            R(s.Ovoid($"Eye ring {side}",eye,SX,.56f,.14f,paintTeal,Surface.Ivory),.06f);
            R(s.Ovoid($"Eye {side}",eye+SX*.05f,SX,.4f,.14f,chalk,Surface.Ivory),.07f);
            R(s.Ovoid($"Pupil {side}",eye+SX*.1f,SX,.18f,.12f,Rgb(.06f,.05f,.05f),Surface.Runestone),.08f);
            var stare=R(s.Light($"Stare {side}",eye+SX*.2f,.8f,light,Surface.Spark,.9f),.1f);
            stare.Sizes.AddRange([(0,1),(land-.36f,1),(land-.2f,1.8f),(land+.2f,1)]);
            for(int k=0;k<3;k++)
                R(K3Beam(s,$"Cheek stripe {side}/{k}",new(face*.8f,side*(.86f+.02f*k),tall*(.3f+.12f*k)),new(face*.45f,side*1.08f,tall*(.34f+.12f*k)),.1f,k%2==0?paintRed:paintTeal,Surface.Ivory),.08f).Lavish=k==1;
            R(s.Limb($"Fang {side}",new(face+.3f,side*.44f,tall*.16f),new(face+.36f,side*.44f,tall*.16f+.42f),.2f,Bone,Surface.Ivory,kind:Shape.Cone),.07f).Segments=6;
            var plume=R(K3Card(s,$"Feather {side}",new(-.3f,side*1.05f,tall+.5f),SX,new Vector3(0,side*.4f,1),.36f,1,paintTeal,Surface.Feather),.1f);
            plume.Lavish=true;
        }
        for(int k=0;k<6;k++)
            R(s.Limb($"Tooth {k}",new(face+.36f,-.5f+.2f*k,tall*.3f),new(face+.38f,-.5f+.2f*k,tall*.3f-.26f),.16f,Bone,Surface.Ivory,kind:Shape.Cone),.07f).Segments=6;
        var streak=R(s.Streak("Fall wake",new(0,0,tall+3.4f),new(0,0,tall*.6f),2.4f,main,.7f));
        streak.StartAt=land-.17f;streak.Duration=.34f;streak.EndAtDuration=true;streak.FadeIn=.05f;streak.FadeOut=.2f;
        s.Lasts(land+1.02f);

        // The broken floor it lands on and sinks back into.
        var ground=c.Stage(hit,seat,Heading(lane),c.Spread/3.2f);
        Fissures(ground,main,light);
        Brief(ground.Floor("Stomp ring",new(0,0,.18f),10,light,Surface.Wave,.9f),.02f,.7f,.08f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.3f;
            var splinter=K3Beam(ground,$"Splinter {i}",default,new(.5f,0,0),.1f,wood);
            Arc(splinter,new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.5f),new(2.4f*MathF.Cos(a),2.4f*MathF.Sin(a),.1f),1.1f+.2f*(i%3),8);
            Brief(splinter,.01f*i,.55f);splinter.SwingDegrees=300;splinter.Lavish=i>2;
        }
        ground.Lasts(1.38f);
        foreach(int m in c.Marks){
            var jolt=c.Stage(hit,Places[m]);
            Brief(jolt.Light("Jolt",new(0,0,1),2.4f,light,Surface.Starburst,.9f),0,.26f,.3f);
            Brief(jolt.Floor("Jolt ring",new(0,0,.14f),3,main,Surface.Wave,.8f),.03f,.4f,.2f).Lavish=true;
            var dust=jolt.Light("Jolt dust",new(0,0,.5f),2.2f,K3Dust,Surface.Smoke,.5f);
            Brief(dust,.03f,.8f,.5f);dust.Travel=SZ*.8f;
            jolt.Lasts(.9f);
        }
        var spark=Sparks(c,seat,hit);
        Flash(spark,c.Pal,Up,0,.5f,6);
        Scatter(spark,c.Pal,Up*.3f,0,.9f,44,true);
        return hit;
    }

    // ── Mourning cry · stained glass ─────────────────────────────────────────
    // A pointed window in a stone frame rises behind the enemy line and its
    // panes fill with light. On the hit the cry breaks it and the glass flies
    // out over the line. A sealed ring hangs before each foe's mouth.
    float SculptLostBanshee(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.5f,.5f,.54f),came=Rgb(.12f,.12f,.14f);
        Color[] glass=[Rgb(.75f,.1f,.16f),Rgb(.12f,.3f,.8f),Rgb(.1f,.6f,.34f),Rgb(.9f,.62f,.12f),Rgb(.5f,.2f,.72f)];
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),land=hit-born;
        c.Beats(formed:born+.55f,act:hit-.12f,settle:hit+.1f,end:hit+1.35f);
        var lane=c.Line.LengthSquared()>.01f?c.Line.Normalized():c.Facing;
        // Behind the line as the caster sees it, on open floor. +X runs away from the caster.
        var spot=K3Spot(c.Centre,lane,Math.Max(2,c.Spread*.62f),1.5f);
        var s=c.Stage(born,spot,Heading(lane));
        Ground(s,Vector3.Zero,2.9f,main,light,false,land+1.32f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*4.2f,Vector3.Zero,Vector3.Zero,-SZ*4.4f]);
        rise.PathAt.AddRange([.03f,.42f,land+.62f,land+.98f]);
        Piece R(Piece part,float late=0){On(part,rise);part.StartAt=late;return part;}
        const float half=.9f,spring=2.05f;
        // A pointed arch: each side is an arc struck from the opposite springing.
        Vector3 Ogive(int flank,float u){float turn=u*MathF.PI/3;return new Vector3(0,flank*half*(2*MathF.Cos(turn)-1),spring+2*half*MathF.Sin(turn));}
        R(K3Beam(s,"Sill",new(0,-half-.3f,.16f),new(0,half+.3f,.16f),.4f,stone,Surface.Masonry));
        for(int side=-1;side<=1;side+=2){
            R(K3Beam(s,$"Jamb {side}",new(0,side*half,.2f),new(0,side*half,spring),.34f,stone,Surface.Masonry),.03f);
            R(s.Add($"Capital {side}",Shape.BevelBlock,new(0,side*half,spring),.46f,.46f,stone,Surface.Masonry),.05f);
            for(int k=0;k<6;k++)
                R(s.Limb($"Arch {side}/{k}",Ogive(side,k/6f),Ogive(side,(k+1)/6f),.3f,stone,Surface.Masonry),.06f+.03f*k).Segments=8;
            R(s.Limb($"Tracery {side}",new(0,side*.45f,spring-.05f),new(0,0,spring+.55f),.1f,stone,Surface.Masonry),.2f);
        }
        R(s.Limb("Mullion",new(0,0,.3f),new(0,0,spring+.55f),.12f,stone,Surface.Masonry),.08f);
        var oculus=R(s.Add("Oculus",Shape.Torus,new(0,0,spring+.95f),.74f,.74f,stone,Surface.Masonry,new(0,90,0)),.12f);
        oculus.Thickness=.2f;oculus.Segments=16;
        R(s.Ovoid("Keystone",Ogive(1,1)+SZ*.08f,SZ,.34f,.44f,stone,Surface.Masonry),.24f);
        var panes=new List<Piece>();
        float[] rows=[.32f,.86f,1.42f,1.98f,2.55f];
        for(int side=-1;side<=1;side+=2)
            for(int k=0;k<4;k++){
                float lo=rows[k],hi=rows[k+1],w=k==3?.56f:half-.2f;
                var at=new Vector3(0,side*(.1f+w*.5f),(lo+hi)*.5f);
                var tint=glass[(k*2+(side+1)/2+k/2)%glass.Length];
                var pane=R(K3Card(s,$"Pane {side}/{k}",at,SY,SZ,w,hi-lo-.05f,tint,Surface.Plain),.16f+.03f*k);
                pane.Alpha=.66f;pane.FadeIn=.2f;panes.Add(pane);
                var lit=R(K3Card(s,$"Pane light {side}/{k}",at-SX*.03f,SY,SZ,w,hi-lo-.05f,tint.Lerp(light,.3f),Surface.Plain,.55f),.45f);
                lit.FadeIn=Math.Max(.1f,land-.6f);panes.Add(lit);
                if(k<3)R(s.Limb($"Came {side}/{k}",new(0,side*.08f,hi),new(0,side*(half-.14f),hi),.05f,came,Surface.Runestone),.14f);
            }
        var rosette=R(K3Card(s,"Rose pane",new(0,0,spring+.95f),SY,SZ,.6f,.6f,glass[3],Surface.Stud),.2f);
        rosette.Alpha=.75f;panes.Add(rosette);
        // Every pane goes at once when the cry breaks the glass.
        foreach(var sheet in panes){sheet.EndAtDuration=true;sheet.Duration=land-sheet.StartAt;sheet.FadeOut=.03f;}
        R(s.Light("Moonlight",new(.3f,0,2.2f),4.6f,main,Surface.Corona,.6f),.3f).FadeIn=.4f;
        float back=(c.Centre-spot).Length();
        for(int k=0;k<3;k++){
            var wail=s.Add($"Wail {k}",Shape.Torus,new(-.2f,0,2),1.2f,1.2f,k==1?light:main,Surface.Plain,new(0,90,0),.6f);
            wail.Thickness=.05f;wail.Segments=28;
            Brief(wail,land-.14f+.07f*k,.5f,.5f);wail.GrowTo=2.4f+.4f*k;wail.Travel=-SX*(back+1.6f);wail.Lavish=k==2;
        }
        Brief(s.Light("Shatter",new(-.1f,0,2.1f),6.5f,light,Surface.Starburst,1),land-.03f,.4f,.3f);
        for(int i=0;i<18;i++){
            float y=-.8f+1.6f*((i*7)%18)/17f,z=.5f+2.8f*((i*5)%18)/17f;
            var shard=s.Add($"Shard {i}",Shape.FacetedBlade,default,.16f+.05f*(i%3),.4f+.1f*(i%4),glass[i%glass.Length],Surface.Plain,new(i*37,i*53,i*19));
            Arc(shard,new(-.1f,y,z),new(-(back*.5f+back*.9f*((i*11)%18)/17f),y*2.4f,.15f),.8f+.5f*(i%3),8);
            Brief(shard,land+.01f*(i%5),.5f+.05f*(i%4));shard.SwingDegrees=320+40*(i%3);shard.FadeOut=.08f;shard.Lavish=i%3==2;
            if(i%3!=0)continue;
            var glint=s.Light($"Shard glint {i}",default,.6f,light,Surface.Starburst,.9f);
            glint.Path.AddRange(shard.Path);Brief(glint,shard.StartAt,shard.Duration);glint.FlashEvery=.12f;glint.FlashOn=.06f;glint.Lavish=true;
        }
        s.Lasts(land+1.34f);

        foreach(int m in c.Marks){
            var hush=c.Stage(hit,Places[m],Heading(lane));
            // The mark hangs before the mouth, on the caster's side, clear of the name plate overhead.
            float lips=Math.Max(bodies[m],1.2f)*.74f;
            var seal=hush.Add("Silence ring",Shape.Torus,new(-.55f,0,lips),.62f,.62f,light,Surface.Plain,new(0,90,0),.85f);
            seal.Thickness=.1f;seal.Segments=20;Brief(seal,.02f,.85f,.4f);
            for(int k=-1;k<=1;k+=2)
                Brief(hush.Limb($"Silence bar {k}",new(-.58f,-.2f,lips-.2f*k),new(-.58f,.2f,lips+.2f*k),.07f,light,Surface.Plain,.9f),.06f,.8f,.5f);
            Brief(hush.Light("Hush",new(-.5f,0,lips),1.8f,main,Surface.Smoke,.5f),.02f,.8f,.6f);
            Brief(hush.Light("Cut",new(0,0,1.1f),2.2f,light,Surface.Starburst,.8f),0,.24f,.3f);
            Brief(hush.Floor("Still",new(0,0,.1f),2.8f,main,Surface.Wave,.7f),.03f,.45f,.2f).Lavish=true;
            hush.Lasts(.95f);
        }
        Quake(c,born+.36f,.04f,.2f);
        var spark=Sparks(c,c.Centre,hit);
        Flash(spark,c.Pal,Up*1.4f,0,.4f,4);
        return hit-.1f;
    }

    // ── Drumbeat · palm ──────────────────────────────────────────────────────
    // A tall palm climbs out of the ground beside the enemy line and leans over
    // it. As the silverback pounds the floor the palm rocks, and a coconut
    // drops on every foe on the hit and another a moment later.
    float SculptJungleSilverback(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bole=Rgb(.5f,.4f,.27f),band=Rgb(.32f,.25f,.16f),frond=Rgb(.24f,.5f,.2f),husk=Rgb(.36f,.24f,.13f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1),land=hit-born;
        c.Beats(formed:born+.48f,act:hit-.26f,settle:hit+.25f,end:hit+1.4f);
        var root=K3End(c,1.1f,1.5f);
        var lean=c.Centre-root;
        lean.Y=0;
        float yaw=Heading(lean),over=Math.Min(lean.Length()*.8f,3.2f);
        var s=c.Stage(born,root,yaw);
        Ground(s,Vector3.Zero,2.6f,main,light,false,land+1.36f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*5.7f,Vector3.Zero,Vector3.Zero,-SZ*5.9f]);
        rise.PathAt.AddRange([.03f,.42f,land+.66f,land+1.02f]);
        // The whole palm rocks about its foot when the silverback pounds the ground.
        var sway=On(s.Hub("Sway",default),rise);
        sway.Hinge=SY;
        sway.Turn.AddRange([(0,0),(land-.26f,0),(land-.18f,-7),(land-.08f,6),(land,-5),(land+.12f,4),(land+.22f,-3),(land+.4f,0)]);
        Piece R(Piece part,float late=0){On(part,sway);part.StartAt=late;return part;}
        const int rings=8;
        const float crownHigh=4.3f;
        Vector3 Stem(int index){float f=index/(float)rings;return new Vector3(over*MathF.Pow(f,1.7f),0,crownHigh*f);}
        for(int k=0;k<rings;k++){
            Vector3 a=Stem(k),b=Stem(k+1);
            float girth=.56f-.028f*k;
            R(s.Limb($"Trunk {k}",a,b,girth,bole,Surface.Bark),.02f*k);
            var hoop=R(s.Add($"Ring {k}",Shape.Torus,b,girth*1.04f,girth*1.04f,band,Surface.Bark,Aim(b-a)),.02f*k);
            hoop.Thickness=.16f;hoop.Segments=12;hoop.Lavish=k%2==1;
        }
        R(s.Ovoid("Bole",new(0,0,.2f),SZ,.9f,.6f,band,Surface.Bark));
        var crown=Stem(rings);
        R(s.Ovoid("Crown heart",crown,SZ,.5f,.6f,band,Surface.Bark),.16f);
        for(int i=0;i<9;i++){
            float a=i*MathF.Tau/9+.2f,rest=42+14*(i%3);
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            // Each frond droops from the crown and tosses when the palm is shaken.
            var hinge=R(s.Hub($"Frond hinge {i}",crown),.18f+.02f*i);
            hinge.Hinge=tangent;
            hinge.Turn.AddRange([(0,rest-30),(.16f,rest),(land-.46f,rest),(land-.38f,rest+12),(land-.28f,rest-9),(land-.18f,rest+8),(land-.04f,rest-5),(land+.2f,rest)]);
            On(s.Limb($"Rib {i}",crown,crown+SZ*1.9f,.06f,frond*.7f,Surface.Bark),hinge);
            On(K3Card(s,$"Frond {i}",crown+SZ*1.05f,tangent,SZ,.8f,2,frond,Surface.Leaf),hinge);
            On(K3Card(s,$"Frond blade {i}",crown+SZ*1.05f,radial,SZ,.5f,1.9f,frond*.85f,Surface.Leaf),hinge).Lavish=true;
        }
        for(int k=0;k<5;k++){
            float a=k*MathF.Tau/5;
            var nut=R(s.Ovoid($"Nut {k}",crown+new Vector3(.26f*MathF.Cos(a),.26f*MathF.Sin(a),-.3f),SZ,.34f,.4f,husk,Surface.Bark),.2f);
            // Three of the cluster let go when the palm is shaken.
            if(k<3){nut.EndAtDuration=true;nut.Duration=land-.26f-nut.StartAt;nut.FadeOut=0;}
        }
        s.Lasts(land+1.38f);

        // The falling nuts, in the world's own axes.
        var top=W(K3Out(root,yaw,1,crown-SZ*.3f));
        var air=c.Stage(born,Vector3.Zero);
        int n=0;
        foreach(int m in c.Marks){
            var skull=W(Places[m])+SZ*Math.Max(bodies[m]*.9f,1.2f);
            var floor=W(Places[m]);
            for(int wave=0;wave<2;wave++){
                float strike=land+.2f*wave;
                const float fall=.26f;
                var start=top+new Vector3(.3f*MathF.Cos(n*2.1f+wave),.3f*MathF.Sin(n*2.1f+wave),0);
                var away=floor+new Vector3(1.1f*MathF.Cos(n*1.7f+wave*2.4f),1.1f*MathF.Sin(n*1.7f+wave*2.4f),.2f);
                var coconut=air.Hub($"Coconut {m}/{wave}",start);
                // It falls faster as it goes, cracks on the head and bounces away.
                for(int k=0;k<=5;k++){float f=k/5f;coconut.Path.Add(start.Lerp(skull,f*f));coconut.PathAt.Add(fall*f);}
                for(int k=1;k<=6;k++){float f=k/6f;coconut.Path.Add(skull.Lerp(away,f)+SZ*(4*f*(1-f)*.9f));coconut.PathAt.Add(fall+.42f*f);}
                coconut.StartAt=strike-fall;coconut.Duration=fall+.5f;coconut.EndAtDuration=true;coconut.SwingDegrees=420;
                var shell=On(air.Ovoid($"Husk {m}/{wave}",start,SZ,.4f,.46f,husk,Surface.Bark),coconut);
                shell.EndAtDuration=true;shell.Duration=fall+.5f;shell.FadeOut=.08f;
                var pit=On(air.Ovoid($"Husk eye {m}/{wave}",start+new Vector3(.14f,0,.12f),SX,.12f,.06f,Rgb(.14f,.09f,.06f),Surface.Runestone),coconut);
                pit.EndAtDuration=true;pit.Duration=fall+.5f;pit.FadeOut=.08f;pit.Lavish=true;
                Brief(air.Light($"Crack {m}/{wave}",skull,2.6f-.5f*wave,light,Surface.Starburst,.95f),strike-.02f,.24f,.3f);
                for(int k=0;k<3;k++){
                    float a=k*2.1f+n;
                    var milk=air.Add($"Milk {m}/{wave}/{k}",Shape.Sphere,default,.13f,.17f,Rgb(.95f,.95f,.9f),Surface.Plasma,default,.9f);
                    Arc(milk,skull,skull+new Vector3(.7f*MathF.Cos(a),.7f*MathF.Sin(a),-.5f),.5f,6);
                    Brief(milk,strike+.01f*k,.36f);milk.Lavish=k>0;
                }
            }
            Brief(air.Floor($"Thud {m}",floor+SZ*.1f,2.8f,main,Surface.Wave,.8f),land,.45f,.2f);
            var dust=air.Light($"Thud dust {m}",floor+SZ*.4f,2,K3Dust,Surface.Smoke,.45f);
            Brief(dust,land+.03f,.7f,.5f);dust.Travel=SZ*.6f;dust.Lavish=true;
            n++;
        }
        air.Lasts(land+1.15f);
        Quake(c,hit-.26f,.07f,.3f);
        var spark=Sparks(c,c.Centre,hit);
        Flash(spark,c.Pal,Up*1.2f,0,.4f,5);
        Scatter(spark,c.Pal,Up*.8f,0,.8f,30,true);
        return hit;
    }

    // ── Three currents · hydra ───────────────────────────────────────────────
    // Three finned necks rise swaying out of a pool before the caster. They
    // rear back, then lunge with their jaws wide and each spits a stream of
    // brine that arcs across the lane and rimes the foe it lands on.
    float SculptBrineHydra(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color hide=Rgb(.16f,.44f,.46f),under=Rgb(.62f,.78f,.7f),fin=Rgb(.1f,.28f,.34f),eyeGold=Rgb(1,.8f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),land=hit-born,spit=land-.3f;
        c.Beats(formed:born+.62f,act:hit-.3f,settle:hit+.1f,end:hit+1.35f);
        var lane=c.Line.LengthSquared()>.01f?c.Line.Normalized():c.Facing;
        var pool=K3Spot(c.Source,lane,2.5f,1.7f);
        float yaw=Heading(lane);
        const float size=1.25f;
        var s=c.Stage(born,pool,yaw,size);
        Ground(s,Vector3.Zero,3.8f,main,light,true,land+1.32f);
        var mouths=new Vector3[3];
        (float X,float Z)[] curve=[(0,0),(-.14f,.6f),(-.3f,1.2f),(-.32f,1.75f),(-.18f,2.25f),(.12f,2.62f),(.5f,2.82f)];
        for(int i=-1;i<=1;i++){
            var foot=new Vector3(-.25f*Math.Abs(i),i*.95f,0);
            float late=.08f*(i+1),phase=i*1.7f;
            var neck=s.Hub($"Neck {i}",foot);
            neck.Path.AddRange([foot-SZ*3.5f,foot,foot,foot-SZ*3.7f]);
            neck.PathAt.AddRange([.03f+late,.4f+late,land+.55f,land+.95f]);
            // Each neck rears back, then lunges as it spits, and never quite stops swaying.
            neck.Hinge=SY;
            neck.Turn.AddRange([(0,0),(.4f+late,0),(spit-.12f,-16),(spit+.04f,22),(land+.2f,10),(land+.5f,0)]);
            neck.Animate=(piece,time)=>piece.Node.Basis=new Basis(SX,.1f*MathF.Sin(time*3.1f+phase))*piece.Node.Basis;
            Piece R(Piece part){On(part,neck);return part;}
            for(int k=0;k<curve.Length-1;k++){
                var a=foot+new Vector3(curve[k].X,0,curve[k].Z);
                var b=foot+new Vector3(curve[k+1].X,0,curve[k+1].Z);
                float girth=.66f-.055f*k;
                var along=(b-a).Normalized();
                var front=new Vector3(along.Z,0,-along.X);
                R(s.Limb($"Neck {i}/{k}",a,b,girth,hide,Surface.Plasma));
                R(s.Ovoid($"Coil {i}/{k}",b,SZ,girth*.98f,girth*.98f,hide,Surface.Plasma)).Lavish=i!=0&&k%2==1;
                // Pale plates down the throat and a fin on each bend of the back.
                R(s.Ovoid($"Throat {i}/{k}",(a+b)*.5f+front*(girth*.3f),along,girth*.62f,(b-a).Length()*1.1f,under,Surface.Ivory)).Lavish=i!=0;
                if(k==0)continue;
                var spine=R(s.Limb($"Fin {i}/{k}",a-front*(girth*.36f),a-front*(girth*.36f+.34f)+SZ*.16f,.22f,fin,Surface.Runestone,kind:Shape.Cone));
                spine.Segments=5;spine.Lavish=i!=0&&k%2==0;
            }
            var top=foot+new Vector3(.5f,0,2.82f);
            R(s.Ovoid($"Skull {i}",top+new Vector3(.3f,0,.06f),new Vector3(1,0,-.18f),.62f,1,hide,Surface.Plasma));
            R(s.Limb($"Snout {i}",top+new Vector3(.5f,0,.06f),top+new Vector3(1.15f,0,-.1f),.4f,hide,Surface.Plasma));
            R(s.Ovoid($"Nostril ridge {i}",top+new Vector3(1.14f,0,-.06f),SX,.3f,.26f,fin,Surface.Runestone));
            var jaw=R(s.Hub($"Jaw {i}",top+new Vector3(.34f,0,-.14f)));
            jaw.Hinge=SY;jaw.Turn.AddRange([(0,3),(spit-.14f,3),(spit-.02f,30),(land+.12f,30),(land+.3f,3)]);
            On(s.Limb($"Lower jaw {i}",top+new Vector3(.36f,0,-.16f),top+new Vector3(1.05f,0,-.3f),.3f,under,Surface.Ivory),jaw);
            for(int side=-1;side<=1;side+=2){
                R(s.Limb($"Fang {i}/{side}",top+new Vector3(.98f,side*.12f,-.12f),top+new Vector3(1,side*.12f,-.36f),.09f,Bone,Surface.Ivory,kind:Shape.Cone));
                On(s.Limb($"Tooth {i}/{side}",top+new Vector3(.9f,side*.1f,-.26f),top+new Vector3(.92f,side*.1f,-.08f),.07f,Bone,Surface.Ivory,kind:Shape.Cone),jaw).Lavish=true;
                R(s.Light($"Eye {i}/{side}",top+new Vector3(.52f,side*.26f,.2f),.4f,eyeGold,Surface.Spark,1));
                // A webbed frill behind each cheek and a horn over each eye.
                R(K3Card(s,$"Frill {i}/{side}",top+new Vector3(.02f,side*.44f,.12f),new Vector3(-.5f,side*.86f,0),SZ,.7f,.8f,fin,Surface.Feather)).Lavish=i!=0;
                R(s.Limb($"Horn {i}/{side}",top+new Vector3(.3f,side*.2f,.34f),top+new Vector3(-.12f,side*.3f,.72f),.14f,Bone,Surface.Ivory,kind:Shape.Cone)).Segments=6;
            }
            var brine=R(s.Light($"Brine glow {i}",top+new Vector3(.9f,0,-.2f),1.4f,light,Surface.Corona,.7f));
            brine.StartAt=spit-.16f;brine.FadeIn=.12f;
            // Where the mouth is at the top of the lunge, in the world.
            mouths[i+1]=K3Out(pool,yaw,size,top+new Vector3(1.95f,0,-1));
        }
        s.Lasts(land+1.34f);

        var air=c.Stage(born,Vector3.Zero);
        int n=0;
        foreach(int m in c.Marks){
            var mouth=W(mouths[n%3]);
            var floor=W(Places[m]);
            var chest=floor+SZ*1.1f;
            for(int k=0;k<5;k++){
                var glob=air.Add($"Brine {m}/{k}",Shape.Sphere,mouth,.34f-.03f*k,.5f-.04f*k,k==0?light:main,Surface.Plasma,default,.9f);
                Arc(glob,mouth,chest,1.3f,10);
                Brief(glob,spit+.03f*k,.3f);glob.FadeOut=.05f;glob.Lavish=k>2;
            }
            var lead=air.Light($"Brine light {m}",mouth,1.3f,light,Surface.Spark,.9f);
            Arc(lead,mouth,chest,1.3f,10);
            Brief(lead,spit,.3f);lead.FadeOut=.05f;
            Brief(air.Light($"Rime burst {m}",chest,2.8f,light,Surface.Starburst,.95f),land-.02f,.28f,.3f);
            Brief(air.Floor($"Rime ring {m}",floor+SZ*.1f,3.2f,main,Surface.Wave,.85f),land,.5f,.2f);
            Brief(air.Floor($"Hoarfrost {m}",floor+SZ*.07f,2.8f,light,Surface.Fracture,.8f),land,1,.5f);
            for(int k=0;k<5;k++){
                float a=k*MathF.Tau/5+n;
                var seat=floor+new Vector3(.6f*MathF.Cos(a),.6f*MathF.Sin(a),0);
                var ice=air.Limb($"Ice {m}/{k}",seat,seat+new Vector3(.2f*MathF.Cos(a),.2f*MathF.Sin(a),.55f+.16f*(k%3)),.26f,Rgb(.76f,.9f,.96f),Surface.Runestone,kind:Shape.Cone);
                ice.Segments=6;ice.StartAt=land+.03f*k;ice.Duration=.12f;ice.GrowFrom=.1f;ice.Lavish=k>2;
            }
            var mist=air.Light($"Brine mist {m}",floor+SZ*.7f,2.4f,Rgb(.8f,.92f,1),Surface.Smoke,.45f);
            Brief(mist,land+.04f,.8f,.5f);mist.Travel=SZ*.7f;mist.Lavish=true;
            n++;
        }
        air.Lasts(land+1.28f);
        Quake(c,born+.05f,.05f,.3f);
        var spark=Sparks(c,c.Centre,hit);
        Flash(spark,c.Pal,Up,0,.4f,4);
        Scatter(spark,c.Pal,Up*.6f,0,.8f,26);
        return hit-.25f;
    }

    // ── Root wall · roots ────────────────────────────────────────────────────
    // A rift tears along the back of the enemy line and a thick root heaves out
    // behind each foe, arching forward over its head. On the hit every root
    // lashes down, then all of them drag back under the ground.
    float SculptTreant(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bark=Rgb(.3f,.22f,.14f),pale=Rgb(.46f,.36f,.24f),moss=Rgb(.3f,.44f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),land=hit-born;
        c.Beats(formed:born+.52f,act:hit-.14f,settle:hit+.1f,end:hit+1.35f);
        var lane=c.Line.LengthSquared()>.01f?c.Line.Normalized():c.Facing;
        // The rift runs the length of the line, just behind it.
        var rift=c.Stage(born,c.Centre+lane*1.3f,Heading(K3Rank(c)));
        float span=c.Spread*1.05f;
        var scar=K3Card(rift,"Torn earth",new(0,0,.05f),SX,SY,span*2.1f,2.2f,Rgb(.03f,.02f,.01f),Surface.Veil);
        scar.FadeIn=.12f;
        var crack=K3Card(rift,"Rift",new(0,0,.09f),SX,SY,span*2,1.8f,main,Surface.Fracture,.85f);
        crack.FadeIn=.12f;crack.GrowFrom=.3f;crack.Duration=.3f;
        Brief(K3Card(rift,"Fresh rift",new(0,0,.1f),SX,SY,span*2,1.8f,light,Surface.Fracture,1),0,.7f,.4f);
        for(int i=0;i<6;i++){
            var dust=rift.Light($"Rift dust {i}",new(-span+2*span*i/5f,0,.4f),2,K3Dust,Surface.Smoke,.45f);
            Brief(dust,.04f*i,.9f,.5f);dust.Travel=SZ*.8f;dust.Lavish=i%2==1;
        }
        rift.Lasts(land+1.34f);

        int n=0;
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies[m]/2.1f,1,1.5f),late=.05f*n;
            // Roots lean a little to alternate sides so the row does not read as copies.
            int side=n%2==0?1:-1;
            var s=c.Stage(born,Places[m],Heading(lane),girth);
            var foot=new Vector3(1.25f,side*.22f,0);
            Ground(s,foot,1.9f,main,light,false,land+1.3f);
            var rise=s.Hub("Rise",foot);
            rise.Path.AddRange([foot-SZ*3.9f,foot,foot,foot-SZ*4.1f]);
            rise.PathAt.AddRange([.04f+late,.4f+late,land+.5f,land+.92f]);
            Vector3[] arch=[foot,foot+new Vector3(.15f,side*.1f,1),foot+new Vector3(-.1f,side*.04f,2),foot+new Vector3(-.7f,-side*.06f,2.75f),
                foot+new Vector3(-1.4f,-side*.12f,2.9f),foot+new Vector3(-1.9f,-side*.18f,2.5f),foot+new Vector3(-2.15f,-side*.22f,1.9f)];
            // The outer half is cocked back over the head and whips down on the hit.
            var lash=On(s.Hub("Lash",arch[3]),rise);
            lash.Hinge=SY;
            lash.Turn.AddRange([(0,24),(land-.14f,32),(land,-40),(land+.12f,-30),(land+.5f,12)]);
            for(int k=0;k<arch.Length-1;k++){
                float thick=.62f-.075f*k;
                bool tip=k==arch.Length-2;
                var carrier=k<3?rise:lash;
                var limb=On(s.Limb($"Root {k}",arch[k],arch[k+1],thick,k%2==0?bark:pale,Surface.Bark,kind:tip?Shape.Cone:Shape.Cylinder),carrier);
                limb.StartAt=.02f*k;
                if(!tip)On(s.Ovoid($"Burl {k}",arch[k+1],SZ,thick*.98f,thick*.98f,bark,Surface.Bark),k<2?rise:lash).StartAt=.02f*k;
                var mid=(arch[k]+arch[k+1])*.5f;
                for(int twig=-1;twig<=1;twig+=2){
                    var hair=On(s.Limb($"Rootlet {k}/{twig}",mid,mid+new Vector3(.1f,twig*(.34f+.05f*k),-.1f+.16f*(k%2)),.09f,pale,Surface.Bark,kind:Shape.Cone),carrier);
                    hair.StartAt=.03f*k;hair.Lavish=twig>0||n>2;
                }
                if(k<3)continue;
                var sap=On(s.Limb($"Sap {k}",arch[k],arch[k+1],thick+.08f,main,Surface.Plasma,.3f,tip?Shape.Cone:Shape.Cylinder),carrier);
                sap.StartAt=.3f;sap.FadeIn=.2f;sap.Lavish=n>2;
            }
            On(K3Card(s,"Moss",arch[2]+new Vector3(0,side*.3f,-.1f),SX,SZ,.5f,.7f,moss,Surface.Leaf),rise).Lavish=true;
            On(s.Light("Root tip",arch[^1],.8f,light,Surface.Spark,.8f),lash).StartAt=.4f;
            // Two short roots break the ground beside the big one.
            for(int stub=-1;stub<=1;stub+=2){
                var at=foot+new Vector3(.15f*side,stub*.75f,0);
                var knee=at+new Vector3(-.15f,stub*.2f,.6f);
                var lower=On(s.Limb($"Stub {stub}",at,knee,.3f,bark,Surface.Bark),rise);
                lower.StartAt=.1f;lower.Lavish=stub>0||n>1;
                var upper=On(s.Limb($"Stub tip {stub}",knee,knee+new Vector3(-.4f,stub*.1f,.3f),.2f,pale,Surface.Bark,kind:Shape.Cone),rise);
                upper.StartAt=.1f;upper.Lavish=stub>0||n>1;
            }
            Brief(s.Light("Lash flash",new(0,0,1.3f),2.8f,light,Surface.Starburst,.95f),land-.02f,.26f,.3f);
            Brief(s.Floor("Lash ring",new(0,0,.12f),3.2f,main,Surface.Wave,.85f),land,.45f,.2f).Lavish=n%2==1;
            Brief(s.Streak("Whip",new(.5f,0,3.1f),new(-.1f,0,1.2f),1.1f,main,.8f),land-.12f,.26f,.5f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+n;
                var chip=K3Beam(s,$"Bark chip {i}",default,new(.3f,0,0),.09f,pale);
                Arc(chip,new(0,0,1.2f),new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.6f,6);
                Brief(chip,land+.01f*i,.45f);chip.SwingDegrees=300;chip.Lavish=i>1;
            }
            s.Lasts(land+1.3f);
            n++;
        }
        Quake(c,born+.04f,.07f,.35f);
        var spark=Sparks(c,c.Centre,hit);
        Flash(spark,c.Pal,Up*1.2f,0,.4f,4);
        Scatter(spark,c.Pal,Up*.6f,0,.8f,30,true);
        return hit-.1f;
    }
}
