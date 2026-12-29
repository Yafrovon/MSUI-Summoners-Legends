using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one (quality rule 17). A thrown spell has no object standing on the floor, but it is
// still modelled: a solid body with parts that assemble, a layered tail, things it sheds on the way, light on the
// floor under it and a hit that breaks into pieces. No two share a body. This file: the Human Wizard's four.
public partial class Valley
{
    static Sculptor[] HandCasts00Table()=>[
        new("kind:1:0","crystal comet",(v,c)=>v.F1HcComet(c),.05f),
        new("kind:1:1:Nova","ice-spike star",(v,c)=>v.F1HcFrostNova(c),.12f),
        new("kind:1:1:Volley","finned crystal missiles",(v,c)=>v.F1HcArcaneMissiles(c),.1f),
        new("kind:1:1:Drain","spectral hand",(v,c)=>v.F1HcSpellsteal(c),.08f)];

    // A point in front of the caster at hand height, and the flat way to the targets, on an unturned stage.
    (Vector3 Hand,Vector3 Ahead,Vector3 Left) HcFrame(Casting c)
    {
        var ahead=W(K9Dir(c));
        var hand=W(c.Source-c.Centre)+ahead*.75f+SZ*Math.Clamp(HeadHeight.GetValueOrDefault(c.Who.Id,1.9f)*.72f,.9f,1.5f);
        return (hand,ahead,new Vector3(-ahead.Y,ahead.X,0));
    }
    Vector3 HcChest(Casting c,int m)=>W(Places[m]-c.Centre)+SZ*(SpEyes(m)*.62f);

    // DEPTH. What review showed the first versions lacked beside a frostbolt: light that falls on the world, a wake
    // with volume that hangs after the missile has gone, particles left in the air, and a hit with real debris.

    // A real lamp that rides a carrier and lights the grass and the units as it passes. Times are seconds after
    // the carrier's own start.
    static void HcLamp(Piece carrier,Casting c,Color tint,float range,float energy,float from,float until)
    {
        OmniLight3D? lamp=null;var before=carrier.Animate;
        var colour=c.Tone?.Invoke(tint,false)??tint;
        carrier.Animate=(p,t)=>{
            before?.Invoke(p,t);
            if(lamp==null){lamp=new OmniLight3D{OmniRange=range,LightColor=colour.Lamp(c.Tone!=null),LightEnergy=0};p.Node.AddChild(lamp);}
            lamp.LightEnergy=t<from||t>until?0:energy*Math.Min(1,Math.Min((t-from)/.1f,(until-t)/.08f+.2f));
        };
    }
    // A wake with volume: puffs left along a course, each swelling and thinning after the missile has passed, a
    // bright one inside a dark one so it has a lit side and a body.
    static void HcWake(Sculpt f,string name,Func<float,Vector3> course,float go,float fly,int n,float size,Color bright,Color body)
    {
        for(int i=0;i<n;i++){
            float u=(i+.5f)/n;var at=course(u);
            // The lit side is a soft glow that dies quickly. The body is drawn as smoke over it, not added to it,
            // so a row of them stays a wake and does not burn out to white.
            var glow=f.Light($"{name} glow {i}",at,size*(.8f+.4f*u),bright,Surface.Smoke,.36f);
            Brief(glow,go+fly*u,.45f,.6f);glow.GrowTo=1.8f;glow.SpinDegreesPerSecond=-50;glow.Lavish=i%2==1;
            var puff=f.Light($"{name} smoke {i}",at+SpScatter(i,.12f),size*(.9f+.5f*u),body,Surface.Smoke,.55f);
            Brief(puff,go+fly*u+.03f,.8f,.5f);puff.GrowTo=2.2f;puff.Travel=SZ*.45f+SpScatter(i+2,.2f);puff.SpinDegreesPerSecond=40*(i%2*2-1);puff.Blend=Blend.Alpha;
        }
    }
    // The hit as the world sees it: a lamp that flares and dies, and debris thrown up. Place and moment are the
    // world's and the turn's.
    void HcBurst(Casting c,Vector3 world,float moment,float strength,int debris)
    {
        var fx=Sparks(c,world,moment);
        Flash(fx,c.Pal,Vector3.Zero,0,.5f,strength);
        if(debris>0)Scatter(fx,c.Pal,Vector3.Zero,0,.9f,debris,true);
    }
    // The gathering at the caster: a rune turns on the floor under it, motes wind in to the hand and a lamp comes up.
    void HcCharge(Sculpt f,Casting c,Vector3 hand,Color tint,Color bright,float until)
    {
        var under=W(c.Source-c.Centre)+SZ*.1f;
        var rune=f.Floor("Charge rune",under,2.6f,tint,Surface.Sundial,.75f);rune.FadeIn=.15f;rune.SpinDegreesPerSecond=120;SpUntil(rune,until+.15f,.25f);
        var rim=f.Add("Charge rim",Shape.Torus,under+SZ*.04f,1.3f,1.3f,bright,Surface.Plain,default,.7f);rim.Thickness=.03f;rim.Segments=36;rim.FadeIn=.15f;SpUntil(rim,until+.15f,.25f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;
            var mote=f.Light($"Charge mote {i}",under,.34f,bright,Surface.Spark,.95f);
            for(int j=0;j<=8;j++){float u=j/8f,r=1.3f*(1-u),b=a+u*5;mote.Path.Add(under.Lerp(hand,u)+new Vector3(r*MathF.Cos(b),r*MathF.Sin(b),0));}
            Brief(mote,.03f+.04f*i,Math.Max(.2f,until-.1f-.04f*i));mote.Lavish=i%2==1;
        }
        var lit=f.Hub("Charge lamp",hand);
        HcLamp(lit,c,tint,4,2.2f,.05f,until);
    }

    // ── Human Wizard · Spark · crystal comet ─────────────────────────────────
    // Five shards of blue crystal fly together at the wizard's fingers into one
    // faceted head inside two turning rings. It is thrown: the head tumbles with
    // three burning tails behind it, drops splinters that stick in the grass, and
    // breaks on the target into a six-pointed star of frost.
    float F1HcComet(Casting c)
    {
        Color ice=Rgb(.25f,.5f,.98f),pale=Rgb(.7f,.85f,1),gilt=Rgb(1,.82f,.35f),deep=Rgb(.1f,.16f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.64f),last=hit-born,go=last-.2f;
        c.Beats(formed:born+.3f,act:hit-.2f,settle:hit+.1f,end:hit+.85f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=W(Places[m]-c.Centre);
        var d=(chest-hand).Normalized();
        // The head: five shards that arrive one after another and lock.
        var comet=f.Hub("Comet",hand);
        comet.Path.AddRange([hand,hand,chest]);comet.PathAt.AddRange([0,go,last]);
        comet.Animate=(p,t)=>{if(t>go)p.Node.Basis=new Basis(d,(t-go)*14)*p.Node.Basis;};
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5;
            var dir=(d*.25f+left*MathF.Cos(a)+SZ*MathF.Sin(a)).Normalized();
            var shard=On(f.Limb($"Shard {i}",hand-dir*.16f,hand+dir*.6f,.42f,i%2==0?ice:pale,Surface.Mint,kind:Shape.Cone),comet);
            Sculpt.Arrive(shard,dir*2.2f,.03f+.035f*i,.16f);SpUntil(shard,last,.03f);
        }
        var heart=SpUntil(On(f.Ovoid("Heart",hand,d,.48f,.7f,pale,Surface.Plasma,.9f),comet),last,.03f);
        heart.StartAt=.2f;heart.UvScroll=new(0,3);heart.Sparks=(pale,36,1.7f,1.1f);
        SpUntil(On(f.Light("Halo",hand,2.4f,ice,Surface.Corona,.6f),comet),last,.04f).StartAt=.16f;
        SpUntil(On(f.Light("Glare",hand+d*.5f,1.3f,pale,Surface.Starburst,.75f),comet),last,.04f).StartAt=go;
        HcCharge(f,c,hand,ice,pale,go);
        HcLamp(comet,c,ice,5.5f,3.6f,go-.05f,last);
        HcWake(f,"Wake",u=>hand.Lerp(chest,u),go,last-go,7,1.15f,pale,deep);
        for(int k=0;k<2;k++){
            var ring=On(f.Add($"Ring {k}",Shape.Torus,hand,.5f+.12f*k,.5f,k==0?gilt:ice,Surface.Bronze,new(70*k+20,40*k,0)),comet);
            ring.Thickness=.07f;ring.Segments=24;ring.SpinDegreesPerSecond=k==0?520:-380;ring.StartAt=.14f+.06f*k;SpUntil(ring,go+.04f,.06f);
        }
        // Three tails, each longer and dimmer, only in flight.
        for(int k=0;k<3;k++){
            var tail=On(f.Ovoid($"Tail {k}",hand-d*(.7f+.8f*k),d,.6f-.13f*k,1.5f+.7f*k,k==0?pale:k==1?ice:deep,Surface.Plasma,.85f-.2f*k),comet);
            tail.StartAt=go;tail.FadeIn=.04f;tail.UvScroll=new(0,2.5f);SpUntil(tail,last,.04f);
        }
        // What the fingers draw in while it forms, and the light it throws on the grass.
        for(int i=0;i<4;i++){
            var from=W(c.Source-c.Centre)+new Vector3(.7f*MathF.Cos(i*1.6f),.7f*MathF.Sin(i*1.6f),.1f);
            Brief(f.Streak($"Drawn {i}",from,hand,.16f,pale,.7f),.02f+.04f*i,.22f,.6f).Lavish=i%2==1;
        }
        var under=f.Floor("Light under",hand with{Z=.1f},1.5f,ice,Surface.Corona,.6f);
        under.Path.AddRange([hand with{Z=.1f},hand with{Z=.1f},foot+SZ*.1f]);under.PathAt.AddRange([0,go,last]);SpUntil(under,last+.1f,.1f);
        // Splinters leave the tail and stand in the ground where they fall.
        for(int i=0;i<4;i++){
            float u=.2f+.2f*i;var at=hand.Lerp(chest,u);
            var land=at with{Z=.02f};land+=left*((i%2*2-1)*.5f);
            var splinter=f.Limb($"Splinter {i}",at,at+SZ*.34f,.12f,i%2==0?pale:ice,Surface.Mint,kind:Shape.Cone);
            Arc(splinter,at,land,.5f,6);splinter.StartAt=go+.2f*u;splinter.Duration=.22f;splinter.SwingDegrees=160;SpUntil(splinter,last+.7f,.2f);splinter.Lavish=i%2==1;
            Brief(f.Floor($"Glint {i}",land with{Z=.1f},.7f,ice,Surface.Starburst,.8f),go+.2f*u+.2f,.4f,.4f).Lavish=true;
        }
        // The hit: the head bursts into eight shards and leaves a frost star on the target.
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;
            var bit=f.Limb($"Burst {i}",chest,chest+new Vector3(.1f,.2f*MathF.Cos(a),.2f*MathF.Sin(a)),.16f,i%2==0?ice:pale,Surface.Mint,kind:Shape.Cone);
            Arc(bit,chest,foot+new Vector3(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.05f),.9f,6);Brief(bit,last,.4f);bit.SwingDegrees=240;bit.Lavish=i%2==1;
        }
        for(int k=0;k<3;k++){
            float a=k*MathF.PI/3;var arm=new Vector3(0,MathF.Cos(a),MathF.Sin(a));
            var ray=f.Limb($"Frost arm {k}",chest-arm*.95f-d*.4f,chest+arm*.95f-d*.4f,.16f,pale,Surface.Mint);
            Brief(Sprout(ray,last,.08f,.2f),last,.7f,.2f);
        }
        Brief(f.Light("Star flash",chest,3.4f,Colors.White.Lerp(ice,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        HcBurst(c,Places[m]+Vector3.Up*(SpEyes(m)*.62f),born+last,6,26);
        // Frost creeps out over the grass under the target and a cold fog hangs on it.
        var creep=f.Floor("Frost creep",foot+SZ*.1f,1.6f,pale,Surface.Fracture,.9f);Brief(creep,last,.85f,.4f);creep.GrowTo=1.9f;
        Brief(f.Floor("Frost bed",foot+SZ*.08f,3,deep,Surface.Veil,.6f),last,.85f,.4f).Blend=Blend.Alpha;
        var shell=f.Ovoid("Rime shell",chest-SZ*.1f,SZ,1.5f,2,pale,Surface.Fracture,.4f);Brief(shell,last,.5f,.6f);shell.GrowTo=1.25f;
        for(int i=0;i<6;i++){var cold=f.Light($"Cold {i}",chest+SpScatter(i,.45f),1.5f,i%2==0?pale:ice,Surface.Smoke,.5f);Brief(cold,last+.04f*i,.8f,.5f);cold.Travel=SZ*.6f+SpScatter(i+1,.3f);cold.GrowTo=1.8f;cold.Lavish=i%2==1;}
        f.Lasts(last+.9f);
        return born+.22f;
    }

    // ── Human Wizard · Nova · ice-spike star ─────────────────────────────────
    // A seed of violet ice is thrown into the middle of the enemy and sinks into
    // the ground. Six rows of ice spikes burst out of the floor from that point,
    // each spike taller than the last, until the rows reach the foes. Then they
    // crack and fall.
    float F1HcFrostNova(Casting c)
    {
        Color ice=Rgb(.6f,.8f,1),violet=Rgb(.55f,.35f,.95f),pale=Rgb(.85f,.92f,1),deep=Rgb(.2f,.2f,.55f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),last=hit-born,land=last-.34f;
        c.Beats(formed:born+.3f,act:hit-.34f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var heart=new Vector3(0,0,.1f);
        // The seed: a double pyramid with a violet core, lobbed to the middle of the line.
        var seed=f.Hub("Seed",hand);
        Arc(seed,hand,heart,1.6f,10);seed.Path.Insert(0,hand);seed.PathAt.Add(0);
        for(int j=0;j<=10;j++)seed.PathAt.Add(land-.3f+.3f*j/10f);
        seed.Origin=hand;
        for(int k=-1;k<=1;k+=2){
            var cap=On(f.Limb($"Seed cap {k}",hand,hand+SZ*(k*.45f),.42f,k>0?ice:pale,Surface.Mint,kind:Shape.Cone),seed);
            cap.SpinDegreesPerSecond=300;Sprout(cap,.06f,.14f);SpUntil(cap,land,.04f);
        }
        var kernel=SpUntil(On(f.Ovoid("Seed core",hand,SZ,.3f,.3f,violet,Surface.Plasma,.9f),seed),land,.04f);
        kernel.StartAt=.1f;kernel.Sparks=(pale,36,1.5f,1.1f);
        SpUntil(On(f.Light("Seed halo",hand,2,violet,Surface.Corona,.6f),seed),land,.04f).StartAt=.1f;
        HcCharge(f,c,hand,violet,pale,land-.3f);
        HcLamp(seed,c,violet,5,3,.1f,land);
        HcWake(f,"Seed wake",u=>hand.Lerp(heart,u)+SZ*(4*u*(1-u)*1.6f),land-.3f,.3f,6,1,ice,deep);
        HcBurst(c,c.Centre+Vector3.Up*.5f,born+land,8,40);
        HcBurst(c,c.Centre+Vector3.Up*.9f,born+last+.45f,3,34);
        var girdle=On(f.Add("Seed girdle",Shape.Torus,hand,.3f,.3f,violet,Surface.Bronze),seed);girdle.Thickness=.1f;girdle.SpinDegreesPerSecond=-400;girdle.StartAt=.12f;SpUntil(girdle,land,.04f);
        Brief(f.Streak("Seed wake",hand,heart+SZ*.8f,.3f,violet,.6f),land-.26f,.3f,.5f);
        Brief(f.Light("Seed sinks",heart+SZ*.3f,2.4f,pale,Surface.Starburst,.9f),land-.02f,.24f,.3f);
        Brief(f.Floor("Seed ring",heart,1.2f,violet,Surface.Wave,.85f),land,.4f,.3f).GrowTo=3;
        // Six rows of spikes grow outward. Each row reaches as far as the farthest foe.
        float reach=c.Spread+.5f;
        for(int row=0;row<6;row++){
            float a=row*MathF.Tau/6+.26f;var dir=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var across=new Vector3(-dir.Y,dir.X,0);
            for(int i=0;i<5;i++){
                float u=(i+1)/5f,at=land+.05f+.055f*i,tall=.7f+.42f*i;
                var root=heart+dir*(reach*u)+across*(.12f*(i%2*2-1));
                var spike=f.Limb($"Spike {row}/{i}",root,root+SZ*tall+dir*(.25f*tall),.3f+.09f*i,(row+i)%2==0?ice:pale,Surface.Mint,kind:Shape.Cone);
                Sprout(spike,at,.09f,.05f);SpUntil(spike,last+.45f+.03f*i,.12f);spike.Lavish=i%2==1&&row%2==1;
                if(i>1){
                    var kid=f.Limb($"Spur {row}/{i}",root+across*.3f,root+across*.42f+SZ*(tall*.5f),.2f,violet,Surface.Mint,kind:Shape.Cone);
                    Sprout(kid,at+.03f,.09f,.05f);SpUntil(kid,last+.45f,.12f);kid.Lavish=true;
                }
            }
            Brief(f.Streak($"Rime {row}",heart,heart+dir*reach,.5f,pale,.7f,Surface.Fracture),land+.04f,.9f,.3f).Lavish=row%2==1;
            // Cold rolls out along the row at knee height and each row's tallest spike catches the light.
            for(int k=0;k<2;k++){
                var fog=f.Light($"Fog {row}/{k}",heart+SZ*.4f,1.6f,k==0?pale:ice,Surface.Smoke,.5f);
                fog.Path.AddRange([heart+SZ*.4f,heart+dir*(reach*(.6f+.4f*k))+SZ*(.5f+.2f*k)]);Brief(fog,land+.05f+.1f*k,.95f,.5f);fog.GrowTo=2.3f;fog.Lavish=k==1;
            }
            Brief(f.Light($"Tip {row}",heart+dir*reach+SZ*2.4f+dir*.6f,1.1f,Colors.White.Lerp(ice,.3f),Surface.Starburst,.9f),land+.36f,.3f,.3f).Lavish=row%2==0;
        }
        Brief(f.Floor("Rime floor",heart,2*reach,deep,Surface.Fracture,.8f),land+.1f,1,.3f);
        var core=f.Light("Heart",heart+SZ*.5f,1.6f,violet,Surface.Corona,.8f);core.StartAt=land;core.Sizes.AddRange([(0,.5f),(.34f,1.6f),(.6f,1)]);SpUntil(core,last+.5f,.2f);
        // When the rows fall, their tips break off and scatter.
        for(int i=0;i<10;i++){
            float a=i*MathF.Tau/10;var from=heart+new Vector3(reach*.8f*MathF.Cos(a),reach*.8f*MathF.Sin(a),1.6f);
            var chip=f.Limb($"Chip {i}",from,from+SZ*.3f,.16f,i%2==0?ice:pale,Surface.Mint,kind:Shape.Cone);
            Arc(chip,from,from+new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),-1.55f),.4f,6);Brief(chip,last+.45f,.4f);chip.SwingDegrees=220;chip.Lavish=i%2==1;
        }
        foreach(int m in c.Marks){
            var foot=W(Places[m]-c.Centre);var chest=HcChest(c,m);
            Brief(f.Light($"Caught {m}",chest,2.2f,Colors.White.Lerp(ice,.4f),Surface.Starburst,.9f),last-.02f,.26f,.3f);
            // A collar of small spikes closes round each foe's feet.
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5;var root=foot+new Vector3(.6f*MathF.Cos(a),.6f*MathF.Sin(a),0);
                var tooth=f.Limb($"Collar {m}/{i}",root,root+SZ*.7f-new Vector3(.2f*MathF.Cos(a),.2f*MathF.Sin(a),0),.24f,i%2==0?pale:violet,Surface.Mint,kind:Shape.Cone);
                Sprout(tooth,last-.03f+.02f*i,.08f,.05f);SpUntil(tooth,last+.6f,.12f);tooth.Lavish=i%2==1;
            }
        }
        f.Lasts(last+1.05f);
        return born+.3f;
    }

    // ── Human Wizard · Arcane Missiles · finned crystal missiles ─────────────
    // Three heavy darts of purple crystal form on a rack of light over the
    // wizard's shoulder, each with a burning core and its own lamp. One by one
    // they kick off the rack, bank along a curving course with sparks and a
    // thick wake behind them, and burst on the enemy. Three more form and follow.
    float F1HcArcaneMissiles(Casting c)
    {
        Color crystal=Rgb(.6f,.3f,.92f),core=Rgb(.97f,.84f,1),fin=Rgb(.3f,.78f,.98f),gilt=Rgb(1,.8f,.35f),haze=Rgb(.35f,.18f,.6f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born;
        c.Beats(formed:born+.3f,act:hit-.34f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var rack=hand+SZ*1.35f-ahead*.6f;
        HcCharge(f,c,hand,crystal,core,last-.34f);
        for(int wave=0;wave<2;wave++)for(int i=0;i<3;i++){
            int m=c.Marks[(i+wave)%c.Marks.Length];var chest=HcChest(c,m)+SZ*(.15f*(i-1));
            var berth=rack+left*((i-1)*1.25f)+SZ*(.3f*(1-Math.Abs(i-1)));
            float form=wave==0?.05f+.08f*i:last-.5f+.06f*i,fly=.26f,landAt=wave==0?last-.22f+.04f*i:last+.04f*i,go=landAt-fly;
            var way=(chest-berth).Normalized();var bend=left*((i-1)*1.5f+(wave==0?.7f:-.7f))+SZ*.9f;
            Vector3 At(float u)=>berth.Lerp(chest,u)+bend*MathF.Sin(u*MathF.PI);
            var dart=f.Hub($"Missile {wave}/{i}",berth);
            dart.Path.Add(berth);dart.PathAt.Add(0);dart.Path.Add(berth);dart.PathAt.Add(go-form);
            for(int j=1;j<=10;j++){float u=j/10f;dart.Path.Add(At(u));dart.PathAt.Add(go-form+fly*u);}
            dart.StartAt=form;
            // It hangs nose down the line and shivers, then follows its own course nose first, rolling.
            dart.Animate=(p,t)=>{
                float u=Math.Clamp((t-(go-form))/fly,0,1);
                var tangent=u<=0?way:(At(Math.Min(1,u+.04f))-At(Math.Max(0,u-.04f))).Normalized();
                var turn=way.Dot(tangent)>.9999f?Basis.Identity:new Basis(new Quaternion(way,tangent));
                p.Node.Basis=turn*new Basis(way,u<=0?.25f*MathF.Sin(t*30):u*9);
            };
            HcLamp(dart,c,crystal,4.5f,2.2f,.1f,landAt-form);
            Piece D(Piece p){On(p,dart);p.StartAt=Math.Max(p.StartAt,form);return SpUntil(p,landAt,.03f);}
            // A long nose, a short tail, a belt, three swept fins and the core that shows through.
            HcSprout(D(f.Limb($"Nose {wave}/{i}",berth-way*.1f,berth+way*1.25f,.62f,crystal,Surface.Mint,kind:Shape.Cone)),form,.12f);
            HcSprout(D(f.Limb($"Tail {wave}/{i}",berth+way*.1f,berth-way*.75f,.6f,crystal*.8f,Surface.Mint,kind:Shape.Cone)),form+.03f,.12f);
            var heart=D(f.Ovoid($"Core {wave}/{i}",berth+way*.1f,way,.4f,1.3f,core,Surface.Plasma,.95f));
            heart.StartAt=form+.07f;heart.UvScroll=new(0,3);heart.Sparks=(core,36,1.6f,1.1f);
            D(f.Add($"Belt {wave}/{i}",Shape.Torus,berth,.32f,.32f,gilt,Surface.Bronze,Aim(way)+new Vector3(90,0,0))).Thickness=.24f;
            for(int k=0;k<3;k++){
                float a=k*MathF.Tau/3;var out_=(left*MathF.Cos(a)+SZ*MathF.Sin(a));
                HcSprout(D(f.Limb($"Fin {wave}/{i}/{k}",berth-way*.3f+out_*.2f,berth-way*1.05f+out_*.75f,.34f,fin,Surface.Mint,kind:Shape.Cone)),form+.06f+.02f*k,.1f);
            }
            D(f.Light($"Halo {wave}/{i}",berth,1.8f,crystal,Surface.Corona,.4f)).StartAt=form+.05f;
            D(f.Light($"Glare {wave}/{i}",berth+way*.9f,1.2f,core,Surface.Starburst,.7f)).StartAt=form+.1f;
            // The kick off the rack, and the wake it leaves hanging.
            Brief(f.Light($"Kick {wave}/{i}",berth,2.8f,core,Surface.Starburst,.9f),go-.02f,.2f,.3f);
            var kick=f.Add($"Kick ring {wave}/{i}",Shape.Torus,berth,.4f,.4f,fin,Surface.Plain,Aim(way)+new Vector3(90,0,0),.8f);
            kick.Thickness=.08f;kick.Segments=20;Brief(kick,go,.3f);kick.GrowTo=3.2f;kick.Lavish=i!=1;
            HcWake(f,$"Wake {wave}/{i}",At,go,fly,5,.85f,crystal,haze);
            // The hit.
            HcBurst(c,Places[m]+Vector3.Up*(SpEyes(m)*.62f),born+landAt,5,wave==1?30:16);
            var shock=f.Add($"Shock {wave}/{i}",Shape.Torus,chest,.4f,.4f,core,Surface.Plain,Aim(way)+new Vector3(90,0,0),.85f);
            shock.Thickness=.07f;shock.Segments=24;Brief(shock,landAt,.34f);shock.GrowTo=4;
            for(int k=0;k<5;k++){
                float a=k*MathF.Tau/5+i;
                var bit=f.Limb($"Splinter {wave}/{i}/{k}",chest,chest+new Vector3(.12f,.2f*MathF.Cos(a),.2f*MathF.Sin(a)),.2f,k%2==0?crystal:fin,Surface.Mint,kind:Shape.Cone);
                Arc(bit,chest,chest+new Vector3(.4f,1.1f*MathF.Cos(a),.8f*MathF.Sin(a)-.8f),.7f,6);Brief(bit,landAt,.4f);bit.SwingDegrees=260;bit.Lavish=k%2==1;
            }
            Brief(f.Light($"Crack {wave}/{i}",chest,2.6f,Colors.White.Lerp(crystal,.35f),Surface.Starburst,.95f),landAt-.02f,.24f,.3f);
        }
        // The rack: a bar, two brackets and a sigil turning behind it.
        var sigil=f.Light("Rack sigil",rack-ahead*.4f,3.2f,crystal,Surface.Sundial,.75f);sigil.SpinDegreesPerSecond=70;sigil.FadeIn=.15f;SpUntil(sigil,last+.1f,.2f);
        SpUntil(f.Limb("Rack bar",rack+left*1.9f-SZ*.45f,rack-left*1.9f-SZ*.45f,.09f,gilt,Surface.Bronze),last+.05f,.1f).FadeIn=.1f;
        for(int k=-1;k<=1;k+=2)SpUntil(f.Limb($"Bracket {k}",rack+left*(k*1.9f)-SZ*.45f,rack+left*(k*1.9f)+SZ*.2f,.12f,gilt,Surface.Bronze,kind:Shape.Cone),last+.05f,.1f).FadeIn=.1f;
        foreach(int m in c.Marks){
            var foot=W(Places[m]-c.Centre);
            Brief(f.Floor($"Struck {m}",foot+SZ*.11f,2.4f,crystal,Surface.Sundial,.8f),last,.8f,.3f).SpinDegreesPerSecond=90;
            var brand=f.Light($"Brand {m}",HcChest(c,m),1.5f,core,Surface.ThunderSigil,.9f);Brief(brand,last+.05f,.7f,1.5f);brand.FlashEvery=.2f;brand.FlashOn=.15f;
            for(int k=0;k<3;k++){var smoke=f.Light($"Arcane smoke {m}/{k}",HcChest(c,m)+SpScatter(k,.3f),1.5f,haze,Surface.Smoke,.5f);Brief(smoke,last+.05f*k,.8f,.5f);smoke.Travel=SZ*.8f;smoke.Lavish=k==1;}
        }
        f.Lasts(last+1.05f);
        return born+.3f;
    }

    // ── Human Wizard · Spellsteal · spectral hand ────────────────────────────
    // A great pale-blue hand forms in front of the wizard, open. It crosses to
    // the target, closes its fingers round a golden coil of the foe's magic,
    // pulls it out and carries it back, and the coil winds down into the wizard.
    float F1HcSpellsteal(Casting c)
    {
        Color ghost=Rgb(.35f,.6f,1),pale=Rgb(.75f,.88f,1),coil=Rgb(1,.8f,.3f),ember=Rgb(1,.55f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.95f),last=hit-born;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1.05f);
        var f=c.Stage(born,c.Centre);
        var (start,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=W(Places[m]-c.Centre);
        var d=(chest-start).Normalized() with{Z=0};d=d.Normalized();var side=new Vector3(-d.Y,d.X,0);
        var grip=chest-d*.75f;float reachAt=last-.3f,closeAt=last,homeAt=last+.5f;
        // The hand faces the foe: palm upright, fingers pointing along d. It goes out, grips, and returns.
        var hand=f.Hub("Hand",start);
        hand.Path.AddRange([start,start,grip,grip,start+SZ*.2f]);hand.PathAt.AddRange([0,reachAt-.22f,reachAt,closeAt+.06f,homeAt]);
        Piece H(Piece p){On(p,hand);p.FadeIn=.12f;return SpUntil(p,homeAt+.25f,.2f);}
        H(f.Ovoid("Palm",start,d,1.15f,.4f,ghost,Surface.Plasma,.75f));
        HcCharge(f,c,start,ghost,pale,reachAt-.22f);
        HcLamp(hand,c,ghost,5,2.8f,.1f,homeAt+.2f);
        HcWake(f,"Reach wake",u=>start.Lerp(grip,u),reachAt-.22f,.22f,5,1.2f,pale,Rgb(.12f,.2f,.5f));
        HcWake(f,"Return wake",u=>grip.Lerp(start+SZ*.2f,u),closeAt+.06f,homeAt-closeAt-.06f,6,1.1f,coil,Rgb(.4f,.25f,.1f));
        HcBurst(c,Places[m]+Vector3.Up*(SpEyes(m)*.62f),born+closeAt,5,18);
        // Sigils are drawn out of the foe into the closing fist.
        for(int i=0;i<5;i++){
            var rune=f.Light($"Drawn rune {i}",chest+SpScatter(i,.35f),.5f,i%2==0?coil:pale,Surface.ThunderSigil,.95f);
            rune.Path.AddRange([chest+SpScatter(i,.35f),grip+d*.3f+SZ*.2f]);Brief(rune,closeAt-.14f+.03f*i,.2f,1.6f);rune.SpinDegreesPerSecond=260;rune.Lavish=i%2==1;
        }
        H(f.Limb("Wrist",start-d*.2f-SZ*.5f,start-d*.9f-SZ*.9f,.4f,ghost,Surface.Plasma,.55f,Shape.Cone));
        H(f.Add("Cuff",Shape.Torus,start-d*.3f-SZ*.55f,.3f,.3f,coil,Surface.Bronze,Aim(d))).Thickness=.16f;
        for(int i=0;i<4;i++){
            float y=(i-1.5f)*.29f,len=.78f-.08f*Math.Abs(i-1.5f);
            var knuckle=start+d*.1f+side*y+SZ*.38f;
            // Two joints a finger. Each curls toward the palm when the hand closes.
            var first=H(f.Hub($"Knuckle {i}",knuckle));
            first.Hinge=side;first.Turn.AddRange([(0,-20),(reachAt,-28),(closeAt-.06f,-28),(closeAt,62),(homeAt,58)]);
            On(SpUntil(f.Limb($"Finger {i}a",knuckle,knuckle+SZ*len*.55f+d*.06f,.24f,pale,Surface.Plasma,.8f),homeAt+.25f,.2f),first).FadeIn=.12f;
            var second=On(f.Hub($"Joint {i}",knuckle+SZ*len*.55f+d*.06f),first);
            second.Hinge=side;second.Turn.AddRange([(0,-10),(closeAt-.06f,-12),(closeAt,70),(homeAt,66)]);
            On(SpUntil(f.Limb($"Finger {i}b",knuckle+SZ*len*.55f+d*.06f,knuckle+SZ*len+d*.12f,.2f,pale,Surface.Plasma,.8f,Shape.Cone),homeAt+.25f,.2f),second).FadeIn=.12f;
        }
        var thumbRoot=start+d*.05f-side*.52f+SZ*.05f;
        var thumb=H(f.Hub("Thumb",thumbRoot));
        thumb.Hinge=SZ;thumb.Turn.AddRange([(0,-25),(closeAt-.06f,-30),(closeAt,45),(homeAt,40)]);
        On(SpUntil(f.Limb("Thumb bone",thumbRoot,thumbRoot-side*.3f+d*.3f+SZ*.2f,.2f,pale,Surface.Plasma,.8f,Shape.Cone),homeAt+.25f,.2f),thumb).FadeIn=.12f;
        H(f.Light("Hand glow",start,2.4f,ghost,Surface.Corona,.4f));
        // The foe's magic: a coil of three turns that shows in its chest, is gripped and leaves with the hand.
        var prize=f.Hub("Coil",chest);
        prize.Path.AddRange([chest,chest,start+d*.75f+SZ*.2f,W(c.Source-c.Centre)+SZ*.9f]);prize.PathAt.AddRange([0,closeAt+.06f,homeAt,homeAt+.25f]);
        prize.StartAt=reachAt-.1f;
        for(int k=0;k<3;k++){
            var turn=On(f.Add($"Turn {k}",Shape.Torus,chest+SZ*(.2f*(k-1)),.3f-.07f*k,.3f,k==1?ember:coil,Surface.Bronze,new(15*k,0,25*k)),prize);
            turn.Thickness=.2f;turn.Segments=18;turn.SpinDegreesPerSecond=280-90*k;Sprout(turn,reachAt-.1f+.04f*k,.12f);SpUntil(turn,homeAt+.3f,.1f);
        }
        var shine=SpUntil(On(f.Light("Coil light",chest,1.6f,coil,Surface.Corona,.7f),prize),homeAt+.3f,.1f);
        shine.StartAt=reachAt-.1f;shine.Sparks=(coil,36,1.3f,1.1f);
        HcLamp(prize,c,coil,4.5f,3,.1f,homeAt+.3f-(reachAt-.1f));
        // Where it is torn out, and what stays behind.
        Brief(f.Light("Torn",chest,2.6f,Colors.White.Lerp(coil,.4f),Surface.Starburst,.9f),closeAt-.02f,.26f,.3f);
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5;
            var fleck=f.Limb($"Fleck {i}",chest,chest+new Vector3(.1f,.14f*MathF.Cos(a),.14f*MathF.Sin(a)),.1f,i%2==0?coil:ember,Surface.Bronze,kind:Shape.Cone);
            Arc(fleck,chest,foot+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.05f),.7f,6);Brief(fleck,closeAt,.4f);fleck.SwingDegrees=220;fleck.Lavish=i%2==1;
        }
        var hollow=f.Floor("Hollow",foot+SZ*.11f,2.1f,ghost,Surface.Accretion,.7f);Brief(hollow,closeAt,.8f,.3f);hollow.SpinDegreesPerSecond=-120;
        Brief(f.Streak("Drawn line",chest,start,.2f,coil,.5f),closeAt+.05f,.5f,.5f).Lavish=true;
        // The coil winds down into the wizard.
        var home=W(c.Source-c.Centre);
        for(int k=0;k<3;k++){
            var wind=f.Add($"Wind {k}",Shape.Torus,home+SZ*1.9f,.5f,.5f,coil,Surface.Plain,default,.8f);
            wind.Thickness=.08f;wind.Segments=22;Brief(wind,homeAt+.2f+.08f*k,.45f);wind.Travel=-SZ*1.7f;wind.SpinDegreesPerSecond=300;wind.Lavish=k==1;
        }
        Brief(f.Floor("Kept",home+SZ*.11f,2,coil,Surface.Wave,.8f),homeAt+.3f,.5f,.4f);
        f.Lasts(last+1.1f);
        return born+.3f;
    }
}
