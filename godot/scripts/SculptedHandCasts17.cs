using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17. This file: the Sun Priest's pillar, carried suns and
// chalice, the Farstrider's bow, the Spellbinder's rune stones and geode, and the Spellbreaker's gauntlet.
public partial class Valley
{
    static Sculptor[] HandCasts17Table()=>[
        new("kind:96:0","sun and pillar",(v,c)=>v.F96HcSunPillar(c),.06f),
        new("kind:96:1:Mend","suns carried in two hands",(v,c)=>v.F96HcMend(c),0),
        new("shelf:hand:kind:96:1:Purify","overflowing chalice",(v,c)=>v.F96HcSunBath(c),0),
        new("shelf:hand:kind:97:1:Volley","drawn bow",(v,c)=>v.F97HcSplitShot(c),.1f),
        new("kind:98:0","sentence of rune stones",(v,c)=>v.F98HcRunes(c),.05f),
        new("kind:98:1:Nova","split geode",(v,c)=>v.F98HcGeode(c),.14f),
        new("shelf:hand:kind:99:1:Drain","open gauntlet",(v,c)=>v.F99HcManaBurn(c),.08f)];

    // ── Sun Priest · Spark · sun and pillar ──────────────────────────────────
    // The priest sends a spark of gold straight up. A small sun with eight
    // rays opens high over the target, and a pillar of solid light comes
    // down from it onto the foe with rings sliding down its length.
    float F96HcSunPillar(Casting c)
    {
        Color gold=Rgb(1,.8f,.25f),white=Rgb(1,.97f,.8f),amber=Rgb(.95f,.55f,.12f),dusk=Rgb(.4f,.3f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,up=last-.44f,open=last-.26f,fall=last-.1f,gone=last+.45f;
        c.Beats(formed:born+.26f,act:hit-.12f,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        int m=c.Marks[0];var foot=HcFoot(c,m);var chest=HcChest(c,m);
        // The foe stands near the top of the view, so the sun hangs only a little above its plate.
        var high=foot+SZ*(SpEyes(m)+1.5f)+cam*.4f;
        HcCharge(f,c,hand,gold,white,up);
        var sent=f.Light("Sent up",hand,.8f,white,Surface.Spark,.95f);sent.Path.AddRange([hand,hand+SZ*3.2f,high]);Brief(sent,up,open-up);sent.Sparks=(gold,36,1.6f,1.1f);
        Brief(f.Streak("Sent line",hand,hand+SZ*3.4f,.2f,gold,.6f,Surface.Slipstream),up,.3f,.5f);
        var sun=f.Hub("Sun",high);sun.StartAt=open;HcSpin(sun,cam,2.6f);
        sun.Sizes.AddRange([(0,.1f),(.1f,1.1f),(fall-open,1.1f),(fall-open+.05f,1.35f),(last-open+.1f,1.1f),(gone-open-.1f,1),(gone-open,.3f)]);
        HcLamp(sun,c,gold,9,3.8f,.03f,gone-open);
        Piece Sn(Piece p,float from=0)=>HcSpan(On(p,sun),open+from,gone,.12f);
        Sn(f.Ovoid("Disc",high,cam,.8f,.16f,gold,Surface.Bronze));
        Sn(f.Ovoid("Disc face",high+cam*.07f,cam,.5f,.1f,white,Surface.Bronze),.03f);
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;var dir=across*MathF.Cos(a)+SZ*MathF.Sin(a);
            Sn(f.Limb($"Ray {i}",high+dir*.38f,high+dir*(i%2==0?.85f:.62f),.2f,i%2==0?gold:amber,Surface.Bronze,kind:Shape.Cone),.03f+.01f*i).Lavish=i%2==1;
        }
        var blaze=Sn(f.Light("Blaze",high,2.6f,gold,Surface.Corona,.55f),.04f);blaze.Sparks=(white,36,1.5f,1.1f);
        Brief(f.Light("Opened",high,3.2f,Colors.White.Lerp(gold,.3f),Surface.Starburst,.9f),open-.02f,.24f,.3f);
        // The pillar: a core and a sheath, and three rings that slide down it.
        var from=high-SZ*.3f;var to=foot+SZ*.1f;
        var core=f.Limb("Pillar core",from,to,.5f,white,Surface.Plasma,.95f);HcGrow(core,fall,.07f,last+.3f,.2f);
        var sheath=f.Limb("Pillar sheath",from,to,1,gold,Surface.Plasma,.5f);HcGrow(sheath,fall,.07f,last+.36f,.25f);sheath.UvScroll=new(0,-4);
        for(int i=0;i<3;i++){
            var ring=f.Add($"Sliding ring {i}",Shape.Torus,from,.5f,.5f,i==1?white:gold,Surface.Mint);ring.Thickness=.05f;ring.Segments=26;
            ring.Path.AddRange([from,to]);Brief(ring,fall+.04f+.07f*i,.2f);ring.GrowTo=1.5f;ring.Lavish=i==1;
        }
        HcBurst(c,HcWorld(m),born+last,6,22);
        Brief(f.Light("Sunstruck",chest,3.6f,Colors.White.Lerp(gold,.3f),Surface.Starburst,.95f),last-.02f,.28f,.3f);
        var shock=f.Add("Sun ring",Shape.Torus,foot+SZ*.3f,.5f,.5f,white,Surface.Plain,default,.85f);shock.Thickness=.05f;shock.Segments=30;Brief(shock,last,.36f);shock.GrowTo=3.6f;
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var ray=f.Limb($"Ground ray {i}",foot+radial*.4f+SZ*.12f,foot+radial*(1.3f+.2f*(i%2))+SZ*.12f,.16f,i%2==0?gold:white,Surface.Plasma,.9f,Shape.Cone);Brief(ray,last,.34f,.3f);ray.Lavish=i%2==1;
        }
        for(int i=0;i<3;i++){var heat=f.Light($"Heat {i}",chest+SpScatter(i,.3f),1.3f,i==1?white:dusk,Surface.Smoke,.5f);Brief(heat,last+.06f*i,.7f,.5f);heat.Travel=SZ*.7f;heat.GrowTo=1.8f;heat.Blend=i==1?Blend.Additive:Blend.Alpha;heat.Lavish=i==2;}
        Brief(f.Floor("Sun scar",foot+SZ*.1f,2.5f,gold,Surface.Sundial,.8f),last,.85f,.3f).SpinDegreesPerSecond=80;
        f.Lasts(last+.95f);
        return born+up;
    }

    // ── Sun Priest · Mend · suns carried in two hands ────────────────────────
    // For each ally a small sun, a globe ringed with six flames, is lifted
    // from the priest in a pair of hands made of light. The hands carry it
    // across cupped, open over the ally, and the sun sinks into its chest.
    float F96HcMend(Casting c)
    {
        Color gold=Rgb(1,.8f,.25f),white=Rgb(1,.97f,.8f),handc=Rgb(1,.9f,.6f),amber=Rgb(.95f,.55f,.12f),dusk=Rgb(.4f,.3f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born;
        c.Beats(formed:born+.3f,act:hit-.45f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        HcCharge(f,c,hand,gold,white,last-.5f);
        for(int n=0;n<c.Marks.Length;n++){
            int m=c.Marks[n];var foot=HcFoot(c,m);var chest=HcChest(c,m);
            float carry=.32f,go=last-.5f+.05f*n,over=go+carry,given=over+.14f,end=given+.2f;
            var above=chest+SZ*.9f+cam*.3f;var lift=hand+SZ*.5f;var road=HcLob(lift,above,.7f);
            Vector3 Where(float t)=>t<carry?road(t/carry):above;
            var pair=HcTour(f,$"Carried {m}",Where,go,end);
            pair.Sizes.AddRange([(0,.2f),(.08f,1),(carry,1.15f),(end-go,.6f)]);
            HcLamp(pair,c,gold,4.5f,2.8f,.03f,given-go);
            // The hands: a palm and a mitt of fingers each, hinged at the heel so that they open.
            for(int k=-1;k<=1;k+=2){
                var heel=lift+across*(k*.1f)-SZ*.3f;
                var palm=On(f.Hub($"Hand {m}/{k}",heel),pair);palm.StartAt=go;palm.Hinge=cam;
                palm.Turn.AddRange([(0,-k*24),(carry,-k*20),(carry+.1f,-k*78),(end-go,-k*90)]);
                Piece Hn(Piece p)=>HcSpan(On(p,palm),go,end,.12f);
                Hn(f.Ovoid($"Palm {m}/{k}",heel+across*(k*.2f)+SZ*.12f,(SZ+across*(k*.5f)).Normalized(),.44f,.1f,handc,Surface.Plasma,.8f));
                Hn(f.Limb($"Fingers {m}/{k}",heel+across*(k*.34f)+SZ*.2f,heel+across*(k*.5f)+SZ*.56f,.3f,handc,Surface.Plasma,.8f,Shape.Cone));
                Hn(f.Limb($"Thumb {m}/{k}",heel+across*(k*.16f)+cam*.2f,heel+across*(k*.3f)+cam*.26f+SZ*.3f,.12f,white,Surface.Plasma,.8f,Shape.Cone)).Lavish=k>0;
            }
            // The sun: it rides in the hands, then goes down into the chest.
            Vector3 Sun(float t)=>t<carry+.06f?Where(t)+SZ*.12f:above.Lerp(chest,Math.Min(1,(t-carry-.06f)/.12f));
            var orb=HcTour(f,$"Small sun {m}",Sun,go,given+.03f);HcSpin(orb,cam,5);
            orb.Sizes.AddRange([(0,.2f),(.08f,1),(carry+.06f,1.15f),(given-go+.03f,.3f)]);
            var globe=HcSpan(On(f.Ovoid($"Globe {m}",lift,SZ,.4f,.4f,gold,Surface.Plasma,.95f),orb),go,given+.03f,.04f);if(n==0)globe.Sparks=(white,36,1.3f,1.1f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6;var dir=across*MathF.Cos(a)+SZ*MathF.Sin(a);
                HcSpan(On(f.Limb($"Sun flame {m}/{i}",lift+dir*.18f,lift+dir*(.4f+.06f*(i%2)),.16f,i%2==0?amber:white,Surface.Plasma,.9f,Shape.Cone),orb),go,given+.03f,.04f).Lavish=i%2==1;
            }
            HcSpan(On(f.Light($"Sun glow {m}",lift,1.5f,gold,Surface.Corona,.6f),orb),go,given+.03f,.04f);
            HcWake(f,$"Warmth {m}",road,go,carry,4,.7f,white,dusk);
            HcBurst(c,HcWorld(m),born+given,2,0);
            Brief(f.Light($"Taken in {m}",chest,2.4f,Colors.White.Lerp(gold,.4f),Surface.Starburst,.9f),given-.02f,.26f,.3f);
            for(int i=0;i<2;i++){var warm=f.Add($"Warm ring {m}/{i}",Shape.Torus,chest,.3f,.3f,i==0?gold:white,Surface.Plain,default,.75f);warm.Thickness=.03f;warm.Segments=24;warm.Facing=Facing.FaceCamera;Brief(warm,given+.08f*i,.45f);warm.GrowTo=3.4f;warm.Lavish=i==1;}
            Brief(f.Floor($"Mend ground {m}",foot+SZ*.1f,2.2f,gold,Surface.Sundial,.75f),given,.85f,.3f).SpinDegreesPerSecond=60;
            var mend=f.Light($"Mended {m}",foot+SZ*1,1.8f,white,Surface.Corona,.6f);Brief(mend,given+.05f,.6f,.6f);mend.Travel=SZ*.6f;mend.Sparks=(white,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+last-.5f;
    }

    // ── Sun Priest · Sun Bath · overflowing chalice ──────────────────────────
    // A golden chalice turns in the air over the party: a wide bowl, a knop
    // on its stem and a round foot. Light wells up in it, brims and spills
    // over the rim in an arc to every ally, and the dark specks on them
    // lift off in the pour.
    float F96HcSunBath(Casting c)
    {
        Color gold=Rgb(1,.78f,.25f),deepgold=Rgb(.75f,.5f,.12f),light=Rgb(1,.97f,.75f),gem=Rgb(.9f,.2f,.2f),grime=Rgb(.18f,.12f,.2f),dusk=Rgb(.4f,.3f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,brim=last-.36f,done=last+.55f;
        c.Beats(formed:born+.34f,act:hit-.36f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        var hang=SZ*3+cam*.5f;
        HcCharge(f,c,hand,gold,light,brim);
        var cup=f.Hub("Chalice",hang);HcSpin(cup,SZ,1.4f);
        cup.Path.AddRange([hang-SZ*1.3f,hang,hang]);cup.PathAt.AddRange([0,.3f,done]);
        cup.Sizes.AddRange([(0,.1f),(.3f,1),(brim,1),(brim+.06f,1.08f),(done,1),(done+.2f,.3f)]);
        HcLamp(cup,c,light,10,3.4f,brim-.1f,done);
        Piece Ch(Piece p,float from)=>HcSpan(On(p,cup),from,done+.2f,.15f);
        Ch(f.Limb("Bowl",hang+SZ*.55f,hang-SZ*.1f,1.25f,gold,Surface.Bronze,kind:Shape.Cone),.02f);
        var rim=Ch(f.Add("Rim",Shape.Torus,hang+SZ*.55f,.62f,.62f,deepgold,Surface.Bronze),.05f);rim.Thickness=.05f;rim.Segments=30;
        Ch(f.Limb("Stem",hang-SZ*.05f,hang-SZ*.75f,.14f,gold,Surface.Bronze),.06f);
        Ch(f.Ovoid("Knop",hang-SZ*.35f,SZ,.34f,.24f,deepgold,Surface.Bronze),.08f);
        Ch(f.Limb("Foot",hang-SZ*.72f,hang-SZ*.98f,.8f,gold,Surface.Bronze,kind:Shape.Cone),.08f).Euler+=new Vector3(180,0,0);
        for(int i=0;i<4;i++){float a=i*MathF.Tau/4;Ch(f.Ovoid($"Stone {i}",hang+new Vector3(.4f*MathF.Cos(a),.4f*MathF.Sin(a),.3f),new Vector3(MathF.Cos(a),MathF.Sin(a),-.4f).Normalized(),.14f,.08f,gem,Surface.Mint),.1f).Lavish=i%2==1;}
        // The light in it: a surface that rises to the rim and glows.
        var wine=On(f.Ovoid("Light in the bowl",hang+SZ*.5f,SZ,1.1f,.12f,light,Surface.Plasma,.95f),cup);wine.Sizes.AddRange([(0,.3f),(brim-.2f,1)]);wine.Path.AddRange([hang+SZ*.2f,hang+SZ*.52f]);wine.Duration=brim-.2f;HcSpan(wine,.2f,done+.2f,.15f);wine.Sparks=(light,36,1.4f,1.1f);
        Ch(f.Light("Brimming",hang+SZ*.6f,2.4f,light,Surface.Corona,.55f),brim-.15f);
        Brief(f.Light("Brims",hang+SZ*.6f,3.6f,Colors.White.Lerp(gold,.3f),Surface.Starburst,.9f),brim-.02f,.3f,.3f);
        var lipAt=hang+SZ*.55f;
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);var crown=HcCrown(c,m);float land=last+.03f*n-.03f*(c.Marks.Length-1);
            var flat=foot-hang;flat.Z=0;var outward=flat.Length()>.3f?flat.Normalized():ahead;var spill=lipAt+outward*.62f;
            Vector3 Pour(float u)=>spill.Lerp(crown,u)+outward*(.5f*MathF.Sin(u*MathF.PI))+SZ*(.4f*MathF.Sin(u*MathF.PI*.7f));
            // The spill: eleven beads of light of unequal size, head to tail down one arc.
            for(int i=0;i<11;i++){
                float big=.12f+.1f*MathF.Abs(MathF.Sin(i*2.1f+n)),start=land-.28f+.028f*i;
                var bead=f.Ovoid($"Spilt light {m}/{i}",spill,SZ,big,big*1.5f,i%3==0?gold:light,Surface.Plasma,.95f);
                for(int j=0;j<=8;j++)bead.Path.Add(Pour(j/8f)+SpScatter(i+n,.12f)*(j/8f));
                bead.Duration=.24f;HcSpan(bead,start,start+.24f,.03f);bead.Lavish=i%3==2;
            }
            var arc=f.Streak($"Pour {m}",spill,crown,.5f,light,.45f,Surface.Slipstream);Brief(arc,land-.24f,.7f,.5f);
            HcBurst(c,HcWorld(m,1),born+land,3,0);
            Brief(f.Light($"Bathed {m}",crown,2.4f,Colors.White.Lerp(gold,.4f),Surface.Starburst,.9f),land-.02f,.26f,.3f);
            var wash=f.Add($"Light ring {m}",Shape.Torus,crown,.6f,.6f,light,Surface.Mint);wash.Thickness=.06f;wash.Segments=24;Brief(wash,land,.5f);wash.Travel=-SZ*(SpEyes(m)+.1f);
            // The specks: four that lift off in the pour, shrink and go out.
            for(int i=0;i<4;i++){
                var from=chest+SpScatter(i+n,.4f);var to=from+SZ*(.9f+.2f*i)+SpScatter(i,.3f);
                var speck=f.Ovoid($"Speck {m}/{i}",from,SZ,.2f,.24f,grime,Surface.Runestone);speck.Path.AddRange([from,to]);Brief(speck,land+.04f*i,.4f);speck.GrowTo=.3f;speck.Lavish=i%2==1;
                Brief(f.Light($"Gone {m}/{i}",to,.7f,light,Surface.Starburst,.9f),land+.04f*i+.36f,.2f,.3f).Lavish=i%2==1;
            }
            Brief(f.Floor($"Sunlit {m}",foot+SZ*.1f,2.3f,gold,Surface.Sundial,.7f),land,.85f,.3f).SpinDegreesPerSecond=40;
            var clean=f.Light($"Cleansed {m}",foot+SZ*1,1.8f,light,Surface.Corona,.55f);Brief(clean,land+.15f,.6f,.6f);clean.Travel=SZ*.5f;clean.Sparks=(light,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+brim;
    }

    // ── Farstrider · Split Shot · drawn bow ──────────────────────────────────
    // A long bow of pale light stands drawn beside the farstrider with
    // three arrows on the one string. The string goes forward, the arrows
    // spread to three foes, and the bow is drawn and loosed a second time.
    float F97HcSplitShot(Casting c)
    {
        Color bow=Rgb(.5f,.9f,.6f),limbc=Rgb(.3f,.55f,.35f),stringc=Rgb(.9f,1,.92f),shaft=Rgb(.55f,.4f,.24f),iron=Rgb(.4f,.42f,.46f),fletch=Rgb(.3f,.8f,.5f),dusk=Rgb(.1f,.3f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.18f,gone=last+.3f;
        c.Beats(formed:born+.3f,act:hit-.4f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        var grip=hand+cam*.4f+SZ*.2f;float[] loose=[last-.22f-fly,last-fly];
        HcCharge(f,c,hand,bow,stringc,loose[0]);
        HcLamp(f.Hub("Bow lamp",grip),c,bow,6,2.8f,.12f,gone);
        // The stave: a grip and two limbs in three lengths each that curve away from the archer.
        var stave=f.Hub("Bow",grip);stave.Sizes.AddRange([(0,.1f),(.26f,1),(gone,1),(gone+.2f,.3f)]);
        Piece Bw(Piece p,float from)=>HcSpan(On(p,stave),from,gone+.2f,.15f);
        Bw(f.Limb("Grip",grip-SZ*.2f,grip+SZ*.2f,.14f,limbc,Surface.Bark),.04f);
        var tipsOf=new Vector3[2];
        for(int k=-1;k<=1;k+=2){
            Vector3[] curve=[grip+SZ*(k*.2f),grip+SZ*(k*.75f)+ahead*.12f,grip+SZ*(k*1.3f)+ahead*.02f,grip+SZ*(k*1.75f)-ahead*.3f];
            for(int i=0;i<3;i++)Bw(f.Limb($"Limb {k}/{i}",curve[i],curve[i+1],.12f-.025f*i,i==1?bow:limbc,Surface.Mint,kind:i==2?Shape.Cone:Shape.Cylinder),.06f+.03f*i);
            tipsOf[(k+1)/2]=curve[3];
            Bw(f.Light($"Limb glow {k}",curve[2],.8f,bow,Surface.Corona,.5f),.14f).Lavish=k>0;
        }
        // The string: two lengths that meet at the nock, which is pulled back and let go twice.
        var rest=grip-ahead*.3f;var drawn=grip-ahead*1.15f;
        var nock=f.Hub("Nock",rest);nock.Path.AddRange([rest,rest,drawn,rest+ahead*.1f,rest,drawn,rest+ahead*.1f,rest]);nock.PathAt.AddRange([0,.26f,loose[0]-.03f,loose[0]+.03f,loose[0]+.08f,loose[1]-.03f,loose[1]+.03f,loose[1]+.1f]);
        for(int k=0;k<2;k++){
            // Each half of the string is a carrier at a limb tip that turns to follow the nock.
            var half=f.Hub($"String {k}",tipsOf[k]);var tipAt=tipsOf[k];var built=(rest-tipAt).Normalized();
            float[] keys=[.26f,loose[0]-.03f,loose[0]+.03f,loose[0]+.08f,loose[1]-.03f,loose[1]+.03f,loose[1]+.1f];
            Vector3 NockAt(float t)=>t<keys[0]?rest:t<keys[1]?rest.Lerp(drawn,(t-keys[0])/(keys[1]-keys[0])):t<keys[2]?drawn.Lerp(rest+ahead*.1f,(t-keys[1])/(keys[2]-keys[1])):t<keys[3]?rest:t<keys[4]?rest.Lerp(drawn,(t-keys[3])/(keys[4]-keys[3])):t<keys[5]?drawn.Lerp(rest+ahead*.1f,(t-keys[4])/(keys[5]-keys[4])):rest;
            half.Animate=(p,t)=>{var to=NockAt(t)-tipAt;float stretch=to.Length()/(rest-tipAt).Length();p.Node.Basis=HcTurnTo(built,to).Scaled(Vector3.One*stretch);};
            HcSpan(On(f.Limb($"String length {k}",tipAt,rest,.03f,stringc,Surface.Mint),half),.2f,gone+.1f,.15f);
        }
        for(int wave=0;wave<2;wave++){
            Brief(f.Light($"Loose {wave}",grip,2.4f,Colors.White.Lerp(bow,.4f),Surface.Starburst,.9f),loose[wave]-.02f,.2f,.3f);
            var twang=f.Add($"Twang {wave}",Shape.Torus,grip,.4f,.4f,stringc,Surface.Plain,Aim(ahead)+new Vector3(90,0,0),.8f);twang.Thickness=.035f;twang.Segments=24;Brief(twang,loose[wave],.3f);twang.GrowTo=3.4f;twang.Travel=ahead*.8f;
            for(int i=0;i<3;i++){
                int m=c.Marks[(i+wave)%c.Marks.Length];var chest=HcChest(c,m)+SZ*(.2f*(i-1));var foot=HcFoot(c,m);
                float go=loose[wave],land=go+fly+.02f*i,formed=wave==0?.2f:loose[0]+.1f,held=land+.4f;
                // On the string while the bow is drawn, then along its own line.
                var nocked=drawn+ahead*.85f+SZ*(.16f*(i-1));var away=(chest-nocked).Normalized();var stuck=chest-away*.5f;
                Vector3 Where(float t){t+=formed;return t<go-.06f?rest+ahead*.85f+SZ*(.16f*(i-1)):t<go?(rest+ahead*.85f+SZ*(.16f*(i-1))).Lerp(nocked,(t-go+.06f)/.06f)-ahead*(.85f*Math.Clamp((t-(go-.3f))/.24f,0,1))*0:t<land?nocked.Lerp(stuck,(t-go)/(land-go)):stuck;}
                var arrow=HcTour(f,$"Arrow {wave}/{i}",Where,formed,held);
                arrow.Animate=(p,t)=>{float u=Math.Clamp((t+formed-go)/.04f,0,1);var size=p.Node.Scale;p.Node.Basis=HcTurnTo(ahead,(ahead*(1-u)+away*u).Normalized());p.Node.Scale=size;};
                arrow.Sizes.AddRange([(0,.2f),(.1f,1.3f),(held-formed-.1f,1.3f),(held-formed,.3f)]);
                var o=Where(0);
                Piece Ar(Piece p)=>HcSpan(On(p,arrow),formed,held,.15f);
                Ar(f.Limb($"Shaft {wave}/{i}",o-ahead*.7f,o+ahead*.3f,.05f,shaft,Surface.Plank));
                Ar(f.Limb($"Head {wave}/{i}",o+ahead*.25f,o+ahead*.6f,.14f,iron,Surface.Runestone,kind:Shape.Cone));
                for(int k=0;k<3;k++){float a=k*MathF.Tau/3;var radial=SZ*MathF.Cos(a)+left*MathF.Sin(a);Ar(f.Ovoid($"Fletching {wave}/{i}/{k}",o-ahead*.6f+radial*.07f,ahead.Cross(radial).Normalized(),.22f,.03f,fletch,Surface.Folio)).Lavish=k==2;}
                var line=f.Streak($"Arrow line {wave}/{i}",nocked,stuck,.18f,stringc,.6f,Surface.Slipstream);Brief(line,go+.03f,.26f,.5f);line.Lavish=i!=1;
                HcWake(f,$"Arrow air {wave}/{i}",u=>nocked.Lerp(stuck,u),go,land-go,3,.5f,stringc,dusk);
                if(wave==1||i==1)HcBurst(c,HcWorld(m),born+land,4,wave==1?14:6);
                Brief(f.Light($"Shot {wave}/{i}",chest,2.2f,Colors.White.Lerp(bow,.35f),Surface.Starburst,.95f),land-.02f,.22f,.3f);
                var jolt=f.Add($"Shot ring {wave}/{i}",Shape.Torus,chest,.3f,.3f,stringc,Surface.Plain,Aim(away)+new Vector3(90,0,0),.85f);jolt.Thickness=.04f;jolt.Segments=20;Brief(jolt,land,.28f);jolt.GrowTo=3;jolt.Lavish=wave==0;
            }
        }
        foreach(int m in c.Marks)Brief(f.Floor($"Shot through {m}",HcFoot(c,m)+SZ*.1f,2.3f,bow,Surface.Fracture,.75f),last,.85f,.3f);
        f.Lasts(last+1.05f);
        return born+loose[0];
    }

    // ── Spellbinder · Spark · sentence of rune stones ────────────────────────
    // Five round stones, each cut with its own rune, leave the binder's
    // hand in a line like a sentence. They strike the target one after
    // another and stay, turning round it in a ring with their runes alight.
    float F98HcRunes(Casting c)
    {
        Color stone=Rgb(.36f,.3f,.5f),rune=Rgb(.8f,.55f,1),pale=Rgb(.95f,.85f,1),deep=Rgb(.16f,.08f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.24f,held=last+.6f;
        c.Beats(formed:born+.3f,act:hit-fly-.1f,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        HcCharge(f,c,hand,rune,pale,last-fly-.12f);
        var course=HcBend(hand,chest,SZ*.5f);
        var lead=f.Hub("Rune lamp",hand);lead.Path.AddRange([hand,hand,chest]);lead.PathAt.AddRange([0,last-fly-.1f,last-.1f]);HcLamp(lead,c,rune,5.5f,3.2f,.1f,held);
        // Each rune: two or three strokes of its own. The strokes are given as pairs of points on the stone's face.
        (float ax,float ay,float bx,float by)[][] strokes=[
            [(0,-.14f,0,.14f),(0,.14f,.1f,.04f),(0,.02f,.1f,-.08f)],
            [(-.1f,-.14f,.1f,.14f),(-.1f,.14f,.1f,-.14f)],
            [(-.08f,-.14f,-.08f,.14f),(-.08f,.14f,.1f,0),(.1f,0,-.08f,-.14f)],
            [(0,-.14f,0,.14f),(-.1f,.06f,0,.14f),(.1f,.06f,0,.14f)],
            [(-.1f,.12f,.1f,.12f),(0,.12f,0,-.14f)]];
        for(int i=0;i<5;i++){
            float size=.4f+.06f*MathF.Abs(MathF.Sin(i*2.1f)),go=last-fly-.1f+.03f*i,land=last-.1f+.03f*i,s0=.05f+.03f*i;int lane=i;
            float a0=i*MathF.Tau/5;
            Vector3 Ring(float t)=>chest+new Vector3(.85f*MathF.Cos(a0+t*4),.85f*MathF.Sin(a0+t*4),.3f*MathF.Sin(a0*2+t*3));
            var slot=hand+left*(.36f*(i-2))+SZ*(.1f*MathF.Sin(i*2f));
            Vector3 Where(float t){t+=s0;return t<go?slot:t<land?slot.Lerp(chest-ahead*.4f,(t-go)/fly)+SZ*(.5f*MathF.Sin((t-go)/fly*MathF.PI)):(chest-ahead*.4f).Lerp(Ring(t-land),Math.Min(1,(t-land)/.1f));}
            var tile=HcTour(f,$"Rune stone {i}",Where,s0,held);
            // Its face is kept to the camera so that the rune can be read.
            tile.Sizes.AddRange([(0,.1f),(.14f,1),(land-s0,1.2f),(land-s0+.06f,1.5f),(land-s0+.14f,1.1f),(held-s0-.1f,1.1f),(held-s0,.3f)]);
            var o=Where(0);
            Piece Tl(Piece p)=>HcSpan(On(p,tile),s0,held,.12f);
            Tl(f.Ovoid($"Stone {i}",o,cam,size,.12f,stone,Surface.Runestone));
            var edge=Tl(f.Add($"Stone edge {i}",Shape.Torus,o,size*.5f,size*.5f,deep,Surface.Runestone,Aim(cam)+new Vector3(90,0,0)));edge.Thickness=.03f;edge.Segments=18;edge.Lavish=i%2==1;
            foreach(var (ax,ay,bx,by) in strokes[i]){
                var cut=Tl(f.Limb($"Rune {i}/{ax}{ay}{bx}",o+cam*.07f+across*(ax*size*2.2f)+SZ*(ay*size*2.2f),o+cam*.07f+across*(bx*size*2.2f)+SZ*(by*size*2.2f),.045f,rune,Surface.Plasma,.95f));
                cut.FlashEvery=0;
            }
            var lit=Tl(f.Light($"Rune light {i}",o+cam*.1f,size*2,rune,Surface.Corona,.5f));if(i==2)lit.Sparks=(pale,36,1.3f,1.1f);lit.Lavish=i%2==1;
            Brief(f.Light($"Spoken {i}",chest-ahead*.4f,1.6f,Colors.White.Lerp(rune,.3f),Surface.Starburst,.9f),land-.02f,.18f,.3f).Lavish=i%2==1;
            if(i%2==0)HcWake(f,$"Rune trail {i}",u=>slot.Lerp(chest-ahead*.4f,u)+SZ*(.5f*MathF.Sin(u*MathF.PI)),go,fly,3,.6f,pale,deep);
        }
        HcBurst(c,HcWorld(m),born+last,5,18);
        Brief(f.Light("Bound",chest,3.1f,Colors.White.Lerp(rune,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var band=f.Add("Binding band",Shape.Torus,chest,.85f,.85f,rune,Surface.Plain,new(8,6,0),.7f);band.Thickness=.025f;band.Segments=30;band.SpinDegreesPerSecond=240;HcGrow(band,last+.05f,.1f,held,.2f);
        for(int i=0;i<3;i++){var fume=f.Light($"Arcane fume {i}",chest+SpScatter(i,.35f),1.3f,i==1?pale:deep,Surface.Smoke,.5f);Brief(fume,last+.06f*i,.75f,.5f);fume.Travel=SZ*.7f;fume.GrowTo=1.8f;fume.Blend=i==1?Blend.Additive:Blend.Alpha;fume.Lavish=i==2;}
        Brief(f.Floor("Written",foot+SZ*.1f,2.4f,rune,Surface.Sundial,.8f),last,.85f,.3f).SpinDegreesPerSecond=-110;
        f.Lasts(last+.95f);
        return born+last-fly-.12f;
    }

    // ── Spellbinder · Nova · split geode ─────────────────────────────────────
    // A rough grey stone the size of a head is lobbed into the middle of
    // the enemy. It splits clean in two where it lands and shows the cyan
    // crystal that lines it, and the crystal lets fly: long needles into
    // every foe and a ring of short ones into the ground.
    float F98HcGeode(Casting c)
    {
        Color rind=Rgb(.4f,.4f,.42f),dark=Rgb(.24f,.24f,.27f),cyan=Rgb(.3f,.92f,1),pale=Rgb(.85f,1,1),deep=Rgb(.06f,.3f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.28f,go=last-.56f,land=go+fly,fire=last-.12f,done=last+.5f;
        c.Beats(formed:born+.3f,act:hit-.26f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        var seat=SZ*.6f;var course=HcLob(hand,seat,1.5f);
        HcCharge(f,c,hand,cyan,pale,go);
        var lead=f.Hub("Geode lamp",hand);lead.Path.AddRange([hand,hand,seat]);lead.PathAt.AddRange([0,go,land]);HcLamp(lead,c,cyan,8,3.4f,land-.05f,done);
        // Two halves that fly as one stone and fall apart to either side on landing, cut faces to the camera.
        for(int k=-1;k<=1;k+=2){
            var apart=seat+across*(k*.75f)-SZ*.2f;
            Vector3 Where(float t)=>t<go-.04f?hand:t<land-.04f?course((t-(go-.04f))/fly):seat.Lerp(apart,Math.Min(1,(t-(land-.04f))/.12f));
            var half=HcTour(f,$"Half {k}",Where,.04f,done+.2f);
            half.Animate=(p,t)=>{float local=t+.04f;var size=p.Node.Scale;p.Node.Basis=local<land?new Basis(left,(local-go)*8):new Basis(cam,-k*.9f*Math.Min(1,(local-land)/.14f));p.Node.Scale=size;};
            half.Sizes.AddRange([(0,.1f),(.22f,1),(land-.04f,1.3f),(done-.04f,1.3f),(done+.16f,.4f)]);
            Piece Hf(Piece p,float from=.04f)=>HcSpan(On(p,half),from,done+.2f,.15f);
            Hf(f.Ovoid($"Rind {k}",hand+across*(k*.2f),across,.95f,.5f,rind,Surface.Masonry));
            for(int i=0;i<3;i++){float a=i*2.1f+k;Hf(f.Ovoid($"Rind lump {k}/{i}",hand+across*(k*.34f)+new Vector3(0,0,.3f*MathF.Sin(a))+cam*(.3f*MathF.Cos(a)),across,.36f,.2f,dark,Surface.Masonry),.06f).Lavish=i==2;}
            // The lining: a face of cyan and seven crystals of unequal length standing out of it.
            Hf(f.Ovoid($"Lining {k}",hand+across*(k*.02f),across,.78f,.1f,cyan,Surface.Plasma,.9f),land);
            for(int i=0;i<7;i++){
                float a=i*MathF.Tau/7,r=i==0?0:.24f;var at=hand+across*(k*.02f)+(SZ*MathF.Cos(a)+cam*MathF.Sin(a))*r;
                Hf(f.Limb($"Lining crystal {k}/{i}",at,at-across*(k*(.2f+.12f*(i%3))),.16f-.02f*(i%3),i%2==0?cyan:pale,Surface.Mint,kind:Shape.FacetedBlade),land+.01f*i).Lavish=i%2==1;
            }
        }
        HcWake(f,"Geode wake",course,go,fly,5,1,pale,deep);
        HcBurst(c,c.Centre+Vector3.Up*.4f,born+land,5,20);
        Brief(f.Light("Split",seat,3.6f,Colors.White.Lerp(cyan,.3f),Surface.Starburst,.9f),land-.02f,.28f,.3f);
        var dent=f.Floor("Dent",SZ*.09f,1.6f,dark,Surface.Fracture,.8f);dent.Blend=Blend.Alpha;HcSpan(dent,land,done+.3f,.3f);
        // The crystal lets fly.
        HcBurst(c,c.Centre+Vector3.Up*.6f,born+fire,7,30);
        Brief(f.Light("Lets fly",seat,4.6f,Colors.White.Lerp(cyan,.3f),Surface.Starburst,.95f),fire-.02f,.3f,.3f);
        var wave=f.Add("Crystal front",Shape.Torus,seat-SZ*.4f,.6f,.6f,pale,Surface.Plain,default,.8f);wave.Thickness=.03f;wave.Segments=40;Brief(wave,fire,.45f);wave.GrowTo=(c.Spread+1.6f)/.6f;
        Brief(f.Floor("Crystal field",SZ*.1f,c.Spread*2+2.4f,cyan,Surface.Fracture,.6f),fire+.04f,.95f,.3f);
        for(int i=0;i<12;i++){
            float a=i*MathF.Tau/12+.2f,far=1.3f+.5f*(i%3);var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var stuck=radial*far+SZ*.2f;
            var needle=f.Limb($"Short needle {i}",seat,seat+(radial+SZ*.3f).Normalized()*(.4f+.1f*(i%2)),.1f,i%2==0?cyan:pale,Surface.Mint,kind:Shape.FacetedBlade);
            needle.Path.AddRange([seat+radial*.3f,stuck,stuck]);needle.PathAt.AddRange([0,.1f+.02f*(i%3),.55f]);needle.Origin=stuck;HcSpan(needle,fire+.006f*i,fire+.6f,.2f);needle.Lavish=i%2==1;
        }
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);
            for(int i=0;i<3;i++){
                var from=seat+SpScatter(i+n,.2f);var way=(chest-from).Normalized();var stuck=chest-way*.45f+SpScatter(i,.14f);
                var needle=f.Limb($"Long needle {m}/{i}",from-way*.5f,from+way*.5f,.13f-.02f*i,i==1?pale:cyan,Surface.Mint,kind:Shape.FacetedBlade);
                needle.Path.AddRange([from+way*.4f,stuck,stuck]);needle.PathAt.AddRange([0,last-fire+.02f*i,last-fire+.5f]);needle.Origin=stuck;HcSpan(needle,fire,last+.5f,.2f);needle.Lavish=i==2;
                var line=f.Streak($"Needle line {m}/{i}",from,stuck,.2f,pale,.55f,Surface.Slipstream);Brief(line,fire+.02f,.28f,.5f);line.Lavish=i!=0;
            }
            HcBurst(c,HcWorld(m),born+last,5,16);
            Brief(f.Light($"Needled {m}",chest,2.6f,Colors.White.Lerp(cyan,.35f),Surface.Starburst,.95f),last-.02f,.24f,.3f);
            for(int i=0;i<2;i++){var chill=f.Light($"Glitter {m}/{i}",chest+SpScatter(i+n,.35f),1.4f,pale,Surface.Smoke,.5f);Brief(chill,last+.06f*i,.75f,.5f);chill.Travel=SZ*.6f;chill.GrowTo=1.8f;chill.Lavish=i==1;}
            Brief(f.Floor($"Crystal ground {m}",foot+SZ*.11f,2.2f,cyan,Surface.Corona,.6f),last,.75f,.4f);
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Spellbreaker · Mana Burn · open gauntlet ─────────────────────────────
    // A great steel gauntlet hangs open before the spellbreaker: a flared
    // cuff, a plated back, four jointed fingers and a thumb, with a blue
    // stone set in its palm. A rope of the target's magic is torn out and
    // drawn into the stone, and the gauntlet closes on it and crushes it
    // in a flash.
    float F99HcManaBurn(Casting c)
    {
        Color steel=Rgb(.5f,.53f,.58f),dark=Rgb(.28f,.3f,.35f),gold=Rgb(.9f,.7f,.3f),mana=Rgb(.4f,.6f,1),pale=Rgb(.85f,.92f,1),burn=Rgb(1,.6f,.3f),deep=Rgb(.08f,.14f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,tear=last-.3f,drawn=last+.3f,crush=last+.42f,gone=last+.8f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        // The palm looks half at the foe and half at the camera.
        var palm=(ahead*.6f+cam*.8f).Normalized();var wide=HcAcross(palm);var up=palm.Cross(wide).Normalized();if(up.Z<0)up=-up;
        var at=hand+SZ*.5f+cam*.4f;
        HcCharge(f,c,hand,mana,pale,tear);
        var glove=f.Hub("Gauntlet",at);
        glove.Sizes.AddRange([(0,.1f),(.28f,1.3f),(crush-.03f,1.3f),(crush+.04f,1.5f),(crush+.14f,1.3f),(gone,1.3f),(gone+.2f,.3f)]);
        HcLamp(glove,c,mana,6.5f,3,.15f,gone);
        Piece Gl(Piece p,float from)=>HcSpan(On(p,glove),from,gone+.2f,.15f);
        Gl(f.Limb("Cuff",at-up*.3f,at-up*1,.8f,steel,Surface.Runestone,kind:Shape.Cone),.04f).Euler+=new Vector3(180,0,0);
        var cuffRim=Gl(f.Add("Cuff rim",Shape.Torus,at-up*1,.4f,.4f,gold,Surface.Bronze,Aim(up)+new Vector3(90,0,0)),.06f);cuffRim.Thickness=.045f;cuffRim.Segments=24;
        Gl(f.Ovoid("Hand plate",at,palm,.8f,.3f,steel,Surface.Runestone),.06f);
        for(int i=0;i<3;i++)Gl(f.Ovoid($"Back plate {i}",at-palm*.14f+up*(.22f-.2f*i),palm,.62f-.06f*i,.1f,dark,Surface.Runestone),.08f+.02f*i).Lavish=i==1;
        var stoneGem=Gl(f.Ovoid("Palm stone",at+palm*.16f,palm,.3f,.14f,mana,Surface.Plasma,.95f),.1f);stoneGem.Sizes.AddRange([(0,1),(last,1),(drawn,1.5f),(crush,1.7f),(crush+.05f,.5f)]);
        var setting=Gl(f.Add("Stone setting",Shape.Torus,at+palm*.16f,.17f,.17f,gold,Surface.Bronze,Aim(palm)+new Vector3(90,0,0)),.1f);setting.Thickness=.03f;setting.Segments=18;
        // Four fingers of two plated lengths and a thumb, open until the crush.
        for(int i=0;i<5;i++){
            bool thumb=i==4;var spread=thumb?wide*-.44f-up*.06f:wide*((i-1.5f)*.2f)+up*.36f;var along=thumb?(wide*-.7f+up*.6f).Normalized():(up+wide*((i-1.5f)*.14f)).Normalized();
            var knuckle=at+spread;
            var digit=On(f.Hub($"Finger {i}",knuckle),glove);digit.Hinge=along.Cross(palm).Normalized();
            digit.Turn.AddRange([(0,-10),(crush-.06f,-14),(crush+.03f,72),(gone,66)]);
            float length=thumb?.3f:.38f-.03f*MathF.Abs(i-1.5f);var mid=knuckle+along*length;
            HcSpan(On(f.Limb($"Finger plate {i}",knuckle,mid,.17f,steel,Surface.Runestone),digit),.1f+.01f*i,gone+.2f,.15f);
            HcSpan(On(f.Ovoid($"Finger joint {i}",mid,SZ,.19f,.19f,gold,Surface.Bronze),digit),.11f+.01f*i,gone+.2f,.15f).Lavish=i%2==1;
            var second=On(f.Hub($"Finger end {i}",mid),digit);second.Hinge=along.Cross(palm).Normalized();second.Turn.AddRange([(0,-6),(crush-.05f,-8),(crush+.04f,70),(gone,64)]);
            HcSpan(On(f.Limb($"Finger tip {i}",mid,mid+along*(length*.9f),.15f,dark,Surface.Runestone,kind:Shape.Cone),second),.12f+.01f*i,gone+.2f,.15f);
        }
        // The rope of magic: fourteen lengths on a twisting road, torn out from the foe and drawn into the stone.
        var into=at+palm*.2f;
        Vector3 Road(float u)=>chest.Lerp(into,u)+(SZ*MathF.Sin(u*MathF.Tau*2)+cam*MathF.Cos(u*MathF.Tau*2))*(.4f*MathF.Sin(u*MathF.PI))+SZ*(.5f*MathF.Sin(u*MathF.PI));
        const int n=14;
        for(int i=0;i<n;i++){
            float u0=i/(float)n,u1=(i+1f)/n;
            var length=f.Limb($"Rope {i}",Road(u0),Road(u1),.16f-.004f*i,i%3==2?pale:mana,Surface.Plasma,.9f);
            HcSpan(length,tear+(last-tear)*u1,last+.05f+(drawn-last-.05f)*u1,.05f);length.FlashEvery=.12f+.02f*(i%3);length.FlashOn=.1f;length.Lavish=i%3==1;
        }
        for(int i=0;i<4;i++){
            var bead=f.Ovoid($"Mana bead {i}",chest,SZ,.26f-.03f*i,.3f,i%2==0?pale:mana,Surface.Plasma,.95f);for(int j=0;j<=12;j++)bead.Path.Add(Road(j/12f));
            bead.Duration=.28f;HcSpan(bead,last+.06f*i,last+.06f*i+.28f,.04f);bead.Lavish=i%2==1;if(i==0)bead.Sparks=(pale,36,1.4f,1.1f);
        }
        HcWake(f,"Torn magic",Road,last,.36f,6,.7f,pale,deep);
        HcBurst(c,HcWorld(m),born+last,5,16);
        Brief(f.Light("Torn out",chest,3.1f,Colors.White.Lerp(mana,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        Brief(f.Floor("Drained",foot+SZ*.1f,2.4f,mana,Surface.Accretion,.75f),last,.9f,.3f).SpinDegreesPerSecond=-200;
        for(int i=0;i<3;i++){var fume=f.Light($"Spent {i}",chest+SpScatter(i,.35f),1.3f,i==1?pale:deep,Surface.Smoke,.5f);Brief(fume,last+.06f*i,.75f,.5f);fume.Travel=SZ*.7f;fume.GrowTo=1.8f;fume.Blend=i==1?Blend.Additive:Blend.Alpha;fume.Lavish=i==2;}
        // The crush.
        HcBurst(c,c.Source+Vector3.Up*1.4f,born+crush,5,18);
        Brief(f.Light("Crushed",into,3.6f,Colors.White.Lerp(burn,.3f),Surface.Starburst,.95f),crush-.02f,.28f,.3f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;var out_=wide*MathF.Cos(a)+up*MathF.Sin(a);
            var jet=f.Limb($"Burnt jet {i}",into+out_*.2f,into+out_*(.9f+.2f*(i%2))+palm*.2f,.14f,i%2==0?burn:pale,Surface.Plasma,.9f,Shape.Cone);Brief(jet,crush,.3f,.3f);jet.Lavish=i%2==1;
        }
        var ringOut=f.Add("Burn ring",Shape.Torus,into,.3f,.3f,burn,Surface.Plain,Aim(palm)+new Vector3(90,0,0),.85f);ringOut.Thickness=.045f;ringOut.Segments=26;Brief(ringOut,crush,.34f);ringOut.GrowTo=3.6f;
        f.Lasts(last+1.05f);
        return born+tear;
    }
}
