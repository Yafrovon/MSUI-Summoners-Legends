using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17. This file: the Troll Magi's skull, the Riverpaw Gnoll's
// jaws, the Forest Bear's growl, the Storm Harpy's foot, feather and cages, and the Feral Worgen's stalker and eclipse.
public partial class Valley
{
    static Sculptor[] HandCasts02Table()=>[
        new("shelf:hand:kind:2:1:Blight","bubbling skull",(v,c)=>v.F2HcBlight(c),.08f),
        new("shelf:hand:kind:3:1:Roar","snapping jaws of sound",(v,c)=>v.F3HcWarYip(c),0),
        new("kind:7:1:Roar","golden breath and pawprints",(v,c)=>v.F7HcDeepGrowl(c),0),
        new("kind:10:1:Drain","taloned foot",(v,c)=>v.F10HcWindTheft(c),.08f),
        new("shelf:hand:kind:10:1:Gust","great feather",(v,c)=>v.F10HcGust(c),.1f),
        new("shelf:hand:kind:10:2:Prison","cages of sound",(v,c)=>v.F10HcSirenShriek(c),.14f),
        new("kind:12:1:Drain","stalking eyes",(v,c)=>v.F12HcManhunter(c),.1f),
        new("shelf:hand:kind:12:1:Howl","eclipse",(v,c)=>v.F12HcEclipseHowl(c),0)];

    // ── Troll Magi · Blight · bubbling skull ─────────────────────────────────
    // A tusked skull of bubbling venom swells at the witch doctor's hand, its
    // eyes lit green. It drifts out over the enemy, drops its jaw and pours a
    // stream of bubbles onto every foe, and a small skull bobs up over each
    // one they burst on.
    float F2HcBlight(Casting c)
    {
        Color bone=Rgb(.66f,.56f,.74f),venom=Rgb(.62f,.25f,.88f),sick=Rgb(.5f,.9f,.3f),pit=Rgb(.1f,.04f,.16f),haze=Rgb(.28f,.1f,.38f),ivory=Rgb(.62f,.6f,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,go=last-.62f,fly=.28f,gape=last-.3f,gone=last+.25f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        // It looks half toward the camera so that its face is seen.
        var face=(ahead*.55f+cam*.85f).Normalized();var wide=HcAcross(face);
        var over=SZ*2.2f-ahead*.9f;var course=HcLob(hand,over,.5f);
        HcCharge(f,c,hand,venom,sick,go);
        var skull=HcRide(f,"Skull",course,0,go,fly);
        skull.Sizes.AddRange([(0,.15f),(.28f,1),(go,1.15f),(gape,1.5f),(last,1.5f),(gone,.2f)]);
        HcLamp(skull,c,venom,6,3,.1f,gone);
        Piece K(Piece p,float from=0)=>HcSpan(On(p,skull),from,gone,.08f);
        K(f.Ovoid("Cranium",hand+SZ*.2f-face*.05f,face,1,1.2f,bone,Surface.Ivory));
        K(f.Ovoid("Brow",hand+face*.4f+SZ*.22f,wide,.34f,.95f,bone*.85f,Surface.Ivory),.04f);
        K(f.Ovoid("Cheeks",hand+face*.34f-SZ*.12f,wide,.4f,.8f,bone,Surface.Ivory),.06f);
        K(f.Limb("Nose",hand+face*.58f-SZ*.02f,hand+face*.52f-SZ*.16f,.14f,pit,Surface.Runestone,kind:Shape.Cone),.08f);
        for(int k=-1;k<=1;k+=2){
            K(f.Ovoid($"Socket {k}",hand+face*.5f+wide*(k*.22f)+SZ*.1f,face,.3f,.22f,pit,Surface.Runestone),.08f);
            var ember=K(f.Light($"Ember {k}",hand+face*.58f+wide*(k*.22f)+SZ*.1f,.36f,sick,Surface.Corona,.95f),.12f);ember.FlashEvery=.16f;ember.FlashOn=.12f;
            K(f.Limb($"Tusk {k}",hand+face*.3f+wide*(k*.36f)-SZ*.32f,hand+face*.62f+wide*(k*.62f)+SZ*.32f,.2f,ivory,Surface.Ivory,kind:Shape.Cone),.1f);
        }
        for(int i=-2;i<=2;i++)K(f.Limb($"Tooth {i}",hand+face*.46f+wide*(i*.12f)-SZ*.24f,hand+face*.48f+wide*(i*.12f)-SZ*.44f,.11f,bone,Surface.Ivory,kind:Shape.Cone),.1f);
        var jaw=On(f.Hub("Jaw",hand-face*.1f-SZ*.3f),skull);
        jaw.Hinge=-wide;jaw.Turn.AddRange([(0,4),(gape-.06f,4),(gape+.06f,36),(last+.1f,30)]);
        HcSpan(On(f.Ovoid("Jawbone",hand+face*.26f-SZ*.5f,face,.6f,.8f,bone*.9f,Surface.Ivory),jaw),.08f,gone,.08f);
        for(int i=-2;i<=2;i++)HcSpan(On(f.Limb($"Low tooth {i}",hand+face*.48f+wide*(i*.12f)-SZ*.46f,hand+face*.5f+wide*(i*.12f)-SZ*.28f,.1f,bone,Surface.Ivory,kind:Shape.Cone),jaw),.1f,gone,.08f);
        // It never stops bubbling.
        for(int i=0;i<6;i++){
            float big=.2f+.06f*(i%3);
            var bub=On(f.Ovoid($"Bubble {i}",hand+SZ*.7f+SpScatter(i,.3f),SZ,big,big,i%2==0?venom:sick,Surface.Plasma,.5f),skull);
            Brief(bub,.2f+.11f*i,.4f,.3f);bub.Travel=SZ*.7f;bub.Lavish=i%2==1;
        }
        HcWake(f,"Fume",course,go,fly,6,1.1f,venom,haze);
        // The pour.
        var spout=over+face*.6f-SZ*.6f;
        Brief(f.Light("Retch",spout,3.2f,Colors.White.Lerp(sick,.5f),Surface.Starburst,.85f),gape,.26f,.3f);
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);var pour=HcLob(spout,chest,.5f);
            for(int i=0;i<4;i++){
                float big=.52f-.08f*i,start=gape+.03f*i;
                var glob=f.Ovoid($"Pour {m}/{i}",spout,SZ,big,big,i%2==0?venom:sick,Surface.Plasma,.6f);
                for(int j=0;j<=8;j++)glob.Path.Add(pour(j/8f)+SpScatter(i+n,.18f)*(j/8f));
                glob.Duration=.24f;HcSpan(glob,start,start+.24f,.03f);glob.Lavish=i%2==1;
            }
            HcWake(f,$"Pour fume {m}",pour,gape,.27f,3,.7f,sick,haze);
            HcBurst(c,HcWorld(m),born+last,4,14);
            Brief(f.Light($"Pop {m}",chest,2.4f,Colors.White.Lerp(venom,.4f),Surface.Starburst,.9f),last-.03f,.24f,.3f);
            // The sign that it took: a little skull that bobs up over the head.
            var top=HcCrown(c,m)+SZ*.4f;
            var sign=f.Hub($"Sign {m}",top);sign.StartAt=last;sign.Path.AddRange([top-SZ*.6f,top,top+SZ*.12f,top]);sign.PathAt.AddRange([0,.14f,.45f,.75f]);
            HcSpan(On(f.Ovoid($"Sign skull {m}",top,SZ,.46f,.5f,bone,Surface.Ivory),sign),last,last+.8f,.2f);
            HcSpan(On(f.Ovoid($"Sign jaw {m}",top-SZ*.24f+cam*.04f,SZ,.3f,.22f,bone*.85f,Surface.Ivory),sign),last,last+.8f,.2f);
            for(int k=-1;k<=1;k+=2)HcSpan(On(f.Ovoid($"Sign eye {m}/{k}",top+cam*.2f+HcAcross(cam)*(k*.1f)+SZ*.03f,cam,.13f,.1f,pit,Surface.Runestone),sign),last,last+.8f,.2f);
            for(int i=0;i<3;i++){
                var drip=f.Ovoid($"Drip {m}/{i}",chest+SpScatter(i,.3f),SZ,.14f,.3f,sick,Surface.Mint);
                drip.Travel=-SZ*(SpEyes(m)*.6f);Brief(drip,last+.05f+.1f*i,.4f);drip.Lavish=i==1;
            }
            Brief(f.Floor($"Slick {m}",foot+SZ*.1f,2.3f,venom,Surface.Accretion,.75f),last,.85f,.3f).SpinDegreesPerSecond=50;
            for(int i=0;i<3;i++){
                var pop=f.Ovoid($"Slick bubble {m}/{i}",foot+SpScatter(i+n,.6f)+SZ*.1f,SZ,.24f,.24f,venom,Surface.Plasma,.5f);
                Brief(pop,last+.1f+.12f*i,.35f,.3f);pop.Travel=SZ*.5f;pop.Lavish=i!=0;
            }
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Riverpaw Gnoll · War Yip · snapping jaws of sound ────────────────────
    // Each yip leaves the gnoll's muzzle as a pair of fanged jaws. They snap
    // their way through the air to an ally, come down on its head and bite
    // shut, and red hackles stand up from the ground around it.
    float F3HcWarYip(Casting c)
    {
        Color fang=Rgb(.64f,.6f,.5f),gum=Rgb(.78f,.22f,.16f),gold=Rgb(1,.72f,.28f),dust=Rgb(.45f,.3f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born;
        c.Beats(formed:born+.3f,act:hit-.4f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var mouth=SpMouth(c);var self=W(c.Source-c.Centre);
        HcLamp(f.Hub("Throat",mouth),c,gold,4.5f,2.4f,last-.62f,last+.3f);
        var rune=f.Floor("War ground",self+SZ*.1f,2.6f,gum,Surface.Sundial,.7f);rune.FadeIn=.15f;rune.SpinDegreesPerSecond=-90;SpUntil(rune,last+.4f,.3f);
        for(int n=0;n<c.Marks.Length;n++){
            int m=c.Marks[n];var crown=HcCrown(c,m)+SZ*.3f;var foot=HcFoot(c,m);
            float fly=.3f,land=last-.07f*(c.Marks.Length-1-n),go=land-fly,s0=go-.08f,end=land+.6f;
            var course=HcLob(mouth,crown,1.3f);
            var bark=f.Add($"Bark {n}",Shape.Torus,mouth,.22f,.22f,gold,Surface.Plain,Aim(ahead)+new Vector3(90,0,0),.85f);
            bark.Thickness=.07f;bark.Segments=20;Brief(bark,go,.3f);bark.GrowTo=4;bark.Travel=ahead*.8f+SZ*.5f;
            Brief(f.Light($"Yip {n}",mouth,1.6f,Colors.White.Lerp(gold,.4f),Surface.Starburst,.9f),go-.02f,.2f,.3f);
            var jaws=HcRide(f,$"Jaws {n}",course,s0,go,fly,ahead);
            jaws.Sizes.AddRange([(0,.2f),(.08f,1),(fly+.08f,1.25f),(fly+.2f,1.1f),(fly+.68f,.9f)]);
            HcLamp(jaws,c,gold,3.6f,2,.02f,fly+.6f);
            // Two halves on one hinge: a gum, eight teeth and two long canines each. They open and shut as they go.
            for(int k=-1;k<=1;k+=2){
                var half=On(f.Hub($"Half {n}/{k}",mouth-ahead*.1f),jaws);
                half.Hinge=left;half.Turn.AddRange([(0,-k*30),(.08f+fly*.3f,-k*4),(.08f+fly*.55f,-k*36),(.08f+fly*.9f,-k*40),(.08f+fly+.04f,0),(fly+.7f,0)]);
                Piece J(Piece p)=>HcSpan(On(p,half),s0,end,.15f);
                J(f.Ovoid($"Gum {n}/{k}",mouth+ahead*.42f+SZ*(k*.16f),ahead,.36f,1.15f,gum,Surface.Mint));
                for(int i=0;i<5;i++)for(int e=-1;e<=1;e+=2){
                    var root=mouth+ahead*(.05f+.2f*i)+left*(e*.14f)+SZ*(k*.1f);
                    J(f.Limb($"Fang {n}/{k}/{i}/{e}",root,root-SZ*(k*(i==4?.4f:.2f)),i==4?.16f:.12f,fang,Surface.Ivory,kind:Shape.Cone)).Lavish=e>0&&i%2==1;
                }
            }
            HcWake(f,$"Yip wake {n}",course,go,fly,4,.7f,gold,dust);
            HcBurst(c,HcWorld(m,1),born+land,3,8);
            Brief(f.Light($"Bite {n}",crown,2.2f,Colors.White.Lerp(gold,.4f),Surface.Starburst,.9f),land-.02f,.24f,.3f);
            var snap=f.Add($"Snap ring {n}",Shape.Torus,crown,.4f,.4f,gold,Surface.Plain,default,.85f);snap.Thickness=.06f;snap.Segments=24;Brief(snap,land,.34f);snap.GrowTo=3.4f;
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+n;var root=foot+new Vector3(.75f*MathF.Cos(a),.75f*MathF.Sin(a),0);
                var hackle=f.Limb($"Hackle {n}/{i}",root,root+SZ*(.55f+.25f*(i%2))+new Vector3(.22f*MathF.Cos(a),.22f*MathF.Sin(a),0),.18f,i%2==0?gum:gold,Surface.Mint,kind:Shape.Cone);
                HcGrow(hackle,land+.02f*i,.1f,land+.6f,.2f);hackle.Lavish=i%2==1;
            }
            Brief(f.Floor($"Paint {n}",foot+SZ*.1f,2.2f,gum,Surface.Fracture,.8f),land,.8f,.4f);
        }
        f.Lasts(last+1.05f);
        return born+last-.4f;
    }

    // ── Forest Bear · Deep Growl · golden breath and pawprints ───────────────
    // The bear's growl rolls out of its muzzle as a plume of gold breath. Three
    // bristling rings of fur run out from it across the party, and a great
    // golden paw stamps down beside each ally and leaves its print.
    float F7HcDeepGrowl(Casting c)
    {
        Color gold=Rgb(1,.78f,.3f),honey=Rgb(.95f,.6f,.15f),fur=Rgb(.5f,.33f,.18f),pad=Rgb(.2f,.13f,.08f),dust=Rgb(.4f,.3f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born;
        c.Beats(formed:born+.34f,act:hit-.5f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var mouth=SpMouth(c);var self=W(c.Source-c.Centre);var heart=self+SZ*.9f;
        float[] beats=[last-.5f,last-.25f,last];
        var up=(ahead*.7f+SZ*.7f).Normalized();
        for(int i=0;i<5;i++){
            var roll=f.Ovoid($"Breath {i}",mouth+up*(.3f+.42f*i),up,.5f+.22f*i,.6f+.16f*i,i%2==0?gold:honey,Surface.Plasma,.6f);
            HcGrow(roll,last-.62f+.05f*i,.14f,last+.35f,.3f,.1f);roll.UvScroll=new(0,1.5f);roll.Lavish=i%2==1;
            if(i==2)roll.Sparks=(gold,36,1.2f,1.1f);
        }
        HcLamp(f.Hub("Throat",mouth),c,gold,6,3,last-.62f,last+.35f);
        for(int b=0;b<3;b++){
            var ring=f.Add($"Growl {b}",Shape.Torus,heart,.6f,.6f,b==2?gold:honey,Surface.Plain,default,.8f);
            ring.Thickness=.022f;ring.Segments=40;ring.Alpha=.5f;Brief(ring,beats[b],.5f);ring.GrowTo=(c.Spread+2)/.6f;
            for(int i=0;i<10;i++){
                float a=i*MathF.Tau/10+b*.3f;var dir=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var tuft=f.Limb($"Tuft {b}/{i}",heart+dir*.5f,heart+dir*1.3f+SZ*.2f,.4f,i%2==0?fur:honey,Surface.Bark,kind:Shape.Cone);
                tuft.Travel=dir*(c.Spread+1.2f);Brief(tuft,beats[b],.45f,.4f);tuft.Lavish=i%2==1||b<2;
            }
            var shake=f.Floor($"Rumble {b}",self+SZ*.1f,2.4f,honey,Surface.Wave,.7f);Brief(shake,beats[b]+.02f,.5f,.3f);shake.GrowTo=3.5f+b;shake.Lavish=b<2;
        }
        // The paw comes down beside the ally, on the camera's side of it, where its print can be seen.
        var cam=HcCam(c);
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m)+cam*1.3f;float land=last-.1f+.04f*n,end=land+.8f;
            var paw=f.Hub($"Paw {m}",foot+SZ*.08f);paw.StartAt=land-.12f;
            paw.Path.AddRange([foot+SZ*1.9f,foot+SZ*.08f,foot+SZ*.08f]);paw.PathAt.AddRange([0,.12f,.9f]);paw.Sizes.AddRange([(0,1.7f),(.12f,1.55f),(.2f,1.7f),(.9f,1.6f)]);
            Piece P(Piece p)=>HcSpan(On(p,paw),land-.12f,end,.25f);
            P(f.Ovoid($"Pad {m}",foot+SZ*.08f-ahead*.2f,SZ,1.05f,.2f,gold,Surface.Bronze));
            for(int i=0;i<4;i++){
                float y=(i-1.5f)*.34f,x=.48f-.1f*Math.Abs(i-1.5f);
                P(f.Ovoid($"Toe {m}/{i}",foot+SZ*.08f+ahead*x+left*y,SZ,.34f,.18f,gold,Surface.Bronze));
                P(f.Limb($"Claw {m}/{i}",foot+SZ*.1f+ahead*(x+.14f)+left*y,foot+SZ*.06f+ahead*(x+.55f)+left*(y*1.2f),.14f,pad,Surface.Runestone,kind:Shape.Cone)).Lavish=i%2==1;
            }
            HcBurst(c,Places[m]+Vector3.Up*.2f,born+land,3,14);
            Brief(f.Light($"Stamp {m}",foot+SZ*.3f,2.6f,Colors.White.Lerp(gold,.4f),Surface.Starburst,.85f),land-.02f,.24f,.3f);
            var ringed=f.Floor($"Stamp ring {m}",foot+SZ*.11f,1.4f,gold,Surface.Wave,.85f);Brief(ringed,land,.45f,.4f);ringed.GrowTo=2.6f;
            for(int i=0;i<4;i++){
                var puff=f.Light($"Stamp dust {m}/{i}",foot+SpScatter(i+n,.7f)+SZ*.2f,1,dust,Surface.Smoke,.5f);
                Brief(puff,land+.02f*i,.6f,.5f);puff.Travel=SpScatter(i+n,.5f)+SZ*.4f;puff.GrowTo=1.8f;puff.Blend=Blend.Alpha;puff.Lavish=i%2==1;
            }
            var warm=f.Light($"Heartened {m}",HcFoot(c,m)+SZ*1,1.8f,gold,Surface.Corona,.55f);Brief(warm,land+.1f,.7f,.6f);warm.Travel=SZ*.6f;warm.Sparks=(gold,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+last-.5f;
    }

    // ── Storm Harpy · Wind Theft · taloned foot ──────────────────────────────
    // A great scaled foot with three hooked talons and a hind claw forms over
    // the harpy, stoops on the target and closes on the small whirlwind that
    // turns at its chest. It tears the whirlwind out and carries it home.
    float F10HcWindTheft(Casting c)
    {
        Color scale=Rgb(.88f,.66f,.2f),talon=Rgb(.13f,.11f,.1f),wind=Rgb(.3f,.86f,.8f),pale=Rgb(.8f,1,.96f),plume=Rgb(.2f,.55f,.6f),haze=Rgb(.1f,.3f,.34f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,dive=.26f,go=last-dive,lift=last+.1f,home=last+.55f,gone=home+.15f;
        c.Beats(formed:born+.3f,act:hit-dive,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var perch=hand+SZ*1.4f-ahead*.2f;var grip=chest+SZ*.55f;
        var stoop=HcLob(perch,grip,1.3f);var climb=HcLob(grip,perch,1);
        Vector3 Where(float t)=>t<go?perch:t<last?stoop((t-go)/dive):t<lift?grip:climb(Math.Min(1,(t-lift)/(home-lift)));
        HcCharge(f,c,hand,wind,pale,go);
        var claw=HcTour(f,"Foot",Where,0,gone);
        claw.Sizes.AddRange([(0,.2f),(.25f,1.2f),(last,1.5f),(home,1.1f),(gone,.3f)]);
        HcLamp(claw,c,wind,5.5f,3,.1f,gone);
        Piece C(Piece p,float from=0)=>HcSpan(On(p,claw),from,gone,.08f);
        C(f.Limb("Shank",perch+SZ*.95f-ahead*.5f,perch,.32f,scale,Surface.Bronze));
        C(f.Ovoid("Ankle",perch,SZ,.46f,.46f,scale,Surface.Bronze));
        for(int i=0;i<2;i++){var band=C(f.Add($"Scale band {i}",Shape.Torus,perch+(SZ*.95f-ahead*.5f)*(.3f+.3f*i),.18f,.18f,scale*.7f,Surface.Bronze,Aim(SZ*.95f-ahead*.5f)+new Vector3(90,0,0)),.05f);band.Thickness=.06f;}
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4;var cuffAt=perch+SZ*.95f-ahead*.5f;
            C(f.Ovoid($"Cuff {i}",cuffAt+new Vector3(.16f*MathF.Cos(a),.16f*MathF.Sin(a),-.1f),SZ,.3f,.6f,plume,Surface.Mint),.04f*i).Lavish=i%2==1;
        }
        // Three toes forward and one back. Each is a knuckle and a hooked talon on its own hinge; they clutch at the grab.
        for(int i=-1;i<=2;i++){
            bool hind=i==2;var way=hind?-ahead:(ahead+left*(i*.55f)).Normalized();
            var toe=On(f.Hub($"Toe {i}",perch),claw);
            toe.Hinge=new Vector3(-way.Y,way.X,0);toe.Turn.AddRange([(0,-22),(last-.04f,-22),(last+.04f,38),(home,34)]);
            var knuckle=perch+way*(hind?.42f:.62f)-SZ*.1f;
            HcSpan(On(f.Limb($"Toe bone {i}",perch,knuckle,.22f,scale,Surface.Bronze),toe),.06f,gone,.08f);
            HcSpan(On(f.Ovoid($"Knuckle {i}",knuckle,SZ,.24f,.24f,scale,Surface.Bronze),toe),.08f,gone,.08f);
            HcSpan(On(f.Limb($"Talon {i}",knuckle,knuckle+way*.26f-SZ*.55f,.22f,talon,Surface.Runestone,kind:Shape.Cone),toe),.1f,gone,.08f);
        }
        // The whirlwind it came for: four hoops wider toward the top round a pale core, turning at the foe's chest.
        Vector3 Prize(float t)=>(t+last-.14f<lift?chest:Where(t+last-.14f)-SZ*.6f);
        var twist=HcTour(f,"Whirlwind",Prize,last-.14f,gone);
        twist.Sizes.AddRange([(0,.2f),(.12f,1),(home-last+.14f,.9f),(gone-last+.14f,.1f)]);
        for(int i=0;i<4;i++){
            var hoop=On(f.Add($"Hoop {i}",Shape.Torus,chest+SZ*(-.3f+.2f*i),.2f+.13f*i,.2f+.13f*i,i%2==0?wind:pale,Surface.Mint,new(8*i,6,0)),twist);
            hoop.Thickness=.05f;hoop.Segments=22;hoop.SpinDegreesPerSecond=420-60*i;HcSpan(hoop,last-.14f,gone,.08f);
        }
        var core=HcSpan(On(f.Limb("Core",chest+SZ*.4f,chest-SZ*.45f,.5f,pale,Surface.Plasma,.6f,Shape.Cone),twist),last-.14f,gone,.08f);core.UvScroll=new(2,0);core.Sparks=(pale,36,1.3f,1.1f);
        HcWake(f,"Stoop",stoop,go,dive,5,1,pale,haze);
        HcWake(f,"Climb",climb,lift,home-lift,6,1,wind,haze);
        HcBurst(c,HcWorld(m),born+last,5,18);
        Brief(f.Light("Strike",chest,3,Colors.White.Lerp(wind,.35f),Surface.Starburst,.95f),last-.02f,.24f,.3f);
        var shock=f.Add("Strike ring",Shape.Torus,chest,.4f,.4f,pale,Surface.Plain,default,.85f);shock.Thickness=.06f;shock.Segments=24;Brief(shock,last,.34f);shock.GrowTo=3.6f;
        // Feathers shaken loose from the cuff.
        for(int i=0;i<4;i++){
            var from=grip+SpScatter(i,.4f)+SZ*.6f;var to=foot+SpScatter(i+3,1.1f)+SZ*.1f;
            var quill=f.Limb($"Feather {i}",from,from+SZ*.5f+left*.12f,.2f,i%2==0?plume:wind,Surface.Mint,kind:Shape.Cone);
            Arc(quill,from,to,.3f,6);Brief(quill,last+.03f*i,.6f);quill.SwingDegrees=220;quill.Lavish=i%2==1;
        }
        Brief(f.Floor("Robbed",foot+SZ*.1f,2.3f,wind,Surface.Accretion,.75f),last,.8f,.3f).SpinDegreesPerSecond=-200;
        Brief(f.Light("Home",perch,2.6f,Colors.White.Lerp(wind,.4f),Surface.Starburst,.85f),home-.02f,.26f,.3f);
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Storm Harpy · Gust · great feather ───────────────────────────────────
    // One feather as long as the enemy line grows out of a point in the air
    // before the harpy, a quill with banded barbs down both sides. It sweeps
    // across the line like a fan, drives a front of wind before it and leaves
    // a small feather standing in the ground by every foe.
    float F10HcGust(Casting c)
    {
        Color vane=Rgb(.25f,.82f,.78f),tip=Rgb(.85f,1,.95f),quill=Rgb(.62f,.6f,.52f),dark=Rgb(.08f,.36f,.42f),dust=Rgb(.4f,.36f,.25f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,s0=last-.16f,s1=last+.14f,gone=last+.34f;
        c.Beats(formed:born+.34f,act:hit-.16f,settle:hit+.14f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        float back=c.Spread+1.3f,length=back+c.Spread*.6f+.8f;
        var pivot=-ahead*back+SZ*1.15f;
        HcCharge(f,c,hand,vane,tip,s0);
        var toss=f.Light("Toss",hand,.7f,tip,Surface.Spark,.95f);toss.Path.AddRange([hand,pivot]);Brief(toss,.06f,.14f);
        var fan=f.Hub("Feather",pivot);
        fan.Hinge=SZ;fan.Turn.AddRange([(0,-52),(s0,-52),(s1,52),(gone,60)]);
        fan.Sizes.AddRange([(0,.1f),(.14f,.1f),(.36f,1),(gone,1.05f)]);
        Piece F(Piece p,float from)=>HcSpan(On(p,fan),from,gone,.12f);
        // The quill in three lengths that bend a little, and nine pairs of barbs, banded dark and pale at the tip.
        Vector3 Spine(float u)=>pivot+ahead*(length*u)+left*(.35f*MathF.Sin(u*MathF.PI))+SZ*(.25f*u);
        for(int i=0;i<3;i++)F(f.Limb($"Quill {i}",Spine(i/3f),Spine((i+1)/3f),.16f-.03f*i,quill,Surface.Ivory),.14f+.04f*i);
        // The vane is flat: eleven thin blades that overlap down the quill, widest past the middle, banded dark and
        // pale at the tip. (Round barbs down both sides read as a centipede.)
        for(int j=0;j<11;j++){
            float u=.16f+.08f*j,wide=2.1f*MathF.Pow(MathF.Sin(MathF.PI*(.12f+.8f*(j/10f))),.7f);
            F(f.Ovoid($"Vane {j}",Spine(u)+SZ*(.02f*(j%2)),SZ,wide,.09f,j>=9?tip:j%4==3?dark:vane,Surface.Mint),.18f+.02f*j);
        }
        for(int j=0;j<4;j++){
            float u=.3f+.17f*j;
            for(int k=-1;k<=1;k+=2)F(f.Limb($"Split {j}/{k}",Spine(u)+SZ*.07f,Spine(u+.08f)+left*(k*.85f)+SZ*.07f,.05f,dark,Surface.Runestone),.3f).Lavish=k>0;
        }
        var end=On(f.Hub("Feather tip",Spine(.85f)),fan);HcLamp(end,c,vane,6,3.2f,.2f,gone);
        var gleam=F(f.Light("Gleam",Spine(.85f),1.6f,tip,Surface.Corona,.5f),.3f);gleam.Sparks=(tip,36,1.5f,1.1f);
        // The front it drives: the swept arc of the tip, in the air and on the grass.
        Vector3 Swept(float u){float a=Mathf.DegToRad(-52+104*u);return pivot+(ahead*MathF.Cos(a)+left*MathF.Sin(a))*(length*.8f);}
        HcWake(f,"Front",Swept,s0,s1-s0,8,1.4f,tip,dust);
        for(int i=0;i<6;i++){
            float u=(i+.5f)/6;var at=Swept(u);var push=(at-pivot).Normalized();
            var gale=f.Streak($"Gale {i}",at-push*.6f+SZ*(.1f*i-.3f),at+push*2.2f+SZ*(.1f*i-.3f),.5f,i%2==0?tip:vane,.6f,Surface.Slipstream);
            Brief(gale,s0+(s1-s0)*u,.35f,.4f);gale.Lavish=i%2==1;
            var down=f.Ovoid($"Down {i}",at,push,.16f,.5f,i%2==0?vane:tip,Surface.Mint);
            Arc(down,at,at+push*1.6f-SZ*1.1f+SpScatter(i,.4f),.5f,6);Brief(down,s0+(s1-s0)*u,.6f);down.SwingDegrees=300;down.Lavish=i%2==0;
        }
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);
            HcBurst(c,HcWorld(m),born+last,4,12);
            Brief(f.Light($"Buffet {m}",chest,2.4f,Colors.White.Lerp(vane,.35f),Surface.Starburst,.9f),last-.02f,.24f,.3f);
            for(int i=0;i<3;i++){
                var blown=f.Streak($"Blown {m}/{i}",chest-ahead*.3f+SZ*(.4f*(i-1)),chest+ahead*2+SZ*(.4f*(i-1)),.4f,tip,.6f,Surface.Slipstream);
                Brief(blown,last+.03f*i,.35f,.4f);blown.Lavish=i!=1;
            }
            for(int i=0;i<3;i++){
                var puff=f.Light($"Kicked up {m}/{i}",foot+SpScatter(i+n,.4f)+SZ*.3f,1.1f,dust,Surface.Smoke,.5f);
                Brief(puff,last+.03f*i,.6f,.5f);puff.Travel=ahead*1.2f+SZ*.4f;puff.GrowTo=1.8f;puff.Blend=Blend.Alpha;puff.Lavish=i==1;
            }
            // A feather left standing in the ground, still shaking.
            var stuck=f.Hub($"Stuck {m}",foot+ahead*.7f+left*.3f);stuck.StartAt=last+.05f;stuck.Hinge=left;stuck.Turn.AddRange([(0,-30),(.08f,14),(.16f,-8),(.26f,4),(.4f,0)]);
            HcSprout(HcSpan(On(f.Limb($"Stuck quill {m}",foot+ahead*.7f+left*.3f,foot+ahead*.5f+left*.3f+SZ*1,.07f,quill,Surface.Ivory),stuck),last+.05f,last+.85f,.2f),last+.05f,.08f);
            HcSpan(On(f.Ovoid($"Stuck vane {m}",foot+ahead*.56f+left*.3f+SZ*.68f,(SZ-ahead*.2f).Normalized(),.3f,.7f,vane,Surface.Mint),stuck),last+.07f,last+.85f,.2f);
        }
        f.Lasts(last+1.05f);
        return born+s0;
    }

    // ── Storm Harpy · Siren Shriek · cages of sound ──────────────────────────
    // The shriek stands in the air as a horn of toothed rings strung from the
    // harpy's mouth toward the enemy, shaking at each scream. Then the rings
    // leave the horn, drop over the foes and stack into a cage round each
    // one, barred and capped.
    float F10HcSirenShriek(Casting c)
    {
        Color pale=Rgb(.66f,.62f,.72f),shriek=Rgb(.78f,.5f,1),hot=Rgb(1,.86f,.96f),dark=Rgb(.22f,.1f,.32f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),last=hit-born,leave=last-.4f,held=last+.9f;
        c.Beats(formed:born+.5f,act:hit-.4f,settle:hit+.15f,end:hit+1.1f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var mouth=SpMouth(c);var aim=SZ*1.3f-ahead*.6f;
        int foes=c.Marks.Length,per=foes>=3?2:foes==2?3:5,total=per*foes;
        float[] screams=[.3f,.5f,leave-.06f];
        HcCharge(f,c,hand,shriek,hot,leave);
        HcLamp(f.Hub("Throat",mouth),c,shriek,5,2.6f,.1f,leave+.1f);
        HcLamp(f.Hub("Bell",mouth.Lerp(aim,.6f)),c,shriek,7,2.6f,.2f,last);
        for(int j=0;j<total;j++){
            int m=c.Marks[j%foes],level=j/foes;var foot=HcFoot(c,m);
            float u=(j+1f)/(total+1),horn=.3f+1*u,appear=.08f+.3f*u,arrive=last-.05f*(per-1-level),cage=.8f;
            var at=mouth.Lerp(aim,u*.85f);var dest=foot+SZ*(.45f+(SpEyes(m)+.1f)*level/Math.Max(1,per-1));
            var ring=f.Hub($"Ring {j}",at);ring.StartAt=appear;
            ring.Path.AddRange([at,at,dest,dest]);ring.PathAt.AddRange([0,leave+.02f*j-appear,arrive-appear,held-appear]);
            // Upright on the horn, flat over the foe.
            ring.Hinge=left;ring.Turn.AddRange([(0,90),(leave-appear,90),(arrive-appear,0),(held-appear,0)]);
            float thin=horn/cage;
            ring.Sizes.Add((0,thin*.2f));ring.Sizes.Add((.1f,thin));
            foreach(float s in screams)if(s>appear+.1f){ring.Sizes.Add((s-appear,thin));ring.Sizes.Add((s-appear+.05f,thin*1.25f));ring.Sizes.Add((s-appear+.14f,thin));}
            ring.Sizes.Add((leave-appear+.02f*j,thin));ring.Sizes.Add((arrive-appear,1));
            var band=HcSpan(On(f.Add($"Band {j}",Shape.Torus,at,cage,cage,j%2==0?pale:shriek,Surface.Mint),ring),appear,held,.25f);band.Thickness=.08f;band.Segments=28;
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+j;var dir=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                HcSpan(On(f.Limb($"Barb {j}/{i}",at+dir*cage,at+dir*(cage-.3f),.14f,dark,Surface.Runestone,kind:Shape.Cone),ring),appear+.04f,held,.25f).Lavish=i%2==1;
            }
        }
        for(int s=0;s<3;s++){
            var wave=f.Add($"Scream {s}",Shape.Torus,mouth,.3f,.3f,hot,Surface.Plain,Aim(aim-mouth)+new Vector3(90,0,0),.85f);
            wave.Thickness=.06f;wave.Segments=24;Brief(wave,screams[s],.3f);wave.GrowTo=5;wave.Travel=(aim-mouth)*.85f;
            Brief(f.Light($"Shrill {s}",mouth,1.8f,Colors.White.Lerp(shriek,.4f),Surface.Starburst,.9f),screams[s]-.02f,.2f,.3f);
        }
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m);float tall=SpEyes(m)+.55f;
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+.6f;var dir=new Vector3(MathF.Cos(a),MathF.Sin(a),0)*.8f;
                var bar=f.Limb($"Bar {m}/{i}",foot+dir+SZ*.1f,foot+dir+SZ*tall,.07f,pale,Surface.Mint);
                HcGrow(bar,last-.04f+.02f*i,.1f,held,.25f);
                var rib=f.Limb($"Rib {m}/{i}",foot+dir+SZ*tall,foot+SZ*(tall+.45f),.07f,pale,Surface.Mint);
                HcGrow(rib,last+.03f+.02f*i,.1f,held,.25f);rib.Lavish=i%2==1;
            }
            var cap=f.Limb($"Cap {m}",foot+SZ*(tall+.4f),foot+SZ*(tall+.75f),.22f,shriek,Surface.Mint,kind:Shape.Cone);HcGrow(cap,last+.08f,.1f,held,.25f);
            HcBurst(c,HcWorld(m),born+last,5,14);
            Brief(f.Light($"Locked {m}",foot+SZ*1,2.6f,Colors.White.Lerp(shriek,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
            var hum=f.Floor($"Hum {m}",foot+SZ*.1f,2.2f,shriek,Surface.Sundial,.75f);Brief(hum,last,held-last,.3f);hum.SpinDegreesPerSecond=140;
            for(int i=0;i<3;i++){
                var ringing=f.Add($"Ringing {m}/{i}",Shape.Torus,foot+SZ*(.5f+.5f*i),.85f,.85f,hot,Surface.Plain,default,.6f);
                ringing.Thickness=.03f;ringing.Segments=24;Brief(ringing,last+.12f*i,.45f);ringing.GrowTo=1.5f;ringing.Lavish=i!=1;
            }
        }
        f.Lasts(last+1.15f);
        return born+leave;
    }

    // ── Feral Worgen · Manhunter · stalking eyes ─────────────────────────────
    // Two amber eyes with slit pupils open in a head of smoke at the worgen's
    // side, each trailing ghost fire. The head runs the target down in a
    // curve, its jaw dropping as it goes, bites, and runs back with a pale
    // flame of the foe's spirit in its teeth.
    float F12HcManhunter(Casting c)
    {
        Color amber=Rgb(1,.72f,.15f),slit=Rgb(.06f,.03f,.02f),ghost=Rgb(.35f,.9f,.75f),smoke=Rgb(.16f,.2f,.24f),bone=Rgb(.64f,.62f,.56f),blood=Rgb(.85f,.12f,.1f),soul=Rgb(.85f,1,.95f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,run=.3f,go=last-run,back=last+.12f,home=last+.55f,gone=home+.12f;
        c.Beats(formed:born+.3f,act:hit-run,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var den=hand-SZ*.15f;var bite=chest-ahead*.6f;
        Vector3 Out(float u)=>den.Lerp(bite,u)+left*(.9f*MathF.Sin(u*MathF.Tau));
        Vector3 Home(float u)=>bite.Lerp(den,u)+SZ*(.5f*MathF.Sin(u*MathF.PI));
        Vector3 Where(float t)=>t<go?den:t<last?Out((t-go)/run):t<back?bite:Home(Math.Min(1,(t-back)/(home-back)));
        HcCharge(f,c,hand,ghost,amber,go);
        var head=HcTour(f,"Stalker",Where,0,gone,ahead);
        head.Sizes.AddRange([(0,.2f),(.3f,1.45f),(last,1.8f),(home,1.4f),(gone,.2f)]);
        HcLamp(head,c,ghost,5.5f,3,.1f,gone);
        Piece S(Piece p,float from=0)=>HcSpan(On(p,head),from,gone,.1f);
        S(f.Ovoid("Skull",den,ahead,.95f,1.3f,smoke*.7f,Surface.Runestone));
        S(f.Ovoid("Snout",den+ahead*.8f-SZ*.1f,ahead,.5f,1,smoke*.7f,Surface.Runestone),.04f);
        S(f.Ovoid("Nose",den+ahead*1.3f-SZ*.04f,ahead,.2f,.2f,slit,Surface.Runestone),.06f);
        S(f.Light("Pall",den,2.6f,smoke,Surface.Smoke,.5f),.02f).Blend=Blend.Alpha;
        for(int k=-1;k<=1;k+=2){
            var eye=den+ahead*.3f+left*(k*.42f)+SZ*.2f;
            S(f.Ovoid($"Eye {k}",eye,left,.56f,.2f,amber,Surface.Plasma,.95f),.1f);
            S(f.Ovoid($"Slit {k}",eye+left*(k*.1f),SZ,.11f,.48f,slit,Surface.Runestone),.12f);
            S(f.Limb($"Brow {k}",eye-ahead*.3f+SZ*.34f,eye+ahead*.32f+SZ*.12f,.16f,smoke*.6f,Surface.Runestone,kind:Shape.Cone),.1f);
            S(f.Limb($"Ear {k}",den-ahead*.3f+left*(k*.3f)+SZ*.3f,den-ahead*.55f+left*(k*.42f)+SZ*.95f,.3f,smoke*.7f,Surface.Runestone,kind:Shape.Cone),.06f);
            S(f.Light($"Eye glow {k}",eye+left*(k*.1f),.9f,amber,Surface.Corona,.6f),.12f);
            for(int i=0;i<3;i++){
                var tail=S(f.Limb($"Ghost fire {k}/{i}",eye-ahead*.05f,eye-ahead*(.9f+.35f*i)+SZ*(.14f*i),.3f-.06f*i,ghost,Surface.Plasma,.6f,Shape.Cone),.14f+.03f*i);
                tail.UvScroll=new(0,3);tail.FlashEvery=.12f+.03f*i;tail.FlashOn=.1f;tail.Lavish=i==2;
                if(i==0)tail.Sparks=(ghost,36,1.4f,1.1f);
            }
            for(int i=0;i<3;i++)S(f.Limb($"Fang {k}/{i}",den+ahead*(1.15f-.25f*i)+left*(k*.14f)-SZ*.26f,den+ahead*(1.15f-.25f*i)+left*(k*.14f)-SZ*(i==0?.7f:.48f),i==0?.16f:.12f,bone,Surface.Ivory,kind:Shape.Cone),.12f);
        }
        var jaw=On(f.Hub("Jaw",den+ahead*.1f-SZ*.3f),head);
        jaw.Hinge=left;jaw.Turn.AddRange([(0,5),(go,5),(go+.1f,38),(last-.04f,40),(last,0),(back,0),(home,8)]);
        HcSpan(On(f.Ovoid("Chin",den+ahead*.7f-SZ*.42f,ahead,.34f,.95f,smoke*.7f,Surface.Runestone),jaw),.06f,gone,.1f);
        for(int k=-1;k<=1;k+=2)for(int i=0;i<3;i++)HcSpan(On(f.Limb($"Low fang {k}/{i}",den+ahead*(1.08f-.25f*i)+left*(k*.12f)-SZ*.36f,den+ahead*(1.08f-.25f*i)+left*(k*.12f)-SZ*(i==0?.02f:.14f),.12f,bone,Surface.Ivory,kind:Shape.Cone),jaw),.12f,gone,.1f);
        HcWake(f,"Run",Out,go,run,6,1,ghost,smoke);
        HcWake(f,"Return",Home,back,home-back,6,1,soul,smoke);
        // The bite.
        HcBurst(c,HcWorld(m),born+last,5,16);
        Brief(f.Light("Bite",chest,3,Colors.White.Lerp(amber,.35f),Surface.Starburst,.95f),last-.02f,.24f,.3f);
        for(int i=-1;i<=1;i++){
            var rake=f.Limb($"Rake {i}",chest+left*(i*.22f)+SZ*.55f-ahead*.35f,chest+left*(i*.22f+.2f)-SZ*.5f-ahead*.35f,.12f,blood,Surface.Plasma,.9f,Shape.Cone);
            HcGrow(rake,last+.02f*(i+1),.07f,last+.55f,.25f);
        }
        for(int i=0;i<3;i++){
            var lick=f.Limb($"Left burning {i}",chest+SpScatter(i,.3f)-SZ*.2f,chest+SpScatter(i,.3f)+SZ*.5f,.3f,ghost,Surface.Plasma,.6f,Shape.Cone);
            Brief(Sprout(lick,last+.08f*i,.12f),last+.08f*i,.6f,.2f);lick.UvScroll=new(0,3);lick.Lavish=i==1;
        }
        Brief(f.Floor("Hunted",foot+SZ*.1f,2.4f,ghost,Surface.Fracture,.8f),last,.8f,.3f);
        // What it carries home in its teeth.
        Vector3 Prize(float t)=>(t+last<back?chest:Where(t+last)+SZ*-.15f);
        var wisp=HcTour(f,"Spirit",Prize,last,gone);
        wisp.Sizes.AddRange([(0,.3f),(.1f,1),(home-last,.9f),(gone-last,.1f)]);
        HcSpan(On(f.Ovoid("Spirit body",chest,SZ,.4f,.5f,soul,Surface.Plasma,.9f),wisp),last,gone,.08f).Sparks=(soul,36,1.2f,1.1f);
        HcSpan(On(f.Limb("Spirit tongue",chest+SZ*.15f,chest+SZ*.7f,.26f,soul,Surface.Plasma,.8f,Shape.Cone),wisp),last,gone,.08f);
        HcSpan(On(f.Light("Spirit light",chest,1.5f,soul,Surface.Corona,.6f),wisp),last,gone,.08f);
        for(int k=-1;k<=1;k+=2)Brief(f.Light($"Fed {k}",SpMouth(c)+left*(k*.14f)+SZ*.16f,.6f,amber,Surface.Corona,.95f),home,.5f,.4f);
        Brief(f.Light("Swallowed",den,2.4f,Colors.White.Lerp(ghost,.4f),Surface.Starburst,.85f),home-.02f,.26f,.3f);
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Feral Worgen · Howl · eclipse ────────────────────────────────────────
    // A pale sun hangs over the worgen and a black disc slides across it. As
    // the howl goes up the eclipse is total: a ring of fire with flames
    // standing off it. Darkness falls over the party, a red shaft comes down
    // on each ally and three black claws rise from the ground around it.
    float F12HcEclipseHowl(Casting c)
    {
        Color sun=Rgb(.66f,.6f,.48f),black=Rgb(.03f,.02f,.04f),fire=Rgb(1,.38f,.12f),red=Rgb(.9f,.1f,.08f),ash=Rgb(.2f,.1f,.1f),hot=Rgb(1,.8f,.55f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,total=last-.3f,done=last+.75f;
        c.Beats(formed:born+.34f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        var mouth=SpMouth(c);var self=W(c.Source-c.Centre);
        var sky=self+SZ*4.1f-across*MathF.Sign(across.Dot(self))*-.2f;
        var disc=f.Ovoid("Sun",sky,SZ,1.7f,1.7f,sun,Surface.Ivory);disc.Segments=28;disc.FadeIn=.15f;SpUntil(disc,done,.25f);
        var glory=f.Light("Glory",sky,3.6f,hot,Surface.Corona,.5f);glory.FadeIn=.15f;SpUntil(glory,total,.1f);
        var shadow=f.Ovoid("Shadow",sky,SZ,1.8f,1.8f,black,Surface.Runestone);shadow.Segments=28;
        shadow.Path.AddRange([sky+across*2.7f+cam*.3f,sky+cam*.3f,sky+cam*.3f]);shadow.PathAt.AddRange([0,total-.1f,done-.1f]);HcSpan(shadow,.1f,done,.25f);
        var sunLamp=f.Hub("Sun lamp",sky);HcLamp(sunLamp,c,hot,10,2.6f,.1f,total);
        var redLamp=f.Hub("Eclipse lamp",sky-SZ*1.5f);HcLamp(redLamp,c,red,11,3.2f,total,done);
        // Totality: a thin ring of fire and twelve flames standing off it, in the plane that faces the camera.
        var halo=f.Add("Ring of fire",Shape.Torus,sky+cam*.3f,.98f,.98f,fire,Surface.Plain,Aim(cam)+new Vector3(90,0,0),.95f);halo.Thickness=.06f;halo.Segments=36;HcSpan(halo,total,done,.25f);
        for(int i=0;i<12;i++){
            float a=i*MathF.Tau/12;var dir=SZ*MathF.Cos(a)+across*MathF.Sin(a);
            var flame=f.Limb($"Prominence {i}",sky+cam*.3f+dir*.92f,sky+cam*.3f+dir*(1.5f+.35f*(i%3)),.26f,i%2==0?fire:red,Surface.Plasma,.9f,Shape.Cone);
            HcGrow(flame,total+.015f*i,.1f,done,.25f);flame.UvScroll=new(0,2);flame.FlashEvery=.14f+.02f*(i%3);flame.FlashOn=.11f;flame.Lavish=i%2==1;
        }
        Brief(f.Light("Diamond",sky+cam*.3f+SZ*.7f+across*.7f,2.4f,Colors.White,Surface.Starburst,.95f),total-.04f,.3f,.3f);
        // The howl: three black spikes thrown up at the sun, and breath that turns to smoke behind them.
        for(int i=0;i<3;i++){
            float at=total-.34f+.12f*i;var tip=sky-SZ*1.1f+across*(.5f*(i-1));
            var spike=f.Limb($"Howl {i}",mouth,mouth+(tip-mouth).Normalized()*1.5f,.22f,black,Surface.Runestone,kind:Shape.Cone);
            spike.Path.AddRange([mouth,tip]);Brief(spike,at,.24f,.4f);
            var core=f.Streak($"Howl fire {i}",mouth,tip,.3f,red,.6f,Surface.Slipstream);Brief(core,at+.04f,.3f,.5f);core.Lavish=i!=1;
            for(int k=0;k<2;k++){
                var fog=f.Light($"Howl smoke {i}/{k}",mouth.Lerp(tip,.25f+.3f*k),1.1f,ash,Surface.Smoke,.5f);
                Brief(fog,at+.06f+.05f*k,.6f,.5f);fog.Travel=SZ*.6f;fog.GrowTo=1.8f;fog.Blend=Blend.Alpha;fog.Lavish=k==1;
            }
        }
        var dusk=f.Floor("Darkness",SZ*.07f,c.Spread*2+3.5f,black,Surface.Veil,.55f);dusk.Blend=Blend.Alpha;dusk.FadeIn=.2f;HcSpan(dusk,total,done,.3f);
        var edge=f.Floor("Dark edge",SZ*.09f,c.Spread*2+3.5f,red,Surface.Corona,.5f);edge.FadeIn=.2f;HcSpan(edge,total,done,.3f);
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);float tall=SpEyes(m)+.4f,land=last+.03f*n;
            Brief(f.Streak($"Red shaft {m}",sky-SZ*.9f,chest,.6f,red,.5f),land-.06f,.6f,.6f);
            HcBurst(c,HcWorld(m),born+land,3,0);
            // Three claws in two joints each, curling in over the ally.
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+.5f+n;var dir=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var root=foot+dir*.95f;var knee=root+SZ*(tall*.62f)+dir*.15f;var point=foot+dir*.35f+SZ*(tall+.2f);
                var lower=f.Limb($"Claw {m}/{i}",root,knee,.3f,black,Surface.Runestone);HcGrow(lower,land+.02f*i,.1f,done,.25f);
                var upper=f.Limb($"Claw tip {m}/{i}",knee,point,.3f,black,Surface.Runestone,kind:Shape.Cone);HcGrow(upper,land+.07f+.02f*i,.1f,done,.25f);
                var glint=f.Light($"Claw glint {m}/{i}",point,.5f,red,Surface.Corona,.9f);HcSpan(glint,land+.16f,done,.25f);glint.Lavish=i!=0;
            }
            for(int k=-1;k<=1;k+=2){
                var eye=f.Light($"Red eye {m}/{k}",foot+SZ*SpEyes(m)+cam*.3f+across*(k*.12f),.34f,red,Surface.Corona,.95f);HcSpan(eye,land+.1f,done,.25f);
            }
            var embers=f.Light($"Embers {m}",foot+SZ*.6f,1.6f,fire,Surface.Corona,.45f);Brief(embers,land,.7f,.6f);embers.Travel=SZ*.8f;embers.Sparks=(fire,30,1,1.1f);
            Brief(f.Floor($"Blooded {m}",foot+SZ*.1f,2.2f,red,Surface.Fracture,.8f),land,.75f,.4f);
        }
        f.Lasts(last+1.05f);
        return born+total;
    }
}
