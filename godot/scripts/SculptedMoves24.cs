using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The family moves of the Plague Walker (72), the Risen Watchman (73) and the
// Hatchling (74): basics, second skills and alternate signatures, one cast each.
// Every subject is written in its own three colours and the caster's element
// regrades them. A move owned by one element is drawn for it and keeps its colours.
public partial class Valley
{
    static Sculptor[] Moves24Table()=>[
        new("kind:72:0","leper's clapper",(v,c)=>v.F72Clapper(c),.04f),
        new("shelf:kind:72:1:Blight","dead-cart",(v,c)=>v.F72DeadCart(c),.07f),
        new("shelf:kind:72:1:Drain","soiled bandage",(v,c)=>v.F72SepticTouch(c),.06f),
        new("kind:72:2:Snare","smudge pots",(v,c)=>v.F72Miasma(c),.12f),
        new("kind:72:2:DrainLife","marble headstones",(v,c)=>v.F72BlightedSoil(c),.13f),
        new("kind:73:0","rusted falchion",(v,c)=>v.F73RustCleave(c),.06f,CastMode.Close),
        new("kind:73:1:Guard","crossed halberds",(v,c)=>v.F73CrossedHalberds(c),0),
        new("kind:73:1:Bash","pot helm",(v,c)=>v.F73HelmCrack(c),.12f,CastMode.Close),
        new("kind:73:1:Shield","tomb lids",(v,c)=>v.F73GraveGuard(c),0),
        new("kind:73:2:Bastion","pike rank",(v,c)=>v.F73DeadMarch(c),.2f,CastMode.Close),
        new("shelf:kind:74:0","smoke ring",(v,c)=>v.F74Hiccup(c),.04f),
        new("shelf:kind:74:1:Nova","straw nest ring",(v,c)=>v.F74NestRing(c),.08f),
        new("shelf:kind:74:1:Volley","milk teeth",(v,c)=>v.F74SparkSpit(c),.08f),
        new("kind:74:2:Meteor","speckled egg",(v,c)=>v.F74EggBomb(c),.24f),
        new("kind:74:2:Prison","black shell vault",(v,c)=>v.F74ShellSeal(c),.2f)];

    // A timed point on a piece's path, in seconds after its start.
    static void F72Key(Piece p,Vector3 at,float time){p.Path.Add(at);p.PathAt.Add(time);}
    // A world point in the Workshop axes of a turned stage.
    static Vector3 F72Local(Vector3 origin,float yaw,Vector3 world,float scale=1)
    {
        var g=(world-origin).Rotated(Vector3.Up,-yaw)/scale;
        return new(g.X,-g.Z,g.Y);
    }
    float F72Tall(int id)=>Math.Clamp(bodies.GetValueOrDefault(id,1.8f),1.2f,3.2f);
    // The feet of every unit on the caster's side. Enemy units have negative ids.
    List<Vector3> F72Side(Casting c)=>Places.Where(p=>(p.Key<0)==c.Who.Enemy).Select(p=>p.Value).ToList();

    // ── Clapper · leper's clapper ────────────────────────────────────────────
    // Three hinged boards on a handle are thrown end over end, stop before the
    // target's face and clap twice. The second clap is the hit and puffs bile dust.
    float F72Clapper(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color board=Rgb(.44f,.31f,.2f),worn=Rgb(.3f,.21f,.14f),cord=Rgb(.42f,.22f,.52f),bile=Rgb(.55f,.72f,.18f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.56f),clap=hit-born;
        c.Beats(formed:born+.12f,act:hit-.2f,settle:hit+.06f,end:hit+.55f);
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            float reach=Math.Max(1.5f,new Vector2(Places[m].X-c.Source.X,Places[m].Z-c.Source.Z).Length());
            var s=c.Stage(born,Places[m],Heading(dir));
            float face=F72Tall(m)*.78f,arrive=clap-.24f;
            var rest=new Vector3(-.62f,0,face);
            var hand=new Vector3(-reach+.6f,.25f,1.2f);
            var fly=s.Hub("Clapper",rest);
            for(int k=0;k<=6;k++){float t=k/6f;F72Key(fly,hand.Lerp(rest,t)+SZ*(4*t*(1-t)*.7f),arrive*t);}
            F72Key(fly,rest,clap+.1f);F72Key(fly,rest+new Vector3(-.2f,0,.2f-face),clap+.42f);
            fly.Hinge=SY;fly.Turn.AddRange([(0,-300),(arrive,0)]);
            fly.Sizes.AddRange([(0,.4f),(.14f,1)]);
            Piece C(Piece p){On(p,fly);p.FadeIn=.06f;return p;}
            C(s.Limb("Handle",rest-SZ*.55f,rest-SZ*.04f,.1f,worn,Surface.Bark));
            C(s.Add("Board",Shape.BevelBlock,rest+SZ*.38f,.78f,.2f,board,Surface.Bark,new(0,-90,0)));
            var thong=C(s.Add("Thong",Shape.Torus,rest-SZ*.06f,.3f,.3f,cord,Surface.Plasma));thong.Thickness=.3f;thong.Segments=12;
            C(s.Ovoid("Tassel",rest-SZ*.63f,SZ,.17f,.22f,cord,Surface.Plasma));
            for(int side=-1;side<=1;side+=2){
                // Each outer board swings on the handle end and slaps the middle one.
                var flap=C(s.Hub($"Flap {side}",rest+new Vector3(.14f*side,0,.02f)));
                flap.Hinge=SY;
                flap.Turn.AddRange([(0,side*30),(clap-.2f,side*30),(clap-.13f,side*2),(clap-.07f,side*26),(clap,side*2),(clap+.08f,side*14)]);
                var slat=On(s.Add($"Slat {side}",Shape.BevelBlock,rest+new Vector3(.14f*side,0,.4f),.74f,.17f,worn,Surface.Bark,new(0,-90,0)),flap);
                slat.FadeIn=.06f;
            }
            for(int n=0;n<2;n++)
                Brief(s.Light($"Clap {n}",rest+SZ*.4f,n==0?1.3f:2,light,Surface.Starburst,.9f),(n==0?clap-.13f:clap)-.02f,.16f,.4f);
            for(int i=0;i<3;i++){
                var dust=s.Light($"Bile dust {i}",new(-.3f+.3f*i,.2f*(i-1),face+.1f),1.3f,bile,Surface.Smoke,.5f);
                Brief(dust,clap+.03f*i,.5f,.5f);dust.Travel=new Vector3(.3f,0,.5f);dust.Lavish=i==1;
            }
            for(int i=0;i<4;i++){
                var fleck=s.Light($"Fleck {i}",new(-.2f,0,face+.2f),.4f,bile,Surface.Spark,.9f);
                Brief(fleck,clap+.01f*i,.36f);fleck.Travel=new Vector3(.5f+.2f*(i%2),.5f*(i-1.5f),.3f-.2f*(i%3));fleck.Lavish=i>1;
            }
            Brief(s.Floor("Hex ring",new(0,0,.08f),2.2f,main,Surface.Wave,.8f),clap,.4f,.3f);
            s.Lasts(clap+.5f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.3f,0,.3f,3);
        return born+.02f;
    }

    // ── Dead-cart · dead-cart ────────────────────────────────────────────────
    // A two-wheeled cart trundles in before the enemy, tips its bed on the axle
    // and spills lime sacks that burst into a grey-green dust under every foe.
    float F72DeadCart(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color tar=Rgb(.24f,.17f,.12f),plank=Rgb(.37f,.27f,.18f),iron=Rgb(.3f,.38f,.3f),lime=Rgb(.6f,.6f,.5f),dust=Rgb(.5f,.6f,.42f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),tip=hit-born;
        c.Beats(formed:born+.5f,act:hit-.22f,settle:hit+.1f,end:hit+1);
        var dir=K9Dir(c);
        var seat=K9Open(c.Centre-dir*Math.Clamp(c.Spread*.7f,2.1f,2.8f),.9f,-dir);
        float yaw=Heading(dir);
        var s=c.Stage(born,seat,yaw);
        var roll=s.Hub("Roll",Vector3.Zero);
        F72Key(roll,new(-3.2f,0,0),0);F72Key(roll,Vector3.Zero,.48f);F72Key(roll,Vector3.Zero,tip+.42f);F72Key(roll,new(-3.4f,0,0),tip+.9f);
        roll.Animate=(p,t)=>{if(t<.48f||t>tip+.42f)p.Node.Position+=SZ*(.035f*MathF.Abs(MathF.Sin(t*27)));};
        Piece R(Piece p){On(p,roll);p.FadeIn=.15f;return p;}
        var rut=s.Floor("Ruts",new(.3f,0,.05f),3.2f,Rgb(.03f,.03f,.02f),Surface.Veil,.55f);rut.Blend=Blend.Alpha;rut.FadeIn=.3f;
        R(s.Limb("Axle",new(0,-.74f,.5f),new(0,.74f,.5f),.12f,tar,Surface.Bark));
        for(int side=-1;side<=1;side+=2){
            var axle=new Vector3(0,side*.76f,.5f);
            var wheel=R(s.Hub($"Wheel {side}",axle));
            wheel.Hinge=SY;wheel.Turn.AddRange([(0,-330),(.48f,0),(tip+.42f,0),(tip+.9f,-330)]);
            var rim=On(s.Add($"Rim {side}",Shape.Torus,axle,1,1,tar,Surface.Bark,new(90,0,0)),wheel);
            rim.Thickness=.16f;rim.Segments=18;rim.FadeIn=.15f;
            for(int k=0;k<3;k++){
                float a=k*MathF.PI/3;
                var arm=new Vector3(.46f*MathF.Cos(a),0,.46f*MathF.Sin(a));
                var spoke=On(s.Limb($"Spoke {side}/{k}",axle-arm,axle+arm,.08f,plank,Surface.Bark),wheel);
                spoke.FadeIn=.15f;spoke.Lavish=k==2;
            }
            On(s.Ovoid($"Nave {side}",axle+SY*(side*.07f),SY,.24f,.22f,iron,Surface.Runestone),wheel).FadeIn=.15f;
            R(s.Limb($"Shaft {side}",new(-.9f,side*.42f,.72f),new(-2.2f,side*.34f,.98f),.09f,plank,Surface.Bark));
        }
        // The bed tips forward about the axle and comes back level before the cart leaves.
        var bed=R(s.Hub("Bed",new Vector3(0,0,.6f)));
        bed.Hinge=SY;bed.Turn.AddRange([(0,0),(tip-.22f,0),(tip-.04f,34),(tip+.02f,30),(tip+.1f,34),(tip+.3f,34),(tip+.42f,0)]);
        Piece B(Piece p){On(p,bed);p.FadeIn=.15f;return p;}
        for(int j=-1;j<=1;j++)
            B(s.Add($"Bed plank {j}",Shape.BevelBlock,new(0,j*.36f,.74f),1.9f,.34f,j==0?plank:tar,Surface.Bark));
        for(int side=-1;side<=1;side+=2)
            B(s.Limb($"Rail {side}",new(-.95f,side*.56f,1.04f),new(.95f,side*.56f,1.04f),.12f,tar,Surface.Bark));
        B(s.Limb("Tailboard",new(-.95f,-.56f,.98f),new(-.95f,.56f,.98f),.16f,plank,Surface.Bark));
        for(int i=0;i<3;i++){
            // Lime sacks ride in the bed and slide out of its open front as it tips.
            var lying=new Vector3(-.45f+.45f*i,.2f*(i-1),1.06f);
            var sack=B(s.Ovoid($"Lime sack {i}",lying,SX,.5f,.72f,lime,Surface.Ivory));
            F72Key(sack,lying,0);F72Key(sack,lying,tip-.17f+.02f*i);F72Key(sack,new(1.9f,.5f*(i-1),1.04f),tip+.02f*i);
            sack.EndAtDuration=true;sack.Duration=tip+.06f;sack.FadeOut=.08f;
        }
        Brief(s.Floor("Dust ring",new(1.3f,0,.12f),c.Spread*2.6f,dust,Surface.Wave,.8f),tip-.05f,.6f,.15f);
        float far=F72Local(seat,yaw,c.Centre).X;
        for(int i=0;i<3;i++){
            var cloud=s.Light($"Lime cloud {i}",new(1.3f,.5f*(i-1),.5f),2.4f+.3f*i,dust,Surface.Smoke,.6f);
            cloud.Blend=Blend.Alpha;Brief(cloud,tip-.08f+.05f*i,.75f,.5f);cloud.Travel=new Vector3(far-1,.7f*(i-1),.3f);cloud.Lavish=i==1;
        }
        foreach(int m in c.Marks){
            var foe=F72Local(seat,yaw,Places[m]);
            var stain=s.Floor($"Settled dust {m}",foe+SZ*.05f,2.6f,Rgb(.2f,.27f,.18f),Surface.Veil,.7f);
            stain.Blend=Blend.Alpha;stain.StartAt=tip-.02f;stain.FadeIn=.15f;
            Brief(s.Floor($"Blight ring {m}",foe+SZ*.1f,2.8f,main,Surface.Wave,.8f),tip,.45f,.25f);
            Brief(s.Light($"Choke {m}",foe+SZ*.7f,2,light,Surface.Starburst,.7f),tip-.01f,.26f,.3f);
            for(int k=0;k<2;k++){
                var puff=s.Light($"Dust {m}/{k}",foe+new Vector3(.3f*(k*2-1),.2f,.45f),1.8f,dust,Surface.Smoke,.5f);
                puff.Blend=Blend.Alpha;Brief(puff,tip+.04f*k,.8f,.5f);puff.Travel=SZ*.55f;puff.Lavish=k==1;
            }
        }
        s.Lasts(tip+.95f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.6f,0,.35f,3);
        Quake(c,hit-.04f,.03f,.2f);
        return hit-.22f;
    }

    // ── Septic Touch · soiled bandage ────────────────────────────────────────
    // A roll of bandage runs out along the floor from the caster's wrist and
    // knots on the target's ankle. The knot cinches, a green pulse runs home
    // along the cloth and the bandage rots behind it.
    float F72SepticTouch(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color lint=Rgb(.58f,.5f,.32f),soiled=Rgb(.46f,.4f,.24f),bile=Rgb(.5f,.78f,.2f),bruise=Rgb(.4f,.2f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),pulse=hit-born;
        c.Beats(formed:born+.62f,act:hit-.1f,settle:hit+.3f,end:hit+.95f);
        int m=c.Marks[0];
        var s=c.Stage(born,Vector3.Zero);
        var d=W(K9Dir(c));
        var across=new Vector3(-d.Y,d.X,0);
        Vector3 wrist=W(c.Source)+d*.35f+SZ*1.05f,a=W(c.Source)+d*.6f,b=W(Places[m])-d*.3f,ankle=W(Places[m])+SZ*.3f;
        int n=Math.Clamp((int)((b-a).Length()/.55f),6,14);
        const float unroll=.46f;
        Vector3 Lie(float t)=>a.Lerp(b,t)+across*(.16f*MathF.Sin(t*9))+SZ*.05f;
        var lead=s.Limb("Lead",wrist,a+SZ*.05f,.1f,lint,Surface.Ivory);
        lead.EndAtDuration=true;lead.Duration=pulse+.75f;lead.FadeOut=.15f;lead.FadeIn=.06f;
        for(int i=0;i<n;i++){
            Vector3 p0=Lie(i/(float)n),p1=Lie((i+1)/(float)n),mid=(p0+p1)*.5f;
            float rots=pulse+.3f+.4f*(n-1-i)/n;
            var strip=s.Add($"Strip {i}",Shape.Rect,mid,(p1-p0).Length()+.07f,.3f,i%2==0?lint:soiled,Surface.Plain,
                new(90,0,Mathf.RadToDeg(MathF.Atan2(p1.Y-p0.Y,p1.X-p0.X))));
            strip.StartAt=unroll*(i+1)/n;strip.FadeIn=.05f;strip.EndAtDuration=true;strip.Duration=rots-strip.StartAt;strip.FadeOut=.2f;
            if(i%2==0){
                var blot=s.Floor($"Rot {i}",mid+SZ*.03f,.8f,bruise,Surface.Veil,.75f);
                blot.Blend=Blend.Alpha;Brief(blot,rots-.4f,.55f,.5f);blot.Lavish=i%4==0;
                Brief(s.Floor($"Pulse {i}",mid+SZ*.06f,1,bile,Surface.Stud,.8f),pulse+.34f*(n-1-i)/n,.22f,.6f).Lavish=i%4==2;
            }
        }
        var spool=s.Hub("Unroll",Lie(0)+SZ*.2f);
        for(int k=0;k<=n;k++)F72Key(spool,Lie(k/(float)n)+SZ*.2f,unroll*k/n);
        spool.Sizes.AddRange([(0,1),(unroll,.35f)]);
        var bale=On(s.Add("Roll",Shape.Cylinder,Lie(0)+SZ*.2f,.4f,.34f,lint,Surface.Ivory,Aim(across)),spool);
        bale.EndAtDuration=true;bale.Duration=unroll+.06f;bale.FadeOut=.06f;
        // The knot: a loop round the ankle, a pin and two loose ends.
        float tied=unroll+.04f;
        var knot=s.Add("Knot",Shape.Torus,ankle,.66f,.66f,lint,Surface.Ivory);
        knot.Thickness=.28f;knot.Segments=14;knot.StartAt=tied;knot.EndAtDuration=true;knot.Duration=pulse+.75f-tied;knot.FadeOut=.2f;
        knot.Sizes.AddRange([(0,1.6f),(.12f,1),(pulse-tied-.03f,1),(pulse-tied+.02f,.7f),(pulse-tied+.25f,.9f)]);
        var pin=s.Ovoid("Pin",ankle+across*.34f+SZ*.04f,SZ,.2f,.2f,bruise,Surface.Plasma);
        pin.StartAt=tied+.03f;pin.EndAtDuration=true;pin.Duration=pulse+.7f-tied;pin.FadeOut=.15f;
        for(int k=0;k<2;k++){
            var end=s.Limb($"Loose end {k}",ankle+across*.34f,ankle+across*(.62f+.1f*k)+d*(.2f*(k*2-1))+SZ*.2f,.09f,soiled,Surface.Ivory);
            end.StartAt=tied+.05f;end.EndAtDuration=true;end.Duration=pulse+.68f-tied;end.FadeOut=.15f;end.Lavish=k==1;
        }
        Brief(s.Light("Tied",ankle,1.4f,light,Surface.Spark,.8f),tied,.25f,.4f);
        // The hit: the knot bites and what it draws runs back to the caster.
        Brief(s.Light("Septic",ankle+SZ*.4f,2.3f,bile,Surface.Starburst,.95f),pulse-.02f,.26f,.3f);
        Brief(s.Streak("Draw",W(Places[m])+SZ*1.4f,ankle,.55f,bile,.85f),pulse-.05f,.3f,.5f);
        Brief(s.Floor("Sickness",W(Places[m])+SZ*.1f,2.6f,main,Surface.Wave,.85f),pulse,.45f,.25f);
        for(int k=0;k<2;k++){
            var run=s.Light($"Running pulse {k}",ankle,k==0?1.3f:.9f,k==0?bile:light,k==0?Surface.Spark:Surface.Starburst,.95f);
            for(int j=0;j<=n;j++)F72Key(run,Lie(1-j/(float)n)+SZ*.25f,.34f*j/n);
            F72Key(run,wrist,.42f);
            Brief(run,pulse+.03f*k,.46f);run.Lavish=k==1;
        }
        Brief(s.Light("Taken",wrist,2.3f,bile,Surface.Starburst,.85f),pulse+.4f,.3f,.3f);
        Brief(s.Floor("Fed",W(c.Source)+SZ*.1f,2.4f,light,Surface.Wave,.75f),pulse+.42f,.45f,.3f);
        s.Lasts(pulse+.95f);
        var fx=Sparks(c,Places[m],hit);
        Flash(fx,c.Pal,Up*.5f,0,.3f,3);
        return born+.02f;
    }

    // ── Miasma · smudge pots ─────────────────────────────────────────────────
    // Clay smudge pots rise in a ring around the enemy. Their lids lift on a
    // hinge, heavy smoke pours inward and pools knee deep, and a thread of it
    // drifts back to the caster.
    float F72Miasma(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color clay=Rgb(.6f,.27f,.16f),fired=Rgb(.4f,.17f,.12f),smoke=Rgb(.38f,.45f,.54f),sulphur=Rgb(.86f,.74f,.18f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),lift=hit-born;
        c.Beats(formed:born+.72f,act:hit-.34f,settle:hit+.12f,end:hit+1.25f);
        var dir=K9Dir(c);
        float yaw=Heading(dir),ring=Math.Clamp(c.Spread-.45f,1.9f,3.7f);
        var s=c.Stage(born,c.Centre,yaw);
        Ground(s,Vector3.Zero,ring*1.5f,main,light,false,lift+1.2f);
        const int pots=6;
        for(int i=0;i<pots;i++){
            float a=i*MathF.Tau/pots+.52f,delay=.05f*i,opens=lift-.36f+.03f*i;
            var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var tangent=new Vector3(-radial.Y,radial.X,0);
            var foot=radial*ring;
            var rise=K9Rise(s,$"Pot rise {i}",foot,1.2f,.04f+delay,.34f,lift+.7f,.35f);
            Piece R(Piece p)=>On(p,rise);
            R(s.Ovoid($"Pot {i}",foot+SZ*.36f,SZ,.84f,.72f,i%2==0?clay:fired,Surface.Plasma));
            var neck=R(s.Add($"Neck {i}",Shape.Torus,foot+SZ*.7f,.5f,.5f,fired,Surface.Runestone));neck.Thickness=.3f;neck.Segments=14;
            for(int k=0;k<2;k++)
                R(s.Ovoid($"Sulphur crust {i}/{k}",foot+tangent*(.3f*(k*2-1))+radial*.22f+SZ*(.42f+.1f*k),radial,.24f,.12f,sulphur,Surface.Plasma)).Lavish=k==1;
            // The lid is hinged on the rim and tips back when the pot is lit.
            var hinge=R(s.Hub($"Lid hinge {i}",foot-tangent*.24f+SZ*.78f));
            hinge.Hinge=radial;hinge.Turn.AddRange([(0,0),(opens,0),(opens+.16f,68),(lift+.55f,68),(lift+.7f,0)]);
            On(s.Ovoid($"Lid {i}",foot+SZ*.8f,SZ,.58f,.18f,clay,Surface.Plasma),hinge);
            On(s.Ovoid($"Knob {i}",foot+SZ*.92f,SZ,.17f,.17f,sulphur,Surface.Plasma),hinge);
            var smoulder=R(s.Light($"Smoulder {i}",foot+SZ*.82f,1.1f,sulphur,Surface.Corona,.8f));
            smoulder.StartAt=opens+.08f;smoulder.FadeIn=.15f;
            for(int k=0;k<2;k++){
                var puff=s.Light($"Smoke {i}/{k}",foot+SZ*.9f,1.7f+.4f*k,smoke,Surface.Smoke,.6f);
                puff.Blend=Blend.Alpha;
                F72Key(puff,foot+SZ*.9f,0);F72Key(puff,foot+SZ*1.5f-radial*.3f,.25f);F72Key(puff,radial*(ring*.45f)+SZ*.6f,.8f);
                Brief(puff,opens+.1f+.18f*k,.95f,.5f);puff.Lavish=k==1;
            }
        }
        // The pool: a slow turning sheet at knee height with thicker banks drifting in it.
        var pool=s.Floor("Pool",new(0,0,.5f),ring*2.3f,smoke,Surface.Accretion,.55f);
        pool.Blend=Blend.Alpha;pool.StartAt=lift-.2f;pool.FadeIn=.25f;pool.SpinDegreesPerSecond=-22;pool.GrowFrom=.5f;pool.Duration=.4f;
        var haze=s.Floor("Haze",new(0,0,.3f),ring*2,smoke*.8f,Surface.Veil,.5f);
        haze.Blend=Blend.Alpha;haze.StartAt=lift-.25f;haze.FadeIn=.3f;
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.9f;
            var bank=s.Light($"Bank {i}",new(ring*.45f*MathF.Cos(a),ring*.45f*MathF.Sin(a),.55f),2.4f,smoke,Surface.Smoke,.45f);
            bank.Blend=Blend.Alpha;bank.StartAt=lift-.12f+.04f*i;bank.FadeIn=.25f;bank.Travel=new Vector3(-.5f*MathF.Sin(a),.5f*MathF.Cos(a),0);bank.Duration=1.2f;bank.Lavish=i%2==1;
        }
        Brief(s.Floor("Drag ring",new(0,0,.14f),ring*2.4f,main,Surface.Wave,.85f),lift,.6f,.2f);
        Brief(s.Light("Settle",new(0,0,.8f),ring*1.6f,light,Surface.Starburst,.6f),lift-.02f,.3f,.3f);
        foreach(int m in c.Marks){
            var foe=F72Local(c.Centre,yaw,Places[m]);
            Brief(s.Light($"Choke {m}",foe+SZ*.7f,1.9f,light,Surface.Starburst,.8f),lift,.28f,.3f);
            for(int k=0;k<2;k++)
                Brief(s.Streak($"Drag {m}/{k}",foe+new Vector3(.3f*(k*2-1),0,1.2f),foe+new Vector3(.3f*(k*2-1),0,.15f),.4f,main,.8f),lift+.02f+.14f*k,.4f,.5f).Lavish=k==1;
        }
        // What the smoke takes drifts home.
        var home=F72Local(c.Centre,yaw,c.Source+Vector3.Up*1.1f);
        for(int k=0;k<3;k++){
            var mote=s.Light($"Thread {k}",default,k==0?1.1f:.8f,k==0?sulphur:smoke,k==0?Surface.Spark:Surface.Smoke,.9f);
            Arc(mote,new(0,0,.6f),home,1+.3f*k,8);
            Brief(mote,lift+.12f+.08f*k,.5f,.6f);mote.Lavish=k==2;
        }
        s.Lasts(lift+1.2f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.8f,0,.4f,4);
        Quake(c,born+.05f,.05f,.3f);
        return hit-.3f;
    }

    // ── Blighted Soil · marble headstones ────────────────────────────────────
    // Light only. A white headstone pushes up from pale soil behind each foe and
    // a gold name burns onto it. A pale light leaves the foe, passes through its
    // stone and drifts to the walker.
    float F72BlightedSoil(Casting c)
    {
        c.Tone=null;
        Color gold=c.Main,glint=c.Light;
        Color marble=Rgb(.6f,.6f,.57f),vein=Rgb(.5f,.52f,.55f),inlay=Rgb(.85f,.64f,.2f),sky=Rgb(.66f,.86f,1),soil=Rgb(.5f,.47f,.38f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),toll=hit-born;
        c.Beats(formed:born+.62f,act:hit-.22f,settle:hit+.16f,end:hit+1.15f);
        var dir=K9Dir(c);
        float yaw=Heading(dir);
        int n=0;
        foreach(int m in c.Marks){
            var spot=K9Open(Places[m]+dir*1.05f,.5f,dir);
            var s=c.Stage(born,spot,yaw);
            float delay=.05f*n;
            var bed=s.Floor("Pale soil",new(0,0,.05f),2.4f,soil,Surface.Veil,.75f);bed.Blend=Blend.Alpha;bed.FadeIn=.15f;
            Brief(s.Floor("Soil break",new(0,0,.08f),2.2f,gold,Surface.Fracture,.9f),.03f+delay,.8f,.4f);
            Brief(s.Floor("Soil ring",new(0,0,.1f),2.5f,glint,Surface.Wave,.7f),.03f+delay,.5f,.2f).Lavish=true;
            var up=K9Rise(s,"Rise",Vector3.Zero,1.9f,.05f+delay,.36f,toll+.75f,.35f);
            Piece R(Piece p)=>On(p,up);
            for(int j=-1;j<=1;j++)
                R(s.Add($"Slab {j}",Shape.BevelBlock,new(0,j*.3f,.82f),1.36f,.3f,j==0?marble:vein,Surface.Ivory,new(0,-90,0)));
            R(s.Add("Crown",Shape.Cylinder,new(0,0,1.5f),.9f,.3f,marble,Surface.Ivory,Aim(SX))).Segments=18;
            R(s.Add("Plinth",Shape.BevelBlock,new(0,0,.14f),1.2f,.36f,vein,Surface.Masonry,new(0,0,90)));
            for(int k=0;k<3;k++){
                // The name: three gold lines on the face that looks at the caster.
                var line=R(s.Limb($"Name {k}",new(-.17f,-.28f+.05f*k,1.24f-.2f*k),new(-.17f,.28f-.09f*k,1.24f-.2f*k),.07f,inlay,Surface.Bronze));
                line.StartAt=toll-.55f+.12f*k;line.FadeIn=.08f;
            }
            Brief(R(s.Light("Name light",new(-.32f,0,1.05f),1.6f,gold,Surface.Starburst,.85f)),toll-.55f,.5f,.4f);
            for(int k=0;k<2;k++){
                var clod=s.Ovoid($"Clod {k}",new(.2f-.5f*k,.62f*(k*2-1),.1f),SZ,.34f,.2f,soil,Surface.Plasma);
                clod.StartAt=.1f+delay;clod.Lavish=k==1;
            }
            // The light leaves the foe, climbs through the stone and goes home.
            Vector3 foe=F72Local(spot,yaw,Places[m]),chest=foe+SZ*1.1f,top=new(0,0,1.8f),home=F72Local(spot,yaw,c.Source+Vector3.Up*1.2f);
            for(int k=0;k<2;k++){
                var breath=s.Light($"Breath {k}",chest,k==0?1.3f:.9f,k==0?sky:glint,k==0?Surface.Spark:Surface.Starburst,k==0?1:.8f);
                F72Key(breath,chest,0);F72Key(breath,chest+SZ*.5f,.08f);F72Key(breath,top,.24f);F72Key(breath,top+SZ*.5f,.34f);
                F72Key(breath,(top+home)*.5f+SZ*1.3f,.56f);F72Key(breath,home,.78f);
                Brief(breath,toll+.02f*n+.03f*k,.8f,.6f);breath.Lavish=k==1;
            }
            Brief(s.Streak("Lift",foe+SZ*.2f,foe+SZ*2.3f,.7f,sky,.7f),toll-.02f,.35f,.5f).Lavish=true;
            Brief(s.Floor("Grave ring",foe+SZ*.1f,2.8f,gold,Surface.Wave,.85f),toll,.5f,.2f);
            Brief(s.Light("Toll",foe+SZ*1.1f,2.2f,glint,Surface.Starburst,.85f),toll,.28f,.3f);
            Brief(R(s.Light("Stone light",new(0,0,1.2f),2.2f,sky,Surface.Corona,.7f)),toll+.1f,.5f,.6f);
            s.Lasts(toll+1.12f);
            n++;
        }
        var gain=c.Stage(hit+.62f,c.Source);
        Brief(gain.Light("Clean light",new(0,0,1.2f),2.6f,glint,Surface.Starburst,.8f),0,.4f,.4f);
        Brief(gain.Floor("Gain ring",new(0,0,.1f),2.6f,gold,Surface.Wave,.8f),0,.5f,.2f);
        gain.Lasts(.6f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.4f,4);
        Quake(c,born+.05f,.05f,.3f);
        return hit-.25f;
    }

    // ── Rust Cleave · rusted falchion ────────────────────────────────────────
    // A great falchion forms over the watchman's blow and chops down. A sheet
    // of rust leaves the edge and scours across the target ahead of the bite.
    float F73RustCleave(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rust=Rgb(.72f,.36f,.12f),steel=Rgb(.34f,.42f,.56f),ivory=Rgb(.6f,.56f,.44f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.24f),bite=hit-born;
        // The unit runs in by itself. These are the beats a run-in cast is given, restated so the cast stands alone.
        c.Beats(formed:hit*.5f,act:hit-.12f,settle:hit+.1f,end:c.Length+.5f);
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            float tall=F72Tall(m);
            var s=c.Stage(born,Places[m],Heading(dir));
            var pivot=new Vector3(-.95f,.25f,tall*.55f);
            var chop=s.Hub("Chop",pivot);
            chop.Hinge=SY;chop.Turn.AddRange([(0,-42),(.07f,-48),(bite,78),(bite+.1f,72)]);
            chop.Sizes.AddRange([(0,.5f),(.08f,1)]);
            Piece C(Piece p){On(p,chop);p.EndAtDuration=true;p.Duration=bite+.34f-p.StartAt;p.FadeOut=.12f;p.FadeIn=.06f;return p;}
            C(s.Add("Blade",Shape.FacetedBlade,pivot+SZ*1.06f,.56f,1.7f,steel,Surface.Runestone));
            C(s.Limb("Rusted edge",pivot+new Vector3(.25f,0,.34f),pivot+new Vector3(.17f,0,1.66f),.09f,rust,Surface.Plasma));
            C(s.Limb("Guard",pivot+new Vector3(-.42f,0,.2f),pivot+new Vector3(.42f,0,.2f),.12f,ivory,Surface.Ivory));
            C(s.Limb("Grip",pivot+SZ*.18f,pivot-SZ*.32f,.1f,ivory*.7f,Surface.Bark));
            C(s.Ovoid("Pommel",pivot-SZ*.38f,SZ,.2f,.2f,ivory,Surface.Ivory));
            var swing=s.Streak("Swing",pivot+new Vector3(-.5f,0,1.4f),pivot+new Vector3(.3f,0,1.5f),.9f,light,.6f);
            swing.StartAt=.05f;C(swing);
            // The rust comes off first, as a sheet and as flakes, and falls past the target.
            Brief(s.Streak("Rust sheet",new(-.9f,.1f,tall*.9f),new(.9f,-.1f,tall*.35f),1.3f,rust,.85f),bite-.09f,.3f,.5f);
            for(int i=0;i<6;i++){
                var flake=s.Add($"Flake {i}",Shape.BevelBlock,default,.16f+.03f*(i%3),.07f,i%2==0?rust:rust*.7f,Surface.Plasma,new(i*50,30,i*70));
                Arc(flake,new(-.5f+.1f*i,.1f*(i%3-1),tall*.85f-.08f*i),new(.7f+.25f*(i%3),(i%2*2-1)*(.3f+.12f*i),.08f),.5f,8);
                Brief(flake,bite-.1f+.012f*i,.42f);flake.SwingDegrees=300;flake.Lavish=i>2;
            }
            Brief(s.Streak("Bite",new(-.7f,.2f,tall*.85f),new(.6f,-.15f,tall*.4f),.5f,light,.95f),bite-.01f,.24f,.5f);
            Brief(s.Light("Notch",new(0,0,tall*.6f),2.2f,light,Surface.Starburst,.95f),bite-.02f,.22f,.3f);
            var fall=s.Floor("Rust fall",new(.3f,0,.06f),2.2f,rust*.45f,Surface.Veil,.7f);
            fall.Blend=Blend.Alpha;fall.StartAt=bite-.05f;fall.FadeIn=.1f;
            Brief(s.Floor("Scour ring",new(0,0,.1f),2.6f,main,Surface.Wave,.8f),bite,.4f,.25f).Lavish=true;
            s.Lasts(bite+.48f);
        }
        return hit;
    }

    // ── Crossed Halberds · crossed halberds ──────────────────────────────────
    // Two halberds come up through the floor before each ally, stand a beat,
    // then swing together on their butts and lock at the hooks in an X.
    float F73CrossedHalberds(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color steel=Rgb(.36f,.44f,.58f),rust=Rgb(.7f,.36f,.14f),paint=Rgb(.3f,.44f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),locks=hit-born;
        c.Beats(formed:born+.42f,act:hit-.18f,settle:hit+.08f,end:hit+.95f);
        var face=c.Facing.Normalized();
        float yaw=Heading(face);
        int n=0;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m]+face*.95f,yaw);
            float delay=.04f*n;
            for(int side=-1;side<=1;side+=2){
                var butt=new Vector3(.06f*side,side*.78f,0);
                var pole=s.Hub($"Halberd {side}",butt);
                F72Key(pole,butt-SZ*2.9f,.02f+delay);F72Key(pole,butt,.3f+delay);F72Key(pole,butt,locks+.6f);F72Key(pole,butt-SZ*3,locks+.9f);
                pole.Hinge=SX;
                pole.Turn.AddRange([(0,0),(locks-.18f,0),(locks,side*33),(locks+.05f,side*30),(locks+.12f,side*33)]);
                Piece H(Piece p)=>On(p,pole);
                H(s.Limb($"Shaft {side}",butt,butt+SZ*2.35f,.1f,paint,Surface.Bark));
                H(s.Add($"Axe {side}",Shape.FacetedBlade,butt+new Vector3(.27f,0,1.98f),.5f,.62f,steel,Surface.Runestone,Aim(SX)));
                H(s.Limb($"Spike {side}",butt+SZ*2.3f,butt+SZ*2.85f,.16f,steel,Surface.Runestone,kind:Shape.Cone));
                H(s.Limb($"Hook {side}",butt+new Vector3(-.04f,0,1.98f),butt+new Vector3(-.36f,0,1.84f),.14f,rust,Surface.Plasma,kind:Shape.Cone));
                H(s.Ovoid($"Socket {side}",butt+SZ*1.72f,SZ,.2f,.3f,rust,Surface.Plasma));
                Brief(s.Floor($"Break {side}",butt+SZ*.08f,1.3f,main,Surface.Fracture,.85f),.02f+delay,.7f,.4f).Lavish=side>0;
            }
            var cross=new Vector3(0,0,1.2f);
            Brief(s.Light("Lock",cross,1.9f,light,Surface.Starburst,.95f),locks-.02f,.26f,.3f);
            var bind=s.Light("Bind",cross,.8f,light,Surface.Spark,.8f);
            bind.StartAt=locks;bind.EndAtDuration=true;bind.Duration=.6f;bind.FadeOut=.3f;
            Brief(s.Floor("Ward",new(-.95f,0,.08f),2.6f,main,Surface.Wave,.8f),locks,.55f,.3f);
            var held=s.Floor("Held ground",new(-.95f,0,.06f),2.2f,main*.6f,Surface.Stud,.4f);
            held.StartAt=locks;held.FadeIn=.15f;held.EndAtDuration=true;held.Duration=.6f;held.FadeOut=.3f;held.Lavish=true;
            s.Lasts(locks+.92f);
            n++;
        }
        return hit-.2f;
    }

    // ── Helm Crack · pot helm ────────────────────────────────────────────────
    // A great dented helm drops over the target and rings on the floor. The
    // pommel blow splits it down its brass seam and the two halves fall apart.
    float F73HelmCrack(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color iron=Rgb(.36f,.42f,.54f),rust=Rgb(.7f,.36f,.14f),brass=Rgb(.76f,.58f,.22f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.5f),crack=hit-born;
        // The unit runs in by itself. These are the beats a run-in cast is given, restated so the cast stands alone.
        c.Beats(formed:hit*.5f,act:hit-.12f,settle:hit+.1f,end:c.Length+.5f);
        var dir=K9Dir(c);
        foreach(int m in c.Marks){
            float tall=F72Tall(m),size=Math.Clamp(tall/1.8f,.9f,1.45f),high=tall/size*.72f;
            var s=c.Stage(born,Places[m],Heading(dir),size);
            var centre=new Vector3(0,0,high);
            var drop=s.Hub("Drop",centre);
            F72Key(drop,centre+SZ*3.6f,0);F72Key(drop,centre,crack-.24f);F72Key(drop,centre+SZ*.12f,crack-.17f);F72Key(drop,centre,crack-.1f);
            for(int side=-1;side<=1;side+=2){
                // Each half turns outward about the foot of the seam and drops to the floor.
                var hinge=centre-SZ*.76f;
                var half=On(s.Hub($"Half {side}",hinge),drop);
                half.Hinge=SX;half.Turn.AddRange([(0,0),(crack,0),(crack+.3f,-side*84)]);
                F72Key(half,hinge,0);F72Key(half,hinge,crack);F72Key(half,hinge+new Vector3(0,side*.35f,.88f-high),crack+.3f);
                Piece P(Piece p){On(p,half);p.EndAtDuration=true;p.Duration=crack+.62f;p.FadeOut=.12f;return p;}
                P(s.Ovoid($"Shell {side}",centre+SY*(side*.37f),SY,1.56f,.76f,iron,Surface.Runestone)).Segments=24;
                P(s.Limb($"Slit {side}",centre+new Vector3(-.77f,side*.05f,.12f),centre+new Vector3(-.63f,side*.42f,.12f),.1f,Rgb(.04f,.04f,.06f),Surface.Plain));
                for(int k=0;k<3;k++){
                    float phi=MathF.PI*(1+2*k)/6;
                    P(s.Ovoid($"Rivet {side}/{k}",centre+new Vector3(-.77f*MathF.Cos(phi),side*.13f,.77f*MathF.Sin(phi)),SZ,.14f,.14f,brass,Surface.Bronze)).Lavish=k==2;
                }
                P(s.Ovoid($"Rust {side}",centre+new Vector3(.2f*side,side*.67f,-.2f),SY,.6f,.2f,rust,Surface.Plasma));
                P(s.Ovoid($"Rust bloom {side}",centre+new Vector3(-.4f,side*.52f,.4f),new Vector3(-.4f,side,.4f),.34f,.16f,rust,Surface.Plasma)).Lavish=true;
            }
            var seam=On(s.Add("Seam",Shape.Torus,centre,1.6f,1.6f,brass,Surface.Bronze,new(90,0,0)),drop);
            seam.Thickness=.07f;seam.Segments=24;seam.EndAtDuration=true;seam.Duration=crack+.02f;seam.FadeOut=0;
            var dent=s.Floor("Dent",new(0,0,.06f),2.4f,Rgb(.03f,.03f,.04f),Surface.Veil,.6f);dent.Blend=Blend.Alpha;dent.StartAt=crack-.24f;
            Brief(s.Floor("Thud",new(0,0,.1f),3,main,Surface.Wave,.8f),crack-.24f,.4f,.3f).Lavish=true;
            Brief(s.Light("Pommel",centre+new Vector3(-.8f,0,.1f),2.6f,light,Surface.Starburst,1),crack-.02f,.24f,.3f);
            Brief(s.Streak("Split",centre+SZ*.95f,centre-SZ*.8f,.6f,light,.95f),crack-.01f,.3f,.5f);
            Brief(s.Floor("Toll",new(0,0,.12f),3.4f,light,Surface.Wave,.9f),crack,.5f,.2f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.6f;
                var chip=s.Add($"Brass chip {i}",Shape.BevelBlock,default,.16f,.08f,brass,Surface.Bronze,new(i*60,25,i*80));
                Arc(chip,centre+SZ*.7f,new(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.08f),.9f,8);
                Brief(chip,crack+.01f*i,.42f);chip.SwingDegrees=320;chip.Lavish=i>1;
            }
            s.Lasts(crack+.66f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.3f,0,.35f,4);
        Scatter(fx,c.Pal,Up*1.2f,0,.6f,18);
        Quake(c,hit-.24f,.05f,.15f);
        return hit;
    }

    // ── Grave Guard · tomb lids ──────────────────────────────────────────────
    // Light only. A white marble tomb lid with a gold-rimmed shield on its face
    // tilts up out of pale soil before each ally and stands as a wall, with
    // pale light running along its rim.
    float F73GraveGuard(Casting c)
    {
        c.Tone=null;
        Color gold=c.Main,glint=c.Light;
        Color marble=Rgb(.6f,.6f,.57f),vein=Rgb(.5f,.52f,.55f),gilt=Rgb(.85f,.64f,.2f),sky=Rgb(.66f,.86f,1),soil=Rgb(.5f,.47f,.38f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),stands=hit-born;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.1f,end:hit+1);
        var face=c.Facing.Normalized();
        float yaw=Heading(face);
        int n=0;
        foreach(int m in c.Marks){
            var s=c.Stage(born,Places[m]+face*.9f,yaw);
            float delay=.04f*n;
            var bed=s.Floor("Pale soil",new(.9f,0,.05f),2.6f,soil,Surface.Veil,.7f);bed.Blend=Blend.Alpha;bed.FadeIn=.15f;
            Brief(s.Floor("Soil break",new(.9f,0,.08f),2.4f,gold,Surface.Fracture,.85f),.02f+delay,.8f,.4f);
            // The lid lies toward the enemy and turns up about its near edge.
            var lid=s.Hub("Lid",new Vector3(0,0,.05f));
            F72Key(lid,new(0,0,-.32f),delay);F72Key(lid,new(0,0,.05f),.22f+delay);
            lid.Hinge=SY;
            lid.Turn.AddRange([(0,0),(stands-.3f,0),(stands,-84),(stands+.06f,-79),(stands+.14f,-84),(stands+.62f,-84),(stands+.9f,0)]);
            Piece L(Piece p)=>On(p,lid);
            for(int j=-1;j<=1;j++)
                L(s.Add($"Slab {j}",Shape.BevelBlock,new(1,j*.3f,.2f),1.9f,.3f,j==0?marble:vein,Surface.Ivory));
            var rim=L(s.Add("Shield rim",Shape.Torus,new(1.08f,0,.36f),.72f,.72f,gilt,Surface.Bronze));rim.Thickness=.14f;rim.Segments=20;
            L(s.Ovoid("Boss",new(1.08f,0,.37f),SZ,.3f,.14f,gilt,Surface.Bronze));
            L(s.Limb("Bar",new(.56f,0,.37f),new(1.6f,0,.37f),.07f,gilt,Surface.Bronze)).Lavish=true;
            for(int side=-1;side<=1;side+=2){
                var edge=L(s.Streak($"Rim light {side}",new(.05f,side*.47f,.22f),new(1.95f,side*.47f,.22f),.22f,sky,.85f));
                edge.StartAt=stands-.05f;edge.FadeIn=.12f;
            }
            var crest=L(s.Streak("Top light",new(1.96f,-.47f,.22f),new(1.96f,.47f,.22f),.22f,sky,.85f));
            crest.StartAt=stands-.05f;crest.FadeIn=.12f;crest.Lavish=true;
            Brief(s.Light("Raised",new(.2f,0,1.2f),2.2f,glint,Surface.Starburst,.85f),stands-.02f,.28f,.3f);
            Brief(s.Floor("Ward",new(-.9f,0,.08f),2.6f,gold,Surface.Wave,.8f),stands,.55f,.3f);
            var aura=s.Light("Pale guard",new(-.9f,0,1),2,sky,Surface.Corona,.5f);
            Brief(aura,stands,.6f,.6f);aura.Lavish=true;
            s.Lasts(stands+.98f);
            n++;
        }
        return hit-.3f;
    }

    // ── Dead March · pike rank ───────────────────────────────────────────────
    // A rank of rusted pikes rises from the floor at a slant and takes three
    // steps in time through the enemy line. The third step is the hit. The
    // pikes then swing upright and plant themselves before the party as a fence.
    float F73DeadMarch(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color rust=Rgb(.7f,.36f,.14f),steel=Rgb(.36f,.44f,.58f),ivory=Rgb(.56f,.52f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),land=hit-born;
        // The unit runs in by itself. These are the beats a run-in cast is given, restated so the cast stands alone.
        c.Beats(formed:hit*.5f,act:hit-.12f,settle:hit+.1f,end:c.Length+.5f);
        var s=c.Stage(born,Vector3.Zero);
        var dir=K9Dir(c);
        var d=W(dir);
        var across=new Vector3(-d.Y,d.X,0);
        var centre=W(c.Centre);
        float wide=Math.Clamp(c.Spread*1.5f,3.2f,6.5f);
        // Where the fence stands: clear of the foremost unit on the caster's side.
        var ward=c.Facing.Normalized();
        var party=F72Side(c);
        var middle=party.Count>0?party.Aggregate(Vector3.Zero,(sum,p)=>sum+p)/party.Count:c.Source;
        float front=party.Count>0?party.Max(p=>(p-middle).Dot(ward)):0;
        float breadth=party.Count>0?party.Max(p=>MathF.Abs((p-middle).Dot(ward.Cross(Vector3.Up))))*2+2.2f:4;
        breadth=Math.Clamp(breadth,3.5f,7);
        var faceW=W(ward);
        var fenceAcross=new Vector3(-faceW.Y,faceW.X,0);
        var fence=W(middle)+faceW*(front+1.25f);
        const int pikes=7;
        const float slant=52;
        var lean=SZ*MathF.Cos(Mathf.DegToRad(slant))+d*MathF.Sin(Mathf.DegToRad(slant));
        float[] steps=[-2.5f,-1.55f,-.6f,.45f];
        for(int i=0;i<pikes;i++){
            float u=i/(pikes-1f)-.5f,delay=.015f*Math.Abs(i-3);
            Vector3 Rank(int k)=>centre+d*steps[k]+across*(u*wide);
            var p0=Rank(0);
            var post=fence+fenceAcross*(u*breadth);
            var pike=s.Hub($"Pike {i}",p0);
            F72Key(pike,p0-lean*3.9f,.02f+delay);F72Key(pike,p0,.3f+delay);
            for(int k=1;k<=3;k++){
                float ends=land-.19f*(3-k),begins=ends-.15f;
                F72Key(pike,Rank(k-1),begins);F72Key(pike,(Rank(k-1)+Rank(k))*.5f+SZ*.3f,begins+.075f);F72Key(pike,Rank(k),ends);
            }
            F72Key(pike,Rank(3),land+.16f);F72Key(pike,(Rank(3)+post)*.5f+SZ*.8f,land+.38f);F72Key(pike,post,land+.6f);
            F72Key(pike,post,land+1.12f);F72Key(pike,post-SZ*4,land+1.42f);
            // Slanted toward the enemy while it marches, upright once it is a fence.
            pike.Hinge=SZ.Cross(d);
            pike.Turn.AddRange([(0,slant),(land+.16f,slant),(land+.56f,0)]);
            Piece K(Piece p)=>On(p,pike);
            K(s.Limb($"Shaft {i}",p0,p0+SZ*3.05f,.09f,ivory,Surface.Bark));
            K(s.Limb($"Head {i}",p0+SZ*3,p0+SZ*3.6f,.2f,steel,Surface.Runestone,kind:Shape.Cone));
            K(s.Limb($"Langet {i}",p0+SZ*2.45f,p0+SZ*3.02f,.13f,rust,Surface.Plasma));
            K(s.Ovoid($"Butt {i}",p0+SZ*.05f,SZ,.16f,.22f,rust,Surface.Plasma)).Lavish=i%2==1;
            Brief(s.Floor($"Rise {i}",p0+SZ*.08f,1.2f,main,Surface.Fracture,.85f),.02f+delay,.6f,.4f).Lavish=i%2==1;
            Brief(s.Floor($"Planted {i}",post+SZ*.08f,1.1f,light,Surface.Wave,.8f),land+.6f,.4f,.3f).Lavish=i%2==0;
        }
        var trodden=s.Floor("Trodden",centre+SZ*.05f,wide*1.1f,Rgb(.03f,.02f,.02f),Surface.Veil,.6f);trodden.Blend=Blend.Alpha;trodden.FadeIn=.2f;
        for(int k=1;k<=3;k++){
            float at=land-.19f*(3-k);
            Brief(s.Floor($"Step {k}",centre+d*steps[k]+SZ*.1f,wide*1.15f,k==3?light:main,Surface.Wave,.8f),at,.4f,.3f);
            if(k<3)Quake(c,born+at,.04f,.12f);
        }
        Brief(s.Floor("Scored",centre+SZ*.09f,wide*1.05f,main,Surface.Fracture,.9f),land-.02f,.9f,.5f);
        foreach(int m in c.Marks){
            var foe=W(Places[m]);
            Brief(s.Light($"Run through {m}",foe+SZ*1.1f,2.4f,light,Surface.Starburst,.95f),land-.02f,.26f,.3f);
            Brief(s.Streak($"Thrust {m}",foe-d*1.1f+SZ*.5f,foe+d*.9f+SZ*1.9f,.6f,light,.9f),land-.03f,.3f,.5f);
            Brief(s.Floor($"Rust ring {m}",foe+SZ*.12f,2.6f,rust,Surface.Wave,.7f),land,.45f,.2f).Lavish=true;
        }
        Brief(s.Streak("Fence line",fence-fenceAcross*(breadth*.55f)+SZ*3.3f,fence+fenceAcross*(breadth*.55f)+SZ*3.3f,.5f,light,.8f),land+.58f,.5f,.4f);
        var stand=s.Floor("Fence ward",fence+SZ*.07f,breadth*1.1f,main*.6f,Surface.Stud,.4f);
        stand.StartAt=land+.6f;stand.FadeIn=.15f;
        s.Lasts(land+1.45f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.45f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,30,true);
        return hit;
    }

    // ── Hiccup · smoke ring ──────────────────────────────────────────────────
    // A fat smoke ring leaves the hatchling's mouth, wobbles across, tips flat
    // over the target, drops and snaps tight with a spark.
    float F74Hiccup(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ash=Rgb(.4f,.46f,.56f),ember=Rgb(1,.5f,.14f),shell=Rgb(.6f,.57f,.46f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.6f),snap=hit-born,fly=snap-.26f;
        c.Beats(formed:born+.14f,act:hit-.22f,settle:hit+.06f,end:hit+.5f);
        var s=c.Stage(born,Vector3.Zero);
        var d=W(K9Dir(c));
        var across=new Vector3(-d.Y,d.X,0);
        var mouth=W(c.Source)+d*.7f+SZ*Math.Min(1.1f,F72Tall(c.Who.Id)*.6f);
        foreach(int m in c.Marks){
            float tall=F72Tall(m);
            Vector3 foe=W(Places[m]),over=foe+SZ*(tall+.45f),belt=foe+SZ*(tall*.5f);
            var ring=s.Hub($"Hiccup {m}",mouth);
            for(int k=0;k<=8;k++){
                float t=k/8f;
                F72Key(ring,mouth.Lerp(over,t)+across*(.22f*MathF.Sin(t*10))+SZ*(.25f*MathF.Sin(t*MathF.PI)),.04f+fly*t);
            }
            F72Key(ring,belt,snap-.04f);F72Key(ring,belt,snap+.3f);
            // It travels on edge, facing the way it goes, and lies flat to drop over the target.
            ring.Hinge=SZ.Cross(d);
            ring.Turn.AddRange([(0,82),(fly-.08f,74),(snap-.06f,0)]);
            ring.Sizes.AddRange([(0,.3f),(.16f,1),(snap-.05f,1.05f),(snap,.42f),(snap+.1f,.5f)]);
            Piece Q(Piece p){On(p,ring);p.EndAtDuration=true;p.Duration=snap+.3f;p.FadeOut=.18f;return p;}
            var body=Q(s.Add($"Smoke ring {m}",Shape.Torus,mouth,1.25f,1.25f,ash,Surface.Plasma));
            body.Thickness=.3f;body.Segments=22;body.UvScroll=new(.5f,.2f);
            var heat=Q(s.Add($"Ring heat {m}",Shape.Torus,mouth,1.3f,1.3f,ember,Surface.Smoke,default,.35f));
            heat.Thickness=.34f;heat.Segments=18;
            for(int i=0;i<3;i++){
                // Flecks of eggshell caught in the ring.
                float a=i*2.1f+.4f;
                Q(s.Add($"Shell fleck {m}/{i}",Shape.BevelBlock,mouth+new Vector3(.62f*MathF.Cos(a),.62f*MathF.Sin(a),.12f),.2f,.1f,shell,Surface.Ivory,new(i*40,20,i*80))).Lavish=i==2;
            }
            Brief(s.Light($"Hic {m}",mouth,1.6f,ash,Surface.Smoke,.6f),0,.3f,.4f);
            Brief(s.Light($"Snap {m}",belt,2.2f,ember,Surface.Starburst,.95f),snap-.02f,.24f,.3f);
            Brief(s.Floor($"Cinch {m}",foe+SZ*.1f,2.4f,main,Surface.Wave,.8f),snap,.4f,.3f);
            for(int i=0;i<4;i++){
                var spark=s.Light($"Ember {m}/{i}",belt,.5f,i%2==0?ember:light,Surface.Spark,.95f);
                Brief(spark,snap+.01f*i,.4f);spark.Travel=new Vector3(.9f*MathF.Cos(i*1.6f),.9f*MathF.Sin(i*1.6f),.5f);spark.Lavish=i>1;
            }
        }
        s.Lasts(snap+.5f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.3f,3);
        return born;
    }

    // ── Nest Ring · straw nest ring ──────────────────────────────────────────
    // A ring of woven straw and twigs whips up out of the floor around the
    // enemy, hangs at knee height, then twists and draws tight. Rime grows on
    // it as it sets.
    float F74NestRing(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color straw=Rgb(.72f,.58f,.24f),hay=Rgb(.58f,.46f,.2f),twig=Rgb(.36f,.25f,.15f),frost=Rgb(.5f,.72f,.9f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.9f),binds=hit-born;
        c.Beats(formed:born+.44f,act:hit-.2f,settle:hit+.08f,end:hit+1);
        var dir=K9Dir(c);
        float yaw=Heading(dir),wide=Math.Clamp(c.Spread*.95f,2.1f,4),tight=Math.Max(.95f,c.Spread-1.05f)/wide;
        var s=c.Stage(born,c.Centre,yaw);
        Ground(s,Vector3.Zero,wide*1.5f,main,light,false,binds+.95f);
        var nest=s.Hub("Nest",new Vector3(0,0,.55f));
        F72Key(nest,new(0,0,-.5f),.04f);F72Key(nest,new(0,0,.78f),.3f);F72Key(nest,new(0,0,.55f),.4f);
        F72Key(nest,new(0,0,.55f),binds+.55f);F72Key(nest,new(0,0,-.7f),binds+.9f);
        nest.Hinge=SZ;nest.Turn.AddRange([(0,-110),(.4f,0),(binds-.2f,0),(binds,46),(binds+.08f,40)]);
        nest.Sizes.AddRange([(0,1),(binds-.2f,1),(binds,tight),(binds+.08f,tight*1.04f),(binds+.2f,tight)]);
        Piece N(Piece p)=>On(p,nest);
        Vector3 Rim(float a,float r,float z)=>new(r*MathF.Cos(a),r*MathF.Sin(a),.55f+z);
        const int strands=10;
        for(int i=0;i<strands;i++){
            float a=i*MathF.Tau/strands,b=(i+1.25f)*MathF.Tau/strands;
            N(s.Limb($"Straw {i}",Rim(a,wide,0),Rim(b,wide,.04f),.26f,i%2==0?straw:hay,Surface.Bark));
            N(s.Limb($"Weave {i}",Rim(a+.3f,wide*1.03f,.16f),Rim(b+.3f,wide*.97f,-.1f),.16f,twig,Surface.Bark)).Lavish=i%2==1;
            if(i%2==0)
                N(s.Limb($"Twig {i}",Rim(a+.15f,wide,.05f),Rim(a+.35f,wide*1.12f,.55f),.08f,twig,Surface.Bark,kind:Shape.Cone));
            else{
                var rime=N(s.Limb($"Rime {i}",Rim(a,wide,.1f),Rim(a,wide*1.02f,.7f),.2f,frost,Surface.Plasma,.75f,Shape.Cone));
                rime.StartAt=binds-.04f+.01f*i;rime.GrowFrom=.1f;rime.Duration=.2f;rime.Lavish=i%4==3;
            }
        }
        var hoar=N(s.Add("Hoar",Shape.Torus,new(0,0,.55f),wide*2,wide*2,frost,Surface.Plasma,default,.4f));
        hoar.Thickness=.07f;hoar.Segments=32;hoar.StartAt=binds-.08f;hoar.FadeIn=.12f;
        Brief(s.Floor("Set ring",new(0,0,.14f),wide*tight*2.5f,light,Surface.Wave,.9f),binds,.5f,.2f);
        Brief(s.Light("Set",new(0,0,.8f),wide*1.6f,frost,Surface.Starburst,.8f),binds-.02f,.3f,.3f);
        foreach(int m in c.Marks){
            var foe=F72Local(c.Centre,yaw,Places[m]);
            Brief(s.Light($"Knee {m}",foe+SZ*.55f,1.8f,light,Surface.Starburst,.85f),binds,.26f,.3f);
            var chill=s.Light($"Chill {m}",foe+SZ*.5f,1.8f,frost,Surface.Smoke,.45f);
            Brief(chill,binds+.04f,.7f,.6f);chill.Travel=SZ*.6f;chill.Lavish=true;
        }
        s.Lasts(binds+.95f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*.6f,0,.4f,4);
        Quake(c,born+.04f,.04f,.25f);
        return hit-.25f;
    }

    // ── Spark Spit · milk teeth ──────────────────────────────────────────────
    // Smoking milk teeth gather at the hatchling's mouth and are spat in an
    // arc, one for each foe and never fewer than three. Each pops where it
    // lands, bounces once and pops again.
    float F74SparkSpit(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color tooth=Rgb(.62f,.5f,.28f),gum=Rgb(.72f,.16f,.1f),teal=Rgb(.22f,.52f,.52f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.85f),pop=hit-born;
        c.Beats(formed:born+.3f,act:born+.36f,settle:hit+.36f,end:hit+.95f);
        var s=c.Stage(born,Vector3.Zero);
        var d=W(K9Dir(c));
        var across=new Vector3(-d.Y,d.X,0);
        var mouth=W(c.Source)+d*.7f+SZ*Math.Min(1.1f,F72Tall(c.Who.Id)*.6f);
        var centre=W(c.Centre);
        var landings=c.Marks.Select(m=>W(Places[m])).ToList();
        for(int extra=0;landings.Count<3;extra++)landings.Add(centre+across*(extra==0?1.3f:-1.3f)+d*.5f);
        for(int i=0;i<landings.Count;i++){
            bool real=i<c.Marks.Length;
            var foe=landings[i];
            // Each tooth is over a unit tall, so the three hang well apart and bounce to the near side of the foe.
            var hover=mouth+across*(.8f*(i-(landings.Count-1)*.5f))+SZ*.55f;
            var first=foe+SZ*(real?1:.6f);
            var bounce=foe-d*.8f+across*(.5f*(i%2*2-1));
            var second=bounce+SZ*.55f;
            float spit=.36f+.04f*i,lands=pop+.02f*i,flight=lands-spit;
            var hub=s.Hub($"Tooth {i}",hover);
            F72Key(hub,mouth,.06f*i);F72Key(hub,hover,.14f+.06f*i);F72Key(hub,hover,spit);
            for(int k=1;k<=8;k++){float t=k/8f;F72Key(hub,hover.Lerp(first,t)+SZ*(4*t*(1-t)*1.5f),spit+flight*t);}
            for(int k=1;k<=6;k++){float t=k/6f;F72Key(hub,first.Lerp(second,t)+SZ*(4*t*(1-t)*.9f),lands+.3f*t);}
            F72Key(hub,second,lands+.6f);
            // Two full turns in flight and one more on the bounce: the point leads into each landing.
            hub.Hinge=across;hub.Turn.AddRange([(0,0),(spit,0),(lands,720),(lands+.3f,1080)]);
            hub.Sizes.AddRange([(0,.2f),(.14f+.06f*i,1)]);
            Piece T(Piece p){On(p,hub);p.EndAtDuration=true;p.Duration=lands+.34f;p.FadeOut=.1f;return p;}
            T(s.Limb($"Fang {i}",hover+SZ*.3f,hover-SZ*.8f,.7f,tooth,Surface.Ivory,kind:Shape.Cone));
            T(s.Ovoid($"Root {i}",hover+SZ*.42f,SZ,.8f,.5f,gum,Surface.Plasma));
            // The smoke and the heat follow the tooth without tumbling with it, a moment behind so they
            // trail it and never cover it.
            for(int k=0;k<2;k++){
                var trail=s.Light($"Smoulder {i}/{k}",hover,k==0?1.3f:.9f,k==0?teal:gum,k==0?Surface.Smoke:Surface.Spark,k==0?.45f:.7f);
                trail.Path.AddRange(hub.Path);trail.PathAt.AddRange(hub.PathAt.Select(time=>time+.07f));
                if(k==0)trail.Blend=Blend.Alpha;
                trail.EndAtDuration=true;trail.Duration=lands+.34f;trail.FadeOut=.15f;trail.Lavish=k==1;
            }
            Brief(s.Light($"Pop {i}",first,real?3:2,light,Surface.Starburst,.95f),lands-.02f,.22f,.3f);
            var puff=s.Light($"Puff {i}",first,1.6f,teal,Surface.Smoke,.5f);
            Brief(puff,lands,.6f,.5f);puff.Travel=SZ*.6f;puff.Lavish=true;
            Brief(s.Floor($"Pop ring {i}",foe+SZ*.1f,3,main,Surface.Wave,.8f),lands,.4f,.3f).Lavish=!real;
            Brief(s.Light($"Second pop {i}",second+SZ*.3f,real?2.6f:1.8f,light,Surface.Starburst,.9f),lands+.28f,.22f,.3f);
            Brief(s.Floor($"Second ring {i}",bounce+SZ*.1f,2.4f,light,Surface.Wave,.75f),lands+.3f,.4f,.3f);
        }
        s.Lasts(pop+.95f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.35f,4);
        Scatter(fx,c.Pal,Up*.8f,0,.6f,16);
        Quake(c,hit+.3f,.04f,.15f);
        return born+.3f;
    }

    // ── Egg Bomb · speckled egg ──────────────────────────────────────────────
    // A speckled egg the size of a barrel stands by the hatchling, is lobbed
    // high and lands half buried among the enemy. Cracks glow across it and it
    // bursts into curved shards that stay standing in the floor.
    float F74EggBomb(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color shell=Rgb(.6f,.57f,.46f),speck=Rgb(.4f,.26f,.15f),ember=Rgb(1,.5f,.14f),yolk=Rgb(1,.8f,.35f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),burst=hit-born;
        c.Beats(formed:born+.42f,act:born+.55f,settle:hit+.1f,end:hit+1.2f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*1.5f+new Vector3(0,0,-1.1f),1,new Vector3(0,0,-1));
        var landing=K9Open(c.Centre,1.1f,-dir);
        var s=c.Stage(born,Vector3.Zero);
        var d=W(dir);
        Vector3 nest=W(seat)+SZ*.86f,sunk=W(landing)+SZ*.5f,floor=W(landing);
        const float lob=.55f;
        float thud=burst-.42f;
        var egg=s.Hub("Egg",nest);
        F72Key(egg,nest-SZ*.3f,0);F72Key(egg,nest,.3f);F72Key(egg,nest,lob);
        for(int k=1;k<=10;k++){float t=k/10f;F72Key(egg,nest.Lerp(sunk,t)+SZ*(4*t*(1-t)*3.4f),lob+(thud-lob)*t);}
        F72Key(egg,sunk,burst+.1f);
        egg.Sizes.AddRange([(0,.15f),(.3f,1),(burst-.12f,1),(burst-.02f,1.14f)]);
        // It rocks where it stands, turns over once in the air and lands tilted.
        egg.Hinge=SZ.Cross(d);
        egg.Turn.AddRange([(0,0),(.3f,-8),(.42f,8),(lob,-14),(thud,346),(thud+.08f,374),(thud+.2f,378)]);
        Piece E(Piece p){On(p,egg);p.EndAtDuration=true;p.Duration=burst+.03f-p.StartAt;p.FadeOut=0;return p;}
        Vector3 Skin(float lat,float lon,float lift)=>
            nest+new Vector3(.65f*lift*MathF.Cos(lat)*MathF.Cos(lon),.65f*lift*MathF.Cos(lat)*MathF.Sin(lon),.86f*lift*MathF.Sin(lat));
        E(s.Ovoid("Shell",nest,SZ,1.3f,1.72f,shell,Surface.Ivory)).Segments=24;
        for(int i=0;i<7;i++){
            float lat=-.7f+.24f*i,lon=i*2.4f;
            var normal=new Vector3(MathF.Cos(lat)*MathF.Cos(lon),MathF.Cos(lat)*MathF.Sin(lon),MathF.Sin(lat));
            E(s.Ovoid($"Speckle {i}",Skin(lat,lon,.99f),normal,.3f+.06f*(i%3),.1f,speck,Surface.Plasma)).Lavish=i>4;
        }
        for(int i=0;i<3;i++){
            var split=s.Streak($"Crack {i}",Skin(-.5f,i*2.1f+.4f,1.04f),Skin(.7f,i*2.1f+.9f,1.04f),.26f,ember,.95f);
            split.StartAt=thud+.06f+.08f*i;split.FadeIn=.1f;E(split);
        }
        var heat=s.Light("Heat",nest,2.6f,ember,Surface.Corona,.7f);
        heat.StartAt=thud+.05f;heat.FadeIn=.15f;heat.Sizes.AddRange([(0,.6f),(burst-thud-.05f,1.5f)]);E(heat);
        var bed=s.Floor("Nest",W(seat)+SZ*.05f,1.9f,yolk*.5f,Surface.Stud,.4f);
        Brief(bed,0,lob+.1f);bed.FadeIn=.15f;
        Brief(s.Light("Laid",nest,2,light,Surface.Spark,.6f),0,.4f,.3f);
        // Where it will land, the landing itself and the dig it leaves.
        Brief(s.Floor("Shadow",floor+SZ*.06f,2.6f,main,Surface.Corona,.7f),lob-.05f,thud-lob+.1f,.5f);
        var crater=s.Floor("Crater",floor+SZ*.05f,3.2f,Rgb(.03f,.02f,.02f),Surface.Veil,.75f);crater.Blend=Blend.Alpha;crater.StartAt=thud;
        Brief(s.Floor("Thud",floor+SZ*.1f,3.6f,main,Surface.Wave,.85f),thud,.45f,.3f);
        Brief(s.Floor("Dig",floor+SZ*.08f,2.8f,main,Surface.Fracture,.9f),thud,burst-thud+.2f,.5f);
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.5f;
            var dust=s.Light($"Dust {i}",floor+new Vector3(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.4f),2,Rgb(.5f,.45f,.42f),Surface.Smoke,.5f);
            Brief(dust,thud+.03f*i,.8f,.5f);dust.Travel=SZ*.7f;dust.Lavish=i==1;
        }
        s.Lasts(burst+.2f);

        float size=Math.Clamp(c.Spread/3.2f,.85f,1.25f),yaw=Heading(dir);
        var blast=c.Stage(hit,landing,yaw,size);
        Fissures(blast,main,light);
        Brief(blast.Light("Burst",new(0,0,.9f),7,yolk,Surface.Starburst,1),-.02f,.4f,.35f);
        for(int i=0;i<8;i++){
            // Each shard is a slice of the shell, thrown out and left standing on edge.
            float a=i*MathF.Tau/8+.3f,far=1.25f+.45f*(i%3);
            var foot=new Vector3(far*MathF.Cos(a),far*MathF.Sin(a),.3f);
            var shard=blast.Ovoid($"Shard {i}",foot,new Vector3(MathF.Cos(a),MathF.Sin(a),.35f),1+.25f*(i%2),.2f,shell,Surface.Ivory);
            Arc(shard,new(0,0,.9f),foot,1.1f,8);
            shard.Duration=.24f+.02f*i;shard.FadeOut=.25f;
            var glow=blast.Light($"Shard glow {i}",default,.9f,ember,Surface.Spark,.8f);
            glow.Path.AddRange(shard.Path);glow.Duration=shard.Duration;glow.Lavish=i%2==1;
        }
        for(int i=0;i<6;i++){
            float a=i*2.399963f,far=1.8f+.4f*(i%3);
            var gob=blast.Add($"Yolk {i}",Shape.Sphere,default,.3f,.3f,i%2==0?ember:yolk,Surface.Plasma,default,.9f);
            Arc(gob,new(0,0,.9f),new(far*MathF.Cos(a),far*MathF.Sin(a),.12f),1.6f+.3f*(i%3),8);
            Brief(gob,.01f*i,.55f+.05f*(i%3));gob.Lavish=i>2;
        }
        foreach(int m in c.Marks){
            var foe=F72Local(landing,yaw,Places[m],size);
            Brief(blast.Light($"Scald {m}",foe+SZ,2.4f,light,Surface.Starburst,.9f),0,.28f,.3f);
            Brief(blast.Floor($"Scald ring {m}",foe+SZ*.14f,2.8f,ember,Surface.Wave,.8f),.02f,.45f,.2f).Lavish=true;
        }
        blast.Lasts(1.2f);
        var fx=Sparks(c,landing,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.4f,0,.9f,40,true);
        Quake(c,born+thud,.08f,.25f);
        return born+lob-.05f;
    }

    // ── Shell Seal · black shell vault ───────────────────────────────────────
    // Dark only. Two halves of a black glass shell rise leaning open either
    // side of the enemy line, green fire between them, and swing shut on the
    // hit. A fel-green slit opens along the seam and a wine-red seal stamps it.
    float F74ShellSeal(Casting c)
    {
        c.Tone=null;
        Color wine=Rgb(.6f,.08f,.16f),fel=Rgb(.5f,1,.3f);
        Color glass=Rgb(.07f,.06f,.1f),sheen=Rgb(.2f,.14f,.3f),wax=Rgb(.5f,.06f,.12f),lipped=Rgb(.28f,.04f,.09f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.35f),shut=hit-born;
        c.Beats(formed:born+.56f,act:hit-.16f,settle:hit+.36f,end:hit+1.3f);
        var dir=K9Dir(c);
        float yaw=Heading(dir),round=Math.Clamp(c.Spread*.9f,2,2.75f),mid=round*.6f;
        var s=c.Stage(born,c.Centre,yaw);
        Ground(s,Vector3.Zero,round*1.7f,wine,fel,false,shut+1.25f);
        var pall=s.Floor("Pall",new(0,0,.06f),round*2.6f,Rgb(.03f,.01f,.04f),Surface.Veil,.75f);pall.Blend=Blend.Alpha;pall.FadeIn=.2f;
        var rise=s.Hub("Rise",Vector3.Zero);
        F72Key(rise,-SZ*(round*1.2f),.04f);F72Key(rise,Vector3.Zero,.5f);F72Key(rise,Vector3.Zero,shut+.9f);F72Key(rise,-SZ*(round*1.7f),shut+1.25f);
        for(int side=-1;side<=1;side+=2){
            // Each half leans away from the line on a hinge along the floor and closes over it.
            var half=On(s.Hub($"Half {side}",Vector3.Zero),rise);
            half.Hinge=SY;
            half.Turn.AddRange([(0,side*56),(shut-.16f,side*56),(shut,0),(shut+.05f,side*3),(shut+.12f,0)]);
            var lens=On(s.Ovoid($"Shell {side}",new(side*.46f,0,mid),SX,round*2,.96f,glass,Surface.Plasma),half);
            lens.Segments=28;lens.UvScroll=new(.02f,.01f);
            var lip=On(s.Add($"Lip {side}",Shape.Torus,new(side*.06f,0,mid),round*2,round*2,lipped,Surface.Runestone,new(0,90,0)),half);
            lip.Thickness=.035f;lip.Segments=32;
            var fire=On(s.Ovoid($"Inner fire {side}",new(side*.2f,0,mid),SX,round*1.7f,.3f,fel,Surface.Plasma,.35f),half);
            fire.UvScroll=new(.1f,.3f);
            for(int k=0;k<2;k++)
                On(s.Ovoid($"Sheen {side}/{k}",new(side*(.93f-.2f*k),round*.45f*(k*2-1),mid+round*(.3f-.5f*k)),SX,round*.5f,.12f,sheen,Surface.Plasma),half).Lavish=k==1;
        }
        var heart=On(s.Light("Green heart",new(0,0,mid),round*1.6f,fel,Surface.Corona,.6f),rise);
        heart.EndAtDuration=true;heart.Duration=shut;heart.FadeOut=.1f;heart.FadeIn=.3f;
        // The seam runs over the top of the closed shell, in the plane between the halves.
        Vector3 Seam(float degrees)=>new(-.02f,round*1.01f*MathF.Cos(Mathf.DegToRad(degrees)),mid+round*1.01f*MathF.Sin(Mathf.DegToRad(degrees)));
        for(int i=0;i<5;i++){
            var slit=On(s.Streak($"Slit {i}",Seam(20+28*i),Seam(48+28*i),.42f,fel,.95f),rise);
            slit.StartAt=shut+.05f+.03f*i;slit.FadeIn=.08f;slit.Lavish=i%2==1;
        }
        var top=new Vector3(0,0,mid+round*1.02f);
        var stamp=On(s.Add("Seal",Shape.Cylinder,top+SZ*.1f,1.25f,.24f,wax,Surface.Plasma),rise);
        stamp.Segments=14;stamp.StartAt=shut+.24f;
        F72Key(stamp,top+SZ*3,0);F72Key(stamp,top+SZ*.1f,.1f);
        var mark=On(s.Add("Seal mark",Shape.Torus,top+SZ*.24f,.7f,.7f,fel,Surface.Plain,default,.9f),rise);
        mark.Thickness=.12f;mark.StartAt=shut+.36f;mark.FadeIn=.06f;
        for(int k=0;k<3;k++){
            float a=k*2.1f+.3f;
            var drip=On(s.Ovoid($"Wax drip {k}",top+new Vector3(.55f*MathF.Cos(a),.55f*MathF.Sin(a),-.02f),SZ,.3f,.42f,wax,Surface.Plasma),rise);
            drip.StartAt=shut+.36f;drip.Lavish=k>0;
        }
        Brief(On(s.Light("Stamp",top+SZ*.3f,3.4f,wine,Surface.Starburst,1),rise),shut+.33f,.3f,.3f);
        Brief(s.Light("Slam",new(0,0,mid),round*3,fel,Surface.Starburst,1),shut-.02f,.34f,.3f);
        Brief(s.Floor("Clang",new(0,0,.14f),round*3.2f,wine,Surface.Wave,.9f),shut,.55f,.15f);
        Brief(s.Floor("Echo",new(0,0,.16f),round*2.6f,fel,Surface.Wave,.75f),shut+.34f,.5f,.2f).Lavish=true;
        s.Lasts(shut+1.28f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up*1.6f,0,.5f,6);
        Scatter(fx,c.Pal,Up*.4f,0,.8f,30,true);
        Quake(c,born+.05f,.05f,.35f);Quake(c,hit+.34f,.05f,.15f);
        return hit-.2f;
    }
}
