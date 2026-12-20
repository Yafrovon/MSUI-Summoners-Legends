using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Family moves for the Harvest Reaper (39), the Clockwork Walker (40) and the
// Granite Watcher (41). The reaper is rusted farm machinery, the walker a brass
// workshop machine and the watcher a walking vault of dressed granite. A Close
// cast cannot ride the running unit, so its prop is built beside the blow.
public partial class Valley
{
    static Sculptor[] Moves13Table()=>[
        new("kind:39:0","folding scythe",(v,c)=>v.F39ScytheSweep(c),.06f,CastMode.Close),
        new("kind:39:1:Pounce","toothed cog",(v,c)=>v.F39CogLeap(c),.11f,CastMode.Close),
        new("kind:39:1:Bash","steam piston fist",(v,c)=>v.F39PistonPunch(c),.12f,CastMode.Close),
        new("kind:39:1:Rip","hooked flywheel",(v,c)=>v.F39CuttingHook(c),.1f,CastMode.Close),
        new("kind:39:2:Execute","rising buzz saw",(v,c)=>v.F39Thresh(c),.22f,CastMode.Close),
        new("kind:40:0","piston ram",(v,c)=>v.F40PistonPunch(c),.06f,CastMode.Close),
        new("kind:40:1:Dig","auger drill",(v,c)=>v.F40Bore(c),.08f),
        new("kind:40:1:Bash","bench vice",(v,c)=>v.F40GearJam(c),.12f,CastMode.Close),
        new("kind:40:1:Volley","rocket rack",(v,c)=>v.F40RocketSalvo(c),.12f),
        new("kind:40:2:Meteor","boiler engine",(v,c)=>v.F40Overload(c),.26f),
        new("kind:41:0","ashlar block",(v,c)=>v.F41AshlarPunch(c),.07f,CastMode.Close),
        new("kind:41:1:Dig","boundary pillar",(v,c)=>v.F41PlantedPillar(c),.08f),
        new("kind:41:1:Mark","lidded watch-stone",(v,c)=>v.F41StoneGlare(c),.09f),
        new("kind:41:2:Prison","chained sarcophagus",(v,c)=>v.F41StoneCoffin(c),.2f)];

    // A world point in the axes of a stage that stands at origin, turned by yaw.
    static Vector3 F39Local(Vector3 origin,float yaw,Vector3 world,float scale=1)
    {
        var g=new Basis(Vector3.Up,-yaw)*(world-origin)/scale;
        return new(g.X,-g.Z,g.Y);
    }
    // The reverse: a point in an unscaled stage's axes as a world point.
    static Vector3 F39World(Vector3 origin,float yaw,Vector3 local)=>
        origin+new Basis(Vector3.Up,yaw)*new Vector3(local.X,local.Z,-local.Y);
    // Ends a part at a stage second of its own, under a quick fade.
    static Piece F39Until(Piece p,float end)
    {
        p.Duration=Math.Max(.05f,end-p.StartAt);p.EndAtDuration=true;p.FadeOut=p.Blend==Blend.Solid?.08f:.15f;
        return p;
    }
    // Degrees to turn a carrier about the up axis so its forward runs from one point to another.
    static float F39Yaw(Vector3 start,Vector3 end)=>Mathf.RadToDeg(MathF.Atan2(end.Y-start.Y,end.X-start.X));
    // A frame whose forward axis follows a direction of travel.
    static Basis F39Look(Vector3 d)
    {
        var x=d.Normalized();
        var y=SZ.Cross(x);
        y=y.LengthSquared()<.0001f?SY:y.Normalized();
        return new Basis(x,y,x.Cross(y));
    }
    float F39Tall(int id)=>Math.Clamp(bodies.GetValueOrDefault(id,1.8f),1.2f,2.4f);

    // ── Harvest Reaper · Scythe Sweep · folding scythe ───────────────────────
    // A long scythe unfolds on two hinges beside the blow, sweeps once through
    // the target and folds away in a puff of chaff.
    float F39ScytheSweep(Casting c)
    {
        Color light=c.Light;
        Color rust=Rgb(.72f,.36f,.14f),steel=Rgb(.4f,.5f,.66f),wheat=Rgb(.85f,.68f,.3f);
        float hit=c.Contact;
        const float lead=.34f,gone=lead+.3f;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            var s=c.Stage(hit-lead,Places[m],Heading(dir));
            s.Floor("Stain",new(0,0,.05f),2.4f,Rgb(.03f,.02f,.02f),Surface.Veil,.5f).Blend=Blend.Alpha;
            var pivot=new Vector3(-1.1f,.8f,1.2f);
            // The whole arm turns about the shoulder. At about -36 degrees it points at the target.
            var sweep=s.Hub("Sweep",pivot);
            sweep.Hinge=SZ;sweep.Turn.AddRange([(0,75),(lead-.07f,75),(lead+.06f,-115),(gone,-125)]);
            Piece R(Piece part)=>F39Until(On(part,sweep),gone);
            R(s.Ovoid("Socket",pivot,SZ,.34f,.34f,rust,Surface.Bronze));
            R(s.Limb("Snath",pivot,pivot+SX*.72f,.13f,rust,Surface.Bronze));
            var elbowAt=pivot+SX*.72f;
            var elbow=On(s.Hub("Elbow",elbowAt),sweep);
            elbow.Hinge=SZ;elbow.Turn.AddRange([(0,165),(.04f,165),(.2f,0),(lead+.1f,0),(lead+.26f,165)]);
            Piece E(Piece part)=>F39Until(On(part,elbow),gone);
            E(s.Ovoid("Knuckle",elbowAt,SZ,.22f,.22f,wheat,Surface.Bronze));
            E(s.Limb("Reach",elbowAt,elbowAt+SX*.72f,.11f,rust,Surface.Bronze));
            var tipAt=elbowAt+SX*.72f;
            var wrist=On(s.Hub("Wrist",tipAt),elbow);
            wrist.Hinge=SZ;wrist.Turn.AddRange([(0,-160),(.1f,-160),(.24f,0),(lead+.1f,0),(lead+.24f,-160)]);
            Piece B(Piece part)=>F39Until(On(part,wrist),gone);
            Vector3 heel=tipAt+new Vector3(-.05f,.1f,0),point=tipAt+new Vector3(.2f,-1,-.14f);
            B(s.Ovoid("Rivet",tipAt,SZ,.2f,.2f,wheat,Surface.Bronze));
            B(s.Limb("Blade",heel,point,.44f,steel,Surface.Runestone,kind:Shape.FacetedBlade));
            B(s.Streak("Edge",heel,point,.3f,light,.6f));
            Brief(s.Streak("Slash",new(-.5f,1.1f,1.15f),new(.3f,-1.1f,1.05f),1.1f,light,.9f),lead-.03f,.22f,.4f);
            Brief(s.Light("Cut",new(0,0,1.1f),2,light,Surface.Starburst,.9f),lead-.02f,.2f,.3f);
            Brief(s.Floor("Swath",new(0,0,.08f),2.6f,c.Main,Surface.Wave,.8f),lead,.4f,.3f);
            var fold=pivot+new Vector3(.3f,-.3f,0);
            for(int i=0;i<5;i++){
                float spread=i*1.3f+.4f;
                var chaff=s.Add($"Chaff {i}",Shape.Rect,default,.16f,.07f,wheat,Surface.Plain,new(i*50,30,i*70),.9f);
                Arc(chaff,fold,fold+new Vector3(.9f*MathF.Cos(spread),.9f*MathF.Sin(spread),-.7f),.5f,6);
                Brief(chaff,lead+.2f+.02f*i,.4f);chaff.SwingDegrees=300;chaff.Lavish=i>2;
            }
            var puff=s.Light("Chaff puff",fold,1.3f,wheat,Surface.Smoke,.5f);
            Brief(puff,lead+.22f,.45f,.5f);puff.Travel=SZ*.4f;
            s.Lasts(lead+.7f);
        }
        return hit;
    }

    // ── Harvest Reaper · Cog Leap · toothed cog ──────────────────────────────
    // A big cog spins up on edge beside the lane, leaps as the reaper strikes,
    // lands flat on the target and pins it, then rolls off throwing sparks.
    float F39CogLeap(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rust=Rgb(.72f,.36f,.14f),teal=Rgb(.2f,.55f,.5f),brass=Rgb(.8f,.62f,.25f);
        float hit=c.Contact;
        const float lead=.7f,rad=.75f,free=lead+.3f,gone=lead+.8f;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            var s=c.Stage(hit-lead,Places[m],Heading(dir));
            s.Floor("Stain",new(0,0,.05f),2.8f,Rgb(.03f,.02f,.02f),Surface.Veil,.55f).Blend=Blend.Alpha;
            Vector3 stand=new(-2.3f,1.15f,rad),pin=new(0,0,F39Tall(m)+.1f),off=new(1.1f,-.9f,rad),away=new(3.1f,-2.5f,rad);
            var leap=s.Hub("Leap",stand);
            leap.Path.AddRange([stand,stand]);leap.PathAt.AddRange([0,.3f]);
            for(int k=1;k<=6;k++){
                float u=k/6f;
                leap.Path.Add(stand.Lerp(pin,u)+SZ*(4*u*(1-u)*1.5f));leap.PathAt.Add(.3f+(lead-.3f)*u);
            }
            leap.Path.AddRange([pin,off,away]);leap.PathAt.AddRange([lead+.25f,lead+.42f,gone]);
            // Upright on its edge at rest. A quarter turn about the lane lays it flat for the pin.
            leap.Hinge=SX;leap.Turn.AddRange([(0,0),(.34f,0),(lead-.04f,90),(lead+.25f,90),(lead+.4f,0)]);
            leap.GrowFrom=.3f;leap.Duration=.22f;
            var spin=On(s.Hub("Spin",stand),leap);
            spin.Animate=(wheel,time)=>{
                float turning=Math.Min(time,lead);
                wheel.Node.Basis=new Basis(SY,16*turning*turning+(time>free?9*(time-free):0));
            };
            Piece G(Piece part)=>F39Until(On(part,spin),gone);
            var rim=G(s.Add("Rim",Shape.Torus,stand,rad*2-.3f,rad*2-.3f,rust,Surface.Bronze,new(90,0,0)));
            rim.Thickness=.2f;rim.Segments=20;
            G(s.Add("Boss",Shape.Cylinder,stand,.42f,.3f,teal,Surface.Bronze,new(90,0,0)));
            for(int i=0;i<3;i++){
                float ang=i*MathF.PI/3;
                var arm=new Vector3(MathF.Cos(ang),0,MathF.Sin(ang))*.58f;
                G(s.Limb($"Spoke {i}",stand-arm,stand+arm,.1f,teal,Surface.Bronze));
            }
            for(int i=0;i<10;i++){
                float ang=i*MathF.Tau/10;
                var tooth=G(s.Add($"Tooth {i}",Shape.BevelBlock,stand+new Vector3(MathF.Cos(ang),0,MathF.Sin(ang))*.76f,.26f,.2f,brass,
                    Surface.Bronze,new(0,-Mathf.RadToDeg(ang),0)));
                tooth.Lavish=i%2==1;
            }
            Brief(s.Floor("Scuff",stand with{Z=.06f},1.8f,main,Surface.Wave,.7f),.02f,.35f,.3f);
            var grind=s.Light("Grind",stand with{Z=.15f},.7f,light,Surface.Spark,.8f);
            Brief(grind,.05f,.28f);grind.Sparks=(brass,30,2,1.2f);
            Brief(s.Floor("Pin ring",new(0,0,.1f),3,main,Surface.Wave,.85f),lead,.45f,.2f);
            Brief(s.Light("Clang",pin,2.6f,light,Surface.Starburst,.95f),lead-.02f,.24f,.3f);
            var trail=On(s.Light("Roll sparks",stand-SZ*(rad-.1f),.8f,light,Surface.Spark,.8f),leap);
            trail.StartAt=free+.1f;trail.Sparks=(brass,40,2.5f,1.3f);F39Until(trail,gone);
            var dust=s.Light("Dust",new(0,0,.4f),1.8f,Rgb(.5f,.45f,.42f),Surface.Smoke,.45f);
            Brief(dust,lead,.6f,.5f);dust.Travel=SZ*.6f;dust.Lavish=true;
            s.Lasts(lead+.85f);
        }
        return hit;
    }

    // ── Harvest Reaper · Piston Punch · steam piston fist ────────────────────
    // A steam cylinder forms beside the reaper's arm and a ram rod with a blocky
    // fist shoots out of it into the target. Both valves puff and the rod draws back.
    float F39PistonPunch(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color steel=Rgb(.36f,.46f,.62f),brass=Rgb(.78f,.6f,.25f),red=Rgb(.8f,.12f,.1f),steam=Rgb(.75f,.78f,.8f);
        float hit=c.Contact;
        const float lead=.5f,gone=lead+.5f;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            var s=c.Stage(hit-lead,Places[m],Heading(dir));
            s.Floor("Stain",new(0,0,.05f),2.6f,Rgb(.03f,.02f,.02f),Surface.Veil,.55f).Blend=Blend.Alpha;
            Vector3 p0=new(-2.25f,.85f,1.15f),aim=new(-.1f,.1f,1.1f);
            float travel=(aim-p0).Length()-1.55f;
            var arm=s.Hub("Arm",p0);
            arm.Facing=Facing.Custom;arm.Euler=new(0,0,F39Yaw(p0,aim));
            arm.GrowFrom=.3f;arm.Duration=.16f;
            Piece A(Piece part)=>F39Until(On(part,arm),gone);
            var barrel=A(s.Limb("Cylinder",p0,p0+SX*1.05f,.56f,steel,Surface.Bronze));
            barrel.Segments=18;
            for(int i=0;i<2;i++){
                var collar=A(s.Add($"Collar {i}",Shape.Torus,p0+SX*(.08f+.9f*i),.62f,.62f,brass,Surface.Bronze,Aim(SX)));
                collar.Thickness=.16f;
                var stem=p0+new Vector3(.28f+.5f*i,0,.26f);
                A(s.Limb($"Valve {i}",stem,stem+SZ*.24f,.12f,brass,Surface.Bronze));
                var wheel=A(s.Add($"Valve wheel {i}",Shape.Torus,stem+SZ*.28f,.28f,.28f,red,Surface.Bronze));
                wheel.Thickness=.3f;wheel.Segments=12;
                var puff=On(s.Light($"Steam {i}",stem+SZ*.4f,1.1f,steam,Surface.Smoke,.5f),arm);
                Brief(puff,lead+.03f*i,.5f,.4f);puff.Travel=SZ*.7f;puff.Lavish=i==1;
            }
            // The rod and its fist ride one carrier along the cylinder's own axis.
            var ram=On(s.Hub("Ram",p0),arm);
            ram.Path.AddRange([p0,p0,p0+SX*travel,p0+SX*(travel-.04f),p0+SX*.1f,p0]);
            ram.PathAt.AddRange([0,lead-.07f,lead,lead+.08f,lead+.32f,lead+.42f]);
            Piece F(Piece part)=>F39Until(On(part,ram),gone);
            F(s.Limb("Rod",p0+SX*.2f,p0+SX*1.15f,.16f,brass,Surface.Bronze));
            F(s.Add("Wrist band",Shape.BevelBlock,p0+SX*1.1f,.12f,.5f,red,Surface.Bronze));
            F(s.Add("Fist",Shape.BevelBlock,p0+SX*1.33f,.44f,.46f,steel,Surface.Bronze));
            for(int k=-1;k<=1;k+=2)
                F(s.Ovoid($"Knuckle {k}",p0+new Vector3(1.55f,k*.12f,.05f),SX,.2f,.14f,brass,Surface.Bronze));
            Brief(s.Light("Punch",aim,2.6f,light,Surface.Starburst,.95f),lead-.02f,.24f,.3f);
            Brief(s.Floor("Shock",new(0,0,.1f),3,main,Surface.Wave,.85f),lead,.45f,.2f);
            Brief(s.Streak("Drive",p0.Lerp(aim,.3f),aim,.5f,light,.7f),lead-.06f,.16f,.5f).Lavish=true;
            s.Lasts(lead+.6f);
        }
        return hit;
    }

    // ── Harvest Reaper · Cutting Hook · hooked flywheel ──────────────────────
    // Dark only. A black flywheel with two hooks spins beside the wrist. The first
    // hook catches and drags, the wheel reverses and the second rakes back.
    float F39CuttingHook(Casting c)
    {
        c.Tone=null;
        Color obsidian=Rgb(.09f,.08f,.11f),wine=Rgb(.45f,.06f,.14f),fel=Rgb(.45f,1,.3f);
        float hit=c.Contact;
        const float lead=.5f,second=.22f,gone=lead+.62f;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            var s=c.Stage(hit-lead,Places[m],Heading(dir));
            s.Floor("Oil stain",new(0,0,.05f),2.6f,Rgb(.02f,.02f,.03f),Surface.Veil,.7f).Blend=Blend.Alpha;
            var axle=new Vector3(-.95f,.12f,1.15f);
            var mount=s.Hub("Mount",axle);
            mount.GrowFrom=.3f;mount.Duration=.15f;
            var wheel=On(s.Hub("Wheel",axle),mount);
            // Two turns up to the catch, a slow drag, a hard reverse of half a turn for the second hook, then it runs down.
            wheel.Animate=(disc,time)=>{
                float swing=time<lead?MathF.Tau*2*(time/lead)*(time/lead):
                    time<lead+.1f?MathF.Tau*2+.5f*(time-lead)/.1f:
                    time<lead+second?MathF.Tau*2+.5f-(MathF.PI+.5f)*Mathf.SmoothStep(0,1,(time-lead-.1f)/(second-.1f)):
                    MathF.PI*3-.5f*Math.Min(1,(time-lead-second)/.25f);
                disc.Node.Basis=new Basis(SY,swing);
            };
            Piece H(Piece part)=>F39Until(On(part,wheel),gone);
            var rim=H(s.Add("Rim",Shape.Torus,axle,1.1f,1.1f,obsidian,Surface.Runestone,new(90,0,0)));
            rim.Thickness=.2f;rim.Segments=20;
            H(s.Add("Boss",Shape.Cylinder,axle,.34f,.3f,wine,Surface.Bronze,new(90,0,0)));
            var cuff=H(s.Add("Cuff",Shape.Torus,axle+SY*.24f,.5f,.5f,obsidian,Surface.Runestone,new(90,0,0)));
            cuff.Thickness=.3f;
            for(int i=0;i<3;i++){
                float ang=i*MathF.PI/3+.5f;
                var arm=new Vector3(MathF.Cos(ang),0,MathF.Sin(ang))*.5f;
                H(s.Limb($"Spoke {i}",axle-arm,axle+arm,.09f,wine,Surface.Bronze));
            }
            // Each hook curves the way it will be travelling when it meets the target.
            for(int k=0;k<2;k++){
                float side=k==0?1:-1;
                Vector3 P(float x,float z)=>axle+new Vector3(side*x,0,z);
                H(s.Limb($"Shank {k}",P(.5f,0),P(.78f,-.1f),.17f,wine,Surface.Bronze));
                H(s.Limb($"Bend {k}",P(.78f,-.1f),P(.92f,-.32f),.15f,obsidian,Surface.Runestone));
                H(s.Limb($"Barb {k}",P(.92f,-.32f),P(.88f,-.6f),.14f,obsidian,Surface.Runestone,kind:Shape.Cone));
                H(s.Light($"Barb glint {k}",P(.88f,-.6f),.4f,fel,Surface.Spark,.9f)).Lavish=k==1;
            }
            Brief(s.Streak("Catch",new(-.2f,.1f,1.75f),new(.1f,.1f,.6f),.5f,fel,.9f),lead-.02f,.22f,.5f);
            Brief(s.Streak("Rake back",new(.1f,-.05f,.5f),new(-.15f,-.05f,1.8f),.5f,fel,.9f),lead+second-.02f,.22f,.5f);
            Brief(s.Light("Bite",new(0,0,1.1f),2.4f,fel,Surface.Starburst,.9f),lead-.02f,.22f,.3f);
            Brief(s.Light("Second bite",new(0,0,1.2f),2,fel,Surface.Starburst,.85f),lead+second-.02f,.2f,.3f);
            Brief(s.Floor("Drag ring",new(0,0,.1f),2.8f,wine,Surface.Wave,.85f),lead,.4f,.2f);
            Brief(s.Floor("Rake ring",new(0,0,.12f),2.4f,wine,Surface.Wave,.7f),lead+second,.35f,.2f).Lavish=true;
            for(int i=0;i<6;i++){
                var start=new Vector3(-.25f+.1f*i,.12f*(i%3-1),1.1f-.08f*(i%2));
                var drop=s.Ovoid($"Oil {i}",start,SZ,.09f,.17f,fel,Surface.Plasma,.9f);
                Brief(drop,lead+(i<3?.03f:second+.03f)+.04f*(i%3),.34f);drop.Travel=-SZ*(start.Z-.08f);drop.Lavish=i%2==1;
            }
            for(int i=0;i<2;i++)
                Brief(s.Floor($"Splat {i}",new(-.15f+.25f*i,.1f-.2f*i,.07f),.8f,fel,Surface.Stud,.7f),lead+.3f+second*i,.5f,.4f);
            s.Lasts(lead+.75f);
        }
        Quake(c,hit+second,.05f,.15f);
        return hit;
    }

    // ── Harvest Reaper · Thresh · rising buzz saw ────────────────────────────
    // A slotted saw bench breaks up through the floor under the target. A great
    // circular blade spins up through the slot, throws sparks and chaff and
    // splits the floor before it drops back.
    float F39Thresh(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color steel=Rgb(.4f,.5f,.66f),bright=Rgb(.56f,.64f,.78f),yellow=Rgb(.9f,.75f,.12f),red=Rgb(.9f,.2f,.1f),wheat=Rgb(.85f,.68f,.3f);
        float hit=c.Contact;
        const float lead=.85f;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            var s=c.Stage(hit-lead,Places[m],Heading(dir));
            Ground(s,Vector3.Zero,3.4f,main,light,false,lead+1.1f);
            var rise=K9Rise(s,"Bench",Vector3.Zero,1.3f,.05f,.26f,lead+.62f,.35f);
            Piece R(Piece part)=>On(part,rise);
            for(int side=-1;side<=1;side+=2){
                R(s.Add($"Table {side}",Shape.BevelBlock,new(0,side*.5f,.24f),2.8f,.48f,steel,Surface.Bronze));
                R(s.Add($"Fence {side}",Shape.BevelBlock,new(0,side*.82f,.56f),2.8f,.16f,yellow,Surface.Plank));
                R(s.Add($"Brace {side}",Shape.BevelBlock,new(side*1.3f,0,.2f),1.5f,.3f,steel,Surface.Bronze,new(0,0,90)));
            }
            // The blade rides up through the slot on its arbor and spins about the axle across the lane.
            var arbor=new Vector3(0,0,.1f);
            var saw=s.Hub("Saw",arbor);
            saw.Path.AddRange([new(0,0,-1.6f),new(0,0,-1.6f),new(0,0,.75f),new(0,0,.85f),new(0,0,-1.75f)]);
            saw.PathAt.AddRange([0,.34f,lead-.02f,lead+.3f,lead+.62f]);
            var whirl=On(s.Hub("Whirl",arbor),saw);
            whirl.SpinDegreesPerSecond=1100;
            Piece W2(Piece part)=>On(part,whirl);
            var blade=W2(s.Add("Blade",Shape.Cylinder,arbor,2.5f,.06f,steel,Surface.Bronze,new(90,0,0)));
            blade.Segments=28;
            for(int k=-1;k<=1;k+=2)
                W2(s.Add($"Flange {k}",Shape.Cylinder,arbor+SY*(k*.07f),.6f,.1f,red,Surface.Bronze,new(90,0,0)));
            var warn=W2(s.Add("Warning ring",Shape.Torus,arbor,1.7f,1.7f,yellow,Surface.Bronze,new(90,0,0)));
            warn.Thickness=.05f;warn.Segments=24;
            for(int i=0;i<14;i++){
                float ang=i*MathF.Tau/14;
                Vector3 radial=new(MathF.Cos(ang),0,MathF.Sin(ang)),tangent=new(-MathF.Sin(ang),0,MathF.Cos(ang));
                var tooth=W2(s.Limb($"Tooth {i}",arbor+radial*1.22f,arbor+radial*1.36f+tangent*.24f,.16f,bright,Surface.Runestone,kind:Shape.Cone));
                tooth.Segments=6;tooth.Lavish=i%2==1;
            }
            var spray=s.Light("Spray",new(.2f,0,.6f),1.2f,red,Surface.Spark,.9f);
            spray.StartAt=.38f;spray.Sparks=(light,70,3.5f,1.5f);F39Until(spray,lead+.5f);
            for(int i=0;i<8;i++){
                float spread=i*2.399963f,far=1.2f+.3f*(i%3);
                var chaff=s.Add($"Chaff {i}",Shape.Rect,default,.2f,.08f,wheat,Surface.Plain,new(i*40,30,i*80),.9f);
                Arc(chaff,new(.3f,0,.5f),new(.3f+far*MathF.Cos(spread),far*MathF.Sin(spread),.1f),1.1f+.3f*(i%3),8);
                Brief(chaff,.42f+.05f*i,.5f);chaff.SwingDegrees=360;chaff.Lavish=i%2==1;
            }
            Brief(s.Streak("Cleft",new(-2.6f,0,.2f),new(2.8f,0,.2f),1.2f,light,.9f),lead-.02f,.4f,.3f);
            Brief(s.Floor("Split",new(0,0,.1f),4.6f,light,Surface.Fracture,1),lead,.8f);
            Brief(s.Floor("Shock",new(0,0,.14f),5.2f,main,Surface.Wave,.9f),lead,.5f,.15f);
            Brief(s.Light("Kerf",new(0,0,1.2f),4.4f,light,Surface.Starburst,1),lead-.03f,.3f,.3f);
            var dust=s.Light("Sawdust",new(0,0,.8f),2.6f,wheat,Surface.Smoke,.45f);
            Brief(dust,lead+.05f,.8f,.5f);dust.Travel=SZ*.9f;dust.Lavish=true;
            s.Lasts(lead+1.1f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.45f,5);
        Scatter(fx,c.Pal,Up*.4f,0,.8f,36,true);
        Quake(c,hit-lead+.06f,.07f,.3f);
        return hit;
    }

    // ── Clockwork Walker · Piston Punch · piston ram ─────────────────────────
    // A brass cylinder snaps out beside the blow. Its rod drives into the target
    // and recoils with a puff of steam. A round dent ring is left on the floor.
    float F40PistonPunch(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color brass=Rgb(.8f,.62f,.25f),cobalt=Rgb(.15f,.3f,.75f),red=Rgb(.9f,.15f,.1f);
        float hit=c.Contact;
        const float lead=.3f,gone=lead+.34f;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            var s=c.Stage(hit-lead,Places[m],Heading(dir));
            Vector3 p0=new(-1.5f,.5f,1.1f),aim=new(-.1f,.05f,1.05f);
            float travel=(aim-p0).Length()-.9f;
            var arm=s.Hub("Arm",p0);
            arm.Facing=Facing.Custom;arm.Euler=new(0,0,F39Yaw(p0,aim));
            arm.GrowFrom=.3f;arm.Duration=.1f;
            Piece A(Piece part)=>F39Until(On(part,arm),gone);
            A(s.Limb("Barrel",p0,p0+SX*.75f,.4f,brass,Surface.Bronze));
            for(int i=0;i<2;i++){
                var band=A(s.Add($"Enamel band {i}",Shape.Torus,p0+SX*(.12f+.5f*i),.46f,.46f,cobalt,Surface.Bronze,Aim(SX)));
                band.Thickness=.2f;
            }
            var ram=On(s.Hub("Ram",p0),arm);
            ram.Path.AddRange([p0,p0,p0+SX*travel,p0+SX*(travel-.05f),p0]);
            ram.PathAt.AddRange([0,lead-.06f,lead,lead+.07f,lead+.3f]);
            F39Until(On(s.Limb("Rod",p0+SX*.1f,p0+SX*.8f,.14f,brass,Surface.Bronze),ram),gone);
            F39Until(On(s.Ovoid("Ram head",p0+SX*.82f,SX,.28f,.2f,red,Surface.Bronze),ram),gone);
            var puff=On(s.Light("Steam",p0+new Vector3(.7f,0,.25f),1,Rgb(.75f,.78f,.8f),Surface.Smoke,.5f),arm);
            Brief(puff,lead+.04f,.4f,.4f);puff.Travel=SZ*.5f;
            var dent=s.Floor("Dent",new(0,0,.07f),1.6f,Rgb(.05f,.04f,.04f),Surface.Corona,.75f);
            dent.Blend=Blend.Alpha;dent.StartAt=lead;dent.FadeIn=.05f;
            Brief(s.Floor("Dent ring",new(0,0,.09f),2.2f,main,Surface.Wave,.85f),lead,.35f,.3f);
            Brief(s.Light("Ram",aim,2,light,Surface.Starburst,.9f),lead-.02f,.2f,.3f);
            s.Lasts(lead+.65f);
        }
        return hit;
    }

    // ── Clockwork Walker · Bore · auger drill ────────────────────────────────
    // A bronze auger on a tripod drops in front of the walker, spins up and bores
    // into the floor, throwing grit at the enemy. Its whine sends a ring under
    // every foe and the auger sinks down its own hole.
    float F40Bore(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bronze=Rgb(.7f,.48f,.2f),teal=Rgb(.12f,.45f,.45f),orange=Rgb(1,.55f,.15f),grit=Rgb(.5f,.44f,.38f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),bore=hit-born;
        c.Beats(born+.4f,hit-.3f,hit+.1f,hit+1);
        var dir=K9Dir(c);
        float yaw=Heading(dir);
        var seat=K9Open(c.Source+dir*1.9f,1.1f,dir);
        var s=c.Stage(born,seat,yaw);
        Ground(s,Vector3.Zero,2.4f,main,light,false,bore+1);
        var rig=s.Hub("Rig",Vector3.Zero);
        rig.Path.AddRange([SZ*4.5f,Vector3.Zero,Vector3.Zero,-SZ*3.2f]);
        rig.PathAt.AddRange([0,.2f,bore+.45f,bore+.8f]);
        Piece R(Piece part)=>On(part,rig);
        var head=new Vector3(0,0,2.05f);
        for(int i=0;i<3;i++){
            float ang=i*MathF.Tau/3+.5f;
            var foot=new Vector3(.95f*MathF.Cos(ang),.95f*MathF.Sin(ang),0);
            R(s.Limb($"Leg {i}",head,foot,.14f,bronze,Surface.Bronze));
            R(s.Ovoid($"Foot {i}",foot+SZ*.06f,SZ,.32f,.14f,teal,Surface.Bronze));
        }
        R(s.Add("Motor",Shape.BevelBlock,head+SZ*.22f,.62f,.5f,teal,Surface.Bronze));
        var collar=R(s.Add("Collar",Shape.Torus,head,.5f,.5f,bronze,Surface.Bronze));
        collar.Thickness=.3f;
        // The screw turns about the upright and feeds half a unit into the floor.
        var drill=R(s.Hub("Drill",Vector3.Zero));
        drill.Path.AddRange([Vector3.Zero,Vector3.Zero,-SZ*.55f]);drill.PathAt.AddRange([0,bore-.3f,bore+.1f]);
        drill.Animate=(screw,time)=>{
            float turning=Math.Max(0,time-.25f);
            screw.Node.Basis=new Basis(SZ,Math.Min(turning*turning*30,turning*26));
        };
        Piece D(Piece part)=>On(part,drill);
        D(s.Limb("Shaft",new(0,0,2),new(0,0,.4f),.16f,bronze,Surface.Bronze));
        for(int i=0;i<5;i++){
            var flight=D(s.Add($"Flight {i}",Shape.Torus,new(0,0,.55f+.28f*i),.66f-.05f*i,.66f-.05f*i,i%2==0?bronze:bronze*.8f,Surface.Bronze,new(14,0,i*72)));
            flight.Thickness=.22f;flight.StartAt=.03f*i;
        }
        D(s.Limb("Bit",new(0,0,.45f),new(0,0,-.15f),.5f,bronze*.8f,Surface.Bronze,kind:Shape.Cone)).Segments=8;
        var heat=D(s.Light("Bit heat",new(0,0,.12f),1,orange,Surface.Spark,.9f));
        heat.StartAt=bore-.32f;heat.Sparks=(orange,36,2.4f,1.2f);
        for(int i=0;i<3;i++){
            float ang=i*MathF.Tau/3+.5f;
            var dust=s.Light($"Landing dust {i}",new(.9f*MathF.Cos(ang),.9f*MathF.Sin(ang),.3f),1.4f,Rgb(.5f,.45f,.42f),Surface.Smoke,.45f);
            Brief(dust,.2f+.02f*i,.6f,.5f);dust.Travel=SZ*.6f;dust.Lavish=i>0;
        }
        var far=F39Local(seat,yaw,c.Centre);
        var tail=s.Streak("Grit tail",new(.2f,0,.25f),new Vector3(far.X*.8f,far.Y*.8f,.5f),.9f,grit,.6f);
        Brief(tail,bore-.3f,.42f,.6f);tail.FlashEvery=.09f;tail.FlashOn=.06f;
        for(int i=0;i<8;i++){
            float reach=.45f+.07f*i,lane=.5f*(i%3-1);
            var chip=s.Add($"Grit {i}",Shape.BevelBlock,default,.13f,.1f,i%3==0?orange:grit,Surface.Runestone,new(i*40,20,i*70));
            Arc(chip,new(.2f,0,.2f),new Vector3(far.X*reach-lane*.2f,far.Y*reach+lane,.1f),1+.25f*(i%3),8);
            Brief(chip,bore-.28f+.03f*i,.4f);chip.SwingDegrees=300;chip.Lavish=i%2==1;
        }
        Brief(s.Floor("Whine",new(0,0,.1f),7,main,Surface.Wave,.8f),bore-.05f,.5f,.1f);
        Brief(s.Floor("Second whine",new(0,0,.12f),5,light,Surface.Wave,.6f),bore+.08f,.5f,.1f).Lavish=true;
        s.Lasts(bore+1);
        foreach(int m in c.Marks){
            var ring=c.Stage(hit,Places[m]);
            Brief(ring.Floor("Taunt ring",new(0,0,.09f),2.6f,light,Surface.Wave,.85f),0,.5f,.3f);
            var held=ring.Floor("Drawn",new(0,0,.07f),2.2f,main,Surface.Corona,.7f);
            Brief(held,.05f,.8f,.6f);held.SpinDegreesPerSecond=-90;
            Brief(ring.Light("Rattle",new(0,0,1),1.8f,light,Surface.Starburst,.7f),0,.22f,.4f).Lavish=true;
            ring.Lasts(.9f);
        }
        Quake(c,born+.2f,.05f,.2f);Quake(c,hit-.3f,.04f,.4f);
        return hit-.3f;
    }

    // ── Clockwork Walker · Gear Jam · bench vice ─────────────────────────────
    // A steel vice rises around the target with a turning cog between its upper
    // pads. The screw handle spins, the jaws clamp and the cog stops dead in a
    // spray of broken teeth.
    float F40GearJam(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color gun=Rgb(.26f,.32f,.44f),brass=Rgb(.8f,.62f,.25f),red=Rgb(.8f,.12f,.1f);
        float hit=c.Contact;
        const float lead=.6f;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            float tall=F39Tall(m),cogZ=tall+.55f,high=tall+1.1f;
            var s=c.Stage(hit-lead,Places[m],Heading(dir));
            Ground(s,Vector3.Zero,2.8f,main,light,false,lead+.95f);
            var rise=K9Rise(s,"Vice",Vector3.Zero,high+.5f,.02f,.24f,lead+.5f,.3f);
            Piece R(Piece part)=>On(part,rise);
            R(s.Add("Bed",Shape.BevelBlock,new(0,.5f,.16f),3,.36f,gun,Surface.Bronze,new(0,0,90)));
            R(s.Add("Anvil jaw",Shape.BevelBlock,new(0,-.86f,high*.5f),high,.44f,gun,Surface.Bronze,new(0,90,0)));
            R(s.Add("Anvil pad",Shape.BevelBlock,new(0,-.39f,cogZ),.5f,.3f,brass,Surface.Bronze,new(0,0,90)));
            R(s.Add("Nut",Shape.BevelBlock,new(0,1.85f,.75f),.4f,.5f,gun,Surface.Bronze,new(0,0,90)));
            // The screw jaw closes across the lane, carrying its pad, screw and handle.
            var slide=R(s.Hub("Slide",Vector3.Zero));
            slide.Path.AddRange([SY*.65f,SY*.65f,Vector3.Zero,SY*.03f,Vector3.Zero]);
            slide.PathAt.AddRange([0,.26f,lead,lead+.05f,lead+.1f]);
            Piece J(Piece part)=>On(part,slide);
            J(s.Add("Screw jaw",Shape.BevelBlock,new(0,.86f,high*.5f),high,.44f,gun,Surface.Bronze,new(0,90,0)));
            J(s.Add("Screw pad",Shape.BevelBlock,new(0,.39f,cogZ),.5f,.3f,brass,Surface.Bronze,new(0,0,90)));
            J(s.Limb("Screw",new(0,1.05f,.75f),new(0,2.3f,.75f),.16f,brass,Surface.Bronze));
            var grip=new Vector3(0,2.3f,.75f);
            var handle=J(s.Hub("Handle",grip));
            handle.Animate=(bar,time)=>bar.Node.Basis=new Basis(SY,-18*Math.Clamp(time-.24f,0,lead-.24f));
            On(s.Limb("Bar",grip-SZ*.45f,grip+SZ*.45f,.1f,red,Surface.Bronze),handle);
            for(int k=-1;k<=1;k+=2)
                On(s.Ovoid($"Knob {k}",grip+SZ*(k*.48f),SZ,.2f,.2f,red,Surface.Bronze),handle);
            // The cog turns between the pads until they meet on it.
            var hubAt=new Vector3(0,0,cogZ);
            var cog=R(s.Hub("Cog",hubAt));
            cog.Animate=(gear,time)=>gear.Node.Basis=new Basis(SY,14*Math.Min(time,lead));
            Piece K(Piece part)=>On(part,cog);
            var rim=K(s.Add("Cog rim",Shape.Torus,hubAt,.8f,.8f,brass,Surface.Bronze,new(90,0,0)));
            rim.Thickness=.24f;
            K(s.Add("Cog boss",Shape.Cylinder,hubAt,.26f,.22f,gun,Surface.Bronze,new(90,0,0)));
            for(int i=0;i<2;i++){
                float ang=i*MathF.PI/2+.4f;
                var arm=new Vector3(MathF.Cos(ang),0,MathF.Sin(ang))*.4f;
                K(s.Limb($"Cog spoke {i}",hubAt-arm,hubAt+arm,.08f,gun,Surface.Bronze));
            }
            for(int i=0;i<8;i++){
                float ang=i*MathF.Tau/8;
                var tooth=K(s.Add($"Cog tooth {i}",Shape.BevelBlock,hubAt+new Vector3(MathF.Cos(ang),0,MathF.Sin(ang))*.54f,.2f,.16f,brass,
                    Surface.Bronze,new(0,-Mathf.RadToDeg(ang),0)));
                // Half the teeth are the ones that break off.
                if(i%2==1){tooth.Lavish=i%4==3;F39Until(tooth,lead);}
            }
            for(int i=0;i<6;i++){
                float spread=i*MathF.Tau/6+.3f,far=1.1f+.3f*(i%3);
                var shard=s.Add($"Broken tooth {i}",Shape.BevelBlock,default,.2f,.16f,brass,Surface.Bronze,new(i*50,25,i*80));
                Arc(shard,hubAt,new(far*MathF.Cos(spread),far*MathF.Sin(spread),.1f),.9f+.3f*(i%3),8);
                Brief(shard,lead+.01f*i,.5f);shard.SwingDegrees=420;shard.Lavish=i%2==1;
            }
            var jam=s.Light("Jam",hubAt,1,light,Surface.Spark,.9f);
            Brief(jam,lead-.02f,.3f);jam.Sparks=(brass,50,3,1.3f);
            Brief(s.Light("Seize",hubAt,3,light,Surface.Starburst,.95f),lead-.02f,.24f,.3f);
            Brief(s.Light("Clamp",new(0,0,tall*.6f),2.2f,light,Surface.Starburst,.8f),lead,.2f,.3f).Lavish=true;
            Brief(s.Floor("Clamp ring",new(0,0,.12f),3.2f,main,Surface.Wave,.85f),lead,.45f,.2f);
            s.Lasts(lead+.95f);
        }
        Quake(c,hit-lead+.03f,.05f,.2f);
        return hit;
    }

    // ── Clockwork Walker · Rocket Salvo · rocket rack ────────────────────────
    // Dark only. A hinged rack of six obsidian rockets unfolds upstage of the
    // walker and tilts up. It fires two rippling volleys. Each rocket corkscrews
    // down on a foe and leaves a tarry scorch.
    float F40RocketSalvo(Casting c)
    {
        c.Tone=null;
        Color obsidian=Rgb(.09f,.08f,.11f),wine=Rgb(.45f,.06f,.14f),fel=Rgb(.45f,1,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1),land=hit-born;
        const float gap=.2f,flight=.4f,tilted=-40;
        c.Beats(born+.45f,hit-.42f,hit+gap+.1f,hit+1.15f);
        var dir=K9Dir(c);
        float yaw=Heading(dir);
        var seat=K9Open(c.Source+new Vector3(0,0,-1.9f)+dir*.5f,1.1f,new Vector3(0,0,-1));
        var s=c.Stage(born,seat,yaw);
        s.Floor("Stain",new(0,0,.05f),3,Rgb(.02f,.02f,.03f),Surface.Veil,.6f).Blend=Blend.Alpha;
        for(int side=-1;side<=1;side+=2)
            s.Add($"Skid {side}",Shape.BevelBlock,new(0,side*.6f,.12f),1.5f,.2f,obsidian,Surface.Runestone).FadeIn=.12f;
        s.Limb("Post",new(-.5f,0,.1f),new(-.5f,0,.42f),.3f,wine,Surface.Bronze).FadeIn=.12f;
        var pivot=new Vector3(-.5f,0,.42f);
        var tilt=s.Hub("Tilt",pivot);
        tilt.Hinge=SY;tilt.Turn.AddRange([(0,0),(.22f,0),(.45f,tilted),(land+gap+.35f,tilted),(land+gap+.6f,0)]);
        tilt.GrowFrom=.3f;tilt.Duration=.15f;
        // The outer three tubes lie folded over the inner three and swing open about the centre line.
        var wing=On(s.Hub("Wing",pivot),tilt);
        wing.Hinge=SX;wing.Turn.AddRange([(0,180),(.04f,180),(.24f,0)]);
        var leaves=new float[6];
        Array.Fill(leaves,land+gap+.2f);
        int count=c.Marks.Length;
        var air=c.Stage(born,Vector3.Zero);
        for(int v=0;v<2;v++)
        for(int k=0;k<count;k++){
            int tube=(v*3+k)%6;
            float launch=land-flight+v*gap+.03f*k;
            leaves[tube]=Math.Min(leaves[tube],launch);
            var muzzle=new Vector3(1.45f,-.75f+.3f*tube,0).Rotated(SY,Mathf.DegToRad(tilted));
            var mouth=W(F39World(seat,yaw,pivot+muzzle));
            var goal=W(Places[c.Marks[k]])+SZ*.5f;
            var course=goal-mouth;
            var across=course.Cross(SZ).Normalized();
            var over=across.Cross(course).Normalized();
            var path=new List<Vector3>();
            var times=new List<float>();
            for(int j=0;j<=12;j++){
                float u=j/12f,twist=u*MathF.Tau*2+k;
                path.Add(mouth.Lerp(goal,u)+SZ*(4*u*(1-u)*2.6f)+(across*MathF.Cos(twist)+over*MathF.Sin(twist))*(.4f*MathF.Sin(u*MathF.PI)));
                times.Add(flight*j/12f);
            }
            var rocket=air.Hub($"Rocket {v}/{k}",mouth);
            rocket.Path.AddRange(path);rocket.PathAt.AddRange(times);
            rocket.StartAt=launch;rocket.Duration=flight;rocket.EndAtDuration=true;
            rocket.Animate=(body,time)=>{
                int leg=Math.Clamp((int)(time/flight*12),0,11);
                body.Node.Basis=F39Look(path[leg+1]-path[leg]);
            };
            Piece K(Piece part){On(part,rocket);part.Duration=flight;part.EndAtDuration=true;part.FadeOut=0;return part;}
            K(air.Limb($"Casing {v}/{k}",mouth-SX*.3f,mouth+SX*.12f,.17f,obsidian,Surface.Runestone));
            K(air.Limb($"Nose {v}/{k}",mouth+SX*.12f,mouth+SX*.4f,.17f,wine,Surface.Bronze,kind:Shape.Cone));
            K(air.Streak($"Exhaust {v}/{k}",mouth-SX*1.3f,mouth-SX*.3f,.4f,fel,.9f));
            K(air.Light($"Flare {v}/{k}",mouth-SX*.35f,.7f,fel,Surface.Spark,.9f)).Lavish=true;
        }
        for(int i=0;i<6;i++){
            float y=-.75f+.3f*i;
            var carrier=i<3?tilt:wing;
            On(s.Limb($"Tube {i}",pivot+new Vector3(.05f,y,0),pivot+new Vector3(1.35f,y,0),.26f,obsidian,Surface.Runestone),carrier);
            var band=On(s.Add($"Tube band {i}",Shape.Torus,pivot+new Vector3(.35f,y,0),.3f,.3f,wine,Surface.Bronze,Aim(SX)),carrier);
            band.Thickness=.2f;band.Lavish=i%2==1;
            var nose=On(s.Limb($"Loaded {i}",pivot+new Vector3(1.3f,y,0),pivot+new Vector3(1.6f,y,0),.2f,wine,Surface.Bronze,kind:Shape.Cone),carrier);
            F39Until(nose,leaves[i]);nose.FadeOut=0;
        }
        for(int v=0;v<2;v++){
            var smoke=s.Light($"Backblast {v}",pivot+new Vector3(-.2f,0,.3f),2.2f,fel*.5f,Surface.Smoke,.5f);
            Brief(smoke,land-flight+v*gap,.5f,.4f);smoke.Travel=new Vector3(-.8f,0,.4f);smoke.Lavish=v==1;
        }
        s.Lasts(land+1.1f);
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            var tar=air.Floor($"Tar {m}",foot+SZ*.06f,2.6f,Rgb(.02f,.02f,.03f),Surface.Veil,.8f);
            tar.Blend=Blend.Alpha;tar.StartAt=land;tar.FadeIn=.06f;
            for(int v=0;v<2;v++)
                Brief(air.Light($"Blast {m}/{v}",foot+SZ*.8f,2.6f-.4f*v,fel,Surface.Starburst,.95f),land+v*gap-.02f,.24f,.3f);
            Brief(air.Floor($"Scorch {m}",foot+SZ*.08f,2.4f,fel,Surface.Fracture,.9f),land,.8f);
            Brief(air.Floor($"Ring {m}",foot+SZ*.1f,3.2f,wine,Surface.Wave,.8f),land+gap,.4f,.2f).Lavish=true;
            var soot=air.Light($"Soot {m}",foot+SZ*.7f,2,Rgb(.1f,.08f,.12f),Surface.Smoke,.55f);
            soot.Blend=Blend.Alpha;Brief(soot,land+.1f,.8f,.6f);soot.Travel=SZ*.9f;soot.Lavish=true;
        }
        air.Lasts(land+1.1f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.4f,4);
        Quake(c,hit+gap,.05f,.15f);
        return hit-.42f;
    }

    // ── Clockwork Walker · Overload · boiler engine ──────────────────────────
    // A riveted boiler rolls out among the enemy on its flywheels with its gauge
    // needle swinging into the red and its safety valve chattering. It bursts its
    // plates outward in one blast and leaves the cracked firebox smoking.
    float F40Overload(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color brass=Rgb(.78f,.58f,.22f),verd=Rgb(.3f,.62f,.5f),furnace=Rgb(1,.5f,.12f),iron=Rgb(.16f,.15f,.17f),red=Rgb(.9f,.15f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),burst=hit-born;
        const float run=3.4f,roll=.58f,rad=.55f;
        c.Beats(born+.62f,hit-.15f,hit+.15f,hit+1.3f);
        var dir=K9Dir(c);
        float yaw=Heading(dir);
        var seat=K9Open(c.Centre,1.2f,-dir);
        var s=c.Stage(born,seat,yaw);
        var cart=s.Hub("Cart",Vector3.Zero);
        for(int k=0;k<=8;k++){
            float u=k/8f;
            cart.Path.Add(-SX*(run*(1-u)*(1-u)));cart.PathAt.Add(roll*u);
        }
        cart.GrowFrom=.4f;cart.Duration=.2f;
        // It shudders harder as the pressure climbs.
        cart.Animate=(frame,time)=>{if(time>roll&&time<burst)frame.Node.Position+=SY*(.03f*MathF.Sin(time*80)*(time-roll)/(burst-roll));};
        Piece Shell(Piece part)=>F39Until(On(part,cart),burst+.02f);
        var drum=Shell(s.Limb("Drum",new(-.9f,0,1.15f),new(.9f,0,1.15f),1.25f,brass,Surface.Bronze));
        drum.Segments=20;
        for(int k=-1;k<=1;k+=2)
            Shell(s.Ovoid($"Dome {k}",new(k*.9f,0,1.15f),SX,1.25f,.5f,brass,Surface.Bronze));
        for(int i=0;i<3;i++){
            var band=Shell(s.Add($"Band {i}",Shape.Torus,new(-.6f+.6f*i,0,1.15f),1.32f,1.32f,verd,Surface.Bronze,Aim(SX)));
            band.Thickness=.07f;band.Segments=20;band.StartAt=.03f*i;
        }
        Shell(s.Limb("Stack",new(.55f,0,1.7f),new(.55f,0,2.6f),.32f,verd,Surface.Bronze));
        var crown=Shell(s.Add("Stack crown",Shape.Torus,new(.55f,0,2.6f),.44f,.44f,brass,Surface.Bronze));
        crown.Thickness=.25f;
        Shell(s.Limb("Valve",new(-.1f,0,1.72f),new(-.1f,0,2),.2f,brass,Surface.Bronze));
        var cap=Shell(s.Ovoid("Valve cap",new(-.1f,0,2.08f),SZ,.3f,.16f,red,Surface.Bronze));
        cap.Animate=(lid,time)=>{if(time>roll)lid.Node.Position+=SZ*(.06f*MathF.Abs(MathF.Sin(time*45)));};
        var hiss=On(s.Light("Hiss",new(-.1f,0,2.45f),.9f,Rgb(.8f,.82f,.85f),Surface.Smoke,.5f),cart);
        hiss.StartAt=roll;hiss.FlashEvery=.16f;hiss.FlashOn=.1f;F39Until(hiss,burst);
        // The dial lies back on top of the drum so it reads from either side.
        var facing=new Vector3(-.6f,0,.8f);
        var dial=new Vector3(-.6f,0,1.82f);
        Shell(s.Add("Gauge",Shape.Cylinder,dial,.52f,.08f,Rgb(.55f,.55f,.5f),Surface.Bronze,Aim(facing)));
        var needle=On(s.Hub("Needle",dial+facing*.07f),cart);
        needle.Hinge=facing;needle.Turn.AddRange([(0,-70),(roll,-55),(burst-.1f,80)]);
        F39Until(On(s.Limb("Needle arm",dial+facing*.07f,dial+facing*.07f+SY*.22f,.05f,red,Surface.Bronze),needle),burst+.02f);
        var alarm=On(s.Light("In the red",dial+facing*.2f,.8f,red,Surface.Spark,.9f),cart);
        alarm.StartAt=burst-.4f;alarm.FlashEvery=.12f;alarm.FlashOn=.07f;F39Until(alarm,burst);
        Shell(s.Limb("Axle",new(.25f,-.8f,rad),new(.25f,.8f,rad),.1f,iron,Surface.Bronze));
        for(int side=-1;side<=1;side+=2){
            var axis=new Vector3(.25f,side*.8f,rad);
            var wheel=On(s.Hub($"Flywheel {side}",axis),cart);
            wheel.Animate=(disc,time)=>{
                float u=Math.Clamp(time/roll,0,1);
                disc.Node.Basis=new Basis(SY,run*(1-(1-u)*(1-u))/rad);
            };
            Piece Wh(Piece part)=>F39Until(On(part,wheel),burst+.02f);
            var tyre=Wh(s.Add($"Tyre {side}",Shape.Torus,axis,rad*2-.14f,rad*2-.14f,iron,Surface.Bronze,new(90,0,0)));
            tyre.Thickness=.14f;tyre.Segments=20;
            Wh(s.Limb($"Spoke {side}/a",axis-SX*.46f,axis+SX*.46f,.08f,verd,Surface.Bronze));
            Wh(s.Limb($"Spoke {side}/b",axis-SZ*.46f,axis+SZ*.46f,.08f,verd,Surface.Bronze));
            Wh(s.Add($"Hubcap {side}",Shape.Cylinder,axis,.22f,.14f,brass,Surface.Bronze,new(90,0,0)));
        }
        // The firebox is what is left.
        var box=new Vector3(-.8f,0,.55f);
        On(s.Add("Firebox",Shape.BevelBlock,box,.9f,.8f,iron,Surface.Bronze),cart);
        var fire=On(s.Ovoid("Fire",box,SX,.95f,1,furnace,Surface.Plasma,.45f),cart);
        fire.UvScroll=new(.2f,.3f);
        var door=On(s.Light("Furnace glow",box,1.8f,furnace,Surface.Corona,.7f),cart);
        door.Sizes.AddRange([(0,.8f),(roll,1),(burst-.05f,1.5f),(burst+.2f,1)]);
        for(int i=0;i<2;i++){
            var crack=On(s.Streak($"Crack {i}",box+new Vector3(-.3f+.5f*i,0,.45f),box+new Vector3(.1f-.3f*i,0,-.35f),.3f,furnace,.9f),cart);
            crack.StartAt=burst;crack.FlashEvery=.21f;crack.FlashOn=.15f;crack.Lavish=i==1;
        }
        for(int i=0;i<4;i++){
            var smoke=s.Light($"Smoke {i}",box+SZ*.6f,1.8f+.3f*i,Rgb(.12f,.1f,.1f),Surface.Smoke,.6f);
            smoke.Blend=Blend.Alpha;Brief(smoke,burst+.1f+.22f*i,.8f,.5f);smoke.Travel=new Vector3(.3f,0,1.9f);smoke.Lavish=i%2==1;
        }
        for(int i=0;i<10;i++){
            float spread=i*2.399963f,far=2+.5f*(i%3);
            var plate=s.Add($"Plate {i}",Shape.BevelBlock,default,.55f,.3f,i%3==0?verd:brass,Surface.Bronze,new(i*36,20,i*77));
            Arc(plate,new(0,0,1.2f),new(far*MathF.Cos(spread),far*MathF.Sin(spread),.12f),1.6f+.4f*(i%3),8);
            Brief(plate,burst+.01f*(i%4),.6f+.05f*(i%3));plate.SwingDegrees=420;plate.Lavish=i%2==1;
        }
        float wide=c.Spread*2+1;
        var scorch=s.Floor("Scorch",new(0,0,.05f),wide,Rgb(.035f,.02f,.015f),Surface.Veil,.85f);
        scorch.Blend=Blend.Alpha;scorch.StartAt=burst;scorch.FadeIn=.06f;
        Brief(s.Floor("Cracked floor",new(0,0,.09f),wide+.5f,light,Surface.Fracture,1),burst,1);
        var ember=s.Floor("Scorched ring",new(0,0,.07f),wide*.8f,furnace*.6f,Surface.Corona,.7f);
        ember.StartAt=burst+.05f;ember.FadeIn=.1f;
        Brief(s.Floor("Blast ring",new(0,0,.14f),wide+3,main,Surface.Wave,.95f),burst,.6f,.1f);
        Brief(s.Floor("Second ring",new(0,0,.16f),wide+1.5f,light,Surface.Wave,.8f),burst+.14f,.6f,.1f).Lavish=true;
        Brief(s.Light("Burst",new(0,0,1.2f),9,Colors.White.Lerp(light,.4f),Surface.Starburst,1),burst-.02f,.42f,.3f);
        for(int i=0;i<3;i++){
            var steam=s.Light($"Steam {i}",new(0,0,1.4f+.9f*i),3.6f-.5f*i,Rgb(.8f,.82f,.85f),Surface.Smoke,.6f);
            Brief(steam,burst+.04f*i,.7f,.4f);steam.Travel=SZ*1.4f;steam.Lavish=i==2;
        }
        foreach(int m in c.Marks){
            var at=F39Local(seat,yaw,Places[m]);
            Brief(s.Light($"Scald {m}",at+SZ,2.4f,light,Surface.Starburst,.9f),burst,.28f,.3f);
            Brief(s.Floor($"Ring {m}",at with{Z=.12f},3,main,Surface.Wave,.8f),burst,.4f,.2f).Lavish=true;
        }
        s.Lasts(burst+1.25f);
        var fx=Sparks(c,seat,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.6f,7);
        Scatter(fx,c.Pal,Up*.6f,0,.9f,48,true);
        Quake(c,born+.05f,.04f,roll);Quake(c,hit-.35f,.05f,.3f);
        return hit-.2f;
    }

    // ── Granite Watcher · Ashlar Punch · ashlar block ────────────────────────
    // A squared stone block shoots out of a stone sleeve like a drawer on the
    // blow, stamps a square dent into the target's guard and slides home.
    float F41AshlarPunch(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color granite=Rgb(.42f,.43f,.46f),dark=Rgb(.28f,.29f,.33f),rune=Rgb(.3f,.6f,1),iron=Rgb(.5f,.26f,.14f);
        float hit=c.Contact;
        const float lead=.28f,gone=lead+.36f;
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            var s=c.Stage(hit-lead,Places[m],Heading(dir));
            s.Floor("Stain",new(0,0,.05f),2.2f,Rgb(.03f,.03f,.04f),Surface.Veil,.5f).Blend=Blend.Alpha;
            Vector3 p0=new(-1.5f,.45f,1.1f),aim=new(-.08f,.05f,1.05f);
            float travel=(aim-p0).Length()-.92f;
            var arm=s.Hub("Arm",p0);
            arm.Facing=Facing.Custom;arm.Euler=new(0,0,F39Yaw(p0,aim));
            arm.GrowFrom=.3f;arm.Duration=.1f;
            Piece A(Piece part)=>F39Until(On(part,arm),gone);
            A(s.Add("Sleeve",Shape.BevelBlock,p0+SX*.4f,.8f,.62f,dark,Surface.Masonry));
            for(int i=0;i<2;i++)
                A(s.Add($"Clamp {i}",Shape.BevelBlock,p0+SX*(.12f+.56f*i),.1f,.7f,iron,Surface.Bronze));
            var ram=On(s.Hub("Drawer",p0),arm);
            ram.Path.AddRange([p0,p0,p0+SX*travel,p0+SX*(travel-.04f),p0]);
            ram.PathAt.AddRange([0,lead-.06f,lead,lead+.08f,lead+.3f]);
            F39Until(On(s.Add("Ashlar",Shape.BevelBlock,p0+SX*.47f,.9f,.46f,granite,Surface.Masonry),ram),gone);
            F39Until(On(s.Streak("Rune groove",p0+new Vector3(.1f,0,.26f),p0+new Vector3(.9f,0,.26f),.2f,rune,.9f),ram),gone);
            // The dent is a square of light on the side of the target that took the blow.
            var dent=s.Add("Dent",Shape.Rect,aim+SX*.1f,.6f,.6f,rune,Surface.Plain,new(0,0,90),.85f);
            Brief(dent,lead-.01f,.3f,.5f);
            var edge=s.Add("Dent edge",Shape.Rect,aim+SX*.08f,.9f,.9f,light,Surface.Plain,new(0,0,90),.3f);
            Brief(edge,lead,.24f,.6f);edge.Lavish=true;
            Brief(s.Light("Stamp",aim,1.8f,light,Surface.Starburst,.85f),lead-.02f,.2f,.3f);
            Brief(s.Floor("Stamp ring",new(0,0,.08f),2.2f,main,Surface.Wave,.8f),lead,.35f,.3f);
            for(int i=0;i<2;i++){
                var dust=s.Light($"Grit {i}",aim+new Vector3(-.2f,.3f*(i*2-1),-.2f),1,Rgb(.5f,.5f,.52f),Surface.Smoke,.45f);
                Brief(dust,lead+.02f*i,.45f,.5f);dust.Travel=SZ*.4f;dust.Lavish=i==1;
            }
            s.Lasts(lead+.65f);
        }
        return hit;
    }

    // ── Granite Watcher · Planted Pillar · boundary pillar ───────────────────
    // A square rune pillar drops point-first into the floor before the watcher
    // and sinks to its waist. Its four faces light in turn and a pulse runs out
    // along the floor to every foe.
    float F41PlantedPillar(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color granite=Rgb(.42f,.43f,.46f),dark=Rgb(.28f,.29f,.33f),cyan=Rgb(.2f,.9f,1),moss=Rgb(.3f,.5f,.2f),iron=Rgb(.5f,.26f,.14f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),pulse=hit-born;
        c.Beats(born+.35f,hit-.3f,hit+.1f,hit+1);
        var dir=K9Dir(c);
        float yaw=Heading(dir);
        var seat=K9Open(c.Source+dir*1.8f,1.1f,dir);
        var s=c.Stage(born,seat,yaw);
        Ground(s,Vector3.Zero,2.6f,main,light,false,pulse+1);
        var drop=s.Hub("Drop",Vector3.Zero);
        drop.Path.AddRange([SZ*5.5f,SZ*5.5f,Vector3.Zero,Vector3.Zero,-SZ*2.8f]);
        drop.PathAt.AddRange([0,.04f,.22f,pulse+.5f,pulse+.85f]);
        Piece D(Piece part)=>On(part,drop);
        D(s.Add("Shaft",Shape.BevelBlock,new(0,0,.6f),2.4f,.8f,granite,Surface.Masonry,new(0,90,0)));
        D(s.Limb("Point",new(0,0,-.6f),new(0,0,-1.35f),.8f,dark,Surface.Masonry,kind:Shape.Cone)).Segments=6;
        for(int i=0;i<2;i++)
            D(s.Add($"Clamp {i}",Shape.BevelBlock,new(0,0,.35f+1.2f*i),.16f,.9f,iron,Surface.Bronze,new(0,90,0)));
        for(int i=0;i<4;i++){
            float ang=i*MathF.Tau/4+.785f;
            D(s.Ovoid($"Moss {i}",new(.42f*MathF.Cos(ang),.42f*MathF.Sin(ang),i%2==0?1.78f:.12f),SZ,.34f,.16f,moss,Surface.Runestone)).Lavish=i>1;
        }
        // The faces light one after another, round the pillar.
        Vector3[] faces=[SX,SY,-SX,-SY];
        for(int i=0;i<4;i++){
            var rune=D(s.Add($"Rune {i}",Shape.Rect,faces[i]*.42f+SZ*1.05f,.5f,1,cyan,Surface.ThunderSigil,i%2==0?new Vector3(0,0,90):default,.95f));
            rune.StartAt=pulse-.34f+.07f*i;rune.FadeIn=.05f;
            var gleam=D(s.Light($"Rune light {i}",faces[i]*.5f+SZ*1.05f,1.1f,cyan,Surface.Spark,.7f));
            gleam.StartAt=rune.StartAt;gleam.FadeIn=.05f;gleam.Lavish=i%2==1;
        }
        Brief(s.Floor("Landing",new(0,0,.1f),3.4f,main,Surface.Wave,.85f),.22f,.45f,.2f);
        for(int i=0;i<3;i++){
            float ang=i*MathF.Tau/3;
            var dust=s.Light($"Dust {i}",new(.9f*MathF.Cos(ang),.9f*MathF.Sin(ang),.35f),1.5f,Rgb(.5f,.5f,.52f),Surface.Smoke,.45f);
            Brief(dust,.22f+.02f*i,.6f,.5f);dust.Travel=SZ*.6f;dust.Lavish=i>0;
        }
        Brief(s.Light("Claim",new(0,0,1.1f),3.4f,cyan,Surface.Starburst,.9f),pulse-.04f,.28f,.3f);
        foreach(int m in c.Marks){
            var at=F39Local(seat,yaw,Places[m]);
            Brief(s.Streak($"Seam {m}",new(0,0,.14f),at with{Z=.14f},.5f,cyan,.9f),pulse-.08f,.34f,.5f);
            var core=s.Streak($"Seam core {m}",new(0,0,.16f),at with{Z=.16f},.16f,Colors.White,.8f);
            Brief(core,pulse-.06f,.26f,.5f);core.Lavish=true;
            Brief(s.Floor($"Pulse {m}",at with{Z=.1f},2.8f,cyan,Surface.Wave,.85f),pulse,.45f,.2f);
            Brief(s.Floor($"Bound {m}",at with{Z=.08f},2.2f,main,Surface.ThunderSigil,.8f),pulse,.8f,.6f);
            Brief(s.Light($"Jolt {m}",at+SZ,1.8f,light,Surface.Starburst,.7f),pulse,.22f,.4f).Lavish=true;
        }
        s.Lasts(pulse+1);
        Quake(c,born+.22f,.07f,.25f);
        return hit-.3f;
    }

    // ── Granite Watcher · Stone Glare · lidded watch-stone ───────────────────
    // A granite boulder with one stone eyelid rises upstage of the watcher. The
    // lid grinds open on a glowing core that sweeps the enemy line and burns a
    // brand ring under each foe, then grinds shut.
    float F41StoneGlare(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color slate=Rgb(.34f,.4f,.52f),shade=Rgb(.22f,.26f,.36f),amber=Rgb(1,.7f,.2f),moss=Rgb(.3f,.5f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),glare=hit-born;
        const float size=1.1f;
        c.Beats(born+.4f,hit-.28f,hit+.1f,hit+1);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+new Vector3(0,0,-1.7f)+dir*.7f,1.1f,new Vector3(0,0,-1));
        var look=c.Centre-seat;
        look.Y=0;
        float yaw=Heading(look.Length()>.3f?look:dir);
        var s=c.Stage(born,seat,yaw,size);
        Ground(s,Vector3.Zero,3,main,light,false,glare+1);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.6f,.04f,.3f,glare+.55f,.35f);
        Piece R(Piece part)=>On(part,rise);
        R(s.Ovoid("Boulder",new(0,0,1),SZ,1.9f,1.8f,slate,Surface.Masonry));
        for(int i=0;i<3;i++){
            float ang=i*MathF.Tau/3+2.2f;
            R(s.Add($"Facet {i}",Shape.BevelBlock,new(.7f*MathF.Cos(ang),.7f*MathF.Sin(ang),.35f),.8f,.6f,shade,Surface.Masonry,new(i*25,15,i*120+40)));
            R(s.Ovoid($"Moss {i}",new(.55f*MathF.Cos(ang+1),.55f*MathF.Sin(ang+1),1.62f-.1f*i),SZ,.5f,.2f,moss,Surface.Runestone)).Lavish=i==2;
        }
        R(s.Ovoid("Socket",new(.74f,0,1.12f),SX,1,.5f,Rgb(.05f,.05f,.07f),Surface.Runestone));
        R(s.Ovoid("Core",new(.84f,0,1.12f),SX,.6f,.5f,amber,Surface.Plasma)).UvScroll=new(.2f,.1f);
        R(s.Limb("Brow",new(.72f,-.55f,1.64f),new(.72f,.55f,1.64f),.24f,shade,Surface.Masonry));
        // The lid hangs from the brow and lifts like a visor.
        var hinge=R(s.Hub("Lid hinge",new(.8f,0,1.62f)));
        hinge.Hinge=SY;hinge.Turn.AddRange([(0,0),(.38f,0),(.6f,-78),(glare+.3f,-78),(glare+.5f,0)]);
        On(s.Ovoid("Lid",new(.9f,0,1.1f),SX,1.05f,.42f,slate,Surface.Masonry),hinge);
        var eye=new Vector3(1,0,1.12f);
        var corona=R(s.Light("Glare",eye,2.2f,amber,Surface.Corona,.8f));
        corona.StartAt=.48f;corona.FadeIn=.12f;F39Until(corona,glare+.42f);
        Brief(s.Light("Wake",eye,3.4f,amber,Surface.Starburst,.8f),.56f,.26f,.3f).Lavish=true;
        // The gaze crosses the line from one end to the other and lands on the last foe at the hit.
        var foes=c.Marks.Select(m=>F39Local(seat,yaw,Places[m],size)).OrderBy(spot=>spot.Y).ToArray();
        for(int k=0;k<foes.Length;k++){
            float when=glare-.26f+.24f*(foes.Length>1?k/(float)(foes.Length-1):1);
            Brief(s.Streak($"Gaze {k}",eye,foes[k]+SZ*.3f,.5f,amber,.9f),when,.16f,.6f);
            var brand=s.Floor($"Brand {k}",foes[k] with{Z=.08f},2.4f,amber,Surface.Sundial,.9f);
            brand.StartAt=when+.04f;brand.FadeIn=.06f;brand.SpinDegreesPerSecond=50;F39Until(brand,glare+.8f);brand.FadeOut=.3f;
            Brief(s.Floor($"Sear {k}",foes[k] with{Z=.1f},2.8f,light,Surface.Wave,.8f),when+.04f,.4f,.3f).Lavish=true;
            Brief(s.Light($"Burn {k}",foes[k]+SZ*.9f,1.9f,amber,Surface.Starburst,.8f),glare,.22f,.4f);
        }
        s.Lasts(glare+1);
        Quake(c,born+.05f,.05f,.3f);
        return hit-.28f;
    }

    // ── Granite Watcher · Stone Coffin · chained sarcophagus ─────────────────
    // Dark only. An obsidian sarcophagus breaks up through the floor around each
    // foe. Its lid swings round on a corner pivot and shuts the foe inside, two
    // chains whip across and lock, and fel light shows through the seams.
    float F41StoneCoffin(Casting c)
    {
        c.Tone=null;
        Color obsidian=Rgb(.09f,.08f,.11f),stone=Rgb(.15f,.13f,.18f),wine=Rgb(.45f,.06f,.14f),fel=Rgb(.45f,1,.3f),link=Rgb(.24f,.06f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.2f),shut=hit-born;
        const float tall=2.5f;
        c.Beats(born+.5f,hit-.14f,hit+.12f,hit+1.2f);
        var dir=K9Dir(c);
        float yaw=Heading(dir);
        int n=0;
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies.GetValueOrDefault(m,1.8f)/1.7f,1,1.45f),lag=.05f*n++;
            var s=c.Stage(born,Places[m],yaw,girth);
            // A ground of its own in three parts keeps a five-foe cast inside the budget.
            var stain=s.Floor("Stain",new(0,0,.05f),4.2f,Rgb(.02f,.02f,.03f),Surface.Veil,.8f);
            stain.Blend=Blend.Alpha;stain.FadeIn=.15f;
            var cracks=s.Floor("Cracks",new(0,0,.07f),4.4f,fel*.6f,Surface.Fracture,.9f);
            cracks.StartAt=lag;cracks.FadeIn=.1f;cracks.GrowFrom=.4f;cracks.Duration=.25f;
            Brief(s.Floor("Break ring",new(0,0,.1f),4.6f,wine,Surface.Wave,.85f),lag,.5f,.2f).Lavish=true;
            var rise=K9Rise(s,"Rise",Vector3.Zero,tall+.6f,.03f+lag,.3f,shut+.45f,.35f);
            Piece R(Piece part)=>On(part,rise);
            for(int k=-1;k<=1;k+=2){
                R(s.Add($"Back {k}",Shape.BevelBlock,new(.95f,k*.35f,tall*.5f),tall,.7f,k<0?obsidian:stone,Surface.Masonry,new(0,90,0)));
                R(s.Add($"Wall {k}",Shape.BevelBlock,new(.1f,k*.9f,tall*.5f),tall,.42f,stone,Surface.Masonry,new(0,90,0)));
            }
            // The lid stands swung out along the left wall, then turns shut about its corner.
            var lid=R(s.Hub("Lid",new(-.95f,.75f,0)));
            lid.Hinge=SZ;lid.Turn.AddRange([(0,118),(shut-.14f,118),(shut-.02f,0),(shut+.03f,5),(shut+.1f,0)]);
            for(int k=-1;k<=1;k+=2)
                On(s.Add($"Lid {k}",Shape.BevelBlock,new(-.95f,k*.35f,tall*.5f),tall,.7f,k<0?stone:obsidian,Surface.Masonry,new(0,90,0)),lid);
            for(int i=0;i<2;i++)
                On(s.Add($"Lacquer band {i}",Shape.BevelBlock,new(-1.31f,0,.8f+1*i),1.44f,.14f,wine,Surface.Bronze,new(0,0,90)),lid).Lavish=i==1;
            // The chains run out corner to corner across the shut lid and a lock drops on their crossing.
            for(int k=-1;k<=1;k+=2){
                var chain=R(s.Limb($"Chain {k}",new(-1.42f,-k*.8f,.5f),new(-1.42f,k*.8f,2.1f),.1f,link,Surface.Bronze));
                Sculpt.Sprout(chain,shut+.02f+.03f*(k+1),.1f,.06f);
            }
            R(s.Add("Lock",Shape.BevelBlock,new(-1.46f,0,1.3f),.2f,.34f,wine,Surface.Bronze)).StartAt=shut+.12f;
            var lockLight=R(s.Light("Lock light",new(-1.5f,0,1.3f),.9f,fel,Surface.Spark,.9f));
            lockLight.StartAt=shut+.12f;lockLight.Lavish=true;
            var glow=R(s.Light("Seam light",new(0,0,1.3f),3.2f,fel,Surface.Corona,.6f));
            glow.StartAt=shut;glow.FadeIn=.08f;
            for(int k=-1;k<=1;k+=2){
                var seam=R(s.Streak($"Seam {k}",new(-1.3f,k*.72f,.1f),new(-1.3f,k*.72f,tall),.24f,fel,.9f));
                seam.StartAt=shut;seam.Lavish=k<0;
            }
            Brief(s.Light("Slam",new(-.9f,0,1.4f),3.6f,fel,Surface.Starburst,.95f),shut-.03f,.26f,.3f);
            Brief(s.Floor("Shut ring",new(0,0,.12f),4.8f,wine,Surface.Wave,.9f),shut,.45f,.2f);
            s.Lasts(shut+1);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.45f,5);
        Quake(c,born+.05f,.07f,.3f);
        return hit-.2f;
    }
}
