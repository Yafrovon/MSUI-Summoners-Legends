using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17. This file: the Tempest's spinning top, cyclone and
// dandelion, the Sapling's whirling seed, sproutlings and watering can, the Ancient Protector's bark staves, and
// the Thorn Lasher's whip.
public partial class Valley
{
    static Sculptor[] HandCasts14Table()=>[
        new("kind:78:0","storm top",(v,c)=>v.F78HcStormTop(c),.05f),
        new("kind:78:1:Drain","cyclone seen from above",(v,c)=>v.F78HcEyeOfWind(c),.06f),
        new("kind:78:1:Gust","blown dandelion",(v,c)=>v.F78HcGust(c),.08f),
        new("shelf:hand:kind:80:0","whirling seed",(v,c)=>v.F80HcSeed(c),.04f),
        new("kind:80:1:Mend","sproutlings",(v,c)=>v.F80HcMend(c),0),
        new("kind:80:1:Purify","watering can",(v,c)=>v.F80HcFreshRain(c),0),
        new("shelf:hand:kind:81:1:Roar","bark staves",(v,c)=>v.F81HcForestCry(c),0),
        new("shelf:hand:kind:82:0","thorn whip",(v,c)=>v.F82HcWhip(c),.06f)];

    // ── Tempest · Spark · storm top ──────────────────────────────────────────
    // A small whirlwind shaped like a spinning top, a blue funnel with three
    // belts round it standing on a point of lightning, is set spinning and
    // sent skittering to the target. It drills into the foe and flies apart.
    float F78HcStormTop(Casting c,bool study=false)
    {
        Color wind=Rgb(.3f,.65f,1),pale=Rgb(.3f,.7f,1),bolt=Rgb(.95f,1,1),deep=Rgb(.08f,.2f,.45f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.28f,go=last-fly;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var low=hand;low.Z=.75f;var at=foot-ahead*.4f+SZ*.75f;
        // It skitters: a wavering line along the ground with small hops.
        Vector3 Skitter(float u)=>(u<.15f?hand.Lerp(low,u/.15f):low.Lerp(at,(u-.15f)/.85f))+left*(.5f*MathF.Sin(u*MathF.Tau*2)*(1-u))+SZ*(.12f*MathF.Abs(MathF.Sin(u*MathF.PI*5)));
        HcCharge(f,c,hand,wind,pale,go);
        var top=HcRide(f,"Top",Skitter,.05f,go,fly);HcSpin(top,SZ,34);
        top.Sizes.AddRange([(0,.1f),(.2f,1.1f),(go-.05f,1.2f),(last-.05f,1.5f)]);
        HcLamp(top,c,wind,5.5f,3.6f,.08f,last-.05f);
        Piece Tp(Piece p,float from=.05f)=>HcSpan(On(p,top),from,last,.03f);
        var funnel=Tp(f.Limb("Funnel",hand+SZ*.55f,hand-SZ*.45f,1,wind,Surface.Mint,kind:Shape.Cone));
        var veil=Tp(f.Limb("Funnel veil",hand+SZ*.6f,hand-SZ*.5f,1.2f,pale,Surface.Plasma,.4f,Shape.Cone),.08f);veil.UvScroll=new(3,0);veil.Sparks=(bolt,36,1.7f,1.1f);
        for(int i=0;i<3;i++){var belt=Tp(f.Add($"Belt {i}",Shape.Torus,hand+SZ*(.4f-.3f*i),.5f-.14f*i,.5f-.14f*i,i==1?bolt:pale,Surface.Mint,new(6*(i-1),5,0)),.08f+.02f*i);belt.Thickness=.045f;belt.Segments=22;}
        Tp(f.Ovoid("Cap",hand+SZ*.56f,SZ,.9f,.12f,deep,Surface.Mint),.08f);
        var point=Tp(f.Limb("Point",hand-SZ*.4f,hand-SZ*.72f,.12f,bolt,Surface.Plasma,.95f,Shape.Cone),.1f);point.FlashEvery=.08f;point.FlashOn=.06f;
        for(int i=0;i<2;i++){var whisker=Tp(f.Limb($"Spark arm {i}",hand+new Vector3(.5f*(i*2-1),0,.3f),hand+new Vector3(.85f*(i*2-1),.2f,.1f),.05f,bolt,Surface.Plasma,.95f,Shape.Cone),.12f);whisker.FlashEvery=.1f+.03f*i;whisker.FlashOn=.06f;whisker.Lavish=i==1;}
        HcWake(f,"Storm wake",Skitter,go,fly,6,.9f,pale,deep);
        for(int i=0;i<4;i++){
            float u=.25f+.2f*i;var scar=Skitter(u);scar.Z=.09f;
            var scratch=f.Floor($"Scratch {i}",scar,.7f,bolt,Surface.Corona,.75f);Brief(scratch,go+fly*u,.45f,.5f);scratch.Lavish=i%2==1;
        }
        HcBurst(c,HcWorld(m),born+last,5,20);
        Brief(f.Light("Drilled",chest,3.2f,Colors.White.Lerp(wind,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        // It flies apart: the belts spring off, and four crooked sparks go up the foe.
        for(int i=0;i<3;i++){
            var loose=f.Add($"Thrown belt {i}",Shape.Torus,at+SZ*(.4f-.3f*i),.5f-.14f*i,.5f-.14f*i,i==1?bolt:pale,Surface.Mint);loose.Thickness=.045f;loose.Segments=22;
            Brief(loose,last+.02f*i,.4f);loose.GrowTo=3.2f;loose.Travel=SZ*(.4f+.4f*i);loose.SpinDegreesPerSecond=500;loose.Lavish=i==2;
        }
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4;var from=foot+new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.2f);var mid=chest+new Vector3(.5f*MathF.Cos(a+1),.5f*MathF.Sin(a+1),0);
            var arc=f.Limb($"Climbing spark {i}/a",from,mid,.07f,bolt,Surface.Plasma,.95f);Brief(arc,last+.03f*i,.28f);arc.FlashEvery=.07f;arc.FlashOn=.05f;arc.Lavish=i%2==1;
            var arc2=f.Limb($"Climbing spark {i}/b",mid,chest+SZ*(.9f+.1f*i),.05f,pale,Surface.Plasma,.95f,Shape.Cone);Brief(arc2,last+.03f*i,.28f);arc2.FlashEvery=.07f;arc2.FlashOn=.05f;arc2.Lavish=true;
        }
        var column=f.Streak("Updraught",foot+SZ*.1f,foot+SZ*(SpEyes(m)+1.2f),.9f,pale,.5f,Surface.Slipstream);Brief(column,last,.45f,.5f);
        if(!study||WeatherStudy?.Success==true){
            var eddy=Brief(f.Floor("Storm scar",foot+SZ*.1f,study?3.13f:2.4f,wind,Surface.Accretion,.8f),last,.85f,.3f);
            eddy.SpinDegreesPerSecond=420;
            if(study){
                eddy.Animate=(part,t)=>part.Node.Basis=new Basis(SZ,7.33f*t-4*t*t).Scaled(part.Node.Scale);
                WeatherSlow(c,f,m,last+.081f);
            }
        }
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Tempest · Eye of Wind · cyclone seen from above ──────────────────────
    // A flat wheel of cloud, two long arms winding in to a clear eye, forms
    // over the target's head and turns. What the foe held is drawn up
    // through the eye as a bright bead, and the wheel sails back to the
    // tempest with the bead riding in its middle.
    float F78HcEyeOfWind(Casting c,bool study=false)
    {
        Color cloud=Rgb(.64f,.66f,.7f),shade=Rgb(.35f,.42f,.55f),wind=Rgb(.5f,.75f,1),bead=Rgb(1,.9f,.5f),deep=Rgb(.1f,.2f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,form=last-.45f,lift=last+.2f,home=last+.6f,gone=home+.2f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var over=foot+SZ*(SpEyes(m)+1.1f);var back=hand+SZ*1.2f;
        HcCharge(f,c,hand,wind,cloud,form);
        if(study){
            HcWake(f,"Upward draw",HcBend(hand,over,SZ*1.231f),.035f,form-.036f,17,1.04f,bead,shade);
            Brief(f.Light("Disturbance",over,3.118f,cloud,Surface.Corona,.963f),form-.197f,.72f,.13f);
        }
        Vector3 Where(float t)=>t<lift-form?over:over.Lerp(back,Math.Min(1,(t-(lift-form))/(home-lift)))+SZ*(.5f*MathF.Sin(Math.Min(1,(t-(lift-form))/(home-lift))*MathF.PI));
        var wheel=HcTour(f,"Cyclone",Where,form,gone);HcSpin(wheel,SZ,-7);
        wheel.Sizes.AddRange([(0,.1f),(.3f,1),(lift-form,1.1f),(home-form,.7f),(gone-form,.2f)]);
        HcLamp(wheel,c,wind,6.5f,3,.1f,gone-form);
        Piece Cy(Piece p,float from)=>HcSpan(On(p,wheel),form+from,gone,.15f);
        // Two arms on a winding line: eight heaps each, big at the eye wall and small at the tail.
        for(int arm=0;arm<2;arm++)for(int i=0;i<8;i++){
            float turn=arm*MathF.PI+i*.52f,r=.42f+.2f*i,big=.62f-.055f*i+.08f*MathF.Sin(i*2.3f);
            Cy(f.Ovoid($"Arm {arm}/{i}",over+new Vector3(r*MathF.Cos(turn),r*MathF.Sin(turn),.05f*MathF.Sin(i*1.9f)),SZ,big,big*.45f,i%3==2?shade:cloud,Surface.Ivory),.03f*i).Lavish=i>=6;
        }
        var wall=Cy(f.Add("Eye wall",Shape.Torus,over,.4f,.4f,cloud,Surface.Ivory),0);wall.Thickness=.13f;wall.Segments=26;
        Cy(f.Ovoid("Eye",over-SZ*.02f,SZ,.56f,.06f,deep,Surface.Runestone),.05f);
        for(int i=0;i<3;i++){var streak=Cy(f.Add($"Wind band {i}",Shape.Torus,over+SZ*.06f,.8f+.4f*i,.8f+.4f*i,wind,Surface.Plain,default,.6f),.1f+.04f*i);streak.Thickness=.02f;streak.Segments=30;streak.Lavish=i==1;}
        // The pull under it, and the bead that comes up.
        var funnel=f.Limb("Updraught",over-SZ*.1f,foot+SZ*.2f,1.1f,wind,Surface.Plasma,.4f,Shape.Cone);funnel.UvScroll=new(2.5f,2);HcGrow(funnel,form+.15f,.15f,lift+.1f,.2f);
        for(int i=0;i<3;i++){var hoop=f.Add($"Drawn hoop {i}",Shape.Torus,foot+SZ*.3f,.7f,.7f,i==1?cloud:wind,Surface.Plain,default,.7f);hoop.Thickness=.03f;hoop.Segments=26;Brief(hoop,form+.2f+.12f*i,.36f);hoop.GrowTo=.4f;hoop.Travel=SZ*(SpEyes(m)+.7f);hoop.Lavish=i!=1;}
        HcBurst(c,HcWorld(m),born+last,5,14);
        Brief(f.Light("Drawn out",chest,3,Colors.White.Lerp(wind,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        Vector3 Bead(float t)=>t<lift-last?chest.Lerp(over,t/(lift-last)):Where(t+last-form)+SZ*.12f;
        var prize=HcTour(f,"Bead",Bead,last,gone);prize.Sizes.AddRange([(0,.3f),(.1f,1),(home-last,.8f),(gone-last,.1f)]);
        if(study){
            var gold=HcSpan(On(f.Ovoid("Bar",chest+HcCam(c)*.472f+SZ*.303f,SZ,.733f,.756f,new Color("ff9521"),Surface.Mint),prize),last,gone,.17f);
            gold.Natural=true;
        }
        HcSpan(On(f.Ovoid("Bead body",chest,SZ,.36f,.4f,bead,Surface.Plasma,.95f),prize),last,gone,.08f).Sparks=(bead,36,1.3f,1.1f);
        HcSpan(On(f.Light("Bead light",chest,1.5f,bead,Surface.Corona,.6f),prize),last,gone,.08f);
        HcWake(f,"Sailing home",u=>Where(lift-form+u*(home-lift)),lift,home-lift,6,1,cloud,deep);
        if(!study)Brief(f.Floor("Robbed",foot+SZ*.1f,2.4f,wind,Surface.Accretion,.75f),last,.9f,.3f).SpinDegreesPerSecond=-300;
        else Brief(f.Light("Absorb",back,3.93f,wind,Surface.Corona,.92f),home-.097f,.476f).GrowTo=.19f;
        Brief(f.Light("Home",back,2.6f,Colors.White.Lerp(wind,.4f),Surface.Starburst,.85f),home-.02f,.28f,.3f);
        f.Lasts(last+1.05f);
        return born+form;
    }

    // ── Tempest · Gust · blown dandelion ─────────────────────────────────────
    // A head of white seed as big as a shield stands on a green stalk before
    // the tempest. One breath strips it: every seed, a dark grain under a
    // tuft of down, lifts off and streams across the enemy line, and the
    // bare stalk bends after them.
    float F78HcGust(Casting c,bool study=false)
    {
        Color down=Rgb(.66f,.67f,.68f),grain=Rgb(.36f,.26f,.16f),stalk=Rgb(.4f,.7f,.3f),wind=Rgb(.9f,.96f,1),dust=Rgb(.42f,.4f,.34f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,blow=last-.34f,done=last+.3f;
        c.Beats(formed:born+.32f,act:hit-.34f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var self=W(c.Source-c.Centre);var rootAt=self+ahead*1.3f;var headAt=rootAt+SZ*1.9f;
        HcCharge(f,c,hand,wind,down,blow);
        if(study){
            Ground(f,rootAt,2.53f,grain,stalk,false,1.947f);
            HcWake(f,"Bent grass",HcBend(hand,rootAt,SZ*.23f),.011f,.192f,5,.61f,stalk,down);
        }
        // The stalk bends with the breath.
        var stem=f.Hub("Stalk",rootAt);stem.Hinge=left;stem.Turn.AddRange([(0,0),(blow-.04f,-6),(blow+.1f,24),(done,10)]);
        stem.Sizes.AddRange([(0,.1f),(.3f,1),(done,1),(done+.2f,.3f)]);
        if(study){
            stem.Path.AddRange([rootAt-SZ*2.39f,rootAt-SZ*2.39f,rootAt,rootAt,rootAt-SZ*2.39f]);
            stem.PathAt.AddRange([0,.077f,.294f,done-.126f,done+.137f]);
            stem.Turn.Clear();stem.Turn.AddRange([(0,0),(blow-.04f,-4),(blow+.21f,11),(done,54)]);
        }
        HcLamp(f.Hub("Head lamp",headAt),c,wind,6,2.8f,.15f,blow+.15f);
        Piece St(Piece p,float from,float to)=>HcSpan(On(p,stem),from,to,.15f);
        St(f.Limb("Stalk lower",rootAt,rootAt+SZ*1+ahead*.06f,.1f,stalk,Surface.Bark),.04f,done+.2f);
        St(f.Limb("Stalk upper",rootAt+SZ*1+ahead*.06f,headAt,.08f,stalk,Surface.Bark),.08f,done+.2f);
        St(f.Ovoid("Seed base",headAt,SZ,.3f,.24f,grain,Surface.Bark),.12f,done+.2f);
        for(int k=-1;k<=1;k+=2)St(f.Ovoid($"Leaf {k}",rootAt+left*(k*.4f)+SZ*.2f,(SZ+left*(k*.6f)).Normalized(),.7f,.05f,stalk,Surface.Mint),.06f,done+.2f).Lavish=k>0;
        // Twenty seeds on the head, each on its own line once the breath comes.
        float far=c.Spread+2.4f;
        for(int i=0;i<20;i++){
            float z=1-2*(i+.5f)/20,r=MathF.Sqrt(1-z*z),a=i*2.4f;var dir=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),z);
            var seat=headAt+dir*.5f;float when=blow+.012f*i+.04f*MathF.Max(0,-dir.Dot(ahead));int lane=i;
            var to=ahead*(far*(.6f+.4f*((i*7)%10)/10f))+left*(c.Spread*(-1+2*((i*3)%10)/9f))+SZ*(.5f+2*((i*5)%10)/10f);
            Vector3 Where(float t)=>t<when-.14f?seat:seat.Lerp(to,MathF.Pow(Math.Min(1,(t-(when-.14f))/(done-when+.1f)),.8f))+SZ*(.25f*MathF.Sin((t-when)*9+lane));
            var seed=HcTour(f,$"Seed {i}",Where,.14f,done+.1f);
            if(study){
                var cloud=Brief(f.Light("Fluff",to,.91f,down,Surface.Smoke,.714f),done-.073f,.427f,.126f);
                cloud.Travel=ahead*(.41f+.06f*(i%5))+SZ*.458f;
                seed.Sizes.AddRange([(0,.001f),(.162f,.001f),(.27f,1.76f),(done-.304f,1.76f),(done-.07f,.06f)]);
            }
            seed.Animate=(p,t)=>{float since=t-(when-.14f);var size=p.Node.Scale;p.Node.Basis=since<0?Basis.Identity:new Basis(left,.4f*MathF.Sin(since*7+lane))*HcTurnTo(dir,(dir+SZ*Math.Min(1,since*3)).Normalized());p.Node.Scale=size;};
            if(!study)seed.Sizes.AddRange([(0,.1f),(.16f,1),(done-.1f,1),(done-.04f,.3f)]);
            HcSpan(On(f.Limb($"Seed stem {i}",seat-dir*.42f,seat,.025f,down,Surface.Ivory),seed),.16f+.004f*i,done+.1f,.15f).Lavish=i%3==2;
            HcSpan(On(f.Ovoid($"Seed grain {i}",seat-dir*.42f,dir,.07f,.12f,grain,Surface.Bark),seed),.16f+.004f*i,done+.1f,.15f).Lavish=i%3==2;
            HcSpan(On(f.Ovoid($"Tuft {i}",seat,dir,.3f,.07f,down,Surface.Ivory),seed),.16f+.004f*i,done+.1f,.15f).Lavish=i%3==2;
        }
        Brief(f.Light("Breath",headAt-ahead*.6f,3,Colors.White.Lerp(wind,.4f),Surface.Starburst,.85f),blow-.02f,.26f,.3f);
        for(int i=0;i<3;i++){var puff=f.Add($"Blown ring {i}",Shape.Torus,headAt-ahead*.5f,.4f,.4f,wind,Surface.Plain,Aim(ahead)+new Vector3(90,0,0),.75f);puff.Thickness=.035f;puff.Segments=26;Brief(puff,blow+.05f*i,.4f);puff.GrowTo=4;puff.Travel=ahead*2.4f;puff.Lavish=i!=0;}
        HcWake(f,"Carried down",u=>headAt.Lerp(ahead*far+SZ*1.4f,u),blow,done-blow,8,1.2f,wind,dust);
        var lead=f.Hub("Seed lamp",headAt);lead.StartAt=blow;lead.Path.AddRange([headAt,ahead*far+SZ*1.4f]);lead.PathAt.AddRange([0,done-blow]);HcLamp(lead,c,wind,6,2.6f,0,done-blow);
        foreach(int m in c.Marks){
            var chest=HcChest(c,m);var foot=HcFoot(c,m);
            HcBurst(c,HcWorld(m),born+last,4,12);
            Brief(f.Light($"Buffeted {m}",chest,2.4f,Colors.White.Lerp(wind,.3f),Surface.Starburst,.9f),last-.02f,.24f,.3f);
            if(study){
                if(WeatherStudy is {Success:true} state&&state.High==m)WeatherSlow(c,f,m,last+.121f);
            }
            for(int i=0;i<3;i++){var blown=f.Streak($"Blown {m}/{i}",chest-ahead*.4f+SZ*(.4f*(i-1)),chest+ahead*2+SZ*(.4f*(i-1)),.4f,wind,.6f,Surface.Slipstream);Brief(blown,last+.03f*i,.35f,.4f);blown.Lavish=i!=1;}
            var kick=f.Light($"Kicked up {m}",foot+SZ*.3f,1.3f,dust,Surface.Smoke,.5f);Brief(kick,last,.6f,.5f);kick.Travel=ahead*1.2f+SZ*.4f;kick.GrowTo=1.9f;kick.Blend=Blend.Alpha;
            var press=f.Floor($"Windswept {m}",foot+SZ*.1f,2.3f,wind,Surface.Wave,.7f);Brief(press,last,.6f,.4f);press.GrowTo=1.6f;
        }
        f.Lasts(last+1.05f);
        return born+blow;
    }

    // ── Sapling · Spark · whirling seed ──────────────────────────────────────
    // A seed with two papery wings is thrown and comes whirling down on the
    // target like a maple key, lit from inside. Where it lands a shoot
    // bursts up with two leaves, and withers as fast as it came.
    float F80HcSeed(Casting c)
    {
        Color nut=Rgb(.85f,.9f,.35f),wingc=Rgb(.75f,.62f,.35f),light=Rgb(.9f,1,.6f),shoot=Rgb(.4f,.8f,.3f),sear=Rgb(.5f,.4f,.2f),deep=Rgb(.1f,.3f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.28f,go=last-fly;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var course=HcLob(hand,chest+SZ*.2f,1.3f);
        HcCharge(f,c,hand,nut,light,go);
        var key=HcRide(f,"Seed",course,.05f,go,fly);HcSpin(key,(SZ+SX*.15f).Normalized(),28);
        key.Sizes.AddRange([(0,.1f),(.2f,1.3f),(go-.05f,1.4f),(last-.05f,1.7f)]);
        HcLamp(key,c,light,5.5f,3.4f,.08f,last-.05f);
        Piece Sd(Piece p,float from=.05f)=>HcSpan(On(p,key),from,last,.03f);
        var kernel=Sd(f.Ovoid("Nut",hand,SZ,.3f,.36f,nut,Surface.Plasma,.95f));kernel.Sparks=(light,36,1.5f,1.1f);
        Sd(f.Ovoid("Husk",hand-SZ*.1f,SZ,.34f,.2f,wingc,Surface.Bark),.07f);
        for(int k=-1;k<=1;k+=2){
            Sd(f.Ovoid($"Wing {k}",hand+SX*(k*.42f)+SZ*.1f,(SZ+SY*(k*.35f)).Normalized(),.6f,.03f,wingc,Surface.Folio),.08f);
            Sd(f.Ovoid($"Wing end {k}",hand+SX*(k*.8f)+SZ*.14f,(SZ+SY*(k*.35f)).Normalized(),.36f,.03f,wingc*1.15f,Surface.Folio),.1f);
            Sd(f.Limb($"Wing rib {k}",hand+SX*(k*.1f)+SZ*.1f,hand+SX*(k*.95f)+SZ*.18f,.03f,sear,Surface.Bark),.1f).Lavish=k>0;
        }
        Sd(f.Light("Seed glow",hand,1.6f,light,Surface.Corona,.6f),.1f);
        HcWake(f,"Light trail",course,go,fly,7,.8f,light,deep);
        HcBurst(c,HcWorld(m),born+last,5,16);
        Brief(f.Light("Sprouted",chest,3,Colors.White.Lerp(nut,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var ring=f.Add("Seed ring",Shape.Torus,chest,.45f,.45f,light,Surface.Plain,default,.85f);ring.Thickness=.05f;ring.Segments=28;Brief(ring,last,.34f);ring.GrowTo=3.2f;
        // The shoot: a stem in two lengths, two leaves that open, and then all of it turns brown and drops.
        var tall=SpEyes(m)+.7f;var beside=foot-ahead*.5f;
        var shootHub=f.Hub("Shoot",beside);shootHub.StartAt=last;shootHub.Sizes.AddRange([(0,.05f),(.14f,1.1f),(.2f,1),(.5f,1),(.7f,.5f)]);
        shootHub.Hinge=left;shootHub.Turn.AddRange([(0,0),(.5f,0),(.7f,50)]);
        HcSpan(On(f.Limb("Shoot stem",beside,beside+SZ*(tall*.55f)+ahead*.15f,.12f,shoot,Surface.Bark),shootHub),last,last+.75f,.2f);
        HcSpan(On(f.Limb("Shoot tip",beside+SZ*(tall*.55f)+ahead*.15f,beside+SZ*tall+ahead*.4f,.09f,shoot,Surface.Bark,kind:Shape.Cone),shootHub),last+.05f,last+.75f,.2f);
        for(int k=-1;k<=1;k+=2){
            var leafHub=On(f.Hub($"Shoot leaf {k}",beside+SZ*(tall*.55f)+ahead*.15f),shootHub);leafHub.StartAt=last;leafHub.Hinge=ahead;leafHub.Turn.AddRange([(0,k*80),(.1f,k*80),(.22f,-k*10),(.5f,0),(.65f,k*60)]);
            HcSpan(On(f.Ovoid($"Shoot blade {k}",beside+SZ*(tall*.55f)+ahead*.15f+left*(k*.45f)+SZ*.1f,SZ,.7f,.05f,shoot,Surface.Mint),leafHub),last+.08f,last+.75f,.2f);
        }
        for(int i=0;i<3;i++){
            var withered=f.Ovoid($"Dead leaf {i}",chest,(SZ+SX*.5f).Normalized(),.3f,.04f,sear,Surface.Folio);Arc(withered,beside+SZ*(tall*.6f)+SpScatter(i,.4f),foot+SpScatter(i,1)+SZ*.06f,.2f,7);Brief(withered,last+.5f+.04f*i,.4f);withered.SwingDegrees=260;withered.Lavish=i!=0;
        }
        Brief(f.Floor("Rooted",foot+SZ*.1f,2.3f,shoot,Surface.Fracture,.75f),last,.85f,.3f);
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Sapling · Mend · sproutlings ─────────────────────────────────────────
    // A sproutling no taller than a boot runs out to each ally: a stem for a
    // body, a round bud for a head with two eyes and a smile, and two
    // leaves for arms that wave. It skips once round the ally, throws up
    // its arms and goes back into the ground.
    float F80HcMend(Casting c)
    {
        Color stemc=Rgb(.4f,.75f,.3f),bud=Rgb(.7f,.95f,.4f),leaf=Rgb(.35f,.8f,.3f),dark=Rgb(.08f,.14f,.05f),gold=Rgb(1,.92f,.5f),deep=Rgb(.08f,.3f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born;
        c.Beats(formed:born+.3f,act:hit-.5f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);var self=W(c.Source-c.Centre);
        HcCharge(f,c,hand,stemc,bud,last-.58f);
        for(int n=0;n<c.Marks.Length;n++){
            int m=c.Marks[n],lane=n;var foot=HcFoot(c,m);
            var flat=foot-self;flat.Z=0;bool same=flat.Length()<.6f;var d=same?ahead:flat.Normalized();var from=same?self-d*1.6f:self+d*.7f;
            float run=.24f,skip=.3f,cheer=.14f,go=last-.56f+.04f*n,end=go+run+skip+cheer+.14f;
            Vector3 Where(float t)=>t<run?from.Lerp(foot+d*-.85f,t/run)+SZ*(.2f*MathF.Abs(MathF.Sin(t/run*MathF.PI*3))):
                t<run+skip?foot+new Vector3(.85f*MathF.Cos(MathF.Atan2(-d.Y,-d.X)+(t-run)/skip*MathF.Tau),.85f*MathF.Sin(MathF.Atan2(-d.Y,-d.X)+(t-run)/skip*MathF.Tau),.22f*MathF.Abs(MathF.Sin((t-run)/skip*MathF.PI*4))):
                foot-d*.85f-SZ*(.9f*Math.Clamp((t-run-skip-cheer)/.14f,0,1));
            var sprite=HcTour(f,$"Sproutling {m}",Where,go,end);
            sprite.Sizes.AddRange([(0,.2f),(.08f,1.3f),(run+skip,1.3f),(run+skip+.05f,1.5f),(run+skip+cheer,1.3f)]);
            if(n==0)HcLamp(sprite,c,bud,4,2.2f,.03f,run+skip+cheer);
            var o=Where(0);
            Piece Sp(Piece p)=>HcSpan(On(p,sprite),go,end,.08f);
            Sp(f.Limb($"Body {m}",o+SZ*.05f,o+SZ*.42f,.14f,stemc,Surface.Bark));
            Sp(f.Ovoid($"Head {m}",o+SZ*.56f,SZ,.36f,.34f,bud,Surface.Mint));
            Sp(f.Limb($"Sprig {m}",o+SZ*.7f,o+SZ*.95f+across*.06f,.07f,leaf,Surface.Mint,kind:Shape.Cone));
            for(int k=-1;k<=1;k+=2){
                Sp(f.Ovoid($"Eye {m}/{k}",o+SZ*.6f+cam*.16f+across*(k*.08f),cam,.06f,.04f,dark,Surface.Runestone));
                var arm=On(f.Hub($"Arm {m}/{k}",o+SZ*.36f+across*(k*.06f)),sprite);arm.StartAt=go;arm.Hinge=cam;
                for(int j=0;j<=10;j++){float t=j*.07f;bool up=t>run+skip;arm.Turn.Add((t,up?-k*70:-k*(j%2==0?-20:25)));}
                HcSpan(On(f.Ovoid($"Leaf arm {m}/{k}",o+SZ*.36f+across*(k*.26f),cam,.36f,.04f,leaf,Surface.Mint),arm),go,end,.08f);
            }
            for(int j=0;j<3;j++)Sp(f.Ovoid($"Smile {m}/{j}",o+SZ*(.5f-.012f*(j==1?1:0))+cam*.17f+across*(.045f*(j-1)),cam,.035f,.03f,dark,Surface.Runestone)).Lavish=true;
            for(int k=-1;k<=1;k+=2)Sp(f.Ovoid($"Foot {m}/{k}",o+across*(k*.08f)+SZ*.03f,SZ,.12f,.06f,stemc,Surface.Bark)).Lavish=k>0;
            // What it leaves round the ally: a ring of little shoots, and sparkles.
            for(int i=0;i<6;i++){
                float a=MathF.Atan2(-d.Y,-d.X)+i*MathF.Tau/6,when=go+run+skip*i/6f;var at=foot+new Vector3(.85f*MathF.Cos(a),.85f*MathF.Sin(a),0);
                var tiny=f.Limb($"Tiny shoot {m}/{i}",at,at+SZ*(.24f+.08f*(i%2)),.08f,i%2==0?leaf:bud,Surface.Mint,kind:Shape.Cone);HcGrow(tiny,when,.08f,end+.3f,.25f);tiny.Lavish=i%2==1;
                var twinkle=f.Light($"Sparkle {m}/{i}",at+SZ*(.5f+.3f*(i%3)),.5f,gold,Surface.Starburst,.9f);Brief(twinkle,when+.04f,.3f,.4f);twinkle.Lavish=i%2==0;
            }
            float healed=go+run+skip+.05f;
            HcBurst(c,Places[m]+Vector3.Up*.5f,born+healed,2,0);
            Brief(f.Light($"Cheer {m}",foot+SZ*.8f,2.2f,Colors.White.Lerp(bud,.4f),Surface.Starburst,.85f),healed-.02f,.24f,.3f);
            Brief(f.Streak($"Green rise {m}",foot+SZ*.1f,foot+SZ*(SpEyes(m)+.8f),.9f,bud,.45f,Surface.Slipstream),healed,.5f,.5f);
            HcWake(f,$"Run {m}",u=>Where(u*run)+SZ*.3f,go,run,3,.5f,bud,deep);
            Brief(f.Floor($"Mend ground {m}",foot+SZ*.1f,2.2f,stemc,Surface.Accretion,.75f),go+run,.9f,.3f).SpinDegreesPerSecond=120;
            var mend=f.Light($"Mended {m}",foot+SZ*1,1.8f,gold,Surface.Corona,.6f);Brief(mend,healed+.05f,.6f,.6f);mend.Travel=SZ*.6f;mend.Sparks=(bud,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+last-.58f;
    }

    // ── Sapling · Fresh Rain · watering can ──────────────────────────────────
    // A tin watering can as tall as the sapling rises over the party: a
    // drum, a hooped handle and a long spout with a rose on its end. It
    // tips and sprinkles each ally in turn, and a green sprout opens its
    // two leaves at the feet of every one it wets.
    float F80HcFreshRain(Casting c)
    {
        Color tin=Rgb(.5f,.56f,.58f),band=Rgb(.3f,.36f,.4f),water=Rgb(.4f,.8f,.95f),lit=Rgb(.8f,.96f,1),shoot=Rgb(.4f,.82f,.3f),grime=Rgb(.2f,.16f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,tip=last-.42f,done=last+.5f;
        c.Beats(formed:born+.34f,act:hit-.42f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        var hang=SZ*3.2f+cam*.6f;
        HcCharge(f,c,hand,water,lit,tip);
        var can=f.Hub("Can",hang);
        can.Path.AddRange([hang-SZ*1.4f,hang,hang]);can.PathAt.AddRange([0,.3f,done]);
        // Tips toward its spout, which lies along the line the camera looks across.
        can.Hinge=cam;can.Turn.AddRange([(0,10),(tip-.04f,10),(tip+.1f,-38),(last+.25f,-38),(done,0)]);
        can.Sizes.AddRange([(0,.1f),(.3f,1),(done,1),(done+.2f,.3f)]);
        HcLamp(can,c,lit,9,3,tip,done);
        Piece Cn(Piece p,float from)=>HcSpan(On(p,can),from,done+.2f,.15f);
        Cn(f.Limb("Drum",hang-SZ*.5f,hang+SZ*.5f,1,tin,Surface.Runestone),.02f);
        for(int i=0;i<2;i++){var hoop=Cn(f.Add($"Drum hoop {i}",Shape.Torus,hang+SZ*(-.42f+.84f*i),.52f,.52f,band,Surface.Runestone),.05f);hoop.Thickness=.04f;hoop.Segments=26;}
        Cn(f.Ovoid("Water inside",hang+SZ*.46f,SZ,.9f,.08f,water,Surface.Mint),.08f);
        var handle=Cn(f.Add("Handle",Shape.Torus,hang-across*.62f+SZ*.1f,.4f,.4f,band,Surface.Runestone,Aim(cam)+new Vector3(90,0,0)),.08f);handle.Thickness=.045f;handle.Segments=22;
        var spoutEnd=hang+across*1.5f+SZ*.55f;
        Cn(f.Limb("Spout",hang+across*.45f-SZ*.25f,spoutEnd,.14f,tin,Surface.Runestone),.1f);
        Cn(f.Limb("Rose",spoutEnd+(across+SZ*.5f).Normalized()*.3f,spoutEnd-(across+SZ*.5f).Normalized()*.05f,.5f,band,Surface.Runestone,kind:Shape.Cone),.14f);
        Cn(f.Limb("Brace",hang+across*.5f+SZ*.35f,hang+across*1+SZ*.2f,.04f,band,Surface.Runestone),.12f).Lavish=true;
        // Where the rose is once the can has tipped.
        var roseAt=hang+across*1.45f-SZ*.45f;
        Brief(f.Light("Tipped",roseAt,2.4f,Colors.White.Lerp(water,.4f),Surface.Starburst,.85f),tip+.08f,.24f,.3f);
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);var crown=HcCrown(c,m);float land=last+.03f*n-.03f*(c.Marks.Length-1);
            var pour=HcLob(roseAt,crown,.6f);
            // The sprinkle: nine drops of unequal size, one behind another, down the same curve.
            for(int i=0;i<9;i++){
                float big=.1f+.07f*MathF.Abs(MathF.Sin(i*2.3f+n)),start=land-.24f+.03f*i;
                var drop=f.Ovoid($"Drop {m}/{i}",roseAt,SZ,big,big*1.6f,i%2==0?water:lit,Surface.Mint);
                for(int j=0;j<=8;j++)drop.Path.Add(pour(j/8f)+SpScatter(i+n,.3f)*(j/8f));
                drop.Duration=.22f;HcSpan(drop,start,start+.22f,.03f);drop.Lavish=i%3==2;
            }
            var arc=f.Streak($"Sprinkle {m}",roseAt,crown,.5f,lit,.45f,Surface.Slipstream);Brief(arc,land-.2f,.6f,.5f);
            HcBurst(c,HcWorld(m,1),born+land,3,0);
            Brief(f.Light($"Wetted {m}",crown,2.2f,Colors.White.Lerp(water,.4f),Surface.Starburst,.85f),land-.02f,.24f,.3f);
            // What washes off, and the wet ring it leaves.
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+n;var from=chest+new Vector3(.36f*MathF.Cos(a),.36f*MathF.Sin(a),.2f);var down=foot+new Vector3(.85f*MathF.Cos(a),.85f*MathF.Sin(a),.06f);
                var run=f.Ovoid($"Washed off {m}/{i}",from,SZ,.16f,.28f,grime,Surface.Runestone);run.Path.AddRange([from,down]);Brief(run,land+.04f*i,.3f);run.Lavish=i%2==1;
            }
            var wash=f.Add($"Wash ring {m}",Shape.Torus,crown,.6f,.6f,water,Surface.Mint);wash.Thickness=.07f;wash.Segments=24;Brief(wash,land,.5f);wash.Travel=-SZ*(SpEyes(m)+.1f);
            Brief(f.Floor($"Puddle {m}",foot+SZ*.1f,2.2f,water,Surface.Accretion,.75f),land+.1f,.8f,.3f).SpinDegreesPerSecond=-50;
            // The sprout.
            var beside=foot+cam*.9f+across*.2f;
            var stem=f.Limb($"Sprout stem {m}",beside,beside+SZ*.5f,.08f,shoot,Surface.Bark);HcGrow(stem,land+.12f,.12f,done+.1f,.25f);
            for(int k=-1;k<=1;k+=2){
                var leafHub=f.Hub($"Sprout leaf {m}/{k}",beside+SZ*.5f);leafHub.StartAt=land+.2f;leafHub.Hinge=cam;leafHub.Turn.AddRange([(0,k*85),(.14f,-k*8),(.24f,k*6),(.34f,0)]);
                var blade=On(f.Ovoid($"Sprout blade {m}/{k}",beside+SZ*.55f+across*(k*.3f),cam,.5f,.04f,shoot,Surface.Mint),leafHub);HcGrow(blade,land+.2f,.08f,done+.1f,.25f);
            }
            var clean=f.Light($"Cleansed {m}",foot+SZ*1,1.8f,lit,Surface.Corona,.55f);Brief(clean,land+.15f,.6f,.6f);clean.Travel=SZ*.5f;clean.Sparks=(lit,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+tip;
    }

    // ── Ancient Protector · Forest Cry · bark staves ─────────────────────────
    // The old tree roars and slabs of its own bark fly off it, three for
    // each ally, turning as they go. They close round the ally like the
    // staves of a barrel, a twig band snaps tight about them, and they
    // sink into its skin.
    float F81HcForestCry(Casting c)
    {
        Color bark=Rgb(.36f,.24f,.14f),ridge=Rgb(.24f,.16f,.09f),inner=Rgb(.62f,.48f,.3f),moss=Rgb(.4f,.6f,.25f),cry=Rgb(.9f,.85f,.5f),dust=Rgb(.4f,.32f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born;
        c.Beats(formed:born+.34f,act:hit-.5f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var mouth=SpMouth(c);var self=W(c.Source-c.Centre);var trunk=self+SZ*1.3f;
        float[] beats=[last-.55f,last-.38f,last-.2f];
        HcLamp(f.Hub("Roar lamp",mouth),c,cry,6,2.8f,beats[0]-.05f,last+.2f);
        for(int b=0;b<3;b++){
            var ring=f.Add($"Roar {b}",Shape.Torus,mouth,.3f,.3f,cry,Surface.Plain,Aim(ahead)+new Vector3(90,0,0),.8f);ring.Thickness=.045f;ring.Segments=28;Brief(ring,beats[b],.45f);ring.GrowTo=6+b;ring.Lavish=b!=2;
            Brief(f.Light($"Bellow {b}",mouth,2,Colors.White.Lerp(cry,.4f),Surface.Starburst,.9f),beats[b]-.02f,.22f,.3f);
            var shake=f.Floor($"Shaken ground {b}",self+SZ*.1f,2.6f,moss,Surface.Wave,.7f);Brief(shake,beats[b]+.02f,.55f,.3f);shake.GrowTo=3.5f+b;shake.Lavish=b<2;
            for(int i=0;i<3;i++){var leafFall=f.Ovoid($"Shaken leaf {b}/{i}",trunk,(SZ+SX*.5f).Normalized(),.26f,.04f,moss,Surface.Mint);Arc(leafFall,trunk+SZ*1.2f+SpScatter(i+b*3,1),self+SpScatter(i+b,1.6f)+SZ*.06f,.1f,7);Brief(leafFall,beats[b]+.03f*i,.6f);leafFall.SwingDegrees=280;leafFall.Lavish=true;}
        }
        for(int n=0;n<c.Marks.Length;n++){
            int m=c.Marks[n];var foot=HcFoot(c,m);var chest=HcChest(c,m);float tall=SpEyes(m)+.3f;
            float fly=.3f,close=last+.03f*n,go=close-fly,end=close+.6f;
            for(int s=0;s<3;s++){
                float a=s*MathF.Tau/3+.5f+n;var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                var seat=foot+radial*.72f+SZ*(tall*.5f);var wide=seat+radial*.9f;var from=trunk+SpScatter(s+n,.5f);
                var toss=HcLob(from,wide,.9f+.2f*s);float start=go+.03f*s;
                Vector3 Where(float t)=>t<fly?toss(t/fly):t<fly+.08f?wide.Lerp(seat,(t-fly)/.08f):seat.Lerp(seat-radial*.5f,Math.Clamp((t-fly-.4f)/.2f,0,1));
                var stave=HcTour(f,$"Stave {m}/{s}",Where,start,end);
                // It turns over in the air and stands upright when it arrives.
                stave.Animate=(p,t)=>{float u=Math.Clamp(t/fly,0,1);var size=p.Node.Scale;p.Node.Basis=new Basis(radial.Cross(SZ).Normalized(),(1-u)*MathF.Tau*1.5f);p.Node.Scale=size;};
                stave.Sizes.AddRange([(0,.3f),(.08f,1),(fly+.08f,1.1f),(fly+.4f,1),(fly+.6f,.4f)]);
                if(s==0)HcLamp(stave,c,cry,4,2.2f,.03f,fly+.3f);
                var o=Where(0);
                Piece Sv(Piece p)=>HcSpan(On(p,stave),start,end,.2f);
                Sv(f.Limb($"Slab {m}/{s}",o-SZ*(tall*.5f),o+SZ*(tall*.5f),.5f,bark,Surface.Bark));
                Sv(f.Limb($"Heartwood {m}/{s}",o-SZ*(tall*.45f)-radial*.08f,o+SZ*(tall*.45f)-radial*.08f,.4f,inner,Surface.Plank)).Lavish=true;
                for(int k=-1;k<=1;k+=2)Sv(f.Limb($"Ridge {m}/{s}/{k}",o-SZ*(tall*.4f)+radial*.2f+radial.Cross(SZ)*(k*.12f),o+SZ*(tall*.4f)+radial*.2f+radial.Cross(SZ)*(k*.12f),.1f,ridge,Surface.Bark)).Lavish=k>0;
                Sv(f.Ovoid($"Moss {m}/{s}",o+SZ*(tall*.3f)+radial*.24f,radial,.3f,.08f,moss,Surface.Mint)).Lavish=s!=0;
                HcWake(f,$"Bark dust {m}/{s}",toss,start,fly,3,.6f,cry,dust);
            }
            // The band that snaps round them, and the knock.
            for(int i=0;i<2;i++){
                var band=f.Add($"Twig band {m}/{i}",Shape.Torus,foot+SZ*(tall*(.3f+.4f*i)),.86f,.86f,ridge,Surface.Bark);band.Thickness=.045f;band.Segments=26;
                band.Sizes.AddRange([(0,1.6f),(.08f,1),(.14f,1.06f),(.2f,1)]);HcSpan(band,close+.06f*i,close+.5f,.2f);band.Lavish=i==1;
            }
            HcBurst(c,HcWorld(m),born+close,3,10);
            Brief(f.Light($"Closed {m}",chest,2.4f,Colors.White.Lerp(cry,.4f),Surface.Starburst,.9f),close-.02f,.24f,.3f);
            for(int i=0;i<3;i++){var chip=f.Limb($"Chip {m}/{i}",chest,chest+SZ*.2f,.12f,inner,Surface.Plank,kind:Shape.FacetedBlade);Arc(chip,chest+SpScatter(i,.6f),foot+SpScatter(i+n,1.1f)+SZ*.06f,.4f,6);Brief(chip,close,.45f);chip.SwingDegrees=300;chip.Lavish=i!=0;}
            var hardened=f.Light($"Barked {m}",foot+SZ*1,1.8f,cry,Surface.Corona,.55f);Brief(hardened,close+.3f,.6f,.6f);hardened.Travel=SZ*.6f;hardened.Sparks=(cry,30,.9f,1.1f);
            Brief(f.Floor($"Rooted ground {m}",foot+SZ*.1f,2.2f,moss,Surface.Fracture,.7f),close,.85f,.3f);
        }
        f.Lasts(last+1.05f);
        return born+beats[0];
    }

    // ── Thorn Lasher · Hex · thorn whip ──────────────────────────────────────
    // A whip of purple briar lies coiled in the air over the lasher, twelve
    // lengths that taper, each with a pair of thorns. It uncoils joint by
    // joint from the grip to the tip, the tip cracks on the target, and the
    // whip curls back the way it came.
    float F82HcWhip(Casting c)
    {
        Color briar=Rgb(.45f,.2f,.6f),darker=Rgb(.24f,.1f,.34f),thorn=Rgb(.85f,.6f,1),crack=Rgb(1,.9f,1),murk=Rgb(.18f,.08f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,lash=.24f,go=last-lash,back=last+.12f,gone=last+.5f;
        c.Beats(formed:born+.3f,act:hit-lash,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var grip=hand+SZ*.2f;var way=(chest-grip).Normalized();float span=(chest-grip).Length();
        var curl=way.Cross(SZ).Normalized();const int n=12;float each=span/n;
        HcCharge(f,c,hand,briar,thorn,go);
        HcLamp(f.Hub("Grip lamp",grip),c,briar,5,2.6f,.1f,gone);
        // Each length hangs on the one before. Bent, they make a coil; the bend runs out of them from grip to tip.
        Piece parent=null!;
        for(int i=0;i<n;i++){
            var jointAt=grip+way*(each*i);
            var joint=f.Hub($"Joint {i}",jointAt);if(i>0)On(joint,parent);
            float mine=go+lash*(i/(float)n),bend=i==0?-70:34;
            joint.Hinge=curl;joint.Turn.AddRange([(0,bend),(mine,bend),(mine+lash*.35f,i==0?4:-6),(last,0),(back+.02f*(n-i),0),(back+.02f*(n-i)+.16f,bend),(gone,bend)]);
            if(i==0)joint.Sizes.AddRange([(0,.1f),(.24f,1),(gone-.1f,1),(gone,.3f)]);
            float wide=.2f-.012f*i;
            HcSpan(On(f.Limb($"Length {i}",jointAt,jointAt+way*each,wide,i%2==0?briar:darker,Surface.Bark,kind:i==n-1?Shape.Cone:Shape.Cylinder),joint),.06f+.012f*i,gone,.12f);
            HcSpan(On(f.Ovoid($"Knot {i}",jointAt,SZ,wide+.03f,wide+.03f,darker,Surface.Bark),joint),.06f+.012f*i,gone,.12f).Lavish=i%2==1;
            for(int k=-1;k<=1;k+=2){
                var prick=HcSpan(On(f.Limb($"Thorn {i}/{k}",jointAt+way*(each*.5f),jointAt+way*(each*.3f)+curl.Cross(way)*(k*(.22f-.008f*i))+curl*(k*.06f),.07f,thorn,Surface.Mint,kind:Shape.Cone),joint),.08f+.012f*i,gone,.12f);prick.Lavish=k>0&&i%2==1;
            }
            parent=joint;
        }
        var tipLight=On(f.Light("Tip",grip+way*span,.7f,thorn,Surface.Corona,.9f),parent);HcSpan(tipLight,.2f,gone,.12f);tipLight.Sparks=(thorn,36,1.5f,1.1f);
        HcWake(f,"Lash",u=>grip.Lerp(chest,u)+SZ*(.8f*MathF.Sin(u*MathF.PI)),go,lash,6,.8f,thorn,murk);
        // The crack.
        HcBurst(c,HcWorld(m),born+last,5,18);
        Brief(f.Light("Crack",chest,3.4f,Colors.White.Lerp(briar,.3f),Surface.Starburst,.95f),last-.02f,.24f,.3f);
        var snap=f.Add("Crack ring",Shape.Torus,chest,.3f,.3f,crack,Surface.Plain,Aim(way)+new Vector3(90,0,0),.9f);snap.Thickness=.05f;snap.Segments=26;Brief(snap,last,.3f);snap.GrowTo=4.5f;
        // The weal it leaves: three stripes across the chest on the camera's side, and thorns broken off in it.
        var cam=HcCam(c);var across=HcAcross(cam);
        for(int i=0;i<3;i++){
            var weal=f.Limb($"Weal {i}",chest+cam*.42f+across*-.4f+SZ*(.3f-.25f*i),chest+cam*.42f+across*.4f+SZ*(.14f-.25f*i),.08f,thorn,Surface.Plasma,.9f);HcGrow(weal,last+.03f*i,.06f,last+.8f,.25f);weal.Lavish=i==2;
            var broken=f.Limb($"Broken thorn {i}",chest,chest+SZ*.2f,.09f,thorn,Surface.Mint,kind:Shape.Cone);Arc(broken,chest+SpScatter(i,.2f),foot+SpScatter(i,.9f)+SZ*.06f,.5f,6);Brief(broken,last,.42f);broken.SwingDegrees=320;broken.Lavish=i!=0;
        }
        for(int i=0;i<3;i++){var fume=f.Light($"Hex fume {i}",chest+SpScatter(i,.35f),1.3f,i==1?thorn:murk,Surface.Smoke,.5f);Brief(fume,last+.06f*i,.75f,.5f);fume.Travel=SZ*.7f;fume.GrowTo=1.8f;fume.Blend=i==1?Blend.Additive:Blend.Alpha;fume.Lavish=i==2;}
        Brief(f.Floor("Lashed",foot+SZ*.1f,2.4f,briar,Surface.Fracture,.8f),last,.85f,.3f);
        f.Lasts(last+.95f);
        return born+go;
    }
}
