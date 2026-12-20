using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17. This file: the Carrion Kite's turning wing, the Centaur
// Skirmisher's falling arrows, the Grove Dryad's firefly, the Lost Banshee's mask, stolen notes and fleeing ghosts,
// the Jungle Silverback's fists and the Brine Hydra's water lance.
public partial class Valley
{
    static Sculptor[] HandCasts06Table()=>[
        new("kind:27:1:Gust","turning wing",(v,c)=>v.F27HcGust(c),.1f),
        new("kind:28:1:Volley","falling barbed arrows",(v,c)=>v.F28HcBarbedRain(c),.1f),
        new("kind:30:0","firefly",(v,c)=>v.F30HcFirefly(c),.04f),
        new("shelf:hand:kind:32:0","wailing mask",(v,c)=>v.F32HcMask(c),.06f),
        new("kind:32:1:Drain","stolen notes",(v,c)=>v.F32HcEchoTheft(c),.06f),
        new("kind:32:1:Nova","ring of fleeing ghosts",(v,c)=>v.F32HcGhostRing(c),.12f),
        new("shelf:hand:kind:33:1:Roar","pounding fists",(v,c)=>v.F33HcChestBeat(c),0),
        new("kind:34:0","water lance",(v,c)=>v.F34HcWaterLance(c),.05f)];

    // ── Carrion Kite · Gust · turning wing ───────────────────────────────────
    // One grey vulture wing, two bones and six long flight feathers, stands
    // in the air beside the kite and turns about its root like the sail of a
    // mill. Each turn throws a screw of wind down the enemy line, and grey
    // down is left blowing past every foe.
    float F27HcGust(Casting c)
    {
        Color grey=Rgb(.5f,.5f,.52f),dark=Rgb(.24f,.23f,.26f),bone=Rgb(.62f,.58f,.5f),wind=Rgb(.85f,.9f,.92f),dust=Rgb(.4f,.38f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,spin=last-.45f,done=last+.2f;
        c.Beats(formed:born+.32f,act:hit-.45f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        var root=hand+SZ*.9f-ahead*.2f+cam*.3f;
        HcCharge(f,c,hand,grey,wind,spin);
        var sail=f.Hub("Wing",root);
        // It faces the camera and turns twice, slowly then fast.
        sail.Animate=(p,t)=>{float u=Math.Clamp((t-spin)/(done-spin),0,1);var size=p.Node.Scale;p.Node.Basis=new Basis(cam,-.6f+u*u*MathF.Tau*2.2f);p.Node.Scale=size;};
        sail.Sizes.AddRange([(0,.1f),(.3f,1),(done,1.05f),(done+.2f,.2f)]);
        HcLamp(sail,c,wind,6,2.6f,.15f,done);
        Piece S(Piece p,float from)=>HcSpan(On(p,sail),from,done+.2f,.15f);
        var elbow=root+SZ*.75f+across*.2f;var wrist=elbow+SZ*.7f-across*.25f;
        S(f.Limb("Upper bone",root,elbow,.2f,bone,Surface.Ivory),.04f);
        S(f.Limb("Fore bone",elbow,wrist,.16f,bone,Surface.Ivory),.08f);
        S(f.Ovoid("Shoulder",root,cam,.4f,.3f,dark,Surface.Runestone),.02f);
        S(f.Ovoid("Elbow",elbow,cam,.28f,.24f,dark,Surface.Runestone),.06f);
        for(int i=0;i<6;i++){
            float u=i/5f;var from=elbow.Lerp(wrist,u);var out_=(across*(-1f+.5f*u)+SZ*(.25f+.75f*u)).Normalized();
            float length=1.05f+.55f*u;
            S(f.Limb($"Flight feather {i}",from,from+out_*length,.34f-.03f*i,i%2==0?grey:dark,Surface.Mint,kind:Shape.FacetedBlade),.1f+.03f*i);
        }
        for(int i=0;i<4;i++){
            var at=root.Lerp(elbow,.25f+.25f*i)-across*.3f;
            S(f.Ovoid($"Covert {i}",at,cam,.5f-.05f*i,.07f,i%2==0?dark:grey,Surface.Mint),.08f+.03f*i).Lavish=i%2==1;
        }
        // What each turn throws: a screw of wind down the line.
        var far=ahead*(c.Spread+1.4f)+SZ*1.1f;var near=root+ahead*1.2f;
        for(int turn=0;turn<2;turn++){
            float at=spin+.12f+.17f*turn;int lane=turn;
            Vector3 Screw(float u)=>near.Lerp(far,u)+(SZ*MathF.Cos(u*14+lane*3)+across*MathF.Sin(u*14+lane*3))*(.3f+.5f*u);
            HcWake(f,$"Screw {turn}",Screw,at,last-at+.1f,8,1,wind,dust);
            for(int i=0;i<3;i++){
                var whirl=f.Add($"Whirl {turn}/{i}",Shape.Torus,near,.4f,.4f,wind,Surface.Plain,Aim(ahead)+new Vector3(90,0,0),.7f);
                whirl.Thickness=.035f;whirl.Segments=26;whirl.Path.AddRange([near,far]);Brief(whirl,at+.06f*i,last-at+.1f);whirl.GrowTo=3.2f;whirl.Lavish=i!=0;
            }
        }
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);
            HcBurst(c,HcWorld(m),born+last,4,12);
            Brief(f.Light($"Buffeted {m}",chest,2.4f,Colors.White.Lerp(wind,.3f),Surface.Starburst,.9f),last-.02f,.24f,.3f);
            for(int i=0;i<3;i++){
                var blown=f.Streak($"Blown {m}/{i}",chest-ahead*.4f+SZ*(.4f*(i-1)),chest+ahead*2+SZ*(.4f*(i-1)),.4f,wind,.6f,Surface.Slipstream);Brief(blown,last+.03f*i,.35f,.4f);blown.Lavish=i!=1;
                var down=f.Limb($"Down {m}/{i}",chest,chest+SZ*.34f,.14f,i==1?dark:grey,Surface.Mint,kind:Shape.FacetedBlade);
                Arc(down,chest+SpScatter(i+n,.3f),foot+ahead*(1+.4f*i)+SpScatter(i,.6f)+SZ*.1f,.7f,7);Brief(down,last+.03f*i,.6f);down.SwingDegrees=320;down.Lavish=i==2;
            }
            var puff=f.Light($"Blown dust {m}",foot+SZ*.3f,1.3f,dust,Surface.Smoke,.5f);Brief(puff,last,.6f,.5f);puff.Travel=ahead*1.3f+SZ*.4f;puff.GrowTo=1.9f;puff.Blend=Blend.Alpha;
        }
        f.Lasts(last+1.05f);
        return born+spin;
    }

    // ── Centaur Skirmisher · Barbed Rain · falling barbed arrows ─────────────
    // Arrows loosed high come down on the enemy in two flights of three:
    // a shaft, a head with two back-swept barbs and three fletchings each.
    // They strike point first and stand quivering where they land.
    float F28HcBarbedRain(Casting c)
    {
        Color shaft=Rgb(.5f,.36f,.2f),iron=Rgb(.3f,.3f,.33f),fletch=Rgb(.85f,.2f,.15f),glint=Rgb(1,.95f,.8f),dust=Rgb(.42f,.36f,.25f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fall=.24f;
        c.Beats(formed:born+.3f,act:hit-.46f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        HcCharge(f,c,hand,fletch,glint,last-.5f);
        // The loosing: three quick streaks up and out of sight, and the twang.
        for(int i=0;i<3;i++){
            var up=f.Streak($"Loosed {i}",hand,hand+ahead*(1.4f+.3f*i)+SZ*4.2f,.16f,glint,.7f,Surface.Slipstream);Brief(up,last-.5f+.04f*i,.22f,.4f);
        }
        Brief(f.Light("Twang",hand,1.8f,glint,Surface.Starburst,.85f),last-.52f,.2f,.3f);
        for(int wave=0;wave<2;wave++)for(int i=0;i<3;i++){
            int m=c.Marks[(i+wave)%c.Marks.Length];var foot=HcFoot(c,m);
            float land=wave==0?last-.2f+.04f*i:last+.04f*i,go=land-fall,stay=land+.55f;
            // Each comes down steeply from the caster's side and stands in the foe or in the ground beside it.
            var point=wave==1?HcChest(c,m)+SpScatter(i,.2f):foot+SpScatter(i+wave*3,.9f)+SZ*.05f;
            var down=(-SZ+ahead*.38f+left*(.12f*(i-1))).Normalized();var from=point-down*4.2f;
            var rest=point-down*.55f;
            var arrow=f.Hub($"Arrow {wave}/{i}",rest);arrow.StartAt=go;
            arrow.Path.AddRange([from,rest,rest]);arrow.PathAt.AddRange([0,fall,stay-go]);arrow.Sizes.Add((0,1.9f));
            // The quiver: it rocks about its point and settles.
            arrow.Hinge=left;arrow.Turn.AddRange([(0,0),(fall,0),(fall+.05f,9),(fall+.11f,-6),(fall+.18f,4),(fall+.26f,0)]);
            Piece A(Piece p)=>HcSpan(On(p,arrow),go,stay,.2f);
            A(f.Limb($"Shaft {wave}/{i}",rest-down*.75f,rest+down*.45f,.16f,shaft,Surface.Plank));
            A(f.Limb($"Head {wave}/{i}",rest+down*.3f,rest+down*.66f,.3f,iron,Surface.Runestone,kind:Shape.Cone));
            for(int k=-1;k<=1;k+=2)A(f.Limb($"Barb {wave}/{i}/{k}",rest+down*.42f,rest+down*.14f+left*(k*.24f),.14f,iron,Surface.Runestone,kind:Shape.Cone)).Lavish=k>0;
            for(int k=0;k<3;k++){
                float a=k*MathF.Tau/3;var radial=left*MathF.Cos(a)+down.Cross(left).Normalized()*MathF.Sin(a);
                A(f.Ovoid($"Fletching {wave}/{i}/{k}",rest-down*.62f+radial*.14f,down.Cross(radial).Normalized(),.46f,.05f,fletch,Surface.Folio)).Lavish=k==2;
            }
            var trace=f.Streak($"Fall {wave}/{i}",from,rest,.2f,glint,.6f,Surface.Slipstream);Brief(trace,go+.02f,.3f,.5f);trace.Lavish=i!=1;
            if(wave==1||i==0)HcBurst(c,wave==1?HcWorld(m):Places[m]+Vector3.Up*.2f,born+land,wave==1?4:2,wave==1?12:6);
            Brief(f.Light($"Struck {wave}/{i}",point,wave==1?2.2f:1.4f,Colors.White.Lerp(fletch,.3f),Surface.Starburst,.9f),land-.02f,.22f,.3f);
            if(wave==0){
                var kick=f.Light($"Kicked up {i}",point+SZ*.2f,1,dust,Surface.Smoke,.5f);Brief(kick,land,.5f,.5f);kick.Travel=SZ*.4f;kick.GrowTo=1.7f;kick.Blend=Blend.Alpha;
                var ring=f.Floor($"Arrow ring {i}",point+SZ*.06f,.7f,dust,Surface.Wave,.8f);ring.Blend=Blend.Alpha;Brief(ring,land,.4f,.4f);ring.GrowTo=2.2f;ring.Lavish=i!=1;
            }
        }
        HcLamp(f.Hub("Rain lamp",SZ*1.5f),c,glint,8,2.6f,last-.24f,last+.2f);
        foreach(int m in c.Marks)Brief(f.Floor($"Pinned {m}",HcFoot(c,m)+SZ*.1f,2.3f,fletch,Surface.Fracture,.75f),last,.8f,.3f);
        f.Lasts(last+1.05f);
        return born+last-.5f;
    }

    // ── Grove Dryad · Spark · firefly ────────────────────────────────────────
    // The dryad flicks a twig with two leaves on it and a firefly leaves the
    // tip: a dark head and thorax, a lit yellow tail, feelers and four
    // beating wings. It wanders to the target in loops, circles it once and
    // goes off in a burst of lesser lights.
    float F30HcFirefly(Casting c)
    {
        Color tail=Rgb(1,.9f,.25f),shell=Rgb(.14f,.1f,.06f),wingc=Rgb(.8f,.95f,.85f),leaf=Rgb(.35f,.72f,.25f),twig=Rgb(.4f,.28f,.16f),dusk=Rgb(.3f,.34f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.3f,go=last-fly;
        c.Beats(formed:born+.26f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        HcCharge(f,c,hand,tail,wingc,go);
        // The wand.
        var grip=hand-ahead*.7f-SZ*.3f;
        var wand=f.Hub("Wand",grip);wand.Hinge=left;wand.Turn.AddRange([(0,-40),(go-.08f,-48),(go+.03f,18),(go+.25f,0)]);
        HcSpan(On(f.Limb("Twig",grip,hand-ahead*.05f,.07f,twig,Surface.Bark),wand),.02f,go+.35f,.2f);
        for(int k=-1;k<=1;k+=2)HcSpan(On(f.Ovoid($"Wand leaf {k}",hand-ahead*.3f+left*(k*.16f)+SZ*.1f,(SZ+left*(k*.6f)).Normalized(),.34f,.05f,leaf,Surface.Mint),wand),.05f,go+.35f,.2f);
        // The firefly's road: loops that close on the target, then one turn round it.
        Vector3 Road(float u)=>hand.Lerp(chest,u)+(SZ*MathF.Sin(u*MathF.Tau*2)+left*MathF.Cos(u*MathF.Tau*2))*(.55f*(1-u))+SZ*(.5f*MathF.Sin(u*MathF.PI));
        var bug=HcRide(f,"Firefly",Road,.06f,go,fly,ahead);
        bug.Sizes.AddRange([(0,.1f),(.16f,1.5f),(go-.06f,1.6f),(last-.06f,1.9f)]);
        HcLamp(bug,c,tail,5.5f,3.6f,.08f,last-.06f);
        Piece B(Piece p,float from=.06f)=>HcSpan(On(p,bug),from,last,.03f);
        B(f.Ovoid("Head",hand+ahead*.3f,ahead,.16f,.16f,shell,Surface.Runestone));
        B(f.Ovoid("Thorax",hand+ahead*.12f,ahead,.24f,.28f,shell,Surface.Runestone));
        var lamp=B(f.Ovoid("Lit tail",hand-ahead*.2f,ahead,.3f,.46f,tail,Surface.Plasma,.95f),.08f);lamp.Sparks=(tail,36,1.3f,1.1f);
        B(f.Light("Tail glow",hand-ahead*.2f,1.5f,tail,Surface.Corona,.6f),.1f);
        for(int k=-1;k<=1;k+=2){
            B(f.Limb($"Feeler {k}",hand+ahead*.36f+left*(k*.04f),hand+ahead*.62f+left*(k*.16f)+SZ*.1f,.025f,shell,Surface.Runestone),.1f);
            for(int e=0;e<2;e++){
                var beat=On(f.Hub($"Wing {k}/{e}",hand+ahead*(.12f-.12f*e)+SZ*.1f),bug);beat.Hinge=ahead;
                for(int j=0;j<=16;j++)beat.Turn.Add((j*.04f,k*(j%2==0?55:-20)));
                HcSpan(On(f.Ovoid($"Wing pane {k}/{e}",hand+ahead*(.1f-.14f*e)+left*(k*(.3f-.05f*e))+SZ*.1f,SZ,.5f-.1f*e,.03f,wingc,Surface.Plasma,.6f),beat),.08f,last,.03f);
            }
        }
        HcWake(f,"Firefly trail",Road,go,fly,7,.6f,tail,dusk);
        HcBurst(c,HcWorld(m),born+last,4,14);
        Brief(f.Light("Flash",chest,3,Colors.White.Lerp(tail,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        // Six lesser lights wander off from the burst, each on its own loop.
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6,big=.3f+.2f*MathF.Abs(MathF.Sin(i*1.9f));
            var spark=f.Ovoid($"Lesser light {i}",chest,SZ,big*.5f,big*.6f,tail,Surface.Plasma,.95f);
            for(int j=0;j<=10;j++){float v=j/10f,r=1.3f*v;spark.Path.Add(chest+new Vector3(r*MathF.Cos(a+v*3),r*MathF.Sin(a+v*3),.5f*MathF.Sin(v*9+i)+.4f*v));}
            Brief(spark,last+.02f*i,.6f);spark.Lavish=i%2==1;
            var halo=f.Light($"Lesser glow {i}",chest,big*2,tail,Surface.Corona,.6f);halo.Path.AddRange(spark.Path);Brief(halo,last+.02f*i,.6f);halo.Lavish=true;
        }
        var ring=f.Add("Pollen ring",Shape.Torus,chest,.45f,.45f,tail,Surface.Plain,default,.8f);ring.Thickness=.045f;ring.Segments=26;Brief(ring,last,.34f);ring.GrowTo=3.2f;
        Brief(f.Floor("Glade light",foot+SZ*.1f,2.3f,tail,Surface.Corona,.6f),last,.8f,.4f);
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Lost Banshee · Hex · wailing mask ────────────────────────────────────
    // A white mask with slanted empty eyes and a long mouth, ringed in teal
    // flame and trailing three tatters of shroud, flies wailing at the
    // target. Its jaw drops as it comes and it leaves the foe burning teal.
    float F32HcMask(Casting c)
    {
        Color white=Rgb(.64f,.65f,.66f),hollow=Rgb(.03f,.05f,.06f),teal=Rgb(.2f,.9f,.8f),pale=Rgb(.75f,1,.95f),shroud=Rgb(.4f,.5f,.52f),murk=Rgb(.06f,.25f,.24f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.26f,go=last-fly;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var face=(ahead*.6f+cam*.8f).Normalized();var wide=HcAcross(face);
        var course=HcBend(hand,chest-ahead*.3f,SZ*.5f+cam*.4f);
        HcCharge(f,c,hand,teal,pale,go);
        var mask=HcRide(f,"Mask",course,.05f,go,fly);
        mask.Sizes.AddRange([(0,.1f),(.22f,1.1f),(go-.05f,1.2f),(last-.05f,1.6f)]);
        HcLamp(mask,c,teal,5.5f,3.4f,.1f,last-.05f);
        Piece K(Piece p,float from=.05f)=>HcSpan(On(p,mask),from,last,.03f);
        K(f.Ovoid("Face",hand,face,.9f,.3f,white,Surface.Ivory));
        K(f.Ovoid("Brow",hand+SZ*.3f-face*.04f,face,.7f,.28f,white,Surface.Ivory),.07f);
        for(int k=-1;k<=1;k+=2){
            K(f.Ovoid($"Eye {k}",hand+face*.14f+wide*(k*.2f)+SZ*.14f,(face+wide*(k*.2f)).Normalized(),.24f,.08f,hollow,Surface.Runestone),.09f);
            K(f.Light($"Eye fire {k}",hand+face*.2f+wide*(k*.2f)+SZ*.14f,.26f,teal,Surface.Corona,.9f),.12f);
        }
        var jaw=On(f.Hub("Jaw",hand-SZ*.2f),mask);jaw.Hinge=wide;jaw.Turn.AddRange([(0,0),(go-.05f,0),(go+.05f,-22),(last-.05f,-34)]);
        HcSpan(On(f.Ovoid("Chin",hand-SZ*.42f+face*.02f,face,.52f,.26f,white,Surface.Ivory),jaw),.07f,last,.03f);
        K(f.Ovoid("Mouth",hand-SZ*.26f+face*.15f,SZ,.2f,.5f,hollow,Surface.Runestone),.09f);
        for(int i=0;i<5;i++){
            float a=-.9f+i*.45f;var dir=SZ*MathF.Cos(a)+wide*MathF.Sin(a);
            var lick=K(f.Limb($"Teal flame {i}",hand+dir*.36f-face*.08f,hand+dir*(.85f+.2f*(i%2))-face*.2f,.3f,i%2==0?teal:pale,Surface.Plasma,.75f,Shape.Cone),.1f+.02f*i);
            lick.UvScroll=new(0,3);lick.FlashEvery=.13f+.02f*i;lick.FlashOn=.11f;lick.Lavish=i%2==1;
            if(i==2)lick.Sparks=(pale,36,1.5f,1.1f);
        }
        for(int i=0;i<3;i++)K(f.Limb($"Tatter {i}",hand-face*.2f+wide*(.3f*(i-1))-SZ*.2f,hand-face*(1.1f+.25f*(i%2))+wide*(.42f*(i-1))-SZ*.5f,.34f,shroud,Surface.Folio,kind:Shape.Cone),.08f+.02f*i).Lavish=i==1;
        HcWake(f,"Wail",course,go,fly,6,1,pale,murk);
        HcBurst(c,HcWorld(m),born+last,5,16);
        Brief(f.Light("Through",chest,3,Colors.White.Lerp(teal,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        for(int i=0;i<3;i++){
            var wail=f.Add($"Wail ring {i}",Shape.Torus,chest,.4f,.4f,i==1?pale:teal,Surface.Plain,Aim(ahead)+new Vector3(90,0,0),.8f);
            wail.Thickness=.04f;wail.Segments=26;Brief(wail,last+.05f*i,.34f);wail.GrowTo=3.4f;wail.Travel=ahead*.8f;wail.Lavish=i!=0;
        }
        for(int i=0;i<4;i++){
            var at=chest+SpScatter(i,.34f)-SZ*.3f;
            var fire=f.Limb($"Teal fire {i}",at,at+SZ*(.8f+.2f*(i%2)),.34f,i%2==0?teal:pale,Surface.Plasma,.7f,Shape.Cone);
            HcGrow(fire,last+.04f*i,.1f,last+.75f,.3f);fire.UvScroll=new(0,3);fire.FlashEvery=.15f;fire.FlashOn=.12f;fire.Lavish=i==3;
        }
        Brief(f.Floor("Haunted",foot+SZ*.1f,2.4f,teal,Surface.Sundial,.8f),last,.85f,.3f).SpinDegreesPerSecond=-100;
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Lost Banshee · Echo Theft · stolen notes ─────────────────────────────
    // The banshee opens a funnel of pale mist at her mouth. Three notes are
    // drawn out of the target, a single, a pair on one beam and a held note
    // under its arc, and wind across into the funnel, shrinking as they go.
    float F32HcEchoTheft(Casting c)
    {
        Color mist=Rgb(.75f,.9f,.92f),note=Rgb(.85f,.5f,1),pale=Rgb(.95f,.85f,1),deep=Rgb(.2f,.12f,.35f),teal=Rgb(.2f,.85f,.8f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,open=last-.42f,home=last+.55f,gone=home+.2f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);var throat=SpMouth(c)+ahead*.5f;
        HcCharge(f,c,hand,teal,pale,open);
        HcLamp(f.Hub("Throat lamp",throat),c,mist,5,2.6f,open,gone);
        // The funnel: three hoops that narrow toward the mouth inside a cone of mist.
        var cone=f.Limb("Funnel",throat+ahead*1.3f,throat-ahead*.2f,1.5f,mist,Surface.Plasma,.4f,Shape.Cone);cone.UvScroll=new(0,-2.5f);HcGrow(cone,open,.14f,gone,.2f);
        for(int i=0;i<3;i++){
            var lip=f.Add($"Funnel hoop {i}",Shape.Torus,throat+ahead*(.25f+.45f*i),.2f+.22f*i,.2f+.22f*i,i==1?pale:mist,Surface.Mint,Aim(ahead)+new Vector3(90,0,0));
            lip.Thickness=.04f;lip.Segments=24;lip.SpinDegreesPerSecond=i%2==0?260:-200;HcGrow(lip,open+.04f*i,.12f,gone,.2f);
        }
        Brief(f.Streak("Pull",throat+ahead*1.2f,chest,.2f,mist,.5f,Surface.Slipstream),open+.1f,last-open+.5f,.6f);
        HcBurst(c,HcWorld(m),born+last,5,14);
        Brief(f.Light("Robbed",chest,3,Colors.White.Lerp(note,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        Brief(f.Floor("Silenced",foot+SZ*.1f,2.4f,note,Surface.Accretion,.75f),last,.9f,.3f).SpinDegreesPerSecond=-170;
        var lean=(SZ+across*.25f).Normalized();
        for(int i=0;i<3;i++){
            int lane=i;float off=last+.07f*i,over=.4f+.04f*i,big=i==1?1.3f:1;
            var bend=SZ*(1-.3f*i)+cam*(.5f*(i-1));
            Vector3 Where(float t)=>chest.Lerp(throat+ahead*.3f,Math.Min(1,t/over))+bend*MathF.Sin(Math.Min(1,t/over)*MathF.PI)+SZ*(.12f*MathF.Sin(t*18+lane*2));
            var carried=HcTour(f,$"Note {i}",Where,off,off+over+.04f);
            carried.Sizes.AddRange([(0,.3f*big),(.08f,big*1.3f),(over*.7f,big),(over+.04f,.1f)]);
            Piece N(Piece p)=>HcSpan(On(p,carried),off,off+over+.04f,.04f);
            N(f.Ovoid($"Head {i}",chest,(SZ*.8f+across*.6f).Normalized(),.36f,.24f,note,Surface.Mint));
            if(i!=2)N(f.Limb($"Stem {i}",chest+across*.15f,chest+across*.15f+lean*.8f,.06f,note,Surface.Mint));
            if(i==0)N(f.Limb("Flag",chest+across*.15f+lean*.8f,chest+across*.52f+lean*.42f,.16f,note,Surface.Mint,kind:Shape.Cone));
            if(i==1){
                N(f.Ovoid("Second head",chest+across*.58f-SZ*.05f,(SZ*.8f+across*.6f).Normalized(),.32f,.22f,note,Surface.Mint));
                N(f.Limb("Second stem",chest+across*.72f-SZ*.05f,chest+across*.72f+lean*.76f,.06f,note,Surface.Mint));
                N(f.Limb("Beam",chest+across*.15f+lean*.8f,chest+across*.72f+lean*.76f,.11f,note,Surface.Mint));
            }
            if(i==2){
                // The held note: an open head under an arc with a dot.
                var arcTop=chest+SZ*.55f;
                for(int j=0;j<4;j++){float a0=-1+j*.5f,a1=-1+(j+1)*.5f;N(f.Limb($"Hold arc {j}",arcTop+across*(.4f*MathF.Sin(a0))+SZ*(.2f*MathF.Cos(a0)-.2f),arcTop+across*(.4f*MathF.Sin(a1))+SZ*(.2f*MathF.Cos(a1)-.2f),.06f,note,Surface.Mint));}
                N(f.Ovoid("Hold dot",arcTop-SZ*.12f,cam,.1f,.08f,note,Surface.Mint));
            }
            N(f.Light($"Note glow {i}",chest,1.2f,pale,Surface.Corona,.55f)).Sparks=i==1?(pale,36,1.2f,1.1f):null;
            if(i==1)HcLamp(carried,c,note,4.5f,2.6f,.02f,over);
            HcWake(f,$"Note trail {i}",u=>Where(u*over),off,over,4,.6f,pale,deep);
        }
        Brief(f.Light("Swallowed",throat,2.6f,Colors.White.Lerp(mist,.4f),Surface.Starburst,.85f),home-.04f,.28f,.3f);
        f.Lasts(last+1.05f);
        return born+open;
    }

    // ── Lost Banshee · Nova · ring of fleeing ghosts ─────────────────────────
    // A knot of pale cloth is thrown into the middle of the enemy and comes
    // undone in a scream: six shrouded ghosts, each a head with a dark
    // mouth, two arms and a trailing winding-sheet, rush outward through
    // the foes in every direction.
    float F32HcGhostRing(Casting c)
    {
        Color sheet=Rgb(.6f,.6f,.66f),violet=Rgb(.65f,.4f,1),hollow=Rgb(.05f,.03f,.08f),pale=Rgb(.9f,.85f,1),murk=Rgb(.2f,.12f,.35f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.26f,go=last-.5f,land=go+fly,flee=.34f,done=land+flee+.2f;
        c.Beats(formed:born+.3f,act:hit-.24f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var heart=SZ*1;var course=HcLob(hand,heart,1.3f);
        HcCharge(f,c,hand,violet,pale,go);
        var knot=HcRide(f,"Knot",course,.05f,go,fly);HcSpin(knot,SZ,12);
        knot.Sizes.AddRange([(0,.1f),(.2f,1),(fly+go-.05f-.04f,1.2f),(fly+go-.05f,.1f)]);
        HcLamp(knot,c,violet,6,3.2f,.1f,land-.05f);
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4;var dir=new Vector3(MathF.Cos(a),MathF.Sin(a),.3f*(i%2*2-1));
            HcSpan(On(f.Ovoid($"Knot fold {i}",hand+dir*.16f,dir,.42f,.6f,i%2==0?sheet:pale,Surface.Folio),knot),.05f+.03f*i,land,.03f);
            HcSpan(On(f.Limb($"Knot end {i}",hand+dir*.3f,hand+dir*.85f-SZ*.2f,.2f,sheet,Surface.Folio,kind:Shape.Cone),knot),.08f+.03f*i,land,.03f).Lavish=i%2==1;
        }
        HcWake(f,"Knot wake",course,go,fly,6,1,pale,murk);
        HcBurst(c,c.Centre+Vector3.Up*1,born+land,7,26);
        Brief(f.Light("Scream",heart,4.4f,Colors.White.Lerp(violet,.3f),Surface.Starburst,.95f),land-.02f,.3f,.3f);
        var wave=f.Add("Ghost front",Shape.Torus,heart-SZ*.8f,.6f,.6f,violet,Surface.Plain,default,.8f);wave.Thickness=.03f;wave.Segments=40;Brief(wave,land,.5f);wave.GrowTo=(c.Spread+2)/.6f;
        Brief(f.Floor("Haunted ground",SZ*.09f,c.Spread*2+2.6f,violet,Surface.Sundial,.6f),land+.04f,1,.3f).SpinDegreesPerSecond=60;
        HcLamp(f.Hub("Scream lamp",heart),c,violet,9,3.4f,land,done);
        // Six ghosts of unequal size. Those nearest a foe are sent through it.
        int ghosts=6;
        for(int g=0;g<ghosts;g++){
            int lane=g;float a=g*MathF.Tau/ghosts+.3f,big=.85f+.4f*MathF.Abs(MathF.Sin(g*2.3f)),far=c.Spread+2.4f;
            var dir=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            if(g<c.Marks.Length){var flat=HcFoot(c,c.Marks[g]);flat.Z=0;if(flat.Length()>.4f)dir=flat.Normalized();}
            var out_=dir;var side=new Vector3(-out_.Y,out_.X,0);
            Vector3 Where(float t)=>heart+out_*(far*MathF.Min(1,t/flee))+side*(.35f*MathF.Sin(t*16+lane))+SZ*(.25f*MathF.Sin(t*11+lane));
            var ghost=HcTour(f,$"Ghost {g}",Where,land,land+flee+.15f);
            ghost.Sizes.AddRange([(0,.2f*big),(.07f,big),(flee,big*1.1f),(flee+.15f,.2f*big)]);
            Piece G(Piece p)=>HcSpan(On(p,ghost),land,land+flee+.15f,.1f);
            // A figure, not a cone: a hooded head, shoulders, a body, and a sheet that ends in three rags of
            // unequal length. It leans into its flight with its arms out before it.
            var trail=(-out_*.85f-SZ*.5f).Normalized();var neck=heart+out_*.2f;
            G(f.Ovoid($"Ghost hood {g}",neck+out_*.14f+SZ*.3f,(out_+SZ*.5f).Normalized(),.7f,.8f,sheet,Surface.Folio));
            G(f.Ovoid($"Ghost face {g}",neck+out_*.36f+SZ*.24f,out_,.44f,.3f,pale,Surface.Folio));
            G(f.Ovoid($"Ghost mouth {g}",neck+out_*.52f+SZ*.12f,out_,.2f,.1f,hollow,Surface.Runestone));
            G(f.Ovoid($"Ghost shoulders {g}",neck+trail*.2f,side,.6f,1,sheet,Surface.Folio));
            G(f.Ovoid($"Ghost body {g}",neck+trail*.75f,trail,.8f,1.2f,g%2==0?sheet:pale,Surface.Folio));
            for(int r=0;r<3;r++){
                var from=neck+trail*1.15f+side*(.26f*(r-1));
                var rag=On(f.Hub($"Rag {g}/{r}",from),ghost);rag.StartAt=land;rag.Hinge=side;
                for(int j=0;j<=6;j++)rag.Turn.Add((j*.08f,(j+r)%2==0?-14:14));
                HcSpan(On(f.Limb($"Rag sheet {g}/{r}",from,from+trail*(.6f+.35f*((r+g)%3))+side*(.2f*(r-1)),.44f-.08f*r,r==1?pale:sheet,Surface.Folio,kind:Shape.Cone),rag),land,land+flee+.15f,.1f).Lavish=r==2&&g%2==1;
            }
            for(int k=-1;k<=1;k+=2){
                var shoulder=neck+trail*.15f+side*(k*.42f);var wrist=neck+out_*.8f+side*(k*.5f)+SZ*.1f;
                G(f.Limb($"Ghost arm {g}/{k}",shoulder,wrist,.16f,sheet,Surface.Folio));
                G(f.Ovoid($"Ghost hand {g}/{k}",wrist+out_*.1f,out_,.22f,.26f,pale,Surface.Folio)).Lavish=k>0;
                G(f.Light($"Ghost eye {g}/{k}",neck+out_*.5f+side*(k*.11f)+SZ*.32f,.2f,violet,Surface.Corona,.95f)).Lavish=g%2==1;
            }
            if(g%2==0)HcWake(f,$"Flight {g}",u=>Where(u*flee),land,flee,4,.9f,pale,murk);
        }
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);
            HcBurst(c,HcWorld(m),born+last,5,16);
            Brief(f.Light($"Passed through {m}",chest,2.6f,Colors.White.Lerp(violet,.35f),Surface.Starburst,.95f),last-.02f,.24f,.3f);
            for(int i=0;i<3;i++){
                var chill=f.Light($"Grave cold {m}/{i}",chest+SpScatter(i+n,.35f),1.4f,i==1?pale:violet,Surface.Smoke,.5f);Brief(chill,last+.05f*i,.75f,.5f);chill.Travel=SZ*.7f;chill.GrowTo=1.8f;chill.Lavish=i==2;
            }
            Brief(f.Streak($"After-image {m}",chest-SZ*.4f,chest+SZ*1.5f,.7f,pale,.45f),last,.5f,.6f);
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Jungle Silverback · Chest Beat · pounding fists ──────────────────────
    // Two great silver fists, four knuckled fingers and a thumb each, hang
    // either side of the gorilla and pound in toward its chest, left, right
    // and both together. Each blow sends out a ring, and a small silver
    // fist punches up from the ground beside every ally.
    float F33HcChestBeat(Casting c)
    {
        Color silver=Rgb(.6f,.62f,.66f),shade=Rgb(.3f,.31f,.35f),gold=Rgb(1,.85f,.5f),dust=Rgb(.42f,.38f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,done=last+.4f;
        c.Beats(formed:born+.34f,act:hit-.5f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        var self=W(c.Source-c.Centre);var heart=self+SZ*1.2f+cam*.5f;
        float[] beats=[last-.5f,last-.27f,last];
        HcLamp(f.Hub("Chest lamp",heart),c,gold,7,3,beats[0]-.05f,done);
        for(int k=-1;k<=1;k+=2){
            var out_=heart+across*(k*1.7f);var struck=heart+across*(k*.55f);
            var fist=f.Hub($"Fist {k}",out_);
            // Left alone, right alone, then both.
            float mine=k<0?beats[0]:beats[1];
            fist.Path.AddRange([out_,out_,struck,out_,out_,struck,out_]);fist.PathAt.AddRange([0,mine-.09f,mine,mine+.12f,beats[2]-.09f,beats[2],beats[2]+.14f]);
            fist.Sizes.AddRange([(0,.1f),(.3f,1.25f),(done,1.25f),(done+.2f,.3f)]);
            Piece F(Piece p,float from)=>HcSpan(On(p,fist),from,done+.2f,.15f);
            var inward=-across*k;
            F(f.Ovoid($"Back of hand {k}",out_,inward,.9f,.7f,silver,Surface.Runestone),.05f);
            F(f.Limb($"Wrist {k}",out_-inward*.3f,out_-inward*1,.6f,shade,Surface.Runestone),.05f);
            for(int i=0;i<4;i++){
                var at=out_+inward*.38f+SZ*(.34f-.22f*i);
                F(f.Ovoid($"Knuckle {k}/{i}",at,SZ,.3f,.24f,silver,Surface.Runestone),.08f+.02f*i);
                F(f.Limb($"Finger {k}/{i}",at+inward*.05f,at-inward*.18f+cam*.26f,.22f,shade,Surface.Runestone),.1f+.02f*i).Lavish=i%2==1;
            }
            F(f.Limb($"Thumb {k}",out_+SZ*.4f,out_+inward*.3f+SZ*.5f+cam*.2f,.26f,silver,Surface.Runestone),.1f);
        }
        for(int b=0;b<3;b++){
            HcBurst(c,c.Source+Vector3.Up*1.2f,born+beats[b],b==2?5:3,b==2?14:0);
            Brief(f.Light($"Thump {b}",heart,b==2?3.6f:2.4f,Colors.White.Lerp(gold,.4f),Surface.Starburst,.9f),beats[b]-.02f,.24f,.3f);
            var ring=f.Add($"Thump ring {b}",Shape.Torus,heart,.5f,.5f,b==2?gold:silver,Surface.Plain,Aim(cam)+new Vector3(90,0,0),.8f);ring.Thickness=.035f;ring.Segments=32;Brief(ring,beats[b],.4f);ring.GrowTo=b==2?6:4;
            var shake=f.Floor($"Thump ground {b}",self+SZ*.1f,2.4f,silver,Surface.Wave,.7f);Brief(shake,beats[b]+.02f,.5f,.3f);shake.GrowTo=3+b;shake.Lavish=b<2;
        }
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m)+cam*1;float land=last+.04f*n,tall=SpEyes(m)+.3f;
            var punch=f.Hub($"Small fist {m}",foot+SZ*tall);punch.StartAt=land-.12f;
            punch.Path.AddRange([foot-SZ*.5f,foot+SZ*tall,foot+SZ*(tall-.15f),foot+SZ*(tall-.15f)]);punch.PathAt.AddRange([0,.12f,.22f,.8f]);
            Piece P(Piece p)=>HcSpan(On(p,punch),land-.12f,land+.7f,.2f);
            var top=foot+SZ*tall;
            P(f.Limb($"Forearm {m}",top-SZ*1.1f,top-SZ*.25f,.34f,shade,Surface.Runestone));
            P(f.Ovoid($"Fist {m}",top,SZ,.56f,.5f,silver,Surface.Runestone));
            for(int i=0;i<4;i++)P(f.Ovoid($"Small knuckle {m}/{i}",top+SZ*.2f+across*(.16f*(i-1.5f)),SZ,.18f,.16f,silver,Surface.Runestone)).Lavish=i%2==1;
            P(f.Limb($"Small thumb {m}",top-SZ*.05f+cam*.24f-across*.2f,top+SZ*.12f+cam*.26f+across*.12f,.16f,silver,Surface.Runestone));
            HcBurst(c,Places[m]+Vector3.Up*.3f,born+land,3,10);
            Brief(f.Light($"Raised {m}",top,2.2f,Colors.White.Lerp(gold,.4f),Surface.Starburst,.85f),land-.02f,.24f,.3f);
            var crack=f.Floor($"Broken ground {m}",foot+SZ*.1f,1.6f,dust,Surface.Fracture,.85f);crack.Blend=Blend.Alpha;Brief(crack,land-.1f,.85f,.6f);
            for(int i=0;i<3;i++){var clod=f.Ovoid($"Clod {m}/{i}",foot,SZ,.16f,.14f,dust,Surface.Masonry);Arc(clod,foot+SZ*.1f,foot+SpScatter(i+n,.9f)+SZ*.05f,.6f,6);Brief(clod,land-.1f+.02f*i,.45f);clod.Lavish=i!=0;}
            var heartened=f.Light($"Emboldened {m}",HcFoot(c,m)+SZ*1,1.8f,gold,Surface.Corona,.55f);Brief(heartened,land+.1f,.6f,.6f);heartened.Travel=SZ*.6f;heartened.Sparks=(gold,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+beats[0];
    }

    // ── Brine Hydra · Spark · water lance ────────────────────────────────────
    // The hydra spits a lance of water: a long tapering body wound with four
    // hoops, turning as it flies, with a bulb of foam at its tail. It
    // drives into the target and goes up in a column of spray.
    float F34HcWaterLance(Casting c)
    {
        Color water=Rgb(.12f,.62f,.7f),lit=Rgb(.6f,.92f,.96f),foam=Rgb(.62f,.64f,.64f),deep=Rgb(.04f,.24f,.36f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.24f,go=last-fly;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var mouth=SpMouth(c)+ahead*.5f;
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var way=(chest-mouth).Normalized();
        var course=HcBend(mouth,chest-way*.6f,SZ*.3f);
        HcCharge(f,c,hand,water,lit,go);
        var lance=HcRide(f,"Lance",course,.06f,go,fly,way,16);
        lance.Sizes.AddRange([(0,.1f),(.2f,1),(go-.06f,1.1f),(last-.06f,1.35f)]);
        HcLamp(lance,c,water,5.5f,3.2f,.1f,last-.06f);
        Piece L(Piece p,float from=.06f)=>HcSpan(On(p,lance),from,last,.03f);
        L(f.Limb("Point",mouth-way*.2f,mouth+way*1.5f,.5f,water,Surface.Mint,kind:Shape.Cone));
        L(f.Limb("Butt",mouth-way*.1f,mouth-way*.8f,.46f,deep,Surface.Mint,kind:Shape.Cone),.08f);
        var skin=L(f.Limb("Sheen",mouth-way*.3f,mouth+way*1.55f,.62f,lit,Surface.Plasma,.4f,Shape.Cone),.1f);skin.UvScroll=new(0,3);skin.Sparks=(lit,36,1.6f,1.1f);
        for(int i=0;i<4;i++){
            var hoop=L(f.Add($"Wound hoop {i}",Shape.Torus,mouth+way*(-.1f+.34f*i),.28f-.05f*i,.28f-.05f*i,lit,Surface.Mint,Aim(way)+new Vector3(90+12,0,0)),.1f+.02f*i);
            hoop.Thickness=.05f;hoop.Segments=20;
        }
        for(int i=0;i<3;i++)L(f.Ovoid($"Tail foam {i}",mouth-way*(.7f+.16f*i)+SpScatter(i,.14f),SZ,.34f-.07f*i,.3f-.06f*i,foam,Surface.Ivory),.1f).Lavish=i==2;
        HcWake(f,"Lance spray",course,go,fly,6,.9f,lit,deep);
        HcBurst(c,HcWorld(m),born+last,5,20);
        Brief(f.Light("Driven in",chest,3,Colors.White.Lerp(water,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        // The column: a spout up through the foe, a head of foam on it and drops falling round.
        var spout=f.Limb("Spout",foot+SZ*(SpEyes(m)+1),foot+SZ*.1f,1,water,Surface.Mint,kind:Shape.Cone);HcGrow(spout,last,.1f,last+.4f,.2f);
        var veil=f.Limb("Spout sheen",foot+SZ*(SpEyes(m)+1.1f),foot+SZ*.1f,1.25f,lit,Surface.Plasma,.4f,Shape.Cone);HcGrow(veil,last,.1f,last+.45f,.25f);veil.UvScroll=new(0,-3);
        for(int i=0;i<3;i++){var cap=f.Ovoid($"Spout head {i}",foot+SZ*(SpEyes(m)+.9f)+SpScatter(i,.22f),SZ,.5f-.1f*i,.4f-.08f*i,foam,Surface.Ivory);HcGrow(cap,last+.05f,.1f,last+.4f,.2f);cap.Lavish=i==2;}
        for(int i=0;i<7;i++){
            float a=i*MathF.Tau/7;var drop=f.Ovoid($"Drop {i}",chest,SZ,.14f,.24f,i%2==0?water:lit,Surface.Mint);
            Arc(drop,foot+SZ*(SpEyes(m)+.8f),foot+new Vector3(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.05f),.6f,7);Brief(drop,last+.08f+.01f*i,.42f);drop.Lavish=i%2==1;
        }
        Brief(f.Floor("Brine pool",foot+SZ*.1f,2.5f,water,Surface.Accretion,.8f),last,.85f,.3f).SpinDegreesPerSecond=70;
        var wet=f.Floor("Soaked",foot+SZ*.08f,3,deep,Surface.Veil,.55f);wet.Blend=Blend.Alpha;Brief(wet,last,.85f,.4f);
        f.Lasts(last+.95f);
        return born+go;
    }
}
