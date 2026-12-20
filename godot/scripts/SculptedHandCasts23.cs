using Arpg.Client.Vfx;
using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Cast spells built one by one to the standard of rule 17, in place of casts whose subject another cast in play
// already had (rule 7). This file: the Sunscale Raptor's burning glass, the Farstrider's quiver, the Cloud
// Serpent's pagoda, and the Storm Harpy's hail and lassos.
public partial class Valley
{
    static Sculptor[] HandCasts23Table()=>[
        new("kind:21:1:Volley","burning glass",(v,c)=>v.F21HcBurningGlass(c),.1f),
        new("kind:97:1:Volley","emptying quiver",(v,c)=>v.F97HcQuiver(c),.1f),
        new("kind:43:1:Volley","storm pagoda",(v,c)=>v.F43HcPagoda(c),.1f),
        new("kind:10:1:Gust","driven hail",(v,c)=>v.F10HcHail(c),.1f),
        new("kind:10:2:Prison","storm lassos",(v,c)=>v.F10HcLassos(c),.12f)];

    // ── Sunscale Raptor · Sun Spikes · burning glass ─────────────────────────
    // A burning glass in a bronze hoop on a wooden handle hangs over the
    // raptor's shoulder with a shaft of sun falling through it. The light
    // gathers to a point beyond the lens and smokes there, and from that
    // point three spikes of gold fly out and stand in the enemy. The glass
    // tilts and three more follow.
    float F21HcBurningGlass(Casting c)
    {
        Color bronze=Rgb(.75f,.55f,.25f),darkb=Rgb(.45f,.3f,.14f),lensc=Rgb(.85f,.95f,1),sun=Rgb(1,.85f,.3f),white=Rgb(1,.97f,.8f),gold=Rgb(1,.72f,.2f),ember=Rgb(.9f,.35f,.1f),smoke=Rgb(.2f,.18f,.18f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.16f,gone=last+.35f;float[] loose=[last-.22f-fly,last-fly];
        c.Beats(formed:born+.3f,act:hit-.4f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        var at=hand+ahead*.6f+SZ*.8f+cam*.2f;var nrm=(ahead*.75f-SZ*.66f).Normalized();var grip=(-ahead*.66f-SZ*.75f).Normalized();const float big=1.2f;
        var focus=at+nrm*1.15f;var sky=at-nrm*2.1f;
        HcCharge(f,c,hand,sun,white,loose[0]);
        var glass=f.Hub("Burning glass",at);glass.Hinge=left;glass.Turn.AddRange([(0,-14),(loose[0]-.1f,-12),(loose[0],6),(loose[0]+.1f,-9),(loose[1]-.08f,-9),(loose[1],8),(gone,0)]);
        glass.Sizes.AddRange([(0,.1f),(.26f,big),(gone,big),(gone+.2f,.3f)]);
        HcLamp(glass,c,sun,7,3,.2f,gone);
        Piece Gl(Piece p,float from)=>HcSpan(On(p,glass),from,gone+.2f,.15f);
        var lens=Gl(f.Ovoid("Lens",at,nrm,.95f,.16f,lensc,Surface.Plasma,.45f),.04f);lens.Blend=Blend.Alpha;
        var hoop=Gl(f.Add("Hoop",Shape.Torus,at,.49f,.49f,bronze,Surface.Bronze,Aim(nrm)+new Vector3(90,0,0)),.03f);hoop.Thickness=.055f;hoop.Segments=30;
        Gl(f.Ovoid("Ferrule",at+grip*.56f,grip,.2f,.22f,bronze,Surface.Bronze),.05f);
        Gl(f.Limb("Handle",at+grip*.6f,at+grip*1.2f,.1f,darkb,Surface.Plank),.06f);
        Gl(f.Ovoid("Pommel",at+grip*1.24f,grip,.15f,.14f,bronze,Surface.Bronze),.07f);
        for(int k=-1;k<=1;k+=2)Gl(f.Ovoid($"Hoop rivet {k}",at+left*(k*.49f),nrm,.1f,.08f,darkb,Surface.Bronze),.06f).Lavish=k>0;
        Gl(f.Light("Glint",at-nrm*.1f+cam*.2f+SZ*.2f,.7f,Colors.White,Surface.Starburst,.7f),.2f);
        // The sun through it: a shaft above the lens and a cone that narrows to the point below.
        var shaft=f.Limb("Sun shaft",sky,at,.8f,sun,Surface.Plasma,.2f);HcSpan(shaft,.2f,gone,.2f);shaft.FadeIn=.15f;shaft.UvScroll=new(0,1.5f);
        var cone=f.Limb("Gathered light",at,focus,.86f,white,Surface.Plasma,.5f,Shape.Cone);HcSpan(cone,.28f,gone,.2f);cone.FadeIn=.12f;
        var point=f.Light("Burning point",focus,1.1f,white,Surface.Corona,.8f);HcSpan(point,.32f,gone,.2f);point.Sparks=(gold,40,1.5f,1.1f);
        for(int i=0;i<3;i++){var curl=f.Light($"Point smoke {i}",focus,.7f,smoke,Surface.Smoke,.5f);curl.Blend=Blend.Alpha;Brief(curl,.36f+.14f*i,.5f,.5f);curl.Travel=SZ*.8f+SpScatter(i,.2f);curl.GrowTo=1.8f;curl.Lavish=i==1;}
        for(int wave=0;wave<2;wave++){
            Brief(f.Light($"Flares {wave}",focus,2.6f,Colors.White.Lerp(sun,.3f),Surface.Starburst,.95f),loose[wave]-.02f,.22f,.3f);
            var ring=f.Add($"Flare ring {wave}",Shape.Torus,focus,.3f,.3f,white,Surface.Plain,Aim(ahead)+new Vector3(90,0,0),.8f);ring.Thickness=.035f;ring.Segments=24;Brief(ring,loose[wave],.3f);ring.GrowTo=3.2f;ring.Travel=ahead*.7f;
            for(int i=0;i<3;i++){
                int m=c.Marks[(i+wave)%c.Marks.Length];var chest=HcChest(c,m)+SZ*(.18f*(i-1));var foot=HcFoot(c,m);
                float go=loose[wave],land=go+fly+.02f*i,held=land+.45f;
                var way=(chest-focus).Normalized();var stuck=chest-way*.4f;
                // A spike of gold: it stays where it strikes.
                var spike=f.Limb($"Spike {wave}/{i}",stuck-way*.7f,stuck,.15f,gold,Surface.Bronze,kind:Shape.FacetedBlade);
                spike.Path.AddRange([focus,stuck-way*.7f,stuck-way*.7f]);spike.PathAt.AddRange([0,land-go,held-go]);HcSpan(spike,go,held,.2f);spike.Sizes.AddRange([(0,.4f),(.06f,1.2f)]);
                var hot=f.Limb($"Spike heat {wave}/{i}",stuck-way*.75f,stuck+way*.05f,.3f,sun,Surface.Plasma,.6f,Shape.FacetedBlade);
                hot.Path.AddRange([focus,stuck-way*.75f,stuck-way*.75f]);hot.PathAt.AddRange([0,land-go,land-go+.2f]);HcSpan(hot,go,land+.2f,.15f);hot.Lavish=i!=1;
                Brief(f.Streak($"Spike line {wave}/{i}",focus,stuck,.2f,white,.6f,Surface.Slipstream),go+.02f,.24f,.5f).Lavish=i!=1;
                HcWake(f,$"Spike air {wave}/{i}",u=>focus.Lerp(stuck,u),go,land-go,3,.5f,white,smoke);
                if(wave==1||i==1)HcBurst(c,HcWorld(m),born+land,4,wave==1?14:6);
                Brief(f.Light($"Spiked {wave}/{i}",chest,2.2f,Colors.White.Lerp(sun,.35f),Surface.Starburst,.95f),land-.02f,.22f,.3f);
                var jolt=f.Add($"Spike ring {wave}/{i}",Shape.Torus,chest,.3f,.3f,white,Surface.Plain,Aim(way)+new Vector3(90,0,0),.85f);jolt.Thickness=.04f;jolt.Segments=20;Brief(jolt,land,.28f);jolt.GrowTo=3;jolt.Lavish=wave==0;
                var singe=f.Light($"Singe {wave}/{i}",chest,1.2f,smoke,Surface.Smoke,.5f);singe.Blend=Blend.Alpha;Brief(singe,land+.04f,.6f,.5f);singe.Travel=SZ*.7f;singe.GrowTo=1.8f;singe.Lavish=true;
            }
        }
        foreach(int m in c.Marks)Brief(f.Floor($"Sun-scorched {m}",HcFoot(c,m)+SZ*.1f,2.3f,ember,Surface.Fracture,.75f),last,.85f,.3f);
        f.Lasts(last+1.05f);
        return born+loose[0];
    }

    // ── Farstrider · Split Shot · emptying quiver ────────────────────────────
    // A quiver of tooled leather with a gold rim hangs at the farstrider's
    // shoulder on its strap, full of green-fletched arrows. It tips and
    // three arrows leap out of it by themselves, over in an arc and down into
    // three foes; it tips again and three more go.
    float F97HcQuiver(Casting c)
    {
        Color leather=Rgb(.46f,.28f,.16f),darkl=Rgb(.28f,.16f,.1f),green=Rgb(.3f,.7f,.4f),stringc=Rgb(.9f,1,.92f),shaftc=Rgb(.55f,.4f,.24f),iron=Rgb(.4f,.42f,.46f),fletch=Rgb(.3f,.8f,.5f),gold=Rgb(.9f,.72f,.3f),dusk=Rgb(.1f,.3f,.16f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,fly=.3f,gone=last+.3f;float[] loose=[last-.22f-fly,last-fly];
        c.Beats(formed:born+.3f,act:hit-.5f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        var at=hand+ahead*.3f+SZ*.3f+cam*.35f;var q=(SZ*.9f+ahead*.45f).Normalized();const float big=1.2f;
        HcCharge(f,c,hand,green,stringc,loose[0]);
        var quiver=f.Hub("Quiver",at);quiver.Hinge=left;quiver.Turn.AddRange([(0,0),(loose[0]-.12f,-9),(loose[0],26),(loose[0]+.1f,4),(loose[1]-.1f,-9),(loose[1],30),(gone,0)]);
        quiver.Sizes.AddRange([(0,.1f),(.26f,big),(gone,big),(gone+.2f,.3f)]);
        HcLamp(quiver,c,green,6,2.8f,.12f,gone);
        Piece Qv(Piece p,float from,float until=99)=>HcSpan(On(p,quiver),from,Math.Min(until,gone+.2f),.15f);
        Qv(f.Limb("Tube",at-q*.6f,at+q*.5f,.42f,leather,Surface.Bark),.03f);
        Qv(f.Ovoid("Base",at-q*.6f,q,.44f,.22f,darkl,Surface.Bark),.04f);
        var rim=Qv(f.Add("Gold rim",Shape.Torus,at+q*.5f,.22f,.22f,gold,Surface.Bronze,Aim(q)+new Vector3(90,0,0)),.05f);rim.Thickness=.04f;rim.Segments=22;
        for(int i=0;i<2;i++){var tooling=Qv(f.Add($"Tooled band {i}",Shape.Torus,at+q*(.2f-.5f*i),.215f,.215f,green,Surface.Mint,Aim(q)+new Vector3(90,0,0)),.06f);tooling.Thickness=.03f;tooling.Segments=22;tooling.Lavish=i==1;}
        Vector3[] sling=[at+q*.34f+cam*.2f,at+SZ*.95f-ahead*.3f,at-q*.42f-ahead*.2f];
        for(int i=0;i<2;i++)Qv(f.Limb($"Strap {i}",sling[i],sling[i+1],.07f,darkl,Surface.Bark),.07f).Lavish=i==1;
        for(int i=0;i<4;i++){float a=i*MathF.Tau/4;var r=(left*MathF.Cos(a)+ahead*MathF.Sin(a))*.14f;Qv(f.Limb($"Fringe {i}",at-q*.68f+r,at-q*(.92f+.06f*(i%2))+r*1.3f,.09f,leather,Surface.Folio,kind:Shape.Cone),.08f).Lavish=i%2==1;}
        // Eight arrows show their nocks and feathers over the rim; six of them leave.
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;var r=(left*MathF.Cos(a)+q.Cross(left)*MathF.Sin(a))*.11f;float stands=.26f+.07f*(i%3),until=i<3?loose[0]:i<6?loose[1]:99;
            Qv(f.Limb($"Waiting shaft {i}",at+q*.44f+r,at+q*(.5f+stands)+r*1.2f,.045f,shaftc,Surface.Plank),.08f+.01f*i,until).Lavish=i>=6;
            Qv(f.Ovoid($"Waiting feather {i}",at+q*(.44f+stands)+r*1.2f,r.Normalized(),.17f,.04f,fletch,Surface.Folio),.09f+.01f*i,until);
        }
        var mouth=at+q*(.72f*big);
        for(int wave=0;wave<2;wave++){
            Brief(f.Light($"Leap {wave}",mouth,2.2f,Colors.White.Lerp(green,.4f),Surface.Starburst,.85f),loose[wave]-.02f,.2f,.3f);
            var puff=f.Add($"Leap ring {wave}",Shape.Torus,mouth,.24f,.24f,stringc,Surface.Plain,Aim(q)+new Vector3(90,0,0),.8f);puff.Thickness=.035f;puff.Segments=22;Brief(puff,loose[wave],.28f);puff.GrowTo=3;puff.Travel=q*.6f;
            for(int i=0;i<3;i++){
                int m=c.Marks[(i+wave)%c.Marks.Length];var chest=HcChest(c,m)+SZ*(.18f*(i-1));
                float go=loose[wave]+.02f*i,land=go+fly,held=land+.4f;
                var road=HcLob(mouth,chest,1.3f+.25f*i);
                var arrow=HcRide(f,$"Arrow {wave}/{i}",road,go-.02f,go,fly,q);
                arrow.Sizes.AddRange([(0,.5f),(.08f,1.3f),(held-go-.08f,1.3f),(held-go+.02f,.3f)]);
                var o=mouth;
                Piece Ar(Piece p)=>HcSpan(On(p,arrow),go-.02f,held,.15f);
                Ar(f.Limb($"Shaft {wave}/{i}",o-q*.7f,o+q*.3f,.05f,shaftc,Surface.Plank));
                Ar(f.Limb($"Head {wave}/{i}",o+q*.25f,o+q*.6f,.14f,iron,Surface.Runestone,kind:Shape.Cone));
                for(int k=0;k<3;k++){float a=k*MathF.Tau/3;var radial=left*MathF.Cos(a)+q.Cross(left)*MathF.Sin(a);Ar(f.Ovoid($"Fletching {wave}/{i}/{k}",o-q*.6f+radial*.07f,q.Cross(radial).Normalized(),.22f,.03f,fletch,Surface.Folio)).Lavish=k==2;}
                HcWake(f,$"Arrow air {wave}/{i}",road,go,fly,3,.5f,stringc,dusk);
                Brief(f.Streak($"Arrow line {wave}/{i}",road(.7f),road(1),.16f,stringc,.6f,Surface.Slipstream),land-.08f,.22f,.5f).Lavish=i!=1;
                if(wave==1||i==1)HcBurst(c,HcWorld(m),born+land,4,wave==1?14:6);
                Brief(f.Light($"Shot {wave}/{i}",chest,2.2f,Colors.White.Lerp(green,.35f),Surface.Starburst,.95f),land-.02f,.22f,.3f);
                var jolt=f.Add($"Shot ring {wave}/{i}",Shape.Torus,chest,.3f,.3f,stringc,Surface.Plain,default,.85f);jolt.Thickness=.04f;jolt.Segments=20;jolt.Facing=Facing.FaceCamera;Brief(jolt,land,.28f);jolt.GrowTo=3;jolt.Lavish=wave==0;
            }
        }
        foreach(int m in c.Marks)Brief(f.Floor($"Shot through {m}",HcFoot(c,m)+SZ*.1f,2.3f,green,Surface.Fracture,.75f),last,.85f,.3f);
        f.Lasts(last+1.05f);
        return born+loose[0];
    }

    // ── Cloud Serpent · Arc Spines · storm pagoda ────────────────────────────
    // A little pagoda hangs turning over the serpent: three red storeys under
    // three green roofs with upturned gold corners, bells at the lowest
    // eaves and a tall ringed spire. Lightning comes down on the spire, the
    // bells shake, and bolts jump from the eaves to three foes. It strikes a
    // second time and three more jump.
    float F43HcPagoda(Casting c)
    {
        Color roof=Rgb(.2f,.6f,.5f),lacquer=Rgb(.75f,.16f,.14f),gilt=Rgb(.95f,.78f,.3f),darkw=Rgb(.3f,.14f,.1f),bolt=Rgb(.8f,.95f,1),white=Rgb(1,1,.95f),deep=Rgb(.1f,.2f,.4f),scorch=Rgb(.16f,.2f,.3f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,gone=last+.4f;float[] strike=[last-.26f,last-.04f];
        c.Beats(formed:born+.34f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        var seat=hand+ahead*.5f+SZ*1.15f+cam*.2f;const float big=1.15f;
        HcCharge(f,c,hand,roof,white,strike[0]-.1f);
        var tower=f.Hub("Pagoda",seat);tower.Path.AddRange([seat-SZ*.9f,seat,seat+SZ*.08f,seat]);tower.PathAt.AddRange([0,.3f,.6f,gone+.2f]);
        tower.Animate=(p,t)=>{var size=p.Node.Scale;p.Node.Basis=new Basis(SZ,t*.9f);p.Node.Scale=size;};
        tower.Sizes.AddRange([(0,.1f),(.3f,big),(strike[0]-.05f,big),(strike[0],big*1.1f),(strike[0]+.1f,big),(strike[1]-.05f,big),(strike[1],big*1.14f),(strike[1]+.1f,big),(gone,big),(gone+.2f,.3f)]);
        HcLamp(tower,c,bolt,8,3.2f,strike[0]-.06f,gone);
        Piece Pg(Piece p,float from)=>HcSpan(On(p,tower),from,gone+.2f,.15f);
        // Three storeys, each smaller than the one below: a red drum, a green roof, a gold eave and four upturned corners.
        for(int i=0;i<3;i++){
            float z=-.42f+.44f*i,r=.6f-.14f*i;
            Pg(f.Limb($"Storey {i}",seat+SZ*(z-.18f),seat+SZ*z,r*1.15f,lacquer,Surface.Plank),.03f+.03f*i).Segments=8;
            Pg(f.Limb($"Roof {i}",seat+SZ*z,seat+SZ*(z+.3f),r*2.1f,roof,Surface.Masonry,kind:Shape.Cone),.05f+.03f*i).Segments=8;
            var eave=Pg(f.Add($"Eave {i}",Shape.Torus,seat+SZ*z,r*1.03f,r*1.03f,gilt,Surface.Bronze),.06f+.03f*i);eave.Thickness=.03f;eave.Segments=8;
            for(int k=0;k<4;k++){
                float a=k*MathF.Tau/4+MathF.PI/8;var out_=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
                Pg(f.Limb($"Corner {i}/{k}",seat+out_*(r*.95f)+SZ*z,seat+out_*(r+.22f)+SZ*(z+.16f),.1f,gilt,Surface.Bronze,kind:Shape.Cone),.07f+.03f*i).Lavish=k%2==1&&i>0;
                if(i==0){
                    // A bell under each of the lowest corners, which swings when the lightning comes.
                    var hung=seat+out_*(r+.16f)+SZ*(z+.06f);var bell=On(f.Hub($"Bell {k}",hung),tower);bell.Hinge=new Vector3(-out_.Y,out_.X,0);
                    bell.Turn.Add((0,0));foreach(float t in strike)bell.Turn.AddRange([(t-.04f,0),(t+.02f,34),(t+.08f,-26),(t+.14f,16),(t+.2f,0)]);
                    HcSpan(On(f.Limb($"Bell cord {k}",hung,hung-SZ*.1f,.02f,darkw,Surface.Runestone),bell),.1f,gone+.2f,.15f).Lavish=true;
                    HcSpan(On(f.Limb($"Bell cup {k}",hung-SZ*.24f,hung-SZ*.08f,.13f,gilt,Surface.Bronze,kind:Shape.Cone),bell),.1f,gone+.2f,.15f);
                }
            }
        }
        Pg(f.Ovoid("Footing",seat-SZ*.62f,SZ,.9f,.1f,darkw,Surface.Plank),.03f);
        var spireFoot=seat+SZ*.76f;var spireTop=seat+SZ*1.32f;
        Pg(f.Limb("Spire",spireFoot,spireTop,.05f,gilt,Surface.Bronze),.14f);
        for(int i=0;i<3;i++){var ringOn=Pg(f.Add($"Spire ring {i}",Shape.Torus,spireFoot+SZ*(.12f+.13f*i),.1f-.02f*i,.1f-.02f*i,gilt,Surface.Bronze),.15f+.01f*i);ringOn.Thickness=.025f;ringOn.Segments=14;ringOn.Lavish=i==1;}
        Pg(f.Ovoid("Spire ball",spireTop,SZ,.12f,.14f,gilt,Surface.Bronze),.17f).Sparks=(bolt,30,1.2f,1.1f);
        var top=seat+SZ*(1.36f*big);
        for(int wave=0;wave<2;wave++){
            float t=strike[wave];
            // Down from the sky onto the spire.
            Vector3[] fall=[top+SZ*1.2f+left*.4f,top+SZ*.8f-left*.14f,top+SZ*.4f+left*.16f,top];
            for(int j=0;j<3;j++){var seg=f.Limb($"Sky bolt {wave}/{j}",fall[j],fall[j+1],.1f,white,Surface.Plasma,1);Brief(seg,t-.06f,.14f);seg.FlashEvery=.05f;seg.FlashOn=.04f;seg.Lavish=j==1&&wave==0;}
            Brief(f.Light($"Spire struck {wave}",top,3.4f,Colors.White.Lerp(bolt,.3f),Surface.Starburst,.95f),t-.06f,.24f,.3f);
            var run=f.Limb($"Current {wave}",seat-SZ*.5f,top,.2f,bolt,Surface.Plasma,.6f);Brief(run,t-.05f,.16f);run.FlashEvery=.05f;run.FlashOn=.035f;
            for(int i=0;i<2;i++){var tremor=f.Add($"Bell ring {wave}/{i}",Shape.Torus,seat-SZ*.4f,.7f,.7f,i==0?white:gilt,Surface.Plain,default,.75f);tremor.Thickness=.03f;tremor.Segments=30;Brief(tremor,t+.05f*i,.34f);tremor.GrowTo=2.6f;tremor.Lavish=i==1;}
            HcBurst(c,c.Source+Vector3.Up*2,born+t,3,6);
            // And from the lowest eaves to three foes.
            for(int i=0;i<3;i++){
                int m=c.Marks[(i+wave)%c.Marks.Length];var chest=HcChest(c,m)+SZ*(.18f*(i-1));var foot=HcFoot(c,m);float land=t+.02f+.015f*i;
                var eaveAt=seat+(ahead*.8f+left*(.55f*(i-1)))*big-SZ*.4f;
                Brief(f.Light($"Eave flares {wave}/{i}",eaveAt,1.5f,Colors.White.Lerp(gilt,.3f),Surface.Starburst,.9f),t-.01f,.2f,.3f).Lavish=i!=1;
                var pts=new Vector3[6];for(int j=0;j<6;j++){float u=j/5f;pts[j]=eaveAt.Lerp(chest,u)+(j is 0 or 5?Vector3.Zero:SpScatter(j+i*3+wave*5,.42f)+SZ*(.4f*MathF.Sin(u*MathF.PI)));}
                for(int j=0;j<5;j++){var seg=f.Limb($"Bolt {wave}/{i}/{j}",pts[j],pts[j+1],.09f-.008f*j,j%2==0?white:bolt,Surface.Plasma,1);Brief(seg,land-.02f+.004f*j,.16f);seg.FlashEvery=.06f;seg.FlashOn=.045f;seg.Lavish=j%2==1&&i!=1;}
                var fork=f.Limb($"Fork {wave}/{i}",pts[3],pts[3]+SpScatter(i+wave,.7f)-SZ*.3f,.05f,bolt,Surface.Plasma,.9f);Brief(fork,land,.12f);fork.Lavish=true;
                if(wave==1||i==1)HcBurst(c,HcWorld(m),born+land,5,wave==1?16:8);
                Brief(f.Light($"Shocked {wave}/{i}",chest,2.5f,Colors.White.Lerp(bolt,.35f),Surface.Starburst,.95f),land-.02f,.22f,.3f);
                var jolt=f.Add($"Shock ring {wave}/{i}",Shape.Torus,chest,.3f,.3f,white,Surface.Plain,default,.85f);jolt.Thickness=.04f;jolt.Segments=20;jolt.Facing=Facing.FaceCamera;Brief(jolt,land,.28f);jolt.GrowTo=3;jolt.Lavish=wave==0;
                for(int j=0;j<2;j++){float a=j*2.6f+i+wave;var out_=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var earth=f.Limb($"Earthed {wave}/{i}/{j}",chest-SZ*.3f,foot+out_*.8f+SZ*.06f,.05f,bolt,Surface.Plasma,.9f);Brief(earth,land+.03f,.14f);earth.FlashEvery=.05f;earth.FlashOn=.035f;earth.Lavish=j==1;}
                var singe=f.Light($"Singe {wave}/{i}",chest,1.2f,scorch,Surface.Smoke,.5f);singe.Blend=Blend.Alpha;Brief(singe,land+.04f,.6f,.5f);singe.Travel=SZ*.7f;singe.GrowTo=1.8f;singe.Lavish=true;
            }
        }
        foreach(int m in c.Marks)Brief(f.Floor($"Struck ground {m}",HcFoot(c,m)+SZ*.1f,2.3f,bolt,Surface.Fracture,.75f),last,.85f,.3f);
        f.Lasts(last+1.05f);
        return born+strike[0]-.1f;
    }

    // ── Storm Harpy · Gust · driven hail ─────────────────────────────────────
    // Hailstones freeze out of the air before the harpy, a dozen and more,
    // knobbed and no two the same size, and hang there turning. Her wingbeat
    // drives them: they go slanting across on the wind, strike the foes and
    // the ground among them, bounce and lie melting in patches of frost.
    float F10HcHail(Casting c)
    {
        Color ice=Rgb(.55f,.63f,.72f),core=Rgb(.4f,.5f,.64f),white=Rgb(.9f,.96f,1),wind=Rgb(.75f,.85f,.95f),frost=Rgb(.7f,.85f,1),deep=Rgb(.12f,.2f,.36f);
        float hit=c.Contact,born=Math.Max(.05f,hit-.98f),last=hit-born,drive=last-.3f,done=last+.6f;
        c.Beats(formed:born+.34f,act:hit-.3f,settle:hit+.12f,end:hit+1);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        int count=c.Marks.Length;const int stones=14;var gather=hand+ahead*.5f+SZ*.5f;
        HcCharge(f,c,hand,frost,white,drive);
        HcLamp(f.Hub("Hail lamp",gather),c,frost,7,3,.15f,drive+.1f);
        for(int i=0;i<stones;i++){
            bool atFoe=i<2*count;int m=atFoe?c.Marks[i%count]:-1;float size=.2f+.22f*MathF.Abs(MathF.Sin(i*2.3f)),forms=.06f+.014f*i;
            var hung=gather+SpScatter(i,.75f)+SZ*(.2f*MathF.Sin(i*1.4f));
            float a=i*2.4f,far=.5f+c.Spread*.5f*MathF.Abs(MathF.Sin(i*1.7f));
            var struck=atFoe?HcChest(c,m)+SpScatter(i,.2f):new Vector3(far*MathF.Cos(a),far*MathF.Sin(a),.12f);
            float land=atFoe?last+.02f*(i%count)-.02f*(count-1)+(i>=count?.05f:0):last-.06f+.012f*i;
            var side=new Vector3(MathF.Cos(a*1.3f),MathF.Sin(a*1.3f),0);var lie=(struck+ahead*(.5f+.3f*(i%3))+side*.4f) with{Z=.1f};
            Vector3 Where(float t)=>t<drive+.01f*i?hung+SZ*(.05f*MathF.Sin(t*8+i)):t<land?hung.Lerp(struck,(t-drive-.01f*i)/(land-drive-.01f*i)):t<land+.3f?struck.Lerp(lie,(t-land)/.3f)+SZ*(.5f*MathF.Sin((t-land)/.3f*MathF.PI)):lie;
            var stone=HcTour(f,$"Hailstone {i}",Where,forms,done);
            var roll=(SZ*MathF.Cos(i)+left*MathF.Sin(i)).Normalized();
            stone.Animate=(p,t)=>{var size_=p.Node.Scale;p.Node.Basis=new Basis(roll,t*(t+forms<drive?2:t+forms<land+.3f?16:0)+i);p.Node.Scale=size_;};
            stone.Sizes.AddRange([(0,.1f),(.2f,1),(land-forms+.3f,1),(done-forms,.35f)]);
            var o=hung;
            Piece St(Piece p)=>HcSpan(On(p,stone),forms,done,.2f);
            St(f.Ovoid($"Ice {i}",o,SZ,size,size*.9f,ice,Surface.Mint));
            for(int k=0;k<3;k++){var knob=(SZ*MathF.Cos(k*2.1f+i)+left*MathF.Sin(k*2.1f+i)+ahead*(.5f*MathF.Sin(k+i))).Normalized();St(f.Ovoid($"Knob {i}/{k}",o+knob*(size*.36f),knob,size*(.5f-.08f*k),size*.4f,k==1?core:ice,Surface.Mint)).Lavish=k==2;}
            if(i%3==0)St(f.Light($"Rime {i}",o,size*2.4f,frost,Surface.Corona,.4f)).Sparks=(white,24,1,1);
            Brief(f.Streak($"Hail line {i}",hung,struck,.16f+.1f*size,wind,.5f,Surface.Slipstream),drive+.01f*i+.03f,.26f,.5f).Lavish=i%2==1;
            Brief(f.Floor($"Frost patch {i}",lie with{Z=.09f},.9f+size,frost,Surface.Fracture,.7f),land+.25f,.6f,.4f).Lavish=i%2==1;
            if(!atFoe)Brief(f.Light($"Cracks {i}",struck,1.3f,white,Surface.Starburst,.8f),land-.01f,.14f,.3f).Lavish=i%2==0;
        }
        // The wingbeat and the wind.
        Brief(f.Light("Wingbeat",gather-ahead*.4f,3.4f,Colors.White.Lerp(wind,.3f),Surface.Starburst,.85f),drive-.02f,.26f,.3f);
        for(int i=0;i<2;i++){var gust=f.Add($"Gust ring {i}",Shape.Torus,gather,.6f,.6f,i==0?white:wind,Surface.Plain,Aim(ahead)+new Vector3(90,0,0),.7f);gust.Thickness=.045f;gust.Segments=34;gust.Path.AddRange([gather,ahead*.5f+SZ*.9f]);gust.Duration=last-drive+.1f;HcSpan(gust,drive+.07f*i,last+.1f+.07f*i,.12f);gust.Sizes.AddRange([(0,1),(last-drive,3.2f)]);gust.Lavish=i==1;}
        for(int i=0;i<5;i++){var from=gather+left*(.9f*(i-2))+SZ*(.3f*(i%2));var to=left*(c.Spread*.4f*(i-2))+ahead*1.4f+SZ*.5f;Brief(f.Streak($"Wind {i}",from,to,.3f,wind,.45f,Surface.Slipstream),drive+.03f*i,.4f,.5f).Lavish=i%2==1;}
        HcWake(f,"Cold wind",u=>gather.Lerp(SZ*.8f,u),drive,last-drive,6,1,white,deep);
        foreach(int m in c.Marks){
            int k=Array.IndexOf(c.Marks,m);var chest=HcChest(c,m);var foot=HcFoot(c,m);float land=last+.02f*k-.02f*(count-1);
            HcBurst(c,HcWorld(m),born+land,5,16);
            Brief(f.Light($"Pelted {m}",chest,2.7f,Colors.White.Lerp(frost,.35f),Surface.Starburst,.95f),land-.02f,.24f,.3f);
            var blown=f.Add($"Blown ring {m}",Shape.Torus,chest,.4f,.4f,wind,Surface.Plain,Aim(ahead)+new Vector3(90,0,0),.8f);blown.Thickness=.04f;blown.Segments=24;Brief(blown,land,.34f);blown.GrowTo=3;blown.Travel=ahead*.8f;
            for(int i=0;i<3;i++){var chill=f.Light($"Chill {m}/{i}",chest+SpScatter(i+k,.35f),1.3f,i==1?white:deep,Surface.Smoke,.5f);Brief(chill,land+.06f*i,.8f,.5f);chill.Travel=ahead*.6f+SZ*.3f;chill.GrowTo=1.8f;chill.Blend=i==1?Blend.Additive:Blend.Alpha;chill.Lavish=i==2;}
            Brief(f.Floor($"Hailed ground {m}",foot+SZ*.1f,2.3f,frost,Surface.Fracture,.75f),land,.9f,.3f);
        }
        f.Lasts(last+1.05f);
        return born+drive;
    }

    // ── Storm Harpy · Siren Shriek · storm lassos ────────────────────────────
    // The harpy whirls a loop of storm-blue rope over her head, knotted in
    // gold and beaded with light. At the shriek it is cast and becomes a
    // pair of loops for every foe: they sail out turning, drop over the foe
    // one at the chest and one at the knees, and are pulled tight, with the
    // ropes running back taut to her hand and sparks crawling on them.
    float F10HcLassos(Casting c)
    {
        Color cord=Rgb(.3f,.5f,.9f),cordPale=Rgb(.7f,.85f,1),knotc=Rgb(.9f,.8f,.4f),spark=Rgb(.85f,.95f,1),deep=Rgb(.08f,.14f,.4f);
        float hit=c.Contact,born=Math.Max(.05f,hit-1.4f),last=hit-born,thrown=last-.5f,done=last+.9f;
        c.Beats(formed:born+.4f,act:hit-.5f,settle:hit+.15f,end:hit+1.3f);
        var f=c.Stage(born,c.Centre);
        var (hand,ahead,left)=HcFrame(c);var cam=HcCam(c);
        var over=hand+SZ*1;int count=c.Marks.Length;
        HcCharge(f,c,hand,cord,spark,thrown);
        // The loop she whirls.
        var whirled=f.Hub("Whirled loop",over);whirled.Animate=(p,t)=>{var size=p.Node.Scale;p.Node.Basis=new Basis(SZ,t*13)*new Basis(left,.3f);p.Node.Scale=size;};
        whirled.Sizes.AddRange([(0,.1f),(.3f,1),(thrown-.06f,1.15f),(thrown+.06f,1.6f)]);
        HcLamp(whirled,c,cord,7,3,.15f,thrown+.06f);
        var bigLoop=HcSpan(On(f.Add("Whirled rope",Shape.Torus,over,.75f,.75f,cord,Surface.Bark),whirled),.06f,thrown+.06f,.05f);bigLoop.Thickness=.11f;bigLoop.Segments=34;
        for(int i=0;i<10;i++){float a=i*MathF.Tau/10;HcSpan(On(f.Ovoid($"Whirled bead {i}",over+new Vector3(.75f*MathF.Cos(a),.75f*MathF.Sin(a),0),SZ,.13f,.13f,i%2==0?cordPale:cord,Surface.Mint),whirled),.08f+.01f*i,thrown+.06f,.05f).Lavish=i%2==1;}
        HcSpan(On(f.Ovoid("Whirled knot",over+SX*.75f,SZ,.2f,.2f,knotc,Surface.Bronze),whirled),.1f,thrown+.06f,.05f);
        for(int i=0;i<3;i++){var tail=f.Limb($"Rope to hand {i}",hand+SZ*(.33f*i),hand+SZ*(.33f*(i+1))+ahead*(.06f*(i%2)),.045f,cord,Surface.Bark);HcGrow(tail,.08f+.03f*i,.1f,thrown+.06f,.06f);tail.Lavish=i==1;}
        Brief(f.Light("Cast",over,3.6f,Colors.White.Lerp(cord,.3f),Surface.Starburst,.95f),thrown-.02f,.28f,.3f);
        for(int i=0;i<3;i++){var shriek=f.Add($"Shriek {i}",Shape.Torus,hand+SZ*.3f,.3f,.3f,i==1?spark:cordPale,Surface.Plain,Aim(ahead)+new Vector3(90,0,0),.8f);shriek.Thickness=.04f;shriek.Segments=26;Brief(shriek,thrown+.07f*i,.36f);shriek.GrowTo=4.5f;shriek.Travel=ahead*1.2f;shriek.Lavish=i==1;}
        for(int k=0;k<count;k++){
            int m=c.Marks[k];var foot=HcFoot(c,m);var chest=HcChest(c,m);var crown=HcCrown(c,m);float land=last+.03f*k-.03f*(count-1);
            for(int j=0;j<2;j++){
                var rest=j==0?chest+SZ*.1f:foot+SZ*.45f;float leave=thrown+.02f*k+.07f*j,drop=land-.12f+.08f*j,seated=land+.08f*j,span=done-leave;
                var above=crown+SZ*.35f;var road=HcLob(over,above,.7f+.2f*j);
                Vector3 Where(float t)=>t<drop-leave?road(t/(drop-leave)):t<seated-leave?above.Lerp(rest,(t-(drop-leave))/(seated-drop)):rest;
                var loop=HcTour(f,$"Loop {m}/{j}",Where,leave,done);
                float stops=seated-leave;
                loop.Animate=(p,t)=>{var size=p.Node.Scale;p.Node.Basis=new Basis(SZ,Math.Min(t,stops)*12)*new Basis(left,.25f*Math.Clamp(1-t/Math.Max(.05f,stops),0,1));p.Node.Scale=size;};
                loop.Sizes.AddRange([(0,.5f),(.1f,1.15f),(stops,1.15f),(stops+.1f,.62f),(span-.15f,.62f),(span,.3f)]);
                if(j==0&&k==0)HcLamp(loop,c,cord,6,3,.02f,span);
                var o=over;
                Piece Lp(Piece p)=>HcSpan(On(p,loop),leave,done,.15f);
                var rope=Lp(f.Add($"Rope {m}/{j}",Shape.Torus,o,.8f,.8f,cord,Surface.Bark));rope.Thickness=.11f;rope.Segments=30;
                for(int i=0;i<8;i++){float a=i*MathF.Tau/8+j;Lp(f.Ovoid($"Bead {m}/{j}/{i}",o+new Vector3(.8f*MathF.Cos(a),.8f*MathF.Sin(a),0),SZ,.17f,.12f,cordPale,Surface.Mint)).Lavish=i%2==1;}
                Lp(f.Ovoid($"Knot {m}/{j}",o+SX*.8f,SZ,.2f,.2f,knotc,Surface.Bronze));
                if(j==0)HcWake(f,$"Loop air {m}",road,leave,drop-leave,4,.7f,cordPale,deep);
                // Pulled tight: a flash, the rope back to her hand, and sparks that crawl on it.
                Brief(f.Light($"Tight {m}/{j}",rest,j==0?2.8f:1.8f,Colors.White.Lerp(cord,.35f),Surface.Starburst,.95f),seated+.06f,.24f,.3f);
                var line=f.Limb($"Taut rope {m}/{j}",rest,hand+SZ*.3f,.06f,cord,Surface.Bark);HcGrow(line,seated+.06f,.1f,done-.1f,.2f,.2f);
                for(int i=0;i<2;i++){
                    float u=.2f+.4f*i+.15f*j;var at=rest.Lerp(hand+SZ*.3f,u);
                    var crawl=f.Light($"Crawling spark {m}/{j}/{i}",at,.5f,spark,Surface.Spark,.95f);crawl.Path.AddRange([rest,hand+SZ*.3f]);crawl.Duration=.5f;HcSpan(crawl,seated+.1f+.2f*i,seated+.6f+.2f*i,.05f);crawl.Lavish=true;
                }
            }
            HcBurst(c,HcWorld(m),born+land,6,18);
            Brief(f.Light($"Roped {m}",chest,3,Colors.White.Lerp(cord,.35f),Surface.Starburst,.95f),land-.02f,.26f,.3f);
            for(int i=0;i<3;i++){float a=i*2.1f+k;var from=chest+new Vector3(.55f*MathF.Cos(a),.55f*MathF.Sin(a),.1f);var arc=f.Limb($"Rope spark {m}/{i}",from,from+SpScatter(i+k,.4f)-SZ*.3f,.05f,spark,Surface.Plasma,.9f);HcSpan(arc,land+.1f+.1f*i,done-.2f,.05f);arc.FlashEvery=.14f+.03f*i;arc.FlashOn=.05f;arc.Lavish=i!=0;}
            Brief(f.Floor($"Held {m}",foot+SZ*.1f,2.4f,cord,Surface.Accretion,.75f),land,1.2f,.3f).SpinDegreesPerSecond=-160;
            for(int i=0;i<2;i++){var fume=f.Light($"Storm air {m}/{i}",chest+SpScatter(i+k,.35f),1.3f,i==0?cordPale:deep,Surface.Smoke,.5f);Brief(fume,land+.08f*i,.8f,.5f);fume.Travel=SZ*.6f;fume.GrowTo=1.8f;fume.Blend=i==0?Blend.Additive:Blend.Alpha;fume.Lavish=i==1;}
        }
        f.Lasts(last+1.3f);
        return born+thrown;
    }
}
