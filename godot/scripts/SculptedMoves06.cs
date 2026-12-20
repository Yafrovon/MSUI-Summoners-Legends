using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The families' own moves for the Jungle Stalker (18), the Ogre Brute (19) and
// the Thorn Satyr (20): each named move has its own subject. Every subject is
// written in three colours of its own and the caster's element regrades them.
// A move that one element owns is drawn for that element and is not regraded.
public partial class Valley
{
    static Sculptor[] Moves06Table()=>[
        new("kind:18:0","fang charm",(v,c)=>v.F18LeopardBite(c),.06f,CastMode.Close),
        new("kind:18:1:Mark","elephant-ear leaves",(v,c)=>v.F18Stalk(c),.07f),
        new("kind:18:1:Rip","triple sickle",(v,c)=>v.F18Rake(c),.1f,CastMode.Close),
        new("kind:18:2:Ambush","canopy limb",(v,c)=>v.F18CanopyLeap(c),.17f,CastMode.Close),
        new("shelf:kind:18:2:DrainLife","black orchids",(v,c)=>v.F18NightProwl(c),.13f),
        new("kind:19:0","roped millstone",(v,c)=>v.F19ClubSmash(c),.07f,CastMode.Close),
        new("kind:19:1:Dig","upturned stump",(v,c)=>v.F19StumpTaunt(c),.1f),
        new("kind:19:1:Bash","brow griddle",(v,c)=>v.F19Headbutt(c),.13f,CastMode.Close),
        new("shelf:kind:19:1:Roar","belly plate",(v,c)=>v.F19BellyLaugh(c),0),
        new("kind:19:2:Meteor","spiked trunk club",(v,c)=>v.F19ClubToss(c),.27f),
        new("kind:19:2:Bastion","giant breastplate",(v,c)=>v.F19IronHide(c),.22f,CastMode.Close),
        new("shelf:kind:20:0","curled ram horn",(v,c)=>v.F20HornCurse(c),.04f),
        new("kind:20:1:Blight","canker rosebush",(v,c)=>v.F20CankerRose(c),.06f),
        new("shelf:kind:20:1:Drain","banded drinking horn",(v,c)=>v.F20SpiritTap(c),.07f),
        new("kind:20:1:Strip","reed thorn whip",(v,c)=>v.F20BriarLash(c),.11f,CastMode.Close),
        new("kind:20:2:Snare","thorn labyrinth",(v,c)=>v.F20ThornGarden(c),.12f),
        new("kind:20:2:DrainLife","sunthistle",(v,c)=>v.F20NightSap(c),.14f)];

    // A world point in the frame of a stage that stands at an origin with a yaw: forward, left, up.
    static Vector3 F18Local(Vector3 origin,float yaw,Vector3 world)
    {
        var v=world-origin;
        var forward=new Vector3(MathF.Cos(yaw),0,-MathF.Sin(yaw));
        var left=new Vector3(-MathF.Sin(yaw),0,-MathF.Cos(yaw));
        return new(v.Dot(forward),v.Dot(left),v.Y);
    }

    // ── Jungle Stalker · Leopard Bite · fang charm ───────────────────────────
    // A crescent fang on a spotted thong swings once round the target's neck as
    // the cat's teeth close, bites in and unwinds.
    float F18LeopardBite(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color gold=Rgb(.92f,.7f,.22f),hide=Rgb(.62f,.47f,.27f),leaf=Rgb(.16f,.45f,.2f),spot=Rgb(.2f,.13f,.08f);
        float hit=c.Contact;
        const float bite=.32f,r=.62f;
        foreach(int m in c.Marks){
            float neck=Math.Clamp(bodies.GetValueOrDefault(m,1.8f)*.72f,.9f,2.2f);
            var s=c.Stage(hit-bite,Places[m],Heading(c.Line));
            Brief(s.Floor("Shade",new(0,0,.05f),2.2f,Rgb(.02f,.04f,.02f),Surface.Veil,.55f),0,.8f).Blend=Blend.Alpha;
            var swing=s.Hub("Swing",new(0,0,neck));
            swing.Hinge=SZ;swing.Turn.AddRange([(0,-310),(bite-.04f,0),(bite+.06f,14),(bite+.42f,240)]);
            swing.Sizes.AddRange([(0,1.3f),(bite,1),(bite+.12f,1),(bite+.42f,1.5f)]);
            var thong=On(s.Add("Thong",Shape.Torus,new(0,0,neck),2*r,2*r,hide,Surface.Plain),swing);
            thong.Thickness=.07f;thong.Segments=24;thong.FadeIn=.08f;
            for(int k=0;k<4;k++){
                float a=1.2f+k*1.3f;
                On(s.Ovoid($"Spot {k}",new(r*MathF.Cos(a),r*MathF.Sin(a),neck),SZ,.15f,.15f,spot,Surface.Plain),swing).Lavish=k%2==1;
            }
            // The fang rides the thong and drives in on the hit.
            var jaw=On(s.Hub("Bite",new(r,0,neck)),swing);
            jaw.Path.AddRange([new(r,0,neck),new(r,0,neck),new(r-.34f,0,neck),new(r-.1f,0,neck)]);
            jaw.PathAt.AddRange([0,bite-.06f,bite,bite+.14f]);
            On(s.Limb("Fang root",new(r+.06f,0,neck+.3f),new(r,0,neck),.22f,Bone*.62f,Surface.Ivory),jaw);
            On(s.Limb("Fang",new(r,0,neck),new(r-.46f,0,neck-.22f),.2f,gold,Surface.Mint,kind:Shape.Cone),jaw);
            On(s.Ovoid("Bead",new(r+.08f,0,neck+.34f),SZ,.2f,.2f,leaf,Surface.Plasma),jaw);
            On(s.Light("Glint",new(r-.46f,0,neck-.22f),.5f,light,Surface.Spark,.9f),jaw);
            Brief(s.Light("Bite flash",new(0,0,neck),1.9f,light,Surface.Starburst,.95f),bite-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.1f),2.4f,main,Surface.Wave,.8f),bite,.4f,.2f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.4f;
                var bit=s.Add($"Leaf {i}",Shape.Rect,default,.3f,.42f,leaf,Surface.Leaf,new(i*40,20,i*70));
                Arc(bit,new(0,0,neck),new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.5f,8);
                Brief(bit,bite+.01f*i,.42f);bit.SwingDegrees=220;bit.Lavish=i>0;
            }
            s.Lasts(bite+.46f);
        }
        return hit;
    }

    // ── Jungle Stalker · Stalk · elephant-ear leaves ─────────────────────────
    // A stand of giant broad leaves unfurls between the lines and parts a hand's
    // width on two glints. A claw mark lands under each foe.
    float F18Stalk(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color deep=Rgb(.08f,.36f,.16f),shade=Rgb(.05f,.22f,.12f),vein=Rgb(.85f,.2f,.6f),gold=Rgb(.95f,.75f,.25f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),part=hit-.22f-born,land=hit-born;
        c.Beats(formed:born+.42f,act:hit-.22f,settle:hit+.1f,end:hit+.95f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+new Vector3(c.Line.X,0,c.Line.Z)*.45f,1.4f,new Vector3(0,0,-1));
        var s=c.Stage(born,seat,Heading(dir));
        Ground(s,Vector3.Zero,3,main,light,false,land+.9f);
        for(int i=0;i<6;i++){
            int side=i%2==0?1:-1,rank=i/2;
            float y=side*(.26f+.46f*rank),tall=2.3f-.25f*rank,wait=.04f+.05f*rank+(side>0?0:.02f);
            float tilt=Mathf.DegToRad(-6-5*rank);
            var root=new Vector3(-.1f*rank,y,0);
            var hub=s.Hub($"Leaf {i}",root);
            hub.Facing=Facing.Custom;hub.Euler=new(0,0,side*8*rank);
            hub.StartAt=wait;
            hub.Sizes.AddRange([(0,.08f),(.34f,1),(land+.45f-wait,1),(land+.8f-wait,.1f)]);
            // The middle pair leans apart to open the gap.
            if(rank==0){hub.Hinge=SX;hub.Turn.AddRange([(0,0),(part-wait-.05f,0),(part-wait+.1f,-15*side),(land+.3f-wait,-15*side),(land+.5f-wait,0)]);}
            On(K9Card(s,$"Blade {i}",root,1.25f-.1f*rank,tall,rank==1?shade:deep,Surface.Leaf,new(-6-5*rank,0,90)),hub);
            On(s.Limb($"Rib {i}",root,root+new Vector3(MathF.Sin(tilt),0,MathF.Cos(tilt))*(tall*.92f),.07f,vein,Surface.Plain),hub);
            On(s.Limb($"Stalk {i}",root-SZ*.2f,root+SZ*.5f,.14f,shade,Surface.Bark),hub).Lavish=rank==2;
        }
        for(int e=-1;e<=1;e+=2){
            var eye=s.Light($"Glint {e}",new(-.2f,e*.17f,1.35f),.42f,gold,Surface.Spark,1);
            Brief(eye,part+.04f,land-part+.3f);eye.FadeIn=.06f;
            Brief(s.Light($"Gleam {e}",new(-.2f,e*.17f,1.35f),.9f,gold,Surface.Starburst,.7f),part+.04f,.3f,.3f).Lavish=e>0;
        }
        s.Lasts(land+.9f);
        foreach(int m in c.Marks){
            var ring=c.Stage(hit,Places[m],Heading(dir));
            Brief(ring.Floor("Claw ring",new(0,0,.1f),3,main,Surface.Wave,.85f),0,.45f,.2f);
            var paw=ring.Floor("Mark",new(0,0,.08f),2.3f,light,Surface.Pawprint,.9f);
            Brief(paw,0,.85f,.5f);paw.FadeOut=.3f;
            for(int k=-1;k<=1;k++)
                Brief(ring.Streak($"Claw {k}",new(-.7f,.3f*k,1.7f),new(.6f,.3f*k+.1f,.5f),.4f,k==0?gold:main,.9f),.02f*(k+1),.3f,.5f).Lavish=k!=0;
            Brief(ring.Light("Sting",new(0,0,1),1.8f,light,Surface.Starburst,.8f),0,.24f,.3f);
            ring.Lasts(.9f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Vector3.Up*.8f,0,.35f,4);
        return born+part;
    }

    // ── Jungle Stalker · Rake · triple sickle (Light) ────────────────────────
    // Three gold sickle blades on one marble handle rake down the target, fold
    // together on their rivet, open again and rake across it.
    float F18Rake(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color gold=Rgb(.95f,.72f,.22f),marble=Rgb(.6f,.59f,.55f),sky=Rgb(.68f,.88f,1);
        float hit=c.Contact;
        const float first=.3f,fold=.44f,second=.62f;
        foreach(int m in c.Marks){
            float chest=Math.Clamp(bodies.GetValueOrDefault(m,1.8f)*.6f,.9f,1.9f);
            var s=c.Stage(hit-first,Places[m],Heading(c.Line));
            var head=new Vector3(-.25f,0,chest+1.5f);
            var rake=s.Hub("Rake",head);
            rake.Path.AddRange([head,head,new(-.15f,0,chest-.2f),new(-.15f,0,chest-.2f),new(-.2f,-.95f,chest+.2f),new(-.2f,.95f,chest),new(-.2f,1.1f,chest)]);
            rake.PathAt.AddRange([0,first-.12f,first,fold,second-.1f,second+.04f,second+.3f]);
            // The second pass lays the blades over to cut across.
            rake.Hinge=SX;rake.Turn.AddRange([(0,0),(fold-.04f,0),(second-.12f,-82),(second+.3f,-82)]);
            rake.Sizes.AddRange([(0,.3f),(.14f,1)]);
            On(s.Limb("Handle",head,head+new Vector3(-1.1f,0,.5f),.15f,marble,Surface.Ivory),rake);
            On(s.Ovoid("Pommel",head+new Vector3(-1.15f,0,.52f),SZ,.26f,.26f,gold,Surface.Mint),rake);
            On(s.Ovoid("Rivet",head,SY,.3f,.36f,gold,Surface.Mint),rake);
            for(int i=-1;i<=1;i++){
                var fan=On(s.Hub($"Fan {i}",head),rake);
                fan.Hinge=SZ;fan.Turn.AddRange([(0,24*i),(first+.04f,24*i),(fold,0),(second-.14f,24*i)]);
                Vector3[] arc=[head,head+new Vector3(.42f,0,.16f),head+new Vector3(.8f,0,0),head+new Vector3(1.04f,0,-.44f)];
                for(int j=1;j<arc.Length;j++)
                    On(s.Limb($"Blade {i}/{j}",arc[j-1],arc[j],.17f-.03f*j,gold,Surface.Mint,kind:j==arc.Length-1?Shape.Cone:Shape.Cylinder),fan);
                On(s.Streak($"Edge {i}",arc[1],arc[3],.3f,sky,.75f),fan).Lavish=i!=0;
            }
            for(int i=-1;i<=1;i++){
                Brief(s.Streak($"Rake down {i}",new(.1f,.26f*i,chest+1.1f),new(.2f,.26f*i,chest-.6f),.42f,i==0?sky:gold,.95f),first-.03f,.26f,.5f);
                Brief(s.Streak($"Rake across {i}",new(.1f,-.9f,chest+.3f*i),new(.15f,.9f,chest+.3f*i-.1f),.42f,i==0?sky:gold,.95f),second-.05f,.26f,.5f).Lavish=i!=0;
            }
            Brief(s.Light("First cut",new(0,0,chest),2.1f,light,Surface.Starburst,.95f),first-.02f,.22f,.3f);
            Brief(s.Light("Second cut",new(0,0,chest),2.4f,sky,Surface.Starburst,.95f),second-.02f,.24f,.3f);
            Brief(s.Floor("Ring",new(0,0,.1f),2.6f,main,Surface.Wave,.85f),first,.4f,.2f);
            Brief(s.Floor("Second ring",new(0,0,.12f),3,light,Surface.Wave,.8f),second,.4f,.2f).Lavish=true;
            s.Floor("Gilt",new(0,0,.06f),2.2f,gold*.5f,Surface.Stud,.4f).FadeIn=.1f;
            s.Lasts(second+.4f);
        }
        Quake(c,hit+second-first,.05f,.15f);
        return hit;
    }

    // ── Jungle Stalker · Canopy Leap · canopy limb ───────────────────────────
    // A leafy bough lowers over the target and a vine noose from it yanks the
    // target's guard up and away. Two blows land and the bough lifts clear.
    float F18CanopyLeap(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bark=Rgb(.36f,.24f,.15f),leaf=Rgb(.2f,.5f,.18f),dark=Rgb(.1f,.3f,.12f),orchid=Rgb(.9f,.38f,.62f),gold=Rgb(.95f,.75f,.25f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),yank=hit-.14f-born,blow=hit-born;
        foreach(int m in c.Marks){
            float tall=bodies.GetValueOrDefault(m,1.8f),chest=Math.Clamp(tall*.6f,.9f,1.9f),high=Math.Clamp(tall+1,2.8f,3.7f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            var shade=s.Floor("Shade",new(0,0,.05f),4.2f,Rgb(.02f,.05f,.03f),Surface.Veil,.6f);shade.Blend=Blend.Alpha;shade.FadeIn=.25f;
            var at=new Vector3(0,0,high);
            var bough=s.Hub("Bough",at);
            bough.Path.AddRange([at+SZ*4,at,at,at+SZ*4.5f]);
            bough.PathAt.AddRange([0,.3f,blow+.5f,blow+.9f]);
            bough.Animate=(piece,time)=>piece.Node.Position+=SZ*(.06f*MathF.Sin(time*5));
            Piece B(Piece part)=>On(part,bough);
            Vector3 P(float x,float y,float z)=>at+new Vector3(x,y,z);
            B(s.Limb("Limb",P(-2.7f,.7f,.3f),P(-.6f,.1f,0),.56f,bark,Surface.Bark));
            B(s.Limb("Reach",P(-.6f,.1f,0),P(1.5f,-.4f,.25f),.42f,bark,Surface.Bark));
            B(s.Ovoid("Knot",P(-.6f,.1f,0),SZ,.6f,.56f,bark*.8f,Surface.Bark));
            (Vector3 From,Vector3 To)[] twigs=[(P(-1.6f,.4f,.2f),P(-1.9f,1.3f,.8f)),(P(-.2f,0,.05f),P(.1f,-1.2f,.6f)),
                (P(.8f,-.2f,.15f),P(1.2f,.7f,.75f)),(P(1.4f,-.4f,.25f),P(2.2f,-.7f,.55f))];
            for(int i=0;i<twigs.Length;i++){
                B(s.Limb($"Twig {i}",twigs[i].From,twigs[i].To,.18f,bark,Surface.Bark)).StartAt=.03f*i;
                B(s.Ovoid($"Leaves {i}",twigs[i].To,SZ,1.3f,.8f,i%2==0?leaf:dark,Surface.Plasma)).StartAt=.05f+.03f*i;
                for(int k=0;k<2;k++)
                    B(K9Card(s,$"Frond {i}/{k}",twigs[i].To,.7f,1.1f,leaf,Surface.Leaf,new(120+40*k,0,i*80+k*140))).Lavish=k==1;
                if(i<3){
                    B(s.Ovoid($"Orchid {i}",twigs[i].To+new Vector3(.2f,.1f,-.45f),SZ,.34f,.26f,orchid,Surface.Plasma));
                    B(s.Light($"Orchid light {i}",twigs[i].To+new Vector3(.2f,.1f,-.45f),.6f,orchid,Surface.Spark,.6f)).Lavish=true;
                }
            }
            // The vine drops a noose over the guard and hauls it off.
            var vine=s.Limb("Vine",new(.1f,0,high),new(.1f,0,chest+.25f),.09f,dark,Surface.Bark);
            vine.StartAt=.32f;vine.Sizes.AddRange([(0,.05f),(.18f,1),(yank-.32f,1),(yank-.18f,.3f)]);
            vine.EndAtDuration=true;vine.Duration=blow+.45f-.32f;vine.FadeOut=.1f;
            var loop=s.Add("Noose",Shape.Torus,default,.9f,.9f,dark,Surface.Bark);
            loop.Thickness=.1f;loop.Segments=18;
            loop.Path.AddRange([new(.1f,0,high-.2f),new(.1f,0,chest+.2f),new(.1f,0,chest+.2f),new(-.3f,0,high-.5f)]);
            loop.PathAt.AddRange([0,.18f,yank-.32f,yank-.18f]);
            loop.StartAt=.32f;loop.EndAtDuration=true;loop.Duration=blow+.45f-.32f;loop.FadeOut=.1f;
            var guard=s.Light("Guard",new(-.35f,0,chest),1.5f,light,Surface.Sundial,.75f);
            guard.Path.AddRange([new(-.35f,0,chest),new(-.35f,0,chest),new(-.5f,0,high-.4f),new(-1.6f,.6f,high+1.6f)]);
            guard.PathAt.AddRange([0,yank-.4f,yank-.26f,yank]);
            guard.StartAt=.4f;guard.FadeIn=.12f;guard.EndAtDuration=true;guard.Duration=yank+.02f;guard.FadeOut=.2f;
            Brief(s.Light("Stripped",new(-.35f,0,chest),2,light,Surface.Starburst,.85f),yank,.2f,.3f);
            for(int n=0;n<2;n++){
                float beat=blow+.25f*n;
                for(int k=-1;k<=1;k++){
                    var tail=n==0?new Vector3(-.6f,.3f*k,chest+1):new Vector3(-.2f,-.8f,chest+.35f*k+.3f);
                    var head=n==0?new Vector3(.5f,.3f*k+.1f,chest-.7f):new Vector3(0,.8f,chest+.35f*k-.1f);
                    Brief(s.Streak($"Claw {n}/{k}",tail,head,.42f,k==0?gold:main,.95f),beat-.03f+.015f*(k+1),.28f,.5f).Lavish=n==1&&k!=0;
                }
                Brief(s.Light($"Blow {n}",new(0,0,chest),2.6f-.3f*n,light,Surface.Starburst,.95f),beat-.02f,.24f,.3f);
                Brief(s.Floor($"Ring {n}",new(0,0,.1f+.02f*n),3.2f,n==0?main:light,Surface.Wave,.85f),beat,.42f,.2f);
            }
            for(int i=0;i<7;i++){
                float a=i*2.399963f,far=.5f+.25f*(i%3);
                var fall=s.Add($"Falling leaf {i}",Shape.Rect,new(far*MathF.Cos(a),far*MathF.Sin(a),high-.3f),.34f,.5f,i%2==0?leaf:dark,Surface.Leaf,new(i*50,30,i*70));
                Brief(fall,blow+.03f*i,.7f);fall.Travel=new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),-(high-.4f));fall.SwingDegrees=300;fall.Lavish=i>3;
            }
            s.Lasts(blow+.95f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Vector3.Up,0,.4f,5);
        Scatter(fx,c.Pal,Vector3.Up*.4f,0,.8f,28,true);
        Quake(c,hit+.25f,.08f,.2f);
        return hit;
    }

    // ── Jungle Stalker · Night Prowl · black orchids (Dark) ──────────────────
    // A black orchid sprouts beside each foe and opens on its petal hinges. A
    // light is drawn out of the foe into each bloom, the blooms close and the
    // lights race along a vine in the ground to the cat.
    float F18NightProwl(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        // Black orchid petals are a deep violet here: true black has no shape against the grass.
        Color petal=Rgb(.27f,.09f,.38f),sheen=Rgb(.48f,.15f,.52f),stem=Rgb(.44f,.07f,.15f),fel=Rgb(.45f,1,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),shut=hit-born;
        const float open=.42f;
        c.Beats(formed:born+open+.3f,act:hit-.3f,settle:hit+.15f,end:hit+1.15f);
        var dir=K9Dir(c);
        var trail=c.Stage(born,Vector3.Zero);
        var den=W(c.Source);
        int n=0;
        foreach(int m in c.Marks){
            // The orchid stands a clear step on the cat's side of its foe and leans in, so the open bloom is not on it.
            var spot=K9Open(Places[m],1.6f,-dir);
            float yaw=Heading(Places[m]-spot),gap=new Vector2(Places[m].X-spot.X,Places[m].Z-spot.Z).Length();
            float chest=Math.Clamp(bodies.GetValueOrDefault(m,1.8f)*.6f,.9f,1.9f);
            var s=c.Stage(born,spot,yaw);
            var stain=s.Floor("Loam",new(0,0,.05f),2.6f,Rgb(.03f,.01f,.04f),Surface.Veil,.8f);stain.Blend=Blend.Alpha;stain.FadeIn=.15f;
            var crack=s.Floor("Rootbreak",new(0,0,.08f),2.6f,main,Surface.Fracture,.85f);crack.FadeIn=.1f;crack.GrowFrom=.4f;crack.Duration=.25f;
            var rise=K9Rise(s,"Rise",Vector3.Zero,2.7f,.05f+.03f*n,.32f,shut+.55f,.3f);
            Piece R(Piece part)=>On(part,rise);
            Vector3[] spine=[new(0,0,-.2f),new(.05f,.06f,.55f),new(.16f,0,1),new(.34f,0,1.35f)];
            for(int j=1;j<spine.Length;j++)R(s.Limb($"Stem {j}",spine[j-1],spine[j],.3f-.04f*j,stem,Surface.Bark));
            for(int k=0;k<2;k++)
                R(K9Card(s,$"Leaf {k}",new(0,0,.05f),.9f,1.5f,sheen,Surface.Leaf,new(k==0?-55:55,0,k*40+20))).Lavish=k==1;
            var heart=spine[^1];
            // Five solid pointed petals as long as a unit's body hinge at the heart: a bud when shut, a star
            // wider than a unit when open. Three shorter ones stand up inside as a cup.
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.3f;
                var leafy=R(s.Add($"Petal {i}",Shape.FacetedBlade,heart,.8f,1.15f,i%2==0?petal:sheen,Surface.Plain,new(0,0,Mathf.RadToDeg(a)+90)));
                leafy.Offset=new(0,0,.575f);
                leafy.Hinge=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
                leafy.Turn.AddRange([(0,6),(open,6),(open+.22f+.02f*i,76),(shut-.04f,76),(shut+.04f,2)]);
            }
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.9f;
                var cup=R(s.Add($"Inner petal {i}",Shape.FacetedBlade,heart,.5f,.75f,sheen,Surface.Plain,new(0,0,Mathf.RadToDeg(a)+90)));
                cup.Offset=new(0,0,.375f);cup.Lavish=true;
                cup.Hinge=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
                cup.Turn.AddRange([(0,4),(open,4),(open+.26f,40),(shut-.04f,40),(shut+.04f,2)]);
            }
            R(s.Limb("Lip",heart,heart+new Vector3(.2f,0,.6f),.42f,stem,Surface.Plasma,kind:Shape.Cone));
            var throat=R(s.Light("Throat",heart+SZ*.3f,1,fel,Surface.Spark,.9f));
            throat.StartAt=open+.2f;throat.FadeIn=.15f;
            throat.Sizes.AddRange([(0,1),(shut-open-.25f,1),(shut-open-.2f,2.2f),(shut-open,.3f)]);
            for(int k=0;k<3;k++){
                var mote=s.Light($"Mote {k}",default,.75f-.1f*k,fel,Surface.Spark,1);
                Arc(mote,new(gap,0,chest),heart+SZ*.3f,.5f+.25f*k,10);
                Brief(mote,shut-.42f+.09f*k,.3f,.6f);mote.Lavish=k==2;
            }
            Brief(s.Light("Bite",new(gap,0,chest),2.2f,fel,Surface.Starburst,.9f),shut-.03f,.26f,.3f);
            Brief(s.Floor("Pall",new(gap,0,.1f),2.8f,main,Surface.Wave,.8f),shut,.45f,.2f);
            Brief(s.Light("Shut",heart+SZ*.2f,1.5f,light,Surface.Starburst,.8f),shut,.2f,.3f).Lavish=true;
            s.Lasts(shut+.9f);
            // The stolen light runs home along a vine in the ground.
            var foot=W(spot)+SZ*.1f;
            var run=trail.Streak($"Vine {n}",foot,den+SZ*.1f,.3f,stem,.8f);
            Brief(run,shut+.05f,.75f);run.FadeIn=.12f;
            var fed=trail.Light($"Stolen {n}",foot,.8f,fel,Surface.Spark,1);
            fed.Path.AddRange([foot+SZ*1.3f,foot+SZ*.15f,den+SZ*.15f,den+SZ*1.2f]);
            fed.PathAt.AddRange([0,.1f,.42f,.52f]);
            Brief(fed,shut+.08f+.03f*n,.56f);
            n++;
        }
        Brief(trail.Light("Fed",den+SZ*1.2f,2.6f,fel,Surface.Starburst,.9f),shut+.6f,.3f,.3f);
        Brief(trail.Floor("Prowl ring",den+SZ*.1f,3,fel,Surface.Wave,.8f),shut+.6f,.45f,.2f);
        trail.Lasts(shut+1.1f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Vector3.Up,0,.4f,4);
        return hit-.3f;
    }

    // ── Ogre Brute · Club Smash · roped millstone ────────────────────────────
    // A rough millstone on a rope swings down with the ogre's fist and thumps
    // the target. It bounces once on its rim and rolls away flat.
    float F19ClubSmash(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rock=Rgb(.42f,.41f,.4f),rope=Rgb(.62f,.5f,.3f),rust=Rgb(.58f,.2f,.12f);
        float hit=c.Contact;
        const float thump=.3f;
        foreach(int m in c.Marks){
            float chest=Math.Clamp(bodies.GetValueOrDefault(m,1.8f)*.6f,.9f,1.8f);
            var s=c.Stage(hit-thump,Places[m],Heading(c.Line));
            Vector3 high=new(-1.1f,0,chest+1.5f),blow=new(-.35f,0,chest),rim=new(.7f,.35f,.52f),rest=new(1.7f,.75f,.16f);
            // The carrier looks along the blow, so the stone's face meets the target.
            var stone=s.Hub("Millstone",high);
            stone.Facing=Facing.Custom;stone.Euler=new(0,90,0);
            stone.Path.AddRange([high,blow,new(.1f,.1f,chest+.5f),rim,new(1.2f,.55f,.6f),rest,rest]);
            stone.PathAt.AddRange([0,thump,thump+.1f,thump+.22f,thump+.34f,thump+.48f,thump+.7f]);
            stone.Hinge=SY;stone.Turn.AddRange([(0,0),(thump+.22f,0),(thump+.48f,-90)]);
            stone.Sizes.AddRange([(0,.4f),(.1f,1)]);
            On(s.Add("Stone",Shape.Cylinder,high,1.05f,.28f,rock,Surface.Runestone),stone).Segments=18;
            var band=On(s.Add("Iron band",Shape.Torus,high,1.07f,1.07f,rust,Surface.Runestone),stone);
            band.Thickness=.08f;band.Segments=20;
            On(s.Add("Eye",Shape.Cylinder,high,.24f,.32f,rust*.6f,Surface.Plain),stone).Segments=10;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.4f;
                On(s.Limb($"Groove {i}",high+new Vector3(.14f*MathF.Cos(a),.14f*MathF.Sin(a),.15f),high+new Vector3(.46f*MathF.Cos(a),.46f*MathF.Sin(a),.15f),.06f,rock*.6f,Surface.Plain),stone).Lavish=i%2==1;
            }
            // The rope trails up and back toward the fist and lets go on the bounce.
            var cord=On(s.Limb("Rope",high,high+new Vector3(-.85f,0,-.5f)*1.5f,.08f,rope,Surface.Bark),stone);
            Brief(cord,0,thump+.14f);cord.FadeOut=.08f;
            On(s.Ovoid("Knot",high,SX,.2f,.2f,rope,Surface.Bark),stone);
            Brief(s.Light("Thump",blow+SX*.3f,2.2f,light,Surface.Starburst,.95f),thump-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.1f),2.6f,main,Surface.Wave,.85f),thump,.4f,.2f);
            Brief(s.Floor("Rim print",rim with{Z=.07f},1.1f,light,Surface.Fracture,.8f),thump+.22f,.5f).Lavish=true;
            for(int i=0;i<2;i++){
                var dust=s.Light($"Dust {i}",i==0?new Vector3(.2f,0,.4f):rim with{Z=.3f},1.5f,Rgb(.5f,.46f,.42f),Surface.Smoke,.45f);
                Brief(dust,i==0?thump:thump+.22f,.5f,.5f);dust.Travel=SZ*.5f;dust.Lavish=i==1;
            }
            s.Lasts(thump+.75f);
        }
        return hit;
    }

    // ── Ogre Brute · Stump Taunt · upturned stump ────────────────────────────
    // A whole tree stump is heaved out of the ground, turns over in the air and
    // slams upside down between the lines with its roots up. A ring lands under
    // each foe.
    float F19StumpTaunt(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bark=Rgb(.36f,.25f,.16f),heart=Rgb(.6f,.44f,.28f),clay=Rgb(.62f,.26f,.16f),moss=Rgb(.3f,.5f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),slam=hit-born;
        c.Beats(formed:born+.5f,act:hit-.16f,settle:hit+.1f,end:hit+1);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+new Vector3(c.Line.X,0,c.Line.Z)*.5f,1.4f,new Vector3(0,0,-1));
        var s=c.Stage(born,seat,Heading(dir));
        Ground(s,Vector3.Zero,3.2f,main,light,false,slam+.95f);
        var at=new Vector3(0,0,.62f);
        var stump=s.Hub("Stump",at);
        stump.Path.AddRange([at-SZ*2.6f,at-SZ*.3f,at+SZ*2.1f,at+SZ*2.1f,at,at,at-SZ*2.6f]);
        stump.PathAt.AddRange([.02f,.2f,.42f,slam-.14f,slam,slam+.55f,slam+.9f]);
        stump.Hinge=SY;stump.Turn.AddRange([(0,0),(.18f,0),(.46f,180)]);
        Piece T(Piece part)=>On(part,stump);
        T(s.Add("Bole",Shape.Cylinder,at,1.35f,1.15f,bark,Surface.Bark)).Segments=14;
        T(s.Add("Cut",Shape.Cylinder,at+SZ*.58f,1.25f,.06f,heart,Surface.Plank)).Segments=14;
        T(s.Add("Rings",Shape.Torus,at+SZ*.6f,.7f,.7f,bark,Surface.Plain)).Thickness=.06f;
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.3f,reach=1.25f+.2f*(i%2);
            var from=at+new Vector3(.45f*MathF.Cos(a),.45f*MathF.Sin(a),-.45f);
            var to=at+new Vector3(reach*MathF.Cos(a),reach*MathF.Sin(a),-1.15f-.15f*(i%3));
            T(s.Limb($"Root {i}",from,to,.34f,i%2==0?bark:bark*.75f,Surface.Bark,kind:Shape.Cone)).Segments=8;
            T(s.Ovoid($"Clod {i}",from.Lerp(to,.62f),SZ,.34f,.28f,clay,Surface.Plasma)).Lavish=i%2==1;
            if(i%2==0)T(s.Ovoid($"Moss {i}",at+new Vector3(.66f*MathF.Cos(a+.5f),.66f*MathF.Sin(a+.5f),.1f*(i-2)),
                new Vector3(MathF.Cos(a+.5f),MathF.Sin(a+.5f),0),.5f,.16f,moss,Surface.Plasma));
        }
        Brief(s.Light("Slam",new(0,0,.5f),4.2f,light,Surface.Starburst,1),slam-.02f,.28f,.3f);
        Brief(s.Floor("Shock",new(0,0,.14f),6.5f,main,Surface.Wave,.9f),slam,.55f,.12f);
        Brief(s.Floor("Fresh break",new(0,0,.1f),3.6f,light,Surface.Fracture,1),slam,.7f,.4f);
        for(int i=0;i<6;i++){
            float a=i*2.399963f,far=1.5f+.4f*(i%3);
            var clod=s.Add($"Thrown clod {i}",Shape.BevelBlock,default,.3f+.05f*(i%3),.24f,clay*.8f,Surface.Runestone,new(i*40,25,i*75));
            Arc(clod,new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.3f),new(far*MathF.Cos(a),far*MathF.Sin(a),.1f),1+.3f*(i%3),8);
            Brief(clod,slam+.01f*i,.5f+.05f*(i%3));clod.SwingDegrees=280;clod.Lavish=i>3;
        }
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.5f;
            var dust=s.Light($"Dust {i}",new(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.45f),2.2f,Rgb(.5f,.45f,.4f),Surface.Smoke,.5f);
            Brief(dust,slam+.03f*i,.9f,.5f);dust.Travel=SZ*.9f;dust.Lavish=i==2;
        }
        s.Lasts(slam+.95f);
        foreach(int m in c.Marks){
            var ring=c.Stage(hit,Places[m]);
            Brief(ring.Floor("Taunt ring",new(0,0,.1f),3,main,Surface.Wave,.85f),.04f,.45f,.2f);
            var brand=ring.Floor("Brand",new(0,0,.08f),2.2f,light,Surface.Corona,.85f);
            Brief(brand,.04f,.8f,.5f);brand.FadeOut=.3f;brand.SpinDegreesPerSecond=50;
            Brief(ring.Light("Jolt",new(0,0,.9f),1.9f,light,Surface.Starburst,.8f),.04f,.24f,.3f);
            var chip=ring.Add("Root chip",Shape.BevelBlock,default,.22f,.18f,bark,Surface.Runestone,new(30,20,40));
            Arc(chip,new(0,0,.2f),new(.6f,.4f,.1f),.7f,6);Brief(chip,.05f,.4f);chip.SwingDegrees=240;chip.Lavish=true;
            ring.Lasts(.9f);
        }
        Quake(c,born+.03f,.05f,.2f);Quake(c,hit,.07f,.25f);
        return born+.12f;
    }

    // ── Ogre Brute · Headbutt · brow griddle ─────────────────────────────────
    // A black iron griddle on hide straps meets the target with the ogre's brow.
    // It rings and flies off spinning.
    float F19Headbutt(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.2f,.21f,.24f),brass=Rgb(.82f,.62f,.24f),hide=Rgb(.56f,.18f,.13f);
        float hit=c.Contact;
        const float butt=.34f;
        foreach(int m in c.Marks){
            float brow=Math.Clamp(bodies.GetValueOrDefault(m,1.8f)*.8f,1.1f,2.4f);
            var s=c.Stage(hit-butt,Places[m],Heading(c.Line));
            Vector3 far=new(-1.6f,0,brow+.15f),meet=new(-.42f,0,brow);
            var pan=s.Hub("Griddle",far);
            pan.Facing=Facing.Custom;pan.Euler=new(0,90,0);
            pan.Path.AddRange([far,meet,new(-1,.5f,brow+1.3f),new(-1.9f,1.2f,brow+1.7f),new(-2.8f,1.9f,.5f)]);
            pan.PathAt.AddRange([0,butt,butt+.16f,butt+.34f,butt+.62f]);
            pan.Sizes.AddRange([(0,.3f),(.1f,1)]);
            // After the blow it tumbles end over end.
            pan.Animate=(piece,time)=>{if(time>butt)piece.Node.Basis*=new Basis(SX,(time-butt)*21);};
            Piece G(Piece part)=>On(part,pan);
            G(s.Add("Plate",Shape.Cylinder,far,1.15f,.09f,iron,Surface.Runestone)).Segments=18;
            var lip=G(s.Add("Rim",Shape.Torus,far,1.15f,1.15f,iron*.7f,Surface.Runestone));lip.Thickness=.07f;lip.Segments=20;
            G(s.Limb("Handle",far+new Vector3(0,.55f,0),far+new Vector3(0,1.05f,0),.12f,iron,Surface.Runestone));
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6;
                G(s.Ovoid($"Rivet {i}",far+new Vector3(.42f*MathF.Cos(a),.42f*MathF.Sin(a),.06f),SZ,.13f,.1f,brass,Surface.Mint)).Lavish=i%2==1;
            }
            for(int side=-1;side<=1;side+=2){
                var strap=G(s.Limb($"Strap {side}",far+new Vector3(0,side*.55f,-.05f),far+new Vector3(.25f*side,side*.75f,-.9f),.12f,hide,Surface.Plasma));
                Brief(strap,0,butt+.2f);strap.FadeOut=.1f;
            }
            // Three rings leave the plate: the clang.
            for(int k=0;k<3;k++){
                var ring=s.Add($"Ring {k}",Shape.Torus,meet,.9f,.9f,k==1?light:brass,Surface.Plain,Aim(SX),.55f);
                ring.Thickness=.05f;ring.Segments=24;
                Brief(ring,butt+.07f*k,.42f,.5f);ring.GrowTo=2.4f+.4f*k;ring.Lavish=k==2;
            }
            Brief(s.Light("Clang",meet,2.6f,Colors.White.Lerp(light,.4f),Surface.Starburst,1),butt-.02f,.24f,.3f);
            Brief(s.Floor("Shock",new(0,0,.1f),2.8f,main,Surface.Wave,.85f),butt,.42f,.2f);
            var dent=s.Floor("Dent",new(0,0,.06f),1.8f,Rgb(.03f,.03f,.04f),Surface.Veil,.6f);dent.Blend=Blend.Alpha;dent.StartAt=butt;
            s.Lasts(butt+.68f);
        }
        return hit;
    }

    // ── Ogre Brute · Belly Laugh · belly plate (Water) ───────────────────────
    // A round studded plate straps itself over the ogre's gut. He slaps it three
    // times and each slap rolls a ring of water out over the party.
    float F19BellyLaugh(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color bronze=Rgb(.15f,.3f,.52f),deepBronze=Rgb(.08f,.17f,.36f),pearl=Rgb(.6f,.6f,.62f),kelp=Rgb(.18f,.42f,.22f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),first=hit-.5f-born;
        c.Beats(formed:born+.3f,act:hit-.5f,settle:hit+.1f,end:hit+.95f);
        float tall=bodies.GetValueOrDefault(c.Who.Id,2.4f),gut=tall*.5f,girth=Math.Clamp(tall*.3f,.5f,1.1f),wide=Math.Clamp(tall*.55f,1,2);
        var s=c.Stage(born,c.Source,Heading(c.Facing));
        var navel=new Vector3(girth,0,gut);
        var plate=s.Hub("Belly plate",navel);
        plate.Facing=Facing.Custom;plate.Euler=new(0,90,0);
        plate.Path.AddRange([navel+new Vector3(2.2f,0,.8f),navel]);plate.PathAt.AddRange([0,.22f]);
        float[] slaps=[first,first+.25f,first+.5f];
        plate.Sizes.AddRange([(0,.3f),(.2f,1),(slaps[0]-.04f,1),(slaps[0],1.14f),(slaps[0]+.12f,1),(slaps[1]-.04f,1),(slaps[1],1.14f),
            (slaps[1]+.12f,1),(slaps[2]-.04f,1),(slaps[2],1.2f),(slaps[2]+.14f,1)]);
        Piece B(Piece part)=>On(part,plate);
        B(s.Add("Shield",Shape.Cylinder,navel,wide,.1f,bronze,Surface.Runestone)).Segments=20;
        B(s.Ovoid("Boss",navel+SZ*.06f,SZ,wide*.42f,.3f,deepBronze,Surface.Runestone));
        var edge=B(s.Add("Rim",Shape.Torus,navel+SZ*.03f,wide,wide,deepBronze,Surface.Runestone));edge.Thickness=.07f;edge.Segments=24;
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;
            var stud=B(s.Ovoid($"Stud {i}",navel+new Vector3(wide*.36f*MathF.Cos(a),wide*.36f*MathF.Sin(a),.08f),SZ,.15f,.12f,pearl,Surface.Ivory));
            stud.StartAt=.2f+.02f*i;stud.Lavish=i%2==1;
        }
        // The kelp straps reach back round the gut once the plate is seated.
        for(int side=-1;side<=1;side+=2){
            var strap=B(s.Limb($"Strap {side}",navel+new Vector3(0,side*wide*.48f,0),navel+new Vector3(0,side*(wide*.48f+.35f),-girth*1.1f),.13f,kelp,Surface.Plasma));
            Sprout(strap,.2f,.2f);
            B(s.Ovoid($"Buckle {side}",navel+new Vector3(0,side*wide*.48f,.02f),SZ,.2f,.14f,pearl,Surface.Ivory)).StartAt=.22f;
        }
        float reach=2*c.Marks.Max(id=>new Vector2(Places[id].X-c.Source.X,Places[id].Z-c.Source.Z).Length())+3;
        for(int k=0;k<3;k++){
            Brief(s.Light($"Slap {k}",navel+SX*.2f,1.6f+.3f*k,light,Surface.Starburst,.85f),slaps[k]-.02f,.2f,.3f);
            Brief(s.Floor($"Water ring {k}",new(0,0,.1f+.01f*k),reach,k==2?light:main,Surface.Wave,.8f),slaps[k],.6f,.12f);
            var crest=s.Floor($"Crest {k}",new(0,0,.12f),reach*.8f,pearl,Surface.Accretion,.45f);
            Brief(crest,slaps[k]+.04f,.55f,.12f);crest.Lavish=k<2;
            var note=s.Add($"Laugh {k}",Shape.Torus,navel+SX*.15f,wide*.9f,wide*.9f,light,Surface.Plain,Aim(SX),.5f);
            note.Thickness=.05f;note.Segments=24;
            Brief(note,slaps[k],.4f,.6f);note.GrowTo=2;note.Travel=SX*1.2f;note.Lavish=k==1;
        }
        var pool=s.Floor("Puddle",new(0,0,.05f),3,deepBronze*.5f,Surface.Veil,.5f);pool.Blend=Blend.Alpha;pool.FadeIn=.2f;
        s.Lasts(first+1.4f);
        foreach(int m in c.Marks){
            var wash=c.Stage(hit,Places[m]);
            Brief(wash.Floor("Wash",new(0,0,.09f),2.6f,main,Surface.Wave,.85f),.02f,.6f,.2f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.4f;
                var lift=wash.Streak($"Quicken {i}",new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.2f),new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),1.5f),.3f,i==0?pearl:light,.85f);
                Brief(lift,.04f+.05f*i,.4f);lift.Travel=SZ*.9f;lift.Lavish=i==2;
            }
            Brief(wash.Light("Heartened",new(0,0,1.1f),2,light,Surface.Starburst,.6f),.04f,.35f,.4f);
            wash.Lasts(.8f);
        }
        return born+first;
    }

    // ── Ogre Brute · Club Toss · spiked trunk club ───────────────────────────
    // A whole tree-trunk club studded with iron spikes is hurled end over end in
    // a high arc, lands head-down among the enemy and stays planted, quivering.
    float F19ClubToss(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bark=Rgb(.37f,.25f,.15f),darkBark=Rgb(.24f,.16f,.1f),iron=Rgb(.3f,.4f,.62f),lichen=Rgb(.78f,.72f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),toss=hit-.5f-born,land=hit-born;
        c.Beats(formed:born+.4f,act:hit-.5f,settle:hit+.12f,end:hit+1.25f);
        var dir=K9Dir(c);
        var s=c.Stage(born,Vector3.Zero);
        var hand=W(K9Open(c.Source+dir*1.2f,1,new Vector3(0,0,-1)))+SZ*2.9f;
        var planted=W(c.Centre)+SZ*1.55f;
        var club=s.Hub("Club",hand);
        club.Path.AddRange([hand-SZ*.8f,hand,hand]);club.PathAt.AddRange([0,.3f,toss]);
        for(int k=1;k<=10;k++){
            float f=k/10f;
            club.Path.Add(hand.Lerp(planted,f)+SZ*(4*f*(1-f)*3.2f));club.PathAt.Add(toss+(land-toss)*f);
        }
        club.Sizes.AddRange([(0,.2f),(.28f,1)]);
        // It tumbles forward about the axis across its flight and ends head-down.
        var axis=new Vector3(-(planted.Y-hand.Y),planted.X-hand.X,0);
        club.Hinge=axis.LengthSquared()<.01f?SY:axis;
        club.Turn.AddRange([(0,-25),(toss-.12f,-40),(toss,-25),(land,540)]);
        club.Animate=(piece,time)=>{if(time>land)piece.Node.Basis*=new Basis(SX,.09f*MathF.Exp(-(time-land)*5)*MathF.Sin((time-land)*38));};
        Piece K(Piece part)=>On(part,club);
        Vector3 P(float x,float y,float z)=>hand+new Vector3(x,y,z);
        K(s.Limb("Haft",P(0,0,-1.55f),P(0,0,.3f),.42f,bark,Surface.Bark)).Segments=10;
        K(s.Ovoid("Head",P(0,0,.75f),SZ,1.05f,1.7f,bark,Surface.Bark));
        K(s.Ovoid("Burl",P(.3f,.2f,.2f),SZ,.5f,.5f,darkBark,Surface.Bark));
        for(int i=0;i<3;i++){
            var wrap=K(s.Add($"Grip {i}",Shape.Torus,P(0,0,-1.35f+.22f*i),.5f,.5f,darkBark,Surface.Plain));
            wrap.Thickness=.22f;wrap.Segments=12;wrap.Lavish=i==1;
        }
        for(int i=0;i<2;i++){
            float girth=i==0?.82f:.9f;
            var hoop=K(s.Add($"Hoop {i}",Shape.Torus,P(0,0,.35f+.8f*i),girth,girth,iron,Surface.Runestone));
            hoop.Thickness=.1f;hoop.Segments=18;
        }
        for(int i=0;i<9;i++){
            float a=i*2.399963f,up=.3f+.11f*i;
            var spike=K(s.Limb($"Spike {i}",P(.4f*MathF.Cos(a),.4f*MathF.Sin(a),up),P(.82f*MathF.Cos(a),.82f*MathF.Sin(a),up+.1f),.2f,iron,Surface.Runestone,kind:Shape.Cone));
            spike.Segments=6;spike.StartAt=.12f+.02f*i;spike.Lavish=i%3==2;
        }
        K(s.Limb("Crown spike",P(0,0,1.5f),P(0,0,1.95f),.24f,iron,Surface.Runestone,kind:Shape.Cone)).Segments=6;
        for(int i=0;i<3;i++){
            float a=i*2.2f+.8f;
            K(s.Ovoid($"Lichen {i}",P(.47f*MathF.Cos(a),.47f*MathF.Sin(a),.55f+.3f*i),new Vector3(MathF.Cos(a),MathF.Sin(a),0),.4f,.14f,lichen,Surface.Plasma)).Lavish=i==2;
        }
        var target=W(c.Centre);
        var warn=s.Floor("Warning",target+SZ*.08f,c.Spread*1.6f,main,Surface.Sundial,.8f);
        Brief(warn,toss-.1f,land-toss+.1f,.5f);warn.SpinDegreesPerSecond=70;warn.FadeIn=.15f;
        var shadow=s.Floor("Shadow",target+SZ*.05f,3,Rgb(.02f,.02f,.03f),Surface.Veil,.6f);shadow.Blend=Blend.Alpha;
        Brief(shadow,toss,land-toss+.9f,.3f);
        Brief(s.Light("Heave",hand,3,light,Surface.Starburst,.7f),toss-.02f,.24f,.3f);
        s.Lasts(land+1.2f);

        var crater=c.Stage(hit,c.Centre,Heading(dir),c.Spread/3.2f);
        Fissures(crater,main,light);
        for(int i=0;i<6;i++){
            float a=i*2.399963f,far=1.4f+.4f*(i%3);
            var chip=crater.Add($"Splinter {i}",Shape.Cone,default,.16f,.6f,i%2==0?bark:lichen,Surface.Bark,new(i*35,40,i*70));
            Arc(chip,new(0,0,.5f),new(far*MathF.Cos(a),far*MathF.Sin(a),.15f),1.3f+.3f*(i%3),8);
            Brief(chip,.02f*i,.55f+.05f*(i%3));chip.SwingDegrees=360;chip.Lavish=i>3;
        }
        crater.Lasts(1.2f);
        foreach(int m in c.Marks){
            var jolt=c.Stage(hit+.05f,Places[m]);
            Brief(jolt.Light("Blast",new(0,0,.9f),2.2f,light,Surface.Starburst,.9f),0,.26f,.3f);
            Brief(jolt.Floor("Ring",new(0,0,.14f),3,main,Surface.Wave,.8f),0,.4f,.15f).Lavish=true;
            jolt.Lasts(.5f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Vector3.Up,0,.5f,6);
        Scatter(fx,c.Pal,Vector3.Up*.3f,0,.9f,40,true);
        Quake(c,hit,.1f,.35f);
        return born+toss;
    }

    // ── Ogre Brute · Iron Hide · giant breastplate (Dark) ────────────────────
    // A huge breastplate slams down in front of the ogre like a wall and is
    // shoulder-charged into the enemy line. Its plates peel off at the rivets
    // and one flies back to stand in front of each ally.
    float F19IronHide(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        // Dark iron in two violet steels that keep their shape against the grass, with wine straps.
        Color plate=Rgb(.29f,.26f,.4f),edge=Rgb(.45f,.4f,.6f),wine=Rgb(.6f,.12f,.2f),fel=Rgb(.45f,1,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),ram=hit-born;
        var dir=K9Dir(c);
        float span=new Vector3(c.Line.X,0,c.Line.Z).Length(),back=Math.Min(3.4f,Math.Max(1.4f,span-1.4f));
        float size=Math.Clamp(c.Spread/2.6f,1,1.35f),mid=1.35f*size;
        var s=c.Stage(born,c.Centre,Heading(dir));
        var stand=new Vector3(-back,0,mid);
        var wall=s.Hub("Breastplate",stand);
        wall.Path.AddRange([stand+SZ*5,stand,stand,new(-.75f,0,mid),new(-.6f,0,mid)]);
        wall.PathAt.AddRange([0,.2f,ram-.3f,ram,ram+.1f]);
        wall.Scale=size;wall.EndAtDuration=true;wall.Duration=ram+.16f;
        Piece A(Piece part)=>On(part,wall);
        Vector3 P(float x,float y,float z)=>stand+new Vector3(x,y,z);
        // A cuirass whose outline reads from both faces: two domed pectorals side by side under a collar ring,
        // three belly lames that narrow to the waist, a keel down the middle and a flared skirt of faulds.
        for(int side=-1;side<=1;side+=2){
            A(s.Ovoid($"Pectoral {side}",P(0,side*.5f,.72f),SX,1.15f,.62f,edge,Surface.Runestone));
            A(s.Limb($"Shoulder strap {side}",P(0,side*.62f,1.15f),P(-.55f,side*.8f,1.5f),.24f,wine,Surface.Plasma));
            A(s.Limb($"Side strap {side}",P(0,side*.85f,.1f),P(-.6f,side*1.05f,0),.2f,wine,Surface.Plasma)).Lavish=true;
            A(s.Limb($"Keel {side}",P(side*.24f,0,1.2f),P(side*.24f,0,-.7f),.2f,wine,Surface.Plasma)).Lavish=side<0;
        }
        var collar=A(s.Add("Collar",Shape.Torus,P(0,0,1.3f),.8f,.8f,plate,Surface.Runestone));
        collar.Thickness=.3f;collar.Segments=20;
        for(int row=0;row<3;row++)
            A(s.Add($"Lame {row}",Shape.BevelBlock,P(0,0,.08f-.34f*row),1.75f-.2f*row,.4f,row%2==0?plate:edge,Surface.Runestone,new(0,0,90)));
        for(int row=0;row<2;row++)
            A(s.Add($"Fauld {row}",Shape.BevelBlock,P(0,0,-.94f-.36f*row),1.75f-.2f*row,.42f,row==0?edge:plate,Surface.Runestone,new(0,0,90))).StartAt=.04f+.03f*row;
        // Each rivet is a stud through the plate, so it shows on the face toward the camera whichever side casts.
        for(int i=0;i<8;i++){
            float y=(i%2==0?-1:1)*(i<2?.85f:i<4?.6f:i<6?.3f:.55f),up=i<2?1:i<4?-.26f:i<6?.1f:-.94f;
            A(s.Limb($"Rivet {i}",P(-.31f,y,up),P(.31f,y,up),.26f,fel,Surface.Plasma)).Segments=8;
            A(s.Light($"Rivet light {i}",P(i/2%2==0?.42f:-.42f,y,up),.6f,fel,Surface.Spark,.9f)).Lavish=i>=4;
        }
        var scar=s.Floor("Gouge",new(-back,0,.05f),3.4f,Rgb(.03f,.02f,.05f),Surface.Veil,.7f);scar.Blend=Blend.Alpha;scar.StartAt=.2f;
        Brief(s.Floor("Drop ring",new(-back,0,.1f),4.4f,main,Surface.Wave,.85f),.2f,.45f,.2f);
        Brief(s.Light("Drop",new(-back,0,.6f),3,light,Surface.Starburst,.8f),.18f,.24f,.3f);
        Brief(s.Streak("Charge",new(-back-.6f,0,1.1f),new(-.4f,0,1.1f),2.2f,main,.7f),ram-.28f,.36f,.5f);
        Brief(s.Light("Ram",new(-.3f,0,1.2f),5.5f,light,Surface.Starburst,1),ram-.02f,.3f,.3f);
        Brief(s.Floor("Shock",new(0,0,.12f),c.Spread*2.4f,main,Surface.Wave,.9f),ram,.55f,.12f);
        Brief(s.Floor("Broken line",new(0,0,.09f),c.Spread*1.9f,fel,Surface.Fracture,.9f),ram,.9f,.4f);
        s.Lasts(ram+1);
        foreach(int m in c.Marks){
            var jolt=c.Stage(hit,Places[m],Heading(dir));
            Brief(jolt.Light("Crush",new(0,0,1),2.4f,light,Surface.Starburst,.95f),0,.26f,.3f);
            Brief(jolt.Streak("Shove",new(-.9f,0,1),new(.7f,0,1.1f),1.1f,fel,.8f),0,.3f,.5f).Lavish=true;
            jolt.Lasts(.5f);
        }
        // One plate for each ally: it tumbles home and stands in front of them.
        var guard=c.Stage(hit,Vector3.Zero);
        var from=W(c.Centre-dir*.7f)+SZ*1.3f;
        float turn=Mathf.RadToDeg(MathF.Atan2(-dir.Z,dir.X));
        int n=0;
        foreach(int ally in Places.Keys.Where(id=>(id<0)==c.Who.Enemy).Take(5)){
            var post=W(Places[ally]+dir*.9f)+SZ*.62f;
            var lame=guard.Hub($"Ward {n}",from);
            lame.Facing=Facing.Custom;lame.Euler=new(0,0,turn);
            Arc(lame,from,post,2.2f+.3f*(n%3),10);
            for(int k=0;k<=10;k++)lame.PathAt.Add(.5f*k/10f);
            lame.StartAt=.1f+.04f*n;
            lame.Animate=(piece,time)=>{if(time<.5f)piece.Node.Basis*=new Basis(SY,(.5f-time)*14);};
            On(guard.Add($"Plate {n}",Shape.BevelBlock,from,.2f,1.1f,n%2==0?plate:edge,Surface.Runestone),lame);
            On(guard.Limb($"Thong {n}",from+new Vector3(-.1f,0,.5f),from+new Vector3(-.3f,0,-.5f),.1f,wine,Surface.Plasma),lame).Lavish=true;
            On(guard.Ovoid($"Rivet {n}",from+new Vector3(.12f,0,.3f),SX,.16f,.12f,fel,Surface.Plasma),lame);
            On(guard.Light($"Ward light {n}",from+new Vector3(.2f,0,.3f),.6f,fel,Surface.Spark,.9f),lame);
            Brief(guard.Floor($"Ward ring {n}",W(Places[ally])+SZ*.1f,2.4f,fel,Surface.Wave,.8f),.6f+.04f*n,.45f,.2f);
            Brief(guard.Light($"Set {n}",post,1.6f,light,Surface.Starburst,.7f),.58f+.04f*n,.22f,.3f).Lavish=true;
            n++;
        }
        guard.Lasts(1.15f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Vector3.Up,0,.5f,6);
        Scatter(fx,c.Pal,Vector3.Up*.5f,0,.8f,36,true);
        Quake(c,born+.2f,.07f,.2f);
        return hit;
    }

    // ── Thorn Satyr · Horn Curse · curled ram horn ───────────────────────────
    // A curled ram horn forms at the satyr's lips and is blown once. A smoke
    // ring rolls from its mouth, closes round the target like a collar and the
    // horn crumbles to bark.
    float F20HornCurse(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ivory=Rgb(.6f,.56f,.45f),smoke=Rgb(.56f,.36f,.82f),moss=Rgb(.3f,.5f,.2f),bark=Rgb(.34f,.24f,.16f);
        float hit=c.Contact,born=.05f,blow=Math.Max(.2f,hit-.3f)-born,land=hit-born;
        c.Beats(formed:born+.18f,act:born+blow,settle:hit+.08f,end:hit+.7f);
        var dir=K9Dir(c);
        float yaw=Heading(dir),lips=Math.Clamp(bodies.GetValueOrDefault(c.Who.Id,2)*.8f,1,2.3f);
        var s=c.Stage(born,c.Source,yaw);
        var mouth=new Vector3(.75f,.12f,lips-.1f);
        var core=mouth+SZ*.36f;
        var horn=s.Hub("Horn",core);
        horn.Sizes.AddRange([(0,.2f),(.14f,1),(blow-.04f,1),(blow+.03f,1.18f),(blow+.16f,1)]);
        horn.EndAtDuration=true;horn.Duration=land+.06f;
        // The spiral winds back and up from the mouth, thinning as it goes.
        Vector3 Curl(int k){float a=-k*.72f,r=.36f-.04f*k;return core+new Vector3(r*MathF.Sin(a),0,-r*MathF.Cos(a));}
        for(int k=1;k<=6;k++){
            On(s.Limb($"Curl {k}",Curl(k-1),Curl(k),.3f-.036f*k,k%3==0?ivory*.8f:ivory,Surface.Ivory,kind:k==6?Shape.Cone:Shape.Cylinder),horn).Segments=10;
            if(k<6)On(s.Ovoid($"Joint {k}",Curl(k),SY,.3f-.036f*k,.3f-.036f*k,ivory,Surface.Ivory),horn).Lavish=k%2==0;
        }
        On(s.Limb("Bell",Curl(0)+SX*.26f,Curl(0)-SX*.02f,.5f,ivory,Surface.Ivory,kind:Shape.Cone),horn);
        for(int k=0;k<2;k++){
            var band=On(s.Add($"Moss {k}",Shape.Torus,Curl(1+2*k),.34f-.07f*k,.34f-.07f*k,moss,Surface.Plain,Aim(Curl(1+2*k)-Curl(2*k))),horn);
            band.Thickness=.2f;band.Segments=12;
        }
        var from=mouth+SX*.3f;
        Brief(s.Light("Note",from,1.5f,smoke,Surface.Starburst,.7f),blow-.02f,.22f,.3f);
        foreach(int m in c.Marks){
            var neck=F18Local(c.Source,yaw,Places[m])+SZ*Math.Clamp(bodies.GetValueOrDefault(m,1.8f)*.72f,.9f,2.2f);
            var puff=s.Add($"Smoke ring {m}",Shape.Torus,from,.5f,.5f,smoke,Surface.Plain,Aim(neck-from),.6f);
            puff.Thickness=.14f;puff.Segments=24;
            puff.Path.AddRange([from,neck-(neck-from).Normalized()*.2f]);
            Brief(puff,blow,land-blow);puff.GrowTo=2.8f;puff.FadeOut=.08f;
            var wake=s.Light($"Smoke wake {m}",from,1.1f,smoke,Surface.Smoke,.5f);
            wake.Path.AddRange([from,neck]);Brief(wake,blow+.03f,land-blow);wake.Lavish=true;
            // The ring settles level round the neck and draws tight.
            var collar=s.Add($"Collar {m}",Shape.Torus,neck,1.5f,1.5f,smoke,Surface.Plain,default,.7f);
            collar.Thickness=.1f;collar.Segments=24;
            Brief(collar,land-.02f,.5f);collar.GrowTo=.5f;
            Brief(s.Light($"Curse {m}",neck,1.7f,light,Surface.Starburst,.85f),land-.02f,.22f,.3f);
            Brief(s.Floor($"Hex ring {m}",neck with{Z=.1f},2.2f,main,Surface.Wave,.8f),land,.4f,.2f);
        }
        for(int i=0;i<5;i++){
            var chip=s.Add($"Bark {i}",Shape.BevelBlock,core+new Vector3(.2f*MathF.Cos(i*1.4f),.1f*MathF.Sin(i*2.3f),.2f*MathF.Sin(i*1.4f)),.16f+.03f*(i%2),.1f,i%2==0?bark:ivory*.7f,Surface.Bark,new(i*50,30,i*80));
            Brief(chip,land+.05f+.01f*i,.42f);chip.Travel=new Vector3(.15f*(i-2),0,-(lips-.1f));chip.SwingDegrees=260;chip.Lavish=i>2;
        }
        Brief(s.Light("Horn dust",core,1.1f,Rgb(.5f,.44f,.36f),Surface.Smoke,.45f),land+.04f,.45f,.5f);
        s.Lasts(land+.6f);
        return born+blow;
    }

    // ── Thorn Satyr · Canker Rose · canker rosebush ──────────────────────────
    // A blighted rosebush breaks up through the turf among the enemy and its
    // swollen hips ripen in a second. The hips split and a mote of rot drifts
    // onto each foe, leaving the bush black and bare.
    float F20CankerRose(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color lime=Rgb(.55f,.8f,.2f),hip=Rgb(.86f,.2f,.55f),cane=Rgb(.17f,.11f,.08f),rot=Rgb(.5f,.42f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),ripe=hit-.42f-born,split=hit-.24f-born,land=hit-born;
        c.Beats(formed:born+.42f,act:hit-.24f,settle:hit+.1f,end:hit+1);
        var seat=K9Open(c.Centre,1.7f,new Vector3(0,0,-1));
        var s=c.Stage(born,seat);
        Ground(s,Vector3.Zero,2.8f,main,light,false,land+.95f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2,.04f,.3f,land+.55f,.35f);
        Piece R(Piece part)=>On(part,rise);
        R(s.Ovoid("Crown",new(0,0,.12f),SZ,.7f,.4f,cane,Surface.Bark));
        // Where cane number i ends, in the bush's own frame.
        Vector3 Tip(int i){float a=i*MathF.Tau/6+.2f;return new Vector3(MathF.Cos(a),MathF.Sin(a),0)*((.55f+.2f*(i%2))*1.25f)+SZ*(1.25f+.3f*(i%3));}
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.2f;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            Vector3 tip=Tip(i),knee=new Vector3(tip.X*.4f,tip.Y*.4f,tip.Z*.6f);
            R(s.Limb($"Cane {i}",new(0,0,.05f),knee,.13f,cane,Surface.Bark)).StartAt=.03f*i;
            R(s.Limb($"Arch {i}",knee,tip,.1f,cane,Surface.Bark)).StartAt=.03f*i+.04f;
            R(s.Limb($"Thorn {i}",knee,knee+radial*.2f+SZ*.12f,.09f,cane*1.6f,Surface.Bark,kind:Shape.Cone)).Lavish=i%2==1;
            for(int k=0;k<2;k++){
                var leaf=R(K9Card(s,$"Leaf {i}/{k}",knee.Lerp(tip,.3f+.5f*k),.42f,.6f,lime,Surface.Leaf,new(50+30*k,0,Mathf.RadToDeg(a)+70*k)));
                Brief(leaf,.1f+.03f*i,land-.02f-.03f*i);leaf.FadeOut=.2f;leaf.Sizes.AddRange([(0,.2f),(.2f,1)]);leaf.Lavish=k==1&&i%2==0;
            }
            // The hip swells, then splits into two husks that drop.
            var fruit=R(s.Ovoid($"Hip {i}",tip,SZ,.34f,.42f,hip,Surface.Plasma));
            fruit.StartAt=.2f+.03f*i;fruit.EndAtDuration=true;fruit.Duration=split+.02f*i-fruit.StartAt;fruit.FadeOut=0;
            fruit.Sizes.AddRange([(0,.25f),(ripe-fruit.StartAt,.5f),(ripe-fruit.StartAt+.16f,1.25f)]);
            for(int side=-1;side<=1;side+=2){
                var husk=s.Add($"Husk {i}/{side}",Shape.Cone,tip,.3f,.36f,hip*.8f,Surface.Plasma,new(side*70,0,Mathf.RadToDeg(a)));
                Brief(husk,split+.02f*i,.4f);husk.Travel=radial*(.25f*side)+new Vector3(0,0,.1f-tip.Z);husk.SwingDegrees=200;husk.Lavish=side>0;
            }
            Brief(s.Light($"Split {i}",tip,1.1f,light,Surface.Starburst,.8f),split+.02f*i-.02f,.2f,.3f).Lavish=i%2==1;
        }
        int n=0;
        foreach(int m in c.Marks){
            var start=Tip(n%6);
            var chest=W(Places[m]-seat)+SZ*Math.Clamp(bodies.GetValueOrDefault(m,1.8f)*.6f,.9f,1.9f);
            var mote=s.Light($"Rot mote {n}",start,.7f,rot,Surface.Spark,1);
            Arc(mote,start,chest,.9f,10);Brief(mote,split+.03f,land-split-.03f);mote.FadeOut=.06f;
            var haze=s.Light($"Rot trail {n}",start,1,Rgb(.25f,.3f,.1f),Surface.Smoke,.5f);
            haze.Blend=Blend.Alpha;Arc(haze,start,chest,.9f,10);Brief(haze,split+.06f,land-split-.03f);haze.Lavish=true;
            Brief(s.Light($"Canker {n}",chest,1.9f,light,Surface.Starburst,.85f),land-.02f,.24f,.3f);
            Brief(s.Floor($"Blight ring {n}",chest with{Z=.1f},2.6f,main,Surface.Wave,.8f),land,.45f,.2f);
            var pall=s.Light($"Pall {n}",chest,2,Rgb(.2f,.24f,.08f),Surface.Smoke,.5f);
            pall.Blend=Blend.Alpha;Brief(pall,land+.02f,.7f,.6f);pall.Travel=SZ*.5f;pall.Lavish=true;
            n++;
        }
        s.Lasts(land+.95f);
        return born+split;
    }

    // ── Thorn Satyr · Spirit Tap · banded drinking horn ──────────────────────
    // A silver-banded drinking horn on a tripod stands up beside the target and
    // tips its mouth toward it, drawing out pale wisps. It swings on its pivot
    // to face the satyr and pours the light back along the ground.
    float F20SpiritTap(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ox=Rgb(.46f,.1f,.1f),silver=Rgb(.5f,.6f,.78f),wisp=Rgb(.7f,1,.76f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.92f),sip=hit-.36f-born,land=hit-born;
        c.Beats(formed:born+.36f,act:hit-.36f,settle:hit+.1f,end:hit+1.05f);
        var dir=K9Dir(c);
        const float up=.14f;
        foreach(int m in c.Marks){
            var spot=K9Open(Places[m],1.3f,new Vector3(0,0,-.5f)-dir);
            float yaw=Heading(Places[m]-spot);
            var foe=F18Local(spot,yaw,Places[m])+SZ*Math.Clamp(bodies.GetValueOrDefault(m,1.8f)*.6f,.9f,1.9f);
            var home=F18Local(spot,yaw,c.Source);
            float swing=Mathf.RadToDeg(MathF.Atan2(home.Y,home.X));
            var s=c.Stage(born,spot,yaw);
            var stain=s.Floor("Shade",new(0,0,.05f),1.9f,Rgb(.03f,.02f,.03f),Surface.Veil,.6f);stain.Blend=Blend.Alpha;stain.FadeIn=.15f;
            var apex=new Vector3(0,0,1.05f);
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.5f;
                Sprout(s.Limb($"Leg {i}",apex,new(.55f*MathF.Cos(a),.55f*MathF.Sin(a),0),.09f,silver,Surface.Runestone),.03f*i,.18f);
                s.Ovoid($"Foot {i}",new(.55f*MathF.Cos(a),.55f*MathF.Sin(a),.05f),SZ,.16f,.1f,silver,Surface.Runestone).StartAt=.16f+.03f*i;
            }
            s.Ovoid("Pivot",apex,SZ,.24f,.24f,silver,Surface.Runestone).StartAt=.12f;
            // Two joints: the pivot swings the horn round and the cradle tips its mouth.
            var turn=s.Hub("Swing",apex);
            turn.StartAt=up;
            turn.Hinge=SZ;turn.Turn.AddRange([(0,0),(land+.04f-up,0),(land+.24f-up,swing)]);
            turn.Sizes.AddRange([(0,.15f),(.2f,1)]);
            var tip=On(s.Hub("Tip",apex+SZ*.2f),turn);
            tip.Hinge=SY;tip.Turn.AddRange([(0,-28),(sip-up-.1f,-28),(sip-up+.06f,12),(land-up,12),(land+.04f-up,-10),(land+.26f-up,-10),(land+.4f-up,26)]);
            var o=apex+SZ*.2f;
            Vector3 lipAt=o+new Vector3(.5f,0,.1f),waist=o+new Vector3(-.42f,0,.02f),tail=o+new Vector3(-.75f,0,.22f);
            On(s.Limb("Horn",lipAt,waist,.46f,ox,Surface.Ivory,kind:Shape.Cone),tip).Segments=14;
            On(s.Limb("Curl",waist+(lipAt-waist)*.12f,tail,.16f,ox*.8f,Surface.Ivory,kind:Shape.Cone),tip);
            for(int k=0;k<3;k++){
                float f=.08f+.3f*k,girth=.46f*(1-f)+.03f;
                var band=On(s.Add($"Band {k}",Shape.Torus,lipAt.Lerp(waist,f),girth,girth,silver,Surface.Runestone,Aim(lipAt-waist)),tip);
                band.Thickness=.14f;band.Segments=16;band.Lavish=k==1;
            }
            var glow=On(s.Light("Draught",lipAt,.7f,wisp,Surface.Spark,.9f),tip);
            glow.StartAt=sip+.1f;glow.FadeIn=.2f;
            for(int k=0;k<4;k++){
                var thread=s.Light($"Wisp {k}",foe,.6f-.08f*k,wisp,Surface.Spark,1);
                Arc(thread,foe+new Vector3(0,.2f*(k-1.5f),.2f*(k%2)),lipAt,.3f+.15f*k,10);
                Brief(thread,sip+.07f*k,land-sip-.06f*k);thread.Lavish=k==3;
            }
            Brief(s.Light("Tapped",foe,2,light,Surface.Starburst,.9f),land-.03f,.24f,.3f);
            Brief(s.Floor("Tap ring",foe with{Z=.1f},2.6f,main,Surface.Wave,.8f),land,.42f,.2f);
            // The pour: down from the mouth and along the floor to the satyr.
            float rad=Mathf.DegToRad(swing);
            var spill=new Vector3(.45f*MathF.Cos(rad),.45f*MathF.Sin(rad),.1f);
            var feet=home with{Z=.1f};
            var stream=s.Streak("Pour",spill,feet,.34f,wisp,.75f);
            Brief(stream,land+.3f,.55f);stream.FadeIn=.1f;
            Brief(s.Streak("Spill",spill with{Z=1.2f},spill,.2f,wisp,.8f),land+.26f,.4f);
            var gift=s.Light("Returned",spill,.8f,wisp,Surface.Spark,1);
            gift.Path.AddRange([spill,feet,feet+SZ*1.1f]);gift.PathAt.AddRange([0,.3f,.42f]);
            Brief(gift,land+.32f,.46f);
            Brief(s.Light("Quickened",feet+SZ*1.1f,2.2f,wisp,Surface.Starburst,.85f),land+.72f,.26f,.3f);
            Brief(s.Floor("Gain ring",feet,2.6f,wisp,Surface.Wave,.75f),land+.72f,.42f,.2f).Lavish=true;
            s.Lasts(land+1.05f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Vector3.Up,0,.35f,4);
        return born+sip;
    }

    // ── Thorn Satyr · Briar Lash · reed thorn whip (Water) ───────────────────
    // A long whip of river reed set with pearl thorns uncoils round the target.
    // It wraps a pearl ward disc and rips it away in two halves that sink into
    // a puddle.
    float F20BriarLash(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color kelp=Rgb(.2f,.46f,.26f),pearl=Rgb(.6f,.6f,.63f),deep=Rgb(.08f,.18f,.5f);
        float hit=c.Contact;
        const float crack=.4f;
        foreach(int m in c.Marks){
            float chest=Math.Clamp(bodies.GetValueOrDefault(m,1.8f)*.6f,.9f,1.9f);
            var s=c.Stage(hit-crack,Places[m],Heading(c.Line));
            var puddle=s.Floor("Puddle",new(0,0,.05f),2.6f,deep*.4f,Surface.Veil,.75f);puddle.Blend=Blend.Alpha;puddle.FadeIn=.15f;
            var whirl=s.Floor("Whirl",new(0,0,.07f),2.8f,light,Surface.Accretion,.55f);whirl.FadeIn=.2f;whirl.SpinDegreesPerSecond=-70;
            Brief(s.Floor("Ripple",new(0,0,.09f),3,main,Surface.Wave,.7f),crack+.3f,.5f,.3f).Lavish=true;
            // The whole whip jerks back toward the hand on the rip.
            var lash=s.Hub("Whip",new(0,0,chest));
            lash.Path.AddRange([new(0,0,chest),new(0,0,chest),new(-.9f,0,chest+.2f)]);
            lash.PathAt.AddRange([0,crack,crack+.14f]);
            lash.EndAtDuration=true;lash.Duration=crack+.3f;
            var pts=new List<Vector3>{new(-2,.2f,chest+.35f),new(-1.3f,.12f,chest+.2f)};
            for(int k=0;k<=9;k++){
                float a=MathF.PI-k*.78f,r=.62f-.012f*k;
                pts.Add(new(r*MathF.Cos(a),r*MathF.Sin(a),chest+.12f-.03f*k));
            }
            for(int k=1;k<pts.Count;k++){
                var reed=On(s.Limb($"Reed {k}",pts[k-1],pts[k],.11f-.005f*k,k%2==0?kelp:kelp*.8f,Surface.Bark,kind:k==pts.Count-1?Shape.Cone:Shape.Cylinder),lash);
                reed.Segments=8;reed.StartAt=.1f+.022f*k;
                if(k%2==1)continue;
                var mid=(pts[k-1]+pts[k])*.5f;
                var outward=new Vector3(mid.X,mid.Y,0).Normalized();
                var thorn=On(s.Limb($"Pearl thorn {k}",mid,mid+outward*.2f+SZ*.06f,.1f,pearl,Surface.Ivory,kind:Shape.Cone),lash);
                thorn.StartAt=.12f+.022f*k;thorn.Lavish=k%4==0;
            }
            var ward=s.Light("Ward",new(-.4f,0,chest),1.5f,pearl,Surface.Sundial,.8f);
            Brief(ward,.06f,crack-.06f);ward.FadeIn=.1f;ward.FadeOut=.02f;
            for(int side=-1;side<=1;side+=2){
                var half=s.Add($"Ward half {side}",Shape.Disc,default,.75f,1.4f,pearl,Surface.Stud,new(0,0,90),.8f);
                Arc(half,new(-.4f,side*.3f,chest),new(-.9f,side*1.1f,.08f),.5f,8);
                Brief(half,crack,.5f);half.SwingDegrees=side*160;half.MirrorX=side>0;
                Brief(s.Floor($"Sink {side}",new(-.9f,side*1.1f,.09f),1.2f,light,Surface.Wave,.7f),crack+.45f,.4f,.3f).Lavish=side>0;
            }
            Brief(s.Streak("Rip",new(.3f,0,chest),new(-1.6f,0,chest+.3f),.7f,light,.9f),crack-.02f,.26f,.5f);
            Brief(s.Light("Torn",new(-.3f,0,chest),2.4f,Colors.White.Lerp(light,.4f),Surface.Starburst,.95f),crack-.02f,.24f,.3f);
            Brief(s.Floor("Ring",new(0,0,.11f),2.8f,main,Surface.Wave,.85f),crack,.42f,.2f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.6f;
                var drop=s.Light($"Drop {i}",new(-.3f,0,chest),.4f,pearl,Surface.Spark,.9f);
                Arc(drop,new(-.3f,0,chest),new(-.3f+.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.6f,8);
                Brief(drop,crack+.01f*i,.42f);drop.Lavish=i%2==1;
            }
            s.Lasts(crack+.9f);
        }
        return hit;
    }

    // ── Thorn Satyr · Thorn Garden · thorn labyrinth ─────────────────────────
    // Low walls of rose cane grow out of the ground in rings under the whole
    // enemy line and close ring by ring around their legs. The blossoms open
    // and drink a mote from each foe, then the canes wither flat.
    float F20ThornGarden(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color cane=Rgb(.12f,.32f,.15f),rose=Rgb(.86f,.14f,.26f),straw=Rgb(.86f,.76f,.3f),spur=Rgb(.3f,.2f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),close=hit-.3f-born,land=hit-born;
        c.Beats(formed:born+.62f,act:hit-.3f,settle:hit+.12f,end:hit+1.2f);
        float size=Math.Clamp(c.Spread/3,1,1.5f);
        var s=c.Stage(born,c.Centre,0,size);
        Ground(s,Vector3.Zero,6,main,light,false,land+1.15f);
        float[] radii=[2.9f,2.1f,1.3f];
        int order=0;
        for(int ring=0;ring<3;ring++){
            int count=10-2*ring;
            float r=radii[ring],shut=close+.1f*ring;
            // Each ring draws in a fifth on its own beat, outermost first, and sinks at the end.
            var hoop=s.Hub($"Ring {ring}",Vector3.Zero);
            hoop.Sizes.AddRange([(0,1),(shut,1),(shut+.14f,.8f),(land+.55f,.8f)]);
            hoop.Path.AddRange([Vector3.Zero,Vector3.Zero,-SZ*.9f]);hoop.PathAt.AddRange([0,land+.6f,land+1.05f]);
            for(int i=0;i<count;i++){
                float a=i*MathF.Tau/count+ring*.4f,b=(i+1)*MathF.Tau/count+ring*.4f;
                Vector3 near=new(r*MathF.Cos(a),r*MathF.Sin(a),.3f),next=new(r*MathF.Cos(b),r*MathF.Sin(b),.3f+.12f*((i+ring)%2));
                float wait=.06f+.022f*order++;
                Sprout(On(s.Limb($"Cane {ring}/{i}",near,next,.17f,(i+ring)%2==0?cane:cane*.8f,Surface.Bark),hoop),wait,.16f);
                var post=On(s.Limb($"Stake {ring}/{i}",near with{Z=-.1f},near with{Z=.62f},.1f,cane*.7f,Surface.Bark,kind:Shape.Cone),hoop);
                post.StartAt=wait;post.Lavish=i%2==1;
                if(i%2==1)continue;
                var thorn=On(s.Limb($"Thorn {ring}/{i}",(near+next)*.5f,(near+next)*.5f+new Vector3(MathF.Cos(a),MathF.Sin(a),.5f)*.26f,.1f,spur,Surface.Bark,kind:Shape.Cone),hoop);
                thorn.StartAt=wait+.05f;thorn.Lavish=true;
                var bloom=On(s.Ovoid($"Rose {ring}/{i}",near with{Z=.72f},SZ,.44f,.32f,rose,Surface.Plasma),hoop);
                bloom.StartAt=wait+.1f;bloom.Sizes.AddRange([(0,.3f),(land-.12f-wait,.3f),(land+.02f-wait,1.2f)]);
                var eye=On(s.Ovoid($"Stamen {ring}/{i}",near with{Z=.9f},SZ,.16f,.12f,straw,Surface.Plasma),hoop);
                eye.StartAt=land;eye.Lavish=i%4==2;
            }
        }
        Brief(s.Floor("Garden ring",new(0,0,.12f),7.5f,main,Surface.Wave,.9f),close,.6f,.15f);
        Brief(s.Light("Bloom",new(0,0,.9f),5,light,Surface.Starburst,.8f),land-.02f,.3f,.3f);
        foreach(int m in c.Marks){
            var feet=W(Places[m]-c.Centre)/size;
            float reach=new Vector2(feet.X,feet.Y).Length();
            var outward=reach>.2f?new Vector3(feet.X,feet.Y,0)/reach:SX;
            // A blossom of its own opens beside each foe, drinks and shuts.
            var cup=feet+outward*.55f+SZ*.75f;
            var drinker=s.Ovoid($"Drinker {m}",cup,SZ,.5f,.36f,rose,Surface.Plasma);
            drinker.StartAt=land-.05f;drinker.Sizes.AddRange([(0,.2f),(.14f,1.3f),(.5f,1.3f),(.62f,.3f)]);
            drinker.EndAtDuration=true;drinker.Duration=.66f;
            Brief(s.Ovoid($"Drinker eye {m}",cup+SZ*.2f,SZ,.18f,.12f,straw,Surface.Plasma),land+.05f,.5f);
            var chest=feet+SZ*(Math.Clamp(bodies.GetValueOrDefault(m,1.8f)*.6f,.9f,1.9f)/size);
            for(int k=0;k<2;k++){
                var mote=s.Light($"Mote {m}/{k}",chest,.6f-.15f*k,k==0?light:straw,Surface.Spark,1);
                Arc(mote,chest,cup,.5f+.3f*k,8);Brief(mote,land+.05f+.1f*k,.36f);mote.Lavish=k==1;
            }
            Brief(s.Light($"Snared {m}",chest,2,light,Surface.Starburst,.85f),land-.02f,.24f,.3f);
            for(int k=0;k<3;k++){
                float a=k*MathF.Tau/3+.5f;
                var bind=s.Limb($"Bind {m}/{k}",feet+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),0),feet+new Vector3(.2f*MathF.Cos(a+1),.2f*MathF.Sin(a+1),.7f),.1f,cane,Surface.Bark,kind:Shape.Cone);
                bind.StartAt=land-.12f+.03f*k;bind.Sizes.AddRange([(0,.1f),(.14f,1)]);bind.EndAtDuration=true;bind.Duration=.75f;bind.Lavish=k==2;
            }
            Brief(s.Floor($"Snare ring {m}",feet+SZ*.1f,2.6f,main,Surface.Wave,.8f),land,.45f,.2f);
        }
        s.Lasts(land+1.15f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Vector3.Up*.6f,0,.4f,4);
        Scatter(fx,c.Pal,Vector3.Up*.3f,0,.8f,24);
        Quake(c,born+close,.04f,.3f);
        return born+close;
    }

    // ── Thorn Satyr · Night Sap · sunthistle (Light) ─────────────────────────
    // A great marble-white thistle rises on a thorned stalk behind the enemy and
    // its head bursts open. A gold seed strikes each foe, swells with light and
    // floats back as thistledown to settle on the satyr.
    float F20NightSap(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color marble=Rgb(.6f,.59f,.56f),grey=Rgb(.44f,.45f,.47f),gold=Rgb(.95f,.74f,.24f),sky=Rgb(.68f,.88f,1),haze=Rgb(.42f,.58f,.72f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.28f),burst=hit-.34f-born,land=hit-born;
        c.Beats(formed:born+.58f,act:hit-.34f,settle:hit+.12f,end:hit+1.25f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Centre+dir*1.7f+new Vector3(0,0,-.6f),1.3f,new Vector3(0,0,-1));
        const float size=1.1f,crown=2.3f;
        var s=c.Stage(born,seat,0,size);
        Ground(s,Vector3.Zero,3,main,light,false,land+1.2f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.4f,.04f,.4f,land+.75f,.4f);
        Piece R(Piece part)=>On(part,rise);
        Vector3[] spine=[new(0,0,-.3f),new(.1f,.05f,.7f),new(-.05f,0,1.35f),new(0,0,1.9f)];
        for(int j=1;j<spine.Length;j++){
            R(s.Limb($"Stalk {j}",spine[j-1],spine[j],.3f-.05f*j,j%2==0?grey:marble,Surface.Ivory));
            var bud=spine[j-1].Lerp(spine[j],.6f);
            for(int k=0;k<2;k++){
                float a=j*1.9f+k*MathF.PI;
                var thorn=R(s.Limb($"Thorn {j}/{k}",bud,bud+new Vector3(.34f*MathF.Cos(a),.34f*MathF.Sin(a),.16f),.12f,gold,Surface.Mint,kind:Shape.Cone));
                thorn.StartAt=.2f+.04f*j;thorn.Lavish=k==1;
            }
            R(K9Card(s,$"Leaf {j}",spine[j-1].Lerp(spine[j],.3f),.6f,1.2f,grey,Surface.Leaf,new(j%2==0?-58:58,0,j*100)))
                .Sizes.AddRange([(0,.15f),(.2f+.05f*j,.15f),(.45f+.05f*j,1)]);
        }
        var head=new Vector3(0,0,crown);
        var globe=R(s.Ovoid("Head",head,SZ,1.15f,1.25f,marble,Surface.Ivory));
        globe.StartAt=.3f;globe.Sizes.AddRange([(0,.3f),(.25f,1),(burst-.36f,1),(burst-.3f,1.2f),(burst-.1f,.95f)]);
        for(int i=0;i<10;i++){
            float a=i*MathF.Tau/10,lift=i%2==0?-.25f:.05f;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var bract=R(s.Limb($"Bract {i}",head+radial*.45f+SZ*lift,head+radial*.86f+SZ*(lift+.32f),.26f,i%2==0?gold:grey,i%2==0?Surface.Mint:Surface.Ivory,kind:Shape.Cone));
            bract.Segments=6;bract.StartAt=.34f+.02f*i;bract.Lavish=i%2==1;
        }
        // The tuft stands closed on the crown and throws open on the burst.
        for(int i=0;i<9;i++){
            float a=i*MathF.Tau/9+.2f;
            var foot=head+new Vector3(.16f*MathF.Cos(a),.16f*MathF.Sin(a),.5f);
            var plume=R(s.Limb($"Plume {i}",foot,foot+SZ*(1+.12f*(i%3)),.16f,i%3==0?gold:haze,Surface.Ivory,kind:Shape.Cone));
            plume.Segments=6;plume.StartAt=.4f+.015f*i;
            plume.Hinge=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            plume.Turn.AddRange([(0,7),(burst-plume.StartAt-.05f,7),(burst-plume.StartAt+.08f,64),(land+.5f-plume.StartAt,58)]);
        }
        var sun=R(s.Light("Sunheart",head+SZ*.5f,2.4f,gold,Surface.Corona,.75f));sun.StartAt=burst;sun.FadeIn=.1f;
        Brief(s.Light("Burst",head+SZ*.6f,5,Colors.White.Lerp(gold,.4f),Surface.Starburst,1),burst-.02f,.3f,.3f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            var fluff=s.Light($"Fluff {i}",head+SZ*.8f,.5f,sky,Surface.Spark,.8f);
            Brief(fluff,burst+.02f*i,.7f);fluff.Travel=new Vector3(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.9f);fluff.Lavish=i%2==1;
        }
        s.Lasts(land+1.2f);

        // Seeds out and thistledown home, in world axes.
        var air=c.Stage(born,Vector3.Zero);
        var top=W(seat)+SZ*((crown+.6f)*size);
        var breast=W(c.Source)+SZ*Math.Clamp(bodies.GetValueOrDefault(c.Who.Id,2)*.65f,.9f,2.2f);
        int n=0;
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*Math.Clamp(bodies.GetValueOrDefault(m,1.8f)*.6f,.9f,1.9f);
            float arch=1.1f+.2f*(n%3),flight=land-burst-.03f*n,drift=1.4f+.3f*(n%2);
            var seed=air.Ovoid($"Seed {n}",top,SZ,.2f,.34f,gold,Surface.Mint);
            Arc(seed,top,chest,arch,10);Brief(seed,burst+.03f*n,flight);seed.FadeOut=0;seed.SwingDegrees=500;
            var streak=air.Light($"Seed light {n}",top,.8f,gold,Surface.Spark,1);
            Arc(streak,top,chest,arch,10);Brief(streak,burst+.03f*n,flight);streak.FadeOut=.04f;
            var swell=air.Light($"Swell {n}",chest,.7f,gold,Surface.Corona,.9f);
            Brief(swell,land-.02f,.42f);swell.GrowTo=3;swell.FadeOut=.15f;
            Brief(air.Light($"Sting {n}",chest,2.2f,light,Surface.Starburst,.9f),land-.02f,.24f,.3f);
            Brief(air.Floor($"Sap ring {n}",W(Places[m])+SZ*.1f,2.8f,main,Surface.Wave,.8f),land,.45f,.2f);
            var down=air.Light($"Thistledown {n}",chest,1.1f,sky,Surface.Starburst,.9f);
            Arc(down,chest,breast,drift,12);Brief(down,land+.3f+.04f*n,.62f);down.FadeOut=.1f;down.SpinDegreesPerSecond=90;
            var tuft=air.Add($"Down tuft {n}",Shape.Rect,chest,.5f,.6f,Rgb(.56f,.58f,.6f),Surface.Feather,new(20,0,40*n));
            Arc(tuft,chest,breast,drift,12);Brief(tuft,land+.3f+.04f*n,.62f);tuft.SwingDegrees=140;tuft.Lavish=true;
            n++;
        }
        Brief(air.Light("Settled",breast,2.6f,gold,Surface.Starburst,.85f),land+.92f,.28f,.3f);
        Brief(air.Floor("Fed ring",W(c.Source)+SZ*.1f,3,light,Surface.Wave,.8f),land+.92f,.45f,.2f);
        air.Lasts(land+1.25f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Vector3.Up,0,.45f,5);
        return born+burst;
    }
}
