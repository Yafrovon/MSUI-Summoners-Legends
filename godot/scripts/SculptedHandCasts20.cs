using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17, in place of casts whose subject another cast in play
// already had (rule 7). This file: the Flamewalker's crucible, the Sand Scarab's bellows, the Alchemist Slime's
// portcullis, the Sun Priest's sunflower, the Naga Siren's chimes and the Murloc Tidecaller's sponge.
public partial class Valley
{
    static Sculptor[] HandCasts20Table()=>[
        new("kind:91:1:Strip","crucible in tongs",(v,c)=>v.F91HcCrucible(c),.08f),
        new("kind:50:1:Strip","sand bellows",(v,c)=>v.F50HcBellows(c),.07f),
        new("kind:58:1:Strip","melting portcullis",(v,c)=>v.F58HcPortcullis(c),.08f),
        new("kind:96:1:Purify","sunflower",(v,c)=>v.F96HcSunflower(c),0),
        new("kind:17:1:Purify","sea-glass chimes",(v,c)=>v.F17HcChimes(c),0),
        new("kind:6:1:Purify","sea sponge",(v,c)=>v.F6HcSponge(c),0)];

    // ── Flamewalker · Molten Touch · crucible in tongs ───────────────────────
    // The target's ward shows as a steel breastplate with two shoulder plates.
    // A clay crucible gripped in iron tongs, brimming white, sails over and
    // is tipped: the metal runs down the breast. The steel reddens out from
    // the pour, the shoulders drop off, and the breastplate runs into a pool.
    float F91HcCrucible(Casting c)
    {
        Color clay=Rgb(.5f,.36f,.3f),ironc=Rgb(.26f,.26f,.3f),molten=Rgb(1,.72f,.25f),white=Rgb(1,.95f,.75f),steel=Rgb(.55f,.58f,.64f),hot=Rgb(1,.35f,.12f),soot=Rgb(.16f,.12f,.12f),gold=Rgb(.9f,.7f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.3f,go=last-fly-.16f,over=go+fly,pour=last-.1f,melt=last+.5f,gone=last+.8f;
        c.Beats(formed:born+.3f,act:hit-.46f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var n=(cam*.85f-ahead*.5f).Normalized();var wide=HcAcross(n);var breast=chest+n*.5f;float shown=go-.1f;
        HcCharge(f,c,hand,molten,white,go);
        // The ward.
        var plate=f.Hub("Breastplate",breast);plate.StartAt=shown;
        plate.Path.AddRange([breast,breast,breast-SZ*.95f]);plate.PathAt.AddRange([0,last+.16f-shown,melt-shown]);
        plate.Sizes.AddRange([(0,.2f),(.14f,1),(last+.16f-shown,1),(melt-shown,.4f)]);
        Piece Pl(Piece p,float from=0)=>HcSpan(On(p,plate),shown+from,melt+.05f,.1f);
        Pl(f.Ovoid("Breast",breast,n,1.05f,.3f,steel,Surface.Runestone));
        Pl(f.Limb("Keel",breast+SZ*.44f+n*.14f,breast-SZ*.44f+n*.14f,.09f,gold,Surface.Bronze),.03f);
        var collar=Pl(f.Add("Collar",Shape.Torus,breast+SZ*.5f,.26f,.26f,gold,Surface.Bronze,new(20,0,0)),.04f);collar.Thickness=.05f;collar.Segments=20;
        for(int i=0;i<2;i++)Pl(f.Ovoid($"Lame {i}",breast-SZ*(.5f+.16f*i)+n*.02f,n,.8f-.12f*i,.14f,steel*.85f,Surface.Runestone),.05f+.02f*i).Lavish=i==1;
        var heat=Pl(f.Ovoid("Red heat",breast+n*.06f+SZ*.1f,n,1,.3f,hot,Surface.Plasma,.8f),last-shown);heat.Sizes.AddRange([(0,.15f),(.3f,1.1f)]);heat.Sparks=(molten,36,1.5f,1.1f);
        for(int k=-1;k<=1;k+=2){
            var at=breast+wide*(k*.62f)+SZ*.36f;var down=foot+n*.5f+wide*(k*1.1f)+SZ*.12f;float drop=last+.1f+.08f*(k+1)/2;
            var shoulder=f.Ovoid($"Shoulder plate {k}",at,(SZ+wide*(k*.5f)).Normalized(),.56f,.3f,steel,Surface.Runestone);
            shoulder.Path.AddRange([at,at,at.Lerp(down,.5f)+SZ*.3f,down,down]);shoulder.PathAt.AddRange([0,drop-shown,drop-shown+.14f,drop-shown+.3f,gone-shown]);
            shoulder.Sizes.AddRange([(0,.2f),(.14f,1)]);HcSpan(shoulder,shown+.03f,gone,.2f);shoulder.SpinDegreesPerSecond=k*30;
            Brief(f.Floor($"Dropped {k}",down with{Z=.1f},.9f,hot,Surface.Starburst,.7f),drop+.3f,.3f,.4f).Lavish=k>0;
        }
        Brief(f.Light("Ward shown",breast,2.6f,Colors.White.Lerp(steel,.5f),Surface.Starburst,.7f),shown,.2f,.3f);
        // The crucible: a cup, a rim and a foot, held in tongs.
        // It stops short of the foe and below its name plate, and tips toward it: the handles of the tongs lift.
        var held=hand+ahead*.4f+SZ*.3f;var above=breast+SZ*.72f-ahead*.6f;var lob=HcLob(held,above,.5f);
        Vector3 Where(float t)=>t<go?held:t<over?lob((t-go)/fly):above;
        var pot=HcTour(f,"Crucible",Where,0,gone);
        pot.Hinge=left;pot.Turn.AddRange([(0,0),(pour-.08f,0),(pour+.02f,78),(last+.3f,78),(last+.42f,8)]);
        pot.Sizes.AddRange([(0,.1f),(.26f,1.15f),(gone-.15f,1.15f),(gone,.3f)]);
        HcLamp(pot,c,molten,6,3.4f,.12f,last+.34f);
        var o=held;
        Piece Pt(Piece p,float from)=>HcSpan(On(p,pot),from,gone,.12f);
        Pt(f.Limb("Cup",o+SZ*.3f,o-SZ*.42f,.62f,clay,Surface.Masonry,kind:Shape.Cone),.03f);
        Pt(f.Ovoid("Cup foot",o-SZ*.34f,SZ,.3f,.2f,soot,Surface.Masonry),.05f);
        var rim=Pt(f.Add("Rim",Shape.Torus,o+SZ*.3f,.31f,.31f,soot,Surface.Masonry),.05f);rim.Thickness=.045f;rim.Segments=24;
        var melted=Pt(f.Ovoid("Melt",o+SZ*.27f,SZ,.54f,.1f,white,Surface.Plasma,1),.08f);melted.Sparks=(molten,40,1.5f,1.1f);HcSpan(melted,.08f,last+.3f,.1f);
        Pt(f.Light("Melt glow",o+SZ*.4f,1.6f,molten,Surface.Corona,.6f),.1f);
        var jaw=Pt(f.Add("Tong jaw",Shape.Torus,o,.26f,.26f,ironc,Surface.Runestone),.06f);jaw.Thickness=.04f;jaw.Segments=20;
        for(int k=-1;k<=1;k+=2){
            Pt(f.Limb($"Tong {k}",o+left*(k*.27f),o-ahead*1.35f-left*(k*.13f),.06f,ironc,Surface.Runestone),.07f);
            var loop=Pt(f.Add($"Tong loop {k}",Shape.Torus,o-ahead*1.44f-left*(k*.15f),.09f,.09f,ironc,Surface.Runestone),.09f);loop.Thickness=.025f;loop.Segments=14;loop.Lavish=k>0;
        }
        Pt(f.Ovoid("Rivet",o-ahead*.9f,SZ,.12f,.1f,gold,Surface.Bronze),.08f);
        HcWake(f,"Heat",lob,go,fly,5,.9f,molten,soot);
        // The pour: a thread of white metal and seven beads of unequal size down onto the breast.
        var lipAt=above+ahead*.4f+SZ*.02f;var struck=breast+SZ*.3f+n*.1f-ahead*.1f;
        var stream=f.Limb("Pour",lipAt,struck,.11f,white,Surface.Plasma,1);HcGrow(stream,pour,.08f,last+.3f,.08f,.2f);
        for(int i=0;i<7;i++){
            float size=.12f+.07f*MathF.Abs(MathF.Sin(i*2.2f)),start=pour+.05f*i;
            var bead=f.Ovoid($"Poured bead {i}",lipAt,SZ,size,size*1.5f,i%2==0?white:molten,Surface.Plasma,.95f);bead.Path.AddRange([lipAt,struck,struck-SZ*(.3f+.1f*(i%3))+wide*(.14f*(i%3-1))]);bead.PathAt.AddRange([0,.1f,.24f]);HcSpan(bead,start,start+.24f,.03f);bead.Lavish=i%2==1;
        }
        HcBurst(c,HcWorld(m),born+last,6,22);
        Brief(f.Light("Poured",struck,3.3f,Colors.White.Lerp(molten,.3f),Surface.Starburst,.95f),last-.02f,.28f,.3f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;var out_=wide*MathF.Cos(a)+SZ*MathF.Sin(a);
            var spit=f.Limb($"Spatter {i}",struck+out_*.15f,struck+out_*(.7f+.2f*(i%2))+n*.2f,.12f,i%2==0?molten:white,Surface.Plasma,.9f,Shape.Cone);Brief(spit,last,.28f,.3f);spit.Lavish=i%2==1;
        }
        for(int i=0;i<4;i++){
            float start=last+.14f+.07f*i;var edge=breast-SZ*.5f+wide*(.25f*(i-1.5f));var down=edge with{Z=.1f};
            var drip=f.Ovoid($"Running steel {i}",edge,SZ,.16f,.3f,i%2==0?hot:molten,Surface.Plasma,.9f);drip.Path.AddRange([edge,down]);Brief(drip,start,.22f);drip.Lavish=i%2==1;
        }
        var pool=f.Floor("Steel pool",foot+n*.5f+SZ*.09f,1.9f,hot,Surface.Wave,.85f);HcGrow(pool,last+.2f,.3f,gone+.25f,.3f);
        Brief(f.Floor("Pool light",foot+n*.5f+SZ*.1f,2.6f,molten,Surface.Corona,.55f),last+.2f,.8f,.4f);
        for(int i=0;i<4;i++){var smoke=f.Light($"Scorch smoke {i}",chest+SpScatter(i,.4f)+n*.3f,1.3f,i==1?molten:soot,Surface.Smoke,.5f);Brief(smoke,last+.07f*i,.8f,.5f);smoke.Travel=SZ*.8f;smoke.GrowTo=1.9f;smoke.Blend=i==1?Blend.Additive:Blend.Alpha;smoke.Lavish=i>=2;}
        f.Lasts(last+1.1f);
        return born+go;
    }

    // ── Sand Scarab · Sand Blast · sand bellows ──────────────────────────────
    // The target's ward stands over it as a ribbed dome. A bellows, two
    // boards of wood on a wedge of leather with a brass nozzle, is worked
    // three times at the scarab's side, and each stroke blows a cone of sand
    // at the dome. The dome flakes, shrinks and at the third stroke is gone.
    float F50HcBellows(Casting c)
    {
        Color wood=Rgb(.52f,.35f,.2f),leather=Rgb(.36f,.2f,.14f),brass=Rgb(.85f,.65f,.25f),sand=Rgb(.95f,.78f,.35f),pale=Rgb(1,.95f,.7f),ward=Rgb(.4f,.75f,1),wpale=Rgb(.85f,.95f,1),dust=Rgb(.5f,.42f,.24f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,gone=last+.6f;float[] puff=[last-.5f,last-.27f,last-.05f];
        c.Beats(formed:born+.3f,act:hit-.5f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var at=hand+ahead*.45f+SZ*.25f+cam*.2f;var d=chest-at;d.Z*=.5f;d=d.Normalized();var side=d.Cross(SZ).Normalized();var up=side.Cross(d).Normalized();const float big=1.25f;
        var nose=at+d*.72f;var mouth=at+d*(1.22f*big);
        HcCharge(f,c,hand,sand,pale,puff[0]-.1f);
        var body=f.Hub("Bellows",at);
        body.Path.Add(at);body.PathAt.Add(0);foreach(float p in puff){body.Path.AddRange([at,at-d*.12f,at]);body.PathAt.AddRange([p-.01f,p+.03f,p+.12f]);}
        body.Sizes.AddRange([(0,.1f),(.26f,big),(gone,big),(gone+.2f,.3f)]);
        HcLamp(body,c,sand,5.5f,2.8f,.12f,gone);
        Piece Bl(Piece p,float from)=>HcSpan(On(p,body),from,gone+.2f,.15f);
        Bl(f.Ovoid("Lower board",at-up*.17f-d*.08f,up,.9f,.09f,wood,Surface.Plank),.03f);
        Bl(f.Limb("Lower neck",at-up*.17f+d*.3f,nose-up*.08f,.3f,wood,Surface.Plank),.04f);
        Bl(f.Limb("Lower handle",at-up*.17f-d*.48f,at-up*.2f-d*1,.11f,wood,Surface.Plank),.05f);
        Bl(f.Ovoid("Leather",at-d*.1f,up,.84f,.34f,leather,Surface.Bark),.05f);
        for(int i=0;i<2;i++){var fold=Bl(f.Add($"Fold {i}",Shape.Torus,at-d*.1f+up*(.07f*(i*2-1)),.42f,.42f,leather*.8f,Surface.Bark,Aim(up)+new Vector3(90,0,0)),.06f);fold.Thickness=.04f;fold.Segments=22;fold.Lavish=i==1;}
        Bl(f.Limb("Nozzle",nose,at+d*1.22f,.24f,brass,Surface.Bronze,kind:Shape.Cone),.06f);
        var collar=Bl(f.Add("Nozzle ring",Shape.Torus,nose,.13f,.13f,brass,Surface.Bronze,Aim(d)+new Vector3(90,0,0)),.07f);collar.Thickness=.035f;collar.Segments=16;
        // The upper board, hinged at the nose, lifts at the handle and is driven down three times.
        var lid=On(f.Hub("Upper board",nose),body);lid.Hinge=side;lid.Turn.Add((0,-30));
        foreach(float p in puff)lid.Turn.AddRange([(p-.09f,-30),(p+.01f,-4),(p+.13f,-30)]);
        lid.Turn.Add((gone,-14));
        Piece Ub(Piece p,float from)=>HcSpan(On(p,lid),from,gone+.2f,.15f);
        Ub(f.Ovoid("Upper board face",at+up*.17f-d*.08f,up,.9f,.09f,wood,Surface.Plank),.04f);
        Ub(f.Limb("Upper neck",at+up*.17f+d*.3f,nose+up*.08f,.3f,wood,Surface.Plank),.05f);
        Ub(f.Limb("Upper handle",at+up*.17f-d*.48f,at+up*.2f-d*1,.11f,wood,Surface.Plank),.06f);
        for(int i=0;i<5;i++){float a=MathF.PI*(.25f+.375f*i);Ub(f.Ovoid($"Stud {i}",at+up*.22f-d*.08f+(d*MathF.Cos(a)+side*MathF.Sin(a))*.38f,up,.08f,.06f,brass,Surface.Bronze),.07f+.01f*i).Lavish=i%2==1;}
        // The ward: a dome with two hoops and a rib, which the sand wears down.
        float shown=puff[0]-.26f;
        var dome=f.Hub("Ward dome",chest-SZ*.1f);dome.StartAt=shown;
        dome.Sizes.AddRange([(0,.3f),(.16f,1),(puff[0]+.14f-shown,1),(puff[0]+.22f-shown,.9f),(puff[1]+.14f-shown,.9f),(puff[1]+.22f-shown,.76f),(last-shown,.76f),(last+.05f-shown,1.05f),(last+.12f-shown,.2f)]);
        Piece Dm(Piece p)=>HcSpan(On(p,dome),shown,last+.1f,.05f);
        var shell=Dm(f.Ovoid("Dome",chest-SZ*.1f,SZ,1.9f,2.3f,ward,Surface.Plasma,.34f));shell.Blend=Blend.Alpha;shell.UvScroll=new(.1f,.3f);
        for(int i=0;i<2;i++){var hoop=Dm(f.Add($"Dome hoop {i}",Shape.Torus,chest+SZ*(-.3f+.75f*i),.93f-.3f*i,.93f-.3f*i,wpale,Surface.Plain,default,.8f));hoop.Thickness=.03f;hoop.Segments=30;}
        var rib=Dm(f.Add("Dome rib",Shape.Torus,chest-SZ*.1f,.98f,.98f,wpale,Surface.Plain,Aim(cam)+new Vector3(90,0,0),.7f));rib.Thickness=.025f;rib.Segments=30;rib.Lavish=true;
        Brief(f.Light("Ward shown",chest,2.8f,Colors.White.Lerp(ward,.4f),Surface.Starburst,.7f),shown,.2f,.3f);
        // Each stroke: a cone of sand, grit in it, a ring at the nozzle, and flakes blown off the dome downwind.
        var meets=chest-d*.85f;
        for(int i=0;i<3;i++){
            float p=puff[i];
            var jet=f.Limb($"Sand cone {i}",meets,mouth,1+.2f*i,sand,Surface.Plasma,.5f,Shape.Cone);Brief(jet,p,.24f,.4f);jet.UvScroll=new(0,-5);
            Brief(f.Light($"Blown {i}",mouth,1.8f,Colors.White.Lerp(sand,.4f),Surface.Starburst,.85f),p-.01f,.16f,.3f).Lavish=i==1;
            var ring=f.Add($"Nozzle puff {i}",Shape.Torus,mouth,.2f,.2f,pale,Surface.Plain,Aim(d)+new Vector3(90,0,0),.8f);ring.Thickness=.04f;ring.Segments=20;Brief(ring,p,.26f);ring.GrowTo=3.4f;ring.Travel=d*.7f;ring.Lavish=i==1;
            for(int j=0;j<7;j++){
                float size=.1f+.06f*MathF.Abs(MathF.Sin(j*2.1f+i));var to=meets+SpScatter(j+i*3,.5f);
                var grit=f.Ovoid($"Grit {i}/{j}",mouth,SZ,size,size,j%2==0?sand:dust,Surface.Masonry);grit.Path.AddRange([mouth,to,to+d*.5f-SZ*.5f]);grit.PathAt.AddRange([0,.14f,.3f]);HcSpan(grit,p+.012f*j,p+.012f*j+.3f,.06f);grit.Lavish=j%2==1;
            }
            HcWake(f,$"Sand air {i}",u=>mouth.Lerp(meets,u),p,.14f,3,.8f,pale,dust);
            for(int j=0;j<5;j++){
                float a=j*MathF.Tau/5+i;var from=chest+(across*MathF.Cos(a)+SZ*(.3f+.6f*MathF.Abs(MathF.Sin(a))))*.9f;var to=from+d*(1.2f+.3f*(j%2))-SZ*(from.Z-.1f);
                var flake=f.Ovoid($"Flake {i}/{j}",from,cam,.26f-.03f*(j%3),.04f,j%2==0?ward:wpale,Surface.Mint);flake.Path.AddRange([from,from.Lerp(to,.5f)+SZ*.3f,to]);flake.PathAt.AddRange([0,.2f,.44f]);HcSpan(flake,p+.14f+.02f*j,p+.6f+.02f*j,.12f);flake.SwingDegrees=220;flake.Lavish=j%2==1;
            }
        }
        HcBurst(c,HcWorld(m),born+last,5,18);
        Brief(f.Light("Worn away",chest,3.3f,Colors.White.Lerp(ward,.35f),Surface.Starburst,.95f),last+.03f,.26f,.3f);
        var drift=f.Ovoid("Sand drift",foot+d*.5f+SZ*.05f,SZ,1.5f,.3f,sand,Surface.Masonry);HcGrow(drift,last-.2f,.3f,gone+.2f,.25f);
        Brief(f.Floor("Sanded ground",foot+SZ*.1f,2.8f,sand,Surface.Fracture,.7f),last-.1f,.95f,.3f);
        for(int i=0;i<3;i++){var haze=f.Light($"Dust {i}",chest+d*.3f+SpScatter(i,.4f),1.5f,i==1?pale:dust,Surface.Smoke,.5f);Brief(haze,last+.06f*i,.8f,.5f);haze.Travel=d*.6f+SZ*.3f;haze.GrowTo=1.9f;haze.Blend=i==1?Blend.Additive:Blend.Alpha;haze.Lavish=i==2;}
        f.Lasts(last+1.05f);
        return born+puff[0]-.1f;
    }

    // ── Alchemist Slime · Dissolve · melting portcullis ──────────────────────
    // The target's ward drops before it as a portcullis: five spiked iron
    // bars, three cross bars and a beam hung on two chains. Three gobs of acid
    // of unequal size are thrown at it. The cross bars sag, the uprights
    // buckle, and at the third gob the whole grate sinks into a bright pool.
    float F58HcPortcullis(Casting c)
    {
        Color ironc=Rgb(.42f,.44f,.5f),dark=Rgb(.24f,.25f,.3f),acid=Rgb(.6f,.95f,.2f),pale=Rgb(.9f,1,.6f),bright=Rgb(.95f,.95f,.8f),deep=Rgb(.14f,.3f,.06f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.26f,shown=last-.66f,sunk=last+.5f,gone=last+.75f;float[] land=[last-.3f,last-.15f,last];
        c.Beats(formed:born+.3f,act:hit-.56f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var n=(cam*.85f-ahead*.5f).Normalized();var wide=HcAcross(n);var sill=foot+n*.75f;
        HcCharge(f,c,hand,acid,pale,land[0]-fly);
        var pool=f.Floor("Bright pool",sill+SZ*.09f,2.2f,bright,Surface.Wave,.8f);HcGrow(pool,land[0],.3f,gone+.3f,.3f);
        Brief(f.Floor("Acid stain",sill+SZ*.1f,2.8f,acid,Surface.Fracture,.6f),land[0],1.1f,.3f);
        // The grate drops into place, then sinks.
        var gate=f.Hub("Portcullis",sill);gate.StartAt=shown;
        gate.Path.AddRange([sill+SZ*1,sill,sill,sill-SZ*1.7f]);gate.PathAt.AddRange([0,.12f,last+.1f-shown,sunk-shown]);
        gate.Sizes.AddRange([(0,.6f),(.12f,1),(last+.1f-shown,1),(sunk-shown,.8f)]);
        Piece Gt(Piece p,float from=0)=>HcSpan(On(p,gate),shown+from,sunk,.1f);
        Brief(f.Light("Ward shown",sill+SZ*1,2.8f,Colors.White.Lerp(ironc,.5f),Surface.Starburst,.7f),shown+.1f,.2f,.3f);
        Gt(f.Limb("Beam",sill-wide*.85f+SZ*1.95f,sill+wide*.85f+SZ*1.95f,.17f,dark,Surface.Runestone));
        for(int k=-1;k<=1;k+=2)for(int j=0;j<3;j++){var link=Gt(f.Add($"Chain {k}/{j}",Shape.Torus,sill+wide*(k*.6f)+SZ*(2.1f+.16f*j),.08f,.08f,ironc,Surface.Runestone,j%2==0?Aim(n)+new Vector3(90,0,0):Aim(wide)+new Vector3(90,0,0)),.02f);link.Thickness=.025f;link.Segments=12;link.Lavish=j==2;}
        for(int i=0;i<5;i++){
            var x=wide*(.36f*(i-2));var bottom=sill+x+SZ*.3f;var mid=sill+x+SZ*(1+.08f*(i%2));var top=sill+x+SZ*1.95f;
            Gt(f.Limb($"Bar {i}",bottom,mid,.11f,ironc,Surface.Runestone),.02f*i);
            Gt(f.Limb($"Bar spike {i}",bottom,bottom-SZ*.24f,.13f,dark,Surface.Runestone,kind:Shape.Cone),.02f*i);
            // The upper half buckles to one side when the second gob lands.
            var upper=On(f.Hub($"Bar top {i}",mid),gate);upper.Hinge=n;float lean=(i%2*2-1)*(16+5*i);
            upper.Turn.AddRange([(0,0),(land[1]-shown,0),(land[1]+.12f-shown,lean),(last-shown,lean*1.2f),(sunk-shown,lean*2.4f)]);
            HcSpan(On(f.Limb($"Bar upper {i}",mid,top,.11f,i%2==0?ironc:dark,Surface.Runestone),upper),shown+.02f*i,sunk,.1f);
        }
        for(int j=0;j<3;j++){
            // A cross bar hangs from one end and sags when the first gob lands.
            float z=.6f+.5f*j;int end=j%2*2-1;var pivot=sill+wide*(end*.8f)+SZ*z;var free=sill-wide*(end*.8f)+SZ*z;
            var bar=On(f.Hub($"Cross {j}",pivot),gate);bar.Hinge=n;float sag=end*(8+5*j);
            bar.Turn.AddRange([(0,0),(land[0]-shown,0),(land[0]+.12f-shown,sag),(land[1]+.12f-shown,sag*1.8f),(sunk-shown,sag*3)]);
            HcSpan(On(f.Limb($"Cross bar {j}",pivot,free,.09f,dark,Surface.Runestone),bar),shown+.03f*j,sunk,.1f);
            for(int i=0;i<5;i+=2)HcSpan(On(f.Ovoid($"Rivet {j}/{i}",sill+wide*(.36f*(i-2))+SZ*z+n*.06f,n,.13f,.08f,ironc,Surface.Runestone),bar),shown+.04f,sunk,.1f).Lavish=i==2;
        }
        // Three gobs, each with its own arc, splat and run of drips.
        float[] girth=[.34f,.27f,.44f];Vector3[] spot=[sill+wide*.3f+SZ*1.5f,sill-wide*.4f+SZ*.85f,sill+wide*.05f+SZ*1.2f];
        for(int i=0;i<3;i++){
            int lane=i;float start=land[i]-fly;var to=spot[i]+n*.1f;var arc=HcLob(hand,to,.9f+.3f*i);
            var gob=f.Ovoid($"Gob {i}",hand,SZ,girth[i],girth[i]*1.2f,acid,Surface.Mint);for(int q=0;q<=10;q++)gob.Path.Add(arc(q/10f));gob.Duration=fly;HcSpan(gob,start,land[i],.02f);
            gob.Sizes.AddRange([(0,.4f),(.06f,1.1f),(.12f,.9f),(.18f,1.1f),(fly,1)]);if(i==2)gob.Sparks=(pale,36,1.4f,1.1f);
            var sheen=f.Light($"Gob sheen {i}",hand,girth[i]*2.6f,pale,Surface.Corona,.55f);for(int q=0;q<=10;q++)sheen.Path.Add(arc(q/10f));sheen.Duration=fly;HcSpan(sheen,start,land[i],.02f);sheen.Lavish=i!=2;
            var lit=f.Hub($"Gob lamp {i}",hand);lit.StartAt=start;for(int q=0;q<=5;q++){lit.Path.Add(arc(q/5f));lit.PathAt.Add(fly*q/5f);}lit.Duration=fly+.2f;lit.EndAtDuration=true;HcLamp(lit,c,acid,5,3,0,fly+.16f);
            HcWake(f,$"Acid trail {i}",arc,start,fly,4,.8f,pale,deep);
            Brief(f.Light($"Splat {i}",to,i==2?3.3f:2.2f,Colors.White.Lerp(acid,.35f),Surface.Starburst,.95f),land[i]-.02f,.24f,.3f);
            var spread=f.Ovoid($"Splat spread {i}",to,n,girth[i]*2.2f,.08f,acid,Surface.Plasma,.8f);Brief(spread,land[i],.36f,.4f);spread.GrowTo=1.6f;
            for(int j=0;j<5;j++){
                var from=to+wide*(.2f*(j-2));var down=from-SZ*(.7f+.15f*(j%3));
                var drip=f.Ovoid($"Drip {i}/{j}",from,SZ,.1f+.03f*(j%2),.22f,j%2==0?acid:pale,Surface.Plasma,.9f);drip.Path.AddRange([from,down]);Brief(drip,land[i]+.03f*j,.3f);drip.Lavish=j%2==1;
            }
            for(int j=0;j<2;j++){var sizzle=f.Light($"Sizzle {i}/{j}",to+SpScatter(j+i,.2f),1.1f,j==0?pale:deep,Surface.Smoke,.5f);Brief(sizzle,land[i]+.04f*j,.6f,.5f);sizzle.Travel=SZ*.7f;sizzle.GrowTo=1.8f;sizzle.Blend=j==0?Blend.Additive:Blend.Alpha;sizzle.Lavish=true;}
        }
        HcBurst(c,HcWorld(m),born+last,6,20);
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5;var at=sill+new Vector3(.6f*MathF.Cos(a),.6f*MathF.Sin(a),.12f);
            var bubble=f.Ovoid($"Bubble {i}",at,SZ,.2f+.08f*(i%2),.2f+.08f*(i%2),i%2==0?pale:acid,Surface.Plasma,.7f);HcGrow(bubble,last+.1f+.07f*i,.14f,last+.4f+.07f*i,.04f);bubble.Travel=SZ*.25f;bubble.Lavish=i%2==1;
        }
        for(int i=0;i<3;i++){var fume=f.Light($"Acid fume {i}",sill+SZ*.6f+SpScatter(i,.4f),1.5f,i==1?pale:deep,Surface.Smoke,.5f);Brief(fume,last+.1f+.08f*i,.8f,.5f);fume.Travel=SZ*.8f;fume.GrowTo=1.9f;fume.Blend=i==1?Blend.Additive:Blend.Alpha;fume.Lavish=i==2;}
        f.Lasts(last+1.1f);
        return born+land[0]-fly;
    }

    // ── Sun Priest · Sun Bath · sunflower ────────────────────────────────────
    // A great sunflower bends its head over the party from a stalk with two
    // leaves: a dark disc of seeds inside two rows of gold petals, turning.
    // Light wells up in the disc and pours from it in an arc to every ally,
    // the dark specks on them lift off in the pour, and petals drift down.
    float F96HcSunflower(Casting c)
    {
        Color petal=Rgb(1,.78f,.2f),deepgold=Rgb(.8f,.5f,.1f),seed=Rgb(.4f,.26f,.12f),green=Rgb(.3f,.55f,.2f),light=Rgb(1,.97f,.75f),grime=Rgb(.18f,.12f,.2f),dusk=Rgb(.4f,.3f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,brim=last-.36f,done=last+.55f;
        c.Beats(formed:born+.34f,act:hit-.36f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        var hang=SZ*2.9f+cam*.5f;var n=(cam*.62f-SZ*.78f).Normalized();var a1=HcAcross(cam);var a2=n.Cross(a1).Normalized();
        HcCharge(f,c,hand,petal,light,brim);
        // The stalk and leaves do not turn with the head.
        var stem=f.Hub("Stalk",hang);stem.Sizes.AddRange([(0,.1f),(.3f,1),(done,1),(done+.2f,.3f)]);
        Vector3[] bend=[hang-n*.1f,hang-n*.6f+SZ*.14f,hang-n*.95f+SZ*.6f,hang-n*1.05f+SZ*1.2f];
        for(int i=0;i<3;i++)HcSpan(On(f.Limb($"Stalk {i}",bend[i],bend[i+1],.14f-.02f*i,green,Surface.Bark),stem),.02f+.03f*i,done+.2f,.15f);
        for(int k=-1;k<=1;k+=2)HcSpan(On(f.Ovoid($"Leaf {k}",bend[1]+a1*(k*.42f)+SZ*.1f,(n+a1*(k*.3f)).Normalized(),.62f,.06f,green,Surface.Folio),stem),.1f,done+.2f,.15f).Lavish=k>0;
        var head=f.Hub("Sunflower",hang);HcSpin(head,n,.9f);
        head.Sizes.AddRange([(0,.1f),(.3f,1),(brim,1),(brim+.06f,1.1f),(done,1),(done+.2f,.3f)]);
        HcLamp(head,c,light,10,3.4f,brim-.1f,done);
        Piece Hd(Piece p,float from)=>HcSpan(On(p,head),from,done+.2f,.15f);
        Hd(f.Ovoid("Seed disc",hang,n,.95f,.24f,seed,Surface.Carving),.02f);
        var florets=Hd(f.Add("Florets",Shape.Torus,hang+n*.1f,.3f,.3f,deepgold,Surface.Bronze,Aim(n)+new Vector3(90,0,0)),.05f);florets.Thickness=.05f;florets.Segments=24;
        Hd(f.Ovoid("Disc heart",hang+n*.1f,n,.36f,.14f,deepgold,Surface.Bronze),.06f);
        for(int i=0;i<14;i++){
            float a=i*MathF.Tau/14,reach=.44f+.16f*MathF.Abs(MathF.Sin(i*1.7f));var dir=a1*MathF.Cos(a)+a2*MathF.Sin(a);
            Hd(f.Limb($"Petal {i}",hang+dir*.4f,hang+dir*(.42f+reach)-n*.04f,.27f,petal,Surface.Folio,kind:Shape.Cone),.06f+.008f*i);
            float b=a+MathF.Tau/28;var between=a1*MathF.Cos(b)+a2*MathF.Sin(b);
            Hd(f.Limb($"Inner petal {i}",hang+between*.36f+n*.05f,hang+between*(.36f+reach*.7f)+n*.1f,.2f,deepgold,Surface.Folio,kind:Shape.Cone),.1f+.008f*i).Lavish=i%2==1;
        }
        for(int i=0;i<8;i++){float a=i*MathF.Tau/8;var dir=a1*MathF.Cos(a)+a2*MathF.Sin(a);Hd(f.Limb($"Sepal {i}",hang+dir*.3f-n*.12f,hang+dir*.66f-n*.2f,.2f,green,Surface.Folio,kind:Shape.Cone),.04f).Lavish=i%2==1;}
        var welling=Hd(f.Ovoid("Light in the disc",hang+n*.14f,n,.8f,.08f,light,Surface.Plasma,.9f),brim-.24f);welling.Sizes.AddRange([(0,.2f),(.22f,1)]);welling.Sparks=(light,36,1.4f,1.1f);
        Hd(f.Light("Brimming",hang+n*.3f,2.4f,light,Surface.Corona,.55f),brim-.15f);
        Brief(f.Light("Brims",hang+n*.3f,3.6f,Colors.White.Lerp(petal,.3f),Surface.Starburst,.9f),brim-.02f,.3f,.3f);
        for(int i=0;i<4;i++){
            float a=i*1.7f+.3f;var from=hang+(a1*MathF.Cos(a)+a2*MathF.Sin(a))*.9f;var down=from+new Vector3(.5f*MathF.Cos(a),.5f*MathF.Sin(a),0);down.Z=.1f;
            var shed=f.Limb($"Shed petal {i}",from,from+a1*.4f,.2f,i%2==0?petal:deepgold,Surface.Folio,kind:Shape.Cone);
            shed.Path.AddRange([from,from.Lerp(down,.3f)+a1*.4f,from.Lerp(down,.65f)-a1*.4f,down]);shed.PathAt.AddRange([0,.3f,.6f,.9f]);HcSpan(shed,brim+.1f*i,brim+.1f*i+1,.2f);shed.SwingDegrees=160*(i%2*2-1);shed.Lavish=i%2==1;
        }
        var spill=hang+n*.3f;
        foreach(int m in c.Marks){
            int k=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);var crown=HcCrown(c,m);float land=last+.03f*k-.03f*(c.Marks.Length-1);
            var flat=foot-hang;flat.Z=0;var outward=flat.Length()>.3f?flat.Normalized():ahead;
            Vector3 Pour(float u)=>spill.Lerp(crown,u)+outward*(.45f*MathF.Sin(u*MathF.PI))+SZ*(.3f*MathF.Sin(u*MathF.PI*.7f));
            for(int i=0;i<11;i++){
                float bigness=.12f+.1f*MathF.Abs(MathF.Sin(i*2.1f+k)),start=land-.28f+.028f*i;
                var bead=f.Ovoid($"Poured light {m}/{i}",spill,SZ,bigness,bigness*1.5f,i%3==0?petal:light,Surface.Plasma,.95f);
                for(int j=0;j<=8;j++)bead.Path.Add(Pour(j/8f)+SpScatter(i+k,.12f)*(j/8f));
                bead.Duration=.24f;HcSpan(bead,start,start+.24f,.03f);bead.Lavish=i%3==2;
            }
            Brief(f.Streak($"Pour {m}",spill,crown,.5f,light,.45f,Surface.Slipstream),land-.24f,.7f,.5f);
            HcBurst(c,HcWorld(m,1),born+land,3,0);
            Brief(f.Light($"Bathed {m}",crown,2.4f,Colors.White.Lerp(petal,.4f),Surface.Starburst,.9f),land-.02f,.26f,.3f);
            var wash=f.Add($"Light ring {m}",Shape.Torus,crown,.6f,.6f,light,Surface.Mint);wash.Thickness=.06f;wash.Segments=24;Brief(wash,land,.5f);wash.Travel=-SZ*(SpEyes(m)+.1f);
            for(int i=0;i<4;i++){
                var from=chest+SpScatter(i+k,.4f);var to=from+SZ*(.9f+.2f*i)+SpScatter(i,.3f);
                var speck=f.Ovoid($"Speck {m}/{i}",from,SZ,.2f,.24f,grime,Surface.Runestone);speck.Path.AddRange([from,to]);Brief(speck,land+.04f*i,.4f);speck.GrowTo=.3f;speck.Lavish=i%2==1;
                Brief(f.Light($"Gone {m}/{i}",to,.7f,light,Surface.Starburst,.9f),land+.04f*i+.36f,.2f,.3f).Lavish=i%2==1;
            }
            Brief(f.Floor($"Sunlit {m}",foot+SZ*.1f,2.3f,petal,Surface.Sundial,.7f),land,.85f,.3f).SpinDegreesPerSecond=40;
            var clean=f.Light($"Cleansed {m}",foot+SZ*1,1.8f,light,Surface.Corona,.55f);Brief(clean,land+.15f,.6f,.6f);clean.Travel=SZ*.5f;clean.Sparks=(light,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+brim;
    }

    // ── Naga Siren · Pearl Song · sea-glass chimes ───────────────────────────
    // A bar of driftwood hangs over the party on two cords with seven tubes
    // of sea glass under it, each longer than the last, and a shell striker
    // among them. The song runs along the bar: each tube swings and rings in
    // turn and lets a ring of sound down onto an ally. At the last note the
    // dark drops are shaken off them all and fall and splash.
    float F17HcChimes(Casting c)
    {
        Color drift=Rgb(.6f,.52f,.42f),cordc=Rgb(.6f,.56f,.5f),aqua=Rgb(.4f,.9f,.85f),seaglass=Rgb(.55f,.85f,.6f),pearl=Rgb(.95f,.9f,1),shell=Rgb(.95f,.7f,.75f),grime=Rgb(.14f,.12f,.24f),deep=Rgb(.1f,.3f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,first=last-.36f,done=last+.6f;
        c.Beats(formed:born+.34f,act:hit-.36f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        var hang=SZ*3.15f+cam*.45f;
        HcCharge(f,c,hand,aqua,pearl,first);
        var frame=f.Hub("Chimes",hang);frame.Hinge=cam;frame.Turn.AddRange([(0,-5),(first,3),(last,-3),(done,2)]);
        frame.Sizes.AddRange([(0,.1f),(.3f,1),(done,1),(done+.2f,.3f)]);
        HcLamp(frame,c,aqua,9,3,first-.1f,done);
        Piece Fr(Piece p,float from)=>HcSpan(On(p,frame),from,done+.2f,.15f);
        Fr(f.Limb("Driftwood",hang-across*.98f,hang+across*.98f,.14f,drift,Surface.Bark),.02f);
        for(int k=-1;k<=1;k+=2){
            Fr(f.Limb($"Hanging cord {k}",hang+across*(k*.8f),hang+SZ*.5f,.03f,cordc,Surface.Mint),.04f);
            Fr(f.Ovoid($"Bar end {k}",hang+across*(k*.98f),across,.2f,.14f,drift*.8f,Surface.Bark),.03f).Lavish=k>0;
        }
        var eye=Fr(f.Add("Hanging ring",Shape.Torus,hang+SZ*.56f,.08f,.08f,pearl,Surface.Bronze,Aim(cam)+new Vector3(90,0,0)),.05f);eye.Thickness=.025f;eye.Segments=14;
        // The striker: a shell disc on the middle cord, behind the tubes, with a sail of shell under it.
        var clapper=On(f.Hub("Striker",hang-cam*.14f),frame);clapper.Hinge=cam;for(int j=0;j<=9;j++)clapper.Turn.Add((first-.08f+.06f*j,j%2==0?-14:14));
        HcSpan(On(f.Limb("Striker cord",hang-cam*.14f,hang-cam*.14f-SZ*1.3f,.025f,cordc,Surface.Mint),clapper),.08f,done+.2f,.15f);
        HcSpan(On(f.Ovoid("Striker shell",hang-cam*.14f-SZ*.7f,cam,.3f,.07f,shell,Surface.Ivory),clapper),.1f,done+.2f,.15f);
        HcSpan(On(f.Ovoid("Sail",hang-cam*.14f-SZ*1.42f,cam,.34f,.05f,pearl,Surface.Ivory),clapper),.12f,done+.2f,.15f);
        var tubeEnd=new Vector3[7];var rings=new float[7];
        for(int i=0;i<7;i++){
            float x=.27f*(i-3),length=.5f+.1f*i,when=first+.06f*i;rings[i]=when;
            var top=hang+across*x-SZ*.16f;var bottom=top-SZ*length;tubeEnd[i]=bottom;var tint=i%3==0?aqua:i%3==1?seaglass:pearl;
            var tube=On(f.Hub($"Tube {i}",hang+across*x),frame);tube.Hinge=cam;tube.Turn.AddRange([(0,0),(when-.04f,0),(when,11),(when+.1f,-8),(when+.2f,5),(when+.32f,0)]);
            HcSpan(On(f.Limb($"Tube thread {i}",hang+across*x,top,.02f,cordc,Surface.Mint),tube),.06f+.02f*i,done+.2f,.15f).Lavish=i%2==1;
            var glass=HcSpan(On(f.Limb($"Tube glass {i}",top,bottom,.14f,tint,Surface.Plasma,.6f),tube),.08f+.02f*i,done+.2f,.15f);glass.Blend=Blend.Alpha;
            HcSpan(On(f.Limb($"Tube core {i}",top,bottom,.05f,pearl,Surface.Plasma,.8f),tube),when,when+.36f,.2f);
            var cuff=HcSpan(On(f.Add($"Tube cuff {i}",Shape.Torus,top-SZ*.03f,.07f,.07f,pearl,Surface.Bronze),tube),.09f+.02f*i,done+.2f,.15f);cuff.Thickness=.02f;cuff.Segments=12;cuff.Lavish=i%2==0;
            // The note: a flash on the glass and a ring of sound let down to one ally.
            Brief(f.Light($"Rung {i}",bottom+SZ*(length*.5f),1.5f,Colors.White.Lerp(tint,.4f),Surface.Starburst,.9f),when-.01f,.2f,.3f).Lavish=i%2==1;
            int m=c.Marks[i%c.Marks.Length];var crown=HcCrown(c,m);
            var note=f.Add($"Note {i}",Shape.Torus,bottom,.14f,.14f,tint,Surface.Plain,default,.85f);note.Thickness=.035f;note.Segments=20;
            note.Path.AddRange([bottom,bottom.Lerp(crown,.5f)+SpScatter(i,.2f),crown]);note.Duration=.3f;HcSpan(note,when,when+.3f,.05f);note.Sizes.AddRange([(0,.6f),(.3f,3)]);
            Brief(f.Light($"Note lands {i}",crown,1.1f,pearl,Surface.Starburst,.8f),when+.28f,.16f,.3f).Lavish=true;
        }
        Brief(f.Light("Song",hang-SZ*.5f,3.4f,Colors.White.Lerp(aqua,.3f),Surface.Starburst,.85f),first-.02f,.28f,.3f);
        foreach(int m in c.Marks){
            int k=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);var crown=HcCrown(c,m);float land=last+.03f*k-.03f*(c.Marks.Length-1);
            HcBurst(c,HcWorld(m,1),born+land,3,0);
            Brief(f.Light($"Sung clean {m}",crown,2.4f,Colors.White.Lerp(aqua,.4f),Surface.Starburst,.9f),land-.02f,.26f,.3f);
            for(int i=0;i<2;i++){var wash=f.Add($"Sound ring {m}/{i}",Shape.Torus,crown,.5f+.1f*i,.5f+.1f*i,i==0?pearl:aqua,Surface.Mint);wash.Thickness=.045f;wash.Segments=24;Brief(wash,land+.09f*i,.5f);wash.Travel=-SZ*(SpEyes(m)+.1f);wash.Lavish=i==1;}
            // The dark drops: four shaken off sideways, which fall and splash.
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+k;var out_=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var from=chest+out_*.3f;var down=foot+out_*(.8f+.15f*(i%2))+SZ*.08f;
                var drop=f.Ovoid($"Dark drop {m}/{i}",from,SZ,.18f,.26f,grime,Surface.Runestone);drop.Path.AddRange([from,from.Lerp(down,.4f)+SZ*.5f,down]);drop.PathAt.AddRange([0,.14f,.34f]);HcSpan(drop,land+.03f*i,land+.03f*i+.36f,.03f);drop.Lavish=i%2==1;
                Brief(f.Floor($"Splash {m}/{i}",down with{Z=.1f},.7f,grime,Surface.Fracture,.7f),land+.03f*i+.34f,.4f,.4f).Lavish=i%2==1;
            }
            Brief(f.Floor($"Rippled {m}",foot+SZ*.1f,2.3f,aqua,Surface.Wave,.6f),land,.85f,.3f);
            var clean=f.Light($"Cleansed {m}",foot+SZ*1,1.8f,pearl,Surface.Corona,.55f);Brief(clean,land+.15f,.6f,.6f);clean.Travel=SZ*.5f;clean.Sparks=(pearl,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+first;
    }

    // ── Murloc Tidecaller · Salt Wash · sea sponge ───────────────────────────
    // A yellow sea sponge the size of a barrel, lumpy and full of holes,
    // swells over the party, dripping. It is wrung like a cloth: its two
    // halves twist against each other and water runs out of it in a jet to
    // every ally. Crusts of salt fall off them, and the sponge is left small.
    float F6HcSponge(Casting c)
    {
        Color sponge=Rgb(.95f,.75f,.3f),pore=Rgb(.55f,.36f,.1f),water=Rgb(.4f,.8f,.95f),foam=Rgb(.9f,.97f,1),salt=Rgb(.6f,.62f,.64f),deep=Rgb(.08f,.3f,.45f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,wring=last-.3f,done=last+.55f;
        c.Beats(formed:born+.34f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);var over=across.Cross(cam).Normalized();if(over.Z<0)over=-over;
        var hang=SZ*2.9f+cam*.5f;
        HcCharge(f,c,hand,water,foam,wring);
        HcLamp(f.Hub("Sponge lamp",hang),c,water,9,3,wring-.1f,done);
        for(int k=-1;k<=1;k+=2){
            var half=f.Hub($"Sponge half {k}",hang);half.Hinge=across;half.Turn.AddRange([(0,0),(wring,0),(wring+.14f,k*58),(last+.2f,k*64),(done,k*14)]);
            half.Sizes.AddRange([(0,.1f),(.3f,1.1f),(wring,1.2f),(wring+.14f,.95f),(done,.78f),(done+.2f,.3f)]);
            Piece Sp(Piece p,float from)=>HcSpan(On(p,half),from,done+.2f,.15f);
            Sp(f.Ovoid($"Body {k}",hang+across*(k*.3f),across,.82f,.78f,sponge,Surface.Masonry),.02f);
            // Lumps of unequal size, and holes that look at the camera and the sky.
            for(int i=0;i<4;i++){
                float a=i*1.6f+k,size=.34f+.14f*MathF.Abs(MathF.Sin(i*2.3f+k));var out_=cam*MathF.Cos(a)+over*MathF.Sin(a);
                Sp(f.Ovoid($"Lump {k}/{i}",hang+across*(k*(.2f+.14f*i))+out_*.32f,out_,size,size*.8f,sponge,Surface.Masonry),.04f+.01f*i).Lavish=i==3;
            }
            for(int i=0;i<5;i++){
                float a=i*1.1f-.6f+k*.3f,size=.1f+.06f*MathF.Abs(MathF.Sin(i*1.9f+k));var out_=(cam*MathF.Cos(a)+over*MathF.Sin(a)).Normalized();
                Sp(f.Ovoid($"Hole {k}/{i}",hang+across*(k*(.1f+.13f*i))+out_*.4f,out_,size,.05f,pore,Surface.Runestone),.06f+.01f*i).Lavish=i%2==1;
            }
        }
        // Before it is wrung it drips; when it is wrung a sheet of water comes out of the middle and froth with it.
        for(int i=0;i<3;i++){var from=hang+across*(.4f*(i-1))-SZ*.4f;var drip=f.Ovoid($"Drip {i}",from,SZ,.12f,.2f,water,Surface.Plasma,.9f);drip.Path.AddRange([from,from-SZ*1.4f]);Brief(drip,.34f+.09f*i,.28f);drip.Lavish=i==1;}
        var sheet=f.Ovoid("Wrung water",hang-SZ*.3f,cam,1.2f,.1f,water,Surface.Plasma,.6f);Brief(sheet,wring+.06f,.4f,.4f);sheet.GrowTo=1.5f;sheet.Travel=-SZ*.6f;
        Brief(f.Light("Wrung",hang,3.4f,Colors.White.Lerp(water,.3f),Surface.Starburst,.9f),wring+.04f,.3f,.3f);
        for(int i=0;i<7;i++){
            float size=.16f+.1f*MathF.Abs(MathF.Sin(i*2.1f));var from=hang+across*(.2f*(i-3))+cam*.3f;
            var froth=f.Ovoid($"Froth {i}",from,SZ,size,size,foam,Surface.Plasma,.7f);HcGrow(froth,wring+.05f+.03f*i,.1f,wring+.5f+.03f*i,.05f);froth.Travel=-SZ*.3f+across*(.1f*(i-3));froth.Lavish=i%2==1;
        }
        foreach(int m in c.Marks){
            int k=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);var crown=HcCrown(c,m);float land=last+.03f*k-.03f*(c.Marks.Length-1);
            var flat=foot-hang;flat.Z=0;var outward=flat.Length()>.3f?flat.Normalized():ahead;var spout=hang-SZ*.35f;
            Vector3 Pour(float u)=>spout.Lerp(crown,u)+outward*(.4f*MathF.Sin(u*MathF.PI));
            for(int i=0;i<10;i++){
                float bigness=.12f+.1f*MathF.Abs(MathF.Sin(i*2.1f+k)),start=land-.26f+.028f*i;
                var bead=f.Ovoid($"Wash {m}/{i}",spout,SZ,bigness,bigness*1.6f,i%3==0?foam:water,Surface.Plasma,.9f);
                for(int j=0;j<=8;j++)bead.Path.Add(Pour(j/8f)+SpScatter(i+k,.1f)*(j/8f));
                bead.Duration=.22f;HcSpan(bead,start,start+.22f,.03f);bead.Lavish=i%3==2;
            }
            Brief(f.Streak($"Jet {m}",spout,crown,.4f,foam,.45f,Surface.Slipstream),land-.22f,.6f,.5f);
            HcBurst(c,HcWorld(m,1),born+land,3,0);
            Brief(f.Light($"Washed {m}",crown,2.4f,Colors.White.Lerp(water,.4f),Surface.Starburst,.9f),land-.02f,.26f,.3f);
            var wash=f.Add($"Water ring {m}",Shape.Torus,crown,.6f,.6f,water,Surface.Mint);wash.Thickness=.06f;wash.Segments=24;Brief(wash,land,.5f);wash.Travel=-SZ*(SpEyes(m)+.1f);
            // The salt: four crusts that break off and fall.
            for(int i=0;i<4;i++){
                float a=i*MathF.Tau/4+k;var out_=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var from=chest+out_*.34f+SZ*(.2f*(i%2));var down=foot+out_*(.7f+.15f*(i%2))+SZ*.07f;
                var crust=f.Add($"Salt crust {m}/{i}",Shape.BevelBlock,from,.26f-.03f*i,.2f,salt,Surface.Masonry,new(20*i,30*i,0));crust.Path.AddRange([from,from.Lerp(down,.5f)+out_*.2f,down,down]);crust.PathAt.AddRange([0,.14f,.3f,.7f]);HcSpan(crust,land+.04f*i,land+.04f*i+.7f,.2f);crust.SwingDegrees=140;crust.Lavish=i%2==1;
            }
            var wet=f.Floor($"Wet {m}",foot+SZ*.09f,2.3f,deep,Surface.Veil,.55f);wet.Blend=Blend.Alpha;Brief(wet,land,.85f,.4f);
            Brief(f.Floor($"Suds {m}",foot+SZ*.1f,2,foam,Surface.Fracture,.6f),land+.05f,.7f,.4f).Lavish=true;
            var clean=f.Light($"Cleansed {m}",foot+SZ*1,1.8f,foam,Surface.Corona,.55f);Brief(clean,land+.15f,.6f,.6f);clean.Travel=SZ*.5f;clean.Sparks=(foam,30,.9f,1.1f);
        }
        f.Lasts(last+1.05f);
        return born+wring;
    }
}
