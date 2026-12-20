using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17. This file: the Sand Scarab's sand drill, the Swarm
// Gladiator's laurels, the Hive Oracle's facets, hanging hive and spindle, the Dune Scorpid's sting and its
// scorpion in a cloud, and the Plains Kodo's spirit herd.
public partial class Valley
{
    static Sculptor[] HandCasts09Table()=>[
        new("shelf:hand:kind:50:1:Strip","sand drill",(v,c)=>v.F50HcSandBlast(c),.1f),
        new("kind:51:1:Rally","laurel crowns",(v,c)=>v.F51HcRally(c),0),
        new("kind:52:0","swarm of facets",(v,c)=>v.F52HcFacets(c),.05f),
        new("shelf:hand:kind:52:1:Blight","hanging hive",(v,c)=>v.F52HcBlight(c),.08f),
        new("shelf:hand:kind:52:1:Drain","spindle and thread",(v,c)=>v.F52HcMindTap(c),.06f),
        new("kind:54:0","flung sting",(v,c)=>v.F54HcSting(c),.06f),
        new("shelf:hand:kind:54:1:Blight","scorpion in a cloud",(v,c)=>v.F54HcBlight(c),.1f),
        new("kind:55:1:Roar","spirit herd",(v,c)=>v.F55HcHerdCall(c),0)];

    // ── Sand Scarab · Sand Blast · sand drill ────────────────────────────────
    // A drill of packed golden sand, three turning collars on a point, bores
    // across from the scarab in a stream of grit. It grinds on the dome of
    // the target's ward, and the dome wears thin and blows away downwind in
    // flakes.
    float F50HcSandBlast(Casting c)
    {
        Color sand=Rgb(.95f,.78f,.35f),dark=Rgb(.6f,.45f,.2f),pale=Rgb(1,.95f,.7f),ward=Rgb(.4f,.75f,1),wpale=Rgb(.85f,.95f,1),dust=Rgb(.5f,.42f,.24f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.26f,go=last-fly-.14f,touch=go+fly,worn=last+.45f;
        c.Beats(formed:born+.3f,act:hit-fly-.14f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var way=(chest-hand).Normalized();var stop=chest-way*1.25f;
        Vector3 Bore(float t)=>t<go?hand:t<touch?hand.Lerp(stop,(t-go)/fly):stop+way*(.05f*MathF.Sin(t*60));
        HcCharge(f,c,hand,sand,pale,go);
        var drill=HcTour(f,"Drill",Bore,.05f,last+.2f);
        drill.Animate=(p,t)=>{var size=p.Node.Scale;p.Node.Basis=new Basis(way,t*26);p.Node.Scale=size;};
        drill.Sizes.AddRange([(0,.1f),(.22f,1.1f),(touch-.05f,1.3f),(last+.05f,1.3f),(last+.15f,.3f)]);
        HcLamp(drill,c,sand,5.5f,3,.1f,last+.1f);
        Piece D(Piece p,float from=.05f)=>HcSpan(On(p,drill),from,last+.2f,.08f);
        D(f.Limb("Point",hand-way*.1f,hand+way*1.15f,.6f,sand,Surface.Masonry,kind:Shape.Cone));
        D(f.Limb("Shank",hand-way*.9f,hand,.36f,dark,Surface.Masonry),.07f);
        for(int i=0;i<3;i++){
            var collar=D(f.Add($"Collar {i}",Shape.Torus,hand+way*(.05f+.3f*i),.33f-.08f*i,.33f-.08f*i,i%2==0?dark:pale,Surface.Masonry,Aim(way)+new Vector3(90+14,0,0)),.08f+.02f*i);collar.Thickness=.07f;collar.Segments=18;
        }
        var haze=D(f.Light("Drill haze",hand,1.8f,pale,Surface.Corona,.5f),.1f);haze.Sparks=(pale,36,1.8f,1.1f);
        // The stream that carries it: grains of unequal size running the same road.
        for(int i=0;i<8;i++){
            float big=.1f+.1f*MathF.Abs(MathF.Sin(i*2.1f)),start=go+.03f*i;
            var grain=f.Ovoid($"Grain {i}",hand,SZ,big,big*.8f,i%2==0?sand:dark,Surface.Masonry);
            grain.Path.AddRange([hand+SpScatter(i,.2f),stop+SpScatter(i+2,.35f),chest+way*(1.4f+.2f*(i%3))+SpScatter(i,.5f)+SZ*.3f]);
            grain.Duration=fly+.25f;HcSpan(grain,start,start+fly+.25f,.06f);grain.Lavish=i%2==1;
        }
        HcWake(f,"Grit",u=>hand.Lerp(stop,u),go,fly,6,1,pale,dust);
        // The ward: a dome in two shells and a rim. It thins while the drill grinds and goes in flakes.
        for(int i=0;i<2;i++){
            var shell=f.Ovoid($"Dome {i}",chest+SZ*.1f,SZ,1.9f-.2f*i,1.9f-.2f*i,i==0?ward:wpale,Surface.Plasma,.4f);shell.FadeIn=.12f;
            shell.Sizes.AddRange([(0,1),(touch-go+.1f,1),(last-go+.1f,.92f)]);HcSpan(shell,go-.1f,last,.03f);shell.UvScroll=new(.3f,.2f);
        }
        var band=f.Add("Dome rim",Shape.Torus,chest-SZ*.5f,.9f,.9f,wpale,Surface.Plain,default,.7f);band.Thickness=.03f;band.Segments=30;band.FadeIn=.12f;HcSpan(band,go-.1f,last,.03f);
        for(int i=0;i<3;i++){
            var grind=f.Light($"Grinding {i}",stop+way*.75f+SpScatter(i,.2f),1.1f,pale,Surface.Starburst,.9f);Brief(grind,touch+.045f*i,.14f,.4f);grind.Lavish=i==1;
        }
        HcBurst(c,HcWorld(m),born+last,6,24);
        Brief(f.Light("Worn through",chest,3.4f,Colors.White.Lerp(ward,.3f),Surface.Starburst,.95f),last-.02f,.28f,.3f);
        for(int i=0;i<9;i++){
            float a=i*2.4f;var from=chest+new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),.5f*MathF.Sin(a*1.3f));
            var flake=f.Ovoid($"Flake {i}",from,(from-chest).Normalized(),.4f-.03f*(i%4),.05f,i%2==0?ward:wpale,Surface.Plasma,.6f);
            flake.Path.AddRange([from,from+way*(1.6f+.3f*(i%3))+SZ*(.3f*MathF.Sin(i)),from+way*(3+.4f*(i%3))-SZ*.5f]);Brief(flake,last+.03f*i,.5f);flake.SwingDegrees=300;flake.Lavish=i%2==1;
        }
        for(int i=0;i<3;i++){var blown=f.Streak($"Blown sand {i}",chest-way*.4f+SZ*(.4f*(i-1)),chest+way*2.4f+SZ*(.4f*(i-1)),.45f,pale,.6f,Surface.Slipstream);Brief(blown,last+.03f*i,.4f,.4f);blown.Lavish=i!=1;}
        var drift=f.Floor("Drift",foot+way*.6f+SZ*.09f,2.6f,sand,Surface.Fracture,.75f);Brief(drift,last,.9f,.4f);
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Swarm Gladiator · Rally · laurel crowns ──────────────────────────────
    // The gladiator shouts and a victor's crown is thrown up for each ally:
    // a hoop of bronze with red and bronze leaves all round it and two
    // ribbons behind. Each turns through the air and settles on its ally's
    // head.
    float F51HcRally(Casting c)
    {
        Color bronze=Rgb(.8f,.55f,.22f),red=Rgb(.9f,.15f,.12f),pale=Rgb(1,.85f,.5f),ribbon=Rgb(.75f,.1f,.1f),dust=Rgb(.45f,.3f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born;
        c.Beats(formed:born+.3f,act:hit-.45f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var mouth=SpMouth(c);var self=W(c.Source-c.Centre);
        HcLamp(f.Hub("Shout lamp",mouth),c,red,5.5f,2.6f,last-.55f,last+.3f);
        var ground=f.Floor("Arena ground",self+SZ*.1f,2.6f,red,Surface.Sundial,.7f);ground.FadeIn=.15f;ground.SpinDegreesPerSecond=80;SpUntil(ground,last+.4f,.3f);
        for(int n=0;n<c.Marks.Length;n++){
            int m=c.Marks[n];var crownAt=HcCrown(c,m)+SZ*.1f;var foot=HcFoot(c,m);
            float fly=.36f,land=last-.07f*(c.Marks.Length-1-n),go=land-fly,s0=go-.06f,end=land+.65f;
            var from=mouth+SZ*.3f;var toss=HcLob(from,crownAt,1.7f);
            var cry=f.Add($"Cry {n}",Shape.Torus,mouth,.25f,.25f,red,Surface.Plain,Aim(ahead)+new Vector3(90,0,0),.85f);cry.Thickness=.06f;cry.Segments=22;Brief(cry,go,.32f);cry.GrowTo=4;cry.Travel=ahead*.7f+SZ*.5f;
            Brief(f.Light($"Shout {n}",mouth,1.7f,Colors.White.Lerp(red,.4f),Surface.Starburst,.9f),go-.02f,.2f,.3f);
            Vector3 Where(float t)=>t<.06f?from:t<.06f+fly?toss((t-.06f)/fly):crownAt;
            var wreath=HcTour(f,$"Crown {m}",Where,s0,end);
            // Two turns end over end on the way, flat when it lands.
            wreath.Animate=(p,t)=>{float u=Math.Clamp((t-.06f)/fly,0,1);var size=p.Node.Scale;p.Node.Basis=new Basis(left,(1-u)*MathF.Tau*2);p.Node.Scale=size;};
            wreath.Sizes.AddRange([(0,.2f),(.08f,1),(.06f+fly,1.1f),(.06f+fly+.07f,1.3f),(.06f+fly+.16f,1),(end-s0-.12f,1),(end-s0,.3f)]);
            HcLamp(wreath,c,pale,4,2.2f,.03f,.06f+fly+.5f);
            Piece Cr(Piece p)=>HcSpan(On(p,wreath),s0,end,.15f);
            var hoop=Cr(f.Add($"Hoop {m}",Shape.Torus,from,.44f,.44f,bronze,Surface.Bronze));hoop.Thickness=.05f;hoop.Segments=26;
            for(int i=0;i<10;i++){
                float a=i*MathF.Tau/10;var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var tangent=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
                Cr(f.Ovoid($"Leaf {m}/{i}",from+radial*.46f+tangent*.08f+SZ*.06f,(SZ*.7f+radial*.7f).Normalized(),.3f-.03f*(i%3),.05f,i%2==0?bronze:red,Surface.Mint)).Lavish=i%3==2;
            }
            for(int k=-1;k<=1;k+=2)Cr(f.Limb($"Ribbon {m}/{k}",from-ahead*.44f+left*(k*.06f),from-ahead*.9f+left*(k*.22f)-SZ*.3f,.16f,ribbon,Surface.Folio,kind:Shape.Cone)).Lavish=k>0;
            HcWake(f,$"Crown wake {m}",toss,go,fly,4,.7f,pale,dust);
            HcBurst(c,HcWorld(m,1),born+land,2,8);
            Brief(f.Light($"Crowned {m}",crownAt,2.2f,Colors.White.Lerp(pale,.4f),Surface.Starburst,.9f),land-.02f,.24f,.3f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+n;var leaf=f.Ovoid($"Thrown leaf {m}/{i}",crownAt,(SZ+SX*.5f).Normalized(),.2f,.04f,i%2==0?red:bronze,Surface.Mint);
                Arc(leaf,crownAt,foot+new Vector3(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.06f),.5f,7);Brief(leaf,land+.02f*i,.6f);leaf.SwingDegrees=280;leaf.Lavish=i%2==1;
            }
            var cheer=f.Light($"Cheered {m}",foot+SZ*1,1.8f,red,Surface.Corona,.55f);Brief(cheer,land+.12f,.6f,.6f);cheer.Travel=SZ*.6f;cheer.Sparks=(pale,30,.9f,1.1f);
            Brief(f.Floor($"Rallied {m}",foot+SZ*.1f,2.2f,red,Surface.Sundial,.75f),land,.8f,.3f).SpinDegreesPerSecond=-80;
        }
        f.Lasts(last+1.05f);
        return born+last-.45f;
    }

    // ── Hive Oracle · Hex · swarm of facets ──────────────────────────────────
    // A dome of twelve violet facets, a compound eye, forms at the oracle's
    // hand. It is thrown, comes apart in flight into its facets, and they
    // close in a ring round the target and all look at it at once.
    float F52HcFacets(Casting c)
    {
        Color facet=Rgb(.7f,.35f,1),rim=Rgb(.2f,.08f,.32f),pale=Rgb(.92f,.8f,1),murk=Rgb(.18f,.08f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.26f,go=last-fly,held=last+.5f;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        HcCharge(f,c,hand,facet,pale,go);
        var lampAt=f.Hub("Eye lamp",hand);lampAt.Path.AddRange([hand,hand,chest]);lampAt.PathAt.AddRange([0,go,last]);HcLamp(lampAt,c,facet,5.5f,3.2f,.1f,held);
        var dome=f.Ovoid("Dome",hand-ahead*.1f,ahead,.7f,.5f,rim,Surface.Runestone);dome.Sizes.AddRange([(0,.1f),(.2f,1)]);HcSpan(dome,.05f,go+.04f,.04f);
        // Twelve facets on a dome while they are an eye, on a ring round the foe when they are not.
        for(int i=0;i<12;i++){
            float z=.9f-.75f*(i/11f),r=MathF.Sqrt(1-z*z),a=i*2.4f;
            var onDome=hand+(ahead*z+SZ*(r*MathF.Cos(a))+left*(r*MathF.Sin(a)))*.4f;var normal=(onDome-hand).Normalized();
            float b=i*MathF.Tau/12;var onRing=chest+new Vector3(1.05f*MathF.Cos(b),1.05f*MathF.Sin(b),.45f*MathF.Sin(b*3));
            var eye=f.Hub($"Facet {i}",onDome);eye.StartAt=.05f+.012f*i;float s=eye.StartAt;
            var mid=hand.Lerp(chest,.5f)+SZ*(.8f+.4f*MathF.Sin(i*1.9f))+left*(.9f*MathF.Sin(i*2.7f));
            eye.Path.AddRange([onDome,onDome,mid,onRing,onRing]);eye.PathAt.AddRange([0,go-s,go-s+fly*.55f,last-s-.02f*(i%3),held-s]);
            // It faces out of the dome, then turns to face the foe.
            var look=(chest-onRing).Normalized();
            eye.Animate=(p,t)=>{float u=Math.Clamp((t-(go-s))/fly,0,1);var size=p.Node.Scale;p.Node.Basis=HcTurnTo(normal,normal.Lerp(look,u));p.Node.Scale=size;};
            eye.Sizes.AddRange([(0,.1f),(.14f,1),(go-s,1),(last-s,1.5f),(held-s-.1f,1.5f),(held-s,.2f)]);
            HcSpan(On(f.Ovoid($"Lens {i}",onDome,normal,.24f,.07f,i%3==0?pale:facet,Surface.Plasma,.9f),eye),s,held,.1f).Lavish=false;
            var ring=HcSpan(On(f.Add($"Lens rim {i}",Shape.Torus,onDome,.12f,.12f,rim,Surface.Runestone,Aim(normal)+new Vector3(90,0,0)),eye),s,held,.1f);ring.Thickness=.025f;ring.Segments=6;ring.Lavish=i%2==1;
            var sight=f.Streak($"Sight {i}",onRing,chest,.1f,facet,.6f,Surface.Slipstream);Brief(sight,last-.02f,.45f,.5f);sight.Lavish=i%2==1;
            if(i%4==0)HcWake(f,$"Facet trail {i}",u=>onDome.Lerp(mid,Math.Min(1,u*2)).Lerp(onRing,Math.Max(0,u*2-1)),go,fly,3,.5f,pale,murk);
        }
        HcBurst(c,HcWorld(m),born+last,5,16);
        Brief(f.Light("Seen",chest,3,Colors.White.Lerp(facet,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        for(int i=0;i<3;i++){var fume=f.Light($"Hex fume {i}",chest+SpScatter(i,.35f),1.3f,i==1?pale:facet,Surface.Smoke,.5f);Brief(fume,last+.06f*i,.75f,.5f);fume.Travel=SZ*.7f;fume.GrowTo=1.8f;fume.Lavish=i==2;}
        var seal=f.Floor("Watched",foot+SZ*.1f,2.4f,facet,Surface.Iris,.8f);Brief(seal,last,.85f,.3f);
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Hive Oracle · Blight · hanging hive ──────────────────────────────────
    // A paper hive in five swelling bands with a hole at its foot is cast
    // out over the enemy and hangs there. It shakes, bees come circling out
    // of it, and green pollen sifts down in a column onto every foe.
    float F52HcBlight(Casting c)
    {
        Color paper=Rgb(.7f,.62f,.42f),seamc=Rgb(.45f,.38f,.24f),pollen=Rgb(.7f,.92f,.25f),dustc=Rgb(.45f,.55f,.15f),bee=Rgb(.95f,.75f,.15f),stripe=Rgb(.12f,.1f,.06f),wingc=Rgb(.85f,.95f,.95f),murk=Rgb(.2f,.26f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.28f,go=last-.62f,hang=go+fly,done=last+.4f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var over=SZ*2.3f-ahead*1;var course=HcLob(hand,over,.5f);
        HcCharge(f,c,hand,pollen,paper,go);
        var hive=HcRide(f,"Hive",course,.04f,go,fly);
        // It shakes from side to side while it sheds.
        hive.Hinge=ahead;for(int j=0;j<=12;j++)hive.Turn.Add((hang-.04f+j*.05f,j%2==0?-9:9));
        hive.Sizes.AddRange([(0,.1f),(.22f,1),(hang-.04f,1.5f),(done,1.5f),(done+.2f,.4f)]);
        HcLamp(hive,c,pollen,6.5f,2.8f,.1f,done);
        Piece Hv(Piece p,float from=.04f)=>HcSpan(On(p,hive),from,done+.2f,.15f);
        float[] girth=[.5f,.82f,.98f,.86f,.56f];
        for(int i=0;i<girth.Length;i++){
            Hv(f.Ovoid($"Band {i}",hand+SZ*(.36f*(2-i)),SZ,girth[i],.44f,i%2==0?paper:paper*.88f,Surface.Folio),.04f+.02f*i);
            if(i<4){var seam=Hv(f.Add($"Seam {i}",Shape.Torus,hand+SZ*(.36f*(2-i)-.18f),(girth[i]+girth[i+1])*.24f,(girth[i]+girth[i+1])*.24f,seamc,Surface.Folio),.06f+.02f*i);seam.Thickness=.03f;seam.Lavish=i%2==1;}
        }
        Hv(f.Limb("Stalk",hand+SZ*.85f,hand+SZ*1.2f,.1f,seamc,Surface.Bark),.04f);
        Hv(f.Ovoid("Door",hand-SZ*.86f,SZ,.24f,.1f,stripe,Surface.Runestone),.1f);
        HcWake(f,"Hive wake",course,go,fly,5,1,pollen,murk);
        // Bees: four, each a striped body with two wings, wheeling round the hive at their own pace.
        for(int b=0;b<4;b++){
            int lane=b;float start=hang+.04f*b,r=.9f+.2f*(b%2);
            Vector3 Circle(float t)=>over-SZ*(.3f+.25f*lane)+new Vector3(r*MathF.Cos(t*(7+lane)+lane*1.6f),r*MathF.Sin(t*(7+lane)+lane*1.6f),.2f*MathF.Sin(t*13+lane));
            var bug=HcTour(f,$"Bee {b}",Circle,start,done,ahead);bug.Sizes.AddRange([(0,.2f),(.08f,1.4f),(done-start-.1f,1.4f),(done-start,.2f)]);
            var at=Circle(0);
            HcSpan(On(f.Ovoid($"Bee body {b}",at,ahead,.16f,.3f,bee,Surface.Mint),bug),start,done,.1f);
            HcSpan(On(f.Ovoid($"Bee stripe {b}",at-ahead*.04f,ahead,.17f,.08f,stripe,Surface.Runestone),bug),start,done,.1f).Lavish=true;
            for(int k=-1;k<=1;k+=2){var wing=HcSpan(On(f.Ovoid($"Bee wing {b}/{k}",at+left*(k*.14f)+SZ*.08f,SZ,.24f,.02f,wingc,Surface.Plasma,.6f),bug),start,done,.1f);wing.FlashEvery=.05f;wing.FlashOn=.035f;wing.Lavish=b%2==1;}
        }
        var door=over-SZ*1.3f;
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);var sift=HcLob(door,chest,.3f);
            for(int i=0;i<5;i++){
                float big=.12f+.1f*MathF.Abs(MathF.Sin(i*2.3f+n)),start=hang+.05f+.05f*i,over2=last+.03f*i-start;
                var mote=f.Ovoid($"Pollen {m}/{i}",door,SZ,big,big,i%2==0?pollen:dustc,Surface.Mint);
                for(int j=0;j<=8;j++){float v=j/8f;mote.Path.Add(sift(v)+SpScatter(i+n,.3f)*MathF.Sin(v*MathF.PI));}
                mote.Duration=over2;HcSpan(mote,start,start+over2,.04f);mote.Lavish=i>=3;
            }
            HcWake(f,$"Sifting {m}",sift,hang+.08f,last-hang-.08f,4,.8f,pollen,murk);
            HcBurst(c,HcWorld(m),born+last,4,12);
            Brief(f.Light($"Dusted {m}",chest,2.4f,Colors.White.Lerp(pollen,.4f),Surface.Starburst,.9f),last-.02f,.24f,.3f);
            for(int i=0;i<3;i++){var haze=f.Light($"Pollen haze {m}/{i}",chest+SpScatter(i+n,.35f),1.4f,i==1?pollen:dustc,Surface.Smoke,.5f);Brief(haze,last+.06f*i,.8f,.5f);haze.Travel=SZ*.5f;haze.GrowTo=1.8f;haze.Lavish=i==2;}
            Brief(f.Floor($"Pollen ground {m}",foot+SZ*.1f,2.3f,pollen,Surface.Fracture,.7f),last,.85f,.3f);
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Hive Oracle · Mind Tap · spindle and thread ──────────────────────────
    // A spindle stands turning at the oracle's hand, a rod with a round
    // whorl on it. A purple thread comes off the target's brow in loops and
    // winds onto it, the spindle fattens, and a glowing eye is left open on
    // the foe where the thread came out.
    float F52HcMindTap(Casting c)
    {
        Color wood=Rgb(.5f,.38f,.24f),thread=Rgb(.75f,.4f,1),pale=Rgb(.95f,.82f,1),gold=Rgb(1,.85f,.4f),murk=Rgb(.2f,.1f,.32f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,catchAt=last-.3f,full=last+.5f,gone=full+.25f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var foot=HcFoot(c,m);var brow=foot+SZ*SpEyes(m)+cam*.2f;
        HcCharge(f,c,hand,thread,pale,catchAt);
        var spin=f.Hub("Spindle",hand);HcSpin(spin,SZ,20);
        spin.Sizes.AddRange([(0,.1f),(.25f,1.3f),(gone-.15f,1.3f),(gone,.3f)]);
        HcLamp(spin,c,thread,5,2.8f,last,gone);
        Piece Sp(Piece p,float from)=>HcSpan(On(p,spin),from,gone,.12f);
        Sp(f.Limb("Rod",hand-SZ*.75f,hand+SZ*.75f,.07f,wood,Surface.Plank),.03f);
        Sp(f.Limb("Rod point",hand+SZ*.7f,hand+SZ*.95f,.1f,wood,Surface.Plank,kind:Shape.Cone),.05f);
        Sp(f.Ovoid("Whorl",hand-SZ*.45f,SZ,.5f,.16f,gold,Surface.Bronze),.06f);
        Sp(f.Ovoid("Notch",hand-SZ*.45f+SX*.22f,SZ,.1f,.18f,wood,Surface.Plank),.08f);
        // The thread on the spindle grows as it winds.
        var cop=On(f.Ovoid("Wound thread",hand+SZ*.05f,SZ,.5f,.75f,thread,Surface.Mint),spin);cop.Sizes.AddRange([(0,.15f),(full-last,1)]);HcSpan(cop,last,gone,.12f);
        for(int i=0;i<3;i++){var wrap=On(f.Add($"Wrap {i}",Shape.Torus,hand+SZ*(-.15f+.2f*i),.2f,.2f,pale,Surface.Mint,new(8*(i-1),5,0)),spin);wrap.Thickness=.03f;wrap.Segments=18;HcGrow(wrap,last+.12f*i+.1f,.1f,gone,.12f);wrap.Lavish=i==1;}
        // The thread itself: lengths along a road that loops, drawn from the brow toward the spindle.
        Vector3 Road(float u)=>brow.Lerp(hand,u)+(SZ*MathF.Sin(u*MathF.Tau*2.5f)+cam*MathF.Cos(u*MathF.Tau*2.5f))*(.45f*MathF.Sin(u*MathF.PI))+SZ*(.5f*MathF.Sin(u*MathF.PI));
        const int n=18;
        for(int i=0;i<n;i++){
            float u0=i/(float)n,u1=(i+1f)/n;
            var length=f.Limb($"Thread {i}",Road(u0),Road(u1),.06f,i%4==3?pale:thread,Surface.Plasma,.9f);
            // Drawn out from the brow end; reeled in from the same end when the pull is over.
            HcSpan(length,catchAt+(last-catchAt)*u1,last+.1f+(full-last-.1f)*u1,.05f);length.Lavish=i%3==2;
        }
        for(int i=0;i<4;i++){
            var bead=f.Light($"Thought {i}",brow,.5f,pale,Surface.Spark,.95f);for(int j=0;j<=12;j++)bead.Path.Add(Road(j/12f));
            bead.Duration=.3f;HcSpan(bead,last+.09f*i,last+.09f*i+.3f,.04f);bead.Lavish=i%2==1;
        }
        HcWake(f,"Drawn thought",Road,last,.4f,5,.6f,pale,murk);
        HcBurst(c,HcWorld(m,1),born+last,5,14);
        Brief(f.Light("Tapped",brow,2.8f,Colors.White.Lerp(thread,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        // The eye left open on the brow: a lens, a pupil and a turning ring.
        var open=brow+cam*.12f;
        HcGrow(f.Ovoid("Brow eye",open,cam,.42f,.12f,thread,Surface.Plasma,.95f),last,.08f,full,.2f);
        HcGrow(f.Ovoid("Brow pupil",open+cam*.05f,cam,.16f,.08f,murk,Surface.Runestone),last+.03f,.08f,full,.2f);
        var whirl=f.Add("Swirl",Shape.Torus,open,.36f,.36f,pale,Surface.Plain,Aim(cam)+new Vector3(90,0,0),.8f);whirl.Thickness=.03f;whirl.Segments=24;whirl.SpinDegreesPerSecond=400;HcGrow(whirl,last+.03f,.08f,full,.2f);
        Brief(f.Floor("Tapped ground",foot+SZ*.1f,2.4f,thread,Surface.Accretion,.75f),last,.9f,.3f).SpinDegreesPerSecond=-200;
        Brief(f.Light("Full",hand,2.4f,Colors.White.Lerp(thread,.4f),Surface.Starburst,.85f),full-.04f,.28f,.3f);
        f.Lasts(last+1.05f);
        return born+catchAt;
    }

    // ── Dune Scorpid · Hex · flung sting ─────────────────────────────────────
    // The end of a scorpion's tail, two armoured joints, a swollen bulb and
    // a hooked sting, is flung at the target with drops of green trailing
    // from its point. It hooks into the foe, the bulb squeezes twice, and
    // green runs out across the ground from where it struck.
    float F54HcSting(Casting c)
    {
        Color shell=Rgb(.5f,.36f,.16f),dark=Rgb(.24f,.16f,.08f),venom=Rgb(.5f,1,.25f),pale=Rgb(.85f,1,.6f),murk=Rgb(.12f,.26f,.06f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.26f,go=last-fly,held=last+.55f,s0=.05f;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var way=(chest-hand).Normalized();
        var course=HcBend(hand,chest-way*.75f,SZ*.8f);
        HcCharge(f,c,hand,venom,pale,go);
        Vector3 Where(float t)=>t<go-s0?hand:t<last-s0?course((t-(go-s0))/fly):chest-way*.75f;
        var tail=HcTour(f,"Sting",Where,s0,held);
        // One tumble on the way, point first when it lands.
        tail.Animate=(p,t)=>{float u=Math.Clamp((t-(go-s0))/fly,0,1);var size=p.Node.Scale;p.Node.Basis=new Basis(way.Cross(SZ).Normalized(),(1-u)*MathF.Tau);p.Node.Scale=size;};
        tail.Sizes.AddRange([(0,.1f),(.2f,1.1f),(last-s0,1.4f),(held-s0-.1f,1.4f),(held-s0,.3f)]);
        HcLamp(tail,c,venom,5.5f,3.2f,.08f,held-s0);
        Piece T(Piece p,float from=.05f)=>HcSpan(On(p,tail),from,held,.12f);
        T(f.Ovoid("Joint",hand-way*.75f,way,.36f,.44f,shell,Surface.Runestone));
        T(f.Ovoid("Second joint",hand-way*.38f,way,.4f,.46f,dark,Surface.Runestone),.07f);
        var bulb=On(f.Ovoid("Bulb",hand+way*.05f,way,.56f,.6f,shell,Surface.Runestone),tail);
        bulb.Sizes.AddRange([(0,1),(last-s0+.08f,1),(last-s0+.14f,.74f),(last-s0+.24f,1),(last-s0+.3f,.74f),(last-s0+.4f,.95f)]);HcSpan(bulb,.08f,held,.12f);
        T(f.Limb("Sting",hand+way*.25f+SZ*.1f,hand+way*.6f+SZ*.3f,.22f,dark,Surface.Runestone),.1f);
        T(f.Limb("Hook",hand+way*.6f+SZ*.3f,hand+way*.9f-SZ*.06f,.2f,dark,Surface.Runestone,kind:Shape.Cone),.12f);
        var tipGlow=T(f.Light("Venom point",hand+way*.9f-SZ*.06f,.7f,venom,Surface.Corona,.9f),.12f);tipGlow.Sparks=(venom,36,1.3f,1.1f);
        for(int i=0;i<3;i++){var ridge=T(f.Limb($"Ridge {i}",hand-way*(.75f-.38f*i)+SZ*.18f,hand-way*(.75f-.38f*i)+SZ*.36f,.1f,dark,Surface.Runestone,kind:Shape.Cone),.08f);ridge.Lavish=i==1;}
        for(int i=0;i<4;i++){
            var u=.2f+.2f*i;var from=course(u);var down=from;down.Z=.06f;
            var drop=f.Ovoid($"Venom drop {i}",from,SZ,.12f,.2f,venom,Surface.Mint);drop.Path.AddRange([from,down]);Brief(drop,go+fly*u,.22f);drop.Lavish=i%2==1;
            var splat=f.Floor($"Splat {i}",down+SZ*.04f,.6f,venom,Surface.Corona,.8f);Brief(splat,go+fly*u+.2f,.55f,.5f);splat.Lavish=i%2==1;
        }
        HcWake(f,"Sting wake",course,go,fly,6,.9f,pale,murk);
        HcBurst(c,HcWorld(m),born+last,5,16);
        Brief(f.Light("Stung",chest,3,Colors.White.Lerp(venom,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        // Green runs out over the ground in five crooked veins.
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.3f;var end=foot+new Vector3(1.4f*MathF.Cos(a),1.4f*MathF.Sin(a),.09f);var mid=foot.Lerp(end,.5f)+SpScatter(i,.22f)+SZ*.09f;
            var first=f.Limb($"Vein {i}/a",foot+SZ*.09f,mid,.08f,venom,Surface.Plasma,.9f);HcGrow(first,last+.1f+.03f*i,.08f,last+.8f,.25f);first.Lavish=i%2==1;
            var second=f.Limb($"Vein {i}/b",mid,end,.05f,pale,Surface.Plasma,.9f,Shape.Cone);HcGrow(second,last+.18f+.03f*i,.08f,last+.8f,.25f);second.Lavish=true;
        }
        for(int i=0;i<3;i++){var fume=f.Light($"Venom fume {i}",chest+SpScatter(i,.35f),1.3f,i==1?pale:murk,Surface.Smoke,.5f);Brief(fume,last+.1f+.06f*i,.7f,.5f);fume.Travel=SZ*.7f;fume.GrowTo=1.8f;fume.Blend=i==1?Blend.Additive:Blend.Alpha;fume.Lavish=i==2;}
        Brief(f.Floor("Envenomed",foot+SZ*.1f,2.4f,venom,Surface.Accretion,.75f),last+.1f,.8f,.3f).SpinDegreesPerSecond=-60;
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Dune Scorpid · Blight · scorpion in a cloud ──────────────────────────
    // A dark cloud rolls out from the scorpid with a black scorpion riding
    // in it: a plated back, six legs, two arms with pincers that snap, and
    // a tail arched over its head. It strikes down with the tail as it
    // passes over the enemy, and the cloud settles on every foe.
    float F54HcBlight(Casting c)
    {
        Color black=Rgb(.07f,.06f,.07f),plate=Rgb(.2f,.17f,.2f),venom=Rgb(.5f,1,.25f),smog=Rgb(.18f,.2f,.12f),murk=Rgb(.08f,.1f,.05f),pale=Rgb(.8f,1,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,go=last-.6f,roll=.34f,strike=last-.1f,done=last+.3f,gone=done+.3f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var over=SZ*2-ahead*1.1f;var course=HcLob(hand,over,.3f);
        HcCharge(f,c,hand,venom,pale,go);
        var bank=HcRide(f,"Cloud",course,0,go,roll);
        bank.Sizes.AddRange([(0,.2f),(.25f,.8f),(go,1),(go+roll,1.5f),(done,1.6f),(gone,.6f)]);
        HcLamp(bank,c,venom,7,2.8f,.1f,done);
        Piece K(Piece p,float from=.03f)=>HcSpan(On(p,bank),from,gone,.25f);
        (float x,float y,float z,float w)[] rolls=[(-.2f,0,-.45f,1.5f),(.6f,.6f,-.4f,1.1f),(-.7f,-.7f,-.42f,1.2f),(.5f,-.6f,-.5f,1),(-.6f,.7f,-.5f,.9f)];
        for(int i=0;i<rolls.Length;i++){var (x,y,z,w)=rolls[i];var puff=K(f.Ovoid($"Smog {i}",hand+ahead*x+left*y+SZ*z,SZ,w,w*.7f,i%2==0?smog:murk,Surface.Plasma,.6f),.03f*i);puff.Blend=Blend.Alpha;puff.UvScroll=new(.3f,.2f);puff.Lavish=i==4;}
        // The scorpion, head toward the enemy.
        K(f.Ovoid("Back",hand,ahead,.6f,.9f,black,Surface.Runestone),.08f);
        K(f.Ovoid("Head plate",hand+ahead*.5f,ahead,.5f,.4f,plate,Surface.Runestone),.1f);
        for(int i=0;i<3;i++)K(f.Ovoid($"Back plate {i}",hand-ahead*(.1f+.2f*i)+SZ*.1f,ahead,.56f-.06f*i,.24f,plate,Surface.Runestone),.1f+.02f*i).Lavish=i==1;
        for(int k=-1;k<=1;k+=2){
            for(int i=0;i<3;i++){
                var hip=hand+ahead*(.25f-.25f*i)+left*(k*.26f);var knee=hip+left*(k*.45f)+SZ*.22f;
                K(f.Limb($"Leg {k}/{i}",hip,knee,.07f,black,Surface.Runestone),.12f);
                K(f.Limb($"Shank {k}/{i}",knee,knee+left*(k*.3f)-SZ*.5f,.05f,black,Surface.Runestone,kind:Shape.Cone),.13f).Lavish=i==1;
            }
            // An arm in two lengths and a pincer of two fingers on a hinge.
            var shoulder=hand+ahead*.6f+left*(k*.22f);var elbow=shoulder+ahead*.4f+left*(k*.42f);var wrist=elbow+ahead*.5f-left*(k*.1f);
            K(f.Limb($"Arm {k}",shoulder,elbow,.14f,black,Surface.Runestone),.12f);
            K(f.Limb($"Forearm {k}",elbow,wrist,.18f,plate,Surface.Runestone),.13f);
            K(f.Ovoid($"Claw palm {k}",wrist+ahead*.12f,ahead,.34f,.4f,black,Surface.Runestone),.14f);
            for(int e=-1;e<=1;e+=2){
                var finger=On(f.Hub($"Pincer {k}/{e}",wrist+ahead*.2f),bank);finger.Hinge=SZ;
                for(int j=0;j<=10;j++)finger.Turn.Add((go+j*.09f,e*(j%2==0?24:-2)));
                HcSpan(On(f.Limb($"Pincer finger {k}/{e}",wrist+ahead*.2f+left*(e*.1f),wrist+ahead*.72f+left*(e*.06f),.14f,black,Surface.Runestone,kind:Shape.Cone),finger),.15f,gone,.25f);
            }
        }
        // The tail: four joints in an arch over the back, on a hinge that whips it down.
        var rootAt=hand-ahead*.55f;
        var whip=On(f.Hub("Tail",rootAt),bank);whip.Hinge=left;whip.Turn.AddRange([(0,0),(strike-.1f,-14),(strike+.03f,46),(done,10),(gone,0)]);
        Vector3[] arch=[rootAt,rootAt-ahead*.4f+SZ*.45f,rootAt-ahead*.3f+SZ*1,rootAt+ahead*.2f+SZ*1.4f,rootAt+ahead*.75f+SZ*1.45f];
        for(int i=0;i<4;i++){
            HcSpan(On(f.Limb($"Tail joint {i}",arch[i],arch[i+1],.22f-.02f*i,i%2==0?black:plate,Surface.Runestone),whip),.14f+.02f*i,gone,.25f);
            HcSpan(On(f.Ovoid($"Tail knuckle {i}",arch[i+1],SZ,.24f-.02f*i,.24f-.02f*i,black,Surface.Runestone),whip),.14f+.02f*i,gone,.25f).Lavish=i%2==1;
        }
        HcSpan(On(f.Limb("Sting",arch[4],arch[4]+ahead*.4f-SZ*.4f,.18f,black,Surface.Runestone,kind:Shape.Cone),whip),.22f,gone,.25f);
        var drip=HcSpan(On(f.Light("Sting drop",arch[4]+ahead*.4f-SZ*.4f,.6f,venom,Surface.Corona,.9f),whip),.24f,gone,.25f);drip.Sparks=(venom,36,1.2f,1.1f);
        HcWake(f,"Smog trail",course,go,roll,6,1.3f,pale,murk);
        Brief(f.Light("Tail strike",over+ahead*1.2f-SZ*.8f,3.2f,Colors.White.Lerp(venom,.4f),Surface.Starburst,.85f),strike+.02f,.26f,.3f);
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);
            Brief(f.Streak($"Venom line {m}",over+ahead*1.2f-SZ*.9f,chest,.2f,venom,.7f,Surface.Slipstream),strike+.02f,.3f,.5f);
            HcBurst(c,HcWorld(m),born+last,4,14);
            Brief(f.Light($"Stung {m}",chest,2.6f,Colors.White.Lerp(venom,.35f),Surface.Starburst,.9f),last-.02f,.24f,.3f);
            for(int i=0;i<3;i++){
                var settle=f.Light($"Settling {m}/{i}",chest+SpScatter(i+n,.4f)+SZ*.6f,1.4f,i==1?pale:smog,Surface.Smoke,.5f);
                Brief(settle,last+.05f*i,.8f,.5f);settle.Travel=-SZ*.5f;settle.GrowTo=1.9f;settle.Blend=i==1?Blend.Additive:Blend.Alpha;settle.Lavish=i==2;
            }
            for(int i=0;i<2;i++){var run=f.Ovoid($"Venom run {m}/{i}",chest+SpScatter(i,.25f),SZ,.12f,.26f,venom,Surface.Mint);run.Travel=-SZ*(SpEyes(m)*.55f);Brief(run,last+.08f+.12f*i,.4f);run.Lavish=i==1;}
            Brief(f.Floor($"Tainted {m}",foot+SZ*.1f,2.3f,venom,Surface.Fracture,.75f),last,.85f,.3f);
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Plains Kodo · Herd Call · spirit herd ────────────────────────────────
    // The kodo bellows and three spirit kodos come running from behind the
    // party, each a deep body with a horned head, two plates on its back
    // and four short legs. One runs to each ally and through it, and dust
    // stands where they passed.
    float F55HcHerdCall(Casting c)
    {
        Color spirit=Rgb(1,.75f,.35f),hornc=Rgb(.62f,.58f,.48f),platec=Rgb(.6f,.42f,.2f),pale=Rgb(1,.92f,.65f),dust=Rgb(.5f,.42f,.28f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,run=.4f;
        c.Beats(formed:born+.3f,act:hit-.5f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var mouth=SpMouth(c);var self=W(c.Source-c.Centre);
        var dir=W(c.Facing.Normalized());var side=new Vector3(-dir.Y,dir.X,0);
        HcLamp(f.Hub("Bellow lamp",mouth),c,spirit,6,2.6f,last-.6f,last+.2f);
        for(int i=0;i<3;i++){
            var bellow=f.Add($"Bellow {i}",Shape.Torus,mouth,.3f,.3f,i==2?pale:spirit,Surface.Plain,Aim(dir)+new Vector3(90,0,0),.8f);bellow.Thickness=.05f;bellow.Segments=26;Brief(bellow,last-.6f+.14f*i,.4f);bellow.GrowTo=5;bellow.Lavish=i!=2;
            var thud=f.Floor($"Thud {i}",self+SZ*.1f,2.2f,spirit,Surface.Wave,.7f);Brief(thud,last-.58f+.14f*i,.5f,.3f);thud.GrowTo=3+i;thud.Lavish=i<2;
        }
        for(int n=0;n<c.Marks.Length;n++){
            int m=c.Marks[n],lane=n;var foot=HcFoot(c,m);float big=.85f+.2f*((n*3)%3)/2f;
            float at=last-.05f*(c.Marks.Length-1-n),go=at-run*.62f,end=go+run+.1f;
            var from=foot-dir*(c.Spread+2.6f)+side*(.5f*(n%2*2-1));var past=foot+dir*2.2f;
            Vector3 Where(float t)=>from.Lerp(past,Math.Clamp(t/run,0,1))+SZ*(.75f*big+.14f*MathF.Abs(MathF.Sin(t*26+lane)));
            var beast=HcTour(f,$"Kodo {m}",Where,go,end,dir);
            beast.Sizes.AddRange([(0,.3f*big),(.08f,big),(run,big),(run+.1f,.3f*big)]);
            HcLamp(beast,c,spirit,4.5f,2.4f,.03f,run);
            var o=Where(0);
            Piece Kd(Piece p)=>HcSpan(On(p,beast),go,end,.1f);
            var body=Kd(f.Ovoid($"Body {m}",o,dir,1,1.5f,spirit,Surface.Plasma,.6f));body.UvScroll=new(0,-1.5f);if(n==0)body.Sparks=(pale,36,1.3f,1.1f);
            Kd(f.Ovoid($"Hump {m}",o-dir*.2f+SZ*.36f,dir,.7f,.8f,spirit,Surface.Plasma,.6f));
            Kd(f.Ovoid($"Head {m}",o+dir*.82f-SZ*.12f,dir,.62f,.66f,spirit,Surface.Plasma,.7f));
            Kd(f.Limb($"Nose horn {m}",o+dir*1.05f+SZ*.02f,o+dir*1.4f+SZ*.42f,.2f,hornc,Surface.Ivory,kind:Shape.Cone));
            Kd(f.Limb($"Brow horn {m}",o+dir*.8f+SZ*.14f,o+dir*.95f+SZ*.44f,.13f,hornc,Surface.Ivory,kind:Shape.Cone)).Lavish=true;
            for(int i=0;i<2;i++)Kd(f.Ovoid($"Plate {m}/{i}",o-dir*(.05f+.45f*i)+SZ*(.56f-.06f*i),(SZ+dir*.3f).Normalized(),.7f-.1f*i,.12f,platec,Surface.Bronze)).Lavish=i==1;
            for(int k=-1;k<=1;k+=2)for(int e=0;e<2;e++){
                var hip=o+dir*(e==0?.42f:-.42f)+side*(k*.3f)-SZ*.3f;
                var leg=On(f.Hub($"Leg {m}/{k}/{e}",hip),beast);leg.StartAt=go;leg.Hinge=side;
                for(int j=0;j<=8;j++)leg.Turn.Add((j*.06f,(j+e+(k>0?1:0))%2==0?30:-30));
                HcSpan(On(f.Limb($"Leg bone {m}/{k}/{e}",hip,hip-SZ*.42f,.24f,spirit,Surface.Plasma,.7f),leg),go,end,.1f).Lavish=k>0&&e==1;
            }
            HcWake(f,$"Stampede {m}",u=>Where(u*run)-SZ*.5f,go,run,5,1.2f,pale,dust);
            for(int i=0;i<3;i++){
                float u=.2f+.3f*i;var print=from.Lerp(past,u);print.Z=.1f;
                var hoof=f.Floor($"Hoofprint {m}/{i}",print,.8f,spirit,Surface.Corona,.7f);Brief(hoof,go+run*u,.6f,.6f);hoof.Lavish=i!=1;
            }
            HcBurst(c,Places[m]+Vector3.Up*.6f,born+at,3,10);
            Brief(f.Light($"Run through {m}",foot+SZ*.8f,2.4f,Colors.White.Lerp(spirit,.4f),Surface.Starburst,.9f),at-.02f,.24f,.3f);
            for(int i=0;i<3;i++){var kick=f.Light($"Raised dust {m}/{i}",foot+SpScatter(i+n,.6f)+SZ*.3f,1.2f,dust,Surface.Smoke,.5f);Brief(kick,at+.03f*i,.65f,.5f);kick.Travel=dir*.6f+SZ*.5f;kick.GrowTo=1.9f;kick.Blend=Blend.Alpha;kick.Lavish=i==1;}
            var stout=f.Light($"Stout {m}",foot+SZ*1,1.8f,spirit,Surface.Corona,.55f);Brief(stout,at+.12f,.6f,.6f);stout.Travel=SZ*.6f;stout.Sparks=(pale,30,.9f,1.1f);
            Brief(f.Floor($"Herd ground {m}",foot+SZ*.1f,2.2f,spirit,Surface.Sundial,.7f),at,.8f,.3f).SpinDegreesPerSecond=60;
        }
        f.Lasts(last+1.05f);
        return born+last-.6f;
    }
}
