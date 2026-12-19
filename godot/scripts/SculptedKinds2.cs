using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Family-original signatures, second group. Each keeps its own colours and only
// its light takes the caster's palette. Times are 1x turn seconds.
//   Felhound Keeper    Doom             a black monolith opens a fel rune eye and dooms each foe
//   Dreadlord          Nightfall        candelabra ring the enemy and every flame goes out at once
//   Jungle Stalker     Moonstring       the Workshop's great bow looses three arrows of light
//   Thorn Satyr        Soul harvest     a scarecrow turns its head and crows burst from its coat
//   Sunscale Raptor    Stampede         a tar pit opens under the victim and three bubbles burst
//   Scarlet Inquisitor Purging flame    a censer is flung out on its chains and spills fire twice
//   Bristleback        Tusk charge      two great tusks cross through the floor and rock forward
//   Reef Crab          Tidal clamp      a standing wave breaks over the line and stiffens to ice
//   Stone Basilisk     Petrifying gaze  two beams sweep the line and stone closes on each foe
public partial class Valley
{
    static Sculptor[] Kinds2Table()=>[
        new("kind:14","monolith",(v,c)=>v.SculptFelhoundKeeper(c),.1f),
        new("kind:15","candelabra",(v,c)=>v.SculptDreadlord(c),.08f),
        new("kind:18","bow",(v,c)=>v.SculptJungleStalker(c),.14f),
        new("kind:20","scarecrow",(v,c)=>v.SculptThornSatyr(c),.08f),
        new("kind:21","tar pit",(v,c)=>v.SculptSunscaleRaptor(c),.16f,CastMode.Close),
        new("kind:23","censer",(v,c)=>v.SculptScarletInquisitor(c),.22f),
        new("kind:24","tusks",(v,c)=>v.SculptBristleback(c),.18f,CastMode.Close),
        new("kind:25","wave",(v,c)=>v.SculptReefCrab(c),.2f),
        new("kind:26","statue",(v,c)=>v.SculptStoneBasilisk(c),.14f)];

    // Euler for a part whose own X runs along one direction and whose own Z runs along another.
    static Vector3 K2Pose(Vector3 along,Vector3 up)
    {
        var x=along.Normalized();
        var z=up-up.Dot(x)*x;
        if(z.LengthSquared()<.0001f){z=MathF.Abs(x.Z)>.9f?SX:SZ;z-=z.Dot(x)*x;}
        z=z.Normalized();
        var y=z.Cross(x);
        return new Vector3(MathF.Atan2(y.Z,z.Z),-MathF.Asin(Math.Clamp(x.Z,-1,1)),MathF.Atan2(x.Y,x.X))*(180/MathF.PI);
    }
    // A square-hewn block between two points.
    static Piece K2Beam(Sculpt s,string name,Vector3 a,Vector3 b,float section,Color tint,Surface surface=Surface.Runestone)
    {
        var d=b-a;
        return s.Add(name,Shape.BevelBlock,(a+b)*.5f,d.Length(),section,tint,surface,K2Pose(d,MathF.Abs(d.Normalized().Z)>.9f?SX:SZ));
    }
    // A flat card. Its width runs across and the top of its artwork points up.
    static Piece K2Card(Sculpt s,string name,Vector3 centre,Vector3 across,Vector3 up,float w,float h,Color tint,Surface surface,float? glow=null,Shape kind=Shape.Rect)
        =>s.Add(name,kind,centre,w,h,tint,surface,K2Pose(across,up),glow);
    // Axes for a part authored one unit long on its own Z, so that it spans the whole of a vector.
    static Basis K2Aimed(Vector3 span)
    {
        float reach=Math.Max(.001f,span.Length());
        var z=span/reach;
        var x=(MathF.Abs(z.Z)>.9f?SX:SZ).Cross(z).Normalized();
        return new Basis(x,z.Cross(x),z*reach);
    }
    // Level unit vector from the caster to its targets, or the way the caster faces when they stand together.
    static Vector3 K2Dir(Casting c)
    {
        var d=new Vector3(c.Line.X,0,c.Line.Z);
        return d.LengthSquared()<.25f?c.Facing.Normalized():d.Normalized();
    }
    // The first spot near a point that keeps clear of every unit.
    Vector3 K2Clear(Vector3 near,Vector3 lean,float room)
    {
        var side=Vector3.Up.Cross(lean).Normalized();
        Vector3[] tries=[Vector3.Zero,lean*1.1f,side*1.2f,-side*1.2f,-lean*1.1f,lean*1.9f,side*2,-side*2,-lean*1.9f,lean*2.7f];
        foreach(var step in tries){
            var at=near+step;
            if(Places.Values.All(spot=>new Vector3(spot.X-at.X,0,spot.Z-at.Z).Length()>=room))return at;
        }
        return near+lean*2.7f;
    }

    // ── Felhound Keeper · Doom · monolith ────────────────────────────────────
    // A black standing stone climbs out of cracked ground behind the enemy line.
    // The rune eye carved in its face fills with fel light through the hold. At
    // the hit a doom sigil stamps under each foe and a green flame gutters over it.
    float SculptFelhoundKeeper(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.1f,.1f,.13f),seam=Rgb(.17f,.18f,.2f),fel=Rgb(.4f,1,.22f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),up=hit-born;
        c.Beats(formed:born+.55f,act:hit-.12f,settle:hit+.1f,end:hit+1.2f);
        var dir=K2Dir(c);
        var seat=K2Clear(c.Centre+dir*(c.Spread*.7f+.9f),dir,1.3f);
        const float size=1.1f;
        // The carved face looks back across the line toward the caster.
        var s=c.Stage(born,seat,Heading(-dir),size);
        Ground(s,Vector3.Zero,3.2f,main,light,false,up+1.3f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*4.9f,Vector3.Zero,Vector3.Zero,-SZ*5.1f]);
        rise.PathAt.AddRange([.05f,.46f,up+.62f,up+.98f]);
        Piece R(Piece p,float late=0){On(p,rise);p.StartAt=late;return p;}
        R(K2Beam(s,"Plinth",new(0,0,.04f),new(0,0,.42f),2.1f,seam));
        R(K2Beam(s,"Footing",new(0,0,.36f),new(0,0,.72f),1.62f,stone),.02f);
        R(K2Beam(s,"Shaft",new(0,0,.6f),new(0,0,3.2f),1.26f,stone),.04f);
        R(K2Beam(s,"Shoulder",new(0,0,3.05f),new(0,0,3.72f),1.06f,stone),.06f);
        var crown=R(s.Limb("Crown",new(0,0,3.68f),new(0,0,4.25f),1.22f,stone,Surface.Runestone,kind:Shape.Cone),.08f);
        crown.Segments=6;
        for(int i=0;i<2;i++)
            R(K2Beam(s,$"Band {i}",new(0,0,1.02f+1.72f*i),new(0,0,1.16f+1.72f*i),1.38f-.2f*i,seam),.05f+.03f*i);
        for(int k=0;k<4;k++){
            float a=k*MathF.Tau/4+MathF.Tau/8;
            var lean=R(K2Beam(s,$"Buttress {k}",new(1.02f*MathF.Cos(a),1.02f*MathF.Sin(a),.3f),new(.62f*MathF.Cos(a),.62f*MathF.Sin(a),1.3f),.34f,seam),.1f+.02f*k);
            lean.Lavish=k%2==1;
        }
        for(int k=0;k<3;k++){
            float a=k*2.1f+.9f;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var skull=radial*.86f+SZ*.6f;
            R(s.Ovoid($"Skull {k}",skull,radial,.34f,.42f,Bone,Surface.Ivory),.2f+.04f*k);
            R(K2Beam(s,$"Jaw {k}",skull+radial*.1f-SZ*.16f,skull+radial*.26f-SZ*.16f,.16f,Bone,Surface.Ivory),.2f+.04f*k).Lavish=k==2;
            var socket=R(s.Light($"Skull light {k}",skull+radial*.2f+SZ*.04f,.3f,fel,Surface.Spark,.9f),.62f+.06f*k);
            socket.FadeIn=.2f;socket.Lavish=k==2;
        }
        // The rune eye: a dark socket, an iris that fills with light, glyphs above and below.
        var face=new Vector3(.66f,0,2.15f);
        R(K2Card(s,"Socket",face,SY,SZ,1.5f,1.5f,Rgb(.01f,.02f,.01f),Surface.Stud,null,Shape.Disc),.3f);
        var eye=R(K2Card(s,"Rune eye",face+SX*.03f,SY,SZ,1.25f,1.25f,fel,Surface.Iris,.95f,Shape.Disc),.5f);
        eye.FadeIn=Math.Max(.2f,up-.62f);
        eye.Sizes.AddRange([(0,1),(up-.62f,1),(up-.5f,1.38f),(up-.2f,1)]);
        for(int i=0;i<2;i++){
            var glyph=R(K2Card(s,$"Glyph {i}",new(.66f,0,3.02f-1.78f*i),SY,SZ,.62f,.62f,fel,Surface.ThunderSigil,.7f),.56f+.08f*i);
            glyph.FadeIn=.3f;
        }
        for(int k=0;k<4;k++){
            float ex=k<2?.64f:-.64f,ey=k%2==0?.64f:-.64f;
            var vein=R(s.Limb($"Vein {k}",new(ex,ey,.75f),new(ex*.84f,ey*.84f,3.7f),.07f,fel,Surface.Plasma,.7f),.55f+.06f*k);
            vein.FadeIn=.3f;vein.Lavish=k%2==1;
        }
        var halo=R(s.Light("Eye halo",face+SX*.2f,2.3f,fel,Surface.Corona,.6f),.7f);
        halo.FadeIn=.4f;
        R(s.Light("Fel fog",new(0,0,.9f),3.4f,fel,Surface.Smoke,.3f),.4f).FadeIn=.3f;
        Brief(s.Light("Doom",face+SX*.3f,4.6f,Colors.White.Lerp(fel,.5f),Surface.Starburst,1),up-.03f,.34f,.3f);
        s.Lasts(up+1.3f);

        // The sentence falls on every foe: a line from the eye, a sigil stamped under it, a guttering flame.
        var doom=c.Stage(hit,Vector3.Zero);
        var eyeAt=W(seat-dir*(.7f*size)+Vector3.Up*(2.15f*size));
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            float head=bodies.GetValueOrDefault(m,2)+.35f;
            Brief(doom.Streak($"Sentence {m}",eyeAt,foot+SZ*(head*.6f),.5f,fel,.85f),-.05f,.3f,.5f);
            var stain=doom.Floor($"Pall {m}",foot+SZ*.05f,3,Rgb(.01f,.03f,.01f),Surface.Veil,.75f);
            stain.Blend=Blend.Alpha;stain.FadeIn=.06f;
            var sigil=doom.Floor($"Doom sigil {m}",foot+SZ*.09f,3.1f,main,Surface.Sundial,.95f);
            sigil.GrowFrom=1.6f;sigil.Duration=.12f;sigil.FadeIn=.05f;sigil.SpinDegreesPerSecond=-30;
            Brief(doom.Light($"Stamp {m}",foot+SZ*.5f,3,light,Surface.Starburst,.95f),0,.26f,.3f);
            Brief(doom.Floor($"Stamp ring {m}",foot+SZ*.12f,3.8f,main,Surface.Wave,.85f),0,.45f,.2f).Lavish=true;
            var flame=doom.Light($"Doom flame {m}",foot+SZ*head,1.1f,fel,Surface.Flame,.95f);
            flame.StartAt=.06f;flame.FadeIn=.1f;flame.FlashEvery=.17f;flame.FlashOn=.12f;
            var ember=doom.Light($"Doom ember {m}",foot+SZ*(head-.1f),.6f,Colors.White.Lerp(fel,.5f),Surface.Spark,.9f);
            ember.StartAt=.06f;
        }
        doom.Lasts(1.1f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.4f,4);
        Quake(c,born+.06f,.05f,.4f);
        return hit-.2f;
    }

    // ── Dreadlord · Nightfall · candelabra ───────────────────────────────────
    // Four tall iron candelabra climb out of the floor around the enemy line and
    // their candles catch. At the hit every flame snuffs on the same instant,
    // smoke trails up and a dark veil drops over the line.
    float SculptDreadlord(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.13f,.12f,.15f),wax=Rgb(.82f,.78f,.66f),candle=Rgb(1,.78f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),up=hit-born;
        c.Beats(formed:born+.62f,act:hit-.1f,settle:hit+.1f,end:hit+1.2f);
        const int count=4;
        float ring=c.Spread*.92f;
        for(int n=0;n<count;n++){
            float around=n*MathF.Tau/count+.6f;
            var outward=new Vector3(MathF.Cos(around),0,MathF.Sin(around));
            var seat=K2Clear(c.Centre+outward*ring,outward,1.1f);
            var s=c.Stage(born+.05f*n,seat,Heading(-outward),1.08f);
            // Each stage starts a little later, so the snuff is measured back from the shared hit.
            float snuff=up-.05f*n;
            Ground(s,Vector3.Zero,1.5f,main,light,false,snuff+1.25f);
            var rise=s.Hub("Rise",default);
            rise.Path.AddRange([-SZ*4.2f,Vector3.Zero,Vector3.Zero,-SZ*4.4f]);
            rise.PathAt.AddRange([.04f,.4f,snuff+.6f,snuff+.95f]);
            Piece R(Piece p,float late=0){On(p,rise);p.StartAt=late;return p;}
            R(s.Add("Foot",Shape.Cylinder,new(0,0,.1f),1,.14f,iron,Surface.Runestone)).Segments=14;
            for(int k=0;k<3;k++){
                float a=k*MathF.Tau/3+.5f;
                R(s.Limb($"Claw {k}",new(.34f*MathF.Cos(a),.34f*MathF.Sin(a),.16f),new(.66f*MathF.Cos(a),.66f*MathF.Sin(a),.03f),.13f,iron,Surface.Runestone,kind:Shape.Cone),.02f*k);
            }
            R(s.Limb("Stem",new(0,0,.12f),new(0,0,2.55f),.13f,iron,Surface.Runestone),.03f);
            float[] knops=[.62f,1.45f,2.3f];
            for(int k=0;k<knops.Length;k++)
                R(s.Ovoid($"Knop {k}",new(0,0,knops[k]),SZ,k==1?.26f:.33f,k==1?.34f:.27f,iron,Surface.Runestone),.05f+.03f*k);
            for(int k=0;k<2;k++){
                var hoop=R(s.Add($"Drip ring {k}",Shape.Torus,new(0,0,1+.95f*k),.3f,.3f,iron,Surface.Runestone),.08f+.03f*k);
                hoop.Thickness=.3f;hoop.Segments=12;hoop.Lavish=k==1;
            }
            for(int side=-1;side<=1;side++){
                Vector3 cup;
                float len=side==0?.62f:.5f,lit=.5f+.07f*(side+1);
                if(side==0){
                    R(s.Limb("Spire",new(0,0,2.5f),new(0,0,3.02f),.11f,iron,Surface.Runestone),.1f);
                    cup=new(0,0,3.02f);
                }else{
                    Vector3[] arm=[new(0,0,2.25f),new(0,side*.42f,2.1f),new(0,side*.78f,2.36f),new(0,side*.78f,2.76f)];
                    for(int j=1;j<arm.Length;j++)
                        R(s.Limb($"Arm {side}/{j}",arm[j-1],arm[j],.1f,iron,Surface.Runestone),.1f+.03f*j);
                    var scroll=R(s.Add($"Scroll {side}",Shape.Torus,new(0,side*.3f,2.36f),.3f,.3f,iron,Surface.Runestone,new(0,90,0)),.14f);
                    scroll.Thickness=.22f;scroll.Segments=12;scroll.Lavish=true;
                    cup=arm[^1];
                }
                var pan=R(s.Add($"Pan {side}",Shape.Cone,cup+SZ*.06f,.42f,.2f,iron,Surface.Runestone,new(180,0,0)),.16f);
                pan.Segments=12;
                var wick=cup+SZ*(.12f+len);
                R(s.Limb($"Candle {side}",cup+SZ*.1f,wick,.15f,wax,Surface.Ivory),.18f);
                R(s.Ovoid($"Drip {side}",cup+new Vector3(.07f,0,.1f+len*.6f),SZ,.07f,.2f,wax,Surface.Ivory),.2f).Lavish=true;
                // The flame burns until the shared instant and is gone inside a frame or two.
                var flame=R(s.Light($"Flame {side}",wick+SZ*.26f,.62f,candle,Surface.Flame,.95f),lit);
                flame.FadeIn=.12f;flame.EndAtDuration=true;flame.Duration=Math.Max(.05f,snuff-lit);flame.FadeOut=.04f;
                float beat=side*1.7f+n;
                flame.Animate=(part,time)=>part.Node.Scale*=1+.12f*MathF.Sin(time*21+beat);
                var glow=R(s.Light($"Candle glow {side}",wick+SZ*.2f,1.3f,candle,Surface.Spark,.5f),lit);
                glow.FadeIn=.12f;glow.EndAtDuration=true;glow.Duration=Math.Max(.05f,snuff-lit);glow.FadeOut=.04f;glow.Lavish=side!=0;
                var puff=s.Light($"Smoke {side}",wick+SZ*.3f,.8f,Rgb(.55f,.55f,.6f),Surface.Smoke,.6f);
                puff.Blend=Blend.Alpha;Brief(puff,snuff,.85f,.5f);puff.Travel=new Vector3(.2f,0,1.3f);
                Brief(s.Light($"Dying wick {side}",wick+SZ*.05f,.34f,Rgb(1,.3f,.1f),Surface.Spark,.9f),snuff,.3f).Lavish=side!=0;
            }
            var halo=R(s.Light("Candlelight",new(0,0,3.1f),2.6f,candle,Surface.Corona,.45f),.7f);
            halo.FadeIn=.2f;halo.EndAtDuration=true;halo.Duration=Math.Max(.05f,snuff-.7f);halo.FadeOut=.04f;
            s.Lasts(snuff+1.25f);
        }

        // Nightfall itself: a dark stain spreads and a pall sinks onto the line.
        var night=c.Stage(hit,c.Centre,0,c.Spread/3f);
        var dusk=night.Floor("Nightfall",new(0,0,.06f),8,Rgb(.01f,.01f,.03f),Surface.Veil,.85f);
        dusk.Blend=Blend.Alpha;dusk.FadeIn=.12f;dusk.GrowFrom=.5f;dusk.Duration=.3f;
        Brief(night.Floor("Hush ring",new(0,0,.1f),8.6f,main,Surface.Wave,.8f),0,.6f,.15f);
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.3f;
            var pall=night.Light($"Pall {i}",new(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),3.4f),4.4f,Rgb(.03f,.02f,.06f),Surface.Smoke,.8f);
            pall.Blend=Blend.Alpha;Brief(pall,.03f*i,.95f,.8f);pall.Travel=-SZ*2.2f;pall.Lavish=i%2==1;
        }
        night.Lasts(1.1f);
        foreach(int m in c.Marks){
            var hush=c.Stage(hit,Places[m]);
            float head=bodies.GetValueOrDefault(m,2)*.85f;
            var gag=hush.Light("Gag",new(0,0,head),1.5f,Rgb(.02f,.01f,.05f),Surface.Veil,.85f);
            gag.Blend=Blend.Alpha;Brief(gag,.02f,.95f,.5f);
            Brief(hush.Floor("Hush",new(0,0,.1f),2.8f,main,Surface.Wave,.8f),0,.45f,.2f);
            // The last light on each foe shrinks out.
            var last=Brief(hush.Light("Last light",new(0,0,head),1.6f,light,Surface.Starburst,.8f),0,.22f,1.5f);
            last.GrowTo=.3f;
            var murk=hush.Light("Murk",new(0,0,.6f),2.2f,main,Surface.Smoke,.4f);
            Brief(murk,.05f,.8f,.6f);murk.Travel=SZ*.6f;murk.Lavish=true;
            hush.Lasts(1);
        }
        return hit-.15f;
    }

    // ── Jungle Stalker · Moonstring · bow ────────────────────────────────────
    // The Workshop's Moonstring. A great bow of moonwood forms above and behind
    // the stalker, aimed at the victim. It draws and looses from the tip three
    // times, one arrow of light for each hit.
    float SculptJungleStalker(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color wood=Rgb(.6f,.86f,.72f),gold=Rgb(1,.63f,.23f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),loose=hit-.16f-born;
        c.Beats(formed:born+.55f,act:hit-.16f,settle:hit+.46f,end:hit+1.15f);
        int victim=c.Marks[0];
        var dir=K2Dir(c);
        const float size=.62f,tipAt=2.4f,fly=.16f;
        var hold=c.Source-dir*.8f+Vector3.Up*2.9f;
        var mark=Places[victim]+Vector3.Up*Math.Min(1.3f,bodies.GetValueOrDefault(victim,2)*.6f);
        var aim=mark-hold;
        float flat=Math.Max(.01f,new Vector3(aim.X,0,aim.Z).Length());

        // Moonlight pools on the ground under the bow.
        var pool=c.Stage(born,c.Source-dir*.6f);
        var shade=pool.Floor("Bow shadow",new(0,0,.04f),3.6f,Rgb(.02f,.03f,.05f),Surface.Veil,.6f);
        shade.Blend=Blend.Alpha;shade.FadeIn=.2f;
        var glade=pool.Floor("Moon pool",new(0,0,.05f),3.4f,main*.6f,Surface.Stud,.45f);
        glade.FadeIn=.2f;glade.GrowFrom=.3f;glade.Duration=.3f;
        var moonRing=pool.Floor("Moon ring",new(0,0,.07f),3.9f,light,Surface.Corona,.75f);
        moonRing.FadeIn=.2f;moonRing.SpinDegreesPerSecond=35;
        pool.Lasts(loose+.9f);

        // The bow stands in the plane of the shot: forward is the arrow, up and down are its limbs.
        var bow=c.Stage(born,hold,Heading(aim),size);
        bow.Rotation=new(0,Heading(aim),MathF.Atan2(aim.Y,flat));
        Vector3[] curve=[new(.36f,0,0),new(.54f,0,.62f),new(.37f,0,1.26f),new(-.15f,0,1.89f),new(-.98f,0,2.41f),new(-.81f,0,2.85f)];
        for(int side=-1;side<=1;side+=2){
            Vector3 Flip(Vector3 v)=>v with{Z=side*v.Z};
            for(int j=1;j<curve.Length;j++){
                var a=Flip(curve[j-1]);
                var b=Flip(curve[j]);
                float width=.32f-.042f*j,late=.04f*j;
                Late(bow.Limb($"Moonwood {side}/{j}",a,b,width,wood,Surface.Runestone),late).FadeIn=.12f;
                Late(bow.Limb($"Silver thread {side}/{j}",a,b,width+.022f,main,Surface.Runestone,.69f),late).FadeIn=.12f;
                Late(bow.Ovoid($"Knot {side}/{j}",b,SZ,width+.07f,width+.07f,gold,Surface.Runestone),late).FadeIn=.12f;
                if(j<4){
                    var wing=b+new Vector3(.38f,0,.54f*side);
                    Late(bow.Limb($"Wing {side}/{j}",a,wing,width,wood,Surface.Runestone,.88f,Shape.Cone),late+.05f).FadeIn=.12f;
                    Late(bow.Light($"Starlight {side}/{j}",wing,.82f,light,Surface.Starburst,.98f),late+.08f).Lavish=j==2;
                }
            }
            Late(bow.Light($"Pole star {side}",Flip(curve[5]),1.3f,light,Surface.Starburst,1),.3f).FadeIn=.15f;
        }
        var heart=bow.Light("Lunar heart",curve[0],2.4f,main,Surface.Corona,.82f);
        heart.FadeIn=.3f;
        bow.Add("Heartstone",Shape.Sphere,curve[0],.56f,.66f,wood,Surface.Plasma,default,1).FadeIn=.2f;
        var nock=new Vector3(-1.85f,0,0);
        var tip=SX*tipAt;
        var upper=curve[4];
        var lower=curve[4] with{Z=-curve[4].Z};
        var gather=bow.Light("Gather",tip,2.25f,main,Surface.Smoke,.6f);
        gather.StartAt=.4f;gather.FadeIn=.2f;gather.Sparks=(light,30,2,1.4f);
        for(int shot=0;shot<3;shot++){
            float release=loose+.2f*shot,draw=shot==0?.5f:release-.1f,quick=shot==0?.1f:.02f;
            // Drawn: the string runs back to the nock and an arrow of light lies on it.
            foreach(var (name,end) in new[]{("Silk up",upper),("Silk down",lower)}){
                var silk=bow.Limb($"{name} {shot}",nock,end,.038f,light,Surface.Runestone,1);
                Brief(silk,draw,release-draw);silk.FadeOut=.03f;silk.FadeIn=quick;
            }
            var ray=bow.Limb($"Moonbeam {shot}",nock,tip,.11f,wood,Surface.Runestone,1);
            var point=bow.Limb($"Star point {shot}",tip-SX*.55f,tip,.48f,light,Surface.Runestone,1,Shape.Cone);
            foreach(var piece in new[]{ray,point}){Brief(piece,draw,release-draw);piece.FadeOut=.028f;piece.FadeIn=quick;}
            // Loosed: the string snaps straight between the limb tips.
            var slack=bow.Limb($"Released silk {shot}",upper,lower,.036f,light,Surface.Runestone,1);
            if(shot<2){Brief(slack,release,.1f);slack.FadeOut=.02f;}
            else{slack.StartAt=release;slack.FadeIn=.03f;}
            var flash=Brief(bow.Light($"Release {shot}",tip,3.9f,light,Surface.Starburst,1),release-.05f,.3f,.18f);
            flash.FadeIn=.05f;
        }
        bow.Lasts(loose+.92f);

        // The arrows fly straight from the tip to the victim, in world axes.
        var flight=c.Stage(born,Vector3.Zero);
        var from=W(hold+aim.Normalized()*(tipAt*size));
        var to=W(mark);
        var along=(to-from).Normalized();
        for(int shot=0;shot<3;shot++){
            var arrow=flight.Hub($"Arrow {shot}",from);
            arrow.Path.AddRange([from,to]);arrow.PathAt.AddRange([0,fly]);
            arrow.StartAt=loose+.2f*shot;arrow.Duration=fly;arrow.EndAtDuration=true;
            Piece A(Piece p){On(p,arrow);p.EndAtDuration=true;p.Duration=fly;p.FadeOut=0;return p;}
            A(flight.Limb($"Shaft {shot}",from-along*1.7f,from,.1f,wood,Surface.Runestone,1));
            A(flight.Limb($"Head {shot}",from-along*.1f,from+along*.5f,.34f,light,Surface.Runestone,1,Shape.Cone));
            A(flight.Streak($"Trail {shot}",from-along*3.2f,from,.6f,main,.85f));
            A(flight.Light($"Arrow star {shot}",from,1.2f,light,Surface.Starburst,.95f));
        }
        flight.Lasts(loose+1.1f);

        // Each arrow lands on its own beat.
        float chest=mark.Y-Places[victim].Y;
        for(int shot=0;shot<3;shot++){
            var strike=c.Stage(hit+.2f*shot,Places[victim],Heading(c.Line));
            if(shot==0){
                var stain=strike.Floor("Moon stain",new(0,0,.05f),2.6f,Rgb(.02f,.03f,.05f),Surface.Veil,.6f);
                stain.Blend=Blend.Alpha;stain.FadeIn=.06f;
            }
            Brief(strike.Light($"Pierce {shot}",new(0,0,chest),2.8f-.2f*shot,Colors.White.Lerp(light,.4f),Surface.Starburst,1),-.02f,.24f,.3f);
            Brief(strike.Floor($"Moon ring {shot}",new(0,0,.1f),3,main,Surface.Wave,.85f),0,.42f,.2f).Lavish=shot==1;
            // The arrow stands in the wound for a moment.
            var stub=strike.Limb($"Stub {shot}",new(-.95f,.12f*(shot-1),chest+.22f),new(0,0,chest),.09f,wood,Surface.Runestone,1);
            Brief(stub,0,.3f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+shot;
                var sliver=strike.Add($"Sliver {shot}/{i}",Shape.FacetedBlade,default,.12f,.4f,wood,Surface.Runestone,new(i*50,40,i*70));
                Arc(sliver,new(0,0,chest),new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.15f),.6f,6);
                Brief(sliver,.01f*i,.42f);sliver.SwingDegrees=280;sliver.Lavish=i>0;
            }
            strike.Lasts(.6f);
        }
        var fx=Sparks(c,Places[victim],hit);
        Flash(fx,c.Pal,Up*1.1f,0,.35f,3);
        return hit-.16f;
    }

    // ── Thorn Satyr · Soul harvest · scarecrow ───────────────────────────────
    // A straw scarecrow on a crossed stake climbs up amid the enemy line. Its
    // sack head sways, then snaps round at the hit. Crows of shadow burst from
    // its coat at every foe and a rot settles where they land.
    float SculptThornSatyr(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color pole=Rgb(.36f,.27f,.17f),sack=Rgb(.7f,.6f,.4f),coat=Rgb(.26f,.2f,.2f),straw=Rgb(.85f,.7f,.32f),felt=Rgb(.14f,.11f,.12f),crow=Rgb(.04f,.03f,.07f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),up=hit-born;
        c.Beats(formed:born+.52f,act:hit-.14f,settle:hit+.12f,end:hit+1.2f);
        var dir=K2Dir(c);
        var seat=K2Clear(c.Centre,dir,1.25f);
        const float size=1.1f;
        var s=c.Stage(born,seat,Heading(-dir),size);
        Ground(s,Vector3.Zero,2.4f,main,light,false,up+1.3f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*4.6f,Vector3.Zero,Vector3.Zero,-SZ*4.8f]);
        rise.PathAt.AddRange([.05f,.45f,up+.62f,up+.98f]);
        Piece R(Piece p,float late=0){On(p,rise);p.StartAt=late;return p;}
        R(s.Limb("Stake",new(0,0,-.2f),new(0,0,3.05f),.15f,pole,Surface.Bark));
        R(K2Beam(s,"Crossbar",new(0,-1.3f,2.32f),new(0,1.3f,2.32f),.13f,pole,Surface.Bark),.03f);
        R(s.Limb("Lashing",new(.09f,-.12f,2.2f),new(.09f,.12f,2.44f),.07f,straw,Surface.Bark),.05f);
        R(s.Ovoid("Coat",new(0,0,1.85f),SZ,1,1.35f,coat,Surface.Bark),.06f);
        R(s.Ovoid("Straw belly",new(.14f,0,1.6f),SZ,.7f,.8f,straw,Surface.Bark),.08f);
        for(int k=0;k<5;k++){
            float a=k*MathF.Tau/5;
            var tuft=R(s.Limb($"Straw skirt {k}",new(.12f*MathF.Cos(a),.12f*MathF.Sin(a),1.15f),new(.36f*MathF.Cos(a),.36f*MathF.Sin(a),.68f),.12f,straw,Surface.Bark,kind:Shape.Cone),.1f+.02f*k);
            tuft.Lavish=k>2;
        }
        for(int side=-1;side<=1;side+=2){
            R(s.Limb($"Sleeve {side}",new(0,side*.3f,2.34f),new(0,side*1.08f,2.26f),.36f,coat,Surface.Bark),.08f);
            var wrist=new Vector3(0,side*1.05f,2.26f);
            for(int k=0;k<4;k++){
                var finger=R(s.Limb($"Straw hand {side}/{k}",wrist,wrist+new Vector3(.12f*(k-1.5f),side*.42f,.1f*(k-1.5f)-.05f),.08f,straw,Surface.Bark,kind:Shape.Cone),.12f+.02f*k);
                finger.Lavish=k==3;
            }
            // Ragged tails hang from the hem.
            for(int k=0;k<3;k++){
                float a=side*(.5f+.55f*k);
                var hem=new Vector3(.42f*MathF.Cos(a),.42f*MathF.Sin(a),1.05f);
                var rag=R(K2Card(s,$"Rag {side}/{k}",hem,new Vector3(-MathF.Sin(a),MathF.Cos(a),0),SZ,.46f,.9f,coat,Surface.Silk),.1f+.03f*k);
                rag.Lavish=k==2;
            }
        }
        var ruff=R(s.Add("Ruff",Shape.Torus,new(0,0,2.72f),.52f,.52f,straw,Surface.Bark),.1f);
        ruff.Thickness=.4f;ruff.Segments=12;
        // The head rides a joint in the neck. It sways through the hold and snaps round on the hit.
        var neck=R(s.Hub("Neck",new(0,0,2.75f)));
        neck.Hinge=SZ;
        neck.Turn.AddRange([(0,-14),(.5f,10),(up-.3f,-12),(up-.14f,-16),(up-.02f,172),(up+.06f,160),(up+.6f,160)]);
        Piece H(Piece p,float late=.12f){On(p,neck);p.StartAt=late;return p;}
        H(s.Ovoid("Sack head",new(0,0,3.08f),SZ,.74f,.82f,sack,Surface.Bark));
        H(s.Limb("Sack tie",new(0,0,2.72f),new(0,0,2.84f),.36f,pole,Surface.Bark));
        for(int side=-1;side<=1;side+=2){
            H(K2Card(s,$"Eye hole {side}",new(.37f,side*.16f,3.2f),SY,SZ,.3f,.3f,felt,Surface.Stud,null,Shape.Disc),.14f);
            H(s.Light($"Eye light {side}",new(.42f,side*.16f,3.2f),.5f,light,Surface.Spark,.95f),up-.12f).FadeIn=.08f;
        }
        for(int k=0;k<5;k++){
            // The stitched grin: a zigzag of dark thread.
            float y0=-.24f+.12f*k,z0=2.96f+(k%2==0?.04f:-.04f),z1=2.96f+(k%2==0?-.04f:.04f);
            H(s.Limb($"Stitch {k}",new(.36f,y0,z0),new(.36f,y0+.12f,z1),.035f,felt,Surface.Bark),.16f);
        }
        H(s.Limb("Nose",new(.34f,0,3.08f),new(.62f,0,3.04f),.11f,Rgb(.85f,.42f,.12f),Surface.Bark,kind:Shape.Cone),.16f);
        H(s.Add("Brim",Shape.Cylinder,new(0,0,3.44f),1.2f,.06f,felt,Surface.Runestone),.14f).Segments=16;
        H(s.Limb("Hat",new(0,0,3.44f),new(-.12f,.05f,4.02f),.66f,felt,Surface.Runestone,kind:Shape.Cone),.16f);
        var band=H(s.Add("Hat band",Shape.Torus,new(0,0,3.5f),.64f,.64f,straw,Surface.Bark),.18f);
        band.Thickness=.12f;band.Segments=14;
        // The coat bursts open on the hit.
        Brief(s.Light("Burst",new(.2f,0,1.9f),3.6f,light,Surface.Starburst,.95f),up-.02f,.28f,.3f);
        var gloom=s.Light("Gloom",new(0,0,1.9f),3,crow,Surface.Smoke,.7f);
        gloom.Blend=Blend.Alpha;Brief(gloom,up-.02f,.6f,.4f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.4f;
            var wisp=s.Limb($"Straw {i}",default,new(0,0,.34f),.06f,straw,Surface.Bark,kind:Shape.Cone);
            Arc(wisp,new(.2f*MathF.Cos(a),.2f*MathF.Sin(a),1.8f),new(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.1f),.9f,7);
            Brief(wisp,up+.01f*i,.6f);wisp.SwingDegrees=260;wisp.Lavish=i%2==1;
        }
        s.Lasts(up+1.3f);

        // Two crows for every foe, in world axes. The second of each pair is an extra.
        var flock=c.Stage(hit,Vector3.Zero);
        var chest=W(seat)+SZ*(1.9f*size);
        int bird=0;
        foreach(int m in c.Marks){
            var prey=W(Places[m])+SZ*(bodies.GetValueOrDefault(m,2)*.75f);
            for(int pair=0;pair<2;pair++,bird++){
                bool extra=pair==1;
                float wing=.26f+.05f*pair,gone=wing+.32f;
                var body=flock.Hub($"Crow {bird}",chest);
                Arc(body,chest,prey,.9f+.4f*pair,8);
                for(int k=0;k<=8;k++)body.PathAt.Add(wing*k/8f);
                body.Path.Add(prey+(prey-chest).Normalized()*2.2f+SZ*(1.6f+.5f*pair));body.PathAt.Add(gone);
                body.StartAt=.04f*pair;body.Duration=gone;body.EndAtDuration=true;body.Lavish=extra;
                body.Facing=Facing.Custom;
                body.Euler=new(0,0,Mathf.RadToDeg(MathF.Atan2(prey.Y-chest.Y,prey.X-chest.X)));
                Piece C(Piece p){On(p,body);p.EndAtDuration=true;p.Duration=gone;p.FadeOut=.08f;p.Lavish=extra;return p;}
                C(flock.Ovoid($"Crow body {bird}",chest,SX,.24f,.5f,crow,Surface.Runestone));
                C(flock.Limb($"Beak {bird}",chest+SX*.22f,chest+SX*.42f,.09f,Rgb(.5f,.4f,.2f),Surface.Runestone,kind:Shape.Cone));
                C(flock.Light($"Crow eye {bird}",chest+new Vector3(.2f,0,.06f),.22f,light,Surface.Spark,.9f));
                var wake=C(flock.Light($"Shadow wake {bird}",chest-SX*.3f,.9f,Rgb(.05f,.03f,.08f),Surface.Smoke,.6f));
                wake.Blend=Blend.Alpha;
                for(int side=-1;side<=1;side+=2){
                    // Each wing beats on a joint along the body.
                    var joint=C(flock.Hub($"Wing {bird}/{side}",chest+SY*(side*.08f)));
                    joint.Hinge=SX;
                    for(int q=0;q<9;q++)joint.Turn.Add((q*.07f,side*(q%2==0?48:-34)));
                    var feather=K2Card(flock,$"Feathers {bird}/{side}",chest+SY*(side*.36f),SX,SY*side,.34f,.6f,crow,Surface.Feather);
                    On(feather,joint);feather.EndAtDuration=true;feather.Duration=gone;feather.FadeOut=.08f;feather.Lavish=extra;
                }
            }
        }
        flock.Lasts(.8f);
        foreach(int m in c.Marks){
            var rot=c.Stage(hit,Places[m]);
            var blight=rot.Floor("Rot stain",new(0,0,.05f),3,Rgb(.03f,.04f,.01f),Surface.Veil,.75f);
            blight.Blend=Blend.Alpha;blight.FadeIn=.15f;
            var creep=rot.Floor("Rot",new(0,0,.08f),3,main,Surface.Web,.8f);
            creep.FadeIn=.2f;creep.GrowFrom=.3f;creep.Duration=.45f;creep.SpinDegreesPerSecond=14;
            Brief(rot.Light("Peck",new(0,0,1.1f),2.2f,light,Surface.Starburst,.85f),.22f,.24f,.3f);
            for(int i=0;i<3;i++){
                var fume=rot.Light($"Fume {i}",new(.4f*MathF.Cos(i*2.1f),.4f*MathF.Sin(i*2.1f),.5f+.3f*i),1.7f,main,Surface.Smoke,.5f);
                Brief(fume,.08f+.08f*i,.85f,.5f);fume.Travel=SZ*.7f;fume.Lavish=i==2;
            }
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.7f;
                var quill=K2Card(rot,$"Feather {i}",new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),1.9f),SX,SZ,.2f,.5f,crow,Surface.Feather);
                Brief(quill,.3f+.05f*i,.7f);quill.Travel=-SZ*1.3f;quill.SwingDegrees=140;quill.Lavish=i>1;
            }
            rot.Lasts(1.1f);
        }
        Quake(c,born+.06f,.04f,.3f);
        return hit-.14f;
    }

    // ── Sunscale Raptor · Stampede · tar pit ─────────────────────────────────
    // As the raptor closes, the floor under its victim breaks open on a pool of
    // tar ringed with old bones and a half-sunk skull. Three big bubbles swell
    // and burst in turn, one for each hit, and fling tar.
    float SculptSunscaleRaptor(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color tar=Rgb(.03f,.028f,.035f),old=Rgb(.74f,.68f,.54f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.8f),up=hit-born;
        c.Beats(formed:born+.4f,act:hit-.08f,settle:hit+.48f,end:hit+1.3f);
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies.GetValueOrDefault(m,2)/2.1f,1,1.4f);
            var s=c.Stage(born,Places[m],Heading(c.Line),girth);
            Ground(s,Vector3.Zero,3.1f,main,light,false,up+1.45f);
            var pool=s.Floor("Tar",new(0,0,.1f),4.4f,tar,Surface.Stud,.97f);
            pool.Blend=Blend.Alpha;pool.FadeIn=.12f;pool.GrowFrom=.15f;pool.Duration=.32f;
            var sheen=s.Floor("Sheen",new(0,0,.115f),3.6f,Rgb(.5f,.42f,.3f),Surface.Accretion,.35f);
            sheen.StartAt=.15f;sheen.FadeIn=.3f;sheen.SpinDegreesPerSecond=22;
            var gloss=s.Floor("Gloss",new(-.5f,.4f,.12f),1.6f,Colors.White,Surface.Spark,.3f);
            gloss.StartAt=.2f;gloss.FadeIn=.3f;
            // Old ribs lean out of the rim.
            for(int i=0;i<7;i++){
                float a=i*MathF.Tau/7+.3f;
                var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var foot=radial*1.55f;
                var knee=foot+radial*.28f+SZ*(.62f+.1f*(i%3));
                var rib=s.Limb($"Rib {i}",foot-SZ*.15f,knee,.15f,old,Surface.Ivory);
                var hook=s.Limb($"Rib tip {i}",knee,knee-radial*.45f+SZ*.3f,.12f,old,Surface.Ivory,kind:Shape.Cone);
                foreach(var bone in new[]{rib,hook}){Sculpt.Arrive(bone,-SZ*1.1f,.1f+.03f*i,.16f);bone.Lavish=i%3==2;}
            }
            for(int i=0;i<3;i++){
                float a=i*2.3f+1.4f;
                var lie=new Vector3(1.75f*MathF.Cos(a),1.75f*MathF.Sin(a),.12f);
                var turn=new Vector3(-MathF.Sin(a+.6f),MathF.Cos(a+.6f),0)*.42f;
                var shaft=s.Limb($"Long bone {i}",lie-turn,lie+turn,.11f,old,Surface.Ivory);
                var endA=s.Ovoid($"Bone end {i}/0",lie-turn,SZ,.2f,.17f,old,Surface.Ivory);
                var endB=s.Ovoid($"Bone end {i}/1",lie+turn,SZ,.2f,.17f,old,Surface.Ivory);
                foreach(var bone in new[]{shaft,endA,endB}){Sculpt.Arrive(bone,-SZ*.6f,.16f+.04f*i,.14f);bone.Lavish=i==2;}
            }
            // A horned skull lies half sunk at the edge, nose up.
            var at=new Vector3(-1.2f,-.75f,.22f);
            var skull=s.Hub("Skull",at);
            skull.Path.AddRange([at-SZ*.9f,at]);skull.PathAt.AddRange([.12f,.34f]);
            skull.Facing=Facing.Custom;skull.Euler=new(0,-22,35);
            Piece K(Piece p){On(p,skull);return p;}
            K(s.Ovoid("Braincase",at,SX,.74f,.9f,old,Surface.Ivory));
            K(s.Limb("Snout",at+SX*.3f,at+new Vector3(1.05f,0,-.06f),.46f,old,Surface.Ivory,kind:Shape.Cone));
            for(int side=-1;side<=1;side+=2){
                K(K2Card(s,$"Eye socket {side}",at+new Vector3(.2f,side*.38f,.14f),SX,SZ,.3f,.3f,tar,Surface.Stud,null,Shape.Disc));
                K(s.Limb($"Brow horn {side}",at+new Vector3(-.1f,side*.25f,.3f),at+new Vector3(-.5f,side*.42f,.62f),.14f,old,Surface.Ivory,kind:Shape.Cone));
            }
            for(int k=0;k<5;k++)
                K(s.Limb($"Fang {k}",at+new Vector3(.5f+.12f*k,0,-.12f),at+new Vector3(.52f+.12f*k,0,-.34f),.08f,old,Surface.Ivory,kind:Shape.Cone)).Lavish=k%2==1;
            // The pit simmers while it waits.
            for(int k=0;k<6;k++){
                float a=k*2.399963f;
                var small=s.Ovoid($"Simmer {k}",new(.6f*MathF.Cos(a)*(1+.2f*(k%3)),.6f*MathF.Sin(a)*(1+.2f*(k%3)),.12f),SZ,.26f,.2f,tar,Surface.Runestone);
                Brief(small,.26f+.1f*k,.16f,.2f);small.FadeOut=0;small.Lavish=k%2==1;
            }
            // Three bubbles, one for each hit.
            for(int n=0;n<3;n++){
                float a=n*2.1f+.5f,pop=up+.2f*n,swell=Math.Max(.05f,pop-.34f),big=.95f+.12f*n;
                var seat=new Vector3(.95f*MathF.Cos(a),.95f*MathF.Sin(a),.12f);
                var dome=s.Ovoid($"Bubble {n}",seat,SZ,big,big*.8f,tar,Surface.Runestone);
                var skin=s.Ovoid($"Bubble sheen {n}",seat,SZ,big*1.04f,big*.84f,main,Surface.Plasma,.3f);
                var spark=s.Light($"Bubble glint {n}",seat+new Vector3(-.15f,.1f,big*.3f),.4f,Colors.White,Surface.Spark,.8f);
                foreach(var piece in new[]{dome,skin,spark}){
                    piece.StartAt=swell;piece.Duration=pop-swell;piece.EndAtDuration=true;piece.FadeOut=0;piece.GrowFrom=.12f;
                }
                Brief(s.Light($"Pop {n}",seat+SZ*.5f,3-.2f*n,light,Surface.Starburst,.95f),pop-.02f,.24f,.3f);
                Brief(s.Floor($"Pop ring {n}",seat with{Z=.14f},3.4f,main,Surface.Wave,.85f),pop,.42f,.15f).Lavish=n>0;
                for(int i=0;i<6;i++){
                    float b=i*MathF.Tau/6+n,far=.9f+.35f*(i%3);
                    var gob=s.Add($"Gob {n}/{i}",Shape.Sphere,default,.2f+.05f*(i%3),.26f,tar,Surface.Runestone);
                    Arc(gob,seat+SZ*.3f,seat+new Vector3(far*MathF.Cos(b),far*MathF.Sin(b),-.05f),.9f+.3f*(i%3),7);
                    Brief(gob,pop+.01f*i,.42f+.05f*(i%3));gob.FadeOut=.05f;gob.Lavish=i>2;
                }
                // A rope of tar whips up at the victim and a splash darkens it.
                Brief(s.Limb($"Strand {n}",seat,new Vector3(seat.X*.25f,seat.Y*.25f,1.5f),.12f,tar,Surface.Runestone),pop,.22f,.3f);
                var splat=s.Light($"Splat {n}",new(seat.X*.2f,seat.Y*.2f,1+.2f*n),1.8f,tar,Surface.Veil,.7f);
                splat.Blend=Blend.Alpha;Brief(splat,pop,.4f,.6f);
            }
            s.Lasts(up+1.45f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.6f,0,.35f,3);
        Scatter(fx,c.Pal,Up*.3f,0,.6f,20,true);
        Quake(c,born+.02f,.04f,.2f);
        return hit;
    }

    // ── Scarlet Inquisitor · Purging flame · censer ──────────────────────────
    // A tripod with a tall crook climbs up beside the caster with a brass censer
    // smoking on three chains. The censer is flung out on its chains across the
    // enemy line and spills white-gold fire on the hit. Its back swing spills
    // the second.
    float SculptScarletInquisitor(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color brass=Rgb(.78f,.56f,.2f),dull=Rgb(.5f,.36f,.14f),iron=Rgb(.16f,.15f,.17f),fire=Rgb(1,.9f,.62f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),up=hit-born,fling=up-.4f;
        c.Beats(formed:born+.55f,act:hit-.4f,settle:hit+.28f,end:hit+1.25f);
        var dir=K2Dir(c);
        var seat=K2Clear(c.Source+dir*1.2f+Vector3.Up.Cross(dir)*1.5f,dir,1.15f);
        var toLine=c.Centre-seat;
        toLine.Y=0;
        float reach=Math.Max(2,toLine.Length());
        var aim=toLine.Normalized();
        var s=c.Stage(born,seat,Heading(aim));
        Ground(s,Vector3.Zero,2.2f,main,light,false,up+1.45f);
        var rise=s.Hub("Rise",default);
        rise.Path.AddRange([-SZ*4.7f,Vector3.Zero,Vector3.Zero,-SZ*4.9f]);
        rise.PathAt.AddRange([.04f,.42f,up+.82f,up+1.14f]);
        Piece R(Piece p,float late=0){On(p,rise);p.StartAt=late;return p;}
        var apex=new Vector3(0,0,3);
        for(int k=0;k<3;k++){
            float a=k*MathF.Tau/3+.5f;
            var foot=new Vector3(.78f*MathF.Cos(a),.78f*MathF.Sin(a),0);
            R(s.Limb($"Leg {k}",foot,apex,.13f,iron,Surface.Runestone),.02f*k);
            R(s.Ovoid($"Shoe {k}",foot+SZ*.06f,SZ,.26f,.14f,dull,Surface.Ivory),.02f*k);
        }
        var collar=R(s.Add("Collar",Shape.Torus,apex,.34f,.34f,brass,Surface.Ivory),.05f);
        collar.Thickness=.4f;collar.Segments=12;
        var spreader=R(s.Add("Spreader",Shape.Torus,new(0,0,1.3f),.9f,.9f,iron,Surface.Runestone),.06f);
        spreader.Thickness=.07f;spreader.Segments=18;
        Vector3[] crook=[apex,new(.18f,0,3.75f),new(.62f,0,4.2f),new(1.05f,0,4.22f),new(1.2f,0,3.98f)];
        for(int j=1;j<crook.Length;j++){
            R(s.Limb($"Crook {j}",crook[j-1],crook[j],.13f-.012f*j,iron,Surface.Runestone),.06f+.02f*j);
            R(s.Ovoid($"Crook knot {j}",crook[j],SZ,.16f,.16f,j==crook.Length-1?brass:iron,Surface.Ivory),.06f+.02f*j);
        }
        var hook=crook[^1];

        // The censer rides its own carrier: it rises with the stand, hangs, swings
        // back, flies out over the line, passes back over it and comes home.
        var rest=new Vector3(1.2f,0,2.05f);
        float far=reach+c.Spread*.55f;
        var censer=s.Hub("Censer",rest);
        censer.Path.AddRange([rest-SZ*4.7f,rest,rest,new(-.55f,0,2.5f),new(reach*.45f,0,1.35f),new(reach,0,1.75f),
            new(far,0,2.7f),new(reach,0,1.95f),new(reach*.4f,0,1.7f),rest,rest,rest-SZ*4.9f]);
        censer.PathAt.AddRange([.04f,.42f,fling-.2f,fling,fling+.24f,up,up+.1f,up+.2f,up+.44f,up+.72f,up+.82f,up+1.14f]);
        censer.Animate=(part,time)=>{if(time>.42f&&time<fling-.2f)part.Node.Position+=SX*(.12f*MathF.Sin(time*5));};
        Piece C(Piece p){On(p,censer);return p;}
        C(s.Ovoid("Bowl",rest,SZ,.92f,.66f,brass,Surface.Ivory));
        var footRing=C(s.Add("Foot ring",Shape.Torus,rest-SZ*.34f,.42f,.42f,dull,Surface.Ivory));
        footRing.Thickness=.3f;footRing.Segments=12;
        var girdle=C(s.Add("Girdle",Shape.Torus,rest,.94f,.94f,dull,Surface.Ivory));
        girdle.Thickness=.07f;girdle.Segments=20;
        C(s.Add("Lid",Shape.Cone,rest+SZ*.42f,.8f,.62f,brass,Surface.Ivory)).Segments=14;
        C(s.Ovoid("Finial",rest+SZ*.78f,SZ,.2f,.24f,dull,Surface.Ivory));
        for(int k=0;k<6;k++){
            float a=k*MathF.Tau/6;
            C(s.Light($"Vent {k}",rest+new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.36f),.26f,fire,Surface.Spark,.95f)).Lavish=k%2==1;
        }
        var coals=C(s.Light("Coals",rest+SZ*.1f,1.5f,fire,Surface.Corona,.6f));
        coals.Sparks=(fire,34,1.6f,1.3f);
        C(s.Light("Heat",rest,2.2f,light,Surface.Smoke,.3f));
        // Three chains run from the crook to the bowl and stretch as it flies.
        for(int k=0;k<3;k++){
            float a=k*MathF.Tau/3;
            var lug=new Vector3(.4f*MathF.Cos(a),.4f*MathF.Sin(a),.12f);
            var chain=s.Limb($"Chain {k}",hook,hook+SZ,.045f,iron,Surface.Runestone);
            chain.StartAt=.42f;chain.EndAtDuration=true;chain.Duration=up+.4f;chain.FadeOut=.05f;chain.Lavish=k==2;
            chain.Animate=(part,time)=>{
                part.Node.Position=hook;
                part.Node.Basis=K2Aimed(censer.Node.Position+lug-hook);
            };
        }
        // Incense hangs where the censer has been.
        Vector3 Swing(float when)
        {
            var path=censer.Path;
            var times=censer.PathAt;
            if(when<=times[0])return path[0];
            for(int i=1;i<path.Count;i++)
                if(when<times[i])return path[i-1].Lerp(path[i],(when-times[i-1])/Math.Max(.0001f,times[i]-times[i-1]));
            return path[^1];
        }
        for(int k=0;k<3;k++){
            var idle=s.Light($"Idle incense {k}",rest+SZ*.5f,1,Rgb(.8f,.78f,.74f),Surface.Smoke,.45f);
            idle.Blend=Blend.Alpha;Brief(idle,.5f+.16f*k,.7f,.5f);idle.Travel=new Vector3(.1f,0,.9f);idle.Lavish=k==1;
        }
        for(int k=0;k<11;k++){
            float when=fling-.15f+k*.085f;
            var puff=s.Light($"Incense {k}",Swing(when)+SZ*.3f,1.1f+.05f*k,Rgb(.8f,.78f,.74f),Surface.Smoke,.5f);
            puff.Blend=Blend.Alpha;Brief(puff,when,.75f,.5f);puff.Travel=SZ*.6f;puff.Lavish=k%2==1;
        }
        s.Lasts(up+1.45f);

        // The fire lies across the line. The second pass runs back the other way.
        var pyre=c.Stage(hit,c.Centre,Heading(aim),c.Spread/3.2f);
        pyre.Floor("Scorch",new(0,0,.05f),7.4f,Rgb(.04f,.02f,.01f),Surface.Veil,.85f).Blend=Blend.Alpha;
        Brief(pyre.Floor("Sheet",new(0,0,.09f),7.6f,fire,Surface.Stud,.55f),0,.7f,.3f);
        Late(pyre.Floor("Cinders",new(0,0,.1f),6.6f,main,Surface.Fracture,.9f),0).FadeIn=.06f;
        Brief(pyre.Floor("White cracks",new(0,0,.11f),6.6f,fire,Surface.Fracture,1),0,.55f);
        Brief(pyre.Floor("Purge",new(0,0,.15f),8.4f,main,Surface.Wave,.95f),0,.6f,.1f);
        Brief(pyre.Light("Spill",new(0,0,1),6,Colors.White.Lerp(fire,.5f),Surface.Starburst,1),-.02f,.36f,.3f);
        for(int pass=0;pass<2;pass++)
            for(int i=-3;i<=3;i++){
                int order=pass==0?i+3:3-i;
                var tongue=pyre.Light($"Flame {pass}/{i}",new(.5f*pass-.2f+.25f*(order%2),i*.95f,.9f+.25f*(order%3)),2.3f-.3f*pass,
                    (order+pass)%2==0?fire:light,Surface.Flame,.95f);
                Brief(tongue,.2f*pass+.022f*order,.62f-.1f*pass,.3f);tongue.Travel=SZ*.5f;tongue.Lavish=pass==1&&order%2==1;
            }
        Brief(pyre.Floor("Second purge",new(0,0,.17f),7,light,Surface.Wave,.85f),.2f,.5f,.12f);
        Brief(pyre.Light("Back swing",new(0,0,1),4.6f,fire,Surface.Starburst,.95f),.18f,.3f,.3f);
        var embers=pyre.Light("Embers",new(0,0,.6f),5,main,Surface.Smoke,.3f);
        embers.Sparks=(fire,44,2.4f,1.5f);Brief(embers,0,.9f);
        pyre.Lasts(1.2f);
        foreach(int m in c.Marks){
            var burn=c.Stage(hit,Places[m]);
            Brief(burn.Light("Scald",new(0,0,1.1f),2.6f,Colors.White.Lerp(fire,.5f),Surface.Starburst,.95f),-.02f,.26f,.3f);
            Brief(burn.Light("Scald again",new(0,0,1.1f),2.2f,light,Surface.Starburst,.9f),.18f,.24f,.3f);
            var lick=burn.Light("Lick",new(0,0,.8f),1.9f,fire,Surface.Flame,.95f);
            Brief(lick,0,.7f,.4f);lick.Travel=SZ*.4f;
            Brief(burn.Floor("Brand",new(0,0,.12f),2.8f,main,Surface.Wave,.85f),0,.45f,.2f).Lavish=true;
            for(int i=0;i<3;i++){
                var ash=burn.Light($"Ash {i}",new(.4f*MathF.Cos(i*2.1f),.4f*MathF.Sin(i*2.1f),1.2f),.5f,Rgb(.3f,.28f,.26f),Surface.Smoke,.6f);
                ash.Blend=Blend.Alpha;Brief(ash,.25f+.06f*i,.6f);ash.Travel=SZ*.9f;ash.Lavish=i>0;
            }
            burn.Lasts(.95f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,36);
        Quake(c,born+fling,.05f,.3f);
        Quake(c,hit+.2f,.1f,.25f);
        return born+fling;
    }

    // ── Bristleback · Tusk charge · tusks ────────────────────────────────────
    // As the boar closes, the floor swells and two great ringed tusks thrust up
    // through it, crossing over the victim on the hit. They rock forward twice
    // more for the second and third hits, then sink.
    float SculptBristleback(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ridge=Rgb(.42f,.31f,.22f),hair=Rgb(.2f,.15f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.7f),up=hit-born,thrust=up-.14f;
        c.Beats(formed:born+.34f,act:hit-.14f,settle:hit+.46f,end:hit+1.3f);
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies.GetValueOrDefault(m,2)/2.1f,1,1.45f);
            var s=c.Stage(born,Places[m],Heading(c.Line),girth);
            Ground(s,Vector3.Zero,3,main,light,false,up+1.45f);
            for(int side=-1;side<=1;side+=2){
                var root=new Vector3(-.9f,side*1.05f,0);
                // The floor swells over each tusk before it breaks through.
                var mound=s.Add($"Mound {side}",Shape.Cone,root+new Vector3(.15f,0,.2f),1.5f,.6f,main*.45f,Surface.Plasma);
                mound.Segments=7;Sprout(mound,Math.Max(0,thrust-.28f),.2f,.2f);
                // Up from below in a seventh of a second, then three rocks forward about the root.
                var hub=s.Hub($"Tusk {side}",root);
                hub.StartAt=thrust;
                hub.Path.AddRange([root-SZ*3.7f-SX*.5f,root,root,root-SZ*3.9f]);
                hub.PathAt.AddRange([0,.14f,.92f,1.2f]);
                hub.Hinge=SY;
                hub.Turn.AddRange([(0,-8),(.14f,6),(.24f,-2),(.34f,15),(.44f,3),(.54f,23),(.72f,9),(.92f,6)]);
                Vector3[] tusk=[new(-.9f,side*1.05f,-.3f),new(-.62f,side*1.28f,.9f),new(-.12f,side*1.08f,1.85f),
                    new(.42f,side*.56f,2.55f),new(.88f,-side*.12f,2.95f)];
                for(int j=1;j<tusk.Length;j++){
                    float width=.66f-.11f*j;
                    On(s.Limb($"Tusk {side}/{j}",tusk[j-1],tusk[j],width,Bone,Surface.Ivory,kind:j==4?Shape.Cone:Shape.Cylinder),hub);
                    if(j==4)continue;
                    On(s.Ovoid($"Knuckle {side}/{j}",tusk[j],SZ,width-.06f,width-.06f,Bone,Surface.Ivory),hub);
                    var band=On(s.Add($"Growth ring {side}/{j}",Shape.Torus,tusk[j-1].Lerp(tusk[j],.55f),width+.06f,width+.06f,ridge,Surface.Runestone,Aim(tusk[j]-tusk[j-1])),hub);
                    band.Thickness=.2f;band.Segments=14;
                }
                On(s.Limb($"Hot tip {side}",tusk[3],tusk[4],.3f,light,Surface.Plasma,.7f,Shape.Cone),hub);
                On(s.Light($"Point {side}",tusk[4],1.3f,light,Surface.Starburst,.95f),hub);
                Brief(s.Streak($"Rip {side}",new(-.8f,side*1.2f,.1f),new(.6f,side*.3f,3.2f),1.1f,side<0?main:light,.9f),thrust+.02f,.36f,.5f);
            }
            // A ridge of bristles stands up along the line of the charge.
            for(int i=0;i<7;i++){
                var at=new Vector3(-1.5f+.22f*i,i%2==0?.12f:-.12f,0);
                var quill=s.Limb($"Bristle {i}",at,at+new Vector3(-.18f,0,.55f+.12f*(i%3)),.13f,hair,Surface.Bark,kind:Shape.Cone);
                Sculpt.Arrive(quill,-SZ*.8f,thrust+.015f*i,.1f);quill.Lavish=i%2==1;
            }
            // Three beats where the tusks cross.
            var cross=new Vector3(.6f,0,2.3f);
            for(int n=0;n<3;n++){
                float beat=up+.2f*n;
                Brief(s.Light($"Gore {n}",cross,3.4f-.3f*n,n==0?Colors.White.Lerp(light,.5f):light,Surface.Starburst,1),beat-.02f,.26f,.3f);
                Brief(s.Floor($"Shock {n}",new(0,0,.15f),4.2f,main,Surface.Wave,.9f),beat,.45f,.15f).Lavish=n==1;
                Brief(s.Streak($"Gouge {n}",new(-1.2f,0,.4f+.5f*n),new(1.3f,0,1.5f+.5f*n),.9f,n%2==0?light:main,.9f),beat,.22f,.4f);
            }
            for(int i=0;i<8;i++){
                float a=i*2.4f,far=1.4f+.45f*(i%3);
                var clod=s.Add($"Clod {i}",Shape.Cone,default,.22f+.07f*(i%4),.5f+.2f*(i%3),main*.55f,Surface.Plasma,new(i*15,30,i*137));
                clod.Segments=6;
                var start=new Vector3(-.7f+.4f*MathF.Cos(a),.9f*MathF.Sin(a),.1f);
                Arc(clod,start,start+far*new Vector3(MathF.Cos(a),MathF.Sin(a),0),.7f+.3f*(i%4),8);
                Brief(clod,thrust+.03f*(i%4),.52f+.08f*(i%4));clod.SwingDegrees=230;clod.Lavish=i>4;
            }
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.4f;
                var dust=s.Light($"Dust {i}",new(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),.5f),2.3f,main.Lerp(Rgb(.62f,.52f,.45f),.72f),Surface.Smoke,.5f);
                Brief(dust,thrust+.04f*i,1,.5f);dust.Travel=SZ*1.1f;dust.Lavish=i%2==1;
            }
            s.Lasts(up+1.45f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.2f,0,.8f,30,true);
        Quake(c,born+.04f,.05f,.3f);
        Quake(c,hit+.2f,.09f,.2f);
        Quake(c,hit+.4f,.11f,.22f);
        return hit;
    }

    // ── Reef Crab · Tidal clamp · wave ───────────────────────────────────────
    // A standing wave swells up out of a pool behind the enemy line and hangs at
    // its crest. At the hit it breaks forward over the line, and for a moment
    // the water around each foe stiffens into jagged ice.
    float SculptReefCrab(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color deep=Rgb(.08f,.34f,.42f),mid=Rgb(.14f,.5f,.56f),crest=Rgb(.24f,.66f,.7f),foam=Rgb(.88f,.94f,.95f),ice=Rgb(.72f,.88f,.96f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),up=hit-born,fall=up-.16f;
        c.Beats(formed:born+.58f,act:hit-.16f,settle:hit+.1f,end:hit+1.25f);
        var dir=K2Dir(c);
        float size=Math.Clamp(c.Spread/3.2f,.9f,1.3f),back=c.Spread*.6f+1.1f;
        // It stands behind the line and breaks toward the caster's side, across the line.
        var s=c.Stage(born,c.Centre+dir*back,Heading(-dir),size);
        float line=back/size,run=line-.7f;
        Ground(s,Vector3.Zero,4.6f,main,light,true,up+1.4f);
        for(int i=-3;i<=3;i++){
            float y=i*.98f,late=.045f*Math.Abs(i),lean=.92f+.08f*((i+3)%3);
            int column=i;
            var foot=new Vector3(0,y,0);
            // Each column of water rises on its own carrier, bobs at the crest, then pitches over.
            var swell=s.Hub($"Swell {i}",foot);
            swell.Path.AddRange([foot-SZ*3.6f,foot,foot,new(run,y,-.9f)]);
            swell.PathAt.AddRange([late,.42f+late,fall,up]);
            swell.Hinge=SY;swell.Turn.AddRange([(0,-6),(.42f+late,-4),(fall,-10),(up,66)]);
            swell.Duration=up+.04f;swell.EndAtDuration=true;
            swell.Animate=(part,time)=>{if(time>.5f&&time<fall)part.Node.Position+=SZ*(.1f*MathF.Sin(time*4.2f+column));};
            Piece L(Piece p){On(p,swell);p.EndAtDuration=true;p.Duration=up+.04f;p.FadeOut=0;return p;}
            L(s.Ovoid($"Foot {i}",new(0,y,.75f),SZ,1.55f,1.7f,deep,Surface.Plasma));
            L(s.Ovoid($"Belly {i}",new(.32f,y,1.85f*lean),SZ,1.32f,1.5f,mid,Surface.Plasma));
            L(s.Ovoid($"Curl {i}",new(.92f,y,2.7f*lean),new(1,0,-.3f),1.05f,1.4f,crest,Surface.Plasma));
            L(s.Ovoid($"Lip {i}",new(1.5f,y,2.55f*lean),new(1,0,-.9f),.72f,1,crest,Surface.Plasma));
            L(s.Ovoid($"Foam {i}",new(1.78f,y+.2f,2.3f*lean),SZ,.5f,.42f,foam,Surface.Ivory));
            L(s.Ovoid($"Spume {i}",new(1.25f,y-.15f,3.02f*lean),SZ,.56f,.44f,foam,Surface.Ivory)).Lavish=i%2!=0;
            L(s.Light($"Deep light {i}",new(.5f,y,1.6f),2.2f,main,Surface.Smoke,.3f)).Lavish=i%2!=0;
        }
        for(int i=0;i<5;i++)
            Brief(s.Streak($"Fall {i}",new(1.2f,(i-2)*1.3f,2.9f),new(line,(i-2)*1.3f,.6f),.9f,i%2==0?light:foam,.8f),fall+.02f*i,.2f,.5f).Lavish=i%2==1;
        // The break: a ring across the floor, spray, and a flood under the line.
        Brief(s.Floor("Crash",new(line,0,.14f),9,main,Surface.Wave,.95f),up,.6f,.1f);
        Brief(s.Light("Break",new(line,0,1.1f),6.5f,Colors.White.Lerp(light,.4f),Surface.Starburst,1),up-.02f,.34f,.3f);
        var flood=s.Floor("Flood",new(line,0,.08f),7.4f,main*.5f,Surface.Stud,.5f);
        Brief(flood,up-.05f,1.2f,.3f);flood.FadeOut=.4f;
        for(int i=0;i<7;i++){
            var spray=s.Light($"Spray {i}",new(line-.6f+.3f*(i%3),(i-3)*.95f,.8f),2.4f,foam,Surface.Smoke,.55f);
            Brief(spray,up+.015f*i,.7f,.4f);spray.Travel=new Vector3(.8f,0,1.5f);spray.Lavish=i%2==1;
        }
        // The water stiffens: a pale sheet and white cracks under the line.
        var sheet=s.Floor("Ice sheet",new(line,0,.1f),7,ice,Surface.Stud,.5f);
        Brief(sheet,up+.05f,.85f);sheet.FadeIn=.08f;
        var rime=s.Floor("Rime",new(line,0,.12f),6.6f,Colors.White,Surface.Fracture,.9f);
        Brief(rime,up+.05f,.85f);rime.FadeIn=.08f;
        s.Lasts(up+1.4f);

        // A jagged shell of ice stands around each foe for half a second, swept the way the wave fell.
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies.GetValueOrDefault(m,2)/2,.9f,1.5f);
            var shell=c.Stage(hit+.04f,Places[m],Heading(-dir),girth);
            for(int i=0;i<7;i++){
                float a=i*MathF.Tau/7+.2f*m,tall=1.2f+.45f*(i%3),thick=.5f-.05f*(i%3);
                var foot=new Vector3(.72f*MathF.Cos(a),.72f*MathF.Sin(a),0);
                var peak=foot*.62f+SZ*tall+SX*.25f;
                var shard=shell.Limb($"Ice {i}",foot,peak,thick,ice,Surface.Runestone,kind:Shape.Cone);
                var gleam=shell.Limb($"Ice light {i}",foot,peak,thick+.06f,light,Surface.Plasma,.35f,Shape.Cone);
                gleam.Lavish=i%2==1;
                foreach(var piece in new[]{shard,gleam}){piece.Segments=6;piece.StartAt=.012f*i;piece.GrowFrom=.2f;piece.Duration=.08f;}
            }
            Brief(shell.Light("Freeze",new(0,0,1.1f),2.8f,Colors.White.Lerp(light,.4f),Surface.Starburst,.95f),-.02f,.26f,.3f);
            Brief(shell.Floor("Frost ring",new(0,0,.14f),3.2f,main,Surface.Wave,.85f),0,.42f,.2f).Lavish=true;
            // It cracks and the pieces drop.
            Brief(shell.Light("Crack",new(0,0,1.1f),2.2f,light,Surface.Starburst,.85f),.5f,.2f,.3f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.5f;
                var chip=shell.Add($"Ice chip {i}",Shape.FacetedBlade,default,.14f,.42f,ice,Surface.Runestone,new(i*50,40,i*70));
                Arc(chip,new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),1.1f),new(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.1f),.4f,6);
                Brief(chip,.5f+.01f*i,.42f);chip.SwingDegrees=240;chip.Lavish=i>2;
            }
            shell.Lasts(.62f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.5f,0,.8f,30);
        Quake(c,born+.1f,.05f,.45f);
        return hit-.2f;
    }

    // ── Stone Basilisk · Petrifying gaze · statue ────────────────────────────
    // Two green beams leave the basilisk's eyes and sweep the enemy line from
    // opposite ends. Around each foe grey staves of stone rise out of the floor
    // and wait a step off. On the hit they close into a rough statue with a bust
    // dropped on top. It stands, cracks and falls away.
    float SculptStoneBasilisk(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rock=Rgb(.5f,.5f,.47f),dark=Rgb(.36f,.36f,.35f),gaze=Rgb(.45f,1,.35f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),up=hit-born,shut=up-.14f,crack=up+.6f;
        c.Beats(formed:born+.5f,act:hit-.14f,settle:hit+.1f,end:hit+1.3f);
        var dir=K2Dir(c);
        var across=Vector3.Up.Cross(dir);

        // The gaze, in world axes. Each beam is re-aimed every frame.
        var stare=c.Stage(born,Vector3.Zero);
        var eyes=c.Source+dir*.5f+Vector3.Up*Math.Min(2.2f,bodies.GetValueOrDefault(c.Who.Id,2)*.8f);
        var from=W(c.Centre-across*(c.Spread*.85f)+Vector3.Up);
        var to=W(c.Centre+across*(c.Spread*.85f)+Vector3.Up);
        const float sweep=.3f;
        float done=up-.02f;
        for(int side=-1;side<=1;side+=2){
            var eye=W(eyes+across*(side*.22f));
            int lane=side;
            // The two beams cross the line from opposite ends.
            Vector3 Falls(float when)
            {
                float f=Math.Clamp((when-sweep)/Math.Max(.01f,done-sweep),0,1);
                f=f*f*(3-2*f);
                return lane<0?from.Lerp(to,f):to.Lerp(from,f);
            }
            var beam=stare.Limb($"Gaze {side}",eye,eye+SZ,.2f,gaze,Surface.Plasma,.85f);
            var core=stare.Limb($"Gaze core {side}",eye,eye+SZ,.07f,Colors.White.Lerp(gaze,.3f),Surface.Plain,.95f);
            var spot=stare.Light($"Gaze spot {side}",lane<0?from:to,1.6f,gaze,Surface.Starburst,.9f);
            foreach(var piece in new[]{beam,core,spot}){
                piece.StartAt=sweep;piece.Duration=done+.12f-sweep;piece.EndAtDuration=true;piece.FadeIn=.08f;piece.FadeOut=.1f;
            }
            beam.UvScroll=new(0,-1.4f);
            beam.Animate=core.Animate=(part,time)=>{part.Node.Position=eye;part.Node.Basis=K2Aimed(Falls(time+sweep)-eye);};
            spot.Animate=(part,time)=>part.Node.Position=Falls(time+sweep);
            var lid=stare.Light($"Eye {side}",eye,.7f,gaze,Surface.Iris,.95f);
            lid.StartAt=.12f;lid.FadeIn=.15f;lid.EndAtDuration=true;lid.Duration=done;
        }
        stare.Lasts(up+.2f);

        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies.GetValueOrDefault(m,2)/2,.9f,1.5f);
            var s=c.Stage(born,Places[m],Heading(c.Line),girth);
            Ground(s,Vector3.Zero,2.5f,main,light,false,crack+.7f);
            // Lower staves stand in a ring and upper ones lean in on them.
            for(int tier=0;tier<2;tier++){
                int count=tier==0?6:5;
                for(int i=0;i<count;i++){
                    float a=i*MathF.Tau/count+tier*.5f+.2f,late=.03f*i+.1f*tier,drop=crack+.02f*i;
                    float near=tier==0?.74f:.56f,wait=near+.62f,low=tier==0?0:1.12f,tall=tier==0?1.3f:1.05f;
                    var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                    var home=radial*near+SZ*low;
                    var open=radial*wait+SZ*low;
                    var hub=s.Hub($"Stave {tier}/{i}",home);
                    hub.Path.AddRange([open-SZ*(low+tall+.5f),open,open,home,home,radial*(wait+.9f)+SZ*(low*.4f-.3f)]);
                    hub.PathAt.AddRange([late,.34f+late,shut,up,drop,drop+.34f]);
                    hub.Duration=drop+.36f;hub.EndAtDuration=true;
                    // Positive turns about the tangent tip a stave outward.
                    hub.Hinge=new Vector3(-radial.Y,radial.X,0);
                    hub.Turn.AddRange([(0,0),(shut,0),(up,tier==0?0:-16),(drop,tier==0?0:-16),(drop+.34f,70)]);
                    var slab=On(K2Beam(s,$"Slab {tier}/{i}",home,home+SZ*tall,tier==0?.62f:.5f,(i+tier)%2==0?rock:dark),hub);
                    slab.EndAtDuration=true;slab.Duration=drop+.36f;slab.FadeOut=.08f;
                    var seam=On(s.Limb($"Seam {tier}/{i}",home+radial*.3f,home+radial*.3f+SZ*tall,.08f,gaze,Surface.Plasma,.6f),hub);
                    seam.StartAt=shut;seam.FadeIn=.1f;seam.EndAtDuration=true;seam.Duration=Math.Max(.05f,drop-shut);seam.Lavish=i%2==1;
                }
            }
            // The bust drops onto the shoulders as the staves close.
            var seatAt=new Vector3(0,0,2.05f);
            float held=crack-shut+.05f;
            var bust=s.Hub("Bust",seatAt);
            bust.StartAt=shut-.05f;
            bust.Path.AddRange([new(0,0,3.5f),seatAt,seatAt,new(.6f,0,.4f)]);
            bust.PathAt.AddRange([0,.19f,held,held+.36f]);
            bust.Duration=held+.38f;bust.EndAtDuration=true;
            bust.Hinge=SY;bust.Turn.AddRange([(0,0),(held,0),(held+.36f,80)]);
            Piece B(Piece p){On(p,bust);p.EndAtDuration=true;p.Duration=held+.38f;p.FadeOut=.08f;return p;}
            B(K2Beam(s,"Shoulders",new(0,-.78f,2.05f),new(0,.78f,2.05f),.52f,rock));
            B(s.Ovoid("Head",new(0,0,2.55f),SZ,.62f,.7f,dark,Surface.Runestone));
            B(K2Beam(s,"Brow",new(.2f,-.24f,2.66f),new(.2f,.24f,2.66f),.16f,rock));
            B(K2Beam(s,"Jaw",new(.16f,-.18f,2.34f),new(.16f,.18f,2.34f),.2f,rock)).Lavish=true;

            Brief(s.Light("Turned to stone",new(0,0,1.2f),3,Colors.White.Lerp(light,.4f),Surface.Starburst,.95f),up-.02f,.26f,.3f);
            Brief(s.Floor("Stone ring",new(0,0,.14f),3.4f,main,Surface.Wave,.9f),up,.45f,.15f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.4f;
                var dust=s.Light($"Grit {i}",new(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.4f),1.8f,Rgb(.52f,.5f,.46f),Surface.Smoke,.5f);
                Brief(dust,up+.03f*i,.8f,.5f);dust.Travel=SZ*.7f;dust.Lavish=i%2==1;
            }
            Brief(s.Light("Shatter",new(0,0,1.3f),2.6f,light,Surface.Starburst,.85f),crack-.02f,.22f,.3f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.3f,far=1.3f+.3f*(i%3);
                var chip=s.Add($"Chip {i}",Shape.BevelBlock,default,.26f,.2f,i%2==0?rock:dark,Surface.Runestone,new(i*40,25,i*70));
                Arc(chip,new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),1.4f),new(far*MathF.Cos(a),far*MathF.Sin(a),.1f),.6f,7);
                Brief(chip,crack+.01f*i,.48f);chip.SwingDegrees=260;chip.Lavish=i>2;
            }
            var settle=s.Light("Rubble dust",new(0,0,.5f),2.8f,Rgb(.52f,.5f,.46f),Surface.Smoke,.5f);
            Brief(settle,crack+.05f,.6f,.5f);settle.Travel=SZ*.5f;
            s.Lasts(crack+.7f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        Scatter(fx,c.Pal,Up*.4f,0,.7f,24,true);
        Quake(c,hit-.14f,.05f,.14f);
        return born+sweep;
    }
}
