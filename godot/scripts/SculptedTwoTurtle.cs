using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Reef Turtle. It is slow and the sea comes to it. Everything it calls is water that stands still, shell with a sky in
// it, or a light that belongs under the surface.
public partial class Valley
{
    static readonly Color TwoSea=new("2fb7b0"),TwoFoam=new("d6fff4"),TwoNacre=new("e6d3d6"),TwoUrchinHue=new("6a4bd8"),TwoWreck=new("8d7a58"),TwoRedCoral=new("ff4a3a"),TwoFloe=new("9fd8ee"),TwoSailGold=new("ffd58a"),TwoMoonHue=new("8f9bff");

    // ── Rend. A turtle's head of standing water with a beak of nacre. It bites the strength off and swallows it.
    float TwoTideBeak(Casting c)
    {
        c.Beats(.437f,.569f,1.041f,2.129f);
        var f=DrillFloor(c,2.129f);int m=c.Marks[0];bool held=!TwoStudy!.Miss;
        var d=TwoToward(c);var side=SZ.Cross(d);var face=HcCam(c);var x=SZ.Cross(face);var body=TwoBody(c);var q=HcChest(c,m)+SZ*.09f;
        SocketLight(f,TwoPalm(c),.283f,.519f,TwoSea);
        float toCam=MathF.Sign(d.Cross(face).Z);float Look(float t)=>toCam*(1.03f*(1-Ease(t,.601f,.763f))+.41f*Ease(t,.601f,.763f)+.57f*Ease(t,.931f,1.177f));
        var head=f.Hub("Head",default);SpUntil(head,1.531f,0);
        head.Animate=(p,t)=>{
            p.Node.Position=(body()+d*.7f+SZ*.93f).Lerp(q-d*1.01f+SZ*.13f,Ease(t,.597f,.78f)*(1-Ease(t,1.021f,1.317f)));
            p.Node.Basis=new Basis(SZ,Look(t))*new Basis(side,.21f*Crest((t-.61f)/.2f)-.27f*Crest((t-.79f)/.27f));p.Node.Scale=Vector3.One*Math.Max(.001f,Ease(t,.291f,.451f)*(1-Ease(t,1.337f,1.517f)));
        };
        TwoSolid(f,head,"Water skull",[TwoRing(-d*1.03f-SZ*.31f,side,SZ,.23f,.23f,14),TwoRing(-d*.67f-SZ*.17f,side,SZ,.37f,.37f,14),TwoRing(-d*.27f+SZ*.07f,side,SZ,.47f,.45f,14),TwoRing(d*.13f+SZ*.13f,side,SZ,.49f,.45f,14),TwoRing(d*.47f+SZ*.09f,side,SZ,.39f,.33f,14),TwoRing(d*.67f+SZ*.07f,side,SZ,.23f,.21f,14)],TwoSea,Surface.Mint,true);
        TwoPart(f,head,"Nacre beak",TwoSmooth(10,d*.31f+SZ*.41f,d*.73f+SZ*.31f,d*1.01f+SZ*.03f,d*.97f-SZ*.27f),side,'F',.331f,TwoNacre,Surface.Ivory);
        for(int k=0;k<3;k++)TwoPart(f,head,"Nacre brow",[-d*(.05f+.23f*k)+SZ*.47f,-d*(.17f+.25f*k)+SZ*(.69f-.05f*k),-d*(.37f+.25f*k)+SZ*(.73f-.07f*k)],side,'F',.113f,TwoNacre,Surface.Ivory);
        var jaw=On(f.Hub("Jaw",default),head);
        jaw.Animate=(p,t)=>{p.Node.Position=d*.03f-SZ*.17f;p.Node.Basis=new Basis(side,.17f+.67f*Ease(t,.413f,.607f)-.79f*Ease(t,.713f,.78f)+.21f*Ease(t,.983f,1.151f));};
        TwoSolid(f,jaw,"Water jaw",[TwoRing(-d*.11f,side,SZ,.33f,.17f,12),TwoRing(d*.31f-SZ*.07f,side,SZ,.31f,.171f,12),TwoRing(d*.61f-SZ*.03f,side,SZ,.17f,.11f,12)],TwoSea,Surface.Mint,true);
        TwoPart(f,jaw,"Nacre beak",[d*.37f-SZ*.05f,d*.67f-SZ*.03f,d*.83f+SZ*.13f],side,'F',.231f,TwoNacre,Surface.Ivory);
        foreach(int s in new[]{-1,1})On(f.Ovoid("Old eye",d*.25f+side*s*.41f+SZ*.23f,side,.19f,.17f,TwoGold,Surface.Mint),head);
        // Five embers are the foe's strength. They are bitten off at the hit and go down inside the water.
        for(int k=0;k<5;k++){
            float a=k*Mathf.Tau/5;int n=k;var ember=f.Hub("Strength",default);SpUntil(ember,held?.823f+.013f*k:1.631f+.021f*k,0);
            ember.Animate=(p,t)=>{var ring=q+(x*MathF.Cos(a+t*2.3f)+SZ*MathF.Sin(a+t*2.3f))*.61f+face*.41f;p.Node.Position=held?ring.Lerp(q-d*.31f,Ease(t,.747f,.819f+.013f*n)):ring;p.Node.Basis=new Basis(face,t*3+n);p.Node.Scale=Vector3.One*Math.Max(.001f,Ease(t,.411f+.027f*n,.531f+.027f*n)*(held?1:1-Ease(t,1.451f+.021f*n,1.627f+.021f*n)));};
            TwoShard(f,ember,"Red strength",-SZ*.21f,SZ*.23f,.111f,5,TwoHarm,Surface.Mint);
        }
        FuryReaction(c,m,.78f,.053f);HcBurst(c,HcWorld(m),.78f,3.1f,9);Brief(f.Light("Bite",q+face*.3f,2.77f,TwoFoam,Surface.Starburst,.87f),.751f,.233f,.3f);
        Slivers(f,q,x,1.7f,13,TwoFoam,.787f,.12f);
        TwoCoat(f,"two_tidebeak",p=>p.Name.StartsWith("Water")?0:p.Name.StartsWith("Nacre")?1:p.Name=="Old eye"?2:-1,(p,s,t)=>{
            s.SetShaderParameter("way",d);s.SetShaderParameter("gulp",held&&t>.803f?.61f-1.9f*Ease(t,.803f,1.253f):-9f);s.SetShaderParameter("bite",Ease(t,.751f,.78f)*(1-Ease(t,.831f,1.063f)));
        });
        TwoStrip(f);
        return .569f;
    }

    // ── Shell Guard. Plates of an ancient shell leave the turtle one by one and close over the whole party as a sky.
    float TwoStarShell(Casting c)
    {
        c.Beats(.671f,.873f,1.571f,2.759f);
        var f=DrillFloor(c,2.759f);var face=HcCam(c);var x=SZ.Cross(face);var home=HcChest(c,c.Who.Id);
        var mid=c.Marks.Select(m=>HcFoot(c,m)).Aggregate(Vector3.Zero,(a,b)=>a+b)/c.Marks.Length;mid.Z=0;
        SocketLight(f,TwoPalm(c),.007f,.341f,TwoSea);
        var spots=new List<(float Polar,float Around)>{(0,0)};for(int k=0;k<6;k++)spots.Add((.51f,k*1.0472f));for(int k=0;k<12;k++)spots.Add((.97f,k*.5236f+.26f));
        int n=0;
        foreach(var (pol,ar) in spots){
            var w=x*MathF.Cos(ar)+face*MathF.Sin(ar);if(pol>.9f&&w.Dot(face)>-.2f)continue;   // the front stays open so the party can be seen
            var up=(w*MathF.Sin(pol)+SZ*MathF.Cos(pol)).Normalized();var seat=mid+SZ*.67f+(x*w.Dot(x)*1.31f+face*w.Dot(face)*.87f)*MathF.Sin(pol)*2.77f+SZ*MathF.Cos(pol)*2.71f;
            int i=n++;float go=.143f+.029f*i,land=go+.337f,leave=1.837f+.019f*i;var e1=up.Cross(Math.Abs(up.Z)>.97f?x:SZ).Normalized();var e2=up.Cross(e1);
            var scute=f.Hub("Scute seat",default);scute.StartAt=go;SpUntil(scute,leave+.391f,0);
            scute.Animate=(p,t)=>{t+=go;float u=Ease(t,go,land)-Ease(t,leave,leave+.387f);
                p.Node.Position=(home+SZ*.31f).Lerp(seat+up*(.31f*(1-Ease(t,.957f,1.05f))-.07f*Crest((t-1.05f)/.31f)),u)+SZ*(.71f*Crest(u));p.Node.Basis=new Basis(w.LengthSquared()>0?w:x,(1-u)*4.7f).Scaled(Vector3.One*Math.Max(.05f,.13f+.87f*u));};
            Vector3[] Hex(float r,float z)=>Enumerable.Range(0,6).Select(k=>e1*(r*MathF.Cos(k*1.0472f))+e2*(r*MathF.Sin(k*1.0472f))+up*z).ToArray();
            TwoSolid(f,scute,$"Scute {i:00}",[Hex(.71f,-.05f),Hex(.79f,.01f),Hex(.77f,.07f),Hex(.51f,.17f),Hex(.27f,.21f)],TwoSea,Surface.Mint);
            TwoSolid(f,scute,"Gold rim",[Hex(.77f,-.09f),Hex(.85f,-.05f),Hex(.85f,.03f),Hex(.79f,.05f)],TwoGold,Surface.Bronze);
        }
        Brief(f.Light("Closed",mid+SZ*3.1f,5.1f,TwoFoam,Surface.Corona,.79f),1.023f,.371f,.3f);
        foreach(int m in c.Marks){
            var q=HcChest(c,m);
            // Each ally keeps one small plate of the same shell in front of the heart.
            var own=f.Hub("Own plate",default);own.StartAt=1.05f;SpUntil(own,2.531f,0);own.Animate=(p,t)=>{p.Node.Position=(mid+SZ*3.1f).Lerp(q+face*.67f,Ease(t,0,.171f));p.Node.Basis=new Basis(SZ,MathF.Sin(t*2)*.23f);p.Node.Scale=Vector3.One*Math.Max(.05f,Ease(t,0,.151f)*(1-Ease(t,1.311f,1.477f)));};
            Vector3[] Hex(float r,float z)=>Enumerable.Range(0,6).Select(k=>x*(r*MathF.Cos(k*1.0472f))+SZ*(r*MathF.Sin(k*1.0472f))+face*z).ToArray();
            TwoSolid(f,own,"Scute 07",[Hex(.41f,-.04f),Hex(.47f,.01f),Hex(.45f,.05f),Hex(.27f,.13f),Hex(.13f,.15f)],TwoSea,Surface.Mint);
            Brief(f.Light("Plated",q+face*.5f,1.91f,TwoSea,Surface.Corona,.71f),1.193f,.291f,.3f);
        }
        TwoCoat(f,"two_starshell",p=>p.Name.StartsWith("Scute 0")||p.Name.StartsWith("Scute 1")?0:p.Name=="Gold rim"?1:-1,(p,s,t)=>{
            s.SetShaderParameter("id",p.Name.StartsWith("Scute")?float.Parse(p.Name[^2..]):0);s.SetShaderParameter("wake",Ease(t,.571f,1.023f));s.SetShaderParameter("ward",Ease(t,1.011f,1.05f)*(1-.77f*Ease(t,1.153f,1.613f)));
        });
        TwoStrip(f);
        return .873f;
    }

    // ── Guard. A pool opens under each ally and an urchin puts its spines up round them, all leaning at the foe.
    float TwoUrchinWatch(Casting c)
    {
        c.Beats(.673f,.857f,1.531f,2.713f);
        var f=DrillFloor(c,2.713f);var face=HcCam(c);var x=SZ.Cross(face);var home=HcFoot(c,c.Who.Id);
        SocketLight(f,TwoPalm(c),.007f,.311f,TwoSea);
        int a0=0;
        foreach(int m in c.Marks){
            int n=a0++;float lag=.031f*n;var p0=HcFoot(c,m);p0.Z=0;var q=HcChest(c,m);bool self=m==c.Who.Id;float wide=self?1.31f:1.03f;
            if(!self)DenTrail(f,home+SZ*.16f,p0+SZ*.16f,face*.27f,TwoSea,.063f,.157f,.71f);
            TwoGround(f,"two_ground_reef",0,p0,wide*1.23f,wide*1.23f,x,.197f+lag,2.601f,TwoSea,TwoFoam,6);
            for(int k=0;k<15;k++){
                float a=k*Mathf.Tau/15+.2f*n;var w=x*MathF.Cos(a)+face*MathF.Sin(a);bool front=MathF.Sin(a)>.17f;float tall=(front?.93f:1.91f)*(.87f+.13f*(k%3))*(self?1.1f:1);int i=k;
                var spine=f.Hub("Spine foot",default);var axis=SZ.Cross(w);
                spine.Animate=(p,t)=>{
                    float up=Ease(t,.391f+lag+.013f*i,.721f+lag+.013f*i),down=Ease(t,2.103f+lag+.011f*i,2.401f+lag+.011f*i);
                    p.Node.Position=p0+w*wide*.81f-SZ*(tall+.21f)*(1-up+down);p.Node.Basis=new Basis(axis,.27f+.23f*Ease(t,.957f,1.05f)-.09f*Crest((t-1.05f)/.27f)+.031f*MathF.Sin(t*5+i));
                };
                TwoPart(f,spine,"Spine",[-SZ*.13f,SZ*tall*.47f+w*.03f,SZ*tall],w,'F',.089f,TwoUrchinHue,Surface.Mint);
            }
            var test=f.Hub("Urchin",default);test.Animate=(p,t)=>p.Node.Position=p0-SZ*(.67f*(1-Ease(t,.317f+lag,.571f+lag))+.71f*Ease(t,2.253f+lag,2.507f+lag));
            // The body of the urchin is the ring its spines stand on.
            TwoSolid(f,test,"Urchin body",[TwoRing(-SZ*.1f,x,face,wide*.97f,wide*.97f,20),TwoRing(SZ*.13f,x,face,wide*.93f,wide*.93f,20),TwoRing(SZ*.21f,x,face,wide*.81f,wide*.81f,20),TwoRing(SZ*.13f,x,face,wide*.69f,wide*.69f,20),TwoRing(-SZ*.1f,x,face,wide*.65f,wide*.65f,20)],TwoUrchinHue,Surface.Bark,true);
            Brief(f.Light("Spines set",q,3.1f,TwoFoam,Surface.Corona,.73f),1.023f,.331f,.3f);
        }
        TwoCoat(f,"two_urchin",p=>p.Name=="Spine"?0:p.Name=="Urchin body"?1:-1,(p,s,t)=>{
            s.SetShaderParameter("run",-.2f+1.2f*Ease(t,.697f,1.041f));s.SetShaderParameter("hold",Ease(t,1.023f,1.071f)*(1-Ease(t,1.953f,2.217f)));
        });
        TwoStrip(f);
        return .857f;
    }

    // ── Reef Rush. The figurehead of a drowned ship comes up on a swell, strikes the foe and is drawn back under.
    float TwoDrownedProw(Casting c)
    {
        c.Beats(.571f,.791f,1.431f,2.637f);
        var f=DrillFloor(c,2.637f);int m=c.Marks[0];
        var d=TwoToward(c);var side=SZ.Cross(d);var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);foot.Z=0;var q=HcChest(c,m);
        // The swell crosses in front of the camera so that the carved head is seen from the side.
        var run=(x*.93f-face*.13f).Normalized();var across=SZ.Cross(run);var begin=foot-run*4.71f;var stop=foot-run*1.03f;
        SocketLight(f,TwoPalm(c),.283f,.547f,TwoSea);
        TwoGround(f,"two_ground_reef",1,(begin+foot)*.5f+run*.2f,3.01f,1.07f,run,.091f,2.493f,TwoSea,TwoFoam,0,(s,t)=>s.SetShaderParameter("run",.29f+.83f*Ease(t,.413f,.98f)));
        var swell=f.Hub("Swell bed",default);
        float Way(float t)=>MathF.Pow(Math.Clamp((t-.513f)/.467f,0,1),1.7f)-.43f*Ease(t,1.213f,1.971f);
        swell.Animate=(p,t)=>{
            float up=Ease(t,.137f,.531f),down=Ease(t,1.813f,2.331f);p.Node.Position=begin.Lerp(stop,Way(t))-SZ*(2.9f*(1-up)+3.1f*down)+SZ*.07f*MathF.Sin(t*7);
            p.Node.Basis=new Basis(across,-.21f*Crest((t-.63f)/.33f)+.27f*Crest((t-.98f)/.31f)+.31f*down);
        };
        TwoSolid(f,swell,"Swell",[TwoRing(-run*1.61f-SZ*.1f,across,SZ,.31f,.11f,14),TwoRing(-run*1.01f,across,SZ,.81f,.41f,14),TwoRing(-run*.31f+SZ*.05f,across,SZ,1.01f,.63f,14),TwoRing(run*.29f+SZ*.09f,across,SZ,.83f,.69f,14),TwoRing(run*.71f+SZ*.23f,across,SZ,.51f,.47f,14),TwoRing(run*.93f+SZ*.41f,across,SZ,.21f,.17f,14)],TwoSea,Surface.Mint,true);
        // Bow planks, then the neck, then the head with its crest and tusk.
        foreach(int s in new[]{-1,1})for(int k=0;k<4;k++)TwoPart(f,swell,"Wreck plank",TwoSmooth(8,-run*1.21f+across*s*(.71f-.05f*k)+SZ*(.41f+.23f*k),-run*.41f+across*s*(.57f-.03f*k)+SZ*(.47f+.25f*k),run*.33f+across*s*.09f+SZ*(.57f+.27f*k)),across,'P',.141f,TwoWreck.Darkened(.06f*(k%2)),Surface.Plank);
        TwoPart(f,swell,"Wreck neck",TwoSmooth(14,-run*.21f+SZ*.51f,run*.41f+SZ*1.07f,run*.37f+SZ*1.67f,run*.21f+SZ*2.13f,run*.47f+SZ*2.51f),across,'J',.331f,TwoWreck,Surface.Bark);
        TwoPart(f,swell,"Wreck head",TwoSmooth(8,run*.17f+SZ*2.43f,run*.61f+SZ*2.57f,run*1.07f+SZ*2.31f,run*1.33f+SZ*2.11f),across,'J',.271f,TwoWreck,Surface.Bark);
        TwoPart(f,swell,"Wreck jaw",[run*.53f+SZ*2.23f,run*.87f+SZ*2.05f,run*1.13f+SZ*1.93f],across,'J',.131f,TwoWreck.Darkened(.1f),Surface.Bark);
        TwoPart(f,swell,"Wreck tusk",TwoSmooth(8,run*.97f+SZ*2.43f,run*1.41f+SZ*2.57f,run*1.77f+SZ*2.91f),across,'F',.119f,TwoNacre,Surface.Ivory);
        for(int k=0;k<6;k++){float u=k/5f;var root=(run*.37f+SZ*1.31f).Lerp(run*.31f+SZ*2.67f,u)-run*(.13f+.17f*MathF.Sin(u*3));TwoPart(f,swell,"Wreck crest",[root,root-run*.31f+SZ*.13f,root-run*.61f+SZ*.37f],across,'F',.113f,TwoWreck.Lightened(.05f),Surface.Bark);}
        foreach(int s in new[]{-1,1})On(f.Ovoid("Name light",run*.67f+across*s*.23f+SZ*2.57f,across,.17f,.15f,TwoSea,Surface.Mint),swell);
        FuryReaction(c,m,.98f,.081f);HcBurst(c,HcWorld(m),.98f,4.3f,13);Quake(c,.98f,.063f,.17f);
        Brief(f.Light("Struck",q+face*.4f,3.61f,TwoFoam,Surface.Starburst,.89f),.949f,.257f,.3f);Slivers(f,q-run*.3f,across,2.07f,19,TwoFoam,.987f,.17f);
        TwoDrawn(f,c,m,.991f,.6f,.35f,TwoTide,()=>HcChest(c,c.Who.Id),.371f);
        TwoCoat(f,"two_prow",p=>p.Name.StartsWith("Wreck")?0:p.Name=="Swell"?1:p.Name=="Name light"?2:-1,(p,s,t)=>{
            s.SetShaderParameter("wake",Ease(t,.411f,.857f)*(1-.8f*Ease(t,1.413f,1.913f)));s.SetShaderParameter("hit",Ease(t,.951f,.98f)*(1-Ease(t,1.031f,1.271f)));
        });
        TwoStrip(f);
        return .791f;
    }

    // A living branch. The caller gives the root, the way up and the size. Used only by Red Reef.
    static void TwoCoralBranch(Sculpt f,Piece hub,Vector3 root,Vector3 way,Vector3 flat,float size,int seed)
    {
        var s=way.Cross(flat).Normalized();float b=.13f*MathF.Sin(seed*2.3f);
        var line=TwoSmooth(8,root,root+way*size*.37f+s*b*size,root+way*size*.71f-s*b*size,root+way*size);TwoPart(f,hub,"Coral",line,flat,'V',.121f*size,TwoRedCoral,Surface.Bark);
        On(f.Ovoid("Coral bud",line[^1],way,.17f*size,.23f*size,TwoRedCoral,Surface.Mint),hub);
        for(int k=0;k<4;k++){
            int side=k%2*2-1;var at=line[2+k];var go=(way*.71f+s*side*(.83f-.07f*k)+flat*.31f*MathF.Sin(seed+k*1.7f)).Normalized();float len=size*(.53f-.07f*k);
            TwoPart(f,hub,"Coral",[at,at+go*len*.5f+way*len*.07f,at+go*len+way*len*.23f],flat,'V',.079f*size,TwoRedCoral,Surface.Bark);
            On(f.Ovoid("Coral bud",at+go*len+way*len*.23f,way,.13f*size,.17f*size,TwoRedCoral,Surface.Mint),hub);
        }
    }
    // ── Red Reef. The lawn splits like a coral and the coral itself comes up through the split and shuts on the foe.
    float TwoRedReef(Casting c)
    {
        c.Beats(.937f,1.273f,2.153f,3.119f);
        var f=DrillFloor(c,3.119f);int m=c.Marks[0],own=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);foot.Z=0;var home=HcFoot(c,own);home.Z=0;var q=HcChest(c,m);var d=((foot-home) with{Z=0}).Normalized();
        SocketLight(f,TwoPalm(c),.007f,.373f,TwoRedCoral);
        TwoGround(f,"two_ground_reef",2,home,1.51f,1.51f,x,.131f,3.007f,TwoRedCoral,TwoHotGold,5);TwoGround(f,"two_ground_reef",2,foot,2.03f,2.03f,x,.671f,3.007f,TwoRedCoral,TwoHotGold,8);
        void Grow(Vector3 at,Vector3 way,float size,int seed,float from,float until,float close=0){
            var axis=SZ.Cross((way with{Z=0}).Normalized());var hub=f.Hub("Coral root",default);
            hub.Animate=(p,t)=>{float up=Ease(t,from,from+.271f),down=Ease(t,until,until+.337f);p.Node.Position=at-way*(size*1.13f)*(1-up+down);p.Node.Basis=new Basis(axis,-close*(Ease(t,1.437f,1.6f)-Ease(t,until-.2f,until)));};
            TwoCoralBranch(f,hub,-way*.1f,way,(way.Cross(x)).Normalized(),size,seed);
        }
        // Small corals mark the way from the turtle to the foe. Each has its own small split.
        for(int k=1;k<5;k++){var at=home.Lerp(foot,k/5f)+x*.21f*MathF.Sin(k*2.1f);float go=.473f+.083f*k;TwoGround(f,"two_ground_reef",2,at,.61f,.61f,x,go,2.337f+.05f*k,TwoRedCoral,TwoHotGold,3);Grow(at,(SZ+d*.31f).Normalized(),.61f+.05f*k,k,go+.03f,1.931f+.05f*k);}
        for(int k=0;k<7;k++){
            float a=k*Mathf.Tau/7+.3f;var w=x*MathF.Cos(a)+face*MathF.Sin(a);bool front=MathF.Sin(a)>.3f;Grow(foot+w*1.13f,(SZ*1.31f+w*.57f).Normalized(),front?1.13f:2.21f,k+11,.911f+.031f*k,2.391f+.023f*k,.71f);
        }
        // The turtle puts on a collar of the same coral.
        for(int k=0;k<6;k++){float a=k*Mathf.Tau/6;var w=x*MathF.Cos(a)+face*MathF.Sin(a);bool front=MathF.Sin(a)>.3f;Grow(home+w*1.11f,(SZ+w*.71f).Normalized(),front?.67f:1.11f,k+31,.337f+.041f*k,2.471f+.02f*k);}
        FuryReaction(c,m,1.6f,.093f);HcBurst(c,HcWorld(m),1.6f,4.5f,15);Quake(c,1.6f,.063f,.19f);
        Brief(f.Light("Shut",q+face*.6f,3.97f,TwoRedCoral,Surface.Starburst,.89f),1.569f,.267f,.3f);Slivers(f,q+face*.2f,x,1.97f,15,TwoRedCoral,1.607f,.15f);
        TwoCoat(f,"two_redreef",p=>p.Name=="Coral"?0:p.Name=="Coral bud"?1:-1,(p,s,t)=>{
            s.SetShaderParameter("flash",-.3f+1.6f*((t*1.31f)%1f));s.SetShaderParameter("dull",Ease(t,2.071f,2.471f));
        });
        TwoStrip(f);
        return 1.273f;
    }

    // ── Ice Shelf. A shelf of ice with the northern lights in it rears up behind the line, falls and freezes what it hits.
    float TwoAuroraFloe(Casting c)
    {
        c.Beats(.891f,1.273f,2.191f,3.167f);
        var f=DrillFloor(c,3.167f);int own=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var feet=c.Marks.Select(m=>HcFoot(c,m)).ToArray();var goal=feet.Aggregate(Vector3.Zero,(a,b)=>a+b)/feet.Length;goal.Z=0;
        var home=HcFoot(c,own);var d=((goal-home) with{Z=0}).Normalized();var line=c.Marks.Length>1?((feet[1]-feet[0]) with{Z=0}).Normalized():x;var back=SZ.Cross(line);if(back.Dot(face)>0)back=-back;
        SocketLight(f,TwoPalm(c),.007f,.383f,TwoFloe);DenTrail(f,home+SZ*.16f,goal+SZ*.16f,x*.41f,TwoFloe,.091f,.247f,.93f);
        TwoGround(f,"two_ground_reef",3,goal+back*.51f,3.01f,1.97f,line,.283f,3.053f,TwoFloe,TwoFoam,9);
        var hinge=goal+back*1.41f;var shelf=f.Hub("Shelf",default);SpUntil(shelf,1.607f,0);
        shelf.Animate=(p,t)=>{p.Node.Position=hinge-SZ*3.6f*(1-Ease(t,.411f,.993f));p.Node.Basis=new Basis(line,(back.Cross(SZ).Dot(line)>0?1:-1)*(.13f-.11f*Crest((t-1.15f)/.3f)-1.61f*MathF.Pow(Math.Clamp((t-1.273f)/.327f,0,1),2)));};
        Vector3 E(float a,float z,float b)=>line*a+SZ*z+back*b;
        Vector3[] Face(float b,float s)=>[E(-1.97f*s,-.6f,b),E(1.91f*s,-.6f,b),E(2.13f*s,.71f*s,b),E(1.71f*s,1.83f*s,b),E(.93f*s,2.27f*s,b),E(.11f*s,2.03f*s,b),E(-.83f*s,2.53f*s,b),E(-1.67f*s,1.97f*s,b),E(-2.17f*s,.83f*s,b)];
        TwoSolid(f,shelf,"Shelf ice",[Face(-.23f,.93f),Face(-.13f,1),Face(.17f,1),Face(.31f,.91f)],TwoFloe,Surface.Mint);
        for(int k=0;k<5;k++)TwoShard(f,shelf,"Shelf ice",E(-1.6f+.8f*k,1.6f+.2f*(k%2),0),E(-1.67f+.83f*k,2.53f+.31f*(k%2),.05f),.23f,5,TwoFloe,Surface.Mint);
        // It breaks where it lands. The pieces ride the dark water a moment and go under.
        for(int k=0;k<9;k++){
            int n=k;var seat=goal+line*(-1.71f+.86f*(k%5))-back*(.93f-.97f*(k/5))+SZ*.1f;var piece=f.Hub("Loose ice",default);piece.StartAt=1.6f;
            piece.Animate=(p,t)=>{t+=1.6f;float down=Ease(t,2.271f+.037f*n,2.713f+.037f*n);p.Node.Position=seat+SZ*(.31f*Crest((t-1.6f)/.31f)+.05f*MathF.Sin(t*4+n)-.97f*down);p.Node.Basis=new Basis(line,.13f*MathF.Sin(t*3+n)+.7f*down)*new Basis(SZ,.7f*n);};
            float r=.47f+.09f*(k%3);TwoSolid(f,piece,"Loose floe",[TwoRing(-SZ*.17f,x,face,r*.8f,r*.7f,6),TwoRing(SZ*.03f,x,face,r,r*.87f,6),TwoRing(SZ*.13f,x,face,r*.93f,r*.8f,6)],TwoFloe,Surface.Mint);
        }
        int got=0;
        foreach(int m in c.Marks){
            bool froze=!TwoStudy!.Miss||m!=c.Marks[0];var q=HcChest(c,m);var p0=HcFoot(c,m);p0.Z=0;
            FuryReaction(c,m,1.6f,.071f);HcBurst(c,HcWorld(m),1.6f,3.9f,12);Brief(f.Light("Fallen ice",q+face*.4f,3.21f,TwoFloe,Surface.Starburst,.89f),1.571f,.257f,.3f);Slivers(f,q,x,1.83f,11,TwoFoam,1.607f,.15f);
            if(!froze)continue;got++;
            for(int k=0;k<9;k++){
                // A stand of ice shuts round the foe out of the same water.
                float a=k*Mathf.Tau/9;var w=x*MathF.Cos(a)+face*MathF.Sin(a);bool front=MathF.Sin(a)>.2f;float tall=(front?.87f:1.77f)+.17f*(k%3);int n=k;var stand=f.Hub("Stand",default);
                stand.Animate=(p,t)=>{p.Node.Position=p0+w*.67f-SZ*(tall+.31f)*(1-Ease(t,1.613f+.007f*n,1.751f+.007f*n)+Ease(t,2.413f+.011f*n,2.731f+.011f*n));};
                TwoShard(f,stand,"Stand ice",-SZ*.2f,SZ*tall-w*.21f,.271f,5,TwoFloe,Surface.Mint,.57f);
            }
        }
        Quake(c,1.6f,.089f,.27f);
        for(int k=0;k<got*2;k++){float go=1.697f+.047f*k;var a0=HcChest(c,c.Marks[k%c.Marks.Length]);var bead=f.Ovoid("Cold time",a0,SZ,.23f,.29f,TwoTide.Lightened(.2f),Surface.Mint);bead.StartAt=go;SpUntil(bead,go+.337f,0);var to=HcChest(c,own);bead.Animate=(p,t)=>{float u=Ease(t,0,.331f);p.Node.Position=a0.Lerp(to,u)+SZ*(1.07f*Crest(u));};}
        TwoCoat(f,"two_aurorafloe",p=>p.Name is "Shelf ice" or "Loose floe" or "Stand ice"?0:-1,(p,s,t)=>{
            s.SetShaderParameter("wake",Ease(t,.671f,1.273f)*(1-.5f*Ease(t,1.671f,2.471f)));s.SetShaderParameter("hold",p.Name=="Stand ice"?Ease(t,1.613f,1.771f)*(1-Ease(t,2.253f,2.471f)):0);
        });
        TwoStrip(f);
        return 1.273f;
    }

    // ── Shell Ram. A shell with a light in every room rolls into the foe. If it breaks a shield the cold inside gets in.
    float TwoRoomShell(Casting c)
    {
        c.Beats(.731f,1.017f,1.811f,2.957f);
        var f=DrillFloor(c,2.957f);int m=c.Marks[0];bool warded=!TwoStudy!.Off;var d=TwoToward(c);var face=HcCam(c);var x=SZ.Cross(face);var body=TwoBody(c);var q=HcChest(c,m);var foot=HcFoot(c,m);foot.Z=0;
        SocketLight(f,TwoPalm(c),.283f,.673f,TwoSea);
        // It rolls in from the side so the whole spiral faces the camera.
        var roll=(x*.97f-face*.1f).Normalized();var axle=SZ.Cross(roll);const float big=1.03f;var start=foot-roll*4.03f+SZ*big+face*.41f;var strike=foot-roll*1.31f+SZ*(big+.07f)+face*.21f;var after=foot-roll*2.71f+SZ*big+face*.51f;
        var shell=f.Hub("Shell",default);SpUntil(shell,2.431f,0);
        Vector3 At(float t){
            if(t<1.017f)return (body()+SZ*1.1f).Lerp(start,Ease(t,.301f,.687f))-roll*.31f*Ease(t,.823f,1.017f);
            if(t<1.2f)return (start-roll*.31f).Lerp(strike,MathF.Pow((t-1.017f)/.183f,1.5f));
            float u=Ease(t,1.2f,1.571f);var rest=strike.Lerp(after,u)+SZ*(.71f*Crest(u));return rest.Lerp(HcChest(c,c.Who.Id)+SZ*.4f,Ease(t,2.013f,2.413f))+SZ*(.61f*Crest(Ease(t,2.013f,2.413f)));
        }
        shell.Animate=(p,t)=>{p.Node.Position=At(t);p.Node.Basis=new Basis(axle,-(9f*(1-Ease(t,.301f,.741f))*0+5.7f*Ease(t,.801f,1.2f)*-1)*-1-2.3f*Ease(t,1.2f,1.571f)*-1+.0f);p.Node.Scale=Vector3.One*Math.Max(.001f,Ease(t,.291f,.637f)*(1-.87f*Ease(t,2.151f,2.417f)));};
        var spiral=new List<Vector3>();for(int k=0;k<=46;k++){float a=k/46f*14.2f,r=1.01f*MathF.Exp(-.171f*a);spiral.Add(roll*(r*.79f*MathF.Cos(a+.6f))-SZ*(r*.79f*MathF.Sin(a+.6f))+axle*.0f);}
        TwoPart(f,shell,"Room shell",spiral.ToArray(),axle,'F',.451f,TwoMoonHue,Surface.Mint);
        if(warded){
            // The foe's shield, seen as panes of still water. All of them go when the shell arrives.
            var centre=foot+SZ*.97f;int i=0;
            for(int r=0;r<3;r++)for(int k=0;k<(r==2?1:6);k++){
                float pol=r==0?1.31f:r==1?.67f:0,a=k*1.0472f+.52f*r;var up=((x*MathF.Cos(a)+face*MathF.Sin(a))*MathF.Sin(pol)+SZ*MathF.Cos(pol)).Normalized();var e1=up.Cross(Math.Abs(up.Z)>.97f?x:SZ).Normalized();var e2=up.Cross(e1);int n=i++;var seat=centre+up*1.21f;
                var pane=f.Hub("Pane seat",default);SpUntil(pane,1.613f+.011f*n,0);var fly=(up+roll*.71f).Normalized();
                pane.Animate=(p,t)=>{float v=Math.Max(0,t-1.179f);p.Node.Position=seat+fly*v*3.7f-SZ*3.3f*v*v;p.Node.Basis=new Basis(e1,v*7f*(n%2*2-1));p.Node.Scale=Vector3.One*Math.Max(.001f,Ease(t,.031f+.011f*n,.191f+.011f*n)*(1-Ease(t,1.451f,1.607f+.011f*n)));};
                Vector3[] Hex(float rr,float z)=>Enumerable.Range(0,6).Select(j=>e1*(rr*MathF.Cos(j*1.0472f))+e2*(rr*MathF.Sin(j*1.0472f))+up*z).ToArray();
                TwoSolid(f,pane,"Water pane",[Hex(.57f,-.03f),Hex(.63f,0),Hex(.57f,.03f)],TwoTide,Surface.Mint);
            }
            TwoGround(f,"two_ground_reef",3,foot,1.41f,1.41f,x,1.213f,2.813f,TwoFloe,TwoFoam,6);
            for(int k=0;k<9;k++){
                float a=k*Mathf.Tau/9;var w=x*MathF.Cos(a)+face*MathF.Sin(a);bool front=MathF.Sin(a)>.2f;float tall=(front?.81f:1.71f)+.15f*(k%3);int n=k;var stand=f.Hub("Stand",default);
                stand.Animate=(p,t)=>{p.Node.Position=foot+w*.71f-SZ*(tall+.31f)*(1-Ease(t,1.301f+.013f*n,1.497f+.013f*n)+Ease(t,2.213f+.011f*n,2.531f+.011f*n));};
                TwoShard(f,stand,"Cold stand",-SZ*.2f,SZ*tall+w*.17f,.241f,5,TwoFloe,Surface.Mint,.5f);
            }
        }
        FuryReaction(c,m,1.2f,.113f);HcBurst(c,HcWorld(m),1.2f,warded?5.1f:4.3f,warded?17:12);Quake(c,1.2f,.079f,.19f);
        Brief(f.Light("Rammed",q+face*.6f,warded?4.5f:3.5f,warded?TwoTide:TwoNacre,Surface.Starburst,.89f),1.169f,.263f,.3f);Slivers(f,q-roll*.3f,axle,2.07f,warded?19:12,TwoNacre,1.207f,.15f);
        TwoCoat(f,"two_nautilus",p=>p.Name=="Room shell"?0:p.Name=="Water pane"?1:p.Name=="Cold stand"?2:-1,(p,s,t)=>{
            s.SetShaderParameter("roll",t*11f);s.SetShaderParameter("hit",Ease(t,1.169f,1.2f)*(1-Ease(t,1.263f,1.513f)));s.SetShaderParameter("cold",Ease(t,1.337f,1.631f)*(1-.8f*Ease(t,2.131f,2.371f)));
        });
        TwoStrip(f);
        return 1.017f;
    }

    // ── Safe Harbor. Evening water opens under the party. Three written boats come in with their lamps lit and moor.
    float TwoLampBoats(Casting c)
    {
        c.Beats(.813f,1.271f,2.153f,3.171f);
        var f=DrillFloor(c,3.171f);var face=HcCam(c);var x=SZ.Cross(face);var feet=c.Marks.Select(m=>HcFoot(c,m)).ToArray();var mid=feet.Aggregate(Vector3.Zero,(a,b)=>a+b)/feet.Length;mid.Z=0;
        var span=((feet.MaxBy(p=>p.Dot(x))-feet.MinBy(p=>p.Dot(x))) with{Z=0});var line=span.Normalized();var sea=SZ.Cross(line);if(sea.Dot(face)>0)sea=-sea;float half=span.Length()*.5f+1.57f;
        SocketLight(f,TwoPalm(c),.007f,.363f,TwoSailGold);
        TwoGround(f,"two_ground_reef",4,mid+sea*.71f,half,2.11f,line,.153f,3.061f,TwoTide,TwoSailGold,9);
        // Two posts mark the mouth of the harbour.
        foreach(int s in new[]{-1,1}){
            var at=mid+sea*2.31f+line*s*(half*.51f);at.Z=0;var post=f.Hub("Mouth post",default);post.Animate=(p,t)=>p.Node.Position=at-SZ*(1.7f*(1-Ease(t,.281f,.571f))+1.8f*Ease(t,2.571f,2.871f));
            for(int k=0;k<3;k++)TwoBlock(f,post,"Stone post",SZ*(.17f+.37f*k),x,face,.51f-.07f*k,.35f,.51f-.07f*k,TwoMoonHue.Darkened(.45f),Surface.Masonry,.07f);
            TwoShard(f,post,"Boat lamp",SZ*1.13f,SZ*1.63f,.171f,6,TwoSailGold,Surface.Mint,.5f,0);
        }
        int n=0;
        foreach(int m in c.Marks.OrderBy(id=>HcFoot(c,id).Dot(line))){
            int i=n++;var foot=HcFoot(c,m);foot.Z=0;var q=HcChest(c,m);bool self=m==c.Who.Id;var from=mid+sea*(2.03f+.2f*(i%2))+line*((i-1)*1.31f);from.Z=0;var moor=foot+face*(self?1.17f:.97f);moor.Z=0;
            var round=foot+sea*.71f+line*(i==0?-1.21f:1.21f)*(i==1?.93f:1);float go=.417f+.061f*i;
            Vector3 Sail(float t){float u=Ease(t,.671f+.03f*i,1.553f);return from.Lerp(round,u).Lerp(round.Lerp(moor,u),u);}
            var boat=f.Hub("Boat",default);
            boat.Animate=(p,t)=>{
                var at=Sail(t);var way=Sail(t+.03f)-Sail(t-.03f);way=way.LengthSquared()<1e-5f?(moor-round).Normalized():way.Normalized();if(t>1.5f)way=(Sail(1.5f)-Sail(1.44f)).Normalized();float down=Ease(t,2.431f+.031f*i,2.771f+.031f*i);
                p.Node.Position=at+SZ*(.13f+.05f*MathF.Sin(t*4+i)-1.27f*(1-Ease(t,go,go+.271f))-1.41f*down);var flat=HcTurnTo(SX,way);p.Node.Basis=flat*new Basis(SY,-.51f*(1-Ease(t,go,go+.31f))-.57f*down)*new Basis(SX,.11f*MathF.Sin(t*5+i));
            };
            // A folded hull: two high sides that meet at both ends, and a peak in the middle.
            foreach(int s in new[]{-1,1}){
                TwoSolid(f,boat,"Written hull",[[SX*-.91f+SZ*.51f,SX*-.89f+SZ*.45f,SX*-.89f+SZ*.45f+SY*s*.02f,SX*-.91f+SZ*.51f+SY*s*.02f],[SX*-.37f+SY*s*.33f+SZ*.27f,SX*-.31f+SZ*-.17f,SX*-.31f+SY*s*.04f+SZ*-.17f,SX*-.37f+SY*s*.37f+SZ*.27f],[SX*.37f+SY*s*.33f+SZ*.27f,SX*.31f+SZ*-.17f,SX*.31f+SY*s*.04f+SZ*-.17f,SX*.37f+SY*s*.37f+SZ*.27f],[SX*.91f+SZ*.51f,SX*.89f+SZ*.45f,SX*.89f+SZ*.45f+SY*s*.02f,SX*.91f+SZ*.51f+SY*s*.02f]],TwoCream,Surface.Bark);
                TwoCut(f,boat,"Written hull",[SX*-.47f+SZ*.1f,SX*.47f+SZ*.1f,SZ*.89f],SY*s*.05f,TwoCream,Surface.Bark,.02f);
            }
            On(f.Ovoid("Boat lamp",SX*.59f+SZ*.51f,SZ,.27f,.33f,TwoSailGold,Surface.Mint),boat);
            // The lamp stands up as a sail between the ally and the foe.
            var ward=f.Hub("Ward",default);ward.StartAt=1.571f;SpUntil(ward,2.731f,0);var toSea=(sea*.77f+line*.64f).Normalized();var e=SZ.Cross(toSea);float tall=self?2.27f:1.77f;
            ward.Animate=(p,t)=>{p.Node.Position=foot+toSea*(self?.97f:.81f)+SZ*.09f;p.Node.Scale=new Vector3(1,1,Math.Max(.01f,Ease(t,.029f,.171f)*(1-Ease(t,.991f,1.153f))));};
            TwoSolid(f,ward,"Light sail",Enumerable.Range(0,7).Select(k=>{float u=k/6f,w=.97f*(1-.61f*u*u),bow=.41f*MathF.Sin(MathF.PI*(.15f+.7f*u));Vector3 A(float a,float b)=>e*a+SZ*(tall*u)+toSea*(bow*(1-.7f*a*a/(w*w+.01f))+b);return new[]{A(-w,0),A(-w*.5f,0),A(0,0),A(w*.5f,0),A(w,0),A(w,.05f),A(w*.5f,.05f),A(0,.05f),A(-w*.5f,.05f),A(-w,.05f)};}).ToArray(),TwoSailGold,Surface.Mint);
            Brief(f.Light("Moored",q,2.91f,TwoSailGold,Surface.Corona,.73f),1.573f,.361f,.3f);
        }
        TwoCoat(f,"two_lampboat",p=>p.Name=="Written hull"?0:p.Name=="Boat lamp"?1:p.Name=="Light sail"?2:p.Name=="Stone post"?3:-1,(p,s,t)=>{
            s.SetShaderParameter("lamp",Ease(t,.571f,.871f)*(1-Ease(t,2.213f,2.471f)));s.SetShaderParameter("ward",Ease(t,1.591f,1.797f));
        });
        TwoStrip(f);
        return 1.271f;
    }

    // ── Retreat. A heavy blow finds the turtle. The sea draws back, a night shell shuts on it and opens on a small moon.
    float TwoMoonOyster(Casting c)
    {
        c.Beats(.857f,1.229f,2.077f,3.137f);
        var f=DrillFloor(c,3.137f);int own=c.Who.Id,foe=TwoStudy!.Foes[0];int weak=TwoStudy!.Low.Concat(TwoStudy!.Team).First(i=>i!=own);
        var face=HcCam(c);var x=SZ.Cross(face);var home=HcFoot(c,own);home.Z=0;var chest=HcChest(c,own);var q=HcChest(c,weak);var qf=HcFoot(c,weak);qf.Z=0;var from=HcChest(c,foe);var d=((from-chest) with{Z=0}).Normalized();
        // First the critical hit, so the reason is on the screen before the answer.
        var blow=f.Hub("Heavy blow",default);blow.StartAt=.031f;SpUntil(blow,.373f,0);blow.Animate=(p,t)=>{float u=Math.Clamp(t/.337f,0,1);p.Node.Position=from.Lerp(chest+d*.5f,u*u*(1.5f-.5f*u))+SZ*(.61f*Crest(u));p.Node.Basis=new Basis(d.Cross(SZ),-t*19);};
        TwoShard(f,blow,"Blow",-d*.67f,d*.57f,.197f,5,TwoHarm,Surface.Mint,.6f,.3f);FuryReaction(c,own,.371f,.071f);HcBurst(c,HcWorld(own),.371f,3.9f,13);Quake(c,.371f,.047f,.13f);
        Brief(f.Light("Critical",chest+face*.4f,3.31f,TwoHotGold,Surface.Starburst,.87f),.343f,.251f,.3f);
        TwoGround(f,"two_ground_reef",5,home,2.31f,1.93f,x,.351f,3.027f,TwoMoonHue,TwoFoam,9);
        // Two halves hinged behind the turtle. They come up open, shut on it and open again.
        var hingeAt=home-face*.87f;var into=face;
        for(int h=0;h<2;h++){
            int half=h;var valve=f.Hub("Valve",default);
            valve.Animate=(p,t)=>{
                float up=Ease(t,.427f,.683f),down=Ease(t,2.337f,2.771f);p.Node.Position=hingeAt+SZ*(.13f-2.1f*(1-up)-2.3f*down);
                float open=half==0?.21f:1.57f-1.31f*Ease(t,.703f,.857f)+1.13f*Ease(t,1.079f,1.291f)-.9f*Ease(t,2.137f,2.371f);
                p.Node.Basis=new Basis(x,(half==0?-.05f:open)*(face.Cross(SZ).Dot(x)>0?1:-1));
            };
            var rim=new List<Vector3[]>();float[] rad=[.13f,.57f,.97f,1.17f,1.03f,.51f];
            Vector3 P(float a,float r,float z){float wob=1+.07f*MathF.Sin(a*7+half)+.04f*MathF.Sin(a*13);return into*(1.17f+1.21f*r*MathF.Cos(a)*wob)+x*(1.41f*r*MathF.Sin(a)*wob)+SZ*(half==0?-z:z);}
            float[] zed=[.53f,.49f,.31f,.05f];float[] rr=[.17f,.57f,.89f,1.07f];
            Vector3[] Loop(float r,float z)=>Enumerable.Range(0,20).Select(k=>P(k*Mathf.Tau/20,r,z)).ToArray();
            TwoSolid(f,valve,"Night valve",[Loop(rr[0],zed[0]),Loop(rr[1],zed[1]),Loop(rr[2],zed[2]),Loop(rr[3],zed[3]),Loop(1.03f,-.0f)],TwoMoonHue.Darkened(.5f),Surface.Bark,true);
            TwoSolid(f,valve,"Pearl lining",[Loop(1.0f,.01f),Loop(.83f,.21f),Loop(.53f,.36f),Loop(.13f,.41f)],TwoNacre,Surface.Mint,true);
        }
        var well=chest+SZ*.61f;Vector3 Moon(float t){float u=Ease(t,1.229f,1.6f);return (well+SZ*.51f*Ease(t,1.097f,1.229f)).Lerp(q+SZ*.0f,u)+SZ*(1.41f*Crest(u));}
        var moon=f.Hub("Moon",default);moon.StartAt=1.071f;SpUntil(moon,1.607f,0);moon.Animate=(p,t)=>{t+=1.071f;p.Node.Position=Moon(t);p.Node.Basis=new Basis((x+SZ*.3f).Normalized(),t*5);p.Node.Scale=Vector3.One*(.31f+.69f*Ease(t,1.071f,1.229f));};
        On(f.Ovoid("Moon pearl",default,SZ,.79f,.79f,TwoMoonHue,Surface.Mint),moon);
        for(int k=0;k<8;k++){float at=1.251f+.043f*k;Brief(f.Light("Moon trail",Moon(at),.83f,TwoMoonHue,Surface.Corona,.61f),at,.311f,.4f);}
        // The moon opens round the weakest ally in six curved slices, and the turtle keeps two.
        void Slices(Vector3 at,int count,float size,float start){
            for(int k=0;k<count;k++){
                float a=k*Mathf.Tau/6+(count<6?2.1f:.26f);var w=x*MathF.Cos(a)+face*MathF.Sin(a);bool front=MathF.Sin(a)>.4f;var e=SZ.Cross(w);var slice=f.Hub("Slice",default);slice.StartAt=start;int n=k;float cut=front?.47f:1;SpUntil(slice,2.757f,0);
                slice.Animate=(p,t)=>{t+=start;float u=Ease(t,start,start+.183f),v=Ease(t,2.471f,2.747f);p.Node.Position=at+w*size*(.1f+.9f*u-.8f*v)+SZ*.7f*v;p.Node.Basis=new Basis(w,(1-u)*2+.07f*MathF.Sin(t*3+n));p.Node.Scale=Vector3.One*Math.Max(.01f,u*(1-.93f*v));};
                TwoSolid(f,slice,"Moon slice",Enumerable.Range(0,7).Select(j=>{float s=j/6f*cut-.5f,b=MathF.Cos(s*2.7f);Vector3 C(float o,float i)=>e*(.41f*b*size*o)+SZ*(s*1.9f*size)-w*(size*(1-b)*.6f+i);return new[]{C(-1,.07f),C(0,0),C(1,.07f),C(1,.13f),C(0,.09f),C(-1,.13f)};}).ToArray(),TwoMoonHue,Surface.Mint);
            }
        }
        Slices(q,6,.97f,1.6f);Slices(chest,3,1.21f,1.693f);
        Brief(f.Light("Moonrise",q,3.41f,TwoMoonHue,Surface.Corona,.83f),1.573f,.391f,.3f);
        TwoCoat(f,"two_moonoyster",p=>p.Name=="Night valve"?0:p.Name=="Pearl lining"?1:p.Name is "Moon pearl" or "Moon slice"?2:-1,(p,s,t)=>{
            s.SetShaderParameter("shut",Ease(t,.823f,.871f)*(1-Ease(t,1.097f,1.313f)));s.SetShaderParameter("glow",Ease(t,1.083f,1.271f)*(1-.6f*Ease(t,2.231f,2.571f)));
        });
        TwoStrip(f);
        return 1.229f;
    }
}
