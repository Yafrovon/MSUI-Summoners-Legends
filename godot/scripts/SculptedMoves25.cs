using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The family's own basics, second skills and alternate signatures of the Peak
// Drake (75), the Scale Warden (76) and the Flame Channeler (77). Each is written
// once in the colours of its subject and regraded for the caster's element. A
// move that one element owns sets c.Tone to null and is drawn in that element.
public partial class Valley
{
    static Sculptor[] Moves25Table()=>[
        new("shelf:kind:75:0","charged hailstone",(v,c)=>v.F75HailSpit(c),.05f),
        new("shelf:kind:75:1:Nova","snow cornice",(v,c)=>v.F75Cornice(c),.1f),
        new("shelf:kind:75:1:Drain","flag cairn",(v,c)=>v.F75ThinAir(c),.06f),
        new("shelf:kind:75:1:Strip","ice lens",(v,c)=>v.F75WingBuffet(c),.08f),
        new("kind:75:2:Meteor","scree drake",(v,c)=>v.F75DiveBomb(c),.24f),
        new("kind:76:0","wyrmtooth war pick",(v,c)=>v.F76ToothPick(c),.07f,CastMode.Close),
        new("kind:76:1:Rally","scale gong",(v,c)=>v.F76ScaleGong(c),0),
        new("kind:76:1:Mark","dragonbone horn",(v,c)=>v.F76BroodCall(c),.06f),
        new("kind:76:2:Bastion","dorsal ridge",(v,c)=>v.F76ScaleWall(c),.2f),
        new("kind:76:2:Execute","winged pike",(v,c)=>v.F76DragonPike(c),.22f,CastMode.Close),
        new("shelf:kind:77:0","ember beads",(v,c)=>v.F77EmberBead(c),.05f),
        new("shelf:kind:77:1:Nova","sealing wax and signet",(v,c)=>v.F77FlashSeal(c),.1f),
        new("shelf:kind:77:1:Volley","cinder orrery",(v,c)=>v.F77CinderBolts(c),.09f),
        new("kind:77:1:Strip","vellum scroll",(v,c)=>v.F77BurnAway(c),.07f),
        new("kind:77:2:Meteor","brass sun",(v,c)=>v.F77Sunfall(c),.26f)];

    // A world point in the axes of a stage that stands at origin with this yaw.
    static Vector3 F75Local(Vector3 origin,float yaw,Vector3 world,float scale=1)
    {
        var d=world-origin;
        float cos=MathF.Cos(yaw),sin=MathF.Sin(yaw);
        return new Vector3(d.X*cos-d.Z*sin,-d.X*sin-d.Z*cos,d.Y)/scale;
    }
    // Open floor upstage of a point. The space behind the party is off the view and the space upstage of it is not.
    Vector3 F75Upstage(Vector3 near,float back,float reach)=>K9Open(near+new Vector3(0,0,-back),reach,new Vector3(0,0,-1));
    float F75Body(int id)=>Math.Clamp(bodies.GetValueOrDefault(id,1.8f),1.2f,2.6f);

    // ── Peak Drake · Hail Spit · charged hailstone ──────────────────────────
    // A fist of ice with a spark turning in its core is spat at the target and
    // shatters there into a ring of crackling splinters.
    float F75HailSpit(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ice=Rgb(.4f,.56f,.74f),gold=Rgb(1,.8f,.3f),granite=Rgb(.36f,.3f,.46f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.55f),land=hit-born,spit=Math.Max(.1f,land-.24f);
        c.Beats(formed:born+.14f,act:born+spit,settle:hit+.06f,end:hit+.7f);
        var dir=K9Dir(c);
        var s=c.Stage(born,Vector3.Zero);
        var mouth=W(c.Source+dir*.55f)+SZ*(F75Body(c.Who.Id)*.72f);
        var flat=W(dir);
        foreach(int m in c.Marks){
            var floor=W(Places[m]);
            var aim=floor+SZ*Math.Min(1.3f,F75Body(m)*.6f);
            var stone=s.Hub($"Hail {m}",mouth);
            stone.Path.Add(mouth);stone.PathAt.Add(0);
            for(int k=0;k<=8;k++){
                float f=k/8f;
                stone.Path.Add(mouth.Lerp(aim,f)+SZ*(4*f*(1-f)*.5f));stone.PathAt.Add(spit+(land-spit)*f);
            }
            stone.Sizes.AddRange([(0,.2f),(.12f,1)]);
            stone.Duration=land+.02f;stone.EndAtDuration=true;
            Piece H(Piece p)=>On(p,stone);
            H(s.Ovoid($"Stone {m}",mouth,SZ,.4f,.4f,ice,Surface.Ivory));
            for(int i=0;i<3;i++){
                float a=i*2.1f+.4f;
                var o=new Vector3(MathF.Cos(a),MathF.Sin(a),.5f*(i-1)).Normalized();
                H(s.Limb($"Facet {m}/{i}",mouth+o*.08f,mouth+o*.3f,.2f,granite,Surface.Runestone,kind:Shape.Cone)).Segments=6;
            }
            H(s.Ovoid($"Rime {m}",mouth,SZ,.5f,.5f,main,Surface.Plasma,.3f));
            var core=H(s.Light($"Core {m}",mouth,.5f,gold,Surface.Spark,.95f));
            core.SpinDegreesPerSecond=420;
            var fork=H(s.Streak($"Charge {m}",mouth-flat*.3f,mouth+flat*.3f,.2f,gold,.9f));
            fork.FlashEvery=.09f;fork.FlashOn=.05f;fork.JitterDegrees=50;
            var trail=H(s.Streak($"Trail {m}",mouth-flat*1.2f,mouth,.3f,light,.7f));
            trail.StartAt=spit;trail.FadeIn=.06f;
            Brief(s.Light($"Shatter {m}",aim,2.2f,light,Surface.Starburst,.95f),land-.02f,.22f,.3f);
            Brief(s.Floor($"Hail ring {m}",floor+SZ*.08f,2.4f,main,Surface.Wave,.8f),land,.4f,.2f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.3f;
                var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var shard=s.Add($"Splinter {m}/{i}",Shape.FacetedBlade,default,.16f,.46f,i%2==0?ice:granite,Surface.Runestone,new(i*40,30,i*70));
                Arc(shard,aim,floor+radial*(.8f+.15f*(i%3))+SZ*.1f,.5f,8);
                Brief(shard,land+.01f*i,.4f);shard.SwingDegrees=320;shard.FadeOut=.1f;shard.Lavish=i%2==1;
            }
            for(int i=0;i<2;i++){
                int side=i*2-1;
                var zap=s.Streak($"Crackle {m}/{i}",aim+new Vector3(-.5f,.3f*side,.1f),aim+new Vector3(.5f,-.2f*side,-.2f),.3f,gold,.9f);
                Brief(zap,land,.26f);zap.FlashEvery=.07f;zap.FlashOn=.04f;zap.JitterDegrees=60;zap.Lavish=i==1;
            }
        }
        s.Lasts(land+.5f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.3f,3);
        return born+Math.Max(.05f,spit-.06f);
    }

    // ── Peak Drake · Cornice · snow cornice ──────────────────────────────────
    // A granite crag climbs out of the floor upstage of the enemy and a shelf of
    // wind-packed snow builds out from its top over their heads. It cracks along
    // its root, drops, and leaves each foe knee-deep in blocks.
    float F75Cornice(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color snow=Rgb(.54f,.58f,.68f),shade=Rgb(.3f,.36f,.52f),granite=Rgb(.33f,.3f,.42f),dawn=Rgb(.78f,.42f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.92f),land=hit-born,drop=land-.14f;
        c.Beats(formed:born+.62f,act:born+drop,settle:hit+.1f,end:hit+1.1f);
        float size=Math.Clamp(c.Spread/3,1,1.35f),tall=(c.Who.Enemy?2.7f:3.2f)/size;
        var s=c.Stage(born,c.Centre,0,size);
        var foot=new Vector3(0,2.1f,0);
        Ground(s,foot,3.4f,main,light,false,land+1.05f);
        var rise=K9Rise(s,"Rise",foot,tall+.8f,.02f,.28f,land+.55f,.35f);
        Piece R(Piece p)=>On(p,rise);
        for(int i=-1;i<=1;i++){
            var root=foot+new Vector3(i*.95f,.1f*Math.Abs(i),0);
            var top=foot+new Vector3(i*.7f,-.15f,tall*(1-.12f*Math.Abs(i)));
            var crag=R(s.Limb($"Crag {i}",root-SZ*.3f,top,1.25f,granite,Surface.Runestone));
            crag.Segments=6;crag.StartAt=.02f+.03f*(i+1);
            var ledge=R(s.Add($"Dawn ledge {i}",Shape.BevelBlock,foot+new Vector3(i*.8f,-.4f,tall*(.3f+.2f*(i+1))),.9f,.34f,dawn,Surface.Masonry,new(0,0,12*i)));
            ledge.StartAt=.06f+.03f*(i+1);
        }
        // The shelf hangs from a hinge along the crag's brow and reaches over the enemy centre.
        var brow=foot+new Vector3(0,-.25f,tall);
        var shelf=R(s.Hub("Shelf",brow));
        shelf.Hinge=SX;shelf.Turn.AddRange([(0,0),(drop,0),(drop+.16f,38)]);
        shelf.Path.AddRange([brow,brow,brow+new Vector3(0,-.5f,-(tall-.5f))]);
        shelf.PathAt.AddRange([0,drop,drop+.16f]);
        shelf.Duration=drop+.18f;shelf.EndAtDuration=true;
        for(int j=0;j<4;j++){
            var at=brow+new Vector3(.12f*(j%2),-.2f-.62f*j,.1f-.05f*j);
            var slab=On(s.Add($"Snow {j}",Shape.BevelBlock,at,2.9f-.35f*j,.72f-.07f*j,snow,Surface.Ivory),shelf);
            slab.StartAt=.22f+.06f*j;slab.GrowFrom=.15f;slab.Duration=.18f;
            if(j%2==0){
                var under=On(s.Ovoid($"Underside {j}",at-SZ*.3f,SX,.5f,2.3f-.3f*j,shade,Surface.Ivory),shelf);
                under.StartAt=slab.StartAt+.04f;under.GrowFrom=.2f;under.Duration=.18f;
            }
        }
        var lip=On(s.Ovoid("Lip",brow+new Vector3(0,-2.5f,-.25f),SX,.6f,2,snow,Surface.Ivory),shelf);
        lip.StartAt=.48f;lip.GrowFrom=.2f;lip.Duration=.16f;
        var crack=R(s.Streak("Crack",brow+new Vector3(-1.5f,0,.2f),brow+new Vector3(1.5f,0,.2f),.5f,light,.95f));
        Brief(crack,drop-.14f,.2f);crack.FlashEvery=.06f;crack.FlashOn=.04f;crack.JitterDegrees=8;
        Brief(s.Floor("Whump",new(0,0,.12f),7.5f,light,Surface.Wave,.85f),land,.55f,.15f);
        Brief(s.Light("Burst",new(0,0,.9f),5,light.Lerp(Colors.White,.3f),Surface.Starburst,.9f),land-.02f,.3f,.3f);
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.5f;
            var puff=s.Light($"Powder {i}",new(1.6f*MathF.Cos(a),1.1f*MathF.Sin(a),.6f),2.6f,Rgb(.62f,.68f,.8f),Surface.Smoke,.5f);
            Brief(puff,land+.03f*i,.9f,.5f);puff.Travel=SZ*.9f;puff.Lavish=i%2==1;
        }
        s.Lasts(land+1.05f);
        foreach(int m in c.Marks){
            var drift=c.Stage(hit,Places[m]);
            Brief(drift.Floor("Drift ring",new(0,0,.1f),3,main,Surface.Wave,.8f),0,.45f,.2f).Lavish=true;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.6f;
                var block=drift.Add($"Block {i}",Shape.BevelBlock,new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.24f),.6f,.5f,i%2==0?snow:shade,Surface.Ivory,new(i*20,10*i,i*50));
                block.Path.AddRange([block.Origin+SZ*1.6f,block.Origin]);block.PathAt.AddRange([0,.1f]);
                block.StartAt=.015f*i;block.Duration=.85f;block.EndAtDuration=true;block.FadeOut=.1f;block.Lavish=i==3;
            }
            var haze=drift.Light("Spindrift",new(0,0,.7f),2.2f,Rgb(.62f,.68f,.8f),Surface.Smoke,.5f);
            Brief(haze,.02f,.7f,.5f);haze.Travel=SZ*.6f;haze.Lavish=true;
            drift.Lasts(.9f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.4f,5);
        Scatter(fx,c.Pal,Up*.4f,0,.8f,30,true);
        Quake(c,born+drop,.04f,.15f);
        return born+drop-.1f;
    }

    // ── Peak Drake · Thin Air · flag cairn ───────────────────────────────────
    // A cairn of stacked stones rises beside the target with a pole of small flags.
    // The flags stream out toward the caster and the target's breath follows the
    // line of them home as pale streaks.
    float F75ThinAir(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color granite=Rgb(.4f,.4f,.45f),dark=Rgb(.28f,.28f,.34f),red=Rgb(.8f,.14f,.12f),sky=Rgb(.3f,.6f,.92f),pale=Rgb(.8f,.9f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),land=hit-born,stream=land-.1f;
        c.Beats(formed:born+.42f,act:born+stream-.06f,settle:hit+.15f,end:hit+1);
        int victim=c.Marks[0];
        var seat=F75Upstage(Places[victim],1.35f,.8f);
        var back=c.Source-seat;back.Y=0;
        float yaw=Heading(back.Length()>.3f?back:-K9Dir(c));
        var s=c.Stage(born,seat,yaw);
        Ground(s,Vector3.Zero,1.9f,main,light,false,stream+1.05f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.6f,.03f,.28f,stream+.7f,.3f);
        Piece R(Piece p)=>On(p,rise);
        float z=0;
        for(int i=0;i<6;i++){
            float w=1.15f-.13f*i,h=.3f-.02f*i;
            var rock=R(s.Ovoid($"Stone {i}",new(.06f*(i%2*2-1),.05f*(i%3-1),z+h*.5f),SZ,w,h,i%2==0?granite:dark,Surface.Runestone));
            rock.StartAt=.03f+.035f*i;
            z+=h*.9f;
        }
        var top=new Vector3(0,0,z+1.9f);
        R(s.Limb("Pole",new(0,0,z-.2f),top,.07f,Rgb(.34f,.24f,.16f),Surface.Bark)).StartAt=.2f;
        // The string of flags hangs limp down the pole, then streams out level toward the caster.
        var cord=R(s.Hub("Cord",top));
        cord.Hinge=SY;
        cord.Turn.AddRange([(0,70),(stream-.12f,70),(stream,-8),(stream+.12f,5),(stream+.24f,-6),(stream+.36f,4),(stream+.5f,-4)]);
        Late(On(s.Limb("Line",top,top+SX*2,.03f,red,Surface.Plain),cord),.24f);
        for(int i=0;i<5;i++){
            var flag=On(K9Card(s,$"Flag {i}",top+new Vector3(.3f+.34f*i,0,-.34f),.28f,.32f,i%2==0?red:sky,Surface.Plain,default),cord);
            flag.StartAt=.26f+.03f*i;
        }
        var target=F75Local(seat,yaw,Places[victim])+SZ*Math.Min(1.5f,F75Body(victim)*.7f);
        var home=F75Local(seat,yaw,c.Source)+SZ*Math.Min(1.5f,F75Body(c.Who.Id)*.7f);
        var crest=top+new Vector3(1.1f,0,.1f);
        for(int i=0;i<4;i++){
            var puff=s.Streak($"Breath {i}",target-SX*.45f,target+SX*.45f,.26f,pale,.8f);
            puff.Path.AddRange([target,crest+SZ*(.15f*(i-1.5f)),home]);puff.PathAt.AddRange([0,.2f,.44f]);
            Brief(puff,stream+.03f+.08f*i,.44f);puff.FadeOut=.1f;puff.Lavish=i==3;
        }
        for(int i=0;i<2;i++){
            var mote=s.Light($"Mote {i}",target,.6f,sky.Lerp(Colors.White,.4f),Surface.Spark,.9f);
            mote.Path.AddRange([target,crest,home]);mote.PathAt.AddRange([0,.2f,.44f]);
            Brief(mote,stream+.07f+.16f*i,.44f);mote.Lavish=true;
        }
        foreach(int m in c.Marks){
            var feet=F75Local(seat,yaw,Places[m]);
            Brief(s.Floor($"Gasp {m}",feet+SZ*.1f,2.8f,main,Surface.Wave,.85f),land,.45f,.2f);
            Brief(s.Light($"Winded {m}",feet+SZ*Math.Min(1.5f,F75Body(m)*.7f),2,light,Surface.Starburst,.85f),land-.02f,.24f,.3f);
        }
        Brief(s.Light("Second wind",home,2.2f,light,Surface.Corona,.8f),stream+.45f,.4f,.4f);
        s.Lasts(stream+1.05f);
        var fx=Sparks(c,Places[victim],hit);
        Flash(fx,c.Pal,Up,0,.3f,3);
        return born+stream-.12f;
    }

    // ── Peak Drake · Wing Buffet · ice lens (Light) ──────────────────────────
    // A lens of clear ice in a gold rim stands on a marble plinth before the
    // drake and tilts back to catch the sun. It levels, and a white beam sweeps
    // once down the target, whose plating flakes off as gold leaf.
    float F75WingBuffet(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color marble=Rgb(.6f,.6f,.57f),gold=Rgb(1,.78f,.25f),sky=Rgb(.6f,.8f,1),white=Rgb(1,.98f,.9f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),land=hit-born,sweep=land-.12f;
        c.Beats(formed:born+.5f,act:born+sweep,settle:hit+.14f,end:hit+1);
        int victim=c.Marks[0];
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*1.8f,.9f,dir);
        var aim=Places[victim]-seat;aim.Y=0;
        float yaw=Heading(aim.Length()>.3f?aim:dir);
        var s=c.Stage(born,seat,yaw);
        Ground(s,Vector3.Zero,1.7f,main,light,false,land+.95f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.9f,.03f,.26f,land+.55f,.3f);
        Piece R(Piece p)=>On(p,rise);
        const float eye=1.85f;
        R(s.Add("Plinth",Shape.Cylinder,new(0,0,.4f),.6f,.8f,marble,Surface.Masonry)).Segments=8;
        R(s.Add("Collar",Shape.Torus,new(0,0,.82f),.62f,.62f,gold,Surface.Bronze)).Thickness=.16f;
        for(int side=-1;side<=1;side+=2)
            R(s.Limb($"Yoke {side}",new(0,side*.2f,.8f),new(0,side*.86f,eye),.09f,gold,Surface.Bronze)).StartAt=.1f;
        var tilt=R(s.Hub("Tilt",new(0,0,eye)));
        tilt.Hinge=SY;tilt.Turn.AddRange([(0,0),(.3f,0),(.5f,-24),(sweep-.08f,-24),(sweep,0),(land+.3f,8)]);
        var rim=On(s.Add("Rim",Shape.Torus,new(0,0,eye),1.6f,1.6f,gold,Surface.Bronze,Aim(SX)),tilt);
        rim.Thickness=.09f;rim.Segments=28;rim.StartAt=.14f;
        var glass=On(s.Ovoid("Lens",new(0,0,eye),SX,1.5f,.2f,sky,Surface.Plasma,.3f),tilt);
        glass.StartAt=.2f;glass.FadeIn=.2f;
        var sheen=On(s.Add("Sheen",Shape.Disc,new(.04f,0,eye),1.4f,1.4f,white,Surface.Iris,new(0,0,90),.35f),tilt);
        sheen.StartAt=.24f;sheen.FadeIn=.2f;
        var sun=s.Streak("Sunshaft",new(-1.4f,1.2f,eye+4.2f),new(0,0,eye),.9f,gold.Lerp(white,.5f),.6f);
        sun.StartAt=.42f;sun.FadeIn=.15f;sun.EndAtDuration=true;sun.Duration=land-.22f;sun.FadeOut=.2f;
        Brief(s.Light("Catch",new(0,0,eye),2.6f,white,Surface.Starburst,.9f),.5f,.3f,.3f);
        // The beam turns about the lens from the target's head down to its feet.
        var target=F75Local(seat,yaw,Places[victim]);
        float body=F75Body(victim),far=Math.Max(1,target.X);
        float high=Mathf.RadToDeg(MathF.Atan2(eye-body*.95f,far)),low=Mathf.RadToDeg(MathF.Atan2(eye-.15f,far));
        float span=MathF.Sqrt(far*far+eye*eye)+.2f;
        var swing=s.Hub("Sweep",new(0,0,eye));
        swing.Hinge=SY;swing.Turn.AddRange([(0,high),(sweep,high),(land+.1f,low)]);
        Brief(On(s.Streak("Beam",new(0,0,eye),new(span,0,eye),.6f,white,.85f),swing),sweep,land+.12f-sweep).FadeOut=.08f;
        Brief(On(s.Streak("Beam core",new(0,0,eye),new(span,0,eye),.2f,Colors.White,.95f),swing),sweep,land+.12f-sweep).FadeOut=.06f;
        var chest=target+SZ*(body*.6f);
        for(int i=0;i<10;i++){
            float a=i*2.399963f,r=.8f+.25f*(i%3);
            var leaf=s.Add($"Gold leaf {i}",Shape.Rect,default,.26f,.3f,gold,Surface.Leaf,new(i*37,20,i*61),.9f);
            var start=chest+new Vector3(-.2f,.3f*MathF.Cos(a),.5f*MathF.Sin(a));
            Arc(leaf,start,target+new Vector3(r*MathF.Cos(a)-.3f,r*MathF.Sin(a),.1f),.7f+.2f*(i%3),8);
            Brief(leaf,sweep+.04f+.02f*i,.6f+.05f*(i%3));leaf.SwingDegrees=500;leaf.Lavish=i>5;
        }
        for(int i=0;i<2;i++){
            int side=i*2-1;
            var plate=s.Add($"Plate {i}",Shape.BevelBlock,default,.5f,.34f,marble,Surface.Masonry,new(30*i,20,70*i));
            Arc(plate,chest+SY*(.2f*side),target+new Vector3(-.9f,1.1f*side,.14f),.9f,8);
            Brief(plate,sweep+.08f+.06f*i,.55f);plate.SwingDegrees=280;plate.FadeOut=.1f;
        }
        Brief(s.Floor("Bared",target+SZ*.1f,3,main,Surface.Wave,.85f),land,.45f,.2f);
        Brief(s.Light("Glare",chest,2.6f,white,Surface.Starburst,.9f),land-.02f,.26f,.3f);
        s.Lasts(land+.95f);
        var fx=Sparks(c,Places[victim],hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        return born+sweep-.1f;
    }

    // ── Peak Drake · Dive Bomb · scree drake ─────────────────────────────────
    // A drake of cloud and scree forms high over a warning ring with its wings
    // spread, folds them and stoops into the middle of the enemy. It bursts into
    // a fan of scree that stays heaped in the crater.
    float F75DiveBomb(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color granite=Rgb(.37f,.37f,.42f),dark=Rgb(.24f,.24f,.3f),ember=Rgb(1,.45f,.1f),sky=Rgb(.4f,.62f,.9f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),land=hit-born,stoop=land-.3f;
        c.Beats(formed:born+.55f,act:born+stoop,settle:hit+.12f,end:hit+1.2f);
        var perch=c.Centre+new Vector3(-1.5f,c.Who.Enemy?4.5f:5.4f,-2.3f);
        var s=c.Stage(born,Vector3.Zero);
        Vector3 high=W(perch),ground=W(c.Centre)+SZ*.7f,dive=(ground-high).Normalized();
        var level=new Vector3(dive.X,dive.Y,0).Normalized();
        // The drake is built facing +X. Its carrier turns it to the dive's heading and tips its nose down for the stoop.
        var drake=s.Hub("Drake",high);
        drake.Facing=Facing.Custom;drake.Euler=new(0,0,Mathf.RadToDeg(MathF.Atan2(level.Y,level.X)));
        drake.Hinge=new Vector3(-level.Y,level.X,0);
        float steep=Mathf.RadToDeg(MathF.Asin(-dive.Z));
        drake.Turn.AddRange([(0,-10),(stoop-.14f,-10),(stoop+.04f,steep)]);
        drake.Path.AddRange([high,high,ground]);drake.PathAt.AddRange([0,stoop,land]);
        drake.Sizes.AddRange([(0,.1f),(.42f,1)]);
        drake.Duration=land+.03f;drake.EndAtDuration=true;
        drake.Animate=(p,t)=>{if(t<stoop)p.Node.Position+=SZ*(.14f*MathF.Sin(t*5.5f));};
        Vector3 P(float x,float y,float up)=>high+new Vector3(x,y,up);
        Piece D(Piece part)=>On(part,drake);
        D(s.Ovoid("Chest",P(0,0,0),SX,1.15f,2,granite,Surface.Runestone));
        D(s.Ovoid("Ember belly",P(.05f,0,-.12f),SX,1.2f,2.05f,ember,Surface.Plasma,.4f)).UvScroll=new(.3f,.1f);
        for(int i=0;i<2;i++){
            var girdle=D(s.Add($"Ember girdle {i}",Shape.Torus,P(-.4f+.8f*i,0,0),1.12f,1.12f,ember,Surface.Runestone,Aim(SX)));
            girdle.Thickness=.1f;girdle.StartAt=.14f+.04f*i;
        }
        D(s.Limb("Neck",P(.75f,0,.12f),P(1.6f,0,.42f),.52f,granite,Surface.Runestone));
        D(s.Ovoid("Skull",P(1.85f,0,.46f),new(1,0,-.15f),.52f,.85f,dark,Surface.Runestone));
        D(s.Limb("Snout",P(2.1f,0,.42f),P(2.7f,0,.28f),.34f,granite,Surface.Runestone,kind:Shape.Cone)).Segments=6;
        D(s.Limb("Tail",P(-.8f,0,.05f),P(-1.9f,0,.2f),.5f,granite,Surface.Runestone));
        D(s.Limb("Tail tip",P(-1.85f,0,.2f),P(-3,0,.3f),.34f,dark,Surface.Runestone,kind:Shape.Cone)).Segments=6;
        for(int i=0;i<3;i++)
            D(s.Limb($"Ice crest {i}",P(.5f-.6f*i,0,.5f),P(.3f-.6f*i,0,.95f-.1f*i),.22f,sky,Surface.Runestone,kind:Shape.Cone)).StartAt=.1f+.04f*i;
        for(int side=-1;side<=1;side+=2){
            D(s.Limb($"Horn {side}",P(1.75f,side*.16f,.62f),P(1.25f,side*.3f,.98f),.14f,dark,Surface.Runestone,kind:Shape.Cone));
            D(s.Light($"Eye {side}",P(2,side*.2f,.56f),.4f,ember,Surface.Spark,1));
            var root=P(.3f,side*.42f,.3f);
            var wing=D(s.Hub($"Wing {side}",root));
            wing.Hinge=SZ;wing.Turn.AddRange([(0,side*-12),(stoop-.16f,side*-12),(stoop-.08f,side*-26),(stoop+.05f,side*72)]);
            for(int j=0;j<3;j++){
                var tip=root+new Vector3(.5f-.75f*j,side*(2.5f-.3f*j),.25f-.1f*j);
                On(s.Limb($"Finger {side}/{j}",root,tip,.12f-.02f*j,dark,Surface.Runestone),wing).StartAt=.12f+.03f*j;
            }
            var sail=On(s.Add($"Cloud sail {side}",Shape.Rect,root+new Vector3(-.3f,side*1.35f,.12f),1.7f,2.5f,sky,Surface.Veil,new(90,0,0),.55f),wing);
            sail.StartAt=.2f;sail.FadeIn=.2f;
            for(int j=0;j<2;j++){
                var cloud=On(s.Light($"Cloud {side}/{j}",root+new Vector3(-.2f-.5f*j,side*(1+.9f*j),.15f),1.5f,sky.Lerp(Colors.White,.3f),Surface.Smoke,.45f),wing);
                cloud.StartAt=.22f;cloud.Lavish=j==1;
            }
        }
        for(int i=0;i<7;i++){
            float a=i*2.399963f;
            var o=new Vector3(-1.2f+.5f*i,.5f*MathF.Cos(a),.42f*MathF.Sin(a)-.1f);
            var rock=D(s.Add($"Scree {i}",Shape.BevelBlock,high+o,.34f+.05f*(i%3),.26f,i%2==0?dark:granite,Surface.Runestone,new(i*40,20+i*15,i*70)));
            rock.StartAt=.05f+.04f*i;rock.Lavish=i%3==2;
        }
        D(s.Light("Cloud body",P(-.2f,0,.2f),4.2f,sky,Surface.Smoke,.4f));
        var wake=D(s.Streak("Stoop wake",P(-4.6f,0,.3f),P(-.6f,0,.2f),1.6f,light,.8f));
        wake.StartAt=stoop;wake.FadeIn=.08f;
        var floor=W(c.Centre);
        float wide=Math.Max(3.6f,c.Spread*1.7f);
        var ring=s.Floor("Warning",floor+SZ*.09f,wide,main,Surface.Corona,.85f);
        Brief(ring,.12f,land-.12f,.4f);ring.FadeIn=.15f;ring.SpinDegreesPerSecond=50;ring.FadeOut=.06f;
        var sigil=s.Floor("Warning mark",floor+SZ*.1f,wide*.7f,light,Surface.Sundial,.7f);
        Brief(sigil,.2f,land-.2f);sigil.FadeIn=.2f;sigil.SpinDegreesPerSecond=-70;sigil.FadeOut=.06f;sigil.Lavish=true;
        var shadow=s.Floor("Shadow",floor+SZ*.06f,wide*.8f,Rgb(.02f,.03f,.06f),Surface.Veil,.65f);
        shadow.Blend=Blend.Alpha;Brief(shadow,stoop,land-stoop,.3f);shadow.FadeOut=.05f;
        s.Lasts(land+.05f);
        // The crater faces the way the drake came in, so the scree fans on past the hit.
        var run=c.Centre-perch;run.Y=0;
        var crater=c.Stage(hit,c.Centre,Heading(run),c.Spread/3.2f);
        Fissures(crater,main,light);
        Brief(crater.Light("Burst",new(0,0,1),7,light,Surface.Starburst,1),-.02f,.36f,.35f);
        for(int i=0;i<10;i++){
            float a=Mathf.DegToRad(-55+110f*i/9),far=1.3f+.5f*(i%4);
            var stone=crater.Add($"Fan {i}",i%3==0?Shape.Sphere:Shape.BevelBlock,default,.44f+.1f*(i%3),.36f,i%2==0?granite:dark,Surface.Runestone,new(i*35,25,i*65));
            Arc(stone,new(0,0,.5f),new(far*MathF.Cos(a),far*MathF.Sin(a),.16f),.9f+.3f*(i%3),8);
            stone.StartAt=.01f*i;stone.Duration=.4f+.05f*(i%3);stone.SwingDegrees=300;stone.Lavish=i%3==1;
        }
        for(int i=0;i<4;i++){
            var heap=crater.Add($"Heap {i}",Shape.BevelBlock,new(.3f*(i%2*2-1)*(i<2?1:.4f),.25f*(i-1.5f),.22f+.2f*(i/2)),.8f-.1f*i,.5f,i%2==0?dark:granite,Surface.Runestone,new(i*50,15*i,i*40));
            heap.StartAt=.02f*i;heap.GrowFrom=.2f;heap.Duration=.12f;
        }
        var seam=crater.Ovoid("Ember seam",new(0,0,.3f),SX,1.5f,1.9f,ember,Surface.Plasma,.4f);
        seam.UvScroll=new(.2f,.1f);seam.FadeIn=.1f;seam.Lavish=true;
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.7f;
            var cloud=crater.Light($"Cloudburst {i}",new(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.9f),3,sky.Lerp(Colors.White,.3f),Surface.Smoke,.5f);
            Brief(cloud,.03f*i,1,.5f);cloud.Travel=new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),1.1f);cloud.Lavish=i%2==1;
        }
        crater.Lasts(1.2f);
        foreach(int m in c.Marks){
            var pelt=c.Stage(hit+.05f,Places[m]);
            Brief(pelt.Light("Pelt",new(0,0,1),2.2f,light,Surface.Starburst,.9f),0,.24f,.3f);
            Brief(pelt.Floor("Pelt ring",new(0,0,.14f),3,main,Surface.Wave,.8f),0,.4f,.15f).Lavish=true;
            var chip=pelt.Add("Chip",Shape.BevelBlock,default,.3f,.24f,dark,Surface.Runestone,new(20,30,50));
            Arc(chip,new(0,0,.9f),new(.8f,.5f,.12f),.6f,6);Brief(chip,0,.45f);chip.SwingDegrees=300;chip.FadeOut=.1f;
            pelt.Lasts(.55f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,44,true);
        Quake(c,born+stoop,.05f,.25f);
        return born+stoop;
    }

    // Feet of the caster's own side, five at most. Enemy units have negative ids.
    IEnumerable<Vector3> F76Side(Casting c)=>Places.Where(unit=>(unit.Key<0)==c.Who.Enemy).Select(unit=>unit.Value).Take(5);

    // ── Scale Warden · Tooth Pick · wyrmtooth war pick ───────────────────────
    // A bronze war pick with a dragon tooth for a beak swings round beside the
    // warden's blow, punches through the target's guard and levers. The guard
    // breaks around a round hole that glows at its edge.
    float F76ToothPick(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bronze=Rgb(.68f,.46f,.18f),ivory=Rgb(.6f,.57f,.45f),green=Rgb(.15f,.44f,.27f);
        float hit=c.Contact;
        const float lead=.32f;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            float size=Math.Clamp(F75Body(m)/1.8f,.85f,1.3f);
            var s=c.Stage(Math.Max(.05f,hit-lead),Places[m],Heading(dir),size);
            var guard=s.Add("Guard",Shape.Disc,new(-.55f,0,1.1f),1.7f,1.7f,main,Surface.Iris,new(0,0,90),.5f);
            guard.FadeIn=.1f;Brief(guard,.03f,lead+.16f);guard.FadeOut=.12f;
            // The haft turns about its grip, level with the target's chest. At the blow the tooth points down the lane.
            var grip=new Vector3(-.75f,-1.15f,1.15f);
            var head=new Vector3(-.75f,0,1.15f);
            var swing=s.Hub("Swing",grip);
            swing.Hinge=SZ;swing.Turn.AddRange([(0,76),(lead-.17f,84),(lead,0),(lead+.1f,-12),(lead+.3f,-12)]);
            swing.Sizes.AddRange([(0,.3f),(.09f,1)]);
            swing.Duration=lead+.36f;swing.EndAtDuration=true;
            Piece K(Piece p)=>On(p,swing);
            K(s.Limb("Haft",grip-SY*.25f,head+SY*.1f,.1f,bronze,Surface.Bronze));
            for(int i=0;i<2;i++){
                var band=K(s.Add($"Scale wrap {i}",Shape.Torus,grip+SY*(.2f+.45f*i),.2f,.2f,green,Surface.Runestone,Aim(SY)));
                band.Thickness=.5f;
            }
            K(s.Add("Head",Shape.BevelBlock,head,.42f,.26f,bronze,Surface.Bronze));
            K(s.Limb("Tooth",head+SX*.12f,head+new Vector3(.68f,0,-.08f),.3f,ivory,Surface.Ivory,kind:Shape.Cone));
            K(s.Limb("Poll",head-SX*.12f,head-SX*.36f,.2f,bronze,Surface.Bronze,kind:Shape.Cone)).Segments=6;
            K(s.Light("Glint",head+new Vector3(.68f,0,-.08f),.5f,light,Surface.Spark,.9f));
            var hole=s.Add("Hole",Shape.Torus,new(-.55f,0,1.1f),.5f,.5f,light,Surface.Plain,Aim(SX),.9f);
            hole.Thickness=.14f;Brief(hole,lead,.42f,.5f);hole.GrowTo=1.25f;
            Brief(s.Light("Punch",new(-.3f,0,1.1f),2.1f,light,Surface.Starburst,.95f),lead-.02f,.2f,.3f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var shard=s.Add($"Guard shard {i}",Shape.FacetedBlade,default,.2f,.44f,i%2==0?green:bronze,Surface.Runestone,new(i*50,30,i*80));
                Arc(shard,new(-.5f,.3f*MathF.Cos(a),1.1f+.3f*MathF.Sin(a)),new(.5f+.2f*i,1.1f*MathF.Cos(a),.12f),.5f,6);
                Brief(shard,lead+.01f*i,.4f);shard.SwingDegrees=340;shard.FadeOut=.1f;shard.Lavish=i>1;
            }
            Brief(s.Floor("Step",new(0,0,.09f),2.6f,main,Surface.Wave,.8f),lead,.36f,.2f);
            s.Lasts(lead+.45f);
        }
        return hit;
    }

    // ── Scale Warden · Scale Gong · scale gong ───────────────────────────────
    // One great dragon scale hangs in a bronze frame that rises upstage of the
    // warden. A tail-bone beater swings into it three times and each ring
    // passes over the party.
    float F76ScaleGong(Casting c,bool study=false)
    {
        Color main=c.Main,light=c.Light;
        Color green=Rgb(.14f,.45f,.28f),keel=Rgb(.3f,.6f,.34f),bronze=Rgb(.66f,.45f,.18f),crimson=Rgb(.72f,.08f,.1f),bone=Rgb(.6f,.57f,.46f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),land=hit-born;
        float[] beats=[land-.5f,land-.25f,land];
        c.Beats(formed:born+.3f,act:born+beats[0]-.1f,settle:hit+.1f,end:hit+1.1f);
        var seat=study?c.Source+c.Facing*2.644f+new Vector3(.777f,0,-1.109f):
            F75Upstage(c.Source+c.Facing*.5f,2.4f,1.1f);
        var s=c.Stage(born,seat);
        Ground(s,Vector3.Zero,study?5.21f:2.8f,main,light,false,land+1.05f);
        if(study){
            var glow=c.Stage(0,c.Centre);
            HcWake(glow,"Fire starter",HcBend(HcFrame(c).Hand,W(seat-c.Centre),SZ*.454f),.009f,.138f,8,.921f,light,crimson);
        }
        var rise=K9Rise(s,"Rise",Vector3.Zero,3,study?.096f:.02f,study?.231f:.26f,study?land+.371f:land+.6f,.35f);
        Piece R(Piece p)=>On(p,rise);
        const float bar=2.35f;
        for(int side=-1;side<=1;side+=2){
            R(s.Limb($"Post {side}",new(side,0,-.2f),new(side,0,bar),.17f,bronze,Surface.Bronze));
            R(s.Add($"Foot {side}",Shape.BevelBlock,new(side,0,.1f),.5f,.3f,bronze,Surface.Bronze,new(0,0,90)));
            R(s.Limb($"Finial {side}",new(side,0,bar),new(side,0,bar+.34f),.24f,bronze,Surface.Bronze,kind:Shape.Cone)).Segments=6;
        }
        R(s.Limb("Crossbar",new(-1.2f,0,bar),new(2,0,bar),.15f,bronze,Surface.Bronze));
        // The scale swings on its cords when it is struck.
        var hang=R(s.Hub("Hang",new(0,0,bar)));
        hang.Hinge=SX;
        foreach(float beat in beats)hang.Turn.AddRange([(beat-.01f,0),(beat+.07f,10),(beat+.16f,-6),(beat+.24f,0)]);
        Piece G(Piece p)=>On(p,hang);
        for(int side=-1;side<=1;side+=2)
            G(s.Limb($"Cord {side}",new(side*.45f,0,bar),new(side*.4f,0,1.85f),.05f,crimson,Surface.Plain)).StartAt=.2f;
        G(s.Ovoid("Scale",new(0,0,1.3f),SY,1.5f,.2f,green,Surface.Runestone)).StartAt=.16f;
        G(s.Ovoid("Scale point",new(0,0,.72f),SY,.85f,.18f,green,Surface.Runestone)).StartAt=.18f;
        G(s.Limb("Keel",new(0,-.1f,1.95f),new(0,-.1f,.42f),.14f,keel,Surface.Runestone,kind:Shape.Cone)).StartAt=.2f;
        G(s.Ovoid("Boss",new(0,-.12f,1.3f),SY,.42f,.16f,bronze,Surface.Bronze)).StartAt=.22f;
        // The beater hangs from the long end of the crossbar and is drawn back between strokes.
        var pivot=new Vector3(1.85f,-.28f,bar);
        var knob=new Vector3(.82f,-.28f,1.3f);
        var beater=R(s.Hub("Beater",pivot));
        beater.Hinge=SY;
        beater.Turn.Add((0,-34));
        foreach(float beat in beats)beater.Turn.AddRange([(beat-.12f,-36),(beat,0),(beat+.1f,-28)]);
        Piece B(Piece p)=>On(p,beater);
        for(int j=0;j<3;j++){
            Vector3 near=pivot.Lerp(knob,j/3f),next=pivot.Lerp(knob,(j+1)/3f);
            B(s.Limb($"Tail bone {j}",near,next,.13f-.02f*j,bone,Surface.Ivory)).StartAt=.24f;
            B(s.Ovoid($"Joint {j}",next,SY,.2f,.2f,bone,Surface.Ivory)).StartAt=.24f;
        }
        B(s.Ovoid("Beater knob",knob,SY,.4f,.4f,bone,Surface.Ivory)).StartAt=.26f;
        for(int i=0;i<3;i++){
            var note=s.Add($"Note {i}",Shape.Torus,new(0,-.1f,1.3f),1.7f,1.7f,i==2?light:main,Surface.Plain,Aim(SY),.6f);
            note.Thickness=.04f;note.Segments=28;Brief(note,beats[i],.42f,.7f);note.GrowTo=2.3f;note.Lavish=i==1;
            Brief(s.Light($"Clang {i}",knob,1.6f+.4f*i,light,Surface.Starburst,.85f),beats[i]-.01f,.2f,.3f);
        }
        s.Lasts(land+1.05f);
        var party=c.Stage(born,c.Centre);
        for(int i=0;i<3;i++)
            Brief(party.Floor($"Ring {i}",new(0,0,.1f),c.Spread*2.6f,i==2?light:main,Surface.Wave,.8f),beats[i]+.04f,.55f,.12f).Lavish=i==0;
        party.Lasts(land+.7f);
        foreach(int m in c.Marks){
            var ally=c.Stage(born,Places[m]);
            if(study){
                var x=SZ.Cross(HcCam(c));
                for(int i=-1;i<=1;i+=2){
                    var edge=SZ*1.21f+HcCam(c)*.696f;
                    Brief(ally.Limb("Power",edge-x*.441f*i-SZ*.438f,edge+x*.517f*i+SZ*.55f,.208f,light,Surface.Mint,kind:Shape.Cone),land,.719f);
                }
            }
            for(int i=0;i<3;i++){
                var pulse=ally.Light($"Pulse {i}",new(0,0,1.1f),1.6f+.4f*i,i==2?light:main,Surface.Corona,.6f);
                Brief(pulse,beats[i]+.12f,.3f,.5f);pulse.Lavish=i<2;
            }
            Brief(ally.Floor("Heart ring",new(0,0,.09f),2.4f,main,Surface.Wave,.8f),land+.1f,.5f,.3f);
            Brief(ally.Streak("Lift",new(0,0,.2f),new(0,0,2.4f),.7f,light,.7f),land+.1f,.45f,.5f);
            ally.Lasts(land+.7f);
        }
        return born+beats[0]-.05f;
    }

    // ── Scale Warden · Brood Call · dragonbone horn ──────────────────────────
    // A long curved horn of dragonbone on a forked bronze rest rises upstage of
    // the warden, tips up on its pivot and sounds. A toothed ring opens under
    // each foe.
    float F76BroodCall(Casting c,bool study=false)
    {
        Color main=c.Main,light=c.Light;
        Color bone=Rgb(.6f,.57f,.45f),aged=Rgb(.46f,.42f,.3f),bronze=Rgb(.66f,.45f,.18f),ember=Rgb(.9f,.16f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),land=hit-born,sound=land-.14f;
        c.Beats(formed:born+.4f,act:born+sound-.1f,settle:hit+.1f,end:hit+1);
        var dir=K9Dir(c);
        var seat=study?c.Source+new Vector3(3.627f,0,-1.229f):F75Upstage(c.Source+dir*.9f,2.2f,1.1f);
        var aim=c.Centre-seat;aim.Y=0;
        var s=c.Stage(born,seat,Heading(study?Vector3.Right:aim.Length()>.3f?aim:dir),study?1.22f:1);
        Ground(s,Vector3.Zero,study?4.473f:2.3f,main,light,false,sound+1.05f);
        if(study){
            var glow=c.Stage(0,c.Centre);
            HcWake(glow,"Breath",HcBend(HcFrame(c).Hand,W(seat-c.Centre),SZ*.513f),.024f,.188f,8,1.27f,light,ember);
        }
        var rise=K9Rise(s,"Rise",Vector3.Zero,study?3.52f:3,study?.091f:.02f,.28f,study?sound+.43f:sound+.75f,.3f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Add("Rest foot",Shape.Cylinder,new(0,0,.08f),1,.16f,bronze,Surface.Bronze)).Segments=10;
        R(s.Limb("Rest post",new(0,0,.1f),new(0,0,1.15f),.2f,bronze,Surface.Bronze));
        for(int side=-1;side<=1;side+=2)
            R(s.Limb($"Fork {side}",new(0,0,1.1f),new(0,side*.34f,1.55f),.13f,bronze,Surface.Bronze));
        var pivot=new Vector3(0,0,1.5f);
        var tip=R(s.Hub("Tip",pivot));
        tip.Hinge=SY;tip.Turn.AddRange([(0,9),(sound-.2f,9),(sound,-26),(sound+.5f,-26),(sound+.7f,6)]);
        Piece T(Piece p)=>On(p,tip);
        Vector3[] curve=[new(-1.5f,0,1.78f),new(-.85f,0,1.54f),new(-.1f,0,1.5f),new(.6f,0,1.68f),new(1.15f,0,2),new(1.5f,0,2.42f)];
        for(int j=1;j<curve.Length;j++){
            float w=.1f+.115f*j;
            T(s.Limb($"Horn {j}",curve[j-1],curve[j],w,j%2==0?aged:bone,Surface.Ivory)).StartAt=.1f+.03f*j;
            if(j<curve.Length-1){
                var band=T(s.Add($"Band {j}",Shape.Torus,curve[j],w+.1f,w+.1f,bronze,Surface.Bronze,Aim(curve[j+1]-curve[j-1])));
                band.Thickness=.28f;band.StartAt=.12f+.03f*j;band.Lavish=j%2==0;
            }
        }
        var mouth=curve[^1];
        var bore=(curve[^1]-curve[^2]).Normalized();
        var bell=T(s.Add("Bell",Shape.Torus,mouth,.8f,.8f,bronze,Surface.Bronze,Aim(bore)));
        bell.Thickness=.2f;bell.Segments=20;bell.StartAt=.26f;
        var throat=T(s.Limb("Throat",mouth+bore*.05f,mouth-bore*.5f,.62f,ember,Surface.Plasma,.6f,Shape.Cone));
        throat.StartAt=Math.Max(.1f,sound-.2f);throat.FadeIn=.15f;
        for(int side=-1;side<=1;side+=2)
            T(s.Limb($"Tassel {side}",curve[2]+SY*(side*.2f),curve[2]+new Vector3(0,side*.24f,-.6f),.08f,ember,Surface.Plain,kind:Shape.Cone)).StartAt=.2f;
        // The call leaves the bell along the bore as it stands once the horn has tipped up.
        float lift=Mathf.DegToRad(-26);
        var call=bore.Rotated(SY,lift);
        var lips=pivot+(mouth-pivot).Rotated(SY,lift);
        for(int i=0;i<3;i++){
            var ring=s.Add($"Call {i}",Shape.Torus,lips,1,1,i==1?light:main,Surface.Plain,Aim(call),.55f);
            ring.Thickness=.05f;ring.Segments=28;
            Brief(ring,sound+.09f*i,.5f,.5f);ring.GrowTo=2.4f+.4f*i;ring.Travel=call*(2.4f+.4f*i);ring.Lavish=i==2;
        }
        Brief(s.Light("Blast",lips,2.8f,light,Surface.Starburst,.9f),sound,.3f,.3f);
        s.Lasts(sound+1.1f);
        foreach(int m in c.Marks){
            if(study){
                var air=c.Stage(0,c.Centre);
                var breath=W(seat-c.Centre)+(W(Vector3.Right)*lips.X+SZ*lips.Z)*1.22f;
                HcWake(air,"Pressure",HcBend(breath,HcChest(c,m),SZ*.275f),.895f,.155f,11,1.278f,light,ember);
                HcBurst(c,HcWorld(m),hit,1.021f,5);
                if(WardenStudy is not {Success:true} roll)continue;
                if(m!=roll.Attacker){
                    continue;
                }
            }
            var maw=c.Stage(hit-.08f,Places[m]);
            var stain=maw.Floor("Brand",new(0,0,.05f),2.8f,Rgb(.05f,.01f,.01f),Surface.Veil,.65f);
            stain.Blend=Blend.Alpha;stain.FadeIn=.1f;
            var teeth=maw.Floor("Toothed ring",new(0,0,.09f),3.2f,ember,Surface.Sundial,.95f);
            teeth.GrowFrom=.2f;teeth.Duration=.22f;teeth.SpinDegreesPerSecond=45;
            Brief(maw.Floor("Opening",new(0,0,.12f),3.8f,light,Surface.Wave,.8f),.06f,.4f,.2f).Lavish=true;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.4f;
                var foot=new Vector3(1.05f*MathF.Cos(a),1.05f*MathF.Sin(a),0);
                var fang=maw.Limb($"Fang {i}",foot,foot*.72f+SZ*.62f,.26f,bone,Surface.Ivory,kind:Shape.Cone);
                fang.Path.AddRange([foot-SZ*.8f,foot]);fang.PathAt.AddRange([.04f+.02f*i,.14f+.02f*i]);
                if(study){
                    fang.Path.AddRange([foot,foot-SZ*.973f]);fang.PathAt.AddRange([.442f,.672f]);
                }
                fang.Lavish=i%2==1;
            }
            Brief(maw.Light("Snarl",new(0,0,1),2.2f,light,Surface.Starburst,.9f),.07f,.24f,.3f);
            maw.Lasts(.95f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        return born+sound-.1f;
    }

    // ── Scale Warden · Scale Wall · dorsal ridge ─────────────────────────────
    // A row of tall back plates shows its tips along the enemy line like the
    // spine of a buried dragon, then surfaces and heaves them off their feet.
    // The plates lean over on their roots toward the party and stand as a wall.
    float F76ScaleWall(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color green=Rgb(.16f,.44f,.26f),deep=Rgb(.1f,.3f,.2f),bronze=Rgb(.66f,.45f,.18f),sand=Rgb(.74f,.62f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),heave=hit-born;
        c.Beats(formed:born+.6f,act:hit-.12f,settle:hit+.14f,end:hit+1.3f);
        var along=c.Marks.SelectMany(a=>c.Marks.Select(b=>Places[b]-Places[a])).MaxBy(d=>d.LengthSquared());
        along.Y=0;
        if(along.LengthSquared()<.5f)along=c.Line.Cross(Vector3.Up);
        if(along.LengthSquared()<.01f)along=Vector3.Right;
        float yaw=Heading(along),size=Math.Max(1,c.Spread/3.1f);
        var s=c.Stage(born,c.Centre,yaw,size);
        // Positive when the caster's side lies to the stage's left. The plates lean that way.
        bool left=F75Local(c.Centre,yaw,c.Source).Y>=0;
        float lean=left?-34:34,inner=left?1:-1;
        Ground(s,Vector3.Zero,6.2f,main,light,false,heave+1.25f);
        Brief(s.Streak("Furrow",new(-3.4f,0,.12f),new(3.4f,0,.12f),.7f,light,.8f),.04f,.5f,.3f);
        for(int i=0;i<7;i++){
            float x=(i-3)*.95f,h=2.5f-.22f*Math.Abs(i-3)+.12f*(i%2),begin=.1f+.05f*i;
            var root=new Vector3(x,0,0);
            var plate=s.Hub($"Plate {i}",root);
            plate.Hinge=SX;plate.Turn.AddRange([(0,0),(heave+.1f,0),(heave+.42f,lean),(heave+.5f,lean*.92f),(heave+.56f,lean)]);
            plate.Path.AddRange([root-SZ*(h+.3f),root-SZ*(h*.62f),root-SZ*(h*.62f),root,root,root-SZ*(h+.5f)]);
            plate.PathAt.AddRange([begin,begin+.2f,heave-.1f,heave,heave+.9f,heave+1.2f]);
            Piece L(Piece p)=>On(p,plate);
            L(s.Add($"Blade {i}",Shape.FacetedBlade,root+SZ*(h*.5f),1.05f,h,i%2==0?green:deep,Surface.Runestone));
            L(s.Add($"Belly {i}",Shape.FacetedBlade,root+new Vector3(0,inner*.07f,h*.46f),.8f,h*.86f,sand,Surface.Runestone));
            L(s.Ovoid($"Root {i}",root+SZ*.14f,SX,.5f,.95f,bronze,Surface.Bronze));
            var keel=L(s.Limb($"Keel {i}",root+new Vector3(0,-inner*.16f,.2f),root+new Vector3(0,-inner*.16f,h*.9f),.12f,bronze,Surface.Bronze,kind:Shape.Cone));
            keel.Lavish=i%2==1;
            var glow=L(s.Add($"Plate glow {i}",Shape.FacetedBlade,root+SZ*(h*.5f),1.15f,h+.1f,main,Surface.Plasma,default,.3f));
            glow.Lavish=i%2==0;
        }
        Brief(s.Floor("Heave",new(0,0,.14f),8.2f,light,Surface.Wave,.9f),heave,.6f,.12f);
        Brief(s.Light("Upheaval",new(0,0,1.2f),6,light,Surface.Starburst,1),heave-.02f,.34f,.3f);
        for(int i=0;i<5;i++){
            var dust=s.Light($"Dust {i}",new(-2.8f+1.4f*i,.5f*(i%2*2-1),.5f),2.6f,sand.Lerp(Rgb(.5f,.46f,.42f),.5f),Surface.Smoke,.5f);
            Brief(dust,heave+.03f*i,1,.5f);dust.Travel=SZ*1.1f;dust.Lavish=i%2==1;
        }
        var thud=s.Floor("Lean thud",new(0,inner*.9f,.12f),6.5f,main,Surface.Wave,.7f);
        Brief(thud,heave+.42f,.45f,.3f);thud.Lavish=true;
        s.Lasts(heave+1.25f);
        foreach(int m in c.Marks){
            var toss=c.Stage(hit,Places[m]);
            Brief(toss.Light("Thrown",new(0,0,1),2.4f,light,Surface.Starburst,.95f),-.02f,.26f,.3f);
            Brief(toss.Floor("Thrown ring",new(0,0,.15f),3.2f,main,Surface.Wave,.85f),0,.42f,.15f).Lavish=true;
            for(int i=0;i<2;i++){
                var clod=toss.Add($"Clod {i}",Shape.BevelBlock,default,.34f,.26f,i==0?deep:bronze,Surface.Runestone,new(40*i,20,70*i));
                Arc(clod,new(0,0,.3f),new(1.1f*(i*2-1),.6f,.12f),1,8);
                Brief(clod,.02f*i,.5f);clod.SwingDegrees=300;clod.FadeOut=.1f;clod.Lavish=i==1;
            }
            toss.Lasts(.6f);
        }
        // The wall now stands before the party: a ward ring under each of them.
        var ward=c.Stage(hit+.42f,Vector3.Zero);
        int n=0;
        foreach(var at in F76Side(c)){
            Brief(ward.Floor($"Ward {n}",W(at)+SZ*.09f,2.6f,main,Surface.Corona,.75f),0,.6f,.4f);
            Brief(ward.Light($"Warded {n}",W(at)+SZ*1.1f,1.8f,light,Surface.Spark,.7f),.05f,.4f,.5f).Lavish=true;
            n++;
        }
        ward.Lasts(.7f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,40,true);
        Quake(c,born+.12f,.05f,.5f);
        return born+heave-.16f;
    }

    // ── Scale Warden · Dragon Pike · winged pike (Dark) ──────────────────────
    // A pike of black glass hangs over the target as the warden runs in and two
    // small wine-red wings unfold at its head. It drives down through the
    // target and the fel-green teeth along its blade snap shut.
    float F76DragonPike(Casting c)
    {
        c.Tone=null;
        Color glass=Rgb(.07f,.06f,.11f),sheen=Rgb(.2f,.16f,.3f),wine=Rgb(.5f,.06f,.15f),fel=Rgb(.45f,1,.3f);
        float hit=c.Contact,lead=Math.Min(.7f,hit-.06f);
        var dir=K9Dir(c);
        var axis=new Vector3(.5f,0,-1).Normalized();
        // Perpendicular to the pike and to the stage's left: the hinge for the wings and for the rows of teeth.
        var across=axis.Cross(SY).Normalized();
        const float half=1.8f;
        foreach(int m in c.Marks){
            var s=c.Stage(hit-lead,Places[m],Heading(dir),c.Who.Enemy?.85f:1);
            var aloft=new Vector3(-1.3f,0,3.1f);
            var sunk=new Vector3(.15f,0,.9f);
            var drive=s.Hub("Drive",aloft);
            drive.Path.AddRange([aloft,aloft,sunk,sunk]);drive.PathAt.AddRange([0,lead-.13f,lead,lead+.5f]);
            drive.Sizes.AddRange([(0,.15f),(.24f,1)]);
            drive.Duration=lead+.55f;drive.EndAtDuration=true;
            Piece K(Piece p)=>On(p,drive);
            Vector3 A(float along)=>aloft+axis*along;
            K(s.Limb("Shaft",A(-half),A(.75f),.11f,glass,Surface.Runestone));
            K(s.Limb("Butt",A(-half),A(-half-.3f),.2f,wine,Surface.Runestone,kind:Shape.Cone)).Segments=6;
            K(s.Add("Blade",Shape.FacetedBlade,A(1.25f),.5f,1.15f,glass,Surface.Runestone,Aim(axis)));
            K(s.Add("Edge",Shape.FacetedBlade,A(1.25f),.62f,1.25f,fel,Surface.Plasma,Aim(axis),.25f));
            var collar=K(s.Add("Collar",Shape.Torus,A(.7f),.3f,.3f,wine,Surface.Runestone,Aim(axis)));
            collar.Thickness=.4f;
            K(s.Ovoid("Glass sheen",A(.2f),axis,.16f,1.2f,sheen,Surface.Plasma));
            K(s.Light("Point",A(half),.6f,fel,Surface.Spark,.9f));
            for(int w=-1;w<=1;w+=2){
                // Folded back along the shaft at first, each wing swings out to the side.
                var root=A(.62f);
                var wing=K(s.Hub($"Wing {w}",root));
                wing.Hinge=across;wing.Turn.AddRange([(0,w*82),(.26f,w*82),(.46f,w*-8),(.54f,0)]);
                for(int j=0;j<3;j++){
                    var tip=root+SY*(w*(.95f-.12f*j))+axis*(-.55f+.42f*j);
                    On(s.Limb($"Wing bone {w}/{j}",root,tip,.07f,wine,Surface.Runestone),wing);
                }
                On(s.Ovoid($"Membrane {w}",root+SY*(w*.5f)-axis*.12f,across,.95f,.07f,wine,Surface.Plasma),wing);
                On(s.Light($"Wing spark {w}",root+SY*(w*.95f),.4f,fel,Surface.Spark,.8f),wing).Lavish=true;
                // The teeth stand out from the blade's edge and fold flat against it just after the blow.
                var jaw=K(s.Hub($"Teeth {w}",A(.8f)));
                jaw.Hinge=across;jaw.Turn.AddRange([(0,w*38),(lead-.02f,w*38),(lead+.07f,0)]);
                for(int k=0;k<3;k++){
                    var gum=A(.9f+.28f*k)+SY*(w*.17f);
                    On(s.Limb($"Tooth {w}/{k}",gum,gum+axis*.3f+SY*(w*.03f),.13f,fel,Surface.Plasma,.9f,Shape.Cone),jaw);
                }
            }
            var stain=s.Floor("Rift stain",new(.3f,0,.05f),3.4f,Rgb(.03f,.01f,.05f),Surface.Veil,.75f);
            stain.Blend=Blend.Alpha;stain.StartAt=lead;stain.FadeIn=.06f;
            Brief(s.Floor("Rift",new(.3f,0,.1f),3.2f,fel,Surface.Fracture,.95f),lead,.85f);
            Brief(s.Floor("Rift ring",new(.3f,0,.14f),4,wine,Surface.Wave,.9f),lead,.5f,.15f);
            Brief(s.Light("Driven",new(.1f,0,1),3.4f,fel.Lerp(Colors.White,.3f),Surface.Starburst,1),lead-.02f,.3f,.3f);
            Brief(s.Light("Snap",new(.5f,0,.5f),2.2f,fel,Surface.Starburst,.9f),lead+.07f,.22f,.3f).Lavish=true;
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.3f;
                var shard=s.Add($"Glass {i}",Shape.FacetedBlade,default,.18f,.5f,i%2==0?glass:wine,Surface.Runestone,new(i*45,30,i*75));
                Arc(shard,new(.3f,0,.4f),new(.3f+1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.12f),.9f,8);
                Brief(shard,lead+.01f*i,.5f);shard.SwingDegrees=360;shard.FadeOut=.1f;shard.Lavish=i>2;
            }
            var smoke=s.Light("Wine smoke",new(.3f,0,1),2.6f,wine,Surface.Smoke,.5f);
            Brief(smoke,lead+.05f,.8f,.6f);smoke.Travel=SZ;smoke.Lavish=true;
            s.Lasts(lead+.95f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,30,true);
        Quake(c,hit+.07f,.06f,.15f);
        return hit;
    }

    // ── Flame Channeler · Ember Bead · ember beads ───────────────────────────
    // A string of prayer beads swings out from the caster's hand. The end bead
    // lights, slips its cord and flies to the target.
    float F77EmberBead(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color brass=Rgb(.74f,.54f,.2f),ember=Rgb(1,.48f,.12f),indigo=Rgb(.2f,.16f,.52f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.6f),land=hit-born,slip=Math.Max(.12f,Math.Min(.3f,land-.2f));
        c.Beats(formed:born+.1f,act:born+slip,settle:hit+.06f,end:hit+.7f);
        float yaw=Heading(K9Dir(c));
        var s=c.Stage(born,c.Source,yaw);
        var hand=new Vector3(.5f,0,F75Body(c.Who.Id)*.66f);
        const float drop=.85f;
        // The string hangs from the hand, swings back a little and whips forward.
        var swing=s.Hub("String",hand);
        swing.Hinge=SY;swing.Turn.AddRange([(0,8),(.1f,26),(slip,-75),(slip+.14f,-58),(slip+.3f,-66)]);
        swing.Sizes.AddRange([(0,.3f),(.08f,1),(slip+.2f,1),(slip+.3f,.2f)]);
        swing.Duration=slip+.3f;swing.EndAtDuration=true;
        Piece K(Piece p)=>On(p,swing);
        K(s.Limb("Cord",hand,hand-SZ*drop,.03f,indigo,Surface.Plain));
        for(int i=0;i<5;i++)
            K(s.Ovoid($"Bead {i}",hand-SZ*(.1f+.14f*i),SZ,.13f,.13f,i%2==0?brass:indigo,i%2==0?Surface.Bronze:Surface.Plasma));
        K(s.Limb("Tassel",hand+SZ*.02f,hand+SZ*.3f,.12f,indigo,Surface.Plain,kind:Shape.Cone));
        var last=K(s.Ovoid("End bead",hand-SZ*drop,SZ,.24f,.24f,ember,Surface.Plasma));
        Brief(last,0,slip);last.FadeOut=0;
        Brief(K(s.Light("Kindle",hand-SZ*drop,.9f,ember,Surface.Spark,.95f)),.1f,slip-.1f,.3f);
        // Where the end bead is when the string points forward and lets it go.
        float turn=Mathf.DegToRad(-75);
        var loose=hand+new Vector3(-MathF.Sin(turn),0,-MathF.Cos(turn))*drop;
        foreach(int m in c.Marks){
            var aim=F75Local(c.Source,yaw,Places[m])+SZ*Math.Min(1.3f,F75Body(m)*.6f);
            var floor=aim with{Z=0};
            var bead=s.Ovoid($"Ember {m}",loose,SZ,.26f,.26f,ember,Surface.Plasma,.95f);
            Arc(bead,loose,aim,.45f,8);
            Brief(bead,slip,land-slip);bead.FadeOut=0;
            var glow=s.Light($"Ember light {m}",loose,1,ember,Surface.Spark,.9f);
            glow.Path.AddRange(bead.Path);Brief(glow,slip,land-slip);glow.FadeOut=0;
            var tail=s.Streak($"Ember tail {m}",loose-SX*.9f,loose,.24f,light,.75f);
            tail.Path.AddRange(bead.Path.Select(point=>point-SX*.45f));Brief(tail,slip,land-slip);tail.FadeOut=0;tail.Lavish=true;
            Brief(s.Light($"Burst {m}",aim,2.1f,light,Surface.Starburst,.95f),land-.02f,.22f,.3f);
            Brief(s.Floor($"Scorch ring {m}",floor+SZ*.09f,2.3f,main,Surface.Wave,.8f),land,.38f,.2f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.6f;
                var cinder=s.Ovoid($"Cinder {m}/{i}",aim,SZ,.12f,.12f,i%2==0?ember:brass,Surface.Plasma,.9f);
                Arc(cinder,aim,floor+new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),.08f),.5f,6);
                Brief(cinder,land+.01f*i,.36f);cinder.Lavish=i>1;
            }
        }
        s.Lasts(land+.45f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.3f,3);
        return born+Math.Max(.05f,slip-.1f);
    }

    // ── Flame Channeler · Flash Seal · sealing wax and signet ────────────────
    // A great stick of sealing wax in a brass holder rises upstage of the enemy
    // and tips over them. A molten drop falls before each foe, a brass signet
    // stamps down on it and the wax sets hard.
    float F77FlashSeal(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color wax=Rgb(.72f,.08f,.08f),melt=Rgb(.95f,.25f,.12f),brass=Rgb(.74f,.54f,.2f),cream=Rgb(.6f,.55f,.42f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.92f),land=hit-born,drip=land-.38f;
        c.Beats(formed:born+.3f,act:born+drip-.06f,settle:hit+.1f,end:hit+1);
        var dir=K9Dir(c);
        var seat=F75Upstage(c.Centre,2.3f,1.2f);
        var aim=c.Centre-seat;aim.Y=0;
        float yaw=Heading(aim.Length()>.3f?aim:dir),length=c.Who.Enemy?2.1f:2.6f;
        var s=c.Stage(born,seat,yaw);
        Ground(s,Vector3.Zero,2,main,light,false,land+.95f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,length+1.2f,.02f,.26f,land+.55f,.3f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Add("Holder",Shape.Cylinder,new(0,0,.1f),1,.2f,brass,Surface.Bronze)).Segments=12;
        R(s.Limb("Stem",new(0,0,.15f),new(0,0,.72f),.2f,brass,Surface.Bronze));
        var pivot=new Vector3(0,0,.72f);
        var tip=R(s.Hub("Tip",pivot));
        tip.Hinge=SY;tip.Turn.AddRange([(0,-8),(drip-.2f,-8),(drip-.02f,60),(drip+.34f,60),(land+.25f,6)]);
        Piece T(Piece p)=>On(p,tip);
        T(s.Limb("Wax stick",pivot,pivot+SZ*length,.44f,wax,Surface.Ivory)).Segments=6;
        T(s.Limb("Wrapper",pivot+SZ*.1f,pivot+SZ*(length*.4f),.5f,cream,Surface.Ivory)).Segments=6;
        var label=T(s.Add("Band",Shape.Torus,pivot+SZ*(length*.42f),.5f,.5f,brass,Surface.Bronze));
        label.Thickness=.2f;
        var wick=T(s.Ovoid("Molten end",pivot+SZ*length,SZ,.5f,.4f,melt,Surface.Plasma,.8f));
        wick.StartAt=.28f;wick.FadeIn=.15f;
        // The end of the stick once it has tipped over, where the drops leave it.
        float over=Mathf.DegToRad(60);
        var nib=pivot+new Vector3(MathF.Sin(over),0,MathF.Cos(over))*length;
        int n=0;
        foreach(int m in c.Marks){
            // The seal is set a step short of each foe, on the caster's side, so the signet does not come down through it.
            var spot=F75Local(seat,yaw,Places[m]-dir*.6f) with{Z=0};
            float fallAt=drip+.015f*n,splat=fallAt+.22f,began=splat-.08f;
            var bead=s.Ovoid($"Drop {m}",nib,SZ,.26f,.34f,melt,Surface.Plasma,.9f);
            Arc(bead,nib,spot+SZ*.1f,.5f,8);Brief(bead,fallAt,splat-fallAt);bead.FadeOut=0;
            var puddle=s.Ovoid($"Wax pool {m}",spot+SZ*.05f,SZ,.95f,.14f,wax,Surface.Ivory);
            puddle.Sizes.AddRange([(0,.2f),(.1f,1)]);Brief(puddle,splat,land-splat+.03f);puddle.FadeOut=0;
            var hot=s.Floor($"Hot wax {m}",spot+SZ*.13f,1.1f,melt,Surface.Stud,.7f);
            Brief(hot,splat,land-splat+.1f,.3f);hot.Lavish=true;
            Vector3 above=spot+SZ*2.8f,press=spot+SZ*.12f;
            var signet=s.Hub($"Signet {m}",above);
            signet.StartAt=began;
            signet.Path.AddRange([above,above,press,press,spot+SZ*1.7f]);
            signet.PathAt.AddRange([0,land-.13f-began,land-began,land+.22f-began,land+.5f-began]);
            signet.Sizes.AddRange([(0,.3f),(.07f,1)]);
            signet.Duration=land+.5f-began;signet.EndAtDuration=true;
            On(s.Add($"Die {m}",Shape.Cylinder,above,.72f,.2f,brass,Surface.Bronze),signet).Segments=12;
            On(s.Limb($"Handle {m}",above+SZ*.1f,above+SZ*.8f,.2f,cream,Surface.Ivory),signet);
            On(s.Ovoid($"Pommel {m}",above+SZ*.86f,SZ,.36f,.3f,brass,Surface.Bronze),signet);
            var seal=s.Add($"Seal {m}",Shape.Cylinder,spot+SZ*.08f,.9f,.12f,wax,Surface.Ivory);
            seal.Segments=14;seal.StartAt=land;
            var crest=s.Floor($"Crest {m}",spot+SZ*.16f,.8f,cream,Surface.Sundial,.9f);
            crest.Blend=Blend.Alpha;crest.StartAt=land+.02f;
            Brief(s.Light($"Flash {m}",spot+SZ*.3f,2.4f,light,Surface.Starburst,.95f),land-.02f,.24f,.3f);
            Brief(s.Floor($"Set ring {m}",spot+SZ*.1f,2.6f,main,Surface.Wave,.8f),land,.4f,.2f).Lavish=true;
            n++;
        }
        s.Lasts(land+.95f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        return born+drip-.12f;
    }

    // ── Flame Channeler · Cinder Bolts · cinder orrery ───────────────────────
    // A brass orrery rises upstage of the caster and spins up. Each of its
    // three arms flings its glowing bead at the enemy, then the arms come round
    // again and fling a second set.
    float F77CinderBolts(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color brass=Rgb(.74f,.54f,.2f),cinder=Rgb(1,.5f,.12f),night=Rgb(.1f,.14f,.42f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),land=hit-born;
        float[] fling=[land-.3f,land];
        c.Beats(formed:born+.4f,act:born+fling[0]-.05f,settle:hit+.36f,end:hit+1.15f);
        var seat=F75Upstage(c.Source+K9Dir(c)*.7f,2.3f,1.1f);
        var s=c.Stage(born,seat);
        Ground(s,Vector3.Zero,2.1f,main,light,false,land+1.1f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.6f,.02f,.28f,land+.75f,.3f);
        Piece R(Piece part)=>On(part,rise);
        R(s.Add("Plinth",Shape.Cylinder,new(0,0,.08f),1.1f,.16f,brass,Surface.Bronze)).Segments=14;
        var dial=R(s.Add("Night dial",Shape.Torus,new(0,0,.18f),.8f,.8f,night,Surface.Runestone));
        dial.Thickness=.22f;
        R(s.Limb("Column",new(0,0,.1f),new(0,0,1.55f),.13f,brass,Surface.Bronze));
        var axle=new Vector3(0,0,1.55f);
        R(s.Ovoid("Sun",axle+SZ*.3f,SZ,.46f,.46f,cinder,Surface.Plasma));
        R(s.Light("Sun glow",axle+SZ*.3f,1.5f,cinder,Surface.Corona,.6f));
        var meridian=R(s.Add("Meridian",Shape.Torus,axle+SZ*.3f,.8f,.8f,brass,Surface.Bronze,Aim(SX)));
        meridian.Thickness=.06f;meridian.Segments=24;
        // The arms turn about the column, faster and faster. The same angle places each flung bead.
        float Angle(float seconds)=>MathF.Tau*(.5f*seconds+1.5f*seconds*seconds);
        var spin=R(s.Hub("Arms",axle));
        spin.Animate=(p,t)=>p.Node.Basis=new Basis(SZ,Angle(t));
        float[] reach=[1,1.3f,1.6f];
        for(int k=0;k<3;k++){
            float a=k*MathF.Tau/3,lift=.1f*k;
            var end=axle+new Vector3(reach[k]*MathF.Cos(a),reach[k]*MathF.Sin(a),lift);
            On(s.Limb($"Arm {k}",axle+SZ*lift,end,.06f,brass,Surface.Bronze),spin);
            var orbit=On(s.Add($"Orbit ring {k}",Shape.Torus,end,.42f,.42f,night,Surface.Runestone),spin);
            orbit.Thickness=.2f;
            for(int v=0;v<2;v++){
                var bead=On(s.Ovoid($"Bead {k}/{v}",end,SZ,.28f,.28f,cinder,Surface.Plasma),spin);
                float begin=v==0?.3f:fling[0]+.1f;
                Brief(bead,begin,fling[v]-begin,.2f);bead.FadeOut=0;
            }
        }
        int n=0;
        foreach(int m in c.Marks){
            var aim=F75Local(seat,0,Places[m])+SZ*Math.Min(1.3f,F75Body(m)*.6f);
            for(int v=0;v<2;v++){
                int arm=(n+v)%3;
                float leave=fling[v]+.015f*n,arrive=land+.3f*v+.015f*n;
                float a=arm*MathF.Tau/3+Angle(leave);
                var start=axle+new Vector3(reach[arm]*MathF.Cos(a),reach[arm]*MathF.Sin(a),.1f*arm);
                var bolt=s.Ovoid($"Bolt {m}/{v}",start,SZ,.3f,.3f,cinder,Surface.Plasma,.95f);
                Arc(bolt,start,aim,.9f,8);Brief(bolt,leave,arrive-leave);bolt.FadeOut=0;
                var spark=s.Light($"Bolt light {m}/{v}",start,1.1f,cinder,Surface.Spark,.9f);
                spark.Path.AddRange(bolt.Path);Brief(spark,leave,arrive-leave);spark.FadeOut=0;spark.Lavish=true;
                Brief(s.Light($"Strike {m}/{v}",aim,2.2f-.3f*v,light,Surface.Starburst,.95f),arrive-.02f,.22f,.3f);
                Brief(s.Floor($"Cinder ring {m}/{v}",aim with{Z=.1f},2.6f,main,Surface.Wave,.8f),arrive,.38f,.2f).Lavish=v==1;
            }
            n++;
        }
        s.Lasts(land+1.1f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        var again=Sparks(c,c.Centre,hit+.3f);
        Flash(again,c.Pal,Up,0,.35f,3);
        Quake(c,hit+.3f,.04f,.15f);
        return born+fling[0]-.06f;
    }

    // ── Flame Channeler · Burn Away · vellum scroll (Light) ──────────────────
    // A white vellum scroll on gold rollers unrolls from a slim stand in front
    // of the target and its wards are drawn onto the page as gold script. The
    // page burns from the bottom up in pale flame and curls away.
    float F77BurnAway(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color vellum=Rgb(.62f,.61f,.56f),marble=Rgb(.56f,.56f,.54f),gold=Rgb(1,.78f,.25f),sky=Rgb(.62f,.82f,1),pale=Rgb(.9f,.95f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),land=hit-born;
        c.Beats(formed:born+.5f,act:hit-.1f,settle:hit+.15f,end:hit+1);
        int victim=c.Marks[0];
        var dir=K9Dir(c);
        var seat=K9Open(Places[victim]-dir*1.15f,.5f,-dir);
        var aim=Places[victim]-seat;aim.Y=0;
        float yaw=Heading(aim.Length()>.3f?aim:dir),top=c.Who.Enemy?2.2f:2.5f;
        var s=c.Stage(born,seat,yaw);
        var post=new Vector3(0,1,0);
        Ground(s,post,1.4f,main,light,false,land+.95f);
        var rise=K9Rise(s,"Rise",post,top+1,.02f,.22f,land+.6f,.3f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Limb("Stand",post-SZ*.2f,post+SZ*(top+.25f),.12f,marble,Surface.Masonry));
        R(s.Add("Stand foot",Shape.Cylinder,post+SZ*.08f,.6f,.16f,marble,Surface.Masonry)).Segments=10;
        R(s.Limb("Arm",new(0,1.05f,top+.2f),new(0,-.1f,top+.2f),.07f,gold,Surface.Bronze));
        R(s.Limb("Hanger",new(0,0,top+.2f),new(0,0,top),.03f,gold,Surface.Plain));
        R(s.Limb("Top roller",new(0,-.78f,top),new(0,.78f,top),.16f,gold,Surface.Bronze));
        for(int side=-1;side<=1;side+=2)
            R(s.Ovoid($"Knob {side}",new(0,side*.82f,top),SY,.26f,.2f,gold,Surface.Bronze));
        // The lower roller runs down and the page follows it as five strips.
        const float foot=.5f;
        var held=new Vector3(0,0,top-.12f);
        var lower=s.Hub("Lower roller",held);
        lower.StartAt=.2f;
        lower.Path.AddRange([held,held,new(0,0,foot)]);lower.PathAt.AddRange([0,.04f,.3f]);
        lower.Duration=land+.22f;lower.EndAtDuration=true;
        On(s.Limb("Roller",held-SY*.74f,held+SY*.74f,.14f,gold,Surface.Bronze),lower);
        for(int side=-1;side<=1;side+=2)
            On(s.Ovoid($"Roller knob {side}",held+SY*(side*.78f),SY,.22f,.18f,gold,Surface.Bronze),lower);
        float span=top-.12f-foot,row=span/5;
        for(int i=0;i<5;i++){
            float mid=top-.1f-row*(i+.5f),shown=.24f+.052f*i,gone=land+.06f*(4-i)+.1f;
            var strip=s.Add($"Page {i}",Shape.Rect,new(0,0,mid),1.34f,row+.02f,vellum,Surface.Plain,new(0,0,90));
            strip.StartAt=shown;strip.FadeIn=.06f;strip.Duration=gone-shown;strip.EndAtDuration=true;strip.FadeOut=.1f;
        }
        // Three wards leave the target and are written on the middle of the page.
        var target=F75Local(seat,yaw,Places[victim]);
        var chest=target+SZ*Math.Min(1.4f,F75Body(victim)*.65f);
        for(int k=0;k<3;k++){
            int line=1+k;
            float mid=top-.1f-row*(line+.5f),leave=.46f+.08f*k,write=leave+.22f,gone=land+.06f*(4-line)+.1f;
            var ward=s.Light($"Ward {k}",chest,1.1f,sky,Surface.Iris,.9f);
            Arc(ward,chest+SZ*(.2f*(k-1)),new(-.06f,0,mid),.35f,8);
            Brief(ward,leave,write-leave);ward.GrowTo=.4f;ward.FadeOut=.05f;
            var script=s.Add($"Script {k}",Shape.Rect,new(-.03f,0,mid),1.05f,row*.8f,gold,Surface.Helix,new(0,0,90),.95f);
            script.StartAt=write;script.FadeIn=.08f;script.Duration=Math.Max(.1f,gone-write);script.EndAtDuration=true;script.FadeOut=.08f;
        }
        var flame=s.Light("Pale flame",new(-.05f,0,foot),1.5f,pale,Surface.Flame,.9f);
        flame.Path.AddRange([new(-.05f,0,foot),new(-.05f,0,top)]);flame.PathAt.AddRange([0,.4f]);
        Brief(flame,land,.5f);
        for(int side=-1;side<=1;side+=2){
            var lick=s.Light($"Lick {side}",new(-.05f,side*.45f,foot),1,sky.Lerp(Colors.White,.5f),Surface.Flame,.8f);
            lick.Path.AddRange([new(-.05f,side*.45f,foot),new(-.05f,side*.45f,top)]);lick.PathAt.AddRange([0,.4f]);
            Brief(lick,land+.03f,.48f);lick.Lavish=true;
        }
        for(int i=0;i<6;i++){
            float a=i*2.399963f;
            var flake=s.Add($"Curl {i}",Shape.Rect,default,.3f,.26f,i%2==0?vellum:gold,Surface.Plain,new(i*40,25,i*65));
            var start=new Vector3(0,.5f*MathF.Cos(a),foot+span*(i/6f));
            Arc(flake,start,start+new Vector3(-.5f+.3f*MathF.Sin(a),.9f*MathF.Cos(a),1+.2f*(i%3)),.4f,8);
            Brief(flake,land+.05f+.05f*i,.6f);flake.SwingDegrees=420;flake.Lavish=i%2==1;
        }
        foreach(int m in c.Marks){
            var feet=F75Local(seat,yaw,Places[m]);
            Brief(s.Floor($"Unwarded {m}",feet+SZ*.1f,3,main,Surface.Wave,.85f),land,.45f,.2f);
            Brief(s.Light($"Bared {m}",feet+SZ*Math.Min(1.4f,F75Body(m)*.65f),2.4f,pale,Surface.Starburst,.9f),land-.02f,.26f,.3f);
        }
        s.Lasts(land+.95f);
        var fx=Sparks(c,Places[victim],hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        return born+Math.Max(.1f,land-.25f);
    }

    // ── Flame Channeler · Sunfall · brass sun ────────────────────────────────
    // A beaten-brass sun with twelve rays rises upstage of the enemy like a dawn
    // over a warning ring. It tips forward on its edge and falls face down across
    // the line, and its rays stay stuck in the ground.
    float F77Sunfall(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color brass=Rgb(.8f,.6f,.2f),beaten=Rgb(.6f,.42f,.14f),ember=Rgb(.82f,.14f,.08f),sky=Rgb(.3f,.6f,.92f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),land=hit-born,tip=land-.3f;
        c.Beats(formed:born+.6f,act:born+tip,settle:hit+.14f,end:hit+1.25f);
        // The whole sun, rays included, is two of these across. It stands on its lowest ray.
        float outer=.8f*Math.Clamp(c.Spread*.9f,2,c.Who.Enemy?2.1f:2.7f);
        var seat=c.Centre+new Vector3(0,0,-outer);
        float yaw=Heading(new Vector3(0,0,1));
        var s=c.Stage(born,seat,yaw);
        Ground(s,Vector3.Zero,outer*1.9f,main,light,false,land+.3f);
        var middle=new Vector3(0,0,outer);
        // It climbs out of the floor standing on edge, then turns about that edge and falls toward the camera.
        var sun=s.Hub("Sun",Vector3.Zero);
        sun.Path.AddRange([-SZ*(2*outer+.4f),Vector3.Zero]);sun.PathAt.AddRange([.05f,.55f]);
        sun.Duration=land+.14f;sun.EndAtDuration=true;
        sun.Animate=(p,t)=>{
            float fallen=t<tip?-6f:t<land?Mathf.Lerp(-6f,90f,MathF.Pow((t-tip)/(land-tip),2)):90f;
            p.Node.Basis=new Basis(SY,Mathf.DegToRad(fallen));
        };
        Piece OnSun(Piece part)=>On(part,sun);
        var disc=OnSun(s.Add("Disc",Shape.Cylinder,middle,outer*1.15f,.22f,brass,Surface.Bronze,Aim(SX)));
        disc.Segments=24;
        OnSun(s.Ovoid("Boss",middle,SX,outer*.6f,.5f,beaten,Surface.Bronze));
        for(int face=-1;face<=1;face+=2){
            var enamel=OnSun(s.Add($"Ember ring {face}",Shape.Torus,middle+SX*(face*.12f),outer*.86f,outer*.86f,ember,Surface.Runestone,Aim(SX)));
            enamel.Thickness=.08f;enamel.Segments=28;
        }
        var heaven=OnSun(s.Add("Sky ring",Shape.Torus,middle+SX*.12f,outer*1.04f,outer*1.04f,sky,Surface.Runestone,Aim(SX)));
        heaven.Thickness=.06f;heaven.Segments=28;
        for(int i=0;i<12;i++){
            float a=i*MathF.Tau/12-MathF.PI*.5f,len=outer*(i%2==0?.44f:.26f);
            var radial=new Vector3(0,MathF.Cos(a),MathF.Sin(a));
            var ray=OnSun(s.Limb($"Ray {i}",middle+radial*(outer*.54f),middle+radial*(outer*.56f+len),.42f,i%2==0?brass:beaten,Surface.Bronze,kind:Shape.Cone));
            ray.Segments=6;ray.StartAt=.3f+.02f*i;ray.GrowFrom=.2f;ray.Duration=.14f;
        }
        OnSun(s.Light("Dawn",middle-SX*.3f,outer*3.2f,light,Surface.Corona,.5f)).StartAt=.2f;
        OnSun(s.Light("Dawn rays",middle-SX*.3f,outer*3.6f,light.Lerp(Colors.White,.3f),Surface.Starburst,.4f)).Lavish=true;
        var mark=new Vector3(outer,0,0);
        var warn=s.Floor("Warning",mark+SZ*.09f,outer*2.2f,main,Surface.Corona,.85f);
        Brief(warn,.15f,land-.15f,.4f);warn.FadeIn=.15f;warn.SpinDegreesPerSecond=45;warn.FadeOut=.06f;
        var gloom=s.Floor("Shadow",mark+SZ*.06f,outer*2,Rgb(.03f,.02f,.02f),Surface.Veil,.65f);
        gloom.Blend=Blend.Alpha;Brief(gloom,tip,land-tip,.3f);gloom.FadeOut=.05f;
        s.Lasts(land+.3f);
        // What is left: the cracked ground, the disc for a moment and twelve rays standing where they struck.
        float fit=c.Spread/3.2f,far=outer*.78f/fit;
        var crater=c.Stage(hit,c.Centre,yaw,fit);
        Fissures(crater,main,light);
        Brief(crater.Light("Sunburst",new(0,0,1),9,light,Surface.Starburst,1),-.02f,.4f,.35f);
        var lying=crater.Add("Fallen disc",Shape.Cylinder,new(0,0,.16f),outer*1.15f/fit,.2f,brass,Surface.Bronze);
        lying.Segments=24;Brief(lying,0,.5f);lying.FadeOut=.12f;
        var heat=crater.Floor("Heat",new(0,0,.13f),outer*2.3f/fit,ember,Surface.Stud,.5f);
        Brief(heat,0,1.1f);heat.FadeOut=.5f;
        for(int i=0;i<12;i++){
            float a=i*MathF.Tau/12+.13f,len=(i%2==0?1.25f:.95f)/fit;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var stuck=crater.Limb($"Stuck ray {i}",radial*(far+.3f/fit)+SZ*len,radial*far-SZ*.15f,.42f/fit,i%2==0?brass:beaten,Surface.Bronze,kind:Shape.Cone);
            stuck.Segments=6;stuck.StartAt=.02f+.008f*i;stuck.GrowFrom=.4f;stuck.Duration=.08f;stuck.Lavish=i%3==2;
        }
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.8f;
            var chip=crater.Add($"Enamel {i}",Shape.FacetedBlade,default,.22f,.5f,i%2==0?sky:ember,Surface.Runestone,new(i*45,30,i*70));
            Arc(chip,new(0,0,.5f),new(2.2f*MathF.Cos(a),2.2f*MathF.Sin(a),.12f),1.2f,8);
            Brief(chip,.02f*i,.6f);chip.SwingDegrees=380;chip.FadeOut=.1f;chip.Lavish=i>1;
        }
        crater.Lasts(1.25f);
        foreach(int m in c.Marks){
            var burn=c.Stage(hit+.04f,Places[m]);
            Brief(burn.Light("Seared",new(0,0,1),2.3f,light,Surface.Starburst,.9f),0,.24f,.3f);
            Brief(burn.Floor("Sear ring",new(0,0,.15f),3,main,Surface.Wave,.8f),0,.4f,.15f).Lavish=true;
            var fleck=burn.Add("Brass fleck",Shape.BevelBlock,default,.26f,.2f,brass,Surface.Bronze,new(20,30,40));
            Arc(fleck,new(0,0,.9f),new(.7f,-.5f,.12f),.6f,6);Brief(fleck,0,.45f);fleck.SwingDegrees=320;fleck.FadeOut=.1f;
            burn.Lasts(.55f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.6f,7);
        Scatter(fx,c.Pal,Up*.3f,0,1,52,true);
        Quake(c,born+.08f,.05f,.4f);
        return born+tip;
    }
}
