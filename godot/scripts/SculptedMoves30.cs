using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The family moves of the Reef Myrmidon (90), the Flamewalker (91) and the
// Alpine Wendigo (92): each basic, second skill and alternate signature has a
// subject of its own, written in the colours of its design row. The caster's
// element regrades them, except the moves that only one element owns.
public partial class Valley
{
    static Sculptor[] Moves30Table()=>[
        new("kind:90:0","barbed trident",(v,c)=>v.F90TridentJab(c),.06f,CastMode.Close),
        new("kind:90:1:Rally","whalebone arms rack",(v,c)=>v.F90ArmsCall(c),0),
        new("kind:90:1:Bash","giant limpet shell",(v,c)=>v.F90SpearButt(c),.12f,CastMode.Close),
        new("kind:90:2:Bastion","breakwater",(v,c)=>v.F90Tideguard(c),.2f),
        new("kind:90:2:Execute","barbed harpoon",(v,c)=>v.F90Harpoon(c),.22f,CastMode.Close),
        new("shelf:kind:91:0","obsidian tear",(v,c)=>v.F91EmberTear(c),.04f),
        new("shelf:kind:91:1:Nova","pillow lava",(v,c)=>v.F91MagmaRing(c),.1f),
        new("shelf:kind:91:1:Strip","smelter's tongs",(v,c)=>v.F91MoltenTouch(c),.1f),
        new("shelf:kind:91:1:Plague","sulfur crystal cluster",(v,c)=>v.F91SulfurCloud(c),.08f),
        new("kind:91:2:Meteor","sunken crater",(v,c)=>v.F91Caldera(c),.26f),
        new("kind:92:0","ice-hook claws",(v,c)=>v.F92FrostRake(c),.06f,CastMode.Close),
        new("kind:92:1:Guard","horned cairn",(v,c)=>v.F92CairnWatch(c),0),
        new("shelf:kind:92:1:Roar","alphorn",(v,c)=>v.F92SnowRoar(c),0),
        new("kind:92:2:Bastion","frozen cascade",(v,c)=>v.F92IceShelter(c),.22f,CastMode.Close),
        new("kind:92:2:Prison","black crevasse",(v,c)=>v.F92Whiteout(c),.2f)];

    // Chest height of a unit, clamped so a prop meets a small beast and a giant alike.
    float F90Chest(int id)=>Math.Clamp(bodies.GetValueOrDefault(id,1.8f)*.58f,.85f,1.6f);
    // Open floor on the caster's side: upstage of a party caster, toward the party for an enemy caster.
    Vector3 F90Seat(Casting c,Vector3 near,float back)
    {
        var lean=c.Who.Enemy?c.Facing.Normalized():new Vector3(0,0,-1);
        return K9Open(near+lean*back,1.2f,lean);
    }
    // A world point in the axes of a stage placed at an origin with a yaw and a scale.
    static Vector3 F90Local(Vector3 origin,float yaw,Vector3 world,float scale=1)=>W((world-origin).Rotated(Vector3.Up,-yaw))/scale;

    // ── Reef Myrmidon · Trident Jab · barbed trident ─────────────────────────
    // A bronze trident jabs in beside the attacker. On the thrust its three
    // tines shoot out to twice their length, crack a shell plate off the
    // target's guard and draw back. The plate spins away.
    float F90TridentJab(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bronze=Rgb(.78f,.56f,.2f),teal=Rgb(.1f,.5f,.52f),coral=Rgb(.85f,.3f,.24f);
        float hit=c.Contact,lead=Math.Min(.24f,hit-.05f);
        foreach(int m in c.Marks){
            float ch=F90Chest(m);
            var s=c.Stage(hit-lead,Places[m],Heading(c.Line));
            var grip=new Vector3(-2.1f,-.22f,ch);
            var thrust=s.Hub("Thrust",grip);
            thrust.Path.AddRange([grip-SX*.5f,grip,grip+SX*.28f,grip-SX*.15f]);
            thrust.PathAt.AddRange([0,lead*.42f,lead,lead+.26f]);
            Piece T(Piece part)=>On(part,thrust);
            T(s.Limb("Shaft",grip-SX*.9f,grip+SX*.62f,.09f,bronze,Surface.Bronze));
            T(s.Limb("Wrap",grip-SX*.3f,grip+SX*.1f,.13f,teal,Surface.Ivory));
            T(s.Limb("Crossbar",grip+new Vector3(.62f,-.27f,0),grip+new Vector3(.62f,.27f,0),.1f,bronze,Surface.Bronze));
            for(int i=-1;i<=1;i++){
                var root=grip+new Vector3(.62f,.25f*i,0);
                float len=i==0?.62f:.5f;
                T(s.Limb($"Sleeve {i}",root,root+SX*len,.06f,teal,Surface.Ivory));
                var tine=T(s.Hub($"Tine {i}",root));
                tine.Path.AddRange([root,root,root+SX*len,root]);
                tine.PathAt.AddRange([0,lead*.58f,lead,lead+.2f]);
                On(s.Limb($"Prong {i}",root,root+SX*len,.1f,bronze,Surface.Bronze,kind:Shape.Cone),tine);
                var barb=On(s.Limb($"Barb {i}",root+SX*(len*.72f),root+new Vector3(len*.42f,.1f*(i==0?1:i),0),.07f,coral,Surface.Ivory,kind:Shape.Cone),tine);
                barb.Lavish=i!=0;
            }
            // The guard plate stands until the tines reach it, then flies off turning.
            var guard=new Vector3(-.28f,-.22f,ch);
            var held=s.Ovoid("Guard plate",guard,SX,.74f,.16f,coral,Surface.Ivory);
            Brief(held,.03f,lead-.03f);held.FadeOut=.02f;held.FadeIn=.08f;
            var plate=s.Hub("Plate",guard);
            Arc(plate,guard,new Vector3(.9f,-1.3f,.12f),.9f,10);
            plate.StartAt=lead;plate.Duration=.48f;plate.SwingDegrees=540;
            var shell=On(s.Ovoid("Shell plate",guard,SX,.74f,.16f,coral,Surface.Ivory),plate);
            var boss=On(s.Ovoid("Plate boss",guard-SX*.08f,SX,.3f,.12f,teal,Surface.Ivory),plate);
            foreach(var flown in new[]{shell,boss}){flown.EndAtDuration=true;flown.Duration=.5f;flown.FadeOut=.1f;}
            Brief(s.Light("Crack",guard,1.9f,light,Surface.Starburst,.95f),lead-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.08f),2.6f,main,Surface.Wave,.8f),lead,.36f,.3f);
            for(int i=0;i<2;i++){
                var chip=s.Add($"Chip {i}",Shape.FacetedBlade,default,.14f,.3f,coral,Surface.Ivory,new(40*i,30,70*i));
                Arc(chip,guard,new Vector3(-.4f+.7f*i,.8f,.1f),.7f,8);
                Brief(chip,lead+.01f*i,.42f);chip.SwingDegrees=400;chip.Lavish=true;
            }
            s.Lasts(lead+.56f);
        }
        return hit;
    }

    // ── Reef Myrmidon · Arms Call · whalebone arms rack ──────────────────────
    // A rack of whalebone rises from a tide pool beside the party with a gold
    // trident for every ally. Its arms swing down, each trident tips forward
    // and flies to its ally, and sinks in as a rising gold edge.
    float F90ArmsCall(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bone=Rgb(.6f,.55f,.44f),shade=Rgb(.44f,.4f,.33f),gold=Rgb(.95f,.72f,.22f),kelp=Rgb(.16f,.44f,.22f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),arrive=hit-born,release=arrive-.32f;
        c.Beats(formed:born+.46f,act:born+release,settle:hit+.1f,end:hit+.95f);
        var seat=F90Seat(c,c.Centre,2.6f);
        var s=c.Stage(born,seat);
        float lasts=arrive+.9f;
        Ground(s,Vector3.Zero,3.4f,main,light,true,lasts);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.7f,.05f,.36f,arrive+.5f,.32f);
        Piece R(Piece part)=>On(part,rise);
        int n=Math.Min(c.Marks.Length,5);
        float half=.38f*(n-1)+.55f;
        for(int side=-1;side<=1;side+=2){
            float x=side*(half+.2f);
            R(s.Limb($"Rib {side}",new(x,0,-.2f),new(x*.97f,.04f,1.1f),.28f,bone,Surface.Ivory));
            R(s.Limb($"Rib top {side}",new(x*.97f,.04f,1.1f),new(x*.9f,0,2.02f),.22f,shade,Surface.Ivory)).StartAt=.04f;
            var lash=R(s.Add($"Lashing {side}",Shape.Torus,new(x*.9f,0,1.95f),.4f,.4f,kelp,Surface.Ivory,new(0,90,0)));
            lash.Thickness=.3f;lash.Segments=12;lash.StartAt=.08f;
            // The holding arm hinges at its post and drops its free end.
            var pin=new Vector3(x*.93f,-.16f,1.45f);
            var swing=R(s.Hub($"Arm {side}",pin));
            swing.Hinge=SY;swing.Turn.AddRange([(0,0),(release-.12f,0),(release,-side*72)]);
            On(s.Limb($"Holding arm {side}",pin,new Vector3(-side*.04f,-.16f,1.45f),.1f,bone,Surface.Ivory),swing);
        }
        R(s.Limb("Jawbone beam",new(-half-.5f,0,1.98f),new(half+.5f,0,1.98f),.24f,bone,Surface.Ivory)).StartAt=.1f;
        for(int i=0;i<3;i++){
            float x=half*(i-1)*.8f+.2f;
            var weed=R(s.Limb($"Kelp {i}",new(x,.05f,1.9f),new(x+.06f,.1f,1.25f-.15f*(i%2)),.07f,kelp,Surface.Ivory));
            weed.StartAt=.14f;weed.Lavish=i==1;
        }
        for(int i=0;i<n;i++){
            int m=c.Marks[i];
            var slot=new Vector3(.76f*(i-(n-1)*.5f),-.16f,1.25f);
            var ally=F90Local(seat,0,Places[m])+SZ*F90Chest(m);
            float go=release+.03f*i,fly=arrive-go,turn=ally.X>=slot.X?1:-1;
            var tri=s.Hub($"Trident {i}",slot);
            tri.Path.AddRange([slot-SZ*2.7f,slot,slot]);
            tri.PathAt.AddRange([.05f,.41f,go]);
            for(int k=1;k<=8;k++){
                float f=k/8f;
                tri.Path.Add(slot.Lerp(ally,f)+SZ*(4*f*(1-f)*1.3f));tri.PathAt.Add(go+fly*f);
            }
            tri.Hinge=SY;tri.Turn.AddRange([(0,0),(go,0),(go+fly*.4f,turn*100),(arrive,turn*180)]);
            Piece K(Piece part){On(part,tri);part.EndAtDuration=true;part.Duration=arrive+.05f;part.FadeOut=.06f;return part;}
            K(s.Limb($"Shaft {i}",slot-SZ*.75f,slot+SZ*.35f,.07f,gold,Surface.Bronze));
            K(s.Limb($"Crossbar {i}",slot+new Vector3(-.2f,0,.35f),slot+new Vector3(.2f,0,.35f),.07f,gold,Surface.Bronze));
            for(int k=-1;k<=1;k++)
                K(s.Limb($"Prong {i}/{k}",slot+new Vector3(.2f*k,0,.35f),slot+new Vector3(.2f*k,0,k==0?.88f:.74f),.09f,gold,Surface.Bronze,kind:Shape.Cone)).Lavish=k!=0&&i%2==1;
            K(s.Light($"Gleam {i}",slot+SZ*.6f,.8f,gold,Surface.Spark,.7f));
        }
        Brief(s.Light("Call",new(0,-.2f,1.9f),3.2f,light,Surface.Starburst,.8f),release-.02f,.3f,.3f);
        s.Lasts(lasts);
        foreach(int m in c.Marks){
            var armed=c.Stage(hit,Places[m]);
            Brief(armed.Floor("Ring",new(0,0,.08f),2.6f,main,Surface.Wave,.8f),0,.5f,.3f);
            Brief(armed.Streak("Gold edge",new(0,0,.15f),new(0,0,2.5f),1.1f,gold,.85f),0,.55f,.3f);
            Brief(armed.Light("Armed",new(0,0,1.2f),2,light,Surface.Starburst,.8f),0,.3f,.3f);
            armed.Lasts(.65f);
        }
        return born+release;
    }

    // ── Reef Myrmidon · Spear Butt · giant limpet shell ──────────────────────
    // The myrmidon rams with the butt of the trident. A ridged limpet shell as
    // wide as the target drops over it like a lid, clamps to the floor, rocks
    // once and lifts away.
    float F90SpearButt(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color green=Rgb(.2f,.52f,.42f),pink=Rgb(.6f,.42f,.44f),bronze=Rgb(.7f,.5f,.2f);
        float hit=c.Contact,lead=Math.Min(.3f,hit-.05f);
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies.GetValueOrDefault(m,1.8f)/1.7f,1,1.6f);
            var s=c.Stage(hit-lead,Places[m],Heading(c.Line),girth);
            var shadow=s.Floor("Shadow",new(0,0,.05f),2.8f,Rgb(.02f,.04f,.05f),Surface.Veil,.7f);
            shadow.Blend=Blend.Alpha;shadow.GrowFrom=.4f;shadow.Duration=lead;shadow.FadeIn=.1f;
            var drop=s.Hub("Drop",default);
            drop.Path.AddRange([SZ*4.4f,SZ*4.4f,Vector3.Zero,Vector3.Zero,SZ*3.8f]);
            drop.PathAt.AddRange([0,lead*.35f,lead,lead+.46f,lead+.72f]);
            drop.Hinge=SY;drop.Turn.AddRange([(0,-8),(lead,0),(lead+.09f,8),(lead+.2f,-5),(lead+.3f,0)]);
            drop.GrowFrom=.3f;drop.Duration=.1f;
            Piece D(Piece part)=>On(part,drop);
            var cone=D(s.Add("Shell",Shape.Cone,new(0,0,1.08f),2.5f,2.1f,green,Surface.Ivory));
            cone.Segments=20;
            for(int i=0;i<10;i++){
                float a=i*MathF.Tau/10;
                var rib=D(s.Limb($"Ridge {i}",new(0,0,2.1f),new(1.22f*MathF.Cos(a),1.22f*MathF.Sin(a),.06f),.15f,pink,Surface.Ivory));
                rib.Lavish=i%2==1;
            }
            var rim=D(s.Add("Rim",Shape.Torus,new(0,0,.07f),2.52f,2.52f,bronze,Surface.Bronze));
            rim.Thickness=.06f;rim.Segments=24;
            D(s.Ovoid("Apex",new(0,0,2.12f),SZ,.34f,.26f,bronze,Surface.Bronze));
            Brief(s.Light("Clamp",new(0,0,.5f),3.4f,light,Surface.Starburst,.95f),lead-.02f,.26f,.3f);
            Brief(s.Floor("Seal ring",new(0,0,.09f),3.6f,main,Surface.Wave,.9f),lead,.42f,.3f);
            Brief(s.Floor("Rock ring",new(0,0,.1f),3.1f,light,Surface.Wave,.7f),lead+.1f,.36f,.4f).Lavish=true;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var spray=s.Light($"Spray {i}",new(1.35f*MathF.Cos(a),1.35f*MathF.Sin(a),.3f),1.5f,Rgb(.5f,.6f,.6f),Surface.Smoke,.45f);
                Brief(spray,lead+.02f*i,.6f,.5f);spray.Travel=SZ*.6f;spray.Lavish=i%2==1;
            }
            s.Lasts(lead+.8f);
        }
        return hit;
    }

    // ── Reef Myrmidon · Tideguard · breakwater ───────────────────────────────
    // A row of four-legged stone blocks rises from wet sand between the lines.
    // A surge rolls through the enemy, breaks on the blocks in spray, and the
    // blocks stay as a wall before the party.
    float F90Tideguard(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.36f,.33f,.46f),dark=Rgb(.24f,.22f,.33f),kelp=Rgb(.14f,.42f,.24f),gold=Rgb(.82f,.6f,.2f),swell=Rgb(.12f,.4f,.36f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),strike=hit-born,surge=strike-.5f,breaks=strike+.2f;
        c.Beats(formed:born+.62f,act:born+surge,settle:hit+.22f,end:hit+1.25f);
        var dir=K9Dir(c);
        float gap=Math.Min(2.7f,new Vector3(c.Line.X,0,c.Line.Z).Length()*.45f);
        var mid=c.Centre-dir*gap;
        float yaw=Heading(dir),row=Math.Clamp(c.Spread*1.5f,3.6f,6);
        var s=c.Stage(born,mid,yaw);
        float lasts=strike+1.25f;
        Ground(s,Vector3.Zero,row*.85f,main,light,true,lasts);
        int count=row>5?6:5;
        for(int i=0;i<count;i++){
            float y=row*((i+.5f)/count-.5f),r=1.05f+.12f*(i%2),x=.12f*((i*7)%3-1);
            var foot=new Vector3(x,y,0);
            var hub=s.Hub($"Block {i}",foot);
            hub.Facing=Facing.Custom;hub.Euler=new(6*((i*5)%3-1),0,i*47);
            hub.Path.AddRange([foot-SZ*1.9f*r,foot,foot,foot-SZ*2.1f*r]);
            hub.PathAt.AddRange([.05f+.05f*i,.42f+.05f*i,lasts-.42f,lasts-.08f]);
            var core=foot+SZ*.46f*r;
            On(s.Ovoid($"Core {i}",core,SZ,.62f*r,.62f*r,dark,Surface.Runestone),hub);
            for(int k=0;k<4;k++){
                float a=k*MathF.Tau/3;
                var legDir=k==3?SZ:new Vector3(MathF.Cos(a),MathF.Sin(a),-.52f).Normalized();
                var leg=On(s.Limb($"Leg {i}/{k}",core,core+legDir*(.86f*r),.46f*r,k%2==0?stone:dark,Surface.Runestone),hub);
                leg.Segments=8;
            }
            var weed=On(s.Limb($"Kelp {i}",core+new Vector3(.2f*r,0,.5f*r),core+new Vector3(.36f*r,.1f,-.25f*r),.12f,kelp,Surface.Ivory),hub);
            weed.Lavish=i%2==1;
            if(i%2==0){
                var ring=On(s.Add($"Mooring ring {i}",Shape.Torus,core+new Vector3(-.32f*r,0,.1f),.42f,.42f,gold,Surface.Bronze,new(0,90,0)),hub);
                ring.Thickness=.2f;ring.Segments=12;
            }
            var ward=s.Light($"Ward {i}",foot+SZ*(1.5f*r),1.3f,gold,Surface.Starburst,.8f);
            Brief(ward,breaks+.06f+.04f*i,.4f,.3f);ward.Lavish=i%2==1;
        }
        // The surge comes from beyond the enemy, passes through them on the hit and breaks on the blocks.
        float far=gap+2.8f;
        var roll=s.Hub("Surge",new Vector3(far,0,0));
        roll.StartAt=surge;
        roll.Path.AddRange([new Vector3(far,0,0),new Vector3(gap,0,0),new Vector3(.75f,0,0)]);
        roll.PathAt.AddRange([0,strike-surge,breaks-surge]);
        Piece V(Piece part){On(part,roll);part.EndAtDuration=true;part.Duration=breaks-surge+.04f;part.FadeOut=.08f;return part;}
        var body=V(s.Ovoid("Swell",new Vector3(far,0,.45f),SY,1.5f,row*1.15f,swell,Surface.Plasma));
        body.UvScroll=new(.3f,0);body.FadeIn=.15f;
        V(s.Streak("Crest",new Vector3(far-.2f,-row*.55f,1.05f),new Vector3(far-.2f,row*.55f,1.05f),.8f,light,.85f));
        V(s.Ovoid("Glass",new Vector3(far,0,.5f),SY,1.7f,row*1.2f,main,Surface.Plasma,.3f)).UvScroll=new(.2f,.1f);
        for(int i=0;i<3;i++){
            var foam=V(s.Light($"Foam {i}",new Vector3(far-.3f,row*.36f*(i-1),1.1f),1.6f,light,Surface.Smoke,.6f));
            foam.Lavish=i==1;
        }
        Brief(s.Light("Break",new(.8f,0,1.2f),row*1.3f,light,Surface.Starburst,.95f),breaks-.02f,.36f,.35f);
        Brief(s.Floor("Backwash",new(.6f,0,.1f),row*1.9f,main,Surface.Wave,.85f),breaks,.6f,.25f);
        for(int i=0;i<7;i++){
            float y=row*((i+.5f)/7-.5f);
            var spray=s.Streak($"Spray {i}",new Vector3(.7f,y,.3f),new Vector3(.2f-.1f*(i%3),y*1.08f,3.1f+.5f*(i%3)),.9f,i%2==0?light:main,.85f);
            Brief(spray,breaks+.015f*i,.42f,.4f);spray.Lavish=i%2==1;
        }
        for(int i=0;i<3;i++){
            var mist=s.Light($"Mist {i}",new Vector3(.5f,row*.33f*(i-1),1),2.6f,Rgb(.6f,.72f,.75f),Surface.Smoke,.4f);
            Brief(mist,breaks+.05f*i,.9f,.6f);mist.Travel=SZ*1.1f;mist.Lavish=i==1;
        }
        s.Lasts(lasts);
        foreach(int m in c.Marks){
            var slam=c.Stage(hit,Places[m],yaw);
            float ch=F90Chest(m);
            Brief(slam.Light("Slam",new(0,0,ch),2.6f,light,Surface.Starburst,.95f),-.02f,.28f,.3f);
            Brief(slam.Floor("Wash",new(0,0,.09f),3,main,Surface.Wave,.85f),0,.45f,.25f);
            for(int side=-1;side<=1;side+=2)
                Brief(slam.Streak($"Splash {side}",new(.2f,side*.3f,.2f),new(-.5f,side*.7f,2.2f),.7f,side<0?main:light,.85f),.02f,.36f,.4f).Lavish=side>0;
            slam.Lasts(.6f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.45f,5);
        Scatter(fx,c.Pal,Up*.4f,0,.8f,36);
        Quake(c,born+.08f,.05f,.4f);Quake(c,born+breaks,.07f,.25f);
        return born+surge;
    }

    // ── Reef Myrmidon · Harpoon · barbed harpoon (Dark) ──────────────────────
    // A harpoon of black glass grows beside the attacker to three times its
    // length and is driven through the target into the floor. Fel-green barbs
    // swing open along the shaft and a wine-dark line snaps taut to a cleat.
    float F90Harpoon(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color glass=Rgb(.09f,.07f,.13f),sheen=Rgb(.3f,.24f,.42f),wine=Rgb(.62f,.07f,.15f),fel=Rgb(.42f,.95f,.24f);
        float hit=c.Contact,lead=Math.Min(.62f,hit-.05f);
        foreach(int m in c.Marks){
            float ch=F90Chest(m);
            var s=c.Stage(hit-lead,Places[m],Heading(c.Line));
            var point=new Vector3(1,0,.02f);
            var start=new Vector3(-.75f,0,ch+.35f);
            var d=(point-start).Normalized();
            var over=new Vector3(-d.Z,0,d.X);
            var drive=s.Hub("Drive",point);
            drive.Path.AddRange([start,start,point]);
            drive.PathAt.AddRange([0,lead-.13f,lead]);
            drive.Sizes.AddRange([(0,.3f),(lead*.16f,.33f),(lead*.64f,1)]);
            Piece H(Piece part)=>On(part,drive);
            H(s.Limb("Shaft",point-d*3.4f,point-d*.6f,.14f,glass,Surface.Runestone));
            H(s.Limb("Glass sheen",point-d*3.4f,point-d*.6f,.2f,sheen,Surface.Plasma,.35f)).UvScroll=new(0,.5f);
            H(s.Add("Head",Shape.FacetedBlade,point-d*.35f,.46f,1,glass,Surface.Runestone,Aim(d)));
            H(s.Add("Head edge",Shape.FacetedBlade,point-d*.35f,.54f,1.06f,wine,Surface.Plasma,Aim(d),.35f));
            H(s.Ovoid("Butt",point-d*3.45f,d,.26f,.3f,wine,Surface.Plasma));
            for(int k=0;k<3;k++)
            for(int side=-1;side<=1;side+=2){
                var root=point-d*(1.05f+.62f*k);
                var hinge=H(s.Hub($"Barb hinge {k}/{side}",root));
                hinge.Hinge=SY;
                hinge.Turn.AddRange([(0,0),(lead+.03f+.04f*k,0),(lead+.13f+.04f*k,side*52),(lead+.2f+.04f*k,side*44)]);
                On(s.Limb($"Barb {k}/{side}",root+over*(side*.07f),root-d*.6f+over*(side*.09f),.13f,fel,Surface.Plasma,kind:Shape.Cone),hinge);
                var spark=On(s.Light($"Barb light {k}/{side}",root-d*.55f+over*(side*.1f),.5f,fel,Surface.Spark,.9f),hinge);
                spark.StartAt=lead+.05f+.04f*k;spark.Lavish=k==1;
            }
            // The line whips in slack, then pulls straight to a cleat in the floor.
            var butt=point-d*3.45f;
            var cleat=new Vector3(-2.7f,.55f,.06f);
            for(int k=0;k<5;k++){
                float a=k/5f,b=(k+1)/5f;
                var p0=butt.Lerp(cleat,a)-SZ*(.8f*MathF.Sin(a*MathF.PI));
                var p1=butt.Lerp(cleat,b)-SZ*(.8f*MathF.Sin(b*MathF.PI));
                Brief(s.Limb($"Slack {k}",p0,p1,.07f,wine,Surface.Plasma),lead+.02f*k,.13f).FadeOut=.02f;
            }
            Late(s.Limb("Line",butt,cleat,.06f,wine,Surface.Plasma),lead+.15f);
            Brief(s.Streak("Snap",cleat,butt,.5f,wine,.9f),lead+.14f,.22f,.6f);
            Late(s.Ovoid("Cleat",cleat,SZ,.3f,.2f,glass,Surface.Runestone),lead-.05f);
            Late(s.Light("Cleat light",cleat+SZ*.1f,.7f,fel,Surface.Spark,.8f),lead+.14f);
            var stain=s.Floor("Scorch",new(.6f,0,.05f),3.2f,Rgb(.03f,.01f,.04f),Surface.Veil,.75f);
            stain.Blend=Blend.Alpha;stain.StartAt=lead-.02f;
            Brief(s.Floor("Wine cracks",new(.8f,0,.08f),3,wine,Surface.Fracture,.95f),lead,.95f,.4f);
            Brief(s.Floor("Fel ring",new(.8f,0,.1f),3.6f,fel,Surface.Wave,.8f),lead,.42f,.25f);
            Brief(s.Light("Impale",new(.1f,0,ch*.8f),3,fel.Lerp(Colors.White,.3f),Surface.Starburst,.95f),lead-.03f,.28f,.3f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.4f;
                var chip=s.Add($"Glass chip {i}",Shape.FacetedBlade,default,.16f,.42f,i%2==0?glass:sheen,Surface.Runestone,new(i*40,35,i*70));
                Arc(chip,point+SZ*.2f,point+new Vector3(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.08f),.9f,8);
                Brief(chip,lead+.01f*i,.5f);chip.SwingDegrees=380;chip.Lavish=i>2;
            }
            for(int i=0;i<4;i++){
                var mote=s.Light($"Fel mote {i}",point+new Vector3(-.3f+.25f*i,.3f*(i%2*2-1),.3f),.5f,fel,Surface.Spark,.9f);
                Brief(mote,lead+.1f+.07f*i,.7f);mote.Travel=SZ*(1.4f+.2f*i);mote.Lavish=i%2==1;
            }
            s.Lasts(lead+1.05f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.4f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,30,true);
        return hit;
    }

    // ── Flamewalker · Ember Tear · obsidian tear ─────────────────────────────
    // A drop of black glass with a molten core is flicked on a thread of smoke.
    // It bursts on the target into cinders that cling and flicker.
    float F91EmberTear(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color glass=Rgb(.17f,.1f,.24f),molten=Rgb(1,.48f,.1f),sulfur=Rgb(.92f,.82f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.52f),land=hit-born;
        const float flick=.16f;
        c.Beats(formed:born+.12f,act:born+flick,settle:hit+.08f,end:hit+.7f);
        var s=c.Stage(born,Vector3.Zero);
        var dir=K9Dir(c);
        var hand=W(c.Source+dir*.6f)+SZ*1.25f;
        var aim=W(dir);
        foreach(int m in c.Marks){
            var floor=W(Places[m]);
            var chest=floor+SZ*F90Chest(m);
            var tear=s.Hub($"Tear {m}",hand);
            Arc(tear,hand,chest,.7f,10);
            for(int k=0;k<=10;k++)tear.PathAt.Add(flick+(land-flick)*k/10f);
            tear.GrowFrom=.2f;tear.Duration=.14f;
            Piece T(Piece part){On(part,tear);part.EndAtDuration=true;part.Duration=land+.03f;part.FadeOut=.03f;return part;}
            T(s.Ovoid($"Drop {m}",hand,aim,.36f,.5f,glass,Surface.Plasma));
            T(s.Limb($"Tail {m}",hand-aim*.16f,hand-aim*.6f,.26f,glass,Surface.Plasma,kind:Shape.Cone));
            T(s.Ovoid($"Core {m}",hand,aim,.42f,.56f,molten,Surface.Plasma,.55f)).UvScroll=new(.4f,.2f);
            T(s.Light($"Glow {m}",hand,.9f,molten,Surface.Spark,.85f));
            T(s.Ovoid($"Fleck {m}",hand+SZ*.17f,SZ,.1f,.1f,sulfur,Surface.Plasma));
            var smoke=T(s.Streak($"Smoke thread {m}",hand-aim*1.7f,hand-aim*.3f,.3f,Rgb(.36f,.3f,.4f),.55f));
            smoke.Blend=Blend.Alpha;smoke.StartAt=flick;smoke.Duration=land-flick+.03f;
            Brief(s.Light($"Burst {m}",chest,2.2f,molten.Lerp(Colors.White,.3f),Surface.Starburst,.95f),land-.02f,.24f,.3f);
            Brief(s.Floor($"Ring {m}",floor+SZ*.08f,2.4f,main,Surface.Wave,.75f),land,.36f,.3f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.6f;
                var cling=chest+new Vector3(.34f*MathF.Cos(a),.34f*MathF.Sin(a),.28f*MathF.Sin(a*2.3f));
                var cinder=s.Add($"Cinder {m}/{i}",Shape.Sphere,chest,.15f,.15f,i%2==0?molten:sulfur,Surface.Plasma,default,.9f);
                cinder.Path.AddRange([chest,cling]);cinder.StartAt=land;cinder.Duration=.12f;
                cinder.FlashEvery=.16f+.02f*i;cinder.FlashOn=.12f;cinder.FadeOut=.25f;cinder.Lavish=i>2;
            }
            for(int i=0;i<2;i++){
                var shard=s.Add($"Shard {m}/{i}",Shape.FacetedBlade,default,.14f,.34f,glass,Surface.Runestone,new(50*i,30,80*i));
                Arc(shard,chest,new Vector3(chest.X+.5f-i,chest.Y+.6f*(i*2-1),.08f),.5f,8);
                Brief(shard,land+.01f*i,.42f);shard.SwingDegrees=360;shard.Lavish=true;
            }
        }
        s.Lasts(land+.7f);
        return born+flick-.04f;
    }

    // ── Flamewalker · Magma Ring · pillow lava ───────────────────────────────
    // The floor under the enemy bulges into glowing lobes of pillow lava that
    // swell around each foe's legs. The lobes crust over black and set hard,
    // with seams that flicker as they cool.
    float F91MagmaRing(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color molten=Rgb(1,.46f,.1f),basalt=Rgb(.15f,.11f,.2f),sulfur=Rgb(.72f,.8f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),cool=hit-born;
        c.Beats(formed:born+.5f,act:hit-.16f,settle:hit+.1f,end:hit+1);
        var bed=c.Stage(born,c.Centre);
        float lasts=cool+1;
        Ground(bed,Vector3.Zero,c.Spread*1.5f,main,light,false,lasts);
        var heat=bed.Floor("Heat",new(0,0,.06f),c.Spread*2.1f,molten*.6f,Surface.Stud,.45f);
        heat.FadeIn=.3f;heat.GrowFrom=.4f;heat.Duration=.5f;
        bed.Lasts(lasts);
        int lobes=c.Marks.Length>3?2:3,n=0;
        foreach(int m in c.Marks){
            float wait=.08f+.03f*n,local=cool-wait;
            var s=c.Stage(born+wait,Places[m],n*1.3f);
            for(int i=0;i<lobes;i++){
                float a=i*MathF.Tau/lobes+.5f,w=.86f+.1f*(i%2),h=.62f+.14f*((i+n)%2),sets=local-.06f*i;
                var foot=new Vector3(.52f*MathF.Cos(a),.52f*MathF.Sin(a),0);
                var swell=s.Hub($"Lobe {i}",foot);
                swell.StartAt=.06f*i;
                swell.Sizes.AddRange([(0,.08f),(.34f,.85f),(sets,1),(sets+.06f,1.1f),(sets+.2f,1)]);
                var core=foot+SZ*(h*.42f);
                var lava=On(s.Ovoid($"Lava {i}",core,SZ,w,h,molten,Surface.Plasma),swell);
                lava.UvScroll=new(.12f,.2f);
                var crust=On(s.Ovoid($"Crust {i}",core,SZ,w*1.06f,h*1.06f,basalt,Surface.Runestone),swell);
                crust.StartAt=local-.04f;crust.FadeIn=.16f;
                var seam=On(s.Ovoid($"Seam {i}",core,SZ,w*1.1f,h*1.1f,molten,Surface.Fracture,.8f),swell);
                seam.StartAt=local+.1f;seam.FadeIn=.1f;seam.FlashEvery=.3f;seam.FlashOn=.24f;seam.Lavish=i>0;
            }
            // Sulfur grows on the first lobe once it has set.
            var crown=new Vector3(.52f*MathF.Cos(.5f),.52f*MathF.Sin(.5f),.5f);
            for(int i=0;i<2;i++){
                var crystal=s.Limb($"Sulfur {i}",crown+new Vector3(.12f*i,-.1f*i,0),crown+new Vector3(.04f+.2f*i,.05f-.16f*i,.42f-.12f*i),.16f,sulfur,Surface.Plasma,kind:Shape.Cone);
                crystal.StartAt=local+.12f+.05f*i;crystal.GrowFrom=.2f;crystal.Duration=.2f;crystal.Lavish=i==1;
            }
            Brief(s.Light("Set",new(0,0,.6f),2.4f,light,Surface.Starburst,.9f),local-.02f,.26f,.3f);
            Brief(s.Floor("Chill ring",new(0,0,.09f),2.8f,main,Surface.Wave,.8f),local,.4f,.3f).Lavish=true;
            var steam=s.Light("Steam",new(0,0,.9f),1.9f,Rgb(.5f,.48f,.5f),Surface.Smoke,.45f);
            Brief(steam,local+.08f,.8f,.5f);steam.Travel=SZ;steam.Lavish=true;
            s.Lasts(local+1);
            n++;
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.6f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.3f,0,.7f,28);
        Quake(c,born+.1f,.05f,.45f);
        return hit-.16f;
    }

    // ── Flamewalker · Molten Touch · smelter's tongs ─────────────────────────
    // Great iron tongs glowing at the jaws reach up from a crack beside the
    // target, close on a plate of its armour and pull it off, dripping. They
    // drop it in a puddle of slag and sink.
    float F91MoltenTouch(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.13f,.17f,.27f),hot=Rgb(1,.48f,.1f),verdigris=Rgb(.24f,.62f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),grab=hit-born;
        c.Beats(formed:born+.42f,act:hit-.14f,settle:hit+.1f,end:hit+1.05f);
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            float ch=F90Chest(m),lasts=grab+1.05f;
            var s=c.Stage(born,Places[m],Heading(dir));
            Ground(s,new Vector3(0,1.55f,0),2.1f,main,light,false,lasts);
            // The tongs lie in the plane across the lane: handles in the crack, jaws at the target's chest.
            var jawAt=new Vector3(0,.34f,ch);
            var foot=new Vector3(0,1.65f,-.5f);
            var axis=(jawAt-foot).Normalized();
            var across=new Vector3(0,-axis.Z,axis.Y);
            var pivot=foot+(jawAt-foot)*.62f;
            var back=axis*-.75f;
            var reach=s.Hub("Reach",pivot);
            reach.Path.AddRange([pivot-axis*2.7f,pivot,pivot,pivot+back,pivot+back,pivot-axis*2.9f]);
            reach.PathAt.AddRange([.06f,.4f,grab,grab+.24f,grab+.58f,grab+.95f]);
            for(int side=-1;side<=1;side+=2){
                var arm=On(s.Hub($"Arm {side}",pivot),reach);
                arm.Hinge=SX;
                arm.Turn.AddRange([(0,side*15),(grab-.12f,side*15),(grab-.02f,side*2),(grab+.36f,side*2),(grab+.44f,side*15)]);
                var handle=foot+across*(side*-.14f);
                var tip=jawAt+across*(side*.04f);
                On(s.Limb($"Rein {side}",handle,pivot,.16f,iron,Surface.Bronze),arm);
                On(s.Limb($"Jaw {side}",pivot,tip,.2f,iron,Surface.Bronze),arm);
                On(s.Limb($"Jaw heat {side}",pivot.Lerp(tip,.45f),tip,.27f,hot,Surface.Plasma,.6f),arm).UvScroll=new(0,.4f);
                On(s.Light($"Jaw glow {side}",tip,.9f,hot,Surface.Spark,.85f),arm).Lavish=side>0;
            }
            On(s.Ovoid("Rivet",pivot,SX,.3f,.34f,verdigris,Surface.Bronze),reach);
            // The plate shows on the target, leaves with the jaws and is dropped in the slag.
            var puddle=new Vector3(0,1.02f,.12f);
            var plate=s.Hub("Plate",jawAt);
            plate.Path.AddRange([jawAt,jawAt,jawAt+back,jawAt+back,puddle]);
            plate.PathAt.AddRange([0,grab,grab+.24f,grab+.4f,grab+.56f]);
            plate.Hinge=SX;plate.Turn.AddRange([(0,0),(grab+.4f,0),(grab+.56f,-70)]);
            var armour=On(s.Ovoid("Armour plate",jawAt,SY,.62f,.14f,verdigris,Surface.Bronze),plate);
            armour.StartAt=.3f;armour.FadeIn=.2f;
            var band=On(s.Add("Plate rim",Shape.Torus,jawAt,.62f,.62f,iron,Surface.Bronze,new(90,0,0)),plate);
            band.Thickness=.1f;band.StartAt=.3f;band.FadeIn=.2f;band.Lavish=true;
            for(int i=0;i<3;i++){
                var drop=jawAt+back*(.3f+.3f*i)-SZ*.1f;
                var drip=s.Add($"Drip {i}",Shape.Sphere,drop,.12f,.18f,hot,Surface.Plasma,default,.9f);
                drip.Path.AddRange([drop,new Vector3(drop.X,drop.Y,.08f)]);
                Brief(drip,grab+.06f+.07f*i,.26f);drip.Lavish=i>0;
            }
            var crust=s.Floor("Slag crust",new(0,1.02f,.06f),1.9f,Rgb(.05f,.03f,.05f),Surface.Veil,.7f);
            crust.Blend=Blend.Alpha;crust.StartAt=grab+.45f;
            var slag=s.Floor("Slag",new(0,1.02f,.07f),1.5f,hot,Surface.Stud,.85f);
            slag.StartAt=grab+.5f;slag.GrowFrom=.3f;slag.Duration=.25f;slag.FadeIn=.1f;
            var hiss=s.Light("Hiss",puddle+SZ*.4f,1.5f,Rgb(.5f,.5f,.52f),Surface.Smoke,.45f);
            Brief(hiss,grab+.56f,.6f,.5f);hiss.Travel=SZ*.8f;hiss.Lavish=true;
            Brief(s.Light("Grip",jawAt,2.2f,light,Surface.Starburst,.9f),grab-.03f,.26f,.3f);
            Brief(s.Floor("Bare ring",new(0,0,.09f),2.8f,main,Surface.Wave,.8f),grab,.42f,.3f);
            Brief(s.Streak("Wrench",jawAt,jawAt+back,.5f,hot,.8f),grab,.3f,.5f).Lavish=true;
            s.Lasts(lasts);
        }
        Quake(c,born+.08f,.05f,.3f);
        return hit-.14f;
    }

    // ── Flamewalker · Sulfur Cloud · sulfur crystal cluster (Light) ──────────
    // A cluster of gold sulfur crystals as tall as a unit grows spire by spire
    // out of a white crust under the enemy line. The spires crack together and
    // a pale haze boils out of them over each foe. The crystals crumble.
    float F91SulfurCloud(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color chalk=Rgb(.6f,.58f,.53f),gold=Rgb(.93f,.72f,.18f),amber=Rgb(.8f,.52f,.1f),sky=Rgb(.62f,.82f,.98f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),boil=hit-born,crackAt=boil-.12f;
        c.Beats(formed:born+.56f,act:born+crackAt,settle:hit+.1f,end:hit+1);
        var dir=K9Dir(c);
        var seat=K9Open(c.Centre,1.5f,-dir);
        const float size=1.15f;
        var s=c.Stage(born,seat,0,size);
        float lasts=boil+1;
        var stain=s.Floor("Crust shadow",new(0,0,.04f),4.6f,Rgb(.05f,.05f,.04f),Surface.Veil,.6f);
        stain.Blend=Blend.Alpha;stain.FadeIn=.15f;
        var crust=s.Floor("White crust",new(0,0,.06f),4,chalk,Surface.Stud,.95f);
        crust.Blend=Blend.Alpha;crust.GrowFrom=.3f;crust.Duration=.35f;crust.FadeIn=.12f;
        Brief(s.Floor("Crust ring",new(0,0,.08f),4.8f,light,Surface.Wave,.7f),.02f,.5f,.3f);
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.4f;
            var scab=s.Ovoid($"Crust plate {i}",new(1.25f*MathF.Cos(a),1.25f*MathF.Sin(a),.06f),SZ,.9f,.16f,chalk,Surface.Ivory);
            scab.StartAt=.05f*i;scab.GrowFrom=.2f;scab.Duration=.25f;scab.Lavish=i%2==1;
        }
        (float X,float Y,float H)[] spires=[(0,0,1.9f),(.5f,.2f,1.4f),(-.45f,.3f,1.5f),(.15f,-.5f,1.2f),(-.3f,-.4f,1.05f),(.8f,-.2f,.9f),(-.8f,-.05f,.95f),(.3f,.65f,.85f),(-.1f,.75f,.7f)];
        for(int i=0;i<spires.Length;i++){
            var (x,y,h)=spires[i];
            var root=new Vector3(x,y,.02f);
            var lean=new Vector3(x*.22f,y*.22f,1).Normalized();
            float begins=.08f+.05f*i,cracks=crackAt-begins,ends=boil+.2f-begins;
            var grow=s.Hub($"Spire {i}",root);
            grow.StartAt=begins;
            grow.Sizes.AddRange([(0,.04f),(.26f,1),(cracks,1),(cracks+.05f,1.08f)]);
            grow.Animate=(spire,t)=>{float since=t-cracks;if(since>0&&since<.3f)spire.Node.Position+=SX*(.04f*MathF.Sin(since*90));};
            var blade=On(s.Add($"Crystal {i}",Shape.FacetedBlade,root+lean*(h*.5f),.5f+.12f*(i%3),h,i%3==2?amber:gold,Surface.Runestone,Aim(lean)),grow);
            blade.EndAtDuration=true;blade.Duration=ends;blade.FadeOut=.06f;
            if(i<5){
                var cross=On(s.Add($"Facet {i}",Shape.FacetedBlade,root+lean*(h*.46f),.42f+.1f*(i%3),h*.92f,amber,Surface.Runestone,Aim(lean)+new Vector3(0,0,90)),grow);
                cross.EndAtDuration=true;cross.Duration=ends;cross.FadeOut=.06f;cross.Lavish=i>2;
            }
            if(i<4){
                var tip=On(s.Light($"Tip {i}",root+lean*h,.7f,light,Surface.Spark,.85f),grow);
                tip.EndAtDuration=true;tip.Duration=ends;tip.Lavish=i>1;
            }
        }
        Brief(s.Light("Crack",new(0,0,1.1f),4.4f,Colors.White.Lerp(gold,.4f),Surface.Starburst,.95f),crackAt-.02f,.3f,.3f);
        for(int i=0;i<3;i++)
            Brief(s.Streak($"Fault {i}",new(-.5f+.4f*i,.2f*(i-1),.2f),new(-.3f+.35f*i,-.2f*(i-1),1.7f-.3f*i),.3f,Colors.White,.9f),crackAt+.02f*i,.22f,.6f).Lavish=i==1;
        foreach(int m in c.Marks){
            var foe=F90Local(seat,0,Places[m],size);
            var puff=s.Light($"Haze {m}",new(0,0,1.2f),2.2f,sky,Surface.Smoke,.6f);
            puff.Path.AddRange([new Vector3(0,0,1.2f),foe+SZ*1.1f]);
            Brief(puff,crackAt+.02f,.1f,.5f);puff.FadeOut=.03f;
            var pall=s.Light($"Pall {m}",foe+SZ,2.6f,sky,Surface.Smoke,.55f);
            Brief(pall,boil,.85f,.6f);pall.Travel=SZ*.5f;
            var pool=s.Floor($"Haze pool {m}",foe+SZ*.08f,2.8f,sky,Surface.Wave,.6f);
            Brief(pool,boil,.5f,.3f);pool.Lavish=true;
        }
        for(int i=0;i<8;i++){
            float a=i*2.399963f,far=.7f+.3f*(i%3);
            var crumb=s.Add($"Crumb {i}",Shape.FacetedBlade,default,.16f,.36f,i%2==0?gold:amber,Surface.Runestone,new(i*40,30,i*75));
            Arc(crumb,new(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.9f),new(far*MathF.Cos(a),far*MathF.Sin(a),.06f),.5f,8);
            Brief(crumb,boil+.18f+.015f*i,.45f);crumb.SwingDegrees=300;crumb.Lavish=i%2==1;
        }
        var powder=s.Floor("Powder",new(0,0,.07f),3.2f,gold*.8f,Surface.Stud,.8f);
        powder.Blend=Blend.Alpha;powder.StartAt=boil+.2f;powder.FadeIn=.15f;
        var dust=s.Light("Powder dust",new(0,0,.6f),3,Rgb(.75f,.68f,.4f),Surface.Smoke,.4f);
        Brief(dust,boil+.2f,.7f,.5f);dust.Travel=SZ*.6f;
        s.Lasts(lasts);
        return born+crackAt;
    }

    // ── Flamewalker · Caldera · sunken crater ────────────────────────────────
    // The ground under the enemy sags into a broad bowl inside a cracked rim.
    // The floor plates tilt inward on their edges, a dome of glowing rock
    // bursts up through the middle and its blocks rain on every foe.
    float F91Caldera(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color basalt=Rgb(.16f,.12f,.22f),dark=Rgb(.1f,.08f,.14f),molten=Rgb(1,.47f,.1f),ash=Rgb(.3f,.4f,.28f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),land=hit-born,burst=land-.5f;
        c.Beats(formed:born+.62f,act:born+burst-.06f,settle:hit+.14f,end:hit+1.2f);
        var dir=K9Dir(c);
        float yaw=Heading(dir),size=Math.Clamp(c.Spread/3,1,1.4f);
        var s=c.Stage(born,c.Centre,yaw,size);
        float lasts=land+1.15f;
        var sag=s.Floor("Sag",new(0,0,.04f),7.2f,Rgb(.02f,.01f,.03f),Surface.Veil,.85f);
        sag.Blend=Blend.Alpha;sag.GrowFrom=.3f;sag.Duration=.5f;sag.FadeIn=.2f;
        var deep=s.Floor("Deep glow",new(0,0,.05f),5.4f,molten*.7f,Surface.Stud,.5f);
        deep.StartAt=.2f;deep.FadeIn=.4f;
        var seams=s.Floor("Seams",new(0,0,.07f),6.6f,main,Surface.Fracture,.9f);
        seams.StartAt=.1f;seams.GrowFrom=.4f;seams.Duration=.4f;seams.FadeIn=.12f;
        Brief(s.Floor("Sag ring",new(0,0,.09f),7.6f,light,Surface.Wave,.75f),.08f,.55f,.3f);
        for(int i=0;i<10;i++){
            float a=i*MathF.Tau/10+.2f,r=3.05f+.12f*(i%2);
            var at=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),.14f);
            var block=s.Add($"Rim {i}",Shape.BevelBlock,at,.95f+.1f*(i%3),.5f,i%3==0?ash:basalt,Surface.Runestone,new(8*(i%3-1),-14,Mathf.RadToDeg(a)+90));
            block.Path.AddRange([at-SZ*.6f,at]);block.StartAt=.1f+.03f*i;block.Duration=.22f;block.Lavish=i%3==1;
        }
        // Eight plates hinge on their outer edges and drop their inner edges into the bowl.
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var tilt=s.Hub($"Plate hinge {i}",radial*2.5f+SZ*.1f);
            tilt.Hinge=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            tilt.Turn.AddRange([(0,0),(.3f,0),(burst-.05f,-20),(burst+.05f,-27),(burst+.3f,-22)]);
            var slab=On(s.Add($"Plate {i}",Shape.Cylinder,radial*1.72f+SZ*.1f,1.5f,.16f,i%2==0?basalt:ash,Surface.Runestone,new(0,0,i*30)),tilt);
            slab.Segments=6;slab.StartAt=.08f+.03f*i;slab.FadeIn=.15f;
        }
        var dome=s.Hub("Dome",new Vector3(0,0,.1f));
        dome.StartAt=burst-.3f;
        dome.Path.AddRange([new Vector3(0,0,-1.9f),new Vector3(0,0,-1.9f),new Vector3(0,0,.1f)]);
        dome.PathAt.AddRange([0,.1f,.3f]);
        Piece Dm(Piece part){On(part,dome);part.EndAtDuration=true;part.Duration=.36f;part.FadeOut=.03f;return part;}
        Dm(s.Ovoid("Dome rock",new(0,0,.3f),SZ,2.7f,2.4f,dark,Surface.Runestone));
        Dm(s.Ovoid("Dome heat",new(0,0,.3f),SZ,2.8f,2.5f,molten,Surface.Fracture,.9f));
        Dm(s.Light("Dome glare",new(0,0,1),4,molten,Surface.Corona,.7f));
        Brief(s.Light("Burst",new(0,0,1.4f),8.5f,Colors.White.Lerp(molten,.35f),Surface.Starburst,1),burst-.02f,.42f,.3f);
        Brief(s.Streak("Column",new(0,0,.6f),new(0,0,6.5f),3,molten,.95f),burst,.5f,.3f);
        Brief(s.Floor("Shock",new(0,0,.12f),9,main,Surface.Wave,.9f),burst,.55f,.15f);
        for(int i=0;i<2;i++){
            var plume=s.Light($"Ash plume {i}",new(.3f*i,0,3+1.2f*i),4.5f-.6f*i,Rgb(.2f,.27f,.2f),Surface.Smoke,.7f);
            plume.Blend=Blend.Alpha;Brief(plume,burst+.08f+.1f*i,1.2f,.5f);plume.Travel=SZ*1.5f;plume.Lavish=i==1;
        }
        // One block of the dome for each foe, thrown to land on the hit and stay half buried.
        int n=0;
        var top=new Vector3(0,0,1.4f);
        foreach(int m in c.Marks){
            var foot=F90Local(c.Centre,yaw,Places[m],size);
            var rest=foot+SZ*.3f;
            var hub=s.Hub($"Block {m}",top);
            Arc(hub,top,rest,3.4f+.4f*(n%3),12);
            float flight=land-burst-.02f*(n%3);
            for(int k=0;k<=12;k++)hub.PathAt.Add(flight*k/12f);
            hub.StartAt=burst+.02f*(n%3);hub.Duration=flight;hub.SwingDegrees=420;
            On(s.Add($"Rock {m}",Shape.BevelBlock,top,.9f,.72f,n%2==0?basalt:dark,Surface.Runestone,new(20,15,40*n)),hub);
            var ember=On(s.Add($"Rock heat {m}",Shape.BevelBlock,top,.98f,.8f,molten,Surface.Fracture,new(20,15,40*n),.85f),hub);
            ember.FadeOut=.5f;
            var trail=s.Light($"Trail {m}",top,2.2f,molten,Surface.Flame,.9f);
            trail.Path.AddRange(hub.Path);trail.PathAt.AddRange(hub.PathAt);
            trail.StartAt=hub.StartAt;trail.Duration=flight;trail.EndAtDuration=true;trail.FadeOut=.05f;
            Brief(s.Light($"Landing {m}",rest+SZ*.4f,3.6f,light,Surface.Starburst,1),land-.02f,.32f,.3f);
            Brief(s.Floor($"Crater {m}",foot+SZ*.1f,3.2f,light,Surface.Fracture,1),land,.9f,.5f);
            Brief(s.Floor($"Ring {m}",foot+SZ*.13f,3.8f,main,Surface.Wave,.85f),land,.45f,.2f).Lavish=true;
            n++;
        }
        for(int i=0;i<5;i++){
            float a=i*2.399963f+1,far=2+.5f*(i%3);
            var stray=s.Add($"Stray {i}",Shape.BevelBlock,default,.42f,.36f,i%2==0?ash:basalt,Surface.Runestone,new(i*33,20,i*70));
            Arc(stray,top,new Vector3(far*MathF.Cos(a),far*MathF.Sin(a),.16f),2.4f+.4f*(i%3),10);
            Brief(stray,burst+.03f*i,.5f+.04f*(i%3));stray.SwingDegrees=380;stray.Lavish=i>1;
        }
        s.Lasts(lasts);
        var fx=Sparks(c,c.Centre,born+burst);
        Flash(fx,c.Pal,Up*1.5f,0,.6f,7);
        Scatter(fx,c.Pal,Up*1.2f,0,.9f,48,true);
        var fall=Sparks(c,c.Centre,hit);
        Flash(fall,c.Pal,Up,0,.5f,6);
        Scatter(fall,c.Pal,Up*.3f,0,.9f,40,true);
        Quake(c,born+.12f,.06f,.6f);Quake(c,born+burst,.14f,.35f);
        return born+burst-.08f;
    }

    // ── Alpine Wendigo · Frost Rake · ice-hook claws ─────────────────────────
    // Four hooked claws of ice sweep across the target with the swipe. They
    // rake it and snap off in it.
    float F92FrostRake(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ice=Rgb(.4f,.64f,.88f),horn=Rgb(.74f,.5f,.18f),spruce=Rgb(.14f,.38f,.22f);
        float hit=c.Contact,lead=Math.Min(.2f,hit-.05f);
        foreach(int m in c.Marks){
            float ch=F90Chest(m);
            var s=c.Stage(hit-lead,Places[m],Heading(c.Line));
            var wrist=new Vector3(-1.05f,0,ch+.1f);
            var swipe=s.Hub("Swipe",wrist);
            swipe.Hinge=SZ;swipe.Turn.AddRange([(0,58),(lead*.35f,58),(lead,0),(lead+.07f,-32)]);
            swipe.GrowFrom=.4f;swipe.Duration=.07f;
            Piece Cl(Piece part){On(part,swipe);part.EndAtDuration=true;part.Duration=lead+.08f;part.FadeOut=.04f;return part;}
            Cl(s.Limb("Cuff",wrist+new Vector3(.05f,0,-.36f),wrist+new Vector3(.05f,0,.36f),.26f,spruce,Surface.Bark));
            Cl(s.Limb("Knuckle bar",wrist+new Vector3(.3f,0,-.34f),wrist+new Vector3(.3f,0,.34f),.16f,horn,Surface.Ivory));
            for(int i=0;i<4;i++){
                float z=.3f-.2f*i;
                var root=wrist+new Vector3(.3f,0,z);
                var bend=wrist+new Vector3(.82f,.06f,z+.03f);
                var tip=wrist+new Vector3(1.04f,-.26f,z-.04f);
                Cl(s.Limb($"Claw {i}",root,bend,.13f,ice,Surface.Plasma));
                Cl(s.Limb($"Hook {i}",bend,tip,.12f,ice,Surface.Plasma,kind:Shape.Cone));
            }
            for(int i=0;i<3;i++)
                Brief(s.Streak($"Rake {i}",new(-.3f,.75f,ch+.3f-.25f*i),new(.1f,-.7f,ch+.22f-.25f*i),.42f,i==1?light:main,.9f),lead-.03f+.01f*i,.26f,.5f).Lavish=i==2;
            for(int i=0;i<3;i++){
                var stuck=s.Limb($"Broken tip {i}",new(-.3f,-.1f+.08f*i,ch+.28f-.22f*i),new(-.02f,-.22f+.06f*i,ch+.22f-.22f*i),.12f,ice,Surface.Plasma,kind:Shape.Cone);
                stuck.StartAt=lead+.02f;stuck.EndAtDuration=true;stuck.Duration=.45f;stuck.FadeOut=.15f;stuck.Lavish=i==1;
            }
            Brief(s.Light("Bite",new(-.1f,0,ch),2,light,Surface.Starburst,.9f),lead-.02f,.22f,.3f);
            Brief(s.Floor("Hoarfrost",new(0,0,.08f),2.6f,main,Surface.Wave,.8f),lead,.38f,.3f);
            for(int i=0;i<2;i++){
                var chip=s.Add($"Ice chip {i}",Shape.FacetedBlade,default,.12f,.3f,ice,Surface.Plasma,new(40*i,30,70*i));
                Arc(chip,new(-.15f,0,ch),new(.5f-.9f*i,-.9f,.08f),.6f,8);
                Brief(chip,lead+.01f*i,.42f);chip.SwingDegrees=360;chip.Lavish=true;
            }
            s.Lasts(lead+.6f);
        }
        return hit;
    }

    // ── Alpine Wendigo · Cairn Watch · horned cairn ──────────────────────────
    // Frost-rimmed stones slide in and stack themselves into a cairn before the
    // party, and a pair of curled horns settles on top. The stones lock with a
    // jolt and a hard plate of frost forms before each ally.
    float F92CairnWatch(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color slate=Rgb(.34f,.39f,.48f),dark=Rgb(.24f,.28f,.36f),horn=Rgb(.72f,.48f,.16f),lichen=Rgb(.6f,.66f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),plated=hit-born,lockAt=plated-.12f;
        c.Beats(formed:born+.62f,act:born+lockAt,settle:hit+.1f,end:hit+.95f);
        var front=c.Facing.Normalized();
        var seat=K9Open(c.Centre+front*2.4f,1.2f,front);
        var s=c.Stage(born,seat);
        float lasts=plated+.9f;
        var stain=s.Floor("Frost shadow",new(0,0,.04f),3.6f,Rgb(.03f,.05f,.08f),Surface.Veil,.6f);
        stain.Blend=Blend.Alpha;stain.FadeIn=.15f;
        var rime=s.Floor("Rime",new(0,0,.06f),3.4f,main*.6f,Surface.Stud,.4f);
        rime.FadeIn=.2f;rime.GrowFrom=.4f;rime.Duration=.4f;
        float stack=0;
        for(int i=0;i<6;i++){
            float w=1.5f-.19f*i,h=.42f-.03f*i,a=i*2.3f+.4f,begins=.04f+.045f*i,jolt=lockAt-begins;
            var rest=new Vector3(.07f*(i%3-1),.06f*((i+1)%3-1),stack+h*.5f);
            var far=new Vector3(2.9f*MathF.Cos(a),2.9f*MathF.Sin(a),h*.5f);
            var near=new Vector3(.95f*MathF.Cos(a),.95f*MathF.Sin(a),h*.5f);
            var stone=s.Ovoid($"Stone {i}",rest,SZ,w,h,i%2==0?slate:dark,Surface.Runestone);
            stone.Path.AddRange([far,near,(near+rest)*.5f+SZ*(stack*.5f+.5f),rest]);
            stone.PathAt.AddRange([0,.2f,.29f,.36f]);
            stone.StartAt=begins;stone.FadeIn=.08f;
            stone.Animate=(rock,t)=>{float since=t-jolt;if(since>0&&since<.14f)rock.Node.Position+=SZ*(.06f*MathF.Sin(since/.14f*MathF.PI));};
            if(i%2==0){
                var patch=On(s.Ovoid($"Lichen {i}",rest+new Vector3(.3f*w*MathF.Cos(a+2),.3f*w*MathF.Sin(a+2),h*.38f),SZ,.42f,.1f,lichen,Surface.Ivory),stone);
                patch.Lavish=i==2;
            }else{
                var frost=On(s.Add($"Frost rim {i}",Shape.Torus,rest,w*.98f,w*.98f,light,Surface.Plain,default,.5f),stone);
                frost.Thickness=.05f;frost.Segments=20;frost.Lavish=i==3;
            }
            stack+=h*.88f;
        }
        var top=new Vector3(0,0,stack);
        var crown=s.Hub("Horns",top);
        crown.StartAt=.3f;
        crown.Path.AddRange([top+SZ*2.8f,top+SZ*2.8f,top]);
        crown.PathAt.AddRange([0,Math.Max(.05f,lockAt-.56f),Math.Max(.1f,lockAt-.34f)]);
        for(int side=-1;side<=1;side+=2){
            var centre=top+new Vector3(side*.55f,0,.5f);
            Vector3 P(int k){float ang=Mathf.DegToRad(200-55*k),r=.5f-.05f*k;return centre+new Vector3(side*r*MathF.Cos(ang),0,r*MathF.Sin(ang));}
            for(int k=0;k<5;k++){
                var seg=On(s.Limb($"Horn {side}/{k}",P(k),P(k+1),.3f-.045f*k,horn,Surface.Ivory,kind:k==4?Shape.Cone:Shape.Cylinder),crown);
                seg.StartAt=.3f+.02f*k;
                if(k<4)On(s.Ovoid($"Horn knot {side}/{k}",P(k+1),SZ,.29f-.045f*k,.29f-.045f*k,horn,Surface.Ivory),crown).Lavish=k%2==1;
            }
        }
        Brief(s.Light("Lock",top*.5f,3.4f,light,Surface.Starburst,.9f),lockAt-.02f,.3f,.3f);
        Brief(s.Floor("Lock ring",new(0,0,.09f),5,main,Surface.Wave,.85f),lockAt,.5f,.25f);
        s.Lasts(lasts);
        float toFoe=Heading(front);
        foreach(int m in c.Marks){
            var ward=c.Stage(hit,Places[m],toFoe);
            float ch=F90Chest(m);
            var shield=ward.Add("Frost plate",Shape.Cylinder,new(.55f,0,ch),1.15f,.07f,Rgb(.45f,.62f,.85f),Surface.Plasma,Aim(SX),.5f);
            shield.Segments=6;Brief(shield,0,.7f,.3f);
            var edge=ward.Add("Plate rim",Shape.Torus,new(.55f,0,ch),1.15f,1.15f,light,Surface.Plain,Aim(SX),.7f);
            edge.Thickness=.05f;edge.Segments=6;Brief(edge,0,.7f,.3f);edge.Lavish=true;
            Brief(ward.Floor("Ward ring",new(0,0,.08f),2.6f,main,Surface.Wave,.8f),0,.5f,.3f);
            Brief(ward.Light("Hardened",new(.5f,0,ch),1.8f,light,Surface.Starburst,.8f),0,.28f,.3f);
            ward.Lasts(.75f);
        }
        return born+lockAt;
    }

    // ── Alpine Wendigo · Snow Roar · alphorn ─────────────────────────────────
    // A long spruce alphorn rises on a rest beside the party and shakes off its
    // snow. It sounds once and three rings roll out of its bell across the allies.
    float F92SnowRoar(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color honey=Rgb(.72f,.52f,.24f),brown=Rgb(.46f,.3f,.14f),snow=Rgb(.5f,.58f,.7f),cord=Rgb(.78f,.12f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),roused=hit-born,sound=roused-.3f;
        c.Beats(formed:born+.5f,act:born+sound,settle:hit+.1f,end:hit+.95f);
        var seat=F90Seat(c,c.Centre,2.8f);
        var toParty=c.Centre-seat;toParty.Y=0;
        float dist=toParty.Length();
        var s=c.Stage(born,seat,Heading(dist>.3f?toParty/dist:c.Facing));
        float lasts=roused+.9f;
        var foot=new Vector3(-.2f,0,0);
        // Snow ground: a cold stain, hoarfrost and a heave where the rest comes up.
        var stain=s.Floor("Snow shadow",foot+SZ*.04f,3,Rgb(.03f,.05f,.08f),Surface.Veil,.65f);
        stain.Blend=Blend.Alpha;stain.FadeIn=.15f;
        var hoar=s.Floor("Hoarfrost",foot+SZ*.06f,3.2f,snow,Surface.Stud,.4f);
        hoar.FadeIn=.2f;hoar.GrowFrom=.3f;hoar.Duration=.3f;
        Brief(s.Floor("Heave",foot+SZ*.09f,3.6f,main,Surface.Wave,.8f),0,.5f,.25f);
        Brief(s.Floor("Broken snow",foot+SZ*.08f,3.2f,light,Surface.Fracture,.9f),0,.7f,.4f);
        var rise=K9Rise(s,"Rise",foot,2.6f,.05f,.36f,roused+.5f,.32f);
        rise.Animate=(rest,t)=>{if(t>.42f&&t<.6f)rest.Node.Position+=SY*(.05f*MathF.Sin(t*80));};
        Piece R(Piece part)=>On(part,rise);
        Vector3[] run=[new(-1.9f,0,1.95f),new(-1.2f,0,1.52f),new(-.5f,0,1.1f),new(.2f,0,.72f),new(.82f,0,.42f),new(1.2f,0,.4f)];
        for(int k=1;k<run.Length;k++){
            R(s.Limb($"Tube {k}",run[k-1],run[k],.09f+.045f*k,k%2==0?honey:brown,Surface.Bark)).StartAt=.02f*k;
            if(k<run.Length-1){
                var band=R(s.Add($"Cord {k}",Shape.Torus,run[k],.2f+.05f*k,.2f+.05f*k,cord,Surface.Ivory,Aim(run[k+1]-run[k-1])));
                band.Thickness=.3f;band.Segments=12;band.Lavish=k%2==0;
            }
        }
        var mouth=new Vector3(1.78f,0,.78f);
        var bell=R(s.Limb("Bell",mouth,run[^1],1,honey,Surface.Bark,kind:Shape.Cone));
        bell.Segments=20;
        var lip=R(s.Add("Bell lip",Shape.Torus,mouth,1,1,cord,Surface.Ivory,Aim(mouth-run[^1])));
        lip.Thickness=.07f;lip.Segments=24;
        for(int side=-1;side<=1;side+=2)
            R(s.Limb($"Rest {side}",new(-.2f,side*.42f,-.1f),new(-.26f,-side*.16f,1.12f),.14f,brown,Surface.Bark));
        // The snow rides up with the horn and is shaken off to the sides.
        for(int i=0;i<4;i++){
            var perch=run[i].Lerp(run[i+1],.5f)+SZ*(.12f+.02f*i);
            var lump=s.Ovoid($"Snow {i}",perch,SX,.3f+.04f*i,.5f,snow,Surface.Ivory);
            lump.Path.AddRange([perch-SZ*2.6f,perch,perch,new Vector3(perch.X+.1f,perch.Y+(i%2*2-1)*.55f,.1f)]);
            lump.PathAt.AddRange([.05f,.41f,.44f+.03f*i,.66f+.03f*i]);
            lump.EndAtDuration=true;lump.Duration=.72f+.03f*i;lump.FadeOut=.08f;lump.Lavish=i%2==1;
        }
        Brief(s.Light("Note",mouth,3,light,Surface.Starburst,.9f),sound-.02f,.3f,.3f);
        for(int i=0;i<3;i++){
            var ring=s.Add($"Call {i}",Shape.Torus,mouth,1.2f,1.2f,i==1?light:main,Surface.Plain,Aim(SX),.55f);
            ring.Thickness=.05f;ring.Segments=28;
            Brief(ring,sound+.09f*i,.6f,.5f);ring.GrowTo=3+.5f*i;ring.Travel=SX*(dist+1.2f)+SZ*.5f;
        }
        s.Lasts(lasts);
        float ahead=Heading(c.Facing);
        foreach(int m in c.Marks){
            var gust=c.Stage(hit,Places[m],ahead);
            Brief(gust.Floor("Ring",new(0,0,.08f),2.6f,main,Surface.Wave,.8f),0,.5f,.3f);
            for(int side=-1;side<=1;side+=2)
                Brief(gust.Streak($"Haste {side}",new(-.7f,side*.3f,.3f),new(.5f,side*.34f,1.9f),.55f,side<0?light:main,.85f),.03f,.4f,.5f).Lavish=side>0;
            Brief(gust.Light("Roused",new(0,0,1.2f),2,light,Surface.Starburst,.75f),0,.28f,.3f);
            gust.Lasts(.65f);
        }
        return born+sound;
    }

    // ── Alpine Wendigo · Ice Shelter · frozen cascade ────────────────────────
    // The wendigo runs in and slams the ground. A frozen waterfall, a curtain
    // of giant icicles on a lip of rock, drops onto the enemy line and breaks
    // over it. A second curtain stands up before the party and stays.
    float F92IceShelter(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color glacier=Rgb(.36f,.62f,.86f),deep=Rgb(.22f,.44f,.72f),granite=Rgb(.32f,.27f,.42f),horn=Rgb(.76f,.5f,.16f);
        float hit=c.Contact,lead=Math.Min(.78f,hit-.05f);
        var dir=K9Dir(c);
        float yaw=Heading(dir),size=Math.Clamp(c.Spread/3,1,1.35f),span=4.6f;
        var s=c.Stage(hit-lead,c.Centre,yaw,size);
        float high=c.Who.Enemy?3.6f:4.4f,lipAt=1.95f;
        var stain=s.Floor("Fall shadow",new(0,0,.04f),6.4f,Rgb(.02f,.04f,.07f),Surface.Veil,.7f);
        stain.Blend=Blend.Alpha;stain.GrowFrom=.5f;stain.Duration=lead;stain.FadeIn=.2f;
        var fall=s.Hub("Fall",new Vector3(0,0,lipAt));
        fall.Path.AddRange([new Vector3(0,0,high),new Vector3(0,0,high),new Vector3(0,0,lipAt)]);
        fall.PathAt.AddRange([0,lead-.2f,lead]);
        fall.GrowFrom=.5f;fall.Duration=.2f;
        Piece F(Piece part,float ends){On(part,fall);part.EndAtDuration=true;part.Duration=ends;part.FadeOut=.05f;return part;}
        F(s.Add("Lip",Shape.BevelBlock,new(0,0,lipAt),span,.62f,granite,Surface.Runestone,new(0,0,90)),lead+.22f);
        F(s.Ovoid("Ice cap",new(0,0,lipAt+.3f),SY,.7f,span*.96f,deep,Surface.Plasma),lead+.22f);
        for(int side=-1;side<=1;side+=2){
            var knee=new Vector3(0,side*(span*.5f+.45f),lipAt+.7f);
            F(s.Limb($"Lip horn {side}",new(0,side*span*.5f,lipAt+.1f),knee,.3f,horn,Surface.Ivory),lead+.22f);
            F(s.Limb($"Lip horn tip {side}",knee,new Vector3(0,side*(span*.5f+.3f),lipAt+1.25f),.24f,horn,Surface.Ivory,kind:Shape.Cone),lead+.22f);
        }
        for(int i=0;i<9;i++){
            float y=span*((i+.5f)/9-.5f),len=1.25f+.32f*((i*5)%3),w=.42f+.07f*(i%3);
            var root=new Vector3(.05f*(i%3-1),y,lipAt-.25f);
            F(s.Limb($"Icicle {i}",root,root-SZ*len,w,i%2==0?glacier:deep,Surface.Plasma,kind:Shape.Cone),lead+.07f);
            if(i%2==0)F(s.Limb($"Icicle light {i}",root,root-SZ*(len+.05f),w*1.15f,light,Surface.Plasma,.3f,Shape.Cone),lead+.07f).Lavish=true;
        }
        Brief(s.Light("Shatter",new(0,0,1.1f),7.5f,light,Surface.Starburst,1),lead-.02f,.38f,.3f);
        Brief(s.Floor("Ice cracks",new(0,0,.08f),6.2f,light,Surface.Fracture,.95f),lead,.9f,.5f);
        Brief(s.Floor("Shock",new(0,0,.11f),7.6f,main,Surface.Wave,.9f),lead,.55f,.15f);
        Brief(s.Floor("Aftershock",new(0,0,.13f),6.2f,light,Surface.Wave,.75f),lead+.12f,.55f,.2f).Lavish=true;
        for(int i=0;i<12;i++){
            float a=i*2.399963f,y=span*((i+.5f)/12-.5f),far=1.2f+.5f*(i%3);
            var shard=s.Add($"Shard {i}",Shape.FacetedBlade,default,.22f+.05f*(i%3),.6f+.18f*(i%3),i%2==0?glacier:deep,Surface.Plasma,new(i*33,40,i*71));
            Arc(shard,new(0,y,.7f),new(far*MathF.Cos(a),y+far*.6f*MathF.Sin(a),.1f),.9f+.3f*(i%4),8);
            Brief(shard,lead+.03f+.01f*i,.5f+.05f*(i%3));shard.SwingDegrees=380;shard.Lavish=i%2==1;
        }
        for(int i=0;i<3;i++){
            var mist=s.Light($"Ice mist {i}",new(0,span*.33f*(i-1),.8f),3,Rgb(.6f,.72f,.82f),Surface.Smoke,.45f);
            Brief(mist,lead+.04f*i,.9f,.6f);mist.Travel=SZ;mist.Lavish=i==1;
        }
        s.Lasts(lead+1.05f);
        foreach(int m in c.Marks){
            var stub=c.Stage(hit,Places[m],yaw);
            float ch=F90Chest(m);
            Brief(stub.Light("Struck",new(0,0,ch),2.4f,light,Surface.Starburst,.95f),-.02f,.28f,.3f);
            for(int i=0;i<2;i++){
                var spike=stub.Limb($"Stub {i}",new(-.35f+.7f*i,.2f-.4f*i,0),new(-.5f+i,.3f-.6f*i,.8f+.2f*i),.34f,i==0?glacier:deep,Surface.Plasma,kind:Shape.Cone);
                Brief(spike,.02f*i,.6f,.3f);spike.FadeOut=.15f;spike.Lavish=i==1;
            }
            stub.Lasts(.65f);
        }
        // The shelter: a palisade of ice on a granite sill comes up before the party and stays.
        var post=K9Open(c.Source+dir*2.2f,1.1f,dir);
        var wall=c.Stage(hit+.08f,post,yaw);
        const float wide=3.4f;
        var bed=wall.Floor("Frost bed",new(0,0,.05f),4.2f,Rgb(.03f,.05f,.08f),Surface.Veil,.65f);
        bed.Blend=Blend.Alpha;
        Brief(wall.Floor("Rime",new(0,0,.07f),4.4f,main,Surface.Fracture,.85f),0,1,.4f);
        Brief(wall.Floor("Rise ring",new(0,0,.09f),4.8f,light,Surface.Wave,.75f),0,.5f,.25f);
        var stand=K9Rise(wall,"Stand",Vector3.Zero,2.2f,0,.24f,.9f,.3f);
        On(wall.Add("Sill",Shape.BevelBlock,new(0,0,.16f),wide,.44f,granite,Surface.Runestone,new(0,0,90)),stand);
        for(int i=0;i<7;i++){
            float y=wide*((i+.5f)/7-.5f),tall=1.5f+.4f*((i*4)%3);
            var pale=On(wall.Limb($"Paling {i}",new(0,y,.2f),new(.04f*(i%3-1),y,.2f+tall),.44f,i%2==0?glacier:deep,Surface.Plasma,kind:Shape.Cone),stand);
            pale.StartAt=.02f*i;pale.Lavish=i%3==1;
        }
        for(int side=-1;side<=1;side+=2){
            On(wall.Limb($"Sill horn {side}",new(0,side*wide*.5f,.3f),new(0,side*(wide*.5f+.4f),.95f),.26f,horn,Surface.Ivory,kind:Shape.Cone),stand);
            Brief(wall.Light($"Ward {side}",new(0,side*wide*.3f,1.3f),1.8f,horn,Surface.Starburst,.8f),.22f,.4f,.3f);
        }
        wall.Lasts(1.25f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,44,true);
        return hit;
    }

    // ── Alpine Wendigo · Whiteout · black crevasse (Dark) ────────────────────
    // The floor splits along the enemy line into a crevasse of black glass lit
    // fel green from below. Its lips stand open, then grind shut on the foes up
    // to the chest and rime over wine red.
    float F92Whiteout(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        // Near-black glass loses its shape on grass, so the two glass tones carry a violet sheen.
        Color glass=Rgb(.13f,.11f,.22f),facet=Rgb(.28f,.23f,.46f),wine=Rgb(.62f,.08f,.15f),fel=Rgb(.4f,.95f,.25f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),shut=hit-born,grind=shut-.2f;
        c.Beats(formed:born+.62f,act:born+grind,settle:hit+.12f,end:hit+1.15f);
        // The crevasse follows the widest spread of the line.
        var along=c.Marks.SelectMany(a=>c.Marks.Select(b=>Places[b]-Places[a])).MaxBy(d=>d.LengthSquared());
        if(along.LengthSquared()<.5f)along=c.Line.Cross(Vector3.Up);
        if(along.LengthSquared()<.01f)along=Vector3.Right;
        float yaw=Heading(along),size=Math.Max(1,c.Spread/3.1f);
        var s=c.Stage(born,c.Centre,yaw,size);
        float lasts=shut+1.1f,half=2.8f,gap=.45f;
        // The lips close to just outside the foe that stands furthest off the line.
        foreach(int m in c.Marks)gap=Math.Max(gap,Math.Abs(F90Local(c.Centre,yaw,Places[m],size).Y)+.4f);
        gap=Math.Min(gap,1.3f);
        var pit=s.Floor("Pit",new(0,0,.04f),half*2.3f,Rgb(.01f,.01f,.02f),Surface.Veil,.85f);
        // A long split along the line, not a round hole.
        pit.Height=2*(gap+1.2f);
        pit.Blend=Blend.Alpha;pit.FadeIn=.15f;
        var depth=s.Streak("Fel depth",new(-half,0,.07f),new(half,0,.07f),1.7f,fel,.85f);
        depth.StartAt=.12f;depth.FadeIn=.25f;depth.GrowFrom=.3f;depth.Duration=.35f;
        Brief(s.Floor("Split",new(0,0,.08f),half*2.1f,fel,Surface.Fracture,.9f),.08f,shut+.6f,.4f);
        Brief(s.Floor("Split ring",new(0,0,.1f),half*2.4f,wine,Surface.Wave,.8f),.1f,.55f,.25f);
        for(int i=0;i<4;i++){
            var fume=s.Light($"Fel fume {i}",new(half*(.5f*i-.75f),0,.5f),1.9f,fel,Surface.Smoke,.4f);
            Brief(fume,.3f+.12f*i,.9f,.5f);fume.Travel=SZ*1.3f;fume.Lavish=i%2==1;
        }
        for(int side=-1;side<=1;side+=2){
            var home=new Vector3(0,side*gap,0);
            var open=new Vector3(0,side*(gap+.85f),0);
            var lip=s.Hub($"Lip {side}",home);
            lip.Path.AddRange([new Vector3(0,side*(gap+.3f),-1.6f),open,open,home,home,new Vector3(0,side*gap,-1.8f)]);
            lip.PathAt.AddRange([.1f,.5f,grind,shut,shut+.62f,shut+.98f]);
            lip.Animate=(wall,t)=>{if(t>grind&&t<shut)wall.Node.Position+=SX*(.04f*MathF.Sin(t*95));};
            Piece L(Piece part)=>On(part,lip);
            // Each lip is a low ridge of heaved floor with a crown of thin glass shards that lean in over the
            // split to chest height. Square blocks here read as a wall of cubes around the foes.
            var sill=L(s.Add($"Lip sill {side}",Shape.BevelBlock,home+new Vector3(0,side*.52f,-.05f),half*2+.6f,.5f,facet,Surface.Runestone,new(45,0,0)));
            sill.StartAt=.1f;
            var under=L(s.Streak($"Fel edge {side}",home+new Vector3(-half,-side*.05f,.22f),home+new Vector3(half,-side*.05f,.22f),.9f,fel,.5f));
            under.StartAt=.3f;under.FadeIn=.2f;
            for(int i=0;i<7;i++){
                float x=half*2*((i+.5f)/7-.5f),h=1.1f+.2f*((i*5+side+1)%3);
                // Where the point of a shard leaning 18 degrees inward ends up.
                float tipY=side*(.36f-.155f*h),tipZ=.976f*h-.2f;
                var shard=L(s.Add($"Shard {side}/{i}",Shape.FacetedBlade,home+new Vector3(x,side*.36f,h*.5f-.2f),1.5f,h,i%2==0?glass:facet,Surface.Runestone,new(side*18,0,5*((i*2)%3-1))));
                shard.StartAt=.1f+.02f*i;
                if(i%2==0){
                    var fang=L(s.Add($"Fang {side}/{i}",Shape.FacetedBlade,home+new Vector3(x,side*.1f,.5f+.15f*(i%3)),.4f,.5f,facet,Surface.Runestone,Aim(new Vector3(0,-side,.25f))));
                    fang.StartAt=.1f+.02f*i;
                }
                var frost=L(s.Limb($"Rime {side}/{i}",home+new Vector3(x,tipY+side*.05f,tipZ-.3f),home+new Vector3(x,tipY-side*.03f,tipZ+.3f+.08f*(i%2)),.5f,wine,Surface.Plasma,kind:Shape.Cone));
                frost.StartAt=shut-.05f+.02f*i;frost.GrowFrom=.2f;frost.Duration=.2f;frost.Lavish=i%2==1;
            }
            var line=L(s.Streak($"Rime line {side}",home+new Vector3(-half,side*.2f,1),home+new Vector3(half,side*.2f,1),.5f,wine,.8f));
            line.StartAt=shut-.04f;line.FadeIn=.12f;
        }
        Brief(s.Light("Grind",new(0,0,.9f),half*2.2f,wine.Lerp(Colors.White,.3f),Surface.Starburst,.95f),shut-.02f,.36f,.3f);
        Brief(s.Floor("Clamp ring",new(0,0,.12f),half*2.6f,fel,Surface.Wave,.9f),shut,.55f,.15f);
        foreach(int m in c.Marks){
            var foe=F90Local(c.Centre,yaw,Places[m],size);
            float ch=F90Chest(m)/size;
            Brief(s.Light($"Caught {m}",foe+SZ*ch,2.3f,fel,Surface.Starburst,.9f),shut-.01f,.28f,.3f);
            var ring=s.Floor($"Wine rime {m}",foe+SZ*.11f,2.6f,wine,Surface.Wave,.8f);
            Brief(ring,shut,.5f,.3f);ring.Lavish=true;
            for(int k=0;k<2;k++){
                var needle=s.Limb($"Rime needle {m}/{k}",foe+new Vector3(.3f-.6f*k,0,ch-.1f),foe+new Vector3(.42f-.84f*k,0,ch+.34f),.14f,wine,Surface.Plasma,kind:Shape.Cone);
                needle.StartAt=shut+.02f+.03f*k;needle.GrowFrom=.2f;needle.Duration=.18f;needle.Lavish=k==1;
            }
        }
        s.Lasts(lasts);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.45f,5);
        Scatter(fx,c.Pal,Up*.4f,0,.8f,34);
        Quake(c,born+.1f,.07f,.45f);Quake(c,born+grind,.04f,.2f);
        return born+grind;
    }
}
