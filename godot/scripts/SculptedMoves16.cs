using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The own moves of the Hive Wasp (48), the Hive Sentinel (49) and the Sand Scarab (50).
// The wasp's nest comes apart into weapons: paper comb, banded chitin and needles.
// The sentinel is the armoured gate of the hive: black and emerald plate, amber resin.
// The scarab is a desert jewel that digs: gold and lapis shell, sandstone and sand.
public partial class Valley
{
    static Sculptor[] Moves16Table()=>[
        new("kind:48:0","saw mandibles",(v,c)=>v.F48MandibleNip(c),.06f,CastMode.Close),
        new("kind:48:1:Pounce","banded javelin",(v,c)=>v.F48DiveSting(c),.1f,CastMode.Close),
        new("kind:48:1:Plague","needle sac",(v,c)=>v.F48ToxicJab(c),.07f),
        new("kind:48:1:Volley","drone trio",(v,c)=>v.F48DroneDart(c),.09f),
        new("kind:48:2:Execute","queen wasp",(v,c)=>v.F48QueenSting(c),.2f,CastMode.Close),
        new("kind:49:0","hooked foreleg",(v,c)=>v.F49HookClaw(c),.06f,CastMode.Close),
        new("kind:49:1:Guard","wing cases",(v,c)=>v.F49WingCase(c),0),
        new("kind:49:1:Mark","rasp board",(v,c)=>v.F49HiveAlarm(c),.06f),
        new("kind:49:2:Bastion","comb wall",(v,c)=>v.F49ShellVault(c),.2f),
        new("kind:49:2:Meteor","eclipse orb",(v,c)=>v.F49SunStone(c),.26f),
        new("kind:50:0","shovel plate",(v,c)=>v.F50ShellCharge(c),.07f,CastMode.Close),
        new("kind:50:1:Dig","sand ball",(v,c)=>v.F50Sunroller(c),.06f),
        new("kind:50:1:Bash","forked ram horn",(v,c)=>v.F50HornRam(c),.13f,CastMode.Close),
        new("shelf:kind:50:1:Strip","spinning top",(v,c)=>v.F50SandBlast(c),.08f),
        new("kind:50:2:Prison","amber casing",(v,c)=>v.F50AmberTomb(c),.18f)];

    // Flat unit vector to the left of a flat direction, in world axes.
    static Vector3 F48Left(Vector3 dir)=>new(dir.Z,0,-dir.X);
    // A basis whose local +X looks along a direction while its +Z stays as upright as it can, in stage axes.
    static Basis F48Look(Vector3 forward)
    {
        var x=forward.Normalized();
        var y=SZ.Cross(x);
        y=y.LengthSquared()<1e-4f?SY:y.Normalized();
        return new Basis(x,y,x.Cross(y));
    }
    // The basis a limb takes when its length runs along a direction.
    static Basis F48Aim(Vector3 d)
    {
        var e=Aim(d);
        return new Basis(SZ,Mathf.DegToRad(e.Z))*new Basis(SY,Mathf.DegToRad(e.Y))*new Basis(SX,Mathf.DegToRad(e.X));
    }
    // Feet of the caster's own side, at most five. Enemy units have negative ids.
    Vector3[] F48Side(Casting c)=>Places.Where(unit=>(unit.Key<0)==c.Who.Enemy).Select(unit=>unit.Value).Take(5).ToArray();
    // A dark stain under a small piece.
    static void F48Stain(Sculpt s,Vector3 at,float size,float alpha=.65f)
    {
        var stain=s.Floor("Stain",at,size,Rgb(.03f,.03f,.04f),Surface.Veil,alpha);
        stain.Blend=Blend.Alpha;stain.FadeIn=.1f;
    }

    // ── Hive Wasp · Mandible Nip · saw mandibles ─────────────────────────────
    // Two serrated yellow mandibles open sideways around the target and scissor
    // shut on the blow.
    float F48MandibleNip(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color yellow=Rgb(.92f,.72f,.1f),black=Rgb(.09f,.08f,.1f),blue=Rgb(.3f,.5f,.9f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.34f),grab=hit-born;
        foreach(int m in c.Marks){
            float chest=Math.Clamp(bodies[m]*.55f,.8f,1.5f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            F48Stain(s,new(0,0,.05f),2.4f);
            for(int side=-1;side<=1;side+=2){
                var root=new Vector3(-.85f,side*.22f,chest);
                var jaw=s.Hub($"Jaw {side}",root);
                jaw.Hinge=SZ;
                jaw.Turn.AddRange([(0,side*34),(grab-.09f,side*34),(grab,-side*7),(grab+.08f,-side*2),(grab+.22f,side*22)]);
                jaw.Sizes.AddRange([(0,.3f),(.12f,1)]);
                Vector3[] arc=[root,root+new Vector3(.45f,side*.6f,.05f),root+new Vector3(1.05f,side*.7f,.02f),root+new Vector3(1.55f,side*.3f,-.03f)];
                for(int j=1;j<arc.Length;j++){
                    var blade=On(s.Limb($"Mandible {side}/{j}",arc[j-1],arc[j],.36f-.07f*j,yellow,Surface.Ivory,kind:j==arc.Length-1?Shape.Cone:Shape.Cylinder),jaw);
                    blade.StartAt=.02f*j;
                    // Saw teeth along the inner edge.
                    for(int k=0;k<2;k++){
                        var seat=arc[j-1].Lerp(arc[j],.3f+.4f*k);
                        var tooth=On(s.Limb($"Tooth {side}/{j}/{k}",seat,seat+new Vector3(.03f,-side*.26f,0),.15f,black,Surface.Runestone,kind:Shape.Cone),jaw);
                        tooth.Segments=6;tooth.StartAt=.02f*j+.02f;tooth.Lavish=k==1;
                    }
                }
                On(s.Ovoid($"Socket {side}",root,SZ,.44f,.44f,black,Surface.Runestone),jaw);
                On(s.Ovoid($"Sheen {side}",arc[1],SZ,.32f,.3f,blue,Surface.Plasma),jaw);
                Brief(s.Streak($"Shear {side}",new(-.5f,side*.75f,chest),new(.55f,-side*.25f,chest),.42f,side<0?main:light,.9f),grab-.04f,.2f,.5f);
            }
            Brief(s.Light("Bite",new(0,0,chest),2.2f,light,Surface.Starburst,.95f),grab-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.1f),2.8f,main,Surface.Wave,.85f),grab,.4f,.2f).Lavish=true;
            for(int i=0;i<3;i++){
                float a=i*2.1f+.4f;
                var chip=s.Add($"Chip {i}",Shape.BevelBlock,default,.16f,.1f,i==1?blue:yellow,Surface.Ivory,new(i*40,25,i*70));
                Arc(chip,new(0,0,chest),new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.6f,8);
                Brief(chip,grab+.01f*i,.36f);chip.SwingDegrees=260;chip.Lavish=i>0;
            }
            s.Lasts(grab+.45f);
        }
        return hit;
    }

    // ── Hive Wasp · Dive Sting · banded javelin ──────────────────────────────
    // A hexagonal plate of comb rises under the target. As the wasp thrusts, a
    // banded javelin drops beside it and pins the target to the plate. The shaft
    // quivers, the plate crumbles and the javelin tips over.
    float F48DiveSting(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color yellow=Rgb(.93f,.74f,.1f),black=Rgb(.08f,.07f,.09f),paper=Rgb(.5f,.5f,.54f),cell=Rgb(.3f,.3f,.36f),venom=Rgb(.45f,.95f,.25f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.62f),grab=hit-born,crumble=grab+.5f;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line));
            Ground(s,Vector3.Zero,2.3f,main,light,false,grab+.95f);
            // The plate of comb: a six-sided slab with seven cells.
            var rise=s.Hub("Rise",default);
            rise.Path.AddRange([-SZ*.6f,Vector3.Zero]);rise.PathAt.AddRange([.04f,.2f]);
            var plate=On(s.Add("Comb plate",Shape.Cylinder,new(0,0,.1f),2.3f,.2f,paper,Surface.Runestone),rise);
            plate.Segments=6;plate.Duration=crumble;plate.EndAtDuration=true;plate.FadeOut=.05f;
            for(int i=0;i<7;i++){
                float a=i*MathF.Tau/6,far=i==6?0:.68f;
                var rim=On(s.Add($"Cell {i}",Shape.Torus,new(far*MathF.Cos(a),far*MathF.Sin(a),.21f),.6f,.6f,cell,Surface.Runestone),rise);
                rim.Thickness=.14f;rim.Segments=6;rim.StartAt=.06f+.02f*i;rim.Duration=crumble-rim.StartAt;rim.EndAtDuration=true;rim.FadeOut=.05f;rim.Lavish=i%2==1;
            }
            // The javelin: built up its own axis from the point, which is its pivot.
            var point=new Vector3(-.15f,.34f,.2f);
            var up=new Vector3(-.28f,.18f,1).Normalized();
            var shaft=s.Hub("Javelin",point);
            shaft.StartAt=grab-.16f;
            shaft.Path.AddRange([point+up*6,point]);shaft.PathAt.AddRange([0,.16f]);
            shaft.Hinge=SX;
            shaft.Turn.AddRange([(0,0),(.16f,0),(.2f,6),(.25f,-5),(.3f,3),(.36f,-2),(.42f,0),(.68f,0),(.94f,-74)]);
            Piece J(Piece q)=>On(q,shaft);
            J(s.Limb("Head",point+up*.62f,point,.3f,black,Surface.Runestone,kind:Shape.Cone)).Segments=8;
            J(s.Ovoid("Venom bead",point+up*.1f,up,.2f,.3f,venom,Surface.Plasma));
            for(int k=0;k<6;k++){
                var band=J(s.Limb($"Band {k}",point+up*(.6f+.46f*k),point+up*(1.06f+.46f*k),.17f,k%2==0?yellow:black,Surface.Ivory));
                band.Segments=10;
            }
            J(s.Limb("Butt",point+up*3.36f,point+up*3.8f,.3f,paper,Surface.Runestone,kind:Shape.Cone)).Segments=8;
            J(s.Light("Venom glow",point+up*.2f,.9f,venom,Surface.Spark,.9f));
            Brief(s.Streak("Dive",point+up*5.5f,point,.7f,light,.85f),grab-.15f,.26f,.4f);
            Brief(s.Light("Pinned",point+SZ*.5f,2.6f,light,Surface.Starburst,.95f),grab-.02f,.26f,.3f);
            Brief(s.Floor("Venom splash",point with{Z=.24f},2.2f,venom,Surface.Wave,.85f),grab,.5f,.2f);
            Brief(s.Floor("Shock",new(0,0,.14f),3.4f,main,Surface.Wave,.85f),grab,.45f,.2f).Lavish=true;
            // The plate breaks up.
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.5f;
                var chunk=s.Add($"Comb chunk {i}",Shape.BevelBlock,default,.5f,.2f,i%2==0?paper:cell,Surface.Runestone,new(i*35,15,i*60));
                Arc(chunk,new(.6f*MathF.Cos(a),.6f*MathF.Sin(a),.15f),new(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),.1f),.5f+.15f*(i%3),8);
                Brief(chunk,crumble+.01f*i,.42f);chunk.SwingDegrees=200;chunk.Lavish=i>3;
            }
            var dust=s.Light("Paper dust",new(0,0,.4f),2.2f,Rgb(.5f,.5f,.52f),Surface.Smoke,.45f);
            Brief(dust,crumble,.6f,.5f);dust.Travel=SZ*.6f;
            s.Lasts(grab+1);
        }
        return hit;
    }

    // ── Hive Wasp · Toxic Jab · needle sac ───────────────────────────────────
    // A swollen amber venom sac lowers on a paper stalk over the enemy line with
    // a hollow needle for each foe. It contracts once and a drop leaves every
    // needle onto the foe below it.
    float F48ToxicJab(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color amber=Rgb(.92f,.56f,.1f),deep=Rgb(.58f,.3f,.06f),paper=Rgb(.5f,.5f,.54f),acid=Rgb(.55f,.95f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.92f),land=hit-born,squeeze=land-.16f;
        c.Beats(formed:born+.42f,act:hit-.2f,settle:hit+.1f,end:hit+1.05f);
        var s=c.Stage(born,Vector3.Zero);
        // The sac follows the widest spread of the line.
        var along=c.Marks.SelectMany(one=>c.Marks.Select(other=>Places[other]-Places[one])).MaxBy(d=>d.LengthSquared());
        along.Y=0;
        if(along.LengthSquared()<.5f)along=F48Left(K9Dir(c));
        var axis=W(along.Normalized());
        float span=Math.Clamp(along.Length()+1.6f,2.2f,5.2f),high=c.Who.Enemy?3.1f:3.5f;
        var middle=W(c.Centre);
        var hang=middle+SZ*high;
        var shade=s.Floor("Shadow",middle+SZ*.05f,span+1.2f,Rgb(.03f,.04f,.02f),Surface.Veil,.5f);
        shade.Blend=Blend.Alpha;shade.FadeIn=.3f;
        var lower=s.Hub("Lower",hang);
        lower.Path.AddRange([hang+SZ*3.2f,hang,hang,hang+SZ*3.4f]);
        lower.PathAt.AddRange([.03f,.4f,land+.5f,land+.9f]);
        Piece L(Piece q)=>On(q,lower);
        L(s.Limb("Stalk",hang+SZ*.5f,hang+SZ*4.4f,.26f,paper,Surface.Bark));
        for(int i=0;i<3;i++){
            var collar=L(s.Add($"Collar {i}",Shape.Cylinder,hang+SZ*(.62f+.2f*i),1.05f-.26f*i,.18f,paper,Surface.Runestone));
            collar.Segments=6;
        }
        var sac=L(s.Ovoid("Sac",hang,axis,1.35f,span,amber,Surface.Plasma));
        sac.UvScroll=new(.05f,.02f);
        sac.Sizes.AddRange([(0,1),(squeeze-.14f,1.07f),(squeeze,.84f),(squeeze+.28f,1)]);
        var swell=L(s.Ovoid("Venom light",hang,axis,1.5f,span+.15f,main,Surface.Plasma,.3f));
        swell.UvScroll=new(.08f,.05f);
        swell.Sizes.AddRange([(0,1),(squeeze-.14f,1.07f),(squeeze,.84f),(squeeze+.28f,1)]);
        for(int k=-1;k<=1;k++){
            var seam=L(s.Add($"Seam {k}",Shape.Torus,hang+axis*(k*span*.27f),k==0?1.38f:1.18f,1.2f,deep,Surface.Plasma,Aim(axis)));
            seam.Thickness=.07f;seam.Segments=20;seam.Lavish=k!=0;
        }
        L(s.Limb("Keel",hang-axis*(span*.38f)-SZ*.56f,hang+axis*(span*.38f)-SZ*.56f,.24f,deep,Surface.Plasma));
        int n=0;
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            float reach=Math.Clamp((feet-middle).Dot(axis),-span*.4f,span*.4f);
            var root=hang+axis*reach-SZ*.55f;
            var tip=new Vector3(Mathf.Lerp(root.X,feet.X,.6f),Mathf.Lerp(root.Y,feet.Y,.6f),root.Z-.75f);
            var needle=L(s.Limb($"Needle {m}",root,tip,.2f,paper,Surface.Ivory,kind:Shape.Cone));
            needle.Segments=8;needle.StartAt=.25f+.04f*n;
            L(s.Ovoid($"Gland {m}",root,SZ,.34f,.3f,deep,Surface.Plasma)).StartAt=.25f+.04f*n;
            var bead=L(s.Light($"Bead {m}",tip,.5f,acid,Surface.Spark,.9f));
            bead.StartAt=squeeze-.2f;bead.FadeIn=.15f;
            // The drop leaves on the squeeze and lands on the hit.
            var crown=feet+SZ*Math.Clamp(bodies[m]*.8f,1,2.2f);
            var drop=s.Ovoid($"Drop {m}",tip,SZ,.26f,.42f,acid,Surface.Plasma,.9f);
            drop.Path.AddRange([tip,crown]);
            Brief(drop,squeeze,land-squeeze+.02f);drop.FadeOut=.03f;
            Brief(s.Streak($"Thread {m}",tip,crown,.16f,acid,.7f),squeeze+.04f,land-squeeze+.1f,.5f).Lavish=true;
            Brief(s.Light($"Splash {m}",crown,2,acid,Surface.Starburst,.9f),land-.01f,.26f,.3f);
            Brief(s.Floor($"Pool {m}",feet+SZ*.09f,2.6f,acid,Surface.Wave,.8f),land,.55f,.2f);
            var taint=s.Floor($"Taint {m}",feet+SZ*.06f,2.2f,Rgb(.03f,.07f,.02f),Surface.Veil,.6f);
            taint.Blend=Blend.Alpha;taint.StartAt=land;taint.FadeIn=.1f;
            var fume=s.Light($"Fume {m}",feet+SZ*.7f,2,acid*.7f,Surface.Smoke,.45f);
            Brief(fume,land+.05f,.8f,.6f);fume.Travel=SZ*.9f;fume.Lavish=true;
            n++;
        }
        Brief(s.Light("Squeeze",hang,span+1.5f,light,Surface.Corona,.6f),squeeze-.05f,.3f,.6f);
        s.Lasts(land+.95f);
        return born+squeeze;
    }

    // ── Hive Wasp · Drone Dart · drone trio (Dark) ───────────────────────────
    // Three drones of obsidian hatch from three cells in a plate of black comb
    // beside the caster. They fly a pass along the enemy line stabbing each foe,
    // wheel together and fly the second pass back.
    float F48DroneDart(Casting c)
    {
        c.Tone=null;
        Color obsidian=Rgb(.08f,.07f,.11f),glass=Rgb(.17f,.14f,.22f),wine=Rgb(.58f,.07f,.17f),fel=Rgb(.45f,1,.25f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),pass=hit-born;
        c.Beats(formed:born+.42f,act:hit-.28f,settle:hit+.3f,end:hit+1.1f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*1.5f+new Vector3(0,0,-1.1f),1.2f,dir);
        var s=c.Stage(born,Vector3.Zero);
        var home=W(seat);
        Ground(s,home,2.4f,wine,fel,false,pass+1.05f);
        var plate=s.Add("Black comb",Shape.Cylinder,home+SZ*.16f,2.2f,.3f,obsidian,Surface.Runestone);
        plate.Segments=6;
        plate.Path.AddRange([home-SZ*.6f,home+SZ*.16f]);plate.PathAt.AddRange([.03f,.2f]);
        // The foes in the order the pass meets them.
        var across=F48Left(dir);
        var foes=c.Marks.OrderBy(id=>Places[id].Dot(across)).Select(id=>W(Places[id])+SZ*Math.Clamp(bodies[id]*.6f,.9f,1.6f)).ToArray();
        Vector3 run=W(across),ahead=W(dir);
        int count=foes.Length;
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.5f,hatch=.22f+.07f*i,lag=.03f*i;
            var cellAt=home+new Vector3(.55f*MathF.Cos(a),.55f*MathF.Sin(a),.32f);
            var rim=s.Add($"Cell {i}",Shape.Torus,cellAt,.72f,.72f,wine,Surface.Plasma);
            rim.Thickness=.16f;rim.Segments=6;rim.StartAt=.14f;
            Brief(s.Add($"Cap {i}",Shape.Cylinder,cellAt,.5f,.07f,glass,Surface.Runestone),.14f,hatch-.14f).Segments=6;
            Brief(s.Light($"Hatch {i}",cellAt+SZ*.2f,1.4f,fel,Surface.Starburst,.9f),hatch-.02f,.22f,.3f);
            var off=ahead*(.28f*(i-1))+SZ*(.22f*i);
            var hover=cellAt+SZ*(1.2f+.25f*i);
            var drone=s.Hub($"Drone {i}",cellAt);
            drone.StartAt=hatch;
            float go=pass-hatch+lag;
            drone.Path.AddRange([cellAt,hover,hover]);
            drone.PathAt.AddRange([0,.16f,go-.3f]);
            for(int k=0;k<count;k++){drone.Path.Add(foes[k]+off);drone.PathAt.Add(go+(count>1?-.05f+.1f*k/(count-1):0));}
            drone.Path.Add(foes[^1]+run*1.7f+SZ*1.3f+off);drone.PathAt.Add(go+.12f);
            for(int k=count-1;k>=0;k--){drone.Path.Add(foes[k]-off*.5f);drone.PathAt.Add(go+.22f+(count>1?.04f-.08f*k/(count-1):0));}
            drone.Path.Add(foes[0]-run*1.8f+SZ*2.8f);drone.PathAt.Add(go+.55f);
            drone.Duration=go+.55f;drone.EndAtDuration=true;
            drone.Sizes.AddRange([(0,.2f),(.14f,1)]);
            // The body is built along +X and turned to its flight each frame.
            var facing=F48Look(ahead);
            var before=cellAt;
            drone.Animate=(p,t)=>{
                var now=p.Node.Position;
                var moved=now-before;
                before=now;
                if(moved.LengthSquared()>1e-5f&&MathF.Abs(moved.Normalized().Z)<.96f)facing=F48Look(moved);
                p.Node.Basis=facing.Scaled(Vector3.One*p.Node.Basis.Scale.X);
            };
            Piece D(Piece q)=>On(q,drone);
            D(s.Ovoid($"Thorax {i}",cellAt,SX,.34f,.5f,obsidian,Surface.Runestone));
            D(s.Ovoid($"Abdomen {i}",cellAt-SX*.52f,SX,.42f,.78f,glass,Surface.Runestone));
            var band=D(s.Add($"Band {i}",Shape.Torus,cellAt-SX*.46f,.44f,.44f,wine,Surface.Plasma,Aim(SX)));
            band.Thickness=.2f;band.Segments=12;
            D(s.Ovoid($"Head {i}",cellAt+SX*.36f,SX,.26f,.28f,obsidian,Surface.Runestone));
            D(s.Limb($"Lance {i}",cellAt+SX*.45f,cellAt+SX*1.05f,.13f,fel,Surface.Plasma,.9f,Shape.Cone));
            for(int side=-1;side<=1;side+=2)
            for(int pair=0;pair<2;pair++){
                var wing=D(K9Card(s,$"Wing {i}/{side}/{pair}",cellAt+new Vector3(-.05f,side*.1f,.14f),.34f,.85f,wine,Surface.Leaf,new(-90*side+side*24*pair,0,side*24),.65f));
                wing.StartAt=hatch+.045f*pair;wing.FlashEvery=.09f;wing.FlashOn=.045f;
            }
            var trail=D(s.Streak($"Trail {i}",cellAt-SX*1.7f,cellAt-SX*.3f,.3f,fel,.75f));
            trail.StartAt=pass-.3f+lag;
        }
        for(int k=0;k<count;k++){
            for(int blow=0;blow<2;blow++){
                float at=pass+(blow==0?0:.22f),way=blow==0?.9f:-.9f;
                Brief(s.Light($"Stab {k}/{blow}",foes[k],1.9f,fel,Surface.Starburst,.95f),at-.02f,.2f,.3f);
                Brief(s.Streak($"Pass {k}/{blow}",foes[k]-run*way,foes[k]+run*way,.3f,blow==0?fel:wine,.9f),at-.04f,.2f,.5f);
            }
            Brief(s.Floor($"Sting ring {k}",foes[k] with{Z=.09f},2.6f,wine,Surface.Wave,.8f),pass,.45f,.2f).Lavish=true;
        }
        Quake(c,hit+.22f,.04f,.15f);
        s.Lasts(pass+1.05f);
        return born+pass-.3f;
    }

    // ── Hive Wasp · Queen Sting · queen wasp ─────────────────────────────────
    // A giant golden queen forms above the target with her wings spread. She
    // folds them and drops abdomen-first onto the target, drives in, then pulls
    // free and climbs away.
    float F48QueenSting(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color gold=Rgb(.95f,.72f,.12f),black=Rgb(.09f,.08f,.1f),violet=Rgb(.58f,.42f,.95f),eye=Rgb(.3f,.1f,.45f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.05f),grab=hit-born;
        foreach(int m in c.Marks){
            float body=Math.Clamp(bodies[m],1.2f,2.6f);
            float hover=c.Who.Enemy?3.7f:4.3f,strike=Math.Min(hover-.9f,body*.55f+2.45f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            F48Stain(s,new(0,0,.05f),3.4f,.6f);
            Brief(s.Floor("Gather",new(0,0,.08f),3.6f,main*.6f,Surface.Stud,.4f),.02f,grab+.2f,.4f).FadeIn=.2f;
            var at=new Vector3(-.25f,0,hover);
            var low=new Vector3(0,0,strike);
            var queen=s.Hub("Queen",at);
            queen.Path.AddRange([at+SZ*.5f,at,at,low,low+SZ*.14f,low,new Vector3(-1.4f,0,hover+2.6f)]);
            queen.PathAt.AddRange([0,.3f,grab-.14f,grab,grab+.1f,grab+.24f,grab+.72f]);
            queen.Sizes.AddRange([(0,.25f),(.3f,1)]);
            queen.Animate=(p,t)=>{if(t<grab-.3f)p.Node.Position+=SZ*(.07f*MathF.Sin(t*9));};
            Piece Q(Piece q)=>On(q,queen);
            Vector3 P(float x,float y,float z)=>at+new Vector3(x,y,z);
            Q(s.Ovoid("Thorax",P(0,0,.45f),SZ,.95f,1,black,Surface.Runestone));
            Q(s.Ovoid("Ruff",P(0,0,.55f),SZ,1.06f,.6f,gold,Surface.Plasma));
            Q(s.Ovoid("Head",P(.38f,0,1.05f),new(1,0,.4f),.6f,.66f,gold,Surface.Ivory));
            // Five banded segments taper to the sting.
            float[] girth=[1.05f,1.12f,.98f,.74f,.46f];
            for(int j=0;j<girth.Length;j++)
                Q(s.Ovoid($"Segment {j}",P(-.06f*j,0,-.22f-.4f*j),SZ,girth[j],.62f,j%2==0?gold:black,Surface.Ivory)).StartAt=.03f*j;
            Q(s.Limb("Sting",P(-.3f,0,-2),P(-.3f,0,-2.75f),.2f,black,Surface.Runestone,kind:Shape.Cone)).Segments=8;
            Q(s.Light("Sting light",P(-.3f,0,-2.7f),.7f,light,Surface.Spark,.9f));
            for(int side=-1;side<=1;side+=2){
                Q(s.Ovoid($"Eye {side}",P(.55f,side*.22f,1.12f),SX,.26f,.34f,eye,Surface.Plasma));
                Q(s.Limb($"Antenna {side}",P(.5f,side*.12f,1.3f),P(.95f,side*.4f,1.85f),.07f,black,Surface.Runestone)).Lavish=true;
                Q(s.Limb($"Jaw {side}",P(.62f,side*.1f,.9f),P(.85f,side*.04f,.7f),.1f,black,Surface.Runestone,kind:Shape.Cone)).Lavish=true;
                for(int j=0;j<3;j++){
                    var knee=P(.3f-.2f*j,side*.95f,-.15f-.1f*j);
                    Q(s.Limb($"Thigh {side}/{j}",P(.1f-.15f*j,side*.4f,.3f),knee,.12f,black,Surface.Runestone));
                    Q(s.Limb($"Shank {side}/{j}",knee,knee+new Vector3(-.05f,-side*.15f,-.6f),.08f,black,Surface.Runestone)).Lavish=true;
                }
                // The wings lie spread and fold up over her back before the drop.
                var root=P(-.1f,side*.38f,.7f);
                var fold=Q(s.Hub($"Wing joint {side}",root));
                fold.Hinge=SX;
                fold.Turn.AddRange([(0,side*8),(grab-.34f,side*8),(grab-.2f,side*68),(grab+.24f,side*68),(grab+.36f,side*8)]);
                for(int pair=0;pair<2;pair++){
                    var wing=On(K9Card(s,$"Wing {side}/{pair}",root+new Vector3(-.2f*pair,0,-.05f*pair),pair==0?.95f:.75f,pair==0?2.6f:1.9f,violet,Surface.Feather,new(-90*side,0,side*(12+26*pair)),.55f),fold);
                    wing.StartAt=.12f+.05f*pair;
                }
            }
            var aura=Q(s.Light("Royal dust",P(0,0,-.4f),3.6f,main,Surface.Smoke,.4f));
            aura.Sparks=(gold,30,1.6f,1.4f);
            Brief(s.Streak("Plunge",new(-.2f,0,hover),new(0,0,.3f),1.1f,gold,.8f),grab-.14f,.3f,.4f);
            Brief(s.Light("Sting flash",new(0,0,body*.55f),3.4f,light,Surface.Starburst,1),grab-.02f,.3f,.3f);
            Brief(s.Light("Drive",new(0,0,body*.5f),2.4f,gold,Surface.Starburst,.85f),grab+.2f,.2f,.4f).Lavish=true;
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.3f;
                var scale=s.Add($"Chitin {i}",Shape.BevelBlock,default,.24f,.14f,i%2==0?gold:black,Surface.Ivory,new(i*40,25,i*70));
                Arc(scale,new(0,0,body*.5f),new(1.4f*MathF.Cos(a),1.4f*MathF.Sin(a),.1f),.9f+.2f*(i%3),8);
                Brief(scale,grab+.01f*i,.45f);scale.SwingDegrees=260;scale.Lavish=i>2;
            }
            s.Lasts(grab+.8f);
            var ground=c.Stage(hit,Places[m],Heading(c.Line),.62f);
            Fissures(ground,main,light);
            ground.Lasts(1.15f);
        }
        return hit;
    }

    // ── Hive Sentinel · Hook Claw · hooked foreleg ───────────────────────────
    // A black foreleg of three joints unfolds past the sentinel's arm, hooks
    // over the target's guard and rips down.
    float F49HookClaw(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color chitin=Rgb(.09f,.09f,.11f),emerald=Rgb(.08f,.6f,.34f),amber=Rgb(.95f,.6f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.36f),grab=hit-born;
        foreach(int m in c.Marks){
            float top=Math.Clamp(bodies[m],1.2f,2.4f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            F48Stain(s,new(0,0,.05f),2.4f);
            var shoulder=new Vector3(-1.35f,.3f,top*.75f);
            var elbow=shoulder+new Vector3(.55f,0,.95f);
            var wrist=elbow+new Vector3(.85f,0,.25f);
            var point=wrist+new Vector3(.4f,0,-.6f);
            var arm=s.Hub("Shoulder",shoulder);
            arm.Hinge=SY;arm.Turn.AddRange([(0,-38),(grab-.1f,-12),(grab,24),(grab+.1f,30),(grab+.3f,10)]);
            arm.Sizes.AddRange([(0,.3f),(.12f,1)]);
            var fore=On(s.Hub("Elbow",elbow),arm);
            fore.Hinge=SY;fore.Turn.AddRange([(0,-70),(grab-.12f,-10),(grab,18),(grab+.3f,0)]);
            var hook=On(s.Hub("Wrist",wrist),fore);
            hook.Hinge=SY;hook.Turn.AddRange([(0,-60),(grab-.1f,0),(grab,26),(grab+.3f,10)]);
            On(s.Limb("Upper",shoulder,elbow,.3f,chitin,Surface.Runestone),arm);
            On(s.Limb("Fore",elbow,wrist,.24f,chitin,Surface.Runestone),fore);
            On(s.Limb("Hook",wrist,point,.24f,chitin,Surface.Runestone,kind:Shape.Cone),hook).Segments=8;
            On(s.Ovoid("Upper plate",(shoulder+elbow)*.5f+new Vector3(-.06f,0,.08f),elbow-shoulder,.34f,.7f,emerald,Surface.Ivory),arm);
            On(s.Ovoid("Fore plate",(elbow+wrist)*.5f+SZ*.07f,wrist-elbow,.28f,.6f,emerald,Surface.Ivory),fore);
            On(s.Ovoid("Shoulder joint",shoulder,SZ,.42f,.42f,amber,Surface.Plasma),arm);
            On(s.Ovoid("Elbow joint",elbow,SZ,.36f,.36f,amber,Surface.Plasma),fore);
            On(s.Ovoid("Wrist joint",wrist,SZ,.3f,.3f,amber,Surface.Plasma),hook);
            On(s.Limb("Spur",wrist,wrist+new Vector3(-.1f,0,.36f),.12f,chitin,Surface.Runestone,kind:Shape.Cone),hook).Lavish=true;
            On(s.Light("Hook glint",point,.6f,light,Surface.Spark,.9f),hook);
            for(int i=-1;i<=1;i++)
                Brief(s.Streak($"Rip {i}",new(.25f,.26f*i,top*.95f),new(-.15f,.26f*i+.05f,.35f),.42f,i==0?light:main,.95f),grab-.03f+.015f*(i+1),.26f,.5f).Lavish=i==1;
            Brief(s.Light("Blow",new(0,0,top*.6f),2.2f,light,Surface.Starburst,.9f),grab-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.1f),2.8f,main,Surface.Wave,.8f),grab,.4f,.2f).Lavish=true;
            s.Lasts(grab+.42f);
        }
        return hit;
    }

    // ── Hive Sentinel · Wing Case · wing cases ───────────────────────────────
    // Two long emerald wing cases rise at the flanks of the party like a pair of
    // open doors. They swing closed in front of the allies, hold and open again,
    // leaving a green sheen on each.
    float F49WingCase(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color emerald=Rgb(.07f,.52f,.3f),deep=Rgb(.04f,.32f,.2f),edge=Rgb(.07f,.07f,.09f),amber=Rgb(.95f,.6f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),shut=hit-born;
        c.Beats(formed:born+.42f,act:hit-.22f,settle:hit+.1f,end:hit+1.15f);
        var dir=c.Facing.Normalized();
        var left=F48Left(dir);
        float half=Math.Max(1.5f,c.Marks.Max(id=>MathF.Abs((Places[id]-c.Centre).Dot(left)))+.9f);
        float front=c.Marks.Max(id=>(Places[id]-c.Centre).Dot(dir))+1;
        var s=c.Stage(born,c.Centre,Heading(dir));
        int ribs=Math.Clamp((int)MathF.Round(half/.5f),3,6);
        for(int side=-1;side<=1;side+=2){
            var hinge=new Vector3(front,side*half,0);
            var stain=s.Floor($"Stain {side}",hinge+SZ*.05f,2.2f,Rgb(.02f,.04f,.03f),Surface.Veil,.6f);
            stain.Blend=Blend.Alpha;stain.FadeIn=.1f;
            s.Floor($"Seep {side}",hinge+SZ*.07f,2.4f,main*.6f,Surface.Stud,.4f).FadeIn=.15f;
            Brief(s.Floor($"Break {side}",hinge+SZ*.09f,2.8f,main,Surface.Wave,.8f),.04f,.5f,.2f);
            var rise=K9Rise(s,$"Rise {side}",hinge,3.1f,.05f,.3f,shut+.62f,.3f);
            var swing=On(s.Hub($"Swing {side}",hinge),rise);
            swing.Hinge=SZ;
            // Open, the case points toward the enemy. Shut, it lies across the front of the party.
            swing.Turn.AddRange([(0,side*105),(shut-.22f,side*105),(shut,0),(shut+.05f,side*5),(shut+.1f,0),(shut+.36f,0),(shut+.58f,side*105)]);
            for(int i=0;i<ribs;i++){
                float reach=.3f+(half-.55f)*i/(ribs-1),bulge=.16f*MathF.Sin(MathF.PI*(i+.5f)/ribs),tall=2.5f-.22f*MathF.Abs(i-(ribs-1)*.5f);
                var foot=hinge+new Vector3(bulge,-side*reach,0);
                var tint=i%2==0?emerald:deep;
                var rib=On(s.Limb($"Case {side}/{i}",foot,foot+SZ*tall,.52f,tint,Surface.Ivory),swing);
                rib.StartAt=.05f+.03f*i;
                On(s.Ovoid($"Crown {side}/{i}",foot+SZ*tall,SZ,.52f,.5f,tint,Surface.Ivory),swing).StartAt=.05f+.03f*i;
            }
            On(s.Limb($"Edge {side}",hinge+SZ*.1f,hinge+SZ*2.7f,.3f,edge,Surface.Runestone),swing);
            var lip=hinge+new Vector3(.1f,-side*(half-.2f),0);
            On(s.Limb($"Lip {side}",lip,lip+SZ*2.3f,.16f,edge,Surface.Runestone),swing).Lavish=true;
            for(int k=0;k<2;k++)
                On(s.Ovoid($"Hinge {side}/{k}",hinge+SZ*(.7f+1.2f*k),SZ,.5f,.4f,amber,Surface.Plasma),swing);
        }
        Brief(s.Light("Clap",new(front,0,1.3f),4,light,Surface.Starburst,.8f),shut-.02f,.28f,.3f);
        Brief(s.Floor("Clap ring",new(front,0,.1f),half*2+2,main,Surface.Wave,.7f),shut,.5f,.3f);
        foreach(int m in c.Marks){
            var gap=Places[m]-c.Centre;
            var at=new Vector3(gap.Dot(dir),gap.Dot(left),0);
            float tall=Math.Clamp(bodies[m],1.2f,2.4f);
            var shell=s.Add($"Sheen {m}",Shape.Sphere,at+SZ*(tall*.55f),tall*.95f,tall*1.15f,emerald.Lerp(light,.3f),Surface.Plasma,default,.24f);
            shell.Segments=20;Brief(shell,shut,.8f,.6f);shell.UvScroll=new(.08f,.15f);
            Brief(s.Floor($"Ward {m}",at+SZ*.08f,2.4f,main,Surface.Wave,.8f),shut,.6f,.3f);
            Brief(s.Light($"Glint {m}",at+SZ*(tall*.8f),1.6f,light,Surface.Starburst,.7f),shut,.3f,.4f).Lavish=true;
        }
        s.Lasts(shut+.95f);
        return born+shut-.22f;
    }

    // ── Hive Sentinel · Hive Alarm · rasp board ──────────────────────────────
    // The sentinel plants a ribbed chitin sounding board and a jointed scraper
    // arm rasps down it three times. Each rasp sends a ripple over the enemy and
    // a mark settles under every foe.
    float F49HiveAlarm(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color orange=Rgb(.9f,.45f,.1f),rust=Rgb(.55f,.24f,.06f),black=Rgb(.08f,.08f,.1f),blue=Rgb(.3f,.62f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born;
        float third=last-.14f,second=third-.3f,first=second-.3f;
        c.Beats(formed:born+.2f,act:born+first,settle:hit+.1f,end:hit+1.05f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*1.5f+new Vector3(0,0,-1),1.2f,dir);
        var aim=c.Centre-seat;
        aim.Y=0;
        float far=Math.Max(2,aim.Length());
        var s=c.Stage(born,seat,Heading(aim));
        F48Stain(s,new(0,0,.05f),2.6f);
        Brief(s.Floor("Thud",new(0,0,.1f),3,main,Surface.Wave,.8f),.12f,.4f,.3f);
        var plant=s.Hub("Plant",default);
        plant.Path.AddRange([SZ*1.6f,Vector3.Zero]);plant.PathAt.AddRange([0,.12f]);
        Piece B(Piece q)=>On(q,plant);
        B(s.Add("Foot",Shape.BevelBlock,new(0,0,.18f),1.5f,.36f,rust,Surface.Runestone,new(0,0,90)));
        B(s.Add("Spine",Shape.BevelBlock,new(-.1f,0,1.45f),2.5f,.42f,rust,Surface.Runestone,new(0,-90,0)));
        for(int i=0;i<7;i++){
            float z=.5f+.3f*i,wide=1.5f-.5f*MathF.Abs(i-3)/3f;
            B(s.Limb($"Rib {i}",new(.16f,-wide*.5f,z),new(.16f,wide*.5f,z),.24f,i%2==0?orange:orange*.8f,Surface.Ivory)).StartAt=.02f*i;
        }
        B(s.Ovoid("Crest",new(-.1f,0,2.8f),SZ,.5f,.4f,orange,Surface.Ivory));
        // The scraper head runs down the ribs. The two arm bones follow it from a fixed shoulder.
        var pivot=new Vector3(-.45f,0,2.85f);
        Vector3 hi=new(.5f,0,2.45f),lo=new(.5f,0,.55f);
        var head=B(s.Add("Scraper",Shape.BevelBlock,hi,1,.18f,black,Surface.Runestone,new(0,0,90)));
        head.Path.AddRange([hi,hi,lo,hi,lo,hi,lo,hi]);
        head.PathAt.AddRange([0,first,first+.14f,second-.04f,second+.14f,third-.04f,third+.14f,third+.4f]);
        const float upperLength=1.35f,foreLength=1.3f;
        var upper=B(s.Limb("Upper arm",pivot,pivot+SX*upperLength,.22f,black,Surface.Runestone));
        var lower=B(s.Limb("Fore arm",pivot+SX*upperLength,pivot+SX*upperLength-SZ*foreLength,.18f,black,Surface.Runestone));
        var knuckle=B(s.Ovoid("Elbow",pivot+SX*upperLength,SZ,.3f,.3f,orange,Surface.Plasma));
        B(s.Ovoid("Shoulder",pivot,SZ,.4f,.4f,orange,Surface.Plasma));
        Vector3 Elbow(){
            var gap=head.Node.Position-pivot;
            float span=Math.Clamp(gap.Length(),.1f,upperLength+foreLength-.02f);
            float bend=MathF.Acos(Math.Clamp((upperLength*upperLength+span*span-foreLength*foreLength)/(2*upperLength*span),-1,1));
            float lift=MathF.Atan2(gap.Z,gap.X)+bend;
            return pivot+new Vector3(MathF.Cos(lift),0,MathF.Sin(lift))*upperLength;
        }
        upper.Animate=(p,t)=>p.Node.Basis=F48Aim(Elbow()-pivot).Scaled(Vector3.One*p.Node.Basis.Scale.X);
        lower.Animate=(p,t)=>{
            var joint=Elbow();
            p.Node.Position=joint;
            p.Node.Basis=F48Aim(head.Node.Position-joint).Scaled(Vector3.One*p.Node.Basis.Scale.X);
        };
        knuckle.Animate=(p,t)=>p.Node.Position=Elbow();
        float[] rasps=[first,second,third];
        for(int k=0;k<3;k++){
            float at=rasps[k]+.06f;
            var wave=s.Add($"Rasp {k}",Shape.Torus,new(.5f,0,1.5f),1.3f,1.3f,blue,Surface.Plain,Aim(SX),.6f);
            wave.Thickness=.06f;wave.Segments=28;
            Brief(wave,at,.5f,.5f);wave.GrowTo=2.8f;wave.Travel=SX*far;
            var ripple=s.Floor($"Ripple {k}",new(1.2f,0,.1f),2,blue,Surface.Wave,.7f);
            Brief(ripple,at,.5f,.4f);ripple.GrowTo=2.4f;ripple.Travel=SX*(far-.6f);ripple.Lavish=k==1;
            Brief(s.Light($"Scrape {k}",new(.5f,0,1.5f),1.6f,light,Surface.Spark,.8f),rasps[k],.16f,.5f);
        }
        s.Lasts(last+.9f);
        var marks=c.Stage(born,Vector3.Zero);
        int n=0;
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            var ring=marks.Floor($"Mark {m}",foot+SZ*.09f,2.6f,blue,Surface.Sundial,.9f);
            ring.StartAt=last-.04f;ring.FadeIn=.1f;ring.SpinDegreesPerSecond=50;ring.Sizes.AddRange([(0,1.7f),(.2f,1)]);
            var hexagon=marks.Add($"Cell {m}",Shape.Torus,foot+SZ*.12f,1.7f,1.7f,orange,Surface.Plain,default,.7f);
            hexagon.Segments=6;hexagon.Thickness=.05f;hexagon.StartAt=last-.02f;hexagon.FadeIn=.1f;hexagon.Lavish=n%2==1;
            Brief(marks.Light($"Alarm {m}",foot+SZ*1.1f,2,light,Surface.Starburst,.85f),last-.02f,.26f,.3f);
            for(int k=0;k<2;k++)
                Brief(marks.Floor($"Echo {m}/{k}",foot+SZ*.08f,2.2f,blue,Surface.Wave,.5f),rasps[k]+.3f,.35f,.4f).Lavish=true;
            n++;
        }
        marks.Lasts(last+.9f);
        return born+first;
    }

    // ── Hive Sentinel · Shell Vault · comb wall ──────────────────────────────
    // Hexagonal amber cells stack up one by one into a curved wall behind the
    // enemy. The wall tips forward and collapses onto the line, and one loose
    // cell flies to each ally and caps it as a plate.
    float F49ShellVault(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color amber=Rgb(.88f,.55f,.1f),cream=Rgb(.6f,.55f,.4f),violet=Rgb(.3f,.18f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),fall=hit-born;
        c.Beats(formed:born+.85f,act:hit-.3f,settle:hit+.12f,end:hit+1.3f);
        var dir=K9Dir(c);
        const float back=1.9f;
        var seat=c.Centre+dir*back;
        float width=Math.Clamp(c.Spread*1.7f,3.4f,5.6f);
        var s=c.Stage(born,seat,Heading(dir));
        Ground(s,Vector3.Zero,width*.8f,main,light,false,fall+.5f);
        // The whole wall turns about its foot: a small lean back, then down onto the line.
        var tip=s.Hub("Tip",default);
        tip.Hinge=SY;tip.Turn.AddRange([(0,0),(fall-.3f,0),(fall-.2f,6),(fall,-76)]);
        int cols=Math.Clamp((int)MathF.Round(width/.74f),4,7),index=0;
        for(int row=0;row<4;row++)
        for(int col=0;col<cols-row%2;col++){
            float y=(col-(cols-1-row%2)*.5f)*.74f,bow=y/(width*.5f);
            var at=new Vector3(-.5f*bow*bow,y,.42f+.64f*row);
            var tint=(index%3) switch{0=>amber,1=>cream,_=>amber*.8f};
            var cell=On(s.Add($"Cell {row}/{col}",Shape.Cylinder,at,.82f,.46f,tint,Surface.Plasma,Aim(-SX)),tip);
            cell.Segments=6;
            cell.StartAt=.05f+.028f*index;
            cell.Path.AddRange([at+SZ*.9f,at]);cell.PathAt.AddRange([0,.12f]);
            cell.Duration=fall+.03f-cell.StartAt;cell.EndAtDuration=true;cell.FadeOut=.04f;
            if(index%3==2){
                var eye=On(s.Add($"Shadow {row}/{col}",Shape.Cylinder,at-SX*.2f,.5f,.1f,violet,Surface.Runestone,Aim(-SX)),tip);
                eye.Segments=6;eye.StartAt=cell.StartAt+.05f;eye.Duration=fall+.03f-eye.StartAt;eye.EndAtDuration=true;eye.FadeOut=.04f;eye.Lavish=index%2==0;
            }
            index++;
        }
        Brief(s.Light("Collapse",new(-back,0,1),6,light,Surface.Starburst,1),fall-.02f,.36f,.3f);
        s.Lasts(fall+.5f);
        // Where it lands: broken floor and loose cells.
        var ground=c.Stage(hit,c.Centre,Heading(-dir),c.Spread/3.2f);
        Fissures(ground,main,light);
        for(int i=0;i<10;i++){
            float a=i*2.399963f,far=1.2f+.5f*(i%3);
            var chunk=ground.Add($"Loose cell {i}",Shape.Cylinder,default,.7f,.4f,i%3==1?cream:amber,Surface.Plasma,new(i*40,30,i*70));
            chunk.Segments=6;
            Arc(chunk,new(.4f*MathF.Cos(a),.4f*MathF.Sin(a),.5f),new(far*MathF.Cos(a),far*MathF.Sin(a),.2f),1.1f+.3f*(i%4),8);
            Brief(chunk,.01f*i,.6f+.05f*(i%4));chunk.SwingDegrees=300;chunk.Lavish=i>5;
        }
        for(int i=0;i<3;i++){
            var wax=ground.Light($"Wax dust {i}",new(1.4f*MathF.Cos(i*2.1f),1.4f*MathF.Sin(i*2.1f),.6f),2.6f,cream,Surface.Smoke,.45f);
            Brief(wax,.05f*i,1,.5f);wax.Travel=SZ;wax.Lavish=i>0;
        }
        ground.Lasts(1.25f);
        // One cell for each unit on the caster's side.
        var caps=c.Stage(born,Vector3.Zero);
        Vector3 crest=W(seat)+SZ*2.6f,ahead=W(dir);
        int n=0;
        foreach(var ally in F48Side(c)){
            var chest=W(ally)+SZ*1.15f+ahead*.55f;
            float flight=.42f+.03f*n,leave=fall-.02f+.02f*n;
            var cap=caps.Hub($"Cap {n}",crest);
            Arc(cap,crest,chest,2.2f+.3f*(n%3),12);
            for(int k=0;k<=12;k++)cap.PathAt.Add(flight*k/12f);
            cap.StartAt=leave;cap.Duration=flight+.6f;cap.EndAtDuration=true;
            var plate=On(caps.Add($"Plate {n}",Shape.Cylinder,crest,.95f,.3f,amber,Surface.Plasma,Aim(ahead)),cap);
            plate.Segments=6;plate.Duration=flight+.6f;plate.EndAtDuration=true;plate.FadeOut=.2f;
            var rim=On(caps.Add($"Rim {n}",Shape.Torus,crest+ahead*.1f,.98f,.98f,cream,Surface.Ivory,Aim(ahead)),cap);
            rim.Segments=6;rim.Thickness=.14f;rim.Duration=flight+.6f;rim.EndAtDuration=true;rim.FadeOut=.2f;
            Brief(caps.Light($"Capped {n}",chest,2,light,Surface.Starburst,.8f),leave+flight-.02f,.3f,.3f);
            Brief(caps.Floor($"Ward {n}",W(ally)+SZ*.08f,2.4f,main,Surface.Wave,.8f),leave+flight,.5f,.3f).Lavish=true;
            n++;
        }
        caps.Lasts(fall+1.2f);
        Quake(c,hit-.26f,.05f,.25f);
        return hit-.32f;
    }

    // ── Hive Sentinel · Sun Stone · eclipse orb (Dark) ───────────────────────
    // A black resin orb with a thin wine-red corona rises behind the enemy like
    // a dead sun and hangs over a warning ring. It rolls down through the line,
    // cracks open on fel green light and lies split in its furrow.
    float F49SunStone(Casting c)
    {
        c.Tone=null;
        Color resin=Rgb(.06f,.05f,.09f),sheen=Rgb(.2f,.12f,.26f),wine=Rgb(.62f,.07f,.18f),fel=Rgb(.45f,1,.25f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.5f),cross=hit-born,crack=cross+.15f;
        c.Beats(formed:born+.6f,act:hit-.42f,settle:hit+.16f,end:hit+1.35f);
        var dir=K9Dir(c);
        const float r=1.15f;
        var s=c.Stage(born,Vector3.Zero);
        Vector3 centre=W(c.Centre),ahead=W(dir);
        var rear=centre+ahead*2.7f;
        var hang=rear+SZ*(c.Who.Enemy?3.2f:3.7f);
        var land=centre+ahead+SZ*r;
        var stop=centre-ahead+SZ*r;
        Ground(s,rear,3,wine,fel,false,cross-.2f);
        var dark=s.Floor("Eclipse shadow",centre+SZ*.05f,c.Spread*2+1.6f,Rgb(.02f,.01f,.03f),Surface.Veil,.6f);
        dark.Blend=Blend.Alpha;dark.FadeIn=.4f;
        var warn=s.Floor("Warning",centre+SZ*.08f,c.Spread*2+1,wine,Surface.Sundial,.85f);
        warn.StartAt=.2f;warn.FadeIn=.3f;warn.SpinDegreesPerSecond=-40;warn.Duration=cross-.1f;warn.EndAtDuration=true;warn.FadeOut=.2f;
        var orb=s.Hub("Orb",hang);
        orb.Path.AddRange([rear-SZ*(r+.4f),hang,hang,(hang+land)*.5f+SZ*.7f,land,centre+SZ*r,stop,stop]);
        orb.PathAt.AddRange([.05f,.55f,cross-.42f,cross-.26f,cross-.1f,cross,cross+.13f,crack]);
        orb.Duration=crack;orb.EndAtDuration=true;
        // It turns at the rate the ground passes under it.
        var spin=SZ.Cross(-ahead).Normalized();
        orb.Animate=(p,t)=>{
            if(t<cross-.42f)return;
            p.Node.Basis=new Basis(spin,(p.Node.Position-hang).Length()/r)*p.Node.Basis;
        };
        Piece O(Piece q){On(q,orb);q.EndAtDuration=true;q.Duration=crack-q.StartAt;q.FadeOut=0;return q;}
        O(s.Ovoid("Dead sun",hang,SZ,2*r,2*r,resin,Surface.Plasma)).Segments=28;
        O(s.Ovoid("Resin sheen",hang,SZ,2*r+.08f,2*r+.08f,sheen,Surface.Plasma,.35f)).UvScroll=new(.03f,.02f);
        for(int i=0;i<3;i++){
            var seam=O(s.Add($"Seam {i}",Shape.Torus,hang,2*r+.03f,2*r+.03f,wine,Surface.Plasma,new(i*60,i*45,0)));
            seam.Thickness=.05f;seam.Segments=28;seam.Lavish=i==2;
        }
        O(s.Light("Corona",hang,2*r+2.2f,wine,Surface.Corona,.85f));
        O(s.Light("Dim halo",hang,2*r+3.6f,wine*.6f,Surface.Smoke,.35f));
        var furrow=s.Streak("Furrow",land-SZ*(r-.12f),stop-SZ*(r-.12f),1.3f,wine,.8f);
        furrow.StartAt=cross-.1f;furrow.FadeIn=.12f;
        // It splits along its path and the halves fall open on the fel light inside.
        var foot=stop-SZ*r;
        var side=SZ.Cross(ahead).Normalized();
        for(int half=-1;half<=1;half+=2){
            var hinge=s.Hub($"Half {half}",foot);
            hinge.StartAt=crack;hinge.Hinge=ahead;
            hinge.Turn.AddRange([(0,0),(.3f,-half*58),(.36f,-half*52),(.42f,-half*56)]);
            On(s.Ovoid($"Shell {half}",stop+side*(half*.3f),side,2*r-.1f,r*.95f,resin,Surface.Plasma),hinge).Segments=24;
            On(s.Ovoid($"Core face {half}",stop+side*(half*.02f),side,2*r-.5f,.14f,fel,Surface.Plasma,.9f),hinge);
        }
        Brief(s.Light("Fel burst",stop,7,fel,Surface.Starburst,1),crack-.02f,.42f,.3f);
        Brief(s.Streak("Fel column",stop,stop+SZ*6,1.6f,fel,.85f),crack,.5f,.4f);
        var core=s.Light("Fel core",stop-SZ*.3f,2.6f,fel,Surface.Corona,.8f);
        core.StartAt=crack;core.FadeIn=.1f;core.Sparks=(fel,34,2.2f,1.5f);
        foreach(int m in c.Marks){
            var feet=W(Places[m]);
            Brief(s.Light($"Crushed {m}",feet+SZ,2.4f,wine,Surface.Starburst,.9f),cross-.02f,.28f,.3f);
            Brief(s.Floor($"Rim {m}",feet+SZ*.1f,3,wine,Surface.Wave,.8f),cross,.45f,.2f).Lavish=true;
            Brief(s.Light($"Fel lick {m}",feet+SZ*.8f,1.8f,fel,Surface.Flame,.85f),crack+.03f,.5f,.5f).Lavish=true;
        }
        s.Lasts(cross+1.3f);
        var ground=c.Stage(hit,c.Centre,Heading(-dir),c.Spread/3.2f);
        Fissures(ground,wine,fel);
        ground.Lasts(1.25f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,44,true);
        Quake(c,born+.1f,.05f,.4f);Quake(c,hit-.1f,.08f,.2f);Quake(c,hit+.15f,.1f,.3f);
        return hit-.45f;
    }

    // ── Sand Scarab · Shell Charge · shovel plate ────────────────────────────
    // A gold shovel-shaped head plate slides in low, slams the target's guard
    // upward and slides back.
    float F50ShellCharge(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color gold=Rgb(.95f,.72f,.14f),lapis=Rgb(.12f,.28f,.78f),rose=Rgb(.78f,.52f,.45f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.34f),grab=hit-born;
        foreach(int m in c.Marks){
            float guard=Math.Clamp(bodies[m]*.5f,.7f,1.3f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            F48Stain(s,new(0,0,.05f),2.4f);
            var rest=new Vector3(-.55f,0,guard);
            var plate=s.Hub("Head plate",rest);
            plate.Path.AddRange([rest+new Vector3(-1.1f,0,-.3f),rest+new Vector3(-.5f,0,-.15f),rest,rest+new Vector3(.15f,0,.3f),rest+new Vector3(-1.2f,0,-.3f)]);
            plate.PathAt.AddRange([0,grab-.1f,grab,grab+.08f,grab+.34f]);
            // The leading edge scoops up on the blow.
            plate.Hinge=SY;plate.Turn.AddRange([(0,10),(grab-.06f,10),(grab+.06f,-42),(grab+.3f,6)]);
            plate.Sizes.AddRange([(0,.3f),(.1f,1)]);
            Piece H(Piece q)=>On(q,plate);
            for(int i=-1;i<=1;i++)
                H(s.Add($"Blade {i}",Shape.BevelBlock,rest+new Vector3(.15f-.1f*Math.Abs(i),.3f*i,0),1.15f-.2f*Math.Abs(i),.32f,i==0?gold:gold*.85f,Surface.Bronze));
            H(s.Limb("Lip",rest+new Vector3(.72f,-.5f,.02f),rest+new Vector3(.72f,.5f,.02f),.2f,lapis,Surface.Ivory));
            for(int side=-1;side<=1;side+=2)
                H(s.Ovoid($"Stud {side}",rest+new Vector3(-.2f,side*.34f,.2f),SZ,.24f,.2f,lapis,Surface.Plasma));
            H(s.Ovoid("Brow",rest+new Vector3(-.5f,0,.05f),SY,.4f,1,rose,Surface.Masonry));
            var chip=s.Add("Guard",Shape.BevelBlock,default,.7f,.22f,rose,Surface.Masonry,new(20,10,70));
            Arc(chip,new(.2f,0,guard+.2f),new(.9f,.4f,guard+1.6f),.7f,8);
            Brief(chip,grab,.4f);chip.SwingDegrees=260;
            Brief(s.Streak("Heave",new(-.3f,0,guard-.3f),new(.3f,0,guard+1.5f),.6f,light,.9f),grab-.02f,.26f,.5f);
            Brief(s.Light("Slam",new(0,0,guard+.2f),2.2f,light,Surface.Starburst,.95f),grab-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.1f),2.8f,main,Surface.Wave,.85f),grab,.4f,.2f).Lavish=true;
            for(int i=0;i<2;i++){
                var puff=s.Light($"Sand {i}",new(-.4f+.5f*i,.3f*(1-i*2),.35f),1.6f,rose,Surface.Smoke,.45f);
                Brief(puff,grab+.03f*i,.5f,.5f);puff.Travel=SZ*.6f;puff.Lavish=i==1;
            }
            s.Lasts(grab+.45f);
        }
        return hit;
    }

    // ── Sand Scarab · Sunroller · sand ball ──────────────────────────────────
    // A ball of packed sand banded with gold rises from a dimple before the
    // scarab. It rolls along the front of the enemy line, a lapis glint on it
    // catching each foe in turn, and rolls home, where it cracks and spills.
    float F50Sunroller(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color sand=Rgb(.72f,.55f,.3f),gold=Rgb(.95f,.74f,.16f),lapis=Rgb(.14f,.3f,.82f),rose=Rgb(.8f,.6f,.55f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.97f),mid=hit-born,burst=mid+.6f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.18f,end:hit+1.25f);
        var dir=K9Dir(c);
        var left=F48Left(dir);
        var seat=K9Open(c.Source+dir*1.6f,1,dir);
        const float r=.62f;
        var s=c.Stage(born,Vector3.Zero);
        var home=W(seat)+SZ*r;
        float near=c.Marks.Min(id=>(Places[id]-c.Centre).Dot(dir))-1.25f;
        float lo=c.Marks.Min(id=>(Places[id]-c.Centre).Dot(left))-1,hi=c.Marks.Max(id=>(Places[id]-c.Centre).Dot(left))+1;
        var enter=W(c.Centre+dir*near+left*lo)+SZ*r;
        var leave=W(c.Centre+dir*near+left*hi)+SZ*r;
        Ground(s,W(seat),2,main,light,false,burst+.5f);
        var ball=s.Hub("Ball",home);
        ball.Path.AddRange([home-SZ*(2*r+.2f),home,home,enter,leave,home]);
        ball.PathAt.AddRange([.04f,.28f,.34f,mid-.2f,mid+.16f,mid+.56f]);
        ball.Duration=burst;ball.EndAtDuration=true;
        // It turns by the ground it covers, whichever way it is going.
        var turned=Basis.Identity;
        var before=home;
        ball.Animate=(p,t)=>{
            var now=p.Node.Position;
            var moved=now-before;
            before=now;
            moved.Z=0;
            if(moved.LengthSquared()>1e-7f)turned=new Basis(SZ.Cross(moved).Normalized(),moved.Length()/r)*turned;
            p.Node.Basis=turned*p.Node.Basis;
        };
        Piece B(Piece q){On(q,ball);q.EndAtDuration=true;q.Duration=burst-q.StartAt;q.FadeOut=0;return q;}
        B(s.Ovoid("Sand ball",home,SZ,2*r,2*r,sand,Surface.Masonry)).Segments=24;
        for(int i=0;i<2;i++){
            var band=B(s.Add($"Gold band {i}",Shape.Torus,home,2*r+.02f,2*r+.02f,gold,Surface.Bronze,new(90*i,35,0)));
            band.Thickness=.09f;band.Segments=24;
        }
        B(s.Ovoid("Lapis",home+new Vector3(0,-r*.7f,r*.7f),new(0,-1,1),.34f,.2f,lapis,Surface.Plasma));
        B(s.Light("Glint",home+new Vector3(0,-r*.75f,r*.75f),.8f,lapis.Lerp(Colors.White,.4f),Surface.Spark,.9f));
        var trail=s.Light("Trail",home-SZ*(r-.3f),1.6f,rose,Surface.Smoke,.45f);
        trail.Path.AddRange(ball.Path.Select(point=>point-SZ*(r-.3f)));trail.PathAt.AddRange(ball.PathAt);
        trail.Duration=burst;trail.EndAtDuration=true;trail.FlashEvery=.2f;trail.FlashOn=.13f;
        foreach(int m in c.Marks){
            float share=((Places[m]-c.Centre).Dot(left)-lo)/Math.Max(.01f,hi-lo),at=mid-.2f+.36f*share;
            var feet=W(Places[m]);
            var eye=feet+SZ*Math.Clamp(bodies[m]*.8f,1,2.1f);
            var pass=enter.Lerp(leave,share);
            Brief(s.Streak($"Glint {m}",pass,eye,.3f,lapis.Lerp(Colors.White,.3f),.9f),at-.03f,.22f,.5f);
            Brief(s.Light($"Caught {m}",eye,1.5f,lapis.Lerp(Colors.White,.4f),Surface.Starburst,.9f),at,.24f,.3f);
            var mark=s.Floor($"Mark {m}",feet+SZ*.09f,2.4f,main,Surface.Iris,.8f);
            mark.StartAt=at;mark.FadeIn=.1f;mark.Duration=mid+.7f-at;mark.EndAtDuration=true;mark.FadeOut=.3f;
            Brief(s.Floor($"Scuff {m}",feet+SZ*.1f,2.8f,rose,Surface.Wave,.6f),mid,.4f,.3f).Lavish=true;
        }
        // Home again, it cracks and spills.
        var spill=W(seat);
        Brief(s.Light("Crack",home,2.6f,light,Surface.Starburst,.8f),burst-.02f,.26f,.3f);
        var heap=s.Ovoid("Sand heap",spill+SZ*.1f,SZ,1.9f,.5f,sand,Surface.Masonry);
        heap.StartAt=burst;heap.GrowFrom=.4f;heap.Duration=.25f;
        for(int i=0;i<7;i++){
            float turn=i*MathF.Tau/7+.4f;
            var clod=s.Add($"Clod {i}",Shape.BevelBlock,default,.3f+.05f*(i%3),.24f,i%3==0?gold:sand,Surface.Masonry,new(i*40,20,i*65));
            Arc(clod,home,spill+new Vector3(1.1f*MathF.Cos(turn),1.1f*MathF.Sin(turn),.12f),.7f+.2f*(i%3),8);
            Brief(clod,burst+.01f*i,.45f);clod.SwingDegrees=240;clod.Lavish=i>3;
        }
        var cloud=s.Light("Spill dust",spill+SZ*.5f,2.4f,rose,Surface.Smoke,.5f);
        Brief(cloud,burst,.8f,.5f);cloud.Travel=SZ*.8f;
        s.Lasts(burst+.65f);
        return born+.32f;
    }

    // ── Sand Scarab · Horn Ram · forked ram horn ─────────────────────────────
    // A forked lapis horn grows low on the scarab's side of the target and
    // scoops under it. A sandstone block rises behind the target, the horn
    // drives it against the block and the block cracks across.
    float F50HornRam(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color lapis=Rgb(.12f,.27f,.76f),gold=Rgb(.95f,.72f,.14f),rose=Rgb(.76f,.5f,.42f),shade=Rgb(.55f,.36f,.32f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.7f),grab=hit-born;
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies[m]/1.8f,.9f,1.5f);
            var s=c.Stage(born,Places[m],Heading(c.Line),girth);
            var block=new Vector3(1.15f,0,0);
            Ground(s,block,2.2f,main,light,false,grab+.85f);
            // The block: two courses that rise behind the target. The upper one is knocked back.
            var rise=K9Rise(s,"Rise",block,2.4f,.04f,.24f,grab+.6f,.3f);
            On(s.Add("Lower course",Shape.BevelBlock,block+SZ*.5f,1.5f,1,rose,Surface.Masonry,new(0,0,90)),rise);
            var seam=block+SZ;
            var cap=On(s.Hub("Upper",seam),rise);
            cap.Path.AddRange([seam,seam,seam+new Vector3(.27f,0,.03f)]);cap.PathAt.AddRange([0,grab,grab+.07f]);
            cap.Hinge=SY;cap.Turn.AddRange([(0,0),(grab,0),(grab+.08f,9)]);
            On(s.Add("Upper course",Shape.BevelBlock,block+SZ*1.5f,1.4f,.98f,shade,Surface.Masonry,new(0,0,90)),cap);
            On(s.Add("Capstone",Shape.BevelBlock,block+SZ*2.08f,1.1f,.2f,rose,Surface.Masonry,new(0,0,90)),cap).Lavish=true;
            Brief(s.Streak("Crack",new(.62f,-.8f,1),new(.62f,.8f,1.04f),.5f,light,.95f),grab-.01f,.45f,.5f);
            // The horn: a shaft and two prongs that pass either side of the target.
            var root=new Vector3(-1.45f,0,.5f);
            var fork=root+new Vector3(.75f,0,.3f);
            var horn=s.Hub("Horn",root);
            horn.StartAt=.1f;
            float drive=grab-.1f;
            horn.Path.AddRange([root-SX*.5f,root,root+new Vector3(.75f,0,.22f),root+new Vector3(.75f,0,.22f),root-SX*.4f]);
            horn.PathAt.AddRange([0,drive-.16f,drive,drive+.14f,drive+.4f]);
            horn.Sizes.AddRange([(0,.25f),(.2f,1)]);
            Piece H(Piece q)=>On(q,horn);
            H(s.Limb("Shaft",root,fork,.36f,lapis,Surface.Ivory));
            H(s.Ovoid("Boss",root,SZ,.52f,.46f,gold,Surface.Bronze));
            for(int k=0;k<2;k++){
                var ring=H(s.Add($"Band {k}",Shape.Torus,root.Lerp(fork,.35f+.4f*k),.4f,.4f,gold,Surface.Bronze,Aim(fork-root)));
                ring.Thickness=.22f;ring.Segments=14;ring.Lavish=k==1;
            }
            for(int side=-1;side<=1;side+=2){
                var end=fork+new Vector3(.7f,side*.5f,.55f);
                H(s.Limb($"Prong {side}",fork,end,.28f,lapis,Surface.Ivory,kind:Shape.Cone)).Segments=10;
                H(s.Ovoid($"Tip {side}",end,SZ,.14f,.14f,gold,Surface.Bronze));
            }
            Brief(s.Light("Rammed",new(.5f,0,1.2f),2.8f,light,Surface.Starburst,.95f),grab-.02f,.26f,.3f);
            Brief(s.Floor("Shock",new(.4f,0,.14f),3.6f,main,Surface.Wave,.85f),grab,.45f,.2f).Lavish=true;
            for(int i=0;i<5;i++){
                float turn=(i-2)*.5f;
                var shard=s.Add($"Shard {i}",Shape.BevelBlock,default,.26f+.05f*(i%3),.2f,i%2==0?rose:shade,Surface.Masonry,new(i*40,20,i*65));
                Arc(shard,new(.7f,.5f*(i-2)*.4f,1.1f),new(.7f-MathF.Cos(turn)*.9f,MathF.Sin(turn)*1.5f,.12f),.6f+.15f*(i%3),8);
                Brief(shard,grab+.01f*i,.42f);shard.SwingDegrees=240;shard.Lavish=i>2;
            }
            var grit=s.Light("Grit",new(.9f,0,1.2f),2.4f,Rgb(.6f,.5f,.45f),Surface.Smoke,.5f);
            Brief(grit,grab+.03f,.7f,.5f);grit.Travel=SZ*.7f;
            s.Lasts(grab+.9f);
        }
        return hit;
    }

    // ── Sand Scarab · Sand Blast · spinning top (Light) ──────────────────────
    // A marble spinning top wound with gold cord whirls in beside the target and
    // flings a ring of golden sand from its rim. The sand scours the target's
    // wards and plates off piece by piece, and the top wobbles and falls on its side.
    float F50SandBlast(Casting c)
    {
        c.Tone=null;
        Color marble=Rgb(.6f,.59f,.56f),vein=Rgb(.45f,.44f,.42f),gold=Rgb(.96f,.76f,.2f),sky=Rgb(.62f,.84f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),scour=hit-born,fling=scour-.24f,topple=scour+.32f;
        c.Beats(formed:born+.4f,act:hit-.26f,settle:hit+.16f,end:hit+1.15f);
        var dir=K9Dir(c);
        var s=c.Stage(born,Vector3.Zero);
        Vector3 ahead=W(dir),lean=W(F48Left(dir));
        foreach(int m in c.Marks){
            var seat=K9Open(Places[m]-dir*.9f,1.3f,-dir);
            Vector3 spot=W(seat),foe=W(Places[m]);
            float chest=Math.Clamp(bodies[m]*.6f,.9f,1.5f);
            var stain=s.Floor($"Stain {m}",spot+SZ*.05f,2.4f,Rgb(.04f,.04f,.03f),Surface.Veil,.55f);
            stain.Blend=Blend.Alpha;stain.StartAt=.2f;stain.FadeIn=.2f;
            // The top turns about its peg, which is its pivot on the floor.
            var top=s.Hub($"Top {m}",spot);
            Arc(top,spot-ahead*2.6f+lean*1.2f,spot,.5f,8);
            for(int k=0;k<=8;k++)top.PathAt.Add(.05f+.3f*k/8f);
            top.Origin=spot;
            top.Animate=(p,t)=>{
                float whirl=t<topple?t*26:topple*26+(t-topple)*13*Math.Max(0,1-(t-topple)/.6f);
                float tilt=t<topple?.06f*MathF.Sin(t*17):Mathf.Lerp(.08f,1.35f,Mathf.SmoothStep(topple,topple+.4f,t));
                var over=new Basis(SZ,Math.Min(t,topple+.4f)*3)*lean;
                p.Node.Basis=new Basis(over.Normalized(),tilt)*new Basis(SZ,whirl)*p.Node.Basis;
            };
            Piece T(Piece q)=>On(q,top);
            T(s.Add($"Peg {m}",Shape.Cone,spot+SZ*.3f,.5f,.6f,gold,Surface.Bronze,new(180,0,0))).Segments=12;
            T(s.Ovoid($"Body {m}",spot+SZ*.95f,SZ,1.5f,1.05f,marble,Surface.Ivory)).Segments=24;
            T(s.Add($"Shoulder {m}",Shape.Cone,spot+SZ*1.6f,1,.6f,vein,Surface.Ivory)).Segments=16;
            T(s.Limb($"Stem {m}",spot+SZ*1.6f,spot+SZ*2.2f,.2f,marble,Surface.Ivory));
            T(s.Ovoid($"Knob {m}",spot+SZ*2.25f,SZ,.34f,.3f,gold,Surface.Bronze));
            for(int k=0;k<3;k++){
                float girth=1.34f+.16f*(1-Math.Abs(k-1));
                var cord=T(s.Add($"Cord {m}/{k}",Shape.Torus,spot+SZ*(.75f+.2f*k),girth,girth,gold,Surface.Bronze));
                cord.Thickness=.07f;cord.Segments=24;
                float turn=k*MathF.Tau/3;
                var stud=spot+new Vector3(.74f*MathF.Cos(turn),.74f*MathF.Sin(turn),.95f);
                T(s.Ovoid($"Sky stud {m}/{k}",stud,SZ,.2f,.2f,sky,Surface.Plasma));
                T(s.Light($"Glint {m}/{k}",stud,.6f,sky,Surface.Spark,.9f)).Lavish=k>0;
            }
            // The sand leaves the rim as a widening ring and scours the foe.
            var ring=s.Floor($"Sand ring {m}",spot+SZ*.1f,1.6f,gold,Surface.Wave,.9f);
            Brief(ring,fling,.5f,.4f);ring.GrowTo=3.4f;
            var spray=s.Light($"Sand {m}",spot+SZ*.9f,2.6f,gold,Surface.Smoke,.5f);
            Brief(spray,fling,.7f,.5f);spray.Sparks=(gold,48,3,1.3f);
            for(int k=0;k<3;k++)
                Brief(s.Streak($"Scour {m}/{k}",spot+SZ*(.8f+.2f*k),foe+SZ*(chest-.3f+.3f*k),.5f,k==1?sky:gold,.85f),fling+.1f+.05f*k,.3f,.5f);
            var away=(foe-spot) with{Z=0};
            away=away.LengthSquared()>.01f?away.Normalized():ahead;
            for(int k=0;k<4;k++){
                var hold=foe+SZ*(chest+.25f*(k-1.5f))+new Basis(SZ,k*1.6f)*away*.55f;
                var end=hold+away*1.6f+new Vector3(0,0,.12f-hold.Z);
                var ward=s.Add($"Ward {m}/{k}",Shape.BevelBlock,hold,.5f,.3f,k%2==0?marble:gold,Surface.Ivory,new(k*30,15,k*50));
                float appear=scour-.2f,shed=scour-.02f+.07f*k;
                ward.StartAt=appear;ward.FadeIn=.1f;
                ward.Path.Add(hold);ward.PathAt.Add(0);
                for(int j=0;j<=6;j++){
                    float along=j/6f;
                    ward.Path.Add(hold.Lerp(end,along)+SZ*(4*along*(1-along)*.9f));
                    ward.PathAt.Add(shed-appear+.36f*along);
                }
                ward.Duration=shed-appear+.4f;ward.EndAtDuration=true;ward.FadeOut=.08f;ward.SwingDegrees=200;ward.Lavish=k==3;
                Brief(s.Light($"Shed {m}/{k}",hold,1.1f,sky,Surface.Starburst,.85f),shed-.01f,.18f,.4f).Lavish=k>1;
            }
            Brief(s.Light($"Scoured {m}",foe+SZ*chest,2.2f,gold.Lerp(Colors.White,.4f),Surface.Starburst,.9f),scour-.02f,.26f,.3f);
            Brief(s.Floor($"Bare {m}",foe+SZ*.09f,2.8f,sky,Surface.Wave,.8f),scour,.5f,.2f);
        }
        s.Lasts(scour+1.1f);
        return born+fling;
    }

    // ── Sand Scarab · Amber Tomb · amber casing ──────────────────────────────
    // Clear amber wells up out of the sand around each foe, climbs to its
    // shoulders and sets hard with a crack, bubbles caught inside. The casings
    // craze and fall away in slabs.
    float F50AmberTomb(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color amber=Rgb(.95f,.6f,.1f),honey=Rgb(1,.8f,.35f),lapis=Rgb(.12f,.2f,.55f),rose=Rgb(.8f,.56f,.46f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),hard=hit-born,craze=hard+.5f;
        c.Beats(formed:born+.8f,act:hit-.14f,settle:hit+.1f,end:hit+1.25f);
        var dir=K9Dir(c);
        var sandbed=c.Stage(born,c.Centre,Heading(dir));
        Ground(sandbed,Vector3.Zero,Math.Max(3,c.Spread*1.5f),main,light,false,craze+.7f);
        sandbed.Lasts(craze+.75f);
        int n=0;
        foreach(int m in c.Marks){
            float tall=Math.Clamp(bodies[m]*.82f,1.1f,2.2f),wide=Math.Clamp(bodies[m]*.75f,1.2f,1.9f),lag=.04f*n;
            var s=c.Stage(born,Places[m],Heading(dir));
            var collar=s.Add("Sand collar",Shape.Torus,new(0,0,.1f),wide+.5f,wide+.5f,rose,Surface.Masonry);
            collar.Thickness=.2f;collar.Segments=18;collar.StartAt=.05f+lag;collar.GrowFrom=.4f;collar.Duration=.25f;
            // The amber climbs from under the floor. A bright skin rides its top.
            Vector3 sunk=new(0,0,-tall*.5f),full=new(0,0,tall*.5f);
            var well=s.Add("Amber",Shape.Cylinder,full,wide,tall,amber,Surface.Plasma,default,.42f);
            well.Segments=10;well.UvScroll=new(.03f,.1f);
            well.Path.AddRange([sunk,full]);well.PathAt.AddRange([.08f+lag,.72f+lag]);
            well.Duration=craze+.1f;well.EndAtDuration=true;well.FadeOut=.2f;
            var depth=s.Add("Lapis shadow",Shape.Cylinder,full,wide*.7f,tall*.96f,lapis,Surface.Plasma,default,.25f);
            depth.Segments=10;
            depth.Path.AddRange([sunk,full]);depth.PathAt.AddRange([.08f+lag,.72f+lag]);
            depth.Duration=craze+.1f;depth.EndAtDuration=true;depth.FadeOut=.2f;depth.Lavish=true;
            var skin=s.Floor("Skin",new(0,0,tall),wide*1.5f,honey,Surface.Stud,.7f);
            skin.Path.AddRange([new Vector3(0,0,.02f),new Vector3(0,0,tall)]);skin.PathAt.AddRange([.08f+lag,.72f+lag]);
            skin.Duration=craze;skin.EndAtDuration=true;skin.FadeOut=.2f;
            for(int i=0;i<3;i++){
                float turn=i*2.4f+n,rad=.25f+.07f*i,rest=tall*(.3f+.2f*i),rises=.2f+.1f*i+lag;
                var low=new Vector3(rad*MathF.Cos(turn),rad*MathF.Sin(turn),.1f);
                var bubble=s.Ovoid($"Bubble {i}",low,SZ,.18f+.04f*(i%2),.18f+.04f*(i%2),honey,Surface.Plasma,.8f);
                bubble.Path.AddRange([low,low with{Z=rest}]);bubble.PathAt.AddRange([0,hard-.02f-rises]);
                bubble.StartAt=rises;bubble.Duration=craze-rises;bubble.EndAtDuration=true;bubble.FadeOut=.1f;bubble.Lavish=i==1;
            }
            // It sets: a flash, a crack up the face and five hard slabs around the foe.
            Brief(s.Light("Set",new(0,0,tall*.6f),3,honey.Lerp(Colors.White,.3f),Surface.Starburst,.95f),hard-.02f,.3f,.3f);
            Brief(s.Streak("Crack",new(.1f,-wide*.3f,.15f),new(-.1f,wide*.2f,tall),.34f,Colors.White.Lerp(honey,.4f),.9f),hard,.5f).Lavish=true;
            Brief(s.Floor("Seal ring",new(0,0,.12f),wide+2,main,Surface.Wave,.85f),hard,.5f,.2f);
            for(int i=0;i<5;i++){
                float turn=i*MathF.Tau/5+.26f,falls=craze-hard+.03f+.03f*i;
                var radial=new Vector3(MathF.Cos(turn),MathF.Sin(turn),0);
                var seat=radial*(wide*.5f);
                var hinge=s.Hub($"Slab hinge {i}",seat);
                hinge.StartAt=hard-.03f;
                hinge.Hinge=new Vector3(-MathF.Sin(turn),MathF.Cos(turn),0);
                hinge.Turn.AddRange([(0,0),(falls,0),(falls+.3f,84)]);
                var slab=On(s.Add($"Slab {i}",Shape.BevelBlock,seat+SZ*(tall*.5f),tall,wide*.5f,i%2==0?amber:amber*.82f,Surface.Plasma,new(0,-90,Mathf.RadToDeg(turn)),.55f),hinge);
                slab.Duration=falls+.42f;slab.EndAtDuration=true;slab.FadeOut=.16f;
            }
            for(int i=0;i<2;i++){
                var dust=s.Light($"Sand dust {i}",new(.7f*(i*2-1),.3f,.5f),2,rose,Surface.Smoke,.45f);
                Brief(dust,craze+.1f+.05f*i,.7f,.5f);dust.Travel=SZ*.7f;dust.Lavish=i==1;
            }
            s.Lasts(craze+.7f);
            n++;
        }
        Quake(c,born+.1f,.04f,.5f);
        return hit-.2f;
    }
}
