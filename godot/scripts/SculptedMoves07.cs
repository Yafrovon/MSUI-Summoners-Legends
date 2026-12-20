using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The family's own basics, second skills and alternate signatures for the
// Sunscale Raptor (21), the Defias Bandit (22) and the Scarlet Inquisitor (23).
// Each is written in the colours of its subject. The caster's element regrades
// them, except the moves that one element owns, which are drawn for it outright.
public partial class Valley
{
    static Sculptor[] Moves07Table()=>[
        new("kind:21:0","bone crest",(v,c)=>v.F21CrestSnap(c),.06f,CastMode.Close),
        new("shelf:kind:21:1:Gust","sun plume",(v,c)=>v.F21SunPlume(c),.08f),
        new("kind:21:1:Rip","sickle claw",(v,c)=>v.F21SickleClaw(c),.12f,CastMode.Close),
        new("shelf:kind:21:1:Volley","sail frill",(v,c)=>v.F21SunSpikes(c),.1f),
        new("kind:21:2:Execute","fossil maw",(v,c)=>v.F21Jawbreaker(c),.26f,CastMode.Close),
        new("kind:21:2:Ambush","obsidian raptors",(v,c)=>v.F21DustSprint(c),.2f,CastMode.Close),
        new("kind:22:0","fanned dagger",(v,c)=>v.F22GutStab(c),.05f,CastMode.Close),
        new("kind:22:1:Pounce","leather blackjack",(v,c)=>v.F22Blackjack(c),.13f,CastMode.Close),
        new("kind:22:1:Strip","drawstring purse",(v,c)=>v.F22Pickpocket(c),.07f),
        new("kind:22:1:Rip","bottle-glass shivs",(v,c)=>v.F22Shiv(c),.11f,CastMode.Close),
        new("kind:22:2:Ambush","smuggler's hatch",(v,c)=>v.F22Backstab(c),.2f,CastMode.Close),
        new("kind:22:2:Execute","hoisted cutlass",(v,c)=>v.F22CutlassFall(c),.27f,CastMode.Close),
        new("shelf:kind:23:0","wax seal stamp",(v,c)=>v.F23Condemn(c),.04f),
        new("shelf:kind:23:1:Nova","morning star",(v,c)=>v.F23IronStar(c),.14f),
        new("kind:23:1:Mark","branding iron",(v,c)=>v.F23Accuse(c),.08f),
        new("kind:23:1:Plague","knotted scourge",(v,c)=>v.F23Scourge(c),.1f),
        new("kind:23:2:Meteor","judgment altar",(v,c)=>v.F23TrialByFire(c),.27f)];

    // A soft dark stain that seats a subject on the floor.
    static Piece F21Stain(Sculpt s,Vector3 at,float diameter,float alpha=.6f)
    {
        var stain=s.Floor("Stain",at,diameter,Rgb(.03f,.02f,.03f),Surface.Veil,alpha);
        stain.Blend=Blend.Alpha;
        return stain;
    }

    // ── Sunscale Raptor · Crest Snap · bone crest ────────────────────────────
    // A ridged bone crest and a snapping snout lunge in beside the raptor, butt
    // the target and bite in one motion. The crest flakes off as scales.
    float F21CrestSnap(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color sun=Rgb(1,.55f,.12f),bone=Rgb(.6f,.55f,.42f),slate=Rgb(.3f,.38f,.52f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.42f),snap=hit-born;
        foreach(int m in c.Marks){
            float tall=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.6f,.8f,1.5f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            F21Stain(s,new(0,0,.05f),2.2f,.5f);
            var rest=new Vector3(-.55f,0,tall);
            var skull=s.Hub("Lunge",rest);
            skull.Path.AddRange([rest+new Vector3(-1.3f,0,.2f),rest+new Vector3(-1.1f,0,.25f),rest,rest-SX*.25f]);
            skull.PathAt.AddRange([0,snap-.14f,snap,snap+.14f]);
            skull.GrowFrom=.3f;skull.Duration=.16f;
            Piece R(Piece p)=>On(p,skull);
            R(s.Ovoid("Brow",rest,SX,.5f,.95f,slate,Surface.Runestone));
            for(int i=0;i<5;i++){
                float h=.34f+.2f*MathF.Sin((i+.6f)*.62f);
                var foot=rest+new Vector3(-.36f+.18f*i,0,.14f);
                var ridge=R(s.Limb($"Ridge {i}",foot,foot+new Vector3(-.12f,0,h),.2f,bone,Surface.Ivory,kind:Shape.Cone));
                ridge.Segments=6;ridge.StartAt=.02f*i;
                // The crest lasts until the blow and then sheds.
                ridge.EndAtDuration=true;ridge.Duration=snap+.08f-ridge.StartAt;ridge.FadeOut=0;
            }
            R(s.Ovoid("Sun stripe",rest+SZ*.2f,SX,.3f,.8f,sun,Surface.Plasma));
            R(s.Light("Sun edge",rest+SZ*.5f,1.1f,sun,Surface.Corona,.6f));
            for(int side=-1;side<=1;side+=2){
                // Upper and lower snout: open on the way in, shut on the blow.
                var jaw=R(s.Hub($"Jaw {side}",rest+new Vector3(.25f,0,.03f*side)));
                jaw.Hinge=SY;jaw.Turn.AddRange([(0,-side*26),(snap-.06f,-side*26),(snap,0),(snap+.1f,-side*8)]);
                var snout=On(s.Limb($"Snout {side}",jaw.Origin,jaw.Origin+new Vector3(.62f,0,.05f*side),.26f,side>0?slate:bone,Surface.Runestone,kind:Shape.Cone),jaw);
                snout.Segments=6;
                On(s.Limb($"Tooth {side}",jaw.Origin+new Vector3(.4f,0,-.04f*side),jaw.Origin+new Vector3(.42f,0,-.16f*side),.07f,bone,Surface.Ivory,kind:Shape.Cone),jaw);
            }
            Brief(s.Light("Butt",new(-.1f,0,tall),2.2f,light,Surface.Starburst,.95f),snap-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.1f),2.6f,main,Surface.Wave,.8f),snap,.4f,.25f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.4f;
                var flake=s.Add($"Scale {i}",Shape.BevelBlock,default,.2f,.11f,i%2==0?sun:bone,Surface.Ivory,new(i*50,30,i*70));
                Arc(flake,rest+SZ*.4f,new Vector3(-.85f+.9f*MathF.Cos(a),.9f*MathF.Sin(a),.08f),.7f+.15f*(i%3),8);
                Brief(flake,snap+.05f+.01f*i,.45f);flake.SwingDegrees=300;flake.Lavish=i>3;
            }
            s.Lasts(snap+.6f);
        }
        return hit;
    }

    // ── Sunscale Raptor · Sun Plume · sun plume ──────────────────────────────
    // One giant flight feather stands on its quill beside the raptor, leans back
    // and sweeps forward like a fan blade. A crescent of wind rolls through the
    // enemy and loose barbs drift down behind it.
    float F21SunPlume(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color yellow=Rgb(1,.82f,.2f),rust=Rgb(.6f,.2f,.1f),sky=Rgb(.45f,.7f,.95f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),sweep=hit-.2f-born;
        c.Beats(formed:born+.42f,act:born+sweep,settle:hit+.1f,end:hit+.95f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*1.5f+new Vector3(0,0,-1.2f),1.1f,dir);
        var s=c.Stage(born,seat,Heading(dir));
        F21Stain(s,new(0,0,.05f),2.4f,.5f);
        var pool=s.Floor("Sun pool",new(0,0,.07f),2.6f,main*.6f,Surface.Stud,.45f);
        pool.FadeIn=.15f;
        var quill=s.Hub("Quill",default);
        quill.Hinge=SY;quill.Turn.AddRange([(0,-18),(sweep-.08f,-26),(sweep+.2f,68),(sweep+.42f,52)]);
        quill.GrowFrom=.1f;quill.Duration=.3f;
        Piece Q(Piece p)=>On(p,quill);
        Q(s.Limb("Quill tip",new(0,0,-.05f),new(0,0,.55f),.22f,sky,Surface.Ivory));
        Q(s.Limb("Shaft",new(0,0,.45f),new(0,0,3.5f),.14f,rust,Surface.Bark));
        // The vane faces the enemy so the sweep pushes air at them.
        Q(K9Card(s,"Vane",new(0,0,.55f),1.7f,3.1f,yellow,Surface.Plank,new(0,0,90)));
        Q(K9Card(s,"Inner vane",new(-.03f,0,.75f),.9f,2.5f,rust,Surface.Plank,new(0,0,90)));
        Q(s.Ovoid("Eye",new(-.06f,0,2.9f),SX,.46f,.12f,sky,Surface.Ivory));
        for(int i=0;i<7;i++)
            for(int side=-1;side<=1;side+=2){
                float z=.8f+.36f*i,reach=.78f*MathF.Sin((i+1)*MathF.PI/8.5f)+.12f;
                var barb=Q(s.Limb($"Barb {i}/{side}",new(0,0,z),new(0,side*reach,z+.34f),.09f,i%3==2?sky:yellow,Surface.Ivory,kind:Shape.Cone));
                barb.Segments=6;barb.StartAt=.03f*i;barb.Lavish=i%2==1;
            }
        float far=Math.Max(3,(c.Centre-seat).Length()+1.5f);
        for(int i=0;i<3;i++){
            var arc=s.Add($"Crescent {i}",Shape.Rect,new(1+.5f*i,0,1.5f),2.6f+.5f*i,3.2f,i==1?sky:light,Surface.Edge,new(0,0,90),.6f);
            Brief(arc,sweep+.06f*i,.5f,.6f);arc.Travel=SX*far;arc.Lavish=i==2;
        }
        var roll=Brief(s.Floor("Gust",new(1,0,.12f),3.4f,light,Surface.Wave,.8f),sweep+.04f,.55f,.5f);
        roll.Travel=SX*far;
        for(int i=0;i<6;i++){
            var from=new Vector3(.8f+far*.16f*i,.5f*MathF.Sin(i*2.1f),2.2f+.2f*(i%3));
            var drift=s.Limb($"Loose barb {i}",from,from+new Vector3(.3f,.1f,.2f),.08f,yellow,Surface.Ivory,kind:Shape.Cone);
            Brief(drift,sweep+.18f+.05f*i,.7f);drift.Travel=new Vector3(.5f,0,-1.6f);drift.SwingDegrees=140;drift.Lavish=i%2==1;
        }
        s.Lasts(sweep+1.05f);
        foreach(int m in c.Marks){
            var wind=c.Stage(hit-.05f,Places[m],Heading(dir));
            Brief(wind.Floor("Ring",new(0,0,.1f),3,main,Surface.Wave,.8f),.05f,.45f,.3f);
            Brief(wind.Streak("Buffet",new(-1.4f,0,1.1f),new(1.2f,0,1.2f),1.3f,light,.8f),.02f,.32f,.5f);
            var dust=wind.Light("Dust",new(.3f,0,.6f),2.2f,Rgb(.6f,.55f,.45f),Surface.Smoke,.45f);
            Brief(dust,.05f,.7f,.5f);dust.Travel=new Vector3(1.2f,0,.5f);dust.Lavish=true;
            wind.Lasts(.8f);
        }
        return born+sweep-.05f;
    }

    // ── Sunscale Raptor · Sickle Claw · sickle claw ──────────────────────────
    // A giant hooked toe claw on a jointed toe erupts beside the target. It hooks
    // down, flicks up for the second strike and leaves a venom-wet groove.
    float F21SickleClaw(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color amber=Rgb(.85f,.55f,.12f),slate=Rgb(.3f,.38f,.52f),venom=Rgb(.4f,.9f,.25f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.5f),hook=hit-born;
        foreach(int m in c.Marks){
            float size=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)/1.7f,.9f,1.4f);
            var s=c.Stage(born,Places[m],Heading(c.Line),size);
            var foot=new Vector3(.1f,1.25f,0);
            Ground(s,foot,2.2f,main,light,false,hook+1);
            var rise=K9Rise(s,"Rise",foot,2.6f,.02f,.16f,hook+.5f,.3f);
            var knuckle=foot+new Vector3(0,-.15f,1.35f);
            On(s.Limb("Toe",foot-SZ*.3f,knuckle,.5f,slate,Surface.Runestone),rise);
            On(s.Ovoid("Knuckle",knuckle,SX,.56f,.56f,slate,Surface.Runestone),rise);
            for(int i=0;i<3;i++){
                var band=On(s.Add($"Scale band {i}",Shape.Torus,foot+new Vector3(0,-.04f*i,.3f+.34f*i),.56f-.03f*i,.56f,amber*.7f,Surface.Bronze),rise);
                band.Thickness=.14f;band.Segments=14;band.StartAt=.03f*i;
            }
            // The claw swings about the knuckle: raised, down into the target, then flicked up.
            var joint=On(s.Hub("Hook",knuckle),rise);
            joint.Hinge=SX;joint.Turn.AddRange([(0,-32),(hook-.1f,-32),(hook,30),(hook+.1f,22),(hook+.2f,-26),(hook+.36f,-20)]);
            Vector3[] curve=[knuckle,knuckle+new Vector3(0,-.5f,.62f),knuckle+new Vector3(0,-1.02f,.62f),knuckle+new Vector3(0,-1.38f,.22f)];
            On(s.Limb("Phalanx",curve[0],curve[1],.42f,slate,Surface.Runestone),joint);
            On(s.Ovoid("Sheath",curve[1],SX,.5f,.5f,amber*.7f,Surface.Bronze),joint);
            On(s.Limb("Claw root",curve[1],curve[2],.4f,amber,Surface.Ivory),joint);
            On(s.Limb("Claw point",curve[2],curve[3],.36f,amber,Surface.Ivory,kind:Shape.Cone),joint);
            On(s.Limb("Venom edge",curve[2],curve[3],.42f,venom,Surface.Plasma,.4f,Shape.Cone),joint);
            On(s.Light("Wet tip",curve[3],.6f,venom,Surface.Spark,.9f),joint);
            Brief(s.Streak("Hook down",new(.1f,-.2f,2.2f),new(.1f,-.35f,.7f),.8f,light,.9f),hook-.04f,.26f,.5f);
            Brief(s.Streak("Flick up",new(.15f,-.4f,.6f),new(.1f,-.1f,2.3f),.7f,venom,.9f),hook+.17f,.26f,.5f);
            Brief(s.Light("Hook",new(0,-.2f,1),2.4f,light,Surface.Starburst,.95f),hook-.02f,.22f,.3f);
            Brief(s.Light("Flick",new(0,-.2f,1.3f),2,venom,Surface.Starburst,.9f),hook+.19f,.22f,.3f);
            var groove=s.Streak("Groove",new(-.7f,-.25f,.1f),new(.8f,-.05f,.1f),.5f,venom,.9f);
            groove.StartAt=hook;groove.FadeIn=.06f;
            Brief(s.Floor("Venom stain",new(0,-.1f,.08f),1.8f,venom*.7f,Surface.Stud,.5f),hook+.05f,.9f,.4f);
            for(int i=0;i<4;i++){
                var drop=s.Add($"Drip {i}",Shape.Sphere,default,.12f,.16f,venom,Surface.Plasma,default,.9f);
                Arc(drop,new(.1f,-.3f,.9f),new(-.5f+.35f*i,-.5f+.25f*i,.08f),.5f,6);
                Brief(drop,hook+.03f*i,.4f);drop.Lavish=i>1;
            }
            Brief(s.Floor("Ring",new(0,0,.12f),3,main,Surface.Wave,.8f),hook,.42f,.2f).Lavish=true;
            s.Lasts(hook+1);
        }
        Quake(c,born+.03f,.05f,.2f);Quake(c,hit+.2f,.06f,.18f);
        return hit;
    }

    // ── Sunscale Raptor · Sun Spikes · sail frill (Wind) ─────────────────────
    // A neck frill of jade spars fans open upstage of the raptor, rib by rib. Its
    // leaf-green spikes launch in two volleys, one from each half of the fan, and
    // stand quivering in the ground by each foe.
    float F21SunSpikes(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color jade=Rgb(.2f,.65f,.45f),straw=Rgb(.78f,.68f,.35f),leaf=Rgb(.4f,.75f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),first=hit-born;
        const float flight=.24f;
        c.Beats(formed:born+.5f,act:hit-flight,settle:hit+.26f,end:hit+1);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+new Vector3(0,0,-1.5f)+dir*.2f,1.1f,new Vector3(0,0,-1));
        var s=c.Stage(born,seat,Heading(dir));
        F21Stain(s,new(0,0,.05f),2.6f,.5f);
        var lawn=s.Floor("Leaf light",new(0,0,.07f),3,main*.6f,Surface.Stud,.45f);
        lawn.FadeIn=.15f;
        var root=new Vector3(0,0,.35f);
        s.Ovoid("Collar",root,SY,.5f,1.1f,jade,Surface.Runestone);
        for(int i=0;i<9;i++){
            int off=Math.Abs(i-4);
            // Ribs 0 to 3 and the middle one loose first, ribs 5 to 8 second.
            float lean=(i-4)*17.5f,len=2.3f-.06f*off,launch=first-flight+(i>4?.2f:0);
            var rib=s.Hub($"Rib {i}",root);
            rib.Hinge=SX;rib.Turn.AddRange([(0,0),(.1f+.035f*off,0),(.3f+.035f*off,lean)]);
            rib.StartAt=.02f*off;
            On(s.Limb($"Spar {i}",root,root+SZ*len,.13f,jade,Surface.Runestone),rib);
            On(K9Card(s,$"Membrane {i}",root+SZ*.3f,.62f,len-.45f,straw,Surface.Ivory,new(0,0,90)),rib);
            var tip=On(s.Limb($"Spike {i}",root+SZ*len,root+SZ*(len+.62f),.17f,leaf,Surface.Ivory,kind:Shape.Cone),rib);
            tip.Segments=6;tip.EndAtDuration=true;tip.Duration=launch-tip.StartAt;tip.FadeOut=0;
            On(s.Ovoid($"Knot {i}",root+SZ*len,SZ,.2f,.2f,straw,Surface.Ivory),rib).Lavish=true;
        }
        for(int v=0;v<2;v++)
            Brief(s.Light($"Volley {v}",root+new Vector3(0,v==0?.9f:-.9f,1.7f),2.2f,light,Surface.Starburst,.8f),first-flight+.2f*v,.2f,.4f);
        s.Lasts(first+.75f);

        // The spikes fly on a stage of their own in world axes.
        var fly=c.Stage(born,Vector3.Zero);
        var across=dir.Cross(Vector3.Up);
        foreach(int m in c.Marks)
            for(int v=0;v<2;v++){
                float sign=v==0?-1:1,launch=first-flight+.2f*v;
                var from=W(seat+Vector3.Up*2.2f+across*(.9f*sign));
                var to=W(Places[m]+across*(.45f*sign)+dir*(-.2f+.3f*v))+SZ*.3f;
                var d=(to-from).Normalized();
                var spike=fly.Limb($"Flight {m}/{v}",from,from+d*.95f,.18f,leaf,Surface.Ivory,kind:Shape.Cone);
                spike.Segments=6;
                spike.Path.AddRange([from,from.Lerp(to,.5f)+SZ*.7f,to-d*.95f]);spike.PathAt.AddRange([0,flight*.5f,flight]);
                spike.StartAt=launch;spike.Duration=flight;spike.EndAtDuration=true;spike.FadeOut=0;
                var trail=fly.Streak($"Trail {m}/{v}",from,from+d*1.6f,.3f,light,.7f);
                trail.Path.AddRange(spike.Path);trail.PathAt.AddRange(spike.PathAt);
                trail.StartAt=launch;trail.Duration=flight;trail.EndAtDuration=true;trail.FadeOut=0;trail.Lavish=true;
            }
        fly.Lasts(first+.5f);
        foreach(int m in c.Marks){
            var stuck=c.Stage(hit,Places[m],Heading(dir));
            Brief(stuck.Floor("Leaf scar",new(0,0,.08f),2.4f,leaf*.7f,Surface.Fracture,.7f),0,.8f);
            for(int v=0;v<2;v++){
                float y=v==0?.45f:-.45f;
                var foot=new Vector3(-.2f+.3f*v,y,-.15f);
                var spike=stuck.Limb($"Stuck {v}",foot+new Vector3(-.45f,0,1),foot,.2f,leaf,Surface.Ivory,kind:Shape.Cone);
                spike.Segments=6;spike.StartAt=.2f*v;
                spike.Animate=(p,since)=>p.Node.Basis=p.Node.Basis*new Basis(SY,.1f*MathF.Sin(since*55)*MathF.Exp(-since*5));
                Brief(stuck.Light($"Strike {v}",new(0,y*.5f,.9f),2,light,Surface.Starburst,.9f),.2f*v-.02f,.22f,.3f);
                Brief(stuck.Floor($"Ring {v}",foot with{Z=.1f},2.2f,v==0?main:light,Surface.Wave,.8f),.2f*v,.4f,.25f).Lavish=v==1;
            }
            stuck.Lasts(.9f);
        }
        Quake(c,hit+.2f,.05f,.18f);
        return born+first-flight-.08f;
    }

    // ── Sunscale Raptor · Jawbreaker · fossil maw ────────────────────────────
    // Two halves of a stone fossil maw break up through the ground around the
    // target. The upper half drops on its hinge, the stone teeth meet and the
    // floor cracks, then both halves sink.
    float F21Jawbreaker(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.6f,.5f,.34f),shade=Rgb(.42f,.34f,.24f),lichen=Rgb(.42f,.55f,.25f),rust=Rgb(.55f,.22f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),shut=hit-born;
        foreach(int m in c.Marks){
            float size=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)/1.6f,1,1.5f);
            var s=c.Stage(born,Places[m],Heading(c.Line),size);
            Ground(s,Vector3.Zero,4.2f,main,light,false,shut+1.05f);
            var rise=K9Rise(s,"Rise",Vector3.Zero,2.4f,.03f,.2f,shut+.5f,.34f);
            Piece R(Piece p)=>On(p,rise);
            // The upper jaw hinges at the back, beyond the target, and gapes toward the attacker.
            var upper=R(s.Hub("Upper jaw",new(1.4f,0,.5f)));
            upper.Hinge=SY;upper.Turn.AddRange([(0,62),(shut-.12f,62),(shut,0),(shut+.06f,6),(shut+.14f,0)]);
            Piece U(Piece p)=>On(p,upper);
            for(int side=-1;side<=1;side+=2){
                var back=new Vector3(1.4f,side*.5f,.2f);
                var front=new Vector3(-1.3f,side*.8f,.22f);
                R(s.Limb($"Jaw rail {side}",back,front,.44f,shade,Surface.Masonry));
                U(s.Limb($"Brow rail {side}",back+SZ*.75f,front+SZ*.7f,.4f,shade,Surface.Masonry));
                for(int i=0;i<5;i++){
                    var at=back.Lerp(front,.25f+.17f*i);
                    var low=R(s.Limb($"Low tooth {side}/{i}",at+SZ*.15f,at+SZ*(.57f+.06f*(i%2)),.24f,stone,Surface.Ivory,kind:Shape.Cone));
                    low.Segments=6;low.StartAt=.02f*i;low.Lavish=i%2==1;
                    var high=U(s.Limb($"High tooth {side}/{i}",at+SZ*.62f,at+SZ*(.2f-.06f*(i%2)),.24f,stone,Surface.Ivory,kind:Shape.Cone));
                    high.Segments=6;high.StartAt=.02f*i;high.Lavish=i%2==0;
                }
                U(s.Ovoid($"Socket {side}",new(.45f,side*.62f,1.42f),SY,.42f,.3f,Rgb(.1f,.08f,.07f),Surface.Runestone));
                U(s.Light($"Ember eye {side}",new(.45f,side*.76f,1.42f),.5f,rust,Surface.Spark,.9f)).StartAt=.25f;
                U(s.Ovoid($"Lichen {side}",new(.9f-.5f*side,side*.45f,1.78f),SZ,.6f,.2f,lichen,Surface.Bark));
            }
            R(s.Limb("Chin",new(-1.3f,-.8f,.22f),new(-1.3f,.8f,.22f),.46f,shade,Surface.Masonry));
            for(int i=0;i<3;i++)
                R(s.Add($"Vertebra {i}",Shape.BevelBlock,new(1.9f+.5f*i,0,.25f-.08f*i),.42f,.5f-.06f*i,stone,Surface.Masonry)).StartAt=.03f*i;
            U(s.Ovoid("Cranium",new(.75f,0,1.3f),SX,1.5f,1.7f,stone,Surface.Masonry));
            U(s.Ovoid("Snout",new(-.55f,0,1.12f),SX,1.15f,1.9f,stone,Surface.Masonry));
            U(s.Ovoid("Lichen crown",new(.3f,.1f,1.96f),SZ,.7f,.22f,lichen,Surface.Bark));
            U(s.Ovoid("Rust seam",new(-.3f,0,1.6f),SX,.3f,1.5f,rust,Surface.Plasma));
            R(s.Ovoid("Gullet",new(.4f,0,.55f),SX,.8f,1.6f,rust,Surface.Plasma,.4f));
            Brief(s.Light("Crunch",new(-.3f,0,.9f),4.2f,light,Surface.Starburst,1),shut-.02f,.3f,.3f);
            Brief(s.Floor("Crack",new(0,0,.1f),5,light,Surface.Fracture,1),shut,.7f,.5f);
            Brief(s.Floor("Shock",new(0,0,.14f),5.6f,main,Surface.Wave,.9f),shut,.5f,.15f);
            for(int i=0;i<8;i++){
                float a=i*2.399963f,far=1.5f+.4f*(i%3);
                var chip=s.Add($"Chip {i}",Shape.BevelBlock,default,.26f,.2f,i%3==0?lichen:stone,Surface.Masonry,new(i*40,25,i*70));
                Arc(chip,new(-.6f,0,.7f),new(far*MathF.Cos(a),far*MathF.Sin(a),.1f),.9f+.25f*(i%3),8);
                Brief(chip,shut+.01f*i,.5f);chip.SwingDegrees=300;chip.Lavish=i>4;
            }
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var dust=s.Light($"Dust {i}",new(1.6f*MathF.Cos(a),1.6f*MathF.Sin(a),.4f),2.2f,Rgb(.5f,.45f,.38f),Surface.Smoke,.5f);
                Brief(dust,shut+.03f*i,.9f,.5f);dust.Travel=SZ*.9f;dust.Lavish=i%2==1;
            }
            s.Lasts(shut+1.05f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,30,true);
        Quake(c,born+.03f,.07f,.3f);
        return hit;
    }

    // ── Sunscale Raptor · Dust Sprint · obsidian raptors (Dark) ──────────────
    // Two raptors of obsidian blades with fel-green eyes rise from the dust and
    // circle the target. One tears a plate away, then both cross through it, one
    // after the other, and break into shards.
    float F21DustSprint(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color glass=Rgb(.1f,.08f,.13f),edge=Rgb(.22f,.16f,.3f),wine=Rgb(.5f,.08f,.2f),fel=Rgb(.45f,1,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),grab=hit-born,tear=grab-.3f;
        const float lane=1.9f,turn=5.2f;
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)/1.7f,1,1.4f);
            var s=c.Stage(born,Places[m],Heading(c.Line),girth);
            F21Stain(s,new(0,0,.05f),5,.6f);
            var haze=s.Floor("Dust ring",new(0,0,.08f),4.6f,wine*.6f,Surface.Accretion,.5f);
            haze.FadeIn=.15f;haze.SpinDegreesPerSecond=-120;
            for(int i=0;i<2;i++){
                float a0=i*MathF.PI+.6f,cross=grab+.2f*i,begin=cross-.13f,end=cross+.13f;
                var from=new Vector3(lane*MathF.Cos(a0+turn*begin),lane*MathF.Sin(a0+turn*begin),0);
                float lunge=MathF.Atan2(-from.Y,-from.X);
                var hub=s.Hub($"Raptor {i}",default);
                // Round the target on a circle, then straight through it.
                hub.Animate=(p,since)=>{
                    if(since<begin){
                        float a=a0+turn*since;
                        p.Node.Position=new Vector3(lane*MathF.Cos(a),lane*MathF.Sin(a),
                            -1.5f*(1-Mathf.SmoothStep(0,.2f,since))+.07f*MathF.Abs(MathF.Sin(since*18)));
                        p.Node.Basis=new Basis(SZ,a+MathF.PI*.5f);
                    }else{
                        float u=Math.Clamp((since-begin)/(end-begin),0,1);
                        p.Node.Position=from.Lerp(-from,u)+SZ*(.25f*MathF.Sin(u*MathF.PI));
                        p.Node.Basis=new Basis(SZ,lunge);
                    }
                };
                Piece B(Piece p){On(p,hub);p.EndAtDuration=true;p.Duration=end+.02f;p.FadeOut=0;return p;}
                B(s.Add($"Body {i}",Shape.FacetedBlade,new(-.05f,0,.95f),.5f,1.5f,glass,Surface.Runestone,Aim(new Vector3(1,0,.12f))));
                B(s.Add($"Neck {i}",Shape.FacetedBlade,new(.72f,0,1.3f),.3f,.9f,edge,Surface.Runestone,Aim(new Vector3(.7f,0,.7f))));
                B(s.Add($"Head {i}",Shape.FacetedBlade,new(1.18f,0,1.62f),.34f,.8f,glass,Surface.Runestone,Aim(new Vector3(1,0,-.15f))));
                B(s.Add($"Jaw {i}",Shape.FacetedBlade,new(1.2f,0,1.45f),.16f,.6f,edge,Surface.Runestone,Aim(new Vector3(1,0,-.4f))));
                B(s.Add($"Tail {i}",Shape.FacetedBlade,new(-1.1f,0,1.05f),.3f,1.5f,edge,Surface.Runestone,Aim(new Vector3(-1,0,.1f))));
                B(s.Add($"Crest {i}",Shape.FacetedBlade,new(.95f,0,1.95f),.2f,.6f,wine,Surface.Plasma,Aim(new Vector3(-.6f,0,.8f))));
                for(int k=0;k<3;k++)
                    B(s.Add($"Back fin {i}/{k}",Shape.FacetedBlade,new(.3f-.4f*k,0,1.32f),.16f,.42f,wine,Surface.Plasma,Aim(new Vector3(-.4f,0,1)))).Lavish=k==1;
                for(int side=-1;side<=1;side+=2){
                    var hip=new Vector3(-.15f,side*.16f,.85f);
                    var knee=hip+new Vector3(.3f,0,-.4f);
                    var ankle=knee+new Vector3(-.25f,0,-.3f);
                    B(s.Limb($"Thigh {i}/{side}",hip,knee,.22f,glass,Surface.Runestone,kind:Shape.Cone));
                    B(s.Limb($"Shin {i}/{side}",knee,ankle,.12f,edge,Surface.Runestone));
                    B(s.Limb($"Claw {i}/{side}",ankle,ankle+new Vector3(.34f,0,-.12f),.14f,wine,Surface.Plasma,kind:Shape.Cone));
                    B(s.Light($"Eye {i}/{side}",new(1.3f,side*.1f,1.68f),.36f,fel,Surface.Spark,1));
                    B(s.Limb($"Arm {i}/{side}",new(.5f,side*.14f,1),new(.8f,side*.14f,.78f),.1f,edge,Surface.Runestone,kind:Shape.Cone)).Lavish=true;
                }
                B(s.Streak($"Eye trail {i}",new(.3f,0,1.7f),new(1.3f,0,1.68f),.2f,fel,.8f));
                var den=new Vector3(lane*MathF.Cos(a0),lane*MathF.Sin(a0),.4f);
                var puff=s.Light($"Dust {i}",den,2,Rgb(.3f,.24f,.3f),Surface.Smoke,.5f);
                puff.Blend=Blend.Alpha;Brief(puff,0,.6f,.5f);puff.Travel=SZ*.7f;
                Brief(s.Streak($"Cross {i}",from+SZ*1.1f,-from+SZ*1.1f,.9f,i==0?light:fel,.9f),cross-.05f,.26f,.5f);
                Brief(s.Light($"Strike {i}",new(0,0,1.1f),2.6f,light,Surface.Starburst,.95f),cross-.02f,.22f,.3f);
                Brief(s.Floor($"Ring {i}",new(0,0,.12f),3.4f,main,Surface.Wave,.8f),cross,.4f,.2f).Lavish=i==1;
                for(int k=0;k<6;k++){
                    float a=lunge+(k-2.5f)*.45f;
                    var shard=s.Add($"Shard {i}/{k}",Shape.FacetedBlade,default,.16f,.5f+.1f*(k%3),k%3==0?wine:glass,Surface.Runestone,new(k*40,30,k*75));
                    var at=-from+SZ;
                    Arc(shard,at,at+new Vector3(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),-.9f),.6f+.2f*(k%3),8);
                    Brief(shard,end,.5f);shard.SwingDegrees=380;shard.Lavish=k%2==1;
                }
            }
            // The first pass strips a plate off the target.
            var chest=new Vector3(0,0,1.05f);
            var plate=s.Add("Plate",Shape.BevelBlock,chest,.14f,.6f,wine,Surface.Bronze,new(0,20,0));
            Arc(plate,chest-SX*.3f,new Vector3(-1.6f,1.3f,.1f),1.3f,8);
            Brief(plate,tear,.5f);plate.SwingDegrees=420;
            Brief(s.Light("Tear",chest,2.2f,fel,Surface.Starburst,.9f),tear-.02f,.2f,.3f);
            Brief(s.Streak("Rake",new(.9f,-.9f,1.3f),new(-.6f,.6f,.9f),.6f,light,.85f),tear-.03f,.22f,.5f);
            s.Lasts(grab+.95f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.5f,0,.7f,26);
        Quake(c,hit+.2f,.08f,.2f);
        return hit;
    }

    // ── Defias Bandit · Gut Stab · fanned dagger ─────────────────────────────
    // The dagger splits into three stacked blades that fan open on the hilt. One
    // sweep leaves three close cuts and the blades snap back into one.
    float F22GutStab(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color steel=Rgb(.45f,.55f,.72f),sash=Rgb(.7f,.1f,.12f),brass=Rgb(.75f,.58f,.22f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.4f),cut=hit-born;
        foreach(int m in c.Marks){
            float tall=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.58f,.8f,1.4f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            F21Stain(s,new(0,0,.05f),2.2f,.5f);
            var rest=new Vector3(-.95f,0,tall);
            var hilt=s.Hub("Hilt",rest);
            hilt.Path.AddRange([rest+new Vector3(-.7f,.5f,.25f),rest+new Vector3(-.55f,.45f,.3f),rest+new Vector3(.2f,-.2f,-.05f),rest+new Vector3(.05f,-.3f,0)]);
            hilt.PathAt.AddRange([0,cut-.12f,cut+.02f,cut+.2f]);
            hilt.GrowFrom=.4f;hilt.Duration=.12f;
            Piece H(Piece p)=>On(p,hilt);
            H(s.Limb("Grip",rest-SX*.34f,rest,.13f,sash,Surface.Bark));
            H(s.Ovoid("Pommel",rest-SX*.38f,SX,.2f,.2f,brass,Surface.Bronze));
            H(s.Limb("Guard",rest-SZ*.22f,rest+SZ*.22f,.1f,brass,Surface.Bronze));
            H(s.Streak("Sash",rest+new Vector3(-1,0,.25f),rest-SX*.3f,.3f,sash,.8f));
            for(int i=-1;i<=1;i++){
                var fan=H(s.Hub($"Fan {i}",rest));
                fan.Hinge=SY;fan.Turn.AddRange([(0,0),(cut-.2f,0),(cut-.1f,-i*24),(cut+.12f,-i*24),(cut+.22f,0)]);
                On(s.Add($"Blade {i}",Shape.FacetedBlade,rest+SX*.62f,.24f,1.15f,steel,Surface.Runestone,Aim(SX)),fan);
                On(s.Add($"Edge {i}",Shape.FacetedBlade,rest+SX*.62f,.3f,1.2f,light,Surface.Plasma,Aim(SX),.3f),fan).StartAt=cut-.2f;
                Brief(s.Streak($"Cut {i}",new(-.5f,.5f,tall+.28f*i+.2f),new(.5f,-.5f,tall+.28f*i-.15f),.42f,i==0?light:main,.95f),cut-.03f+.015f*(i+1),.26f,.5f);
            }
            Brief(s.Light("Stab",new(0,0,tall),2.2f,light,Surface.Starburst,.95f),cut-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.1f),2.6f,main,Surface.Wave,.8f),cut,.4f,.25f);
            s.Lasts(cut+.45f);
        }
        return hit;
    }

    // ── Defias Bandit · Blackjack · leather blackjack ────────────────────────
    // A weighted leather cosh swings down on its strap from above the target.
    // Its seam splits on the blow and lead shot scatters across the floor.
    float F22Blackjack(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color tan=Rgb(.6f,.42f,.24f),teal=Rgb(.15f,.6f,.6f),crimson=Rgb(.75f,.08f,.15f),lead=Rgb(.34f,.37f,.44f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.5f),blow=hit-born;
        const float strap=.8f;
        foreach(int m in c.Marks){
            float head=Math.Clamp(bodies.GetValueOrDefault(m,1.7f),1.2f,2.6f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            F21Stain(s,new(0,0,.05f),2.6f,.5f);
            // It hangs from a point just over the target, low enough to stay in the frame, and starts level on
            // the attacker's side. The target's shoulder stops it short, so the cosh lands under the name plate.
            var pivot=new Vector3(.1f,-.3f,Math.Min(head+1.05f,2.8f));
            var swing=s.Hub("Swing",pivot);
            swing.Hinge=SY;swing.Turn.AddRange([(0,84),(blow-.16f,84),(blow,20),(blow+.07f,32),(blow+.3f,24)]);
            swing.GrowFrom=.3f;swing.Duration=.14f;
            Piece S(Piece p)=>On(p,swing);
            var loop=S(s.Add("Wrist loop",Shape.Torus,pivot,.4f,.4f,teal,Surface.Bronze,new(90,0,0)));
            loop.Thickness=.2f;loop.Segments=14;
            S(s.Limb("Strap",pivot,pivot-SZ*strap,.13f,teal,Surface.Bark));
            var neck=pivot-SZ*strap;
            S(s.Limb("Neck",neck,neck-SZ*.3f,.22f,tan,Surface.Ivory));
            S(s.Ovoid("Cosh",neck-SZ*.75f,SZ,.62f,1.05f,tan,Surface.Ivory));
            for(int i=0;i<3;i++){
                var stitch=S(s.Add($"Stitch {i}",Shape.Torus,neck-SZ*(.45f+.3f*i),.5f+.1f*(1-Math.Abs(i-1)),.5f,crimson,Surface.Bronze));
                stitch.Thickness=.1f;stitch.Segments=16;stitch.StartAt=.03f*i;
            }
            S(s.Ovoid("Cap",neck-SZ*1.24f,SZ,.36f,.2f,crimson,Surface.Bronze));
            S(s.Streak("Split seam",neck-SZ*.35f-SX*.32f,neck-SZ*1.15f-SX*.32f,.26f,crimson,.95f)).StartAt=blow;
            // Where the cosh meets the shoulder at the end of its swing.
            var burst=pivot+new Vector3(-.4f,0,-1.42f);
            for(int i=0;i<10;i++){
                float a=i*2.399963f,far=.9f+.35f*(i%4);
                var shot=s.Add($"Shot {i}",Shape.Sphere,default,.18f,.18f,lead,Surface.Bronze);
                Arc(shot,burst,new Vector3(far*MathF.Cos(a),far*MathF.Sin(a),.07f),.5f+.2f*(i%3),8);
                Brief(shot,blow+.01f*i,.5f+.05f*(i%3));shot.FadeOut=.1f;shot.Lavish=i%2==1;
            }
            Brief(s.Light("Thump",burst,2.8f,light,Surface.Starburst,.95f),blow-.02f,.24f,.3f);
            Brief(s.Floor("Ring",new(0,0,.1f),3.2f,main,Surface.Wave,.85f),blow,.45f,.2f);
            Brief(s.Streak("Swing trail",pivot+new Vector3(-1.5f,0,-.15f),pivot+new Vector3(-.55f,0,-1.35f),.8f,light,.7f),blow-.12f,.2f,.5f).Lavish=true;
            var dust=s.Light("Dust",new(0,0,.4f),2,Rgb(.5f,.45f,.4f),Surface.Smoke,.45f);
            Brief(dust,blow+.03f,.6f,.5f);dust.Travel=SZ*.6f;dust.Lavish=true;
            s.Lasts(blow+.7f);
        }
        return hit;
    }

    // ── Defias Bandit · Pickpocket · drawstring purse ────────────────────────
    // A fat velvet purse hangs at the target's belt. A hooked line whips out from
    // the bandit, snags it and yanks it back, spilling coins all the way.
    float F22Pickpocket(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color velvet=Rgb(.42f,.16f,.55f),teal=Rgb(.15f,.6f,.6f),brass=Rgb(.75f,.58f,.22f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.8f),snag=hit-born;
        const float haul=.34f;
        c.Beats(formed:born+.3f,act:hit-.16f,settle:hit+haul,end:hit+.95f);
        var dir=K9Dir(c);
        var s=c.Stage(born,Vector3.Zero);
        var hand=W(c.Source+dir*.6f)+SZ*1.25f;
        foreach(int m in c.Marks){
            float waist=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.5f,.7f,1.3f);
            var belt=W(Places[m]-dir*.5f)+SZ*waist;
            var pull=(hand-belt).Normalized();
            var purse=s.Hub($"Purse {m}",belt);
            purse.Path.AddRange([belt,belt,belt+pull*.25f+SZ*.3f,hand]);purse.PathAt.AddRange([0,snag,snag+.06f,snag+haul]);
            purse.GrowFrom=.15f;purse.Duration=.22f;
            Piece P(Piece p,float start=0){On(p,purse);p.StartAt=start;p.EndAtDuration=true;p.Duration=snag+haul+.03f-start;p.FadeOut=0;return p;}
            P(s.Ovoid($"Bag {m}",belt-SZ*.2f,SZ,.62f,.66f,velvet,Surface.Ivory));
            P(s.Limb($"Gather {m}",belt+SZ*.05f,belt+SZ*.3f,.3f,velvet,Surface.Ivory,kind:Shape.Cone));
            var cord=P(s.Add($"Drawstring {m}",Shape.Torus,belt+SZ*.1f,.34f,.34f,teal,Surface.Bronze));
            cord.Thickness=.18f;cord.Segments=14;
            P(s.Ovoid($"Clasp {m}",belt+SZ*.1f+pull*.17f,SZ,.12f,.12f,Gold,Surface.Mint));
            for(int i=0;i<3;i++)
                P(s.Ovoid($"Bulge {m}/{i}",belt+new Vector3(.2f*MathF.Cos(i*2.1f),.2f*MathF.Sin(i*2.1f),-.3f+.08f*i),SZ,.24f,.2f,velvet*.8f,Surface.Ivory),.04f*i);
            P(s.Add($"Lining {m}",Shape.Disc,belt+SZ*.32f,.3f,.3f,teal,Surface.Stud,new(90,0,0),.9f),snag);
            // The line whips out, then tows the purse home.
            Brief(s.Streak($"Line {m}",hand,belt,.12f,brass,.9f),snag-.14f,.2f,.2f);
            P(s.Streak($"Tow {m}",belt+pull*1.5f,belt+pull*.15f,.1f,brass,.85f),snag);
            P(s.Limb($"Hook {m}",belt+pull*.3f+SZ*.12f,belt+pull*.12f+SZ*.02f,.1f,brass,Surface.Bronze,kind:Shape.Cone),snag-.03f);
            Brief(s.Light($"Snag {m}",belt,1.8f,light,Surface.Starburst,.9f),snag-.02f,.22f,.3f);
            Brief(s.Floor($"Ring {m}",W(Places[m])+SZ*.1f,2.8f,main,Surface.Wave,.8f),snag,.42f,.25f);
            for(int i=0;i<10;i++){
                float u=(i+.5f)/10;
                var at=belt.Lerp(hand,u)+SZ*.1f;
                var coin=s.Add($"Coin {m}/{i}",Shape.Cylinder,default,.2f,.04f,Gold,Surface.Mint,new(0,0,i*47));
                coin.Segments=12;
                Arc(coin,at,new Vector3(at.X+.3f*MathF.Cos(i*2.4f),at.Y+.3f*MathF.Sin(i*2.4f),belt.Z-waist+.05f),.35f,8);
                Brief(coin,snag+.06f+(haul-.06f)*u,.42f);coin.FadeOut=.08f;coin.SwingDegrees=(i%2==0?1:-1)*540;coin.Lavish=i%2==1;
            }
        }
        Brief(s.Light("Catch",hand,1.4f,Gold,Surface.Starburst,.8f),snag+haul-.02f,.22f,.3f);
        s.Lasts(snag+haul+.6f);
        return born+snag-.2f;
    }

    // ── Defias Bandit · Shiv · bottle-glass shivs (Wind) ─────────────────────
    // Two shivs of jade bottle glass bound in straw. The first is driven in and
    // left standing, the second follows beside it, and a leaf-green stain spreads.
    float F22Shiv(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color jade=Rgb(.1f,.6f,.5f),straw=Rgb(.78f,.68f,.35f),leaf=Rgb(.4f,.75f,.2f),sheen=Rgb(.45f,.9f,.75f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.35f),first=hit-born;
        // Screen right and toward the camera, in stage axes. The shivs are as long as the target is tall and
        // stand out of it to either side in plain view: clear of the bandit, of the body and of the name plate.
        var dir=K9Dir(c);
        Vector3 right=new(dir.X,dir.Z,0),near=new(dir.Z,-dir.X,0);
        float lead=dir.X>0?-1:1;
        foreach(int m in c.Marks){
            float chest=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.6f,.8f,1.5f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            F21Stain(s,new(0,0,.05f),2.4f,.5f);
            for(int i=0;i<2;i++){
                // The first goes in from the bandit's side, the second from the other.
                float side=i==0?lead:-lead,stab=first+.2f*i;
                var aim=-(right*(side*1.25f)+SZ+near*.3f).Normalized();
                var point=right*(side*.1f)+near*.15f+SZ*(chest-.08f*i);
                var grip=point-aim*1.85f;
                var hub=s.Hub($"Shiv {i}",grip);
                hub.Path.AddRange([grip-aim*.9f,grip-aim*.75f,grip]);hub.PathAt.AddRange([0,.1f,.2f]);
                hub.StartAt=Math.Max(0,stab-.2f);
                // It stays where it was driven and shivers.
                hub.Animate=(p,since)=>{if(since>.2f)p.Node.Basis=p.Node.Basis*new Basis(SY,.07f*MathF.Sin((since-.2f)*60)*MathF.Exp(-(since-.2f)*6));};
                Piece K(Piece p)=>On(p,hub);
                K(s.Add($"Glass {i}",Shape.FacetedBlade,grip+aim*1.25f,.5f,1.4f,jade,Surface.Runestone,Aim(aim)));
                K(s.Add($"Sheen {i}",Shape.FacetedBlade,grip+aim*1.25f,.56f,1.46f,sheen,Surface.Plasma,Aim(aim),.35f));
                K(s.Limb($"Binding {i}",grip,grip+aim*.6f,.3f,straw,Surface.Bark));
                for(int k=0;k<3;k++){
                    var wrap=K(s.Add($"Wrap {i}/{k}",Shape.Torus,grip+aim*(.1f+.2f*k),.4f,.4f,straw*.8f,Surface.Bark,Aim(aim)));
                    wrap.Thickness=.22f;wrap.Segments=10;wrap.Lavish=k==1;
                }
                K(s.Limb($"Straw end {i}",grip,grip-aim*.32f+SZ*.08f,.2f,straw,Surface.Bark,kind:Shape.Cone));
                Brief(s.Streak($"Thrust {i}",grip-aim*.9f,point,.6f,light,.85f),stab-.08f,.2f,.5f);
                Brief(s.Light($"Stab {i}",point,2.4f,i==0?light:leaf,Surface.Starburst,.95f),stab-.02f,.22f,.3f);
                Brief(s.Floor($"Ring {i}",new(0,0,.1f),2.6f,main,Surface.Wave,.8f),stab,.4f,.25f).Lavish=i==1;
            }
            var stain=s.Light("Leaf stain",near*.3f+SZ*(chest-.04f),1.3f,leaf,Surface.Smoke,.7f);
            stain.StartAt=first+.22f;stain.FadeIn=.2f;stain.GrowFrom=.3f;stain.Duration=.5f;
            var pool=s.Floor("Drip pool",near*.25f+SZ*.08f,1.6f,leaf*.7f,Surface.Stud,.55f);
            pool.StartAt=first+.3f;pool.FadeIn=.2f;pool.GrowFrom=.3f;pool.Duration=.5f;
            for(int k=0;k<4;k++){
                var drip=s.Add($"Drip {k}",Shape.Sphere,near*.3f+right*(.09f*(k-1.5f))+SZ*(chest-.1f),.16f,.24f,leaf,Surface.Plasma,default,.9f);
                Brief(drip,first+.26f+.09f*k,.34f);drip.Travel=-SZ*(chest-.15f);drip.Lavish=k>1;
            }
            s.Lasts(first+1);
        }
        Quake(c,hit+.2f,.05f,.18f);
        return hit;
    }

    // ── Defias Bandit · Backstab · smuggler's hatch ──────────────────────────
    // A plank hatch flips open in the floor behind the target. A grapnel on a
    // rope shoots out and tears the target's guard plate away, then two dagger
    // arms stab up from the hatch in turn before it slams shut.
    float F22Backstab(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color oak=Rgb(.45f,.36f,.25f),dark=Rgb(.28f,.22f,.16f),iron=Rgb(.35f,.42f,.58f),sash=Rgb(.7f,.1f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),stab=hit-born,tear=stab-.32f,slam=stab+.48f;
        foreach(int m in c.Marks){
            float chest=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.6f,.8f,1.5f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            var well=new Vector3(1.5f,0,0);
            var pit=s.Floor("Cellar dark",well+SZ*.05f,2.3f,Rgb(.01f,.01f,.02f),Surface.Veil,.9f);
            pit.Blend=Blend.Alpha;pit.FadeIn=.1f;
            var cellar=s.Floor("Cellar light",well+SZ*.06f,2,main*.6f,Surface.Stud,.4f);
            Brief(cellar,.12f,slam-.12f);cellar.FadeIn=.15f;
            for(int i=0;i<4;i++){
                bool along=i<2;
                float sign=i%2==0?-1:1;
                var at=well+(along?new Vector3(0,sign*.82f,.09f):new Vector3(sign*.82f,0,.09f));
                var curb=s.Add($"Curb {i}",Shape.BevelBlock,at,1.85f,.2f,dark,Surface.Bark,new Vector3(0,0,along?0:90));
                curb.StartAt=.02f*i;curb.GrowFrom=.3f;curb.Duration=.12f;
            }
            // The lid hinges on its far edge and stands open while the cellar works.
            var hingeAt=well+new Vector3(.75f,0,.14f);
            var lid=s.Hub("Lid",hingeAt);
            lid.Hinge=SY;lid.Turn.AddRange([(0,0),(.1f,0),(.26f,108),(slam-.1f,108),(slam,0)]);
            for(int i=0;i<4;i++)
                On(s.Add($"Plank {i}",Shape.BevelBlock,hingeAt+new Vector3(-.75f,-.54f+.36f*i,0),1.5f,.33f,i%2==0?oak:oak*.85f,Surface.Bark),lid).StartAt=.02f*i;
            for(int i=0;i<2;i++)
                On(s.Add($"Strap {i}",Shape.BevelBlock,hingeAt+new Vector3(-.3f-.9f*i,0,.19f),1.5f,.1f,iron,Surface.Bronze,new(0,0,90)),lid);
            var ring=On(s.Add("Pull ring",Shape.Torus,hingeAt+new Vector3(-1.2f,0,.24f),.34f,.34f,iron,Surface.Bronze),lid);
            ring.Thickness=.18f;ring.Segments=14;
            On(s.Add("Red rag",Shape.BevelBlock,hingeAt+new Vector3(-1.2f,.3f,.2f),.3f,.1f,sash,Surface.Ivory,new(0,0,40)),lid);

            // The grapnel leaves the hatch, bites the plate and hauls it into the dark.
            var mouth=well+SZ*.2f;
            var plateAt=new Vector3(.25f,0,chest);
            var back=(mouth-plateAt).Normalized();
            var grapnel=s.Hub("Grapnel",mouth);
            grapnel.Path.AddRange([mouth,plateAt,plateAt,mouth-SZ*.4f]);grapnel.PathAt.AddRange([0,.08f,.13f,.3f]);
            grapnel.StartAt=tear-.08f;
            Piece G(Piece p){On(p,grapnel);p.EndAtDuration=true;p.Duration=.32f;p.FadeOut=0;return p;}
            G(s.Limb("Shank",mouth+back*.05f,mouth-back*.4f,.1f,iron,Surface.Bronze));
            for(int k=0;k<3;k++){
                float a=k*MathF.Tau/3;
                G(s.Limb($"Fluke {k}",mouth-back*.4f,mouth-back*.2f+(SZ*MathF.Cos(a)+SY*MathF.Sin(a))*.2f,.09f,iron,Surface.Bronze,kind:Shape.Cone));
            }
            G(s.Streak("Rope",mouth+back*1.4f,mouth,.1f,oak,.9f));
            var plate=s.Add("Guard plate",Shape.BevelBlock,plateAt,.12f,.55f,iron,Surface.Bronze);
            plate.Path.AddRange([plateAt,plateAt,mouth-SZ*.4f]);plate.PathAt.AddRange([0,.05f,.22f]);
            plate.StartAt=tear;plate.Duration=.24f;plate.EndAtDuration=true;plate.FadeOut=0;plate.SwingDegrees=200;
            var crest=s.Add("Plate sash",Shape.BevelBlock,plateAt-SX*.08f,.06f,.26f,sash,Surface.Ivory);
            crest.Path.AddRange(plate.Path);crest.PathAt.AddRange(plate.PathAt);
            crest.StartAt=tear;crest.Duration=.24f;crest.EndAtDuration=true;crest.FadeOut=0;crest.SwingDegrees=200;
            Brief(s.Light("Tear",plateAt,2.2f,light,Surface.Starburst,.9f),tear-.02f,.22f,.3f);
            Brief(s.Floor("Tear ring",new(0,0,.1f),2.6f,main,Surface.Wave,.7f),tear,.4f,.25f).Lavish=true;

            // Two arms with daggers come up out of the hatch, one after the other.
            for(int i=0;i<2;i++){
                float y=i==0?.32f:-.32f,when=stab+.2f*i;
                var from=well+new Vector3(-.2f,y,-.2f);
                var to=new Vector3(.15f,y*.4f,chest-.1f*i);
                float span=(to-from).Length();
                var reach=(to-from)/span;
                var arm=s.Hub($"Arm {i}",from);
                arm.Path.AddRange([from-reach*span,from-reach*(span*.8f),from,from,from-reach*span]);
                arm.PathAt.AddRange([0,.1f,.2f,.3f,.46f]);
                arm.StartAt=when-.2f;
                Piece A(Piece p){On(p,arm);p.EndAtDuration=true;p.Duration=.48f;p.FadeOut=0;return p;}
                A(s.Limb($"Sleeve {i}",from,from+reach*(span-.75f),.3f,sash,Surface.Ivory));
                A(s.Ovoid($"Fist {i}",from+reach*(span-.7f),reach,.3f,.34f,dark,Surface.Bark));
                A(s.Limb($"Crossguard {i}",from+reach*(span-.55f)-SY*.2f,from+reach*(span-.55f)+SY*.2f,.08f,iron,Surface.Bronze));
                A(s.Add($"Dagger {i}",Shape.FacetedBlade,from+reach*(span-.25f),.2f,.6f,iron,Surface.Runestone,Aim(reach)));
                Brief(s.Light($"Stab {i}",to,2.4f,light,Surface.Starburst,.95f),when-.02f,.22f,.3f);
                Brief(s.Streak($"Thrust {i}",from,to,.5f,i==0?light:main,.85f),when-.07f,.2f,.5f);
            }
            Brief(s.Light("Slam",well+SZ*.3f,2.6f,light,Surface.Starburst,.8f),slam-.02f,.2f,.3f);
            Brief(s.Floor("Slam ring",well+SZ*.1f,3.4f,main,Surface.Wave,.8f),slam,.4f,.3f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.8f;
                var dust=s.Light($"Dust {i}",well+new Vector3(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.3f),1.6f,Rgb(.5f,.45f,.4f),Surface.Smoke,.45f);
                Brief(dust,slam+.02f*i,.5f,.5f);dust.Travel=SZ*.6f;dust.Lavish=i%2==1;
            }
            s.Lasts(slam+.45f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.5f,0,.7f,24);
        Quake(c,hit+.2f,.08f,.2f);Quake(c,born+slam,.05f,.15f);
        return hit;
    }

    // ── Defias Bandit · Cutlass Fall · hoisted cutlass (Dark) ────────────────
    // A timber hoist arm swings out over the target with a giant obsidian cutlass
    // hanging point-down from its pulley. The rope is cut, and the blade drops
    // and stands quivering in a wine-dark split.
    float F22CutlassFall(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color glass=Rgb(.1f,.08f,.13f),timber=Rgb(.2f,.13f,.15f),wine=Rgb(.5f,.08f,.2f),fel=Rgb(.45f,1,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),land=hit-born,cutAt=land-.13f;
        // The whole hoist is three units tall so its arm and pulley stay under the top edge. It stands on the
        // right of the line, which is the side with room over it in the frame, and hangs the blade beside the target.
        const float blade=1.55f,top=3f;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            var foot=new Vector3(-.3f,-1.9f,0);
            Ground(s,foot,2,main,light,false,land+1.1f);
            F21Stain(s,new(0,0,.05f),2.6f,.5f);
            var rise=K9Rise(s,"Rise",foot,top+.6f,.02f,.2f,land+.55f,.35f);
            Piece R(Piece p)=>On(p,rise);
            R(s.Limb("Post",foot-SZ*.2f,foot+SZ*top,.3f,timber,Surface.Bark));
            R(s.Add("Footing",Shape.BevelBlock,foot+SZ*.15f,.7f,.5f,timber*.8f,Surface.Bark));
            for(int i=0;i<3;i++){
                var hoop=R(s.Add($"Hoop {i}",Shape.Torus,foot+SZ*(.8f+top*.3f*i),.38f,.38f,wine,Surface.Bronze));
                hoop.Thickness=.16f;hoop.Segments=12;hoop.StartAt=.03f*i;
            }
            // The jib turns about the post until its end hangs just beside the target.
            var mast=foot+SZ*top;
            var over=new Vector3(-.15f,-.7f,top);
            var along=(over-mast).Normalized();
            var jib=R(s.Hub("Jib",mast));
            jib.Hinge=SZ;jib.Turn.AddRange([(0,95),(.2f,95),(.48f,-6),(.56f,0)]);
            Piece J(Piece p)=>On(p,jib);
            J(s.Limb("Jib arm",mast-along*.5f,over+along*.15f,.22f,timber,Surface.Bark));
            J(s.Limb("Brace",foot+SZ*(top-1.1f),mast.Lerp(over,.6f),.14f,timber*.8f,Surface.Bark));
            var wheel=J(s.Add("Pulley",Shape.Torus,over-SZ*.22f,.44f,.44f,wine,Surface.Bronze,new(90,0,0)));
            wheel.Thickness=.3f;wheel.Segments=14;
            var hang=over-SZ*.55f;
            var rope=J(s.Limb("Rope",over-SZ*.3f,hang,.1f,wine*.8f,Surface.Bark));
            rope.EndAtDuration=true;rope.Duration=cutAt;rope.FadeOut=0;
            J(s.Limb("Frayed end",over-SZ*.3f,over-SZ*.5f,.07f,wine*.8f,Surface.Bark)).StartAt=cutAt;
            // The cutlass hangs by its pommel, drops when the rope goes and stands in the floor.
            var sword=J(s.Hub("Cutlass",hang));
            var stuck=hang with{Z=blade+.45f-.45f};
            sword.Path.AddRange([hang,hang,stuck,stuck]);sword.PathAt.AddRange([0,cutAt,land,land+.2f]);
            sword.Animate=(p,since)=>{if(since>land)p.Node.Basis=p.Node.Basis*new Basis(SX,.06f*MathF.Sin((since-land)*58)*MathF.Exp(-(since-land)*5));};
            Piece K(Piece p)=>On(p,sword);
            K(s.Ovoid("Pommel",hang,SZ,.24f,.24f,wine,Surface.Bronze));
            K(s.Limb("Grip",hang,hang-SZ*.4f,.14f,timber,Surface.Bark));
            K(s.Limb("Knuckle bow",hang-SZ*.05f+SX*.2f,hang-SZ*.42f+SX*.22f,.07f,wine,Surface.Bronze));
            K(s.Ovoid("Shell guard",hang-SZ*.42f,SZ,.6f,.16f,wine,Surface.Bronze));
            K(s.Add("Blade",Shape.FacetedBlade,hang-SZ*(.45f+blade*.5f),.75f,blade,glass,Surface.Runestone,Aim(-SZ)));
            K(s.Add("Fel edge",Shape.FacetedBlade,hang-SZ*(.45f+blade*.5f),.85f,blade+.05f,fel,Surface.Plasma,Aim(-SZ),.3f));
            K(s.Light("Glint",hang-SZ*(.45f+blade),.6f,fel,Surface.Spark,.9f));
            Brief(s.Streak("Cut",over+new Vector3(-.5f,0,-.2f),over+new Vector3(.4f,0,-.6f),.4f,fel,.9f),cutAt-.03f,.18f,.5f);
            // The blade stands beside the target. The split it opens runs on under the target's feet.
            Brief(s.Streak("Drop",over with{Z=top-.6f},over with{Z=.4f},.8f,light,.7f),land-.1f,.2f,.5f).Lavish=true;
            Brief(s.Floor("Split",new(over.X,over.Y*.5f,.1f),4.4f,wine,Surface.Fracture,1),land,1,.4f);
            Brief(s.Streak("Cleft",new(over.X-.1f,over.Y-1.4f,.16f),new(over.X+.2f,1.6f,.16f),.9f,fel,.9f),land,.4f,.3f);
            Brief(s.Floor("Shock",new(0,0,.14f),5.2f,main,Surface.Wave,.9f),land,.5f,.15f);
            Brief(s.Light("Fall",over with{Z=.9f},4,light,Surface.Starburst,1),land-.02f,.3f,.3f);
            for(int i=0;i<2;i++){
                var flame=s.Light($"Fel fire {i}",new(over.X+.5f*(i*2-1),over.Y,.7f),1.5f,fel,Surface.Flame,.9f);
                Brief(flame,land+.05f*i,.8f,.5f);flame.Lavish=i==1;
            }
            for(int i=0;i<8;i++){
                float a=i*2.399963f,far=1.3f+.4f*(i%3);
                var chip=s.Add($"Chip {i}",Shape.FacetedBlade,default,.16f,.45f+.1f*(i%3),i%3==0?wine:glass,Surface.Runestone,new(i*40,30,i*75));
                Arc(chip,over with{Z=.4f},new Vector3(over.X+far*MathF.Cos(a),over.Y+far*MathF.Sin(a),.1f),.9f+.25f*(i%3),8);
                Brief(chip,land+.01f*i,.5f);chip.SwingDegrees=340;chip.Lavish=i>4;
            }
            s.Lasts(land+1.1f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,30,true);
        Quake(c,born+.03f,.05f,.25f);
        return hit;
    }

    // ── Scarlet Inquisitor · Condemn · wax seal stamp ────────────────────────
    // A brass seal stamp drops onto the target and presses once. It lifts away
    // and leaves a glowing wax seal with two ribbons.
    float F23Condemn(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color wax=Rgb(.8f,.08f,.1f),brass=Rgb(.75f,.58f,.22f),ink=Rgb(.15f,.2f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.42f),press=hit-born;
        c.Beats(formed:born+.2f,act:hit-.1f,settle:hit+.1f,end:hit+.75f);
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            float head=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)+.15f,1.2f,2.8f);
            var s=c.Stage(born,Places[m],Heading(dir));
            var face=new Vector3(0,0,head);
            var stamp=s.Hub("Stamp",face);
            stamp.Path.AddRange([face+SZ*2.4f,face+SZ*.9f,face,face+SZ*.3f,face+SZ*2.8f]);
            stamp.PathAt.AddRange([0,press-.12f,press,press+.1f,press+.38f]);
            stamp.GrowFrom=.4f;stamp.Duration=.15f;
            Piece T(Piece p){On(p,stamp);p.EndAtDuration=true;p.Duration=press+.4f;p.FadeOut=.08f;return p;}
            var die=T(s.Add("Die",Shape.Cylinder,face+SZ*.14f,.78f,.24f,brass,Surface.Bronze));
            die.Segments=20;
            T(s.Limb("Neck",face+SZ*.24f,face+SZ*.5f,.34f,brass,Surface.Bronze));
            T(s.Limb("Handle",face+SZ*.48f,face+SZ*1.15f,.2f,ink,Surface.Bark));
            T(s.Ovoid("Knob",face+SZ*1.22f,SZ,.36f,.3f,brass,Surface.Bronze));
            var collar=T(s.Add("Collar",Shape.Torus,face+SZ*.5f,.34f,.34f,ink,Surface.Bronze));
            collar.Thickness=.2f;collar.Segments=14;
            T(s.Light("Hot face",face,1,wax,Surface.Corona,.7f));
            // What it leaves: the seal lies flat over the target with two ribbons hanging from it.
            var seal=s.Add("Wax seal",Shape.Cylinder,face-SZ*.03f,.74f,.07f,wax,Surface.Plasma);
            seal.Segments=18;seal.StartAt=press;seal.GrowFrom=.7f;seal.Duration=.1f;
            s.Add("Crest",Shape.Disc,face+SZ*.02f,.6f,.6f,light,Surface.Sundial,new(90,0,0),.9f).StartAt=press;
            for(int side=-1;side<=1;side+=2){
                var ribbon=s.Add($"Ribbon {side}",Shape.Rect,face+new Vector3(-.12f,side*.2f,-.36f),.2f,.62f,ink,Surface.Plain,new(0,0,90+side*12));
                ribbon.StartAt=press+.03f;ribbon.GrowFrom=.2f;ribbon.Duration=.15f;
            }
            Brief(s.Light("Press",face,2,light,Surface.Starburst,.9f),press-.02f,.2f,.3f);
            Brief(s.Floor("Verdict",new(0,0,.09f),2.4f,main,Surface.Wave,.8f),press,.4f,.3f);
            Brief(s.Floor("Wax drip",new(0,0,.07f),1.2f,wax*.7f,Surface.Stud,.5f),press+.05f,.6f,.5f).Lavish=true;
            s.Lasts(press+.7f);
        }
        return hit-.2f;
    }

    // ── Scarlet Inquisitor · Iron Star · morning star ────────────────────────
    // A great iron morning star on a chain hangs over the enemy, drops into the
    // middle of them and buries itself. Its spikes shoot outward along the floor
    // as shards of rime, one to each foe.
    float F23IronStar(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.3f,.36f,.5f),scarlet=Rgb(.8f,.08f,.1f),brass=Rgb(.75f,.58f,.22f),rime=Rgb(.52f,.6f,.66f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),freeze=hit-born,land=freeze-.3f;
        c.Beats(formed:born+.3f,act:born+land-.12f,settle:hit+.1f,end:hit+1);
        var dir=K9Dir(c);
        var seat=K9Open(c.Centre,1.4f,-dir);
        var s=c.Stage(born,seat,Heading(dir));
        var rest=new Vector3(0,0,.5f);
        var ball=s.Hub("Star",rest);
        ball.Path.AddRange([rest+SZ*8,rest+SZ*3,rest+SZ*2.9f,rest]);ball.PathAt.AddRange([0,.26f,land-.13f,land]);
        Piece B(Piece p)=>On(p,ball);
        B(s.Add("Iron ball",Shape.Sphere,rest,1.4f,1.4f,iron,Surface.Runestone)).Segments=24;
        var band=B(s.Add("Brass band",Shape.Torus,rest,1.44f,1.44f,brass,Surface.Bronze));
        band.Thickness=.07f;band.Segments=24;
        B(s.Ovoid("Eye bolt",rest+SZ*.72f,SZ,.3f,.3f,brass,Surface.Bronze));
        B(s.Limb("Scarlet wrap",rest+SZ*.8f,rest+SZ,.24f,scarlet,Surface.Ivory));
        for(int i=0;i<10;i++){
            // A ring of five low spikes that will fly, and five raised ones that stay.
            float a=i*MathF.Tau/5+(i<5?0:.63f),lift=i<5?.12f:.75f;
            var n=new Vector3(MathF.Cos(a)*MathF.Cos(lift),MathF.Sin(a)*MathF.Cos(lift),MathF.Sin(lift));
            var spike=B(s.Limb($"Spike {i}",rest+n*.6f,rest+n*1.15f,.3f,iron,Surface.Runestone,kind:Shape.Cone));
            spike.Segments=6;
            if(i<5){spike.EndAtDuration=true;spike.Duration=land+.04f;spike.FadeOut=0;}
        }
        for(int k=0;k<6;k++){
            var at=rest+SZ*(1+.4f*k);
            var link=B(s.Add($"Link {k}",Shape.Torus,at,.36f,.36f,k%2==0?iron:brass,Surface.Bronze,new Vector3(90,0,k%2==0?0:90)));
            link.Thickness=.26f;link.Segments=12;
            // The chain goes slack and heaps round the ball once it lands.
            var heap=rest+new Vector3(.75f*MathF.Cos(k*1.3f),.75f*MathF.Sin(k*1.3f),-.36f);
            link.Path.AddRange([at,at,heap]);link.PathAt.AddRange([0,land+.02f*k,land+.2f+.03f*k]);
        }
        var tassel=B(s.Streak("Tassel",rest+SZ*3.6f,rest+SZ*.9f,.5f,scarlet,.8f));
        tassel.EndAtDuration=true;tassel.Duration=land+.1f;tassel.FadeOut=.1f;
        s.Lasts(freeze+.9f);

        var crater=c.Stage(born+land,seat,Heading(dir));
        Ground(crater,Vector3.Zero,3.4f,main,light,false,1.15f);
        Brief(crater.Light("Thud",new(0,0,.8f),4.4f,light,Surface.Starburst,1),-.02f,.3f,.3f);
        Brief(crater.Floor("Rime ring",new(0,0,.14f),2+c.Spread*1.6f,light,Surface.Wave,.85f),.04f,.5f,.15f);
        crater.Lasts(1.2f);

        // One shard of rime along the floor to each foe, in world axes.
        var shots=c.Stage(born,Vector3.Zero);
        var core=W(seat)+SZ*.3f;
        float leave=land+.04f,fly=freeze-leave-.02f;
        foreach(int m in c.Marks){
            var at=W(Places[m])+SZ*.25f;
            var d=at-core;
            float far=d.Length();
            if(far<.3f)continue;
            d/=far;
            var shard=shots.Limb($"Rime shard {m}",core+d*.6f,core+d*1.5f,.34f,rime,Surface.Ivory,kind:Shape.Cone);
            shard.Segments=6;
            shard.Path.AddRange([core+d*.6f,at-d*.9f]);shard.PathAt.AddRange([0,fly]);
            shard.StartAt=leave;shard.Duration=fly+.02f;shard.EndAtDuration=true;shard.FadeOut=0;
            var frost=shots.Streak($"Frost trail {m}",core,at,.7f,light,.75f);
            Brief(frost,leave+.05f,fly+.3f);frost.FadeIn=fly*.8f;
        }
        shots.Lasts(freeze+.5f);
        foreach(int m in c.Marks){
            var ice=c.Stage(hit,Places[m],Heading(dir));
            Brief(ice.Light("Bite",new(0,0,1),2.2f,light,Surface.Starburst,.9f),-.02f,.24f,.3f);
            Brief(ice.Floor("Hoar",new(0,0,.1f),2.8f,light,Surface.Fracture,.8f),0,.8f,.4f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.4f;
                var foot=new Vector3(.62f*MathF.Cos(a),.62f*MathF.Sin(a),0);
                var spike=ice.Limb($"Rime spike {i}",foot,foot+new Vector3(.2f*MathF.Cos(a),.2f*MathF.Sin(a),.7f+.2f*i),.3f,rime,Surface.Ivory,kind:Shape.Cone);
                spike.Segments=6;Brief(spike,.02f*i,.75f,.2f);spike.Lavish=i==2;
            }
            ice.Lasts(.85f);
        }
        Quake(c,born+land,.1f,.3f);
        return born+land-.15f;
    }

    // ── Scarlet Inquisitor · Accuse · branding iron ──────────────────────────
    // A long branding iron lifts out of a coal pan beside the caster, swings out
    // in its tongs and stamps a burning sigil on the floor before the enemy. A
    // copy of the sigil lights under each foe.
    float F23Accuse(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.12f,.12f,.14f),ember=Rgb(1,.45f,.1f),smoke=Rgb(.45f,.3f,.6f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),lit=hit-born,stampAt=lit-.14f;
        c.Beats(formed:born+.3f,act:hit-.42f,settle:hit+.1f,end:hit+.95f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*1.5f+new Vector3(0,0,-1.1f),1.1f,dir);
        var s=c.Stage(born,seat,Heading(dir));
        F21Stain(s,new(0,0,.05f),2.4f,.55f);
        var hearth=s.Floor("Coal light",new(0,0,.07f),2.8f,main*.6f,Surface.Stud,.45f);
        hearth.FadeIn=.15f;
        // The coal pan stands on three legs.
        var pan=s.Hub("Pan",default);
        pan.GrowFrom=.2f;pan.Duration=.2f;
        Piece P(Piece p)=>On(p,pan);
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.5f;
            P(s.Limb($"Leg {i}",new(.55f*MathF.Cos(a),.55f*MathF.Sin(a),0),new(.25f*MathF.Cos(a),.25f*MathF.Sin(a),.72f),.1f,iron,Surface.Bronze));
        }
        P(s.Ovoid("Bowl",new(0,0,.78f),SZ,1.15f,.5f,iron,Surface.Bronze));
        var rim=P(s.Add("Rim",Shape.Torus,new(0,0,.9f),1.1f,1.1f,iron,Surface.Bronze));
        rim.Thickness=.08f;rim.Segments=20;
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            P(s.Ovoid($"Coal {i}",new(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.95f),SZ,.3f,.24f,ember,Surface.Plasma)).Lavish=i%2==1;
        }
        P(s.Light("Coal glow",new(0,0,1.05f),1.8f,ember,Surface.Corona,.7f));
        for(int i=0;i<3;i++){
            var puff=s.Light($"Smoke {i}",new(0,0,1.2f),1.1f+.2f*i,smoke,Surface.Smoke,.5f);
            puff.Blend=Blend.Alpha;Brief(puff,.2f+.22f*i,.8f,.5f);puff.Travel=new Vector3(-.2f,0,1.6f);puff.Lavish=i==1;
        }
        // The iron is carried by its head: out of the coals, up, over, and down onto the floor.
        var coals=new Vector3(0,0,.98f);
        var mark=new Vector3(2.3f,0,.12f);
        var brand=s.Hub("Brand",coals);
        brand.Path.AddRange([coals,coals,coals+SZ*1.3f,new Vector3(.9f,0,2.5f),mark,mark,mark+new Vector3(-.4f,0,1.1f)]);
        brand.PathAt.AddRange([0,.3f,.46f,stampAt-.12f,stampAt,stampAt+.14f,stampAt+.4f]);
        brand.Hinge=SY;brand.Turn.AddRange([(0,0),(.46f,0),(stampAt-.12f,-25),(stampAt,-42),(stampAt+.4f,-30)]);
        Piece I(Piece p)=>On(p,brand);
        var head=I(s.Add("Brand head",Shape.Torus,coals,.62f,.62f,ember,Surface.Plasma));
        head.Thickness=.16f;head.Segments=18;
        I(s.Limb("Bar a",coals-SX*.3f,coals+SX*.3f,.09f,ember,Surface.Plasma));
        I(s.Limb("Bar b",coals-SY*.3f,coals+SY*.3f,.09f,ember,Surface.Plasma));
        I(s.Light("Brand heat",coals,1.2f,ember,Surface.Corona,.8f));
        I(s.Limb("Rod",coals,coals+SZ*2.3f,.1f,iron,Surface.Bronze));
        I(s.Limb("Grip",coals+SZ*2.3f,coals+SZ*2.8f,.16f,smoke*.6f,Surface.Bark));
        for(int side=-1;side<=1;side+=2)
            I(s.Limb($"Tong {side}",coals+new Vector3(-.5f,side*.3f,2.75f),coals+new Vector3(0,side*.07f,1.9f),.08f,iron,Surface.Bronze));
        I(s.Ovoid("Tong rivet",coals+new Vector3(-.5f,0,2.75f),SY,.16f,.66f,iron,Surface.Bronze));
        Brief(s.Floor("Scorch",mark with{Z=.08f},2.8f,Rgb(.04f,.02f,.03f),Surface.Veil,.7f),stampAt,1,.8f).Blend=Blend.Alpha;
        var sigil=s.Floor("Sigil",mark with{Z=.1f},2.6f,ember,Surface.ThunderSigil,.95f);
        sigil.StartAt=stampAt;sigil.FadeIn=.05f;sigil.SpinDegreesPerSecond=30;
        Brief(s.Light("Sear",mark+SZ*.5f,3,light,Surface.Starburst,.95f),stampAt-.02f,.26f,.3f);
        Brief(s.Floor("Sear ring",mark with{Z=.12f},3.6f,main,Surface.Wave,.85f),stampAt,.45f,.2f);
        var hiss=s.Light("Hiss",mark+SZ*.5f,1.6f,smoke,Surface.Smoke,.5f);
        hiss.Blend=Blend.Alpha;Brief(hiss,stampAt+.03f,.7f,.5f);hiss.Travel=SZ*1.2f;
        s.Lasts(lit+.9f);
        foreach(int m in c.Marks){
            var copy=c.Stage(hit,Places[m],Heading(dir));
            F21Stain(copy,new(0,0,.06f),2.6f,.6f);
            var burn=copy.Floor("Sigil copy",new(0,0,.1f),2.5f,ember,Surface.ThunderSigil,.9f);
            burn.FadeIn=.06f;burn.SpinDegreesPerSecond=-30;
            Brief(copy.Floor("Ring",new(0,0,.13f),3.1f,main,Surface.Wave,.8f),0,.42f,.25f);
            Brief(copy.Light("Flare",new(0,0,.7f),2,light,Surface.Starburst,.85f),-.02f,.24f,.3f);
            var lick=copy.Light("Lick",new(0,0,.5f),1.2f,ember,Surface.Flame,.85f);
            Brief(lick,.03f,.6f,.5f);lick.Lavish=true;
            var fume=copy.Light("Fume",new(0,0,.8f),1.5f,smoke,Surface.Smoke,.45f);
            fume.Blend=Blend.Alpha;Brief(fume,.08f,.7f,.5f);fume.Travel=SZ;
            copy.Lasts(.9f);
        }
        return born+stampAt-.3f;
    }

    // ── Scarlet Inquisitor · Scourge · knotted scourge (Water) ───────────────
    // A scourge handle stands upright in a font of dark water with three
    // kelp-rope tails set with pearl barbs. The tails whirl round on the handle
    // and lash across the enemy line, and the brine they throw stains each foe.
    float F23Scourge(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color kelp=Rgb(.2f,.45f,.25f),pearl=Rgb(.6f,.58f,.55f),deep=Rgb(.08f,.2f,.5f),stone=Rgb(.2f,.26f,.36f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),lash=hit-born;
        c.Beats(formed:born+.4f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var dir=K9Dir(c);
        var seat=K9Open(c.Centre-dir*2.4f,1.2f,-dir);
        var s=c.Stage(born,seat,Heading(dir));
        Ground(s,Vector3.Zero,3,main,light,true,lash+1.05f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3,.04f,.3f,lash+.5f,.32f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Add("Font",Shape.Cylinder,new(0,0,.28f),1.5f,.56f,stone,Surface.Masonry)).Segments=16;
        var lip=R(s.Add("Font lip",Shape.Torus,new(0,0,.56f),1.5f,1.5f,pearl,Surface.Ivory));
        lip.Thickness=.1f;lip.Segments=24;
        R(s.Add("Dark water",Shape.Disc,new(0,0,.58f),1.36f,1.36f,deep,Surface.Stud,new(90,0,0),.9f));
        R(s.Limb("Handle",new(0,0,.4f),new(0,0,2.5f),.2f,deep,Surface.Bronze));
        for(int i=0;i<3;i++){
            var wrap=R(s.Add($"Kelp wrap {i}",Shape.Torus,new(0,0,1.1f+.3f*i),.26f,.26f,kelp,Surface.Bark));
            wrap.Thickness=.3f;wrap.Segments=12;wrap.StartAt=.03f*i;
        }
        R(s.Ovoid("Pearl pommel",new(0,0,2.62f),SZ,.36f,.36f,pearl,Surface.Ivory));
        // The head turns on the handle. Each tail hangs until the whirl flings it out.
        var top=new Vector3(0,0,2.45f);
        var whirl=R(s.Hub("Whirl",top));
        whirl.Hinge=SZ;whirl.Turn.AddRange([(0,0),(.4f,0),(lash-.1f,300),(lash+.25f,760),(lash+.5f,900)]);
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var tail=On(s.Hub($"Tail {i}",top),whirl);
            tail.Hinge=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            tail.Turn.AddRange([(0,74),(.4f,74),(.62f,6),(lash+.35f,6),(lash+.6f,74)]);
            Vector3[] run=[top,top+radial*.9f-SZ*.1f,top+radial*1.75f-SZ*.32f,top+radial*2.5f-SZ*.62f];
            for(int j=1;j<run.Length;j++){
                On(s.Limb($"Rope {i}/{j}",run[j-1],run[j],.16f-.03f*j,j%2==1?kelp:kelp*.8f,Surface.Bark),tail);
                var barb=On(s.Limb($"Pearl barb {i}/{j}",run[j],run[j]+radial*.12f+SZ*.26f,.14f,pearl,Surface.Ivory,kind:Shape.Cone),tail);
                barb.Segments=6;barb.Lavish=j==1;
                On(s.Ovoid($"Knot {i}/{j}",run[j],SZ,.2f,.2f,deep,Surface.Bronze),tail);
            }
            On(s.Streak($"Spray {i}",top+radial*1.2f-SZ*.3f,top+radial*2.7f-SZ*.6f,.5f,light,.7f),tail).StartAt=lash-.12f;
        }
        Brief(s.Floor("Brine ring",new(0,0,.12f),6.4f,light,Surface.Wave,.85f),lash-.04f,.5f,.3f);
        Brief(s.Light("Lash",new(0,0,1.9f),5,light,Surface.Starburst,.8f),lash-.03f,.26f,.4f);
        s.Lasts(lash+1.05f);
        foreach(int m in c.Marks){
            var brine=c.Stage(hit,Places[m],Heading(dir));
            var stain=brine.Floor("Brine",new(0,0,.07f),2.6f,deep*.8f,Surface.Stud,.6f);
            stain.FadeIn=.1f;
            Brief(brine.Floor("Ring",new(0,0,.12f),3,main,Surface.Wave,.8f),0,.42f,.25f);
            Brief(brine.Streak("Welt",new(-.2f,-1,1.5f),new(.2f,1,1),.7f,light,.9f),-.03f,.26f,.5f);
            Brief(brine.Light("Sting",new(0,0,1.1f),2.2f,light,Surface.Starburst,.9f),-.02f,.22f,.3f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.3f;
                var drop=brine.Add($"Brine drop {i}",Shape.Sphere,default,.14f,.18f,i%2==0?kelp:pearl,Surface.Ivory);
                Arc(drop,new(0,0,1.1f),new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.08f),.5f,6);
                Brief(drop,.02f*i,.45f);drop.Lavish=i>2;
            }
            var weed=brine.Light("Kelp haze",new(0,0,.7f),1.8f,kelp,Surface.Smoke,.5f);
            weed.Blend=Blend.Alpha;Brief(weed,.08f,.8f,.5f);weed.Travel=SZ*.7f;
            brine.Lasts(.95f);
        }
        return born+lash-.3f;
    }

    // ── Scarlet Inquisitor · Trial by Fire · judgment altar (Light) ──────────
    // A marble altar with gold candlesticks rises among the enemy. A column of
    // pale fire comes down on it from above, the altar cracks in two and the
    // fire washes out over the whole line.
    float F23TrialByFire(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color marble=Rgb(.58f,.56f,.52f),vein=Rgb(.44f,.43f,.42f),gold=Rgb(.85f,.65f,.2f),sky=Rgb(.6f,.8f,1);
        var white=Colors.White.Lerp(sky,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),wash=hit-born,fire=wash-.3f,crack=wash-.18f;
        c.Beats(formed:born+.5f,act:born+fire,settle:hit+.12f,end:hit+1.15f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Centre,1.6f,-dir);
        float size=Math.Clamp(c.Spread/3,1,1.3f);
        var s=c.Stage(born,seat,Heading(dir),size);
        Ground(s,Vector3.Zero,4.4f,main,light,false,wash+1.1f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.4f,.05f,.36f,wash+.55f,.36f);
        for(int side=-1;side<=1;side+=2){
            // Each half tips away from the break when the fire lands.
            var seam=new Vector3(0,side*.05f,0);
            var half=On(s.Hub($"Half {side}",seam),rise);
            half.Hinge=SX;half.Turn.AddRange([(0,0),(crack,0),(crack+.12f,-side*13),(crack+.3f,-side*11)]);
            half.Path.AddRange([seam,seam,seam+SY*(side*.3f)]);half.PathAt.AddRange([0,crack,crack+.12f]);
            Piece A(Piece p)=>On(p,half);
            for(int k=-1;k<=1;k++){
                A(s.Add($"Plinth {side}/{k}",Shape.BevelBlock,new(.4f*k,side*.62f,.15f),1.2f,.3f,vein,Surface.Masonry,new(0,0,90))).StartAt=.03f*(k+1);
                A(s.Add($"Table {side}/{k}",Shape.BevelBlock,new(.42f*k,side*.64f,1.28f),1.25f,.27f,marble,Surface.Masonry,new(0,0,90))).StartAt=.1f+.03f*(k+1);
            }
            A(s.Add($"Body {side}",Shape.BevelBlock,new(0,side*.56f,.72f),.95f,.85f,marble,Surface.Masonry)).StartAt=.05f;
            A(s.Limb($"Gilt edge {side}",new(-.62f,side*.04f,1.3f),new(-.62f,side*1.25f,1.3f),.1f,gold,Surface.Bronze));
            var sun=A(s.Add($"Sun ring {side}",Shape.Torus,new(-.5f,side*.56f,.74f),.5f,.5f,gold,Surface.Bronze,new(0,90,0)));
            sun.Thickness=.16f;sun.Segments=16;
            var stick=new Vector3(0,side*.9f,1.42f);
            A(s.Ovoid($"Stick foot {side}",stick,SZ,.34f,.12f,gold,Surface.Bronze));
            A(s.Limb($"Stick {side}",stick,stick+SZ*.6f,.09f,gold,Surface.Bronze));
            A(s.Ovoid($"Cup {side}",stick+SZ*.62f,SZ,.24f,.12f,gold,Surface.Bronze));
            A(s.Limb($"Candle {side}",stick+SZ*.64f,stick+SZ*.98f,.12f,vein,Surface.Ivory));
            A(s.Light($"Candle flame {side}",stick+SZ*1.12f,.5f,sky,Surface.Flame,.9f)).StartAt=.4f;
        }
        Brief(s.Light("Summons",new(0,0,7),5,white,Surface.Starburst,.9f),fire-.16f,.3f,.3f);
        Brief(s.Streak("Column",new(0,0,11),new(0,0,1.2f),3.6f,sky,1),fire,.75f,.3f);
        Brief(s.Streak("White heat",new(0,0,10),new(0,0,1.2f),1.4f,white,1),fire,.55f,.3f);
        for(int i=0;i<3;i++)
            Brief(s.Light($"Pale fire {i}",new(0,0,1.8f+1.5f*i),4.4f-.6f*i,i==0?white:sky,Surface.Flame,1),fire+.05f*i,.7f,.4f).Lavish=i==2;
        Brief(s.Light("Verdict",new(0,0,1.6f),8,white,Surface.Starburst,1),crack-.02f,.4f,.3f);
        Brief(s.Floor("Split",new(0,0,.1f),4.6f,gold,Surface.Fracture,1),crack,.9f,.5f);
        for(int i=0;i<8;i++){
            float a=i*2.399963f,far=1.4f+.4f*(i%3);
            var chip=s.Add($"Chip {i}",Shape.BevelBlock,default,.28f,.2f,i%3==0?gold:marble,Surface.Masonry,new(i*40,25,i*70));
            Arc(chip,new(0,0,1.2f),new Vector3(far*MathF.Cos(a),far*MathF.Sin(a),.1f),1+.3f*(i%3),8);
            Brief(chip,crack+.01f*i,.55f);chip.SwingDegrees=320;chip.Lavish=i>4;
        }
        // The fire floods the floor out past the whole line.
        float reach=2*c.Spread/size+2;
        Brief(s.Floor("Wash",new(0,0,.14f),reach*1.25f,sky,Surface.Wave,.95f),wash-.12f,.6f,.1f);
        Brief(s.Floor("Second wash",new(0,0,.16f),reach,light,Surface.Wave,.8f),wash,.6f,.1f).Lavish=true;
        var sheet=s.Floor("Pale sheet",new(0,0,.1f),reach,sky*.6f,Surface.Stud,.4f);
        Brief(sheet,wash-.1f,.9f,.3f);sheet.FadeOut=.5f;
        s.Lasts(wash+1.1f);
        foreach(int m in c.Marks){
            var burn=c.Stage(hit,Places[m],Heading(dir));
            Brief(burn.Floor("Scald",new(0,0,.1f),3,light,Surface.Fracture,.9f),0,.9f,.5f);
            Brief(burn.Floor("Ring",new(0,0,.14f),3.6f,main,Surface.Wave,.85f),0,.45f,.2f).Lavish=true;
            Brief(burn.Light("Judged",new(0,0,1.1f),3,white,Surface.Starburst,.95f),-.02f,.28f,.3f);
            for(int i=0;i<2;i++){
                var tongue=burn.Light($"Fire {i}",new(.3f*(i*2-1),.2f*(1-i*2),.8f),1.7f,i==0?sky:white,Surface.Flame,.9f);
                Brief(tongue,.04f*i,.8f,.5f);tongue.Lavish=i==1;
            }
            burn.Lasts(.95f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,40,true);
        Quake(c,born+.04f,.06f,.3f);Quake(c,born+fire,.12f,.4f);
        return born+fire-.12f;
    }
}
