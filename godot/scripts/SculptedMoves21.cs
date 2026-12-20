using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The family moves of the Cave Bat (63), the Cinder Imp (64) and the Briar
// Champion (65): their basics, second skills and alternate signatures. Each is
// written in the colours of its subject and regraded by the caster's element,
// except the moves one element owns, which are drawn in that element outright.
public partial class Valley
{
    static Sculptor[] Moves21Table()=>[
        new("kind:63:0","needle fangs",(v,c)=>v.F63NeedleBite(c),.05f,CastMode.Close),
        new("shelf:kind:63:1:Gust","roost lintel",(v,c)=>v.F63RoostBeat(c),.08f),
        new("kind:63:1:Drain","tuning fork",(v,c)=>v.F63EchoBite(c),.08f,CastMode.Close),
        new("kind:63:1:Plague","fever candle",(v,c)=>v.F63Fever(c),.07f),
        new("shelf:kind:64:0","tinder match",(v,c)=>v.F64StrikeALight(c),.05f),
        new("shelf:kind:64:1:Nova","glass bubble",(v,c)=>v.F64GlassSnap(c),.1f),
        new("shelf:kind:64:1:Volley","firecracker string",(v,c)=>v.F64Firecrackers(c),.1f),
        new("kind:64:2:Meteor","coal scuttle",(v,c)=>v.F64HotCoal(c),.25f),
        new("shelf:kind:64:2:DrainLife","wick lamp",(v,c)=>v.F64FlameFeed(c),.16f),
        new("kind:65:0","thornwood hatchet",(v,c)=>v.F65ThornCleave(c),.06f,CastMode.Close),
        new("kind:65:1:Rally","briar wreath",(v,c)=>v.F65BriarWreath(c),0),
        new("kind:65:1:Bash","thorn gauntlet",(v,c)=>v.F65ThornFist(c),.13f,CastMode.Close),
        new("kind:65:1:Rip","billhook",(v,c)=>v.F65Hack(c),.1f,CastMode.Close),
        new("kind:65:2:Bastion","spiked bark slabs",(v,c)=>v.F65BarkPlate(c),.2f)];

    // A world point in the axes of a stage that stands at origin with this yaw and scale.
    static Vector3 F63Local(Vector3 origin,float yaw,Vector3 world,float scale=1)
    {
        var l=(world-origin).Rotated(Vector3.Up,-yaw)/scale;
        return new(l.X,-l.Z,l.Y);
    }
    // The world point of a point given in such a stage's axes.
    static Vector3 F63World(Vector3 origin,float yaw,Vector3 local,float scale=1)=>
        origin+new Vector3(local.X,local.Z,-local.Y).Rotated(Vector3.Up,yaw)*scale;
    // Chest height of a unit.
    float F63Chest(int id)=>Math.Clamp(bodies.GetValueOrDefault(id,1.7f)*.62f,.8f,1.6f);
    // The units on the caster's own side, nearest first, at most five.
    List<int> F63Side(Casting c)=>Places.Keys.Where(id=>(id<0)==c.Who.Enemy)
        .OrderBy(id=>Places[id].DistanceTo(c.Source)).Take(5).ToList();

    // ── Cave Bat · Needle Bite · needle fangs ────────────────────────────────
    // Two long fangs on a plum gum hinge down over the target's shoulder like a
    // staple, punch in and lift out.
    float F63NeedleBite(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ivory=Rgb(.6f,.57f,.47f),plum=Rgb(.36f,.14f,.34f),blood=Rgb(.85f,.08f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.32f),bite=hit-born;
        foreach(int m in c.Marks){
            float top=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.8f,1,2.3f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Shade",new(0,0,.05f),2.2f,Rgb(.03f,.01f,.04f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var pivot=new Vector3(-.55f,0,top+.55f);
            // Cocked back toward the attacker, then swung down and forward into the shoulder.
            var jaw=s.Hub("Hinge",pivot);
            jaw.Hinge=SY;jaw.Turn.AddRange([(0,105),(bite-.1f,105),(bite,0),(bite+.05f,7),(bite+.16f,0),(bite+.34f,85)]);
            jaw.GrowFrom=.3f;jaw.Duration=.14f;
            Piece J(Piece p)=>On(p,jaw);
            J(s.Limb("Gum",pivot+new Vector3(0,-.27f,0),pivot+new Vector3(0,.27f,0),.2f,plum,Surface.Plasma));
            for(int side=-1;side<=1;side+=2){
                var root=pivot+new Vector3(.08f,side*.17f,-.02f);
                var tip=pivot+new Vector3(.34f,side*.15f,-.95f);
                J(s.Ovoid($"Socket {side}",root,SZ,.22f,.22f,plum,Surface.Plasma));
                J(s.Limb($"Fang {side}",root,tip,.13f,ivory,Surface.Ivory,kind:Shape.Cone));
                J(s.Light($"Glint {side}",tip,.4f,light,Surface.Spark,.9f));
                var wound=new Vector3(-.21f,side*.15f,top-.4f);
                Brief(s.Light($"Puncture {side}",wound,.9f,blood,Surface.Starburst,.95f),bite-.02f,.26f,.3f);
                var drop=s.Ovoid($"Drop {side}",wound,SZ,.09f,.16f,blood,Surface.Plasma);
                Brief(drop,bite+.03f,.4f);drop.Travel=new Vector3(-.15f,side*.1f,-.9f);drop.Lavish=side>0;
            }
            Brief(s.Light("Bite",new(-.2f,0,top-.3f),1.7f,light,Surface.Starburst,.9f),bite-.02f,.2f,.3f);
            Brief(s.Floor("Ring",new(0,0,.09f),2.3f,main,Surface.Wave,.8f),bite,.4f,.25f);
            s.Lasts(bite+.42f);
        }
        return hit;
    }

    // ── Cave Bat · Roost Beat · roost lintel ─────────────────────────────────
    // A stone lintel on two posts rises upstage of the caster with five bats
    // hanging from it. They drop, spread and beat once together, and a wall of
    // pressure rolls over the enemy.
    float F63RoostBeat(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color slate=Rgb(.36f,.38f,.42f),dark=Rgb(.22f,.23f,.27f),plum=Rgb(.36f,.15f,.38f),web=Rgb(.25f,.1f,.27f),teal=Rgb(.35f,.6f,.6f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),land=hit-born,beat=land-.16f,drop=beat-.26f;
        c.Beats(formed:born+.42f,act:born+drop,settle:hit+.1f,end:hit+1);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+new Vector3(0,0,-2.3f)+dir*.5f,1.1f,new Vector3(0,0,-1));
        var aim=c.Centre-seat;aim.Y=0;
        float reach=Math.Max(2,aim.Length()),yaw=Heading(aim),gone=land+.5f;
        var s=c.Stage(born,seat,yaw);
        Ground(s,Vector3.Zero,3.2f,main,light,false,gone+.4f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.4f,.04f,.3f,gone,.32f);
        Piece R(Piece p)=>On(p,rise);
        for(int side=-1;side<=1;side+=2){
            R(s.Limb($"Post {side}",new(0,side*1.45f,-.2f),new(0,side*1.45f,2.5f),.36f,slate,Surface.Masonry));
            R(s.Add($"Footing {side}",Shape.BevelBlock,new(0,side*1.45f,.14f),.62f,.5f,dark,Surface.Masonry));
        }
        R(s.Add("Lintel",Shape.BevelBlock,new(0,0,2.66f),3.5f,.44f,slate,Surface.Masonry,new(0,0,90)));
        R(s.Add("Capstone",Shape.BevelBlock,new(0,0,2.96f),1.1f,.26f,dark,Surface.Masonry,new(0,0,90))).StartAt=.08f;
        float ends=beat+.55f;
        for(int i=0;i<5;i++){
            bool extra=i%2==1;
            var hang=new Vector3(.02f,(i-2)*.58f,2.4f);
            var bat=R(s.Hub($"Bat {i}",hang));
            // Let go, fall a little, hold the beat, then fly out over the enemy.
            bat.Path.AddRange([hang,hang,hang+new Vector3(.55f,0,-.55f),hang+new Vector3(.6f,0,-.5f),hang+new Vector3(3.2f,0,.9f)]);
            bat.PathAt.AddRange([0,drop+.02f*i,drop+.14f,beat+.14f,ends]);
            bat.Lavish=extra;
            Piece B(Piece p){On(p,bat);p.EndAtDuration=true;p.Duration=ends;p.FadeOut=.14f;p.Lavish=extra;return p;}
            B(s.Ovoid($"Body {i}",hang+new Vector3(0,0,-.34f),SZ,.3f,.56f,plum,Surface.Plasma));
            B(s.Ovoid($"Head {i}",hang+new Vector3(.07f,0,-.67f),SZ,.22f,.24f,web,Surface.Plasma));
            for(int side=-1;side<=1;side+=2){
                var shoulder=hang+new Vector3(0,side*.1f,-.2f);
                // Folded down beside the body, then spread and beaten.
                var joint=B(s.Hub($"Wing joint {i}/{side}",shoulder));
                joint.Hinge=SX;
                joint.Turn.AddRange([(0,-86*side),(drop+.02f*i,-86*side),(drop+.14f,30*side),(beat-.04f,38*side),
                    (beat+.05f,-42*side),(beat+.2f,24*side),(beat+.34f,-30*side),(beat+.5f,20*side)]);
                var wing=K9Card(s,$"Wing {i}/{side}",shoulder,.62f,.95f,web,Surface.Leaf,new(-90*side,0,0));
                On(wing,joint);wing.EndAtDuration=true;wing.Duration=ends;wing.FadeOut=.14f;wing.Lavish=extra;
            }
        }
        // The beat leaves the roost as rings of pressure that widen on their way to the enemy.
        var mouth=new Vector3(.7f,0,1.7f);
        for(int i=0;i<3;i++){
            var ring=s.Add($"Pressure {i}",Shape.Torus,mouth,2.6f,2.6f,i==1?light:teal,Surface.Plain,Aim(SX),.5f);
            ring.Thickness=.05f;ring.Segments=28;
            Brief(ring,beat+.05f*i,land-beat+.22f,.45f);ring.GrowTo=1.5f;ring.Travel=SX*(reach+.6f-.4f*i);ring.Lavish=i==2;
        }
        Brief(s.Streak("Front",mouth,mouth+SX*(reach*.7f),2.4f,teal,.5f),beat,land-beat+.2f,.6f);
        Brief(s.Light("Clap",mouth,3,light,Surface.Starburst,.8f),beat-.02f,.26f,.3f);
        Brief(s.Floor("Sweep",new(1,0,.09f),3.6f,teal,Surface.Wave,.7f),beat,.5f,.3f).Travel=SX*(reach-1);
        s.Lasts(gone+.4f);
        foreach(int m in c.Marks){
            var gust=c.Stage(hit,Places[m],yaw);
            Brief(gust.Floor("Buffet",new(0,0,.09f),3,teal,Surface.Wave,.8f),0,.45f,.2f);
            for(int i=-1;i<=1;i++)
                Brief(gust.Streak($"Draught {i}",new(-1.3f,.4f*i,.7f+.3f*(i+1)),new(1.2f,.4f*i,.8f+.3f*(i+1)),.5f,i==0?light:teal,.8f),
                    .03f*(i+1),.3f,.5f).Lavish=i!=0;
            var dust=gust.Light("Dust",new(.3f,0,.5f),2,Rgb(.5f,.48f,.46f),Surface.Smoke,.45f);
            Brief(dust,.02f,.7f,.5f);dust.Travel=new Vector3(1.1f,0,.5f);
            gust.Lasts(.75f);
        }
        return born+drop+.05f;
    }

    // ── Cave Bat · Echo Bite · tuning fork ───────────────────────────────────
    // A stone tuning fork stands up beside the target. The bite sets it ringing
    // and each ring travels home to the caster with a beat of the target's tempo.
    float F63EchoBite(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color slate=Rgb(.36f,.46f,.6f),dark=Rgb(.24f,.3f,.42f),brass=Rgb(.82f,.6f,.2f),plum=Rgb(.45f,.17f,.42f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.62f),bite=hit-born;
        // Across the attacker's path: downstage of an enemy target, so the fork stands clear in front of it.
        var lane=K9Dir(c);
        var beside=new Vector3(-lane.Z,0,lane.X);
        foreach(int m in c.Marks){
            var seat=K9Open(Places[m]+beside*1.2f,.45f,beside);
            var back=c.Source-seat;back.Y=0;
            // Stage +X runs from the fork home to the caster.
            float yaw=Heading(back),gone=bite+.62f,chest=F63Chest(m);
            var s=c.Stage(born,seat,yaw);
            Ground(s,Vector3.Zero,2.4f,main,light,false,gone+.38f);
            var rise=K9Rise(s,"Rise",Vector3.Zero,2.9f,.03f,.24f,gone,.3f);
            Piece R(Piece p)=>On(p,rise);
            // A fork as broad as a unit: thick stone prongs half a unit apart on a wide plinth.
            R(s.Add("Plinth",Shape.BevelBlock,new(0,0,.2f),.9f,1.5f,dark,Surface.Masonry)).Thickness=.4f;
            R(s.Limb("Stem",new(0,0,.2f),new(0,0,1.05f),.36f,slate,Surface.Masonry));
            var collar=R(s.Add("Collar",Shape.Torus,new(0,0,1.02f),.56f,.56f,brass,Surface.Bronze));
            collar.Thickness=.34f;
            R(s.Limb("Yoke",new(0,-.66f,1.1f),new(0,.66f,1.1f),.36f,slate,Surface.Masonry));
            for(int side=-1;side<=1;side+=2){
                var root=new Vector3(0,side*.52f,1.1f);
                var tine=R(s.Hub($"Tine {side}",root));
                int sign=side;
                // The prongs shiver apart and together, dying away.
                tine.Animate=(p,t)=>{float ring=t-bite;if(ring>0&&ring<.6f)p.Node.Position+=SY*(sign*.1f*MathF.Sin(ring*95)*(1-ring/.6f));};
                On(s.Limb($"Prong {side}",root,root+SZ*1.45f,.32f,slate,Surface.Masonry),tine);
                On(s.Ovoid($"Cap {side}",root+SZ*1.5f,SZ,.44f,.32f,brass,Surface.Bronze),tine);
            }
            var ringFrom=new Vector3(0,0,2.1f);
            var home=F63Local(seat,yaw,c.Source)+SZ*1.1f;
            for(int i=0;i<4;i++){
                var ring=s.Add($"Echo {i}",Shape.Torus,ringFrom,.9f,.9f,i%2==0?brass:plum,Surface.Plain,Aim(SX),.7f);
                ring.Thickness=.07f;ring.Segments=22;
                Brief(ring,bite+.04f+.09f*i,.42f,.5f);ring.GrowTo=.45f;ring.Travel=home-ringFrom;ring.Lavish=i==3;
                var tempo=s.Light($"Tempo {i}",ringFrom,.55f,plum,Surface.Spark,.95f);
                Brief(tempo,bite+.04f+.09f*i,.42f);tempo.Travel=home-ringFrom;tempo.Lavish=i==3;
            }
            var foe=F63Local(seat,yaw,Places[m]);
            Brief(s.Streak("Struck note",foe+SZ*chest,new(0,0,1.9f),.3f,plum,.85f),bite-.02f,.26f,.6f);
            Brief(s.Light("Bite",foe+SZ*chest,2,light,Surface.Starburst,.9f),bite-.02f,.22f,.3f);
            Brief(s.Floor("Bite ring",foe+SZ*.09f,2.6f,main,Surface.Wave,.8f),bite,.4f,.2f);
            Brief(s.Light("Hum",new(0,0,2),2.2f,brass,Surface.Corona,.6f),bite,.6f,.6f);
            Brief(s.Light("Stolen tempo",home,1.8f,light,Surface.Spark,.8f),bite+.44f,.4f,.5f);
            s.Lasts(gone+.38f);
        }
        return hit;
    }

    // ── Cave Bat · Fever · fever candle (Light) ──────────────────────────────
    // A white tallow candle as tall as a man stands in a gold dish before the
    // caster and sweats. Beads of hot pale wax fly to every foe and set as
    // blisters, and the candle gutters out.
    float F63Fever(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color tallow=Rgb(.6f,.58f,.52f),cream=Rgb(.5f,.48f,.42f),gold=Rgb(.95f,.72f,.22f),deep=Rgb(.6f,.42f,.1f);
        Color sky=Rgb(.62f,.82f,1),blister=Rgb(.48f,.58f,.68f),flame=Rgb(1,.9f,.6f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),land=hit-born,fling=land-.3f,gone=land+.55f;
        c.Beats(formed:born+.46f,act:born+fling,settle:hit+.1f,end:hit+1.05f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*2.2f,1.2f,new Vector3(0,0,-1));
        var s=c.Stage(born,seat,Heading(dir));
        Ground(s,Vector3.Zero,2.4f,main,light,false,gone+.4f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.9f,.04f,.3f,gone,.32f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Ovoid("Dish",new(0,0,.12f),SZ,1.5f,.3f,gold,Surface.Bronze));
        var rim=R(s.Add("Dish rim",Shape.Torus,new(0,0,.2f),1.5f,1.5f,deep,Surface.Bronze));
        rim.Thickness=.08f;rim.Segments=24;
        R(s.Limb("Candle",new(0,0,.15f),new(0,0,2.05f),.52f,tallow,Surface.Ivory)).Segments=20;
        R(s.Ovoid("Shoulder",new(0,0,2.05f),SZ,.52f,.2f,cream,Surface.Ivory));
        R(s.Limb("Wick",new(0,0,2.05f),new(.03f,0,2.3f),.05f,Rgb(.15f,.12f,.1f),Surface.Runestone));
        // It sweats: runs of wax creep down the sides and bead.
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.4f;
            var top=new Vector3(.25f*MathF.Cos(a),.25f*MathF.Sin(a),1.95f-.12f*(i%3));
            var run=R(s.Limb($"Run {i}",top,top-SZ*(.5f+.2f*(i%3)),.13f,cream,Surface.Ivory));
            run.StartAt=.3f+.05f*i;run.GrowFrom=.1f;run.Duration=.3f;run.Lavish=i%2==1;
            var bead=R(s.Ovoid($"Sweat {i}",top-SZ*(.55f+.2f*(i%3)),SZ,.17f,.2f,tallow,Surface.Ivory));
            bead.StartAt=.44f+.05f*i;bead.Lavish=i%2==1;
        }
        var fire=R(s.Light("Flame",new(.03f,0,2.5f),.9f,flame,Surface.Flame,.95f));
        fire.StartAt=.3f;
        fire.Sizes.AddRange([(0,1),(fling-.6f,1.1f),(fling-.32f,1.9f),(fling-.18f,.8f),(land-.1f,.6f),(land+.1f,.1f)]);
        R(s.Light("Halo",new(.03f,0,2.4f),2.6f,gold,Surface.Corona,.6f)).StartAt=.3f;
        var gutter=s.Light("Gutter",new(0,0,2.5f),1.4f,sky,Surface.Smoke,.5f);
        Brief(gutter,land+.3f,.6f,.5f);gutter.Travel=SZ*1.1f;
        s.Lasts(gone+.4f);

        // The beads fly from the wick to each foe and set on it.
        var fly=c.Stage(born,Vector3.Zero);
        var wick=W(seat)+SZ*2.3f;
        int n=0;
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            float chest=F63Chest(m);
            for(int i=0;i<3;i++){
                float a=i*2.1f+n;
                var end=foot+new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),chest+.2f*(i-1));
                var wax=fly.Ovoid($"Wax {m}/{i}",wick,SZ,.22f,.26f,tallow,Surface.Ivory);
                Arc(wax,wick,end,1.3f+.3f*i,10);
                Brief(wax,fling+.03f*i,land-fling-.03f*i);wax.FadeOut=0;wax.Lavish=i==2;
                var heat=fly.Light($"Wax heat {m}/{i}",wick,.7f,flame,Surface.Spark,.9f);
                heat.Path.AddRange(wax.Path);Brief(heat,wax.StartAt,wax.Duration);heat.Lavish=true;
                var blot=fly.Ovoid($"Blister {m}/{i}",end,SZ,.26f,.2f,blister,Surface.Ivory);
                Brief(blot,land,.7f,.5f);blot.Lavish=i==2;
            }
            Brief(fly.Light($"Scald {m}",foot+SZ*chest,2.2f,flame,Surface.Starburst,.9f),land-.02f,.26f,.3f);
            Brief(fly.Floor($"Fever ring {m}",foot+SZ*.09f,2.8f,main,Surface.Wave,.8f),land,.45f,.2f);
            var haze=fly.Light($"Fever {m}",foot+SZ*(chest+.5f),1.8f,sky,Surface.Smoke,.45f);
            Brief(haze,land+.05f,.7f,.6f);haze.Travel=SZ*.7f;haze.Lavish=true;
            n++;
        }
        fly.Lasts(land+.9f);
        return born+fling-.05f;
    }

    // ── Cinder Imp · Strike a Light · tinder match ───────────────────────────
    // The imp strikes a match as long as its arm and flicks it. It tumbles end
    // over end and flares on the target.
    float F64StrikeALight(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color sulphur=Rgb(.95f,.82f,.2f),brick=Rgb(.62f,.2f,.14f),teal=Rgb(.3f,.55f,.55f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.5f),land=hit-born;
        const float thrown=.14f;
        c.Beats(formed:born+.1f,act:born+thrown,settle:hit+.08f,end:hit+.75f);
        var dir=K9Dir(c);
        int m=c.Marks[0];
        var flat=Places[m]-c.Source;flat.Y=0;
        float far=Math.Max(1,flat.Length()),chest=F63Chest(m);
        var s=c.Stage(born,c.Source,Heading(dir));
        var hand=new Vector3(.45f,.25f,1.05f);
        var end=new Vector3(far-.15f,0,chest);
        // Held for the strike, then thrown along an arc.
        var match=s.Hub("Match",hand);
        Arc(match,hand,end,1.1f,10);
        match.Path.Insert(0,hand);
        match.PathAt.Add(0);
        for(int k=0;k<=10;k++)match.PathAt.Add(thrown+(land-thrown)*k/10f);
        match.Origin=hand;
        match.Animate=(p,t)=>{if(t>thrown)p.Node.Basis=new Basis(SY,(t-thrown)*21);};
        Piece M(Piece p){On(p,match);p.EndAtDuration=true;p.Duration=land;p.FadeOut=0;return p;}
        M(s.Limb("Stick",hand+new Vector3(-.42f,0,0),hand+new Vector3(.3f,0,0),.09f,brick,Surface.Bark));
        M(s.Ovoid("Head",hand+new Vector3(.36f,0,0),SX,.2f,.28f,sulphur,Surface.Plasma));
        M(s.Light("Lit",hand+new Vector3(.4f,0,0),.8f,sulphur,Surface.Flame,.95f)).StartAt=.05f;
        Brief(s.Light("Strike",hand+new Vector3(.4f,0,.1f),1.6f,light,Surface.Starburst,.95f),.03f,.2f,.3f);
        for(int i=0;i<3;i++){
            int k=3+3*i;
            var puff=s.Light($"Smoke {i}",match.Path[k],.7f,teal,Surface.Smoke,.5f);
            Brief(puff,match.PathAt[k]+.02f,.4f,.5f);puff.Travel=SZ*.4f;puff.Lavish=i==1;
        }
        s.Lasts(land+.45f);

        var flare=c.Stage(hit,Places[m],Heading(dir));
        flare.Floor("Scorch",new(0,0,.05f),2,Rgb(.04f,.02f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
        Brief(flare.Light("Flare",new(-.1f,0,chest),2.4f,sulphur,Surface.Flame,1),-.02f,.42f,.4f);
        Brief(flare.Light("Pop",new(-.1f,0,chest),2,light,Surface.Starburst,.9f),-.02f,.2f,.3f);
        Brief(flare.Floor("Ring",new(0,0,.09f),2.4f,main,Surface.Wave,.8f),0,.4f,.25f);
        // The spent stick drops, charred.
        var spent=flare.Limb("Spent",new(-.3f,0,chest),new(.2f,.1f,chest+.1f),.08f,brick*.5f,Surface.Bark);
        Brief(spent,0,.4f);spent.Travel=new Vector3(-.2f,.2f,.08f-chest);spent.SwingDegrees=200;
        var wisp=flare.Light("Wisp",new(0,0,chest+.3f),1.3f,teal,Surface.Smoke,.5f);
        Brief(wisp,.06f,.6f,.5f);wisp.Travel=SZ*.8f;
        flare.Lasts(.72f);
        return born+.06f;
    }

    // ── Cinder Imp · Glass Snap · glass bubble ───────────────────────────────
    // A gather of molten glass on a blowpipe is blown up into a bubble among the
    // enemy, swells and bursts. The shards fall around each foe's feet and set.
    float F64GlassSnap(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color amber=Rgb(1,.62f,.16f),green=Rgb(.16f,.5f,.3f),soot=Rgb(.24f,.17f,.32f),iron=Rgb(.13f,.11f,.16f),sea=Rgb(.2f,.42f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),land=hit-born,pop=land-.26f;
        c.Beats(formed:born+.5f,act:born+pop-.12f,settle:hit+.1f,end:hit+1.1f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Centre,1.3f,-dir);
        float yaw=Heading(dir);
        var s=c.Stage(born,seat,yaw);
        s.Floor("Soot",new(0,0,.05f),3.4f,Rgb(.04f,.03f,.06f),Surface.Veil,.7f).Blend=Blend.Alpha;
        var melt=s.Floor("Melt",new(.3f,0,.08f),2.2f,amber*.7f,Surface.Stud,.6f);
        melt.FadeIn=.2f;melt.GrowFrom=.3f;melt.Duration=.3f;
        Brief(s.Floor("Heat ring",new(.3f,0,.1f),2.8f,main,Surface.Wave,.7f),.02f,.5f,.3f);
        // A blowpipe lies in a forked rest with its hot end over the melt.
        var mouth=new Vector3(-.15f,0,.95f);
        Sprout(s.Limb("Rest",new(-1.05f,0,0),new(-1.05f,0,.62f),.14f,iron,Surface.Runestone),.03f,.16f);
        Sprout(s.Limb("Fork left",new(-1.05f,0,.6f),new(-1.05f,.15f,.82f),.08f,iron,Surface.Runestone),.07f,.12f);
        Sprout(s.Limb("Fork right",new(-1.05f,0,.6f),new(-1.05f,-.15f,.82f),.08f,iron,Surface.Runestone),.07f,.12f);
        Sprout(s.Limb("Blowpipe",new(-1.95f,0,.5f),mouth,.1f,soot,Surface.Runestone),.1f,.18f);
        Late(s.Ovoid("Mouthpiece",new(-1.95f,0,.5f),SX,.17f,.22f,amber*.6f,Surface.Bronze),.14f);
        Late(s.Add("Collar",Shape.Torus,mouth,.26f,.26f,green,Surface.Runestone,Aim(SX)),.2f).Thickness=.3f;
        // The bubble hangs on the pipe's end and grows out from it.
        var swell=s.Hub("Swell",mouth);
        swell.StartAt=.16f;
        swell.Sizes.AddRange([(0,.14f),(.12f,.3f),(.34f,1),(pop-.28f,1.05f),(pop-.16f,1.32f)]);
        var centre=mouth+new Vector3(.8f,0,.38f);
        Piece G(Piece p){On(p,swell);p.EndAtDuration=true;p.Duration=pop-p.StartAt;p.FadeOut=0;return p;}
        G(s.Ovoid("Gather",mouth+new Vector3(.14f,0,.06f),SX,.4f,.5f,amber,Surface.Plasma));
        var shell=G(s.Add("Bubble",Shape.Sphere,centre,1.9f,1.9f,green,Surface.Plasma,default,.32f));
        shell.Segments=24;shell.UvScroll=new(.06f,.1f);
        var glow=G(s.Add("Bubble heat",Shape.Sphere,centre,1.5f,1.5f,amber,Surface.Plasma,default,.2f));
        glow.Segments=20;
        for(int i=0;i<3;i++){
            var hoop=G(s.Add($"Glass rib {i}",Shape.Torus,centre,1.86f-.2f*Math.Abs(i-1),1.86f-.2f*Math.Abs(i-1),i==1?green:sea,Surface.Runestone,new(0,0,0)));
            hoop.Origin=centre+SZ*(.5f*(i-1));hoop.Thickness=.04f;hoop.Segments=24;hoop.Lavish=i!=1;
        }
        G(s.Light("Sheen",centre+new Vector3(-.3f,.35f,.5f),.6f,Colors.White,Surface.Spark,.8f));
        G(s.Light("Low sheen",centre+new Vector3(.4f,-.3f,-.4f),.4f,light,Surface.Spark,.6f)).Lavish=true;
        // It bursts where it stood at its fullest.
        var burst=mouth+new Vector3(1.06f,0,.5f);
        Brief(s.Light("Snap",burst,5,light,Surface.Starburst,1),pop-.03f,.34f,.3f);
        Brief(s.Floor("Chill",new(.9f,0,.11f),6,main,Surface.Wave,.9f),pop,.55f,.15f);
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8+.2f;
            var shard=s.Add($"Shard {i}",Shape.FacetedBlade,burst,.18f,.5f,i%2==0?green:amber*.8f,Surface.Runestone,new(i*40,30,i*70));
            Arc(shard,burst,new Vector3(.9f+1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),.2f),.9f+.2f*(i%3),8);
            Brief(shard,pop+.01f*i,.42f+.04f*(i%3));shard.SwingDegrees=380;shard.Lavish=i%2==1;
        }
        s.Lasts(pop+.9f);

        // Four shards fall around each foe and stand where they land.
        var fall=c.Stage(born,Vector3.Zero);
        var origin=W(F63World(seat,yaw,burst));
        int n=0;
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f*n;
                var stand=foot+new Vector3(.6f*MathF.Cos(a),.6f*MathF.Sin(a),.26f);
                var shard=fall.Add($"Set {m}/{i}",Shape.FacetedBlade,origin,.2f,.56f,i%2==0?green:sea,Surface.Runestone,new(0,0,i*50));
                Arc(shard,origin,stand,1.1f+.25f*i,8);
                shard.StartAt=pop+.01f*i;shard.Duration=land-shard.StartAt;shard.SwingDegrees=360;shard.FadeOut=.2f;shard.Lavish=i>1;
                var glint=fall.Light($"Set light {m}/{i}",stand+SZ*.2f,.5f,light,Surface.Spark,.8f);
                Brief(glint,land,.5f,.6f);glint.Lavish=true;
            }
            Brief(fall.Light($"Frost {m}",foot+SZ,2.2f,light,Surface.Starburst,.85f),land-.02f,.24f,.3f);
            Brief(fall.Floor($"Rime {m}",foot+SZ*.09f,2.8f,main,Surface.Wave,.8f),land,.45f,.2f);
            var cold=fall.Light($"Cold {m}",foot+SZ*.5f,1.9f,Rgb(.8f,.9f,1),Surface.Smoke,.4f);
            Brief(cold,land+.05f,.7f,.6f);cold.Travel=SZ*.6f;cold.Lavish=true;
            n++;
        }
        fall.Lasts(land+.85f);
        return born+pop-.2f;
    }

    // ── Cinder Imp · Firecrackers · firecracker string ───────────────────────
    // A string of paper crackers on a pole is tossed and drapes across the
    // enemy line. It pops along half its length, then the second half goes.
    float F64Firecrackers(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color paper=Rgb(.8f,.14f,.12f),straw=Rgb(.85f,.72f,.3f),powder=Rgb(.45f,.6f,.85f),cord=Rgb(.4f,.3f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),first=hit-born,second=first+.2f,draped=first-.2f;
        c.Beats(formed:born+draped,act:born+first-.05f,settle:hit+.3f,end:hit+1.15f);
        // The string lies along the widest spread of the enemy, pole at the upstage end.
        var along=c.Marks.SelectMany(a=>c.Marks.Select(b=>Places[b]-Places[a])).MaxBy(d=>d.LengthSquared());
        along.Y=0;
        if(along.LengthSquared()<.5f){along=c.Line.Cross(Vector3.Up);along.Y=0;}
        if(along.Z<0)along=-along;
        float yaw=Heading(along),half=Math.Max(1.5f,c.Spread*.62f);
        var s=c.Stage(born,c.Centre,yaw);
        s.Floor("Powder burn",new(0,0,.05f),half*2.4f,Rgb(.04f,.03f,.05f),Surface.Veil,.55f).Blend=Blend.Alpha;
        var thrower=F63Local(c.Centre,yaw,c.Source)+SZ*1.3f;
        var toss=s.Hub("Toss",Vector3.Zero);
        Arc(toss,thrower,Vector3.Zero,2.4f,10);
        toss.Origin=Vector3.Zero;
        for(int k=0;k<=10;k++)toss.PathAt.Add(.05f+(draped-.05f)*k/10f);
        toss.GrowFrom=.3f;toss.Duration=.25f;
        // It turns in the air and comes square as it lands.
        toss.Animate=(p,t)=>{if(t<draped)p.Node.Basis=p.Node.Basis*new Basis(SZ,(draped-t)*5);};
        Piece T(Piece p)=>On(p,toss);
        var top=new Vector3(-half-.15f,0,1.85f);
        T(s.Limb("Pole",new(-half-.15f,0,0),top,.11f,straw,Surface.Bark));
        T(s.Ovoid("Finial",top,SZ,.22f,.22f,powder,Surface.Plasma));
        const int count=8;
        var prev=top;
        for(int i=0;i<count;i++){
            float t=(i+.5f)/count,pop=(i<count/2?first:second)+.03f*(i%(count/2));
            var knot=new Vector3(-half+2*half*t,0,1.8f-.5f*t-.32f*MathF.Sin(MathF.PI*t));
            var line=T(s.Limb($"Cord {i}",prev,knot,.045f,cord,Surface.Bark));
            line.EndAtDuration=true;line.Duration=pop+.05f;line.FadeOut=0;
            prev=knot;
            var body=T(s.Limb($"Cracker {i}",knot,knot-SZ*.44f,.2f,paper,Surface.Plasma));
            body.EndAtDuration=true;body.Duration=pop;body.FadeOut=0;
            var fuse=T(s.Limb($"Fuse {i}",knot-SZ*.44f,knot-SZ*.6f,.07f,straw,Surface.Plasma));
            fuse.EndAtDuration=true;fuse.Duration=pop;fuse.FadeOut=0;fuse.Lavish=i%2==1;
            Brief(s.Light($"Pop {i}",knot-SZ*.25f,1.5f,i%2==0?straw:light,Surface.Starburst,.95f),pop-.02f,.2f,.3f);
            var puff=s.Light($"Powder {i}",knot-SZ*.2f,1.1f,powder,Surface.Smoke,.5f);
            Brief(puff,pop,.55f,.5f);puff.Travel=SZ*.5f;puff.Lavish=i%2==0;
            var scrap=s.Add($"Scrap {i}",Shape.BevelBlock,knot-SZ*.25f,.13f,.05f,paper,Surface.Plasma,new(i*40,20,i*70));
            Brief(scrap,pop,.45f);scrap.Travel=new Vector3(.3f*MathF.Cos(i*2.4f),.5f*MathF.Sin(i*2.4f),-1);scrap.SwingDegrees=300;scrap.Lavish=i%2==1;
        }
        s.Lasts(second+.75f);
        foreach(int m in c.Marks){
            var bang=c.Stage(hit,Places[m]);
            float chest=F63Chest(m);
            for(int blow=0;blow<2;blow++){
                Brief(bang.Light($"Bang {blow}",new(.2f*(blow*2-1),0,chest+.2f*blow),2,blow==0?light:straw,Surface.Starburst,.9f),.2f*blow-.02f,.22f,.3f);
                Brief(bang.Floor($"Ring {blow}",new(0,0,.09f+.02f*blow),2.6f,main,Surface.Wave,.8f),.2f*blow,.4f,.2f).Lavish=blow==1;
            }
            bang.Lasts(.75f);
        }
        Quake(c,hit+.2f,.05f,.2f);
        return born+.08f;
    }

    // ── Cinder Imp · Hot Coal · coal scuttle ─────────────────────────────────
    // An iron crane rises between the lines and swings a coal scuttle out over
    // the enemy on its handle. The scuttle tips and one huge glowing coal rolls
    // out, drops and stays half sunk in the floor, smoking.
    float F64HotCoal(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.2f,.26f,.4f),dark=Rgb(.12f,.15f,.24f),coal=Rgb(1,.45f,.1f),crust=Rgb(.16f,.12f,.1f),ash=Rgb(.4f,.46f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),land=hit-born,tip=land-.4f,swung=Math.Min(.9f,tip-.2f),gone=land+.6f;
        c.Beats(formed:born+swung,act:born+tip,settle:hit+.12f,end:hit+1.25f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Centre-dir*2.4f,1,-dir);
        var aim=c.Centre-seat;aim.Y=0;
        float reach=Math.Clamp(aim.Length(),1.6f,3.6f),yaw=Heading(aim);
        const float high=3.5f;
        var s=c.Stage(born,seat,yaw);
        Ground(s,Vector3.Zero,2.6f,main,light,false,gone+.4f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,4.3f,.04f,.34f,gone,.34f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Add("Foot",Shape.BevelBlock,new(0,0,.16f),.9f,.4f,dark,Surface.Runestone));
        R(s.Limb("Post",new(0,0,.1f),new(0,0,high+.25f),.26f,iron,Surface.Runestone));
        R(s.Ovoid("Finial",new(0,0,high+.3f),SZ,.36f,.36f,dark,Surface.Runestone));
        // The jib starts swung aside and comes round over the enemy.
        var arm=R(s.Hub("Arm",new(0,0,high)));
        arm.Hinge=SZ;arm.Turn.AddRange([(0,118),(.4f,118),(swung,0),(land+.2f,0),(land+.5f,60)]);
        Piece A(Piece p)=>On(p,arm);
        var hang=new Vector3(reach-.45f,0,high-.3f);
        A(s.Limb("Jib",new(0,0,high),new(reach-.4f,0,high),.16f,iron,Surface.Runestone));
        A(s.Limb("Brace",new(0,0,high-.9f),new(reach*.42f,0,high),.1f,dark,Surface.Runestone));
        A(s.Limb("Hook",new(reach-.45f,0,high),hang,.07f,dark,Surface.Runestone));
        // The scuttle sways on its handle as it travels, hangs still, then tips its mouth forward.
        var pail=A(s.Hub("Scuttle",hang));
        pail.Hinge=SY;
        pail.Turn.AddRange([(0,0),(.4f,0),(.6f,-14),(swung,10),(swung+.12f,0),(tip-.06f,0),(tip+.08f,118),(land+.15f,118),(land+.4f,0)]);
        Piece P(Piece p)=>On(p,pail);
        var bail=P(s.Add("Bail",Shape.Torus,hang-SZ*.47f,.95f,.95f,dark,Surface.Runestone,Aim(SY)));
        bail.Thickness=.07f;bail.Segments=20;
        P(s.Limb("Tub",hang-SZ*1.45f,hang-SZ*.55f,1.05f,iron,Surface.Runestone)).Segments=18;
        var lip=P(s.Add("Rim",Shape.Torus,hang-SZ*.55f,1.08f,1.08f,dark,Surface.Runestone));
        lip.Thickness=.09f;lip.Segments=20;
        P(s.Limb("Spout",hang+new Vector3(.4f,0,-.72f),hang+new Vector3(.86f,0,-.46f),.5f,iron,Surface.Runestone,kind:Shape.Cone));
        P(s.Add("Hoop",Shape.Torus,hang-SZ*1.1f,1.1f,1.1f,dark,Surface.Runestone)).Thickness=.06f;
        P(s.Ovoid("Base",hang-SZ*1.45f,SZ,1.05f,.2f,dark,Surface.Runestone));
        float spill=tip+.07f;
        var heap=P(s.Ovoid("Coal",hang-SZ*.62f,SZ,.92f,.7f,crust,Surface.Plasma));
        heap.EndAtDuration=true;heap.Duration=spill;heap.FadeOut=0;
        var ember=P(s.Ovoid("Coal glow",hang-SZ*.6f,SZ,.98f,.76f,coal,Surface.Plasma,.7f));
        ember.EndAtDuration=true;ember.Duration=spill;ember.FadeOut=0;ember.UvScroll=new(.1f,.06f);
        var glare=P(s.Light("Pail light",hang-SZ*.3f,2.2f,coal,Surface.Corona,.7f));
        glare.EndAtDuration=true;glare.Duration=spill;
        // The warning ring lies where the coal will land.
        var rest=new Vector3(reach,0,.28f);
        var warn=s.Floor("Warning",rest with{Z=.1f},3.4f,light,Surface.Sundial,.8f);
        warn.StartAt=swung-.1f;warn.FadeIn=.15f;warn.SpinDegreesPerSecond=50;warn.EndAtDuration=true;warn.Duration=land-swung+.1f;warn.FadeOut=.1f;
        // The coal rolls off the lip, falls and stays.
        var pour=new Vector3(reach+.42f,0,high-1.2f);
        var lump=s.Hub("Lump",rest);
        lump.Path.AddRange([pour,pour+new Vector3(.22f,0,-.22f),rest+SZ*.9f,rest,rest]);
        lump.PathAt.AddRange([0,.1f,.26f,.33f,.4f]);
        lump.StartAt=spill;
        lump.Animate=(p,t)=>{if(t<.33f)p.Node.Basis=new Basis(SY,t*9);};
        On(s.Ovoid("Lump crust",rest,new(1,.3f,.2f),1.35f,1.15f,crust,Surface.Plasma),lump);
        On(s.Ovoid("Lump glow",rest,new(1,.3f,.2f),1.45f,1.25f,coal,Surface.Plasma,.75f),lump).UvScroll=new(.12f,.05f);
        for(int i=0;i<3;i++)
            On(s.Add($"Clinker {i}",Shape.BevelBlock,rest+new Vector3(.3f*(i-1),.25f*(1-i),.3f*(i%2)),.6f,.45f,crust*1.3f,Surface.Runestone,new(i*50,30,i*70)),lump).Lavish=i==2;
        var trail=On(s.Streak("Drop fire",rest+SZ*1.7f,rest+SZ*.2f,1.1f,coal,.8f),lump);
        trail.EndAtDuration=true;trail.Duration=.34f;trail.FadeOut=.1f;
        On(s.Light("Coal light",rest+SZ*.5f,3,coal,Surface.Corona,.6f),lump);
        for(int i=0;i<3;i++){
            var smoke=s.Light($"Smoke {i}",rest+SZ*.8f,1.6f+.3f*i,ash,Surface.Smoke,.6f);
            smoke.Blend=Blend.Alpha;Brief(smoke,land+.08f+.18f*i,.8f,.5f);smoke.Travel=new Vector3(.3f,0,1.6f);smoke.Lavish=i==1;
        }
        s.Lasts(gone+.4f);

        var crater=c.Stage(hit,c.Centre,Heading(c.Line),c.Spread/3.2f);
        Fissures(crater,main,light);
        Brief(crater.Light("Impact",new(0,0,.9f),6,light,Surface.Starburst,1),-.02f,.36f,.35f);
        crater.Lasts(1.2f);
        foreach(int m in c.Marks){
            var burn=c.Stage(hit,Places[m]);
            Brief(burn.Light("Scorch",new(0,0,.9f),2.2f,coal,Surface.Flame,.9f),.02f,.5f,.4f);
            Brief(burn.Floor("Ember ring",new(0,0,.14f),3,main,Surface.Wave,.8f),0,.42f,.15f).Lavish=true;
            for(int i=0;i<3;i++){
                float a=i*2.1f+m;
                var cinder=burn.Add($"Cinder {i}",Shape.Sphere,default,.16f,.16f,coal,Surface.Plasma,default,.9f);
                Arc(cinder,new(0,0,.3f),new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.8f,6);
                Brief(cinder,.01f*i,.45f);cinder.Lavish=i>0;
            }
            burn.Lasts(.65f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Vector3.Up*.8f,0,.5f,6);
        Scatter(fx,c.Pal,Vector3.Up*.3f,0,.9f,40,true);
        Quake(c,born+.05f,.05f,.3f);
        return born+tip-.05f;
    }

    // ── Cinder Imp · Flame Feed · wick lamp (Dark) ───────────────────────────
    // A long-spouted oil lamp of black glass stands before the imp. A fel-green
    // flame is pulled from each foe along a wine-dark thread into the spout, the
    // lamp flares, rocks back and pours its light over the imp.
    float F64FlameFeed(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color glass=Rgb(.08f,.07f,.11f),sheen=Rgb(.2f,.17f,.3f),wine=Rgb(.5f,.06f,.2f),fel=Rgb(.45f,1,.25f),moss=Rgb(.15f,.5f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),land=hit-born,pull=land-.55f,gone=land+.9f;
        c.Beats(formed:born+.5f,act:born+pull,settle:hit+.3f,end:hit+1.3f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*2.3f,1.2f,new Vector3(0,0,-1));
        var aim=c.Centre-seat;aim.Y=0;
        float yaw=Heading(aim);
        const float size=1.25f;
        var s=c.Stage(born,seat,yaw,size);
        Ground(s,Vector3.Zero,2.6f,main,light,false,gone+.4f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.7f,.04f,.32f,gone,.32f);
        // The whole lamp rocks back on its foot to pour.
        var rock=On(s.Hub("Rock",new(-.2f,0,.1f)),rise);
        rock.Hinge=SY;rock.Turn.AddRange([(0,0),(land+.34f,0),(land+.5f,-32),(land+.72f,-32),(land+.86f,0)]);
        Piece L(Piece p)=>On(p,rock);
        L(s.Ovoid("Foot",new(0,0,.14f),SZ,.9f,.26f,glass,Surface.Runestone));
        L(s.Limb("Stem",new(0,0,.2f),new(0,0,.5f),.3f,sheen,Surface.Runestone));
        L(s.Ovoid("Bowl",new(0,0,.86f),SX,1.05f,1.7f,glass,Surface.Plasma));
        for(int i=0;i<2;i++){
            var band=L(s.Add($"Band {i}",Shape.Torus,new(-.35f+.6f*i,0,.86f),1.02f-.1f*i,1.02f-.1f*i,wine,Surface.Plasma,Aim(SX)));
            band.Thickness=.08f;band.Segments=22;
        }
        L(s.Ovoid("Lid",new(-.1f,0,1.32f),SZ,.6f,.3f,sheen,Surface.Runestone));
        L(s.Ovoid("Knob",new(-.1f,0,1.56f),SZ,.2f,.24f,wine,Surface.Plasma));
        L(s.Add("Handle",Shape.Torus,new(-.98f,0,.95f),.62f,.62f,sheen,Surface.Runestone,Aim(SY))).Thickness=.16f;
        var nib=new Vector3(1.75f,0,1.5f);
        L(s.Limb("Spout",new(.6f,0,.95f),nib,.46f,glass,Surface.Plasma,kind:Shape.Cone));
        L(s.Ovoid("Spout lip",nib,SX,.2f,.2f,wine,Surface.Plasma));
        var wick=L(s.Light("Wick flame",nib+new Vector3(.08f,0,.2f),.9f,fel,Surface.Flame,.95f));
        wick.StartAt=.4f;
        wick.Sizes.AddRange([(0,.7f),(pull-.4f,.8f),(land-.4f,1.1f),(land-.08f,2.8f),(land+.12f,1.5f),(land+.35f,.6f)]);
        L(s.Light("Lamp glow",nib+SZ*.2f,2.6f,moss,Surface.Corona,.6f)).StartAt=.4f;
        L(s.Light("Glass sheen",new(.1f,-.3f,1.1f),.7f,sheen*2,Surface.Spark,.6f));
        s.Lasts(gone+.4f);

        // Threads run from the spout to each foe and its flame comes back along them.
        var draw=c.Stage(born,Vector3.Zero);
        var spout=W(F63World(seat,yaw,nib+new Vector3(.08f,0,.15f),size));
        int n=0;
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            var chest=foot+SZ*F63Chest(m);
            Brief(draw.Streak($"Thread {m}",spout,chest,.16f,wine,.9f),pull+.03f*n,land-pull+.3f);
            for(int i=0;i<3;i++){
                var mote=draw.Light($"Stolen flame {m}/{i}",chest,1.1f-.15f*i,fel,Surface.Flame,.95f);
                Arc(mote,chest,spout,.9f+.4f*i,10);
                Brief(mote,land-.04f+.08f*i+.01f*n,.3f,.7f);mote.Lavish=i==2;
            }
            Brief(draw.Light($"Snuff {m}",chest,2.2f,fel,Surface.Starburst,.9f),land-.02f,.26f,.3f);
            Brief(draw.Floor($"Pall {m}",foot+SZ*.09f,2.8f,wine,Surface.Wave,.8f),land,.45f,.2f);
            var gloom=draw.Light($"Gloom {m}",foot+SZ*.6f,2,Rgb(.12f,.04f,.1f),Surface.Smoke,.55f);
            gloom.Blend=Blend.Alpha;Brief(gloom,land+.05f,.7f,.6f);gloom.Travel=SZ*.7f;gloom.Lavish=true;
            n++;
        }
        // Rocked back, the spout stands high and pours over the imp.
        var poured=W(F63World(seat,yaw,new Vector3(.7f,0,2.35f),size));
        var imp=W(c.Source)+SZ*1.1f;
        for(int i=0;i<5;i++){
            var bead=draw.Light($"Poured light {i}",poured,.9f,fel,Surface.Spark,.95f);
            Arc(bead,poured,imp,1.2f,10);
            Brief(bead,land+.5f+.05f*i,.3f,.8f);bead.Lavish=i%2==1;
        }
        Brief(draw.Streak("Pour",poured,imp,.7f,moss,.7f),land+.5f,.42f,.6f);
        Brief(draw.Light("Fed",imp,2.6f,fel,Surface.Starburst,.8f),land+.78f,.34f,.4f);
        Brief(draw.Floor("Fed ring",W(c.Source)+SZ*.09f,3,fel*.7f,Surface.Wave,.8f),land+.78f,.45f,.2f);
        draw.Lasts(land+1.25f);
        Quake(c,born+.05f,.04f,.3f);
        return born+pull;
    }

    // ── Briar Champion · Thorn Cleave · thornwood hatchet ────────────────────
    // A hatchet comes down beside the champion's own blow and sprouts a row of
    // thorns along its blade on the way. They bite into the guard and snap off.
    float F65ThornCleave(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bark=Rgb(.36f,.24f,.14f),sap=Rgb(.3f,.62f,.18f),ox=Rgb(.5f,.1f,.1f),steel=Rgb(.42f,.4f,.38f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.34f),chop=hit-born;
        foreach(int m in c.Marks){
            float guard=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.7f,.9f,1.9f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Shade",new(0,0,.05f),2.2f,Rgb(.03f,.03f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var pivot=new Vector3(-1.25f,0,guard-.1f);
            // Raised over the attacker's side, then swung down onto the guard.
            var swing=s.Hub("Swing",pivot);
            swing.Hinge=SY;swing.Turn.AddRange([(0,-100),(chop-.12f,-100),(chop,0),(chop+.1f,4),(chop+.24f,-50)]);
            swing.GrowFrom=.4f;swing.Duration=.12f;
            Piece H(Piece p)=>On(p,swing);
            var head=pivot+new Vector3(.95f,0,.12f);
            H(s.Limb("Haft",pivot,pivot+new Vector3(1.12f,0,.14f),.11f,bark,Surface.Bark));
            H(s.Add("Poll",Shape.BevelBlock,head+new Vector3(0,0,.1f),.3f,.22f,ox,Surface.Runestone));
            H(s.Add("Blade",Shape.FacetedBlade,head+new Vector3(.02f,0,-.2f),.5f,.56f,ox,Surface.Runestone,new(180,0,0)));
            H(s.Limb("Edge",head+new Vector3(-.2f,0,-.46f),head+new Vector3(.24f,0,-.46f),.05f,steel,Surface.Runestone));
            for(int i=0;i<4;i++){
                var root=head+new Vector3(-.2f+.14f*i,0,-.4f);
                var point=root+new Vector3(.08f,(i%2*2-1)*.05f,-.3f);
                var thorn=H(s.Limb($"Thorn {i}",root,point,.1f,sap,Surface.Bark,kind:Shape.Cone));
                thorn.StartAt=chop-.14f+.02f*i;thorn.Duration=chop-thorn.StartAt;thorn.GrowFrom=.1f;thorn.EndAtDuration=true;thorn.FadeOut=0;
                // Where that thorn stands when the blade has landed: it stays there, snapped off.
                var bitten=new Vector3(-.42f+.14f*i,(i%2*2-1)*.05f,guard-.68f);
                var stuck=s.Limb($"Stuck {i}",bitten+new Vector3(-.06f,0,.28f),bitten,.1f,sap,Surface.Bark,kind:Shape.Cone);
                Brief(stuck,chop,.45f);stuck.Lavish=i%2==1;
            }
            Brief(s.Light("Chop",new(-.2f,0,guard-.6f),2,light,Surface.Starburst,.9f),chop-.02f,.2f,.3f);
            Brief(s.Floor("Ring",new(0,0,.09f),2.3f,main,Surface.Wave,.8f),chop,.4f,.25f);
            for(int i=0;i<2;i++){
                var drop=s.Ovoid($"Sap {i}",new(-.3f+.2f*i,.1f*(i*2-1),guard-.7f),SZ,.09f,.15f,sap,Surface.Plasma);
                Brief(drop,chop+.02f,.4f);drop.Travel=new Vector3(-.1f,.15f*(i*2-1),.75f-guard);drop.Lavish=i==1;
            }
            s.Lasts(chop+.5f);
        }
        return hit;
    }

    // ── Briar Champion · Briar Wreath · briar wreath ─────────────────────────
    // A stake wound with living briar is driven into the ground beside the
    // caster. The wreath at its top bursts into leaf and a thorn sprig flies to
    // each ally's weapon hand.
    float F65BriarWreath(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color sap=Rgb(.28f,.6f,.2f),leaf=Rgb(.2f,.45f,.14f),bark=Rgb(.36f,.25f,.15f),berry=Rgb(.8f,.1f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),land=hit-born,burst=land-.36f;
        const float driven=.24f,tall=2.3f;
        c.Beats(formed:born+.42f,act:born+burst,settle:hit+.1f,end:hit+1);
        var seat=K9Open(c.Source+new Vector3(0,0,-1.7f)+c.Facing*.7f,1,new Vector3(0,0,-1));
        var s=c.Stage(born,seat,Heading(c.Facing));
        s.Floor("Turned earth",new(0,0,.05f),2,Rgb(.04f,.03f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
        Brief(s.Floor("Thud",new(0,0,.09f),2.6f,main,Surface.Wave,.8f),driven,.4f,.25f);
        Brief(s.Floor("Split",new(0,0,.08f),1.6f,main*.7f,Surface.Fracture,.8f),driven,land+.6f-driven);
        // Dropped point-first, driven in with a bounce, and drawn down into the earth at the end.
        var drive=s.Hub("Drive",Vector3.Zero);
        drive.Path.AddRange([SZ*2.6f,SZ*2.2f,Vector3.Zero,-SZ*.06f,Vector3.Zero,Vector3.Zero,-SZ*3.2f]);
        drive.PathAt.AddRange([0,.1f,driven,driven+.04f,driven+.1f,land+.5f,land+.85f]);
        drive.GrowFrom=.4f;drive.Duration=.1f;
        Piece D(Piece p)=>On(p,drive);
        D(s.Limb("Stake",new(0,0,-.5f),new(0,0,tall),.2f,bark,Surface.Bark));
        D(s.Limb("Point",new(0,0,-.5f),new(0,0,-.95f),.2f,bark*.8f,Surface.Bark,kind:Shape.Cone));
        for(int i=0;i<7;i++){
            float a=i*1.25f,b=(i+1)*1.25f;
            var lower=new Vector3(.17f*MathF.Cos(a),.17f*MathF.Sin(a),.25f+.27f*i);
            var upper=new Vector3(.17f*MathF.Cos(b),.17f*MathF.Sin(b),.25f+.27f*(i+1));
            var cane=D(s.Limb($"Cane {i}",lower,upper,.09f,sap,Surface.Bark));
            cane.StartAt=.05f+.03f*i;cane.Lavish=i%3==2;
            if(i%2==0)D(s.Limb($"Thorn {i}",upper,upper+new Vector3(.2f*MathF.Cos(b),.2f*MathF.Sin(b),.06f),.07f,leaf,Surface.Bark,kind:Shape.Cone)).StartAt=.08f+.03f*i;
        }
        // The wreath tilts its face toward the party and swells as it breaks into leaf.
        var crown=new Vector3(0,0,tall+.45f);
        var axis=new Vector3(.8f,-.3f,.5f).Normalized();
        var wreath=D(s.Hub("Wreath",crown));
        wreath.Sizes.AddRange([(0,.8f),(burst-.06f,.8f),(burst,1.25f),(burst+.2f,1)]);
        Piece Wr(Piece p)=>On(p,wreath);
        var ring=Wr(s.Add("Briar ring",Shape.Torus,crown,1.05f,1.05f,sap,Surface.Bark,Aim(axis)));
        ring.Thickness=.17f;ring.Segments=22;
        var across=axis.Cross(SZ).Normalized();
        var over=axis.Cross(across);
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;
            var radial=across*MathF.Cos(a)+over*MathF.Sin(a);
            var rimAt=crown+radial*.52f;
            Wr(s.Limb($"Barb {i}",rimAt,rimAt+radial*.22f+axis*.05f,.08f,bark,Surface.Bark,kind:Shape.Cone)).Lavish=i%2==1;
            var blade=Wr(s.Limb($"Leaf {i}",rimAt,rimAt+radial*.5f+axis*(.12f*(i%2*2-1)),.3f,i%2==0?leaf:sap,Surface.Plasma,kind:Shape.Cone));
            blade.StartAt=burst+.02f*i;blade.GrowFrom=.1f;blade.Duration=.16f;blade.Lavish=i%3==2;
            if(i%2==0)Wr(s.Ovoid($"Berry {i}",rimAt+axis*.14f,SZ,.17f,.17f,berry,Surface.Plasma)).StartAt=burst+.08f+.02f*i;
        }
        Brief(s.Light("Leafburst",crown,3,light,Surface.Starburst,.85f),burst-.02f,.3f,.3f);
        Brief(s.Floor("Call",new(0,0,.1f),3.4f,light,Surface.Wave,.7f),burst,.5f,.3f);
        s.Lasts(land+.95f);

        // One sprig for each ally: a twig, a thorn, a leaf and a berry.
        var gift=c.Stage(born,Vector3.Zero);
        var top=W(seat)+SZ*(tall+.45f);
        var reach=W(c.Facing)*.35f;
        int n=0;
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            var hand=foot+SZ*Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.66f,.9f,1.7f)+reach;
            float leave=burst+.04f*n,flight=land-leave,kept=flight+.55f;
            var sprig=gift.Hub($"Sprig {m}",top);
            Arc(sprig,top,hand,1.3f,10);
            sprig.Path.Add(hand);
            for(int k=0;k<=10;k++)sprig.PathAt.Add(flight*k/10f);
            sprig.PathAt.Add(kept);
            sprig.StartAt=leave;
            sprig.Animate=(p,t)=>{if(t<flight)p.Node.Basis=new Basis(SY,t*14);};
            Piece Sp(Piece p){On(p,sprig);p.EndAtDuration=true;p.Duration=kept;p.FadeOut=.2f;return p;}
            Sp(gift.Limb($"Twig {m}",top-SZ*.22f,top+SZ*.22f,.08f,bark,Surface.Bark));
            Sp(gift.Limb($"Sprig thorn {m}",top,top+new Vector3(.2f,0,.1f),.08f,sap,Surface.Bark,kind:Shape.Cone));
            Sp(gift.Limb($"Sprig leaf {m}",top+SZ*.2f,top+new Vector3(-.1f,.14f,.5f),.2f,leaf,Surface.Plasma,kind:Shape.Cone));
            Sp(gift.Ovoid($"Sprig berry {m}",top+new Vector3(.08f,-.08f,.05f),SZ,.14f,.14f,berry,Surface.Plasma)).Lavish=n%2==1;
            Brief(gift.Light($"Keen {m}",hand,1.6f,light,Surface.Starburst,.85f),land-.02f,.3f,.3f);
            Brief(gift.Floor($"Rallied {m}",foot+SZ*.09f,2.6f,main,Surface.Wave,.8f),land,.45f,.25f);
            n++;
        }
        gift.Lasts(land+.7f);
        return born+burst-.08f;
    }

    // ── Briar Champion · Thorn Fist · thorn gauntlet ─────────────────────────
    // Knotted thorn canes wind into a fist twice the champion's size over the
    // target. It punches down and unravels into a ring of canes round the feet.
    float F65ThornFist(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color olive=Rgb(.42f,.5f,.2f),bark=Rgb(.34f,.23f,.14f),rose=Rgb(.9f,.42f,.55f),deep=Rgb(.24f,.3f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.5f),punch=hit-born,ends=punch+.12f;
        foreach(int m in c.Marks){
            float head=Math.Clamp(bodies.GetValueOrDefault(m,1.7f),1.1f,2.4f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Shade",new(0,0,.05f),3,Rgb(.03f,.03f,.02f),Surface.Veil,.65f).Blend=Blend.Alpha;
            // Chest height on the target, under its name plate.
            float chest=Math.Clamp(head*.62f,.8f,1.25f);
            var high=new Vector3(-1.2f,0,chest+.3f);
            var low=new Vector3(-.4f,0,chest);
            // Wound together on the champion's arm beside the target, drawn back a little, then driven in and down.
            var fist=s.Hub("Fist",low);
            fist.Path.AddRange([high,high+new Vector3(-.2f,0,.1f),low,low+new Vector3(-.05f,0,.08f)]);
            fist.PathAt.AddRange([0,punch-.14f,punch,ends]);
            fist.GrowFrom=.15f;fist.Duration=.26f;
            Piece F(Piece p,float start=0){On(p,fist);p.StartAt=start;p.EndAtDuration=true;p.Duration=ends-start;p.FadeOut=0;return p;}
            F(s.Ovoid("Core",low,SZ,1.05f,1.15f,bark,Surface.Bark));
            // The wrist runs back to the champion, and the knuckles lead toward the target.
            F(s.Limb("Wrist",low+new Vector3(-.4f,0,.1f),low+new Vector3(-1.05f,0,.3f),.5f,bark,Surface.Bark),.02f);
            for(int i=0;i<4;i++)F(s.Ovoid($"Knuckle {i}",low+new Vector3(.42f,(i-1.5f)*.3f,-.2f),SZ,.42f,.46f,olive,Surface.Bark),.03f*i);
            F(s.Ovoid("Thumb",low+new Vector3(.1f,.62f,-.1f),new(1,.2f,-.4f),.36f,.6f,olive,Surface.Bark),.1f);
            for(int i=0;i<3;i++){
                var cane=F(s.Add($"Wound cane {i}",Shape.Torus,low+SZ*(.3f-.3f*i),1.16f-.1f*i,1.16f-.1f*i,i==1?deep:olive,Surface.Bark,new(12*(i-1),8*i,0)),.04f+.04f*i);
                cane.Thickness=.14f;cane.Segments=18;
            }
            for(int i=0;i<8;i++){
                float a=i*MathF.Tau/8+.3f;
                var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),.3f*(i%3-1)).Normalized();
                F(s.Limb($"Thorn {i}",low+radial*.5f,low+radial*.82f,.12f,i%2==0?rose:deep,Surface.Bark,kind:Shape.Cone),.08f+.02f*i).Lavish=i%2==1;
            }
            Brief(s.Light("Blow",low,3,light,Surface.Starburst,.95f),punch-.02f,.24f,.3f);
            Brief(s.Floor("Slam",new(0,0,.1f),3.6f,main,Surface.Wave,.9f),punch,.45f,.2f);
            Brief(s.Floor("Cracks",new(0,0,.08f),2.8f,main,Surface.Fracture,.85f),punch,.85f);
            // The fist comes apart: its canes run out along the floor and close a ring round the feet.
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6,b=(i+1)*MathF.Tau/6;
                var here=new Vector3(.85f*MathF.Cos(a),.85f*MathF.Sin(a),.14f);
                var next=new Vector3(.85f*MathF.Cos(b),.85f*MathF.Sin(b),.14f);
                var hoop=s.Limb($"Pin cane {i}",here,next,.16f,i%2==0?olive:deep,Surface.Bark);
                hoop.Path.AddRange([low,here]);hoop.StartAt=punch+.04f+.015f*i;hoop.Duration=.14f;hoop.GrowFrom=.4f;hoop.FadeOut=.2f;
                var spike=s.Limb($"Pin thorn {i}",here,here+new Vector3(.1f*MathF.Cos(a),.1f*MathF.Sin(a),.4f),.11f,rose,Surface.Bark,kind:Shape.Cone);
                spike.StartAt=punch+.18f+.015f*i;spike.GrowFrom=.1f;spike.Duration=.1f;spike.FadeOut=.2f;spike.Lavish=i%2==1;
            }
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.6f;
                var dust=s.Light($"Dust {i}",new(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.35f),1.7f,Rgb(.5f,.47f,.42f),Surface.Smoke,.45f);
                Brief(dust,punch+.03f*i,.7f,.5f);dust.Travel=SZ*.7f;dust.Lavish=i%2==1;
            }
            s.Lasts(punch+.95f);
        }
        return hit;
    }

    // ── Briar Champion · Hack · billhook (Light) ─────────────────────────────
    // White briar grows around the target. A gold billhook on a marble haft
    // sweeps through it one way and back; cut canes drop and pale sap runs.
    float F65Hack(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color white=Rgb(.6f,.59f,.55f),shade=Rgb(.46f,.46f,.45f),gold=Rgb(.95f,.72f,.22f),deep=Rgb(.62f,.44f,.12f);
        Color sky=Rgb(.62f,.82f,1),pale=Rgb(.42f,.56f,.68f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.56f),cut=hit-born,again=cut+.2f,drawn=Math.Max(0,cut-.3f);
        foreach(int m in c.Marks){
            float tall=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)+.2f,1.5f,2.5f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Pale ground",new(0,0,.05f),3,gold*.3f,Surface.Stud,.4f);
            Brief(s.Floor("Rootburst",new(0,0,.08f),2.6f,main,Surface.Fracture,.8f),.02f,again+.5f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.5f;
                var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var foot=radial*.85f;
                var waist=radial*.8f+SZ*(tall*.48f);
                var tip=radial*.3f+SZ*tall;
                float grow=.03f*i,felled=i%2==0?cut:again;
                Sprout(s.Limb($"Cane {i}",foot,waist,.15f,white,Surface.Ivory),grow,.2f);
                // The arch above the waist is what the billhook takes: first every other cane, then the rest.
                var arch=s.Limb($"Arch {i}",waist,tip,.12f,i%2==0?white:shade,Surface.Ivory);
                arch.StartAt=grow+.12f;arch.Sizes.AddRange([(0,.1f),(.18f,1)]);
                arch.EndAtDuration=true;arch.Duration=felled-arch.StartAt;arch.FadeOut=0;
                var lopped=s.Limb($"Cut {i}",waist,tip,.12f,i%2==0?white:shade,Surface.Ivory);
                Brief(lopped,felled,.42f);lopped.Travel=new Vector3(radial.X*.5f,radial.Y*.5f,-tall*.42f);lopped.SwingDegrees=(i%2==0?1:-1)*150;lopped.Lavish=i>3;
                var thorn=s.Limb($"Thorn {i}",waist,waist+radial*.26f+SZ*.08f,.09f,gold,Surface.Bronze,kind:Shape.Cone);
                Sprout(thorn,grow+.1f,.12f);thorn.Lavish=i%2==1;
                var bleed=s.Ovoid($"Sap {i}",waist+SZ*.04f,SZ,.12f,.2f,pale,Surface.Plasma);
                Brief(bleed,felled+.03f,.5f);bleed.Travel=-SZ*(tall*.4f);bleed.Lavish=i%2==0;
                Brief(s.Light($"Sap light {i}",waist,.6f,sky,Surface.Spark,.9f),felled,.3f,.5f).Lavish=true;
            }
            // The billhook turns about a point on the attacker's side, level with the waist.
            var pivot=new Vector3(-1.45f,0,tall*.5f);
            var sweep=s.Hub("Sweep",pivot);
            sweep.Hinge=SZ;sweep.Turn.AddRange([(0,70),(cut-.09f,65),(cut+.07f,-55),(again-.08f,-55),(again+.08f,60),(again+.3f,78)]);
            sweep.Sizes.AddRange([(0,.3f),(drawn,.3f),(drawn+.14f,1)]);
            Piece K(Piece p){On(p,sweep);p.StartAt=drawn;return p;}
            var socket=pivot+new Vector3(1.5f,0,0);
            K(s.Limb("Haft",pivot+new Vector3(-.3f,0,0),socket,.11f,white,Surface.Ivory));
            K(s.Add("Ferrule",Shape.Torus,socket+new Vector3(-.2f,0,0),.2f,.2f,deep,Surface.Bronze,Aim(SX))).Thickness=.4f;
            K(s.Add("Bill",Shape.FacetedBlade,socket+new Vector3(.3f,0,0),.34f,.9f,gold,Surface.Bronze,Aim(SX)));
            K(s.Limb("Beak",socket+new Vector3(.62f,0,0),socket+new Vector3(.5f,.34f,0),.2f,gold,Surface.Bronze,kind:Shape.Cone));
            K(s.Light("Edge light",socket+new Vector3(.4f,.1f,0),.8f,light,Surface.Spark,.8f));
            for(int blow=0;blow<2;blow++){
                float at=blow==0?cut:again,way=blow==0?1:-1;
                Brief(s.Streak($"Sweep light {blow}",new(-.2f,way*1.1f,tall*.5f),new(-.2f,-way*1.1f,tall*.5f),.6f,blow==0?light:gold,.9f),at-.05f,.24f,.5f);
                Brief(s.Light($"Hack {blow}",new(0,0,tall*.5f),2.2f,light,Surface.Starburst,.9f),at-.02f,.2f,.3f);
                Brief(s.Floor($"Ring {blow}",new(0,0,.09f+.02f*blow),2.6f,main,Surface.Wave,.8f),at,.4f,.25f).Lavish=blow==1;
            }
            for(int i=0;i<3;i++){
                var run=s.Streak($"Sap run {i}",new(-.15f,.2f*(i-1),tall*.55f),new(-.15f,.2f*(i-1),.3f),.14f,sky,.8f);
                Brief(run,again+.04f*i,.5f,.6f);run.Lavish=i==1;
            }
            s.Lasts(again+.75f);
        }
        Quake(c,hit+.2f,.04f,.15f);
        return hit;
    }

    // ── Briar Champion · Bark Plate · spiked bark slabs ──────────────────────
    // Round slabs of spiked bark break up through the floor in a row before the
    // enemy and throw them. The slabs peel free, fly home and shrink onto each
    // ally's shoulder as pauldrons.
    float F65BarkPlate(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bark=Rgb(.36f,.25f,.15f),dark=Rgb(.22f,.15f,.1f),moss=Rgb(.3f,.5f,.2f),amber=Rgb(.95f,.62f,.15f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),land=hit-born,peel=land+.32f,strap=peel+.42f,kept=strap+.5f;
        c.Beats(formed:born+.5f,act:born+land-.12f,settle:hit+.12f,end:hit+1.35f);
        var dir=K9Dir(c);
        var row=c.Marks.SelectMany(a=>c.Marks.Select(b=>Places[b]-Places[a])).MaxBy(d=>d.LengthSquared());
        row.Y=0;
        if(row.LengthSquared()<.5f)row=dir.Cross(Vector3.Up);
        row=row.Normalized();
        // One stage in world axes: the slabs start under the enemy and end on the party.
        var s=c.Stage(born,Vector3.Zero);
        Vector3 mid=W(c.Centre),axis=W(dir),side=W(row);
        Ground(s,mid-axis*.55f,c.Spread*1.5f,main,light,false,land+1.1f);
        var allies=F63Side(c);
        int count=Math.Clamp(c.Marks.Length+1,3,5);
        float gap=Math.Min(1.45f,c.Spread*1.6f/count);
        for(int i=0;i<count;i++){
            bool extra=i>=3;
            float late=.03f*i;
            var stand=mid-axis*.55f+side*((i-(count-1)*.5f)*gap)+SZ*.8f;
            int owner=allies.Count>0?allies[i%allies.Count]:c.Who.Id;
            var shoulder=W(Places[owner])+SZ*Math.Clamp(bodies.GetValueOrDefault(owner,1.7f)*.78f,1,2);
            // Its spikes show first, then it bursts up, stands, peels free and flies to a shoulder.
            var slab=s.Hub($"Slab {i}",stand);
            slab.Path.AddRange([stand-SZ*2.1f,stand-SZ*1.25f,stand-SZ*1.25f,stand+SZ*.25f,stand,stand,shoulder,shoulder]);
            slab.PathAt.AddRange([.08f+late,.4f+late,land-.1f,land,land+.1f,peel+late,strap+late,kept+late]);
            slab.Sizes.AddRange([(0,1),(peel+late,1),(strap+late,.36f)]);
            slab.Hinge=side;
            slab.Turn.AddRange([(0,0),(land-.1f,0),(land,24),(land+.14f,0),(peel+late,0),(strap+late,340)]);
            Piece B(Piece p){On(p,slab);p.EndAtDuration=true;p.Duration=kept+late;p.FadeOut=.2f;p.Lavish|=extra;return p;}
            B(s.Ovoid($"Bark {i}",stand,axis,1.5f,.42f,bark,Surface.Bark));
            B(s.Ovoid($"Heartwood {i}",stand-axis*.1f,axis,1.2f,.3f,dark,Surface.Bark));
            B(s.Ovoid($"Sap seam {i}",stand,axis,1.56f,.46f,amber,Surface.Plasma,.3f)).UvScroll=new(.05f,.12f);
            for(int k=0;k<5;k++){
                float a=k*MathF.Tau/5+i;
                var onFace=stand+axis*.16f+(side*MathF.Cos(a)+SZ*MathF.Sin(a))*(k==0?0:.42f);
                B(s.Limb($"Spike {i}/{k}",onFace,onFace+axis*.5f+SZ*.12f,.2f,k%2==0?dark:amber*.8f,Surface.Bark,kind:Shape.Cone)).Lavish|=k>2;
            }
            for(int k=0;k<3;k++)
                B(s.Ovoid($"Moss {i}/{k}",stand+SZ*.66f+side*(.3f*(k-1)),SZ,.42f,.2f,moss,Surface.Plasma)).Lavish|=k==1;
            Brief(s.Light($"Strapped {i}",shoulder,1.8f,light,Surface.Starburst,.8f),strap+late-.02f,.3f,.3f).Lavish=extra;
        }
        foreach(int id in allies){
            var ward=W(Places[id]);
            Brief(s.Floor($"Warded {id}",ward+SZ*.09f,2.8f,main,Surface.Wave,.85f),strap,.5f,.25f);
            Brief(s.Floor($"Ward glow {id}",ward+SZ*.07f,2.2f,amber*.6f,Surface.Stud,.5f),strap,.6f,.4f).Lavish=true;
        }
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            Brief(s.Light($"Thrown {m}",foot+SZ,2.6f,light,Surface.Starburst,.95f),land-.02f,.26f,.3f);
            Brief(s.Floor($"Heave {m}",foot+SZ*.12f,3.2f,main,Surface.Wave,.85f),land,.45f,.15f).Lavish=true;
            for(int k=0;k<3;k++){
                float a=k*2.1f+m;
                var chip=s.Add($"Bark chip {m}/{k}",Shape.BevelBlock,foot,.3f,.16f,k==1?moss:bark,Surface.Bark,new(k*50,25,k*80));
                Arc(chip,foot+SZ*.3f,foot+new Vector3(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.12f),1.1f,8);
                Brief(chip,land+.01f*k,.5f);chip.SwingDegrees=300;chip.Lavish=k>0;
            }
            var dust=s.Light($"Dust {m}",foot+SZ*.5f,2.2f,Rgb(.5f,.46f,.4f),Surface.Smoke,.5f);
            Brief(dust,land+.03f,.9f,.5f);dust.Travel=SZ*.9f;dust.Lavish=true;
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Vector3.Up*.9f,0,.45f,5);
        Scatter(fx,c.Pal,Vector3.Up*.3f,0,.8f,36,true);
        Quake(c,born+.1f,.05f,.35f);
        s.Lasts(kept+.2f);
        return born+land-.3f;
    }
}
