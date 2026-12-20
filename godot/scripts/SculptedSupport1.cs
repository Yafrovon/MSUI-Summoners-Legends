using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The support package's other buffing second skills: five Quicken, three Prolong, two Riposte, three Mirror and
// three Aegis casts. Each stands on a skeleton from SculptedSupport0.cs.
public partial class Valley
{
    static Sculptor[] Support1Table()=>[
        new("kind:55:1:Quicken","kodo horn",(v,c)=>v.F55StampedeCall(c),0),
        new("kind:28:1:Quicken","hoof wheel",(v,c)=>v.F28Gallop(c),0),
        new("kind:95:1:Quicken","ship's bell and helm",(v,c)=>v.F95AllHands(c),0),
        new("kind:6:1:Quicken","shoal",(v,c)=>v.F6RipCurrent(c),0),
        new("kind:13:1:Quicken","wind-borne quill",(v,c)=>v.F13Tailwind(c),0),
        new("kind:30:1:Prolong","pine sprig",(v,c)=>v.F30Evergreen(c),0),
        new("kind:80:1:Prolong","growth-ring stump",(v,c)=>v.F80SlowGrowth(c),0),
        new("kind:85:1:Prolong","moonlit owl mask",(v,c)=>v.F85MoonlitWatch(c),0),
        new("kind:90:1:Riposte","parrying trident",(v,c)=>v.F90TridentParry(c),0),
        new("kind:87:1:Riposte","snapping muzzle",(v,c)=>v.F87SnapBack(c),0),
        new("kind:76:1:Mirror","scale screen",(v,c)=>v.F76MirrorScales(c),0),
        new("kind:99:1:Mirror","mirror buckler",(v,c)=>v.F99SpellReflection(c),0),
        new("kind:65:1:Mirror","thorn cuirass",(v,c)=>v.F65BriarMail(c),0),
        new("kind:53:1:Aegis","amber wing",(v,c)=>v.F53WingGuard(c),0),
        new("kind:81:1:Aegis","sheltering branch",(v,c)=>v.F81ShelteringBough(c),0),
        new("kind:49:1:Aegis","chitin palisade",(v,c)=>v.F49CarapaceWall(c),0)];

    // The way to the enemy in an unturned stage's axes.
    static Vector3 SpAhead(Casting c)=>W(c.Facing.Normalized());

    // ── Plains Kodo · Stampede Call · kodo horn ──────────────────────────────
    // A great curved horn in a timber cradle tips its bell to the sky and is
    // blown. Dust trails race across the party from behind.
    float F55StampedeCall(Casting c)
    {
        Color horn=Rgb(.6f,.54f,.4f),band=Rgb(.72f,.15f,.12f),wood=Rgb(.4f,.26f,.15f),brass=Rgb(.85f,.62f,.22f),dust=Rgb(.6f,.5f,.36f);
        return SpParty(c,1,1.05f,2.4f,false,(s,R,hit)=>{
            for(int k=-1;k<=1;k+=2){
                R(s.Limb($"Leg a{k}",new(-.5f,k*.6f,0),new(-.1f,k*.2f,1),.16f,wood,Surface.Plank));
                R(s.Limb($"Leg b{k}",new(.5f,k*.6f,0),new(.1f,k*.2f,1),.16f,wood,Surface.Plank)).StartAt=.04f;
            }
            var tilt=R(s.Hub("Tilt",new(0,0,1)));
            tilt.Hinge=SY;tilt.Turn.AddRange([(0,0),(.3f,0),(hit-.35f,-22),(hit-.05f,-34),(hit+.3f,-26)]);
            Piece T(Piece p)=>On(p,tilt);
            // Six lengths from the mouthpiece to the bell, each wider than the last.
            for(int i=0;i<6;i++){
                float u=i/5f,v=(i+1)/5f;
                Vector3 a=new(-1.1f+2*u,0,1.05f+.5f*u*u),b=new(-1.1f+2*v,0,1.05f+.5f*v*v);
                T(s.Limb($"Horn {i}",a,b,.16f+.5f*v,i%2==0?horn:horn*.85f,Surface.Ivory)).StartAt=.03f*i;
            }
            T(s.Add("Bell rim",Shape.Torus,new(.95f,0,1.57f),.56f,.56f,brass,Surface.Bronze,new(0,70,0))).Thickness=.2f;
            T(s.Add("Mouth ring",Shape.Torus,new(-1.1f,0,1.05f),.18f,.18f,brass,Surface.Bronze,new(0,90,0))).Thickness=.3f;
            for(int i=0;i<2;i++)T(s.Add($"Cloth {i}",Shape.Torus,new(-.5f+.7f*i,0,1.12f+.12f*i),.26f+.1f*i,.26f+.1f*i,band,Surface.Folio,new(0,84,0))).Thickness=.26f;
            T(s.Limb("Tassel",new(-.5f,.2f,1.05f),new(-.6f,.3f,.45f),.14f,band,Surface.Folio,kind:Shape.Cone));
            for(int i=0;i<3;i++){
                var blast=s.Add($"Blast {i}",Shape.Torus,new(1.1f,0,1.9f),.5f,.5f,i==2?c.Light:c.Main,Surface.Plain,new(0,60,0),.6f);
                blast.Thickness=.06f;blast.Segments=24;Brief(blast,hit-.3f+.14f*i,.45f,.5f);blast.GrowTo=3.4f;blast.Travel=new(1.2f,0,1.4f);blast.Lavish=i==1;
            }
        },(f,m,foot,hit,from)=>{
            // A trail of dust that overtakes the ally from behind.
            var back=-SpAhead(c);
            for(int i=0;i<3;i++){
                var puff=f.Light($"Dust {m}/{i}",foot+back*(1.4f-.4f*i)+SZ*.3f,.9f+.2f*i,dust,Surface.Smoke,.55f);
                Brief(puff,hit+.04f*i,.5f,.5f);puff.Travel=-back*2.2f;puff.Lavish=i>0;
            }
            Brief(f.Streak($"Rush {m}",foot+back*1.8f+SZ*.5f,foot-back*.9f+SZ*.5f,.5f,c.Light,.6f),hit+.02f,.35f,.5f);
        },crown:1.9f);
    }

    // ── Centaur Skirmisher · Gallop · hoof wheel ─────────────────────────────
    // Four legs on one hub turn like a wheel at full stride, shod hooves
    // striking the ground one after another. Each strike sends a spurt forward.
    float F28Gallop(Casting c)
    {
        Color hide=Rgb(.52f,.3f,.18f),hoof=Rgb(.16f,.13f,.12f),tuft=Rgb(.6f,.55f,.42f),shoe=Rgb(.85f,.65f,.2f);
        return SpParty(c,1,1.05f,2.4f,false,(s,R,hit)=>{
            var wheel=R(s.Hub("Wheel",new(0,0,1.35f)));
            float spin=hit+.5f;
            wheel.Animate=(p,t)=>p.Node.Basis=new Basis(SY,MathF.Pow(Math.Clamp(t/spin,0,1.1f),1.6f)*4.5f*MathF.Tau);
            Piece Wh(Piece p)=>On(p,wheel);
            Wh(s.Ovoid("Boss",new(0,0,1.35f),SY,.6f,.5f,shoe,Surface.Bronze));
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4;
                Vector3 dir=new(MathF.Cos(a),0,MathF.Sin(a)),side=new(-MathF.Sin(a),0,MathF.Cos(a)),hub=new(0,0,1.35f);
                Wh(s.Limb($"Thigh {i}",hub+dir*.2f,hub+dir*.75f+side*.12f,.34f,hide,Surface.Carving)).StartAt=.04f*i;
                Wh(s.Limb($"Shank {i}",hub+dir*.75f+side*.12f,hub+dir*1.15f-side*.1f,.22f,hide*.85f,Surface.Carving));
                Wh(s.Ovoid($"Fetlock {i}",hub+dir*1.1f-side*.08f,SY,.4f,.3f,tuft,Surface.Ivory)).Lavish=i%2==1;
                Wh(s.Limb($"Hoof {i}",hub+dir*1.15f-side*.1f,hub+dir*1.38f-side*.2f,.36f,hoof,Surface.Runestone));
                Wh(s.Add($"Shoe {i}",Shape.Torus,hub+dir*1.38f-side*.2f,.2f,.2f,shoe,Surface.Bronze,new(0,-Mathf.RadToDeg(a)+90,0))).Thickness=.3f;
            }
            for(int i=0;i<4;i++){
                float at=hit-.42f+.14f*i;
                Brief(s.Floor($"Strike {i}",new(.2f,0,.1f),1.6f,c.Main,Surface.Wave,.8f),at,.3f,.4f).Lavish=i<3;
                var clod=s.Light($"Clod {i}",new(.3f,.2f*(i-1.5f),.3f),.8f,tuft,Surface.Smoke,.5f);
                Brief(clod,at,.4f,.5f);clod.Travel=new(-1.2f,0,.6f);clod.Lavish=true;
            }
        },(f,m,foot,hit,from)=>{
            var ahead=SpAhead(c);
            for(int i=0;i<2;i++){
                var print=f.Add($"Print {m}/{i}",Shape.Torus,foot+ahead*(.5f+.5f*i)+SZ*.08f,.26f,.26f,shoe,Surface.Plain,default,.75f);
                print.Thickness=.2f;print.Segments=16;Brief(print,hit+.06f*i,.5f,.6f);
            }
            Brief(f.Streak($"Stride {m}",foot-ahead*.8f+SZ*.6f,foot+ahead*1.3f+SZ*.6f,.5f,c.Light,.6f),hit+.02f,.35f,.5f).Lavish=true;
        },crown:1.5f);
    }

    // ── Corsair · All Hands · ship's bell and helm ───────────────────────────
    // A helm wheel and the ship's bell on its gallows come up through a pool.
    // The wheel spins hard over and the bell is rung three times.
    float F95AllHands(Casting c)
    {
        Color brass=Rgb(.86f,.65f,.25f),oak=Rgb(.42f,.28f,.16f),rope=Rgb(.6f,.54f,.38f),navy=Rgb(.16f,.27f,.5f);
        return SpParty(c,1.05f,1.05f,2.5f,true,(s,R,hit)=>{
            R(s.Limb("Pedestal",default,new(0,0,1),.3f,oak,Surface.Plank));
            var wheel=R(s.Hub("Wheel",new(.2f,0,1.15f)));
            wheel.Animate=(p,t)=>p.Node.Basis=new Basis(SX,MathF.Sin(Math.Clamp(t/(hit+.4f),0,1)*MathF.PI*.5f)*3.2f*MathF.Tau);
            Piece Wh(Piece p)=>On(p,wheel);
            Wh(s.Add("Rim",Shape.Torus,new(.2f,0,1.15f),.78f,.78f,oak,Surface.Plank,new(0,90,0))).Thickness=.12f;
            Wh(s.Ovoid("Nave",new(.2f,0,1.15f),SX,.3f,.3f,brass,Surface.Bronze));
            for(int i=0;i<8;i++){
                float a=i*MathF.Tau/8;
                Vector3 dir=new(0,MathF.Cos(a),MathF.Sin(a));
                Wh(s.Limb($"Spoke {i}",new Vector3(.2f,0,1.15f)+dir*.1f,new Vector3(.2f,0,1.15f)+dir*1.02f,.09f,i%2==0?oak:navy,Surface.Plank)).Lavish=i%2==1;
            }
            // The gallows stands behind the wheel and the bell hangs over it.
            R(s.Limb("Gallows",new(-.45f,0,0),new(-.45f,0,2.9f),.18f,oak,Surface.Plank));
            R(s.Limb("Arm",new(-.45f,0,2.85f),new(.35f,0,2.85f),.14f,oak,Surface.Plank));
            var bell=R(s.Hub("Bell",new(.3f,0,2.8f)));
            bell.Hinge=SX;bell.Turn.AddRange([(0,0),(hit-.5f,0),(hit-.4f,26),(hit-.25f,-24),(hit-.1f,24),(hit,-22),(hit+.15f,14),(hit+.4f,0)]);
            On(s.Limb("Bell body",new(.3f,0,2.75f),new(.3f,0,2.2f),.7f,brass,Surface.Bronze,kind:Shape.Cone),bell).Euler+=new Vector3(180,0,0);
            On(s.Add("Bell lip",Shape.Torus,new(.3f,0,2.2f),.42f,.42f,brass,Surface.Bronze),bell).Thickness=.16f;
            On(s.Limb("Lanyard",new(.3f,0,2.25f),new(.3f,0,1.9f),.06f,rope,Surface.Ivory),bell);
            for(int i=0;i<3;i++){
                var peal=s.Add($"Peal {i}",Shape.Torus,new(.3f,0,2.3f),.6f,.6f,i==2?c.Light:c.Main,Surface.Plain,default,.6f);
                peal.Thickness=.05f;peal.Segments=28;Brief(peal,hit-.4f+.2f*i,.5f,.5f);peal.GrowTo=5;peal.Lavish=i==1;
            }
        },(f,m,foot,hit,from)=>{
            var knot=f.Add($"Coil {m}",Shape.Torus,foot+SZ*.14f,.5f,.5f,rope,Surface.Ivory);
            knot.Thickness=.14f;Brief(knot,hit+.02f,.6f,.3f);knot.Travel=SZ*1.3f;knot.Lavish=true;
        },crown:2.4f);
    }

    // ── Murloc Tidecaller · Rip Current · shoal ──────────────────────────────
    // Four silver fish race in a tight ring over a whirling pool, faster and
    // faster. At the call one darts out along the current to each ally.
    float F6RipCurrent(Casting c)
    {
        Color silver=Rgb(.55f,.6f,.62f),teal=Rgb(.15f,.62f,.6f),fin=Rgb(.92f,.5f,.2f),eye=Rgb(.1f,.1f,.12f);
        return SpParty(c,1,1,2.6f,true,(s,R,hit)=>{
            var ring=R(s.Hub("Shoal",new(0,0,1.1f)));
            ring.Animate=(p,t)=>p.Node.Basis=new Basis(SZ,MathF.Pow(Math.Clamp(t/(hit+.4f),0,1.1f),1.7f)*5*MathF.Tau);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4;
                Vector3 at=new(1.05f*MathF.Cos(a),1.05f*MathF.Sin(a),1.1f+.15f*(i%2)),along=new(-MathF.Sin(a),MathF.Cos(a),0);
                Piece Fi(Piece p){On(p,ring);p.StartAt=.05f*i;return SpUntil(p,hit+.05f,.1f);}
                Fi(s.Ovoid($"Body {i}",at,along,.34f,.95f,silver,Surface.Ivory));
                Fi(s.Limb($"Tail {i}",at-along*.4f,at-along*.8f,.4f,fin,Surface.Folio,kind:Shape.Cone)).Euler+=new Vector3(180,0,0);
                Fi(s.Limb($"Dorsal {i}",at+SZ*.12f,at+SZ*.4f-along*.15f,.2f,fin,Surface.Folio,kind:Shape.Cone));
                Fi(s.Ovoid($"Eye {i}",at+along*.3f+SZ*.06f,SZ,.1f,.1f,eye,Surface.Runestone)).Lavish=true;
            }
            for(int i=0;i<3;i++){
                var swirl=R(s.Add($"Current {i}",Shape.Torus,new(0,0,.5f+.4f*i),1.3f-.2f*i,1.3f-.2f*i,i==1?c.Light:teal,Surface.Plain,default,.5f));
                swirl.Thickness=.07f;swirl.Segments=28;swirl.SpinDegreesPerSecond=240;swirl.Lavish=i==1;
            }
            Brief(s.Light("Scatter",new(0,0,1.2f),3,c.Light,Surface.Starburst,.8f),hit-.02f,.3f,.3f);
        },(f,m,foot,hit,from)=>{
            // The fish that reaches this ally, and the wake it leaves.
            var dart=f.Ovoid($"Dart {m}",from,foot+SZ-from,.3f,.85f,silver,Surface.Ivory);
            dart.Path.AddRange([from,foot+SZ*1.1f]);Brief(dart,hit,.22f);
            Brief(f.Streak($"Wake {m}",from,foot+SZ*1.1f,.4f,teal,.7f),hit+.02f,.4f,.5f);
            Brief(f.Floor($"Splash {m}",foot+SZ*.12f,2,c.Light,Surface.Accretion,.7f),hit+.2f,.5f,.4f).Lavish=true;
        },crown:1.1f);
    }

    // ── Wind Spirit · Tailwind · wind-borne quill ────────────────────────────
    // One great flight feather hangs in the air over a pool, shivering. Three
    // gusts take it and it sails forward across the party.
    float F13Tailwind(Casting c)
    {
        Color vane=Rgb(.6f,.6f,.57f),tip=Rgb(.46f,.28f,.18f),shaft=Rgb(.82f,.66f,.3f),gust=Rgb(.5f,.75f,.9f);
        return SpParty(c,1,1.1f,2.2f,true,(s,R,hit)=>{
            var glide=R(s.Hub("Glide",new(0,0,1.6f)));
            glide.Path.AddRange([new(0,0,1.6f),new(0,0,1.75f),new(-.3f,0,1.6f),new(3.2f,0,2.1f)]);
            glide.PathAt.AddRange([0,.4f,hit-.1f,hit+.5f]);
            glide.Hinge=SY;glide.Turn.AddRange([(0,-50),(.4f,-58),(hit-.2f,-44),(hit,-78),(hit+.5f,-84)]);
            Piece G(Piece p)=>On(p,glide);
            G(s.Limb("Shaft",new(0,0,.9f),new(0,0,2.9f),.09f,shaft,Surface.Ivory));
            // Barbs in pairs up the shaft: pale near the quill, brown at the tip.
            for(int i=0;i<7;i++){
                float z=1.25f+.24f*i,reach=.5f-.045f*Math.Abs(i-2.5f);
                for(int k=-1;k<=1;k+=2){
                    var barb=G(s.Limb($"Barb {i}/{k}",new(0,0,z),new(0,k*reach,z+.3f),.24f,i>4?tip:vane,Surface.Ivory,kind:Shape.Cone));
                    barb.StartAt=.02f*i;barb.Lavish=i%2==1&&k==1;
                }
            }
            G(s.Ovoid("Quill knob",new(0,0,.9f),SZ,.14f,.2f,shaft,Surface.Bronze));
            for(int i=0;i<3;i++){
                var blow=s.Streak($"Gust {i}",new(-2.4f,.5f*(i-1),1.5f+.3f*i),new(.4f,.4f*(i-1),1.6f+.3f*i),.7f,i==1?c.Light:gust,.6f,Surface.Slipstream);
                Brief(blow,hit-.28f+.09f*i,.45f,.6f);blow.Travel=SX*2.2f;blow.Lavish=i==2;
            }
        },(f,m,foot,hit,from)=>{
            var ahead=SpAhead(c);
            Brief(f.Streak($"Draft {m}",foot-ahead*1.6f+SZ*1.1f,foot+ahead*1.1f+SZ*1.1f,.6f,gust,.65f,Surface.Slipstream),hit+.03f,.4f,.5f);
            var down=f.Limb($"Down {m}",foot-ahead*.6f+SZ*1.9f,foot-ahead*.35f+SZ*1.6f,.2f,vane,Surface.Ivory,kind:Shape.Cone);
            Brief(down,hit+.05f,.6f);down.Travel=ahead*1.4f-SZ*.6f;down.SwingDegrees=90;down.Lavish=true;
        },crown:2);
    }

    // ── Grove Dryad · Evergreen · pine sprig ─────────────────────────────────
    // A pine sprig stands upright in a whirl of falling autumn leaves. The
    // leaves drop and brown; the sprig swells and stays green.
    float F30Evergreen(Casting c)
    {
        Color needle=Rgb(.15f,.52f,.26f),bark=Rgb(.42f,.27f,.15f),amber=Rgb(.92f,.52f,.15f),red=Rgb(.8f,.22f,.15f);
        return SpParty(c,1,1.1f,2.2f,false,(s,R,hit)=>{
            var sprig=R(s.Hub("Sprig",default));
            sprig.Sizes.AddRange([(0,1),(hit-.25f,1),(hit,1.28f),(hit+.3f,1.15f)]);
            Piece Sp(Piece p)=>On(p,sprig);
            Sp(s.Limb("Stem",default,new(0,0,2.5f),.18f,bark,Surface.Bark));
            for(int i=0;i<6;i++){
                float z=.7f+.3f*i,reach=.95f-.12f*i;
                for(int k=0;k<4;k++){
                    float a=k*MathF.Tau/4+i*.7f;
                    var spray=Sp(s.Limb($"Needles {i}/{k}",new(0,0,z),new(reach*MathF.Cos(a),reach*MathF.Sin(a),z+.25f),.36f,i%2==0?needle:needle*.8f,Surface.Carving,kind:Shape.Cone));
                    spray.StartAt=.02f*i;spray.Lavish=(i+k)%3==0;
                }
            }
            Sp(s.Limb("Leader",new(0,0,2.4f),new(0,0,3),.3f,needle,Surface.Carving,kind:Shape.Cone));
            for(int i=0;i<3;i++)Sp(s.Ovoid($"Cone {i}",new(.3f*MathF.Cos(i*2.1f),.3f*MathF.Sin(i*2.1f),1.3f+.4f*i),SZ,.2f,.34f,bark,Surface.Bark)).Lavish=i==1;
            // Leaves circle down around it for the whole cast.
            for(int i=0;i<10;i++){
                float a=i*MathF.Tau/10,from=.1f+.07f*i;
                var leaf=s.Light($"Leaf {i}",new(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),3.1f),.5f,i%2==0?amber:red,Surface.Leaf,.9f);
                Brief(leaf,from,hit+.5f-from);leaf.Travel=new(-.8f*MathF.Sin(a),.8f*MathF.Cos(a),-2.9f);leaf.SwingDegrees=200;leaf.Lavish=i%3==0;
            }
            Brief(s.Light("Sap",new(0,0,1.6f),3,needle.Lerp(c.Light,.5f),Surface.Corona,.6f),hit-.03f,.45f,.4f);
        },(f,m,foot,hit,from)=>{
            var twig=f.Limb($"Twig {m}",foot+new Vector3(.3f,.2f,.1f),foot+new Vector3(.3f,.2f,.9f),.34f,needle,Surface.Carving,kind:Shape.Cone);
            Brief(Sprout(twig,hit+.03f,.25f),hit+.03f,.7f,.1f);
        },crown:2.2f);
    }

    // ── Sapling · Slow Growth · growth-ring stump ────────────────────────────
    // A broad cut stump rises showing its rings. The rings spread outward one
    // after another and a green shoot unfurls from the heart.
    float F80SlowGrowth(Casting c)
    {
        Color wood=Rgb(.62f,.43f,.25f),ring=Rgb(.35f,.22f,.12f),shoot=Rgb(.3f,.76f,.3f),moss=Rgb(.3f,.46f,.2f);
        return SpParty(c,1,1.1f,2.6f,false,(s,R,hit)=>{
            R(s.Limb("Bole",default,new(0,0,.85f),2.1f,ring,Surface.Bark));
            R(s.Limb("Cut",new(0,0,.8f),new(0,0,.92f),2,wood,Surface.Plank));
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.4f;
                R(s.Limb($"Root {i}",new(.8f*MathF.Cos(a),.8f*MathF.Sin(a),.5f),new(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),0),.4f,ring,Surface.Bark,kind:Shape.Cone)).StartAt=.03f*i;
                R(s.Ovoid($"Moss {i}",new(.95f*MathF.Cos(a+.5f),.95f*MathF.Sin(a+.5f),.75f),SZ,.5f,.2f,moss,Surface.Carving)).Lavish=i%2==0;
            }
            for(int i=0;i<4;i++){
                var year=R(s.Add($"Year {i}",Shape.Torus,new(0,0,.95f),.2f+.2f*i,.2f+.2f*i,ring,Surface.Carving));
                year.Thickness=.1f;year.Segments=24;
                year.Sizes.AddRange([(0,.2f),(.3f+.12f*i,.2f),(.42f+.12f*i,1.15f),(.55f+.12f*i,1)]);
                var pulse=s.Add($"Growth {i}",Shape.Torus,new(0,0,1),.3f+.2f*i,.3f+.2f*i,i==3?c.Light:c.Main,Surface.Plain,default,.6f);
                pulse.Thickness=.05f;pulse.Segments=28;Brief(pulse,hit-.36f+.12f*i,.5f,.6f);pulse.GrowTo=3.2f;pulse.Lavish=i%2==1;
            }
            var stalk=R(s.Limb("Shoot",new(0,0,.92f),new(0,0,1.7f),.12f,shoot,Surface.Carving));
            Sprout(stalk,hit-.3f,.3f);
            for(int k=-1;k<=1;k+=2){
                var leaf=R(s.Hub($"Leaf hinge {k}",new(0,0,1.65f)));
                leaf.StartAt=hit-.12f;leaf.Hinge=SX;leaf.Turn.AddRange([(0,-k*80),(.3f,k*20),(.5f,k*8)]);
                On(Sprout(s.Ovoid($"Leaf {k}",new(0,k*.38f,1.75f),SY,.34f,.8f,shoot,Surface.Carving),hit-.12f,.25f),leaf);
            }
        },(f,m,foot,hit,from)=>{
            var band=f.Add($"Ring {m}a",Shape.Torus,foot+SZ*.12f,.6f,.6f,wood,Surface.Plain,default,.7f);
            band.Thickness=.1f;band.Segments=24;Brief(band,hit+.03f,.6f,.5f);band.GrowTo=2.2f;band.Lavish=true;
        },crown:1.4f);
    }

    // ── Moon Owl · Moonlit Watch · moonlit owl mask ──────────────────────────
    // A slate owl face on a post rises under a hanging crescent. Its amber
    // eyes close, open wide at the call, and the moon brightens over the party.
    float F85MoonlitWatch(Casting c)
    {
        Color slate=Rgb(.3f,.3f,.42f),amber=Rgb(.95f,.62f,.1f),moon=Rgb(.86f,.8f,.5f),dusk=Rgb(.16f,.14f,.2f);
        return SpParty(c,1,1.1f,2.2f,false,(s,R,hit)=>{
            R(s.Limb("Post",default,new(0,0,1.1f),.24f,dusk,Surface.Plank));
            R(s.Ovoid("Face",new(0,0,1.75f),SX,1.7f,.9f,slate,Surface.Carving));
            for(int k=-1;k<=1;k+=2){
                R(s.Limb($"Ear {k}",new(0,k*.55f,2.25f),new(-.05f,k*.78f,2.85f),.34f,slate,Surface.Carving,kind:Shape.Cone)).StartAt=.05f;
                R(s.Ovoid($"Socket {k}",new(.36f,k*.42f,1.85f),SX,.62f,.2f,dusk,Surface.Runestone));
                var eye=R(s.Light($"Eye {k}",new(.5f,k*.42f,1.85f),.6f,amber,Surface.Iris,.95f));
                eye.Sizes.AddRange([(0,1),(hit-.5f,1),(hit-.35f,.12f),(hit-.12f,.12f),(hit,1.5f),(hit+.4f,1.1f)]);
            }
            R(s.Limb("Beak",new(.42f,0,1.7f),new(.62f,0,1.35f),.24f,amber*.8f,Surface.Ivory,kind:Shape.Cone));
            // The crescent is nine beads on an arc, thick in the middle and thin at the horns.
            var sky=R(s.Hub("Moon",new(0,0,3.3f)));
            sky.Sizes.AddRange([(0,1),(hit-.1f,1),(hit+.05f,1.3f),(hit+.4f,1.1f)]);
            for(int i=0;i<9;i++){
                float a=-1.25f+i*.31f,w=.42f-.04f*Math.Abs(i-4)*1.6f;
                On(s.Ovoid($"Crescent {i}",new(0,.75f*MathF.Sin(a),3.3f+.75f*MathF.Cos(a)-.75f),SX,Math.Max(.12f,w),Math.Max(.1f,w*.7f),moon,Surface.Ivory),sky).StartAt=.03f*i;
            }
            On(s.Light("Moonglow",new(0,0,3.2f),2.6f,moon,Surface.Corona,.5f),sky);
            Brief(s.Light("Wide eyes",new(.6f,0,1.85f),2.6f,amber.Lerp(c.Light,.4f),Surface.Starburst,.7f),hit-.02f,.3f,.3f);
        },(f,m,foot,hit,from)=>{
            Brief(f.Streak($"Moonbeam {m}",foot+new Vector3(.2f,0,4),foot+SZ*.2f,.8f,moon,.6f),hit+.03f,.5f,.6f);
            Brief(f.Floor($"Pool {m}",foot+SZ*.12f,1.8f,moon,Surface.Corona,.6f),hit+.05f,.6f,.5f).Lavish=true;
        },crown:3);
    }

    // ── Reef Myrmidon · Trident Parry · parrying trident ─────────────────────
    // A golden trident stands planted head up in a pool. A blade comes in from
    // the enemy side, the trident twists and catches it between the tines.
    float F90TridentParry(Casting c)
    {
        Color gold=Rgb(.86f,.66f,.2f),shaft=Rgb(.14f,.5f,.56f),steel=Rgb(.6f,.63f,.7f),wrap=Rgb(.75f,.25f,.2f);
        return SpParty(c,1,1.1f,2.3f,true,(s,R,hit)=>{
            var twist=R(s.Hub("Twist",default));
            twist.Hinge=SZ;twist.Turn.AddRange([(0,0),(hit-.12f,0),(hit,70),(hit+.3f,55)]);
            Piece T(Piece p)=>On(p,twist);
            T(s.Limb("Shaft",default,new(0,0,2.1f),.16f,shaft,Surface.Plank));
            for(int i=0;i<3;i++)T(s.Add($"Grip {i}",Shape.Torus,new(0,0,.7f+.25f*i),.12f,.12f,wrap,Surface.Folio)).Thickness=.3f;
            T(s.Limb("Yoke",new(0,-.6f,2.1f),new(0,.6f,2.1f),.2f,gold,Surface.Bronze));
            for(int i=-1;i<=1;i++){
                T(s.Limb($"Tine {i}",new(0,i*.6f,2.1f),new(0,i*.6f,3.1f-.15f*Math.Abs(i)),.16f,gold,Surface.Bronze)).StartAt=.04f*(i+1);
                T(s.Limb($"Barb {i}",new(0,i*.6f,3.05f-.15f*Math.Abs(i)),new(0,i*.6f,3.5f-.15f*Math.Abs(i)),.3f,gold,Surface.Bronze,kind:Shape.Cone));
            }
            // The blade arrives from behind the subject, which faces the party, so from the enemy's side.
            var blade=s.Limb("Blade",new(-2.6f,.3f,3.3f),new(-.9f,.3f,2.9f),.34f,steel,Surface.Ivory,kind:Shape.FacetedBlade);
            blade.Path.AddRange([new(-2.6f,.3f,3.3f),new(-.9f,.3f,2.9f)]);Brief(blade,hit-.18f,.16f);
            var caught=T(s.Limb("Caught blade",new(-.9f,.3f,2.9f),new(.7f,.3f,2.5f),.34f,steel,Surface.Ivory,kind:Shape.FacetedBlade));
            caught.StartAt=hit-.03f;
            Brief(s.Light("Clang",new(0,.3f,2.7f),2.8f,Colors.White.Lerp(c.Light,.4f),Surface.Starburst,.95f),hit-.02f,.3f,.3f);
            for(int i=0;i<5;i++){
                var drop=s.Light($"Spray {i}",new(0,.3f,2.7f),.5f,c.Light,Surface.Spark,.8f);
                Brief(drop,hit,.4f);drop.Travel=new(1.2f*MathF.Cos(i*1.3f),1.2f*MathF.Sin(i*1.3f),.6f);drop.Lavish=i%2==0;
            }
        },(f,m,foot,hit,from)=>{
            // A small fork stands guard at each ally's shoulder, tines toward the enemy.
            var ahead=SpAhead(c);var root=foot+ahead*.55f+SZ*.9f;
            for(int i=-1;i<=1;i++){
                var side=new Vector3(-ahead.Y,ahead.X,0)*(i*.16f);
                Brief(f.Limb($"Guard {m}/{i}",root+side,root+side+ahead*.5f+SZ*.2f,.12f,gold,Surface.Bronze,kind:Shape.Cone),hit+.03f,.75f,.3f).Lavish=i!=0;
            }
        },crown:2.6f);
    }

    // ── Laughing Hyena · Snap Back · snapping muzzle ─────────────────────────
    // A spotted muzzle lies open on the ground like a trap. A pale hand
    // reaches down for it and the jaws snap shut.
    float F87SnapBack(Casting c)
    {
        Color gum=Rgb(.52f,.15f,.2f),tooth=Rgb(.6f,.56f,.44f),fur=Rgb(.62f,.46f,.25f),spot=Rgb(.22f,.16f,.12f),hand=Rgb(.5f,.55f,.6f);
        return SpParty(c,1,1.15f,2.4f,false,(s,R,hit)=>{
            for(int k=-1;k<=1;k+=2){
                // k=1 is the upper jaw. Each is hinged at the back and stands open until the hit.
                var jaw=R(s.Hub($"Jaw {k}",new(-.7f,0,.7f)));
                jaw.Hinge=SY;jaw.Turn.AddRange([(0,0),(.3f,-k*38),(hit-.06f,-k*42),(hit,-k*2),(hit+.1f,-k*8),(hit+.3f,-k*3)]);
                Piece J(Piece p)=>On(p,jaw);
                J(s.Ovoid($"Muzzle {k}",new(.1f,0,.7f+k*.22f),SX,.95f,1.9f,fur,Surface.Carving));
                J(s.Ovoid($"Gum {k}",new(.2f,0,.7f+k*.08f),SX,.8f,1.6f,gum,Surface.Ivory));
                for(int i=0;i<6;i++){
                    float x=.15f+.16f*(i/2),y=(i%2==0?-1:1)*(.36f-.05f*(i/2));
                    J(s.Limb($"Tooth {k}/{i}",new(x,y,.7f+k*.05f),new(x,y,.7f-k*.3f),i<2?.2f:.14f,tooth,Surface.Ivory,kind:Shape.Cone)).Lavish=i>3;
                }
                for(int i=0;i<3;i++)J(s.Ovoid($"Spot {k}/{i}",new(-.3f+.35f*i,.25f*(i-1),.7f+k*.62f),SZ,.26f,.1f,spot,Surface.Runestone)).Lavish=i==1;
                if(k==1)J(s.Ovoid("Nose",new(1.05f,0,.95f),SX,.34f,.3f,spot,Surface.Runestone));
            }
            var arm=R(s.Hub("Arm",new(.5f,0,3.1f)));
            arm.Path.AddRange([new(.5f,0,3.1f),new(.5f,0,3.1f),new(.5f,0,1.75f),new(.5f,0,3.4f)]);
            arm.PathAt.AddRange([0,hit-.4f,hit-.08f,hit+.12f]);
            On(SpUntil(s.Limb("Wrist",new(.5f,0,3.1f),new(.5f,0,2.3f),.26f,hand,Surface.Ivory),hit+.25f),arm);
            On(SpUntil(s.Ovoid("Palm",new(.5f,0,2.15f),SZ,.5f,.5f,hand,Surface.Ivory),hit+.25f),arm);
            for(int i=0;i<3;i++)On(SpUntil(s.Limb($"Finger {i}",new(.5f,.16f*(i-1),2),new(.55f,.2f*(i-1),1.6f),.12f,hand,Surface.Ivory,kind:Shape.Cone),hit+.25f),arm);
            Brief(s.Light("Snap",new(.4f,0,.8f),3,Colors.White.Lerp(c.Light,.4f),Surface.Starburst,.9f),hit-.02f,.28f,.3f);
        },(f,m,foot,hit,from)=>{
            var ahead=SpAhead(c);var bite=foot+ahead*.6f+SZ*1.1f;
            for(int k=-1;k<=1;k+=2)
                Brief(f.Limb($"Fang {m}/{k}",bite+SZ*(k*.45f),bite+SZ*(k*.08f),.18f,tooth,Surface.Ivory,kind:Shape.Cone),hit+.03f,.7f,.3f).Lavish=k==1;
        },crown:1.2f);
    }

    // ── Scale Warden · Mirror Scales · scale screen ──────────────────────────
    // Seven polished dragon scales stand overlapped on a frame, facing the
    // enemy. A bolt strikes them and is thrown straight back.
    float F76MirrorScales(Casting c)
    {
        Color scale=Rgb(.26f,.42f,.82f),sheen=Rgb(.56f,.32f,.78f),edge=Rgb(.86f,.66f,.25f),frame=Rgb(.3f,.22f,.2f),bolt=Rgb(.7f,.8f,1);
        return SpParty(c,1,1.1f,2.3f,false,(s,R,hit)=>{
            // The subject faces the party, so the enemy is behind it: the scales look toward -x.
            R(s.Limb("Sill",new(0,-1.1f,.15f),new(0,1.1f,.15f),.22f,frame,Surface.Plank));
            for(int k=-1;k<=1;k+=2)R(s.Limb($"Stile {k}",new(0,k*1.1f,0),new(0,k*.9f,2.3f),.16f,frame,Surface.Plank));
            for(int i=0;i<7;i++){
                bool upper=i>3;
                float y=upper?(i-5)*.62f:(i-1.5f)*.6f,z=upper?1.9f:1.05f;
                var plate=R(s.Ovoid($"Scale {i}",new(-.08f-(upper?.08f:0),y,z),SZ,.85f,1.25f,i%2==0?scale:sheen,Surface.Mint));
                plate.Euler+=new Vector3(0,0,0);plate.StartAt=.04f*i;
                plate.Sizes.AddRange([(0,1),(hit-.02f,1),(hit+.04f,1.18f),(hit+.25f,1)]);
                R(s.Add($"Rim {i}",Shape.Torus,new(-.1f-(upper?.08f:0),y,z-.5f),.3f,.3f,edge,Surface.Bronze,new(0,90,0))).Lavish=i%2==1;
            }
            var incoming=s.Streak("Bolt in",new(-4,0,2.4f),new(-.3f,0,1.6f),.6f,bolt,.9f);
            Brief(incoming,hit-.16f,.18f);
            var returned=s.Streak("Bolt back",new(-.3f,0,1.6f),new(-4.2f,0,2.6f),.7f,c.Light,.9f);
            Brief(returned,hit+.02f,.3f,.7f);
            Brief(s.Light("Glare",new(-.3f,0,1.6f),3.2f,Colors.White.Lerp(c.Light,.3f),Surface.Starburst,.95f),hit-.03f,.3f,.3f);
        },(f,m,foot,hit,from)=>{
            var ahead=SpAhead(c);
            var pane=f.Ovoid($"Pane {m}",foot+ahead*.7f+SZ*1.1f,SZ,.6f,.9f,scale,Surface.Mint);
            Brief(Sprout(pane,hit+.03f,.18f),hit+.03f,.8f,.2f);
            Brief(f.Light($"Glint {m}",foot+ahead*.75f+SZ*1.3f,1.2f,c.Light,Surface.Starburst,.7f),hit+.1f,.3f,.4f).Lavish=true;
        },crown:1.8f);
    }

    // ── Spellbreaker · Spell Reflection · mirror buckler ─────────────────────
    // A round mirrored shield on a stand turns its face to the enemy. A spell
    // strikes the glass, the glass flares and the spell goes back.
    float F99SpellReflection(Casting c)
    {
        Color silver=Rgb(.58f,.6f,.66f),gold=Rgb(.86f,.66f,.25f),wood=Rgb(.36f,.24f,.16f),spell=Rgb(.62f,.3f,.86f);
        return SpParty(c,1,1.1f,2.2f,false,(s,R,hit)=>{
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3;
                R(s.Limb($"Foot {i}",new(.6f*MathF.Cos(a),.6f*MathF.Sin(a),0),new(0,0,.8f),.14f,wood,Surface.Plank)).StartAt=.04f*i;
            }
            R(s.Limb("Stand",new(0,0,.7f),new(0,0,1.3f),.18f,wood,Surface.Plank));
            var turn=R(s.Hub("Turn",new(0,0,1.9f)));
            // It rises edge on and swings its face round to the enemy, who stands behind the subject.
            turn.Hinge=SZ;turn.Turn.AddRange([(0,90),(.3f,90),(.6f,0),(hit+.4f,0)]);
            Piece T(Piece p)=>On(p,turn);
            T(s.Ovoid("Glass",new(-.06f,0,1.9f),SX,1.7f,.22f,silver,Surface.Mint));
            T(s.Add("Rim",Shape.Torus,new(-.06f,0,1.9f),.86f,.86f,gold,Surface.Bronze,new(0,90,0))).Thickness=.12f;
            T(s.Ovoid("Boss",new(-.2f,0,1.9f),SX,.36f,.2f,gold,Surface.Bronze));
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6;
                T(s.Ovoid($"Stud {i}",new(-.1f,.86f*MathF.Cos(a),1.9f+.86f*MathF.Sin(a)),SX,.16f,.12f,gold,Surface.Bronze)).Lavish=i%2==1;
            }
            Brief(s.Streak("Spell in",new(-4,.4f,2.6f),new(-.3f,0,1.9f),.7f,spell,.9f),hit-.17f,.18f);
            var orb=s.Ovoid("Spell orb",new(-4,.4f,2.6f),SX,.4f,.4f,spell,Surface.Plasma,.85f);
            orb.Path.AddRange([new(-4,.4f,2.6f),new(-.35f,0,1.9f),new(-4.4f,-.4f,2.8f)]);orb.PathAt.AddRange([0,.17f,.42f]);Brief(orb,hit-.17f,.44f);
            Brief(s.Streak("Spell back",new(-.3f,0,1.9f),new(-4.4f,-.4f,2.8f),.8f,c.Light,.9f),hit+.03f,.3f,.7f);
            Brief(s.Light("Flare",new(-.3f,0,1.9f),3.4f,Colors.White.Lerp(c.Light,.3f),Surface.Starburst,.95f),hit-.03f,.3f,.3f);
        },(f,m,foot,hit,from)=>{
            var ahead=SpAhead(c);
            var disc=f.Add($"Buckler {m}",Shape.Torus,foot+ahead*.7f+SZ*1.15f,.4f,.4f,gold,Surface.Plain,default,.8f);
            disc.Thickness=.14f;disc.Segments=20;disc.Facing=Facing.FaceCamera;Brief(disc,hit+.03f,.8f,.4f);
            Brief(f.Light($"Glass {m}",foot+ahead*.7f+SZ*1.15f,.75f,silver,Surface.Sundial,.7f),hit+.05f,.75f,.4f).Lavish=true;
        },crown:1.9f);
    }

    // ── Briar Champion · Briar Mail · thorn cuirass ──────────────────────────
    // A breastplate woven of green cane and red thorns hangs on an armour
    // stand. An arrow flies in, strikes it and snaps in two.
    float F65BriarMail(Casting c)
    {
        Color cane=Rgb(.26f,.46f,.2f),thorn=Rgb(.78f,.2f,.2f),bark=Rgb(.45f,.3f,.18f),steel=Rgb(.6f,.62f,.66f),fletch=Rgb(.85f,.75f,.35f);
        return SpParty(c,1,1.1f,2.2f,false,(s,R,hit)=>{
            R(s.Limb("Stand",default,new(0,0,2.2f),.16f,bark,Surface.Bark));
            R(s.Limb("Yoke",new(0,-.8f,2.05f),new(0,.8f,2.05f),.14f,bark,Surface.Bark));
            var chest=R(s.Hub("Chest",new(0,0,1.5f)));
            chest.Sizes.AddRange([(0,1),(hit-.02f,1),(hit+.04f,1.14f),(hit+.25f,1)]);
            Piece Ch(Piece p)=>On(p,chest);
            Ch(s.Ovoid("Cuirass",new(0,0,1.45f),SZ,1.2f,1.7f,cane,Surface.Bark));
            for(int i=0;i<4;i++)Ch(s.Add($"Hoop {i}",Shape.Torus,new(0,0,1.05f+.3f*i),.66f-.04f*Math.Abs(i-1.5f),.66f,cane*.75f,Surface.Bark)).Thickness=.12f;
            for(int i=0;i<10;i++){
                float a=i*MathF.Tau/10,z=1.1f+.3f*(i%4);
                Ch(s.Limb($"Thorn {i}",new(.5f*MathF.Cos(a),.5f*MathF.Sin(a),z),new(1.15f*MathF.Cos(a),1.15f*MathF.Sin(a),z+.16f),.26f,thorn,Surface.Ivory,kind:Shape.Cone)).Lavish=i%3==0;
            }
            for(int k=-1;k<=1;k+=2)Ch(s.Ovoid($"Pauldron {k}",new(0,k*.75f,2.05f),SY,.5f,.6f,cane,Surface.Carving));
            // The arrow comes from the enemy, behind the subject.
            var arrow=s.Hub("Arrow",new(-3.6f,.2f,2.3f));
            arrow.Path.AddRange([new(-3.6f,.2f,2.3f),new(-.75f,.1f,1.6f)]);Brief(arrow,hit-.16f,.16f);
            On(SpUntil(s.Limb("Arrow shaft",new(-4.5f,.2f,2.5f),new(-3.6f,.2f,2.3f),.07f,bark,Surface.Plank),hit),arrow).StartAt=hit-.16f;
            On(SpUntil(s.Limb("Arrow head",new(-3.6f,.2f,2.3f),new(-3.3f,.2f,2.23f),.16f,steel,Surface.Ivory,kind:Shape.Cone),hit),arrow).StartAt=hit-.16f;
            for(int k=-1;k<=1;k+=2){
                var half=s.Limb($"Half {k}",new(-.9f,.1f,1.65f),new(-1.4f,.1f,1.75f),.08f,k>0?fletch:bark,Surface.Plank);
                Arc(half,new(-.9f,.1f,1.65f),new(-1.9f,k*1.1f,.2f),1.1f,6);Brief(half,hit,.45f);half.SwingDegrees=260*k;
            }
            Brief(s.Light("Splinter",new(-.75f,.1f,1.6f),2.4f,Colors.White.Lerp(c.Light,.4f),Surface.Starburst,.85f),hit-.02f,.28f,.3f);
        },(f,m,foot,hit,from)=>{
            var belt=f.Add($"Belt {m}",Shape.Torus,foot+SZ*.9f,.48f,.48f,cane,Surface.Bark);
            belt.Thickness=.14f;Brief(Sprout(belt,hit+.03f,.2f),hit+.03f,.8f,.2f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.4f;
                Brief(f.Limb($"Spur {m}/{i}",foot+new Vector3(.45f*MathF.Cos(a),.45f*MathF.Sin(a),.9f),foot+new Vector3(.75f*MathF.Cos(a),.75f*MathF.Sin(a),.95f),.12f,thorn,Surface.Ivory,kind:Shape.Cone),hit+.08f,.72f,.2f).Lavish=i%2==0;
            }
        },crown:1.8f);
    }

    // ── Winged Battleguard · Wing Guard · amber wing ─────────────────────────
    // A great veined amber wing stands on its root beside the ally and folds
    // down across it like a door.
    float F53WingGuard(Casting c)
    {
        Color amber=Rgb(.92f,.6f,.15f),vein=Rgb(.42f,.25f,.1f),chitin=Rgb(.32f,.2f,.32f),glint=Rgb(1,.85f,.5f);
        return SpWard(c,1,1.1f,2,false,(s,R,hit)=>{
            // The stage faces the enemy. The wing is rooted at the ally's left and swings across in front of it.
            R(s.Ovoid("Root",new(0,.9f,.3f),SZ,.5f,.6f,chitin,Surface.Runestone));
            var fold=R(s.Hub("Fold",new(0,.9f,.4f)));
            fold.Hinge=SX;fold.Turn.AddRange([(0,-8),(.3f,-8),(hit-.2f,-14),(hit,70),(hit+.1f,62),(hit+.3f,66)]);
            Piece F(Piece p)=>On(p,fold);
            F(s.Limb("Costa",new(0,.9f,.4f),new(0,.9f,3),.16f,chitin,Surface.Runestone));
            // The membrane is five long cells fanned from the root.
            for(int i=0;i<5;i++){
                float lean=-.14f+.2f*i;
                Vector3 top=new(lean*2.2f,.9f,.4f+2.6f-.22f*i);
                F(s.Ovoid($"Cell {i}",new Vector3(0,.9f,.4f).Lerp(top,.55f),top-new Vector3(0,.9f,.4f),.55f,2.5f-.2f*i,i%2==0?amber:amber*.82f,Surface.Mint)).StartAt=.04f*i;
                F(s.Limb($"Vein {i}",new(0,.9f,.4f),top,.05f,vein,Surface.Bark)).Lavish=i%2==1;
            }
            F(s.Light("Sheen",new(.3f,.9f,2),2.2f,glint,Surface.Corona,.4f));
            Brief(s.Light("Shut",new(.2f,0,1.2f),3,Colors.White.Lerp(c.Light,.4f),Surface.Starburst,.8f),hit-.02f,.3f,.3f);
            Brief(s.Floor("Sill",new(0,0,.1f),2.6f,c.Main,Surface.Wave,.8f),hit,.5f,.4f);
        },ahead:.85f);
    }

    // ── Ancient Protector · Sheltering Bough · sheltering branch ─────────────
    // A thick branch grows out of the ground beside the ally, arches over it
    // and bends down until its leaves make a roof.
    float F81ShelteringBough(Casting c)
    {
        Color bark=Rgb(.4f,.27f,.16f),leaf=Rgb(.25f,.62f,.26f),bloom=Rgb(.95f,.75f,.4f),moss=Rgb(.3f,.42f,.2f);
        return SpWard(c,1.05f,1.1f,2.2f,false,(s,R,hit)=>{
            // Rooted ahead of the ally, on the enemy's side, and arching back over it.
            var bend=R(s.Hub("Bend",new(.5f,0,0)));
            bend.Hinge=SY;bend.Turn.AddRange([(0,10),(.3f,10),(hit-.2f,14),(hit,-16),(hit+.12f,-10),(hit+.3f,-13)]);
            Piece B(Piece p)=>On(p,bend);
            Vector3 P(float u)=>new(.5f-2.3f*u*u,0,2.9f*MathF.Sin(u*MathF.PI*.62f));
            for(int i=0;i<7;i++){
                float u=i/7f,v=(i+1)/7f;
                B(s.Limb($"Bough {i}",P(u),P(v),.5f-.045f*i,i%2==0?bark:bark*.85f,Surface.Bark)).StartAt=.04f*i;
                if(i<2)B(s.Ovoid($"Moss {i}",P(u)+SY*.2f,SZ,.36f,.3f,moss,Surface.Carving)).Lavish=true;
            }
            for(int i=0;i<9;i++){
                float u=.5f+.055f*i;
                var at=P(u)+new Vector3(0,.55f*MathF.Sin(i*2.2f),.1f+.2f*MathF.Cos(i*1.7f));
                B(Sprout(s.Ovoid($"Leaves {i}",at,SZ,.8f,.5f,i%3==0?leaf*.8f:leaf,Surface.Carving),.3f+.03f*i,.25f)).Lavish=i%3==1;
                if(i%3==0)B(s.Ovoid($"Bloom {i}",at+SZ*.3f,SZ,.24f,.2f,bloom,Surface.Ivory));
            }
            for(int i=0;i<5;i++){
                var fall=s.Light($"Leaf fall {i}",new(-1.2f+.5f*i,.4f*MathF.Sin(i*2f),2.4f),.45f,leaf,Surface.Leaf,.9f);
                Brief(fall,hit+.04f*i,.7f);fall.Travel=new(.2f,.3f,-2);fall.SwingDegrees=160;fall.Lavish=i%2==0;
            }
            Brief(s.Floor("Shade",new(-.9f,0,.1f),2.8f,c.Main,Surface.Corona,.55f),hit,.7f,.5f);
        },ahead:1.1f);
    }

    // ── Hive Sentinel · Carapace Wall · chitin palisade ──────────────────────
    // Five curved plates of chitin push up one by one in front of the ally
    // and lock edge over edge into a wall.
    float F49CarapaceWall(Casting c)
    {
        Color shell=Rgb(.52f,.2f,.18f),rim=Rgb(.72f,.52f,.3f),seam=Rgb(.95f,.65f,.2f),dark=Rgb(.2f,.1f,.12f);
        return SpWard(c,1.05f,1,2.4f,false,(s,R,hit)=>{
            for(int i=0;i<5;i++){
                // The plates stand on an arc that bows toward the enemy. They rise staggered and close up at the hit.
                float a=(i-2)*.42f,spread=1.25f;
                Vector3 open=new(.25f*MathF.Cos(a)+.15f,spread*MathF.Sin(a)*1.25f,0),shut=new(.25f*MathF.Cos(a)+.15f,spread*MathF.Sin(a),0);
                var plate=R(s.Hub($"Plate {i}",open));
                plate.Path.AddRange([open-SZ*2.6f,open,open,shut]);
                plate.PathAt.AddRange([.06f*i,.3f+.06f*i,hit-.1f,hit]);
                float yaw=-Mathf.RadToDeg(a)*.6f;
                var face=new Vector3(MathF.Cos(a*.6f),MathF.Sin(a*.6f),0);
                for(int j=0;j<2;j++)On(s.Ovoid($"Shell {i}/{j}",open+SZ*(.6f+.85f*j),face,1.05f-.12f*j,.3f,(i+j)%2==0?shell:shell*.8f,Surface.Mint),plate);
                On(s.Ovoid($"Boss {i}",open+face*.16f+SZ*1.05f,face,.4f,.16f,rim,Surface.Bronze),plate);
                On(s.Limb($"Crest {i}",open+SZ*1.85f,open+SZ*2.45f,.34f,dark,Surface.Runestone,kind:Shape.Cone),plate).Lavish=i%2==1;
            }
            for(int i=0;i<4;i++){
                float a=(i-1.5f)*.42f;
                Brief(s.Streak($"Seam {i}",new(.42f,1.25f*MathF.Sin(a),.2f),new(.42f,1.25f*MathF.Sin(a),2),.3f,seam,.85f),hit-.01f,.5f,.4f).Lavish=i%2==0;
            }
            Brief(s.Light("Lock",new(.4f,0,1.2f),3.2f,Colors.White.Lerp(c.Light,.4f),Surface.Starburst,.85f),hit-.02f,.3f,.3f);
            Brief(s.Floor("Footing",new(.2f,0,.1f),3,c.Main,Surface.Wave,.8f),hit,.5f,.4f);
        },ahead:.9f);
    }
}
