using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17. This file: the Bog Giant's spore jellies, the
// Plainstrider's plume wheel, the Moon Owl's crescent and falling feathers, the Laughing Hyena's wheel and thrown
// spots, the Jungle Tiger's stripes and the Sea Serpent's trident.
public partial class Valley
{
    static Sculptor[] HandCasts15Table()=>[
        new("kind:83:1:Plague","drifting spore jellies",(v,c)=>v.F83HcRotSpores(c),.08f),
        new("kind:84:1:Gust","rolling plume wheel",(v,c)=>v.F84HcGust(c),.1f),
        new("kind:85:0","crescent and star",(v,c)=>v.F85HcCrescent(c),.05f),
        new("kind:85:1:Purify","falling white feathers",(v,c)=>v.F85HcMoonBath(c),0),
        new("shelf:hand:kind:87:1:Drain","hypnotic wheel",(v,c)=>v.F87HcMockery(c),.06f),
        new("kind:87:1:Howl","cackle and thrown spots",(v,c)=>v.F87HcHowl(c),0),
        new("kind:88:1:Howl","roared stripes",(v,c)=>v.F88HcHowl(c),0),
        new("shelf:hand:kind:89:0","water trident",(v,c)=>v.F89HcTrident(c),.06f)];

    // ── Bog Giant · Rot Spores · drifting spore jellies ──────────────────────
    // The giant shakes loose a clutch of spore sacs that drift out over the
    // enemy like jellyfish: a green cap, a frilled hem and four trailing
    // threads each. One hangs over every foe, pulsing, and lets down a
    // curtain of spores.
    float F83HcRotSpores(Casting c)
    {
        Color cap=Rgb(.45f,.75f,.3f),hem=Rgb(.75f,.92f,.4f),thread=Rgb(.3f,.5f,.2f),spore=Rgb(.8f,.95f,.35f),murk=Rgb(.14f,.26f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,drift=.36f,done=last+.45f;
        c.Beats(formed:born+.3f,act:hit-.4f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        HcCharge(f,c,hand,cap,hem,last-.6f);
        int sacs=Math.Max(3,c.Marks.Length);
        for(int s=0;s<sacs;s++){
            int m=c.Marks[s%c.Marks.Length],lane=s;bool spare=s>=c.Marks.Length;
            var foot=HcFoot(c,m);var chest=HcChest(c,m);float big=.85f+.3f*MathF.Abs(MathF.Sin(s*2.3f));
            var over=foot+SZ*(SpEyes(m)+1.3f)+(spare?SpScatter(s,1.2f):Vector3.Zero);
            float go=last-.6f+.05f*s,arrive=go+drift;
            Vector3 Where(float t)=>t<drift?hand.Lerp(over,t/drift)+SZ*(.9f*MathF.Sin(t/drift*MathF.PI))+left*(.4f*MathF.Sin(t/drift*MathF.Tau+lane)):over+SZ*(.12f*MathF.Sin((t-drift)*9+lane));
            var jelly=HcTour(f,$"Sac {s}",Where,go,done);
            // It pulses: the bell tightens and opens.
            jelly.Sizes.AddRange([(0,.2f*big),(.1f,big),(drift,big),(drift+.06f,big*.82f),(drift+.14f,big*1.1f),(drift+.24f,big*.85f),(drift+.34f,big*1.1f),(done-go-.1f,big),(done-go,.3f*big)]);
            if(s<2)HcLamp(jelly,c,spore,4.5f,2.4f,.05f,done-go);
            Piece Jl(Piece p)=>HcSpan(On(p,jelly),go,done,.15f);
            Jl(f.Ovoid($"Bell {s}",hand+SZ*.1f,SZ,.9f,.6f,cap,Surface.Mint));
            var frill=Jl(f.Add($"Hem {s}",Shape.Torus,hand-SZ*.12f,.42f,.42f,hem,Surface.Mint));frill.Thickness=.08f;frill.Segments=22;
            Jl(f.Ovoid($"Sac glow {s}",hand-SZ*.05f,SZ,.5f,.3f,spore,Surface.Plasma,.9f));
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+s;var from=hand+new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),-.15f);
                var sway=On(f.Hub($"Thread {s}/{i}",from),jelly);sway.StartAt=go;sway.Hinge=new Vector3(-MathF.Sin(a),MathF.Cos(a),0);
                for(int j=0;j<=10;j++)sway.Turn.Add((j*.1f,(j+i)%2==0?-16:16));
                HcSpan(On(f.Limb($"Thread strand {s}/{i}",from,from-SZ*(.6f+.2f*(i%2)),.07f,thread,Surface.Mint,kind:Shape.Cone),sway),go,done,.15f).Lavish=i%2==1;
            }
            HcWake(f,$"Drift {s}",u=>Where(u*drift),go,drift,4,.8f,hem,murk);
            if(spare)continue;
            // The curtain: twelve spores of unequal size let down one behind another.
            for(int i=0;i<12;i++){
                float size=.07f+.08f*MathF.Abs(MathF.Sin(i*1.9f+s)),start=arrive+.02f*i,over2=last-arrive+.03f*(i%4);
                var grain=f.Ovoid($"Spore {s}/{i}",over,SZ,size,size,i%3==0?hem:spore,Surface.Mint);
                grain.Path.AddRange([over-SZ*.3f+SpScatter(i,.3f),chest+SpScatter(i+s,.4f)+SZ*.3f,foot+SpScatter(i,.6f)+SZ*.1f]);grain.Duration=over2+.2f;HcSpan(grain,start,start+over2+.2f,.06f);grain.Lavish=i%3==2;
            }
            Brief(f.Streak($"Curtain {s}",over-SZ*.2f,foot+SZ*.2f,.9f,spore,.4f),arrive,last-arrive+.5f,.5f);
            HcBurst(c,HcWorld(m),born+last,4,12);
            Brief(f.Light($"Spored {s}",chest,2.4f,Colors.White.Lerp(spore,.4f),Surface.Starburst,.9f),last-.02f,.24f,.3f);
            for(int i=0;i<3;i++){var haze=f.Light($"Spore haze {s}/{i}",chest+SpScatter(i+s,.35f),1.4f,i==1?spore:cap,Surface.Smoke,.5f);Brief(haze,last+.06f*i,.8f,.5f);haze.Travel=SZ*.4f;haze.GrowTo=1.8f;haze.Lavish=i==2;}
            // Mould: four patches that come up on the grass round the feet.
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+s;var patch=f.Ovoid($"Mould {s}/{i}",foot+new Vector3(.7f*MathF.Cos(a),.7f*MathF.Sin(a),.06f),SZ,.4f+.1f*(i%2),.08f,i%2==0?cap:thread,Surface.Mint);HcGrow(patch,last+.08f+.05f*i,.14f,last+.85f,.25f);patch.Lavish=i%2==1;
            }
            Brief(f.Floor($"Rotten ground {s}",foot+SZ*.1f,2.3f,cap,Surface.Fracture,.7f),last,.85f,.3f);
        }
        f.Lasts(last+1.05f);
        return born+last-.6f;
    }

    // ── Plainstrider · Gust · rolling plume wheel ────────────────────────────
    // Eight long pink plumes stand out from a hub like the spokes of a
    // wheel. The wheel is set rolling on its rim and runs across the enemy
    // line, shedding plumes as it goes, with the wind it makes blowing
    // through every foe.
    float F84HcGust(Casting c)
    {
        Color pink=Rgb(1,.5f,.7f),pale=Rgb(1,.85f,.9f),quill=Rgb(.62f,.56f,.5f),hubc=Rgb(.8f,.3f,.45f),dust=Rgb(.45f,.38f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,go=last-.36f,done=last+.2f,gone=done+.2f;
        c.Beats(formed:born+.32f,act:hit-.36f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        float back=c.Spread+1.8f,radius=1.25f;var start=-ahead*back+SZ*radius;var end=ahead*(c.Spread+1.2f)+SZ*radius;
        Vector3 Way(float u)=>start.Lerp(end,u);
        HcCharge(f,c,hand,pink,pale,go);
        var toss=f.Light("Toss",hand,.7f,pale,Surface.Spark,.95f);toss.Path.AddRange([hand,start]);Brief(toss,.05f,.14f);
        var wheel=HcRide(f,"Wheel",Way,.14f,go,done-go);
        // It rolls: the turn matches the ground it covers.
        float track=(end-start).Length();
        wheel.Animate=(p,t)=>{float u=Math.Clamp((t-(go-.14f))/(done-go),0,1);var size=p.Node.Scale;p.Node.Basis=new Basis(left,u*track/radius);p.Node.Scale=size;};
        wheel.Sizes.AddRange([(0,.1f),(.2f,1),(done-.14f,1),(gone-.14f,.4f)]);
        HcLamp(wheel,c,pink,7,3,.1f,done-.14f);
        Piece Wh(Piece p,float from)=>HcSpan(On(p,wheel),from,gone,.15f);
        Wh(f.Ovoid("Hub",start,left,.44f,.4f,hubc,Surface.Mint),.14f);
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;var spoke=ahead*MathF.Cos(a)+SZ*MathF.Sin(a);var crossWay=ahead*-MathF.Sin(a)+SZ*MathF.Cos(a);
            Wh(f.Limb($"Quill {i}",start+spoke*.15f,start+spoke*radius,.05f,quill,Surface.Ivory),.16f+.015f*i);
            // Each plume: three soft heaps along the quill, drooping to one side.
            for(int j=0;j<3;j++){
                float r=.45f+.32f*j,big=.5f-.08f*j;
                Wh(f.Ovoid($"Plume {i}/{j}",start+spoke*r+crossWay*(.1f+.06f*j),left,big,.16f,j==2?pale:pink,Surface.Mint),.18f+.015f*i).Lavish=j==1&&i%2==1;
            }
        }
        HcWake(f,"Wheel wind",u=>Way(u)+SZ*.2f,go,done-go,8,1.4f,pale,dust);
        // Plumes shed on the way, and the rut it leaves.
        for(int i=0;i<6;i++){
            float u=(i+.5f)/6;var at=Way(u);
            var shed=f.Hub($"Shed {i}",at);shed.StartAt=go+(done-go)*u;shed.Path.AddRange([at,at+left*(1.2f*(i%2*2-1))+SZ*.5f,at+left*(1.8f*(i%2*2-1))-SZ*(radius-.1f)]);shed.PathAt.AddRange([0,.25f,.55f]);HcSpin(shed,ahead,6);
            HcSpan(On(f.Limb($"Shed quill {i}",at-SZ*.3f,at+SZ*.3f,.04f,quill,Surface.Ivory),shed),go+(done-go)*u,go+(done-go)*u+.6f,.2f).Lavish=true;
            HcSpan(On(f.Ovoid($"Shed plume {i}",at+SZ*.1f+SX*.06f,left,.4f,.12f,i%2==0?pink:pale,Surface.Mint),shed),go+(done-go)*u,go+(done-go)*u+.6f,.2f).Lavish=i%2==1;
            var rut=at;rut.Z=.09f;var mark=f.Floor($"Rut {i}",rut,1.6f,pink,Surface.Wave,.55f);Brief(mark,go+(done-go)*u,.55f,.6f);mark.Lavish=i%2==0;
        }
        foreach(int m in c.Marks){
            var chest=HcChest(c,m);var foot=HcFoot(c,m);
            float u=Math.Clamp((foot.Dot(ahead)+back)/(back+c.Spread+1.2f),0,1),at=go+(done-go)*u;
            HcBurst(c,HcWorld(m),born+at,4,12);
            Brief(f.Light($"Run over {m}",chest,2.4f,Colors.White.Lerp(pink,.3f),Surface.Starburst,.9f),at-.02f,.24f,.3f);
            for(int i=0;i<3;i++){var blown=f.Streak($"Blown {m}/{i}",chest-ahead*.4f+SZ*(.4f*(i-1)),chest+ahead*2+SZ*(.4f*(i-1)),.4f,pale,.6f,Surface.Slipstream);Brief(blown,at+.03f*i,.35f,.4f);blown.Lavish=i!=1;}
            var kick=f.Light($"Kicked up {m}",foot+SZ*.3f,1.3f,dust,Surface.Smoke,.5f);Brief(kick,at,.6f,.5f);kick.Travel=ahead*1.2f+SZ*.4f;kick.GrowTo=1.9f;kick.Blend=Blend.Alpha;
            for(int i=0;i<2;i++){var down=f.Ovoid($"Stuck down {m}/{i}",chest,ahead,.14f,.4f,i==0?pink:pale,Surface.Mint);Arc(down,chest+SpScatter(i,.3f),foot+ahead*(.9f+.4f*i)+SpScatter(i,.6f)+SZ*.08f,.6f,7);Brief(down,at+.04f*i,.6f);down.SwingDegrees=300;down.Lavish=i==1;}
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Moon Owl · Spark · crescent and star ─────────────────────────────────
    // A silver crescent, thick in the belly and fine at its horns, with a
    // small star held in its hollow, is thrown spinning at the target. The
    // horns break off on the foe and the star goes out in a shower.
    float F85HcCrescent(Casting c)
    {
        Color silver=Rgb(.64f,.66f,.72f),shadow=Rgb(.36f,.4f,.55f),star=Rgb(1,.95f,.7f),glow=Rgb(.8f,.85f,1),deep=Rgb(.12f,.14f,.34f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.26f,go=last-fly;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var course=HcBend(hand,chest,SZ*.6f+across*.3f);
        HcCharge(f,c,hand,glow,star,go);
        var moon=HcRide(f,"Crescent",course,.05f,go,fly);HcSpin(moon,cam,12);
        moon.Sizes.AddRange([(0,.1f),(.2f,1.7f),(go-.05f,1.85f),(last-.05f,2.2f)]);
        HcLamp(moon,c,glow,6.5f,3.8f,.08f,last-.05f);
        Piece Mn(Piece p,float from=.05f)=>HcSpan(On(p,moon),from,last,.03f);
        // Six lengths on an arc that faces the camera, thickest in the middle, pointed at both ends.
        float[] wide=[.07f,.2f,.3f,.34f,.3f,.2f,.07f];
        Vector3 Arc6(int j){float a=Mathf.DegToRad(-110+36.7f*j);return hand+(across*MathF.Cos(a)+SZ*MathF.Sin(a))*.62f-across*.2f;}
        for(int j=0;j<6;j++){
            var part=Mn(f.Limb($"Crescent {j}",Arc6(j),Arc6(j+1),(wide[j]+wide[j+1])*.5f,j==2||j==3?silver:shadow,Surface.Ivory,kind:j==0||j==5?Shape.Cone:Shape.Cylinder),.06f+.015f*j);
            if(j==0)part.Euler+=new Vector3(180,0,0);
        }
        for(int j=1;j<6;j++)Mn(f.Ovoid($"Crescent joint {j}",Arc6(j),cam,wide[j]+.02f,wide[j],silver,Surface.Ivory),.06f+.015f*j).Lavish=j%2==1;
        // The star in the hollow: four long points and four short.
        var heart=hand-across*.3f;
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;var dir=across*MathF.Cos(a)+SZ*MathF.Sin(a);
            Mn(f.Limb($"Star point {i}",heart+dir*.04f,heart+dir*(i%2==0?.3f:.16f),.1f,star,Surface.Bronze,kind:Shape.Cone),.1f).Lavish=i%2==1;
        }
        var twinkle=Mn(f.Light("Star light",heart,1.2f,star,Surface.Corona,.7f),.1f);twinkle.Sparks=(star,36,1.5f,1.1f);
        Mn(f.Light("Moon halo",hand,2,glow,Surface.Corona,.5f),.1f);
        HcWake(f,"Moon wake",course,go,fly,6,.95f,glow,deep);
        HcBurst(c,HcWorld(m),born+last,5,18);
        Brief(f.Light("Moonstruck",chest,3.1f,Colors.White.Lerp(glow,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var ring=f.Add("Moon ring",Shape.Torus,chest,.45f,.45f,glow,Surface.Plain,Aim(cam)+new Vector3(90,0,0),.85f);ring.Thickness=.05f;ring.Segments=28;Brief(ring,last,.34f);ring.GrowTo=3.4f;
        for(int k=-1;k<=1;k+=2){
            var rest=foot+across*(k*1)+cam*.3f+SZ*.12f;
            var horn=f.Limb($"Broken horn {k}",chest,chest+SZ*(k*.5f)+across*.2f,.2f,silver,Surface.Ivory,kind:Shape.Cone);
            Arc(horn,chest,rest,.7f,7);horn.Path.Add(rest);horn.Origin=rest;horn.Duration=.25f;HcSpan(horn,last,last+.7f,.2f);horn.SwingDegrees=k*300;
        }
        for(int i=0;i<7;i++){
            float a=i*MathF.Tau/7,big=.1f+.08f*(i%3);var mote=f.Ovoid($"Stardust {i}",chest,SZ,big,big,star,Surface.Plasma,.95f);
            Arc(mote,chest,chest+(across*MathF.Cos(a)+SZ*MathF.Sin(a))*1.2f-SZ*.4f,.4f,6);Brief(mote,last+.01f*i,.45f);mote.Lavish=i%2==1;
        }
        Brief(f.Floor("Moonlit",foot+SZ*.1f,2.4f,glow,Surface.Sundial,.8f),last,.85f,.3f).SpinDegreesPerSecond=60;
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Moon Owl · Moon Bath · falling white feathers ────────────────────────
    // A shaft of moonlight opens over each ally and one great white feather
    // comes down it, rocking from side to side. It brushes the ally from
    // crown to foot, and the dark flecks it sweeps off fall away and go
    // out.
    float F85HcMoonBath(Casting c)
    {
        Color white=Rgb(.66f,.67f,.7f),shaft=Rgb(.62f,.6f,.52f),moon=Rgb(.8f,.87f,1),pale=Rgb(.95f,.97f,1),grime=Rgb(.16f,.12f,.22f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born;
        c.Beats(formed:born+.34f,act:hit-.4f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        HcCharge(f,c,hand,moon,pale,last-.45f);
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m),lane=n;var foot=HcFoot(c,m);var chest=HcChest(c,m);float tall=SpEyes(m)+.3f;
            float fall=.5f,go=last-.42f+.04f*n,touch=go+.24f,end=go+fall+.2f;
            var high=foot+SZ*(tall+2.2f)+cam*.5f;var low=foot+SZ*.3f+cam*.5f;
            Brief(f.Streak($"Moonbeam {m}",foot+SZ*4,foot+SZ*.2f,1.1f,moon,.45f),go-.1f,fall+.5f,.6f);
            HcLamp(f.Hub($"Beam lamp {m}",foot+SZ*(tall+.5f)),c,moon,5,2.6f,go,end);
            // It comes down rocking: a slow swing from side to side that widens.
            Vector3 Where(float t)=>high.Lerp(low,Math.Min(1,t/fall))+across*(.6f*MathF.Sin(t*13+lane));
            var feather=HcTour(f,$"Feather {m}",Where,go,end);
            feather.Animate=(p,t)=>{var size=p.Node.Scale;p.Node.Basis=new Basis(cam,.6f*MathF.Cos(t*13+lane));p.Node.Scale=size;};
            feather.Sizes.AddRange([(0,.2f),(.1f,1.5f),(fall,1.5f),(fall+.2f,.4f)]);
            var o=Where(0);
            Piece Fe(Piece p)=>HcSpan(On(p,feather),go,end,.15f);
            Fe(f.Limb($"Shaft {m}",o-across*.8f+cam*.03f,o+across*.8f+cam*.03f,.05f,shaft,Surface.Ivory));
            // The vane: fourteen thin blades that overlap four deep, so that its edge is a curve and not a row of
            // lumps, narrow at the quill end and the tip, with three splits in it.
            for(int i=0;i<14;i++){
                float u=i/13f,blade=.66f*MathF.Pow(MathF.Sin(MathF.PI*(.08f+.86f*u)),.6f);
                Fe(f.Ovoid($"Vane {m}/{i}",o+across*(-.5f+1.25f*u)+SZ*.02f-cam*(.004f*i),cam,blade,.03f,i>=12?pale:white,Surface.Ivory)).Lavish=i%2==1&&n>0;
            }
            for(int i=0;i<3;i++)for(int k=-1;k<=1;k+=2)Fe(f.Limb($"Split {m}/{i}/{k}",o+across*(-.2f+.34f*i)+cam*.03f,o+across*(-.08f+.34f*i)+SZ*(k*.27f)+cam*.03f,.022f,moon*.6f,Surface.Runestone)).Lavish=k>0;
            for(int i=0;i<2;i++)Fe(f.Ovoid($"Down {m}/{i}",o-across*(.62f+.1f*i)+SZ*(.08f-.16f*i),cam,.2f,.05f,pale,Surface.Ivory)).Lavish=true;
            HcWake(f,$"Feather air {m}",u=>Where(u*fall),go,fall,4,.7f,pale,grime);
            HcBurst(c,HcWorld(m),born+touch,3,0);
            Brief(f.Light($"Brushed {m}",chest,2.2f,Colors.White.Lerp(moon,.4f),Surface.Starburst,.85f),touch-.02f,.24f,.3f);
            // What it sweeps off: five dark flecks at different heights, each falling as the feather passes it.
            for(int i=0;i<5;i++){
                float height=tall*(.9f-.18f*i),when=go+fall*(1-height/(tall+2.2f))*.9f+.05f;var from=foot+SZ*height+cam*.4f+across*(.3f*(i%2*2-1));var down=foot+cam*(.9f+.1f*i)+across*(.5f*(i%2*2-1))+SZ*.06f;
                var fleck=f.Ovoid($"Fleck {m}/{i}",from,SZ,.16f,.2f,grime,Surface.Runestone);Arc(fleck,from,down,.2f,6);Brief(fleck,when,.34f);fleck.GrowTo=.4f;fleck.Lavish=i%2==1;
                Brief(f.Light($"Gone {m}/{i}",down,.6f,pale,Surface.Starburst,.9f),when+.3f,.2f,.3f).Lavish=i%2==1;
            }
            var wash=f.Add($"Moon ring {m}",Shape.Torus,foot+SZ*(tall+.2f),.7f,.7f,pale,Surface.Plain,default,.7f);wash.Thickness=.03f;wash.Segments=26;Brief(wash,touch,.5f);wash.Travel=-SZ*(tall+.1f);
            Brief(f.Floor($"Moon ground {m}",foot+SZ*.1f,2.3f,moon,Surface.Sundial,.7f),touch,.8f,.3f).SpinDegreesPerSecond=40;
            var clean=f.Light($"Cleansed {m}",foot+SZ*1,1.8f,pale,Surface.Corona,.55f);Brief(clean,touch+.15f,.6f,.6f);clean.Travel=SZ*.5f;clean.Sparks=(pale,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+last-.45f;
    }

    // ── Laughing Hyena · Mockery · hypnotic wheel ────────────────────────────
    // A black wheel with a yellow spiral wound out from its middle is spun
    // up at the hyena's side and sent to hang before the target's face. It
    // turns, the foe's wits run out of its head in beads and wind into the
    // spiral, and the wheel rolls home with them.
    float F87HcMockery(Casting c)
    {
        Color black=Rgb(.08f,.07f,.06f),yellow=Rgb(1,.85f,.25f),bead=Rgb(.85f,.6f,1),pale=Rgb(1,.95f,.7f),murk=Rgb(.25f,.2f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.26f,go=last-fly-.1f,hang=go+fly,back=last+.4f,home=back+.3f,gone=home+.12f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        int m=c.Marks[0];var foot=HcFoot(c,m);var head=foot+SZ*SpEyes(m);
        var before=head-ahead*1.1f+cam*.3f;
        var outward=HcLob(hand,before,.6f);var homeward=HcLob(before,hand,.7f);
        Vector3 Where(float t)=>t<go?hand:t<hang?outward((t-go)/fly):t<back?before:homeward(Math.Min(1,(t-back)/(home-back)));
        HcCharge(f,c,hand,yellow,pale,go);
        var wheel=HcTour(f,"Wheel",Where,0,gone);
        // It faces the camera so that the spiral shows, and never stops turning.
        HcSpin(wheel,cam,-11);
        wheel.Sizes.AddRange([(0,.1f),(.25f,1),(hang,1.4f),(back,1.4f),(home,1),(gone,.3f)]);
        HcLamp(wheel,c,yellow,5.5f,3,.1f,gone);
        Piece Wl(Piece p,float from)=>HcSpan(On(p,wheel),from,gone,.12f);
        Wl(f.Ovoid("Disc",hand,cam,1.3f,.08f,black,Surface.Runestone),.04f);
        var rim=Wl(f.Add("Rim",Shape.Torus,hand,.66f,.66f,yellow,Surface.Bronze,Aim(cam)+new Vector3(90,0,0)),.06f);rim.Thickness=.045f;rim.Segments=30;
        // The spiral: fourteen lengths winding out from the middle, thicker as they go.
        Vector3 Coil(int j){float a=j*.75f,r=.04f+.042f*j;return hand+cam*.06f+(across*MathF.Cos(a)+SZ*MathF.Sin(a))*r;}
        for(int j=0;j<14;j++)Wl(f.Limb($"Spiral {j}",Coil(j),Coil(j+1),.05f+.004f*j,yellow,Surface.Bronze),.08f+.01f*j).Lavish=j%3==2;
        Wl(f.Ovoid("Boss",hand+cam*.08f,cam,.14f,.08f,pale,Surface.Bronze),.08f);
        HcWake(f,"Wheel out",outward,go,fly,5,.9f,pale,murk);
        HcWake(f,"Wheel home",homeward,back,home-back,5,.9f,bead,murk);
        HcBurst(c,HcWorld(m,1),born+last,5,14);
        Brief(f.Light("Dazed",head,3,Colors.White.Lerp(yellow,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        // The wits: six beads of unequal size that leave the head and wind in to the middle of the wheel.
        for(int i=0;i<6;i++){
            float big=.14f+.1f*MathF.Abs(MathF.Sin(i*2.1f)),start=last+.05f*i,over=.3f;
            var wit=f.Ovoid($"Wit {i}",head,SZ,big,big,i%2==0?bead:pale,Surface.Plasma,.95f);
            for(int j=0;j<=10;j++){float v=j/10f,a=i*1.1f+v*MathF.Tau*1.5f;wit.Path.Add(head.Lerp(before,v)+(across*MathF.Cos(a)+SZ*MathF.Sin(a))*(.5f*(1-v)));}
            wit.Duration=over;HcSpan(wit,start,start+over,.04f);wit.GrowTo=.4f;wit.Lavish=i%2==1;
        }
        // The foe's own eyes go to spirals: two small turning rings on the camera's side of its face.
        for(int k=-1;k<=1;k+=2)for(int i=0;i<2;i++){
            var spun=f.Add($"Spiral eye {k}/{i}",Shape.Torus,head+cam*.5f+across*(k*.16f),.05f+.05f*i,.05f+.05f*i,yellow,Surface.Plain,Aim(cam)+new Vector3(90+12*i,0,0),.9f);
            spun.Thickness=.018f;spun.Segments=14;spun.SpinDegreesPerSecond=k*(520-160*i);HcGrow(spun,last+.05f,.08f,last+.85f,.2f);spun.Lavish=i==1;
        }
        Brief(f.Floor("Mocked",foot+SZ*.1f,2.4f,yellow,Surface.Iris,.8f),last,.9f,.3f).SpinDegreesPerSecond=-200;
        Brief(f.Light("Home",hand,2.6f,Colors.White.Lerp(yellow,.4f),Surface.Starburst,.85f),home-.02f,.28f,.3f);
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Laughing Hyena · Howl · cackle and thrown spots ──────────────────────
    // The hyena cackles three times, each cackle a jagged yellow line that
    // jumps out of its mouth, and with each one spots fly off its coat.
    // Five spots land on every ally and stick, dark blotches turning like
    // thrown coins.
    float F87HcHowl(Casting c)
    {
        Color spot=Rgb(.2f,.13f,.07f),tawny=Rgb(.8f,.6f,.3f),yellow=Rgb(1,.88f,.3f),pale=Rgb(1,.96f,.7f),dust=Rgb(.45f,.36f,.22f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born;
        c.Beats(formed:born+.3f,act:hit-.55f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        var mouth=SpMouth(c);var self=W(c.Source-c.Centre);var flank=self+SZ*.9f+cam*.4f;
        float[] beats=[last-.58f,last-.42f,last-.26f];
        HcLamp(f.Hub("Cackle lamp",mouth),c,yellow,5.5f,2.8f,beats[0]-.05f,last+.2f);
        for(int b=0;b<3;b++){
            // The cackle: six crooked lengths that grow out of the mouth and are gone.
            var up=(ahead*.5f+SZ*.6f+across*(.3f*(b-1))).Normalized();var side=up.Cross(cam).Normalized();
            for(int j=0;j<6;j++){
                var from=mouth+up*(.3f*j)+side*(.2f*(j%2*2-1)*(j==0?0:1));var to=mouth+up*(.3f*(j+1))+side*(.2f*((j+1)%2*2-1));
                var jag=f.Limb($"Cackle {b}/{j}",from,to,.1f-.008f*j,j%2==0?yellow:pale,Surface.Plasma,.95f,j==5?Shape.Cone:Shape.Cylinder);Brief(jag,beats[b]+.012f*j,.2f);jag.Lavish=b!=2&&j%2==1;
            }
            Brief(f.Light($"Ha {b}",mouth,1.8f,Colors.White.Lerp(yellow,.4f),Surface.Starburst,.9f),beats[b]-.02f,.2f,.3f);
            var shake=f.Floor($"Shaking {b}",self+SZ*.1f,2.2f,tawny,Surface.Wave,.7f);Brief(shake,beats[b]+.02f,.45f,.3f);shake.GrowTo=2.8f+.5f*b;shake.Lavish=b<2;
        }
        for(int n=0;n<c.Marks.Length;n++){
            int m=c.Marks[n];var foot=HcFoot(c,m);var chest=HcChest(c,m);
            for(int s=0;s<5;s++){
                int lane=s+n*5;float big=.2f+.1f*MathF.Abs(MathF.Sin(lane*1.7f)),go=beats[s%3]+.02f*s,fly=last-go+.02f*s+.03f*n,end=go+fly+.55f;
                float a=s*MathF.Tau/5+n;var seat=chest+cam*.42f+(across*MathF.Cos(a)+SZ*MathF.Sin(a))*(.3f+.1f*(s%2));var from=flank+SpScatter(lane,.4f);
                var toss=HcLob(from,seat,.8f+.2f*(s%3));
                Vector3 Where(float t)=>t<fly?toss(t/fly):seat;
                var blot=HcTour(f,$"Spot {m}/{s}",Where,go,end);
                // Turns like a coin in the air, lies flat to the camera when it sticks.
                blot.Animate=(p,t)=>{float u=Math.Clamp(t/fly,0,1);var size=p.Node.Scale;p.Node.Basis=new Basis(SZ,(1-u)*MathF.Tau*2);p.Node.Scale=size;};
                blot.Sizes.AddRange([(0,.3f),(.06f,1),(fly,1.2f),(fly+.06f,1.5f),(fly+.14f,1.1f),(fly+.45f,1.1f),(fly+.55f,.3f)]);
                Piece Bl(Piece p)=>HcSpan(On(p,blot),go,end,.12f);
                // Two overlapping blotches make it uneven.
                Bl(f.Ovoid($"Blotch {m}/{s}",from,cam,big,.05f,spot,Surface.Runestone));
                Bl(f.Ovoid($"Blotch lobe {m}/{s}",from+across*(big*.3f)+SZ*(big*.2f),cam,big*.6f,.05f,spot,Surface.Runestone)).Lavish=s%2==1;
                Bl(f.Ovoid($"Blotch rim {m}/{s}",from-cam*.02f,cam,big*1.25f,.03f,tawny,Surface.Runestone)).Lavish=true;
                if(s==0)HcLamp(blot,c,yellow,3.6f,1.8f,.03f,fly+.3f);
                if(s%2==0)HcWake(f,$"Spot wake {m}/{s}",toss,go,fly,3,.5f,pale,dust);
                Brief(f.Light($"Stuck {m}/{s}",seat,.9f,pale,Surface.Starburst,.85f),go+fly-.02f,.16f,.3f).Lavish=s%2==1;
            }
            HcBurst(c,HcWorld(m),born+last,2,8);
            Brief(f.Light($"Spotted {m}",chest,2.2f,Colors.White.Lerp(yellow,.4f),Surface.Starburst,.85f),last-.02f,.24f,.3f);
            var wild=f.Light($"Wild {m}",foot+SZ*1,1.8f,yellow,Surface.Corona,.55f);Brief(wild,last+.1f,.6f,.6f);wild.Travel=SZ*.6f;wild.Sparks=(pale,30,.9f,1.1f);
            Brief(f.Floor($"Cackled {m}",foot+SZ*.1f,2.2f,tawny,Surface.Fracture,.7f),last,.8f,.3f);
        }
        f.Lasts(last+1.05f);
        return born+beats[0];
    }

    // ── Jungle Tiger · Howl · roared stripes ─────────────────────────────────
    // The tiger roars three hoops of gold, each crossed by eight black
    // stripes, that widen over the party. As the last one passes, three
    // black stripes with pointed ends slap onto the side of every ally and
    // lie there like a tiger's own.
    float F88HcHowl(Casting c,bool study=false)
    {
        Color gold=Rgb(1,.72f,.2f),black=Rgb(.06f,.05f,.04f),pale=Rgb(1,.92f,.6f),amber=Rgb(.9f,.45f,.1f),dust=Rgb(.45f,.34f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born;
        c.Beats(formed:born+.34f,act:hit-.5f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        var mouth=SpMouth(c);var self=W(c.Source-c.Centre);var heart=self+SZ*1.1f;
        if(study){
            Brief(f.Light("Inhale",mouth,1.97f,gold,Surface.Smoke,.78f),0,.57f,.19f);
            for(int i=0;i<5;i++){
                var ray=across.Rotated(SZ,i*1.2566f);
                Brief(f.Streak("Air",mouth+ray*1.53f,mouth+ray*.72f,.23f,pale,.79f),.04f*i,.33f).Travel=-ray*.78f;
            }
            Brief(f.Floor("Recovery",self+SZ*.1f,3.1f,pale,Surface.Wave,.95f),last+.28f,.59f,.11f);
        }
        float[] beats=[last-.52f,last-.27f,last];
        HcLamp(f.Hub("Roar lamp",mouth),c,gold,6.5f,3,beats[0]-.05f,last+.3f);
        for(int b=0;b<3;b++){
            // A hoop on a carrier that swells, so that the stripes ride outward with the gold.
            float span=.5f,reach=(c.Spread+2)/.7f;
            var hoop=f.Hub($"Roar {b}",heart);hoop.StartAt=beats[b];hoop.Sizes.AddRange([(0,1),(span,reach)]);HcSpin(hoop,SZ,b%2==0?1.2f:-1.2f);
            var band=HcSpan(On(f.Add($"Gold hoop {b}",Shape.Torus,heart,.7f,.7f,b==2?pale:gold,Surface.Mint),hoop),beats[b],beats[b]+span,.25f);band.Thickness=.035f;band.Segments=40;
            for(int i=0;i<8;i++){
                float a=i*MathF.Tau/8;var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var stripe=HcSpan(On(f.Limb($"Hoop stripe {b}/{i}",heart+radial*.7f-SZ*.05f,heart+radial*.7f+SZ*.07f+new Vector3(-radial.Y,radial.X,0)*.06f,.05f,black,Surface.Runestone,kind:Shape.Cone),hoop),beats[b],beats[b]+span,.25f);stripe.Lavish=i%2==1||b<2;
            }
            Brief(f.Light($"Roar flash {b}",mouth,b==2?2.6f:1.9f,Colors.White.Lerp(gold,.4f),Surface.Starburst,.9f),beats[b]-.02f,.22f,.3f);
            var shake=f.Floor($"Roar ground {b}",self+SZ*.1f,2.4f,amber,Surface.Wave,.7f);Brief(shake,beats[b]+.02f,.5f,.3f);shake.GrowTo=3+b;shake.Lavish=b<2;
        }
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);float land=last+.03f*n,end=land+.7f,tall=SpEyes(m);
            // Three stripes of two lengths each, pointed at both ends, on the camera's side of the body.
            for(int s=0;s<3;s++){
                float z=tall*(.75f-.22f*s);var seat=foot+SZ*z+cam*.42f;var from=seat+cam*1.4f+SZ*.4f;
                var slap=f.Hub($"Stripe {m}/{s}",seat);slap.StartAt=land-.1f+.04f*s;slap.Path.AddRange([from,seat,seat]);slap.PathAt.AddRange([0,.1f,end-land]);
                slap.Sizes.AddRange([(0,.6f),(.1f,1.3f),(.18f,1),(end-land-.1f,1),(end-land,.4f)]);
                Vector3[] bow=[seat-across*.42f+SZ*.12f,seat+SZ*(-.04f+.03f*s),seat+across*.42f+SZ*.1f];
                for(int j=0;j<2;j++){
                    var bar=f.Limb($"Stripe bar {m}/{s}/{j}",bow[1],bow[j*2],.14f-.02f*s,black,Surface.Runestone,kind:Shape.Cone);HcSpan(On(bar,slap),land-.1f+.04f*s,end,.2f);
                }
                HcSpan(On(f.Ovoid($"Stripe belly {m}/{s}",bow[1],cam,.15f-.02f*s,.1f,black,Surface.Runestone),slap),land-.1f+.04f*s,end,.2f).Lavish=s==2;
                Brief(f.Light($"Slap {m}/{s}",seat,.9f,pale,Surface.Starburst,.85f),land+.04f*s-.02f,.16f,.3f).Lavish=s!=0;
            }
            var coat=f.Ovoid($"Gold coat {m}",chest+cam*.3f,cam,1.1f,.06f,gold,Surface.Plasma,.4f);HcGrow(coat,land-.05f,.1f,end,.25f);
            HcBurst(c,HcWorld(m),born+land,3,8);
            Brief(f.Light($"Striped {m}",chest,2.4f,Colors.White.Lerp(gold,.4f),Surface.Starburst,.9f),land-.02f,.24f,.3f);
            var kick=f.Light($"Raised dust {m}",foot+SZ*.25f,1.2f,dust,Surface.Smoke,.5f);Brief(kick,land,.6f,.5f);kick.Travel=SZ*.4f;kick.GrowTo=1.8f;kick.Blend=Blend.Alpha;
            var fierce=f.Light($"Fierce {m}",foot+SZ*1,1.8f,gold,Surface.Corona,.55f);Brief(fierce,land+.12f,.6f,.6f);fierce.Travel=SZ*.6f;fierce.Sparks=(pale,30,.9f,1.1f);
            if(study){
                if(JungleStudy?.Focused.Contains(m)==true)
                    Brief(f.Light("Second focus",chest+SZ*.98f,2.41f,pale,Surface.Starburst,.93f),land+.26f,.48f,.19f);
                if(JungleStudy?.Awakened==true)
                    Brief(f.Floor("Extra bar",foot+SZ*.13f,2.84f,amber,Surface.Wave,.95f),land+.36f,.47f,.19f);
            }
            Brief(f.Floor($"Roared {m}",foot+SZ*.1f,2.2f,amber,Surface.Sundial,.7f),land,.8f,.3f).SpinDegreesPerSecond=60;
        }
        f.Lasts(last+1.05f);
        return born+beats[0];
    }

    // ── Sea Serpent · Spark · water trident ──────────────────────────────────
    // The serpent spits a trident made of sea water: a long shaft, a cross
    // piece and three barbed tines, with a collar of foam where they join.
    // It is driven into the target and falls apart in a sheet of spray.
    float F89HcTrident(Casting c)
    {
        Color water=Rgb(.12f,.66f,.72f),lit=Rgb(.6f,.94f,.96f),foam=Rgb(.62f,.64f,.64f),deep=Rgb(.04f,.26f,.36f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.24f,go=last-fly;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var mouth=SpMouth(c)+ahead*.5f;
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var way=(chest-mouth).Normalized();var span=way.Cross(cam).Normalized();
        var course=HcBend(mouth,chest-way*1.9f,SZ*.25f);
        HcCharge(f,c,hand,water,lit,go);
        var fork=HcRide(f,"Trident",course,.06f,go,fly,way,5);
        fork.Sizes.AddRange([(0,.1f),(.2f,1.5f),(go-.06f,1.65f),(last-.06f,2)]);
        HcLamp(fork,c,water,6.5f,3.8f,.1f,last-.06f);
        Piece Tr(Piece p,float from=.06f)=>HcSpan(On(p,fork),from,last,.03f);
        Tr(f.Limb("Shaft",mouth-way*1.3f,mouth+way*.3f,.14f,water,Surface.Mint));
        Tr(f.Limb("Butt",mouth-way*1.3f,mouth-way*1.6f,.16f,deep,Surface.Mint,kind:Shape.Cone),.08f);
        Tr(f.Limb("Cross piece",mouth+way*.3f-span*.42f,mouth+way*.3f+span*.42f,.13f,water,Surface.Mint),.09f);
        for(int i=-1;i<=1;i++){
            var rootAt=mouth+way*.3f+span*(i*.4f);float reach=i==0?.95f:.7f;
            Tr(f.Limb($"Tine {i}",rootAt,rootAt+way*reach,.16f,i==0?lit:water,Surface.Mint,kind:Shape.Cone),.1f+.02f*(i+1));
            for(int k=-1;k<=1;k+=2)if(i==0||k==i)Tr(f.Limb($"Barb {i}/{k}",rootAt+way*(reach*.7f),rootAt+way*(reach*.4f)+span*(k*.16f),.07f,lit,Surface.Mint,kind:Shape.Cone),.14f).Lavish=i!=0;
        }
        for(int i=0;i<4;i++){float a=i*MathF.Tau/4;Tr(f.Ovoid($"Collar {i}",mouth+way*.25f+(span*MathF.Cos(a)+way.Cross(span)*MathF.Sin(a))*.14f,SZ,.24f-.03f*(i%2),.2f,foam,Surface.Ivory),.1f).Lavish=i%2==1;}
        var sheen=Tr(f.Limb("Sheen",mouth-way*1.3f,mouth+way*1.2f,.4f,lit,Surface.Plasma,.3f),.1f);sheen.UvScroll=new(0,3);sheen.Sparks=(lit,36,1.6f,1.1f);
        HcWake(f,"Trident spray",course,go,fly,6,.9f,lit,deep);
        HcBurst(c,HcWorld(m),born+last,5,20);
        Brief(f.Light("Driven in",chest,3.1f,Colors.White.Lerp(water,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        // The sheet: a fan of nine drops upward and out, the three tines left standing a moment, and a pool.
        for(int i=0;i<9;i++){
            float a=Mathf.DegToRad(-80+20*i);var up=span*MathF.Sin(a)+SZ*MathF.Cos(a);
            var drop=f.Ovoid($"Sheet {i}",chest,up,.14f+.05f*(i%3),.3f,i%2==0?water:lit,Surface.Mint);
            drop.Path.AddRange([chest,chest+up*(1.2f+.2f*(i%2)),chest+up*1.4f-SZ*1.3f]);Brief(drop,last+.008f*i,.5f);drop.Lavish=i%2==1;
        }
        for(int i=-1;i<=1;i++){var left1=f.Limb($"Standing tine {i}",chest-way*.6f+span*(i*.4f),chest+span*(i*.3f),.14f,water,Surface.Mint,kind:Shape.Cone);HcSpan(left1,last,last+.3f,.2f);left1.Lavish=i!=0;}
        Brief(f.Floor("Sea pool",foot+SZ*.1f,2.5f,water,Surface.Accretion,.8f),last,.85f,.3f).SpinDegreesPerSecond=70;
        var wet=f.Floor("Soaked",foot+SZ*.08f,3,deep,Surface.Veil,.55f);wet.Blend=Blend.Alpha;Brief(wet,last,.85f,.4f);
        for(int i=0;i<3;i++){var mist=f.Light($"Sea mist {i}",chest+SpScatter(i,.35f),1.4f,lit,Surface.Smoke,.5f);Brief(mist,last+.05f*i,.7f,.5f);mist.Travel=SZ*.6f;mist.GrowTo=1.8f;mist.Lavish=i==1;}
        f.Lasts(last+.95f);
        return born+go;
    }
}
