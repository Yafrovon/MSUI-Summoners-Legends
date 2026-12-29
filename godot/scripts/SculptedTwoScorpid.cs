using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Dune Scorpid. Under its dune there is a buried kingdom that still keeps its hours, its names and its dead. The
// scorpid knows where each thing lies and calls it up through the sand.
public partial class Valley
{
    static readonly Color TwoFulgur=new("9fe8d0"),TwoGypsum=new("ffb08a"),TwoSandGold=new("f2c26b"),TwoDialBlue=new("5f8dff"),TwoSunName=new("ffd45e"),TwoCarnelian=new("ff4d38"),TwoFrostStone=new("9fdcff"),TwoStarBrass=new("8df0b0"),TwoPaleGold=new("fff0b8"),TwoIchor=new("8a4dff"),TwoOldLinen=new("d9c49a");

    // ── Hex. Lightning struck the dune once and stayed there as glass. It still knows how to strike.
    float TwoGlassLightning(Casting c)
    {
        c.Beats(.571f,.881f,1.491f,2.397f);
        var f=DrillFloor(c,2.397f);int m=c.Marks[0];bool held=!TwoStudy!.Miss;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;var home=HcChest(c,c.Who.Id);var root=foot-x*1.31f+flat*.21f;var w=((foot-root) with{Z=0}).Normalized();
        SocketLight(f,()=>home,.007f,.217f,TwoFulgur);DenTrail(f,home,root+SZ*.1f,SZ*1.5f,TwoFulgur,.051f,.171f,.83f);
        TwoGround(f,"two_ground_dune",0,root+w*.37f,1.47f,1.07f,x,.193f,2.283f,TwoFulgur,TwoPaleGold,7,(s,t)=>s.SetShaderParameter("run",Ease(t,.611f,.871f)*(1-Ease(t,1.113f,1.471f))));
        const int joints=8;
        Vector3 Bend(float u,float t){
            float up=Ease(t,.257f,.631f)-Ease(t,1.671f,2.171f),hit=Ease(t,.937f,1.05f)-.8f*Ease(t,1.213f,1.571f);
            var a=root-SZ*(3.3f*(1-up));var b=a+SZ*2.13f-w*.57f;var e=(root+SZ*(2.87f-3.3f*(1-up))+w*.37f).Lerp(q+w*.05f,hit*up);var d=(root+SZ*(3.31f-3.3f*(1-up))-w*.11f).Lerp(q-w*.71f+SZ*1.31f,hit*up);
            float v=1-u;return a*(v*v*v)+b*(3*v*v*u)+d*(3*v*u*u)+e*(u*u*u);
        }
        for(int k=0;k<joints;k++){
            int n=k;float u=(k+.5f)/joints;bool last=k==joints-1;var seat=f.Hub($"Bolt {k}",default);seat.Animate=(p,t)=>{p.Node.Position=Bend(u,t);p.Node.Basis=TwoAlong(Bend(Math.Min(1,u+.05f),t)-Bend(u-.05f,t),face);};
            float r=.27f-.017f*k;Vector3[] R(float o,float s,float y,float z)=>TwoRing(SX*o+SY*y+SZ*z,SY,SZ,s,s*.87f,6,.4f*n);
            if(!last)TwoSolid(f,seat,"Fused trunk",[R(-.27f,r*.67f,0,0),R(-.11f,r*1.13f,.03f*(n%2==0?1:-1),.02f),R(.09f,r*.81f,-.03f,.03f),R(.27f,r*.73f,0,0)],TwoFulgur,Surface.Mint);
            else{TwoSolid(f,seat,"Fused trunk",[R(-.27f,.17f,0,0),R(-.05f,.31f,0,0),R(.13f,.23f,0,0),R(.29f,.09f,0,0)],TwoFulgur,Surface.Mint);TwoShard(f,seat,"Fused sting",SX*.17f,SX*.71f,.131f,5,TwoPaleGold,Surface.Mint,.2f,.1f);}
            for(int j=0;j<3&&!last;j++){float a=j*2.094f+n*1.3f;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);var knee=o*(r+.17f)+SX*(.11f+.05f*j);TwoShard(f,seat,"Fused fork",o*r*.6f,knee,.071f,5,TwoFulgur,Surface.Mint,.4f,0);TwoShard(f,seat,"Fused fork",knee-o*.03f,knee+o*(.17f+.07f*(n%3))+SX*.23f,.047f,4,TwoFulgur,Surface.Mint,.3f,0);}
        }
        FuryReaction(c,m,1.05f,.061f);HcBurst(c,HcWorld(m),1.05f,3.4f,11);Quake(c,1.05f,.037f,.12f);Brief(f.Light("Glass strikes",q+face*.5f,2.87f,TwoFulgur,Surface.Starburst,.87f),1.021f,.231f,.3f);Slivers(f,q+face*.3f,x,1.71f,14,TwoFulgur,1.053f,.13f);
        if(held){
            for(int k=0;k<8;k++){float a=k*.7854f,go=1.087f+.023f*k;int n=k;var bead=f.Hub("Green glass",default);bead.StartAt=go;SpUntil(bead,2.071f+.013f*k,0);var o=x*MathF.Cos(a)+face*MathF.Sin(a);
                bead.Animate=(p,t)=>{t+=go;float grow=Ease(t,go,go+.13f),drop=Ease(t,1.813f,2.067f);p.Node.Position=q+o*(.43f+.04f*MathF.Sin(t*4+n))+SZ*(.31f*MathF.Cos(n*2.1f)-1.6f*drop*drop);p.Node.Basis=TwoAlong(o+SZ*.5f,face)*new Basis(SX,drop*5);p.Node.Scale=Vector3.One*Math.Max(.03f,grow*(1-.6f*drop));};
                TwoShard(f,bead,"Venom glass",-SX*.13f,SX*(.31f+.09f*(k%3)),.097f,5,TwoVitriol,Surface.Mint,.4f);}
        }
        TwoCoat(f,"two_fulgurite",p=>p.Name is "Fused trunk" or "Fused fork"?0:p.Name=="Fused sting"?1:p.Name=="Venom glass"?2:-1,(p,s,t)=>{
            float at=p.Parent!.Name.StartsWith("Bolt ")&&int.TryParse(p.Parent.Name["Bolt ".Length..],out int no)?no/(float)joints:0;
            s.SetShaderParameter("bolt",Crest((t-.791f-.23f*at)/.17f)+Crest((t-1.021f-.05f*(1-at))/.19f));s.SetShaderParameter("wake",Ease(t,.431f,.811f)*(1-.8f*Ease(t,1.571f,1.971f)));
        });
        TwoStrip(f);
        return .881f;
    }

    // ── Blight. A desert rose, the flower that grows where water has died. Its petals shut over what they touch.
    float TwoDesertRose(Casting c)
    {
        c.Beats(.671f,.893f,1.731f,2.691f);
        var f=DrillFloor(c,2.691f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();int proof=TwoStudy!.Miss?c.Marks[0]:int.MinValue;var mid=c.Marks.Select(i=>HcFoot(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;mid.Z=0;var bed=mid-flat*.31f;var home=HcChest(c,c.Who.Id);
        SocketLight(f,()=>home,.007f,.217f,TwoGypsum);DenTrail(f,home,bed+SZ*.1f,SZ*1.7f,TwoGypsum,.051f,.177f,.87f);
        TwoGround(f,"two_ground_dune",1,bed,1.91f,1.31f,x,.197f,2.577f,TwoGypsum,TwoPaleGold,9,(s,t)=>s.SetShaderParameter("run",Ease(t,.571f,1.031f)*(1-Ease(t,1.871f,2.171f))));
        float Up(float t)=>Ease(t,.271f,.611f)-Ease(t,1.971f,2.431f);
        for(int row=0;row<4;row++){int r=row,count=5+row;for(int k=0;k<count;k++){
            int n=k;float a=k*Mathf.Tau/count+row*.57f;var o=x*MathF.Cos(a)+face*MathF.Sin(a);var leaf=f.Hub("Rose seat",default);
            leaf.Animate=(p,t)=>{float open=Ease(t,.531f+.031f*(3-r),.891f+.021f*(3-r))*(1-Ease(t,1.731f,2.013f))+.23f*(Ease(t,1.01f,1.05f)-Ease(t,1.113f,1.391f));float lean=.09f+(.27f+.36f*r)*open;p.Node.Position=bed+SZ*(.21f+.13f*(3-r)-2.3f*(1-Up(t)))+o*(.11f+.13f*r+.13f*open);p.Node.Basis=TwoAlong(SZ*MathF.Cos(lean)+o*MathF.Sin(lean),o)*new Basis(SX,.17f*MathF.Sin(n*3.1f));};
            float len=1.27f+.05f*row,half=.37f+.09f*row;
            TwoCut(f,leaf,"Rose blade",[-SX*.17f-SY*half*.3f,SX*len*.31f-SY*half,SX*len*.71f-SY*half*.91f,SX*len*.97f-SY*half*.37f,SX*len+SY*half*.13f,SX*len*.79f+SY*half*.87f,SX*len*.33f+SY*half,-SX*.17f+SY*half*.3f],SZ*.081f,TwoGypsum,Surface.Mint,.045f);
        }}
        On(f.Ovoid("Rose heart",default,SZ,.41f,.61f,TwoPaleGold,Surface.Mint),f.Hub("Heart seat",default));f.Pieces.Last(p=>p.Name=="Heart seat").Animate=(p,t)=>{p.Node.Position=bed+SZ*(1.03f-2.7f*(1-Up(t)));p.Node.Basis=new Basis(SZ,t);p.Node.Scale=Vector3.One*Math.Max(.05f,Ease(t,.671f,.931f)*(1-Ease(t,1.731f,1.971f)));};
        for(int i=0;i<c.Marks.Length;i++){
            int m=c.Marks[i];bool shut=m!=proof;var q=HcChest(c,m);FuryReaction(c,m,1.05f,.049f);HcBurst(c,HcWorld(m),1.05f,3.1f,10);Slivers(f,q+face*.3f,x,1.41f,11,TwoGypsum,1.053f,.12f);Brief(f.Light("Petal strikes",q+face*.4f,2.47f,TwoGypsum,Surface.Starburst,.83f),1.021f,.231f,.3f);
            for(int k=0;k<5;k++){
                float a=k*1.2566f+.31f+i;var o=x*MathF.Cos(a)+SZ*MathF.Sin(a);float go=.861f+.007f*k,over=shut?2.013f+.031f*k:1.117f;int n=k;var petal=f.Hub("Flying petal",default);petal.StartAt=go;SpUntil(petal,over+.291f,0);var from=bed+SZ*1.51f+x*(.31f*MathF.Cos(a));
                petal.Animate=(p,t)=>{t+=go;float u=Math.Clamp((t-go)/(1.05f-go),0,1),fold=shut?Ease(t,1.097f,1.257f):0,v=Math.Max(0,t-over);u*=u;p.Node.Position=from.Lerp(q+o*.23f+face*.41f,u)+SZ*(.31f*Crest(u))+o*(shut?.0f:2.3f*v)-SZ*(5.3f*v*v)+face*(.9f*v);p.Node.Basis=TwoAlong((q-from).Lerp(o+face*(1.1f-.9f*fold),Ease(t,1.03f,1.07f)),face)*new Basis(SX,(1-u)*5+v*9);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,go,go+.05f)*(1-Ease(v,.151f,.287f)));};
                TwoCut(f,petal,"Rose blade",[-SX*.21f-SY*.09f,SX*.07f-SY*.23f,SX*.37f-SY*.19f,SX*.51f,SX*.37f+SY*.19f,SX*.07f+SY*.23f,-SX*.21f+SY*.09f],SZ*.071f,TwoGypsum,Surface.Mint,.03f);
            }
        }
        Quake(c,1.05f,.043f,.13f);
        TwoCoat(f,"two_desertrose",p=>p.Name=="Rose blade"?0:p.Name=="Rose heart"?1:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.531f,.931f)*(1-.8f*Ease(t,1.731f,2.071f)));s.SetShaderParameter("ring",Ease(t,1.021f,1.05f)*(1-Ease(t,1.113f,1.431f)));});
        TwoStrip(f);
        return .893f;
    }

    // ── Pincer Twist. A dervish made of sand. The hem of its robe is what cuts, once going round and once coming back.
    float TwoSandDervish(Casting c)
    {
        c.Beats(.573f,.793f,1.451f,2.671f);
        var f=DrillFloor(c,2.671f);int m=c.Marks[0];bool held=!TwoStudy!.Miss;var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;
        SocketLight(f,TwoPalm(c),.283f,.541f,TwoSandGold);
        TwoGround(f,"two_ground_dune",2,foot,2.13f,1.53f,x,.177f,2.553f,TwoSandGold,TwoPaleGold,8,(s,t)=>s.SetShaderParameter("run",Ease(t,.431f,.791f)*(1-Ease(t,1.671f,2.171f))));
        float Way(float t)=>2.61f-1.31f*Ease(t,.571f,.98f)-1.57f*Ease(t,.997f,1.21f)-1.31f*Ease(t,1.21f,2.071f);
        float Near(float t)=>1.67f-.53f*(Ease(t,.831f,.98f)-Ease(t,.99f,1.09f)+Ease(t,1.11f,1.21f)-Ease(t,1.231f,1.471f));
        Vector3 At(float t)=>foot+(x*MathF.Cos(Way(t))+face*(.71f*MathF.Sin(Way(t))-.17f))*Near(t)-SZ*(3.1f*(1-Ease(t,.271f,.591f)+Ease(t,1.913f,2.391f)));
        float Spin(float t)=>9.7f*t+7*Ease(t,.671f,1.213f)+6*Ease(t,1.913f,2.391f);
        var body=f.Hub("Dervish",default);body.Animate=(p,t)=>{p.Node.Position=At(t);var way=At(t+.02f)-At(t-.02f);way.Z=0;p.Node.Basis=(way.LengthSquared()<1e-5f?Basis.Identity:new Basis(SZ.Cross(way).Normalized(),.17f))*new Basis(SZ,Spin(t))*Basis.FromScale(Vector3.One*1.23f);};
        Vector3[] R(float z,float r,float fold)=>Enumerable.Range(0,36).Select(k=>{float a=k*Mathf.Tau/36,g=r*(1+fold*MathF.Cos(a*9));return SX*(g*MathF.Cos(a-.5f*fold*3))+SY*(g*MathF.Sin(a-.5f*fold*3))+SZ*(z+fold*.23f*MathF.Cos(a*9));}).ToArray();
        TwoSolid(f,body,"Sand robe",[R(1.47f,.15f,0),R(1.33f,.33f,.01f),R(1.13f,.29f,.02f),R(.97f,.25f,.02f),R(.83f,.41f,.05f),R(.67f,.73f,.07f),R(.53f,1.03f,.08f),R(.47f,1.17f,.08f),R(.41f,1.13f,.08f),R(.61f,.67f,.06f),R(.79f,.31f,.04f)],TwoSandGold,Surface.Bark,true);
        On(f.Ovoid("Sand face",SZ*1.63f,SZ,.33f,.39f,TwoOldLinen,Surface.Bark),body);TwoSolid(f,body,"Sand hat",[R(1.71f,.23f,0),R(1.79f,.21f,0),R(1.97f,.17f,0),R(2.31f,.071f,0),R(2.41f,.02f,0)],TwoCarnelian,Surface.Bark,true);
        foreach(int s in new[]{-1,1}){TwoPart(f,body,"Sand robe",TwoSmooth(10,SX*s*.2f+SZ*1.31f,SX*s*.57f+SZ*(1.31f+.13f*s),SX*s*.97f+SZ*(1.37f+.31f*s)),SY,'J',.091f,TwoSandGold,Surface.Bark);TwoPart(f,body,"Sash",TwoSmooth(14,SX*s*.93f+SZ*(1.37f+.3f*s),SX*s*1.21f+SY*s*.31f+SZ*1.21f,SX*s*1.03f+SY*s*.83f+SZ*1.03f,SX*s*.51f+SY*s*1.27f+SZ*.87f),SZ,'V',.131f,TwoCarnelian,Surface.Bark);}
        for(int k=0;k<9;k++){float a=k*Mathf.Tau/9;var o=SX*MathF.Cos(a)+SY*MathF.Sin(a);TwoShard(f,body,"Hem blade",o*1.11f+SZ*.33f,o*1.47f+SZ.Cross(o)*-.17f+SZ*.31f,.087f,4,TwoPaleGold,Surface.Mint,.4f,.2f);}
        foreach(float hit in new[]{.98f,1.21f}){FuryReaction(c,m,hit,.063f);HcBurst(c,HcWorld(m),hit,3.3f,12);Slivers(f,q,x*(hit<1?1:-1),1.77f,13,TwoSandGold,hit+.005f,.13f);Brief(f.Light("Hem cuts",q+face*.4f,2.71f,TwoSandGold,Surface.Starburst,.85f),hit-.029f,.207f,.3f);}
        Quake(c,1.21f,.047f,.13f);
        if(held){
            // The sand it throws off goes on turning round the foe, slower with each turn.
            for(int k=0;k<3;k++){int n=k;var band=f.Hub("Drag seat",default);band.StartAt=1.243f+.031f*k;SpUntil(band,2.413f-.03f*k,0);float at=band.StartAt;float r=.67f+.09f*k;
                band.Animate=(p,t)=>{t+=at;float go=Ease(t,2.071f,2.397f-.03f*n);p.Node.Position=foot+SZ*((.31f+.41f*n)*(1-go)-.23f*go);p.Node.Basis=new Basis(SZ,(n%2==0?1:-1)*(5.1f*(1-MathF.Exp(-2.1f*(t-at)))))*new Basis(SX,.17f*(n-1));p.Node.Scale=Vector3.One*Math.Max(.05f,Ease(t,at,at+.171f)*(1-.4f*go));};
                TwoPart(f,band,"Drag band",Enumerable.Range(0,28).Select(j=>{float a=j*.2094f;return SX*(r*MathF.Cos(a))+SY*(r*MathF.Sin(a))+SZ*(.07f*MathF.Sin(a*3+n));}).ToArray(),SZ,'V',.143f,TwoSandGold,Surface.Bark);}
        }
        TwoCoat(f,"two_sandrobe",p=>p.Name=="Sand robe"?0:p.Name=="Drag band"?1:p.Name=="Sash"?2:p.Name=="Sand hat"?5:p.Name=="Sand face"?3:p.Name=="Hem blade"?4:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.431f,.791f)*(1-Ease(t,1.913f,2.271f)));s.SetShaderParameter("cut",Math.Max(Ease(t,.951f,.98f)*(1-Ease(t,1.021f,1.131f)),Ease(t,1.181f,1.21f)*(1-Ease(t,1.251f,1.471f))));});
        TwoStrip(f);
        return .793f;
    }

    // ── Sand Sink. A sundial opens round the foe. Its shadow is the blade, and the hours it cuts off go to the scorpid.
    float TwoHourThief(Casting c)
    {
        c.Beats(.633f,.887f,1.657f,2.683f);
        var f=DrillFloor(c,2.683f);int m=c.Marks[0],own=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;var home=HcChest(c,own);
        SocketLight(f,()=>home,.007f,.217f,TwoSandGold);DenTrail(f,home,foot+SZ*.1f,SZ*1.7f,TwoSandGold,.051f,.177f,.83f);
        TwoGround(f,"two_ground_dune",3,foot,2.17f,1.57f,x,.193f,2.567f,TwoSandGold,TwoDialBlue,7,(s,t)=>s.SetShaderParameter("run",Ease(t,.671f,1.05f)*(1-Ease(t,1.871f,2.171f))));
        float Up(float t,float lag)=>Ease(t,.271f+lag,.571f+lag)-Ease(t,1.931f+lag,2.341f+lag);
        const int hours=12;
        for(int k=0;k<hours;k++){
            int n=k;float a=k*Mathf.Tau/hours+.13f,lag=.013f*k;var o=x*MathF.Cos(a)*1.79f+flat*MathF.Sin(a)*1.27f;var way=o.Normalized();var stone=f.Hub($"Hour {k}",default);
            stone.Animate=(p,t)=>{p.Node.Position=foot+o+SZ*(-1.1f*(1-Up(t,lag))+.05f*MathF.Sin(t*4+n));p.Node.Basis=TwoAlong(SZ-way*.27f,way);};
            TwoCut(f,stone,"Hour stone",[-SX*.21f-SY*.27f,SX*.57f-SY*.23f,SX*.77f,SX*.57f+SY*.23f,-SX*.21f+SY*.27f],SZ*.171f,TwoSandGold,Surface.Masonry,.04f);
            TwoShard(f,stone,"Hour light",SX*.17f+SZ*.13f,SX*.55f+SZ*.13f,.091f,6,TwoDialBlue,Surface.Mint,.5f,0);
        }
        // The gnomon stands behind the foe and is the only thing here with an edge.
        var pin=f.Hub("Gnomon",default);pin.Animate=(p,t)=>{p.Node.Position=foot-flat*.77f-SZ*(3.1f*(1-Up(t,0)));p.Node.Basis=new Basis(flat,.0f);};
        TwoCut(f,pin,"Gnomon fin",[-x*.97f-SZ*.1f,x*.83f-SZ*.1f,x*.69f+SZ*.51f,x*.81f+SZ*1.37f,x*.71f+SZ*2.71f,x*.21f+SZ*1.79f,-x*.33f+SZ*.83f],flat*.21f,TwoSandGold,Surface.Masonry,.06f);
        On(f.Ovoid("Gnomon eye",x*.41f+SZ*1.43f+flat*.11f,flat,.43f,.21f,TwoSunName,Surface.Mint),pin);
        float Sweep(float t)=>2.71f-1.77f*Ease(t,.671f,.923f)-2.41f*Ease(t,.923f,1.13f)-.71f*Ease(t,1.13f,1.871f);
        var shade_=f.Hub("Shadow blade seat",default);shade_.StartAt=.631f;SpUntil(shade_,2.013f,0);shade_.Animate=(p,t)=>{t+=.631f;p.Node.Position=foot+SZ*(1.03f+.11f*MathF.Sin(t*3));p.Node.Basis=TwoAlong(x*MathF.Cos(Sweep(t))+flat*MathF.Sin(Sweep(t)),SZ);p.Node.Scale=new Vector3(Math.Max(.03f,Ease(t,.631f,.853f)*(1-Ease(t,1.671f,2.007f))),1,1);};
        TwoCut(f,shade_,"Shadow blade",[SX*.17f-SY*.09f,SX*.67f-SY*.41f,SX*1.51f-SY*.37f,SX*2.31f,SX*1.51f+SY*.13f,SX*.67f+SY*.17f,SX*.17f+SY*.09f],SZ*.097f,TwoDialBlue,Surface.Mint,.03f);
        FuryReaction(c,m,1.05f,.073f);HcBurst(c,HcWorld(m),1.05f,3.7f,12);Quake(c,1.05f,.047f,.14f);Slivers(f,q,x,1.83f,14,TwoDialBlue,1.053f,.13f);Brief(f.Light("Shadow cuts",q+face*.4f,2.97f,TwoDialBlue,Surface.Starburst,.87f),1.021f,.241f,.3f);
        TwoDrawn(f,c,m,1.063f,.7f,.25f,TwoTide,()=>HcChest(c,own),.427f);
        TwoCoat(f,"two_sundial",p=>p.Name is "Hour stone" or "Gnomon fin"?0:p.Name=="Hour light"?1:p.Name=="Shadow blade"?2:p.Name=="Gnomon eye"?3:-1,(p,s,t)=>{
            int no=p.Parent!.Name.StartsWith("Hour ")&&int.TryParse(p.Parent.Name["Hour ".Length..],out int h)?h:0;s.SetShaderParameter("wake",Ease(t,.471f+.021f*no,.571f+.021f*no));s.SetShaderParameter("taken",no<9?Ease(t,1.05f+.033f*no,1.097f+.033f*no):0);s.SetShaderParameter("strike",Ease(t,1.021f,1.05f)*(1-Ease(t,1.113f,1.391f)));
        });
        TwoStrip(f);
        return .887f;
    }

    // ── Marking Sting. An obelisk that writes. Its capstone lifts, looks at the foe and burns a name on it.
    float TwoNameStone(Casting c)
    {
        c.Beats(.661f,.897f,1.691f,2.717f);
        var f=DrillFloor(c,2.717f);int m=c.Marks[0];bool held=!TwoStudy!.Miss;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;var home=HcChest(c,c.Who.Id);var stand=foot-x*1.93f-flat*.17f;
        SocketLight(f,()=>home,.007f,.217f,TwoSunName);DenTrail(f,home,stand+SZ*.1f,SZ*1.7f,TwoSunName,.051f,.177f,.83f);
        TwoGround(f,"two_ground_dune",4,stand,1.37f,1.03f,x,.191f,2.601f,TwoSunName,TwoPaleGold,8,(s,t)=>s.SetShaderParameter("run",Ease(t,.571f,.911f)*(1-Ease(t,1.671f,2.071f))));
        float Up(float t)=>Ease(t,.267f,.631f)-Ease(t,1.991f,2.447f);
        var needle=f.Hub("Obelisk",default);needle.Animate=(p,t)=>{p.Node.Position=stand-SZ*(3.5f*(1-Up(t)));p.Node.Basis=new Basis(SZ,.53f);};
        Vector3[] R(float r,float z)=>TwoRing(SZ*z,x,flat,r*1.414f,r*1.414f,4,.7854f);
        TwoSolid(f,needle,"Name stone",[R(.61f,-.1f),R(.61f,.17f),R(.51f,.19f),R(.49f,.31f),R(.29f,2.13f)],TwoSandGold,Surface.Masonry);
        var tipHome=stand+SZ*2.17f;var cap=f.Hub("Capstone",default);
        Vector3 Cap(float t)=>tipHome+SZ*(.41f*(Ease(t,.631f,.851f)-Ease(t,1.731f,1.971f))-3.5f*(1-Up(t)));
        var look=(q-tipHome).Normalized();cap.Animate=(p,t)=>{float turn=Ease(t,.671f,.877f)-Ease(t,1.671f,1.931f);p.Node.Position=Cap(t);p.Node.Basis=new Basis(SZ.Cross(look).Normalized(),MathF.Acos(Math.Clamp(SZ.Dot(look),-1,1))*turn)*new Basis(SZ,.53f+turn*4.7f);};
        TwoSolid(f,cap,"Cap gold",[R(.29f,-.01f),R(.31f,.07f),R(.03f,.63f)],TwoSunName,Surface.Bronze);On(f.Ovoid("Cap eye",SZ*.27f,SZ,.31f,.41f,TwoPaleGold,Surface.Mint),cap);
        // The writing travels down the light as solid signs and closes into a cartouche on the chest.
        const int signs=9;var ringSide=x;var ringUp=SZ;
        for(int k=0;k<signs;k++){
            int n=k;float a=k*Mathf.Tau/signs,go=.861f+.007f*k,over=held?2.171f+.013f*k:1.113f+.007f*k;var sign_=f.Hub("Sign seat",default);sign_.StartAt=go;SpUntil(sign_,over+.317f,0);var seat=q+face*.47f+(ringSide*MathF.Cos(a)*.51f+ringUp*MathF.Sin(a)*.63f);
            sign_.Animate=(p,t)=>{t+=go;float u=Ease(t,go,1.05f),v=Math.Max(0,t-over);p.Node.Position=(Cap(go)+look*.6f).Lerp(seat,u)-SZ*(4.9f*v*v)+(seat-q).Normalized()*(held?.3f*v:2.1f*v);p.Node.Basis=TwoAlong(ringSide*-MathF.Sin(a)+ringUp*MathF.Cos(a),face)*new Basis(SX,(1-u)*7+v*8);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,go,go+.06f)*(1-Ease(v,.171f,.313f)));};
            if(k%3==0){On(f.Ovoid("Gold sign",default,SX,.13f,.27f,TwoSunName,Surface.Bronze),sign_);TwoShard(f,sign_,"Gold sign",-SY*.17f,SY*.19f,.047f,4,TwoSunName,Surface.Bronze,.5f,0);}
            else if(k%3==1){TwoPart(f,sign_,"Gold sign",TwoSmooth(8,-SX*.19f,-SX*.07f+SY*.11f,SX*.07f-SY*.11f,SX*.19f),SZ,'J',.047f,TwoSunName,Surface.Bronze);}
            else{TwoCut(f,sign_,"Gold sign",[-SX*.17f-SY*.11f,SX*.17f-SY*.11f,SX*.05f+SY*.15f,-SX*.09f+SY*.1f],SZ*.071f,TwoSunName,Surface.Bronze,.02f);}
        }
        Brief(f.Streak("Written light",Cap(1.01f)+look*.4f,q,.31f,TwoSunName,.91f,Surface.Wake),.997f,.271f,.3f);
        if(held){
            var ring=f.Hub("Cartouche seat",default);ring.StartAt=1.053f;SpUntil(ring,2.487f,0);ring.Animate=(p,t)=>{t+=1.053f;float v=Ease(t,2.217f,2.481f);p.Node.Position=q+face*.41f-SZ*(1.5f*v*v);p.Node.Basis=new Basis(x,v*1.3f);p.Node.Scale=Vector3.One*Math.Max(.05f,(1.71f-.71f*Ease(t,1.053f,1.171f))*(1-.8f*v));};
            foreach(float r in new[]{.77f,.67f})TwoPart(f,ring,"Name rope",Enumerable.Range(0,37).Select(k=>{float a=k*.17453f;return x*(MathF.Cos(a)*r*.87f)+SZ*(MathF.Sin(a)*r*1.07f);}).ToArray(),face,'J',.049f,TwoSunName,Surface.Bronze);
            TwoPart(f,ring,"Name rope",[x*.43f-SZ*.81f,-x*.43f-SZ*.81f],face,'J',.061f,TwoSunName,Surface.Bronze);
        }
        FuryReaction(c,m,1.05f,.067f);HcBurst(c,HcWorld(m),1.05f,3.6f,11);Quake(c,1.05f,.041f,.13f);Slivers(f,q+face*.3f,x,1.61f,13,TwoSunName,1.053f,.12f);Brief(f.Light("Name burned",q+face*.4f,2.87f,TwoSunName,Surface.Starburst,.87f),1.021f,.247f,.3f);
        TwoCoat(f,"two_namestone",p=>p.Name=="Name stone"?0:p.Name=="Cap gold"?1:p.Name=="Cap eye"?2:p.Name is "Gold sign" or "Name rope"?3:-1,(p,s,t)=>{s.SetShaderParameter("climb",-.3f+3.1f*Ease(t,.531f,.911f));s.SetShaderParameter("write",Ease(t,.971f,1.05f)*(1-Ease(t,1.231f,1.571f)));s.SetShaderParameter("dim",Ease(t,1.731f,2.213f));});
        TwoStrip(f);
        return .897f;
    }

    // ── Red Venom. Two jars from the tomb of a poisoner, one with a jackal's head and one with a hawk's. What was kept in them gets out.
    float TwoTwinJars(Casting c)
    {
        c.Beats(.877f,1.271f,2.213f,3.191f);
        var f=DrillFloor(c,3.191f);int m=c.Marks[0];int land=TwoStudy!.Miss?1:2;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;var home=HcChest(c,c.Who.Id);var mid=foot-x*.13f+flat*.17f;
        SocketLight(f,()=>home,.007f,.287f,TwoCarnelian);DenTrail(f,home,mid+SZ*.1f,SZ*1.9f,TwoCarnelian,.071f,.231f,.91f);
        TwoGround(f,"two_ground_dune",5,mid,2.31f,1.23f,x,.261f,3.077f,TwoCarnelian,TwoPaleGold,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.931f,1.331f)*(1-Ease(t,2.271f,2.671f))));
        float Up(float t,float lag)=>Ease(t,.361f+lag,.771f+lag)-Ease(t,2.413f+lag,2.891f+lag);
        foreach(int s in new[]{-1,1}){
            int side=s;float lag=s<0?0:.071f;var stand=mid+x*s*1.51f;var jar=f.Hub("Jar",default);jar.Animate=(p,t)=>{p.Node.Position=stand-SZ*(2.5f*(1-Up(t,lag)));p.Node.Basis=new Basis(face,.041f*MathF.Sin(t*37)*Ease(t,.831f,1.131f)*(1-Ease(t,1.171f,1.271f)))*new Basis(SZ,-side*.41f);};
            Vector3[] R(float r,float z)=>TwoRing(SZ*z,x,face,r,r,20);TwoSolid(f,jar,"Jar body",[R(.31f,-.05f),R(.37f,.07f),R(.47f,.51f),R(.57f,.91f),R(.49f,1.17f),R(.37f,1.27f),R(.41f,1.33f),R(.29f,1.31f),R(.27f,.91f)],TwoOldLinen,Surface.Masonry,true);
            foreach(float z in new[]{.21f,1.07f})TwoPart(f,jar,"Jar band",Enumerable.Range(0,25).Select(k=>{float r=z<.5f?.42f:.55f;return x*(r*MathF.Cos(k*.2618f))+face*(r*MathF.Sin(k*.2618f))+SZ*z;}).ToArray(),SZ,'J',.049f,TwoSunName,Surface.Bronze);
            // The head is the lid. It lifts by itself and watches.
            var lid=f.Hub("Jar head",default);lid.Animate=(p,t)=>{float lift=Ease(t,1.071f+lag,1.297f+lag)-Ease(t,2.131f,2.371f);p.Node.Position=stand+SZ*(1.31f+.73f*lift-2.5f*(1-Up(t,lag)))+x*side*(.31f*lift);p.Node.Basis=TwoAlong(((foot-stand) with{Z=0}).Normalized().Lerp(face,.43f),SZ)*new Basis(SY,.23f*lift);};
            Vector3[] H(float u,float w,float h,float z)=>TwoRing(SX*u+SZ*z,SY,SZ,w,h,12);
            TwoSolid(f,lid,"Jar skin",[TwoRing(SZ*.0f,SX,SY,.39f,.39f,14),TwoRing(SZ*.13f,SX,SY,.33f,.33f,14),TwoRing(SZ*.41f,SX,SY,.29f,.27f,14),TwoRing(SZ*.63f,SX,SY,.19f,.19f,14),TwoRing(SZ*.69f,SX,SY,.05f,.05f,14)],s<0?TwoNightMetal:TwoSandGold,Surface.Masonry,true);
            if(s<0){TwoSolid(f,lid,"Jar skin",[H(.09f,.19f,.17f,.43f),H(.37f,.13f,.11f,.39f),H(.67f,.071f,.06f,.35f),H(.73f,.03f,.03f,.35f)],TwoNightMetal,Surface.Masonry,true);foreach(int e in new[]{-1,1})TwoShard(f,lid,"Jar skin",SY*e*.13f+SZ*.55f,SY*e*.19f-SX*.03f+SZ*1.07f,.107f,5,TwoNightMetal,Surface.Masonry,.3f,0);}
            else{TwoPart(f,lid,"Jar beak",TwoSmooth(8,SX*.21f+SZ*.45f,SX*.43f+SZ*.45f,SX*.51f+SZ*.27f),SY,'F',.123f,TwoCarnelian,Surface.Masonry);TwoShard(f,lid,"Jar band",SZ*.63f-SX*.05f,SZ*1.01f-SX*.17f,.081f,4,TwoSunName,Surface.Bronze,.5f,.2f);}
            foreach(int e in new[]{-1,1})On(f.Ovoid("Jar eye",SX*.23f+SY*e*.17f+SZ*.51f,SX+SY*e,.1f,.13f,TwoCarnelian,Surface.Mint),lid);
            // Each jar held one venom, and each venom has a body: a red ribbon of beads with a barbed head.
            const int beads=15;bool good=s<0||land==2;var mouth=stand+SZ*1.41f;var exit=q-x*s*-.31f+SZ*.13f;
            Vector3 Road(float u){if(u<=0)return mouth-SZ*.3f;if(u<1){var a=mouth;var b=mouth+SZ*1.41f+x*side*.37f;var d=q+SZ*.97f+x*side*.91f+face*.41f;float v=1-u;return a*(v*v*v)+b*(3*v*v*u)+d*(3*v*u*u)+(q+face*.13f)*(u*u*u);}
                float w=u-1;float a2=side*(w*7.1f);return q+(-x*side*MathF.Sin(Math.Abs(a2))*.71f+face*MathF.Cos(a2)*.67f)*Math.Min(1,w*5)-SZ*(.47f*w)+face*.13f*(1-Math.Min(1,w*5));}
            for(int k=0;k<beads;k++){
                int n=k;float gap=.049f*k;float over=good?2.271f+.021f*k:1.671f+.017f*k;var link=f.Hub("Venom link",default);link.StartAt=1.171f+lag;SpUntil(link,over+.331f,0);float go=link.StartAt;
                link.Animate=(p,t)=>{t+=go;float run=1.02f*MathF.Pow(Math.Clamp((t-go)/(1.6f-go),0,1),1.7f)+(good?1.17f*Ease(t,1.6f,2.171f):0);float u=run-gap,v=Math.Max(0,t-over);p.Node.Position=Road(u)-SZ*(3.7f*v*v)+x*side*(.7f*v);p.Node.Basis=TwoAlong(Road(u+.02f)-Road(u-.02f),face);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(u,-.02f,.05f)*(1-Ease(v,.171f,.327f)));};
                float r=k==0?.19f:.151f*(1-.6f*k/beads);if(k==0){TwoShard(f,link,"Venom bead",-SX*.17f,SX*.47f,r,6,TwoCarnelian,Surface.Mint,.3f,0);foreach(int e in new[]{-1,1})TwoShard(f,link,"Venom barb",SY*e*.1f,SY*e*.31f-SX*.21f,.061f,4,TwoPaleGold,Surface.Mint,.3f,0);}
                else TwoShard(f,link,"Venom bead",-SX*.17f,SX*.19f,r,7,TwoCarnelian,Surface.Mint,.45f,0);
            }
        }
        FuryReaction(c,m,1.6f,.083f);HcBurst(c,HcWorld(m),1.6f,4.1f,15);Quake(c,1.6f,.061f,.17f);Slivers(f,q+face*.3f,x,1.97f,16,TwoCarnelian,1.607f,.14f);Brief(f.Light("Venoms meet",q+face*.4f,3.37f,TwoCarnelian,Surface.Starburst,.89f),1.571f,.263f,.3f);
        TwoCoat(f,"two_twinjars",p=>p.Name is "Jar body" or "Jar skin"?0:p.Name is "Jar band" or "Jar beak"?1:p.Name is "Jar eye" or "Venom barb"?2:p.Name=="Venom bead"?3:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.671f,1.171f)*(1-Ease(t,2.271f,2.671f)));s.SetShaderParameter("meet",Ease(t,1.571f,1.6f)*(1-Ease(t,1.671f,2.017f)));});
        TwoStrip(f);
        return 1.271f;
    }

    // ── Cold Venom. A sphinx that was carved from the cold of a desert night. It lays one paw on the heart and asks nothing.
    float TwoFrostSphinx(Casting c)
    {
        c.Beats(.947f,1.343f,2.291f,3.257f);
        var f=DrillFloor(c,3.257f);int m=c.Marks[0];bool held=!TwoStudy!.Miss,sick=!TwoStudy!.Off,awake=TwoStudy!.Awake;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;var home=HcChest(c,c.Who.Id);var stand=foot-x*2.23f-flat*.47f;var way=((foot-stand) with{Z=0}).Normalized();var side=SZ.Cross(way);
        SocketLight(f,()=>home,.007f,.287f,TwoFrostStone);DenTrail(f,home,stand+SZ*.1f,SZ*1.9f,TwoFrostStone,.071f,.231f,.91f);
        TwoGround(f,"two_ground_dune",6,stand+way*.51f,2.07f,1.37f,x,.263f,3.143f,TwoFrostStone,TwoPaleGold,9,(s,t)=>s.SetShaderParameter("run",Ease(t,.871f,1.371f)*(1-Ease(t,2.371f,2.771f))));
        float Up(float t)=>Ease(t,.377f,.927f)-Ease(t,2.471f,2.977f);var turn=TwoAlong(way,SZ);
        Vector3 At(float t)=>stand-SZ*(3.3f*(1-Up(t)));
        var body=f.Hub("Sphinx",default);body.Animate=(p,t)=>{p.Node.Position=At(t);p.Node.Basis=turn;};
        Vector3[] B(float u,float w,float h,float z)=>TwoRing(SX*u+SZ*z,SY,SZ,w,h,16);
        TwoSolid(f,body,"Sphinx stone",[B(-1.21f,.31f,.31f,.43f),B(-.91f,.57f,.53f,.57f),B(-.31f,.49f,.47f,.63f),B(.27f,.51f,.61f,.81f),B(.61f,.37f,.47f,.89f),B(.71f,.17f,.23f,.93f)],TwoFrostStone,Surface.Masonry,true);
        var head=f.Hub("Sphinx head",default);head.Animate=(p,t)=>{p.Node.Position=At(t)+turn*(SX*.59f+SZ*1.51f);p.Node.Basis=turn*new Basis(SZ,(.71f+.31f*(1-Ease(t,1.031f,1.297f)))*(face.Dot(side)>0?1:-1))*new Basis(SY,.19f*(Ease(t,1.343f,1.6f)-Ease(t,1.971f,2.271f)));};
        TwoSolid(f,head,"Sphinx stone",[TwoRing(-SZ*.31f,SX,SY,.21f,.23f,14),TwoRing(-SZ*.05f+SX*.07f,SX,SY,.25f,.25f,14),TwoRing(SZ*.23f+SX*.09f,SX,SY,.33f,.31f,14),TwoRing(SZ*.51f+SX*.03f,SX,SY,.31f,.29f,14),TwoRing(SZ*.67f,SX,SY,.13f,.13f,14)],TwoFrostStone,Surface.Masonry,true);
        // The headcloth is one striped shape behind the face that widens to the shoulders.
        TwoSolid(f,head,"Sphinx cloth",[TwoRing(-SX*.13f-SZ*.51f,SX,SY,.13f,.49f,18),TwoRing(-SX*.13f-SZ*.17f,SX,SY,.23f,.59f,18),TwoRing(-SX*.11f+SZ*.17f,SX,SY,.31f,.53f,18),TwoRing(-SX*.07f+SZ*.51f,SX,SY,.35f,.41f,18),TwoRing(-SX*.03f+SZ*.71f,SX,SY,.27f,.27f,18),TwoRing(-SX*.03f+SZ*.77f,SX,SY,.07f,.07f,18)],TwoFrostStone,Surface.Masonry,true);
        foreach(int s in new[]{-1,1})TwoShard(f,head,"Sphinx eye",SX*.39f+SY*s*.05f+SZ*.27f,SX*.35f+SY*s*.27f+SZ*.31f,.081f,6,TwoPaleGold,Surface.Mint,.5f,0);
        TwoShard(f,head,"Sphinx stone",SX*.37f+SZ*.25f,SX*.49f+SZ*.09f,.071f,4,TwoFrostStone,Surface.Masonry,.7f,0);
        foreach(int s in new[]{-1,1}){On(f.Ovoid("Sphinx stone",-SX*.83f+SY*s*.43f+SZ*.43f,SX+SZ*.4f,.71f,1.03f,TwoFrostStone,Surface.Masonry),body);TwoPart(f,body,"Sphinx stone",TwoSmooth(8,-SX*.91f+SY*s*.57f+SZ*.13f,-SX*.47f+SY*s*.63f+SZ*.09f,-SX*.13f+SY*s*.61f+SZ*.09f),SZ,'J',.131f,TwoFrostStone,Surface.Masonry);}
        TwoPart(f,body,"Sphinx stone",TwoSmooth(14,-SX*1.31f+SZ*.51f,-SX*1.71f+SZ*.71f,-SX*1.61f+SZ*1.27f,-SX*1.31f+SZ*1.47f),SY,'J',.071f,TwoFrostStone,Surface.Masonry);TwoShard(f,body,"Sphinx cloth",-SX*1.35f+SZ*1.45f,-SX*1.13f+SZ*1.63f,.117f,6,TwoSunName,Surface.Bronze,.4f,0);
        TwoPart(f,head,"Sphinx cloth",TwoSmooth(8,SX*.31f+SZ*.61f,SX*.49f+SZ*.77f,SX*.41f+SZ*1.01f,SX*.53f+SZ*1.07f),SY,'F',.079f,TwoSunName,Surface.Bronze);TwoShard(f,head,"Sphinx cloth",SX*.3f-SZ*.13f,SX*.33f-SZ*.59f,.087f,5,TwoSunName,Surface.Bronze,.5f,0);
        foreach(int s in new[]{-1,1}){
            bool strikes=s*side.Dot(face)>0;var hip=SX*.31f+SY*s*.43f+SZ*.67f;var rest=SX*1.27f+SY*s*.43f+SZ*.17f;var leg=f.Hub("Sphinx leg",default);
            var reach=turn.Inverse()*(q+face*.23f-way*.21f-stand);
            Vector3 Paw(float t){if(!strikes)return rest;float lift=Ease(t,1.031f,1.327f),press=Ease(t,1.397f,1.6f),back=Ease(t,2.013f,2.351f);return rest.Lerp(rest+SX*.21f+SZ*1.97f,lift).Lerp(reach,press).Lerp(rest,back);}
            leg.Animate=(p,t)=>{var d=Paw(t)-hip;p.Node.Position=At(t)+turn*hip;p.Node.Basis=turn*TwoAlong(d,SZ+SX*.01f)*Basis.FromScale(new Vector3(d.Length(),1,1));};
            TwoSolid(f,leg,"Sphinx stone",[TwoRing(-SX*.05f,SY,SZ,.23f,.29f,12),TwoRing(SX*.31f,SY,SZ,.21f,.23f,12),TwoRing(SX*.71f,SY,SZ,.17f,.17f,12),TwoRing(SX*1.0f,SY,SZ,.17f,.15f,12)],TwoFrostStone,Surface.Masonry,true);
            var paw=f.Hub("Sphinx paw",default);paw.Animate=(p,t)=>{var d=Paw(t)-hip;float down=strikes?Ease(t,1.031f,1.327f)*(1-Ease(t,2.013f,2.351f)):0;p.Node.Position=At(t)+turn*Paw(t);p.Node.Basis=turn*TwoAlong(SX.Lerp(d.Normalized(),down*.7f),SZ);};
            TwoSolid(f,paw,"Sphinx stone",[TwoRing(-SX*.17f,SY,SZ,.19f,.15f,12),TwoRing(SX*.05f,SY,SZ,.27f,.17f,12),TwoRing(SX*.27f,SY,SZ,.25f,.13f,12),TwoRing(SX*.37f,SY,SZ,.13f,.07f,12)],TwoFrostStone,Surface.Masonry,true);for(int k=0;k<4;k++)TwoShard(f,paw,"Sphinx claw",SX*.27f+SY*(k-1.5f)*.12f-SZ*.03f,SX*.53f+SY*(k-1.5f)*.14f-SZ*.11f,.049f,5,TwoPaleGold,Surface.Mint,.2f,0);
        }
        FuryReaction(c,m,1.6f,.083f);HcBurst(c,HcWorld(m),1.6f,4.1f,13);Quake(c,1.6f,.063f,.17f);Slivers(f,q+face*.3f,x,1.83f,15,TwoFrostStone,1.607f,.14f);Brief(f.Light("Paw falls",q+face*.4f,3.27f,TwoFrostStone,Surface.Starburst,.89f),1.571f,.263f,.3f);
        if(held){
            for(int k=0;k<9;k++){int n=k;float a=k*.6981f;var o=x*MathF.Cos(a)+SZ*MathF.Sin(a);var spike=f.Hub("Cold seat",default);spike.StartAt=1.613f+.013f*k;SpUntil(spike,2.813f+.011f*k,0);float at=spike.StartAt;spike.Animate=(p,t)=>{t+=at;float g=Ease(t,at,at+.171f),v=Ease(t,2.531f,2.803f);p.Node.Position=q+face*.37f+o*(.13f+.05f*g)-SZ*(1.7f*v*v)+o*(.4f*v);p.Node.Basis=TwoAlong(o+face*.31f,face)*new Basis(SX,v*6);p.Node.Scale=Vector3.One*Math.Max(.03f,g*(1-.8f*v));};TwoShard(f,spike,"Cold lid",-SX*.09f,SX*(.41f+.13f*(k%2)),.143f,6,TwoFrostStone,Surface.Mint,.35f);}
        }
        TwoCoat(f,"two_frostsphinx",p=>p.Name=="Sphinx stone"?0:p.Name=="Sphinx cloth"?1:p.Name is "Sphinx eye" or "Sphinx claw"?2:p.Name=="Cold lid"?3:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.771f,1.297f)*(1-Ease(t,2.371f,2.771f)));s.SetShaderParameter("press",Ease(t,1.571f,1.6f)*(1-Ease(t,1.713f,2.113f)));});
        TwoStrip(f);
        return 1.343f;
    }

    // ── Sand Needles. The astrolabe that the caravans were lost by. Its star pointers are needles and they leave when the sky is right.
    float TwoStarNeedles(Casting c)
    {
        c.Beats(.899f,1.393f,2.271f,3.197f);
        var f=DrillFloor(c,3.197f);int proof=TwoStudy!.Miss?TwoStudy!.Pick:int.MinValue;var face=HcCam(c);var x=SZ.Cross(face);var home=HcChest(c,c.Who.Id)+SZ*.21f;var mid=c.Marks.Select(i=>HcChest(c,i)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;var hang=home.Lerp(mid,.37f)+SZ*1.31f;var aim=(mid-hang).Normalized();
        SocketLight(f,()=>home,.007f,.371f,TwoStarBrass);
        Vector3 At(float t){float u=Ease(t,.171f,.671f),v=Ease(t,2.271f,2.777f);return home.Lerp(hang,u-v)+SZ*(.41f*Crest(u))-aim*(.23f*Ease(t,1.231f,1.393f)-.43f*Ease(t,1.393f,1.471f)+.2f*Ease(t,1.571f,1.931f));}
        float Size(float t)=>Math.Max(.03f,Ease(t,.171f,.697f)*(1-Ease(t,2.297f,2.771f)));
        var lie=TwoAlong(face*.83f+aim*.37f+SZ*.31f,SZ);
        Piece Ring(string name,Func<float,float> spin){var h=f.Hub(name,default);h.StartAt=.171f;SpUntil(h,2.777f,0);h.Animate=(p,t)=>{t+=.171f;p.Node.Position=At(t);p.Node.Basis=lie*new Basis(SX,spin(t));p.Node.Scale=Vector3.One*Size(t);};return h;}
        var mater=Ring("Mater",t=>.21f*t);var rete=Ring("Rete",t=>-5.3f*Ease(t,.571f,1.371f)-.9f*Ease(t,1.671f,2.571f));var rule=Ring("Rule",t=>7.9f*Ease(t,.671f,1.343f));
        Vector3[] C(float r,int n,float off=0,Vector3 at=default)=>Enumerable.Range(0,n+1).Select(k=>at+SY*(r*MathF.Cos(k*Mathf.Tau/n))+SZ*(r*MathF.Sin(k*Mathf.Tau/n))+SX*off).ToArray();
        TwoPart(f,mater,"Star brass",C(1.27f,40),SX,'J',.117f,TwoStillBrass,Surface.Bronze);TwoPart(f,mater,"Star brass",C(1.07f,40,-.03f),SX,'J',.041f,TwoStillBrass,Surface.Bronze);
        TwoSolid(f,mater,"Star sky",[TwoRing(-SX*.09f,SY,SZ,1.17f,1.17f,40),TwoRing(-SX*.03f,SY,SZ,1.17f,1.17f,40)],TwoNightMetal,Surface.Mint);
        for(int k=0;k<24;k++){float a=k*.2618f;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);TwoShard(f,mater,"Star tooth",o*1.31f,o*(k%6==0?1.61f:1.43f),k%6==0?.071f:.037f,4,TwoStillBrass,Surface.Bronze,.4f,0);}
        TwoPart(f,rete,"Star brass",C(.71f,30,.11f,SY*.23f),SX,'V',.071f,TwoStillBrass,Surface.Bronze);TwoPart(f,rete,"Star brass",C(.97f,36,.11f),SX,'V',.049f,TwoStillBrass,Surface.Bronze);foreach(float a in new[]{.4f,2.5f,4.6f}){var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);TwoPart(f,rete,"Star brass",TwoSmooth(8,SX*.11f,o*.4f+SX.Cross(o)*.17f+SX*.11f,o*.97f+SX*.11f),SX,'J',.041f,TwoStillBrass,Surface.Bronze);}
        TwoCut(f,rule,"Star rule",[-SY*1.13f,-SY*.31f-SZ*.07f,SY*.31f-SZ*.07f,SY*1.13f,SY*.31f+SZ*.07f,-SY*.31f+SZ*.07f],SX*.071f,TwoStarBrass,Surface.Bronze,.02f);On(f.Ovoid("Star eye",SX*.17f,SX,.27f,.19f,TwoStarBrass,Surface.Mint),rule);
        int total=c.Marks.Length*6;
        for(int k=0;k<total;k++){
            int n=k,m=c.Marks[k%c.Marks.Length];bool stuck=m!=proof;float a=k*Mathf.Tau/total;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);float go=1.393f+.006f*k,hit=1.6f+.009f*(k/c.Marks.Length),over=stuck?2.313f+.021f*k:1.647f+.011f*k;var q=HcChest(c,m);float b=k*2.399f;var stick=q+(x*MathF.Cos(b)+SZ*MathF.Sin(b))*(.17f+.03f*(k%5))+face*.13f;
            var needle=f.Hub("Needle seat",default);needle.StartAt=.691f+.019f*k;SpUntil(needle,over+.317f,0);float at=needle.StartAt;
            Basis Dial(float t)=>lie*new Basis(SX,-5.3f*Ease(t,.571f,1.371f));Vector3 Rest(float t)=>At(t)+Dial(t)*(o*.93f+SX*.21f)*Size(t);
            needle.Animate=(p,t)=>{t+=at;float u=Math.Clamp((t-go)/(hit-go),0,1),v=Math.Max(0,t-over);u=u*u*(1.4f-.4f*u);var from=Rest(Math.Min(t,go));p.Node.Position=from.Lerp(stick,u)-SZ*(5.1f*v*v)+(stick-q)*(1.9f*v);float point=Ease(t,1.171f,1.371f);var along=(Dial(Math.Min(t,go))*o).Lerp((stick-from).Normalized(),point);p.Node.Basis=TwoAlong(along,face)*new Basis(SX,u*9+v*8);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,at,at+.131f)*(1-Ease(v,.171f,.313f)));};
            TwoShard(f,needle,"Quartz needle",-SX*.31f,SX*.61f,.079f,6,TwoStarBrass,Surface.Mint,.31f,0);On(f.Ovoid("Needle star",-SX*.31f,SX,.15f,.17f,TwoPaleGold,Surface.Mint),needle);
        }
        foreach(int m in c.Marks){
            bool stuck=m!=proof;var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;FuryReaction(c,m,1.6f,.071f);HcBurst(c,HcWorld(m),1.6f,3.9f,12);Slivers(f,q+face*.3f,x,1.71f,13,TwoStarBrass,1.607f,.13f);Brief(f.Light("Needles land",q+face*.4f,2.87f,TwoStarBrass,Surface.Starburst,.87f),1.571f,.253f,.3f);
            if(stuck&&m==TwoStudy!.Pick){
                // A ring of the instrument closes round the chosen foe and its pointer hardly moves.
                var clock_=f.Hub("Slow ring",default);clock_.StartAt=1.671f;SpUntil(clock_,2.757f,0);clock_.Animate=(p,t)=>{t+=1.671f;float g=Ease(t,1.671f,1.897f),v=Ease(t,2.471f,2.747f);p.Node.Position=foot+SZ*(2.31f-1.61f*g+1.9f*v*v);p.Node.Basis=new Basis(SY,-Mathf.Pi*.5f)*new Basis(SX,.6f*t);p.Node.Scale=Vector3.One*Math.Max(.03f,g*(1-.93f*v))*.77f;};
                TwoPart(f,clock_,"Star brass",C(1.0f,32),SX,'J',.079f,TwoStillBrass,Surface.Bronze);for(int k=0;k<12;k++){float a=k*.5236f;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);TwoShard(f,clock_,"Star tooth",o*1.03f,o*1.23f,.041f,4,TwoStillBrass,Surface.Bronze,.4f,0);}
            }
        }
        Quake(c,1.6f,.053f,.17f);
        TwoCoat(f,"two_starneedles",p=>p.Name is "Star brass" or "Star tooth"?0:p.Name=="Star sky"?1:p.Name is "Star rule" or "Star eye" or "Needle star"?2:p.Name=="Quartz needle"?3:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.571f,1.171f)*(1-Ease(t,2.171f,2.571f)));s.SetShaderParameter("align",Ease(t,1.313f,1.393f)*(1-Ease(t,1.513f,1.913f)));});
        TwoStrip(f);
        return 1.393f;
    }

    // ── Pale Stinger. The white serpent from a king's brow. When a foe washes off its venom, she spits light in the eyes that saw to it.
    float TwoWhiteUraeus(Casting c)
    {
        c.Beats(.991f,1.397f,2.217f,3.173f);
        var f=DrillFloor(c,3.173f);int foe=TwoStudy!.Foes[0],own=c.Who.Id;bool held=!TwoStudy!.Miss;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,foe);var eyes=HcCrown(c,foe)-SZ*.37f+face*.21f;var home=HcFoot(c,own);home.Z=0;var way=((q-home) with{Z=0}).Normalized();var stand=home+way*.91f-flat*.71f;
        // First the reason: the poison on the foe is washed away.
        for(int k=0;k<9;k++){float a=k*.6981f,go=.231f+.023f*k;int n=k;var drop=f.Hub("Cleansing",default);drop.StartAt=go;SpUntil(drop,go+.371f,0);var o=x*MathF.Cos(a)+face*MathF.Sin(a);drop.Animate=(p,t)=>{p.Node.Position=q+o*(.57f+.2f*t)+SZ*(-.71f+4.1f*t);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,0,.09f)*(1-Ease(t,.231f,.365f)));p.Node.Basis=new Basis(SZ,t*6+n);};TwoShard(f,drop,"Wash drop",-SZ*.13f,SZ*.25f,.107f,8,TwoFoam,Surface.Mint,.3f,0);}
        Brief(f.Light("Washed clean",q+face*.3f,2.31f,TwoFoam,Surface.Corona,.77f),.391f,.311f,.4f);
        SocketLight(f,()=>HcChest(c,own),.431f,.697f,TwoPaleGold);
        TwoGround(f,"two_ground_dune",7,stand,1.47f,1.13f,x,.471f,3.057f,TwoPaleGold,TwoSunName,8,(s,t)=>s.SetShaderParameter("run",Ease(t,.871f,1.331f)*(1-Ease(t,2.071f,2.471f))));
        const int links=17;var head0=stand+SZ*2.27f+way*.41f;
        Vector3 Spine(float u,float t){
            float up=Ease(t,.571f,1.031f)-Ease(t,2.271f,2.837f);float sway=.17f*MathF.Sin(t*4.1f)*(1-Ease(t,1.231f,1.397f));float back=.51f*Ease(t,1.171f,1.397f)-1.13f*Ease(t,1.417f,1.531f)+.62f*Ease(t,1.671f,2.071f);
            float a=u*7.1f;var coil=stand+(x*MathF.Cos(a)+flat*MathF.Sin(a))*(.61f*(1-Ease(u,.31f,.61f)))+SZ*(.11f+.17f*u);var rise=stand-way*.37f*MathF.Sin(u*3.1f)+SZ*(-1.1f+3.31f*u)+way*(.61f*Ease(u,.71f,1)-back*Ease(u,.3f,1))+x*(sway*u);
            return coil.Lerp(rise,Ease(u,.27f,.6f))-SZ*(3.5f*(1-up));
        }
        for(int k=0;k<links;k++){
            float u=k/(links-1f);int n=k;var link=f.Hub($"Uraeus {k}",default);link.Animate=(p,t)=>{p.Node.Position=Spine(u,t);p.Node.Basis=TwoAlong(Spine(Math.Min(1.03f,u+.04f),t)-Spine(u-.04f,t),k_up(t));Vector3 k_up(float _)=>-way+SZ*.01f;};
            float r=.13f+.13f*MathF.Sin(MathF.PI*Math.Min(1,u*1.3f+.1f));if(k==links-1)continue;
            Vector3[] R(float o,float g)=>TwoRing(SX*o,SY,SZ,g,g*.9f,12);TwoSolid(f,link,"Uraeus skin",[R(-.17f,r*.8f),R(0,r),R(.17f,r*.8f)],TwoPaleGold,Surface.Masonry,true);
        }
        Basis Face(float t)=>TwoAlong((eyes-Spine(1,t)).Normalized().Lerp(way,.3f),SZ);
        var head=f.Hub("Uraeus head",default);head.Animate=(p,t)=>{p.Node.Position=Spine(1,t);p.Node.Basis=Face(t);};
        Vector3[] H(float o,float w,float h,float z)=>TwoRing(SX*o+SZ*z,SY,SZ,w,h,12);TwoSolid(f,head,"Uraeus skin",[H(-.23f,.15f,.15f,-.03f),H(.0f,.25f,.17f,.03f),H(.23f,.21f,.13f,.03f),H(.43f,.11f,.08f,0),H(.49f,.04f,.03f,0)],TwoPaleGold,Surface.Masonry,true);
        foreach(int s in new[]{-1,1}){On(f.Ovoid("Uraeus eye",SX*.17f+SY*s*.19f+SZ*.09f,SX+SY*s,.11f,.15f,TwoCarnelian,Surface.Mint),head);TwoShard(f,head,"Uraeus fang",SX*.37f+SY*s*.07f-SZ*.05f,SX*.41f+SY*s*.06f-SZ*.27f,.037f,5,TwoFoam,Surface.Ivory,.2f,0);}
        On(f.Ovoid("Uraeus sun",SZ*.51f-SX*.05f,SX,.47f,.17f,TwoSunName,Surface.Mint),head);foreach(int s in new[]{-1,1})TwoPart(f,head,"Uraeus gold",TwoSmooth(8,SY*s*.09f+SZ*.17f,SY*s*.33f+SZ*.41f,SY*s*.27f+SZ*.81f),SX,'F',.057f,TwoSunName,Surface.Bronze);
        // The hood is a fan of ribs with an eye drawn on each side of it.
        var hood=f.Hub("Uraeus hood",default);hood.Animate=(p,t)=>{float open=.19f+.81f*Ease(t,1.031f,1.297f)-.71f*Ease(t,2.071f,2.313f);p.Node.Position=Spine(.89f,t);p.Node.Basis=TwoAlong((way*.41f+flat).Normalized(),SZ)*Basis.FromScale(new Vector3(1,open,1));};
        TwoCut(f,hood,"Uraeus hood",[SZ*.47f-SY*.13f,SZ*.31f-SY*.51f,-SZ*.07f-SY*.79f,-SZ*.53f-SY*.67f,-SZ*.97f-SY*.33f,-SZ*1.27f-SY*.11f,-SZ*1.27f+SY*.11f,-SZ*.97f+SY*.33f,-SZ*.53f+SY*.67f,-SZ*.07f+SY*.79f,SZ*.31f+SY*.51f,SZ*.47f+SY*.13f],SX*.117f,TwoPaleGold,Surface.Masonry,.05f);
        // One bolt of pale fire, drawn out by its own speed.
        Vector3 Mouth()=>Spine(1,1.431f)+Face(1.431f)*(SX*.51f);for(int k=0;k<9;k++){float go=1.431f+.007f*k;int n=k;var spit=f.Hub("Pale spit",default);spit.StartAt=go;SpUntil(spit,1.611f+.009f*k,0);var a0=Mouth();spit.Animate=(p,t)=>{t+=go;float u=Math.Clamp((t-go)/(1.6f+.009f*n-go),0,1);p.Node.Position=a0.Lerp(eyes,u)+SZ*(.41f*Crest(u));p.Node.Basis=TwoAlong(eyes-a0+SZ*(1.3f*(.5f-u)),face);p.Node.Scale=Vector3.One*(1-.07f*n);};TwoShard(f,spit,"Pale fire",-SX*.41f,SX*.31f,.167f,8,TwoPaleGold,Surface.Mint,.7f,0);}
        FuryReaction(c,foe,1.6f,.069f);HcBurst(c,HcWorld(foe,.9f),1.6f,3.7f,12);Quake(c,1.6f,.043f,.15f);Slivers(f,eyes,x,1.61f,14,TwoPaleGold,1.607f,.13f);Brief(f.Light("Eyes filled",eyes+face*.3f,2.97f,TwoPaleGold,Surface.Starburst,.91f),1.571f,.271f,.3f);
        if(held){
            var band=f.Hub("Blind seat",default);band.StartAt=1.631f;SpUntil(band,2.717f,0);band.Animate=(p,t)=>{t+=1.631f;float g=Ease(t,1.631f,1.813f),v=Ease(t,2.431f,2.707f);p.Node.Position=eyes-face*.21f+SZ*(.05f-1.9f*v*v);p.Node.Basis=new Basis(SZ,3.1f*(1-g)+.4f*t)*new Basis(SX,v*1.7f);p.Node.Scale=Vector3.One*Math.Max(.03f,g*(1-.7f*v));};
            TwoPart(f,band,"Blind linen",Enumerable.Range(0,29).Select(k=>SX*(.33f*MathF.Cos(k*.2244f))+SY*(.33f*MathF.Sin(k*.2244f))+SZ*(.03f*MathF.Sin(k*.7f))).ToArray(),SZ,'V',.121f,TwoPaleGold,Surface.Bark);foreach(int s in new[]{0,1})TwoPart(f,band,"Blind linen",TwoSmooth(8,-SX*.33f,-SX*.53f+SY*(.1f-.2f*s)-SZ*.1f,-SX*.61f+SY*(.2f-.4f*s)-SZ*.47f),SY,'F',.067f,TwoPaleGold,Surface.Bark);
        }
        TwoCoat(f,"two_uraeus",p=>p.Name=="Uraeus skin"?0:p.Name=="Uraeus hood"?1:p.Name is "Uraeus eye" or "Uraeus sun" or "Uraeus gold"?2:p.Name is "Pale fire" or "Wash drop"?3:p.Name=="Blind linen"?4:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.871f,1.297f)*(1-Ease(t,2.217f,2.613f)));s.SetShaderParameter("spit",Ease(t,1.397f,1.471f)*(1-Ease(t,1.671f,2.013f)));});
        TwoStrip(f);
        return 1.397f;
    }

    // ── Black Venom. A pyramid that points the wrong way. Each poison in the foe lights one course of it, and then it comes down.
    float TwoFallenPyramid(Casting c)
    {
        c.Beats(.891f,1.413f,2.293f,3.277f);
        var f=DrillFloor(c,3.277f);int m=c.Marks[0];int count=TwoStudy!.Off?0:TwoStudy!.Solo?1:3;var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;var home=HcChest(c,c.Who.Id);
        SocketLight(f,()=>home,.007f,.287f,TwoIchor);DenTrail(f,home,foot+SZ*.1f,SZ*1.9f,TwoIchor,.071f,.231f,.91f);
        TwoGround(f,"two_ground_dune",8,foot,2.11f,1.49f,x,.263f,3.161f,TwoIchor,TwoVitriol,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.671f,1.271f)*(1-Ease(t,2.371f,2.771f))));
        // It is built upward out of the well as drops that rise, course by course, point first.
        Vector3 At(float t){float fall=Math.Clamp((t-1.413f)/.187f,0,1);fall*=fall;return foot+SZ*(2.67f+.09f*Ease(t,1.171f,1.413f)+.03f*MathF.Sin(t*5)-(2.67f-.97f)*fall-1.31f*Ease(t,1.671f,2.071f)*.21f-3.7f*Ease(t,2.213f,2.843f));}
        float Turn(float t)=>.61f+.37f*t+.31f*Ease(t,1.413f,1.6f);
        const int courses=3;
        for(int k=0;k<courses;k++){
            int n=k;float low=.0f+.57f*k,rise=.47f+.117f*k;var course=f.Hub($"Course {k}",default);course.Animate=(p,t)=>{float g=Ease(t,rise,rise+.271f);p.Node.Position=At(t)*g+(foot+SZ*(-.71f-.3f*n))*(1-g)+SZ*(low*g+.05f*Crest((t-1.6f)/.2f)*n);p.Node.Basis=new Basis(SZ,Turn(t)+(1-g)*2.7f+.13f*(n-1)*(Ease(t,1.6f,1.771f)-Ease(t,1.931f,2.171f)));p.Node.Scale=Vector3.One*Math.Max(.03f,g);};
            float R(float z)=>.03f+.71f*z;Vector3[] S(float r,float z)=>TwoRing(SZ*z,SX,SY,r*1.414f,r*1.414f,4,.7854f);
            if(k==0)TwoSolid(f,course,"Black course",[S(.02f,0),S(R(.27f),.27f),S(R(.53f),.53f)],TwoIchor,Surface.Mint);else TwoSolid(f,course,"Black course",[S(R(low),0),S(R(low+.27f),.27f),S(R(low+.53f),.53f)],TwoIchor,Surface.Mint);
            for(int j=0;j<4;j++){float a=j*1.5708f+.7854f;var o=SX*MathF.Cos(a)+SY*MathF.Sin(a);TwoPart(f,course,"Course edge",[o*(R(low)*1.43f)+SZ*.01f,o*(R(low+.53f)*1.43f)+SZ*.53f],SZ,'J',.029f,TwoSunName,Surface.Bronze);}
        }
        var eye=f.Hub("Pyramid eye",default);eye.Animate=(p,t)=>{p.Node.Position=At(t)+SZ*(1.73f+.17f*MathF.Sin(t*3))-SZ*(3*(1-Ease(t,.831f,1.071f)));p.Node.Basis=new Basis(SZ,-t*2);p.Node.Scale=Vector3.One*Math.Max(.03f,Ease(t,.831f,1.071f)*(1-Ease(t,2.213f,2.471f)));};
        TwoShard(f,eye,"Black sun",-SZ*.17f,SZ*.21f,.27f,4,TwoSunName,Surface.Mint,.5f,0);
        for(int k=0;k<9;k++){float a=k*2.399f,go=.531f+.103f*k;int n=k;var drop=f.Hub("Rising ichor",default);drop.StartAt=go;SpUntil(drop,go+.611f,0);var o=x*MathF.Cos(a)*1.21f+face*MathF.Sin(a)*.81f;drop.Animate=(p,t)=>{p.Node.Position=foot+o*(1-.7f*Ease(t,.2f,.6f))+SZ*(-.2f+1.1f*t+4.3f*t*t);p.Node.Basis=new Basis(SZ,t*4+n);p.Node.Scale=new Vector3(1,1,1+t)*Math.Max(.03f,Ease(t,0,.13f)*(1-Ease(t,.451f,.605f)));};TwoShard(f,drop,"Ichor",-SZ*.21f,SZ*.27f,.131f,8,TwoIchor,Surface.Mint,.6f,0);}
        if(count>0){
            // Each poison leaves the foe by itself and goes to its own course.
            for(int k=0;k<count;k++){int n=k;float go=1.031f+.097f*k;var drop=f.Hub("Given poison",default);drop.StartAt=go;SpUntil(drop,go+.271f,0);var a0=q+face*.43f+x*((k-1)*.31f);drop.Animate=(p,t)=>{float u=Ease(t,.03f,.267f);p.Node.Position=a0.Lerp(At(t+go)+SZ*(.27f+.57f*n)+face*(.3f+.2f*n),u)+x*(.41f*(n-1)*Crest(u));p.Node.Basis=new Basis(face,t*8);p.Node.Scale=Vector3.One*Math.Max(.05f,Ease(t,0,.05f)*(1-.4f*u));};TwoShard(f,drop,"Given venom",-SZ*.21f,SZ*.31f,.191f,8,TwoVitriol,Surface.Mint,.4f,0);}
        }
        FuryReaction(c,m,1.6f,.067f+.017f*count);HcBurst(c,HcWorld(m),1.6f,3.3f+.5f*count,11+3*count);Quake(c,1.6f,.051f+.014f*count,.19f);Slivers(f,q+face*.3f,x,1.57f+.21f*count,12+2*count,count>0?TwoVitriol:TwoIchor,1.607f,.14f);Brief(f.Light("Point lands",q+face*.4f,2.71f+.37f*count,TwoIchor,Surface.Starburst,.89f),1.571f,.271f,.3f);
        for(int k=0;k<count;k++)Brief(f.Light("Course spends",q+face*.2f,2.7f+1.1f*k,TwoVitriol,Surface.Corona,.67f),1.613f+.091f*k,.271f,.3f);
        TwoCoat(f,"two_fallenpyramid",p=>p.Name=="Black course"?0:p.Name is "Course edge" or "Black sun"?1:p.Name=="Ichor"?2:p.Name=="Given venom"?3:-1,(p,s,t)=>{
            int no=p.Parent!.Name.StartsWith("Course ")&&int.TryParse(p.Parent.Name["Course ".Length..],out int h)?h:0;s.SetShaderParameter("fed",no<count?Ease(t,1.257f+.097f*no,1.331f+.097f*no)*(1-Ease(t,1.613f+.091f*no,1.913f+.091f*no)):0);s.SetShaderParameter("wake",Ease(t,.571f,1.071f)*(1-Ease(t,2.213f,2.613f)));s.SetShaderParameter("land",Ease(t,1.571f,1.6f)*(1-Ease(t,1.671f,2.013f)));
        });
        TwoStrip(f);
        return 1.413f;
    }
}
