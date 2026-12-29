using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Obsidian Destroyer. Nothing here is carved. It was all alive once and has been standing in the dark, waiting to be asked.
public partial class Valley
{
    static readonly Color TwoGlassBlack=new("14101f"),TwoGlassEmber=new("ff7a3d"),TwoGlassViolet=new("9a5cff"),TwoGlassVenom=new("9dff5a"),TwoDeepSkin=new("1b2233"),TwoDeepLamp=new("8ff6ff"),TwoDeepBone=new("dff7ff"),TwoJetLacquer=new("2a0f1c"),TwoJetGold=new("ffc457"),TwoJetFlesh=new("7c4a52"),TwoSunRing=new("ffb84a"),TwoSunFrame=new("4a3d63"),TwoSunVoid=new("07040d");

    // ── Glass Shard. A trilobite that was turned to glass and did not stop walking for it. What runs between its plates is still hot.
    float TwoGlassTrilobite(Casting c)
    {
        c.Beats(.571f,.871f,1.671f,2.437f);
        var f=DrillFloor(c,2.437f);bool poisons=!TwoStudy!.Miss;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var foot=HcFoot(c,m) with{Z=0};var q=HcChest(c,m);
        SocketLight(f,TwoPalm(c),.007f,.271f,TwoGlassViolet);var hole=foot-x*2.03f+flat*.37f;
        TwoGround(f,"two_ground_obsidian",0,hole,1.27f,.79f,x,.007f,2.419f,TwoGlassBlack,TwoGlassEmber,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.051f,.371f)*(1-Ease(t,1.771f,2.171f))));
        var go=(x*.97f-flat*.23f).Normalized();var bite=foot-go*.83f;float Rear(float t)=>Ease(t,.571f,.871f)-Ease(t,.971f,1.05f);float Dig(float t)=>Ease(t,1.671f,2.071f);
        Vector3 At(float t)=>(hole-SZ*1.3f).Lerp(hole+SZ*.19f,Ease(t,.131f,.391f)).Lerp(bite-go*.51f+SZ*.19f,Ease(t,.431f,.771f)).Lerp(bite-go*.17f+SZ*.19f,Ease(t,.971f,1.05f)).Lerp(hole+SZ*.19f,Ease(t,1.271f,1.671f))-SZ*(1.3f*Dig(t));
        var rig=new TwoRig(f,.131f,2.077f,t=>TwoPose(At(t),TwoAlong((go+SZ*(.67f*(1-Ease(t,.231f,.411f))-.9f*Dig(t))).Normalized(),SZ)*new Basis(SY,-.13f*Rear(t)),1.71f));
        // Head shield: a half moon with two long horns, a dome in the middle and an eye like a tower on either side.
        var head=rig.Add("Tri head",null,SX*.41f+SZ*.11f,t=>new Basis(SY,-.77f*Rear(t)+.31f*Crest((t-1.03f)/.27f)));
        foreach(int s in new[]{-1,1}){TwoFlesh(f,head.Hub,"Tri glass",Enumerable.Range(0,9).Select(j=>{float v=j/8f;float y=.07f+.55f*v;float reach=.41f*MathF.Sqrt(Math.Max(0,1-v*v*.93f));return TwoRing(SY*s*y+SX*(reach*.41f-.05f),SX,SZ,reach*.61f+.03f,.17f*(1-v*.83f),12);}).ToArray(),TwoGlassBlack,Surface.Mint,2);TwoPart(f,head.Hub,"Tri horn",TwoSmooth(7,SY*s*.55f-SX*.05f,SY*s*.69f-SX*.31f,SY*s*.65f-SX*.67f,SY*s*.55f-SX*.97f),SZ,'F',.047f,TwoGlassBlack,Surface.Mint);TwoFlesh(f,head.Hub,"Tri glass",[TwoRing(SY*s*.27f+SX*.03f+SZ*.09f,SX,SY,.11f,.08f,12),TwoRing(SY*s*.29f+SX*.03f+SZ*.23f,SX,SY,.075f,.06f,12)],TwoGlassBlack,Surface.Mint,2);On(f.Ovoid("Tri eye",SY*s*.295f+SX*.05f+SZ*.27f,SZ,.13f,.17f,TwoGlassEmber,Surface.Mint),head.Hub);}
        TwoFlesh(f,head.Hub,"Tri glass",[TwoRing(-SX*.17f+SZ*.03f,SY,SZ,.15f,.15f,14),TwoRing(SX*.05f+SZ*.06f,SY,SZ,.19f,.2f,14),TwoRing(SX*.25f+SZ*.03f,SY,SZ,.17f,.17f,14),TwoRing(SX*.37f-SZ*.03f,SY,SZ,.07f,.07f,14)],TwoGlassBlack,Surface.Mint);
        foreach(int s in new[]{-1,1}){int sd=s;var feel=rig.Add("Tri feeler",head,SX*.33f+SY*s*.09f-SZ*.03f,t=>new Basis(SZ,sd*(.21f+.13f*MathF.Sin(t*13)))*new Basis(SY,-.27f+.11f*MathF.Sin(t*17+sd)));TwoPart(f,feel.Hub,"Tri vein",TwoSmooth(7,default,SX*.31f+SY*s*.13f+SZ*.11f,SX*.61f+SY*s*.31f+SZ*.07f),SZ,'F',.017f,TwoGlassEmber,Surface.Mint);}
        // Eleven plates on one hinge after the other. Each has three ribs of its own and stands on two pairs of hooks.
        TwoLimb last=null!;const int plates=11;for(int k=0;k<plates;k++){int n=k;float v=k/(plates-1f);float w=.57f-.35f*v*v;var seg=rig.Add("Tri plate",k==0?null:last,k==0?SX*.21f+SZ*.11f:-SX*.125f,t=>new Basis(SY,(n==0?0:.075f*Rear(t)+.021f*MathF.Sin(t*19-n*.7f))+.13f*Dig(t)*(n>0?1:0)));last=seg;
            TwoFlesh(f,seg.Hub,"Tri vein",[TwoRing(SX*.07f+SZ*.01f,SY,SZ,w*.77f,.09f,16),TwoRing(-SX*.07f+SZ*.01f,SY,SZ,w*.77f,.09f,16)],TwoGlassEmber,Surface.Mint,1);
            foreach(int s in new[]{-1,0,1})TwoPlate(f,seg.Hub,"Tri glass",s==0?TwoSmooth(6,-SY*w*.31f+SZ*.09f,SZ*.19f,SY*w*.31f+SZ*.09f):TwoSmooth(6,SY*s*w*.29f+SZ*.1f,SY*s*w*.67f+SZ*.12f-SX*.02f,SY*s*w*1.03f-SZ*.04f-SX*.11f),s==0?[.05f,.061f,.067f,.069f,.067f,.061f,.05f]:[.061f,.063f,.063f,.06f,.053f,.039f,.007f],(SZ+SX*.17f).Normalized(),.05f,TwoGlassBlack,Surface.Mint);
            if(k<9)foreach(int s in new[]{-1,1}){int sd=s;var leg=rig.Add("Tri leg",seg,SY*s*w*.45f-SZ*.03f,t=>new Basis(SX,sd*(-.21f+.27f*MathF.Max(0,MathF.Sin(t*31-n*.9f+sd))))*new Basis(SZ,.35f*MathF.Cos(t*31-n*.9f+sd)));TwoPart(f,leg.Hub,"Tri horn",[default,SY*s*.27f+SZ*.03f,SY*s*.41f-SZ*.13f],SX,'F',.021f,TwoGlassBlack,Surface.Mint);}}
        TwoShard(f,last.Hub,"Tri horn",-SX*.05f+SZ*.05f,-SX*.59f+SZ*.13f,.05f,6,TwoGlassBlack,Surface.Mint,.1f,0);
        // One splinter breaks off in the foe. It is hollow, and what was in it is not in it any more.
        {var chip=f.Hub("Tri chip",default);chip.StartAt=1.055f;SpUntil(chip,2.391f,0);var lean=(-go+SZ*.55f+face*.45f).Normalized();chip.Animate=(p,t)=>{p.Node.Position=q+face*.27f+lean*.05f;p.Node.Basis=TwoAlong(lean,face)*new Basis(SX,.13f*MathF.Sin(t*31)*(1-Ease(t,.1f,.4f)));p.Node.Scale=TwoKeep(Vector3.One*(1-.93f*Ease(t,1.171f,1.321f)));};for(int k=0;k<4;k++){float a=k*1.7f;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);TwoShard(f,chip,"Tri glass",o*.03f,SX*(.67f-.11f*k)+o*(.13f+.06f*k),.075f-.011f*k,5,TwoGlassBlack,Surface.Mint,.2f,0);}
            if(poisons){for(int k=0;k<5;k++){int n=k;float go2=1.111f+.053f*k;var drop=f.Hub("Tri venom",default);drop.StartAt=go2;SpUntil(drop,go2+.771f,0);var o=(x*(.31f*MathF.Cos(k*1.9f))+face*.35f);drop.Animate=(p,t)=>{float v=t/.771f;p.Node.Position=q+face*.31f+o*(.5f+.5f*v)-SZ*(1.03f*v*v)+SZ*.13f;p.Node.Basis=TwoAlong(SZ,x);p.Node.Scale=TwoKeep(Vector3.One*Ease(v,0,.15f)*(1-.93f*Ease(v,.8f,.99f)));};TwoFlesh(f,drop,"Tri venom",[TwoRing(-SX*.1f,SY,SZ,.02f,.02f,10),TwoRing(-SX*.05f,SY,SZ,.07f,.07f,10),TwoRing(SX*.03f,SY,SZ,.06f,.06f,10),TwoRing(SX*.17f,SY,SZ,.007f,.007f,10)],TwoGlassVenom,Surface.Mint);}}}
        FuryReaction(c,m,1.05f,.131f);HcBurst(c,HcWorld(m),1.05f,4.1f,15);Quake(c,1.05f,.071f,.15f);Brief(f.Light("Splintered",q+face*.6f,2.31f,TwoGlassEmber,Surface.Starburst,.83f),1.021f,.261f,.3f);
        TwoCoat(f,"two_glasstrilobite",p=>p.Name=="Tri glass"?0:p.Name=="Tri horn"?1:p.Name=="Tri vein"&&p.Parent!=null?2:p.Name=="Tri eye"?3:p.Name=="Tri venom"&&p.Parent!=null?4:-1,(p,s,t)=>s.SetShaderParameter("wake",Ease(t,.471f,1.05f)*(1-Ease(t,1.571f,1.971f))));
        TwoStrip(f);
        return .871f;
    }

    // ── Void Siphon. Down where it lives nobody has any light of their own. So it takes the first one it sees.
    float TwoLanternAngler(Casting c)
    {
        c.Beats(.671f,.887f,1.871f,2.751f);
        var f=DrillFloor(c,2.751f);int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var foot=HcFoot(c,m) with{Z=0};var q=HcChest(c,m);var body=TwoBody(c);
        SocketLight(f,TwoPalm(c),.007f,.271f,TwoDeepLamp);var pool=foot-x*1.93f-flat*.21f;
        TwoGround(f,"two_ground_obsidian",1,pool,1.61f,.97f,x,.031f,2.731f,TwoDeepSkin,TwoDeepLamp,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.171f,.671f)*(1-Ease(t,2.071f,2.471f))));
        var way=(x*.93f+face*.31f).Normalized();float Gulp(float t)=>Ease(t,1.171f,1.271f)-Ease(t,1.491f,1.631f);
        float[] when=[.131f,.471f,.831f,.951f,1.05f,1.371f,1.871f,2.271f];Vector3[] at=[pool-SZ*2.1f,pool+SZ*.91f,pool+SZ*1.11f-way*.17f,pool+SZ*1.17f-way*.21f,q-way*.91f+SZ*.05f,pool+SZ*1.13f+way*.21f,pool+SZ*1.03f-way*.05f,pool-SZ*2.3f];
        Vector3 At(float t)=>TwoCourse(t,when,at)+SZ*(.05f*MathF.Sin(t*5));float Jaw(float t)=>.17f+.21f*Ease(t,.571f,.871f)+.67f*(Ease(t,.891f,.991f)-Ease(t,1.021f,1.053f))-.37f*Ease(t,1.021f,1.053f)+.13f*Gulp(t);
        var rig=new TwoRig(f,.131f,2.277f,t=>TwoPose(At(t),TwoAlong((way+SZ*(1.7f*(1-Ease(t,.271f,.571f))-1.9f*Ease(t,1.871f,2.171f))).Normalized(),SZ)*new Basis(SX,.05f*MathF.Sin(t*4)),1.47f));Vector3[] R(float u,float w,float d,float z=0,int n=20)=>TwoRing(SX*u+SZ*z,SY,SZ,w,d,n);
        // A round lump of night with a mouth in front. Whatever goes in lights it up from behind.
        var trunk=rig.Add("Ang trunk",null,default,null,t=>1+.11f*Gulp(t));TwoFlesh(f,trunk.Hub,"Ang skin",[R(.41f,.37f,.23f,.19f),R(.23f,.49f,.43f,.09f),R(-.05f,.53f,.55f,.03f),R(-.35f,.43f,.45f,.01f),R(-.65f,.23f,.25f),R(-.87f,.1f,.14f),R(-.97f,.05f,.1f)],TwoDeepSkin,Surface.Mint);On(f.Ovoid("Ang belly",-SX*.07f-SZ*.13f,SX,.87f,.9f,TwoDeepLamp,Surface.Mint),trunk.Hub);
        for(int k=0;k<13;k++){float a=k*2.4f;float u=.25f-.07f*k;var o=SY*MathF.Cos(a)*.47f+SZ*MathF.Abs(MathF.Sin(a))*.47f;TwoShard(f,trunk.Hub,"Ang skin",SX*u+o,SX*(u-.09f)+o*1.33f,.04f,5,TwoDeepSkin,Surface.Mint,.3f,0);}
        // Teeth like icicles, above and below, and no two the same.
        for(int k=0;k<13;k++){float a=-1.45f+2.9f*k/12;float len=.23f+.13f*((k*7)%5)/4f;var root=SX*(.17f+.29f*MathF.Cos(a))+SY*(.43f*MathF.Sin(a))+SZ*.03f;TwoShard(f,trunk.Hub,"Ang tooth",root,root+SX*.05f-SZ*len,.031f,5,TwoDeepBone,Surface.Mint,.12f,0);}
        var jaw=rig.Add("Ang jaw",trunk,-SX*.05f-SZ*.17f,t=>new Basis(SY,Jaw(t)));TwoFlesh(f,jaw.Hub,"Ang skin",Enumerable.Range(0,15).Select(j=>{float a=-1.6f+3.2f*j/14;var o=SX*MathF.Cos(a)*.61f+SY*MathF.Sin(a)*.49f;var side=(SX*MathF.Cos(a)+SY*MathF.Sin(a)).Normalized();return TwoRing(o-SZ*.09f,side,SZ,.09f,.13f,10);}).ToArray(),TwoDeepSkin,Surface.Mint,1);TwoFlesh(f,jaw.Hub,"Ang skin",[R(-.05f,.41f,.09f,-.17f),R(.23f,.41f,.09f,-.21f),R(.47f,.23f,.07f,-.19f)],TwoDeepSkin,Surface.Mint);
        for(int k=0;k<14;k++){float a=-1.4f+2.8f*k/13;float len=.27f+.17f*((k*5)%7)/6f;var root=SX*MathF.Cos(a)*.61f+SY*MathF.Sin(a)*.47f+SZ*.01f;TwoShard(f,jaw.Hub,"Ang tooth",root,root-SX*.03f+SZ*len,.033f,5,TwoDeepBone,Surface.Mint,.12f,0);}
        foreach(int s in new[]{-1,1}){On(f.Ovoid("Ang eye",SX*.23f+SY*s*.35f+SZ*.41f,SX+SY*s,.09f,.17f,TwoDeepBone,Surface.Mint),trunk.Hub);int sd=s;var fin=rig.Add("Ang fin",trunk,-SX*.23f+SY*s*.45f-SZ*.05f,t=>new Basis(SX,sd*(.31f+.35f*MathF.Sin(t*9)))*new Basis(SZ,sd*.5f));for(int k=0;k<6;k++){float a=-.7f+.28f*k;var d=(-SX*MathF.Cos(a)*.7f+SY*s*.7f+SZ*MathF.Sin(a)).Normalized();TwoPlate(f,fin.Hub,"Ang fin",TwoSmooth(4,default,d*.21f,d*.45f),[.02f,.04f,.05f,.045f,.01f],SX,.013f,TwoDeepLamp,Surface.Mint);}}
        var tail=rig.Add("Ang tail",trunk,-SX*.95f,t=>new Basis(SZ,.45f*MathF.Sin(t*9)));for(int k=0;k<8;k++){float a=-1.05f+.3f*k;var d=(-SX*MathF.Cos(a)+SZ*MathF.Sin(a)).Normalized();TwoPlate(f,tail.Hub,"Ang fin",TwoSmooth(4,default,d*.27f,d*(.57f+.05f*(k%2))),[.02f,.05f,.06f,.05f,.01f],SY,.013f,TwoDeepLamp,Surface.Mint);}
        for(int k=0;k<6;k++)TwoPlate(f,trunk.Hub,"Ang fin",TwoSmooth(4,-SX*(.15f+.12f*k)+SZ*(.53f-.05f*k),-SX*(.29f+.12f*k)+SZ*(.75f-.06f*k),-SX*(.47f+.12f*k)+SZ*(.81f-.07f*k)),[.02f,.05f,.05f,.04f,.01f],SY,.013f,TwoDeepLamp,Surface.Mint);
        // The rod and the lamp. It swings the lamp in front of the foe's eyes until they look.
        var rod=rig.Add("Ang rod",trunk,SX*.23f+SZ*.5f,t=>new Basis(SY,-.13f+.27f*MathF.Sin(t*6)*(1-Ease(t,.891f,.971f))-.55f*(Ease(t,.891f,.991f)-Ease(t,1.271f,1.471f)))*new Basis(SZ,.31f*MathF.Sin(t*7.7f)));TwoPart(f,rod.Hub,"Ang skin",TwoSmooth(9,default,SX*.05f+SZ*.41f,SX*.41f+SZ*.73f,SX*.83f+SZ*.61f),SY,'F',.031f,TwoDeepSkin,Surface.Mint);var lamp=rig.Add("Ang lampring",rod,SX*.87f+SZ*.51f,t=>new Basis(SX,t*2),t=>1+.45f*(Ease(t,1.391f,1.571f)-Ease(t,1.731f,1.831f)));On(f.Ovoid("Ang lamp",default,SZ,.31f,.27f,TwoDeepLamp,Surface.Mint),lamp.Hub);for(int k=0;k<7;k++){float a=k*Mathf.Tau/7;var o=SX*MathF.Cos(a)+SY*MathF.Sin(a);TwoPart(f,lamp.Hub,"Ang skin",TwoSmooth(4,-SZ*.13f,o*.13f+SZ*.01f,o*.1f+SZ*.21f),SZ.Cross(o),'F',.014f,TwoDeepSkin,Surface.Mint);}
        // What it has bitten off is time. It goes down the throat, up the rod and home to the one who sent it.
        for(int k=0;k<7;k++){int n=k;float leave=1.751f+.031f*k,land=2.131f+.031f*k;var mote=f.Hub("Ang mote",default);mote.StartAt=leave;SpUntil(mote,land,0);mote.Animate=(p,t)=>{t+=leave;float v=Ease(t,leave,land);var from=lamp.Pose(leave).Origin;var o=x*(.37f*MathF.Sin(n*2.1f+v*5))+SZ*(1.31f*Crest(v)+.17f*MathF.Cos(n*1.7f));p.Node.Position=from.Lerp(body()+SZ*.5f,v)+o*Math.Min(1,v*6);p.Node.Basis=TwoAlong((body()-from).Normalized(),SZ)*new Basis(SX,t*9);p.Node.Scale=TwoKeep(Vector3.One*(.45f+.55f*Ease(v,0,.2f))*(1-.93f*Ease(v,.9f,1)));};TwoSolid(f,mote,"Ang lamp",[TwoRing(-SX*.31f,SY,SZ,.007f,.007f,6),TwoRing(default,SY,SZ,.09f,.09f,6),TwoRing(SX*.13f,SY,SZ,.007f,.007f,6)],TwoDeepLamp,Surface.Mint,false);}
        FuryReaction(c,m,1.05f,.151f);HcBurst(c,HcWorld(m),1.05f,4.7f,17);Quake(c,1.05f,.083f,.17f);Brief(f.Light("Snapped",q+face*.6f,2.71f,TwoDeepLamp,Surface.Starburst,.87f),1.021f,.271f,.3f);
        TwoCoat(f,"two_lanternangler",p=>p.Name=="Ang skin"?0:p.Name=="Ang tooth"?1:p.Name=="Ang lamp"?2:p.Name=="Ang fin"&&p.Parent!=null?3:p.Name=="Ang eye"?4:p.Name=="Ang belly"?5:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.471f,.951f)*(1-Ease(t,1.871f,2.171f)));s.SetShaderParameter("full",Gulp(t));});
        TwoStrip(f);
        return .887f;
    }

    // ── Ebon Shell. It has never had to hurry in its life. It rolls once behind the row, and where it has been there is a wall.
    float TwoLacquerPangolin(Casting c)
    {
        c.Beats(.671f,.887f,1.871f,2.751f);
        var f=DrillFloor(c,2.751f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var team=c.Marks.OrderBy(i=>HcFoot(c,i).Dot(x)).ToArray();var mid=HcFoot(c,team[team.Length/2]) with{Z=0};
        SocketLight(f,TwoPalm(c),.007f,.271f,TwoJetGold);var bed=mid-flat*2.83f+x*1.17f;const float big=1.61f;
        TwoGround(f,"two_ground_obsidian",2,bed,1.73f,.97f,x,.031f,2.731f,TwoJetLacquer,TwoJetGold,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.231f,.671f)*(1-Ease(t,2.071f,2.471f))));
        // Curl is one number: how far it is a ball. Everything it has hangs on a chain of nineteen bones.
        float Curl(float t)=>Ease(t,.131f,.14f)-Ease(t,.451f,.691f)+Ease(t,.771f,.931f)-Ease(t,1.391f,1.671f)+Ease(t,1.871f,2.071f);float Up(float t)=>Ease(t,.151f,.411f)-Ease(t,1.971f,2.291f);float Spin(float t)=>Ease(t,.891f,1.371f)*Mathf.Tau*2;float Drift(float t)=>MathF.Sin(MathF.PI*2*Ease(t,.891f,1.371f));
        var way=(x*.94f+flat*.34f).Normalized();
        var rig=new TwoRig(f,.151f,2.297f,t=>{var mid0=bed+x*(.93f*Drift(t))+SZ*(.57f*big*.61f-2.3f*(1-Up(t))+.21f*Curl(t));return TwoPose(mid0,TwoAlong(way,SZ)*new Basis(SY,Spin(t)),big);});
        const int bones=19;const float step=.127f;TwoLimb root=null!;TwoLimb prev=null!;
        for(int k=0;k<bones;k++){int n=k;float v=k/(bones-1f);float fat=k<4?.13f+.045f*k:k<10?.29f+.03f*MathF.Sin((k-4)*.6f):.29f*(1-(k-9)/12f)+.03f;
            var bone=rig.Add("Pan bone",k==0?null:prev,k==0?default:-SX*step,t=>{float cu=Curl(t);return n==0?new Basis(SY,-1.3f*cu+.17f*MathF.Sin(t*5)*(1-cu)):new Basis(SY,Mathf.Lerp(n<4?-.17f:n<9?.15f:n<15?-.05f:-.13f,-.355f,cu)*-1);},null,k==0?t=>SX*Mathf.Lerp(1.05f,.33f,Curl(t))+SZ*Mathf.Lerp(-.03f,.27f,Curl(t)):null);prev=bone;if(k==0)root=bone;
            TwoFlesh(f,bone.Hub,"Pan hide",[TwoRing(SX*.09f,SY,SZ,fat*.93f,fat*.85f,16),TwoRing(-SX*.09f,SY,SZ,fat*.95f,fat*.87f,16)],TwoJetFlesh,Surface.Mint,2);
            if(k>=1){int row=k<3?4:k<13?5:3;for(int j=0;j<row;j++){float a=(j-(row-1)/2f)*(k<13?.61f:.75f)+(k%2)*.15f;var o=SY*MathF.Sin(a)+SZ*MathF.Cos(a);var side=SX.Cross(o);float len=fat*.83f+.07f;TwoPlate(f,bone.Hub,"Pan scale",TwoSmooth(4,o*(fat*.91f)+SX*.07f,o*(fat*1.19f+.02f)-SX*(len*.5f),o*(fat*1.31f+.07f)-SX*len*1.13f),[fat*.25f,fat*.43f,fat*.47f,fat*.35f,.011f],o,.035f,TwoJetLacquer,Surface.Mint);}}
            if(k is 4 or 8)foreach(int s in new[]{-1,1}){int sd=s;var leg=rig.Add("Pan leg",bone,SY*s*fat*.63f-SZ*fat*.45f,t=>new Basis(SY,Mathf.Lerp(.35f*MathF.Sin(t*11+n+sd),1.1f,Curl(t))));TwoFlesh(f,leg.Hub,"Pan hide",[TwoRing(SZ*.07f,SX,SY,.13f,.11f,10),TwoRing(-SZ*.15f,SX,SY,.11f,.09f,10),TwoRing(-SZ*.31f+SX*.02f,SX,SY,.11f,.09f,10)],TwoJetFlesh,Surface.Mint,1);for(int j=0;j<3;j++)TwoShard(f,leg.Hub,"Pan claw",-SZ*.25f+SX*.05f+SY*(.045f*(j-1)),-SZ*.33f+SX*.21f+SY*(.05f*(j-1)),.023f,5,TwoJetGold,Surface.Mint,.2f,0);}}
        TwoFlesh(f,root.Hub,"Pan hide",[TwoRing(SX*.03f,SY,SZ,.13f,.12f,12),TwoRing(SX*.13f-SZ*.01f,SY,SZ,.095f,.085f,12),TwoRing(SX*.24f-SZ*.05f,SY,SZ,.055f,.05f,12),TwoRing(SX*.29f-SZ*.07f,SY,SZ,.04f,.035f,12)],TwoJetFlesh,Surface.Mint);foreach(int s in new[]{-1,1}){On(f.Ovoid("Pan eye",SX*.09f+SY*s*.105f+SZ*.045f,SX+SY*s,.05f,.085f,TwoJetGold,Surface.Mint),root.Hub);}
        // Every ally gets a ring of scales. They come up out of a slit each, lean in and lock.
        for(int i=0;i<team.Length;i++){int m=team[i];var foot=HcFoot(c,m) with{Z=0};float tall=Math.Min(1.27f,HcCrown(c,m).Z-foot.Z);float go=.887f+.031f*i;TwoGround(f,"two_ground_obsidian",2,foot,.95f,.61f,x,go-.271f,2.693f,TwoJetLacquer,new("5ee6d2"),0,(s,t)=>s.SetShaderParameter("run",Ease(t,go-.13f,go)*(1-Ease(t,1.271f,1.771f))));
            for(int k=0;k<9;k++){int n=k;float a=k*Mathf.Tau/9+.2f;var o=x*MathF.Cos(a)+flat*MathF.Sin(a);bool front=o.Dot(flat)>.2f;float hh=front?tall*.45f:tall*.87f;float up=go+.011f*k;var wall=f.Hub("Pan wall",default);wall.StartAt=up;SpUntil(wall,2.611f+.009f*k,0);wall.Animate=(p,t)=>{t+=up;float g=Ease(t,up,1.05f+.007f*n),off=Ease(t,2.371f,2.601f+.009f*n);p.Node.Position=foot+o*(.83f+.13f*(1-g))-SZ*((hh+.1f)*(1-g*(1-off)));p.Node.Basis=TwoAlong(SZ,o)*new Basis(SY,-.31f*Ease(t,1.05f,1.171f)*(1-off));};TwoPlate(f,wall,"Pan petal",TwoSmooth(6,default,SX*(hh*.5f)+SZ*.13f,SX*hh+SZ*.03f),[.25f,.31f,.34f,.34f,.31f,.23f,.05f],SZ,.05f,TwoJetLacquer,Surface.Mint);TwoPlate(f,wall,"Pan gilt",TwoSmooth(6,SX*(hh*.17f)+SZ*.075f,SX*(hh*.5f)+SZ*.125f,SX*(hh*.79f)+SZ*.07f),[.02f,.05f,.065f,.05f,.035f,.02f,.005f],SZ,.021f,TwoJetGold,Surface.Mint);}
            Brief(f.Light("Locked",HcChest(c,m)+face*.7f,1.91f,TwoJetGold,Surface.Starburst,.57f),1.041f,.251f,.3f);}
        Quake(c,1.05f,.061f,.17f);
        TwoCoat(f,"two_lacquerpangolin",p=>p.Name=="Pan scale"?0:p.Name=="Pan hide"?1:p.Name=="Pan flesh"?2:p.Name is "Pan gilt" or "Pan claw"?3:p.Name=="Pan eye"?4:p.Name=="Pan petal"?5:-1,(p,s,t)=>s.SetShaderParameter("wake",Ease(t,.571f,1.05f)*(1-Ease(t,1.971f,2.471f))));
        TwoStrip(f);
        return .887f;
    }

    // ── Atrax, Null Front. A model of a sky that is not there any more. It still keeps time, and it can stop yours.
    float TwoVoidOrrery(Casting c)
    {
        c.Beats(1.031f,1.391f,2.271f,3.391f);
        var f=DrillFloor(c,3.391f);bool full=!TwoStudy!.Off,awake=TwoStudy.Awake;int anchor=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var foes=(c.Marks.Aggregate(default(Vector3),(s,i)=>s+HcFoot(c,i))/c.Marks.Length) with{Z=0};var mine=HcFoot(c,c.Who.Id) with{Z=0};
        SocketLight(f,TwoPalm(c),.007f,.331f,TwoSunRing);var well=mine.Lerp(foes,.61f)-flat*.67f+x*.13f;
        TwoGround(f,"two_ground_obsidian",3,well,1.67f,1.01f,x,.031f,3.351f,TwoSunVoid,TwoSunRing,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.431f,1.391f)*(1-Ease(t,2.771f,3.171f))));
        float Up(float t)=>Ease(t,.231f,.831f)-Ease(t,2.671f,3.131f);float Turn(float t){float u=Math.Max(0,t-.531f);return u<1.069f?2.9f*u*u*1.3f:4.309f+7.54f*(u-1.069f)*MathF.Exp(-1.1f*(u-1.069f));}
        var rig=new TwoRig(f,.231f,3.137f,t=>TwoPose(well-SZ*(3.3f*(1-Up(t))),TwoAlong(x,SZ),1.13f));
        // A foot like three claws, a stem, and a cage of three rings which do not agree about where up is.
        var stem=rig.Add("Orr stem");for(int k=0;k<3;k++){float a=k*Mathf.Tau/3+.5f;var o=SX*MathF.Cos(a)+SY*MathF.Sin(a);TwoPart(f,stem.Hub,"Orr frame",TwoSmooth(7,SZ*.71f,o*.21f+SZ*.43f,o*.57f+SZ*.21f,o*.71f+SZ*.02f),SZ.Cross(o),'F',.067f,TwoSunFrame,Surface.Mint);}TwoFlesh(f,stem.Hub,"Orr frame",[TwoRing(SZ*.51f,SX,SY,.09f,.09f,12),TwoRing(SZ*.71f,SX,SY,.15f,.15f,12),TwoRing(SZ*.83f,SX,SY,.07f,.07f,12),TwoRing(SZ*1.17f,SX,SY,.06f,.06f,12),TwoRing(SZ*1.23f,SX,SY,.11f,.11f,12)],TwoSunFrame,Surface.Mint,2);
        var heart=rig.Add("Orr heart",null,SZ*1.93f);float Swell(float t)=>1+.17f*MathF.Sin(t*7)*Ease(t,.8f,1.3f)+.55f*(Ease(t,1.391f,1.591f)-Ease(t,1.671f,1.971f));
        var sun=rig.Add("Orr sun",heart,default,t=>new Basis(SZ,t*3),Swell);On(f.Ovoid("Orr void",default,SZ,.61f,.61f,TwoSunVoid,Surface.Mint),sun.Hub);
        var disc=rig.Add("Orr disc",heart,default,t=>TwoAlong((SZ+face*.35f+x*.21f).Normalized(),x)*new Basis(SX,t*5),Swell);TwoFlesh(f,disc.Hub,"Orr fire",Enumerable.Range(0,33).Select(k=>{float a=k*Mathf.Tau/32;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);return TwoRing(o*.51f,o,SX,.13f,.021f,8);}).ToArray(),TwoSunRing,Surface.Mint,1);
        for(int r=0;r<3;r++){int n=r;float big=.87f+.17f*r;var ring=rig.Add("Orr hoop",heart,default,t=>new Basis(SX,.45f+.7f*n+Turn(t)*(.31f+.12f*n)*(n%2==0?1:-1))*new Basis(SZ,Turn(t)*(.21f+.15f*n)));TwoFlesh(f,ring.Hub,"Orr frame",Enumerable.Range(0,41).Select(k=>{float a=k*Mathf.Tau/40;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);return TwoRing(o*big,o,SX,.027f,.061f,6);}).ToArray(),TwoSunFrame,Surface.Mint,1);for(int k=0;k<12;k++){float a=k*Mathf.Tau/12;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);TwoShard(f,ring.Hub,"Orr gilt",o*(big+.01f),o*(big+(k%3==0?.13f:.065f)),.021f,4,TwoSunRing,Surface.Mint,.3f,0);}}
        // Each curse that did not take has become a planet. When the thing stands still they go on without it.
        if(full)for(int k=0;k<3;k++){int n=k;int m=k<2?c.Marks[Math.Min(k,c.Marks.Length-1)]:anchor;var q=HcChest(c,m);float born=.631f+.131f*k;var moon=f.Hub("Orr planet",default);moon.StartAt=born;float land=k<2?1.6f:1.811f;SpUntil(moon,k<2?1.607f:3.211f,0);
            Vector3 Orbit(float t){float a=Turn(t)*1.3f+n*Mathf.Tau/3;float r=1.31f*Ease(t,born,born+.271f);return heart.Pose(t).Origin+(x*MathF.Cos(a)+flat*MathF.Sin(a))*r+SZ*(.31f*MathF.Sin(a+n));}var crown=HcCrown(c,anchor);
            moon.Animate=(p,t)=>{t+=born;float v=Ease(t,1.391f,land);var goal=n<2?q+face*.2f:crown+SZ*.45f;p.Node.Position=Orbit(Math.Min(t,1.391f+.13f*v)).Lerp(goal,v*v)+SZ*(.71f*Crest(v)*(n<2?1:1.5f));p.Node.Basis=TwoAlong(x,SZ)*new Basis(SZ,t*3*(n<2?1:1-.97f*Ease(t,land,land+.3f)))*new Basis(SY,.4f);p.Node.Scale=TwoKeep(Vector3.One*Ease(t,born,born+.231f)*(n<2?1:1-.93f*Ease(t,3.051f,3.201f)));};
            On(f.Ovoid(k==0?"Orr red":k==1?"Orr ice":"Orr green",default,SZ,.41f,.41f,k==0?TwoGlassEmber:k==1?TwoDeepLamp:TwoGlassViolet,Surface.Mint),moon);if(k==2)TwoFlesh(f,moon,"Orr fire",Enumerable.Range(0,25).Select(j=>{float a=j*Mathf.Tau/24;var o=SX*MathF.Cos(a)+SY*MathF.Sin(a);return TwoRing(o*.36f,o,SZ,.075f,.012f,8);}).ToArray(),TwoSunRing,Surface.Mint,1);}
        foreach(int m in c.Marks){int who=m;var q=HcChest(c,m);var foot=HcFoot(c,m) with{Z=0};
            // The null front: long splinters of whatever light there was, torn out of them and into the hole.
            for(int k=0;k<11;k++){int n=k;float leave=1.604f+.017f*k,land=leave+.331f;var streak=f.Hub("Orr streak",default);streak.StartAt=leave;SpUntil(streak,land,0);float a=k*2.4f;var from=q+x*(.45f*MathF.Cos(a))+SZ*(.61f*MathF.Sin(a))+face*.2f;streak.Animate=(p,t)=>{t+=leave;float v=(t-leave)/(land-leave);v*=v;var to=heart.Pose(t).Origin;p.Node.Position=from.Lerp(to,v);p.Node.Basis=TwoAlong((to-from).Normalized(),SZ);p.Node.Scale=TwoKeep(new Vector3(.35f+2.1f*v,1-.6f*v,1-.6f*v));};TwoShard(f,streak,k%3==0?"Orr gilt":"Orr fire",-SX*.27f,SX*.27f,.045f,4,TwoSunRing,Surface.Mint,.5f,0);}
            FuryReaction(c,m,1.6f,full?.151f:.121f);HcBurst(c,HcWorld(m),1.6f,full?4.9f:3.9f,full?19:13);Brief(f.Light("Pulled",q+face*.6f,full?2.71f:2.21f,TwoSunRing,Surface.Starburst,.87f),1.571f,.271f,.3f);}
        Quake(c,1.6f,full?.093f:.067f,.19f);if(full){Quake(c,1.811f,.041f,.11f);}
        TwoCoat(f,"two_voidorrery",p=>p.Name=="Orr frame"?0:p.Name=="Orr void"?1:p.Name=="Orr fire"?2:p.Name=="Orr gilt"?3:p.Name=="Orr red"?4:p.Name=="Orr ice"?5:p.Name=="Orr green"?6:-1,(p,s,t)=>s.SetShaderParameter("wake",Ease(t,.831f,1.6f)*(1-Ease(t,2.371f,2.871f))));
        TwoStrip(f);
        return 1.391f;
    }
}
