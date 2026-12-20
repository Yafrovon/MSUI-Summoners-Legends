using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// The support package's Hex signatures: four Time Bomb, three Forget and two Thieve casts. The bombs and the
// tithe coffer are objects. The rest are spells thrown from the caster's hands.
public partial class Valley
{
    static Sculptor[] Support4Table()=>[
        new("kind:58:2:TimeBomb","fused flasks",(v,c)=>v.F58VolatileFlask(c),.14f),
        new("kind:59:2:TimeBomb","bloated grubs",(v,c)=>v.F59BloatBurst(c),.14f),
        new("kind:71:2:TimeBomb","hanging egg sacs",(v,c)=>v.F71EggSac(c),.14f),
        new("kind:91:2:TimeBomb","ember stones",(v,c)=>v.F91SmolderMine(c),.16f),
        new("kind:15:2:Forget","closing fog",(v,c)=>v.F15MindFog(c),.16f),
        new("kind:32:2:Forget","wail",(v,c)=>v.F32WailOfForgetting(c),.16f),
        new("kind:68:2:Forget","peeled shadow",(v,c)=>v.F68FadingMemory(c),.15f),
        new("kind:14:2:Thieve","fel tendrils",(v,c)=>v.F14ManaFeast(c),.12f),
        new("kind:52:2:Thieve","comb coffer",(v,c)=>v.F52HiveTithe(c),.12f)];

    // Oblivion: what the unit knew drifts up out of its head and a dull halo stays over it.
    void SpForgotten(Sculpt f,int m,Vector3 foot,float at,Color tint)
    {
        var head=foot+SZ*(SpEyes(m)+.2f);
        for(int i=0;i<5;i++){
            var thought=f.Light($"Thought {m}/{i}",head+new Vector3(.25f*MathF.Cos(i*1.3f),.25f*MathF.Sin(i*1.3f),0),.34f,tint,Surface.Spark,.9f);
            Brief(thought,at+.07f*i,.7f);thought.Travel=new(.3f*MathF.Cos(i*2f),.3f*MathF.Sin(i*2f),1.5f);thought.Lavish=i%2==1;
        }
        var halo=f.Add($"Blank {m}",Shape.Torus,head+SZ*.45f,.42f,.42f,Rgb(.45f,.45f,.5f),Surface.Plain,default,.75f);
        halo.Thickness=.12f;halo.Segments=20;Brief(Sprout(halo,at+.05f,.15f),at+.05f,.85f,.3f);
        Brief(f.Light($"Empty {m}",head,1.5f,Rgb(.03f,.03f,.05f),Surface.Veil,.65f),at,.9f,.5f).Blend=Blend.Alpha;
    }
    // The first small blast of a planted bomb, and the fuse light it keeps.
    static void SpArmed(Sculpt f,int m,Vector3 at,float hit,Color spark)
    {
        Brief(f.Light($"Armed {m}",at,2.2f,Colors.White.Lerp(spark,.5f),Surface.Starburst,.85f),hit-.02f,.25f,.3f);
        var fuse=f.Light($"Fuse {m}",at+SZ*.5f,.5f,spark,Surface.Spark,.95f);
        Brief(fuse,hit,.9f,.5f);fuse.FlashEvery=.12f;fuse.FlashOn=.07f;fuse.Sparks=(spark,22,.8f,.05f);
        Brief(f.Floor($"Tick {m}",at with{Z=.11f},1.8f,spark,Surface.Sundial,.75f),hit,.9f,.5f).SpinDegreesPerSecond=-120;
    }

    // ── Alchemist Slime · Volatile Flask · fused flasks ──────────────────────
    // A round flask with a lit fuse for a cork is lobbed to the feet of every
    // foe. Each lands, rocks and sits there bubbling.
    float F58VolatileFlask(Casting c)
    {
        Color glass=Rgb(.4f,.85f,.35f),cork=Rgb(.5f,.36f,.22f),spark=Rgb(1,.75f,.3f),brew=Rgb(.2f,.5f,.15f);
        return SpCast(c,1.3f,(f,hand,hit)=>{
            Brief(f.Light("Shake",hand,1.4f,glass,Surface.Corona,.6f),.05f,hit-.4f,.4f);
        },(f,m,foot,hit,hand)=>{
            // The bomb is built on a stage of its own at the foe's feet, larger than life so it reads beside it.
            var g=SpLocal(c,m,1.7f,hit);hand=(hand-foot)/1.7f;foot=default;f=g;
            int n=Array.IndexOf(c.Marks,m);float toss=hit-.42f+.04f*n;
            var rest=foot+new Vector3(-.55f,.2f,.4f);
            var flask=f.Hub($"Flask {m}",rest);
            // Its riders are built where it comes to rest, so that stays its origin while the path starts at the hand.
            Arc(flask,hand,rest,1.6f,8);flask.Path.Add(rest);flask.Origin=rest;flask.StartAt=toss;flask.Duration=.4f;
            flask.Hinge=SY;flask.Turn.AddRange([(0,-160),(.4f,0),(.47f,14),(.55f,-10),(.63f,5),(.7f,0)]);
            Piece Fl(Piece p){On(p,flask);p.StartAt=toss;return SpUntil(p,hit+.9f,.15f);}
            Fl(f.Ovoid($"Bulb {m}",rest,SZ,.8f,.75f,glass,Surface.Mint));
            Fl(f.Ovoid($"Brew {m}",rest-SZ*.08f,SZ,.6f,.5f,brew,Surface.Plasma));
            Fl(f.Limb($"Neck {m}",rest+SZ*.3f,rest+SZ*.62f,.24f,glass,Surface.Mint));
            Fl(f.Limb($"Cork {m}",rest+SZ*.58f,rest+SZ*.78f,.2f,cork,Surface.Plank));
            Fl(f.Limb($"Wick {m}",rest+SZ*.76f,rest+new Vector3(.12f,0,1),.05f,cork*.6f,Surface.Bark));
            Fl(f.Light($"Glow {m}",rest,1.3f,glass,Surface.Corona,.5f));
            for(int i=0;i<3;i++){
                var bubble=f.Ovoid($"Bubble {m}/{i}",rest+new Vector3(.1f*(i-1),0,.1f),SZ,.14f,.14f,glass,Surface.Mint);
                Brief(bubble,hit+.1f+.2f*i,.5f);bubble.Travel=SZ*.7f;bubble.Lavish=i!=1;
            }
            SpArmed(f,m,rest+SZ*.55f,hit,spark);
        });
    }

    // ── Hive Grub · Bloat Burst · bloated grubs ──────────────────────────────
    // A fat grub squirms up out of the floor at the feet of every foe, swells
    // until it glows from inside and lies there, ready to burst.
    float F59BloatBurst(Casting c)
    {
        Color grub=Rgb(.86f,.78f,.5f),band=Rgb(.7f,.55f,.3f),glow=Rgb(1,.6f,.15f),head=Rgb(.5f,.14f,.1f);
        return SpCast(c,1.3f,(f,hand,hit)=>{
            Brief(f.Floor("Call",hand with{Z=.1f},1.8f,glow,Surface.Wave,.7f),.1f,.5f,.3f).GrowTo=2;
        },(f,m,foot,hit,hand)=>{
            // The bomb is built on a stage of its own at the foe's feet, larger than life so it reads beside it.
            var g=SpLocal(c,m,1.7f,hit);hand=(hand-foot)/1.7f;foot=default;f=g;
            int n=Array.IndexOf(c.Marks,m);float rise=hit-.5f+.05f*n;
            var at=foot+new Vector3(-.6f,-.15f,.3f);
            Brief(f.Floor($"Burrow {m}",at with{Z=.1f},1.5f,band,Surface.Fracture,.85f),rise-.05f,hit+.95f-rise,.4f);
            var squirm=f.Hub($"Grub {m}",at);
            squirm.Path.AddRange([at-SZ*1,at]);squirm.StartAt=rise;squirm.Duration=.3f;
            squirm.Sizes.AddRange([(0,.8f),(.3f,.9f),(hit-rise-.1f,1),(hit-rise,1.3f),(hit-rise+.15f,1.2f),(hit-rise+.3f,1.3f)]);
            Piece G(Piece p){On(p,squirm);p.StartAt=rise;return SpUntil(p,hit+.9f,.15f);}
            for(int i=0;i<5;i++){
                float x=(i-2)*.24f,w=.62f-.07f*Math.Abs(i-1.5f);
                G(f.Ovoid($"Ring {m}/{i}",at+new Vector3(x,0,.04f*MathF.Sin(i*1.3f)),SX,w,.32f,i%2==0?grub:band,Surface.Ivory)).Lavish=false;
            }
            G(f.Ovoid($"Head {m}",at+new Vector3(.62f,0,-.04f),SX,.34f,.3f,head,Surface.Runestone));
            for(int k=-1;k<=1;k+=2)G(f.Limb($"Jaw {m}/{k}",at+new Vector3(.74f,k*.08f,-.06f),at+new Vector3(.9f,k*.04f,-.12f),.08f,head*.6f,Surface.Runestone,kind:Shape.Cone));
            var belly=G(f.Light($"Belly {m}",at,1.1f,glow,Surface.Corona,.8f));
            belly.Sizes.AddRange([(0,.2f),(hit-rise-.15f,.5f),(hit-rise,1.6f),(hit-rise+.2f,1.1f),(hit-rise+.4f,1.6f)]);
            SpArmed(f,m,at+SZ*.2f,hit,glow);
        });
    }

    // ── Crypt Weaver · Egg Sac · hanging egg sacs ────────────────────────────
    // A webbed sac is let down on a thread over every foe and hangs at its
    // shoulder, small lights crawling inside it.
    float F71EggSac(Casting c)
    {
        Color web=Rgb(.6f,.6f,.62f),sac=Rgb(.55f,.5f,.42f),light=Rgb(1,.72f,.3f),dark=Rgb(.2f,.16f,.22f);
        return SpCast(c,1.3f,(f,hand,hit)=>{
            for(int i=0;i<3;i++){
                var cast=f.Streak($"Cast line {i}",hand,hand+new Vector3(.4f*(i-1),.3f*(i-1),3.6f),.12f,web,.8f,Surface.Silk);
                Brief(cast,.1f+.05f*i,.5f,.5f);cast.Lavish=i!=1;
            }
        },(f,m,foot,hit,hand)=>{
            // The bomb is built on a stage of its own at the foe's feet, larger than life so it reads beside it.
            var g=SpLocal(c,m,1.7f,hit);hand=(hand-foot)/1.7f;foot=default;f=g;
            int n=Array.IndexOf(c.Marks,m);float drop=hit-.45f+.04f*n;
            var hang=foot+new Vector3(-.5f,.25f,SpEyes(m)*.45f);
            var lower=f.Hub($"Sac {m}",hang);
            lower.Path.AddRange([hang+SZ*3.2f,hang-SZ*.15f,hang+SZ*.06f,hang]);lower.PathAt.AddRange([0,.3f,.38f,.45f]);lower.StartAt=drop;
            Piece S(Piece p){On(p,lower);p.StartAt=drop;return SpUntil(p,hit+.9f,.15f);}
            S(f.Limb($"Thread {m}",hang+SZ*.45f,hang+SZ*4.4f,.03f,web,Surface.Ivory));
            S(f.Ovoid($"Sac {m}",hang,SZ,.75f,.95f,sac,Surface.Ivory));
            for(int i=0;i<3;i++){
                var wrap=S(f.Add($"Wrap {m}/{i}",Shape.Torus,hang+SZ*(.22f*(i-1)),.36f-.05f*Math.Abs(i-1),.36f,web,Surface.Ivory,new(20*(i-1),15*i,0)));
                wrap.Thickness=.08f;wrap.Lavish=i==1;
            }
            S(f.Ovoid($"Knot {m}",hang+SZ*.5f,SZ,.2f,.2f,web,Surface.Ivory));
            for(int i=0;i<4;i++){
                var egg=S(f.Light($"Egg {m}/{i}",hang+new Vector3(.16f*MathF.Cos(i*1.6f),.16f*MathF.Sin(i*1.6f),.14f*(i-1.5f)),.34f,light,Surface.Corona,.9f));
                egg.FlashEvery=.3f+.07f*i;egg.FlashOn=.2f;egg.Lavish=i%2==1;
            }
            for(int i=0;i<3;i++){
                var leg=f.Limb($"Hatchling {m}/{i}",hang+new Vector3(.2f,.1f*(i-1),-.3f),hang+new Vector3(.3f,.14f*(i-1),-.5f),.05f,dark,Surface.Runestone);
                Brief(leg,hit+.1f+.15f*i,.5f);leg.Travel=new(.2f,.1f*(i-1),-.5f);leg.Lavish=true;
            }
            SpArmed(f,m,hang,hit,light);
        });
    }

    // ── Flamewalker · Smolder Mine · ember stones ────────────────────────────
    // The floor splits under every foe and a cracked ember stone heaves up
    // through a ring of ash, its seams glowing brighter and brighter.
    float F91SmolderMine(Casting c)
    {
        Color rock=Rgb(.22f,.2f,.22f),seam=Rgb(1,.5f,.12f),ash=Rgb(.45f,.43f,.42f),hot=Rgb(1,.85f,.4f);
        return SpCast(c,1.3f,(f,hand,hit)=>{
            var low=hand with{Z=.1f};
            Brief(f.Floor("Stamp",low,2,seam,Surface.Fracture,.85f),hit-.5f,.5f,.3f);
            Brief(f.Light("Stamp flash",low+SZ*.4f,1.8f,seam,Surface.Starburst,.8f),hit-.5f,.25f,.3f);
        },(f,m,foot,hit,hand)=>{
            // The bomb is built on a stage of its own at the foe's feet, larger than life so it reads beside it.
            var g=SpLocal(c,m,1.7f,hit);hand=(hand-foot)/1.7f;foot=default;f=g;
            int n=Array.IndexOf(c.Marks,m);float heave=hit-.44f+.04f*n;
            var at=foot+new Vector3(-.6f,.15f,.3f);
            Brief(f.Streak($"Crack {m}",hand with{Z=.12f},at with{Z=.12f},.5f,seam,.8f,Surface.Fracture),hit-.48f,.5f,.3f).Lavish=true;
            var ring=f.Add($"Ash ring {m}",Shape.Torus,at with{Z=.14f},.75f,.75f,ash,Surface.Masonry);
            ring.Thickness=.2f;ring.Segments=16;Brief(Sprout(ring,heave-.05f,.15f),heave-.05f,hit+.95f-heave,.2f);
            Brief(f.Floor($"Scorch {m}",at with{Z=.1f},2.2f,Rgb(.04f,.02f,.02f),Surface.Veil,.85f),heave-.05f,hit+.95f-heave,.4f).Blend=Blend.Alpha;
            var up=f.Hub($"Stone {m}",at);
            up.Path.AddRange([at-SZ*1.1f,at+SZ*.1f,at]);up.PathAt.AddRange([0,.22f,.3f]);up.StartAt=heave;
            Piece St(Piece p){On(p,up);p.StartAt=heave;return SpUntil(p,hit+.9f,.15f);}
            St(f.Ovoid($"Core {m}",at,new Vector3(1,.3f,.2f),.85f,.95f,rock,Surface.Runestone));
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.5f;
                St(f.Ovoid($"Chunk {m}/{i}",at+new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.12f*(i%2)),new Vector3(MathF.Cos(a),MathF.Sin(a),.4f),.5f,.56f,rock*(i%2==0?1:.8f),Surface.Runestone)).Lavish=i%2==1;
            }
            var glow=St(f.Ovoid($"Seams {m}",at,new Vector3(1,.3f,.2f),.95f,1.05f,seam,Surface.Fracture,.8f));
            glow.Sizes.AddRange([(0,.9f),(hit-heave,1),(hit-heave+.2f,1.08f),(hit-heave+.4f,1),(hit-heave+.6f,1.1f)]);
            for(int i=0;i<3;i++){var cinder=f.Light($"Cinder {m}/{i}",at+SZ*.3f,.4f,hot,Surface.Spark,.9f);Brief(cinder,hit+.08f+.18f*i,.6f);cinder.Travel=new(.3f*(i-1),.2f,1.2f);cinder.Lavish=i!=1;}
            SpArmed(f,m,at+SZ*.2f,hit,seam);
        });
    }

    // ── Dreadlord · Mind Fog · closing fog ───────────────────────────────────
    // A bank of violet fog rolls out of the dreadlord's hand and closes on the
    // target's head in five dark fingers. What it knew drifts away.
    float F15MindFog(Casting c)
    {
        Color fog=Rgb(.45f,.3f,.6f),deep=Rgb(.14f,.08f,.2f),horn=Rgb(.3f,.26f,.34f),mind=Rgb(.8f,.75f,1);
        return SpCast(c,1.3f,(f,hand,hit)=>{
            for(int i=0;i<4;i++){
                var roil=f.Light($"Roil {i}",hand+new Vector3(.2f*MathF.Cos(i*1.6f),.2f*MathF.Sin(i*1.6f),.1f*i),1.2f+.2f*i,i%2==0?fog:deep,Surface.Smoke,.65f);
                Brief(roil,.05f*i,hit-.3f,.4f);roil.SpinDegreesPerSecond=50*(i%2*2-1);roil.Blend=i%2==0?Blend.Additive:Blend.Alpha;roil.Lavish=i==2;
            }
        },(f,m,foot,hit,hand)=>{
            var head=foot+SZ*(SpEyes(m)+.1f);var d=head-hand;
            for(int i=0;i<7;i++){
                var bank=f.Light($"Bank {m}/{i}",hand,1.5f-.05f*i,i%2==0?fog:deep,Surface.Smoke,.65f);
                bank.Path.AddRange([hand,hand+d*.5f+SZ*(.5f+.1f*(i%3)),head+SZ*.9f]);Brief(bank,hit-.5f+.04f*i,.42f,.5f);bank.Blend=i%2==0?Blend.Additive:Blend.Alpha;bank.Lavish=i%3==1;
            }
            // Five fingers of fog come down round the head and close.
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5;
                var tip=head+new Vector3(.75f*MathF.Cos(a),.75f*MathF.Sin(a),1.1f);
                var finger=f.Limb($"Finger {m}/{i}",tip,head+new Vector3(.12f*MathF.Cos(a),.12f*MathF.Sin(a),0),.4f,deep,Surface.Plasma,.75f,Shape.Cone);
                Brief(Sprout(finger,hit-.18f+.02f*i,.16f),hit-.18f+.02f*i,.9f,.2f);finger.Lavish=i%2==1;
            }
            for(int k=-1;k<=1;k+=2)Brief(f.Limb($"Horn {m}/{k}",head+new Vector3(0,k*.35f,1),head+new Vector3(-.2f,k*.8f,1.7f),.3f,horn,Surface.Runestone,kind:Shape.Cone),hit-.1f,.85f,.2f);
            Brief(f.Light($"Close {m}",head,2.6f,mind,Surface.Starburst,.8f),hit-.02f,.25f,.3f);
            SpForgotten(f,m,foot,hit,mind);
        });
    }

    // ── Lost Banshee · Wail of Forgetting · wail ─────────────────────────────
    // The banshee wails. Wide spectral rings cross to the target, and letters
    // of pale light are torn out of its head and blow back along the cry.
    float F32WailOfForgetting(Casting c)
    {
        Color cry=Rgb(.4f,.9f,.85f),pale=Rgb(.8f,1,.98f),deep=Rgb(.1f,.3f,.35f);
        return SpCast(c,1.3f,(f,hand,hit)=>{
            var mouth=f.Light("Mouth",hand+SZ*.25f,1.2f,cry,Surface.Corona,.75f);
            mouth.Sizes.AddRange([(0,.3f),(hit-.5f,1),(hit-.2f,2.2f),(hit+.3f,.8f)]);SpUntil(mouth,hit+.4f,.2f);
            Brief(f.Light("Maw",hand+SZ*.25f,.6f,deep,Surface.Veil,.8f),hit-.5f,.8f,.5f).Blend=Blend.Alpha;
        },(f,m,foot,hit,hand)=>{
            var head=foot+SZ*(SpEyes(m)+.1f);var mouth=hand+SZ*.25f;
            for(int i=0;i<6;i++){
                var ring=f.Light($"Wail {m}/{i}",mouth,.8f,i%2==0?cry:pale,Surface.Wave,.8f);
                ring.Path.AddRange([mouth,head]);Brief(ring,hit-.5f+.08f*i,.3f,.25f);ring.GrowTo=3.4f;ring.Lavish=i%2==1;
            }
            Brief(f.Streak($"Cry {m}",mouth,head,1.2f,cry,.45f,Surface.Slipstream),hit-.45f,.6f,.5f);
            Brief(f.Light($"Shatter {m}",head,3,pale,Surface.Starburst,.9f),hit-.03f,.28f,.3f);
            // What it knew: bright glyphs pulled back toward the banshee.
            for(int i=0;i<7;i++){
                var glyph=f.Light($"Glyph {m}/{i}",head,.42f,pale,i%2==0?Surface.ThunderSigil:Surface.Spark,.95f);
                glyph.Path.AddRange([head,head+(mouth-head)*.35f+new Vector3(.4f*MathF.Cos(i*1.9f),.4f*MathF.Sin(i*1.9f),.9f)]);
                Brief(glyph,hit+.04f*i,.55f,1.4f);glyph.SpinDegreesPerSecond=200;glyph.Lavish=i%3==1;
            }
            SpForgotten(f,m,foot,hit,pale);
        });
    }

    // ── Wandering Shade · Fading Memory · peeled shadow ──────────────────────
    // The shade reaches out and the target's own shadow stands up off the
    // floor, comes away from it and blows apart into smoke.
    float F68FadingMemory(Casting c)
    {
        Color shadow=Rgb(.08f,.06f,.12f),edge=Rgb(.5f,.35f,.75f),smoke=Rgb(.3f,.26f,.38f);
        return SpCast(c,1.3f,(f,hand,hit)=>{
            Brief(f.Streak("Reach",hand,hand+new Vector3(0,0,-1.1f),.5f,edge,.6f),.1f,.5f,.5f);
            Brief(f.Floor("Shade pool",hand with{Z=.1f},1.8f,shadow,Surface.Veil,.8f),.05f,hit+.3f,.4f).Blend=Blend.Alpha;
        },(f,m,foot,hit,hand)=>{
            float tall=SpEyes(m)+.2f;
            Brief(f.Streak($"Pull {m}",hand with{Z=.12f},foot+SZ*.12f,.4f,edge,.7f),hit-.5f,.45f,.4f);
            // A standing copy in three dark masses: legs, body and head. It rises flat off the floor and drifts back.
            var peel=f.Hub($"Shadow {m}",foot);
            peel.Path.AddRange([foot,foot,foot+new Vector3(-.5f,0,.2f),foot+new Vector3(-1.1f,0,.8f)]);peel.PathAt.AddRange([0,.3f,.5f,.95f]);peel.StartAt=hit-.5f;
            peel.Hinge=SY;peel.Turn.AddRange([(0,88),(.3f,0),(.5f,-6),(.95f,-20)]);
            Piece Sh(Piece p){On(p,peel);p.StartAt=hit-.5f;p.FadeIn=.12f;return SpUntil(p,hit+.4f,.35f);}
            Sh(f.Ovoid($"Legs {m}",foot+SZ*(tall*.25f),SZ,.7f,tall*.5f,shadow,Surface.Plasma,.8f)).Blend=Blend.Alpha;
            Sh(f.Ovoid($"Trunk {m}",foot+SZ*(tall*.6f),SZ,.9f,tall*.5f,shadow,Surface.Plasma,.8f)).Blend=Blend.Alpha;
            Sh(f.Ovoid($"Crown {m}",foot+SZ*(tall*.95f),SZ,.55f,.6f,shadow,Surface.Plasma,.8f)).Blend=Blend.Alpha;
            var rim=Sh(f.Light($"Rim {m}",foot+SZ*(tall*.6f),tall*1.3f,edge,Surface.Corona,.5f));
            for(int i=0;i<6;i++){
                var drift=f.Light($"Drift {m}/{i}",foot+new Vector3(-.8f,.3f*MathF.Sin(i*2f),tall*(.2f+.14f*i)),1,i%2==0?smoke:shadow,Surface.Smoke,.6f);
                Brief(drift,hit+.05f+.04f*i,.7f,.5f);drift.Travel=new(-1.2f,.4f*MathF.Cos(i*1.7f),.8f);drift.Blend=i%2==0?Blend.Additive:Blend.Alpha;drift.Lavish=i%2==1;
            }
            Brief(f.Light($"Torn {m}",foot+SZ*(tall*.6f),2.8f,edge,Surface.Starburst,.8f),hit-.02f,.28f,.3f);
            SpForgotten(f,m,foot,hit,edge);
        });
    }

    // ── Felhound Keeper · Mana Feast · fel tendrils ──────────────────────────
    // Two green tendrils whip out to every foe and fasten on. The light they
    // drink runs back along them in bright beads.
    float F14ManaFeast(Casting c)
    {
        Color fel=Rgb(.45f,.95f,.25f),dark=Rgb(.15f,.4f,.1f),prize=Rgb(.6f,.8f,1),violet=Rgb(.7f,.4f,.9f);
        return SpCast(c,1.3f,(f,hand,hit)=>{
            var maw=f.Light("Maw",hand,1.2f,fel,Surface.Corona,.75f);
            maw.Sizes.AddRange([(0,.3f),(hit-.3f,1),(hit+.3f,2),(hit+.7f,1)]);SpUntil(maw,hit+.8f,.2f);
            for(int i=0;i<3;i++){
                var gulp=f.Add($"Gulp {i}",Shape.Torus,hand,.9f,.9f,fel,Surface.Plain,default,.7f);
                gulp.Thickness=.06f;gulp.Segments=20;gulp.Facing=Facing.FaceCamera;Brief(gulp,hit+.15f+.2f*i,.35f,1);gulp.GrowTo=.2f;gulp.Lavish=i==1;
            }
        },(f,m,foot,hit,hand)=>{
            var chest=foot+SZ*(SpEyes(m)*.62f);var d=chest-hand;
            var side=new Vector3(-d.Y,d.X,0);side=side.LengthSquared()<1e-4f?SX:side.Normalized();
            for(int k=-1;k<=1;k+=2){
                // Each tendril is six lengths along a bowed line, drawn out to the foe one after another.
                Vector3 P(float u)=>hand+d*u+side*(k*.7f*MathF.Sin(u*MathF.PI))+SZ*(.4f*MathF.Sin(u*MathF.PI));
                for(int i=0;i<6;i++){
                    var length=f.Limb($"Tendril {m}/{k}/{i}",P(i/6f),P((i+1)/6f),.2f-.02f*i,i%2==0?fel:dark,Surface.Plasma,.85f);
                    Brief(Sprout(length,hit-.36f+.05f*i,.06f),hit-.36f+.05f*i,hit+.85f-(hit-.36f+.05f*i),.2f);length.Lavish=k>0&&i%2==1;
                }
                for(int n=0;n<3;n++){
                    var bead=f.Light($"Drink {m}/{k}/{n}",chest,.5f,n%2==0?prize:violet,Surface.Corona,.95f);
                    for(int j=0;j<=6;j++)bead.Path.Add(P(1-j/6f));
                    Brief(bead,hit+.04f+.16f*n,.36f);bead.Lavish=k>0;
                }
            }
            Brief(f.Light($"Latch {m}",chest,2.4f,Colors.White.Lerp(fel,.5f),Surface.Starburst,.85f),hit-.02f,.25f,.3f);
            Brief(f.Floor($"Drained {m}",foot+SZ*.1f,2,dark,Surface.Accretion,.7f),hit,.85f,.4f).SpinDegreesPerSecond=-90;
        });
    }

    // ── Hive Oracle · Hive Tithe · comb coffer ───────────────────────────────
    // A slab of honeycomb rises between the lines. A bright token lifts off
    // every foe, flies to it and drops into a cell, and the cells light.
    float F52HiveTithe(Casting c)
    {
        Color comb=Rgb(.82f,.56f,.16f),wax=Rgb(.55f,.34f,.1f),token=Rgb(1,.85f,.4f),claw=Rgb(.3f,.16f,.14f);
        return SpFoes(c,1.3f,1.1f,2.4f,false,(s,R,hit)=>{
            // Twelve cells in three rows, as rings on a slab that faces the enemy.
            R(s.Ovoid("Slab",new(-.1f,0,1.5f),SX,2.6f,.4f,comb*.8f,Surface.Carving));
            for(int row=0;row<3;row++)for(int col=0;col<4;col++){
                float y=(col-1.5f)*.56f+(row%2)*.28f-.14f,z=.85f+.5f*row;
                var cell=R(s.Add($"Cell {row}/{col}",Shape.Torus,new(.12f,y,z),.26f,.26f,comb,Surface.Bronze,new(0,90,0)));
                cell.Thickness=.2f;cell.Segments=6;cell.StartAt=.02f*(row*4+col);cell.Lavish=(row+col)%2==1;
                var fill=R(s.Light($"Fill {row}/{col}",new(.16f,y,z),.4f,token,Surface.Corona,.9f));
                fill.StartAt=hit+.08f+.03f*((row*4+col)%5);
                // The same cell on the back of the slab, which is the side the camera sees.
                var back=R(s.Add($"Back cell {row}/{col}",Shape.Torus,new(-.34f,y,z),.26f,.26f,wax,Surface.Bronze,new(0,90,0)));
                back.Thickness=.2f;back.Segments=6;back.Lavish=(row+col)%2==0;
                R(s.Light($"Back fill {row}/{col}",new(-.4f,y,z),.4f,token,Surface.Corona,.9f)).StartAt=hit+.08f+.03f*((row*4+col)%5);
            }
            for(int k=-1;k<=1;k+=2){
                var grip=R(s.Hub($"Claw {k}",new(0,k*1.3f,1.5f)));
                grip.Hinge=SZ;grip.Turn.AddRange([(0,-k*30),(hit-.1f,-k*30),(hit+.1f,k*6),(hit+.4f,0)]);
                On(s.Limb($"Claw arm {k}",new(-.4f,k*1.5f,0),new(0,k*1.35f,1.5f),.2f,claw,Surface.Runestone),grip);
                On(s.Limb($"Pincer {k}",new(0,k*1.35f,1.5f),new(.5f,k*1.05f,1.6f),.24f,claw,Surface.Runestone,kind:Shape.Cone),grip);
            }
            Brief(s.Light("Tithed",new(.3f,0,1.5f),4,Colors.White.Lerp(token,.5f),Surface.Starburst,.8f),hit+.1f,.35f,.3f);
        },(f,m,foot,hit,from)=>{
            var chest=foot+SZ*(SpEyes(m)*.62f);
            Brief(f.Light($"Taken {m}",chest,2.2f,Colors.White.Lerp(token,.5f),Surface.Starburst,.85f),hit-.02f,.25f,.3f);
            for(int i=0;i<2;i++){
                var coin=f.Add($"Token {m}/{i}",Shape.Torus,chest,.2f,.2f,token,Surface.Bronze);
                coin.Thickness=.5f;coin.Segments=6;Arc(coin,chest+SZ*(.3f*i),from-SZ*(.3f+.4f*i),1.1f,8);Brief(coin,hit-.02f+.08f*i,.34f);coin.SwingDegrees=300;coin.Lavish=i==1;
            }
            Brief(f.Streak($"Owed {m}",chest,from-SZ*.4f,.3f,token,.6f),hit,.4f,.5f).Lavish=true;
            Brief(f.Floor($"Emptied {m}",foot+SZ*.1f,2,wax,Surface.Stud,.6f),hit,.85f,.4f);
        },crown:1.9f);
    }
}
