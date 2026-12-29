using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Stone Gargoyle. It sat on a cathedral until the building left. What it calls are pieces of that building, and every
// piece still has the light, the weather or the hour in it that it had up there.
public partial class Valley
{
    static readonly Color TwoKeyAmber=new("ffab4a"),TwoPaneRose=new("ff6fae"),TwoOldCopper=new("c8733f"),TwoCopperRain=new("58dba6"),TwoNightMetal=new("6e52e0"),TwoNaveGold=new("ffc861"),TwoCisternBlue=new("63bfff"),TwoGaleGreen=new("86efb4"),TwoDawnTile=new("ffd6a2"),TwoCoreViolet=new("b266ff"),TwoLeadGrey=new("6a7189");

    // ── Fang. A wheel of wedge stones with a tooth on each. The joints are lit from inside and the wheel bites inward.
    float TwoKeystoneBite(Casting c)
    {
        c.Beats(.437f,.571f,1.047f,2.137f);
        var f=DrillFloor(c,2.137f);int m=c.Marks[0],own=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;
        SocketLight(f,TwoPalm(c),.283f,.511f,TwoKeyAmber);
        TwoGround(f,"two_ground_spire",0,foot,2.07f,1.13f,x,.231f,2.053f,TwoKeyAmber,TwoFoam,7);
        const int teeth=10;
        for(int k=0;k<teeth;k++){
            float a=k*Mathf.Tau/teeth+.157f;int n=k;var stone=f.Hub("Wedge seat",default);
            Vector3 Out(float t)=>x*MathF.Cos(a+Turn(t))+SZ*MathF.Sin(a+Turn(t));
            float Turn(float t)=>1.31f*Ease(t,.331f,.751f)+.21f*Ease(t,1.031f,1.571f);
            stone.Animate=(p,t)=>{
                float up=Ease(t,.257f,.541f),down=Ease(t,1.483f,1.857f),shut=Ease(t,.697f,.78f)*(1-Ease(t,1.013f+.007f*n,1.271f+.007f*n));var w=Out(t);
                float r=1.77f-.83f*shut+.13f*Crest((t-.61f)/.17f);
                p.Node.Position=q+face*.13f+w*r-SZ*(3.71f*(1-up)+3.87f*down);p.Node.Basis=new Basis(face,-(a+Turn(t))*0+(x.Cross(SZ).Dot(face)>0?1:-1)*(a+Turn(t)));
            };
            // Built along x and turned into place, so the joints always point at the foe.
            Vector3[] Slice(float r,float half,float deep)=>[x*r+SZ*half-face*deep,x*r+SZ*half+face*deep,x*r-SZ*half+face*deep,x*r-SZ*half-face*deep];
            TwoSolid(f,stone,"Wedge",[Slice(.0f,.25f,.25f),Slice(.09f,.31f,.33f),Slice(.47f,.43f,.37f),Slice(.61f,.45f,.31f)],TwoLeadGrey,Surface.Masonry);
            TwoCut(f,stone,"Wedge light",[x*.17f+SZ*.13f,x*.43f+SZ*.19f,x*.43f-SZ*.19f,x*.17f-SZ*.13f],face*.81f,TwoKeyAmber,Surface.Mint,.05f);
            TwoShard(f,stone,"Wedge tooth",x*.07f,-x*(k%2==0?.61f:.47f),.171f,6,TwoCream,Surface.Ivory,.31f,.17f);
        }
        FuryReaction(c,m,.78f,.057f);HcBurst(c,HcWorld(m),.78f,3.3f,11);Quake(c,.78f,.031f,.11f);
        Brief(f.Light("Teeth meet",q+face*.5f,2.93f,TwoKeyAmber,Surface.Starburst,.87f),.751f,.241f,.3f);Slivers(f,q+face*.3f,x,1.81f,13,TwoKeyAmber,.787f,.13f);
        for(int k=0;k<4;k++){
            float go=.811f+.037f*k,a=k*1.57f+.6f;var a0=q+(x*MathF.Cos(a)+SZ*MathF.Sin(a))*.47f+face*.4f;var cell=f.Hub("Bitten time",default);cell.StartAt=go;SpUntil(cell,go+.341f,0);
            cell.Animate=(p,t)=>{float u=Ease(t,0,.337f);p.Node.Position=a0.Lerp(HcChest(c,own),u)+SZ*(.67f*Crest(u));p.Node.Basis=new Basis(face,t*9);};
            TwoShard(f,cell,"Time cell",-x*.23f,x*.19f,.131f,6,TwoTide.Lightened(.2f),Surface.Mint,.5f);
        }
        TwoCoat(f,"two_keystone",p=>p.Name=="Wedge"?0:p.Name=="Wedge light"?1:p.Name=="Wedge tooth"?2:-1,(p,s,t)=>{
            s.SetShaderParameter("wake",Ease(t,.371f,.697f)*(1-.9f*Ease(t,1.153f,1.451f)));s.SetShaderParameter("bite",Ease(t,.751f,.78f)*(1-Ease(t,.833f,1.071f)));
        });
        TwoStrip(f);
        return .571f;
    }

    // ── Howl. A rose window stands up behind the party. The scream lights its petals and three of them come loose.
    float TwoRoseWindow(Casting c)
    {
        c.Beats(.671f,.873f,1.573f,2.761f);
        var f=DrillFloor(c,2.761f);var face=HcCam(c);var x=SZ.Cross(face);var home=HcFoot(c,c.Who.Id);home.Z=0;
        var mid=c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;mid.Z=0;var flat=(face with{Z=0}).Normalized();
        var stand=mid-flat*2.31f-x*.31f;const float big=1.83f;var hub=stand+SZ*(big+.37f);
        SocketLight(f,TwoPalm(c),.007f,.317f,TwoPaneRose);DenTrail(f,home+SZ*.17f,stand+SZ*.17f,x*.31f,TwoPaneRose,.071f,.191f,.79f);
        TwoGround(f,"two_ground_spire",1,stand,2.53f,.97f,x,.191f,2.677f,TwoPaneRose,TwoFoam,8,(s,t)=>s.SetShaderParameter("run",Ease(t,.531f,1.031f)*(1-Ease(t,1.813f,2.151f))));
        float Sunk(float t)=>4.37f*(1-Ease(t,.231f,.571f)+Ease(t,2.071f,2.531f));
        var frame=f.Hub("Rose frame",default);frame.Animate=(p,t)=>{p.Node.Position=hub-SZ*Sunk(t);p.Node.Basis=new Basis(face,.0f)*new Basis(x,.05f*MathF.Sin(t*2.3f));};
        Vector3 E(float a,float r,float o=0)=>x*(r*MathF.Cos(a))+SZ*(r*MathF.Sin(a))+face*o;
        Vector3[] Loop(float r,int steps,float o=0)=>Enumerable.Range(0,steps+1).Select(k=>E(k*Mathf.Tau/steps,r,o)).ToArray();
        TwoPart(f,frame,"Rose stone",Loop(big,40),face,'J',.171f,TwoLeadGrey,Surface.Masonry);TwoPart(f,frame,"Rose stone",Loop(.37f,20),face,'J',.097f,TwoLeadGrey,Surface.Masonry);
        for(int k=0;k<8;k++){
            float a=(k+.5f)*Mathf.Tau/8;TwoPart(f,frame,"Rose stone",[E(a,.37f),E(a,1.07f),E(a,big)],face,'J',.079f,TwoLeadGrey,Surface.Masonry);
            // The small round light between two petals.
            On(f.Ovoid("Rose bead",E(a,1.51f,.07f),face,.23f,.13f,TwoKeyAmber,Surface.Mint),frame);
        }
        foreach(int s in new[]{-1,1})TwoPart(f,frame,"Rose stone",[E(-1.57f+s*.63f,big),x*s*1.31f-SZ*(big+.9f)],face,'J',.151f,TwoLeadGrey,Surface.Masonry);
        On(f.Ovoid("Rose eye",face*.05f,face,.57f,.29f,TwoCream,Surface.Mint),frame);
        int[] loose=[5,6,7];int n=0;var order=c.Marks.OrderBy(id=>HcFoot(c,id).Dot(x)).ToArray();
        for(int k=0;k<8;k++){
            float a=k*Mathf.Tau/8;int i=k,slot=Array.IndexOf(loose,k);bool goes=slot>=0&&slot<order.Length;var petal=f.Hub("Petal seat",default);var seat=E(a,1.03f);
            var to=goes?HcChest(c,order[slot])+face*.61f:default;float leave=.853f+.017f*(goes?slot:0),land=1.05f;
            petal.Animate=(p,t)=>{
                var at=hub+seat-SZ*Sunk(t);if(goes){float u=Ease(t,leave,land);at=at.Lerp(to,u)+face*(.71f*Crest(u))+SZ*(.41f*Crest(u));}
                p.Node.Position=at;float swing=goes?Ease(t,leave,land)*(Mathf.Tau+(1.571f-a)):0,close=goes?Ease(t,1.331f,1.637f):0;
                p.Node.Basis=new Basis(face,(x.Cross(SZ).Dot(face)>0?1:-1)*swing)*new Basis(SZ,close*3.1f);p.Node.Scale=Vector3.One*(1-.93f*close);
            };
            if(goes)SpUntil(petal,1.641f,0);
            var w=E(a,1);var e=face.Cross(w);
            TwoCut(f,petal,$"Petal {k}",[-w*.57f,-w*.21f+e*.31f,w*.19f+e*.39f,w*.47f+e*.27f,w*.59f,w*.47f-e*.27f,w*.19f-e*.39f,-w*.21f-e*.31f],face*.13f,k%2==0?TwoPaneRose:TwoCoreViolet,Surface.Mint,.07f);
            TwoPart(f,petal,"Petal lead",[-w*.57f,-w*.21f+e*.31f,w*.19f+e*.39f,w*.47f+e*.27f,w*.59f,w*.47f-e*.27f,w*.19f-e*.39f,-w*.21f-e*.31f,-w*.57f],face,'J',.047f,TwoLeadGrey,Surface.Bronze);n++;
        }
        Brief(f.Light("Chord",hub+face*.3f,5.3f,TwoPaneRose,Surface.Corona,.77f),.873f,.391f,.3f);
        foreach(int m in c.Marks){
            var q=HcChest(c,m);Brief(f.Light("Petal lands",q+face*.4f,2.31f,TwoPaneRose,Surface.Starburst,.81f),1.023f,.251f,.3f);
        }
        TwoCoat(f,"two_rosewindow",p=>p.Name=="Rose stone"?0:p.Name.StartsWith("Petal ")&&int.TryParse(p.Name["Petal ".Length..],out _)?1:p.Name is "Rose bead" or "Rose eye"?2:p.Name=="Petal lead"?0:-1,(p,s,t)=>{
            int id=p.Name.StartsWith("Petal ")&&int.TryParse(p.Name["Petal ".Length..],out int petalNo)?petalNo:0;s.SetShaderParameter("id",(float)id);
            s.SetShaderParameter("lit",Ease(t,.531f+.043f*id,.617f+.043f*id)*(1-.85f*Ease(t,1.831f,2.117f)));s.SetShaderParameter("song",Ease(t,.997f,1.05f)*(1-Ease(t,1.117f,1.451f)));
        });
        TwoStrip(f);
        return .873f;
    }

    // ── Stone Talon. Two claws of old roof copper. Rain runs in their grooves, and what they scratch turns green.
    float TwoCopperTalons(Casting c)
    {
        c.Beats(.573f,.793f,1.433f,2.639f);
        var f=DrillFloor(c,2.639f);int m=c.Marks[0];bool held=!TwoStudy!.Miss;var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;
        SocketLight(f,TwoPalm(c),.283f,.541f,TwoCopperRain);
        TwoGround(f,"two_ground_spire",2,foot,2.17f,1.51f,x,.191f,2.543f,TwoCopperRain,TwoFoam,8);
        float turn=x.Cross(SZ).Dot(face)>0?1:-1;
        foreach(int s in new[]{-1,1}){
            float hit=s<0?.98f:1.21f,lag=s<0?0:.071f;var root=foot+x*s*1.57f-face*.13f;var claw=f.Hub(s<0?"Left claw":"Right claw",default);
            claw.Animate=(p,t)=>{
                float up=Ease(t,.301f+lag,.627f+lag),down=Ease(t,1.913f+lag,2.361f+lag);p.Node.Position=root-SZ*(3.3f*(1-up)+3.5f*down);
                float lean=.47f*Ease(t,hit-.257f,hit-.063f)-1.03f*Ease(t,hit-.063f,hit)+.56f*Ease(t,hit+.217f,hit+.571f);p.Node.Basis=new Basis(face,-turn*s*lean);
            };
            var arm=TwoSmooth(12,-SZ*.31f,SZ*.67f+x*s*.19f,SZ*1.49f+x*s*.23f,SZ*2.13f-x*s*.03f);TwoPart(f,claw,"Copper arm",arm,face,'J',.319f,TwoOldCopper,Surface.Bronze);
            for(int k=0;k<4;k++)TwoPart(f,claw,"Copper ring",Enumerable.Range(0,13).Select(j=>arm[2+2*k]+(x*MathF.Cos(j*.5236f)+face*MathF.Sin(j*.5236f))*.35f).ToArray(),SZ,'J',.071f,TwoOldCopper.Lightened(.1f),Surface.Bronze);
            for(int k=0;k<3;k++){
                float o=(k-1)*.41f;var knuckle=arm[^1]+face*o+SZ*(.1f-.07f*Math.Abs(k-1));
                TwoPart(f,claw,"Copper hook",TwoSmooth(12,knuckle-SZ*.2f,knuckle+SZ*.37f-x*s*.31f,knuckle+SZ*.31f-x*s*.93f+face*o*.2f,knuckle-SZ*.31f-x*s*1.33f+face*o*.31f),face,'F',.213f,TwoOldCopper,Surface.Bronze);
                On(f.Ovoid("Copper knuckle",knuckle,face,.37f,.35f,TwoOldCopper,Surface.Bronze),claw);
            }
            // The three cuts stay in the air for a moment, in the direction that the claw went.
            for(int k=0;k<3;k++){var a=q+x*s*.83f+SZ*(.61f-.31f*k)+face*.51f;Brief(f.Streak("Cut",a-x*s*1.57f-SZ*.37f,a,.23f,k==1?TwoFoam:TwoCopperRain,.87f,Surface.Wake),hit-.021f+.013f*k,.247f,.3f);}
            FuryReaction(c,m,hit,.061f);HcBurst(c,HcWorld(m),hit,3.1f,10);Slivers(f,q,x,1.57f,11,TwoCopperRain,hit+.007f,.12f);Brief(f.Light("Rake",q+face*.4f,2.57f,TwoCopperRain,Surface.Starburst,.83f),hit-.029f,.217f,.3f);
        }
        Quake(c,1.21f,.051f,.13f);
        if(held){
            // Verdigris takes hold of the legs, plate by plate, and hangs in drops round the foe.
            for(int k=0;k<14;k++){
                float a=k*2.399f,z=.17f+.071f*k;int n=k;var w=x*MathF.Cos(a)+face*MathF.Sin(a);var crust=f.Hub("Crust seat",default);var seat=foot+w*(.47f+.05f*(k%3))+SZ*z;
                crust.Animate=(p,t)=>{p.Node.Position=(seat with{Z=-.4f}).Lerp(seat,Ease(t,1.257f+.017f*n,1.417f+.017f*n)-Ease(t,2.253f+.009f*n,2.493f+.009f*n));p.Node.Basis=new Basis(w,.07f*MathF.Sin(t*3+n));};
                TwoShard(f,crust,"Green crust",-SZ*.23f+w*.02f,SZ*.29f+w*.17f,.197f,5,TwoCopperRain,Surface.Bark,.55f);
            }
            for(int k=0;k<5;k++){
                float a=k*1.2566f+.4f;int n=k;var drop=f.Hub("Drop seat",default);drop.StartAt=1.293f+.031f*k;SpUntil(drop,2.373f+.02f*k,0);float at=drop.StartAt;
                drop.Animate=(p,t)=>{t+=at;var w=x*MathF.Cos(a+t*1.1f)+face*MathF.Sin(a+t*1.1f);float fall=Ease(t,2.071f+.02f*n,2.361f+.02f*n);p.Node.Position=q.Lerp(foot+w*.89f+SZ*(1.31f+.17f*(n%3)),Ease(t,at,at+.231f))*(1)+SZ*(-fall*fall*1.9f);};
                TwoShard(f,drop,"Green drop",-SZ*.13f,SZ*.27f,.129f,8,TwoRot,Surface.Mint,.27f,0);
            }
        }
        TwoCoat(f,"two_verdigris",p=>p.Name.StartsWith("Copper")?0:p.Name=="Green crust"?1:p.Name=="Green drop"?2:-1,(p,s,t)=>{
            s.SetShaderParameter("green",Ease(t,.531f,.931f));s.SetShaderParameter("rake",Math.Max(Ease(t,.951f,.98f)*(1-Ease(t,1.021f,1.151f)),Ease(t,1.181f,1.21f)*(1-Ease(t,1.251f,1.471f))));
        });
        TwoStrip(f);
        return .793f;
    }

    // ── Night Toll. A censer of pierced night metal on a chain of stars. It tolls against the foe and carries the hour off.
    float TwoNightCenser(Casting c)
    {
        c.Beats(.673f,.877f,1.571f,2.767f);
        var f=DrillFloor(c,2.767f);int m=c.Marks[0],own=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);var palm=TwoPalm(c);float take=TwoStudy!.Awake?.55f:.45f;
        SocketLight(f,palm,.007f,.217f,TwoNightMetal);
        var peg=q+SZ*2.93f-x*.37f;const float reach=2.71f;
        Vector3 Peg(float t){float u=Ease(t,.071f,.383f)-Ease(t,2.283f,2.671f);return palm().Lerp(peg,u)+SZ*(.57f*Crest(u));}
        // The night moon is an opening as well as a lamp. The censer comes out of it and goes back in.
        var moon=f.Hub("Night moon",default);moon.StartAt=.071f;SpUntil(moon,2.677f,0);
        moon.Animate=(p,t)=>{t+=.071f;p.Node.Position=Peg(t);p.Node.Basis=new Basis(face,t*.9f);p.Node.Scale=Vector3.One*(.29f+.71f*Ease(t,.311f,.513f)-.71f*Ease(t,2.171f,2.383f));};
        On(f.Ovoid("Moon body",default,face,1.13f,.71f,TwoNightMetal,Surface.Mint),moon);
        for(int k=0;k<9;k++){float a=k*Mathf.Tau/9;var w=x*MathF.Cos(a)+SZ*MathF.Sin(a);TwoShard(f,moon,"Moon tooth",w*.55f,w*(.89f+.13f*(k%2)),.131f,5,TwoNightMetal,Surface.Bronze,.4f);}
        float Drop(float t)=>reach*(Ease(t,.411f,.701f)-Ease(t,1.871f,2.227f));
        float Swing(float t){
            // It is drawn back, falls into the foe at 1.05 and rides out the rest in smaller swings.
            if(t<.877f)return -1.27f*Ease(t,.557f,.857f);if(t<1.05f){float u=(t-.877f)/.173f;return -1.27f+1.33f*u*u;}
            float v=t-1.05f;return .06f*MathF.Exp(-4*v)-.83f*MathF.Exp(-2.1f*v)*MathF.Sin(v*6.1f);
        }
        Vector3 Line(float t)=>(x*MathF.Sin(Swing(t))-SZ*MathF.Cos(Swing(t)));
        Vector3 Bowl(float t)=>Peg(t)+Line(t)*Math.Max(.05f,Drop(t));
        float turn=x.Cross(SZ).Dot(face)>0?1:-1;
        var censer=f.Hub("Censer",default);censer.StartAt=.411f;SpUntil(censer,2.223f,0);
        censer.Animate=(p,t)=>{t+=.411f;p.Node.Position=Bowl(t);p.Node.Basis=new Basis(face,turn*Swing(t))*new Basis(SZ,t*1.3f);p.Node.Scale=Vector3.One*Math.Max(.05f,Ease(t,.411f,.571f)*(1-Ease(t,2.053f,2.217f)));};
        Vector3[] R(float r,float z)=>TwoRing(SZ*z,x,face,r,r,18);
        TwoSolid(f,censer,"Censer bowl",[R(.13f,-.67f),R(.37f,-.57f),R(.57f,-.31f),R(.63f,-.07f),R(.59f,.03f)],TwoNightMetal,Surface.Bronze,true);
        TwoSolid(f,censer,"Censer lid",[R(.63f,.05f),R(.61f,.13f),R(.49f,.39f),R(.27f,.61f),R(.11f,.73f)],TwoNightMetal,Surface.Bronze,true);
        On(f.Ovoid("Censer coal",SZ*.03f,SZ,.71f,.79f,TwoCoreViolet,Surface.Mint),censer);
        TwoPart(f,censer,"Censer band",Enumerable.Range(0,25).Select(k=>x*(.65f*MathF.Cos(k*.2618f))+face*(.65f*MathF.Sin(k*.2618f))+SZ*.04f).ToArray(),SZ,'J',.063f,TwoKeyAmber,Surface.Bronze);
        TwoShard(f,censer,"Censer foot",-SZ*.61f,-SZ*1.01f,.13f,6,TwoKeyAmber,Surface.Bronze,.3f,0);
        for(int k=0;k<4;k++){float a=k*1.571f+.4f;var w=x*MathF.Cos(a)+face*MathF.Sin(a);TwoShard(f,censer,"Censer cross",w*.57f-SZ*.1f,w*.93f+SZ*.11f,.097f,5,TwoKeyAmber,Surface.Bronze,.5f,0);}
        for(int k=0;k<13;k++){
            float u=(k+.5f)/13;int n=k;var star=f.Hub("Star link",default);star.StartAt=.431f+.021f*k;SpUntil(star,2.217f-.021f*(12-k),0);float at=star.StartAt;
            star.Animate=(p,t)=>{t+=at;p.Node.Position=Peg(t)+Line(t)*Math.Max(0,Drop(t)-.71f)*u;p.Node.Basis=new Basis(face,turn*Swing(t))*new Basis(SZ,n*1.571f+t*2);};
            TwoShard(f,star,"Chain star",-SZ*.11f,SZ*.11f,.067f+.021f*(k%2),4,TwoFoam,Surface.Mint,.5f,0);
        }
        // Smoke leaves the holes and hangs where the censer has been. It thins out from its own edges.
        for(int k=0;k<12;k++){
            float go=.857f+.049f*k;var at=Bowl(go)+SZ*.21f;int n=k;var puff=f.Hub("Smoke seat",default);puff.StartAt=go;SpUntil(puff,go+.711f,0);
            puff.Animate=(p,t)=>{p.Node.Position=at+SZ*(.61f*t)+x*(.13f*MathF.Sin(t*4+n));p.Node.Basis=new Basis((SZ+x*.3f*(n%3)).Normalized(),t*1.7f+n);p.Node.Scale=Vector3.One*(.31f+.97f*Ease(t,0,.571f));};
            On(f.Ovoid("Night smoke",default,SZ,.71f+.13f*(k%3),.67f,TwoNightMetal,Surface.Mint),puff).StartAt=go;
        }
        FuryReaction(c,m,1.05f,.083f);HcBurst(c,HcWorld(m),1.05f,4.1f,13);Quake(c,1.05f,.057f,.17f);Brief(f.Light("Toll",q+face*.5f,3.51f,TwoNightMetal,Surface.Starburst,.89f),1.019f,.273f,.3f);
        for(int k=0;k<3;k++)Brief(f.Light("Toll ring",q+face*.2f,2.3f+1.3f*k,TwoCoreViolet,Surface.Corona,.61f),1.05f+.071f*k,.331f,.3f);
        TwoDrawn(f,c,m,1.063f,.7f,.7f-take,TwoTide,()=>HcChest(c,own),.397f);
        TwoCoat(f,"two_nightcenser",p=>p.Name is "Censer bowl" or "Censer lid"?0:p.Name=="Censer coal"?1:p.Name=="Moon body"?2:p.Name=="Night smoke"?3:p.Name is "Chain star"?4:-1,(p,s,t)=>{
            s.SetShaderParameter("wake",Ease(t,.571f,.877f)*(1-.6f*Ease(t,1.671f,2.071f)));s.SetShaderParameter("toll",Ease(t,1.021f,1.05f)*(1-Ease(t,1.113f,1.433f)));if(p.Name=="Night smoke")s.SetShaderParameter("age",Math.Clamp((t-p.StartAt)/.711f,0,1));
        });
        TwoStrip(f);
        return .877f;
    }

    // ── Cathedral Call. A nave builds itself across the lawn, rib by rib, and shuts over the foes.
    float TwoWalkingNave(Casting c)
    {
        c.Beats(.893f,1.277f,2.153f,3.127f);
        var f=DrillFloor(c,3.127f);int own=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var home=HcFoot(c,own);home.Z=0;var feet=c.Marks.Select(m=>HcFoot(c,m) with{Z=0}).ToArray();var goal=feet.Aggregate(Vector3.Zero,(a,b)=>a+b)/feet.Length;
        var d=(goal-home).Normalized();var side=SZ.Cross(d);float far=(goal-home).Length();
        SocketLight(f,TwoPalm(c),.007f,.351f,TwoNaveGold);
        TwoGround(f,"two_ground_spire",3,home.Lerp(goal,.47f),far*.53f,1.27f,d,.157f,3.013f,TwoNaveGold,TwoPaneRose,0,(s,t)=>s.SetShaderParameter("run",1.13f*Ease(t,.171f,1.171f)));
        // One arch: two ribs that turn up out of the floor on their own feet and lean together.
        void Arch(Vector3 at,Vector3 across,float half,float high,float up,float meet,float leave,string name,float thick){
            across=across.Normalized();var hinge=SZ.Cross(across);
            foreach(int s in new[]{-1,1}){
                var rib=f.Hub("Rib foot",default);
                rib.Animate=(p,t)=>{float r=Ease(t,up,meet-.05f),b=Ease(t,leave,leave+.371f);p.Node.Position=at+across*s*half-SZ*((high+.4f)*(1-r+b));p.Node.Basis=new Basis(hinge,s*(.39f*(1-Ease(t,meet-.131f,meet))+.31f*Ease(t,leave-.13f,leave+.1f)));};
                TwoPart(f,rib,name,TwoSmooth(14,-SZ*.31f,SZ*high*.37f+across*s*.03f*half,SZ*high*.73f-across*s*half*.27f,SZ*high*.97f-across*s*half*.97f),hinge,'J',thick,TwoNaveGold,Surface.Masonry);
                TwoBlock(f,rib,"Rib base",SZ*.11f,across,hinge,thick*1.7f,.17f,thick*1.7f,TwoNaveGold,Surface.Masonry,.05f);
                for(int k=1;k<4;k++)TwoShard(f,rib,"Rib leaf",SZ*high*(.2f+.2f*k)+across*s*(.1f-.13f*k*k*.33f*half),SZ*high*(.27f+.2f*k)+across*s*(.41f-.1f*k*half),thick*.67f,5,TwoNaveGold,Surface.Masonry,.4f);
            }
        }
        const int bays=5;
        for(int k=0;k<bays;k++){
            float u=(k+.7f)/(bays+.6f);var at=home.Lerp(goal,u);float meet=.613f+.157f*k;Arch(at,side,.93f+.05f*k,2.03f+.13f*k,.197f+.151f*k,meet,1.771f+.071f*k,"Vault rib",.157f);
            Brief(f.Light("Rib rings",at+SZ*(2.07f+.13f*k),1.47f+.1f*k,TwoNaveGold,Surface.Starburst,.79f),meet-.02f,.231f,.3f);
            var boss=f.Hub("Boss seat",default);boss.StartAt=meet-.03f;SpUntil(boss,1.779f+.071f*k,0);var top=at+SZ*(2.07f+.13f*k);boss.Animate=(p,t)=>{p.Node.Position=top;p.Node.Basis=new Basis(SZ,t*1.7f);p.Node.Scale=Vector3.One*Math.Max(.05f,Ease(t,0,.081f));};
            TwoShard(f,boss,"Boss light",-SZ*.29f,SZ*.23f,.219f,6,TwoKeyAmber,Surface.Mint,.45f,0);
        }
        int i=0;
        foreach(int m in c.Marks){
            var q=HcChest(c,m);var p0=feet[i++];var top=p0+SZ*2.97f;
            TwoGround(f,"two_ground_spire",3,p0,1.61f,1.47f,x,.971f,2.983f,TwoNaveGold,TwoPaneRose,6,(s,t)=>s.SetShaderParameter("run",2));
            Arch(p0,x,1.31f,2.97f,1.117f,1.551f,2.357f,"Vault rib",.207f);Arch(p0-face*.2f,(x+face*1.3f) with{Z=0},1.21f,2.91f,1.151f,1.557f,2.383f,"Vault rib",.171f);
            // The keystone drops through the meeting of the ribs onto the foe.
            var key=f.Hub("Key seat",default);SpUntil(key,2.417f,0);float tall=HcCrown(c,m).Z+.1f;
            key.Animate=(p,t)=>{float v=Math.Clamp((t-1.421f)/.179f,0,1);p.Node.Position=(top with{Z=0})+SZ*(4.3f-(4.3f-tall)*v*v+.57f*Ease(t,1.631f,1.871f)+.03f*MathF.Sin(t*4))-SZ*0;p.Node.Basis=new Basis(SZ,.6f+t*.7f);p.Node.Scale=Vector3.One*Math.Max(.05f,Ease(t,1.317f,1.431f)*(1-Ease(t,2.213f,2.411f)));};
            TwoSolid(f,key,"Key stone",[TwoRing(-SZ*.27f,x,face,.17f,.17f,8),TwoRing(-SZ*.03f,x,face,.47f,.47f,8),TwoRing(SZ*.19f,x,face,.51f,.51f,8),TwoRing(SZ*.41f,x,face,.31f,.31f,8)],TwoKeyAmber,Surface.Masonry);
            FuryReaction(c,m,1.6f,.087f);HcBurst(c,HcWorld(m),1.6f,4.1f,13);Brief(f.Light("Key falls",q+SZ*.4f+face*.4f,3.31f,TwoNaveGold,Surface.Starburst,.89f),1.571f,.261f,.3f);Slivers(f,q+SZ*.3f,x,1.87f,12,TwoNaveGold,1.607f,.14f);
        }
        Quake(c,1.6f,.079f,.23f);
        // Three small ribs of the same stone fold round the gargoyle and stay.
        TwoGround(f,"two_ground_spire",3,home,1.27f,1.27f,x,1.571f,2.991f,TwoNaveGold,TwoPaneRose,5,(s,t)=>s.SetShaderParameter("run",2));
        for(int k=0;k<3;k++){float a=k*1.047f+.3f;Arch(home,x*MathF.Cos(a)+(face with{Z=0}).Normalized()*MathF.Sin(a),1.07f,2.11f,1.673f+.05f*k,1.953f+.05f*k,2.517f,"Ward rib",.087f);}
        TwoCoat(f,"two_walkingnave",p=>p.Name is "Vault rib" or "Rib base" or "Rib leaf"?0:p.Name=="Ward rib"?1:p.Name is "Key stone" or "Boss light"?2:-1,(p,s,t)=>{
            s.SetShaderParameter("hymn",-.2f+((t*1.27f)%1f)*1.4f);s.SetShaderParameter("shut",Ease(t,1.571f,1.6f)*(1-Ease(t,1.671f,2.013f)));s.SetShaderParameter("dim",Ease(t,2.071f,2.531f));
        });
        TwoStrip(f);
        return 1.277f;
    }

    // ── Rainspout. A carved throat rises from a cistern, swallows the insult and gives it back as rain that freezes in the air.
    float TwoFrozenJet(Casting c)
    {
        c.Beats(.859f,1.237f,2.081f,3.139f);
        var f=DrillFloor(c,3.139f);int own=c.Who.Id,foe=TwoStudy!.Foes[0];bool froze=!TwoStudy!.Miss;var face=HcCam(c);var x=SZ.Cross(face);var chest=HcChest(c,own);var home=HcFoot(c,own);home.Z=0;var q=HcChest(c,foe);var foot=HcFoot(c,foe);foot.Z=0;
        var d=((q-chest) with{Z=0}).Normalized();var side=SZ.Cross(d);
        var blow=f.Hub("Provoked blow",default);blow.StartAt=.047f;SpUntil(blow,.391f,0);blow.Animate=(p,t)=>{float u=Math.Clamp(t/.341f,0,1);p.Node.Position=q.Lerp(chest+d*.5f,u*u*(1.5f-.5f*u))+SZ*(.53f*Crest(u));p.Node.Basis=new Basis(d.Cross(SZ),-t*17);};
        TwoShard(f,blow,"Provoked shard",-d*.61f,d*.63f,.187f,4,TwoHarm,Surface.Mint,.55f,.3f);FuryReaction(c,own,.389f,.067f);HcBurst(c,HcWorld(own),.389f,3.7f,12);Quake(c,.389f,.041f,.12f);Brief(f.Light("Insult",chest+face*.4f,2.97f,TwoHarm,Surface.Starburst,.87f),.361f,.247f,.3f);
        var root=home+d*1.37f+face*.31f;root.Z=0;
        TwoGround(f,"two_ground_spire",4,root,1.63f,1.41f,x,.371f,3.037f,TwoCisternBlue,TwoFoam,8);
        var throat=f.Hub("Throat",default);
        throat.Animate=(p,t)=>{p.Node.Position=root-SZ*(4.1f*(1-Ease(t,.457f,.877f))+4.3f*Ease(t,2.457f,2.863f))-d*(.17f*Crest((t-1.271f)/.31f));p.Node.Basis=new Basis(side,-.13f*Ease(t,.931f,1.217f)+.21f*Ease(t,1.217f,1.337f)-.08f*Ease(t,2.071f,2.371f));};
        var neck=TwoSmooth(18,-SZ*.41f,SZ*.71f-d*.23f,SZ*1.57f-d*.31f,SZ*2.27f-d*.03f,SZ*2.53f+d*.47f);TwoPart(f,throat,"Wet neck",neck,side,'J',.371f,TwoLeadGrey,Surface.Masonry);
        for(int k=0;k<7;k++){var p=neck[2+2*k];TwoShard(f,throat,"Wet crest",p-d*.27f,p-d*(.71f-.03f*k)+SZ*.31f,.171f,5,TwoLeadGrey,Surface.Masonry,.4f);}
        var mouth=neck[^1];TwoSolid(f,throat,"Wet head",[TwoRing(mouth-d*.31f+SZ*.03f,side,SZ,.33f,.35f,12),TwoRing(mouth+d*.01f+SZ*.09f,side,SZ,.47f,.43f,12),TwoRing(mouth+d*.37f+SZ*.15f,side,SZ,.41f,.27f,12),TwoRing(mouth+d*.77f+SZ*.17f,side,SZ,.27f,.15f,12)],TwoLeadGrey,Surface.Masonry,true);
        foreach(int s in new[]{-1,1}){
            TwoPart(f,throat,"Wet horn",TwoSmooth(8,mouth+side*s*.31f+SZ*.37f,mouth+side*s*.57f+SZ*.77f-d*.31f,mouth+side*s*.47f+SZ*1.01f-d*.83f),d,'F',.127f,TwoLeadGrey,Surface.Masonry);
            On(f.Ovoid("Rain eye",mouth+side*s*.37f+d*.13f+SZ*.27f,side,.21f,.19f,TwoCisternBlue,Surface.Mint),throat);
        }
        var jaw=On(f.Hub("Wet jaw seat",default),throat);jaw.Animate=(p,t)=>{p.Node.Position=mouth-SZ*.13f;p.Node.Basis=new Basis(side,.13f+.51f*Ease(t,1.153f,1.277f)-.47f*Ease(t,2.271f,2.431f));};
        TwoSolid(f,jaw,"Wet jaw",[TwoRing(-d*.1f,side,SZ,.33f,.13f,10),TwoRing(d*.31f-SZ*.03f,side,SZ,.33f,.12f,10),TwoRing(d*.69f+SZ*.01f,side,SZ,.17f,.08f,10)],TwoLeadGrey,Surface.Masonry,true);
        // The jet is one line of water in links. The front reaches the foe at 1.6 and the frost runs back along it.
        var from=root+mouth+d*.71f+SZ*.03f;Vector3 Way(float u)=>from.Lerp(q,u)+SZ*(.61f*Crest(u));const int links=15;
        for(int k=0;k<links;k++){
            float u=k/(float)links,v=(k+1.2f)/links,go=1.283f+.309f*u,back=2.113f+.291f*(1-u);int n=k;var link=f.Hub("Jet seat",default);link.StartAt=go;SpUntil(link,froze?back+.111f:1.871f+.021f*k,0);var a=Way(u);var b=Way(Math.Min(1,v));var mid=(a+b)*.5f;var along=(b-a).Normalized();
            link.Animate=(p,t)=>{t+=go;float grow=Ease(t,go,go+.047f);if(froze){float g=Ease(t,back,back+.107f);p.Node.Position=mid.Lerp(Way(Math.Max(0,u-.13f)),g);p.Node.Scale=Vector3.One*Math.Max(.05f,grow*(1-.93f*g));}else{float fall=Math.Max(0,t-1.643f-.007f*n);p.Node.Position=mid-SZ*(4.9f*fall*fall*4);p.Node.Scale=Vector3.One*Math.Max(.05f,grow);}};
            float r=.23f+.03f*MathF.Sin(k*1.9f);TwoSolid(f,link,$"Jet {k:00}",[TwoRing(a-mid,side,along.Cross(side),r,r,9,k*.3f),TwoRing(default,side,along.Cross(side),r*1.13f,r*1.13f,9,k*.3f+.2f),TwoRing(b-mid,side,along.Cross(side),r,r,9,k*.3f+.4f)],TwoCisternBlue,Surface.Mint,true);
            if(froze&&k%2==1){var tooth=f.Hub("Icicle seat",default);float ice=1.631f+.021f*(links-k);tooth.StartAt=ice;SpUntil(tooth,back+.107f,0);tooth.Animate=(p,t)=>{t+=ice;float g=Ease(t,back,back+.101f);p.Node.Position=mid.Lerp(Way(Math.Max(0,u-.13f)),g)-SZ*.13f;p.Node.Scale=new Vector3(1,1,Math.Max(.05f,Ease(t,ice,ice+.151f)*(1-.95f*g)));};TwoShard(f,tooth,"Jet icicle",SZ*.07f,-SZ*(.53f+.21f*(k%3)),.131f,5,TwoFoam,Surface.Mint,.2f);}
        }
        FuryReaction(c,foe,1.6f,.089f);HcBurst(c,HcWorld(foe),1.6f,4.3f,14);Quake(c,1.6f,.053f,.17f);Brief(f.Light("Jet lands",q+face*.4f,3.43f,TwoCisternBlue,Surface.Starburst,.89f),1.571f,.267f,.3f);Slivers(f,q,x,1.93f,15,TwoFoam,1.607f,.14f);
        if(froze){
            // The splash itself is caught: a crown of water that froze while it was still opening.
            for(int k=0;k<11;k++){float a=k*Mathf.Tau/11;var w=x*MathF.Cos(a)+face*MathF.Sin(a);bool front=MathF.Sin(a)>.3f;int n=k;var spike=f.Hub("Crown seat",default);spike.StartAt=1.6f;SpUntil(spike,2.571f,0);
                spike.Animate=(p,t)=>{t+=1.6f;float o=Ease(t,1.6f,1.717f+.007f*n),g=Ease(t,2.357f+.007f*n,2.561f);p.Node.Position=(q-SZ*.21f+w*.31f*o).Lerp(from,g)+SZ*(.71f*Crest(g));p.Node.Scale=Vector3.One*Math.Max(.05f,o*(1-.93f*g));};
                TwoPart(f,spike,"Ice crown",TwoSmooth(8,default,w*.51f-SZ*.05f,w*.87f+SZ*.31f,w*.93f+SZ*(front?.51f:1.01f)),SZ.Cross(w),'F',.211f,TwoCisternBlue,Surface.Mint);}
        }
        TwoCoat(f,"two_frozenjet",p=>p.Name.StartsWith("Wet ")?0:p.Name.StartsWith("Jet ")&&int.TryParse(p.Name["Jet ".Length..],out _)?1:p.Name is "Jet icicle" or "Ice crown"?2:p.Name=="Rain eye"?3:-1,(p,s,t)=>{
            s.SetShaderParameter("swallow",Ease(t,.857f,1.237f));s.SetShaderParameter("jet",Ease(t,1.217f,1.283f)*(1-Ease(t,1.913f,2.371f)));
            if(p.Name.StartsWith("Jet ")&&int.TryParse(p.Name["Jet ".Length..],out int k)){s.SetShaderParameter("ice",froze?Ease(t,1.613f+.017f*(links-k),1.697f+.017f*(links-k)):0);}
        });
        TwoStrip(f);
        return 1.237f;
    }

    // ── Diving Spire. The wind lifts two seals off the foe through a ring of cloud and two spires come down by the same way.
    float TwoFallingSpires(Casting c)
    {
        c.Beats(.899f,1.271f,2.179f,3.163f);
        var f=DrillFloor(c,3.163f);int m=c.Marks[0],own=c.Who.Id;int boons=TwoStudy!.Off?0:TwoStudy!.Solo?1:2;var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;var palm=TwoPalm(c);
        SocketLight(f,palm,.007f,.271f,TwoGaleGreen);var sky=foot+SZ*4.43f;var lean=(SZ+face*.37f).Normalized();var la=x;var lb=lean.Cross(la);
        // The ring of cloud leaves the gargoyle as a small knot of wind and opens above the foe.
        var ring=f.Hub("Cloud ring",default);ring.StartAt=.071f;SpUntil(ring,2.391f,0);
        ring.Animate=(p,t)=>{t+=.071f;float u=Ease(t,.071f,.413f),v=Ease(t,2.013f,2.383f);p.Node.Position=palm().Lerp(sky,u-v)+SZ*(.71f*Crest(u)+.4f*Crest(v));p.Node.Basis=new Basis(lean,-t*3.7f);p.Node.Scale=Vector3.One*Math.Max(.05f,.11f+.89f*Ease(t,.371f,.673f)-.93f*Ease(t,2.013f,2.371f));};
        for(int k=0;k<3;k++){float o=k*2.094f;TwoPart(f,ring,"Cloud arm",Enumerable.Range(0,22).Select(j=>{float a=o+j*.157f,r=.93f+.21f*j/21f+.17f*k%2*.1f;return la*(r*MathF.Cos(a))+lb*(r*MathF.Sin(a))+lean*(.07f*MathF.Sin(j*.6f+k));}).ToArray(),lean,'V',.283f,TwoGaleGreen,Surface.Bark);}
        TwoSolid(f,ring,"Sky glass",[TwoRing(-lean*.03f,la,lb,.91f,.91f,20),TwoRing(lean*.03f,la,lb,.91f,.91f,20)],TwoGaleGreen.Darkened(.7f),Surface.Mint);
        for(int k=0;k<7;k++){
            // The updraft: thin ribbons that wind up from the lawn to the ring.
            float o=k*.8976f,go=.647f+.051f*k;var line=Enumerable.Range(0,13).Select(j=>{float u=j/12f,a=o+u*4.1f,r=.97f-.21f*u;return foot+x*(r*MathF.Cos(a))+face*(r*MathF.Sin(a))+SZ*(.13f+4.0f*u);}).ToArray();
            var gust=f.Hub("Updraft seat",default);gust.StartAt=go;SpUntil(gust,go+.631f,0);int n=k;gust.Animate=(p,t)=>{p.Node.Basis=new Basis(SZ,t*1.9f);p.Node.Position=(foot with{Z=0})-new Basis(SZ,t*1.9f)*(foot with{Z=0});};TwoPart(f,gust,$"Updraft {k}",line,face,'V',.071f,TwoGaleGreen,Surface.Bark);
        }
        for(int k=0;k<boons;k++){
            int n=k;float s=k==0?-1:1,off=.933f+.083f*k,to=off+.231f,home=1.257f+.071f*k;var seal=f.Hub("Seal seat",default);seal.StartAt=.031f+.05f*k;SpUntil(seal,home+.393f,0);float at=seal.StartAt;var seat=q+x*s*.91f+SZ*.31f+face*.23f;
            seal.Animate=(p,t)=>{t+=at;float u=Ease(t,off,to),v=Ease(t,home,home+.387f);var w=seat+SZ*(.07f*MathF.Sin(t*5+n));p.Node.Position=w.Lerp(sky-SZ*.2f,u).Lerp(HcChest(c,own),v)+SZ*(.61f*Crest(v))+face*(.57f*Crest(u));p.Node.Basis=new Basis(SZ,u*9+t*.7f);p.Node.Scale=Vector3.One*Math.Max(.05f,Ease(t,at,at+.13f)*(1-.8f*v));};
            Vector3[] Hex(float r,float z)=>Enumerable.Range(0,8).Select(j=>x*(r*MathF.Cos(j*.7854f))+SZ*(r*MathF.Sin(j*.7854f))+face*z).ToArray();
            TwoSolid(f,seal,"Gold seal",[Hex(.37f,-.07f),Hex(.43f,0),Hex(.37f,.07f)],TwoHotGold,Surface.Bronze);foreach(int g in new[]{-1,1})TwoShard(f,seal,"Seal gem",face*g*.05f,face*g*.21f,.171f,6,k==0?TwoTide:TwoPaneRose,Surface.Mint,.3f,0);
        }
        if(TwoStudy!.Awake&&boons>1){
            var h=HcFoot(c,own);h.Z=0;TwoGround(f,"two_ground_spire",5,h,1.21f,1.21f,x,1.871f,2.977f,TwoGaleGreen,TwoFoam,5);
            for(int k=0;k<6;k++){float a=k*1.047f;var w=x*MathF.Cos(a)+face*MathF.Sin(a);int n=k;bool front=MathF.Sin(a)>.3f;var pin=f.Hub("Pinnacle seat",default);pin.Animate=(p,t)=>p.Node.Position=h+w*1.03f-SZ*(1.9f*(1-Ease(t,1.957f+.02f*n,2.151f+.02f*n)+Ease(t,2.591f+.01f*n,2.831f+.01f*n)));TwoShard(f,pin,"Spire slate",-SZ*.1f,SZ*(front?.77f:1.41f),.157f,4,TwoLeadGrey,Surface.Masonry,.23f,0);}
        }
        for(int k=0;k<2;k++){
            float s=k==0?-1:1,hit=k==0?1.6f:1.87f;int n=k;var tip=foot+x*s*.37f+face*(.41f-.3f*k);tip.Z=0;var axis=(SZ*2.7f+x*s*.61f-face*.2f).Normalized();var e1=axis.Cross(face).Normalized();var e2=axis.Cross(e1);
            TwoGround(f,"two_ground_spire",5,tip,1.37f,1.23f,x,hit-.241f,2.983f-.05f*(1-k),TwoGaleGreen,TwoFoam,6);
            var spire=f.Hub(k==0?"First spire":"Second spire",default);spire.StartAt=.797f+.11f*k;float at=spire.StartAt;
            spire.Animate=(p,t)=>{t+=at;float show=Ease(t,at,at+.331f),v=Math.Clamp((t-hit+.171f)/.171f,0,1),down=Ease(t,2.357f+.083f*n,2.777f+.083f*n);var high=sky-SZ*(.61f*show)+x*s*.41f;p.Node.Position=high.Lerp(tip-axis*.37f,v*v)-axis*(3.3f*down)+axis*(.05f*Crest((t-hit)/.17f));p.Node.Basis=new Basis(axis,t*(.7f+3f*(1-v)));p.Node.Scale=Vector3.One*Math.Max(.05f,.13f+.37f*show+.5f*Ease(t,hit-.171f,hit-.03f));};
            Vector3[] R(float r,float z)=>TwoRing(axis*z,e1,e2,r,r,8);
            TwoSolid(f,spire,"Spire slate",[R(.03f,-.17f),R(.13f,.37f),R(.27f,1.13f),R(.39f,1.71f)],TwoLeadGrey,Surface.Masonry);TwoSolid(f,spire,"Spire collar",[R(.39f,1.71f),R(.51f,1.79f),R(.51f,1.97f),R(.41f,2.03f)],TwoLeadGrey,Surface.Masonry);TwoSolid(f,spire,"Spire lantern",[R(.33f,2.03f),R(.33f,2.61f)],TwoGaleGreen,Surface.Mint);TwoSolid(f,spire,"Spire collar",[R(.45f,2.61f),R(.49f,2.71f),R(.37f,2.87f)],TwoLeadGrey,Surface.Masonry);
            for(int j=0;j<4;j++)for(int g=0;g<3;g++){float a=j*1.571f+.785f;var w=e1*MathF.Cos(a)+e2*MathF.Sin(a);float z=.57f+.43f*g,r=.17f+.09f*g;TwoShard(f,spire,"Spire hook",w*r+axis*z,w*(r+.23f)+axis*(z+.17f),.079f,5,TwoLeadGrey,Surface.Masonry,.4f);}
            FuryReaction(c,m,hit,.077f);HcBurst(c,HcWorld(m),hit,4.1f,13);Quake(c,hit,.067f,.17f);Brief(f.Light("Spire lands",q-SZ*.2f+face*.4f,3.17f,TwoGaleGreen,Surface.Starburst,.89f),hit-.031f,.253f,.3f);Slivers(f,q-SZ*.3f,x,1.83f,13,TwoGaleGreen,hit+.007f,.14f);
        }
        TwoCoat(f,"two_fallingspire",p=>p.Name is "Spire slate" or "Spire collar" or "Spire hook"?0:p.Name=="Spire lantern"?1:p.Name=="Cloud arm"?2:p.Name=="Sky glass"?3:p.Name.StartsWith("Updraft ")&&p.Name!="Updraft seat"?4:-1,(p,s,t)=>{
            s.SetShaderParameter("wake",Ease(t,.771f,1.271f)*(1-.7f*Ease(t,2.171f,2.571f)));if(p.Name.StartsWith("Updraft ")&&int.TryParse(p.Name["Updraft ".Length..],out int gust))s.SetShaderParameter("rush",-.31f+1.71f*Math.Clamp((t-.647f-.051f*gust)/.611f,0,1));s.SetShaderParameter("land",Math.Max(Ease(t,1.571f,1.6f)*(1-Ease(t,1.651f,1.831f)),Ease(t,1.841f,1.87f)*(1-Ease(t,1.921f,2.213f))));
        });
        TwoStrip(f);
        return 1.271f;
    }

    // ── Bell Tower. A small belfry closes over one friend. Its bell has the sunrise in it and rings when a blow is caught.
    float TwoDawnBelfry(Casting c)
    {
        c.Beats(.891f,1.267f,2.171f,3.149f);
        var f=DrillFloor(c,3.149f);int m=c.Marks[0],own=c.Who.Id;bool caught=!TwoStudy!.Off;var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;var home=HcFoot(c,own);home.Z=0;
        SocketLight(f,TwoPalm(c),.007f,.341f,TwoDawnTile);DenTrail(f,home+SZ*.17f,foot+SZ*.17f,face*.41f,TwoDawnTile,.087f,.213f,.83f);
        TwoGround(f,"two_ground_spire",6,foot,1.83f,1.83f,x,.247f,3.021f,TwoDawnTile,TwoHotGold,8);
        float high=Math.Max(2.27f,HcCrown(c,m).Z+.61f);const float wide=1.13f;
        for(int k=0;k<4;k++){
            float a=k*1.5708f+.41f;var w=x*MathF.Cos(a)+face*MathF.Sin(a);int n=k;var post=f.Hub("Column seat",default);
            post.Animate=(p,t)=>{p.Node.Position=foot+w*wide-SZ*((high+.5f)*(1-Ease(t,.371f+.061f*n,.771f+.061f*n)+Ease(t,2.513f,2.883f)));p.Node.Basis=new Basis(SZ,1.3f*(1-Ease(t,.371f+.061f*n,.871f+.061f*n)));};
            TwoSolid(f,post,"Dawn column",Enumerable.Range(0,12).Select(j=>{float u=j/11f;return TwoRing(SZ*(high*u),x,face,.107f+.013f*MathF.Sin(j*2f),.107f+.013f*MathF.Sin(j*2f),8,u*4.3f);}).ToArray(),TwoDawnTile,Surface.Masonry,true);
            foreach(float z in new[]{.09f,high-.07f})TwoBlock(f,post,"Dawn cap",SZ*z,x,face,.197f,.093f,.197f,TwoDawnTile,Surface.Masonry,.05f);
        }
        // The roof comes down out of a round of light, with the bell already in it.
        var roof=f.Hub("Belfry roof",default);roof.StartAt=.771f;
        roof.Animate=(p,t)=>{t+=.771f;float v=Ease(t,1.217f,1.6f);p.Node.Position=foot+SZ*(high+1.67f*(1-v)*1.0f-.07f*Crest((t-1.6f)/.17f)-(high+3.1f)*Ease(t,2.513f,2.903f));p.Node.Basis=new Basis(SZ,2.1f*(1-v));p.Node.Scale=Vector3.One*Math.Max(.05f,Ease(t,.771f,1.171f));};
        Vector3[] R(float r,float z)=>TwoRing(SZ*z,x,face,r,r,8,.39f);
        TwoSolid(f,roof,"Belfry tile",[R(1.43f,.03f),R(1.51f,.11f),R(1.07f,.43f),R(.61f,.87f),R(.27f,1.47f),R(.05f,2.03f)],TwoDawnTile,Surface.Masonry);TwoSolid(f,roof,"Belfry ceiling",[R(1.41f,.02f),R(1.13f,.07f),R(.31f,.21f)],TwoDawnTile,Surface.Mint);
        for(int k=0;k<8;k++){float a=k*.7854f+.39f;var w=x*MathF.Cos(a)+face*MathF.Sin(a);TwoShard(f,roof,"Belfry fin",w*1.37f+SZ*.09f,w*1.67f+SZ*.57f,.097f,5,TwoHotGold,Surface.Bronze,.3f,0);}
        TwoShard(f,roof,"Belfry star",SZ*1.99f,SZ*2.51f,.131f,6,TwoHotGold,Surface.Mint,.4f,0);
        float Ring(float t){float v=t-1.6f,w=t-2.057f;float r=v>0?.41f*MathF.Exp(-3.1f*v)*MathF.Sin(v*13):0;if(caught&&w>0)r+=.67f*MathF.Exp(-2.7f*w)*MathF.Sin(w*13);return r;}
        var bell=On(f.Hub("Bell yoke",default),roof);bell.StartAt=.771f;bell.Animate=(p,t)=>{t+=.771f;p.Node.Position=SZ*.13f;p.Node.Basis=new Basis(face,Ring(t));};
        Vector3[] B(float r,float z)=>TwoRing(SZ*z,x,face,r,r,16);
        TwoSolid(f,bell,"Dawn bell",[B(.09f,-.03f),B(.21f,-.09f),B(.25f,-.27f),B(.31f,-.47f),B(.45f,-.61f),B(.39f,-.6f),B(.25f,-.43f)],TwoHotGold,Surface.Bronze,true);On(f.Ovoid("Bell tongue",-SZ*.61f,SZ,.19f,.25f,TwoCream,Surface.Mint),bell);
        Brief(f.Light("Seated",foot+SZ*high,4.1f,TwoDawnTile,Surface.Corona,.81f),1.571f,.381f,.3f);Brief(f.Light("First ring",foot+SZ*(high-.3f)+face*.3f,2.71f,TwoHotGold,Surface.Starburst,.83f),1.573f,.257f,.3f);Quake(c,1.6f,.029f,.13f);
        if(caught){
            int foe=TwoStudy!.Foes[0];var start=HcChest(c,foe);var stop=foot+SZ*(high-.41f)+(start-q).Normalized()*.9f;var d=(stop-start).Normalized();
            var blow=f.Hub("Caught blow",default);blow.StartAt=1.747f;SpUntil(blow,2.061f,0);blow.Animate=(p,t)=>{float u=Math.Clamp(t/.31f,0,1);p.Node.Position=start.Lerp(stop,u*u*(1.5f-.5f*u))+SZ*(.47f*Crest(u));p.Node.Basis=new Basis(d.Cross(SZ).Normalized(),t*15);};
            TwoShard(f,blow,"Caught shard",-d*.57f,d*.61f,.181f,4,TwoHarm,Surface.Mint,.55f,.3f);
            // The ring of the bell takes the blow across to the gargoyle.
            var a0=foot+SZ*(high-.3f);var a1=HcChest(c,own);for(int k=0;k<6;k++){float go=2.063f+.019f*k;var wave=f.Hub("Rung note",default);wave.StartAt=go;SpUntil(wave,go+.171f,0);wave.Animate=(p,t)=>{float u=Ease(t,0,.167f);p.Node.Position=a0.Lerp(a1,u)+SZ*(.51f*Crest(u));p.Node.Basis=new Basis(face,t*13);};TwoShard(f,wave,"Bell note",-x*.19f,x*.19f,.123f,5,TwoHotGold,Surface.Mint,.5f);}
            Brief(f.Light("Bell answers",a0+face*.4f,3.53f,TwoHotGold,Surface.Starburst,.89f),2.031f,.271f,.3f);FuryReaction(c,own,2.231f,.053f);HcBurst(c,HcWorld(own),2.231f,2.9f,9);Brief(f.Light("Blow taken",a1+face*.4f,2.57f,TwoHarm,Surface.Starburst,.83f),2.203f,.227f,.3f);
        }
        TwoCoat(f,"two_dawnbelfry",p=>p.Name is "Dawn column" or "Dawn cap"?0:p.Name=="Belfry tile"?1:p.Name=="Belfry ceiling"?2:p.Name=="Dawn bell"?3:-1,(p,s,t)=>{
            s.SetShaderParameter("rise",Ease(t,.671f,1.471f)*(1-.8f*Ease(t,2.413f,2.713f)));s.SetShaderParameter("ring",Math.Max(Ease(t,1.571f,1.6f)*(1-Ease(t,1.671f,2.003f)),caught?Ease(t,2.029f,2.057f)*(1-Ease(t,2.131f,2.571f)):0));
        });
        TwoStrip(f);
        return 1.267f;
    }

    // ── Night Quarry. Three blocks of nightstone fall on the foe. Each sheds more shell, and the last is only its core.
    float TwoNightstoneFall(Casting c)
    {
        c.Beats(.897f,1.279f,2.291f,3.161f);
        var f=DrillFloor(c,3.161f);int m=c.Marks[0];bool provoked=!TwoStudy!.Off;var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;
        SocketLight(f,TwoPalm(c),.007f,.371f,TwoCoreViolet);DenTrail(f,HcFoot(c,c.Who.Id)+SZ*.17f,foot+SZ*.17f,x*.33f,TwoCoreViolet,.093f,.241f,.87f);
        TwoGround(f,"two_ground_spire",7,foot,2.43f,1.97f,x,.261f,3.047f,TwoCoreViolet,TwoFoam,9);
        float[] ang=[2.67f,.47f,1.57f+3.1416f];float[] hits=[1.6f,1.81f,2.05f];var flat=(face with{Z=0}).Normalized();
        // The foe's defense, seen as one plate of light. It opens only for the last core and only under provocation.
        var plate=f.Hub("Plate seat",default);plate.StartAt=1.873f;SpUntil(plate,2.471f,0);var pw=(x*MathF.Cos(ang[2])*0+x*.83f+flat*.56f).Normalized();var pe=SZ.Cross(pw);
        for(int h=0;h<6;h++){
            float a=h*1.0472f;int n=h;var part=f.Hub("Plate part",default);part.StartAt=1.857f;SpUntil(part,2.467f,0);var o=pe*MathF.Cos(a+.52f)+SZ*MathF.Sin(a+.52f);
            part.Animate=(p,t)=>{t+=1.857f;float open=provoked?Ease(t,2.031f,2.093f):0;p.Node.Position=q+pw*.83f+o*(.71f*open)-SZ*(2.3f*Ease(t,2.213f,2.457f)*(provoked?1:0));p.Node.Basis=new Basis(pw,open*(.9f+.2f*n));p.Node.Scale=Vector3.One*Math.Max(.05f,Ease(t,1.857f,1.963f)*(1-.95f*Ease(t,2.297f,2.457f)));};
            Vector3 P(float r,float b)=>pe*(r*MathF.Cos(b))+SZ*(r*MathF.Sin(b));TwoCut(f,part,"Defense plate",[default,P(.77f,a),P(.77f,a+1.0472f)],pw*.1f,TwoGood,Surface.Mint,.03f);
        }
        for(int k=0;k<3;k++){
            float a=ang[k],hit=hits[k],lag=.083f*k;int n=k;bool core=k==2;var w=k==2?pw:(x*MathF.Cos(a)+flat*MathF.Sin(a)).Normalized();var hinge=SZ.Cross(w);var root=foot+w*(core?2.13f:1.67f);float tall=core?2.67f:2.31f+.2f*k;
            var block=f.Hub("Block "+k,default);SpUntil(block,2.991f,0);
            block.Animate=(p,t)=>{
                float up=Ease(t,.391f+lag,.857f+lag),back=.31f*Ease(t,.997f+lag,1.257f+lag),v=Math.Clamp((t-hit+.143f)/.143f,0,1),down=Ease(t,2.437f+.05f*n,2.893f+.05f*n);
                float stop=core?(provoked?1.17f:.83f):.77f;float fall=v*v*(back+stop)-(core?0:.41f*Ease(t,hit+.05f,hit+.291f));
                p.Node.Position=root-SZ*((tall+.5f)*(1-up)+(tall+.7f)*down)+w*(.17f*back);p.Node.Basis=new Basis(hinge,(hinge.Cross(SZ).Dot(w)>0?1:-1)*(back-fall)*(1-.8f*down));
            };
            Vector3[] C(float r,float z,float o)=>TwoRing(SZ*z+w*o,hinge,w,r,r*.77f,7,k*.7f+z*.05f);
            TwoSolid(f,block,"Moving core",[C(.07f,-.2f,0),C(.27f,.57f,0),C(.31f,tall*.57f,.02f),C(.21f,tall*.83f,0),C(.03f,tall*(core?1.03f:.96f),0)],TwoCoreViolet,Surface.Mint);
            // The shell is made of plates that crack loose. On the last block they are all gone before it falls.
            int plates=core?12:10;
            for(int j=0;j<plates;j++){
                int row=j/ (plates/2),i=j%(plates/2);float b=(i+.5f*row)*Mathf.Tau/(plates/2);var o=hinge*MathF.Cos(b)+w*(.77f*MathF.Sin(b));float z=tall*(.29f+.43f*row);bool sheds=core||(j%5)<(k==0?2:4);float go=core?1.431f+.029f*j:hit+.007f*j;int id=j;
                if(!sheds){TwoCut(f,block,"Night shell",[Q(-.29f,-.51f),Q(.27f,-.57f),Q(.33f,.09f),Q(.19f,.61f),Q(-.23f,.53f),Q(-.35f,.03f)],o*.21f,TwoLeadGrey.Darkened(.6f),Surface.Bark,.07f);continue;}
                var flake=f.Hub("Flake seat",default);SpUntil(flake,go+.531f,0);
                flake.Animate=(p,t)=>{
                    if(t<go){p.Node.Position=block.Node.Position;p.Node.Basis=block.Node.Basis;return;}
                    float v=t-go;p.Node.Position=block.Node.Position+(block.Node.Basis*(o*(v*2.9f)))+SZ*(1.3f*v-4.7f*v*v);p.Node.Basis=block.Node.Basis*new Basis(o,v*3f);
                };
                TwoCut(f,flake,"Night shell",[Q(-.29f,-.51f),Q(.27f,-.57f),Q(.33f,.09f),Q(.19f,.61f),Q(-.23f,.53f),Q(-.35f,.03f)],o*.21f,TwoLeadGrey.Darkened(.6f),Surface.Bark,.07f);
                Vector3 Q(float u,float h){var e=SZ.Cross(o).Normalized();return SZ*(z+h*tall*.41f)+o*.37f+e*(u*1.13f);}
            }
            FuryReaction(c,m,hit,core?.093f:.061f);HcBurst(c,HcWorld(m),hit,core?4.7f:3.5f,core?16:11);Quake(c,hit,core?.083f:.047f,core?.23f:.13f);
            Brief(f.Light("Stone falls",q+face*.4f,core?3.97f:2.83f,core&&!provoked?TwoGood:TwoCoreViolet,Surface.Starburst,.87f),hit-.029f,.241f,.3f);Slivers(f,q,hinge,core?2.13f:1.61f,core?17:11,core&&provoked?TwoFoam:TwoCoreViolet,hit+.007f,.13f);
        }
        TwoCoat(f,"two_nightstone",p=>p.Name=="Night shell"?0:p.Name=="Moving core"?1:p.Name=="Defense plate"?2:-1,(p,s,t)=>{
            s.SetShaderParameter("wake",Ease(t,.711f,1.313f)*(1-.7f*Ease(t,2.313f,2.713f)));s.SetShaderParameter("crack",Ease(t,1.071f,1.571f));s.SetShaderParameter("hit",hits.Max(h=>Ease(t,h-.029f,h)*(1-Ease(t,h+.041f,h+.171f))));
        });
        TwoStrip(f);
        return 1.279f;
    }
}
