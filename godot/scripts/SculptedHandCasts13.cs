using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17. This file: the Hatchling's bouncing flames, the Peak
// Drake's thunderbolt, bell jar, snowball and ram of air, and the Flame Channeler's caged flame, rocket and
// burning knives.
public partial class Valley
{
    static Sculptor[] HandCasts13Table()=>[
        new("kind:74:1:Volley","bouncing flames",(v,c)=>v.F74HcSparkSpit(c),.1f),
        new("kind:75:0","thrown thunderbolt",(v,c)=>v.F75HcThunderbolt(c),.06f),
        new("kind:75:1:Drain","bell jar",(v,c)=>v.F75HcThinAir(c),.06f),
        new("kind:75:1:Nova","burst snowball",(v,c)=>v.F75HcAvalanche(c),.16f),
        new("kind:75:1:Strip","ram of air",(v,c)=>v.F75HcWingBuffet(c),.12f),
        new("kind:77:0","caged flame",(v,c)=>v.F77HcCagedFlame(c),.05f),
        new("shelf:hand:kind:77:1:Nova","rocket and its burst",(v,c)=>v.F77HcRocket(c),.14f),
        new("kind:77:1:Volley","fan of burning knives",(v,c)=>v.F77HcKnives(c),.1f)];

    // ── Hatchling · Spark Spit · bouncing flames ─────────────────────────────
    // The hatchling hiccups three blobs of fire, each with a crest of three
    // tongues. They skip twice across the grass, flattening where they
    // touch, and jump into the enemy; three more hiccups follow.
    float F74HcSparkSpit(Casting c)
    {
        Color flame=Rgb(1,.38f,.1f),orange=Rgb(1,.62f,.15f),yolk=Rgb(1,.92f,.5f),ash=Rgb(.3f,.16f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.36f;
        c.Beats(formed:born+.3f,act:hit-.56f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var mouth=SpMouth(c)+ahead*.4f;
        HcCharge(f,c,hand,flame,yolk,last-.6f);
        HcLamp(f.Hub("Maw",mouth),c,flame,5,2.4f,.1f,last-.2f);
        for(int wave=0;wave<2;wave++)for(int i=0;i<3;i++){
            int m=c.Marks[(i+wave)%c.Marks.Length];var chest=HcChest(c,m)+SpScatter(i+wave,.15f);var foot=HcFoot(c,m);
            float land=wave==0?last-.2f+.04f*i:last+.04f*i,go=land-fly,s0=go-.06f,big=1+.2f*((i+wave)%2);
            var from=mouth+left*(.3f*(i-1));var flat=chest;flat.Z=.35f;
            // Two skips and a jump.
            Vector3 Skip(float u)=>from.Lerp(flat,u)+SZ*((u<.7f?.7f*MathF.Abs(MathF.Sin(u/.7f*MathF.Tau)):(chest.Z-.35f+.6f)*MathF.Sin((u-.7f)/.3f*MathF.PI*.5f))+(from.Z-.35f)*(1-u));
            var blob=HcRide(f,$"Flame {wave}/{i}",Skip,s0,go,fly);
            // Flat at each touch, tall between.
            blob.Sizes.AddRange([(0,.2f*big),(.06f,big),(.06f+fly*.33f,big*1.2f),(.06f+fly*.35f,big*.8f),(.06f+fly*.5f,big*1.2f),(.06f+fly*.7f,big*.8f),(.06f+fly*.85f,big*1.25f),(.06f+fly,big*1.3f)]);
            HcLamp(blob,c,flame,4.5f,2.8f,.03f,.06f+fly);
            Piece B(Piece p)=>HcSpan(On(p,blob),s0,land,.03f);
            var body=B(f.Ovoid($"Blob {wave}/{i}",from,SZ,.5f,.46f,flame,Surface.Plasma,.9f));if(i==1)body.Sparks=(yolk,36,1.4f,1.1f);
            B(f.Ovoid($"Blob heart {wave}/{i}",from-SZ*.04f,SZ,.32f,.3f,yolk,Surface.Plasma,.95f));
            for(int k=0;k<3;k++){
                var tongue=B(f.Limb($"Crest {wave}/{i}/{k}",from+SX*(.12f*(k-1))+SZ*.14f,from+SX*(.2f*(k-1))+SZ*(.6f-.1f*MathF.Abs(k-1)),.22f,k==1?yolk:orange,Surface.Plasma,.85f,Shape.Cone));
                tongue.UvScroll=new(0,3);tongue.FlashEvery=.11f+.02f*k;tongue.FlashOn=.09f;tongue.Lavish=k==2;
            }
            Brief(f.Light($"Hiccup {wave}/{i}",from,1.4f,yolk,Surface.Starburst,.85f),go-.02f,.18f,.3f).Lavish=i!=1;
            for(int b=1;b<=2;b++){
                float u=.35f*b;var at=Skip(u);at.Z=.09f;
                var scorch=f.Floor($"Skip mark {wave}/{i}/{b}",at,.8f,flame,Surface.Corona,.75f);Brief(scorch,go+fly*u,.5f,.5f);scorch.Lavish=wave==0||b==1;
                var fleck=f.Limb($"Skip spit {wave}/{i}/{b}",at,at+SZ*.4f,.14f,yolk,Surface.Plasma,.9f,Shape.Cone);Brief(fleck,go+fly*u,.16f,.3f);fleck.Lavish=true;
            }
            HcWake(f,$"Flame wake {wave}/{i}",Skip,go,fly,4,.65f,yolk,ash);
            if(wave==1||i==0)HcBurst(c,HcWorld(m),born+land,4,wave==1?14:6);
            Brief(f.Light($"Lit {wave}/{i}",chest,2.2f,Colors.White.Lerp(flame,.35f),Surface.Starburst,.95f),land-.02f,.22f,.3f);
            for(int k=0;k<4;k++){
                float a=k*MathF.Tau/4+i;var bit=f.Ovoid($"Splash {wave}/{i}/{k}",chest,SZ,.16f,.22f,k%2==0?flame:yolk,Surface.Plasma,.9f);
                Arc(bit,chest,foot+new Vector3(1*MathF.Cos(a),1*MathF.Sin(a),.05f),.6f,6);Brief(bit,land,.38f);bit.Lavish=k%2==1||wave==0;
            }
        }
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m);var chest=HcChest(c,m);
            for(int i=0;i<2;i++){var lick=f.Limb($"Alight {m}/{i}",chest+SpScatter(i,.3f)-SZ*.3f,chest+SpScatter(i,.3f)+SZ*(.6f+.2f*i),.34f,i==1?yolk:flame,Surface.Plasma,.7f,Shape.Cone);HcGrow(lick,last+.06f*i,.1f,last+.7f,.3f);lick.UvScroll=new(0,3);lick.FlashEvery=.14f;lick.FlashOn=.11f;lick.Lavish=i==1;}
            Brief(f.Floor($"Singed {m}",foot+SZ*.1f,2.3f,flame,Surface.Fracture,.75f),last,.85f,.3f);
        }
        f.Lasts(last+1.05f);
        return born+last-.6f;
    }

    // ── Peak Drake · Spark · thrown thunderbolt ──────────────────────────────
    // A thunderbolt as thick as an arm, four crooked lengths of gold with a
    // barb at each end and white fire along its edges, is thrown at the
    // target. It forks in two just short of the foe and both ends go in.
    float F75HcThunderbolt(Casting c)
    {
        Color gold=Rgb(1,.8f,.25f),hot=Rgb(1,1,.85f),edge=Rgb(.7f,.9f,1),dusk=Rgb(.3f,.25f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.22f,go=last-fly;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var way=(chest-hand).Normalized();var side=way.Cross(cam).Normalized();
        var course=HcBend(hand,chest-way*.9f,SZ*.2f);
        HcCharge(f,c,hand,gold,hot,go);
        var bolt=HcRide(f,"Thunderbolt",course,.05f,go,fly,way);
        bolt.Sizes.AddRange([(0,.1f),(.2f,1.1f),(go-.05f,1.25f),(last-.05f,1.5f)]);
        HcLamp(bolt,c,gold,6.5f,4,.08f,last-.05f);
        Piece T(Piece p,float from=.05f)=>HcSpan(On(p,bolt),from,last,.02f);
        Vector3[] kink=[hand-way*1,hand-way*.5f+side*.28f,hand-side*.22f,hand+way*.5f+side*.2f,hand+way*.95f];
        for(int i=0;i<4;i++){
            T(f.Limb($"Bar {i}",kink[i],kink[i+1],.2f,gold,Surface.Bronze),.06f+.02f*i);
            var fire=T(f.Limb($"Bar fire {i}",kink[i],kink[i+1],.32f,i%2==0?hot:edge,Surface.Plasma,.6f),.08f+.02f*i);fire.FlashEvery=.09f+.02f*i;fire.FlashOn=.07f;fire.Lavish=i%2==1;
            if(i>0)T(f.Ovoid($"Elbow {i}",kink[i],SZ,.24f,.24f,gold,Surface.Bronze),.06f+.02f*i).Lavish=true;
        }
        var head=T(f.Limb("Fore barb",kink[4]-way*.1f,kink[4]+way*.45f,.4f,gold,Surface.Bronze,kind:Shape.Cone),.1f);
        T(f.Limb("Hind barb",kink[0]+way*.1f,kink[0]-way*.4f,.34f,gold,Surface.Bronze,kind:Shape.Cone),.1f);
        var glare=T(f.Light("Bolt glare",hand,2.2f,hot,Surface.Corona,.55f),.1f);glare.Sparks=(hot,36,1.7f,1.1f);
        HcWake(f,"Thunder wake",course,go,fly,6,.95f,hot,dusk);
        // The fork: two crooked ends that leave the bolt and reach the foe a little apart.
        for(int k=-1;k<=1;k+=2){
            var start=chest-way*.9f;var to=chest+SZ*(k*.35f);var mid=start.Lerp(to,.5f)+side*(k*.3f);
            var a=f.Limb($"Fork {k}/a",start,mid,.12f,hot,Surface.Plasma,.95f);Brief(a,last-.03f,.3f);a.FlashEvery=.08f;a.FlashOn=.06f;
            var b=f.Limb($"Fork {k}/b",mid,to,.1f,edge,Surface.Plasma,.95f,Shape.Cone);Brief(b,last-.02f,.3f);b.FlashEvery=.08f;b.FlashOn=.06f;b.Lavish=k>0;
        }
        HcBurst(c,HcWorld(m),born+last,6,22);
        Brief(f.Light("Thunder",chest,3.8f,Colors.White.Lerp(gold,.3f),Surface.Starburst,.95f),last-.02f,.28f,.3f);
        var clap=f.Add("Thunderclap",Shape.Torus,chest,.45f,.45f,hot,Surface.Plain,default,.85f);clap.Thickness=.05f;clap.Segments=28;Brief(clap,last,.36f);clap.GrowTo=3.8f;
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.5f;var away=foot+new Vector3(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.08f);var mid=foot.Lerp(away,.5f)+SpScatter(i,.22f)+SZ*.15f;
            var crawl=f.Limb($"Crawl {i}/a",foot+SZ*.08f,mid,.08f,hot,Surface.Plasma,.95f);Brief(crawl,last+.03f*i,.3f);crawl.FlashEvery=.07f;crawl.FlashOn=.05f;crawl.Lavish=i%2==1;
            var crawl2=f.Limb($"Crawl {i}/b",mid,away,.05f,gold,Surface.Plasma,.95f,Shape.Cone);Brief(crawl2,last+.03f*i,.3f);crawl2.FlashEvery=.07f;crawl2.FlashOn=.05f;crawl2.Lavish=true;
        }
        Brief(f.Floor("Thunder scar",foot+SZ*.1f,2.5f,gold,Surface.ThunderSigil,.8f),last,.85f,.4f);
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Peak Drake · Thin Air · bell jar ─────────────────────────────────────
    // A bell of clear glass with a knob on its crown drops over the target
    // and seals to the ground. The air inside is drawn up through the
    // crown in three pale breaths that drift across to the drake, frost
    // spreads over the glass, and the bell lifts away.
    float F75HcThinAir(Casting c)
    {
        Color glass=Rgb(.6f,.85f,1),rim=Rgb(.62f,.64f,.68f),breath=Rgb(.9f,.97f,1),frost=Rgb(.75f,.9f,1),deep=Rgb(.1f,.25f,.45f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,drop=.2f,go=last-drop,lift=last+.55f,gone=lift+.25f;
        c.Beats(formed:born+.3f,act:hit-drop,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var mouth=SpMouth(c)+ahead*.3f;
        int m=c.Marks[0];var foot=HcFoot(c,m);var chest=HcChest(c,m);float tall=SpEyes(m)+.5f;
        var seat=foot+SZ*(tall*.5f);var above=seat+SZ*2.4f;
        HcCharge(f,c,hand,glass,breath,go);
        var bell=f.Hub("Bell",seat);bell.StartAt=go-.1f;
        bell.Path.AddRange([above,above,seat,seat,seat+SZ*1.6f]);bell.PathAt.AddRange([0,.1f,.1f+drop,lift-go+.1f,gone-go+.1f]);
        bell.Sizes.AddRange([(0,.3f),(.1f,1),(lift-go+.1f,1),(gone-go+.1f,.5f)]);
        HcLamp(bell,c,glass,5.5f,2.8f,.1f,lift-go+.1f);
        Piece Bl(Piece p,float from=0)=>HcSpan(On(p,bell),go-.1f+from,gone,.15f);
        var wall=Bl(f.Ovoid("Glass",seat,SZ,1.9f,tall+.5f,glass,Surface.Plasma,.3f));wall.UvScroll=new(.1f,.05f);
        var foot1=Bl(f.Add("Foot rim",Shape.Torus,seat-SZ*(tall*.5f-.06f),.86f,.86f,rim,Surface.Bronze));foot1.Thickness=.05f;foot1.Segments=30;
        var shoulder=Bl(f.Add("Shoulder rim",Shape.Torus,seat+SZ*(tall*.34f),.66f,.66f,rim,Surface.Bronze));shoulder.Thickness=.03f;shoulder.Segments=26;
        Bl(f.Ovoid("Knob",seat+SZ*(tall*.5f+.36f),SZ,.3f,.3f,rim,Surface.Bronze));
        Bl(f.Limb("Knob stem",seat+SZ*(tall*.5f+.14f),seat+SZ*(tall*.5f+.3f),.12f,rim,Surface.Bronze));
        Bl(f.Ovoid("Shine",seat+new Vector3(-.5f,.5f,tall*.2f),SZ,.2f,.5f,breath,Surface.Ivory),.05f);
        // Frost: six patches that grow on the glass after it seals.
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.4f,z=tall*(.3f*MathF.Sin(i*1.9f));var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var patch=On(f.Ovoid($"Frost {i}",seat+radial*.9f+SZ*z,radial,.5f+.12f*(i%3),.05f,frost,Surface.Ivory),bell);HcGrow(patch,last+.08f+.05f*i,.2f,gone,.15f);patch.Lavish=i%2==1;
        }
        HcBurst(c,Places[m]+Vector3.Up*.2f,born+last,5,12);
        Brief(f.Light("Sealed",seat,3.2f,Colors.White.Lerp(glass,.3f),Surface.Starburst,.9f),last-.02f,.26f,.3f);
        var seal=f.Floor("Seal",foot+SZ*.1f,2.1f,glass,Surface.Wave,.8f);Brief(seal,last,.5f,.4f);seal.GrowTo=1.5f;
        // The air: three breaths, each a clump of three unequal puffs, up out of the crown and across.
        var crown=seat+SZ*(tall*.5f+.5f);var drawn=HcLob(crown,mouth,1.1f);
        for(int i=0;i<3;i++){
            float start=last+.08f+.13f*i,over=.36f;
            var puff=f.Hub($"Breath {i}",crown);puff.StartAt=start;for(int j=0;j<=10;j++){puff.Path.Add(drawn(j/10f));puff.PathAt.Add(over*j/10f);}
            puff.Sizes.AddRange([(0,.3f),(.08f,1.2f-.2f*i),(over-.06f,.8f),(over,.2f)]);HcSpin(puff,SZ,8);
            (float x,float z,float w)[] clump=[(0,0,.5f),(.24f,.1f,.34f),(-.2f,.14f,.3f)];
            for(int k=0;k<3;k++){var (x,z,w)=clump[k];HcSpan(On(f.Ovoid($"Breath puff {i}/{k}",crown+SX*x+SZ*z,SZ,w,w*.85f,k==0?breath:frost,Surface.Ivory),puff),start,start+over,.05f).Lavish=k==2;}
            if(i==0)HcLamp(puff,c,breath,4.5f,2.4f,.03f,over);
            var draw=f.Streak($"Draw {i}",foot+SZ*.3f,crown,.5f,breath,.5f,Surface.Slipstream);Brief(draw,start-.06f,.3f,.5f);draw.Lavish=i!=0;
        }
        HcWake(f,"Thinning",drawn,last+.1f,.6f,6,.8f,breath,deep);
        for(int i=0;i<2;i++){var shrink=f.Add($"Thinned {i}",Shape.Torus,seat,.8f,.8f,frost,Surface.Plain,default,.7f);shrink.Thickness=.03f;shrink.Segments=26;Brief(shrink,last+.15f+.16f*i,.34f);shrink.GrowTo=.3f;shrink.Lavish=i==1;}
        Brief(f.Light("Breathed in",mouth,2.6f,Colors.White.Lerp(glass,.4f),Surface.Starburst,.85f),last+.44f,.3f,.3f);
        Brief(f.Floor("Airless",foot+SZ*.1f,2.4f,glass,Surface.Accretion,.75f),last,.9f,.3f).SpinDegreesPerSecond=-170;
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Peak Drake · Nova · burst snowball ───────────────────────────────────
    // A great snowball is lobbed into the middle of the enemy and bursts
    // where it lands. Eight lesser snowballs roll out from the spot in
    // every direction, growing as they roll, through the foes, and each
    // foe is left knee deep in a drift.
    float F75HcAvalanche(Casting c)
    {
        Color snow=Rgb(.66f,.68f,.72f),shadow=Rgb(.42f,.5f,.62f),ice=Rgb(.6f,.88f,1),pale=Rgb(.9f,.97f,1),deep=Rgb(.1f,.25f,.45f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.3f,go=last-.5f,land=go+fly,roll=.34f;
        c.Beats(formed:born+.3f,act:hit-.2f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var heart=SZ*.7f;var course=HcLob(hand,heart,1.8f);
        HcCharge(f,c,hand,ice,pale,go);
        var ball=HcRide(f,"Snowball",course,.04f,go,fly);HcSpin(ball,left,8);
        ball.Sizes.AddRange([(0,.1f),(.22f,1),(land-.04f-.03f,1.5f),(land-.04f,.1f)]);
        HcLamp(ball,c,ice,7,3.2f,.1f,land-.04f);
        Piece Sb(Piece p,float from=.04f)=>HcSpan(On(p,ball),from,land,.02f);
        Sb(f.Ovoid("Snow",hand,SZ,1.05f,1,snow,Surface.Ivory)).Segments=20;
        for(int i=0;i<5;i++){
            float a=i*2.4f,z=.3f-.15f*i;float r=MathF.Sqrt(Math.Max(.03f,.25f-z*z));
            Sb(f.Ovoid($"Lump {i}",hand+new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),z),SZ,.44f-.05f*i,.36f,i%2==0?snow:shadow,Surface.Ivory),.06f+.01f*i).Lavish=i%2==1;
        }
        for(int i=0;i<3;i++)Sb(f.Limb($"Ice chip {i}",hand+SpScatter(i,.4f),hand+SpScatter(i,.62f),.14f,ice,Surface.Mint,kind:Shape.FacetedBlade),.08f).Lavish=i==1;
        HcWake(f,"Powder",course,go,fly,6,1.1f,pale,deep);
        HcBurst(c,c.Centre+Vector3.Up*.5f,born+land,8,34);
        Brief(f.Light("Burst",heart,4.6f,Colors.White.Lerp(ice,.3f),Surface.Starburst,.95f),land-.02f,.3f,.3f);
        var wave=f.Add("Cold front",Shape.Torus,heart-SZ*.5f,.6f,.6f,pale,Surface.Plain,default,.8f);wave.Thickness=.03f;wave.Segments=40;Brief(wave,land,.5f);wave.GrowTo=(c.Spread+1.8f)/.6f;
        for(int i=0;i<4;i++){var powder=f.Light($"Powder cloud {i}",heart+SpScatter(i,.6f),1.8f,pale,Surface.Smoke,.5f);Brief(powder,land+.02f*i,.8f,.4f);powder.Travel=SpScatter(i,.9f)+SZ*.5f;powder.GrowTo=2.4f;powder.Lavish=i%2==1;}
        HcLamp(f.Hub("Snow lamp",heart),c,ice,9,3,land,last+.4f);
        Brief(f.Floor("Snowfield",SZ*.09f,c.Spread*2+2.6f,snow,Surface.Fracture,.7f),land+.04f,1,.3f);
        // Eight that roll out. Those with a foe in their way go through it.
        for(int i=0;i<8;i++){
            int lane=i;float a=i*MathF.Tau/8+.2f,far=c.Spread+2,grown=.9f+.4f*MathF.Abs(MathF.Sin(i*2.3f));
            var dir=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            if(i<c.Marks.Length){var flat=HcFoot(c,c.Marks[i]);flat.Z=0;if(flat.Length()>.4f)dir=flat.Normalized();}
            var out_=dir;var axis=new Vector3(-out_.Y,out_.X,0);
            Vector3 Where(float t)=>out_*(far*MathF.Min(1,t/roll))+SZ*(.2f+.3f*grown*MathF.Min(1,t/roll));
            var lesser=HcTour(f,$"Roller {i}",Where,land,land+roll+.3f);
            lesser.Animate=(p,t)=>{var size=p.Node.Scale;p.Node.Basis=new Basis(axis,Math.Min(t,roll)*14);p.Node.Scale=size;};
            lesser.Sizes.AddRange([(0,.3f),(roll,grown),(roll+.1f,grown*1.05f),(roll+.3f,grown*.5f)]);
            var o=Where(0);
            HcSpan(On(f.Ovoid($"Roller snow {i}",o,SZ,.8f,.76f,snow,Surface.Ivory),lesser),land,land+roll+.3f,.2f);
            HcSpan(On(f.Ovoid($"Roller lump {i}",o+out_*.22f+SZ*.2f,SZ,.4f,.34f,shadow,Surface.Ivory),lesser),land,land+roll+.3f,.2f).Lavish=i%2==1;
            HcSpan(On(f.Limb($"Roller ice {i}",o-axis*.3f,o-axis*.5f+SZ*.1f,.14f,ice,Surface.Mint,kind:Shape.FacetedBlade),lesser),land,land+roll+.3f,.2f).Lavish=true;
            var track=f.Streak($"Track {i}",out_*.5f+SZ*.11f,out_*far+SZ*.11f,.6f,pale,.5f,Surface.Slipstream);Brief(track,land+.05f,roll+.4f,.6f);track.Lavish=i%2==1;
            if(i%2==0)HcWake(f,$"Roll powder {i}",u=>Where(u*roll)+SZ*.3f,land,roll,3,.9f,pale,deep);
        }
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);
            HcBurst(c,HcWorld(m),born+last,5,16);
            Brief(f.Light($"Bowled {m}",chest,2.6f,Colors.White.Lerp(ice,.35f),Surface.Starburst,.95f),last-.02f,.24f,.3f);
            // The drift: four heaps of unequal size round the legs.
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+n,big=.5f+.2f*(i%3);var at=foot+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),big*.25f);
                var heap=f.Ovoid($"Drift {m}/{i}",at,SZ,big,big*.6f,i%2==0?snow:shadow,Surface.Ivory);HcGrow(heap,last+.03f*i,.12f,last+.8f,.25f);heap.Lavish=i==3;
            }
            for(int i=0;i<2;i++){var cold=f.Light($"Chill {m}/{i}",chest+SpScatter(i+n,.35f),1.5f,pale,Surface.Smoke,.5f);Brief(cold,last+.06f*i,.8f,.5f);cold.Travel=SZ*.6f;cold.GrowTo=1.8f;cold.Lavish=i==1;}
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Peak Drake · Wing Buffet · ram of air ────────────────────────────────
    // The drake beats once and the air goes out as a ram: a blunt head and
    // three collars behind it, all of packed wind. It strikes the kite
    // shield that stands for the target's ward square on the boss, and the
    // shield splits down the middle and the halves fly apart.
    float F75HcWingBuffet(Casting c)
    {
        Color air=Rgb(.85f,.93f,1),pale=Rgb(.96f,.98f,1),ward=Rgb(.4f,.75f,1),steel=Rgb(.6f,.66f,.76f),boss=Rgb(1,.85f,.4f),dust=Rgb(.42f,.4f,.36f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.24f,go=last-fly;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var way=(chest-hand).Normalized();way.Z*=.3f;way=way.Normalized();var side=way.Cross(SZ).Normalized();
        var stand=chest-way*.95f;var from=hand+way*.6f;
        Vector3 Road(float u)=>from.Lerp(stand-way*.75f,u);
        HcCharge(f,c,hand,air,pale,go);
        Brief(f.Light("Beat",from,3,pale,Surface.Starburst,.85f),go-.03f,.24f,.3f);
        var ram=HcRide(f,"Ram",Road,go-.06f,go,fly);
        ram.Sizes.AddRange([(0,.3f),(.06f,1),(.06f+fly,1.35f),(.06f+fly+.06f,.4f)]);
        HcLamp(ram,c,air,6,3,.03f,.06f+fly);
        Piece Rm(Piece p)=>HcSpan(On(p,ram),go-.06f,last+.06f,.05f);
        Rm(f.Ovoid("Ram head",from+way*.5f,way,1,.7f,air,Surface.Mint));
        var body=Rm(f.Limb("Ram shaft",from-way*1.1f,from+way*.4f,.7f,pale,Surface.Plasma,.5f));body.UvScroll=new(0,-3);body.Sparks=(pale,36,1.8f,1.1f);
        for(int i=0;i<3;i++){var collar=Rm(f.Add($"Collar {i}",Shape.Torus,from-way*(.05f+.36f*i),.5f-.06f*i,.5f-.06f*i,i%2==0?air:pale,Surface.Mint,Aim(way)+new Vector3(90,0,0)));collar.Thickness=.07f;collar.Segments=24;collar.SpinDegreesPerSecond=300;}
        HcWake(f,"Driven air",Road,go,fly,6,1.2f,pale,dust);
        // The shield: a kite of two halves with a rim and a boss, standing before the foe and facing the blow.
        for(int k=-1;k<=1;k+=2){
            var half=f.Hub($"Half {k}",stand);half.StartAt=go-.12f;
            var flung=stand+side*(k*1.6f)+way*.8f+SZ*.2f;var down=foot+side*(k*1.9f)+way*.9f+SZ*.2f;
            half.Path.AddRange([stand,stand,flung,down]);half.PathAt.AddRange([0,last-go+.12f,last-go+.3f,last-go+.5f]);
            half.Hinge=way;half.Turn.AddRange([(0,0),(last-go+.12f,0),(last-go+.5f,k*160)]);
            Piece Sh(Piece p)=>HcSpan(On(p,half),go-.12f,last+.75f,.2f);
            var upper=Sh(f.Ovoid($"Shield top {k}",stand+side*(k*.34f)+SZ*.35f,way,.9f,.08f,ward,Surface.Plasma,.6f));upper.FadeIn=.12f;
            var lower=Sh(f.Ovoid($"Shield point {k}",stand+side*(k*.22f)-SZ*.45f,way,.66f,.08f,ward,Surface.Plasma,.6f));lower.FadeIn=.12f;
            var edgeBar=Sh(f.Limb($"Shield rim {k}",stand+side*(k*.72f)+SZ*.7f,stand+side*(k*.1f)-SZ*1,.07f,steel,Surface.Runestone));edgeBar.FadeIn=.12f;
            var top=Sh(f.Limb($"Shield head {k}",stand+SZ*.82f,stand+side*(k*.72f)+SZ*.7f,.07f,steel,Surface.Runestone));top.FadeIn=.12f;top.Lavish=k>0;
            var stud=Sh(f.Ovoid($"Boss half {k}",stand+side*(k*.1f)-way*.06f,way,.3f,.16f,boss,Surface.Bronze));stud.FadeIn=.12f;
        }
        var crackLine=f.Limb("Split",stand+SZ*.85f-way*.06f,stand-SZ*1-way*.06f,.08f,pale,Surface.Plasma,.95f);Brief(crackLine,last-.02f,.2f,.3f);
        HcBurst(c,HcWorld(m),born+last,6,24);
        Brief(f.Light("Split shield",stand,3.6f,Colors.White.Lerp(ward,.3f),Surface.Starburst,.95f),last-.02f,.28f,.3f);
        var ring=f.Add("Blow ring",Shape.Torus,stand,.5f,.5f,pale,Surface.Plain,Aim(way)+new Vector3(90,0,0),.85f);ring.Thickness=.05f;ring.Segments=28;Brief(ring,last,.36f);ring.GrowTo=3.6f;
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5;var chip=f.Ovoid($"Shield chip {i}",stand,way,.24f-.02f*i,.05f,i%2==0?ward:steel,Surface.Plasma,.7f);
            Arc(chip,stand+SpScatter(i,.3f),stand+way*(1.2f+.3f*(i%2))+side*(1.2f*MathF.Cos(a))+SZ*(-.9f+.4f*MathF.Sin(a)),.6f,7);Brief(chip,last,.5f);chip.SwingDegrees=360;chip.Lavish=i%2==1;
        }
        for(int i=0;i<3;i++){var blown=f.Streak($"Blown through {i}",chest-way*.4f+SZ*(.4f*(i-1)),chest+way*2.2f+SZ*(.4f*(i-1)),.45f,pale,.6f,Surface.Slipstream);Brief(blown,last+.03f*i,.38f,.4f);blown.Lavish=i!=1;}
        var kick=f.Light("Kicked up",foot+SZ*.3f,1.3f,dust,Surface.Smoke,.5f);Brief(kick,last,.6f,.5f);kick.Travel=way*1.2f+SZ*.4f;kick.GrowTo=1.9f;kick.Blend=Blend.Alpha;
        Brief(f.Floor("Stripped",foot+SZ*.1f,2.4f,ward,Surface.Fracture,.75f),last,.85f,.3f);
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Flame Channeler · Spark · caged flame ────────────────────────────────
    // A white flame burns inside three bronze rings set one within another
    // at different tilts, each turning its own way. The whole is cast at
    // the target; the rings spring apart on the foe and the flame gets
    // out.
    float F77HcCagedFlame(Casting c)
    {
        Color bronze=Rgb(.8f,.55f,.22f),white=Rgb(1,.97f,.85f),flame=Rgb(1,.45f,.12f),orange=Rgb(1,.68f,.2f),ash=Rgb(.3f,.18f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.26f,go=last-fly;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var course=HcBend(hand,chest,SZ*.6f);
        HcCharge(f,c,hand,flame,white,go);
        var cage=HcRide(f,"Cage",course,.05f,go,fly);
        cage.Sizes.AddRange([(0,.1f),(.2f,1.1f),(go-.05f,1.2f),(last-.05f,1.45f)]);
        HcLamp(cage,c,flame,6,3.8f,.08f,last-.05f);
        Piece Cg(Piece p,float from=.05f)=>HcSpan(On(p,cage),from,last,.03f);
        Vector3[] axes=[SZ,(SX+SZ*.4f).Normalized(),(SY+SX*.5f).Normalized()];
        for(int i=0;i<3;i++){
            // Each ring on its own turning carrier, the smallest fastest.
            var gimbal=On(f.Hub($"Gimbal {i}",hand),cage);gimbal.StartAt=.05f;HcSpin(gimbal,axes[i],(i%2==0?1:-1)*(7+4*i));
            var hoop=HcSpan(On(f.Add($"Ring {i}",Shape.Torus,hand,.56f-.11f*i,.56f-.11f*i,bronze,Surface.Bronze,new(90*(i%2),45*i,0)),gimbal),.06f+.03f*i,last,.03f);hoop.Thickness=.045f;hoop.Segments=26;
            for(int k=-1;k<=1;k+=2)HcSpan(On(f.Ovoid($"Pivot {i}/{k}",hand+axes[(i+1)%3]*(k*(.56f-.11f*i)),SZ,.1f,.1f,bronze*.8f,Surface.Bronze),gimbal),.08f,last,.03f).Lavish=true;
        }
        var heart=Cg(f.Limb("White flame",hand-SZ*.24f,hand+SZ*.4f,.36f,white,Surface.Plasma,.95f,Shape.Cone),.08f);heart.UvScroll=new(0,3);heart.Sparks=(white,36,1.6f,1.1f);
        var outer=Cg(f.Limb("Flame skirt",hand-SZ*.28f,hand+SZ*.3f,.5f,orange,Surface.Plasma,.7f,Shape.Cone),.1f);outer.UvScroll=new(0,3);outer.FlashEvery=.12f;outer.FlashOn=.1f;
        Cg(f.Light("Cage glow",hand,1.8f,flame,Surface.Corona,.6f),.1f);
        HcWake(f,"Heat wake",course,go,fly,6,.95f,white,ash);
        HcBurst(c,HcWorld(m),born+last,5,20);
        Brief(f.Light("Sprung",chest,3.2f,Colors.White.Lerp(flame,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        // The rings spring apart and roll away, and the flame goes up the foe.
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.5f;var rest=foot+new Vector3(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.5f-.1f*i);
            var loose=f.Add($"Loose ring {i}",Shape.Torus,chest,.56f-.11f*i,.56f-.11f*i,bronze,Surface.Bronze,new(90,60*i,0));loose.Thickness=.045f;loose.Segments=26;
            Arc(loose,chest,rest,.5f,7);loose.Path.Add(rest);loose.Origin=rest;loose.Duration=.26f;HcSpan(loose,last,last+.7f,.2f);loose.SwingDegrees=300;loose.Lavish=i==2;
        }
        for(int i=0;i<4;i++){
            var at=chest+SpScatter(i,.3f)-SZ*.4f;
            var free=f.Limb($"Freed flame {i}",at,at+SZ*(1+.25f*(i%2)),.4f,i%2==0?flame:white,Surface.Plasma,.75f,Shape.Cone);
            HcGrow(free,last+.03f*i,.1f,last+.7f,.3f);free.UvScroll=new(0,3);free.FlashEvery=.13f+.02f*i;free.FlashOn=.11f;free.Lavish=i==3;
        }
        for(int i=0;i<2;i++){var smoke=f.Light($"Smoke {i}",chest+SpScatter(i,.3f)+SZ*.5f,1.3f,ash,Surface.Smoke,.5f);Brief(smoke,last+.15f+.1f*i,.7f,.5f);smoke.Travel=SZ*.8f;smoke.GrowTo=1.9f;smoke.Blend=Blend.Alpha;smoke.Lavish=i==1;}
        Brief(f.Floor("Burnt",foot+SZ*.1f,2.4f,flame,Surface.Fracture,.8f),last,.85f,.3f);
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Flame Channeler · Nova · rocket and its burst ────────────────────────
    // A rocket on a stick, a red tube with a pointed cap, goes up from the
    // channeler's hand on a tail of sparks, tips over above the enemy and
    // bursts. Sixteen streaks of orange fire spread from it like a flower
    // and droop onto every foe.
    float F77HcRocket(Casting c)
    {
        Color tube=Rgb(.85f,.15f,.1f),cap=Rgb(1,.8f,.3f),stick=Rgb(.5f,.38f,.22f),spark=Rgb(1,.7f,.2f),hot=Rgb(1,.97f,.8f),smoke=Rgb(.4f,.36f,.34f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.34f,go=last-.56f,burst=go+fly,fall=last-burst;
        c.Beats(formed:born+.3f,act:hit-.22f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var apex=SZ*2.9f-ahead*.3f;
        Vector3 Climb(float u)=>hand.Lerp(apex,u)+SZ*(1.2f*MathF.Sin(u*MathF.PI*.9f))+left*(.3f*MathF.Sin(u*MathF.PI*2));
        HcCharge(f,c,hand,spark,hot,go);
        var rocket=HcRide(f,"Rocket",Climb,.05f,go,fly,SZ);
        rocket.Sizes.AddRange([(0,.1f),(.2f,1.3f),(burst-.05f-.02f,1.4f),(burst-.05f,.1f)]);
        HcLamp(rocket,c,spark,6,3.4f,go-.05f,burst-.05f);
        Piece Rk(Piece p,float from=.05f)=>HcSpan(On(p,rocket),from,burst,.02f);
        Rk(f.Limb("Tube",hand-SZ*.25f,hand+SZ*.3f,.24f,tube,Surface.Folio));
        Rk(f.Limb("Cap",hand+SZ*.28f,hand+SZ*.62f,.28f,cap,Surface.Bronze,kind:Shape.Cone),.07f);
        Rk(f.Limb("Stick",hand-SZ*1.1f,hand-SZ*.2f+SX*.1f,.045f,stick,Surface.Plank),.07f);
        for(int i=0;i<2;i++){var band=Rk(f.Add($"Band {i}",Shape.Torus,hand+SZ*(-.15f+.3f*i),.125f,.125f,cap,Surface.Bronze),.08f);band.Thickness=.03f;band.Lavish=i==1;}
        var jet=Rk(f.Limb("Jet",hand-SZ*.25f,hand-SZ*1,.3f,hot,Surface.Plasma,.9f,Shape.Cone),go);jet.UvScroll=new(0,-4);jet.FlashEvery=.07f;jet.FlashOn=.055f;jet.Sparks=(spark,36,2,1.1f);
        Brief(f.Light("Lit",hand,2,hot,Surface.Starburst,.9f),go-.03f,.2f,.3f);
        HcWake(f,"Rocket smoke",Climb,go,fly,8,.9f,hot,smoke);
        // The burst.
        HcBurst(c,c.Centre+Vector3.Up*2.6f,born+burst,8,30);
        Brief(f.Light("Flower",apex,5,Colors.White.Lerp(spark,.3f),Surface.Starburst,.95f),burst-.02f,.32f,.3f);
        var shell=f.Add("Burst ring",Shape.Torus,apex,.5f,.5f,hot,Surface.Plain,default,.85f);shell.Thickness=.05f;shell.Segments=30;shell.Facing=Facing.FaceCamera;Brief(shell,burst,.4f);shell.GrowTo=6;
        HcLamp(f.Hub("Flower lamp",apex),c,spark,12,4,burst,last+.3f);
        int petals=16;
        for(int i=0;i<petals;i++){
            float z=1-2*(i+.5f)/petals,r=MathF.Sqrt(1-z*z),a=i*2.4f;var dir=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),z);
            bool aimed=i<c.Marks.Length;var tip=aimed?HcChest(c,c.Marks[i]):apex+dir*(2+.4f*(i%3))-SZ*(1.2f+.5f*(i%2));
            var mid=apex+dir*(1.5f+.2f*(i%3));
            var head=f.Ovoid($"Petal head {i}",apex,SZ,.22f-.03f*(i%3),.26f,i%2==0?spark:hot,Surface.Plasma,.95f);
            head.Path.AddRange([apex,mid,tip]);head.Duration=fall+.03f*(i%3);HcSpan(head,burst,burst+head.Duration,.04f);head.Lavish=!aimed&&i%2==1;
            var first=f.Limb($"Petal {i}/a",apex,mid,.08f,i%2==0?spark:hot,Surface.Plasma,.9f);HcGrow(first,burst,.06f,burst+fall+.2f,.25f);first.Lavish=!aimed&&i%2==1;
            var second=f.Limb($"Petal {i}/b",mid,tip,.06f,spark,Surface.Plasma,.9f,Shape.Cone);HcGrow(second,burst+fall*.45f,.08f,burst+fall+.25f,.25f);second.Lavish=!aimed;
        }
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);
            HcBurst(c,HcWorld(m),born+last,5,16);
            Brief(f.Light($"Rained on {m}",chest,2.6f,Colors.White.Lerp(spark,.35f),Surface.Starburst,.95f),last-.02f,.24f,.3f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+n;var ember=f.Ovoid($"Ember {m}/{i}",chest,SZ,.12f,.18f,i%2==0?spark:hot,Surface.Plasma,.9f);
                Arc(ember,chest,foot+new Vector3(1*MathF.Cos(a),1*MathF.Sin(a),.05f),.5f,6);Brief(ember,last+.02f*i,.45f);ember.Lavish=i%2==1;
            }
            var smoulder=f.Light($"Smoulder {m}",chest+SZ*.3f,1.4f,smoke,Surface.Smoke,.5f);Brief(smoulder,last+.1f,.7f,.5f);smoulder.Travel=SZ*.7f;smoulder.GrowTo=1.9f;smoulder.Blend=Blend.Alpha;
            Brief(f.Floor($"Seared {m}",foot+SZ*.11f,2.2f,spark,Surface.Starburst,.7f),last,.75f,.4f).SpinDegreesPerSecond=90;
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Flame Channeler · Cinder Bolts · fan of burning knives ───────────────
    // Three knives stand in a fan between the channeler's fingers: a ring
    // pommel, a bound grip and a leaf blade each, with fire along the
    // blade. All three are thrown at once and spread as they go, and a
    // second fan follows.
    float F77HcKnives(Casting c)
    {
        Color steel=Rgb(.42f,.42f,.46f),grip=Rgb(.5f,.2f,.12f),ringc=Rgb(.8f,.55f,.22f),flame=Rgb(1,.45f,.12f),hot=Rgb(1,.9f,.5f),ash=Rgb(.3f,.18f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.2f;
        c.Beats(formed:born+.3f,act:hit-.42f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        HcCharge(f,c,hand,flame,hot,last-.44f);
        HcLamp(f.Hub("Fan lamp",hand),c,flame,5.5f,2.8f,.1f,last);
        for(int wave=0;wave<2;wave++)for(int i=0;i<3;i++){
            int m=c.Marks[(i+wave)%c.Marks.Length];var chest=HcChest(c,m)+SZ*(.2f*(i-1));var foot=HcFoot(c,m);
            // The whole fan leaves together; a knife lands a little before or after its neighbours.
            float land=(wave==0?last-.22f:last)+.03f*i,go=(wave==0?last-.22f:last)-fly,formed=wave==0?.08f+.05f*i:last-.5f+.05f*i,held=land+.4f;
            var fanned=hand+SZ*(.36f*(i-1))+ahead*(.1f-.1f*Math.Abs(i-1));var way=(chest-fanned).Normalized();var stuck=chest-way*.5f;
            Vector3 Where(float t)=>t<go-formed?fanned:t<land-formed?fanned.Lerp(stuck,(t-(go-formed))/(land-go)):stuck;
            var knife=HcTour(f,$"Knife {wave}/{i}",Where,formed,held);
            // Held with the point up the fan, then turned onto its line when thrown.
            var held0=(ahead+SZ*(.9f*(i-1))).Normalized();
            knife.Animate=(p,t)=>{float u=Math.Clamp((t-(go-formed))/.06f,0,1);var size=p.Node.Scale;p.Node.Basis=HcTurnTo(way,held0.Lerp(way,u));p.Node.Scale=size;};
            knife.Sizes.AddRange([(0,.1f),(.12f,1.25f),(land-formed,1.4f),(held-formed-.1f,1.4f),(held-formed,.3f)]);
            Piece Kn(Piece p)=>HcSpan(On(p,knife),formed,held,.15f);
            Kn(f.Limb($"Blade {wave}/{i}",fanned,fanned+way*.75f,.24f,steel,Surface.Runestone,kind:Shape.FacetedBlade));
            Kn(f.Limb($"Grip {wave}/{i}",fanned-way*.4f,fanned+way*.05f,.08f,grip,Surface.Folio));
            var pommel=Kn(f.Add($"Pommel {wave}/{i}",Shape.Torus,fanned-way*.52f,.11f,.11f,ringc,Surface.Bronze,Aim(left)+new Vector3(90,0,0)));pommel.Thickness=.03f;pommel.Segments=16;
            for(int k=0;k<2;k++){var wrap=Kn(f.Add($"Wrap {wave}/{i}/{k}",Shape.Torus,fanned-way*(.1f+.16f*k),.05f,.05f,ringc,Surface.Bronze,Aim(way)+new Vector3(90,0,0)));wrap.Thickness=.015f;wrap.Lavish=true;}
            var fire=Kn(f.Limb($"Blade fire {wave}/{i}",fanned+way*.05f,fanned+way*.95f,.34f,i==1?hot:flame,Surface.Plasma,.7f,Shape.Cone));fire.UvScroll=new(0,3);fire.FlashEvery=.11f+.02f*i;fire.FlashOn=.09f;if(i==1)fire.Sparks=(hot,36,1.5f,1.1f);
            Brief(f.Light($"Thrown {wave}/{i}",fanned,1.4f,hot,Surface.Starburst,.9f),go-.02f,.16f,.3f).Lavish=i!=1;
            var line=f.Streak($"Fire line {wave}/{i}",fanned,stuck,.26f,flame,.6f,Surface.Slipstream);Brief(line,go+.03f,.28f,.5f);line.Lavish=i!=1;
            HcWake(f,$"Knife wake {wave}/{i}",u=>fanned.Lerp(stuck,u),go,land-go,3,.6f,hot,ash);
            if(wave==1||i==0)HcBurst(c,HcWorld(m),born+land,4,wave==1?14:6);
            Brief(f.Light($"Stuck {wave}/{i}",chest,2.2f,Colors.White.Lerp(flame,.35f),Surface.Starburst,.95f),land-.02f,.22f,.3f);
            var flare=f.Limb($"Flare {wave}/{i}",stuck,stuck+SZ*.8f,.36f,hot,Surface.Plasma,.75f,Shape.Cone);HcGrow(flare,land,.08f,held,.2f);flare.UvScroll=new(0,3);flare.FlashEvery=.13f;flare.FlashOn=.1f;flare.Lavish=wave==0;
        }
        foreach(int m in c.Marks)Brief(f.Floor($"Burnt {m}",HcFoot(c,m)+SZ*.1f,2.3f,flame,Surface.Fracture,.75f),last,.85f,.3f);
        f.Lasts(last+1.05f);
        return born+last-.44f;
    }
}
