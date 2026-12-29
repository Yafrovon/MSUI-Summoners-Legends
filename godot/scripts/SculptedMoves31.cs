using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Family moves for the Cave Trogg (93), the Berserker (94) and the Corsair (95):
// a basic, the second skills and the alternate signatures of each. Every subject
// keeps its own three colours and the caster's element regrades them. The moves
// owned by one element are drawn in that element's colours and switch the regrade off.
public partial class Valley
{
    static Sculptor[] Moves31Table()=>[
        new("kind:93:0","river cobble",(v,c)=>v.F93CobbleCrack(c),.07f,CastMode.Close),
        new("kind:93:1:Dig","antler pick",(v,c)=>v.F93Delve(c),.09f),
        new("kind:93:1:Bash","flint-spiked club",(v,c)=>v.F93RockClub(c),.13f,CastMode.Close),
        new("kind:93:1:Mark","cave-painting slab",(v,c)=>v.F93Taunt(c),.07f),
        new("kind:93:2:Meteor","dripstone mass",(v,c)=>v.F93Stalactites(c),.26f),
        new("kind:94:0","saw-tooth chopper",(v,c)=>v.F94Chop(c),.06f,CastMode.Close),
        new("shelf:kind:94:1:Rally","trophy pole",(v,c)=>v.F94BloodShout(c),0),
        new("kind:94:1:Rip","corded hatchets",(v,c)=>v.F94BloodCut(c),.1f,CastMode.Close),
        new("kind:94:2:Execute","chopping block",(v,c)=>v.F94Decimate(c),.22f,CastMode.Close),
        new("kind:94:2:DrainLife","torc post",(v,c)=>v.F94Bloodlust(c),.14f),
        new("kind:95:0","cut rigging",(v,c)=>v.F95CutLoose(c),.05f,CastMode.Close),
        new("kind:95:1:Pounce","swinging boom",(v,c)=>v.F95Lunge(c),.12f,CastMode.Close),
        new("kind:95:1:Volley","brass blunderbuss",(v,c)=>v.F95Grapeshot(c),.11f),
        new("kind:95:1:Strip","gilded sea chest",(v,c)=>v.F95Plunder(c),.07f),
        new("kind:95:2:Ambush","boarding ramp",(v,c)=>v.F95BoardingRaid(c),.2f,CastMode.Close)];

    // A world point in the axes of a stage that stands at origin, turned by yaw and scaled.
    static Vector3 F93Local(Vector3 origin,float yaw,Vector3 world,float scale=1)
    {
        var g=new Basis(Vector3.Up,-yaw)*(world-origin)/scale;
        return new(g.X,-g.Z,g.Y);
    }
    // A unit's height, kept inside what the props are sized for.
    float F93Tall(int id)=>Math.Clamp(bodies.GetValueOrDefault(id,1.7f),1.1f,2.3f);

    // ── Cobble Crack · river cobble ──────────────────────────────────────────
    // A river cobble comes down on the target's guard, splits clean in half
    // and the two halves spin away.
    float F93CobbleCrack(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color slate=Rgb(.3f,.38f,.52f),ochre=Rgb(.72f,.5f,.16f),moss=Rgb(.25f,.46f,.18f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.22f),land=hit-born;
        foreach(int m in c.Marks){
            float top=F93Tall(m)*.74f;
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2.2f,Rgb(.03f,.03f,.04f),Surface.Veil,.6f).Blend=Blend.Alpha;
            Brief(s.Floor("Ring",new(0,0,.09f),2.8f,main,Surface.Wave,.85f),land,.4f,.2f);
            var meet=new Vector3(-.2f,0,top);
            for(int side=-1;side<=1;side+=2){
                var half=s.Hub($"Half {side}",meet+SY*(side*.17f));
                var start=half.Origin+new Vector3(-.75f,0,1.25f);
                var rest=new Vector3(.15f,side*1.5f,.12f);
                half.Path.AddRange([start,half.Origin]);half.PathAt.AddRange([0,land]);
                for(int k=1;k<=6;k++){
                    float t=k/6f;
                    half.Path.Add(half.Origin.Lerp(rest,t)+SZ*(4*t*(1-t)*.7f));half.PathAt.Add(land+.42f*t);
                }
                half.Hinge=new Vector3(1,0,.3f);half.Turn.AddRange([(0,0),(land,0),(land+.42f,side*330)]);
                Piece H(Piece p){On(p,half);p.EndAtDuration=true;p.Duration=land+.5f;p.FadeOut=.1f;return p;}
                H(s.Ovoid($"Stone {side}",half.Origin,SY,.62f,.34f,slate,Surface.Runestone));
                H(s.Ovoid($"Break {side}",half.Origin-SY*(side*.1f),SY,.5f,.16f,ochre,Surface.Plasma));
                H(s.Ovoid($"Moss {side}",half.Origin+new Vector3(.1f*side,side*.12f,.2f),SZ,.3f,.14f,moss,Surface.Bark));
            }
            Brief(s.Light("Crack",meet,2.2f,light,Surface.Starburst,.95f),land-.02f,.22f,.3f);
            Brief(s.Streak("Seam",meet-SZ*.5f,meet+SZ*.6f,.5f,light,.9f),land,.25f,.4f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                var chip=s.Add($"Chip {i}",Shape.BevelBlock,default,.14f+.03f*(i%2),.11f,i==1?ochre:slate,Surface.Runestone,new(i*40,25,i*70));
                Arc(chip,meet,new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.6f+.15f*(i%3),8);
                Brief(chip,land+.01f*i,.4f);chip.SwingDegrees=260;chip.Lavish=i>1;
            }
            var dust=s.Light("Dust",meet-SZ*.3f,1.7f,Rgb(.5f,.47f,.44f),Surface.Smoke,.45f);
            Brief(dust,land+.02f,.5f,.5f);dust.Travel=SZ*.5f;dust.Lavish=true;
            s.Lasts(land+.6f);
        }
        return hit;
    }

    // ── Delve · antler pick ──────────────────────────────────────────────────
    // A great antler pick swings itself into the floor before the enemy and
    // levers up a slab. Gravel flies off it at every foe and the pick stays planted.
    float F93Delve(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color antler=Rgb(.6f,.54f,.4f),tine=Rgb(.48f,.42f,.3f),slate=Rgb(.3f,.38f,.52f),dark=Rgb(.2f,.25f,.36f),rust=Rgb(.62f,.2f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),land=hit-born;
        float swing=land-.44f,plant=land-.3f;
        c.Beats(formed:born+Math.Min(.3f,swing),act:born+swing,settle:hit+.1f,end:hit+1.1f);
        var dir=K9Dir(c);
        var spot=K9Open(c.Centre-dir*2.6f,1.1f,-dir);
        float yaw=Heading(dir);
        var s=c.Stage(born,spot,yaw);
        Ground(s,new(1.5f,0,0),2.6f,main,light,false,land+1.05f);
        // The pick stands on its butt, winds back and tips forward until a tine is under the slab.
        var pivot=new Vector3(-1.1f,0,.1f);
        var arm=s.Hub("Swing",pivot);
        arm.Hinge=SY;
        arm.Turn.AddRange([(0,-20),(.3f,-38),(swing,-38),(plant,62),(land-.2f,62),(land-.04f,50),(land+.2f,53)]);
        arm.GrowFrom=.2f;arm.Duration=.26f;
        Piece A(Piece p)=>On(p,arm);
        var head=pivot+SZ*2.3f;
        A(s.Limb("Haft",pivot,head,.2f,antler,Surface.Ivory));
        A(s.Limb("Tine",head+new Vector3(-.1f,0,.05f),head+new Vector3(1,0,-.5f),.3f,antler,Surface.Ivory,kind:Shape.Cone));
        A(s.Limb("Back tine",head+new Vector3(.1f,0,.05f),head+new Vector3(-.75f,0,-.2f),.26f,tine,Surface.Ivory,kind:Shape.Cone));
        A(s.Limb("Brow tine",head+new Vector3(.35f,0,-.1f),head+new Vector3(.6f,0,.35f),.16f,tine,Surface.Ivory,kind:Shape.Cone));
        A(s.Ovoid("Burr",head,SY,.42f,.36f,tine,Surface.Ivory));
        for(int i=0;i<3;i++){
            var wrap=A(s.Add($"Binding {i}",Shape.Torus,pivot+SZ*(1.8f+.14f*i),.3f,.3f,rust,Surface.Plasma));
            wrap.Thickness=.3f;wrap.Segments=12;
        }
        // The slab is hinged on its far edge and comes up on the near one.
        var far=new Vector3(2.35f,0,.1f);
        var lever=s.Hub("Lever",far);
        lever.Hinge=SY;lever.Turn.AddRange([(0,0),(land-.2f,0),(land-.04f,26),(land+.25f,20)]);
        var slab=On(s.Add("Slab",Shape.Cylinder,new(1.5f,0,.1f),1.7f,.24f,slate,Surface.Runestone),lever);
        slab.Segments=6;slab.StartAt=plant-.02f;
        On(s.Ovoid("Slab root",new(1.5f,0,-.04f),SZ,1.3f,.3f,dark,Surface.Runestone),lever).StartAt=plant-.02f;
        Brief(s.Light("Planted",new(.95f,0,.3f),2.4f,light,Surface.Starburst,.9f),plant-.02f,.24f,.3f);
        for(int i=0;i<3;i++){
            var puff=s.Light($"Dust {i}",new(.9f+.4f*i,(i-1)*.5f,.35f),1.7f,Rgb(.5f,.47f,.44f),Surface.Smoke,.45f);
            Brief(puff,plant+.03f*i,.7f,.5f);puff.Travel=SZ*.6f;puff.Lavish=i==1;
        }
        int n=0;
        foreach(int m in c.Marks){
            var foot=F93Local(spot,yaw,Places[m]);
            for(int i=0;i<3;i++){
                var stone=s.Add($"Gravel {m}/{i}",Shape.BevelBlock,default,.16f+.04f*i,.13f,i==1?dark:slate,Surface.Runestone,new(i*50,20,i*80));
                float a=i*2.1f+n;
                Arc(stone,new(1.1f,(i-1)*.3f,.75f),foot+new Vector3(.2f*MathF.Cos(a),.2f*MathF.Sin(a),.1f),1+.2f*i,8);
                Brief(stone,land-.2f+.015f*i,.22f);stone.FadeOut=.04f;stone.SwingDegrees=300;stone.Lavish=i==2;
            }
            Brief(s.Light($"Pelt {m}",foot+SZ*.5f,1.8f,light,Surface.Starburst,.9f),land,.24f,.3f);
            Brief(s.Floor($"Scatter {m}",foot+SZ*.09f,2.6f,main,Surface.Wave,.8f),land,.4f,.2f).Lavish=n>0;
            Brief(s.Floor($"Grit {m}",foot+SZ*.07f,2,slate,Surface.Fracture,.7f),land,.7f);
            n++;
        }
        Brief(s.Floor("Dare",new(-.1f,0,.1f),5,light,Surface.Wave,.7f),land+.15f,.6f,.15f);
        s.Lasts(land+1.05f);
        Quake(c,born+plant,.05f,.2f);
        return born+swing;
    }

    // ── Rock Club · flint-spiked club ────────────────────────────────────────
    // The club swells to twice the trogg's height, studded with flints. The
    // overhead blow lands on the target and the flints break off in a ring that pins it.
    float F93RockClub(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color wood=Rgb(.4f,.26f,.14f),knot=Rgb(.28f,.17f,.1f),flint=Rgb(.36f,.42f,.54f),ochre=Rgb(.85f,.65f,.15f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.55f),land=hit-born;
        foreach(int m in c.Marks){
            float tall=Math.Min(F93Tall(m),2.1f);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2.8f,Rgb(.03f,.02f,.02f),Surface.Veil,.65f).Blend=Blend.Alpha;
            var grip=new Vector3(-1.5f,0,.6f);
            float down=Mathf.RadToDeg(MathF.Acos(Math.Clamp((tall-.3f)/2.1f,.2f,.95f)));
            var club=s.Hub("Club",grip);
            club.Hinge=SY;club.Turn.AddRange([(0,-25),(land-.18f,-32),(land,down),(land+.07f,down-7),(land+.3f,down-4)]);
            club.Sizes.AddRange([(0,.5f),(land-.3f,.5f),(land-.16f,1)]);
            Piece C(Piece p){On(p,club);p.EndAtDuration=true;p.Duration=land+.42f;p.FadeOut=.1f;p.FadeIn=.08f;return p;}
            C(s.Limb("Shaft",grip-SZ*.3f,grip+SZ*1.5f,.26f,wood,Surface.Bark));
            C(s.Ovoid("Head",grip+SZ*2.1f,SZ,.95f,1.5f,wood,Surface.Bark));
            C(s.Ovoid("Knot",grip+new Vector3(.2f,.1f,2.5f),new(1,0,.4f),.5f,.4f,knot,Surface.Bark));
            for(int i=0;i<2;i++){
                var band=C(s.Add($"Paint {i}",Shape.Torus,grip+SZ*(1.5f+.75f*i),.5f+.46f*i,.5f+.46f*i,ochre,Surface.Plasma));
                band.Thickness=.14f;band.Segments=16;
            }
            for(int i=0;i<8;i++){
                float a=i*MathF.Tau/4+(i/4)*.8f,z=1.8f+.55f*(i/4);
                var outward=new Vector3(MathF.Cos(a),MathF.Sin(a),.15f);
                var stud=C(s.Limb($"Flint {i}",grip+SZ*z+outward*.36f,grip+SZ*z+outward*.75f,.24f,flint,Surface.Runestone,kind:Shape.Cone));
                stud.Segments=6;stud.Duration=land+.02f;stud.FadeOut=0;stud.Lavish=i>5;
            }
            // The flints leave the head on the blow and stand in a ring, points up and leaning in.
            var burst=new Vector3(.1f,0,tall+.1f);
            for(int i=0;i<8;i++){
                float a=i*MathF.Tau/8+.2f;
                var foot=new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),0);
                var pin=s.Limb($"Pin {i}",foot,foot+new Vector3(-.22f*MathF.Cos(a),-.22f*MathF.Sin(a),.62f),.26f,flint,Surface.Runestone,kind:Shape.Cone);
                pin.Segments=6;
                pin.Path.AddRange([burst,foot+SZ*.4f,foot]);pin.PathAt.AddRange([0,.08f+.01f*i,.12f+.01f*i]);
                pin.StartAt=land;pin.Duration=.62f;pin.EndAtDuration=true;pin.FadeOut=.12f;pin.Lavish=i%2==1;
            }
            Brief(s.Light("Blow",burst,3,light,Surface.Starburst,1),land-.02f,.26f,.3f);
            Brief(s.Floor("Dent",new(0,0,.09f),2.6f,main,Surface.Fracture,.9f),land,.7f);
            Brief(s.Floor("Shock",new(0,0,.13f),3.6f,main,Surface.Wave,.9f),land,.45f,.15f);
            Brief(s.Floor("Pin ring",new(0,0,.11f),2.1f,ochre,Surface.Corona,.7f),land+.12f,.5f,.6f).Lavish=true;
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.4f;
                var dust=s.Light($"Dust {i}",new(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.4f),1.9f,Rgb(.5f,.46f,.42f),Surface.Smoke,.5f);
                Brief(dust,land+.03f*i,.7f,.5f);dust.Travel=SZ*.7f;dust.Lavish=i>0;
            }
            s.Lasts(land+.8f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.2f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.3f,0,.7f,24,true);
        return hit;
    }

    // ── Taunt · cave-painting slab ───────────────────────────────────────────
    // Light only. A slab of white flowstone rises with its painted face to the
    // view. Gold handprints and a hunt light up on it one after another, and a
    // gold handprint slaps down under each foe.
    float F93Taunt(Casting c,bool study=false)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.6f,.59f,.55f),shade=Rgb(.44f,.46f,.5f),niche=Rgb(.24f,.27f,.34f),gold=Rgb(1,.76f,.22f),sky=Rgb(.68f,.88f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),land=hit-born;
        c.Beats(formed:born+.4f,act:hit-.2f,settle:hit+.1f,end:hit+1.1f);
        var dir=K9Dir(c);
        var spot=c.Who.Enemy?K9Open(c.Source+dir*2.2f,1.2f,dir):K9Open(c.Source+new Vector3(.9f,0,-2.3f),1.2f,new Vector3(0,0,-1));
        const float size=1.15f;
        var s=c.Stage(born,spot,Heading(new Vector3(.3f,0,1)),size);
        Ground(s,Vector3.Zero,study?3.65f:3,main,light,false,land+(study?1.22f:1.05f));
        var rise=K9Rise(s,"Rise",Vector3.Zero,3,study?.124f:.04f,.3f,land+(study?.53f:.62f),.32f);
        Piece R(Piece p)=>On(p,rise);
        if(study){
            for(int j=-2;j<=2;j++){
                float h=2.71f-.16f*j+.09f*(j%2);
                R(s.Add("Limestone",Shape.Cylinder,new(-.13f,j*.578f,h*.46f),.782f,h,shade,Surface.Masonry,new(j*3,0,0))).Segments=6;
                R(s.Add("Pigment",Shape.Cylinder,new(.121f,j*.543f,1.31f),.677f,2.21f-j*.15f,niche,Surface.Runestone)).Segments=7;
                R(s.Limb("Chalk seam",new(.42f,j*.544f,.18f),new(.42f,j*.547f,2.48f-j*.15f),.04f,shade,Surface.Masonry));
            }
        }else R(s.Ovoid("Slab",new(0,0,1.45f),SX,2.7f,.62f,stone,Surface.Ivory));
        R(s.Ovoid("Foot",new(0,0,.3f),SZ,2.3f,.8f,shade,Surface.Ivory));
        if(!study)R(s.Ovoid("Wall",new(.12f,0,1.45f),SX,2.2f,.5f,niche,Surface.Runestone));
        for(int side=-1;side<=1;side+=2){
            R(s.Limb($"Column {side}",new(-.1f,side*1.35f,0),new(-.1f,side*1.3f,1.15f),.5f,shade,Surface.Ivory,kind:Shape.Cone)).Segments=8;
            if(!study)R(s.Ovoid($"Drape {side}",new(-.05f,side*.7f,2.7f),SZ,.7f,.4f,stone,Surface.Ivory)).Lavish=side>0;
        }
        float face=study?.512f:.4f;
        Piece Stroke(string name,float y0,float z0,float y1,float z1,float at){
            var line=R(s.Streak(name,new(face,y0,z0),new(face,y1,z1),.11f,gold,.95f,Surface.Plain));
            line.StartAt=at;line.FadeIn=.1f;
            return line;
        }
        for(int i=0;i<3;i++){
            var print=R(s.Add($"Hand {i}",Shape.Rect,new(face,-.6f+.6f*i,i==1?2.15f:1.98f),.5f,.5f,gold,Surface.Pawprint,new(0,0,-90)));
            print.StartAt=.34f+.07f*i;print.FadeIn=.1f;
            var glint=R(s.Light($"Hand light {i}",new(face+.1f,-.6f+.6f*i,i==1?2.15f:1.98f),1,sky,Surface.Spark,.8f));
            Brief(glint,.34f+.07f*i,.3f,.4f);glint.Lavish=i!=1;
        }
        // The hunter with a spear, then the horned beast.
        float then=.55f;
        Stroke("Hunter body",-.6f,.95f,-.6f,1.45f,then);
        Stroke("Hunter leg",-.6f,.95f,-.78f,.68f,then);
        Stroke("Hunter stride",-.6f,.95f,-.42f,.68f,then);
        Stroke("Spear",-.8f,1.25f,-.1f,1.5f,then+.03f);
        R(s.Light("Hunter head",new(face+.02f,-.6f,1.58f),.3f,gold,Surface.Spark,1)).StartAt=then;
        then+=.08f;
        Stroke("Beast back",.15f,1.3f,.85f,1.25f,then);
        Stroke("Beast foreleg",.25f,1.28f,.2f,.95f,then);
        Stroke("Beast hindleg",.75f,1.25f,.8f,.95f,then);
        Stroke("Beast horn",.15f,1.3f,0,1.6f,then+.03f);
        Stroke("Beast tail",.85f,1.25f,1,1.05f,then+.03f).Lavish=true;
        Brief(R(s.Light("Painted",new(face+.1f,0,1.5f),3.4f,sky,Surface.Corona,.7f)),land-.24f,.5f,.6f);
        s.Lasts(land+(study?1.22f:1.05f));

        var air=c.Stage(born,Vector3.Zero);
        var wall=W(spot)+SZ*(1.6f*size);
        int n=0;
        foreach(int m in c.Marks){
            var foot=W(Places[m]);
            var mote=air.Light($"Mote {m}",wall,1.1f,gold,Surface.Spark,1);
            Arc(mote,wall,foot+SZ*2.4f,1.2f,10);
            Brief(mote,land-.32f+.02f*n,.22f,.6f);
            var stain=air.Floor($"Stain {m}",foot+SZ*.06f,2.6f,Rgb(.05f,.04f,.02f),Surface.Veil,.6f);
            stain.Blend=Blend.Alpha;Brief(stain,land-.05f,.95f);
            var print=air.Floor($"Print {m}",foot+SZ*.1f,2.3f,gold,Surface.Pawprint,.95f);
            print.Path.AddRange([foot+SZ*2.4f,foot+SZ*.1f]);print.PathAt.AddRange([0,.1f]);
            print.StartAt=land-.1f;print.Duration=.95f;print.EndAtDuration=true;print.FadeOut=.3f;
            Brief(air.Floor($"Slap {m}",foot+SZ*.13f,3.2f,sky,Surface.Wave,.85f),land,.45f,.2f);
            Brief(air.Light($"Clap {m}",foot+SZ*.6f,2.2f,sky,Surface.Starburst,.9f),land-.01f,.26f,.3f).Lavish=n>1;
            n++;
        }
        air.Lasts(land+1);
        return hit-.22f;
    }

    // ── Stalactites · dripstone mass ─────────────────────────────────────────
    // One enormous cluster of dripstone hangs over the enemy on a neck of rock,
    // dripping. The neck cracks, the mass drops as one piece and bursts into
    // spires that stand in the floor around every foe.
    float F93Stalactites(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ochre=Rgb(.6f,.44f,.22f),pale=Rgb(.56f,.5f,.36f),teal=Rgb(.12f,.5f,.5f),wet=Rgb(.5f,.95f,.95f),violet=Rgb(.3f,.2f,.44f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.3f),land=hit-born,fall=land-.26f;
        c.Beats(formed:born+.5f,act:born+fall,settle:hit+.1f,end:hit+1.2f);
        float size=Math.Clamp(c.Spread/2.6f,1,1.4f),roof=c.Who.Enemy?3.6f:4.3f;
        var s=c.Stage(born,Vector3.Zero);
        var floor=W(c.Centre);
        var high=floor+SZ*roof;
        var shade=s.Floor("Shadow",floor+SZ*.05f,3.6f*size,Rgb(.03f,.02f,.06f),Surface.Veil,.7f);
        shade.Blend=Blend.Alpha;shade.FadeIn=.3f;
        var warn=s.Floor("Warning",floor+SZ*.07f,4.2f*size,main,Surface.Corona,.7f);
        Brief(warn,.1f,land-.1f);warn.FadeIn=.3f;warn.SpinDegreesPerSecond=30;
        var mass=s.Hub("Mass",high);
        mass.Scale=size;mass.GrowFrom=.3f;mass.Duration=.4f;
        mass.Path.AddRange([high+SZ*1.6f,high,high,floor+SZ*.8f]);mass.PathAt.AddRange([0,.4f,fall,land]);
        Piece M(Piece p,float start=0){p.StartAt=start;On(p,mass);p.EndAtDuration=true;p.Duration=land+.06f-p.StartAt;p.FadeOut=0;return p;}
        M(s.Ovoid("Body",high,SZ,2.6f,1.3f,ochre,Surface.Runestone));
        M(s.Ovoid("Shoulder",high+SZ*.45f,SZ,1.7f,.9f,violet,Surface.Runestone));
        (float X,float Y,float Len,float Wide)[] spires=[(0,0,1.7f,.7f),(.7f,.2f,1.2f,.5f),(-.65f,.3f,1.3f,.5f),(.2f,-.7f,1.1f,.45f),
            (-.3f,-.6f,1.4f,.5f),(.95f,-.35f,.8f,.36f),(-1,-.15f,.9f,.36f),(.3f,.8f,.9f,.4f)];
        for(int i=0;i<spires.Length;i++){
            var (x,y,len,wide)=spires[i];
            var root=high+new Vector3(x,y,-.3f);
            var cone=M(s.Limb($"Dripstone {i}",root,root-SZ*len,wide,i%3==2?pale:i%3==1?violet:ochre,Surface.Runestone,kind:Shape.Cone),.03f*i);
            cone.Segments=8;cone.Lavish=i>5;
            if(i<4)M(s.Light($"Bead {i}",root-SZ*(len+.05f),.4f,wet,Surface.Spark,.9f),.03f*i+.1f);
        }
        M(s.Ovoid("Wet",high,SZ,2.7f,1.4f,teal,Surface.Plasma,.3f)).UvScroll=new(0,.2f);
        // The neck stays behind when the mass lets go.
        var neckAt=high+SZ*(.5f*size);
        var neck=s.Limb("Neck",neckAt,neckAt+SZ*1.8f,.6f*size,violet,Surface.Runestone);
        neck.Path.AddRange([neckAt+SZ*1.6f,neckAt]);neck.PathAt.AddRange([0,.4f]);
        neck.Duration=fall+.3f;neck.EndAtDuration=true;neck.FadeOut=.2f;
        var split=s.Streak("Split",neckAt+new Vector3(-.5f,0,.25f)*size,neckAt+new Vector3(.5f,0,.1f)*size,.4f,light,.9f);
        Brief(split,fall-.3f,.34f);split.FlashEvery=.09f;split.FlashOn=.05f;split.JitterDegrees=20;
        Brief(s.Light("Crack",neckAt+SZ*.2f,2.6f,light,Surface.Starburst,1),fall-.06f,.26f,.3f);
        for(int i=0;i<4;i++){
            var tip=high+new Vector3(spires[i].X,spires[i].Y,-.3f-spires[i].Len)*size;
            var pool=floor+new Vector3(spires[i].X,spires[i].Y,0)*size;
            var drop=s.Streak($"Drip {i}",tip+SZ*.3f,tip,.12f,wet,.9f);
            drop.Path.AddRange([tip,pool+SZ*.2f]);
            Brief(drop,.42f+.12f*i,.22f);drop.Lavish=i>1;
            Brief(s.Floor($"Plink {i}",pool+SZ*.09f,1.2f,wet,Surface.Wave,.7f),.62f+.12f*i,.4f,.2f).Lavish=i>1;
        }
        var streak=s.Streak("Fall",high+SZ*2.2f,floor+SZ*.8f,1.6f*size,main,.6f);
        Brief(streak,fall+.08f,.3f,.6f);
        s.Lasts(land+.3f);

        var crater=c.Stage(hit,c.Centre,Heading(K9Dir(c)),c.Spread/3.2f);
        Fissures(crater,main,light);
        Brief(crater.Light("Burst",new(0,0,1),7,light,Surface.Starburst,1),-.02f,.36f,.35f);
        for(int i=0;i<8;i++){
            float a=i*2.399963f,reach=1.5f+.5f*(i%3);
            var shard=crater.Limb($"Shard {i}",default,new(0,0,.7f+.15f*(i%3)),.3f,i%2==0?ochre:pale,Surface.Runestone,kind:Shape.Cone);
            shard.Segments=6;
            Arc(shard,new(0,0,.8f),new(reach*MathF.Cos(a),reach*MathF.Sin(a),.15f),1.4f+.4f*(i%4),8);
            Brief(shard,.02f+.01f*i,.55f+.05f*(i%4));shard.SwingDegrees=360;shard.Lavish=i>4;
        }
        crater.Lasts(1.2f);
        foreach(int m in c.Marks){
            var ring=c.Stage(hit,Places[m]);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.6f+m,len=1+.25f*(i%3);
                var foot=new Vector3(.85f*MathF.Cos(a),.85f*MathF.Sin(a),0);
                var spire=ring.Limb($"Spire {i}",foot,foot+new Vector3(.18f*MathF.Cos(a),.18f*MathF.Sin(a),len),.44f,i%2==0?ochre:violet,Surface.Runestone,kind:Shape.Cone);
                spire.Segments=8;
                spire.Path.AddRange([foot-SZ*(len+.2f),foot,foot,foot-SZ*(len+.3f)]);spire.PathAt.AddRange([.02f*i,.1f+.02f*i,.75f,.98f]);
                spire.Duration=1;spire.EndAtDuration=true;spire.FadeOut=.1f;spire.Lavish=i==3;
            }
            Brief(ring.Floor("Break",new(0,0,.1f),2.8f,main,Surface.Fracture,.9f),0,.9f);
            Brief(ring.Light("Spike",new(0,0,.9f),2.4f,light,Surface.Starburst,.9f),0,.26f,.3f);
            Brief(ring.Floor("Splash",new(0,0,.14f),3.2f,wet,Surface.Wave,.8f),.02f,.45f,.2f).Lavish=true;
            ring.Lasts(1.05f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,44,true);
        Quake(c,born+fall-.1f,.04f,.2f);
        return born+fall;
    }

    // ── Chop · saw-tooth chopper ─────────────────────────────────────────────
    // On the swing the chopper's blade flashes out to twice its length, bites
    // the target and its saw teeth rip free one after another.
    float F94Chop(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.36f,.42f,.52f),keen=Rgb(.52f,.58f,.66f),red=Rgb(.62f,.07f,.08f),brass=Rgb(.78f,.6f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.3f),land=hit-born;
        foreach(int m in c.Marks){
            float chest=F93Tall(m)*.62f;
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2.2f,Rgb(.04f,.01f,.01f),Surface.Veil,.6f).Blend=Blend.Alpha;
            var grip=new Vector3(-1.5f,0,chest+.1f);
            var chop=s.Hub("Chopper",grip);
            chop.Hinge=SY;chop.Turn.AddRange([(0,-72),(land-.14f,-78),(land,6),(land+.08f,1)]);
            chop.Sizes.AddRange([(0,.5f),(land-.14f,.5f),(land-.05f,1)]);
            Piece C(Piece p){On(p,chop);p.EndAtDuration=true;p.Duration=land+.34f;p.FadeOut=.1f;p.FadeIn=.06f;return p;}
            C(s.Limb("Handle",grip-SX*.35f,grip+SX*.3f,.16f,red,Surface.Plasma));
            C(s.Ovoid("Pommel",grip-SX*.4f,SX,.24f,.2f,brass,Surface.Bronze));
            C(s.Add("Blade",Shape.FacetedBlade,grip+SX*1.15f,.74f,1.9f,iron,Surface.Runestone,Aim(SX)));
            C(s.Limb("Spine",grip+new Vector3(.3f,0,.34f),grip+new Vector3(1.7f,0,.2f),.12f,brass,Surface.Bronze));
            // The teeth sit under the blade where it stops and are torn out heel to tip.
            for(int i=0;i<5;i++){
                var seat=grip+new Vector3(.45f+.3f*i,0,-.4f);
                var tooth=s.Limb($"Tooth {i}",seat,seat-SZ*.26f,.16f,keen,Surface.Runestone,kind:Shape.Cone);
                tooth.Segments=6;
                float go=.03f+.05f*i;
                var flung=new Vector3(seat.X+.5f+.1f*i,(i%2*2-1)*.7f,.08f);
                tooth.Path.AddRange([seat,seat]);tooth.PathAt.AddRange([0,go]);
                for(int k=1;k<=5;k++){
                    float t=k/5f;
                    tooth.Path.Add(seat.Lerp(flung,t)+SZ*(4*t*(1-t)*.5f));tooth.PathAt.Add(go+.26f*t);
                }
                tooth.StartAt=land-.02f;tooth.Duration=go+.3f;tooth.EndAtDuration=true;tooth.FadeOut=.06f;tooth.Lavish=i%2==1;
            }
            Brief(s.Light("Bite",new(-.1f,0,chest),2.2f,light,Surface.Starburst,.95f),land-.02f,.22f,.3f);
            Brief(s.Streak("Rip",new(-1,0,chest-.2f),new(.7f,0,chest-.3f),.5f,red,.9f),land+.02f,.3f,.5f);
            Brief(s.Floor("Ring",new(0,0,.09f),2.6f,main,Surface.Wave,.85f),land,.4f,.2f);
            s.Lasts(land+.5f);
        }
        return hit;
    }

    // ── Blood Shout · trophy pole ────────────────────────────────────────────
    // A pole hung with broken helms and red rags is driven into the ground
    // beside the party. The helms swing and clatter, the rags snap out and a
    // red edge runs up each ally.
    float F94BloodShout(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color red=Rgb(.66f,.08f,.08f),iron=Rgb(.34f,.4f,.5f),bone=Rgb(.6f,.54f,.3f),oak=Rgb(.3f,.2f,.13f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),land=hit-born,shout=land-.12f;
        c.Beats(formed:born+.4f,act:hit-.15f,settle:hit+.1f,end:hit+1.05f);
        var dir=K9Dir(c);
        var spot=K9Open(c.Source+dir*2.2f+new Vector3(0,0,-.8f),1.2f,new Vector3(0,0,-1));
        // The yard runs across the view and the rags hang in its plane.
        var s=c.Stage(born,spot,Heading(new Vector3(.3f,0,1)),1.1f);
        s.Floor("Stain",new(0,0,.05f),2.6f,Rgb(.04f,.01f,.01f),Surface.Veil,.7f).Blend=Blend.Alpha;
        Brief(s.Floor("Driven",new(0,0,.09f),2.4f,main,Surface.Fracture,.85f),.2f,land+.6f);
        Brief(s.Floor("Thud",new(0,0,.12f),3.4f,light,Surface.Wave,.8f),.2f,.4f,.2f);
        var pole=s.Hub("Pole",default);
        pole.Path.AddRange([SZ*3.4f,-SZ*.14f,Vector3.Zero,Vector3.Zero,SZ*3.6f]);pole.PathAt.AddRange([0,.2f,.27f,land+.6f,land+.88f]);
        Piece P(Piece p)=>On(p,pole);
        P(s.Limb("Shaft",new(0,0,-.3f),new(0,0,3.3f),.2f,oak,Surface.Bark));
        P(s.Limb("Yard",new(0,-1.05f,2.7f),new(0,1.05f,2.7f),.14f,oak,Surface.Bark));
        for(int side=-1;side<=1;side+=2)
            P(s.Limb($"Horn {side}",new(0,side*.1f,3.25f),new(0,side*.5f,3.75f),.2f,bone,Surface.Ivory,kind:Shape.Cone));
        P(s.Ovoid("Skull cap",new(0,0,3.3f),SZ,.36f,.3f,bone,Surface.Ivory));
        for(int i=0;i<3;i++)P(s.Add($"Iron band {i}",Shape.Torus,new(0,0,.6f+.9f*i),.3f,.3f,iron,Surface.Runestone)).Thickness=.3f;
        (float Y,float Drop)[] hung=[(-.9f,.6f),(.9f,.75f),(-.3f,1.3f)];
        for(int i=0;i<hung.Length;i++){
            var hook=new Vector3(.08f,hung[i].Y,2.7f);
            var sway=P(s.Hub($"Sway {i}",hook));
            float sign=i%2==0?1:-1;
            sway.Hinge=SX;
            sway.Turn.AddRange([(0,0),(.2f,0),(.3f,24*sign),(.45f,-17*sign),(.6f,11*sign),(shout,-4*sign),(shout+.1f,30*sign),
                (shout+.28f,-20*sign),(shout+.46f,9*sign),(shout+.62f,0)]);
            var at=hook-SZ*hung[i].Drop;
            On(s.Limb($"Cord {i}",hook,at+SZ*.2f,.05f,red,Surface.Plasma),sway);
            On(s.Ovoid($"Helm {i}",at,SZ,.5f,.46f,iron,Surface.Runestone),sway);
            var brim=On(s.Add($"Brim {i}",Shape.Torus,at-SZ*.12f,.54f,.54f,i==1?bone:iron,Surface.Runestone),sway);
            brim.Thickness=.16f;brim.Segments=14;
            On(s.Ovoid($"Dent {i}",at+new Vector3(.2f,0,.08f),SX,.2f,.1f,Rgb(.1f,.1f,.14f),Surface.Runestone),sway).Lavish=i==2;
        }
        (float Y,float Z,float Len)[] rags=[(1.05f,2.7f,1.1f),(-1.05f,2.7f,.9f),(0,3.1f,1.3f)];
        for(int i=0;i<rags.Length;i++){
            var tie=new Vector3(-.06f,rags[i].Y,rags[i].Z);
            var flap=P(s.Hub($"Flap {i}",tie));
            flap.Hinge=SX;
            flap.Turn.AddRange([(0,0),(.22f,0),(.32f,26),(.5f,6),(shout-.04f,8),(shout+.06f,84),(shout+.2f,70),(shout+.34f,86),(shout+.6f,40)]);
            On(K9Card(s,$"Rag {i}",tie,.5f,rags[i].Len,red,Surface.Plain,new(180,0,90)),flap);
        }
        for(int i=0;i<3;i++){
            var ring=s.Add($"Shout {i}",Shape.Torus,new(0,0,2.2f),1,1,i==1?light:main,Surface.Plain,default,.55f);
            ring.Thickness=.06f;ring.Segments=28;
            Brief(ring,shout+.08f*i,.5f,.5f);ring.GrowTo=4.5f+i;ring.Lavish=i==2;
        }
        Brief(s.Light("Roar",new(0,0,2.4f),3.6f,light,Surface.Starburst,.8f),shout-.02f,.3f,.3f);
        s.Lasts(land+.95f);
        foreach(int m in c.Marks){
            float tall=F93Tall(m);
            var up=c.Stage(hit,Places[m]);
            Brief(up.Floor("Blood ring",new(0,0,.08f),2.6f,main,Surface.Wave,.85f),0,.5f,.3f);
            for(int side=-1;side<=1;side+=2){
                var run=up.Streak($"Edge {side}",new(0,side*.42f,-.1f),new(0,side*.42f,.8f),.3f,side<0?red:light,.9f);
                Brief(run,.03f*(side+1),.42f);run.Travel=SZ*(tall+.1f);
            }
            Brief(up.Light("Fury",new(0,0,tall*.6f),2.2f,main,Surface.Corona,.6f),.05f,.5f,.6f).Lavish=true;
            up.Lasts(.65f);
        }
        return hit-.2f;
    }

    // ── Blood Cut · corded hatchets ──────────────────────────────────────────
    // Two hatchets on red cords spin out in crossing arcs, bite the target one
    // after the other and stick in its shadow with the cords pulled taut.
    float F94BloodCut(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.36f,.42f,.52f),cord=Rgb(.72f,.06f,.12f),brass=Rgb(.78f,.6f,.2f),haft=Rgb(.34f,.22f,.14f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.36f),land=hit-born;
        foreach(int m in c.Marks){
            float chest=F93Tall(m)*.62f;
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Shadow",new(.2f,0,.05f),2.4f,Rgb(.02f,.02f,.03f),Surface.Veil,.75f).Blend=Blend.Alpha;
            for(int i=0;i<2;i++){
                int side=i*2-1;
                float thrown=.2f*i,bite=land;
                var hand=new Vector3(-1.35f,side*.3f,chest);
                var wide=new Vector3(-.55f,side*1.5f,chest+.6f);
                var mark=new Vector3(-.1f,side*.12f,chest+.05f);
                var stuck=new Vector3(.3f,side*.45f,.14f);
                var butt=stuck+new Vector3(-.44f,0,.83f);
                var axe=s.Hub($"Hatchet {i}",stuck);
                for(int k=0;k<=8;k++){
                    float t=k/8f;
                    axe.Path.Add(hand.Lerp(wide,t).Lerp(wide.Lerp(mark,t),t));axe.PathAt.Add(bite*t);
                }
                axe.Path.Add(stuck);axe.PathAt.Add(bite+.1f);
                axe.StartAt=thrown;axe.Hinge=SY;axe.Turn.AddRange([(0,-200),(bite,520),(bite+.1f,720)]);
                Piece A(Piece p){On(p,axe);p.EndAtDuration=true;p.Duration=land+.75f-thrown;p.FadeOut=.1f;return p;}
                A(s.Limb($"Haft {i}",stuck+new Vector3(.02f,0,.12f),stuck+new Vector3(-.42f,0,.8f),.1f,haft,Surface.Bark));
                A(s.Add($"Head {i}",Shape.BevelBlock,stuck+new Vector3(.06f,0,.2f),.36f,.2f,iron,Surface.Runestone,new(0,35,0)));
                A(s.Limb($"Bit {i}",stuck+new Vector3(.1f,0,.24f),stuck+new Vector3(.2f,0,-.06f),.3f,iron,Surface.Runestone,kind:Shape.Cone));
                A(s.Ovoid($"Cap {i}",butt,SZ,.16f,.16f,brass,Surface.Bronze));
                var glint=s.Light($"Whirl {i}",hand,1.1f,light,Surface.Spark,.8f);
                glint.Path.AddRange(axe.Path);glint.PathAt.AddRange(axe.PathAt);
                glint.StartAt=thrown;glint.Duration=bite;glint.EndAtDuration=true;glint.FadeOut=.05f;glint.Lavish=true;
                float struck=land+.2f*i;
                Brief(s.Light($"Bite {i}",mark,2.2f,light,Surface.Starburst,.95f),struck-.02f,.24f,.3f);
                Brief(s.Streak($"Cut {i}",mark+new Vector3(-.5f,side*.7f,.5f),mark+new Vector3(.4f,-side*.5f,-.4f),.5f,cord,.9f),struck,.3f,.5f);
                Brief(s.Streak($"Cord {i}",hand,butt,.09f,cord,.95f,Surface.Plain),struck+.1f,.62f-.2f*i);
                Brief(s.Floor($"Stick {i}",new(stuck.X,stuck.Y,.09f),1.6f,main,Surface.Wave,.8f),struck+.1f,.35f,.3f).Lavish=i==1;
            }
            s.Lasts(land+.85f);
        }
        Quake(c,hit+.2f,.05f,.15f);
        return hit;
    }

    // ── Decimate · chopping block ────────────────────────────────────────────
    // A scarred timber block bound in iron heaves up from the ground before the
    // target. One blow splits block and floor and the two halves fall apart.
    float F94Decimate(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color oak=Rgb(.42f,.28f,.15f),heart=Rgb(.6f,.44f,.24f),iron=Rgb(.3f,.36f,.48f),red=Rgb(.6f,.07f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),land=hit-born;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m],Heading(c.Line),1.15f);
            var seat=new Vector3(-.55f,0,0);
            Ground(s,seat,2.6f,main,light,false,land+1.1f);
            var rise=K9Rise(s,"Rise",seat,1.3f,.04f,.26f,land+.7f,.3f);
            for(int side=-1;side<=1;side+=2){
                var half=On(s.Hub($"Half {side}",seat+new Vector3(0,side*.82f,0)),rise);
                half.Hinge=SX;
                half.Turn.AddRange([(0,0),(land,0),(land+.22f,-side*78),(land+.3f,-side*70),(land+.38f,-side*76)]);
                Piece H(Piece p)=>On(p,half);
                H(s.Add($"Timber {side}",Shape.BevelBlock,seat+new Vector3(0,side*.41f,.42f),1.05f,.82f,oak,Surface.Bark));
                H(s.Ovoid($"Heartwood {side}",seat+new Vector3(0,side*.04f,.42f),SY,.7f,.08f,heart,Surface.Bark));
                for(int k=-1;k<=1;k+=2){
                    float x=seat.X+k*.34f;
                    H(s.Limb($"Strap {side}/{k}",new(x,side*.02f,.85f),new(x,side*.84f,.85f),.11f,iron,Surface.Runestone));
                    H(s.Limb($"Hoop {side}/{k}",new(x,side*.84f,.85f),new(x,side*.84f,.02f),.11f,iron,Surface.Runestone)).Lavish=k>0;
                    H(s.Ovoid($"Rivet {side}/{k}",new(x,side*.84f,.85f),SZ,.2f,.2f,iron,Surface.Runestone));
                }
                H(s.Ovoid($"Old blood {side}",seat+new Vector3(.05f,side*.3f,.84f),SZ,.5f,.06f,red,Surface.Plasma));
            }
            On(K9Card(s,"Rag",seat+new Vector3(-.54f,.2f,.8f),.3f,.6f,red,Surface.Plain,new(180,0,90)),rise);
            Brief(s.Streak("Blow",new(-1.6f,0,2.6f),new(-.3f,0,.5f),1.3f,light,.95f),land-.06f,.26f,.4f);
            Brief(s.Light("Split",seat+SZ*.9f,4.2f,light,Surface.Starburst,1),land-.02f,.3f,.3f);
            Brief(s.Streak("Cleft",new(-2.6f,0,.2f),new(1.6f,0,.2f),1.1f,light,.9f),land,.4f,.3f);
            var crack=s.Floor("Floor split",new(-.4f,0,.11f),5,main,Surface.Fracture,.95f);
            crack.StartAt=land;crack.FadeIn=.05f;
            Brief(s.Floor("Shock",new(-.4f,0,.15f),6,main,Surface.Wave,.9f),land,.55f,.12f);
            Brief(s.Floor("Aftershock",new(-.4f,0,.18f),4.6f,light,Surface.Wave,.75f),land+.12f,.55f,.12f).Lavish=true;
            for(int i=0;i<8;i++){
                float a=i*MathF.Tau/8+.3f;
                var chip=s.Add($"Splinter {i}",Shape.FacetedBlade,default,.12f,.5f+.1f*(i%3),i%3==0?heart:oak,Surface.Bark,new(i*37,40,i*71));
                Arc(chip,seat+SZ*.8f,seat+new Vector3(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),.1f),1+.3f*(i%3),8);
                Brief(chip,land+.01f*i,.5f+.05f*(i%3));chip.SwingDegrees=400;chip.Lavish=i>4;
            }
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3;
                var dust=s.Light($"Dust {i}",seat+new Vector3(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.45f),2.2f,Rgb(.5f,.45f,.4f),Surface.Smoke,.5f);
                Brief(dust,land+.03f*i,.9f,.5f);dust.Travel=SZ*.8f;dust.Lavish=i>0;
            }
            s.Lasts(land+1.1f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,40,true);
        Quake(c,born+.05f,.06f,.25f);
        return hit;
    }

    // ── Bloodlust · torc post ────────────────────────────────────────────────
    // Light only. A white stone post rises beside the berserker and roars. A
    // gold torc is wrenched from each foe, sails back and rings down onto the
    // post. The stack blazes and its light pours into the berserker.
    float F94Bloodlust(Casting c)
    {
        c.Tone=null;
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.6f,.59f,.56f),shade=Rgb(.42f,.45f,.5f),gold=Rgb(1,.76f,.22f),sky=Rgb(.66f,.88f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.1f),land=hit-born,roar=land-.16f,blaze=land+.66f;
        c.Beats(formed:born+.5f,act:hit-.18f,settle:hit+.1f,end:hit+1.3f);
        var dir=K9Dir(c);
        var spot=K9Open(c.Source+dir*2f+new Vector3(0,0,-.9f),1.1f,new Vector3(0,0,-1));
        const float size=1.15f;
        var s=c.Stage(born,spot,Heading(dir),size);
        Ground(s,Vector3.Zero,2.4f,main,light,false,land+1.25f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.8f,.04f,.34f,land+.95f,.3f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Add("Plinth",Shape.Cylinder,new(0,0,.14f),1.1f,.28f,shade,Surface.Masonry)).Segments=8;
        R(s.Limb("Post",new(0,0,.2f),new(0,0,2.3f),.46f,stone,Surface.Ivory));
        R(s.Ovoid("Cap",new(0,0,2.34f),SZ,.5f,.4f,stone,Surface.Ivory));
        for(int i=0;i<3;i++){
            var groove=R(s.Add($"Groove {i}",Shape.Torus,new(0,0,.5f+.16f*i),.5f,.5f,shade,Surface.Runestone));
            groove.Thickness=.1f;groove.Segments=16;groove.Lavish=i==1;
        }
        for(int i=0;i<3;i++){
            var call=s.Add($"Roar {i}",Shape.Torus,new(0,0,1.6f),1,1,i==1?gold:sky,Surface.Plain,default,.55f);
            call.Thickness=.06f;call.Segments=28;
            Brief(call,roar+.07f*i,.5f,.5f);call.GrowTo=4+i;call.Lavish=i==2;
        }
        Brief(s.Light("Bellow",new(0,0,1.8f),3.2f,sky,Surface.Starburst,.85f),roar-.02f,.3f,.3f);
        Brief(s.Light("Blaze",new(0,0,1.5f),3.6f,sky,Surface.Corona,.9f),blaze,.5f,.5f);
        for(int i=0;i<2;i++)
            Brief(s.Light($"Gold fire {i}",new(0,0,1.2f+.7f*i),2-.4f*i,gold,Surface.Flame,.95f),blaze+.04f*i,.45f,.5f).Lavish=i==1;
        s.Lasts(land+1.25f);

        // The torcs cross the field in world space and drop onto the post in order.
        var air=c.Stage(born,Vector3.Zero);
        var top=W(spot)+SZ*(2.9f*size);
        int n=0;
        foreach(int m in c.Marks){
            var chest=W(Places[m])+SZ*(F93Tall(m)*.75f);
            var seatAt=W(spot)+SZ*((1+.2f*n)*size);
            float go=land+.03f*n;
            var torc=air.Add($"Torc {m}",Shape.Torus,chest,.8f,.8f,gold,Surface.Mint);
            torc.Thickness=.2f;torc.Segments=20;
            for(int k=0;k<=10;k++){
                float t=k/10f;
                torc.Path.Add(chest.Lerp(top,t)+SZ*(4*t*(1-t)*1.4f));torc.PathAt.Add(.42f*t);
            }
            torc.Path.Add(seatAt);torc.PathAt.Add(.55f);
            torc.Hinge=SY;torc.Turn.AddRange([(0,0),(.42f,720),(.55f,720)]);
            torc.StartAt=go;torc.Duration=land+1.05f-go;torc.EndAtDuration=true;torc.FadeOut=.12f;
            Brief(air.Light($"Wrench {m}",chest,2.4f,gold,Surface.Starburst,.95f),land-.02f,.26f,.3f);
            Brief(air.Floor($"Robbed {m}",W(Places[m])+SZ*.1f,3,sky,Surface.Wave,.8f),land,.45f,.2f).Lavish=n>1;
            var gleam=air.Light($"Gleam {m}",chest,.9f,gold,Surface.Spark,.9f);
            gleam.Path.AddRange(torc.Path);gleam.PathAt.AddRange(torc.PathAt);
            gleam.StartAt=go;gleam.Duration=.55f;gleam.EndAtDuration=true;gleam.FadeOut=.05f;gleam.Lavish=n>0;
            Brief(air.Light($"Clang {m}",seatAt,1.6f,sky,Surface.Starburst,.9f),go+.55f,.2f,.4f);
            n++;
        }
        var stackTop=W(spot)+SZ*(1.6f*size);
        var heartAt=W(c.Source)+SZ*(F93Tall(c.Who.Id)*.7f);
        Brief(air.Streak("Pour",stackTop,heartAt,.7f,sky,.9f),blaze+.08f,.42f,.5f);
        for(int i=0;i<4;i++){
            var mote=air.Light($"Mote {i}",stackTop,.8f,i%2==0?gold:sky,Surface.Spark,.95f);
            Arc(mote,stackTop,heartAt,.7f+.25f*i,8);
            Brief(mote,blaze+.06f+.05f*i,.3f,.6f);mote.Lavish=i>1;
        }
        Brief(air.Light("Fed",heartAt,2.6f,sky,Surface.Starburst,.85f),blaze+.36f,.3f,.3f);
        Brief(air.Floor("Glutted",W(c.Source)+SZ*.1f,3,gold,Surface.Wave,.8f),blaze+.36f,.45f,.2f);
        air.Lasts(land+1.25f);
        return hit-.2f;
    }

    // ── Cut Loose · cut rigging ──────────────────────────────────────────────
    // Three taut ropes spring up across the target. The cutlass severs them in
    // one stroke and the loose ends whip the target.
    float F95CutLoose(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color hemp=Rgb(.62f,.5f,.3f),navy=Rgb(.12f,.18f,.42f),blood=Rgb(.5f,.08f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.3f),land=hit-born;
        foreach(int m in c.Marks){
            float tall=F93Tall(m);
            var s=c.Stage(born,Places[m],Heading(c.Line));
            s.Floor("Stain",new(0,0,.05f),2.2f,Rgb(.02f,.03f,.06f),Surface.Veil,.55f).Blend=Blend.Alpha;
            // A spar on the high side and a cleat on the low side carry the ropes.
            var spar=s.Limb("Spar",new(-.1f,1.25f,-.2f),new(-.1f,1.25f,tall+.75f),.14f,navy,Surface.Runestone);
            spar.Sizes.AddRange([(0,.1f),(.1f,1)]);spar.EndAtDuration=true;spar.Duration=land+.5f;spar.FadeOut=.1f;
            var knob=s.Ovoid("Truck",new(-.1f,1.25f,tall+.8f),SZ,.26f,.2f,blood,Surface.Plasma);
            knob.StartAt=.08f;knob.EndAtDuration=true;knob.Duration=land+.42f;knob.FadeOut=.1f;
            var cleat=s.Add("Cleat",Shape.BevelBlock,new(-.1f,-1.25f,.1f),.5f,.2f,navy,Surface.Runestone);
            cleat.EndAtDuration=true;cleat.Duration=land+.5f;cleat.FadeOut=.1f;
            for(int i=0;i<3;i++){
                float x=-.3f+.16f*i;
                Vector3 low=new(x,-1.25f,.12f),high=new(x,1.2f,tall+.15f+.2f*i),mid=low.Lerp(high,.5f);
                var rope=s.Limb($"Rope {i}",low,high,.08f,hemp,Surface.Bark);
                rope.Sizes.AddRange([(0,.08f),(.12f,1)]);
                rope.StartAt=.03f*i;rope.Duration=land-.03f*i;rope.EndAtDuration=true;rope.FadeOut=0;
                for(int tip=0;tip<2;tip++){
                    var loose=s.Limb($"End {i}/{tip}",tip==0?low:high,mid,.08f,i==1?blood:hemp,Surface.Bark);
                    loose.Hinge=SX;
                    if(tip==0)loose.Turn.AddRange([(0,0),(.07f,-16),(.18f,22),(.4f,-35)]);
                    else loose.Turn.AddRange([(0,0),(.07f,14),(.18f,-20),(.4f,70)]);
                    Brief(loose,land,.46f);loose.FadeOut=.1f;loose.Lavish=i==2;
                }
            }
            Brief(s.Streak("Stroke",new(-.9f,-.5f,tall*.4f),new(.5f,.4f,tall*.9f),.7f,light,.95f),land-.04f,.22f,.4f);
            Brief(s.Light("Parted",new(-.15f,0,tall*.6f),2.2f,light,Surface.Starburst,.95f),land-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.09f),2.6f,main,Surface.Wave,.85f),land,.4f,.2f);
            Brief(s.Streak("Lash",new(-.3f,-.6f,tall*.75f),new(.3f,.5f,tall*.45f),.4f,blood,.9f),land+.12f,.24f,.5f).Lavish=true;
            s.Lasts(land+.55f);
        }
        return hit;
    }

    // ── Lunge · swinging boom ────────────────────────────────────────────────
    // A mast stub rises behind the target with a boom and its furled sail. As
    // the corsair lunges the boom swings round on the mast and clubs the target.
    float F95Lunge(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color walnut=Rgb(.36f,.22f,.13f),sail=Rgb(.6f,.56f,.44f),green=Rgb(.12f,.5f,.4f),black=Rgb(.2f,.22f,.26f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.72f),land=hit-born;
        foreach(int m in c.Marks){
            float chest=F93Tall(m)*.6f;
            var s=c.Stage(born,Places[m],Heading(c.Line));
            var foot=new Vector3(1.15f,0,0);
            Ground(s,foot,2,main,light,false,land+.95f);
            var rise=K9Rise(s,"Rise",foot,3,.03f,.24f,land+.55f,.3f);
            Piece R(Piece p)=>On(p,rise);
            R(s.Limb("Mast",foot-SZ*.2f,foot+SZ*2.7f,.3f,walnut,Surface.Bark));
            R(s.Ovoid("Truck",foot+SZ*2.75f,SZ,.4f,.22f,green,Surface.Plasma));
            for(int i=0;i<2;i++){
                var hoop=R(s.Add($"Hoop {i}",Shape.Torus,foot+SZ*(chest-.2f+.4f*i),.4f,.4f,black,Surface.Runestone));
                hoop.Thickness=.2f;hoop.Segments=14;
            }
            // The boom starts pointing away from the target and comes round through it.
            var neck=foot+SZ*chest;
            var boom=R(s.Hub("Boom",neck));
            boom.Hinge=SZ;
            boom.Turn.AddRange([(0,-55),(land-.2f,-70),(land,90),(land+.1f,122),(land+.3f,114)]);
            Piece B(Piece p)=>On(p,boom);
            B(s.Limb("Spar",neck+SY*.1f,neck+SY*1.6f,.2f,walnut,Surface.Bark));
            B(s.Ovoid("Furled sail",neck+new Vector3(0,.85f,.2f),SY,.36f,1.25f,sail,Surface.Ivory));
            for(int i=0;i<3;i++){
                var tie=B(s.Add($"Gasket {i}",Shape.Torus,neck+new Vector3(0,.4f+.45f*i,.14f),.5f,.5f,green,Surface.Plasma,Aim(SY)));
                tie.Thickness=.14f;tie.Segments=12;
            }
            B(s.Ovoid("Boom end",neck+SY*1.62f,SY,.28f,.2f,black,Surface.Runestone));
            var wake=B(s.Streak("Sweep",neck+new Vector3(.9f,1.3f,0),neck+new Vector3(0,1.4f,0),.7f,light,.7f));
            wake.StartAt=land-.2f;wake.Duration=.34f;wake.EndAtDuration=true;
            Brief(s.Light("Clubbed",new(0,0,chest),3,light,Surface.Starburst,1),land-.02f,.26f,.3f);
            Brief(s.Floor("Flattened",new(-.3f,0,.09f),2.6f,main,Surface.Fracture,.85f),land,.7f);
            Brief(s.Floor("Shock",new(0,0,.13f),3.6f,main,Surface.Wave,.9f),land,.45f,.15f);
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+2;
                var dust=s.Light($"Dust {i}",new(1.1f*MathF.Cos(a)-.4f,1.1f*MathF.Sin(a),.4f),1.9f,Rgb(.5f,.47f,.42f),Surface.Smoke,.5f);
                Brief(dust,land+.03f*i,.7f,.5f);dust.Travel=SZ*.7f;dust.Lavish=i>0;
            }
            s.Lasts(land+.95f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        Scatter(fx,c.Pal,Up*.4f,0,.7f,22,true);
        return hit;
    }

    // ── Grapeshot · brass blunderbuss ────────────────────────────────────────
    // A bell-mouthed blunderbuss on a swivel post rises beside the corsair. Its
    // hammer cocks and it fires a spread of shot onto every foe, cocks again
    // and fires again. Smoke hangs low over the enemy.
    float F95Grapeshot(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color brass=Rgb(.8f,.62f,.2f),navy=Rgb(.12f,.18f,.42f),stock=Rgb(.45f,.1f,.1f),bore=Rgb(.05f,.05f,.07f),smoke=Rgb(.5f,.5f,.52f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),land=hit-born;
        float fire=land-.1f,again=fire+.26f;
        c.Beats(formed:born+.42f,act:born+fire-.04f,settle:hit+.3f,end:hit+1.15f);
        var dir=K9Dir(c);
        var spot=K9Open(c.Source+dir*1.9f+new Vector3(0,0,-.9f),1.1f,new Vector3(0,0,-1));
        var aim=c.Centre-spot;aim.Y=0;
        float yaw=Heading(aim);
        const float size=1.25f;
        var s=c.Stage(born,spot,yaw,size);
        Ground(s,Vector3.Zero,1.9f,main,light,false,land+1.1f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2,.04f,.26f,land+.8f,.3f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Limb("Post",new(0,0,-.2f),new(0,0,1.05f),.22f,navy,Surface.Runestone));
        var yoke=R(s.Add("Yoke",Shape.Torus,new(0,0,1.1f),.44f,.44f,navy,Surface.Runestone,new(90,0,0)));
        yoke.Thickness=.24f;yoke.Segments=14;
        // The gun kicks its muzzle up on each shot.
        var breech=new Vector3(0,0,1.2f);
        var gun=R(s.Hub("Gun",breech));
        gun.Hinge=SY;
        gun.Turn.AddRange([(0,-10),(fire,-10),(fire+.05f,-26),(fire+.2f,-10),(again,-10),(again+.05f,-28),(again+.22f,-8)]);
        Piece G(Piece p)=>On(p,gun);
        G(s.Limb("Barrel",breech-SX*.25f,breech+SX*1.05f,.26f,brass,Surface.Bronze));
        G(s.Limb("Bell",breech+SX*1.5f,breech+SX*.95f,.66f,brass,Surface.Bronze,kind:Shape.Cone));
        G(s.Ovoid("Bore",breech+SX*1.5f,SX,.5f,.06f,bore,Surface.Runestone));
        var lip=G(s.Add("Lip",Shape.Torus,breech+SX*1.5f,.66f,.66f,brass,Surface.Bronze,Aim(SX)));
        lip.Thickness=.12f;lip.Segments=18;
        for(int i=0;i<2;i++){
            var band=G(s.Add($"Band {i}",Shape.Torus,breech+SX*(.1f+.5f*i),.3f,.3f,navy,Surface.Runestone,Aim(SX)));
            band.Thickness=.2f;band.Segments=12;
        }
        G(s.Limb("Stock",breech-SX*.2f,breech+new Vector3(-.95f,0,-.3f),.24f,stock,Surface.Bark));
        G(s.Ovoid("Butt",breech+new Vector3(-1,0,-.32f),new(1,0,.3f),.34f,.3f,stock,Surface.Bark));
        var cock=G(s.Hub("Hammer",breech+new Vector3(-.12f,0,.14f)));
        cock.Hinge=SY;
        cock.Turn.AddRange([(0,0),(.34f,0),(.46f,-55),(fire-.02f,-55),(fire,0),(fire+.1f,0),(again-.1f,-55),(again-.02f,-55),(again,0)]);
        On(s.Limb("Hammer arm",cock.Origin,cock.Origin+new Vector3(.02f,0,.24f),.08f,navy,Surface.Runestone),cock);
        On(s.Ovoid("Flint",cock.Origin+new Vector3(.06f,0,.26f),SX,.12f,.14f,stock,Surface.Plasma),cock);
        var muzzle=new Vector3(1.53f,0,1.47f);
        for(int v=0;v<2;v++){
            float at=v==0?fire:again;
            Brief(s.Light($"Flash {v}",muzzle+SX*.3f,2.6f,light,Surface.Starburst,1),at-.01f,.2f,.3f);
            Brief(s.Light($"Fire {v}",muzzle+SX*.5f,1.6f,Rgb(1,.8f,.4f),Surface.Flame,.95f),at,.18f,.5f);
            var puff=s.Light($"Powder smoke {v}",muzzle+SX*.6f,1.6f,smoke,Surface.Smoke,.6f);
            puff.Blend=Blend.Alpha;Brief(puff,at+.02f,.7f,.5f);puff.Travel=new Vector3(.8f,0,.5f);puff.Lavish=v==1;
            int n=0;
            foreach(int m in c.Marks){
                var foe=F93Local(spot,yaw,Places[m],size)+SZ*(.9f/size);
                Brief(s.Streak($"Shot {v}/{m}",muzzle,foe,.3f,light,.9f),at,.12f,.6f);
                for(int k=0;k<3;k++){
                    var ball=s.Add($"Ball {v}/{m}/{k}",Shape.Sphere,muzzle,.14f,.14f,bore,Surface.Runestone);
                    ball.Path.AddRange([muzzle,foe+new Vector3(0,(k-1)*.3f,(k%2)*.25f)]);
                    Brief(ball,at+.01f*k,.1f);ball.FadeOut=.02f;ball.Lavish=k>0;
                }
                Brief(s.Light($"Pepper {v}/{m}",foe,1.9f-.3f*v,light,Surface.Starburst,.9f),at+.1f,.2f,.3f);
                if(v==0)Brief(s.Floor($"Spray {m}",new(foe.X,foe.Y,.1f),2.8f,main,Surface.Wave,.8f),at+.1f,.4f,.2f).Lavish=n>1;
                n++;
            }
        }
        var over=F93Local(spot,yaw,c.Centre,size);
        for(int i=0;i<4;i++){
            var haze=s.Light($"Haze {i}",over+new Vector3(-.6f+.5f*i,(i%2*2-1)*.7f,.45f),2.6f,smoke,Surface.Smoke,.5f);
            haze.Blend=Blend.Alpha;Brief(haze,land+.05f+.07f*i,.95f,.6f);haze.Travel=new Vector3(.3f,0,.25f);haze.Lavish=i%2==1;
        }
        s.Lasts(land+1.1f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.4f,4);
        Scatter(fx,c.Pal,Up*.5f,0,.7f,28,true);
        Quake(c,hit+.26f,.05f,.15f);
        return born+fire-.04f;
    }

    // ── Plunder · gilded sea chest ───────────────────────────────────────────
    // Light only. A white coffer banded in gold lands open beside the target.
    // The target's plates and wards are pulled off it as gold glints into the
    // chest, and the lid slams on its hinge.
    float F95Plunder(Casting c)
    {
        c.Tone=null;
        Color wood=Rgb(.6f,.6f,.56f),shade=Rgb(.44f,.46f,.5f),gold=Rgb(1,.76f,.22f),sky=Rgb(.66f,.88f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.75f),land=hit-born,slam=land+.5f;
        c.Beats(formed:born+.3f,act:hit-.1f,settle:hit+.1f,end:hit+1.15f);
        var dir=K9Dir(c);
        const float size=1.1f;
        foreach(int m in c.Marks){
            // The chest stands across the view with its hinge upstage, so the open lid leans away.
            var spot=K9Open(Places[m]-dir*1.5f,.9f,-dir);
            var s=c.Stage(born,spot,0,size);
            s.Floor("Stain",new(0,0,.05f),2.4f,Rgb(.03f,.03f,.05f),Surface.Veil,.6f).Blend=Blend.Alpha;
            Brief(s.Floor("Landing",new(0,0,.1f),3,sky,Surface.Wave,.85f),.18f,.4f,.2f);
            var drop=s.Hub("Drop",default);
            drop.Path.AddRange([SZ*3.2f,Vector3.Zero,SZ*.16f,Vector3.Zero,Vector3.Zero,SZ*3.4f]);
            drop.PathAt.AddRange([0,.18f,.25f,.32f,slam+.3f,slam+.55f]);
            Piece D(Piece p)=>On(p,drop);
            D(s.Add("Coffer",Shape.BevelBlock,new(0,0,.37f),1.3f,.72f,wood,Surface.Ivory));
            for(int i=-1;i<=1;i++)D(s.Add($"Band {i}",Shape.BevelBlock,new(i*.45f,0,.37f),.12f,.78f,gold,Surface.Mint));
            D(s.Ovoid("Hasp",new(0,-.4f,.5f),SY,.2f,.1f,gold,Surface.Mint));
            for(int i=-1;i<=1;i+=2)D(s.Ovoid($"Foot {i}",new(i*.5f,0,.04f),SX,.3f,.3f,shade,Surface.Ivory)).Lavish=true;
            var lid=D(s.Hub("Lid",new(0,.36f,.73f)));
            lid.Hinge=SX;
            lid.Turn.AddRange([(0,-108),(slam-.1f,-108),(slam,0),(slam+.04f,-7),(slam+.1f,0)]);
            On(s.Ovoid("Lid shell",new(0,0,.73f),SX,.72f,1.3f,wood,Surface.Ivory),lid);
            for(int i=-1;i<=1;i++){
                var strap=On(s.Add($"Lid band {i}",Shape.Torus,new(i*.45f,0,.73f),.72f,.72f,gold,Surface.Mint,Aim(SX)),lid);
                strap.Thickness=.16f;strap.Segments=16;
            }
            var hoard=D(s.Light("Hoard glow",new(0,0,.8f),1.6f,gold,Surface.Corona,.7f));
            hoard.StartAt=.2f;hoard.EndAtDuration=true;hoard.Duration=slam-.2f;
            // What is stripped leaves the target in pieces and falls into the open chest.
            var foe=F93Local(spot,0,Places[m],size);
            var chest=foe+SZ*(F93Tall(m)*.62f/size);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5,go=land+.05f*i;
                var off=chest+new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.25f*MathF.Sin(a*2));
                var inside=new Vector3((i-2)*.18f,0,.62f);
                var plate=s.Add($"Plate {i}",Shape.FacetedBlade,off,.3f,.46f,i%2==0?gold:shade,i%2==0?Surface.Mint:Surface.Runestone,new(i*50,30,i*70));
                plate.Path.Add(off);plate.PathAt.Add(0);
                for(int k=1;k<=8;k++){
                    float t=k/8f;
                    plate.Path.Add(off.Lerp(inside,t)+SZ*(4*t*(1-t)*.9f));plate.PathAt.Add(.3f*t);
                }
                plate.StartAt=go;plate.Duration=.32f;plate.EndAtDuration=true;plate.FadeOut=.05f;plate.SwingDegrees=360;plate.Lavish=i>2;
                var glint=s.Light($"Glint {i}",off,.7f,gold,Surface.Spark,.95f);
                glint.Path.AddRange(plate.Path);glint.PathAt.AddRange(plate.PathAt);
                glint.StartAt=go;glint.Duration=.32f;glint.EndAtDuration=true;glint.FadeOut=.05f;glint.Lavish=i%2==1;
            }
            var ward=s.Add("Ward",Shape.Torus,foe+SZ*.9f,1.5f,1.5f,sky,Surface.Plain,default,.6f);
            ward.Thickness=.07f;ward.Segments=28;
            ward.Path.AddRange([foe+SZ*.9f,foe+SZ*1.3f,new Vector3(0,0,.7f)]);ward.PathAt.AddRange([0,.12f,.42f]);
            ward.Sizes.AddRange([(0,1),(.12f,1.1f),(.42f,.25f)]);
            Brief(ward,land-.04f,.46f);
            Brief(s.Light("Stripped",chest,2.4f,sky,Surface.Starburst,.95f),land-.02f,.26f,.3f);
            Brief(s.Floor("Bared",foe+SZ*.1f,3,sky,Surface.Wave,.8f),land,.45f,.2f);
            Brief(s.Light("Slam",new(0,0,.8f),2.6f,gold,Surface.Starburst,.95f),slam-.01f,.24f,.3f);
            Brief(s.Floor("Shut ring",new(0,0,.12f),3,gold,Surface.Wave,.8f),slam,.4f,.2f).Lavish=true;
            for(int i=0;i<4;i++){
                var spark=s.Light($"Sparkle {i}",new(-.5f+.33f*i,-.3f,.9f+.2f*(i%2)),.5f,sky,Surface.Spark,.9f);
                Brief(spark,slam+.03f*i,.4f);spark.Travel=SZ*.6f;spark.Lavish=i>1;
            }
            s.Lasts(slam+.6f);
        }
        return hit-.15f;
    }

    // ── Boarding Raid · boarding ramp ────────────────────────────────────────
    // A spiked boarding ramp on a pivot post drops onto the target and its
    // spike tears the guard away. The corsair strikes twice, and the ramp lifts
    // and is gone.
    float F95BoardingRaid(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color walnut=Rgb(.36f,.22f,.13f),plank=Rgb(.46f,.3f,.17f),iron=Rgb(.33f,.38f,.48f),cable=Rgb(.48f,.08f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1),land=hit-born;
        float fell=land-.46f,down=land-.3f,lift=land+.48f;
        var dir=K9Dir(c);
        // The post stands beside the lane on its upstage side, clear of the corsair's run.
        var across=new Vector3(dir.Z,0,-dir.X);
        if(across.Z>0)across=-across;
        foreach(int m in c.Marks){
            float tall=F93Tall(m);
            var post=K9Open(Places[m]-dir*2.1f+across*1.3f,.7f,across);
            var reach=Places[m]-post;reach.Y=0;
            float gap=Math.Max(1,reach.Length()),span=Math.Clamp(gap-.15f,1.6f,3.2f);
            var s=c.Stage(born,post,Heading(reach));
            Ground(s,Vector3.Zero,2,main,light,false,land+1.1f);
            var rise=K9Rise(s,"Rise",Vector3.Zero,2.4f,.03f,.25f,land+.78f,.3f);
            Piece R(Piece p)=>On(p,rise);
            const float top=1.75f;
            R(s.Limb("Pivot post",new(0,0,-.2f),new(0,0,top+.1f),.3f,walnut,Surface.Bark));
            R(s.Ovoid("Post cap",new(0,0,top+.2f),SZ,.4f,.3f,iron,Surface.Runestone));
            var axle=R(s.Add("Axle",Shape.Cylinder,new(0,0,top),.2f,1,iron,Surface.Runestone,new(90,0,0)));
            axle.Segments=10;
            // The ramp stands on end, drops to rest its far end on the target and lifts again.
            var hingeAt=new Vector3(0,0,top);
            float slope=Mathf.RadToDeg(MathF.Asin(Math.Clamp((top-tall*.55f)/span,.05f,.6f)));
            var ramp=R(s.Hub("Ramp",hingeAt));
            ramp.Hinge=SY;
            ramp.Turn.AddRange([(0,-82),(fell,-82),(down,slope+5),(down+.07f,slope-4),(down+.16f,slope),(lift,slope),(lift+.28f,-84)]);
            ramp.GrowFrom=.3f;ramp.Duration=.3f;
            Piece P(Piece p)=>On(p,ramp);
            for(int k=-1;k<=1;k+=2){
                P(s.Limb($"Rail {k}",hingeAt+new Vector3(0,k*.38f,0),hingeAt+new Vector3(span,k*.38f,0),.14f,walnut,Surface.Bark));
                P(s.Limb($"Stanchion {k}",hingeAt+new Vector3(span-.25f,k*.4f,0),hingeAt+new Vector3(span-.25f,k*.4f,.6f),.08f,iron,Surface.Runestone)).Lavish=k>0;
                P(s.Limb($"Hand rope {k}",hingeAt+new Vector3(.1f,k*.4f,.7f),hingeAt+new Vector3(span-.25f,k*.4f,.58f),.07f,cable,Surface.Plasma));
            }
            int boards=(int)(span/.42f);
            for(int i=0;i<boards;i++){
                var board=P(s.Limb($"Plank {i}",hingeAt+new Vector3(.3f+.42f*i,-.44f,.06f),hingeAt+new Vector3(.3f+.42f*i,.44f,.06f),.3f,i%2==0?plank:walnut,Surface.Bark));
                board.Segments=6;board.Lavish=i%2==1;
            }
            P(s.Limb("Shoe",hingeAt+new Vector3(span,-.46f,0),hingeAt+new Vector3(span,.46f,0),.2f,iron,Surface.Runestone));
            P(s.Limb("Spike",hingeAt+new Vector3(span-.1f,0,-.05f),hingeAt+new Vector3(span+.05f,0,-.75f),.3f,iron,Surface.Runestone,kind:Shape.Cone));
            // The guard is knocked off the target where the spike comes down.
            var foe=new Vector3(gap,0,0);
            var held=foe+new Vector3(-.35f,0,tall*.6f);
            var guard=s.Ovoid("Guard",held,SX,.9f,.14f,iron,Surface.Runestone);
            Arc(guard,held,foe+new Vector3(.4f,-1.6f,.1f),1.2f,8);
            Brief(guard,down,.45f);guard.SwingDegrees=420;guard.FadeOut=.08f;
            Brief(s.Light("Tear",held,2.6f,light,Surface.Starburst,.95f),down-.02f,.26f,.3f);
            Brief(s.Floor("Thump",foe+SZ*.1f,3.4f,main,Surface.Wave,.85f),down,.45f,.2f);
            for(int i=0;i<2;i++){
                float at=land+.2f*i;
                int sign=i*2-1;
                Brief(s.Streak($"Cut {i}",foe+new Vector3(-.7f,sign*.6f,tall*.9f),foe+new Vector3(.5f,-sign*.5f,tall*.3f),.6f,i==0?light:main,.95f),at-.03f,.24f,.4f);
                Brief(s.Light($"Strike {i}",foe+SZ*(tall*.6f),2.6f-.3f*i,light,Surface.Starburst,.95f),at-.02f,.24f,.3f);
            }
            Brief(s.Floor("Scuffle",foe+SZ*.08f,2.6f,main,Surface.Fracture,.8f),land,.8f);
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+1;
                var dust=s.Light($"Dust {i}",foe+new Vector3(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.4f),1.9f,Rgb(.5f,.47f,.42f),Surface.Smoke,.5f);
                Brief(dust,down+.03f*i,.7f,.5f);dust.Travel=SZ*.7f;dust.Lavish=i>0;
            }
            s.Lasts(land+1.1f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,5);
        Scatter(fx,c.Pal,Up*.4f,0,.8f,30,true);
        Quake(c,born+down,.07f,.2f);Quake(c,hit+.2f,.06f,.15f);
        return hit;
    }
}
