using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17, in place of casts whose subject another cast in play
// already had (rule 7). This file, six that fall on every foe: the Hive Oracle's omen tablets, the Dune Scorpid's
// cactus, the Troll Magi's puffer, the Flame Channeler's match, the Cinder Imp's chestnuts and the Hatchling's
// fire balloon.
public partial class Valley
{
    static Sculptor[] HandCasts22Table()=>[
        new("kind:52:1:Blight","omen tablets",(v,c)=>v.F52HcOmens(c),.1f),
        new("kind:54:1:Blight","barrel cactus",(v,c)=>v.F54HcCactus(c),.1f),
        new("kind:2:1:Blight","venom puffer",(v,c)=>v.F2HcPuffer(c),.1f),
        new("kind:77:1:Nova","struck match",(v,c)=>v.F77HcMatch(c),.14f),
        new("kind:64:1:Nova","popping chestnuts",(v,c)=>v.F64HcChestnuts(c),.12f),
        new("kind:74:1:Nova","fire balloon",(v,c)=>v.F74HcBalloon(c),.12f)];

    // ── Hive Oracle · Blight · omen tablets ──────────────────────────────────
    // The oracle deals a tablet of amber wax for every foe, six-sided like a
    // cell of comb, from a stack at its hand into a row. Each turns over and
    // shows the mark cut in it, a drooping sprig lit green. Then they are
    // sent: each strikes its foe, breaks in three and leaves a pall of green
    // dust on it.
    float F52HcOmens(Casting c)
    {
        Color wax=Rgb(.92f,.66f,.2f),waxDark=Rgb(.6f,.4f,.1f),mark=Rgb(.5f,.95f,.3f),pale=Rgb(.85f,1,.7f),deep=Rgb(.14f,.3f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,deal=.14f,turn=.36f,fly=.26f;
        c.Beats(formed:born+.36f,act:hit-.32f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        int count=c.Marks.Length;var stack=hand+ahead*.3f+SZ*.1f;
        HcCharge(f,c,hand,mark,pale,last-.32f);
        HcLamp(f.Hub("Deal lamp",stack+SZ*.4f),c,mark,6,2.8f,turn,last);
        for(int k=0;k<count;k++){
            int m=c.Marks[k];var foot=HcFoot(c,m);var chest=HcChest(c,m);float land=last+.03f*k-.03f*(count-1),go=land-fly,shows=turn+.04f*k;
            var inStack=stack+SZ*(.07f*k);var place=hand+ahead*.45f+across*(.62f*(k-(count-1)*.5f))+SZ*(.5f+.1f*MathF.Abs(MathF.Sin(k*1.9f)));
            var strike=chest+cam*.42f;var road=HcLob(place,strike,.55f);
            Vector3 Where(float t)=>t<deal+.03f*k?inStack:t<deal+.03f*k+.14f?inStack.Lerp(place,(t-deal-.03f*k)/.14f)+SZ*(.3f*MathF.Sin((t-deal-.03f*k)/.14f*MathF.PI)):t<go?place:road(Math.Min(1,(t-go)/fly));
            var tablet=HcTour(f,$"Tablet {m}",Where,0,land);
            // Lying flat in the stack, it stands up as it is dealt, back to the camera, then turns its face round.
            tablet.Animate=(p,t)=>{
                float stand=Math.Clamp((t-deal-.03f*k)/.14f,0,1),round=Math.Clamp((t-shows)/.12f,0,1),spin=t>go?(t-go)*13:0;
                var size=p.Node.Scale;p.Node.Basis=new Basis(SZ,MathF.PI*(1-round)+spin)*new Basis(across,-MathF.PI/2*(1-stand));p.Node.Scale=size;
            };
            tablet.Sizes.AddRange([(0,.2f),(.12f,1),(go,1.1f),(land,1.25f)]);
            var o=inStack;
            Piece Tb(Piece p,float from)=>HcSpan(On(p,tablet),from,land,.02f);
            var slab=Tb(f.Limb($"Wax {m}",o-cam*.035f,o+cam*.035f,.74f,wax,Surface.Plank),.02f+.02f*k);slab.Segments=6;
            var edge=Tb(f.Limb($"Wax rim {m}",o-cam*.045f,o-cam*.02f,.8f,waxDark,Surface.Plank),.03f+.02f*k);edge.Segments=6;
            var back=Tb(f.Add($"Back ring {m}",Shape.Torus,o-cam*.05f,.2f,.2f,waxDark,Surface.Bronze,Aim(cam)+new Vector3(90,0,0)),.04f+.02f*k);back.Thickness=.03f;back.Segments=6;back.Lavish=k%2==1;
            // The mark: a stem and two drooping leaves, cut in the face.
            var face=o+cam*.05f;
            Tb(f.Limb($"Mark stem {m}",face-SZ*.2f,face+SZ*.2f,.045f,mark,Surface.Plasma,.95f),shows-.02f);
            Tb(f.Limb($"Mark leaf {m}/a",face+SZ*.2f,face+across*.18f+SZ*.02f,.04f,mark,Surface.Plasma,.95f),shows);
            Tb(f.Limb($"Mark leaf {m}/b",face+SZ*.06f,face-across*.17f-SZ*.1f,.04f,mark,Surface.Plasma,.95f),shows+.02f).Lavish=k%2==1;
            Tb(f.Light($"Mark glow {m}",face,1.1f,mark,Surface.Corona,.5f),shows).Lavish=k%2==0;
            Brief(f.Light($"Shown {m}",place,1.5f,Colors.White.Lerp(mark,.4f),Surface.Starburst,.8f),shows+.06f,.16f,.3f).Lavish=k%2==1;
            HcWake(f,$"Omen trail {m}",road,go,fly,3,.7f,pale,deep);
            // It breaks on the foe in three and the dust of it settles.
            HcBurst(c,HcWorld(m),born+land,5,k==0?22:12);
            Brief(f.Light($"Foretold {m}",strike,2.7f,Colors.White.Lerp(mark,.35f),Surface.Starburst,.95f),land-.02f,.24f,.3f);
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+k;var out_=across*MathF.Cos(a)+SZ*MathF.Sin(a);var down=foot+cam*.5f+across*(.8f*MathF.Cos(a))+SZ*.07f;
                var shard=f.Limb($"Wax shard {m}/{i}",strike-cam*.03f,strike+cam*.03f,.4f,i==1?waxDark:wax,Surface.Plank);shard.Segments=6;shard.Path.AddRange([strike,strike+out_*.6f,down,down]);shard.PathAt.AddRange([0,.12f,.34f,.7f]);HcSpan(shard,land,land+.7f,.2f);shard.SwingDegrees=200;shard.Lavish=i==2;
            }
            for(int i=0;i<4;i++){var pall=f.Light($"Green dust {m}/{i}",chest+SpScatter(i+k,.4f)+SZ*.4f,1.2f,i%2==0?mark:deep,Surface.Smoke,.5f);Brief(pall,land+.05f*i,.85f,.5f);pall.Travel=-SZ*.5f;pall.GrowTo=1.8f;pall.Blend=i%2==0?Blend.Additive:Blend.Alpha;pall.Lavish=i>=2;}
            var hoop=f.Add($"Blight ring {m}",Shape.Torus,chest+SZ*.5f,.6f,.6f,mark,Surface.Mint);hoop.Thickness=.045f;hoop.Segments=24;Brief(hoop,land+.04f,.5f);hoop.Travel=-SZ*(SpEyes(m)*.8f);
            Brief(f.Floor($"Blighted {m}",foot+SZ*.1f,2.3f,mark,Surface.Fracture,.75f),land,.9f,.3f);
        }
        f.Lasts(last+1.05f);
        return born+last-.32f;
    }

    // ── Dune Scorpid · Blight · barrel cactus ────────────────────────────────
    // A barrel cactus is lobbed out over the enemy: a green drum with eight
    // ribs, rows of pale spines down them and a ring of pink flower on its
    // crown. It hangs turning, swells and lets its spines go as it turns,
    // three long ones into each foe and short ones into the ground, and
    // falls slack.
    float F54HcCactus(Casting c)
    {
        Color flesh=Rgb(.3f,.56f,.26f),rib=Rgb(.42f,.7f,.3f),spine=Rgb(.6f,.58f,.46f),bloom=Rgb(.95f,.4f,.6f),venom=Rgb(.6f,.95f,.2f),pale=Rgb(.9f,1,.6f),deep=Rgb(.14f,.3f,.06f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.3f,go=last-.6f,over=go+fly,fire=last-.14f,done=last+.5f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        var seat=SZ*1.5f+cam*.3f;var course=HcLob(hand,seat,.9f);var fallen=(cam*.6f) with{Z=.3f};
        HcCharge(f,c,hand,venom,pale,go);
        Vector3 Where(float t)=>t<go?hand:t<over?course((t-go)/fly):t<fire+.2f?seat:seat.Lerp(fallen,Math.Min(1,(t-fire-.2f)/.22f));
        var drum=HcTour(f,"Cactus",Where,0,done+.2f);
        drum.Animate=(p,t)=>{var size=p.Node.Scale;p.Node.Basis=new Basis(SZ,t*5.5f);p.Node.Scale=size;};
        drum.Sizes.AddRange([(0,.1f),(.26f,1),(over,1.1f),(fire-.1f,1.1f),(fire,1.4f),(fire+.12f,.9f),(done,.85f),(done+.2f,.3f)]);
        HcLamp(drum,c,venom,8,3.2f,.12f,done);
        var o=hand;
        Piece Cc(Piece p,float from,float until=99)=>HcSpan(On(p,drum),from,Math.Min(until,done+.2f),.12f);
        Cc(f.Ovoid("Barrel",o,SZ,.86f,1,flesh,Surface.Masonry),.03f);
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;var r=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            Cc(f.Ovoid($"Rib {i}",o+r*.36f,SZ,.2f,.92f,rib,Surface.Masonry),.04f+.008f*i).Lavish=i%2==1;
            // Three spines down each rib, of unequal length. They leave when it fires.
            for(int j=0;j<3;j++){
                var root=o+r*(.44f-.06f*Math.Abs(j-1))+SZ*(.3f*(j-1));var dir=(r+SZ*(.3f*(j-1))).Normalized();
                Cc(f.Limb($"Spine {i}/{j}",root,root+dir*(.2f+.08f*((i+j)%3)),.06f,spine,Surface.Ivory,kind:Shape.Cone),.08f+.008f*i,fire+.02f*i).Lavish=(i+j)%2==1;
            }
        }
        for(int i=0;i<6;i++){float a=i*MathF.Tau/6;var r=new Vector3(MathF.Cos(a),MathF.Sin(a),0);Cc(f.Limb($"Petal {i}",o+SZ*.46f+r*.08f,o+SZ*.58f+r*.3f,.16f,bloom,Surface.Folio,kind:Shape.Cone),.1f+.01f*i).Lavish=i%2==1;}
        Cc(f.Ovoid("Flower heart",o+SZ*.5f,SZ,.2f,.12f,pale,Surface.Mint),.1f);
        var glow=Cc(f.Light("Venom glow",o,2.2f,venom,Surface.Corona,.45f),over);glow.Sparks=(venom,36,1.4f,1.1f);
        HcWake(f,"Cactus wake",course,go,fly,5,1,pale,deep);
        // The spines go.
        HcBurst(c,c.Centre+Vector3.Up*1.4f,born+fire,6,24);
        Brief(f.Light("Lets go",seat,4,Colors.White.Lerp(venom,.3f),Surface.Starburst,.95f),fire-.02f,.3f,.3f);
        var burst=f.Add("Spine front",Shape.Torus,seat,.6f,.6f,pale,Surface.Plain,default,.8f);burst.Thickness=.035f;burst.Segments=40;Brief(burst,fire,.45f);burst.GrowTo=(c.Spread+1.6f)/.6f;burst.Travel=-SZ*1.2f;
        for(int i=0;i<12;i++){
            float a=i*MathF.Tau/12+.2f,far=1.2f+.5f*(i%3);var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var stuck=radial*far+SZ*.16f;var lean=(radial*.5f-SZ).Normalized();
            var quill=f.Limb($"Ground spine {i}",stuck-lean*.36f,stuck,.07f,i%2==0?spine:pale,Surface.Ivory,kind:Shape.Cone);
            quill.Path.AddRange([seat+radial*.4f,stuck-lean*.36f,stuck-lean*.36f]);quill.PathAt.AddRange([0,.12f+.02f*(i%3),.6f]);HcSpan(quill,fire+.012f*i,fire+.65f,.2f);quill.Lavish=i%2==1;
        }
        foreach(int m in c.Marks){
            int k=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);float land=last+.02f*k-.02f*(c.Marks.Length-1);
            for(int i=0;i<3;i++){
                var from=seat+SpScatter(i+k,.3f);var way=(chest-from).Normalized();var stuck=chest-way*.5f+SpScatter(i,.16f);
                var needle=f.Limb($"Long spine {m}/{i}",stuck-way*.5f,stuck,.085f-.01f*i,i==1?pale:spine,Surface.Ivory,kind:Shape.Cone);
                needle.Path.AddRange([from,stuck-way*.5f,stuck-way*.5f]);needle.PathAt.AddRange([0,land-fire+.02f*i,land-fire+.55f]);HcSpan(needle,fire,land+.55f,.2f);needle.Lavish=i==2;
                Brief(f.Streak($"Spine line {m}/{i}",from,stuck,.16f,pale,.55f,Surface.Slipstream),fire+.02f,.26f,.5f).Lavish=i!=0;
            }
            HcBurst(c,HcWorld(m),born+land,5,14);
            Brief(f.Light($"Pricked {m}",chest,2.6f,Colors.White.Lerp(venom,.35f),Surface.Starburst,.95f),land-.02f,.24f,.3f);
            for(int i=0;i<3;i++){var fume=f.Light($"Venom {m}/{i}",chest+SpScatter(i+k,.35f),1.3f,i==1?venom:deep,Surface.Smoke,.5f);Brief(fume,land+.06f*i,.8f,.5f);fume.Travel=SZ*.5f;fume.GrowTo=1.8f;fume.Blend=i==1?Blend.Additive:Blend.Alpha;fume.Lavish=i==2;}
            Brief(f.Floor($"Blighted {m}",foot+SZ*.1f,2.3f,venom,Surface.Fracture,.75f),land,.9f,.3f);
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Troll Magi · Blight · venom puffer ───────────────────────────────────
    // A puffer fish of venom swells at the witch doctor's hand: a spotted
    // ball with staring eyes, a pursed mouth, small fins and spines that
    // stand out as it fills. It bobs out over the enemy and blows: a stream
    // of bubbles goes down onto every foe and bursts there, and the fish,
    // let down, shoots off backward.
    float F2HcPuffer(Casting c)
    {
        Color hide=Rgb(.45f,.8f,.25f),bellyc=Rgb(.8f,.9f,.5f),spot=Rgb(.2f,.42f,.12f),white=Rgb(.6f,.62f,.58f),black=Rgb(.05f,.06f,.05f),lip=Rgb(.9f,.5f,.4f),venom=Rgb(.55f,1,.3f),pale=Rgb(.9f,1,.7f),deep=Rgb(.14f,.3f,.06f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,swim=.3f,go=last-.62f,over=go+swim,blow=last-.26f,spent=last+.14f,done=last+.5f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        var seat=SZ*1.6f+cam*.4f-ahead*.3f;var away=seat-ahead*3+SZ*.8f;
        Vector3 Out(float u)=>hand.Lerp(seat,u)+SZ*(.5f*MathF.Sin(u*MathF.PI)+.12f*MathF.Sin(u*MathF.PI*4));
        HcCharge(f,c,hand,venom,pale,go);
        Vector3 Where(float t)=>t<go?hand:t<over?Out((t-go)/swim):t<spent?seat+SZ*(.06f*MathF.Sin(t*20)):seat.Lerp(away,MathF.Pow(Math.Min(1,(t-spent)/(done-spent)),.6f));
        var fish=HcTour(f,"Puffer",Where,0,done);
        // It looks where it goes, then tips its mouth down at the foes.
        fish.Animate=(p,t)=>{float tip=Math.Clamp((t-over)/.1f,0,1)*.55f;var size=p.Node.Scale;p.Node.Basis=new Basis(left,tip);p.Node.Scale=size;};
        fish.Sizes.AddRange([(0,.1f),(.2f,.7f),(go,1.2f),(over,1.3f),(blow,1.45f),(blow+.12f,1.2f),(spent,.75f),(done,.5f)]);
        HcLamp(fish,c,venom,8,3.2f,.12f,done);
        var o=hand;
        Piece Pf(Piece p,float from,float until=99)=>HcSpan(On(p,fish),from,Math.Min(until,done),.1f);
        Pf(f.Ovoid("Ball",o,ahead,.9f,1,hide,Surface.Masonry),.03f);
        Pf(f.Ovoid("Belly",o-SZ*.14f+ahead*.04f,ahead,.8f,.86f,bellyc,Surface.Masonry),.04f);
        for(int i=0;i<5;i++){float a=i*1.3f-.4f;var r=(SZ*MathF.Cos(a)+left*MathF.Sin(a)+ahead*(.3f*MathF.Sin(i*2f))).Normalized();Pf(f.Ovoid($"Spot {i}",o+r*.44f,r,.22f-.03f*(i%3),.05f,spot,Surface.Masonry),.06f+.01f*i).Lavish=i%2==1;}
        var mouth=o+ahead*.5f-SZ*.04f;
        var lips=Pf(f.Add("Lips",Shape.Torus,mouth,.09f,.09f,lip,Surface.Mint,Aim(ahead)+new Vector3(90,0,0)),.07f);lips.Thickness=.045f;lips.Segments=14;
        for(int k=-1;k<=1;k+=2){
            var eyeAt=o+ahead*.34f+left*(k*.28f)+SZ*.18f;var look=(left*k+ahead*.6f+SZ*.3f).Normalized();
            Pf(f.Ovoid($"Eye {k}",eyeAt,look,.24f,.2f,white,Surface.Mint),.07f);
            Pf(f.Ovoid($"Pupil {k}",eyeAt+look*.09f,look,.11f,.05f,black,Surface.Runestone),.08f).Lavish=k<0;
            var fin=On(f.Hub($"Fin {k}",o+left*(k*.44f)-SZ*.02f),fish);fin.Hinge=ahead;for(int j=0;j<=40;j++)fin.Turn.Add((j*.07f,k*(j%2==0?30:-24)));
            for(int j=0;j<3;j++)HcSpan(On(f.Limb($"Fin ray {k}/{j}",o+left*(k*.44f)-SZ*.02f,o+left*(k*.74f)-ahead*(.1f*(j-1))-SZ*.04f,.12f,bellyc,Surface.Folio,kind:Shape.Cone),fin),.08f,done,.1f).Lavish=j==2;
        }
        for(int j=-1;j<=1;j++)Pf(f.Limb($"Tail ray {j}",o-ahead*.46f,o-ahead*.84f+SZ*(.2f*j),.16f,bellyc,Surface.Folio,kind:Shape.Cone),.08f).Lavish=j!=0;
        Pf(f.Limb("Back fin",o+SZ*.44f-ahead*.1f,o+SZ*.66f-ahead*.3f,.18f,hide,Surface.Folio,kind:Shape.Cone),.08f);
        // Spines: sixteen that stand out once it is full and lie down when it is spent.
        for(int i=0;i<16;i++){
            float a=i*2.4f,z=1-2*(i+.5f)/16;float r=MathF.Sqrt(1-z*z);var dir=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),z);if(dir.Dot(ahead)>.75f)continue;
            var prick=Pf(f.Limb($"Prickle {i}",o+dir*.44f,o+dir*(.62f+.06f*(i%3)),.07f,white,Surface.Ivory,kind:Shape.Cone),go-.16f+.008f*i,spent);prick.Sizes.AddRange([(0,.1f),(.1f,1)]);prick.Lavish=i%2==1;
        }
        HcWake(f,"Bob",Out,go,swim,5,.9f,pale,deep);
        // It blows.
        var spout=seat+(ahead*.85f-SZ*.5f).Normalized()*.75f;
        Brief(f.Light("Blows",spout,3,Colors.White.Lerp(venom,.3f),Surface.Starburst,.9f),blow-.02f,.26f,.3f);
        HcBurst(c,c.Centre+Vector3.Up*1.5f,born+blow,4,12);
        foreach(int m in c.Marks){
            int k=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);float land=last+.02f*k-.02f*(c.Marks.Length-1);
            Vector3 Stream(float u)=>spout.Lerp(chest,u)+SZ*(.25f*MathF.Sin(u*MathF.PI));
            for(int i=0;i<7;i++){
                float size=.16f+.16f*MathF.Abs(MathF.Sin(i*2.1f+k)),start=blow+.03f*i+.01f*k,span=land-blow;
                var bubble=f.Ovoid($"Bubble {m}/{i}",spout,SZ,size,size,i%3==0?pale:venom,Surface.Plasma,.55f);for(int q=0;q<=8;q++)bubble.Path.Add(Stream(q/8f)+SpScatter(i+k,.22f)*MathF.Sin(q/8f*MathF.PI));
                bubble.Duration=span;HcSpan(bubble,start,start+span,.02f);bubble.Lavish=i%2==1;
                var popAt=chest+SpScatter(i+k,.3f);
                var pop=f.Add($"Pop {m}/{i}",Shape.Torus,popAt,size*.5f,size*.5f,pale,Surface.Plain,default,.8f);pop.Thickness=.025f;pop.Segments=16;pop.Facing=Facing.FaceCamera;Brief(pop,start+span,.2f);pop.GrowTo=2.6f;pop.Lavish=i%2==1;
            }
            HcBurst(c,HcWorld(m),born+land,5,12);
            Brief(f.Light($"Burst on {m}",chest,2.6f,Colors.White.Lerp(venom,.35f),Surface.Starburst,.95f),land-.02f,.24f,.3f);
            for(int i=0;i<3;i++){var fume=f.Light($"Venom fume {m}/{i}",chest+SpScatter(i+k,.35f),1.3f,i==1?venom:deep,Surface.Smoke,.5f);Brief(fume,land+.06f*i,.8f,.5f);fume.Travel=SZ*.5f;fume.GrowTo=1.8f;fume.Blend=i==1?Blend.Additive:Blend.Alpha;fume.Lavish=i==2;}
            for(int i=0;i<3;i++){var at=foot+new Vector3(.6f*MathF.Cos(i*2.1f+k),.6f*MathF.Sin(i*2.1f+k),.1f);HcGrow(f.Ovoid($"Froth {m}/{i}",at,SZ,.2f+.08f*i,.2f,i==1?pale:venom,Surface.Plasma,.6f),land+.1f+.07f*i,.12f,land+.5f+.07f*i,.05f).Lavish=i!=1;}
            Brief(f.Floor($"Blighted {m}",foot+SZ*.1f,2.3f,venom,Surface.Fracture,.75f),land,.9f,.3f);
        }
        for(int i=0;i<4;i++){var jet=f.Ovoid($"Let-down {i}",seat,SZ,.18f,.18f,pale,Surface.Plasma,.6f);jet.Path.AddRange([seat,seat.Lerp(away,.2f+.15f*i)]);Brief(jet,spent+.03f*i,.3f);jet.GrowTo=.3f;jet.Lavish=i%2==1;}
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Flame Channeler · Nova · struck match ────────────────────────────────
    // A match as long as the channeler's arm is drawn down a rough strip that
    // hangs in the air, and its head takes. It is flicked into the middle of
    // the enemy, turning, and where it lands the flame leaps out in a ring:
    // tongues run along the ground to every foe and stand up under them. The
    // stick lies there burnt black and curling.
    float F77HcMatch(Casting c)
    {
        Color wood=Rgb(.6f,.5f,.34f),head=Rgb(.7f,.14f,.1f),strip=Rgb(.2f,.16f,.16f),fire=Rgb(1,.55f,.12f),white=Rgb(1,.95f,.7f),ember=Rgb(.9f,.25f,.08f),char_=Rgb(.08f,.07f,.07f),smoke=Rgb(.2f,.18f,.18f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,strike=last-.58f,go=last-.4f,fly=.3f,land=go+fly,done=last+.6f;
        c.Beats(formed:born+.3f,act:hit-.58f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        var top=hand+SZ*.9f+cam*.3f;var low=hand-SZ*.1f+cam*.3f+ahead*.3f;var rest=SZ*.34f;var course=HcLob(low,rest,1.3f);
        HcCharge(f,c,hand,fire,white,go);
        // The strip it is struck on.
        var grit=f.Limb("Striking strip",top+ahead*.1f+SZ*.1f,low+ahead*.14f-SZ*.1f,.26f,strip,Surface.Masonry);grit.Segments=6;HcGrow(grit,.06f,.14f,go+.08f,.12f);
        Vector3 Where(float t)=>t<strike?top:t<strike+.1f?top.Lerp(low,(t-strike)/.1f):t<go?low:t<land?course((t-go)/fly):rest;
        var stick=HcTour(f,"Match",Where,0,done+.2f);
        // Held head down to strike; end over end in the air; flat on the ground after.
        stick.Animate=(p,t)=>{var size=p.Node.Scale;p.Node.Basis=t<go?Basis.Identity:t<land?new Basis(left,(t-go)*15):new Basis(left,MathF.PI/2);p.Node.Scale=size;};
        stick.Sizes.AddRange([(0,.1f),(.24f,1.15f),(done,1.15f),(done+.2f,.4f)]);
        HcLamp(stick,c,fire,8,3.6f,strike+.08f,done);
        var o=top;
        Piece Mt(Piece p,float from,float until=99)=>HcSpan(On(p,stick),from,Math.Min(until,done+.2f),.12f);
        // The stick, in three lengths: the two nearest the head char and curl when it has burnt.
        Vector3[] joint=[o+SZ*1.2f,o+SZ*.7f,o+SZ*.3f,o-SZ*.1f];
        var whole=Mt(f.Limb("Stick",joint[0],joint[1],.13f,wood,Surface.Plank),.03f);whole.Segments=6;
        Piece carrier=stick;
        for(int i=1;i<3;i++){
            var bend=On(f.Hub($"Stick joint {i}",joint[i]),carrier);bend.Hinge=cam;bend.Turn.AddRange([(0,0),(land+.1f,0),(land+.45f,22*i),(done,30*i)]);
            var fresh=HcSpan(On(f.Limb($"Stick length {i}",joint[i],joint[i+1],.13f,wood,Surface.Plank),bend),.03f+.02f*i,land+.12f,.1f);fresh.Segments=6;
            var burnt=HcSpan(On(f.Limb($"Charred length {i}",joint[i],joint[i+1],.11f-.02f*i,char_,Surface.Runestone),bend),land+.06f,done+.2f,.15f);burnt.Segments=6;
            carrier=bend;
        }
        var tip=joint[3];
        HcSpan(On(f.Ovoid("Head",tip-SZ*.1f,SZ,.26f,.36f,head,Surface.Masonry),carrier),.06f,land+.1f,.1f);
        HcSpan(On(f.Ovoid("Burnt head",tip-SZ*.1f,SZ,.2f,.28f,char_,Surface.Runestone),carrier),land+.06f,done+.2f,.15f);
        // The flame on the head, from the strike until it lands.
        var flame=On(f.Hub("Match flame",tip-SZ*.1f),carrier);flame.StartAt=strike+.07f;flame.Sizes.Add((0,.2f));for(int j=0;j<8;j++)flame.Sizes.Add((.08f+.06f*j,1+.2f*MathF.Sin(j*2.3f)));
        Piece Fm(Piece p)=>HcSpan(On(p,flame),strike+.07f,land+.04f,.04f);
        Fm(f.Ovoid("Flame",tip-SZ*.1f,SZ,.56f,.7f,fire,Surface.Plasma,.85f)).UvScroll=new(0,-3);
        Fm(f.Ovoid("Flame heart",tip-SZ*.1f,SZ,.3f,.4f,white,Surface.Plasma,.95f)).Sparks=(fire,40,1.6f,1.1f);
        Fm(f.Light("Flame glow",tip-SZ*.1f,2,fire,Surface.Corona,.55f));
        Brief(f.Light("Takes",low-SZ*.2f,3,Colors.White.Lerp(fire,.3f),Surface.Starburst,.95f),strike+.07f,.26f,.3f);
        for(int i=0;i<6;i++){var from=top.Lerp(low,.3f+.12f*i)+ahead*.1f;var grain=f.Light($"Struck spark {i}",from,.3f,white,Surface.Spark,.95f);grain.Path.AddRange([from,from+ahead*(.3f+.1f*(i%3))+cam*.2f-SZ*.3f]);Brief(grain,strike+.014f*i,.22f);grain.Lavish=i%2==1;}
        Brief(f.Streak("Strike line",top,low,.24f,white,.6f,Surface.Slipstream),strike,.24f,.5f);
        HcWake(f,"Match smoke",course,go,fly,6,1,fire,smoke);
        // It lands and the flame leaps out.
        HcBurst(c,c.Centre+Vector3.Up*.4f,born+land,8,40);
        Brief(f.Light("Leaps out",rest,5,Colors.White.Lerp(fire,.3f),Surface.Starburst,.95f),land-.02f,.32f,.3f);
        var front=f.Add("Fire front",Shape.Torus,SZ*.2f,.5f,.5f,white,Surface.Plain,default,.85f);front.Thickness=.06f;front.Segments=40;Brief(front,land,last-land+.14f);front.GrowTo=(c.Spread+1.4f)/.5f;
        Brief(f.Floor("Scorch",SZ*.1f,c.Spread*2+2.6f,ember,Surface.Fracture,.7f),land+.03f,1,.3f);
        for(int i=0;i<14;i++){
            float a=i*MathF.Tau/14+.1f,far=1.3f+.7f*MathF.Abs(MathF.Sin(i*1.9f));var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var tongue=f.Limb($"Ground tongue {i}",radial*.3f+SZ*.12f,radial*far+SZ*(.3f+.2f*(i%2)),.3f,i%3==0?white:fire,Surface.Plasma,.85f,Shape.Cone);HcGrow(tongue,land+.01f*i,.12f,land+.4f+.01f*i,.12f,.2f);tongue.UvScroll=new(0,-3);tongue.Lavish=i%2==1;
        }
        foreach(int m in c.Marks){
            int k=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);float reach=last+.02f*k-.02f*(c.Marks.Length-1);
            var run=f.Limb($"Running fire {m}",SZ*.14f,foot+SZ*.14f,.22f,fire,Surface.Plasma,.8f);HcGrow(run,land,reach-land,reach+.2f,.15f,.1f);run.UvScroll=new(0,-5);
            for(int i=0;i<3;i++){
                var at=foot+SpScatter(i+k,.3f) with{Z=.1f};
                var pillar=f.Limb($"Flame under {m}/{i}",at,at+SZ*(1.3f+.4f*(i%2))+SpScatter(i,.1f),.6f-.12f*i,i==1?white:fire,Surface.Plasma,.85f,Shape.Cone);HcGrow(pillar,reach+.02f*i,.1f,reach+.45f,.15f,.15f);pillar.UvScroll=new(0,-4);pillar.Lavish=i==2;
            }
            HcBurst(c,HcWorld(m),born+reach,6,18);
            Brief(f.Light($"Burnt {m}",chest,2.8f,Colors.White.Lerp(fire,.35f),Surface.Starburst,.95f),reach-.02f,.26f,.3f);
            for(int i=0;i<2;i++){var soot=f.Light($"Soot {m}/{i}",chest+SpScatter(i+k,.35f),1.4f,i==0?fire:smoke,Surface.Smoke,.5f);Brief(soot,reach+.08f*i,.8f,.5f);soot.Travel=SZ*.8f;soot.GrowTo=1.9f;soot.Blend=i==0?Blend.Additive:Blend.Alpha;soot.Lavish=i==1;}
            Brief(f.Floor($"Cinders {m}",foot+SZ*.11f,2.2f,ember,Surface.Corona,.6f),reach,.8f,.4f);
        }
        for(int i=0;i<3;i++){var curl=f.Light($"Burnt smoke {i}",rest+SZ*(.2f+.2f*i),.9f+.2f*i,smoke,Surface.Smoke,.55f);curl.Blend=Blend.Alpha;Brief(curl,land+.3f+.08f*i,.7f,.5f);curl.Travel=SZ*.8f;curl.GrowTo=1.8f;curl.Lavish=i==2;}
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Cinder Imp · Nova · popping chestnuts ────────────────────────────────
    // The imp tosses up a handful of chestnuts, glossy brown with a pale cap
    // and no two the same size, and holds its fire under them. They redden
    // and shake and then pop, one after another: each shoots off at a foe and
    // splits on it in a puff of flame, and the last two crack into the
    // ground between.
    float F64HcChestnuts(Casting c)
    {
        Color shell=Rgb(.45f,.22f,.1f),capc=Rgb(.6f,.5f,.36f),fleshc=Rgb(.95f,.8f,.4f),fire=Rgb(1,.5f,.12f),white=Rgb(1,.95f,.7f),ember=Rgb(.9f,.25f,.08f),smoke=Rgb(.2f,.18f,.18f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,roast=.3f,fly=.2f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        int count=c.Marks.Length,nuts=count+2;var nest=hand+ahead*.3f+SZ*.55f+cam*.2f;
        HcCharge(f,c,hand,fire,white,last-.3f);
        HcLamp(f.Hub("Roasting lamp",nest),c,fire,7,3,.2f,last);
        // The fire held under them.
        for(int i=0;i<3;i++){var lick=f.Limb($"Roasting flame {i}",nest-SZ*.7f+across*(.2f*(i-1)),nest-SZ*(.2f-.1f*(i%2))+across*(.26f*(i-1)),.36f,i==1?white:fire,Surface.Plasma,.8f,Shape.Cone);HcGrow(lick,.16f+.04f*i,.14f,last-.02f,.15f,.2f);lick.UvScroll=new(0,-4);lick.Lavish=i==2;}
        for(int n=0;n<nuts;n++){
            bool atFoe=n<count;int m=atFoe?c.Marks[n]:-1;float size=.34f+.14f*MathF.Abs(MathF.Sin(n*2.3f)),land=atFoe?last+.03f*n-.03f*(count-1):last-.08f+.05f*(n-count),pop=land-fly;
            float a=n*MathF.Tau/nuts;var place=nest+across*(.42f*MathF.Cos(a))+SZ*(.3f*MathF.Sin(a))+cam*(.1f*MathF.Sin(n*2f));
            var target=atFoe?HcChest(c,m):(SZ*.2f+across*(.9f*(n-count)*2-.9f));var way=(target-place).Normalized();var stop=target-way*.3f;
            // Tossed up from the hand, shaking harder as it heats, then gone in a straight line.
            Vector3 Where(float t)=>t<.06f+.02f*n?hand:t<roast?hand.Lerp(place,(t-.06f-.02f*n)/(roast-.06f-.02f*n))+SZ*(.5f*MathF.Sin((t-.06f-.02f*n)/(roast-.06f-.02f*n)*MathF.PI)):t<pop?place+SpScatter(n,.05f)*MathF.Sin(t*50)*((t-roast)/Math.Max(.05f,pop-roast)):place.Lerp(stop,Math.Min(1,(t-pop)/fly));
            var nut=HcTour(f,$"Chestnut {n}",Where,0,land);
            nut.Animate=(p,t)=>{var size_=p.Node.Scale;p.Node.Basis=new Basis((SZ+across*.3f).Normalized(),t*(t<pop?3:22)+n);p.Node.Scale=size_;};
            nut.Sizes.AddRange([(0,.2f),(.12f,1),(pop-.04f,1.1f),(pop,1.35f),(land,1.2f)]);
            var o=hand;
            Piece Nt(Piece p,float from)=>HcSpan(On(p,nut),from,land,.02f);
            Nt(f.Ovoid($"Shell {n}",o,SZ,size,size*.86f,shell,Surface.Plank),.04f+.02f*n);
            Nt(f.Ovoid($"Cap {n}",o-SZ*(size*.3f),SZ,size*.7f,size*.3f,capc,Surface.Masonry),.05f+.02f*n);
            Nt(f.Limb($"Point {n}",o+SZ*(size*.36f),o+SZ*(size*.56f),size*.2f,shell,Surface.Plank,kind:Shape.Cone),.05f+.02f*n).Lavish=n%2==1;
            var heat=Nt(f.Ovoid($"Heat {n}",o,SZ,size*1.1f,size*.95f,ember,Surface.Plasma,.7f),roast+.03f*n);heat.Sizes.AddRange([(0,.3f),(Math.Max(.06f,pop-roast-.03f*n),1.05f)]);
            if(n==0)heat.Sparks=(fire,36,1.5f,1.1f);
            Brief(f.Light($"Pop {n}",place,1.9f,Colors.White.Lerp(fire,.3f),Surface.Starburst,.9f),pop-.01f,.16f,.3f).Lavish=n%2==1;
            var ring=f.Add($"Pop ring {n}",Shape.Torus,place,.2f,.2f,white,Surface.Plain,Aim(way)+new Vector3(90,0,0),.8f);ring.Thickness=.035f;ring.Segments=18;Brief(ring,pop,.24f);ring.GrowTo=3;ring.Lavish=n%2==0;
            Brief(f.Streak($"Shot line {n}",place,stop,.2f,white,.55f,Surface.Slipstream),pop+.02f,.24f,.5f).Lavish=n%2==1;
            HcWake(f,$"Roast smoke {n}",u=>place.Lerp(stop,u),pop,fly,3,.6f,fire,smoke);
            // It splits: two halves of shell, the yellow kernel, and a puff of flame.
            for(int s=-1;s<=1;s+=2){
                var side=HcAcross(way)*s;var down=(stop+side*(.7f+.1f*n)) with{Z=.07f};
                var half=f.Ovoid($"Half shell {n}/{s}",stop,side,size,size*.4f,shell,Surface.Plank);half.Path.AddRange([stop,stop.Lerp(down,.5f)+SZ*.4f,down,down]);half.PathAt.AddRange([0,.14f,.32f,.7f]);HcSpan(half,land,land+.7f,.2f);half.SwingDegrees=220*s;half.Lavish=s>0;
            }
            var kernel=f.Ovoid($"Kernel {n}",stop,SZ,size*.7f,size*.6f,fleshc,Surface.Masonry);kernel.Path.AddRange([stop,stop+SZ*.5f,stop with{Z=.1f}]);kernel.PathAt.AddRange([0,.14f,.36f]);HcSpan(kernel,land,land+.5f,.15f);kernel.Lavish=n%2==1;
            var puff=f.Limb($"Puff of flame {n}",stop-SZ*.2f,stop+SZ*(.8f+.3f*(n%2)),.6f,fire,Surface.Plasma,.85f,Shape.Cone);HcGrow(puff,land,.08f,land+.34f,.15f,.2f);puff.UvScroll=new(0,-4);
            if(atFoe){
                var foot=HcFoot(c,m);
                HcBurst(c,HcWorld(m),born+land,6,n==0?26:14);
                Brief(f.Light($"Cracked on {m}",target,2.8f,Colors.White.Lerp(fire,.35f),Surface.Starburst,.95f),land-.02f,.26f,.3f);
                for(int i=0;i<2;i++){var soot=f.Light($"Soot {m}/{i}",target+SpScatter(i+n,.35f),1.4f,i==0?fire:smoke,Surface.Smoke,.5f);Brief(soot,land+.08f*i,.8f,.5f);soot.Travel=SZ*.8f;soot.GrowTo=1.9f;soot.Blend=i==0?Blend.Additive:Blend.Alpha;soot.Lavish=i==1;}
                Brief(f.Floor($"Cinders {m}",foot+SZ*.11f,2.2f,ember,Surface.Fracture,.7f),land,.9f,.3f);
            }else{
                Brief(f.Light($"Cracked {n}",stop,2.2f,Colors.White.Lerp(fire,.35f),Surface.Starburst,.9f),land-.02f,.22f,.3f).Lavish=true;
                Brief(f.Floor($"Scorch {n}",stop with{Z=.1f},1.6f,ember,Surface.Fracture,.7f),land,.8f,.3f).Lavish=n%2==1;
            }
        }
        HcBurst(c,c.Centre+Vector3.Up*.4f,born+last-.06f,5,20);
        f.Lasts(last+1.05f);
        return born+last-.3f;
    }

    // ── Hatchling · Nova · fire balloon ──────────────────────────────────────
    // The hatchling puffs and a bubble of flame swells at its mouth like a
    // balloon: a skin with fire turning inside it, bands of light round it
    // and a knot where it was blown. It breaks free, wobbles out over the
    // enemy and pops. Burning scraps of its skin fall on every foe and fire
    // rains down under it.
    float F74HcBalloon(Casting c)
    {
        Color skin=Rgb(1,.6f,.2f),fire=Rgb(1,.45f,.1f),white=Rgb(1,.95f,.7f),ember=Rgb(.9f,.25f,.08f),knotc=Rgb(.7f,.3f,.1f),smoke=Rgb(.2f,.18f,.18f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,free=last-.5f,drift=.36f,over=free+drift,pop=last-.08f;
        c.Beats(formed:born+.4f,act:hit-.5f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        var mouth=hand+SZ*.1f;var seat=SZ*1.7f+cam*.3f;
        Vector3 Float(float u)=>mouth.Lerp(seat,u)+SZ*(.5f*MathF.Sin(u*MathF.PI))+HcAcross(ahead)*(.2f*MathF.Sin(u*MathF.PI*3));
        HcCharge(f,c,hand,fire,white,free);
        Vector3 Where(float t)=>t<free?mouth+ahead*(.5f*Math.Min(1,t/free))+SZ*(.3f*Math.Min(1,t/free)):t<over?Float((t-free)/drift)+ahead*(.5f*(1-(t-free)/drift))+SZ*(.3f*(1-(t-free)/drift)):seat;
        var bag=HcTour(f,"Fire balloon",Where,0,pop+.02f);
        bag.Animate=(p,t)=>{var size=p.Node.Scale;p.Node.Basis=new Basis(left,.12f*MathF.Sin(t*9))*new Basis(SZ,t*1.2f);p.Node.Scale=size;};
        // It swells while it is blown, and wobbles like jelly once it is free.
        bag.Sizes.Add((0,.1f));for(int j=1;j<=6;j++)bag.Sizes.Add((free*j/6f,.22f*j+(j%2==0?.06f:0)));
        for(int j=0;j<6;j++)bag.Sizes.Add((free+.06f+.06f*j,1.4f+(j%2==0?.12f:-.08f)));bag.Sizes.Add((pop-.03f,1.5f));bag.Sizes.Add((pop,1.9f));
        HcLamp(bag,c,fire,9,3.6f,.1f,pop);
        var o=mouth;
        Piece Bg(Piece p,float from)=>HcSpan(On(p,bag),from,pop+.02f,.02f);
        var membrane=Bg(f.Ovoid("Skin",o,SZ,1,1.12f,skin,Surface.Plasma,.5f),.03f);membrane.Blend=Blend.Alpha;membrane.UvScroll=new(.15f,.25f);
        var inside=Bg(f.Ovoid("Fire inside",o+SZ*.04f,SZ,.6f,.7f,fire,Surface.Plasma,.85f),.05f);inside.UvScroll=new(.6f,-1.5f);inside.Sparks=(white,36,1.4f,1.1f);
        Bg(f.Ovoid("Fire heart",o+SZ*.02f,SZ,.3f,.36f,white,Surface.Plasma,.9f),.06f);
        for(int i=0;i<3;i++){var bandRing=Bg(f.Add($"Band {i}",Shape.Torus,o+SZ*(.26f-.26f*i),.5f-.07f*Math.Abs(i-1)*2,.5f-.07f*Math.Abs(i-1)*2,white,Surface.Plain,default,.6f),.06f+.02f*i);bandRing.Thickness=.02f;bandRing.Segments=28;bandRing.Lavish=i==1;}
        Bg(f.Limb("Neck",o-SZ*.5f,o-SZ*.7f,.2f,knotc,Surface.Masonry,kind:Shape.Cone),.04f);
        var tie=Bg(f.Add("Knot",Shape.Torus,o-SZ*.62f,.07f,.07f,knotc,Surface.Masonry),.05f);tie.Thickness=.04f;tie.Segments=14;
        Bg(f.Light("Shine",o+cam*.4f+SZ*.3f,.6f,Colors.White,Surface.Starburst,.6f),.1f);
        Brief(f.Light("Breaks free",mouth+ahead*.3f,2.4f,Colors.White.Lerp(fire,.3f),Surface.Starburst,.85f),free-.02f,.2f,.3f);
        for(int i=0;i<3;i++){var breath=f.Limb($"Blown {i}",mouth,mouth+ahead*.5f+SZ*.3f,.3f-.06f*i,i==1?white:fire,Surface.Plasma,.7f,Shape.Cone);Brief(breath,.08f+free*i/3f,.2f,.4f);breath.Lavish=i==1;}
        HcWake(f,"Hot air",Float,free,drift,5,1,fire,smoke);
        // It pops.
        HcBurst(c,c.Centre+Vector3.Up*1.6f,born+pop,8,30);
        Brief(f.Light("Pops",seat,5,Colors.White.Lerp(fire,.3f),Surface.Starburst,.95f),pop-.02f,.32f,.3f);
        var shock=f.Add("Pop ring",Shape.Torus,seat,.6f,.6f,white,Surface.Plain,default,.85f);shock.Thickness=.05f;shock.Segments=40;Brief(shock,pop,.4f);shock.GrowTo=(c.Spread+1.4f)/.6f;shock.Travel=-SZ*1.3f;
        for(int i=0;i<10;i++){
            float a=i*MathF.Tau/10;var out_=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var down=out_*(1+.6f*(i%3))+SZ*.1f;
            var rain=f.Ovoid($"Fire rain {i}",seat,SZ,.2f+.08f*(i%2),.36f,i%2==0?fire:white,Surface.Plasma,.9f);rain.Path.AddRange([seat,seat+out_*.6f+SZ*.2f,down]);rain.PathAt.AddRange([0,.1f,.3f]);HcSpan(rain,pop+.008f*i,pop+.32f,.03f);rain.Lavish=i%2==1;
            Brief(f.Floor($"Rain scorch {i}",down,.8f,ember,Surface.Starburst,.7f),pop+.3f,.4f,.4f).Lavish=true;
        }
        foreach(int m in c.Marks){
            int k=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);float land=last+.02f*k-.02f*(c.Marks.Length-1);
            // A scrap of the skin, still burning, flutters down onto the foe.
            var crown=HcCrown(c,m);var road=HcLob(seat,chest,.3f);
            var scrap=f.Ovoid($"Burning scrap {m}",seat,cam,.5f,.07f,skin,Surface.Mint);for(int q=0;q<=8;q++)scrap.Path.Add(road(q/8f)+HcAcross(cam)*(.16f*MathF.Sin(q*1.6f)));scrap.Duration=land-pop;HcSpan(scrap,pop,land+.02f,.03f);scrap.SwingDegrees=300;
            var burning=f.Limb($"Scrap flame {m}",seat,seat+SZ*.5f,.3f,fire,Surface.Plasma,.85f,Shape.Cone);for(int q=0;q<=8;q++)burning.Path.Add(road(q/8f));burning.Duration=land-pop;HcSpan(burning,pop,land+.02f,.03f);burning.Lavish=k%2==1;
            for(int i=0;i<3;i++){
                var at=foot+SpScatter(i+k,.3f) with{Z=.1f};
                var pillar=f.Limb($"Flame on {m}/{i}",at,at+SZ*(1.2f+.4f*(i%2))+SpScatter(i,.1f),.56f-.12f*i,i==1?white:fire,Surface.Plasma,.85f,Shape.Cone);HcGrow(pillar,land+.02f*i,.1f,land+.45f,.15f,.15f);pillar.UvScroll=new(0,-4);pillar.Lavish=i==2;
            }
            HcBurst(c,HcWorld(m),born+land,6,16);
            Brief(f.Light($"Alight {m}",chest,2.8f,Colors.White.Lerp(fire,.35f),Surface.Starburst,.95f),land-.02f,.26f,.3f);
            for(int i=0;i<2;i++){var soot=f.Light($"Soot {m}/{i}",chest+SpScatter(i+k,.35f),1.4f,i==0?fire:smoke,Surface.Smoke,.5f);Brief(soot,land+.08f*i,.8f,.5f);soot.Travel=SZ*.8f;soot.GrowTo=1.9f;soot.Blend=i==0?Blend.Additive:Blend.Alpha;soot.Lavish=i==1;}
            Brief(f.Floor($"Cinders {m}",foot+SZ*.11f,2.2f,ember,Surface.Fracture,.7f),land,.9f,.3f);
        }
        f.Lasts(last+1.05f);
        return born+free;
    }
}
