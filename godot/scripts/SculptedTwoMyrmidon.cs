using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Reef Myrmidon. A soldier of the drowned cities. It fights at arm's length, and the sea comes up with it wherever it stands:
// sawfish and shrimp for a thrust, a lobster for a charge, dolphins and a whale for the friends behind the shield.
public partial class Valley
{
    static readonly Color TwoTideGlass=new("3fd0d8"),TwoDeepTeal=new("14606e"),TwoSprayWhite=new("e9fffb"),TwoOrichalc=new("ffb765"),TwoEmberShell=new("ff5a2e"),TwoPeacock=new("23d6a4"),TwoClubRose=new("ff4f8b"),TwoPuffGold=new("ffd06a"),TwoSunkBronze=new("4fa38f"),TwoStarCoral=new("ff8a5c"),TwoWhaleBlue=new("a9d4ff"),TwoAbyss=new("1b1440"),TwoLure=new("ffe79a");

    // ── Sunder. The three tines let go of a sawfish made of sea light. One stroke of the saw and the breastplate comes in two.
    float TwoSawfish(Casting c)
    {
        c.Beats(.471f,.631f,1.151f,1.971f);
        var f=DrillFloor(c,1.971f);int m=c.Marks[0];bool held=!TwoStudy!.Miss;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var palm=TwoPalm(c);
        SocketLight(f,palm,.263f,.491f,TwoTideGlass);
        float Size(float t)=>Math.Max(.04f,Ease(t,.281f,.491f)*(1-Ease(t,1.451f,1.831f)))*1.13f;
        // Raised over the shoulder, down across the chest on the hit, and two short strokes to finish the cut.
        float Pitch(float t)=>.97f*Ease(t,.331f,.631f)-1.47f*Ease(t,.661f,.79f)+.31f*Ease(t,1.071f,1.271f);
        float Saw(float t)=>t<.79f||t>1.11f?0:.27f*MathF.Sin((t-.79f)*39)*(1-Ease(t,1.031f,1.11f));
        Vector3 At(float t){var hold=q-x*1.93f+flat*.53f+SZ*(.31f+.13f*MathF.Sin(t*5));var a=palm().Lerp(hold,Ease(t,.291f,.611f));return a.Lerp(palm(),Ease(t,1.271f,1.811f))+SZ*(.71f*Crest(Ease(t,1.271f,1.811f)))+x*Saw(t);}
        Basis Lie(float t)=>TwoAlong(x-flat*.13f,SZ)*new Basis(SY,-Pitch(t))*new Basis(SZ,2.9f*Ease(t,1.311f,1.531f));
        var fish=f.Hub("Sawfish",default);fish.StartAt=.283f;SpUntil(fish,1.837f,0);fish.Animate=(p,t)=>{t+=.283f;p.Node.Position=At(t);p.Node.Basis=Lie(t)*new Basis(SX,.13f*MathF.Sin(t*13));p.Node.Scale=Vector3.One*Size(t);};
        Vector3[] B(float u,float wide,float high,float z=0)=>TwoRing(SX*u+SZ*z,SY,SZ,wide,high,16);
        TwoSolid(f,fish,"Saw skin",[B(-.71f,.09f,.17f),B(-.53f,.15f,.21f),B(-.13f,.29f,.27f),B(.31f,.43f,.29f),B(.67f,.41f,.23f),B(.91f,.27f,.15f),B(1.01f,.13f,.09f)],TwoTideGlass,Surface.Mint,true);
        // The saw stands on its edge. It is as long as the fish.
        TwoCut(f,fish,"Saw blade",[SX*.87f+SZ*.13f,SX*1.61f+SZ*.12f,SX*2.31f+SZ*.09f,SX*2.51f,SX*2.31f-SZ*.09f,SX*1.61f-SZ*.12f,SX*.87f-SZ*.13f],SY*.053f,TwoSprayWhite,Surface.Mint,.031f);
        for(int k=0;k<11;k++)foreach(int s in new[]{-1,1}){float u=1.05f+.131f*k;TwoShard(f,fish,"Saw tooth",SX*u+SZ*s*.09f,SX*(u+.05f)+SZ*s*(.31f-.007f*k),.047f,4,TwoSprayWhite,Surface.Mint,.3f,0);}
        foreach(int s in new[]{-1,1}){TwoPlate(f,fish,"Saw fin",TwoSmooth(6,SX*.41f+SY*s*.31f,SX*.27f+SY*s*.67f+SZ*.05f,-SX*.09f+SY*s*1.01f),[.35f,.33f,.29f,.24f,.17f,.1f,.03f],SZ,.021f,TwoTideGlass,Surface.Mint);On(f.Ovoid("Saw eye",SX*.79f+SY*s*.27f+SZ*.15f,SY*s+SZ*.5f,.13f,.1f,TwoOrichalc,Surface.Mint),fish);}
        foreach(var (u,h) in new[]{(.03f,.47f),(-.41f,.41f)})TwoPlate(f,fish,"Saw fin",TwoSmooth(5,SX*(u+.11f)+SZ*.21f,SX*(u-.05f)+SZ*(.21f+h*.6f),SX*(u-.27f)+SZ*(.21f+h)),[.19f,.17f,.13f,.09f,.05f,.01f],SY,.019f,TwoTideGlass,Surface.Mint);
        var tail=f.Hub("Saw tail",default);tail.StartAt=.283f;SpUntil(tail,1.837f,0);tail.Animate=(p,t)=>{t+=.283f;p.Node.Position=At(t)+Lie(t)*(-SX*.67f)*Size(t);p.Node.Basis=Lie(t)*new Basis(SZ,.51f*MathF.Sin(t*17));p.Node.Scale=Vector3.One*Size(t);};
        TwoSolid(f,tail,"Saw skin",[B(.05f,.1f,.18f),B(-.31f,.07f,.13f),B(-.61f,.04f,.08f)],TwoTideGlass,Surface.Mint,true);foreach(int s in new[]{-1,1})TwoPlate(f,tail,"Saw fin",TwoSmooth(5,-SX*.51f,-SX*.77f+SZ*s*.27f,-SX*1.07f+SZ*s*(s>0?.61f:.41f)),[.11f,.13f,.13f,.11f,.07f,.01f],SY,.019f,TwoTideGlass,Surface.Mint);
        // The foe's own guard, seen for once: a breastplate that lights as the saw comes near.
        foreach(int s in new[]{-1,1}){
            int n=s;var half=f.Hub("Breastplate",default);half.StartAt=.447f;SpUntil(half,held?1.697f:1.557f,0);var o0=q+face*.41f+SZ*.05f;
            half.Animate=(p,t)=>{t+=.447f;float v=held?Math.Max(0,t-.857f):0;p.Node.Position=o0+(x*n*.83f+face*.5f)*v+SZ*(.9f*v-4.3f*v*v)*(v>0?1:0);if(p.Node.Position.Z<.09f)p.Node.Position=p.Node.Position with{Z=.09f};p.Node.Basis=new Basis(new Basis(face,-n*Math.Min(1.35f,v*3.1f)).GetRotationQuaternion());p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,.447f,.601f)*(1-Ease(t,held?1.471f:1.311f,held?1.681f:1.541f)));};
            // Cut edges have the shape of the teeth that made them.
            var edge=Enumerable.Range(0,9).Select(j=>x*(n*(held?.021f:.004f)+(j%2==0?.05f:-.05f))+SZ*(.41f-.1025f*j)).ToArray();
            TwoCut(f,half,"Plate",[..edge,x*n*.29f-SZ*.37f,x*n*.41f-SZ*.05f,x*n*.47f+SZ*.27f,x*n*.27f+SZ*.43f],face*.047f,TwoOrichalc,Surface.Bronze,.037f);
        }
        FuryReaction(c,m,.78f,.067f);HcBurst(c,HcWorld(m),.78f,3.1f,11);Quake(c,.78f,.041f,.13f);Slivers(f,q+face*.4f,(x-SZ*.6f).Normalized(),1.83f,17,TwoOrichalc,.783f,.14f);Brief(f.Light("Saw bites",q+face*.6f,2.77f,TwoTideGlass,Surface.Starburst,.85f),.751f,.211f,.3f);
        TwoCoat(f,"two_sawfish",p=>p.Name=="Saw skin"?0:p.Name=="Saw blade"?1:p.Name=="Saw tooth"?2:p.Name=="Saw fin"?3:p.Name=="Saw eye"?4:p.Name=="Plate"?5:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.431f,.711f)*(1-Ease(t,1.311f,1.671f)));s.SetShaderParameter("bite",Ease(t,.751f,.78f)*(1-Ease(t,.911f,1.271f)));});
        TwoStrip(f);
        return .631f;
    }

    // ── Rally. Dolphins of living water go over the heads of the party, each through a hoop of gold spray. The hoop comes down round
    // the friend like a crown that has slipped.
    float TwoDolphinHoops(Casting c)
    {
        c.Beats(.631f,.859f,1.671f,2.731f);
        var f=DrillFloor(c,2.731f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var home=HcChest(c,c.Who.Id);var order=c.Marks.OrderBy(i=>HcFoot(c,i).Dot(x)).ToArray();
        var line=order.Select(i=>HcFoot(c,i) with{Z=0}).ToArray();var a0=line[0]-x*1.71f-flat*.31f;var a1=line[^1]+x*1.71f-flat*.31f;var run=(a1-a0).Normalized();
        SocketLight(f,TwoPalm(c),.007f,.231f,TwoTideGlass);
        TwoGround(f,"two_ground_drowned",0,(a0+a1)*.5f,a0.DistanceTo(a1)*.53f,1.47f,run,.071f,2.631f,TwoTideGlass,TwoSprayWhite,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.471f,1.05f)*(1-Ease(t,1.771f,2.271f))));
        const int links=11;float[] fat=[.23f,.34f,.41f,.45f,.45f,.44f,.38f,.29f,.2f,.13f,.09f];
        for(int i=0;i<order.Length;i++){
            int m=order[i],lane=i;float lag=.031f*(i-1);var foot=line[i];float top=HcCrown(c,m).Z+1.13f;var peak=foot+SZ*top;
            Vector3 Way(float u)=>foot+run*((u-.5f)*3.3f)+SZ*(-.93f+(top+.93f)*(1-MathF.Pow(Math.Abs(2*u-1),2.1f)))-flat*(.21f*MathF.Sin(MathF.PI*u));
            float Go(float t)=>(t-.671f-lag)/.77f;
            Vector3 Seat(int k,float t)=>Way(Go(t)-.0337f*(k-2));
            for(int k=0;k<links;k++){
                int n=k;var link=f.Hub($"Dolphin {k}",default);link.StartAt=.601f+lag;SpUntil(link,1.861f+lag,0);
                link.Animate=(p,t)=>{t+=.601f+lag;var a=Seat(n,t);var b=Seat(n+1,t);p.Node.Position=(a+b)*.5f;p.Node.Basis=TwoAlong(a-b,flat);p.Node.Scale=new Vector3(a.DistanceTo(b)*1.17f,1,1);};
                float g0=fat[k],g1=k+1<links?fat[k+1]:.03f;TwoSolid(f,link,"Dolphin skin",[TwoRing(SX*.5f,SY,SZ,g0*.87f,g0,14),TwoRing(default,SY,SZ,(g0+g1)*.44f,(g0+g1)*.51f,14),TwoRing(-SX*.5f,SY,SZ,g1*.87f,g1,14)],TwoTideGlass,Surface.Mint,true);
                if(k==0)TwoShard(f,link,"Dolphin fin",-SX*.3f,SX*1.31f,.15f,8,TwoTideGlass,Surface.Mint,.2f,0);
                if(k==2)foreach(int s in new[]{-1,1})On(f.Ovoid("Dolphin eye",SY*s*.19f+SZ*.03f,SY*s,.1f,.07f,TwoOrichalc,Surface.Mint),link);
            }
            Piece Fin(int at,Vector3 up,float reach,float back,float wide){var fin=f.Hub("Dolphin fin seat",default);fin.StartAt=.601f+lag;SpUntil(fin,1.861f+lag,0);fin.Animate=(p,t)=>{t+=.601f+lag;var a=Seat(at,t);var b=Seat(at+1,t);p.Node.Position=a;p.Node.Basis=TwoAlong(a-b,flat);};return TwoPlate(f,fin,"Dolphin fin",TwoSmooth(5,up*.13f,up*(reach*.6f)-SX*back*.4f,up*reach-SX*back),[wide,wide*.93f,wide*.77f,wide*.53f,wide*.27f,.01f],up.Cross(SX),.019f,TwoTideGlass,Surface.Mint);}
            // The bodies fly on their sides to the camera, so "up" on a dolphin is away from the lawn.
            var back_=TwoAlong(run,flat).Inverse()*SZ;Fin(4,back_,.61f,.31f,.17f);foreach(int s in new[]{-1,1}){Fin(3,(SY*s*.8f-back_*.5f).Normalized(),.57f,.27f,.13f);Fin(10,SY*s,.53f,.37f,.15f);}
            // The hoop stands up out of the sea, waits to be jumped and then drops round its friend.
            var hoop=f.Hub("Spray hoop",default);hoop.StartAt=.431f+lag;SpUntil(hoop,1.771f+lag,0);
            hoop.Animate=(p,t)=>{t+=.431f+lag;float up=Ease(t,.431f+lag,.811f+lag),fall=Ease(t,1.113f+lag,1.391f+lag),sink=Ease(t,1.471f+lag,1.751f+lag);p.Node.Position=(foot-SZ*.93f).Lerp(peak+SZ*.05f,up).Lerp(foot+SZ*.47f,fall)-SZ*(1.03f*sink);p.Node.Basis=TwoAlong(run.Lerp(SZ,fall).Normalized(),flat)*new Basis(SX,t*2.3f);p.Node.Scale=Vector3.One*(1+.17f*Crest((t-1.05f-lag)/.21f)+.13f*fall);};
            TwoPart(f,hoop,"Spray hoop",Enumerable.Range(0,41).Select(j=>{float a=j*.15708f;float r=.73f+.031f*MathF.Sin(a*7);return SY*(r*MathF.Cos(a))+SZ*(r*MathF.Sin(a))+SX*(.05f*MathF.Cos(a*5));}).ToArray(),SX,'V',.087f,TwoOrichalc,Surface.Mint);
            for(int k=0;k<9;k++){float a=k*.69813f;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);TwoShard(f,hoop,"Spray hoop",o*.71f,o*(1.03f+.09f*(k%2))+SX*.05f,.057f,5,TwoOrichalc,Surface.Mint,.4f,.2f);}
            foreach(var (at,u) in new[]{(.783f+lag,.09f),(1.413f+lag,.91f)}){var w=Way(u) with{Z=.05f};for(int k=0;k<6;k++){float a=k*1.0472f;var o=x*MathF.Cos(a)+flat*MathF.Sin(a);int n=k;var jet=f.Hub("Spray",default);jet.StartAt=at;SpUntil(jet,at+.371f,0);jet.Animate=(p,t)=>{p.Node.Position=w+o*(.19f+1.1f*t)+SZ*(2.1f*t-5.9f*t*t);p.Node.Basis=TwoAlong((o*.5f+SZ*(1-3.3f*t)).Normalized(),face);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,0,.05f)*(1-Ease(t,.231f,.361f)));};TwoShard(f,jet,"Dolphin fin",-SX*.13f,SX*.27f,.071f,6,TwoSprayWhite,Surface.Mint,.3f,0);}}
            Brief(f.Light("Hoop lands",HcChest(c,m)+face*.4f,2.31f,TwoOrichalc,Surface.Corona,.7f),1.041f,.451f,.4f);
        }
        Quake(c,1.05f,.021f,.11f);
        TwoCoat(f,"two_dolphin",p=>p.Name=="Dolphin skin"?0:p.Name=="Dolphin fin"?1:p.Name=="Dolphin eye"?2:p.Name=="Spray hoop"?3:-1,(p,s,t)=>{s.SetShaderParameter("along",p.Parent!.Name.StartsWith("Dolphin ")&&int.TryParse(p.Parent.Name["Dolphin ".Length..],out int no)?no:0);s.SetShaderParameter("wake",Ease(t,.671f,.971f)*(1-Ease(t,1.671f,1.971f)));s.SetShaderParameter("flash",Crest((t-1.021f)/.3f));});
        TwoStrip(f);
        return .859f;
    }

    // ── Trident Parry. A small cross fish to look after each friend. Whoever strikes at the friend finds out how it got its spines.
    float TwoPufferGuard(Casting c)
    {
        c.Beats(.671f,.873f,1.931f,2.771f);
        var f=DrillFloor(c,2.771f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();int own=c.Who.Id;var palm=TwoPalm(c);var order=c.Marks.OrderBy(i=>HcFoot(c,i).Dot(x)).ToArray();int tried=order.Length/2;int foe=TwoStudy!.Foes[0];
        SocketLight(f,palm,.007f,.351f,TwoPuffGold);
        for(int i=0;i<order.Length;i++){
            int m=order[i],no=i;var heart=HcChest(c,m);float lag=.041f*i;
            Vector3 Ring(float t){float w=-1.9f+2.3f*(t-.671f)+no;return heart+(x*MathF.Cos(w)+flat*MathF.Sin(w))*.97f+SZ*(.41f+.11f*MathF.Sin(t*4+no));}
            // On the friend that is struck at, the fish is already in the way.
            Vector3 Guard(float t){var a=Ring(t);return no==tried?a.Lerp(heart+(x*.71f-flat*.67f)+SZ*.47f,Ease(t,1.153f,1.373f)*(1-Ease(t,1.771f,2.071f))):a;}
            Vector3 At(float t){float u=Ease(t,.131f+lag,.711f+lag),v=Ease(t,2.231f+lag,2.671f+lag);return palm().Lerp(Guard(t),u).Lerp(palm(),v)+SZ*(.93f*Crest(u)+.71f*Crest(v))+flat*(.21f*MathF.Sin(t*11)*Crest(u));}
            float Big(float t)=>Math.Max(.05f,(.21f+.31f*Ease(t,.171f+lag,.511f+lag)+.48f*Ease(t,.931f,1.05f)-.23f*Ease(t,1.231f,1.471f)*(no==tried?0:1)+(no==tried?.51f*(Ease(t,1.411f,1.461f)-Ease(t,1.671f,1.971f)):0)-.51f*Ease(t,2.071f,2.371f))*(1-.93f*Ease(t,2.391f+lag,2.671f+lag)));
            float Spine(float t)=>Math.Max(.13f,Ease(t,.951f,1.05f)*(1-Ease(t,2.071f,2.291f)));
            Basis Lie(float t){var a=At(t+.03f)-At(t-.03f);a.Z*=.3f;var way=a.LengthSquared()<1e-6f?x:a.Normalized();if(no==tried)way=way.Lerp((HcChest(c,foe)-heart).Normalized(),Ease(t,1.153f,1.373f)*(1-Ease(t,1.771f,2.071f))).Normalized();return TwoAlong(way,SZ)*new Basis(SX,.17f*MathF.Sin(t*7));}
            var ball=f.Hub("Puffer",default);ball.StartAt=.127f+lag;SpUntil(ball,2.683f+lag,0);ball.Animate=(p,t)=>{t+=.127f+lag;p.Node.Position=At(t);p.Node.Basis=Lie(t);p.Node.Scale=Vector3.One*Big(t);};
            TwoSolid(f,ball,"Puffer skin",[TwoRing(-SX*.61f,SY,SZ,.09f,.11f,20),TwoRing(-SX*.47f,SY,SZ,.31f,.31f,20),TwoRing(-SX*.17f,SY,SZ,.51f,.51f,20),TwoRing(SX*.17f,SY,SZ,.53f,.51f,20),TwoRing(SX*.43f,SY,SZ,.37f,.34f,20),TwoRing(SX*.57f,SY,SZ,.17f,.13f,20),TwoRing(SX*.63f,SY,SZ,.11f,.07f,20),TwoRing(SX*.55f,SY,SZ,.05f,.03f,20)],TwoPuffGold,Surface.Mint,true);
            foreach(int s in new[]{-1,1}){On(f.Ovoid("Puffer eye",SX*.37f+SY*s*.37f+SZ*.19f,SX*.5f+SY*s,.27f,.19f,TwoPeacock,Surface.Mint),ball);var fan=f.Hub("Puffer fan",default);fan.StartAt=.127f+lag;SpUntil(fan,2.683f+lag,0);fan.Animate=(p,t)=>{t+=.127f+lag;p.Node.Position=At(t)+Lie(t)*(SY*s*.49f)*Big(t);p.Node.Basis=Lie(t)*new Basis(SX,.6f*s*MathF.Sin(t*41));p.Node.Scale=Vector3.One*Big(t);};TwoPlate(f,fan,"Puffer fin",TwoSmooth(4,default,SY*s*.23f-SX*.11f,SY*s*.41f-SX*.27f),[.09f,.17f,.21f,.17f,.05f],SX,.017f,TwoOrichalc,Surface.Mint);}
            TwoPlate(f,ball,"Puffer fin",TwoSmooth(4,-SX*.57f,-SX*.77f,-SX*1.03f),[.07f,.13f,.21f,.24f,.17f],SY,.019f,TwoOrichalc,Surface.Mint);TwoPlate(f,ball,"Puffer fin",TwoSmooth(4,-SX*.27f+SZ*.43f,-SX*.41f+SZ*.61f,-SX*.61f+SZ*.71f),[.13f,.15f,.13f,.09f,.01f],SY,.017f,TwoOrichalc,Surface.Mint);
            var coat=f.Hub("Puffer spines",default);coat.StartAt=.127f+lag;SpUntil(coat,2.683f+lag,0);coat.Animate=(p,t)=>{t+=.127f+lag;p.Node.Position=ball.Node.Position;p.Node.Basis=Lie(t);p.Node.Scale=Vector3.One*Big(t)*(.61f+.39f*Spine(t));};
            for(int k=0;k<34;k++){float z=1-(k+.5f)/17f,r=MathF.Sqrt(1-z*z),a=k*2.39996f;var o=SX*z*.97f+SY*(r*MathF.Cos(a))+SZ*(r*MathF.Sin(a));if(z>.83f)continue;TwoShard(f,coat,"Puffer spine",o*.43f,o*.83f,.041f,5,TwoSprayWhite,Surface.Mint,.2f,0);}
            Brief(f.Light("Spines out",heart+face*.4f,2.17f,TwoPuffGold,Surface.Corona,.7f),1.041f,.411f,.4f);
        }
        // A blade of shadow tries the guard. It breaks on the spines and three of them go back the way it came.
        {
            var goal=HcChest(c,order[tried])+(x*.93f-flat*.83f)+SZ*.47f;var from=HcChest(c,foe);var dir=(goal-from).Normalized();
            var knife=f.Hub("Trial blade",default);knife.StartAt=1.151f;SpUntil(knife,1.741f,0);knife.Animate=(p,t)=>{t+=1.151f;float u=Math.Clamp((t-1.151f)/.29f,0,1),v=Math.Max(0,t-1.441f);p.Node.Position=from.Lerp(goal,u*u)+(-dir*1.7f+x*.7f)*v+SZ*(1.9f*v-5.1f*v*v);p.Node.Basis=TwoAlong(dir,SZ)*new Basis(SX,u*5)*new Basis(SY,v*13);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,1.151f,1.231f)*(1-Ease(t,1.571f,1.731f)));};
            TwoPlate(f,knife,"Trial blade",TwoSmooth(6,-SX*.43f,SX*.07f,SX*.61f),[.05f,.11f,.14f,.14f,.11f,.07f,.01f],SY,.027f,TwoHarm,Surface.Mint);
            for(int k=0;k<3;k++){int n=k;float go=1.471f+.037f*k;var dart=f.Hub("Thrown spine",default);dart.StartAt=go;SpUntil(dart,go+.431f,0);var hit=from+SZ*(.21f*(k-1))-dir*.17f;dart.Animate=(p,t)=>{float u=Math.Min(1,t/.231f);p.Node.Position=goal.Lerp(hit,u)+SZ*(.37f*Crest(u));p.Node.Basis=TwoAlong(-dir+SZ*(.5f*(1-2*u)*.4f),SZ);p.Node.Scale=Vector3.One*Math.Max(.03f,1-Ease(t,.331f,.421f));};TwoShard(f,dart,"Puffer spine",-SX*.31f,SX*.37f,.061f,5,TwoSprayWhite,Surface.Mint,.2f,0);}
            Quake(c,1.441f,.023f,.09f);Slivers(f,goal,-dir,1.31f,9,TwoPuffGold,1.443f,.11f);Slivers(f,from,dir,1.13f,7,TwoSprayWhite,1.707f,.11f);
        }
        TwoCoat(f,"two_puffer",p=>p.Name=="Puffer skin"?0:p.Name=="Puffer fin"?1:p.Name=="Puffer spine"?2:p.Name=="Puffer eye"?3:p.Name=="Trial blade"?4:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.471f,1.05f)*(1-Ease(t,2.171f,2.571f)));s.SetShaderParameter("flash",Math.Max(Crest((t-1.021f)/.31f),Crest((t-1.421f)/.37f)));});
        TwoStrip(f);
        return .873f;
    }

    // ── Spear Butt. A mantis shrimp in every colour the sea has. It hits so fast that the water itself opens, and that is the second blow.
    float TwoMantisShrimp(Casting c)
    {
        c.Beats(.671f,.891f,1.531f,2.371f);
        var f=DrillFloor(c,2.371f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;var go=(x*.95f+flat*.31f).Normalized();var hole=foot-go*1.83f-flat*.37f;
        SocketLight(f,TwoPalm(c),.271f,.511f,TwoPeacock);
        TwoGround(f,"two_ground_drowned",1,hole,1.29f,1.03f,go,.151f,2.311f,TwoPeacock,TwoClubRose,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.571f,.931f)*(1-Ease(t,1.571f,1.971f))));
        const float big=1.27f;float Up(float t)=>Ease(t,.331f,.631f)-Ease(t,1.611f,2.071f);
        // It sinks back on its tail, and then all of it goes forward at once.
        float Cock(float t)=>Ease(t,.691f,.911f)*(1-Ease(t,.941f,.98f));float Hit(float t)=>Ease(t,.943f,.98f)*(1-Ease(t,1.071f,1.311f));
        Vector3 At(float t)=>hole+go*(.23f*Hit(t)-.19f*Cock(t))-SZ*(3.1f*(1-Up(t)))+SZ*(.05f*MathF.Sin(t*6));
        Basis Lie(float t)=>TwoAlong(go,SZ)*new Basis(SY,-.23f*Cock(t)+.31f*Hit(t));
        Vector3 Spine(float u)=>u<.5f?new Vector3(-.67f+.5f*u,0,-.37f+2.3f*u):new Vector3(-.42f+1.3f*(u-.5f),0,.78f+1.17f*(u-.5f)-1.1f*(u-.5f)*(u-.5f));
        for(int k=0;k<9;k++){
            int n=k;float u=(k+.5f)/9;var ringHub=f.Hub($"Shrimp plate {k}",default);ringHub.Animate=(p,t)=>{var b=Lie(t);p.Node.Position=At(t)+b*Spine(u)*big;var d=(Spine(u+.05f)-Spine(u-.05f)).Normalized();p.Node.Basis=b*TwoAlong(d,SY)*new Basis(SY,.05f*MathF.Sin(t*9-n));p.Node.Scale=Vector3.One*big;};
            float g=.31f+.07f*MathF.Sin(u*3.1f);TwoSolid(f,ringHub,"Shrimp shell",[TwoRing(-SX*.13f,SY,SZ,g*.87f,g*.77f,16),TwoRing(SX*.05f,SY,SZ,g*1.07f,g*.93f,16),TwoRing(SX*.17f,SY,SZ,g*1.01f,g*.87f,16)],TwoPeacock,Surface.Mint,true);
            if(k is >2 and <7)foreach(int s in new[]{-1,1})TwoPart(f,ringHub,"Shrimp leg",TwoSmooth(6,SY*s*g*.7f-SZ*g*.3f,SY*s*.61f-SZ*.41f,SY*s*.53f-SZ*.87f),SX,'J',.045f,TwoOrichalc,Surface.Mint);
        }
        var head=f.Hub("Shrimp head",default);head.Animate=(p,t)=>{var b=Lie(t);p.Node.Position=At(t)+b*Spine(1.03f)*big;p.Node.Basis=b;p.Node.Scale=Vector3.One*big;};
        TwoSolid(f,head,"Shrimp shell",[TwoRing(-SX*.21f,SY,SZ,.31f,.27f,16),TwoRing(SX*.05f,SY,SZ,.33f,.29f,16),TwoRing(SX*.25f,SY,SZ,.21f,.19f,16),TwoRing(SX*.37f,SY,SZ,.07f,.07f,16)],TwoPeacock,Surface.Mint,true);
        foreach(int s in new[]{-1,1}){
            // Eyes on stalks, each cut in two by its band, and never both looking the same way.
            var eye=f.Hub("Shrimp eye seat",default);eye.Animate=(p,t)=>{var b=Lie(t);p.Node.Position=At(t)+b*(Spine(1.03f)+SX*.19f+SY*s*.19f+SZ*.19f)*big;p.Node.Basis=b*new Basis(SZ,s*(.5f+.3f*MathF.Sin(t*5+s)))*new Basis(SY,-.4f+.2f*MathF.Sin(t*4-s));p.Node.Scale=Vector3.One*big;};
            TwoPart(f,eye,"Shrimp leg",[default,SX*.05f+SZ*.27f],SY,'J',.047f,TwoOrichalc,Surface.Mint);On(f.Ovoid("Shrimp eye",SX*.05f+SZ*.37f,SX+SZ*.3f,.33f,.23f,TwoClubRose,Surface.Mint),eye);
            foreach(int w in new[]{0,1})TwoPart(f,head,"Shrimp feeler",TwoSmooth(12,SX*.31f+SY*s*.09f,SX*.71f+SY*s*(.31f+.2f*w)+SZ*(.61f+.3f*w),SX*.41f+SY*s*(.61f+.3f*w)+SZ*(1.13f+.31f*w),-SX*.13f+SY*s*(.71f+.3f*w)+SZ*(1.31f+.3f*w)),SX,'F',.027f,TwoClubRose,Surface.Mint);
            TwoPlate(f,head,"Shrimp fan",TwoSmooth(4,SX*.17f+SY*s*.23f+SZ*.13f,SX*.27f+SY*s*.53f+SZ*.23f,SX*.21f+SY*s*.83f+SZ*.31f),[.05f,.15f,.21f,.17f,.03f],SX,.021f,TwoClubRose,Surface.Mint);
            // Two hammers. The near one strikes a hair before the far one.
            float off=s>0?0:.013f;Vector3 Shoulder(float t)=>At(t)+Lie(t)*(Spine(.93f)+SX*.17f+SY*s*.23f)*big;
            Vector3 Fist(float t){var rest=At(t)+Lie(t)*(Spine(.71f)+SX*.57f+SY*s*.23f+SZ*.05f)*big;var goal=q-go*.31f+flat*(.11f*s);return rest.Lerp(goal,Ease(t,.951f+off,.98f+off)*(1-Ease(t,1.071f,1.291f)));}
            var upper=f.Hub("Shrimp arm",default);upper.Animate=(p,t)=>{var a=Shoulder(t);var b=Fist(t);var d=b-a;var elbow=(a+b)*.5f-SZ*(.27f*(1-Math.Min(1,d.Length()/1.9f)));p.Node.Position=(a+elbow)*.5f;p.Node.Basis=TwoAlong(elbow-a,SZ);p.Node.Scale=new Vector3(a.DistanceTo(elbow),1,1);};TwoSolid(f,upper,"Shrimp shell",[TwoRing(-SX*.5f,SY,SZ,.13f,.13f,10),TwoRing(default,SY,SZ,.19f,.17f,10),TwoRing(SX*.55f,SY,SZ,.13f,.13f,10)],TwoPeacock,Surface.Mint,true);
            var lower=f.Hub("Shrimp arm",default);lower.Animate=(p,t)=>{var a=Shoulder(t);var b=Fist(t);var d=b-a;var elbow=(a+b)*.5f-SZ*(.27f*(1-Math.Min(1,d.Length()/1.9f)));p.Node.Position=(b+elbow)*.5f;p.Node.Basis=TwoAlong(b-elbow,SZ);p.Node.Scale=new Vector3(b.DistanceTo(elbow),1,1);};TwoSolid(f,lower,"Shrimp shell",[TwoRing(-SX*.55f,SY,SZ,.13f,.13f,10),TwoRing(default,SY,SZ,.17f,.15f,10),TwoRing(SX*.5f,SY,SZ,.13f,.13f,10)],TwoPeacock,Surface.Mint,true);
            var club=f.Hub("Shrimp club seat",default);club.Animate=(p,t)=>{p.Node.Position=Fist(t);p.Node.Basis=TwoAlong(Fist(t)-Shoulder(t),SZ);p.Node.Scale=Vector3.One*(1+.23f*Hit(t));};TwoSolid(f,club,"Shrimp club",[TwoRing(-SX*.31f,SY,SZ,.13f,.13f,14),TwoRing(-SX*.13f,SY,SZ,.31f,.29f,14),TwoRing(SX*.05f,SY,SZ,.35f,.33f,14),TwoRing(SX*.19f,SY,SZ,.23f,.21f,14),TwoRing(SX*.25f,SY,SZ,.07f,.07f,14)],TwoClubRose,Surface.Mint,true);
        }
        // The hole that the blow leaves in the water. It opens wide, hangs, and shuts with a crack.
        var bubble=f.Hub("Struck water",default);bubble.StartAt=.971f;SpUntil(bubble,1.231f,0);bubble.Animate=(p,t)=>{t+=.971f;float g=1.17f*Ease(t,.971f,1.071f)*(1-Ease(t,1.111f,1.213f));p.Node.Position=q+face*.23f;p.Node.Basis=new Basis(face,t*3);p.Node.Scale=Vector3.One*Math.Max(.05f,g);};
        On(f.Ovoid("Struck water",default,SZ,1.63f,1.63f,TwoSprayWhite,Surface.Mint),bubble);
        FuryReaction(c,m,.98f,.079f);HcBurst(c,HcWorld(m),.98f,3.7f,15);Quake(c,.98f,.061f,.13f);Quake(c,1.213f,.031f,.09f);Slivers(f,q,go,2.07f,19,TwoClubRose,.985f,.15f);Slivers(f,q+face*.3f,SZ,1.51f,13,TwoSprayWhite,1.217f,.13f);Brief(f.Light("Hammer",q+face*.5f,3.13f,TwoClubRose,Surface.Starburst,.87f),.951f,.197f,.3f);Brief(f.Light("Water shuts",q+face*.5f,2.43f,TwoSprayWhite,Surface.Starburst,.8f),1.197f,.171f,.3f);
        TwoCoat(f,"two_mantis",p=>p.Name=="Shrimp shell"?0:p.Name=="Shrimp club"?1:p.Name=="Shrimp eye"?2:p.Name is "Shrimp leg" or "Shrimp feeler"?3:p.Name=="Shrimp fan"?4:p.Name=="Struck water"?5:-1,(p,s,t)=>{s.SetShaderParameter("along",p.Parent!.Name.StartsWith("Shrimp plate ")&&int.TryParse(p.Parent.Name["Shrimp plate ".Length..],out int no)?no:0);s.SetShaderParameter("wake",Ease(t,.571f,.891f)*(1-Ease(t,1.571f,1.931f)));s.SetShaderParameter("hit",Ease(t,.951f,.98f)*(1-Ease(t,1.031f,1.311f)));});
        TwoStrip(f);
        return .891f;
    }

    // ── Narzesh. The old lobster under the drowned city, red with its own furnace. One claw breaks, the other claw cuts.
    float TwoFurnaceLobster(Casting c)
    {
        c.Beats(.831f,1.071f,1.971f,2.971f);
        var f=DrillFloor(c,2.971f);int pick=TwoStudy!.Pick;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var mid=c.Marks.Select(i=>HcFoot(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;mid.Z=0;var stand=mid-flat*1.73f;
        SocketLight(f,TwoPalm(c),.007f,.371f,TwoEmberShell);
        TwoGround(f,"two_ground_drowned",2,stand+flat*.21f,2.71f,1.53f,x,.171f,2.861f,TwoEmberShell,TwoOrichalc,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.771f,1.171f)*(1-Ease(t,1.971f,2.371f))));
        float Up(float t)=>Ease(t,.371f,.831f)-Ease(t,2.071f,2.631f);const float big=1.31f;
        float Break_(float t)=>Ease(t,1.131f,1.2f);float Cut(float t)=>Ease(t,1.361f,1.43f);
        Vector3 At(float t)=>stand-SZ*(3.9f*(1-Up(t)))+SZ*(.07f*MathF.Sin(t*4));Basis Lie(float t)=>TwoAlong(flat,SZ)*new Basis(SY,-.61f+.23f*Ease(t,1.071f,1.2f)*(1-Ease(t,1.671f,1.971f)))*new Basis(SZ,.17f*(Ease(t,.971f,1.131f)-2*Break_(t)+2*Cut(t)-Ease(t,1.671f,1.931f)));
        Piece Seat(string name)=>f.Hub(name,default);
        var body=Seat("Lobster");body.Animate=(p,t)=>{p.Node.Position=At(t)+SZ*1.13f;p.Node.Basis=Lie(t);p.Node.Scale=Vector3.One*big;};
        Vector3[] B(float u,float z,float wide,float high)=>TwoRing(SX*u+SZ*z,SY,SZ,wide,high,18);
        TwoSolid(f,body,"Lobster shell",[B(-.81f,-.05f,.49f,.37f),B(-.57f,.03f,.57f,.47f),B(-.05f,.07f,.55f,.49f),B(.37f,.05f,.43f,.39f),B(.61f,.03f,.25f,.25f),B(.93f,.05f,.03f,.05f)],TwoEmberShell,Surface.Mint,true);
        for(int k=0;k<5;k++){int n=k;var ring=Seat($"Lobster tail {k}");ring.Animate=(p,t)=>{var b=Lie(t);float u=n+1;p.Node.Position=At(t)+SZ*1.13f+b*(new Vector3(-.81f-.29f*u,0,-.05f*u*u))*big;p.Node.Basis=b*new Basis(SY,-.13f*u-.05f*MathF.Sin(t*5-n));p.Node.Scale=Vector3.One*big*(1-.09f*u);};TwoSolid(f,ring,"Lobster shell",[B(-.17f,0,.41f,.33f),B(.05f,0,.5f,.41f),B(.19f,0,.45f,.37f)],TwoEmberShell,Surface.Mint,true);}
        foreach(int s in new[]{-1,1}){
            On(f.Ovoid("Lobster eye",SX*.67f+SY*s*.29f+SZ*.31f,SX,.17f,.13f,TwoLure,Surface.Mint),body);TwoPart(f,body,"Lobster limb",[SX*.53f+SY*s*.23f+SZ*.17f,SX*.65f+SY*s*.29f+SZ*.29f],SY,'J',.05f,TwoEmberShell,Surface.Mint);
            var whip=Seat("Lobster whip seat");whip.Animate=(p,t)=>{var b=Lie(t);p.Node.Position=At(t)+SZ*1.13f+b*(SX*.71f+SY*s*.17f+SZ*.11f)*big;p.Node.Basis=b*new Basis(SX,s*.2f*MathF.Sin(t*5))*new Basis(SZ,s*.17f*MathF.Sin(t*7));p.Node.Scale=Vector3.One*big;};TwoPart(f,whip,"Lobster whip",TwoSmooth(18,default,SX*.51f+SY*s*.61f+SZ*.91f,SX*.31f+SY*s*1.51f+SZ*1.31f,-SX*.51f+SY*s*2.31f+SZ*1.07f),SX,'F',.043f,TwoEmberShell,Surface.Mint);
            for(int k=0;k<4;k++){int n=k;var leg=Seat("Lobster leg seat");leg.Animate=(p,t)=>{var b=Lie(t);p.Node.Position=At(t)+SZ*1.13f+b*(SX*(.31f-.27f*n)+SY*s*.41f-SZ*.17f)*big;p.Node.Basis=b*new Basis(SX,s*.13f*MathF.Sin(t*13+n*1.7f));p.Node.Scale=Vector3.One*big;};TwoPart(f,leg,"Lobster limb",TwoSmooth(8,default,SY*s*.53f+SZ*.23f,SY*s*.87f-SZ*.27f,SY*s*.97f-SZ*.71f),SX,'F',.071f,TwoEmberShell,Surface.Mint);}
            // The two claws are different tools. The left one is a hammer with blunt teeth, the right one is a pair of shears.
            bool crush=s>0;float t0=crush?1.2f:1.43f;var sx=x*(crush?-1:1);
            float Act(float t)=>crush?Break_(t):Cut(t);
            Vector3 Wrist(float t){var rest=stand+sx*(2.37f-.31f*Ease(t,t0-.33f,t0-.07f)*-1)+SZ*(2.51f+.31f*Ease(t,t0-.33f,t0-.07f))+flat*.53f;var goal=mid-sx*.31f+flat*.13f+SZ*(crush?1.31f:1.07f);var a=rest.Lerp(goal,Act(t)*(1-Ease(t,t0+.171f,t0+.471f)));return a-SZ*(4.3f*(1-Up(t)));}
            Vector3 Root(float t)=>At(t)+SZ*1.13f+Lie(t)*(SX*.37f+SY*s*.43f)*big;Vector3 Elbow(float t)=>Root(t).Lerp(Wrist(t),.47f)+SZ*.61f+sx*.37f;
            foreach(int part in new[]{0,1}){int g=part;var arm=Seat("Lobster arm");arm.Animate=(p,t)=>{var a=g==0?Root(t):Elbow(t);var b=g==0?Elbow(t):Wrist(t);p.Node.Position=(a+b)*.5f;p.Node.Basis=TwoAlong(b-a,flat);p.Node.Scale=new Vector3(a.DistanceTo(b),1,1);};TwoSolid(f,arm,"Lobster shell",[TwoRing(-SX*.51f,SY,SZ,.13f,.13f,12),TwoRing(default,SY,SZ,.21f,.21f,12),TwoRing(SX*.37f,SY,SZ,.25f,.25f,12),TwoRing(SX*.51f,SY,SZ,.15f,.15f,12)],TwoEmberShell,Surface.Mint,true);}
            float Gape(float t)=>.17f+.61f*Ease(t,t0-.33f,t0-.05f)*(1-Ease(t,t0-.03f,t0+.01f))+.07f*MathF.Sin(t*6+s)*(1-Act(t));
            Basis Palm(float t)=>TwoAlong((-sx*(.35f+.65f*Act(t))+SZ*(.71f*(1-Act(t))-.05f)+flat*.21f).Normalized(),flat);
            foreach(int jaw in new[]{0,1}){
                int j=jaw;var claw=Seat(jaw==0?"Lobster palm":"Lobster thumb");claw.Animate=(p,t)=>{p.Node.Position=Wrist(t);p.Node.Basis=Palm(t)*new Basis(SY,(j==0?.35f:-1.05f)*Gape(t)*(crush?1:-1));p.Node.Scale=Vector3.One*(crush?1.17f:1.09f)*big*.87f;};
                float up_=(jaw==0?1:-1)*(crush?-1:1);
                Vector3[] C(float u,float lo,float hi,float th){lo*=up_;hi*=up_;return Enumerable.Range(0,14).Select(i=>{float a=i*Mathf.Tau/14;return SX*u+SZ*((lo+hi)*.5f+(hi-lo)*.5f*MathF.Cos(a))+SY*(th*MathF.Sin(a));}).ToArray();}
                TwoSolid(f,claw,"Lobster shell",jaw==0?[C(-.05f,-.09f,.17f,.13f),C(.23f,-.07f,.53f,.27f),C(.67f,-.03f,.61f,.29f),C(1.05f,.01f,.45f,.21f),C(1.41f,-.01f,.21f,.11f),C(1.61f,-.07f,.01f,.03f)]:[C(.31f,-.13f,.05f,.13f),C(.67f,-.33f,-.01f,.16f),C(1.07f,-.29f,-.03f,.12f),C(1.47f,-.05f,.01f,.03f)],TwoEmberShell,Surface.Mint,true);
                for(int k=0;k<(crush?4:7);k++){float u=(crush?.61f:.57f)+(crush?.21f:.13f)*k;var r=SX*u+SZ*up_*(jaw==0?-.01f:0);TwoShard(f,claw,"Lobster tooth",r,r-SZ*up_*(jaw==0?1:-1)*(crush?.13f:.17f)+SX*(crush?0:.05f),crush?.093f:.047f,crush?6:4,TwoOrichalc,Surface.Mint,.4f,0);}
            }
        }
        // First blow, the guard of the chosen foe, second blow.
        foreach(int m in c.Marks){var h=HcChest(c,m);FuryReaction(c,m,1.2f,.061f);FuryReaction(c,m,1.43f,.067f);HcBurst(c,HcWorld(m),1.2f,3.1f,11);HcBurst(c,HcWorld(m),1.43f,3.1f,11);Slivers(f,h,x,1.73f,13,TwoEmberShell,1.205f,.14f);Slivers(f,h,-x,1.73f,13,TwoOrichalc,1.435f,.14f);Brief(f.Light("Claw lands",h+face*.4f,2.57f,TwoEmberShell,Surface.Starburst,.83f),1.171f,.171f,.3f);Brief(f.Light("Claw cuts",h+face*.4f,2.71f,TwoOrichalc,Surface.Starburst,.85f),1.401f,.191f,.3f);}
        Quake(c,1.2f,.057f,.13f);Quake(c,1.43f,.047f,.13f);
        // The guard of the chosen foe goes to pieces before the second claw. If it is resisted the six plates ring, close up and hold.
        bool cracked=!TwoStudy!.Miss;var heart=HcChest(c,pick)+face*.41f;for(int k=0;k<6;k++){int n=k;float a=k*1.0472f+.3f;var o=x*MathF.Cos(a)+SZ*MathF.Sin(a);var shardHub=f.Hub("Broken guard",default);shardHub.StartAt=1.041f;SpUntil(shardHub,1.861f+.02f*k,0);shardHub.Animate=(p,t)=>{t+=1.041f;float v=cracked?Math.Max(0,t-1.217f):0;p.Node.Position=heart+o*(.29f+1.3f*v+(cracked?0:.17f*Crest((t-1.217f)/.13f)+.13f*Crest((t-1.441f)/.13f)))+SZ*(.7f*v-3.9f*v*v);if(p.Node.Position.Z<.07f)p.Node.Position=p.Node.Position with{Z=.07f};p.Node.Basis=TwoAlong(o,face)*new Basis(SY,v*4);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,1.041f,1.151f)*(1-Ease(t,1.671f+.02f*n,1.847f+.02f*n)));};TwoCut(f,shardHub,"Plate",[SX*.27f+SY*.17f,SX*.31f-SY*.11f,SX*.03f-SY*.21f,-SX*.17f-SY*.05f,-SX*.11f+SY*.13f],SZ*.041f,TwoOrichalc,Surface.Bronze,.03f);}
        TwoCoat(f,"two_lobster",p=>p.Name=="Lobster shell"?0:p.Name is "Lobster limb" or "Lobster whip"?1:p.Name=="Lobster tooth"?2:p.Name=="Lobster eye"?3:p.Name=="Plate"?4:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.671f,1.071f)*(1-Ease(t,2.071f,2.471f)));s.SetShaderParameter("hit",Math.Max(Ease(t,1.171f,1.2f)*(1-Ease(t,1.231f,1.371f)),Ease(t,1.401f,1.43f)*(1-Ease(t,1.471f,1.771f))));});
        TwoStrip(f);
        return 1.071f;
    }

    // ── Vashrek. The bronze king of a drowned city. He stands up to the waist in his own sea and puts a hand before each of the two.
    float TwoDrownedKing(Casting c)
    {
        c.Beats(.971f,1.371f,2.431f,3.397f);
        var f=DrillFloor(c,3.397f);int m=c.Marks[0],own=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var home=HcChest(c,own);var a=HcFoot(c,m) with{Z=0};var b=HcFoot(c,own) with{Z=0};var mid=(a+b)*.5f;var stand=mid-flat*2.31f;float side=(a-b).Dot(x)>0?1:-1;
        SocketLight(f,TwoPalm(c),.007f,.311f,TwoTideGlass);DenTrail(f,home,stand+SZ*.1f,SZ*1.3f,TwoTideGlass,.071f,.231f,.9f);
        TwoGround(f,"two_ground_drowned",3,stand+flat*.27f,2.81f,1.71f,x,.211f,3.291f,TwoSunkBronze,TwoTideGlass,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.871f,1.6f)*(1-Ease(t,2.471f,2.771f))));
        float Up(float t)=>Ease(t,.351f,.971f)-Ease(t,2.571f,3.171f);float Reach(float t)=>Ease(t,1.171f,1.6f)*(1-Ease(t,2.431f,2.731f));const float big=1.27f;
        Vector3 At(float t)=>stand-SZ*(5.1f*(1-Up(t)))+SZ*(.05f*MathF.Sin(t*2));
        var king=f.Hub("Drowned king",default);king.Animate=(p,t)=>{p.Node.Position=At(t);p.Node.Basis=TwoAlong(flat,SZ)*new Basis(SY,.13f*Reach(t));p.Node.Scale=Vector3.One*big;};
        Vector3[] T(float z,float deep,float wide,float fwd=0)=>TwoRing(SX*fwd+SZ*z,SX,SY,deep,wide,20);
        TwoSolid(f,king,"King bronze",[T(-.3f,.43f,.67f),T(.21f,.41f,.63f),T(.71f,.47f,.77f,.03f),T(1.17f,.49f,.91f,.05f),T(1.47f,.41f,.87f),T(1.67f,.27f,.51f),T(1.77f,.19f,.25f),T(1.93f,.18f,.2f)],TwoSunkBronze,Surface.Bronze,true);
        TwoSolid(f,king,"King bronze",[T(1.87f,.15f,.17f,.03f),T(1.99f,.27f,.25f,.07f),T(2.21f,.33f,.29f,.05f),T(2.47f,.33f,.29f,.03f),T(2.65f,.25f,.23f),T(2.73f,.09f,.09f)],TwoSunkBronze,Surface.Bronze,true);
        // Brow, long nose, and a beard that is still moving in the current.
        TwoPart(f,king,"King gold",[SX*.33f-SY*.21f+SZ*2.43f,SX*.39f+SZ*2.41f,SX*.33f+SY*.21f+SZ*2.43f],SX,'J',.047f,TwoOrichalc,Surface.Bronze);TwoShard(f,king,"King bronze",SX*.33f+SZ*2.41f,SX*.47f+SZ*2.19f,.057f,5,TwoSunkBronze,Surface.Bronze,.7f,0);
        foreach(int s in new[]{-1,1})On(f.Ovoid("King eye",SX*.35f+SY*s*.13f+SZ*2.35f,SX,.13f,.07f,TwoSprayWhite,Surface.Mint),king);
        for(int k=0;k<9;k++){int n=k;float u=(k-4)*.067f;var lock_=f.Hub("King beard seat",default);lock_.Animate=(p,t)=>{var kb=king.Node.Basis.Orthonormalized();p.Node.Position=king.Node.Position+kb*(SX*(.33f-Math.Abs(u)*.3f)+SY*u+SZ*2.13f)*big;p.Node.Basis=kb*new Basis(SY,.13f*MathF.Sin(t*3-n*.6f))*new Basis(SX,.1f*MathF.Sin(t*2.3f+n));p.Node.Scale=Vector3.One*big;};TwoPart(f,lock_,"King tide",TwoSmooth(9,default,SX*.13f-SZ*.23f+SY*u*.3f,SX*.07f-SZ*.47f+SY*u*.7f,SX*.17f-SZ*(.77f-.05f*Math.Abs(k-4))+SY*u),SX,'F',.061f,TwoTideGlass,Surface.Mint);}
        // The crown is the skyline of his city.
        for(int k=0;k<11;k++){float an=k*.5712f;var o=SX*MathF.Cos(an)+SY*MathF.Sin(an);float h=.11f+.17f*((k*5%7)/7f)+(k==0?.17f:0);TwoBlock(f,king,"King gold",SX*.03f+o*.31f+SZ*(2.61f+h*.5f),SZ,o,h*.5f,.067f,.047f,TwoOrichalc,Surface.Bronze,.02f);TwoShard(f,king,"King gold",SX*.03f+o*.31f+SZ*(2.61f+h),SX*.03f+o*.31f+SZ*(2.75f+h),.061f,4,TwoOrichalc,Surface.Bronze,.1f,0);}
        TwoPart(f,king,"King gold",Enumerable.Range(0,33).Select(j=>SX*(.03f+.34f*MathF.Cos(j*.19635f))+SY*(.31f*MathF.Sin(j*.19635f))+SZ*2.63f).ToArray(),SZ,'J',.057f,TwoOrichalc,Surface.Bronze);
        for(int r=0;r<3;r++)TwoPart(f,king,"King gold",Enumerable.Range(0,17).Select(j=>{float an=-1.3f+j*.1625f;return SX*((.47f+.03f*r)*MathF.Cos(an)+.05f)+SY*((.71f+.05f*r)*MathF.Sin(an))+SZ*(1.55f-.17f*r-.31f*MathF.Cos(an));}).ToArray(),SX,'V',.053f,TwoOrichalc,Surface.Bronze);
        foreach(int s in new[]{-1,1}){
            // His own left and right. One hand for the friend, one for the one who called.
            var who=s*side>0?a:b;int id=s*side>0?m:own;float tall=HcCrown(c,id).Z;var goal=who-flat*.31f+x*s*.0f+SZ*(tall*.5f+.21f);
            Vector3 Shoulder(float t)=>king.Node.Position+king.Node.Basis.Orthonormalized()*(SZ*1.41f)*big+x*s*(.87f*big);
            Vector3 Palm(float t){var rest=At(t)+x*s*1.67f+SZ*1.13f+flat*.71f;return rest.Lerp(goal+flat*1.13f,Reach(t))+SZ*(1.1f*Crest(Ease(t,1.171f,1.6f)));}
            Vector3 Elbow(float t)=>Shoulder(t).Lerp(Palm(t),.5f)+x*s*(.61f-.27f*Reach(t))+SZ*(-.31f+.77f*Reach(t));
            foreach(int part in new[]{0,1}){int g=part;var arm=f.Hub("King arm",default);arm.Animate=(p,t)=>{var u=g==0?Shoulder(t):Elbow(t);var v=g==0?Elbow(t):Palm(t);p.Node.Position=(u+v)*.5f;p.Node.Basis=TwoAlong(v-u,flat);p.Node.Scale=new Vector3(u.DistanceTo(v),1,1);};TwoSolid(f,arm,"King bronze",[TwoRing(-SX*.55f,SY,SZ,.29f-.05f*g,.29f-.05f*g,14),TwoRing(-SX*.13f,SY,SZ,.33f-.03f*g,.33f-.03f*g,14),TwoRing(SX*.31f,SY,SZ,.25f-.03f*g,.25f-.03f*g,14),TwoRing(SX*.51f,SY,SZ,.2f-.03f*g,.2f-.03f*g,14)],TwoSunkBronze,Surface.Bronze,true);if(part==1)TwoPart(f,arm,"King gold",Enumerable.Range(0,21).Select(j=>SX*.37f+SY*(.27f*MathF.Cos(j*.31416f))+SZ*(.27f*MathF.Sin(j*.31416f))).ToArray(),SX,'V',.071f,TwoOrichalc,Surface.Bronze);}
            // An open hand, palm out, as large as the one behind it.
            var hand=f.Hub("King hand",default);hand.Animate=(p,t)=>{p.Node.Position=Palm(t);p.Node.Basis=TwoAlong(SZ.Lerp((flat+SZ*.3f).Normalized(),1-Reach(t)).Normalized(),-flat);p.Node.Scale=Vector3.One*1.21f;};
            TwoBlock(f,hand,"King bronze",SX*.05f,SX,SZ,.33f,.31f,.11f,TwoSunkBronze,Surface.Bronze,.09f);
            for(int k=0;k<4;k++){float y=(k-1.5f)*.167f;TwoPart(f,hand,"King bronze",[SX*.31f+SY*y,SX*(.63f-.05f*Math.Abs(k-1.5f))+SY*y*1.2f+SZ*.05f,SX*(.93f-.09f*Math.Abs(k-1.5f))+SY*y*1.37f+SZ*.02f],SZ,'J',.079f,TwoSunkBronze,Surface.Bronze);}
            TwoPart(f,hand,"King bronze",[-SX*.03f-SY*s*.27f,SX*.21f-SY*s*.51f,SX*.47f-SY*s*.57f],SZ,'J',.083f,TwoSunkBronze,Surface.Bronze);On(f.Ovoid("King seal",SX*.07f+SZ*-.13f,SZ,.41f,.09f,TwoTideGlass,Surface.Mint),hand);
            // A rim of standing water grows from under each hand and closes round the friend.
            var wall=f.Hub("Tide wall",default);wall.StartAt=1.451f;SpUntil(wall,2.891f,0);wall.Animate=(p,t)=>{t+=1.451f;p.Node.Position=who+SZ*.05f;p.Node.Basis=new Basis(SZ,.7f*t);float g=Ease(t,1.451f,1.671f)*(1-Ease(t,2.571f,2.871f));p.Node.Scale=new Vector3(.93f+.07f*g,.93f+.07f*g,Math.Max(.03f,g));};
            for(int k=0;k<7;k++){float an=k*.8976f;var o=SX*MathF.Cos(an)+SY*MathF.Sin(an);var w=SZ.Cross(o);TwoPlate(f,wall,"King tide",TwoSmooth(5,o*1.03f,o*1.11f+SZ*.31f+w*.05f,o*.97f+SZ*(.61f+.07f*(k%2))+w*.17f),[.27f,.25f,.21f,.16f,.1f,.02f],o,.031f,TwoTideGlass,Surface.Mint);}
            Brief(f.Light("Hand closes",HcChest(c,id)+face*.4f,2.57f,TwoTideGlass,Surface.Corona,.75f),1.581f,.531f,.4f);
        }
        Quake(c,.931f,.027f,.12f);Quake(c,1.6f,.037f,.13f);
        TwoCoat(f,"two_drownedking",p=>p.Name=="King bronze"?0:p.Name=="King gold"?1:p.Name=="King tide"?2:p.Name is "King eye" or "King seal"?3:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.871f,1.371f)*(1-Ease(t,2.471f,2.871f)));s.SetShaderParameter("flash",Crest((t-1.561f)/.41f));});
        TwoStrip(f);
        return 1.371f;
    }

    // ── Ssarun. A star from the reef hangs before it like a buckler. The blow is held by five arms, and then the star goes with the spear.
    float TwoReefStar(Casting c)
    {
        c.Beats(.811f,1.031f,1.971f,2.971f);
        var f=DrillFloor(c,2.971f);int own=c.Who.Id,foe=TwoStudy!.Foes[0];var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var body=TwoBody(c);var q=HcChest(c,foe);var spot=HcChest(c,own);var way=((q-spot) with{Z=0}).Normalized();var ward=spot+way*.87f+SZ*.11f;
        SocketLight(f,()=>spot,.007f,.231f,TwoStarCoral);
        const float caught=.391f;
        // Out of the hand, in the way, held shut on the blade, then riding ahead of the charge, across the foe and home.
        Vector3 At(float t){var a=spot.Lerp(ward,Ease(t,.031f,.271f));var ride=body()+way*.93f+SZ*.21f;a=a.Lerp(ride,Ease(t,.531f,.811f));a=a.Lerp(q-way*.17f,Ease(t,1.091f,1.2f));a+=(way*1.31f+SZ*.71f)*(Ease(t,1.207f,1.431f)-Ease(t,1.531f,1.931f));return a.Lerp(body()+SZ*.1f,Ease(t,1.731f,2.531f))+SZ*(1.1f*Crest(Ease(t,1.731f,2.531f)));}
        float Spin(float t)=>1.7f*t+13*Ease(t,.811f,2.031f)*1.7f;float Grip(float t)=>Ease(t,.331f,caught)*(1-Ease(t,.671f,.871f));
        Basis Lie(float t){var n=(face*.61f+way*.71f).Normalized().Lerp((face*.93f-SZ*.1f).Normalized(),Ease(t,.811f,1.071f)).Normalized();return TwoAlong(n,SZ)*new Basis(SX,Spin(t));}
        float Size(float t)=>Math.Max(.05f,(.21f+.79f*Ease(t,.031f,.271f))*(1-.93f*Ease(t,2.171f,2.531f)));
        var star=f.Hub("Reef star",default);star.StartAt=.027f;SpUntil(star,2.537f,0);star.Animate=(p,t)=>{t+=.027f;p.Node.Position=At(t);p.Node.Basis=Lie(t);p.Node.Scale=Vector3.One*Size(t);};
        On(f.Ovoid("Star skin",default,SX,.71f,.37f,TwoStarCoral,Surface.Mint),star);On(f.Ovoid("Star heart",SX*.17f,SX,.31f,.19f,TwoLure,Surface.Mint),star);
        const int joints=6;
        for(int k=0;k<5;k++){
            float an=k*1.25664f;var o=SY*MathF.Cos(an)+SZ*MathF.Sin(an);int arm=k;
            // Each arm is jointed, so it can close on what it has caught.
            for(int j=0;j<joints;j++){int n=j;float u=(j+.5f)/joints,g=.23f*(1-.77f*u);var bone=f.Hub($"Star arm {j}",default);bone.StartAt=.027f;SpUntil(bone,2.537f,0);
                Vector3 P(float v,float t){float curl=Grip(t)*1.31f+.13f*MathF.Sin(t*6+arm*1.7f);float r=0,h=0;int steps=8;for(int i=0;i<steps;i++){float w=curl*v*(i+.5f)/steps;r+=MathF.Cos(w*1.2f);h+=MathF.Sin(w*1.2f);}return o*(.21f+.97f*v*r/steps)+SX*(.97f*v*h/steps);}
                bone.Animate=(p,t)=>{t+=.027f;var b=Lie(t);var a0=P(u-.5f/joints,t);var a1=P(u+.5f/joints,t);p.Node.Position=At(t)+b*((a0+a1)*.5f)*Size(t);p.Node.Basis=TwoAlong(b*(a1-a0),b*SX);p.Node.Scale=new Vector3(a0.DistanceTo(a1)*1.19f,1,1)*Size(t);};
                TwoSolid(f,bone,"Star skin",[TwoRing(-SX*.5f,SY,SZ,g*1.09f,g*.73f,10),TwoRing(SX*.5f,SY,SZ,g*.91f,g*.6f,10)],TwoStarCoral,Surface.Mint,true);foreach(int s in new[]{-1,1})TwoShard(f,bone,"Star thorn",SY*s*g*.83f+SZ*g*.3f,SY*s*(g+.13f)+SZ*g*.7f,.037f,4,TwoSprayWhite,Surface.Mint,.3f,0);TwoShard(f,bone,"Star thorn",SZ*g*.5f,SZ*(g*.7f+.13f),.041f,4,TwoSprayWhite,Surface.Mint,.3f,0);}
        }
        // The blow that started it. Two fifths of it stay in the star.
        var dir=(ward-q).Normalized();var blade=f.Hub("Trial blade",default);blade.StartAt=.021f;SpUntil(blade,.973f,0);blade.Animate=(p,t)=>{t+=.021f;float u=Math.Clamp((t-.021f)/(caught-.021f),0,1),v=Math.Max(0,t-.671f);p.Node.Position=q.Lerp(ward-dir*.13f,u*u)+(-dir*.7f-flat*.3f)*v-SZ*(2.9f*v*v);p.Node.Basis=TwoAlong(dir,SZ)*new Basis(SX,u*4+(t>caught?.13f*MathF.Sin(t*71)*(1-Ease(t,.531f,.671f)):0))*new Basis(SY,v*9);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,.021f,.091f)*(1-Ease(t,.831f,.961f)));};
        TwoPlate(f,blade,"Trial blade",TwoSmooth(6,-SX*.61f,SX*.07f,SX*.73f),[.07f,.15f,.19f,.19f,.15f,.09f,.01f],SY,.035f,TwoHarm,Surface.Mint);
        Quake(c,caught,.027f,.09f);Slivers(f,ward,-dir,1.27f,11,TwoStarCoral,caught+.003f,.13f);Brief(f.Light("Blow held",ward+face*.3f,2.13f,TwoStarCoral,Surface.Starburst,.8f),caught-.02f,.191f,.3f);
        FuryReaction(c,foe,1.2f,.071f);HcBurst(c,HcWorld(foe),1.2f,3.5f,14);Quake(c,1.2f,.051f,.13f);Slivers(f,q,way,1.97f,19,TwoStarCoral,1.205f,.15f);Brief(f.Light("Star lands",q+face*.5f,3.01f,TwoStarCoral,Surface.Starburst,.87f),1.171f,.221f,.3f);
        if(TwoStudy.Awake){int weak=TwoStudy.Low.Concat(TwoStudy.Team).First(i=>i!=own);var to=HcChest(c,weak);
            // Awakened: one arm's tip stays with the weakest friend. A star grows back from less.
            var chip=f.Hub("Small star",default);chip.StartAt=.451f;SpUntil(chip,2.071f,0);chip.Animate=(p,t)=>{t+=.451f;float u=Ease(t,.451f,.891f);p.Node.Position=ward.Lerp(to+face*.57f,u)+SZ*(.9f*Crest(u));p.Node.Basis=TwoAlong(face,SZ)*new Basis(SX,t*3);p.Node.Scale=Vector3.One*Math.Max(.03f,.55f*Ease(t,.451f,.971f)*(1-Ease(t,1.831f,2.057f)));};
            for(int k=0;k<5;k++){float an=k*1.25664f;var o=SY*MathF.Cos(an)+SZ*MathF.Sin(an);TwoShard(f,chip,"Star skin",o*.07f,o*.97f,.21f,7,TwoStarCoral,Surface.Mint,.13f,0);}On(f.Ovoid("Star heart",SX*.13f,SX,.27f,.17f,TwoLure,Surface.Mint),chip);}
        TwoCoat(f,"two_reefstar",p=>p.Name=="Star skin"?0:p.Name=="Star thorn"?1:p.Name=="Star heart"?2:p.Name=="Trial blade"?3:-1,(p,s,t)=>{s.SetShaderParameter("along",p.Parent!.Name.StartsWith("Star arm ")&&int.TryParse(p.Parent.Name["Star arm ".Length..],out int no)?no+1:0);s.SetShaderParameter("wake",Ease(t,.071f,.371f)*(1-Ease(t,2.071f,2.471f)));s.SetShaderParameter("hit",Math.Max(Crest((t-.371f)/.27f),Ease(t,1.171f,1.2f)*(1-Ease(t,1.271f,1.671f))));});
        TwoStrip(f);
        return 1.031f;
    }

    // ── Thassar. A white whale rises behind the line, breathes once, and its breath comes down as a dome over everybody.
    float TwoWhaleBreath(Casting c)
    {
        c.Beats(.971f,1.391f,2.471f,3.431f);
        var f=DrillFloor(c,3.431f);int own=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var home=HcChest(c,own);var mid=c.Marks.Select(i=>HcFoot(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;mid.Z=0;var sea=mid-flat*2.41f;
        SocketLight(f,TwoPalm(c),.007f,.311f,TwoWhaleBlue);DenTrail(f,home,sea-x*.9f+SZ*.1f,SZ*1.1f,TwoWhaleBlue,.071f,.231f,.9f);
        TwoGround(f,"two_ground_drowned",4,sea,3.31f,1.37f,x,.211f,3.331f,TwoWhaleBlue,TwoSprayWhite,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.671f,1.471f)*(1-Ease(t,2.571f,2.971f))));
        // It comes up nose first, lies along the surface for its one breath and goes under with its tail in the air.
        float Rise(float t)=>Ease(t,.391f,.971f)-Ease(t,2.071f,2.671f);const int parts=12;
        float[] wide=[.13f,.37f,.55f,.67f,.73f,.71f,.63f,.51f,.37f,.25f,.16f,.09f];
        Vector3 Spine(float u,float t){float roll=Ease(t,.391f,1.071f),dive=Ease(t,2.071f,2.671f);float s=(.5f-u)*4.7f+.61f*Ease(t,.571f,2.671f)-.3f;float arch=.53f*MathF.Sin(MathF.PI*Math.Clamp(u,0,1))+(.93f*(1-roll))*(u<.35f?(.35f-u)*2.3f:0);float tail=dive>0?2.71f*Crest(Math.Clamp(dive*.93f,0,1))*MathF.Pow(Math.Clamp(u-.55f,0,1)/.45f,1.5f):0;return sea+x*s+SZ*(-1.7f+1.79f*Rise(t)+arch+tail+.05f*MathF.Sin(t*3));}
        for(int k=0;k<parts;k++){int n=k;float u=(k+.5f)/parts;var bone=f.Hub($"Whale {k}",default);bone.Animate=(p,t)=>{var a=Spine(u-.5f/parts,t);var b=Spine(u+.5f/parts,t);p.Node.Position=(a+b)*.5f;p.Node.Basis=TwoAlong(a-b,SZ);p.Node.Scale=new Vector3(a.DistanceTo(b)*1.05f,1,1);};float g0=wide[k],g1=k+1<parts?wide[k+1]:.05f;TwoSolid(f,bone,"Whale skin",[TwoRing(SX*.5f,SY,SZ,g0,g0*.81f,20),TwoRing(default,SY,SZ,(g0+g1)*.503f,(g0+g1)*.407f,20),TwoRing(-SX*.5f,SY,SZ,g1,g1*.81f,20)],TwoWhaleBlue,Surface.Mint,true);if(k==2)foreach(int s in new[]{-1,1})On(f.Ovoid("Whale eye",SY*s*.57f+SZ*.05f,SY*s,.17f,.11f,TwoLure,Surface.Mint),bone);}
        foreach(int s in new[]{-1,1}){
            var flip=f.Hub("Whale fin seat",default);flip.Animate=(p,t)=>{var a=Spine(.31f,t);p.Node.Position=a+(-flat*s)*-.57f-SZ*.17f;p.Node.Basis=TwoAlong((flat*s*.8f-x*.47f+SZ*(.31f+.29f*MathF.Sin(t*3+s))).Normalized(),SZ);};TwoPlate(f,flip,"Whale fin",TwoSmooth(7,default,SX*.61f+SZ*.09f,SX*1.13f,SX*1.61f-SZ*.17f),[.21f,.27f,.29f,.27f,.23f,.17f,.09f,.01f],SZ,.053f,TwoWhaleBlue,Surface.Mint);
            var fluke=f.Hub("Whale fin seat",default);fluke.Animate=(p,t)=>{var a=Spine(.99f,t);var d=(Spine(.9f,t)-Spine(1,t)).Normalized();p.Node.Position=a;p.Node.Basis=TwoAlong(-d,flat*s)*new Basis(SY,.1f*MathF.Sin(t*5));};TwoPlate(f,fluke,"Whale fin",TwoSmooth(6,-SX*.13f,SX*.31f+SZ*.41f,SX*.47f+SZ*.87f,SX*.77f+SZ*1.21f),[.13f,.27f,.33f,.33f,.27f,.17f,.01f],SY,.047f,TwoWhaleBlue,Surface.Mint);
        }
        // One breath. It climbs as a trunk of water, opens like a palm and hangs over the party.
        var hole=()=>Spine(.23f,1.2f)+SZ*.51f;var crown=mid+SZ*3.71f-flat*.71f;
        for(int k=0;k<9;k++){int n=k;float u0=k/9f;var stem=f.Hub("Breath stem",default);stem.StartAt=1.031f+.021f*k;SpUntil(stem,1.871f+.013f*k,0);float at=stem.StartAt;stem.Animate=(p,t)=>{t+=at;var a=hole();Vector3 P(float u)=>a.Lerp(crown,u)+SZ*(.61f*MathF.Sin(MathF.PI*u))+x*(.09f*MathF.Sin(u*9-t*13));var b0=P(u0);var b1=P(u0+.111f);p.Node.Position=(b0+b1)*.5f;p.Node.Basis=TwoAlong(b1-b0,flat);float g=Ease(t,at,at+.07f)*(1-Ease(t,1.671f+.013f*n,1.861f+.013f*n));p.Node.Scale=new Vector3(b0.DistanceTo(b1)*1.1f,Math.Max(.03f,g),Math.Max(.03f,g));};float r=.17f+.03f*(k%2)+.13f*u0;TwoSolid(f,stem,"Breath",[TwoRing(-SX*.5f,SY,SZ,r,r,10),TwoRing(default,SY,SZ,r*1.17f,r*1.17f,10,.2f),TwoRing(SX*.5f,SY,SZ,r*1.09f,r*1.09f,10,.4f)],TwoSprayWhite,Surface.Mint,true);}
        const int ribs=14;for(int k=0;k<ribs;k++){int n=k;float an=k*Mathf.Tau/ribs;var o=x*MathF.Cos(an)*1.47f+flat*MathF.Sin(an);var rib=f.Hub("Breath frond",default);rib.StartAt=1.241f;SpUntil(rib,2.671f+.013f*k,0);rib.Animate=(p,t)=>{t+=1.241f;float open=Ease(t,1.241f,1.6f),end=Ease(t,2.231f+.013f*n,2.657f+.013f*n);p.Node.Position=crown-SZ*(1.07f*Ease(t,1.6f,2.231f)+1.9f*end);p.Node.Basis=TwoAlong((o.Normalized()*(.21f+.79f*open)+SZ*(.9f*(1-open)+.05f*MathF.Sin(t*5+n))).Normalized(),SZ);float g=Math.Max(.03f,(.13f+.87f*open)*(1-end));p.Node.Scale=new Vector3(g*o.Length(),g,g);};TwoPlate(f,rib,"Breath",TwoSmooth(10,default,SX*.71f+SZ*.23f,SX*1.43f-SZ*.31f,SX*1.81f-SZ*1.37f),[.07f,.17f,.24f,.29f,.31f,.31f,.28f,.23f,.17f,.09f,.01f],SZ,.027f,TwoSprayWhite,Surface.Mint);}
        foreach(int m in c.Marks){
            var heart=HcChest(c,m);
            if(TwoStudy is { Off: false }){for(int k=0;k<6;k++){int n=k;float an=k*1.0472f+.4f;var o=x*MathF.Cos(an)+SZ*MathF.Sin(an);float go=1.6f+.027f*k;var burr=f.Hub("Shed barnacle",default);burr.StartAt=.031f;SpUntil(burr,go+.431f,0);burr.Animate=(p,t)=>{t+=.031f;float v=Math.Max(0,t-go);p.Node.Position=heart+face*.31f+o*(.43f+1.7f*v)-SZ*(4.1f*v*v);if(p.Node.Position.Z<.05f)p.Node.Position=p.Node.Position with{Z=.05f};p.Node.Basis=TwoAlong(o,face)*new Basis(SY,v*9);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,.031f,.211f)*(1-Ease(v,.251f,.421f)));};TwoShard(f,burr,"Barnacle",-SX*.07f,SX*.25f,.115f,6,TwoBurr,Surface.Mint,.1f,0);}}
            for(int k=0;k<5;k++){int n=k;float an=k*1.2566f+m;var o=x*MathF.Cos(an)+flat*MathF.Sin(an);float go=1.51f+.051f*k;var drop=f.Hub("Breath drop",default);drop.StartAt=go;SpUntil(drop,go+.271f,0);drop.Animate=(p,t)=>{float u=t/.241f;p.Node.Position=heart+o*.51f+SZ*(1.93f*(1-u*u)-.4f);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,0,.04f)*(1-Ease(t,.191f,.265f)));};TwoShard(f,drop,"Breath",-SZ*.09f,SZ*.23f,.083f,7,TwoSprayWhite,Surface.Mint,.2f,0);}
            Brief(f.Light("Breath falls",heart+face*.4f,2.37f,TwoWhaleBlue,Surface.Corona,.7f),1.581f,.571f,.4f);
        }
        Quake(c,.931f,.029f,.13f);Quake(c,1.6f,.023f,.11f);
        TwoCoat(f,"two_whitewhale",p=>p.Name=="Whale skin"?0:p.Name=="Whale fin"?1:p.Name=="Whale eye"?2:p.Name=="Breath"?3:p.Name=="Barnacle"?4:-1,(p,s,t)=>{s.SetShaderParameter("along",p.Parent!.Name.StartsWith("Whale ")&&int.TryParse(p.Parent.Name["Whale ".Length..],out int no)?no:0);s.SetShaderParameter("wake",Ease(t,.671f,1.171f)*(1-Ease(t,2.371f,2.871f)));s.SetShaderParameter("song",Ease(t,1.031f,1.171f)*(1-Ease(t,1.671f,1.971f)));});
        TwoStrip(f);
        return 1.391f;
    }

    // ── Krazeth. It brings the dark up with it. A little light swims in front of the foe, and behind the light there is a mouth.
    float TwoLureJaws(Casting c)
    {
        c.Beats(.811f,1.071f,1.971f,2.971f);
        var f=DrillFloor(c,2.971f);int m=c.Marks[0];bool full=!TwoStudy!.Off;float size=full?1.27f:.91f;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;
        SocketLight(f,TwoPalm(c),.007f,.371f,TwoDreamRose);
        TwoGround(f,"two_ground_drowned",5,foot,1.79f*size,1.41f*size,x,.151f,2.861f,TwoAbyss,TwoLure,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.431f,1.071f)*(1-Ease(t,2.071f,2.471f))));
        // The lure comes first and is almost pretty.
        Vector3 Root(float t)=>foot-flat*(.93f*size)+SZ*(-.71f+1.9f*Ease(t,.331f,.671f)*(1-Ease(t,1.771f,2.271f))-.9f*Ease(t,1.771f,2.371f));
        Vector3 Lamp(float t){var show=q+face*.93f+SZ*(.43f+.13f*MathF.Sin(t*6))+x*(.31f*MathF.Sin(t*4.1f)*(1-Ease(t,1.071f,1.171f)));return (foot-SZ*.5f).Lerp(show,Ease(t,.331f,.711f)).Lerp(q+SZ*1.51f-flat*.3f,Ease(t,1.131f,1.2f)).Lerp(foot-SZ*1.1f,Ease(t,1.871f,2.431f));}
        const int beads=9;for(int k=0;k<beads;k++){float u=(k+.5f)/beads;var rod=f.Hub("Lure rod",default);rod.StartAt=.331f;SpUntil(rod,2.451f,0);rod.Animate=(p,t)=>{t+=.331f;var a=Root(t);var b=Lamp(t);var top=(a+b)*.5f+SZ*(1.87f*size);Vector3 P(float v){float w=1-v;return a*(w*w)+top*(2*w*v)+b*(v*v);}var p0=P(u-.5f/beads);var p1=P(u+.5f/beads);p.Node.Position=(p0+p1)*.5f;p.Node.Basis=TwoAlong(p1-p0,face);p.Node.Scale=new Vector3(p0.DistanceTo(p1)*1.1f,1,1);};float r=.071f*(1.3f-.7f*u);TwoSolid(f,rod,"Deep skin",[TwoRing(-SX*.5f,SY,SZ,r,r,8),TwoRing(default,SY,SZ,r*1.23f,r*1.23f,8),TwoRing(SX*.5f,SY,SZ,r,r,8)],TwoAbyss,Surface.Mint,true);}
        var lamp=f.Hub("Lure",default);lamp.StartAt=.331f;SpUntil(lamp,2.451f,0);lamp.Animate=(p,t)=>{t+=.331f;p.Node.Position=Lamp(t);p.Node.Basis=new Basis(SZ,t*2);p.Node.Scale=Vector3.One*size*(1+.13f*MathF.Sin(t*11));};On(f.Ovoid("Lure",default,SZ,.41f,.47f,TwoLure,Surface.Mint),lamp);for(int k=0;k<6;k++){float a=k*1.0472f;var o=SX*MathF.Cos(a)+SY*MathF.Sin(a);TwoPart(f,lamp,"Lure",TwoSmooth(6,-SZ*.17f+o*.09f,-SZ*.41f+o*.21f,-SZ*.71f+o*.13f),o,'F',.027f,TwoLure,Surface.Mint);}
        // Two half rounds of teeth, hinged behind the foe, and all the rest of it only guessed at.
        float Up(float t)=>Ease(t,.631f,1.031f)-Ease(t,1.671f,2.331f);float Shut(float t)=>Ease(t,1.137f,1.2f)-.31f*Ease(t,1.391f,1.671f);
        Vector3 Hinge(float t)=>foot-flat*(1.21f*size)+SZ*(.61f*size-3.1f*(1-Up(t)));
        foreach(int s in new[]{-1,1}){
            var jaw=f.Hub(s>0?"Upper jaw":"Lower jaw",default);jaw.Animate=(p,t)=>{p.Node.Position=Hinge(t);p.Node.Basis=TwoAlong(flat,SZ)*new Basis(SY,-s*(1.19f-(s>0?.87f:1.03f)*Shut(t))+(s>0?0:-.07f));p.Node.Scale=Vector3.One*size;};
            Vector3 L(float a,float r=1,float z=0)=>SX*(.13f+1.97f*r*MathF.Cos(a))+SY*(1.21f*r*MathF.Sin(a))+SZ*z;
            TwoSolid(f,jaw,"Deep skin",Enumerable.Range(0,17).Select(j=>{float a=-1.5f+j*.1875f;var o=L(a);var n=(L(a)-SX*.13f).Normalized();float g=(.23f+.07f*MathF.Cos(a))*(.13f+.87f*Ease(1.5f-Math.Abs(a),0,.33f));return TwoRing(o,n,SZ,g,g*.87f,10);}).ToArray(),TwoAbyss,Surface.Mint,true);
            if(s>0){TwoSolid(f,jaw,"Deep skin",[TwoRing(-SX*.31f+SZ*.11f,SY,SZ,.71f,.37f,16),TwoRing(SX*.27f+SZ*.37f,SY,SZ,.93f,.47f,16),TwoRing(SX*.93f+SZ*.47f,SY,SZ,.87f,.41f,16),TwoRing(SX*1.51f+SZ*.31f,SY,SZ,.57f,.27f,16),TwoRing(SX*1.93f+SZ*.09f,SY,SZ,.19f,.11f,16)],TwoAbyss,Surface.Mint,true);foreach(int e in new[]{-1,1})On(f.Ovoid("Deep eye",SX*1.03f+SY*e*.71f+SZ*.71f,SX*.5f+SY*e*.6f+SZ,.27f,.17f,TwoDreamRose,Surface.Mint),jaw);}
            for(int k=0;k<15;k++){float a=-1.4f+k*.2f;float l=(.37f+.31f*(k%3==1?1:0)+.09f*(k%2))*(1+.2f*MathF.Cos(a));var r=L(a,.97f,-s*.07f);TwoShard(f,jaw,"Deep tooth",r,L(a,.86f,-s*(.07f+l)),.075f,6,TwoSprayWhite,Surface.Mint,.2f,.13f);}
        }
        FuryReaction(c,m,1.2f,full?.093f:.067f);HcBurst(c,HcWorld(m),1.2f,full?4.3f:3.1f,full?19:11);Quake(c,1.2f,full?.079f:.047f,.15f);Slivers(f,q,SZ,full?2.31f:1.7f,full?23:13,TwoLure,1.205f,.15f);Brief(f.Light("Jaws shut",q+face*.6f,full?3.57f:2.6f,TwoDreamRose,Surface.Starburst,.89f),1.171f,.241f,.3f);
        // With the guard up there is brine behind the bite as well.
        if(full)for(int k=0;k<7;k++){int n=k;float a=k*.8976f;var o=x*MathF.Cos(a)+flat*MathF.Sin(a);var jet=f.Hub("Brine jet",default);jet.StartAt=1.217f;SpUntil(jet,1.671f+.013f*k,0);jet.Animate=(p,t)=>{p.Node.Position=foot+o*(.31f+.7f*t)+SZ*(.3f+5.3f*t-9.7f*t*t);p.Node.Basis=TwoAlong((SZ*(1-3.4f*t)+o*.31f).Normalized(),face);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,0,.06f)*(1-Ease(t,.331f+.013f*n,.441f+.013f*n)));};TwoShard(f,jet,"Brine",-SX*.31f,SX*.71f,.15f,8,TwoTideGlass,Surface.Mint,.6f,0);}
        TwoCoat(f,"two_lurejaws",p=>p.Name=="Deep skin"?0:p.Name=="Deep tooth"?1:p.Name=="Lure"?2:p.Name=="Deep eye"?3:p.Name=="Brine"?4:-1,(p,s,t)=>{s.SetShaderParameter("wake",(full?1:.55f)*Ease(t,.571f,1.071f)*(1-Ease(t,1.971f,2.331f)));s.SetShaderParameter("lamp",p.Parent!.Node.Transform.AffineInverse()*Lamp(t));s.SetShaderParameter("hit",Ease(t,1.171f,1.2f)*(1-Ease(t,1.271f,1.671f)));});
        TwoStrip(f);
        return 1.071f;
    }
}
