using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The family moves of the Tunnel Worm (60), the Deep Snapper (61) and the Grove
// Hippogryph (62). Every named move has a subject of its own, built from the
// family's materials. Colours are the subject's own and the caster's element
// regrades them, except on moves that one element owns, which are drawn in it.
public partial class Valley
{
    static Sculptor[] Moves20Table()=>[
        new("kind:60:0","tooth ring",(v,c)=>v.F60RaspBite(c),.06f,CastMode.Close),
        new("kind:60:1:Bash","chitin ram cap",(v,c)=>v.F60TunnelRam(c),.12f,CastMode.Close),
        new("kind:60:1:Mark","angler lure spike",(v,c)=>v.F60SandLure(c),.06f),
        new("kind:60:2:Meteor","sinkhole",(v,c)=>v.F60Sinkhole(c),.26f),
        new("kind:61:0","barnacle stone",(v,c)=>v.F61BarnacleCrack(c),.06f,CastMode.Close),
        new("kind:61:1:Guard","moulted armour",(v,c)=>v.F61MoultWard(c),0),
        new("kind:61:1:Rip","sea urchin",(v,c)=>v.F61ShellCrack(c),.1f,CastMode.Close),
        new("kind:61:2:Bastion","shell breakwater",(v,c)=>v.F61DeepGuard(c),.22f),
        new("kind:61:2:Execute","abyssal vise",(v,c)=>v.F61Crush(c),.26f,CastMode.Close),
        new("shelf:kind:62:0","flight quill",(v,c)=>v.F62QuillBolt(c),.04f),
        new("kind:62:1:Mend","down nest",(v,c)=>v.F62Heartnest(c),0),
        new("shelf:kind:62:1:Pulse","feather kite",(v,c)=>v.F62SwiftFlight(c),0),
        new("kind:62:2:Haven","pinion dome",(v,c)=>v.F62WingShelter(c),0),
        new("kind:62:2:Revive","halo perch",(v,c)=>v.F62SkyReturn(c),0)];

    // A world point in the axes of a stage that stands at an origin with a yaw and a scale.
    static Vector3 F60Local(Vector3 origin,float yaw,Vector3 world,float scale=1)
    {
        var d=(world-origin).Rotated(Vector3.Up,-yaw)/scale;
        return new(d.X,-d.Z,d.Y);
    }
    // Feet of the caster's own side, at most five. Enemy units carry negative ids.
    Vector3[] F60Side(Casting c)=>Places.Where(unit=>(unit.Key<0)==c.Who.Enemy).Select(unit=>unit.Value).Take(5).ToArray();
    float F60Tall(int m)=>Math.Clamp(bodies.GetValueOrDefault(m,1.8f),1.2f,2.4f);

    // ── Rasp Bite · tooth ring ───────────────────────────────────────────────
    // A ring of chitin teeth irises open around the target's guard, bites shut
    // on the blow and spits a spray of filings.
    float F60RaspBite(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color gum=Rgb(.62f,.2f,.12f),tooth=Rgb(.6f,.56f,.44f),rim=Rgb(.22f,.28f,.44f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.3f),bite=hit-born;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2.2f,Rgb(.04f,.02f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var centre=new Vector3(-.2f,0,F60Tall(m)*.56f);
            const float r=.72f;
            var maw=s.Hub("Maw",centre);
            maw.GrowFrom=.3f;maw.Duration=.14f;
            var flesh=On(s.Add("Gum",Shape.Torus,centre,2*r,2*r,gum,Surface.Plasma,Aim(SX)),maw);
            flesh.Thickness=.2f;flesh.Segments=20;
            var band=On(s.Add("Body ring",Shape.Torus,centre+SX*.18f,2*r+.3f,2*r+.3f,rim,Surface.Runestone,Aim(SX)),maw);
            band.Thickness=.14f;band.Segments=20;
            for(int i=0;i<8;i++){
                float a=i*MathF.Tau/8+.2f;
                var inward=new Vector3(0,-MathF.Cos(a),-MathF.Sin(a));
                var root=centre-inward*r;
                var joint=s.Hub($"Tooth joint {i}",root);
                joint.Hinge=new Vector3(0,-MathF.Sin(a),MathF.Cos(a));joint.StartAt=.012f*i;
                // Splayed toward the attacker, then snapped shut across the guard.
                joint.Turn.AddRange([(0,-78),(bite-.08f-joint.StartAt,-78),(bite-joint.StartAt,0),(bite+.05f-joint.StartAt,-12),(bite+.12f-joint.StartAt,0)]);
                On(joint,maw);
                var fang=On(s.Limb($"Tooth {i}",root,root+inward*.58f,.2f,tooth,Surface.Ivory,kind:Shape.Cone),joint);
                fang.Segments=8;
            }
            Brief(s.Light("Bite",centre,2.2f,light,Surface.Starburst,.95f),bite-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.09f),2.6f,main,Surface.Wave,.8f),bite,.4f,.2f).Lavish=true;
            for(int i=0;i<6;i++){
                float a=i*2.4f+.5f;
                var chip=s.Add($"Filing {i}",Shape.FacetedBlade,default,.1f,.3f+.05f*(i%3),i%2==0?rim:tooth,Surface.Runestone,new(i*50,30,i*70));
                Arc(chip,centre,centre+new Vector3(-.5f-.3f*(i%3),1.1f*MathF.Cos(a),.1f-centre.Z),.6f+.2f*(i%3),8);
                Brief(chip,bite+.01f*i,.42f);chip.SwingDegrees=300;chip.Lavish=i>3;
            }
            s.Lasts(bite+.5f);
        }
        return hit;
    }

    // ── Tunnel Ram · chitin ram cap ──────────────────────────────────────────
    // A domed head plate ringed with teeth breaks up through the floor under the
    // target and butts it. The plate sinks and broken stone closes round its legs.
    float F60TunnelRam(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color plate=Rgb(.64f,.25f,.16f),dark=Rgb(.4f,.14f,.1f),sand=Rgb(.78f,.66f,.3f),slate=Rgb(.2f,.42f,.44f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.55f),up=hit-born;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            Ground(s,Vector3.Zero,2.8f,main,light,false,up+1.2f);
            var rise=s.Hub("Ram",default);
            rise.Path.AddRange([-SZ*2.3f,-SZ*2.3f,SZ*.15f,-SZ*.05f,-SZ*2.5f]);
            rise.PathAt.AddRange([0,up-.1f,up,up+.16f,up+.5f]);
            Piece R(Piece p)=>On(p,rise);
            R(s.Ovoid("Head plate",new(0,0,.2f),SZ,2,1.5f,plate,Surface.Plasma));
            R(s.Ovoid("Boss",new(0,0,.85f),SZ,.9f,.5f,dark,Surface.Runestone));
            for(int j=0;j<2;j++){
                var seg=R(s.Add($"Body ring {j}",Shape.Torus,new(0,0,-.3f-.5f*j),1.9f,1.9f,j==0?slate:dark,Surface.Plasma));
                seg.Thickness=.26f;seg.Segments=20;
            }
            for(int i=0;i<10;i++){
                float a=i*MathF.Tau/10;
                var root=new Vector3(.92f*MathF.Cos(a),.92f*MathF.Sin(a),.2f);
                var fang=R(s.Limb($"Tooth {i}",root,root+new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.5f),.24f,sand,Surface.Ivory,kind:Shape.Cone));
                fang.Segments=8;fang.Lavish=i%3==2;
            }
            Brief(s.Light("Butt",new(0,0,1),2.8f,light,Surface.Starburst,.95f),up-.02f,.26f,.3f);
            Brief(s.Floor("Shock",new(0,0,.14f),3.6f,main,Surface.Wave,.9f),up,.45f,.15f);
            // The collar: stones heave up at the rim of the break and close on the legs.
            for(int i=0;i<8;i++){
                float a=i*MathF.Tau/8+.2f;
                var far=new Vector3(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),.16f);
                var near=new Vector3(.64f*MathF.Cos(a),.64f*MathF.Sin(a),.2f);
                var stone=s.Add($"Collar {i}",Shape.BevelBlock,near,.5f,.36f+.06f*(i%3),i%2==0?slate:sand*.7f,Surface.Runestone,new(i*35,15,Mathf.RadToDeg(a)+90));
                stone.Path.AddRange([far-SZ*.6f,far,near]);stone.PathAt.AddRange([0,.12f,.34f]);
                stone.StartAt=up+.2f+.015f*i;stone.Lavish=i%4==3;
            }
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.6f;
                var dust=s.Light($"Dust {i}",new(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.4f),1.9f,Rgb(.52f,.46f,.38f),Surface.Smoke,.45f);
                Brief(dust,up+.03f*i,.8f,.5f);dust.Travel=SZ*.8f;dust.Lavish=i==2;
            }
            s.Lasts(up+1.15f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.3f,0,.7f,24,true);
        Quake(c,born+.02f,.05f,.3f);
        return hit;
    }

    // ── Sand Lure · angler lure spike (Light) ────────────────────────────────
    // A spiked gold lure on a jointed marble stalk rises from pale sand before
    // the caster, sways and flashes. A glint lands on every foe.
    float F60SandLure(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color marble=Rgb(.6f,.58f,.5f),vein=Rgb(.46f,.44f,.4f),gold=Rgb(.95f,.72f,.2f),sky=Rgb(.62f,.82f,.98f),pale=Rgb(.56f,.5f,.36f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),flare=hit-born;
        c.Beats(formed:born+.45f,act:hit-.12f,settle:hit+.1f,end:hit+.95f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*2.2f,1.2f,dir);
        const float size=1.15f;
        var s=c.Stage(born,seat,Heading(dir),size);
        Ground(s,Vector3.Zero,2.4f,main,light,false,flare+.95f);
        var patch=s.Floor("Pale sand",new(0,0,.1f),3,pale,Surface.Stud,.7f);
        patch.Blend=Blend.Alpha;patch.FadeIn=.2f;patch.GrowFrom=.3f;patch.Duration=.3f;
        var rise=K9Rise(s,"Rise",Vector3.Zero,3,.05f,.35f,flare+.5f,.35f);
        // The whole stalk rocks at its foot and the neck nods the lure forward for the flash.
        var sway=On(s.Hub("Sway",new(0,0,.1f)),rise);
        sway.Hinge=SY;sway.Turn.AddRange([(0,0),(.36f,0),(.52f,6),(.7f,-5),(flare-.12f,4),(flare,15),(flare+.22f,0)]);
        Vector3[] joints=[new(0,0,0),new(.08f,0,.75f),new(.3f,0,1.45f),new(.75f,0,1.95f),new(1.3f,0,2)];
        var neck=On(s.Hub("Neck",joints[2]),sway);
        neck.Hinge=SY;neck.Turn.AddRange([(0,-22),(.42f,-22),(.66f,0),(flare-.12f,-6),(flare,12),(flare+.22f,0)]);
        for(int j=1;j<joints.Length;j++){
            var holder=j<=2?sway:neck;
            var seg=On(s.Limb($"Stalk {j}",joints[j-1],joints[j],.32f-.045f*j,marble,Surface.Masonry),holder);
            seg.Segments=10;seg.StartAt+=.03f*j;
            if(j<4)On(s.Ovoid($"Knuckle {j}",joints[j],SZ,.36f-.04f*j,.3f,vein,Surface.Runestone),holder).StartAt+=.03f*j;
        }
        Piece N(Piece p)=>On(p,neck);
        var bob=new Vector3(1.42f,0,1.58f);
        N(s.Limb("Chain",joints[4],bob+SZ*.16f,.06f,gold,Surface.Mint));
        N(s.Ovoid("Lure",bob,SZ,.36f,.4f,gold,Surface.Mint));
        N(s.Limb("Spike",bob-SZ*.1f,bob-SZ*.72f,.22f,gold,Surface.Mint,kind:Shape.Cone)).Segments=8;
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.4f;
            var d=new Vector3(MathF.Cos(a),MathF.Sin(a),.1f);
            var barb=N(s.Limb($"Barb {i}",bob+d*.12f,bob+d*.42f,.12f,gold,Surface.Mint,kind:Shape.Cone));
            barb.Segments=6;barb.Lavish=i%2==1;
        }
        var signal=N(s.Light("Signal",bob,1.7f,sky,Surface.Starburst,.9f));
        signal.StartAt=.45f;signal.FlashEvery=.3f;signal.FlashOn=.12f;
        N(s.Light("Lure glow",bob,1.2f,gold,Surface.Corona,.55f)).StartAt=.4f;
        Brief(N(s.Light("Flash",bob,4.6f,Colors.White.Lerp(sky,.4f),Surface.Starburst,1)),flare-.03f,.32f,.3f);
        s.Lasts(flare+.95f);

        var lure=seat+dir*(1.42f*size)+Vector3.Up*(1.58f*size);
        var air=c.Stage(hit-.1f,Vector3.Zero);
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            Brief(air.Streak($"Glint ray {m}",W(lure),foot+SZ*1.1f,.3f,sky,.85f),0,.28f,.6f);
            Brief(air.Light($"Glint {m}",foot+SZ*1.2f,1.9f,Colors.White.Lerp(gold,.4f),Surface.Starburst,.95f),.08f,.3f,.3f);
            var mark=air.Floor($"Lure mark {m}",foot+SZ*.09f,2.6f,gold,Surface.Sundial,.85f);
            mark.StartAt=.08f;mark.FadeIn=.08f;mark.SpinDegreesPerSecond=50;mark.Duration=.8f;mark.EndAtDuration=true;mark.FadeOut=.3f;
            Brief(air.Floor($"Sand ring {m}",foot+SZ*.07f,3.4f,pale,Surface.Wave,.8f),.1f,.6f,.2f);
            var puff=air.Light($"Sand puff {m}",foot+SZ*.4f,1.6f,pale,Surface.Smoke,.4f);
            Brief(puff,.12f,.6f,.5f);puff.Travel=SZ*.6f;puff.Lavish=true;
        }
        air.Lasts(1);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.35f,3);
        return hit-.1f;
    }

    // ── Sinkhole · sinkhole ──────────────────────────────────────────────────
    // The floor under the enemy sags into a pit. Pit props and paving tilt on
    // their ends and slide in, then the pit floor punches up once and throws the
    // line, leaving a ring of leaning props.
    float F60Sinkhole(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color umber=Rgb(.38f,.25f,.14f),timber=Rgb(.68f,.52f,.3f),indigo=Rgb(.14f,.14f,.46f),pave=Rgb(.42f,.38f,.36f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),punch=hit-born;
        c.Beats(formed:born+.85f,act:hit-.12f,settle:hit+.12f,end:hit+1.25f);
        float size=Math.Clamp(c.Spread/3,1,1.45f);
        var s=c.Stage(born,c.Centre,Heading(K9Dir(c)),size);
        var sag=s.Floor("Sag",new(0,0,.05f),7.2f,Rgb(.03f,.02f,.04f),Surface.Veil,.85f);
        sag.Blend=Blend.Alpha;sag.FadeIn=.15f;sag.GrowFrom=.2f;sag.Duration=.55f;
        var pit=s.Floor("Pit",new(0,0,.07f),4.8f,Rgb(.01f,.01f,.03f),Surface.Veil,.98f);
        pit.Blend=Blend.Alpha;pit.StartAt=.08f;pit.FadeIn=.2f;pit.GrowFrom=.15f;pit.Duration=.6f;
        var depth=s.Floor("Depth",new(0,0,.08f),4.2f,indigo,Surface.Stud,.55f);
        depth.StartAt=.2f;depth.FadeIn=.3f;depth.GrowFrom=.3f;depth.Duration=.5f;
        var cracks=s.Floor("Rim cracks",new(0,0,.09f),6.8f,main,Surface.Fracture,.85f);
        cracks.StartAt=.1f;cracks.FadeIn=.12f;cracks.GrowFrom=.45f;cracks.Duration=.5f;
        Brief(s.Floor("Sag ring",new(0,0,.1f),6.4f,light,Surface.Wave,.7f),.05f,.6f,.2f);
        // Paving at the rim tips its inner end into the pit and slides after it.
        for(int i=0;i<10;i++){
            float a=i*MathF.Tau/10+.15f;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var edge=radial*3.05f+SZ*.1f;
            var tip=s.Hub($"Slab hinge {i}",edge);
            tip.Hinge=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);tip.StartAt=.03f*i;
            tip.Turn.AddRange([(0,0),(.3f,0),(.62f,-58)]);
            tip.Path.AddRange([edge,edge,edge-radial*1.5f-SZ*1.5f]);tip.PathAt.AddRange([0,.52f,.98f]);
            var flag=On(s.Add($"Slab {i}",Shape.Cylinder,edge-radial*.5f,1,.16f,i%2==0?pave:umber,Surface.Masonry),tip);
            flag.Segments=6;flag.FadeIn=.12f;flag.Lavish=i%5==4;
        }
        // Pit props come up as the floor gives, lean in and stay leaning at the rim.
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.5f;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var foot=radial*2.15f;
            var prop=s.Hub($"Prop {i}",foot);
            prop.Hinge=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);prop.StartAt=.12f+.04f*i;
            float lean=-30-4*(i%3),jolt=punch-prop.StartAt;
            prop.Turn.AddRange([(0,0),(.36f,0),(.7f,lean),(jolt-.02f,lean),(jolt+.06f,lean+16),(jolt+.3f,lean-6)]);
            prop.Path.AddRange([foot-SZ*1.9f,foot,foot,foot-radial*.45f-SZ*.2f]);prop.PathAt.AddRange([0,.3f,.4f,.72f]);
            On(s.Limb($"Post {i}",foot,foot+SZ*1.8f,.26f,timber,Surface.Plank),prop).Segments=8;
            var cap=On(s.Add($"Cap {i}",Shape.BevelBlock,foot+SZ*1.86f,.56f,.2f,timber*.8f,Surface.Plank,new(0,0,Mathf.RadToDeg(a)+90)),prop);
            cap.Lavish=i%2==1;
        }
        var plug=s.Hub("Plug",default);
        plug.Path.AddRange([-SZ*1.9f,-SZ*1.9f,SZ*.45f,-SZ*2]);plug.PathAt.AddRange([0,punch-.09f,punch,punch+.32f]);
        On(s.Ovoid("Pit floor",new(0,0,-.1f),SZ,3.8f,1.7f,umber,Surface.Runestone),plug);
        On(s.Ovoid("Deep seam",new(0,0,-.1f),SZ,3.95f,1.8f,indigo,Surface.Plasma,.3f),plug).UvScroll=new(.15f,.1f);
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.4f;
            On(s.Add($"Chunk {i}",Shape.BevelBlock,new(.95f*MathF.Cos(a),.95f*MathF.Sin(a),.5f),.7f,.36f,pave,Surface.Masonry,new(i*30,20,i*70)),plug).Lavish=i>2;
        }
        Brief(s.Light("Upthrow",new(0,0,1),7,light,Surface.Starburst,1),punch-.02f,.36f,.3f);
        Brief(s.Floor("Shock",new(0,0,.14f),8.4f,main,Surface.Wave,.95f),punch,.6f,.1f);
        Brief(s.Floor("Aftershock",new(0,0,.16f),6.8f,light,Surface.Wave,.8f),punch+.12f,.6f,.1f).Lavish=true;
        for(int i=0;i<8;i++){
            float a=i*2.4f,far=2.2f+.5f*(i%3);
            var clod=s.Add($"Clod {i}",Shape.Cone,default,.26f+.06f*(i%3),.5f,umber*.8f,Surface.Runestone,new(i*20,30,i*110));
            clod.Segments=6;
            Arc(clod,new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.3f),new(far*MathF.Cos(a),far*MathF.Sin(a),.12f),1.5f+.3f*(i%3),8);
            Brief(clod,punch+.02f*(i%4),.6f+.06f*(i%3));clod.SwingDegrees=240;clod.Lavish=i>4;
        }
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.3f;
            var dust=s.Light($"Dust {i}",new(2*MathF.Cos(a),2*MathF.Sin(a),.5f),2.6f,Rgb(.5f,.44f,.38f),Surface.Smoke,.5f);
            Brief(dust,punch+.04f*i,1,.5f);dust.Travel=SZ*1.2f;dust.Lavish=i%2==1;
        }
        s.Lasts(punch+1.2f);
        foreach(int m in c.Marks){
            var thrown=c.Stage(hit,Places[m]);
            Brief(thrown.Light("Thrown",new(0,0,1),2.4f,light,Surface.Starburst,.9f),0,.26f,.3f);
            Brief(thrown.Floor("Rim ring",new(0,0,.14f),3,main,Surface.Wave,.8f),0,.4f,.15f).Lavish=true;
            thrown.Lasts(.5f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,44,true);
        Quake(c,born+.05f,.06f,.5f);
        return hit-.15f;
    }

    // ── Barnacle Crack · barnacle stone ──────────────────────────────────────
    // A barnacle-crusted stone swings down on the target's guard and the
    // barnacles burst off it like rivets.
    float F61BarnacleCrack(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rock=Rgb(.16f,.3f,.62f),coral=Rgb(.9f,.42f,.2f),pearl=Rgb(.6f,.58f,.56f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.3f),crack=hit-born;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2.2f,Rgb(.02f,.03f,.06f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var guard=new Vector3(-.3f,0,F60Tall(m)*.62f);
            var swing=s.Hub("Swing",guard);
            swing.Path.AddRange([guard+new Vector3(-.9f,0,1.3f),guard+new Vector3(-.55f,0,1),guard,guard+new Vector3(-.14f,0,.2f)]);
            swing.PathAt.AddRange([0,crack*.5f,crack,crack+.12f]);
            swing.Duration=crack;swing.SwingDegrees=130;swing.GrowFrom=.4f;
            On(s.Ovoid("Stone",guard,new(1,0,.3f),.66f,.84f,rock,Surface.Runestone),swing);
            Vector3[] seats=[new(.5f,.4f,.6f),new(-.3f,.6f,.5f),new(.2f,-.7f,.4f),new(-.6f,-.3f,.6f),new(.1f,.1f,1)];
            for(int i=0;i<seats.Length;i++){
                var d=seats[i].Normalized();
                var limpet=On(s.Limb($"Barnacle {i}",guard+d*.3f,guard+d*.54f,.24f,i%2==0?coral:pearl,Surface.Ivory,kind:Shape.Cone),swing);
                limpet.Segments=8;limpet.Duration=crack;limpet.EndAtDuration=true;limpet.FadeOut=0;
                // The same barnacle, loose, flung from where it sat.
                var rivet=s.Add($"Rivet {i}",Shape.Cone,default,.2f,.24f,i%2==0?coral:pearl,Surface.Ivory,new(i*60,30,i*45));
                rivet.Segments=8;
                Arc(rivet,guard+d*.4f,guard+new Vector3(-.3f+d.X*1.3f,d.Y*1.5f,.1f-guard.Z),.5f+.2f*(i%3),8);
                Brief(rivet,crack+.008f*i,.42f);rivet.SwingDegrees=320;rivet.Lavish=i>2;
            }
            Brief(s.Light("Crack",guard,2.3f,light,Surface.Starburst,.95f),crack-.02f,.22f,.3f);
            Brief(s.Streak("Split",guard+new Vector3(.1f,-.5f,.4f),guard+new Vector3(.1f,.5f,-.4f),.4f,light,.9f),crack,.26f,.4f);
            Brief(s.Floor("Ring",new(0,0,.09f),2.6f,main,Surface.Wave,.8f),crack,.4f,.2f).Lavish=true;
            s.Lasts(crack+.5f);
        }
        return hit;
    }

    // ── Moult Ward · moulted armour ──────────────────────────────────────────
    // An empty cast-off shell rises from a tide pool before each ally on its
    // rack, and its side plates lock shut with a click.
    float F61MoultWard(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color shell=Rgb(.16f,.32f,.66f),amber=Rgb(.85f,.56f,.16f),sea=Rgb(.2f,.62f,.46f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.8f);
        c.Beats(formed:born+.42f,act:hit-.1f,settle:hit+.1f,end:hit+.95f);
        var face=c.Facing.Normalized();
        int n=0;
        foreach(int m in c.Marks){
            float tall=Math.Clamp(F60Tall(m),1.3f,2.2f),start=born+.04f*n,click=hit-start;
            var s=c.Stage(start,Places[m]+face*1.05f,Heading(face));
            s.Floor("Pool shadow",new(0,0,.05f),2,Rgb(.01f,.04f,.08f),Surface.Veil,.8f).Blend=Blend.Alpha;
            var pool=s.Floor("Pool",new(0,0,.07f),2.2f,sea,Surface.Wave,.6f);
            pool.FadeIn=.2f;pool.SpinDegreesPerSecond=25;
            Brief(s.Floor("Ripple",new(0,0,.09f),2.8f,light,Surface.Wave,.6f),.1f,.6f,.3f).Lavish=true;
            var rise=K9Rise(s,"Rise",Vector3.Zero,2.4f,.03f,.3f,click+.5f,.3f);
            Piece R(Piece p)=>On(p,rise);
            R(s.Limb("Rack",new(0,0,0),new(0,0,tall*.92f),.14f,amber,Surface.Plank));
            var back=new Vector3(.12f,0,tall*.58f);
            R(s.Ovoid("Carapace",back,SX,tall*.6f,.46f,shell,Surface.Plasma));
            for(int side=-1;side<=1;side+=2){
                var hinge=R(s.Hub($"Hinge {side}",back+new Vector3(.02f,side*tall*.24f,0)));
                hinge.Hinge=SZ;hinge.Turn.AddRange([(0,side*58),(click-.1f,side*58),(click,0),(click+.04f,side*5),(click+.1f,0)]);
                On(s.Ovoid($"Side plate {side}",back+new Vector3(.14f,side*tall*.38f,0),SX,tall*.42f,.34f,shell*.82f,Surface.Plasma),hinge);
                var claw=R(s.Ovoid($"Claw {side}",new(.26f,side*tall*.44f,tall*.26f),new(1,0,-.4f),.26f,.5f,amber,Surface.Plasma));
                claw.Lavish=true;
            }
            Brief(s.Light("Click",back+SX*.3f,1.8f,sea.Lerp(Colors.White,.4f),Surface.Starburst,.9f),click-.02f,.26f,.3f);
            Brief(s.Floor("Ward",new(-1.05f,0,.08f),2.5f,main,Surface.Wave,.8f),click,.45f,.3f);
            Brief(s.Light("Warded",new(-1.05f,0,1),2,light,Surface.Corona,.6f),click,.5f,.4f);
            s.Lasts(click+.9f);
            n++;
        }
        return hit-.15f;
    }

    // ── Shell Crack · sea urchin ─────────────────────────────────────────────
    // A spiny urchin is slammed onto the target, then cracked open by the
    // second blow. The spines stay stuck and violet ink runs down.
    float F61ShellCrack(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color violet=Rgb(.44f,.2f,.64f),barb=Rgb(.16f,.28f,.62f),roe=Rgb(.95f,.5f,.16f),ink=Rgb(.34f,.12f,.56f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.4f),slam=hit-born,split=slam+.2f;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            var chest=new Vector3(-.28f,0,F60Tall(m)*.6f);
            var blot=s.Floor("Ink pool",new(0,0,.05f),2.4f,Rgb(.05f,.02f,.09f),Surface.Veil,.75f);
            blot.Blend=Blend.Alpha;blot.StartAt=split;blot.FadeIn=.2f;blot.GrowFrom=.4f;blot.Duration=.4f;
            var drop=s.Hub("Urchin",chest);
            drop.Path.AddRange([chest+new Vector3(-1,0,1.5f),chest+new Vector3(-.55f,0,1.1f),chest]);
            drop.PathAt.AddRange([0,slam*.55f,slam]);
            drop.GrowFrom=.35f;drop.Duration=slam;drop.SwingDegrees=200;
            // Whole until the second blow.
            Piece U(Piece p){On(p,drop);p.Duration=split;p.EndAtDuration=true;p.FadeOut=0;return p;}
            U(s.Ovoid("Test",chest,SZ,.78f,.66f,violet,Surface.Plasma));
            for(int i=0;i<10;i++){
                float z=1-2*(i+.5f)/10,r=MathF.Sqrt(1-z*z),a=i*2.4f;
                var d=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),z);
                var quill=U(s.Limb($"Spine {i}",chest+d*.3f,chest+d*.8f,.1f,barb,Surface.Ivory,kind:Shape.Cone));
                quill.Segments=6;quill.Lavish=i%3==2;
            }
            // Cracked: two halves fall apart on a hinge and show the roe.
            for(int side=-1;side<=1;side+=2){
                var hinge=s.Hub($"Half hinge {side}",chest-SZ*.3f);
                hinge.Hinge=SX;hinge.StartAt=split;hinge.Turn.AddRange([(0,0),(.1f,side*-52),(.16f,side*-46)]);
                On(s.Ovoid($"Half {side}",chest+SY*(side*.2f),SY,.76f,.38f,violet,Surface.Plasma),hinge);
            }
            s.Ovoid("Roe",chest,SZ,.44f,.44f,roe,Surface.Plasma).StartAt=split;
            for(int i=0;i<5;i++){
                float a=i*1.3f+.4f;
                var d=new Vector3(-.5f,.8f*MathF.Cos(a),.8f*MathF.Sin(a)).Normalized();
                var pin=chest+SX*.28f;
                var stuck=s.Limb($"Stuck spine {i}",pin+d*.3f,pin+d*.85f,.09f,barb,Surface.Ivory,kind:Shape.Cone);
                stuck.Segments=6;stuck.StartAt=split;stuck.Lavish=i>2;
            }
            for(int i=0;i<3;i++){
                var top=chest+new Vector3(.1f,.25f*(i-1),-.1f);
                var run=s.Streak($"Ink {i}",top,new(top.X+.1f,top.Y+.12f*(i-1),.12f),.26f,ink,.85f);
                run.Blend=Blend.Alpha;Brief(run,split+.05f*i,.7f,.25f);run.Lavish=i==2;
            }
            Brief(s.Light("Slam",chest,2.4f,light,Surface.Starburst,.95f),slam-.02f,.22f,.3f);
            Brief(s.Light("Crack",chest,2.8f,Colors.White.Lerp(roe,.5f),Surface.Starburst,.95f),split-.02f,.24f,.3f);
            Brief(s.Floor("Ring",new(0,0,.1f),2.8f,main,Surface.Wave,.85f),slam,.4f,.2f);
            Brief(s.Floor("Second ring",new(0,0,.12f),3.2f,light,Surface.Wave,.8f),split,.4f,.2f).Lavish=true;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var bead=s.Add($"Roe bead {i}",Shape.Sphere,default,.16f,.16f,roe,Surface.Plasma,default,.9f);
                Arc(bead,chest,chest+new Vector3(.9f*MathF.Cos(a)-.2f,.9f*MathF.Sin(a),.1f-chest.Z),.7f,8);
                Brief(bead,split+.01f*i,.45f);bead.Lavish=i>1;
            }
            s.Lasts(split+.75f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        Quake(c,hit+.2f,.05f,.2f);
        return hit;
    }

    // ── Deep Guard · shell breakwater ────────────────────────────────────────
    // A curved breakwater of shell plates on barnacled stone shows as a low
    // course in a pool before the enemy, then surges up and throws them back.
    // Its top plates lift off and drift to the party as bucklers.
    float F61DeepGuard(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color shell=Rgb(.16f,.32f,.66f),deep=Rgb(.1f,.2f,.46f),sand=Rgb(.6f,.52f,.34f),kelp=Rgb(.2f,.48f,.2f),crust=Rgb(.56f,.54f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.25f),surge=hit-born;
        c.Beats(formed:born+.62f,act:hit-.12f,settle:hit+.1f,end:hit+1.5f);
        var dir=K9Dir(c);
        float wide=Math.Clamp(c.Spread/2.6f,1,1.45f),yaw=Heading(dir);
        // A step on the party's side of the line, so the wall does not cut through the units.
        var seat=c.Centre-dir*1.15f;
        var s=c.Stage(born,seat,yaw,wide);
        Ground(s,Vector3.Zero,5.2f,main,light,true,surge+1.48f);
        var party=F60Side(c);
        int[] pick=[0,-1,1,-2,2];
        for(int i=-3;i<=3;i++){
            float delay=.035f*Math.Abs(i);
            var foot=new Vector3(.1f*i*i-.2f,i*.82f,0);
            int turn=Array.IndexOf(pick,i);
            var course=s.Hub($"Course {i}",foot);
            course.Path.AddRange([foot-SZ*2.6f,foot-SZ*1.75f,foot-SZ*1.75f,foot+SZ*.14f,foot,foot,foot-SZ*2.8f]);
            course.PathAt.AddRange([.05f+delay,.34f+delay,surge-.1f,surge,surge+.08f,surge+1,surge+1.34f]);
            Piece R(Piece p)=>On(p,course);
            R(s.Add($"Stone {i}",Shape.BevelBlock,foot+SZ*.42f,.9f,.86f,i%2==0?sand:sand*.8f,Surface.Masonry,new(0,0,90+i*7)));
            R(s.Ovoid($"Plate {i}",foot+SZ*1.22f,new(1,0,.22f),1.06f,.36f,i%2==0?shell:deep,Surface.Plasma));
            var cap=R(s.Ovoid($"Top plate {i}",foot+SZ*1.92f,new(1,0,.4f),.86f,.3f,shell,Surface.Plasma));
            if(turn>=0&&turn<party.Length){cap.Duration=surge+.22f+.03f*turn;cap.EndAtDuration=true;cap.FadeOut=0;}
            var limpet=R(s.Limb($"Barnacle {i}",foot+new Vector3(-.44f,.2f,.5f),foot+new Vector3(-.62f,.2f,.62f),.22f,crust,Surface.Ivory,kind:Shape.Cone));
            limpet.Segments=8;limpet.Lavish=true;
            var frond=R(K9Card(s,$"Kelp {i}",foot+new Vector3(-.46f,-.22f,.3f),.34f,1.2f,kelp,Surface.Leaf,new(0,0,90)));
            frond.Lavish=i%2!=0;
        }
        // One top plate for each unit of the party lifts off and comes to stand before it.
        for(int k=0;k<party.Length;k++){
            int i=pick[k];
            var top=new Vector3(.1f*i*i-.2f,i*.82f,1.92f);
            var home=F60Local(seat,yaw,party[k]+dir*.8f,wide)+SZ*1.05f;
            float leave=surge+.22f+.03f*k;
            var buckler=s.Ovoid($"Buckler {k}",top,SX,.86f,.3f,shell,Surface.Plasma);
            buckler.Path.AddRange([top,top+SZ*.9f,home,home]);buckler.PathAt.AddRange([0,.22f,.72f,1.1f]);
            buckler.StartAt=leave;buckler.Duration=1.1f;buckler.EndAtDuration=true;buckler.FadeOut=.12f;
            var wake=s.Light($"Buckler light {k}",top,1.3f,light,Surface.Spark,.7f);
            wake.Path.AddRange(buckler.Path);wake.PathAt.AddRange(buckler.PathAt);
            wake.StartAt=leave;wake.Duration=1.1f;wake.EndAtDuration=true;wake.FadeOut=.2f;wake.Lavish=true;
            Brief(s.Floor($"Ward {k}",F60Local(seat,yaw,party[k],wide)+SZ*.08f,2.4f/wide,main,Surface.Wave,.8f),leave+.7f,.45f,.3f);
        }
        Brief(s.Light("Surge",new(0,0,1.2f),6.5f,light,Surface.Starburst,1),surge-.02f,.36f,.3f);
        Brief(s.Floor("Breaker",new(0,0,.14f),8,main,Surface.Wave,.95f),surge,.6f,.12f);
        Brief(s.Floor("Backwash",new(0,0,.16f),6.4f,light,Surface.Wave,.8f),surge+.14f,.6f,.12f).Lavish=true;
        for(int i=0;i<4;i++){
            var spray=s.Light($"Spray {i}",new(.3f,(i-1.5f)*1.4f,1.4f),2.6f,Rgb(.8f,.9f,1),Surface.Smoke,.45f);
            Brief(spray,surge+.03f*i,.8f,.5f);spray.Travel=new Vector3(.8f,0,1.2f);spray.Lavish=i%2==1;
        }
        s.Lasts(surge+1.5f);
        foreach(int m in c.Marks){
            var thrown=c.Stage(hit,Places[m],yaw);
            Brief(thrown.Light("Struck",new(0,0,1),2.4f,light,Surface.Starburst,.9f),0,.26f,.3f);
            Brief(thrown.Streak("Shove",new(-.9f,0,.9f),new(.9f,0,1.1f),.7f,main,.8f),0,.3f,.5f).Lavish=true;
            Brief(thrown.Floor("Wash",new(0,0,.12f),3,main,Surface.Wave,.8f),0,.4f,.15f);
            thrown.Lasts(.5f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,5);
        Scatter(fx,c.Pal,Up*.4f,0,.8f,36);
        Quake(c,born+.05f,.05f,.3f);
        return hit-.15f;
    }

    // ── Crush · abyssal vise (Dark) ──────────────────────────────────────────
    // Two slabs of black volcanic glass rise from wine-dark water either side of
    // the target on a great screw. The screw turns once, the slabs close and
    // fel-green cracks run through them.
    float F61Crush(Casting c)
    {
        c.Tone=null;
        Color glass=Rgb(.08f,.07f,.11f),facet=Rgb(.18f,.13f,.24f),wine=Rgb(.46f,.06f,.16f),rose=Rgb(.72f,.2f,.3f),fel=Rgb(.45f,1,.25f),iron=Rgb(.3f,.07f,.13f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),shut=hit-born;
        foreach(int m in c.Marks){
            float girth=Math.Clamp(F60Tall(m)/1.8f,.9f,1.3f);
            var s=c.Stage(born,Places[m],Heading(c.Line),girth);
            Ground(s,Vector3.Zero,3.6f,wine,rose,true,shut+1.25f);
            // The jaws stand left and right of the lane, clear of the attacker's run.
            for(int side=-1;side<=1;side+=2){
                Vector3 open=new(0,side*1.55f,1.05f),closed=new(0,side*.64f,1.05f);
                var jaw=s.Hub($"Jaw {side}",closed);
                jaw.Path.AddRange([open-SZ*2.6f,open,open,closed,closed+SY*(side*.06f),closed,closed-SZ*2.8f]);
                jaw.PathAt.AddRange([.02f,.3f,shut-.26f,shut,shut+.05f,shut+.6f,shut+.95f]);
                Piece J(Piece p)=>On(p,jaw);
                var slab=J(s.Add($"Slab {side}",Shape.Cylinder,closed,2.3f,.5f,glass,Surface.Runestone,Aim(SY)));
                slab.Segments=6;
                for(int k=-1;k<=1;k+=2){
                    var crag=J(s.Add($"Crag {side}/{k}",Shape.FacetedBlade,closed+new Vector3(k*.45f,0,1.2f),.4f,.9f+.2f*(k+1),facet,Surface.Runestone));
                    crag.Lavish=k>0;
                    var vein=J(s.Streak($"Fel crack {side}/{k}",closed+new Vector3(-.75f*k,-side*.28f,.45f),closed+new Vector3(.5f*k,-side*.28f,1.7f),.3f,fel,.9f));
                    vein.StartAt=shut;vein.FlashEvery=.14f;vein.FlashOn=.1f;vein.JitterDegrees=10;
                }
            }
            // The screw runs behind the target through both jaws and makes one full turn.
            var lift=K9Rise(s,"Lift",Vector3.Zero,2.6f,.02f,.28f,shut+.6f,.35f);
            var axle=new Vector3(.95f,0,.95f);
            var screw=On(s.Hub("Screw",axle),lift);
            screw.Hinge=SY;screw.Turn.AddRange([(0,0),(shut-.26f,0),(shut,360),(shut+.05f,374),(shut+.14f,360)]);
            Piece T(Piece p)=>On(p,screw);
            T(s.Limb("Shaft",axle-SY*2.15f,axle+SY*2.15f,.2f,iron,Surface.Runestone)).Segments=10;
            for(int k=0;k<6;k++){
                var thread=T(s.Add($"Thread {k}",Shape.Torus,axle+SY*(-1.5f+.6f*k),.36f,.36f,k%2==0?wine:iron,Surface.Runestone,Aim(new Vector3(.3f,1,0))));
                thread.Thickness=.3f;thread.Segments=12;thread.Lavish=k%3==2;
            }
            T(s.Limb("Tommy bar",axle+new Vector3(0,2.15f,-.6f),axle+new Vector3(0,2.15f,.6f),.14f,wine,Surface.Runestone));
            T(s.Ovoid("Knob",axle+new Vector3(0,2.15f,.66f),SZ,.26f,.26f,rose,Surface.Plasma));
            var heart=new Vector3(0,0,1.1f);
            Brief(s.Light("Crush",heart,3.6f,Colors.White.Lerp(fel,.5f),Surface.Starburst,1),shut-.02f,.34f,.3f);
            Brief(s.Floor("Fel ring",new(0,0,.14f),4,fel,Surface.Wave,.9f),shut,.5f,.15f);
            Brief(s.Floor("Squeeze",new(0,0,.16f),3.2f,rose,Surface.Wave,.8f),shut+.12f,.5f,.15f).Lavish=true;
            for(int i=0;i<6;i++){
                float along=i%2==0?1:-1,a=i*1.1f;
                var chip=s.Add($"Glass {i}",Shape.FacetedBlade,default,.16f,.5f,i%3==0?facet:glass,Surface.Runestone,new(i*40,30,i*75));
                Arc(chip,heart,new(along*(1.3f+.3f*(i%3)),.5f*MathF.Sin(a),.12f),.9f+.2f*(i%3),8);
                Brief(chip,shut+.01f*i,.5f);chip.SwingDegrees=340;chip.Lavish=i>3;
            }
            for(int i=0;i<3;i++){
                var mist=s.Light($"Wine mist {i}",new(.4f*(i-1),0,.5f),2.2f,wine,Surface.Smoke,.5f);
                Brief(mist,shut+.05f*i,.8f,.5f);mist.Travel=SZ*.9f;mist.Lavish=i==1;
            }
            s.Lasts(shut+1.2f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.45f,5);
        Scatter(fx,c.Pal,Up*.4f,0,.7f,30,true);
        Quake(c,born+.03f,.05f,.3f);
        return hit;
    }

    // ── Quill Bolt · flight quill ────────────────────────────────────────────
    // One long flight feather flies like a javelin, turning on its shaft, and
    // sticks quivering in the target.
    float F62QuillBolt(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color jade=Rgb(.2f,.62f,.42f),gold=Rgb(.9f,.7f,.22f),russet=Rgb(.62f,.26f,.12f);
        float hit=c.Contact,launch=Math.Max(.05f,hit-.26f),fly=hit-launch;
        c.Beats(formed:launch*.6f,act:launch,settle:hit+.06f,end:hit+.7f);
        foreach(int m in c.Marks){
            var line=Places[m]-c.Source;
            float reach=Math.Max(1.4f,new Vector3(line.X,0,line.Z).Length());
            var s=c.Stage(launch,c.Source,Heading(line));
            Vector3 nock=new(.7f,0,1.35f),stuck=new(reach-.45f,0,F60Tall(m)*.6f);
            var quill=s.Hub("Quill",stuck);
            quill.Path.AddRange([nock,stuck,stuck]);quill.PathAt.AddRange([0,fly,fly+.6f]);
            quill.Duration=fly;quill.SwingDegrees=540;quill.SpinAboutForward=true;
            // It quivers where it sticks.
            quill.Animate=(p,t)=>{if(t>fly)p.Node.Basis=p.Node.Basis*new Basis(SY,.16f*MathF.Sin((t-fly)*58)*MathF.Exp(-(t-fly)*7));};
            Piece Q(Piece p)=>On(p,quill);
            Q(s.Limb("Shaft",stuck-SX,stuck+SX*.25f,.07f,gold,Surface.Mint)).Segments=8;
            Q(s.Limb("Point",stuck+SX*.2f,stuck+SX*.52f,.13f,russet,Surface.Ivory,kind:Shape.Cone)).Segments=8;
            // Two crossed vanes that lie along the shaft.
            Q(K9Card(s,"Vane",stuck-SX,.4f,.9f,jade,Surface.Feather,new(0,90,0)));
            Q(K9Card(s,"Cross vane",stuck-SX,.4f,.9f,jade,Surface.Feather,new(90,0,90)));
            Q(K9Card(s,"Barb",stuck-SX*.4f,.24f,.42f,russet,Surface.Feather,new(0,90,0))).Lavish=true;
            var wake=Q(s.Streak("Wake",stuck-SX*2.3f,stuck-SX*.9f,.3f,light,.7f));
            wake.Duration=fly;wake.EndAtDuration=true;wake.FadeOut=.08f;
            Brief(s.Light("Flick",nock,1.2f,light,Surface.Spark,.8f),0,.16f,.4f);
            Brief(s.Light("Strike",stuck+SX*.4f,1.9f,light,Surface.Starburst,.95f),fly-.02f,.2f,.3f);
            Brief(s.Floor("Ring",new(reach,0,.08f),2.2f,main,Surface.Wave,.75f),fly,.4f,.2f).Lavish=true;
            for(int i=0;i<3;i++){
                var fleck=s.Light($"Down {i}",stuck,.5f,i==1?russet:jade,Surface.Feather,.9f);
                Arc(fleck,stuck,stuck+new Vector3(-.5f,.6f*(i-1),-.5f),.6f,8);
                Brief(fleck,fly+.02f*i,.5f);fleck.Lavish=i>0;
            }
            s.Lasts(fly+.6f);
        }
        return launch;
    }

    // ── Heartnest · down nest ────────────────────────────────────────────────
    // A twig nest weaves itself before the party around a glowing egg. The egg
    // warms, opens along a seam of light and a tuft of down drifts to each ally.
    float F62Heartnest(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color leaf=Rgb(.24f,.56f,.2f),straw=Rgb(.8f,.64f,.26f),twig=Rgb(.46f,.34f,.18f),rose=Rgb(.86f,.42f,.5f),blush=Rgb(.7f,.36f,.42f),down=Rgb(.95f,.9f,.86f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),crack=hit-.3f-born,land=hit-born;
        c.Beats(formed:born+.45f,act:hit-.3f,settle:hit+.1f,end:hit+.95f);
        var face=c.Facing.Normalized();
        var seat=K9Open(c.Centre+face*1.7f+new Vector3(0,0,-.5f),1.2f,face);
        const float size=1.15f;
        var s=c.Stage(born,seat,Heading(face),size);
        s.Floor("Shade",new(0,0,.05f),3,Rgb(.03f,.04f,.02f),Surface.Veil,.6f).Blend=Blend.Alpha;
        var moss=s.Floor("Moss",new(0,0,.07f),3.2f,leaf*.6f,Surface.Stud,.45f);
        moss.FadeIn=.2f;moss.GrowFrom=.3f;moss.Duration=.3f;
        for(int j=0;j<3;j++){
            var coil=s.Add($"Coil {j}",Shape.Torus,new(0,0,.12f+.17f*j),1.7f+.2f*(j%2),1.7f+.2f*(j%2),j==1?straw:twig,Surface.Bark);
            coil.Thickness=.17f;coil.Segments=20;Sculpt.Sprout(coil,.04f+.1f*j,.25f,.2f);
        }
        for(int i=0;i<10;i++){
            float a=i*MathF.Tau/10,b=a+1.1f;
            var stick=s.Limb($"Twig {i}",new(.92f*MathF.Cos(a),.92f*MathF.Sin(a),.14f),new(1.02f*MathF.Cos(b),1.02f*MathF.Sin(b),.56f),.08f,i%2==0?straw:twig,Surface.Bark);
            Sculpt.Sprout(stick,.1f+.03f*i,.2f,.1f);stick.Lavish=i%2==1;
        }
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.5f;
            var blade=K9Card(s,$"Leaf {i}",new(MathF.Cos(a),MathF.Sin(a),.4f),.5f,.72f,leaf,Surface.Leaf,new(-42,0,Mathf.RadToDeg(a)-90));
            Sculpt.Sprout(blade,.3f+.04f*i,.2f,.1f);blade.Lavish=i%2==1;
        }
        var egg=s.Ovoid("Egg",new(0,0,.6f),SZ,.64f,.8f,rose,Surface.Plasma);
        Sculpt.Sprout(egg,.3f,.25f,.2f);
        // The cap lifts back on a hinge as the seam opens.
        var lid=s.Hub("Lid hinge",new(-.26f,0,.84f));
        lid.StartAt=.3f;lid.GrowFrom=.2f;lid.Duration=.25f;
        lid.Hinge=SY;lid.Turn.AddRange([(0,0),(crack-.34f,0),(crack-.2f,-58)]);
        On(s.Ovoid("Cap",new(0,0,.88f),SZ,.52f,.44f,blush,Surface.Plasma),lid);
        Brief(s.Streak("Seam",new(.33f,0,.3f),new(.3f,0,1),.22f,light,.95f),crack-.12f,.3f,.4f);
        var glow=s.Light("Warmth",new(0,0,.7f),1.7f,light,Surface.Corona,.6f);
        glow.StartAt=.35f;glow.FadeIn=.3f;glow.Sizes.AddRange([(0,1),(crack-.5f,1),(crack-.3f,1.9f),(crack+.2f,1.2f)]);
        Brief(s.Light("Hatch",new(0,0,.9f),3,light,Surface.Starburst,.9f),crack-.03f,.3f,.3f);
        s.Lasts(land+.9f);

        var top=W(seat)+SZ*(.95f*size);
        var air=c.Stage(born+crack,Vector3.Zero);
        int n=0;
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            var chest=foot+SZ*1.1f;
            var tuft=air.Light($"Down {m}",top,.8f,down,Surface.Feather,.95f);
            Arc(tuft,top,chest,1.1f+.2f*(n%2),10);Brief(tuft,.02f*n,.3f-.02f*n,.6f);
            var trail=air.Light($"Down light {m}",top,.9f,light,Surface.Spark,.7f);
            trail.Path.AddRange(tuft.Path);Brief(trail,.02f*n,.3f-.02f*n,.6f);trail.Lavish=true;
            Brief(air.Light($"Warm {m}",chest,2.2f,rose.Lerp(Colors.White,.4f),Surface.Corona,.7f),.3f,.5f,.4f);
            Brief(air.Floor($"Rest {m}",foot+SZ*.08f,2.6f,main,Surface.Wave,.8f),.3f,.5f,.2f);
            var fleck=air.Light($"Fleck {m}",foot+SZ*.4f,.5f,down,Surface.Feather,.8f);
            Brief(fleck,.32f,.6f);fleck.Travel=SZ*1.4f;fleck.Lavish=true;
            n++;
        }
        air.Lasts(.95f);
        return hit-.3f;
    }

    // ── Swift Flight · feather kite ──────────────────────────────────────────
    // A kite of feathers and twigs lifts off beside the caster and climbs its
    // string in a spiral. Each loop sends a draught under one ally.
    float F62SwiftFlight(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color jade=Rgb(.2f,.62f,.42f),cream=Rgb(.6f,.56f,.46f),sky=Rgb(.4f,.66f,.92f),twig=Rgb(.5f,.4f,.24f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),climb=hit-born;
        c.Beats(formed:born+.3f,act:born+.34f,settle:hit+.1f,end:hit+.95f);
        // Upstage of the caster: behind the party is off the frame.
        var seat=K9Open(c.Source+new Vector3(0,0,-1.9f),1.2f,new Vector3(0,0,-1));
        var s=c.Stage(born,seat);
        Vector3 Spiral(float t){float a=t*MathF.Tau*2.5f,r=.35f+.5f*t;return new(r*MathF.Cos(a),r*MathF.Sin(a),.5f+2.9f*t);}
        var peg=new Vector3(0,0,.06f);
        Brief(s.Floor("Lift-off",new(0,0,.06f),2.4f,main,Surface.Wave,.6f),0,.6f,.3f);
        s.Add("Peg",Shape.Cone,new(0,0,.14f),.18f,.3f,twig,Surface.Bark).Segments=8;
        var crown=Spiral(1);
        var kite=s.Hub("Kite",crown);
        for(int k=0;k<=20;k++){kite.Path.Add(Spiral(k/20f));kite.PathAt.Add(.12f+(climb-.12f)*k/20f);}
        kite.Path.Add(crown+new Vector3(.6f,0,2.2f));kite.PathAt.Add(climb+.75f);
        kite.GrowFrom=.3f;kite.Duration=.3f;
        kite.Animate=(p,t)=>p.Node.Basis=p.Node.Basis*new Basis(SZ,t*3.2f);
        Piece K(Piece p)=>On(p,kite);
        K(s.Limb("Spine",crown-SZ*.62f,crown+SZ*.62f,.05f,twig,Surface.Bark));
        K(s.Limb("Spar",crown+new Vector3(0,-.44f,.14f),crown+new Vector3(0,.44f,.14f),.05f,twig,Surface.Bark));
        // Four feathers make the diamond: jade above and below, cream to the sides.
        K(K9Card(s,"Top feather",crown+SZ*.1f,.5f,.56f,jade,Surface.Feather,new(0,0,90)));
        K(K9Card(s,"Tail feather",crown+SZ*.1f,.5f,.74f,jade,Surface.Feather,new(180,0,90)));
        K(K9Card(s,"Left feather",crown+SZ*.14f,.42f,.46f,cream,Surface.Feather,new(0,90,90)));
        K(K9Card(s,"Right feather",crown+SZ*.14f,.42f,.46f,cream,Surface.Feather,new(0,90,-90)));
        for(int j=0;j<3;j++)
            K(K9Card(s,$"Streamer {j}",crown-SZ*(.8f+.34f*j),.2f,.3f,sky,Surface.Feather,new(180,0,90))).Lavish=j>0;
        K(s.Light("Kite light",crown,1.4f,light,Surface.Corona,.45f));
        // The string is one unit long and is stretched from the peg to the kite every frame.
        var cord=s.Streak("String",peg,peg+SX,.05f,cream,.8f);
        cord.Duration=climb+.2f;cord.EndAtDuration=true;cord.FadeOut=.15f;
        cord.Animate=(p,t)=>{
            var d=kite.Node.Position-peg;
            float span=Math.Max(.05f,d.Length());
            var x=d/span;
            var y=(Math.Abs(x.Z)<.95f?SZ:SY).Cross(x).Normalized();
            p.Node.Position=peg+d*.5f;p.Node.Basis=new Basis(x*span,y,x.Cross(y));
        };
        s.Lasts(climb+.8f);

        var air=c.Stage(born,Vector3.Zero);
        int n=c.Marks.Length,order=0;
        foreach(int m in c.Marks){
            float at=.3f+(climb-.3f)*(order+1)/n;
            // The stage is unturned, so its axes are those of W.
            var high=W(seat)+Spiral(Math.Clamp((at-.12f)/(climb-.12f),0,1));
            var foot=W(Places[m]);
            Brief(air.Streak($"Draught {m}",high,foot+SZ*.3f,.3f,sky,.6f),at-.1f,.3f,.6f).Lavish=true;
            var ring=air.Add($"Lift {m}",Shape.Torus,foot+SZ*.15f,1.5f,1.5f,sky,Surface.Plain,default,.5f);
            ring.Thickness=.05f;ring.Segments=24;Brief(ring,at,.5f,.6f);ring.Travel=SZ*1.3f;
            Brief(air.Streak($"Updraft {m}",foot+new Vector3(.3f,0,.1f),foot+new Vector3(.3f,0,1.7f),.26f,light,.7f),at+.03f,.4f,.4f);
            Brief(air.Floor($"Footing {m}",foot+SZ*.08f,2.4f,main,Surface.Wave,.8f),at,.45f,.2f);
            Brief(air.Light($"Quickened {m}",foot+SZ*1.1f,2,light,Surface.Corona,.6f),at,.45f,.4f).Lavish=true;
            order++;
        }
        air.Lasts(climb+.6f);
        return born+.3f;
    }

    // ── Wing Shelter · pinion dome ───────────────────────────────────────────
    // Great pinion feathers stand up around the party from a nest of twigs and
    // fold over on their quill hinges. A warm updraft rises under each ally,
    // then the feathers open and fall away.
    float F62WingShelter(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color jade=Rgb(.2f,.6f,.42f),russet=Rgb(.62f,.28f,.12f),cream=Rgb(.6f,.56f,.44f),twig=Rgb(.44f,.32f,.18f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),fold=hit-born,open=fold+.55f;
        c.Beats(formed:born+.7f,act:hit-.26f,settle:hit+.1f,end:hit+1.3f);
        float round=Math.Clamp(c.Spread*.72f,2.2f,2.8f),tall=Math.Min(3.4f,round+.5f);
        // The party stands near the bottom edge: the nest is smaller and sits upstage, so its near side
        // closes just past the feet of the ally nearest the camera and stays in view.
        float near=c.Marks.Max(m=>Places[m].Z)+.8f;
        var seat=c.Centre+new Vector3(0,0,c.Who.Enemy?0:Math.Clamp(near-round-c.Centre.Z,-1.2f,0));
        var s=c.Stage(born,seat);
        s.Floor("Nest shade",new(0,0,.05f),round*2.1f,Rgb(.04f,.03f,.02f),Surface.Veil,.55f).Blend=Blend.Alpha;
        var warm=s.Floor("Warm air",new(0,0,.07f),round*2.05f,main*.6f,Surface.Stud,.4f);
        warm.FadeIn=.3f;warm.GrowFrom=.4f;warm.Duration=.4f;
        const int count=12;
        for(int i=0;i<count;i++){
            float a=i*MathF.Tau/count+.26f,b=a+MathF.Tau/count;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var root=radial*round+SZ*.1f;
            var stick=s.Limb($"Twig {i}",root,new Vector3(MathF.Cos(b),MathF.Sin(b),0)*round+SZ*(.12f+.1f*(i%2)),.12f,i%2==0?twig:russet,Surface.Bark);
            Sculpt.Sprout(stick,.03f*i,.25f,.2f);stick.Lavish=i%3==2;
            // The third of the ring nearest the camera stays open, so the party is never hidden.
            if(radial.Y<-.4f)continue;
            var hinge=s.Hub($"Pinion {i}",root);
            hinge.Hinge=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
            hinge.StartAt=.2f+.04f*i;hinge.GrowFrom=.12f;hinge.Duration=.3f;
            float t0=hinge.StartAt;
            // A little outward while it stands, over the party on the hit, laid outward as it falls away:
            // not quite flat, so the tips stay inside the left edge.
            hinge.Turn.AddRange([(0,12),(fold-.26f-t0,12),(fold-t0,-56),(fold+.06f-t0,-50),(open-t0,-52),(open+.4f-t0,60)]);
            On(s.Limb($"Quill {i}",root,root+SZ*tall,.12f,cream,Surface.Ivory,kind:Shape.Cone),hinge).Segments=8;
            float turn=Mathf.RadToDeg(a)-90;
            On(K9Card(s,$"Vane {i}",root+SZ*.5f,1.15f,tall-.6f,jade,Surface.Feather,new(0,0,turn)),hinge);
            On(K9Card(s,$"Tip {i}",root-radial*.03f+SZ*(tall-1.15f),.8f,1.1f,russet,Surface.Feather,new(0,0,turn)),hinge);
        }
        Brief(s.Light("Shelter",new(0,0,2.2f),round*2.2f,light,Surface.Corona,.5f),fold-.05f,.7f,.5f);
        Brief(s.Floor("Close ring",new(0,0,.1f),round*2.1f,main,Surface.Wave,.8f),fold,.5f,.3f);
        s.Lasts(open+.6f);
        foreach(int m in c.Marks){
            var lift=c.Stage(hit,Places[m]);
            Brief(lift.Floor("Warm floor",new(0,0,.07f),2.4f,main*.7f,Surface.Stud,.5f),0,.7f,.4f);
            Brief(lift.Light("Sheltered",new(0,0,1.1f),2.3f,light,Surface.Corona,.65f),0,.55f,.4f);
            for(int j=0;j<2;j++){
                var ring=lift.Add($"Updraft {j}",Shape.Torus,new(0,0,.15f),1.5f,1.5f,cream,Surface.Plain,default,.5f);
                ring.Thickness=.05f;ring.Segments=24;Brief(ring,.12f*j,.55f,.6f);ring.Travel=SZ*1.5f;ring.Lavish=j==1;
            }
            for(int j=0;j<2;j++){
                var fluff=lift.Light($"Down {j}",new(.4f*(j*2-1),.2f,.3f),.5f,Rgb(.95f,.9f,.8f),Surface.Feather,.85f);
                Brief(fluff,.05f+.1f*j,.7f);fluff.Travel=SZ*1.6f;fluff.Lavish=true;
            }
            lift.Lasts(.8f);
        }
        return hit-.26f;
    }

    // ── Sky Return · halo perch (Light) ──────────────────────────────────────
    // A white marble post with a gold ring perch rises upstage of the party.
    // One huge gold feather descends through the ring, and where its tip touches
    // the floor pale light runs out to each ally.
    float F62SkyReturn(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color marble=Rgb(.6f,.58f,.54f),shade=Rgb(.46f,.45f,.44f),gold=Rgb(.95f,.72f,.2f),sky=Rgb(.62f,.82f,.98f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),touch=hit-.22f-born,land=hit-born;
        c.Beats(formed:born+.5f,act:hit-.4f,settle:hit+.12f,end:hit+1.25f);
        var seat=K9Open(c.Centre+new Vector3(0,0,-2.7f),1.2f,new Vector3(0,0,-1));
        var s=c.Stage(born,seat);
        Ground(s,Vector3.Zero,2.8f,main,light,false,land+1.2f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3.6f,.05f,.38f,land+.6f,.4f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Add("Plinth",Shape.Cylinder,new(0,0,.16f),1.05f,.32f,shade,Surface.Masonry)).Segments=8;
        R(s.Limb("Post",new(0,0,.3f),new(0,0,2.5f),.42f,marble,Surface.Masonry)).Segments=10;
        var collar=R(s.Add("Capital",Shape.Torus,new(0,0,2.5f),.6f,.6f,shade,Surface.Masonry));
        collar.Thickness=.4f;
        R(s.Ovoid("Finial",new(0,0,2.68f),SZ,.4f,.3f,marble,Surface.Masonry));
        // The ring hangs level on a bracket, toward the camera, so the feather can come down through it.
        var hoop=new Vector3(.95f,-.25f,2.6f);
        R(s.Limb("Bracket",new(.1f,0,2.4f),hoop-new Vector3(.52f,-.1f,0),.1f,gold,Surface.Mint));
        var perch=R(s.Add("Ring perch",Shape.Torus,hoop,1.15f,1.15f,gold,Surface.Mint));
        perch.Thickness=.12f;perch.Segments=24;
        R(s.Light("Halo",hoop,2.2f,gold,Surface.Corona,.55f)).StartAt=.4f;
        var tip=new Vector3(hoop.X,hoop.Y,0);
        var plume=s.Hub("Feather",tip);
        plume.StartAt=.5f;
        plume.Path.AddRange([tip+SZ*5.6f,tip,tip,tip+SZ*6.2f]);plume.PathAt.AddRange([0,touch-.5f,land+.05f,land+.5f]);
        Piece F(Piece p)=>On(p,plume);
        F(s.Limb("Quill",tip+SZ*3.3f,tip+SZ*.04f,.14f,gold,Surface.Mint,kind:Shape.Cone)).Segments=8;
        F(K9Card(s,"Vane",tip+SZ*.7f,1,2.6f,gold,Surface.Feather,Vector3.Zero));
        F(K9Card(s,"Cross vane",tip+SZ*.7f,1,2.6f,gold,Surface.Feather,new(0,0,90))).Lavish=true;
        F(s.Light("Gilt",tip+SZ*2,2.4f,gold,Surface.Corona,.5f));
        Brief(s.Light("Touch",tip+SZ*.3f,3.2f,Colors.White.Lerp(sky,.4f),Surface.Starburst,1),touch-.02f,.34f,.3f);
        Brief(s.Floor("Ripple",tip+SZ*.1f,4,sky,Surface.Wave,.85f),touch,.5f,.15f);
        s.Lasts(land+1.2f);

        // The stage is unturned, so its axes are those of W.
        var spring=W(seat)+tip+SZ*.12f;
        var air=c.Stage(born+touch,Vector3.Zero);
        int n=0;
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            Brief(air.Streak($"Runner {m}",spring,foot+SZ*.12f,.5f,sky,.9f),.02f*n,.26f,.5f);
            var seal=air.Floor($"Seal {m}",foot+SZ*.09f,2.6f,gold,Surface.Sundial,.85f);
            seal.StartAt=.2f;seal.FadeIn=.08f;seal.SpinDegreesPerSecond=40;seal.Duration=.9f;seal.EndAtDuration=true;seal.FadeOut=.3f;
            Brief(air.Streak($"Raising {m}",foot+SZ*.1f,foot+SZ*3,1,Colors.White.Lerp(gold,.5f),.8f),.22f,.5f,.4f);
            Brief(air.Light($"Returned {m}",foot+SZ*1.1f,2.4f,sky.Lerp(Colors.White,.4f),Surface.Corona,.7f),.22f,.55f,.4f);
            var mote=air.Light($"Gold down {m}",foot+SZ*.4f,.5f,gold,Surface.Feather,.9f);
            Brief(mote,.26f,.7f);mote.Travel=SZ*1.7f;mote.Lavish=true;
            n++;
        }
        air.Lasts(1.2f);
        return hit-.4f;
    }
}
