using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The family moves of the Ancient Protector (81), the Thorn Lasher (82) and the
// Bog Giant (83): their own basics, second skills and alternate signatures.
// Each is written in the colours of its subject and regraded by the caster's
// element. The three moves owned by one element are drawn in that element's
// colours and switch the regrade off.
public partial class Valley
{
    static Sculptor[] Moves27Table()=>[
        new("kind:81:0","hooked twigs",(v,c)=>v.F81BarkRake(c),.06f,CastMode.Close),
        new("kind:81:1:Guard","tree-ring disc",(v,c)=>v.F81HeartwoodWard(c),0),
        new("kind:81:1:Bash","knotted limb",(v,c)=>v.F81BranchSwipe(c),.13f,CastMode.Close),
        new("shelf:kind:81:1:Roar","hollow trunk",(v,c)=>v.F81ForestCry(c),0),
        new("kind:81:2:Bastion","bark-slab stockade",(v,c)=>v.F81OldGrowth(c),.24f),
        new("shelf:kind:82:0","spiked burr",(v,c)=>v.F82BurrFlick(c),.04f),
        new("kind:82:1:Blight","drooping bud",(v,c)=>v.F82Wilt(c),.07f),
        new("kind:82:1:Strip","barbed vine whip",(v,c)=>v.F82WhipThorn(c),.1f),
        new("kind:82:2:Snare","thorn runners",(v,c)=>v.F82BrambleBed(c),.14f),
        new("kind:82:2:DrainLife","ivory pitcher plant",(v,c)=>v.F82RedBlossom(c),.13f),
        new("kind:83:0","bogwood claws",(v,c)=>v.F83BogRake(c),.06f,CastMode.Close),
        new("kind:83:1:Guard","turf bank",(v,c)=>v.F83SodWall(c),0),
        new("kind:83:1:Bash","mud fist",(v,c)=>v.F83MudFist(c),.14f,CastMode.Close),
        new("shelf:kind:83:1:Plague","cattail stand",(v,c)=>v.F83RotSpores(c),.07f),
        new("kind:83:2:Prison","bog-log crib",(v,c)=>v.F83PeatTomb(c),.2f)];

    static readonly Color F81Dust=Rgb(.5f,.45f,.42f);
    // A world point in the axes of a stage placed at origin and turned by yaw: x along its heading, y left, z up.
    static Vector3 F81Local(Vector3 origin,float yaw,Vector3 world,float scale=1)
    {
        var d=world-origin;
        float cos=MathF.Cos(yaw),sin=MathF.Sin(yaw);
        return new Vector3(d.X*cos-d.Z*sin,-(d.X*sin+d.Z*cos),d.Y)/scale;
    }
    // Ends a standing piece at a stage time of its own. Call it after the piece has its start.
    static Piece F81Until(Piece p,float end,float fade=.1f)
    {
        p.EndAtDuration=true;p.Duration=Math.Max(.05f,end-p.StartAt);p.FadeOut=fade;
        return p;
    }
    // Feet of the caster's own side, nearest first, five at most. Enemy ids are negative.
    List<Vector3> F81Side(Casting c)=>Places.Where(p=>(p.Key<0)==(c.Who.Id<0)).Select(p=>p.Value)
        .OrderBy(p=>p.DistanceTo(c.Source)).Take(5).ToList();
    float F81Tall(int id)=>Math.Clamp(bodies.GetValueOrDefault(id,1.7f),1.2f,2.6f);

    // ── Ancient Protector · Bark Rake · hooked twigs ─────────────────────────
    // Three long hooked twigs sweep sideways through the target on the blow,
    // then snap off in splinters and a few leaves.
    float F81BarkRake(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bark=Rgb(.36f,.24f,.14f),leaf=Rgb(.3f,.62f,.2f),sap=Rgb(.85f,.6f,.25f);
        float hit=c.Contact;
        const float lead=.2f;
        foreach(int m in c.Marks){
            float tall=F81Tall(m),mid=tall*.55f;
            var s=c.Stage(hit-lead,Places[m],Heading(c.Line));
            s.Floor("Scuff",new(0,0,.05f),2.3f,Rgb(.03f,.025f,.02f),Surface.Veil,.5f).Blend=Blend.Alpha;
            var pivot=new Vector3(-1.05f,0,mid);
            var sweep=s.Hub("Sweep",pivot);
            sweep.Hinge=SZ;sweep.Turn.AddRange([(0,66),(.08f,66),(lead,2),(lead+.08f,-56),(lead+.2f,-64)]);
            for(int i=0;i<3;i++){
                float lift=(i-1)*.3f,len=1.25f+.12f*(i%2);
                var root=pivot+new Vector3(.1f,0,lift);
                var bend=root+new Vector3(len,0,.04f*(i-1));
                var twig=On(s.Limb($"Twig {i}",root,bend,.15f,bark,Surface.Bark),sweep);
                var hook=On(s.Limb($"Hook {i}",bend,bend+new Vector3(.22f,-.34f,0),.13f,sap,Surface.Ivory,kind:Shape.Cone),sweep);
                var bud=On(s.Ovoid($"Bud {i}",root+new Vector3(len*.55f,0,.1f),SZ,.16f,.24f,leaf,Surface.Plasma),sweep);
                foreach(var p in new[]{twig,hook,bud}){
                    p.StartAt=.02f*i;p.Sizes.AddRange([(0,.2f),(.09f,1)]);
                    F81Until(p,lead+.16f,.05f);
                }
                Brief(s.Streak($"Rake {i}",new(-.2f,.75f,mid+lift),new(.15f,-.75f,mid+lift-.08f),.3f,i==1?light:main,.9f),lead-.02f,.26f,.5f);
            }
            // They snap off: splinters fly on and leaves come down.
            for(int i=0;i<5;i++){
                float a=i*1.3f+.4f;
                var chip=s.Add($"Splinter {i}",Shape.BevelBlock,default,.24f,.07f,i%2==0?bark:sap,Surface.Bark,new(i*40,20,i*75));
                Arc(chip,new(.1f,0,mid+.1f*(i%3)),new(.5f+.7f*MathF.Cos(a),.9f*MathF.Sin(a),.08f),.5f+.15f*(i%3),8);
                Brief(chip,lead+.02f*i,.4f);chip.SwingDegrees=300;chip.Lavish=i>2;
            }
            for(int i=0;i<3;i++){
                var blade=K9Card(s,$"Leaf {i}",new(.1f*i-.1f,.25f*(i-1),mid+.3f),.3f,.42f,leaf,Surface.Leaf,new(-50,0,i*110));
                Brief(blade,lead+.05f*i,.5f);blade.Travel=new(.3f,.2f*(i-1),-mid);blade.SwingDegrees=160;blade.Lavish=i==2;
            }
            Brief(s.Light("Blow",new(0,0,mid),1.9f,light,Surface.Starburst,.9f),lead-.02f,.2f,.3f);
            var dust=s.Light("Dust",new(.2f,0,.35f),1.6f,F81Dust,Surface.Smoke,.4f);
            Brief(dust,lead,.5f,.5f);dust.Travel=SZ*.5f;
            s.Lasts(.8f);
        }
        return hit;
    }

    // ── Ancient Protector · Heartwood Ward · tree-ring disc ──────────────────
    // A slice of a giant trunk rolls in on its edge and stands before the party.
    // Its rings light from the heart outward and a ring settles on each ally.
    float F81HeartwoodWard(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color heart=Rgb(.8f,.5f,.2f),bark=Rgb(.33f,.22f,.13f),lichen=Rgb(.3f,.6f,.55f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1f),lit=hit-born;
        c.Beats(formed:born+.5f,act:hit-.42f,settle:hit+.1f,end:hit+.95f);
        var dir=c.Facing.Normalized();
        var seat=K9Open(c.Centre+dir*2.3f,1.2f,dir);
        const float r=1.3f,far=4.4f;
        var s=c.Stage(born,seat,Heading(dir));
        s.Floor("Shade",new(0,0,.05f),3.4f,Rgb(.03f,.025f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
        var rest=new Vector3(0,0,r);
        float leave=lit+.5f;
        // It rolls in from upstage on its rim, stands, and rolls away the way it came.
        var roll=s.Hub("Roll",rest);
        roll.Path.AddRange([rest+SY*far,rest,rest,rest+SY*(far+.4f)]);
        roll.PathAt.AddRange([0,.45f,leave,leave+.4f]);
        roll.Animate=(p,t)=>p.Node.Basis=new Basis(SX,(far-p.Node.Position.Y)/r);
        Piece R(Piece p)=>On(p,roll);
        var trunk=R(s.Add("Trunk",Shape.Cylinder,rest,2*r,.3f,heart,Surface.Carving,Aim(SX)));
        trunk.Segments=28;
        var rim=R(s.Add("Bark rim",Shape.Torus,rest,2*r,2*r,bark,Surface.Bark,Aim(SX)));
        rim.Thickness=.15f;rim.Segments=28;
        for(int i=0;i<5;i++){
            float ring=.2f+.21f*i;
            var groove=R(s.Add($"Growth ring {i}",Shape.Torus,rest,2*ring,2*ring,bark,Surface.Bark,Aim(SX)));
            groove.Thickness=.17f/ring;groove.Segments=24;
            var glow=R(s.Add($"Ring light {i}",Shape.Torus,rest,2*ring,2*ring,i%2==0?heart:light,Surface.Plain,Aim(SX),.85f));
            glow.Thickness=.2f/ring;glow.Segments=24;glow.StartAt=.5f+.08f*i;glow.FadeIn=.1f;
        }
        for(int i=0;i<4;i++){
            float a=i*1.7f+.5f;
            var patch=R(s.Ovoid($"Lichen {i}",rest+new Vector3(.02f,r*MathF.Cos(a),r*MathF.Sin(a)),SX,.34f,.44f,lichen,Surface.Plasma));
            patch.Lavish=i>1;
        }
        R(s.Light("Heart",rest,1.1f,light,Surface.Corona,.7f)).StartAt=.45f;
        var track=s.Light("Roll dust",new(0,far*.5f,.3f),1.6f,F81Dust,Surface.Smoke,.4f);
        Brief(track,.08f,.5f,.5f);track.Travel=new(0,-far*.4f,.3f);
        Brief(s.Floor("Settle ring",new(0,0,.08f),3.6f,main,Surface.Wave,.7f),.45f,.45f,.3f);
        Brief(s.Light("Ward",rest,4.2f,light,Surface.Starburst,.8f),lit-.03f,.35f,.3f);
        Brief(s.Floor("Blessing",new(0,0,.1f),6f,heart,Surface.Wave,.7f),lit,.5f,.2f).Lavish=true;
        s.Lasts(leave+.45f);

        foreach(int m in c.Marks){
            float tall=F81Tall(m);
            var ward=c.Stage(hit-.2f,Places[m]);
            for(int k=0;k<2;k++){
                var band=ward.Add($"Ring {k}",Shape.Torus,new(0,0,.2f),1.5f-.5f*k,1.5f-.5f*k,k==0?heart:light,Surface.Plain,default,.8f);
                band.Thickness=.07f;band.Segments=24;band.StartAt=.05f*k;
                band.Path.AddRange([new(0,0,tall+.9f),new(0,0,.2f+.12f*k),new(0,0,.2f+.12f*k)]);band.PathAt.AddRange([0,.2f,.7f]);
                F81Until(band,.75f,.3f);band.Lavish=k==1;
            }
            Brief(ward.Floor("Rings",new(0,0,.07f),2.2f,light,Surface.Corona,.75f),.18f,.6f,.5f);
            Brief(ward.Light("Warded",new(0,0,tall*.6f),2f,light,Surface.Starburst,.6f),.18f,.35f,.4f);
            ward.Lasts(.85f);
        }
        return hit-.2f;
    }

    // ── Ancient Protector · Branch Swipe · knotted limb ──────────────────────
    // A knotted limb twice the protector's reach swings flat from the elbow and
    // slams the target. A loop of root springs up and snaps shut round its feet.
    float F81BranchSwipe(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bark=Rgb(.34f,.23f,.14f),moss=Rgb(.28f,.52f,.2f),fungus=Rgb(.9f,.5f,.15f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.5f),slam=hit-born;
        foreach(int m in c.Marks){
            float tall=F81Tall(m),high=tall*.6f;
            var s=c.Stage(born,Places[m],Heading(c.Line));
            Ground(s,Vector3.Zero,1.9f,main,light,false,slam+.85f);
            var elbow=new Vector3(-1.2f,.2f,high);
            var arm=s.Hub("Arm",elbow);
            arm.Hinge=SZ;arm.Turn.AddRange([(0,84),(slam-.16f,90),(slam,4),(slam+.06f,10),(slam+.18f,6)]);
            arm.Sizes.AddRange([(0,.25f),(.16f,1)]);
            Piece A(Piece p){On(p,arm);F81Until(p,slam+.34f,.08f);return p;}
            Vector3[] run=[elbow,elbow+new Vector3(.75f,.06f,.05f),elbow+new Vector3(1.5f,-.05f,-.03f),elbow+new Vector3(2.2f,.04f,.04f)];
            for(int j=1;j<run.Length;j++){
                A(s.Limb($"Limb {j}",run[j-1],run[j],.5f-.09f*j,bark,Surface.Bark));
                A(s.Ovoid($"Knot {j}",run[j],SZ,.56f-.09f*j,.5f-.08f*j,bark*.8f,Surface.Bark));
            }
            A(s.Limb("Stub",run[1],run[1]+new Vector3(.2f,.1f,.45f),.16f,bark,Surface.Bark,kind:Shape.Cone));
            A(s.Limb("Fork",run[3],run[3]+new Vector3(.45f,-.2f,.2f),.2f,bark,Surface.Bark,kind:Shape.Cone));
            for(int i=0;i<2;i++){
                A(s.Ovoid($"Moss {i}",run[1+i]+new Vector3(.3f,0,.2f),SZ,.5f,.2f,moss,Surface.Plasma));
                A(s.Ovoid($"Bracket {i}",run[1+i]+new Vector3(.35f,-.22f+.4f*i,-.05f),SZ,.42f,.12f,fungus,Surface.Ivory));
            }
            A(s.Limb("Shoot",run[2],run[2]+new Vector3(.1f,.05f,.5f),.07f,moss,Surface.Plasma));
            A(K9Card(s,"Leaf",run[2]+new Vector3(.1f,.05f,.5f),.3f,.4f,moss,Surface.Leaf,new(-30,0,40)));
            // The root loop: two arcs that come up open on either side and close over the feet.
            for(int side=-1;side<=1;side+=2){
                var foot=new Vector3(0,side*.62f,0);
                var jaw=s.Hub($"Root {side}",foot);
                jaw.Hinge=SX;jaw.StartAt=slam-.2f;
                jaw.Turn.AddRange([(0,-side*70),(.2f,-side*70),(.25f,0),(.29f,-side*6),(.34f,0)]);
                jaw.Path.AddRange([foot-SZ*1.1f,foot,foot,foot-SZ*1.2f]);jaw.PathAt.AddRange([0,.14f,.78f,.98f]);
                Vector3[] arc=[foot,foot+new Vector3(0,side*.12f,.45f),foot+new Vector3(0,-side*.2f,.8f),foot+new Vector3(0,-side*.56f,.92f)];
                for(int j=1;j<arc.Length;j++)
                    On(s.Limb($"Root {side}/{j}",arc[j-1],arc[j],.2f-.03f*j,bark,Surface.Bark,kind:j==arc.Length-1?Shape.Cone:Shape.Cylinder),jaw);
                On(s.Ovoid($"Root knot {side}",arc[1],SZ,.22f,.22f,moss,Surface.Plasma),jaw);
            }
            Brief(s.Light("Slam",new(0,0,high),2.6f,light,Surface.Starburst,.95f),slam-.02f,.24f,.3f);
            Brief(s.Floor("Shock",new(0,0,.12f),3.2f,main,Surface.Wave,.85f),slam,.45f,.2f);
            Brief(s.Streak("Swipe",new(-.3f,1.3f,high),new(.1f,-.6f,high),.9f,light,.8f),slam-.1f,.24f,.5f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.3f;
                var chip=s.Add($"Bark chip {i}",Shape.BevelBlock,default,.22f,.1f,i%2==0?bark:fungus,Surface.Bark,new(i*50,25,i*80));
                Arc(chip,new(0,0,high),new(1.2f*MathF.Cos(a),-.3f+1.2f*MathF.Sin(a),.08f),.7f+.2f*(i%3),8);
                Brief(chip,slam+.01f*i,.42f);chip.SwingDegrees=280;chip.Lavish=i>2;
            }
            var dust=s.Light("Dust",new(0,-.4f,.4f),2f,F81Dust,Surface.Smoke,.45f);
            Brief(dust,slam+.02f,.6f,.5f);dust.Travel=SZ*.6f;
            s.Lasts(slam+.85f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.35f,4);
        Scatter(fx,c.Pal,Up*.5f,0,.6f,20);
        return hit;
    }

    // ── Ancient Protector · Forest Cry · hollow trunk · Dark ─────────────────
    // A lightning-killed trunk of black wood heaves up beside the party on root
    // legs. Its split side swings open and a gale blows across the allies in
    // three rings, carrying wine-red leaves.
    float F81ForestCry(Casting c)
    {
        c.Tone=null;
        Color wood=Rgb(.09f,.08f,.11f),soot=Rgb(.16f,.13f,.18f),wine=Rgb(.52f,.08f,.17f),fel=Rgb(.45f,1,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1f),cry=hit-born;
        c.Beats(formed:born+.45f,act:hit-.3f,settle:hit+.15f,end:hit+.95f);
        var seat=K9Open(c.Centre+new Vector3(0,0,-2.7f)-c.Facing.Normalized()*.3f,1.2f,new Vector3(0,0,-1));
        var toward=c.Centre-seat;toward.Y=0;
        toward=toward.Length()>.3f?toward.Normalized():new Vector3(0,0,1);
        const float size=1.15f;
        var s=c.Stage(born,seat,Heading(toward),size);
        Ground(s,Vector3.Zero,3.2f,wine,fel,false,cry+.95f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.4f,.03f,.34f,cry+.5f,.4f);
        Piece R(Piece p)=>On(p,rise);
        // Ten staves in a ring. The two that face the party hang on the door.
        const float girth=.75f;
        var post=new Vector3(girth*MathF.Cos(.63f),girth*MathF.Sin(.63f),0);
        var door=R(s.Hub("Door",post));
        door.Hinge=SZ;door.Turn.AddRange([(0,0),(cry-.5f,0),(cry-.3f,105),(cry+.4f,105),(cry+.5f,20)]);
        for(int i=0;i<10;i++){
            float a=.314f+.628f*i,high=2.3f+.35f*(i*3%4)/3f;
            var foot=new Vector3(girth*MathF.Cos(a),girth*MathF.Sin(a),-.2f);
            var top=new Vector3(girth*.92f*MathF.Cos(a),girth*.92f*MathF.Sin(a),high);
            bool leaf=i==0||i==9;
            var stave=s.Limb($"Stave {i}",foot,top,.5f,i%2==0?wood:soot,Surface.Bark);
            stave.Segments=6;stave.StartAt=.02f*i;
            var snag=s.Limb($"Snag {i}",top-SZ*.1f,top+new Vector3(.05f*MathF.Cos(a),.05f*MathF.Sin(a),.45f+.2f*(i%3)),.36f,soot,Surface.Bark,kind:Shape.Cone);
            snag.Segments=6;snag.StartAt=.02f*i;
            On(stave,leaf?door:rise);On(snag,leaf?door:rise);
        }
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+1.1f;
            var hip=new Vector3(.6f*MathF.Cos(a),.6f*MathF.Sin(a),.5f);
            var knee=new Vector3(1.15f*MathF.Cos(a),1.15f*MathF.Sin(a),.55f);
            R(s.Limb($"Root thigh {i}",hip,knee,.34f,wood,Surface.Bark));
            R(s.Limb($"Root shin {i}",knee,new Vector3(1.6f*MathF.Cos(a),1.6f*MathF.Sin(a),-.15f),.24f,soot,Surface.Bark,kind:Shape.Cone)).Lavish=i>2;
        }
        R(s.Ovoid("Fel heart",new(0,0,1.1f),SZ,.9f,1.8f,fel,Surface.Plasma,.4f)).UvScroll=new(.1f,.3f);
        R(s.Light("Hollow",new(0,0,1.2f),1.8f,fel,Surface.Corona,.7f)).StartAt=.3f;
        for(int i=0;i<3;i++){
            var ember=R(s.Light($"Wisp {i}",new(.2f*(i-1),0,1.6f+.5f*i),.6f,fel,Surface.Spark,.9f));
            ember.StartAt=.35f+.1f*i;ember.FlashEvery=.3f;ember.FlashOn=.2f;ember.Lavish=i>0;
        }
        // The cry: three rings and a gale leave the open side toward the party.
        float reach=(c.Centre-seat).Length()/size+1.2f;
        var mouth=new Vector3(.9f,0,1.3f);
        Brief(s.Light("Cry",mouth,3.4f,fel,Surface.Starburst,.9f),cry-.12f,.34f,.3f);
        for(int i=0;i<3;i++){
            var ring=s.Add($"Cry ring {i}",Shape.Torus,mouth,1.1f,1.1f,i==1?fel:wine,Surface.Plain,Aim(SX),.6f);
            ring.Thickness=.06f;ring.Segments=28;
            Brief(ring,cry-.1f+.12f*i,.55f,.5f);ring.GrowTo=3.4f;ring.Travel=SX*reach;
            Brief(s.Streak($"Gale {i}",new(.8f,(i-1)*.5f,1.2f),new(reach,(i-1)*1.1f,.9f),.7f,i==1?fel:wine,.6f,Surface.Slipstream),cry-.08f+.06f*i,.4f,.6f).Lavish=i==2;
        }
        for(int i=0;i<10;i++){
            var blade=K9Card(s,$"Leaf {i}",mouth,.3f,.44f,wine,Surface.Leaf,new(-45,0,i*37));
            Arc(blade,mouth+new Vector3(0,.1f*(i%3-1),.1f*(i%2)),new(reach*(.5f+.07f*i),(i-4.5f)*.45f,.1f),.6f+.2f*(i%3),8);
            Brief(blade,cry-.05f+.03f*i,.6f);blade.SwingDegrees=300;blade.Lavish=i%2==1;
        }
        s.Lasts(cry+.95f);

        foreach(int m in c.Marks){
            float tall=F81Tall(m);
            var gust=c.Stage(hit-.05f,Places[m],Heading(toward));
            Brief(gust.Floor("Haste ring",new(0,0,.08f),2.4f,wine,Surface.Wave,.8f),0,.5f,.3f);
            Brief(gust.Floor("Second ring",new(0,0,.1f),2f,fel,Surface.Wave,.6f),.14f,.5f,.3f).Lavish=true;
            Brief(gust.Streak("Wind",new(-1.2f,0,tall*.6f),new(1.1f,0,tall*.6f),.8f,fel,.6f,Surface.Slipstream),.02f,.34f,.6f);
            Brief(gust.Light("Stirred",new(0,0,tall*.6f),2f,fel,Surface.Starburst,.55f),.03f,.3f,.4f);
            for(int i=0;i<2;i++){
                var blade=K9Card(gust,$"Leaf {i}",new(-.8f,.3f*(i*2-1),tall*.7f),.28f,.4f,wine,Surface.Leaf,new(-40,0,90*i));
                Brief(blade,.04f*i,.5f);blade.Travel=new(1.8f,0,-.3f);blade.SwingDegrees=260;blade.Lavish=i==1;
            }
            gust.Lasts(.7f);
        }
        return hit-.2f;
    }

    // ── Ancient Protector · Old Growth · bark-slab stockade ──────────────────
    // Slabs of bark-covered trunk shoot up in a ring round the enemy, lean in
    // and clap together on them. One slab then walks back on its roots and
    // plants itself before the party.
    float F81OldGrowth(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bark=Rgb(.33f,.22f,.13f),moss=Rgb(.26f,.5f,.2f),heart=Rgb(.85f,.36f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),clap=hit-born;
        c.Beats(formed:born+.55f,act:hit-.2f,settle:hit+.12f,end:hit+1.3f);
        float ring=Math.Clamp(c.Spread*.95f,2.1f,3.4f),tall=Math.Min(3.4f,ring*1.35f);
        const int count=8;
        var s=c.Stage(born,c.Centre);
        Ground(s,Vector3.Zero,2*ring+1.4f,main,light,false,clap+.75f);
        // The slab nearest the caster's side is the one that walks home.
        var side=F81Side(c);
        var home=side.Aggregate(Vector3.Zero,(sum,p)=>sum+p)/Math.Max(1,side.Count);
        var back=F81Local(c.Centre,0,home);
        float homeward=Mathf.PosMod(MathF.Atan2(back.Y,back.X),MathF.Tau);
        int walker=(int)MathF.Round(homeward/MathF.Tau*count)%count;
        float lean=Mathf.RadToDeg(MathF.Asin(Math.Min(.92f,(ring-.4f)/tall)));
        for(int i=0;i<count;i++){
            float a=i*MathF.Tau/count;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            var foot=radial*ring;
            var hub=s.Hub($"Slab {i}",foot);
            hub.StartAt=.05f+.04f*i;
            float at=clap-hub.StartAt;
            hub.Path.AddRange([foot-SZ*(tall+.4f),foot,foot,foot-SZ*(tall+.5f)]);hub.PathAt.AddRange([0,.26f,at+.4f,at+.72f]);
            // A turn about the tangent leans the slab out when positive and in over the enemy when negative.
            hub.Hinge=tangent;hub.Turn.AddRange([(0,6),(at-.2f,8),(at,-lean),(at+.05f,-lean+5),(at+.12f,-lean)]);
            Piece S(Piece p)=>On(p,hub);
            var slab=S(s.Limb($"Trunk {i}",foot-SZ*.3f,foot+SZ*tall,1.15f,i%2==0?bark:bark*.82f,Surface.Bark));
            slab.Segments=7;
            S(s.Limb($"Heartwood {i}",foot-radial*.22f+SZ*.1f,foot-radial*.22f+SZ*(tall-.15f),.8f,heart,Surface.Carving)).Segments=7;
            S(s.Ovoid($"Cut {i}",foot+SZ*tall,SZ,1.05f,.22f,heart*.8f,Surface.Carving));
            var cap=S(s.Ovoid($"Moss {i}",foot+radial*.3f+SZ*(tall*.62f),radial,.34f,.7f,moss,Surface.Plasma));
            cap.Lavish=i%2==1;
            var sprig=S(s.Limb($"Sprig {i}",foot+radial*.45f+SZ*(tall*.8f),foot+radial*.8f+SZ*(tall*.95f),.1f,moss,Surface.Plasma,kind:Shape.Cone));
            sprig.Lavish=true;
            if(i==walker)foreach(var p in s.Pieces.Where(x=>x.Parent==hub))F81Until(p,clap+.2f,.05f);
        }
        Brief(s.Light("Clap",new(0,0,tall*.7f),ring*3,light,Surface.Starburst,1),clap-.03f,.34f,.3f);
        Brief(s.Floor("Shock",new(0,0,.14f),2*ring+3,main,Surface.Wave,.9f),clap,.55f,.15f);
        Brief(s.Floor("Aftershock",new(0,0,.16f),2*ring+1.5f,light,Surface.Wave,.7f),clap+.12f,.55f,.15f).Lavish=true;
        for(int i=0;i<10;i++){
            float turn=i*2.399963f,reach=ring+.6f+.5f*(i%3);
            var chip=s.Add($"Splinter {i}",Shape.BevelBlock,default,.34f,.12f,i%3==0?heart:bark,Surface.Bark,new(i*33,30,i*71));
            Arc(chip,new(.4f*MathF.Cos(turn),.4f*MathF.Sin(turn),tall*.8f),new(reach*MathF.Cos(turn),reach*MathF.Sin(turn),.1f),1.2f+.4f*(i%3),8);
            Brief(chip,clap+.01f*i,.55f+.05f*(i%4));chip.SwingDegrees=340;chip.Lavish=i>5;
        }
        for(int i=0;i<6;i++){
            float turn=i*MathF.Tau/6+.4f;
            var blade=K9Card(s,$"Leaf {i}",new(1.2f*MathF.Cos(turn),1.2f*MathF.Sin(turn),tall),.34f,.46f,moss,Surface.Leaf,new(-50,0,i*60));
            Brief(blade,clap+.04f*i,.7f);blade.Travel=new(.5f*MathF.Cos(turn),.5f*MathF.Sin(turn),-tall+.1f);blade.SwingDegrees=220;blade.Lavish=i%2==1;
        }
        s.Lasts(clap+.78f);
        foreach(int m in c.Marks){
            var crush=c.Stage(hit,Places[m]);
            Brief(crush.Light("Crushed",new(0,0,1),2.4f,light,Surface.Starburst,.9f),0,.26f,.3f);
            Brief(crush.Floor("Ring",new(0,0,.12f),2.8f,main,Surface.Wave,.8f),0,.4f,.2f).Lavish=true;
            crush.Lasts(.5f);
        }

        // The walker: a shorter slab on two root legs that crosses to the party and plants.
        var facing=c.Facing.Normalized();
        var post=K9Open(home+facing*2.2f,1.2f,facing);
        var walk=c.Stage(hit+.2f,Vector3.Zero);
        var start=W(c.Centre)+new Vector3(MathF.Cos(walker*MathF.Tau/count),MathF.Sin(walker*MathF.Tau/count),0)*ring;
        var goal=W(post);
        const float trip=.6f;
        float height=tall*.8f;
        var way=goal-start;way.Z=0;
        way=way.Length()>.1f?way.Normalized():SX;
        var across=new Vector3(-way.Y,way.X,0);
        Ground(walk,goal,2.4f,main,light,false,1.1f);
        var stride=walk.Hub("Walker",start);
        stride.Path.AddRange([start,start,goal,goal,goal-SZ*(height+.9f)]);stride.PathAt.AddRange([0,.05f,.05f+trip,.92f,1.1f]);
        stride.Animate=(p,t)=>{
            if(t<.05f||t>.05f+trip)return;
            float beat=(t-.05f)*MathF.Tau*2.5f;
            p.Node.Basis=new Basis(way,.1f*MathF.Sin(beat));
            p.Node.Position+=SZ*(.14f*MathF.Abs(MathF.Sin(beat)));
        };
        Piece T(Piece p)=>On(p,stride);
        T(walk.Limb("Walking trunk",start+SZ*.4f,start+SZ*height,1.1f,bark,Surface.Bark)).Segments=7;
        T(walk.Limb("Walking heartwood",start-way*.2f+SZ*.5f,start-way*.2f+SZ*(height-.15f),.78f,heart,Surface.Carving)).Segments=7;
        T(walk.Ovoid("Walking cut",start+SZ*height,SZ,1f,.22f,heart*.8f,Surface.Carving));
        T(walk.Ovoid("Walking moss",start+way*.3f+SZ*(height*.6f),way,.34f,.7f,moss,Surface.Plasma));
        for(int leg=-1;leg<=1;leg+=2){
            var hip=start+across*(leg*.3f)+SZ*.55f;
            var swing=T(walk.Hub($"Hip {leg}",hip));
            swing.Hinge=across;
            for(int k=0;k<=5;k++)swing.Turn.Add((.05f+trip*k/5f,k==0||k==5?0:leg*(k%2==0?-26:26)));
            On(walk.Limb($"Root leg {leg}",hip,hip+way*.2f-SZ*.5f,.3f,bark,Surface.Bark),swing);
            On(walk.Limb($"Root toe {leg}",hip+way*.2f-SZ*.5f,hip+way*.6f-SZ*.5f,.2f,bark,Surface.Bark,kind:Shape.Cone),swing);
        }
        Brief(walk.Floor("Planted",goal+SZ*.1f,4.6f,main,Surface.Wave,.85f),.05f+trip,.5f,.2f);
        Brief(walk.Light("Guard light",goal+SZ*(height*.5f),3,light,Surface.Corona,.6f),.05f+trip,.42f,.5f);
        for(int i=0;i<side.Count;i++)
            Brief(walk.Floor($"Ward {i}",W(side[i])+SZ*.08f,2.1f,light,Surface.Corona,.7f),.1f+trip,.4f,.4f).Lavish=i>2;
        walk.Lasts(1.12f);

        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.5f,6);
        Scatter(fx,c.Pal,Up*.4f,0,.9f,40,true);
        Quake(c,born+.08f,.07f,.3f);Quake(c,hit+.87f,.05f,.2f);
        return hit-.25f;
    }

    // ── Thorn Lasher · Burr Flick · spiked burr ──────────────────────────────
    // A tendril beside the lasher whips a spiked burr off its tip. The burr
    // sticks on the target, swells and bursts into pollen.
    float F82BurrFlick(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color violet=Rgb(.5f,.25f,.68f),lime=Rgb(.6f,.85f,.2f),straw=Rgb(.9f,.8f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.6f),flick=hit-.26f,snap=flick-born,fly=hit-flick;
        c.Beats(formed:born+.22f,act:flick,settle:hit+.1f,end:hit+.65f);
        var dir=K9Dir(c);
        var spot=K9Open(c.Source+dir*.9f,.5f,dir);
        var s=c.Stage(born,spot,Heading(dir));
        s.Floor("Soil",new(0,0,.05f),1.3f,Rgb(.04f,.03f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
        var whip=s.Hub("Whip",Vector3.Zero);
        whip.Hinge=SY;whip.Turn.AddRange([(0,-28),(snap-.1f,-36),(snap,34),(snap+.1f,18)]);
        whip.Sizes.AddRange([(0,.15f),(.14f,1)]);
        On(s.Limb("Stem",new(0,0,-.1f),new(-.12f,0,.6f),.14f,lime*.7f,Surface.Bark),whip);
        On(s.Limb("Tip",new(-.12f,0,.6f),new(.02f,0,1.15f),.09f,lime,Surface.Bark,kind:Shape.Cone),whip);
        On(K9Card(s,"Leaflet",new(-.1f,0,.45f),.26f,.36f,lime,Surface.Leaf,new(-40,0,60)),whip);
        foreach(var p in s.Pieces.Where(x=>x.Parent==whip))F81Until(p,snap+.35f,.1f);
        s.Lasts(snap+.4f);

        var air=c.Stage(born,Vector3.Zero);
        var tipAt=W(spot)+SZ*1.2f;
        float pop=snap+fly+.14f;
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*(F81Tall(m)*.6f);
            // The burr waits on the tip, flies in a low arc, sticks and swells.
            var burr=air.Hub($"Burr {m}",tipAt);
            burr.Path.Add(tipAt);burr.PathAt.Add(0);
            for(int k=0;k<=8;k++){
                float u=k/8f;
                burr.Path.Add(tipAt.Lerp(chest,u)+SZ*(4*u*(1-u)*.7f));burr.PathAt.Add(snap+fly*u);
            }
            burr.Path.Add(chest);burr.PathAt.Add(pop+.1f);
            burr.SpinDegreesPerSecond=420;
            burr.Sizes.AddRange([(0,1),(snap+fly,1),(snap+fly+.12f,1.7f)]);
            Piece B(Piece p){On(p,burr);p.StartAt=.1f;p.FadeIn=.08f;F81Until(p,pop+.01f,.04f);return p;}
            B(air.Ovoid($"Core {m}",tipAt,SZ,.3f,.3f,violet,Surface.Plasma));
            Vector3[] quills=[SX,-SX,SY,-SY,SZ,-SZ,new(.6f,.6f,.5f),new(-.6f,.6f,-.5f),new(.6f,-.6f,-.5f),new(-.6f,-.6f,.5f)];
            for(int i=0;i<quills.Length;i++){
                var q=quills[i].Normalized();
                var spike=B(air.Limb($"Spike {m}/{i}",tipAt+q*.1f,tipAt+q*.3f,.09f,i%3==0?straw:lime,Surface.Ivory,kind:Shape.Cone));
                spike.Segments=6;spike.Lavish=i>6;
            }
            B(air.Light($"Burr glint {m}",tipAt,.6f,light,Surface.Spark,.6f));
            Brief(air.Light($"Stick {m}",chest,1.1f,main,Surface.Spark,.8f),snap+fly-.02f,.14f,.5f);
            var puff=air.Light($"Pollen {m}",chest,2.1f,straw,Surface.Smoke,.6f);
            Brief(puff,pop,.5f,.4f);puff.Travel=SZ*.4f;
            Brief(air.Light($"Pop {m}",chest,1.7f,light,Surface.Starburst,.9f),pop-.02f,.2f,.3f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6;
                var grain=air.Light($"Grain {m}/{i}",chest,.3f,i%2==0?straw:lime,Surface.Spark,.95f);
                Brief(grain,pop,.4f);grain.Travel=new(.8f*MathF.Cos(a),.8f*MathF.Sin(a),.3f+.2f*(i%2));grain.Lavish=i>3;
            }
            Brief(air.Floor($"Pollen ring {m}",W(Places[m])+SZ*.07f,2f,main,Surface.Wave,.7f),pop,.4f,.3f);
        }
        air.Lasts(pop+.55f);
        return flick;
    }

    // ── Thorn Lasher · Wilt · drooping bud ───────────────────────────────────
    // A bulb pushes up among the enemy and lifts a fat closed bud. The bud nods
    // at the stalk joint, blackens and drops, and a sour stain spreads under
    // every foe.
    float F82Wilt(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color sick=Rgb(.62f,.7f,.2f),bruise=Rgb(.42f,.2f,.52f),rust=Rgb(.5f,.27f,.12f),rot=Rgb(.08f,.06f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),fall=hit-born;
        c.Beats(formed:born+.42f,act:hit-.36f,settle:hit+.1f,end:hit+.9f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Centre,1.6f,-dir);
        var s=c.Stage(born,seat,Heading(dir),1.2f);
        Ground(s,Vector3.Zero,2.6f,main,light,false,fall+.9f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.6f,.04f,.34f,fall+.5f,.36f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Ovoid("Bulb",new(0,0,.3f),SZ,1.05f,.9f,rust,Surface.Bark));
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.4f;
            var husk=R(s.Limb($"Husk {i}",new(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.2f),new(.62f*MathF.Cos(a),.62f*MathF.Sin(a),.85f),.3f,bruise,Surface.Bark,kind:Shape.Cone));
            husk.Segments=6;husk.Lavish=i%2==1;
        }
        Vector3[] stalk=[new(0,0,.6f),new(.1f,0,1.2f),new(.04f,0,1.75f)];
        for(int j=1;j<stalk.Length;j++)R(s.Limb($"Stalk {j}",stalk[j-1],stalk[j],.2f-.03f*j,sick*.75f,Surface.Bark));
        var joint=stalk[^1];
        R(s.Ovoid("Joint",joint,SZ,.24f,.24f,bruise,Surface.Bark));
        // The bud nods forward at the joint, blackens, then drops to the floor.
        float nod=fall-.36f,drop=fall-.1f;
        var landing=new Vector3(.75f,0,.3f);
        var droop=R(s.Hub("Droop",joint));
        droop.Hinge=SY;droop.Turn.AddRange([(0,-6),(nod,-6),(nod+.2f,118),(drop,126)]);
        droop.Path.AddRange([joint,joint,landing]);droop.PathAt.AddRange([0,drop,fall]);
        Piece D(Piece p){On(p,droop);F81Until(p,fall+.04f,.04f);return p;}
        D(s.Limb("Neck",joint,joint+new Vector3(0,0,.4f),.13f,sick*.75f,Surface.Bark));
        D(s.Ovoid("Bud",joint+new Vector3(0,0,.95f),SZ,.9f,1.2f,sick,Surface.Plasma));
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5;
            var sepal=D(s.Limb($"Sepal {i}",joint+new Vector3(.2f*MathF.Cos(a),.2f*MathF.Sin(a),.4f),joint+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),1.05f),.22f,bruise,Surface.Bark,kind:Shape.Cone));
            sepal.Segments=6;sepal.Lavish=i>2;
        }
        D(s.Limb("Bud tip",joint+new Vector3(0,0,1.45f),joint+new Vector3(0,0,1.78f),.3f,bruise,Surface.Bark,kind:Shape.Cone));
        var blight=s.Ovoid("Blackening",joint+new Vector3(0,0,.95f),SZ,.95f,1.25f,rot,Surface.Plasma);
        blight.StartAt=nod+.1f;blight.FadeIn=.3f;D(blight);
        Brief(s.Light("Splat",landing,2.4f,light,Surface.Starburst,.8f),fall-.02f,.24f,.3f);
        var spill=s.Floor("Sour spill",landing with{Z=.09f},3.2f,rot,Surface.Veil,.8f);
        spill.Blend=Blend.Alpha;Brief(spill,fall,.85f,.2f);
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.7f;
            var gob=s.Add($"Rot {i}",Shape.Sphere,default,.22f,.22f,i%2==0?rot:bruise,Surface.Plasma);
            Arc(gob,landing,landing+new Vector3(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),-.22f),.6f+.15f*(i%3),8);
            Brief(gob,fall+.01f*i,.42f);gob.Lavish=i>2;
        }
        s.Lasts(fall+.9f);

        foreach(int m in c.Marks){
            var sour=c.Stage(hit,Places[m]);
            var stain=sour.Floor("Stain",new(0,0,.06f),2.6f,rot,Surface.Veil,.8f);
            stain.Blend=Blend.Alpha;stain.GrowFrom=.2f;stain.Duration=.35f;stain.FadeIn=.1f;
            var film=sour.Floor("Film",new(0,0,.08f),2.4f,sick*.6f,Surface.Smoke,.5f);
            film.GrowFrom=.2f;film.Duration=.4f;film.SpinDegreesPerSecond=30;
            Brief(sour.Floor("Creep",new(0,0,.1f),3f,main,Surface.Wave,.7f),0,.5f,.2f);
            for(int i=0;i<3;i++){
                float a=i*2.1f+m;
                var bubble=sour.Add($"Bubble {i}",Shape.Sphere,new(.6f*MathF.Cos(a),.6f*MathF.Sin(a),.12f),.2f,.2f,sick,Surface.Plasma,default,.7f);
                Brief(bubble,.1f+.12f*i,.3f,.3f);bubble.GrowTo=1.5f;bubble.Lavish=i>0;
            }
            var wisp=sour.Light("Sour air",new(0,0,.7f),1.8f,bruise,Surface.Smoke,.45f);
            Brief(wisp,.08f,.7f,.5f);wisp.Travel=SZ*.8f;
            sour.Lasts(.85f);
        }
        Quake(c,born+.05f,.04f,.25f);
        return hit-.4f;
    }

    // ── Thorn Lasher · Whip Thorn · barbed vine whip ─────────────────────────
    // A long barbed cane cracks out from the lasher, takes three turns round
    // the target and rips back. Plates and wards tear away on the barbs.
    float F82WhipThorn(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color cane=Rgb(.46f,.26f,.62f),leaf=Rgb(.3f,.6f,.22f),thorn=Rgb(.95f,.5f,.15f),plate=Rgb(.5f,.54f,.6f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.8f),rip=hit-born;
        c.Beats(formed:born+.5f,act:hit-.12f,settle:hit+.1f,end:hit+.8f);
        foreach(int m in c.Marks){
            float tall=F81Tall(m);
            var line=Places[m]-c.Source;line.Y=0;
            float reach=Math.Max(1.5f,line.Length());
            var s=c.Stage(born,Places[m],Heading(line));
            s.Floor("Shade",new(0,0,.05f),2.4f,Rgb(.03f,.02f,.04f),Surface.Veil,.5f).Blend=Blend.Alpha;
            // The cane runs out from the caster in links, each a beat after the last, and leaves from the far end first.
            const int links=9;
            Vector3 Run(float u)=>new(-reach+.5f+(reach-1.1f)*u,.12f*MathF.Sin(u*9),1.15f-.25f*MathF.Sin(u*MathF.PI)+.15f*u);
            for(int i=0;i<links;i++){
                Vector3 a=Run(i/(float)links),b=Run((i+1)/(float)links);
                float gone=rip+.1f+.025f*(links-i);
                var link=s.Limb($"Cane {i}",a,b,.13f,cane,Surface.Bark);
                link.StartAt=.03f*i;link.Sizes.AddRange([(0,.2f),(.06f,1)]);
                F81Until(link,gone,.05f);
                if(i%2==1){
                    var barb=s.Limb($"Barb {i}",b,b+new Vector3(-.08f,.14f*(i%4==1?1:-1),.2f),.08f,thorn,Surface.Ivory,kind:Shape.Cone);
                    barb.StartAt=link.StartAt;F81Until(barb,gone,.05f);barb.Lavish=i>4;
                }
                if(i%3==1){
                    var blade=K9Card(s,$"Leaf {i}",b,.24f,.36f,leaf,Surface.Leaf,new(-50,0,40*i));
                    blade.StartAt=link.StartAt+.04f;F81Until(blade,gone,.05f);blade.Lavish=true;
                }
            }
            // Three coils drop round the target, draw tight on the hit and are dragged back with the cane.
            for(int k=0;k<3;k++){
                float high=tall*(.28f+.24f*k),wrap=.3f+.07f*k,held=rip-wrap;
                var hoop=new Vector3(0,0,high);
                var coil=s.Hub($"Coil {k}",hoop);
                coil.StartAt=wrap;
                coil.Sizes.AddRange([(0,1.7f),(.1f,1.12f),(held-.03f,1.12f),(held,.9f)]);
                coil.Path.AddRange([hoop,hoop,new(-reach*.5f,0,1.1f)]);coil.PathAt.AddRange([0,held+.03f,held+.3f]);
                coil.Animate=(p,t)=>p.Node.Basis=p.Node.Basis*new Basis(SZ,t*5);
                var band=On(s.Add($"Coil cane {k}",Shape.Torus,hoop,1.25f,1.25f,cane,Surface.Bark),coil);
                band.Thickness=.1f;band.Segments=20;F81Until(band,rip+.3f,.06f);
                for(int j=0;j<4;j++){
                    float turn=j*MathF.Tau/4+k;
                    var spoke=new Vector3(MathF.Cos(turn),MathF.Sin(turn),0);
                    var barb=On(s.Limb($"Coil thorn {k}/{j}",hoop+spoke*.6f,hoop+spoke*.86f,.1f,thorn,Surface.Ivory,kind:Shape.Cone),coil);
                    F81Until(barb,rip+.3f,.06f);barb.Lavish=j%2==1;
                }
            }
            for(int i=0;i<6;i++){
                float turn=i*MathF.Tau/6+.5f;
                var scrap=s.Add($"Plate {i}",Shape.BevelBlock,default,.36f,.28f,i%2==0?plate:plate*.75f,Surface.Bronze,new(i*45,25,i*70));
                Arc(scrap,new(0,0,tall*.6f),new(-.9f+1.5f*MathF.Cos(turn),1.5f*MathF.Sin(turn),.1f),1+.25f*(i%3),8);
                Brief(scrap,rip+.02f*i,.5f);scrap.SwingDegrees=320;scrap.Lavish=i>3;
            }
            for(int i=0;i<2;i++){
                var ward=s.Add($"Ward {i}",Shape.Torus,new(0,0,tall*(.4f+.3f*i)),1.5f,1.5f,light,Surface.Plain,default,.7f);
                ward.Thickness=.05f;ward.Segments=24;
                Brief(ward,rip,.4f);ward.GrowTo=1.8f;ward.Travel=new(-1.2f,0,.3f);ward.Lavish=i==1;
            }
            Brief(s.Light("Rip",new(0,0,tall*.6f),2.6f,light,Surface.Starburst,.95f),rip-.02f,.24f,.3f);
            Brief(s.Streak("Crack",new(-reach+.6f,0,1.2f),new(-.3f,0,1.1f),.5f,light,.7f),0,.3f,.5f);
            Brief(s.Floor("Ring",new(0,0,.1f),3f,main,Surface.Wave,.8f),rip,.45f,.2f);
            s.Lasts(rip+.8f);
        }
        return born+.08f;
    }

    // ── Thorn Lasher · Bramble Bed · thorn runners ───────────────────────────
    // A crown of buds breaks the soil among the enemy. Thorn runners race out
    // across the floor into a mat and cinch round every foe's ankles, and the
    // buds light one by one as the drained glow runs back along the runners.
    float F82BrambleBed(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color green=Rgb(.13f,.34f,.15f),bud=Rgb(.82f,.16f,.5f),sap=Rgb(.92f,.6f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),cinch=hit-born,race=Math.Max(.3f,cinch-.8f);
        c.Beats(formed:born+.95f,act:hit-.14f,settle:hit+.12f,end:hit+1.2f);
        var seat=K9Open(c.Centre,1.2f,-K9Dir(c));
        var s=c.Stage(born,seat);
        Ground(s,Vector3.Zero,2.8f,main,light,false,cinch+1.15f);
        var mat=s.Floor("Mat",new(0,0,.07f),2*c.Spread+2.4f,green,Surface.Web,.75f);
        mat.Blend=Blend.Alpha;mat.StartAt=race+.1f;mat.FadeIn=.35f;mat.GrowFrom=.3f;mat.Duration=.4f;
        var rise=K9Rise(s,"Rise",Vector3.Zero,1.6f,.04f,.32f,cinch+.75f,.36f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Ovoid("Knot",new(0,0,.25f),SZ,1.2f,.7f,green,Surface.Bark));
        R(s.Limb("Crown thorn",new(0,0,.5f),new(0,0,1.1f),.2f,sap,Surface.Ivory,kind:Shape.Cone));
        const int buds=6;
        var tips=new Vector3[buds];
        for(int i=0;i<buds;i++){
            float a=i*MathF.Tau/buds+.3f;
            var foot=new Vector3(.4f*MathF.Cos(a),.4f*MathF.Sin(a),.4f);
            tips[i]=new Vector3(.75f*MathF.Cos(a),.75f*MathF.Sin(a),1.05f+.12f*(i%2));
            R(s.Limb($"Stem {i}",foot,tips[i],.13f,green,Surface.Bark)).StartAt=.05f+.03f*i;
            R(s.Ovoid($"Bud {i}",tips[i]+SZ*.2f,SZ,.36f,.5f,bud,Surface.Plasma)).StartAt=.1f+.03f*i;
            var sepal=R(s.Limb($"Sepal {i}",tips[i]-SZ*.04f,tips[i]+SZ*.2f,.3f,green,Surface.Bark,kind:Shape.Cone));
            sepal.StartAt=.1f+.03f*i;sepal.Segments=6;sepal.Lavish=i%2==1;
        }
        int n=0;
        foreach(int m in c.Marks){
            var end=F81Local(seat,0,Places[m]);
            end.Z=0;
            float far=Math.Max(.9f,end.Length());
            var along=end.Length()>.2f?end.Normalized():SX;
            var across=new Vector3(-along.Y,along.X,0);
            int order=n;
            // One runner to each foe, laid link by link from the crown.
            const int links=6;
            Vector3 Run(float u)=>along*(.5f+(far-1.05f)*u)+across*(.22f*MathF.Sin(u*7+order))+SZ*.12f;
            var path=new List<Vector3>();
            for(int i=0;i<=links;i++)path.Add(Run(i/(float)links));
            for(int i=0;i<links;i++){
                var vine=s.Limb($"Runner {m}/{i}",path[i],path[i+1],.12f,green,Surface.Bark);
                vine.StartAt=race+.06f*i+.02f*n;vine.Sizes.AddRange([(0,.15f),(.07f,1)]);
                F81Until(vine,cinch+.85f,.1f);
                if(i%2==0){
                    var barb=s.Limb($"Thorn {m}/{i}",path[i+1],path[i+1]+across*.1f+SZ*.22f,.09f,sap,Surface.Ivory,kind:Shape.Cone);
                    barb.StartAt=vine.StartAt+.04f;F81Until(barb,cinch+.85f,.1f);barb.Lavish=i>0;
                }
            }
            // The loop round the ankles: thrown wide, then drawn tight on the hit.
            var ankle=along*far+SZ*.22f;
            var snare=s.Hub($"Snare {m}",ankle);
            snare.StartAt=race+.4f+.02f*n;
            float grip=cinch-snare.StartAt;
            snare.Sizes.AddRange([(0,.3f),(.12f,1.45f),(grip-.08f,1.45f),(grip,.82f),(grip+.06f,.9f)]);
            var band=On(s.Add($"Snare cane {m}",Shape.Torus,ankle,1.3f,1.3f,green,Surface.Bark),snare);
            band.Thickness=.11f;band.Segments=20;F81Until(band,cinch+.85f,.1f);
            for(int j=0;j<5;j++){
                float turn=j*MathF.Tau/5+n;
                var spoke=new Vector3(MathF.Cos(turn),MathF.Sin(turn),0);
                var barb=On(s.Limb($"Snare thorn {m}/{j}",ankle+spoke*.62f,ankle+spoke*.82f+SZ*.14f,.1f,sap,Surface.Ivory,kind:Shape.Cone),snare);
                F81Until(barb,cinch+.85f,.1f);barb.Lavish=j>2;
            }
            Brief(s.Light($"Cinch {m}",ankle+SZ*.3f,2f,light,Surface.Starburst,.9f),cinch-.02f,.24f,.3f);
            Brief(s.Floor($"Bind ring {m}",along*far+SZ*.1f,2.8f,main,Surface.Wave,.85f),cinch,.45f,.2f).Lavish=n>1;
            // The drained glow runs home along the runner and its bud lights.
            var crown=tips[n%buds]+SZ*.2f;
            var glow=s.Light($"Drawn glow {m}",ankle,.8f,sap,Surface.Spark,.95f);
            for(int i=links;i>=0;i--)glow.Path.Add(path[i]+SZ*.2f);
            glow.Path.Add(crown);
            Brief(glow,cinch+.06f+.05f*n,.42f);
            var lit=R(s.Light($"Bud light {m}",crown,1.1f,bud,Surface.Corona,.9f));
            lit.StartAt=cinch+.46f+.05f*n;lit.FadeIn=.08f;
            n++;
        }
        s.Lasts(cinch+1.15f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.5f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.2f,0,.7f,26,true);
        Quake(c,born+.05f,.05f,.3f);
        return hit-.3f;
    }

    // ── Thorn Lasher · Red Blossom · ivory pitcher plant · Light ─────────────
    // A tall marble pitcher with a gold lip rises from pale soil before the
    // caster and lifts its lid. Tendrils prick every foe and gold motes are
    // drawn into it. The lid closes, the pitcher swells and drips light onto
    // the caster.
    float F82RedBlossom(Casting c)
    {
        c.Tone=null;
        Color marble=Rgb(.6f,.58f,.52f),shade=Rgb(.44f,.43f,.42f),gold=Rgb(1,.8f,.3f),sky=Rgb(.6f,.82f,.98f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),drink=hit-born;
        c.Beats(formed:born+.5f,act:hit-.3f,settle:hit+.12f,end:hit+1.2f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*2.3f+new Vector3(0,0,-.9f),1.2f,dir);
        const float size=1.25f;
        var s=c.Stage(born,seat,Heading(dir),size);
        Ground(s,Vector3.Zero,2.8f,gold*.7f,sky,false,drink+1.15f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.4f,.04f,.4f,drink+.8f,.36f);
        rise.Sizes.AddRange([(0,1),(drink+.5f,1),(drink+.62f,1.14f),(drink+.78f,1.04f)]);
        Piece R(Piece p)=>On(p,rise);
        R(s.Limb("Foot",new(0,0,-.2f),new(0,0,.35f),.6f,shade,Surface.Carving));
        R(s.Ovoid("Belly",new(0,0,.95f),SZ,1.35f,1.7f,marble,Surface.Carving));
        R(s.Limb("Neck",new(0,0,1.5f),new(0,0,2.25f),.78f,marble,Surface.Carving));
        var bowl=R(s.Add("Mouth",Shape.Cone,new(0,0,2.45f),1.25f,.6f,marble,Surface.Carving,new(180,0,0)));
        bowl.Segments=24;
        var lip=R(s.Add("Lip",Shape.Torus,new(0,0,2.74f),1.22f,1.22f,gold,Surface.Bronze));
        lip.Thickness=.1f;lip.Segments=28;
        var girdle=R(s.Add("Girdle",Shape.Torus,new(0,0,1.5f),.86f,.86f,gold,Surface.Bronze));
        girdle.Thickness=.1f;girdle.Segments=24;
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            var rib=R(s.Limb($"Flute {i}",new(.52f*MathF.Cos(a),.52f*MathF.Sin(a),.4f),new(.6f*MathF.Cos(a),.6f*MathF.Sin(a),1.3f),.1f,shade,Surface.Carving));
            rib.Lavish=i%2==1;
            var bead=R(s.Ovoid($"Dew {i}",new(.7f*MathF.Cos(a+.5f),.7f*MathF.Sin(a+.5f),.8f+.12f*(i%3)),SZ,.13f,.16f,sky,Surface.Plasma));
            bead.Lavish=i>2;
        }
        var nectar=R(s.Add("Nectar",Shape.Disc,new(0,0,2.66f),2.1f,2.1f,gold,Surface.Stud,new(90,0,0),.9f));
        nectar.StartAt=.5f;
        R(s.Light("Glow",new(0,0,2.8f),1.8f,gold,Surface.Corona,.7f)).StartAt=.5f;
        // The lid is hinged at the back of the lip and lifts toward the foes.
        var lid=R(s.Hub("Lid",new(-.6f,0,2.78f)));
        lid.Hinge=SY;lid.Turn.AddRange([(0,0),(.42f,0),(.62f,-72),(drink+.42f,-72),(drink+.54f,0)]);
        On(s.Ovoid("Lid cap",new(0,0,2.84f),SZ,1.3f,.3f,marble,Surface.Carving),lid);
        On(s.Ovoid("Lid knob",new(0,0,3.02f),SZ,.24f,.24f,gold,Surface.Bronze),lid);
        var frill=On(s.Add("Lid rim",Shape.Torus,new(0,0,2.84f),1.26f,1.26f,gold,Surface.Bronze),lid);
        frill.Thickness=.07f;frill.Segments=24;
        s.Lasts(drink+1.16f);

        var draw=c.Stage(born,Vector3.Zero);
        var cup=W(seat)+SZ*(2.75f*size);
        int n=0;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            var chest=feet+SZ*(F81Tall(m)*.6f);
            var vine=draw.Streak($"Tendril {m}",cup,chest,.22f,marble.Lerp(gold,.4f),.8f);
            vine.StartAt=drink-.34f+.03f*n;vine.FadeIn=.14f;F81Until(vine,drink+.4f,.15f);
            Brief(draw.Light($"Prick {m}",chest,1.9f,gold,Surface.Starburst,.95f),drink-.02f,.26f,.3f);
            Brief(draw.Floor($"Pale ring {m}",feet+SZ*.1f,2.8f,sky,Surface.Wave,.8f),drink,.45f,.2f).Lavish=n>1;
            for(int i=0;i<3;i++){
                var mote=draw.Light($"Mote {m}/{i}",chest,.9f-.15f*i,gold,Surface.Spark,1);
                Arc(mote,chest,cup,.9f+.4f*i,10);
                Brief(mote,drink+.02f+.06f*i+.02f*n,.3f,.7f);mote.Lavish=i==2;
            }
            n++;
        }
        // Fed, the pitcher drips light onto its caster.
        var self=W(c.Source);
        float mine=F81Tall(c.Who.Id);
        for(int i=0;i<4;i++){
            var drip=draw.Light($"Drip {i}",cup,.7f,i%2==0?gold:sky,Surface.Spark,1);
            Arc(drip,cup-SZ*(.8f*size),self+SZ*(mine*.7f),1.2f+.2f*i,10);
            Brief(drip,drink+.6f+.07f*i,.34f);drip.Lavish=i>1;
        }
        Brief(draw.Floor("Fed ring",self+SZ*.08f,2.6f,gold,Surface.Corona,.8f),drink+.9f,.4f,.4f);
        Brief(draw.Light("Fed",self+SZ*(mine*.6f),2.4f,sky,Surface.Starburst,.7f),drink+.9f,.36f,.4f);
        draw.Lasts(drink+1.3f);
        Quake(c,born+.05f,.05f,.3f);
        return hit-.34f;
    }

    // ── Bog Giant · Bog Rake · bogwood claws ─────────────────────────────────
    // Three black spikes of bog wood chop down through the target on the blow
    // and fling a spatter of mud on behind it.
    float F83BogRake(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bog=Rgb(.2f,.25f,.34f),moss=Rgb(.3f,.52f,.2f),rust=Rgb(.8f,.42f,.14f),mud=Rgb(.3f,.22f,.15f);
        float hit=c.Contact;
        const float lead=.22f;
        foreach(int m in c.Marks){
            float tall=F81Tall(m);
            var s=c.Stage(hit-lead,Places[m],Heading(c.Line));
            s.Floor("Mud smear",new(.5f,0,.05f),2.6f,mud*.4f,Surface.Veil,.6f).Blend=Blend.Alpha;
            // The spikes swing down about a point above and short of the target.
            var pivot=new Vector3(-1f,0,tall*.75f+.5f);
            var chop=s.Hub("Chop",pivot);
            chop.Hinge=SY;chop.Turn.AddRange([(0,-48),(.09f,-52),(lead,24),(lead+.08f,62),(lead+.2f,68)]);
            for(int i=0;i<3;i++){
                float off=(i-1)*.32f,len=1.15f+(i==1?.12f:0);
                var root=pivot+new Vector3(.1f,off,0);
                var tip=root+new Vector3(len,off*.25f,0);
                var spike=On(s.Limb($"Spike {i}",root,tip,.2f,bog,Surface.Bark,kind:Shape.Cone),chop);
                spike.Segments=6;
                var cuff=On(s.Ovoid($"Moss {i}",root+new Vector3(.2f,0,.04f),SX,.26f,.3f,moss,Surface.Plasma),chop);
                var stain=On(s.Limb($"Iron stain {i}",root+new Vector3(len*.62f,off*.15f,0),tip,.1f,rust,Surface.Ivory,kind:Shape.Cone),chop);
                foreach(var p in new[]{spike,cuff,stain}){
                    p.StartAt=.02f*i;p.Sizes.AddRange([(0,.2f),(.08f,1)]);
                    F81Until(p,lead+.24f,.06f);
                }
                Brief(s.Streak($"Gash {i}",new(-.35f,off,tall*.95f),new(.3f,off*1.1f,tall*.3f),.34f,i==1?light:main,.9f),lead-.03f,.26f,.5f);
                Brief(s.Streak($"Furrow {i}",new(.1f,off,.12f),new(1.5f,off*1.5f,.12f),.3f,mud,.7f),lead+.04f,.5f,.6f).Blend=Blend.Alpha;
            }
            for(int i=0;i<7;i++){
                float a=(i-3)*.28f,girth=.16f+.05f*(i%3);
                var gob=s.Add($"Mud {i}",Shape.Sphere,default,girth,girth,i%3==0?rust*.6f:mud,Surface.Plasma);
                Arc(gob,new(.2f,0,.3f),new(1.4f+.35f*(i%3),1.6f*MathF.Sin(a),.08f),.5f+.2f*(i%2),8);
                Brief(gob,lead+.02f*(i%4),.42f);gob.Lavish=i>3;
            }
            Brief(s.Light("Blow",new(0,0,tall*.6f),1.9f,light,Surface.Starburst,.9f),lead-.02f,.2f,.3f);
            Brief(s.Floor("Splash",new(.4f,0,.08f),2.2f,main,Surface.Wave,.6f),lead,.4f,.3f);
            s.Lasts(.8f);
        }
        return hit;
    }

    // ── Bog Giant · Sod Wall · turf bank ─────────────────────────────────────
    // Blocks of cut turf slide up out of the mire and stack into a low bank
    // before the party. Cattails sprout along its top and a green sheen passes
    // to each ally.
    float F83SodWall(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color grass=Rgb(.3f,.58f,.22f),russet=Rgb(.52f,.27f,.14f),dew=Rgb(.6f,.8f,.95f),peat=Rgb(.2f,.15f,.13f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1f),bless=hit-born;
        c.Beats(formed:born+.62f,act:hit-.25f,settle:hit+.1f,end:hit+.9f);
        var dir=c.Facing.Normalized();
        var seat=K9Open(c.Centre+dir*2.3f,1.2f,dir);
        var s=c.Stage(born,seat,Heading(dir));
        Ground(s,Vector3.Zero,4.4f,main,light,true,bless+.9f);
        // Two courses laid across the party's front, each block a beat after the last.
        const float step=.82f;
        int laid=0;
        var crest=new List<Vector3>();
        for(int course=0;course<2;course++){
            int blocks=5-course;
            for(int i=0;i<blocks;i++){
                var rest=new Vector3(.06f*(i%2),(i-(blocks-1)*.5f)*step,.36f+.64f*course);
                var hub=s.Hub($"Sod {course}/{i}",rest);
                hub.StartAt=.05f+.05f*laid;
                float deep=1.5f+.7f*course;
                hub.Path.AddRange([rest-SZ*deep,rest+SZ*.08f,rest,rest,rest-SZ*(deep+.1f)]);
                hub.PathAt.AddRange([0,.16f,.2f,bless+.45f-hub.StartAt,bless+.75f-hub.StartAt]);
                On(s.Add($"Peat {course}/{i}",Shape.BevelBlock,rest,step-.04f,.62f,(i+course)%2==0?peat:peat*1.25f,Surface.Masonry,new(0,0,90)),hub);
                var turf=On(s.Ovoid($"Turf {course}/{i}",rest+SZ*.3f,SZ,.8f,.26f,grass,Surface.Plasma),hub);
                turf.Lavish=course==0&&i%2==1;
                if(course==1||i==0||i==blocks-1)crest.Add(rest+SZ*.36f);
                laid++;
            }
        }
        for(int i=0;i<crest.Count;i++){
            var foot=crest[i];
            float high=.8f+.18f*(i%3),sprout=.62f+.04f*i;
            var stalk=s.Limb($"Stalk {i}",foot,foot+new Vector3(.03f,0,high),.06f,grass,Surface.Bark);
            var head=s.Limb($"Cattail {i}",foot+new Vector3(.03f,0,high-.08f),foot+new Vector3(.03f,0,high+.34f),.17f,russet,Surface.Bark);
            var blade=s.Limb($"Blade {i}",foot,foot+new Vector3(.12f,.14f*(i%2*2-1),high*.7f),.1f,grass*.85f,Surface.Bark,kind:Shape.Cone);
            var bead=s.Ovoid($"Dew {i}",foot+new Vector3(.12f,.1f,.05f),SZ,.11f,.11f,dew,Surface.Plasma);
            foreach(var p in new[]{stalk,head,blade,bead}){
                p.StartAt=sprout;p.Sizes.AddRange([(0,.1f),(.14f,1)]);F81Until(p,bless+.45f,.08f);
            }
            blade.Lavish=i%2==1;bead.Lavish=i%2==0;
        }
        Brief(s.Floor("Sheen",new(0,0,.1f),6f,main,Surface.Wave,.7f),bless-.05f,.5f,.2f);
        Brief(s.Light("Green light",new(0,0,.9f),3.6f,grass,Surface.Corona,.6f),bless-.12f,.5f,.5f);
        s.Lasts(bless+.8f);

        var air=c.Stage(born,Vector3.Zero);
        var top=W(seat)+SZ*1.5f;
        foreach(int m in c.Marks){
            float tall=F81Tall(m);
            var feet=W(Places[m]);
            var chest=feet+SZ*(tall*.6f);
            var mote=air.Light($"Sheen mote {m}",top,1f,grass,Surface.Spark,.95f);
            Arc(mote,top,chest,1f,10);Brief(mote,bless-.24f,.24f,.6f);
            Brief(air.Floor($"Sod ring {m}",feet+SZ*.08f,2.3f,grass,Surface.Corona,.75f),bless,.6f,.5f);
            var veil=air.Add($"Dew veil {m}",Shape.Sphere,feet+SZ*(tall*.55f),tall*.9f,tall*1.1f,dew,Surface.Plasma,default,.2f);
            veil.Segments=20;Brief(veil,bless,.55f,.6f);veil.Lavish=true;
            Brief(air.Light($"Guarded {m}",chest,2f,light,Surface.Starburst,.6f),bless,.32f,.4f);
        }
        air.Lasts(bless+.7f);
        return hit-.25f;
    }

    // ── Bog Giant · Mud Fist · mud fist ──────────────────────────────────────
    // A fist of mud and reed rises from a bog pool behind the target, clenches
    // at the knuckles and hammers down as the blow lands. The target is left
    // stuck to the shins in a drying cake of mud.
    float F83MudFist(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color mud=Rgb(.62f,.45f,.2f),moss=Rgb(.3f,.5f,.2f),peat=Rgb(.3f,.2f,.28f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.62f),slam=hit-born;
        foreach(int m in c.Marks){
            float tall=F81Tall(m),size=Math.Clamp(tall/1.7f,.9f,1.35f);
            var s=c.Stage(born,Places[m],Heading(c.Line),size);
            var pool=new Vector3(1.75f,0,0);
            Ground(s,pool,2.6f,main,light,true,slam+.9f);
            var rise=K9Rise(s,"Rise",pool,3.2f,.02f,.26f,slam+.34f,.3f);
            // Forearm and fist fall as one from the wrist in the pool. A negative turn tips them onto the target.
            var wrist=On(s.Hub("Wrist",pool+SZ*.25f),rise);
            wrist.Hinge=SY;wrist.Turn.AddRange([(0,6),(slam-.2f,14),(slam,-58),(slam+.06f,-52),(slam+.3f,-56)]);
            Piece F(Piece p)=>On(p,wrist);
            var palm=pool+SZ*2.35f;
            F(s.Limb("Forearm",pool-SZ*.3f,pool+SZ*1.85f,.85f,peat,Surface.Bark)).Segments=9;
            F(s.Ovoid("Palm",palm,SZ,1.25f,1.05f,mud,Surface.Plasma));
            F(s.Ovoid("Heel moss",pool+new Vector3(.3f,0,1.5f),SZ,.7f,.4f,moss,Surface.Plasma));
            F(s.Ovoid("Thumb",palm+new Vector3(.1f,.68f,-.1f),new(-.4f,.2f,1),.4f,.7f,mud*.85f,Surface.Plasma));
            for(int i=0;i<4;i++){
                var knuckle=palm+new Vector3(-.1f,(i-1.5f)*.3f,.42f);
                var curl=F(s.Hub($"Knuckle {i}",knuckle));
                curl.Hinge=SY;curl.Turn.AddRange([(0,-8),(slam-.32f,-8),(slam-.2f,-100)]);
                On(s.Ovoid($"Knuckle bone {i}",knuckle,SZ,.34f,.34f,mud,Surface.Plasma),curl);
                On(s.Limb($"Finger {i}",knuckle,knuckle+SZ*.62f,.3f,i%2==0?mud:mud*.85f,Surface.Plasma),curl);
                var nail=On(s.Limb($"Reed nail {i}",knuckle+SZ*.6f,knuckle+SZ*.86f,.2f,peat,Surface.Bark,kind:Shape.Cone),curl);
                nail.Lavish=i%2==1;
            }
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.6f;
                var reed=F(s.Limb($"Reed {i}",pool+new Vector3(.4f*MathF.Cos(a),.4f*MathF.Sin(a),.3f),pool+new Vector3(.75f*MathF.Cos(a),.75f*MathF.Sin(a),1.5f+.2f*(i%2)),.07f,moss,Surface.Bark));
                reed.Lavish=i>1;
            }
            Brief(s.Light("Hammer",new(0,0,tall/size*.7f),3f,light,Surface.Starburst,.95f),slam-.02f,.26f,.3f);
            Brief(s.Floor("Shock",new(0,0,.12f),3.6f,main,Surface.Wave,.9f),slam,.5f,.2f);
            // The cake of mud that holds the target by the shins, cracking as it dries.
            var cake=s.Ovoid("Mud cake",new(0,0,.2f),SZ,1.5f,.5f,mud,Surface.Plasma);
            cake.StartAt=slam;cake.Sizes.AddRange([(0,.4f),(.08f,1)]);F81Until(cake,slam+.85f,.1f);
            var crust=s.Floor("Drying cracks",new(0,0,.46f),1.5f,peat,Surface.Fracture,.9f);
            crust.Blend=Blend.Alpha;crust.StartAt=slam+.2f;crust.FadeIn=.3f;F81Until(crust,slam+.85f,.1f);
            for(int i=0;i<8;i++){
                float a=i*MathF.Tau/8+.2f,girth=.18f+.06f*(i%3);
                var gob=s.Add($"Mud {i}",Shape.Sphere,default,girth,girth,i%3==0?peat:mud,Surface.Plasma);
                Arc(gob,new(0,0,.5f),new(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),.08f),.7f+.2f*(i%3),8);
                Brief(gob,slam+.01f*i,.45f);gob.Lavish=i>3;
            }
            s.Lasts(slam+.9f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.3f,0,.7f,24,true);
        Quake(c,born+.03f,.05f,.25f);
        return hit;
    }

    // ── Bog Giant · Rot Spores · cattail stand · Wind ────────────────────────
    // A stand of tall cattails shoots up from standing water among the enemy.
    // The heads burst together into jade and straw fluff that blows flat across
    // every foe, and the bare stalks bow and sink.
    float F83RotSpores(Casting c)
    {
        c.Tone=null;
        Color straw=Rgb(.85f,.78f,.45f),jade=Rgb(.3f,.75f,.5f),stem=Rgb(.3f,.62f,.2f),seed=Rgb(.55f,.42f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),land=hit-born,burst=land-.26f;
        c.Beats(formed:born+.42f,act:hit-.26f,settle:hit+.1f,end:hit+.9f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Centre,1.5f,-dir);
        const float size=1.15f;
        var s=c.Stage(born,seat,Heading(dir),size);
        Ground(s,Vector3.Zero,3f,jade*.8f,straw,true,land+.9f);
        const int reeds=7;
        var tops=new Vector3[reeds];
        for(int i=0;i<reeds;i++){
            float a=i*2.4f,far=i==0?0:.35f+.12f*(i%3),high=2.3f+.25f*(i%3);
            var foot=new Vector3(far*MathF.Cos(a),far*MathF.Sin(a),0);
            var hub=s.Hub($"Reed {i}",foot);
            hub.StartAt=.04f+.03f*i;
            float gone=burst-hub.StartAt;
            hub.Path.AddRange([foot-SZ*(high+.8f),foot,foot,foot-SZ*(high+.9f)]);
            hub.PathAt.AddRange([0,.28f,land+.45f-hub.StartAt,land+.8f-hub.StartAt]);
            // Each stalk bows downwind once its head has burst.
            hub.Hinge=SY;hub.Turn.AddRange([(0,-3+2*(i%3)),(gone,-3+2*(i%3)),(gone+.14f,26+3*(i%3)),(gone+.3f,16),(gone+.5f,30)]);
            On(s.Limb($"Stalk {i}",foot,foot+SZ*high,.09f,stem,Surface.Bark),hub);
            var blade=On(s.Limb($"Blade {i}",foot,foot+new Vector3(.3f*MathF.Cos(a+1),.3f*MathF.Sin(a+1),high*.7f),.14f,stem*.85f,Surface.Bark,kind:Shape.Cone),hub);
            blade.Lavish=i%2==1;
            tops[i]=foot+SZ*(high+.2f);
            var spike=On(s.Limb($"Head {i}",foot+SZ*(high-.1f),foot+SZ*(high+.5f),.26f,seed,Surface.Bark),hub);
            spike.Segments=10;F81Until(spike,burst,.03f);
            var pin=On(s.Limb($"Pin {i}",foot+SZ*(high+.45f),foot+SZ*(high+.75f),.06f,stem,Surface.Bark,kind:Shape.Cone),hub);
            pin.Lavish=true;
        }
        for(int i=0;i<reeds;i++){
            var puff=s.Light($"Burst {i}",tops[i],1.5f,straw,Surface.Smoke,.7f);
            Brief(puff,burst-.02f+.01f*i,.5f,.4f);puff.Travel=new(2.2f+.3f*(i%3),.5f*(i%3-1),-.9f);puff.Lavish=i>3;
            Brief(s.Light($"Pop {i}",tops[i],.9f,jade,Surface.Starburst,.8f),burst-.02f+.01f*i,.16f,.4f).Lavish=i%2==1;
        }
        for(int i=0;i<4;i++)
            Brief(s.Streak($"Wind {i}",new(-1.2f,(i-1.5f)*.9f,1.2f+.3f*(i%2)),new(3.6f,(i-1.5f)*1.4f,.8f),.7f,i%2==0?straw:jade,.5f,Surface.Slipstream),burst+.03f*i,.42f,.6f).Lavish=i>1;
        s.Lasts(land+.85f);

        var air=c.Stage(born,Vector3.Zero);
        var crown=W(seat)+SZ*(2.9f*size);
        int n=0;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            var chest=feet+SZ*(F81Tall(m)*.6f);
            var drift=chest-crown;drift.Z=0;
            drift=drift.Length()>.2f?drift.Normalized():W(dir);
            var beside=new Vector3(-drift.Y,drift.X,0);
            for(int i=0;i<4;i++){
                bool fluff=i%2==0;
                var tuft=air.Light($"Fluff {m}/{i}",crown,fluff?.9f:.5f,fluff?straw:jade,fluff?Surface.Smoke:Surface.Spark,fluff?.6f:.95f);
                var lane=beside*(.35f*(i-1.5f));
                tuft.Path.AddRange([crown+lane*.3f,chest+lane+SZ*.3f,chest+lane+drift*1.3f-SZ*.3f]);
                tuft.PathAt.AddRange([0,land-burst-.04f*(i%2),land-burst+.34f]);
                tuft.StartAt=burst+.02f*i;tuft.Duration=land-burst+.34f;tuft.EndAtDuration=true;tuft.FadeOut=.2f;
                tuft.Lavish=i>1;
            }
            var cloud=air.Light($"Spore cloud {m}",chest,2.3f,jade,Surface.Smoke,.5f);
            Brief(cloud,land,.75f,.5f);cloud.Travel=drift*.5f+SZ*.3f;
            Brief(air.Floor($"Seed ring {m}",feet+SZ*.08f,2.8f,jade,Surface.Wave,.8f),land,.45f,.2f);
            Brief(air.Light($"Choke {m}",chest,1.8f,straw,Surface.Starburst,.7f),land-.02f,.22f,.3f).Lavish=n>1;
            n++;
        }
        air.Lasts(land+.85f);
        Quake(c,born+.04f,.04f,.25f);
        return hit-.3f;
    }

    // ── Bog Giant · Peat Tomb · bog-log crib ─────────────────────────────────
    // Around each foe four black logs rise from the mire and lock crosswise
    // like the corner of a cabin, lashed with reed. A fifth log drops across
    // the top and the crib sinks a hand's width into the bog.
    float F83PeatTomb(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color wood=Rgb(.17f,.13f,.1f),reed=Rgb(.36f,.56f,.2f),lash=Rgb(.82f,.42f,.13f),cut=Rgb(.4f,.26f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),shut=hit-born;
        c.Beats(formed:born+.78f,act:hit-.3f,settle:hit+.2f,end:hit+1.2f);
        int n=0;
        foreach(int m in c.Marks){
            float size=Math.Clamp(F81Tall(m)/1.7f,.95f,1.45f);
            var s=c.Stage(born,Places[m],Heading(c.Line)+.3f,size);
            var mire=s.Floor("Mire",new(0,0,.05f),3.6f,Rgb(.02f,.04f,.05f),Surface.Veil,.8f);
            mire.Blend=Blend.Alpha;mire.FadeIn=.15f;
            var sheen=s.Floor("Bog water",new(0,0,.07f),3.4f,main*.5f,Surface.Accretion,.55f);
            sheen.FadeIn=.2f;sheen.SpinDegreesPerSecond=-50;sheen.GrowFrom=.3f;sheen.Duration=.35f;
            Brief(s.Floor("Ripple",new(0,0,.09f),4f,light,Surface.Wave,.6f),.06f,.6f,.25f).Lavish=n>1;
            // The whole crib rides one carrier so that it settles into the bog as one, then goes under.
            var crib=s.Hub("Crib",Vector3.Zero);
            crib.Path.AddRange([Vector3.Zero,Vector3.Zero,-SZ*.16f,-SZ*.16f,-SZ*2.2f]);
            crib.PathAt.AddRange([0,shut+.04f,shut+.2f,shut+.85f,shut+1.15f]);
            const float half=.82f,span=2.3f;
            for(int i=0;i<4;i++){
                bool lengthwise=i<2;
                float off=(i%2==0?-1:1)*half,high=lengthwise?.3f:.68f;
                var a=lengthwise?new Vector3(-span*.5f,off,high):new Vector3(off,-span*.5f,high);
                var b=lengthwise?new Vector3(span*.5f,off,high):new Vector3(off,span*.5f,high);
                var centre=(a+b)*.5f;
                var hub=On(s.Hub($"Log {i}",centre),crib);
                hub.StartAt=.08f+.11f*i+.02f*n;
                hub.Path.AddRange([centre-SZ*1.5f,centre+SZ*.1f,centre]);hub.PathAt.AddRange([0,.16f,.22f]);
                var timber=On(s.Limb($"Bog log {i}",a,b,.42f,i%2==0?wood:wood*1.2f,Surface.Bark),hub);
                timber.Segments=9;
                for(int e=0;e<2;e++){
                    var face=On(s.Ovoid($"Cut end {i}/{e}",e==0?a:b,b-a,.36f,.1f,cut,Surface.Carving),hub);
                    face.Lavish=e==1;
                }
                var tuft=On(s.Ovoid($"Moss {i}",centre+SZ*.2f+(b-a)*.18f,b-a,.2f,.5f,reed*.8f,Surface.Plasma),hub);
                tuft.Lavish=true;
            }
            // Reed lashings at the four corners where the logs cross.
            for(int k=0;k<4;k++){
                float sx=k%2==0?-1:1,sy=k<2?-1:1;
                var knot=new Vector3(sx*half,sy*half,.5f);
                var rope=On(s.Add($"Lashing {k}",Shape.Torus,knot,.62f,.62f,lash,Surface.Bark,Aim(new Vector3(sx,sy,0))),crib);
                rope.Thickness=.2f;rope.Segments=14;rope.StartAt=.56f+.04f*k;rope.Sizes.AddRange([(0,.3f),(.1f,1)]);
                var tail=On(s.Limb($"Reed {k}",knot+SZ*.25f,knot+new Vector3(sx*.15f,sy*.15f,1+.15f*(k%2)),.06f,reed,Surface.Bark),crib);
                tail.StartAt=.6f+.04f*k;tail.Sizes.AddRange([(0,.1f),(.12f,1)]);tail.Lavish=k%2==1;
            }
            // The fifth log drops across the top, a little off the middle so the foe stays in view.
            var perch=new Vector3(-.28f,.41f,1.1f);
            var across=new Vector3(1.1f,.75f,0);
            var lid=On(s.Hub("Top log",perch),crib);
            lid.StartAt=shut-.24f;
            lid.Path.AddRange([perch+SZ*4.2f,perch,perch+SZ*.06f,perch]);lid.PathAt.AddRange([0,.24f,.29f,.34f]);
            var beam=On(s.Limb("Fifth log",perch-across,perch+across,.46f,wood*1.1f,Surface.Bark),lid);
            beam.Segments=9;
            On(s.Ovoid("Fifth cut a",perch-across,across,.4f,.1f,cut,Surface.Carving),lid);
            On(s.Ovoid("Fifth cut b",perch+across,across,.4f,.1f,cut,Surface.Carving),lid).Lavish=true;
            On(s.Add("Fifth lashing",Shape.Torus,perch,.66f,.66f,lash,Surface.Bark,Aim(across)),lid).Thickness=.2f;
            Brief(s.Light("Locked",new(0,0,1.1f),3.4f,light,Surface.Starburst,.95f),shut-.02f,.28f,.3f);
            Brief(s.Floor("Slump",new(0,0,.12f),4.4f,main,Surface.Wave,.9f),shut,.5f,.2f);
            for(int i=0;i<5;i++){
                float turn=i*MathF.Tau/5+n;
                var gob=s.Add($"Mud {i}",Shape.Sphere,default,.2f,.2f,cut*.7f,Surface.Plasma);
                Arc(gob,new(MathF.Cos(turn),MathF.Sin(turn),.15f),new(2*MathF.Cos(turn),2*MathF.Sin(turn),.08f),.7f,8);
                Brief(gob,shut+.02f*i,.42f);gob.Lavish=i>1;
            }
            var gas=s.Light("Marsh gas",new(0,0,.6f),2.4f,reed,Surface.Smoke,.4f);
            Brief(gas,shut+.05f,.8f,.5f);gas.Travel=SZ*.9f;gas.Lavish=true;
            s.Lasts(shut+1.18f);
            n++;
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,30,true);
        Quake(c,born+.1f,.05f,.5f);
        return hit-.3f;
    }
}
