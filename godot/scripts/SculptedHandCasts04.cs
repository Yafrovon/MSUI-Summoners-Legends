using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17. This file: the Dreadlord's bats, the Dragon Guardian's
// orb and crystal, the Naga Siren's storm pearl, surfing notes and conch, the Jungle Stalker's panther and the
// Ogre Brute's bouncing hoops.
public partial class Valley
{
    static Sculptor[] HandCasts04Table()=>[
        new("kind:15:1:Plague","flight of bats",(v,c)=>v.F15HcCarrionBreath(c),.08f),
        new("kind:16:0","orb in three scales",(v,c)=>v.F16HcOrb(c),.05f),
        new("kind:16:1:Nova","frost crystal cluster",(v,c)=>v.F16HcCrystalNova(c),.14f),
        new("kind:17:0","storm pearl in coral",(v,c)=>v.F17HcStormPearl(c),.06f),
        new("kind:17:1:Pulse","notes on wavelets",(v,c)=>v.F17HcSurfDance(c),0),
        new("shelf:hand:kind:17:1:Purify","conch horn",(v,c)=>v.F17HcPearlSong(c),0),
        new("kind:18:2:DrainLife","shadow panther",(v,c)=>v.F18HcNightProwl(c),.14f),
        new("kind:19:1:Roar","bouncing hoops of laughter",(v,c)=>v.F19HcBellyLaugh(c),0)];

    // ── Dreadlord · Carrion Breath · flight of bats ──────────────────────────
    // The dreadlord breathes out a gout of dark air and bats come out of it:
    // black bodies with ears, red eyes and beating wings, no two the same
    // size. They wind across to the enemy, two or three to each foe, bite and
    // wheel round it.
    float F15HcCarrionBreath(Casting c)
    {
        Color fur=Rgb(.07f,.05f,.09f),wing=Rgb(.16f,.08f,.2f),eye=Rgb(1,.2f,.15f),rot=Rgb(.5f,.8f,.25f),murk=Rgb(.12f,.2f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,pour=last-.52f;
        c.Beats(formed:born+.3f,act:hit-.4f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var mouth=SpMouth(c);var from=mouth+ahead*.4f;
        HcCharge(f,c,hand,rot,eye,pour);
        var gout=f.Limb("Gout",mouth+ahead*1.7f+SZ*.3f,mouth,1.2f,murk,Surface.Plasma,.5f,Shape.Cone);gout.UvScroll=new(0,-2);gout.Blend=Blend.Alpha;HcGrow(gout,pour-.05f,.12f,last+.1f,.25f);
        HcLamp(f.Hub("Throat",mouth),c,rot,5,2.6f,pour-.05f,last+.1f);
        int bats=Math.Max(6,c.Marks.Length*2+1);
        for(int b=0;b<bats;b++){
            int m=c.Marks[b%c.Marks.Length],lane=b;var chest=HcChest(c,m)+SpScatter(b,.35f);
            float size=.8f+.35f*((b*7)%5)/4f,fly=.36f+.03f*(b%3),land=last-.1f+.03f*b,go=land-fly,after=.45f,end=land+after;
            Vector3 Way(float u)=>from.Lerp(chest,u)+left*(.8f*MathF.Sin(u*MathF.Tau+lane)*(1-u))+SZ*(.9f*MathF.Sin(u*MathF.PI)+.2f*MathF.Sin(u*9+lane)*(1-u));
            Vector3 Where(float t)=>t<fly?Way(t/fly):chest+new Vector3(.6f*MathF.Cos((t-fly)*9+lane),.6f*MathF.Sin((t-fly)*9+lane),.3f+.5f*(t-fly));
            var bat=HcTour(f,$"Bat {b}",Where,go,end,ahead);
            bat.Sizes.AddRange([(0,.2f*size),(.08f,size),(fly+after-.1f,size),(fly+after,.2f*size)]);
            Piece B(Piece p)=>HcSpan(On(p,bat),go,end,.08f);
            B(f.Ovoid($"Bat body {b}",from,ahead,.32f,.62f,fur,Surface.Runestone));
            B(f.Ovoid($"Bat head {b}",from+ahead*.34f+SZ*.06f,ahead,.27f,.3f,fur,Surface.Runestone));
            for(int k=-1;k<=1;k+=2){
                B(f.Limb($"Bat ear {b}/{k}",from+ahead*.36f+left*(k*.08f)+SZ*.14f,from+ahead*.36f+left*(k*.15f)+SZ*.38f,.11f,fur,Surface.Runestone,kind:Shape.Cone)).Lavish=true;
                B(f.Light($"Bat eye {b}/{k}",from+ahead*.47f+left*(k*.07f)+SZ*.08f,.15f,eye,Surface.Corona,.95f));
                var flap=On(f.Hub($"Wing {b}/{k}",from+left*(k*.1f)+SZ*.05f),bat);flap.StartAt=go;flap.Hinge=ahead;
                for(int j=0;j<=13;j++)flap.Turn.Add((j*.065f,k*(j%2==0?-42:36)));
                HcSpan(On(f.Ovoid($"Wing arm {b}/{k}",from+left*(k*.42f)+SZ*.05f,SZ,.66f,.05f,wing,Surface.Runestone),flap),go,end,.08f);
                HcSpan(On(f.Ovoid($"Wing hand {b}/{k}",from+left*(k*.88f)-ahead*.08f+SZ*.05f,SZ,.52f,.05f,wing,Surface.Runestone),flap),go,end,.08f).Lavish=b%2==1;
            }
            Brief(f.Light($"Nip {b}",chest,1.2f,Colors.White.Lerp(eye,.4f),Surface.Starburst,.9f),land-.02f,.18f,.3f).Lavish=b%2==1;
        }
        HcWake(f,"Carrion air",u=>from.Lerp(SZ*1.2f,u)+SZ*(.6f*MathF.Sin(u*MathF.PI)),pour,.5f,7,1.3f,rot,murk);
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);
            HcBurst(c,HcWorld(m),born+last,4,12);
            Brief(f.Light($"Bitten {m}",chest,2.4f,Colors.White.Lerp(rot,.4f),Surface.Starburst,.9f),last-.02f,.24f,.3f);
            for(int i=0;i<3;i++){
                var reek=f.Light($"Reek {m}/{i}",chest+SpScatter(i+n,.4f),1.3f,i==1?rot:murk,Surface.Smoke,.5f);
                Brief(reek,last+.06f*i,.75f,.5f);reek.Travel=SZ*.7f;reek.GrowTo=1.9f;reek.Blend=Blend.Alpha;reek.Lavish=i==2;
            }
            for(int i=0;i<2;i++){
                var mark=f.Limb($"Bite mark {m}/{i}",chest+left*(.1f*(i*2-1))+SZ*.12f-ahead*.3f,chest+left*(.1f*(i*2-1))-SZ*.1f-ahead*.3f,.08f,eye,Surface.Plasma,.9f,Shape.Cone);
                HcGrow(mark,last+.03f,.06f,last+.6f,.25f);
            }
            Brief(f.Floor($"Carrion ground {m}",foot+SZ*.1f,2.3f,rot,Surface.Fracture,.75f),last,.85f,.3f);
        }
        f.Lasts(last+1.05f);
        return born+pour;
    }

    // ── Dragon Guardian · Spark · orb in three scales ────────────────────────
    // Three blue talons on a scaled wrist hold a pale orb with three dragon
    // scales turning round it. The talons spring open and the orb is cast.
    // It bursts on the target in a ring of frost and the three scales fly
    // off and stand in the ground.
    float F16HcOrb(Casting c)
    {
        Color scale=Rgb(.2f,.5f,.9f),orbc=Rgb(.62f,.64f,.7f),talon=Rgb(.56f,.58f,.62f),frost=Rgb(.7f,.9f,1),deep=Rgb(.08f,.2f,.45f),ridge=Rgb(.1f,.28f,.6f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.26f,go=last-fly;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var course=HcBend(hand,chest,SZ*.6f);
        HcCharge(f,c,hand,frost,orbc,go);
        // The claw: a forearm with two ridges, and three two-boned talons round the orb that open to let it go.
        var wrist=hand-ahead*.7f+SZ*.1f;
        HcSpan(f.Limb("Forearm",wrist-ahead*1+SZ*.25f,wrist,.46f,scale,Surface.Runestone),.02f,go+.3f,.2f);
        HcSpan(f.Ovoid("Wrist",wrist,ahead,.5f,.4f,ridge,Surface.Runestone),.02f,go+.3f,.2f);
        for(int i=0;i<2;i++)HcSpan(f.Limb($"Arm ridge {i}",wrist-ahead*(.3f+.35f*i)+SZ*.3f,wrist-ahead*(.45f+.35f*i)+SZ*.62f,.18f,ridge,Surface.Runestone,kind:Shape.Cone),.05f,go+.3f,.2f);
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.5f;var radial=SZ*MathF.Cos(a)+left*MathF.Sin(a);
            var finger=f.Hub($"Talon {i}",wrist+radial*.2f);
            finger.Hinge=ahead.Cross(radial).Normalized();finger.Turn.AddRange([(0,-6),(go-.05f,-4),(go+.04f,48),(go+.3f,30)]);
            var knuckle=wrist+radial*.62f+ahead*.5f;
            HcSpan(On(f.Limb($"Talon bone {i}",wrist+radial*.2f,knuckle,.22f,scale,Surface.Runestone),finger),.04f+.02f*i,go+.3f,.2f);
            HcSpan(On(f.Ovoid($"Talon knuckle {i}",knuckle,SZ,.24f,.24f,ridge,Surface.Runestone),finger),.05f+.02f*i,go+.3f,.2f);
            HcSpan(On(f.Limb($"Talon hook {i}",knuckle,wrist+radial*.2f+ahead*1.12f,.2f,talon,Surface.Ivory,kind:Shape.Cone),finger),.06f+.02f*i,go+.3f,.2f);
        }
        var orb=HcRide(f,"Orb",course,.05f,go,fly);HcSpin(orb,SZ,9);
        orb.Sizes.AddRange([(0,.1f),(.22f,1),(go-.05f,1.1f),(last-.05f,1.3f)]);
        HcLamp(orb,c,frost,5.5f,3.4f,.1f,last-.05f);
        Piece O(Piece p,float from=.05f)=>HcSpan(On(p,orb),from,last,.03f);
        O(f.Ovoid("Globe",hand,SZ,.62f,.62f,orbc,Surface.Ivory));
        var swirl=O(f.Ovoid("Swirl",hand,SZ,.72f,.72f,frost,Surface.Plasma,.4f),.08f);swirl.UvScroll=new(.6f,.3f);swirl.Sparks=(frost,36,1.5f,1.1f);
        O(f.Light("Orb halo",hand,2,frost,Surface.Corona,.55f),.1f);
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3;var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var at=hand+radial*.6f+SZ*(.12f*(i-1));
            O(f.Ovoid($"Scale {i}",at,radial,.42f,.08f,scale,Surface.Runestone),.1f+.03f*i);
            O(f.Limb($"Scale keel {i}",at+radial*.05f-SZ*.16f,at+radial*.05f+SZ*.2f,.07f,ridge,Surface.Runestone,kind:Shape.Cone),.12f+.03f*i);
        }
        HcWake(f,"Orb wake",course,go,fly,6,.95f,frost,deep);
        HcBurst(c,HcWorld(m),born+last,5,20);
        Brief(f.Light("Orb burst",chest,3.2f,Colors.White.Lerp(frost,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var ring=f.Add("Frost ring",Shape.Torus,chest,.45f,.45f,frost,Surface.Plain,default,.85f);ring.Thickness=.05f;ring.Segments=28;Brief(ring,last,.36f);ring.GrowTo=3.8f;
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.7f;var rest=foot+new Vector3(1.05f*MathF.Cos(a),1.05f*MathF.Sin(a),.28f);
            var lean=(SZ+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*.35f).Normalized();
            var shard=f.Ovoid($"Thrown scale {i}",chest,new Vector3(-MathF.Sin(a),MathF.Cos(a),0),.5f,.08f,scale,Surface.Runestone);
            Arc(shard,chest,rest,.7f,7);shard.Path.Add(rest);shard.Origin=rest;shard.Duration=.22f;HcSpan(shard,last,last+.8f,.2f);shard.SwingDegrees=360;
        }
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;var dir=SZ*MathF.Cos(a)+left*MathF.Sin(a);
            var needle=f.Limb($"Needle {i}",chest+dir*.2f,chest+dir*.95f,.14f,frost,Surface.Mint,kind:Shape.Cone);Brief(needle,last,.32f,.3f);needle.Lavish=i%2==1;
        }
        for(int i=0;i<3;i++){var cold=f.Light($"Cold {i}",chest+SpScatter(i,.35f),1.4f,frost,Surface.Smoke,.5f);Brief(cold,last+.04f*i,.75f,.5f);cold.Travel=SZ*.6f;cold.GrowTo=1.8f;cold.Lavish=i==1;}
        Brief(f.Floor("Rime",foot+SZ*.1f,2.4f,frost,Surface.Fracture,.85f),last,.85f,.4f);
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Dragon Guardian · Nova · frost crystal cluster ───────────────────────────────
    // The dragon's frozen breath gathers over the middle of the enemy into
    // one great faceted crystal with six smaller ones leaning out of it. It
    // turns, flares and breaks: shards fly into every foe, more stand in a
    // ring in the ground, and ice grows at each foe's feet.
    float F16HcCrystalNova(Casting c)
    {
        Color ice=Rgb(.55f,.85f,1),pale=Rgb(.85f,.97f,1),deep=Rgb(.1f,.3f,.6f),core=Rgb(.95f,1,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,breath=.08f,formed=last-.34f,burst=last-.12f;
        c.Beats(formed:born+formed,act:hit-.12f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var mouth=SpMouth(c);
        var heart=SZ*1.5f;var stream=HcLob(mouth,heart,.4f);
        HcCharge(f,c,hand,ice,pale,formed);
        HcWake(f,"Frozen breath",stream,breath,formed-breath,8,1.1f,pale,deep);
        for(int i=0;i<3;i++){
            var jet=f.Streak($"Breath {i}",mouth,heart+SpScatter(i,.3f),.5f,i==1?core:ice,.5f,Surface.Slipstream);Brief(jet,breath+.05f*i,formed-breath,.5f);jet.Lavish=i!=1;
        }
        var gem=f.Hub("Crystal",heart);HcSpin(gem,SZ,3.2f);
        gem.Sizes.AddRange([(0,.05f),(formed-breath-.1f,1),(formed-breath,1.12f),(burst-breath-.03f,1.05f),(burst-breath,1.4f),(burst-breath+.06f,.05f)]);gem.StartAt=breath;
        HcLamp(gem,c,ice,8,3.6f,.1f,burst-breath+.05f);
        Piece G(Piece p,float from)=>HcSpan(On(p,gem),from,burst+.06f,.03f);
        G(f.Limb("Great crystal",heart-SZ*1.15f,heart+SZ*1.15f,.95f,ice,Surface.Mint,kind:Shape.FacetedBlade),breath);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;var dir=new Vector3(MathF.Cos(a),MathF.Sin(a),0);float lift=i%2==0?.55f:-.45f;
            G(f.Limb($"Lesser crystal {i}",heart+dir*.2f-SZ*(lift*.6f),heart+dir*(.9f+.15f*(i%3))+SZ*lift,.4f-.04f*(i%3),i%2==0?pale:ice,Surface.Mint,kind:Shape.FacetedBlade),breath+.05f+.03f*i);
        }
        var inner=G(f.Light("Crystal fire",heart,2.2f,core,Surface.Corona,.6f),breath+.1f);inner.Sparks=(core,36,1.4f,1.1f);
        // The break.
        HcBurst(c,c.Centre+Vector3.Up*1.4f,born+burst,8,36);
        Brief(f.Light("Shatter",heart,4.5f,Colors.White.Lerp(ice,.3f),Surface.Starburst,.95f),burst-.02f,.3f,.3f);
        var wave=f.Add("Cold front",Shape.Torus,heart-SZ*.9f,.6f,.6f,pale,Surface.Plain,default,.8f);wave.Thickness=.03f;wave.Segments=40;Brief(wave,burst,.45f);wave.GrowTo=(c.Spread+1.5f)/.6f;
        int ringed=10;
        for(int i=0;i<ringed;i++){
            float a=i*MathF.Tau/ringed+.2f,far=c.Spread+.6f+.5f*(i%3);var dir=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var rest=dir*far+SZ*.3f;
            var shard=f.Limb($"Ring shard {i}",heart,heart+(dir+SZ*.5f).Normalized()*(.7f+.2f*(i%2)),.26f,i%2==0?ice:pale,Surface.Mint,kind:Shape.FacetedBlade);
            Arc(shard,heart,rest,.8f,7);shard.Path.Add(rest);shard.Origin=rest;shard.Duration=.24f;HcSpan(shard,burst,last+.75f,.25f);shard.Lavish=i%2==1;
        }
        Brief(f.Floor("Frozen ground",SZ*.09f,c.Spread*2+2.5f,ice,Surface.Fracture,.7f),burst+.05f,1,.3f);
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);
            for(int i=0;i<3;i++){
                var from=heart+SpScatter(i+n,.3f);var way=(chest-from).Normalized();
                var dart=f.Limb($"Shard {m}/{i}",from,from+way*.8f,.3f-.05f*i,i==1?pale:ice,Surface.Mint,kind:Shape.FacetedBlade);
                dart.Path.AddRange([from,chest-way*.4f]);dart.Duration=last-burst+.03f*i;HcSpan(dart,burst,last+.03f*i,.03f);dart.Lavish=i==2;
            }
            HcBurst(c,HcWorld(m),born+last,5,16);
            Brief(f.Light($"Struck {m}",chest,2.6f,Colors.White.Lerp(ice,.35f),Surface.Starburst,.95f),last-.02f,.24f,.3f);
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+n;var root=foot+new Vector3(.6f*MathF.Cos(a),.6f*MathF.Sin(a),0);
                var growth=f.Limb($"Ice {m}/{i}",root-SZ*.2f,root+SZ*(.7f+.3f*(i%2))+new Vector3(.2f*MathF.Cos(a),.2f*MathF.Sin(a),0),.34f,i==0?pale:ice,Surface.Mint,kind:Shape.FacetedBlade);
                HcGrow(growth,last+.03f*i,.12f,last+.75f,.25f);growth.Lavish=i==2;
            }
            for(int i=0;i<2;i++){var cold=f.Light($"Chill {m}/{i}",chest+SpScatter(i+n,.35f),1.5f,pale,Surface.Smoke,.5f);Brief(cold,last+.06f*i,.8f,.5f);cold.Travel=SZ*.6f;cold.GrowTo=1.8f;cold.Lavish=i==1;}
        }
        f.Lasts(last+1.05f);
        return born+formed;
    }

    // ── Naga Siren · Spark · storm pearl in coral ────────────────────────────
    // A pearl gripped in three prongs of pink coral crackles with forked
    // lightning. It is slung at the target, where the pearl splits in two
    // and four bolts jump from it to the ground.
    float F17HcStormPearl(Casting c)
    {
        Color pearl=Rgb(.62f,.6f,.66f),sheen=Rgb(.75f,.5f,1),coral=Rgb(.95f,.45f,.5f),bolt=Rgb(.85f,.7f,1),white=Rgb(1,.95f,1),deep=Rgb(.2f,.1f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.26f,go=last-fly;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var course=HcBend(hand,chest,SZ*.8f-left*.5f);
        HcCharge(f,c,hand,sheen,white,go);
        var stone=HcRide(f,"Pearl",course,.05f,go,fly,ahead,7);
        stone.Sizes.AddRange([(0,.1f),(.22f,1),(go-.05f,1.1f),(last-.05f,1.3f)]);
        HcLamp(stone,c,bolt,6,3.8f,.1f,last-.05f);
        Piece P(Piece p,float from=.05f)=>HcSpan(On(p,stone),from,last,.03f);
        P(f.Ovoid("Pearl body",hand,ahead,.62f,.62f,pearl,Surface.Ivory));
        var lustre=P(f.Ovoid("Lustre",hand,ahead,.7f,.7f,sheen,Surface.Plasma,.4f),.08f);lustre.UvScroll=new(.4f,.6f);lustre.Sparks=(white,36,1.6f,1.1f);
        P(f.Limb("Coral stem",hand-ahead*.3f,hand-ahead*1.05f,.3f,coral,Surface.Mint,kind:Shape.Cone),.06f);
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3;var radial=SZ*MathF.Cos(a)+left*MathF.Sin(a);
            var elbow=hand-ahead*.2f+radial*.42f;var tip=hand+ahead*.28f+radial*.3f;
            P(f.Limb($"Prong {i}",hand-ahead*.42f,elbow,.16f,coral,Surface.Mint),.07f+.02f*i);
            P(f.Limb($"Prong hook {i}",elbow,tip,.13f,coral,Surface.Mint,kind:Shape.Cone),.09f+.02f*i);
            P(f.Ovoid($"Prong knob {i}",elbow,SZ,.2f,.2f,coral*.8f,Surface.Mint),.08f+.02f*i);
            // A forked arc over the pearl between this prong and the next: three short lengths that flicker.
            float b=a+MathF.Tau/6;var over=SZ*MathF.Cos(b)+left*MathF.Sin(b);
            Vector3[] zig=[tip,hand+ahead*.5f+over*.5f,hand+ahead*.15f+over*.62f,hand-ahead*.2f+over*.4f];
            for(int j=0;j<3;j++){
                var arc=P(f.Limb($"Arc {i}/{j}",zig[j],zig[j+1],.07f,j==1?white:bolt,Surface.Plasma,.95f),.12f);
                arc.FlashEvery=.09f+.02f*i;arc.FlashOn=.06f;arc.Lavish=i==2;
            }
        }
        P(f.Light("Storm halo",hand,2.1f,bolt,Surface.Corona,.55f),.1f);
        HcWake(f,"Pearl wake",course,go,fly,6,.95f,bolt,deep);
        HcBurst(c,HcWorld(m),born+last,6,20);
        Brief(f.Light("Thunderclap",chest,3.6f,Colors.White.Lerp(bolt,.3f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var boom=f.Add("Clap ring",Shape.Torus,chest,.45f,.45f,white,Surface.Plain,default,.85f);boom.Thickness=.05f;boom.Segments=28;Brief(boom,last,.34f);boom.GrowTo=3.6f;
        for(int k=-1;k<=1;k+=2){
            var half=f.Ovoid($"Pearl half {k}",chest,left,.6f,.3f,pearl,Surface.Ivory);
            var rest=foot+left*(k*.9f)+ahead*.3f+SZ*.2f;
            Arc(half,chest,rest,.5f,7);half.Path.Add(rest);half.Origin=rest;half.Duration=.25f;HcSpan(half,last,last+.75f,.25f);half.SwingDegrees=k*240;
        }
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.4f;var ground=foot+new Vector3(1.15f*MathF.Cos(a),1.15f*MathF.Sin(a),.05f);
            for(int j=0;j<4;j++){
                var p0=chest.Lerp(ground,j/4f)+SpScatter(i*4+j,j==0?0:.22f);var p1=chest.Lerp(ground,(j+1)/4f)+SpScatter(i*4+j+1,j==3?0:.22f);
                var fork=f.Limb($"Fork {i}/{j}",p0,p1,.09f,j%2==0?white:bolt,Surface.Plasma,.95f);
                Brief(fork,last+.03f*i,.3f);fork.FlashEvery=.08f;fork.FlashOn=.055f;fork.Lavish=i%2==1;
            }
            Brief(f.Light($"Earthed {i}",ground,.9f,white,Surface.Starburst,.9f),last+.03f*i,.3f,.4f).Lavish=i%2==1;
        }
        Brief(f.Floor("Scorch",foot+SZ*.1f,2.4f,bolt,Surface.ThunderSigil,.8f),last,.85f,.4f);
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Naga Siren · Surf Dance · notes on wavelets ──────────────────────────
    // The siren sings and a wavelet runs out from her to each ally with
    // golden notes riding its crest: round heads, stems and flags. Where the
    // wavelet reaches the ally the notes leap off and wind up round it.
    float F17HcSurfDance(Casting c)
    {
        Color sea=Rgb(.15f,.6f,.75f),foam=Rgb(.62f,.64f,.64f),gold=Rgb(1,.8f,.25f),lit=Rgb(.6f,.92f,.98f),deep=Rgb(.05f,.25f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,roll=.34f;
        c.Beats(formed:born+.3f,act:hit-.4f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var mouth=SpMouth(c);var self=W(c.Source-c.Centre);
        HcCharge(f,c,hand,sea,gold,last-.45f);
        HcLamp(f.Hub("Voice",mouth),c,gold,5,2.6f,last-.55f,last+.3f);
        for(int i=0;i<3;i++){
            var sung=f.Add($"Sung {i}",Shape.Torus,mouth,.2f,.2f,gold,Surface.Plain,Aim(ahead)+new Vector3(90,0,0),.85f);
            sung.Thickness=.06f;sung.Segments=20;Brief(sung,last-.55f+.16f*i,.35f);sung.GrowTo=4;sung.Travel=ahead*.9f+SZ*.3f;
        }
        for(int n=0;n<c.Marks.Length;n++){
            int m=c.Marks[n];var foot=HcFoot(c,m);float tall=SpEyes(m)+.4f;
            var flat=foot-self;flat.Z=0;var d=flat.Length()>.5f?flat.Normalized():ahead;var perp=new Vector3(-d.Y,d.X,0);
            var from=flat.Length()>.5f?self+d*.8f:self-d*1.6f;var to=foot-d*.25f;
            float land=last-.07f*(c.Marks.Length-1-n),go=land-roll,s0=go-.1f,end=land+.3f;
            Vector3 Way(float u)=>from.Lerp(to,u);
            var swell=HcRide(f,$"Wavelet {m}",Way,s0,go,roll);
            swell.Sizes.AddRange([(0,.2f),(.1f,.8f),(roll+.1f,1.1f),(roll+.4f,.3f)]);
            Piece Wv(Piece p)=>HcSpan(On(p,swell),s0,end,.15f);
            Wv(f.Ovoid($"Back {m}",from-d*.3f+SZ*.02f,perp,.75f,1.9f,deep,Surface.Mint));
            Wv(f.Ovoid($"Face {m}",from+SZ*.28f,perp,.55f,1.7f,sea,Surface.Mint));
            Wv(f.Ovoid($"Crest {m}",from+d*.15f+SZ*.52f,perp,.26f,1.55f,foam,Surface.Ivory));
            for(int i=0;i<4;i++){
                float big=.2f+.14f*MathF.Abs(MathF.Sin(i*2.1f+n));
                Wv(f.Ovoid($"Froth {m}/{i}",from+perp*((i-1.5f)*.4f+.1f*MathF.Sin(i*3f))+d*.22f+SZ*(.6f+.06f*(i%2)),SZ,big,big*.8f,foam,Surface.Ivory)).Lavish=i%2==1;
            }
            HcWake(f,$"Wash {m}",u=>Way(u)+SZ*.3f,go,roll,4,.9f,lit,deep);
            // Three notes of unequal size ride the crest and then wind up round the ally.
            for(int i=0;i<3;i++){
                int voice=i;float big=i==1?1.2f:i==0?.85f:1,off=(i-1)*.5f;
                Vector3 Where(float t)=>t<roll+.1f?Way(Math.Clamp((t-.1f)/roll,0,1))+perp*off+SZ*(.85f+.14f*MathF.Abs(MathF.Sin(t*14+voice))):
                    foot+new Vector3(.75f*MathF.Cos((t-roll-.1f)*8+voice*2.1f),.75f*MathF.Sin((t-roll-.1f)*8+voice*2.1f),.9f+(t-roll-.1f)*(tall+.3f)/.45f);
                var note=HcTour(f,$"Note {m}/{i}",Where,s0,land+.45f);
                note.Sizes.AddRange([(0,.2f*big),(.1f,big),(roll+.45f,big),(roll+.55f,.2f*big)]);
                var at=Where(0);var lean=(SZ+perp*.25f).Normalized();
                Piece N(Piece p)=>HcSpan(On(p,note),s0,land+.45f,.1f);
                N(f.Ovoid($"Note head {m}/{i}",at,(SZ*.8f+perp*.6f).Normalized(),.34f,.22f,gold,Surface.Bronze));
                N(f.Limb($"Note stem {m}/{i}",at+perp*.14f,at+perp*.14f+lean*.75f,.06f,gold,Surface.Bronze));
                N(f.Limb($"Note flag {m}/{i}",at+perp*.14f+lean*.75f,at+perp*.5f+lean*.4f,.16f,gold,Surface.Bronze,kind:Shape.Cone));
                if(i==1){
                    N(f.Ovoid($"Note twin {m}",at+perp*.55f-SZ*.05f,(SZ*.8f+perp*.6f).Normalized(),.3f,.2f,gold,Surface.Bronze));
                    N(f.Limb($"Note twin stem {m}",at+perp*.68f-SZ*.05f,at+perp*.68f+lean*.72f,.06f,gold,Surface.Bronze));
                    N(f.Limb($"Note beam {m}",at+perp*.14f+lean*.75f,at+perp*.68f+lean*.72f,.1f,gold,Surface.Bronze));
                }
                if(i==0)HcLamp(note,c,gold,3.6f,1.8f,.05f,roll+.5f);
            }
            HcBurst(c,Places[m]+Vector3.Up*.5f,born+land,2,0);
            Brief(f.Light($"Break {m}",foot+SZ*.6f,2.2f,Colors.White.Lerp(gold,.4f),Surface.Starburst,.85f),land-.02f,.24f,.3f);
            var ripple=f.Floor($"Ripple {m}",foot+SZ*.11f,1.4f,lit,Surface.Wave,.85f);Brief(ripple,land,.5f,.4f);ripple.GrowTo=2;
            for(int i=0;i<3;i++){
                var spray=f.Ovoid($"Spray {m}/{i}",foot+SZ*.4f,SZ,.14f,.24f,lit,Surface.Mint);
                Arc(spray,foot+SZ*.4f,foot+d*(.6f+.2f*i)+perp*(.5f*(i-1)),.8f,6);Brief(spray,land+.02f*i,.4f);spray.Lavish=i!=1;
            }
            var quick=f.Light($"Quickened {m}",foot+SZ*1,1.8f,gold,Surface.Corona,.55f);Brief(quick,land+.15f,.6f,.6f);quick.Travel=SZ*.6f;quick.Sparks=(gold,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+last-.45f;
    }

    // ── Naga Siren · Pearl Song · conch horn ─────────────────────────────────
    // A great pink conch rises over the siren: five whorls winding down to a
    // point, spikes round its shoulder and a wide flared lip. It is blown,
    // light pours out of its mouth onto every ally, and dark drops shaken
    // off them fall and splash.
    float F17HcPearlSong(Casting c)
    {
        Color shell=Rgb(.92f,.72f,.6f),inner=Rgb(1,.55f,.65f),ridge=Rgb(.62f,.4f,.3f),light=Rgb(1,.95f,.75f),sea=Rgb(.4f,.85f,.95f),grime=Rgb(.15f,.12f,.22f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,blow=last-.34f,done=last+.6f;
        c.Beats(formed:born+.34f,act:hit-.34f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var aloft=hand+SZ*1.5f-ahead*.4f;
        var toParty=-aloft;toParty.Z=0;var bell=((toParty.Length()>.6f?toParty.Normalized():ahead)+SZ*.25f).Normalized();
        var hinge=bell.Cross(SZ).Normalized();
        HcCharge(f,c,hand,sea,light,blow);
        var conch=f.Hub("Conch",aloft);
        conch.Path.AddRange([hand,aloft,aloft,aloft-bell*.25f,aloft]);conch.PathAt.AddRange([0,.3f,blow-.05f,blow+.04f,blow+.3f]);
        conch.Sizes.AddRange([(0,.1f),(.3f,1),(blow-.05f,1),(blow+.05f,1.15f),(blow+.3f,1.05f),(done,1),(done+.2f,.2f)]);
        conch.Hinge=hinge;conch.Turn.AddRange([(0,-25),(.3f,0),(blow-.05f,0),(blow+.05f,-14),(blow+.3f,0)]);
        HcLamp(conch,c,light,9,3.4f,blow,done);
        Piece C(Piece p,float from)=>HcSpan(On(p,conch),from,done+.2f,.15f);
        // Whorls from the mouth back to the spire, each smaller than the last, with a ridge between them.
        float[] wide=[1.05f,.86f,.66f,.48f,.3f];float back=0;
        for(int i=0;i<wide.Length;i++){
            var at=aloft-bell*back;
            C(f.Ovoid($"Whorl {i}",at,bell,wide[i],wide[i]*.62f,shell,Surface.Mint),.04f*i);
            if(i>0){var seam=C(f.Add($"Seam {i}",Shape.Torus,at+bell*(wide[i]*.3f),wide[i]*.5f,wide[i]*.5f,ridge,Surface.Bronze,Aim(bell)+new Vector3(90,0,0)),.04f*i);seam.Thickness=.035f;seam.Lavish=i%2==0;}
            back+=wide[i]*.42f;
        }
        C(f.Limb("Spire",aloft-bell*(back-.05f),aloft-bell*(back+.4f),.26f,shell,Surface.Mint,kind:Shape.Cone),.2f);
        C(f.Limb("Lip",aloft+bell*.72f,aloft-bell*.1f,1.5f,shell,Surface.Mint,kind:Shape.Cone),.02f);
        C(f.Ovoid("Throat",aloft+bell*.5f,bell,1,.2f,inner,Surface.Mint),.06f);
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5;var radial=(SZ*MathF.Cos(a)+hinge*MathF.Sin(a));
            C(f.Limb($"Spike {i}",aloft+radial*.45f,aloft+radial*(.8f+.1f*(i%2))-bell*.12f,.18f,ridge,Surface.Mint,kind:Shape.Cone),.1f+.02f*i).Lavish=i%2==1;
        }
        var glow=C(f.Light("Mouth light",aloft+bell*.6f,2.2f,light,Surface.Corona,.6f),blow-.05f);glow.Sparks=(light,36,1.5f,1.1f);
        for(int i=0;i<3;i++){
            var note=f.Add($"Note {i}",Shape.Torus,aloft+bell*.7f,.5f,.5f,i==1?sea:light,Surface.Plain,Aim(bell)+new Vector3(90,0,0),.8f);
            note.Thickness=.04f;note.Segments=30;Brief(note,blow+.1f*i,.45f);note.GrowTo=4.5f;note.Travel=bell*2.2f;
        }
        Brief(f.Light("Blast",aloft+bell*.7f,3.6f,Colors.White.Lerp(light,.4f),Surface.Starburst,.9f),blow-.02f,.3f,.3f);
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);float land=last+.03f*n;
            var ray=HcLob(aloft+bell*.7f,chest,.3f);
            Brief(f.Streak($"Song {m}",aloft+bell*.7f,chest,.8f,light,.5f),land-.1f,.7f,.6f);
            for(int i=0;i<3;i++){
                var bead=f.Light($"Song bead {m}/{i}",aloft,.5f,light,Surface.Spark,.95f);
                for(int j=0;j<=8;j++)bead.Path.Add(ray(j/8f));
                bead.Duration=.2f;HcSpan(bead,land-.2f+.06f*i,land+.06f*i,.03f);bead.Lavish=i!=0;
            }
            HcBurst(c,HcWorld(m),born+land,3,0);
            Brief(f.Light($"Sung clean {m}",chest,2.2f,Colors.White.Lerp(light,.4f),Surface.Starburst,.85f),land-.02f,.24f,.3f);
            // What is shaken off: dark drops that fall and splash.
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+n;var from=chest+new Vector3(.4f*MathF.Cos(a),.4f*MathF.Sin(a),.2f);var down=foot+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.06f);
                var drop=f.Ovoid($"Shed {m}/{i}",from,SZ,.18f,.3f,grime,Surface.Runestone);
                Arc(drop,from,down,.35f,6);Brief(drop,land+.03f*i,.3f);drop.Lavish=i%2==1;
                var splash=f.Floor($"Shed splash {m}/{i}",down+SZ*.05f,.6f,grime,Surface.Wave,.8f);splash.Blend=Blend.Alpha;Brief(splash,land+.03f*i+.28f,.35f,.4f);splash.GrowTo=2;splash.Lavish=i%2==1;
            }
            var lift=f.Add($"Clear ring {m}",Shape.Torus,foot+SZ*.3f,.75f,.75f,light,Surface.Plain,default,.7f);lift.Thickness=.03f;lift.Segments=26;Brief(lift,land+.05f,.55f);lift.Travel=SZ*(SpEyes(m)+.3f);
            Brief(f.Floor($"Sung ground {m}",foot+SZ*.1f,2.3f,sea,Surface.Sundial,.7f),land,.8f,.3f).SpinDegreesPerSecond=60;
        }
        f.Lasts(last+1.05f);
        return born+blow;
    }

    // ── Jungle Stalker · Night Prowl · shadow panther ────────────────────────
    // A panther of shadow steps out beside the stalker: a long body on four
    // jointed legs, a tail, ears and red eyes that leave red light behind
    // them. It circles wide round the target, springs on it and bites, and
    // bounds home with the life it took glowing in its jaws.
    float F18HcNightProwl(Casting c)
    {
        Color pelt=Rgb(.14f,.07f,.22f),sheen=Rgb(.4f,.2f,.6f),red=Rgb(1,.15f,.12f),fang=Rgb(.62f,.6f,.55f),blood=Rgb(.8f,.08f,.1f),murk=Rgb(.1f,.05f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),last=hit-born,stalk=.55f,go=last-stalk,back=last+.15f,home=last+.75f,gone=home+.15f;
        c.Beats(formed:born+.4f,act:hit-stalk,settle:hit+.15f,end:hit+1.2f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var den=W(c.Source-c.Centre)+ahead*1.1f+cam*.9f+SZ*.78f;var spring=foot-ahead*1+SZ*.9f;
        Vector3 Out(float u)=>den.Lerp(spring,u)+cam*(1.7f*MathF.Sin(u*MathF.PI))+SZ*(.9f*MathF.Sin(MathF.PI*Math.Clamp((u-.72f)/.28f,0,1)));
        Vector3 Home(float u)=>spring.Lerp(den,u)+SZ*(.45f*MathF.Abs(MathF.Sin(u*MathF.PI*3)));
        Vector3 Where(float t)=>t<go?den:t<last?Out((t-go)/stalk):t<back?spring:Home(Math.Min(1,(t-back)/(home-back)));
        HcCharge(f,c,hand,sheen,red,go);
        var cat=HcTour(f,"Panther",Where,0,gone,ahead);
        cat.Sizes.AddRange([(0,.2f),(.35f,1.15f),(last,1.3f),(home,1.1f),(gone,.2f)]);
        HcLamp(cat,c,red,5,2.6f,.15f,gone);
        Piece P(Piece p,float from=.05f)=>HcSpan(On(p,cat),from,gone,.12f);
        P(f.Ovoid("Barrel",den,ahead,.62f,1.5f,pelt,Surface.Runestone));
        P(f.Ovoid("Chest",den+ahead*.48f+SZ*.04f,ahead,.68f,.72f,pelt,Surface.Runestone),.08f);
        P(f.Ovoid("Haunch",den-ahead*.52f+SZ*.02f,ahead,.66f,.72f,pelt,Surface.Runestone),.08f);
        P(f.Ovoid("Spine sheen",den+SZ*.24f,ahead,.2f,1.5f,sheen,Surface.Runestone),.12f);
        P(f.Limb("Neck",den+ahead*.62f+SZ*.1f,den+ahead*1.02f+SZ*.26f,.42f,pelt,Surface.Runestone),.1f);
        P(f.Ovoid("Head",den+ahead*1.16f+SZ*.3f,ahead,.46f,.56f,pelt,Surface.Runestone),.12f);
        P(f.Ovoid("Muzzle",den+ahead*1.44f+SZ*.22f,ahead,.28f,.32f,pelt*1.3f,Surface.Runestone),.14f);
        for(int k=-1;k<=1;k+=2){
            P(f.Limb($"Ear {k}",den+ahead*1.05f+left*(k*.16f)+SZ*.48f,den+ahead*.98f+left*(k*.22f)+SZ*.74f,.18f,pelt,Surface.Runestone,kind:Shape.Cone),.14f);
            var eyeAt=den+ahead*1.3f+left*(k*.17f)+SZ*.38f;
            P(f.Light($"Eye {k}",eyeAt,.3f,red,Surface.Corona,.95f),.16f);
            var trail=P(f.Streak($"Eye light {k}",eyeAt-ahead*1.5f,eyeAt,.22f,red,.6f,Surface.Slipstream),.2f);trail.Lavish=k>0;
            P(f.Limb($"Fang {k}",den+ahead*1.5f+left*(k*.08f)+SZ*.14f,den+ahead*1.52f+left*(k*.08f)-SZ*.08f,.08f,fang,Surface.Ivory,kind:Shape.Cone),.16f);
            // Two legs a side: thigh, shin and paw on a hinge that swings as it runs.
            for(int e=0;e<2;e++){
                var hip=den+ahead*(e==0?.5f:-.5f)+left*(k*.24f)-SZ*.12f;
                var leg=On(f.Hub($"Leg {k}/{e}",hip),cat);leg.Hinge=left;
                for(int j=0;j<=16;j++){float t=j*.11f;bool running=t>go&&t<home;leg.Turn.Add((t,running?((j+e+(k>0?1:0))%2==0?34:-34):0));}
                var knee=hip-SZ*.36f+ahead*.08f;var paw=knee-SZ*.34f-ahead*.04f;
                HcSpan(On(f.Limb($"Thigh {k}/{e}",hip,knee,.24f,pelt,Surface.Runestone),leg),.1f,gone,.12f);
                HcSpan(On(f.Limb($"Shin {k}/{e}",knee,paw,.16f,pelt,Surface.Runestone),leg),.12f,gone,.12f).Lavish=k>0&&e==1;
                HcSpan(On(f.Ovoid($"Paw {k}/{e}",paw+ahead*.06f,ahead,.18f,.26f,pelt*1.3f,Surface.Runestone),leg),.14f,gone,.12f);
            }
        }
        var wag=On(f.Hub("Tail",den-ahead*.82f+SZ*.12f),cat);wag.Hinge=SZ;
        for(int j=0;j<=10;j++)wag.Turn.Add((j*.18f,j%2==0?-22:22));
        Vector3[] tail=[den-ahead*.82f+SZ*.12f,den-ahead*1.3f+SZ*.02f,den-ahead*1.7f+SZ*.14f,den-ahead*1.95f+SZ*.42f];
        for(int i=0;i<3;i++)HcSpan(On(f.Limb($"Tail {i}",tail[i],tail[i+1],.16f-.03f*i,pelt,Surface.Runestone),wag),.12f+.03f*i,gone,.12f);
        var pall=P(f.Light("Shadow",den-SZ*.3f,3,murk,Surface.Smoke,.5f),.02f);pall.Blend=Blend.Alpha;
        HcWake(f,"Stalk",Out,go,stalk,7,1,red,murk);
        HcWake(f,"Bound home",Home,back,home-back,6,1,red,murk);
        for(int i=0;i<6;i++){
            float u=(i+.5f)/6;var print=Out(u);print.Z=.1f;
            var pad=f.Floor($"Pad {i}",print,.5f,red,Surface.Corona,.7f);Brief(pad,go+stalk*u,.6f,.6f);pad.Lavish=i%2==1;
        }
        HcBurst(c,HcWorld(m),born+last,6,18);
        Brief(f.Light("Pounce",chest,3.2f,Colors.White.Lerp(red,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        for(int i=-1;i<=1;i++){
            var rake=f.Limb($"Rake {i}",chest+left*(i*.22f)+SZ*.55f-ahead*.35f,chest+left*(i*.22f+.2f)-SZ*.5f-ahead*.35f,.12f,blood,Surface.Plasma,.9f,Shape.Cone);
            HcGrow(rake,last+.02f*(i+1),.07f,last+.6f,.25f);
        }
        for(int i=0;i<4;i++){
            var drop=f.Ovoid($"Blood {i}",chest,SZ,.12f,.2f,blood,Surface.Mint);
            Arc(drop,chest,foot+SpScatter(i,.9f)+SZ*.05f,.5f,6);Brief(drop,last+.02f*i,.4f);drop.Lavish=i%2==1;
        }
        Brief(f.Floor("Preyed on",foot+SZ*.1f,2.5f,red,Surface.Fracture,.8f),last,.9f,.3f);
        Vector3 Prize(float t)=>t+last<back?chest.Lerp(spring+ahead*.9f,Math.Min(1,t/.1f)):Where(t+last)+SZ*.2f;
        var life=HcTour(f,"Life",Prize,last,gone);
        life.Sizes.AddRange([(0,.3f),(.1f,1),(home-last,.9f),(gone-last,.1f)]);
        HcSpan(On(f.Ovoid("Life body",chest,SZ,.42f,.48f,red,Surface.Plasma,.9f),life),last,gone,.08f).Sparks=(red,36,1.2f,1.1f);
        HcSpan(On(f.Light("Life light",chest,1.6f,red,Surface.Corona,.6f),life),last,gone,.08f);
        Brief(f.Light("Fed",den,2.6f,Colors.White.Lerp(red,.4f),Surface.Starburst,.85f),home-.02f,.28f,.3f);
        var healed=f.Light("Restored",W(c.Source-c.Centre)+SZ*1,2,red,Surface.Corona,.55f);Brief(healed,home,.6f,.6f);healed.Travel=SZ*.6f;healed.Sparks=(red,30,.9f,1.1f);
        f.Lasts(last+1.3f);
        return born+go;
    }

    // ── Ogre Brute · Belly Laugh · bouncing hoops of laughter ────────────────
    // The ogre slaps its belly and laughs three times. Each laugh shakes a
    // fat orange hoop off its belly that tumbles end over end, bounces twice
    // across the ground and lands round an ally like a thrown quoit, where
    // it wobbles and drops.
    float F19HcBellyLaugh(Casting c)
    {
        Color hoop=Rgb(1,.6f,.2f),rim=Rgb(1,.85f,.45f),breath=Rgb(1,.9f,.6f),dust=Rgb(.45f,.35f,.2f),spit=Rgb(.8f,.9f,.6f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born;
        c.Beats(formed:born+.3f,act:hit-.5f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var mouth=SpMouth(c);var self=W(c.Source-c.Centre);var belly=self+ahead*.5f+SZ*1;
        float[] ha=[last-.56f,last-.4f,last-.24f];
        HcLamp(f.Hub("Belly",belly),c,hoop,6,2.8f,ha[0]-.05f,last+.3f);
        for(int i=0;i<3;i++){
            var shake=f.Add($"Belly shake {i}",Shape.Torus,belly,.5f,.5f,rim,Surface.Plain,Aim(ahead)+new Vector3(90,0,0),.8f);
            shake.Thickness=.04f;shake.Segments=28;Brief(shake,ha[i],.3f);shake.GrowTo=3;
            Brief(f.Light($"Ha {i}",mouth,1.8f,Colors.White.Lerp(hoop,.4f),Surface.Starburst,.9f),ha[i]-.02f,.2f,.3f);
            // Breath out of both corners of the mouth, curved up like tusks.
            for(int k=-1;k<=1;k+=2){
                var puff=f.Limb($"Guffaw {i}/{k}",mouth+left*(k*.2f),mouth+left*(k*.75f)+SZ*.7f+ahead*.3f,.4f,breath,Surface.Plasma,.6f,Shape.Cone);
                Brief(puff,ha[i],.3f,.3f);puff.Lavish=k>0;
            }
            for(int k=0;k<3;k++){
                var fleck=f.Ovoid($"Spit {i}/{k}",mouth,SZ,.1f,.16f,spit,Surface.Mint);
                Arc(fleck,mouth,mouth+ahead*(1+.4f*k)+left*(.5f*(k-1))-SZ*1.2f,.5f,6);Brief(fleck,ha[i],.35f);fleck.Lavish=true;
            }
            var thud=f.Floor($"Thud {i}",self+SZ*.1f,2.2f,hoop,Surface.Wave,.7f);Brief(thud,ha[i]+.02f,.45f,.3f);thud.GrowTo=2.6f+.5f*i;thud.Lavish=i<2;
        }
        for(int n=0;n<c.Marks.Length;n++){
            int m=c.Marks[n];var foot=HcFoot(c,m);float tall=SpEyes(m);
            float go=ha[n%3],fly=last-go+.03f*n,land=go+fly,end=land+.75f;
            var over=foot+SZ*(tall*.62f);var onFloor=foot+SZ*.22f;
            Vector3 Where(float t)=>t<fly?belly.Lerp(over,t/fly)+SZ*(1.2f*MathF.Abs(MathF.Sin(t/fly*MathF.Tau))*(1-.3f*t/fly)):over.Lerp(onFloor,Math.Clamp((t-fly-.12f)/.2f,0,1));
            var quoit=HcTour(f,$"Hoop {m}",Where,go,end);
            // It tumbles twice end over end and lands flat.
            quoit.Animate=(p,t)=>{float u=Math.Clamp(t/fly,0,1);var size=p.Node.Scale;p.Node.Basis=new Basis(left,(1-u)*MathF.Tau*2);p.Node.Scale=size;};
            quoit.Sizes.AddRange([(0,.3f),(.1f,.8f),(fly,1),(fly+.06f,1.28f),(fly+.14f,.88f),(fly+.22f,1.1f),(fly+.32f,1),(fly+.65f,1),(fly+.75f,.5f)]);
            HcLamp(quoit,c,hoop,4,2.2f,.05f,fly+.6f);
            var fat=HcSpan(On(f.Add($"Hoop body {m}",Shape.Torus,belly,.86f,.86f,hoop,Surface.Mint),quoit),go,end,.2f);fat.Thickness=.14f;fat.Segments=30;
            var seam=HcSpan(On(f.Add($"Hoop seam {m}",Shape.Torus,belly+SZ*.1f,.86f,.86f,rim,Surface.Bronze),quoit),go,end,.2f);seam.Thickness=.05f;seam.Segments=30;
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+n;
                HcSpan(On(f.Ovoid($"Hoop stud {m}/{i}",belly+new Vector3(.86f*MathF.Cos(a),.86f*MathF.Sin(a),0),SZ,.3f+.06f*i,.34f,rim,Surface.Bronze),quoit),go,end,.2f).Lavish=i==1;
            }
            HcWake(f,$"Hoop wake {m}",u=>Where(u*fly),go,fly,5,.8f,rim,dust);
            // Where it bounces.
            for(int b=0;b<2;b++){
                float u=b==0?.5f:1;var at=belly.Lerp(over,u);at.Z=.1f;
                var bounce=f.Floor($"Bounce {m}/{b}",at,1,hoop,Surface.Wave,.8f);Brief(bounce,go+fly*u,.4f,.4f);bounce.GrowTo=2.4f;bounce.Lavish=b==0;
                var kick=f.Light($"Bounce dust {m}/{b}",at+SZ*.2f,1.1f,dust,Surface.Smoke,.5f);Brief(kick,go+fly*u,.55f,.5f);kick.Travel=SZ*.4f;kick.GrowTo=1.8f;kick.Blend=Blend.Alpha;kick.Lavish=b==0;
            }
            HcBurst(c,Places[m]+Vector3.Up*.6f,born+land,2,8);
            Brief(f.Light($"Ringed {m}",over,2.2f,Colors.White.Lerp(hoop,.4f),Surface.Starburst,.85f),land-.02f,.24f,.3f);
            var cheer=f.Light($"Cheered {m}",foot+SZ*1,1.8f,rim,Surface.Corona,.55f);Brief(cheer,land+.15f,.6f,.6f);cheer.Travel=SZ*.6f;cheer.Sparks=(rim,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+ha[0];
    }
}
