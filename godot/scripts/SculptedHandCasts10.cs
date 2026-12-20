using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17. This file: the Thunder Lizard's frill and spined sail,
// the Alchemist Slime's slimelet and melting helm, the Hive Grub's gnawing ring, the Grove Hippogryph's quill and
// soaring wings, and the Cave Bat's wing clap.
public partial class Valley
{
    static Sculptor[] HandCasts10Table()=>[
        new("kind:56:1:Gust","opened frill",(v,c)=>v.F56HcGust(c),.1f),
        new("kind:56:1:Volley","spined sail",(v,c)=>v.F56HcVoltSpines(c),.1f),
        new("kind:58:1:Drain","bounding slimelet",(v,c)=>v.F58HcOozeTap(c),.06f),
        new("shelf:hand:kind:58:1:Strip","melting helm",(v,c)=>v.F58HcDissolve(c),.08f),
        new("kind:59:0","gnawing ring",(v,c)=>v.F59HcGnaw(c),.05f),
        new("kind:62:0","gold-tipped quill",(v,c)=>v.F62HcQuill(c),.05f),
        new("kind:62:1:Pulse","soaring wings",(v,c)=>v.F62HcSwiftFlight(c),0),
        new("kind:63:1:Gust","wing clap",(v,c)=>v.F63HcGust(c),.1f)];

    // ── Thunder Lizard · Gust · opened frill ─────────────────────────────────
    // A neck frill snaps open beside the lizard, seven ribs with orange skin
    // between them and a dark edge. From its middle the lizard's breath goes
    // out as four thick hoops, each wider than the last, that race across
    // the enemy line.
    float F56HcGust(Casting c)
    {
        Color skin=Rgb(1,.55f,.15f),edge=Rgb(.35f,.12f,.05f),rib=Rgb(.62f,.5f,.36f),wind=Rgb(1,.95f,.8f),dust=Rgb(.45f,.38f,.25f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,snap=last-.42f,blow=last-.3f,done=last+.2f;
        c.Beats(formed:born+.32f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        var facing=(ahead*.7f+cam*.7f).Normalized();var wide=HcAcross(facing);
        var hub=hand+SZ*.3f;
        HcCharge(f,c,hand,skin,wind,snap);
        var frill=f.Hub("Frill",hub);
        frill.Sizes.AddRange([(0,.05f),(snap-.04f,.12f),(snap+.06f,1.25f),(snap+.14f,1.1f),(blow,1.1f),(blow+.05f,1.25f),(done,1.1f),(done+.2f,.2f)]);
        HcLamp(frill,c,skin,6,2.8f,snap,done);
        Piece Fr(Piece p,float from=.1f)=>HcSpan(On(p,frill),from,done+.2f,.15f);
        for(int i=0;i<7;i++){
            float a=Mathf.DegToRad(-105+35*i);var dir=SZ*MathF.Cos(a)+wide*MathF.Sin(a);float length=1.25f+.25f*MathF.Cos(a);
            Fr(f.Limb($"Rib {i}",hub+dir*.2f,hub+dir*length,.07f,rib,Surface.Ivory,kind:Shape.Cone));
            if(i<6){
                float b=Mathf.DegToRad(-87.5f+35*i);var mid=SZ*MathF.Cos(b)+wide*MathF.Sin(b);float span=1.05f+.2f*MathF.Cos(b);
                Fr(f.Ovoid($"Skin {i}",hub+mid*(span*.6f)-facing*.02f,facing,.8f+.14f*MathF.Cos(b),.04f,skin,Surface.Folio)).Lavish=false;
                Fr(f.Ovoid($"Skin edge {i}",hub+mid*span-facing*.03f,facing,.5f,.04f,edge,Surface.Folio)).Lavish=i%2==1;
            }
        }
        Fr(f.Ovoid("Throat",hub+facing*.05f,facing,.5f,.2f,edge,Surface.Runestone));
        Brief(f.Light("Snap",hub,3,Colors.White.Lerp(skin,.4f),Surface.Starburst,.85f),snap,.26f,.3f);
        // The breath: four hoops that leave the throat one after another and widen as they go.
        var from=hub+ahead*.4f;var far=ahead*(c.Spread+1.6f)+SZ*1.1f;
        for(int i=0;i<4;i++){
            float start=blow+.05f*i,over=last-blow+.1f;
            var hoop=f.Add($"Breath hoop {i}",Shape.Torus,from,.3f,.3f,i%2==0?wind:skin,Surface.Mint,Aim(ahead)+new Vector3(90,0,0));
            hoop.Thickness=.07f;hoop.Segments=26;hoop.Path.AddRange([from,far]);Brief(hoop,start,over);hoop.GrowTo=4.5f+i;hoop.SpinDegreesPerSecond=200;hoop.Lavish=i%2==1;
        }
        HcWake(f,"Breath",u=>from.Lerp(far,u),blow,last-blow+.1f,8,1.3f,wind,dust);
        var lead=f.Hub("Breath lamp",from);lead.Path.AddRange([from,from,far]);lead.PathAt.AddRange([0,blow,done]);HcLamp(lead,c,wind,6,2.6f,blow,done);
        foreach(int m in c.Marks){
            var chest=HcChest(c,m);var foot=HcFoot(c,m);
            HcBurst(c,HcWorld(m),born+last,4,12);
            Brief(f.Light($"Buffeted {m}",chest,2.4f,Colors.White.Lerp(wind,.3f),Surface.Starburst,.9f),last-.02f,.24f,.3f);
            for(int i=0;i<3;i++){var blown=f.Streak($"Blown {m}/{i}",chest-ahead*.4f+SZ*(.4f*(i-1)),chest+ahead*2+SZ*(.4f*(i-1)),.4f,wind,.6f,Surface.Slipstream);Brief(blown,last+.03f*i,.35f,.4f);blown.Lavish=i!=1;}
            var kick=f.Light($"Kicked up {m}",foot+SZ*.3f,1.3f,dust,Surface.Smoke,.5f);Brief(kick,last,.6f,.5f);kick.Travel=ahead*1.2f+SZ*.4f;kick.GrowTo=1.9f;kick.Blend=Blend.Alpha;
            var scour=f.Floor($"Scoured {m}",foot+SZ*.1f,2.3f,skin,Surface.Wave,.7f);Brief(scour,last,.6f,.4f);scour.GrowTo=1.6f;
        }
        f.Lasts(last+1.05f);
        return born+blow;
    }

    // ── Thunder Lizard · Volt Spines · spined sail ───────────────────────────
    // A sail of five spines of unequal height stands up over the lizard with
    // sparks crawling between their points. Three points throw off a spiked
    // ball of sparks each, then three more.
    float F56HcVoltSpines(Casting c)
    {
        Color spine=Rgb(.6f,.4f,.2f),web=Rgb(1,.6f,.2f),spark=Rgb(1,.9f,.4f),hot=Rgb(1,1,.85f),dusk=Rgb(.4f,.25f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.22f,gone=last+.35f;
        c.Beats(formed:born+.3f,act:hit-.44f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        var self=W(c.Source-c.Centre);var keel=self+SZ*1.5f+cam*.4f;
        HcCharge(f,c,hand,spark,hot,last-.46f);
        var sail=f.Hub("Sail",keel);sail.Sizes.AddRange([(0,.1f),(.28f,1),(gone,1),(gone+.2f,.3f)]);
        HcLamp(sail,c,spark,7,2.8f,.15f,gone);
        Piece Sl(Piece p,float from)=>HcSpan(On(p,sail),from,gone+.2f,.15f);
        float[] tall=[.8f,1.25f,1.5f,1.15f,.7f];var tips=new Vector3[5];
        for(int i=0;i<5;i++){
            var rootAt=keel+ahead*(.45f*(i-2));tips[i]=rootAt+SZ*tall[i]-ahead*.15f;
            Sl(f.Limb($"Spine {i}",rootAt,tips[i],.2f,spine,Surface.Ivory,kind:Shape.Cone),.05f+.03f*i);
            if(i<4){var pane=Sl(f.Ovoid($"Web {i}",rootAt+ahead*.22f+SZ*(.2f+.2f*Math.Min(tall[i],tall[i+1])),left,.5f+.3f*Math.Min(tall[i],tall[i+1]),.04f,web,Surface.Folio),.1f+.03f*i);pane.Lavish=i%2==1;}
            var bead=Sl(f.Light($"Point {i}",tips[i],.5f,spark,Surface.Corona,.9f),.2f);bead.FlashEvery=.11f+.02f*i;bead.FlashOn=.08f;
        }
        for(int i=0;i<4;i++){
            var crawl=Sl(f.Limb($"Crawl {i}",tips[i],tips[i+1],.05f,hot,Surface.Plasma,.95f),.24f);crawl.FlashEvery=.13f+.03f*i;crawl.FlashOn=.05f;crawl.Lavish=i%2==1;
        }
        for(int wave=0;wave<2;wave++)for(int i=0;i<3;i++){
            int m=c.Marks[(i+wave)%c.Marks.Length];var chest=HcChest(c,m)+SZ*(.2f*(i-1));var foot=HcFoot(c,m);
            float land=wave==0?last-.22f+.04f*i:last+.04f*i,go=land-fly;
            var from=tips[(i*2+wave)%5];var lob=HcLob(from,chest,.5f);
            var ball=HcRide(f,$"Spark ball {wave}/{i}",lob,go-.04f,go,fly);HcSpin(ball,(SZ+SX*.5f).Normalized(),20);
            ball.Sizes.AddRange([(0,.2f),(.04f,1),(.04f+fly,1.3f)]);
            HcLamp(ball,c,spark,4.5f,2.8f,.02f,.04f+fly);
            Piece Bl(Piece p)=>HcSpan(On(p,ball),go-.04f,land,.02f);
            Bl(f.Ovoid($"Kernel {wave}/{i}",from,SZ,.26f,.26f,hot,Surface.Plasma,.95f)).Sparks=i==1?(hot,36,1.5f,1.1f):null;
            Vector3[] axes=[SX,-SX,SY,-SY,SZ,-SZ];
            for(int k=0;k<6;k++)Bl(f.Limb($"Prickle {wave}/{i}/{k}",from+axes[k]*.08f,from+axes[k]*(.34f+.06f*(k%2)),.13f,k%2==0?spark:web,Surface.Plasma,.95f,Shape.Cone)).Lavish=k>=4;
            Brief(f.Light($"Thrown off {wave}/{i}",from,1.4f,hot,Surface.Starburst,.9f),go-.02f,.16f,.3f).Lavish=i!=1;
            HcWake(f,$"Spark wake {wave}/{i}",lob,go,fly,3,.6f,spark,dusk);
            if(wave==1||i==0)HcBurst(c,HcWorld(m),born+land,4,wave==1?14:6);
            Brief(f.Light($"Jolt {wave}/{i}",chest,2.2f,Colors.White.Lerp(spark,.3f),Surface.Starburst,.95f),land-.02f,.22f,.3f);
            for(int k=0;k<4;k++){
                float a=k*MathF.Tau/4+i;var out_=SZ*MathF.Cos(a)+left*MathF.Sin(a);
                var zap=f.Limb($"Zap {wave}/{i}/{k}",chest+out_*.15f,chest+out_*.8f+SpScatter(k,.15f),.06f,k%2==0?hot:spark,Surface.Plasma,.95f,Shape.Cone);Brief(zap,land,.24f);zap.FlashEvery=.07f;zap.FlashOn=.05f;zap.Lavish=k%2==1||wave==0;
            }
        }
        foreach(int m in c.Marks)Brief(f.Floor($"Scorch {m}",HcFoot(c,m)+SZ*.1f,2.3f,spark,Surface.ThunderSigil,.8f),last,.85f,.4f);
        f.Lasts(last+1.05f);
        return born+last-.46f;
    }

    // ── Alchemist Slime · Ooze Tap · bounding slimelet ───────────────────────
    // A lump of the slime is thrown at the target and lands as a slimelet,
    // a wobbling jelly with two eyes. It swallows a blue orb off the foe and
    // comes bounding home in three hops with the orb showing through its
    // side, and sinks back into the slime.
    float F58HcOozeTap(Casting c)
    {
        Color jelly=Rgb(.4f,.9f,.3f),lit=Rgb(.8f,1,.6f),orbc=Rgb(.3f,.6f,1),white=Rgb(.64f,.65f,.62f),pupil=Rgb(.05f,.08f,.04f),murk=Rgb(.1f,.3f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.3f,go=last-fly,gulp=last+.14f,home=last+.62f,gone=home+.12f,s0=.05f;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var self=W(c.Source-c.Centre);var landAt=foot-ahead*.9f+SZ*.45f;var back=self+ahead*.8f+SZ*.45f;
        var toss=HcLob(hand,landAt,1.3f);
        Vector3 Where(float t){t+=s0;return t<go?hand:t<last?toss((t-go)/fly):t<gulp?landAt:landAt.Lerp(back,(t-gulp)/(home-gulp))+SZ*(.8f*MathF.Abs(MathF.Sin((t-gulp)/(home-gulp)*MathF.PI*3)));}
        HcCharge(f,c,hand,jelly,lit,go);
        var slimelet=HcTour(f,"Slimelet",Where,s0,gone);
        // Squash on every landing, stretch in the air.
        float hop=(home-gulp)/3;
        slimelet.Sizes.AddRange([(0,.1f),(.2f,.9f),(last-s0-.03f,1.2f),(last-s0+.04f,.85f),(last-s0+.1f,1.15f),(gulp-s0,1.35f),(gulp-s0+hop*.5f,1.5f),(gulp-s0+hop,1.15f),(gulp-s0+hop*1.5f,1.5f),(gulp-s0+hop*2,1.15f),(gulp-s0+hop*2.5f,1.5f),(home-s0,1.1f),(gone-s0,.2f)]);
        HcLamp(slimelet,c,jelly,5.5f,3,.08f,gone-s0);
        Piece Sm(Piece p,float from=.05f)=>HcSpan(On(p,slimelet),from,gone,.08f);
        var belly=Sm(f.Ovoid("Jelly",hand,SZ,.85f,.7f,jelly,Surface.Plasma,.55f));belly.UvScroll=new(.2f,.3f);belly.Sparks=(lit,36,1.1f,1.1f);
        Sm(f.Ovoid("Jelly foot",hand-SZ*.26f,SZ,.9f,.26f,jelly,Surface.Mint),.07f);
        Sm(f.Ovoid("Shine",hand+across*.2f+SZ*.2f+cam*.26f,SZ,.14f,.2f,white,Surface.Ivory),.09f);
        for(int k=-1;k<=1;k+=2){
            Sm(f.Ovoid($"Eye {k}",hand+across*(k*.16f)+cam*.3f+SZ*.1f,cam,.2f,.1f,white,Surface.Ivory),.1f);
            Sm(f.Ovoid($"Pupil {k}",hand+across*(k*.16f)+cam*.35f+SZ*.08f,cam,.09f,.06f,pupil,Surface.Runestone),.11f);
        }
        for(int i=0;i<3;i++){var bubble=Sm(f.Ovoid($"Bubble {i}",hand+SpScatter(i,.2f),SZ,.1f+.03f*i,.1f+.03f*i,lit,Surface.Plasma,.6f),.12f);bubble.FlashEvery=.3f+.1f*i;bubble.FlashOn=.22f;bubble.Lavish=i!=0;}
        // The orb: on the foe first, inside the jelly after.
        var showing=f.Ovoid("Orb",chest,SZ,.42f,.42f,orbc,Surface.Plasma,.9f);showing.FadeIn=.12f;showing.Path.AddRange([chest,chest,landAt]);showing.PathAt.AddRange([0,last-go+.1f,gulp-go+.1f]);HcSpan(showing,go-.1f,gulp,.03f);
        var ringed=f.Add("Orb ring",Shape.Torus,chest,.34f,.34f,orbc,Surface.Plain,new(30,20,0),.8f);ringed.Thickness=.03f;ringed.Segments=22;ringed.FadeIn=.12f;ringed.SpinDegreesPerSecond=300;HcSpan(ringed,go-.1f,last+.04f,.04f);
        var inside=Sm(f.Ovoid("Swallowed orb",hand-SZ*.02f,SZ,.36f,.36f,orbc,Surface.Plasma,.95f),gulp);
        Sm(f.Light("Orb light",hand,1.3f,orbc,Surface.Corona,.6f),gulp);
        HcWake(f,"Thrown ooze",toss,go,fly,5,.9f,lit,murk);
        HcBurst(c,HcWorld(m),born+last,5,14);
        Brief(f.Light("Landed",landAt,2.6f,Colors.White.Lerp(jelly,.35f),Surface.Starburst,.9f),last-.02f,.24f,.3f);
        Brief(f.Light("Swallowed",chest.Lerp(landAt,.6f),2.6f,Colors.White.Lerp(orbc,.35f),Surface.Starburst,.95f),gulp-.03f,.26f,.3f);
        // A splat wherever it lands.
        for(int i=0;i<4;i++){
            float when=i==0?last:gulp+hop*i;var at=i==0?landAt:landAt.Lerp(back,i/3f);at.Z=.1f;
            var splat=f.Floor($"Splat {i}",at,1.1f,jelly,Surface.Wave,.8f);Brief(splat,when,.5f,.4f);splat.GrowTo=2;splat.Lavish=i%2==1;
            for(int k=0;k<3;k++){var fleck=f.Ovoid($"Fleck {i}/{k}",at,SZ,.12f,.14f,jelly,Surface.Mint);Arc(fleck,at+SZ*.1f,at+SpScatter(k+i,.8f),.4f,6);Brief(fleck,when,.35f);fleck.Lavish=true;}
        }
        Brief(f.Floor("Robbed",foot+SZ*.1f,2.4f,orbc,Surface.Accretion,.75f),last,.9f,.3f).SpinDegreesPerSecond=-170;
        Brief(f.Light("Home",back,2.6f,Colors.White.Lerp(jelly,.4f),Surface.Starburst,.85f),home-.02f,.28f,.3f);
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Alchemist Slime · Dissolve · melting helm ────────────────────────────
    // Three gobs of acid are thrown and the target's ward shows itself as a
    // great steel helm: a dome, a brim, a nose guard and a crest. The acid
    // runs over it, the crest falls, the cheek plates slide off, and the
    // dome sinks into a pool of bright metal.
    float F58HcDissolve(Casting c)
    {
        Color acid=Rgb(.6f,.95f,.2f),steel=Rgb(.5f,.52f,.56f),dark=Rgb(.3f,.31f,.35f),molten=Rgb(1,.75f,.35f),crestc=Rgb(.85f,.2f,.15f),fume=Rgb(.3f,.4f,.12f),lit=Rgb(.85f,1,.5f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.26f,go=last-fly,melted=last+.6f;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        int m=c.Marks[0];var foot=HcFoot(c,m);var crownAt=foot+SZ*(SpEyes(m)+.5f);
        HcCharge(f,c,hand,acid,lit,go);
        for(int i=0;i<3;i++){
            var lob=HcLob(hand,crownAt+SZ*.3f+SpScatter(i,.25f),1+.3f*i);float start=go+.03f*i,big=.44f-.07f*i;
            var gob=f.Ovoid($"Acid {i}",hand,SZ,big,big*1.2f,acid,Surface.Mint);for(int j=0;j<=8;j++)gob.Path.Add(lob(j/8f));
            gob.Duration=fly;HcSpan(gob,start,start+fly,.03f);gob.SwingDegrees=200;if(i==0)gob.Sparks=(lit,36,1.3f,1.1f);
            var sheen=f.Light($"Acid light {i}",hand,big*2.6f,acid,Surface.Corona,.55f);sheen.Path.AddRange(gob.Path);sheen.Duration=fly;HcSpan(sheen,start,start+fly,.03f);sheen.Lavish=i!=0;
            HcWake(f,$"Acid reek {i}",lob,start,fly,3,.7f,lit,fume);
        }
        // The helm, facing the camera.
        var helm=f.Hub("Helm",crownAt);helm.StartAt=go-.1f;
        helm.Path.AddRange([crownAt,crownAt,crownAt-SZ*(SpEyes(m)*.5f),foot+SZ*.3f]);helm.PathAt.AddRange([0,last-go+.18f,last-go+.4f,melted-go+.1f]);
        helm.Sizes.AddRange([(0,.6f),(.12f,1.25f),(last-go+.18f,1.25f),(last-go+.4f,1),(melted-go+.1f,.3f)]);
        HcLamp(helm,c,molten,5.5f,3,last-go+.1f,melted-go+.1f);
        Piece Hm(Piece p,float to)=>HcSpan(On(p,helm),go-.1f,to,.08f);
        var dome=Hm(f.Ovoid("Dome",crownAt,SZ,1.1f,1,steel,Surface.Runestone),melted);dome.FadeIn=.12f;
        var brim=Hm(f.Add("Brim",Shape.Torus,crownAt-SZ*.3f,.6f,.6f,dark,Surface.Runestone),melted);brim.Thickness=.07f;brim.Segments=26;brim.FadeIn=.12f;
        Hm(f.Limb("Nose guard",crownAt+cam*.5f-SZ*.2f,crownAt+cam*.55f-SZ*.8f,.12f,dark,Surface.Runestone),last+.3f).FadeIn=.12f;
        // The crest falls off first, then the cheek plates slide down.
        var crest=f.Limb("Crest",crownAt+SZ*.45f-across*.4f,crownAt+SZ*.75f+across*.4f,.2f,crestc,Surface.Folio);crest.FadeIn=.12f;
        crest.Path.AddRange([crest.Origin,crest.Origin,crest.Origin+across*.6f-SZ*.5f,foot+across*1+SZ*.1f]);crest.PathAt.AddRange([0,last-go+.12f,last-go+.26f,last-go+.45f]);crest.SwingDegrees=140;HcSpan(crest,go-.1f,last+.55f,.15f);
        for(int k=-1;k<=1;k+=2){
            var at=crownAt+across*(k*.5f)+cam*.2f-SZ*.5f;
            var cheek=f.Ovoid($"Cheek plate {k}",at,(across*k+cam*.4f).Normalized(),.6f,.07f,steel,Surface.Runestone);cheek.FadeIn=.12f;
            cheek.Path.AddRange([at,at,at-SZ*.6f+across*(k*.2f),foot+across*(k*.9f)+SZ*.08f]);cheek.PathAt.AddRange([0,last-go+.2f+.06f*(k+1),last-go+.36f+.06f*(k+1),last-go+.55f+.06f*(k+1)]);
            cheek.Sizes.AddRange([(0,1),(last-go+.3f,1),(last-go+.6f,.5f)]);HcSpan(cheek,go-.1f,melted,.1f);
        }
        HcBurst(c,HcWorld(m,1.1f),born+last,5,16);
        Brief(f.Light("Splashed",crownAt,3.2f,Colors.White.Lerp(acid,.3f),Surface.Starburst,.95f),last-.02f,.28f,.3f);
        // Acid running down the dome, and metal dripping from the brim.
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5;var rim=crownAt+new Vector3(.58f*MathF.Cos(a),.58f*MathF.Sin(a),-.3f);
            var run=f.Ovoid($"Run {i}",crownAt,SZ,.16f,.34f,acid,Surface.Mint);run.Path.AddRange([crownAt+SZ*.45f+new Vector3(.15f*MathF.Cos(a),.15f*MathF.Sin(a),0),rim]);Brief(run,last+.03f*i,.24f);run.Lavish=i%2==1;
            var drip=f.Ovoid($"Molten drip {i}",rim,SZ,.14f,.3f,molten,Surface.Plasma,.9f);drip.Path.AddRange([rim,foot+new Vector3(.75f*MathF.Cos(a),.75f*MathF.Sin(a),.06f)]);Brief(drip,last+.2f+.07f*i,.3f);drip.Lavish=i%2==0;
            var hiss=f.Light($"Hiss {i}",rim,1.1f,i%2==0?lit:fume,Surface.Smoke,.5f);Brief(hiss,last+.05f*i,.7f,.5f);hiss.Travel=SZ*.8f;hiss.GrowTo=1.9f;hiss.Blend=i%2==0?Blend.Additive:Blend.Alpha;hiss.Lavish=i>2;
        }
        var pool=f.Floor("Molten pool",foot+SZ*.1f,1.2f,molten,Surface.Accretion,.85f);Brief(pool,last+.3f,.7f,.5f);pool.GrowTo=2.1f;pool.SpinDegreesPerSecond=40;
        Brief(f.Floor("Stripped",foot+SZ*.09f,2.6f,acid,Surface.Fracture,.7f),last,.9f,.3f);
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Hive Grub · Hex · gnawing ring ───────────────────────────────────────
    // A fat pale ring with two rows of teeth pointing into its middle, a
    // grub's mouth and nothing else, is thrown turning on edge. It claps
    // onto the target, the two rows of teeth grind against each other, and
    // it drops away leaving a ring of bites.
    float F59HcGnaw(Casting c)
    {
        Color flesh=Rgb(.66f,.64f,.56f),gum=Rgb(.8f,.4f,.45f),tooth=Rgb(.64f,.62f,.5f),bile=Rgb(.7f,.95f,.3f),murk=Rgb(.22f,.3f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.26f,go=last-fly,held=last+.5f,s0=.05f;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var course=HcBend(hand,chest-ahead*.45f,SZ*.6f);
        HcCharge(f,c,hand,bile,flesh,go);
        Vector3 Where(float t)=>t<go-s0?hand:t<last-s0?course((t-(go-s0))/fly):t<held-s0-.14f?chest-ahead*.45f:(chest-ahead*.45f).Lerp(foot-ahead*.6f+SZ*.2f,(t-(held-s0-.14f))/.14f);
        var maw=HcTour(f,"Maw",Where,s0,held);
        // The mouth opens toward the foe; it wheels about that way as it flies.
        maw.Animate=(p,t)=>{var size=p.Node.Scale;p.Node.Basis=new Basis(ahead,Math.Min(t,last-s0)*16);p.Node.Scale=size;};
        maw.Sizes.AddRange([(0,.1f),(.2f,1.1f),(last-s0,1.4f),(last-s0+.06f,1.2f),(held-s0,1.1f)]);
        HcLamp(maw,c,bile,5,3,.08f,held-s0);
        Piece Mw(Piece p,float from=.05f)=>HcSpan(On(p,maw),from,held,.1f);
        var lips=Mw(f.Add("Lips",Shape.Torus,hand,.52f,.52f,flesh,Surface.Ivory,Aim(ahead)+new Vector3(90,0,0)));lips.Thickness=.2f;lips.Segments=26;
        var gums=Mw(f.Add("Gums",Shape.Torus,hand+ahead*.08f,.4f,.4f,gum,Surface.Mint,Aim(ahead)+new Vector3(90,0,0)),.07f);gums.Thickness=.1f;gums.Segments=22;
        Mw(f.Ovoid("Gullet",hand-ahead*.14f,ahead,.6f,.2f,gum*.4f,Surface.Runestone),.07f);
        for(int i=0;i<3;i++){var fold=Mw(f.Add($"Fold {i}",Shape.Torus,hand-ahead*(.16f+.14f*i),.46f-.07f*i,.46f-.07f*i,flesh,Surface.Ivory,Aim(ahead)+new Vector3(90,0,0)),.08f+.02f*i);fold.Thickness=.12f;fold.Segments=20;fold.Lavish=i==2;}
        // Two rows of teeth on their own turning rings, one each way.
        for(int row=0;row<2;row++){
            var wheel=On(f.Hub($"Teeth {row}",hand),maw);wheel.StartAt=s0;
            int way=row==0?1:-1;float mine=last-s0;
            wheel.Animate=(p,t)=>{var size=p.Node.Scale;p.Node.Basis=new Basis(ahead,way*Math.Max(0,t-mine)*14);p.Node.Scale=size;};
            int count=row==0?9:7;float r=row==0?.4f:.3f;
            for(int i=0;i<count;i++){
                float a=i*MathF.Tau/count;var radial=SZ*MathF.Cos(a)+left*MathF.Sin(a);
                HcSpan(On(f.Limb($"Tooth {row}/{i}",hand+radial*r+ahead*(.1f+.1f*row),hand+radial*(r-.24f)+ahead*(.2f+.1f*row),.1f,tooth,Surface.Ivory,kind:Shape.Cone),wheel),.1f,held,.1f).Lavish=i%2==1;
            }
        }
        var drool=Mw(f.Light("Bile",hand+ahead*.1f,1.1f,bile,Surface.Corona,.6f),.1f);drool.Sparks=(bile,36,1.3f,1.1f);
        HcWake(f,"Maw wake",course,go,fly,6,.9f,bile,murk);
        HcBurst(c,HcWorld(m),born+last,5,16);
        Brief(f.Light("Clapped on",chest,3,Colors.White.Lerp(bile,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        for(int i=0;i<4;i++){var chew=f.Light($"Gnaw {i}",chest-ahead*.3f+SpScatter(i,.2f),1,tooth,Surface.Starburst,.85f);Brief(chew,last+.08f+.08f*i,.12f,.4f);chew.Lavish=i%2==1;}
        // The ring of bites it leaves, on the camera's side of the chest.
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;var at=chest+cam*.42f+(SZ*MathF.Cos(a)+HcAcross(cam)*MathF.Sin(a))*.34f;
            var bite=f.Ovoid($"Bite {i}",at,cam,.12f,.06f,bile,Surface.Plasma,.9f);HcGrow(bite,last+.3f+.012f*i,.06f,last+.85f,.25f);bite.Lavish=i%2==1;
        }
        for(int i=0;i<3;i++){var fume=f.Light($"Bile fume {i}",chest+SpScatter(i,.35f),1.3f,i==1?bile:murk,Surface.Smoke,.5f);Brief(fume,last+.1f+.06f*i,.7f,.5f);fume.Travel=SZ*.7f;fume.GrowTo=1.8f;fume.Blend=i==1?Blend.Additive:Blend.Alpha;fume.Lavish=i==2;}
        Brief(f.Floor("Gnawed",foot+SZ*.1f,2.4f,bile,Surface.Fracture,.75f),last,.85f,.3f);
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Grove Hippogryph · Spark · gold-tipped quill ─────────────────────────
    // One long jade feather with a point of gold light for a head is cast
    // like an arrow, rolling as it flies. It stands in the target for a
    // moment, shivering, and the gold bursts out of its point.
    float F62HcQuill(Casting c)
    {
        Color jade=Rgb(.3f,.8f,.55f),dark=Rgb(.1f,.4f,.3f),shaft=Rgb(.62f,.6f,.5f),gold=Rgb(1,.85f,.3f),hot=Rgb(1,.97f,.75f),deep=Rgb(.06f,.25f,.18f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.24f,go=last-fly,held=last+.35f,s0=.05f;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var way=(chest-hand).Normalized();var stuck=chest-way*.7f;
        var course=HcBend(hand,stuck,SZ*.25f);
        HcCharge(f,c,hand,gold,hot,go);
        Vector3 Where(float t)=>t<go-s0?hand:t<last-s0?course((t-(go-s0))/fly):stuck;
        var quill=HcTour(f,"Quill",Where,s0,held);
        // Rolls in flight; shivers about its point once it has struck.
        quill.Animate=(p,t)=>{var size=p.Node.Scale;float since=t-(last-s0);p.Node.Basis=since<0?new Basis(way,t*18):new Basis(way.Cross(SZ).Normalized(),.2f*MathF.Sin(since*50)*MathF.Exp(-since*9));p.Node.Scale=size;};
        quill.Sizes.AddRange([(0,.1f),(.2f,1.2f),(last-s0,1.45f),(held-s0-.1f,1.45f),(held-s0,.3f)]);
        HcLamp(quill,c,gold,5.5f,3.4f,.08f,held-s0);
        Piece Q(Piece p,float from=.05f)=>HcSpan(On(p,quill),from,held,.1f);
        Q(f.Limb("Shaft",hand-way*1.2f,hand+way*.5f,.06f,shaft,Surface.Ivory));
        var head=Q(f.Limb("Gold point",hand+way*.35f,hand+way*.95f,.3f,gold,Surface.Plasma,.95f,Shape.Cone),.08f);head.Sparks=(hot,36,1.6f,1.1f);
        Q(f.Light("Point glow",hand+way*.7f,1.5f,gold,Surface.Corona,.6f),.1f);
        // The vane: five flat panes down the shaft, widest in the middle, the last two dark.
        float[] wide=[.34f,.52f,.6f,.5f,.3f];
        for(int i=0;i<5;i++)Q(f.Ovoid($"Vane {i}",hand-way*(.15f+.24f*i),SZ,wide[i],.04f,i>=3?dark:jade,Surface.Mint),.08f+.02f*i);
        for(int k=-1;k<=1;k+=2)Q(f.Limb($"Notch {k}",hand-way*.55f,hand-way*.75f+left*(k*.3f),.035f,dark,Surface.Runestone),.12f).Lavish=true;
        HcWake(f,"Gold line",course,go,fly,6,.8f,gold,deep);
        Brief(f.Streak("Gold streak",hand,stuck,.2f,gold,.6f,Surface.Slipstream),go+.04f,.34f,.5f);
        HcBurst(c,HcWorld(m),born+last,5,18);
        Brief(f.Light("Struck",chest,3,Colors.White.Lerp(gold,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var ring=f.Add("Gold ring",Shape.Torus,chest,.45f,.45f,gold,Surface.Plain,Aim(way)+new Vector3(90,0,0),.85f);ring.Thickness=.05f;ring.Segments=28;Brief(ring,last,.34f);ring.GrowTo=3.4f;
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;var out_=SZ*MathF.Cos(a)+left*MathF.Sin(a);
            var ray=f.Limb($"Gold ray {i}",chest+out_*.2f,chest+out_*(.9f+.2f*(i%2)),.14f,i%2==0?gold:hot,Surface.Plasma,.9f,Shape.Cone);Brief(ray,last,.3f,.3f);ray.Lavish=i%2==1;
        }
        for(int i=0;i<3;i++){
            var down=f.Ovoid($"Loose barb {i}",chest,ahead,.14f,.4f,i==1?dark:jade,Surface.Mint);Arc(down,chest+SpScatter(i,.3f),foot+SpScatter(i,.9f)+SZ*.08f,.6f,7);Brief(down,last+.03f*i,.6f);down.SwingDegrees=300;down.Lavish=i!=1;
        }
        Brief(f.Floor("Gilded",foot+SZ*.1f,2.3f,gold,Surface.Starburst,.75f),last,.8f,.3f).SpinDegreesPerSecond=90;
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Grove Hippogryph · Swift Flight · soaring wings ──────────────────────
    // A pair of great wings of jade light comes gliding from behind the
    // party, five long feathers on each arm, and beats twice as it passes
    // over. A small pair of wings opens at the back of every ally it
    // crosses.
    float F62HcSwiftFlight(Casting c)
    {
        Color jade=Rgb(.35f,.9f,.6f),pale=Rgb(.8f,1,.9f),bonec=Rgb(.62f,.6f,.5f),gold=Rgb(1,.88f,.4f),deep=Rgb(.06f,.28f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,go=last-.44f,done=last+.2f,gone=done+.2f;
        c.Beats(formed:born+.32f,act:hit-.44f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var dir=W(c.Facing.Normalized());var side=new Vector3(-dir.Y,dir.X,0);float reach=c.Spread+2;
        var start=-dir*reach+SZ*2.6f;var end=dir*reach+SZ*2.9f;
        Vector3 Glide(float u)=>start.Lerp(end,u)-SZ*(.5f*MathF.Sin(u*MathF.PI));
        HcCharge(f,c,hand,jade,pale,go);
        var bird=HcRide(f,"Wings",Glide,.08f,go,done-go);
        bird.Sizes.AddRange([(0,.1f),(.3f,.8f),(go-.08f,1),(done-.08f,1),(gone-.08f,.3f)]);
        HcLamp(bird,c,jade,8,3,.15f,done);
        HcSpan(On(f.Ovoid("Keel",start,dir,.4f,1,pale,Surface.Plasma,.7f),bird),.08f,gone,.15f);
        for(int k=-1;k<=1;k+=2){
            var wing=On(f.Hub($"Wing {k}",start+side*(k*.15f)),bird);wing.Hinge=dir;
            // Up before the pass, two beats over the party, then held out.
            wing.Turn.AddRange([(0,k*30),(go-.08f,k*22),(go+.06f,-k*30),(go+.18f,k*26),(go+.3f,-k*30),(go+.42f,k*20),(gone,k*10)]);
            var elbow=start+side*(k*1)+dir*.2f;var wrist=start+side*(k*1.8f)-dir*.1f;
            HcSpan(On(f.Limb($"Arm {k}",start+side*(k*.15f),elbow,.16f,bonec,Surface.Ivory),wing),.1f,gone,.15f);
            HcSpan(On(f.Limb($"Hand {k}",elbow,wrist,.12f,bonec,Surface.Ivory),wing),.13f,gone,.15f);
            for(int i=0;i<5;i++){
                float u=i/4f;var from=(start+side*(k*.4f)).Lerp(wrist,u);var out_=(side*(k*(.2f+.8f*u))-dir*(1-.4f*u)).Normalized();
                var feather=HcSpan(On(f.Limb($"Feather {k}/{i}",from,from+out_*(.9f+.6f*u),.34f-.03f*i,i%2==0?jade:pale,Surface.Mint,kind:Shape.FacetedBlade),wing),.14f+.02f*i,gone,.15f);feather.Lavish=i%2==1&&k>0;
            }
            for(int i=0;i<3;i++){var covert=HcSpan(On(f.Ovoid($"Covert {k}/{i}",start+side*(k*(.45f+.4f*i))-dir*.15f,SZ,.5f-.06f*i,.05f,pale,Surface.Mint),wing),.12f+.02f*i,gone,.15f);covert.Lavish=i==1;}
        }
        HcWake(f,"Slipstream",Glide,go,done-go,8,1.3f,pale,deep);
        for(int i=0;i<4;i++){
            float u=(i+.5f)/4;var at=Glide(u);at.Z=.09f;
            var shadow=f.Floor($"Wing shadow {i}",at,3,jade,Surface.Wave,.5f);Brief(shadow,go+(done-go)*u,.5f,.6f);shadow.Lavish=i%2==1;
        }
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);
            float u=Math.Clamp((foot.Dot(dir)+reach)/(2*reach),0,1),at=go+(done-go)*u,end2=at+.75f;
            HcBurst(c,HcWorld(m),born+at,2,0);
            Brief(f.Streak($"Lifted {m}",foot+SZ*.2f,foot+SZ*(SpEyes(m)+1.2f),.8f,pale,.55f,Surface.Slipstream),at,.45f,.5f);
            // Small wings at the ally's back: an arm and three feathers each, that open and beat.
            var back=chest-dir*.3f+SZ*.2f;
            for(int k=-1;k<=1;k+=2){
                var small=f.Hub($"Small wing {m}/{k}",back);small.StartAt=at;small.Hinge=dir;small.Turn.AddRange([(0,k*70),(.1f,-k*10),(.22f,k*30),(.34f,-k*14),(.46f,k*24),(.6f,0)]);
                small.Sizes.AddRange([(0,.2f),(.1f,1),(.65f,1),(.75f,.3f)]);
                for(int i=0;i<3;i++){
                    var out_=(side*k+SZ*(.5f-.4f*i)).Normalized();
                    HcSpan(On(f.Limb($"Small feather {m}/{k}/{i}",back+side*(k*.1f),back+side*(k*.1f)+out_*(.9f-.15f*i),.24f,i==1?pale:jade,Surface.Mint,kind:Shape.FacetedBlade),small),at,end2,.15f).Lavish=i==2;
                }
            }
            Brief(f.Light($"Winged {m}",back,2.2f,Colors.White.Lerp(jade,.4f),Surface.Starburst,.85f),at-.02f,.24f,.3f);
            var swift=f.Light($"Swift {m}",foot+SZ*1,1.8f,gold,Surface.Corona,.55f);Brief(swift,at+.12f,.6f,.6f);swift.Travel=SZ*.6f;swift.Sparks=(pale,30,.9f,1.1f);
            Brief(f.Floor($"Windswept {m}",foot+SZ*.1f,2.3f,jade,Surface.Accretion,.75f),at,.7f,.4f).SpinDegreesPerSecond=260;
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Cave Bat · Gust · wing clap ──────────────────────────────────────────
    // Two purple bat wings, three spars and scalloped skin each, stand
    // spread on one hinge beside the bat and clap together like hands. The
    // clap drives a flat wall of air, ripple inside ripple, across the
    // enemy line.
    float F63HcGust(Casting c)
    {
        Color skin=Rgb(.5f,.25f,.7f),spar=Rgb(.2f,.1f,.28f),pale=Rgb(.9f,.8f,1),air=Rgb(.8f,.75f,1),dust=Rgb(.4f,.36f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,clap=last-.3f,done=last+.2f;
        c.Beats(formed:born+.32f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var hingeAt=hand-ahead*.4f+SZ*.1f;
        HcCharge(f,c,hand,skin,pale,clap);
        HcLamp(f.Hub("Clap lamp",hingeAt+ahead*1),c,pale,6,2.8f,.15f,done);
        for(int k=-1;k<=1;k+=2){
            var wing=f.Hub($"Wing {k}",hingeAt);wing.Hinge=SZ;
            // Built pointing ahead; held wide to the side, then swung shut.
            wing.Turn.AddRange([(0,k*40),(.3f,k*82),(clap-.07f,k*90),(clap+.03f,k*4),(clap+.14f,k*24),(done,k*30)]);
            wing.Sizes.AddRange([(0,.1f),(.3f,1),(done,1),(done+.2f,.3f)]);
            Piece Wg(Piece p,float from)=>HcSpan(On(p,wing),from,done+.2f,.15f);
            var wrist=hingeAt+ahead*.7f+SZ*.5f;
            Wg(f.Limb($"Arm {k}",hingeAt,wrist,.13f,spar,Surface.Runestone),.04f);
            Wg(f.Limb($"Thumb {k}",wrist,wrist+ahead*.1f+SZ*.3f,.09f,spar,Surface.Runestone,kind:Shape.Cone),.1f).Lavish=k>0;
            Vector3[] tips=[wrist+ahead*1.2f+SZ*.5f,wrist+ahead*1.3f-SZ*.3f,wrist+ahead*.8f-SZ*1];
            for(int i=0;i<3;i++){
                Wg(f.Limb($"Spar {k}/{i}",wrist,tips[i],.07f,spar,Surface.Runestone,kind:Shape.Cone),.08f+.03f*i);
                var next=i<2?tips[i+1]:hingeAt-SZ*.7f;var at=(wrist+tips[i]+next)/3;
                Wg(f.Ovoid($"Skin {k}/{i}",at,left,1.05f-.12f*i,.04f,skin,Surface.Folio),.12f+.03f*i);
                Wg(f.Ovoid($"Scallop {k}/{i}",(tips[i]+next)*.5f,left,.5f,.04f,skin*.8f,Surface.Folio),.14f+.03f*i).Lavish=i==1;
            }
        }
        var meet=hingeAt+ahead*1.5f+SZ*.3f;
        HcBurst(c,c.Source+K9Dir(c)*1.2f+Vector3.Up*1.2f,born+clap,4,10);
        Brief(f.Light("Clap",meet,3.4f,Colors.White.Lerp(pale,.4f),Surface.Starburst,.9f),clap,.26f,.3f);
        // The wall of air: three rings one inside another round a pane, upright across the line.
        var far=ahead*(c.Spread+1.4f)+SZ*1.2f;
        var wall=f.Hub("Air wall",meet);wall.StartAt=clap;wall.Path.AddRange([meet,far]);wall.PathAt.AddRange([0,done-clap]);
        wall.Sizes.AddRange([(0,.3f),(.08f,1),(done-clap,1.9f)]);
        HcLamp(wall,c,air,6,2.6f,.02f,done-clap);
        for(int i=0;i<3;i++){
            var ripple=On(f.Add($"Ripple {i}",Shape.Torus,meet,.5f+.42f*i,.5f+.42f*i,i==1?pale:air,Surface.Mint,Aim(ahead)+new Vector3(90,0,0)),wall);ripple.Thickness=.06f-.01f*i;ripple.Segments=30;HcSpan(ripple,clap+.02f*i,done+.05f,.1f);
        }
        var pane=On(f.Ovoid("Pressed air",meet,ahead,2.7f,.06f,air,Surface.Plasma,.3f),wall);pane.UvScroll=new(.5f,.5f);HcSpan(pane,clap,done+.05f,.1f);
        HcWake(f,"Driven air",u=>meet.Lerp(far,u),clap,done-clap,7,1.3f,pale,dust);
        foreach(int m in c.Marks){
            var chest=HcChest(c,m);var foot=HcFoot(c,m);
            HcBurst(c,HcWorld(m),born+last,4,12);
            Brief(f.Light($"Buffeted {m}",chest,2.4f,Colors.White.Lerp(air,.3f),Surface.Starburst,.9f),last-.02f,.24f,.3f);
            for(int i=0;i<3;i++){var blown=f.Streak($"Blown {m}/{i}",chest-ahead*.4f+SZ*(.4f*(i-1)),chest+ahead*2+SZ*(.4f*(i-1)),.4f,pale,.6f,Surface.Slipstream);Brief(blown,last+.03f*i,.35f,.4f);blown.Lavish=i!=1;}
            var kick=f.Light($"Kicked up {m}",foot+SZ*.3f,1.3f,dust,Surface.Smoke,.5f);Brief(kick,last,.6f,.5f);kick.Travel=ahead*1.2f+SZ*.4f;kick.GrowTo=1.9f;kick.Blend=Blend.Alpha;
            var press=f.Floor($"Pressed {m}",foot+SZ*.1f,2.3f,air,Surface.Wave,.7f);Brief(press,last,.6f,.4f);press.GrowTo=1.6f;
        }
        f.Lasts(last+1.05f);
        return born+clap;
    }
}
