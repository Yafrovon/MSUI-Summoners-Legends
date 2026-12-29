using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Family moves for the Dreadlord (15), the Dragon Guardian (16) and the Naga
// Siren (17): each basic, second skill and alternate signature of the family
// has a subject of its own, made of the family's materials. Colours are the
// subject's own. The caster's element regrades them, except for a move that
// only one element has, which is written in that element's colours outright.
public partial class Valley
{
    static Sculptor[] Moves05Table()=>[
        new("kind:15:0","signet seal",(v,c)=>v.F15DreadSeal(c),.05f),
        new("kind:15:1:Web","canopy bed",(v,c)=>v.F15SleepShroud(c),.06f),
        new("shelf:kind:15:1:Drain","puppet crossbar",(v,c)=>v.F15MindThief(c),.08f),
        new("shelf:kind:15:1:Plague","organ pipes",(v,c)=>v.F15CarrionBreath(c),.08f),
        new("kind:15:2:Snare","roost beam",(v,c)=>v.F15BatSwarm(c),.14f),
        new("kind:15:2:Bastion","horned helm",(v,c)=>v.F15BlackMantle(c),.26f),
        new("shelf:kind:16:0","hoard coin",(v,c)=>v.F16HoardCoin(c),.05f),
        new("shelf:kind:16:1:Nova","sapphire spill",(v,c)=>v.F16CrystalBreath(c),.08f),
        new("kind:16:1:Volley","shed scales",(v,c)=>v.F16ScaleVolley(c),.1f),
        new("kind:16:1:Mark","dragon gong",(v,c)=>v.F16DrakeCall(c),.06f),
        new("kind:16:2:Meteor","horn lance",(v,c)=>v.F16CometLance(c),.26f),
        new("kind:16:2:Prison","great crown",(v,c)=>v.F16FrozenCrown(c),.22f),
        new("shelf:kind:17:0","spark eel",(v,c)=>v.F17SparkEel(c),.05f),
        new("kind:17:1:Mend","kelp fronds",(v,c)=>v.F17KelpBalm(c),0),
        new("shelf:kind:17:1:Purify","pearl string",(v,c)=>v.F17PearlSong(c),0),
        new("shelf:kind:17:1:Pulse","shell tambourine",(v,c)=>v.F17SurfDance(c),0),
        new("kind:17:2:Haven","scaled orb",(v,c)=>v.F17OceanVeil(c),0),
        new("kind:17:2:Revive","lighthouse",(v,c)=>v.F17DrownedCall(c),0)];

    // Open floor upstage of a point, for a subject that stands beside its caster.
    Vector3 F15Upstage(Casting c,Vector3 near,float back)=>
        K9Open(near+new Vector3(0,0,-back*(c.Who.Enemy?.6f:1)),1.2f,new Vector3(0,0,-1));
    // World left of a flat direction: workshop +Y of a stage turned by Heading(direction).
    static Vector3 F15Left(Vector3 dir)=>new(dir.Z,0,-dir.X);
    // A point of a stage at seat, turned by Heading(dir), in the axes of a stage at the world origin.
    static Vector3 F15Out(Vector3 seat,Vector3 dir,float scale,Vector3 p)=>W(seat+(dir*p.X+F15Left(dir)*p.Y+Vector3.Up*p.Z)*scale);
    // A world point in the axes of an unscaled stage at seat turned by Heading(dir).
    static Vector3 F15In(Vector3 seat,Vector3 dir,Vector3 world)
    {
        var d=world-seat;
        return new(d.Dot(dir),d.Dot(F15Left(dir)),d.Y);
    }
    // A round plate that faces along its axis.
    static Piece F15Lens(Sculpt s,string name,Vector3 at,Vector3 axis,float width,float thick,Color tint,Surface surface=Surface.Bronze)=>
        s.Ovoid(name,at,axis,width,thick,tint,surface);

    // ── Dreadlord · Dread Seal · signet seal ─────────────────────────────────
    // A horned signet on a short stem drops out of the air before the target,
    // stamps it like wax and lifts away. A sigil is left on it and on the floor.
    float F15DreadSeal(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.22f,.24f,.34f),violet=Rgb(.46f,.2f,.72f),wax=Rgb(.78f,.1f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.45f),stamp=hit-born;
        c.Beats(Math.Min(born+.18f,hit-.2f),hit-.14f,hit+.06f,hit+.5f);
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            float chest=Math.Clamp(bodies.GetValueOrDefault(m,2f)*.55f,.8f,1.5f);
            var s=c.Stage(born,Places[m],Heading(dir));
            s.Floor("Stain",new(0,0,.05f),2.2f,Rgb(.05f,.01f,.03f),Surface.Veil,.6f).Blend=Blend.Alpha;
            // The seal is built upright and the carrier tips its face toward the target.
            var o=new Vector3(-.45f,0,chest);
            var seal=s.Hub("Seal",o);
            seal.Facing=Facing.Custom;seal.Euler=new(0,-52,0);
            seal.Path.AddRange([o+new Vector3(-1.3f,0,2.1f),o+new Vector3(-1,0,1.5f),o,o+new Vector3(-.5f,0,.7f)]);
            seal.PathAt.AddRange([0,.16f,stamp,stamp+.22f]);
            seal.GrowFrom=.3f;seal.Duration=.16f;
            Piece S(Piece p){On(p,seal);p.EndAtDuration=true;p.Duration=stamp+.3f;p.FadeOut=.08f;return p;}
            S(s.Add("Die",Shape.BevelBlock,o+SZ*.1f,.66f,.5f,iron,Surface.Runestone));
            S(s.Add("Sigil face",Shape.Disc,o-SZ*.17f,.6f,.6f,wax,Surface.ThunderSigil,new(90,0,0),.9f));
            S(s.Limb("Stem",o+SZ*.3f,o+SZ*.95f,.2f,iron,Surface.Runestone));
            S(s.Ovoid("Pommel",o+SZ*1.02f,SZ,.36f,.3f,violet,Surface.Plasma));
            S(s.Add("Collar",Shape.Torus,o+SZ*.36f,.4f,.4f,violet,Surface.Plasma)).Thickness=.3f;
            for(int side=-1;side<=1;side+=2){
                var root=o+new Vector3(0,side*.26f,.3f);
                var bend=root+new Vector3(0,side*.3f,.26f);
                S(s.Limb($"Horn {side}",root,bend,.2f,iron,Surface.Runestone));
                S(s.Limb($"Horn tip {side}",bend,root+new Vector3(0,side*.34f,.66f),.16f,violet,Surface.Plasma,kind:Shape.Cone));
            }
            S(s.Light("Dread",o+SZ*.3f,1.5f,main,Surface.Smoke,.4f));
            Brief(s.Floor("Sigil",new(0,0,.09f),2.3f,wax,Surface.ThunderSigil,.95f),stamp,.5f,.6f);
            Brief(s.Floor("Seal ring",new(0,0,.11f),2.9f,main,Surface.Wave,.85f),stamp,.4f,.2f).Lavish=true;
            Brief(s.Light("Stamp",new(0,0,chest),2.2f,light,Surface.Starburst,.95f),stamp-.02f,.24f,.3f);
            Brief(s.Light("Brand",new(.1f,0,chest),1.1f,wax,Surface.ThunderSigil,.95f),stamp,.42f,.5f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var drip=s.Ovoid($"Wax {i}",default,SZ,.14f,.18f,wax,Surface.Plasma);
                Arc(drip,new(0,0,chest),new(.7f*MathF.Cos(a),.7f*MathF.Sin(a),.08f),.5f,6);
                Brief(drip,stamp+.01f*i,.34f);drip.Lavish=i%2==1;
            }
            s.Lasts(stamp+.55f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.3f,3);
        return born+.02f;
    }

    // ── Dreadlord · Sleep Shroud · canopy bed ────────────────────────────────
    // Four iron bedposts rise at the corners of the enemy line and rails link
    // them. Velvet curtains slide shut along every side, hold and draw back.
    float F15SleepShroud(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.13f,.14f,.2f),velvet=Rgb(.55f,.07f,.12f),gold=Rgb(.95f,.75f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),shut=hit-born;
        c.Beats(Math.Min(born+.4f,hit-.35f),hit-.3f,hit+.1f,hit+1);
        float r=Math.Min(c.Spread*.72f,3.2f)+.2f,tall=c.Who.Enemy?2.5f:2.9f;
        var s=c.Stage(born,c.Centre,Heading(K9Dir(c)));
        Ground(s,Vector3.Zero,2*r+.6f,main,light,false,shut+1);
        var rise=K9Rise(s,"Rise",Vector3.Zero,tall+.6f,.03f,.3f,shut+.62f,.3f);
        Piece R(Piece p)=>On(p,rise);
        Vector3[] corner=[new(r,r,0),new(-r,r,0),new(-r,-r,0),new(r,-r,0)];
        var mid=SZ*(tall*.5f+.1f);
        for(int i=0;i<4;i++){
            var foot=corner[i];
            var next=corner[(i+1)%4];
            var post=R(s.Limb($"Post {i}",foot-SZ*.2f,foot+SZ*tall,.22f,iron,Surface.Runestone));
            post.Segments=8;
            R(s.Ovoid($"Knop {i}",foot+SZ*(tall*.5f),SZ,.34f,.3f,iron,Surface.Runestone)).Lavish=true;
            R(s.Ovoid($"Finial {i}",foot+SZ*(tall+.14f),SZ,.36f,.44f,gold,Surface.Bronze));
            var flame=R(s.Light($"Candle {i}",foot+SZ*(tall+.55f),.7f,gold,Surface.Flame,.9f));
            flame.StartAt=.3f+.04f*i;flame.Lavish=i%2==1;
            var rail=R(s.Limb($"Rail {i}",foot+SZ*tall,next+SZ*tall,.12f,iron,Surface.Runestone));
            rail.Segments=8;rail.StartAt=.26f+.03f*i;rail.FadeIn=.1f;
            // Three strips draw out from each post and meet in the middle of the side.
            var along=(next-foot)/6;
            float turn=Math.Abs(along.X)>Math.Abs(along.Y)?0:90;
            for(int k=0;k<6;k++){
                var from=(k<3?foot:next)+mid;
                var to=foot+along*(k+.5f)+mid;
                var strip=R(s.Add($"Curtain {i}/{k}",Shape.Rect,from,along.Length()*1.08f,tall-.3f,k%2==0?velvet:velvet*.8f,Surface.Plain,new(0,0,turn)));
                strip.Alpha=.9f;strip.FadeIn=.15f;
                float lag=.03f*(k<3?k:5-k);
                strip.Path.AddRange([from,from,to,to,from]);
                strip.PathAt.AddRange([0,shut-.34f+lag,shut-.06f+lag,shut+.36f,shut+.6f]);
            }
        }
        Brief(s.Floor("Hush",new(0,0,.12f),2*r+1.6f,main,Surface.Wave,.85f),shut,.55f,.2f);
        Brief(s.Light("Lullaby",new(0,0,tall*.5f),2*r,light,Surface.Smoke,.45f),shut-.05f,.7f,.6f);
        for(int i=0;i<3;i++){
            var mote=s.Light($"Drowse {i}",new((i-1)*r*.5f,0,1.2f),.9f,gold,Surface.Spark,.8f);
            Brief(mote,shut+.06f*i,.6f,.5f);mote.Travel=SZ*1.2f;mote.Lavish=i!=1;
        }
        s.Lasts(shut+1);
        Quake(c,born+.03f,.04f,.25f);
        return born+.1f;
    }

    // ── Dreadlord · Mind Thief · puppet crossbar ─────────────────────────────
    // A puppeteer's crossbar comes down over the target and its strings hook on.
    // It lifts, a wisp runs up the strings, and the bar tilts and flies home.
    float F15MindThief(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ebony=Rgb(.2f,.12f,.07f),silver=Rgb(.7f,.76f,.86f),wisp=Rgb(.62f,.32f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),grab=hit-born;
        c.Beats(Math.Min(born+.36f,hit-.2f),hit-.12f,hit+.1f,hit+.95f);
        var s=c.Stage(born,Vector3.Zero);
        var home=W(c.Source)+SZ*Math.Min(2.6f,bodies.GetValueOrDefault(c.Who.Id,2f)+.7f);
        var heart=W(c.Source)+SZ*1.2f;
        foreach(int m in c.Marks){
            float tall=Math.Clamp(bodies.GetValueOrDefault(m,2f),1.2f,3);
            var foot=W(Places[m]);
            var chest=foot+SZ*(tall*.55f);
            var over=foot+SZ*(tall+1.1f);
            var bar=s.Hub($"Crossbar {m}",over);
            bar.Path.AddRange([over+SZ*2.4f,over,over,over+SZ*.7f,home,home]);
            bar.PathAt.AddRange([0,.3f,grab,grab+.2f,grab+.58f,grab+.8f]);
            bar.Hinge=SX;bar.Turn.AddRange([(0,0),(.3f,0),(.38f,7),(.46f,-5),(grab,0),(grab+.24f,28),(grab+.58f,28)]);
            Piece B(Piece p)=>On(p,bar);
            B(s.Limb($"Beam {m}",over-SX*.75f,over+SX*.75f,.16f,ebony,Surface.Bark));
            B(s.Limb($"Cross {m}",over-SY*.55f+SZ*.06f,over+SY*.55f+SZ*.06f,.14f,ebony,Surface.Bark));
            B(s.Ovoid($"Boss {m}",over+SZ*.05f,SZ,.3f,.26f,silver,Surface.Bronze));
            var ring=B(s.Add($"Hand ring {m}",Shape.Torus,over+SZ*.34f,.4f,.4f,silver,Surface.Bronze,new(90,0,0)));
            ring.Thickness=.18f;
            Vector3[] ends=[SX*.72f,-SX*.72f,SY*.52f,-SY*.52f];
            for(int i=0;i<4;i++){
                B(s.Ovoid($"Ferrule {m}/{i}",over+ends[i],SZ,.2f,.2f,silver,Surface.Bronze)).Lavish=i>1;
                var hook=chest+ends[i]*.35f+SZ*(i<2?.25f:-.05f);
                var line=B(s.Limb($"String {m}/{i}",over+ends[i],hook,.035f,silver,Surface.Plain));
                line.Segments=6;line.StartAt=.3f+.03f*i;line.Sizes.AddRange([(0,.06f),(.14f,1)]);
                line.EndAtDuration=true;line.Duration=grab+.26f-line.StartAt;line.FadeOut=.08f;
            }
            var soul=s.Light($"Wisp {m}",chest,1.1f,wisp,Surface.Spark,1);
            soul.StartAt=grab-.04f;soul.Path.AddRange([chest,chest,over,over+SZ*.7f,home,heart]);
            soul.PathAt.AddRange([0,.04f,.2f,.26f,.62f,.78f]);soul.Duration=.82f;soul.EndAtDuration=true;soul.FadeOut=.08f;
            var tail=s.Light($"Wisp trail {m}",chest,.8f,wisp.Lerp(Colors.White,.5f),Surface.Starburst,.8f);
            tail.StartAt=grab;tail.Path.AddRange(soul.Path);tail.PathAt.AddRange(soul.PathAt);
            tail.Duration=.82f;tail.EndAtDuration=true;tail.Lavish=true;
            Brief(s.Light($"Tug {m}",chest,2.1f,light,Surface.Starburst,.9f),grab-.02f,.26f,.3f);
            Brief(s.Floor($"Hollow {m}",foot+SZ*.1f,2.8f,main,Surface.Wave,.85f),grab,.45f,.2f);
            var stain=s.Floor($"Shadow {m}",foot+SZ*.05f,2.2f,Rgb(.03f,.01f,.06f),Surface.Veil,.6f);
            stain.Blend=Blend.Alpha;stain.EndAtDuration=true;stain.Duration=grab+.4f;stain.FadeIn=.2f;
        }
        Brief(s.Light("Taken",heart,2,wisp,Surface.Starburst,.9f),grab+.74f,.3f,.3f);
        s.Lasts(grab+1);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.3f,3);
        return born+.05f;
    }

    // ── Dreadlord · Carrion Breath · organ pipes (Wind only) ─────────────────
    // A crooked rank of brass pipes rises behind the dreadlord over a pumping
    // bellows. Each pipe breathes a plume that rolls onto the enemy line.
    float F15CarrionBreath(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color brass=Rgb(.78f,.68f,.32f),jade=Rgb(.2f,.58f,.44f),vapour=Rgb(.5f,.85f,.3f),chest=Rgb(.3f,.36f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1),land=hit-born,blow=land-.6f;
        float formed=Math.Min(born+.36f,hit-.3f);
        c.Beats(formed,Math.Max(formed+.02f,hit-.6f),hit+.15f,hit+1);
        var dir=K9Dir(c);
        var seat=F15Upstage(c,c.Source-dir*.4f,2.3f);
        const float size=1.15f;
        var s=c.Stage(born,seat,Heading(dir),size);
        var world=c.Stage(born,Vector3.Zero);
        Ground(s,Vector3.Zero,3.4f,main,light,false,land+1);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.4f,.03f,.3f,land+.6f,.32f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Add("Wind chest",Shape.BevelBlock,new(0,0,.22f),3.3f,.52f,chest,Surface.Carving,new(0,0,90)));
        var pump=R(s.Hub("Pump",new(-.4f,-1.5f,.5f)));
        pump.Hinge=SY;pump.Turn.AddRange([(0,0),(.3f,0),(.42f,-24),(.56f,0),(.7f,-24),(.84f,0),(.98f,-24),(1.12f,0)]);
        On(s.Add("Bellows",Shape.BevelBlock,new(-.9f,-1.5f,.5f),1,.3f,jade,Surface.Runestone),pump);
        On(s.Limb("Bellows arm",new(-1.4f,-1.5f,.5f),new(-1.6f,-1.5f,1.1f),.1f,brass,Surface.Bronze),pump);
        int n=c.Marks.Length;
        for(int i=0;i<7;i++){
            float y=(i-3)*.42f,h=1.5f+.3f*(i*3%5);
            var foot=new Vector3(.05f*(i*2%3-1),y,.4f);
            var top=foot+new Vector3(.1f*(i%2*2-1),.05f*(i*5%3-1),h);
            var pipe=R(s.Limb($"Pipe {i}",foot,top,.3f,brass,Surface.Bronze));
            pipe.Segments=10;pipe.StartAt=.03f*i;
            R(s.Add($"Mouth {i}",Shape.BevelBlock,foot+new Vector3(.14f,0,.42f),.2f,.14f,jade,Surface.Runestone,new(0,0,90))).Lavish=i%2==1;
            var lip=R(s.Add($"Lip {i}",Shape.Torus,top,.34f,.34f,jade,Surface.Bronze,Aim(top-foot)));
            lip.Thickness=.24f;lip.Segments=12;
            float breath=blow+.05f*i;
            Brief(R(s.Light($"Note {i}",top+SZ*.1f,.9f,jade.Lerp(Colors.White,.3f),Surface.Spark,.9f)),breath,.3f,.4f);
            // The plume leaves the pipe mouth and rolls onto its stretch of the line.
            var from=F15Out(seat,dir,size,top);
            var foe=W(Places[c.Marks[i%n]])+new Vector3(.25f*(i*3%5-2),.25f*(i*2%3-1),.9f);
            var fog=world.Light($"Plume {i}",from,1.5f,vapour,Surface.Smoke,.6f);
            Arc(fog,from,foe,1.1f,8);
            Brief(fog,breath,.5f,.35f);fog.GrowTo=1.5f;fog.Lavish=i>=n&&i%2==1;
        }
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            var cloud=world.Light($"Miasma {m}",foot+SZ*.8f,2.6f,vapour,Surface.Smoke,.55f);
            Brief(cloud,land-.05f,.9f,.5f);cloud.Travel=SZ*.5f;
            var low=world.Light($"Rot {m}",foot+SZ*.3f,2.2f,Rgb(.2f,.4f,.12f),Surface.Smoke,.5f);
            low.Blend=Blend.Alpha;Brief(low,land,.8f,.6f);low.Lavish=true;
            Brief(world.Floor($"Blight ring {m}",foot+SZ*.1f,3,main,Surface.Wave,.85f),land,.5f,.2f);
            for(int i=0;i<3;i++){
                var spore=world.Light($"Spore {m}/{i}",foot+new Vector3(.4f*MathF.Cos(i*2.1f),.4f*MathF.Sin(i*2.1f),.5f),.4f,light,Surface.Spark,.9f);
                Brief(spore,land+.08f*i,.5f);spore.Travel=SZ*1.1f;spore.Lavish=i>0;
            }
        }
        s.Lasts(land+1);world.Lasts(land+1);
        Quake(c,born+.03f,.04f,.25f);
        return born+.1f;
    }

    // ── Dreadlord · Bat Swarm · roost beam ───────────────────────────────────
    // A crypt roof beam lowers on chains over the enemy with six bats asleep
    // along it. They drop one by one, lift a wisp back to the beam and hang up.
    float F15BatSwarm(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color oak=Rgb(.46f,.36f,.17f),bat=Rgb(.6f,.13f,.12f),wing=Rgb(.4f,.07f,.2f),iron=Rgb(.33f,.37f,.46f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),land=hit-born;
        c.Beats(Math.Min(born+.5f,hit-.6f),hit-.5f,hit+.2f,hit+1.2f);
        var along=c.Marks.SelectMany(a=>c.Marks.Select(b=>Places[b]-Places[a])).MaxBy(d=>d.LengthSquared());
        along.Y=0;
        along=along.LengthSquared()<.5f?F15Left(K9Dir(c)):along.Normalized();
        float span=Math.Clamp(c.Spread*1.7f,4.2f,7),high=c.Who.Enemy?3.1f:3.5f;
        var s=c.Stage(born,c.Centre,Heading(along));
        var shade=s.Floor("Beam shadow",new(0,0,.05f),span+1,Rgb(.03f,.02f,.04f),Surface.Veil,.55f);
        shade.Blend=Blend.Alpha;shade.FadeIn=.3f;
        var top=new Vector3(0,0,high);
        var lower=s.Hub("Lower",top);
        lower.Path.AddRange([top+SZ*3.2f,top,top,top+SZ*3.6f]);
        lower.PathAt.AddRange([0,.42f,land+.75f,land+1.1f]);
        Piece L(Piece p)=>On(p,lower);
        L(s.Add("Beam",Shape.BevelBlock,top,span,.42f,oak,Surface.Bark));
        for(int side=-1;side<=1;side+=2){
            var end=top+SX*(side*(span*.5f-.3f));
            L(s.Add($"Strap {side}",Shape.BevelBlock,end,.3f,.5f,iron,Surface.Runestone));
            L(s.Limb($"Chain {side}",end+SZ*.2f,end+SZ*3.4f,.1f,iron,Surface.Runestone)).Segments=6;
            for(int k=0;k<3;k++){
                var link=L(s.Add($"Link {side}/{k}",Shape.Torus,end+SZ*(.6f+.8f*k),.3f,.3f,iron,Surface.Runestone,new(90,0,k%2*90)));
                link.Thickness=.25f;link.Segments=10;link.Lavish=k>0;
            }
        }
        int n=c.Marks.Length;
        for(int i=0;i<6;i++){
            int m=c.Marks[i%n];
            var roost=top+new Vector3((i-2.5f)*span/6.6f,0,-.22f);
            var prey=F15In(c.Centre,along,Places[m])+SZ*Math.Clamp(bodies.GetValueOrDefault(m,2f)*.8f,1,2.2f)+SX*(i>=n?.3f:0);
            float drop=land-.5f+.09f*i;
            var hub=L(s.Hub($"Bat {i}",roost));
            hub.Path.AddRange([roost,roost,prey,prey,roost]);
            hub.PathAt.AddRange([0,drop,drop+.22f,drop+.32f,drop+.6f]);
            Piece B(Piece p)=>On(p,hub);
            B(s.Ovoid($"Body {i}",roost-SZ*.3f,SZ,.3f,.5f,bat,Surface.Plasma));
            B(s.Ovoid($"Head {i}",roost-SZ*.62f,SZ,.24f,.24f,bat,Surface.Plasma));
            B(s.Light($"Eyes {i}",roost-SZ*.64f,.3f,light,Surface.Spark,.9f)).Lavish=true;
            for(int side=-1;side<=1;side+=2){
                B(s.Limb($"Ear {i}/{side}",roost+new Vector3(side*.07f,0,-.7f),roost+new Vector3(side*.12f,0,-.9f),.09f,wing,Surface.Plasma,kind:Shape.Cone)).Lavish=true;
                // Folded wings hang beside the body and open along the beam for the flight.
                var joint=B(s.Hub($"Shoulder {i}/{side}",roost-SZ*.2f));
                joint.Hinge=SY;
                float fold=side*78,open=side*8,beat=side*30;
                joint.Turn.AddRange([(0,fold),(drop-.03f,fold),(drop+.06f,open),(drop+.13f,beat),(drop+.2f,open),
                    (drop+.3f,beat),(drop+.4f,open),(drop+.5f,beat),(drop+.6f,fold)]);
                On(K9Card(s,$"Wing {i}/{side}",roost+new Vector3(side*.08f,0,-.2f),.46f,.78f,wing,Surface.Leaf,new(0,side*90,0)),joint);
            }
            Brief(s.Light($"Nip {i}",prey,1.6f,light,Surface.Starburst,.9f),drop+.22f,.22f,.3f);
            var take=s.Light($"Wisp {i}",prey-SZ*.6f,.8f,light,Surface.Spark,1);
            take.StartAt=drop+.3f;take.Path.AddRange([prey-SZ*.6f,prey-SZ*.6f,roost-SZ*.8f]);take.PathAt.AddRange([0,.02f,.3f]);
            take.Duration=.42f;take.EndAtDuration=true;take.FadeOut=.1f;
            Brief(s.Light($"Hoard {i}",roost+SZ*.2f,1.1f,main,Surface.Corona,.8f),drop+.6f,.4f,.5f).Lavish=i%2==1;
        }
        foreach(int m in c.Marks){
            var foot=F15In(c.Centre,along,Places[m]) with{Z=0};
            Brief(s.Floor($"Snare ring {m}",foot+SZ*.1f,3,main,Surface.Wave,.85f),land,.5f,.2f);
            Brief(s.Floor($"Drag {m}",foot+SZ*.08f,2.6f,light,Surface.Web,.8f),land-.1f,.9f,.6f);
        }
        s.Lasts(land+1.15f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.8f,0,.7f,24);
        return born+.1f;
    }

    // ── Dreadlord · Black Mantle · horned helm (Light only) ──────────────────
    // A colossal marble helm hangs over the enemy, drops visor-first among them
    // and throws them back. Its cheek plates swing out, fly home and plant as
    // two shields in front of the party.
    float F15BlackMantle(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color marble=Rgb(.6f,.58f,.53f),shade=Rgb(.42f,.42f,.46f),gold=Rgb(.95f,.74f,.26f),sky=Rgb(.55f,.78f,.98f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),land=hit-born;
        c.Beats(Math.Min(born+.5f,hit-.3f),hit-.18f,hit+.12f,hit+1.4f);
        var dir=K9Dir(c);
        float size=Math.Clamp(c.Spread/2.6f,1.1f,1.4f),hang=c.Who.Enemy?1.3f:1.6f;
        var s=c.Stage(born,c.Centre,Heading(dir),size);
        var shadow=s.Floor("Shadow",new(0,0,.05f),3.4f,Rgb(.04f,.04f,.06f),Surface.Veil,.6f);
        shadow.Blend=Blend.Alpha;shadow.FadeIn=.3f;shadow.EndAtDuration=true;shadow.Duration=land+.7f;
        var helm=s.Hub("Helm",default);
        helm.Path.AddRange([SZ*hang,SZ*hang,Vector3.Zero,SZ*.12f,Vector3.Zero,Vector3.Zero,SZ*3.4f]);
        helm.PathAt.AddRange([0,land-.18f,land,land+.07f,land+.14f,land+.62f,land+.95f]);
        helm.GrowFrom=.3f;helm.Duration=.42f;
        Piece H(Piece p,float at=0){On(p,helm);p.StartAt=at;p.EndAtDuration=true;p.Duration=land+.92f-at;p.FadeIn=.1f;p.FadeOut=.1f;return p;}
        // The visor faces back along -X, toward the caster.
        H(s.Limb("Skirt",new(0,0,.3f),new(0,0,1.25f),2.1f,marble,Surface.Masonry)).Segments=20;
        H(s.Ovoid("Dome",new(0,0,1.25f),SZ,2.14f,1.9f,marble,Surface.Ivory),.03f);
        var brow=H(s.Add("Brow band",Shape.Torus,new(0,0,1.28f),2.2f,2.2f,gold,Surface.Bronze),.06f);
        brow.Thickness=.07f;brow.Segments=28;
        var hem=H(s.Add("Hem",Shape.Torus,new(0,0,.34f),2.16f,2.16f,gold,Surface.Bronze),.09f);
        hem.Thickness=.07f;hem.Segments=28;
        H(s.Add("Visor",Shape.BevelBlock,new(-1.02f,0,1.02f),1.5f,.34f,shade,Surface.Runestone,new(0,0,90)),.12f);
        H(s.Add("Chin guard",Shape.BevelBlock,new(-1.02f,0,.56f),1.3f,.36f,shade,Surface.Runestone,new(0,0,90)),.14f);
        H(s.Limb("Nasal",new(-1.1f,0,1.5f),new(-1.12f,0,.5f),.16f,gold,Surface.Bronze),.16f);
        H(s.Limb("Crest",new(-.7f,0,2.05f),new(.8f,0,2.1f),.16f,gold,Surface.Bronze),.1f);
        H(s.Streak("Eye slit",new(-1.16f,-.6f,.8f),new(-1.16f,.6f,.8f),.3f,sky,.9f,Surface.Edge),.2f);
        for(int i=0;i<5;i++){
            var feather=H(K9Card(s,$"Plume {i}",new(-.5f+.3f*i,0,2.1f),.5f,.9f+.1f*i,sky,Surface.Feather,new(0,18+9*i,0)),.2f+.03f*i);
            feather.Lavish=i%2==1;
        }
        for(int side=-1;side<=1;side+=2){
            Vector3[] horn=[new(0,side*.95f,1.6f),new(.05f,side*1.5f,1.8f),new(0,side*1.85f,2.2f),new(-.15f,side*1.95f,2.7f)];
            for(int j=1;j<horn.Length;j++)
                H(s.Limb($"Horn {side}/{j}",horn[j-1],horn[j],.5f-.11f*j,j==3?gold:marble,j==3?Surface.Bronze:Surface.Ivory,kind:j==3?Shape.Cone:Shape.Cylinder),.1f+.04f*j);
            H(s.Add($"Horn ring {side}",Shape.Torus,horn[0],.56f,.56f,gold,Surface.Bronze,Aim(horn[1]-horn[0])),.12f).Thickness=.2f;
            // Each cheek plate hangs from a hinge along the brow and lifts outward.
            var hinge=new Vector3(-.35f,side*1.02f,1.2f);
            var cheek=On(s.Hub($"Cheek hinge {side}",hinge),helm);
            cheek.Hinge=SX;cheek.Turn.AddRange([(0,0),(land+.16f,0),(land+.4f,side*74)]);
            Piece K(Piece p,float at){On(p,cheek);p.StartAt=at;p.EndAtDuration=true;p.Duration=land+.42f-at;p.FadeIn=.1f;p.FadeOut=0;return p;}
            K(F15Lens(s,$"Cheek {side}",hinge+new Vector3(-.05f,side*.04f,-.55f),SY*side,1.1f,.2f,marble,Surface.Ivory),.15f);
            K(s.Ovoid($"Cheek boss {side}",hinge+new Vector3(-.05f,side*.14f,-.55f),SY,.3f,.3f,gold,Surface.Bronze),.18f);
        }
        Brief(s.Light("Slam",new(0,0,1),7,Colors.White.Lerp(sky,.4f),Surface.Starburst,1),land-.02f,.36f,.3f);
        foreach(int m in c.Marks){
            var at=F15In(c.Centre,dir,Places[m])/size;
            at.Z=0;
            Brief(s.Light($"Thrown {m}",at+SZ,2.2f,light,Surface.Starburst,.9f),land,.26f,.3f);
            var dust=s.Light($"Dust {m}",at+SZ*.4f,2,Rgb(.56f,.54f,.5f),Surface.Smoke,.45f);
            Brief(dust,land+.03f,.8f,.5f);dust.Travel=(at.LengthSquared()>.01f?at.Normalized():SX)*.9f+SZ*.6f;dust.Lavish=true;
        }
        s.Lasts(land+1);
        var ground=c.Stage(hit,c.Centre,Heading(dir),c.Spread/3.2f);
        Fissures(ground,main,light);
        ground.Lasts(1.2f);

        // The two plates leave the helm as round shields and stand before the party.
        var fly=c.Stage(born,Vector3.Zero);
        var left=F15Left(dir);
        var face=new Vector3(dir.X,-dir.Z,0);
        float go=land+.42f;
        for(int side=-1;side<=1;side+=2){
            var from=F15Out(c.Centre,dir,size,new(-.4f,side*1.9f,1.3f));
            var plant=K9Open(c.Source+dir*1.9f+left*(side*1.25f),.7f,dir);
            var to=W(plant)+SZ*.78f;
            var plate=fly.Hub($"Plate {side}",from);
            Arc(plate,from,to,2.4f,12);
            plate.StartAt=go;plate.Duration=.42f;
            Piece P(Piece p){On(p,plate);p.FadeIn=.05f;return p;}
            P(F15Lens(fly,$"Shield {side}",from,face,1.5f,.26f,marble,Surface.Ivory));
            var rim=P(fly.Add($"Shield rim {side}",Shape.Torus,from,1.52f,1.52f,gold,Surface.Bronze,Aim(face)));
            rim.Thickness=.07f;rim.Segments=24;
            P(fly.Ovoid($"Shield boss {side}",from+face*.14f,face,.42f,.3f,gold,Surface.Bronze));
            P(fly.Light($"Shield light {side}",from+face*.2f,1.9f,sky,Surface.Corona,.6f));
            Brief(fly.Floor($"Planted {side}",W(plant)+SZ*.1f,2.6f,sky,Surface.Wave,.85f),go+.42f,.5f,.2f);
            Brief(fly.Light($"Ward {side}",to,2.6f,Colors.White.Lerp(gold,.4f),Surface.Starburst,.9f),go+.4f,.3f,.3f);
            var puff=fly.Light($"Plant dust {side}",W(plant)+SZ*.3f,1.6f,Rgb(.56f,.54f,.5f),Surface.Smoke,.45f);
            Brief(puff,go+.42f,.6f,.5f);puff.Travel=SZ*.5f;puff.Lavish=true;
        }
        fly.Lasts(go+1.05f);
        Quake(c,hit+.84f,.05f,.2f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,40,true);
        return born+.3f;
    }

    // ── Dragon Guardian · Hoard Coin · hoard coin ────────────────────────────
    // One great coin is flipped off the claw, tumbles across the field and
    // strikes the target flat with a ring of light.
    float F16HoardCoin(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color blue=Rgb(.55f,.78f,1),crimson=Rgb(.85f,.1f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.42f),fly=hit-born;
        c.Beats(born+.06f,born+.1f,hit+.06f,hit+.5f);
        var s=c.Stage(born,Vector3.Zero);
        var hand=W(c.Source)+SZ*Math.Clamp(bodies.GetValueOrDefault(c.Who.Id,2f)*.6f,.9f,1.8f);
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*Math.Clamp(bodies.GetValueOrDefault(m,2f)*.55f,.8f,1.6f);
            var hub=s.Hub($"Coin {m}",hand);
            Arc(hub,hand,chest,1.1f,10);
            hub.Duration=fly;hub.SwingDegrees=1620;
            Piece C(Piece p){On(p,hub);p.EndAtDuration=true;p.Duration=fly+.03f;p.FadeOut=0;return p;}
            C(s.Add($"Disc {m}",Shape.Cylinder,hand,.74f,.09f,Gold,Surface.Mint)).Segments=18;
            var rim=C(s.Add($"Rim {m}",Shape.Torus,hand,.74f,.74f,blue,Surface.Bronze));
            rim.Thickness=.12f;rim.Segments=18;
            for(int side=-1;side<=1;side+=2)
                C(s.Ovoid($"Gem {m}/{side}",hand+SZ*(side*.05f),SZ,.26f,.1f,crimson,Surface.Plasma));
            C(s.Light($"Glint {m}",hand,1.1f,light,Surface.Starburst,.7f));
            var trail=s.Light($"Trail {m}",hand,.7f,Gold,Surface.Spark,.8f);
            trail.Path.AddRange(hub.Path);trail.StartAt=.03f;trail.Duration=fly;trail.EndAtDuration=true;trail.FadeOut=.05f;trail.Lavish=true;
            var toll=s.Add($"Ring {m}",Shape.Torus,chest,.9f,.9f,blue,Surface.Plain,Aim(chest-hand),.8f);
            toll.Thickness=.08f;toll.Segments=24;Brief(toll,fly,.36f,.5f);toll.GrowTo=2.6f;
            Brief(s.Light($"Strike {m}",chest,2.2f,light,Surface.Starburst,.95f),fly-.02f,.24f,.3f);
            Brief(s.Floor($"Toll {m}",W(Places[m])+SZ*.1f,2.6f,main,Surface.Wave,.85f),fly,.4f,.2f).Lavish=true;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.4f;
                var chip=s.Add($"Chip {m}/{i}",Shape.Cylinder,default,.22f,.04f,i%2==0?Gold:crimson,Surface.Mint,new(0,0,i*50));
                Arc(chip,chest,chest+new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),-.7f),.6f,6);
                Brief(chip,fly+.01f*i,.36f);chip.SwingDegrees=600;chip.Segments=10;chip.Lavish=i>1;
            }
        }
        s.Lasts(fly+.5f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.3f,3);
        return born;
    }

    // ── Dragon Guardian · Crystal Breath · sapphire spill ────────────────────
    // A heap of cut sapphires spills out of the air before the dragon. One gem
    // skitters to each foe and bursts into ice spikes that craze and fall.
    float F16CrystalBreath(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color sapphire=Rgb(.14f,.34f,.95f),frost=Rgb(.52f,.46f,.74f),gold=Rgb(.95f,.76f,.28f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),land=hit-born;
        c.Beats(Math.Min(born+.36f,hit-.45f),hit-.4f,hit+.1f,hit+.95f);
        var dir=K9Dir(c);
        var heap=W(K9Open(c.Source+dir*1.9f,.8f,dir));
        var s=c.Stage(born,Vector3.Zero);
        var pool=s.Floor("Hoard glow",heap+SZ*.06f,2.4f,main*.6f,Surface.Stud,.45f);
        pool.FadeIn=.2f;pool.EndAtDuration=true;pool.Duration=land+.3f;
        int n=c.Marks.Length,gems=n+4;
        for(int i=0;i<gems;i++){
            float a=i*2.399963f,rad=.18f+.12f*(i%3);
            var rest=heap+new Vector3(rad*MathF.Cos(a),rad*MathF.Sin(a),.16f+.1f*(i%2));
            var gem=s.Add($"Sapphire {i}",Shape.FacetedBlade,rest,.3f,.44f,i%4==3?gold:sapphire,Surface.Runestone,new(i*37,20+i*23,i*61));
            gem.StartAt=.03f*i;gem.FadeIn=.06f;gem.EndAtDuration=true;
            gem.Path.AddRange([rest+new Vector3(-.3f,0,2.3f),rest]);gem.PathAt.AddRange([0,.2f]);
            if(i>=n){gem.Duration=land+.35f-gem.StartAt;gem.Lavish=i%2==0;continue;}
            // It waits in the heap, then skips across the floor to its foe.
            var foe=W(Places[c.Marks[i]])+SZ*.2f;
            float run=land-.4f-gem.StartAt;
            gem.Path.Add(rest);gem.PathAt.Add(run);
            for(int k=1;k<=10;k++){
                float t=k/10f;
                gem.Path.Add(rest.Lerp(foe,t)+SZ*(.34f*MathF.Abs(MathF.Sin(t*MathF.PI*3))));
                gem.PathAt.Add(run+.4f*t);
            }
            gem.Duration=run+.42f;gem.FadeOut=0;gem.SwingDegrees=900;
            var spark=s.Light($"Gem light {i}",rest,.7f,light,Surface.Spark,.9f);
            spark.Path.AddRange(gem.Path);spark.PathAt.AddRange(gem.PathAt);
            spark.StartAt=gem.StartAt;spark.Duration=gem.Duration;spark.EndAtDuration=true;spark.Lavish=true;
        }
        Brief(s.Light("Spill",heap+SZ*.5f,2.6f,light,Surface.Starburst,.8f),.05f,.3f,.4f);
        s.Lasts(land+.4f);
        foreach(int m in c.Marks){
            var ice=c.Stage(hit,Places[m],Heading(dir));
            ice.Floor("Rime",new(0,0,.07f),2.8f,light,Surface.Fracture,.9f).FadeIn=.06f;
            Brief(ice.Floor("Burst ring",new(0,0,.1f),3.3f,main,Surface.Wave,.85f),0,.45f,.2f);
            Brief(ice.Light("Burst",new(0,0,.8f),2.4f,light,Surface.Starburst,.95f),-.02f,.26f,.3f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.3f,lean=.22f+.08f*(i%2),tall=.95f+.28f*(i%3);
                var foot=new Vector3(.42f*MathF.Cos(a),.42f*MathF.Sin(a),0);
                var tip=foot+new Vector3(lean*MathF.Cos(a),lean*MathF.Sin(a),tall);
                var spike=ice.Limb($"Spike {i}",foot,tip,.34f,i%3==0?sapphire:frost,Surface.Runestone,kind:Shape.Cone);
                spike.Segments=6;spike.StartAt=.015f*i;spike.Sizes.AddRange([(0,.1f),(.12f,1)]);
                spike.EndAtDuration=true;spike.Duration=.62f-.03f*i;spike.FadeOut=.06f;spike.Lavish=i%2==1;
                if(i%2==1)continue;
                var sheen=ice.Limb($"Sheen {i}",foot,tip,.4f,light,Surface.Plasma,.4f,Shape.Cone);
                sheen.Segments=6;sheen.StartAt=spike.StartAt;sheen.Sizes.AddRange([(0,.1f),(.12f,1)]);
                sheen.EndAtDuration=true;sheen.Duration=spike.Duration;
            }
            Brief(ice.Light("Craze",new(0,0,.7f),2.2f,Colors.White.Lerp(light,.4f),Surface.Starburst,.9f),.52f,.24f,.4f);
            var glitter=ice.Light("Glitter",new(0,0,.8f),1.6f,light,Surface.Spark,.5f);
            glitter.Sparks=(frost.Lerp(Colors.White,.5f),30,1.6f,1.3f);Brief(glitter,.5f,.5f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4;
                var shard=ice.Add($"Shard {i}",Shape.FacetedBlade,default,.16f,.36f,frost,Surface.Runestone,new(i*40,30,i*70));
                Arc(shard,new(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.9f),new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.05f),.3f,6);
                Brief(shard,.52f+.02f*i,.36f);shard.SwingDegrees=300;shard.Lavish=i>1;
            }
            ice.Lasts(1);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.3f,0,.7f,26);
        return born+.05f;
    }

    // ── Dragon Guardian · Scale Volley · shed scales ─────────────────────────
    // A curved plate of overlapping scales stands behind the guardian. Its top
    // row lifts off and flies edge-on into the foes, then the second row follows.
    float F16ScaleVolley(Casting c,bool wingLaunch=false)
    {
        Color main=c.Main,light=c.Light;
        Color bronze=Rgb(.64f,.43f,.17f),teal=Rgb(.1f,.55f,.52f),ember=Rgb(.9f,.2f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1),land=hit-born;
        c.Beats(Math.Min(born+.45f,hit-.36f),hit-.3f,hit+.3f,hit+.95f);
        var dir=K9Dir(c);
        var seat=wingLaunch?c.Source+dir*2.94f:F15Upstage(c,c.Source-dir*.3f,2.2f);
        var s=c.Stage(born,seat,Heading(dir));
        var fly=c.Stage(born,Vector3.Zero);
        if(!wingLaunch){
            s.Floor("Hoard light",new(0,0,.06f),3.4f,main*.6f,Surface.Stud,.4f).FadeIn=.2f;
            s.Limb("Spine",new(-.2f,-1.3f,.2f),new(-.2f,1.3f,.2f),.3f,teal,Surface.Runestone).FadeIn=.1f;
            for(int side=-1;side<=1;side+=2)
                s.Limb($"Rib {side}",new(-.2f,side*1.25f,.2f),new(-.45f,side*1.4f,2.2f),.2f,teal,Surface.Runestone,kind:Shape.Cone).FadeIn=.1f;
        }
        int n=c.Marks.Length;
        var edge=new Vector3(dir.Z,dir.X,0);
        for(int row=wingLaunch?1:0;row<3;row++)
        for(int j=0;j<5;j++){
            var at=new Vector3(-.1f*(j-2)*(j-2),(j-2)*.52f+(row%2)*.26f-.13f,.55f+.5f*row);
            if(wingLaunch){
                at+=SY*((j-2)*.32f)+SZ*(.56f+.33f*row);
                var origin=new Vector3(-2.84f,j<2?-1.1f:1.1f,1.32f);
                HcWake(s,"Wing spark",HcBend(origin,at,SZ*.46f),.016f*j,.24f,10,.67f,light,main);
            }
            var face=new Vector3(1,.18f*(j-2),.15f).Normalized();
            var tint=row==1?teal:bronze;
            float leave=row==2?land-.3f:row==1?land-.08f:-1;
            var scale=F15Lens(s,$"Scale {row}/{j}",at,face,.62f,.16f,tint);
            scale.StartAt=.05f+.025f*(row*5+j);scale.FadeIn=.08f;scale.Sizes.AddRange([(0,.3f),(.12f,1)]);
            if(wingLaunch)scale.StartAt=.23f+.016f*j+.046f*(row-1);
            Piece? keel=null;
            if(j%2==0){
                keel=s.Limb($"Keel {row}/{j}",at+face*.06f+SZ*.2f,at+face*.1f-SZ*.26f,.1f,ember,Surface.Plasma,kind:Shape.Cone);
                keel.StartAt=scale.StartAt;keel.FadeIn=.08f;
            }
            if(leave<0)continue;
            scale.EndAtDuration=true;scale.Duration=leave-scale.StartAt;scale.FadeOut=0;
            if(keel!=null){keel.EndAtDuration=true;keel.Duration=leave-keel.StartAt;keel.FadeOut=0;}
            // The same scale goes on from where it stood, turned edge-on, into a foe.
            int m=c.Marks[j%n];
            var from=F15Out(seat,dir,1,at);
            var foe=W(Places[m])+new Vector3(.2f*(j/n),0,Math.Clamp(bodies.GetValueOrDefault(m,2f)*.55f,.8f,1.6f)+.15f*(j/n));
            var dart=F15Lens(fly,$"Flier {row}/{j}",from,edge,.62f,.16f,tint);
            Arc(dart,from,foe,.9f,10);
            if(wingLaunch)HcWake(fly,"Shear",HcLob(from,foe,.9f),leave,.3f,9,.65f,light,tint);
            Brief(dart,leave,.3f);dart.FadeOut=0;dart.SwingDegrees=360;dart.Lavish=j>=n&&j%2==1;
            var streak=fly.Light($"Flier light {row}/{j}",from,.8f,ember,Surface.Spark,.8f);
            streak.Path.AddRange(dart.Path);Brief(streak,leave,.3f);streak.Lavish=true;
        }
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            var chest=foot+SZ*Math.Clamp(bodies.GetValueOrDefault(m,2f)*.55f,.8f,1.6f);
            for(int blow=0;blow<2;blow++){
                float at=land+.22f*blow;
                Brief(fly.Light($"Cut {m}/{blow}",chest,2-.3f*blow,blow==0?light:ember,Surface.Starburst,.95f),at-.02f,.22f,.3f);
                Brief(fly.Floor($"Ring {m}/{blow}",foot+SZ*(.1f+.03f*blow),2.8f+.4f*blow,main,Surface.Wave,.85f),at,.4f,.2f).Lavish=blow==1;
                for(int i=0;i<2;i++){
                    float a=i*MathF.PI+blow*1.3f+m;
                    var chip=fly.Add($"Chip {m}/{blow}/{i}",Shape.FacetedBlade,default,.2f,.3f,blow==0?bronze:teal,Surface.Bronze,new(i*60,30,blow*80));
                    Arc(chip,chest,chest+new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),-.6f),.5f,6);
                    Brief(chip,at,.36f);chip.SwingDegrees=500;chip.Lavish=i==1;
                }
            }
        }
        s.Lasts(land+.9f);fly.Lasts(land+.9f);
        Quake(c,hit+.22f,.05f,.15f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        return born+.2f;
    }

    // ── Dragon Guardian · Drake Call · dragon gong (Light only) ──────────────
    // A gold gong hangs between two horn pillars beside the guardian. A clawed
    // mallet swings on its pivot and strikes it, and the ring that rolls out
    // burns in under each foe.
    float F16DrakeCall(Casting c,bool lane=false)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color gold=Rgb(.95f,.74f,.26f),deep=Rgb(.7f,.5f,.16f),marble=Rgb(.6f,.58f,.53f),sky=Rgb(.6f,.82f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-1),land=hit-born,strike=land-.3f;
        float formed=Math.Min(born+.4f,hit-.6f);
        c.Beats(formed,Math.Max(formed+.02f,hit-.55f),hit+.1f,hit+1);
        var dir=K9Dir(c);
        var seat=lane?c.Source.Lerp(c.Centre,.45f):F15Upstage(c,c.Source-dir*.2f,2.3f);
        var s=c.Stage(born,seat,Heading(dir),1.1f);
        Ground(s,Vector3.Zero,3.6f,main,light,false,land+1);
        if(lane)HcWake(s,"Bronze breath",HcBend(F15In(seat,dir,c.Source)/1.1f+SZ*1.24f,SZ*.14f,SZ*.39f),0,.19f,12,.97f,sky,gold);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.4f,lane?.14f:.03f,.3f,land+.62f,.32f);
        Piece R(Piece p)=>On(p,rise);
        for(int side=-1;side<=1;side+=2){
            Vector3[] horn=[new(0,side*1.3f,-.2f),new(0,side*1.32f,1.1f),new(0,side*1.22f,2.1f),new(0,side*1,2.85f)];
            for(int j=1;j<horn.Length;j++)
                R(s.Limb($"Pillar {side}/{j}",horn[j-1],horn[j],.46f-.1f*j,marble,Surface.Ivory,kind:j==3?Shape.Cone:Shape.Cylinder)).Segments=10;
            var band=R(s.Add($"Pillar band {side}",Shape.Torus,horn[1],.44f,.44f,gold,Surface.Bronze));
            band.Thickness=.22f;band.Lavish=true;
        }
        R(s.Limb("Yoke",new(0,-1.25f,2.5f),new(0,1.25f,2.5f),.16f,marble,Surface.Ivory));
        // The gong swings on its cords when it is struck.
        var hang=R(s.Hub("Gong",new(0,0,2.5f)));
        hang.Hinge=SY;hang.Turn.AddRange([(0,0),(strike,0),(strike+.07f,-9),(strike+.2f,6),(strike+.34f,-4),(strike+.5f,0)]);
        Piece G(Piece p)=>On(p,hang);
        G(F15Lens(s,"Gong plate",new(0,0,1.42f),SX,1.9f,.16f,gold));
        G(s.Ovoid("Gong boss",new(.06f,0,1.42f),SX,.56f,.3f,deep,Surface.Bronze));
        var rim=G(s.Add("Gong rim",Shape.Torus,new(0,0,1.42f),1.9f,1.9f,deep,Surface.Bronze,Aim(SX)));
        rim.Thickness=.07f;rim.Segments=28;
        for(int side=-1;side<=1;side+=2)
            G(s.Limb($"Cord {side}",new(0,side*.6f,2.5f),new(0,side*.5f,2.24f),.05f,sky,Surface.Plain)).Segments=6;
        var pivot=new Vector3(-.95f,0,2.62f);
        R(s.Limb("Arm",new(0,0,2.5f),pivot,.12f,marble,Surface.Ivory));
        var mallet=R(s.Hub("Mallet",pivot));
        mallet.Hinge=SY;mallet.Turn.AddRange([(0,18),(strike-.26f,58),(strike,-47),(strike+.1f,-28),(strike+.45f,0)]);
        Piece M(Piece p)=>On(p,mallet);
        M(s.Limb("Shaft",pivot,pivot-SZ*1.2f,.1f,marble,Surface.Ivory)).Segments=8;
        M(s.Ovoid("Mallet head",pivot-SZ*1.22f,SX,.36f,.5f,sky,Surface.Plasma));
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3;
            M(s.Limb($"Claw {i}",pivot+new Vector3(.16f*MathF.Cos(a),.16f*MathF.Sin(a),.16f),pivot+new Vector3(.05f*MathF.Cos(a),.05f*MathF.Sin(a),-.2f),.1f,gold,Surface.Bronze,kind:Shape.Cone)).Lavish=i>0;
        }
        Brief(R(s.Light("Toll",new(.1f,0,1.6f),3,Colors.White.Lerp(gold,.4f),Surface.Starburst,.95f)),strike-.02f,.3f,.3f);
        for(int i=0;i<2;i++){
            var wave=s.Add($"Call {i}",Shape.Torus,new(.2f,0,1.42f),1.6f,1.6f,sky,Surface.Plain,Aim(SX),.7f);
            wave.Thickness=.05f;wave.Segments=28;
            Brief(wave,strike+.08f*i,.34f,.6f);wave.GrowTo=2.4f;wave.Travel=SX*(3.2f+.5f*i);wave.Lavish=i==1;
        }
        s.Lasts(land+1);
        foreach(int m in c.Marks){
            var mark=c.Stage(hit,Places[m]);
            var ring=mark.Floor("Challenge",new(0,0,.09f),3,sky,Surface.Sundial,.95f);
            ring.FadeIn=.08f;ring.SpinDegreesPerSecond=50;ring.GrowFrom=.4f;ring.Duration=.25f;
            Brief(mark.Floor("Burn",new(0,0,.07f),2.6f,gold,Surface.Corona,.8f),0,.7f,.5f);
            Brief(mark.Light("Called",new(0,0,1),2.2f,light,Surface.Starburst,.9f),-.02f,.26f,.3f);
            Brief(mark.Streak("Glare",new(0,0,.1f),new(0,0,2.4f),.7f,sky,.7f),0,.4f,.5f).Lavish=true;
            mark.Lasts(.9f);
        }
        Quake(c,born+.03f,.04f,.25f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        return born+.15f;
    }

    // ── Dragon Guardian · Comet Lance · horn lance ───────────────────────────
    // A spiralled lance of dragon horn forms high over the guardian, tilts down
    // and is thrown. It runs through a globe of ice hanging over the enemy,
    // shatters it onto them and buries itself to half its length.
    float F16CometLance(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color horn=Rgb(.6f,.56f,.46f),deep=Rgb(.1f,.2f,.62f),comet=Rgb(1,.55f,.15f),ice=Rgb(.42f,.56f,.78f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),land=hit-born,toss=land-.42f,pierce=land-.2f;
        c.Beats(Math.Min(born+.5f,hit-.5f),hit-.42f,hit+.12f,hit+1.3f);
        var flat=K9Dir(c);
        var s=c.Stage(born,Vector3.Zero);
        var grip=W(c.Source+new Vector3(0,3.5f,c.Who.Enemy?-.4f:-1)-flat*.3f);
        var globe=W(c.Centre+Vector3.Up*(c.Who.Enemy?2.7f:3)-flat*.5f);
        var d=(globe-grip).Normalized();
        var level=new Vector3(d.X,d.Y,0).Normalized();
        var bury=new Vector3(globe.X,globe.Y,0)+level*1.7f;
        var dive=(bury-globe).Normalized();
        float bend=Mathf.RadToDeg(MathF.Acos(Math.Clamp(d.Dot(dive),-1,1)));
        // Turning about this axis by a positive angle lifts the point.
        var hinge=d.Cross(SZ).Normalized();
        var lance=s.Hub("Lance",grip);
        lance.Path.AddRange([grip,grip,globe,bury,bury,bury+dive*2.3f]);
        lance.PathAt.AddRange([0,toss,pierce,land,land+.8f,land+1.1f]);
        lance.Hinge=hinge;lance.Turn.AddRange([(0,34),(toss-.3f,34),(toss-.04f,0),(pierce,0),(land,-bend)]);
        Piece L(Piece p,float at=0){On(p,lance);p.StartAt=at;p.FadeIn=.1f;return p;}
        const float half=2.1f;
        for(int j=0;j<4;j++){
            var a=grip+d*(-half+j*.95f);
            L(s.Limb($"Horn {j}",a,a+d*.98f,.5f-.1f*j,horn,Surface.Ivory),.04f*j).Segments=10;
            var twist=L(s.Add($"Spiral {j}",Shape.Torus,a+d*.5f,.56f-.1f*j,.56f-.1f*j,deep,Surface.Runestone,Aim(d+hinge*.5f)),.04f*j+.1f);
            twist.Thickness=.2f;twist.Segments=12;
            var turn=L(s.Add($"Spiral {j}b",Shape.Torus,a+d*.95f,.5f-.1f*j,.5f-.1f*j,deep,Surface.Runestone,Aim(d-hinge*.5f)),.04f*j+.12f);
            turn.Thickness=.2f;turn.Segments=12;turn.Lavish=true;
        }
        L(s.Limb("Point",grip+d*1.7f,grip+d*2.6f,.2f,horn,Surface.Ivory,kind:Shape.Cone),.16f);
        L(s.Ovoid("Pommel",grip-d*(half+.1f),d,.56f,.5f,deep,Surface.Plasma),.02f);
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3;
            var o=(hinge*MathF.Cos(a)+hinge.Cross(d)*MathF.Sin(a))*.3f;
            L(s.Limb($"Fin {i}",grip-d*(half-.5f)+o,grip-d*(half+.5f)+o*2.2f,.2f,comet,Surface.Plasma,kind:Shape.Cone),.06f).Lavish=i>0;
        }
        L(s.Light("Comet head",grip+d*2.5f,1.6f,comet,Surface.Corona,.85f),.25f);
        L(s.Light("Horn light",grip,3.4f,light,Surface.Smoke,.4f),.1f);
        var tail=L(s.Streak("Comet tail",grip-d*5.2f,grip-d*1.6f,1.5f,comet,.85f),toss);
        tail.FadeIn=.08f;tail.EndAtDuration=true;tail.Duration=land-toss+.1f;

        // The globe hangs over the enemy until the lance goes through it.
        var orb=s.Hub("Globe",globe);
        orb.StartAt=.15f;orb.GrowFrom=.1f;orb.Duration=.35f;
        Piece O(Piece p){On(p,orb);p.EndAtDuration=true;p.Duration=pierce+.03f-p.StartAt;p.FadeOut=0;return p;}
        var shell=O(s.Add("Ice shell",Shape.Sphere,globe,2.3f,2.3f,ice,Surface.Plasma,default,.4f));
        shell.Segments=24;shell.UvScroll=new(.05f,.02f);
        for(int i=0;i<6;i++){
            float lon=i*1.05f,lat=i*.9f-.6f;
            var out3=new Vector3(MathF.Cos(lon)*MathF.Cos(lat),MathF.Sin(lon)*MathF.Cos(lat),MathF.Sin(lat));
            O(s.Limb($"Facet {i}",globe-out3*.2f,globe+out3*.95f,.5f,i%2==0?ice:deep,Surface.Runestone,kind:Shape.Cone)).Segments=6;
        }
        O(s.Light("Frost light",globe,3,light,Surface.Corona,.6f));
        Brief(s.Light("Shatter",globe,5,Colors.White.Lerp(light,.4f),Surface.Starburst,1),pierce-.02f,.3f,.3f);
        int turnOf=0;
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            for(int i=0;i<3;i++){
                var end=foot+new Vector3(.35f*MathF.Cos(i*2.1f+turnOf),.35f*MathF.Sin(i*2.1f+turnOf),.3f);
                var hail=s.Add($"Hail {m}/{i}",Shape.FacetedBlade,default,.3f,.7f,i==1?deep:ice,Surface.Runestone,new(i*50,30,turnOf*70));
                Arc(hail,globe,end,.5f,8);
                Brief(hail,pierce+.02f*i,land-pierce+.02f);hail.FadeOut=.05f;hail.SwingDegrees=420;hail.Lavish=i==2;
            }
            Brief(s.Light($"Struck {m}",foot+SZ,2.4f,light,Surface.Starburst,.95f),land-.02f,.26f,.3f);
            Brief(s.Floor($"Frost ring {m}",foot+SZ*.14f,3.2f,main,Surface.Wave,.85f),land,.45f,.15f).Lavish=true;
            var splinter=s.Limb($"Splinter {m}",foot-SZ*.2f,foot+new Vector3(.15f,.1f,1.2f),.4f,ice,Surface.Runestone,kind:Shape.Cone);
            splinter.Segments=6;splinter.StartAt=land;splinter.Sizes.AddRange([(0,.1f),(.1f,1)]);
            splinter.EndAtDuration=true;splinter.Duration=.7f;splinter.FadeOut=.1f;
            turnOf++;
        }
        s.Lasts(land+1.25f);
        var crater=c.Stage(hit,new Vector3(bury.X,0,-bury.Y),Heading(flat),c.Spread/3.2f);
        Fissures(crater,main,light);
        crater.Lasts(1.2f);
        Quake(c,born+pierce,.06f,.2f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,44,true);
        return born+toss;
    }

    // ── Dragon Guardian · Frozen Crown · great crown (Light only) ────────────
    // A gold crown as wide as the enemy line drops round it, points up like a
    // palisade. Pale crystal grows up between the points and seals the line in.
    float F16FrozenCrown(Casting c)
    {
        c.Tone=null;
        Color main=c.Main;
        Color gold=Rgb(.95f,.74f,.26f),deep=Rgb(.72f,.5f,.15f),crystal=Rgb(.6f,.6f,.57f),sky=Rgb(.55f,.8f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),land=hit-born;
        c.Beats(Math.Min(born+.5f,hit-.3f),hit-.2f,hit+.4f,hit+1.4f);
        float r=Math.Clamp(c.Spread*.95f,2.2f,3.6f),hang=c.Who.Enemy?2:2.5f;
        int points=r>2.9f?12:10;
        var s=c.Stage(born,c.Centre);
        var shadow=s.Floor("Shadow",new(0,0,.05f),2*r+1,Rgb(.05f,.05f,.07f),Surface.Veil,.5f);
        shadow.Blend=Blend.Alpha;shadow.FadeIn=.3f;
        var crown=s.Hub("Crown",default);
        crown.Path.AddRange([SZ*hang,SZ*hang,Vector3.Zero,Vector3.Zero,SZ*3.6f]);
        crown.PathAt.AddRange([0,land-.2f,land,land+.95f,land+1.3f]);
        crown.GrowFrom=.5f;crown.Duration=.4f;
        Piece K(Piece p,float at){On(p,crown);p.StartAt=at;p.FadeIn=.1f;return p;}
        float arc=MathF.Tau/points,chord=2*r*MathF.Sin(arc*.5f);
        for(int i=0;i<points;i++){
            float a=i*arc,mid=a+arc*.5f;
            var at=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),0);
            var between=new Vector3(MathF.Cos(mid),MathF.Sin(mid),0)*(r*MathF.Cos(arc*.5f));
            K(s.Add($"Band {i}",Shape.BevelBlock,between+SZ*.32f,chord*1.06f,.46f,gold,Surface.Bronze,new(0,0,Mathf.RadToDeg(mid)+90)),.02f*i);
            K(s.Add($"Point {i}",Shape.FacetedBlade,at+SZ*1.05f,.56f,1.2f,i%2==0?gold:deep,Surface.Bronze,new(0,0,Mathf.RadToDeg(a)+90)),.02f*i+.06f);
            K(s.Ovoid($"Gem {i}",at*((r+.2f)/r)+SZ*.34f,SZ,.26f,.26f,sky,Surface.Plasma),.02f*i+.1f).Lavish=i%2==1;
            if(i%3==0)K(s.Light($"Gem light {i}",at*((r+.25f)/r)+SZ*.34f,.7f,sky,Surface.Spark,.9f),.02f*i+.12f).Lavish=true;
            // Crystal grows from the band up between two points once the crown has landed.
            float tall=1.9f+.3f*(i%3);
            var seal=s.Add($"Crystal {i}",Shape.FacetedBlade,between+SZ*.3f,chord*.8f,tall,crystal,Surface.Runestone,new(0,0,Mathf.RadToDeg(mid)+90));
            seal.Offset=new(0,0,tall*.5f);
            seal.StartAt=land+.05f+.025f*i;seal.Sizes.AddRange([(0,.06f),(.28f,1)]);
            seal.EndAtDuration=true;seal.Duration=.95f-.02f*i;seal.FadeOut=.08f;
            var sheen=s.Light($"Crystal light {i}",between+SZ*1.2f,1.5f,sky,Surface.Corona,.5f);
            sheen.StartAt=seal.StartAt+.15f;sheen.EndAtDuration=true;sheen.Duration=.75f;sheen.FadeIn=.15f;sheen.Lavish=i%2==0;
        }
        Brief(s.Floor("Shock",new(0,0,.14f),2*r+2.4f,main,Surface.Wave,.9f),land,.55f,.15f);
        Brief(s.Floor("Rime",new(0,0,.09f),2*r+.8f,sky,Surface.Fracture,.8f),land+.05f,1,.6f);
        var halo=s.Floor("Halo",new(0,0,.11f),2*r+.5f,gold,Surface.Corona,.7f);
        halo.StartAt=land;halo.FadeIn=.1f;halo.EndAtDuration=true;halo.Duration=1;halo.SpinDegreesPerSecond=30;
        Brief(s.Light("Landing",new(0,0,.8f),2*r+1,Colors.White.Lerp(gold,.4f),Surface.Starburst,.95f),land-.02f,.3f,.3f);
        Brief(s.Light("Sealed",new(0,0,1.4f),2*r+2,Colors.White.Lerp(sky,.5f),Surface.Starburst,.9f),land+.36f,.32f,.4f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.3f;
            var dust=s.Light($"Dust {i}",new((r+.3f)*MathF.Cos(a),(r+.3f)*MathF.Sin(a),.4f),2,Rgb(.56f,.55f,.52f),Surface.Smoke,.45f);
            Brief(dust,land+.03f*i,.8f,.5f);dust.Travel=SZ*.8f;dust.Lavish=i%2==1;
        }
        var glitter=s.Light("Glitter",new(0,0,1.2f),2*r,sky,Surface.Spark,.3f);
        glitter.Sparks=(Colors.White.Lerp(sky,.4f),40,2,1.4f);Brief(glitter,land+.95f,.5f);
        s.Lasts(land+1.35f);
        Quake(c,hit+.36f,.05f,.2f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,40,true);
        return born+.4f;
    }

    // ── Naga Siren · Spark Eel · spark eel ───────────────────────────────────
    // A small jointed eel whips out from the siren's hand, wraps once round the
    // target, discharges and is gone.
    float F17SparkEel(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color violet=Rgb(.56f,.3f,.95f),green=Rgb(.15f,.75f,.55f),white=Rgb(.6f,.6f,.62f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.45f),swim=hit-born;
        c.Beats(born+.06f,born+.1f,hit+.06f,hit+.45f);
        var s=c.Stage(born,Vector3.Zero);
        var hand=W(c.Source)+SZ*Math.Clamp(bodies.GetValueOrDefault(c.Who.Id,2f)*.6f,.9f,1.8f);
        const int joints=7;
        foreach(int m in c.Marks){
            var foe=W(Places[m]);
            var to=foe+SZ*Math.Clamp(bodies.GetValueOrDefault(m,2f)*.55f,.8f,1.6f);
            var across=(to-hand) with{Z=0};
            across=across.LengthSquared()>.01f?across.Normalized():SX;
            var side=new Vector3(-across.Y,across.X,0);
            // Out from the hand with a wriggle, then once round the target.
            List<Vector3> path=[];
            for(int k=0;k<=6;k++){
                float t=k/6f;
                path.Add(hand.Lerp(to-across*.6f,t)+side*(.3f*MathF.Sin(t*MathF.Tau))+SZ*(.3f*MathF.Sin(t*MathF.PI)));
            }
            for(int k=1;k<=9;k++){
                float a=MathF.PI+k*MathF.Tau/9;
                path.Add(to+across*(.6f*MathF.Cos(a))+side*(.6f*MathF.Sin(a))+SZ*(.12f*MathF.Sin(a*2)));
            }
            var times=path.Select((_,i)=>(swim-.16f)*i/(path.Count-1)).ToList();
            for(int j=0;j<joints;j++){
                float size=.3f-.026f*j;
                var seg=s.Ovoid($"Eel {m}/{j}",hand,SZ,size,size,j==0?white:j%2==1?violet:green,Surface.Plasma);
                seg.Path.AddRange(path);seg.PathAt.AddRange(times);
                seg.StartAt=.022f*j;seg.EndAtDuration=true;seg.Duration=swim+.04f-seg.StartAt;seg.FadeIn=.04f;seg.FadeOut=0;
                if(j%2==1)continue;
                var halo=s.Light($"Eel light {m}/{j}",hand,size*3,j==0?light:main,Surface.Spark,.8f);
                halo.Path.AddRange(path);halo.PathAt.AddRange(times);
                halo.StartAt=seg.StartAt;halo.EndAtDuration=true;halo.Duration=seg.Duration;halo.Lavish=j>0;
            }
            Brief(s.Light($"Discharge {m}",to,2.3f,Colors.White.Lerp(light,.3f),Surface.Starburst,.95f),swim-.02f,.24f,.3f);
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.5f;
                var bolt=s.Streak($"Arc {m}/{i}",to,to+across*(.9f*MathF.Cos(a))+side*(.9f*MathF.Sin(a))+SZ*(.5f-.4f*i),.4f,i==1?violet:green,.9f);
                Brief(bolt,swim,.26f);bolt.FlashEvery=.07f;bolt.FlashOn=.04f;bolt.JitterDegrees=22;bolt.Lavish=i==2;
            }
            Brief(s.Floor($"Shock {m}",foe+SZ*.1f,2.6f,main,Surface.Wave,.85f),swim,.4f,.2f);
        }
        s.Lasts(swim+.45f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.3f,3);
        return born;
    }

    // ── Naga Siren · Kelp Balm · kelp fronds ─────────────────────────────────
    // Kelp rises from a pool around each ally and winds up it like a bandage.
    // The float bladders glow, then the fronds unwind from the top and sink.
    float F17KelpBalm(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color kelp=Rgb(.2f,.46f,.17f),dark=Rgb(.12f,.3f,.16f),pearl=Rgb(.6f,.58f,.6f),amber=Rgb(.96f,.64f,.18f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),glow=hit-born;
        c.Beats(Math.Min(born+.5f,hit-.2f),hit-.12f,hit+.1f,hit+.95f);
        const int joints=6;
        foreach(int m in c.Marks){
            float tall=Math.Clamp(bodies.GetValueOrDefault(m,2f),1.3f,2.6f),girth=Math.Clamp(tall*.3f,.45f,.75f);
            var s=c.Stage(born,Places[m]);
            Ground(s,Vector3.Zero,1.9f,main,light,true,glow+.95f);
            for(int f=0;f<2;f++){
                Vector3 At(int k){float a=f*MathF.PI+k*1.05f;return new(girth*MathF.Cos(a),girth*MathF.Sin(a),-.15f+tall*.9f*k/joints);}
                for(int k=0;k<joints;k++){
                    var seg=s.Limb($"Frond {f}/{k}",At(k),At(k+1),.2f-.018f*k,k%2==0?kelp:dark,Surface.Bark);
                    seg.Segments=8;seg.StartAt=.06f+.06f*k;seg.Sizes.AddRange([(0,.08f),(.1f,1)]);
                    seg.EndAtDuration=true;seg.Duration=glow+.3f+.05f*(joints-1-k)-seg.StartAt;seg.FadeOut=.08f;seg.Lavish=f==1;
                    if(k%2==0)continue;
                    float lit=glow-seg.StartAt-.06f;
                    var bladder=s.Ovoid($"Float {f}/{k}",At(k+1),SZ,.22f,.3f,amber,Surface.Plasma);
                    bladder.StartAt=seg.StartAt+.06f;bladder.EndAtDuration=true;bladder.Duration=seg.Duration-.06f;bladder.FadeOut=.08f;
                    bladder.Sizes.AddRange([(0,.3f),(.1f,1),(lit-.1f,1),(lit,1.5f),(lit+.25f,1)]);bladder.Lavish=f==1;
                    var lamp=s.Light($"Float light {f}/{k}",At(k+1),.9f,amber,Surface.Corona,.8f);
                    Brief(lamp,glow-.1f,.5f,.5f);lamp.Lavish=f==1;
                }
                var tip=s.Ovoid($"Pearl {f}",At(joints),SZ,.18f,.18f,pearl,Surface.Ivory);
                tip.StartAt=.06f+.06f*joints;tip.EndAtDuration=true;tip.Duration=glow+.3f-tip.StartAt;tip.Lavish=f==1;
            }
            Brief(s.Light("Balm",new(0,0,tall*.55f),2.3f,light,Surface.Starburst,.75f),glow-.03f,.4f,.4f);
            Brief(s.Floor("Mend ring",new(0,0,.1f),2.6f,main,Surface.Wave,.85f),glow,.6f,.2f);
            for(int i=0;i<5;i++){
                float a=i*2.399963f;
                var dew=s.Light($"Dew {i}",new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.3f),.4f,pearl.Lerp(Colors.White,.5f),Surface.Spark,.95f);
                Brief(dew,glow+.05f*i,.6f);dew.Travel=SZ*(1.5f+.2f*(i%3));dew.Lavish=i>2;
            }
            s.Lasts(glow+.95f);
        }
        return born+.1f;
    }

    // ── Naga Siren · Pearl Song · pearl string ───────────────────────────────
    // A long string of pearls spirals up out of a pool in the middle of the
    // party and lights pearl by pearl. One pearl flies to each ally and a fleck
    // of grime lifts away where it lands.
    float F17PearlSong(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color pearl=Rgb(.6f,.59f,.57f),rose=Rgb(.86f,.42f,.55f),green=Rgb(.16f,.62f,.48f),grime=Rgb(.14f,.11f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),land=hit-born,launch=land-.3f;
        c.Beats(Math.Min(born+.5f,hit-.35f),hit-.3f,hit+.1f,hit+.95f);
        // The pool opens on clear floor toward the other line, so the string stands beside the party and not on it.
        var seat=K9Open(c.Centre,1.7f,c.Facing);
        var s=c.Stage(born,seat);
        var fly=c.Stage(born,Vector3.Zero);
        Ground(s,Vector3.Zero,2.4f,main,light,true,land+.95f);
        // The string turns about its own height as it stands.
        var spin=s.Hub("String",default);
        spin.Path.AddRange([-SZ*3.5f,Vector3.Zero,Vector3.Zero,-SZ*3.7f]);
        spin.PathAt.AddRange([.04f,.46f,land+.5f,land+.85f]);
        spin.Animate=(p,t)=>p.Node.Basis=new Basis(SZ,t*1.5f);
        int n=c.Marks.Length;
        // Sixteen big pearls nearly touch along a turn and a half of spiral that stands taller than a unit.
        const int count=16;
        Vector3 Bead(int i){float a=i*.62f,rad=.9f-.02f*i;return new(rad*MathF.Cos(a),rad*MathF.Sin(a),.32f+.18f*i);}
        float turn=launch*1.5f;
        for(int i=0;i<count;i++){
            var at=Bead(i);
            bool sent=i>=count-n;
            var bead=On(s.Ovoid($"Pearl {i}",at,SZ,.44f,.44f,i%2==1?rose:pearl,Surface.Ivory),spin);
            var lit=On(s.Light($"Pearl light {i}",at,.8f,light,Surface.Spark,.45f),spin);
            lit.StartAt=.3f+.018f*i;lit.FadeIn=.08f;lit.Lavish=!sent&&i%2==1;
            if(i>0){
                var thread=On(s.Limb($"Thread {i}",Bead(i-1),at,.13f,green,Surface.Plain),spin);
                thread.Segments=6;thread.Lavish=i%2==0;
            }
            if(!sent)continue;
            bead.EndAtDuration=true;bead.Duration=launch;bead.FadeOut=0;
            lit.EndAtDuration=true;lit.Duration=launch-lit.StartAt;
            // The pearl leaves from where the turning string has carried it.
            int m=c.Marks[i-(count-n)];
            var from=W(seat)+new Vector3(at.X*MathF.Cos(turn)-at.Y*MathF.Sin(turn),at.X*MathF.Sin(turn)+at.Y*MathF.Cos(turn),at.Z);
            var foot=W(Places[m]);
            var to=foot+SZ*Math.Clamp(bodies.GetValueOrDefault(m,2f)*.6f,.9f,1.7f);
            var gift=fly.Ovoid($"Gift {m}",from,SZ,.44f,.44f,pearl,Surface.Ivory);
            Arc(gift,from,to,1.1f,10);Brief(gift,launch,.3f);gift.FadeOut=0;
            var glint=fly.Light($"Gift light {m}",from,1,light,Surface.Spark,.6f);
            glint.Path.AddRange(gift.Path);Brief(glint,launch,.3f);
            Brief(fly.Light($"Cleansed {m}",to,2.2f,light,Surface.Starburst,.8f),land-.02f,.36f,.4f);
            Brief(fly.Floor($"Wash {m}",foot+SZ*.1f,2.6f,main,Surface.Wave,.85f),land,.55f,.2f);
            var soot=fly.Light($"Grime {m}",to,1.1f,grime,Surface.Smoke,.6f);
            soot.Blend=Blend.Alpha;Brief(soot,land+.02f,.6f,.6f);soot.Travel=SZ*1.3f;
            for(int k=0;k<2;k++){
                var fleck=fly.Add($"Fleck {m}/{k}",Shape.BevelBlock,to+new Vector3(.2f*(k*2-1),.1f,0),.12f,.1f,grime,Surface.Runestone,new(k*50,30,k*80));
                Brief(fleck,land+.03f*k,.5f);fleck.Travel=new Vector3(.3f*(k*2-1),0,1.1f);fleck.SwingDegrees=300;fleck.Lavish=k==1;
            }
        }
        Brief(s.Light("Song",new(0,0,1.8f),3,light,Surface.Corona,.45f),launch-.1f,.5f,.5f);
        s.Lasts(land+.9f);fly.Lasts(land+.9f);
        return born+.1f;
    }

    // ── Naga Siren · Surf Dance · shell tambourine (Dark only) ───────────────
    // A hoop tambourine of black shell spins on edge through the party in a
    // figure of eight. Each clash of its jingles drops a ring over one ally.
    float F17SurfDance(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color shell=Rgb(.2f,.16f,.3f),wine=Rgb(.55f,.08f,.18f),fel=Rgb(.32f,.82f,.26f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),beat=hit-born;
        c.Beats(born+.2f,born+.26f,hit+.2f,hit+.95f);
        var s=c.Stage(born,Vector3.Zero);
        var wide=c.Marks.SelectMany(a=>c.Marks.Select(b=>Places[b]-Places[a])).MaxBy(d=>d.LengthSquared());
        wide.Y=0;
        wide=wide.LengthSquared()<.5f?F15Left(c.Facing.Normalized()):wide.Normalized();
        Vector3 axisA=new(wide.X,-wide.Z,0),axisB=new(-axisA.Y,axisA.X,0);
        // The figure of eight runs just upstage of the party at shoulder height, so the hoop passes behind each
        // ally and never stands on one.
        var centre=W(c.Centre+new Vector3(0,0,-.85f))+SZ*1.2f;
        float reach=Math.Clamp(c.Spread*.62f,1.4f,3.2f);
        const int steps=24;
        const float start=.2f;
        float run=beat+.2f-start;
        Vector3 Lap(int k){float u=k*MathF.Tau/steps;return centre+axisA*(reach*MathF.Sin(u))+axisB*(.6f*MathF.Sin(2*u));}
        var stain=s.Floor("Dance floor",W(c.Centre)+SZ*.05f,2*reach+2,Rgb(.03f,.02f,.05f),Surface.Veil,.5f);
        stain.Blend=Blend.Alpha;stain.FadeIn=.2f;
        var hoop=s.Hub("Tambourine",centre);
        hoop.Path.Add(centre+SZ*2.25f);hoop.PathAt.Add(0);
        for(int k=0;k<=steps;k++){hoop.Path.Add(Lap(k));hoop.PathAt.Add(start+run*k/steps);}
        hoop.Path.Add(centre+SZ*2.45f);hoop.PathAt.Add(start+run+.3f);
        hoop.Animate=(p,t)=>p.Node.Basis=new Basis(SZ,t*9);
        Piece T(Piece p){On(p,hoop);p.EndAtDuration=true;p.Duration=start+run+.3f;p.FadeOut=.1f;return p;}
        var frame=T(s.Add("Hoop",Shape.Torus,centre,1.6f,1.6f,shell,Surface.Runestone,Aim(SX)));
        frame.Thickness=.16f;frame.Segments=28;
        // An open hoop with no skin: even a faint film filmed as a filled pale disc.
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            var at=centre+new Vector3(0,.8f*MathF.Cos(a),.8f*MathF.Sin(a));
            for(int side=-1;side<=1;side+=2)
                T(F15Lens(s,$"Jingle {i}/{side}",at+SX*(side*.1f),SX,.36f,.06f,wine)).Lavish=side>0&&i%2==1;
        }
        int order=0;
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            int near=Enumerable.Range(0,steps+1).MinBy(k=>(Lap(k)-foot-SZ*1.2f).LengthSquared());
            float at=start+run*near/steps;
            Brief(s.Light($"Clash {m}",Lap(near),1.8f,Colors.White.Lerp(fel,.5f),Surface.Starburst,.9f),at-.02f,.22f,.3f);
            var ring=s.Add($"Ring {m}",Shape.Torus,foot+SZ*2.3f,1.5f,1.5f,order%2==0?wine:fel,Surface.Plain,default,.85f);
            ring.Thickness=.07f;ring.Segments=28;
            ring.Path.AddRange([foot+SZ*2.3f,foot+SZ*.3f]);Brief(ring,at,.34f,.6f);ring.FadeOut=.1f;
            Brief(s.Floor($"Surf {m}",foot+SZ*.1f,2.8f,fel,Surface.Wave,.85f),at+.3f,.5f,.2f);
            Brief(s.Light($"Quickened {m}",foot+SZ*1.1f,2.1f,light,Surface.Starburst,.75f),at+.3f,.34f,.4f);
            var foam=s.Light($"Foam {m}",foot+SZ*.4f,1.8f,wine,Surface.Smoke,.4f);
            Brief(foam,at+.3f,.6f,.6f);foam.Travel=SZ*.8f;foam.Lavish=true;
            order++;
        }
        s.Lasts(start+run+.95f);
        return born+.1f;
    }

    // ── Naga Siren · Ocean Veil · scaled orb ─────────────────────────────────
    // A great orb covered in overlapping scales turns above the party. Its
    // scales peel off row by row and each flight settles as a small scaled
    // shield in front of one ally.
    float F17OceanVeil(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color green=Rgb(.14f,.6f,.45f),pearl=Rgb(.6f,.58f,.56f),violet=Rgb(.42f,.26f,.72f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),land=hit-born,peel=land-.75f;
        float formed=Math.Min(born+.5f,hit-.8f);
        c.Beats(formed,Math.Max(formed+.02f,hit-.75f),hit+.1f,hit+1.2f);
        var s=c.Stage(born,Vector3.Zero);
        var over=W(c.Centre+new Vector3(0,c.Who.Enemy?2.6f:2.9f,-1.3f));
        int n=c.Marks.Length,rows=Math.Clamp(n,3,5);
        const int per=6;
        var core=s.Add("Heart",Shape.Sphere,over,1.7f,1.7f,violet,Surface.Plasma);
        core.Segments=24;core.UvScroll=new(.08f,0);core.FadeIn=.2f;
        core.Sizes.AddRange([(0,.2f),(.35f,1),(land,1),(land+.3f,.1f)]);core.EndAtDuration=true;core.Duration=land+.32f;core.FadeOut=.1f;
        var aura=s.Light("Sea light",over,3.6f,main,Surface.Corona,.55f);
        aura.FadeIn=.3f;aura.EndAtDuration=true;aura.Duration=land+.4f;
        var facing=c.Facing.Normalized();
        Vector3 lateral=W(F15Left(facing)),toward=W(facing);
        (float U,float V)[] shape=[(-.3f,.3f),(0,.3f),(.3f,.3f),(-.15f,.03f),(.15f,.03f),(0,-.24f)];
        for(int r=0;r<rows;r++){
            int m=c.Marks[r%n];
            float lat=Mathf.DegToRad(55-r*110f/(rows-1)),leave=peel+.1f*r;
            var chest=W(Places[m])+SZ*Math.Clamp(bodies.GetValueOrDefault(m,2f)*.65f,1,1.9f)+toward*(.55f+.12f*(r/n));
            for(int j=0;j<per;j++){
                float lon=j*MathF.Tau/per+r*.5f;
                var normal=new Vector3(MathF.Cos(lat)*MathF.Cos(lon),MathF.Cos(lat)*MathF.Sin(lon),MathF.Sin(lat));
                var at=over+normal*.9f;
                var to=chest+lateral*shape[j].U+SZ*shape[j].V;
                var scale=F15Lens(s,$"Scale {r}/{j}",at,normal,.62f,.12f,r%2==0?green:pearl);
                scale.StartAt=.06f+.012f*(r*per+j);scale.FadeIn=.1f;
                // It sits on the orb until its row peels, then flies to its place in the shield.
                float wait=leave+.015f*j-scale.StartAt;
                scale.Path.AddRange([at,at]);scale.PathAt.AddRange([0,wait]);
                for(int k=1;k<=8;k++){
                    float t=k/8f;
                    scale.Path.Add(at.Lerp(to,t)+SZ*(4*t*(1-t)*.7f));scale.PathAt.Add(wait+.4f*t);
                }
                scale.EndAtDuration=true;scale.Duration=land+.85f-scale.StartAt;scale.FadeOut=.1f;scale.Lavish=j%2==1&&r>=n;
            }
        }
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            Brief(s.Light($"Veil {m}",foot+SZ*1.2f,2.6f,light,Surface.Starburst,.75f),land-.03f,.4f,.4f);
            Brief(s.Floor($"Tide ring {m}",foot+SZ*.1f,2.8f,main,Surface.Wave,.85f),land,.6f,.2f);
            var dome=s.Add($"Dome {m}",Shape.Sphere,foot+SZ*1.1f,2.4f,2.6f,light,Surface.Plasma,default,.2f);
            dome.Segments=24;Brief(dome,land,.7f,.6f);dome.UvScroll=new(.1f,.2f);dome.Lavish=true;
        }
        s.Lasts(land+.9f);
        return born+.1f;
    }

    // ── Naga Siren · Drowned Call · lighthouse (Light only) ──────────────────
    // A small marble lighthouse rises from a pool behind the party and its lamp
    // turns once. The beam sweeps across every ally, the fallen included, and
    // lifts each as it passes.
    float F17DrownedCall(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color marble=Rgb(.6f,.58f,.54f),band=Rgb(.5f,.5f,.54f),gold=Rgb(.96f,.76f,.28f),sky=Rgb(.66f,.86f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),land=hit-born,sweep=land-.45f;
        const float turn=.9f,size=1.1f;
        c.Beats(Math.Min(born+.55f,hit-.5f),hit-.45f,hit+.45f,hit+1.25f);
        var fwd=c.Facing.Normalized();
        var seat=K9Open(c.Centre+new Vector3(0,0,c.Who.Enemy?-1.6f:-2.6f)-fwd*.7f,1.2f,new Vector3(0,0,-1));
        var s=c.Stage(born,seat,Heading(fwd),size);
        Ground(s,Vector3.Zero,3.2f,main,light,true,land+1.25f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.8f,.04f,.42f,land+.7f,.4f);
        Piece R(Piece p)=>On(p,rise);
        for(int i=0;i<3;i++){
            float a=i*2.1f+.4f;
            R(s.Ovoid($"Rock {i}",new(.75f*MathF.Cos(a),.75f*MathF.Sin(a),.12f),SZ,.7f,.4f,band,Surface.Runestone)).Lavish=i==2;
        }
        float[] widths=[1.15f,1,.86f,.74f];
        for(int j=0;j<3;j++){
            var drum=R(s.Limb($"Tower {j}",new(0,0,-.2f+.78f*j),new(0,0,.6f+.78f*j),widths[j],j==1?band:marble,Surface.Masonry));
            drum.Segments=14;
            var course=R(s.Add($"Course {j}",Shape.Torus,new(0,0,.6f+.78f*j),widths[j+1]+.08f,widths[j+1]+.08f,gold,Surface.Bronze));
            course.Thickness=.1f;course.Segments=20;course.Lavish=j==0;
        }
        var gallery=R(s.Add("Gallery",Shape.Torus,new(0,0,2.18f),1.08f,1.08f,gold,Surface.Bronze));
        gallery.Thickness=.12f;gallery.Segments=20;
        R(s.Add("Door",Shape.BevelBlock,new(.56f,0,.3f),.14f,.34f,band*.5f,Surface.Runestone));
        R(s.Limb("Lamp room",new(0,0,2.18f),new(0,0,2.68f),.62f,sky,Surface.Plain,.45f)).Segments=12;
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4;
            var post=new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),2.18f);
            R(s.Limb($"Mullion {i}",post,post+SZ*.5f,.06f,gold,Surface.Bronze)).Lavish=i%2==1;
        }
        R(s.Limb("Roof",new(0,0,2.66f),new(0,0,3.16f),.92f,gold,Surface.Bronze,kind:Shape.Cone)).Segments=12;
        R(s.Ovoid("Finial",new(0,0,3.2f),SZ,.16f,.2f,marble,Surface.Ivory));
        var lampAt=new Vector3(0,0,2.42f);
        var lamp=R(s.Ovoid("Lamp",lampAt,SZ,.32f,.32f,gold,Surface.Plasma));
        lamp.Sizes.AddRange([(0,1),(sweep-.15f,1),(sweep,1.5f),(sweep+turn,1.5f),(sweep+turn+.2f,1)]);
        var shine=R(s.Light("Lamp light",lampAt,1.6f,gold,Surface.Corona,.85f));
        shine.StartAt=.45f;shine.FadeIn=.2f;
        // The beam starts pointing away from the party and comes round across it at the hit.
        var centre=F15In(seat,fwd,c.Centre)/size;
        float begin=MathF.Atan2(centre.Y,centre.X)-MathF.PI;
        float far=Math.Clamp(centre.Length()+2.2f,4,7.5f);
        var lens=R(s.Hub("Beam",lampAt));
        lens.Animate=(p,t)=>p.Node.Basis=new Basis(SZ,begin+MathF.Tau*Math.Clamp((t-sweep)/turn,0,1));
        Piece Lit(Piece p){On(p,lens);p.StartAt=sweep-.08f;p.FadeIn=.1f;p.EndAtDuration=true;p.Duration=turn+.2f;p.FadeOut=.12f;return p;}
        Lit(s.Streak("Beam",lampAt,lampAt+new Vector3(far,0,-1.9f),1.5f,sky,.7f));
        Lit(s.Streak("Beam core",lampAt,lampAt+new Vector3(far*.9f,0,-1.7f),.5f,Colors.White.Lerp(gold,.4f),.85f));
        Lit(s.Light("Beam spot",lampAt+new Vector3(far*.75f,0,-2.1f),2.2f,sky,Surface.Corona,.5f)).Lavish=true;
        s.Lasts(land+1.2f);
        foreach(int m in c.Marks){
            var local=F15In(seat,fwd,Places[m]);
            float at=sweep+turn*Mathf.PosMod(MathF.Atan2(local.Y,local.X)-begin,MathF.Tau)/MathF.Tau;
            float tall=Math.Clamp(bodies.GetValueOrDefault(m,2f),1.3f,2.6f);
            var lift=c.Stage(born,Places[m]);
            Brief(lift.Floor("Shoal light",new(0,0,.09f),2.8f,sky,Surface.Wave,.85f),at,.6f,.2f);
            Brief(lift.Floor("Gold pool",new(0,0,.07f),2.2f,gold,Surface.Corona,.8f),at,.8f,.5f);
            Brief(lift.Streak("Lift",new(0,0,.1f),new(0,0,tall+1.2f),1.1f,Colors.White.Lerp(gold,.5f),.8f),at,.5f,.5f);
            Brief(lift.Light("Risen",new(0,0,tall*.6f),2.4f,light,Surface.Starburst,.85f),at-.02f,.36f,.4f);
            for(int i=0;i<5;i++){
                float a=i*2.399963f;
                var mote=lift.Light($"Mote {i}",new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.3f),.42f,i%2==0?gold:sky,Surface.Spark,.95f);
                Brief(mote,at+.05f*i,.6f);mote.Travel=SZ*(1.6f+.2f*(i%3));mote.Lavish=i>2;
            }
            lift.Lasts(at+1);
        }
        return born+.15f;
    }
}
