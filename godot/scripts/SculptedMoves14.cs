using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Family moves for the Cliff Giant (42), the Cloud Serpent (43) and the Reef
// Turtle (44): each family's own basic, second skills and alternate signature.
// A subject is written in its own three colours and the caster's element
// regrades them. A move that one element owns sets c.Tone to null and is
// written in that element's colours outright.
public partial class Valley
{
    static Sculptor[] Moves14Table()=>[
        new("kind:42:0","boulder maul",(v,c)=>v.F42MaulDrop(c),.07f,CastMode.Close),
        new("kind:42:1:Guard","cupped stone hand",(v,c)=>v.F42ShelteringHand(c),0),
        new("kind:42:1:Bash","boulder fist",(v,c)=>v.F42BoulderFist(c),.13f,CastMode.Close),
        new("shelf:kind:42:1:Roar","marble alphorn",(v,c)=>v.F42MountainCall(c),0),
        new("kind:42:2:Meteor","capstone hoodoo",(v,c)=>v.F42CliffFall(c),.26f),
        new("shelf:kind:43:0","whisker pair",(v,c)=>v.F43WhiskerArc(c),.04f),
        new("shelf:kind:43:1:Gust","cloud roll",(v,c)=>v.F43TailWind(c),.07f),
        new("shelf:kind:43:1:Volley","forked cloudlet",(v,c)=>v.F43ArcSpines(c),.09f),
        new("kind:43:2:Prison","serpent coil",(v,c)=>v.F43CloudCoil(c),.18f),
        new("kind:43:2:Snare","kite net",(v,c)=>v.F43StormNet(c),.13f),
        new("kind:44:0","horn beak",(v,c)=>v.F44BeakSnap(c),.06f,CastMode.Close),
        new("kind:44:1:Guard","shell scutes",(v,c)=>v.F44BarnacleBucklers(c),0),
        new("kind:44:1:Bash","drift log",(v,c)=>v.F44ReefRush(c),.12f,CastMode.Close),
        new("kind:44:2:Bastion","shell lighthouse",(v,c)=>v.F44SeaFortress(c),.2f)];

    // Feet of the caster's own side, at most five. Enemy units carry negative ids.
    List<Vector3> F42Side(Casting c)=>Places.Where(unit=>(unit.Key<0)==c.Who.Enemy).Select(unit=>unit.Value).Take(5).ToList();
    // A world point in the axes of a stage that stands at origin, turned by yaw and scaled.
    static Vector3 F42Local(Vector3 origin,float yaw,Vector3 world,float scale=1)
    {
        var d=(world-origin).Rotated(Vector3.Up,-yaw)/scale;
        return new(d.X,-d.Z,d.Y);
    }
    // A unit's height, kept inside what a prop can be built around.
    float F42Body(int id)=>Math.Clamp(bodies.GetValueOrDefault(id,1.8f),1.2f,2.6f);

    // ── Maul Drop · boulder maul ─────────────────────────────────────────────
    // A boulder lashed to a pine trunk swings over on its haft with the giant's
    // blow and cracks down on the target. The lashing snaps and the head rolls off.
    float F42MaulDrop(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.56f,.27f,.19f),shade=Rgb(.37f,.18f,.15f),pine=Rgb(.2f,.36f,.2f),rope=Rgb(.74f,.62f,.32f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.36f),fall=hit-born;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(.3f,0,.05f),2.6f,Rgb(.03f,.02f,.02f),Surface.Veil,.65f).Blend=Blend.Alpha;
            var pivot=new Vector3(-1.85f,.3f,.45f);
            var head=pivot+SZ*2.3f;
            // Built standing on its butt. Turning about the left axis lays it forward onto the target.
            var swing=s.Hub("Swing",pivot);
            swing.Hinge=SY;swing.Turn.AddRange([(0,-42),(fall*.45f,-52),(fall,78),(fall+.06f,71),(fall+.14f,78)]);
            swing.GrowFrom=.3f;swing.Duration=.14f;
            Piece R(Piece p)=>On(p,swing);
            R(s.Limb("Haft",pivot-SZ*.35f,head+SZ*.2f,.24f,pine,Surface.Bark)).Segments=8;
            for(int i=0;i<2;i++){
                var root=pivot+SZ*(.8f+.55f*i);
                R(s.Limb($"Sprig {i}",root,root+new Vector3(0,(i*2-1)*.4f,.3f),.2f,pine*1.3f,Surface.Bark,kind:Shape.Cone)).Lavish=i==1;
            }
            float snap=fall+.06f;
            void Until(Piece p){p.EndAtDuration=true;p.Duration=snap-p.StartAt;p.FadeOut=0;}
            Until(R(s.Ovoid("Boulder",head,new(1,.2f,.3f),1.05f,1.25f,stone,Surface.Runestone)));
            for(int i=0;i<2;i++)
                Until(R(s.Add($"Facet {i}",Shape.BevelBlock,head+new Vector3(.12f*(i*2-1),.1f,.14f*(1-i*2)),.95f,.78f,i==0?shade:stone*.85f,Surface.Runestone,new(40+70*i,25,30+80*i))));
            for(int i=0;i<3;i++){
                var band=R(s.Add($"Lashing {i}",Shape.Torus,head-SZ*(.62f+.11f*i),.46f,.46f,rope,Surface.Plain));
                band.Thickness=.3f;band.Segments=12;Until(band);
            }
            // Where the head lies when the haft is down. A loose copy takes over as the lashing goes.
            float down=Mathf.DegToRad(78);
            var land=pivot+new Vector3(2.3f*MathF.Sin(down),0,2.3f*MathF.Cos(down));
            var loose=s.Ovoid("Loose head",land,new(1,.2f,.3f),1.05f,1.25f,stone,Surface.Runestone);
            loose.Path.AddRange([land,land+new Vector3(.75f,-.3f,-.42f),land+new Vector3(1.6f,-.6f,-.38f)]);
            loose.PathAt.AddRange([0,.16f,.42f]);
            Brief(loose,snap,.44f);loose.FadeOut=.1f;loose.SwingDegrees=280;
            for(int i=0;i<3;i++){
                float a=i*2.1f+.4f;
                var bit=s.Limb($"Rope end {i}",default,new Vector3(.28f,0,0),.07f,rope,Surface.Plain);
                bit.Segments=6;
                Arc(bit,land-SZ*.3f,land+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),-.6f),.7f,6);
                Brief(bit,snap,.36f);bit.SwingDegrees=400;bit.Lavish=i>0;
            }
            for(int i=0;i<3;i++){
                float a=i*2.1f+1.2f;
                var chip=s.Add($"Chip {i}",Shape.BevelBlock,default,.2f+.04f*i,.16f,shade,Surface.Runestone,new(i*40,25,i*70));
                Arc(chip,land-SZ*.5f,new Vector3(.3f+1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.1f),.7f,6);
                Brief(chip,fall+.01f*i,.4f);chip.SwingDegrees=260;chip.Lavish=i>0;
            }
            Brief(s.Floor("Ring",new(.3f,0,.09f),3,light,Surface.Wave,.8f),fall,.4f,.2f);
            Brief(s.Floor("Dent",new(.3f,0,.07f),1.7f,main,Surface.Stud,.5f),fall,.5f);
            Brief(s.Light("Blow",new(.3f,.1f,.9f),2.4f,light,Surface.Starburst,.95f),fall-.02f,.22f,.3f);
            var dust=s.Light("Dust",new(.4f,0,.4f),1.9f,Rgb(.5f,.42f,.38f),Surface.Smoke,.45f);
            Brief(dust,fall+.02f,.6f,.5f);dust.Travel=SZ*.6f;
            s.Lasts(fall+.56f);
        }
        return hit;
    }

    // ── Sheltering Hand · cupped stone hand ──────────────────────────────────
    // A great hand of stacked stones rises palm-up upstage of the party with an
    // ember in its palm. The fingers curl over on their knuckles to shelter it
    // and the warmth settles on each ally.
    float F42ShelteringHand(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color slate=Rgb(.34f,.43f,.58f),dusk=Rgb(.22f,.29f,.42f),ember=Rgb(1,.5f,.12f),lichen=Rgb(.42f,.56f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),curl=hit-.22f-born,shut=hit-born,total=shut+.95f;
        c.Beats(formed:born+.45f,act:hit-.22f,settle:hit+.1f,end:hit+.95f);
        const float size=1.25f;
        var seat=K9Open(c.Centre+new Vector3(0,0,-2.7f),1.3f,new Vector3(0,0,-1));
        // Unturned, so the fingers stand upstage of the palm and curl toward the camera.
        var s=c.Stage(born,seat,0,size);
        Ground(s,Vector3.Zero,3.2f,main,light,false,total);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.2f,.04f,.36f,shut+.55f,.36f);
        Piece R(Piece p)=>On(p,rise);
        for(int i=0;i<3;i++){
            var wrist=R(s.Add($"Wrist {i}",Shape.Cylinder,new(.04f*(i%2),0,.16f+.3f*i),.95f-.08f*i,.32f,i%2==0?slate:dusk,Surface.Runestone,new(0,0,25*i)));
            wrist.Segments=7;wrist.StartAt=.03f*i;
        }
        R(s.Ovoid("Palm",new(0,0,1.05f),SZ,2.3f,.56f,slate,Surface.Runestone));
        R(s.Ovoid("Heel",new(0,-.75f,1.02f),SX,.7f,1.5f,dusk,Surface.Runestone));
        for(int i=0;i<3;i++){
            float a=.9f+i*2.2f;
            R(s.Ovoid($"Lichen {i}",new(.95f*MathF.Cos(a),.8f*MathF.Sin(a),1.3f),SZ,.5f,.16f,lichen,Surface.Plasma)).Lavish=i==2;
        }
        R(s.Ovoid("Ember",new(0,-.05f,1.5f),SZ,.5f,.42f,ember,Surface.Plasma)).StartAt=.3f;
        var heart=R(s.Light("Ember light",new(0,-.05f,1.55f),1.9f,ember,Surface.Corona,.8f));
        heart.StartAt=.3f;heart.FadeIn=.25f;
        heart.Sizes.AddRange([(0,1),(shut-.42f,1),(shut-.3f,2.3f),(shut+.1f,1.1f)]);
        var flame=R(s.Light("Ember flame",new(0,-.05f,1.8f),.9f,light,Surface.Flame,.9f));
        flame.StartAt=.34f;flame.Sparks=(ember,14,1.2f,1.2f);
        // Four fingers of two stones each. A turn about the forward axis brings an upright stone over the palm.
        for(int i=0;i<4;i++){
            float x=-.78f+.52f*i,len=(i==1||i==2)?.78f:.66f;
            var root=new Vector3(x,.86f,1.08f);
            var knuckle=R(s.Hub($"Knuckle {i}",root));
            knuckle.Hinge=SX;knuckle.Turn.AddRange([(0,-14),(curl+.03f*i,-14),(shut-.04f+.02f*i,50),(shut+.04f+.02f*i,44),(shut+.12f,48)]);
            knuckle.StartAt=.05f+.03f*i;
            var mid=root+SZ*len;
            On(s.Limb($"Finger {i}",root-SZ*.1f,mid,.44f,i%2==0?slate:dusk,Surface.Runestone),knuckle).Segments=7;
            On(s.Ovoid($"Joint {i}",mid,SZ,.46f,.4f,dusk,Surface.Runestone),knuckle);
            var bend=On(s.Hub($"Bend {i}",mid),knuckle);
            bend.Hinge=SX;bend.Turn.AddRange([(0,-6),(curl+.03f*i,-6),(shut+.02f*i,62),(shut+.08f+.02f*i,56),(shut+.16f,60)]);
            var tip=mid+SZ*(len*.85f);
            On(s.Limb($"Fingertip {i}",mid,tip,.38f,i%2==0?slate:dusk,Surface.Runestone),bend).Segments=7;
            On(s.Ovoid($"Nail {i}",tip,SZ,.36f,.34f,slate*1.15f,Surface.Runestone),bend);
            if(i%2==1)On(s.Ovoid($"Moss {i}",mid+new Vector3(0,.2f,.1f),SZ,.3f,.14f,lichen,Surface.Plasma),knuckle).Lavish=true;
        }
        var thumbRoot=new Vector3(-1.15f,-.15f,1.02f);
        var thumb=R(s.Hub("Thumb",thumbRoot));
        thumb.Hinge=SY;thumb.Turn.AddRange([(0,-24),(curl,-24),(shut,58),(shut+.08f,52),(shut+.16f,56)]);
        On(s.Limb("Thumb stone",thumbRoot-SZ*.1f,thumbRoot+SZ*.7f,.46f,dusk,Surface.Runestone),thumb).Segments=7;
        On(s.Ovoid("Thumb tip",thumbRoot+SZ*.78f,SZ,.42f,.4f,slate,Surface.Runestone),thumb);
        Brief(s.Light("Shelter",new(0,0,1.7f),5,light,Surface.Starburst,.9f),shut-.03f,.34f,.3f);
        Brief(s.Floor("Warmth",new(0,0,.1f),7,main,Surface.Wave,.7f),shut,.6f,.15f);
        s.Lasts(total);

        // A mote of the ember leaves the palm for each ally as the fingers close.
        var air=c.Stage(born,Vector3.Zero);
        var palmWorld=W(seat)+SZ*(1.6f*size);
        int n=0;
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*(F42Body(m)*.6f);
            var mote=air.Light($"Mote {m}",palmWorld,1.1f,ember,Surface.Spark,1);
            Arc(mote,palmWorld,chest,1.3f,10);
            Brief(mote,shut-.3f+.03f*n,.3f,.6f);
            var tail=air.Light($"Mote glow {m}",palmWorld,.8f,light,Surface.Starburst,.8f);
            Arc(tail,palmWorld,chest,1.3f,10);
            Brief(tail,shut-.27f+.03f*n,.3f,.6f);tail.Lavish=true;
            n++;
        }
        air.Lasts(shut+.2f);
        n=0;
        foreach(int m in c.Marks){
            var ward=c.Stage(hit+.03f*n,Places[m]);
            float tall=F42Body(m);
            Brief(ward.Floor("Hearth ring",new(0,0,.08f),2.8f,main,Surface.Wave,.85f),0,.6f,.2f);
            var shell=ward.Add("Sheen",Shape.Sphere,new(0,0,tall*.55f),1.9f,tall+.5f,ember,Surface.Plasma,default,.2f);
            shell.Segments=20;Brief(shell,0,.7f,.6f);shell.UvScroll=new(.1f,.16f);
            Brief(ward.Light("Warm light",new(0,0,tall*.6f),2.4f,light,Surface.Corona,.7f),0,.5f,.5f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+n;
                var pebble=ward.Add($"Pebble {i}",Shape.Cylinder,new(.75f*MathF.Cos(a),.75f*MathF.Sin(a),.12f),.3f,.2f,slate,Surface.Runestone,new(0,0,i*40));
                pebble.Segments=6;Brief(pebble,.03f*i,.75f,.3f);pebble.FadeOut=.1f;pebble.Lavish=i>0;
            }
            ward.Lasts(.85f);
            n++;
        }
        return born+curl;
    }

    // ── Boulder Fist · boulder fist ──────────────────────────────────────────
    // A fist of boulders knuckled together drops onto the target as the blow
    // lands, grinds a quarter turn while it holds the target down and lifts
    // away, leaving a knuckle print in the floor.
    float F42BoulderFist(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rust=Rgb(.56f,.27f,.19f),river=Rgb(.38f,.47f,.58f),moss=Rgb(.3f,.52f,.22f),deep=Rgb(.34f,.17f,.14f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.56f),drop=hit-.13f-born,land=hit-born;
        foreach(int m in c.Marks){
            float top=F42Body(m);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            var high=new Vector3(0,0,top+3.1f);
            var rest=new Vector3(0,0,top+.35f);
            var shadow=s.Floor("Shadow",new(0,0,.05f),3.2f,Rgb(.02f,.02f,.03f),Surface.Veil,.7f);
            shadow.Blend=Blend.Alpha;shadow.FadeIn=.2f;shadow.GrowFrom=.4f;shadow.Duration=land;
            var fist=s.Hub("Fist",high);
            fist.Path.AddRange([high+SZ*.5f,high,high,rest,rest-SZ*.12f,rest,rest,high+SZ*1.4f]);
            fist.PathAt.AddRange([0,.14f,drop,land,land+.05f,land+.12f,land+.5f,land+.82f]);
            fist.Hinge=SZ;fist.Turn.AddRange([(0,-20),(drop,-20),(land+.04f,0),(land+.34f,90),(land+.5f,90)]);
            fist.GrowFrom=.25f;fist.Duration=.2f;
            Piece R(Piece p)=>On(p,fist);
            R(s.Ovoid("Back",high+new Vector3(-.2f,0,.28f),SX,1.25f,1.5f,rust,Surface.Runestone));
            for(int i=0;i<4;i++){
                float y=-.63f+.42f*i;
                R(s.Ovoid($"Knuckle {i}",high+new Vector3(.5f,y,-.12f-.04f*(i%2)),SZ,.6f,.66f,i%2==0?river:rust,Surface.Runestone)).StartAt=.03f*i;
                R(s.Add($"Facet {i}",Shape.BevelBlock,high+new Vector3(.42f,y,.22f),.52f,.4f,i%2==0?rust:deep,Surface.Runestone,new(20*i,15,30+25*i))).Lavish=i%2==1;
            }
            R(s.Ovoid("Thumb",high+new Vector3(.25f,.92f,-.2f),new(1,-.3f,0),.52f,.86f,river,Surface.Runestone));
            for(int i=0;i<3;i++)
                R(s.Ovoid($"Moss {i}",high+new Vector3(-.5f+.4f*i,.35f-.35f*i,.72f-.06f*i),SZ,.46f,.16f,moss,Surface.Plasma)).Lavish=i==2;
            R(s.Ovoid("Seam light",high+new Vector3(.1f,0,.1f),SX,1.6f,1.8f,main,Surface.Plasma,.28f)).UvScroll=new(.2f,.1f);
            Brief(s.Light("Slam",new(0,0,top*.6f),3,light,Surface.Starburst,.95f),land-.02f,.24f,.3f);
            Brief(s.Floor("Print break",new(0,0,.09f),2.8f,main,Surface.Fracture,.9f),land,.9f);
            Brief(s.Floor("Ring",new(0,0,.12f),3.6f,light,Surface.Wave,.85f),land,.42f,.15f);
            Brief(s.Floor("Grind ring",new(0,0,.13f),3,main,Surface.Wave,.7f),land+.18f,.4f,.3f).Lavish=true;
            for(int i=0;i<4;i++){
                float a=-.9f+.6f*i;
                var dent=s.Floor($"Knuckle print {i}",new(.75f*MathF.Cos(a),.75f*MathF.Sin(a),.07f),.62f,Rgb(.03f,.02f,.02f),Surface.Veil,.8f);
                dent.Blend=Blend.Alpha;dent.StartAt=land+.03f*i;dent.FadeIn=.06f;
            }
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var dust=s.Light($"Dust {i}",new(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.4f),1.8f,Rgb(.5f,.43f,.4f),Surface.Smoke,.45f);
                Brief(dust,land+.02f*i,.7f,.5f);dust.Travel=SZ*.7f;dust.Lavish=i%2==1;
            }
            s.Lasts(land+.92f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.2f,0,.7f,22,true);
        Quake(c,hit+.2f,.05f,.25f);
        return hit;
    }

    // ── Mountain Call · marble alphorn (Light) ───────────────────────────────
    // A long horn of white marble banded with gold lowers its bell to the
    // ground beside the giant. It sounds three times and each note rolls a ring
    // of pale sky light across the party and lifts the dust.
    float F42MountainCall(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color marble=Rgb(.6f,.59f,.56f),vein=Rgb(.46f,.46f,.5f),gold=Rgb(.86f,.62f,.2f),sky=Rgb(.6f,.84f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-1),last=hit-born,total=last+.9f;
        c.Beats(formed:born+.6f,act:hit-.36f,settle:hit+.1f,end:hit+.9f);
        var spot=K9Open(c.Source+new Vector3(.5f,0,-2),1.2f,new Vector3(0,0,-1));
        var toward=c.Centre-spot;toward.Y=0;
        var dir=toward.Length()>.5f?toward.Normalized():c.Facing.Normalized();
        float reach=Math.Max(2,toward.Length());
        var s=c.Stage(born,spot,Heading(dir));
        Ground(s,new(-1.5f,0,0),2.2f,main,light,false,total);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.6f,.03f,.28f,last+.5f,.36f);
        Piece R(Piece p)=>On(p,rise);
        var mouth=new Vector3(-1.5f,0,2.25f);
        R(s.Limb("Post",new(-1.5f,0,-.2f),mouth-SZ*.15f,.34f,marble,Surface.Masonry)).Segments=8;
        R(s.Ovoid("Post cap",mouth-SZ*.1f,SZ,.5f,.3f,gold,Surface.Bronze));
        R(s.Add("Post ring",Shape.Torus,new(-1.5f,0,.5f),.5f,.5f,gold,Surface.Bronze)).Thickness=.22f;
        // The horn is built lowered and starts tipped up about its mouthpiece.
        var horn=R(s.Hub("Horn",mouth));
        horn.Hinge=SY;horn.Turn.AddRange([(0,-62),(.26f,-62),(.48f,4),(.54f,-3),(.6f,0)]);
        Piece H(Piece p)=>On(p,horn);
        var bell=new Vector3(1.35f,0,.5f);
        var along=(bell-mouth).Normalized();
        const int spans=5;
        for(int i=0;i<spans;i++){
            var a=mouth.Lerp(bell,i/(float)spans);var b=mouth.Lerp(bell,(i+1)/(float)spans);
            // The tube sags a little, as a long horn does.
            a.Z-=.22f*MathF.Sin(MathF.PI*i/spans);b.Z-=.22f*MathF.Sin(MathF.PI*(i+1)/spans);
            H(s.Limb($"Tube {i}",a,b,.16f+.09f*i,i%2==0?marble:vein,Surface.Ivory)).StartAt=.03f*i;
            var band=H(s.Add($"Band {i}",Shape.Torus,b,.26f+.1f*i,.26f+.1f*i,gold,Surface.Bronze,Aim(along)));
            band.Thickness=.2f;band.Segments=14;band.StartAt=.03f*i;
        }
        H(s.Limb("Flare",bell+along*.75f,bell-along*.25f,1.15f,marble,Surface.Ivory,kind:Shape.Cone)).Segments=20;
        var rim=H(s.Add("Rim",Shape.Torus,bell+along*.75f,1.15f,1.15f,gold,Surface.Bronze,Aim(along)));
        rim.Thickness=.09f;rim.Segments=24;
        H(s.Ovoid("Mouthpiece",mouth,along,.2f,.3f,gold,Surface.Bronze));
        var bellEnd=bell+along*.8f;
        var floorAt=new Vector3(bellEnd.X+.2f,0,.1f);
        float wide=2*(reach+c.Spread)+1;
        for(int i=0;i<3;i++){
            float note=last-.34f+.17f*i;
            Brief(s.Light($"Note {i}",bellEnd,i==2?3.4f:2.4f,sky,Surface.Starburst,.9f),note-.02f,.26f,.3f);
            Brief(s.Floor($"Roll {i}",floorAt,wide,sky,Surface.Wave,i==2?.9f:.7f),note,.6f,.08f);
            var ring=s.Add($"Call {i}",Shape.Torus,bellEnd,1.2f,1.2f,i==1?gold:sky,Surface.Plain,Aim(SX),.5f);
            ring.Thickness=.05f;ring.Segments=28;
            Brief(ring,note,.5f,.5f);ring.GrowTo=2.4f;ring.Travel=SX*(2.6f+.4f*i);ring.Lavish=i==1;
            var dust=s.Light($"Lifted dust {i}",floorAt+new Vector3(1+.6f*i,.4f*(i-1),.3f),1.8f,Rgb(.6f,.56f,.48f),Surface.Smoke,.4f);
            Brief(dust,note+.05f,.6f,.5f);dust.Travel=SZ*.8f;dust.Lavish=i!=2;
        }
        // The horn kicks back along its length with each note.
        horn.Animate=(piece,age)=>{
            for(int k=0;k<3;k++){
                float since=age-(last-.34f+.17f*k);
                if(since>0&&since<.14f)piece.Node.Position-=along*(.07f*MathF.Sin(since/.14f*MathF.PI));
            }
        };
        s.Lasts(total);
        int n=0;
        foreach(int m in c.Marks){
            var lift=c.Stage(hit-.34f,Places[m]);
            float tall=F42Body(m);
            for(int i=0;i<3;i++)
                Brief(lift.Floor($"Ripple {i}",new(0,0,.08f),2.6f,i==2?gold:sky,Surface.Wave,.75f),.17f*i+.03f*n,.45f,.3f).Lavish=i==1;
            var dust=lift.Light("Dust",new(.3f,0,.3f),1.7f,Rgb(.6f,.56f,.48f),Surface.Smoke,.4f);
            Brief(dust,.2f,.7f,.5f);dust.Travel=SZ*.9f;
            for(int side=-1;side<=1;side+=2)
                Brief(lift.Streak($"Quickening {side}",new(side*.1f,side*.45f,.2f),new(side*.1f,side*.45f,tall+.9f),.4f,side<0?sky:gold,.8f),.36f+.03f*n,.42f,.5f);
            Brief(lift.Light("Lifted",new(0,0,tall*.6f),2.3f,sky,Surface.Corona,.7f),.34f+.03f*n,.5f,.5f);
            lift.Lasts(.95f);
            n++;
        }
        return hit-.36f;
    }

    // ── Cliff Fall · capstone hoodoo ─────────────────────────────────────────
    // A rock spire with a wide capstone balanced on its neck breaks up through
    // the floor in the middle of the enemy. The neck cracks through and the
    // capstone drops straight down. The stump stays standing in the rubble.
    float F42CliffFall(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rust=Rgb(.58f,.27f,.18f),strata=Rgb(.6f,.55f,.46f),violet=Rgb(.3f,.2f,.38f),deep=Rgb(.38f,.18f,.14f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),crack=hit-.3f-born,land=hit-born,total=land+1.15f;
        c.Beats(formed:born+.6f,act:hit-.3f,settle:hit+.12f,end:hit+1.15f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Centre,1.5f,new Vector3(0,0,-1));
        float neckAt=c.Who.Enemy?1.9f:2.3f,neckTop=neckAt+.6f;
        var s=c.Stage(born,seat,Heading(dir));
        Ground(s,Vector3.Zero,4.2f,main,light,false,total);
        var rise=K9Rise(s,"Rise",Vector3.Zero,neckTop+1.6f,.05f,.42f,land+.72f,.38f);
        rise.Animate=(piece,age)=>{if(age>.05f&&age<.5f)piece.Node.Position+=SX*(.04f*MathF.Sin(age*70));};
        Piece R(Piece p)=>On(p,rise);
        // Six courses of layered sandstone, each narrower than the one below, with a pale stratum between.
        const int courses=6;
        for(int i=0;i<courses;i++){
            float z0=neckAt*i/courses,z1=neckAt*(i+1)/courses,across=2-.24f*i;
            var centre=new Vector3(.05f*(i%2),.04f*(i%3-1),(z0+z1)*.5f);
            var course=R(s.Add($"Course {i}",Shape.Cylinder,centre,across,z1-z0+.04f,i%2==0?rust:deep,Surface.Runestone,new(0,0,i*23)));
            course.Segments=7;course.StartAt=.02f*i;
            var band=R(s.Add($"Stratum {i}",Shape.Cylinder,centre with{Z=z1},across*.98f,.09f,strata,Surface.Runestone,new(0,0,i*23+10)));
            band.Segments=7;band.StartAt=.02f*i;band.Lavish=i%2==1;
            if(i%2==0){
                float a=i*1.9f+.4f;
                R(s.Ovoid($"Hollow {i}",new(.48f*across*MathF.Cos(a),.48f*across*MathF.Sin(a),(z0+z1)*.5f),SZ,.42f,.3f,violet,Surface.Runestone)).StartAt=.02f*i;
            }
        }
        var neck=R(s.Add("Neck",Shape.Cylinder,new(0,0,(neckAt+neckTop)*.5f),.44f,neckTop-neckAt+.1f,strata,Surface.Runestone));
        neck.Segments=7;neck.EndAtDuration=true;neck.Duration=crack+.05f;neck.FadeOut=0;
        var seam=R(s.Add("Neck seam",Shape.Torus,new(0,0,neckAt+.3f),.5f,.5f,light,Surface.Plain,default,.9f));
        seam.Thickness=.12f;Brief(seam,crack-.25f,.3f,.6f);seam.FlashEvery=.07f;seam.FlashOn=.045f;
        var perch=new Vector3(0,0,neckTop+.3f);
        var stump=new Vector3(0,0,neckAt+.25f);
        var cap=R(s.Hub("Capstone",perch));
        cap.Path.AddRange([perch,perch,stump]);cap.PathAt.AddRange([0,crack+.06f,land]);
        // It rocks on its neck, harder as the neck gives.
        cap.Animate=(piece,age)=>{
            if(age<crack+.06f)piece.Node.Basis=new Basis(SY,Mathf.DegToRad(2+5*Math.Clamp(age/crack,0,1))*MathF.Sin(age*9));
        };
        void Shatter(Piece p){p.EndAtDuration=true;p.Duration=land+.03f-p.StartAt;p.FadeOut=0;}
        Shatter(On(s.Ovoid("Cap rock",perch,SZ,2.5f,.7f,rust,Surface.Runestone),cap));
        Shatter(On(s.Ovoid("Cap strata",perch+SZ*.26f,SZ,2.2f,.22f,strata,Surface.Runestone),cap));
        Shatter(On(s.Ovoid("Cap shade",perch-SZ*.24f,SZ,1.9f,.3f,violet,Surface.Runestone),cap));
        for(int i=0;i<3;i++){
            float a=i*2.1f+.7f;
            Shatter(On(s.Add($"Cap ledge {i}",Shape.BevelBlock,perch+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.02f),.8f,.44f,i==1?deep:rust,Surface.Runestone,new(0,0,Mathf.RadToDeg(a))),cap));
        }
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.3f;
            var chip=s.Add($"Neck chip {i}",Shape.BevelBlock,default,.22f,.18f,strata,Surface.Runestone,new(i*40,20,i*75));
            Arc(chip,new(0,0,neckAt+.3f),new(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.15f),.6f,8);
            Brief(chip,crack+.01f*i,.42f);chip.SwingDegrees=300;chip.Lavish=i>1;
        }
        Brief(s.Light("Crack",new(0,0,neckAt+.3f),2.6f,light,Surface.Starburst,.9f),crack-.02f,.22f,.3f);
        Brief(s.Light("Crash",new(0,0,neckAt),7,light,Surface.Starburst,1),land-.03f,.36f,.3f);
        for(int i=0;i<8;i++){
            float a=i*2.399963f,reach=1.5f+.45f*(i%3);
            var shard=s.Add($"Cap shard {i}",Shape.BevelBlock,default,.5f+.12f*(i%3),.34f,i%3==0?strata:i%3==1?rust:deep,Surface.Runestone,new(i*33,30,i*71));
            Arc(shard,new(0,0,neckAt+.2f),new(reach*MathF.Cos(a),reach*MathF.Sin(a),.16f),1+.3f*(i%3),8);
            Brief(shard,land+.01f*i,.5f+.05f*(i%3));shard.SwingDegrees=320;shard.Lavish=i>4;
        }
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.5f;
            var rubble=s.Add($"Rubble {i}",Shape.BevelBlock,new(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),.14f),.52f,.3f,i%2==0?rust:deep,Surface.Runestone,new(0,0,i*50));
            rubble.StartAt=land+.3f+.03f*i;rubble.FadeIn=.05f;rubble.Lavish=i%2==1;
        }
        var pall=s.Light("Dust pall",new(0,0,1.2f),5.5f,Rgb(.52f,.4f,.34f),Surface.Smoke,.55f);
        pall.Blend=Blend.Alpha;Brief(pall,land+.02f,1,.5f);pall.Travel=SZ*1.1f;
        s.Lasts(total);
        var ground=c.Stage(hit,c.Centre,Heading(dir),c.Spread/3.2f);
        Fissures(ground,main,light);
        ground.Lasts(1.2f);
        // A block of the capstone comes down on each foe with the crash.
        foreach(int m in c.Marks){
            var fallen=c.Stage(hit-.2f,Places[m],Heading(dir));
            var block=fallen.Add("Fallen block",Shape.BevelBlock,new(.1f,0,.3f),.7f,.5f,rust,Surface.Runestone,new(20,15,40));
            block.Path.AddRange([new(.1f,0,4.2f),new(.1f,0,.3f),new(.1f,0,.3f)]);block.PathAt.AddRange([0,.2f,.9f]);
            block.Duration=.9f;block.EndAtDuration=true;block.FadeOut=.1f;
            Brief(fallen.Light("Struck",new(0,0,.9f),2.6f,light,Surface.Starburst,.9f),.18f,.26f,.3f);
            Brief(fallen.Floor("Ring",new(0,0,.14f),3.2f,main,Surface.Wave,.8f),.2f,.42f,.15f).Lavish=true;
            for(int i=0;i<3;i++){
                float a=i*2.1f+.3f;
                var chip=fallen.Add($"Chip {i}",Shape.BevelBlock,default,.24f,.18f,i==0?strata:deep,Surface.Runestone,new(i*50,20,i*80));
                Arc(chip,new(0,0,.4f),new(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.12f),.8f,6);
                Brief(chip,.2f+.02f*i,.42f);chip.SwingDegrees=300;chip.Lavish=i>0;
            }
            fallen.Lasts(.95f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,40,true);
        Quake(c,born+.05f,.08f,.4f);Quake(c,born+crack,.04f,.15f);
        return hit-.3f;
    }

    // ── Whisker Arc · whisker pair ───────────────────────────────────────────
    // Two long gold whiskers whip forward from beside the serpent's head, their
    // tips touch and a small arc jumps from them to the target.
    float F43WhiskerArc(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color pearl=Rgb(.6f,.6f,.63f),gold=Rgb(.95f,.72f,.2f),storm=Rgb(.2f,.34f,.72f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.5f),touch=hit-.1f-born;
        c.Beats(formed:born+.2f,act:hit-.16f,settle:hit+.06f,end:hit+.6f);
        var dir=K9Dir(c);
        float head=F42Body(c.Who.Id)*.82f;
        var s=c.Stage(born,c.Source,Heading(dir));
        var meet=new Vector3(2.2f,0,head+.15f);
        for(int side=-1;side<=1;side+=2){
            var root=new Vector3(.45f,side*.3f,head);
            // Built with the tips together ahead. Each starts swept back round its root and whips in.
            var whip=s.Hub($"Whisker {side}",root);
            whip.Hinge=SZ;whip.Turn.AddRange([(0,side*100),(touch-.2f,side*112),(touch,0),(touch+.05f,side*9),(touch+.11f,0)]);
            whip.GrowFrom=.2f;whip.Duration=.16f;
            Vector3[] line=[root,new(1,side*.55f,head+.26f),new(1.55f,side*.46f,head+.36f),new(2,side*.18f,head+.27f),meet+new Vector3(0,side*.02f,0)];
            for(int j=1;j<line.Length;j++){
                var span=On(s.Limb($"Whisker {side}/{j}",line[j-1],line[j],.11f-.018f*j,gold,Surface.Bronze),whip);
                span.Segments=8;span.StartAt=.02f*j;
            }
            On(s.Ovoid($"Root pearl {side}",root,SZ,.26f,.26f,pearl,Surface.Ivory),whip);
            On(s.Ovoid($"Tuft {side}",line[2],SX,.16f,.34f,storm,Surface.Plasma),whip).Lavish=side>0;
            On(s.Light($"Tip {side}",meet,.5f,light,Surface.Spark,.9f),whip).StartAt=.1f;
        }
        Brief(s.Light("Touch",meet,1.6f,light,Surface.Starburst,.95f),touch-.02f,.2f,.3f);
        Brief(s.Light("Charge",meet,.9f,storm,Surface.Corona,.8f),touch-.12f,.26f,.4f);
        s.Lasts(touch+.4f);
        var tip=W(c.Source+dir*2.2f)+SZ*(head+.15f);
        var air=c.Stage(hit-.07f,Vector3.Zero);
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*(F42Body(m)*.55f);
            var bolt=air.Streak($"Arc {m}",tip,chest,.55f,light,.95f);
            Brief(bolt,0,.16f);bolt.FlashEvery=.05f;bolt.FlashOn=.036f;bolt.JitterDegrees=6;
            Brief(air.Streak($"Arc core {m}",tip,chest,.2f,Colors.White.Lerp(storm,.25f),.95f),0,.12f);
            Brief(air.Light($"Jolt {m}",chest,1.9f,light,Surface.Starburst,.95f),.05f,.22f,.3f);
            Brief(air.Floor($"Ring {m}",W(Places[m])+SZ*.08f,2.2f,main,Surface.Wave,.8f),.07f,.36f,.25f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.5f;
                var spark=air.Light($"Spark {m}/{i}",chest,.34f,gold,Surface.Spark,.95f);
                spark.Path.AddRange([chest,chest+new Vector3(.6f*MathF.Cos(a),.6f*MathF.Sin(a),.3f-.25f*i)]);
                Brief(spark,.07f,.26f);spark.Lavish=i>0;
            }
        }
        air.Lasts(.5f);
        return hit-.16f;
    }

    // ── Tail Wind · cloud roll ───────────────────────────────────────────────
    // A rolled bank of cloud unrolls along the enemy line like a carpet, then
    // curls back on itself and drags a mote from each foe with it as it goes.
    float F43TailWind(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color cyan=Rgb(.3f,.8f,.9f),pearl=Rgb(.6f,.6f,.64f),rose=Rgb(.8f,.5f,.58f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),laid=hit-.3f-born,turn=hit-.06f-born,gone=hit+.42f-born;
        c.Beats(formed:born+laid,act:hit-.08f,settle:hit+.12f,end:hit+.95f);
        // The carpet runs along the widest spread of the line and starts at the end nearer the caster.
        var along=c.Marks.SelectMany(a=>c.Marks.Select(b=>Places[b]-Places[a])).MaxBy(d=>d.LengthSquared());
        if(along.LengthSquared()<.5f)along=K9Dir(c).Cross(Vector3.Up);
        along.Y=0;
        if(along.Dot(c.Line)<0)along=-along;
        float yaw=Heading(along),half=Math.Max(1.7f,along.Length()*.5f+1.2f);
        var s=c.Stage(born,c.Centre,yaw);
        var start=new Vector3(-half,0,.52f);var far=new Vector3(half,0,.52f);
        var roll=s.Hub("Roll",start);
        roll.Path.AddRange([start,start,far,far,start]);roll.PathAt.AddRange([0,.12f,laid,turn,gone]);
        // It turns at the rate the floor passes under it, and swells in and shrinks out at the near end.
        roll.Animate=(piece,age)=>{
            float grow=Math.Clamp(age/.14f,.2f,1)*(age>gone-.12f?Math.Clamp((gone+.04f-age)/.16f,.2f,1):1);
            piece.Node.Basis=new Basis(SY,(piece.Node.Position.X+half)/.46f).Scaled(Vector3.One*grow);
        };
        Piece R(Piece p)=>On(p,roll);
        R(s.Add("Bank roll",Shape.Cylinder,start,.92f,2.3f,pearl,Surface.Plasma,Aim(SY))).Segments=14;
        for(int side=-1;side<=1;side+=2){
            var scroll=R(s.Add($"Scroll end {side}",Shape.Torus,start+SY*(side*1.18f),.86f,.86f,rose,Surface.Plasma,Aim(SY)));
            scroll.Thickness=.34f;scroll.Segments=16;
            R(s.Ovoid($"Scroll heart {side}",start+SY*(side*1.2f),SY,.4f,.3f,cyan,Surface.Plasma));
        }
        for(int i=0;i<3;i++){
            var band=R(s.Add($"Rain band {i}",Shape.Torus,start+SY*(-.6f+.6f*i),.96f,.96f,cyan,Surface.Plasma,Aim(SY)));
            band.Thickness=.1f;band.Segments=16;band.Lavish=i==1;
        }
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4;
            R(s.Ovoid($"Billow {i}",start+new Vector3(.4f*MathF.Cos(a),-.8f+.55f*i,.4f*MathF.Sin(a)),SY,.5f,.7f,i%2==0?pearl:rose*.8f,Surface.Plasma)).Lavish=i%2==1;
        }
        R(s.Light("Roll mist",start,2.4f,pearl,Surface.Smoke,.35f));
        // The laid cloud: each strip appears as the roll passes out and is taken up as it comes back.
        const int strips=7;
        for(int i=0;i<strips;i++){
            float x=-half+2*half*(i+.5f)/strips,passed=.12f+(laid-.12f)*(i+.5f)/strips,taken=turn+(gone-turn)*(strips-i-.5f)/strips;
            var bank=s.Floor($"Bank {i}",new(x,0,.14f),2.7f,pearl,Surface.Smoke,.8f);
            bank.Blend=Blend.Alpha;Brief(bank,passed,taken-passed,.5f);bank.FadeIn=.12f;bank.FadeOut=.12f;
            var under=s.Floor($"Underglow {i}",new(x,0,.1f),3,cyan,Surface.Stud,.3f);
            Brief(under,passed,taken-passed);under.FadeIn=.15f;under.FadeOut=.12f;under.Lavish=i%2==1;
            if(i%2==0)for(int side=-1;side<=1;side+=2){
                var puff=s.Light($"Edge {i}/{side}",new(x,side*1.25f,.4f),1.3f,rose,Surface.Smoke,.5f);
                puff.Blend=Blend.Alpha;Brief(puff,passed+.03f,taken-passed-.03f,.5f);puff.FadeOut=.12f;puff.Lavish=side>0;
            }
        }
        foreach(int m in c.Marks){
            var foot=F42Local(c.Centre,yaw,Places[m]);
            var chest=foot+SZ*(F42Body(m)*.55f);
            // The roll passes this foe on its way back and takes a mote with it.
            float pass=turn+(gone-turn)*Math.Clamp((half-foot.X)/(2*half),0,1),ride=Math.Max(.2f,gone-pass);
            var mote=s.Light($"Mote {m}",chest,1.2f,light,Surface.Spark,1);
            mote.Path.AddRange([chest,new Vector3(foot.X-.5f,foot.Y*.4f,.75f),start+SZ*.2f]);
            mote.PathAt.AddRange([0,.14f,ride]);
            Brief(mote,pass,ride+.02f,.7f);
            var thread=s.Streak($"Drag {m}",chest,new Vector3(foot.X-1.4f,foot.Y*.5f,.6f),.5f,cyan,.8f);
            Brief(thread,pass,.26f,.4f);thread.Lavish=true;
            Brief(s.Light($"Tug {m}",chest,2,light,Surface.Starburst,.9f),turn+.04f,.24f,.3f);
            Brief(s.Floor($"Slack {m}",foot+SZ*.09f,2.6f,main,Surface.Wave,.8f),turn+.06f,.42f,.2f);
        }
        s.Lasts(gone+.4f);
        return hit-.1f;
    }

    // ── Arc Spines · forked cloudlet ─────────────────────────────────────────
    // A small Y-shaped cloud forms above the caster with a rank of lightning
    // arrows nocked along each prong. The left prong looses its rank onto every
    // foe, then the right prong looses the second.
    float F43ArcSpines(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color storm=Rgb(.2f,.34f,.75f),gold=Rgb(.96f,.76f,.26f),cloud=Rgb(.56f,.46f,.52f),shade=Rgb(.38f,.32f,.42f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),loose=hit-.2f-born,land=hit-born,second=land+.2f;
        c.Beats(formed:born+.45f,act:hit-.22f,settle:hit+.22f,end:hit+.95f);
        var dir=K9Dir(c);
        float yaw=Heading(dir),high=Math.Min(3.4f,F42Body(c.Who.Id)+1.5f);
        var s=c.Stage(born,c.Source,yaw);
        var fork=new Vector3(.2f,0,high);
        Vector3 Prong(int which,float share)=>fork+new Vector3(.95f*share,which*.85f*share,.12f*share);
        int puffs=0;
        void Puff(Vector3 at,float size,Color tint){
            var puff=s.Ovoid($"Cloud {puffs}",at,SX,size,size*1.15f,tint,Surface.Plasma);
            puff.StartAt=.03f*puffs;puff.GrowFrom=.2f;puff.Duration=.24f;
            puffs++;
        }
        for(int i=0;i<3;i++)Puff(fork+new Vector3(-.95f+.42f*i,0,.03f*i),.62f+.07f*i,i%2==0?cloud:shade);
        Puff(fork,.86f,cloud);
        for(int side=-1;side<=1;side+=2)
            for(int i=1;i<=3;i++)Puff(Prong(side,i/3f),.68f-.08f*i,i%2==0?shade:cloud);
        s.Light("Storm belly",fork+new Vector3(.2f,0,-.25f),3,storm,Surface.Smoke,.5f).FadeIn=.3f;
        s.Floor("Cloud shadow",new(.2f,0,.05f),3,Rgb(.02f,.03f,.06f),Surface.Veil,.45f).Blend=Blend.Alpha;
        int count=c.Marks.Length,n=0;
        const float nocked=.3f,flight=.2f;
        foreach(int m in c.Marks){
            var foot=F42Local(c.Source,yaw,Places[m]);
            var chest=foot+SZ*(F42Body(m)*.55f);
            for(int volley=0;volley<2;volley++){
                float go=volley==0?loose:land,struck=go+flight;
                var nock=Prong(volley==0?1:-1,(n+1f)/(count+1))-SZ*.3f;
                var aim=(chest-nock).Normalized();
                var arrow=s.Add($"Arrow {m}/{volley}",Shape.FacetedBlade,nock,.16f,.8f,gold,Surface.Bronze,Aim(aim));
                arrow.Path.AddRange([nock,nock,chest]);arrow.PathAt.AddRange([0,go-nocked,struck-nocked]);
                arrow.StartAt=nocked;arrow.Duration=struck-nocked;arrow.EndAtDuration=true;arrow.FadeOut=0;arrow.FadeIn=.1f;
                var trail=s.Light($"Arrow light {m}/{volley}",nock,.7f,light,Surface.Spark,.9f);
                trail.Path.AddRange([nock,nock,chest]);trail.PathAt.AddRange([0,go-nocked,struck-nocked]);
                trail.StartAt=nocked;trail.Duration=struck-nocked;trail.EndAtDuration=true;trail.FadeOut=0;trail.Lavish=volley==1;
                Brief(s.Light($"Strike {m}/{volley}",chest,2.1f,light,Surface.Starburst,.95f),struck-.02f,.22f,.3f);
                Brief(s.Streak($"Fork {m}/{volley}",nock,chest,.4f,volley==0?light:gold,.85f),go+.02f,flight+.06f).Lavish=volley==0;
                var stuck=s.Add($"Stuck {m}/{volley}",Shape.FacetedBlade,chest-aim*.3f,.14f,.7f,gold,Surface.Bronze,Aim(aim));
                Brief(stuck,struck,.3f);stuck.FadeOut=.1f;
                Brief(s.Floor($"Ring {m}/{volley}",foot+SZ*(.09f+.02f*volley),2.4f+.5f*volley,volley==0?main:storm,Surface.Wave,.8f),struck,.4f,.2f).Lavish=volley==0;
            }
            n++;
        }
        for(int volley=0;volley<2;volley++){
            float go=volley==0?loose:land;
            Brief(s.Light($"Thunder {volley}",Prong(volley==0?1:-1,.6f),2.6f,light,Surface.Starburst,.9f),go-.02f,.2f,.3f);
            Brief(s.Light($"Sheet {volley}",fork,3.4f,storm.Lerp(Colors.White,.4f),Surface.Corona,.6f),go,.24f,.6f).Lavish=true;
        }
        s.Lasts(second+.75f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.35f,3);
        Quake(c,hit+.2f,.05f,.2f);
        return hit-.24f;
    }

    // ── Cloud Coil · serpent coil ────────────────────────────────────────────
    // A long scaled body rises out of a mist pool, loops once round the whole
    // enemy line and pulls its knot tight with a jolt. The coils hold, then
    // loosen into vapour and sink.
    float F43CloudCoil(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color pearl=Rgb(.6f,.6f,.63f),jade=Rgb(.3f,.62f,.46f),violet=Rgb(.36f,.26f,.62f),gold=Rgb(.95f,.72f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),tight=hit-born,looped=tight-.3f,slack=tight+.55f,total=tight+1.1f;
        c.Beats(formed:born+looped,act:hit-.12f,settle:hit+.14f,end:hit+1.1f);
        float yaw=Heading(K9Dir(c)),ring=c.Spread*.95f;
        var s=c.Stage(born,c.Centre,yaw);
        Ground(s,new(-ring,0,0),3,main,light,true,total);
        const int links=16;
        float step=(looped-.14f)/(links-1),arc=MathF.Tau/links;
        // Stop 0 is the pool, on the caster's side of the ring. The stops run once round from there.
        Vector3 Around(int stop,float height)=>new(ring*MathF.Cos(MathF.PI+stop*arc),ring*MathF.Sin(MathF.PI+stop*arc),height);
        // Everything rides one carrier, so drawing it in tightens the whole loop.
        var cinch=s.Hub("Cinch",Vector3.Zero);
        cinch.Sizes.AddRange([(0,1),(tight-.12f,1),(tight,.7f),(tight+.07f,.77f),(tight+.14f,.7f),(slack,.7f),(slack+.3f,.92f)]);
        cinch.Path.AddRange([Vector3.Zero,Vector3.Zero,-SZ*1.6f]);cinch.PathAt.AddRange([0,slack+.1f,slack+.5f]);
        for(int i=0;i<links;i++){
            // Link 0 is the head. Each link follows the one before round the ring, so they all arrive together.
            int stops=links-1-i;
            float emerge=.04f+i*step,rest=MathF.PI+stops*arc,girth=i==0?.74f:.66f-.012f*i;
            var at=Around(stops,.72f);
            var tangent=new Vector3(-MathF.Sin(rest),MathF.Cos(rest),0);
            var outward=new Vector3(MathF.Cos(rest),MathF.Sin(rest),0);
            var link=On(s.Hub($"Link {i}",at),cinch);
            link.Path.Add(Around(0,-1));link.PathAt.Add(emerge);
            for(int k=0;k<=stops;k++){link.Path.Add(Around(k,.72f));link.PathAt.Add(emerge+.1f+k*step);}
            if(stops==0){link.Path.Add(at);link.PathAt.Add(emerge+.2f);}
            // Built for its resting place and turned to lie along the ring wherever it is.
            link.Animate=(piece,age)=>{
                var here=piece.Node.Position;
                piece.Node.Basis=new Basis(SZ,MathF.Atan2(here.Y,here.X)-rest);
            };
            On(s.Ovoid($"Scales {i}",at,tangent,girth,ring*arc*1.25f,pearl,Surface.Ivory),link);
            On(s.Ovoid($"Belly {i}",at-SZ*(girth*.24f),tangent,girth*.8f,ring*arc*1.1f,jade,Surface.Plasma),link).Lavish=i%2==1;
            if(i%2==0&&i>0)On(s.Limb($"Fin {i}",at+SZ*(girth*.4f),at+SZ*(girth*.4f+.36f)-tangent*.14f,.3f,violet,Surface.Plasma,kind:Shape.Cone),link);
            if(i!=0)continue;
            var nose=at+tangent*.75f;
            On(s.Ovoid("Head",at+tangent*.35f+SZ*.08f,tangent,.8f,1.2f,pearl,Surface.Ivory),link);
            On(s.Ovoid("Brow",at+tangent*.3f+SZ*.36f,tangent,.5f,.7f,violet,Surface.Plasma),link);
            for(int side=-1;side<=1;side+=2){
                On(s.Light($"Eye {side}",at+tangent*.62f+outward*(side*.26f)+SZ*.26f,.4f,light,Surface.Spark,1),link);
                On(s.Limb($"Whisker {side}",nose+outward*(side*.2f),nose+outward*(side*.8f)+tangent*.5f+SZ*.3f,.07f,gold,Surface.Bronze),link).Segments=6;
                On(s.Limb($"Horn {side}",at+outward*(side*.2f)+SZ*.4f,at+outward*(side*.34f)-tangent*.4f+SZ*.85f,.16f,gold,Surface.Bronze,kind:Shape.Cone),link);
            }
        }
        Brief(s.Light("Knot",Around(0,.9f),3.4f,light,Surface.Starburst,1),tight-.03f,.32f,.3f);
        Brief(s.Floor("Cinch ring",new(0,0,.12f),2*ring+2,main,Surface.Wave,.9f),tight,.5f,1.25f);
        Brief(s.Floor("Bind",new(0,0,.1f),1.6f*ring,light,Surface.Fracture,.6f),tight,.8f);
        for(int i=0;i<8;i++){
            var vapour=s.Light($"Vapour {i}",Around(i*2,.7f)*.72f,2.2f,pearl.Lerp(Colors.White,.3f),Surface.Smoke,.5f);
            vapour.Blend=Blend.Alpha;Brief(vapour,slack+.03f*i,.6f,.6f);vapour.Travel=SZ*.9f;vapour.Lavish=i%2==1;
        }
        s.Lasts(total);
        foreach(int m in c.Marks){
            var held=c.Stage(hit,Places[m]);
            float tall=F42Body(m);
            Brief(held.Light("Squeeze",new(0,0,tall*.55f),2.4f,light,Surface.Starburst,.9f),0,.26f,.3f);
            Brief(held.Floor("Held",new(0,0,.1f),2.8f,main,Surface.Wave,.85f),0,.45f,1.3f);
            for(int i=0;i<2;i++){
                var loop=held.Add($"Loop {i}",Shape.Torus,new(0,0,tall*(.3f+.3f*i)),1.5f,1.5f,i==0?jade:violet,Surface.Plain,default,.5f);
                loop.Thickness=.06f;loop.Segments=20;Brief(loop,.03f*i,.5f,1.4f);loop.Lavish=i==1;
            }
            held.Lasts(.6f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.45f,5);
        Scatter(fx,c.Pal,Up*.5f,0,.8f,30);
        Quake(c,born+.06f,.05f,.4f);
        return hit-.2f;
    }

    // ── Storm Net · kite net (Light) ─────────────────────────────────────────
    // Four white kites climb from the corners of the enemy line carrying a net
    // of gold wire between them. The kites dive, the net drops over the line and
    // every knot sparks pale sky light as the wires draw tight.
    float F43StormNet(Casting c)
    {
        c.Tone=null;
        Color main=c.Main;
        Color kite=Rgb(.74f,.73f,.67f),wire=Rgb(.9f,.68f,.22f),sky=Rgb(.6f,.84f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),dive=hit-.2f-born,caught=hit-born,total=caught+1.05f;
        c.Beats(formed:born+.6f,act:hit-.2f,settle:hit+.14f,end:hit+1.05f);
        var along=c.Marks.SelectMany(a=>c.Marks.Select(b=>Places[b]-Places[a])).MaxBy(d=>d.LengthSquared());
        if(along.LengthSquared()<.5f)along=K9Dir(c).Cross(Vector3.Up);
        along.Y=0;
        // The net is only as deep as the line it covers and climbs no higher than an enemy's headroom allows, so the
        // upstage kites stay under the top edge.
        var crosswise=new Vector3(-along.Z,0,along.X).Normalized();
        float yaw=Heading(along),wide=c.Spread*.9f,deep=1.2f+c.Marks.Max(mark=>Math.Abs((Places[mark]-c.Centre).Dot(crosswise))),top=c.Who.Enemy?3.1f:2.5f;
        const float drape=1;
        var s=c.Stage(born,c.Centre,yaw);
        s.Floor("Net shadow",new(0,0,.05f),2*wide+1,Rgb(.03f,.03f,.05f),Surface.Veil,.4f).Blend=Blend.Alpha;
        // The net is one carrier: it climbs with the kites, drops on the dive and draws in.
        var net=s.Hub("Net",Vector3.Zero);
        net.Path.AddRange([new(0,0,.2f),new(0,0,top-.4f),new(0,0,top-.4f),new(0,0,drape),new(0,0,drape-.1f),new(0,0,drape)]);
        net.PathAt.AddRange([.05f,.55f,dive,caught,caught+.06f,caught+.14f]);
        net.Sizes.AddRange([(0,.6f),(.55f,1),(caught,1),(caught+.16f,.86f),(caught+.6f,.86f)]);
        const int lines=5;
        for(int i=0;i<lines;i++){
            float f=i/(lines-1f)*2-1;
            var across=On(s.Limb($"Wire across {i}",new(f*wide,-deep,0),new(f*wide,deep,0),.15f,wire,Surface.Bronze),net);
            across.Segments=6;across.StartAt=.1f+.02f*i;
            var lengthwise=On(s.Limb($"Wire along {i}",new(-wide,f*deep,0),new(wide,f*deep,0),.15f,wire,Surface.Bronze),net);
            lengthwise.Segments=6;lengthwise.StartAt=.1f+.02f*i;
        }
        for(int i=0;i<lines;i++)
        for(int j=0;j<lines;j++){
            var knot=On(s.Light($"Knot {i}/{j}",new((i/(lines-1f)*2-1)*wide,(j/(lines-1f)*2-1)*deep,0),.6f,sky,Surface.Spark,1),net);
            Brief(knot,caught-.02f+.015f*(i+j),.5f,.4f);knot.Lavish=(i+j)%2==1;
        }
        int k=0;
        for(int sx=-1;sx<=1;sx+=2)
        for(int sy=-1;sy<=1;sy+=2){
            var corner=new Vector3(sx*wide,sy*deep,0);
            var aloft=corner*1.12f+SZ*(top+.15f);
            var grounded=corner*1.35f+SZ*1.05f;
            var hub=s.Hub($"Kite {k}",aloft);
            hub.Path.AddRange([corner+SZ*.3f,aloft,aloft,grounded,grounded+SZ*.25f]);
            hub.PathAt.AddRange([.05f+.03f*k,.55f+.03f*k,dive,caught,caught+.5f]);
            float sway=k*1.7f;
            hub.Animate=(piece,age)=>piece.Node.Position+=new Vector3(0,0,.1f*MathF.Sin(age*5+sway));
            // A lit white diamond that reads from every side: a short cone over a long one, a gold spar ring where
            // they meet, a tail of bows and the string to its corner of the net.
            var sail=On(s.Limb($"Sail {k}",aloft,aloft+SZ*.4f,1,kite,Surface.Plain,kind:Shape.Cone),hub);
            sail.Segments=6;
            var keel=On(s.Limb($"Keel {k}",aloft,aloft-SZ,1,kite,Surface.Plain,kind:Shape.Cone),hub);
            keel.Segments=6;
            var ring=On(s.Add($"Spar {k}",Shape.Torus,aloft,1.04f,1.04f,wire,Surface.Bronze),hub);
            ring.Thickness=.1f;ring.Segments=12;
            On(s.Streak($"Tail {k}",aloft-SZ*2.2f,aloft-SZ*.9f,.3f,sky,.8f),hub);
            for(int bow=0;bow<2;bow++)On(s.Light($"Bow {k}/{bow}",aloft-SZ*(1.3f+.45f*bow),.3f,sky,Surface.Starburst,.9f),hub).Lavish=bow==1;
            On(s.Streak($"String {k}",corner+SZ*(top-.4f),aloft-SZ*.2f,.16f,wire,.9f),hub);
            k++;
        }
        Brief(s.Light("Caught",new(0,0,drape+.2f),2*wide+2,sky,Surface.Starburst,.8f),caught-.03f,.34f,.3f);
        Brief(s.Floor("Draw tight",new(0,0,.1f),2*wide+3,main,Surface.Wave,.85f),caught,.5f,1.25f);
        s.Lasts(total);
        foreach(int m in c.Marks){
            var held=c.Stage(hit,Places[m]);
            float tall=F42Body(m);
            Brief(held.Light("Snared",new(0,0,tall*.55f),2.3f,sky,Surface.Starburst,.9f),0,.26f,.3f);
            Brief(held.Floor("Pegged",new(0,0,.09f),2.6f,wire,Surface.Wave,.8f),.02f,.42f,1.3f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.4f;
                var mote=held.Light($"Lost pace {i}",new(.4f*MathF.Cos(a),.4f*MathF.Sin(a),tall*.5f),.4f,sky,Surface.Spark,.95f);
                Brief(mote,.08f+.06f*i,.6f);mote.Travel=SZ*1.5f;mote.Lavish=i>0;
            }
            held.Lasts(.8f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        return hit-.24f;
    }

    // ── Beak Snap · horn beak ────────────────────────────────────────────────
    // A hooked horn beak hinges wide beside the target, on the turtle's side,
    // and snaps shut on it with a burst of spray.
    float F44BeakSnap(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color horn=Rgb(.8f,.66f,.28f),ridge=Rgb(.58f,.44f,.18f),kelp=Rgb(.2f,.5f,.3f),coral=Rgb(.9f,.45f,.52f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.32f),snap=hit-born;
        foreach(int m in c.Marks){
            float bite=F42Body(m)*.55f;
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2.4f,Rgb(.02f,.04f,.05f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var hinge=new Vector3(-1.05f,0,bite);
            for(int jaw=0;jaw<2;jaw++){
                int up=jaw==0?1:-1;
                // A turn about the left axis by a negative angle lifts the upper jaw. The lower drops the other way.
                float open=jaw==0?-40:32;
                var hub=s.Hub(jaw==0?"Upper beak":"Lower beak",hinge);
                hub.Hinge=SY;hub.Turn.AddRange([(0,open*.6f),(snap-.14f,open),(snap,0),(snap+.04f,open*.16f),(snap+.1f,0)]);
                hub.GrowFrom=.25f;hub.Duration=.12f;
                Vector3[] line=[hinge+SZ*(.1f*up),hinge+new Vector3(.5f,0,.34f*up),hinge+new Vector3(jaw==0?1:.85f,0,.3f*up),
                    jaw==0?hinge+new Vector3(1.36f,0,-.16f):hinge+new Vector3(1.06f,0,.04f)];
                for(int j=1;j<line.Length;j++){
                    bool point=j==line.Length-1;
                    var span=On(s.Limb($"Beak {jaw}/{j}",line[j-1],line[j],(jaw==0?.6f:.48f)-.1f*j,j==1?ridge:horn,Surface.Ivory,kind:point?Shape.Cone:Shape.Cylinder),hub);
                    span.Segments=10;span.StartAt=.02f*j;
                    if(!point)On(s.Ovoid($"Knuckle {jaw}/{j}",line[j],SZ,(jaw==0?.56f:.44f)-.1f*j,(jaw==0?.5f:.4f)-.08f*j,horn,Surface.Ivory),hub).Lavish=j==2;
                }
                On(s.Ovoid($"Cheek {jaw}",hinge+SZ*(.14f*up),SX,.66f,.7f,ridge,Surface.Ivory),hub);
            }
            var gum=s.Ovoid("Gum",hinge+new Vector3(.3f,0,0),SX,.4f,.7f,coral,Surface.Plasma);
            gum.GrowFrom=.3f;gum.Duration=.12f;
            for(int i=0;i<2;i++){
                var frond=s.Limb($"Kelp {i}",hinge+new Vector3(-.1f,(i*2-1)*.28f,.1f),hinge+new Vector3(-.3f,(i*2-1)*.4f,-.6f),.12f,kelp,Surface.Bark);
                frond.Segments=6;frond.StartAt=.04f;frond.Lavish=i==1;
            }
            var mouth=new Vector3(.1f,0,bite);
            Brief(s.Light("Snap",mouth,2.4f,light,Surface.Starburst,.95f),snap-.02f,.22f,.3f);
            Brief(s.Floor("Spray ring",new(0,0,.09f),2.8f,main,Surface.Wave,.8f),snap,.4f,.2f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.4f;
                var drop=s.Light($"Spray {i}",mouth,.36f,Rgb(.85f,.94f,1),Surface.Spark,.95f);
                Arc(drop,mouth,mouth+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),-.5f),.7f,6);
                Brief(drop,snap+.01f*i,.36f);drop.Lavish=i>2;
            }
            var mist=s.Light("Mist",mouth,1.8f,Rgb(.8f,.9f,1),Surface.Smoke,.4f);
            Brief(mist,snap+.02f,.5f,.6f);mist.Travel=SZ*.5f;
            s.Lasts(snap+.5f);
        }
        return hit;
    }

    // ── Barnacle Bucklers · shell scutes ─────────────────────────────────────
    // One barnacled shell plate the size of a buckler rises edge-on from a tide
    // pool in front of each ally, turns to face the enemy and locks upright.
    // The pools drain as the plates sink.
    float F44BarnacleBucklers(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color shell=Rgb(.3f,.46f,.3f),dark=Rgb(.2f,.32f,.22f),cream=Rgb(.6f,.57f,.47f),tide=Rgb(.2f,.46f,.72f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.93f),locked=hit-born,total=locked+.95f;
        c.Beats(formed:born+.45f,act:hit-.18f,settle:hit+.1f,end:hit+.95f);
        var toward=c.Facing.Normalized();
        int n=0;
        foreach(int m in c.Marks){
            // Each ally's stage starts a little after the last, so times are taken from its own start.
            float wait=.04f*n,click=locked-wait,tall=F42Body(m),mid=Math.Min(1.1f,tall*.5f);
            var s=c.Stage(born+wait,Places[m]+toward*1.05f,Heading(toward));
            var stain=s.Floor("Pool",new(0,0,.05f),1.9f,Rgb(.01f,.04f,.08f),Surface.Veil,.85f);
            stain.Blend=Blend.Alpha;stain.FadeIn=.12f;
            var whirl=s.Floor("Whirl",new(0,0,.07f),2.2f,tide,Surface.Accretion,.7f);
            whirl.FadeIn=.2f;whirl.SpinDegreesPerSecond=-90;
            var shore=s.Floor("Shore",new(0,0,.08f),1.9f,main,Surface.Wave,.55f);
            shore.FadeIn=.2f;shore.Lavish=true;
            foreach(var water in new[]{stain,whirl,shore})
                water.Sizes.AddRange([(0,.4f),(.22f,1),(click+.45f,1),(click+.8f,.2f)]);
            Brief(s.Floor("Ripple",new(0,0,.09f),2.6f,light,Surface.Wave,.7f),.1f,.6f,.25f).Lavish=true;
            var centre=new Vector3(0,0,mid);
            var plate=s.Hub("Scute",centre);
            plate.Path.AddRange([centre-SZ*(mid+.9f),centre,centre,centre-SZ*(mid+1)]);
            plate.PathAt.AddRange([.06f,.36f,click+.5f,click+.82f]);
            plate.Hinge=SZ;plate.Turn.AddRange([(0,90),(click-.2f,90),(click,0),(click+.05f,-7),(click+.11f,0)]);
            Piece P(Piece p)=>On(p,plate);
            P(s.Ovoid("Scute shell",centre,SX,1.2f,.3f,shell,Surface.Ivory));
            P(s.Ovoid("Boss",centre+SX*.12f,SX,.56f,.22f,dark,Surface.Ivory));
            var rim=P(s.Add("Scute rim",Shape.Torus,centre,1.2f,1.2f,tide,Surface.Plasma,Aim(SX)));
            rim.Thickness=.09f;rim.Segments=18;
            for(int i=0;i<3;i++){
                float a=i*2.1f+.5f;
                var foot=centre+new Vector3(.12f,.36f*MathF.Cos(a),.36f*MathF.Sin(a));
                P(s.Limb($"Barnacle {i}",foot,foot+SX*.2f,.24f,cream,Surface.Ivory,kind:Shape.Cone)).Lavish=i>0;
            }
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.8f;
                var seam=P(s.Limb($"Seam {i}",centre+SX*.14f,centre+new Vector3(.1f,.56f*MathF.Cos(a),.56f*MathF.Sin(a)),.05f,dark,Surface.Ivory));
                seam.Segments=6;seam.Lavish=i%2==1;
            }
            Brief(s.Light("Lock",centre+SX*.2f,1.9f,light,Surface.Starburst,.9f),click-.02f,.22f,.3f);
            Brief(s.Floor("Set",new(0,0,.1f),2.6f,main,Surface.Wave,.8f),click,.4f,.25f);
            // The ally stands just behind the plate.
            var ally=new Vector3(-1.05f,0,0);
            Brief(s.Light("Guarded",ally+SZ*(tall*.55f),2.3f,light,Surface.Corona,.7f),click,.5f,.5f);
            Brief(s.Floor("Ward",ally+SZ*.08f,2.6f,tide,Surface.Wave,.8f),click+.03f,.45f,.3f);
            var crest=s.Add("Ward shell",Shape.Sphere,ally+SZ*(tall*.55f),1.8f,tall+.4f,tide,Surface.Plasma,default,.18f);
            crest.Segments=18;Brief(crest,click,.6f,.7f);crest.UvScroll=new(.08f,.14f);crest.Lavish=true;
            s.Lasts(total-wait);
            n++;
        }
        return hit-.2f;
    }

    // ── Reef Rush · drift log (Wind) ─────────────────────────────────────────
    // A jade swell runs in under the turtle with a pale drift log riding beside
    // it. The log rams end-on into the target as the blow lands, rolls over it
    // and pins it, and is carried off on the backwash.
    float F44ReefRush(Casting c)
    {
        c.Tone=null;
        Color timber=Rgb(.6f,.55f,.36f),heart=Rgb(.42f,.36f,.22f),jade=Rgb(.2f,.62f,.45f),weed=Rgb(.3f,.6f,.2f),foam=Rgb(.8f,.95f,.86f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.56f),ram=hit-born;
        float reach=Math.Clamp(c.Line.Length()-.6f,1.6f,4.6f);
        foreach(int m in c.Marks){
            float top=F42Body(m);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Wet",new(-.6f,0,.05f),3.4f,Rgb(.01f,.05f,.04f),Surface.Veil,.6f).Blend=Blend.Alpha;
            // The swell: a jade crest that runs in along the turtle's lane and falls back.
            var crestStart=new Vector3(-reach,0,.28f);var crestEnd=new Vector3(-.45f,0,.34f);
            var crest=s.Hub("Swell",crestStart);
            crest.Path.AddRange([crestStart,crestEnd,crestEnd+SX*.25f,crestStart*.7f+SZ*.1f]);
            crest.PathAt.AddRange([0,ram,ram+.1f,ram+.85f]);
            crest.Sizes.AddRange([(0,.5f),(.2f,1),(ram,1.15f),(ram+.4f,.8f),(ram+.85f,.4f)]);
            On(s.Ovoid("Crest",crestStart,SY,.62f,2.7f,jade,Surface.Plasma),crest);
            On(s.Ovoid("Crest lip",crestStart+new Vector3(.2f,0,.22f),SY,.3f,2.4f,foam*.7f,Surface.Plasma),crest);
            On(s.Floor("Swell body",crestStart+new Vector3(-.9f,0,-.2f),3.2f,jade,Surface.Smoke,.6f),crest).Blend=Blend.Alpha;
            On(s.Floor("Swell sheen",crestStart+new Vector3(-.6f,0,-.16f),3,jade,Surface.Wave,.5f),crest).Lavish=true;
            for(int i=0;i<2;i++)
                On(s.Light($"Spume {i}",crestStart+new Vector3(.25f,(i*2-1)*.8f,.4f),1.1f,foam,Surface.Smoke,.5f),crest).Lavish=i==1;
            // The log rides beside the lane, swings in to ram end-on, rolls up over the target and lies across it.
            var ride=new Vector3(-reach+.4f,.95f,.62f);
            var strike=new Vector3(-1.2f,0,Math.Min(1.1f,top*.5f));
            var over=new Vector3(.1f,0,top+.1f);
            var pin=new Vector3(.15f,0,Math.Max(.7f,top*.62f));
            var off=new Vector3(-reach*.6f,-.9f,.3f);
            var log=s.Hub("Drift log",ride);
            log.Path.AddRange([ride,ride.Lerp(strike,.6f)+SZ*.12f,strike,over,pin,pin,off]);
            log.PathAt.AddRange([0,ram*.55f,ram,ram+.12f,ram+.22f,ram+.52f,ram+.9f]);
            log.Hinge=SZ;log.Turn.AddRange([(0,0),(ram+.02f,0),(ram+.2f,90),(ram+.52f,90),(ram+.9f,60)]);
            log.GrowFrom=.3f;log.Duration=.14f;
            Piece L(Piece p)=>On(p,log);
            L(s.Limb("Trunk",ride-SX*1.1f,ride+SX*1.1f,.5f,timber,Surface.Bark)).Segments=10;
            for(int side=-1;side<=1;side+=2){
                L(s.Add($"Cut end {side}",Shape.Cylinder,ride+SX*(side*1.1f),.46f,.06f,heart,Surface.Plain,Aim(SX))).Segments=10;
                var growth=L(s.Add($"Bark ring {side}",Shape.Torus,ride+SX*(side*.98f),.5f,.5f,heart,Surface.Bark,Aim(SX)));
                growth.Thickness=.14f;growth.Segments=12;growth.Lavish=side>0;
            }
            L(s.Limb("Stub",ride+new Vector3(.3f,0,.2f),ride+new Vector3(.5f,.1f,.6f),.16f,timber*.9f,Surface.Bark,kind:Shape.Cone));
            L(s.Limb("Snag",ride+new Vector3(-.5f,.1f,.18f),ride+new Vector3(-.75f,.34f,.5f),.14f,heart,Surface.Bark,kind:Shape.Cone)).Lavish=true;
            for(int i=0;i<3;i++){
                var hang=ride+new Vector3(-.7f+.6f*i,.2f*(i%2==0?1:-1),.2f);
                L(s.Limb($"Weed {i}",hang,hang+new Vector3(-.2f,.12f*(i-1),-.6f),.1f,weed,Surface.Plasma)).Lavish=i==1;
                L(s.Ovoid($"Weed pod {i}",hang,SX,.22f,.3f,weed*1.15f,Surface.Plasma)).Lavish=i!=0;
            }
            var struck=new Vector3(0,0,Math.Min(1.1f,top*.5f));
            Brief(s.Light("Ram",struck,2.8f,foam,Surface.Starburst,.95f),ram-.02f,.24f,.3f);
            Brief(s.Floor("Break",new(0,0,.1f),3.6f,jade,Surface.Wave,.9f),ram,.45f,.15f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.6f;
                var drop=s.Light($"Spray {i}",struck,.4f,foam,Surface.Spark,.95f);
                Arc(drop,struck,struck+new Vector3(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),-.6f),.9f,6);
                Brief(drop,ram+.01f*i,.4f);drop.Lavish=i>1;
            }
            Brief(s.Floor("Pinned",new(0,0,.11f),2.4f,weed,Surface.Wave,.8f),ram+.22f,.36f,1.4f).Lavish=true;
            // The backwash draws back the way the swell came.
            var wash=s.Floor("Backwash",new(-.8f,0,.09f),4.4f,jade,Surface.Wave,.7f);
            Brief(wash,ram+.4f,.5f,1.5f);wash.Travel=-SX*1.2f;
            var mist=s.Light("Mist",struck,2.2f,foam,Surface.Smoke,.4f);
            Brief(mist,ram+.03f,.6f,.6f);mist.Travel=SZ*.6f;
            s.Lasts(ram+.95f);
        }
        Quake(c,hit+.22f,.04f,.2f);
        return hit;
    }

    // ── Sea Fortress · shell lighthouse ──────────────────────────────────────
    // A lighthouse rises from a tide pool among the enemy on a low green hump.
    // At the hit the whole turtle shell heaves up under it and the surge breaks
    // over every foe. The lamp room turns and its beam sweeps round to the
    // party as a guarding sheen, then the shell sinks.
    float F44SeaFortress(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color shell=Rgb(.26f,.42f,.28f),plate=Rgb(.18f,.3f,.22f),cream=Rgb(.6f,.57f,.47f),wash=Rgb(.6f,.6f,.58f),red=Rgb(.72f,.16f,.14f),lamp=Rgb(1,.8f,.3f),iron=Rgb(.16f,.17f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),heave=hit-born,sweep=heave+.1f,swept=heave+.5f,total=heave+1.15f;
        c.Beats(formed:born+.6f,act:hit-.12f,settle:hit+.14f,end:hit+1.15f);
        var seat=K9Open(c.Centre,1.8f,new Vector3(0,0,-1));
        // Forward on this stage points home, so the beam ends its sweep on the party.
        var home=c.Source-seat;home.Y=0;
        var toward=home.Length()>.5f?home.Normalized():-K9Dir(c);
        float size=c.Who.Enemy?.86f:1,reach=Math.Max(3,home.Length())/size;
        var s=c.Stage(born,seat,Heading(toward),size);
        Ground(s,Vector3.Zero,5,main,light,true,total);
        var rise=s.Hub("Rise",Vector3.Zero);
        rise.Path.AddRange([-SZ*4.1f,-SZ*.85f,-SZ*.85f,Vector3.Zero,SZ*.14f,Vector3.Zero,Vector3.Zero,-SZ*4.3f]);
        rise.PathAt.AddRange([.05f,.5f,heave-.12f,heave,heave+.06f,heave+.14f,heave+.75f,heave+1.1f]);
        Piece R(Piece p)=>On(p,rise);
        R(s.Ovoid("Shell",new(0,0,.1f),SZ,3.5f,2.4f,shell,Surface.Ivory)).Segments=24;
        var rim=R(s.Add("Shell rim",Shape.Torus,new(0,0,.18f),3.5f,3.5f,cream,Surface.Ivory));
        rim.Thickness=.07f;rim.Segments=28;
        R(s.Ovoid("Crown scute",new(0,0,1.22f),SZ,1.3f,.3f,plate,Surface.Ivory));
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.3f;
            var scute=R(s.Ovoid($"Scute {i}",new(1.05f*MathF.Cos(a),1.05f*MathF.Sin(a),.92f),new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),1),.95f,.26f,plate,Surface.Ivory));
            scute.StartAt=.03f*i;scute.Lavish=i%2==1;
            if(i%2==0){
                var foot=new Vector3(1.55f*MathF.Cos(a+.4f),1.55f*MathF.Sin(a+.4f),.5f);
                R(s.Limb($"Barnacle {i}",foot,foot+new Vector3(.16f*MathF.Cos(a+.4f),.16f*MathF.Sin(a+.4f),.2f),.3f,cream,Surface.Ivory,kind:Shape.Cone));
            }
        }
        for(int side=-1;side<=1;side+=2)
            R(s.Ovoid($"Flipper {side}",new(.9f,side*1.75f,.12f),new(.5f,side,0),.9f,1.5f,plate,Surface.Ivory)).Lavish=side>0;
        // The lighthouse: three courses in whitewash and red, a gallery, the lamp room and its roof.
        float[] widths=[.86f,.76f,.66f];
        float level=1.25f;
        for(int i=0;i<3;i++){
            float tall=i==1?.42f:.62f;
            var drum=R(s.Add($"Tower {i}",Shape.Cylinder,new(0,0,level+tall*.5f),widths[i],tall+.02f,i==1?red:wash,Surface.Masonry));
            drum.Segments=12;drum.StartAt=.1f+.03f*i;
            level+=tall;
        }
        var gallery=R(s.Add("Gallery",Shape.Torus,new(0,0,level),.84f,.84f,iron,Surface.Bronze));
        gallery.Thickness=.14f;gallery.Segments=16;
        var lampAt=new Vector3(0,0,level+.24f);
        // The beam starts pointing away from the party and comes round to it.
        var room=R(s.Hub("Lamp room",lampAt));
        room.Hinge=SZ;room.Turn.AddRange([(0,180),(sweep,180),(swept,0),(swept+.3f,-28)]);
        On(s.Add("Lamp",Shape.Cylinder,lampAt,.44f,.4f,lamp,Surface.Plasma),room).Segments=10;
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.4f;
            var post=On(s.Limb($"Mullion {i}",lampAt+new Vector3(.25f*MathF.Cos(a),.25f*MathF.Sin(a),-.22f),lampAt+new Vector3(.25f*MathF.Cos(a),.25f*MathF.Sin(a),.22f),.05f,iron,Surface.Bronze),room);
            post.Segments=6;post.Lavish=i%2==1;
        }
        R(s.Limb("Roof",new(0,0,level+.44f),new(0,0,level+.82f),.6f,red,Surface.Masonry,kind:Shape.Cone)).Segments=12;
        R(s.Ovoid("Finial",new(0,0,level+.84f),SZ,.12f,.14f,lamp,Surface.Bronze));
        var glass=On(s.Light("Lamp light",lampAt,1.6f,lamp,Surface.Corona,.85f),room);
        glass.StartAt=.5f;glass.FadeIn=.2f;
        var beam=On(s.Streak("Beam",lampAt+SX*.2f,new Vector3(reach,0,1.1f),1.5f,lamp,.6f),room);
        beam.StartAt=.55f;beam.FadeIn=.25f;
        var core=On(s.Streak("Beam core",lampAt+SX*.2f,new Vector3(reach*.8f,0,1.4f),.5f,Colors.White.Lerp(lamp,.4f),.7f),room);
        core.StartAt=.55f;core.FadeIn=.25f;core.Lavish=true;
        Brief(s.Floor("Surge",new(0,0,.12f),9,main,Surface.Wave,.9f),heave,.7f,.12f);
        Brief(s.Floor("Second surge",new(0,0,.14f),7,light,Surface.Wave,.7f),heave+.14f,.7f,.12f).Lavish=true;
        Brief(s.Light("Breach",new(0,0,.8f),7,light,Surface.Starburst,1),heave-.03f,.36f,.3f);
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8+.2f;
            var jet=s.Streak($"Spout {i}",new(1.7f*MathF.Cos(a),1.7f*MathF.Sin(a),.1f),new(2.2f*MathF.Cos(a),2.2f*MathF.Sin(a),1.9f+.3f*(i%3)),.6f,i%2==0?main:Rgb(.85f,.95f,1),.85f);
            Brief(jet,heave+.01f*i,.42f,.4f);jet.Lavish=i%2==1;
        }
        var spume=s.Light("Spume",new(0,0,.8f),6,Rgb(.8f,.9f,1),Surface.Smoke,.45f);
        Brief(spume,heave+.03f,.9f,.6f);spume.Travel=SZ*.8f;
        s.Lasts(total);
        foreach(int m in c.Marks){
            var thrown=c.Stage(hit,Places[m]);
            float tall=F42Body(m);
            Brief(thrown.Light("Swamped",new(0,0,tall*.5f),2.5f,light,Surface.Starburst,.9f),0,.26f,.3f);
            Brief(thrown.Floor("Wash",new(0,0,.1f),3.2f,main,Surface.Wave,.85f),0,.5f,.2f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.6f;
                var drop=thrown.Light($"Spray {i}",new(0,0,tall*.5f),.4f,Rgb(.85f,.95f,1),Surface.Spark,.95f);
                Arc(drop,new(0,0,tall*.5f),new(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.1f),.9f,6);
                Brief(drop,.02f*i,.42f);drop.Lavish=i>0;
            }
            thrown.Lasts(.65f);
        }
        // The beam's sheen on each of the caster's side, as it comes round.
        int n=0;
        foreach(var foot in F42Side(c)){
            var guard=c.Stage(hit+.28f+.05f*n,foot);
            Brief(guard.Floor("Lamp ring",new(0,0,.08f),2.8f,lamp,Surface.Wave,.85f),0,.6f,.2f);
            var sheen=guard.Add("Sheen",Shape.Sphere,new(0,0,1),1.9f,2.4f,lamp,Surface.Plasma,default,.2f);
            sheen.Segments=18;Brief(sheen,0,.7f,.6f);sheen.UvScroll=new(.1f,.14f);
            Brief(guard.Light("Guard light",new(0,0,1.1f),2.4f,lamp,Surface.Corona,.7f),0,.5f,.5f);
            var buckler=guard.Ovoid("Guard scute",new(.75f,0,.9f),SX,.7f,.18f,shell,Surface.Ivory);
            Brief(buckler,.04f,.6f,.3f);buckler.FadeOut=.1f;buckler.Lavish=true;
            guard.Lasts(.8f);
            n++;
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,36,true);
        Quake(c,born+.06f,.06f,.4f);
        return hit-.15f;
    }
}
