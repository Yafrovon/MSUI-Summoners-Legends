using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17. This file: the Brine Hydra's brine globe, three streams
// and lobbed drops, the Grave Ghoul's ribcage, the Highland Wyvern's wing, the Cliff Giant's long horn, and the
// Cloud Serpent's lightning serpent and roll cloud.
public partial class Valley
{
    static Sculptor[] HandCasts07Table()=>[
        new("kind:34:1:Nova","brine globe",(v,c)=>v.F34HcBrineNova(c),.14f),
        new("kind:34:1:Strip","three streams of acid",(v,c)=>v.F34HcCausticSpray(c),.08f),
        new("kind:34:1:Volley","lobbed drops",(v,c)=>v.F34HcBrineSpit(c),.1f),
        new("shelf:hand:kind:36:1:Howl","ribcage of breath",(v,c)=>v.F36HcShriek(c),0),
        new("kind:38:1:Gust","wing of pale light",(v,c)=>v.F38HcGust(c),.1f),
        new("shelf:hand:kind:42:1:Roar","long horn",(v,c)=>v.F42HcMountainCall(c),0),
        new("kind:43:0","lightning serpent",(v,c)=>v.F43HcSerpentBolt(c),.06f),
        new("kind:43:1:Gust","roll cloud",(v,c)=>v.F43HcGust(c),.1f)];

    // ── Brine Hydra · Nova · brine globe ─────────────────────────────────────
    // A globe of brine with white salt crystals turning inside it is lobbed
    // into the middle of the enemy. It swells and bursts: spouts stand up in
    // two rings around it, and the salt flies out and crusts on every foe.
    float F34HcBrineNova(Casting c)
    {
        Color brine=Rgb(.15f,.5f,.8f),lit=Rgb(.6f,.88f,1),salt=Rgb(.64f,.65f,.66f),deep=Rgb(.04f,.18f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.28f,go=last-.52f,land=go+fly,burst=last-.1f;
        c.Beats(formed:born+.3f,act:hit-.24f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var heart=SZ*.9f;var course=HcLob(hand,heart,1.4f);
        HcCharge(f,c,hand,brine,lit,go);
        var globe=HcRide(f,"Globe",course,.04f,go,fly);HcSpin(globe,SZ,5);
        globe.Sizes.AddRange([(0,.1f),(.22f,1),(land-.04f,1.15f),(burst-.1f,1.5f),(burst-.04f,1.9f),(burst+.02f,.1f)]);
        HcLamp(globe,c,brine,7,3.4f,.1f,burst);
        Piece G(Piece p,float from=.04f)=>HcSpan(On(p,globe),from,burst+.02f,.03f);
        var skin=G(f.Ovoid("Brine",hand,SZ,1.1f,1.1f,brine,Surface.Plasma,.5f));skin.UvScroll=new(.3f,.2f);skin.Sparks=(lit,36,1.3f,1.1f);
        G(f.Ovoid("Brine glint",hand+new Vector3(-.24f,.26f,.34f),SZ,.24f,.3f,salt,Surface.Ivory),.08f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;var at=hand+new Vector3(.3f*MathF.Cos(a),.3f*MathF.Sin(a),.22f*MathF.Sin(a*2+1));
            G(f.Limb($"Salt {i}",at-SZ*(.1f+.03f*(i%3)),at+SZ*(.12f+.04f*(i%3))+SX*.06f,.2f-.02f*(i%3),salt,Surface.Ivory,kind:Shape.FacetedBlade),.08f+.02f*i).Lavish=i%3==2;
        }
        for(int i=0;i<2;i++){var belt=G(f.Add($"Current {i}",Shape.Torus,hand,.58f,.58f,lit,Surface.Plain,new(30+70*i,20,0),.7f),.1f);belt.Thickness=.025f;belt.Segments=28;belt.SpinDegreesPerSecond=220-400*i;}
        HcWake(f,"Globe wake",course,go,fly,6,1.1f,lit,deep);
        HcBurst(c,c.Centre+Vector3.Up*.8f,born+burst,8,34);
        Brief(f.Light("Burst",heart,4.6f,Colors.White.Lerp(brine,.3f),Surface.Starburst,.95f),burst-.02f,.3f,.3f);
        var wave=f.Add("Brine front",Shape.Torus,heart-SZ*.6f,.6f,.6f,lit,Surface.Plain,default,.8f);wave.Thickness=.03f;wave.Segments=40;Brief(wave,burst,.45f);wave.GrowTo=(c.Spread+1.6f)/.6f;
        // Two rings of spouts, the outer later and lower than the inner.
        for(int ring=0;ring<2;ring++)for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+ring*.5f,r=1+1.2f*ring,tall=1.9f-.6f*ring+.3f*(i%2),at=burst+.02f+.07f*ring+.01f*i;
            var root=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),0);
            var spout=f.Limb($"Spout {ring}/{i}",root+SZ*tall+root*.15f,root,.7f-.15f*ring,i%2==0?brine:lit,Surface.Mint,kind:Shape.Cone);HcGrow(spout,at,.09f,at+.4f,.2f);spout.Lavish=i%2==1;
            if(i%2==0){var head=f.Ovoid($"Spout foam {ring}/{i}",root+SZ*tall+root*.15f,SZ,.36f,.3f,salt,Surface.Ivory);HcGrow(head,at+.04f,.08f,at+.4f,.2f);head.Lavish=true;}
        }
        Brief(f.Floor("Flooded",SZ*.09f,c.Spread*2+2.6f,brine,Surface.Accretion,.7f),burst+.04f,1,.3f).SpinDegreesPerSecond=40;
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);
            for(int i=0;i<3;i++){
                var from=heart+SpScatter(i+n,.3f);
                var grain=f.Limb($"Thrown salt {m}/{i}",from,from+(chest-from).Normalized()*.4f,.22f-.04f*i,salt,Surface.Ivory,kind:Shape.FacetedBlade);
                Arc(grain,from,chest+SpScatter(i,.25f),.5f,7);grain.Duration=last-burst+.03f*i;HcSpan(grain,burst,last+.03f*i,.03f);grain.SwingDegrees=260;grain.Lavish=i==2;
            }
            HcBurst(c,HcWorld(m),born+last,5,16);
            Brief(f.Light($"Drenched {m}",chest,2.6f,Colors.White.Lerp(brine,.35f),Surface.Starburst,.95f),last-.02f,.24f,.3f);
            // The crust: four crystals of unequal size about the feet.
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+n;var root=foot+new Vector3(.55f*MathF.Cos(a),.55f*MathF.Sin(a),0);
                var crust=f.Limb($"Crust {m}/{i}",root-SZ*.1f,root+SZ*(.3f+.2f*(i%2))+new Vector3(.1f*MathF.Cos(a),.1f*MathF.Sin(a),0),.3f-.04f*i,salt,Surface.Ivory,kind:Shape.FacetedBlade);
                HcGrow(crust,last+.04f*i,.1f,last+.75f,.25f);crust.Lavish=i==3;
            }
            for(int i=0;i<2;i++){var mist=f.Light($"Salt mist {m}/{i}",chest+SpScatter(i+n,.35f),1.4f,lit,Surface.Smoke,.5f);Brief(mist,last+.06f*i,.75f,.5f);mist.Travel=SZ*.6f;mist.GrowTo=1.8f;mist.Lavish=i==1;}
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Brine Hydra · Caustic Spray · three streams of acid ──────────────────
    // Three streams of green acid leave the hydra from three heights and
    // meet on one foe, each a run of gobs that shrink toward its tail. The
    // three plates of the foe's ward sag, run and drip to the ground.
    float F34HcCausticSpray(Casting c)
    {
        Color acid=Rgb(.6f,.95f,.2f),yolk=Rgb(.95f,.95f,.3f),ward=Rgb(.4f,.75f,1),pale=Rgb(.85f,.95f,1),fume=Rgb(.3f,.4f,.1f),burn=Rgb(.14f,.2f,.06f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.26f,go=last-fly,melted=last+.55f;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var mouth=SpMouth(c)+ahead*.3f;
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        HcCharge(f,c,hand,acid,yolk,go);
        HcLamp(f.Hub("Maws",mouth),c,acid,5,2.4f,.1f,last);
        HcLamp(f.Hub("Sizzle",chest),c,acid,5,3,last-.05f,melted);
        for(int s=-1;s<=1;s++){
            var from=mouth+left*(s*.7f)+SZ*(.4f-.3f*Math.Abs(s));
            var stream=HcBend(from,chest-ahead*.35f+left*(s*.15f),SZ*(.9f-.3f*Math.Abs(s))+left*(s*.6f));
            Brief(f.Light($"Spat {s}",from,1.5f,Colors.White.Lerp(acid,.4f),Surface.Starburst,.85f),go-.02f+.03f*(s+1),.2f,.3f);
            // Seven gobs, the first the biggest, each following the one before.
            for(int i=0;i<7;i++){
                float big=.42f-.045f*i,start=go+.03f*(s+1)+.028f*i;
                var gob=f.Ovoid($"Gob {s}/{i}",from,ahead,big,big*1.3f,i%3==1?yolk:acid,Surface.Mint);
                for(int j=0;j<=8;j++)gob.Path.Add(stream(j/8f)+SpScatter(i+s,.05f*i));
                gob.Duration=fly;HcSpan(gob,start,start+fly,.03f);gob.Lavish=i>=4;
                if(i==0){gob.Sparks=(yolk,36,1.3f,1.1f);}
            }
            var thread=f.Streak($"Stream {s}",from,chest-ahead*.35f,.26f,acid,.5f,Surface.Slipstream);Brief(thread,go+.05f,fly+.25f,.5f);thread.Lavish=s!=0;
            HcWake(f,$"Acid reek {s}",stream,go+.03f*(s+1),fly,4,.7f,yolk,fume);
            for(int i=0;i<2;i++){
                var under=stream(.35f+.3f*i);var down=under;down.Z=.06f;
                var dribble=f.Ovoid($"Dribble {s}/{i}",under,SZ,.12f,.2f,acid,Surface.Mint);dribble.Path.AddRange([under,down]);Brief(dribble,go+fly*(.4f+.3f*i),.22f);dribble.Lavish=true;
                var pit=f.Floor($"Pit {s}/{i}",down+SZ*.04f,.6f,burn,Surface.Fracture,.85f);pit.Blend=Blend.Alpha;Brief(pit,go+fly*(.4f+.3f*i)+.2f,.7f,.6f);pit.Lavish=true;
            }
        }
        // The ward: three plates round the foe. Each sinks, shrinks and runs.
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.5f;var radial=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var at=chest+radial*.85f;
            var plate=f.Ovoid($"Ward plate {i}",at,radial,1.2f,.08f,i==1?pale:ward,Surface.Plasma,.55f);
            plate.FadeIn=.12f;plate.Path.AddRange([at,at,at-SZ*.5f+radial*.1f,foot+radial*.9f+SZ*.15f]);plate.PathAt.AddRange([0,last-go+.1f,last-go+.1f+.25f,melted-go+.1f]);
            plate.Sizes.AddRange([(0,1),(last-go+.1f,1),(last-go+.3f,.8f),(melted-go+.1f,.2f)]);HcSpan(plate,go-.1f,melted,.1f);
            for(int k=0;k<3;k++){
                var run=f.Ovoid($"Run {i}/{k}",at,SZ,.16f,.34f,k==1?acid:ward,Surface.Mint);
                run.Path.AddRange([at+radial*.05f+SZ*(.3f-.3f*k),foot+radial*(.95f+.1f*k)+SZ*.06f]);Brief(run,last+.08f+.1f*k+.04f*i,.3f);run.Lavish=k==2;
            }
            var eaten=f.Light($"Eaten {i}",at,1.3f,i==1?yolk:fume,Surface.Smoke,.5f);Brief(eaten,last+.06f*i,.8f,.5f);eaten.Travel=SZ*.8f;eaten.GrowTo=1.9f;eaten.Blend=i==1?Blend.Additive:Blend.Alpha;eaten.Lavish=i==2;
        }
        HcBurst(c,HcWorld(m),born+last,5,16);
        Brief(f.Light("Eaten through",chest,3.2f,Colors.White.Lerp(acid,.3f),Surface.Starburst,.95f),last-.02f,.28f,.3f);
        Brief(f.Floor("Acid pool",foot+SZ*.1f,2.6f,acid,Surface.Accretion,.8f),last,.9f,.3f).SpinDegreesPerSecond=-60;
        for(int i=0;i<3;i++){
            var bubble=f.Ovoid($"Acid bubble {i}",foot+SpScatter(i,.7f)+SZ*.1f,SZ,.24f,.24f,yolk,Surface.Plasma,.5f);Brief(bubble,last+.15f+.12f*i,.34f,.3f);bubble.Travel=SZ*.45f;bubble.Lavish=i!=0;
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Brine Hydra · Brine Spit · lobbed drops ──────────────────────────────
    // Three great drops are lobbed high, each a round belly drawn out to a
    // tail with two beads of water circling it, and three more after them.
    // They wobble as they fall and burst on the enemy in salt and spray.
    float F34HcBrineSpit(Casting c)
    {
        Color water=Rgb(.14f,.6f,.78f),lit=Rgb(.6f,.9f,.98f),salt=Rgb(.64f,.65f,.66f),deep=Rgb(.04f,.22f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.36f;
        c.Beats(formed:born+.3f,act:hit-.5f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var mouth=SpMouth(c)+ahead*.3f;
        HcCharge(f,c,hand,water,lit,last-.56f);
        HcLamp(f.Hub("Maw",mouth),c,water,5,2.4f,.1f,last-.3f);
        for(int wave=0;wave<2;wave++)for(int i=0;i<3;i++){
            int m=c.Marks[(i+wave)%c.Marks.Length];var chest=HcChest(c,m)+SpScatter(i+wave,.15f);var foot=HcFoot(c,m);
            float land=wave==0?last-.2f+.04f*i:last+.04f*i,go=land-fly,s0=go-.08f,big=1+.2f*((i+wave)%2);
            var from=mouth+left*(.4f*(i-1));var lob=HcLob(from,chest,1.9f+.3f*i);
            var drop=HcRide(f,$"Drop {wave}/{i}",lob,s0,go,fly,SZ);
            // It wobbles: long, then squat, then long.
            drop.Sizes.AddRange([(0,.2f*big),(.08f,big),(.08f+fly*.3f,big*1.15f),(.08f+fly*.55f,big*.92f),(.08f+fly*.8f,big*1.12f),(.08f+fly,big*1.2f)]);
            HcLamp(drop,c,water,4.5f,2.4f,.04f,.08f+fly);
            Piece D(Piece p)=>HcSpan(On(p,drop),s0,land,.03f);
            D(f.Ovoid($"Belly {wave}/{i}",from,SZ,.62f,.66f,water,Surface.Mint));
            D(f.Limb($"Tail {wave}/{i}",from-SZ*.24f,from-SZ*.85f,.4f,water,Surface.Mint,kind:Shape.Cone));
            D(f.Ovoid($"Shine {wave}/{i}",from+new Vector3(-.14f,.16f,.18f),SZ,.16f,.22f,salt,Surface.Ivory));
            var skin=D(f.Ovoid($"Sheen {wave}/{i}",from,SZ,.76f,.8f,lit,Surface.Plasma,.4f));skin.UvScroll=new(.3f,.4f);if(i==1)skin.Sparks=(lit,36,1.2f,1.1f);
            var orbit=On(f.Hub($"Beads {wave}/{i}",from),drop);orbit.StartAt=s0;HcSpin(orbit,SZ,14);
            for(int k=0;k<2;k++)HcSpan(On(f.Ovoid($"Bead {wave}/{i}/{k}",from+new Vector3(k==0?.55f:-.5f,0,.1f-.2f*k),SZ,.18f-.04f*k,.2f,lit,Surface.Mint),orbit),s0,land,.03f).Lavish=k==1;
            Brief(f.Light($"Lobbed {wave}/{i}",from,1.4f,lit,Surface.Starburst,.85f),go-.02f,.18f,.3f).Lavish=i!=1;
            HcWake(f,$"Drop wake {wave}/{i}",lob,go,fly,4,.75f,lit,deep);
            if(wave==1||i==0)HcBurst(c,HcWorld(m),born+land,4,wave==1?14:6);
            Brief(f.Light($"Splashed {wave}/{i}",chest,2.2f,Colors.White.Lerp(water,.35f),Surface.Starburst,.95f),land-.02f,.22f,.3f);
            for(int k=0;k<5;k++){
                float a=k*MathF.Tau/5+i;var bit=f.Ovoid($"Splash {wave}/{i}/{k}",chest,SZ,.16f,.24f,k%2==0?water:lit,Surface.Mint);
                Arc(bit,chest,foot+new Vector3(1.1f*MathF.Cos(a),1.1f*MathF.Sin(a),.05f),.7f,6);Brief(bit,land,.4f);bit.Lavish=k%2==1||wave==0;
            }
            var puff=f.Light($"Salt puff {wave}/{i}",chest,1.5f,salt,Surface.Smoke,.5f);Brief(puff,land,.6f,.5f);puff.GrowTo=2;puff.Travel=SZ*.4f;puff.Lavish=wave==0;
            var ring=f.Floor($"Splash ring {wave}/{i}",foot+SZ*.11f,1.2f,lit,Surface.Wave,.8f);Brief(ring,land+.05f,.45f,.4f);ring.GrowTo=2.2f;ring.Lavish=wave==0;
        }
        foreach(int m in c.Marks)Brief(f.Floor($"Briny {m}",HcFoot(c,m)+SZ*.1f,2.4f,water,Surface.Accretion,.75f),last,.85f,.3f).SpinDegreesPerSecond=60;
        f.Lasts(last+1.05f);
        return born+last-.56f;
    }

    // ── Grave Ghoul · Howl · ribcage of breath ───────────────────────────────
    // The ghoul shrieks and a great ribcage of pale bone stands open before
    // it, five pairs of ribs on a spine, with green breath pouring through.
    // It heaves at each shriek, and a pair of ribs closes round the chest of
    // every ally like a clasp.
    float F36HcShriek(Casting c)
    {
        Color bone=Rgb(.62f,.6f,.52f),old=Rgb(.4f,.38f,.3f),breath=Rgb(.5f,.9f,.3f),sick=Rgb(.8f,1,.5f),fume=Rgb(.18f,.3f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,done=last+.5f;
        c.Beats(formed:born+.34f,act:hit-.5f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        var self=W(c.Source-c.Centre);var mouth=SpMouth(c);
        var spineAt=self+cam*.9f+SZ*.5f;
        float[] beats=[last-.5f,last-.27f,last];
        HcLamp(f.Hub("Breath lamp",spineAt+SZ*1),c,breath,7,3,.15f,done);
        var cage=f.Hub("Ribcage",spineAt);
        cage.Sizes.AddRange([(0,.1f),(.3f,1),(beats[0],1),(beats[0]+.05f,1.14f),(beats[0]+.16f,1),(beats[1],1),(beats[1]+.05f,1.14f),(beats[1]+.16f,1),(beats[2],1),(beats[2]+.05f,1.2f),(beats[2]+.2f,1),(done,1),(done+.2f,.3f)]);
        Piece R(Piece p,float from)=>HcSpan(On(p,cage),from,done+.2f,.15f);
        for(int i=0;i<6;i++)R(f.Ovoid($"Vertebra {i}",spineAt+SZ*(.35f*i),SZ,.26f-.01f*i,.3f,i%2==0?bone:old,Surface.Ivory),.04f*i);
        // Each rib in two lengths, on a hinge at the spine so that the pair opens as the cage heaves.
        for(int i=0;i<5;i++)for(int k=-1;k<=1;k+=2){
            float z=.3f+.35f*i,reach=.95f-.09f*MathF.Abs(i-1.5f);
            var rootAt=spineAt+SZ*z;
            var rib=On(f.Hub($"Rib {i}/{k}",rootAt),cage);rib.Hinge=SZ;
            rib.Turn.AddRange([(0,k*50),(.3f,k*10),(beats[0],k*10),(beats[0]+.05f,-k*14),(beats[0]+.18f,k*8),(beats[1],k*8),(beats[1]+.05f,-k*14),(beats[1]+.18f,k*8),(beats[2],k*8),(beats[2]+.05f,-k*22),(done,k*4)]);
            var bend=rootAt+across*(k*reach)+cam*.25f-SZ*.1f;var tip=rootAt+across*(k*reach*.75f)+cam*.8f-SZ*.3f;
            HcSpan(On(f.Limb($"Rib bow {i}/{k}",rootAt,bend,.13f,bone,Surface.Ivory),rib),.08f+.03f*i,done+.2f,.15f);
            HcSpan(On(f.Limb($"Rib end {i}/{k}",bend,tip,.11f,old,Surface.Ivory,kind:Shape.Cone),rib),.1f+.03f*i,done+.2f,.15f).Lavish=i%2==1&&k>0;
        }
        for(int i=0;i<5;i++){
            var gust=f.Ovoid($"Breath {i}",spineAt+SZ*(.4f+.3f*i)+cam*.4f,cam,.6f+.1f*(i%2),.8f,i%2==0?breath:sick,Surface.Plasma,.5f);
            HcGrow(gust,beats[0]-.1f+.05f*i,.14f,done,.3f);gust.UvScroll=new(0,2);gust.Lavish=i%2==1;if(i==2)gust.Sparks=(sick,36,1.3f,1.1f);
        }
        for(int b=0;b<3;b++){
            var ring=f.Add($"Shriek {b}",Shape.Torus,mouth,.3f,.3f,b==2?sick:breath,Surface.Plain,Aim(cam)+new Vector3(90,0,0),.8f);ring.Thickness=.04f;ring.Segments=28;Brief(ring,beats[b],.45f);ring.GrowTo=6+b;
            Brief(f.Light($"Shrill {b}",mouth,1.8f,Colors.White.Lerp(breath,.4f),Surface.Starburst,.9f),beats[b]-.02f,.2f,.3f);
            var fog=f.Floor($"Rolling breath {b}",self+SZ*.1f,2.4f,breath,Surface.Wave,.6f);Brief(fog,beats[b]+.02f,.55f,.3f);fog.GrowTo=3.5f+b;fog.Lavish=b<2;
        }
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);float land=last+.03f*n,end=land+.7f;
            // The clasp: two ribs that swing shut round the chest from behind.
            for(int k=-1;k<=1;k+=2){
                var hinge=chest-cam*.5f;
                var clasp=f.Hub($"Clasp {m}/{k}",hinge);clasp.StartAt=land-.1f;clasp.Hinge=SZ;clasp.Turn.AddRange([(0,k*70),(.1f,-k*4),(.16f,k*6),(.24f,0)]);
                var bend=hinge+across*(k*.6f)+cam*.3f;var tip=hinge+across*(k*.3f)+cam*1;
                HcSpan(On(f.Limb($"Clasp bow {m}/{k}",hinge,bend,.12f,bone,Surface.Ivory),clasp),land-.1f,end,.2f);
                HcSpan(On(f.Limb($"Clasp end {m}/{k}",bend,tip,.1f,bone,Surface.Ivory,kind:Shape.Cone),clasp),land-.1f,end,.2f);
            }
            HcBurst(c,HcWorld(m),born+land,3,8);
            Brief(f.Light($"Clasped {m}",chest,2.2f,Colors.White.Lerp(breath,.4f),Surface.Starburst,.85f),land-.02f,.24f,.3f);
            for(int i=0;i<3;i++){var reek=f.Light($"Taken in {m}/{i}",chest+SpScatter(i+n,.5f)+SZ*.3f,1.2f,i==1?sick:breath,Surface.Smoke,.5f);reek.Path.AddRange([chest+SpScatter(i+n,.9f)+SZ*.5f,chest]);Brief(reek,land+.05f*i,.4f);reek.GrowTo=.5f;reek.Lavish=i==2;}
            var frenzy=f.Light($"Frenzied {m}",foot+SZ*1,1.8f,breath,Surface.Corona,.55f);Brief(frenzy,land+.15f,.6f,.6f);frenzy.Travel=SZ*.6f;frenzy.Sparks=(sick,30,.9f,1.1f);
            Brief(f.Floor($"Grave ground {m}",foot+SZ*.1f,2.2f,breath,Surface.Fracture,.7f),land,.8f,.3f);
        }
        f.Lasts(last+1.05f);
        return born+beats[0];
    }

    // ── Highland Wyvern · Gust · wing of pale light ──────────────────────────
    // A wing half as big again as the wyvern's own stands in the air ahead
    // of it, made of light: white bones, three long finger spars and a
    // pale glowing skin between them. It comes down in one beat, and a wall
    // of dust and grit runs from under it across the enemy line.
    float F38HcGust(Casting c)
    {
        Color hide=Rgb(1,.92f,.62f),spar=Rgb(.66f,.65f,.6f),claw=Rgb(.66f,.66f,.66f),dustc=Rgb(.78f,.68f,.46f),dark=Rgb(.5f,.42f,.26f),pale=Rgb(.95f,.88f,.65f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,beat=last-.34f,run=.3f,done=last+.25f;
        c.Beats(formed:born+.32f,act:hit-.34f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        var shoulder=W(c.Source-c.Centre)+SZ*1.3f+cam*.5f+ahead*1.9f;
        HcCharge(f,c,hand,hide,pale,beat);
        var wing=f.Hub("Wing",shoulder);
        // The beat ends level with the ground and stays there to be seen. (It used to end forty degrees below level,
        // which put the whole wing under the grass from the moment it struck.)
        wing.Hinge=left;wing.Turn.AddRange([(0,-10),(.3f,-52),(beat-.04f,-60),(beat+.1f,6),(done,0)]);
        wing.Sizes.AddRange([(0,.1f),(.3f,1.25f),(done,1.25f),(done+.2f,.4f)]);
        HcLamp(wing,c,pale,8,3.2f,.15f,done);
        Piece Wg(Piece p,float from)=>HcSpan(On(p,wing),from,done+.2f,.15f);
        // Built lying forward along the line; the hinge stands it up before the beat.
        var elbow=shoulder+ahead*.9f+SZ*.25f;var wrist=elbow+ahead*.8f-SZ*.1f;
        Wg(f.Limb("Arm",shoulder,elbow,.2f,spar,Surface.Ivory),.04f);
        Wg(f.Limb("Forearm",elbow,wrist,.16f,spar,Surface.Ivory),.08f);
        Wg(f.Ovoid("Elbow",elbow,SZ,.26f,.26f,spar,Surface.Ivory),.06f);
        Wg(f.Limb("Thumb claw",wrist,wrist+ahead*.3f+SZ*.34f,.14f,claw,Surface.Ivory,kind:Shape.Cone),.12f);
        Vector3[] tips=[wrist+ahead*1.5f+SZ*.1f,wrist+ahead*1.2f-SZ*.9f,wrist+ahead*.4f-SZ*1.4f];
        for(int i=0;i<3;i++){
            Wg(f.Limb($"Spar {i}",wrist,tips[i],.1f,spar,Surface.Ivory,kind:Shape.Cone),.1f+.03f*i);
            // Skin between this spar and the next, or the body: two panes that overlap.
            var next=i<2?tips[i+1]:shoulder-SZ*.9f;
            for(int k=0;k<2;k++){
                var at=(wrist*(1.2f-.5f*k)+tips[i]*(.9f+.25f*k)+next*(.9f+.25f*k))/3;
                var skin=Wg(f.Ovoid($"Skin {i}/{k}",at,left,1.25f-.3f*k,.04f,k==0?hide:hide*.85f,Surface.Plasma,.85f),.14f+.03f*i);skin.UvScroll=new(.2f,.5f);skin.Lavish=k==1&&i==1;if(i==1&&k==0)skin.Sparks=(pale,36,1.4f,1.1f);
            }
        }
        Wg(f.Light("Wing light",wrist+ahead*.6f-SZ*.5f,3.4f,hide,Surface.Corona,.45f),.2f);
        Brief(f.Light("Downbeat",shoulder+ahead*1.4f-SZ*.6f,3.2f,Colors.White.Lerp(pale,.4f),Surface.Starburst,.85f),beat+.06f,.26f,.3f);
        // The wall: a bank of dust that runs along the ground, rolls and thins.
        float back=c.Spread+1.6f;var start=-ahead*back+SZ*.5f;var end=ahead*(c.Spread+1.2f)+SZ*.5f;
        Vector3 Run(float u)=>start.Lerp(end,u);
        var wall=HcRide(f,"Dust wall",Run,beat+.04f,beat+.08f,run+.1f);
        wall.Sizes.AddRange([(0,.3f),(.1f,1),(run+.1f,1.4f),(run+.3f,.8f)]);
        (float y,float z,float w)[] heaps=[(0,.2f,1.5f),(1.1f,.1f,1.2f),(-1.2f,.15f,1.3f),(2.1f,0,.9f),(-2.2f,.05f,1),(.5f,.8f,.9f),(-.7f,.75f,.8f)];
        for(int i=0;i<heaps.Length;i++){
            var (y,z,w)=heaps[i];
            var heap=HcSpan(On(f.Ovoid($"Dust {i}",start+left*y+SZ*z-ahead*(.2f*(i%3)),SZ,w,w*.75f,i%3==0?dark:i%3==1?dustc:pale,Surface.Plasma,.55f),wall),beat+.04f+.01f*i,beat+run+.4f,.25f);
            heap.Blend=Blend.Alpha;heap.UvScroll=new(.5f,.2f);heap.Lavish=i>=5;
        }
        HcWake(f,"Grit",Run,beat+.08f,run,7,1.5f,pale,dark);
        for(int i=0;i<5;i++){
            float u=.15f+.17f*i;var pebble=f.Ovoid($"Pebble {i}",Run(u),SZ,.16f+.03f*(i%2),.14f,dark,Surface.Masonry);
            Arc(pebble,Run(u)+left*(.8f*(i-2)),Run(Math.Min(1,u+.3f))+left*(1.1f*(i-2))-SZ*.4f,.7f,6);Brief(pebble,beat+.08f+run*u,.4f);pebble.SwingDegrees=300;pebble.Lavish=i%2==1;
        }
        foreach(int m in c.Marks){
            var chest=HcChest(c,m);var foot=HcFoot(c,m);
            HcBurst(c,HcWorld(m),born+last,4,14);
            Brief(f.Light($"Buffeted {m}",chest,2.4f,Colors.White.Lerp(pale,.3f),Surface.Starburst,.9f),last-.02f,.24f,.3f);
            for(int i=0;i<3;i++){var blown=f.Streak($"Blown {m}/{i}",chest-ahead*.4f+SZ*(.4f*(i-1)),chest+ahead*2+SZ*(.4f*(i-1)),.4f,pale,.6f,Surface.Slipstream);Brief(blown,last+.03f*i,.35f,.4f);blown.Lavish=i!=1;}
            var scour=f.Floor($"Scoured {m}",foot+SZ*.1f,2.3f,dustc,Surface.Fracture,.75f);scour.Blend=Blend.Alpha;Brief(scour,last,.8f,.4f);
        }
        f.Lasts(last+1.05f);
        return born+beat;
    }

    // ── Cliff Giant · Mountain Call · long horn ──────────────────────────────
    // A wooden horn as long as the giant is tall comes down from its mouth
    // to an upturned bell near the ground. Three calls roll out of the bell,
    // pebbles jump round every ally at each one, and the echo comes back
    // and closes on them.
    float F42HcMountainCall(Casting c)
    {
        Color wood=Rgb(.74f,.56f,.32f),band=Rgb(.95f,.75f,.3f),call=Rgb(1,.9f,.6f),rock=Rgb(.5f,.49f,.46f),dust=Rgb(.42f,.4f,.34f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,done=last+.45f;
        c.Beats(formed:born+.34f,act:hit-.5f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        var mouth=SpMouth(c);var self=W(c.Source-c.Centre);
        float[] beats=[last-.5f,last-.27f,last];
        // The horn runs from the mouth down and out on the camera's side, where its whole length shows.
        // The giant is broad: the horn starts clear of its face and its bell stands well out from its feet.
        var out_=(ahead*.85f+cam*.52f).Normalized();float tall=SpEyes(c.Who.Id);
        var lips=mouth+cam*.4f+ahead*.3f;var bellAt=self+out_*(1.9f+tall*.45f)+SZ*.7f;
        Vector3[] run=[lips,lips.Lerp(bellAt,.33f)+SZ*.15f,lips.Lerp(bellAt,.66f),bellAt];
        var mouthOfBell=bellAt+out_*.7f+SZ*.75f;var bell=(mouthOfBell-bellAt).Normalized();
        var horn=f.Hub("Horn",self);
        horn.Sizes.AddRange([(0,.1f),(.3f,1),(beats[0],1),(beats[0]+.05f,1.05f),(beats[0]+.15f,1),(beats[2],1),(beats[2]+.05f,1.07f),(beats[2]+.2f,1),(done,1),(done+.2f,.3f)]);
        Piece H(Piece p,float from)=>HcSpan(On(p,horn),from,done+.2f,.15f);
        for(int i=0;i<3;i++){
            H(f.Limb($"Tube {i}",run[i],run[i+1],.26f+.17f*i,wood,Surface.Plank),.04f*i);
            H(f.Ovoid($"Tube joint {i}",run[i+1],SZ,.3f+.17f*i,.3f+.17f*i,wood,Surface.Plank),.04f*i).Lavish=i==1;
            var ring=H(f.Add($"Hoop {i}",Shape.Torus,run[i].Lerp(run[i+1],.5f),.15f+.09f*i,.15f+.09f*i,band,Surface.Bronze,Aim(run[i+1]-run[i])+new Vector3(90,0,0)),.06f+.04f*i);ring.Thickness=.05f;
        }
        H(f.Limb("Bell",mouthOfBell,bellAt-bell*.1f,1.8f,wood,Surface.Plank,kind:Shape.Cone),.16f);
        var bellRim=H(f.Add("Bell rim",Shape.Torus,mouthOfBell,.9f,.9f,band,Surface.Bronze,Aim(bell)+new Vector3(90,0,0)),.18f);bellRim.Thickness=.06f;bellRim.Segments=30;
        H(f.Ovoid("Bell dark",mouthOfBell-bell*.08f,bell,1.6f,.14f,wood*.35f,Surface.Runestone),.18f);
        H(f.Ovoid("Mouthpiece",run[0],SZ,.34f,.34f,band,Surface.Bronze),.02f);
        HcLamp(f.Hub("Bell lamp",mouthOfBell),c,call,7,3,beats[0]-.05f,done);
        for(int b=0;b<3;b++){
            Brief(f.Light($"Blast {b}",mouthOfBell,2.4f,Colors.White.Lerp(call,.4f),Surface.Starburst,.9f),beats[b]-.02f,.22f,.3f);
            for(int i=0;i<2;i++){
                var note=f.Add($"Call {b}/{i}",Shape.Torus,mouthOfBell,.8f,.8f,call,Surface.Plain,Aim(bell)+new Vector3(90,0,0),.8f);
                note.Thickness=.035f;note.Segments=30;Brief(note,beats[b]+.06f*i,.45f);note.GrowTo=4+b;note.Travel=bell*1.6f;note.Lavish=i==1;
            }
            var roll=f.Floor($"Rolling call {b}",bellAt+SZ*-.4f,2.4f,call,Surface.Wave,.7f);Brief(roll,beats[b]+.02f,.55f,.3f);roll.GrowTo=3.5f+b;roll.Lavish=b<2;
        }
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);
            // Pebbles jump at every call: five of unequal size, a little higher each time.
            for(int b=0;b<3;b++)for(int i=0;i<5;i++){
                float a=i*MathF.Tau/5+n+b,r=.7f+.15f*(i%2),big=.14f+.05f*(i%3);var at=foot+new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),big*.4f);
                var pebble=f.Ovoid($"Pebble {m}/{b}/{i}",at,(SZ+SX*.4f).Normalized(),big,big*.8f,i%2==0?rock:rock*.75f,Surface.Masonry);
                Arc(pebble,at,at,.3f+.2f*b+.1f*(i%2),6);Brief(pebble,beats[b]+.04f+.01f*i,.26f+.04f*b);pebble.SwingDegrees=120;pebble.Lavish=b<2||i%2==1;
            }
            // The echo: rings that close on the ally from far out.
            for(int i=0;i<2;i++){
                var echo=f.Add($"Echo {m}/{i}",Shape.Torus,chest,1,1,call,Surface.Plain,default,.7f);echo.Thickness=.03f;echo.Segments=30;Brief(echo,last+.02f+.1f*i,.36f,3.4f);echo.GrowTo=.6f;echo.Lavish=i==1;
            }
            HcBurst(c,HcWorld(m),born+last+.1f,3,8);
            Brief(f.Light($"Answered {m}",chest,2.2f,Colors.White.Lerp(call,.4f),Surface.Starburst,.85f),last+.3f,.26f,.3f);
            var kick=f.Light($"Shaken dust {m}",foot+SZ*.25f,1.2f,dust,Surface.Smoke,.5f);Brief(kick,last,.6f,.5f);kick.Travel=SZ*.4f;kick.GrowTo=1.8f;kick.Blend=Blend.Alpha;
            var steadied=f.Light($"Steadied {m}",foot+SZ*1,1.8f,call,Surface.Corona,.55f);Brief(steadied,last+.3f,.6f,.6f);steadied.Travel=SZ*.6f;steadied.Sparks=(call,30,.9f,1.1f);
            Brief(f.Floor($"Echo ground {m}",foot+SZ*.1f,2.2f,call,Surface.Sundial,.7f),last,.85f,.3f).SpinDegreesPerSecond=50;
        }
        f.Lasts(last+1.05f);
        return born+beats[0];
    }

    // ── Cloud Serpent · Spark · lightning serpent ────────────────────────────
    // A small white serpent's head with two long whiskers and a pair of horns
    // leaves the serpent's mouth on a body made of lightning, six crooked
    // lengths that flicker in turn. It darts to the target, strikes and goes
    // to ground through it.
    float F43HcSerpentBolt(Casting c)
    {
        Color white=Rgb(.64f,.65f,.67f),bolt=Rgb(.6f,.9f,1),hot=Rgb(.95f,1,1),mane=Rgb(.3f,.7f,.95f),dusk=Rgb(.1f,.25f,.4f),gold=Rgb(1,.85f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.24f,go=last-fly;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        Vector3 Dart(float u)=>hand.Lerp(chest,u)+SZ*(.45f*MathF.Sin(u*MathF.PI*3)*(1-u))+left*(.35f*MathF.Sin(u*MathF.PI*2));
        HcCharge(f,c,hand,bolt,hot,go);
        var wyrm=HcRide(f,"Serpent",Dart,.05f,go,fly,ahead);
        wyrm.Sizes.AddRange([(0,.1f),(.2f,1.2f),(go-.05f,1.3f),(last-.05f,1.6f)]);
        HcLamp(wyrm,c,bolt,6,3.8f,.08f,last-.05f);
        Piece S(Piece p,float from=.05f)=>HcSpan(On(p,wyrm),from,last,.03f);
        S(f.Ovoid("Head",hand+ahead*.3f,ahead,.34f,.56f,white,Surface.Ivory));
        S(f.Ovoid("Snout",hand+ahead*.62f-SZ*.03f,ahead,.22f,.3f,white,Surface.Ivory),.07f);
        for(int k=-1;k<=1;k+=2){
            S(f.Limb($"Horn {k}",hand+ahead*.15f+left*(k*.1f)+SZ*.12f,hand-ahead*.25f+left*(k*.2f)+SZ*.42f,.1f,gold,Surface.Bronze,kind:Shape.Cone),.08f);
            S(f.Limb($"Whisker {k}",hand+ahead*.68f+left*(k*.08f),hand+ahead*.2f+left*(k*.55f)-SZ*.2f,.035f,white,Surface.Ivory),.09f);
            S(f.Limb($"Whisker end {k}",hand+ahead*.2f+left*(k*.55f)-SZ*.2f,hand-ahead*.5f+left*(k*.7f)-SZ*.05f,.03f,white,Surface.Ivory,kind:Shape.Cone),.1f).Lavish=k>0;
            S(f.Light($"Eye {k}",hand+ahead*.48f+left*(k*.11f)+SZ*.08f,.16f,gold,Surface.Corona,.95f),.1f);
        }
        for(int i=0;i<3;i++)S(f.Limb($"Mane {i}",hand+ahead*(.05f-.14f*i)+SZ*.14f,hand+ahead*(-.2f-.14f*i)+SZ*(.44f-.06f*i),.12f,mane,Surface.Mint,kind:Shape.Cone),.08f+.02f*i).Lavish=i==1;
        // The body: six crooked lengths behind the head, thinner toward the tail, lit in turn.
        Vector3 Kink(int i)=>hand-ahead*(.1f+.34f*i)+SZ*(.26f*(i%2*2-1)*(i==0?0:1))+left*(.16f*MathF.Sin(i*2.3f));
        for(int i=0;i<6;i++){
            var length=S(f.Limb($"Body {i}",Kink(i),Kink(i+1),.14f-.015f*i,i%2==0?hot:bolt,Surface.Plasma,.95f),.1f+.02f*i);
            length.FlashEvery=.1f;length.FlashOn=.1f-.012f*(i%3)-.02f;length.Lavish=i==5;
            if(i==2)length.Sparks=(hot,36,1.6f,1.1f);
        }
        for(int k=-1;k<=1;k+=2)S(f.Limb($"Tail fork {k}",Kink(6),Kink(6)-ahead*.3f+SZ*(k*.2f),.06f,bolt,Surface.Plasma,.95f,Shape.Cone),.2f).Lavish=true;
        HcWake(f,"Storm trail",Dart,go,fly,6,.9f,bolt,dusk);
        HcBurst(c,HcWorld(m),born+last,6,20);
        Brief(f.Light("Struck",chest,3.6f,Colors.White.Lerp(bolt,.3f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var clap=f.Add("Clap",Shape.Torus,chest,.45f,.45f,hot,Surface.Plain,default,.85f);clap.Thickness=.05f;clap.Segments=28;Brief(clap,last,.34f);clap.GrowTo=3.6f;
        // To ground: one thick crooked bolt down through the foe, and three thin ones over the grass.
        Vector3[] down=[chest+SZ*.9f,chest+left*.2f+SZ*.3f,chest-left*.15f-SZ*.3f,foot+left*.1f+SZ*.05f];
        for(int j=0;j<3;j++){var ground=f.Limb($"To ground {j}",down[j],down[j+1],.16f,j==1?hot:bolt,Surface.Plasma,.95f);Brief(ground,last,.34f);ground.FlashEvery=.08f;ground.FlashOn=.06f;}
        for(int i=0;i<3;i++){
            float a=i*MathF.Tau/3+.4f;var away=foot+new Vector3(1.3f*MathF.Cos(a),1.3f*MathF.Sin(a),.08f);var mid=foot.Lerp(away,.5f)+SpScatter(i,.2f)+SZ*.2f;
            var crawl=f.Limb($"Crawl {i}/a",foot+SZ*.08f,mid,.07f,bolt,Surface.Plasma,.95f);Brief(crawl,last+.03f*i,.3f);crawl.FlashEvery=.07f;crawl.FlashOn=.05f;crawl.Lavish=i!=0;
            var crawl2=f.Limb($"Crawl {i}/b",mid,away,.05f,hot,Surface.Plasma,.95f);Brief(crawl2,last+.03f*i,.3f);crawl2.FlashEvery=.07f;crawl2.FlashOn=.05f;crawl2.Lavish=true;
        }
        Brief(f.Floor("Scorch",foot+SZ*.1f,2.4f,bolt,Surface.ThunderSigil,.8f),last,.85f,.4f);
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Cloud Serpent · Gust · roll cloud ────────────────────────────────────
    // A long roll of cyan cloud forms across the serpent's side of the
    // field, heaped unevenly along its length with a curl at each end. It
    // turns over and over as it bears down on the enemy line, lightning
    // flickering inside, and rolls through every foe.
    float F43HcGust(Casting c)
    {
        Color cloud=Rgb(.45f,.85f,.95f),pale=Rgb(.85f,.97f,1),under=Rgb(.2f,.45f,.6f),bolt=Rgb(.95f,1,1),dust=Rgb(.4f,.38f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,go=last-.36f,done=last+.18f,gone=done+.25f;
        c.Beats(formed:born+.32f,act:hit-.36f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        float back=c.Spread+1.8f,half=c.Spread*.5f+1.4f;var start=-ahead*back+SZ*.95f;var end=ahead*(c.Spread+1)+SZ*.95f;
        Vector3 Way(float u)=>start.Lerp(end,u);
        HcCharge(f,c,hand,cloud,pale,go);
        var roll=HcRide(f,"Roll",Way,.06f,go,done-go);
        // It turns about its own length as it comes.
        roll.Animate=(p,t)=>{var size=p.Node.Scale;p.Node.Basis=new Basis(left,t*9);p.Node.Scale=size;};
        roll.Sizes.AddRange([(0,.1f),(.3f,.9f),(go-.06f,1),(done-.06f,1.15f),(gone-.06f,.5f)]);
        HcLamp(roll,c,cloud,8,3,.15f,done);
        Piece R(Piece p,float from)=>HcSpan(On(p,roll),from,gone,.2f);
        // One thick roll, and fourteen heaps of unequal size seated all round it and off the line, so that it is a
        // lumpy roll that turns and not a row of balls (quality rule 19).
        R(f.Ovoid("Core",start,left,1.35f,half*2.3f,cloud,Surface.Ivory),.06f);
        R(f.Ovoid("Core shade",start-SZ*.25f,left,1.2f,half*2.1f,under,Surface.Mint),.06f);
        for(int i=0;i<14;i++){
            float y=half*(-1+2*((i*5)%14)/13f),a=i*2.4f,big=.5f+.4f*MathF.Abs(MathF.Sin(i*1.7f));
            var at=start+left*y+(SZ*MathF.Cos(a)+ahead*MathF.Sin(a))*.48f;
            R(f.Ovoid($"Heap {i}",at,left,big,big*(.8f+.3f*(i%2)),i%3==0?pale:cloud,Surface.Ivory),.08f+.015f*i).Lavish=i%3==2;
        }
        for(int k=-1;k<=1;k+=2){
            var curl=R(f.Add($"Curl {k}",Shape.Torus,start+left*(k*(half+.3f)),.42f,.42f,pale,Surface.Mint,Aim(left)+new Vector3(90,0,0)),.2f);curl.Thickness=.1f;curl.Segments=22;
            R(f.Ovoid($"Curl eye {k}",start+left*(k*(half+.3f)),left,.3f,.24f,under,Surface.Mint),.22f);
        }
        for(int i=0;i<3;i++){
            var at=start+left*((i-1)*half*.6f);
            var flicker=R(f.Limb($"Inner bolt {i}",at+SZ*.5f+ahead*.2f,at-SZ*.5f-ahead*.2f,.07f,bolt,Surface.Plasma,.95f),go);flicker.FlashEvery=.16f+.05f*i;flicker.FlashOn=.05f;flicker.Lavish=i!=1;
        }
        HcWake(f,"Roll mist",u=>Way(u)-SZ*.5f,go,done-go,7,1.5f,pale,under);
        for(int i=0;i<5;i++){
            float u=(i+.5f)/5;var at=Way(u);at.Z=.09f;
            var flattened=f.Floor($"Flattened {i}",at,3,cloud,Surface.Wave,.55f);Brief(flattened,go+(done-go)*u,.6f,.6f);flattened.Lavish=i%2==1;
        }
        foreach(int m in c.Marks){
            var chest=HcChest(c,m);var foot=HcFoot(c,m);
            float u=Math.Clamp((foot.Dot(ahead)+back)/(back+c.Spread+1),0,1),at=go+(done-go)*u;
            HcBurst(c,HcWorld(m),born+at,4,12);
            Brief(f.Light($"Rolled over {m}",chest,2.4f,Colors.White.Lerp(cloud,.3f),Surface.Starburst,.9f),at-.02f,.24f,.3f);
            for(int i=0;i<3;i++){var blown=f.Streak($"Blown {m}/{i}",chest-ahead*.4f+SZ*(.4f*(i-1)),chest+ahead*2+SZ*(.4f*(i-1)),.4f,pale,.6f,Surface.Slipstream);Brief(blown,at+.03f*i,.35f,.4f);blown.Lavish=i!=1;}
            var kick=f.Light($"Kicked up {m}",foot+SZ*.3f,1.3f,dust,Surface.Smoke,.5f);Brief(kick,at,.6f,.5f);kick.Travel=ahead*1.2f+SZ*.4f;kick.GrowTo=1.9f;kick.Blend=Blend.Alpha;
            var snap=f.Limb($"Snap {m}",chest+SZ*.8f,chest-SZ*.3f+left*.2f,.08f,bolt,Surface.Plasma,.95f);Brief(snap,at,.22f);snap.FlashEvery=.07f;snap.FlashOn=.05f;snap.Lavish=true;
        }
        f.Lasts(last+1.05f);
        return born+go;
    }
}
