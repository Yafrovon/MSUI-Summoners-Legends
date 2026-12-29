using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Harvest Reaper. An engine that was built for one field and still carries it. Everything it calls up is a tool or a
// spirit of that field, lit by the last evening of the last harvest.
public partial class Valley
{
    static readonly Color TwoOldWood=new("7a4d2a"),TwoCastIron=new("4a4d55"),TwoDusk=new("ff8a3c"),TwoSkyIron=new("6f86b8"),TwoVenom=new("9dff4a"),
        TwoMaple=new("a8652f"),TwoGrassBlade=new("5fae3a"),TwoChaff=new("d9a24e"),TwoCanvas=new("c9b797"),TwoLantern=new("e08a2c"),TwoNightField=new("8fa8ff");

    // ── Rend. A scythe on two hinges. Its blade is a window on a field at dusk and it cuts the strength out of the foe.
    float TwoDuskScythe(Casting c)
    {
        c.Beats(.443f,.567f,1.031f,2.117f);
        var f=DrillFloor(c,2.117f);int m=c.Marks[0];bool held=!TwoStudy!.Miss;
        var d=TwoToward(c);var side=SZ.Cross(d);var face=HcCam(c);var x=SZ.Cross(face);var hand=TwoPalm(c);
        float yaw=MathF.Atan2(d.Y,d.X);
        SocketLight(f,hand,.283f,.531f,TwoDusk);
        var snath=f.Hub("Snath",default);SpUntil(snath,1.353f,0);
        float Swing(float t)=>-1.23f-.77f*Ease(t,.431f,.607f)+2.05f*Ease(t,.633f,.78f)+1.27f*Ease(t,.78f,.941f)-.9f*Ease(t,1.011f,1.313f);
        snath.Animate=(p,t)=>{
            p.Node.Position=hand()+SZ*.19f;
            p.Node.Basis=new Basis(d,.37f)*new Basis(SZ,yaw+Swing(t));
            p.Node.Scale=Vector3.One*Math.Max(.001f,Ease(t,.281f,.397f)*(1-Ease(t,1.197f,1.341f)));
        };
        TwoPart(f,snath,"Haft",[default,SX*.53f-SY*.07f,SX*1.07f],SZ,'V',.083f,TwoOldWood,Surface.Bark);
        var upper=On(f.Hub("Upper haft",default),snath);
        upper.Animate=(p,t)=>{p.Node.Position=SX*1.05f;p.Node.Basis=new Basis(SZ,2.71f*(1-Ease(t,.337f,.503f)+Ease(t,1.083f,1.297f)));};
        TwoPart(f,upper,"Haft",[default,SX*.49f+SY*.09f,SX*.91f],SZ,'V',.077f,TwoOldWood,Surface.Bark);
        On(f.Ovoid("Hinge",SX*.02f,SZ,.23f,.29f,TwoGold,Surface.Bronze),upper);
        var blade=On(f.Hub("Blade hinge",default),upper);
        blade.Animate=(p,t)=>{p.Node.Position=SX*.87f;p.Node.Basis=new Basis(SZ,-2.57f*(1-Ease(t,.401f,.571f)+Ease(t,1.031f,1.231f)));};
        On(f.Ovoid("Hinge",SX*.03f,SZ,.25f,.31f,TwoGold,Surface.Bronze),blade);
        var spine=TwoSmooth(18,new(.03f,-.17f,0),new(.31f,.37f,0),new(.29f,.99f,0),new(-.07f,1.57f,0),new(-.71f,2.03f,0));
        TwoPlate(f,blade,"Dusk blade",spine,spine.Select((_,i)=>.51f*MathF.Pow(1-i/18.6f,.57f)).ToArray(),SZ,.057f,TwoDusk,Surface.Mint);
        // The foe's strength: a red blade that stands in front of the chest and is cut through.
        var q=HcChest(c,m)+face*.79f;var foot=HcFoot(c,m)+face*.83f;var lean=(SZ+x*.43f).Normalized();
        for(int h=0;h<2;h++){
            int half=h;var part=f.Hub("Strength",default);var land=(foot+x*(half==0?-.53f:.67f)) with{Z=.17f};
            part.Animate=(p,t)=>{
                float grown=Ease(t,.481f,.677f),fall=held?Ease(t,.797f,1.171f):0,gone=held?0:Ease(t,1.253f,1.571f);
                var at=q+SZ*.13f*Ease(t,.481f,.677f);
                p.Node.Position=at.Lerp(land,fall)+SZ*(.57f*Crest(fall)-.93f*(held?Ease(t,1.563f,1.913f):0))+x*(half==0?-1:1)*.17f*Crest((t-.78f)/.19f);
                p.Node.Basis=new Basis(face,(half==0?1:-1)*1.13f*fall).Scaled(Vector3.One*Math.Max(.001f,grown*(1-gone)));
            };
            if(half==0){
                TwoPlate(f,part,"Red steel low",TwoSmooth(5,-lean*.73f,-lean*.05f),[.13f,.137f,.14f,.143f,.143f,.14f],face,.057f,TwoHarm,Surface.Mint);
                TwoPart(f,part,"Red hilt",[-lean*.71f-lean.Cross(face)*.33f,-lean*.67f,-lean*.71f+lean.Cross(face)*.33f],face,'V',.067f,TwoHarm,Surface.Mint);
                TwoPart(f,part,"Red hilt",[-lean*.69f,-lean*1.05f],face,'V',.061f,TwoHarm,Surface.Mint);
            }else TwoPlate(f,part,"Red steel high",TwoSmooth(6,-lean*.03f,lean*.57f,lean*1.03f),[.14f,.14f,.139f,.133f,.117f,.079f,.009f],face,.057f,TwoHarm,Surface.Mint);
        }
        if(held)foreach(int s in new[]{-1,1})
            TwoGround(f,"two_ground_harvest",0,foot+x*(s<0?-.53f:.67f),.83f,.71f,x,.977f,2.037f,TwoHarm,TwoDusk,4);
        FuryReaction(c,m,.78f,held?.047f:.025f);HcBurst(c,HcWorld(m),.78f,held?3.1f:2.1f,held?9:4);
        Brief(f.Light("Cut",q+face*.2f,2.71f,TwoDusk,Surface.Starburst,.87f),.751f,.237f,.3f);
        Slivers(f,q,x,1.57f,11,TwoStraw,.787f,.11f);
        TwoCoat(f,"two_dusk",p=>p.Name=="Dusk blade"?0:p.Name=="Haft"?1:p.Name.StartsWith("Red")?2:-1,(p,s,t)=>{
            s.SetShaderParameter("sun",Mathf.Lerp(-.1f,1.07f,Ease(t,.431f,.957f)));
            s.SetShaderParameter("cut",Ease(t,.691f,.781f)*(1-Ease(t,.823f,1.063f)));
            s.SetShaderParameter("broken",held?Ease(t,1.031f,1.531f):0);
        });
        TwoStrip(f);
        return .567f;
    }

    // ── Piston Punch. The arm drives an iron ox. It bites a quarter of the foe's bar on the way back.
    float TwoIronOx(Casting c)
    {
        c.Beats(.553f,.791f,1.337f,2.619f);
        var f=DrillFloor(c,2.619f);int m=c.Marks[0];
        var d=TwoToward(c);var side=SZ.Cross(d);var hand=TwoPalm(c);var q=HcChest(c,m)+SZ*.07f;
        SocketLight(f,hand,.283f,.667f,TwoDusk);
        // How far the head stands out from the arm. It draws back, drives and is hauled home by its own rod.
        float Out(float t)=>.31f*Ease(t,.297f,.571f)-.47f*Ease(t,.617f,.817f)+1f*Ease(t,.853f,.98f)-.84f*Ease(t,1.117f,1.517f);
        // It looks round at the camera while it snorts, hooks forward for the blow and looks round again with the bar in it.
        float toCam=MathF.Sign(d.Cross(HcCam(c)).Z);float Look(float t)=>toCam*(1.31f*(1-Ease(t,.831f,.97f))+.47f*Ease(t,.831f,.97f)+.71f*Ease(t,1.091f,1.351f));
        Vector3 Head(float t){
            var rest=hand()+d*(.77f+.2f*Out(t))+SZ*.53f;
            return rest.Lerp(q-d*.93f,Ease(t,.853f,.98f)*(1-Ease(t,1.061f,1.311f)));
        }
        var ox=f.Hub("Ox",default);SpUntil(ox,1.587f,0);
        ox.Animate=(p,t)=>{
            p.Node.Position=Head(t);p.Node.Basis=new Basis(SZ,Look(t))*new Basis(side,-.13f+.37f*Crest((t-.73f)/.29f)-.21f*Crest((t-.98f)/.23f));
            p.Node.Scale=Vector3.One*1.23f*Math.Max(.001f,Ease(t,.293f,.541f)*(1-Ease(t,1.391f,1.571f)));
        };
        Piece O(string n,Vector3[] g,Vector3 up,char s,float r,Color k)=>TwoPart(f,ox,n,g,up,s,r,k,Surface.Masonry);
        O("Iron skull",[-d*.51f+SZ*.21f,-d*.07f+SZ*.24f,d*.37f+SZ*.03f,d*.67f-SZ*.17f],side,'J',.357f,TwoCastIron);
        TwoBlock(f,ox,"Iron brow",-d*.01f+SZ*.47f,d*.9f-SZ*.35f,SZ,.41f,.27f,.093f,TwoCastIron.Lightened(.07f),Surface.Masonry);
        O("Iron jaw",[-d*.31f-SZ*.21f,d*.17f-SZ*.31f,d*.61f-SZ*.37f],side,'J',.187f,TwoCastIron.Darkened(.1f));
        TwoSolid(f,ox,"Iron muzzle",[TwoRing(d*.57f-SZ*.16f,side,SZ,.24f,.22f,8),TwoRing(d*.79f-SZ*.21f,side,SZ,.317f,.27f,8),TwoRing(d*.93f-SZ*.23f,side,SZ,.24f,.2f,8)],TwoCastIron,Surface.Masonry);
        foreach(int s in new[]{-1,1}){
            TwoPart(f,ox,"Horn",TwoSmooth(12,side*s*.27f+SZ*.45f-d*.13f,side*s*.77f+SZ*.51f-d*.21f,side*s*1.09f+SZ*.77f+d*.03f,side*s*1.01f+SZ*1.13f+d*.37f,side*s*.81f+SZ*1.27f+d*.61f),d,'F',.171f,TwoHornTip,Surface.Ivory);
            On(f.Ovoid("Ox eye",side*s*.313f+d*.13f+SZ*.27f,side,.15f,.13f,TwoGold,Surface.Mint),ox);
            O("Iron ear",[side*s*.31f+SZ*.31f-d*.23f,side*s*.63f+SZ*.24f-d*.33f,side*s*.79f+SZ*.11f-d*.37f],SZ,'Y',.121f,TwoCastIron);
            On(f.Ovoid("Nostril",side*s*.13f+d*.93f-SZ*.19f,d,.13f,.09f,TwoDusk,Surface.Mint),ox);
        }
        var ring=On(f.Add("Nose ring",Shape.Torus,d*.95f-SZ*.41f,.37f,.37f,TwoGold,Surface.Bronze,Aim(d)),ox);ring.Thickness=.17f;ring.Segments=22;
        // Three sleeves of the rod slide out of each other between the palm and the head.
        for(int k=0;k<3;k++){
            int n=k;var sleeve=f.Hub("Sleeve",default);SpUntil(sleeve,1.531f,0);
            sleeve.Animate=(p,t)=>{var a=hand();var b=Head(t)-d*.43f+SZ*.19f;p.Node.Position=a.Lerp(b,.17f+.33f*n);
                // Each sleeve runs out as far as the rod needs, so the arm and the head are never apart.
                float reach=Math.Max(.83f,a.DistanceTo(b)/1.71f);
                var way=(b-a).Normalized();p.Node.Basis=HcTurnTo(SX,way);p.Node.Scale=new Vector3(reach,1,1)*Math.Max(.001f,Ease(t,.291f,.447f)*(1-Ease(t,1.337f,1.517f)));};
            float r=.241f-.051f*k;
            TwoSolid(f,sleeve,"Iron sleeve",[TwoRing(-SX*.33f,SY,SZ,r*1.17f,r*1.17f,8),TwoRing(-SX*.23f,SY,SZ,r*1.17f,r*1.17f,8),TwoRing(-SX*.21f,SY,SZ,r,r,8),TwoRing(SX*.27f,SY,SZ,r,r,8),TwoRing(SX*.35f,SY,SZ,r*.83f,r*.83f,8)],TwoCastIron.Lightened(.04f*k),Surface.Masonry);
        }
        for(int k=0;k<8;k++){
            float at=.601f+.047f*k;int s=k%2*2-1;
            var puff=f.Light("Breath",default,.47f+.07f*k,TwoCream.Darkened(.25f),Surface.Smoke,.51f);Brief(puff,at,.411f,.27f);
            puff.Animate=(p,t)=>p.Node.Position=Head(at)+d*.9f-SZ*.2f+(side*s*.7f-d*.4f+SZ*.3f)*t*1.7f;
        }
        FuryReaction(c,m,.98f,.079f);HcBurst(c,HcWorld(m),.98f,4.1f,12);Quake(c,.98f,.061f,.17f);
        Brief(f.Light("Horn blow",q-d*.4f,3.57f,TwoDusk,Surface.Starburst,.89f),.949f,.257f,.3f);
        Slivers(f,q-d*.3f,side,1.93f,13,TwoCastIron.Lightened(.2f),.987f,.14f);
        TwoDrawn(f,c,m,.991f,.75f,.5f,TwoTide,()=>Head(1.2f)+d*.7f,.311f);
        TwoCoat(f,"two_ox",p=>p.Name.StartsWith("Iron")?0:p.Name=="Horn"?1:-1,(p,s,t)=>{
            s.SetShaderParameter("way",p.Name=="Iron sleeve"?SX:d);
            s.SetShaderParameter("heat",Ease(t,.351f,.937f)*(1-.8f*Ease(t,1.051f,1.451f)));
            s.SetShaderParameter("full",Ease(t,1.131f,1.367f));
        });
        TwoStrip(f);
        return .791f;
    }

    // ── Pounce. A wheel of star iron comes up out of its own mould, leaps and pens the foe inside its rim.
    float TwoMoonWheel(Casting c)
    {
        c.Beats(.553f,.791f,1.371f,2.697f);
        var f=DrillFloor(c,2.697f);int m=c.Marks[0];bool held=!TwoStudy!.Miss,awake=TwoStudy!.Awake;
        var d=TwoToward(c);var side=SZ.Cross(d);var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var q=HcChest(c,m);
        const float rad=1.19f;
        var birth=foot-x*2.43f+face*.67f;var away=foot+face*2.51f+x*.51f;
        TwoGround(f,"two_ground_harvest",1,birth,1.51f,1.51f,x,.02f,.961f,TwoSkyIron,TwoIce,6);
        TwoGround(f,"two_ground_harvest",1,held?foot:away,1.67f,1.67f,x,held?.907f:1.311f,2.647f,TwoSkyIron,TwoIce,held?8:6);
        var wheel=f.Hub("Wheel",default);SpUntil(wheel,2.573f,0);
        var strike=q+SZ*.83f;
        wheel.Animate=(p,t)=>{
            Vector3 at;float flat;
            if(t<.531f){at=birth+SZ*(-1.61f+2.93f*Ease(t,.091f,.471f));flat=0;}
            else if(t<.98f){float u=Ease(t,.531f,.98f);u=.35f*(t-.531f)/.449f+.65f*u*u;at=(birth+SZ*1.32f).Lerp(strike,u)+SZ*(.97f*Crest(u));flat=Ease(t,.571f,.941f);}
            else if(held){at=strike.Lerp(foot+SZ*.21f,Ease(t,.991f,1.137f))-SZ*1.07f*Ease(t,2.111f,2.531f);flat=1;}
            else{float u=Ease(t,.991f,1.467f);at=strike.Lerp(away+SZ*.21f,u)+SZ*(.77f*Crest(u))-SZ*1.07f*Ease(t,1.991f,2.431f);flat=1;}
            p.Node.Position=at;
            var stand=HcTurnTo(SZ,(face+x*.23f).Normalized());
            p.Node.Basis=stand.Orthonormalized().Slerp(Basis.Identity,flat)*new Basis(SZ,9.1f*Ease(t,.2f,1.107f)+t*.7f);
            if(!held&&t>.98f)p.Node.Basis=new Basis(x,.61f*Crest((t-.98f)/.49f))*p.Node.Basis;
        };
        for(int k=0;k<12;k++){
            float a=k*Mathf.Tau/12;var w=SX*MathF.Cos(a)+SY*MathF.Sin(a);var t0=SZ.Cross(w);
            TwoBlock(f,wheel,"Star rim",w*rad,t0,SZ,.337f,.171f,.137f,TwoSkyIron.Darkened(.03f*(k%3)),Surface.Masonry,.13f);
            TwoCut(f,wheel,"Star tooth",[w*(rad+.13f)+t0*.17f,w*(rad+.43f)+t0*.09f,w*(rad+.43f)-t0*.09f,w*(rad+.13f)-t0*.17f],SZ*.121f,TwoSkyIron,Surface.Masonry,.17f);
            On(f.Ovoid($"Moon {k:00}",w*rad+SZ*.137f,SZ,.237f,.171f,TwoCream,Surface.Mint),wheel);
        }
        FuryReaction(c,m,.98f,.077f);HcBurst(c,HcWorld(m),.98f,4.3f,13);Quake(c,held?1.13f:1.46f,.057f,.19f);
        Brief(f.Light("Star blow",q+SZ*.5f,3.61f,TwoIce,Surface.Starburst,.89f),.949f,.257f,.3f);
        Slivers(f,q+SZ*.4f,x,1.97f,13,TwoSkyIron.Lightened(.3f),.987f,.14f);
        if(awake){
            TwoDrawn(f,c,m,1.151f,.75f,.55f,TwoTide,()=>foot+SZ*.4f+face*rad,.231f);
            // Four moons leave the rim and carry the stolen bar home.
            for(int k=0;k<4;k++){
                float at=1.417f+.067f*k,b=k*.4f-.6f;var a0=foot+(face*MathF.Cos(b)+x*MathF.Sin(b))*rad+SZ*.41f;var home=HcChest(c,c.Who.Id);
                var moon=f.Ovoid("Stolen moon",a0,SZ,.311f,.311f,TwoTide,Surface.Mint);moon.StartAt=at;SpUntil(moon,at+.447f,0);
                moon.Animate=(p,t)=>{float u=Ease(t,0,.441f);p.Node.Position=a0.Lerp(home,u)+SZ*(1.03f*Crest(u));};
                Brief(f.Light("Moon home",home,1.31f,TwoTide,Surface.Corona,.71f),at+.431f,.223f,.3f);
            }
        }
        TwoCoat(f,"two_meteor",p=>p.Name.StartsWith("Star r")||p.Name=="Star tooth"?0:p.Name.StartsWith("Moon ")&&p.Parent==wheel?1:-1,(p,s,t)=>{
            int k=p.Name.StartsWith("Moon")?int.Parse(p.Name[^2..]):0;
            s.SetShaderParameter("id",(float)k);
            s.SetShaderParameter("lit",held?1-Ease(t,1.293f+.063f*k,1.353f+.063f*k):1-Ease(t,1.451f,1.571f));
            s.SetShaderParameter("strike",Ease(t,.931f,.98f)*(1-Ease(t,1.051f,1.411f)));
        });
        TwoStrip(f);
        return .791f;
    }

    // ── Cutting Hook. Two glass hooks on one axle. Each empties its venom into the cut that it makes.
    float TwoGlassHooks(Casting c)
    {
        c.Beats(.571f,.791f,1.411f,2.613f);
        var f=DrillFloor(c,2.613f);int m=c.Marks[0];bool held=!TwoStudy!.Miss;
        var d=TwoToward(c);var side=SZ.Cross(d);var face=HcCam(c);var x=SZ.Cross(face);var hand=TwoPalm(c);var q=HcChest(c,m);
        SocketLight(f,hand,.283f,.631f,TwoVenom);
        // Wound up twice, dragged through the foe at .98, thrown into reverse for the second hook at 1.2.
        float Turn(float t)=>-11.3f*(1-Ease(t,.331f,.98f))+.61f*Ease(t,.98f,1.063f)-3.75f*Ease(t,1.071f,1.2f)-.47f*Ease(t,1.2f,1.311f);
        var wheel=f.Hub("Axle",default);SpUntil(wheel,1.659f,0);
        Vector3 Seat(float t)=>hand().Lerp(q-d*1.21f+SZ*.1f,.83f*Ease(t,.789f,.96f)*(1-Ease(t,1.311f,1.519f)))+d*.13f+SZ*.11f;
        wheel.Animate=(p,t)=>{p.Node.Position=Seat(t);p.Node.Basis=new Basis(side,Turn(t));p.Node.Scale=Vector3.One*Math.Max(.001f,Ease(t,.287f,.519f)*(1-Ease(t,1.451f,1.643f)));};
        for(int k=0;k<9;k++){
            float a=k*Mathf.Tau/9;var w=d*MathF.Cos(a)+SZ*MathF.Sin(a);var t0=side.Cross(w);
            TwoBlock(f,wheel,"Black rim",w*.437f,t0,side,.171f,.071f,.123f,TwoInk,Surface.Masonry,.11f);
        }
        for(int k=0;k<3;k++){float a=k*2.0944f+.5f;var w=d*MathF.Cos(a)+SZ*MathF.Sin(a);TwoPart(f,wheel,"Black spoke",[w*.07f,w*.43f],side,'V',.067f,TwoInk,Surface.Masonry);}
        On(f.Ovoid("Vial heart",default,side,.33f,.39f,TwoVenom,Surface.Mint),wheel);
        for(int k=0;k<2;k++){
            float sgn=k==0?1:-1;Vector3 V(float a,float b)=>(d*a+SZ*b)*sgn;
            TwoPart(f,wheel,$"Vial {k}",TwoSmooth(18,V(.41f,.23f),V(.87f,.57f),V(1.39f,.51f),V(1.67f,.01f),V(1.43f,-.53f),V(1.03f,-.71f)),side,'F',.217f,TwoVenom,Surface.Mint);
            for(int j=0;j<2;j++){var o=V(.47f+.27f*j,.26f+.1f*j);var band=On(f.Add("Vial band",Shape.Torus,o,.41f-.03f*j,.41f-.03f*j,TwoGold,Surface.Bronze,Aim(V(.8f,.3f-.2f*j).Normalized())),wheel);band.Thickness=.14f;band.Segments=20;}
        }
        float[] hits=[.98f,1.2f];
        for(int h=0;h<2;h++){
            float at=hits[h];int n=h;
            FuryReaction(c,m,at,.043f+.017f*h);HcBurst(c,HcWorld(m),at,2.7f+.7f*h,7+3*h);
            Brief(f.Light("Hook cut",q+SZ*(.29f-.51f*h)+face*.4f,2.43f+.4f*h,TwoVenom,Surface.Starburst,.87f),at-.027f,.221f,.3f);
            // The venom that leaves the glass stays on the cut as a line of beads.
            for(int k=0;k<6;k++){
                float u=k/5f-.5f;var cut=q+face*.67f+x*u*1.07f*(h==0?1:-1)+SZ*(.23f-.37f*h+u*.67f);
                var bead=f.Ovoid("Venom bead",cut,SZ,.137f+.03f*(k%2),.23f,TwoVenom,Surface.Mint);float go=at+.021f*k;bead.StartAt=go;SpUntil(bead,held?1.931f+.031f*k:go+.391f,0);
                var low=cut with{Z=.05f};float stay=held?1.571f+.03f*k-go:.13f,end=held?.331f:.253f;
                bead.Animate=(p,t)=>{var from=Seat(at)+d*.7f;p.Node.Position=t<.083f?from.Lerp(cut,t/.083f):cut.Lerp(low,MathF.Pow(Math.Clamp((t-stay)/end,0,1),2));};
            }
        }
        if(held){
            TwoGround(f,"two_ground_harvest",0,HcFoot(c,m)+face*.67f,1.07f,.91f,x,1.543f,2.513f,TwoVenom,TwoLime,4);
        }else TwoGround(f,"two_ground_harvest",0,HcFoot(c,m)+face*.67f,1.07f,.91f,x,1.043f,1.931f,TwoVenom,TwoLime,4);
        TwoCoat(f,"two_vial",p=>p.Name is "Vial 0" or "Vial 1" or "Vial heart"?1:p.Name.StartsWith("Black")?0:-1,(p,s,t)=>{
            s.SetShaderParameter("fill",p.Name=="Vial 0"?1.1f-1.1f*Ease(t,.967f,1.091f):p.Name=="Vial 1"?1.1f-1.1f*Ease(t,1.187f,1.313f):1.1f-.7f*Ease(t,.98f,1.311f));
        });
        TwoStrip(f);
        return .791f;
    }

    // ── Thresh. A flail of two staves beats three times. If no blow was a critical one it beats again, paler.
    float TwoMapleFlail(Casting c)
    {
        c.Beats(.691f,.971f,2.113f,3.037f);
        var f=DrillFloor(c,3.037f);int m=c.Marks[0];bool again=!TwoStudy!.Off;
        var d=TwoToward(c);var side=SZ.Cross(d);var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var q=HcChest(c,m);
        float[] hits=again?[1.2f,1.42f,1.64f,1.97f]:[1.2f,1.42f,1.64f];
        SocketLight(f,TwoPalm(c),.283f,.753f,TwoStraw);
        float Since(float t)=>hits.Where(h=>h<=t).Select(h=>t-h).DefaultIfEmpty(9).Min();
        TwoGround(f,"two_ground_harvest",2,foot,1.87f,1.87f,x,.313f,2.947f,TwoStraw,TwoCream,9,(s,t)=>s.SetShaderParameter("run",Since(t)));
        // The staves hang in the air beside the foe, where the reaper has thrown them.
        var stand=foot-x*2.17f+SZ*2.27f+face*.21f;var body=TwoBody(c);
        float Beat(float t){float v=0;foreach(float h in hits)v=Math.Max(v,Ease(t,h-.097f,h)*(1-Ease(t,h+.029f,h+.121f)));return v;}
        float end=again?2.231f:1.951f;
        var staff=f.Hub("Hand staff",default);SpUntil(staff,end+.401f,0);
        staff.Animate=(p,t)=>{
            var from=body()+SZ*.3f;p.Node.Position=from.Lerp(stand,Ease(t,.351f,.691f)).Lerp(HcChest(c,c.Who.Id),Ease(t,end,end+.377f));
            float a=1.31f-1.37f*Beat(t)+.13f*MathF.Sin(t*5)*(1-Beat(t));
            p.Node.Basis=new Basis(face,-a+9.42f*Ease(t,.351f,.761f)*0)*HcTurnTo(SX,x);
            p.Node.Scale=Vector3.One*Math.Max(.001f,Ease(t,.307f,.551f)*(1-Ease(t,end+.151f,end+.383f)));
        };
        TwoPart(f,staff,"Maple",[-SX*.51f,SX*.37f+SZ*.03f,SX*1.27f],SY,'V',.107f,TwoMaple,Surface.Bark);
        foreach(float u in new[]{-.41f,-.11f,1.09f}){var knot=On(f.Add("Straw knot",Shape.Torus,SX*u,.31f,.31f,TwoStraw,Surface.Bronze,Aim(SX)),staff);knot.Thickness=.31f;knot.Segments=18;}
        var swing=On(f.Hub("Swingle joint",default),staff);
        swing.Animate=(p,t)=>{p.Node.Position=SX*1.41f;p.Node.Basis=new Basis(SY,(-1.93f+.27f*MathF.Sin(t*7))*(1-Beat(t+.011f))+.11f*Beat(t));};
        foreach(float u in new[]{-.07f,.07f}){var link=On(f.Add("Light link",Shape.Torus,SX*u,.27f,.27f,TwoGold,Surface.Mint,Aim(u<0?SY:SZ)),swing);link.Thickness=.23f;link.Segments=18;}
        TwoPart(f,swing,"Maple",[SX*.15f,SX*.71f-SZ*.03f,SX*1.43f],SY,'M',.151f,TwoMaple.Lightened(.09f),Surface.Bark);
        foreach(float u in new[]{.33f,1.27f}){var knot=On(f.Add("Straw knot",Shape.Torus,SX*u,.37f,.37f,TwoStraw,Surface.Bronze,Aim(SX)),swing);knot.Thickness=.27f;knot.Segments=18;}
        for(int h=0;h<hits.Length;h++){
            float at=hits[h];bool pale=h==3,crown=!again&&h==2;var hue=pale?TwoIce:TwoStraw;
            FuryReaction(c,m,at,crown?.093f:pale?.043f:.057f);HcBurst(c,HcWorld(m),at,crown?4.9f:pale?2.5f:3.3f,crown?15:8);Quake(c,at,crown?.071f:.037f,.13f);
            Brief(f.Light("Beat",q+SZ*.5f+face*.3f,crown?4.3f:2.77f,crown?TwoCream:hue,Surface.Starburst,.87f),at-.027f,.217f,.3f);
            Slivers(f,q+SZ*.3f,x.Rotated(SZ,h*.9f),1.7f,7,hue,at+.007f,.1f);
            // Every blow knocks one ear of lit grain out of the foe. It leaps to the front of the floor, stands there and goes down with it.
            var rest=(foot+x*((h-(hits.Length-1)*.5f)*.67f)+face*1.07f) with{Z=.41f};var ear=f.Hub(pale?"Ear pale":"Ear",default);ear.StartAt=at;float drop=2.411f+.047f*h-at;SpUntil(ear,at+drop+.347f,0);
            ear.Animate=(p,t)=>{
                float u=Math.Clamp((t-.007f)/.311f,0,1),down=Math.Clamp((t-drop)/.331f,0,1);p.Node.Position=(q+SZ*.3f).Lerp(rest,u)+SZ*(.87f*Crest(u)-1.3f*down*down);
                p.Node.Basis=new Basis(face,(1-u)*4).Scaled(Vector3.One*(crown?1.47f:1)*Math.Max(.001f,Ease(t,0,.083f)));
            };
            TwoSolid(f,ear,pale?"Grain pale":"Grain",[TwoRing(-SZ*.33f,x,face,.05f,.05f,8),TwoRing(-SZ*.17f,x,face,.151f,.137f,8),TwoRing(SZ*.09f,x,face,.171f,.151f,8),TwoRing(SZ*.31f,x,face,.087f,.077f,8),TwoRing(SZ*.47f,x,face,.01f,.01f,8)],hue,Surface.Mint);
            for(int k=-1;k<2;k++)TwoPart(f,ear,"Awn",[SZ*.27f+x*k*.07f,SZ*.57f+x*k*.17f,SZ*.81f+x*k*.31f],face,'V',.023f,hue,Surface.Mint);
        }
        TwoCoat(f,"two_flail",p=>p.Name=="Maple"?p.Parent==swing?1:0:p.Name.StartsWith("Grain")?2:-1,(p,s,t)=>{
            s.SetShaderParameter("beat",Math.Min(3,Since(t)*3.1f));s.SetShaderParameter("pale",p.Name=="Grain pale"?1f:again?Ease(t,1.711f,1.843f):0);
        });
        TwoStrip(f);
        return .971f;
    }

    // ── Split Chaff. Two blades of drawn grass rise either side of the foe and close through it. A shield is only a husk.
    float TwoRazorGrass(Casting c)
    {
        c.Beats(.743f,1.013f,1.753f,2.873f);
        var f=DrillFloor(c,2.873f);int m=c.Marks[0];bool husk=!TwoStudy!.Off;
        var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var q=HcChest(c,m);
        SocketLight(f,TwoPalm(c),.283f,.691f,TwoLime);
        for(int s=-1;s<=1;s+=2){
            int side=s;var root=foot+x*side*1.27f+face*.31f*side;
            TwoGround(f,"two_ground_harvest",3,root,1.13f,.61f,x,.241f,2.771f,TwoLime,TwoCream,6);
            for(int k=0;k<3;k++){
                // One long blade that cuts and two short ones that grow with it.
                int n=k;float tall=k==0?3.37f:1.37f-.31f*k,wide=k==0?.313f:.17f,lag=.047f*k;var seat=root+x*side*(k==0?0:.31f*k-.13f)+face*(k==0?0:.23f*(k*2-3));
                var blade=f.Hub("Grass",default);blade.Animate=(p,t)=>{
                    float up=Ease(t,.337f+lag,.713f+lag),down=Ease(t,2.071f+lag,2.527f+lag);
                    p.Node.Position=seat-SZ*(tall+.3f)*(1-up+down);
                    float lean=n==0?.31f*Ease(t,.671f,1.013f)-1.21f*Ease(t,1.063f,1.2f)+.77f*Ease(t,1.571f,2.003f):.27f*Ease(t,.6f,.9f)-.41f*Ease(t,1.1f,1.231f);
                    p.Node.Basis=new Basis(face,side*lean);
                };
                var line=TwoSmooth(14,-SZ*.27f,SZ*tall*.33f+x*side*.13f,SZ*tall*.71f+x*side*.09f,SZ*tall-x*side*.27f);
                TwoPlate(f,blade,n==0?"Razor":"Leaf",line,line.Select((_,i)=>wide*(.57f+.43f*MathF.Sin(MathF.PI*Math.Min(1,i/9f+.21f)))*MathF.Pow(1-i/14.7f,.41f)).ToArray(),face*side*-1,.061f,TwoGrassBlade,Surface.Mint);
            }
        }
        if(husk)for(int k=0;k<8;k++){
            // The shield as the reaper sees it: a dry husk with the grain standing inside.
            float a=k*Mathf.Tau/8+.39f;var way=x*MathF.Cos(a)+face*MathF.Sin(a);int s=MathF.Cos(a)<0?-1:1;int n=k;
            var shell=f.Hub("Husk",default);SpUntil(shell,2.431f,0);var land=(foot+x*s*(1.07f+.29f*(k%2))+face*(.31f*s+.21f*MathF.Sin(a))) with{Z=.13f};
            var seat=q-SZ*.21f+way*.71f;
            shell.Animate=(p,t)=>{
                float open=Ease(t,1.207f,1.571f+.013f*n);
                p.Node.Position=seat.Lerp(land,open)+SZ*(.61f*Crest(open)-.71f*Ease(t,1.931f+.017f*n,2.291f+.017f*n));
                p.Node.Basis=new Basis(face,-s*1.37f*open)*new Basis(SZ,.5f*open);p.Node.Scale=Vector3.One*Math.Max(.001f,Ease(t,.041f+.013f*n,.289f+.013f*n));
            };
            TwoPart(f,shell,"Shell plate",[-SZ*.97f-way*.27f,-SZ*.31f+way*.11f,SZ*.41f+way*.09f,SZ*1.11f-way*.41f],way,'Y',.391f,TwoChaff,Surface.Bark);
        }
        FuryReaction(c,m,1.2f,husk?.117f:.087f);HcBurst(c,HcWorld(m),1.2f,husk?5.3f:4.1f,husk?17:11);Quake(c,1.2f,.067f,.17f);
        Brief(f.Light("Scissor",q+face*.7f,husk?4.7f:3.3f,husk?TwoCream:TwoLime,Surface.Starburst,.91f),1.171f,.263f,.3f);
        foreach(int s in new[]{-1,1})Brief(f.Limb("Cut line",q-x*s*1.27f-SZ*.63f+face*.8f,q+x*s*1.27f+SZ*.63f+face*.8f,.091f,TwoCream,Surface.Plasma),1.187f,.213f,.3f);
        Slivers(f,q+face*.4f,x,2.1f,husk?17:9,husk?TwoChaff:TwoLime,1.207f,.15f);
        TwoCoat(f,"two_razor",p=>p.Name is "Razor" or "Leaf"?0:p.Name=="Shell plate"?1:-1,(p,s,t)=>{
            s.SetShaderParameter("sap",p.Name=="Shell plate"?Ease(t,1.571f,2.011f):Ease(t,.431f,.997f)*(1-Ease(t,1.783f,2.151f)));
            s.SetShaderParameter("keen",Ease(t,.967f,1.187f)*(1-Ease(t,1.281f,1.631f)));
        });
        TwoStrip(f);
        return 1.013f;
    }

    // ── Last Sheaf. The spirit of the field stands up round the foe as the last sheaf and its red band is pulled tight.
    float TwoCornIdol(Casting c)
    {
        c.Beats(.957f,1.273f,2.071f,3.127f);
        var f=DrillFloor(c,3.127f);int m=c.Marks[0];bool low=!TwoStudy!.Off,kill=TwoStudy!.Solo;
        var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var q=HcChest(c,m);var hue=low?TwoHarm:TwoStraw;
        SocketLight(f,TwoPalm(c),.007f,.411f,hue);
        DenTrail(f,HcFoot(c,c.Who.Id)+SZ*.16f,foot+SZ*.16f,x*.57f,hue,.171f,.287f,.97f);
        TwoGround(f,"two_ground_harvest",4,foot,1.97f,1.97f,x,.421f,3.041f,hue,TwoCream,10);
        TwoDrawn(f,c,m,1.6f,low?.4f:.9f,kill?0:low?.1f:.65f,TwoRed,()=>q,.27f);
        float Tight(float t)=>1.13f-.17f*Ease(t,1.231f,1.521f)+.09f*Ease(t,1.521f,1.567f)-.43f*Ease(t,1.571f,1.607f)+.11f*Ease(t,1.631f,1.813f);
        var sheaf=f.Hub("Sheaf",default);
        sheaf.Animate=(p,t)=>{
            p.Node.Position=foot-SZ*(3.41f*(1-Ease(t,.503f,1.017f))+3.67f*Ease(t,2.291f,2.813f));
            p.Node.Basis=new Basis(SZ,-1.9f*(1-Ease(t,.503f,1.231f))+.51f*Ease(t,1.571f,1.627f)).Scaled(new Vector3(Tight(t),Tight(t),1+.05f*MathF.Sin(t*5)));
        };
        for(int k=0;k<20;k++){
            float a=k*Mathf.Tau/20+.05f*(k%3);var w=x*MathF.Cos(a)+face*MathF.Sin(a);bool front=MathF.Sin(a)>.35f;float h=(front?1.83f:2.47f)+.17f*(k%3),lean=.1f*(k%2);
            var turn=SZ.Cross(w)*.27f;
            TwoPart(f,sheaf,"Stalk",TwoSmooth(8,w*(1.23f+lean)-SZ*.21f,w*.87f+turn*.4f+SZ*.51f,w*.67f+turn+SZ*1.03f,w*(.83f+lean)+turn*1.6f+SZ*1.51f,w*(1.07f+lean)+turn*2f+SZ*h),w,'V',.081f,TwoStraw.Darkened(.05f*(k%3)),Surface.Bark);
            var top=w*(1.07f+lean)+turn*2f+SZ*h;var up=(w*.37f+SZ).Normalized();var e1=SZ.Cross(w);var e2=up.Cross(e1);
            TwoSolid(f,sheaf,"Head",[TwoRing(top-up*.07f,e1,e2,.05f,.05f,6),TwoRing(top+up*.11f,e1,e2,.127f,.111f,6),TwoRing(top+up*.35f,e1,e2,.107f,.093f,6),TwoRing(top+up*.61f,e1,e2,.009f,.009f,6)],TwoChaff,Surface.Bark);
        }
        // The band: two turns of written ribbon and a knot whose ends whip round at the pull.
        for(int j=0;j<2;j++){
            var loop=Enumerable.Range(0,25).Select(i=>{float a=i*Mathf.Tau/24;return (x*MathF.Cos(a)+face*MathF.Sin(a))*.763f+SZ*(1.0f+.17f*j+.03f*MathF.Sin(a*3));}).ToArray();
            TwoPart(f,sheaf,"Band",loop,SZ,'U',.137f,TwoHarm,Surface.Bark);
        }
        On(f.Ovoid("Band knot",face*.87f+SZ*1.09f,x,.37f,.43f,TwoHarm,Surface.Bark),sheaf);
        foreach(int s in new[]{-1,1}){
            var tail=On(f.Hub("Tail",default),sheaf);tail.Animate=(p,t)=>{p.Node.Position=face*.91f+SZ*1.07f;p.Node.Basis=new Basis(face,s*(.23f*MathF.Sin(t*4)+1.27f*Crest((t-1.571f)/.33f)));};
            TwoPart(f,tail,"Band",TwoSmooth(8,default,x*s*.31f-SZ*.13f+face*.11f,x*s*.41f-SZ*.51f,x*s*.77f-SZ*.79f+face*.07f),face,'U',.113f,TwoHarm,Surface.Bark);
        }
        // Two eyes open between the stalks above the foe. They are the only face it has.
        foreach(int s in new[]{-1,1}){
            var eye=On(f.Hub("Eye",default),sheaf);eye.Animate=(p,t)=>{p.Node.Position=x*s*.37f+face*.43f+SZ*2.19f;p.Node.Scale=new Vector3(1,1,Math.Max(.01f,Ease(t,1.031f,1.171f)*(1-Ease(t,2.031f,2.203f))));};
            TwoCut(f,eye,"Lit eye",[x*s*-.17f-SZ*.07f,x*s*.03f-SZ*.11f,x*s*.23f+SZ*.09f,x*s*.01f+SZ*.07f],face*.07f,hue,Surface.Mint,.1f);
        }
        FuryReaction(c,m,1.6f,low?.121f:.083f);HcBurst(c,HcWorld(m),1.6f,low?5.3f:4.1f,low?17:11);Quake(c,1.6f,low?.093f:.061f,.23f);
        Brief(f.Light("Pull",q+face*.8f,low?4.7f:3.4f,hue,Surface.Starburst,.89f),1.567f,.277f,.3f);
        Slivers(f,q+SZ*.4f,x,2.3f,low?19:12,TwoStraw,1.607f,.13f);
        if(kill){
            var fall=Figures[m].CreateTween();fall.TweenInterval(c.Clock.Real(1.663f));fall.TweenCallback(Callable.From(()=>Play(m,"Death",1.917f,.047f)));
            int next=TwoStudy!.Foes.First(i=>i!=m);var to=HcChest(c,next);
            // What the sheaf took flies on to the healthiest foe that still stands.
            for(int k=0;k<9;k++){
                var a0=foot+SZ*(1.9f+.2f*(k%3))+x*(.21f*(k-4));float go=1.741f+.017f*k;var dart=f.Hub("Flying ear",default);dart.StartAt=go;SpUntil(dart,go+.347f,0);
                dart.Animate=(p,t)=>{float u=Math.Clamp(t/.341f,0,1);u*=u;var at=a0.Lerp(to,u)+SZ*(.93f*Crest(u))+face*.3f*MathF.Sin(k*2f)*Crest(u);p.Node.Position=at;p.Node.Basis=HcTurnTo(SZ,((to-a0).Normalized()+SZ*(1-2*u)).Normalized());};
                SpUntil(TwoSolid(f,dart,"Head",[TwoRing(-SZ*.13f,x,face,.04f,.04f,6),TwoRing(SZ*.03f,x,face,.141f,.121f,6),TwoRing(SZ*.29f,x,face,.111f,.1f,6),TwoRing(SZ*.61f,x,face,.01f,.01f,6)],TwoChaff,Surface.Bark),go+.341f,0);
            }
            FuryReaction(c,next,2.1f,.067f);HcBurst(c,HcWorld(next),2.1f,3.7f,12);Brief(f.Light("Second share",to+face*.4f,3.1f,TwoHarm,Surface.Starburst,.87f),2.071f,.247f,.3f);
        }
        TwoCoat(f,"two_idol",p=>p.Name=="Stalk"?0:p.Name=="Head"?1:p.Name is "Band" or "Band knot"?2:p.Name=="Lit eye"?3:-1,(p,s,t)=>{
            s.SetShaderParameter("grip",Ease(t,1.231f,1.587f)*(1-Ease(t,1.681f,2.071f)));s.SetShaderParameter("hunger",low?1f:0);
            s.SetShaderParameter("spent",p.Parent?.Name=="Flying ear"?0:Ease(t,1.871f,2.291f));
        });
        TwoStrip(f);
        return 1.273f;
    }

    // ── Winnow. A scarecrow stands up at a crossroads and opens its coat twice. The first wind takes, the second blunts.
    float TwoNightScarecrow(Casting c)
    {
        c.Beats(.841f,1.237f,2.189f,3.153f);
        var f=DrillFloor(c,3.153f);var face=HcCam(c);var x=SZ.Cross(face);
        var home=HcFoot(c,c.Who.Id);var feet=c.Marks.Select(m=>HcFoot(c,m)).ToArray();var goal=feet.Aggregate(Vector3.Zero,(a,b)=>a+b)/feet.Length;
        var d=(goal-home).Normalized();var side=SZ.Cross(d);var post=home+d*2.37f+side*1.13f;post.Z=0;
        SocketLight(f,TwoPalm(c),.007f,.373f,TwoLantern);DenTrail(f,home+SZ*.16f,post+SZ*.16f,face*.31f,TwoLantern,.083f,.171f,.91f);
        TwoGround(f,"two_ground_harvest",5,post,2.23f,2.23f,d,.167f,3.063f,TwoLantern,TwoCream,9);
        // Turned part of the way to the foes so that the lantern and the lining both show.
        var fore=(d*.63f+face*.77f).Normalized();var wide=SZ.Cross(fore);
        Vector3 V(float a,float up,float b)=>wide*a+SZ*up+fore*b;
        float Gust(float t)=>Math.Max(Ease(t,1.391f,1.571f)*(1-Ease(t,1.643f,1.789f)),Ease(t,1.811f,1.907f)*(1-Ease(t,1.989f,2.231f)));
        var man=f.Hub("Scarecrow",default);
        man.Animate=(p,t)=>{
            float back=Crest((t-1.13f)/.41f);
            p.Node.Position=post-SZ*(4.13f*(1-Ease(t,.253f,.827f))+4.31f*Ease(t,2.371f,2.881f));
            p.Node.Basis=new Basis(wide,-.17f*back+.21f*Gust(t))*new Basis(SZ,.09f*MathF.Sin(t*3.1f));
        };
        TwoPart(f,man,"Post",[V(0,-.3f,-.1f),V(.03f,1.3f,-.1f),V(0,2.93f,-.09f)],fore,'S',.123f,TwoOldWood,Surface.Bark);
        TwoPart(f,man,"Post",[V(-1.31f,2.21f,-.05f),V(0,2.33f,-.09f),V(1.31f,2.27f,-.05f)],fore,'S',.097f,TwoOldWood,Surface.Bark);
        // Head: a woven lantern with cut eyes and a cut mouth under a wide hat.
        TwoSolid(f,man,"Straw head",[TwoRing(V(0,2.47f,.03f),wide,fore,.23f,.21f,14),TwoRing(V(0,2.67f,.05f),wide,fore,.41f,.37f,14),TwoRing(V(0,2.93f,.05f),wide,fore,.45f,.41f,14),TwoRing(V(0,3.17f,.03f),wide,fore,.36f,.33f,14),TwoRing(V(0,3.29f,.01f),wide,fore,.17f,.16f,14)],TwoLantern,Surface.Bark,true);
        TwoSolid(f,man,"Straw hat",[TwoRing(V(0,3.19f,.03f),wide,fore,.83f,.77f,16),TwoRing(V(0,3.27f,.03f),wide,fore,.79f,.73f,16),TwoRing(V(0,3.31f,.01f),wide,fore,.36f,.34f,16),TwoRing(V(.03f,3.61f,-.03f),wide,fore,.27f,.25f,16),TwoRing(V(.11f,3.83f,-.11f),wide,fore,.05f,.05f,16)],TwoChaff,Surface.Bark);
        foreach(int s in new[]{-1,1})TwoCut(f,man,"Cut eye",[V(s*.07f,2.89f,.43f),V(s*.27f,2.87f,.4f),V(s*.23f,3.07f,.38f)],fore*.047f,TwoGold,Surface.Mint,.07f);
        TwoCut(f,man,"Cut mouth",[V(-.23f,2.71f,.4f),V(-.09f,2.63f,.44f),V(.09f,2.63f,.44f),V(.23f,2.71f,.4f),V(.11f,2.73f,.44f),V(-.11f,2.73f,.44f)],fore*.047f,TwoGold,Surface.Mint,.07f);
        // The coat: a back and two fronts on hinges at the shoulders.
        TwoSolid(f,man,"Night coat",[[V(-.61f,2.29f,-.17f),V(.61f,2.29f,-.17f),V(.57f,2.29f,-.29f),V(-.57f,2.29f,-.29f)],[V(-.57f,1.39f,-.23f),V(.57f,1.39f,-.23f),V(.55f,1.39f,-.37f),V(-.55f,1.39f,-.37f)],[V(-.81f,.51f,-.27f),V(.81f,.51f,-.27f),V(.79f,.51f,-.43f),V(-.79f,.51f,-.43f)]],TwoInk,Surface.Bark);
        foreach(int s in new[]{-1,1}){
            TwoSolid(f,man,"Night sleeve",[TwoRing(V(s*.47f,2.31f,-.06f),fore,SZ,.23f,.25f,8),TwoRing(V(s*.89f,2.25f,-.05f),fore,SZ,.24f,.31f,8),TwoRing(V(s*1.23f,2.17f,-.05f),fore,SZ,.27f,.39f,8)],TwoInk,Surface.Bark);
            for(int k=0;k<5;k++)TwoPart(f,man,"Straw hand",[V(s*1.19f,2.23f,-.05f),V(s*1.47f,2.25f+.07f*(k-2),.03f*(k-2)),V(s*1.71f,2.19f+.15f*(k-2),.07f*(k-2))],fore,'V',.037f,TwoStraw,Surface.Bark);
            var flap=On(f.Hub("Flap",default),man);
            flap.Animate=(p,t)=>{p.Node.Position=V(s*.59f,0,-.13f);p.Node.Basis=new Basis(SZ,-s*(.13f+1.83f*Gust(t)+.07f*MathF.Sin(t*6+s)));};
            // Hinged on the outer edge, so the lining swings into view.
            Vector3 F(float a,float up,float b)=>wide*-s*a+SZ*up+fore*b;
            TwoSolid(f,flap,"Night coat",[[F(0,2.29f,0),F(.51f,2.27f,.27f),F(.51f,2.27f,.35f),F(0,2.29f,.09f)],[F(0,1.39f,0),F(.61f,1.35f,.31f),F(.61f,1.35f,.4f),F(0,1.39f,.09f)],[F(.0f,.51f,0),F(.79f,.43f,.41f),F(.79f,.43f,.51f),F(0,.51f,.09f)]],TwoInk,Surface.Bark);
        }
        // Two winds of lit chaff. Each piece leaves the coat, crosses the line and is gone behind it.
        for(int g=0;g<2;g++)for(int k=0;k<34;k++){
            int n=k,wave=g;float hit=g==0?1.6f:1.93f;float go=hit-.217f+.0061f*k;float lane=(k*.618f%1-.5f)*4.7f;
            var a0=post+V((k%5-2)*.17f,1.1f+.21f*(k%6),.1f);var b0=goal+side*lane+SZ*(.5f+.31f*(k%7))+d*2.3f;
            var chaff=f.Hub("Chaff",default);chaff.StartAt=go;SpUntil(chaff,go+.513f,0);
            var lie=b0 with{Z=-.07f};
            chaff.Animate=(p,t)=>{float u=t/.507f;p.Node.Position=a0.Lerp(b0,u).Lerp(a0.Lerp(lie,u),u*u*u)+SZ*(.41f*MathF.Sin(u*9+n)*(1-u))+side*.3f*MathF.Sin(u*7+n*2)*u;p.Node.Basis=new Basis((side+SZ*.3f*(n%3)).Normalized(),t*21+n);};
            SpUntil(TwoPart(f,chaff,"Husk leaf",[-side*.17f,SZ*.05f,side*.19f],SZ,'Y',.071f+.021f*(k%3),wave==0?TwoStraw:TwoNightField,Surface.Mint),go+.507f,0);
        }
        int i0=0;
        foreach(int m in c.Marks){
            int n=i0++;var q=HcChest(c,m);bool blunt=!TwoStudy!.Miss||m==c.Marks[0],boon=!TwoStudy!.Off;
            foreach(float at in new[]{1.6f,1.93f}){
                FuryReaction(c,m,at,.041f);HcBurst(c,HcWorld(m),at,2.7f,8);
                Brief(f.Light("Wind blow",q+face*.4f,2.67f,at<1.7f?TwoStraw:TwoNightField,Surface.Starburst,.87f),at-.029f,.223f,.3f);
            }
            if(boon){
                // A blessing stands over the foe until the first wind lifts it off and carries it away.
                var crown=HcCrown(c,m)+SZ*1.03f;var off=f.Hub("Lifted boon",default);off.StartAt=1.6f;SpUntil(off,2.013f,0);
                off.Animate=(p,t)=>{float u=t/.413f;p.Node.Position=crown+d*2.7f*u*u+SZ*(.9f*u-1.1f*u*u);p.Node.Basis=new Basis(side,t*7).Scaled(Vector3.One*(1-.6f*u));};
                for(int k=0;k<4;k++){float a=k*1.5708f+.785f;var w=x*MathF.Cos(a)+SZ*MathF.Sin(a);SpUntil(TwoPart(f,off,"Boon shard",[w*.21f,w*.43f+x*.05f],face,'X',.091f,TwoGood,Surface.Mint),2.009f,0);}
            }
        }
        TwoCoat(f,"two_scare",p=>p.Name is "Night coat" or "Night sleeve"?0:p.Name is "Straw head" or "Straw hat" or "Straw hand"?1:p.Name is "Cut eye" or "Cut mouth"?2:p.Name=="Post"?3:p.Name=="Husk leaf"?4:-1,(p,s,t)=>{
            s.SetShaderParameter("wake",Ease(t,.551f,.967f)*(1-Ease(t,2.247f,2.611f)));s.SetShaderParameter("gust",Gust(t));
        });
        TwoStrip(f);
        return 1.237f;
    }

    // ── Backspin. Sails open on the reaper's back, keep each blow of a flurry and turn back to return them as one.
    float TwoBackSails(Casting c)
    {
        c.Beats(.871f,1.273f,2.017f,3.107f);
        var f=DrillFloor(c,3.107f);var face=HcCam(c);var x=SZ.Cross(face);int m=c.Marks[0],own=c.Who.Id;bool awake=TwoStudy!.Awake;
        var body=HcChest(c,own);var q=HcChest(c,m);var d=((q-body) with{Z=0}).Normalized();
        var hubAt=body+SZ*1.01f-d*.41f+face*.17f;const float len=1.87f;
        var fore=(face*.86f+d*.37f+SZ*.27f).Normalized();var wide=SZ.Cross(fore).Normalized();var rise=fore.Cross(wide);
        float[] blows=[.391f,.561f,.731f];
        // Each blow pushes the wheel on a quarter turn. The return runs it backwards through all of them.
        float Spin(float t)=>.5f*blows.Sum(b=>Ease(t,b,b+.147f))*3.1416f+.31f*Ease(t,1.031f,1.271f)-10.3f*Ease(t,1.283f,1.6f)-1.9f*Ease(t,1.6f,2.203f);
        var wheel=f.Hub("Sail wheel",default);SpUntil(wheel,2.787f,0);
        wheel.Animate=(p,t)=>{p.Node.Position=hubAt;p.Node.Basis=new Basis(fore,Spin(t));p.Node.Scale=Vector3.One*Math.Max(.001f,Ease(t,.031f,.337f)*(1-Ease(t,2.437f,2.771f)));};
        SocketLight(f,TwoPalm(c),.007f,.331f,TwoDusk);
        TwoSolid(f,wheel,"Boss",[TwoRing(-fore*.17f,wide,rise,.23f,.23f,8),TwoRing(fore*.05f,wide,rise,.31f,.31f,8),TwoRing(fore*.21f,wide,rise,.17f,.17f,8)],TwoOldWood,Surface.Bark);
        for(int k=0;k<4;k++){
            float a=k*1.5708f+.39f;var w=wide*MathF.Cos(a)+rise*MathF.Sin(a);var t0=fore.Cross(w);
            // Sails furl along the arm at first and unroll as the wheel opens.
            TwoPart(f,wheel,"Spar",[w*.17f,w*.97f,w*len],fore,'S',.067f,TwoOldWood,Surface.Bark);
            for(int j=0;j<4;j++)TwoPart(f,wheel,"Spar",[w*(.51f+.41f*j)-t0*.07f,w*(.51f+.41f*j)+t0*.59f],fore,'S',.035f,TwoOldWood,Surface.Bark);
            TwoSolid(f,wheel,$"Sail {k}",[
                [w*.47f+t0*.03f-fore*.02f,w*.47f+t0*.57f-fore*.02f,w*.47f+t0*.57f+fore*.03f,w*.47f+t0*.03f+fore*.03f],
                [w*1.13f+t0*.03f+fore*.09f,w*1.13f+t0*.61f+fore*.11f,w*1.13f+t0*.61f+fore*.16f,w*1.13f+t0*.03f+fore*.14f],
                [w*len*.97f+t0*.03f-fore*.02f,w*len*.97f+t0*.55f-fore*.02f,w*len*.97f+t0*.49f+fore*.03f,w*len*.97f+t0*.03f+fore*.03f]],TwoCanvas,Surface.Bark);
        }
        for(int k=0;k<3;k++){
            // A blow comes in, lodges in a sail and rides it.
            int n=k;float at=blows[k];float a=k*1.5708f+.39f+.31f;Vector3 seat=(wide*MathF.Cos(a)+rise*MathF.Sin(a))*1.23f+fore*.21f;
            var bolt=f.Hub("Blow",default);bolt.StartAt=at-.171f;SpUntil(bolt,1.337f,0);
            bolt.Animate=(p,t)=>{t+=at-.171f;var held=hubAt+new Basis(fore,Spin(t))*seat;p.Node.Position=t<at?q.Lerp(held,(t-at+.171f)/.171f)+SZ*.3f*Crest((t-at+.171f)/.171f):held.Lerp(hubAt+d*.7f+fore*.3f,Ease(t,1.191f,1.327f));p.Node.Basis=new Basis(fore,t*5+n);};
            SpUntil(TwoShard(f,bolt,"Ember blow",-d*.27f,d*.29f,.151f,5,TwoDusk,Surface.Masonry,.6f,.4f),1.331f,0);
            FuryReaction(c,own,at,.021f);Brief(f.Light("Caught",hubAt+seat,1.67f,TwoDusk,Surface.Starburst,.81f),at-.021f,.197f,.3f);
        }
        if(awake){
            // Haste is stripped before the return lands.
            var crown=HcCrown(c,m)+SZ*1.03f;
            for(int k=0;k<5;k++){var chip=f.Ovoid("Lost haste",crown,x,.21f,.31f,TwoGood,Surface.Mint);float go=1.197f+.013f*k;chip.StartAt=go;SpUntil(chip,go+.283f,0);var to=hubAt+d*.9f;chip.Animate=(p,t)=>{float u=Ease(t,0,.279f);p.Node.Position=(crown+x*.17f*(n5(k))).Lerp(to,u)+SZ*.4f*Crest(u);};}
            static float n5(int k)=>k-2;
        }
        // The three blows leave as one.
        var shot=f.Hub("Returned blow",default);shot.StartAt=1.317f;SpUntil(shot,1.607f,0);var mouth=hubAt+d*.7f+fore*.3f;
        shot.Animate=(p,t)=>{float u=Math.Clamp(t/.283f,0,1);p.Node.Position=mouth.Lerp(q,u)+SZ*.41f*Crest(u);p.Node.Basis=new Basis(d,t*23);};
        for(int k=0;k<3;k++){var w=SZ.Rotated(d,k*2.0944f);SpUntil(TwoShard(f,shot,"Ember blow",-d*.67f+w*.31f,d*.71f+w*.05f,.237f,5,TwoDusk,Surface.Masonry,.6f,.4f),1.603f,0);}
        for(int k=1;k<7;k++)Brief(f.Light("Back trail",mouth.Lerp(q,k/7f)+SZ*.41f*Crest(k/7f),1.01f,TwoDusk,Surface.Spark,.83f),1.317f+.04f*k,.317f,.5f);
        FuryReaction(c,m,1.6f,.087f);HcBurst(c,HcWorld(m),1.6f,4.3f,14);Quake(c,1.6f,.053f,.17f);
        Brief(f.Light("Returned",q+face*.4f,3.67f,TwoDusk,Surface.Starburst,.89f),1.571f,.263f,.3f);
        Slivers(f,q,x,1.97f,15,TwoDusk,1.607f,.14f);
        TwoDrawn(f,c,m,1.6f,.6f,.45f,TwoTide,()=>body,.491f);
        Brief(f.Light("Bar home",body,1.71f,TwoTide,Surface.Corona,.71f),2.031f,.293f,.3f);
        TwoCoat(f,"two_vane",p=>p.Name.StartsWith("Sail ")&&!p.Name.StartsWith("Sail w")?0:p.Name is "Spar" or "Boss"?1:p.Name=="Ember blow"?2:-1,(p,s,t)=>{
            int k=p.Name.StartsWith("Sail")?p.Name[^1]-'0':3;s.SetShaderParameter("id",(float)k);
            s.SetShaderParameter("held",k<3?Ease(t,blows[k],blows[k]+.067f)*(1-Ease(t,1.211f+.031f*k,1.351f)):0);
            s.SetShaderParameter("give",Ease(t,1.211f,1.311f)*(1-Ease(t,1.361f,1.671f)));
        });
        TwoStrip(f);
        return 1.273f;
    }
}
