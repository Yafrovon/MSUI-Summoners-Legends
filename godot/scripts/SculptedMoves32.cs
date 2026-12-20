using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The family moves of the Sun Priest (96), Farstrider (97), Spellbinder (98) and
// Spellbreaker (99): every basic, second skill and alternate signature that the
// family does not already have a cast for. Each is written in its own three
// colours and regraded by the caster's element. A move owned by one element is
// written in that element's colours and turns the regrade off.
public partial class Valley
{
    static Sculptor[] Moves32Table()=>[
        new("shelf:kind:96:0","spinning sun-coin",(v,c)=>v.F96SunCoin(c),.05f),
        new("shelf:kind:96:1:Mend","sundial",(v,c)=>v.F96NoonBlessing(c),0),
        new("shelf:kind:96:1:Purify","burning glass",(v,c)=>v.F96SunBath(c),0),
        new("kind:96:2:Renew","lectern book",(v,c)=>v.F96FirstLight(c),0),
        new("kind:96:2:Haven","eclipsed sun ring",(v,c)=>v.F96SunHalo(c),0),
        new("kind:97:0","silver broadhead",(v,c)=>v.F97Broadhead(c),.06f,CastMode.Close),
        new("kind:97:1:Rally","whistling arrow",(v,c)=>v.F97SignalArrow(c),0),
        new("shelf:kind:97:1:Volley","splitting great-arrow",(v,c)=>v.F97SplitShot(c),.09f),
        new("kind:97:1:Mark","obsidian ring-sight",(v,c)=>v.F97HunterEye(c),.07f),
        new("kind:97:2:Execute","ruby seeker arrow",(v,c)=>v.F97Heartseeker(c),.22f,CastMode.Close),
        new("shelf:kind:98:0","mirror card",(v,c)=>v.F98MirrorCard(c),.05f),
        new("kind:98:1:Strip","ward-breaker ring",(v,c)=>v.F98Disenchant(c),.08f),
        new("kind:98:2:Prison","turning labyrinth",(v,c)=>v.F98MindMaze(c),.16f),
        new("kind:98:2:Meteor","black-glass cupola",(v,c)=>v.F98GlassStorm(c),.24f),
        new("kind:99:0","twin-blade glaive",(v,c)=>v.F99WardCut(c),.06f,CastMode.Close),
        new("kind:99:1:Rally","herald's clarion",(v,c)=>v.F99Clarion(c),0),
        new("shelf:kind:99:1:Drain","siphon gauntlet",(v,c)=>v.F99ManaBurn(c),.07f),
        new("kind:99:1:Bash","bladed winged shield",(v,c)=>v.F99ShieldThrow(c),.12f),
        new("kind:99:2:Bastion","hex-plate barrier",(v,c)=>v.F99AntiMagic(c),.2f,CastMode.Close)];

    // A world point in the axes of a stage placed at an origin with a yaw and a size.
    static Vector3 F96Local(Vector3 origin,float yaw,Vector3 world,float size=1)
    {
        var flat=(world-origin).Rotated(Vector3.Up,-yaw)/size;
        return new(flat.X,-flat.Z,flat.Y);
    }
    // The caster's weapon as the cast begins, or its hand height when it has none.
    Vector3 F96Hand(Casting c)
    {
        weapons.TryGetValue(c.Who.Id,out var grip);
        return grip!=null&&IsInstanceValid(grip)&&grip.IsInsideTree()?grip.GlobalPosition:c.Source+Vector3.Up*1.3f;
    }
    // Turns a carrier so that its +Z runs along a direction.
    static Basis F96Along(Vector3 d)
    {
        var z=d.Normalized();
        var x=(Math.Abs(z.Z)<.95f?SZ:SX).Cross(z).Normalized();
        return new Basis(x,z.Cross(x),z);
    }
    // A short blessing where one ally stands: a rim on the floor, a lift of light and rising motes.
    void F96Bless(Casting c,int m,float moment,Color rim,Color glow,Color mote)
    {
        var s=c.Stage(moment,Places[m]);
        var edge=s.Floor("Rim",new(0,0,.08f),2.3f,rim,Surface.Corona,.9f);
        edge.FadeIn=.08f;edge.GrowFrom=.6f;edge.Duration=.2f;
        Brief(s.Light("Lift",new(0,0,1.1f),2.3f,glow,Surface.Starburst,.75f),0,.36f,.4f);
        Brief(s.Streak("Shaft",new(0,0,.2f),new(0,0,2.4f),.7f,glow,.55f),.02f,.45f,.5f).Lavish=true;
        for(int i=0;i<5;i++){
            float a=i*2.399963f;
            var speck=s.Light($"Mote {i}",new(.55f*MathF.Cos(a),.55f*MathF.Sin(a),.3f),.4f,mote,Surface.Spark,.95f);
            Brief(speck,.05f*i,.7f);speck.Travel=SZ*(1.5f+.2f*(i%3));speck.Lavish=i>2;
        }
        s.Lasts(.95f);
    }

    // ══ 96 · Sun Priest ══════════════════════════════════════════════════════
    // ── Sun Coin · spinning sun-coin ─────────────────────────────────────────
    // A small rayed gold disc is skimmed off the staff, skips once, flashes on
    // the target and comes to rest ringing on the floor.
    float F96SunCoin(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color gold=Rgb(.95f,.72f,.2f),azure=Rgb(.15f,.45f,.95f),rose=Rgb(.9f,.38f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.42f),flight=hit-born,settled=flight+.22f;
        c.Beats(formed:born+.1f,act:born+.14f,settle:hit+.06f,end:hit+.8f);
        var s=c.Stage(born,Vector3.Zero);
        var hand=W(F96Hand(c));
        int n=0;
        foreach(int m in c.Marks){
            var floor=W(Places[m]);
            var chest=floor+SZ*Math.Min(1.2f,bodies.GetValueOrDefault(m,1.7f)*.6f);
            var skim=hand.Lerp(floor,.58f) with{Z=floor.Z+.18f};
            var away=(floor-hand) with{Z=0};
            away=away.Length()>.1f?away.Normalized():SX;
            var rest=floor+away*.9f+SZ*.07f;
            float start=.03f*n;
            var coin=s.Hub($"Coin {m}",hand);
            coin.Path.AddRange([hand,skim,chest,rest,rest]);
            coin.PathAt.AddRange([0,flight*.58f,flight,settled,flight+.75f]);
            coin.StartAt=start;
            // It spins flat and tilted in flight, then wobbles down like a dropped coin.
            coin.Animate=(q,age)=>{
                float lean=age<settled?.5f:.5f*MathF.Exp(-8*(age-settled))*MathF.Cos((age-settled)*40);
                q.Node.Basis=new Basis(SX,lean)*new Basis(SZ,Math.Min(age,settled)*26);
            };
            Piece R(Piece p)=>On(p,coin);
            R(s.Add($"Disc {m}",Shape.Cylinder,hand,.5f,.06f,gold,Surface.Mint)).Segments=18;
            var enamel=R(s.Add($"Enamel {m}",Shape.Torus,hand+SZ*.035f,.34f,.34f,azure,Surface.Runestone));
            enamel.Thickness=.2f;enamel.Segments=14;
            R(s.Ovoid($"Boss {m}",hand+SZ*.04f,SZ,.16f,.1f,rose,Surface.Plasma));
            for(int i=0;i<8;i++){
                float a=i*MathF.Tau/8;
                var rim=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var ray=R(s.Limb($"Ray {m}/{i}",hand+rim*.22f,hand+rim*(i%2==0?.46f:.38f),.1f,gold,Surface.Mint,kind:Shape.Cone));
                ray.Segments=6;ray.Lavish=i%2==1;
            }
            R(s.Light($"Gleam {m}",hand,.9f,light,Surface.Spark,.7f));
            Brief(s.Floor($"Skip {m}",skim with{Z=floor.Z+.07f},1.3f,azure,Surface.Wave,.7f),start+flight*.58f,.3f,.3f).Lavish=true;
            Brief(s.Light($"Flash {m}",chest,2.3f,light,Surface.Starburst,.95f),start+flight-.02f,.22f,.3f);
            Brief(s.Light($"Sun mark {m}",chest,1.7f,gold,Surface.Sundial,.9f),start+flight-.02f,.3f,.5f);
            Brief(s.Floor($"Ring {m}",rest with{Z=floor.Z+.08f},1.5f,main,Surface.Wave,.85f),start+settled,.4f,.25f);
            Brief(s.Floor($"Second ring {m}",rest with{Z=floor.Z+.09f},1.1f,rose,Surface.Wave,.7f),start+settled+.12f,.4f,.25f).Lavish=true;
            n++;
        }
        s.Lasts(flight+.85f);
        return born+.02f;
    }

    // ── Noon Blessing · sundial ──────────────────────────────────────────────
    // A stone sundial rises among the party. Its gnomon swings upright and a wedge
    // of light sweeps once round the dial. Each ally it crosses keeps a gold rim.
    float F96NoonBlessing(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color stone=Rgb(.58f,.4f,.38f),shade=Rgb(.42f,.27f,.28f),gold=Rgb(.95f,.72f,.22f),azure=Rgb(.15f,.42f,.95f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.92f),noon=hit-born;
        c.Beats(formed:born+.42f,act:hit-.32f,settle:hit+.12f,end:hit+1.05f);
        var seat=K9Open(c.Centre,1.8f,new Vector3(0,0,-1));
        const float size=1.1f;
        var s=c.Stage(born,seat,0,size);
        Ground(s,Vector3.Zero,3.2f,main,light,false,noon+1);
        var rise=K9Rise(s,"Rise",Vector3.Zero,1.5f,.04f,.3f,noon+.5f,.3f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Add("Step",Shape.Cylinder,new(0,0,.08f),1.7f,.16f,shade,Surface.Masonry)).Segments=12;
        R(s.Add("Plinth",Shape.Cylinder,new(0,0,.42f),1,.56f,stone,Surface.Masonry)).Segments=10;
        R(s.Add("Table",Shape.Cylinder,new(0,0,.76f),2,.14f,stone,Surface.Carving)).Segments=24;
        var face=R(s.Add("Dial",Shape.Disc,new(0,0,.84f),1.9f,1.9f,gold,Surface.Sundial,new(90,0,0),.85f));
        face.StartAt=.3f;face.FadeIn=.2f;
        for(int i=0;i<12;i++){
            float a=i*MathF.Tau/12;
            var stud=R(s.Ovoid($"Hour {i}",new(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.85f),SZ,.12f,.1f,i%3==0?azure:gold,Surface.Plasma));
            stud.StartAt=.2f+.015f*i;stud.Lavish=i%3!=0;
        }
        // The gnomon lies along the dial as it rises and swings upright on its heel.
        var heel=new Vector3(-.35f,0,.84f);
        var arm=R(s.Hub("Gnomon",heel));
        arm.Hinge=SY;arm.Turn.AddRange([(0,78),(.32f,78),(.5f,0)]);
        On(s.Limb("Style",heel,heel+SZ*.96f,.3f,gold,Surface.Bronze,kind:Shape.Cone),arm).Segments=6;
        On(s.Limb("Brace",heel+SZ*.08f,heel+new Vector3(.5f,0,.08f),.12f,gold,Surface.Bronze),arm);
        On(s.Light("Tip",heel+SZ*.96f,.6f,light,Surface.Spark,.9f),arm);
        // The passing hour: a wedge of light out to the furthest ally and a blue shadow behind it.
        float reach=(c.Marks.Max(unit=>new Vector2(Places[unit].X-seat.X,Places[unit].Z-seat.Z).Length())+.6f)/size;
        const float sweep=.42f;
        float begin=noon-.34f;
        var hour=s.Hub("Hour",new(0,0,.9f));
        hour.StartAt=begin;hour.Hinge=SZ;hour.Turn.AddRange([(0,0),(sweep,360)]);
        Brief(On(s.Streak("Light wedge",new(0,0,.9f),new(reach,0,.2f),1.5f,light,.7f),hour),begin,sweep+.1f);
        Brief(On(s.Streak("Wedge core",new(0,0,.9f),new(reach,0,.2f),.5f,gold,.8f),hour),begin,sweep+.1f).Lavish=true;
        Brief(On(s.Streak("Shadow",new(-1,0,.88f),new(0,0,.88f),.34f,azure,.75f),hour),begin,sweep+.1f);
        Brief(s.Light("Noon",new(0,0,1.2f),4.2f,light,Surface.Starburst,.9f),noon-.03f,.34f,.3f);
        Brief(s.Floor("Hour ring",new(0,0,.12f),2*reach,main,Surface.Wave,.7f),noon-.2f,.6f,.15f).Lavish=true;
        s.Lasts(noon+.95f);
        foreach(int m in c.Marks)F96Bless(c,m,hit,gold,light,gold);
        return hit-.34f;
    }

    // ── Sun Bath · burning glass ─────────────────────────────────────────────
    // A lens in a gold ring rises on a stand upstage of the party, tilts to catch
    // a shaft of sun and sweeps its bright spot across every ally. Grime burns off.
    float F96SunBath(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color gold=Rgb(.92f,.7f,.22f),aqua=Rgb(.3f,.85f,.8f),rose=Rgb(.6f,.3f,.36f),grime=Rgb(.2f,.15f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.92f),bath=hit-born;
        c.Beats(formed:born+.5f,act:hit-.3f,settle:hit+.12f,end:hit+1.05f);
        var seat=K9Open(c.Centre+new Vector3(.4f,0,-2.3f),1.3f,new Vector3(0,0,-1));
        const float size=1.2f;
        float yaw=Heading(c.Centre-seat);
        var s=c.Stage(born,seat,yaw,size);
        Ground(s,Vector3.Zero,2.6f,main,light,false,bath+1);
        var rise=K9Rise(s,"Rise",Vector3.Zero,3,.04f,.32f,bath+.5f,.32f);
        Piece R(Piece p)=>On(p,rise);
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.5f;
            R(s.Limb($"Leg {i}",new(.7f*MathF.Cos(a),.7f*MathF.Sin(a),0),new(0,0,1.25f),.14f,rose,Surface.Bark)).StartAt=.03f*i;
        }
        R(s.Limb("Post",new(0,0,1.2f),new(0,0,1.5f),.2f,rose,Surface.Bark));
        R(s.Ovoid("Collar",new(0,0,1.5f),SZ,.3f,.2f,gold,Surface.Bronze));
        var hinge=new Vector3(0,0,2.1f);
        for(int side=-1;side<=1;side+=2){
            R(s.Limb($"Yoke {side}",new(0,0,1.5f),new(0,side*.82f,2.1f),.1f,gold,Surface.Bronze));
            R(s.Ovoid($"Pin {side}",new(0,side*.82f,2.1f),SY,.16f,.2f,rose,Surface.Plasma));
        }
        // The lens looks toward the party. It leans back to the sun, then tips down onto them.
        var tilt=R(s.Hub("Tilt",hinge));
        tilt.Hinge=SY;tilt.Turn.AddRange([(0,-20),(.42f,-20),(.62f,32)]);
        var band=On(s.Add("Ring",Shape.Torus,hinge,1.6f,1.6f,gold,Surface.Bronze,new(0,90,0)),tilt);
        band.Thickness=.09f;band.Segments=28;
        On(s.Add("Glass",Shape.Disc,hinge,1.55f,1.55f,aqua,Surface.Stud,new(0,0,90),.5f),tilt);
        On(s.Add("Sheen",Shape.Disc,hinge+SX*.03f,1.3f,1.3f,light,Surface.Iris,new(0,0,90),.35f),tilt).Lavish=true;
        var sun=R(s.Streak("Sun shaft",new(-2.2f,0,6.4f),hinge,1.2f,light,.6f));
        sun.StartAt=.5f;sun.FadeIn=.15f;
        Brief(s.Light("Catch",hinge,2.6f,light,Surface.Starburst,.9f),.6f,.3f,.3f);
        int n=c.Marks.Length,k=0;
        foreach(int m in c.Marks){
            float moment=bath-.09f*(n-1-k);
            var spot=F96Local(seat,yaw,Places[m],size);
            Brief(s.Streak($"Beam {m}",hinge,spot+SZ*.5f,.7f,light,.8f),moment-.06f,.24f,.4f);
            Brief(s.Floor($"Spot {m}",spot+SZ*.1f,2.1f,light,Surface.Corona,.9f),moment-.02f,.45f,.3f);
            Brief(s.Floor($"Heat {m}",spot+SZ*.09f,1.5f,gold,Surface.Stud,.5f),moment-.02f,.5f,.4f).Lavish=true;
            var wash=c.Stage(born+moment,Places[m]);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+k;
                var wisp=wash.Light($"Wisp {i}",new(.4f*MathF.Cos(a),.4f*MathF.Sin(a),.7f+.2f*i),.9f,grime,Surface.Smoke,.6f);
                wisp.Blend=Blend.Alpha;Brief(wisp,.03f*i,.7f,.5f);
                wisp.Travel=new Vector3(.2f*MathF.Cos(a),.2f*MathF.Sin(a),1.4f);wisp.Lavish=i>1;
            }
            Brief(wash.Light("Clean",new(0,0,1.1f),2.1f,light,Surface.Starburst,.7f),.02f,.34f,.4f);
            Brief(wash.Floor("Fresh",new(0,0,.08f),2.2f,aqua,Surface.Wave,.8f),.04f,.6f,.25f);
            wash.Lasts(.9f);
            k++;
        }
        s.Lasts(bath+.95f);
        return hit-.32f;
    }

    // ── First Light · lectern book ───────────────────────────────────────────
    // A great book on a stone lectern rises before the party. Its halves fall
    // open, three leaves turn by themselves, a sun disc rises out of the gutter
    // and its light rolls over each ally.
    float F96FirstLight(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color vellum=Rgb(.6f,.55f,.42f),gold=Rgb(.95f,.72f,.22f),crimson=Rgb(.62f,.07f,.12f),azure=Rgb(.15f,.42f,.95f),stone=Rgb(.46f,.42f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.45f),dawn=hit-born;
        c.Beats(formed:born+.82f,act:hit-.42f,settle:hit+.12f,end:hit+1.15f);
        var seat=K9Open(c.Centre+c.Facing*2.5f+new Vector3(0,0,-.8f),1.3f,new Vector3(0,0,-1));
        const float size=1.25f;
        float yaw=Heading(c.Centre-seat);
        var s=c.Stage(born,seat,yaw,size);
        Ground(s,Vector3.Zero,3,main,light,false,dawn+1.1f);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.6f,.04f,.36f,dawn+.6f,.34f);
        Piece R(Piece p)=>On(p,rise);
        R(s.Add("Foot",Shape.Cylinder,new(0,0,.1f),1.3f,.2f,stone,Surface.Masonry)).Segments=8;
        R(s.Limb("Column",new(0,0,.15f),new(0,0,1.25f),.44f,stone,Surface.Masonry)).Segments=8;
        R(s.Ovoid("Capital",new(0,0,1.25f),SZ,.7f,.3f,stone,Surface.Carving));
        // The desk slopes down toward the party. Everything on it is written flat and tilted with it.
        var desk=R(s.Hub("Desk",new(.1f,0,1.5f)));
        desk.Facing=Facing.Custom;desk.Euler=new(0,32,0);
        var gutter=desk.Origin+SZ*.1f;
        Piece D(Piece p)=>On(p,desk);
        D(s.Add("Board",Shape.Cylinder,desk.Origin,2.5f,.12f,stone,Surface.Carving)).Segments=6;
        D(s.Limb("Spine",gutter-SX*.78f,gutter+SX*.78f,.2f,crimson,Surface.Runestone));
        for(int cap=-1;cap<=1;cap+=2)D(s.Ovoid($"Cap {cap}",gutter+SX*(.8f*cap),SX,.24f,.14f,gold,Surface.Bronze));
        D(s.Limb("Ribbon",gutter+SX*.7f,gutter+new Vector3(1.25f,.12f,-.06f),.08f,azure,Surface.Plasma));
        // The book stands shut on its spine. Each half is hinged on the gutter and falls open.
        const float open=.5f,opened=.82f;
        for(int side=-1;side<=1;side+=2){
            var half=D(s.Hub($"Half {side}",gutter));
            half.Hinge=SX;half.Turn.AddRange([(0,side*4),(open,side*4),(opened,side*86)]);
            Piece H(Piece p)=>On(p,half);
            H(K9Card(s,$"Cover {side}",gutter+SY*(-.1f*side),1.6f,1.1f,crimson,Surface.Runestone,default));
            for(int j=0;j<3;j++)
                H(K9Card(s,$"Pages {side}/{j}",gutter+SY*(-(.07f-.025f*j)*side),1.46f,1,vellum,Surface.Ivory,default)).Lavish=j==1;
            for(int corner=-1;corner<=1;corner+=2)
                H(s.Ovoid($"Stud {side}/{corner}",gutter+new Vector3(.68f*corner,-.12f*side,.95f),SY,.12f,.08f,gold,Surface.Bronze)).Lavish=corner>0;
        }
        for(int i=0;i<3;i++){
            var leaf=D(K9Card(s,$"Leaf {i}",gutter,1.42f,.97f,vellum,Surface.Ivory,default));
            leaf.Hinge=SX;leaf.Turn.AddRange([(0,-82),(.24f,82)]);
            Brief(leaf,opened+.04f+.13f*i,.26f);leaf.FadeOut=.04f;
        }
        float up=opened+.3f,climb=Math.Max(.2f,dawn-up);
        var sunrise=D(s.Hub("Sunrise",gutter));
        sunrise.StartAt=up;
        sunrise.Path.AddRange([gutter-SZ*.2f,gutter+SZ*1.55f]);sunrise.PathAt.AddRange([0,climb-.06f]);
        sunrise.Sizes.AddRange([(0,.3f),(climb-.1f,1),(climb,1.5f),(climb+.3f,1)]);
        On(s.Ovoid("Sun",gutter,SZ,.8f,.8f,gold,Surface.Plasma),sunrise);
        On(s.Light("Rays",gutter,2.6f,gold,Surface.Sundial,.9f),sunrise).SpinDegreesPerSecond=40;
        On(s.Light("Halo",gutter,3.4f,light,Surface.Corona,.7f),sunrise);
        Brief(s.Light("First light",new(.1f,0,2.6f),7,light,Surface.Starburst,1),dawn-.03f,.4f,.3f);
        Brief(s.Floor("Daybreak",new(0,0,.12f),9,main,Surface.Wave,.85f),dawn,.7f,.12f);
        Brief(s.Floor("Second wave",new(0,0,.14f),7,light,Surface.Wave,.6f),dawn+.14f,.7f,.12f).Lavish=true;
        var crown=new Vector3(.9f,0,2.9f);
        foreach(int m in c.Marks)
            Brief(s.Streak($"Ray {m}",crown,F96Local(seat,yaw,Places[m],size)+SZ*.6f,.8f,light,.6f),dawn-.04f,.4f,.5f);
        s.Lasts(dawn+1.05f);
        foreach(int m in c.Marks)F96Bless(c,m,hit,gold,light,gold);
        return hit-.45f;
    }

    // ── Sun Halo · eclipsed sun ring (Dark) ──────────────────────────────────
    // A disc of black glass slides across a pale sun over the party and leaves a
    // burning ring. The ring tips flat, drops over the party as a hoop and
    // settles around it as a ward. A soft dark light mends each ally.
    float F96SunHalo(Casting c)
    {
        c.Tone=null;
        Color obsidian=Rgb(.03f,.02f,.05f),wine=Rgb(.62f,.05f,.14f),ember=Rgb(.95f,.12f,.2f),fel=Rgb(.4f,1,.3f),pale=Rgb(.8f,.74f,.62f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.5f),land=hit-born,drop=land-.42f,covered=Math.Max(.5f,drop-.28f);
        c.Beats(formed:born+covered+.05f,act:hit-.42f,settle:hit+.12f,end:hit+1.15f);
        var s=c.Stage(born,Vector3.Zero);
        var high=W(c.Centre+new Vector3(-.4f,c.Who.Enemy?3.4f:4.3f,-2.1f));
        var floor=W(c.Centre)+SZ*.2f;
        float round=c.Spread*.92f;
        var sun=s.Light("Pale sun",high,2.5f,pale,Surface.Stud,.9f);
        Brief(sun,0,drop+.15f);sun.FadeIn=.25f;sun.FadeOut=.15f;
        var haze=s.Light("Corona haze",high,4.4f,wine,Surface.Corona,.5f);
        Brief(haze,.1f,drop+.1f);haze.FadeIn=.3f;haze.FadeOut=.2f;
        var disc=s.Light("Black glass",high,2.56f,obsidian,Surface.Stud,1);
        disc.Blend=Blend.Alpha;
        disc.Path.AddRange([high+new Vector3(-2.9f,0,.5f),high]);disc.PathAt.AddRange([0,covered-.22f]);
        Brief(disc,.22f,drop-.05f);disc.FadeIn=.1f;disc.FadeOut=.15f;
        var rim=s.Light("Disc rim",high,2.7f,wine,Surface.Corona,.6f);
        rim.Path.AddRange(disc.Path);rim.PathAt.AddRange(disc.PathAt);
        Brief(rim,.22f,covered-.2f);rim.Lavish=true;
        var fire=s.Light("Burning ring",high,3.1f,ember,Surface.Corona,1);
        Brief(fire,covered-.04f,drop-covered+.1f);fire.FadeIn=.08f;fire.FadeOut=.08f;
        Brief(s.Light("Diamond",high+new Vector3(.95f,0,.85f),1.6f,fel,Surface.Starburst,1),covered-.02f,.34f,.3f);
        Brief(s.Light("Totality",high,5.2f,wine,Surface.Starburst,.7f),covered-.02f,.3f,.4f).Lavish=true;
        // The hoop starts as the ring seen face on, tips flat as it falls and widens to take in the party.
        var hoop=s.Hub("Hoop",high);
        hoop.StartAt=drop;
        hoop.Path.AddRange([high,floor,floor]);hoop.PathAt.AddRange([0,.4f,.42f]);
        hoop.Hinge=SX;hoop.Turn.AddRange([(0,78),(.36f,0)]);
        hoop.Sizes.AddRange([(0,1.4f/round),(.4f,1)]);
        var band=On(s.Add("Ring of fire",Shape.Torus,high,2*round,2*round,ember,Surface.Plasma),hoop);
        band.Thickness=.05f;band.Segments=44;
        var flare=On(s.Add("Fel edge",Shape.Torus,high,2*round+.12f,2*round+.12f,fel,Surface.Plain,default,.5f),hoop);
        flare.Thickness=.06f;flare.Segments=44;
        var ward=s.Floor("Ward",floor-SZ*.1f,2.15f*round,wine,Surface.Corona,.75f);
        ward.StartAt=drop+.4f;ward.FadeIn=.1f;
        var dusk=s.Floor("Dusk",floor-SZ*.13f,2.1f*round,Rgb(.05f,.01f,.06f),Surface.Stud,.45f);
        dusk.Blend=Blend.Alpha;dusk.StartAt=drop+.38f;dusk.FadeIn=.15f;
        Brief(s.Floor("Settle",floor-SZ*.08f,2.5f*round,fel,Surface.Wave,.8f),drop+.4f,.55f,.6f);
        Brief(s.Light("Hush",floor+SZ,2.2f*round,wine,Surface.Smoke,.35f),drop+.4f,.9f,.7f).Lavish=true;
        s.Lasts(land+1.05f);
        foreach(int m in c.Marks)F96Bless(c,m,hit,wine,Rgb(.5f,.1f,.45f),fel);
        return hit-.45f;
    }

    // ══ 97 · Farstrider ══════════════════════════════════════════════════════
    // ── Broadhead · silver broadhead ─────────────────────────────────────────
    // The strider closes and drives an arrow by hand. A silver arrowhead the size
    // of a shield punches through the target and out the far side.
    float F97Broadhead(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color silver=Rgb(.52f,.6f,.76f),leaf=Rgb(.24f,.5f,.2f),crimson=Rgb(.75f,.1f,.14f);
        float hit=c.Contact;
        foreach(int m in c.Marks){
            float chest=Math.Min(1.25f,bodies.GetValueOrDefault(m,1.7f)*.6f);
            var s=c.Stage(hit-.1f,Places[m],Heading(c.Line));
            s.Floor("Scuff",new(.3f,0,.05f),2.2f,Rgb(.03f,.03f,.04f),Surface.Veil,.55f).Blend=Blend.Alpha;
            var nock=new Vector3(-1.3f,0,chest);
            var arrow=s.Hub("Arrow",nock);
            arrow.Path.AddRange([nock,new(-.15f,0,chest),new(1.9f,0,chest+.05f)]);
            arrow.PathAt.AddRange([0,.1f,.32f]);
            Piece R(Piece p){On(p,arrow);p.EndAtDuration=true;p.Duration=.4f;p.FadeOut=.1f;return p;}
            R(s.Add("Blade",Shape.FacetedBlade,nock+SX*.65f,1,1.3f,silver,Surface.Runestone,new(0,90,0)));
            R(s.Add("Cross blade",Shape.FacetedBlade,nock+SX*.6f,.7f,1.2f,silver*.85f,Surface.Runestone,new(90,0,90)));
            R(s.Limb("Socket",nock-SX*.1f,nock+SX*.25f,.26f,leaf,Surface.Runestone));
            R(s.Limb("Shaft",nock-SX*1.5f,nock,.12f,leaf,Surface.Bark));
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.5f;
                var fin=new Vector3(0,MathF.Cos(a),MathF.Sin(a));
                R(s.Limb($"Fletch {i}",nock-SX*1.2f+fin*.05f,nock-SX*1.55f+fin*.3f,.16f,crimson,Surface.Plasma,kind:Shape.Cone)).Lavish=i==2;
            }
            R(s.Streak("Wake",nock-SX*2.6f,nock+SX*.3f,.8f,light,.7f));
            R(s.Light("Edge light",nock+SX*1.2f,.8f,light,Surface.Spark,.9f));
            Brief(s.Light("Punch",new(-.1f,0,chest),2.4f,light,Surface.Starburst,.95f),.08f,.22f,.3f);
            Brief(s.Add("Exit ring",Shape.Disc,new(.55f,0,chest),1.3f,1.3f,main,Surface.Wave,new(0,0,90),.85f),.14f,.3f,.3f);
            Brief(s.Floor("Rush",new(.4f,0,.08f),2.6f,main,Surface.Wave,.7f),.1f,.4f,.3f).Lavish=true;
            for(int i=0;i<4;i++){
                float a=i*1.7f+.4f;
                var chip=s.Add($"Splinter {i}",Shape.FacetedBlade,default,.12f,.4f,i%2==0?silver:crimson,Surface.Runestone,new(i*40,30,i*70));
                Arc(chip,new(.3f,0,chest),new(1.2f+.3f*MathF.Cos(a),.9f*MathF.Sin(a),.1f),.7f,8);
                Brief(chip,.13f+.01f*i,.42f);chip.SwingDegrees=300;chip.Lavish=i>1;
            }
            s.Lasts(.65f);
        }
        return hit;
    }

    // ── Signal Arrow · whistling arrow ───────────────────────────────────────
    // An arrow with a carved bone whistle for a head arcs high over the party and
    // leaves three widening rings of sound. They settle on the allies as a bright
    // edge and the arrow plants upstage of them.
    float F97SignalArrow(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color bone=Rgb(.6f,.56f,.44f),leaf=Rgb(.24f,.5f,.2f),gold=Rgb(.92f,.7f,.2f),dark=Rgb(.2f,.16f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.78f),landed=hit-born;
        const float flight=.6f;
        c.Beats(formed:born+.3f,act:born+.36f,settle:hit+.1f,end:hit+1.05f);
        var s=c.Stage(born,Vector3.Zero);
        var nock=W(c.Source+Vector3.Up*1.5f);
        var planted=W(K9Open(c.Centre+new Vector3(.3f,0,-2.5f),1.2f,new Vector3(0,0,-1)))+SZ*.25f;
        var arrow=s.Hub("Arrow",nock);
        Arc(arrow,nock,planted,3.4f,12);
        for(int k=0;k<=12;k++)arrow.PathAt.Add(flight*k/12f);
        var course=arrow.Path.ToArray();
        // The point follows the flight. Once planted the shaft quivers and stills.
        arrow.Animate=(q,age)=>{
            int leg=(int)(Math.Clamp(age/flight,0,.999f)*12);
            var along=F96Along(course[leg+1]-course[leg]);
            if(age>flight)along*=new Basis(SX,.07f*MathF.Exp(-6*(age-flight))*MathF.Sin((age-flight)*55));
            q.Node.Basis=along;
        };
        Piece R(Piece p)=>On(p,arrow);
        R(s.Ovoid("Whistle",nock,SZ,.3f,.46f,bone,Surface.Ivory));
        R(s.Limb("Tip",nock+SZ*.2f,nock+SZ*.5f,.16f,bone,Surface.Ivory,kind:Shape.Cone));
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3;
            R(s.Ovoid($"Hole {i}",nock+new Vector3(.13f*MathF.Cos(a),.13f*MathF.Sin(a),.02f),SZ,.09f,.14f,dark,Surface.Runestone)).Lavish=i>0;
            var fin=new Vector3(MathF.Cos(a+.5f),MathF.Sin(a+.5f),0);
            R(s.Limb($"Fletch {i}",nock-SZ*1.25f+fin*.04f,nock-SZ*1.6f+fin*.28f,.15f,gold,Surface.Plasma,kind:Shape.Cone));
        }
        R(s.Limb("Shaft",nock-SZ*1.6f,nock-SZ*.15f,.08f,leaf,Surface.Bark));
        R(s.Limb("Binding",nock-SZ*.34f,nock-SZ*.18f,.12f,gold,Surface.Bronze)).Lavish=true;
        var heart=W(c.Centre)+SZ*.4f;
        for(int k=0;k<3;k++){
            int step=3+3*k;
            var spot=course[step];
            float sung=flight*step/12f;
            var ring=s.Add($"Note {k}",Shape.Torus,spot,1,1,k==1?light:main,Surface.Plain,Aim(course[step+1]-course[step-1]),.55f);
            ring.Thickness=.06f;ring.Segments=28;
            Brief(ring,sung,landed-sung+.08f,.5f);
            ring.GrowTo=3+.5f*k;ring.Travel=(heart-spot)*.75f;ring.FadeOut=.2f;
        }
        Brief(s.Floor("Thud",planted with{Z=planted.Z-.17f},1.6f,main,Surface.Wave,.7f),flight,.4f,.3f);
        var dust=s.Light("Dust",planted+SZ*.1f,1.3f,Rgb(.5f,.46f,.4f),Surface.Smoke,.45f);
        Brief(dust,flight,.6f,.5f);dust.Travel=SZ*.5f;dust.Lavish=true;
        Brief(s.Light("Whistle note",heart+SZ*1.2f,2.4f*c.Spread,light,Surface.Corona,.45f),landed-.05f,.5f,.5f).Lavish=true;
        s.Lasts(landed+1);
        int n=0;
        foreach(int m in c.Marks){
            var ally=c.Stage(hit+.04f*(n++%3),Places[m]);
            var edge=ally.Floor("Bright edge",new(0,0,.08f),2.4f,light,Surface.Corona,.9f);
            edge.FadeIn=.08f;edge.GrowFrom=1.5f;edge.Duration=.25f;
            Brief(ally.Light("Keen",new(0,0,1.2f),2.2f,light,Surface.Starburst,.75f),0,.34f,.4f);
            for(int side=-1;side<=1;side+=2)
                Brief(ally.Streak($"Chevron {side}",new(0,side*.6f,1.5f),new(0,0,2.1f),.3f,gold,.85f),.03f,.5f,.6f).Lavish=side>0;
            ally.Lasts(.9f);
        }
        return born+.02f;
    }

    // ── Split Shot · splitting great-arrow ───────────────────────────────────
    // One arrow as long as a tree is loosed over the field. In flight it opens
    // into one shaft for each foe and they land together. A second follows.
    float F97SplitShot(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ash=Rgb(.55f,.45f,.3f),forest=Rgb(.14f,.4f,.2f),crimson=Rgb(.75f,.1f,.14f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.7f),land=hit-born;
        c.Beats(formed:born+.14f,act:hit-.3f,settle:hit+.26f,end:hit+1.05f);
        var dir=K9Dir(c);
        var s=c.Stage(born,Vector3.Zero);
        var nock=W(c.Source+dir*.7f+Vector3.Up*1.7f);
        var apex=W(c.Source.Lerp(c.Centre,.55f)+Vector3.Up*(c.Who.Enemy?3.6f:3.1f));
        // An arrow written along +Z with its point at the carrier.
        void Arrow(Piece hub,string id,float length,float girth,bool plain)
        {
            var tip=hub.Origin;
            Piece R(Piece p)=>On(p,hub);
            R(s.Limb($"Shaft {id}",tip-SZ*length,tip-SZ*(.3f*girth),.09f*girth,ash,Surface.Bark));
            R(s.Limb($"Head {id}",tip-SZ*(.42f*girth),tip,.26f*girth,forest,Surface.Runestone,kind:Shape.Cone)).Segments=6;
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.4f;
                var fin=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var vane=R(s.Limb($"Fletch {id}/{i}",tip-SZ*(length-.5f*girth)+fin*.04f,tip-SZ*length+fin*(.26f*girth),.14f*girth,crimson,Surface.Plasma,kind:Shape.Cone));
                vane.Lavish=plain&&i>0;
            }
            if(plain)return;
            for(int j=0;j<2;j++)
                R(s.Ovoid($"Band {id}/{j}",tip-SZ*(length*(.3f+.3f*j)),SZ,.16f*girth,.14f,forest,Surface.Runestone));
        }
        for(int volley=0;volley<2;volley++){
            float loose=Math.Max(0,land-.62f)+.22f*volley,split=land-.3f+.22f*volley,down=land+.22f*volley;
            var great=s.Hub($"Great arrow {volley}",nock);
            great.Facing=Facing.Custom;great.Euler=Aim(apex-nock);
            great.Path.AddRange([nock,apex]);great.PathAt.AddRange([0,split-loose]);
            great.StartAt=loose;great.Duration=split-loose+.02f;great.EndAtDuration=true;great.GrowFrom=.5f;
            Arrow(great,$"g{volley}",4.2f,2.2f,false);
            Brief(s.Light($"Split {volley}",apex,2.6f,light,Surface.Starburst,.9f),split-.03f,.24f,.3f);
            int n=0;
            foreach(int m in c.Marks){
                var foot=W(Places[m]);
                var stuck=foot+SZ*.45f+new Vector3(.12f,.1f,0)*(volley*2-1);
                float lag=.02f*(n%3);
                var shaft=s.Hub($"Shaft {volley}/{m}",apex);
                shaft.Facing=Facing.Custom;shaft.Euler=Aim(stuck-apex);
                shaft.Path.AddRange([apex,stuck,stuck]);shaft.PathAt.AddRange([0,down-split+lag,down-split+lag+.34f]);
                shaft.StartAt=split;shaft.Duration=down-split+lag+.34f;shaft.EndAtDuration=true;
                Arrow(shaft,$"{volley}/{m}",2.1f,1,true);
                Brief(s.Streak($"Fan {volley}/{m}",apex,apex.Lerp(stuck,.5f),.3f,light,.5f),split,.2f,.5f).Lavish=true;
                Brief(s.Light($"Strike {volley}/{m}",foot+SZ*.9f,2.1f-.3f*volley,light,Surface.Starburst,.9f),down+lag-.02f,.22f,.3f);
                Brief(s.Floor($"Ring {volley}/{m}",foot+SZ*.1f,2.4f,main,Surface.Wave,.8f),down+lag,.4f,.2f).Lavish=volley==1;
                n++;
            }
        }
        Brief(s.Floor("Field",W(c.Centre)+SZ*.07f,2.2f*c.Spread,main,Surface.Wave,.6f),land,.5f,.3f).Lavish=true;
        s.Lasts(land+.82f);
        Quake(c,hit+.22f,.05f,.15f);
        return born+.04f;
    }

    // ── Hunter Eye · obsidian ring-sight (Dark) ──────────────────────────────
    // A ring-sight of black glass on a staff plants itself beside the strider.
    // Its iris closes to a point and a fel-green crosshair lands under each foe
    // inside a wine-red ring that tightens.
    float F97HunterEye(Casting c)
    {
        c.Tone=null;
        Color obsidian=Rgb(.06f,.05f,.09f),glass=Rgb(.1f,.08f,.16f),wine=Rgb(.6f,.05f,.14f),fel=Rgb(.4f,1,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.88f),locked=hit-born;
        c.Beats(formed:born+.4f,act:hit-.3f,settle:hit+.1f,end:hit+1.05f);
        var dir=K9Dir(c);
        var seat=K9Open(c.Source+dir*1.3f+new Vector3(0,0,-1.2f),1,new Vector3(0,0,-1));
        const float size=1.15f;
        float yaw=Heading(c.Centre-seat);
        var s=c.Stage(born,seat,yaw,size);
        s.Floor("Shade",new(0,0,.05f),2.2f,Rgb(.02f,.01f,.03f),Surface.Veil,.7f).Blend=Blend.Alpha;
        Brief(s.Floor("Planted",new(0,0,.09f),2.4f,wine,Surface.Fracture,.8f),.16f,.7f);
        Brief(s.Floor("Thud",new(0,0,.1f),2.8f,wine,Surface.Wave,.7f),.16f,.4f,.3f).Lavish=true;
        var plant=s.Hub("Plant",default);
        plant.Path.AddRange([SZ*2.4f,Vector3.Zero,-SZ*.14f,Vector3.Zero,Vector3.Zero,-SZ*3.2f]);
        plant.PathAt.AddRange([0,.16f,.2f,.27f,locked+.55f,locked+.85f]);
        Piece R(Piece p)=>On(p,plant);
        R(s.Limb("Spike",new(0,0,.25f),new(0,0,-.45f),.16f,obsidian,Surface.Runestone,kind:Shape.Cone));
        R(s.Limb("Staff",new(0,0,.2f),new(0,0,1.55f),.12f,obsidian,Surface.Runestone));
        R(s.Ovoid("Knuckle",new(0,0,1.55f),SZ,.24f,.2f,wine,Surface.Plasma));
        var eye=new Vector3(0,0,2.25f);
        var hoop=R(s.Add("Sight ring",Shape.Torus,eye,1.4f,1.4f,obsidian,Surface.Runestone,new(0,90,0)));
        hoop.Thickness=.1f;hoop.Segments=28;
        var inner=R(s.Add("Reticle ring",Shape.Torus,eye,1.12f,1.12f,wine,Surface.Plasma,new(0,90,0)));
        inner.Thickness=.05f;inner.Segments=24;
        R(s.Add("Black glass",Shape.Disc,eye,1.1f,1.1f,glass,Surface.Stud,new(0,0,90)));
        // Six leaves lie round the rim and swing inward together, as a shutter does.
        float close=locked-.36f,closed=locked-.14f;
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            var radial=new Vector3(0,MathF.Cos(a),MathF.Sin(a));
            var tangent=new Vector3(0,-MathF.Sin(a),MathF.Cos(a));
            var leaf=R(s.Limb($"Iris {i}",eye+radial*.54f,eye+radial*.54f+tangent*.56f,.34f,obsidian*1.6f,Surface.Plasma,kind:Shape.Cone));
            leaf.Segments=6;leaf.StartAt=.3f+.02f*i;
            leaf.Hinge=SX;leaf.Turn.AddRange([(0,8),(close-leaf.StartAt,8),(closed-leaf.StartAt,66)]);
        }
        R(s.Light("Pupil",eye,.7f,fel,Surface.Spark,1)).StartAt=closed;
        Brief(s.Light("Lock",eye,2.6f,fel,Surface.Starburst,.9f),closed-.02f,.3f,.3f);
        int n=0;
        foreach(int m in c.Marks){
            var foe=F96Local(seat,yaw,Places[m],size);
            Brief(s.Streak($"Sight line {m}",eye,foe+SZ*.3f,.14f,fel,.8f),closed+.02f*n,.3f,.6f).Lavish=n>1;
            var mark=c.Stage(hit-.14f,Places[m]);
            mark.Floor("Shadow",new(0,0,.05f),2.6f,Rgb(.03f,.01f,.03f),Surface.Veil,.65f).Blend=Blend.Alpha;
            for(int axis=0;axis<2;axis++){
                var arm=axis==0?SX:SY;
                var hair=mark.Streak($"Crosshair {axis}",-arm*1.15f+SZ*.1f,arm*1.15f+SZ*.1f,.16f,fel,.95f,Surface.Plain);
                hair.FadeIn=.06f;hair.StartAt=.1f;
            }
            var tight=mark.Floor("Reticle",new(0,0,.09f),2.3f,wine,Surface.Corona,.95f);
            tight.GrowFrom=1.9f;tight.Duration=.3f;tight.FadeIn=.08f;
            Brief(mark.Floor("Outer reticle",new(0,0,.08f),3,wine,Surface.Sundial,.7f),0,.9f,1.6f).Lavish=true;
            Brief(mark.Light("Marked",new(0,0,1),2,fel,Surface.Starburst,.85f),.12f,.26f,.3f);
            Brief(mark.Light("Dot",new(0,0,.2f),.5f,fel,Surface.Spark,1),.1f,.85f);
            mark.Lasts(1);
            n++;
        }
        s.Lasts(locked+.9f);
        return hit-.32f;
    }

    // ── Heartseeker · ruby seeker arrow ──────────────────────────────────────
    // The strider sprints in. A ruby-headed arrow as long as a lance forms high
    // over the target and is shot straight down through it, and stands quivering
    // in a cracked floor.
    float F97Heartseeker(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color ruby=Rgb(.8f,.05f,.14f),haft=Rgb(.6f,.14f,.2f),gold=Rgb(.92f,.7f,.2f);
        float hit=c.Contact;
        const float lead=.55f,shot=.47f;
        foreach(int m in c.Marks){
            var s=c.Stage(hit-lead,Places[m],Heading(c.Line));
            Brief(s.Floor("Heart mark",new(0,0,.08f),2.2f,ruby,Surface.Corona,.9f),0,lead+.15f,2);
            // A lance held upright over an enemy passes the top edge, and a thin one is a sliver. This one is
            // thick, 3.8 long and leans 38 degrees to the open side of the line, clear of the strider. Its parts
            // are placed where they stand, tip first along the lean, so the frame fit sees its true height.
            var axis=new Vector3(0,-.616f,.788f);
            var foot=new Vector3(0,.3f,0);
            var drawn=foot+axis*1.5f;
            var buried=foot-axis*.5f;
            Vector3 P(float along)=>drawn+axis*along;
            var arrow=s.Hub("Arrow",drawn);
            arrow.Path.AddRange([drawn,drawn,buried,buried]);arrow.PathAt.AddRange([0,shot,lead,lead+1]);
            arrow.GrowFrom=.2f;arrow.Duration=.26f;
            arrow.Animate=(q,age)=>{
                if(age>lead)q.Node.Basis*=new Basis(SX,.06f*MathF.Exp(-5*(age-lead))*MathF.Sin((age-lead)*60));
            };
            Piece R(Piece p)=>On(p,arrow);
            // Two crossed blades, points down the lean, so the head shows a broad face from any side.
            R(s.Add("Ruby",Shape.FacetedBlade,P(.75f),1,1.5f,ruby,Surface.Plasma,Aim(-axis)));
            R(s.Add("Ruby cross",Shape.FacetedBlade,P(.75f),1,1.5f,ruby*.8f,Surface.Plasma,new(180,-38,90)));
            R(s.Limb("Collar",P(1.4f),P(1.85f),.44f,gold,Surface.Bronze));
            R(s.Limb("Shaft",P(1.5f),P(3.7f),.24f,haft,Surface.Runestone));
            var span=new Vector3(0,.788f,.616f);
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.3f;
                var fin=SX*MathF.Cos(a)+span*MathF.Sin(a);
                R(s.Limb($"Fletch {i}",P(2.9f)+fin*.08f,P(3.8f)+fin*.6f,.34f,gold,Surface.Plasma,kind:Shape.Cone));
            }
            R(s.Light("Ruby light",P(.75f),2,ruby,Surface.Spark,.7f));
            // The bow string is a thin gold line. As a wide pale card it was the white bar seen on film.
            Brief(s.Light("Forming",P(.75f),2.2f,ruby,Surface.Corona,.35f),0,shot,.4f);
            Brief(s.Streak("String",P(3.8f)-SX*1.1f,P(3.8f)+SX*1.1f,.09f,gold,.5f),.08f,shot-.06f).Lavish=true;
            Brief(s.Streak("Flight",P(3.8f),foot+axis*.5f,1.1f,light,.85f),shot,.26f,.4f);
            Brief(s.Light("Struck",new(0,0,.9f),3.4f,light,Surface.Starburst,1),lead-.02f,.3f,.3f);
            Brief(s.Floor("Shock",new(0,0,.14f),4.2f,main,Surface.Wave,.9f),lead,.5f,.15f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+.2f;
                var shard=s.Add($"Ruby shard {i}",Shape.FacetedBlade,default,.14f,.42f,ruby,Surface.Plasma,new(i*50,30,i*70));
                Arc(shard,new(0,0,.5f),new(1.5f*MathF.Cos(a),1.5f*MathF.Sin(a),.1f),1+.3f*(i%3),8);
                Brief(shard,lead+.01f*i,.5f);shard.SwingDegrees=320;shard.Lavish=i>2;
            }
            s.Lasts(lead+1.05f);
            var ground=c.Stage(hit,Places[m],Heading(c.Line),.5f);
            Fissures(ground,main,light);
            ground.Lasts(1.2f);
        }
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.45f,5);
        Scatter(fx,c.Pal,Up*.3f,0,.8f,30,true);
        return hit;
    }

    // ══ 98 · Spellbinder ═════════════════════════════════════════════════════
    // ── Mirror Card · mirror card ────────────────────────────────────────────
    // A mirror-backed card is flicked spinning flat. It flashes the target's
    // reflection, cuts it and shatters into glints.
    float F98MirrorCard(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color violet=Rgb(.42f,.16f,.72f),cyan=Rgb(.3f,.82f,.9f),amber=Rgb(.95f,.6f,.15f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.36f),flight=hit-born;
        c.Beats(formed:born+.08f,act:born+.12f,settle:hit+.06f,end:hit+.75f);
        var s=c.Stage(born,Vector3.Zero);
        var hand=W(F96Hand(c));
        foreach(int m in c.Marks){
            float tall=bodies.GetValueOrDefault(m,1.7f);
            var chest=W(Places[m])+SZ*Math.Min(1.25f,tall*.6f);
            var card=s.Hub($"Card {m}",hand);
            card.Path.AddRange([hand,hand.Lerp(chest,.5f)+SZ*.25f,chest]);card.PathAt.AddRange([0,flight*.5f,flight]);
            card.Duration=flight+.02f;card.EndAtDuration=true;
            card.Animate=(q,age)=>q.Node.Basis=new Basis(SX,.4f)*new Basis(SZ,age*30);
            Piece R(Piece p)=>On(p,card);
            R(s.Add($"Edge {m}",Shape.Rect,hand-SZ*.012f,.62f,.86f,amber,Surface.Runestone,new(90,0,0)));
            R(s.Add($"Back {m}",Shape.Rect,hand,.54f,.78f,violet,Surface.Runestone,new(90,0,0)));
            R(s.Add($"Glass {m}",Shape.Rect,hand+SZ*.012f,.5f,.74f,cyan,Surface.Ivory,new(90,0,0)));
            R(s.Light($"Glint {m}",hand,.8f,light,Surface.Spark,.8f));
            var trail=s.Light($"Flick {m}",hand,1.1f,main,Surface.Corona,.5f);
            trail.Path.AddRange(card.Path);trail.PathAt.AddRange(card.PathAt);
            Brief(trail,0,flight);trail.Lavish=true;
            Brief(s.Light($"Reflection {m}",chest,Math.Max(1.6f,tall*1.1f),cyan,Surface.Folio,.55f),flight-.06f,.2f,.8f);
            Brief(s.Light($"Flash {m}",chest,2.2f,light,Surface.Starburst,.95f),flight-.02f,.2f,.3f);
            Brief(s.Streak($"Cut {m}",chest+new Vector3(0,-.7f,.6f),chest+new Vector3(0,.7f,-.6f),.5f,amber,.9f),flight,.22f,.4f);
            for(int i=0;i<7;i++){
                float a=i*2.399963f,far=.7f+.2f*(i%3);
                var shard=s.Add($"Shard {m}/{i}",Shape.FacetedBlade,default,.12f,.34f,i%3==0?amber:cyan,Surface.Plasma,new(i*47,35,i*80));
                Arc(shard,chest,chest+new Vector3(far*MathF.Cos(a),far*MathF.Sin(a),-.5f),.6f+.2f*(i%2),8);
                Brief(shard,flight+.01f*i,.42f);shard.SwingDegrees=360;shard.Lavish=i>3;
                if(i%2!=0)continue;
                var glint=s.Light($"Shard glint {m}/{i}",chest,.5f,light,Surface.Starburst,.9f);
                glint.Path.AddRange(shard.Path);Brief(glint,shard.StartAt,shard.Duration);
                glint.FlashEvery=.1f;glint.FlashOn=.05f;glint.Lavish=true;
            }
        }
        s.Lasts(flight+.6f);
        return born+.02f;
    }

    // ── Disenchant · ward-breaker ring ───────────────────────────────────────
    // A great inscribed ring of two hinged halves stands upright around the target
    // and turns. It snaps at the crown and the halves fall apart on the hinge at
    // its feet, carrying the target's wards away with them.
    float F98Disenchant(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color silver=Rgb(.5f,.6f,.8f),violet=Rgb(.6f,.3f,1),amber=Rgb(.95f,.6f,.15f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.86f),snap=hit-born;
        c.Beats(formed:born+.3f,act:hit-.16f,settle:hit+.12f,end:hit+.85f);
        const float round=1.3f;
        foreach(int m in c.Marks){
            float girth=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)/1.7f,1,1.5f);
            var s=c.Stage(born,Places[m],Heading(c.Line),girth);
            var circle=s.Floor("Circle",new(0,0,.07f),3.2f,violet,Surface.Sundial,.8f);
            circle.FadeIn=.15f;circle.SpinDegreesPerSecond=-50;
            s.Floor("Shade",new(0,0,.05f),3,Rgb(.02f,.02f,.05f),Surface.Veil,.55f).Blend=Blend.Alpha;
            var spin=s.Hub("Spin",default);
            spin.Hinge=SZ;spin.Turn.AddRange([(0,-180),(.1f,-180),(snap-.04f,360)]);
            spin.GrowFrom=.25f;spin.Duration=.26f;
            On(s.Ovoid("Hinge",new(0,0,.08f),SX,.34f,.3f,amber,Surface.Bronze),spin);
            On(s.Limb("Hinge pin",new(-.22f,0,.08f),new(.22f,0,.08f),.14f,amber,Surface.Bronze),spin).Lavish=true;
            for(int side=-1;side<=1;side+=2){
                var half=On(s.Hub($"Half {side}",default),spin);
                half.Hinge=SX;half.Turn.AddRange([(0,0),(snap,0),(snap+.07f,-side*30),(snap+.3f,-side*78)]);
                Piece H(Piece p)=>On(p,half);
                Vector3 On2(float phi)=>new(0,side*round*MathF.Sin(phi),round-round*MathF.Cos(phi));
                for(int j=0;j<8;j++){
                    float a=MathF.PI*j/8,b=MathF.PI*(j+1)/8;
                    H(s.Limb($"Arc {side}/{j}",On2(a),On2(b),.17f,silver,Surface.Runestone)).StartAt=.02f*j;
                    var script=H(s.Limb($"Script {side}/{j}",On2(a),On2(b),.23f,violet,Surface.Plasma,.4f));
                    script.StartAt=.02f*j+.1f;script.Lavish=j%2==1;
                    if(j%2==0)H(s.Ovoid($"Knot {side}/{j}",On2(b),SX,.24f,.24f,silver,Surface.Runestone)).StartAt=.02f*j;
                }
                // The wards ride the halves, so they leave the target when the ring parts.
                var ward=H(s.Light($"Ward {side}",new(0,side*.55f,1.25f),1.5f,amber,Surface.ThunderSigil,.85f));
                ward.StartAt=.3f;ward.FadeIn=.15f;
                var plate=H(s.Add($"Ward plate {side}",Shape.Disc,new(-.5f,side*.5f,1.2f),1.1f,1.1f,light,Surface.Stud,new(0,0,90),.3f));
                plate.StartAt=.3f;plate.FadeIn=.15f;plate.Lavish=true;
            }
            Brief(s.Light("Snap",new(0,0,2*round),3,light,Surface.Starburst,1),snap-.02f,.28f,.3f);
            Brief(s.Streak("Break",new(0,0,2*round+.3f),new(0,0,.2f),.5f,light,.9f),snap,.22f,.4f);
            Brief(s.Floor("Unbound",new(0,0,.1f),3.8f,main,Surface.Wave,.85f),snap,.5f,.2f);
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+.3f;
                var rune=s.Light($"Loose rune {i}",new(.3f*MathF.Cos(a),.3f*MathF.Sin(a),1.2f),.6f,i%2==0?violet:amber,Surface.Spark,.95f);
                Brief(rune,snap+.02f*i,.6f);rune.Travel=new Vector3(1.6f*MathF.Cos(a),1.6f*MathF.Sin(a),.9f);rune.Lavish=i>2;
            }
            s.Lasts(snap+.62f);
        }
        return hit-.3f;
    }

    // ── Mind Maze · turning labyrinth ────────────────────────────────────────
    // Low glass walls rise in three broken circles around the enemy. The circles
    // turn against each other, the gaps close, and a light runs the corridors and
    // bursts at each foe.
    float F98MindMaze(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color cyan=Rgb(.3f,.78f,.88f),deep=Rgb(.14f,.42f,.6f),violet=Rgb(.62f,.3f,1),amber=Rgb(.95f,.6f,.15f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),burst=hit-born,shut=burst-.42f;
        c.Beats(formed:born+.46f,act:hit-.36f,settle:hit+.12f,end:hit+1.2f);
        float size=Math.Clamp(c.Spread/3,1,1.45f);
        var s=c.Stage(born,c.Centre,0,size);
        Ground(s,Vector3.Zero,6.4f,main,light,false,burst+1.1f);
        var lines=s.Floor("Floor lines",new(0,0,.1f),8,amber,Surface.Web,.7f);
        lines.FadeIn=.25f;lines.SpinDegreesPerSecond=12;
        for(int k=0;k<3;k++){
            float radius=1.3f+1.05f*k;
            int count=8+3*k;
            var ring=s.Hub($"Ring {k}",default);
            ring.Path.AddRange([-SZ*.75f,Vector3.Zero,Vector3.Zero,-SZ*.85f]);
            ring.PathAt.AddRange([.04f*k,.3f+.04f*k,burst+.5f,burst+.82f]);
            float swing=(k%2==0?1:-1)*(100+25*k);
            ring.Hinge=SZ;ring.Turn.AddRange([(0,0),(.42f,0),(shut-.06f,swing)]);
            Vector3 Rim(int i)=>new(radius*MathF.Cos(i*MathF.Tau/count),radius*MathF.Sin(i*MathF.Tau/count),.3f);
            for(int i=0;i<count;i++){
                bool gap=i%(count/2)==1;
                var wall=On(s.Limb($"Wall {k}/{i}",Rim(i),Rim(i+1),.34f,i%2==0?cyan:deep,Surface.Plasma),ring);
                var glow=On(s.Streak($"Glass edge {k}/{i}",Rim(i)+SZ*.24f,Rim(i+1)+SZ*.24f,.2f,violet,.7f,Surface.Plain),ring);
                glow.Lavish=i%2==1;
                if(!gap)continue;
                // A gap stays open until the rings lock, then its wall comes up.
                Sculpt.Arrive(wall,-SZ*.8f,shut,.14f);
                glow.StartAt=shut+.1f;
            }
        }
        for(int lap=0;lap<2;lap++){
            float lane=1.82f+1.05f*lap;
            var runner=s.Light($"Runner {lap}",new(lane,0,.5f),1,violet,Surface.Spark,1);
            for(int i=0;i<=20;i++){
                float a=(lap==0?1:-1)*i*MathF.Tau/20+lap*2;
                runner.Path.Add(new(lane*MathF.Cos(a),lane*MathF.Sin(a),.5f));
            }
            Brief(runner,shut+.04f,burst-shut-.06f);runner.FadeOut=.05f;runner.Lavish=lap==1;
            var tail=s.Light($"Runner glow {lap}",new(lane,0,.5f),2,light,Surface.Corona,.5f);
            tail.Path.AddRange(runner.Path);Brief(tail,shut+.04f,burst-shut-.06f);tail.Lavish=true;
        }
        Brief(s.Floor("Locked",new(0,0,.13f),8.4f,violet,Surface.Wave,.85f),shut,.5f,.4f);
        foreach(int m in c.Marks){
            var foe=F96Local(c.Centre,0,Places[m],size);
            Brief(s.Light($"Burst {m}",foe+SZ,2.8f,light,Surface.Starburst,1),burst-.02f,.3f,.3f);
            Brief(s.Streak($"Spire {m}",foe+SZ*.1f,foe+SZ*2.8f,.8f,violet,.85f),burst,.4f,.5f);
            Brief(s.Floor($"Ring {m}",foe+SZ*.12f,3,main,Surface.Wave,.85f),burst,.45f,.2f).Lavish=true;
            for(int i=0;i<3;i++){
                float a=i*2.1f+m;
                var shard=s.Add($"Glass {m}/{i}",Shape.FacetedBlade,default,.14f,.4f,cyan,Surface.Plasma,new(i*60,30,i*80));
                Arc(shard,foe+SZ*.6f,foe+new Vector3(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.1f),.9f,8);
                Brief(shard,burst+.02f*i,.48f);shard.SwingDegrees=300;shard.Lavish=i>0;
            }
        }
        s.Lasts(burst+1.1f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.45f,5);
        Quake(c,born+.05f,.05f,.35f);Quake(c,born+shut,.05f,.15f);
        return hit-.4f;
    }

    // ── Glass Storm · black-glass cupola (Dark) ──────────────────────────────
    // A ribbed dome of black glass forms over the enemy on wine-red ribs. The
    // panes crack with fel light behind them and fall in as wedges on every foe.
    // The bare ribs drop last and ring on the floor.
    float F98GlassStorm(Casting c)
    {
        c.Tone=null;
        Color pane=Rgb(.07f,.06f,.12f),wine=Rgb(.52f,.04f,.11f),fel=Rgb(.4f,1,.3f),smoke=Rgb(.08f,.05f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.45f),land=hit-born,crack=land-.62f,fall=land-.32f,ringing=land+.12f;
        c.Beats(formed:born+.6f,act:hit-.34f,settle:hit+.12f,end:hit+1.2f);
        float size=Math.Clamp(c.Spread/3,1,1.4f);
        var s=c.Stage(born,c.Centre,0,size);
        float eave=(c.Who.Enemy?3.2f:2.5f)/size;
        const float round=2.4f,crown=1.6f;
        Vector3 Dome(float around,float lift)=>new(round*MathF.Cos(lift)*MathF.Cos(around),round*MathF.Cos(lift)*MathF.Sin(around),eave+crown*MathF.Sin(lift));
        var shade=s.Floor("Shade",new(0,0,.05f),2.6f*round,Rgb(.02f,.01f,.03f),Surface.Veil,.7f);
        shade.Blend=Blend.Alpha;shade.FadeIn=.3f;
        // The ribs and their sill are one cage, which falls to the floor after the glass has gone.
        var cage=s.Hub("Ribs",default);
        cage.Path.AddRange([Vector3.Zero,Vector3.Zero,-SZ*(eave-.1f),-SZ*(eave-.1f)]);
        cage.PathAt.AddRange([0,ringing,ringing+.3f,ringing+1]);
        Piece C(Piece p)=>On(p,cage);
        var sill=C(s.Add("Sill",Shape.Torus,new(0,0,eave),2*round,2*round,wine,Surface.Plasma));
        sill.Thickness=.05f;sill.Segments=32;sill.GrowFrom=.3f;sill.Duration=.3f;
        for(int i=0;i<8;i++){
            float turn=i*MathF.Tau/8;
            for(int j=0;j<4;j++){
                var rib=C(s.Limb($"Rib {i}/{j}",Dome(turn,j*MathF.PI/8),Dome(turn,(j+1)*MathF.PI/8),.15f-.02f*j,wine,Surface.Plasma));
                rib.StartAt=.06f+.03f*i+.05f*j;rib.GrowFrom=.2f;rib.Duration=.14f;rib.Lavish=j==3&&i%2==1;
            }
        }
        C(s.Ovoid("Finial",new(0,0,eave+crown),SZ,.4f,.5f,wine,Surface.Plasma)).StartAt=.4f;
        // Two rows of panes between the ribs. Each flips point-down and falls on a foe.
        int n=c.Marks.Length,count=0;
        for(int i=0;i<8;i++){
            float mid=(i+.5f)*MathF.Tau/8;
            var tangent=new Vector3(-MathF.Sin(mid),MathF.Cos(mid),0);
            for(int row=0;row<2;row++){
                float tip=row==0?.3f:.95f;
                var seat=Dome(mid,tip)*new Vector3(.97f,.97f,1);
                var glass=s.Add($"Pane {i}/{row}",Shape.FacetedBlade,seat,row==0?1.75f:1.15f,row==0?1.5f:1.25f,pane,Surface.Runestone,
                    new(-Mathf.RadToDeg(tip),0,Mathf.RadToDeg(mid)+90));
                float begin=.3f+.02f*count,lag=.015f*(count%5);
                var target=F96Local(c.Centre,0,Places[c.Marks[count%n]],size)+new Vector3(.5f*MathF.Cos(count*2.4f),.5f*MathF.Sin(count*2.4f),.45f);
                glass.Path.AddRange([seat,seat,target,target]);
                glass.PathAt.AddRange([0,fall-begin+lag,land-begin+lag*.5f,land-begin+.5f]);
                glass.StartAt=begin;glass.FadeIn=.12f;glass.EndAtDuration=true;glass.Duration=land-begin+.5f;glass.FadeOut=.12f;
                glass.Hinge=tangent;glass.Turn.AddRange([(0,0),(fall-begin+lag,0),(land-begin,180-Mathf.RadToDeg(tip)*.6f)]);
                glass.Lavish=row==1&&i%2==1;
                count++;
            }
        }
        var heart=new Vector3(0,0,eave+.7f);
        var glowing=s.Light("Fel light",heart,4.6f,fel,Surface.Corona,.8f);
        Brief(glowing,crack,land-crack+.1f,.4f);glowing.FadeIn=.12f;
        for(int i=0;i<5;i++){
            var spot=Dome(i*1.3f+.4f,.3f+.25f*(i%3));
            var star=s.Light($"Crack {i}",spot,1.9f,fel,Surface.Starburst,.95f);
            Brief(star,crack+.04f*i,fall-crack-.04f*i+.06f);star.FadeOut=.05f;star.Lavish=i>2;
            Brief(s.Streak($"Crack line {i}",spot,Dome(i*1.3f+1,.9f),.22f,fel,.9f,Surface.Plain),crack+.04f*i,fall-crack+.05f).Lavish=i%2==1;
        }
        Brief(s.Light("Shatter",heart,7,fel,Surface.Starburst,1),fall-.02f,.3f,.3f);
        foreach(int m in c.Marks){
            var foe=F96Local(c.Centre,0,Places[m],size);
            Brief(s.Light($"Wedge strike {m}",foe+SZ,2.6f,fel,Surface.Starburst,.95f),land-.02f,.28f,.3f);
            Brief(s.Floor($"Cut ring {m}",foe+SZ*.13f,3.2f,wine,Surface.Wave,.9f),land,.45f,.2f);
            for(int i=0;i<2;i++){
                var wedge=s.Add($"Wedge {m}/{i}",Shape.FacetedBlade,foe+new Vector3(.35f*(i*2-1),.3f*(1-i*2),.4f),.5f,1,pane,Surface.Runestone,new(180,20*(i*2-1),40*i));
                Sculpt.Arrive(wedge,heart-foe+SZ*.4f,fall+.05f*i,land-fall);
                wedge.PathAt.AddRange([0,land-fall-.05f*i]);
                wedge.EndAtDuration=true;wedge.Duration=land-fall+.45f;wedge.FadeOut=.12f;wedge.Lavish=i==1;
            }
            var puff=s.Light($"Glass dust {m}",foe+SZ*.5f,2.2f,smoke,Surface.Smoke,.5f);
            puff.Blend=Blend.Alpha;Brief(puff,land+.03f,.8f,.5f);puff.Travel=SZ*.8f;puff.Lavish=true;
        }
        Brief(s.Floor("Rib ring",new(0,0,.14f),2.3f*round,wine,Surface.Wave,.9f),ringing+.3f,.5f,.6f);
        Brief(s.Light("Ring note",new(0,0,.6f),2*round,fel,Surface.Corona,.5f),ringing+.3f,.4f,.7f).Lavish=true;
        s.Lasts(ringing+1);
        var ground=c.Stage(hit,c.Centre,Heading(c.Line),c.Spread/3.2f);
        Fissures(ground,wine,fel);
        ground.Lasts(1.2f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.5f,6);
        Scatter(fx,c.Pal,Up*.3f,0,.9f,40,true);
        Quake(c,hit+.42f,.08f,.2f);
        return hit-.4f;
    }

    // ══ 99 · Spellbreaker ════════════════════════════════════════════════════
    // ── Ward Cut · twin-blade glaive ─────────────────────────────────────────
    // The glaive spins once, a second pair of blades opens from its ends, and it
    // cuts a glowing pane in two in front of the target. The halves slide apart.
    float F99WardCut(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color gold=Rgb(.92f,.7f,.24f),enamel=Rgb(.15f,.32f,.82f),violet=Rgb(.55f,.3f,.95f);
        float hit=c.Contact;
        const float lead=.3f;
        foreach(int m in c.Marks){
            float chest=Math.Min(1.2f,bodies.GetValueOrDefault(m,1.7f)*.6f);
            var s=c.Stage(hit-lead,Places[m],Heading(c.Line));
            s.Floor("Scuff",new(-.3f,0,.05f),2.2f,Rgb(.03f,.02f,.05f),Surface.Veil,.5f).Blend=Blend.Alpha;
            for(int side=-1;side<=1;side+=2){
                var seat=new Vector3(-.5f,side*.34f,chest);
                var half=s.Add($"Pane {side}",Shape.Rect,seat,.66f,1.8f,violet,Surface.Runestone,new(0,0,90),.55f);
                half.FadeIn=.1f;
                half.Path.AddRange([seat,seat,seat+new Vector3(0,side*.5f,-side*.22f)]);half.PathAt.AddRange([0,lead,lead+.28f]);
                half.EndAtDuration=true;half.Duration=lead+.34f;half.FadeOut=.14f;
            }
            // The glaive is a bar across the lane that turns once about the lane, so its blades sweep through the pane.
            var grip=new Vector3(-1.35f,0,chest+.05f);
            var glaive=s.Hub("Glaive",grip);
            glaive.Path.AddRange([grip,new(-.8f,0,chest+.05f)]);glaive.PathAt.AddRange([0,lead-.02f]);
            glaive.Hinge=SX;glaive.Turn.AddRange([(0,-50),(.14f,-50),(lead+.06f,310)]);
            glaive.Duration=lead+.3f;glaive.EndAtDuration=true;
            Piece R(Piece p)=>On(p,glaive);
            R(s.Limb("Shaft",grip-SY*.75f,grip+SY*.75f,.09f,gold,Surface.Bronze));
            R(s.Ovoid("Grip",grip,SY,.2f,.5f,enamel,Surface.Runestone));
            for(int end=-1;end<=1;end+=2){
                var tip=grip+SY*(.75f*end);
                var blade=R(s.Add($"Blade {end}",Shape.FacetedBlade,tip,.36f,.8f,enamel,Surface.Runestone,new(0,90,90*end)));
                blade.Offset=new(0,0,.4f);
                var second=R(s.Add($"Second blade {end}",Shape.FacetedBlade,tip,.3f,.7f,gold,Surface.Bronze,new(0,90,90*end)));
                second.Offset=new(0,0,.35f);
                second.Hinge=SX;second.Turn.AddRange([(0,165*end),(.1f,165*end),(.22f,50*end)]);
                R(s.Light($"Edge {end}",tip+SY*(.6f*end),.6f,light,Surface.Spark,.9f)).Lavish=end>0;
            }
            Brief(s.Streak("Cut",new(-.5f,0,chest+1),new(-.5f,0,chest-.95f),.5f,light,.95f),lead-.03f,.22f,.4f);
            Brief(s.Light("Sundered",new(-.4f,0,chest),2.3f,light,Surface.Starburst,.95f),lead-.02f,.22f,.3f);
            Brief(s.Floor("Ring",new(0,0,.08f),2.6f,main,Surface.Wave,.75f),lead,.4f,.3f).Lavish=true;
            for(int i=0;i<3;i++){
                var shard=s.Add($"Pane shard {i}",Shape.FacetedBlade,default,.12f,.36f,violet,Surface.Plasma,new(i*60,30,i*80),.8f);
                Arc(shard,new(-.5f,0,chest),new(-.2f+.4f*i,(i-1)*.9f,.1f),.7f,8);
                Brief(shard,lead+.02f*i,.4f);shard.SwingDegrees=280;shard.Lavish=true;
            }
            s.Lasts(lead+.45f);
        }
        return hit;
    }

    // ── Clarion · herald's clarion ───────────────────────────────────────────
    // A slender gold clarion with a blue pennon rises on a stand upstage of the
    // party and swings up level. Its bell flares open like a flower and one note
    // fans out as a gold wedge over each ally.
    float F99Clarion(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color gold=Rgb(.92f,.7f,.24f),enamel=Rgb(.15f,.32f,.82f),crimson=Rgb(.72f,.08f,.14f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.92f),note=hit-born,flare=Math.Max(.34f,note-.3f);
        c.Beats(formed:born+.55f,act:hit-.26f,settle:hit+.1f,end:hit+1.05f);
        var seat=K9Open(c.Centre+new Vector3(-.3f,0,-2.4f),1.3f,new Vector3(0,0,-1));
        const float size=1.15f;
        float yaw=Heading(c.Centre-seat);
        var s=c.Stage(born,seat,yaw,size);
        Ground(s,Vector3.Zero,2.4f,main,light,false,note+1);
        var rise=K9Rise(s,"Rise",Vector3.Zero,2.6f,.04f,.28f,note+.5f,.3f);
        Piece R(Piece p)=>On(p,rise);
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.9f;
            R(s.Limb($"Foot {i}",new(.6f*MathF.Cos(a),.6f*MathF.Sin(a),0),new(0,0,.7f),.12f,enamel,Surface.Runestone)).StartAt=.03f*i;
        }
        R(s.Limb("Post",new(0,0,.6f),new(0,0,2.05f),.12f,enamel,Surface.Runestone));
        R(s.Ovoid("Finial",new(0,0,2.1f),SZ,.26f,.26f,gold,Surface.Bronze));
        // The horn hangs bell-down from its pivot and swings up level, pointing at the party.
        var pivot=new Vector3(0,0,2.1f);
        var swing=R(s.Hub("Swing",pivot));
        swing.Hinge=SY;swing.Turn.AddRange([(0,80),(.3f,80),(.52f,-6),(.6f,0)]);
        Piece T(Piece p)=>On(p,swing);
        T(s.Limb("Tube",pivot-SX*.6f,pivot+SX*1.25f,.1f,gold,Surface.Bronze));
        T(s.Ovoid("Mouthpiece",pivot-SX*.62f,SX,.16f,.16f,gold,Surface.Bronze));
        var mouth=pivot+SX*1.95f;
        T(s.Limb("Bell",mouth,pivot+SX*1.2f,.72f,gold,Surface.Bronze,kind:Shape.Cone)).Segments=20;
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            var radial=new Vector3(0,MathF.Cos(a),MathF.Sin(a));
            var petal=T(s.Limb($"Petal {i}",mouth+radial*.3f-SX*.1f,mouth+radial*.34f+SX*.42f,.3f,gold,Surface.Mint,kind:Shape.Cone));
            petal.Segments=6;petal.StartAt=.3f;
            petal.Hinge=new Vector3(0,-MathF.Sin(a),MathF.Cos(a));
            petal.Turn.AddRange([(0,0),(flare-.3f,0),(flare-.16f,58)]);
            petal.Lavish=i%2==1;
        }
        T(K9Card(s,"Pennon",pivot+SX*.45f-SZ*.05f,.75f,.85f,enamel,Surface.Runestone,new(180,0,0)));
        T(K9Card(s,"Pennon fringe",pivot+SX*.45f-SZ*.9f,.75f,.12f,gold,Surface.Runestone,new(180,0,0))).Lavish=true;
        for(int end=0;end<2;end++){
            var knot=pivot+SX*(.1f+.9f*end);
            T(s.Limb($"Cord {end}",knot,knot+new Vector3(.06f,.1f,-.4f),.05f,crimson,Surface.Plasma));
            T(s.Ovoid($"Tassel {end}",knot+new Vector3(.06f,.1f,-.48f),SZ,.14f,.24f,crimson,Surface.Plasma));
        }
        for(int k=0;k<2;k++){
            var ring=T(s.Add($"Note {k}",Shape.Torus,mouth+SX*.1f,.8f,.8f,k==0?light:gold,Surface.Plain,new(0,90,0),.55f));
            ring.Thickness=.07f;ring.Segments=24;
            Brief(ring,note-.1f+.08f*k,.4f,.6f);ring.GrowTo=2.6f;ring.Travel=SX*1.6f;
        }
        Brief(s.Light("Clarion call",mouth,3,light,Surface.Starburst,.9f),note-.1f,.3f,.3f);
        foreach(int m in c.Marks)
            Brief(s.Streak($"Wedge {m}",mouth,F96Local(seat,yaw,Places[m],size)+SZ*.7f,1,gold,.6f),note-.06f,.34f,.5f);
        s.Lasts(note+.95f);
        foreach(int m in c.Marks)F96Bless(c,m,hit,gold,light,gold);
        return hit-.3f;
    }

    // ── Mana Burn · siphon gauntlet ──────────────────────────────────────────
    // A plated gauntlet as tall as the target forms beside it and opens its
    // fingers. It closes on a glowing strand drawn out of the target and carries
    // the strand back to the breaker.
    float F99ManaBurn(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color enamel=Rgb(.15f,.32f,.82f),deep=Rgb(.1f,.2f,.55f),gold=Rgb(.92f,.7f,.24f),violet=Rgb(.62f,.3f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.86f),grab=hit-born;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.1f,end:hit+.9f);
        const float open=.3f;
        float yaw=Heading(c.Line);
        // The hand stands on the upstage side of the target, palm toward it.
        int side=new Vector3(0,0,-1).Rotated(Vector3.Up,yaw).Z<0?1:-1;
        foreach(int m in c.Marks){
            float size=Math.Clamp(bodies.GetValueOrDefault(m,1.7f)/1.7f,1,1.4f);
            var s=c.Stage(born,Places[m],yaw,size);
            var seat=new Vector3(.1f,side*1.5f,0);
            s.Floor("Shade",seat+SZ*.05f,2.2f,Rgb(.02f,.02f,.05f),Surface.Veil,.55f).Blend=Blend.Alpha;
            Brief(s.Floor("Summons",seat+SZ*.08f,2.4f,main,Surface.Wave,.8f),0,.4f,.3f);
            var home=F96Local(Places[m],yaw,c.Source,size)+new Vector3(.5f,0,.5f);
            var hand=s.Hub("Hand",seat);
            hand.Path.AddRange([seat,seat,home]);hand.PathAt.AddRange([0,grab+.06f,grab+.44f]);
            hand.GrowFrom=.2f;hand.Duration=.26f;
            hand.Sizes.AddRange([(0,1),(grab+.06f,1),(grab+.44f,.4f)]);
            Piece R(Piece p)=>On(p,hand);
            R(s.Add("Cuff",Shape.Cylinder,seat+SZ*.35f,.82f,.7f,enamel,Surface.Runestone)).Segments=12;
            for(int j=0;j<2;j++){
                var rim=R(s.Add($"Cuff rim {j}",Shape.Torus,seat+SZ*(.06f+.62f*j),.86f,.86f,gold,Surface.Bronze));
                rim.Thickness=.1f;rim.Lavish=j==0;
            }
            R(s.Ovoid("Palm",seat+SZ*1.02f,SZ,.9f,.82f,enamel,Surface.Runestone));
            R(s.Limb("Knuckle guard",seat+new Vector3(-.42f,0,1.4f),seat+new Vector3(.42f,0,1.4f),.26f,gold,Surface.Bronze));
            R(s.Limb("Thumb",seat+new Vector3(-.42f,-side*.1f,.95f),seat+new Vector3(-.72f,-side*.3f,1.4f),.2f,deep,Surface.Runestone)).Lavish=true;
            // Each finger has a knuckle and a second joint. They lean back to open and curl toward the target to close.
            for(int i=0;i<4;i++){
                var root=seat+new Vector3(-.33f+.22f*i,0,1.45f);
                float reach=i==1||i==2?.56f:.48f;
                var joint=root+SZ*reach;
                var knuckle=R(s.Hub($"Knuckle {i}",root));
                knuckle.Hinge=SX;
                knuckle.Turn.AddRange([(0,side*30),(open,side*30),(open+.15f,-side*18),(grab-.12f,-side*18),(grab,side*62)]);
                On(s.Limb($"Finger {i}",root,joint,.2f,i%2==0?enamel:deep,Surface.Runestone),knuckle);
                var curl=On(s.Hub($"Curl {i}",joint),knuckle);
                curl.Hinge=SX;
                curl.Turn.AddRange([(0,side*40),(open,side*40),(open+.15f,-side*8),(grab-.12f,-side*8),(grab,side*70)]);
                On(s.Ovoid($"Joint {i}",joint,SX,.22f,.22f,gold,Surface.Bronze),curl).Lavish=i%2==1;
                On(s.Limb($"Tip {i}",joint,joint+SZ*(reach*.8f),.17f,enamel,Surface.Runestone,kind:Shape.Cone),curl);
            }
            var heart=new Vector3(0,0,1.1f);
            var palm=seat+new Vector3(0,-side*.35f,1.5f);
            var strand=s.Streak("Strand",heart,palm,.3f,violet,.9f,Surface.Helix);
            Brief(strand,open+.16f,Math.Max(.2f,grab-open-.1f),.3f);strand.FadeIn=.12f;
            for(int i=0;i<3;i++){
                var mote=s.Light($"Mote {i}",heart,.6f,violet,Surface.Spark,1);
                mote.Path.AddRange([heart,heart.Lerp(palm,.5f)+SZ*.3f,palm]);
                Brief(mote,open+.2f+.1f*i,.3f);mote.Lavish=i>0;
            }
            Brief(s.Light("Drawn",heart,2.2f,light,Surface.Starburst,.85f),grab-.02f,.26f,.3f);
            Brief(s.Floor("Burn",new(0,0,.09f),2.8f,main,Surface.Wave,.85f),grab,.45f,.2f);
            R(s.Light("Held strand",seat+SZ*1.6f,1.3f,violet,Surface.Corona,.9f)).StartAt=grab-.04f;
            R(s.Light("Held core",seat+SZ*1.6f,.6f,light,Surface.Spark,1)).StartAt=grab-.04f;
            Brief(s.Light("Fed",home+SZ*.4f,2,violet,Surface.Starburst,.8f),grab+.42f,.26f,.3f).Lavish=true;
            s.Lasts(grab+.56f);
        }
        return hit-.34f;
    }

    // ── Shield Throw · bladed winged shield (Dark) ───────────────────────────
    // A round shield of black glass leaves the breaker's arm spinning and two
    // wine-red blade wings fold out from its rim. It clips the target, circles
    // back and slams flat onto it from above, pinning it under the fel-green rim.
    float F99ShieldThrow(Casting c)
    {
        c.Tone=null;
        Color obsidian=Rgb(.05f,.04f,.08f),sheen=Rgb(.14f,.11f,.2f),wine=Rgb(.58f,.04f,.12f),fel=Rgb(.38f,.95f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.82f),slam=hit-born,clipped=slam*.42f;
        c.Beats(formed:born+.2f,act:born+.3f,settle:hit+.1f,end:hit+.95f);
        var dir=K9Dir(c);
        var flank=new Vector3(-dir.Z,0,dir.X);
        if(flank.Z>0)flank=-flank;
        var s=c.Stage(born,Vector3.Zero);
        var arm=W(c.Source+dir*.6f+Vector3.Up*1.2f);
        foreach(int m in c.Marks){
            float tall=bodies.GetValueOrDefault(m,1.7f);
            var foot=Places[m];
            var ground=W(foot);
            var clip=W(foot+flank*.7f+Vector3.Up*Math.Min(1.3f,tall*.65f));
            var far=W(foot+dir*1.5f-flank*.5f+Vector3.Up*(tall+.7f));
            var over=W(foot+Vector3.Up*(tall+1.3f));
            var pinned=W(foot+Vector3.Up*Math.Min(1.6f,tall*.8f));
            var disc=s.Hub($"Shield {m}",arm);
            disc.Path.AddRange([arm,clip,far,over,pinned,pinned]);
            disc.PathAt.AddRange([0,clipped,slam*.64f,slam*.86f,slam,slam+.6f]);
            // It spins flat like a thrown plate and stops dead when it pins the target.
            disc.Animate=(q,age)=>q.Node.Basis=new Basis(SZ,Math.Min(age,slam-.05f)*20);
            Piece R(Piece p)=>On(p,disc);
            R(s.Add($"Glass {m}",Shape.Cylinder,arm,1.3f,.1f,obsidian,Surface.Runestone)).Segments=20;
            R(s.Ovoid($"Boss {m}",arm+SZ*.05f,SZ,.5f,.26f,sheen,Surface.Plasma));
            var rim=R(s.Add($"Rim {m}",Shape.Torus,arm,1.34f,1.34f,fel,Surface.Plasma));
            rim.Thickness=.06f;rim.Segments=28;
            var halo=R(s.Add($"Rim glow {m}",Shape.Torus,arm,1.44f,1.44f,fel,Surface.Plain,default,.45f));
            halo.Thickness=.08f;halo.Segments=28;halo.Lavish=true;
            for(int wing=-1;wing<=1;wing+=2){
                var blade=R(s.Add($"Wing {m}/{wing}",Shape.FacetedBlade,arm+SX*(.6f*wing),.36f,.95f,wine,Surface.Plasma,new(-90*wing,0,0)));
                blade.Offset=new(0,0,.47f);
                blade.Hinge=SZ;blade.Turn.AddRange([(0,0),(.08f,0),(.22f,-90)]);
            }
            Brief(s.Light($"Clip {m}",clip,1.8f,wine,Surface.Starburst,.9f),clipped-.02f,.2f,.3f);
            Brief(s.Streak($"Graze {m}",clip-W(dir)*.6f,clip+W(dir)*.6f,.3f,wine,.85f),clipped-.03f,.2f,.5f).Lavish=true;
            Brief(s.Streak($"Drop {m}",over+SZ*.6f,pinned,.9f,fel,.7f),slam-.1f,.22f,.4f);
            Brief(s.Light($"Slam {m}",pinned,3,fel,Surface.Starburst,1),slam-.02f,.28f,.3f);
            Brief(s.Floor($"Shock {m}",ground+SZ*.12f,3.6f,fel,Surface.Wave,.9f),slam,.45f,.2f);
            var shade=s.Floor($"Shade {m}",ground+SZ*.05f,2.4f,Rgb(.02f,.01f,.03f),Surface.Veil,.6f);
            shade.Blend=Blend.Alpha;shade.StartAt=slam-.1f;shade.FadeIn=.1f;
            var pin=s.Floor($"Pin {m}",ground+SZ*.09f,2,wine,Surface.Corona,.85f);
            pin.StartAt=slam;pin.FadeIn=.06f;
            var dust=s.Light($"Dust {m}",ground+SZ*.4f,2.2f,Rgb(.2f,.16f,.22f),Surface.Smoke,.5f);
            dust.Blend=Blend.Alpha;Brief(dust,slam+.03f,.7f,.5f);dust.Travel=SZ*.6f;dust.Lavish=true;
        }
        s.Lasts(slam+.62f);
        return born+.02f;
    }

    // ── Anti Magic · hex-plate barrier ───────────────────────────────────────
    // The breaker runs in and plants its shield. Runed six-sided plates unfold
    // from its rim into a curved wall that shoves through the enemy line, then
    // slides back and stands before the party.
    float F99AntiMagic(Casting c)
    {
        Color main=c.Main,light=c.Light;
        Color gold=Rgb(.92f,.7f,.24f),enamel=Rgb(.15f,.32f,.82f),deep=Rgb(.1f,.2f,.55f),violet=Rgb(.6f,.34f,1);
        float hit=c.Contact;
        const float lead=.58f;
        var dir=K9Dir(c);
        float size=Math.Clamp(c.Spread/3,1,1.4f),yaw=Heading(dir),reach=2.3f/size+.4f;
        var origin=c.Centre-dir*1.5f;
        var s=c.Stage(hit-lead,origin,yaw,size);
        float home=Math.Min(-1,F96Local(origin,yaw,c.Source+dir*1.6f,size).X);
        s.Floor("Shade",new(0,0,.05f),6,Rgb(.02f,.02f,.05f),Surface.Veil,.5f).Blend=Blend.Alpha;
        var wall=s.Hub("Wall",default);
        wall.Path.AddRange([Vector3.Zero,Vector3.Zero,SX*reach,SX*reach,SX*home,SX*home]);
        wall.PathAt.AddRange([0,lead-.12f,lead,lead+.1f,lead+.5f,lead+1.2f]);
        Piece R(Piece p)=>On(p,wall);
        var boss=R(s.Add("Shield",Shape.Cylinder,new(0,0,.6f),1.15f,.16f,gold,Surface.Bronze,new(0,90,0)));
        boss.Segments=20;boss.GrowFrom=.3f;boss.Duration=.14f;
        R(s.Ovoid("Shield boss",new(-.1f,0,.6f),SX,.46f,.3f,enamel,Surface.Runestone));
        // Two courses of six-sided plates, bowed toward the enemy, unfolding outward from the shield.
        for(int row=0;row<2;row++)
        for(int j=-3;j<=3;j++){
            if(row==0&&j==0||row==1&&j==3)continue;
            float y=(j+.5f*row)*.84f;
            var seat=new Vector3(-.06f*y*y,y,.55f+.73f*row);
            float begin=.06f+.05f*Math.Abs(j)+.03f*row;
            var plate=R(s.Add($"Plate {row}/{j}",Shape.Cylinder,seat,.94f,.12f,(j+row)%2==0?enamel:deep,Surface.Runestone,new(0,90,0)));
            plate.Segments=6;Sculpt.Sprout(plate,begin,.14f,.12f);
            var edge=R(s.Add($"Plate rim {row}/{j}",Shape.Torus,seat,.96f,.96f,gold,Surface.Bronze,new(0,90,0)));
            edge.Segments=6;edge.Thickness=.07f;Sculpt.Sprout(edge,begin,.14f,.12f);edge.Lavish=(j+row)%2!=0;
            var rune=R(s.Add($"Rune {row}/{j}",Shape.Disc,seat-SX*.08f,.7f,.7f,violet,Surface.ThunderSigil,new(0,0,90),.85f));
            rune.StartAt=begin+.1f;rune.FadeIn=.1f;rune.Lavish=(j+row)%2==0;
        }
        Brief(s.Floor("Shove",new(reach*.6f,0,.12f),7,main,Surface.Wave,.9f),lead-.02f,.5f,.25f);
        Brief(s.Floor("Scrape",new(reach*.5f,0,.1f),5.6f,light,Surface.Fracture,.8f),lead-.06f,.8f);
        for(int k=-1;k<=1;k++)
            Brief(s.Streak($"Push {k}",new(-.4f,k*1.3f,.9f),new(reach+.8f,k*1.5f,.9f),.7f,light,.7f),lead-.12f,.26f,.5f).Lavish=k!=0;
        foreach(int m in c.Marks){
            var foe=F96Local(origin,yaw,Places[m],size);
            Brief(s.Light($"Warded blow {m}",foe+SZ,2.6f,light,Surface.Starburst,.95f),lead-.02f,.28f,.3f);
            Brief(s.Floor($"Ring {m}",foe+SZ*.13f,3,violet,Surface.Wave,.8f),lead,.42f,.2f).Lavish=true;
        }
        var guard=s.Floor("Guard line",new(home,0,.09f),6,gold,Surface.Corona,.6f);
        guard.StartAt=lead+.5f;guard.FadeIn=.12f;
        Brief(s.Light("Stands",new(home,0,1),4.4f,light,Surface.Corona,.5f),lead+.5f,.5f,.5f).Lavish=true;
        s.Lasts(lead+1.3f);
        var fx=Sparks(c,c.Centre,hit);
        Flash(fx,c.Pal,Up,0,.45f,5);
        Scatter(fx,c.Pal,Up*.4f,0,.8f,30);
        Quake(c,hit+.5f,.04f,.15f);
        return hit;
    }
}
