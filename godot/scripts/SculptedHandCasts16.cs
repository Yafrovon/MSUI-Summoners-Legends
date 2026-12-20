using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17. This file: the Sea Serpent's fin and spear wedge, the
// Flamewalker's amulet, magma dome, fumarole and handprint, the Alpine Wendigo's snowflakes and the Berserker's
// firebrands.
public partial class Valley
{
    static Sculptor[] HandCasts16Table()=>[
        new("kind:89:1:Gust","fin in a bow wave",(v,c)=>v.F89HcGust(c),.1f),
        new("kind:89:1:Volley","wedge of water spears",(v,c)=>v.F89HcSeaSpears(c),.1f),
        new("kind:91:0","lava eye amulet",(v,c)=>v.F91HcAmulet(c),.05f),
        new("kind:91:1:Nova","magma dome",(v,c)=>v.F91HcMagma(c),.16f),
        new("kind:91:1:Plague","fumarole",(v,c)=>v.F91HcSulfur(c),.08f),
        new("shelf:hand:kind:91:1:Strip","burning handprint",(v,c)=>v.F91HcMoltenTouch(c),.08f),
        new("kind:92:1:Roar","snowflakes and fur ruffs",(v,c)=>v.F92HcSnowRoar(c),0),
        new("kind:94:1:Rally","thrown firebrands",(v,c)=>v.F94HcRally(c),0)];

    // ── Sea Serpent · Gust · fin in a bow wave ───────────────────────────────
    // A tall back fin, ribbed and notched, comes cutting across the grass
    // as if the field were water, with a bow wave folding away on either
    // side of it and foam along both crests. It runs the length of the
    // enemy line and through every foe.
    float F89HcGust(Casting c)
    {
        Color fin=Rgb(.1f,.5f,.6f),rib=Rgb(.05f,.3f,.4f),water=Rgb(.15f,.65f,.75f),foam=Rgb(.62f,.64f,.64f),lit=Rgb(.6f,.92f,.96f),deep=Rgb(.04f,.24f,.36f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,go=last-.36f,done=last+.2f,gone=done+.25f;
        c.Beats(formed:born+.32f,act:hit-.36f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        float back=c.Spread+1.8f;var start=-ahead*back;var end=ahead*(c.Spread+1.4f);
        Vector3 Way(float u)=>start.Lerp(end,u)+left*(.6f*MathF.Sin(u*MathF.PI*2));
        HcCharge(f,c,hand,water,lit,go);
        var toss=f.Light("Toss",hand,.7f,lit,Surface.Spark,.95f);toss.Path.AddRange([hand,start+SZ*.3f]);Brief(toss,.05f,.14f);
        var cutter=HcRide(f,"Fin",Way,.14f,go,done-go,ahead);
        cutter.Sizes.AddRange([(0,.1f),(.2f,.7f),(go-.14f,1),(done-.14f,1.1f),(gone-.14f,.3f)]);
        HcLamp(cutter,c,water,7,3,.1f,done-.14f);
        Piece Fn(Piece p,float from)=>HcSpan(On(p,cutter),from,gone,.2f);
        // The fin: a raked blade in two lengths with three ribs and a notch.
        Fn(f.Limb("Fin root",start-ahead*.5f,start-ahead*.5f+SZ*.9f-ahead*.25f,.9f,fin,Surface.Mint),.14f);
        Fn(f.Limb("Fin blade",start-ahead*.55f+SZ*.7f,start-ahead*1.2f+SZ*2,.7f,fin,Surface.Mint,kind:Shape.Cone),.16f);
        for(int i=0;i<3;i++)Fn(f.Limb($"Fin rib {i}",start-ahead*(.2f+.3f*i)+SZ*.2f,start-ahead*(.7f+.25f*i)+SZ*(1.6f-.35f*i),.07f,rib,Surface.Runestone),.18f+.02f*i).Lavish=i==1;
        Fn(f.Ovoid("Back",start-ahead*.4f+SZ*.05f,ahead,.8f,2,rib,Surface.Mint),.14f);
        // The bow wave: two walls of water that fold away from the fin, tallest at the cutwater, foam on top.
        for(int k=-1;k<=1;k+=2){
            var sweep=(-ahead+left*(k*.6f)).Normalized();
            for(int i=0;i<3;i++){
                var at=start+ahead*.3f+sweep*(.5f+.9f*i);float tall=.7f-.18f*i;
                Fn(f.Ovoid($"Bow wave {k}/{i}",at+SZ*(tall*.4f),sweep,tall*1.3f,1.3f,i==0?water:water*.9f,Surface.Mint),.16f+.03f*i).Lavish=i==2&&k>0;
                Fn(f.Ovoid($"Bow foam {k}/{i}",at+SZ*(tall*.95f)+left*(k*.1f),sweep,.26f-.04f*i,1.1f,foam,Surface.Ivory),.18f+.03f*i).Lavish=i==1&&k>0;
            }
        }
        var spray=Fn(f.Light("Cutwater",start+ahead*.5f+SZ*.6f,1.8f,lit,Surface.Corona,.5f),.2f);spray.Sparks=(lit,36,1.8f,1.1f);
        HcWake(f,"Wake",u=>Way(u)+SZ*.3f,go,done-go,8,1.4f,lit,deep);
        for(int i=0;i<6;i++){
            float u=(i+.5f)/6;var at=Way(u);at.Z=.09f;
            var wet=f.Floor($"Wake water {i}",at,2.8f,i%2==0?water:deep,Surface.Accretion,.6f);Brief(wet,go+(done-go)*u,.8f,.5f);wet.SpinDegreesPerSecond=40*(i%2*2-1);wet.Lavish=i%2==1;
        }
        foreach(int m in c.Marks){
            var chest=HcChest(c,m);var foot=HcFoot(c,m);
            float u=Math.Clamp((foot.Dot(ahead)+back)/(back+c.Spread+1.4f),0,1),at=go+(done-go)*u;
            HcBurst(c,HcWorld(m),born+at,4,14);
            Brief(f.Light($"Cut through {m}",chest,2.4f,Colors.White.Lerp(water,.3f),Surface.Starburst,.9f),at-.02f,.24f,.3f);
            for(int i=0;i<3;i++){var blown=f.Streak($"Swept {m}/{i}",chest-ahead*.4f+SZ*(.4f*(i-1)),chest+ahead*2+SZ*(.4f*(i-1)),.4f,lit,.6f,Surface.Slipstream);Brief(blown,at+.03f*i,.35f,.4f);blown.Lavish=i!=1;}
            for(int i=0;i<4;i++){float a=i*MathF.Tau/4;var drop=f.Ovoid($"Thrown water {m}/{i}",foot+SZ*.5f,SZ,.14f,.24f,i%2==0?water:lit,Surface.Mint);Arc(drop,foot+SZ*.5f,foot+ahead*(.9f+.3f*(i%2))+new Vector3(.6f*MathF.Cos(a),.6f*MathF.Sin(a),.05f),.9f,6);Brief(drop,at+.02f*i,.4f);drop.Lavish=i%2==1;}
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Sea Serpent · Sea Spears · wedge of water spears ─────────────────────
    // Three spears of water fly level in a wedge, the middle one a length
    // ahead: a long shaft, a leaf head and a pennant of foam each. Each
    // peels off to its own foe at the last, and a second wedge follows.
    float F89HcSeaSpears(Casting c)
    {
        Color water=Rgb(.14f,.64f,.74f),lit=Rgb(.6f,.92f,.97f),foam=Rgb(.62f,.64f,.64f),deep=Rgb(.04f,.24f,.38f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.26f;
        c.Beats(formed:born+.3f,act:hit-.48f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var mouth=SpMouth(c)+ahead*.4f;
        HcCharge(f,c,hand,water,lit,last-.5f);
        HcLamp(f.Hub("Maw",mouth),c,water,5,2.4f,.1f,last-.2f);
        for(int wave=0;wave<2;wave++)for(int i=0;i<3;i++){
            int m=c.Marks[(i+wave)%c.Marks.Length];var chest=HcChest(c,m)+SZ*(.2f*(i-1));var foot=HcFoot(c,m);
            // The wedge leaves together; the middle spear lands first.
            float go=(wave==0?last-.22f:last)-fly,land=go+fly+.03f*Math.Abs(i-1),s0=go-.08f,held=land+.3f;
            var slot=mouth+left*(.55f*(i-1))-ahead*(.5f*Math.Abs(i-1))+SZ*.2f;var gather=slot+ahead*(c.Spread*.8f+1.5f);
            Vector3 Road(float u)=>u<.6f?slot.Lerp(gather,u/.6f):gather.Lerp(chest,(u-.6f)/.4f);
            var way=ahead;var stuck=chest-(chest-gather).Normalized()*.6f;
            Vector3 Where(float t)=>t<.08f?slot:t<land-s0?Road((t-.08f)/(land-go)):stuck;
            var spear=HcTour(f,$"Spear {wave}/{i}",Where,s0,held,ahead);
            spear.Sizes.AddRange([(0,.2f),(.08f,1),(land-s0,1.25f),(held-s0-.1f,1.25f),(held-s0,.3f)]);
            if(i==1)HcLamp(spear,c,water,5,2.8f,.04f,held-s0);
            Piece Sp(Piece p)=>HcSpan(On(p,spear),s0,held,.15f);
            Sp(f.Limb($"Shaft {wave}/{i}",slot-way*1.3f,slot+way*.4f,.09f,water,Surface.Mint));
            Sp(f.Limb($"Head {wave}/{i}",slot+way*.3f,slot+way*1,.3f,lit,Surface.Mint,kind:Shape.FacetedBlade));
            var collar=Sp(f.Add($"Collar {wave}/{i}",Shape.Torus,slot+way*.3f,.1f,.1f,foam,Surface.Ivory,Aim(way)+new Vector3(90,0,0)));collar.Thickness=.04f;collar.Lavish=true;
            // The pennant: three tufts of foam that stream behind.
            for(int k=0;k<3;k++)Sp(f.Ovoid($"Pennant {wave}/{i}/{k}",slot-way*(.9f+.24f*k)+SZ*(.14f+.05f*MathF.Sin(k*2f)),way,.2f-.04f*k,.3f,foam,Surface.Ivory)).Lavish=k==2;
            var sheen=Sp(f.Limb($"Sheen {wave}/{i}",slot-way*1.2f,slot+way*.9f,.24f,lit,Surface.Plasma,.3f));sheen.UvScroll=new(0,3);if(i==1)sheen.Sparks=(lit,36,1.5f,1.1f);
            Brief(f.Light($"Loosed {wave}/{i}",slot,1.4f,lit,Surface.Starburst,.85f),go-.02f,.18f,.3f).Lavish=i!=1;
            HcWake(f,$"Spear spray {wave}/{i}",Road,go,land-go,4,.7f,lit,deep);
            if(wave==1||i==1)HcBurst(c,HcWorld(m),born+land,4,wave==1?14:6);
            Brief(f.Light($"Speared {wave}/{i}",chest,2.2f,Colors.White.Lerp(water,.35f),Surface.Starburst,.95f),land-.02f,.22f,.3f);
            for(int k=0;k<4;k++){
                float a=k*MathF.Tau/4+i;var bit=f.Ovoid($"Splash {wave}/{i}/{k}",chest,SZ,.14f,.22f,k%2==0?water:lit,Surface.Mint);
                Arc(bit,chest,foot+new Vector3(1*MathF.Cos(a),1*MathF.Sin(a),.05f),.6f,6);Brief(bit,land,.4f);bit.Lavish=k%2==1||wave==0;
            }
        }
        foreach(int m in c.Marks)Brief(f.Floor($"Sea pool {m}",HcFoot(c,m)+SZ*.1f,2.4f,water,Surface.Accretion,.75f),last,.85f,.3f).SpinDegreesPerSecond=60;
        f.Lasts(last+1.05f);
        return born+last-.5f;
    }

    // ── Flamewalker · Hex · lava eye amulet ──────────────────────────────────
    // An amulet in the shape of an eye, rings of black glass and bright
    // lava round a black pupil, swings out on a short chain of lava beads
    // and hangs before the target. It flares once, and the same eye is
    // left cracked into the ground under the foe.
    float F91HcAmulet(Casting c)
    {
        Color glass=Rgb(.06f,.04f,.05f),lava=Rgb(1,.45f,.1f),hot=Rgb(1,.85f,.4f),bead=Rgb(.85f,.25f,.08f),ash=Rgb(.3f,.16f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.24f,go=last-fly-.08f,hang=go+fly,gone=last+.45f,s0=.05f;
        c.Beats(formed:born+.3f,act:hit-.14f,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var before=chest-ahead*1+cam*.3f+SZ*.2f;var course=HcLob(hand,before,.5f);
        HcCharge(f,c,hand,lava,hot,go);
        Vector3 Where(float t)=>t<go-s0?hand:t<hang-s0?course((t-(go-s0))/fly):before;
        var charm=HcTour(f,"Amulet",Where,s0,gone);
        // It swings on its chain as it goes and steadies when it hangs.
        charm.Animate=(p,t)=>{float still=Math.Clamp((t-(hang-s0))/.15f,0,1);var size=p.Node.Scale;p.Node.Basis=new Basis(cam,.5f*MathF.Sin(t*16)*(1-still));p.Node.Scale=size;};
        charm.Sizes.AddRange([(0,.1f),(.2f,1.1f),(hang-s0,1.3f),(last-s0-.04f,1.3f),(last-s0,1.7f),(last-s0+.1f,1.3f),(gone-s0-.1f,1.2f),(gone-s0,.3f)]);
        HcLamp(charm,c,lava,5.5f,3.2f,.08f,gone-s0);
        Piece Am(Piece p,float from=.05f)=>HcSpan(On(p,charm),from,gone,.12f);
        // Four rings one inside another, facing the camera.
        (float w,Color tint,Surface kind)[] rings=[(.95f,glass,Surface.Runestone),(.72f,lava,Surface.Mint),(.48f,hot,Surface.Mint),(.24f,glass,Surface.Runestone)];
        for(int i=0;i<rings.Length;i++){var (w,tint,kind)=rings[i];Am(f.Ovoid($"Eye ring {i}",hand+cam*(.03f*i),cam,w,.1f,tint,kind),.05f+.02f*i);}
        var setting=Am(f.Add("Setting",Shape.Torus,hand,.5f,.5f,bead,Surface.Bronze,Aim(cam)+new Vector3(90,0,0)),.06f);setting.Thickness=.05f;setting.Segments=26;
        Am(f.Ovoid("Glint",hand+cam*.14f+across*.1f+SZ*.12f,cam,.1f,.04f,hot,Surface.Ivory),.1f);
        for(int i=0;i<4;i++)Am(f.Ovoid($"Chain bead {i}",hand+SZ*(.58f+.18f*i),SZ,.14f-.015f*i,.14f,i%2==0?bead:lava,Surface.Mint),.07f+.02f*i).Lavish=i%2==1;
        var burn=Am(f.Light("Amulet glow",hand+cam*.1f,1.6f,lava,Surface.Corona,.6f),.1f);burn.Sparks=(hot,36,1.4f,1.1f);
        HcWake(f,"Amulet heat",course,go,fly,5,.9f,hot,ash);
        // The glare.
        Brief(f.Light("Glare",before+cam*.1f,3,Colors.White.Lerp(lava,.3f),Surface.Starburst,.95f),last-.06f,.3f,.3f);
        var ray=f.Limb("Glare ray",before,chest,.14f,hot,Surface.Plasma,.95f);HcGrow(ray,last-.05f,.05f,last+.25f,.2f);
        HcBurst(c,HcWorld(m),born+last,5,18);
        Brief(f.Light("Glared at",chest,3,Colors.White.Lerp(lava,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        // The eye in the ground: a pupil of black, a ring of lava, and eight cracks that glow.
        HcGrow(f.Ovoid("Ground pupil",foot+SZ*.08f,SZ,.5f,.06f,glass,Surface.Runestone),last+.04f,.1f,last+.85f,.25f);
        var groundRing=f.Add("Ground ring",Shape.Torus,foot+SZ*.1f,.7f,.7f,lava,Surface.Plain,default,.9f);groundRing.Thickness=.06f;groundRing.Segments=30;HcGrow(groundRing,last+.06f,.1f,last+.85f,.25f);
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var mid=foot+radial*1+SpScatter(i,.14f)+SZ*.09f;
            var first=f.Limb($"Crack {i}/a",foot+radial*.72f+SZ*.09f,mid,.07f,lava,Surface.Plasma,.9f);HcGrow(first,last+.08f+.015f*i,.08f,last+.8f,.25f);first.Lavish=i%2==1;
            var second=f.Limb($"Crack {i}/b",mid,foot+radial*(1.35f+.15f*(i%2))+SZ*.09f,.045f,hot,Surface.Plasma,.9f,Shape.Cone);HcGrow(second,last+.14f+.015f*i,.08f,last+.8f,.25f);second.Lavish=true;
        }
        for(int i=0;i<3;i++){var smoke=f.Light($"Brimstone {i}",chest+SpScatter(i,.35f),1.3f,ash,Surface.Smoke,.5f);Brief(smoke,last+.06f*i,.75f,.5f);smoke.Travel=SZ*.7f;smoke.GrowTo=1.8f;smoke.Blend=Blend.Alpha;smoke.Lavish=i==2;}
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Flamewalker · Nova · magma dome ──────────────────────────────────────
    // A lump of magma is thrown into the middle of the enemy and sinks in.
    // The ground there swells into a dome of lava with black crust floating
    // on it, the dome bursts, and a low wall of lava runs out from it
    // under every foe while the crust comes down in pieces.
    float F91HcMagma(Casting c)
    {
        Color lava=Rgb(1,.42f,.08f),hot=Rgb(1,.85f,.4f),crust=Rgb(.08f,.06f,.06f),dull=Rgb(.5f,.14f,.05f),ash=Rgb(.3f,.16f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.26f,go=last-.6f,land=go+fly,burst=last-.1f;
        c.Beats(formed:born+.3f,act:hit-.34f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var course=HcLob(hand,SZ*.2f,1.5f);
        HcCharge(f,c,hand,lava,hot,go);
        var lump=HcRide(f,"Magma",course,.04f,go,fly);HcSpin(lump,(SZ+SX*.5f).Normalized(),8);
        lump.Sizes.AddRange([(0,.1f),(.22f,1),(land-.04f-.03f,1.1f),(land-.04f,.1f)]);
        HcLamp(lump,c,lava,6.5f,3.4f,.1f,land-.04f);
        var blob=HcSpan(On(f.Ovoid("Magma lump",hand,SZ,.7f,.64f,lava,Surface.Plasma,.95f),lump),.04f,land,.02f);blob.Sparks=(hot,36,1.6f,1.1f);
        for(int i=0;i<4;i++){float a=i*MathF.Tau/4;HcSpan(On(f.Ovoid($"Lump crust {i}",hand+new Vector3(.26f*MathF.Cos(a),.26f*MathF.Sin(a),.14f*(i%2*2-1)),new Vector3(MathF.Cos(a),MathF.Sin(a),.3f).Normalized(),.36f,.1f,crust,Surface.Runestone),lump),.06f,land,.02f).Lavish=i%2==1;}
        HcWake(f,"Magma smoke",course,go,fly,6,1,hot,ash);
        HcBurst(c,c.Centre+Vector3.Up*.2f,born+land,4,12);
        // The dome: it swells from nothing, with six plates of crust riding it, and bursts.
        var dome=f.Hub("Dome",SZ*.1f);dome.StartAt=land;
        dome.Sizes.AddRange([(0,.1f),(burst-land-.06f,1),(burst-land-.02f,1.15f),(burst-land,.1f)]);
        HcLamp(dome,c,lava,9,3.6f,.03f,burst-land);
        var swell=HcSpan(On(f.Ovoid("Lava dome",SZ*.1f,SZ,2.3f,1.9f,lava,Surface.Plasma,.95f),dome),land,burst,.02f);swell.UvScroll=new(.2f,.3f);
        HcSpan(On(f.Ovoid("Dome heart",SZ*.3f,SZ,1.5f,1.3f,hot,Surface.Plasma,.9f),dome),land,burst,.02f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6,z=.5f+.3f*(i%2);float r=MathF.Sqrt(Math.Max(.05f,1.2f-z*z));
            var normal=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),z).Normalized();
            HcSpan(On(f.Ovoid($"Crust plate {i}",SZ*.1f+normal*.98f,normal,.7f-.08f*(i%3),.1f,crust,Surface.Runestone),dome),land+.03f*i,burst,.02f);
        }
        var seepRing=f.Floor("Seep",SZ*.09f,2.6f,dull,Surface.Fracture,.8f);HcSpan(seepRing,land,last+.6f,.3f);
        // The burst.
        HcBurst(c,c.Centre+Vector3.Up*.7f,born+burst,8,36);
        Brief(f.Light("Burst",SZ*.8f,4.8f,Colors.White.Lerp(lava,.3f),Surface.Starburst,.95f),burst-.02f,.3f,.3f);
        HcLamp(f.Hub("Burst lamp",SZ*.8f),c,lava,11,3.8f,burst,last+.4f);
        // The wall of lava: a thick low ring on a carrier that swells, so that it runs under the foes.
        var wall=f.Hub("Lava wall",SZ*.25f);wall.StartAt=burst;wall.Sizes.AddRange([(0,1),(.4f,(c.Spread+1.4f)/.8f)]);
        var ring=HcSpan(On(f.Add("Lava ring",Shape.Torus,SZ*.25f,.8f,.8f,lava,Surface.Mint),wall),burst,burst+.5f,.2f);ring.Thickness=.14f;ring.Segments=40;
        var ringGlow=HcSpan(On(f.Add("Lava ring glow",Shape.Torus,SZ*.3f,.8f,.8f,hot,Surface.Plain,default,.8f),wall),burst,burst+.5f,.2f);ringGlow.Thickness=.06f;ringGlow.Segments=40;
        Brief(f.Floor("Lava field",SZ*.09f,c.Spread*2+2.4f,lava,Surface.Fracture,.7f),burst+.05f,1,.3f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.3f,far=1.2f+.5f*(i%3);var rest=new Vector3(far*MathF.Cos(a),far*MathF.Sin(a),.12f);
            var plate=f.Ovoid($"Thrown crust {i}",SZ*1,(SZ+SX*.5f).Normalized(),.6f-.07f*(i%3),.1f,crust,Surface.Runestone);
            Arc(plate,SZ*1,rest,1.6f+.3f*(i%2),8);plate.Path.Add(rest);plate.Origin=rest;plate.Duration=.4f;HcSpan(plate,burst,last+.7f,.25f);plate.SwingDegrees=400;plate.Lavish=i%2==1;
        }
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);
            HcBurst(c,HcWorld(m),born+last,5,16);
            Brief(f.Light($"Engulfed {m}",chest,2.6f,Colors.White.Lerp(lava,.35f),Surface.Starburst,.95f),last-.02f,.24f,.3f);
            // Lava round the feet: a pool, and three bubbles that swell and pop.
            var pool=f.Floor($"Lava pool {m}",foot+SZ*.1f,1.2f,lava,Surface.Accretion,.85f);Brief(pool,last,.85f,.4f);pool.GrowTo=2;pool.SpinDegreesPerSecond=30;
            for(int i=0;i<3;i++){
                var bubble=f.Ovoid($"Lava bubble {m}/{i}",foot+SpScatter(i+n,.6f)+SZ*.12f,SZ,.3f,.26f,i==1?hot:lava,Surface.Plasma,.9f);Brief(bubble,last+.1f+.12f*i,.3f,.3f);bubble.GrowTo=1.6f;bubble.Lavish=i!=0;
            }
            for(int i=0;i<2;i++){var lick=f.Limb($"Alight {m}/{i}",chest+SpScatter(i+n,.3f)-SZ*.4f,chest+SpScatter(i+n,.3f)+SZ*(.6f+.2f*i),.36f,i==1?hot:lava,Surface.Plasma,.7f,Shape.Cone);HcGrow(lick,last+.05f*i,.1f,last+.7f,.3f);lick.UvScroll=new(0,3);lick.FlashEvery=.14f;lick.FlashOn=.11f;lick.Lavish=i==1;}
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Flamewalker · Sulfur Cloud · fumarole ────────────────────────────────
    // A clot of lava is thrown among the enemy and hardens where it lands
    // into a small black cone with a glowing throat. The cone coughs three
    // times, yellow-green fume rolls out to every foe, and yellow crystals
    // grow on the ground where it settles.
    float F91HcSulfur(Casting c)
    {
        Color rock=Rgb(.1f,.08f,.08f),throat=Rgb(1,.5f,.1f),fume=Rgb(.8f,.9f,.25f),dense=Rgb(.5f,.6f,.15f),crystal=Rgb(1,.9f,.3f),murk=Rgb(.24f,.28f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.26f,go=last-.62f,land=go+fly,done=last+.45f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var seat=-ahead*.4f;var course=HcLob(hand,seat+SZ*.3f,1.5f);
        float[] coughs=[land+.06f,land+.18f,last-.06f];
        HcCharge(f,c,hand,throat,fume,go);
        var clot=f.Ovoid("Clot",hand,SZ,.6f,.56f,throat,Surface.Plasma,.95f);for(int j=0;j<=8;j++)clot.Path.Add(course(j/8f));
        clot.PathAt.AddRange(Enumerable.Range(0,9).Select(j=>j==0?0f:go-.05f+fly*(j-1)/7f));clot.Path[1]=hand;clot.Sizes.AddRange([(0,.2f),(.15f,1)]);HcSpan(clot,.05f,land,.02f);clot.Sparks=(crystal,36,1.5f,1.1f);
        var carried=f.Hub("Clot lamp",hand);carried.Path.AddRange([hand,hand,seat+SZ*.3f]);carried.PathAt.AddRange([0,go,land]);HcLamp(carried,c,throat,6,3.2f,.1f,land);
        HcWake(f,"Clot smoke",course,go,fly,5,.9f,crystal,murk);
        HcBurst(c,c.Centre+Vector3.Up*.2f,born+land,4,14);
        // The cone: a black hill in three courses with a rim and a lit throat.
        var cone=f.Hub("Cone",seat);cone.StartAt=land;
        cone.Sizes.AddRange([(0,.1f),(.1f,1),(coughs[0]-land,1),(coughs[0]-land+.04f,1.12f),(coughs[0]-land+.1f,1),(coughs[1]-land,1),(coughs[1]-land+.04f,1.12f),(coughs[1]-land+.1f,1),(coughs[2]-land,1),(coughs[2]-land+.04f,1.2f),(coughs[2]-land+.12f,1),(done-land,1),(done-land+.2f,.4f)]);
        HcLamp(cone,c,fume,8,3,.05f,done-land);
        Piece Cn(Piece p,float from)=>HcSpan(On(p,cone),land+from,done+.2f,.2f);
        Cn(f.Limb("Cone foot",seat,seat+SZ*.5f,2,rock,Surface.Runestone,kind:Shape.Cone),0);
        Cn(f.Limb("Cone body",seat+SZ*.1f,seat+SZ*1.2f,1.4f,rock*1.5f,Surface.Runestone,kind:Shape.Cone),.02f);
        var lip=Cn(f.Add("Crater rim",Shape.Torus,seat+SZ*.86f,.3f,.3f,rock,Surface.Runestone),.04f);lip.Thickness=.1f;lip.Segments=18;
        var glow=Cn(f.Ovoid("Throat",seat+SZ*.88f,SZ,.42f,.1f,throat,Surface.Plasma,.95f),.05f);glow.FlashEvery=.15f;glow.FlashOn=.12f;
        for(int i=0;i<4;i++){float a=i*MathF.Tau/4+.4f;Cn(f.Limb($"Lava run {i}",seat+new Vector3(.2f*MathF.Cos(a),.2f*MathF.Sin(a),.8f),seat+new Vector3(.75f*MathF.Cos(a),.75f*MathF.Sin(a),.18f),.07f,throat,Surface.Plasma,.9f),.06f+.03f*i).Lavish=i%2==1;}
        var mouthAt=seat+SZ*1;
        for(int b=0;b<3;b++){
            Brief(f.Light($"Cough {b}",mouthAt,b==2?3:2.2f,Colors.White.Lerp(fume,.4f),Surface.Starburst,.85f),coughs[b]-.02f,.22f,.3f);
            for(int i=0;i<3;i++){
                var plume=f.Ovoid($"Plume {b}/{i}",mouthAt,SZ,.6f+.2f*i,.5f+.16f*i,i==1?fume:dense,Surface.Plasma,.6f);
                plume.Travel=SZ*(.9f+.3f*i)+SpScatter(i+b*3,.5f);Brief(plume,coughs[b]+.02f*i,.6f,.4f);plume.GrowTo=2;plume.Blend=i==1?Blend.Additive:Blend.Alpha;plume.UvScroll=new(.3f,.4f);plume.Lavish=b<2&&i!=1;
            }
            for(int i=0;i<2;i++){var spat=f.Ovoid($"Spatter {b}/{i}",mouthAt,SZ,.12f,.16f,throat,Surface.Plasma,.95f);Arc(spat,mouthAt,seat+SpScatter(i+b,1.3f)+SZ*.06f,.9f,6);Brief(spat,coughs[b],.4f);spat.Lavish=true;}
        }
        HcBurst(c,c.Centre+Vector3.Up*1,born+coughs[2],5,22);
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);var roll=HcLob(mouthAt,chest,.5f);
            HcWake(f,$"Rolling fume {m}",roll,coughs[0],last-coughs[0]+.1f,5,1.1f,fume,murk);
            HcBurst(c,HcWorld(m),born+last,4,12);
            Brief(f.Light($"Choked {m}",chest,2.4f,Colors.White.Lerp(fume,.4f),Surface.Starburst,.9f),last-.02f,.24f,.3f);
            for(int i=0;i<3;i++){var cling=f.Light($"Settling {m}/{i}",chest+SpScatter(i+n,.4f)+SZ*.4f,1.4f,i==1?fume:dense,Surface.Smoke,.5f);Brief(cling,last+.05f*i,.8f,.5f);cling.Travel=-SZ*.4f;cling.GrowTo=1.9f;cling.Lavish=i==2;}
            // Sulfur: four yellow crystals of unequal size about the feet.
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+n;var rootAt=foot+new Vector3(.6f*MathF.Cos(a),.6f*MathF.Sin(a),0);
                var growth=f.Limb($"Sulfur {m}/{i}",rootAt-SZ*.1f,rootAt+SZ*(.3f+.16f*(i%2))+new Vector3(.1f*MathF.Cos(a),.1f*MathF.Sin(a),0),.26f-.03f*i,crystal,Surface.Mint,kind:Shape.FacetedBlade);
                HcGrow(growth,last+.06f+.05f*i,.12f,last+.85f,.25f);growth.Lavish=i==3;
            }
            Brief(f.Floor($"Fouled {m}",foot+SZ*.1f,2.3f,fume,Surface.Fracture,.7f),last,.85f,.3f);
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Flamewalker · Molten Touch · burning handprint ───────────────────────
    // The target's ward shows as a steel breastplate with two shoulder
    // plates. A print of a hand in white fire, a palm and five fingers, is
    // sent across and lands flat on the breast. The steel reddens out from
    // it, the shoulders drop off, and the breastplate runs.
    float F91HcMoltenTouch(Casting c)
    {
        Color steel=Rgb(.5f,.52f,.56f),dark=Rgb(.3f,.31f,.35f),white=Rgb(1,.96f,.8f),lava=Rgb(1,.45f,.1f),red=Rgb(.85f,.2f,.08f),ash=Rgb(.3f,.16f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.26f,go=last-fly,melted=last+.6f;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        int m=c.Marks[0];var foot=HcFoot(c,m);var chest=HcChest(c,m);
        // The breast faces half toward the blow and half toward the camera.
        var face=(-ahead*.6f+cam*.8f).Normalized();var wide=HcAcross(face);var breast=chest+face*.5f;
        HcCharge(f,c,hand,lava,white,go);
        // The armour.
        var plate=f.Hub("Breastplate",breast);plate.StartAt=go-.1f;
        plate.Path.AddRange([breast,breast,breast-SZ*.6f,foot+face*.6f+SZ*.2f]);plate.PathAt.AddRange([0,last-go+.25f,last-go+.45f,melted-go+.1f]);
        plate.Sizes.AddRange([(0,.6f),(.12f,1.2f),(last-go+.25f,1.2f),(last-go+.45f,1),(melted-go+.1f,.3f)]);
        Piece Pl(Piece p)=>HcSpan(On(p,plate),go-.1f,melted,.1f);
        var front=Pl(f.Ovoid("Breast",breast,face,1.1f,.3f,steel,Surface.Runestone));front.FadeIn=.12f;
        var belly=Pl(f.Ovoid("Belly plate",breast-SZ*.5f,face,.9f,.26f,dark,Surface.Runestone));belly.FadeIn=.12f;
        var keel=Pl(f.Limb("Keel",breast+SZ*.5f+face*.16f,breast-SZ*.8f+face*.14f,.07f,dark,Surface.Runestone));keel.FadeIn=.12f;
        for(int k=-1;k<=1;k+=2){
            var at=breast+wide*(k*.7f)+SZ*.5f-face*.1f;
            var shoulder=f.Ovoid($"Shoulder plate {k}",at,(SZ+wide*(k*.5f)).Normalized(),.7f,.2f,steel,Surface.Runestone);shoulder.FadeIn=.12f;
            shoulder.Path.AddRange([at,at,at+wide*(k*.5f)-SZ*.7f,foot+wide*(k*1.1f)+face*.3f+SZ*.12f]);shoulder.PathAt.AddRange([0,last-go+.16f+.06f*(k+1),last-go+.3f+.06f*(k+1),last-go+.48f+.06f*(k+1)]);shoulder.SwingDegrees=k*120;HcSpan(shoulder,go-.1f,melted,.15f);
        }
        // The handprint: flat to the breast, sent from the walker's hand.
        var seat=breast+face*.2f;var course=HcBend(hand,seat,SZ*.5f);
        Vector3 Where(float t)=>t<.06f?hand:t<.06f+fly?course((t-.06f)/fly):t<last-go+.3f?seat:seat-SZ*(.6f*Math.Min(1,(t-(last-go+.3f))/.2f));
        var print=HcTour(f,"Handprint",Where,go-.06f,melted-.1f);
        // Turns from facing the foe to lying on the breast.
        print.Animate=(p,t)=>{float u=Math.Clamp((t-.06f)/fly,0,1);var size=p.Node.Scale;p.Node.Basis=HcTurnTo(-face,(ahead*(1-u)+(-face)*u).Normalized());p.Node.Scale=size;};
        print.Sizes.AddRange([(0,.3f),(.06f,1),(.06f+fly,1.25f),(.06f+fly+.08f,1.1f)]);
        HcLamp(print,c,white,5.5f,3.6f,.03f,last-go+.5f);
        var up=face.Cross(wide).Normalized();if(up.Z<0)up=-up;
        Piece Pr(Piece p)=>HcSpan(On(p,print),go-.06f,melted-.1f,.15f);
        var palm=Pr(f.Ovoid("Palm print",hand,face,.44f,.06f,white,Surface.Plasma,.95f));palm.Sparks=(white,36,1.5f,1.1f);
        for(int i=0;i<5;i++){
            bool thumb=i==4;var along=thumb?(wide*-.9f+up*.4f).Normalized():(up+wide*((i-1.5f)*.22f)).Normalized();var from=hand+(thumb?wide*-.2f:up*.2f+wide*((i-1.5f)*.11f));
            Pr(f.Limb($"Finger print {i}",from,from+along*(thumb?.22f:.34f-.03f*MathF.Abs(i-1.5f)),.09f,white,Surface.Plasma,.95f)).Lavish=i%2==1;
        }
        Pr(f.Light("Print glow",hand,1.6f,lava,Surface.Corona,.6f));
        HcWake(f,"Heat",course,go,fly,5,.9f,white,ash);
        HcBurst(c,HcWorld(m),born+last,6,20);
        Brief(f.Light("Laid on",seat,3.4f,Colors.White.Lerp(lava,.3f),Surface.Starburst,.95f),last-.02f,.28f,.3f);
        // The steel reddens outward in three rings, then runs.
        for(int i=0;i<3;i++){
            var heat=f.Ovoid($"Heat ring {i}",seat-face*(.02f*i),face,.5f+.34f*i,.05f,i==0?white:i==1?lava:red,Surface.Plasma,.7f);HcGrow(heat,last+.06f*i,.1f,last+.5f,.2f);heat.Lavish=i==2;
        }
        for(int i=0;i<5;i++){
            var from=breast+wide*(.4f*(i-2)*.5f)-SZ*.3f+face*.2f;
            var drip=f.Ovoid($"Molten drip {i}",from,SZ,.14f,.3f,i%2==0?lava:white,Surface.Plasma,.9f);drip.Path.AddRange([from,foot+face*.6f+wide*(.3f*(i-2))+SZ*.06f]);Brief(drip,last+.16f+.07f*i,.3f);drip.Lavish=i%2==1;
        }
        for(int i=0;i<3;i++){var smoke=f.Light($"Smoke {i}",breast+SpScatter(i,.3f),1.3f,ash,Surface.Smoke,.5f);Brief(smoke,last+.1f+.08f*i,.7f,.5f);smoke.Travel=SZ*.8f;smoke.GrowTo=1.9f;smoke.Blend=Blend.Alpha;smoke.Lavish=i==1;}
        var pool=f.Floor("Molten pool",foot+face*.4f+SZ*.1f,1.2f,lava,Surface.Accretion,.85f);Brief(pool,last+.3f,.7f,.5f);pool.GrowTo=2;pool.SpinDegreesPerSecond=40;
        Brief(f.Floor("Stripped",foot+SZ*.09f,2.6f,red,Surface.Fracture,.7f),last,.9f,.3f);
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Alpine Wendigo · Snow Roar · snowflakes and fur ruffs ────────────────
    // The wendigo roars a cone of snow, and great snowflakes tumble out of
    // it, six arms each with a fork at the tip. One comes down on every
    // ally and breaks on its shoulders into a ruff of white fur.
    float F92HcSnowRoar(Casting c)
    {
        Color flake=Rgb(.75f,.9f,1),snow=Rgb(.66f,.68f,.72f),furc=Rgb(.62f,.63f,.66f),shade=Rgb(.4f,.48f,.6f),pale=Rgb(.92f,.97f,1),deep=Rgb(.1f,.24f,.44f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born;
        c.Beats(formed:born+.34f,act:hit-.5f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        var mouth=SpMouth(c);var self=W(c.Source-c.Centre);
        var up=(ahead*.6f+SZ*.8f).Normalized();
        HcLamp(f.Hub("Roar lamp",mouth),c,flake,6.5f,3,last-.6f,last+.2f);
        var breath=f.Limb("Snow breath",mouth+up*2.2f,mouth,1.8f,snow,Surface.Plasma,.45f,Shape.Cone);breath.UvScroll=new(0,-2);HcGrow(breath,last-.6f,.14f,last+.1f,.3f);
        for(int i=0;i<3;i++){
            var ring=f.Add($"Roar {i}",Shape.Torus,mouth,.3f,.3f,i==2?pale:flake,Surface.Plain,Aim(up)+new Vector3(90,0,0),.8f);ring.Thickness=.045f;ring.Segments=28;Brief(ring,last-.6f+.15f*i,.42f);ring.GrowTo=5.5f;ring.Travel=up*1.6f;ring.Lavish=i!=2;
            var shake=f.Floor($"Shaken snow {i}",self+SZ*.1f,2.4f,snow,Surface.Wave,.7f);Brief(shake,last-.58f+.15f*i,.5f,.3f);shake.GrowTo=3+i;shake.Lavish=i<2;
        }
        for(int n=0;n<c.Marks.Length;n++){
            int m=c.Marks[n];var foot=HcFoot(c,m);float tall=SpEyes(m);var shoulders=foot+SZ*(tall*.82f);
            float fly=.36f,land=last-.06f*(c.Marks.Length-1-n),go=land-fly,end=land+.02f,big=.9f+.2f*(n%2);
            var from=mouth+up*1;var fall=HcLob(from,shoulders+SZ*.3f,1.6f);
            var star=HcRide(f,$"Snowflake {m}",fall,go-.06f,go,fly);HcSpin(star,(cam+SZ*.4f).Normalized(),6+2*n);
            star.Sizes.AddRange([(0,.2f*big),(.06f,big),(.06f+fly,big*1.2f)]);
            HcLamp(star,c,flake,4.5f,2.6f,.03f,.06f+fly);
            Piece Fl(Piece p)=>HcSpan(On(p,star),go-.06f,end,.03f);
            // Six arms in the plane that faces the camera, each with two barbs and a forked tip.
            var across=HcAcross(cam);
            Fl(f.Ovoid($"Flake hub {m}",from,cam,.24f,.1f,pale,Surface.Mint));
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6;var arm=across*MathF.Cos(a)+SZ*MathF.Sin(a);var crossWay=across*-MathF.Sin(a)+SZ*MathF.Cos(a);
                Fl(f.Limb($"Arm {m}/{i}",from+arm*.08f,from+arm*.72f,.07f,flake,Surface.Mint));
                for(int k=-1;k<=1;k+=2){
                    Fl(f.Limb($"Barb {m}/{i}/{k}",from+arm*.36f,from+arm*.54f+crossWay*(k*.18f),.045f,pale,Surface.Mint,kind:Shape.Cone)).Lavish=k>0;
                    Fl(f.Limb($"Fork {m}/{i}/{k}",from+arm*.68f,from+arm*.88f+crossWay*(k*.12f),.045f,flake,Surface.Mint,kind:Shape.Cone)).Lavish=i%2==1;
                }
            }
            HcWake(f,$"Flurry {m}",fall,go,fly,5,.8f,pale,deep);
            HcBurst(c,HcWorld(m,.9f),born+land,3,12);
            Brief(f.Light($"Broke {m}",shoulders,2.4f,Colors.White.Lerp(flake,.3f),Surface.Starburst,.9f),land-.02f,.24f,.3f);
            // The ruff: nine tufts of unequal size round the shoulders, and loose snow off them.
            for(int i=0;i<9;i++){
                float a=i*MathF.Tau/9+.2f*MathF.Sin(i*3f),size=.34f+.14f*MathF.Abs(MathF.Sin(i*1.7f));var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var tuft=f.Limb($"Ruff {m}/{i}",shoulders+radial*.3f,shoulders+radial*(.62f+.1f*(i%2))+SZ*(.08f-.2f*(i%2)),size,i%3==0?shade:furc,Surface.Ivory,kind:Shape.Cone);
                HcGrow(tuft,land+.012f*i,.08f,land+.75f,.25f);tuft.Lavish=i%3==2;
            }
            for(int i=0;i<4;i++){var loose=f.Ovoid($"Loose snow {m}/{i}",shoulders,SZ,.14f,.14f,snow,Surface.Ivory);Arc(loose,shoulders+SpScatter(i,.4f),foot+SpScatter(i+n,.9f)+SZ*.06f,.3f,6);Brief(loose,land+.02f*i,.45f);loose.Lavish=i%2==1;}
            var hardy=f.Light($"Hardy {m}",foot+SZ*1,1.8f,flake,Surface.Corona,.55f);Brief(hardy,land+.12f,.6f,.6f);hardy.Travel=SZ*.6f;hardy.Sparks=(pale,30,.9f,1.1f);
            Brief(f.Floor($"Snowed {m}",foot+SZ*.1f,2.2f,snow,Surface.Fracture,.7f),land,.8f,.3f);
        }
        f.Lasts(last+1.05f);
        return born+last-.6f;
    }

    // ── Berserker · Rally · thrown firebrands ────────────────────────────────
    // The berserker bellows and hurls a burning brand to each ally: a
    // length of wood with a bound head and a flame standing on it. Each
    // turns end over end and comes down head up in the ground beside its
    // ally, burning red.
    float F94HcRally(Casting c)
    {
        Color wood=Rgb(.4f,.28f,.16f),pitch=Rgb(.14f,.1f,.08f),binding=Rgb(.6f,.4f,.2f),flame=Rgb(1,.3f,.1f),hot=Rgb(1,.8f,.35f),ash=Rgb(.3f,.16f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born;
        c.Beats(formed:born+.3f,act:hit-.45f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var mouth=SpMouth(c);var self=W(c.Source-c.Centre);
        HcLamp(f.Hub("Bellow lamp",mouth),c,flame,5.5f,2.8f,last-.55f,last+.2f);
        var ground=f.Floor("Rage ground",self+SZ*.1f,2.6f,flame,Surface.Sundial,.7f);ground.FadeIn=.15f;ground.SpinDegreesPerSecond=-90;SpUntil(ground,last+.4f,.3f);
        for(int i=0;i<3;i++){var bellow=f.Add($"Bellow {i}",Shape.Torus,mouth,.3f,.3f,i==2?hot:flame,Surface.Plain,Aim(ahead)+new Vector3(90,0,0),.8f);bellow.Thickness=.05f;bellow.Segments=26;Brief(bellow,last-.55f+.14f*i,.4f);bellow.GrowTo=5;bellow.Lavish=i!=2;}
        for(int n=0;n<c.Marks.Length;n++){
            int m=c.Marks[n];var foot=HcFoot(c,m);var stand=foot+cam*.95f+SZ*.75f;
            float fly=.36f,land=last-.07f*(c.Marks.Length-1-n),go=land-fly,s0=go-.06f,end=land+.65f;
            var from=hand+SZ*.4f;var toss=HcLob(from,stand,1.8f);
            Vector3 Where(float t)=>t<.06f?from:t<.06f+fly?toss((t-.06f)/fly):stand-SZ*(.25f*Math.Min(1,(t-.06f-fly)/.05f));
            var brand=HcTour(f,$"Brand {m}",Where,s0,end);
            // Two turns end over end, upright when it lands.
            brand.Animate=(p,t)=>{float u=Math.Clamp((t-.06f)/fly,0,1);var size=p.Node.Scale;p.Node.Basis=new Basis(left,(1-u)*MathF.Tau*2);p.Node.Scale=size;};
            brand.Sizes.AddRange([(0,.2f),(.06f,1),(.06f+fly,1.15f),(end-s0-.12f,1.15f),(end-s0,.4f)]);
            HcLamp(brand,c,flame,5,3,.03f,end-s0);
            Piece Br(Piece p)=>HcSpan(On(p,brand),s0,end,.15f);
            Br(f.Limb($"Haft {m}",from-SZ*.7f,from+SZ*.25f,.1f,wood,Surface.Plank));
            Br(f.Limb($"Brand head {m}",from+SZ*.2f,from+SZ*.6f,.22f,pitch,Surface.Runestone));
            for(int k=0;k<2;k++){var wrap=Br(f.Add($"Binding {m}/{k}",Shape.Torus,from+SZ*(.26f+.24f*k),.115f,.115f,binding,Surface.Bark));wrap.Thickness=.03f;wrap.Lavish=k==1;}
            Br(f.Limb($"Haft point {m}",from-SZ*.68f,from-SZ*.95f,.1f,wood,Surface.Plank,kind:Shape.Cone));
            for(int k=0;k<3;k++){
                var tongue=Br(f.Limb($"Brand flame {m}/{k}",from+SZ*.5f+SX*(.08f*(k-1)),from+SZ*(1.15f-.14f*MathF.Abs(k-1))+SX*(.14f*(k-1)),.34f-.06f*MathF.Abs(k-1),k==1?hot:flame,Surface.Plasma,.8f,Shape.Cone));
                tongue.UvScroll=new(0,3);tongue.FlashEvery=.12f+.02f*k;tongue.FlashOn=.1f;tongue.Lavish=k==2;if(k==1)tongue.Sparks=(hot,36,1.6f,1.1f);
            }
            HcWake(f,$"Brand smoke {m}",toss,go,fly,5,.7f,hot,ash);
            HcBurst(c,Places[m]+Vector3.Up*.3f,born+land,3,10);
            Brief(f.Light($"Planted {m}",stand,2.4f,Colors.White.Lerp(flame,.4f),Surface.Starburst,.9f),land-.02f,.24f,.3f);
            var thud=f.Floor($"Planted ring {m}",foot+cam*.95f+SZ*.1f,.8f,flame,Surface.Wave,.8f);Brief(thud,land,.4f,.4f);thud.GrowTo=2.2f;
            // Its light on the ally: red shafts across, and embers going up.
            for(int i=0;i<2;i++){var shaft=f.Streak($"Firelight {m}/{i}",stand+SZ*.5f,foot+SZ*(.4f+.8f*i),.6f,i==0?flame:hot,.45f);Brief(shaft,land+.04f*i,.6f,.5f);shaft.Lavish=i==1;}
            var rage=f.Light($"Enraged {m}",foot+SZ*1,1.8f,flame,Surface.Corona,.55f);Brief(rage,land+.1f,.6f,.6f);rage.Travel=SZ*.6f;rage.Sparks=(hot,30,1,1.1f);
            Brief(f.Floor($"Rallied {m}",foot+SZ*.1f,2.2f,flame,Surface.Sundial,.75f),land,.8f,.3f).SpinDegreesPerSecond=-80;
        }
        f.Lasts(last+1.05f);
        return born+last-.45f;
    }
}
