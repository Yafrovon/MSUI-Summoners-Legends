using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17. This file: the Wind Spirit's star, coils, twisters and
// parted clouds, the Felhound Keeper's yoke, sickles and tongues, and the Dreadlord's hand through a rift.
public partial class Valley
{
    static Sculptor[] HandCasts03Table()=>[
        new("shelf:hand:kind:13:0","pinwheel star",(v,c)=>v.F13HcStar(c),.05f),
        new("kind:13:1:Mend","rising coils",(v,c)=>v.F13HcMend(c),0),
        new("kind:13:1:Pulse","twin twisters",(v,c)=>v.F13HcFairWind(c),0),
        new("kind:13:1:Purify","parted clouds",(v,c)=>v.F13HcClearSkies(c),0),
        new("kind:14:0","horned yoke",(v,c)=>v.F14HcHornYoke(c),.06f),
        new("kind:14:1:Blight","sickle claws in smoke",(v,c)=>v.F14HcBlight(c),.1f),
        new("kind:14:2:DrainLife","leeching tongues",(v,c)=>v.F14HcSoulLeech(c),.12f),
        new("kind:15:1:Drain","hand through a rift",(v,c)=>v.F15HcMindThief(c),.08f)];

    // ── Wind Spirit · Spark · pinwheel star ──────────────────────────────────
    // A hand of mist with four fingers closes round a gold star of five
    // points laid over five shorter ones. The fingers flick open and the star
    // goes spinning to the target, where it breaks into small four-pointed
    // stars that wheel away.
    float F13HcStar(Casting c)
    {
        Color gold=Rgb(1,.82f,.3f),pale=Rgb(1,.96f,.75f),wisp=Rgb(.7f,.95f,.9f),amber=Rgb(.95f,.55f,.15f),dusk=Rgb(.4f,.3f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.26f,go=last-fly;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var course=HcBend(hand,chest,SZ*.7f);
        HcCharge(f,c,hand,gold,pale,go);
        // The hand of mist.
        HcSpan(f.Ovoid("Palm",hand-ahead*.55f-SZ*.1f,left,.4f,.75f,wisp,Surface.Plasma,.5f),.02f,go+.3f,.2f);
        HcSpan(f.Limb("Wrist",hand-ahead*.6f-SZ*.1f,hand-ahead*1.5f-SZ*.5f,.4f,wisp,Surface.Plasma,.4f,Shape.Cone),.02f,go+.3f,.2f);
        for(int i=0;i<4;i++){
            var knuckle=hand-ahead*.45f+left*((i-1.5f)*.18f)-SZ*.1f;
            var finger=f.Hub($"Finger {i}",knuckle);finger.Hinge=left;finger.Turn.AddRange([(0,-55),(go-.05f,-62),(go+.04f,22),(go+.3f,8)]);
            HcSpan(On(f.Limb($"Finger mist {i}",knuckle,knuckle+ahead*.7f+SZ*.1f,.18f,wisp,Surface.Plasma,.6f,Shape.Cone),finger),.04f+.02f*i,go+.3f,.2f);
        }
        var star=HcRide(f,"Star",course,.05f,go,fly);HcSpin(star,cam,13);
        star.Sizes.AddRange([(0,.1f),(.22f,1),(go-.05f,1.15f),(last-.05f,1.35f)]);
        HcLamp(star,c,gold,5.5f,3.4f,.1f,last-.05f);
        Piece S(Piece p,float from=.05f)=>HcSpan(On(p,star),from,last,.03f);
        S(f.Ovoid("Boss",hand,cam,.5f,.32f,pale,Surface.Ivory));
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5,b=a+MathF.Tau/10;
            var dir=SZ*MathF.Cos(a)+across*MathF.Sin(a);var between=SZ*MathF.Cos(b)+across*MathF.Sin(b);
            S(f.Limb($"Point {i}",hand+dir*.1f,hand+dir*.85f,.36f,gold,Surface.Bronze,kind:Shape.Cone),.08f+.02f*i);
            S(f.Limb($"Under point {i}",hand+between*.1f-cam*.08f,hand+between*.55f-cam*.08f,.3f,amber,Surface.Bronze,kind:Shape.Cone),.1f+.02f*i).Lavish=false;
        }
        var heart=S(f.Light("Star heart",hand,1.5f,pale,Surface.Corona,.6f),.1f);heart.Sparks=(pale,36,1.6f,1.1f);
        for(int i=0;i<3;i++){
            var mote=f.Light($"Follower {i}",hand,.4f-.08f*i,pale,Surface.Spark,.95f);
            for(int j=0;j<=8;j++)mote.Path.Add(course(j/8f)+SpScatter(i,.12f));
            mote.Duration=fly;HcSpan(mote,go+.03f+.03f*i,go+.03f+.03f*i+fly,.03f);mote.Lavish=i==1;
        }
        HcWake(f,"Star wake",course,go,fly,6,.95f,pale,dusk);
        HcBurst(c,HcWorld(m),born+last,5,20);
        Brief(f.Light("Star burst",chest,3.2f,Colors.White.Lerp(gold,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var hoop=f.Add("Star ring",Shape.Torus,chest,.45f,.45f,gold,Surface.Plain,Aim(cam)+new Vector3(90,0,0),.85f);hoop.Thickness=.05f;hoop.Segments=28;Brief(hoop,last,.34f);hoop.GrowTo=3.6f;
        // Five small stars, each two crossed slivers, wheel away from the hit.
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.4f;var dir=SZ*MathF.Cos(a)+across*MathF.Sin(a);var to=chest+dir*1.4f-SZ*.3f;
            for(int k=0;k<2;k++){
                var sliver=f.Ovoid($"Starlet {i}/{k}",chest,k==0?SZ:across,.13f,.62f,i%2==0?gold:pale,Surface.Bronze);
                Arc(sliver,chest,to,.5f,6);Brief(sliver,last,.5f);sliver.SwingDegrees=k==0?0:0;sliver.Lavish=i%2==1;
            }
        }
        var seal=f.Floor("Star seal",foot+SZ*.1f,2.3f,gold,Surface.Starburst,.8f);Brief(seal,last,.8f,.3f);seal.SpinDegreesPerSecond=120;
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Wind Spirit · Mend · rising coils ────────────────────────────────────
    // A small green whirl is sent from the spirit's hand to each ally. It
    // settles at the ally's feet, opens out and climbs it as three turning
    // hoops with leaves riding round them.
    float F13HcMend(Casting c)
    {
        Color green=Rgb(.4f,.92f,.55f),pale=Rgb(.8f,1,.85f),leaf=Rgb(.3f,.7f,.25f),gold=Rgb(1,.9f,.5f),deep=Rgb(.06f,.3f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,done=last+.7f;
        c.Beats(formed:born+.3f,act:hit-.4f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        HcCharge(f,c,hand,green,pale,last-.5f);
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);
            float tall=SpEyes(m)+.4f,fly=.28f,land=last-.25f+.04f*n,go=land-fly,s0=.1f+.05f*n;
            var course=HcLob(hand,foot+SZ*.35f,.7f);
            var whirl=HcRide(f,$"Whirl {m}",course,s0,go,fly);
            whirl.Sizes.AddRange([(0,.1f),(.15f,.34f),(go-s0,.38f),(land-s0,.6f),(land-s0+.12f,1),(done-s0,1.05f)]);
            HcLamp(whirl,c,green,4.5f,2.4f,.05f,done-s0);
            for(int k=0;k<3;k++){
                var coil=On(f.Add($"Coil {m}/{k}",Shape.Torus,hand,.8f,.8f,k==1?pale:green,Surface.Mint,new(10*(k-1),8,0)),whirl);
                coil.Thickness=.055f;coil.Segments=30;coil.SpinDegreesPerSecond=k%2==0?320:-260;
                coil.Path.AddRange([hand,hand,hand+SZ*(tall*(k+1)/3f)]);coil.PathAt.AddRange([0,land-s0+.05f*k,land-s0+.3f+.08f*k]);
                HcSpan(coil,s0,done,.25f);
            }
            var ring=On(f.Hub($"Leaves {m}",hand),whirl);HcSpin(ring,SZ,9);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4;var at=hand+new Vector3(.82f*MathF.Cos(a),.82f*MathF.Sin(a),0);
                var blade=On(f.Ovoid($"Leaf {m}/{i}",at,(SZ*.6f+new Vector3(MathF.Cos(a),MathF.Sin(a),0)).Normalized(),.36f,.05f,i%2==0?leaf:green,Surface.Mint),ring);
                blade.Path.AddRange([at,at,at+SZ*(tall*(.4f+.2f*i))]);blade.PathAt.AddRange([0,land-s0,land-s0+.5f]);
                HcSpan(blade,s0+.04f*i,done,.25f);blade.Lavish=i%2==1;
            }
            HcWake(f,$"Whirl wake {m}",course,go,fly,4,.6f,pale,deep);
            HcBurst(c,Places[m]+Vector3.Up*.4f,born+land,2,0);
            Brief(f.Light($"Settle {m}",foot+SZ*.4f,2,Colors.White.Lerp(green,.4f),Surface.Starburst,.85f),land-.02f,.24f,.3f);
            Brief(f.Streak($"Updraught {m}",foot+SZ*.1f,foot+SZ*(tall+.6f),.9f,pale,.45f,Surface.Slipstream),land+.05f,.6f,.5f);
            Brief(f.Floor($"Mend ground {m}",foot+SZ*.1f,2.2f,green,Surface.Accretion,.75f),land,.8f,.3f).SpinDegreesPerSecond=160;
            var mend=f.Light($"Mended {m}",foot+SZ*1,1.8f,gold,Surface.Corona,.6f);Brief(mend,land+.2f,.6f,.6f);mend.Travel=SZ*.6f;mend.Sparks=(pale,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+last-.5f;
    }

    // ── Wind Spirit · Fair Wind · twin twisters ──────────────────────────────
    // Two twisters rise behind the party, each a screw of pale blades wound
    // round an upturned cone with leaves climbing inside it. They cross
    // through the party, changing sides, and lift each ally as they pass.
    float F13HcFairWind(Casting c,bool across=false)
    {
        Color wind=Rgb(.7f,.95f,.9f),pale=Rgb(.92f,1,.98f),leaf=Rgb(.35f,.72f,.25f),autumn=Rgb(.9f,.55f,.15f),deep=Rgb(.1f,.35f,.32f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,go=last-.42f,done=last+.2f,gone=done+.2f;
        c.Beats(formed:born+.32f,act:hit-.42f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var dir=W(c.Facing.Normalized());var side=new Vector3(-dir.Y,dir.X,0);
        float reach=across?3.26f:c.Spread+1.6f;
        if(across){dir=-HcAcross(HcCam(c));side=HcCam(c);}
        HcCharge(f,c,hand,wind,pale,go);
        for(int k=-1;k<=1;k+=2){
            int lane=k;
            Vector3 Way(float u)=>across?dir*(lane*reach*(1-2*u))+side*(lane*.72f*MathF.Sin(u*MathF.PI)-.28f):
                (-dir*reach).Lerp(dir*reach,u)+side*(lane*1.7f*MathF.Cos(u*MathF.PI));
            var foot=Way(0);
            var twister=HcRide(f,$"Twister {k}",Way,.05f,go,done-go);HcSpin(twister,SZ,k*15);
            twister.Sizes.AddRange([(0,.1f),(.28f,.7f),(go-.05f,1),(done-.05f,.9f),(gone-.05f,.2f)]);
            HcLamp(twister,c,wind,6,2.6f,.1f,done);
            Piece T(Piece p,float from=.05f)=>HcSpan(On(p,twister),from,gone,.15f);
            T(f.Limb($"Core {k}",foot+SZ*2.7f,foot+SZ*.1f,1.5f,pale,Surface.Plasma,.4f,Shape.Cone)).UvScroll=new(2,0);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/3,z=.3f+.4f*i,r=.22f+.13f*i;
                var normal=(SZ*.8f+new Vector3(-MathF.Sin(a),MathF.Cos(a),0)*.6f).Normalized();
                T(f.Ovoid($"Blade {k}/{i}",foot+new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),z),normal,.55f+.18f*i,.07f,i%2==0?wind:pale,Surface.Mint),.08f+.03f*i);
            }
            for(int i=0;i<5;i++){
                float a=i*2.1f,r=.5f+.1f*i;var low=foot+new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),.2f);
                var blade=T(f.Ovoid($"Leaf {k}/{i}",low,(SZ+SX*.5f).Normalized(),.36f,.05f,i%2==0?leaf:autumn,Surface.Mint),.2f+.04f*i);
                blade.Path.AddRange([low,low+SZ*(1.2f+.3f*i)+new Vector3(.3f*MathF.Cos(a+2),.3f*MathF.Sin(a+2),0),low+SZ*(2.5f+.2f*i)]);
                blade.SwingDegrees=200;blade.Lavish=i%2==1;
            }
            HcWake(f,$"Draught {k}",u=>Way(u)+SZ*.6f,go,done-go,7,1.3f,pale,deep);
            for(int i=0;i<5;i++){
                float u=(i+.5f)/5;
                var furrow=f.Floor($"Furrow {k}/{i}",Way(u)+SZ*.09f,1.8f,wind,Surface.Accretion,.6f);
                Brief(furrow,go+(done-go)*u,.7f,.5f);furrow.SpinDegreesPerSecond=k*240;furrow.Lavish=i%2==1;
            }
        }
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m);float u=across?.5f:Math.Clamp((foot.Dot(dir)+reach)/(2*reach),0,1),at=go+(done-go)*u,tall=SpEyes(m)+.4f;
            HcBurst(c,Places[m]+Vector3.Up*.6f,born+at,2,0);
            Brief(f.Streak($"Lift {m}",foot+SZ*.2f,foot+SZ*(tall+.9f),.8f,pale,.6f,Surface.Slipstream),at,.45f,.5f);
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3;var low=foot+new Vector3(.7f*MathF.Cos(a),.7f*MathF.Sin(a),.2f);
                var blade=f.Ovoid($"Carried leaf {m}/{i}",low,(SZ+SX*.6f).Normalized(),.34f,.05f,i==1?autumn:leaf,Surface.Mint);
                for(int j=0;j<=8;j++){float v=j/8f,b=a+v*5;blade.Path.Add(foot+new Vector3((.7f-.3f*v)*MathF.Cos(b),(.7f-.3f*v)*MathF.Sin(b),.2f+v*(tall+.5f)));}
                Brief(blade,at+.03f*i,.55f);blade.SwingDegrees=260;blade.Lavish=i==2;
            }
            var swirl=f.Floor($"Swirl {m}",foot+SZ*.11f,2.3f,wind,Surface.Accretion,.8f);Brief(swirl,at,.6f,.4f);swirl.SpinDegreesPerSecond=300;
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Wind Spirit · Clear Skies · parted clouds ────────────────────────────
    // Two banks of white cloud close over the party. They draw apart and a
    // rayed sun stands between them. Its light falls on each ally and the
    // dark specks that clung to it rise off and burn away.
    float F13HcClearSkies(Casting c,bool original=true)
    {
        Color cloud=Rgb(.63f,.64f,.67f),under=Rgb(.42f,.45f,.54f),sun=Rgb(1,.8f,.3f),ray=Rgb(1,.92f,.6f),grime=Rgb(.2f,.12f,.25f),sky=Rgb(.5f,.75f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,part=last-.36f,done=last+.65f;
        c.Beats(formed:born+.34f,act:hit-.36f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        var high=SZ*3.7f;
        HcCharge(f,c,hand,sky,ray,part);
        // Each bank: five heaps of unequal size over a flat grey base, nearer the camera than the sun so that they hide it.
        (float x,float z,float w,float h)[] heaps=[(.1f,.1f,1.3f,.95f),(.75f,-.05f,1,.8f),(1.3f,.05f,.75f,.6f),(.45f,.5f,.9f,.75f),(1,.38f,.6f,.5f)];
        for(int k=-1;k<=1;k+=2){
            var home=high+cam*.45f;
            var bank=f.Hub($"Bank {k}",home);
            bank.Path.AddRange([home,home,home+across*(k*2.1f),home+across*(k*2.4f)]);bank.PathAt.AddRange([0,part,part+.3f,done]);
            for(int i=0;i<heaps.Length;i++){
                var (x,z,w,h)=heaps[i];
                HcSprout(HcSpan(On(f.Ovoid($"Heap {k}/{i}",home+across*(k*x)+SZ*z+cam*(.1f*(i%2)),SZ,w,h,cloud,Surface.Ivory),bank),.06f+.04f*i,done,.3f),.06f+.04f*i,.16f,.2f).Lavish=false;
            }
            HcSpan(On(f.Ovoid($"Base {k}",home+across*(k*.7f)-SZ*.3f,across,.5f,2,under,Surface.Ivory),bank),.1f,done,.3f);
        }
        var orb=f.Hub("Sun",high);HcSpin(orb,cam,1.2f);
        orb.Sizes.AddRange([(0,.3f),(.2f,1),(done-part+.05f,1.05f)]);orb.StartAt=part-.05f;
        HcLamp(orb,c,ray,11,3.4f,.05f,done-part);
        HcSpan(On(f.Ovoid("Sun globe",high,SZ,1.05f,1.05f,sun,Surface.Bronze),orb),part-.05f,done,.3f);
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;var dir=SZ*MathF.Cos(a)+across*MathF.Sin(a);
            HcSpan(On(f.Limb($"Ray {i}",high+dir*.5f,high+dir*(i%2==0?1.25f:.95f),.3f,ray,Surface.Bronze,kind:Shape.Cone),orb),part+.02f*i,done,.3f);
        }
        var glory=HcSpan(On(f.Light("Glory",high,3.6f,ray,Surface.Corona,.5f),orb),part,done,.3f);glory.Sparks=(ray,36,1.4f,1.1f);
        Brief(f.Light("Break",high,4,Colors.White.Lerp(sun,.3f),Surface.Starburst,.9f),part-.02f,.3f,.3f);
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);float land=last+.03f*n;
            var beam=f.Streak($"Sunbeam {m}",high,foot+SZ*.2f,1,ray,.5f);Brief(beam,land-.08f,.75f,.6f);
            HcBurst(c,HcWorld(m),born+land,3,0);
            Brief(f.Floor($"Sunlit {m}",foot+SZ*.1f,2.4f,sun,Surface.Sundial,.7f),land,.8f,.3f).SpinDegreesPerSecond=40;
            // The revised study lifts any dirt before the heal.
            if(original)
            for(int i=0;i<4;i++){
                var from=chest+SpScatter(i+n,.4f);var to=from+SZ*(1+.2f*i)+SpScatter(i,.3f);
                var speck=f.Ovoid($"Speck {m}/{i}",from,SZ,.22f,.26f,grime,Surface.Runestone);
                speck.Path.AddRange([from,to]);Brief(speck,land+.04f*i,.42f);speck.GrowTo=.3f;speck.Lavish=i%2==1;
                Brief(f.Light($"Burnt off {m}/{i}",to,.7f,ray,Surface.Starburst,.9f),land+.04f*i+.38f,.2f,.3f).Lavish=i%2==1;
            }
            var clean=f.Light($"Cleansed {m}",foot+SZ*1,1.8f,ray,Surface.Corona,.55f);Brief(clean,land+.15f,.6f,.6f);clean.Travel=SZ*.5f;
        }
        f.Lasts(last+1.05f);
        return born+part;
    }

    // ── Felhound Keeper · Hex · horned yoke ──────────────────────────────────
    // Two ridged horns joined at a plate of bone, with green fire burning
    // between them, are thrown spinning like a boomerang. The yoke lands
    // round the target's neck, tightens, and links of a green chain drop
    // from it.
    float F14HcHornYoke(Casting c)
    {
        Color horn=Rgb(.2f,.16f,.14f),ridge=Rgb(.5f,.42f,.3f),fel=Rgb(.45f,1,.2f),hot=Rgb(.85f,1,.6f),bone=Rgb(.6f,.58f,.5f),murk=Rgb(.1f,.25f,.06f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.26f,go=last-fly,held=last+.6f,s0=.04f;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var foot=HcFoot(c,m);var neck=foot+SZ*(SpEyes(m)*.82f);
        var course=HcBend(hand,neck-ahead*.6f,left*1.3f+SZ*.5f);
        HcCharge(f,c,hand,fel,hot,go);
        var yoke=HcRide(f,"Yoke",course,s0,go,fly);
        // Three full turns in the air, so it lands the way it was built: open toward the foe.
        yoke.Animate=(p,t)=>{float u=Math.Clamp((t-(go-s0))/fly,0,1);var size=p.Node.Scale;p.Node.Basis=new Basis(SZ,u*MathF.Tau*3);p.Node.Scale=size;};
        yoke.Sizes.AddRange([(0,.15f),(.2f,1),(go-s0,1.1f),(last-s0,1.3f),(last-s0+.1f,1.02f),(held-s0,1),(held-s0+.2f,.3f)]);
        HcLamp(yoke,c,fel,5.5f,3.2f,.08f,held-s0);
        Piece Y(Piece p,float from=.04f)=>HcSpan(On(p,yoke),from,held+.2f,.1f);
        Y(f.Ovoid("Plate",hand,SZ,.6f,.34f,bone,Surface.Ivory));
        for(int k=-1;k<=1;k+=2){
            Vector3[] pts=[hand+left*(k*.2f),hand+left*(k*.8f)+ahead*.15f,hand+left*(k*1)+ahead*.65f,hand+left*(k*.62f)+ahead*1.15f];
            Y(f.Limb($"Horn root {k}",pts[0],pts[1],.34f,horn,Surface.Runestone),s0+.03f);
            Y(f.Limb($"Horn bend {k}",pts[1],pts[2],.27f,horn,Surface.Runestone),s0+.06f);
            Y(f.Limb($"Horn tip {k}",pts[2],pts[3],.24f,horn,Surface.Runestone,kind:Shape.Cone),s0+.09f);
            Y(f.Ovoid($"Horn elbow {k}",pts[1],SZ,.3f,.3f,horn,Surface.Runestone),s0+.05f);
            Y(f.Ovoid($"Horn knee {k}",pts[2],SZ,.26f,.26f,horn,Surface.Runestone),s0+.08f);
            for(int i=0;i<3;i++){
                var at=pts[0].Lerp(pts[1],.25f+.3f*i);
                var band=Y(f.Add($"Ridge {k}/{i}",Shape.Torus,at,.19f-.015f*i,.19f,ridge,Surface.Bronze,Aim(pts[1]-pts[0])+new Vector3(90,0,0)),s0+.05f);band.Thickness=.05f;band.Lavish=i==1;
            }
            Y(f.Light($"Socket {k}",hand+left*(k*.14f)+SZ*.12f,.3f,fel,Surface.Corona,.95f),s0+.1f);
        }
        var blaze=Y(f.Ovoid("Fel fire",hand+ahead*.55f,SZ,.6f,.8f,fel,Surface.Plasma,.7f),s0+.1f);blaze.UvScroll=new(0,3);blaze.Sparks=(hot,36,1.5f,1.1f);blaze.Duration=last-s0-.1f;HcSpan(blaze,s0+.1f,last+.05f,.05f);
        HcWake(f,"Yoke wake",course,go,fly,6,1,hot,murk);
        HcBurst(c,HcWorld(m,.8f),born+last,5,18);
        Brief(f.Light("Yoked",neck,3,Colors.White.Lerp(fel,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var clamp=f.Add("Clamp ring",Shape.Torus,neck,.5f,.5f,hot,Surface.Plain,default,.85f);clamp.Thickness=.05f;clamp.Segments=26;Brief(clamp,last,.34f);clamp.GrowTo=3.2f;
        // Chain: four links, each turned a quarter from the last, dropping from the plate.
        for(int i=0;i<4;i++){
            var link=f.Add($"Link {i}",Shape.Torus,neck-ahead*.6f-SZ*(.3f+.26f*i),.15f,.15f,fel,Surface.Mint,new(90,i%2==0?0:90,0));
            link.Thickness=.045f;link.Segments=16;HcGrow(link,last+.05f+.05f*i,.08f,held+.1f,.2f);link.Lavish=i%2==1;
        }
        for(int i=0;i<3;i++){
            var lick=f.Limb($"Fel lick {i}",foot+SpScatter(i,.4f)+SZ*.3f,foot+SpScatter(i,.4f)+SZ*(1.3f+.2f*i),.34f,i==1?hot:fel,Surface.Plasma,.6f,Shape.Cone);
            Brief(Sprout(lick,last+.07f*i,.12f),last+.07f*i,.6f,.2f);lick.UvScroll=new(0,3);lick.Lavish=i==2;
        }
        Brief(f.Floor("Fel brand",foot+SZ*.1f,2.4f,fel,Surface.Sundial,.8f),last,.8f,.3f).SpinDegreesPerSecond=-110;
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Felhound Keeper · Blight · sickle claws in smoke ─────────────────────
    // A bank of green smoke rolls from the keeper out over the enemy. Three
    // black sickle claws, each in three curved lengths, swing down out of it
    // across the line and are drawn back up, and every foe is left gouged
    // and fuming.
    float F14HcBlight(Casting c)
    {
        Color nail=Rgb(.1f,.12f,.08f),edge=Rgb(.5f,1,.25f),smog=Rgb(.2f,.42f,.12f),murk=Rgb(.08f,.2f,.06f),sick=Rgb(.7f,.95f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,go=last-.6f,roll=.3f,strike=last-.12f,done=last+.3f,gone=done+.3f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var over=SZ*2.3f-ahead*1.3f;var course=HcLob(hand,over,.3f);
        HcCharge(f,c,hand,edge,sick,go);
        var bank=HcRide(f,"Bank",course,0,go,roll);
        bank.Sizes.AddRange([(0,.2f),(.25f,.8f),(go,1),(go+roll,1.7f),(done,1.85f),(gone,.6f)]);
        HcLamp(bank,c,edge,7,3,.1f,done);
        (float x,float y,float z,float w)[] rolls=[(0,0,0,1.2f),(.5f,.5f,.1f,.9f),(-.4f,-.6f,.05f,1),(.2f,-.2f,.4f,.8f),(-.5f,.4f,.3f,.7f),(.7f,-.5f,.25f,.6f)];
        for(int i=0;i<rolls.Length;i++){
            var (x,y,z,w)=rolls[i];
            var puff=HcSpan(On(f.Ovoid($"Smoke {i}",hand+ahead*x+left*y+SZ*z,SZ,w,w*.8f,i%2==0?smog:murk,i<2?Surface.Runestone:Surface.Plasma,i<2?null:.6f),bank),.03f*i,gone,.25f);
            puff.UvScroll=new(.3f,.2f);if(i>=2)puff.Blend=Blend.Alpha;
        }
        for(int i=-1;i<=1;i++){
            int lane=i;var root=hand+left*(i*.75f)-SZ*.2f;
            var arm=On(f.Hub($"Sickle {i}",root),bank);
            arm.Hinge=left;arm.Turn.AddRange([(0,-115),(strike-.12f+.03f*(i+1),-125),(strike+.05f+.03f*(i+1),22),(done,8),(gone,-70)]);
            Vector3 Curve(float u)=>root+ahead*(1.7f*u)+SZ*(-.15f-1.05f*u*u)+left*(lane*.25f*u);
            HcSpan(On(f.Limb($"Sickle haft {i}",Curve(0),Curve(.4f),.36f,nail,Surface.Runestone),arm),go,gone,.2f);
            HcSpan(On(f.Ovoid($"Sickle joint {i}",Curve(.4f),SZ,.32f,.32f,nail,Surface.Runestone),arm),go,gone,.2f);
            HcSpan(On(f.Limb($"Sickle belly {i}",Curve(.4f),Curve(.75f),.3f,nail,Surface.Runestone),arm),go+.03f,gone,.2f);
            HcSpan(On(f.Limb($"Sickle point {i}",Curve(.75f),Curve(1.08f),.28f,nail,Surface.Runestone,kind:Shape.Cone),arm),go+.06f,gone,.2f);
            var glow=HcSpan(On(f.Streak($"Sickle edge {i}",Curve(.3f)-SZ*.12f,Curve(1.05f)-SZ*.1f,.2f,edge,.8f,Surface.Slipstream),arm),go+.08f,gone,.2f);glow.Lavish=i!=0;
        }
        HcWake(f,"Smoke trail",course,go,roll,6,1.3f,sick,murk);
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);
            HcBurst(c,HcWorld(m),born+last,4,14);
            Brief(f.Light($"Raked {m}",chest,2.6f,Colors.White.Lerp(edge,.35f),Surface.Starburst,.9f),last-.02f,.24f,.3f);
            for(int i=-1;i<=1;i++){
                var gouge=f.Streak($"Gouge {m}/{i}",foot+left*(i*.3f)-ahead*.9f+SZ*.12f,foot+left*(i*.3f)+ahead*.9f+SZ*.12f,.22f,nail,.85f,Surface.Edge);
                gouge.Blend=Blend.Alpha;Brief(gouge,last+.02f*(i+1),.8f,.6f);
                var seep=f.Streak($"Seep {m}/{i}",foot+left*(i*.3f)-ahead*.8f+SZ*.14f,foot+left*(i*.3f)+ahead*.8f+SZ*.14f,.12f,edge,.7f,Surface.Slipstream);Brief(seep,last+.06f,.7f,.6f);seep.Lavish=i!=0;
                var fume=f.Light($"Fume {m}/{i}",chest+SpScatter(i+n+2,.35f),1.3f,i==0?sick:smog,Surface.Smoke,.5f);
                Brief(fume,last+.05f*(i+1),.75f,.5f);fume.Travel=SZ*.7f;fume.GrowTo=1.9f;fume.Blend=Blend.Alpha;fume.Lavish=i==1;
            }
            Brief(f.Floor($"Tainted {m}",foot+SZ*.1f,2.3f,edge,Surface.Fracture,.75f),last,.85f,.3f);
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Felhound Keeper · Soul Leech · leeching tongues ──────────────────────
    // Two long green tongues lash out from the keeper in opposite curves,
    // length by length, and fasten on the target with their suckers. A small
    // pale figure with raised arms is pulled out of the foe and drawn back
    // between them, and the tongues reel in after it.
    float F14HcSoulLeech(Casting c)
    {
        Color tongue=Rgb(.45f,.85f,.2f),band=Rgb(.2f,.45f,.1f),sucker=Rgb(.85f,.3f,.5f),soul=Rgb(.85f,1,.9f),murk=Rgb(.08f,.2f,.06f),fel=Rgb(.5f,1,.3f),pit=Rgb(.05f,.1f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),last=hit-born,lash=.3f,go=last-lash,pull=last+.15f,home=last+.75f,gone=home+.2f;
        c.Beats(formed:born+.4f,act:hit-lash,settle:hit+.15f,end:hit+1.2f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var maw=hand-SZ*.1f;
        HcCharge(f,c,hand,fel,soul,go);
        for(int k=-1;k<=1;k+=2){
            int lane=k;
            Vector3 Curve(float u)=>maw.Lerp(chest+left*(lane*.25f),u)+left*(lane*.95f*MathF.Sin(u*MathF.PI))+SZ*(.25f*MathF.Sin(u*MathF.PI)+.3f*MathF.Sin(u*MathF.Tau)*(1-u));
            const int n=9;
            for(int i=0;i<n;i++){
                float u0=i/(float)n,u1=(i+1f)/n,wide=.36f-.022f*i;
                var seg=f.Limb($"Tongue {k}/{i}",Curve(u0),Curve(u1),wide,i%3==2?band:tongue,Surface.Mint);
                HcGrow(seg,go+lash*u0,.05f,home+(gone-home)*(1-u0),.05f);
                var joint=f.Ovoid($"Tongue joint {k}/{i}",Curve(u1),SZ,wide,wide,i%3==2?band:tongue,Surface.Mint);
                HcSpan(joint,go+lash*u1,home+(gone-home)*(1-u1),.05f);joint.Lavish=i%2==1;
            }
            var mouthAt=Curve(1);var dir=(Curve(1)-Curve(.9f)).Normalized();
            HcSpan(f.Ovoid($"Sucker {k}",mouthAt+dir*.05f,dir,.42f,.3f,sucker,Surface.Mint),last-.02f,home,.05f);
            var rim=f.Add($"Sucker rim {k}",Shape.Torus,mouthAt+dir*.12f,.2f,.2f,sucker*.7f,Surface.Mint,Aim(dir)+new Vector3(90,0,0));rim.Thickness=.06f;HcSpan(rim,last-.02f,home,.05f);
            HcWake(f,$"Lash {k}",Curve,go,lash,5,.8f,fel,murk);
            for(int i=0;i<4;i++){
                var gulp=f.Light($"Gulp {k}/{i}",mouthAt,.6f,soul,Surface.Corona,.9f);
                for(int j=0;j<=10;j++)gulp.Path.Add(Curve(1-j/10f));
                gulp.Duration=.4f;HcSpan(gulp,pull+.1f*i,pull+.1f*i+.4f,.05f);gulp.Lavish=i%2==1;
            }
        }
        // The spirit: a head, a body that tapers to nothing, two arms thrown up, and a dark mouth and eyes.
        Vector3 Mid(float u)=>maw.Lerp(chest,u)+SZ*(.25f*MathF.Sin(u*MathF.PI));
        var outAt=chest+SZ*.5f-ahead*.5f;
        Vector3 Where(float t)=>t<pull-last?chest.Lerp(outAt,t/(pull-last)):Mid(1-Math.Min(1,(t-(pull-last))/(home-pull)))+SZ*(.35f*(1-Math.Min(1,(t-(pull-last))/(home-pull))));
        var ghost=HcTour(f,"Spirit",Where,last,gone);
        ghost.Sizes.AddRange([(0,.3f),(.12f,1.15f),(home-last,.9f),(gone-last,.1f)]);
        HcLamp(ghost,c,soul,5,3,.02f,gone-last);
        Piece G(Piece p)=>HcSpan(On(p,ghost),last,gone,.08f);
        G(f.Ovoid("Spirit head",chest+SZ*.5f,SZ,.4f,.44f,soul,Surface.Plasma,.9f));
        G(f.Limb("Spirit body",chest+SZ*.38f,chest-SZ*.6f,.52f,soul,Surface.Plasma,.75f,Shape.Cone)).Sparks=(soul,36,1.2f,1.1f);
        for(int k=-1;k<=1;k+=2){
            G(f.Limb($"Spirit arm {k}",chest+SZ*.2f+across*(k*.2f),chest+SZ*.7f+across*(k*.55f),.12f,soul,Surface.Plasma,.8f));
            G(f.Ovoid($"Spirit eye {k}",chest+SZ*.54f+across*(k*.09f)+cam*.18f,cam,.09f,.06f,pit,Surface.Runestone));
        }
        G(f.Ovoid("Spirit mouth",chest+SZ*.4f+cam*.18f,cam,.12f,.06f,pit,Surface.Runestone));
        HcBurst(c,HcWorld(m),born+last,6,16);
        Brief(f.Light("Latched",chest,3.2f,Colors.White.Lerp(fel,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var drained=f.Floor("Drained",foot+SZ*.1f,2.5f,fel,Surface.Accretion,.75f);Brief(drained,last,1,.3f);drained.SpinDegreesPerSecond=-150;
        Brief(f.Streak("Torn out",chest,chest+SZ*1.6f,.7f,soul,.5f),last,.5f,.6f);
        Brief(f.Light("Swallowed",maw,2.8f,Colors.White.Lerp(fel,.4f),Surface.Starburst,.9f),home-.02f,.28f,.3f);
        var fed=f.Light("Fed",W(c.Source-c.Centre)+SZ*1,2,fel,Surface.Corona,.55f);Brief(fed,home,.6f,.6f);fed.Travel=SZ*.6f;fed.Sparks=(fel,30,.9f,1.1f);
        f.Lasts(last+1.3f);
        return born+go;
    }

    // ── Dreadlord · Mind Thief · hand through a rift ─────────────────────────
    // A ball of void opens beside the target and a purple arm reaches out of
    // it: a hand with a thumb and three fingers, each ending in a long black
    // claw. It closes on the foe's head, draws out a glowing brain and
    // squeezes it, and the light runs off to the dreadlord.
    float F15HcMindThief(Casting c)
    {
        Color flesh=Rgb(.5f,.2f,.65f),dark=Rgb(.18f,.06f,.26f),claw=Rgb(.06f,.03f,.08f),brain=Rgb(1,.62f,.72f),fold=Rgb(.75f,.3f,.45f),glow=Rgb(1,.85f,.6f),rift=Rgb(.45f,.15f,.75f),nothing=Rgb(.03f,.01f,.06f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,plunge=.2f,go=last-plunge,tear=last+.14f,squeeze=last+.4f,gone=last+.8f;
        c.Beats(formed:born+.34f,act:hit-plunge,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var foot=HcFoot(c,m);var head=foot+SZ*SpEyes(m);
        var gate=foot-ahead*1.8f+cam*.3f+SZ*1.55f;var reach=(head-gate).Normalized();
        var hingeAxis=reach.Cross(SZ).Normalized();var upish=hingeAxis.Cross(reach).Normalized();
        var rest=gate+reach*.2f;var grip=head-reach*.35f;var drawn=gate.Lerp(head,.45f);
        HcCharge(f,c,hand,rift,glow,go);
        // The rift.
        var hole=f.Ovoid("Void",gate-reach*.35f,SZ,1,1,nothing,Surface.Runestone);HcGrow(hole,.1f,.2f,gone+.1f,.15f,.1f);
        var lip=f.Add("Rift lip",Shape.Torus,gate,.7f,.7f,rift,Surface.Plain,Aim(reach)+new Vector3(90,0,0),.9f);lip.Thickness=.07f;lip.Segments=30;lip.SpinDegreesPerSecond=200;HcSpan(lip,.14f,gone+.1f,.15f);
        var pall=f.Light("Rift pall",gate,3,rift,Surface.Smoke,.5f);pall.Blend=Blend.Alpha;pall.SpinDegreesPerSecond=-60;HcSpan(pall,.1f,gone+.1f,.2f);
        HcLamp(f.Hub("Rift lamp",gate),c,rift,6,3,.15f,gone);
        Vector3 Where(float t)=>t<go?rest:t<last?rest.Lerp(grip,(t-go)/plunge):t<tear?grip:t<squeeze?grip.Lerp(drawn,(t-tear)/(squeeze-tear)):t<gone-.15f?drawn:drawn.Lerp(rest,(t-gone+.15f)/.15f);
        var arm=HcTour(f,"Arm",Where,0,gone);arm.Sizes.Add((0,1.35f));
        Piece A(Piece p,float from=.28f)=>HcSpan(On(p,arm),from,gone,.1f);
        A(f.Limb("Forearm",rest-reach*1.5f,rest,.4f,flesh,Surface.Runestone));
        A(f.Ovoid("Wrist",rest,reach,.46f,.4f,dark,Surface.Runestone));
        A(f.Ovoid("Palm",rest+reach*.3f,upish,.7f,.3f,flesh,Surface.Runestone));
        for(int i=0;i<4;i++){
            bool thumb=i==3;var spread=thumb?-upish*.9f+hingeAxis*.2f:hingeAxis*((i-1)*.3f)+upish*.25f;
            var knuckle=rest+reach*.5f+spread*.5f;
            var digit=On(f.Hub($"Digit {i}",knuckle),arm);
            var bend=thumb?hingeAxis:hingeAxis;float sign=thumb?-1:1;
            digit.Hinge=bend;digit.Turn.AddRange([(0,-sign*28),(last-.04f,-sign*30),(last+.04f,sign*30),(squeeze,sign*34),(squeeze+.08f,sign*46),(gone,sign*20)]);
            var mid=knuckle+reach*.42f+spread*.35f;
            HcSpan(On(f.Limb($"Digit bone {i}",knuckle,mid,.2f,flesh,Surface.Runestone),digit),.3f,gone,.1f);
            HcSpan(On(f.Ovoid($"Digit knuckle {i}",mid,SZ,.22f,.22f,dark,Surface.Runestone),digit),.3f,gone,.1f);
            HcSpan(On(f.Limb($"Digit claw {i}",mid,mid+reach*.6f-spread*.2f,.2f,claw,Surface.Runestone,kind:Shape.Cone),digit),.32f,gone,.1f);
        }
        // The brain: two lobes with folds across them and a stem, lit from inside. It beats when it is squeezed.
        var seat=grip+reach*.55f;
        var mind=On(f.Hub("Brain",seat),arm);mind.StartAt=last;
        mind.Sizes.AddRange([(0,.2f),(.1f,1),(squeeze-last,1),(squeeze-last+.06f,.72f),(squeeze-last+.14f,1.05f),(squeeze-last+.22f,.7f),(gone-last,.4f)]);
        for(int k=-1;k<=1;k+=2){
            HcSpan(On(f.Ovoid($"Lobe {k}",seat+hingeAxis*(k*.16f),reach,.36f,.56f,brain,Surface.Plasma,.95f),mind),last,gone,.1f);
            for(int i=0;i<3;i++){
                var at=seat+hingeAxis*(k*.16f)+reach*(-.16f+.16f*i);
                var crease=On(f.Add($"Fold {k}/{i}",Shape.Torus,at,.17f,.17f,fold,Surface.Mint,Aim(reach)+new Vector3(90,0,0)),mind);crease.Thickness=.03f;crease.Segments=14;HcSpan(crease,last,gone,.1f);crease.Lavish=i==1;
            }
        }
        HcSpan(On(f.Limb("Stem",seat-upish*.14f,seat-upish*.45f,.14f,fold,Surface.Mint,kind:Shape.Cone),mind),last,gone,.1f);
        var lit=HcSpan(On(f.Light("Thought",seat,1.6f,glow,Surface.Corona,.6f),mind),last,gone,.1f);lit.Sparks=(glow,36,1.3f,1.1f);
        HcLamp(mind,c,glow,5,3,.02f,gone-last);
        HcBurst(c,HcWorld(m,1),born+last,5,14);
        Brief(f.Light("Seized",head,2.8f,Colors.White.Lerp(rift,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var jolt=f.Add("Seize ring",Shape.Torus,head,.45f,.45f,rift,Surface.Plain,default,.85f);jolt.Thickness=.05f;jolt.Segments=26;Brief(jolt,last,.34f);jolt.GrowTo=3.2f;
        // What is wrung out of it runs to the dreadlord.
        var drain=HcLob(drawn+reach*.5f,hand,.8f);
        for(int i=0;i<5;i++){
            var bead=f.Ovoid($"Thought bead {i}",drawn,SZ,.2f,.26f,i%2==0?glow:brain,Surface.Plasma,.9f);
            for(int j=0;j<=8;j++)bead.Path.Add(drain(j/8f)+SpScatter(i,.15f)*MathF.Sin(j/8f*MathF.PI));
            bead.Duration=.3f;HcSpan(bead,squeeze+.05f*i,squeeze+.05f*i+.3f,.04f);bead.Lavish=i%2==1;
        }
        HcWake(f,"Thought trail",drain,squeeze,.45f,5,.7f,glow,dark);
        Brief(f.Light("Taken",hand,2.4f,Colors.White.Lerp(rift,.4f),Surface.Starburst,.85f),squeeze+.3f,.3f,.3f);
        Brief(f.Floor("Dazed",foot+SZ*.1f,2.4f,rift,Surface.Sundial,.75f),last,.9f,.3f).SpinDegreesPerSecond=-140;
        f.Lasts(last+1.05f);
        return born+go;
    }
}
