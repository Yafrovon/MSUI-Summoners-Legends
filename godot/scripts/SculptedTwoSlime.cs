using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Alchemist Slime. It drank a laboratory and the laboratory still works inside it. What it sends out are the old signs
// of that craft, each made of the substance it stood for.
public partial class Valley
{
    static readonly Color TwoMercury=new("b9c8ff"),TwoStillBrass=new("e2a64c"),TwoVitriol=new("86ff5e"),TwoRoyalAmber=new("ff9a35"),TwoEggFire=new("ff7430"),TwoSpring=new("a5efff"),TwoLionGreen=new("3fe37d"),TwoLastGold=new("ffe6a0"),TwoOilHue=new("7d62ff"),TwoLeadSkin=new("6d7480");
    // Turns a part built along x so that it points along a path and keeps its back up.
    static Basis TwoAlong(Vector3 along,Vector3 up)
    {
        along=along.LengthSquared()<1e-8f?SX:along.Normalized();var side=up.Cross(along);side=side.LengthSquared()<1e-6f?SY:side.Normalized();
        return new Basis(along,side,along.Cross(side).Normalized());
    }

    // ── Hex. Quicksilver that has learned to be a snake. It closes on its own tail round the foe and the ring tightens.
    float TwoQuickRing(Casting c)
    {
        c.Beats(.431f,.877f,1.471f,2.353f);
        var f=DrillFloor(c,2.353f);int m=c.Marks[0],own=c.Who.Id;bool held=!TwoStudy!.Miss;var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);var home=HcChest(c,own)+SZ*.31f;
        SocketLight(f,()=>home,.007f,.271f,TwoMercury);
        const int links=20;const float gap=.317f,ring=links*gap/Mathf.Tau;float reach=home.DistanceTo(q);
        var flat=(face*.87f+SZ*.41f).Normalized();
        float Radius(float t)=>ring-.47f*Ease(t,.951f,1.05f)+.31f*Ease(t,1.171f,1.531f);
        Vector3 Loop(float a,float t)=>q+(x*MathF.Cos(a)+flat*MathF.Sin(a))*Radius(t)-SZ*.07f;
        // One road for the whole body: out over the lawn, round the foe and home again. Every link keeps its place on it.
        float leaveAt=reach+Mathf.Tau*ring*1.93f;
        Vector3 Road(float s,float t){
            if(s<=0)return home;
            if(s<reach){float u=s/reach;return home.Lerp(Loop(2.9f,t),u)+SZ*(.91f*Crest(u))+face*(.37f*MathF.Sin(s*2.1f)*Crest(u));}
            if(s<leaveAt)return Loop(2.9f+(s-reach)/ring,t);
            float v=Math.Clamp((s-leaveAt)/reach,0,1);return Loop(2.9f+(leaveAt-reach)/ring,t).Lerp(home,v)+SZ*(1.31f*Crest(v))-face*(.31f*MathF.Sin(v*8)*Crest(v));
        }
        float Front(float t)=>(reach+links*gap)*Ease(t,.131f,.947f)+Mathf.Tau*ring*.93f*Ease(t,1.071f,1.731f)+(reach+links*gap+.3f)*Ease(t,1.613f,2.241f);
        for(int k=0;k<links;k++){
            float back=k*gap;var link=f.Hub($"Quick link {k}",default);link.StartAt=.131f;SpUntil(link,2.247f,0);
            link.Animate=(p,t)=>{t+=.131f;float s=Front(t)-back;var at=Road(s,t);p.Node.Position=at;p.Node.Basis=TwoAlong(Road(s+.09f,t)-Road(s-.09f,t),SZ+face*.2f);p.Node.Scale=Vector3.One*Math.Max(.02f,Ease(s,0,.31f)*(1-Ease(s,leaveAt+reach-.41f,leaveAt+reach)));};
            float r=k==0?.27f:.231f*(1-.71f*MathF.Pow(k/(float)links,2.3f));
            Vector3[] R(float u,float w)=>TwoRing(SX*u,SY,SZ,w,w*.87f,10);
            if(k>0){
                TwoSolid(f,link,"Quick body",[R(-.23f,r*.71f),R(-.09f,r),R(.09f,r*1.03f),R(.23f,r*.81f)],TwoMercury,Surface.Bronze,true);
                if(k%2==1&&k<links-3)TwoShard(f,link,"Quick fin",SZ*r*.6f-SX*.05f,SZ*(r+.21f)-SX*.19f,.071f,5,TwoMercury,Surface.Mint,.3f,0);
            }else{
                TwoSolid(f,link,"Quick body",[R(-.23f,.19f),R(-.03f,.29f),R(.19f,.31f),R(.41f,.19f),R(.53f,.07f)],TwoMercury,Surface.Bronze,true);
                foreach(int s in new[]{-1,1}){On(f.Ovoid("Quick eye",SX*.21f+SY*s*.23f+SZ*.13f,SX,.131f,.17f,TwoVitriol,Surface.Mint),link);TwoPart(f,link,"Quick horn",TwoSmooth(8,SX*.03f+SY*s*.17f+SZ*.17f,-SX*.17f+SY*s*.29f+SZ*.37f,-SX*.43f+SY*s*.33f+SZ*.41f),SZ,'F',.067f,TwoMercury,Surface.Bronze);}
            }
        }
        FuryReaction(c,m,1.05f,.057f);HcBurst(c,HcWorld(m),1.05f,3.2f,10);Quake(c,1.05f,.029f,.11f);
        Brief(f.Light("Ring shuts",q+face*.5f,2.71f,TwoMercury,Surface.Starburst,.87f),1.021f,.241f,.3f);Slivers(f,q+face*.3f,x,1.47f,12,TwoMercury,1.053f,.12f);
        if(held){
            // Where the ring pressed, the silver goes green and weeps.
            for(int k=0;k<7;k++){
                float a=k*.8976f+.3f,go=1.131f+.037f*k;int n=k;var tear=f.Hub("Green tear",default);tear.StartAt=go;SpUntil(tear,go+.613f,0);var w=x*MathF.Cos(a)+flat*MathF.Sin(a);
                tear.Animate=(p,t)=>{p.Node.Position=q+w*(.59f+.1f*t)-SZ*(.1f+1.9f*t*t);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,0,.13f)*(1-Ease(t,.471f,.607f)));p.Node.Basis=new Basis(SZ,t*3+n);};
                TwoShard(f,tear,"Tear",-SZ*.13f,SZ*.29f,.121f,8,TwoVitriol,Surface.Mint,.25f,0);
            }
        }
        TwoCoat(f,"two_quicksilver",p=>p.Name is "Quick body" or "Quick horn" or "Quick fin"?0:p.Name is "Quick eye"?1:p.Name=="Tear"?2:-1,(p,s,t)=>{
            s.SetShaderParameter("along",p.Parent!.Name.StartsWith("Quick link ")&&int.TryParse(p.Parent.Name["Quick link ".Length..],out int no)?no*.317f:0);s.SetShaderParameter("green",held?Ease(t,1.043f,1.371f):0);s.SetShaderParameter("shut",Ease(t,1.021f,1.05f)*(1-Ease(t,1.113f,1.371f)));
        });
        TwoStrip(f);
        return .877f;
    }

    // ── Blight. A still with a storm in its belly and a long beak for every foe. What it drips sets hard over the heart.
    float TwoWeepingStill(Casting c)
    {
        c.Beats(.643f,.891f,1.713f,2.671f);
        var f=DrillFloor(c,2.671f);var face=HcCam(c);var x=SZ.Cross(face);int proof=TwoStudy!.Miss?c.Marks[0]:int.MinValue;
        var mid=c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;mid.Z=0;var stand=mid-(face with{Z=0}).Normalized()*.47f;var home=HcChest(c,c.Who.Id);
        SocketLight(f,()=>home,.007f,.217f,TwoVitriol);DenTrail(f,home,stand+SZ*.3f,SZ*1.7f,TwoVitriol,.051f,.171f,.87f);
        TwoGround(f,"two_ground_still",0,stand,1.73f,1.19f,x,.193f,2.553f,TwoStillBrass,TwoVitriol,8,(s,t)=>s.SetShaderParameter("run",Ease(t,.431f,.791f)*(1-Ease(t,1.913f,2.171f))));
        var still=f.Hub("Still",default);still.Animate=(p,t)=>{float up=Ease(t,.257f,.617f),down=Ease(t,1.957f,2.431f);p.Node.Position=stand-SZ*(3.9f*(1-up)+4.1f*down);p.Node.Basis=new Basis(x,.023f*MathF.Sin(t*19)*Ease(t,.591f,.931f)*(1-Ease(t,1.05f,1.371f)));};
        Vector3[] R(float r,float z)=>TwoRing(SZ*z,x,face,r,r,20);
        TwoSolid(f,still,"Still belly",[R(.13f,.41f),R(.53f,.51f),R(.81f,.83f),R(.79f,1.17f),R(.51f,1.51f),R(.27f,1.73f),R(.25f,1.93f)],TwoVitriol,Surface.Mint,true);
        TwoSolid(f,still,"Still head",[R(.27f,1.91f),R(.47f,2.01f),R(.51f,2.21f),R(.37f,2.43f),R(.09f,2.53f)],TwoVitriol,Surface.Mint,true);
        TwoShard(f,still,"Still brass",SZ*2.49f,SZ*2.93f,.11f,6,TwoStillBrass,Surface.Bronze,.27f,0);
        foreach(var (r,z) in new[]{(.83f,.99f),(.29f,1.89f)})TwoPart(f,still,"Still brass",Enumerable.Range(0,25).Select(k=>x*(r*MathF.Cos(k*.2618f))+face*(r*MathF.Sin(k*.2618f))+SZ*z).ToArray(),SZ,'J',.057f,TwoStillBrass,Surface.Bronze);
        for(int k=0;k<3;k++){float a=k*2.0944f+.52f;var w=x*MathF.Cos(a)+face*MathF.Sin(a);TwoPart(f,still,"Still brass",TwoSmooth(10,w*.83f+SZ*.97f,w*1.07f+SZ*.61f,w*.87f+SZ*.21f,w*1.17f-SZ*.03f),SZ.Cross(w),'J',.079f,TwoStillBrass,Surface.Bronze);}
        for(int i=0;i<c.Marks.Length;i++){
            int m=c.Marks[i];var q=HcChest(c,m);bool sealed_=m!=proof;var tip=q+SZ*1.31f+face*.11f;var way=(tip-stand) with{Z=0};
            var pipe=TwoSmooth(18,SZ*2.17f+way*.13f,SZ*2.59f+way*.31f,SZ*2.63f+way*.63f,SZ*(tip.Z+.37f)+way*.93f,SZ*tip.Z+way);
            TwoPart(f,still,"Still beak",pipe,SZ.Cross(way).Normalized(),'F',.217f,TwoVitriol,Surface.Mint);TwoPart(f,still,"Still brass",Enumerable.Range(0,13).Select(k=>pipe[5]+(SZ*MathF.Cos(k*.5236f)+SZ.Cross(way).Normalized()*MathF.Sin(k*.5236f))*.19f).ToArray(),way.Normalized(),'J',.047f,TwoStillBrass,Surface.Bronze);
            var drop=f.Hub("Still drop",default);drop.StartAt=.771f+.011f*i;SpUntil(drop,1.057f,0);float hang=drop.StartAt;
            drop.Animate=(p,t)=>{t+=hang;float u=Math.Clamp((t-.891f)/.159f,0,1);p.Node.Position=(tip-SZ*.13f).Lerp(q+face*.31f,u*u);p.Node.Scale=new Vector3(1,1,1+.5f*u)*Math.Max(.05f,Ease(t,hang,.891f));};
            TwoShard(f,drop,"Heavy drop",-SZ*.23f,SZ*.41f,.211f,10,TwoVitriol,Surface.Mint,.27f,0);
            FuryReaction(c,m,1.05f,.047f);HcBurst(c,HcWorld(m),1.05f,3.1f,9);Slivers(f,q+face*.3f,x,1.31f,11,TwoVitriol,1.053f,.12f);Brief(f.Light("Drop lands",q+face*.4f,2.47f,TwoVitriol,Surface.Starburst,.83f),1.023f,.237f,.3f);
            if(sealed_){
                // The drop spreads into a lid of lead with a green eye that closes.
                var lid=f.Hub("Lead seat",default);lid.StartAt=1.053f;SpUntil(lid,2.277f,0);var seat=q+face*.43f;int n=i;
                lid.Animate=(p,t)=>{t+=1.053f;float go=Ease(t,2.031f,2.271f);p.Node.Position=seat-SZ*(1.7f*go*go);p.Node.Basis=new Basis(face,.21f*(n%2==0?1:-1)+go*2.1f);p.Node.Scale=Vector3.One*Math.Max(.05f,Ease(t,1.053f,1.157f)*(1-.8f*go));};
                TwoCut(f,lid,"Lead lid",Enumerable.Range(0,13).Select(k=>{float a=k*Mathf.Tau/13;return x*(MathF.Cos(a)*(.43f+.05f*(k%3)))+SZ*(MathF.Sin(a)*(.41f+.04f*(k%2)));}).ToArray(),face*.15f,TwoLeadSkin,Surface.Bronze,.05f);
                foreach(int s in new[]{-1,1})TwoPart(f,lid,"Lead strap",TwoSmooth(8,(x*s-SZ)*.37f+face*.1f,face*.19f,(-x*s+SZ)*.37f+face*.1f),face,'J',.061f,TwoLeadSkin,Surface.Bronze);
                On(f.Ovoid("Lead eye",face*.17f,face,.23f,.11f,TwoVitriol,Surface.Mint),lid);
            }
        }
        Quake(c,1.05f,.041f,.13f);
        TwoCoat(f,"two_still",p=>p.Name is "Still belly" or "Still head"?0:p.Name=="Still beak"?1:p.Name=="Still brass"?2:p.Name is "Heavy drop" or "Lead eye"?3:p.Name is "Lead lid" or "Lead strap"?4:-1,(p,s,t)=>{
            s.SetShaderParameter("boil",Ease(t,.471f,.851f)*(1-.9f*Ease(t,1.311f,1.891f)));s.SetShaderParameter("run",Ease(t,.671f,.911f)*(1-Ease(t,1.217f,1.671f)));
        });
        TwoStrip(f);
        return .891f;
    }

    // ── Dissolve. Royal water, the one that eats gold. It stands up round the foe as a crown and shuts.
    float TwoRoyalWater(Casting c)
    {
        c.Beats(.621f,.931f,1.531f,2.617f);
        var f=DrillFloor(c,2.617f);int m=c.Marks[0],own=c.Who.Id;bool held=!TwoStudy!.Miss,gilded=!TwoStudy!.Off;var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;var home=HcChest(c,own);
        SocketLight(f,()=>home,.007f,.217f,TwoRoyalAmber);DenTrail(f,home,foot+SZ*.1f,SZ*1.9f,TwoRoyalAmber,.051f,.187f,.81f);
        TwoGround(f,"two_ground_still",1,foot,1.89f,1.27f,x,.207f,2.511f,TwoRoyalAmber,TwoLastGold,7,(s,t)=>s.SetShaderParameter("run",gilded?Ease(t,.691f,1.037f):0));
        const int points=11;const float wide=1.17f;
        float Height(float t)=>Ease(t,.337f,.691f)-Ease(t,1.913f,2.357f);
        var wall=f.Hub("Crown wall seat",default);wall.StartAt=.317f;SpUntil(wall,2.371f,0);wall.Animate=(p,t)=>{t+=.317f;p.Node.Position=foot+SZ*(-.87f+.87f*Height(t));p.Node.Basis=new Basis(SZ,.31f*t);};
        Vector3[] Hoop(float r,float z,float wave)=>Enumerable.Range(0,44).Select(k=>{float a=k*Mathf.Tau/44;return SX*(r*MathF.Cos(a))+SY*(r*MathF.Sin(a))+SZ*(z+wave*MathF.Cos(a*points));}).ToArray();
        TwoSolid(f,wall,"Royal wall",[Hoop(wide-.03f,-.13f,0),Hoop(wide+.11f,.31f,.05f),Hoop(wide+.23f,.61f,.17f),Hoop(wide+.13f,.59f,.17f),Hoop(wide-.01f,.29f,.05f),Hoop(wide-.13f,-.13f,0)],TwoRoyalAmber,Surface.Mint,true);
        for(int k=0;k<points;k++){
            float a=k*Mathf.Tau/points;int n=k;var tongue=f.Hub("Crown seat",default);tongue.StartAt=.401f+.011f*(k*4%points);SpUntil(tongue,2.351f,0);float at=tongue.StartAt;float tall=1.07f+.23f*(k%3==0?1:k%2*.4f);
            tongue.Animate=(p,t)=>{
                t+=at;float b=a+.31f*t;var w=SX*MathF.Cos(b)+SY*MathF.Sin(b);float up=Ease(t,at,at+.317f)*(1-Ease(t,1.871f+.013f*n,2.251f+.009f*n));
                float bend=.27f+.17f*Ease(t,.891f,.979f)-1.27f*Ease(t,.979f,1.05f)+.93f*Ease(t,1.151f,1.531f)+.05f*MathF.Sin(t*7+n);
                p.Node.Position=foot+w*(wide+.13f)+SZ*(.47f*Height(t)-.31f*(1-up));p.Node.Basis=new Basis(w,SZ.Cross(w),SZ)*new Basis(SY,bend);p.Node.Scale=new Vector3(1,1,1)*Math.Max(.03f,up);
            };
            Vector3[] T(float z,float r,float o)=>TwoRing(SZ*z+SX*o,SX,SY,r*.71f,r,9);
            TwoSolid(f,tongue,"Royal tongue",[T(-.21f,.29f,0),T(.07f,.23f,.01f),T(tall*.41f,.13f,.05f),T(tall*.71f,.08f,.11f),T(tall*.87f,.057f,.16f)],TwoRoyalAmber,Surface.Mint,true);
            On(f.Ovoid("Royal bead",SZ*(tall+.03f)+SX*.21f,SZ,.29f,.33f,TwoLastGold,Surface.Mint),tongue);
        }
        if(gilded){
            // The ward is gold leaf over nothing. It is eaten from the edges before the blow comes.
            var ward=f.Hub("Gilt seat",default);ward.StartAt=.057f;SpUntil(ward,1.011f,0);
            ward.Animate=(p,t)=>{t+=.057f;p.Node.Position=q+face*.67f+SZ*(.07f+.04f*MathF.Sin(t*5));p.Node.Basis=new Basis(SZ,.17f*MathF.Sin(t*3));p.Node.Scale=Vector3.One*Math.Max(.05f,Ease(t,.057f,.231f));};
            TwoCut(f,ward,"Gilt ward",[x*.61f+SZ*.61f,SZ*.77f,-x*.61f+SZ*.61f,-x*.57f-SZ*.17f,-SZ*.83f,x*.57f-SZ*.17f],face*.13f,TwoHotGold,Surface.Bronze,.09f);
            On(f.Ovoid("Gilt sun",face*.13f+SZ*.07f,face,.47f,.17f,TwoHotGold,Surface.Bronze),ward);
            for(int k=0;k<8;k++){float a=k*.7854f;var w=x*MathF.Cos(a)+SZ*MathF.Sin(a);TwoShard(f,ward,"Gilt ray",face*.11f+SZ*.07f+w*.27f,face*.11f+SZ*.07f+w*.47f,.061f,4,TwoHotGold,Surface.Bronze,.3f,0);}
            for(int k=0;k<9;k++){
                float go=.671f+.031f*k,o=(k*4%9-4)*.13f;var bit=f.Hub("Gold run",default);bit.StartAt=go;SpUntil(bit,go+.317f,0);var a0=q+face*.77f+x*o+SZ*(.31f-.07f*(k%4));
                bit.Animate=(p,t)=>{p.Node.Position=a0-SZ*(t*t*13.1f)+face*(.7f*t);p.Node.Scale=new Vector3(1,1,1+3*t);};TwoShard(f,bit,"Gold tear",-SZ*.09f,SZ*.17f,.083f,7,TwoHotGold,Surface.Mint,.3f,0);
            }
        }
        FuryReaction(c,m,1.05f,.077f);HcBurst(c,HcWorld(m),1.05f,3.9f,13);Quake(c,1.05f,.051f,.15f);Slivers(f,q+face*.3f,x,1.93f,15,TwoRoyalAmber,1.053f,.14f);Brief(f.Light("Crown shuts",q+face*.5f,3.27f,TwoRoyalAmber,Surface.Starburst,.89f),1.021f,.251f,.3f);
        if(held){
            var plate=f.Hub("Thin seat",default);plate.StartAt=1.121f;SpUntil(plate,2.271f,0);plate.Animate=(p,t)=>{t+=1.121f;float go=Ease(t,2.011f,2.267f);p.Node.Position=q+face*.51f-SZ*(1.5f*go*go);p.Node.Basis=new Basis(x,go*1.7f);p.Node.Scale=Vector3.One*Math.Max(.05f,Ease(t,1.121f,1.231f)*(1-.8f*go));};
            foreach(int s in new[]{-1,1})TwoCut(f,plate,"Eaten plate",[x*s*.05f+SZ*.41f,x*s*.41f+SZ*.37f,x*s*.37f-SZ*.11f,x*s*.09f-SZ*.47f,x*s*.17f-SZ*.17f,x*s*.03f+SZ*.07f,x*s*.13f+SZ*.21f],face*.11f,TwoLeadSkin,Surface.Bronze,.04f);
        }
        TwoCoat(f,"two_royalwater",p=>p.Name is "Royal wall" or "Royal tongue"?0:p.Name=="Royal bead"?1:p.Name is "Gilt ward" or "Gilt sun" or "Gilt ray"?2:p.Name=="Gold tear"?3:p.Name=="Eaten plate"?4:-1,(p,s,t)=>{
            s.SetShaderParameter("gold",gilded?Ease(t,.731f,1.05f):.0f);s.SetShaderParameter("eat",Ease(t,.611f,.997f));s.SetShaderParameter("snap",Ease(t,1.021f,1.05f)*(1-Ease(t,1.113f,1.391f)));
        });
        TwoStrip(f);
        return .931f;
    }

    // ── Ooze Tap. A pelican of blown glass, the vessel that feeds from its own breast. It drinks time and pours it out at home.
    float TwoGlassPelican(Casting c)
    {
        c.Beats(.571f,.887f,1.677f,2.697f);
        var f=DrillFloor(c,2.697f);int m=c.Marks[0],own=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);var nest=HcChest(c,own)+SZ*.21f;float take=TwoStudy!.Awake?.55f:.45f;
        SocketLight(f,()=>nest,.007f,.371f,TwoLastGold);
        var perch=nest+SZ*1.17f;var reach=((q-nest) with{Z=0}).Normalized();var hover=q-reach*2.03f+SZ*.51f;var pour=nest-reach*.31f+SZ*1.31f;
        Vector3 At(float t){
            if(t<.571f)return nest.Lerp(perch,Ease(t,.171f,.531f));
            if(t<1.337f){float u=Ease(t,.571f,.941f);return perch.Lerp(hover,u)+SZ*(.37f*Crest(u))+(reach*.41f-SZ*.17f)*(Ease(t,.957f,1.05f)-Ease(t,1.217f,1.331f));}
            {float u=Ease(t,1.337f,1.791f);return hover.Lerp(pour,u)+SZ*(.61f*Crest(u));}
        }
        Basis Turn(float t){
            float back=Ease(t,1.317f,1.517f),again=Ease(t,1.671f,1.831f);var way=new Basis(SZ,Mathf.Pi*(back-again))*reach;float dip=.13f*Crest((t-.571f)/.37f)+.67f*(Ease(t,.923f,1.05f)-Ease(t,1.197f,1.337f))+1.07f*(Ease(t,1.813f,1.971f)-Ease(t,2.217f,2.357f));
            return TwoAlong(way,SZ)*new Basis(SY,dip);
        }
        float Size(float t)=>Math.Max(.03f,Ease(t,.153f,.571f)*(1-Ease(t,2.251f,2.563f)))*.93f;
        var bird=f.Hub("Pelican",default);bird.StartAt=.153f;SpUntil(bird,2.571f,0);bird.Animate=(p,t)=>{t+=.153f;p.Node.Position=At(t).Lerp(nest,Ease(t,2.251f,2.563f));p.Node.Basis=Turn(t);p.Node.Scale=Vector3.One*Size(t);};
        Vector3[] B(float u,float w,float h,float z)=>TwoRing(SX*u+SZ*z,SY,SZ,w,h,16);
        TwoSolid(f,bird,"Glass body",[B(-1.03f,.09f,.05f,.13f),B(-.71f,.31f,.21f,.07f),B(-.31f,.47f,.43f,-.05f),B(.13f,.51f,.51f,-.09f),B(.47f,.37f,.39f,.01f),B(.67f,.17f,.19f,.17f)],TwoLastGold,Surface.Mint,true);
        TwoPart(f,bird,"Glass neck",TwoSmooth(16,SX*.49f+SZ*.07f,SX*.87f+SZ*.27f,SX*.79f+SZ*.67f,SX*.67f+SZ*.91f,SX*.91f+SZ*1.09f),SY,'J',.151f,TwoLastGold,Surface.Mint);
        On(f.Ovoid("Glass head",SX*.97f+SZ*1.09f,SX,.41f,.53f,TwoLastGold,Surface.Mint),bird);
        TwoSolid(f,bird,"Glass bill",[B(1.09f,.13f,.09f,1.13f),B(1.41f,.11f,.06f,1.07f),B(1.83f,.09f,.045f,.99f),B(2.11f,.05f,.05f,.91f),B(2.17f,.02f,.04f,.83f)],TwoRoyalAmber,Surface.Mint,true);
        TwoSolid(f,bird,"Glass pouch",[B(1.03f,.09f,.07f,.97f),B(1.21f,.15f,.23f,.81f),B(1.49f,.15f,.21f,.81f),B(1.83f,.08f,.07f,.89f),B(2.07f,.03f,.03f,.87f)],TwoLastGold,Surface.Mint,true);
        foreach(int s in new[]{-1,1}){
            On(f.Ovoid("Glass eye",SX*1.07f+SY*s*.19f+SZ*1.17f,SX,.11f,.13f,TwoTide,Surface.Mint),bird);
            var wing=f.Hub("Wing",default);wing.StartAt=.171f;SpUntil(wing,2.567f,0);int side=s;
            wing.Animate=(p,t)=>{t+=.171f;float beat=.41f+.57f*MathF.Sin(t*11.3f)-.31f*Ease(t,1.913f,2.071f);p.Node.Position=bird.Node.Position+Turn(t)*(SX*.17f+SY*side*.37f+SZ*.21f)*Size(t);p.Node.Basis=Turn(t)*new Basis(SX,side*beat);p.Node.Scale=Vector3.One*Size(t);};
            for(int k=0;k<6;k++){
                float o=k/5f;var root=SX*(.31f-.61f*o)+SY*s*(.07f+.17f*o);var tip=root+SY*s*(1.57f-.71f*o)-SX*(.17f+.61f*o);var along=(tip-root).Normalized();var wide=SZ.Cross(along)*(.17f-.02f*k);
                TwoCut(f,wing,"Glass feather",[root-wide*.5f,root.Lerp(tip,.4f)-wide,root.Lerp(tip,.83f)-wide*.8f,tip,root.Lerp(tip,.83f)+wide*.8f,root.Lerp(tip,.4f)+wide,root+wide*.5f],SZ*.067f,k%2==0?TwoLastGold:TwoRoyalAmber,Surface.Mint,.03f);
            }
        }
        for(int k=0;k<4;k++)TwoCut(f,bird,"Glass feather",[-SX*.83f+SY*(k-1.5f)*.09f+SZ*.1f,-SX*1.31f+SY*((k-1.5f)*.27f-.09f)+SZ*.17f,-SX*1.47f+SY*(k-1.5f)*.31f+SZ*.19f,-SX*1.31f+SY*((k-1.5f)*.27f+.09f)+SZ*.17f],SZ*.05f,TwoLastGold,Surface.Mint,.02f);
        FuryReaction(c,m,1.05f,.071f);HcBurst(c,HcWorld(m),1.05f,3.4f,10);Quake(c,1.05f,.037f,.13f);Brief(f.Light("Bill strikes",q+face*.4f,2.83f,TwoTide,Surface.Starburst,.87f),1.021f,.247f,.3f);Slivers(f,q+face*.3f,x,1.61f,12,TwoTide,1.053f,.13f);
        // At home it tips its bill and the time runs out of it into the slime.
        for(int k=0;k<9;k++){
            float go=1.913f+.037f*k;int n=k;var run=f.Hub("Poured time",default);run.StartAt=go;SpUntil(run,go+.231f,0);
            run.Animate=(p,t)=>{t+=go;var lip=bird.Node.Position+Turn(t)*(SX*2.03f+SZ*.83f)*Size(t);float u=(t-go)/.227f;p.Node.Position=lip.Lerp(nest-SZ*.1f,u*u)+x*(.05f*MathF.Sin(n*2.1f));p.Node.Scale=new Vector3(1,1,1+u);};
            TwoShard(f,run,"Time run",-SZ*.13f,SZ*.23f,.119f,8,TwoTide,Surface.Mint,.3f,0);
        }
        Brief(f.Light("Fed",nest,2.37f,TwoTide,Surface.Corona,.71f),2.013f,.371f,.4f);
        TwoCoat(f,"two_pelican",p=>p.Name is "Glass body" or "Glass neck" or "Glass head" or "Glass pouch"?0:p.Name is "Glass bill"?1:p.Name=="Glass feather"?2:p.Name is "Glass eye" or "Time run"?3:-1,(p,s,t)=>{
            s.SetShaderParameter("level",-.71f+(take*2.07f)*(Ease(t,1.05f,1.327f)-Ease(t,1.913f,2.231f)));s.SetShaderParameter("warm",1-Ease(t,.313f,.791f));s.SetShaderParameter("sip",Ease(t,1.021f,1.05f)*(1-Ease(t,1.151f,1.391f)));
        });
        TwoStrip(f);
        return .887f;
    }

    // ── Volatile Mixture. The philosopher's egg. Something with a fire in it is asleep inside, and it is laid at the foe's feet.
    float TwoSleepingEgg(Casting c)
    {
        c.Beats(.827f,1.211f,2.171f,3.151f);
        var f=DrillFloor(c,3.151f);int m=c.Marks[0],own=c.Who.Id;bool held=!TwoStudy!.Miss;var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;var nest=HcChest(c,own);var flat=(face with{Z=0}).Normalized();var bed=foot+flat*.97f-x*.51f;
        SocketLight(f,()=>nest+SZ*.31f,.007f,.471f,TwoEggFire);
        TwoGround(f,"two_ground_still",2,foot+flat*.41f-x*.17f,1.91f,1.41f,x,.937f,3.041f,TwoEggFire,TwoVitriol,9,(s,t)=>s.SetShaderParameter("run",Ease(t,1.571f,1.631f)*(1-Ease(t,2.531f,2.831f))));
        var high=nest+SZ*1.37f;Vector3 At(float t){
            if(t<1.211f)return nest.Lerp(high,Ease(t,.231f,.727f))+SZ*(.05f*MathF.Sin(t*6))*Ease(t,.727f,.9f);
            float u=Math.Clamp((t-1.211f)/.389f,0,1);return high.Lerp(bed+SZ*.57f,u)+SZ*(1.37f*Crest(u))-SZ*(.11f*Ease(t,1.6f,1.657f)-.07f*Ease(t,1.657f,1.771f))-SZ*(2.3f*Ease(t,2.413f,2.837f));
        }
        var egg=f.Hub("Egg",default);egg.StartAt=.173f;SpUntil(egg,2.851f,0);
        egg.Animate=(p,t)=>{t+=.173f;p.Node.Position=At(t);float breathe=1+.027f*MathF.Sin(t*5.3f)+(held?.09f*(Crest((t-1.871f)/.19f)+Crest((t-2.171f)/.19f)):0);p.Node.Basis=new Basis(x,-6.283f*Ease(t,1.211f,1.6f))*new Basis(SZ,t*.7f)*new Basis(face,.17f);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,.173f,.727f))*breathe;};
        Vector3[] R(float r,float z)=>TwoRing(SZ*z,SX,SY,r,r,22);
        TwoSolid(f,egg,"Egg shell",[R(.11f,-.79f),R(.39f,-.71f),R(.61f,-.41f),R(.67f,-.07f),R(.59f,.31f),R(.41f,.63f),R(.19f,.83f),R(.05f,.89f)],TwoNightMetal,Surface.Mint,true);
        // The sleeper: one coil of a body, a wedge of a head tucked on it and a tail over its nose.
        var coil=Enumerable.Range(0,31).Select(k=>{float a=k*.31f,r=.41f-.007f*k;return SX*(r*MathF.Cos(a))+SY*(r*MathF.Sin(a))+SZ*(-.37f+.023f*k);}).ToArray();
        TwoPart(f,egg,"Sleeper",coil,SZ,'J',.137f,TwoEggFire,Surface.Bark);TwoPart(f,egg,"Sleeper",TwoSmooth(8,coil[0],coil[0]+SX*.05f-SY*.23f+SZ*.1f,-SX*.01f-SY*.31f+SZ*.27f),SZ,'F',.13f,TwoEggFire,Surface.Bark);
        On(f.Ovoid("Sleeper head",coil[^1]+SZ*.07f,(coil[^1]-coil[^3]).Normalized(),.27f,.43f,TwoEggFire,Surface.Bark),egg);
        for(int k=0;k<11;k++){var at=coil[3+2*k];var w=(at with{Z=0}).Normalized();TwoShard(f,egg,"Sleeper crest",at+SZ*.09f,at+SZ*.24f+w*.05f,.047f,4,TwoLastGold,Surface.Mint,.3f,0);}
        for(int k=0;k<6;k++){float a=k*1.0472f;var w=SX*MathF.Cos(a)+SY*MathF.Sin(a);TwoPart(f,egg,"Egg brace",TwoSmooth(12,w*.09f-SZ*.89f,w*.57f-SZ*.61f,w*.73f-SZ*.07f,w*.57f+SZ*.41f,w*.31f+SZ*.71f),w,'V',.057f,TwoStillBrass,Surface.Bronze);}
        // It lands without breaking. The heat of it opens the turf, and its sweat is what poisons.
        FuryReaction(c,m,1.6f,.053f);HcBurst(c,HcWorld(m,.1f),1.6f,3.7f,13);Quake(c,1.6f,.063f,.17f);Brief(f.Light("Laid",bed+SZ*.5f+face*.5f,3.37f,TwoEggFire,Surface.Starburst,.87f),1.571f,.267f,.3f);
        if(held){
            for(int k=0;k<11;k++){
                float go=1.631f+.053f*k,a=k*2.399f;int n=k;var mist=f.Hub("Sweat seat",default);mist.StartAt=go;SpUntil(mist,go+.637f,0);var w=x*MathF.Cos(a)+face*MathF.Sin(a);
                mist.Animate=(p,t)=>{float u=t/.631f;p.Node.Position=(bed+SZ*.67f+w*.41f).Lerp(foot+w*.53f+SZ*(.71f+1.31f*u),Ease(u,0,.8f));p.Node.Basis=new Basis((SZ+x*.3f*(n%3)).Normalized(),t*3+n);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(u,0,.31f)*(1-.4f*u));};
                On(f.Ovoid("Egg sweat",default,SZ,.41f+.09f*(k%3),.47f,TwoVitriol,Surface.Mint),mist).StartAt=go;
            }
        }
        TwoCoat(f,"two_sleepingegg",p=>p.Name=="Egg shell"?0:p.Name is "Sleeper" or "Sleeper head"?1:p.Name=="Sleeper crest"?2:p.Name=="Egg brace"?3:p.Name=="Egg sweat"?4:-1,(p,s,t)=>{
            s.SetShaderParameter("wake",held?Ease(t,1.571f,1.631f)*(.61f+.39f*Crest((t-1.871f)/.23f)+.39f*Crest((t-2.171f)/.23f)):.0f);s.SetShaderParameter("dead",held?0:Ease(t,1.631f,1.971f));if(p.Name=="Egg sweat")s.SetShaderParameter("age",Math.Clamp((t-p.StartAt)/.631f,0,1));
        });
        TwoStrip(f);
        return 1.211f;
    }

    // ── Dilution. A spring in three basins. Poison goes in at the top and comes out at the bottom as something to drink.
    float TwoThreeBasins(Casting c)
    {
        c.Beats(.891f,1.367f,2.291f,3.257f);
        var f=DrillFloor(c,3.257f);int m=c.Marks[0],own=c.Who.Id;bool sick=!TwoStudy!.Off;var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;var home=HcChest(c,own);var flat=(face with{Z=0}).Normalized();var stand=foot-x*2.17f+flat*.71f;
        SocketLight(f,()=>home,.007f,.271f,TwoSpring);DenTrail(f,home,stand+SZ*.1f,SZ*1.7f,TwoSpring,.071f,.217f,.87f);
        TwoGround(f,"two_ground_still",3,stand,1.67f,1.23f,x,.257f,3.143f,TwoSpring,TwoLastGold,8,(s,t)=>s.SetShaderParameter("run",sick?Ease(t,2.071f,2.371f):0));
        var well=f.Hub("Spring",default);well.Animate=(p,t)=>{float up=Ease(t,.337f,.837f),down=Ease(t,2.557f,3.017f);p.Node.Position=stand-SZ*(3.5f*(1-up)+3.7f*down);p.Node.Basis=new Basis(SZ,.0f);};
        Vector3[] R(float r,float z,int flutes=0)=>Enumerable.Range(0,32).Select(k=>{float a=k*Mathf.Tau/32;float w=r*(1+(flutes>0?.05f*MathF.Cos(a*flutes):0));return x*(w*MathF.Cos(a))+face*(w*MathF.Sin(a))+SZ*z;}).ToArray();
        TwoSolid(f,well,"Basin stem",[R(.37f,-.1f),R(.23f,.31f),R(.13f,.71f),R(.15f,1.31f),R(.09f,1.91f),R(.07f,2.31f)],TwoSpring,Surface.Masonry,true);
        (float r,float z)[] bowls=[(1.09f,.61f),(.73f,1.31f),(.43f,1.93f)];
        for(int b=0;b<3;b++){
            var (r,z)=bowls[b];TwoSolid(f,well,$"Basin {b}",[R(.11f,z-.23f),R(r*.61f,z-.17f,8),R(r,z+.07f,8),R(r*1.05f,z+.13f,8),R(r*.93f,z+.09f,8),R(r*.51f,z-.07f),R(.09f,z-.1f)],TwoSpring,Surface.Masonry,true);
            var pool=TwoSolid(f,well,$"Pool {b}",[R(.05f,z+.071f),R(r*.5f,z+.075f),R(r*.91f,z+.067f)],TwoSpring,Surface.Mint,true);pool.StartAt=Math.Max(pool.StartAt,.837f);
            if(b>0){float r0=bowls[b-1].r,z0=bowls[b-1].z;var sheet=TwoSolid(f,well,$"Fall {b}",[R(r*1.05f,z+.12f,8),R(r*1.11f,z-.07f,8),R(r*1.13f,(z+z0)*.5f,8),R(r*1.15f,z0+.09f,8)],TwoSpring,Surface.Mint,true);sheet.StartAt=Math.Max(sheet.StartAt,.891f+.071f*(2-b));}
        }
        // The jet leaves the top as one clear body of water and wraps the foe when it lands.
        var mouth=stand+SZ*2.39f;for(int k=0;k<13;k++){
            float go=1.217f+.011f*k;int n=k;var bead=f.Hub("Jet bead",default);bead.StartAt=go;SpUntil(bead,1.607f+.017f*k,0);float land=1.6f+.013f*k;
            Vector3 Way(float u)=>mouth.Lerp(q,u)+SZ*(.67f*Crest(u))+face*(.21f*Crest(u));
            bead.Animate=(p,t)=>{t+=go;float hold=Ease(t,go,1.411f),u=Math.Clamp((t-1.411f-.009f*n)/(land-1.411f-.009f*n),0,1);u*=u;p.Node.Position=Way(u)+SZ*(.13f*hold*(1-u));p.Node.Basis=TwoAlong(Way(Math.Min(1,u+.05f))-Way(Math.Max(0,u-.05f)),SZ);p.Node.Scale=new Vector3(1+1.3f*Crest(u),1,1)*Math.Max(.04f,hold*(1-.4f*u));};
            On(f.Ovoid("Solvent",default,SX,.49f-.021f*k,.53f,TwoSpring,Surface.Mint),bead).StartAt=go;
        }
        FuryReaction(c,m,1.6f,.073f);HcBurst(c,HcWorld(m),1.6f,3.9f,14);Quake(c,1.6f,.053f,.17f);Brief(f.Light("Washed",q+face*.4f,3.31f,TwoSpring,Surface.Starburst,.89f),1.571f,.263f,.3f);Slivers(f,q+face*.3f,x,1.87f,16,TwoSpring,1.607f,.14f);
        for(int k=0;k<9;k++){float a=k*.6981f;var w=x*MathF.Cos(a)+SZ*MathF.Sin(a);var sp=f.Hub("Wash seat",default);sp.StartAt=1.6f;SpUntil(sp,2.011f,0);int n=k;sp.Animate=(p,t)=>{p.Node.Position=q+w*(.41f+2.3f*t)+face*.4f-SZ*(4.1f*t*t);p.Node.Basis=TwoAlong(w-SZ*(3.1f*t),face);p.Node.Scale=Vector3.One*Math.Max(.03f,1-Ease(t,.211f,.407f));};TwoShard(f,sp,"Wash",-SX*.27f,SX*.31f,.131f,7,TwoSpring,Surface.Mint,.6f,0);}
        if(sick){
            for(int k=0;k<11;k++){
                float go=1.647f+.027f*k;int n=k;var venom=f.Hub("Drawn seat",default);venom.StartAt=go;SpUntil(venom,go+.361f,0);
                venom.Animate=(p,t)=>{float u=Ease(t,0,.357f);p.Node.Position=(q+x*(.21f*MathF.Sin(n*2.4f))+SZ*(.3f*MathF.Cos(n*1.7f))).Lerp(mouth-SZ*.31f,u)+SZ*(.79f*Crest(u))+face*(.13f*MathF.Sin(u*9+n));p.Node.Scale=Vector3.One*Math.Max(.05f,Ease(t,0,.07f)*(1-.5f*u));};
                TwoShard(f,venom,"Drawn venom",-SZ*.17f,SZ*.21f,.147f,8,TwoVitriol,Surface.Mint,.4f,0);
            }
            for(int k=0;k<4;k++){
                float go=2.171f+.047f*k,a=k*1.571f+.5f;var sip=f.Hub("Sip seat",default);sip.StartAt=go;SpUntil(sip,go+.413f,0);var from=stand+x*(.61f*MathF.Cos(a))+face*(.61f*MathF.Sin(a))+SZ*.71f;
                sip.Animate=(p,t)=>{float u=Ease(t,.061f,.409f);p.Node.Position=from.Lerp(home,u)+SZ*(.31f*Ease(t,0,.1f)+1.07f*Crest(u));p.Node.Scale=Vector3.One*Math.Max(.05f,Ease(t,0,.09f)*(1-.4f*u));p.Node.Basis=new Basis(SZ,t*5);};
                TwoShard(f,sip,"Clear gold",-SZ*.17f,SZ*.31f,.157f,9,TwoLastGold,Surface.Mint,.27f,0);
            }
            Brief(f.Light("Mended",home,2.71f,TwoLastGold,Surface.Corona,.71f),2.571f,.371f,.4f);
        }
        TwoCoat(f,"two_basins",p=>p.Name.StartsWith("Basin")?0:p.Name.StartsWith("Pool ")||p.Name.StartsWith("Fall ")?1:p.Name is "Solvent" or "Wash"?2:p.Name=="Drawn venom"?3:p.Name=="Clear gold"?4:-1,(p,s,t)=>{
            int step=p.Name is "Pool 0"?0:p.Name is "Pool 1" or "Fall 1"?1:2;s.SetShaderParameter("flow",Ease(t,.837f+.09f*(2-step),1.071f+.09f*(2-step))*(1-Ease(t,2.471f,2.671f)));
            s.SetShaderParameter("sick",sick?(step==2?.97f*Ease(t,1.913f,2.031f):step==1?.41f*Ease(t,2.013f,2.117f):0)*(1-Ease(t,2.271f,2.511f)):0);s.SetShaderParameter("clear",sick&&step==0?Ease(t,2.071f,2.231f):0);
        });
        TwoStrip(f);
        return 1.367f;
    }

    // ── Caustic Splash. The green lion that eats the sun. The sun it eats is the foe's own strength.
    float TwoGreenLion(Casting c)
    {
        c.Beats(.857f,1.253f,2.057f,3.169f);
        var f=DrillFloor(c,3.169f);int m=c.Marks[0],own=c.Who.Id;bool held=!TwoStudy!.Miss,awake=TwoStudy!.Awake;var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);var home=HcChest(c,own)+SZ*.21f;var way=((q-home) with{Z=0}).Normalized();
        SocketLight(f,()=>home,.007f,.471f,TwoLionGreen);
        var crouch=home+SZ*.97f+way*.31f;var bite=q-way*1.03f+SZ*.07f;
        Vector3 At(float t){
            if(t<1.253f)return home.Lerp(crouch,Ease(t,.257f,.797f))-way*(.37f*Ease(t,1.017f,1.231f))-SZ*(.17f*Ease(t,1.017f,1.231f));
            if(t<1.971f){float u=Math.Clamp((t-1.253f)/.347f,0,1);u=u*u*(1.6f-.6f*u);return (crouch-way*.37f-SZ*.17f).Lerp(bite,u)+SZ*(1.01f*Crest(u))-way*(.31f*Ease(t,1.671f,1.931f));}
            {float u=Ease(t,1.971f,2.471f);return (bite-way*.31f).Lerp(home,u)+SZ*(1.17f*Crest(u));}
        }
        float Yaw(float t)=>Mathf.Pi*(Ease(t,1.941f,2.171f));
        float Size(float t)=>Math.Max(.03f,Ease(t,.257f,.757f)*(1-Ease(t,2.257f,2.491f)));
        float Gape(float t)=>.17f+.67f*Ease(t,1.211f,1.437f)-.84f*Ease(t,1.541f,1.6f)+.13f*Ease(t,1.771f,1.971f);
        Basis Look(float t)=>TwoAlong(new Basis(SZ,Yaw(t))*way,SZ)*new Basis(SY,-.31f*Crest((t-1.253f)/.4f)+.27f*Crest((t-1.541f)/.23f));
        Piece Seat(string name,Func<float,Basis> turn){var h=f.Hub(name,default);h.StartAt=.257f;SpUntil(h,2.497f,0);h.Animate=(p,t)=>{t+=.257f;p.Node.Position=At(t);p.Node.Basis=Look(t)*turn(t);p.Node.Scale=Vector3.One*Size(t)*1.09f;};return h;}
        var head=Seat("Lion",t=>new Basis(SY,-.37f*Math.Max(0,Gape(t))));var jaw=Seat("Lion jaw",t=>new Basis(SY,.53f*Math.Max(0,Gape(t))));
        Vector3[] H(float u,float w,float h,float z)=>TwoRing(SX*u+SZ*z,SY,SZ,w,h,14);
        TwoSolid(f,head,"Lion skin",[H(-.47f,.47f,.41f,.17f),H(-.07f,.53f,.45f,.23f),H(.27f,.47f,.33f,.23f),H(.51f,.31f,.21f,.13f),H(.87f,.27f,.17f,.07f),H(.99f,.17f,.11f,.09f)],TwoLionGreen,Surface.Mint,true);
        TwoShard(f,head,"Lion nose",SX*.93f+SZ*.17f,SX*1.09f+SZ*.11f,.13f,6,TwoOilHue,Surface.Mint,.5f,0);
        TwoSolid(f,jaw,"Lion skin",[H(-.31f,.31f,.17f,-.23f),H(.19f,.33f,.15f,-.21f),H(.61f,.23f,.11f,-.13f),H(.87f,.13f,.07f,-.07f)],TwoLionGreen,Surface.Mint,true);
        foreach(int s in new[]{-1,1}){
            On(f.Ovoid("Lion eye",SX*.41f+SY*s*.29f+SZ*.41f,SX+SY*s*.7f,.15f,.23f,TwoLastGold,Surface.Mint),head);TwoPart(f,head,"Lion brow",TwoSmooth(6,SX*.57f+SY*s*.13f+SZ*.43f,SX*.41f+SY*s*.31f+SZ*.57f,SX*.13f+SY*s*.43f+SZ*.61f),SZ,'F',.081f,TwoLionGreen,Surface.Bark);
            TwoShard(f,head,"Lion ear",-SX*.03f+SY*s*.41f+SZ*.53f,-SX*.17f+SY*s*.57f+SZ*.87f,.15f,5,TwoLionGreen,Surface.Mint,.4f);
            TwoShard(f,head,"Lion fang",SX*.79f+SY*s*.17f-SZ*.03f,SX*.81f+SY*s*.15f-SZ*.37f,.071f,6,TwoFoam,Surface.Ivory,.2f,0);TwoShard(f,jaw,"Lion fang",SX*.71f+SY*s*.13f-SZ*.09f,SX*.75f+SY*s*.13f+SZ*.17f,.057f,6,TwoFoam,Surface.Ivory,.2f,0);
        }
        // The mane is three rows of blades. They lie back in the leap and stand up at the bite.
        for(int row=0;row<3;row++){
            int r=row,n=13-row*2;for(int k=0;k<n;k++){
                float a=(k+.5f*(row%2))*Mathf.Tau/n;var w=SY*MathF.Cos(a)+SZ*MathF.Sin(a);int j=k;var lock_=f.Hub("Mane seat",default);lock_.StartAt=.257f+.007f*k;SpUntil(lock_,2.493f,0);float st=lock_.StartAt;
                var root=-SX*(.27f+.23f*row)+w*(.43f-.05f*row)+SZ*.17f;float len=.97f-.11f*row+.17f*(k%3)*.7f;
                lock_.Animate=(p,t)=>{t+=st;float flare=.31f+.29f*Ease(t,.797f,1.171f)-.41f*Ease(t,1.253f,1.371f)+.67f*Ease(t,1.541f,1.6f)-.47f*Ease(t,1.671f,2.071f)+.06f*MathF.Sin(t*9+j+r);var dir=(w*flare*1.3f-SX).Normalized();p.Node.Position=At(t)+Look(t)*root*Size(t)*1.09f;p.Node.Basis=Look(t)*TwoAlong(dir,w);p.Node.Scale=Vector3.One*Size(t);};
                TwoCut(f,lock_,"Lion mane",[-SX*.05f-SY*.07f,SX*len*.37f-SY*.17f,SX*len*.77f-SY*.09f,SX*len+SY*.05f,SX*len*.71f+SY*.11f,SX*len*.31f+SY*.13f,-SX*.05f+SY*.07f],SZ*.091f,row==1?TwoVitriol:TwoLionGreen,Surface.Mint,.04f);
            }
        }
        // The sun comes up out of the foe because it smells the lion.
        var sun=f.Hub("Sun",default);sun.StartAt=.911f;SpUntil(sun,1.613f,0);sun.Animate=(p,t)=>{t+=.911f;p.Node.Position=q+face*(.31f+.41f*Ease(t,.911f,1.217f))+SZ*(.05f*MathF.Sin(t*8))-way*(.27f*Ease(t,1.371f,1.571f));p.Node.Basis=new Basis(face,t*1.7f);p.Node.Scale=Vector3.One*Math.Max(.05f,Ease(t,.911f,1.211f)*(1-.9f*Ease(t,1.583f,1.607f)));};
        On(f.Ovoid("Sun disc",default,face,.71f,.37f,TwoHotGold,Surface.Mint),sun);for(int k=0;k<12;k++){float a=k*.5236f;var w=x*MathF.Cos(a)+SZ*MathF.Sin(a);if(k%2==0)TwoShard(f,sun,"Sun ray",w*.31f,w*.71f,.087f,4,TwoHotGold,Surface.Mint,.3f,0);else TwoPart(f,sun,"Sun ray",TwoSmooth(8,w*.31f,w*.47f+face.Cross(w)*.07f,w*.59f-face.Cross(w)*.05f,w*.69f+face.Cross(w)*.02f),face,'F',.061f,TwoRoyalAmber,Surface.Mint);}
        FuryReaction(c,m,1.6f,.097f);HcBurst(c,HcWorld(m),1.6f,4.5f,16);Quake(c,1.6f,.077f,.19f);Brief(f.Light("Sun bitten",q+face*.4f,3.61f,TwoLastGold,Surface.Starburst,.89f),1.571f,.267f,.3f);Slivers(f,q+face*.3f,x,2.07f,17,TwoLionGreen,1.607f,.15f);
        for(int k=0;k<11;k++){float a=k*2.399f,go=1.6f+.007f*k;int n=k;var spit=f.Hub("Spit seat",default);spit.StartAt=go;SpUntil(spit,go+.47f,0);var w=(x*MathF.Cos(a)+face*MathF.Sin(a)+SZ*(.9f+.3f*(k%3))).Normalized();spit.Animate=(p,t)=>{p.Node.Position=q+w*(2.7f*t)-SZ*(4.7f*t*t);p.Node.Basis=TwoAlong(w*2.7f-SZ*(9.4f*t),face);p.Node.Scale=Vector3.One*Math.Max(.03f,1-Ease(t,.257f,.467f));};TwoShard(f,spit,"Acid",-SX*.21f,SX*.23f,.121f,7,TwoVitriol,Surface.Mint,.65f,0);}
        Brief(f.Light("Sun swallowed",home,2.93f,TwoHotGold,Surface.Corona,.77f),2.413f,.397f,.4f);
        TwoCoat(f,"two_greenlion",p=>p.Name is "Lion skin" or "Lion ear" or "Lion brow" or "Lion nose"?0:p.Name=="Lion mane"?1:p.Name=="Lion eye"?2:p.Name is "Sun disc" or "Sun ray"?3:p.Name=="Acid"?4:-1,(p,s,t)=>{
            s.SetShaderParameter("wake",Ease(t,.571f,1.171f));s.SetShaderParameter("fed",Ease(t,1.583f,1.6f)*(1-.4f*Ease(t,2.071f,2.471f)));s.SetShaderParameter("gulp",.91f-1.71f*Ease(t,1.6f,2.071f));
        });
        TwoStrip(f);
        return 1.253f;
    }

    // ── Unstable Cork. The slime dies. What it leaves is a bottle with its last breath in it, and the breath wants its killer.
    float TwoLastBreath(Casting c)
    {
        c.Beats(.977f,1.283f,2.137f,3.119f);
        var f=DrillFloor(c,3.119f);int own=c.Who.Id,foe=TwoStudy!.Foes[0];bool held=!TwoStudy!.Miss;var face=HcCam(c);var x=SZ.Cross(face);var chest=HcChest(c,own);var home=HcFoot(c,own);home.Z=0;var q=HcChest(c,foe);var d=((q-chest) with{Z=0}).Normalized();
        // The killing blow, then the fall. Both come before anything answers.
        var blow=f.Hub("Killing blow",default);blow.StartAt=.021f;SpUntil(blow,.319f,0);blow.Animate=(p,t)=>{float u=Math.Clamp(t/.291f,0,1);p.Node.Position=q.Lerp(chest+d*.4f,u*u)+SZ*(.71f*Crest(u));p.Node.Basis=TwoAlong(-d-SZ*(.9f*(u-.5f)),SZ)*new Basis(SX,t*17);};
        TwoShard(f,blow,"Blow",-SX*.71f,SX*.67f,.187f,5,TwoHarm,Surface.Mint,.7f,.2f);foreach(int s in new[]{-1,1})TwoShard(f,blow,"Blow",-SX*.51f,-SX*.87f+SY*s*.31f,.071f,4,TwoHarm,Surface.Mint,.3f,0);
        FuryReaction(c,own,.317f,.081f);HcBurst(c,HcWorld(own),.317f,4.1f,14);Quake(c,.317f,.053f,.15f);Brief(f.Light("Killed",chest+face*.4f,3.11f,TwoHarm,Surface.Starburst,.87f),.289f,.241f,.3f);
        var fall=Figures[own].CreateTween();fall.TweenInterval(c.Clock.Real(.331f));fall.TweenCallback(Callable.From(()=>Play(own,"Death",1.417f,.047f)));
        TwoGround(f,"two_ground_still",4,home,1.91f,1.37f,x,.411f,3.007f,TwoLastGold,TwoSpring,8,(s,t)=>s.SetShaderParameter("run",Ease(t,.671f,1.171f)*(1-Ease(t,1.283f,1.731f))));
        var stand=home+SZ*.03f;Vector3 Bottle(float t)=>stand+SZ*(-2.1f+2.1f*Ease(t,.571f,.943f)+.61f*Ease(t,.891f,1.171f)-.13f*Crest((t-1.283f)/.23f)-2.9f*Ease(t,2.317f,2.797f));
        float Shake(float t)=>.11f*MathF.Sin(t*61)*Ease(t,.943f,1.257f)*(1-Ease(t,1.283f,1.313f));
        var bottle=f.Hub("Bottle",default);bottle.StartAt=.557f;SpUntil(bottle,2.811f,0);bottle.Animate=(p,t)=>{t+=.557f;p.Node.Position=Bottle(t);p.Node.Basis=new Basis(face,Shake(t)+.31f*Crest((t-1.283f)/.6f))*new Basis(SZ,.9f*t);};
        Vector3[] R(float r,float z,int n=18)=>TwoRing(SZ*z,SX,SY,r,r,n);
        TwoSolid(f,bottle,"Breath glass",[R(.13f,.03f),R(.49f,.07f),R(.67f,.37f),R(.61f,.71f),R(.33f,.97f),R(.17f,1.11f),R(.17f,1.41f),R(.25f,1.47f),R(.25f,1.55f)],TwoLastGold,Surface.Mint,true);
        TwoPart(f,bottle,"Breath band",Enumerable.Range(0,25).Select(k=>SX*(.69f*MathF.Cos(k*.2618f))+SY*(.69f*MathF.Sin(k*.2618f))+SZ*.43f).ToArray(),SZ,'J',.053f,TwoStillBrass,Surface.Bronze);
        for(int k=0;k<5;k++){float a=k*1.2566f;var w=SX*MathF.Cos(a)+SY*MathF.Sin(a);TwoPart(f,bottle,"Breath band",TwoSmooth(10,w*.71f+SZ*.43f,w*.63f+SZ*.77f,w*.33f+SZ*1.03f,w*.21f+SZ*1.27f),w,'V',.047f,TwoStillBrass,Surface.Bronze);}
        // The stopper is the part that kills: a cut stone with the whole storm drawn up into it.
        var lip=SZ*1.71f;Vector3 Cork(float t){
            if(t<1.283f)return Bottle(t)+new Basis(face,Shake(t))*lip+SZ*(.09f*Ease(t,1.071f,1.277f));
            float u=Math.Clamp((t-1.283f)/.317f,0,1);var a=Bottle(1.283f)+lip+SZ*.09f;var end=q+face*.37f;var at=a.Lerp(end,u)+SZ*(1.13f*Crest(u));
            if(!held&&t>1.6f){float v=t-1.6f;at=end+face*(1.3f*v)-d*(1.7f*v)+SZ*(2.3f*v-4.9f*v*v);}
            return at-(held?SZ*(.0f):default);
        }
        var cork=f.Hub("Stopper",default);cork.StartAt=.557f;SpUntil(cork,held?2.713f:2.071f,0);
        cork.Animate=(p,t)=>{t+=.557f;p.Node.Position=Cork(t);float spin=23*Math.Max(0,Math.Min(t,held?1.857f:9)-1.283f);var dir=t<1.283f?SZ:t<1.6f||!held?(Cork(t+.02f)-Cork(t-.02f)).Normalized():-face;p.Node.Basis=TwoAlong(t<1.283f?SZ:dir,x)*new Basis(SX,spin);p.Node.Scale=Vector3.One*(held?1-.93f*Ease(t,2.417f,2.707f)+.13f*(Crest((t-1.913f)/.17f)+Crest((t-2.171f)/.17f)):Math.Max(.03f,1-Ease(t,1.831f,2.067f)));};
        Vector3[] S(float r,float u)=>TwoRing(SX*u,SY,SZ,r,r,7,.2f);
        TwoSolid(f,cork,"Storm stone",[S(.11f,-.31f),S(.17f,-.03f),S(.33f,.07f),S(.41f,.27f),S(.27f,.51f),S(.05f,.63f)],TwoOilHue,Surface.Mint);
        for(int k=0;k<7;k++){float a=k*.8976f+.2f;var w=SY*MathF.Cos(a)+SZ*MathF.Sin(a);TwoShard(f,cork,"Storm claw",SX*.03f+w*.27f,SX*.31f+w*.51f,.051f,4,TwoStillBrass,Surface.Bronze,.3f,0);}
        for(int k=0;k<11;k++){float at=1.297f+.027f*k;Brief(f.Light("Breath trail",Cork(at),.71f,k%2==0?TwoLastGold:TwoOilHue,Surface.Corona,.67f),at,.331f,.4f);}
        // The breath itself follows the stopper out and thins into the air over the bottle.
        for(int k=0;k<9;k++){
            float go=1.291f+.043f*k;int n=k;var wisp=f.Hub("Wisp seat",default);wisp.StartAt=go;SpUntil(wisp,go+.797f,0);wisp.Animate=(p,t)=>{p.Node.Position=stand+SZ*(2.1f+1.7f*t)+x*((.1f+.61f*t)*MathF.Sin(t*5+n*.7f))+d*(.61f*t);p.Node.Basis=new Basis((SZ+x*.4f*(n%2)).Normalized(),t*2+n);p.Node.Scale=Vector3.One*(.31f+.9f*Ease(t,0,.6f));};
            On(f.Ovoid("Last breath",default,SZ,.57f+.1f*(k%3),.71f,TwoLastGold,Surface.Mint),wisp).StartAt=go;
        }
        Brief(f.Light("Pop",stand+SZ*2.4f,2.21f,TwoLastGold,Surface.Starburst,.87f),1.257f,.217f,.3f);
        FuryReaction(c,foe,1.6f,.071f);HcBurst(c,HcWorld(foe),1.6f,3.9f,12);Quake(c,1.6f,.047f,.15f);Brief(f.Light("Stopper lands",q+face*.4f,2.97f,TwoOilHue,Surface.Starburst,.89f),1.571f,.253f,.3f);Slivers(f,q+face*.3f,x,1.61f,12,held?TwoOilHue:TwoLastGold,1.607f,.13f);
        TwoCoat(f,"two_lastbreath",p=>p.Name=="Breath glass"?0:p.Name=="Storm stone"?1:p.Name is "Breath band" or "Storm claw"?2:p.Name=="Last breath"?3:-1,(p,s,t)=>{
            s.SetShaderParameter("full",Ease(t,.671f,1.071f)*(1-Ease(t,1.283f,1.531f)));s.SetShaderParameter("fuse",Ease(t,.943f,1.283f)*(held?1:1-Ease(t,1.6f,1.713f)));s.SetShaderParameter("tick",held?Crest((t-1.913f)/.17f)+Crest((t-2.171f)/.17f):0);if(p.Name=="Last breath")s.SetShaderParameter("age",Math.Clamp((t-p.StartAt)/.791f,0,1));
        });
        TwoStrip(f);
        return 1.283f;
    }

    // ── Black Bile. The raven of the first blackening. It gets up out of its own oil and gives its feathers away.
    float TwoTarRaven(Casting c)
    {
        c.Beats(.993f,1.371f,2.271f,3.283f);
        var f=DrillFloor(c,3.283f);int proof=TwoStudy!.Miss?c.Marks[0]:int.MinValue;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var mid=c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;mid.Z=0;var pit=mid-flat*.71f;var home=HcChest(c,c.Who.Id);
        SocketLight(f,()=>home,.007f,.287f,TwoOilHue);DenTrail(f,home,pit+SZ*.1f,SZ*1.9f,TwoOilHue,.071f,.231f,.97f);
        TwoGround(f,"two_ground_still",5,pit+flat*.31f,3.03f,1.51f,x,.271f,3.171f,TwoOilHue,TwoVitriol,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.457f,.937f)*(1-Ease(t,2.671f,2.971f))));
        float Up(float t)=>Ease(t,.431f,.971f)-Ease(t,2.413f,2.917f);
        Vector3 At(float t)=>pit+SZ*(-2.7f+2.7f*Up(t)+.67f+.17f*Ease(t,1.171f,1.417f)-.23f*Ease(t,1.471f,1.6f)+.06f*Ease(t,1.671f,1.971f));
        Basis Lean(float t)=>TwoAlong((flat+x*.53f).Normalized(),SZ)*new Basis(SY,-.17f*Ease(t,1.171f,1.417f)+.41f*Ease(t,1.471f,1.6f)-.24f*Ease(t,1.731f,2.071f));
        var body=f.Hub("Raven",default);body.Animate=(p,t)=>{p.Node.Position=At(t);p.Node.Basis=Lean(t);};
        Vector3[] R(float z,float u,float w,float d)=>TwoRing(SZ*z+SX*u,SX,SY,d,w,16);
        TwoSolid(f,body,"Raven body",[R(-.71f,-.21f,.21f,.17f),R(-.31f,-.1f,.47f,.41f),R(.17f,.05f,.53f,.47f),R(.57f,.03f,.39f,.33f),R(.87f,.05f,.23f,.23f),R(1.13f,.13f,.27f,.29f),R(1.37f,.13f,.17f,.19f),R(1.47f,.11f,.04f,.05f)],TwoOilHue,Surface.Bark,true);
        TwoPart(f,body,"Raven beak",TwoSmooth(10,SX*.31f+SZ*1.19f,SX*.61f+SZ*1.19f,SX*.87f+SZ*1.03f),SY,'F',.151f,TwoLeadSkin,Surface.Bronze);TwoPart(f,body,"Raven beak",TwoSmooth(8,SX*.31f+SZ*1.07f,SX*.53f+SZ*1.03f,SX*.71f+SZ*.95f),SY,'F',.091f,TwoLeadSkin,Surface.Bronze);
        foreach(int s in new[]{-1,1})On(f.Ovoid("Raven eye",SX*.33f+SY*s*.17f+SZ*1.23f,SX+SY*s*.9f,.1f,.13f,TwoVitriol,Surface.Mint),body);
        for(int k=0;k<9;k++){float a=(k-4)*.29f;var root=SX*.37f+SY*MathF.Sin(a)*.41f+SZ*(.61f-.07f*(k%3));TwoCut(f,body,"Raven plume",[root-SY*.07f,root+SX*.09f-SY*.09f-SZ*.23f,root+SX*.05f-SZ*.41f,root+SX*.09f+SY*.09f-SZ*.23f,root+SY*.07f],SX*.05f,TwoOilHue,Surface.Bark,.02f);}
        for(int s=-1;s<=1;s+=2)for(int k=0;k<9;k++){
            int side=s,n=k;float o=k/8f;var quill=f.Hub("Wing seat",default);
            // The wing is a fan: folded on the back, thrown open, and brought down as one.
            quill.Animate=(p,t)=>{
                float open=Ease(t,.857f+.017f*n,1.217f+.013f*n)*(1-Ease(t,2.117f,2.413f)),down=Ease(t,1.471f,1.6f)-Ease(t,1.671f,2.071f);
                float a=-1.31f+open*(1.31f+1.13f-1.61f*o)-down*(.67f-.2f*o)+.03f*MathF.Sin(t*5+n);var dir=(SY*side*MathF.Cos(a)+SZ*MathF.Sin(a)-SX*(.19f-.47f*down)).Normalized();
                p.Node.Position=At(t)+Lean(t)*(SY*side*(.41f+.37f*open*(1-o))+SZ*(.61f-.13f*o)-SX*.17f);p.Node.Basis=Lean(t)*TwoAlong(dir,SX);
            };
            float len=2.27f-1.07f*o,half=.23f-.05f*o;TwoCut(f,quill,"Raven quill",[-SY*.06f,SX*len*.27f-SY*half,SX*len*.71f-SY*half*.93f,SX*len*.93f-SY*half*.4f,SX*len,SX*len*.89f+SY*half*.5f,SX*len*.61f+SY*half*.9f,SX*len*.23f+SY*half*.8f,SY*.06f],SZ*.071f,TwoOilHue,Surface.Bark,.03f);
            TwoPart(f,quill,"Raven shaft",[SZ*.06f,SX*len*.5f+SZ*.07f,SX*len*.97f+SZ*.05f],SZ,'F',.047f,TwoVitriol,Surface.Mint);
        }
        // The strings of oil that would not let go.
        for(int k=0;k<7;k++){float o=(k-3)*.37f;TwoPart(f,body,"Raven tar",TwoSmooth(10,SY*o*.7f-SZ*.41f,SY*o*1.1f-SZ*.97f+SX*.1f,SY*o*1.27f-SZ*1.71f,SY*o*1.5f-SZ*2.7f),SX,'J',.061f+.017f*(k%3),TwoOilHue,Surface.Bark);}
        for(int i=0;i<c.Marks.Length;i++){
            int m=c.Marks[i];bool hold=m!=proof;var q=HcChest(c,m);var foot=HcFoot(c,m);
            for(int k=0;k<6;k++){
                float a=k*1.0472f+i;int n=k;var dart=f.Hub("Feather seat",default);dart.StartAt=1.431f+.007f*k;float land=1.6f+.013f*k;float over=hold?2.391f+.031f*k:1.871f+.019f*k;SpUntil(dart,over+.311f,0);float go=dart.StartAt;
                var w=x*MathF.Cos(a)+SZ*MathF.Sin(a);var stick=q+w*(.19f+.07f*(k%3))+face*.17f;var from=pit+SZ*2.1f+x*((m==c.Marks[0]?1:-1)*(1.1f+.17f*k));if((q-pit).Dot(x)*(from-pit).Dot(x)<0)from=pit+SZ*2.1f-x*(from-pit).Dot(x);
                dart.Animate=(p,t)=>{t+=go;float u=Math.Clamp((t-go)/(land-go),0,1),v=Math.Max(0,t-over);u*=u;p.Node.Position=from.Lerp(stick,u)+SZ*(.3f*Crest(u))-SZ*(5.7f*v*v)+w*(.7f*v);var dir=(stick-from).Normalized();p.Node.Basis=TwoAlong(dir.Lerp(-w-face*.4f,Ease(t,land-.05f,land)),face)*new Basis(SX,v*7);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,go,go+.05f)*(1-Ease(v,.171f,.307f)));};
                TwoCut(f,dart,"Raven dart",[-SX*.61f-SY*.03f,-SX*.41f-SY*.11f,SX*.13f-SY*.1f,SX*.31f,SX*.13f+SY*.1f,-SX*.41f+SY*.11f,-SX*.61f+SY*.03f],SZ*.05f,TwoOilHue,Surface.Bark,.02f);TwoShard(f,dart,"Raven shaft",-SX*.5f+SZ*.03f,SX*.41f+SZ*.02f,.031f,4,TwoVitriol,Surface.Mint,.8f,0);
            }
            FuryReaction(c,m,1.6f,.077f);HcBurst(c,HcWorld(m),1.6f,4.1f,13);Slivers(f,q+face*.3f,x,1.73f,13,TwoOilHue,1.607f,.14f);Brief(f.Light("Feathers land",q+face*.4f,3.07f,TwoOilHue,Surface.Starburst,.87f),1.571f,.261f,.3f);
            if(hold&&m==TwoStudy!.Pick||!hold&&false){
                // On the chosen foe two long feathers cross over the heart and lie flat.
                foreach(int s in new[]{-1,1}){var bar=f.Hub("Heart feather",default);bar.StartAt=1.671f;SpUntil(bar,2.687f,0);int side=s;bar.Animate=(p,t)=>{t+=1.671f;float u=Ease(t,1.671f+(side>0?.061f:0),1.857f+(side>0?.061f:0)),v=Ease(t,2.413f,2.677f);p.Node.Position=q+face*(.57f+.04f*side)+(x*side*1.1f+SZ*.9f)*(1-u)-SZ*(1.7f*v*v);p.Node.Basis=TwoAlong(x*side*.77f+SZ*.61f,face)*new Basis(SX,v*3);p.Node.Scale=Vector3.One*Math.Max(.03f,u*(1-.8f*v));};
                    TwoCut(f,bar,"Raven quill",[-SX*.73f-SY*.04f,-SX*.37f-SY*.17f,SX*.31f-SY*.16f,SX*.71f,SX*.31f+SY*.16f,-SX*.37f+SY*.17f,-SX*.73f+SY*.04f],SZ*.07f,TwoOilHue,Surface.Bark,.03f);TwoPart(f,bar,"Raven shaft",[-SX*.7f+SZ*.05f,SX*.65f+SZ*.05f],SZ,'F',.041f,TwoVitriol,Surface.Mint);}
            }
        }
        Quake(c,1.6f,.071f,.19f);
        TwoCoat(f,"two_tarraven",p=>p.Name is "Raven body" or "Raven plume" or "Raven tar"?0:p.Name is "Raven quill" or "Raven dart"?1:p.Name is "Raven eye" or "Raven shaft"?2:p.Name=="Raven beak"?3:-1,(p,s,t)=>{
            s.SetShaderParameter("wake",Ease(t,.791f,1.271f)*(1-Ease(t,2.271f,2.671f)));s.SetShaderParameter("beat",Ease(t,1.541f,1.6f)*(1-Ease(t,1.671f,2.017f)));
        });
        TwoStrip(f);
        return 1.371f;
    }
}
