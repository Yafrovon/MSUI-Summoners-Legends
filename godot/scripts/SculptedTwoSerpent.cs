using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Sea Serpent. It does not cast the sea at anybody. It goes and fetches it, and it is seldom the only large thing in the water.
public partial class Valley
{
    static readonly Color TwoLionRed=new("ff5b3a"),TwoSquidRose=new("ff6fb0"),TwoInkBlue=new("23306e"),TwoRayBlue=new("3f7bff"),TwoStarSpot=new("cfe6ff"),TwoLilyGold=new("ffbf5a"),TwoMarlinBlue=new("4a6bff"),TwoGorgonIce=new("9fe6ff"),TwoHammerSteel=new("5f8fb8"),TwoOarSilver=new("dfeaff"),TwoOarCrest=new("ff3d5a"),TwoUrnClay=new("e8894a"),TwoUrnBlack=new("1d1420"),TwoBlackIce=new("4a5cff");

    // ── Spark. A lionfish no bigger than a shield. It opens like a fan of banners, turns its back and lets go of what is in them.
    float TwoLionfish(Casting c)
    {
        c.Beats(.571f,.853f,1.571f,2.471f);
        var f=DrillFloor(c,2.471f);int m=c.Marks[0];bool held=!TwoStudy!.Miss;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var body=TwoBody(c);
        SocketLight(f,()=>body()+SZ*.31f,.007f,.293f,TwoLionRed);
        var spot=q-x*1.87f+flat*.41f+SZ*.61f;float Open(float t)=>Ease(t,.571f,.853f)*(1-.81f*Ease(t,1.671f,2.071f));float Size(float t)=>Math.Max(.05f,Ease(t,.133f,.473f)*(1-Ease(t,1.971f,2.351f)))*1.31f;
        Vector3 At(float t){var home=body()+SZ*.41f;return home.Lerp(spot,Ease(t,.171f,.631f)).Lerp(body()+SZ*.41f,Ease(t,1.731f,2.331f))+SZ*(.51f*Crest(Ease(t,.171f,.631f))+.07f*MathF.Sin(t*5))+x*(.21f*(Ease(t,.931f,1.05f)-Ease(t,1.091f,1.371f)));}
        Basis Lie(float t)=>TwoAlong((x-flat*.31f).Normalized(),SZ)*new Basis(SZ,2.7f*Ease(t,1.571f,1.831f))*new Basis(SY,.11f*MathF.Sin(t*4)+.27f*(Ease(t,.853f,1.0f)-Ease(t,1.03f,1.171f)));
        var fish=f.Hub("Lionfish",default);fish.StartAt=.131f;SpUntil(fish,2.353f,0);fish.Animate=(p,t)=>{t+=.131f;p.Node.Position=At(t);p.Node.Basis=Lie(t);p.Node.Scale=Vector3.One*Size(t);};
        Vector3[] B(float u,float wide,float high,float z=0)=>TwoRing(SX*u+SZ*z,SY,SZ,wide,high,16);
        TwoSolid(f,fish,"Lion skin",[B(-.69f,.05f,.11f),B(-.51f,.09f,.15f),B(-.21f,.19f,.27f,.02f),B(.13f,.24f,.33f,.03f),B(.41f,.21f,.27f),B(.61f,.13f,.15f,-.03f),B(.71f,.07f,.07f,-.05f)],TwoLionRed,Surface.Mint,true);
        foreach(int s in new[]{-1,1}){On(f.Ovoid("Lion eye",SX*.47f+SY*s*.19f+SZ*.11f,SY*s,.13f,.09f,TwoLure,Surface.Mint),fish);TwoShard(f,fish,"Lion horn",SX*.43f+SY*s*.11f+SZ*.21f,SX*.53f+SY*s*.23f+SZ*.51f,.035f,5,TwoSprayWhite,Surface.Mint,.2f,0);
            // The great side fans. Every ray carries its own torn banner.
            for(int k=0;k<8;k++){int n=k;var ray=f.Hub("Lion ray seat",default);ray.StartAt=.131f;SpUntil(ray,2.353f,0);ray.Animate=(p,t)=>{t+=.131f;float o=Open(t);var b=Lie(t);p.Node.Position=At(t)+b*(SX*.29f+SY*s*.19f-SZ*.05f)*Size(t);float a=(-1.13f+.323f*n)*(.17f+.83f*o);p.Node.Basis=b*new Basis(SX,s*(-.13f+.21f*MathF.Sin(t*4+n*.4f)*.5f))*TwoAlong((SY*s*(.3f+.7f*o)*MathF.Cos(a)+SZ*MathF.Sin(a)-SX*(1-.77f*o)).Normalized(),SX);p.Node.Scale=Vector3.One*Size(t)*(.61f+.39f*o);};
                TwoPart(f,ray,"Lion spine",TwoSmooth(6,default,SX*.61f+SZ*.05f,SX*1.23f),SZ,'J',.021f,TwoSprayWhite,Surface.Mint);TwoPlate(f,ray,"Lion banner",TwoSmooth(6,SX*.13f,SX*.61f+SY*.02f,SX*1.17f),[.05f,.09f,.13f,.15f,.14f,.09f,.02f],SZ,.013f,TwoLionRed,Surface.Mint);}}
        // Eleven back spines stand up one after another, tip first with light. The five longest are loaded.
        for(int k=0;k<11;k++){int n=k;var spine=f.Hub("Lion ray seat",default);spine.StartAt=.131f;SpUntil(spine,2.353f,0);spine.Animate=(p,t)=>{t+=.131f;var b=Lie(t);float o=Ease(t,.531f+.021f*n,.671f+.021f*n)*(1-Ease(t,1.671f,2.031f));p.Node.Position=At(t)+b*(SX*(.41f-.093f*n)+SZ*(.29f-.017f*n))*Size(t);p.Node.Basis=b*new Basis(SY,-1.31f+(1.17f+.05f*n)*o);p.Node.Scale=Vector3.One*Size(t);};TwoShard(f,spine,"Lion horn",default,SZ*(.77f-.031f*k),.031f,6,TwoSprayWhite,Surface.Mint,.2f,0);TwoPlate(f,spine,"Lion banner",TwoSmooth(4,SZ*.09f-SX*.05f,SZ*.31f-SX*.07f,SZ*(.59f-.03f*k)-SX*.03f),[.04f,.09f,.1f,.07f,.02f],SY,.011f,TwoLionRed,Surface.Mint);}
        var tail=f.Hub("Lion tail",default);tail.StartAt=.131f;SpUntil(tail,2.353f,0);tail.Animate=(p,t)=>{t+=.131f;p.Node.Position=At(t)+Lie(t)*(-SX*.65f)*Size(t);p.Node.Basis=Lie(t)*new Basis(SZ,.41f*MathF.Sin(t*9));p.Node.Scale=Vector3.One*Size(t);};foreach(int s in new[]{-1,0,1})TwoPlate(f,tail,"Lion banner",TwoSmooth(5,default,-SX*.27f+SZ*s*.13f,-SX*.61f+SZ*s*.37f),[.05f,.11f,.15f,.17f,.13f,.03f],SY,.015f,TwoLionRed,Surface.Mint);
        for(int k=0;k<5;k++){int n=k;float a=k*1.2566f+.3f;var o=x*(.17f*MathF.Cos(a))+SZ*(.33f*MathF.Sin(a));float go=.913f+.011f*k;var dart=f.Hub("Lion dart",default);dart.StartAt=go;SpUntil(dart,held?2.017f+.031f*k:1.697f+.02f*k,0);Vector3 a0=default;
            dart.Animate=(p,t)=>{t+=go;if(t<go+.03f)a0=At(t)+Lie(t)*(SX*(.31f-.1f*n)+SZ*.9f)*Size(t);float u=Math.Clamp((t-go)/(1.05f-go),0,1),v=held?0:Math.Max(0,t-1.071f),e=Ease(t,held?1.851f+.031f*n:1.531f,held?2.003f+.031f*n:1.681f);var hit=q+o-x*.19f+face*.23f;p.Node.Position=a0.Lerp(hit,u)+SZ*(.31f*Crest(u))+(o*2.3f-x*1.1f)*v-SZ*(4.7f*v*v);if(p.Node.Position.Z<.05f)p.Node.Position=p.Node.Position with{Z=.05f};p.Node.Basis=TwoAlong((hit-a0).Normalized()+SZ*(.4f*(1-2*u)),SZ)*new Basis(SY,v*11);p.Node.Scale=Vector3.One*Math.Max(.03f,1-e);};
            TwoShard(f,dart,"Lion horn",-SX*.43f,SX*.27f,.043f,6,TwoSprayWhite,Surface.Mint,.6f,0);TwoPlate(f,dart,"Lion banner",TwoSmooth(4,-SX*.17f+SZ*.03f,-SX*.41f+SZ*.09f,-SX*.77f+SZ*.05f),[.05f,.1f,.12f,.09f,.02f],SY,.011f,TwoLionRed,Surface.Mint);}
        // What was in the spines goes round the foe in slow bands, like the ones on the fish.
        if(held)for(int k=0;k<3;k++){int n=k;var band=f.Hub("Slow band",default);band.StartAt=1.093f+.051f*k;SpUntil(band,2.031f+.05f*k,0);float go=band.StartAt;band.Animate=(p,t)=>{t+=go;p.Node.Position=q+SZ*(.41f-.47f*n);p.Node.Basis=new Basis(SZ,(n%2==0?.9f:-.9f)*t);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,go,go+.171f)*(1-Ease(t,1.871f+.05f*n,2.017f+.05f*n)));};TwoPlate(f,band,"Lion banner",Enumerable.Range(0,19).Select(j=>{float a=j*.2967f;return SX*(.61f*MathF.Cos(a))+SY*(.61f*MathF.Sin(a))+SZ*(.05f*MathF.Sin(a*3));}).ToArray(),Enumerable.Range(0,19).Select(j=>.02f+.09f*MathF.Sin(j/18f*MathF.PI)).ToArray(),SZ,.013f,TwoLionRed,Surface.Mint);}
        FuryReaction(c,m,1.05f,.061f);HcBurst(c,HcWorld(m),1.05f,2.9f,11);Quake(c,1.05f,.031f,.11f);Slivers(f,q,(q-spot).Normalized(),1.61f,13,TwoLionRed,1.053f,.13f);Brief(f.Light("Spines land",q+face*.5f,2.51f,TwoLionRed,Surface.Starburst,.83f),1.021f,.197f,.3f);
        TwoCoat(f,"two_lionfish",p=>p.Name=="Lion skin"?0:p.Name=="Lion banner"?1:p.Name is "Lion spine" or "Lion horn"?2:p.Name=="Lion eye"?3:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.531f,.853f)*(1-Ease(t,1.571f,1.971f)));s.SetShaderParameter("flash",Crest((t-1.021f)/.23f));});
        TwoStrip(f);
        return .853f;
    }

    // ── Brine Spray. A squid with a paper lantern for a body. It hands the foe one trouble and leaves it in the dark to find out which.
    float TwoLanternSquid(Casting c)
    {
        c.Beats(.613f,.871f,1.713f,2.713f);
        var f=DrillFloor(c,2.713f);int m=c.Marks[0];bool held=!TwoStudy!.Miss,carry=!TwoStudy.Off;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var body=TwoBody(c);
        SocketLight(f,()=>body()+SZ*.31f,.007f,.311f,TwoSquidRose);var spot=q-x*1.51f-flat*.31f+SZ*1.27f;const float big=1.21f;
        float Size(float t)=>Math.Max(.05f,Ease(t,.131f,.511f)*(1-Ease(t,2.171f,2.571f)))*big;float Jet(float t)=>Crest((t-.871f)/.31f);
        Vector3 At(float t)=>(body()+SZ*.57f).Lerp(spot,Ease(t,.191f,.711f)).Lerp(body()+SZ*.57f,Ease(t,1.971f,2.551f))+SZ*(.61f*Crest(Ease(t,.191f,.711f))+.09f*MathF.Sin(t*4))-x*(.37f*Ease(t,1.031f,1.171f)*(1-Ease(t,1.371f,1.831f)));
        // The mantle leans away from the foe, so the arms point at it.
        Basis Lie(float t)=>TwoAlong((-x*(.35f+.45f*Ease(t,.571f,.871f)*(1-Ease(t,1.871f,2.171f)))+SZ).Normalized(),flat);
        var mantle=f.Hub("Squid mantle",default);mantle.StartAt=.129f;SpUntil(mantle,2.573f,0);mantle.Animate=(p,t)=>{t+=.129f;p.Node.Position=At(t);p.Node.Basis=Lie(t)*new Basis(SX,.13f*MathF.Sin(t*3));float g=1+.13f*Jet(t)*(t<1.02f?1:-1)+.05f*MathF.Sin(t*7);p.Node.Scale=new Vector3(2-g,g,g)*Size(t);};
        Vector3[] B(float u,float r)=>TwoRing(SX*u,SY,SZ,r,r,20);
        TwoSolid(f,mantle,"Squid skin",[B(-.17f,.21f),B(-.05f,.31f),B(.21f,.37f),B(.57f,.36f),B(.91f,.27f),B(1.21f,.13f),B(1.41f,.02f)],TwoSquidRose,Surface.Mint,true);
        foreach(int s in new[]{-1,1}){var fin=f.Hub("Squid fin seat",default);fin.StartAt=.129f;SpUntil(fin,2.573f,0);fin.Animate=(p,t)=>{t+=.129f;p.Node.Position=At(t)+Lie(t)*(SX*.93f)*Size(t);p.Node.Basis=Lie(t)*new Basis(SX,s*.41f*MathF.Sin(t*9));p.Node.Scale=Vector3.One*Size(t);};TwoPlate(f,fin,"Squid fin",TwoSmooth(6,-SX*.41f+SY*s*.23f,SX*.05f+SY*s*.67f,SX*.47f+SY*s*.05f),[.05f,.17f,.25f,.27f,.23f,.13f,.02f],SZ,.021f,TwoSquidRose,Surface.Mint);}
        var head=f.Hub("Squid head",default);head.StartAt=.129f;SpUntil(head,2.573f,0);head.Animate=(p,t)=>{t+=.129f;p.Node.Position=At(t)-Lie(t)*(SX*.31f)*Size(t);p.Node.Basis=Lie(t);p.Node.Scale=Vector3.One*Size(t);};TwoSolid(f,head,"Squid skin",[B(-.21f,.13f),B(-.07f,.24f),B(.09f,.25f),B(.21f,.17f)],TwoSquidRose,Surface.Mint,true);
        foreach(int s in new[]{-1,1})On(f.Ovoid("Squid eye",SY*s*.21f+SZ*.11f-SX*.01f,SY*s+SZ*.7f,.31f,.21f,TwoLure,Surface.Mint),head);
        const int joints=7;
        for(int k=0;k<8;k++){int arm=k;float a0=k*.7854f+.2f;
            for(int j=0;j<joints;j++){int n=j;var bone=f.Hub($"Squid arm {j}",default);bone.StartAt=.129f;SpUntil(bone,2.573f,0);
                Vector3 P(float v,float t){var o=SY*MathF.Cos(a0)+SZ*MathF.Sin(a0);float spread=.13f+.29f*Jet(t)+.11f*MathF.Sin(t*3+arm);float wave=.13f*MathF.Sin(t*6-v*5+arm*1.3f)*v;return -SX*(.49f+1.13f*v)+o*(.13f+spread*MathF.Sin(v*2.6f)+wave);}
                bone.Animate=(p,t)=>{t+=.129f;var b=Lie(t);var a=P(n/(float)joints,t);var e=P((n+1f)/joints,t);p.Node.Position=At(t)+b*((a+e)*.5f)*Size(t);p.Node.Basis=TwoAlong(b*(e-a),b*SY);p.Node.Scale=new Vector3(a.DistanceTo(e)*1.17f,1,1)*Size(t);};
                float g=.083f*(1-.87f*(j+.5f)/joints);TwoSolid(f,bone,"Squid arm",[TwoRing(-SX*.5f,SY,SZ,g*1.1f,g*1.1f,8),TwoRing(SX*.5f,SY,SZ,g*.9f,g*.9f,8)],TwoSquidRose,Surface.Mint,true);}}
        // The two long arms bring the trouble from the friend it was on. A small knot of thorns, passed like a letter.
        if(carry){
            var burr=f.Hub("Passed burr",default);burr.StartAt=.031f;SpUntil(burr,2.471f,0);var from=body()+SZ*.2f;
            burr.Animate=(p,t)=>{t+=.031f;var hold=At(t)-Lie(t)*(SX*1.71f)*Size(t);var a=(body()+SZ*.31f+face*.41f).Lerp(hold,Ease(t,.331f,.671f)).Lerp(q+face*.47f-SZ*.17f,Ease(t,.891f,1.05f));p.Node.Position=a;p.Node.Basis=new Basis(face,t*(t<1.05f?5:.5f));p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,.031f,.191f)*(1-Ease(t,2.271f,2.459f)));};
            for(int k=0;k<9;k++){float a=k*2.4f,z=1-(k+.5f)/4.5f,r=MathF.Sqrt(1-z*z);var o=SX*(r*MathF.Cos(a))+SY*(r*MathF.Sin(a))+SZ*z;TwoShard(f,burr,"Trouble",o*.05f,o*.31f,.071f,5,TwoBurr,Surface.Mint,.2f,.2f);}
        }
        // Ink. It leaves in one breath, opens round the head of the foe and stays there turning over.
        for(int k=0;k<15;k++){int n=k;float a=k*2.39996f,z=1-(k+.5f)/7.5f,r=MathF.Sqrt(Math.Max(0,1-z*z));var o=x*(r*MathF.Cos(a))+face*(r*MathF.Sin(a))+SZ*z;float go=.911f+.007f*k;bool stay=held&&k%5!=4;var puff=f.Hub("Ink",default);puff.StartAt=go;float gone=stay?2.231f+.017f*k:1.531f+.013f*k;SpUntil(puff,gone,0);var eyes=q+SZ*.49f;
            puff.Animate=(p,t)=>{t+=go;var a1=At(go)-Lie(go)*(SX*.63f)*big;float u=Math.Clamp((t-go)/.147f,0,1);float w=1.3f*Math.Max(0,t-1.05f);var turn=new Basis(SZ,w);p.Node.Position=a1.Lerp(eyes+turn*o*(.41f+(stay?.05f*MathF.Sin(t*5+n):.9f*Math.Max(0,t-1.05f))),u);p.Node.Basis=new Basis(o.Cross(SZ).Normalized(),t*1.7f)*new Basis(SZ,n);float g=(.23f+.77f*u)*(1-Ease(t,gone-.231f,gone-.013f));p.Node.Scale=Vector3.One*Math.Max(.03f,g)*(1+.15f*MathF.Sin(n*2.1f+t*3));};
            float s0=.21f+.05f*(k%3);TwoSolid(f,puff,"Ink",Enumerable.Range(0,6).Select(j=>{float v=(j+.5f)/6*MathF.PI;return TwoRing(SZ*(-s0*MathF.Cos(v)),SX,SY,s0*MathF.Sin(v)*(1+.13f*MathF.Sin(j*2+n)),s0*MathF.Sin(v),9,j*.2f);}).ToArray(),TwoInkBlue,Surface.Mint,true);}
        FuryReaction(c,m,1.05f,.067f);HcBurst(c,HcWorld(m),1.05f,3.1f,9);Quake(c,1.05f,.037f,.12f);Slivers(f,q+SZ*.4f,x,1.73f,13,TwoInkBlue,1.053f,.15f);Brief(f.Light("Ink bursts",q+SZ*.4f+face*.5f,2.61f,TwoSquidRose,Surface.Starburst,.83f),1.021f,.211f,.3f);
        TwoCoat(f,"two_lanternsquid",p=>p.Name=="Squid skin"?0:p.Name=="Squid fin"?1:p.Name=="Squid arm"?2:p.Name=="Squid eye"?3:p.Name=="Ink"?4:p.Name=="Trouble"?5:-1,(p,s,t)=>{s.SetShaderParameter("along",p.Parent!.Name.StartsWith("Squid arm ")&&int.TryParse(p.Parent.Name["Squid arm ".Length..],out int no)?no:0);s.SetShaderParameter("wake",Ease(t,.471f,.871f)*(1-Ease(t,1.971f,2.371f)));s.SetShaderParameter("spent",Ease(t,.931f,1.071f)*(1-Ease(t,1.571f,2.071f)));});
        TwoStrip(f);
        return .871f;
    }

    // ── Gust. A ray as wide as the whole line. It never touches anybody. The water it pushes in front of it does.
    float TwoSkyManta(Casting c)
    {
        c.Beats(.671f,.883f,1.671f,2.671f);
        var f=DrillFloor(c,2.671f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var mid=c.Marks.Select(i=>HcFoot(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;mid.Z=0;var body=TwoBody(c);var home=HcFoot(c,c.Who.Id);home.Z=0;var way=((mid-home) with{Z=0}).Normalized();var side=SZ.Cross(way);
        SocketLight(f,()=>body()+SZ*.31f,.007f,.291f,TwoRayBlue);var pool=home+way*1.51f-side*.0f;
        TwoGround(f,"two_ground_brine",0,pool,1.71f,1.23f,side,.071f,1.171f,TwoRayBlue,TwoStarSpot,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.231f,.571f)*(1-Ease(t,.731f,1.031f))));
        var exit=mid+way*2.31f;TwoGround(f,"two_ground_brine",0,exit,1.61f,1.07f,side,1.171f,2.531f,TwoRayBlue,TwoStarSpot,0,(s,t)=>s.SetShaderParameter("run",Ease(t,1.371f,1.671f)*(1-Ease(t,1.871f,2.171f))));
        // Up out of one water, over the heads of the line, down into the other.
        Vector3 Way(float u)=>pool.Lerp(exit,u)+SZ*(-1.7f+4.07f*MathF.Pow(Math.Max(0,MathF.Sin(MathF.PI*Math.Clamp(u,0,1))),.61f));
        float Go(float t)=>.47f*Ease(t,.271f,.883f)+.17f*Math.Clamp((t-.853f)/.31f,0,1)+.36f*Ease(t,1.131f,1.931f);const float big=1.43f;
        Basis Lie(float t){var d=Way(Go(t)+.013f)-Way(Go(t)-.013f);return TwoAlong(d.Normalized(),SZ)*new Basis(SX,.09f*MathF.Sin(t*3));}
        float Beat(float t)=>.31f*MathF.Sin(t*7)*(1-Ease(t,.831f,.911f))+.71f*Ease(t,.831f,.971f)*(1-Ease(t,.991f,1.071f))-.61f*Ease(t,.991f,1.071f)*(1-Ease(t,1.171f,1.471f))+.21f*MathF.Sin(t*6)*Ease(t,1.371f,1.571f);
        var ray=f.Hub("Manta",default);ray.StartAt=.271f;SpUntil(ray,1.971f,0);ray.Animate=(p,t)=>{t+=.271f;p.Node.Position=Way(Go(t));p.Node.Basis=Lie(t);p.Node.Scale=Vector3.One*big;};
        Vector3[] B(float u,float wide,float high)=>TwoRing(SX*u,SY,SZ,wide,high,20);
        TwoSolid(f,ray,"Manta skin",[B(-.87f,.07f,.05f),B(-.57f,.27f,.11f),B(-.13f,.43f,.19f),B(.27f,.45f,.21f),B(.57f,.41f,.17f),B(.73f,.33f,.1f)],TwoRayBlue,Surface.Mint,true);
        const int ribs=7;
        foreach(int s in new[]{-1,1}){
            On(f.Ovoid("Manta eye",SX*.57f+SY*s*.43f+SZ*.03f,SY*s,.13f,.1f,TwoLure,Surface.Mint),ray);TwoPlate(f,ray,"Manta skin",TwoSmooth(6,SX*.63f+SY*s*.31f,SX*.93f+SY*s*.37f-SZ*.05f,SX*1.17f+SY*s*.23f-SZ*.13f),[.11f,.11f,.1f,.09f,.07f,.05f,.02f],SY,.027f,TwoRayBlue,Surface.Mint);
            // A wing is seven strips, each hung on the one before, so a beat runs out along it to the tip.
            for(int j=0;j<ribs;j++){int n=j;var strip=f.Hub($"Manta wing {j}",default);strip.StartAt=.271f;SpUntil(strip,1.971f,0);
                Vector3 P(float v,float t){float y=0,z=0;for(int i=0;i<6;i++){float w=v*(i+.5f)/6;float a=Beat(t-.071f*w)*(.5f+1.1f*w);y+=MathF.Cos(a);z+=MathF.Sin(a);}return SY*s*(.33f+1.57f*v*y/6)+SZ*(1.57f*v*z/6);}
                strip.Animate=(p,t)=>{t+=.271f;var b=Lie(t);var a=P(n/(float)ribs,t);var e=P((n+1f)/ribs,t);p.Node.Position=Way(Go(t))+b*((a+e)*.5f)*big;p.Node.Basis=b*TwoAlong(e-a,SZ);p.Node.Scale=new Vector3(a.DistanceTo(e)*1.003f,1,1)*big;};
                float V(float v)=>.71f*(1-v)*(1-.21f*v)+.015f;float H(float v)=>.13f*(1-v)+.013f;float F(float v)=>.13f-.71f*v*v;float u0=j/(float)ribs,u1=(j+1f)/ribs;float turn=-s;
                Vector3[] E(float at,float v)=>TwoRing(SX*at+SY*(turn*F(v)),SY,SZ,V(v),H(v),14);TwoSolid(f,strip,"Manta skin",[E(-.5f,u0),E(0,(u0+u1)*.5f),E(.5f,u1)],TwoRayBlue,Surface.Mint,true);}
        }
        for(int k=0;k<8;k++){int n=k;var link=f.Hub("Manta tail",default);link.StartAt=.271f;SpUntil(link,1.971f,0);link.Animate=(p,t)=>{t+=.271f;var a=Way(Go(t-.021f*n))-Lie(t-.021f*n)*(SX*(.81f+.23f*n))*big;var b=Way(Go(t-.021f*(n+1)))-Lie(t-.021f*(n+1))*(SX*(1.04f+.23f*n))*big;a+=side*(.07f*MathF.Sin(t*7-n));b+=side*(.07f*MathF.Sin(t*7-n-1));p.Node.Position=(a+b)*.5f;p.Node.Basis=TwoAlong(a-b,SZ);p.Node.Scale=new Vector3(a.DistanceTo(b)*1.05f,1,1);};float g=.057f*(1-.1f*k);TwoSolid(f,link,"Manta skin",[TwoRing(-SX*.5f,SY,SZ,g*.9f,g*.9f,8),TwoRing(SX*.5f,SY,SZ,g,g,8)],TwoRayBlue,Surface.Mint,true);}
        // The push: three bowed walls of water that leave the wings on the down beat and run through the line.
        for(int k=0;k<3;k++){int n=k;float go=.931f+.047f*k;var wall=f.Hub("Pushed water",default);wall.StartAt=go;SpUntil(wall,go+.531f,0);wall.Animate=(p,t)=>{float u=t/.531f;p.Node.Position=mid-way*(1.13f-.35f*n)+way*(3.13f*u)+SZ*.03f;p.Node.Basis=TwoAlong(way,SZ);float g=Ease(u,0,.23f)*(1-Ease(u,.67f,.97f));p.Node.Scale=new Vector3(1,.7f+.3f*Ease(u,0,.4f),Math.Max(.03f,g));};
            TwoPlate(f,wall,"Pushed water",Enumerable.Range(0,17).Select(j=>{float v=(j-8)/8f;return SY*(2.31f*v)-SX*(.93f*v*v)+SZ*(.41f+.09f*MathF.Sin(j*1.9f+n));}).ToArray(),Enumerable.Range(0,17).Select(j=>(.61f-.09f*n)*(.13f+.87f*MathF.Sin((j+.5f)/17f*MathF.PI))).ToArray(),SX,.043f,TwoStarSpot,Surface.Mint);}
        foreach(int m in c.Marks){var h=HcChest(c,m);FuryReaction(c,m,1.05f,.063f);HcBurst(c,HcWorld(m),1.05f,3.1f,11);Slivers(f,h,way,1.93f,13,TwoStarSpot,1.053f,.15f);Brief(f.Light("Water passes",h+face*.4f,2.53f,TwoRayBlue,Surface.Starburst,.83f),1.021f,.201f,.3f);}
        Quake(c,1.05f,.047f,.14f);
        TwoCoat(f,"two_skymanta",p=>p.Name=="Manta skin"?0:p.Name=="Manta eye"?1:p.Name=="Pushed water"?2:-1,(p,s,t)=>{s.SetShaderParameter("along",p.Parent!.Name.StartsWith("Manta wing ")&&int.TryParse(p.Parent.Name["Manta wing ".Length..],out int no)?no+1:0);s.SetShaderParameter("wake",Ease(t,.531f,.883f)*(1-Ease(t,1.471f,1.871f)));s.SetShaderParameter("beat",Crest((t-.931f)/.41f));});
        TwoStrip(f);
        return .883f;
    }

    // ── Undercurrent. A sea lily: half flower and half hunger. It shuts round the foe and what it swallows comes up another stem.
    float TwoSeaLily(Casting c)
    {
        c.Beats(.631f,.891f,1.671f,2.711f);
        var f=DrillFloor(c,2.711f);int m=c.Marks[0],own=c.Who.Id;float take=TwoStudy!.Awake?.55f:.45f;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;var body=TwoBody(c);var hole=foot-flat*1.23f-x*.41f;
        SocketLight(f,()=>body()+SZ*.31f,.007f,.293f,TwoLilyGold);
        TwoGround(f,"two_ground_brine",1,hole+flat*.21f,1.33f,1.07f,x,.111f,2.611f,TwoLilyGold,TwoSquidRose,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.571f,1.071f)*(1-Ease(t,1.771f,2.171f))));
        float Up(float t)=>Ease(t,.311f,.731f)-Ease(t,1.971f,2.391f);float Shut(float t)=>Ease(t,.911f,1.05f)*(1-Ease(t,1.571f,1.931f));
        // The stalk bows over the foe from behind. The cup hangs above its head and the arms hang down round it.
        Vector3 Stem(float u,float t){float h=2.93f+.09f*MathF.Sin(t*3);var a=hole;var b=hole-flat*.61f+SZ*(h*1.03f);var e=foot+flat*.03f+SZ*(h-.17f*Shut(t));float w=1-u;return a*(w*w)+b*(2*w*u)+e*(u*u)-SZ*(4.1f*(1-Up(t)));}
        const int rungs=15;for(int k=0;k<rungs;k++){int n=k;float u=(k+.5f)/rungs;var disc=f.Hub($"Lily stem {k}",default);disc.Animate=(p,t)=>{var a=Stem(u-.5f/rungs,t);var b=Stem(u+.5f/rungs,t);p.Node.Position=(a+b)*.5f;p.Node.Basis=TwoAlong(b-a,flat)*new Basis(SX,n*.31f);float gulp=.37f*Crest((t-1.171f-.031f*(rungs-n))/.171f);p.Node.Scale=new Vector3(a.DistanceTo(b),1+gulp,1+gulp);};float g=.105f-.031f*u;TwoSolid(f,disc,"Lily stem",[TwoRing(-SX*.5f,SY,SZ,g*.71f,g*.71f,5),TwoRing(-SX*.17f,SY,SZ,g*1.37f,g*1.37f,5),TwoRing(SX*.17f,SY,SZ,g*1.37f,g*1.37f,5),TwoRing(SX*.5f,SY,SZ,g*.71f,g*.71f,5)],TwoLilyGold,Surface.Mint,true);
            if(k is 3 or 6 or 9)for(int s=0;s<5;s++){float a=s*1.2566f;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);TwoPart(f,disc,"Lily curl",TwoSmooth(7,o*.09f,o*.37f+SX*.7f,o*.53f+SX*2.1f,o*.41f+SX*2.9f),o,'F',.021f,TwoLilyGold,Surface.Mint);}}
        var cup=f.Hub("Lily cup",default);cup.Animate=(p,t)=>{p.Node.Position=Stem(1,t);p.Node.Basis=TwoAlong(-SZ-flat*.05f,flat)*new Basis(SX,.3f*MathF.Sin(t*2));p.Node.Scale=Vector3.One*(1+.11f*Crest((t-1.05f)/.27f));};TwoSolid(f,cup,"Lily cup",[TwoRing(-SX*.21f,SY,SZ,.07f,.07f,10),TwoRing(-SX*.05f,SY,SZ,.25f,.25f,10),TwoRing(SX*.17f,SY,SZ,.33f,.33f,10),TwoRing(SX*.27f,SY,SZ,.27f,.27f,10)],TwoSquidRose,Surface.Mint,true);
        const int arms=10,joints=8;
        for(int k=0;k<arms;k++){int arm=k;float a0=k*Mathf.Tau/arms+.17f;
            for(int j=0;j<joints;j++){int n=j;var bone=f.Hub($"Lily arm {j}",default);
                // Open, an arm goes out and up like a feather. Shut, it comes in under the foe.
                Vector3 P(float v,float t){float s=Shut(t),open=Ease(t,.571f,.871f)*(1-Ease(t,1.871f,2.171f));var o=(x*MathF.Cos(a0)+flat*MathF.Sin(a0)).Normalized();float r=.27f,z=-.17f;const int steps=8;float bend=Mathf.Lerp(Mathf.Lerp(1.37f,.13f,open),.41f,s);for(int i=0;i<steps;i++){float w=v*(i+.5f)/steps;float a=bend+(1-s)*(-.31f*w+.17f*MathF.Sin(t*3+arm)*w)+s*(1.57f*w);r+=MathF.Cos(a)*2.27f*v/steps*(s>.5f?.77f:.77f);z-=MathF.Sin(a)*2.27f*v/steps*(.77f+.13f*s);}return Stem(1,t)+o*r+SZ*z;}
                bone.Animate=(p,t)=>{var a=P(n/(float)joints,t);var e=P((n+1f)/joints,t);p.Node.Position=(a+e)*.5f;p.Node.Basis=TwoAlong(e-a,(Stem(1,t)-(a+e)*.5f).Normalized());p.Node.Scale=new Vector3(a.DistanceTo(e)*1.09f,1,1);};
                float g=.071f*(1-.8f*(j+.5f)/joints);TwoSolid(f,bone,"Lily arm",[TwoRing(-SX*.5f,SY,SZ,g*1.1f,g,6),TwoRing(SX*.5f,SY,SZ,g*.93f,g*.83f,6)],TwoSquidRose,Surface.Mint,true);
                foreach(int s in new[]{-1,1})foreach(float u in new[]{-.27f,.23f})TwoPlate(f,bone,"Lily pinnule",[SX*u+SY*s*g*.7f,SX*(u+.31f)+SY*s*(.15f-.007f*j),SX*(u+.47f)+SY*s*(.27f-.017f*j)],[.021f,.031f,.007f],SZ,.009f,TwoLilyGold,Surface.Mint);}}
        FuryReaction(c,m,1.05f,.071f);HcBurst(c,HcWorld(m),1.05f,3.3f,12);Quake(c,1.05f,.045f,.13f);Slivers(f,q,SZ,1.71f,15,TwoLilyGold,1.053f,.14f);Brief(f.Light("Lily shuts",q+face*.6f,2.83f,TwoLilyGold,Surface.Starburst,.85f),1.021f,.211f,.3f);
        TwoDrawn(f,c,m,1.171f,.8f,.8f-take,TwoTide,()=>body()+SZ*.6f,.61f);
        TwoCoat(f,"two_sealily",p=>p.Name=="Lily stem"?0:p.Name=="Lily arm"?1:p.Name=="Lily pinnule"?2:p.Name=="Lily cup"?3:p.Name=="Lily curl"?4:-1,(p,s,t)=>{var h=p.Parent!.Name;s.SetShaderParameter("along",h.StartsWith("Lily stem ")&&int.TryParse(h["Lily stem ".Length..],out int no)?no:h.StartsWith("Lily arm ")&&int.TryParse(h["Lily arm ".Length..],out int na)?na:0);s.SetShaderParameter("wake",Ease(t,.571f,.891f)*(1-Ease(t,1.871f,2.271f)));s.SetShaderParameter("gulp",t<1.171f||t>1.871f?-9:rungs*(1-(t-1.171f)/.631f));});
        TwoStrip(f);
        return .891f;
    }
}
