using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17. This file: the Cinder Imp's coal, urchin, firecrackers
// and swallowed soul, the Veil Dancer's silk, the Plague Hound's fume cloud and breath of bones, and the Wandering
// Shade's hand with an eye in its palm.
public partial class Valley
{
    static Sculptor[] HandCasts11Table()=>[
        new("kind:64:0","burning coal",(v,c)=>v.F64HcCoal(c),.05f),
        new("shelf:hand:kind:64:1:Nova","obsidian urchin",(v,c)=>v.F64HcUrchin(c),.16f),
        new("kind:64:1:Volley","string of firecrackers",(v,c)=>v.F64HcFirecrackers(c),.1f),
        new("kind:64:2:DrainLife","swallowed fire-soul",(v,c)=>v.F64HcFlameFeed(c),.12f),
        new("kind:66:0","winding silk",(v,c)=>v.F66HcVeil(c),.04f),
        new("kind:67:1:Howl","fume column and cloud cap",(v,c)=>v.F67HcHowl(c),0),
        new("kind:67:1:Plague","breath full of bones",(v,c)=>v.F67HcRotBreath(c),.08f),
        new("kind:68:0","hand with an eye",(v,c)=>v.F68HcEyeHand(c),.06f)];

    // ── Cinder Imp · Spark · burning coal ────────────────────────────────────
    // A lump of black coal, cracked and glowing along the cracks, with four
    // tongues of flame standing off it, is flicked from the imp's claw. It
    // breaks on the target into cinders that bounce away still alight.
    float F64HcCoal(Casting c)
    {
        Color coal=Rgb(.08f,.06f,.06f),crack=Rgb(1,.5f,.1f),flame=Rgb(1,.4f,.1f),hot=Rgb(1,.85f,.4f),ash=Rgb(.3f,.2f,.14f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.26f,go=last-fly;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        var course=HcBend(hand,chest,SZ*.8f);
        HcCharge(f,c,hand,flame,hot,go);
        var lump=HcRide(f,"Coal",course,.05f,go,fly);HcSpin(lump,(SZ+SY*.4f).Normalized(),9);
        lump.Sizes.AddRange([(0,.1f),(.2f,1.1f),(go-.05f,1.2f),(last-.05f,1.45f)]);
        HcLamp(lump,c,flame,6,3.8f,.08f,last-.05f);
        Piece Cl(Piece p,float from=.05f)=>HcSpan(On(p,lump),from,last,.03f);
        // Three faceted lumps knocked together, no two the same size.
        Cl(f.Limb("Lump",hand-SZ*.3f,hand+SZ*.3f,.6f,coal,Surface.Runestone,kind:Shape.FacetedBlade));
        Cl(f.Limb("Second lump",hand+SX*.1f-SY*.22f,hand+SX*.2f+SY*.26f,.44f,coal,Surface.Runestone,kind:Shape.FacetedBlade),.07f);
        Cl(f.Limb("Third lump",hand-SX*.24f-SZ*.1f,hand-SX*.05f+SZ*.2f,.36f,coal*1.6f,Surface.Runestone,kind:Shape.FacetedBlade),.09f);
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4;var dir=new Vector3(MathF.Cos(a),MathF.Sin(a),.3f*MathF.Sin(a*2));
            var seam=Cl(f.Limb($"Crack {i}",hand+dir*.05f,hand+dir*.34f,.07f,crack,Surface.Plasma,.95f),.1f);seam.FlashEvery=.2f+.05f*i;seam.FlashOn=.16f;
            var tongue=Cl(f.Limb($"Flame {i}",hand+dir*.2f,hand+dir*.5f+SZ*(.5f+.14f*(i%2)),.3f,i%2==0?flame:hot,Surface.Plasma,.8f,Shape.Cone),.1f+.02f*i);
            tongue.UvScroll=new(0,3);tongue.FlashEvery=.12f+.02f*i;tongue.FlashOn=.1f;tongue.Lavish=i==3;
            if(i==0)tongue.Sparks=(hot,36,1.7f,1.1f);
        }
        Cl(f.Light("Coal glow",hand,1.8f,flame,Surface.Corona,.6f),.1f);
        HcWake(f,"Coal smoke",course,go,fly,6,.95f,hot,ash);
        HcBurst(c,HcWorld(m),born+last,5,20);
        Brief(f.Light("Coal burst",chest,3.2f,Colors.White.Lerp(flame,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        var ring=f.Add("Heat ring",Shape.Torus,chest,.45f,.45f,hot,Surface.Plain,default,.85f);ring.Thickness=.05f;ring.Segments=28;Brief(ring,last,.34f);ring.GrowTo=3.4f;
        // Cinders: five chips that fall, bounce once and lie glowing.
        for(int i=0;i<5;i++){
            float a=i*MathF.Tau/5+.4f,far=.8f+.25f*(i%3),big=.2f+.06f*(i%3);var first=foot+new Vector3(far*MathF.Cos(a),far*MathF.Sin(a),big*.4f);var rest=foot+new Vector3((far+.5f)*MathF.Cos(a),(far+.5f)*MathF.Sin(a),big*.4f);
            var chip=f.Limb($"Cinder {i}",chest-SZ*(big*.5f),chest+SZ*(big*.5f),big,coal,Surface.Runestone,kind:Shape.FacetedBlade);
            Arc(chip,chest,first,.6f,6);for(int j=1;j<=5;j++){float v=j/5f;chip.Path.Add(first.Lerp(rest,v)+SZ*(.3f*MathF.Sin(v*MathF.PI)));}
            chip.Path.Add(rest);chip.Origin=rest;chip.Duration=.4f;HcSpan(chip,last,last+.8f,.2f);chip.SwingDegrees=400;chip.Lavish=i>=3;
            var emberGlow=f.Light($"Cinder glow {i}",rest+SZ*.05f,.7f,crack,Surface.Corona,.8f);HcSpan(emberGlow,last+.4f,last+.8f,.2f);emberGlow.FlashEvery=.2f;emberGlow.FlashOn=.15f;emberGlow.Lavish=true;
        }
        for(int i=0;i<3;i++){
            var lick=f.Limb($"Catching fire {i}",chest+SpScatter(i,.3f)-SZ*.3f,chest+SpScatter(i,.3f)+SZ*(.6f+.2f*i),.34f,i==1?hot:flame,Surface.Plasma,.7f,Shape.Cone);
            HcGrow(lick,last+.05f*i,.1f,last+.7f,.3f);lick.UvScroll=new(0,3);lick.FlashEvery=.14f;lick.FlashOn=.11f;lick.Lavish=i==2;
        }
        Brief(f.Floor("Scorched",foot+SZ*.1f,2.4f,flame,Surface.Fracture,.8f),last,.85f,.3f);
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Cinder Imp · Nova · obsidian urchin ──────────────────────────────────
    // A ball of black glass spines with fire showing between them is lobbed
    // into the enemy. It splits where it lands: a pillar of flame goes up
    // from the spot, and the spines fly out burning, one into every foe and
    // the rest into the ground.
    float F64HcUrchin(Casting c)
    {
        Color glass=Rgb(.07f,.05f,.08f),edge=Rgb(.4f,.2f,.5f),flame=Rgb(1,.4f,.1f),hot=Rgb(1,.85f,.4f),ash=Rgb(.3f,.18f,.12f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.3f,go=last-.42f,land=go+fly;
        c.Beats(formed:born+.3f,act:hit-.12f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var heart=SZ*.5f;var course=HcLob(hand,heart,1.6f);
        HcCharge(f,c,hand,flame,hot,go);
        var urchin=HcRide(f,"Urchin",course,.04f,go,fly);HcSpin(urchin,(SZ+SX*.5f).Normalized(),10);
        urchin.Sizes.AddRange([(0,.1f),(.22f,1),(land-.04f-.03f,1.2f),(land-.04f,.1f)]);
        HcLamp(urchin,c,flame,7,3.4f,.1f,land-.04f);
        Piece U(Piece p,float from=.04f)=>HcSpan(On(p,urchin),from,land,.02f);
        var core=U(f.Ovoid("Fire inside",hand,SZ,.56f,.56f,flame,Surface.Plasma,.95f));core.Sparks=(hot,36,1.6f,1.1f);
        var dirs=new Vector3[10];
        for(int i=0;i<10;i++){
            float z=1-2*(i+.5f)/10,r=MathF.Sqrt(1-z*z),a=i*2.4f;dirs[i]=new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),z);
            U(f.Limb($"Spine {i}",hand+dirs[i]*.1f,hand+dirs[i]*(.7f+.15f*(i%3)),.26f,i%3==0?edge:glass,Surface.Runestone,kind:Shape.FacetedBlade),.06f+.012f*i);
        }
        HcWake(f,"Urchin wake",course,go,fly,6,1.1f,hot,ash);
        // It breaks.
        HcBurst(c,c.Centre+Vector3.Up*.5f,born+land,8,36);
        Brief(f.Light("Split",heart,4.6f,Colors.White.Lerp(flame,.3f),Surface.Starburst,.95f),land-.02f,.3f,.3f);
        var wave=f.Add("Fire front",Shape.Torus,heart-SZ*.3f,.6f,.6f,hot,Surface.Plain,default,.8f);wave.Thickness=.03f;wave.Segments=40;Brief(wave,land,.45f);wave.GrowTo=(c.Spread+1.6f)/.6f;
        // The pillar: four tongues one inside another, the innermost the tallest and the palest.
        for(int i=0;i<4;i++){
            var pillar=f.Limb($"Pillar {i}",SZ*.05f,SZ*(1.6f+.6f*i),1.5f-.32f*i,i>=2?hot:flame,Surface.Plasma,.75f,Shape.Cone);
            HcGrow(pillar,land+.02f*i,.1f,last+.4f,.25f);pillar.UvScroll=new(0,3);pillar.FlashEvery=.15f+.02f*i;pillar.FlashOn=.13f;pillar.Lavish=i==1;
        }
        HcLamp(f.Hub("Pillar lamp",SZ*1.2f),c,flame,10,3.8f,land,last+.4f);
        Brief(f.Floor("Burnt ground",SZ*.09f,c.Spread*2+2.4f,flame,Surface.Fracture,.65f),land+.04f,1,.3f);
        for(int i=0;i<10;i++){
            bool aimed=i<c.Marks.Length;var flat=new Vector3(dirs[i].X,dirs[i].Y,0);if(flat.Length()<.2f)flat=new Vector3(MathF.Cos(i*2.4f),MathF.Sin(i*2.4f),0);flat=flat.Normalized();
            var to=aimed?HcChest(c,c.Marks[i]):flat*(c.Spread+.5f+.5f*(i%3))+SZ*.3f;var way=(to-heart).Normalized();
            var shard=f.Limb($"Thrown spine {i}",heart-way*.4f,heart+way*.5f,.26f,i%3==0?edge:glass,Surface.Runestone,kind:Shape.FacetedBlade);
            var stuck=to-way*.4f;float over=aimed?last-land:.26f+.03f*(i%3);
            shard.Path.AddRange([heart+way*.4f,stuck,stuck]);shard.PathAt.AddRange([0,over,over+.45f]);HcSpan(shard,land,land+over+.45f,.2f);shard.Lavish=!aimed&&i%2==1;
            var tail=f.Streak($"Spine fire {i}",heart,stuck,.3f,i%2==0?flame:hot,.6f,Surface.Slipstream);Brief(tail,land+.03f,.3f,.5f);tail.Lavish=!aimed;
            var burning=f.Limb($"Spine burning {i}",stuck,stuck+SZ*.6f,.3f,flame,Surface.Plasma,.7f,Shape.Cone);HcGrow(burning,land+over,.08f,land+over+.45f,.2f);burning.UvScroll=new(0,3);burning.Lavish=!aimed;
        }
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);
            HcBurst(c,HcWorld(m),born+last,5,16);
            Brief(f.Light($"Pierced {m}",chest,2.6f,Colors.White.Lerp(flame,.35f),Surface.Starburst,.95f),last-.02f,.24f,.3f);
            for(int i=0;i<2;i++){var smoke=f.Light($"Smoke {m}/{i}",chest+SpScatter(i+n,.35f),1.4f,ash,Surface.Smoke,.5f);Brief(smoke,last+.08f*i,.75f,.5f);smoke.Travel=SZ*.8f;smoke.GrowTo=1.9f;smoke.Blend=Blend.Alpha;smoke.Lavish=i==1;}
            Brief(f.Floor($"Seared {m}",foot+SZ*.11f,2.2f,flame,Surface.Corona,.6f),last,.75f,.4f);
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Cinder Imp · Firecrackers · string of firecrackers ───────────────────
    // A string of six red paper crackers, gold at both ends, is thrown out
    // to hang over the enemy with its fuse fizzing. Three go off, then the
    // other three, each throwing its sparks down on a foe.
    float F64HcFirecrackers(Casting c)
    {
        Color paper=Rgb(.9f,.12f,.1f),cap=Rgb(1,.8f,.3f),cord=Rgb(.4f,.3f,.2f),sparkc=Rgb(1,.85f,.4f),hot=Rgb(1,1,.85f),smoke=Rgb(.4f,.36f,.34f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.26f,go=last-.56f,hang=go+fly;
        c.Beats(formed:born+.3f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);
        var over=SZ*2.2f-ahead*.5f;var course=HcLob(hand,over,.7f);
        HcCharge(f,c,hand,paper,sparkc,go);
        var line=HcRide(f,"String",course,.04f,go,fly);
        line.Hinge=ahead;for(int j=0;j<=10;j++)line.Turn.Add((go-.04f+j*.07f,j%2==0?-10:10));
        line.Sizes.AddRange([(0,.1f),(.22f,1),(hang-.04f,1.5f)]);
        HcLamp(line,c,sparkc,7,2.6f,.1f,last+.2f);
        float half=Math.Min(2.2f,c.Spread*.5f+.6f)/1.5f;
        Vector3 Hang(int i)=>hand+left*(half*(i-2.5f)/2.5f)-SZ*(.2f*(i%2));
        HcSpan(On(f.Limb("Cord",hand-left*(half*1.15f)+SZ*.2f,hand+left*(half*1.15f)+SZ*.2f,.035f,cord,Surface.Bark),line),.04f,last+.3f,.15f);
        var fuse=HcSpan(On(f.Light("Fuse",hand-left*(half*1.15f)+SZ*.2f,.45f,hot,Surface.Starburst,.95f),line),.1f,last,.05f);
        fuse.Path.AddRange([hand-left*(half*1.15f)+SZ*.2f,hand-left*(half*1.15f)+SZ*.2f,hand+left*(half*1.15f)+SZ*.2f]);fuse.PathAt.AddRange([0,hang-.1f,last-.1f]);fuse.Sparks=(sparkc,36,1.4f,1.1f);fuse.FlashEvery=.06f;fuse.FlashOn=.045f;
        for(int i=0;i<6;i++){
            int wave=i%2,k=i/2;int m=c.Marks[(k+wave)%c.Marks.Length];var chest=HcChest(c,m)+SZ*(.15f*(k-1));var foot=HcFoot(c,m);
            float pop=wave==0?last-.22f+.04f*k:last+.04f*k;
            var at=Hang(i);
            // Each cracker: a tube, two gold ends and a twist of fuse to the cord.
            HcSpan(On(f.Limb($"Tube {i}",at-SZ*.28f,at+SZ*.22f,.2f,paper,Surface.Folio),line),.06f+.02f*i,pop,.02f);
            for(int e=-1;e<=1;e+=2)HcSpan(On(f.Ovoid($"End {i}/{e}",at+SZ*(e*.25f-.03f),SZ,.22f,.08f,cap,Surface.Bronze),line),.07f+.02f*i,pop,.02f).Lavish=e>0;
            HcSpan(On(f.Limb($"Twist {i}",at+SZ*.22f,at+SZ*(.4f+.2f*(i%2)),.03f,cord,Surface.Bark),line),.07f+.02f*i,pop,.02f).Lavish=true;
            // Where it hangs once thrown, for the pop.
            var where=over+(at-hand)*1.5f;
            if(wave==1||k==0)HcBurst(c,c.Centre+new Vector3(where.X,where.Z,-where.Y),born+pop-.06f,3,10);
            Brief(f.Light($"Pop {i}",where,2.4f,Colors.White.Lerp(sparkc,.3f),Surface.Starburst,.95f),pop-.08f,.2f,.3f);
            var bang=f.Add($"Bang {i}",Shape.Torus,where,.25f,.25f,hot,Surface.Plain,default,.85f);bang.Thickness=.05f;bang.Segments=20;bang.Facing=Facing.FaceCamera;Brief(bang,pop-.07f,.26f);bang.GrowTo=4;bang.Lavish=wave==0;
            for(int j=0;j<2;j++){
                var scrap=f.Ovoid($"Paper {i}/{j}",where,(SZ+SX*.5f).Normalized(),.16f,.03f,paper,Surface.Folio);Arc(scrap,where,foot+SpScatter(i+j*3,1.2f)+SZ*.06f,.3f,7);Brief(scrap,pop-.06f,.7f);scrap.SwingDegrees=400;scrap.Lavish=j==1;
            }
            // The sparks it throws down: four of unequal size on their own lines.
            for(int j=0;j<4;j++){
                float big=.14f+.08f*(j%3);var spark=f.Ovoid($"Spark {i}/{j}",where,SZ,big,big,j%2==0?sparkc:hot,Surface.Plasma,.95f);
                spark.Path.AddRange([where,where.Lerp(chest,.5f)+SpScatter(j+i,.4f),chest+SpScatter(j,.2f)]);spark.Duration=.07f+.01f*j;HcSpan(spark,pop-.07f,pop+.01f*j,.02f);spark.Lavish=j>=2;
            }
            var streak=f.Streak($"Spark line {i}",where,chest,.26f,sparkc,.6f,Surface.Slipstream);Brief(streak,pop-.06f,.24f,.5f);streak.Lavish=wave==0;
            var puff=f.Light($"Powder smoke {i}",where,1.2f,smoke,Surface.Smoke,.5f);Brief(puff,pop-.05f,.7f,.5f);puff.Travel=SZ*.5f;puff.GrowTo=2;puff.Blend=Blend.Alpha;puff.Lavish=wave==0;
            Brief(f.Light($"Stung {i}",chest,2,Colors.White.Lerp(paper,.3f),Surface.Starburst,.9f),pop-.02f,.2f,.3f);
            if(wave==1||k==0)HcBurst(c,HcWorld(m),born+pop,3,wave==1?12:6);
        }
        HcWake(f,"Thrown string",course,go,fly,5,.9f,sparkc,smoke);
        foreach(int m in c.Marks)Brief(f.Floor($"Powder burn {m}",HcFoot(c,m)+SZ*.1f,2.3f,paper,Surface.Fracture,.75f),last,.85f,.3f);
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Cinder Imp · Flame Feed · swallowed fire-soul ────────────────────────
    // The imp crooks a claw and the target's soul is pulled out of it as a
    // small figure of fire, flame inside flame with two dark eyes, a mouth
    // and a pair of arms. It is dragged across in loops, wailing, and goes
    // down the imp's throat, and the imp belches a ring of smoke.
    float F64HcFlameFeed(Casting c)
    {
        Color flame=Rgb(1,.35f,.1f),orange=Rgb(1,.6f,.15f),yolk=Rgb(1,.9f,.45f),dark=Rgb(.1f,.03f,.02f),smoke=Rgb(.3f,.26f,.24f),ash=Rgb(.3f,.16f,.1f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),last=hit-born,beckon=last-.4f,drag=.6f,home=last+.15f+drag,gone=home+.1f;
        c.Beats(formed:born+.4f,act:hit-.4f,settle:hit+.15f,end:hit+1.2f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);var mouth=SpMouth(c);
        HcCharge(f,c,hand,flame,yolk,beckon);
        // The beckoning: a hooked line of heat from the claw to the foe.
        for(int i=0;i<3;i++){var hook=f.Streak($"Beckon {i}",hand,chest+SpScatter(i,.2f),.16f,i==1?yolk:orange,.6f,Surface.Slipstream);Brief(hook,beckon+.07f*i,last-beckon+.2f,.5f);hook.Lavish=i!=1;}
        HcBurst(c,HcWorld(m),born+last,6,16);
        Brief(f.Light("Torn out",chest,3.2f,Colors.White.Lerp(flame,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        Brief(f.Streak("Left behind",chest-SZ*.4f,chest+SZ*1.5f,.7f,orange,.45f),last,.5f,.6f);
        var cold=f.Floor("Gone cold",foot+SZ*.1f,2.5f,ash,Surface.Fracture,.8f);cold.Blend=Blend.Alpha;Brief(cold,last,1,.3f);
        // The road it is dragged along: out of the foe, two loops, into the mouth.
        var outAt=chest+SZ*.5f-ahead*.5f;
        Vector3 Road(float u)=>outAt.Lerp(mouth,u)+(SZ*MathF.Sin(u*MathF.Tau*2)+cam*MathF.Cos(u*MathF.Tau*2))*(.7f*MathF.Sin(u*MathF.PI))+SZ*(.6f*MathF.Sin(u*MathF.PI));
        Vector3 Where(float t)=>t<.15f?chest.Lerp(outAt,t/.15f):Road(Math.Min(1,(t-.15f)/drag));
        var soul=HcTour(f,"Fire-soul",Where,last,gone);
        soul.Sizes.AddRange([(0,.3f),(.12f,1.4f),(.15f+drag*.7f,1.2f),(.15f+drag,.5f),(gone-last,.1f)]);
        HcLamp(soul,c,flame,6,3.6f,.02f,gone-last);
        Piece Sl(Piece p)=>HcSpan(On(p,soul),last,gone,.06f);
        var outer=Sl(f.Limb("Outer flame",chest-SZ*.45f,chest+SZ*.8f,.8f,flame,Surface.Plasma,.75f,Shape.Cone));outer.UvScroll=new(0,3);outer.Sparks=(yolk,36,1.6f,1.1f);
        Sl(f.Limb("Middle flame",chest-SZ*.4f,chest+SZ*.55f,.6f,orange,Surface.Plasma,.85f,Shape.Cone)).UvScroll=new(0,3);
        Sl(f.Limb("Heart flame",chest-SZ*.35f,chest+SZ*.3f,.4f,yolk,Surface.Plasma,.95f,Shape.Cone));
        Sl(f.Ovoid("Belly",chest-SZ*.3f,SZ,.7f,.5f,orange,Surface.Plasma,.85f));
        for(int k=-1;k<=1;k+=2){
            Sl(f.Ovoid($"Eye {k}",chest+across*(k*.14f)+cam*.3f-SZ*.05f,cam,.1f,.06f,dark,Surface.Runestone));
            var arm=On(f.Hub($"Arm {k}",chest+across*(k*.26f)-SZ*.15f),soul);arm.StartAt=last;arm.Hinge=cam;
            for(int j=0;j<=10;j++)arm.Turn.Add((j*.08f,k*(j%2==0?-30:30)));
            HcSpan(On(f.Limb($"Arm flame {k}",chest+across*(k*.26f)-SZ*.15f,chest+across*(k*.7f)+SZ*.25f,.2f,flame,Surface.Plasma,.8f,Shape.Cone),arm),last,gone,.06f);
        }
        Sl(f.Ovoid("Wail",chest+cam*.3f-SZ*.24f,cam,.16f,.06f,dark,Surface.Runestone));
        HcWake(f,"Dragged fire",u=>Where(.15f+u*drag),last+.15f,drag,8,.9f,yolk,ash);
        // Swallowed, and the belch.
        Brief(f.Light("Gulp",mouth,2.6f,Colors.White.Lerp(flame,.4f),Surface.Starburst,.9f),home-.02f,.26f,.3f);
        var burp=f.Add("Belch",Shape.Torus,mouth+ahead*.2f,.2f,.2f,smoke,Surface.Mint,Aim(ahead+SZ*.4f)+new Vector3(90,0,0));burp.Thickness=.07f;burp.Segments=22;Brief(burp,home+.08f,.55f);burp.GrowTo=3.4f;burp.Travel=ahead*1+SZ*.6f;
        for(int i=0;i<2;i++){var puff=f.Light($"Belch smoke {i}",mouth+ahead*.2f,.9f,smoke,Surface.Smoke,.5f);Brief(puff,home+.1f+.06f*i,.6f,.5f);puff.Travel=ahead*.6f+SZ*(.5f+.3f*i);puff.GrowTo=2;puff.Blend=Blend.Alpha;puff.Lavish=i==1;}
        var fed=f.Light("Fed",W(c.Source-c.Centre)+SZ*1,2,flame,Surface.Corona,.55f);Brief(fed,home,.6f,.6f);fed.Travel=SZ*.6f;fed.Sparks=(yolk,30,.9f,1.1f);
        f.Lasts(last+1.3f);
        return born+beckon;
    }

    // ── Veil Dancer · Hex · winding silk ─────────────────────────────────────
    // A length of violet silk is cast from the dancer's hand, rippling as it
    // goes. It winds twice round the target's head and draws tight, and two
    // turning spirals open on it where the eyes would be.
    float F66HcVeil(Casting c)
    {
        Color silk=Rgb(.7f,.35f,1),sheen=Rgb(.92f,.75f,1),hem=Rgb(1,.8f,.4f),deep=Rgb(.2f,.08f,.34f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.3f,go=last-fly,held=last+.6f;
        c.Beats(formed:born+.26f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);var across=HcAcross(cam);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);var head=foot+SZ*SpEyes(m);
        HcCharge(f,c,hand,silk,sheen,go);
        // The road of the silk: a rippling line to the head, then two turns round it.
        float wind=.3f;
        Vector3 Road(float s)=>s<1?hand.Lerp(head-ahead*.5f,s)+SZ*(.35f*MathF.Sin(s*MathF.Tau*2)+.5f*MathF.Sin(s*MathF.PI))+left*(.25f*MathF.Sin(s*MathF.Tau*1.5f)):
            head+new Vector3(.5f*MathF.Cos(MathF.PI+(s-1)*MathF.Tau*2),.5f*MathF.Sin(MathF.PI+(s-1)*MathF.Tau*2),.12f-.3f*(s-1));
        // Twenty-four panes head to tail, each overlapping the one before, so the length is one band and not a
        // row of stepping stones (quality rule 19).
        const int n=24;
        for(int i=0;i<n;i++){
            float lag=.011f*i,start=go+lag;
            var pane=f.Ovoid($"Silk {i}",hand,SZ,.5f-.008f*i,.035f,i%6==5?sheen:silk,Surface.Folio);
            for(int j=0;j<=16;j++){float t=j/16f;float s=t*(1+(1-i/(float)n)*.95f);pane.Path.Add(Road(Math.Min(s,1.95f)));}
            pane.Duration=fly+wind*(1-i/(float)n);HcSpan(pane,start,held,.2f);
            pane.Animate=(p,t)=>{var size=p.Node.Scale;p.Node.Basis=new Basis(SX,.5f*MathF.Sin(t*14))*p.Node.Basis.Orthonormalized();p.Node.Scale=size;};
            pane.Lavish=i%3==1;
        }
        var edgeLight=f.Light("Silk hem",hand,.6f,hem,Surface.Spark,.95f);for(int j=0;j<=16;j++)edgeLight.Path.Add(Road(j/16f*1.95f));edgeLight.Duration=fly+wind;HcSpan(edgeLight,go,go+fly+wind,.05f);edgeLight.Sparks=(sheen,36,1.4f,1.1f);
        var lead=f.Hub("Silk lamp",hand);lead.StartAt=go;for(int j=0;j<=10;j++){lead.Path.Add(Road(j/10f));lead.PathAt.Add(fly*j/10f);}HcLamp(lead,c,silk,5,3,0,held-go);
        HcWake(f,"Perfume",u=>Road(u),go,fly,6,.8f,sheen,deep);
        HcBurst(c,HcWorld(m,1),born+last,4,12);
        Brief(f.Light("Drawn tight",head,2.8f,Colors.White.Lerp(silk,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        // The spirals: three rings one inside another for each eye, turning opposite ways.
        for(int k=-1;k<=1;k+=2)for(int i=0;i<3;i++){
            var spiral=f.Add($"Spiral {k}/{i}",Shape.Torus,head+cam*.52f+across*(k*.2f)+SZ*.05f,.06f+.06f*i,.06f+.06f*i,i==1?hem:sheen,Surface.Plain,Aim(cam)+new Vector3(90+10*i,0,0),.9f);
            spiral.Thickness=.02f;spiral.Segments=16;spiral.SpinDegreesPerSecond=k*(500-120*i);HcGrow(spiral,last+.04f+.04f*i,.08f,held,.2f);spiral.Lavish=i==2;
        }
        for(int i=0;i<3;i++){var daze=f.Light($"Daze {i}",head+SpScatter(i,.3f)+SZ*.3f,1.2f,i==1?sheen:silk,Surface.Smoke,.5f);Brief(daze,last+.06f*i,.75f,.5f);daze.Travel=SZ*.6f;daze.GrowTo=1.8f;daze.Lavish=i==2;}
        Brief(f.Floor("Entranced",foot+SZ*.1f,2.4f,silk,Surface.Iris,.8f),last,.85f,.3f).SpinDegreesPerSecond=-120;
        f.Lasts(last+.95f);
        return born+go;
    }

    // ── Plague Hound · Howl · fume column and cloud cap ──────────────────────
    // The hound's howl goes up as a twisting column of green fume and
    // spreads at the top into a flat cap of cloud over the party. The cap
    // turns, and lets a hoop of fume down over every ally.
    float F67HcHowl(Casting c)
    {
        Color fumec=Rgb(.45f,.85f,.25f),pale=Rgb(.8f,1,.5f),dark=Rgb(.18f,.32f,.1f),murk=Rgb(.1f,.2f,.06f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,rise=last-.55f,spread=last-.3f,done=last+.55f;
        c.Beats(formed:born+.34f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var mouth=SpMouth(c);var self=W(c.Source-c.Centre);
        var top=new Vector3(0,0,3.1f);var foot0=mouth+SZ*.2f;
        HcLamp(f.Hub("Howl lamp",mouth),c,fumec,5.5f,2.6f,rise,last);
        HcLamp(f.Hub("Cloud lamp",top),c,pale,11,3,spread,done);
        // The column: five hoops that climb from the muzzle, wider as they go, on a leaning stem.
        Vector3 Stem(float u)=>foot0.Lerp(top,u)+(SX*MathF.Cos(u*7)+SY*MathF.Sin(u*7))*(.25f*MathF.Sin(u*MathF.PI));
        var stem=f.Limb("Stem",top,foot0,1.1f,fumec,Surface.Plasma,.45f,Shape.Cone);stem.UvScroll=new(1.5f,-2);stem.Blend=Blend.Alpha;HcGrow(stem,rise,.2f,done,.3f);
        for(int i=0;i<5;i++){
            float u=(i+1)/6f;var hoop=f.Add($"Column hoop {i}",Shape.Torus,Stem(u),.2f+.12f*i,.2f+.12f*i,i%2==0?fumec:pale,Surface.Mint,new(12*(i%2*2-1),8,0));
            hoop.Thickness=.05f;hoop.Segments=22;hoop.SpinDegreesPerSecond=i%2==0?300:-240;hoop.Path.AddRange([foot0,Stem(u)]);hoop.Duration=.16f+.04f*i;HcSpan(hoop,rise+.03f*i,done,.3f);hoop.Lavish=i%2==1;
        }
        for(int i=0;i<3;i++){
            var bay=f.Add($"Bay {i}",Shape.Torus,mouth,.25f,.25f,pale,Surface.Plain,Aim(SZ+ahead*.3f)+new Vector3(90,0,0),.8f);bay.Thickness=.04f;bay.Segments=24;Brief(bay,rise+.14f*i,.35f);bay.GrowTo=3.5f;bay.Travel=SZ*1.2f;bay.Lavish=i!=0;
        }
        // The cap: one deck of cloud. A dark flat base, a paler body on it, ten heaps of unequal size crowded
        // over the top so that they run into one another, and a rolled rim. (Nine heaps set round a circle read
        // as a ring of balls, and at three units across they filled the frame: quality rules 19 and 21.)
        var cap=f.Hub("Cloud cap",top);cap.StartAt=spread;HcSpin(cap,SZ,1.2f);
        float radius=Math.Min(1.15f,c.Spread*.35f+.4f);
        cap.Sizes.AddRange([(0,.15f),(.25f,1),(done-spread,1.05f),(done-spread+.2f,.4f)]);
        Piece Cp(Piece p,float from)=>HcSpan(On(p,cap),spread+from,done+.2f,.25f);
        // One colour all through, so that the heaps are swellings of one cloud and not things laid on a dish
        // (flat heaps of a second colour on a dark base read as biscuits on a plate). Six big ones round the
        // body, four smaller piled on top of them, and only the underside dark.
        Cp(f.Ovoid("Cap shade",top-SZ*.2f,SZ,radius*1.7f,.3f,dark,Surface.Mint),0);
        Cp(f.Ovoid("Cap body",top+SZ*.02f,SZ,radius*2,.8f,fumec,Surface.Ivory),.02f);
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6+.3f*MathF.Sin(i*2.3f),big=.85f+.25f*MathF.Abs(MathF.Sin(i*1.7f));
            Cp(f.Ovoid($"Cap swell {i}",top+new Vector3(radius*.62f*MathF.Cos(a),radius*.62f*MathF.Sin(a),.12f+.08f*MathF.Cos(i*2.9f)),SZ,big,big*.8f,fumec,Surface.Ivory),.02f*i).Lavish=i%3==2;
        }
        for(int i=0;i<4;i++){
            float a=i*MathF.Tau/4+.9f,big=.6f+.2f*MathF.Abs(MathF.Sin(i*2.1f));
            Cp(f.Ovoid($"Cap crown {i}",top+new Vector3(radius*.3f*MathF.Cos(a),radius*.3f*MathF.Sin(a),.5f+.1f*(i%2)),SZ,big,big*.85f,i==0?pale:fumec,Surface.Ivory),.1f+.02f*i).Lavish=i==3;
        }
        var under=Cp(f.Light("Cap underglow",top-SZ*.35f,radius*2.6f,pale,Surface.Corona,.4f),.05f);under.Sparks=(pale,36,1.1f,1.1f);
        Brief(f.Light("Spread",top,4.5f,Colors.White.Lerp(fumec,.4f),Surface.Starburst,.8f),spread,.3f,.3f);
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var foot=HcFoot(c,m);var chest=HcChest(c,m);float land=last+.03f*n,tall=SpEyes(m)+.4f;
            // The hoop that comes down, and what it leaves round the ally.
            for(int i=0;i<2;i++){
                var down=f.Add($"Let down {m}/{i}",Shape.Torus,foot+SZ*3f,.85f-.1f*i,.85f-.1f*i,i==0?fumec:pale,Surface.Mint);down.Thickness=.06f;down.Segments=26;
                down.Path.AddRange([foot+SZ*3f,foot+SZ*(tall*(.7f-.4f*i)),foot+SZ*(tall*(.7f-.4f*i))]);down.PathAt.AddRange([0,.22f,.75f]);down.SpinDegreesPerSecond=200;HcSpan(down,land-.22f+.06f*i,land+.6f,.2f);down.Lavish=i==1;
            }
            Brief(f.Streak($"Fume fall {m}",foot+SZ*3.4f,foot+SZ*.2f,.9f,fumec,.45f),land-.2f,.7f,.6f);
            HcBurst(c,HcWorld(m),born+land,3,0);
            Brief(f.Light($"Breathed in {m}",chest,2.2f,Colors.White.Lerp(fumec,.4f),Surface.Starburst,.85f),land-.02f,.24f,.3f);
            for(int i=0;i<3;i++){var cling=f.Light($"Clinging {m}/{i}",chest+SpScatter(i+n,.4f),1.2f,i==1?pale:fumec,Surface.Smoke,.5f);Brief(cling,land+.05f*i,.7f,.5f);cling.Travel=SZ*.4f;cling.GrowTo=1.7f;cling.Lavish=i==2;}
            var frenzy=f.Light($"Maddened {m}",foot+SZ*1,1.8f,fumec,Surface.Corona,.55f);Brief(frenzy,land+.12f,.6f,.6f);frenzy.Travel=SZ*.6f;frenzy.Sparks=(pale,30,.9f,1.1f);
            Brief(f.Floor($"Fume ground {m}",foot+SZ*.1f,2.2f,fumec,Surface.Accretion,.7f),land,.8f,.3f).SpinDegreesPerSecond=70;
        }
        f.Lasts(last+1.05f);
        return born+rise;
    }

    // ── Plague Hound · Rot Breath · breath full of bones ─────────────────────
    // The hound breathes out a low tongue of green mist that creeps over
    // the ground to the enemy, with old gnawed bones turning over in it.
    // It washes round every foe, leaves the bones at their feet and the
    // grass dead behind it.
    float F67HcRotBreath(Casting c)
    {
        Color mist=Rgb(.45f,.8f,.25f),pale=Rgb(.8f,1,.5f),bone=Rgb(.62f,.6f,.5f),old=Rgb(.42f,.4f,.3f),dead=Rgb(.2f,.18f,.08f),murk=Rgb(.14f,.26f,.08f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,go=last-.5f,creep=.44f,done=last+.3f;
        c.Beats(formed:born+.3f,act:hit-.5f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var mouth=SpMouth(c);var self=W(c.Source-c.Centre);
        var start=self+ahead*1+SZ*.4f;var end=ahead*(c.Spread+.6f)+SZ*.4f;
        Vector3 Creep(float u)=>start.Lerp(end,u)+left*(.5f*MathF.Sin(u*MathF.PI*2));
        HcCharge(f,c,hand,mist,pale,go);
        HcLamp(f.Hub("Throat",mouth),c,mist,5,2.4f,go-.05f,last);
        var jet=f.Limb("Breath",start+SZ*.2f,mouth,1.1f,mist,Surface.Plasma,.5f,Shape.Cone);jet.UvScroll=new(0,-2.5f);jet.Blend=Blend.Alpha;HcGrow(jet,go-.04f,.12f,last+.05f,.25f);
        // The tongue of mist: a low bank that lengthens as it creeps, in heaps of unequal size.
        var bank=HcRide(f,"Mist",Creep,go,go,creep);
        bank.Sizes.AddRange([(0,.3f),(.1f,.9f),(creep,1.6f),(done-go,1.8f),(done-go+.25f,.8f)]);
        HcLamp(bank,c,mist,7,2.8f,.03f,done-go);
        (float x,float y,float z,float w)[] heaps=[(0,0,0,1.5f),(-.9f,.5f,-.05f,1.1f),(-.8f,-.6f,-.05f,1.2f),(.7f,.3f,.05f,1),(.6f,-.5f,0,.9f),(-1.7f,0,-.1f,.8f)];
        for(int i=0;i<heaps.Length;i++){
            var (x,y,z,w)=heaps[i];
            var heap=HcSpan(On(f.Ovoid($"Mist heap {i}",start+ahead*x+left*y+SZ*z,SZ,w,w*.5f,i%2==0?mist:murk,Surface.Plasma,.55f),bank),go+.01f*i,done+.25f,.25f);heap.Blend=Blend.Alpha;heap.UvScroll=new(.4f,.1f);heap.Lavish=i==5;
        }
        // Bones: a shaft with a knuckle at each end, five of them, each of its own length, turning end over end.
        for(int b=0;b<5;b++){
            int lane=b;float lag=.04f*b,length=.5f+.14f*(b%3),over=creep*(.8f+.05f*b);
            int mark=c.Marks[b%c.Marks.Length];var rest=HcFoot(c,mark)+SpScatter(b,.75f)-ahead*.4f+SZ*.1f;
            Vector3 Where(float t)=>t<over?Creep(Math.Min(1,t/creep)).Lerp(rest,MathF.Pow(Math.Min(1,t/over),3))+left*(.5f*(lane-2)*(1-t/over))+SZ*(.3f*MathF.Abs(MathF.Sin(t*14+lane))):rest;
            var gnawed=HcTour(f,$"Bone {b}",Where,go+lag,last+.75f);
            gnawed.Animate=(p,t)=>{var size=p.Node.Scale;p.Node.Basis=new Basis(left,Math.Min(t,over)*(9+lane))*new Basis(SZ,lane*1.1f);p.Node.Scale=size;};
            var o=Where(0);
            HcSpan(On(f.Limb($"Bone shaft {b}",o-ahead*(length*.5f),o+ahead*(length*.5f),.1f,b%2==0?bone:old,Surface.Ivory),gnawed),go+lag,last+.75f,.2f);
            for(int e=-1;e<=1;e+=2)for(int k=-1;k<=1;k+=2)HcSpan(On(f.Ovoid($"Knuckle {b}/{e}/{k}",o+ahead*(e*length*.5f)+left*(k*.06f),SZ,.15f,.15f,b%2==0?bone:old,Surface.Ivory),gnawed),go+lag,last+.75f,.2f).Lavish=k>0;
        }
        HcWake(f,"Reek",Creep,go,creep,7,1.3f,pale,murk);
        for(int i=0;i<5;i++){
            float u=(i+.5f)/5;var at=Creep(u);at.Z=.09f;
            var patch=f.Floor($"Dead grass {i}",at,2.2f,dead,Surface.Fracture,.75f);patch.Blend=Blend.Alpha;Brief(patch,go+creep*u,.9f,.5f);patch.Lavish=i%2==1;
        }
        foreach(int m in c.Marks){
            int n=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);
            HcBurst(c,HcWorld(m),born+last,4,12);
            Brief(f.Light($"Washed over {m}",chest,2.4f,Colors.White.Lerp(mist,.4f),Surface.Starburst,.9f),last-.02f,.24f,.3f);
            for(int i=0;i<3;i++){var climb=f.Light($"Climbing reek {m}/{i}",foot+SpScatter(i+n,.4f)+SZ*.3f,1.3f,i==1?pale:mist,Surface.Smoke,.5f);Brief(climb,last+.05f*i,.8f,.5f);climb.Travel=SZ*.9f;climb.GrowTo=1.8f;climb.Lavish=i==2;}
            // Three flies about its head.
            for(int i=0;i<3;i++){
                var fly=f.Ovoid($"Fly {m}/{i}",chest,SZ,.07f,.09f,dead,Surface.Runestone);var head=foot+SZ*(SpEyes(m)+.1f);
                for(int j=0;j<=12;j++){float b=j*.9f+i*2.1f;fly.Path.Add(head+new Vector3(.45f*MathF.Cos(b),.45f*MathF.Sin(b),.15f*MathF.Sin(b*2+i)));}
                Brief(fly,last+.1f+.05f*i,.7f);fly.Lavish=i!=0;
            }
            Brief(f.Floor($"Rotted {m}",foot+SZ*.1f,2.3f,mist,Surface.Fracture,.7f),last,.85f,.3f);
        }
        f.Lasts(last+1.05f);
        return born+go;
    }

    // ── Wandering Shade · Hex · hand with an eye ─────────────────────────────
    // A black hand with long thin fingers flies palm first at the target,
    // and a purple eye opens in the middle of its palm as it comes. It
    // lays itself on the foe, the fingers close, and the eye is left
    // burning there after the hand has gone.
    float F68HcEyeHand(Casting c)
    {
        Color shade=Rgb(.05f,.04f,.07f),joint=Rgb(.18f,.12f,.24f),eyec=Rgb(.75f,.35f,1),pale=Rgb(.95f,.82f,1),slit=Rgb(.03f,.01f,.05f),murk=Rgb(.14f,.06f,.22f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.66f),last=hit-born,fly=.26f,go=last-fly,held=last+.4f,s0=.05f;
        c.Beats(formed:born+.3f,act:hit-fly,settle:hit+.1f,end:hit+.9f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int m=c.Marks[0];var chest=HcChest(c,m);var foot=HcFoot(c,m);
        // The palm looks half at the foe and half at the camera, so that the eye in it can be seen.
        var palm=(ahead*.65f+cam*.76f).Normalized();var wide=HcAcross(palm);var up=palm.Cross(wide).Normalized();if(up.Z<0)up=-up;
        var laid=chest-palm*.5f;
        var course=HcBend(hand,laid,SZ*.6f);
        HcCharge(f,c,hand,eyec,pale,go);
        Vector3 Where(float t)=>t<go-s0?hand:t<last-s0?course((t-(go-s0))/fly):laid;
        var reach=HcTour(f,"Hand",Where,s0,held);
        reach.Sizes.AddRange([(0,.1f),(.2f,1.1f),(last-s0,1.5f),(held-s0-.12f,1.5f),(held-s0,.3f)]);
        HcLamp(reach,c,eyec,5.5f,3.2f,.08f,held-s0);
        Piece Hd(Piece p,float from=.05f)=>HcSpan(On(p,reach),from,held,.12f);
        Hd(f.Ovoid("Palm",hand,palm,.7f,.2f,shade,Surface.Runestone));
        Hd(f.Limb("Wrist",hand-up*.3f,hand-up*.9f-palm*.3f,.26f,shade,Surface.Runestone,kind:Shape.Cone),.07f);
        // Four fingers and a thumb in two lengths each, long and thin, that close at the touch.
        for(int i=0;i<5;i++){
            bool thumb=i==4;var spread=thumb?wide*-.5f+up*.05f:wide*((i-1.5f)*.2f)+up*.3f;var along=thumb?(wide*-.8f+up*.5f).Normalized():(up+wide*((i-1.5f)*.18f)).Normalized();
            var knuckle=hand+spread;
            var finger=On(f.Hub($"Finger {i}",knuckle),reach);finger.Hinge=along.Cross(palm).Normalized();
            finger.Turn.AddRange([(0,-16),(last-s0-.03f,-20),(last-s0+.05f,38),(held-s0,30)]);
            float length=thumb?.34f:.5f-.05f*MathF.Abs(i-1.5f);var mid=knuckle+along*length;
            HcSpan(On(f.Limb($"Finger bone {i}",knuckle,mid,.09f,shade,Surface.Runestone),finger),.07f+.01f*i,held,.12f);
            HcSpan(On(f.Ovoid($"Finger joint {i}",mid,SZ,.11f,.11f,joint,Surface.Runestone),finger),.08f+.01f*i,held,.12f).Lavish=i%2==1;
            HcSpan(On(f.Limb($"Finger tip {i}",mid,mid+along*(length*.9f)+palm*.1f,.08f,shade,Surface.Runestone,kind:Shape.Cone),finger),.09f+.01f*i,held,.12f);
        }
        // The eye: a lens, a slit and two lids that part.
        var iris=Hd(f.Ovoid("Palm eye",hand+palm*.1f,palm,.4f,.1f,eyec,Surface.Plasma,.95f),go-.06f);iris.Sparks=(pale,36,1.3f,1.1f);
        Hd(f.Ovoid("Palm slit",hand+palm*.15f,up,.07f,.32f,slit,Surface.Runestone),go-.04f);
        for(int k=-1;k<=1;k+=2){
            var shutter=On(f.Hub($"Palm lid {k}",hand+palm*.14f),reach);
            var shut=hand+palm*.14f;shutter.Path.AddRange([shut,shut,shut+up*(k*.24f)]);shutter.PathAt.AddRange([0,go-s0-.02f,go-s0+.08f]);
            HcSpan(On(f.Ovoid($"Palm lid plate {k}",hand+palm*.16f+up*(k*.1f),palm,.42f,.06f,shade,Surface.Runestone),shutter),.1f,held,.12f);
        }
        Hd(f.Light("Eye glow",hand+palm*.2f,1.4f,eyec,Surface.Corona,.6f),go);
        HcWake(f,"Shade wake",course,go,fly,6,.95f,eyec,murk);
        HcBurst(c,HcWorld(m),born+last,5,16);
        Brief(f.Light("Laid on",chest,3,Colors.White.Lerp(eyec,.35f),Surface.Starburst,.95f),last-.02f,.26f,.3f);
        // The eye that stays, on the camera's side of the chest.
        var brand=chest+cam*.44f;
        HcGrow(f.Ovoid("Left eye",brand,cam,.5f,.1f,eyec,Surface.Plasma,.95f),last+.3f,.08f,last+.85f,.25f);
        HcGrow(f.Ovoid("Left slit",brand+cam*.05f,SZ,.08f,.4f,slit,Surface.Runestone),last+.32f,.08f,last+.85f,.25f);
        var lash=f.Add("Left ring",Shape.Torus,brand,.34f,.34f,pale,Surface.Plain,Aim(cam)+new Vector3(90,0,0),.8f);lash.Thickness=.03f;lash.Segments=22;HcGrow(lash,last+.32f,.08f,last+.85f,.25f);
        for(int i=0;i<3;i++){var fume=f.Light($"Shade fume {i}",chest+SpScatter(i,.35f),1.3f,i==1?eyec:murk,Surface.Smoke,.5f);Brief(fume,last+.06f*i,.75f,.5f);fume.Travel=SZ*.7f;fume.GrowTo=1.8f;fume.Blend=i==1?Blend.Additive:Blend.Alpha;fume.Lavish=i==2;}
        Brief(f.Floor("Marked",foot+SZ*.1f,2.4f,eyec,Surface.Iris,.8f),last,.85f,.3f);
        f.Lasts(last+.95f);
        return born+go;
    }
}
