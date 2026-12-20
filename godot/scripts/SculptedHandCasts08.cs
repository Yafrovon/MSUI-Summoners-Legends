using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17. This file: the Cloud Serpent's storm cloud, the Forest
// Grell's eye-bolas, puffball and flytrap, the Stone Gargoyle's window, and the Glade Keeper's antlered spark,
// leaf bud and stream of leaves.
public partial class Valley
{
    static Sculptor[] HandCasts08Table()=>[
        new("shelf:hand:kind:43:1:Volley","forked storm cloud",(v,c)=>v.F43HcArcSpines(c),.1f),
        new("shelf:hand:kind:45:0","eye-bolas",(v,c)=>v.F45HcEyeBolas(c),.05f),
        new("kind:45:1:Plague","puffball",(v,c)=>v.F45HcSporePouch(c),.08f),
        new("shelf:hand:kind:45:2:DrainLife","flytrap on a vine",(v,c)=>v.F45HcSapFeast(c),.12f),
        new("kind:46:1:Howl","moonlit window",(v,c)=>v.F46HcHowl(c),0),
        new("kind:47:0","antlered spark",(v,c)=>v.F47HcAntlerSpark(c),.05f),
        new("kind:47:1:Mend","leaf bud",(v,c)=>v.F47HcMend(c),0),
        new("kind:47:1:Pulse","stream of leaves",(v,c)=>v.F47HcForestWind(c),0)];

    // ── Cloud Serpent · Arc Spines · forked storm cloud ──────────────────────
    // A dark cloud in two lobes gathers over the serpent, flickering inside.
    // Three crooked arrows of lightning, each with a head and a forked tail,
    // leave its underside for the enemy, and three more follow.
    float F43HcArcSpines(Casting c)
    {
        Color cloud=Rgb(.2f,.26f,.36f),rim=Rgb(.5f,.62f,.75f),bolt=Rgb(.6f,.9f,1),hot=Rgb(.95f,1,1),dusk=Rgb(.08f,.14f,.24f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.16f,gone=last+.4f;
        c.Beats(formed:born+.3f,act:hit-.4f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        var over=hand+SZ*1.6f-ahead*.2f;
        HcCharge(f,c,hand,bolt,hot,last-.42f);
        var bank=f.Hub("Cloud",over);
        bank.Sizes.AddRange([(0,.1f),(.28f,1),(last-.22f,1),(last-.18f,1.1f),(last-.06f,1),(last,1.12f),(last+.12f,1),(gone,.3f)]);
        HcLamp(bank,c,bolt,7,2.6f,.15f,gone);
        Piece K(Piece p,float from)=>HcSpan(On(p,bank),from,gone,.2f);
        (float x,float z,float w)[] lobes=[(-.7f,.05f,1.2f),(.65f,.1f,1.1f),(-.15f,.42f,.9f),(-1.35f,-.02f,.7f),(1.3f,0,.65f),(.25f,-.2f,.8f)];
        for(int i=0;i<lobes.Length;i++){
            var (x,z,w)=lobes[i];
            K(f.Ovoid($"Lobe {i}",over+across*x+SZ*z+cam*(.1f*(i%2)),SZ,w,w*.75f,i%3==2?rim:cloud,Surface.Runestone),.04f*i).Lavish=i==5;
        }
        for(int i=0;i<2;i++){
            var inner=K(f.Light($"Inner flash {i}",over+across*(.7f*(i*2-1)),1.8f,hot,Surface.Starburst,.8f),.3f);inner.FlashEvery=.17f+.06f*i;inner.FlashOn=.05f;
        }
        for(int wave=0;wave<2;wave++)for(int i=0;i<3;i++){
            int m=c.Marks[(i+wave)%c.Marks.Length];var chest=HcChest(c,m)+SZ*(.2f*(i-1));var foot=HcFoot(c,m);
            float land=wave==0?last-.22f+.04f*i:last+.04f*i,go=land-fly;
            var from=over+across*(.7f*(i-1))-SZ*.4f;var way=(chest-from).Normalized();var side=way.Cross(cam).Normalized();
            Vector3 Road(float u)=>from.Lerp(chest-way*.3f,u);
            var arrow=HcRide(f,$"Arrow {wave}/{i}",Road,go-.03f,go,fly);
            HcLamp(arrow,c,bolt,4.5f,3,.02f,fly+.03f);
            Piece A(Piece p)=>HcSpan(On(p,arrow),go-.03f,land,.02f);
            // Three crooked lengths, a head and a fork.
            Vector3[] kink=[from-way*.9f,from-way*.55f+side*.16f,from-way*.2f-side*.14f,from+way*.15f];
            for(int j=0;j<3;j++)A(f.Limb($"Shaft {wave}/{i}/{j}",kink[j],kink[j+1],.1f,j==1?hot:bolt,Surface.Plasma,.95f));
            A(f.Limb($"Head {wave}/{i}",from+way*.1f,from+way*.55f,.26f,hot,Surface.Plasma,.95f,Shape.Cone));
            for(int k=-1;k<=1;k+=2)A(f.Limb($"Fork {wave}/{i}/{k}",kink[0],kink[0]-way*.3f+side*(k*.2f),.06f,bolt,Surface.Plasma,.95f,Shape.Cone)).Lavish=k>0;
            Brief(f.Light($"Loosed {wave}/{i}",from,1.6f,hot,Surface.Starburst,.9f),go-.02f,.16f,.3f).Lavish=i!=1;
            var after=f.Streak($"After-image {wave}/{i}",from,chest,.3f,bolt,.6f,Surface.Slipstream);Brief(after,go+.03f,.28f,.5f);after.Lavish=i!=1;
            if(wave==1||i==0)HcBurst(c,HcWorld(m),born+land,4,wave==1?14:6);
            Brief(f.Light($"Jolt {wave}/{i}",chest,2.2f,Colors.White.Lerp(bolt,.3f),Surface.Starburst,.95f),land-.02f,.22f,.3f);
            for(int k=0;k<2;k++){
                var away=foot+SpScatter(i+wave*3+k,1.1f)+SZ*.08f;
                var crawl=f.Limb($"Crawl {wave}/{i}/{k}",chest-SZ*.3f,chest.Lerp(away,.5f)+SpScatter(k+i,.2f),.07f,bolt,Surface.Plasma,.95f);Brief(crawl,land,.26f);crawl.FlashEvery=.07f;crawl.FlashOn=.05f;crawl.Lavish=true;
            }
        }
        foreach(int m in c.Marks)Brief(f.Floor($"Scorch {m}",HcFoot(c,m)+SZ*.1f,2.3f,bolt,Surface.ThunderSigil,.8f),last,.85f,.4f);
        f.Lasts(last+1.05f);
        return born+last-.42f;
    }

    // ── Forest Grell · Hex · eye-bolas ───────────────────────────────────────
    // Two green eyeballs with slit pupils, joined by a length of sinew, are
    // whirled once and let fly. They turn about each other across the field,
    // wind twice round the target and hang there, staring.
    float F45HcEyeBolas(Casting c)
    {
        Color ball=Rgb(.62f,.64f,.5f),iris=Rgb(.4f,.95f,.25f),slit=Rgb(.04f,.06f,.02f),cord=Rgb(.5f,.25f,.25f),hexc=Rgb(.6f,1,.4f),murk=Rgb(.12f,.28f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.26f,go=last-fly,held=last+.6f,s0=.05f;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var course=HcBend(hand,chest,SZ*.7f);
        HcCharge(f,c,hand,iris,hexc,go);
        Vector3 Where(float t)=>t<go-s0?hand:t<last-s0?course((t-(go-s0))/fly):chest;
        var bolas=HcTour(f,"Bolas",Where,s0,held);
        // It turns flat as it flies and goes on turning round the foe, slower, with the eyes drawn in close.
        bolas.Animate=(p,t)=>{var size=p.Node.Scale;p.Node.Basis=new Basis(SZ,t<last-s0?t*18:(last-s0)*18+(t-(last-s0))*7);p.Node.Scale=size;};
        bolas.Sizes.AddRange([(0,.1f),(.2f,1.6f),(last-s0,1.8f),(last-s0+.1f,1.3f),(held-s0-.1f,1.3f),(held-s0,.2f)]);
        HcLamp(bolas,c,iris,6,3.6f,.08f,held-s0);
        Piece B(Piece p,float from=.05f)=>HcSpan(On(p,bolas),from,held,.1f);
        for(int k=-1;k<=1;k+=2){
            var at=hand+left*(k*.75f);var gaze=-left*k;
            B(f.Ovoid($"Eyeball {k}",at,SZ,.52f,.52f,ball,Surface.Ivory));
            B(f.Ovoid($"Iris {k}",at+gaze*.18f,gaze,.36f,.14f,iris,Surface.Plasma,.9f),.08f);
            B(f.Ovoid($"Slit {k}",at+gaze*.24f,SZ,.08f,.3f,slit,Surface.Runestone),.1f);
            B(f.Ovoid($"Lid {k}",at-gaze*.06f+SZ*.14f,SZ,.5f,.26f,murk,Surface.Runestone),.08f);
            B(f.Limb($"Stalk {k}",at-gaze*.24f,at-gaze*.5f,.14f,cord,Surface.Mint,kind:Shape.Cone),.06f);
            var gleam=B(f.Light($"Stare {k}",at+gaze*.2f,.9f,hexc,Surface.Corona,.6f),.1f);if(k>0)gleam.Sparks=(hexc,36,1.3f,1.1f);
        }
        for(int i=0;i<3;i++){
            var a=hand+left*(-.25f+.25f*i)+SZ*(.06f*MathF.Sin(i*2f));var b=hand+left*(.0f+.25f*i)+SZ*(.06f*MathF.Sin((i+1)*2f));
            B(f.Limb($"Sinew {i}",hand+left*(-.38f+.25f*i)+SZ*(.05f*(i%2*2-1)),hand+left*(-.12f+.25f*i)-SZ*(.05f*(i%2*2-1)),.06f,cord,Surface.Mint),.07f);
        }
        B(f.Ovoid("Knot",hand,SZ,.16f,.16f,cord,Surface.Mint),.07f);
        HcWake(f,"Bolas wake",course,go,fly,6,.9f,hexc,murk);
        HcBurst(c,HcWorld(m),born+last,5,16);
        Brief(f.Light("Wound round",chest,3,Colors.White.Lerp(iris,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        for(int i=0;i<2;i++){
            var bind=f.Add($"Binding {i}",Shape.Torus,chest+SZ*(.15f-.3f*i),.62f,.62f,cord,Surface.Mint,new(8-16*i,6,0));
            bind.Thickness=.04f;bind.Segments=26;bind.SpinDegreesPerSecond=i==0?400:-340;HcGrow(bind,last+.03f*i,.08f,held,.2f);
        }
        for(int i=0;i<3;i++){var fume=f.Light($"Hex fume {i}",chest+SpScatter(i,.35f),1.3f,i==1?hexc:murk,Surface.Smoke,.5f);Brief(fume,last+.06f*i,.75f,.5f);fume.Travel=SZ*.7f;fume.GrowTo=1.8f;fume.Blend=i==1?Blend.Additive:Blend.Alpha;fume.Lavish=i==2;}
        Brief(f.Floor("Hexed",foot+SZ*.1f,2.4f,iris,Surface.Sundial,.8f),last,.85f,.3f).SpinDegreesPerSecond=-110;
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Forest Grell · Spore Pouch · puffball ────────────────────────────────
    // A pale warty puffball is tossed into the middle of the enemy. It
    // squats, squeezes three times and blows spores from the hole in its
    // crown; they drift onto every foe, and small toadstools come up round
    // each one's feet.
    float F45HcSporePouch(Casting c)
    {
        Color skin=Rgb(.62f,.58f,.48f),wart=Rgb(.42f,.36f,.26f),spore=Rgb(.75f,.9f,.3f),dustc=Rgb(.5f,.55f,.2f),cap=Rgb(.8f,.3f,.2f),stem=Rgb(.62f,.6f,.52f),murk=Rgb(.2f,.26f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.26f,go=last-.6f,land=go+fly,done=last+.4f;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var seat=SZ*.5f-ahead*.4f;var course=HcLob(hand,seat,1.5f);
        float[] puffs=[land+.06f,land+.17f,last-.06f];
        HcCharge(f,c,hand,spore,skin,go);
        var ball=HcRide(f,"Puffball",course,.04f,go,fly);
        ball.Sizes.AddRange([(0,.1f),(.22f,1),(land-.04f,1.2f),(land,1.5f),(puffs[0]-.04f,1.5f),(puffs[0],1.2f),(puffs[0]+.07f,1.5f),(puffs[1]-.04f,1.5f),(puffs[1],1.2f),(puffs[1]+.07f,1.5f),(puffs[2]-.04f,1.5f),(puffs[2],1.1f),(puffs[2]+.1f,1.4f),(done,1.2f),(done+.2f,.3f)]);
        HcLamp(ball,c,spore,6,2.8f,.1f,done);
        Piece P(Piece p,float from=.04f)=>HcSpan(On(p,ball),from,done+.2f,.15f);
        P(f.Ovoid("Body",hand,SZ,1,.85f,skin,Surface.Ivory));
        P(f.Ovoid("Foot",hand-SZ*.38f,SZ,.5f,.3f,wart,Surface.Ivory),.06f);
        P(f.Ovoid("Pore",hand+SZ*.4f,SZ,.26f,.1f,murk,Surface.Runestone),.08f);
        var lipRing=P(f.Add("Pore lip",Shape.Torus,hand+SZ*.42f,.15f,.15f,wart,Surface.Ivory),.08f);lipRing.Thickness=.05f;
        for(int i=0;i<7;i++){
            float a=i*2.4f,z=.3f-.09f*i;float r=MathF.Sqrt(Math.Max(.02f,.25f-z*z*1.3f));
            P(f.Ovoid($"Wart {i}",hand+new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),z),SZ,.16f+.05f*(i%3),.1f,wart,Surface.Ivory),.08f+.01f*i).Lavish=i%2==1;
        }
        HcWake(f,"Toss",course,go,fly,5,.9f,spore,murk);
        HcBurst(c,c.Centre+Vector3.Up*.4f,born+land,3,10);
        var crown=seat+SZ*.7f;
        for(int b=0;b<3;b++){
            Brief(f.Light($"Puff {b}",crown,b==2?3:2,Colors.White.Lerp(spore,.5f),Surface.Starburst,.8f),puffs[b]-.02f,.22f,.3f);
            for(int i=0;i<3;i++){
                var cloud=f.Light($"Spore cloud {b}/{i}",crown+SpScatter(i+b,.2f),1.3f,i==1?spore:dustc,Surface.Smoke,.5f);
                Brief(cloud,puffs[b]+.02f*i,.7f,.4f);cloud.Travel=SZ*(.9f+.3f*i)+SpScatter(i+b*3,.6f);cloud.GrowTo=2.2f;cloud.Lavish=b<2&&i!=1;
            }
        }
        HcBurst(c,c.Centre+Vector3.Up*.8f,born+puffs[2],5,24);
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);var drift=HcLob(crown,chest,.9f);
            // Spores of every size, each a fuzzy ball with a few bristles, on their own wandering way.
            for(int i=0;i<5;i++){
                float big=.14f+.12f*MathF.Abs(MathF.Sin(i*1.9f+n)),start=puffs[i%3]+.02f*i,over=last+.04f*i-start;
                var grain=f.Hub($"Spore {m}/{i}",crown);grain.StartAt=start;
                for(int j=0;j<=8;j++){float v=j/8f;grain.Path.Add(drift(v)+SpScatter(i+n,.3f)*MathF.Sin(v*MathF.PI)+SZ*(.12f*MathF.Sin(v*12+i)));grain.PathAt.Add(over*v);}
                HcSpin(grain,SZ,6+i);
                HcSpan(On(f.Ovoid($"Spore body {m}/{i}",crown,SZ,big,big,i%2==0?spore:dustc,Surface.Mint),grain),start,start+over,.04f).Lavish=i>=3;
                for(int k=0;k<3;k++){float a=k*MathF.Tau/3;HcSpan(On(f.Limb($"Bristle {m}/{i}/{k}",crown,crown+new Vector3(big*MathF.Cos(a),big*MathF.Sin(a),big*.4f*(k-1)),.03f,spore,Surface.Mint,kind:Shape.Cone),grain),start,start+over,.04f).Lavish=true;}
            }
            HcBurst(c,HcWorld(m),born+last,4,12);
            Brief(f.Light($"Dusted {m}",chest,2.4f,Colors.White.Lerp(spore,.4f),Surface.Starburst,.9f),last-.02f,.24f,.3f);
            for(int i=0;i<2;i++){var haze=f.Light($"Spore haze {m}/{i}",chest+SpScatter(i+n,.35f),1.5f,i==0?spore:dustc,Surface.Smoke,.5f);Brief(haze,last+.06f*i,.8f,.5f);haze.Travel=SZ*.5f;haze.GrowTo=1.8f;haze.Lavish=i==1;}
            // Toadstools: three of unequal height, a stem and a cap each.
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+n,tall=.3f+.18f*i;var root=foot+new Vector3(.65f*MathF.Cos(a),.65f*MathF.Sin(a),0);
                var stalk=f.Limb($"Stalk {m}/{i}",root,root+SZ*tall,.09f,stem,Surface.Ivory);HcGrow(stalk,last+.06f+.05f*i,.12f,last+.8f,.25f);
                var hat=f.Ovoid($"Cap {m}/{i}",root+SZ*(tall+.04f),SZ,.3f+.08f*i,.16f,cap,Surface.Mint);HcGrow(hat,last+.12f+.05f*i,.1f,last+.8f,.25f);hat.Lavish=i==0;
            }
            Brief(f.Floor($"Spored ground {m}",foot+SZ*.1f,2.3f,spore,Surface.Fracture,.7f),last,.85f,.3f);
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Forest Grell · Sap Feast · flytrap on a vine ─────────────────────────
    // A vine runs out from the grell in a long curve, leaf by leaf, with a
    // flytrap at its end: two toothed lobes on a hinge. The trap shuts on
    // the target, a red swelling travels back down the vine to the grell,
    // and the trap lets go.
    float F45HcSapFeast(Casting c)
    {
        Color vine=Rgb(.3f,.6f,.2f),leaf=Rgb(.4f,.78f,.25f),lobe=Rgb(.55f,.85f,.3f),gullet=Rgb(.85f,.2f,.3f),tooth=Rgb(.64f,.64f,.5f),blood=Rgb(.9f,.1f,.12f),murk=Rgb(.1f,.25f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),last=hit-born,reach=.36f,go=last-reach,suck=last+.15f,home=last+.7f,gone=home+.25f;
        c.Beats(formed:born+.4f,act:hit-reach,settle:hit+.15f,end:hit+1.2f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var root=hand-SZ*.3f;var bite=chest-ahead*.55f;
        Vector3 Curve(float u)=>root.Lerp(bite,u)+SZ*(.9f*MathF.Sin(u*MathF.PI))+cam*(.7f*MathF.Sin(u*MathF.Tau)*(1-u*.5f));
        HcCharge(f,c,hand,vine,lobe,go);
        const int n=10;
        for(int i=0;i<n;i++){
            float u0=i/(float)n,u1=(i+1f)/n,wide=.2f-.008f*i;
            var seg=f.Limb($"Vine {i}",Curve(u0),Curve(u1),wide,vine,Surface.Bark);HcGrow(seg,go+reach*u0,.05f,home+(gone-home)*(1-u0),.05f);
            var node=f.Ovoid($"Vine node {i}",Curve(u1),SZ,wide+.03f,wide+.03f,vine,Surface.Bark);HcSpan(node,go+reach*u1,home+(gone-home)*(1-u1),.05f);node.Lavish=i%2==1;
            if(i%2==1&&i<n-1){
                var side=(Curve(u1)-Curve(u0)).Cross(SZ).Normalized()*(i%4==1?1:-1);
                var blade=f.Ovoid($"Vine leaf {i}",Curve(u1)+side*.26f+SZ*.08f,(SZ+side*.5f).Normalized(),.42f-.02f*i,.05f,leaf,Surface.Mint);HcGrow(blade,go+reach*u1+.03f,.08f,home+(gone-home)*(1-u1),.05f);blade.Lavish=i%4==3;
            }
        }
        // The trap: two lobes with a red gullet between, eight teeth on each rim.
        var way=(Curve(1)-Curve(.92f)).Normalized();var up=way.Cross(cam).Normalized();if(up.Z<0)up=-up;var hingeAxis=way.Cross(up).Normalized();
        var head=f.Hub("Trap",bite);head.StartAt=go+reach*.9f;
        head.Sizes.AddRange([(0,.2f),(.08f,1.3f),(home-go-reach*.9f,1.3f),(home-go-reach*.9f+.1f,.2f)]);
        HcLamp(head,c,blood,5,2.8f,.04f,home-go-reach*.9f);
        for(int k=-1;k<=1;k+=2){
            var jaw=On(f.Hub($"Lobe {k}",bite),head);jaw.Hinge=hingeAxis;
            float t0=go+reach*.9f;
            jaw.Turn.AddRange([(0,k*46),(last-t0-.03f,k*50),(last-t0+.03f,k*4),(suck-t0,k*8),(home-t0-.12f,k*4),(home-t0,k*44)]);
            HcSpan(On(f.Ovoid($"Lobe leaf {k}",bite+way*.42f+up*(k*.08f),up,.95f,.12f,lobe,Surface.Mint),jaw),t0,home+.1f,.08f);
            HcSpan(On(f.Ovoid($"Gullet {k}",bite+way*.42f+up*(k*.03f),up,.7f,.06f,gullet,Surface.Mint),jaw),t0,home+.1f,.08f);
            for(int i=0;i<8;i++){
                float a=-1.3f+i*.37f;var rim=bite+way*(.42f+.46f*MathF.Cos(a))+hingeAxis*(.46f*MathF.Sin(a))+up*(k*.08f);
                HcSpan(On(f.Limb($"Tooth {k}/{i}",rim,rim-up*(k*.26f)+way*.04f,.07f,tooth,Surface.Ivory,kind:Shape.Cone),jaw),t0+.03f,home+.1f,.08f).Lavish=i%2==1;
            }
        }
        HcWake(f,"Vine reach",Curve,go,reach,6,.8f,lobe,murk);
        HcBurst(c,HcWorld(m),born+last,6,16);
        Brief(f.Light("Snapped shut",chest,3.2f,Colors.White.Lerp(gullet,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        Brief(f.Floor("Fed on",foot+SZ*.1f,2.5f,blood,Surface.Accretion,.75f),last,1,.3f).SpinDegreesPerSecond=-150;
        for(int i=0;i<3;i++){var drip=f.Ovoid($"Drip {i}",chest,SZ,.12f,.2f,blood,Surface.Mint);drip.Path.AddRange([bite+way*.4f+SpScatter(i,.2f),foot+SpScatter(i,.5f)-ahead*.5f+SZ*.05f]);Brief(drip,last+.1f+.12f*i,.3f);drip.Lavish=i!=0;}
        // What it drinks: three swellings that run back down the vine, the first the biggest.
        for(int i=0;i<3;i++){
            float start=suck+.13f*i,over=.34f,big=.5f-.1f*i;
            var gulp=f.Ovoid($"Swelling {i}",bite,SZ,big,big*1.2f,blood,Surface.Plasma,.9f);
            for(int j=0;j<=10;j++)gulp.Path.Add(Curve(1-j/10f));
            gulp.Duration=over;HcSpan(gulp,start,start+over,.05f);if(i==0)gulp.Sparks=(blood,36,1.2f,1.1f);gulp.Lavish=i==2;
            var shine=f.Light($"Swelling light {i}",bite,big*2.6f,blood,Surface.Corona,.6f);shine.Path.AddRange(gulp.Path);shine.Duration=over;HcSpan(shine,start,start+over,.05f);shine.Lavish=true;
        }
        Brief(f.Light("Drunk",root,2.6f,Colors.White.Lerp(blood,.4f),Surface.Starburst,.85f),suck+.3f,.3f,.3f);
        var fed=f.Light("Fed",W(c.Source-c.Centre)+SZ*1,2,blood,Surface.Corona,.55f);Brief(fed,suck+.34f,.7f,.6f);fed.Travel=SZ*.6f;fed.Sparks=(blood,30,.9f,1.1f);
        f.Lasts(last+1.3f);
        return born+go;
    }

    // ── Stone Gargoyle · Howl · moonlit window ───────────────────────────────
    // A pointed window of grey stone hangs in the air behind the gargoyle:
    // two jambs that lean to a peak, a sill, a mullion and a round light in
    // its head. The gargoyle screams, purple moonlight floods the panes and
    // a shaft falls through onto every ally.
    float F46HcHowl(Casting c)
    {
        Color stone=Rgb(.5f,.5f,.52f),dark=Rgb(.3f,.3f,.33f),glass=Rgb(.6f,.3f,1),moon=Rgb(.85f,.75f,1),dust=Rgb(.4f,.4f,.42f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,flood=last-.3f,done=last+.6f;
        c.Beats(formed:born+.34f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        var self=W(c.Source-c.Centre);var mouth=SpMouth(c);
        var sill=self-cam*1.1f+SZ*1.6f;
        var frame=f.Hub("Window",sill);
        frame.Sizes.AddRange([(0,.1f),(.3f,1),(flood,1),(flood+.06f,1.08f),(flood+.2f,1),(done,1),(done+.2f,.3f)]);
        HcLamp(frame,c,glass,10,3.2f,flood,done);
        Piece Wn(Piece p,float from)=>HcSpan(On(p,frame),from,done+.2f,.15f);
        Wn(f.Limb("Sill",sill-across*1.05f,sill+across*1.05f,.22f,stone,Surface.Masonry),.02f);
        for(int k=-1;k<=1;k+=2){
            Vector3[] jamb=[sill+across*(k*.95f),sill+across*(k*.95f)+SZ*1.3f,sill+across*(k*.6f)+SZ*2.1f,sill+SZ*2.6f];
            for(int i=0;i<3;i++)Wn(f.Limb($"Jamb {k}/{i}",jamb[i],jamb[i+1],.2f,i==1?dark:stone,Surface.Masonry),.05f+.04f*i);
            Wn(f.Ovoid($"Springer {k}",jamb[1],SZ,.28f,.24f,dark,Surface.Masonry),.08f).Lavish=k>0;
            // The pane each side of the mullion.
            var pane=Wn(f.Ovoid($"Pane {k}",sill+across*(k*.46f)+SZ*.85f-cam*.03f,cam,.85f,.05f,glass,Surface.Plasma,.45f),flood-.1f);pane.UvScroll=new(0,.6f);
            var upper=Wn(f.Ovoid($"Upper pane {k}",sill+across*(k*.34f)+SZ*1.55f-cam*.03f,cam,.6f,.05f,glass,Surface.Plasma,.45f),flood-.08f);upper.Lavish=true;
        }
        Wn(f.Limb("Mullion",sill,sill+SZ*1.75f,.12f,stone,Surface.Masonry),.1f);
        var rose=Wn(f.Add("Round light",Shape.Torus,sill+SZ*2.05f,.3f,.3f,stone,Surface.Masonry,Aim(cam)+new Vector3(90,0,0)),.16f);rose.Thickness=.07f;rose.Segments=22;
        Wn(f.Ovoid("Moon",sill+SZ*2.05f-cam*.04f,cam,.5f,.08f,moon,Surface.Plasma,.9f),flood-.12f);
        Wn(f.Limb("Finial",sill+SZ*2.6f,sill+SZ*3,.2f,dark,Surface.Masonry,kind:Shape.Cone),.18f);
        var glow=Wn(f.Light("Flood",sill+SZ*1.2f,3.4f,glass,Surface.Corona,.5f),flood);glow.Sparks=(moon,36,1.3f,1.1f);
        Brief(f.Light("Scream",mouth,2.2f,Colors.White.Lerp(glass,.4f),Surface.Starburst,.9f),flood-.04f,.26f,.3f);
        for(int i=0;i<3;i++){
            var ring=f.Add($"Screech {i}",Shape.Torus,mouth,.3f,.3f,i==1?moon:glass,Surface.Plain,Aim(cam)+new Vector3(90,0,0),.8f);ring.Thickness=.04f;ring.Segments=26;Brief(ring,flood-.04f+.1f*i,.4f);ring.GrowTo=5.5f;ring.Lavish=i!=0;
            var grit=f.Ovoid($"Grit {i}",sill,SZ,.14f,.12f,dust,Surface.Masonry);Arc(grit,sill+across*(.8f*(i-1)),sill+across*(1.1f*(i-1))-SZ*1.5f,.2f,6);Brief(grit,flood+.03f*i,.4f);grit.Lavish=true;
        }
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);float land=last+.03f*n;
            Brief(f.Streak($"Shaft {m}",sill+SZ*1.2f,foot+SZ*.2f,1,glass,.5f),land-.08f,.75f,.6f);
            Brief(f.Streak($"Shaft core {m}",sill+SZ*1.2f,chest,.4f,moon,.5f),land-.05f,.6f,.6f).Lavish=true;
            HcBurst(c,HcWorld(m),born+land,3,0);
            // The window's shadow on the grass: the mullion and the sill as a cross of light.
            var cross=f.Floor($"Cast window {m}",foot+SZ*.1f,2.4f,glass,Surface.Sundial,.75f);Brief(cross,land,.8f,.3f);
            for(int i=0;i<3;i++){
                float a=i*MathF.Tau/3+n;var chip=f.Limb($"Stone fleck {m}/{i}",chest,chest+SZ*.24f,.16f,stone,Surface.Masonry,kind:Shape.FacetedBlade);
                for(int j=0;j<=8;j++){float v=j/8f,b=a+v*4;chip.Path.Add(foot+new Vector3(.8f*MathF.Cos(b),.8f*MathF.Sin(b),.3f+v*(SpEyes(m)+.2f)));}
                Brief(chip,land+.04f*i,.6f);chip.Lavish=i!=0;
            }
            var hard=f.Light($"Hardened {m}",foot+SZ*1,1.8f,moon,Surface.Corona,.55f);Brief(hard,land+.12f,.6f,.6f);hard.Travel=SZ*.6f;hard.Sparks=(moon,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+flood;
    }

    // ── Glade Keeper · Spark · antlered spark ────────────────────────────────
    // A green seed of light grows a pair of antlers, three tines each, at
    // the keeper's staff and is sent turning at the target. Where it strikes
    // the antlers break off and three thorned briars curl up round the foe.
    float F47HcAntlerSpark(Casting c)
    {
        Color seed=Rgb(.55f,1,.45f),horn=Rgb(.6f,.5f,.36f),tine=Rgb(.64f,.62f,.52f),briar=Rgb(.3f,.45f,.16f),thorn=Rgb(.5f,.3f,.2f),deep=Rgb(.08f,.3f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.26f,go=last-fly;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var course=HcBend(hand,chest,SZ*.6f);
        HcCharge(f,c,hand,seed,tine,go);
        var spark=HcRide(f,"Spark",course,.05f,go,fly);HcSpin(spark,cam,7);
        spark.Sizes.AddRange([(0,.1f),(.22f,1.6f),(go-.05f,1.75f),(last-.05f,2.1f)]);
        HcLamp(spark,c,seed,6.5f,3.8f,.1f,last-.05f);
        Piece S(Piece p,float from=.05f)=>HcSpan(On(p,spark),from,last,.03f);
        var kernel=S(f.Ovoid("Seed",hand,cam,.42f,.36f,seed,Surface.Plasma,.95f));kernel.Sparks=(seed,36,1.6f,1.1f);
        S(f.Light("Seed glow",hand,1.7f,seed,Surface.Corona,.6f),.08f);
        for(int k=-1;k<=1;k+=2){
            // A beam that sweeps out and up, and three tines off it, each shorter than the last.
            Vector3[] beam=[hand+across*(k*.12f),hand+across*(k*.5f)+SZ*.18f,hand+across*(k*.75f)+SZ*.55f,hand+across*(k*.7f)+SZ*.95f];
            for(int i=0;i<3;i++)S(f.Limb($"Beam {k}/{i}",beam[i],beam[i+1],.12f-.025f*i,horn,Surface.Ivory,kind:i==2?Shape.Cone:Shape.Cylinder),.08f+.03f*i);
            for(int i=0;i<3;i++){
                var from=beam[i+1]-across*(k*.02f);
                S(f.Limb($"Tine {k}/{i}",from,from+across*(k*(.1f-.2f*i))+SZ*(.42f-.08f*i)-across*(k*.25f),.08f,tine,Surface.Ivory,kind:Shape.Cone),.12f+.03f*i).Lavish=i==1;
            }
        }
        HcWake(f,"Green wake",course,go,fly,6,.95f,seed,deep);
        HcBurst(c,HcWorld(m),born+last,5,18);
        Brief(f.Light("Antler strike",chest,3.1f,Colors.White.Lerp(seed,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var ring=f.Add("Green ring",Shape.Torus,chest,.45f,.45f,seed,Surface.Plain,Aim(cam)+new Vector3(90,0,0),.85f);ring.Thickness=.05f;ring.Segments=28;Brief(ring,last,.34f);ring.GrowTo=3.4f;
        for(int k=-1;k<=1;k+=2){
            var rest=foot+across*(k*1)+cam*.3f+SZ*.14f;
            var broken=f.Limb($"Shed antler {k}",chest,chest+across*(k*.5f)+SZ*.4f,.1f,horn,Surface.Ivory,kind:Shape.Cone);
            Arc(broken,chest,rest,.7f,7);broken.Path.Add(rest);broken.Origin=rest;broken.Duration=.25f;HcSpan(broken,last,last+.7f,.2f);broken.SwingDegrees=k*280;
        }
        // Briars: three stems in three lengths that lean in over the foe, thorns on the outside.
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.6f;var outw=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var tall=SpEyes(m);
            Vector3[] stem=[foot+outw*.85f,foot+outw*.95f+SZ*(tall*.4f),foot+outw*.7f+SZ*(tall*.75f),foot+outw*.25f+SZ*(tall*1f)];
            for(int j=0;j<3;j++){
                var length=f.Limb($"Briar {i}/{j}",stem[j],stem[j+1],.11f-.02f*j,briar,Surface.Bark,kind:j==2?Shape.Cone:Shape.Cylinder);HcGrow(length,last+.03f*i+.06f*j,.08f,last+.75f,.25f);
                var prick=f.Limb($"Thorn {i}/{j}",stem[j+1],stem[j+1]+outw*.22f+SZ*.06f,.07f,thorn,Surface.Bark,kind:Shape.Cone);HcGrow(prick,last+.03f*i+.06f*j+.05f,.06f,last+.75f,.25f);prick.Lavish=j!=1;
            }
        }
        Brief(f.Floor("Overgrown",foot+SZ*.1f,2.4f,seed,Surface.Fracture,.75f),last,.85f,.3f);
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Glade Keeper · Mend · leaf bud ───────────────────────────────────────
    // Two great golden leaves come up out of the ground either side of each
    // ally and close over it like a bud, each with a midrib and veins. Light
    // fills the bud, and the leaves open and fall away.
    float F47HcMend(Casting c)
    {
        Color gold=Rgb(1,.8f,.25f),vein=Rgb(.75f,.5f,.1f),light=Rgb(1,.97f,.75f),green=Rgb(.5f,.9f,.4f),deep=Rgb(.3f,.25f,.05f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        HcCharge(f,c,hand,gold,light,last-.4f);
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);float tall=SpEyes(m)+.5f,rise=last-.4f+.04f*n,shut=last-.06f+.04f*n,open=shut+.34f,end=open+.3f;
            var seed=f.Light($"Sent {m}",hand,.6f,light,Surface.Spark,.95f);seed.Path.AddRange([hand,foot+SZ*.2f]);Brief(seed,rise-.18f,.18f);
            HcLamp(f.Hub($"Bud lamp {m}",foot+SZ*(tall*.5f)),c,gold,4.5f,2.8f,shut,open+.1f);
            // The leaves stand in the plane the camera looks across, one each side, hinged at the ground.
            for(int k=-1;k<=1;k+=2){
                var rootAt=foot+across*(k*.2f);
                var leafHub=f.Hub($"Leaf {m}/{k}",rootAt);leafHub.StartAt=rise;leafHub.Hinge=cam;
                leafHub.Turn.AddRange([(0,-k*70),(.12f,-k*52),(shut-rise-.04f,-k*48),(shut-rise+.06f,-k*6),(open-rise,-k*6),(open-rise+.16f,-k*75),(end-rise,-k*100)]);
                leafHub.Sizes.AddRange([(0,.1f),(.14f,1),(open-rise+.16f,1),(end-rise,.4f)]);
                Piece Lf(Piece p)=>HcSpan(On(p,leafHub),rise,end,.15f);
                // Blade: four panes of unequal width up the midrib, so that it is leaf-shaped and not round.
                float[] wide=[.55f,.95f,.85f,.5f];
                for(int i=0;i<4;i++)Lf(f.Ovoid($"Blade {m}/{k}/{i}",rootAt+SZ*(tall*(.2f+.22f*i)),across,wide[i]*.9f,.05f,i%2==0?gold:gold*.9f,Surface.Mint)).Lavish=false;
                Lf(f.Limb($"Midrib {m}/{k}",rootAt,rootAt+SZ*(tall*1.05f),.07f,vein,Surface.Bronze));
                for(int i=0;i<3;i++)for(int e=-1;e<=1;e+=2){
                    var at=rootAt+SZ*(tall*(.3f+.22f*i));
                    Lf(f.Limb($"Vein {m}/{k}/{i}/{e}",at,at+cam*(e*.3f)+SZ*.14f,.035f,vein,Surface.Bronze)).Lavish=i!=1||e>0;
                }
                Lf(f.Limb($"Leaf tip {m}/{k}",rootAt+SZ*(tall*.98f),rootAt+SZ*(tall*1.2f),.2f,gold,Surface.Mint,kind:Shape.Cone));
            }
            HcBurst(c,Places[m]+Vector3.Up*.8f,born+shut+.05f,3,0);
            var fill=f.Light($"Bud light {m}",foot+SZ*(tall*.5f),2.4f,light,Surface.Corona,.6f);HcSpan(fill,shut,open+.15f,.15f);fill.Sparks=(light,36,1.2f,1.1f);
            Brief(f.Light($"Bloom {m}",foot+SZ*(tall*.6f),2.6f,Colors.White.Lerp(gold,.4f),Surface.Starburst,.85f),open-.02f,.28f,.3f);
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+n;var mote=f.Ovoid($"Petal {m}/{i}",foot,SZ,.2f,.05f,i%2==0?gold:green,Surface.Mint);
                Arc(mote,foot+SZ*(tall*.7f),foot+new Vector3(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.06f),.6f,7);Brief(mote,open+.02f*i,.55f);mote.SwingDegrees=260;mote.Lavish=i%2==1;
            }
            Brief(f.Floor($"Mended ground {m}",foot+SZ*.1f,2.2f,green,Surface.Accretion,.75f),shut,.9f,.3f).SpinDegreesPerSecond=60;
            var mend=f.Light($"Mended {m}",foot+SZ*1,1.8f,light,Surface.Corona,.55f);Brief(mend,open,.6f,.6f);mend.Travel=SZ*.6f;
        }
        f.Lasts(last+1.05f);
        return born+last-.4f;
    }

    // ── Glade Keeper · Forest Wind · stream of leaves ────────────────────────
    // A long stream of leaves, no two alike in size or colour, winds out
    // from behind the keeper and threads through the whole party, with a
    // few winged seeds spinning among them. It turns once round every ally
    // as it passes.
    float F47HcForestWind(Casting c)
    {
        Color green=Rgb(.4f,.78f,.25f),lime=Rgb(.65f,.92f,.3f),amber=Rgb(.95f,.6f,.15f),rust=Rgb(.75f,.3f,.12f),seedc=Rgb(.7f,.6f,.35f),wind=Rgb(.85f,1,.9f),deep=Rgb(.1f,.3f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,go=last-.5f,span=.5f,done=last+.3f;
        c.Beats(formed:born+.3f,act:hit-.5f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var dir=W(c.Facing.Normalized());var side=new Vector3(-dir.Y,dir.X,0);float reach=c.Spread+1.8f;
        // The road: from behind the party to in front of it, swinging from side to side.
        Vector3 Road(float u)=>(-dir*reach).Lerp(dir*reach,u)+side*(1.5f*MathF.Sin(u*MathF.PI*2.5f))+SZ*(1+.35f*MathF.Sin(u*MathF.PI*4));
        HcCharge(f,c,hand,green,wind,go);
        var lead=HcRide(f,"Lead",Road,go,go,span);HcLamp(lead,c,lime,6,2.6f,0,span);
        Color[] hues=[green,lime,amber,green,rust,lime,green,amber];
        for(int i=0;i<16;i++){
            float lag=.022f*i,big=.3f+.3f*MathF.Abs(MathF.Sin(i*1.7f)),start=go+lag;int lane=i;
            var off=SpScatter(i,.45f);
            var blade=f.Ovoid($"Leaf {i}",Road(0),(SZ+side*MathF.Sin(i*2f)).Normalized(),big,.05f,hues[i%hues.Length],Surface.Mint);
            for(int j=0;j<=14;j++)blade.Path.Add(Road(j/14f)+off);
            blade.Duration=span;HcSpan(blade,start,start+span,.08f);blade.SwingDegrees=360+60*(i%4);blade.Lavish=i%3==2;
            if(i%4==0){var rib=f.Limb($"Leaf stem {i}",Road(0),Road(0)+side*.2f,.03f,seedc,Surface.Bark);rib.Path.AddRange(blade.Path);rib.Duration=span;HcSpan(rib,start,start+span,.08f);rib.SwingDegrees=360;rib.Lavish=true;}
        }
        // Winged seeds: a nut and one long wing, spinning.
        for(int i=0;i<3;i++){
            int lane=i;float lag=.08f+.12f*i;
            Vector3 Fall(float t)=>Road(Math.Clamp(t/span,0,1))+SpScatter(lane+7,.5f)+SZ*(.3f*MathF.Sin(t*9+lane));
            var key=HcTour(f,$"Seed {i}",Fall,go+lag,go+lag+span);HcSpin(key,SZ,22);
            HcSpan(On(f.Ovoid($"Nut {i}",Road(0),SZ,.14f,.16f,seedc,Surface.Bark),key),go+lag,go+lag+span,.08f);
            HcSpan(On(f.Ovoid($"Seed wing {i}",Road(0)+SX*.26f,SZ,.44f,.03f,seedc*1.2f,Surface.Folio),key),go+lag,go+lag+span,.08f);
        }
        HcWake(f,"Breeze",Road,go,span,9,1.1f,wind,deep);
        for(int i=0;i<4;i++){
            float u=(i+.5f)/4;var a=Road(u);var b=Road(Math.Min(1,u+.2f));
            var draught=f.Streak($"Draught {i}",a,b,.5f,wind,.5f,Surface.Slipstream);Brief(draught,go+span*u,.4f,.5f);draught.Lavish=i%2==1;
        }
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);float tall=SpEyes(m)+.4f;
            float u=Math.Clamp((foot.Dot(dir)+reach)/(2*reach),0,1),at=go+span*u;
            HcBurst(c,Places[m]+Vector3.Up*.6f,born+at,2,0);
            // Four leaves leave the stream, go once round the ally and climb.
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+n;
                var caught=f.Ovoid($"Caught leaf {m}/{i}",foot,(SZ+SX*.6f).Normalized(),.3f+.08f*(i%2),.05f,hues[(i+n)%hues.Length],Surface.Mint);
                for(int j=0;j<=10;j++){float v=j/10f,b=a+v*MathF.Tau;caught.Path.Add(foot+new Vector3(.8f*MathF.Cos(b),.8f*MathF.Sin(b),.3f+v*tall));}
                Brief(caught,at+.03f*i,.5f);caught.SwingDegrees=300;caught.Lavish=i%2==1;
            }
            Brief(f.Streak($"Lifted {m}",foot+SZ*.2f,foot+SZ*(tall+.8f),.8f,wind,.5f,Surface.Slipstream),at,.45f,.5f);
            var swirl=f.Floor($"Swirl {m}",foot+SZ*.11f,2.3f,lime,Surface.Accretion,.8f);Brief(swirl,at,.6f,.4f);swirl.SpinDegreesPerSecond=280;
            var quick=f.Light($"Quickened {m}",foot+SZ*1,1.8f,lime,Surface.Corona,.55f);Brief(quick,at+.15f,.6f,.6f);quick.Travel=SZ*.6f;quick.Sparks=(wind,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+go;
    }
}
