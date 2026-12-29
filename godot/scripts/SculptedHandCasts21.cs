using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17, in place of casts whose subject another cast in play
// already had (rule 7). This file, six that rouse the party: the Grave Ghoul's bagpipe, the Cliff Giant's
// bullroarer, the Feral Worgen's tailcoat, the Jungle Silverback's cymbals, the Ancient Protector's squirrels and
// the Riverpaw Gnoll's haunches.
public partial class Valley
{
    static Sculptor[] HandCasts21Table()=>[
        new("kind:36:1:Howl","bagpipe of skin",(v,c)=>v.F36HcBagpipe(c),0),
        new("kind:42:1:Roar","slate bullroarer",(v,c)=>v.F42HcBullroarer(c),0),
        new("kind:12:1:Howl","bursting tailcoat",(v,c)=>v.F12HcTailcoat(c),0),
        new("kind:33:1:Roar","clashing cymbals",(v,c)=>v.F33HcCymbals(c),0),
        new("kind:81:1:Roar","squirrels",(v,c)=>v.F81HcSquirrels(c),0),
        new("kind:3:1:Roar","flung haunches",(v,c)=>v.F3HcHaunches(c),0)];

    // ── Grave Ghoul · Howl · bagpipe of skin ─────────────────────────────────
    // A bagpipe stands in the air before the ghoul: a bag of stitched and
    // patched skin with three bone drones of unequal length, a chanter and a
    // blowpipe. It swells and is squeezed three times, and green breath
    // skirls out of the drones. A wisp of it goes to every ally and a bone
    // ring drops over each one's shoulders.
    float F36HcBagpipe(Casting c)
    {
        Color skin=Rgb(.5f,.56f,.42f),patchc=Rgb(.36f,.4f,.3f),bone=Rgb(.6f,.58f,.5f),thread=Rgb(.2f,.16f,.14f),breath=Rgb(.5f,.95f,.4f),pale=Rgb(.85f,1,.75f),rag=Rgb(.5f,.2f,.2f),deep=Rgb(.1f,.3f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,done=last+.6f;float[] skirl=[last-.5f,last-.27f,last-.04f];
        c.Beats(formed:born+.3f,act:hit-.5f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        var at=hand+ahead*.5f+SZ*.25f+cam*.25f;const float big=1.1f;
        HcCharge(f,c,hand,breath,pale,skirl[0]);
        var pipes=f.Hub("Bagpipe",at);pipes.Sizes.AddRange([(0,.1f),(.28f,big)]);
        foreach(float p in skirl)pipes.Sizes.AddRange([(p-.09f,big*1.12f),(p+.03f,big*.94f),(p+.13f,big)]);
        pipes.Sizes.AddRange([(done,big),(done+.2f,.3f)]);
        HcLamp(pipes,c,breath,7,3,.15f,done);
        Piece Bp(Piece p,float from)=>HcSpan(On(p,pipes),from,done+.2f,.15f);
        Bp(f.Ovoid("Bag",at,across,.8f,1.05f,skin,Surface.Masonry),.03f);
        Bp(f.Ovoid("Bag belly",at-SZ*.14f+across*.1f,across,.72f,.7f,skin,Surface.Masonry),.04f);
        for(int i=0;i<7;i++){var p=at+across*(.12f*(i-3))+cam*.37f+SZ*(.14f-.02f*Math.Abs(i-3));Bp(f.Limb($"Stitch {i}",p-SZ*.07f+across*.03f,p+SZ*.07f-across*.03f,.03f,thread,Surface.Runestone),.06f+.01f*i).Lavish=i%2==1;}
        for(int i=0;i<2;i++)Bp(f.Ovoid($"Patch {i}",at+across*(.3f-.5f*i)+cam*.36f-SZ*(.16f-.1f*i),cam,.3f-.08f*i,.06f,patchc,Surface.Masonry),.07f).Lavish=i==1;
        // Three drones out of the top, no two the same length, each with a stock, two rings and a flared end.
        float[] reach=[1.15f,.62f,.86f];var tops=new Vector3[3];var leans=new Vector3[3];
        for(int i=0;i<3;i++){
            var root=at+SZ*.34f+across*(.25f*(i-1));var dir=(SZ+across*(.12f*(i-1))-cam*.06f).Normalized();var top=root+dir*reach[i];tops[i]=at+(top-at)*big+dir*.1f;leans[i]=dir;
            Bp(f.Limb($"Stock {i}",root-dir*.06f,root+dir*.16f,.17f,bone,Surface.Ivory),.06f+.02f*i);
            Bp(f.Limb($"Drone {i}",root,top,.09f,thread,Surface.Runestone),.07f+.02f*i);
            for(int j=0;j<2;j++){var band=Bp(f.Add($"Drone ring {i}/{j}",Shape.Torus,root+dir*(reach[i]*(.4f+.34f*j)),.07f,.07f,bone,Surface.Ivory,Aim(dir)+new Vector3(90,0,0)),.09f+.02f*i);band.Thickness=.03f;band.Segments=14;band.Lavish=j==1;}
            Bp(f.Limb($"Drone bell {i}",top+dir*.12f,top-dir*.06f,.24f,bone,Surface.Ivory,kind:Shape.Cone),.1f+.02f*i);
        }
        Bp(f.Limb("Drone cord",at+SZ*.34f-across*.25f+SZ*.7f,at+SZ*.34f+across*.25f+SZ*.6f,.025f,rag,Surface.Mint),.12f);
        for(int i=0;i<2;i++)Bp(f.Limb($"Rag {i}",at+SZ*(1+.02f*i)+across*(.12f*(i*2-1)),at+SZ*(.68f+.06f*i)+across*(.14f*(i*2-1)),.13f,rag,Surface.Folio,kind:Shape.Cone),.13f).Lavish=i==1;
        var chanterTop=at+cam*.22f-SZ*.3f-across*.3f;var chanterEnd=chanterTop-SZ*.7f+ahead*.14f;
        Bp(f.Limb("Chanter",chanterTop,chanterEnd,.08f,thread,Surface.Runestone),.08f);
        Bp(f.Limb("Chanter bell",chanterEnd-SZ*.12f,chanterEnd+SZ*.04f,.22f,bone,Surface.Ivory,kind:Shape.Cone),.1f);
        for(int i=0;i<4;i++)Bp(f.Ovoid($"Finger hole {i}",chanterTop.Lerp(chanterEnd,.2f+.2f*i)+cam*.045f,cam,.045f,.03f,bone,Surface.Ivory),.1f).Lavish=i%2==1;
        Bp(f.Limb("Blowpipe",at-across*.36f+SZ*.3f,at-across*.52f+SZ*.66f-ahead*.3f,.065f,bone,Surface.Ivory),.09f);
        // Each squeeze: a gout of breath and a ring off every drone.
        for(int n=0;n<3;n++){
            float p=skirl[n];
            for(int i=0;i<3;i++){
                var gout=f.Limb($"Gout {n}/{i}",tops[i]+leans[i]*(.8f+.3f*(n==2?1:0)),tops[i],.5f,breath,Surface.Plasma,.6f,Shape.Cone);Brief(gout,p,.3f,.4f);gout.UvScroll=new(0,-4);gout.Lavish=i==1&&n<2;
                var ring=f.Add($"Skirl ring {n}/{i}",Shape.Torus,tops[i],.12f,.12f,pale,Surface.Plain,Aim(leans[i])+new Vector3(90,0,0),.8f);ring.Thickness=.03f;ring.Segments=18;Brief(ring,p+.03f*i,.3f);ring.GrowTo=n==2?4.2f:3;ring.Travel=leans[i]*.7f;ring.Lavish=i!=1;
            }
            Brief(f.Light($"Skirl {n}",at+SZ*1.2f,n==2?3.4f:2.4f,Colors.White.Lerp(breath,.4f),Surface.Starburst,.85f),p-.01f,.22f,.3f);
            for(int i=0;i<3;i++){var fog=f.Light($"Breath {n}/{i}",tops[i]+SpScatter(i+n,.2f),1.3f,i==1?pale:deep,Surface.Smoke,.5f);Brief(fog,p+.04f*i,.7f,.5f);fog.Travel=SZ*.6f+SpScatter(i,.3f);fog.GrowTo=1.9f;fog.Blend=i==1?Blend.Additive:Blend.Alpha;fog.Lavish=true;}
        }
        foreach(int m in c.Marks){
            int k=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);var crown=HcCrown(c,m);float land=last+.03f*k-.03f*(c.Marks.Length-1),leave=land-.26f;
            var source=tops[k%3];var road=HcBend(source,crown,SZ*.7f);
            for(int j=0;j<4;j++){
                float size=.3f-.06f*j;var wisp=f.Ovoid($"Breath wisp {m}/{j}",source,SZ,size,size*1.3f,j==0?pale:breath,Surface.Plasma,.9f-.12f*j);for(int q=0;q<=10;q++)wisp.Path.Add(road(q/10f));
                wisp.Duration=.26f;HcSpan(wisp,leave+.025f*j,leave+.025f*j+.26f,.04f);wisp.Lavish=j%2==1;
            }
            HcBurst(c,HcWorld(m,1),born+land,3,0);
            Brief(f.Light($"Roused {m}",crown,2.4f,Colors.White.Lerp(breath,.4f),Surface.Starburst,.9f),land-.02f,.26f,.3f);
            // The bone ring: it drops from over the head and stays on the shoulders.
            var rest=foot+SZ*(SpEyes(m)*.78f);
            var collar=f.Add($"Bone ring {m}",Shape.Torus,rest,.5f,.5f,bone,Surface.Ivory,new(8,6,0));collar.Thickness=.06f;collar.Segments=24;collar.Path.AddRange([crown+SZ*.2f,rest,rest]);collar.PathAt.AddRange([0,.14f,.8f]);HcSpan(collar,land,done,.2f);collar.Sizes.AddRange([(0,1.6f),(.14f,1)]);
            for(int i=0;i<3;i++){float a=i*MathF.Tau/3+k;HcGrow(f.Ovoid($"Ring knuckle {m}/{i}",rest+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),0),SZ,.16f,.16f,bone,Surface.Ivory),land+.14f,.06f,done,.2f).Lavish=i!=0;}
            Brief(f.Floor($"Howled over {m}",foot+SZ*.1f,2.3f,breath,Surface.Sundial,.7f),land,.85f,.3f).SpinDegreesPerSecond=-70;
            var rise=f.Light($"Risen breath {m}",foot+SZ*.9f,1.8f,pale,Surface.Corona,.55f);Brief(rise,land+.12f,.6f,.6f);rise.Travel=SZ*.5f;rise.Sparks=(pale,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+skirl[0];
    }

    // ── Cliff Giant · Mountain Call · slate bullroarer ───────────────────────
    // The giant whirls a bullroarer over its head: a blade of slate banded in
    // ochre on a long rope. It hangs, swings up level and goes round three
    // times, roaring, and a ring of sound rolls out at each turn. Pebbles
    // jump round every ally and a hoop of stone closes on each of them.
    float F42HcBullroarer(Casting c)
    {
        Color slate=Rgb(.38f,.42f,.5f),darks=Rgb(.24f,.26f,.32f),ropec=Rgb(.6f,.5f,.34f),ochre=Rgb(.85f,.5f,.2f),sound=Rgb(.8f,.75f,.6f),pale=Rgb(1,.95f,.8f),dust=Rgb(.42f,.38f,.32f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,whirl=last-.62f,done=last+.5f;
        c.Beats(formed:born+.3f,act:hit-.62f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        var self=W(c.Source-c.Centre);float tall=Math.Clamp(HeadHeight.GetValueOrDefault(c.Who.Id,1.9f),1.4f,2.5f);
        var pivot=self+ahead*.3f+SZ*(tall+.4f);
        HcCharge(f,c,hand,sound,pale,whirl);
        // The turning: slow at first, three times round by the hit, and running down after.
        float Angle(float t)=>t<whirl?.5f*MathF.Sin(t*6):t<last?19*MathF.Pow((t-whirl)/(last-whirl),1.6f):19+18*(t-last)-12*(t-last)*(t-last);
        var spinner=f.Hub("Bullroarer",pivot);spinner.Animate=(p,t)=>{var size=p.Node.Scale;p.Node.Basis=new Basis(SZ,Angle(t));p.Node.Scale=size;};
        spinner.Sizes.AddRange([(0,.1f),(.26f,1.5f),(done,1.5f),(done+.2f,.3f)]);
        HcLamp(spinner,c,sound,8,2.8f,whirl,done);
        // The rope hangs down from the hand and lifts as it gathers speed.
        var arm=On(f.Hub("Rope",pivot),spinner);arm.Hinge=left;arm.Turn.AddRange([(0,78),(whirl,74),(whirl+.26f,10),(last+.2f,8),(done,60)]);
        Piece Rp(Piece p,float from)=>HcSpan(On(p,arm),from,done+.2f,.15f);
        for(int j=0;j<4;j++)Rp(f.Limb($"Rope {j}",pivot+ahead*(.28f*j)-SZ*(.012f*j*j),pivot+ahead*(.28f*(j+1))-SZ*(.012f*(j+1)*(j+1)),.04f,ropec,Surface.Bark),.03f+.02f*j);
        var root=pivot+ahead*1.12f-SZ*.19f;
        Rp(f.Ovoid("Knot",root,SZ,.13f,.13f,ropec,Surface.Bark),.1f);
        Rp(f.Limb("Slate blade",root,root+ahead*.72f,.34f,slate,Surface.Masonry,kind:Shape.FacetedBlade),.1f);
        for(int i=0;i<2;i++){var band=Rp(f.Add($"Ochre band {i}",Shape.Torus,root+ahead*(.2f+.26f*i),.15f-.02f*i,.15f-.02f*i,ochre,Surface.Mint,Aim(ahead)+new Vector3(90,0,0)),.12f);band.Thickness=.03f;band.Segments=14;band.Lavish=i==1;}
        Rp(f.Limb("Tassel",root+ahead*.72f,root+ahead*.98f-SZ*.1f,.1f,ochre,Surface.Folio,kind:Shape.Cone),.13f);
        var grip=HcSpan(On(f.Add("Grip ring",Shape.Torus,pivot,.09f,.09f,darks,Surface.Runestone),spinner),.04f,done+.2f,.15f);grip.Thickness=.03f;grip.Segments=14;
        // What the eye keeps of a thing going round fast: a faint hoop where the blade passes.
        var blur=f.Add("Blade's round",Shape.Torus,pivot-SZ*.36f,2.2f,2.2f,sound,Surface.Plain,default,.3f);blur.Thickness=.05f;blur.Segments=40;HcSpan(blur,whirl+.24f,last+.3f,.2f);blur.FadeIn=.15f;
        float[] turn=[whirl+.3f,last-.16f,last];
        for(int i=0;i<3;i++){
            var roar=f.Add($"Roar ring {i}",Shape.Torus,pivot-SZ*.3f,.5f,.5f,i==2?pale:sound,Surface.Plain,default,.8f);roar.Thickness=.045f;roar.Segments=40;Brief(roar,turn[i],.45f);roar.GrowTo=i==2?8:6;roar.Travel=-SZ*(tall*.6f);roar.Lavish=i==0;
            Brief(f.Light($"Roar {i}",pivot,i==2?3.6f:2.4f,Colors.White.Lerp(sound,.4f),Surface.Starburst,.85f),turn[i]-.01f,.22f,.3f).Lavish=i==0;
        }
        foreach(int m in c.Marks){
            int k=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);float land=last+.03f*k-.03f*(c.Marks.Length-1);
            HcBurst(c,HcWorld(m,1),born+land,3,0);
            Brief(f.Light($"Called {m}",chest,2.4f,Colors.White.Lerp(sound,.4f),Surface.Starburst,.9f),land-.02f,.26f,.3f);
            for(int i=0;i<6;i++){
                float a=i*MathF.Tau/6+k,size=.12f+.07f*MathF.Abs(MathF.Sin(i*2.1f+k));var spot=foot+new Vector3((.8f+.15f*(i%2))*MathF.Cos(a),(.8f+.15f*(i%2))*MathF.Sin(a),.07f);
                var pebble=f.Ovoid($"Pebble {m}/{i}",spot,SZ,size,size*.8f,i%2==0?slate:darks,Surface.Masonry);pebble.Path.AddRange([spot,spot+SZ*(.5f+.2f*(i%3)),spot,spot+SZ*.14f,spot]);pebble.PathAt.AddRange([0,.12f,.26f,.34f,.42f]);HcSpan(pebble,land-.02f+.01f*i,done,.2f);pebble.Lavish=i%2==1;
            }
            // The hoop of stone: five blocks in a ring that closes on the ally.
            var hoop=f.Hub($"Stone hoop {m}",chest);hoop.StartAt=land;hoop.Sizes.AddRange([(0,2.2f),(.2f,1),(done-land-.12f,1),(done-land,.6f)]);HcSpin(hoop,SZ,1.6f);
            for(int i=0;i<5;i++){float a=i*MathF.Tau/5;var r=new Vector3(MathF.Cos(a),MathF.Sin(a),0);HcSpan(On(f.Add($"Hoop block {m}/{i}",Shape.BevelBlock,chest+r*.62f,.34f+.06f*(i%2),.22f,i%2==0?slate:darks,Surface.Masonry,new(0,0,a*180/MathF.PI+90)),hoop),land,done,.15f).Lavish=i%2==1;}
            Brief(f.Floor($"Echo {m}",foot+SZ*.1f,2.4f,sound,Surface.Fracture,.7f),land,.85f,.3f);
            var dustUp=f.Light($"Dust {m}",foot+SZ*.3f,1.6f,dust,Surface.Smoke,.5f);dustUp.Blend=Blend.Alpha;Brief(dustUp,land,.7f,.5f);dustUp.GrowTo=1.8f;dustUp.Travel=SZ*.4f;dustUp.Lavish=true;
        }
        f.Lasts(last+1.05f);
        return born+whirl;
    }

    // ── Feral Worgen · Howl · bursting tailcoat ──────────────────────────────
    // A gentleman's tailcoat hangs before the worgen as if a man were in it,
    // with a waistcoat, a cravat and a top hat over the collar. At the howl
    // grey bristles come through its seams, and it bursts: the two halves are
    // thrown aside, the hat goes up, and a strip of its red lining flies to
    // every ally and ties itself round them.
    float F12HcTailcoat(Casting c)
    {
        Color cloth=Rgb(.24f,.1f,.16f),lining=Rgb(.78f,.15f,.15f),vest=Rgb(.5f,.42f,.2f),linen=Rgb(.6f,.6f,.58f),brass=Rgb(.9f,.72f,.3f),fur=Rgb(.36f,.36f,.42f),furpale=Rgb(.55f,.56f,.62f),hatc=Rgb(.1f,.1f,.12f),howl=Rgb(.95f,.3f,.25f),pale=Rgb(1,.8f,.7f),night=Rgb(.06f,.05f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,strain=last-.52f,rip=last-.26f,done=last+.6f;
        c.Beats(formed:born+.3f,act:hit-.52f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        var at=hand+ahead*.55f+SZ*.25f+cam*.2f;var n=(cam*.85f+ahead*.3f).Normalized();var wide=HcAcross(n);
        HcCharge(f,c,hand,howl,pale,strain);
        HcLamp(f.Hub("Coat lamp",at),c,howl,7,3,strain,done);
        // What is inside it: a back of grey bristles that swells, and howls once the coat is off.
        var beast=f.Hub("Bristled back",at);beast.StartAt=strain;beast.Sizes.AddRange([(0,.5f),(rip-strain,1),(rip-strain+.08f,1.25f),(last-strain,1.15f),(done-strain-.15f,1.15f),(done-strain,.4f)]);
        HcSpan(On(f.Ovoid("Back",at+SZ*.05f,SZ,.7f,1,fur,Surface.Masonry),beast),strain,done,.15f);
        for(int i=0;i<10;i++){
            float a=i*2.4f,up=.5f-.1f*(i%4);var dir=(wide*MathF.Cos(a)*.8f-n*.5f*MathF.Abs(MathF.Sin(a))+SZ*(.5f+.3f*MathF.Sin(i*1.3f))).Normalized();
            HcSpan(On(f.Limb($"Bristle {i}",at+SZ*up+dir*.26f,at+SZ*up+dir*(.62f+.14f*(i%3)),.17f,i%2==0?fur:furpale,Surface.Masonry,kind:Shape.Cone),beast),strain+.02f*i,done,.15f).Lavish=i%3==2;
        }
        // The coat, in two halves. Each has a front, a lapel, a shoulder, a sleeve in two lengths with a cuff, and a tail.
        for(int k=-1;k<=1;k+=2){
            var aside=at+wide*(k*1.3f)+SZ*.5f;var fallen=at+wide*(k*2)-SZ*.9f;
            var half=f.Hub($"Coat half {k}",at);half.Path.AddRange([at,at,aside,fallen]);half.PathAt.AddRange([0,rip,rip+.18f,rip+.5f]);
            half.Animate=(p,t)=>{if(t<rip)return;var size=p.Node.Scale;p.Node.Basis=new Basis(n,-k*(t-rip)*5);p.Node.Scale=size;};
            half.Sizes.AddRange([(0,.1f),(.26f,1),(strain,1),(strain+.1f,1.1f),(rip,1.16f),(rip+.5f,.5f)]);
            Piece Ct(Piece p,float from)=>HcSpan(On(p,half),from,rip+.5f,.12f);
            Ct(f.Ovoid($"Front {k}",at+wide*(k*.24f)+n*.04f,SZ,.5f,1,cloth,Surface.Folio),.03f);
            Ct(f.Limb($"Lapel {k}",at+wide*(k*.07f)+SZ*.42f+n*.24f,at+wide*(k*.3f)+SZ*.06f+n*.27f,.2f,lining,Surface.Folio,kind:Shape.Cone),.06f);
            Ct(f.Ovoid($"Shoulder {k}",at+wide*(k*.42f)+SZ*.4f,SZ,.38f,.3f,cloth,Surface.Folio),.05f);
            Ct(f.Limb($"Tail {k}",at+wide*(k*.2f)-SZ*.42f-n*.1f,at+wide*(k*.3f)-SZ*1.25f-n*.22f,.36f,cloth,Surface.Folio,kind:Shape.Cone),.07f);
            Ct(f.Limb($"Tail lining {k}",at+wide*(k*.14f)-SZ*.46f-n*.06f,at+wide*(k*.24f)-SZ*1.1f-n*.14f,.2f,lining,Surface.Folio,kind:Shape.Cone),.08f).Lavish=k>0;
            var joint=at+wide*(k*.5f)+SZ*.38f;var elbow=joint+wide*(k*.06f)-SZ*.46f;var cuff=elbow+n*.08f-SZ*.4f;
            var sleeve=On(f.Hub($"Sleeve {k}",joint),half);sleeve.Hinge=n;sleeve.Turn.AddRange([(0,0),(strain,k*4),(strain+.12f,k*-40),(rip,k*-62),(rip+.3f,k*-120)]);
            HcSpan(On(f.Limb($"Upper sleeve {k}",joint,elbow,.22f,cloth,Surface.Folio),sleeve),.06f,rip+.5f,.12f);
            HcSpan(On(f.Limb($"Lower sleeve {k}",elbow,cuff,.19f,cloth,Surface.Folio),sleeve),.07f,rip+.5f,.12f);
            var band=HcSpan(On(f.Add($"Cuff {k}",Shape.Torus,cuff,.1f,.1f,linen,Surface.Mint),sleeve),.08f,rip+.5f,.12f);band.Thickness=.035f;band.Segments=14;
            for(int i=0;i<3;i++)HcSpan(On(f.Limb($"Claw {k}/{i}",cuff+n*(.05f*(i-1)),cuff-SZ*.3f+n*(.1f*(i-1))+wide*(k*.06f),.07f,furpale,Surface.Ivory,kind:Shape.Cone),sleeve),strain+.1f+.02f*i,rip+.5f,.12f).Lavish=i!=1;
            if(k>0)for(int i=0;i<3;i++)Ct(f.Ovoid($"Button {i}",at+wide*.04f+n*.3f+SZ*(.14f-.2f*i),n,.09f,.06f,brass,Surface.Bronze),.09f).Lavish=i==1;
        }
        // The waistcoat and cravat go with the burst; the hat goes up and comes down.
        var shirt=f.Hub("Waistcoat",at);shirt.Sizes.AddRange([(0,.1f),(.26f,1),(rip,1.1f),(rip+.1f,.3f)]);
        HcSpan(On(f.Ovoid("Waistcoat front",at+n*.14f-SZ*.05f,SZ,.36f,.8f,vest,Surface.Folio),shirt),.05f,rip+.1f,.06f);
        HcSpan(On(f.Ovoid("Cravat",at+SZ*.4f+n*.22f,n,.24f,.12f,linen,Surface.Mint),shirt),.07f,rip+.1f,.06f);
        var neck=HcSpan(On(f.Add("Collar",Shape.Torus,at+SZ*.5f,.2f,.2f,linen,Surface.Mint,new(14,0,0)),shirt),.07f,rip+.1f,.06f);neck.Thickness=.05f;neck.Segments=18;
        var brimAt=at+SZ*.92f;var hatUp=brimAt+SZ*1.2f+wide*.5f;var hatDown=(at+wide*1.4f+n*.5f) with{Z=.2f};
        var hat=f.Hub("Top hat",brimAt);hat.Path.AddRange([brimAt,brimAt,hatUp,hatDown,hatDown]);hat.PathAt.AddRange([0,rip,rip+.22f,rip+.55f,done]);
        hat.Animate=(p,t)=>{var size=p.Node.Scale;p.Node.Basis=t<rip?new Basis(n,.08f*MathF.Sin(t*5)):t<rip+.55f?new Basis(n,(t-rip)*11):new Basis(n,1.9f);p.Node.Scale=size;};
        hat.Sizes.AddRange([(0,.1f),(.26f,1),(done,1),(done+.2f,.3f)]);
        HcSpan(On(f.Limb("Hat crown",brimAt,brimAt+SZ*.46f,.42f,hatc,Surface.Runestone),hat),.08f,done+.2f,.15f);
        HcSpan(On(f.Ovoid("Hat brim",brimAt,SZ,.7f,.06f,hatc,Surface.Runestone),hat),.09f,done+.2f,.15f);
        var ribbon=HcSpan(On(f.Add("Hat band",Shape.Torus,brimAt+SZ*.08f,.215f,.215f,lining,Surface.Mint),hat),.1f,done+.2f,.15f);ribbon.Thickness=.035f;ribbon.Segments=20;
        // The burst and the howl.
        Brief(f.Light("Seams go",at,2.6f,Colors.White.Lerp(howl,.4f),Surface.Starburst,.8f),strain,.2f,.3f);
        Brief(f.Light("Bursts",at,4,Colors.White.Lerp(howl,.3f),Surface.Starburst,.95f),rip-.02f,.3f,.3f);
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;var out_=wide*MathF.Cos(a)+SZ*MathF.Sin(a);var down=at+out_*1.3f;down.Z=.07f;
            var scrap=f.Limb($"Scrap {i}",at,at+out_*.3f,.16f,i%3==0?lining:cloth,Surface.Folio,kind:Shape.FacetedBlade);scrap.Path.AddRange([at,at+out_*(.9f+.2f*(i%2)),down,down]);scrap.PathAt.AddRange([0,.16f,.44f,.7f]);HcSpan(scrap,rip,rip+.7f,.2f);scrap.SwingDegrees=240;scrap.Lavish=i%2==1;
        }
        for(int i=0;i<3;i++){var ring=f.Add($"Howl ring {i}",Shape.Torus,at+SZ*.7f,.4f,.4f,i==1?pale:howl,Surface.Plain,default,.8f);ring.Thickness=.045f;ring.Segments=30;Brief(ring,rip+.06f+.09f*i,.45f);ring.GrowTo=6;ring.Travel=SZ*.9f;ring.Lavish=i==1;}
        var dusk=f.Floor("Night falls",SZ*.08f,c.Spread*2+4,night,Surface.Veil,.5f);dusk.Blend=Blend.Alpha;HcSpan(dusk,rip,done+.2f,.3f);dusk.FadeIn=.2f;
        foreach(int m in c.Marks){
            int k=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);float land=last+.03f*k-.03f*(c.Marks.Length-1),fly=land-rip;
            var road=HcLob(at,chest,.9f);
            var strip=f.Limb($"Strip {m}",at,at+SZ*.6f,.14f,lining,Surface.Folio,kind:Shape.FacetedBlade);for(int q=0;q<=10;q++)strip.Path.Add(road(q/10f));strip.Duration=fly;HcSpan(strip,rip,land,.03f);strip.SwingDegrees=400;
            HcWake(f,$"Strip air {m}",road,rip,fly,3,.6f,pale,night);
            HcBurst(c,HcWorld(m,1),born+land,3,0);
            Brief(f.Light($"Bound {m}",chest,2.4f,Colors.White.Lerp(howl,.4f),Surface.Starburst,.9f),land-.02f,.26f,.3f);
            // The band: it goes round the chest, knotted on the camera's side with two ends hanging.
            var tie=f.Add($"Red band {m}",Shape.Torus,chest+SZ*.2f,.5f,.5f,lining,Surface.Mint,new(10,6,0));tie.Thickness=.07f;tie.Segments=24;HcGrow(tie,land,.1f,done,.2f,1.8f);
            var knotAt=chest+SZ*.2f+cam*.5f;
            HcGrow(f.Ovoid($"Band knot {m}",knotAt,SZ,.18f,.18f,lining,Surface.Mint),land+.08f,.06f,done,.2f);
            for(int i=0;i<2;i++)HcGrow(f.Limb($"Band end {m}/{i}",knotAt,knotAt-SZ*(.4f+.1f*i)+HcAcross(cam)*(.16f*(i*2-1)),.13f,i==0?lining:cloth,Surface.Folio,kind:Shape.Cone),land+.1f,.08f,done,.2f).Lavish=i==1;
            Brief(f.Floor($"Howled {m}",foot+SZ*.1f,2.3f,howl,Surface.Sundial,.7f),land,.85f,.3f).SpinDegreesPerSecond=-80;
            var rise=f.Light($"Risen {m}",foot+SZ*.9f,1.8f,howl,Surface.Corona,.5f);Brief(rise,land+.12f,.6f,.6f);rise.Travel=SZ*.5f;rise.Sparks=(pale,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+strain;
    }

    // ── Jungle Silverback · Chest Beat · clashing cymbals ────────────────────
    // Two great cymbals of beaten silver, each with a boss and a leather
    // strap, hang either side of the gorilla and are clashed in front of its
    // chest three times, the third hardest. Each clash throws a ring and
    // sparks, and a small cymbal spins up ringing beside every ally.
    float F33HcCymbals(Casting c)
    {
        Color silver=Rgb(.62f,.64f,.7f),bright=Rgb(.88f,.9f,.96f),darks=Rgb(.36f,.38f,.44f),strap=Rgb(.5f,.28f,.16f),pale=Rgb(1,1,.9f),dust=Rgb(.4f,.4f,.45f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,done=last+.55f;float[] clash=[last-.5f,last-.28f,last-.04f];
        c.Beats(formed:born+.3f,act:hit-.5f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        // They meet along a line turned half toward the camera, so that their faces are seen and not their edges (rule 19).
        across=(across*.72f+cam*.7f).Normalized();
        var middle=hand+ahead*.3f+SZ*.3f;
        HcCharge(f,c,hand,silver,pale,clash[0]);
        HcLamp(f.Hub("Cymbal lamp",middle),c,bright,8,3,clash[0]-.05f,done);
        for(int k=-1;k<=1;k+=2){
            Vector3 Out(float far)=>middle+across*(k*far);var rest=Out(1.05f);var meet=Out(.1f);
            var plate=f.Hub($"Cymbal {k}",rest);
            plate.Path.AddRange([rest,rest,meet,Out(.8f),Out(.8f),meet,Out(1.2f),Out(1.3f),meet,Out(1.1f),rest]);
            plate.PathAt.AddRange([0,clash[0]-.1f,clash[0],clash[0]+.09f,clash[1]-.09f,clash[1],clash[1]+.09f,clash[2]-.11f,clash[2],clash[2]+.12f,done]);
            plate.Hinge=ahead;plate.Turn.Add((0,k*8));foreach(float t in clash)plate.Turn.AddRange([(t,0),(t+.03f,k*9),(t+.08f,-k*6),(t+.13f,k*3)]);
            plate.Sizes.AddRange([(0,.1f),(.26f,1.35f),(done,1.35f),(done+.2f,.3f)]);
            Piece Cy(Piece p,float from)=>HcSpan(On(p,plate),from,done+.2f,.15f);
            Cy(f.Ovoid($"Plate {k}",rest,across,1.15f,.09f,silver,Surface.Bronze),.03f);
            Cy(f.Ovoid($"Boss {k}",rest+across*(k*.07f),across,.42f,.24f,bright,Surface.Bronze),.05f);
            var rim=Cy(f.Add($"Rim {k}",Shape.Torus,rest,.575f,.575f,darks,Surface.Bronze,Aim(across)+new Vector3(90,0,0)),.05f);rim.Thickness=.025f;rim.Segments=30;
            for(int i=0;i<2;i++){var groove=Cy(f.Add($"Groove {k}/{i}",Shape.Torus,rest,.42f-.13f*i,.42f-.13f*i,darks,Surface.Bronze,Aim(across)+new Vector3(90,0,0)),.06f);groove.Thickness=.05f;groove.Segments=26;groove.Lavish=i==1;}
            var loop=Cy(f.Add($"Strap {k}",Shape.Torus,rest+across*(k*.24f),.11f,.11f,strap,Surface.Bark,Aim(ahead)+new Vector3(90,0,0)),.07f);loop.Thickness=.035f;loop.Segments=14;
            Cy(f.Ovoid($"Strap knot {k}",rest+across*(k*.16f),SZ,.11f,.11f,strap,Surface.Bark),.08f).Lavish=k>0;
        }
        for(int i=0;i<3;i++){
            float t=clash[i];bool hard=i==2;
            Brief(f.Light($"Clash {i}",middle,hard?4.2f:2.8f,Colors.White.Lerp(silver,.3f),Surface.Starburst,.95f),t-.01f,.24f,.3f);
            var ring=f.Add($"Clash ring {i}",Shape.Torus,middle,.5f,.5f,hard?pale:bright,Surface.Plain,Aim(across)+new Vector3(90,0,0),.85f);ring.Thickness=.045f;ring.Segments=34;Brief(ring,t,.4f);ring.GrowTo=hard?6:3.6f;
            for(int j=0;j<(hard?8:5);j++){
                float a=j*MathF.Tau/(hard?8:5)+i;var out_=ahead*MathF.Cos(a)+SZ*MathF.Sin(a);
                var jet=f.Limb($"Clash spark {i}/{j}",middle+out_*.5f,middle+out_*(1.1f+.3f*(j%2)),.12f,j%2==0?bright:pale,Surface.Plasma,.9f,Shape.Cone);Brief(jet,t,.24f,.3f);jet.Lavish=j%2==1;
            }
            if(hard){var down=f.Add("Ground ring",Shape.Torus,middle with{Z=.14f},.6f,.6f,bright,Surface.Plain,default,.8f);down.Thickness=.05f;down.Segments=36;Brief(down,t,.5f);down.GrowTo=(c.Spread+2)/.6f;}
        }
        foreach(int m in c.Marks){
            int k=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);float land=last+.03f*k-.03f*(c.Marks.Length-1);
            HcBurst(c,HcWorld(m,1),born+land,3,0);
            Brief(f.Light($"Rung {m}",chest,2.4f,Colors.White.Lerp(silver,.4f),Surface.Starburst,.9f),land-.02f,.26f,.3f);
            // The small cymbal: it comes up off the ground beside the ally, turning, and rings twice.
            var low=foot+cam*.7f+SZ*.15f;var high=foot+cam*.6f+SZ*(SpEyes(m)*.66f);
            var small=f.Hub($"Small cymbal {m}",low);small.StartAt=land-.06f;small.Path.AddRange([low,high,high]);small.PathAt.AddRange([0,.2f,done-land]);
            small.Sizes.AddRange([(0,.2f),(.14f,1),(done-land-.1f,1),(done-land+.06f,.3f)]);HcSpin(small,SZ,9);
            var tilt=(cam+SZ*.5f).Normalized();
            HcSpan(On(f.Ovoid($"Small plate {m}",low,tilt,.56f,.06f,silver,Surface.Bronze),small),land-.06f,done,.15f);
            HcSpan(On(f.Ovoid($"Small boss {m}",low+tilt*.05f,tilt,.2f,.14f,bright,Surface.Bronze),small),land-.04f,done,.15f);
            for(int i=0;i<2;i++){var ring=f.Add($"Small ring {m}/{i}",Shape.Torus,high,.3f,.3f,i==0?bright:pale,Surface.Plain,default,.8f);ring.Thickness=.035f;ring.Segments=24;ring.Facing=Facing.FaceCamera;Brief(ring,land+.16f+.14f*i,.4f);ring.GrowTo=3.4f;ring.Lavish=i==1;}
            Brief(f.Floor($"Beaten ground {m}",foot+SZ*.1f,2.3f,silver,Surface.Fracture,.7f),land,.85f,.3f);
            var rise=f.Light($"Roused {m}",foot+SZ*.9f,1.8f,bright,Surface.Corona,.5f);Brief(rise,land+.12f,.6f,.6f);rise.Travel=SZ*.5f;rise.Sparks=(pale,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+clash[0];
    }

    // ── Ancient Protector · Forest Cry · squirrels ───────────────
    // The old tree groans and the forest answers: a red squirrel for each
    // ally bolts out of its crown, a walnut in its paws and its tail arched
    // over its back, and bounds down the air to that ally's shoulder. It sits
    // up, pushes the nut into the ally's keeping and is gone.
    float F81HcSquirrels(Casting c,bool rally=false)
    {
        Color russet=Rgb(.72f,.36f,.14f),darkr=Rgb(.45f,.2f,.08f),cream=Rgb(.6f,.55f,.42f),nut=Rgb(.55f,.36f,.16f),cup=Rgb(.36f,.42f,.18f),leaf=Rgb(.35f,.6f,.2f),pale=Rgb(.9f,1,.7f),dusk=Rgb(.14f,.26f,.1f),eye=Rgb(.06f,.05f,.05f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,cry=last-.58f,done=last+.6f;
        c.Beats(formed:born+.3f,act:hit-.58f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        if(rally)f.Tone=null;
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        var self=W(c.Source-c.Centre);float tall=Math.Clamp(HeadHeight.GetValueOrDefault(c.Who.Id,1.9f),1.6f,2.6f);var crownAt=self+SZ*(tall+.2f)+cam*.3f;
        HcCharge(f,c,hand,leaf,pale,cry);
        // The cry: two rings out of the trunk and leaves shaken from the crown.
        Brief(f.Light("Groan",crownAt,3,Colors.White.Lerp(leaf,.4f),Surface.Starburst,.85f),cry-.02f,.26f,.3f);
        for(int i=0;i<2;i++){var ring=f.Add($"Cry ring {i}",Shape.Torus,self+SZ*1.2f,.6f,.6f,i==0?pale:leaf,Surface.Plain,default,.8f);ring.Thickness=.045f;ring.Segments=34;Brief(ring,cry+.1f*i,.5f);ring.GrowTo=(c.Spread+2.4f)/.6f;ring.Lavish=i==1;}
        for(int i=0;i<7;i++){
            float a=i*MathF.Tau/7;var top=crownAt+new Vector3(.7f*MathF.Cos(a),.7f*MathF.Sin(a),.2f*MathF.Sin(i*2f));var down=top+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),0);down.Z=.07f;
            var fall=f.Ovoid($"Shaken leaf {i}",top,(SZ+cam*.4f).Normalized(),.26f,.04f,i%2==0?leaf:cup,Surface.Folio);fall.Path.AddRange([top,top.Lerp(down,.35f)+HcAcross(cam)*.3f,top.Lerp(down,.7f)-HcAcross(cam)*.3f,down]);fall.PathAt.AddRange([0,.3f,.6f,.9f]);HcSpan(fall,cry+.04f*i,cry+.04f*i+1,.2f);fall.SwingDegrees=160*(i%2*2-1);fall.Lavish=i%2==1;
        }
        foreach(int m in c.Marks){
            int k=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);float land=last+.03f*k-.03f*(c.Marks.Length-1),appear=cry+.04f*k,run=land-appear-.08f,span=done-appear;
            var perch=chest+cam*.45f+SZ*.2f;
            if(rally){
                perch+=cam*.534f+SZ*(m==c.Who.Id?.649f:.293f);
                if(m==c.Who.Id)perch+=HcAcross(cam)*.913f;
                var seed=Brief(f.Light("Seed",crownAt+HcAcross(cam)*.352f*(k-1),1.728f,SapGold,Surface.Spark,.921f),appear-.171f,.338f);
                seed.Sparks=(leaf,12,.843f,.262f);
                ForestRally(f,c,m,cam,perch,land,done);
            }
            var heading=perch-crownAt;heading.Z=0;heading=heading.Length()>.2f?heading.Normalized():ahead;
            Vector3 Road(float u)=>crownAt.Lerp(perch,u)+SZ*(.5f*MathF.Sin(u*MathF.PI)+.3f*MathF.Abs(MathF.Sin(u*MathF.PI*3)));
            Vector3 Where(float t)=>t<.08f?crownAt:t<.08f+run?Road((t-.08f)/run):t<span-.12f?perch:perch+SZ*(4*(t-span+.12f));
            var critter=HcTour(f,$"Squirrel {m}",Where,appear,done);
            // Nose first while it runs; sitting up once it has arrived.
            var level=HcTurnTo(ahead,heading);var sat=new Basis(level*left,-.9f)*level;
            critter.Animate=(p,t)=>{
                var size=p.Node.Scale;
                if(t<.08f+run&&t>=.08f){float u=(t-.08f)/run;p.Node.Basis=HcTurnTo(ahead,Road(Math.Min(1,u+.04f))-Road(Math.Max(0,u-.04f)));}
                else p.Node.Basis=t<.08f?level:sat;
                p.Node.Scale=size;
            };
            var sizeAtPerch=rally?1.828f:1.25f;
            critter.Sizes.AddRange([(0,.2f),(.08f,sizeAtPerch),(span-.12f,sizeAtPerch),(span,.3f)]);
            if(k==0)HcLamp(critter,c,leaf,5,2.6f,.05f,span);
            var o=crownAt;
            Piece Sq(Piece p,float from=0)=>HcSpan(On(p,critter),appear+from,done,.1f);
            Sq(f.Ovoid($"Body {m}",o,ahead,.32f,.58f,russet,Surface.Masonry));
            Sq(f.Ovoid($"Belly {m}",o-SZ*.06f+ahead*.06f,ahead,.26f,.4f,cream,Surface.Masonry),.01f);
            var head=o+ahead*.33f+SZ*.1f;
            Sq(f.Ovoid($"Head {m}",head,ahead,.26f,.3f,russet,Surface.Masonry),.01f);
            Sq(f.Ovoid($"Snout {m}",head+ahead*.14f-SZ*.03f,ahead,.13f,.14f,cream,Surface.Masonry),.02f).Lavish=true;
            for(int s=-1;s<=1;s+=2){
                Sq(f.Limb($"Ear {m}/{s}",head+left*(s*.08f)+SZ*.09f,head+left*(s*.11f)+SZ*.28f-ahead*.03f,.09f,darkr,Surface.Masonry,kind:Shape.Cone),.02f);
                Sq(f.Ovoid($"Eye {m}/{s}",head+left*(s*.11f)+ahead*.07f+SZ*.04f,left*s,.06f,.04f,eye,Surface.Runestone),.02f).Lavish=s<0;
                Sq(f.Limb($"Hind leg {m}/{s}",o-ahead*.16f+left*(s*.13f)-SZ*.08f,o-ahead*.06f+left*(s*.16f)-SZ*.3f,.11f,russet,Surface.Masonry),.02f).Lavish=s<0;
                Sq(f.Limb($"Fore paw {m}/{s}",o+ahead*.2f+left*(s*.09f)-SZ*.06f,o+ahead*.42f+left*(s*.05f)-SZ*.1f,.07f,darkr,Surface.Masonry),.02f);
            }
            // The tail: four tufts of unequal size in an arch over the back.
            Vector3[] arch=[o-ahead*.3f+SZ*.1f,o-ahead*.46f+SZ*.36f,o-ahead*.36f+SZ*.64f,o-ahead*.16f+SZ*.74f];float[] tuft=[.22f,.32f,.28f,.18f];
            for(int i=0;i<4;i++)Sq(f.Ovoid($"Tail {m}/{i}",arch[i],i<3?arch[i+1]-arch[i]:ahead,tuft[i],tuft[i]*1.4f,i%2==0?russet:darkr,Surface.Masonry),.02f+.01f*i).Lavish=i==3;
            var held=o+ahead*.5f-SZ*.02f;
            HcSpan(On(f.Ovoid($"Walnut {m}",held,SZ,.2f,.2f,nut,Surface.Plank),critter),appear,land,.04f);
            var seam=HcSpan(On(f.Add($"Walnut seam {m}",Shape.Torus,held,.1f,.1f,darkr,Surface.Plank,Aim(left)+new Vector3(90,0,0)),critter),appear,land,.04f);seam.Thickness=.02f;seam.Segments=14;
            HcWake(f,$"Scamper {m}",Road,appear+.08f,run,3,.6f,pale,dusk);
            // Given.
            HcBurst(c,HcWorld(m,1),born+land,3,0);
            Brief(f.Light($"Given {m}",chest,2.4f,Colors.White.Lerp(leaf,.4f),Surface.Starburst,.9f),land-.02f,.26f,.3f);
            var sunk=f.Ovoid($"Nut given {m}",perch,SZ,.2f,.26f,pale,Surface.Plasma,.9f);sunk.Path.AddRange([perch+cam*.1f,chest]);Brief(sunk,land,.16f);sunk.GrowTo=.4f;
            for(int i=0;i<2;i++){var ring=f.Add($"Green ring {m}/{i}",Shape.Torus,foot+SZ*.3f,.6f,.6f,i==0?leaf:pale,Surface.Mint);ring.Thickness=.045f;ring.Segments=24;Brief(ring,land+.08f*i,.45f);ring.Travel=SZ*(SpEyes(m)*.8f);ring.Lavish=i==1;}
            Brief(f.Floor($"Forest floor {m}",foot+SZ*.1f,2.3f,leaf,Surface.Sundial,.7f),land,.85f,.3f).SpinDegreesPerSecond=60;
            var rise=f.Light($"Roused {m}",foot+SZ*.9f,1.8f,pale,Surface.Corona,.5f);Brief(rise,land+.12f,.6f,.6f);rise.Travel=SZ*.5f;rise.Sparks=(pale,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+cry;
    }

    // ── Riverpaw Gnoll · War Yip · flung haunches ────────────────────────────
    // The gnoll yips and flings the pack its meat: a haunch on the bone for
    // every ally, a red joint with a cap of fat, tumbling end over end. Each
    // is caught before an ally's face and gone in two bites; the bone drops
    // at its feet and red hackles stand up from the ground round it.
    float F3HcHaunches(Casting c)
    {
        Color meat=Rgb(.62f,.16f,.12f),fat=Rgb(.6f,.5f,.36f),bonec=Rgb(.6f,.58f,.5f),yip=Rgb(.95f,.3f,.2f),pale=Rgb(1,.8f,.6f),dusk=Rgb(.3f,.08f,.06f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fling=last-.48f,done=last+.6f;
        c.Beats(formed:born+.3f,act:hit-.48f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        HcCharge(f,c,hand,yip,pale,fling);
        HcLamp(f.Hub("Yip lamp",hand),c,yip,6,2.8f,fling-.05f,last);
        for(int i=0;i<3;i++){
            var bark=f.Add($"Yip {i}",Shape.Torus,hand+SZ*.2f,.2f,.2f,i==1?pale:yip,Surface.Plain,Aim(ahead)+new Vector3(90,0,0),.85f);bark.Thickness=.04f;bark.Segments=22;Brief(bark,fling+.1f*i,.3f);bark.GrowTo=4;bark.Travel=ahead*.9f;bark.Lavish=i==1;
            Brief(f.Light($"Yipped {i}",hand+SZ*.2f,1.8f,Colors.White.Lerp(yip,.4f),Surface.Starburst,.85f),fling+.1f*i-.01f,.16f,.3f).Lavish=i==1;
        }
        var tee=hand+SZ*.25f;
        foreach(int m in c.Marks){
            int k=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);float land=last+.03f*k-.03f*(c.Marks.Length-1),appear=fling-.14f+.04f*k,go=.14f,fly=land-appear-go,eaten=go+fly+.3f;
            var caught=chest+SZ*.42f+cam*.34f;var road=HcLob(tee,caught,1.1f);
            Vector3 Where(float t)=>t<go?tee:t<go+fly?road((t-go)/fly):caught;
            var joint=HcTour(f,$"Haunch {m}",Where,appear,appear+eaten);
            joint.Animate=(p,t)=>{var size=p.Node.Scale;p.Node.Basis=t<go?Basis.Identity:t<go+fly?new Basis(left,(t-go)*13):new Basis(left,fly*13);p.Node.Scale=size;};
            joint.Sizes.AddRange([(0,.2f),(go,1),(go+fly,1.15f),(go+fly+.06f,1.15f),(go+fly+.09f,.75f),(go+fly+.18f,.75f),(go+fly+.21f,.4f),(eaten,.1f)]);
            if(k==0)HcLamp(joint,c,yip,5,2.6f,go,go+fly);
            var o=tee;
            Piece Hn(Piece p,float from=0)=>HcSpan(On(p,joint),appear+from,appear+eaten,.04f);
            Hn(f.Ovoid($"Meat {m}",o,ahead,.46f,.68f,meat,Surface.Masonry));
            Hn(f.Ovoid($"Fat {m}",o-ahead*.2f,ahead,.45f,.3f,fat,Surface.Masonry),.02f);
            var grain=Hn(f.Add($"Marbling {m}",Shape.Torus,o+ahead*.06f,.215f,.215f,fat,Surface.Masonry,Aim(ahead)+new Vector3(90,0,0)),.03f);grain.Thickness=.025f;grain.Segments=16;grain.Lavish=true;
            Hn(f.Limb($"Bone {m}",o+ahead*.24f,o+ahead*.72f,.1f,bonec,Surface.Ivory),.02f);
            for(int s=-1;s<=1;s+=2)Hn(f.Ovoid($"Knuckle {m}/{s}",o+ahead*.74f+SZ*(s*.06f),SZ,.13f,.13f,bonec,Surface.Ivory),.03f).Lavish=s<0;
            HcWake(f,$"Smell of meat {m}",road,appear+go,fly,3,.6f,pale,dusk);
            // Caught and eaten: two snaps, crumbs, and the bone let fall.
            HcBurst(c,HcWorld(m,1),born+land,3,0);
            Brief(f.Light($"Caught {m}",caught,2.4f,Colors.White.Lerp(yip,.4f),Surface.Starburst,.9f),land-.02f,.24f,.3f);
            for(int b=0;b<2;b++){
                float at=land+.07f+.12f*b;Brief(f.Light($"Snap {m}/{b}",caught,1.4f,Colors.White,Surface.Starburst,.85f),at,.12f,.3f).Lavish=b==1;
                for(int i=0;i<3;i++){var to=caught+SpScatter(i+b*3+k,.6f)-SZ*.5f;var crumb=f.Ovoid($"Crumb {m}/{b}/{i}",caught,SZ,.1f,.1f,i==1?fat:meat,Surface.Masonry);crumb.Path.AddRange([caught,caught.Lerp(to,.5f)+SZ*.3f,to]);Brief(crumb,at,.3f);crumb.Lavish=i!=0;}
            }
            var lie=foot+cam*.6f+left*.3f+SZ*.08f;
            var dropped=f.Limb($"Dropped bone {m}",lie-ahead*.26f,lie+ahead*.26f,.09f,bonec,Surface.Ivory);dropped.Path.AddRange([caught,lie,lie]);dropped.PathAt.AddRange([0,.2f,.6f]);HcSpan(dropped,land+.26f,done,.2f);dropped.SwingDegrees=120;
            // Hackles: seven red spines of unequal height in a ring.
            for(int i=0;i<7;i++){
                float a=i*MathF.Tau/7+k;var r=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                HcGrow(f.Limb($"Hackle {m}/{i}",foot+r*.8f+SZ*.05f,foot+r*.95f+SZ*(.45f+.25f*MathF.Abs(MathF.Sin(i*2.2f))),.16f,i%2==0?yip:meat,Surface.Folio,kind:Shape.Cone),land+.03f+.012f*i,.1f,done,.2f).Lavish=i%2==1;
            }
            Brief(f.Floor($"Blooded ground {m}",foot+SZ*.1f,2.3f,yip,Surface.Sundial,.7f),land,.85f,.3f).SpinDegreesPerSecond=90;
            var rise=f.Light($"Roused {m}",foot+SZ*.9f,1.8f,yip,Surface.Corona,.5f);Brief(rise,land+.12f,.6f,.6f);rise.Travel=SZ*.5f;rise.Sparks=(pale,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+fling;
    }
}
