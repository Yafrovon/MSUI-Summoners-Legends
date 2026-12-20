using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17. This file: the starter party's. The Murloc
// Tidecaller's bubble, dewdrop, breaker and pearl, and the Dire Wolf's howl with its moon and answering pack.
public partial class Valley
{
    static Sculptor[] HandCasts01Table()=>[
        new("kind:6:0","fish in a bubble",(v,c)=>v.F6HcBubble(c),.05f),
        new("kind:6:1:Mend","cupped dewdrop",(v,c)=>v.F6HcMend(c),0),
        new("kind:6:1:Pulse","arrowhead breaker",(v,c)=>v.F6HcTideRush(c),0),
        new("shelf:hand:kind:6:1:Purify","pearl in spray",(v,c)=>v.F6HcSaltWash(c),0),
        new("kind:4:1:Howl","moonrise and answering pack",(v,c)=>v.F4HcHowl(c),0)];

    // ── Murloc Tidecaller · Spark · fish in a bubble ─────────────────────────
    // Four drops run together at the tidecaller's fingers into one wobbling
    // bubble with a small silver fish turning inside it. It is lobbed, raining
    // drops behind it, and pops on the target: a crown of water stands up round
    // its feet and the fish flops away across the grass.
    float F6HcBubble(Casting c)
    {
        Color water=Rgb(.12f,.68f,.72f),glass=Rgb(.6f,.92f,.95f),scale=Rgb(.6f,.63f,.68f),fin=Rgb(.95f,.55f,.2f),deep=Rgb(.05f,.28f,.34f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.26f,go=last-fly;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=W(Places[m]-c.Centre);
        Vector3 Lob(float u)=>hand.Lerp(chest,u)+SZ*(4*u*(1-u)*1.15f);
        HcCharge(f,c,hand,water,glass,go);
        var bubble=f.Hub("Bubble",hand);
        bubble.Path.Add(hand);bubble.PathAt.Add(0);
        for(int j=0;j<=10;j++){bubble.Path.Add(Lob(j/10f));bubble.PathAt.Add(go+fly*j/10f);}
        bubble.Sizes.AddRange([(0,.2f),(go-.12f,1.45f),(go,1.6f),(go+.07f,1.3f),(go+.14f,1.55f),(go+.2f,1.38f),(last,1.5f)]);
        HcLamp(bubble,c,water,5,3.2f,go-.08f,last);
        Piece B(Piece p)=>SpUntil(On(p,bubble),last,.03f);
        // The skin lets the fish show through. Two hoops and a glint give it a surface.
        var skin=B(f.Ovoid("Skin",hand,SZ,1.15f,1.15f,water,Surface.Plasma,.42f));skin.UvScroll=new(.3f,.2f);skin.Sparks=(glass,36,1.2f,1.1f);
        for(int k=0;k<2;k++){
            var hoop=B(f.Add($"Hoop {k}",Shape.Torus,hand,.56f,.56f,glass,Surface.Mint,new(60*k+15,50*k,0)));
            hoop.Thickness=.035f;hoop.Segments=26;hoop.SpinDegreesPerSecond=k==0?150:-110;
        }
        B(f.Ovoid("Glint",hand+new Vector3(-.2f,.2f,.3f),SZ,.22f,.3f,Rgb(.6f,.6f,.6f),Surface.Ivory));
        B(f.Light("Sheen",hand,1.9f,glass,Surface.Corona,.5f));
        var swim=B(f.Hub("Fish",hand));
        swim.Animate=(p,t)=>p.Node.Basis=new Basis(SZ,t*7);
        On(SpUntil(f.Ovoid("Fish body",hand+left*.28f,ahead,.2f,.5f,scale,Surface.Ivory),last,.03f),swim);
        On(SpUntil(f.Limb("Fish tail",hand+left*.28f-ahead*.2f,hand+left*.28f-ahead*.46f,.3f,fin,Surface.Folio,kind:Shape.Cone),last,.03f),swim).Euler+=new Vector3(180,0,0);
        On(SpUntil(f.Limb("Fish fin",hand+left*.28f+SZ*.06f,hand+left*.28f+SZ*.24f-ahead*.08f,.14f,fin,Surface.Folio,kind:Shape.Cone),last,.03f),swim);
        // The four drops that make it.
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.6f;var from=new Vector3(MathF.Cos(a),MathF.Sin(a),.4f*MathF.Sin(a*2));
            var drop=f.Ovoid($"Drop in {i}",hand,from,.26f,.42f,glass,Surface.Mint);
            Sculpt.Arrive(drop,from*1.9f,.03f+.04f*i,.14f);SpUntil(drop,.2f+.04f*i,.04f);
        }
        // What it rains on the way, and the spray it leaves.
        HcWake(f,"Spray",Lob,go,fly,6,.9f,glass,deep);
        for(int i=0;i<5;i++){
            float u=.15f+.16f*i;var at=Lob(u);var land=(at with{Z=.03f})+left*((i%2*2-1)*.3f);
            var drip=f.Ovoid($"Drip {i}",at,SZ,.14f,.26f,water,Surface.Mint);
            drip.Path.AddRange([at,land]);drip.StartAt=go+fly*u;drip.Duration=.2f;SpUntil(drip,go+fly*u+.2f,.03f);drip.Lavish=i%2==1;
            Brief(f.Floor($"Plip {i}",land with{Z=.1f},.5f,glass,Surface.Wave,.8f),go+fly*u+.2f,.4f,.4f).GrowTo=2.6f;
        }
        // The pop.
        HcBurst(c,Places[m]+Vector3.Up*(SpEyes(m)*.62f),born+last,5,22);
        Brief(f.Light("Pop",chest,3,Colors.White.Lerp(glass,.4f),Surface.Starburst,.95f),last-.02f,.24f,.3f);
        var burst=f.Add("Pop ring",Shape.Torus,chest,.6f,.6f,glass,Surface.Plain,default,.85f);burst.Thickness=.06f;burst.Segments=28;burst.Facing=Facing.FaceCamera;Brief(burst,last,.32f);burst.GrowTo=3.4f;
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;
            var bead=f.Ovoid($"Bead {i}",chest,SZ,.2f,.3f,i%2==0?water:glass,Surface.Mint);
            Arc(bead,chest,foot+new Vector3(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.05f),.8f,6);Brief(bead,last,.42f);bead.Lavish=i%2==1;
            // The crown: a ring of spouts that stand up from the ground and drop.
            var root=foot+new Vector3(.75f*MathF.Cos(a),.75f*MathF.Sin(a),0);
            var spout=f.Limb($"Crown {i}",root,root+SZ*(.8f+.25f*(i%2))+new Vector3(.25f*MathF.Cos(a),.25f*MathF.Sin(a),0),.3f,i%2==0?glass:water,Surface.Mint,kind:Shape.Cone);
            HcGrow(spout,last+.02f+.012f*i,.1f,last+.45f,.14f,.05f);spout.Lavish=i%2==1;
        }
        Brief(f.Floor("Puddle",foot+SZ*.1f,2.4f,water,Surface.Accretion,.8f),last,.85f,.3f).SpinDegreesPerSecond=60;
        Brief(f.Floor("Wet",foot+SZ*.08f,3,deep,Surface.Veil,.55f),last,.85f,.4f).Blend=Blend.Alpha;
        // The fish is left on the grass and flops off toward the caster's side.
        var flop=f.Hub("Flop",chest);
        var out_=foot-ahead*1.3f+left*.8f+SZ*.12f;
        flop.StartAt=last;Arc(flop,chest,out_,.9f,8);flop.Path.Add(out_+left*.5f+SZ*.3f);flop.Path.Add(out_+left*1f);flop.Origin=chest;flop.Duration=.75f;
        flop.Animate=(p,t)=>p.Node.Basis=new Basis(ahead,t*11);
        On(SpUntil(f.Ovoid("Flop body",chest,left,.2f,.5f,scale,Surface.Ivory),last+.8f,.15f),flop).StartAt=last;
        On(SpUntil(f.Limb("Flop tail",chest-left*.2f,chest-left*.46f,.3f,fin,Surface.Folio,kind:Shape.Cone),last+.8f,.15f),flop).StartAt=last;
        f.Lasts(last+.95f);
        return born+.24f;
    }

    // ── Murloc Tidecaller · Mend · cupped dewdrop ────────────────────────────
    // Two webbed fins come up cupped round one great green dewdrop. They open,
    // the drop breaks into one for each ally, and each smaller drop lobs over,
    // lands on its head and runs down it in rings.
    float F6HcMend(Casting c)
    {
        Color dew=Rgb(.35f,.9f,.6f),pale=Rgb(.75f,1,.85f),web=Rgb(.15f,.55f,.7f),ray=Rgb(.08f,.32f,.45f),gold=Rgb(1,.9f,.5f),deep=Rgb(.05f,.3f,.25f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,part=last-.36f;
        c.Beats(formed:born+.32f,act:hit-.36f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var hold=hand+SZ*.35f;
        HcCharge(f,c,hand,dew,pale,part);
        // Each fin: three rays and the web between them, hinged at the wrist. They close on the drop, then open.
        for(int k=-1;k<=1;k+=2){
            var wrist=hand+left*(k*1f)-SZ*.4f;
            var cup=f.Hub($"Fin {k}",wrist);
            cup.Hinge=ahead;cup.Turn.AddRange([(0,k*55),(.3f,k*8),(part-.06f,k*8),(part+.1f,k*70),(last,k*60)]);
            Piece C(Piece p){On(p,cup);p.FadeIn=.1f;return SpUntil(p,last+.3f,.2f);}
            for(int i=-1;i<=1;i++)C(f.Limb($"Ray {k}/{i}",wrist,wrist+SZ*1.6f+ahead*(i*.62f)-left*(k*.18f),.14f,ray,Surface.Runestone)).StartAt=.04f*(i+1);
            C(f.Ovoid($"Web {k}",wrist+SZ*.9f-left*(k*.09f),left,1.7f,.14f,web,Surface.Mint));
            C(f.Ovoid($"Wrist {k}",wrist,SZ,.42f,.5f,ray,Surface.Runestone));
        }
        // The great drop: a round belly with a point, a glint and a light inside. It swells, then gives itself away.
        var drop=f.Hub("Dew",hold);
        drop.Sizes.AddRange([(0,.1f),(.3f,1.3f),(part-.1f,1.45f),(part,1.55f),(part+.14f,.2f)]);
        HcLamp(drop,c,dew,5.5f,3,.15f,part+.1f);
        Piece Dw(Piece p)=>SpUntil(On(p,drop),part+.14f,.04f);
        var belly=Dw(f.Ovoid("Belly",hold,SZ,.95f,1,dew,Surface.Mint));belly.Sparks=(pale,36,1,1.1f);
        Dw(f.Limb("Tip",hold+SZ*.38f,hold+SZ*.95f,.5f,dew,Surface.Mint,kind:Shape.Cone));
        Dw(f.Ovoid("Glint",hold+new Vector3(-.18f,.2f,.2f),SZ,.2f,.3f,Rgb(.6f,.6f,.6f),Surface.Ivory));
        Dw(f.Light("Inner",hold,1.7f,gold,Surface.Corona,.6f));
        Brief(f.Light("Parting",hold,3,Colors.White.Lerp(dew,.4f),Surface.Starburst,.85f),part-.02f,.26f,.3f);
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);
            var foot=W(Places[m]-c.Centre);var crown=foot+SZ*(SpEyes(m)+.35f);
            float fly=.3f,go=last-fly+.03f*n-.03f*(c.Marks.Length-1),land=go+fly;
            Vector3 Lob(float u)=>hold.Lerp(crown,u)+SZ*(4*u*(1-u)*1.3f);
            var bead=f.Hub($"Bead {m}",hold);
            bead.StartAt=part;bead.Path.Add(hold);bead.PathAt.Add(0);
            for(int j=0;j<=10;j++){bead.Path.Add(Lob(j/10f));bead.PathAt.Add(go-part+fly*j/10f);}
            HcLamp(bead,c,dew,3.6f,1.8f,.02f,land-part);
            Piece Bd(Piece p){On(p,bead);p.StartAt=part;return SpUntil(p,land,.03f);}
            Bd(f.Ovoid($"Bead belly {m}",hold,SZ,.62f,.66f,dew,Surface.Mint));
            Bd(f.Limb($"Bead tip {m}",hold+SZ*.24f,hold+SZ*.68f,.36f,pale,Surface.Mint,kind:Shape.Cone));
            Bd(f.Light($"Bead light {m}",hold,1.1f,gold,Surface.Corona,.6f));
            HcWake(f,$"Bead wake {m}",Lob,go,fly,4,.6f,pale,deep);
            // It breaks on the head and runs down the body in three rings.
            HcBurst(c,Places[m]+Vector3.Up*(SpEyes(m)+.3f),born+land,2,0);
            Brief(f.Light($"Break {m}",crown,2,Colors.White.Lerp(dew,.4f),Surface.Starburst,.85f),land-.02f,.24f,.3f);
            for(int i=0;i<3;i++){
                var run=f.Add($"Run {m}/{i}",Shape.Torus,crown-SZ*.2f,.42f+.06f*i,.42f,i==1?pale:dew,Surface.Mint);
                run.Thickness=.1f;run.Segments=22;Brief(run,land+.07f*i,.5f);run.Travel=-SZ*(SpEyes(m)+.1f);run.Lavish=i==2;
            }
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+n;
                var fleck=f.Ovoid($"Fleck {m}/{i}",crown,SZ,.12f,.2f,i%2==0?dew:pale,Surface.Mint);
                Arc(fleck,crown,foot+new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),.05f),.5f,6);Brief(fleck,land,.4f);fleck.Lavish=i%2==1;
            }
            Brief(f.Floor($"Pool {m}",foot+SZ*.1f,2.1f,dew,Surface.Accretion,.75f),land+.15f,.75f,.3f).SpinDegreesPerSecond=50;
            var mend=f.Light($"Mended {m}",foot+SZ*1,1.8f,gold,Surface.Corona,.6f);Brief(mend,land+.1f,.7f,.6f);mend.Travel=SZ*.6f;mend.Sparks=(pale,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+.3f;
    }

    // ── Murloc Tidecaller · Tide Rush · arrowhead breaker ────────────────────
    // A breaker rears up behind the party with a point of foam at its middle
    // like an arrowhead. It rolls forward through them, curling, and each ally
    // is picked up on it as it passes.
    float F6HcTideRush(Casting c)
    {
        Color sea=Rgb(.1f,.6f,.7f),foam=Rgb(.6f,.62f,.62f),deep=Rgb(.04f,.24f,.4f),lit=Rgb(.55f,.92f,.96f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,go=last-.42f,done=last+.2f;
        c.Beats(formed:born+.32f,act:hit-.42f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var dir=W(c.Facing.Normalized());var side=new Vector3(-dir.Y,dir.X,0);
        float reach=c.Spread+1.8f;
        var start=-dir*reach;var end=dir*(c.Spread+1.6f);
        HcCharge(f,c,hand,sea,lit,go);
        var wave=f.Hub("Breaker",start);
        wave.Path.AddRange([start,start,end]);wave.PathAt.AddRange([0,go,done]);
        wave.Sizes.AddRange([(0,.1f),(.3f,.55f),(go,1),(last,1.1f),(done,.35f)]);
        HcLamp(wave,c,sea,7,3.4f,.2f,done);
        Piece Wv(Piece p)=>SpUntil(On(p,wave),done,.18f);
        // One chevron with its point forward, in two wings. Only the swell at the bottom is solid. The face and
        // the crest over it are glass that light passes through and that runs along its length, so the wave is
        // water and not clay; white lace lies along its back, the crest glints, and the foam is small and broken.
        // (Before this: a comb of cones read as a scaled back, a row of balls as a caterpillar, a tall roll hid
        // the party, and three opaque rolls with foam the size of fists read as modelling clay.)
        for(int k=-1;k<=1;k+=2){
            var axis=(side*k-dir*.5f).Normalized();var mid=start+side*(k*1.9f)-dir*.9f;
            Wv(f.Ovoid($"Swell {k}",mid-dir*.55f-SZ*.1f,axis,1.3f,4.8f,deep,Surface.Mint));
            var face=Wv(f.Ovoid($"Face {k}",mid+SZ*.4f,axis,1.25f,4.7f,sea,Surface.Plasma,.6f));face.StartAt=.04f;face.UvScroll=new(.7f,.15f);face.Blend=Blend.Alpha;
            var crest=Wv(f.Ovoid($"Crest {k}",mid+dir*.35f+SZ*.85f,axis,.8f,4.5f,lit,Surface.Plasma,.55f));crest.StartAt=.08f;crest.UvScroll=new(1.1f,.2f);
            var skin=Wv(f.Ovoid($"Skin {k}",mid-dir*.1f+SZ*.4f,axis,1.9f,5,lit,Surface.Plasma,.25f));skin.UvScroll=new(.4f,0);
            // Lace: four thin white lines along the back, of unequal length, that slide with the water.
            for(int i=0;i<4;i++){
                float along=-1.6f+1.1f*i+.3f*MathF.Sin(i*2.1f+k),span=.8f+.5f*MathF.Abs(MathF.Sin(i*1.7f));
                var from=mid-dir*(.5f-.2f*i)+axis*along+SZ*(.62f+.12f*i);
                var lace=Wv(f.Limb($"Lace {k}/{i}",from,from+axis*span+SZ*.04f,.05f,foam,Surface.Ivory));lace.Travel=axis*.9f;lace.Lavish=i%2==1;
            }
            var lip=Wv(f.Hub($"Lip {k}",mid+dir*.35f+SZ*.85f));
            lip.Hinge=axis*k;lip.Turn.AddRange([(0,-30),(go,-15),(last,25),(done,55)]);
            On(SpUntil(f.Ovoid($"Curl {k}",mid+dir*.5f+SZ*1.15f,axis,.26f,4.1f,foam,Surface.Ivory),done,.18f),lip);
            var edge=On(SpUntil(f.Ovoid($"Curl light {k}",mid+dir*.55f+SZ*1.2f,axis,.5f,4.3f,lit,Surface.Plasma,.5f),done,.18f),lip);edge.UvScroll=new(1.5f,0);
            // Foam broken small: thirteen clumps of unequal size off the line.
            for(int i=0;i<13;i++){
                float along=(i-6)*.34f+.16f*MathF.Sin(i*2.3f),big=.12f+.16f*MathF.Abs(MathF.Sin(i*1.9f+k));
                var froth=On(SpUntil(f.Ovoid($"Froth {k}/{i}",mid+axis*along+dir*(.4f+.28f*MathF.Sin(i*3.1f))+SZ*(1.2f+.14f*MathF.Cos(i*2.7f)),SZ,big,big*.8f,foam,Surface.Ivory),done,.18f),lip);
                froth.Lavish=i%3!=0;
            }
            // Glints on the crest, and spray thrown up off it all the way along.
            for(int i=0;i<3;i++){
                var glint=On(SpUntil(f.Light($"Glint {k}/{i}",mid+axis*(-1.4f+1.4f*i)+dir*.4f+SZ*1.25f,.7f,Colors.White.Lerp(lit,.3f),Surface.Starburst,.9f),done,.18f),lip);
                glint.StartAt=go;glint.FlashEvery=.17f+.05f*i;glint.FlashOn=.07f;glint.Lavish=i==1;
                var mister=On(SpUntil(f.Light($"Spindrift {k}/{i}",mid+axis*(-1.5f+1.5f*i)+dir*.3f+SZ*1.3f,1.1f,lit,Surface.Smoke,.4f),done,.18f),lip);
                mister.StartAt=go-.05f;mister.Sparks=(Colors.White.Lerp(lit,.4f),36,1.6f,1.1f);mister.Lavish=i!=1;
            }
            // Spray torn off the top and left behind.
            for(int i=0;i<4;i++){
                var fleck=f.Ovoid($"Spray {k}/{i}",start,SZ,.16f,.26f,lit,Surface.Mint);
                float u=.2f+.2f*i;var at=start.Lerp(end,u)+side*(k*(1+.5f*i))+SZ*1.2f;
                Arc(fleck,at,at-dir*1.2f+SZ*-1.1f,.9f,6);Brief(fleck,go+(done-go)*u,.45f);fleck.Lavish=i%2==1;
            }
            // The wake each wing tip draws on the grass.
            var line=f.Streak($"Wake line {k}",start+side*(k*3.6f)-dir*1.8f+SZ*.12f,end+side*(k*3.6f)-dir*1.8f+SZ*.12f,.6f,foam,.5f,Surface.Slipstream);
            Brief(line,go+.05f,done-go+.5f,.6f);
        }
        // The arrowhead: a slim nose of clear water where the wings meet with a line of foam along its top, and a
        // shorter one each side.
        for(int i=-1;i<=1;i++){
            var at=start+dir*(.5f-.7f*Math.Abs(i))+side*(i*.75f)+SZ*(.7f-.2f*Math.Abs(i));var way=(dir+side*(i*.25f)).Normalized();
            var point=Wv(f.Ovoid($"Point {i}",at,way,.6f-.2f*Math.Abs(i),2.8f-.9f*Math.Abs(i),lit,Surface.Plasma,.6f));point.UvScroll=new(0,1.2f);
            Wv(f.Ovoid($"Point foam {i}",at+SZ*(.26f-.08f*Math.Abs(i))+way*.2f,way,.2f,1.8f-.6f*Math.Abs(i),foam,Surface.Ivory)).Lavish=i!=0;
            if(i==0)point.Sparks=(lit,36,1.4f,1.1f);
        }
        Wv(f.Light("Glare",start+dir*.6f+SZ*1.1f,3.4f,lit,Surface.Corona,.45f));
        HcWake(f,"Wash",u=>start.Lerp(end,u)+SZ*.5f,go,done-go,8,1.5f,lit,deep);
        // What it leaves on the grass.
        for(int i=0;i<6;i++){
            float u=(i+.5f)/6;
            var wet=f.Floor($"Wet {i}",start.Lerp(end,u)+SZ*.09f,3.2f,i%2==0?sea:deep,Surface.Accretion,.6f);
            Brief(wet,go+(done-go)*u,.8f,.5f);wet.SpinDegreesPerSecond=40*(i%2*2-1);wet.Lavish=i%2==1;
        }
        foreach(int m in c.Marks){
            var foot=W(Places[m]-c.Centre);
            // Each ally is lifted when the breaker reaches it.
            float u=Math.Clamp((foot.Dot(dir)+reach)/(reach+c.Spread+1.6f),0,1),at=go+(done-go)*u;
            HcBurst(c,Places[m]+Vector3.Up*.6f,born+at,2,0);
            var surge=f.Streak($"Surge {m}",foot+SZ*.2f,foot+SZ*2.3f,.8f,lit,.65f,Surface.Slipstream);Brief(surge,at,.45f,.5f);
            Brief(f.Floor($"Lifted {m}",foot+SZ*.11f,2.3f,sea,Surface.Wave,.85f),at,.5f,.4f).GrowTo=1.5f;
            for(int i=-1;i<=1;i+=2){
                var bow=f.Limb($"Bow wave {m}/{i}",foot+side*(i*.5f)+SZ*.15f-dir*.3f,foot+dir*.9f+SZ*.3f,.3f,foam,Surface.Ivory,kind:Shape.Cone);
                Brief(Sprout(bow,at,.1f),at,.5f,.2f).Lavish=i>0;
            }
            for(int i=0;i<3;i++){var spray=f.Ovoid($"Spray {m}/{i}",foot+SZ*.6f,SZ,.14f,.24f,lit,Surface.Mint);Arc(spray,foot+SZ*.6f,foot+dir*(.8f+.3f*i)+side*(.4f*(i-1)),.9f,6);Brief(spray,at+.03f*i,.4f);spray.Lavish=i!=1;}
        }
        f.Lasts(last+1.05f);
        return born+.3f;
    }

    // ── Murloc Tidecaller · Salt Wash · pearl in spray ───────────────────────
    // A scallop opens at the tidecaller's hands and a great pearl rises out of
    // it on a column of spray. Jets of drops leap from the pearl to each ally
    // and scrub it, and crusts of salt fall away from them.
    float F6HcSaltWash(Casting c)
    {
        Color pearl=Rgb(.6f,.58f,.55f),nacre=Rgb(.9f,.6f,.78f),spray=Rgb(.45f,.88f,.94f),shell=Rgb(.8f,.5f,.42f),salt=Rgb(.6f,.6f,.58f),deep=Rgb(.06f,.28f,.38f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,rise=.42f,jet=last-.28f;
        c.Beats(formed:born+.34f,act:hit-.28f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var top=hand+SZ*1.5f;
        HcCharge(f,c,hand,spray,Rgb(.8f,.98f,1),jet);
        // The scallop: two ribbed valves hinged at the back that fall open.
        for(int k=-1;k<=1;k+=2){
            var valve=f.Hub($"Valve {k}",hand-ahead*.4f);
            valve.Hinge=left;valve.Turn.AddRange([(0,k*8),(.15f,k*8),(.4f,k*62),(last+.2f,k*58)]);
            Piece V(Piece p){On(p,valve);p.FadeIn=.1f;return SpUntil(p,last+.35f,.2f);}
            V(f.Ovoid($"Shell {k}",hand+SZ*(k*.08f),SZ,1.3f,.24f,shell,Surface.Mint));
            for(int i=-2;i<=2;i++)V(f.Limb($"Rib {k}/{i}",hand-ahead*.45f+SZ*(k*.14f),hand+ahead*.55f+left*(i*.24f)+SZ*(k*.14f),.06f,shell*.75f,Surface.Ivory)).Lavish=i%2!=0;
        }
        // The pearl, its sheen and a ring of nacre round it.
        var orb=f.Hub("Pearl",hand);
        orb.Path.AddRange([hand,hand,top,top+SZ*.12f,top]);orb.PathAt.AddRange([0,.16f,rise,jet,last+.3f]);
        HcLamp(orb,c,spray,6.5f,3.2f,.2f,last+.3f);
        Piece P(Piece p){On(p,orb);p.StartAt=Math.Max(p.StartAt,.14f);return SpUntil(p,last+.4f,.2f);}
        P(f.Ovoid("Pearl body",hand,SZ,.9f,.9f,pearl,Surface.Ivory));
        var sheen=P(f.Ovoid("Sheen",hand+new Vector3(-.12f,.12f,.14f),SZ,.7f,.72f,nacre,Surface.Plasma,.4f));sheen.UvScroll=new(.2f,.3f);
        P(f.Ovoid("Glint",hand+new Vector3(-.22f,.24f,.28f),SZ,.2f,.28f,Rgb(.6f,.6f,.6f),Surface.Ivory));
        var band=P(f.Add("Nacre ring",Shape.Torus,hand,.62f,.62f,nacre,Surface.Bronze,new(25,0,15)));band.Thickness=.05f;band.Segments=26;band.SpinDegreesPerSecond=160;
        var halo=P(f.Light("Pearl light",hand,2.3f,spray,Surface.Corona,.5f));halo.Sparks=(Rgb(.85f,.98f,1),36,1.2f,1.1f);
        // The column that lifts it.
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5;var off=new Vector3(.22f*MathF.Cos(a),.22f*MathF.Sin(a),0);
            var column=f.Streak($"Column {i}",hand+off,top+off*.4f-SZ*.3f,.3f,i%2==0?spray:Rgb(.8f,.98f,1),.7f,Surface.Slipstream);
            column.StartAt=.16f+.03f*i;column.FadeIn=.1f;SpUntil(column,last+.25f,.2f);column.Lavish=i%2==1;
        }
        HcWake(f,"Mist",u=>hand.Lerp(top,u),.16f,rise-.16f,5,1,Rgb(.8f,.98f,1),deep);
        Brief(f.Light("Leap",top,3.2f,Colors.White.Lerp(spray,.4f),Surface.Starburst,.85f),jet-.02f,.26f,.3f);
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);
            var foot=W(Places[m]-c.Centre);var chest=HcChest(c,m);
            float fly=.24f,go=last-fly;
            Vector3 Jet(float u)=>top.Lerp(chest,u)+SZ*(4*u*(1-u)*.9f);
            // Five drops one behind another along the same arc.
            for(int i=0;i<5;i++){
                var bead=f.Ovoid($"Jet {m}/{i}",top,chest-top,.2f+.03f*(4-i),.36f,i%2==0?spray:Rgb(.8f,.98f,1),Surface.Mint);
                for(int j=0;j<=8;j++)bead.Path.Add(Jet(j/8f));
                bead.StartAt=go-.05f+.035f*i;bead.Duration=fly;SpUntil(bead,go-.05f+.035f*i+fly,.03f);bead.Lavish=i%2==1;
            }
            HcWake(f,$"Jet mist {m}",Jet,go-.05f,fly+.1f,4,.7f,Rgb(.8f,.98f,1),deep);
            HcBurst(c,Places[m]+Vector3.Up*(SpEyes(m)*.62f),born+last,2,0);
            Brief(f.Light($"Scrub {m}",chest,2.2f,Colors.White.Lerp(spray,.4f),Surface.Starburst,.85f),last-.02f,.24f,.3f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+n;var root=foot+new Vector3(.55f*MathF.Cos(a),.55f*MathF.Sin(a),SpEyes(m)+.3f);
                var sheet=f.Streak($"Sheet {m}/{i}",root,root-SZ*(SpEyes(m)+.1f),.34f,i%2==0?spray:Rgb(.8f,.98f,1),.6f,Surface.Slipstream);Brief(sheet,last+.02f*i,.5f,.5f);sheet.Lavish=i%2==1;
            }
            // Crusts of salt break off the ally and fall, and it is left clean and bright.
            for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+n;
                var crust=f.Limb($"Crust {m}/{i}",chest+new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.3f*MathF.Sin(a*2)),chest+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.3f*MathF.Sin(a*2)+.3f),.36f,salt,Surface.Masonry,kind:Shape.Cone);
                Arc(crust,crust.Origin,foot+new Vector3(.9f*MathF.Cos(a),.9f*MathF.Sin(a),.04f),.3f,6);
                crust.StartAt=last+.02f+.02f*i;crust.Duration=.34f;crust.SwingDegrees=200;SpUntil(crust,last+.75f,.2f);crust.Lavish=i%2==1;
            }
            for(int i=0;i<2;i++)Brief(f.Light($"Clean {m}/{i}",chest+new Vector3(.3f*(i*2-1),0,.5f*i),.7f,Rgb(.9f,1,1),Surface.Starburst,.9f),last+.2f+.14f*i,.3f,.4f).Lavish=i==1;
            var rinse=f.Add($"Rinse {m}",Shape.Torus,foot+SZ*(SpEyes(m)+.2f),.68f,.68f,spray,Surface.Mint);rinse.Thickness=.14f;rinse.Segments=22;Brief(rinse,last,.5f);rinse.Travel=-SZ*(SpEyes(m)+.1f);
            Brief(f.Floor($"Runoff {m}",foot+SZ*.1f,2.2f,spray,Surface.Accretion,.75f),last+.1f,.8f,.3f).SpinDegreesPerSecond=-50;
        }
        f.Lasts(last+1.05f);
        return born+.3f;
    }

    // ── Dire Wolf · Howl · moonrise and answering pack ───────────────────────
    // A full moon comes up behind the wolf and it howls three times. Two
    // spirit wolves rise beside it, throw their heads back and answer, and the
    // moonlight comes down on every ally.
    float F4HcHowl(Casting c)
    {
        Color moon=Rgb(.6f,.6f,.55f),crater=Rgb(.42f,.43f,.47f),sky=Rgb(.4f,.55f,.98f),breath=Rgb(.78f,.88f,1),ghost=Rgb(.45f,.72f,1),eye=Rgb(1,.85f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born;
        c.Beats(formed:born+.34f,act:hit-.46f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var mouth=SpMouth(c);var self=W(c.Source-c.Centre);
        float[] beats=[last-.46f,last-.23f,last];
        // The moon: a pale globe with four craters, risen behind the wolf, and the light it sheds.
        var low=self-ahead*.9f+SZ*-1.4f;var high=self-ahead*.9f+SZ*4.1f;
        var disc=f.Hub("Moon",high);
        disc.Path.AddRange([low,high,high,high+SZ*.4f]);disc.PathAt.AddRange([0,.4f,last+.5f,last+.9f]);
        HcLamp(disc,c,sky,10,2.8f,.25f,last+.7f);
        Piece M(Piece p){On(p,disc);p.FadeIn=.15f;return SpUntil(p,last+.85f,.25f);}
        M(f.Ovoid("Globe",high,SZ,2,2,moon,Surface.Ivory)).Segments=28;
        for(int i=0;i<4;i++){
            float a=2.2f+i*.75f,b=.35f*(i-1.5f);
            var at=high+(ahead*MathF.Cos(a)*MathF.Cos(b)+left*MathF.Sin(a)*MathF.Cos(b)+SZ*MathF.Sin(b))*.92f;
            M(f.Ovoid($"Crater {i}",at,at-high,.85f-.14f*i,.3f,crater*.7f,Surface.Runestone)).Lavish=i>1;
        }
        M(f.Light("Moon halo",high,4,sky,Surface.Corona,.5f));
        M(f.Light("Moon face",high,2.5f,breath,Surface.Sundial,.3f));
        // The howl itself: three hoops of cold breath that leave the muzzle and widen as they climb.
        var up=(ahead*.5f+SZ).Normalized();
        for(int i=0;i<3;i++){
            var hoop=f.Add($"Howl {i}",Shape.Torus,mouth,.34f,.34f,i==2?breath:sky,Surface.Plain,Aim(up)+new Vector3(90,0,0),.85f);
            hoop.Thickness=.09f;hoop.Segments=26;Brief(hoop,beats[i],.55f);hoop.GrowTo=6+i;hoop.Travel=up*(2.2f+.5f*i);
            for(int k=0;k<3;k++){
                var fog=f.Light($"Breath {i}/{k}",mouth+up*(.2f*k),.9f+.3f*k,breath,Surface.Smoke,.5f);
                Brief(fog,beats[i]+.04f*k,.7f,.5f);fog.Travel=up*(1.2f+.4f*k)+left*(.3f*(k-1));fog.GrowTo=2;fog.Lavish=k==1;
            }
            var wash=f.Floor($"Carry {i}",self+SZ*.1f,2.4f,i==2?breath:sky,Surface.Wave,.7f);Brief(wash,beats[i]+.03f,.55f,.3f);wash.GrowTo=4+i;wash.Lavish=i<2;
        }
        var lung=f.Hub("Throat lamp",mouth);HcLamp(lung,c,breath,4,2,beats[0]-.05f,last+.3f);
        // The pack: two spirit wolves' heads on their necks, one each side, built of four parts and a jaw.
        for(int k=-1;k<=1;k+=2){
            float come=beats[k<0?0:1]-.12f,call=beats[k<0?1:2];
            var root=self+left*(k*1.9f)-ahead*.5f;var neckTop=root+SZ*1.5f+ahead*.25f;
            var rear=f.Hub($"Spirit {k}",neckTop);
            rear.StartAt=come;rear.Hinge=left;rear.Turn.AddRange([(0,18),(call-come-.12f,14),(call-come,-50),(last+.5f-come,-42)]);
            Piece S(Piece p){p.StartAt=come;p.FadeIn=.14f;return SpUntil(p,last+.7f,.3f);}
            HcSprout(S(f.Limb($"Spirit neck {k}",root,neckTop,.7f,ghost,Surface.Plasma,.5f,Shape.Cone)),come,.18f).Euler+=new Vector3(180,0,0);
            var skull=neckTop+ahead*.2f+SZ*.3f;
            On(S(f.Ovoid($"Spirit skull {k}",skull,ahead,.85f,1,ghost,Surface.Plasma,.7f)),rear);
            On(S(f.Ovoid($"Spirit snout {k}",skull+ahead*.65f-SZ*.05f,ahead,.44f,.85f,breath,Surface.Plasma,.7f)),rear);
            for(int e=-1;e<=1;e+=2){
                On(S(f.Limb($"Spirit ear {k}/{e}",skull+left*(e*.3f)+SZ*.3f,skull+left*(e*.42f)+SZ*.85f-ahead*.15f,.3f,ghost,Surface.Plasma,.7f,Shape.Cone)),rear);
                On(S(f.Light($"Spirit eye {k}/{e}",skull+ahead*.34f+left*(e*.22f)+SZ*.12f,.3f,eye,Surface.Corona,.95f)),rear);
            }
            var jaw=On(f.Hub($"Spirit jaw {k}",skull+ahead*.3f-SZ*.18f),rear);
            jaw.StartAt=come;jaw.Hinge=left;jaw.Turn.AddRange([(0,0),(call-come-.1f,0),(call-come,34),(last+.5f-come,26)]);
            On(S(f.Ovoid($"Spirit chin {k}",skull+ahead*.62f-SZ*.26f,ahead,.3f,.7f,ghost,Surface.Plasma,.6f)),jaw);
            var answer=f.Add($"Answer {k}",Shape.Torus,skull+ahead*.9f+SZ*.5f,.3f,.3f,ghost,Surface.Plain,Aim(up)+new Vector3(90,0,0),.8f);
            answer.Thickness=.08f;answer.Segments=24;Brief(answer,call,.55f);answer.GrowTo=5.5f;answer.Travel=up*2.4f;
            Brief(f.Floor($"Spirit ground {k}",root+SZ*.1f,2,ghost,Surface.Corona,.5f),come,last+.6f-come,.3f);
            for(int i=0;i<3;i++){var mist=f.Light($"Spirit mist {k}/{i}",root+SZ*(.3f+.4f*i),1.2f,ghost,Surface.Smoke,.45f);Brief(mist,come+.05f*i,.9f,.5f);mist.Travel=SZ*.5f;mist.Lavish=i==1;}
        }
        // The moonlight on each ally: a shaft, a crescent over its head and a pair of fangs that glint.
        foreach(int m in c.Marks){
            var foot=W(Places[m]-c.Centre);var chest=HcChest(c,m);var head=foot+SZ*(SpEyes(m)+.45f);
            HcBurst(c,Places[m]+Vector3.Up*1,born+last,2,0);
            Brief(f.Streak($"Moonbeam {m}",high,chest,.7f,breath,.5f),last-.06f,.6f,.6f);
            Brief(f.Streak($"Shaft {m}",foot+SZ*3.6f,foot+SZ*.2f,1,sky,.45f),last,.7f,.6f).Lavish=true;
            // Seven beads on an arc, fat in the middle, make the crescent.
            for(int i=0;i<7;i++){
                float a=-1.05f+i*.35f;
                var bead=f.Ovoid($"Crescent {m}/{i}",head+new Vector3(0,.42f*MathF.Sin(a),.42f*MathF.Cos(a)-.3f),SX,.2f-.04f*Math.Abs(i-3),.14f,moon,Surface.Ivory);
                Brief(Sprout(bead,last+.02f*i,.1f),last+.02f*i,.75f,.2f).Lavish=i%2==1;
            }
            for(int e=-1;e<=1;e+=2){
                var fang=f.Limb($"Fang {m}/{e}",chest+ahead*.5f+left*(e*.16f)+SZ*.3f,chest+ahead*.55f+left*(e*.1f)-SZ*.2f,.16f,moon,Surface.Ivory,kind:Shape.Cone);
                Brief(Sprout(fang,last+.05f,.1f),last+.05f,.7f,.2f).Lavish=e>0;
            }
            Brief(f.Light($"Keen {m}",chest+ahead*.5f,1.4f,Colors.White.Lerp(breath,.3f),Surface.Starburst,.9f),last+.1f,.28f,.3f);
            Brief(f.Floor($"Moonlit {m}",foot+SZ*.11f,2.4f,sky,Surface.Sundial,.6f),last,.8f,.3f).SpinDegreesPerSecond=40;
        }
        f.Lasts(last+1.05f);
        return born+.3f;
    }
}
