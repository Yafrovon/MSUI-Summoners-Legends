using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17. The casts in this file and the five after it take the
// place of casts whose subject another cast in play already had (rule 7); what they replace is kept on the shelf.
// This file: the Thorn Lasher's blackberry, the Sea Serpent's foam horse, the Forest Grell's frog, the Banshee's
// snuffer, the Wind Spirit's shuttlecock and the Sapling's pea pod.
public partial class Valley
{
    static Sculptor[] HandCasts18Table()=>[
        new("kind:82:0","bursting blackberry",(v,c)=>v.F82HcBlackberry(c),.05f),
        new("kind:89:0","foam horse",(v,c)=>v.F89HcFoamHorse(c),.06f),
        new("kind:45:0","leaping frog",(v,c)=>v.F45HcFrog(c),.05f),
        new("kind:32:0","brass snuffer",(v,c)=>v.F32HcSnuffer(c),.05f),
        new("kind:13:0","shuttlecock",(v,c)=>v.F13HcShuttlecock(c),.05f),
        new("kind:80:0","pea pod",(v,c)=>v.F80HcPeaPod(c),.05f)];

    // ── Thorn Lasher · Hex · bursting blackberry ─────────────────────────────
    // A blackberry the size of a head ripens at the lasher's tendril, bead by
    // bead, on a thorned stalk with a green calyx. It is flung turning, drops
    // beads that stain the grass, and bursts on the target in a spray of
    // juice. A hoop of briar closes round the foe where it burst.
    float F82HcBlackberry(Casting c,bool study=false)
    {
        Color berry=Rgb(.3f,.08f,.42f),shine=Rgb(.62f,.32f,.8f),juice=Rgb(.8f,.16f,.55f),leaf=Rgb(.3f,.6f,.25f),cane=Rgb(.36f,.24f,.3f),deep=Rgb(.14f,.04f,.2f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,go=last-.22f,held=last+.6f;
        c.Beats(formed:born+.3f,act:hit-.22f,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        if(study){
            f.Tone=null;
            hand=SpMouth(c)+ahead*.61f;
            var stalk=HcGrow(f.Limb("Fruit stem",SpMouth(c),hand,.172f,leaf,Surface.Bark),.008f,.124f,.564f);
            stalk.Sizes.AddRange([(.42f,1),(.539f,.001f)]);
            Brief(f.Light("Sap",SpMouth(c),1.86f,juice,Surface.Spark,.91f),0,.594f).Travel=ahead*.54f;
        }
        HcCharge(f,c,hand,shine,juice,go);
        var course=HcLob(hand,chest,.6f);
        var fruit=HcRide(f,"Blackberry",course,0,go,last-go,ahead,7);
        if(study)fruit.Sizes.AddRange([(0,.001f),(.111f,.048f),(.31f,1.61f),(go,1.78f)]);
        else fruit.Sizes.AddRange([(0,.3f),(.26f,1.1f),(go,1.3f)]);
        HcLamp(fruit,c,shine,5,3,.1f,last);
        Piece Bk(Piece p,float from)=>HcSpan(On(p,fruit),from,last,.03f);
        var core=Bk(f.Ovoid("Core",hand,ahead,.5f,.8f,deep,Surface.Runestone),.02f);core.Sparks=(juice,36,1.5f,1.1f);
        // The beads: one at the tip, then three rows round the core, no two the same size, each swelling in turn.
        int count=0;
        for(int row=0;row<4;row++){
            int n=row==0?1:row==1?5:row==2?6:5;float along=.42f-.26f*row,r=row==0?0:row==1?.2f:row==2?.27f:.22f;
            for(int i=0;i<n;i++){
                float a=i*MathF.Tau/n+row*.6f,size=.21f+.07f*MathF.Abs(MathF.Sin(count*2.3f));
                var at=hand+ahead*along+(left*MathF.Cos(a)+SZ*MathF.Sin(a))*r;
                var bead=Bk(f.Ovoid($"Bead {count}",at,SZ,size,size,count%3==0?shine:berry,Surface.Mint),.03f+.012f*count);
                bead.Sizes.AddRange([(0,.1f),(.1f,1)]);bead.Lavish=count%4==3;count++;
            }
        }
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5;var out_=left*MathF.Cos(a)+SZ*MathF.Sin(a);
            Bk(f.Limb($"Sepal {i}",hand-ahead*.4f,hand-ahead*.34f+out_*.36f,.17f,leaf,Surface.Folio,kind:Shape.Cone),.1f).Lavish=i%2==1;
        }
        Bk(f.Limb("Stalk",hand-ahead*.4f,hand-ahead*.82f+SZ*.12f,.07f,cane,Surface.Bark),.08f);
        Bk(f.Limb("Thorn",hand-ahead*.6f+SZ*.06f,hand-ahead*.56f+SZ*.26f,.08f,cane,Surface.Bark,kind:Shape.Cone),.1f);
        Bk(f.Limb("Second thorn",hand-ahead*.72f+SZ*.06f,hand-ahead*.8f-SZ*.1f,.07f,cane,Surface.Bark,kind:Shape.Cone),.11f).Lavish=true;
        Bk(f.Light("Gloss",hand+cam*.3f+SZ*.16f,.5f,Colors.White,Surface.Starburst,.5f),.2f);
        HcWake(f,"Juice wake",course,go,last-go,6,1,juice,deep);
        // Beads fall from it on the way and stain the grass where they land.
        for(int i=0;i<3;i++){
            float u=.25f+.22f*i,when=go+(last-go)*u;var at=course(u);var land=at with{Z=.07f};land+=left*((i%2*2-1)*.4f);
            var drop=f.Ovoid($"Dropped bead {i}",at,SZ,.2f,.2f,berry,Surface.Mint);drop.Path.AddRange([at,land,land]);drop.PathAt.AddRange([0,.2f,.9f]);HcSpan(drop,when,last+.7f,.2f);drop.Lavish=i==1;
            Brief(f.Floor($"Stain {i}",land with{Z=.09f},.7f,juice,Surface.Fracture,.8f),when+.2f,.6f,.4f).Lavish=true;
        }
        // The hit: beads fly and fall, juice jets out, and the briar closes.
        for(int i=0;i<10;i++){
            float a=i*MathF.Tau/10,size=.16f+.05f*(i%3);
            var bit=f.Ovoid($"Burst bead {i}",chest,SZ,size,size,i%3==0?shine:berry,Surface.Mint);
            Arc(bit,chest,foot+new Vector3(1.2f*MathF.Cos(a),1.2f*MathF.Sin(a),.07f),.8f+.2f*(i%2),6);Brief(bit,last,.42f);bit.Lavish=i%2==1;
        }
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;var out_=across*MathF.Cos(a)+SZ*MathF.Sin(a);
            var jet=f.Limb($"Juice {i}",chest+out_*.2f,chest+out_*(.9f+.25f*(i%2)),.2f,juice,Surface.Plasma,.9f,Shape.Cone);Brief(jet,last,.3f,.3f);jet.Lavish=i%2==1;
        }
        HcBurst(c,HcWorld(m),born+last,study?1.15f:5,study?7:20);
        Brief(f.Light("Burst",chest,3.2f,Colors.White.Lerp(juice,.4f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var briar=f.Hub("Briar",chest);briar.StartAt=last;HcSpin(briar,SZ,2);briar.Sizes.AddRange([(0,1.7f),(.12f,1),(held-last-.12f,1),(held-last,.5f)]);
        var hoop=HcSpan(On(f.Add("Briar hoop",Shape.Torus,chest,.75f,.75f,cane,Surface.Bark),briar),last,held,.15f);hoop.Thickness=.05f;hoop.Segments=24;
        for(int i=0;i<7;i++){
            float a=i*MathF.Tau/7;var out_=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            HcSpan(On(f.Limb($"Briar thorn {i}",chest+out_*.74f,chest+out_*1+SZ*(.1f*(i%2*2-1)),.11f,i%2==0?cane:shine,Surface.Bark,kind:Shape.Cone),briar),last+.01f*i,held,.15f).Lavish=i%2==1;
        }
        for(int i=0;i<3;i++){var fume=f.Light($"Juice mist {i}",chest+SpScatter(i,.35f),1.3f,i==1?shine:deep,Surface.Smoke,.5f);Brief(fume,last+.06f*i,.75f,.5f);fume.Travel=SZ*.7f;fume.GrowTo=1.8f;fume.Blend=i==1?Blend.Additive:Blend.Alpha;fume.Lavish=i==2;}
        Brief(f.Floor("Stained ground",foot+SZ*.1f,2.4f,juice,Surface.Fracture,.8f),last,.85f,.3f);
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Sea Serpent · Spark · foam horse ─────────────────────────────────────
    // The serpent spits a wave that rises into a horse of sea water: a breast,
    // an arched neck, a long head with ears and a mane of foam, and two
    // forelegs that strike out. It gallops to the target in three bounds on a
    // line of foam and breaks over the foe in a sheet of spray.
    float F89HcFoamHorse(Casting c)
    {
        Color sea=Rgb(.16f,.52f,.72f),deep=Rgb(.05f,.2f,.42f),foam=Rgb(.82f,.94f,.98f),glass=Rgb(.4f,.8f,.9f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.26f,go=last-fly,done=last+.02f;
        c.Beats(formed:born+.3f,act:hit-.26f,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var start=hand-SZ*.1f;var end=chest-ahead*.8f-SZ*.05f;
        HcCharge(f,c,hand,sea,foam,go);
        Vector3 Where(float t){float u=Math.Clamp((t-go)/fly,0,1);return start.Lerp(end,u)+SZ*(.34f*MathF.Abs(MathF.Sin(u*MathF.PI*3)));}
        var horse=HcTour(f,"Foam horse",Where,0,done,ahead);
        horse.Sizes.AddRange([(0,.2f),(.26f,1.15f),(last,1.3f)]);
        HcLamp(horse,c,glass,5.5f,3.2f,.1f,last);
        var o=start;
        Piece Hs(Piece p,float from)=>HcSpan(On(p,horse),from,done,.03f);
        var barrel=Hs(f.Ovoid("Barrel",o,ahead,.66f,1.05f,sea,Surface.Plasma),.03f);barrel.UvScroll=new(0,1.5f);
        Hs(f.Ovoid("Breast",o+ahead*.36f+SZ*.06f,(ahead+SZ*.5f).Normalized(),.56f,.62f,glass,Surface.Plasma),.05f);
        Hs(f.Limb("Neck",o+ahead*.34f+SZ*.14f,o+ahead*.74f+SZ*.82f,.4f,sea,Surface.Plasma),.07f);
        var headAt=o+ahead*.98f+SZ*.84f;var snout=(ahead*.85f-SZ*.5f).Normalized();
        Hs(f.Ovoid("Head",headAt,snout,.36f,.74f,glass,Surface.Plasma),.1f);
        Hs(f.Ovoid("Muzzle",headAt+snout*.34f,snout,.27f,.27f,foam,Surface.Plasma,.9f),.12f);
        for(int k=-1;k<=1;k+=2){
            Hs(f.Limb($"Ear {k}",headAt-snout*.26f+left*(k*.1f)+SZ*.08f,headAt-snout*.36f+left*(k*.14f)+SZ*.38f,.13f,sea,Surface.Plasma,kind:Shape.Cone),.13f);
            Hs(f.Ovoid($"Eye {k}",headAt-snout*.06f+left*(k*.17f)+SZ*.06f,left*k,.1f,.06f,deep,Surface.Runestone),.14f).Lavish=k<0;
        }
        // The mane: seven tufts of foam down the neck, no two alike, streaming back.
        for(int i=0;i<7;i++){
            float u=i/6f,size=.3f+.12f*MathF.Abs(MathF.Sin(i*1.9f));var root=(o+ahead*.3f+SZ*.3f).Lerp(headAt-snout*.3f+SZ*.12f,u)-ahead*.12f;
            var tuft=Hs(f.Limb($"Mane {i}",root,root-ahead*(.3f+.2f*MathF.Abs(MathF.Cos(i*1.3f)))+SZ*(.24f+.1f*(i%2)),size,foam,Surface.Plasma,.9f,Shape.Cone),.1f+.015f*i);
            tuft.UvScroll=new(0,2);tuft.Lavish=i%3==2;if(i==3)tuft.Sparks=(foam,40,1.4f,1.1f);
        }
        // Two forelegs in two lengths, hinged at the shoulder and the knee, that strike out in turn.
        float beat=fly/6;
        for(int k=-1;k<=1;k+=2){
            var shoulder=o+ahead*.34f+left*(k*.2f)-SZ*.16f;var knee=shoulder-SZ*.42f+ahead*.06f;var hoof=knee-SZ*.4f;
            var leg=On(f.Hub($"Foreleg {k}",shoulder),horse);leg.Hinge=left;
            leg.Turn.Add((0,k*20));leg.Turn.Add((go,k*20));
            for(int j=1;j<=6;j++)leg.Turn.Add((go+beat*j,(j%2==0?1:-1)*k*52));
            HcSpan(On(f.Limb($"Forearm {k}",shoulder,knee,.2f,sea,Surface.Plasma),leg),.08f,done,.03f);
            var shin=On(f.Hub($"Knee {k}",knee),leg);shin.Hinge=left;shin.Turn.Add((0,30));shin.Turn.Add((go,30));
            for(int j=1;j<=6;j++)shin.Turn.Add((go+beat*j,(j+(k>0?0:1))%2==0?10:70));
            HcSpan(On(f.Limb($"Cannon {k}",knee,hoof,.15f,glass,Surface.Plasma),shin),.09f,done,.03f);
            HcSpan(On(f.Ovoid($"Hoof {k}",hoof,SZ,.24f,.2f,foam,Surface.Plasma,.9f),shin),.1f,done,.03f).Lavish=k<0;
        }
        // Behind the shoulder it is still a wave: three swells that dwindle, each with a crest.
        for(int i=0;i<3;i++){
            var swell=Hs(f.Ovoid($"Swell {i}",o-ahead*(.55f+.5f*i)-SZ*(.1f+.12f*i),ahead,.6f-.14f*i,.8f-.1f*i,i==1?glass:sea,Surface.Plasma),.04f+.02f*i);swell.UvScroll=new(0,2);
            Hs(f.Limb($"Crest {i}",o-ahead*(.4f+.5f*i)+SZ*(.2f-.12f*i),o-ahead*(.75f+.5f*i)+SZ*(.36f-.12f*i),.24f-.05f*i,foam,Surface.Plasma,.9f,Shape.Cone),.06f+.02f*i).Lavish=i==2;
        }
        // The line of foam it runs on, and what it leaves there.
        var under=f.Floor("Foam under",start with{Z=.1f},1.7f,foam,Surface.Wave,.6f);
        under.Path.AddRange([start with{Z=.1f},start with{Z=.1f},end with{Z=.1f}]);under.PathAt.AddRange([0,go,last]);SpUntil(under,last+.1f,.1f);
        for(int i=0;i<4;i++){
            float u=.15f+.22f*i;var at=start.Lerp(end,u) with{Z=.09f};
            Brief(f.Floor($"Foam patch {i}",at+left*((i%2*2-1)*.2f),.9f+.2f*(i%2),foam,Surface.Fracture,.7f),go+fly*u,.6f,.5f).Lavish=i%2==1;
        }
        HcWake(f,"Spray",u=>start.Lerp(end,u)+SZ*.25f,go,fly,6,1,foam,deep);
        // It breaks over the foe.
        HcBurst(c,HcWorld(m),born+last,6,24);
        Brief(f.Light("Breaks",chest,3.4f,Colors.White.Lerp(sea,.3f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var sheet=f.Ovoid("Sheet of spray",chest-SZ*.2f,cam,1.3f,.12f,glass,Surface.Plasma,.7f);Brief(sheet,last,.4f,.5f);sheet.GrowTo=1.8f;sheet.Travel=SZ*.5f;
        for(int i=0;i<3;i++){
            var gout=f.Limb($"Gout {i}",chest-SZ*.3f+left*(.4f*(i-1)),chest+SZ*(1+.3f*(i%2))+left*(.7f*(i-1)),.34f,i==1?foam:glass,Surface.Plasma,.85f,Shape.Cone);Brief(gout,last,.34f,.3f);gout.Lavish=i==2;
        }
        for(int i=0;i<10;i++){
            float a=i*MathF.Tau/10,size=.14f+.05f*(i%3);
            var drop=f.Ovoid($"Drop {i}",chest,SZ,size,size*1.5f,i%2==0?foam:glass,Surface.Plasma,.9f);
            Arc(drop,chest,foot+new Vector3(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.07f),.9f+.2f*(i%2),6);Brief(drop,last,.44f);drop.Lavish=i%2==1;
        }
        var ringFoam=f.Add("Foam ring",Shape.Torus,foot+SZ*.14f,.5f,.5f,foam,Surface.Plain,default,.85f);ringFoam.Thickness=.06f;ringFoam.Segments=30;Brief(ringFoam,last,.4f);ringFoam.GrowTo=3.4f;
        var pool=f.Floor("Pool",foot+SZ*.09f,2.6f,deep,Surface.Wave,.8f);pool.Blend=Blend.Alpha;Brief(pool,last,.9f,.4f);
        Brief(f.Floor("Pool foam",foot+SZ*.1f,2.2f,foam,Surface.Fracture,.6f),last+.05f,.8f,.4f).Lavish=true;
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Forest Grell · Hex · leaping frog ────────────────────────────────────
    // A lime-green tree frog with orange eyes sits up on the grell's hand,
    // leaps in a high arc with its long legs trailing and lands on the foe's
    // shoulder. Its throat swells twice and the croak goes out in violet
    // rings; warts come up on the foe, and the frog hops off.
    float F45HcFrog(Casting c)
    {
        Color lime=Rgb(.45f,.85f,.22f),belly=Rgb(.8f,.86f,.45f),dark=Rgb(.14f,.4f,.12f),iris=Rgb(1,.6f,.1f),black=Rgb(.05f,.05f,.06f),hex=Rgb(.72f,.32f,.95f),pale=Rgb(.9f,.75f,1);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.26f,go=last-fly-.04f,land=go+fly,held=last+.62f;
        c.Beats(formed:born+.28f,act:hit-.3f,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        // It lands on the shoulder on the camera's side, under the name plate.
        var perch=chest+cam*.5f+SZ*.25f;
        var road=HcLob(hand,perch,1.3f);
        HcCharge(f,c,hand,lime,hex,go);
        Vector3 Where(float t)=>t<go?hand:t<land?road((t-go)/fly):t<held-.14f?perch:perch+SZ*(4*(t-held+.14f));
        var frog=HcTour(f,"Frog",Where,0,held);
        frog.Animate=(p,t)=>{
            var way=t<go||t>=land?ahead:road(Math.Min(1,(t-go)/fly+.05f))-road(Math.Max(0,(t-go)/fly-.05f));
            var size=p.Node.Scale;p.Node.Basis=HcTurnTo(ahead,way);p.Node.Scale=size;
        };
        frog.Sizes.AddRange([(0,.2f),(.24f,1.1f),(land,1),(land+.05f,.8f),(land+.12f,.95f),(held-.14f,.95f),(held,.3f)]);
        HcLamp(frog,c,lime,5,3,.1f,held);
        var o=hand;
        Piece Fr(Piece p,float from)=>HcSpan(On(p,frog),from,held,.1f);
        Fr(f.Ovoid("Body",o,(ahead+SZ*.25f).Normalized(),.56f,.8f,lime,Surface.Mint),.02f);
        for(int i=0;i<3;i++)Fr(f.Ovoid($"Back spot {i}",o+SZ*(.24f-.03f*i)-ahead*(.22f*i-.12f)+left*(.1f*(i%2*2-1)),SZ,.2f-.04f*i,.08f,dark,Surface.Mint),.05f+.01f*i).Lavish=i==2;
        Fr(f.Ovoid("Belly",o-SZ*.14f+ahead*.05f,SZ,.44f,.3f,belly,Surface.Mint),.04f);
        var head=o+ahead*.36f+SZ*.14f;
        Fr(f.Ovoid("Head",head,ahead,.52f,.46f,lime,Surface.Mint),.04f);
        Fr(f.Ovoid("Mouth",head+ahead*.1f-SZ*.07f,SZ,.5f,.04f,dark,Surface.Mint),.06f);
        float s=.06f;
        var sac=Fr(f.Ovoid("Throat",head+ahead*.08f-SZ*.2f,SZ,.34f,.3f,belly,Surface.Plasma,.8f),s);
        sac.Sizes.AddRange([(0,1),(last-.06f-s,1),(last-s,2.3f),(last+.14f-s,1.2f),(last+.24f-s,2.1f),(last+.4f-s,1)]);
        for(int k=-1;k<=1;k+=2){
            var eyeAt=head+left*(k*.17f)+SZ*.2f-ahead*.02f;var look=(left*k+SZ*.5f+ahead*.4f).Normalized();
            Fr(f.Ovoid($"Eye {k}",eyeAt,SZ,.24f,.24f,lime,Surface.Mint),.07f);
            Fr(f.Ovoid($"Iris {k}",eyeAt+look*.08f,look,.18f,.06f,iris,Surface.Plasma,.9f),.08f);
            Fr(f.Ovoid($"Pupil {k}",eyeAt+look*.11f,look,.09f,.03f,black,Surface.Runestone),.09f).Lavish=k<0;
            // A hind leg folded in three, flung back in the leap.
            var hip=o-ahead*.26f+left*(k*.24f)-SZ*.1f;var knee=hip+ahead*.3f+left*(k*.16f)+SZ*.05f;var ankle=hip-ahead*.05f+left*(k*.22f)-SZ*.14f;var toes=ankle+ahead*.38f+left*(k*.06f);
            var leg=On(f.Hub($"Hind leg {k}",hip),frog);leg.Hinge=left;leg.Turn.AddRange([(0,0),(go-.02f,0),(go+.06f,150),(land-.06f,150),(land,0)]);
            HcSpan(On(f.Limb($"Thigh {k}",hip,knee,.17f,lime,Surface.Mint),leg),.05f,held,.1f);
            HcSpan(On(f.Limb($"Shin {k}",knee,ankle,.13f,dark,Surface.Mint),leg),.06f,held,.1f);
            HcSpan(On(f.Limb($"Foot {k}",ankle,toes,.09f,lime,Surface.Mint),leg),.07f,held,.1f);
            for(int i=-1;i<=1;i++)HcSpan(On(f.Ovoid($"Toe pad {k}/{i}",toes+left*(i*.08f)+ahead*(.04f-.03f*Math.Abs(i)),SZ,.1f,.07f,belly,Surface.Mint),leg),.08f,held,.1f).Lavish=i!=0;
            // A short foreleg with a hand of pads.
            var shoulder=o+ahead*.22f+left*(k*.2f)-SZ*.1f;var paw=shoulder+ahead*.16f+left*(k*.12f)-SZ*.2f;
            Fr(f.Limb($"Foreleg {k}",shoulder,paw,.1f,lime,Surface.Mint),.06f);
            Fr(f.Ovoid($"Fore pad {k}",paw+ahead*.04f,SZ,.16f,.07f,belly,Surface.Mint),.07f).Lavish=k<0;
        }
        HcWake(f,"Leap",road,go,fly,5,.9f,lime,dark);
        for(int i=0;i<2;i++){
            float u=.35f+.3f*i,when=go+fly*u;var at=road(u);var down=at with{Z=.07f};
            var drip=f.Ovoid($"Drip {i}",at,SZ,.13f,.2f,lime,Surface.Plasma,.9f);drip.Path.AddRange([at,down]);Brief(drip,when,.22f);drip.Lavish=i==1;
            Brief(f.Floor($"Splat {i}",down with{Z=.09f},.6f,lime,Surface.Fracture,.7f),when+.2f,.5f,.4f).Lavish=true;
        }
        Brief(f.Light("Lands",perch,1.8f,Colors.White.Lerp(lime,.4f),Surface.Starburst,.8f),land-.02f,.18f,.3f);
        // The croak.
        HcBurst(c,HcWorld(m),born+last,5,14);
        Brief(f.Light("Croak",perch+ahead*.2f,3,Colors.White.Lerp(hex,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        for(int i=0;i<4;i++){
            var ring=f.Add($"Croak ring {i}",Shape.Torus,perch+ahead*.3f-SZ*.1f,.3f,.3f,i%2==0?hex:pale,Surface.Plain,default,.85f);ring.Thickness=.045f;ring.Segments=26;ring.Facing=Facing.FaceCamera;
            Brief(ring,last+(i<2?.07f*i:.24f+.07f*(i-2)),.4f);ring.GrowTo=4.2f;ring.Lavish=i%2==1;
        }
        for(int i=0;i<6;i++){
            float size=.18f+.1f*MathF.Abs(MathF.Sin(i*2.1f));var at=chest+SpScatter(i,.42f)+cam*.34f;
            var wart=f.Ovoid($"Wart {i}",at,cam,size,size*.7f,i%3==0?hex:lime,Surface.Mint);HcGrow(wart,last+.04f+.05f*i,.1f,held,.15f);wart.Lavish=i%2==1;
        }
        for(int i=0;i<3;i++){var fume=f.Light($"Hex fume {i}",chest+SpScatter(i,.35f),1.3f,i==1?pale:dark,Surface.Smoke,.5f);Brief(fume,last+.06f*i,.75f,.5f);fume.Travel=SZ*.7f;fume.GrowTo=1.8f;fume.Blend=i==1?Blend.Additive:Blend.Alpha;fume.Lavish=i==2;}
        Brief(f.Floor("Hexed",foot+SZ*.1f,2.4f,hex,Surface.ThunderSigil,.8f),last,.85f,.3f).SpinDegreesPerSecond=-90;
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Lost Banshee · Hex · brass snuffer ───────────────────────────────────
    // The foe's light shows before its chest as a teal flame. A brass
    // candle snuffer, a cone with a rolled rim on a long curled handle that
    // trails three tatters of shroud, sails over from the banshee and comes
    // down on the flame. Smoke curls out from under it and a grey ring
    // slides down the foe.
    float F32HcSnuffer(Casting c)
    {
        Color brass=Rgb(.82f,.62f,.24f),dull=Rgb(.5f,.36f,.14f),teal=Rgb(.3f,.95f,.85f),pale=Rgb(.82f,1,.96f),ash=Rgb(.3f,.33f,.37f),shroud=Rgb(.5f,.56f,.58f),deep=Rgb(.04f,.3f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.26f,go=last-fly-.07f,over=go+fly,gone=last+.6f;
        c.Beats(formed:born+.28f,act:hit-.33f,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var wick=chest+cam*.6f-SZ*.15f;
        HcCharge(f,c,hand,teal,pale,go);
        // The flame: three tongues one inside another on a pool of light, guttering until it is capped.
        var flame=f.Hub("Flame",wick);flame.StartAt=.1f;
        flame.Sizes.Add((0,.1f));for(int j=0;j<8;j++)flame.Sizes.Add((.1f+(last-.24f)*j/8f,.95f+.22f*MathF.Sin(j*2.3f)));flame.Sizes.Add((last-.12f,1));flame.Sizes.Add((last-.1f,.05f));
        HcLamp(flame,c,teal,4.5f,2.6f,.05f,last-.1f);
        Piece Fl(Piece p)=>HcSpan(On(p,flame),.1f,last-.08f,.03f);
        Fl(f.Limb("Tongue",wick,wick+SZ*.75f+cam*.04f,.42f,teal,Surface.Plasma,.9f,Shape.Cone)).UvScroll=new(0,-3);
        Fl(f.Limb("Inner tongue",wick+SZ*.02f,wick+SZ*.52f,.27f,pale,Surface.Plasma,.95f,Shape.Cone));
        Fl(f.Limb("Heart",wick+SZ*.03f,wick+SZ*.3f,.14f,Colors.White,Surface.Plasma,1,Shape.Cone));
        Fl(f.Ovoid("Foot of the flame",wick,SZ,.4f,.18f,teal,Surface.Plasma,.9f));
        Fl(f.Light("Flame glow",wick+SZ*.3f,1.8f,teal,Surface.Corona,.55f));
        // The snuffer.
        var held=hand+SZ*.3f;var above=wick+SZ*1.05f;var down=wick+SZ*.32f;var arc=HcLob(held,above,.5f);
        Vector3 Where(float t)=>t<go?held:t<over?arc((t-go)/fly):t<last?above.Lerp(down,(t-over)/(last-over)):t<gone-.2f?down:down+SZ*(2.2f*(t-gone+.2f));
        var cap=HcTour(f,"Snuffer",Where,0,gone);
        cap.Sizes.AddRange([(0,.2f),(.24f,1.1f),(over,1.2f),(gone-.15f,1.2f),(gone,.4f)]);
        HcLamp(cap,c,teal,5,2.8f,.1f,last);
        var o=held;
        Piece Sn(Piece p,float from)=>HcSpan(On(p,cap),from,gone,.12f);
        Sn(f.Limb("Cone",o-SZ*.32f,o+SZ*.46f,.64f,brass,Surface.Bronze,kind:Shape.Cone),.03f);
        var rim=Sn(f.Add("Rolled rim",Shape.Torus,o-SZ*.32f,.33f,.33f,dull,Surface.Bronze),.05f);rim.Thickness=.045f;rim.Segments=26;
        var band=Sn(f.Add("Band",Shape.Torus,o+SZ*.02f,.2f,.2f,dull,Surface.Bronze),.06f);band.Thickness=.03f;band.Segments=20;
        var finial=Sn(f.Ovoid("Finial",o+SZ*.5f,SZ,.16f,.2f,brass,Surface.Bronze),.07f);finial.Sparks=(teal,36,1.4f,1.1f);
        Vector3[] handle=[o+SZ*.3f-ahead*.1f,o+SZ*.56f-ahead*.5f,o+SZ*.52f-ahead*1,o+SZ*.26f-ahead*1.36f];
        for(int i=0;i<3;i++)Sn(f.Limb($"Handle {i}",handle[i],handle[i+1],.075f-.012f*i,i==1?brass:dull,Surface.Bronze),.07f+.02f*i);
        var scroll=Sn(f.Add("Scroll",Shape.Torus,handle[3]-SZ*.1f,.12f,.12f,brass,Surface.Bronze,Aim(left)+new Vector3(90,0,0)),.13f);scroll.Thickness=.03f;scroll.Segments=16;
        // Three tatters of shroud tied to the handle's end, of unequal length, that stream behind and sway.
        for(int i=0;i<3;i++){
            var knot=handle[3]-SZ*.2f+left*(.07f*(i-1));float length=.5f+.2f*(i%2);
            var rag=On(f.Hub($"Tatter {i}",knot),cap);rag.Hinge=left;rag.Turn.AddRange([(0,10),(go,10+8*i),(go+.1f,-55-8*i),(over,-40),(last,20),(last+.2f,-10),(gone,0)]);
            HcSpan(On(f.Limb($"Tatter length {i}",knot,knot-SZ*(length*.55f)-ahead*.06f,.13f,shroud,Surface.Folio),rag),.14f+.02f*i,gone,.12f);
            HcSpan(On(f.Limb($"Tatter end {i}",knot-SZ*(length*.5f)-ahead*.06f,knot-SZ*length-ahead*.02f,.15f,shroud*.85f,Surface.Folio,kind:Shape.Cone),rag),.15f+.02f*i,gone,.12f).Lavish=i==2;
        }
        HcWake(f,"Cold wake",arc,go,fly,5,.9f,teal,deep);
        // What light the foe has is drawn to the flame, and the cap comes down on it.
        for(int i=0;i<5;i++){
            var from=chest+SpScatter(i,.5f);var mote=f.Light($"Drawn light {i}",from,.4f,pale,Surface.Spark,.95f);mote.Path.AddRange([from,from.Lerp(wick,.5f)+SZ*.3f,wick+SZ*.2f]);Brief(mote,last-.3f+.03f*i,.2f);mote.Lavish=i%2==1;
        }
        HcBurst(c,HcWorld(m),born+last,4,10);
        Brief(f.Light("Snuffed",down,2.6f,Colors.White.Lerp(teal,.4f),Surface.Starburst,.9f),last-.02f,.2f,.3f);
        for(int i=0;i<3;i++){
            float a=(i-1)*.7f;var hole=Sn(f.Ovoid($"Pierced light {i}",o+cam*(.2f*MathF.Cos(a))+HcAcross(cam)*(.2f*MathF.Sin(a))+SZ*(.05f-.1f*MathF.Abs(i-1)),cam,.1f,.04f,teal,Surface.Plasma,1),last);
            SpUntil(hole,last+.34f,.2f);hole.Lavish=i!=1;
        }
        // Smoke curls out from under the rim: puffs, and a thread of it that winds upward.
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5;var from=down-SZ*.3f+new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),0);
            var puff=f.Light($"Smoke {i}",from,.8f+.2f*(i%2),ash,Surface.Smoke,.6f);Brief(puff,last+.03f*i,.8f,.5f);puff.GrowTo=2.1f;puff.Travel=new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),.7f);puff.Blend=Blend.Alpha;puff.Lavish=i%2==1;
        }
        for(int i=0;i<8;i++){
            float u=i/7f;var at=down-SZ*.2f+cam*.36f+SZ*(1.3f*u)+HcAcross(cam)*(.22f*MathF.Sin(u*7));
            var curl=f.Ovoid($"Smoke thread {i}",at,SZ,.16f-.012f*i,.24f,ash,Surface.Runestone);HcGrow(curl,last+.05f+.04f*i,.1f,last+.45f+.04f*i,.2f);curl.Travel=SZ*.3f;curl.Lavish=i%2==1;
        }
        var ring=f.Add("Grey ring",Shape.Torus,chest+SZ*(SpEyes(m)*.36f),.62f,.62f,ash,Surface.Mint);ring.Thickness=.05f;ring.Segments=26;Brief(ring,last+.04f,.5f);ring.Travel=-SZ*(SpEyes(m)*.9f);
        var dark=f.Floor("Unlit",foot+SZ*.09f,2.6f,deep,Surface.Veil,.8f);dark.Blend=Blend.Alpha;Brief(dark,last,.9f,.4f);
        Brief(f.Floor("Last light",foot+SZ*.1f,2,teal,Surface.Sundial,.7f),last,.5f,.9f).GrowTo=.3f;
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Wind Spirit · Spark · shuttlecock ────────────────────────────────────
    // A shuttlecock, a cork nose banded in blue with a skirt of ten grey
    // feathers, turns on a little whirl of mist at the spirit's hand. A gust
    // bats it: it climbs, tips over and comes down nose first on the target.
    // The cork bounces off, the feathers fly loose, and a spark jumps from
    // the foe to the ground.
    float F13HcShuttlecock(Casting c,float scale=1)
    {
        Color cork=Rgb(.8f,.64f,.4f),band=Rgb(.25f,.5f,.95f),quill=Rgb(.5f,.55f,.6f),vane=Rgb(.58f,.63f,.7f),gold=Rgb(1,.85f,.4f),spark=Rgb(.75f,.9f,1),mist=Rgb(.7f,.8f,.9f),dusk=Rgb(.2f,.28f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.28f,go=last-fly;
        c.Beats(formed:born+.28f,act:hit-.28f,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var tee=hand+SZ*.25f;var course=HcLob(tee,chest,1);
        if(scale>1){
            var lob=course;
            course=u=>lob(u)+cam*(4.336f*Crest(u));
        }
        HcCharge(f,c,hand,band,spark,go);
        var bird=HcRide(f,"Shuttlecock",course,0,go,fly,ahead,9);
        bird.Sizes.AddRange([(0,.2f),(.22f,1.2f*scale),(go,1.35f*scale)]);
        HcLamp(bird,c,spark,5,3,.1f,last);
        var o=tee;
        Piece Sh(Piece p,float from)=>HcSpan(On(p,bird),from,last,.02f);
        Sh(f.Ovoid("Cork",o+ahead*.3f,ahead,.38f,.36f,cork,Surface.Plank),.02f);
        Sh(f.Ovoid("Cork base",o+ahead*.15f,ahead,.4f,.1f,band,Surface.Mint),.04f);
        var tape=Sh(f.Add("Tape",Shape.Torus,o+ahead*.22f,.195f,.195f,band,Surface.Mint,Aim(ahead)+new Vector3(90,0,0)),.05f);tape.Thickness=.03f;tape.Segments=20;
        for(int i=0;i<10;i++){
            float a=i*MathF.Tau/10;var r=left*MathF.Cos(a)+SZ*MathF.Sin(a);
            Sh(f.Limb($"Quill {i}",o+ahead*.13f+r*.15f,o-ahead*.62f+r*.42f,.035f,quill,Surface.Ivory),.06f+.008f*i).Lavish=i%2==1;
            Sh(f.Ovoid($"Vane {i}",o-ahead*.36f+r*.34f,(r+ahead*.35f).Normalized(),.27f,.03f,vane,Surface.Folio),.08f+.008f*i);
            Sh(f.Ovoid($"Vane tip {i}",o-ahead*.6f+r*.42f,(r+ahead*.35f).Normalized(),.15f,.035f,i%2==0?gold:vane,Surface.Folio),.1f+.008f*i).Lavish=i%2==1;
        }
        var thread=Sh(f.Add("Thread",Shape.Torus,o-ahead*.2f,.29f,.29f,band,Surface.Mint,Aim(ahead)+new Vector3(90,0,0)),.12f);thread.Thickness=.015f;thread.Segments=20;
        Sh(f.Light("Nose glint",o+ahead*.4f,1,spark,Surface.Corona,.5f),.14f).Sparks=(spark,36,1.5f,1.1f);
        // The whirl it turns on, and the gust that bats it.
        for(int i=0;i<2;i++){
            var whirl=f.Add($"Whirl {i}",Shape.Torus,tee-SZ*(.25f+.2f*i),.3f+.16f*i,.3f+.16f*i,mist,Surface.Plain,new(8*(i*2-1),6,0),.6f);whirl.Thickness=.04f;whirl.Segments=24;whirl.SpinDegreesPerSecond=i==0?500:-360;HcGrow(whirl,.06f+.05f*i,.12f,go+.06f,.1f);
        }
        Brief(f.Light("Batted",tee,2.2f,Colors.White.Lerp(band,.3f),Surface.Starburst,.85f),go-.02f,.2f,.3f);
        var puffRing=f.Add("Gust ring",Shape.Torus,tee,.3f,.3f,mist,Surface.Plain,Aim(ahead)+new Vector3(90,0,0),.8f);puffRing.Thickness=.04f;puffRing.Segments=24;Brief(puffRing,go,.3f);puffRing.GrowTo=3.2f;
        HcWake(f,"Air",course,go,fly,5,.8f,mist,dusk);
        for(int i=0;i<3;i++){float u=.2f+.25f*i;Brief(f.Streak($"Slip {i}",course(u-.18f),course(u),.14f,spark,.6f,Surface.Slipstream),go+fly*u,.2f,.5f).Lavish=i!=1;}
        // The hit.
        HcBurst(c,HcWorld(m),born+last,5,16);
        Brief(f.Light("Pock",chest,3,Colors.White.Lerp(band,.3f),Surface.Starburst,.95f),last-.02f,.24f,.3f);
        var away=chest-ahead*.9f+SZ*.9f+left*.3f;var fell=(chest-ahead*1.5f+left*.5f) with{Z=.12f};
        var bounced=f.Ovoid("Bounced cork",chest,SZ,.46f*scale,.44f*scale,cork,Surface.Plank);bounced.Path.AddRange([chest,away,fell,fell]);bounced.PathAt.AddRange([0,.16f,.36f,.6f]);HcSpan(bounced,last,last+.6f,.15f);bounced.SpinDegreesPerSecond=500;
        for(int i=0;i<9;i++){
            float a=i*MathF.Tau/9;var out_=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var top=chest+out_*.5f+SZ*(.5f+.2f*(i%3));var rest=foot+out_*(1+.2f*(i%2))+SZ*.08f;
            var feather=f.Ovoid($"Loose feather {i}",chest,(out_+SZ*.5f).Normalized(),.13f*scale,.56f*scale,i%3==0?gold:vane,Surface.Folio);
            feather.Path.AddRange([chest,top,top.Lerp(rest,.35f)+HcAcross(out_)*.3f,top.Lerp(rest,.7f)-HcAcross(out_)*.3f,rest]);feather.PathAt.AddRange([0,.12f,.3f,.5f,.7f]);
            HcSpan(feather,last,last+.78f,.15f);feather.SwingDegrees=200*(i%2*2-1);feather.Lavish=i%2==1;
        }
        // The spark: three crooked bolts from the foe to the ground.
        for(int i=0;i<3;i++){
            float a=i*2.1f+.4f;var out_=new Vector3(MathF.Cos(a),MathF.Sin(a),0);Vector3[] kink=[chest,chest+out_*.5f-SZ*.3f,chest+out_*.4f-SZ*.7f,foot+out_*.9f+SZ*.06f];
            for(int j=0;j<3;j++){var bolt=f.Limb($"Bolt {i}/{j}",kink[j],kink[j+1],.07f,spark,Surface.Plasma,1);Brief(bolt,last+.03f*i,.2f);bolt.FlashEvery=.07f;bolt.FlashOn=.05f;bolt.Lavish=i==2;}
            Brief(f.Floor($"Earthed {i}",foot+out_*.9f+SZ*.1f,.8f,spark,Surface.Starburst,.8f),last+.03f*i,.3f,.4f).Lavish=i==2;
        }
        var wind=f.Add("Wind ring",Shape.Torus,chest,.4f,.4f,mist,Surface.Plain,default,.8f);wind.Thickness=.04f;wind.Segments=30;Brief(wind,last,.36f);wind.GrowTo=4;
        Brief(f.Floor("Blown ground",foot+SZ*.1f,2.4f,mist,Surface.Accretion,.7f),last,.85f,.3f).SpinDegreesPerSecond=220;
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Sapling · Spark · pea pod ────────────────────────────────────
    // A fat green pea pod on a stalk with a curled tendril is levelled at the
    // target. Its lid springs up along the seam and shows four peas of unequal
    // size, and three of them are shot out one after another, the pod kicking
    // back each time. The last pea bursts on the foe and pea vine winds up
    // its legs, then withers.
    float F80HcPeaPod(Casting c)
    {
        Color pod=Rgb(.36f,.72f,.25f),podDark=Rgb(.2f,.5f,.16f),pea=Rgb(.6f,.92f,.3f),shine=Rgb(.85f,1,.6f),stem=Rgb(.42f,.5f,.2f),leaf=Rgb(.3f,.65f,.22f),dusk=Rgb(.1f,.3f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.13f,open=last-.42f,gone=last+.5f;
        float[] shot=[last-fly-.14f,last-fly-.07f,last-fly];
        c.Beats(formed:born+.24f,act:hit-.28f,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var at=hand+SZ*.25f;var d=(chest-at).Normalized();var side=d.Cross(SZ).Normalized();var up=side.Cross(d).Normalized();
        HcCharge(f,c,hand,pod,shine,shot[0]);
        var husk=f.Hub("Pod",at);
        husk.Path.AddRange([at,at,at-d*.16f,at,at-d*.16f,at,at-d*.2f,at,at,at-SZ*.6f]);
        husk.PathAt.AddRange([0,shot[0],shot[0]+.02f,shot[0]+.055f,shot[1]+.02f,shot[1]+.055f,shot[2]+.02f,shot[2]+.08f,gone-.2f,gone]);
        husk.Sizes.AddRange([(0,.2f),(.22f,1.2f),(gone-.15f,1.2f),(gone,.4f)]);
        HcLamp(husk,c,pea,5,2.8f,.1f,gone);
        Piece Pd(Piece p,float from)=>HcSpan(On(p,husk),from,gone,.12f);
        Pd(f.Ovoid("Lower shell",at-up*.06f,d,.44f,1.5f,podDark,Surface.Mint),.02f);
        Pd(f.Limb("Tip",at+d*.66f-up*.04f,at+d*.94f+up*.08f,.17f,podDark,Surface.Mint,kind:Shape.Cone),.05f);
        Pd(f.Limb("Seam",at-d*.66f+side*.2f,at+d*.66f+side*.2f,.04f,stem,Surface.Bark),.06f).Lavish=true;
        Pd(f.Limb("Stalk",at-d*.72f,at-d*1+up*.14f,.08f,stem,Surface.Bark),.05f);
        for(int i=0;i<3;i++){float a=i*MathF.Tau/3;var out_=up*MathF.Cos(a)+side*MathF.Sin(a);Pd(f.Limb($"Calyx {i}",at-d*.72f,at-d*.6f+out_*.26f,.12f,leaf,Surface.Folio,kind:Shape.Cone),.07f).Lavish=i==2;}
        var curlFrom=at-d*.98f+up*.14f;
        Vector3 Curl(int j)=>curlFrom-d*(.05f*j)+(up*MathF.Cos(j*1.2f)+side*MathF.Sin(j*1.2f))*(.05f+.02f*j);
        for(int j=0;j<6;j++)Pd(f.Limb($"Tendril {j}",Curl(j),Curl(j+1),.035f,stem,Surface.Bark),.08f+.015f*j).Lavish=j%2==1;
        // The lid: the upper shell with its four swellings, hinged down its far edge, that springs open.
        // It opens away from the camera, like a book laid flat, so that the peas are seen (rule 19).
        float turn=side.Dot(cam)>0?-1:1;
        var lid=On(f.Hub("Lid",at+side*(turn*.2f)),husk);lid.Hinge=d;lid.Turn.AddRange([(0,0),(open,0),(open+.07f,turn*118),(open+.14f,turn*104),(gone,turn*110)]);
        Piece Ld(Piece p,float from)=>HcSpan(On(p,lid),from,gone,.12f);
        Ld(f.Ovoid("Upper shell",at+up*.06f,d,.42f,1.46f,pod,Surface.Mint),.03f);
        float[] seat=[-.42f,-.12f,.18f,.44f],girth=[.25f,.31f,.28f,.21f];
        for(int i=0;i<4;i++)Ld(f.Ovoid($"Swelling {i}",at+d*seat[i]+up*.14f,up,girth[i]+.1f,.2f,pod.Lerp(shine,.25f),Surface.Mint),.05f+.01f*i).Lavish=i%2==1;
        Brief(f.Light("Springs open",at+up*.1f,2,Colors.White.Lerp(pea,.4f),Surface.Starburst,.8f),open,.2f,.3f);
        // The peas. The hindmost stays in the pod; the other three are shot from the front.
        Pd(f.Ovoid("Pea left behind",at+d*seat[0]+up*.02f,SZ,girth[0],girth[0],pea,Surface.Mint),.1f);
        for(int i=0;i<3;i++){
            int lane=i;float size=girth[3-i],when=shot[i],lands=when+fly;var from=at+d*seat[3-i]+up*.02f;var to=chest-d*.35f+SpScatter(i,.12f);
            HcSpan(On(f.Ovoid($"Pea in the pod {i}",from,SZ,size,size,pea,Surface.Mint),husk),.1f+.02f*i,when,.01f);
            var flying=f.Ovoid($"Pea {i}",from,d,size*1.3f,size*1.5f,i==1?shine:pea,Surface.Mint);flying.Path.AddRange([from,to]);flying.Duration=fly;HcSpan(flying,when,lands,.01f);
            if(i==0)flying.Sparks=(shine,36,1.4f,1.1f);
            var lit=f.Hub($"Pea lamp {i}",from);lit.StartAt=when;lit.Path.AddRange([from,to]);lit.PathAt.AddRange([0,fly]);lit.Duration=fly+.1f;lit.EndAtDuration=true;HcLamp(lit,c,pea,4,2.6f,0,fly+.08f);
            Brief(f.Light($"Pop {i}",at+d*.8f,1.5f,Colors.White.Lerp(pea,.4f),Surface.Starburst,.85f),when-.01f,.14f,.3f).Lavish=i==1;
            var puff=f.Add($"Pop ring {i}",Shape.Torus,at+d*.8f,.2f,.2f,shine,Surface.Plain,Aim(d)+new Vector3(90,0,0),.8f);puff.Thickness=.035f;puff.Segments=20;Brief(puff,when,.24f);puff.GrowTo=3;puff.Travel=d*.5f;puff.Lavish=i==1;
            Brief(f.Streak($"Pea line {i}",from,to,.2f,shine,.6f,Surface.Slipstream),when+.02f,.22f,.5f).Lavish=i!=2;
            HcWake(f,$"Pea air {i}",u=>from.Lerp(to,u),when,fly,2,.5f,shine,dusk);
            // Each pea splits in two on the foe and the halves fall.
            Brief(f.Light($"Struck {i}",to,i==2?3.1f:1.8f,Colors.White.Lerp(pea,.35f),Surface.Starburst,.95f),lands-.02f,.22f,.3f);
            for(int k=-1;k<=1;k+=2){
                var half=f.Ovoid($"Half pea {i}/{k}",to,side*k,size*1.3f,size*.6f,pea,Surface.Mint);
                Arc(half,to,foot+side*(k*(.7f+.2f*i))-d*(.3f*i)+SZ*.07f,.5f,6);Brief(half,lands,.4f);half.SwingDegrees=200*k;half.Lavish=i!=2;
            }
        }
        HcBurst(c,HcWorld(m),born+last,5,16);
        // Pea vine winds up the foe's legs, puts out two leaves and a tendril, and withers.
        var vine=f.Hub("Vine",foot);vine.StartAt=last;vine.Sizes.AddRange([(0,.3f),(.16f,1),(.5f,1),(.72f,.75f)]);HcSpin(vine,SZ,2.4f);
        for(int i=0;i<3;i++){
            var coil=HcSpan(On(f.Add($"Vine coil {i}",Shape.Torus,foot+SZ*(.25f+.38f*i),.6f-.07f*i,.6f-.07f*i,i==1?leaf:stem,Surface.Bark,new(10*(i%2*2-1),8,0)),vine),last+.05f*i,last+.75f,.2f);coil.Thickness=.045f;coil.Segments=24;
            float a=i*2.2f;var out_=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var root=foot+out_*(.6f-.07f*i)+SZ*(.25f+.38f*i);
            HcSpan(On(f.Ovoid($"Vine leaf {i}",root+out_*.2f+SZ*.1f,(SZ+out_*.4f).Normalized(),.34f,.04f,leaf,Surface.Folio),vine),last+.1f+.05f*i,last+.75f,.2f).Lavish=i==2;
        }
        for(int i=0;i<3;i++){var fume=f.Light($"Green dust {i}",chest+SpScatter(i,.35f),1.3f,i==1?shine:dusk,Surface.Smoke,.5f);Brief(fume,last+.06f*i,.75f,.5f);fume.Travel=SZ*.7f;fume.GrowTo=1.8f;fume.Blend=i==1?Blend.Additive:Blend.Alpha;fume.Lavish=i==2;}
        Brief(f.Floor("Sown ground",foot+SZ*.1f,2.4f,pea,Surface.Sundial,.7f),last,.85f,.3f).SpinDegreesPerSecond=70;
        f.Lasts(last+.95f);
        return born+shot[0];
    }
}
