using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The family moves of the Laughing Hyena (87), the Jungle Tiger (88) and the Sea
// Serpent (89): a scavenger's den of thorn, bone and sinew, an overgrown jungle
// shrine, and the deep sea. Each subject is written in its own three colours and
// the caster's element regrades them, except the moves one element owns.
public partial class Valley
{
    static Sculptor[] Moves29Table()=>[
        new("kind:87:0","acacia thornbranch",(v,c)=>v.F87ThornDrag(c),.05f,CastMode.Close),
        new("shelf:kind:87:1:Howl","knucklebone rattle",(v,c)=>v.F87Cackle(c),0),
        new("shelf:kind:87:1:Drain","sinew lariat",(v,c)=>v.F87Mockery(c),.07f),
        new("kind:87:1:Rip","bleached gazelle horns",(v,c)=>v.F87ScrapBite(c),.11f,CastMode.Close),
        new("kind:87:2:DrainLife","meat-drying rack",(v,c)=>v.F87Scavenger(c),.16f),
        new("kind:88:0","amber fangs",(v,c)=>v.F88TigerBite(c),.06f,CastMode.Close),
        new("shelf:kind:88:1:Howl","jungle gong",(v,c)=>v.F88JungleRoar(c),0),
        new("kind:88:1:Rip","stripe crescents",(v,c)=>v.F88StripeSlash(c),.1f,CastMode.Close),
        new("kind:88:2:Ambush","fiddlehead ferns",(v,c)=>v.F88Predator(c),.2f,CastMode.Close),
        new("kind:88:2:Execute","obsidian altar",(v,c)=>v.F88KillingBite(c),.24f,CastMode.Close),
        new("shelf:kind:89:0","black pearl",(v,c)=>v.F89PearlSpit(c),.04f),
        new("shelf:kind:89:1:Gust","sail fin",(v,c)=>v.F89FinWake(c),.1f),
        new("kind:89:1:Drain","kelp windlass",(v,c)=>v.F89Undercurrent(c),.07f),
        new("shelf:kind:89:1:Volley","swordfish",(v,c)=>v.F89SeaSpears(c),.1f),
        new("kind:89:2:Snare","scaled coils",(v,c)=>v.F89ReefCoil(c),.2f)];

    // Left of a flat direction, both in Workshop axes.
    static Vector3 F87Left(Vector3 d)=>new(-d.Y,d.X,0);
    // A world point in the Workshop axes of a stage that stands at origin, turned by yaw and scaled.
    static Vector3 F87Local(Vector3 origin,float yaw,Vector3 world,float scale=1)
    {
        var g=(world-origin).Rotated(Vector3.Up,-yaw)/scale;
        return new(g.X,-g.Z,g.Y);
    }
    // Stretches a limb that was authored one unit long up +Z between two moving points. Call from Animate.
    static void F87Span(Piece p,Vector3 a,Vector3 b)
    {
        var reach=b-a;
        float length=reach.Length();
        if(length<.002f){reach=SZ*.002f;length=.002f;}
        var unit=reach/length;
        var across=(Math.Abs(unit.Z)<.95f?SZ:SX).Cross(unit).Normalized();
        p.Node.Position=a;
        p.Node.Basis=new Basis(across,unit.Cross(across),reach);
    }
    static Piece F87Stain(Sculpt s,string name,Vector3 at,float diameter,Color tint,float alpha)
    {
        var stain=s.Floor(name,at,diameter,tint,Surface.Veil,alpha);
        stain.Blend=Blend.Alpha;
        return stain;
    }
    // Chest height of a unit, kept inside what a prop can reach.
    float F87Chest(int id)=>Math.Clamp(bodies.GetValueOrDefault(id,1.7f)*.55f,.7f,1.3f);

    // ── Laughing Hyena · Thorn Drag · acacia thornbranch ─────────────────────
    // A dry thorn branch is dragged sideways across the target as the hyena
    // snaps. Three scratches open and the branch breaks in the middle.
    float F87ThornDrag(Casting c)
    {
        Color light=c.Light;
        Color straw=Rgb(.62f,.52f,.28f),rust=Rgb(.6f,.2f,.12f),sage=Rgb(.36f,.46f,.34f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.2f),drag=hit-born;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            float chest=F87Chest(m);
            F87Stain(s,"Dust stain",new(0,0,.05f),2.3f,Rgb(.05f,.04f,.02f),.5f);
            var centre=new Vector3(-.3f,0,chest);
            var branch=s.Hub("Branch",centre);
            branch.Path.AddRange([centre+new Vector3(0,.95f,.3f),centre+new Vector3(.02f,-.75f,-.05f),centre+new Vector3(.02f,-.75f,-.05f),new Vector3(-.28f,-.8f,.2f)]);
            branch.PathAt.AddRange([0,drag+.06f,drag+.14f,drag+.5f]);
            branch.GrowFrom=.4f;branch.Duration=.1f;
            for(int side=-1;side<=1;side+=2){
                // Each half hangs from the break.
                var half=On(s.Hub($"Half {side}",centre),branch);
                half.Hinge=SX;half.Turn.AddRange([(0,0),(drag+.08f,0),(drag+.2f,-side*55)]);
                var tip=centre+new Vector3(.05f*side,side*1.05f,.08f);
                On(s.Limb($"Stem {side}",centre,tip,.13f,rust,Surface.Bark),half);
                for(int k=0;k<2;k++){
                    var foot=centre.Lerp(tip,.35f+.4f*k);
                    var thorn=On(s.Limb($"Thorn {side}/{k}",foot,foot+new Vector3(-.14f,side*.06f,.3f-.08f*k),.09f,straw,Surface.Ivory,kind:Shape.Cone),half);
                    thorn.Segments=6;thorn.StartAt=.02f*k;
                }
                var leaf=On(s.Ovoid($"Leaflet {side}",centre.Lerp(tip,.6f)+new Vector3(.1f,0,-.1f),SY,.13f,.32f,sage,Surface.Plasma),half);
                leaf.Lavish=side>0;
            }
            for(int i=0;i<3;i++)
                Brief(s.Streak($"Scratch {i}",new(.05f,.6f,chest+.34f-.28f*i),new(.12f,-.6f,chest+.2f-.28f*i),.3f,i==1?rust:light,.9f),drag-.04f+.03f*i,.36f,.4f);
            Brief(s.Light("Snap",centre+new Vector3(.02f,-.75f,0),1.5f,light,Surface.Starburst,.85f),drag+.08f,.22f,.3f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.4f;
                var chip=s.Add($"Splinter {i}",Shape.BevelBlock,default,.22f,.06f,straw,Surface.Bark,new(i*50,20,i*80));
                Arc(chip,centre+new Vector3(0,-.75f,0),new(.8f*MathF.Cos(a),-.75f+.8f*MathF.Sin(a),.08f),.6f,8);
                Brief(chip,drag+.08f+.01f*i,.42f);chip.SwingDegrees=300;chip.Lavish=i>0;
            }
            var dust=s.Light("Dust",new(0,0,.4f),1.7f,Rgb(.5f,.45f,.38f),Surface.Smoke,.4f);
            Brief(dust,drag,.6f,.5f);dust.Travel=SZ*.5f;
            s.Lasts(drag+.65f);
        }
        return hit;
    }

    // ── Laughing Hyena · Cackle · knucklebone rattle ─────────────────────────
    // A hide rattle strung with knucklebones and beads rises upstage of the
    // party and shakes three times. Each shake throws a glint onto every ally.
    float F87Cackle(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color hide=Rgb(.58f,.44f,.28f),tassel=Rgb(.62f,.1f,.1f),bead=Rgb(.14f,.56f,.55f),bone=Rgb(.6f,.56f,.46f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),land=hit-born;
        c.Beats(formed:born+.3f,act:hit-.44f,settle:hit+.1f,end:hit+.9f);
        var seat=K9Open(c.Centre+new Vector3(0,0,c.Who.Enemy?-1.5f:-2),1.3f,new Vector3(0,0,-1));
        float yaw=Heading(c.Facing);
        var s=c.Stage(born,seat,yaw);
        Ground(s,Vector3.Zero,2.2f,main,light,false,land+.85f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.6f,.03f,.26f,land+.5f,.3f);
        Piece R(Piece p)=>On(p,rise);
        // The whole rattle rocks about its grip.
        var shake=R(s.Hub("Shake",new(0,0,.25f)));
        shake.Hinge=SY;
        float[] beat=[land-.44f,land-.28f,land-.12f];
        shake.Turn.Add((0,0));
        foreach(float b in beat)shake.Turn.AddRange([(b-.05f,-7),(b,24),(b+.07f,-10)]);
        shake.Turn.Add((beat[2]+.2f,0));
        Piece S(Piece p)=>On(p,shake);
        S(s.Limb("Grip",new(0,0,.1f),new(0,0,1.15f),.16f,hide,Surface.Bark));
        S(s.Ovoid("Gourd",new(0,0,1.6f),SZ,1,1.05f,hide,Surface.Ivory));
        var neck=S(s.Add("Lashing",Shape.Torus,new(0,0,1.12f),.34f,.34f,tassel,Surface.Runestone));
        neck.Thickness=.3f;
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.5f;
            var root=new Vector3(.17f*MathF.Cos(a),.17f*MathF.Sin(a),1.1f);
            S(s.Limb($"Tassel {i}",root,root+new Vector3(.12f*MathF.Cos(a),.12f*MathF.Sin(a),-.5f),.12f,tassel,Surface.Plasma,kind:Shape.Cone)).StartAt=.04f*i;
        }
        for(int i=0;i<10;i++){
            float a=i*MathF.Tau/10;
            var at=new Vector3(.56f*MathF.Cos(a),.56f*MathF.Sin(a),1.55f+.12f*(i%2));
            var charm=i%2==0?S(s.Add($"Knucklebone {i}",Shape.BevelBlock,at,.24f,.14f,bone,Surface.Ivory,new(0,0,Mathf.RadToDeg(a)+90)))
                :S(s.Ovoid($"Bead {i}",at,SZ,.15f,.15f,bead,Surface.Plasma));
            charm.StartAt=.03f*i;charm.Lavish=i>5;
        }
        var head=new Vector3(0,0,1.6f);
        for(int k=0;k<3;k++){
            Brief(s.Light($"Rattle {k}",head,2.2f-.2f*(2-k),light,Surface.Starburst,.8f),beat[k],.2f,.4f).Lavish=k<2;
            var ring=s.Add($"Clatter {k}",Shape.Torus,head,1.2f,1.2f,main,Surface.Plain,default,.5f);
            ring.Thickness=.05f;ring.Segments=24;Brief(ring,beat[k],.4f,.6f);ring.GrowTo=2.6f;ring.Lavish=k==1;
        }
        foreach(int m in c.Marks){
            var ally=F87Local(seat,yaw,Places[m]);
            var crown=ally+SZ*(F87Chest(m)+.7f);
            for(int k=0;k<3;k++){
                var glint=s.Light($"Glint {m}/{k}",head,.6f,light,Surface.Spark,.95f);
                Arc(glint,head,crown,1.1f,8);
                Brief(glint,beat[k]+.01f,.13f);glint.FadeOut=.03f;glint.Lavish=k<2;
                Brief(s.Light($"Keen {m}/{k}",crown,1.1f+.25f*k,light,Surface.Starburst,.9f),beat[k]+.13f,.24f,.3f).Lavish=k<2;
            }
            Brief(s.Floor($"Edge {m}",ally+SZ*.08f,2.2f,main,Surface.Wave,.7f),land,.5f,.3f);
        }
        s.Lasts(land+.85f);
        return born+beat[0];
    }

    // ── Laughing Hyena · Mockery · sinew lariat ──────────────────────────────
    // A noose whirls over the hyena, flies out and drops over the target. As it
    // draws tight a bright thread comes off the target and rides the noose home.
    float F87Mockery(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color sinew=Rgb(.66f,.5f,.24f),rust=Rgb(.6f,.2f,.12f),thread=Rgb(.25f,.85f,.8f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.8f),cinch=hit-born;
        c.Beats(formed:born+.28f,act:hit-.3f,settle:hit+.1f,end:hit+.9f);
        var s=c.Stage(born,Vector3.Zero);
        int m=c.Marks[0];
        var hand=W(c.Source)+SZ*1.25f;
        var feet=W(Places[m]);
        float tall=F87Chest(m);
        var chest=feet+SZ*tall;
        var over=feet+SZ*(tall+1.5f);
        var whirl=hand+SZ*.95f;
        float thrown=cinch-.3f,home=cinch+.36f;
        var loop=s.Hub("Loop",whirl);
        loop.Path.AddRange([whirl,whirl,whirl.Lerp(over,.5f)+SZ*.8f,over,chest,chest,hand+SZ*.2f]);
        loop.PathAt.AddRange([0,thrown,thrown+.1f,thrown+.2f,cinch-.03f,cinch+.12f,home]);
        loop.GrowFrom=.2f;loop.Duration=.2f;
        loop.Sizes.AddRange([(0,1),(cinch-.05f,1.05f),(cinch+.04f,.42f),(cinch+.12f,.42f),(home,.3f)]);
        // The noose spins flat about the upright axis all the way out and back.
        loop.Animate=(p,t)=>{float size=p.Node.Basis.Scale.X;p.Node.Basis=new Basis(SZ,t*13).Scaled(Vector3.One*size);};
        var noose=On(s.Add("Noose",Shape.Torus,whirl,1.25f,1.25f,sinew,Surface.Bark),loop);
        noose.Thickness=.07f;noose.Segments=24;
        On(s.Ovoid("Honda",whirl+SX*.62f,SZ,.2f,.2f,rust,Surface.Plasma),loop);
        On(s.Ovoid("Whipping",whirl-SX*.62f,SY,.12f,.28f,rust,Surface.Plasma),loop);
        var coil=s.Add("Spare coil",Shape.Torus,hand-SZ*.3f,.42f,.42f,sinew,Surface.Bark);
        coil.Thickness=.3f;coil.Segments=12;Brief(coil,.02f,home-.02f).FadeOut=.06f;
        // The rope follows the noose from the hand.
        var rope=s.Limb("Rope",hand,hand+SZ,.06f,sinew,Surface.Bark);
        rope.Segments=6;
        rope.Animate=(p,t)=>F87Span(p,hand,loop.Node.Position);
        Brief(rope,.05f,home-.05f).FadeOut=.06f;
        // What is stolen: a thread from the chest to the noose, which lets go of the target as the noose flies home.
        var strand=s.Limb("Thread",chest,chest+SZ,.16f,thread,Surface.Plasma,.85f);
        strand.Animate=(p,t)=>{
            var end=loop.Node.Position;
            F87Span(p,chest.Lerp(end,Mathf.SmoothStep(home-.14f,home+.1f,t+cinch)),end);
        };
        Brief(strand,cinch,home-cinch+.12f).FadeOut=.08f;
        Brief(s.Floor("Snare ring",feet+SZ*.08f,2.6f,main,Surface.Wave,.8f),cinch,.5f,.3f);
        Brief(s.Light("Cinch",chest,2,light,Surface.Starburst,.9f),cinch-.02f,.26f,.3f);
        for(int i=0;i<3;i++){
            var mote=s.Light($"Stolen {i}",chest,.5f,thread,Surface.Spark,.95f);
            mote.Path.AddRange([chest,chest.Lerp(hand,.5f)+SZ*(.5f+.2f*i),hand]);
            Brief(mote,cinch+.1f+.05f*i,.26f);mote.Lavish=i>0;
        }
        Brief(s.Light("Taken",hand-SZ*.2f,1.8f,thread,Surface.Starburst,.85f),home,.3f,.3f);
        Brief(s.Floor("Gain",W(c.Source)+SZ*.08f,2.2f,thread,Surface.Wave,.7f),home,.5f,.3f).Lavish=true;
        var whoosh=s.Light("Whirl dust",whirl,1.6f,Rgb(.5f,.45f,.38f),Surface.Smoke,.35f);
        Brief(whoosh,.05f,thrown,.6f);
        s.Lasts(home+.5f);
        var fx=Sparks(c,Places[m],hit);
        Flash(fx,c.Pal,Up*.9f,0,.3f,3);
        return born+thrown;
    }

    // ── Laughing Hyena · Scrap Bite · bleached gazelle horns ─────────────────
    // Light only. Two white spiral horns banded in gold thrust up either side of
    // the target and scissor across it twice. A pale haze clings to the wound.
    float F87ScrapBite(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color horn=Rgb(.62f,.6f,.55f),band=Rgb(.85f,.62f,.2f),haze=Rgb(.6f,.8f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.3f),bite=hit-born;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            float chest=F87Chest(m);
            Ground(s,Vector3.Zero,2.6f,main,light,false,bite+.95f);
            for(int side=-1;side<=1;side+=2){
                var root=new Vector3(.15f*side,side*.9f,0);
                var thrust=s.Hub($"Horn {side}",root);
                thrust.Path.AddRange([root-SZ*2.3f,root,root,root-SZ*2.5f]);
                thrust.PathAt.AddRange([0,.12f,bite+.45f,bite+.7f]);
                // Each horn leans in across the target and back out, twice.
                thrust.Hinge=SX;
                thrust.Turn.AddRange([(0,-side*10),(bite-.07f,-side*10),(bite,side*55),(bite+.1f,-side*6),(bite+.15f,-side*6),(bite+.2f,side*55),(bite+.33f,-side*8)]);
                var joint=root;
                for(int k=0;k<5;k++){
                    var next=root+new Vector3(.1f*MathF.Sin(k*1.3f+1),side*.16f*MathF.Sin((k+1)*.62f),.42f*(k+1));
                    var seg=On(s.Limb($"Horn {side}/{k}",joint,next,.36f-.06f*k,horn,Surface.Ivory,kind:k==4?Shape.Cone:Shape.Cylinder),thrust);
                    seg.Segments=8;seg.StartAt=.015f*k;
                    if(k is 1 or 2 or 3){
                        var ring=On(s.Add($"Band {side}/{k}",Shape.Torus,joint,.4f-.06f*k,.4f-.06f*k,band,Surface.Bronze,Aim(next-joint)),thrust);
                        ring.Thickness=.28f;ring.Segments=12;ring.Lavish=k==2;
                    }
                    joint=next;
                }
            }
            for(int n=0;n<2;n++){
                float when=bite+.2f*n;
                Brief(s.Light($"Snap {n}",new(0,0,chest),2.2f,light,Surface.Starburst,.95f),when-.02f,.24f,.3f);
                for(int side=-1;side<=1;side+=2)
                    Brief(s.Streak($"Cut {n}/{side}",new(0,side*.9f,chest+.5f),new(0,-side*.7f,chest-.2f),.4f,side<0?light:band,.9f),when-.03f,.3f,.5f).Lavish=n==1&&side>0;
            }
            for(int i=0;i<3;i++){
                var cling=s.Light($"Haze {i}",new(.1f*(i-1),.25f*(i-1),chest+.15f*i),1.5f,haze,Surface.Smoke,.5f);
                Brief(cling,bite+.22f+.05f*i,.75f,.6f);cling.Travel=SZ*.35f;cling.Lavish=i==2;
            }
            s.Lasts(bite+.98f);
        }
        Quake(c,hit+.2f,.05f,.15f);
        return hit;
    }

    // ── Laughing Hyena · Scavenger · meat-drying rack ────────────────────────
    // A rack of lashed poles hung with dried meat rises beyond the enemy. One
    // strip for each foe whips out and lashes it, reels back glowing and swings
    // toward the hyena, which takes the glow.
    float F87Scavenger(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color pole=Rgb(.4f,.34f,.28f),meat=Rgb(.62f,.14f,.12f),fly=Rgb(.4f,.7f,.2f),glow=Rgb(1,.2f,.14f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),lash=hit-born;
        c.Beats(formed:born+.5f,act:hit-.2f,settle:hit+.12f,end:hit+1.25f);
        var dir=K9Dir(c);
        // Behind the enemy for the party. Behind the party is off the frame, so an enemy's rack stands upstage.
        var seat=K9Open(c.Centre+(c.Who.Enemy?new Vector3(0,0,-2.4f):dir*1.9f+new Vector3(0,0,-.5f)),1.2f,c.Who.Enemy?new Vector3(0,0,-1):dir);
        var s=c.Stage(born,Vector3.Zero);
        var at=W(seat);
        var ahead=W(dir);
        var along=F87Left(ahead);
        Ground(s,at,4,main,light,false,lash+1.2f);
        var rise=K9Rise(s,"Rise",at,2.8f,.04f,.36f,lash+.9f,.3f);
        Piece R(Piece p)=>On(p,rise);
        const float top=2.35f;
        for(int side=-1;side<=1;side+=2){
            var foot=at+along*(1.6f*side);
            for(int leg=-1;leg<=1;leg+=2){
                var brace=R(s.Limb($"Pole {side}/{leg}",foot+ahead*(.45f*leg)-SZ*.2f,foot+SZ*top,.16f,pole,Surface.Bark));
                brace.Segments=6;brace.StartAt=.03f*(side+1);
            }
            R(s.Ovoid($"Lashing {side}",foot+SZ*top,SZ,.3f,.3f,meat*.6f,Surface.Plasma));
        }
        R(s.Limb("Crossbar",at-along*1.85f+SZ*top,at+along*1.85f+SZ*top,.14f,pole,Surface.Bark));
        R(s.Limb("Low bar",at-along*1.5f+SZ*1.2f,at+along*1.5f+SZ*1.2f,.1f,pole,Surface.Bark)).Lavish=true;
        for(int i=0;i<4;i++){
            var hang=at+along*(-1.35f+.9f*i)+SZ*(top-.05f);
            R(s.Limb($"Jerky {i}",hang,hang-SZ*(.6f+.12f*(i%2)),.2f,i%2==0?meat:meat*.75f,Surface.Plasma)).Lavish=i%2==1;
        }
        for(int i=0;i<3;i++){
            var buzz=s.Ovoid($"Fly {i}",at+SZ*1.8f,SZ,.1f,.1f,fly,Surface.Plasma);
            float phase=i*2.1f;
            buzz.Animate=(p,t)=>p.Node.Position=at+along*(1.2f*MathF.Sin(t*5+phase))+SZ*(1.7f+.4f*MathF.Sin(t*7.3f+phase))+ahead*(.4f*MathF.Cos(t*6+phase));
            Brief(buzz,.4f,lash+.3f).Lavish=i>0;
        }
        var taker=W(c.Source)+SZ*1.1f;
        var toward=(taker-at) with{Z=0};
        toward=toward.Length()>.1f?toward.Normalized():-ahead;
        int count=c.Marks.Length;
        const float start=.38f;
        for(int n=0;n<count;n++){
            int m=c.Marks[n],index=n;
            var root=at+along*((n-(count-1)*.5f)*.62f)+SZ*(top-.08f);
            var rest=root-SZ*.95f;
            var chest=W(Places[m])+SZ*F87Chest(m);
            var swung=root+toward*.8f-SZ*.5f;
            // Where the loose end of this strip is at a stage time: hanging, out to the foe, reeled in, swung to the hyena.
            Vector3 Tip(float now)
            {
                if(now<lash-.16f)return rest+along*(.05f*MathF.Sin(now*6+index));
                if(now<lash){float u=(now-(lash-.16f))/.16f;return rest.Lerp(chest,u*u)+SZ*(.5f*MathF.Sin(u*MathF.PI));}
                if(now<lash+.08f)return chest;
                if(now<lash+.36f)return chest.Lerp(rest,Mathf.SmoothStep(lash+.08f,lash+.36f,now));
                if(now<lash+.6f)return rest.Lerp(swung,Mathf.SmoothStep(lash+.36f,lash+.58f,now));
                return swung.Lerp(rest,Mathf.SmoothStep(lash+.62f,lash+.85f,now));
            }
            var strip=s.Limb($"Strip {m}",root,root+SZ,.17f,meat,Surface.Plasma);
            strip.Segments=6;
            strip.Animate=(p,t)=>F87Span(p,root,Tip(t+start));
            Brief(strip,start,lash+.9f-start).FadeOut=.1f;
            strip.FadeIn=.1f;
            var ember=s.Light($"Blood glow {m}",chest,.9f,glow,Surface.Spark,.95f);
            ember.Animate=(p,t)=>p.Node.Position=Tip(t+lash);
            Brief(ember,lash,.6f);
            Brief(s.Light($"Lash {m}",chest,2.1f,light,Surface.Starburst,.9f),lash-.02f,.25f,.3f);
            Brief(s.Streak($"Welt {m}",chest+along*.6f+SZ*.3f,chest-along*.6f-SZ*.2f,.4f,glow,.9f),lash-.02f,.3f,.5f);
            Brief(s.Floor($"Ring {m}",W(Places[m])+SZ*.1f,2.8f,main,Surface.Wave,.8f),lash,.45f,.2f).Lavish=true;
            var fed=s.Light($"Fed {m}",swung,.8f,glow,Surface.Spark,1);
            Arc(fed,swung,taker,.8f,8);
            Brief(fed,lash+.56f+.03f*index,.28f);
        }
        Brief(s.Light("Gorged",taker,2.4f,glow,Surface.Starburst,.9f),lash+.84f,.32f,.3f);
        Brief(s.Floor("Fill",W(c.Source)+SZ*.08f,2.6f,glow,Surface.Wave,.7f),lash+.84f,.5f,.3f);
        s.Lasts(lash+1.22f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.5f,0,.7f,26);
        Quake(c,born+.05f,.05f,.25f);
        return hit-.2f;
    }

    // ── Jungle Tiger · Tiger Bite · amber fangs ──────────────────────────────
    // Two curved amber fangs swing down from above the bite, punch into the
    // target and lift away. Two black punctures smoke.
    float F88TigerBite(Casting c,bool study=false)
    {
        if(study)c.Beats(.37f,.58f,.91f,1.51f);
        Color main=c.Main,light=c.Light;
        Color amber=Rgb(.86f,.55f,.12f),black=Rgb(.06f,.05f,.05f),fern=Rgb(.22f,.5f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.22f),bite=hit-born;
        if(study){born=.42f;bite=hit-born;}
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            float chest=F87Chest(m);
            F87Stain(s,"Shadow",new(0,0,.05f),2.2f,Rgb(.03f,.03f,.02f),.5f);
            var gum=new Vector3(-.5f,0,chest+1.3f);
            if(study){
                s.Scale=Vector3.One/BasicScale;
                s.Tone=null;
                gum=new(-1.09f,0,1.21f);
                var glow=Brief(s.Light("Breath",-SX*1.21f+SZ*.92f,2.32f,amber,Surface.Smoke,.93f),0,.51f,.24f);
                glow.Travel=SZ*.28f;
                var mouth=Brief(s.Add("Resin",Shape.Sphere,gum,.91f,.86f,amber,Surface.Plasma,glow:.73f),.023f,.52f,.26f);
                mouth.Sparks=(amber,19,.61f,.55f);
            }
            // Raised they point forward over the target. The hinge brings them straight down into it.
            var jaw=s.Hub("Fangs",gum);
            jaw.Hinge=SY;jaw.Turn.AddRange([(0,-65),(bite-.07f,-65),(bite,0),(bite+.1f,0),(bite+.25f,-50)]);
            if(study){
                jaw.StartAt=.086f;
                jaw.Turn.Clear();
                jaw.Turn.AddRange([(0,-68),(.12f,-65),(.27f,0),(.37f,0)]);
                jaw.Path.AddRange([gum-SZ*.28f,gum,gum+SX*.37f+SZ*.26f]);
                jaw.PathAt.AddRange([0,.15f,.27f]);
                jaw.EndAtDuration=true;jaw.FadeOut=0;
                for(int i=-1;i<=1;i+=2){
                    Slivers(s,gum+SY*.31f*i-SZ*.34f,SX+SY*i,.77f,5,amber,bite+.063f,.12f);
                    Brief(s.Streak("Recoil",gum+SY*.21f*i,gum+SY*.61f*i-SX*2.41f,.37f,light,.89f),bite+.11f,.36f).Travel=-SX*.8f;
                }
            }
            jaw.GrowFrom=.3f;jaw.Duration=.1f;
            if(study){jaw.Duration=.34f;jaw.Sizes.AddRange([(0,.55f),(.15f,1.55f),(.27f,1.04f),(.34f,1)]);}
            for(int side=-1;side<=1;side+=2){
                float y=side*(study?.39f:.22f);
                Vector3[] curve=[gum+new Vector3(0,y,0),gum+new Vector3(.24f,y,-.5f),gum+new Vector3(.42f,y,-.95f),gum+new Vector3(.52f,y,-1.32f)];
                for(int k=1;k<curve.Length;k++){
                    var seg=On(s.Limb($"Fang {side}/{k}",curve[k-1],curve[k],.3f-.07f*k,amber,Surface.Ivory,kind:k==3?Shape.Cone:Shape.Cylinder),jaw);
                    seg.Segments=8;
                }
                On(s.Ovoid($"Gum {side}",curve[0],SZ,.36f,.3f,black,Surface.Runestone),jaw);
                On(s.Ovoid($"Frond {side}",curve[0]+new Vector3(-.18f,side*.14f,.1f),new(-1,side*.5f,.3f),.16f,.5f,fern,Surface.Plasma),jaw).Lavish=side>0;
                var hole=s.Light($"Puncture {side}",new(-.05f,y,chest+.05f),.34f,black,Surface.Stud,.9f);
                hole.Blend=Blend.Alpha;Brief(hole,bite,.55f);
                var smoke=s.Light($"Smoke {side}",new(-.05f,y,chest+.15f),.8f,Rgb(.1f,.09f,.08f),Surface.Smoke,.55f);
                smoke.Blend=Blend.Alpha;Brief(smoke,bite+.06f,.6f,.5f);smoke.Travel=SZ*.7f;smoke.Lavish=side<0;
            }
            Brief(s.Light("Bite",new(0,0,chest),2,light,Surface.Starburst,.95f),bite-.02f,.22f,.3f);
            Brief(s.Floor("Pounce ring",new(0,0,.08f),2.4f,main,Surface.Wave,.75f),bite,.4f,.3f);
            s.Lasts(bite+.7f);
        }
        return hit;
    }

    // ── Jungle Tiger · Jungle Roar · jungle gong ─────────────────────────────
    // A mossed bronze gong hung by vines in a carved stone frame rises upstage of
    // the party. The roar rolls into it as a ring, the gong swings back and its
    // note puts a keen glint on each ally.
    float F88JungleRoar(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color verdigris=Rgb(.22f,.52f,.42f),orange=Rgb(.9f,.48f,.1f),orchid=Rgb(.6f,.3f,.75f),stone=Rgb(.3f,.3f,.34f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),land=hit-born;
        c.Beats(formed:born+.32f,act:born+.36f,settle:hit+.1f,end:hit+.9f);
        // Far enough upstage of the party that the gong hangs above its name plates.
        var seat=K9Open(c.Centre+new Vector3(c.Who.Enemy?0:-.6f,0,c.Who.Enemy?-1.5f:-3.6f),1.3f,new Vector3(0,0,-1));
        // The gong's face is square to the camera: +X runs downstage and the frame spans the screen.
        // Turned to the tiger it stood edge-on to the view and read as one dark slab.
        float yaw=Heading(new Vector3(0,0,1));
        var s=c.Stage(born,seat,yaw);
        Ground(s,Vector3.Zero,2.8f,main,light,false,land+.85f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.2f,.03f,.28f,land+.5f,.3f);
        Piece R(Piece p)=>On(p,rise);
        for(int side=-1;side<=1;side+=2){
            var post=R(s.Limb($"Post {side}",new(0,side*1.2f,-.2f),new(0,side*1.2f,2.7f),.42f,stone,Surface.Carving));
            post.Segments=6;post.StartAt=.03f*(side+1);
            R(s.Ovoid($"Orchid {side}",new(.2f,side*1.2f,1.1f+.5f*side),SX,.3f,.24f,orchid,Surface.Plasma));
        }
        R(s.Limb("Lintel",new(0,-1.5f,2.7f),new(0,1.5f,2.7f),.4f,stone,Surface.Carving)).Segments=6;
        R(s.Ovoid("Lintel orchid",new(.22f,.3f,2.85f),SX,.34f,.28f,orchid,Surface.Plasma)).Lavish=true;
        const float struck=.56f;
        var swing=R(s.Hub("Swing",new(0,0,2.6f)));
        swing.Hinge=SY;swing.Turn.AddRange([(0,0),(struck,0),(struck+.1f,24),(struck+.26f,-12),(struck+.42f,6),(struck+.6f,0)]);
        Piece G(Piece p)=>On(p,swing);
        for(int side=-1;side<=1;side+=2)
            G(s.Limb($"Vine {side}",new(0,side*.5f,2.6f),new(0,side*.45f,2.1f),.07f,verdigris*.7f,Surface.Bark));
        var gong=G(s.Add("Gong",Shape.Cylinder,new(0,0,1.4f),1.7f,.1f,verdigris,Surface.Bronze,Aim(SX)));
        gong.Segments=24;
        var rim=G(s.Add("Rim",Shape.Torus,new(0,0,1.4f),1.7f,1.7f,verdigris*.7f,Surface.Bronze,Aim(SX)));
        rim.Thickness=.07f;rim.Segments=24;
        G(s.Ovoid("Boss",new(.08f,0,1.4f),SX,.5f,.24f,orange,Surface.Bronze));
        var face=new Vector3(0,0,1.4f);
        // The roar leaves the tiger's mouth, wherever the tiger stands from the frame.
        var mouth=F87Local(seat,yaw,c.Source);
        mouth.Z=1.3f;
        mouth=mouth.MoveToward(face,.4f);
        for(int i=0;i<2;i++){
            var roar=s.Add($"Roar {i}",Shape.Torus,default,1.1f,1.1f,orange,Surface.Plain,Aim(SX),.6f);
            roar.Thickness=.07f;roar.Segments=24;
            roar.Path.AddRange([mouth,new(.15f,0,1.4f)]);
            Brief(roar,.34f+.07f*i,struck-.34f,.5f);roar.Lavish=i==1;
        }
        Brief(s.Light("Struck",face,2.6f,light,Surface.Starburst,.9f),struck,.26f,.3f);
        for(int i=0;i<2;i++){
            var note=s.Add($"Note {i}",Shape.Torus,face,1.7f,1.7f,i==0?main:light,Surface.Plain,Aim(SX),.5f);
            note.Thickness=.04f;note.Segments=28;
            Brief(note,struck+.02f+.1f*i,.45f);note.GrowTo=2.2f;note.Lavish=i==1;
        }
        foreach(int m in c.Marks){
            var ally=F87Local(seat,yaw,Places[m]);
            var crown=ally+SZ*(F87Chest(m)+.7f);
            var glint=s.Light($"Note glint {m}",face,.7f,light,Surface.Spark,.95f);
            Arc(glint,face,crown,1,8);
            Brief(glint,land-.24f,.24f);glint.FadeOut=.04f;
            Brief(s.Light($"Keen {m}",crown,1.5f,light,Surface.Starburst,.9f),land,.3f,.3f);
            Brief(s.Floor($"Edge {m}",ally+SZ*.08f,2.2f,main,Surface.Wave,.7f),land,.5f,.3f);
        }
        s.Lasts(land+.85f);
        return born+.3f;
    }

    // ── Jungle Tiger · Stripe Slash · stripe crescents ───────────────────────
    // Three black stripes fly in as blades with burning orange edges. Two cross
    // the target in an X, the third follows across it, and they stand in the
    // floor as black thorns that weep green.
    float F88StripeSlash(Casting c,bool study=false)
    {
        if(study){
            c.Beats(.39f,.73f,1.31f,1.96f);
            var f=c.Stage(0,c.Centre);
            var front=HcCam(c);var x=SZ.Cross(front);
            var spot=HcChest(c,c.Marks[0])+front*.39f;
            var fire=new Color("ffac35");var ink=new Color("301c18");var poison=new Color("cbff67");
            var paw=-W(K9Dir(c))*1.23f+SZ*.62f;
            Brief(f.Light("Claws",paw,1.64f,fire,Surface.Smoke,.87f),.41f,.47f,.14f);
            Brief(f.Streak("Swipe source",paw,spot-x*1.69f+SZ*.66f,.53f,fire,.95f),.61f,.38f,.14f);
            for(int i=0;i<2;i++){
                float h=i==0?.98f:1.21f;
                Vector3 Swipe(float u)=>spot+front*.83f*Crest(u)+(i==0
                    ?x*(u-.5f)*3.47f+SZ*(.67f-.69f*Crest(u))
                    :x*(.97f-u*1.93f)+SZ*(1.76f-3.22f*u));
                var curve=Enumerable.Range(0,15).Select(j=>Swipe(j/14f)).ToArray();
                for(int j=0;j<14;j++){
                    float width=.23f*(.26f+.74f*Crest((j+.5f)/14));
                    var mid=Brief(f.Limb("Stripe core",curve[j],curve[j+1],width,ink,Surface.Plain,.94f),h-.14f+.019f*j,.37f);
                    mid.Blend=Blend.Alpha;mid.Natural=true;
                }
                Scored(f,"Hot lip",curve.Select(a=>a+SZ*.114f+front*.073f).ToArray(),.104f,fire,h-.14f,.27f,.2f,Surface.Mint);
                for(int j=0;j<13;j++){
                    float t=h-.14f+.021f*j;
                    var a=Swipe(j/14f);var b=Swipe((j+2)/14f);
                    var edge=Brief(f.Streak("Edge",a,b,.66f,fire,.94f),t,.29f,.14f);
                    edge.Natural=true;
                    var dark=Brief(f.Streak("Stripe",a+front*.08f,b+front*.08f,.28f,ink,.93f),t+.02f,.28f,.38f);
                    dark.Natural=true;dark.Blend=Blend.Alpha;
                }
                HcBurst(c,HcWorld(c.Marks[0]),h,.98f,5);
            }
            Brief(f.Light("Venom",spot,2.21f,poison,Surface.Smoke,.88f),1.24f,.66f,.32f).Travel=SZ*.63f;
            Brief(f.Floor("Seep",SZ*.11f,2.38f,poison,Surface.Fracture,.85f),1.29f,.62f,.21f);
            Quake(c,1.21f,.064f,.19f);
            return .73f;
        }
        Color main=c.Main,light=c.Light;
        Color black=Rgb(.05f,.05f,.06f),orange=Rgb(.95f,.5f,.1f),venom=Rgb(.45f,.9f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.16f),cut=hit-born;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            float chest=F87Chest(m);
            F87Stain(s,"Shadow",new(0,0,.05f),2.6f,Rgb(.03f,.03f,.03f),.55f);
            (Vector3 A,Vector3 B,float At)[] stripes=[
                (new Vector3(-1.4f,.9f,chest+1),new Vector3(.25f,-.85f,.2f),0),
                (new Vector3(-1.4f,-.9f,chest+1),new Vector3(.25f,.85f,.2f),.02f),
                (new Vector3(-1.5f,1,chest+.3f),new Vector3(.6f,-.95f,.2f),.2f)];
            for(int i=0;i<stripes.Length;i++){
                var (a,b,at)=stripes[i];
                var way=(b-a).Normalized();
                var blade=s.Add($"Stripe {i}",Shape.FacetedBlade,a,.36f,1.35f,black,Surface.Runestone,Aim(way));
                blade.Path.AddRange([a,b-way*.5f,b-way*.5f,b-way*.5f-SZ*1.2f]);
                blade.PathAt.AddRange([0,cut,cut+.6f-at,cut+.8f-at]);
                blade.StartAt=at;blade.FadeIn=.04f;
                var edge=s.Streak($"Edge {i}",a-way*1.5f,a+way*.6f,.5f,orange,.9f);
                edge.Path.AddRange([a-way*.45f,b-way*.95f]);edge.PathAt.AddRange([0,cut]);
                Brief(edge,at,cut+.2f);edge.FadeOut=.2f;
                var drip=s.Light($"Weep {i}",b+SZ*.25f,.6f,venom,Surface.Spark,.9f);
                Brief(drip,at+cut+.05f,.5f);drip.Travel=-SZ*.2f;drip.Lavish=i==1;
                var pool=s.Floor($"Venom {i}",b with{Z=.07f},.9f,venom,Surface.Stud,.6f);
                Brief(pool,at+cut+.08f,.6f,.3f);
            }
            for(int n=0;n<2;n++){
                float when=cut+.2f*n;
                Brief(s.Light($"Slash {n}",new(0,0,chest),2.1f,light,Surface.Starburst,.95f),when-.02f,.22f,.3f);
                Brief(s.Streak($"Rake {n}",new(-.2f,.8f-1.6f*n,chest+.5f-.3f*n),new(.2f,-.8f+1.6f*n,chest-.3f+.1f*n),.42f,n==0?light:orange,.9f),when-.03f,.28f,.5f);
            }
            Brief(s.Floor("Ring",new(0,0,.09f),2.8f,main,Surface.Wave,.75f),cut,.4f,.3f).Lavish=true;
            var dust=s.Light("Dust",new(.3f,0,.4f),1.6f,Rgb(.45f,.42f,.36f),Surface.Smoke,.4f);
            Brief(dust,cut,.6f,.5f);dust.Travel=SZ*.5f;dust.Lavish=true;
            s.Lasts(cut+.85f);
        }
        Quake(c,hit+.2f,.05f,.15f);
        return hit;
    }

    // ── Jungle Tiger · Predator · fiddlehead ferns ───────────────────────────
    // Giant fern crooks break the soil around the target and unroll into fronds
    // that arch over it. One frond lashes its ward away, the tiger strikes twice
    // through the leaves, and they curl shut again and sink.
    float F88Predator(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color fern=Rgb(.24f,.5f,.2f),shade=Rgb(.36f,.22f,.52f),orange=Rgb(.92f,.48f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.8f),strike=hit-born;
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)/1.7f,1,1.5f);
            var s=c.Stage(born,Places[m],Heading(c.Line),girth);
            float chest=F87Chest(m)/girth;
            Ground(s,Vector3.Zero,3.4f,main,light,false,strike+.95f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.63f,lag=.03f*i;
                var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
                var root=radial*1.2f;
                var crown=s.Hub($"Fern {i}",root);
                crown.Path.AddRange([root-SZ*1.3f,root,root,root-SZ*2.8f]);
                crown.PathAt.AddRange([0,.14f,strike+.55f-lag,strike+.85f-lag]);
                crown.StartAt=lag;
                // Three joints, each turning about the tangent: tightly coiled inward, then opened into an arch.
                var parent=crown;
                var joint=root;
                for(int j=0;j<3;j++){
                    float open=-18-4*j,len=.85f-.1f*j;
                    var hinge=On(s.Hub($"Crook {i}/{j}",joint),parent);
                    hinge.Hinge=tangent;
                    hinge.Turn.AddRange([(0,-112),(.14f+.04f*j-lag,-112),(.44f+.04f*j-lag,open)]);
                    if(i==0)hinge.Turn.AddRange([(strike-.22f,open),(strike-.13f,-66),(strike-.03f,open+6)]);
                    hinge.Turn.AddRange([(strike+.3f-lag,open),(strike+.55f-lag,-112)]);
                    var next=joint+SZ*len;
                    var stalk=On(s.Limb($"Stalk {i}/{j}",joint,next,.3f-.07f*j,j==0?shade:fern,Surface.Bark),hinge);
                    stalk.Segments=8;
                    for(int side=-1;side<=1;side+=2){
                        var leaflet=On(K9Card(s,$"Pinna {i}/{j}/{side}",joint+SZ*(len*.55f),.5f-.08f*j,.95f-.14f*j,side<0&&j==1?shade:fern,Surface.Leaf,Aim(tangent*side+SZ*.45f-radial*.15f)),hinge);
                        leaflet.Lavish=side>0&&j!=1;
                    }
                    parent=hinge;joint=next;
                }
                On(s.Ovoid($"Fiddlehead {i}",joint,SZ,.34f,.34f,orange,Surface.Plasma),parent);
            }
            // The ward hangs round the target until the frond knocks it away.
            float torn=strike-.13f;
            var ward=s.Light("Ward",new(0,0,chest+.2f),1.7f,light,Surface.Corona,.7f);
            ward.Path.AddRange([new(0,0,chest+.2f),new(0,0,chest+.2f),new(-.4f,1.9f,chest+1.2f)]);
            ward.PathAt.AddRange([0,torn-.42f,torn-.18f]);
            Brief(ward,.42f,torn-.18f);ward.FadeIn=.1f;
            Brief(s.Light("Ward break",new(0,.4f,chest+.4f),1.6f,light,Surface.Starburst,.8f),torn,.2f,.3f).Lavish=true;
            for(int n=0;n<2;n++){
                float when=strike+.2f*n;
                Brief(s.Light($"Strike {n}",new(0,0,chest),2.4f,light,Surface.Starburst,.95f),when-.02f,.24f,.3f);
                for(int k=-1;k<=1;k++)
                    Brief(s.Streak($"Claw {n}/{k}",new(-.9f,.3f*k+(n==0?.5f:-.5f),chest+.7f),new(.7f,.3f*k+(n==0?-.4f:.4f),chest-.4f),.42f,k==0?light:orange,.95f),when-.03f+.015f*(k+1),.28f,.5f).Lavish=k!=0&&n==1;
                Brief(s.Floor($"Rustle {n}",new(0,0,.1f),3.2f,main,Surface.Wave,.7f),when,.4f,.3f).Lavish=n==1;
            }
            for(int i=0;i<4;i++){
                float a=i*1.7f+.3f;
                var leaf=s.Add($"Torn leaf {i}",Shape.Rect,default,.3f,.5f,i%2==0?fern:shade,Surface.Leaf,new(i*40,30,i*70));
                Arc(leaf,new(0,0,chest+.4f),new(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),.1f),1,8);
                Brief(leaf,strike+.02f*i,.6f);leaf.SwingDegrees=260;leaf.Lavish=i>1;
            }
            s.Lasts(strike+.98f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.5f,0,.7f,24);
        Quake(c,born+.04f,.05f,.25f);Quake(c,hit+.2f,.07f,.18f);
        return hit;
    }

    // ── Jungle Tiger · Killing Bite · obsidian altar ─────────────────────────
    // Dark only. A slab of black stone carved with stripe grooves rises under the
    // target. The grooves fill fel green, the tiger bites, and the slab cracks in
    // half beneath the target and drops back into the ground.
    float F88KillingBite(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color obsidian=Rgb(.07f,.06f,.09f),moss=Rgb(.42f,.07f,.15f),fel=Rgb(.4f,1,.25f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),bite=hit-born;
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)/1.7f,1,1.5f);
            var s=c.Stage(born,Places[m],Heading(c.Line),girth);
            float chest=F87Chest(m)/girth;
            Ground(s,Vector3.Zero,3.8f,main,light,false,bite+.95f);
            for(int side=-1;side<=1;side+=2){
                // Each half is three beams. On the bite the halves tip into a V and fall.
                var half=s.Hub($"Half {side}",Vector3.Zero);
                half.Path.AddRange([-SZ*1.1f,Vector3.Zero,Vector3.Zero,-SZ*.25f,-SZ*1.6f]);
                half.PathAt.AddRange([.04f,.26f,bite,bite+.08f,bite+.55f]);
                half.Hinge=SX;half.Turn.AddRange([(0,0),(bite-.01f,0),(bite+.08f,side*11),(bite+.5f,side*16)]);
                for(int k=0;k<3;k++){
                    float y=side*(.23f+.46f*k);
                    var beam=On(s.Add($"Slab {side}/{k}",Shape.BevelBlock,new(0,y,0),2.7f-.1f*k,.46f,k==1?obsidian*1.5f:obsidian,Surface.Runestone),half);
                    beam.StartAt=.02f*k;
                    if(k==2)continue;
                    var groove=On(s.Streak($"Groove {side}/{k}",new(-1.25f,y+side*.23f,.25f),new(1.25f,y+side*.23f,.25f),.16f,fel,.95f),half);
                    groove.StartAt=.32f+.07f*k;groove.FadeIn=.22f;
                }
                for(int end=-1;end<=1;end+=2)
                    On(s.Ovoid($"Moss {side}/{end}",new(end*1.15f,side*1.2f,.22f),SX,.5f,.6f,moss,Surface.Plasma),half).Lavish=end>0;
            }
            var seam=s.Streak("Seam",new(-1.3f,0,.26f),new(1.3f,0,.26f),.2f,fel,.95f);
            Brief(seam,.3f,bite-.18f);seam.FadeIn=.25f;
            Brief(s.Streak("Crack",new(-1.6f,0,.3f),new(1.6f,0,.3f),.9f,fel,1),bite-.02f,.4f,.4f);
            Brief(s.Floor("Fel break",new(0,0,.12f),3.6f,fel,Surface.Fracture,.95f),bite,.7f,.5f);
            Brief(s.Light("Kill",new(0,0,chest),2.8f,Colors.White.Lerp(fel,.5f),Surface.Starburst,1),bite-.02f,.28f,.3f);
            for(int side=-1;side<=1;side+=2)
                Brief(s.Streak($"Fang {side}",new(-.5f,side*.3f,chest+1),new(.1f,side*.12f,chest-.3f),.4f,side<0?moss*2:fel,.95f),bite-.05f,.3f,.5f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.4f;
                var chip=s.Add($"Shard {i}",Shape.BevelBlock,default,.3f,.2f,obsidian,Surface.Runestone,new(i*50,25,i*75));
                Arc(chip,new(.3f*MathF.Cos(a),.2f*MathF.Sin(a),.3f),new(1.7f*MathF.Cos(a),1.7f*MathF.Sin(a),.1f),.9f+.2f*(i%3),8);
                Brief(chip,bite+.01f*i,.5f);chip.SwingDegrees=320;chip.Lavish=i>2;
            }
            for(int i=0;i<2;i++){
                var fume=s.Light($"Fume {i}",new(.4f*(i*2-1),0,.5f),2,fel*.5f,Surface.Smoke,.45f);
                Brief(fume,bite+.05f*i,.8f,.5f);fume.Travel=SZ*.9f;fume.Lavish=i==1;
            }
            s.Lasts(bite+.98f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,34,true);
        Quake(c,born+.04f,.06f,.25f);
        return hit;
    }

    // ── Sea Serpent · Pearl Spit · black pearl ───────────────────────────────
    // A dark pearl forms at the serpent's mouth and is spat in a flat arc with a
    // thread of spray behind it. It cracks on the target and the halves roll away.
    float F89PearlSpit(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color pearl=Rgb(.24f,.17f,.38f),spray=Rgb(.2f,.8f,.78f),sand=Rgb(.8f,.64f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.36f),crack=hit-born,spat=Math.Max(.04f,crack-.22f),flight=crack-spat;
        c.Beats(formed:born+spat*.8f,act:born+spat,settle:hit+.08f,end:hit+.7f);
        var s=c.Stage(born,Vector3.Zero);
        var d=W(K9Dir(c));
        var across=F87Left(d);
        var mouth=W(c.Source)+SZ*1.3f+d*.5f;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            var chest=feet+SZ*F87Chest(m);
            var orb=s.Ovoid($"Pearl {m}",mouth,SZ,.36f,.36f,pearl,Surface.Plasma);
            orb.Path.AddRange([mouth,mouth]);orb.PathAt.AddRange([0,spat]);
            for(int k=1;k<=8;k++){
                float u=k/8f;
                orb.Path.Add(mouth.Lerp(chest,u)+SZ*(4*u*(1-u)*.5f));orb.PathAt.Add(spat+flight*u);
            }
            Brief(orb,0,crack+.01f).FadeOut=0;
            orb.Sizes.AddRange([(0,.3f),(spat,1)]);
            for(int k=0;k<3;k++){
                var bead=s.Light($"Spray {m}/{k}",mouth,.5f-.1f*k,spray,Surface.Spark,.9f);
                bead.Path.AddRange(orb.Path);bead.PathAt.AddRange(orb.PathAt);
                Brief(bead,.025f*(k+1),crack+.01f).FadeOut=.04f;bead.Lavish=k==2;
            }
            Brief(s.Light($"Crack {m}",chest,1.7f,light,Surface.Starburst,.95f),crack-.02f,.22f,.3f);
            for(int h=-1;h<=1;h+=2){
                var half=s.Ovoid($"Half {m}/{h}",chest,across*h,.34f,.2f,pearl,Surface.Plasma);
                Arc(half,chest,feet+across*(h*.9f)+d*.2f+SZ*.12f,.5f,8);
                Brief(half,crack,.5f);half.SwingDegrees=h*420;half.FadeOut=.1f;
                var core=s.Ovoid($"Nacre {m}/{h}",chest,across*h,.2f,.1f,sand,Surface.Ivory);
                core.Path.AddRange(half.Path);Brief(core,crack,.5f);core.FadeOut=.1f;core.Lavish=h>0;
            }
            Brief(s.Floor($"Splash {m}",feet+SZ*.08f,2,main,Surface.Wave,.7f),crack,.4f,.3f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+.6f;
                var grit=s.Ovoid($"Grit {m}/{i}",chest,SZ,.1f,.1f,sand,Surface.Ivory);
                Arc(grit,chest,feet+new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),.06f),.5f,6);
                Brief(grit,crack+.01f*i,.4f);grit.Lavish=i>0;
            }
        }
        Brief(s.Light("Spit",mouth,1.1f,spray,Surface.Starburst,.8f),Math.Max(0,spat-.03f),.18f,.4f);
        s.Lasts(crack+.6f);
        return born+Math.Max(0,spat-.06f);
    }

    // ── Sea Serpent · Fin Wake · sail fin ────────────────────────────────────
    // A spined, webbed back fin cuts up through a dark pool and sweeps along the
    // enemy line. Its wake pulls a glowing thread off each foe as it passes, and
    // the fin slides under again.
    float F89FinWake(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color teal=Rgb(.14f,.52f,.5f),web=Rgb(.95f,.5f,.2f),indigo=Rgb(.14f,.12f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.8f),pass=hit-born;
        c.Beats(formed:born+.25f,act:born+.3f,settle:hit+.12f,end:hit+.9f);
        // The fin runs along the widest spread of the line.
        var spread=c.Marks.SelectMany(first=>c.Marks.Select(second=>Places[second]-Places[first])).MaxBy(v=>v.LengthSquared());
        if(spread.LengthSquared()<.5f)spread=K9Dir(c).Cross(Vector3.Up);
        float yaw=Heading(spread),half=Math.Max(1.4f,c.Spread-.4f);
        var s=c.Stage(born,c.Centre,yaw);
        Ground(s,Vector3.Zero,2*half+2.4f,main,light,true,pass+.9f);
        // It crosses the middle of the line on the hit.
        const float enter=.26f;
        float x0=-half-1.1f,x1=half+1.1f,leave=Math.Max(enter+.3f,2*pass-enter);
        var fin=s.Hub("Fin",Vector3.Zero);
        fin.Path.AddRange([new(x0-.4f,0,-2.4f),new(x0,0,0),new(x1,0,0),new(x1+.5f,0,-2.5f)]);
        fin.PathAt.AddRange([.03f,enter,leave,leave+.26f]);
        Piece F(Piece p)=>On(p,fin);
        F(s.Ovoid("Back",new(-.2f,0,.05f),SX,.7f,2.6f,indigo,Surface.Plasma));
        float[] lean=[-52,-34,-17,-2,12];
        for(int i=0;i<lean.Length;i++){
            float a=Mathf.DegToRad(lean[i]),tall=1.5f+.7f*MathF.Sin((i+1)*.62f);
            var foot=new Vector3(-.75f+.36f*i,0,.15f);
            var spine=F(s.Limb($"Spine {i}",foot,foot+new Vector3(MathF.Sin(a),0,MathF.Cos(a))*tall,.15f,teal,Surface.Ivory,kind:Shape.Cone));
            spine.Segments=6;spine.StartAt=.02f*i;
            if(i==0)continue;
            var sail=F(K9Card(s,$"Web {i}",foot-SX*.18f,.5f+.1f*i,tall*.82f,web,Surface.Leaf,new(0,(lean[i]+lean[i-1])*.5f,0)));
            sail.StartAt=.02f*i;
        }
        for(int side=-1;side<=1;side+=2)
            F(s.Streak($"Wake {side}",new(-2.6f,side*.5f,.12f),new(-.1f,side*.12f,.12f),.5f,light,.8f));
        var foam=F(s.Light("Foam",new(.5f,0,.3f),1.5f,Rgb(.8f,.9f,1),Surface.Smoke,.45f));
        foam.FlashEvery=.16f;foam.FlashOn=.11f;foam.Lavish=true;
        foreach(int m in c.Marks){
            var feet=F87Local(c.Centre,yaw,Places[m]);
            var chest=feet+SZ*F87Chest(m);
            float met=enter+(Math.Clamp(feet.X,x0,x1)-x0)/(x1-x0)*(leave-enter);
            // The thread runs from the foe to the passing fin, then lets go of the foe and is carried off.
            var pull=s.Limb($"Thread {m}",chest,chest+SZ,.14f,light,Surface.Plasma,.85f);
            pull.Animate=(p,t)=>{
                var grip=fin.Node.Position+SZ*.7f;
                F87Span(p,chest.Lerp(grip,Mathf.SmoothStep(.14f,.32f,t)),grip);
            };
            Brief(pull,met,.34f).FadeOut=.06f;
            Brief(s.Light($"Drag {m}",chest,1.8f,light,Surface.Starburst,.9f),met-.02f,.24f,.3f);
            Brief(s.Floor($"Ripple {m}",feet+SZ*.1f,2.6f,main,Surface.Wave,.8f),met,.5f,.25f).Lavish=true;
        }
        s.Lasts(Math.Max(pass+.9f,leave+.3f));
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.6f,0,.35f,3);
        return born+.2f;
    }

    // ── Sea Serpent · Undercurrent · kelp windlass ───────────────────────────
    // Wind only. A driftwood windlass wound with jade kelp rises from a whirl
    // beside the target. A kelp line loops the target's legs, the crank turns and
    // winds a bright strand onto the drum, and the windlass rolls home.
    float F89Undercurrent(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color drift=Rgb(.62f,.54f,.32f),kelp=Rgb(.14f,.6f,.42f),glow=Rgb(.5f,1,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),drawn=hit-born;
        c.Beats(formed:born+.3f,act:born+.5f,settle:hit+.1f,end:hit+1);
        int m=c.Marks[0];
        var dir=K9Dir(c);
        var seat=K9Open(Places[m]-dir*1.6f,1.1f,-dir);
        // +X runs from the windlass to the target.
        var toTarget=Places[m]-seat;
        float yaw=Heading(toTarget.Length()>.3f?toTarget:dir);
        var s=c.Stage(born,seat,yaw);
        var feet=F87Local(seat,yaw,Places[m]);
        var chest=feet+SZ*F87Chest(m);
        var source=F87Local(seat,yaw,c.Source);
        var home=source.Length()>1.2f?source*(1-1.1f/source.Length()):source*.2f;
        home.Z=0;
        Ground(s,Vector3.Zero,2.4f,main,light,true,drawn+.3f);
        var cart=s.Hub("Windlass",Vector3.Zero);
        cart.Path.AddRange([-SZ*2.2f,Vector3.Zero,Vector3.Zero,home,home-SZ*2.2f]);
        cart.PathAt.AddRange([.03f,.28f,drawn+.14f,drawn+.56f,drawn+.8f]);
        Piece C(Piece p)=>On(p,cart);
        var axle=new Vector3(0,0,.95f);
        for(int side=-1;side<=1;side+=2){
            for(int leg=-1;leg<=1;leg+=2){
                var prop=C(s.Limb($"Trestle {side}/{leg}",new(.5f*leg,side*.72f,-.1f),axle+SY*(side*.72f),.15f,drift,Surface.Bark));
                prop.Segments=6;
            }
            C(s.Ovoid($"Bearing {side}",axle+SY*(side*.72f),SY,.3f,.2f,drift*.7f,Surface.Bark));
        }
        // The drum and its crank turn only while the strand is wound, and run back as it rolls home.
        const float wind=.5f;
        var spin=C(s.Hub("Spin",axle));
        spin.Hinge=SY;spin.Turn.AddRange([(0,0),(wind,0),(drawn+.1f,-720),(drawn+.56f,-360)]);
        Piece D(Piece p)=>On(p,spin);
        D(s.Add("Drum",Shape.Cylinder,axle,.5f,1.2f,drift,Surface.Bark,Aim(SY))).Segments=10;
        for(int i=0;i<3;i++){
            var wrap=D(s.Add($"Kelp wrap {i}",Shape.Torus,axle+SY*(.3f*(i-1)),.62f,.62f,kelp,Surface.Plasma,Aim(SY)));
            wrap.Thickness=.3f;wrap.Segments=14;wrap.StartAt=.04f*i;
        }
        D(s.Limb("Crank arm",axle+SY*.86f,axle+new Vector3(0,.86f,.42f),.1f,drift,Surface.Bark));
        D(s.Limb("Crank grip",axle+new Vector3(0,.86f,.42f),axle+new Vector3(0,1.16f,.42f),.12f,drift*.7f,Surface.Bark));
        for(int i=0;i<2;i++)
            D(K9Card(s,$"Kelp blade {i}",axle+new Vector3(0,.3f*(i*2-1),-.2f),.34f,.8f,kelp,Surface.Leaf,Aim(new Vector3(-.4f,.2f*(i*2-1),-1)))).Lavish=i==1;
        var line=s.Limb("Kelp line",axle+SX*.2f,feet+SZ*.45f,.09f,kelp,Surface.Plasma);
        Brief(line,.3f,drawn-.18f).FadeOut=.08f;
        line.Sizes.AddRange([(0,.1f),(.16f,1)]);
        var noose=s.Add("Leg loop",Shape.Torus,feet+SZ*.45f,1.1f,1.1f,kelp,Surface.Plasma);
        noose.Thickness=.1f;noose.Segments=20;
        Brief(noose,.44f,drawn-.32f).FadeOut=.08f;
        noose.Sizes.AddRange([(0,1.5f),(.1f,.8f)]);
        var strand=s.Limb("Bright strand",chest,axle+SZ*.3f,.16f,glow,Surface.Plasma,.85f);
        Brief(strand,wind,drawn+.1f-wind).FadeIn=.12f;
        for(int i=0;i<3;i++){
            var mote=s.Light($"Drawn {i}",chest,.5f,glow,Surface.Spark,.95f);
            mote.Path.AddRange([chest,axle+SZ*.3f]);
            Brief(mote,wind+.03f+.1f*i,.2f);mote.Lavish=i>0;
        }
        var store=C(s.Light("Drum glow",axle,1.4f,glow,Surface.Corona,.8f));
        store.StartAt=wind;store.FadeIn=.3f;
        store.Sizes.AddRange([(0,.4f),(drawn-wind,1.3f)]);
        Brief(s.Light("Drawn off",chest,2,glow,Surface.Starburst,.9f),drawn-.02f,.26f,.3f);
        Brief(s.Floor("Undertow",feet+SZ*.08f,2.6f,main,Surface.Wave,.8f),drawn,.5f,.3f);
        Brief(s.Light("Gained",source+SZ*1.1f,2,glow,Surface.Starburst,.85f),drawn+.56f,.3f,.3f);
        Brief(s.Floor("Gain ring",source+SZ*.08f,2.4f,light,Surface.Wave,.7f),drawn+.56f,.45f,.3f).Lavish=true;
        s.Lasts(drawn+1);
        return born+wind;
    }

    // ── Sea Serpent · Sea Spears · swordfish ─────────────────────────────────
    // Swordfish leap from a pool beside the caster, arc over the field and stab
    // down bill-first, one on each foe. A second school follows. Each bill leaves
    // a cold ripple.
    float F89SeaSpears(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color steel=Rgb(.3f,.42f,.62f),rose=Rgb(.85f,.4f,.52f),lime=Rgb(.75f,.85f,.25f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),stab=hit-born;
        const float flight=.42f;
        c.Beats(formed:born+.3f,act:Math.Max(born+.3f,hit-flight),settle:hit+.1f,end:hit+.95f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*1.4f+new Vector3(0,0,-.7f),1,dir);
        var s=c.Stage(born,Vector3.Zero);
        var pool=W(seat);
        var left=F87Left(W(dir));
        Ground(s,pool,2.6f,main,light,true,stab+.6f);
        int count=c.Marks.Length;
        for(int school=0;school<2;school++)
        for(int n=0;n<count;n++){
            int m=c.Marks[n];
            var feet=W(Places[m]);
            var mark=feet+SZ*(F87Chest(m)-.1f)+left*(.25f*school);
            var leap=pool+left*((n-(count-1)*.5f)*.4f)+SZ*.2f;
            float launch=Math.Max(.05f,stab-flight)+.2f*school+.015f*n,arc=3-.5f*school;
            var fish=s.Hub($"Swordfish {school}/{m}",leap);
            Arc(fish,leap,mark,arc,10);
            fish.StartAt=launch;fish.Duration=flight;
            // The fish points along its flight and stays as it landed.
            var span=mark-leap;
            fish.Animate=(p,t)=>{
                float u=Math.Clamp(t/flight,0,1);
                var way=(span+SZ*(4*arc*(1-2*u))).Normalized();
                var across=SZ.Cross(way);
                across=across.Length()>.05f?across.Normalized():left;
                p.Node.Basis=new Basis(way,across,way.Cross(across));
            };
            const float keep=flight+.24f;
            Piece Fish(Piece p){On(p,fish);p.EndAtDuration=true;p.Duration=keep;p.FadeOut=.08f;return p;}
            Fish(s.Ovoid($"Body {school}/{m}",leap,SX,.3f,1.15f,steel,Surface.Plasma));
            Fish(s.Limb($"Bill {school}/{m}",leap+SX*.5f,leap+SX*1.35f,.1f,steel*1.3f,Surface.Ivory,kind:Shape.Cone)).Segments=6;
            Fish(K9Card(s,$"Sail {school}/{m}",leap+SX*.05f+SZ*.08f,.6f,.5f,rose,Surface.Leaf,new(0,-25,0))).Lavish=school==1;
            Fish(s.Limb($"Tail {school}/{m}",leap-SX*.95f,leap-SX*.5f,.36f,lime,Surface.Plasma,kind:Shape.Cone)).Lavish=school==1;
            float lands=launch+flight;
            Brief(s.Floor($"Cold ripple {school}/{m}",feet+SZ*(.09f+.02f*school),2.4f+.5f*school,school==0?light:main,Surface.Wave,.8f),lands,.6f,.25f).Lavish=school==1&&n%2==1;
            Brief(s.Light($"Stab {school}/{m}",mark,1.7f,light,Surface.Starburst,.9f),lands-.02f,.22f,.3f);
            if(n==0)Brief(s.Light($"Leap {school}",pool+SZ*.4f,2.2f,light,Surface.Starburst,.7f),launch-.02f,.22f,.4f);
        }
        for(int i=0;i<3;i++){
            var jet=s.Light($"Spray {i}",pool+SZ*.5f+left*(.4f*(i-1)),1.3f,Rgb(.8f,.9f,1),Surface.Smoke,.45f);
            Brief(jet,Math.Max(.02f,stab-flight-.03f)+.1f*i,.5f,.5f);jet.Travel=SZ*.9f;jet.Lavish=i>0;
        }
        s.Lasts(stab+.85f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.35f,3);
        Quake(c,hit+.2f,.04f,.12f);
        return born+Math.Max(0,stab-flight-.05f);
    }

    // ── Sea Serpent · Reef Coil · scaled coils ───────────────────────────────
    // Three scaled arches of one vast body break the floor round the enemy from
    // a ring of dark water. They slide as the unseen body turns and cinch inward
    // on the line, and the frills along them flare as the glow runs to the caster.
    float F89ReefCoil(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color scale=Rgb(.16f,.5f,.4f),frill=Rgb(.86f,.3f,.25f),belly=Rgb(.8f,.62f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),cinch=hit-born;
        c.Beats(formed:born+.45f,act:hit-.2f,settle:hit+.12f,end:hit+1.1f);
        float size=Math.Clamp(c.Spread/3,1,1.4f),yaw=Heading(K9Dir(c));
        var s=c.Stage(born,c.Centre,yaw,size);
        Ground(s,Vector3.Zero,7,main,light,true,cinch+1.05f);
        // An arch in its own frame: across +Y, up +Z, with its outer side toward +X.
        Vector3 Bend(float k)=>new(0,-1.35f*MathF.Cos(MathF.PI*k/6),1.75f*MathF.Sin(MathF.PI*k/6)-.15f);
        for(int i=0;i<3;i++){
            float a=MathF.PI*.5f+i*MathF.Tau/3,lag=.06f*i;
            // The carrier circles the enemy as the body turns, closes in on the hit and goes under.
            var arch=s.Hub($"Coil {i}",Vector3.Zero);
            arch.StartAt=lag;
            arch.Animate=(p,t)=>{
                float now=t+lag;
                float depth=now<cinch+.55f?-2.3f*(1-Mathf.SmoothStep(lag,lag+.32f,now)):-2.5f*Mathf.SmoothStep(cinch+.55f,cinch+.88f,now);
                float turn=Mathf.DegToRad(28)*Mathf.SmoothStep(.4f,cinch,now)+Mathf.DegToRad(8)*Mathf.SmoothStep(cinch,cinch+.5f,now);
                float away=2.45f-Mathf.SmoothStep(cinch-.18f,cinch,now)+.35f*Mathf.SmoothStep(cinch+.2f,cinch+.55f,now);
                p.Node.Position=new Vector3(away*MathF.Cos(a+turn),away*MathF.Sin(a+turn),depth);
                p.Node.Basis=new Basis(SZ,a+turn);
            };
            Piece A(Piece p)=>On(p,arch);
            for(int k=0;k<6;k++){
                Vector3 tail=Bend(k),head=Bend(k+1),mid=(tail+head)*.5f;
                var seg=A(s.Ovoid($"Scales {i}/{k}",mid,head-tail,.8f-.12f*Math.Abs(k-2.5f)/2.5f,(head-tail).Length()*1.55f,scale,Surface.Plasma));
                seg.UvScroll=new(0,.5f);seg.StartAt=lag+.015f*k;
                float phi=MathF.PI*(k+.5f)/6;
                var crest=new Vector3(0,-MathF.Cos(phi),MathF.Sin(phi));
                if(k%2==1){
                    var plate=A(s.Ovoid($"Belly {i}/{k}",mid-crest*.27f,head-tail,.5f,.85f,belly,Surface.Bronze));
                    plate.Lavish=k==3;
                }
                if(k==0)continue;
                float joint=MathF.PI*k/6;
                var outward=new Vector3(0,-MathF.Cos(joint),MathF.Sin(joint));
                var fan=A(s.Limb($"Frill {i}/{k}",tail+outward*.28f,tail+outward*.9f,.36f,frill,Surface.Plasma,kind:Shape.Cone));
                fan.Segments=6;
                // The flare runs along the arch just after the hit.
                float flare=cinch+.04f*k-lag;
                fan.Sizes.AddRange([(0,1),(flare-.05f,1),(flare+.08f,1.9f),(flare+.42f,1)]);
            }
        }
        var taker=F87Local(c.Centre,yaw,c.Source,size)+SZ*(1.1f/size);
        foreach(int m in c.Marks){
            var feet=F87Local(c.Centre,yaw,Places[m],size);
            var chest=feet+SZ*(F87Chest(m)/size);
            Brief(s.Light($"Crush {m}",chest,2.2f,light,Surface.Starburst,.95f),cinch-.02f,.26f,.3f);
            Brief(s.Floor($"Eddy {m}",feet+SZ*.1f,2.6f,main,Surface.Wave,.8f),cinch,.5f,.2f).Lavish=true;
            var mote=s.Light($"Drained {m}",chest,.7f,light,Surface.Spark,1);
            Arc(mote,chest,taker,1.2f,10);
            Brief(mote,cinch+.1f,.42f);
        }
        Brief(s.Light("Taken",taker,2.4f,light,Surface.Starburst,.85f),cinch+.5f,.32f,.3f);
        Brief(s.Floor("Squeeze",new(0,0,.14f),6.4f,main,Surface.Wave,.9f),cinch,.55f,.5f);
        Brief(s.Floor("Second squeeze",new(0,0,.16f),5.2f,light,Surface.Wave,.7f),cinch+.14f,.55f,.5f).Lavish=true;
        s.Lasts(cinch+1.05f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.5f,0,.8f,34);
        Quake(c,born+.05f,.07f,.3f);
        return hit-.25f;
    }
}
