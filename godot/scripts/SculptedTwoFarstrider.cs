using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Farstrider. The woods come with them. A lynx with a constellation for bones, a siege engine that is still growing,
// a stag with the morning in its antlers, a telescope that looks back, and a fox with more eyes than it should have.
public partial class Valley
{
    static readonly Color TwoLynxBlue=new("4f6fd6"),TwoStarMilk=new("f2f6ff"),TwoBarkSilver=new("b9b3c9"),TwoSapFire=new("ff8a3d"),TwoBriar=new("7a2f1d"),TwoDawnRose=new("ffb3a1"),TwoDawnGold=new("ffd873"),TwoHoofGold=new("f2a53b"),TwoTubeBrass=new("d79a45"),TwoChartBlue=new("1d3f8f"),TwoFoxNight=new("2c1650"),TwoFoxFlame=new("d38bff"),TwoFoxEye=new("ffe36b");

    // ── Fang. A lynx made of night runs beside the strider. Its bones are stars, and they are the last of it to leave.
    float TwoMoonLynx(Casting c)
    {
        c.Beats(.571f,.871f,1.671f,2.437f);
        var f=DrillFloor(c,2.437f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var body=TwoBody(c);
        SocketLight(f,()=>body()+SZ*.31f,.007f,.271f,TwoLynxBlue);
        var bite=q-x*.87f+flat*.31f+SZ*.09f;var land=q-x*2.33f+flat*1.13f;land.Z=.79f;
        Vector3 Beside(float t){var b=body()+flat*1.03f-x*.17f;b.Z=.79f+.07f*MathF.Abs(MathF.Sin(t*13));return b;}
        Vector3 At(float t){float u=Ease(t,.811f,1.05f);var a=Beside(Math.Min(t,.93f)).Lerp(bite,u)+SZ*(.67f*Crest(u));if(t>1.05f)a=bite-SZ*(.13f*Crest((t-1.05f)/.21f))+x*(.05f*MathF.Sin(t*47)*Ease(t,1.07f,1.11f)*(1-Ease(t,1.21f,1.27f)));
            float v=Ease(t,1.251f,1.531f);if(v>0)a=a.Lerp(land,v)+SZ*(.71f*Crest(v));float w=Ease(t,1.531f,2.011f);return w>0?land.Lerp(Beside(t),w)+SZ*(.06f*MathF.Abs(MathF.Sin(t*13))):a;}
        Basis Lie(float t){var run=TwoHeading(At,t,x);float hold=Ease(t,.951f,1.03f)*(1-Ease(t,1.231f,1.311f));var d=run.Lerp((x*.87f-flat*.23f+SZ*.43f).Normalized(),hold);return TwoAlong(d.LengthSquared()<.03f?x:d.Normalized(),SZ);}
        float Leap(float t)=>Ease(t,.811f,.891f)*(1-Ease(t,1.531f,1.611f));const float big=1.57f;
        var rig=new TwoRig(f,.071f,2.411f,t=>TwoPose(At(t),Lie(t),big*Ease(t,.071f,.311f)));Vector3[] R(float u,float w,float h,float z=0)=>TwoRing(SX*u+SZ*z,SY,SZ,w,h,16);
        var trunk=rig.Add("Lynx trunk",null,default,t=>new Basis(SY,.09f*MathF.Sin(t*19)*(1-Leap(t))));
        TwoFlesh(f,trunk.Hub,"Lynx hide",[R(-.47f,.07f,.09f,.05f),R(-.37f,.16f,.19f,.04f),R(-.17f,.145f,.17f,.01f),R(.07f,.15f,.18f),R(.27f,.17f,.21f,.01f),R(.41f,.13f,.16f,.06f)],TwoLynxBlue,Surface.Mint);
        var head=rig.Add("Lynx head",trunk,SX*.45f+SZ*.15f,t=>new Basis(SY,-.05f+.23f*Leap(t)*(1-Ease(t,.991f,1.05f))));
        TwoFlesh(f,head.Hub,"Lynx hide",[R(-.13f,.11f,.13f,-.03f),R(-.01f,.16f,.16f),R(.11f,.15f,.145f),R(.19f,.105f,.095f,-.02f),R(.27f,.07f,.06f,-.04f),R(.31f,.03f,.025f,-.04f)],TwoLynxBlue,Surface.Mint);
        var jaw=rig.Add("Lynx jaw",head,SX*.09f-SZ*.09f,t=>new Basis(SY,.05f+.71f*Ease(t,.871f,.971f)*(1-Ease(t,1.031f,1.053f))+.19f*Ease(t,1.053f,1.07f)*(1-Ease(t,1.871f,1.931f))));
        TwoFlesh(f,jaw.Hub,"Lynx hide",[R(-.03f,.07f,.03f),R(.07f,.065f,.03f),R(.17f,.035f,.02f)],TwoLynxBlue,Surface.Mint);
        foreach(int s in new[]{-1,1}){
            On(f.Ovoid("Lynx eye",SX*.175f+SY*s*.085f+SZ*.055f,SX+SY*s*.7f,.07f,.055f,TwoDawnGold,Surface.Mint),head.Hub);
            // The long teeth are moonlight. They are what the skill is named for.
            TwoShard(f,head.Hub,"Lynx fang",SX*.23f+SY*s*.043f-SZ*.05f,SX*.23f+SY*s*.043f-SZ*.23f,.023f,6,TwoStarMilk,Surface.Mint,.1f,0);TwoShard(f,jaw.Hub,"Lynx fang",SX*.13f+SY*s*.03f+SZ*.01f,SX*.14f+SY*s*.035f+SZ*.11f,.015f,5,TwoStarMilk,Surface.Mint,.1f,0);
            TwoShard(f,head.Hub,"Lynx hide",-SX*.01f+SY*s*.09f+SZ*.11f,-SX*.07f+SY*s*.13f+SZ*.31f,.067f,6,TwoLynxBlue,Surface.Mint,.3f,0);TwoShard(f,head.Hub,"Lynx tuft",-SX*.065f+SY*s*.127f+SZ*.28f,-SX*.13f+SY*s*.15f+SZ*.47f,.017f,5,TwoStarMilk,Surface.Mint,.3f,0);
            for(int k=0;k<4;k++)TwoPlate(f,head.Hub,"Lynx tuft",TwoSmooth(3,SX*(.05f-.03f*k)+SY*s*.13f-SZ*(.03f+.02f*k),-SX*(.03f+.05f*k)+SY*s*(.21f+.01f*k)-SZ*(.09f+.04f*k),-SX*(.11f+.07f*k)+SY*s*(.24f)-SZ*(.17f+.06f*k)),[.03f,.045f,.03f,.005f],SY*s+SX*.3f,.013f,TwoStarMilk,Surface.Mint);
            foreach(int e in new[]{1,-1}){int sd=s,en=e;float ph=(e>0?0:2.4f)+(s>0?0:.6f);float Swing(float t)=>.83f*MathF.Sin(t*19+ph)*(1-Leap(t))+Leap(t)*(en>0?-1.13f+.31f*Ease(t,1.05f,1.11f):.93f-1.4f*Ease(t,1.211f,1.291f));
                var thigh=rig.Add("Lynx leg",trunk,SX*(e>0?.3f:-.33f)+SY*s*.115f-SZ*.05f,t=>new Basis(SY,Swing(t)));TwoFlesh(f,thigh.Hub,"Lynx hide",[TwoRing(SZ*.07f,SX,SY,e>0?.08f:.11f,.05f,12),TwoRing(-SZ*.07f,SX,SY,e>0?.07f:.095f,.055f,12),TwoRing(-SZ*.21f,SX,SY,.05f,.045f,12),TwoRing(-SZ*.27f,SX,SY,.043f,.04f,12)],TwoLynxBlue,Surface.Mint);
                var shin=rig.Add("Lynx leg",thigh,-SZ*.25f,t=>new Basis(SY,en>0?.31f-.5f*MathF.Cos(t*19+ph)*(1-Leap(t)):-.47f+.5f*MathF.Cos(t*19+ph)*(1-Leap(t))));TwoFlesh(f,shin.Hub,"Lynx hide",[TwoRing(SZ*.02f,SX,SY,.047f,.043f,12),TwoRing(-SZ*.13f,SX,SY,.037f,.035f,12),TwoRing(SX*.01f-SZ*.21f,SX,SY,.055f,.055f,12),TwoRing(SX*.045f-SZ*.25f,SX,SY,.075f,.06f,12),TwoRing(SX*.045f-SZ*.27f,SX,SY,.05f,.045f,12)],TwoLynxBlue,Surface.Mint);
                for(int g=0;g<3;g++)TwoShard(f,shin.Hub,"Lynx fang",SX*.1f+SY*.03f*(g-1)-SZ*.25f,SX*.17f+SY*.035f*(g-1)-SZ*.28f,.011f,4,TwoStarMilk,Surface.Mint,.2f,0);}
        }
        var stub=rig.Add("Lynx tail",trunk,-SX*.45f+SZ*.11f,t=>new Basis(SY,.5f+.3f*MathF.Sin(t*9)));TwoFlesh(f,stub.Hub,"Lynx tuft",[TwoRing(SX*.03f,SY,SZ,.04f,.04f,12),TwoRing(-SX*.09f,SY,SZ,.06f,.06f,12),TwoRing(-SX*.19f,SY,SZ,.045f,.045f,12),TwoRing(-SX*.25f,SY,SZ,.01f,.01f,12)],TwoStarMilk,Surface.Mint);
        // Its bones: eleven stars with a fine line from each to the next. They shine through the hide and outlast it.
        Vector3[] sky=[-SX*.55f+SZ*.13f,-SX*.37f+SZ*.09f,-SX*.35f-SZ*.2f,-SX*.37f+SZ*.09f,-SX*.07f+SZ*.05f,SX*.25f+SZ*.09f,SX*.31f-SZ*.25f,SX*.25f+SZ*.09f,SX*.47f+SZ*.19f,SX*.45f+SZ*.39f,SX*.47f+SZ*.19f,SX*.71f+SZ*.11f];
        foreach(int s in new[]{-1,1}){Vector3 On_(int k)=>sky[k]+SY*(s*(MathF.Abs(sky[k].X)>.42f?.09f:.187f));for(int k=0;k<sky.Length;k++){if(k is not(3 or 7 or 10))TwoShard(f,trunk.Hub,"Lynx star",On_(k)-SZ*.067f,On_(k)+SZ*.067f,.049f,6,TwoStarMilk,Surface.Mint,.5f,0);if(k>0)TwoPart(f,trunk.Hub,"Lynx line",[On_(k-1),(On_(k-1)+On_(k))*.5f,On_(k)],SY,'F',.013f,TwoStarMilk,Surface.Mint);}}
        // What it bites off is time: four bright cells, carried home between the teeth and dropped into the strider's hand.
        for(int k=0;k<4;k++){int n=k;var cell=f.Hub("Lynx catch",default);cell.StartAt=1.057f;SpUntil(cell,2.071f,0);cell.Animate=(p,t)=>{t+=1.057f;var mouth=head.Pose(t);float u=Ease(t,1.811f+.031f*n,2.031f+.013f*n);p.Node.Position=(mouth*(SX*(.25f)+SY*(.075f*(n-1.5f))-SZ*.11f)).Lerp(body()+SZ*1.7f,u)+SZ*(.4f*Crest(u));p.Node.Basis=mouth.Basis.Orthonormalized();p.Node.Scale=TwoKeep(Vector3.One*Ease(t,1.05f,1.13f));};TwoBlock(f,cell,"Lynx cell",default,SZ,SX,.15f,.045f,.035f,TwoTide,Surface.Mint,.03f);}
        FuryReaction(c,m,1.05f,.057f);HcBurst(c,HcWorld(m),1.05f,3.3f,13);Quake(c,1.05f,.037f,.11f);Slivers(f,q+face*.3f,x,1.71f,15,TwoStarMilk,1.053f,.13f);Brief(f.Light("Teeth meet",q+face*.6f,2.71f,TwoStarMilk,Surface.Starburst,.85f),1.021f,.211f,.3f);
        var marks=f.Hub("Lynx rake",default);foreach(int s in new[]{-1,1})for(int k=0;k<2;k++){var rake=TwoPlate(f,marks,"Lynx fang",TwoSmooth(4,q+face*.43f+x*(s*(.13f+.17f*k))+SZ*(s*.05f+.31f),q+face*.47f+x*(s*(.09f+.13f*k)),q+face*.43f+x*(s*(.03f+.11f*k))-SZ*.29f),[.007f,.04f,.05f,.03f,.005f],face,.011f,TwoStarMilk,Surface.Mint);Brief(rake,1.051f,.331f,.17f);}
        TwoCoat(f,"two_starlynx",p=>p.Name=="Lynx hide"?0:p.Name=="Lynx tuft"?1:p.Name=="Lynx fang"?2:p.Name=="Lynx eye"?3:p.Name is "Lynx star" or "Lynx line"?4:p.Name=="Lynx cell"?5:-1,(p,s,t)=>{s.SetShaderParameter("gone",Ease(t,2.011f,2.311f));s.SetShaderParameter("out_a",Ease(t,2.251f,2.407f));s.SetShaderParameter("wake",Ease(t,.571f,.971f)*(1-Ease(t,1.871f,2.171f)));});
        TwoStrip(f);
        return .871f;
    }

    // ── Split Shot. A ballista that was never built. It is one root, and it bends because it wants to.
    float TwoRootBallista(Casting c)
    {
        c.Beats(.671f,.887f,1.871f,2.751f);
        var f=DrillFloor(c,2.751f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var body=TwoBody(c);var mid=c.Marks.Select(i=>HcChest(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;
        SocketLight(f,()=>body()+SZ*.31f,.007f,.271f,TwoSapFire);
        var seat=HcFoot(c,c.Who.Id).Lerp(mid,.59f)-flat*.47f;seat.Z=0;var go=(mid-seat) with{Z=0};go=go.Normalized();const float big=1.33f,first=.931f,second=1.271f;
        TwoGround(f,"two_ground_trail",0,seat,2.03f,1.37f,go,.131f,2.711f,TwoSapFire,TwoDawnGold,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.331f,.731f)*(1-Ease(t,1.971f,2.471f))));
        float Up(float t)=>Ease(t,.271f,.631f)-Ease(t,1.971f,2.531f);float Draw(float t)=>Ease(t,.571f,.871f)-Ease(t,first,first+.021f)+Ease(t,1.071f,1.231f)-Ease(t,second,second+.021f);
        float Kick(float t)=>Crest((t-first)/.17f)+.71f*Crest((t-second)/.17f);
        var rig=new TwoRig(f,.271f,2.541f,t=>TwoPose(seat-SZ*(2.3f*(1-Up(t)))-go*(.13f*Kick(t)),TwoAlong(go,SZ)*new Basis(SY,-.09f*Kick(t)),big));
        var frame=rig.Add("Root stand");foreach(var (dx,dy) in new[]{(-.71f,.47f),(-.71f,-.47f),(.43f,.0f)}){TwoPart(f,frame.Hub,"Root wood",TwoSmooth(7,SX*(.1f+.2f*dx)+SZ*.83f,SX*(dx*.55f)+SY*(dy*.4f)+SZ*.57f,SX*(dx*.8f)+SY*dy+SZ*.21f,SX*(dx*1.23f)+SY*(dy*1.3f)-SZ*.13f),SY,'F',.093f,TwoBarkSilver,Surface.Mint);for(int k=0;k<3;k++)TwoPart(f,frame.Hub,"Root wood",TwoSmooth(4,SX*(dx*.8f)+SY*dy+SZ*.2f,SX*(dx*.95f)+SY*(dy*1.1f+.13f*(k-1))+SZ*.07f,SX*(dx*(1.2f+.1f*k))+SY*(dy*1.2f+.31f*(k-1))-SZ*.09f),SX,'F',.041f,TwoBarkSilver,Surface.Mint);}
        var stock=rig.Add("Root stock",frame,SZ*.93f);Vector3[] R(float u,float w,float h,float z=0)=>TwoRing(SX*u+SZ*z,SY,SZ,w,h,14);
        TwoFlesh(f,stock.Hub,"Root wood",[R(-1.03f,.05f,.07f,-.03f),R(-.87f,.13f,.11f,-.02f),R(-.51f,.1f,.09f,-.03f),R(-.11f,.11f,.11f,-.02f),R(.27f,.1f,.1f,-.03f),R(.55f,.19f,.17f,-.01f),R(.73f,.17f,.15f),R(.83f,.05f,.05f)],TwoBarkSilver,Surface.Mint);
        foreach(int s in new[]{-1,1})TwoPart(f,stock.Hub,"Root wood",TwoSmooth(5,-SX*.83f+SY*s*.09f+SZ*.09f,SX*.05f+SY*s*.1f+SZ*.1f,SX*.71f+SY*s*.13f+SZ*.13f),SZ,'F',.033f,TwoBarkSilver,Surface.Mint);
        // Two eyes of sap over the arms. It is looking at what it will shoot.
        foreach(int s in new[]{-1,1})On(f.Ovoid("Root sap",SX*.69f+SY*s*.13f+SZ*.09f,SX+SY*s*.5f,.13f,.11f,TwoSapFire,Surface.Mint),stock.Hub);
        var tips=new Func<float,Vector3>[2];
        foreach(int s in new[]{-1,1}){int sd=s;var arm=rig.Add("Root arm",stock,SX*.61f+SY*s*.13f+SZ*.03f,t=>new Basis(SZ,sd*(.17f+.41f*Draw(t))));TwoPart(f,arm.Hub,"Root wood",TwoSmooth(5,-SY*s*.05f,SY*s*.27f+SX*.05f,SY*s*.59f+SX*.02f),SZ,'F',.079f,TwoBarkSilver,Surface.Mint);
            var bough=rig.Add("Root arm",arm,SY*s*.57f+SX*.02f,t=>new Basis(SZ,sd*(.11f+.59f*Draw(t))));TwoPart(f,bough.Hub,"Root wood",TwoSmooth(5,-SY*s*.03f,SY*s*.23f+SX*.03f,SY*s*.51f-SX*.03f,SY*s*.61f+SX*.09f),SZ,'F',.053f,TwoBarkSilver,Surface.Mint);
            for(int k=0;k<5;k++)TwoPlate(f,bough.Hub,"Root leaf",TwoSmooth(3,SY*s*(.13f+.1f*k)+SX*.03f,SY*s*(.17f+.1f*k)+SX*(.13f)+SZ*(k%2==0?.07f:-.05f),SY*s*(.23f+.1f*k)+SX*.27f+SZ*(k%2==0?.09f:-.09f)),[.013f,.05f,.043f,.005f],SZ,.013f,TwoSapFire,Surface.Mint);
            tips[(s+1)/2]=t=>bough.Pose(t)*(SY*sd*.53f);}
        Vector3 Nock(float t)=>stock.Pose(t)*(SX*(.41f-.93f*Draw(t))+SZ*.19f);
        foreach(int s in new[]{0,1}){var tip=tips[s];TwoPart(f,TwoCord(f,"Root string",.271f,2.541f,tip,Nock),"Root vine",[-SX*.5f,default,SX*.5f],SY,'F',.023f,TwoSapFire,Surface.Mint);}
        // One pod is loaded and two arrive. It parts in the air along its own seam, and the halves know which foe is theirs.
        for(int shot=0;shot<2;shot++)for(int i=0;i<c.Marks.Length;i++){
            int m=c.Marks[i],sh=shot;float go_=shot==0?first:second,hit=shot==0?1.05f:1.371f,born=shot==0?.451f:1.041f;var q=HcChest(c,m)+SZ*(shot==0?.13f:-.11f);int half=c.Marks.Length<2?0:q.Dot(x)>mid.Dot(x)?-1:1;
            Vector3 Fly(float t){var a=Nock(Math.Min(t,go_))+go*.47f+SY*0;var side=go.Cross(SZ)*(-half*.055f);if(t<go_)return a+side;float u=Math.Clamp((t-go_)/(hit-go_),0,1);return (a+side).Lerp(q-go*.31f,u)+SZ*(.23f*Crest(u))+go.Cross(SZ)*(-half*.17f*Crest(u));}
            var pod=f.Hub("Root pod",default);pod.StartAt=born;SpUntil(pod,hit+.171f,0);pod.Animate=(p,t)=>{t+=born;var d=t<go_?go:TwoHeading(Fly,Math.Min(t,hit-.015f),go,.5f);p.Node.Position=Fly(t);p.Node.Basis=TwoAlong(d,SZ)*new Basis(SX,t<go_?0:(t-go_)*31*(half==0?1:half));p.Node.Scale=TwoKeep(Vector3.One*(big*Ease(t,born,born+.151f)*(sh==0?1:.87f)*(1+.5f*Ease(t,hit,hit+.05f))));};
            TwoFlesh(f,pod,"Root pod",[TwoRing(-SX*.41f,SY,SZ,.03f,.03f,12),TwoRing(-SX*.27f,SY,SZ,.09f,.09f,12),TwoRing(SX*.03f,SY,SZ,.13f,.13f,12),TwoRing(SX*.27f,SY,SZ,.09f,.09f,12),TwoRing(SX*.47f,SY,SZ,.02f,.02f,12),TwoRing(SX*.63f,SY,SZ,.003f,.003f,12)],TwoSapFire,Surface.Mint);
            for(int k=0;k<9;k++){float a=k*2.4f;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);float u=-.27f+.06f*k;TwoShard(f,pod,"Root thorn",SX*u+o*.09f,SX*(u-.11f)+o*.23f,.021f,4,TwoBriar,Surface.Mint,.2f,0);}
            HcBurst(c,HcWorld(m),hit,shot==0?3.7f:2.9f,shot==0?14:11);FuryReaction(c,m,hit,shot==0?.061f:.047f);Slivers(f,q+face*.3f,go,1.87f,shot==0?14:11,TwoSapFire,hit+.003f,.14f);Brief(f.Light("Pod opens",q+face*.6f,shot==0?2.71f:2.31f,TwoSapFire,Surface.Starburst,.85f),hit-.029f,.211f,.3f);
        }
        // Where a pod broke, briar grows. Three hoops of it climb the foe and draw in.
        foreach(int m in c.Marks){if(TwoStudy!.Miss&&m==c.Marks[0])continue;var h=HcChest(c,m);
            for(int k=0;k<3;k++){int n=k;float born=1.101f+.093f*k;var hoop=f.Hub("Briar hoop",default);hoop.StartAt=born;SpUntil(hoop,2.371f,0);hoop.Animate=(p,t)=>{t+=born;float tight=1-.23f*Ease(t,1.471f,1.571f);p.Node.Position=h+SZ*(-.61f+.43f*n+.05f*MathF.Sin(t*3+n));p.Node.Basis=new Basis(x,.23f*MathF.Sin(n*2.1f))*new Basis(SZ,(n%2==0?1:-1)*(1.9f*Ease(t,born,1.571f)+.1f*t));p.Node.Scale=TwoKeep(Vector3.One*Math.Max(.03f,Ease(t,born,born+.171f)*tight));};
                TwoPart(f,hoop,"Briar",TwoSmooth(17,Enumerable.Range(0,9).Select(j=>{float a=j*.7417f;return SX.Rotated(SZ,a)*(.61f-.06f*n)+SZ*(.07f*MathF.Sin(a*2+n));}).ToArray()),SZ,'F',.037f,TwoBriar,Surface.Mint);
                for(int j=0;j<11;j++){float a=j*.5712f+n;var o=SX.Rotated(SZ,a);TwoShard(f,hoop,"Briar",o*(.61f-.06f*n),o*(.79f-.06f*n)+SZ*(.07f*(j%2*2-1)),.023f,4,TwoBriar,Surface.Mint,.2f,0);}}
            }
        Quake(c,1.05f,.049f,.12f);Quake(c,1.371f,.037f,.11f);
        TwoCoat(f,"two_rootballista",p=>p.Name=="Root wood"?0:p.Name=="Root leaf"?1:p.Name=="Root sap"?2:p.Name=="Root vine"?3:p.Name=="Root pod"?4:p.Name is "Root thorn" or "Briar"?5:-1,(p,s,t)=>{s.SetShaderParameter("strain",Draw(t));s.SetShaderParameter("wake",Ease(t,.571f,.871f)*(1-Ease(t,1.671f,2.071f)));s.SetShaderParameter("gone",p.Name=="Briar"?Ease(t,2.011f,2.363f):0f);});
        TwoStrip(f);
        return .887f;
    }

    // ── Rally. A white stag steps up out of the lawn and stands on its hind legs. The morning is hung in its antlers.
    float TwoDawnStag(Casting c)
    {
        c.Beats(.671f,.887f,1.871f,2.751f);
        var f=DrillFloor(c,2.751f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var body=TwoBody(c);var mid=c.Marks.Select(i=>HcFoot(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;
        SocketLight(f,()=>body()+SZ*.31f,.007f,.271f,TwoDawnGold);var seat=mid-flat*1.83f-x*.37f;seat.Z=0;const float big=1.13f;
        TwoGround(f,"two_ground_trail",1,seat,2.17f,1.21f,x,.111f,2.731f,TwoDawnRose,TwoDawnGold,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.571f,1.071f)*(1-Ease(t,1.971f,2.471f))));
        float Up(float t)=>Ease(t,.251f,.731f)-Ease(t,2.031f,2.611f);float Rear(float t)=>Ease(t,.771f,1.021f)-Ease(t,1.271f,1.571f);var heel=-SX*.61f-SZ*1.17f;
        var ahead=(x*.87f+flat*.41f).Normalized();
        var rig=new TwoRig(f,.251f,2.617f,t=>{var b=TwoAlong(ahead,SZ)*new Basis(SY,-.71f*Rear(t)+.23f*Crest(Ease(t,.251f,.731f))-.0f);var pos=seat+SZ*(1.17f*big-4.7f*(1-Up(t)))+TwoAlong(ahead,SZ)*heel*big-b*heel*big;return TwoPose(pos,b,big);});Vector3[] R(float u,float w,float h,float z=0)=>TwoRing(SX*u+SZ*z,SY,SZ,w,h,18);
        var trunk=rig.Add("Stag trunk");TwoFlesh(f,trunk.Hub,"Stag hide",[R(-.81f,.09f,.13f,.09f),R(-.67f,.23f,.27f,.03f),R(-.35f,.22f,.25f,-.01f),R(.0f,.25f,.29f,-.04f),R(.35f,.25f,.33f,-.01f),R(.57f,.19f,.27f,.09f),R(.69f,.1f,.15f,.17f)],TwoStarMilk,Surface.Mint);
        var neck=rig.Add("Stag neck",trunk,SX*.53f+SZ*.11f,t=>new Basis(SY,.31f*Rear(t)+.07f*MathF.Sin(t*4)));TwoFlesh(f,neck.Hub,"Stag hide",[TwoRing(-SX*.05f-SZ*.07f,SX,SY,.27f,.19f,16),TwoRing(SX*.11f+SZ*.19f,SX,SY,.21f,.15f,16),TwoRing(SX*.23f+SZ*.45f,SX,SY,.15f,.115f,16),TwoRing(SX*.31f+SZ*.63f,SX,SY,.11f,.1f,16)],TwoStarMilk,Surface.Mint);
        for(int k=0;k<9;k++){int s=k%2*2-1;float v=k/8f;TwoPlate(f,neck.Hub,"Stag mane",TwoSmooth(4,SX*(.31f-.1f*v)+SY*s*(.03f+.03f*(k%3))+SZ*(.47f-.45f*v),SX*(.39f-.13f*v)+SY*s*.05f+SZ*(.29f-.47f*v),SX*(.33f-.1f*v)+SY*s*.04f+SZ*(.05f-.5f*v)),[.03f,.07f,.075f,.05f,.007f],SX+SY*s*.4f,.021f,TwoDawnRose,Surface.Mint);}
        var head=rig.Add("Stag head",neck,SX*.31f+SZ*.67f,t=>new Basis(SY,.31f-.4f*Rear(t)));TwoFlesh(f,head.Hub,"Stag hide",[R(-.13f,.09f,.11f),R(.01f,.13f,.145f),R(.15f,.1f,.11f,-.02f),R(.33f,.07f,.075f,-.05f),R(.43f,.065f,.065f,-.06f),R(.49f,.02f,.02f,-.06f)],TwoStarMilk,Surface.Mint);
        foreach(int s in new[]{-1,1}){int sd=s;On(f.Ovoid("Stag eye",SX*.11f+SY*s*.1f+SZ*.05f,SY*s+SX*.4f,.075f,.06f,TwoHoofGold,Surface.Mint),head.Hub);TwoPlate(f,head.Hub,"Stag mane",TwoSmooth(3,-SX*.05f+SY*s*.1f+SZ*.07f,-SX*.09f+SY*s*.21f+SZ*.11f,-SX*.15f+SY*s*.33f+SZ*.1f),[.03f,.07f,.05f,.005f],SX,.021f,TwoDawnRose,Surface.Mint);
            // The antlers. They are branches: every point carries a bud, and the buds open when it stands up.
            var horn=rig.Add("Stag horn",head,-SX*.03f+SY*s*.06f+SZ*.11f,null,t=>.41f+.59f*Ease(t,.531f,.931f));
            Vector3 Beam(float v)=>SY*s*(.61f*MathF.Sin(v*1.9f)*.9f)+SZ*(1.07f*v)-SX*(.31f*MathF.Sin(v*2.6f)-.17f*v);
            TwoPart(f,horn.Hub,"Stag horn",Enumerable.Range(0,11).Select(j=>Beam(j/10f)).ToArray(),SX,'F',.049f,TwoDawnGold,Surface.Mint);
            for(int k=0;k<6;k++){float v=.17f+.15f*k;var a=Beam(v);var tip=a+SX*(.37f-.05f*k)*(k%2==0?1:.3f)+SY*s*(k%2==0?.05f:.31f)+SZ*(.23f+.03f*k);TwoPart(f,horn.Hub,"Stag horn",TwoSmooth(5,a,a.Lerp(tip,.5f)+SX*.06f-SZ*.05f,tip),SX,'F',.031f,TwoDawnGold,Surface.Mint);
                for(int j=0;j<5;j++){int bud=k*5+j;float an=j*1.2566f;var pet=rig.Add("Stag bud",horn,tip,t=>new Basis(SZ,an)*new Basis(SY,-.13f+1.05f*Ease(t,.871f+.013f*(bud*7%11),1.05f)),t=>1-Ease(t,1.061f,1.101f)*(bud%3==0?.97f:0));TwoPlate(f,pet.Hub,"Stag bloom",TwoSmooth(3,default,SZ*.09f+SX*.02f,SZ*.17f),[.013f,.045f,.04f,.005f],SX,.011f,TwoDawnRose,Surface.Mint);}}
            foreach(int e in new[]{1,-1}){int en=e;float ph=(e>0?0:2.2f)+(s>0?0:3.1f);var hip=rig.Add("Stag leg",trunk,SX*(e>0?.43f:-.61f)+SY*s*.15f-SZ*.11f,t=>{float walk=.27f*MathF.Sin(t*7+ph)*(1-Rear(t));return new Basis(SY,walk+Rear(t)*(en>0?-1.03f+.41f*MathF.Sin(t*13+ph)*.5f:.71f));});TwoFlesh(f,hip.Hub,"Stag hide",[TwoRing(SZ*.13f,SX,SY,e>0?.13f:.19f,.09f,12),TwoRing(-SZ*.11f,SX,SY,e>0?.1f:.14f,.08f,12),TwoRing(-SZ*.37f,SX,SY,.065f,.055f,12),TwoRing(-SZ*.49f,SX,SY,.057f,.05f,12)],TwoStarMilk,Surface.Mint);
                var shin=rig.Add("Stag leg",hip,-SZ*.47f,t=>new Basis(SY,en>0?1.37f*Rear(t)+.1f:-.07f));TwoFlesh(f,shin.Hub,"Stag hide",[TwoRing(SZ*.03f,SX,SY,.057f,.05f,12),TwoRing(-SZ*.25f,SX,SY,.039f,.036f,12),TwoRing(-SZ*.45f,SX,SY,.045f,.041f,12)],TwoStarMilk,Surface.Mint);TwoSolid(f,shin.Hub,"Stag hoof",[TwoRing(-SZ*.43f,SX,SY,.05f,.046f,10),TwoRing(SX*.02f-SZ*.53f,SX,SY,.075f,.06f,10),TwoRing(SX*.03f-SZ*.59f,SX,SY,.085f,.065f,10)],TwoHoofGold,Surface.Mint);}
        }
        for(int k=0;k<3;k++)TwoPlate(f,trunk.Hub,"Stag mane",TwoSmooth(3,-SX*.79f+SZ*.15f,-SX*(.93f)+SZ*.13f+SY*(.07f*(k-1)),-SX*1.01f-SZ*(.09f+.03f*k)+SY*(.09f*(k-1))),[.05f,.07f,.055f,.01f],SX,.021f,TwoStarMilk,Surface.Mint);
        // Ten blossoms cross to every friend and close round them as a wreath.
        for(int i=0;i<c.Marks.Length;i++){int m=c.Marks[i];var h=HcChest(c,m)+SZ*.17f;float lag=.021f*i;
            for(int k=0;k<10;k++){int n=k,w=i;float leave=1.0f+.004f*k,there=1.05f+lag+.017f*k;float a=k*.6283f;var o=x*MathF.Cos(a)+flat*MathF.Sin(a);var bloom=f.Hub("Stag gift",default);bloom.StartAt=leave;SpUntil(bloom,2.531f+lag,0);Vector3 from=default;
                bloom.Animate=(p,t)=>{if(t<.012f||from==default)from=head.Pose(leave)*(SZ*(.71f+.05f*n)+SY*(.13f*(n-4.5f)));t+=leave;float u=Ease(t,leave,there+.13f);float spin=.53f*(t-1.1f);var ow=o.Rotated(SZ,spin);float fall=Ease(t,2.171f+.013f*n,2.471f+.011f*n);var ring=h+ow*(.71f+.13f*fall)-SZ*((h.Z-.09f)*fall)+SZ*(.05f*MathF.Sin(t*5+n));p.Node.Position=from.Lerp(ring,u)+SZ*(.71f*Crest(u));p.Node.Basis=TwoAlong(ow,SZ)*new Basis(SX,fall*5+n)*new Basis(SY,-.4f);p.Node.Scale=TwoKeep(Vector3.One*(1.31f*Ease(t,leave,leave+.09f)));};
                for(int j=0;j<5;j++){float b=j*1.2566f;var d=SY*MathF.Cos(b)+SZ*MathF.Sin(b);TwoPlate(f,bloom,"Stag bloom",TwoSmooth(3,d*.01f,d*.09f+SX*.04f,d*.17f+SX*.03f),[.013f,.047f,.043f,.006f],SX,.011f,TwoDawnRose,Surface.Mint);}On(f.Ovoid("Stag eye",SX*.03f,SX,.07f,.06f,TwoDawnGold,Surface.Mint),bloom);}
            Brief(f.Light("Wreath closes",h+face*.4f,1.71f,TwoDawnGold,Surface.Corona,.67f),1.031f+lag,.371f,.3f);}
        Quake(c,1.05f,.021f,.09f);
        TwoCoat(f,"two_dawnstag",p=>p.Name=="Stag hide"?0:p.Name=="Stag mane"?1:p.Name=="Stag horn"?2:p.Name=="Stag bloom"?3:p.Name=="Stag eye"?4:p.Name=="Stag hoof"?5:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.671f,1.05f)*(1-Ease(t,1.971f,2.371f)));s.SetShaderParameter("gone",p.Parent!.Name=="Stag gift"?Ease(t,2.391f,2.531f):0f);});
        TwoStrip(f);
        return .887f;
    }

    // ── Eagle Eye. A telescope with somebody inside. It draws itself out, finds each friend, and lends them its eye.
    float TwoStarSpyglass(Casting c)
    {
        c.Beats(.671f,.887f,1.871f,2.751f);
        var f=DrillFloor(c,2.751f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var body=TwoBody(c);var mid=c.Marks.Select(i=>HcChest(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;
        SocketLight(f,()=>body()+SZ*.31f,.007f,.271f,TwoTubeBrass);var hang=mid+SZ*2.57f-flat*.47f-x*.13f;
        Vector3 At(float t){float u=Ease(t,.091f,.451f),v=Ease(t,2.271f,2.631f);return (body()+SZ*.3f).Lerp(hang,u).Lerp(body()+SZ*.3f,v)+SZ*(.37f*Crest(u)+.47f*Crest(v)+.03f*MathF.Sin(t*4));}
        // It looks out over the lawn, then swings its great eye along the friends one after the other.
        Vector3 See(float t){var a=(x*.87f+flat*.41f+SZ*.27f).Normalized();var p=a;for(int i=0;i<c.Marks.Length;i++){var d=(HcChest(c,c.Marks[i])-hang+flat*1.3f).Normalized();p=p.Lerp(d,Ease(t,.631f+.131f*i,.731f+.131f*i));}return p.Lerp((x*.5f+flat*.9f+SZ*.13f).Normalized(),Ease(t,1.171f,1.431f)).Normalized();}
        float Open(float t)=>Ease(t,.311f,.671f)-Ease(t,2.031f,2.331f);
        var rig=new TwoRig(f,.091f,2.651f,t=>TwoPose(At(t),TwoAlong(See(t),SZ)*new Basis(SX,2.7f*(1-Ease(t,.091f,.571f))+3.1f*Ease(t,2.231f,2.631f)),1.51f*Ease(t,.091f,.371f)*(1-.9f*Ease(t,2.451f,2.631f))));
        float[] rad=[.31f,.255f,.205f,.16f];TwoLimb? last=null;
        for(int k=0;k<4;k++){int n=k;float r=rad[k];var tube=rig.Add("Glass tube",last,default,null,null,t=>n==0?SX*(.45f*Open(t)):-SX*(.41f*Math.Clamp(Open(t)*3.2f-.7f*(n-1),0,1)));last=tube;
            TwoSolid(f,tube.Hub,"Glass tube",[TwoRing(-SX*.24f,SY,SZ,r*.93f,r*.93f,26),TwoRing(-SX*.21f,SY,SZ,r,r,26),TwoRing(SX*.19f,SY,SZ,r*(k==0?1.09f:1),r*(k==0?1.09f:1),26),TwoRing(SX*.24f,SY,SZ,r*(k==0?1.17f:.97f),r*(k==0?1.17f:.97f),26)],TwoChartBlue,Surface.Mint,true);
            foreach(float u in new[]{-.21f,.07f*(k==0?1:0)+.2f*(k==0?0:1),.23f}){if(k>0&&u==.23f)continue;float w=r*(k==0&&u>.2f?1.19f:k==0&&u>0?1.07f:1.03f);TwoSolid(f,tube.Hub,"Glass band",[TwoRing(SX*(u-.035f),SY,SZ,w,w,26),TwoRing(SX*(u-.02f),SY,SZ,w*1.09f,w*1.09f,26),TwoRing(SX*(u+.02f),SY,SZ,w*1.09f,w*1.09f,26),TwoRing(SX*(u+.035f),SY,SZ,w,w,26)],TwoTubeBrass,Surface.Mint,true);}
            if(k==0){TwoSolid(f,tube.Hub,"Glass eye",[TwoRing(SX*.21f,SY,SZ,.33f,.33f,26),TwoRing(SX*.27f,SY,SZ,.27f,.27f,26),TwoRing(SX*.31f,SY,SZ,.15f,.15f,26),TwoRing(SX*.325f,SY,SZ,.02f,.02f,26)],TwoTubeBrass,Surface.Mint,true);
                // Two brass lids. It blinks once at every friend it finds.
                foreach(int s in new[]{-1,1}){int sd=s;var lid=rig.Add("Glass lid",tube,SX*.23f,t=>{float shut=1-Ease(t,.471f,.611f)+Ease(t,1.991f,2.111f);for(int i=0;i<3;i++)shut+=Crest((t-(.711f+.131f*i))/.091f);return new Basis(SY,sd*(-.17f-1.13f*(1-Math.Clamp(shut,0,1))));});TwoCut(f,lid.Hub,"Glass band",Enumerable.Range(0,9).Select(j=>{float a=j*MathF.PI/8;return SX*.12f+SY*(.35f*MathF.Cos(a))+SZ*(s*.35f*MathF.Sin(a));}).ToArray(),SX*.027f,TwoTubeBrass,Surface.Mint,.1f);}
                // Feathers of beaten brass over the brow, laid back like an eagle's.
                for(int j=0;j<7;j++){float a=(j-3)*.29f;var o=SZ*MathF.Cos(a)+SY*MathF.Sin(a);TwoPlate(f,tube.Hub,"Glass quill",TwoSmooth(4,SX*.19f+o*.37f,-SX*.05f+o*.49f,-SX*(.33f-.03f*Math.Abs(j-3))+o*.53f),[.03f,.06f,.065f,.05f,.007f],o,.017f,TwoTubeBrass,Surface.Mint);}}
            if(k==3)TwoSolid(f,tube.Hub,"Glass band",[TwoRing(-SX*.23f,SY,SZ,.13f,.13f,20),TwoRing(-SX*.31f,SY,SZ,.2f,.2f,20),TwoRing(-SX*.35f,SY,SZ,.21f,.21f,20),TwoRing(-SX*.36f,SY,SZ,.1f,.1f,20)],TwoTubeBrass,Surface.Mint,true);}
        // Three lenses leave the great one. Each hangs before the eyes of a friend, and the same gold eye is awake in it.
        for(int i=0;i<c.Marks.Length;i++){int m=c.Marks[i],w=i;var h=HcCrown(c,m)-SZ*.13f+face*.67f+x*.11f;float leave=.811f+.047f*i,there=1.05f+.013f*i,back=2.071f+.031f*i;
            var lens=f.Hub("Glass loan",default);lens.StartAt=leave;SpUntil(lens,back+.291f,0);lens.Animate=(p,t)=>{t+=leave;var home=rig.Root(t)*(SX*.8f);float u=Ease(t,leave,there)*(1-Ease(t,back,back+.271f));p.Node.Position=home.Lerp(h+SZ*(.03f*MathF.Sin(t*5+w)),u)+SZ*(.57f*Crest(u));p.Node.Basis=TwoAlong((face+x*(.21f*MathF.Sin(t*3+w))).Normalized(),SZ)*new Basis(SX,5.1f*(1-u));p.Node.Scale=TwoKeep(Vector3.One*(1.13f*Math.Max(.2f,u)*(1+.23f*Crest((t-there)/.19f))));};
            TwoPart(f,lens,"Glass band",Enumerable.Range(0,25).Select(j=>{float a=j*Mathf.Tau/24;return SY*(.43f*MathF.Cos(a))+SZ*(.43f*MathF.Sin(a));}).ToArray(),SX,'F',.043f,TwoTubeBrass,Surface.Mint);TwoSolid(f,lens,"Glass loan",[TwoRing(-SX*.01f,SY,SZ,.42f,.42f,26),TwoRing(SX*.05f,SY,SZ,.31f,.31f,26),TwoRing(SX*.08f,SY,SZ,.03f,.03f,26)],TwoTubeBrass,Surface.Mint,true);
            for(int j=0;j<4;j++){float a=j*MathF.PI/2;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);TwoShard(f,lens,"Glass band",o*.43f,o*.67f,.037f,4,TwoTubeBrass,Surface.Mint,.3f,0);}
            Brief(f.Light("Eye opens",h+face*.3f,1.61f,TwoDawnGold,Surface.Corona,.61f),1.031f+.013f*i,.331f,.3f);}
        TwoCoat(f,"two_starglass",p=>p.Name=="Glass tube"?0:p.Name is "Glass band"?1:p.Name=="Glass eye"?2:p.Name=="Glass loan"?3:p.Name=="Glass quill"?4:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.571f,.931f)*(1-Ease(t,1.971f,2.271f)));s.SetShaderParameter("look",Ease(t,.671f,1.05f));});
        TwoStrip(f);
        return .887f;
    }

    // ── Hunter Eye. A fox sits down in the middle of the lawn. Each of its nine tails has an eye at the end.
    float TwoNineTails(Casting c)
    {
        c.Beats(.671f,.887f,1.871f,2.751f);
        var f=DrillFloor(c,2.751f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var body=TwoBody(c);var mid=c.Marks.Select(i=>HcChest(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;
        SocketLight(f,()=>body()+SZ*.31f,.007f,.271f,TwoFoxFlame);var seat=HcFoot(c,c.Who.Id).Lerp(mid,.61f)-flat*.51f;seat.Z=0;var go=(x*.93f+flat*.37f).Normalized();var side=-x;const float big=1.41f;
        TwoGround(f,"two_ground_trail",2,seat,1.73f,1.37f,x,.111f,2.731f,TwoFoxFlame,TwoFoxEye,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.571f,.971f)*(1-Ease(t,1.871f,2.271f))));
        float Up(float t)=>Ease(t,.251f,.611f)-Ease(t,2.071f,2.571f);float Hit(float t)=>Ease(t,.871f,1.05f)-Ease(t,1.271f,1.631f);
        var rig=new TwoRig(f,.251f,2.577f,t=>TwoPose(seat-SZ*(2.5f*(1-Up(t))),TwoAlong(go,SZ)*new Basis(SY,.09f*Hit(t)),big));
        var trunk=rig.Add("Fox trunk");TwoFlesh(f,trunk.Hub,"Fox hide",[TwoRing(-SX*.19f+SZ*.03f,SX,SY,.17f,.17f,18),TwoRing(-SX*.19f+SZ*.17f,SX,SY,.29f,.27f,18),TwoRing(-SX*.11f+SZ*.39f,SX,SY,.25f,.23f,18),TwoRing(SX*.01f+SZ*.63f,SX,SY,.2f,.19f,18),TwoRing(SX*.09f+SZ*.83f,SX,SY,.16f,.16f,18),TwoRing(SX*.13f+SZ*.99f,SX,SY,.1f,.1f,18)],TwoFoxNight,Surface.Mint);
        foreach(int s in new[]{-1,1}){TwoFlesh(f,trunk.Hub,"Fox hide",[TwoRing(-SX*.27f+SY*s*.19f+SZ*.31f,SX,SY,.05f,.04f,14),TwoRing(-SX*.19f+SY*s*.23f+SZ*.23f,SX,SY,.2f,.09f,14),TwoRing(-SX*.11f+SY*s*.24f+SZ*.11f,SX,SY,.23f,.1f,14),TwoRing(SX*.05f+SY*s*.24f+SZ*.03f,SX,SY,.17f,.07f,14)],TwoFoxNight,Surface.Mint);
            TwoFlesh(f,trunk.Hub,"Fox hide",[TwoRing(SX*.13f+SY*s*.1f+SZ*.63f,SX,SY,.09f,.065f,12),TwoRing(SX*.19f+SY*s*.1f+SZ*.37f,SX,SY,.055f,.05f,12),TwoRing(SX*.19f+SY*s*.1f+SZ*.09f,SX,SY,.047f,.045f,12),TwoRing(SX*.24f+SY*s*.1f+SZ*.02f,SX,SY,.08f,.055f,12)],TwoFoxNight,Surface.Mint);}
        for(int k=0;k<7;k++){int s=k%2*2-1;TwoPlate(f,trunk.Hub,"Fox flame",TwoSmooth(4,SX*(.21f)+SY*s*(.02f*k)+SZ*(.93f-.05f*k),SX*(.31f)+SY*s*(.025f*k)+SZ*(.77f-.06f*k),SX*.25f+SY*s*(.02f*k)+SZ*(.57f-.06f*k)),[.03f,.075f,.08f,.05f,.007f],SX+SY*s*.3f,.021f,TwoFoxFlame,Surface.Mint);}
        var head=rig.Add("Fox head",trunk,SX*.15f+SZ*1.03f,t=>new Basis(SZ,.31f*MathF.Sin(t*2.3f)*(1-Hit(t)))*new Basis(SY,.13f+.21f*Hit(t)));Vector3[] R(float u,float w,float h,float z=0)=>TwoRing(SX*u+SZ*z,SY,SZ,w,h,16);
        TwoFlesh(f,head.Hub,"Fox hide",[R(-.17f,.07f,.07f),R(-.07f,.17f,.15f,.01f),R(.05f,.18f,.15f),R(.15f,.12f,.1f,-.03f),R(.29f,.055f,.05f,-.06f),R(.41f,.035f,.03f,-.07f),R(.44f,.01f,.01f,-.07f)],TwoFoxNight,Surface.Mint);
        foreach(int s in new[]{-1,1}){TwoPlate(f,head.Hub,"Fox hide",TwoSmooth(4,-SX*.03f+SY*s*.11f+SZ*.09f,-SX*.05f+SY*s*.17f+SZ*.29f,-SX*.09f+SY*s*.2f+SZ*.53f),[.09f,.1f,.075f,.04f,.005f],SX,.037f,TwoFoxNight,Surface.Mint);TwoPlate(f,head.Hub,"Fox flame",TwoSmooth(3,SX*.01f+SY*s*.12f+SZ*.13f,-SX*.005f+SY*s*.165f+SZ*.27f,-SX*.05f+SY*s*.19f+SZ*.43f),[.045f,.055f,.035f,.005f],SX,.017f,TwoFoxFlame,Surface.Mint);On(f.Ovoid("Fox eye",SX*.13f+SY*s*.1f+SZ*.03f,SX+SY*s*.6f,.1f,.05f,TwoFoxEye,Surface.Mint),head.Hub);}
        // Nine tails. At rest they stand behind it like a hand of cards. Five go for one foe and four for the other.
        const int joints=11;var root=trunk;
        for(int k=0;k<9;k++){int n=k,m=c.Marks[k%c.Marks.Length];float a=.27f+(k-4)*.27f;var q=HcChest(c,m)+x*(.17f*MathF.Sin(k*2.1f))+SZ*(.27f*MathF.Cos(k*1.7f));
            Vector3 Tail(float v,float t){var r=rig.Root(t)*(-SX*.31f+SZ*.15f);float fan=Ease(t,.411f,.771f)*(1-Ease(t,1.871f,2.171f));float sway=.13f*MathF.Sin(t*3.1f+n+v*2.7f);var up=SZ*MathF.Cos(a*fan+sway*.5f)+side*MathF.Sin(a*fan+sway*.5f);var rest=r-flat*(.31f*MathF.Sin(v*2.4f))+up*(1.71f*v*(.57f+.43f*fan))+side*((a-.27f)*.31f*v*v*fan);
                float h=Hit(t);if(h<=0)return rest;var top=r+SZ*(2.1f+.13f*(n%3))+side*(.71f*MathF.Sin(a-.27f))+x*.9f;var tip=q+x*.05f;float w=1-v;var strike=r*(w*w*w)+top*(3*w*w*v)+(q+SZ*(.71f)-x*1.1f)*(3*w*v*v)+tip*(v*v*v);return rest.Lerp(strike,Ease(h,.15f*(1-v),1));}
            float Fat(float v)=>.055f+.15f*MathF.Pow(Math.Max(0,MathF.Sin(MathF.Min(3.1f,.25f+v*2.75f))),.9f);
            for(int j=0;j<joints;j++){int i=j;var bone=f.Hub($"Fox tail {j}",default);bone.StartAt=.251f;SpUntil(bone,2.577f,0);bone.Animate=(p,t)=>{t+=.251f;var p0=Tail(i/(float)joints,t);var p1=Tail((i+1f)/joints,t);var d=p1-p0;if(d.LengthSquared()<1e-6f)d=SZ*.01f;p.Node.Position=(p0+p1)*.5f;p.Node.Basis=TwoAlong(d.Normalized(),MathF.Abs(d.Normalized().Z)>.93f?go:SZ);float thin=big*(1-.31f*Hit(t));p.Node.Scale=TwoKeep(new Vector3(d.Length()*1.17f,thin,thin));};
                float r0=Fat(j/(float)joints),r1=Fat((j+.5f)/joints),r2=Fat((j+1f)/joints);TwoSolid(f,bone,j>=joints-3?"Fox flame":"Fox hide",[TwoRing(-SX*.5f,SY,SZ,r0,r0,12),TwoRing(default,SY,SZ,r1,r1,12),TwoRing(SX*.5f,SY,SZ,j==joints-1?.02f:r2,j==joints-1?.02f:r2,12)],TwoFoxNight,Surface.Mint,true);}
            var eye=f.Hub("Fox sight",default);eye.StartAt=.411f;SpUntil(eye,2.271f,0);eye.Animate=(p,t)=>{t+=.411f;var at=Tail(.87f,t);p.Node.Position=at+face*.19f;p.Node.Basis=TwoAlong(face,SZ)*new Basis(SX,.3f*MathF.Sin(n*3f));p.Node.Scale=TwoKeep(Vector3.One*(big*Math.Max(.05f,Ease(t,.551f+.037f*n,.671f+.037f*n)*(1-Ease(t,2.071f,2.251f)))));};
            TwoSolid(f,eye,"Fox sight",[TwoRing(-SX*.01f,SY,SZ,.15f,.093f,20),TwoRing(SX*.03f,SY,SZ,.11f,.067f,20),TwoRing(SX*.05f,SY,SZ,.02f,.013f,20)],TwoFoxEye,Surface.Mint,true);}
        foreach(int m in c.Marks){var h=HcChest(c,m);
            FuryReaction(c,m,1.05f,.063f);HcBurst(c,HcWorld(m),1.05f,3.5f,14);Slivers(f,h+face*.3f,go,1.81f,14,TwoFoxFlame,1.053f,.14f);Brief(f.Light("Tails land",h+face*.6f,2.71f,TwoFoxFlame,Surface.Starburst,.85f),1.021f,.211f,.3f);}
        Quake(c,1.05f,.047f,.12f);
        TwoCoat(f,"two_ninetails",p=>p.Name=="Fox hide"?0:p.Name=="Fox flame"?1:p.Name=="Fox eye"?2:p.Name=="Fox sight"?3:-1,(p,s,t)=>{s.SetShaderParameter("along",p.Parent!.Name.StartsWith("Fox tail ")&&int.TryParse(p.Parent.Name["Fox tail ".Length..],out int no)?no:-1);s.SetShaderParameter("wake",Ease(t,.571f,.971f)*(1-Ease(t,1.871f,2.271f)));s.SetShaderParameter("stare",Hit(t));});
        TwoStrip(f);
        return .887f;
    }
}
