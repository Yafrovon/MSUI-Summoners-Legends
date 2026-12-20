using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The own moves of families 57 to 59. The Spineback fights with armour that
// grows: hide, ivory spikes, quills and riverbed clay. The Alchemist Slime is an
// experiment that got out: glass, cork, brass, rubber and jelly. The Hive Grub
// works the nursery floor: wax, wet silk, chewed leaves and rotting windfall.
public partial class Valley
{
    static Sculptor[] Moves19Table()=>[
        new("kind:57:0","thagomizer",(v,c)=>v.F57TailLash(c),.06f,CastMode.Close),
        new("kind:57:1:Dig","bone ploughshare",(v,c)=>v.F57Furrow(c),.09f),
        new("kind:57:1:Volley","quill crest",(v,c)=>v.F57SpineShot(c),.1f),
        new("kind:57:2:Meteor","red scute",(v,c)=>v.F57ShardRain(c),.24f),
        new("kind:57:2:Bastion","spiked mantlet",(v,c)=>v.F57ThornWall(c),.24f),
        new("kind:58:0","corked vial",(v,c)=>v.F58VialToss(c),.04f),
        new("kind:58:1:Blight","bulb atomizer",(v,c)=>v.F58FumePuff(c),.07f),
        new("shelf:kind:58:1:Strip","porcelain bath",(v,c)=>v.F58Dissolve(c),.1f),
        new("shelf:kind:58:1:Drain","glass siphon coil",(v,c)=>v.F58OozeTap(c),.06f),
        new("kind:58:2:DrainLife","jelly mould",(v,c)=>v.F58Assimilate(c),.16f),
        new("shelf:kind:59:0","wax pellet",(v,c)=>v.F59WaxSpit(c),.04f),
        new("kind:59:1:Blight","wormy windfall",(v,c)=>v.F59RotFruit(c),.08f),
        new("kind:59:1:Drain","bitten leaf",(v,c)=>v.F59Feed(c),.06f),
        new("kind:59:2:Snare","silk maypole",(v,c)=>v.F59StickySilk(c),.14f),
        new("kind:59:2:Prison","hanging chrysalis",(v,c)=>v.F59Chrysalis(c),.16f)];

    // A world point in the axes of a stage placed at origin and turned by yaw.
    static Vector3 F57Local(Vector3 origin,float yaw,Vector3 world)
    {
        var d=world-origin;
        float cos=MathF.Cos(yaw),sin=MathF.Sin(yaw);
        return new(d.X*cos-d.Z*sin,-(d.X*sin+d.Z*cos),d.Y);
    }

    // ── Tail Lash · thagomizer ───────────────────────────────────────────────
    // The plated tail swings in from the spineback's side and its four ivory
    // spikes sweep through the target, knocking a guard plate away.
    float F57TailLash(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color hide=Rgb(.48f,.2f,.14f),dark=Rgb(.3f,.12f,.1f),ivory=Rgb(.6f,.57f,.45f),clay=Rgb(.34f,.42f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.4f),lash=hit-born;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2.4f,Rgb(.03f,.02f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            // The tail turns about a root on the caster's side of the target.
            var root=new Vector3(-1.45f,0,.85f);
            var tail=s.Hub("Tail",root);
            tail.Hinge=SZ;tail.Turn.AddRange([(0,62),(lash-.12f,70),(lash+.05f,-58),(lash+.3f,-72)]);
            tail.GrowFrom=.3f;tail.Duration=.14f;
            Piece T(Piece p)=>On(p,tail);
            T(s.Limb("Tail base",root,root+SX*.75f,.4f,hide,Surface.Plasma));
            T(s.Limb("Tail tip",root+SX*.7f,root+SX*1.5f,.32f,dark,Surface.Plasma,kind:Shape.Cone));
            for(int j=0;j<3;j++){
                var band=T(s.Add($"Plate {j}",Shape.Torus,root+SX*(.2f+.25f*j),.46f-.05f*j,.46f-.05f*j,clay,Surface.Runestone,Aim(SX)));
                band.Thickness=.3f;band.Segments=10;
            }
            for(int i=0;i<4;i++){
                int side=i%2*2-1;
                var foot=root+SX*(1.05f+.22f*(i/2));
                var point=foot+new Vector3(.22f,side*.62f,.2f+.12f*(i/2));
                var spike=T(s.Limb($"Spike {i}",foot,point,.2f,ivory,Surface.Ivory,kind:Shape.Cone));
                spike.Segments=8;spike.StartAt=.02f*i;
                T(s.Light($"Glint {i}",point,.4f,light,Surface.Spark,.8f)).Lavish=i>1;
            }
            var guard=s.Add("Guard",Shape.BevelBlock,default,.5f,.34f,clay,Surface.Runestone,new(20,10,70));
            Arc(guard,new(-.25f,.1f,1),new(.5f,-1.5f,.12f),.8f,8);
            Brief(guard,lash,.42f);guard.SwingDegrees=300;guard.FadeOut=.08f;
            Brief(s.Streak("Sweep",new(-.2f,1,.95f),new(-.1f,-1,.95f),.8f,light,.85f),lash-.07f,.26f,.5f);
            Brief(s.Light("Blow",new(0,0,1),2.2f,light,Surface.Starburst,.95f),lash-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.1f),2.8f,main,Surface.Wave,.8f),lash,.4f,.2f);
            for(int i=0;i<3;i++){
                float a=-.6f-.5f*i;
                var chip=s.Add($"Chip {i}",Shape.BevelBlock,default,.18f,.14f,i==1?hide:clay,Surface.Runestone,new(i*40,25,i*70));
                Arc(chip,new(0,-.1f,.9f),new(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.1f),.6f+.2f*i,8);
                Brief(chip,lash+.01f*i,.4f);chip.SwingDegrees=260;chip.FadeOut=.06f;chip.Lavish=i>0;
            }
            var dust=s.Light("Dust",new(.2f,-.4f,.4f),1.7f,Rgb(.5f,.45f,.42f),Surface.Smoke,.45f);
            Brief(dust,lash+.02f,.5f,.5f);dust.Travel=SZ*.5f;
            s.Lasts(lash+.5f);
        }
        return hit;
    }

    // ── Furrow · bone ploughshare ────────────────────────────────────────────
    // A curved bone ploughshare drops in front of the spineback and drives a
    // furrow to the enemy line, heaping clay on both sides. The ridges slump
    // under the foes' feet.
    float F57Furrow(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ivory=Rgb(.6f,.57f,.45f),clay=Rgb(.55f,.27f,.2f),teal=Rgb(.08f,.3f,.32f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),land=.2f,push=hit-.38f-born,reach=hit-born;
        c.Beats(formed:born+.32f,act:born+push,settle:hit+.1f,end:hit+.9f);
        var dir=K9Dir(c);
        float far=Math.Max(2.4f,c.Line.Length());
        var s=c.Stage(born,c.Source,Heading(dir));
        var rest=new Vector3(1.3f,0,.42f);
        var plough=s.Hub("Plough",rest);
        plough.Path.AddRange([rest+SZ*3.4f,rest,rest,new(far-.4f,0,.42f),new(far+.5f,0,-1.2f)]);
        plough.PathAt.AddRange([0,land,push,reach,reach+.3f]);
        Piece P(Piece p)=>On(p,plough);
        P(s.Add("Share",Shape.FacetedBlade,rest+new Vector3(.25f,0,-.05f),1,1.5f,ivory,Surface.Ivory,Aim(new(1,0,-.55f))));
        for(int side=-1;side<=1;side+=2)
            P(s.Ovoid($"Mouldboard {side}",rest+new Vector3(-.15f,side*.34f,.12f),new(.8f,side*.5f,.3f),.5f,1.2f,ivory,Surface.Ivory));
        P(s.Limb("Beam",rest+new Vector3(-.1f,0,.3f),rest+new Vector3(-1.2f,0,1.05f),.2f,clay,Surface.Bark));
        P(s.Ovoid("Knuckle",rest+new Vector3(-1.2f,0,1.05f),SZ,.34f,.34f,ivory,Surface.Ivory));
        var lashing=P(s.Add("Lashing",Shape.Torus,rest+new Vector3(-.3f,0,.44f),.42f,.42f,clay,Surface.Runestone,Aim(new(-1,0,.7f))));
        lashing.Thickness=.3f;lashing.Segments=10;
        P(s.Streak("Wake",rest+new Vector3(-1.6f,0,-.25f),rest+new Vector3(.4f,0,-.25f),.7f,main,.7f)).StartAt=push;
        s.Floor("Stain",new(1.3f,0,.05f),2.2f,Rgb(.03f,.02f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
        Brief(s.Floor("Thump",new(1.3f,0,.1f),2.6f,main,Surface.Wave,.8f),land,.4f,.2f);
        Brief(s.Light("Drop dust",new(1.3f,0,.4f),1.8f,Rgb(.5f,.42f,.38f),Surface.Smoke,.45f),land,.5f,.5f).Travel=SZ*.5f;
        // The furrow opens cut by cut behind the share, with a ridge thrown up on each side.
        const int cuts=8;
        for(int k=0;k<cuts;k++){
            float x0=1.5f+(far-1.9f)*k/cuts,x1=1.5f+(far-1.9f)*(k+1)/cuts,at=push+(reach-push)*(k+.6f)/cuts;
            var cut=s.Streak($"Furrow {k}",new(x0-.1f,0,.07f),new(x1+.1f,0,.07f),.55f,teal,.85f);
            cut.Blend=Blend.Alpha;cut.StartAt=at;cut.FadeIn=.05f;
            Late(s.Streak($"Furrow light {k}",new(x0,0,.09f),new(x1,0,.09f),.2f,main,.5f),at).Lavish=k%2==1;
            for(int side=-1;side<=1;side+=2){
                var ridge=s.Ovoid($"Ridge {k}/{side}",new((x0+x1)*.5f,side*.42f,.08f),SX,.5f,x1-x0+.25f,clay,Surface.Runestone);
                ridge.StartAt=at;ridge.GrowFrom=.25f;ridge.Duration=.14f;ridge.Lavish=k%2==1&&side>0;
            }
        }
        foreach(int m in c.Marks){
            var heap=c.Stage(hit,Places[m],Heading(dir));
            Brief(heap.Floor("Crack",new(0,0,.09f),2.6f,light,Surface.Fracture,.9f),0,.6f);
            Brief(heap.Floor("Ring",new(0,0,.12f),3,main,Surface.Wave,.8f),0,.4f,.2f).Lavish=true;
            for(int side=-1;side<=1;side+=2){
                var mound=heap.Ovoid($"Slump {side}",new(-.1f,side*.55f,.1f),SX,.7f,1.5f,clay,Surface.Runestone);
                mound.Sizes.AddRange([(0,.3f),(.08f,1.25f),(.55f,.45f)]);
                mound.Duration=.65f;mound.EndAtDuration=true;mound.FadeOut=.1f;
            }
            Brief(heap.Light("Jolt",new(0,0,.8f),2,light,Surface.Starburst,.85f),0,.24f,.3f);
            var dust=heap.Light("Dust",new(0,0,.4f),1.9f,Rgb(.5f,.42f,.38f),Surface.Smoke,.45f);
            Brief(dust,.03f,.6f,.5f);dust.Travel=SZ*.6f;dust.Lavish=true;
            heap.Lasts(.7f);
        }
        Quake(c,born+land,.05f,.15f);
        s.Lasts(reach+.75f);
        return born+push;
    }

    // ── Spine Shot · quill crest ─────────────────────────────────────────────
    // A low ivory ridge heaves up beside the caster with two ranks of long black
    // quills. The front rank whips forward and flies onto the foes, then the back.
    float F57SpineShot(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color quill=Rgb(.14f,.1f,.22f),ivory=Rgb(.6f,.57f,.45f),crimson=Rgb(.75f,.1f,.14f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),loose=hit-.2f-born,second=loose+.25f;
        c.Beats(formed:born+.4f,act:born+loose-.1f,settle:hit+.3f,end:hit+1);
        var dir=K9Dir(c);
        var left=new Vector3(dir.Z,0,-dir.X);
        var seat=K9Open(c.Source+dir*1.7f,1.2f,dir);
        var s=c.Stage(born,seat,Heading(dir));
        Ground(s,Vector3.Zero,2.6f,main,light,false,second+.8f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,1.2f,.04f,.22f,second+.3f,.3f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Ovoid("Ridge",new(0,0,.12f),SY,.7f,2.9f,ivory,Surface.Ivory));
        for(int j=0;j<5;j++)R(s.Ovoid($"Knuckle {j}",new(0,-1.1f+.55f*j,.3f),SX,.4f,.5f,ivory,Surface.Ivory)).Lavish=j%2==1;
        for(int rank=0;rank<2;rank++)
        for(int i=0;i<6;i++){
            float y=-1.1f+.44f*i+.1f*rank,x=.18f-.36f*rank,go=rank==0?loose:second,start=.2f+.03f*i+.06f*rank,len=1.7f-.2f*rank;
            var foot=new Vector3(x,y,.25f);
            var hub=R(s.Hub($"Quill {rank}/{i}",foot));
            hub.StartAt=start;hub.GrowFrom=.1f;hub.Duration=.16f;
            hub.Hinge=SY;hub.Turn.AddRange([(0,-14),(go-.14f-start,-18),(go-start,52)]);
            var shaft=On(s.Limb($"Shaft {rank}/{i}",foot,foot+SZ*len,.13f,quill,Surface.Plasma,kind:Shape.Cone),hub);
            var tip=On(s.Limb($"Tip {rank}/{i}",foot+SZ*(len-.4f),foot+SZ*(len+.02f),.07f,crimson,Surface.Plasma,kind:Shape.Cone),hub);
            foreach(var part in new[]{shaft,tip}){part.EndAtDuration=true;part.Duration=go-start+.03f;part.FadeOut=.04f;}
            var socket=On(s.Add($"Socket {rank}/{i}",Shape.Torus,foot+SZ*.1f,.24f,.24f,ivory,Surface.Ivory),hub);
            socket.Thickness=.35f;socket.Segments=8;socket.Lavish=i%2==1;
        }
        // The loosed quills fly as their own pieces and stand in the target for a moment.
        var air=c.Stage(born,Vector3.Zero);
        int n=0;
        foreach(int m in c.Marks){
            var chest=Places[m]+Vector3.Up*Math.Min(1.2f,bodies.GetValueOrDefault(m,1.7f)*.6f);
            for(int rank=0;rank<2;rank++){
                float go=rank==0?loose:second,land=go+.2f;
                for(int q=0;q<2;q++){
                    var start=W(seat+dir*(.6f-.3f*rank)+left*(-.9f+.6f*((n+q*2)%4))+Vector3.Up*1.5f);
                    var end=W(chest+left*(.22f*(q*2-1))+Vector3.Up*(.15f*rank));
                    var body=(end-start).Normalized()*1.3f;
                    var dart=air.Limb($"Flight {m}/{rank}/{q}",start,start+body,.12f,quill,Surface.Plasma,kind:Shape.Cone);
                    dart.Path.AddRange([start,end-body*.85f]);dart.PathAt.AddRange([0,.2f]);
                    dart.StartAt=go;dart.Duration=.5f;dart.EndAtDuration=true;dart.FadeOut=.08f;dart.Lavish=q==1;
                    var fletch=air.Limb($"Barb {m}/{rank}/{q}",start,start+body*.3f,.09f,crimson,Surface.Plasma);
                    fletch.Path.AddRange([start,end-body*.85f]);fletch.PathAt.AddRange([0,.2f]);
                    fletch.StartAt=go;fletch.Duration=.5f;fletch.EndAtDuration=true;fletch.FadeOut=.08f;fletch.Lavish=true;
                    var trail=air.Streak($"Trail {m}/{rank}/{q}",start,end,.3f,q==0?light:main,.8f);
                    Brief(trail,go,.24f);trail.Lavish=q==1;
                }
                Brief(air.Light($"Strike {m}/{rank}",W(chest),rank==0?2.2f:1.8f,light,Surface.Starburst,.9f),land-.02f,.22f,.3f);
                Brief(air.Floor($"Ring {m}/{rank}",W(Places[m])+SZ*.1f,2.6f+.4f*rank,main,Surface.Wave,.8f),land,.4f,.2f).Lavish=rank==1;
            }
            n++;
        }
        air.Lasts(second+.75f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.6f,0,.7f,20);
        Quake(c,hit+.25f,.05f,.15f);
        s.Lasts(second+.8f);
        return born+loose-.08f;
    }

    // ── Shard Rain · red scute ───────────────────────────────────────────────
    // One great red back plate lifts beside the caster and is flung spinning high
    // over the enemy. At the top it breaks into a dozen shards that rain
    // point-down inside a warning ring and stand in the floor.
    float F57ShardRain(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color plate=Rgb(.72f,.1f,.12f),deep=Rgb(.42f,.06f,.1f),ivory=Rgb(.6f,.57f,.45f),teal=Rgb(.3f,.6f,.6f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),fling=.34f,burst=hit-.42f-born,land=hit-born;
        c.Beats(formed:born+fling,act:born+burst,settle:hit+.15f,end:hit+1.1f);
        var dir=K9Dir(c);
        var s=c.Stage(born,Vector3.Zero);
        var hand=W(K9Open(c.Source+dir*1.5f,1,dir)+Vector3.Up*1.3f);
        var apex=W(c.Centre+new Vector3(-.5f,c.Who.Enemy?4.2f:5,-1.4f));
        var scute=s.Hub("Scute",hand);
        scute.Path.AddRange([hand-SZ*1.2f,hand,hand,hand.Lerp(apex,.55f)+SZ*.9f,apex]);
        scute.PathAt.AddRange([0,.2f,fling,(fling+burst)*.5f,burst]);
        scute.Sizes.AddRange([(0,.2f),(.2f,1)]);
        scute.Duration=burst+.02f;scute.EndAtDuration=true;
        scute.Animate=(p,t)=>{if(t>fling)p.Node.Basis=new Basis(SZ,(t-fling)*15f)*new Basis(SX,.5f)*p.Node.Basis;};
        Piece S(Piece p)=>On(p,scute);
        S(s.Ovoid("Plate",hand,SZ,2,.5f,plate,Surface.Runestone));
        S(s.Ovoid("Core",hand-SZ*.12f,SZ,1.4f,.4f,ivory,Surface.Ivory));
        S(s.Add("Keel",Shape.BevelBlock,hand+SZ*.2f,1.5f,.26f,deep,Surface.Runestone));
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            var edge=hand+new Vector3(.86f*MathF.Cos(a),.86f*MathF.Sin(a),.02f);
            S(s.Limb($"Rim spike {i}",edge,edge+new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.1f),.24f,ivory,Surface.Ivory,kind:Shape.Cone)).Lavish=i%2==1;
        }
        S(s.Light("Heat",hand,2.6f,main,Surface.Corona,.5f));
        s.Floor("Lift stain",hand with{Z=.05f},2.2f,Rgb(.03f,.02f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
        // The ring warns where the shards will land.
        var ring=c.Stage(born+.15f,c.Centre,Heading(dir),c.Spread/3);
        var warn=ring.Floor("Warning",new(0,0,.08f),6.2f,light,Surface.Sundial,.8f);
        Brief(warn,0,land-.1f);warn.Sizes.AddRange([(0,.4f),(.25f,1)]);warn.FadeIn=.2f;warn.FadeOut=.12f;warn.SpinDegreesPerSecond=50;
        var shade=ring.Floor("Shade",new(0,0,.05f),6,Rgb(.03f,.01f,.02f),Surface.Veil,.55f);
        shade.Blend=Blend.Alpha;Brief(shade,0,land+.75f);shade.FadeOut=.3f;
        ring.Lasts(land+.75f);
        Brief(s.Light("Break",apex,5,light,Surface.Starburst,1),burst-.02f,.3f,.3f);
        Brief(s.Light("Break dust",apex,3.4f,teal,Surface.Smoke,.5f),burst,.6f,.5f);
        float reach=c.Spread*.7f;
        for(int i=0;i<12;i++){
            Vector3 spot;
            if(i<c.Marks.Length){
                float a=i*2.4f+.6f;
                spot=Places[c.Marks[i]]+new Vector3(.55f*MathF.Cos(a),0,.55f*MathF.Sin(a));
            }else{
                float a=i*2.399963f,r=reach*(.35f+.65f*(i*7%5)/4f);
                spot=K9Open(c.Centre+new Vector3(r*MathF.Cos(a),0,r*MathF.Sin(a)),.6f,Vector3.Zero);
            }
            float tall=1.2f+.25f*(i%3),drop=land+.03f*(i%4);
            var stand=W(spot)+SZ*(tall*.5f-.28f);
            var high=apex+new Vector3(.5f*MathF.Cos(i*1.3f),.5f*MathF.Sin(i*1.3f),.2f*(i%3));
            var shard=s.Add($"Shard {i}",Shape.FacetedBlade,stand,.46f+.06f*(i%2),tall,i%3==0?deep:plate,Surface.Runestone,new(180+8*(i%3-1),6*(i%2*2-1),i*47));
            shard.Path.AddRange([high,stand]);shard.PathAt.AddRange([0,drop-burst]);
            shard.StartAt=burst;shard.Lavish=i>=c.Marks.Length&&i%2==1;
            Brief(s.Streak($"Fall {i}",high,stand,.4f,i%2==0?light:main,.75f),burst+.04f,drop-burst,.6f).Lavish=i%2==1;
            Brief(s.Floor($"Stab {i}",W(spot)+SZ*.09f,1.6f,light,Surface.Fracture,.9f),drop,.6f).Lavish=i>=c.Marks.Length;
            if(i%2==0){
                var puff=s.Light($"Dust {i}",W(spot)+SZ*.4f,1.5f,teal,Surface.Smoke,.45f);
                Brief(puff,drop,.6f,.5f);puff.Travel=SZ*.6f;puff.Lavish=i%4==2;
            }
        }
        foreach(int m in c.Marks)
            Brief(s.Light($"Hit {m}",W(Places[m])+SZ,2.4f,light,Surface.Starburst,.95f),land-.02f,.26f,.3f);
        var crater=c.Stage(hit,c.Centre,Heading(dir),c.Spread/3.2f);
        Fissures(crater,main,light);
        crater.Lasts(1.1f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,40,true);
        Quake(c,hit+.1f,.08f,.25f);
        s.Lasts(land+1.05f);
        return born+fling;
    }

    // ── Thorn Wall · spiked mantlet ──────────────────────────────────────────
    // Drawn for Dark. An obsidian palisade studded with wine-dark spikes rises
    // between the lines, tips forward flat onto the enemy like a drawbridge,
    // lifts, and comes back to stand guard before the party with fel green in
    // its seams.
    float F57ThornWall(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color obsidian=Rgb(.1f,.09f,.14f),sheen=Rgb(.17f,.15f,.25f),wine=Rgb(.42f,.06f,.16f),fel=Rgb(.45f,1,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),slam=hit-born;
        c.Beats(formed:born+.5f,act:hit-.2f,settle:hit+.12f,end:hit+1.3f);
        var dir=K9Dir(c);
        float gap=c.Line.Length(),tall=Math.Min(3,Math.Max(2.2f,gap*.5f)),lead=Math.Min(tall*.62f,gap*.55f);
        float back=Math.Max(0,gap-lead-1.7f),wide=Math.Clamp(c.Spread*1.3f,3.3f,5.5f);
        var s=c.Stage(born,c.Centre-dir*lead,Heading(dir));
        Ground(s,Vector3.Zero,wide*.8f,main,light,false,slam+.6f);
        // One leaf on a hinge along its foot: it rises before the caster, where it hides no enemy, marches up
        // to the enemy line as it winds back, falls forward, lifts and walks back.
        var leaf=s.Hub("Leaf",default);
        leaf.Hinge=SY;
        float march=Math.Max(.44f,slam-.44f),there=Math.Max(march+.1f,slam-.1f);
        // Upright at the enemy line it hid the nearest enemy from the camera. It now tips forward as it marches
        // up, so it is never upright there, and comes back upright only as it reaches its guard spot.
        leaf.Turn.AddRange([(0,0),(march,0),(there,40),(Math.Max(there+.01f,slam),88),(slam+.2f,88),(slam+.45f,64),(slam+.7f,0)]);
        leaf.Path.AddRange([new(-back,0,-tall-.4f),new(-back,0,0),new(-back,0,0),Vector3.Zero,Vector3.Zero,new(-back,0,0),new(-back,0,0),new(-back,0,-tall-.5f)]);
        leaf.PathAt.AddRange([.05f,.42f,march,there,Math.Max(there+.02f,slam+.45f),slam+.7f,slam+.98f,slam+1.25f]);
        Piece L(Piece p)=>On(p,leaf);
        int planks=Math.Max(6,(int)MathF.Round(wide/.56f));
        float step=wide/planks;
        for(int i=0;i<planks;i++){
            float y=(i-(planks-1)*.5f)*step,top=tall-.18f*(i%2)-.1f*Math.Abs(i-(planks-1)*.5f)/planks;
            var beam=L(s.Add($"Plank {i}",Shape.BevelBlock,new(0,y,top*.5f),top,step*.96f,i%2==0?obsidian:sheen,Surface.Runestone,new(0,-90,0)));
            beam.StartAt=.02f*i;
            var crown=L(s.Limb($"Crown {i}",new(0,y,top-.05f),new(0,y,top+.55f),step*.7f,wine,Surface.Plasma,kind:Shape.Cone));
            crown.Segments=6;crown.StartAt=.02f*i;
            if(i%2==0)for(int row=0;row<2;row++){
                float z=tall*(.3f+.36f*row);
                var stud=L(s.Limb($"Stud {i}/{row}",new(step*.4f,y,z),new(step*.4f+.5f,y,z),.3f,wine,Surface.Plasma,kind:Shape.Cone));
                stud.Segments=6;stud.Lavish=row==1&&i%4==2;
            }
            if(i>0){
                var seam=L(s.Streak($"Seam {i}",new(step*.5f,y-step*.5f,.1f),new(step*.5f,y-step*.5f,tall-.2f),.16f,fel,.85f));
                seam.StartAt=slam+.3f;seam.FadeIn=.2f;
                var ember=L(s.Streak($"Seam ember {i}",new(step*.5f,y-step*.5f,.1f),new(step*.5f,y-step*.5f,tall-.2f),.07f,fel,.35f));
                ember.StartAt=.45f;ember.Lavish=true;
            }
        }
        Brief(s.Floor("Slam ring",new(tall*.5f,0,.12f),wide*1.5f,main,Surface.Wave,.9f),slam,.5f,.2f);
        Brief(s.Light("Slam",new(tall*.5f,0,.6f),wide*1.1f,light,Surface.Starburst,.95f),slam-.02f,.3f,.3f);
        for(int i=0;i<5;i++){
            var dust=s.Light($"Dust {i}",new(tall*(.15f+.2f*i),(i%2*2-1)*wide*.45f,.4f),2.2f,Rgb(.2f,.16f,.24f),Surface.Smoke,.5f);
            Brief(dust,slam+.02f*i,.7f,.5f);dust.Travel=SZ*.7f;dust.Lavish=i%2==1;
        }
        // Where it comes to stand guard, and where it goes back into the floor.
        Brief(s.Floor("Ward",new(-back,0,.1f),wide*1.2f,fel,Surface.Wave,.7f),slam+.7f,.5f,.3f);
        var planted=s.Floor("Planted stain",new(-back,0,.05f),wide*.8f,Rgb(.02f,.03f,.02f),Surface.Veil,.6f);
        planted.Blend=Blend.Alpha;planted.StartAt=slam+.6f;planted.FadeIn=.1f;
        Brief(s.Floor("Sink crack",new(-back,0,.09f),wide*.9f,fel,Surface.Fracture,.8f),slam+.95f,.4f);
        foreach(int m in c.Marks){
            var crush=c.Stage(hit,Places[m],Heading(dir));
            Brief(crush.Floor("Crack",new(0,0,.09f),2.8f,light,Surface.Fracture,.95f),0,.7f);
            Brief(crush.Floor("Ring",new(0,0,.13f),3.2f,main,Surface.Wave,.8f),0,.4f,.2f).Lavish=true;
            Brief(crush.Light("Crush",new(0,0,.9f),2.4f,fel,Surface.Starburst,.9f),0,.26f,.3f);
            for(int i=0;i<2;i++){
                float a=i*2.6f+m;
                var thorn=crush.Limb($"Thorn {i}",new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),-.1f),new(.6f*MathF.Cos(a),.6f*MathF.Sin(a),.55f),.24f,wine,Surface.Plasma,kind:Shape.Cone);
                thorn.Segments=6;Brief(thorn,.03f*i,.6f,.3f);thorn.FadeOut=.1f;thorn.Lavish=i==1;
            }
            crush.Lasts(.75f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.2f,0,.9f,40,true);
        Quake(c,born+.06f,.06f,.35f);
        s.Lasts(slam+1.3f);
        return hit-.2f;
    }

    // ── Vial Toss · corked vial ──────────────────────────────────────────────
    // A corked vial spins end over end to the target and breaks. A small glob
    // crawls up the target's near side, swells and pops.
    float F58VialToss(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ooze=Rgb(.35f,.8f,.2f),cork=Rgb(.6f,.45f,.28f),label=Rgb(.8f,.15f,.5f),glass=Rgb(.5f,.6f,.62f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.45f),flight=hit-born;
        c.Beats(formed:born+.08f,act:born+.1f,settle:hit+.1f,end:hit+.75f);
        var dir=K9Dir(c);
        var air=c.Stage(born,Vector3.Zero);
        var hand=W(c.Source+dir*.5f+Vector3.Up*1.2f);
        foreach(int m in c.Marks){
            float body=Math.Min(1.3f,bodies.GetValueOrDefault(m,1.7f)*.6f);
            var mark=W(Places[m]-dir*.3f+Vector3.Up*body);
            var vial=air.Hub($"Vial {m}",hand);
            Arc(vial,hand,mark,1.1f,10);
            vial.Duration=flight;vial.EndAtDuration=true;vial.SwingDegrees=-760;
            Piece V(Piece p){On(p,vial);p.EndAtDuration=true;p.Duration=flight;p.FadeOut=0;return p;}
            V(air.Ovoid($"Flask {m}",hand,SZ,.36f,.5f,ooze,Surface.Plasma));
            V(air.Limb($"Neck {m}",hand+SZ*.2f,hand+SZ*.42f,.15f,glass,Surface.Ivory));
            V(air.Limb($"Cork {m}",hand+SZ*.4f,hand+SZ*.54f,.19f,cork,Surface.Bark));
            var band=V(air.Add($"Label {m}",Shape.Torus,hand,.38f,.38f,label,Surface.Runestone));
            band.Thickness=.22f;band.Segments=12;
            var shine=air.Light($"Vial light {m}",hand,.9f,main,Surface.Spark,.8f);
            shine.Path.AddRange(vial.Path);shine.Duration=flight;shine.EndAtDuration=true;shine.FadeOut=0;

            var s=c.Stage(hit,Places[m],Heading(dir));
            s.Floor("Stain",new(0,0,.05f),2,Rgb(.02f,.04f,.02f),Surface.Veil,.55f).Blend=Blend.Alpha;
            Brief(s.Light("Smash",new(-.3f,0,body),1.9f,light,Surface.Starburst,.95f),-.02f,.2f,.3f);
            Brief(s.Floor("Ring",new(0,0,.1f),2.4f,main,Surface.Wave,.8f),0,.36f,.2f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var shard=s.Add($"Glass {i}",Shape.FacetedBlade,default,.14f,.3f,glass,Surface.Ivory,new(i*50,30,i*80));
                Arc(shard,new(-.3f,0,body),new(-.3f+.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.6f,8);
                Brief(shard,.01f*i,.4f);shard.SwingDegrees=300;shard.FadeOut=.06f;shard.Lavish=i>1;
            }
            var crumb=s.Limb("Fallen cork",new(-.5f,.3f,.06f),new(-.62f,.38f,.1f),.19f,cork,Surface.Bark);
            crumb.StartAt=.06f;crumb.Lavish=true;
            // The glob crawls up the near side, swells and pops.
            var low=new Vector3(-.34f,0,body*.45f);
            var glob=s.Ovoid("Glob",low,SZ,.42f,.5f,ooze,Surface.Plasma);
            glob.Path.AddRange([low,new(-.36f,.06f,body*.8f),new(-.34f,-.04f,body*1.15f)]);
            glob.Sizes.AddRange([(0,.5f),(.3f,1),(.44f,1.9f)]);
            glob.StartAt=.02f;glob.Duration=.44f;glob.EndAtDuration=true;glob.FadeOut=.03f;
            var sheen=s.Light("Glob light",low,.9f,ooze,Surface.Corona,.7f);
            sheen.Path.AddRange(glob.Path);sheen.StartAt=.02f;sheen.Duration=.44f;sheen.EndAtDuration=true;sheen.FadeOut=.03f;
            var burst=new Vector3(-.34f,-.04f,body*1.15f);
            Brief(s.Light("Pop",burst,1.8f,ooze,Surface.Starburst,.9f),.44f,.2f,.3f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5;
                var drop=s.Ovoid($"Drop {i}",default,SZ,.14f,.14f,i%2==0?ooze:label,Surface.Plasma);
                Arc(drop,burst,new(-.34f+.7f*MathF.Cos(a),.7f*MathF.Sin(a),.1f),.5f,6);
                Brief(drop,.45f,.32f);drop.FadeOut=.05f;drop.Lavish=i>2;
            }
            s.Lasts(.8f);
        }
        air.Lasts(flight+.05f);
        return born+.04f;
    }

    // ── Fume Puff · bulb atomizer ────────────────────────────────────────────
    // A cut-glass bottle on a brass stand rises among the enemy with a rubber
    // bulb on a hose. The bulb is squeezed twice and each squeeze sprays a fume
    // over the foes around it.
    float F58FumePuff(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color fume=Rgb(.55f,.25f,.75f),brass=Rgb(.7f,.52f,.2f),bulb=Rgb(.75f,.12f,.1f),glass=Rgb(.45f,.5f,.6f),hose=Rgb(.35f,.08f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),second=hit-born,first=second-.3f;
        c.Beats(formed:born+.42f,act:born+first-.06f,settle:hit+.12f,end:hit+.95f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Centre,1.6f,-dir);
        const float size=1.25f;
        var s=c.Stage(born,seat,Heading(dir),size);
        Ground(s,Vector3.Zero,2,main,light,false,second+.9f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.5f,.04f,.3f,second+.5f,.3f);
        Piece R(Piece p)=>On(p,rise);
        var plinth=R(s.Add("Base",Shape.Cylinder,new(0,0,.08f),.95f,.12f,brass,Surface.Bronze));
        plinth.Segments=20;
        R(s.Limb("Stem",new(0,0,.1f),new(0,0,.8f),.14f,brass,Surface.Bronze));
        R(s.Ovoid("Knop",new(0,0,.45f),SZ,.3f,.22f,brass,Surface.Bronze));
        var cradle=R(s.Add("Cradle",Shape.Torus,new(0,0,.84f),.6f,.6f,brass,Surface.Bronze));
        cradle.Thickness=.14f;cradle.Segments=20;
        R(s.Ovoid("Bottle",new(0,0,1.25f),SZ,.86f,.9f,fume,Surface.Plasma)).UvScroll=new(.06f,.1f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            var facet=R(s.Add($"Facet {i}",Shape.FacetedBlade,new(.4f*MathF.Cos(a),.4f*MathF.Sin(a),1.22f),.3f,.6f,glass,Surface.Ivory,new(0,0,Mathf.RadToDeg(a)+90)));
            facet.StartAt=.3f+.03f*i;facet.Lavish=i%2==1;
        }
        R(s.Limb("Collar",new(0,0,1.62f),new(0,0,1.9f),.24f,brass,Surface.Bronze));
        R(s.Limb("Nozzle",new(0,0,1.86f),new(.42f,0,1.98f),.16f,brass,Surface.Bronze,kind:Shape.Cone));
        Vector3[] run=[new(-.1f,0,1.82f),new(-.5f,0,1.7f),new(-.78f,0,1.4f),new(-.9f,0,1.12f)];
        for(int j=1;j<run.Length;j++)R(s.Limb($"Hose {j}",run[j-1],run[j],.1f,hose,Surface.Plasma));
        var squeeze=R(s.Ovoid("Bulb",new(-.95f,0,.92f),SZ,.5f,.62f,bulb,Surface.Plasma));
        squeeze.Sizes.AddRange([(0,1),(first-.07f,1.06f),(first,.58f),(first+.14f,1),(second-.07f,1.06f),(second,.58f),(second+.14f,1)]);
        R(s.Light("Fume glow",new(0,0,1.25f),1.8f,fume,Surface.Corona,.55f)).StartAt=.3f;
        float reach=Math.Max(2,c.Spread)/size;
        for(int n=0;n<2;n++){
            float at=n==0?first:second;
            Brief(s.Floor($"Fume ring {n}",new(0,0,.14f),reach*2.2f,fume,Surface.Wave,.8f),at,.55f,.15f);
            Brief(s.Light($"Hiss {n}",new(.4f,0,2),1.6f,light,Surface.Starburst,.8f),at-.02f,.2f,.3f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.5f*n;
                var puff=s.Light($"Puff {n}/{i}",new(.3f*MathF.Cos(a),.3f*MathF.Sin(a),1.9f),1.5f+.3f*n,fume,Surface.Smoke,.55f);
                Brief(puff,at+.01f*i,.6f,.4f);puff.Travel=new Vector3(reach*.8f*MathF.Cos(a),reach*.8f*MathF.Sin(a),-1.1f);puff.Lavish=i%2==1;
            }
        }
        foreach(int m in c.Marks){
            var haze=c.Stage(hit,Places[m]);
            haze.Floor("Stain",new(0,0,.05f),2.2f,Rgb(.04f,.01f,.05f),Surface.Veil,.55f).Blend=Blend.Alpha;
            for(int i=0;i<2;i++){
                var cloud=haze.Light($"Cloud {i}",new(.25f*(i*2-1),.2f*(1-i*2),.9f+.4f*i),2,fume,Surface.Smoke,.5f);
                Brief(cloud,.04f*i,.8f,.5f);cloud.Travel=SZ*.5f;cloud.Lavish=i==1;
            }
            Brief(haze.Floor("Settle",new(0,0,.1f),2.6f,main,Surface.Wave,.7f),0,.45f,.3f).Lavish=true;
            haze.Lasts(.9f);
        }
        s.Lasts(second+.9f);
        return born+first-.04f;
    }

    // ── Dissolve · porcelain bath ────────────────────────────────────────────
    // A porcelain tub rises under the target and acid wells up to its knees.
    // The target's plates and wards slough off as soft shapes and sink, and the
    // tub drains and drops away.
    float F58Dissolve(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color china=Rgb(.6f,.6f,.57f),acid=Rgb(.5f,.9f,.15f),copper=Rgb(.72f,.4f,.22f),steel=Rgb(.42f,.45f,.52f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),strip=hit-born;
        c.Beats(formed:born+.55f,act:hit-.12f,settle:hit+.3f,end:hit+1.05f);
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)/1.7f,1,1.5f);
            const float chest=1.15f;
            var s=c.Stage(born,Places[m],Heading(dir),girth);
            Ground(s,Vector3.Zero,2.6f,main,light,false,strip+1);
            var rise=K9Rise(s,"Rise",Vector3.Zero,1.3f,.04f,.28f,strip+.62f,.3f);
            Piece R(Piece p)=>On(p,rise);
            var tub=R(s.Add("Tub",Shape.Cylinder,new(0,0,.42f),2.1f,.66f,china,Surface.Ivory));
            tub.Segments=24;
            var lip=R(s.Add("Rim",Shape.Torus,new(0,0,.76f),2.1f,2.1f,china,Surface.Ivory));
            lip.Thickness=.09f;lip.Segments=28;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+MathF.PI/4;
                R(s.Ovoid($"Claw foot {i}",new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),SZ,.3f,.24f,copper,Surface.Bronze)).Lavish=i%2==1;
            }
            R(s.Limb("Drain pipe",new(-1,0,.2f),new(-1.5f,0,.2f),.16f,copper,Surface.Bronze));
            R(s.Limb("Drain elbow",new(-1.5f,0,.24f),new(-1.5f,0,-.2f),.16f,copper,Surface.Bronze));
            R(s.Limb("Tap riser",new(0,1.1f,.5f),new(0,1.1f,1.2f),.12f,copper,Surface.Bronze));
            R(s.Limb("Tap spout",new(0,1.1f,1.2f),new(0,.7f,1.12f),.12f,copper,Surface.Bronze));
            // The acid wells up, holds, and drains before the tub sinks.
            var well=R(s.Add("Acid",Shape.Disc,new(0,0,.78f),1.95f,1.95f,acid,Surface.Stud,new(90,0,0),.9f));
            well.StartAt=.3f;well.Sizes.AddRange([(0,.1f),(.26f,1),(strip+.06f,1),(strip+.3f,.1f)]);
            well.Duration=strip+.32f;well.EndAtDuration=true;well.FadeOut=.05f;
            var gleam=R(s.Light("Acid glow",new(0,0,.9f),2.2f,acid,Surface.Corona,.5f));
            gleam.StartAt=.4f;gleam.Duration=strip+.2f;gleam.EndAtDuration=true;gleam.FadeOut=.2f;
            for(int i=0;i<5;i++){
                float a=i*2.4f;
                var bubble=s.Light($"Bubble {i}",new(.6f*MathF.Cos(a),.6f*MathF.Sin(a),.8f),.34f,acid,Surface.Spark,.9f);
                bubble.StartAt=.45f+.07f*i;bubble.Duration=strip+.3f-bubble.StartAt;bubble.EndAtDuration=true;
                bubble.FlashEvery=.3f;bubble.FlashOn=.2f;bubble.Travel=SZ*.5f;bubble.Lavish=i>2;
            }
            Brief(s.Light("Hiss",new(0,0,chest),2.4f,light,Surface.Starburst,.9f),strip-.02f,.26f,.3f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.4f;
                var worn=new Vector3(.42f*MathF.Cos(a),.42f*MathF.Sin(a),chest+.2f*(i%2));
                var sunk=new Vector3(.6f*MathF.Cos(a),.6f*MathF.Sin(a),.7f);
                var outward=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var plate=i%2==0?s.Ovoid($"Plate {i}",worn,outward,.6f,.2f,steel,Surface.Ivory)
                    :s.Ovoid($"Ward {i}",worn,outward,.7f,.24f,light,Surface.Plasma,.6f);
                plate.Path.AddRange([worn,worn+outward*.1f-SZ*.1f,sunk]);
                plate.PathAt.AddRange([0,.14f,.5f]);
                plate.Sizes.AddRange([(0,1),(.2f,1.1f),(.5f,.5f)]);
                plate.StartAt=strip+.05f*i;plate.Duration=.52f;plate.EndAtDuration=true;plate.FadeOut=.08f;
            }
            Brief(s.Floor("Splash ring",new(0,0,.14f),3.2f,main,Surface.Wave,.8f),strip,.45f,.3f);
            for(int i=0;i<3;i++){
                var steam=s.Light($"Steam {i}",new(.4f*(i-1),.2f*(i%2),1),1.6f,acid.Lerp(Colors.White,.4f),Surface.Smoke,.4f);
                Brief(steam,strip+.06f*i,.7f,.5f);steam.Travel=SZ*.9f;steam.Lavish=i==1;
            }
            s.Lasts(strip+.95f);
        }
        return hit-.14f;
    }

    // ── Ooze Tap · glass siphon coil ─────────────────────────────────────────
    // Drawn for Light. A coil of clear glass tubing on a marble stand reaches
    // one end to the target. A pale-sky bead is drawn out of it and runs back
    // through every loop into a gold funnel beside the caster.
    float F58OozeTap(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color marble=Rgb(.6f,.59f,.55f),gold=Rgb(.85f,.65f,.2f),sky=Rgb(.6f,.85f,1),glass=Rgb(.8f,.92f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),draw=hit-born,reach=draw-.3f;
        c.Beats(formed:born+.42f,act:born+reach,settle:hit+.6f,end:hit+1);
        var dir=K9Dir(c);
        var s=c.Stage(born,Vector3.Zero);
        foreach(int m in c.Marks){
            var target=Places[m];
            var flat=new Vector3(target.X-c.Source.X,0,target.Z-c.Source.Z);
            var along=flat.Length()>.3f?flat.Normalized():dir;
            var seat=K9Open(c.Source+flat*.45f,1,-along);
            Vector3 a=W(along),foot=W(seat),coil=foot+SZ*1.5f,across=a.Cross(SZ).Normalized();
            var chest=W(target+Vector3.Up*Math.Min(1.2f,bodies.GetValueOrDefault(m,1.7f)*.6f));
            var post=W(c.Source+along*.75f);
            var funnel=post+SZ*1.35f;
            Ground(s,foot,1.7f,main,light,false,draw+.9f);
            var rise=K9Rise(s,$"Rise {m}",foot,2.4f,.04f,.3f,draw+.72f,.28f);
            Piece R(Piece p)=>On(p,rise);
            var plinth=R(s.Add($"Plinth {m}",Shape.Cylinder,foot+SZ*.08f,.9f,.14f,marble,Surface.Masonry));
            plinth.Segments=16;
            R(s.Limb($"Column {m}",foot+SZ*.1f,foot+SZ,.3f,marble,Surface.Masonry));
            var cap=R(s.Add($"Cap {m}",Shape.Cylinder,foot+SZ*1.04f,.6f,.1f,marble,Surface.Masonry));
            cap.Segments=16;
            R(s.Limb($"Cradle {m}",foot+SZ*1.05f,foot+SZ*1.2f,.12f,gold,Surface.Bronze));
            const int loops=5;
            for(int k=0;k<loops;k++){
                var ring=R(s.Add($"Loop {m}/{k}",Shape.Torus,coil+a*((k-2)*.2f),.7f,.7f,glass,Surface.Plain,Aim(a),.5f));
                ring.Thickness=.1f;ring.Segments=20;ring.StartAt=.3f+.04f*k;
                var edge=R(s.Add($"Loop rim {m}/{k}",Shape.Torus,coil+a*((k-2)*.2f),.7f,.7f,marble,Surface.Ivory,Aim(a)));
                edge.Thickness=.05f;edge.Segments=20;edge.StartAt=.3f+.04f*k;edge.Lavish=k%2==1;
            }
            // One end reaches out to the target. The other already runs to the funnel.
            Vector3 mouth=coil+a*.5f+SZ*.35f,tail=coil-a*.5f+SZ*.35f;
            var lead=s.Limb($"Lead {m}",mouth,chest,.07f,glass,Surface.Plain,.6f);
            lead.StartAt=reach-.02f;lead.Sizes.AddRange([(0,.04f),(.22f,1)]);
            lead.Duration=draw+.7f-lead.StartAt;lead.EndAtDuration=true;lead.FadeOut=.15f;
            R(s.Limb($"Return {m}",tail,funnel+SZ*.2f,.07f,glass,Surface.Plain,.5f)).StartAt=.34f;
            Ground(s,post,1,main,light,false,draw+.9f);
            var stand=K9Rise(s,$"Funnel rise {m}",post,2,.1f,.26f,draw+.72f,.28f);
            On(s.Limb($"Funnel post {m}",post,post+SZ*1.05f,.08f,gold,Surface.Bronze),stand);
            var cone=On(s.Add($"Funnel {m}",Shape.Cone,funnel,.62f,.5f,gold,Surface.Bronze,new(180,0,0)),stand);
            cone.Segments=16;
            On(s.Limb($"Spout {m}",funnel-SZ*.2f,funnel-SZ*.5f,.1f,gold,Surface.Bronze),stand);
            var brim=On(s.Add($"Funnel lip {m}",Shape.Torus,funnel+SZ*.25f,.62f,.62f,gold,Surface.Bronze),stand);
            brim.Thickness=.1f;brim.Segments=16;
            // The bead leaves the target at the hit and runs every loop of the coil.
            var route=new List<Vector3>{chest,mouth};
            for(int k=loops-1;k>=0;k--)
                for(int j=0;j<8;j++){
                    float turn=j*MathF.Tau/8;
                    route.Add(coil+a*((k-2)*.2f+.1f-.2f*j/8f)+(SZ*MathF.Cos(turn)+across*MathF.Sin(turn))*.35f);
                }
            route.Add(tail);route.Add(funnel+SZ*.2f);route.Add(funnel-SZ*.3f);
            var bead=s.Ovoid($"Bead {m}",chest,SZ,.2f,.2f,sky,Surface.Plasma);
            bead.Path.AddRange(route);bead.StartAt=draw;bead.Duration=.62f;bead.EndAtDuration=true;bead.FadeOut=.04f;
            var shine=s.Light($"Bead light {m}",chest,1.1f,sky,Surface.Spark,.95f);
            shine.Path.AddRange(route);shine.StartAt=draw;shine.Duration=.62f;shine.EndAtDuration=true;shine.FadeOut=.04f;
            Brief(s.Light($"Tap {m}",chest,2.2f,sky,Surface.Starburst,.9f),draw-.02f,.24f,.3f);
            Brief(s.Floor($"Tap ring {m}",W(target)+SZ*.1f,2.6f,main,Surface.Wave,.8f),draw,.4f,.2f);
            Brief(s.Light($"Fill {m}",funnel,1.9f,gold,Surface.Starburst,.9f),draw+.58f,.24f,.3f);
            Brief(s.Streak($"Pour {m}",funnel-SZ*.3f,W(c.Source+Vector3.Up*.9f),.3f,sky,.85f),draw+.6f,.3f,.5f);
        }
        s.Lasts(draw+1);
        return born+reach;
    }

    // ── Assimilate · jelly mould ─────────────────────────────────────────────
    // A great ridged dome of clear jelly wells up beside the caster and wobbles
    // along the enemy line, swallowing each foe to the neck and leaving it
    // behind with a red mote hanging inside. It slides home, slumps over the
    // caster and the motes sink in.
    float F58Assimilate(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color jelly=Rgb(.4f,.85f,.45f),mote=Rgb(1,.15f,.12f),violet=Rgb(.5f,.25f,.8f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),over=hit-born,leave=over-.5f;
        c.Beats(formed:born+.4f,act:born+leave,settle:hit+.25f,end:hit+1.2f);
        var dir=K9Dir(c);
        var s=c.Stage(born,Vector3.Zero);
        var home=W(K9Open(c.Source+dir*1.7f,1,dir));
        // The foes are taken in order across the line, from the caster's left.
        var order=c.Marks.OrderBy(m=>Places[m].X*dir.Z-Places[m].Z*dir.X).ToArray();
        var keys=new List<(float At,Vector3 Point)>{(0,home),(leave,home)};
        for(int k=0;k<order.Length;k++)
            keys.Add((over+(order.Length>1?(k/(order.Length-1f)-.5f)*.4f:0),W(Places[order[k]])));
        float turnBack=keys[^1].At+.08f,homeAt=turnBack+.36f;
        keys.Add((turnBack,keys[^1].Point));
        keys.Add((homeAt,W(c.Source)));
        var dome=s.Hub("Dome",home);
        foreach(var (time,point) in keys){dome.Path.Add(point);dome.PathAt.Add(time);}
        dome.Sizes.AddRange([(0,.15f),(.32f,1)]);
        dome.Animate=(p,t)=>{
            float size=p.Node.Scale.X,wobble=.06f*MathF.Sin(t*17),slump=Mathf.SmoothStep(homeAt,homeAt+.3f,t);
            p.Node.Scale=new Vector3(1+wobble+.25f*slump,1+wobble+.25f*slump,(1-1.4f*wobble)*(1-.6f*slump))*size;
        };
        Piece D(Piece p)=>On(p,dome);
        var shell=D(s.Ovoid("Jelly",home,SZ,3.2f,3,jelly,Surface.Plasma,.3f));
        shell.Segments=24;shell.UvScroll=new(.05f,.12f);
        var skirt=D(s.Add("Rim",Shape.Torus,home+SZ*.1f,3.2f,3.2f,violet,Surface.Runestone));
        skirt.Thickness=.07f;skirt.Segments=28;
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;
            var foot=home+new Vector3(1.58f*MathF.Cos(a),1.58f*MathF.Sin(a),.05f);
            var mid=home+new Vector3(1.13f*MathF.Cos(a),1.13f*MathF.Sin(a),1.06f);
            D(s.Limb($"Ridge {i}",foot,mid,.14f,i%2==0?jelly:violet,Surface.Plasma,.5f)).Lavish=i%2==1;
            D(s.Limb($"Ridge top {i}",mid,home+SZ*1.5f,.12f,i%2==0?jelly:violet,Surface.Plasma,.5f)).Lavish=i%2==1;
        }
        D(s.Ovoid("Crown",home+SZ*1.5f,SZ,.5f,.3f,jelly,Surface.Plasma));
        D(s.Light("Gleam",home+new Vector3(-.4f,.3f,1),1.4f,Colors.White,Surface.Spark,.5f));
        D(s.Light("Body glow",home+SZ*.7f,3.6f,jelly,Surface.Corona,.4f));
        D(s.Floor("Shadow",home+SZ*.04f,3.4f,Rgb(.02f,.05f,.03f),Surface.Veil,.5f)).Blend=Blend.Alpha;
        Ground(s,home,3,main,light,true,.9f);
        // Each foe gives up a mote as the dome passes. It then rides inside the dome.
        for(int k=0;k<order.Length;k++){
            int m=order[k];
            float at=keys[2+k].At;
            var chest=W(Places[m]+Vector3.Up*Math.Min(1.2f,bodies.GetValueOrDefault(m,1.7f)*.6f));
            var hang=new Vector3(.5f*MathF.Cos(k*2.1f),.5f*MathF.Sin(k*2.1f),.7f+.18f*(k%3));
            var route=new List<Vector3>{chest};
            var times=new List<float>{0};
            for(int j=3+k;j<keys.Count;j++){route.Add(keys[j].Point+hang);times.Add(keys[j].At-at);}
            route[^1]=W(c.Source+Vector3.Up);
            route.Add(W(c.Source+Vector3.Up*.8f));times.Add(homeAt+.3f-at);
            foreach(var (name,width,surface) in new[]{("Mote",.9f,Surface.Spark),("Mote flare",.5f,Surface.Starburst)}){
                var spark=s.Light($"{name} {m}",chest,width,mote,surface,.95f);
                spark.Path.AddRange(route);spark.PathAt.AddRange(times);
                spark.StartAt=at;spark.Duration=homeAt+.34f-at;spark.EndAtDuration=true;spark.FadeOut=.08f;spark.Lavish=name!="Mote";
            }
            var core=s.Ovoid($"Mote core {m}",chest,SZ,.22f,.22f,mote,Surface.Plasma);
            core.Path.AddRange(route);core.PathAt.AddRange(times);
            core.StartAt=at;core.Duration=homeAt+.34f-at;core.EndAtDuration=true;core.FadeOut=.05f;
            Brief(s.Light($"Swallow {m}",chest,2.4f,mote,Surface.Starburst,.9f),at-.02f,.24f,.3f);
            Brief(s.Floor($"Slick {m}",W(Places[m])+SZ*.09f,3,main,Surface.Wave,.8f),at,.5f,.3f).Lavish=true;
        }
        Brief(s.Light("Absorb",W(c.Source+Vector3.Up),3,mote,Surface.Starburst,.85f),homeAt+.28f,.3f,.3f);
        Brief(s.Floor("Slump ring",W(c.Source)+SZ*.1f,3.6f,jelly,Surface.Wave,.7f),homeAt+.05f,.5f,.3f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        s.Lasts(homeAt+.5f);
        return born+leave;
    }

    // ── Wax Spit · wax pellet ────────────────────────────────────────────────
    // The grub rears and spits a wax pellet. It sticks on the target and melts
    // down it in green drips.
    float F59WaxSpit(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color wax=Rgb(.6f,.56f,.4f),bile=Rgb(.55f,.8f,.15f),pink=Rgb(.8f,.5f,.55f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.32f),flight=hit-born;
        c.Beats(formed:born+.04f,act:born+.06f,settle:hit+.1f,end:hit+.8f);
        var dir=K9Dir(c);
        var air=c.Stage(born,Vector3.Zero);
        var mouth=W(c.Source+dir*.55f+Vector3.Up*Math.Min(1.3f,bodies.GetValueOrDefault(c.Who.Id,1.6f)*.7f));
        Brief(air.Light("Spit",mouth,1.2f,pink,Surface.Starburst,.85f),0,.16f,.4f);
        foreach(int m in c.Marks){
            float body=Math.Min(1.25f,bodies.GetValueOrDefault(m,1.7f)*.6f);
            var mark=W(Places[m]-dir*.32f+Vector3.Up*body);
            var pellet=air.Ovoid($"Pellet {m}",mouth,SZ,.34f,.34f,wax,Surface.Ivory);
            Arc(pellet,mouth,mark,.45f,8);
            pellet.Duration=flight;pellet.EndAtDuration=true;pellet.FadeOut=0;pellet.SwingDegrees=500;
            var band=air.Add($"Pellet band {m}",Shape.Torus,mouth,.36f,.36f,pink,Surface.Runestone);
            band.Thickness=.25f;band.Segments=10;band.Path.AddRange(pellet.Path);
            band.Duration=flight;band.EndAtDuration=true;band.FadeOut=0;band.SwingDegrees=500;
            var trail=air.Light($"Pellet light {m}",mouth,.9f,main,Surface.Spark,.8f);
            trail.Path.AddRange(pellet.Path);trail.Duration=flight;trail.EndAtDuration=true;trail.FadeOut=0;

            var s=c.Stage(hit,Places[m],Heading(dir));
            var stuck=new Vector3(-.34f,0,body);
            s.Floor("Stain",new(0,0,.05f),1.9f,Rgb(.03f,.04f,.01f),Surface.Veil,.55f).Blend=Blend.Alpha;
            Brief(s.Light("Splat",stuck,1.7f,light,Surface.Starburst,.9f),-.02f,.2f,.3f);
            // The lump sags as it melts and the drips run down to a small pool.
            var lump=s.Ovoid("Stuck wax",stuck,SX,.5f,.26f,wax,Surface.Ivory);
            lump.Sizes.AddRange([(0,1.15f),(.15f,1),(.62f,.4f)]);
            lump.Path.AddRange([stuck,stuck,stuck with{Z=body*.7f}]);lump.PathAt.AddRange([0,.15f,.62f]);
            lump.Duration=.66f;lump.EndAtDuration=true;lump.FadeOut=.06f;
            for(int i=0;i<4;i++){
                float y=.14f*(i-1.5f);
                Vector3 high=new(-.36f,y,body-.05f),low=new(-.37f,y*1.2f,.2f);
                var drip=s.Ovoid($"Drip {i}",high,SZ,.11f,.3f,bile,Surface.Plasma);
                drip.Path.AddRange([high,low]);
                drip.StartAt=.08f+.06f*i;drip.Duration=.4f+.04f*i;drip.EndAtDuration=true;drip.FadeOut=.06f;drip.Lavish=i>1;
                var run=s.Streak($"Run {i}",high,low,.14f,bile,.7f);
                Brief(run,.1f+.06f*i,.45f);run.Lavish=i>1;
            }
            var pool=s.Floor("Bile pool",new(-.3f,0,.08f),1.3f,bile,Surface.Stud,.6f);
            pool.StartAt=.35f;pool.Sizes.AddRange([(0,.3f),(.3f,1)]);pool.Duration=.4f;pool.EndAtDuration=true;pool.FadeOut=.2f;
            Brief(s.Floor("Ring",new(0,0,.1f),2.2f,main,Surface.Wave,.75f),0,.34f,.2f);
            Brief(s.Light("Grub blush",stuck,.8f,pink,Surface.Spark,.7f),.02f,.3f);
            s.Lasts(.8f);
        }
        air.Lasts(flight+.05f);
        return born;
    }

    // ── Rot Fruit · wormy windfall ───────────────────────────────────────────
    // A big rotten windfall bored full of grub holes drops beside the grub, rolls
    // in among the enemy and caves in on itself. Bile mist puffs from every hole
    // onto the foes around it.
    float F59RotFruit(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rot=Rgb(.34f,.18f,.27f),bruise=Rgb(.46f,.3f,.2f),bile=Rgb(.55f,.8f,.15f),ochre=Rgb(.65f,.5f,.2f),bore=Rgb(.07f,.04f,.07f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),cave=hit-born,roll=.3f,stop=cave-.22f;
        c.Beats(formed:born+.26f,act:born+roll,settle:hit+.15f,end:hit+.95f);
        var dir=K9Dir(c);
        const float r=.85f;
        var s=c.Stage(born,Vector3.Zero);
        var fell=W(K9Open(c.Source+dir*1.6f,1,dir))+SZ*r;
        var seat=W(K9Open(c.Centre,1.5f,-dir))+SZ*r;
        var way=seat-fell;
        var axis=way.Length()>.2f?SZ.Cross(way.Normalized()).Normalized():SY;
        var fruit=s.Hub("Fruit",fell);
        fruit.Path.AddRange([fell+SZ*4.5f,fell,fell,seat,seat]);
        fruit.PathAt.AddRange([0,.18f,roll,stop,cave+1]);
        // It rolls at the rate the ground passes under it, bounces once where it lands, then sags flat.
        fruit.Animate=(p,t)=>{
            float rolled=t<=roll?0:new Vector3(p.Node.Position.X-fell.X,p.Node.Position.Y-fell.Y,0).Length();
            float sag=Mathf.SmoothStep(cave,cave+.16f,t);
            float bounce=t<.18f?0:.12f*MathF.Exp(-(t-.18f)*14)*MathF.Abs(MathF.Sin((t-.18f)*30));
            p.Node.Basis=new Basis(new Vector3(1+.25f*sag,0,0),new Vector3(0,1+.25f*sag,0),new Vector3(0,0,1-.55f*sag))*new Basis(axis,rolled/r);
            p.Node.Position+=SZ*(bounce-.5f*r*sag);
        };
        Piece F(Piece p)=>On(p,fruit);
        F(s.Ovoid("Flesh",fell,SZ,2*r,2*r*.92f,rot,Surface.Plasma)).Segments=24;
        F(s.Ovoid("Bruise",fell+new Vector3(.3f,-.35f,.35f),new(.4f,-.5f,.5f),1.1f,.5f,bruise,Surface.Plasma));
        F(s.Limb("Stalk",fell+SZ*(r*.86f),fell+new Vector3(.12f,0,r+.38f),.12f,ochre,Surface.Bark));
        F(s.Ovoid("Stalk dimple",fell+SZ*(r*.84f),SZ,.5f,.16f,bore,Surface.Runestone));
        var vents=new List<Vector3>();
        for(int i=0;i<8;i++){
            float z=1-2*(i+.5f)/8,girdle=MathF.Sqrt(1-z*z),a=i*2.399963f;
            var n=new Vector3(girdle*MathF.Cos(a),girdle*MathF.Sin(a),z*.92f);
            vents.Add(n);
            F(s.Ovoid($"Hole {i}",fell+n*(r*.93f),n,.34f,.16f,bore,Surface.Runestone));
            var glint=F(s.Light($"Hole light {i}",fell+n*(r*.98f),.5f,bile,Surface.Spark,.7f));
            glint.StartAt=roll;glint.Lavish=i%2==1;
        }
        // The holes have turned with the roll by the time it caves in.
        var settled=new Basis(axis,way.Length()/r);
        float reach=Math.Max(2,c.Spread);
        Brief(s.Light("Collapse",seat,3.2f,light,Surface.Starburst,.9f),cave-.02f,.26f,.3f);
        Brief(s.Floor("Mist ring",seat with{Z=.12f},reach*2.2f,bile,Surface.Wave,.8f),cave,.6f,.15f);
        for(int i=0;i<8;i++){
            var n=settled*vents[i];
            var puff=s.Light($"Mist {i}",seat+n*(r*.7f)-SZ*(r*.3f),1.6f,bile,Surface.Smoke,.55f);
            Brief(puff,cave+.012f*i,.7f,.4f);puff.Travel=new Vector3(n.X,n.Y,0)*(reach*.8f)+SZ*.3f;puff.Lavish=i%2==1;
        }
        var bed=s.Floor("Rot stain",seat with{Z=.05f},2.8f,Rgb(.04f,.02f,.04f),Surface.Veil,.6f);
        bed.Blend=Blend.Alpha;bed.StartAt=stop-.1f;bed.FadeIn=.15f;
        Brief(s.Floor("Thud",fell with{Z=.1f},2.6f,main,Surface.Wave,.8f),.18f,.4f,.2f);
        var dust=s.Light("Thud dust",fell with{Z=.4f},1.9f,Rgb(.5f,.45f,.4f),Surface.Smoke,.45f);
        Brief(dust,.18f,.5f,.5f);dust.Travel=SZ*.5f;
        Brief(s.Streak("Roll track",fell with{Z=.08f},seat with{Z=.08f},.6f,main,.5f),roll+.05f,stop-roll+.2f).Lavish=true;
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            for(int i=0;i<2;i++){
                var cloud=s.Light($"Bile cloud {m}/{i}",foot+new Vector3(.25f*(i*2-1),.2f*(1-i*2),.9f+.35f*i),2,bile,Surface.Smoke,.5f);
                Brief(cloud,cave+.1f+.05f*i,.8f,.5f);cloud.Travel=SZ*.5f;cloud.Lavish=i==1;
            }
            Brief(s.Floor($"Taint {m}",foot+SZ*.09f,2.6f,main,Surface.Wave,.7f),cave+.08f,.45f,.3f).Lavish=true;
            var taint=s.Floor($"Taint stain {m}",foot+SZ*.05f,2.1f,Rgb(.03f,.05f,.01f),Surface.Veil,.5f);
            taint.Blend=Blend.Alpha;taint.StartAt=cave+.08f;taint.FadeIn=.1f;
        }
        Quake(c,born+.18f,.05f,.15f);
        s.Lasts(cave+.95f);
        return born+roll;
    }

    // ── Feed · bitten leaf ───────────────────────────────────────────────────
    // A broad leaf unrolls beneath the target. Three bites vanish from its
    // blade, and with each a mote runs back to the grub. Only the ribs are left.
    float F59Feed(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color leaf=Rgb(.25f,.55f,.18f),deep=Rgb(.14f,.38f,.12f),cream=Rgb(.6f,.57f,.42f),amber=Rgb(1,.7f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),last=hit-born;
        c.Beats(formed:born+.36f,act:hit-.34f,settle:hit+.1f,end:hit+.8f);
        var dir=K9Dir(c);
        float yaw=Heading(dir);
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],yaw);
            var grub=F57Local(Places[m],yaw,c.Source+Vector3.Up*.9f);
            s.Floor("Shade",new(0,0,.04f),3.6f,Rgb(.02f,.04f,.02f),Surface.Veil,.5f).Blend=Blend.Alpha;
            // The blade is seven lobes on a midrib. Each bite takes two or three of them.
            (float X,float Y,float Size,int Bite)[] lobes=[(-1.05f,.42f,1.1f,2),(-1.05f,-.42f,1.1f,1),(-.2f,.6f,1.4f,0),(-.2f,-.6f,1.4f,2),
                (.65f,.5f,1.25f,1),(.65f,-.5f,1.25f,0),(1.3f,0,1,2)];
            for(int i=0;i<lobes.Length;i++){
                var (x,y,size,taken)=lobes[i];
                var lobe=s.Add($"Lobe {i}",Shape.Disc,new(x,y,.07f+.004f*i),size,size,i%2==0?leaf:deep,Surface.Stud,new(90,0,0));
                lobe.StartAt=.04f+.03f*(i/2);lobe.Sizes.AddRange([(0,.1f),(.2f,1)]);
                lobe.Duration=last-.3f+.15f*taken-lobe.StartAt;lobe.EndAtDuration=true;lobe.FadeOut=.04f;
            }
            var midrib=s.Limb("Midrib",new(-1.7f,0,.09f),new(1.75f,0,.09f),.1f,cream,Surface.Ivory);
            midrib.StartAt=.04f;midrib.GrowFrom=.1f;midrib.Duration=.25f;
            for(int i=0;i<6;i++){
                int side=i%2*2-1;
                float x=-1.1f+.8f*(i/2);
                var vein=s.Limb($"Rib {i}",new(x,0,.09f),new(x+.45f,side*.85f,.09f),.06f,cream,Surface.Ivory);
                vein.StartAt=.1f+.03f*i;vein.GrowFrom=.1f;vein.Duration=.2f;vein.Lavish=i>3;
            }
            s.Limb("Stem",new(-1.7f,0,.09f),new(-2.1f,.15f,.09f),.12f,deep,Surface.Bark).StartAt=.04f;
            for(int bite=0;bite<3;bite++){
                float at=last-.3f+.15f*bite;
                var spot=bite==0?new Vector3(.2f,.75f,.3f):bite==1?new Vector3(-.2f,-.8f,.3f):new Vector3(1,.1f,.3f);
                Brief(s.Light($"Bite {bite}",spot,1.5f,light,Surface.Starburst,.85f),at-.02f,.18f,.4f);
                Brief(s.Floor($"Bite ring {bite}",spot with{Z=.1f},1.8f,main,Surface.Wave,.7f),at,.3f,.3f).Lavish=bite==1;
                foreach(var (name,width,surface) in new[]{("Morsel",.8f,Surface.Spark),("Morsel flare",.45f,Surface.Starburst)}){
                    var mote=s.Light($"{name} {bite}",spot,width,amber,surface,.95f);
                    Arc(mote,spot,grub,.9f+.2f*bite,10);
                    Brief(mote,at,.36f);mote.FadeOut=.06f;mote.Lavish=name!="Morsel";
                }
                Brief(s.Light($"Fed {bite}",grub,1.5f,amber,Surface.Starburst,.8f),at+.34f,.2f,.3f).Lavish=bite==1;
            }
            Brief(s.Light("Sapped",new(0,0,1),2.2f,light,Surface.Starburst,.9f),last-.02f,.24f,.3f);
            Brief(s.Floor("Ring",new(0,0,.1f),3,main,Surface.Wave,.8f),last,.4f,.2f);
            s.Lasts(last+.75f);
        }
        return hit-.34f;
    }

    // ── Sticky Silk · silk maypole ───────────────────────────────────────────
    // A wax-white pole crowned with a wheel of wet silk ribbons rises among the
    // enemy. A ribbon flies out and sticks to each foe, the crown turns and
    // winds them in, and the pole stops wound tight.
    float F59StickySilk(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color silk=Rgb(.6f,.56f,.42f),sheen=Rgb(1,.93f,.7f),wax=Rgb(.7f,.15f,.12f),dew=Rgb(.4f,.65f,.95f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),wind=hit-born,fling=wind-.4f;
        c.Beats(formed:born+.5f,act:born+fling,settle:hit+.35f,end:hit+1.15f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Centre,1.6f,-dir);
        var s=c.Stage(born,seat);
        float tall=c.Who.Enemy?2.9f:3.2f;
        Ground(s,Vector3.Zero,2.4f,main,light,false,wind+1.1f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,tall+1,.05f,.4f,wind+.75f,.32f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Ovoid("Wax foot",new(0,0,.12f),SZ,1,.4f,silk,Surface.Ivory));
        R(s.Limb("Pole",new(0,0,.1f),new(0,0,tall),.26f,silk,Surface.Ivory));
        for(int j=0;j<5;j++){
            var band=R(s.Add($"Wax band {j}",Shape.Torus,new(0,0,.5f+(tall-.9f)*j/4),.34f,.34f,wax,Surface.Runestone,new(12,8,0)));
            band.Thickness=.28f;band.Segments=12;band.StartAt=.3f+.03f*j;
        }
        // The crown turns slowly while it stands, then spins to wind the ribbons in.
        var top=new Vector3(0,0,tall+.08f);
        var crown=R(s.Hub("Crown",top));
        crown.Hinge=SZ;crown.Turn.AddRange([(0,0),(fling,100),(wind,150),(wind+.45f,620)]);
        Piece C(Piece p)=>On(p,crown);
        var wheel=C(s.Add("Wheel",Shape.Torus,top,1.2f,1.2f,wax,Surface.Runestone));
        wheel.Thickness=.12f;wheel.Segments=24;
        C(s.Ovoid("Finial",top+SZ*.16f,SZ,.36f,.44f,wax,Surface.Runestone));
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            var edge=top+new Vector3(.6f*MathF.Cos(a),.6f*MathF.Sin(a),0);
            C(s.Limb($"Spoke {i}",top,edge,.07f,silk,Surface.Ivory));
            var tassel=C(s.Limb($"Ribbon {i}",edge,edge-SZ*(.7f+.12f*(i%2)),.09f,sheen,Surface.Silk,.7f));
            tassel.StartAt=.42f+.03f*i;tassel.Lavish=i%2==1;
            C(s.Ovoid($"Dew {i}",edge-SZ*(.78f+.12f*(i%2)),SZ,.15f,.2f,dew,Surface.Plasma)).Lavish=i%2==1;
        }
        int n=0;
        foreach(int m in c.Marks){
            float body=Math.Min(1.25f,bodies.GetValueOrDefault(m,1.7f)*.6f),stick=fling+.14f+.03f*n;
            var foot=W(Places[m]-seat);
            var chest=foot+SZ*body;
            var line=s.Limb($"Silk {m}",top,chest,.1f,sheen,Surface.Silk,.75f);
            line.StartAt=fling+.03f*n;line.Sizes.AddRange([(0,.05f),(.14f,1)]);
            Brief(s.Streak($"Taut {m}",top,chest,.34f,light,.85f),wind-.02f,.4f);
            Brief(s.Light($"Stuck {m}",chest,1.6f,sheen,Surface.Starburst,.85f),stick-.02f,.2f,.3f);
            var cuff=s.Add($"Cuff {m}",Shape.Torus,chest-SZ*.15f,1.25f,1.25f,silk,Surface.Ivory);
            cuff.Thickness=.07f;cuff.Segments=20;cuff.StartAt=stick;
            cuff.Sizes.AddRange([(0,1.5f),(.1f,1),(wind-stick,1),(wind-stick+.1f,.82f)]);
            var wrap=s.Add($"Wrap {m}",Shape.Torus,chest+SZ*.12f,1.15f,1.15f,sheen,Surface.Silk,default,.6f);
            wrap.Thickness=.1f;wrap.Segments=20;wrap.StartAt=wind;wrap.Lavish=true;
            Brief(s.Light($"Tug {m}",chest,2.2f,light,Surface.Starburst,.9f),wind-.02f,.24f,.3f);
            Brief(s.Floor($"Ring {m}",foot+SZ*.1f,2.8f,main,Surface.Wave,.8f),wind,.42f,.2f).Lavish=true;
            for(int i=0;i<2;i++){
                var bead=s.Ovoid($"Dew drop {m}/{i}",default,SZ,.13f,.16f,dew,Surface.Plasma);
                Arc(bead,chest,foot+new Vector3(.7f*(i*2-1),.5f*(1-i*2),.08f),.7f,6);
                Brief(bead,wind+.02f*i,.36f);bead.FadeOut=.05f;bead.Lavish=i==1;
            }
            n++;
        }
        // Silk winds down the pole once the crown has turned.
        for(int j=0;j<6;j++){
            var wound=R(s.Add($"Wound {j}",Shape.Torus,new(0,0,tall-.25f-.42f*j),.4f,.4f,sheen,Surface.Silk,new(10,-8,0),.7f));
            wound.Thickness=.3f;wound.Segments=12;wound.StartAt=wind+.06f*j;wound.Lavish=j%2==1;
        }
        Brief(s.Light("Wind up",top,3.2f,light,Surface.Starburst,.9f),wind-.02f,.3f,.3f);
        Brief(s.Floor("Pull",new(0,0,.12f),Math.Max(4,c.Spread*2),main,Surface.Wave,.8f),wind,.5f).GrowTo=.3f;
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.6f,0,.7f,24);
        Quake(c,born+.08f,.05f,.3f);
        s.Lasts(wind+1.1f);
        return born+fling;
    }

    // ── Chrysalis · hanging chrysalis ────────────────────────────────────────
    // Drawn for Dark. A black thorn branch arches over the enemy and a chrysalis
    // of dark plates lowers on a thread above each foe. The two halves of each
    // shell close round the foe below, fel green shows through the seam and the
    // threads pull tight.
    float F59Chrysalis(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color shell=Rgb(.12f,.1f,.17f),plate=Rgb(.2f,.16f,.27f),bark=Rgb(.09f,.07f,.1f),wine=Rgb(.45f,.07f,.18f),fel=Rgb(.45f,1,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),shut=hit-born,lower=shut-.5f,hung=shut-.12f;
        const float hatch=.55f;
        c.Beats(formed:born+.62f,act:born+lower,settle:hit+.12f,end:hit+1.1f);
        var dir=K9Dir(c);
        var s=c.Stage(born,Vector3.Zero);
        // The branch follows the widest spread of the line.
        var span=c.Marks.SelectMany(one=>c.Marks.Select(two=>Places[two]-Places[one])).MaxBy(d=>d.LengthSquared());
        span.Y=0;
        if(span.LengthSquared()<.5f)span=new Vector3(-dir.Z,0,dir.X);
        span=span.Normalized();
        float reach=c.Spread+.2f,apex=c.Who.Enemy?3.9f:4.3f;
        Vector3 e0=c.Centre-span*reach,e1=c.Centre+span*reach,chord=e1-e0;
        Vector3 Arch(float u)=>W(e0.Lerp(e1,u))+SZ*(4*u*(1-u)*apex);
        Ground(s,W(e0),1.8f,main,light,false,shut+1);
        const int joints=9;
        for(int j=0;j<joints;j++){
            Vector3 a=j==0?Arch(0)-SZ*.4f:Arch(j/(float)joints),b=Arch((j+1)/(float)joints);
            var limb=s.Limb($"Branch {j}",a,b,.36f-.022f*j,bark,Surface.Bark);
            limb.StartAt=.05f+.05f*j;limb.GrowFrom=.15f;limb.Duration=.14f;
            s.Ovoid($"Knot {j}",b,SZ,.36f-.022f*j,.36f-.022f*j,bark,Surface.Bark).StartAt=.12f+.05f*j;
            var away=(b-W(c.Centre)-SZ).Normalized();
            var thorn=s.Limb($"Thorn {j}",b,b+away*.55f,.18f,wine,Surface.Plasma,kind:Shape.Cone);
            thorn.Segments=6;thorn.StartAt=.16f+.05f*j;thorn.Lavish=j%2==1;
        }
        Brief(s.Floor("Root crack",W(e1)+SZ*.09f,1.8f,main,Surface.Fracture,.85f),.5f,.8f);
        s.Floor("Root stain",W(e1)+SZ*.05f,1.6f,Rgb(.02f,.01f,.03f),Surface.Veil,.6f).Blend=Blend.Alpha;
        foreach(int m in c.Marks){
            float tall=Math.Clamp(bodies.GetValueOrDefault(m,1.7f),1.4f,2.1f)+.35f;
            float u=Math.Clamp((Places[m]-e0).Dot(chord)/chord.LengthSquared(),.2f,.8f);
            var hook=Arch(u)-SZ*.15f;
            var foot=W(Places[m]);
            var cap=foot+SZ*tall;
            float fall=Math.Max(.3f,hook.Z-.2f-tall);
            // The pod hangs under the branch, lowers over the foe and jerks up as the thread pulls tight.
            var pod=s.Hub($"Pod {m}",foot);
            pod.StartAt=hatch;
            pod.Path.AddRange([foot+SZ*fall,foot+SZ*fall,foot,foot,foot+SZ*.16f]);
            pod.PathAt.AddRange([0,lower-hatch,hung-hatch,shut-hatch,shut+.1f-hatch]);
            pod.Sizes.AddRange([(0,.2f),(.15f,1)]);
            var thread=s.Limb($"Thread {m}",hook,cap,.06f,wine,Surface.Plasma);
            float slack=Math.Clamp(.25f/Math.Max(.3f,(cap-hook).Length()),.05f,1);
            thread.StartAt=hatch;thread.Sizes.AddRange([(0,slack),(lower-hatch,slack),(hung-hatch,1)]);
            Brief(s.Streak($"Taut {m}",hook,cap,.3f,wine,.9f),shut-.02f,.35f);
            On(s.Ovoid($"Cremaster {m}",cap,SZ,.34f,.4f,wine,Surface.Plasma),pod);
            for(int side=-1;side<=1;side+=2){
                var valve=On(s.Hub($"Valve {m}/{side}",cap),pod);
                valve.Hinge=SY;
                valve.Turn.AddRange([(0,-side*40),(hung-hatch,-side*40),(shut-hatch,0),(shut+.05f-hatch,-side*4),(shut+.11f-hatch,0)]);
                for(int j=0;j<3;j++){
                    float z=tall*(.82f-.3f*j),girth=1.15f-.12f*Math.Abs(j-1)-.1f*j;
                    var seg=On(s.Ovoid($"Plate {m}/{side}/{j}",foot+new Vector3(side*.6f,0,z),SX,girth,.5f,j%2==0?shell:plate,Surface.Runestone),valve);
                    seg.StartAt=hatch+.03f*j;
                }
                var tip=On(s.Limb($"Tail {m}/{side}",foot+new Vector3(side*.45f,0,tall*.14f),foot+new Vector3(side*.12f,0,-.02f),.4f,shell,Surface.Runestone,kind:Shape.Cone),valve);
                tip.Segments=8;tip.Lavish=side>0;
            }
            var seam=On(s.Streak($"Seam {m}",foot+SZ*.12f,foot+SZ*(tall-.1f),.42f,fel,.9f),pod);
            seam.StartAt=shut;seam.FadeIn=.06f;
            var ember=On(s.Light($"Seam glow {m}",foot+SZ*(tall*.5f),2.2f,fel,Surface.Corona,.6f),pod);
            ember.StartAt=shut;
            Brief(s.Light($"Clasp {m}",foot+SZ*(tall*.55f),2.6f,fel,Surface.Starburst,.95f),shut-.02f,.26f,.3f);
            Brief(s.Floor($"Lock ring {m}",foot+SZ*.1f,3,main,Surface.Wave,.8f),shut,.45f,.2f).Lavish=true;
            var shade=s.Floor($"Pod shade {m}",foot+SZ*.05f,2.2f,Rgb(.02f,.01f,.03f),Surface.Veil,.6f);
            shade.Blend=Blend.Alpha;shade.StartAt=hatch;shade.FadeIn=.2f;
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.6f,0,.8f,30);
        Quake(c,born+.05f,.05f,.4f);
        s.Lasts(shut+1.05f);
        return born+lower;
    }
}
