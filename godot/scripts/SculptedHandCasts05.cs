using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17. This file: the Thorn Satyr's ram horn and drinking horn,
// the Sunscale Raptor's tail fan and sun disc, the Scarlet Inquisitor's hood and morning star, and the Stone
// Basilisk's eye and gravel.
public partial class Valley
{
    static Sculptor[] HandCasts05Table()=>[
        new("kind:20:0","coiled ram horn",(v,c)=>v.F20HcRamHorn(c),.06f),
        new("shelf:hand:kind:20:1:Drain","drinking horn",(v,c)=>v.F20HcSpiritTap(c),.06f),
        new("kind:21:1:Gust","tail fan and wind crescents",(v,c)=>v.F21HcGust(c),.1f),
        new("shelf:hand:kind:21:1:Volley","sun disc and spikes",(v,c)=>v.F21HcSunSpikes(c),.1f),
        new("kind:23:0","empty hood",(v,c)=>v.F23HcHood(c),.06f),
        new("kind:23:1:Nova","morning star",(v,c)=>v.F23HcMorningStar(c),.16f),
        new("kind:26:0","lidded eye",(v,c)=>v.F26HcStoneGaze(c),.06f),
        new("kind:26:1:Strip","mouthful of gravel",(v,c)=>v.F26HcStoneSpit(c),.1f)];

    // ── Thorn Satyr · Hex · coiled ram horn ──────────────────────────────────
    // A ram's horn, wound in a tightening coil and smoking violet from its
    // open end, is thrown turning like a drill. It breaks on the target into
    // three curved pieces and leaves a cloven hoofprint burning under it.
    float F20HcRamHorn(Casting c)
    {
        Color horn=Rgb(.55f,.45f,.32f),dark=Rgb(.3f,.22f,.15f),violet=Rgb(.7f,.35f,1),pale=Rgb(.9f,.75f,1),murk=Rgb(.2f,.1f,.32f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.26f,go=last-fly;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var course=HcBend(hand,chest,SZ*.6f+left*.5f);
        HcCharge(f,c,hand,violet,pale,go);
        var coil=HcRide(f,"Horn",course,.05f,go,fly,ahead,14);
        coil.Sizes.AddRange([(0,.1f),(.22f,1.1f),(go-.05f,1.2f),(last-.05f,1.4f)]);
        HcLamp(coil,c,violet,5.5f,3.2f,.1f,last-.05f);
        Piece H(Piece p,float from=.05f)=>HcSpan(On(p,coil),from,last,.03f);
        // Nine lengths along a coil that tightens toward the point, thick at the open end.
        Vector3 Coil(int i){float a=i*.85f,r=.42f*(1-i/11f);return hand+ahead*(-.55f+.15f*i)+(SZ*MathF.Cos(a)+left*MathF.Sin(a))*r;}
        for(int i=0;i<9;i++){
            float wide=.36f-.032f*i;
            H(f.Limb($"Horn length {i}",Coil(i),Coil(i+1),wide,i%2==0?horn:dark,Surface.Ivory,kind:i==8?Shape.Cone:Shape.Cylinder),.05f+.015f*i);
            if(i>0)H(f.Ovoid($"Horn ridge {i}",Coil(i),SZ,wide+.05f,wide+.05f,dark,Surface.Ivory),.05f+.015f*i).Lavish=i%2==0;
        }
        H(f.Ovoid("Horn mouth",Coil(0),ahead,.3f,.12f,murk,Surface.Runestone),.06f);
        for(int i=0;i<2;i++){
            var plume=H(f.Limb($"Smoulder {i}",Coil(0),Coil(0)-ahead*(.7f+.4f*i)+SZ*(.2f*i),.34f-.08f*i,i==0?violet:pale,Surface.Plasma,.55f,Shape.Cone),.1f);
            plume.UvScroll=new(0,3);if(i==0)plume.Sparks=(pale,36,1.5f,1.1f);
        }
        HcWake(f,"Violet smoke",course,go,fly,6,1,violet,murk);
        HcBurst(c,HcWorld(m),born+last,5,18);
        Brief(f.Light("Horn burst",chest,3,Colors.White.Lerp(violet,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        for(int k=0;k<3;k++){
            float a=k*MathF.Tau/3+.5f;var to=foot+new Vector3(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.15f);
            for(int j=0;j<2;j++){
                var piece=f.Limb($"Broken horn {k}/{j}",chest+SZ*(.14f*j),chest+SZ*(.14f*j)+new Vector3(.3f*MathF.Cos(a+j),.3f*MathF.Sin(a+j),.12f),.26f-.06f*j,j==0?horn:dark,Surface.Ivory,kind:j==1?Shape.Cone:Shape.Cylinder);
                Arc(piece,chest,to+SZ*(.1f*j),.6f,7);piece.Path.Add(to+SZ*(.1f*j));piece.Origin=to+SZ*(.1f*j);piece.Duration=.24f;HcSpan(piece,last,last+.7f,.2f);piece.SwingDegrees=300;piece.Lavish=k==2;
            }
        }
        // The hoofprint: two halves side by side, burning at their edges.
        for(int k=-1;k<=1;k+=2){
            var half=f.Ovoid($"Hoof half {k}",foot+left*(k*.24f)+SZ*.07f,SZ,.42f,.1f,murk,Surface.Runestone);HcGrow(half,last+.03f,.08f,last+.8f,.25f);
            var burn=f.Floor($"Hoof burn {k}",foot+left*(k*.24f)+SZ*.1f,.75f,violet,Surface.Corona,.8f);Brief(burn,last+.03f,.75f,.5f);
        }
        for(int i=0;i<3;i++){
            var rise=f.Add($"Smoke ring {i}",Shape.Torus,foot+SZ*.3f,.7f,.7f,i==1?pale:violet,Surface.Plain,default,.65f);
            rise.Thickness=.035f;rise.Segments=26;Brief(rise,last+.08f*i,.5f);rise.Travel=SZ*(SpEyes(m)+.2f);rise.Lavish=i!=1;
            var fume=f.Light($"Hex smoke {i}",chest+SpScatter(i,.35f),1.4f,i==1?pale:violet,Surface.Smoke,.5f);Brief(fume,last+.05f*i,.75f,.5f);fume.Travel=SZ*.7f;fume.GrowTo=1.9f;fume.Lavish=i==2;
        }
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Thorn Satyr · Spirit Tap · drinking horn ─────────────────────────────
    // The satyr holds out a red drinking horn banded in gold. Three wisps
    // with trailing tails are drawn off the target and wind across into its
    // mouth, the horn fills with light and is tipped back.
    float F20HcSpiritTap(Casting c)
    {
        Color red=Rgb(.78f,.16f,.12f),gold=Rgb(1,.8f,.3f),wispc=Rgb(1,.92f,.7f),pit=Rgb(.12f,.03f,.03f),murk=Rgb(.3f,.08f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,call=last-.4f,home=last+.5f,gone=home+.25f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        HcCharge(f,c,hand,red,gold,call);
        Vector3[] spine=[hand-ahead*.55f-SZ*.5f,hand-ahead*.3f-SZ*.32f,hand+ahead*.05f-SZ*.08f,hand+ahead*.45f+SZ*.24f];
        var lip=spine[3];var bore=(spine[3]-spine[2]).Normalized();
        var cup=f.Hub("Horn",hand);
        cup.Hinge=left;cup.Turn.AddRange([(0,25),(.25f,0),(home,0),(home+.14f,-55),(gone,-50)]);
        cup.Sizes.AddRange([(0,.1f),(.25f,1.3f),(home,1.3f),(home+.1f,1.4f),(gone,.4f)]);
        HcLamp(cup,c,gold,5,2.6f,last,gone);
        Piece K(Piece p,float from)=>HcSpan(On(p,cup),from,gone,.12f);
        for(int i=0;i<3;i++){
            K(f.Limb($"Horn wall {i}",spine[i],spine[i+1],.2f+.15f*i,red,Surface.Mint,kind:i==0?Shape.Cone:Shape.Cylinder),.03f*i).Euler+=i==0?new Vector3(180,0,0):default;
            K(f.Ovoid($"Horn swell {i}",spine[i+1],SZ,.24f+.15f*i,.24f+.15f*i,red,Surface.Mint),.03f*i);
            if(i>0){var band=K(f.Add($"Band {i}",Shape.Torus,spine[i],.13f+.08f*i,.13f+.08f*i,gold,Surface.Bronze,Aim(spine[i+1]-spine[i])+new Vector3(90,0,0)),.06f*i);band.Thickness=.04f;}
        }
        var rim=K(f.Add("Rim",Shape.Torus,lip+bore*.06f,.26f,.26f,gold,Surface.Bronze,Aim(bore)+new Vector3(90,0,0)),.1f);rim.Thickness=.05f;
        K(f.Ovoid("Bore",lip+bore*.05f,bore,.44f,.1f,pit,Surface.Runestone),.1f);
        var fill=K(f.Light("Fill",lip+bore*.1f,1.2f,wispc,Surface.Corona,.7f),last+.3f);fill.Sparks=(wispc,36,1.1f,1.1f);
        // The pull, before anything comes: a thread and rings that close on the horn.
        Brief(f.Streak("Thread",lip,chest,.14f,red,.6f,Surface.Slipstream),call,last-call+.5f,.6f);
        for(int i=0;i<3;i++){
            var draw=f.Add($"Draw {i}",Shape.Torus,lip+bore*.5f,1,1,i==1?gold:red,Surface.Plain,Aim(bore)+new Vector3(90,0,0),.7f);
            draw.Thickness=.03f;draw.Segments=26;Brief(draw,call+.12f*i,.34f);draw.GrowTo=.2f;draw.Lavish=i!=1;
        }
        HcBurst(c,HcWorld(m),born+last,5,14);
        Brief(f.Light("Tapped",chest,3,Colors.White.Lerp(red,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        Brief(f.Floor("Tapped ground",foot+SZ*.1f,2.4f,red,Surface.Accretion,.75f),last,.9f,.3f).SpinDegreesPerSecond=-170;
        for(int i=0;i<3;i++){
            int lane=i;float off=last+.05f*i,over=.36f+.05f*i,big=i==1?1.25f:i==0?.9f:1;
            var bend=left*(.9f*(i-1))+SZ*(.9f-.3f*i);
            Vector3 Where(float t)=>chest.Lerp(lip+bore*.15f,Math.Min(1,t/over))+bend*MathF.Sin(Math.Min(1,t/over)*MathF.PI)+SZ*(.12f*MathF.Sin(t*20+lane));
            var wisp=HcTour(f,$"Wisp {i}",Where,off,off+over+.05f,ahead);
            wisp.Sizes.AddRange([(0,.3f*big),(.08f,big),(over-.06f,big*.8f),(over+.05f,.1f)]);
            Piece Wp(Piece p)=>HcSpan(On(p,wisp),off,off+over+.05f,.04f);
            var head=Wp(f.Ovoid($"Wisp head {i}",chest,ahead,.34f,.4f,wispc,Surface.Plasma,.95f));if(i==1)head.Sparks=(wispc,36,1.2f,1.1f);
            Wp(f.Limb($"Wisp tail {i}",chest-ahead*.1f,chest-ahead*.95f,.3f,wispc,Surface.Plasma,.7f,Shape.Cone)).UvScroll=new(0,3);
            Wp(f.Light($"Wisp light {i}",chest,1.2f,gold,Surface.Corona,.55f));
            if(i==1)HcLamp(wisp,c,wispc,4.5f,2.6f,.02f,over);
            HcWake(f,$"Wisp trail {i}",u=>Where(u*over),off,over,4,.6f,wispc,murk);
        }
        Brief(f.Light("Drunk",lip,2.4f,Colors.White.Lerp(gold,.4f),Surface.Starburst,.85f),home-.02f,.28f,.3f);
        f.Lasts(last+1.05f);
        return born+call;
    }

    // ── Sunscale Raptor · Gust · tail fan and wind crescents ─────────────────
    // Five yellow tail feathers open into a fan beside the raptor and whip
    // forward. The stroke throws a curved blade of wind at every foe, thick
    // in the middle and fine at its horns, and loose feathers follow it.
    float F21HcGust(Casting c)
    {
        Color plume=Rgb(1,.82f,.2f),tipc=Rgb(1,.5f,.12f),quill=Rgb(.62f,.58f,.48f),wind=Rgb(1,.96f,.7f),dust=Rgb(.45f,.38f,.22f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,whip=last-.3f,fly=.26f,go=last-fly;
        c.Beats(formed:born+.32f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        var root=hand-ahead*.5f+cam*.5f-SZ*.3f;
        HcCharge(f,c,hand,plume,wind,whip);
        HcLamp(f.Hub("Fan lamp",root+SZ*1),c,plume,5.5f,2.8f,.15f,last);
        // The fan stands in the plane the camera looks across, so that all five feathers show.
        for(int i=0;i<5;i++){
            float open=-50+25*i;
            var feather=f.Hub($"Feather {i}",root);
            feather.Hinge=left;feather.Turn.AddRange([(0,0),(.1f+.03f*i,0),(.3f+.03f*i,open),(whip-.05f,open-18),(whip+.07f,open+62),(whip+.3f,open+50)]);
            Piece F(Piece p)=>HcSpan(On(p,feather),.08f+.03f*i,last+.2f,.2f);
            F(f.Limb($"Quill {i}",root,root+SZ*1.9f,.07f,quill,Surface.Ivory));
            for(int j=0;j<4;j++){
                float z=.6f+.36f*j,w=.5f-.07f*MathF.Abs(j-1.5f);
                F(f.Ovoid($"Vane {i}/{j}",root+SZ*z,left,w,.06f,j==3?tipc:plume,Surface.Mint)).Lavish=j==1;
            }
        }
        Brief(f.Light("Whip",root+SZ*1.2f+ahead*.6f,3,Colors.White.Lerp(plume,.4f),Surface.Starburst,.85f),whip+.03f,.26f,.3f);
        for(int n=0;n<c.Marks.Length;n++){
            int m=c.Marks[n];var chest=HcChest(c,m);var foot=HcFoot(c,m);
            var from=root+SZ*1+ahead*.9f;var past=chest+(chest-from).Normalized()*1.6f;float land=last+.02f*n;
            float span=fly*(past-from).Length()/Math.Max(.1f,(chest-from).Length());
            Vector3 Way(float u)=>from.Lerp(past,u);
            var blade=HcRide(f,$"Crescent {m}",Way,go-.02f,go+.02f*n,span,ahead);
            blade.Sizes.AddRange([(0,.3f),(.1f,1),(span,1.25f),(span+.05f,.6f)]);
            HcLamp(blade,c,wind,4.5f,2.6f,.02f,span);
            float[] wide=[.08f,.2f,.3f,.3f,.2f,.08f];
            Vector3 Horn(int j){float a=Mathf.DegToRad(-72+28.8f*j);return from-ahead*.9f+ahead*(.9f*MathF.Cos(a))+SZ*(.9f*MathF.Sin(a));}
            for(int j=0;j<5;j++){
                var part=f.Limb($"Crescent {m}/{j}",Horn(j),Horn(j+1),(wide[j]+wide[j+1])*.5f,j==2?wind:plume,Surface.Mint,kind:j==0||j==4?Shape.Cone:Shape.Cylinder);
                if(j==0)part.Euler+=new Vector3(180,0,0);
                HcSpan(On(part,blade),go-.02f,go+.02f*n+span+.05f,.05f);
            }
            var edge=HcSpan(On(f.Streak($"Crescent edge {m}",Horn(0),Horn(5),.5f,wind,.6f,Surface.Edge),blade),go,go+.02f*n+span+.05f,.05f);edge.Lavish=n%2==1;
            HcWake(f,$"Cut air {m}",Way,go+.02f*n,span,5,.9f,wind,dust);
            HcBurst(c,HcWorld(m),born+land,4,12);
            Brief(f.Light($"Cut {m}",chest,2.4f,Colors.White.Lerp(plume,.35f),Surface.Starburst,.9f),land-.02f,.24f,.3f);
            var slash=f.Limb($"Slash {m}",chest+SZ*.7f-ahead*.2f,chest-SZ*.7f+ahead*.2f,.1f,wind,Surface.Plasma,.9f,Shape.Cone);HcGrow(slash,land,.05f,land+.45f,.25f);
            for(int i=0;i<3;i++){
                var down=f.Ovoid($"Loose feather {m}/{i}",chest,ahead,.16f,.5f,i==1?tipc:plume,Surface.Mint);
                Arc(down,chest+SpScatter(i,.3f),foot+ahead*(.8f+.4f*i)+SpScatter(i+n,.6f)+SZ*.1f,.7f,7);Brief(down,land+.03f*i,.6f);down.SwingDegrees=300;down.Lavish=i!=1;
            }
            var puff=f.Light($"Blown dust {m}",foot+SZ*.3f,1.3f,dust,Surface.Smoke,.5f);Brief(puff,land,.6f,.5f);puff.Travel=ahead*1.3f+SZ*.4f;puff.GrowTo=1.9f;puff.Blend=Blend.Alpha;
        }
        f.Lasts(last+1.05f);
        return born+whip;
    }

    // ── Sunscale Raptor · Sun Spikes · sun disc and spikes ───────────────────
    // A gold disc with six long spikes round its rim turns over the raptor.
    // Three spikes leave it and stand quivering in the enemy, the disc turns
    // and the other three follow.
    float F21HcSunSpikes(Casting c)
    {
        Color gold=Rgb(1,.8f,.25f),pale=Rgb(1,.95f,.7f),amber=Rgb(.9f,.5f,.1f),dusk=Rgb(.45f,.3f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.2f;
        c.Beats(formed:born+.3f,act:hit-.42f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        var hub=hand+SZ*1.3f-ahead*.3f;
        HcCharge(f,c,hand,gold,pale,last-.44f);
        var disc=f.Hub("Disc",hub);HcSpin(disc,cam,2.4f);
        disc.Sizes.AddRange([(0,.1f),(.26f,1),(last+.1f,1),(last+.35f,.2f)]);
        HcLamp(disc,c,gold,8,3.2f,.1f,last+.2f);
        Piece D(Piece p,float from,float to)=>HcSpan(On(p,disc),from,to,.06f);
        D(f.Ovoid("Plate",hub,cam,1.3f,.14f,gold,Surface.Bronze),.02f,last+.35f);
        D(f.Ovoid("Boss",hub+cam*.09f,cam,.5f,.22f,pale,Surface.Bronze),.06f,last+.35f);
        var hoop=D(f.Add("Disc rim",Shape.Torus,hub,.66f,.66f,amber,Surface.Bronze,Aim(cam)+new Vector3(90,0,0)),.04f,last+.35f);hoop.Thickness=.06f;hoop.Segments=30;
        var blaze=D(f.Light("Disc blaze",hub,3,gold,Surface.Corona,.5f),.1f,last+.3f);blaze.Sparks=(pale,36,1.5f,1.1f);
        for(int wave=0;wave<2;wave++)for(int i=0;i<3;i++){
            int m=c.Marks[(i+wave)%c.Marks.Length];var chest=HcChest(c,m)+SZ*(.2f*(i-1));var foot=HcFoot(c,m);
            float land=wave==0?last-.22f+.04f*i:last+.04f*i,go=land-fly,held=land+.4f;
            float a=(i*2+wave)*MathF.Tau/6;var dir=SZ*MathF.Cos(a)+across*MathF.Sin(a);
            // On the rim until it goes.
            D(f.Limb($"Rim spike {wave}/{i}",hub+dir*.6f,hub+dir*1.55f,.24f,gold,Surface.Mint,kind:Shape.FacetedBlade),.1f+.03f*(i*2+wave),go);
            var from=hub+dir*1.05f;var way=(chest-from).Normalized();var stuck=chest-way*.45f;
            var spike=f.Limb($"Spike {wave}/{i}",from-way*.55f,from+way*.55f,.26f,gold,Surface.Mint,kind:Shape.FacetedBlade);
            spike.Path.AddRange([from,stuck,stuck]);spike.PathAt.AddRange([0,fly,held-go]);HcSpan(spike,go,held,.2f);
            var streak=f.Streak($"Spike light {wave}/{i}",from,stuck,.34f,pale,.6f,Surface.Slipstream);Brief(streak,go+.04f,.3f,.5f);streak.Lavish=i!=1;
            Brief(f.Light($"Loosed {wave}/{i}",from,1.6f,pale,Surface.Starburst,.9f),go-.02f,.18f,.3f).Lavish=i!=1;
            HcWake(f,$"Spike wake {wave}/{i}",u=>from.Lerp(stuck,u),go,fly,3,.7f,pale,dusk);
            if(wave==1||i==0)HcBurst(c,HcWorld(m),born+land,4,wave==1?14:6);
            Brief(f.Light($"Pinned {wave}/{i}",chest,2,Colors.White.Lerp(gold,.35f),Surface.Starburst,.95f),land-.02f,.22f,.3f);
            var jolt=f.Add($"Pin ring {wave}/{i}",Shape.Torus,chest,.35f,.35f,pale,Surface.Plain,Aim(way)+new Vector3(90,0,0),.85f);jolt.Thickness=.05f;jolt.Segments=22;Brief(jolt,land,.3f);jolt.GrowTo=3;jolt.Lavish=wave==0;
            var burn=f.Light($"Spike burning {wave}/{i}",stuck,1.1f,gold,Surface.Corona,.6f);HcSpan(burn,land,held,.2f);burn.Lavish=i!=1;
        }
        foreach(int m in c.Marks)Brief(f.Floor($"Sunstruck {m}",HcFoot(c,m)+SZ*.1f,2.4f,gold,Surface.Sundial,.8f),last,.8f,.3f).SpinDegreesPerSecond=100;
        f.Lasts(last+1.05f);
        return born+last-.44f;
    }

    // ── Scarlet Inquisitor · Hex · empty hood ────────────────────────────────
    // A red hood with nothing in it but darkness and two gold eyes leaves the
    // inquisitor and comes to hang before the target. The eyes flare, two
    // rays go into the foe and a red cross is left burning on its chest.
    float F23HcHood(Casting c)
    {
        Color cloth=Rgb(.8f,.1f,.1f),shade=Rgb(.45f,.05f,.06f),black=Rgb(.03f,.01f,.02f),gold=Rgb(1,.85f,.35f),ash=Rgb(.3f,.08f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.22f,go=last-.36f,gone=last+.45f;
        c.Beats(formed:born+.26f,act:hit-.14f,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var face=(ahead*.75f+cam*.65f).Normalized();var wide=HcAcross(face);
        var hover=chest-ahead*1.25f+cam*.35f+SZ*.45f;
        var course=HcLob(hand,hover,.4f);
        HcCharge(f,c,hand,cloth,gold,go);
        var hood=HcRide(f,"Hood",course,.04f,go,fly);
        hood.Sizes.AddRange([(0,.1f),(.2f,1.1f),(go+fly-.04f,1.35f),(last-.04f,1.5f),(gone-.14f,1.4f),(gone-.04f,.3f)]);
        HcLamp(hood,c,gold,5,2.8f,.1f,gone-.04f);
        Piece K(Piece p,float from=.04f)=>HcSpan(On(p,hood),from,gone,.12f);
        K(f.Limb("Cowl",hand+face*.12f,hand-face*.8f+SZ*.5f,1.05f,cloth,Surface.Folio,kind:Shape.Cone));
        K(f.Limb("Peak",hand-face*.55f+SZ*.36f,hand-face*1.05f+SZ*.1f,.34f,shade,Surface.Folio,kind:Shape.Cone),.08f);
        var hem=K(f.Add("Hem",Shape.Torus,hand+face*.13f,.52f,.52f,shade,Surface.Folio,Aim(face)+new Vector3(90,0,0)),.06f);hem.Thickness=.07f;hem.Segments=26;
        K(f.Ovoid("Nothing",hand+face*.06f,face,.94f,.3f,black,Surface.Runestone),.06f);
        K(f.Ovoid("Mantle",hand-SZ*.5f-face*.2f,SZ,1.15f,.36f,cloth,Surface.Folio),.08f);
        for(int i=0;i<3;i++)K(f.Limb($"Tatter {i}",hand-SZ*.55f+wide*(.36f*(i-1))-face*.2f,hand-SZ*(1.2f+.15f*(i%2))+wide*(.42f*(i-1))-face*.3f,.36f,i==1?cloth:shade,Surface.Folio,kind:Shape.Cone),.1f+.02f*i).Lavish=i==1;
        for(int k=-1;k<=1;k+=2){
            var eye=hand+face*.24f+wide*(k*.17f)+SZ*.04f;
            K(f.Ovoid($"Eye {k}",eye,face,.26f,.08f,gold,Surface.Plasma,.95f),.12f);
            K(f.Light($"Eye glow {k}",eye+face*.04f,.5f,gold,Surface.Corona,.9f),.12f);
        }
        HcWake(f,"Hood wake",course,go,fly,5,1,cloth,ash);
        // The glare.
        var from=hover+face*.36f;
        for(int k=-1;k<=1;k+=2){
            Brief(f.Light($"Flare {k}",from+wide*(k*.26f),1.4f,Colors.White.Lerp(gold,.3f),Surface.Starburst,.95f),last-.1f,.3f,.3f);
            var ray=f.Limb($"Ray {k}",from+wide*(k*.26f),chest+wide*(k*.08f),.1f,gold,Surface.Plasma,.95f);HcGrow(ray,last-.06f,.05f,last+.3f,.2f);
            Brief(f.Streak($"Ray light {k}",from+wide*(k*.26f),chest,.4f,gold,.5f),last-.06f,.4f,.5f).Lavish=k>0;
        }
        HcBurst(c,HcWorld(m),born+last,5,16);
        Brief(f.Light("Judged",chest,3,Colors.White.Lerp(cloth,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        // The cross it leaves, on the side of the chest the camera sees.
        var mark=chest+cam*.4f;
        HcGrow(f.Limb("Cross post",mark+SZ*.5f,mark-SZ*.55f,.12f,cloth,Surface.Plasma,.95f),last+.02f,.07f,last+.8f,.25f);
        HcGrow(f.Limb("Cross bar",mark+SZ*.15f-HcAcross(cam)*.34f,mark+SZ*.15f+HcAcross(cam)*.34f,.12f,cloth,Surface.Plasma,.95f),last+.06f,.07f,last+.8f,.25f);
        Brief(f.Light("Cross glow",mark,1.6f,cloth,Surface.Corona,.6f),last+.04f,.75f,.5f);
        Brief(f.Floor("Condemned",foot+SZ*.1f,2.4f,cloth,Surface.Sundial,.8f),last,.85f,.3f).SpinDegreesPerSecond=-90;
        for(int i=0;i<3;i++){var smoke=f.Light($"Scorch {i}",chest+SpScatter(i,.3f),1.3f,ash,Surface.Smoke,.5f);Brief(smoke,last+.06f*i,.7f,.5f);smoke.Travel=SZ*.7f;smoke.GrowTo=1.8f;smoke.Blend=Blend.Alpha;smoke.Lavish=i==1;}
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Scarlet Inquisitor · Nova · morning star ─────────────────────────────
    // A black iron ball studded with spikes, a few links of broken chain
    // still on it, is lobbed tumbling into the middle of the enemy and
    // buries itself. Its spikes glow red and shoot out as long lances, one
    // into every foe and more along the ground.
    float F23HcMorningStar(Casting c)
    {
        Color iron=Rgb(.1f,.09f,.1f),steel=Rgb(.35f,.33f,.36f),hot=Rgb(1,.25f,.1f),glow=Rgb(1,.7f,.4f),ash=Rgb(.3f,.12f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.28f,go=last-.52f,land=go+fly,fire=last-.1f,done=last+.35f;
        c.Beats(formed:born+.3f,act:hit-.24f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var heart=SZ*.5f;var course=HcLob(hand,heart,1.6f);
        HcCharge(f,c,hand,hot,glow,go);
        var ball=HcRide(f,"Ball",course,.04f,go,fly);
        ball.Animate=(p,t)=>{var size=p.Node.Scale;p.Node.Basis=new Basis(left,Math.Min(t,land-.04f)*11);p.Node.Scale=size;};
        ball.Sizes.AddRange([(0,.1f),(.22f,1),(land-.04f,1.1f),(fire-.08f,1.1f),(fire-.04f,1.3f),(done-.04f,1.1f),(done+.26f,.3f)]);
        HcLamp(ball,c,hot,7,3.4f,.1f,done);
        Piece B(Piece p,float from=.04f)=>HcSpan(On(p,ball),from,done+.3f,.15f);
        B(f.Ovoid("Iron",hand,SZ,1,1,iron,Surface.Runestone)).Segments=24;
        for(int i=0;i<12;i++){
            float z=1-2*(i+.5f)/12,r=MathF.Sqrt(1-z*z),a=i*2.4f;var dir=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),z);
            B(f.Limb($"Stud {i}",hand+dir*.42f,hand+dir*(.78f+.08f*(i%3)),.26f,steel,Surface.Runestone,kind:Shape.Cone),.06f+.01f*i).Lavish=i%3==2;
            if(i%3==0)B(f.Light($"Stud heat {i}",hand+dir*.8f,.4f,hot,Surface.Corona,.9f),land).Lavish=true;
        }
        for(int i=0;i<3;i++){
            var link=B(f.Add($"Link {i}",Shape.Torus,hand-ahead*(.62f+.24f*i)+SZ*(.2f-.06f*i),.14f,.14f,steel,Surface.Runestone,new(90,i%2==0?0:90,0)),.08f+.02f*i);link.Thickness=.045f;link.Segments=14;link.Lavish=i==2;
        }
        HcWake(f,"Ball wake",course,go,fly,6,1.1f,glow,ash);
        HcBurst(c,c.Centre+Vector3.Up*.4f,born+land,5,22);
        var crater=f.Floor("Crater",SZ*.09f,2.6f,ash,Surface.Fracture,.85f);crater.Blend=Blend.Alpha;HcSpan(crater,land,done+.4f,.3f);
        for(int i=0;i<4;i++){var puff=f.Light($"Thud dust {i}",SpScatter(i,.8f)+SZ*.25f,1.2f,ash,Surface.Smoke,.5f);Brief(puff,land+.02f*i,.6f,.5f);puff.Travel=SpScatter(i,.6f)+SZ*.4f;puff.GrowTo=1.8f;puff.Blend=Blend.Alpha;puff.Lavish=i%2==1;}
        // The nova.
        HcBurst(c,c.Centre+Vector3.Up*.6f,born+fire,7,30);
        Brief(f.Light("Ignite",heart,4.2f,Colors.White.Lerp(hot,.3f),Surface.Starburst,.95f),fire-.02f,.3f,.3f);
        var wave=f.Add("Red front",Shape.Torus,heart-SZ*.3f,.6f,.6f,hot,Surface.Plain,default,.8f);wave.Thickness=.03f;wave.Segments=40;Brief(wave,fire,.45f);wave.GrowTo=(c.Spread+1.6f)/.6f;
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8+.3f,far=1.6f+.7f*(i%3);var dir=new Vector3(MathF.Cos(a),MathF.Sin(a),.12f);
            var lance=f.Limb($"Ground lance {i}",heart+dir*.3f,heart+dir*far,.26f,i%2==0?hot:glow,Surface.Plasma,.9f,Shape.Cone);
            HcGrow(lance,fire+.01f*i,.07f,done,.2f);lance.Lavish=i%2==1;
        }
        Brief(f.Floor("Scorched",SZ*.1f,c.Spread*2+2.4f,hot,Surface.Fracture,.6f),fire+.04f,.9f,.3f);
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);
            var core=f.Limb($"Lance {m}",heart,chest,.3f,steel,Surface.Runestone,kind:Shape.Cone);HcGrow(core,fire+.02f*n,.08f,done,.2f);
            var heat=f.Limb($"Lance heat {m}",heart,chest,.44f,hot,Surface.Plasma,.6f,Shape.Cone);HcGrow(heat,fire+.02f*n,.08f,done,.2f);heat.UvScroll=new(0,3);
            HcBurst(c,HcWorld(m),born+last,5,16);
            Brief(f.Light($"Run through {m}",chest,2.6f,Colors.White.Lerp(hot,.35f),Surface.Starburst,.95f),last-.02f,.24f,.3f);
            for(int i=0;i<3;i++){
                var ember=f.Ovoid($"Ember {m}/{i}",chest,SZ,.12f,.18f,glow,Surface.Plasma,.9f);
                Arc(ember,chest,foot+SpScatter(i+n,.9f)+SZ*.05f,.6f,6);Brief(ember,last+.02f*i,.45f);ember.Lavish=i!=0;
            }
            Brief(f.Floor($"Seared {m}",foot+SZ*.11f,2.2f,hot,Surface.Corona,.6f),last,.75f,.4f);
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Stone Basilisk · Hex · lidded eye ────────────────────────────────────
    // A great green eye hangs beside the basilisk behind two scaled lids.
    // The lids part on a slit pupil ringed in gold, a gold ray goes from it
    // to the target, and slabs of grey stone climb the foe's legs.
    float F26HcStoneGaze(Casting c)
    {
        Color iris=Rgb(.62f,.98f,.3f),lid=Rgb(.16f,.3f,.1f),gold=Rgb(1,.82f,.3f),black=Rgb(.03f,.04f,.02f),stone=Rgb(.5f,.5f,.48f),dust=Rgb(.42f,.42f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,open=last-.3f,fire=last-.07f,shut=last+.3f,gone=last+.5f;
        c.Beats(formed:born+.26f,act:hit-.1f,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var look=(ahead*.6f+cam*.8f).Normalized();var wide=HcAcross(look);
        var eye=hand+SZ*.55f+ahead*.2f;
        HcCharge(f,c,hand,iris,gold,open);
        var orb=f.Hub("Eye",eye);
        orb.Sizes.AddRange([(0,.1f),(.2f,1.25f),(fire-.04f,1.3f),(fire,1.5f),(fire+.1f,1.3f),(gone-.1f,1.2f),(gone,.2f)]);
        HcLamp(orb,c,gold,6,3,open,shut);
        Piece E(Piece p,float from=.04f)=>HcSpan(On(p,orb),from,gone,.1f);
        E(f.Ovoid("Ball",eye,look,1.15f,.9f,iris,Surface.Plasma,.95f));E(f.Light("Eye shine",eye+look*.3f,2,iris,Surface.Corona,.5f),.1f);
        E(f.Ovoid("Pupil",eye+look*.38f,SZ,.15f,.72f,black,Surface.Runestone),.06f);
        var ringed=E(f.Add("Iris ring",Shape.Torus,eye+look*.3f,.36f,.36f,gold,Surface.Bronze,Aim(look)+new Vector3(90,0,0)),.06f);ringed.Thickness=.04f;ringed.Segments=24;
        var socket=E(f.Add("Socket",Shape.Torus,eye-look*.05f,.56f,.56f,lid,Surface.Runestone,Aim(look)+new Vector3(90,0,0)),.04f);socket.Thickness=.07f;socket.Segments=24;
        for(int k=-1;k<=1;k+=2){
            var shutter=On(f.Hub($"Lid {k}",eye-look*.1f),orb);
            var shutAt=eye-look*.1f;shutter.Path.AddRange([shutAt,shutAt,shutAt+SZ*(k*.62f)-look*.3f,shutAt+SZ*(k*.62f)-look*.3f,shutAt]);shutter.PathAt.AddRange([0,open,open+.1f,shut,shut+.1f]);
            HcSpan(On(f.Ovoid($"Lid plate {k}",eye+look*.42f+SZ*(k*.25f),look,.74f,.12f,lid,Surface.Runestone),shutter),.05f,gone,.1f);
            if(k>0)for(int i=-1;i<=1;i++)HcSpan(On(f.Limb($"Brow scale {i}",eye+look*.4f+SZ*.5f+wide*(i*.26f),eye+look*.5f+SZ*.85f+wide*(i*.32f),.2f,lid,Surface.Runestone,kind:Shape.Cone),shutter),.08f,gone,.1f).Lavish=i==0;
        }
        var gleam=E(f.Light("Gleam",eye+look*.45f,1.4f,gold,Surface.Corona,.6f),open+.05f);gleam.Sparks=(gold,36,1.2f,1.1f);
        // The ray.
        var from=eye+look*.5f;
        var beam=f.Limb("Ray",from,chest,.12f,gold,Surface.Plasma,.95f);HcGrow(beam,fire,.05f,last+.3f,.2f);
        Brief(f.Streak("Ray glow",from,chest,.5f,gold,.5f),fire,.45f,.5f);
        for(int i=0;i<3;i++){
            var pulse=f.Add($"Pulse {i}",Shape.Torus,from,.2f,.2f,gold,Surface.Plain,Aim(chest-from)+new Vector3(90,0,0),.85f);
            pulse.Thickness=.05f;pulse.Segments=18;pulse.Path.AddRange([from,chest]);Brief(pulse,fire+.05f*i,.16f);pulse.GrowTo=1.8f;pulse.Lavish=i!=1;
        }
        HcBurst(c,HcWorld(m),born+last,5,16);
        Brief(f.Light("Gazed on",chest,3,Colors.White.Lerp(gold,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        // Stone climbs the legs: five slabs of unequal height, leaning.
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.3f,tall=.6f+.35f*MathF.Abs(MathF.Sin(i*1.7f));var at=foot+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),0);
            var slab=f.Limb($"Slab {i}",at-SZ*.2f,at+SZ*tall+new Vector3(.12f*MathF.Cos(a),.12f*MathF.Sin(a),0),.5f,i%2==0?stone:stone*.8f,Surface.Masonry,kind:Shape.FacetedBlade);
            HcGrow(slab,last+.03f*i,.14f,last+.8f,.25f);slab.Lavish=i==3;
        }
        for(int i=0;i<3;i++){var grit=f.Light($"Stone dust {i}",foot+SpScatter(i,.5f)+SZ*.4f,1.2f,dust,Surface.Smoke,.5f);Brief(grit,last+.05f*i,.7f,.5f);grit.Travel=SZ*.5f;grit.GrowTo=1.8f;grit.Blend=Blend.Alpha;grit.Lavish=i==1;}
        Brief(f.Floor("Stone ground",foot+SZ*.1f,2.4f,stone,Surface.Fracture,.85f),last,.85f,.3f).Blend=Blend.Alpha;
        f.Lasts(last+.95f);
        return born+open;
    }

    // ── Stone Basilisk · Stone Spit · mouthful of gravel ─────────────────────
    // The basilisk hawks up a mouthful of gravel, seven stones of every
    // size with chips among them, and spits it. The ward that stood round
    // the target in five plates breaks under it and the plates fly off,
    // and the stones drop where they struck.
    float F26HcStoneSpit(Casting c)
    {
        Color stone=Rgb(.5f,.49f,.46f),darker=Rgb(.33f,.32f,.3f),spit=Rgb(.7f,.9f,.5f),ward=Rgb(.4f,.75f,1),pale=Rgb(.85f,.95f,1),dust=Rgb(.42f,.4f,.36f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.26f,go=last-fly;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var mouth=SpMouth(c)+ahead*.3f;
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        HcCharge(f,c,hand,stone,spit,go);
        HcLamp(f.Hub("Maw",mouth),c,spit,4.5f,2.2f,.1f,go+.1f);
        Brief(f.Light("Hawk",mouth,2,Colors.White.Lerp(spit,.4f),Surface.Starburst,.85f),go-.02f,.22f,.3f);
        (float size,bool chip)[] gravel=[(.42f,false),(.3f,false),(.36f,false),(.22f,false),(.26f,true),(.18f,true),(.3f,true),(.2f,false),(.16f,true)];
        for(int i=0;i<gravel.Length;i++){
            var (size,chip)=gravel[i];
            var held=mouth+SpScatter(i,.22f);var strike=chest+SpScatter(i+3,.4f)-ahead*.35f;var rest=foot+SpScatter(i,.9f)-ahead*.5f+SZ*(size*.4f);
            var lob=HcLob(held,strike,.5f+.12f*(i%3));
            var rock=chip?f.Limb($"Chip {i}",held-SZ*(size*.5f),held+SZ*(size*.5f),size*.8f,darker,Surface.Masonry,kind:Shape.FacetedBlade)
                         :f.Ovoid($"Stone {i}",held,(SZ+SX*.3f).Normalized(),size,size*.78f,i%2==0?stone:darker,Surface.Masonry);
            float off=.02f*(i%4);
            rock.Path.Add(held);rock.PathAt.Add(0);rock.Path.Add(held);rock.PathAt.Add(go+off-.1f);
            for(int j=1;j<=8;j++){rock.Path.Add(lob(j/8f));rock.PathAt.Add(go+off-.1f+fly*j/8f);}
            rock.Path.Add(strike.Lerp(rest,.5f)+SZ*.5f);rock.PathAt.Add(last+off-.1f+.12f);rock.Path.Add(rest);rock.PathAt.Add(last+off-.1f+.26f);rock.Path.Add(rest);rock.PathAt.Add(last+.7f);
            rock.Sizes.AddRange([(0,.2f),(.12f,1)]);rock.SwingDegrees=220+40*i;HcSpan(rock,.1f,last+.8f,.2f);rock.Lavish=i>=6;
        }
        var stream=HcLob(mouth,chest-ahead*.35f,.5f);
        HcWake(f,"Grit",stream,go,fly,6,1,dust,darker);
        for(int i=0;i<3;i++){var string_=f.Streak($"Spittle {i}",mouth,mouth+ahead*(1.2f+.5f*i)+SZ*(.3f-.2f*i),.2f,spit,.6f,Surface.Slipstream);Brief(string_,go+.02f*i,.3f,.4f);string_.Lavish=i!=0;}
        // The ward: five plates round the foe that show when the spit is on its way, and what becomes of them.
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.2f;var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var at=chest+radial*.85f;
            var plate=f.Ovoid($"Ward plate {i}",at,radial,1,.07f,i%2==0?ward:pale,Surface.Plasma,.55f);
            plate.FadeIn=.12f;HcSpan(plate,go-.1f,last,.02f);
            for(int k=0;k<2;k++){
                var shard=f.Ovoid($"Ward shard {i}/{k}",at,radial,.5f-.14f*k,.07f,k==0?ward:pale,Surface.Plasma,.7f);
                Arc(shard,at+SZ*(.3f*(k*2-1)),at+radial*(1.3f+.4f*k)+SZ*(-.9f+.5f*k),.6f,7);Brief(shard,last,.5f);shard.SwingDegrees=300;shard.Lavish=k==1;
            }
        }
        var crown=f.Add("Ward band",Shape.Torus,chest,.86f,.86f,pale,Surface.Plain,default,.7f);crown.Thickness=.03f;crown.Segments=30;crown.FadeIn=.12f;HcSpan(crown,go-.1f,last,.02f);
        HcBurst(c,HcWorld(m),born+last,6,22);
        Brief(f.Light("Ward broken",chest,3.4f,Colors.White.Lerp(ward,.3f),Surface.Starburst,.95f),last-.02f,.28f,.3f);
        var shock=f.Add("Break ring",Shape.Torus,chest,.8f,.8f,pale,Surface.Plain,default,.85f);shock.Thickness=.04f;shock.Segments=30;Brief(shock,last,.36f);shock.GrowTo=2.6f;
        for(int i=0;i<3;i++){var grit=f.Light($"Struck dust {i}",chest+SpScatter(i,.4f),1.3f,dust,Surface.Smoke,.5f);Brief(grit,last+.04f*i,.7f,.5f);grit.Travel=SZ*.5f+ahead*.3f;grit.GrowTo=1.8f;grit.Blend=Blend.Alpha;grit.Lavish=i==1;}
        Brief(f.Floor("Stripped",foot+SZ*.1f,2.4f,ward,Surface.Fracture,.75f),last,.85f,.3f);
        f.Lasts(last+1.05f);
        return born+go;
    }
}
