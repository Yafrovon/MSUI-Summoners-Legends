using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells (quality rule 17): eight builders for moves that are thrown, breathed, shouted or reached out with,
// where nothing rises from the floor. A move's own look is a SpLook: three colours, three paint surfaces, a size,
// an arc and the small things its icon shows (smoke, leaves, bubbles, a moon behind a howl). The 136 moves that
// use them are in SculptedCastsA.cs to SculptedCastsD.cs.
public partial class Valley
{
    /// <summary>The small things that travel with a spell or hang where it lands.</summary>
    [Flags] enum SpFx{None=0,Moon=1,Smoke=2,Sparks=4,Leaves=8,Feathers=16,Snow=32,Drips=64,Lightning=128,Bubbles=256,Flames=512,
        Notes=1024,Runes=2048,Sand=4096,Eye=8192,Rocks=16384,Bats=32768,Skull=65536,Stars=1<<17,Web=1<<18,Light=1<<19,
        /// <summary>The missile is a solid shaft with a point: an arrow, a spike, a dart, a crystal.</summary>
        Shafts=1<<20}
    /// <summary>One move's look. Head paints the missile or ring, Trail what follows it and Hit what it leaves.</summary>
    readonly record struct SpLook(Color Main,Color Core,Color Third,Surface Head,Surface Trail,Surface Hit,float Size,float Arc,SpFx Fx);
    enum SpAim{Foes,One,Party}
    enum SpHeal{Beam,Rain,Spiral}

    static Vector3 SpScatter(int i,float r)=>new(r*MathF.Cos(i*2.4f),r*MathF.Sin(i*2.4f),r*.6f*MathF.Sin(i*1.7f));

    // The small things of a look, n of each kind it has, born around a point and drifting one way.
    void SpMotes(Sculpt f,string name,Vector3 at,Vector3 drift,float start,float lasts,SpLook k,int n=4,float spread=.5f)
    {
        void Each(SpFx fx,Func<int,Vector3,Piece> make){
            if(!k.Fx.HasFlag(fx))return;
            for(int i=0;i<n;i++){
                var p=make(i,at+SpScatter(i+(int)fx%7,spread));
                Brief(p,start+.035f*i,Math.Max(.2f,lasts-.035f*i),.5f);
                p.Travel=drift+SpScatter(i+3,spread*.6f);p.Lavish=i%2==1;
            }
        }
        Each(SpFx.Smoke,(i,p)=>{var s=f.Light($"{name} smoke {i}",p,.8f,k.Third,Surface.Smoke,.55f);if(i%2==0)s.Blend=Blend.Alpha;return s;});
        Each(SpFx.Sparks,(i,p)=>f.Light($"{name} spark {i}",p,.34f,k.Core,Surface.Spark,.95f));
        Each(SpFx.Leaves,(i,p)=>{var s=f.Light($"{name} leaf {i}",p,.42f,k.Third,Surface.Leaf,.9f);s.SwingDegrees=160;return s;});
        Each(SpFx.Feathers,(i,p)=>{var s=f.Light($"{name} feather {i}",p,.46f,k.Third,Surface.Feather,.9f);s.SwingDegrees=120;return s;});
        Each(SpFx.Snow,(i,p)=>f.Light($"{name} flake {i}",p,.26f,Rgb(.85f,.92f,1),Surface.Spark,.9f));
        Each(SpFx.Drips,(i,p)=>f.Ovoid($"{name} drop {i}",p,SZ,.12f,.22f,k.Main,Surface.Mint));
        Each(SpFx.Bubbles,(i,p)=>{var s=f.Add($"{name} bubble {i}",Shape.Torus,p,.16f+.04f*(i%3),.2f,k.Core,Surface.Plain,default,.75f);s.Thickness=.14f;s.Segments=14;s.Facing=Facing.FaceCamera;return s;});
        Each(SpFx.Flames,(i,p)=>f.Light($"{name} flame {i}",p,.5f,i%2==0?k.Main:k.Core,Surface.Flame,.9f));
        Each(SpFx.Notes,(i,p)=>{var s=f.Limb($"{name} note {i}",p,p+SZ*.26f,.16f,k.Third,Surface.Bronze,kind:Shape.Cone);s.SwingDegrees=90;return s;});
        Each(SpFx.Runes,(i,p)=>{var s=f.Light($"{name} rune {i}",p,.4f,k.Core,Surface.ThunderSigil,.9f);s.SpinDegreesPerSecond=140;return s;});
        Each(SpFx.Sand,(i,p)=>f.Light($"{name} grit {i}",p,.7f,Rgb(.72f,.6f,.36f),Surface.Smoke,.5f));
        Each(SpFx.Rocks,(i,p)=>{var s=f.Ovoid($"{name} chip {i}",p,SX,.16f,.2f,Rgb(.4f,.38f,.36f),Surface.Runestone);s.SwingDegrees=220;return s;});
        Each(SpFx.Bats,(i,p)=>{var s=f.Limb($"{name} bat {i}",p,p+new Vector3(.1f,.26f,.08f),.2f,Rgb(.1f,.08f,.12f),Surface.Runestone,kind:Shape.Cone);s.SwingDegrees=200;return s;});
        Each(SpFx.Stars,(i,p)=>{var s=f.Light($"{name} star {i}",p,.4f,k.Core,Surface.Starburst,.95f);s.SpinDegreesPerSecond=220;return s;});
        Each(SpFx.Web,(i,p)=>f.Light($"{name} thread {i}",p,.5f,Rgb(.8f,.8f,.84f),Surface.Web,.85f));
        Each(SpFx.Light,(i,p)=>f.Streak($"{name} beam {i}",p-SZ*.2f,p+SZ*.7f,.2f,k.Core,.7f));
    }
    // What a look puts at the caster while the spell gathers: an eye, a skull, a moon behind a howl.
    void SpOmens(Sculpt f,Vector3 hand,float until,SpLook k,Casting c)
    {
        if(k.Fx.HasFlag(SpFx.Eye)){
            var eye=f.Light("Omen eye",hand+SZ*.5f,.9f,k.Core,Surface.Iris,.95f);
            eye.Sizes.AddRange([(0,.1f),(.15f,1),(until-.1f,1.2f),(until,.2f)]);SpUntil(eye,until,.08f);
        }
        if(k.Fx.HasFlag(SpFx.Skull)){
            var at=hand+SZ*.55f;
            SpUntil(f.Ovoid("Omen skull",at,SZ,.42f,.5f,Rgb(.6f,.58f,.5f),Surface.Ivory),until,.1f);
            for(int e=-1;e<=1;e+=2)SpUntil(f.Ovoid($"Omen socket {e}",at+new Vector3(.16f,e*.1f,.04f),SX,.12f,.06f,Rgb(.05f,.04f,.05f),Surface.Runestone),until,.1f);
        }
        if(k.Fx.HasFlag(SpFx.Moon)){
            // A pale disc behind and above the caster for as long as the call lasts.
            var back=W(c.Source-c.Facing.Normalized()*1.6f-c.Centre)+SZ*3.2f;
            var moon=f.Light("Omen moon",back,3.2f,k.Third,Surface.Corona,.55f);moon.FadeIn=.25f;SpUntil(moon,until+.5f,.4f);
            SpUntil(f.Light("Omen moon face",back,1.9f,Rgb(.92f,.92f,.86f),Surface.Sundial,.5f),until+.5f,.4f).FadeIn=.25f;
        }
    }
    // Where a unit's own mouth is, on an unturned stage about the marks' centre.
    Vector3 SpMouth(Casting c)=>W(c.Source+K9Dir(c)*.35f-c.Centre)+SZ*SpEyes(c.Who.Id);

    // A solid pointed missile that flies straight from a to b: shaft, head and a short wake.
    static void SpShaft(Sculpt f,string name,Vector3 a,Vector3 b,float go,float fly,SpLook k)
    {
        var d=(b-a).Normalized();
        var head=f.Limb(name+" point",a,a+d*.5f,k.Size*.5f,k.Core,Surface.Mint,kind:Shape.Cone);
        head.Path.AddRange([a,b]);Brief(head,go,fly);head.FadeOut=.03f;
        var shaft=f.Limb(name+" shaft",a-d*.7f,a,k.Size*.18f,k.Main,Surface.Plank);
        shaft.Path.AddRange([a-d*.7f,b-d*.7f]);Brief(shaft,go,fly);shaft.FadeOut=.03f;
        Brief(f.Streak(name+" wake",a,b,k.Size*.7f,k.Third,.5f,k.Trail),go+fly*.4f,fly,.5f).Lavish=true;
    }

    // ── Bolt: one missile from the hand to one foe ───────────────────────────
    float SpBoltCast(Casting c,SpLook k,float lead=.62f)=>SpCast(c,lead,(f,hand,hit)=>{
        var glow=f.Light("Charge glow",hand,k.Size*2.6f,k.Main,Surface.Corona,.6f);
        glow.Sizes.AddRange([(0,.3f),(hit-.24f,1),(hit-.18f,.2f)]);SpUntil(glow,hit-.16f,.05f);
        var seed=f.Light("Charge",hand,k.Size*1.4f,k.Core,k.Head,.95f);
        seed.Sizes.AddRange([(0,.2f),(hit-.24f,1)]);seed.SpinDegreesPerSecond=220;SpUntil(seed,hit-.2f,.03f);
        SpMotes(f,"Gather",hand,SZ*.4f,.04f,Math.Max(.2f,hit-.3f),k,3,.3f);
        SpOmens(f,hand,hit-.2f,k,c);
    },(f,m,foot,hit,hand)=>{
        var chest=foot+SZ*(SpEyes(m)*.62f);
        const float fly=.2f;float go=hit-fly;
        if(k.Fx.HasFlag(SpFx.Lightning)){
            SpBolt(f,$"Strike {m}",hand,chest,hit-.04f,k.Core,.5f);
            SpBolt(f,$"Restrike {m}",hand+SZ*.2f,chest+SZ*.15f,hit+.09f,k.Main,.34f);
        }else if(k.Fx.HasFlag(SpFx.Shafts))SpShaft(f,$"Shaft {m}",hand,chest,go,fly,k);
        else if(k.Fx.HasFlag(SpFx.Eye)){
            // A gaze: no missile. Two beams hold from the eye to the foe and a ring runs down them.
            var eye=hand+SZ*.5f;
            for(int e=-1;e<=1;e+=2){
                var beam=f.Streak($"Gaze {m}/{e}",eye+new Vector3(0,e*.14f,0),chest+new Vector3(0,e*.1f,0),k.Size*.7f,e>0?k.Core:k.Main,.85f,Surface.Edge);
                Brief(beam,hit-.3f,.55f,.4f);beam.FlashEvery=.08f;beam.FlashOn=.06f;
            }
            for(int i=0;i<3;i++){
                var ring=f.Light($"Gaze ring {m}/{i}",eye,k.Size*1.2f,k.Third,Surface.Wave,.8f);
                ring.Path.AddRange([eye,chest]);Brief(ring,hit-.3f+.08f*i,.22f,.6f);ring.Lavish=i==1;
            }
        }else if(k.Fx.HasFlag(SpFx.Smoke)){
            // A curse: two heads wind round each other on the way and smoke hangs where they passed.
            var d=chest-hand;var side=new Vector3(-d.Y,d.X,0);side=side.LengthSquared()<1e-4f?SX:side.Normalized();
            for(int e=-1;e<=1;e+=2){
                var head=f.Light($"Curse {m}/{e}",hand,k.Size*1.3f,e>0?k.Core:k.Main,k.Head,.95f);
                for(int j=0;j<=8;j++){float u=j/8f;head.Path.Add(hand+d*u+side*(e*.42f*MathF.Sin(u*MathF.Tau*1.5f))+SZ*(e*.3f*MathF.Cos(u*MathF.Tau*1.5f)*MathF.Sin(u*MathF.PI)));}
                Brief(head,go-.08f,fly+.08f);head.FadeOut=.04f;head.SpinDegreesPerSecond=300;
            }
            for(int i=1;i<=4;i++){
                var puff=f.Light($"Curse smoke {m}/{i}",hand+d*(i/5f),k.Size*1.5f,k.Third,Surface.Smoke,.55f);
                Brief(puff,go-.08f+(fly+.08f)*i/5f,.5f,.5f);puff.Travel=SZ*.4f;if(i%2==0)puff.Blend=Blend.Alpha;puff.Lavish=i%2==1;
            }
        }else{
            var head=f.Light($"Head {m}",hand,k.Size*1.6f,k.Core,k.Head,.95f);
            if(k.Arc>0)Arc(head,hand,chest,k.Arc,8);else head.Path.AddRange([hand,chest]);
            Brief(head,go,fly);head.FadeOut=.04f;head.SpinDegreesPerSecond=260;
            SpMissile(f,$"Body {m}",hand,chest,go,fly,k.Main,k.Size*.75f,k.Arc);
            Brief(f.Streak($"Trail {m}",hand,chest,k.Size*1.1f,k.Third,.6f,k.Trail),go+fly*.4f,fly+.1f,.5f);
            for(int i=1;i<=3;i++)SpMotes(f,$"Wake {m}/{i}",hand.Lerp(chest,i/4f)+SZ*(4*i/4f*(1-i/4f)*k.Arc),SZ*.25f,go+fly*i/4f,.4f,k,1,.12f);
        }
        Brief(f.Light($"Burst {m}",chest,2.6f,Colors.White.Lerp(k.Core,.5f),k.Hit,.9f),hit-.02f,.28f,.3f);
        Brief(f.Floor($"Burst ring {m}",foot+SZ*.11f,1.9f,k.Main,Surface.Wave,.8f),hit,.5f,.4f);
        SpMotes(f,$"Spill {m}",chest,SZ*.7f,hit,.7f,k,4,.4f);
        var mark=f.Light($"Mark {m}",chest,k.Size*1.5f,k.Main,k.Head,.85f);
        Brief(mark,hit+.04f,.8f,1.6f);mark.FlashEvery=.24f;mark.FlashOn=.18f;
    });

    // ── Volley: missiles in two waves across every foe ───────────────────────
    float SpVolleyCast(Casting c,SpLook k,bool rain=false,float lead=.9f)=>SpCast(c,lead,(f,hand,hit)=>{
        for(int i=0;i<3;i++){
            var ready=f.Light($"Ready {i}",hand+SpScatter(i,.45f),k.Size*1.2f,k.Core,k.Head,.95f);
            Sprout(ready,.08f+.07f*i,.15f);SpUntil(ready,hit-.5f+.05f*i,.04f);ready.SpinDegreesPerSecond=180;
        }
        Brief(f.Light("Ready glow",hand,k.Size*3,k.Main,Surface.Corona,.55f),.05f,Math.Max(.2f,hit-.45f),.4f);
        SpOmens(f,hand,hit-.4f,k,c);
    },(f,m,foot,hit,hand)=>{
        var chest=foot+SZ*(SpEyes(m)*.62f);
        for(int wave=0;wave<2;wave++){
            float land=wave==0?hit-.2f:hit,fly=.22f;
            for(int i=0;i<3;i++){
                var from=rain?chest+new Vector3(-1.4f+.5f*i,.5f*(i-1),4.2f):hand+SpScatter(i+wave,.4f);
                var to=chest+new Vector3(0,.22f*(i-1),.2f*(i-1));
                float go=land-fly+.03f*i;
                if(k.Fx.HasFlag(SpFx.Shafts)){SpShaft(f,$"Shaft {m}/{wave}/{i}",from,to,go,fly,k);continue;}
                var head=f.Light($"Dart {m}/{wave}/{i}",from,k.Size*1.1f,k.Core,k.Head,.95f);
                if(!rain&&k.Arc>0)Arc(head,from,to,k.Arc*(.7f+.3f*i),8);else head.Path.AddRange([from,to]);
                Brief(head,go,fly);head.FadeOut=.04f;head.Lavish=i==1&&wave==0;
                Brief(f.Streak($"Dart trail {m}/{wave}/{i}",from,to,k.Size*.8f,i%2==0?k.Main:k.Third,.6f,k.Trail),go+fly*.35f,fly,.5f).Lavish=i!=1;
            }
            Brief(f.Light($"Volley hit {m}/{wave}",chest,1.9f+.5f*wave,Colors.White.Lerp(k.Core,.5f),k.Hit,.85f),land-.02f,.24f,.3f);
            SpMotes(f,$"Volley spill {m}/{wave}",chest,SZ*.6f,land,.5f,k,2,.35f);
        }
        Brief(f.Floor($"Volley ring {m}",foot+SZ*.11f,2,k.Main,Surface.Wave,.8f),hit,.5f,.4f);
    });

    // ── Nova: an orb is thrown among the foes and bursts in a ring ───────────
    float SpNovaCast(Casting c,SpLook k,float lead=.9f)=>SpCast(c,lead,(f,hand,hit)=>{
        var heart=new Vector3(0,0,1.1f);float burst=hit-.06f;
        var orb=f.Light("Orb",hand,k.Size*2,k.Core,k.Head,.95f);
        orb.Path.AddRange([hand,hand,heart]);orb.PathAt.AddRange([0,burst-.24f,burst]);
        orb.Sizes.AddRange([(0,.2f),(burst-.24f,1),(burst,1.4f)]);orb.SpinDegreesPerSecond=240;SpUntil(orb,burst,.03f);
        Brief(f.Streak("Orb trail",hand,heart,k.Size,k.Third,.6f,k.Trail),burst-.16f,.3f,.5f);
        SpOmens(f,hand,burst-.24f,k,c);
        float reach=c.Spread*2.2f;
        for(int i=0;i<2;i++){
            var ring=f.Add($"Nova ring {i}",Shape.Torus,new(0,0,.3f+.5f*i),.5f,.5f,i==0?k.Main:k.Core,Surface.Plain,default,.85f);
            ring.Thickness=.05f;ring.Segments=40;Brief(ring,burst+.05f*i,.5f,1);ring.GrowTo=reach;
        }
        Brief(f.Floor("Nova floor",new(0,0,.1f),c.Spread*2.3f,k.Main,k.Hit,.85f),burst,.8f,.25f);
        Brief(f.Light("Nova flash",heart,c.Spread*2,Colors.White.Lerp(k.Core,.4f),Surface.Starburst,.9f),burst-.02f,.3f,.3f);
        // Shards fly outward and fall.
        for(int i=0;i<10;i++){
            float a=i*MathF.Tau/10;
            var shard=f.Limb($"Shard {i}",heart,heart+new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.1f),.14f,i%2==0?k.Main:k.Core,Surface.Mint,kind:Shape.Cone);
            Arc(shard,heart,new(c.Spread*MathF.Cos(a),c.Spread*MathF.Sin(a),.1f),.8f,6);Brief(shard,burst,.4f);shard.SwingDegrees=200;shard.Lavish=i%2==1;
        }
        SpMotes(f,"Nova",heart,SZ*.8f,burst,.8f,k,5,c.Spread*.7f);
    },(f,m,foot,hit,hand)=>{
        var chest=foot+SZ*(SpEyes(m)*.62f);
        Brief(f.Light($"Caught {m}",chest,2,Colors.White.Lerp(k.Core,.5f),k.Hit,.85f),hit-.02f,.26f,.3f);
        var cling=f.Light($"Cling {m}",chest,k.Size*2,k.Main,k.Head,.8f);Brief(cling,hit+.03f,.8f,1.4f);cling.FlashEvery=.26f;cling.FlashOn=.2f;
    });

    // ── Blast: a gust, wave, spray or touch pushed from the caster ───────────
    float SpBlastCast(Casting c,SpLook k,SpAim aim,float lead=.9f)=>SpCast(c,lead,(f,hand,hit)=>{
        Brief(f.Light("Draw",hand,k.Size*3,k.Main,Surface.Corona,.55f),.05f,Math.Max(.2f,hit-.3f),.4f);
        SpMotes(f,"Draw",hand,SZ*.3f,.05f,Math.Max(.2f,hit-.35f),k,3,.5f);
        SpOmens(f,hand,hit-.25f,k,c);
        if(aim==SpAim.One)return;
        // One broad front for the whole line, from behind the caster to past the far side.
        var dir=aim==SpAim.Party?W(c.Facing.Normalized()):(new Vector3(0,0,1.1f)-hand).Normalized() with{Z=0};
        var start=aim==SpAim.Party?-dir*(c.Spread+1.6f)+SZ*1.1f:hand;
        var end=dir*(c.Spread+1.4f)+SZ*1.1f;
        var side=new Vector3(-dir.Y,dir.X,0);
        for(int i=-2;i<=2;i++){
            var band=f.Streak($"Front {i}",start+side*(i*.55f)+SZ*(.12f*Math.Abs(i)),end+side*(i*.9f),k.Size*1.8f,i%2==0?k.Main:k.Core,.6f,k.Trail);
            Brief(band,hit-.3f+.03f*Math.Abs(i),.5f,.5f);band.Lavish=Math.Abs(i)==1;
        }
        SpMotes(f,"Carried",start,(end-start)*1.1f,hit-.3f,.6f,k,6,.9f);
    },(f,m,foot,hit,hand)=>{
        var chest=foot+SZ*(SpEyes(m)*.62f);
        if(aim==SpAim.Party){
            Brief(f.Floor($"Borne {m}",foot+SZ*.1f,2.2f,k.Main,Surface.Wave,.8f),hit,.5f,.4f);
            var lift=f.Streak($"Lift {m}",foot+SZ*.2f,foot+SZ*2.2f,.6f,k.Core,.65f,k.Trail);Brief(lift,hit+.02f,.45f,.5f);
            Brief(f.Light($"Quick {m}",chest,1.7f,k.Core,k.Hit,.7f),hit+.02f,.4f,.4f);
            SpMotes(f,$"Borne {m}",foot+SZ*.4f,SZ*1.2f+W(c.Facing.Normalized())*.6f,hit,.6f,k,2,.4f);
            return;
        }
        if(aim==SpAim.One){
            // A cone of spray at one foe, and its ward bursts off it in shards.
            var d=chest-hand;var side=new Vector3(-d.Y,d.X,0);side=side.LengthSquared()<1e-4f?SX:side.Normalized();
            for(int i=-2;i<=2;i++){
                var jet=f.Streak($"Jet {m}/{i}",hand,chest+side*(i*.26f)+SZ*(.1f*i),k.Size*1.4f,i%2==0?k.Main:k.Core,.7f,k.Trail);
                Brief(jet,hit-.26f+.02f*Math.Abs(i),.36f,.5f);jet.Lavish=Math.Abs(i)==2;
            }
            SpMotes(f,$"Sprayed {m}",hand,d,hit-.26f,.32f,k,4,.3f);
            var ahead=-d.Normalized() with{Z=0};
            var pane=f.Ovoid($"Ward {m}",chest+ahead*.6f,ahead,1.2f,.12f,Rgb(.75f,.85f,1),Surface.Plain,.45f);
            Brief(Sprout(pane,hit-.4f,.12f),hit-.4f,.4f,.3f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6;
                var shard=f.Limb($"Ward shard {m}/{i}",chest+ahead*.6f,chest+ahead*.6f+new Vector3(.1f,.2f*MathF.Cos(a),.2f*MathF.Sin(a)),.2f,Rgb(.7f,.8f,1),Surface.Mint,kind:Shape.Cone);
                Arc(shard,chest+ahead*.6f,foot+new Vector3(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.1f)-ahead*.5f,.9f,6);Brief(shard,hit,.42f);shard.SwingDegrees=260;shard.Lavish=i%2==1;
            }
        }
        Brief(f.Light($"Struck {m}",chest,2.4f,Colors.White.Lerp(k.Core,.5f),k.Hit,.88f),hit-.02f,.26f,.3f);
        Brief(f.Floor($"Scoured {m}",foot+SZ*.1f,2.1f,k.Main,Surface.Wave,.8f),hit,.5f,.4f);
        SpMotes(f,$"Flung {m}",chest,(chest-hand).Normalized()*1.4f+SZ*.3f,hit,.6f,k,3,.4f);
    });

    // ── Voice: the unit itself calls, and the call washes over its side or the foe ──
    float SpVoiceCast(Casting c,SpLook k,bool foes=false,float lead=.9f)=>SpCast(c,lead,(f,hand,hit)=>{
        var mouth=SpMouth(c);
        float[] beats=[hit-.44f,hit-.22f,hit];
        for(int i=0;i<3;i++){
            // Each call is a ring that leaves the mouth and a line thrown up at the sky.
            var ring=f.Light($"Call {i}",mouth,.7f,i==2?k.Core:k.Main,k.Head,.85f);
            Brief(ring,beats[i],.5f,.3f);ring.GrowTo=5+i;ring.Lavish=i==1;
            var up=f.Streak($"Sky {i}",mouth,mouth+new Vector3(.3f,0,2.2f+.4f*i),k.Size*1.3f,k.Third,.55f,k.Trail);
            Brief(up,beats[i],.4f,.5f);up.Lavish=i==0;
            var wash=f.Floor($"Wash {i}",mouth with{Z=.1f},2,i==2?k.Core:k.Main,Surface.Wave,.7f);
            Brief(wash,beats[i]+.04f,.5f,.3f);wash.GrowTo=4+i;wash.Lavish=i<2;
        }
        Brief(f.Light("Throat",mouth,k.Size*2.6f,k.Core,Surface.Corona,.6f),hit-.5f,.75f,.5f);
        SpMotes(f,"Breath",mouth,(foes?(new Vector3(0,0,1)-mouth).Normalized():SZ)*1.2f,hit-.4f,.8f,k,4,.3f);
        SpOmens(f,hand,hit+.3f,k,c);
    },(f,m,foot,hit,hand)=>{
        var chest=foot+SZ*(SpEyes(m)*.62f);
        Brief(f.Floor($"Reached {m}",foot+SZ*.1f,2.3f,k.Main,Surface.Wave,.8f),hit,.5f,.4f);
        Brief(f.Light($"Roused {m}",chest,1.9f,foes?Colors.White.Lerp(k.Core,.5f):k.Core,k.Hit,.72f),hit+.02f,.4f,.4f);
        if(!foes){var lift=f.Streak($"Stirred {m}",foot+SZ*.2f,foot+SZ*2.2f,.6f,k.Main,.6f);Brief(lift,hit+.03f,.45f,.5f);lift.Lavish=true;}
        SpMotes(f,$"Echo {m}",chest,SZ*.8f,hit+.02f,.6f,k,2,.4f);
    });

    // ── Drain: a line fastens on the foe and what it holds runs back ─────────
    float SpDrainCast(Casting c,SpLook k,float lead=.9f)=>SpCast(c,lead,(f,hand,hit)=>{
        var gain=f.Light("Gain",hand,k.Size*2,k.Core,Surface.Corona,.7f);
        gain.Sizes.AddRange([(0,.3f),(hit,1),(hit+.5f,2.2f),(hit+.8f,1)]);SpUntil(gain,hit+.85f,.2f);
        SpOmens(f,hand,hit+.4f,k,c);
    },(f,m,foot,hit,hand)=>{
        var chest=foot+SZ*(SpEyes(m)*.62f);var d=chest-hand;
        var side=new Vector3(-d.Y,d.X,0);side=side.LengthSquared()<1e-4f?SX:side.Normalized();
        Vector3 P(float u,int s)=>hand+d*u+side*(s*.4f*MathF.Sin(u*MathF.PI))+SZ*(.35f*MathF.Sin(u*MathF.PI));
        for(int s=-1;s<=1;s+=2)for(int i=0;i<6;i++){
            float at=hit-.34f+.045f*i;
            var strand=f.Streak($"Strand {m}/{s}/{i}",P(i/6f,s),P((i+1)/6f,s),k.Size*.9f,s>0?k.Main:k.Third,.75f,k.Trail);
            Brief(strand,at,hit+.8f-at,.3f);strand.Lavish=s>0&&i%2==1;
        }
        for(int n=0;n<4;n++){
            var bead=f.Light($"Taken {m}/{n}",chest,k.Size*1.3f,k.Core,k.Head,.95f);
            for(int j=0;j<=6;j++)bead.Path.Add(P(1-j/6f,n%2*2-1));
            Brief(bead,hit+.03f+.15f*n,.34f);bead.SpinDegreesPerSecond=240;bead.Lavish=n%2==1;
        }
        Brief(f.Light($"Latched {m}",chest,2.3f,Colors.White.Lerp(k.Core,.5f),k.Hit,.85f),hit-.02f,.26f,.3f);
        var sink=f.Floor($"Sink {m}",foot+SZ*.1f,2.1f,k.Third,Surface.Accretion,.7f);Brief(sink,hit,.85f,.4f);sink.SpinDegreesPerSecond=-110;
        SpMotes(f,$"Pulled {m}",chest,-d*.5f,hit+.05f,.6f,k,3,.3f);
    });

    // ── Mist: a cloud or breath that rolls out and settles on the enemy ──────
    float SpMistCast(Casting c,SpLook k,float lead=.9f)=>SpCast(c,lead,(f,hand,hit)=>{
        var heart=new Vector3(0,0,.9f);
        for(int i=0;i<4;i++){
            var well=f.Light($"Well {i}",hand+SpScatter(i,.3f),k.Size*2.2f,i%2==0?k.Main:k.Third,Surface.Smoke,.6f);
            Brief(well,.05f+.06f*i,Math.Max(.2f,hit-.4f),.4f);if(i%2==1)well.Blend=Blend.Alpha;well.SpinDegreesPerSecond=60;
        }
        // The bank rolls to the middle of the line and spreads.
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;
            var puff=f.Light($"Bank {i}",hand,k.Size*2.6f,i%2==0?k.Main:k.Third,Surface.Smoke,.62f);
            puff.Path.AddRange([hand,hand.Lerp(heart,.6f)+SZ*.3f,heart+new Vector3(c.Spread*.7f*MathF.Cos(a),c.Spread*.7f*MathF.Sin(a),.2f*MathF.Sin(a*2))]);
            Brief(puff,hit-.45f+.03f*i,.9f,.6f);puff.GrowTo=1.6f;if(i%3==0)puff.Blend=Blend.Alpha;puff.Lavish=i%2==1;
        }
        var stain=f.Floor("Stain",new(0,0,.1f),c.Spread*2.1f,k.Main,Surface.Accretion,.65f);Brief(stain,hit-.1f,.95f,.3f);stain.SpinDegreesPerSecond=40;
        SpMotes(f,"Borne",hand,(heart-hand)*1.05f,hit-.42f,.6f,k,5,.5f);
        SpOmens(f,hand,hit-.3f,k,c);
    },(f,m,foot,hit,hand)=>{
        var chest=foot+SZ*(SpEyes(m)*.62f);
        for(int i=0;i<3;i++){
            var haze=f.Light($"Haze {m}/{i}",chest+SpScatter(i,.35f),1.5f,i==1?k.Third:k.Main,Surface.Smoke,.6f);
            Brief(haze,hit-.03f+.05f*i,.85f,.5f);haze.Travel=SZ*.4f;if(i==1)haze.Blend=Blend.Alpha;haze.Lavish=i==2;
        }
        Brief(f.Light($"Sickened {m}",chest,1.9f,k.Core,k.Hit,.7f),hit-.02f,.3f,.3f);
        SpMotes(f,$"Clinging {m}",chest,SZ*.5f,hit,.75f,k,3,.4f);
    });

    // ── Ray: light, rain or a rising spiral from the healer to each ally ─────
    float SpRayCast(Casting c,SpLook k,SpHeal how,float lead=.9f)=>SpCast(c,lead,(f,hand,hit)=>{
        var palm=f.Light("Palms",hand,k.Size*2.4f,k.Core,Surface.Corona,.7f);
        palm.Sizes.AddRange([(0,.3f),(hit-.15f,1),(hit,1.8f),(hit+.4f,.8f)]);SpUntil(palm,hit+.5f,.2f);
        Brief(f.Light("Palm sign",hand,k.Size*1.6f,k.Main,k.Head,.9f),.1f,hit+.3f,.3f).SpinDegreesPerSecond=90;
        SpMotes(f,"Gathered",hand,SZ*.5f,.08f,Math.Max(.2f,hit-.2f),k,3,.35f);
        SpOmens(f,hand,hit+.2f,k,c);
        if(how!=SpHeal.Rain)return;
        // One cloud over the middle of the party, raised from the hands.
        var sky=new Vector3(0,0,3.6f);
        Brief(f.Streak("Raised",hand,sky,k.Size,k.Main,.55f,k.Trail),hit-.5f,.4f,.5f);
        for(int i=0;i<5;i++){
            var cloud=f.Light($"Cloud {i}",sky+new Vector3(.8f*MathF.Cos(i*1.3f),.8f*MathF.Sin(i*1.3f),.1f*(i%2)),2,i%2==0?k.Third:Rgb(.8f,.84f,.9f),Surface.Smoke,.6f);
            Brief(cloud,hit-.4f+.04f*i,1.25f,.4f);cloud.Lavish=i%2==1;
        }
    },(f,m,foot,hit,hand)=>{
        var chest=foot+SZ*(SpEyes(m)*.62f);
        switch(how){
            case SpHeal.Beam:
                Brief(f.Streak($"Ray {m}",hand,chest,k.Size*1.5f,k.Core,.75f,k.Trail),hit-.12f,.5f,.5f);
                Brief(f.Streak($"Ray edge {m}",hand+SZ*.15f,chest+SZ*.15f,k.Size*.6f,k.Main,.7f),hit-.1f,.45f,.5f).Lavish=true;
                break;
            case SpHeal.Rain:
                for(int i=0;i<5;i++){
                    var from=new Vector3(foot.X*.6f+.3f*(i-2),foot.Y*.6f+.2f*(i%2),3.4f);
                    var fall=f.Streak($"Rain {m}/{i}",from,foot+new Vector3(.25f*(i-2),.15f*(i%2),.2f),.16f,i%2==0?k.Core:k.Main,.75f,k.Trail);
                    Brief(fall,hit-.2f+.06f*i,.4f,.6f);fall.Lavish=i%2==1;
                }
                Brief(f.Floor($"Puddle {m}",foot+SZ*.1f,1.9f,k.Main,Surface.Accretion,.7f),hit,.8f,.4f);
                break;
            default:
                for(int i=0;i<3;i++){
                    var coil=f.Add($"Spiral {m}/{i}",Shape.Torus,foot+SZ*.2f,.6f-.08f*i,.6f,i==1?k.Core:k.Main,Surface.Plain,default,.8f);
                    coil.Thickness=.08f;coil.Segments=22;Brief(coil,hit-.1f+.09f*i,.6f);coil.Travel=SZ*2.1f;coil.SpinDegreesPerSecond=300;coil.Lavish=i==2;
                }
                Brief(f.Streak($"Thread {m}",hand,chest,k.Size*.7f,k.Main,.55f,k.Trail),hit-.15f,.35f,.5f).Lavish=true;
                break;
        }
        var mend=f.Light($"Mended {m}",chest,2,k.Core,k.Hit,.75f);Brief(mend,hit,.6f,.5f);
        Brief(f.Floor($"Hale {m}",foot+SZ*.1f,2.2f,k.Main,Surface.Wave,.8f),hit,.5f,.4f);
        SpMotes(f,$"Rising {m}",foot+SZ*.5f,SZ*1.4f,hit+.02f,.75f,k,3,.4f);
    });
}
