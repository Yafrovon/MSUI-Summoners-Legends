using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The family moves of the Dune Scorpid (54), the Plains Kodo (55) and the
// Thunder Lizard (56): their own basics, second skills and alternate
// signatures. Each is written in the colours of its subject and the caster's
// element regrades them, except the moves one element owns, which are drawn
// for that element outright.
public partial class Valley
{
    static Sculptor[] Moves18Table()=>[
        new("shelf:kind:54:0","hollow molt",(v,c)=>v.F54HuskCurse(c),.04f),
        new("shelf:kind:54:1:Blight","buried jar",(v,c)=>v.F54DustShroud(c),.06f),
        new("kind:54:1:Rip","plaited straw rope",(v,c)=>v.F54PincerTwist(c),.1f,CastMode.Close),
        new("kind:54:1:Drain","winnowing basket",(v,c)=>v.F54SandSink(c),.06f),
        new("kind:54:2:Snare","trapdoor lid",(v,c)=>v.F54DuneTrap(c),.18f),
        new("kind:55:0","yoke beam",(v,c)=>v.F55YokeSwing(c),.07f,CastMode.Close),
        new("kind:55:1:Dig","pillar foot",(v,c)=>v.F55Stomp(c),.1f),
        new("shelf:kind:55:1:Roar","bullroarer",(v,c)=>v.F55HerdCall(c),0),
        new("kind:55:2:Bastion","barding rank",(v,c)=>v.F55StampedeWall(c),.22f),
        new("kind:55:2:Meteor","stone kodo head",(v,c)=>v.F55QuakeHorn(c),.27f),
        new("kind:56:0","horn spark gap",(v,c)=>v.F56StaticSnap(c),.05f),
        new("shelf:kind:56:1:Gust","ribbed frill",(v,c)=>v.F56FrillGale(c),.07f),
        new("shelf:kind:56:1:Volley","dorsal plates",(v,c)=>v.F56VoltSpines(c),.09f),
        new("kind:56:1:Bash","banded tail club",(v,c)=>v.F56ThunderTail(c),.13f,CastMode.Close),
        new("kind:56:2:Prison","storm globe",(v,c)=>v.F56StaticField(c),.16f)];

    // A world point in the axes of a stage placed at an origin with a yaw and a scale.
    static Vector3 F54Local(Vector3 origin,float yaw,Vector3 world,float scale=1)
    {
        var d=(world-origin).Rotated(Vector3.Up,-yaw)/scale;
        return new(d.X,-d.Z,d.Y);
    }
    // The feet of the caster's own side. Enemy ids are negative.
    Vector3[] F54Side(Casting c)=>Places.Where(p=>(p.Key<0)==c.Who.Enemy).Select(p=>p.Value).Take(5).ToArray();
    // Leaves at a fixed moment of its stage, whatever it rides.
    static Piece F54Until(Piece p,float end,float fade=.1f){p.EndAtDuration=true;p.Duration=end-p.StartAt;p.FadeOut=fade;return p;}

    // ── Dune Scorpid · Husk Curse · hollow molt ──────────────────────────────
    // The scorpid's own shed shell forms beside it, is flicked end over end at
    // the target, lands on it, clutches with every leg and crumbles to green dust.
    float F54HuskCurse(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color husk=Rgb(.74f,.6f,.34f),pale=Rgb(.56f,.47f,.3f),venom=Rgb(.35f,.9f,.25f),shade=Rgb(.2f,.1f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.64f),land=hit-born,toss=Math.Max(.12f,land-.3f);
        c.Beats(formed:born+.12f,act:born+toss,settle:hit+.1f,end:hit+.75f);
        float yaw=Heading(K9Dir(c));
        var s=c.Stage(born,c.Source,yaw);
        int n=0;
        foreach(int m in c.Marks){
            var rest=new Vector3(.9f,.5f-.45f*n,1.1f);
            var foot=F54Local(c.Source,yaw,Places[m]);
            var goal=foot+SZ*Math.Clamp(bodies.GetValueOrDefault(m,1.6f)*.6f,.7f,1.5f);
            var hub=s.Hub($"Husk {m}",rest);
            for(int k=0;k<=8;k++){
                float u=k/8f;
                hub.Path.Add(rest.Lerp(goal,u)+SZ*(4*u*(1-u)*1.1f));hub.PathAt.Add(toss+(land-toss)*u);
            }
            hub.GrowFrom=.2f;hub.Duration=.12f;
            // One forward tumble on the way over.
            hub.Animate=(p,t)=>{if(t>toss&&t<land)p.Node.Basis=new Basis(SY,(t-toss)/(land-toss)*MathF.Tau);};
            Piece H(Piece p){On(p,hub);return F54Until(p,land+.3f,.08f);}
            H(s.Ovoid($"Shell {m}",rest,SX,.5f,.8f,husk,Surface.Ivory));
            H(s.Ovoid($"Head {m}",rest+SX*.42f,SX,.36f,.34f,pale,Surface.Ivory));
            // The tail curls up and forward over the back.
            Vector3[] tail=[rest-SX*.36f,rest+new Vector3(-.6f,0,.22f),rest+new Vector3(-.56f,0,.52f),rest+new Vector3(-.3f,0,.66f)];
            for(int j=1;j<tail.Length;j++)H(s.Limb($"Tail {m}/{j}",tail[j-1],tail[j],.2f-.03f*j,j%2==0?husk:pale,Surface.Ivory));
            H(s.Limb($"Sting {m}",tail[^1],tail[^1]+new Vector3(.24f,0,-.1f),.12f,shade,Surface.Runestone,kind:Shape.Cone));
            for(int side=-1;side<=1;side+=2){
                H(s.Ovoid($"Claw {m}/{side}",rest+new Vector3(.62f,side*.3f,-.02f),SX,.2f,.34f,husk,Surface.Ivory));
                for(int j=0;j<3;j++){
                    var root=rest+new Vector3(.2f-.22f*j,side*.2f,-.05f);
                    var knee=On(s.Hub($"Knee {m}/{side}/{j}",root),hub);
                    // Splayed in flight, clenched under the body once it has landed.
                    knee.Hinge=SX;knee.Turn.AddRange([(0,0),(land,0),(land+.07f,-side*62),(land+.2f,-side*50)]);
                    On(F54Until(s.Limb($"Leg {m}/{side}/{j}",root,root+new Vector3(0,side*.42f,-.16f),.07f,pale,Surface.Ivory),land+.3f,.08f),knee).Lavish=j==1;
                }
            }
            Brief(s.Light($"Flick {m}",rest,1.2f,light,Surface.Spark,.7f),toss-.03f,.2f,.4f);
            Brief(s.Light($"Clutch {m}",goal,1.6f,venom,Surface.Starburst,.9f),land-.02f,.24f,.3f);
            var stain=s.Floor($"Shadow {m}",foot+SZ*.05f,1.9f,shade,Surface.Veil,.6f);
            stain.Blend=Blend.Alpha;Brief(stain,land-.05f,.7f);
            Brief(s.Floor($"Curse ring {m}",foot+SZ*.08f,2.2f,main,Surface.Wave,.8f),land,.4f,.3f);
            for(int i=0;i<3;i++){
                var dust=s.Light($"Husk dust {m}/{i}",goal+new Vector3(.2f*(i-1),.15f*(1-i),.1f*i),1.1f+.2f*i,venom,Surface.Smoke,.55f);
                Brief(dust,land+.26f+.04f*i,.5f,.5f);dust.Travel=SZ*.5f;dust.Lavish=i==2;
            }
            for(int i=0;i<4;i++){
                var crumb=s.Add($"Crumb {m}/{i}",Shape.BevelBlock,default,.14f,.1f,husk,Surface.Ivory,new(i*50,20,i*70));
                Arc(crumb,goal,new Vector3(goal.X+.5f*MathF.Cos(i*1.7f),goal.Y+.5f*MathF.Sin(i*1.7f),.08f),.3f,6);
                Brief(crumb,land+.28f,.36f);crumb.Lavish=i>1;
            }
            n++;
        }
        s.Lasts(land+.8f);
        return born+toss;
    }

    // ── Dune Scorpid · Dust Shroud · buried jar ──────────────────────────────
    // A cracked clay jar buried to its neck tilts up out of the sand among the
    // enemy. Its lid rattles off and it belches a low dark cloud onto each foe.
    float F54DustShroud(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color clay=Rgb(.62f,.26f,.16f),dark=Rgb(.38f,.15f,.11f),soot=Rgb(.2f,.12f,.3f),sand=Rgb(.72f,.56f,.26f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),land=hit-born,belch=land-.25f;
        c.Beats(formed:born+.4f,act:born+belch,settle:hit+.1f,end:hit+1);
        var dir=K9Dir(c);
        var seat=K9Open(c.Centre,1.6f,-dir);
        float yaw=Heading(dir);
        var s=c.Stage(born,seat,yaw);
        Ground(s,Vector3.Zero,2.6f,main,light,false,land+1);
        s.Floor("Spilled sand",new(0,0,.07f),2.4f,sand*.7f,Surface.Stud,.5f).FadeIn=.2f;
        var rise=K9Rise(s,"Rise",Vector3.Zero,1.7f,.04f,.3f,land+.55f,.3f);
        // The mouth leans back toward the caster's side and jerks as it belches.
        var tilt=On(s.Hub("Tilt",new(0,0,.2f)),rise);
        tilt.Hinge=SY;tilt.Turn.AddRange([(0,0),(.1f,0),(.36f,-16),(belch-.05f,-16),(belch,-25),(belch+.2f,-16)]);
        Piece J(Piece p)=>On(p,tilt);
        J(s.Ovoid("Belly",new(0,0,.55f),SZ,1.25f,1.3f,clay,Surface.Ivory));
        J(s.Limb("Neck",new(0,0,1.05f),new(0,0,1.45f),.62f,clay,Surface.Ivory));
        var lip=J(s.Add("Lip",Shape.Torus,new(0,0,1.45f),.74f,.74f,dark,Surface.Ivory));
        lip.Thickness=.22f;lip.Segments=18;
        for(int i=0;i<2;i++){
            var band=J(s.Add($"Band {i}",Shape.Torus,new(0,0,.42f+.36f*i),1.22f-.1f*i,1.22f-.1f*i,sand,Surface.Ivory));
            band.Thickness=.07f;band.Segments=20;band.StartAt=.05f*i;
        }
        for(int i=0;i<3;i++){
            float a=i*2.1f+.4f;
            var crack=J(s.Streak($"Crack {i}",new(.62f*MathF.Cos(a),.62f*MathF.Sin(a),.3f),new(.5f*MathF.Cos(a+.3f),.5f*MathF.Sin(a+.3f),1),.16f,soot,.85f));
            crack.Blend=Blend.Alpha;crack.StartAt=.3f+.05f*i;crack.Lavish=i==2;
        }
        // The lid rattles on its seat, then is blown off and lands in the sand.
        var lidAt=new Vector3(0,0,1.52f);
        var lid=On(s.Hub("Lid",lidAt),tilt);
        lid.Hinge=SY;lid.Turn.AddRange([(0,0),(.38f,0),(.44f,12),(.5f,-4),(.56f,14),(.62f,0),(belch,0),(belch+.4f,160)]);
        var thrown=lidAt+new Vector3(-1.5f,.8f,-1.3f);
        for(int k=0;k<=6;k++){
            float u=k/6f;
            lid.Path.Add(lidAt.Lerp(thrown,u)+SZ*(4*u*(1-u)*1.1f));lid.PathAt.Add(belch+.4f*u);
        }
        var cap=On(s.Add("Lid disc",Shape.Cylinder,lidAt,.8f,.12f,dark,Surface.Ivory),lid);
        cap.Segments=16;
        On(s.Ovoid("Lid knob",lidAt+SZ*.14f,SZ,.2f,.2f,sand,Surface.Ivory),lid);
        var mouth=new Vector3(-.45f,0,1.6f);
        Brief(s.Light("Belch",mouth,2.6f,soot.Lerp(main,.5f),Surface.Starburst,.8f),belch-.02f,.3f,.3f);
        for(int i=0;i<3;i++){
            var roll=s.Light($"Roll {i}",mouth,2.2f,soot,Surface.Smoke,.6f);
            roll.Blend=Blend.Alpha;Brief(roll,belch+.05f*i,.8f,.4f);
            roll.Travel=new Vector3(MathF.Cos(i*2.1f),MathF.Sin(i*2.1f),-.9f);roll.Lavish=i>0;
        }
        int n=0;
        foreach(int m in c.Marks){
            var foot=F54Local(seat,yaw,Places[m]);
            for(int i=0;i<2;i++){
                var cloud=s.Light($"Cloud {m}/{i}",mouth,1.9f+.5f*i,soot,Surface.Smoke,.75f);
                cloud.Blend=Blend.Alpha;
                var over=foot+SZ*(.55f+.3f*i);
                cloud.Path.AddRange([mouth,mouth.Lerp(over,.5f)+SZ*.5f,over,over-SZ*.25f]);
                cloud.PathAt.AddRange([0,(land-belch)*.5f,land-belch,land-belch+.6f]);
                Brief(cloud,belch+.02f*i+.01f*n,land-belch+.75f,.4f);cloud.Lavish=i==1;
            }
            var pall=s.Floor($"Pall {m}",foot+SZ*.06f,2.6f,soot,Surface.Veil,.7f);
            pall.Blend=Blend.Alpha;Brief(pall,land-.05f,.9f,.5f);
            Brief(s.Floor($"Blight ring {m}",foot+SZ*.09f,2.8f,main,Surface.Wave,.8f),land,.45f,.3f);
            Brief(s.Light($"Choke {m}",foot+SZ*1.1f,1.8f,light,Surface.Starburst,.7f),land,.26f,.3f);
            n++;
        }
        Quake(c,born+.05f,.05f,.25f);
        s.Lasts(land+1);
        return born+belch-.1f;
    }

    // ── Dune Scorpid · Pincer Twist · plaited straw rope ─────────────────────
    // A thick straw rope whips up out of the sand in two turns round the target.
    // It cinches on the blow, wrenches a quarter turn for the second hit and frays.
    float F54PincerTwist(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color straw=Rgb(.84f,.66f,.26f),plait=Rgb(.6f,.44f,.18f),chitin=Rgb(.26f,.14f,.4f),venom=Rgb(.35f,.9f,.25f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.5f),grab=hit-born;
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)/1.7f,.9f,1.5f);
            var s=c.Stage(born,Places[m],Heading(c.Line),girth);
            Ground(s,Vector3.Zero,2.2f,main,light,false,grab+1);
            var coil=s.Hub("Coil",default);
            coil.Hinge=SZ;coil.Turn.AddRange([(0,0),(grab-.06f,0),(grab,45),(grab+.14f,30),(grab+.2f,92),(grab+.4f,80)]);
            coil.Sizes.AddRange([(0,1.3f),(grab-.08f,1.3f),(grab,.9f),(grab+.13f,1),(grab+.2f,.82f),(grab+.42f,.95f)]);
            const int links=22;
            float fray=grab+.5f;
            Vector3 At(float u)=>new(.62f*MathF.Cos(u*MathF.Tau*2),.62f*MathF.Sin(u*MathF.Tau*2),.12f+1.25f*u);
            On(F54Until(s.Limb("Root",new(.62f,0,-.7f),At(0),.2f,plait,Surface.Ivory),fray),coil);
            for(int i=0;i<links;i++){
                var seg=On(s.Limb($"Plait {i}",At(i/(float)links),At((i+1.15f)/links),.2f,i%2==0?straw:plait,Surface.Ivory),coil);
                seg.StartAt=.012f*i;seg.FadeIn=.05f;
                F54Until(seg,fray+.004f*i,.06f);
            }
            On(F54Until(s.Ovoid("Root knot",At(0),SZ,.34f,.3f,chitin,Surface.Runestone),fray),coil);
            var whip=On(s.Ovoid("Whip knot",At(1),SZ,.36f,.42f,chitin,Surface.Runestone),coil);
            whip.StartAt=.012f*links;F54Until(whip,fray);
            for(int i=0;i<4;i++){
                var barb=On(s.Light($"Venom {i}",At(.15f+.22f*i)*1.08f,.5f,venom,Surface.Spark,.9f),coil);
                barb.StartAt=.1f+.06f*i;F54Until(barb,fray);barb.Lavish=i%2==1;
            }
            for(int k=0;k<2;k++){
                float at=grab-.02f+.2f*k;
                Brief(s.Light($"Cinch {k}",new(0,0,1),2.6f-.4f*k,k==0?light:venom,Surface.Starburst,.95f),at,.24f,.3f);
                Brief(s.Floor($"Wrench {k}",new(0,0,.12f),3,main,Surface.Wave,.8f),at,.4f,.3f).Lavish=k==1;
            }
            for(int i=0;i<9;i++){
                float a=i*MathF.Tau/9,z=.3f+.11f*i;
                var start=new Vector3(.6f*MathF.Cos(a),.6f*MathF.Sin(a),z);
                var strand=s.Limb($"Strand {i}",start,start+new Vector3(.4f*MathF.Cos(a),.4f*MathF.Sin(a),.2f),.07f,i%3==0?plait:straw,Surface.Ivory);
                Arc(strand,start,new Vector3(1.9f*MathF.Cos(a),1.9f*MathF.Sin(a),.06f),.5f,6);
                Brief(strand,fray,.45f);strand.SwingDegrees=200;strand.Lavish=i%2==1;
            }
            var chaff=s.Light("Chaff",new(0,0,.9f),2.4f,straw,Surface.Smoke,.4f);
            Brief(chaff,fray,.6f,.5f);chaff.Travel=SZ*.6f;
            s.Lasts(grab+1.05f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.9f,0,.35f,4);
        Quake(c,hit+.2f,.05f,.15f);
        return hit;
    }

    // ── Dune Scorpid · Sand Sink · winnowing basket ──────────────────────────
    // Wind only. A straw winnowing basket whirls in under the target and tosses
    // it once. Jade dust sifts through the weave and blows back to the scorpid.
    float F54SandSink(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color straw=Rgb(.78f,.62f,.26f),weave=Rgb(.58f,.44f,.18f),jade=Rgb(.3f,.82f,.56f),leaf=Rgb(.28f,.56f,.18f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.8f),toss=hit-born;
        c.Beats(formed:born+.3f,act:hit-.12f,settle:hit+.2f,end:hit+.95f);
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m]);
            var home=W(c.Source-Places[m])+SZ*1.1f;
            var toward=new Vector3(home.X,home.Y,0).Normalized();
            Vector3 rest=new(0,0,.16f),start=toward*2.6f+SZ*.3f;
            var shade=s.Floor("Shade",new(0,0,.05f),2.4f,Rgb(.02f,.03f,.02f),Surface.Veil,.5f);
            shade.Blend=Blend.Alpha;shade.StartAt=.2f;shade.FadeIn=.15f;
            var hub=s.Hub("Basket",rest);
            hub.Path.AddRange([start,rest,rest,rest+SZ*.85f,rest,rest]);
            hub.PathAt.AddRange([0,.3f,toss-.1f,toss+.04f,toss+.22f,toss+.6f]);
            // It spins flat as it skims in and gives a half turn more on the toss.
            hub.Animate=(p,t)=>{
                float into=Math.Clamp(t/.3f,0,1),flip=Math.Clamp((t-toss+.1f)/.4f,0,1);
                p.Node.Basis=new Basis(SZ,((1-(1-into)*(1-into))*2.2f+.5f*flip)*MathF.Tau);
            };
            Piece B(Piece p){On(p,hub);p.FadeIn=.1f;return p;}
            var tray=B(s.Add("Tray",Shape.Cylinder,rest,2,.08f,straw,Surface.Ivory));
            tray.Segments=20;
            var rim=B(s.Add("Rim",Shape.Torus,rest+SZ*.08f,2,2,leaf,Surface.Ivory));
            rim.Thickness=.09f;rim.Segments=24;
            for(int i=0;i<6;i++){
                float y=(i-2.5f)*.3f,half=MathF.Sqrt(Math.Max(.05f,.92f-y*y));
                B(s.Limb($"Weft {i}",rest+new Vector3(-half,y,.06f),rest+new Vector3(half,y,.06f),.09f,i%2==0?weave:straw,Surface.Ivory)).Lavish=i%2==1;
                if(i%2==0)B(s.Limb($"Warp {i}",rest+new Vector3(y,-half,.08f),rest+new Vector3(y,half,.08f),.09f,weave,Surface.Ivory));
            }
            for(int k=-1;k<=1;k+=2){
                var grip=B(s.Add($"Grip {k}",Shape.Torus,rest+new Vector3(k*1.02f,0,.14f),.36f,.36f,leaf,Surface.Ivory,new(90,0,0)));
                grip.Thickness=.3f;grip.Segments=10;
            }
            Brief(s.Light("Toss",rest+SZ*.9f,2.4f,light,Surface.Starburst,.9f),toss-.02f,.26f,.3f);
            Brief(s.Floor("Sift ring",new(0,0,.08f),3,main,Surface.Wave,.8f),toss,.45f,.3f);
            Brief(s.Streak("Wind",new(0,0,.6f),home,.9f,jade,.6f,Surface.Slipstream),toss+.1f,.5f,.6f);
            for(int i=0;i<10;i++){
                float a=i*2.399963f,r=.2f+.07f*(i%5);
                var begin=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),.9f);
                var low=begin with{Z=.25f};
                var grain=s.Light($"Dust {i}",begin,.42f+.06f*(i%3),jade,Surface.Spark,.95f);
                grain.Path.AddRange([begin,low,low.Lerp(home,.5f)+SZ*(.5f+.1f*(i%3)),home]);
                grain.PathAt.AddRange([0,.14f,.34f,.52f]);
                Brief(grain,toss+.02f+.02f*i,.56f);grain.Lavish=i%2==1;
            }
            Brief(s.Light("Gain",home,1.6f,light,Surface.Starburst,.8f),toss+.5f,.3f,.3f);
            s.Lasts(toss+.95f);
        }
        return hit-.25f;
    }

    // ── Dune Scorpid · Dune Trap · trapdoor lid ──────────────────────────────
    // A round lid of sand-crusted silk flips open on its hinge under the enemy
    // line. Two long forelimbs reach up, hook the line and drag it down, and the
    // lid drops shut over the hole.
    float F54DuneTrap(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color sand=Rgb(.74f,.58f,.28f),crust=Rgb(.56f,.42f,.2f),chitin=Rgb(.16f,.1f,.26f),knuckle=Rgb(.3f,.18f,.42f),silk=Rgb(.56f,.62f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),drag=hit-born;
        c.Beats(formed:born+.85f,act:hit-.15f,settle:hit+.15f,end:hit+1.2f);
        // The limbs spread along the widest run of the line.
        var along=c.Marks.SelectMany(a=>c.Marks.Select(b=>Places[b]-Places[a])).MaxBy(d=>d.LengthSquared());
        if(along.LengthSquared()<.5f)along=K9Dir(c).Cross(Vector3.Up);
        float yaw=Heading(along),size=Math.Clamp(c.Spread/3,1,1.4f);
        var s=c.Stage(born,c.Centre,yaw,size);
        Ground(s,Vector3.Zero,3.8f,main,light,false,drag+1.2f);
        var pit=s.Floor("Pit",new(0,0,.09f),3.3f,Rgb(.02f,.015f,.03f),Surface.Veil,.95f);
        pit.Blend=Blend.Alpha;pit.StartAt=.2f;pit.FadeIn=.15f;F54Until(pit,drag+.52f,.05f);
        var lining=s.Add("Silk lining",Shape.Torus,new(0,0,.06f),3.1f,3.1f,silk,Surface.Ivory);
        lining.Thickness=.07f;lining.Segments=28;lining.StartAt=.2f;F54Until(lining,drag+.52f,.05f);
        // The lid is hinged on the side away from the caster, so it opens out of the way.
        float back=F54Local(c.Centre,yaw,c.Source).Y>0?-1:1,open=-back*108;
        var lid=s.Hub("Lid",new(0,back*1.6f,.12f));
        lid.Hinge=SX;lid.Turn.AddRange([(0,0),(.16f,0),(.42f,open),(drag+.32f,open),(drag+.5f,0)]);
        var top=On(s.Add("Lid top",Shape.Cylinder,new(0,0,.14f),3.3f,.12f,sand,Surface.Ivory),lid);
        top.Segments=24;
        var under=On(s.Add("Lid silk",Shape.Cylinder,new(0,0,.06f),3.1f,.06f,silk,Surface.Ivory),lid);
        under.Segments=24;
        for(int i=0;i<5;i++){
            float a=i*1.3f+.4f;
            On(s.Ovoid($"Crust {i}",new(1.1f*MathF.Cos(a),.9f*MathF.Sin(a),.22f),SZ,.5f+.1f*(i%3),.16f,crust,Surface.Ivory),lid).Lavish=i>2;
        }
        Brief(s.Floor("Spring",new(0,0,.11f),4.6f,main,Surface.Wave,.8f),.16f,.45f,.3f);
        var reach=s.Hub("Reach",default);
        reach.Path.AddRange([-SZ*3.2f,-SZ*3.2f,Vector3.Zero,Vector3.Zero,-SZ*1.5f,-SZ*3.4f]);
        reach.PathAt.AddRange([0,.42f,.78f,drag-.04f,drag+.14f,drag+.45f]);
        for(int side=-1;side<=1;side+=2){
            Vector3 root=new(side*.5f,0,-.4f),elbow=new(side*1.25f,0,2),wrist=new(side*2.3f,0,2.7f),tip=new(side*2.75f,0,1.9f);
            // Held high and folded, then thrown out and down over the line on the hit.
            var shoulder=On(s.Hub($"Shoulder {side}",root),reach);
            shoulder.Hinge=SY;shoulder.Turn.AddRange([(0,-side*24),(drag-.15f,-side*24),(drag,side*8),(drag+.3f,side*2)]);
            On(s.Limb($"Upper {side}",root,elbow,.42f,chitin,Surface.Runestone),shoulder);
            On(s.Ovoid($"Elbow {side}",elbow,SZ,.5f,.5f,knuckle,Surface.Runestone),shoulder);
            var fore=On(s.Hub($"Fore {side}",elbow),shoulder);
            fore.Hinge=SY;fore.Turn.AddRange([(0,-side*30),(drag-.15f,-side*30),(drag,side*26),(drag+.3f,side*20)]);
            On(s.Limb($"Forearm {side}",elbow,wrist,.32f,chitin,Surface.Runestone),fore);
            On(s.Ovoid($"Wrist {side}",wrist,SZ,.38f,.38f,knuckle,Surface.Runestone),fore);
            On(s.Limb($"Hook {side}",wrist,tip,.26f,knuckle,Surface.Runestone,kind:Shape.Cone),fore);
            for(int k=0;k<3;k++){
                var at=elbow.Lerp(wrist,.25f+.25f*k);
                On(s.Limb($"Bristle {side}/{k}",at,at+new Vector3(-side*.1f,0,.34f),.08f,silk,Surface.Ivory,kind:Shape.Cone),fore).Lavish=k==1;
            }
            On(s.Light($"Eye {side}",new(side*.3f,0,.3f),.5f,light,Surface.Spark,.9f),reach).StartAt=.5f;
        }
        foreach(int m in c.Marks){
            var foot=F54Local(c.Centre,yaw,Places[m],size);
            Brief(s.Streak($"Snag {m}",foot+SZ*.9f,new(foot.X*.3f,0,.1f),.5f,silk,.8f),drag-.03f,.5f,.6f);
            Brief(s.Floor($"Sink {m}",foot+SZ*.1f,2.6f,main,Surface.Wave,.85f),drag,.5f,.3f);
            Brief(s.Floor($"Loose sand {m}",foot+SZ*.07f,2.2f,sand*.7f,Surface.Stud,.5f),drag,.9f,.4f);
            Brief(s.Light($"Jerk {m}",foot+SZ*.7f,2,light,Surface.Starburst,.85f),drag,.26f,.3f);
            for(int i=0;i<2;i++){
                var thread=s.Streak($"Thread {m}/{i}",foot+new Vector3(.2f*(i*2-1),0,.5f),foot+new Vector3(.25f*(i*2-1),.1f,.05f),.14f,silk,.9f);
                Brief(thread,drag+.05f,.7f);thread.Lavish=i==1;
            }
        }
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.4f;
            var puff=s.Light($"Shut dust {i}",new(1.7f*MathF.Cos(a),1.7f*MathF.Sin(a),.3f),2,Rgb(.6f,.5f,.36f),Surface.Smoke,.45f);
            Brief(puff,drag+.5f,.6f,.5f);puff.Travel=new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.5f);puff.Lavish=i%2==1;
        }
        Brief(s.Floor("Shut ring",new(0,0,.14f),4.4f,light,Surface.Wave,.7f),drag+.5f,.4f,.4f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.4f,5);
        Scatter(fx,c.Pal,Up*.2f,0,.8f,30,true);
        Quake(c,born+.18f,.05f,.2f);Quake(c,hit+.5f,.06f,.15f);
        s.Lasts(drag+1.2f);
        return born+.9f;
    }

    // ── Plains Kodo · Yoke Swing · yoke beam ─────────────────────────────────
    // The timber yoke swings round on its harness straps with the blow and
    // breaks across the target. The two halves drop.
    float F55YokeSwing(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color timber=Rgb(.66f,.5f,.3f),strap=Rgb(.46f,.12f,.1f),hide=Rgb(.36f,.42f,.52f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.3f),sw=hit-born;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            float high=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.62f,.8f,1.5f);
            Vector3 pivot=new(-1.1f,0,high),centre=new(-.15f,0,high);
            var swing=s.Hub("Swing",pivot);
            swing.Hinge=SZ;swing.Turn.AddRange([(0,-115),(sw,0),(sw+.3f,6)]);
            swing.GrowFrom=.3f;swing.Duration=.1f;
            for(int side=-1;side<=1;side+=2){
                // Each half falls away from the break and rolls as it drops.
                var half=On(s.Hub($"Half {side}",centre),swing);
                var fallen=new Vector3(.2f,side*.55f,.14f);
                half.Path.AddRange([centre,centre,centre.Lerp(fallen,.5f)+SZ*.2f,fallen]);half.PathAt.AddRange([0,sw,sw+.16f,sw+.34f]);
                half.Hinge=SX;half.Turn.AddRange([(0,0),(sw,0),(sw+.34f,side*80)]);
                var end=centre+SY*(side*1.25f);
                On(s.Limb($"Beam {side}",centre+SY*(side*.04f),end,.3f,timber,Surface.Bark),half);
                On(s.Ovoid($"Cap {side}",end,SY,.38f,.3f,hide,Surface.Runestone),half);
                var bow=On(s.Add($"Bow {side}",Shape.Torus,centre+new Vector3(0,side*.7f,-.3f),.62f,.62f,strap,Surface.Ivory,new(0,90,0)),half);
                bow.Thickness=.2f;bow.Segments=14;
                var rein=On(s.Limb($"Strap {side}",pivot,centre+SY*(side*.7f),.09f,strap,Surface.Ivory),swing);
                F54Until(rein,sw+.05f,.05f);rein.Lavish=side>0;
            }
            Brief(s.Light("Crack",centre,2.3f,light,Surface.Starburst,.95f),sw-.02f,.22f,.3f);
            Brief(s.Floor("Thud",new(0,0,.08f),2.6f,main,Surface.Wave,.8f),sw,.4f,.3f);
            var scuff=s.Floor("Scuff",new(0,0,.05f),2.2f,Rgb(.03f,.02f,.02f),Surface.Veil,.6f);
            scuff.Blend=Blend.Alpha;scuff.StartAt=sw;
            for(int i=0;i<5;i++){
                float a=i*1.3f;
                var chip=s.Limb($"Splinter {i}",centre,centre+new Vector3(.3f,0,.1f),.07f,timber,Surface.Bark,kind:Shape.Cone);
                Arc(chip,centre,new Vector3(centre.X+.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.6f+.15f*(i%3),6);
                Brief(chip,sw+.01f*i,.4f);chip.SwingDegrees=240;chip.Lavish=i>2;
            }
            var dust=s.Light("Dust",new(0,0,.4f),1.8f,Rgb(.5f,.45f,.4f),Surface.Smoke,.45f);
            Brief(dust,sw+.02f,.55f,.5f);dust.Travel=SZ*.5f;
            s.Lasts(sw+.75f);
        }
        return hit;
    }

    // ── Plains Kodo · Stomp · pillar foot ────────────────────────────────────
    // A grey pillar of a foot with three broad nails comes down from above in
    // front of the kodo and flattens the grass in a ring. The tremor runs out
    // under the enemy as the foot lifts.
    float F55Stomp(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color hide=Rgb(.4f,.45f,.55f),fold=Rgb(.28f,.32f,.42f),grass=Rgb(.32f,.6f,.22f),ochre=Rgb(.7f,.56f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.8f),land=hit-born,stomp=land-.3f;
        c.Beats(formed:born+.25f,act:born+stomp-.16f,settle:hit+.1f,end:hit+1);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*2.3f,1.2f,dir);
        float yaw=Heading(dir);
        const float size=1.15f;
        var s=c.Stage(born,seat,yaw,size);
        var shadow=s.Floor("Shadow",new(0,0,.05f),2.4f,Rgb(.02f,.03f,.03f),Surface.Veil,.6f);
        shadow.Blend=Blend.Alpha;shadow.FadeIn=.3f;F54Until(shadow,land+.4f,.2f);
        // It hangs overhead for a beat, drops in a sixth of a second and lifts away after the hit.
        var foot=s.Hub("Foot",default);
        foot.Path.AddRange([SZ*4.4f,SZ*4,Vector3.Zero,Vector3.Zero,SZ*5.5f]);
        foot.PathAt.AddRange([0,stomp-.16f,stomp,land+.1f,land+.5f]);
        Piece F(Piece p){On(p,foot);p.FadeIn=.15f;return p;}
        var leg=F(s.Limb("Leg",new(0,0,.5f),new(0,0,3.6f),1.35f,hide,Surface.Ivory));
        leg.Segments=18;
        F(s.Ovoid("Pad",new(0,0,.42f),SZ,1.75f,.9f,hide,Surface.Ivory));
        for(int i=0;i<3;i++){
            var ring=F(s.Add($"Fold {i}",Shape.Torus,new(0,0,1+.6f*i),1.4f,1.4f,fold,Surface.Ivory));
            ring.Thickness=.09f;ring.Segments=20;ring.Lavish=i==1;
        }
        for(int i=-1;i<=1;i++)F(s.Ovoid($"Nail {i}",new(.72f*MathF.Cos(i*.6f),.72f*MathF.Sin(i*.6f),.26f),SZ,.5f,.46f,ochre,Surface.Ivory));
        Brief(s.Light("Stomp",new(0,0,.5f),4,light,Surface.Starburst,.9f),stomp-.02f,.28f,.3f);
        var flat=s.Floor("Flattened grass",new(0,0,.07f),4.2f,grass*.7f,Surface.Stud,.5f);
        flat.StartAt=stomp;flat.FadeIn=.08f;
        Brief(s.Floor("Grass ring",new(0,0,.1f),4.6f,grass,Surface.Wave,.85f),stomp,.5f,.3f);
        for(int i=0;i<12;i++){
            float a=i*MathF.Tau/12+.2f;
            var o=new Vector3(1.25f*MathF.Cos(a),1.25f*MathF.Sin(a),.1f);
            var blade=s.Limb($"Blade {i}",o,o+new Vector3(.55f*MathF.Cos(a),.55f*MathF.Sin(a),.12f),.14f,grass,Surface.Ivory,kind:Shape.Cone);
            blade.StartAt=stomp+.01f*(i%4);blade.GrowFrom=.3f;blade.Duration=.12f;blade.Lavish=i%3==2;
        }
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.5f;
            var puff=s.Light($"Dust {i}",new(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.35f),1.9f,ochre,Surface.Smoke,.45f);
            Brief(puff,stomp+.02f*i,.8f,.5f);puff.Travel=new Vector3(.6f*MathF.Cos(a),.6f*MathF.Sin(a),.6f);puff.Lavish=i%2==1;
        }
        // One ring leaves the foot and reaches the far side of the enemy on the hit.
        float far=F54Local(seat,yaw,c.Centre,size).Length()+c.Spread*.6f/size;
        Brief(s.Floor("Tremor",new(0,0,.12f),2*far+1,main,Surface.Wave,.9f),stomp+.02f,land-stomp+.1f,.15f);
        Brief(s.Floor("Second tremor",new(0,0,.13f),2*far,light,Surface.Wave,.7f),stomp+.1f,land-stomp+.1f,.15f).Lavish=true;
        foreach(int m in c.Marks){
            var at=F54Local(seat,yaw,Places[m],size);
            Brief(s.Floor($"Shake {m}",at+SZ*.1f,2.6f,main,Surface.Fracture,.85f),land,.6f);
            Brief(s.Floor($"Ring {m}",at+SZ*.13f,3,light,Surface.Wave,.8f),land,.4f,.3f).Lavish=true;
            var kick=s.Light($"Kick {m}",at+SZ*.4f,1.7f,ochre,Surface.Smoke,.45f);
            Brief(kick,land,.6f,.5f);kick.Travel=SZ*.6f;
            Brief(s.Light($"Jolt {m}",at+SZ*.9f,1.8f,light,Surface.Starburst,.8f),land,.24f,.3f);
        }
        Quake(c,born+stomp,.12f,.3f);
        s.Lasts(land+1);
        return born+stomp-.2f;
    }

    // ── Plains Kodo · Herd Call · bullroarer ─────────────────────────────────
    // A carved slat on a long cord whirls in a wide circle above the party. It
    // makes three turns and each humming ring it throws washes down over them.
    float F55HerdCall(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color wood=Rgb(.52f,.26f,.16f),cord=Rgb(.6f,.56f,.44f),paint=Rgb(.2f,.72f,.7f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),first=.14f,turn=(hit-born-first)/3,done=first+3*turn;
        c.Beats(formed:born+.14f,act:born+first,settle:hit+.1f,end:hit+.9f);
        var s=c.Stage(born,c.Centre);
        float high=3.1f,arm=Math.Clamp(c.Spread*.55f,1.3f,2.1f);
        var hand=new Vector3(0,0,high);
        var whirl=s.Hub("Whirl",hand);
        whirl.Animate=(p,t)=>p.Node.Basis=new Basis(SZ,Math.Clamp((t-first)/(3*turn),0,1.15f)*3*MathF.Tau);
        Piece R(Piece p){On(p,whirl);p.FadeIn=.1f;return F54Until(p,done+.3f,.15f);}
        var tip=hand+new Vector3(arm,0,-.15f);
        R(s.Limb("Cord",hand,tip,.05f,cord,Surface.Ivory));
        R(s.Ovoid("Knot",hand,SZ,.16f,.16f,cord,Surface.Ivory));
        // The slat lies along its own flight.
        R(s.Add("Slat",Shape.BevelBlock,tip,1.25f,.26f,wood,Surface.Carving,new(0,0,90)));
        for(int k=-1;k<=1;k+=2)R(s.Add($"Paint {k}",Shape.BevelBlock,tip+SY*(k*.34f),.16f,.3f,paint,Surface.Ivory,new(0,0,90)));
        R(s.Ovoid("Paint eye",tip+SZ*.14f,SY,.16f,.3f,paint,Surface.Ivory));
        R(s.Streak("Hum",tip-SY*1.4f,tip,.5f,light,.6f));
        for(int k=0;k<3;k++){
            float at=first+turn*(k+1)-.2f;
            var ring=s.Add($"Hum ring {k}",Shape.Torus,hand,1.2f,1.2f,k==2?light:main,Surface.Plain,default,.55f);
            ring.Thickness=.05f;ring.Segments=28;Brief(ring,at,.5f,.5f);ring.GrowTo=2.6f+.4f*k;ring.Travel=-SZ*(high-.4f);
            Brief(s.Floor($"Wash {k}",new(0,0,.09f),2*c.Spread+2,main,Surface.Wave,.7f),at+.18f,.5f,.3f).Lavish=k==1;
            foreach(int m in c.Marks)
                Brief(s.Floor($"Beat {k}/{m}",W(Places[m]-c.Centre)+SZ*.1f,2.2f,k==2?light:main,Surface.Wave,.8f),at+.2f,.4f,.4f).Lavish=k<2;
        }
        foreach(int m in c.Marks){
            var foot=W(Places[m]-c.Centre);
            Brief(s.Light($"Roused {m}",foot+SZ*1.2f,2,light,Surface.Starburst,.75f),done,.4f,.4f);
            var lift=s.Streak($"Lift {m}",foot+SZ*.2f,foot+SZ*2.2f,.7f,main,.6f);
            Brief(lift,done+.02f,.45f,.5f);lift.Lavish=true;
        }
        s.Lasts(done+.9f);
        return born+first;
    }

    // ── Plains Kodo · Stampede Wall · barding rank ───────────────────────────
    // Four sets of plated beast armour on timber frames slide in shoulder to
    // shoulder and ram the enemy line together. The body plates unhook and one
    // flies to stand before each ally.
    float F55StampedeWall(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.36f,.42f,.54f),dark=Rgb(.24f,.28f,.38f),leather=Rgb(.46f,.12f,.1f),brass=Rgb(.86f,.64f,.22f),timber=Rgb(.5f,.38f,.24f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),ram=hit-born,go=ram-.42f;
        c.Beats(formed:born+.45f,act:born+go,settle:hit+.15f,end:hit+1.5f);
        float yaw=Heading(K9Dir(c)),run=Math.Max(2.5f,c.Line.Length()),wide=Math.Clamp(c.Spread/3,1,1.35f);
        var s=c.Stage(born,c.Centre,yaw);
        var sides=F54Side(c);
        float back=-Math.Min(run*.62f,4.2f),front=-1.15f;
        for(int i=0;i<4;i++){
            float lane=(i-1.5f)*1.2f*wide,lag=.04f*i;
            var home=new Vector3(back,lane,0);
            var hub=s.Hub($"Frame {i}",home);
            hub.Path.AddRange([home-SX*.6f,home,home,new(front,lane,0),new(front-.35f,lane,0),new(front-.35f,lane,0),new(front-.35f,lane,-2.6f)]);
            hub.PathAt.AddRange([lag,.3f+lag,go+.5f*lag,ram,ram+.12f,ram+.95f,ram+1.3f]);
            Piece A(Piece p){On(p,hub);p.StartAt=lag;p.FadeIn=.12f;return p;}
            Vector3 P(float x,float y,float z)=>home+new Vector3(x,y,z);
            for(int side=-1;side<=1;side+=2){
                A(s.Limb($"Leg {i}/{side}",P(-.5f,side*.42f,0),P(-.05f,side*.2f,1.35f),.14f,timber,Surface.Bark));
                A(s.Limb($"Fore leg {i}/{side}",P(.5f,side*.42f,0),P(.1f,side*.2f,1.35f),.14f,timber,Surface.Bark)).Lavish=side>0;
            }
            A(s.Limb($"Ridge pole {i}",P(-.55f,0,1.38f),P(.75f,0,1.5f),.16f,timber,Surface.Bark));
            var plate=A(s.Ovoid($"Body plate {i}",P(-.05f,0,1.25f),SX,1.05f,1.5f,iron,Surface.Bronze));
            A(s.Ovoid($"Croup plate {i}",P(-.6f,0,1.15f),new(1,0,.3f),.9f,.8f,dark,Surface.Bronze));
            A(s.Ovoid($"Neck plate {i}",P(.62f,0,1.42f),new(1,0,.5f),.7f,.8f,dark,Surface.Bronze));
            A(s.Limb($"Chamfron {i}",P(.85f,0,1.62f),P(1.45f,0,1.2f),.52f,iron,Surface.Bronze,kind:Shape.Cone));
            A(s.Limb($"Spike {i}",P(1.05f,0,1.62f),P(1.3f,0,2.05f),.16f,brass,Surface.Bronze,kind:Shape.Cone));
            for(int k=0;k<2;k++){
                var girth=A(s.Add($"Girth {i}/{k}",Shape.Torus,P(-.4f+.7f*k,0,1.22f),1.08f,1.08f,leather,Surface.Ivory,new(0,90,0)));
                girth.Thickness=.07f;girth.Segments=18;
            }
            for(int k=0;k<4;k++)A(s.Ovoid($"Stud {i}/{k}",P(-.35f+.3f*k,(k%2*2-1)*.5f,1.4f),SZ,.14f,.14f,brass,Surface.Bronze)).Lavish=k%2==1;
            // The plate an ally will get leaves its frame after the ram.
            if(i<sides.Length)F54Until(plate,ram+.24f+lag,.03f);
            var trail=s.Light($"Trail dust {i}",home with{Z=.4f},1.9f,Rgb(.55f,.5f,.42f),Surface.Smoke,.45f);
            trail.Path.AddRange([home with{Z=.4f},new(front-.6f,lane,.5f)]);
            Brief(trail,go,ram-go+.25f,.6f);trail.Lavish=i%2==1;
        }
        for(int j=0;j<sides.Length;j++){
            int frame=j%4;
            var start=new Vector3(front-.4f,(frame-1.5f)*1.2f*wide,1.25f);
            var ally=F54Local(c.Centre,yaw,sides[j]);
            var stand=ally+new Vector3(.75f,0,.8f);
            float leave=ram+.24f+.04f*frame+(j>3?.1f:0);
            // It tumbles once and a quarter on the way and lands standing on end.
            var ward=s.Ovoid($"Ward plate {j}",start,SX,1.05f,1.5f,iron,Surface.Bronze);
            Arc(ward,start,stand,2.2f+.2f*(j%3),12);
            for(int k=0;k<=12;k++)ward.PathAt.Add(.5f*k/12f);
            ward.StartAt=leave;F54Until(ward,ram+1.45f,.2f);
            ward.Hinge=SY;ward.Turn.AddRange([(0,0),(.5f,630)]);
            Brief(s.Light($"Ward {j}",stand,2,light,Surface.Starburst,.8f),leave+.5f,.3f,.3f);
            Brief(s.Floor($"Ward ring {j}",ally+SZ*.09f,2.4f,main,Surface.Wave,.8f),leave+.5f,.5f,.4f).Lavish=true;
            var rim=s.Light($"Ward glow {j}",stand,1.6f,main,Surface.Corona,.6f);
            rim.StartAt=leave+.52f;F54Until(rim,ram+1.45f,.2f);
        }
        Brief(s.Light("Ram",new(front+.5f,0,1.1f),5.5f,light,Surface.Starburst,1),ram-.02f,.34f,.3f);
        Brief(s.Floor("Shock",new(.2f,0,.12f),7.5f,main,Surface.Wave,.9f),ram,.6f,.15f);
        var ruts=s.Floor("Ruts",new((back+front)*.5f,0,.06f),Math.Abs(back-front)+3.4f,main*.6f,Surface.Fracture,.6f);
        Brief(ruts,go,ram-go+.9f);
        foreach(int m in c.Marks){
            var at=F54Local(c.Centre,yaw,Places[m]);
            Brief(s.Floor($"Crush {m}",at+SZ*.1f,2.8f,light,Surface.Fracture,.9f),ram,.6f);
            Brief(s.Light($"Shove {m}",at+SZ*1,2.4f,light,Surface.Starburst,.9f),ram,.26f,.3f);
            Brief(s.Streak($"Thrown {m}",at+new Vector3(-.6f,0,.9f),at+new Vector3(.9f,0,1.1f),.7f,main,.8f),ram,.3f,.5f).Lavish=true;
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,40,true);
        Quake(c,born+go,.07f,.4f);
        s.Lasts(ram+1.5f);
        return born+go-.05f;
    }

    // ── Plains Kodo · Quake Horn · stone kodo head ───────────────────────────
    // Dark only. A giant horned head of black stone falls nose-first into the
    // middle of the enemy and buries its horn to the brow. The floor buckles
    // outward in wine-red rings and fel green light stays in the cracks.
    float F55QuakeHorn(Casting c)
    {
        c.Tone=null;
        Color stone=Rgb(.1f,.09f,.13f),shard=Rgb(.17f,.15f,.22f),wine=Rgb(.6f,.07f,.18f),fel=Rgb(.45f,1,.25f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),land=hit-born,fall=land-.28f;
        c.Beats(formed:born+.5f,act:born+fall,settle:hit+.12f,end:hit+1.3f);
        float size=Math.Clamp(c.Spread/2.8f,1,1.35f);
        var s=c.Stage(born,Vector3.Zero);
        var centre=W(c.Centre);
        var high=W(c.Centre+new Vector3(-1,c.Who.Enemy?4.6f:5.6f,-2));
        var sunk=centre+SZ*1.15f*size;
        var warn=s.Floor("Warning",centre+SZ*.08f,5.2f*size,wine,Surface.Sundial,.8f);
        warn.FadeIn=.25f;warn.SpinDegreesPerSecond=50;F54Until(warn,land+.05f,.1f);
        var gloom=s.Floor("Falling shadow",centre+SZ*.05f,4.4f*size,Rgb(.02f,.01f,.03f),Surface.Veil,.7f);
        gloom.Blend=Blend.Alpha;gloom.FadeIn=.4f;
        var hub=s.Hub("Head",high);
        hub.Scale=size;
        hub.Path.AddRange([high,high,sunk,sunk,sunk-SZ*.5f]);
        hub.PathAt.AddRange([0,fall,land,land+.9f,land+1.25f]);
        hub.GrowFrom=.1f;hub.Duration=.45f;
        Piece K(Piece p)=>On(p,hub);
        Vector3 P(float x,float y,float z)=>high+new Vector3(x,y,z);
        K(s.Ovoid("Skull",P(0,0,.6f),SZ,2.3f,2.6f,stone,Surface.Runestone));
        K(s.Ovoid("Muzzle",P(0,0,-.55f),SZ,1.5f,1.7f,stone,Surface.Runestone));
        K(s.Limb("Nose horn",P(0,0,-1),P(.1f,0,-2.9f),.8f,shard,Surface.Runestone,kind:Shape.Cone));
        K(s.Ovoid("Brow",P(.55f,0,.2f),SY,.7f,2.2f,shard,Surface.Runestone));
        for(int side=-1;side<=1;side+=2){
            Vector3[] curve=[P(.1f,side*.95f,.9f),P(.3f,side*1.75f,1.2f),P(.6f,side*2.15f,.6f),P(.8f,side*2.05f,-.2f)];
            for(int j=1;j<curve.Length;j++)
                K(s.Limb($"Horn {side}/{j}",curve[j-1],curve[j],.6f-.13f*j,shard,Surface.Runestone,kind:j==curve.Length-1?Shape.Cone:Shape.Cylinder)).StartAt=.04f*j;
            K(s.Ovoid($"Horn knot {side}",curve[1],SZ,.5f,.5f,shard,Surface.Runestone)).Lavish=true;
            K(s.Ovoid($"Jowl {side}",P(-.2f,side*.75f,-.1f),SZ,.8f,1.2f,stone,Surface.Runestone)).Lavish=side>0;
            K(s.Light($"Eye {side}",P(.95f,side*.6f,.15f),.7f,fel,Surface.Spark,1));
            var crack=K(s.Streak($"Crack {side}",P(1.1f,side*.2f,1.2f),P(1.05f,side*.5f,-.9f),.3f,fel,.85f));
            crack.StartAt=land-.02f;crack.FadeIn=.1f;
        }
        var heart=K(s.Light("Fel heart",P(.6f,0,.3f),3.2f,fel,Surface.Corona,.5f));
        heart.StartAt=land;heart.FadeIn=.15f;
        var wake=K(s.Streak("Wake",high+new Vector3(.9f,-1.8f,5.4f),high+SZ*1.5f,2.2f,wine,.7f));
        wake.StartAt=fall+.03f;wake.FadeIn=.08f;F54Until(wake,land+.1f,.1f);
        s.Lasts(land+1.3f);
        var crater=c.Stage(hit,c.Centre,Heading(K9Dir(c)),c.Spread/3.2f);
        Fissures(crater,wine,fel);
        for(int k=0;k<3;k++)Brief(crater.Floor($"Buckle {k}",new(0,0,.14f+.02f*k),5+2.2f*k,wine,Surface.Wave,.9f),.08f*k,.6f,.2f).Lavish=k==1;
        var seams=crater.Floor("Fel cracks",new(0,0,.12f),6.2f,fel,Surface.Fracture,.8f);
        seams.StartAt=.1f;seams.FadeIn=.2f;
        crater.Lasts(1.3f);
        foreach(int m in c.Marks){
            var echo=c.Stage(hit+.05f,Places[m]);
            Brief(echo.Floor("Ring",new(0,0,.15f),3,wine,Surface.Wave,.85f),0,.45f,.2f);
            Brief(echo.Light("Jolt",new(0,0,1),2.4f,fel,Surface.Starburst,.9f),0,.28f,.3f);
            var slab=echo.Limb("Slab",new(.5f,.2f,-.2f),new(.8f,.3f,.9f),.5f,shard,Surface.Runestone,kind:Shape.Cone);
            slab.Segments=6;slab.Lavish=true;
            Sculpt.Arrive(slab,-SZ*1.2f,0,.1f);
            echo.Lasts(.7f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,44,true);
        Quake(c,hit+.15f,.1f,.35f);
        return born+fall;
    }

    // ── Thunder Lizard · Static Snap · horn spark gap ────────────────────────
    // Two short horns rise either side of the lizard's head and lean together.
    // An arc snaps across the gap between their tips and jumps on to the target.
    float F56StaticSnap(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color horn=Rgb(.6f,.55f,.42f),blue=Rgb(.22f,.36f,.7f),bolt=Rgb(1,.9f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.62f),snap=hit-born;
        c.Beats(formed:born+.25f,act:hit-.1f,settle:hit+.08f,end:hit+.6f);
        float yaw=Heading(K9Dir(c)),head=Math.Clamp(bodies.GetValueOrDefault(c.Who.Id,1.8f)*.95f,1.1f,2.6f);
        var s=c.Stage(born,c.Source,yaw);
        for(int side=-1;side<=1;side+=2){
            var root=new Vector3(.6f,side*.55f,head-.05f);
            // Each horn comes up splayed and tips inward until the points nearly touch.
            var lean=s.Hub($"Lean {side}",root);
            lean.Hinge=SX;lean.Turn.AddRange([(0,-side*12),(.1f,-side*12),(.26f,side*30)]);
            lean.Path.AddRange([root-SZ*.9f,root]);lean.PathAt.AddRange([0,.1f]);
            On(s.Limb($"Horn {side}",root,root+SZ*.9f,.26f,horn,Surface.Ivory,kind:Shape.Cone),lean).FadeIn=.08f;
            var collar=On(s.Add($"Collar {side}",Shape.Torus,root+SZ*.06f,.34f,.34f,blue,Surface.Ivory),lean);
            collar.Thickness=.3f;collar.Segments=12;
            On(s.Ovoid($"Boss {side}",root-SZ*.08f,SZ,.36f,.26f,blue,Surface.Runestone),lean);
            On(s.Light($"Charge {side}",root+SZ*.9f,.5f,bolt,Surface.Spark,.9f),lean).StartAt=.2f;
        }
        var gap=new Vector3(.6f,0,head+.73f);
        var cross=s.Streak("Gap arc",gap-SY*.14f,gap+SY*.14f,.3f,bolt,.95f);
        cross.StartAt=.26f;cross.FlashEvery=.07f;cross.FlashOn=.045f;cross.JitterDegrees=30;F54Until(cross,snap+.1f,.05f);
        Brief(s.Light("Gap glow",gap,1,bolt,Surface.Starburst,.8f),.26f,snap-.16f,.5f);
        foreach(int m in c.Marks){
            var goal=F54Local(c.Source,yaw,Places[m])+SZ*Math.Clamp(bodies.GetValueOrDefault(m,1.6f)*.6f,.7f,1.5f);
            var mid=gap.Lerp(goal,.5f)+new Vector3(0,.35f,.3f);
            Brief(s.Streak($"Bolt a {m}",gap,mid,.42f,bolt,.95f),snap-.05f,.16f);
            Brief(s.Streak($"Bolt b {m}",mid,goal,.42f,bolt,.95f),snap-.04f,.17f);
            var fork=s.Streak($"Fork {m}",gap,goal,.26f,Colors.White.Lerp(bolt,.4f),.9f);
            Brief(fork,snap-.03f,.14f);fork.FlashEvery=.05f;fork.FlashOn=.03f;fork.JitterDegrees=10;fork.Lavish=true;
            Brief(s.Light($"Snap {m}",goal,2,bolt,Surface.Starburst,.95f),snap-.02f,.22f,.3f);
            Brief(s.Floor($"Static ring {m}",goal with{Z=.08f},2.4f,blue.Lerp(main,.5f),Surface.Wave,.85f),snap,.4f,.3f);
            for(int i=0;i<3;i++){
                var bit=s.Light($"Spark {m}/{i}",goal,.4f,i==0?light:bolt,Surface.Spark,.95f);
                Brief(bit,snap+.02f*i,.3f);bit.Travel=new Vector3(.5f*MathF.Cos(i*2.1f),.5f*MathF.Sin(i*2.1f),.5f);bit.Lavish=i>0;
            }
        }
        s.Lasts(snap+.6f);
        return born+snap-.15f;
    }

    // ── Thunder Lizard · Frill Gale · ribbed frill ───────────────────────────
    // A ribbed frill fans open on its spines beside the caster like an umbrella
    // and snaps shut. The puff of wind rolls over the enemy and drags a mote
    // back from each foe.
    float F56FrillGale(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color frill=Rgb(.9f,.46f,.14f),rib=Rgb(.6f,.56f,.44f),teal=Rgb(.16f,.6f,.58f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),land=hit-born,snap=land-.25f;
        const float open=.15f,size=1.2f;
        c.Beats(formed:born+.42f,act:born+snap,settle:hit+.1f,end:hit+1);
        var dir=K9Dir(c);
        var upstage=new Vector3(0,0,-1);
        var seat=K9Open(c.Source+dir*1.5f+upstage*.9f,1.2f,upstage);
        float yaw=Heading(dir);
        var s=c.Stage(born,seat,yaw,size);
        var shade=s.Floor("Shade",new(0,0,.05f),2.2f,Rgb(.03f,.02f,.02f),Surface.Veil,.5f);
        shade.Blend=Blend.Alpha;shade.FadeIn=.15f;
        var crown=new Vector3(0,0,1.25f);
        Sculpt.Sprout(s.Limb("Shaft",new(0,0,-.2f),crown,.16f,rib,Surface.Ivory),0,.15f);
        s.Ovoid("Boss",crown,SX,.4f,.3f,rib,Surface.Ivory).StartAt=.1f;
        // Nine ribs and the eight webs between them each turn on the boss. Folded they stand together.
        const int ribs=9;
        for(int i=0;i<ribs;i++){
            float a=(i-(ribs-1)*.5f)*24,spread=open+.22f+.01f*i;
            var joint=s.Hub($"Rib joint {i}",crown);
            joint.Hinge=SX;joint.Turn.AddRange([(0,0),(open,0),(spread,a),(snap,a),(snap+.07f,0)]);
            joint.StartAt=.08f;
            On(s.Limb($"Rib {i}",crown,crown+SZ*1.7f,.1f,rib,Surface.Ivory,kind:Shape.Cone),joint).FadeIn=.08f;
            if(i==ribs-1)break;
            var web=s.Hub($"Web joint {i}",crown);
            web.Hinge=SX;web.Turn.AddRange([(0,0),(open,0),(spread,a+12),(snap,a+12),(snap+.07f,0)]);
            web.StartAt=.08f;
            On(K9Card(s,$"Web {i}",crown+SZ*.15f,.74f,1.45f,i%2==0?frill:teal,Surface.Leaf,new(0,0,90)),web).FadeIn=.08f;
        }
        Brief(s.Light("Snap",crown+SZ*.8f,3,light,Surface.Starburst,.85f),snap+.05f,.26f,.3f);
        float far=F54Local(seat,yaw,c.Centre,size).X;
        for(int i=0;i<3;i++){
            var gust=s.Streak($"Gust {i}",new(.2f,(i-1)*.7f,.9f+.3f*i),new(1.6f,(i-1)*.8f,.9f+.3f*i),.9f,i==1?light:main,.7f,Surface.Slipstream);
            gust.Travel=SX*(far+.5f);Brief(gust,snap+.06f+.03f*i,land-snap+.05f,.6f);gust.Lavish=i==2;
        }
        var puff=s.Light("Puff",new(.5f,0,.8f),2.6f,Rgb(.75f,.72f,.66f),Surface.Smoke,.4f);
        puff.Travel=SX*far;Brief(puff,snap+.06f,land-snap+.1f,.6f);
        var home=F54Local(seat,yaw,c.Source,size)+SZ*1.1f;
        int n=0;
        foreach(int m in c.Marks){
            var foot=F54Local(seat,yaw,Places[m],size);
            var chest=foot+SZ;
            Brief(s.Floor($"Buffet {m}",foot+SZ*.1f,2.8f,main,Surface.Wave,.85f),land,.45f,.3f);
            Brief(s.Light($"Gasp {m}",chest,1.8f,light,Surface.Starburst,.8f),land,.24f,.3f);
            var mote=s.Light($"Mote {m}",chest,.8f,teal.Lerp(Colors.White,.3f),Surface.Spark,1);
            Arc(mote,chest,home,1.4f+.3f*(n%3),10);
            Brief(mote,land+.06f+.04f*n,.5f,.7f);
            var tail=s.Light($"Mote tail {m}",chest,.6f,frill,Surface.Starburst,.8f);
            Arc(tail,chest,home,1.4f+.3f*(n%3),10);
            Brief(tail,land+.09f+.04f*n,.5f,.7f);tail.Lavish=true;
            n++;
        }
        Brief(s.Light("Gain",home,1.6f,light,Surface.Starburst,.7f),land+.5f,.3f,.3f);
        s.Lasts(land+1);
        return born+snap-.1f;
    }

    // ── Thunder Lizard · Volt Spines · dorsal plates ─────────────────────────
    // A ridge of tall bony back plates rises from the floor beside the caster.
    // Each charges from base to tip and throws a spark to a foe. They dim,
    // charge again and throw the second.
    float F56VoltSpines(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rust=Rgb(.62f,.3f,.16f),stub=Rgb(.4f,.2f,.14f),blue=Rgb(.2f,.36f,.72f),bolt=Rgb(1,.9f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),first=hit-born,second=first+.25f,throw1=first-.25f,throw2=second-.15f;
        c.Beats(formed:born+.35f,act:born+throw1,settle:hit+.3f,end:hit+1.1f);
        var dir=K9Dir(c);
        var upstage=new Vector3(0,0,-1);
        var seat=K9Open(c.Source+dir*1.6f+upstage*.8f,1.2f,upstage);
        float yaw=Heading(dir);
        var s=c.Stage(born,seat,yaw);
        Ground(s,Vector3.Zero,3.6f,main,light,false,second+.85f);
        const int count=5;
        var tips=new Vector3[count];
        for(int i=0;i<count;i++){
            float tall=1.75f-.28f*Math.Abs(i-2);
            var foot=new Vector3((i-2)*.62f,0,0);
            var rise=K9Rise(s,$"Rise {i}",foot,tall+.4f,.03f*i,.26f,second+.4f+.03f*i,.3f);
            On(s.Add($"Plate {i}",Shape.FacetedBlade,foot+SZ*(tall*.5f),.78f,tall,rust,Surface.Runestone),rise);
            On(s.Ovoid($"Root {i}",foot+SZ*.1f,SX,.5f,.7f,stub,Surface.Runestone),rise);
            tips[i]=foot+SZ*tall;
            for(int k=0;k<2;k++){
                float begin=k==0?.35f:first+.02f,until=k==0?throw1:throw2;
                var heat=On(s.Add($"Charge {i}/{k}",Shape.FacetedBlade,foot+SZ*(tall*.5f),.86f,tall+.06f,blue,Surface.Plasma,default,.5f),rise);
                Brief(heat,begin+.02f*i,until-begin+.05f);heat.FadeIn=until-begin;heat.FadeOut=.06f;
                var bead=On(s.Light($"Bead {i}/{k}",foot+SZ*.2f,.6f,bolt,Surface.Spark,.95f),rise);
                bead.Path.AddRange([foot+SZ*.2f,tips[i]]);
                Brief(bead,begin+.02f*i,until-begin);bead.Lavish=k==1&&i%2==1;
            }
        }
        int n=c.Marks.Length;
        var goals=c.Marks.Select(m=>F54Local(seat,yaw,Places[m])+SZ*Math.Clamp(bodies.GetValueOrDefault(m,1.6f)*.6f,.7f,1.5f)).ToArray();
        for(int k=0;k<2;k++){
            float leave=k==0?throw1:throw2,arrive=k==0?first:second;
            for(int i=0;i<count;i++){
                var goal=goals[i%n];
                float lag=.01f*i;
                var shot=s.Light($"Spark {k}/{i}",tips[i],.9f,bolt,Surface.Spark,1);
                Arc(shot,tips[i],goal,1+.25f*(i%3),10);
                Brief(shot,leave+lag,arrive-leave-lag);shot.FadeOut=.04f;shot.Lavish=i>=n;
                var trail=s.Light($"Trail {k}/{i}",tips[i],.6f,blue.Lerp(Colors.White,.3f),Surface.Starburst,.8f);
                Arc(trail,tips[i],goal,1+.25f*(i%3),10);
                Brief(trail,leave+lag+.03f,arrive-leave-lag);trail.Lavish=true;
                Brief(s.Light($"Throw {k}/{i}",tips[i],1.1f,bolt,Surface.Starburst,.8f),leave+lag-.02f,.16f,.4f).Lavish=i%2==1;
            }
            for(int j=0;j<n;j++){
                Brief(s.Light($"Shock {k}/{j}",goals[j],2-.3f*k,bolt,Surface.Starburst,.95f),arrive-.02f,.22f,.3f);
                Brief(s.Floor($"Static {k}/{j}",goals[j] with{Z=.1f},2.6f,k==0?main:light,Surface.Wave,.8f),arrive,.4f,.3f).Lavish=k==1;
            }
        }
        Quake(c,born+.03f,.05f,.25f);Quake(c,hit+.25f,.05f,.15f);
        s.Lasts(second+.85f);
        return born+throw1-.1f;
    }

    // ── Thunder Lizard · Thunder Tail · banded tail club ─────────────────────
    // Light only. The tail, grown to a great club of white bone ringed with gold
    // bands, comes down on the target. A pillar of pale sky lightning stands on
    // the spot for a moment and leaves a ring of glass.
    float F56ThunderTail(Casting c)
    {
        c.Tone=null;
        Color ivory=Rgb(.6f,.58f,.53f),ridge=Rgb(.46f,.44f,.4f),gilt=Rgb(.95f,.74f,.22f),sky=Rgb(.7f,.9f,1),glass=Rgb(.42f,.56f,.62f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.42f),blow=hit-born;
        foreach(int m in c.Marks){
            float top=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)*.85f,1,2.2f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            // The tail turns about its root on the caster's side: raised back, then down on the hit.
            var rootAt=new Vector3(-2.1f,.5f,.5f);
            var swing=s.Hub("Swing",rootAt);
            swing.Hinge=SY;swing.Turn.AddRange([(0,-78),(blow-.16f,-70),(blow,0),(blow+.1f,-9),(blow+.3f,-6)]);
            swing.GrowFrom=.3f;swing.Duration=.14f;
            var club=new Vector3(0,0,top+.25f);
            Vector3[] spine=[rootAt,rootAt.Lerp(club,.3f)+SZ*.9f,rootAt.Lerp(club,.62f)+SZ*1.15f,rootAt.Lerp(club,.88f)+SZ*.6f,club];
            for(int j=1;j<spine.Length;j++){
                On(s.Limb($"Tail {j}",spine[j-1],spine[j],.62f-.07f*j,j%2==0?ridge:ivory,Surface.Ivory),swing);
                if(j==spine.Length-1)continue;
                var band=On(s.Add($"Band {j}",Shape.Torus,spine[j],.62f-.07f*j,.62f-.07f*j,gilt,Surface.Bronze,Aim(spine[j+1]-spine[j-1])),swing);
                band.Thickness=.2f;band.Segments=14;
            }
            On(s.Ovoid("Club",club,SZ,1.05f,1.25f,ivory,Surface.Ivory),swing);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.4f;
                On(s.Ovoid($"Knob {i}",club+new Vector3(.45f*MathF.Cos(a),.45f*MathF.Sin(a),-.1f+.12f*(i%2)),SZ,.42f,.42f,ridge,Surface.Ivory),swing).Lavish=i%2==1;
            }
            for(int k=0;k<2;k++){
                var hoop=On(s.Add($"Gold band {k}",Shape.Torus,club+SZ*(.28f-.5f*k),.98f-.1f*k,.98f-.1f*k,gilt,Surface.Bronze),swing);
                hoop.Thickness=.1f;hoop.Segments=20;
            }
            foreach(var part in s.Pieces.Where(x=>x.Parent==swing))F54Until(part,blow+.5f,.1f);
            Brief(s.Streak("Pillar",new(0,0,.1f),new(0,0,7.5f),1.7f,sky,.9f),blow-.02f,.42f,.5f);
            Brief(s.Streak("Core",new(0,0,.1f),new(0,0,7),.6f,Colors.White,.95f),blow-.02f,.3f,.5f);
            var fork=s.Streak("Fork",new(.3f,.2f,.2f),new(-.4f,-.3f,5.5f),.5f,sky,.85f);
            Brief(fork,blow,.34f);fork.FlashEvery=.06f;fork.FlashOn=.035f;fork.JitterDegrees=14;fork.Lavish=true;
            Brief(s.Light("Thunder",new(0,0,1.1f),4.4f,Colors.White.Lerp(sky,.4f),Surface.Starburst,1),blow-.02f,.3f,.3f);
            Brief(s.Floor("Shock",new(0,0,.12f),4.2f,sky,Surface.Wave,.9f),blow,.5f,.2f);
            var scorch=s.Floor("Scorch",new(0,0,.05f),2.8f,Rgb(.05f,.05f,.06f),Surface.Veil,.6f);
            scorch.Blend=Blend.Alpha;scorch.StartAt=blow;
            // What the lightning leaves: a ring of fused glass that keeps a glint.
            var ring=s.Add("Glass ring",Shape.Torus,new(0,0,.1f),2.3f,2.3f,glass,Surface.Ivory);
            ring.Thickness=.07f;ring.Segments=28;ring.StartAt=blow+.06f;ring.FadeIn=.1f;
            var sheen=s.Floor("Glass sheen",new(0,0,.13f),2.5f,sky,Surface.Corona,.6f);
            sheen.StartAt=blow+.08f;sheen.FadeIn=.15f;
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5;
                var glint=s.Light($"Glint {i}",new(1.15f*MathF.Cos(a),1.15f*MathF.Sin(a),.2f),.4f,Colors.White,Surface.Spark,.9f);
                glint.StartAt=blow+.1f+.03f*i;glint.FlashEvery=.3f+.04f*i;glint.FlashOn=.12f;glint.Lavish=i%2==1;
            }
            s.Lasts(blow+1.05f);
        }
        return hit;
    }

    // ── Thunder Lizard · Static Field · storm globe ──────────────────────────
    // A glass globe on a brass foot rises among the enemy with filaments
    // crawling inside it. The filaments leap out through the glass to every foe
    // and hold them like leashes, then the globe dims and sinks.
    float F56StaticField(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color glass=Rgb(.3f,.5f,.86f),brass=Rgb(.8f,.6f,.22f),dull=Rgb(.5f,.36f,.14f),filament=Rgb(1,.25f,.85f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),leap=hit-born,held=leap+.75f;
        c.Beats(formed:born+.5f,act:hit-.15f,settle:hit+.15f,end:hit+1.3f);
        var seat=K9Open(c.Centre,1.8f,-K9Dir(c));
        const float size=1.25f;
        var s=c.Stage(born,seat,0,size);
        Ground(s,Vector3.Zero,3,main,light,false,leap+1.3f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.4f,.05f,.38f,leap+.85f,.35f);
        Piece R(Piece p)=>On(p,rise);
        var foot=R(s.Add("Foot",Shape.Cylinder,new(0,0,.14f),1.4f,.26f,brass,Surface.Bronze));
        foot.Segments=20;
        var step=R(s.Add("Step",Shape.Cylinder,new(0,0,.36f),1,.2f,dull,Surface.Bronze));
        step.Segments=20;
        R(s.Limb("Stem",new(0,0,.4f),new(0,0,1.05f),.3f,brass,Surface.Bronze));
        var collar=R(s.Add("Collar",Shape.Torus,new(0,0,1.02f),.62f,.62f,dull,Surface.Bronze));
        collar.Thickness=.28f;collar.Segments=16;
        var cup=R(s.Add("Cup",Shape.Cone,new(0,0,1.2f),1,.5f,brass,Surface.Bronze,new(180,0,0)));
        cup.Segments=20;
        var seal=R(s.Add("Glass seat",Shape.Torus,new(0,0,1.42f),1.1f,1.1f,glass,Surface.Ivory));
        seal.Thickness=.12f;seal.Segments=20;
        var heart=new Vector3(0,0,2.15f);
        var globe=R(s.Add("Globe",Shape.Sphere,heart,2,2,glass,Surface.Plasma,default,.3f));
        globe.Segments=28;globe.UvScroll=new(.05f,.12f);globe.StartAt=.2f;
        R(s.Ovoid("Electrode",heart-SZ*.5f,SZ,.24f,.9f,dull,Surface.Bronze));
        R(s.Ovoid("Electrode ball",heart,SZ,.34f,.34f,brass,Surface.Bronze));
        // The glass flares as the charge leaves it and goes dark before it sinks.
        var halo=R(s.Light("Glass light",heart,3.2f,glass,Surface.Corona,.55f));
        halo.StartAt=.3f;halo.FadeIn=.2f;
        halo.Sizes.AddRange([(0,1),(leap-.45f,1),(leap-.3f,1.6f),(leap+.3f,1.1f),(leap+.5f,.5f)]);
        R(s.Light("Sheen",heart+new Vector3(-.4f,.3f,.5f),.6f,Colors.White,Surface.Spark,.7f)).StartAt=.35f;
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.3f,b=.5f*MathF.Sin(i*1.9f);
            var wall=heart+new Vector3(.92f*MathF.Cos(a)*MathF.Cos(b),.92f*MathF.Sin(a)*MathF.Cos(b),.92f*MathF.Sin(b));
            var crawl=R(s.Streak($"Filament {i}",heart,wall,.24f,filament,.9f));
            crawl.StartAt=.4f+.03f*i;crawl.FlashEvery=.16f+.02f*i;crawl.FlashOn=.1f;crawl.JitterDegrees=36;crawl.Lavish=i%2==1;
            F54Until(crawl,held,.1f);
        }
        foreach(int m in c.Marks){
            var foe=W(Places[m]-seat)/size;
            var chest=foe+SZ*(Math.Clamp(bodies.GetValueOrDefault(m,1.6f)*.55f,.7f,1.4f)/size);
            Brief(s.Streak($"Leap {m}",heart,chest,.6f,Colors.White.Lerp(filament,.4f),.95f),leap-.06f,.2f);
            var leash=s.Streak($"Leash {m}",heart,chest,.3f,filament,.9f,Surface.Helix);
            leash.StartAt=leap-.03f;leash.FlashEvery=.09f;leash.FlashOn=.07f;leash.JitterDegrees=3;F54Until(leash,held,.15f);
            var cuff=s.Add($"Cuff {m}",Shape.Torus,chest,1.5f/size,1.5f/size,filament,Surface.Plain,default,.6f);
            cuff.Thickness=.06f;cuff.Segments=24;cuff.StartAt=leap;cuff.Sizes.AddRange([(0,1.5f),(.12f,1)]);F54Until(cuff,held,.15f);
            Brief(s.Light($"Seize {m}",chest,2.2f/size,filament,Surface.Starburst,.95f),leap-.02f,.26f,.3f);
            Brief(s.Floor($"Field {m}",foe+SZ*.1f,3/size,main,Surface.Wave,.85f),leap,.5f,.3f).Lavish=true;
            var hold=s.Floor($"Hold {m}",foe+SZ*.08f,2.4f/size,filament,Surface.Web,.7f);
            hold.StartAt=leap;hold.SpinDegreesPerSecond=60;F54Until(hold,held,.15f);
        }
        Brief(s.Light("Discharge",heart,5,Colors.White.Lerp(filament,.5f),Surface.Starburst,1),leap-.04f,.34f,.3f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,5);
        Scatter(fx,c.Pal,Up,0,.7f,30);
        Quake(c,born+.05f,.06f,.3f);
        s.Lasts(leap+1.3f);
        return hit-.3f;
    }
}
