using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17, in place of casts whose subject another cast in play
// already had (rule 7). This file: the Thorn Satyr's gourd, the Hive Oracle's hourglass, the Spellbreaker's
// lodestone, the Laughing Hyena's fool's cap, the Wandering Shade's magpie and the Forest Grell's mosquito.
public partial class Valley
{
    static Sculptor[] HandCasts19Table()=>[
        new("kind:20:1:Drain","stoppered gourd",(v,c)=>v.F20HcGourd(c),.07f),
        new("kind:52:1:Drain","amber hourglass",(v,c)=>v.F52HcHourglass(c),.07f),
        new("kind:99:1:Drain","horseshoe lodestone",(v,c)=>v.F99HcLodestone(c),.08f),
        new("kind:87:1:Drain","fool's cap",(v,c)=>v.F87HcFoolsCap(c),.07f),
        new("kind:68:2:DrainLife","thieving magpie",(v,c)=>v.F68HcMagpie(c),.08f),
        new("kind:45:2:DrainLife","swelling mosquito",(v,c)=>v.F45HcMosquito(c),.08f)];

    // ── Thorn Satyr · Spirit Tap · stoppered gourd ───────────────────────────
    // The satyr holds out a bottle gourd on a red cord, its neck toward the
    // foe and its stopper out. Three wisps with trailing tails are drawn off
    // the target and wind across into its mouth. Stars cut in the rind light
    // up one by one as it fills, and the stopper is knocked home.
    float F20HcGourd(Casting c)
    {
        Color rind=Rgb(.82f,.58f,.26f),dark=Rgb(.5f,.32f,.14f),cord=Rgb(.62f,.2f,.2f),gold=Rgb(.95f,.75f,.3f),spirit=Rgb(.75f,.5f,1),pale=Rgb(.94f,.86f,1),deep=Rgb(.2f,.08f,.36f),corkc=Rgb(.7f,.55f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,tear=last-.3f,full=last+.36f,stop=last+.46f,gone=last+.8f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var at=hand+SZ*.45f+cam*.4f;var g=(ahead*.55f+SZ*.84f).Normalized();const float big=1.3f;
        HcCharge(f,c,hand,spirit,pale,tear);
        var gourd=f.Hub("Gourd",at);
        gourd.Sizes.AddRange([(0,.1f),(.28f,big),(last,big),(full,big*1.08f),(stop,big),(stop+.05f,big*1.12f),(stop+.12f,big*.96f),(stop+.2f,big),(gone,big),(gone+.2f,.3f)]);
        HcLamp(gourd,c,spirit,6,3,.15f,gone);
        Piece Gd(Piece p,float from)=>HcSpan(On(p,gourd),from,gone+.2f,.15f);
        Gd(f.Ovoid("Belly",at-g*.2f,g,.8f,.84f,rind,Surface.Plank),.03f);
        Gd(f.Ovoid("Shoulder",at+g*.36f,g,.46f,.5f,rind,Surface.Plank),.05f);
        Gd(f.Limb("Neck",at+g*.5f,at+g*.78f,.2f,dark,Surface.Plank),.07f);
        var lip=Gd(f.Add("Lip",Shape.Torus,at+g*.78f,.12f,.12f,gold,Surface.Bronze,Aim(g)+new Vector3(90,0,0)),.08f);lip.Thickness=.035f;lip.Segments=18;
        var waist=Gd(f.Add("Waist cord",Shape.Torus,at+g*.16f,.2f,.2f,cord,Surface.Mint,Aim(g)+new Vector3(90,0,0)),.08f);waist.Thickness=.04f;waist.Segments=20;
        for(int i=0;i<3;i++){float a=i*2.2f+.4f;var r=across*MathF.Cos(a)+g.Cross(across)*MathF.Sin(a);Gd(f.Ovoid($"Blotch {i}",at-g*(.1f+.14f*i)+r*.36f,r,.3f-.06f*i,.08f,dark,Surface.Plank),.06f+.01f*i).Lavish=i==2;}
        // The cord: a loop from the waist to a knot at the side, and a tassel of two beads that hangs from it.
        var knot=at+across*.6f+g*.36f;
        Gd(f.Limb("Cord",at+g*.16f+across*.2f,knot,.045f,cord,Surface.Mint),.09f);
        Gd(f.Limb("Cord back",knot,at+g*.62f+across*.1f,.045f,cord,Surface.Mint),.1f).Lavish=true;
        Gd(f.Ovoid("Knot",knot,SZ,.12f,.12f,cord,Surface.Mint),.1f);
        Gd(f.Limb("Tassel",knot,knot-SZ*.5f,.03f,cord,Surface.Mint),.11f);
        Gd(f.Ovoid("Tassel bead",knot-SZ*.3f,SZ,.12f,.12f,gold,Surface.Bronze),.12f);
        Gd(f.Limb("Tassel end",knot-SZ*.45f,knot-SZ*.7f,.12f,cord,Surface.Mint,kind:Shape.Cone),.12f).Lavish=true;
        // Three stars cut through the rind on the camera's side. Each lights when a wisp is inside.
        for(int i=0;i<3;i++){
            var hole=at-g*(.2f-.16f*(i%2))+cam*.4f+across*(.2f*(i-1));
            var star=Gd(f.Light($"Cut star {i}",hole,.34f,pale,Surface.Starburst,.95f),last+.2f+.09f*i);star.Sizes.AddRange([(0,.2f),(.08f,1.3f),(.16f,1)]);
            Gd(f.Ovoid($"Cut {i}",hole-cam*.02f,cam,.13f,.04f,deep,Surface.Runestone),.1f).Lavish=i!=1;
        }
        // The stopper waits beside the mouth and is knocked in.
        var mouth=at+g*(.8f*big);var beside=mouth+g*.5f+across*.3f;
        var bung=f.Hub("Stopper",beside);bung.StartAt=.14f;bung.Path.AddRange([beside,beside,mouth+g*.04f,mouth+g*.04f]);bung.PathAt.AddRange([0,stop-.2f,stop-.14f,gone+.1f]);
        bung.Sizes.AddRange([(0,.2f),(.14f,big),(gone-.14f,big),(gone+.06f,.3f)]);
        HcSpan(On(f.Limb("Bung",beside-g*.1f,beside+g*.1f,.17f,corkc,Surface.Plank),bung),.14f,gone+.2f,.15f);
        HcSpan(On(f.Ovoid("Bung knob",beside+g*.16f,g,.24f,.16f,gold,Surface.Bronze),bung),.15f,gone+.2f,.15f);
        // The wisps: a head and four dwindling lengths each, on a road that winds, one after another.
        for(int w=0;w<3;w++){
            int lane=w;float leave=last-.1f+.1f*w,span=.28f;
            Vector3 Road(float u)=>chest.Lerp(mouth,u)+(SZ*MathF.Sin(u*MathF.Tau*1.5f+lane*2)+cam*MathF.Cos(u*MathF.Tau*1.5f+lane*2))*(.42f*MathF.Sin(u*MathF.PI))+SZ*(.45f*MathF.Sin(u*MathF.PI));
            for(int j=0;j<5;j++){
                float size=.3f-.05f*j;
                var bit=f.Ovoid($"Wisp {w}/{j}",chest,SZ,size,size*1.2f,j==0?pale:spirit,Surface.Plasma,.95f-.1f*j);for(int q=0;q<=12;q++)bit.Path.Add(Road(q/12f));
                bit.Duration=span;HcSpan(bit,leave+.026f*j,leave+.026f*j+span,.04f);bit.Lavish=j%2==1;if(j==0&&w==1)bit.Sparks=(pale,36,1.4f,1.1f);
            }
            for(int k=-1;k<=1;k+=2){var dot=f.Ovoid($"Wisp eye {w}/{k}",chest,SZ,.06f,.06f,deep,Surface.Runestone);for(int q=0;q<=12;q++)dot.Path.Add(Road(q/12f)+across*(k*.07f)+cam*.12f);dot.Duration=span;HcSpan(dot,leave,leave+span,.04f);dot.Lavish=true;}
            HcWake(f,$"Spirit trail {w}",Road,leave,span,4,.7f,pale,deep);
            Brief(f.Light($"Swallowed {w}",mouth,1.6f,Colors.White.Lerp(spirit,.4f),Surface.Starburst,.85f),leave+span-.02f,.18f,.3f).Lavish=w==1;
        }
        for(int i=0;i<3;i++)Brief(f.Streak($"Draw {i}",chest+SpScatter(i,.3f),mouth,.2f,pale,.5f,Surface.Slipstream),tear+.08f*i,.34f,.5f).Lavish=i!=1;
        HcBurst(c,HcWorld(m),born+last,5,14);
        Brief(f.Light("Tapped",chest,3.1f,Colors.White.Lerp(spirit,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        Brief(f.Floor("Tapped ground",foot+SZ*.1f,2.4f,spirit,Surface.Accretion,.75f),last,.9f,.3f).SpinDegreesPerSecond=-200;
        for(int i=0;i<3;i++){var fume=f.Light($"Spent {i}",chest+SpScatter(i,.35f),1.3f,i==1?pale:deep,Surface.Smoke,.5f);Brief(fume,last+.06f*i,.75f,.5f);fume.Travel=SZ*.7f;fume.GrowTo=1.8f;fume.Blend=i==1?Blend.Additive:Blend.Alpha;fume.Lavish=i==2;}
        // Stopped.
        HcBurst(c,c.Source+Vector3.Up*1.4f,born+stop,3,8);
        Brief(f.Light("Stopped",mouth,2.8f,Colors.White.Lerp(gold,.3f),Surface.Starburst,.95f),stop-.14f,.24f,.3f);
        var pop=f.Add("Stopper ring",Shape.Torus,mouth,.2f,.2f,gold,Surface.Plain,Aim(g)+new Vector3(90,0,0),.85f);pop.Thickness=.04f;pop.Segments=22;Brief(pop,stop-.14f,.3f);pop.GrowTo=3.4f;
        for(int i=0;i<3;i++){var hole=at-g*(.2f-.16f*(i%2))+cam*.4f+across*(.2f*(i-1));var beam=f.Limb($"Star beam {i}",hole,hole+cam*.9f+across*(.3f*(i-1)),.2f,pale,Surface.Plasma,.7f,Shape.Cone);Brief(beam,stop-.1f,.34f,.3f);beam.Lavish=i!=1;}
        f.Lasts(last+1.05f);
        return born+tear;
    }

    // ── Hive Oracle · Mind Tap · amber hourglass ─────────────────────────────
    // An hourglass stands in the air at the oracle's hand: two six-sided
    // plates of amber on three posts and two bulbs of glass. The foe's
    // thoughts leave its brow as bright grains, pour in at the top and run
    // down through the neck into a heap. When the last has run the oracle
    // turns the glass over.
    float F52HcHourglass(Casting c)
    {
        Color amber=Rgb(.95f,.65f,.15f),brassc=Rgb(.6f,.42f,.14f),glassc=Rgb(.9f,.8f,.5f),thought=Rgb(.7f,.4f,1),pale=Rgb(.93f,.85f,1),deep=Rgb(.2f,.08f,.36f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,tear=last-.3f,run=last+.4f,turn=last+.48f,gone=last+.84f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);var brow=foot+SZ*(SpEyes(m)*.95f);
        var at=hand+ahead*.7f+SZ*.4f+cam*.3f;const float tall=.6f,wide=.42f,big=1.25f;
        HcCharge(f,c,hand,thought,pale,tear);
        var glass=f.Hub("Hourglass",at);glass.Hinge=cam;glass.Turn.AddRange([(0,0),(turn,0),(turn+.16f,180),(gone+.2f,180)]);
        glass.Sizes.AddRange([(0,.1f),(.28f,big),(gone,big),(gone+.2f,.3f)]);
        HcLamp(glass,c,thought,6,3,.15f,gone);
        Piece Hg(Piece p,float from,float until=99)=>HcSpan(On(p,glass),from,Math.Min(until,gone+.2f),.12f);
        for(int k=-1;k<=1;k+=2){
            var plate=Hg(f.Limb($"Plate {k}",at+SZ*(k*tall),at+SZ*(k*(tall+.1f)),wide*2.2f,amber,Surface.Bronze),.03f);plate.Segments=6;
            Hg(f.Ovoid($"Boss {k}",at+SZ*(k*(tall+.13f)),SZ,.3f,.12f,brassc,Surface.Bronze),.05f).Lavish=k<0;
            var bulb=Hg(f.Limb($"Bulb {k}",at+SZ*(k*tall),at+SZ*(k*.02f),wide*1.7f,glassc,Surface.Plasma,.5f,Shape.Cone),.07f);bulb.Blend=Blend.Alpha;
        }
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.5f;var r=new Vector3(MathF.Cos(a),MathF.Sin(a),0)*(wide*.92f);
            Hg(f.Limb($"Post {i}",at+r-SZ*tall,at+r+SZ*tall,.06f,brassc,Surface.Bronze),.05f+.02f*i);
            Hg(f.Ovoid($"Post bead {i}",at+r+SZ*(.12f*(i-1)),SZ,.12f,.12f,amber,Surface.Bronze),.08f+.02f*i).Lavish=i==2;
        }
        var neck=Hg(f.Add("Neck ring",Shape.Torus,at,.08f,.08f,amber,Surface.Bronze),.08f);neck.Thickness=.03f;neck.Segments=14;
        // The sand: what has come in lies in the upper bulb, a thread of it falls, and a heap grows below.
        Hg(f.Limb("Sand above",at+SZ*.4f,at+SZ*.05f,wide*1.1f,thought,Surface.Plasma,.9f,Shape.Cone),tear+.24f,run);
        var thread=Hg(f.Limb("Falling thread",at+SZ*.06f,at-SZ*(tall-.06f),.05f,pale,Surface.Plasma,1),tear+.28f,run+.04f);thread.FlashEvery=.05f;thread.FlashOn=.04f;
        float heapFrom=tear+.3f;
        var heap=Hg(f.Limb("Heap",at-SZ*(tall-.01f),at-SZ*(tall-.44f),wide*1.5f,thought,Surface.Plasma,.9f,Shape.Cone),heapFrom);heap.Sizes.AddRange([(0,.12f),(run-heapFrom,1)]);
        var glow=Hg(f.Light("Glass glow",at,2.2f,thought,Surface.Corona,.5f),tear+.2f);glow.Sparks=(pale,30,1.2f,1.1f);
        // The grains: nine of unequal size from the brow, over in an arc and down through the top plate.
        var top=at+SZ*((tall+.2f)*big);var into=at+SZ*(.4f*big);
        for(int i=0;i<9;i++){
            float size=.13f+.07f*MathF.Abs(MathF.Sin(i*2.1f)),start=tear+.05f*i;
            var grain=f.Ovoid($"Grain {i}",brow,SZ,size,size,i%3==0?pale:thought,Surface.Plasma,.95f);
            for(int q=0;q<=8;q++){float u=q/8f;grain.Path.Add(brow.Lerp(top,u)+SZ*(.7f*MathF.Sin(u*MathF.PI))+SpScatter(i,.14f)*MathF.Sin(u*MathF.PI));}
            grain.Path.Add(into);grain.Duration=.26f;HcSpan(grain,start,start+.26f,.03f);grain.Lavish=i%3==2;if(i==4)grain.Sparks=(pale,36,1.3f,1.1f);
        }
        Brief(f.Streak("Thought line",brow,top,.3f,pale,.45f,Surface.Slipstream),tear,.6f,.5f);
        HcWake(f,"Thought trail",u=>brow.Lerp(top,u)+SZ*(.7f*MathF.Sin(u*MathF.PI)),tear+.05f,.4f,6,.7f,pale,deep);
        HcBurst(c,HcWorld(m,.95f),born+last,5,14);
        Brief(f.Light("Tapped",brow,3,Colors.White.Lerp(thought,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var blank=f.Add("Blank ring",Shape.Torus,brow,.34f,.34f,pale,Surface.Plain,default,.8f);blank.Thickness=.03f;blank.Segments=24;blank.Facing=Facing.FaceCamera;HcGrow(blank,last+.05f,.1f,gone,.2f);
        Brief(f.Floor("Emptied",foot+SZ*.1f,2.4f,thought,Surface.Accretion,.75f),last,.9f,.3f).SpinDegreesPerSecond=-200;
        for(int i=0;i<3;i++){var fume=f.Light($"Lost thought {i}",brow+SpScatter(i,.3f),1.2f,i==1?pale:deep,Surface.Smoke,.5f);Brief(fume,last+.06f*i,.75f,.5f);fume.Travel=SZ*.6f;fume.GrowTo=1.8f;fume.Blend=i==1?Blend.Additive:Blend.Alpha;fume.Lavish=i==2;}
        // Turned over.
        HcBurst(c,c.Source+Vector3.Up*1.4f,born+turn+.16f,3,8);
        Brief(f.Light("Turned",at,3,Colors.White.Lerp(amber,.3f),Surface.Starburst,.95f),turn+.12f,.26f,.3f);
        var swing=f.Add("Turning ring",Shape.Torus,at,.5f,.5f,amber,Surface.Plain,Aim(cam)+new Vector3(90,0,0),.8f);swing.Thickness=.035f;swing.Segments=26;Brief(swing,turn,.34f);swing.GrowTo=2.6f;
        f.Lasts(last+1.05f);
        return born+tear;
    }

    // ── Spellbreaker · Mana Burn · horseshoe lodestone ───────────────────────
    // A horseshoe lodestone of dark iron with one red pole and one blue is
    // held open-end toward the foe. The foe's magic comes out of it as blue
    // needles, which fly to the poles and bristle there along the lines of
    // pull. Then the stone flares, the needles burn off the poles, and the
    // ash of them falls.
    float F99HcLodestone(Casting c)
    {
        Color iron=Rgb(.42f,.44f,.5f),dark=Rgb(.24f,.25f,.3f),red=Rgb(.85f,.2f,.18f),gold=Rgb(.9f,.7f,.3f),mana=Rgb(.4f,.6f,1),pale=Rgb(.85f,.92f,1),burn=Rgb(1,.6f,.3f),deep=Rgb(.08f,.14f,.4f),ashc=Rgb(.3f,.3f,.34f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,tear=last-.3f,burnAt=last+.46f,gone=last+.8f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var at=hand+ahead*.55f+SZ*.5f+cam*.35f;var g=chest-at;g.Z*=.4f;g=g.Normalized();var side=g.Cross(SZ).Normalized();var v=side.Cross(g).Normalized();const float big=1.3f,gap=.32f;
        HcCharge(f,c,hand,mana,pale,tear);
        var stone=f.Hub("Lodestone",at);
        stone.Sizes.AddRange([(0,.1f),(.28f,big),(tear,big),(tear+.04f,big*1.06f),(tear+.08f,big),(burnAt-.03f,big),(burnAt+.04f,big*1.15f),(burnAt+.14f,big),(gone,big),(gone+.2f,.3f)]);
        HcLamp(stone,c,mana,6.5f,3,.15f,gone);
        Piece Ld(Piece p,float from)=>HcSpan(On(p,stone),from,gone+.2f,.15f);
        // The bend: six lengths round a half circle. Then two arms, a band on each and a painted pole.
        Vector3 Bend(float a)=>at-g*.1f+v*(gap*MathF.Sin(a))-g*(gap*MathF.Cos(a));
        for(int i=0;i<6;i++){float a0=-MathF.PI/2+MathF.PI*i/6,a1=a0+MathF.PI/6;Ld(f.Limb($"Bend {i}",Bend(a0),Bend(a1),.24f,i%2==0?iron:dark,Surface.Runestone),.03f+.012f*i);
            Ld(f.Ovoid($"Bend joint {i}",Bend(a1),SZ,.25f,.25f,iron,Surface.Runestone),.03f+.012f*i).Lavish=i%2==1;}
        var poleAt=new Vector3[2];
        for(int k=-1;k<=1;k+=2){
            var root=at-g*.1f+v*(k*gap);var tip=at+g*.8f+v*(k*gap);poleAt[(k+1)/2]=at+g*(.86f*big)+v*(k*gap*big);
            Ld(f.Limb($"Arm {k}",root,at+g*.58f+v*(k*gap),.24f,iron,Surface.Runestone),.08f);
            var bandRing=Ld(f.Add($"Arm band {k}",Shape.Torus,at+g*.56f+v*(k*gap),.13f,.13f,gold,Surface.Bronze,Aim(g)+new Vector3(90,0,0)),.1f);bandRing.Thickness=.03f;bandRing.Segments=16;
            Ld(f.Limb($"Pole {k}",at+g*.58f+v*(k*gap),tip,.25f,k>0?red:mana,Surface.Mint),.1f);
            var hum=Ld(f.Light($"Pole light {k}",tip+g*.06f,1.1f,k>0?burn:mana,Surface.Corona,.55f),tear);if(k>0)hum.Sparks=(pale,30,1.2f,1.1f);
        }
        // The lines of pull between the poles, seen once the needles have come.
        for(int n=0;n<3;n++){
            float reach=.3f+.26f*n;Vector3 Line(float a)=>at+g*(.86f*big)+g*(reach*MathF.Cos(a))+v*(gap*big*MathF.Sin(a));
            for(int i=0;i<6;i++){float a0=-MathF.PI/2+MathF.PI*i/6,a1=a0+MathF.PI/6;var arc=f.Limb($"Pull {n}/{i}",Line(a0),Line(a1),.035f,n==1?pale:mana,Surface.Plasma,.8f);HcSpan(arc,last-.06f+.05f*n,burnAt,.06f);arc.FlashEvery=.11f+.02f*n;arc.FlashOn=.09f;arc.Lavish=n!=1;}
        }
        // The needles: sixteen, torn out one after another, each to its place on a pole, where it stands outward.
        for(int i=0;i<16;i++){
            int k=i%2;float start=tear+.03f*i,a=i*2.4f;var from=chest+SpScatter(i,.4f);
            var lean=(g+(v*MathF.Cos(a)+side*MathF.Sin(a))*.9f).Normalized();var seat=poleAt[k]+lean*.08f;
            var needle=f.Limb($"Needle {i}",seat,seat+lean*(.3f+.1f*(i%3)),.075f,i%3==0?pale:mana,Surface.Mint,kind:Shape.FacetedBlade);
            needle.Path.AddRange([from,from.Lerp(seat,.5f)+SZ*.4f+SpScatter(i+3,.2f),seat,seat]);needle.PathAt.AddRange([0,.13f,.26f,.3f]);HcSpan(needle,start,burnAt,.04f);needle.Lavish=i%3==2;
            if(i%4==0)Brief(f.Streak($"Pulled {i}",from,seat,.16f,pale,.5f,Surface.Slipstream),start,.3f,.5f).Lavish=i%8==4;
        }
        HcWake(f,"Torn magic",u=>chest.Lerp(poleAt[1],u)+SZ*(.4f*MathF.Sin(u*MathF.PI)),tear+.1f,.4f,6,.7f,pale,deep);
        HcBurst(c,HcWorld(m),born+last,5,16);
        Brief(f.Light("Torn out",chest,3.1f,Colors.White.Lerp(mana,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        Brief(f.Floor("Drained",foot+SZ*.1f,2.4f,mana,Surface.Accretion,.75f),last,.9f,.3f).SpinDegreesPerSecond=-200;
        for(int i=0;i<3;i++){var fume=f.Light($"Spent {i}",chest+SpScatter(i,.35f),1.3f,i==1?pale:deep,Surface.Smoke,.5f);Brief(fume,last+.06f*i,.75f,.5f);fume.Travel=SZ*.7f;fume.GrowTo=1.8f;fume.Blend=i==1?Blend.Additive:Blend.Alpha;fume.Lavish=i==2;}
        // The burn.
        HcBurst(c,c.Source+Vector3.Up*1.4f,born+burnAt,5,18);
        for(int k=0;k<2;k++){
            Brief(f.Light($"Burnt off {k}",poleAt[k],3,Colors.White.Lerp(burn,.3f),Surface.Starburst,.95f),burnAt-.02f,.28f,.3f);
            for(int i=0;i<5;i++){float a=i*MathF.Tau/5;var out_=(g*.6f+v*MathF.Cos(a)+side*MathF.Sin(a)).Normalized();var jet=f.Limb($"Burn jet {k}/{i}",poleAt[k]+out_*.15f,poleAt[k]+out_*(.8f+.2f*(i%2)),.13f,i%2==0?burn:pale,Surface.Plasma,.9f,Shape.Cone);Brief(jet,burnAt,.3f,.3f);jet.Lavish=i%2==1;}
            for(int i=0;i<4;i++){var down=poleAt[k]+SpScatter(i+k*4,.6f);down.Z=.07f;var ash=f.Limb($"Ash {k}/{i}",poleAt[k],poleAt[k]+SZ*.24f,.06f,ashc,Surface.Runestone,kind:Shape.FacetedBlade);Arc(ash,poleAt[k],down,.4f,6);Brief(ash,burnAt+.02f*i,.4f);ash.SwingDegrees=170;ash.Lavish=i%2==1;}
        }
        var ringOut=f.Add("Burn ring",Shape.Torus,at+g*(.86f*big),.3f,.3f,burn,Surface.Plain,Aim(g)+new Vector3(90,0,0),.85f);ringOut.Thickness=.045f;ringOut.Segments=26;Brief(ringOut,burnAt,.34f);ringOut.GrowTo=3.6f;
        f.Lasts(last+1.05f);
        return born+tear;
    }

    // ── Laughing Hyena · Mockery · fool's cap ────────────────────────────────
    // A fool's cap in black and yellow, three drooping horns with a bell on
    // each and a toothed brim, is spun up at the hyena's side and thrown. It
    // comes down over the foe's head to its shoulders, the bells shake, and
    // the foe's wits rise out of the crown in beads and run home to the
    // hyena. Then the cap tumbles off.
    float F87HcFoolsCap(Casting c)
    {
        Color sable=Rgb(.14f,.12f,.12f),yellow=Rgb(.95f,.78f,.2f),bellc=Rgb(1,.85f,.4f),red=Rgb(.8f,.2f,.2f),wit=Rgb(.7f,.9f,1),pale=Rgb(.95f,1,1),deep=Rgb(.1f,.2f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.3f,go=last-fly-.05f,on=go+fly,off=last+.5f,gone=last+.8f;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var beside=hand+cam*.3f+SZ*.3f;var seat=foot+SZ*(SpEyes(m)*.8f);var away=seat+SZ*1.1f-ahead*.9f+cam*.6f;
        var over=HcLob(beside,seat,1);
        HcCharge(f,c,hand,yellow,bellc,go);
        Vector3 Where(float t)=>t<go?beside:t<on?over((t-go)/fly):t<off?seat:seat.Lerp(away,Math.Min(1,(t-off)/(gone-off)))+SZ*(.5f*MathF.Sin(Math.Min(1,(t-off)/(gone-off))*MathF.PI));
        var cap=HcTour(f,"Fool's cap",Where,0,gone);
        // It spins until it lands, shakes while it sits, and tumbles when it goes.
        cap.Animate=(p,t)=>{
            var size=p.Node.Scale;
            p.Node.Basis=t<on?new Basis(SZ,t*7):t<off?new Basis(SZ,on*7)*new Basis(cam,.16f*MathF.Sin((t-on)*34)*MathF.Max(.2f,1-(t-on)*1.6f)):new Basis(SZ,on*7)*new Basis(cam,(t-off)*9);
            p.Node.Scale=size;
        };
        cap.Sizes.AddRange([(0,.1f),(.26f,1),(on,1.2f),(on+.05f,1),(on+.12f,1.15f),(off,1.15f),(gone,.4f)]);
        HcLamp(cap,c,yellow,5.5f,3,.12f,gone);
        var o=beside;
        Piece Cp(Piece p,float from)=>HcSpan(On(p,cap),from,gone,.12f);
        Cp(f.Ovoid("Crown",o+SZ*.2f,SZ,1,.62f,yellow,Surface.Folio),.03f);
        var brim=Cp(f.Add("Brim",Shape.Torus,o,.5f,.5f,red,Surface.Mint),.05f);brim.Thickness=.07f;brim.Segments=28;
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;var r=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            Cp(f.Limb($"Brim tooth {i}",o+r*.5f,o+r*.54f-SZ*(.26f+.06f*(i%2)),.22f,i%2==0?sable:yellow,Surface.Folio,kind:Shape.Cone),.06f+.008f*i).Lavish=i%2==1;
        }
        // Three horns, each in three lengths that curve out and droop, no two the same reach, with a bell at the tip.
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.5f,reach=.85f+.14f*i;var r=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            Vector3[] bone=[o+SZ*.3f+r*.1f,o+SZ*.66f+r*(.32f*reach),o+SZ*.7f+r*(.74f*reach),o+SZ*(.36f-.08f*i)+r*reach];
            for(int j=0;j<3;j++){
                Cp(f.Limb($"Horn {i}/{j}",bone[j],bone[j+1],.44f-.11f*j,(i+j)%2==0?sable:yellow,Surface.Folio,kind:j==2?Shape.Cone:Shape.Cylinder),.07f+.02f*j+.01f*i);
                if(j<2)Cp(f.Ovoid($"Horn joint {i}/{j}",bone[j+1],SZ,.4f-.11f*j,.4f-.11f*j,(i+j)%2==0?sable:yellow,Surface.Folio),.08f+.02f*j).Lavish=j==1;
            }
            Cp(f.Ovoid($"Bell {i}",bone[3]-SZ*.08f,SZ,.2f,.2f,bellc,Surface.Bronze),.14f+.01f*i);
            Cp(f.Ovoid($"Bell slit {i}",bone[3]-SZ*.16f,SZ,.1f,.06f,sable,Surface.Runestone),.15f).Lavish=true;
        }
        Cp(f.Ovoid("Crown button",o+SZ*.52f,SZ,.2f,.14f,red,Surface.Mint),.1f);
        HcWake(f,"Jingle trail",over,go,fly,5,.9f,yellow,deep);
        Brief(f.Light("Lands",seat,2.4f,Colors.White.Lerp(yellow,.4f),Surface.Starburst,.85f),on-.02f,.2f,.3f);
        // Mocked: rings of laughter off the bells, and the wits run home.
        HcBurst(c,HcWorld(m),born+last,5,14);
        Brief(f.Light("Mocked",seat+cam*.4f,3,Colors.White.Lerp(yellow,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        for(int i=0;i<3;i++){
            var ha=f.Add($"Laugh {i}",Shape.Torus,seat+SZ*.2f,.4f,.4f,i==1?bellc:yellow,Surface.Plain,default,.8f);ha.Thickness=.04f;ha.Segments=24;ha.Facing=Facing.FaceCamera;Brief(ha,last+.09f*i,.36f);ha.GrowTo=3.4f;ha.Lavish=i==1;
        }
        var crownTop=seat+SZ*.6f;var road=HcBend(crownTop,hand,SZ*.9f-cam*.2f);
        for(int i=0;i<7;i++){
            float size=.2f+.1f*MathF.Abs(MathF.Sin(i*1.9f)),start=last+.05f*i,span=.34f;
            var bead=f.Ovoid($"Wit {i}",crownTop,SZ,size,size,i%3==0?pale:wit,Surface.Plasma,.95f);
            for(int q=0;q<=10;q++){float u=q/10f;bead.Path.Add(road(u)+SpScatter(i,.12f)*MathF.Sin(u*MathF.PI));}
            bead.Duration=span;HcSpan(bead,start,start+span,.04f);bead.Lavish=i%3==2;if(i==0)bead.Sparks=(pale,36,1.4f,1.1f);
        }
        HcWake(f,"Wits",road,last+.05f,.5f,6,.7f,pale,deep);
        var lead=f.Hub("Wit lamp",crownTop);lead.StartAt=last;lead.Path.AddRange([crownTop,road(.5f),hand]);lead.PathAt.AddRange([0,.17f,.36f]);lead.Duration=.7f;lead.EndAtDuration=true;HcLamp(lead,c,wit,5,2.8f,0,.66f);
        Brief(f.Light("Wits home",hand,2.6f,Colors.White.Lerp(wit,.35f),Surface.Starburst,.9f),last+.32f,.4f,.4f);
        HcBurst(c,c.Source+Vector3.Up*1.2f,born+last+.4f,3,0);
        Brief(f.Floor("Witless",foot+SZ*.1f,2.4f,yellow,Surface.Accretion,.75f),last,.9f,.3f).SpinDegreesPerSecond=200;
        for(int i=0;i<3;i++){var fume=f.Light($"Daze {i}",chest+SpScatter(i,.35f)+SZ*.3f,1.3f,i==1?pale:deep,Surface.Smoke,.5f);Brief(fume,last+.06f*i,.75f,.5f);fume.Travel=SZ*.6f;fume.GrowTo=1.8f;fume.Blend=i==1?Blend.Additive:Blend.Alpha;fume.Lavish=i==2;}
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Wandering Shade · Essence Theft · thieving magpie ────────────────────
    // A magpie of shadow with pale wing patches and a long tail unfolds at
    // the shade's hand and flies at the foe on beating wings. It plucks a
    // bright bead out of the foe's chest, turns and carries it home in its
    // beak, shedding feathers, and drops it into the shade.
    float F68HcMagpie(Casting c)
    {
        Color night=Rgb(.1f,.1f,.16f),sheen=Rgb(.2f,.3f,.5f),patch=Rgb(.55f,.6f,.62f),beakc=Rgb(.22f,.2f,.2f),life=Rgb(1,.9f,.6f),pale=Rgb(.8f,.95f,1),deep=Rgb(.05f,.06f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),last=hit-born,outward=.44f,go=last-outward-.03f,back=last+.1f,home=last+.66f,gone=home+.2f;
        c.Beats(formed:born+.4f,act:hit-outward,settle:hit+.15f,end:hit+1.2f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var perch=hand+SZ*.35f;var prey=chest+cam*.3f-ahead*.5f+SZ*.1f;
        var there=HcBend(perch,prey,SZ*.8f-cam*.3f);var homeward=HcBend(prey,perch,SZ*1.1f-cam*.5f);
        HcCharge(f,c,hand,sheen,pale,go);
        Vector3 Where(float t)=>t<go?perch:t<go+outward?there((t-go)/outward):t<back?prey:t<home?homeward((t-back)/(home-back)):perch;
        var bird=HcTour(f,"Magpie",Where,0,gone,ahead);
        bird.Sizes.AddRange([(0,.1f),(.36f,1.2f),(home,1.2f),(gone,.3f)]);
        HcLamp(bird,c,sheen,4.5f,2,.1f,last);HcLamp(bird,c,life,6,3.2f,last,home);
        var o=perch;
        Piece Mg(Piece p,float from)=>HcSpan(On(p,bird),from,gone,.12f);
        Mg(f.Ovoid("Body",o,ahead,.42f,.84f,night,Surface.Mint),.03f);
        Mg(f.Ovoid("Belly",o-SZ*.1f+ahead*.02f,ahead,.36f,.52f,patch,Surface.Mint),.05f);
        Mg(f.Ovoid("Head",o+ahead*.44f+SZ*.1f,ahead,.3f,.34f,night,Surface.Mint),.06f);
        Mg(f.Limb("Beak",o+ahead*.56f+SZ*.09f,o+ahead*.86f+SZ*.03f,.13f,beakc,Surface.Runestone,kind:Shape.Cone),.08f);
        for(int k=-1;k<=1;k+=2)Mg(f.Ovoid($"Eye {k}",o+ahead*.52f+left*(k*.12f)+SZ*.15f,left*k,.07f,.04f,pale,Surface.Plasma,.9f),.09f).Lavish=k<0;
        // The tail: three long blades, the middle one longest.
        for(int i=-1;i<=1;i++)Mg(f.Limb($"Tail {i}",o-ahead*.34f+left*(i*.05f),o-ahead*(i==0?1.3f:1.08f)+left*(i*.16f)+SZ*.04f,.13f,i==0?sheen:night,Surface.Mint,kind:Shape.FacetedBlade),.08f+.01f*(i+1)).Lavish=i>0;
        // The wings: a shoulder patch, an inner panel and four primaries each, hinged at the shoulder, beating all the way.
        for(int k=-1;k<=1;k+=2){
            var shoulder=o+ahead*.1f+left*(k*.14f)+SZ*.1f;
            var wing=On(f.Hub($"Wing {k}",shoulder),bird);wing.Hinge=ahead;
            for(int j=0;j<=44;j++)wing.Turn.Add((j*.065f,k*(j%2==0?48:-42)));
            HcSpan(On(f.Ovoid($"Shoulder patch {k}",shoulder+left*(k*.16f)+ahead*.04f,SZ,.3f,.08f,patch,Surface.Mint),wing),.08f,gone,.12f);
            HcSpan(On(f.Ovoid($"Wing panel {k}",shoulder+left*(k*.34f)-ahead*.06f,SZ,.5f,.06f,night,Surface.Mint),wing),.09f,gone,.12f);
            for(int j=0;j<4;j++){
                var from=shoulder+left*(k*.44f)+ahead*(.12f-.1f*j);var to=shoulder+left*(k*(1-.09f*j))-ahead*(.04f+.13f*j);
                HcSpan(On(f.Limb($"Primary {k}/{j}",from,to,.13f,j%2==0?patch:night,Surface.Mint,kind:Shape.FacetedBlade),wing),.1f+.01f*j,gone,.12f).Lavish=j==3;
            }
        }
        var blot=f.Light("Shadow blot",perch,1.6f,deep,Surface.Smoke,.7f);blot.Blend=Blend.Alpha;Brief(blot,.02f,.5f,.4f);blot.GrowTo=1.8f;
        HcWake(f,"Wingbeats",there,go,outward,5,.8f,sheen,deep);
        for(int i=0;i<3;i++){
            float u=.25f+.25f*i,when=go+outward*u;var at=there(u);var down=at with{Z=.07f};down+=left*(.3f*(i-1));
            var shed=f.Limb($"Shed feather {i}",at,at+ahead*.34f,.1f,i==1?patch:night,Surface.Mint,kind:Shape.FacetedBlade);shed.Path.AddRange([at,at.Lerp(down,.5f)+left*.3f,down,down]);shed.PathAt.AddRange([0,.3f,.6f,.9f]);HcSpan(shed,when,when+.9f,.2f);shed.SwingDegrees=200;shed.Lavish=i!=1;
        }
        // The theft.
        HcBurst(c,HcWorld(m),born+last,5,14);
        Brief(f.Light("Plucked",prey+ahead*.4f,3,Colors.White.Lerp(life,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var beakTip=o+ahead*.94f+SZ*.02f;
        var bead=HcSpan(On(f.Ovoid("Stolen bead",beakTip,SZ,.24f,.24f,life,Surface.Plasma,.95f),bird),last,home,.05f);bead.Sparks=(life,40,1.5f,1.1f);
        HcSpan(On(f.Light("Bead glow",beakTip,1.4f,life,Surface.Corona,.6f),bird),last,home,.05f);
        for(int i=0;i<4;i++){var from=chest+SpScatter(i,.4f);var mote=f.Light($"Essence {i}",from,.4f,life,Surface.Spark,.95f);mote.Path.AddRange([from,prey+ahead*.4f]);Brief(mote,last-.1f+.02f*i,.12f);mote.Lavish=i%2==1;}
        var hollow=f.Add("Hollow ring",Shape.Torus,chest,.3f,.3f,pale,Surface.Plain,default,.8f);hollow.Thickness=.035f;hollow.Segments=24;hollow.Facing=Facing.FaceCamera;Brief(hollow,last,.4f);hollow.GrowTo=3.2f;
        Brief(f.Floor("Robbed",foot+SZ*.1f,2.4f,sheen,Surface.Accretion,.75f),last,.9f,.3f).SpinDegreesPerSecond=-180;
        for(int i=0;i<3;i++){var fume=f.Light($"Gone out {i}",chest+SpScatter(i,.35f),1.3f,i==1?pale:deep,Surface.Smoke,.5f);Brief(fume,last+.06f*i,.75f,.5f);fume.Travel=SZ*.7f;fume.GrowTo=1.8f;fume.Blend=i==1?Blend.Additive:Blend.Alpha;fume.Lavish=i==2;}
        HcWake(f,"Carried light",homeward,back,home-back,6,.8f,life,deep);
        // Home: the bead is dropped into the shade and the bird comes apart in feathers.
        var self=W(c.Source-c.Centre);
        HcBurst(c,c.Source+Vector3.Up*1.2f,born+home,3,0);
        Brief(f.Light("Taken in",perch,3,Colors.White.Lerp(life,.35f),Surface.Starburst,.95f),home-.02f,.28f,.3f);
        for(int i=0;i<2;i++){var ring=f.Add($"Fed ring {i}",Shape.Torus,self+SZ*.3f,.6f,.6f,i==0?life:pale,Surface.Mint);ring.Thickness=.05f;ring.Segments=26;Brief(ring,home+.08f*i,.45f);ring.Travel=SZ*1.5f;ring.Lavish=i==1;}
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;var out_=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var down=self+out_*(.9f+.2f*(i%2))+SZ*.07f;
            var feather=f.Limb($"Last feather {i}",perch,perch+out_*.34f,.1f,i%3==0?patch:night,Surface.Mint,kind:Shape.FacetedBlade);feather.Path.AddRange([perch,perch+out_*.5f+SZ*.3f,down.Lerp(perch,.4f)+HcAcross(out_)*.3f,down]);feather.PathAt.AddRange([0,.12f,.34f,.6f]);
            HcSpan(feather,home+.04f,home+.7f,.15f);feather.SwingDegrees=220*(i%2*2-1);feather.Lavish=i%2==1;
        }
        f.Lasts(home+.8f);
        return born+go;
    }

    // ── Forest Grell · Sap Feast · swelling mosquito ─────────────────────────
    // A mosquito of green glass as long as an arm, with red eyes, six long
    // bent legs and a needle of a mouth, whines across to the foe in a zigzag
    // and settles on it. It drinks: its tail swells and reddens. Then it
    // labours home, heavy, and bursts over the grell in a shower.
    float F45HcMosquito(Casting c)
    {
        Color glass=Rgb(.35f,.75f,.4f),darkg=Rgb(.12f,.3f,.16f),eyec=Rgb(.9f,.3f,.2f),blood=Rgb(.9f,.15f,.2f),wingc=Rgb(.7f,.9f,.8f),sap=Rgb(1,.75f,.3f),deep=Rgb(.06f,.2f,.1f),pale=Rgb(.85f,1,.9f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),last=hit-born,outward=.42f,go=last-outward,fed=last+.34f,home=last+.86f,gone=home+.06f;
        c.Beats(formed:born+.4f,act:hit-outward,settle:hit+.15f,end:hit+1.2f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var start=hand+SZ*.4f;var bite=chest+cam*.5f-ahead*.6f+SZ*.2f;var swerve=HcAcross(ahead);
        Vector3 There(float u)=>start.Lerp(bite,u)+SZ*(.7f*MathF.Sin(u*MathF.PI))+swerve*(.28f*MathF.Sin(u*MathF.PI*5)*(1-u));
        Vector3 Back(float u)=>bite.Lerp(start,u)+SZ*(.3f*MathF.Sin(u*MathF.PI)-.1f*MathF.Sin(u*MathF.PI)*MathF.Abs(MathF.Sin(u*18)));
        HcCharge(f,c,hand,glass,pale,go);
        Vector3 Where(float t)=>t<go?start:t<last?There((t-go)/outward):t<fed?bite:t<home?Back((t-fed)/(home-fed)):start;
        var fly=HcTour(f,"Mosquito",Where,0,gone,ahead);
        fly.Sizes.AddRange([(0,.1f),(.36f,1.15f),(gone-.05f,1.15f),(gone,1.5f)]);
        HcLamp(fly,c,glass,4.5f,2.2f,.1f,last);HcLamp(fly,c,blood,5.5f,3,last,home);
        var o=start;
        Piece Mq(Piece p,float from)=>HcSpan(On(p,fly),from,gone,.04f);
        Mq(f.Ovoid("Thorax",o,ahead,.4f,.5f,glass,Surface.Mint),.03f);
        var head=o+ahead*.34f+SZ*.02f;
        Mq(f.Ovoid("Head",head,ahead,.26f,.26f,darkg,Surface.Mint),.05f);
        for(int k=-1;k<=1;k+=2){
            Mq(f.Ovoid($"Eye {k}",head+left*(k*.1f)+ahead*.06f+SZ*.04f,SZ,.16f,.16f,eyec,Surface.Mint),.06f);
            Mq(f.Limb($"Feeler {k}",head+ahead*.1f+left*(k*.05f),head+ahead*.4f+left*(k*.22f)+SZ*.22f,.03f,darkg,Surface.Mint),.08f).Lavish=k<0;
        }
        Mq(f.Limb("Needle",head+ahead*.1f-SZ*.03f,head+ahead*.8f-SZ*.32f,.07f,darkg,Surface.Runestone,kind:Shape.Cone),.07f);
        // The tail: four lengths that dwindle, and what it has drunk showing through them. It swells as it feeds.
        var belly=On(f.Hub("Tail",o-ahead*.2f),fly);belly.Sizes.AddRange([(0,1),(last,1),(last+.1f,1.4f),(last+.16f,1.3f),(last+.26f,1.75f),(fed,1.9f),(gone,1.9f)]);
        for(int j=0;j<4;j++){
            var seg=HcSpan(On(f.Ovoid($"Tail length {j}",o-ahead*(.36f+.22f*j)-SZ*(.03f*j),ahead,.3f-.045f*j,.32f,j%2==0?glass:darkg,Surface.Mint),belly),.05f+.015f*j,gone,.04f);seg.Lavish=j==3;
        }
        var drunk=HcSpan(On(f.Ovoid("Drunk",o-ahead*.6f-SZ*.04f,ahead,.3f,.8f,blood,Surface.Plasma,.85f),belly),last,gone,.04f);drunk.Sizes.AddRange([(0,.2f),(fed-last,1)]);drunk.Sparks=(blood,30,1.2f,1.1f);
        // Six legs in two lengths with the knee above the back, the hind pair longest.
        for(int k=-1;k<=1;k+=2)for(int j=0;j<3;j++){
            var root=o+ahead*(.14f-.14f*j)+left*(k*.14f)-SZ*.1f;var knee=root+left*(k*(.4f+.05f*j))+ahead*(.2f-.2f*j)+SZ*(.3f+.05f*j);var toe=knee+left*(k*.3f)+ahead*(.14f-.14f*j)-SZ*(.75f+.1f*j);
            Mq(f.Limb($"Thigh {k}/{j}",root,knee,.045f,darkg,Surface.Mint),.06f+.01f*j);
            Mq(f.Limb($"Shank {k}/{j}",knee,toe,.035f,darkg,Surface.Mint),.07f+.01f*j).Lavish=j==1;
        }
        // Two narrow wings that blur.
        for(int k=-1;k<=1;k+=2){
            var root=o+SZ*.14f+left*(k*.06f);
            var wing=On(f.Hub($"Wing {k}",root),fly);wing.Hinge=ahead;
            for(int j=0;j<=80;j++)wing.Turn.Add((j*.034f,k*(j%2==0?38:-30)));
            var vane=HcSpan(On(f.Ovoid($"Wing vane {k}",root+left*(k*.5f)-ahead*.14f,left*k-ahead*.3f,.26f,.98f,wingc,Surface.Plasma,.5f),wing),.08f,gone,.04f);vane.FlashEvery=.07f;vane.FlashOn=.05f;
            HcSpan(On(f.Limb($"Wing rib {k}",root,root+left*(k*.95f)-ahead*.2f,.03f,darkg,Surface.Mint),wing),.08f,gone,.04f).Lavish=k<0;
        }
        HcWake(f,"Whine",There,go,outward,6,.7f,wingc,deep);
        for(int i=0;i<3;i++){float u=.2f+.25f*i;Brief(f.Streak($"Whine line {i}",There(u-.16f),There(u),.12f,pale,.55f,Surface.Slipstream),go+outward*u,.2f,.5f).Lavish=i!=1;}
        // It settles and drinks.
        HcBurst(c,HcWorld(m),born+last,5,14);
        Brief(f.Light("Bitten",chest+cam*.3f,3,Colors.White.Lerp(blood,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var welt=f.Ovoid("Welt",chest+cam*.34f,cam,.3f,.14f,blood,Surface.Mint);HcGrow(welt,last+.05f,.2f,home,.2f);
        for(int i=0;i<6;i++){var from=chest+SpScatter(i,.45f);var mote=f.Light($"Sap drawn {i}",from,.4f,i%2==0?sap:blood,Surface.Spark,.95f);mote.Path.AddRange([from,chest+cam*.34f]);Brief(mote,last+.05f*i,.14f);mote.Lavish=i%2==1;}
        for(int i=0;i<2;i++){var pulse=f.Add($"Feeding ring {i}",Shape.Torus,chest+cam*.3f,.3f,.3f,blood,Surface.Plain,default,.8f);pulse.Thickness=.035f;pulse.Segments=22;pulse.Facing=Facing.FaceCamera;Brief(pulse,last+.02f+.16f*i,.3f);pulse.GrowTo=2.6f;pulse.Lavish=i==1;}
        Brief(f.Floor("Fed on",foot+SZ*.1f,2.4f,blood,Surface.Accretion,.75f),last,.9f,.3f).SpinDegreesPerSecond=-160;
        for(int i=0;i<3;i++){var fume=f.Light($"Faint {i}",chest+SpScatter(i,.35f),1.3f,i==1?pale:deep,Surface.Smoke,.5f);Brief(fume,last+.06f*i,.75f,.5f);fume.Travel=SZ*.7f;fume.GrowTo=1.8f;fume.Blend=i==1?Blend.Additive:Blend.Alpha;fume.Lavish=i==2;}
        HcWake(f,"Heavy flight",Back,fed,home-fed,6,.8f,blood,deep);
        // Home: it bursts over the grell.
        var self=W(c.Source-c.Centre);
        HcBurst(c,c.Source+Vector3.Up*1.2f,born+home,4,10);
        Brief(f.Light("Bursts",start,3.2f,Colors.White.Lerp(sap,.35f),Surface.Starburst,.95f),home+.02f,.28f,.3f);
        for(int i=0;i<10;i++){
            float a=i*MathF.Tau/10,size=.14f+.06f*(i%3);
            var drop=f.Ovoid($"Shower {i}",start,SZ,size,size*1.4f,i%2==0?blood:sap,Surface.Plasma,.9f);
            Arc(drop,start,self+new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),.3f+.2f*(i%2)),.5f,6);Brief(drop,home+.05f,.4f);drop.Lavish=i%2==1;
        }
        for(int i=0;i<2;i++){var ring=f.Add($"Fed ring {i}",Shape.Torus,self+SZ*.3f,.6f,.6f,i==0?sap:pale,Surface.Mint);ring.Thickness=.05f;ring.Segments=26;Brief(ring,home+.12f+.08f*i,.45f);ring.Travel=SZ*1.5f;ring.Lavish=i==1;}
        f.Lasts(home+.75f);
        return born+go;
    }
}
