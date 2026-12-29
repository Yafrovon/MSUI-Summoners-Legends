using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Casts that were built a second time because another cast in the book already had their first subject. One body each, and
// the material of each is written for that body alone.
public partial class Valley
{
    static readonly Color TwoCrabOlive=new("7d8f52"),TwoBlueBlood=new("38b6ff"),TwoCrabHorn=new("c9b27a"),TwoQuick=new("c4dcea"),TwoQuickDark=new("16283f"),TwoQuickGold=new("ffd45e"),TwoVeinBlue=new("2348b8"),TwoVeinGold=new("ffc653"),TwoVeinFlame=new("ff6a35"),TwoNectarGreen=new("19b58a"),TwoNectarRuby=new("ff3f8a"),TwoManaPetal=new("4fa8ff"),TwoRindStone=new("35262f"),TwoRindSkin=new("ffcf8a"),TwoAril=new("ff4a2b");

    // ── Guard. A horseshoe crab. It has worn the same helmet for four hundred million years and its blood is blue.
    float TwoHelmetCrab(Casting c)
    {
        c.Beats(.673f,.857f,1.531f,2.713f);
        var f=DrillFloor(c,2.713f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var home=HcFoot(c,c.Who.Id);
        SocketLight(f,TwoPalm(c),.007f,.311f,TwoBlueBlood);int a0=0;
        foreach(int m in c.Marks){
            int n=a0++;float lag=.031f*n;var p0=HcFoot(c,m) with{Z=0};var q=HcChest(c,m);bool self=m==c.Who.Id;float big=self?1.31f:1.09f;var seat=p0+x*(self?1.73f:1.07f)+flat*.47f;
            if(!self)DenTrail(f,home+SZ*.16f,seat+SZ*.16f,face*.27f,TwoBlueBlood,.063f,.157f,.71f);
            TwoGround(f,"two_ground_reef",0,seat,1.17f,.91f,x,.197f+lag,2.601f,TwoCrabOlive,TwoBlueBlood,6);
            // It climbs out nose first, plants its tail behind it like a prop and holds its helmet at the enemy.
            float Up(float t)=>Ease(t,.391f+lag,.851f+lag)-Ease(t,2.103f+lag,2.451f+lag);float Brace(float t)=>Ease(t,.937f,1.05f)*(1-Ease(t,1.931f,2.131f));float Knock(float t)=>Crest((t-1.05f)/.23f);
            var rig=new TwoRig(f,.271f+lag,2.467f+lag,t=>{float lean=-.31f+.55f*Brace(t)-.09f*Knock(t);var along=(SZ*MathF.Cos(lean)+x*MathF.Sin(lean)).Normalized();return TwoPose(seat+SZ*(big*(1.19f-2.51f*(1-Up(t))))-x*(.13f*Knock(t))+flat*(.03f*MathF.Sin(t*19+n)*(1-Brace(t))*Up(t)),TwoAlong(along,(x*.71f+flat*.77f).Normalized()),big);});
            Vector3[] Dome(float u,float w,float h)=>Enumerable.Range(0,24).Select(k=>{float a=k*Mathf.Tau/24,s=MathF.Sin(a);return SX*u+SY*(w*MathF.Cos(a))+SZ*(s>0?h*s:.05f*s);}).ToArray();
            var shell=rig.Add("Hel joint");TwoFlesh(f,shell.Hub,"Hel shell",[Dome(.59f,.11f,.03f),Dome(.53f,.29f,.12f),Dome(.39f,.45f,.23f),Dome(.15f,.55f,.32f),Dome(-.07f,.55f,.32f),Dome(-.21f,.47f,.25f)],TwoCrabOlive,Surface.Mint);
            foreach(int s in new[]{-1,1}){TwoShard(f,shell.Hub,"Hel horn",-SX*.11f+SY*s*.49f+SZ*.03f,-SX*.47f+SY*s*.57f,.075f,6,TwoCrabHorn,Surface.Mint,.2f,0);TwoPart(f,shell.Hub,"Hel ridge",TwoSmooth(8,SX*.41f+SY*s*.13f+SZ*.2f,SX*.2f+SY*s*.27f+SZ*.27f,-SX*.17f+SY*s*.31f+SZ*.2f),SX,'F',.027f,TwoCrabHorn,Surface.Mint);
                var lid=rig.Add("Hel joint",shell,SX*.17f+SY*s*.35f+SZ*.25f);On(f.Ovoid("Hel eye",default,SY*s+SZ,.1f,.17f,TwoBlueBlood,Surface.Mint),lid.Hub);TwoShard(f,lid.Hub,"Hel horn",-SX*.07f,-SX*.07f+SZ*.13f+SY*s*.03f,.035f,5,TwoCrabHorn,Surface.Mint,.3f,0);}
            for(int k=0;k<5;k++)TwoShard(f,shell.Hub,"Hel horn",SX*(.43f-.13f*k)+SZ*(.2f+.09f*MathF.Sin(k*.8f)),SX*(.4f-.13f*k)+SZ*(.31f+.09f*MathF.Sin(k*.8f)),.031f,5,TwoCrabHorn,Surface.Mint,.3f,0);
            var back=rig.Add("Hel joint",shell,-SX*.19f+SZ*.02f,t=>new Basis(SY,-.23f+.31f*Brace(t)+.05f*MathF.Sin(t*7+n)));TwoFlesh(f,back.Hub,"Hel shell",[Dome(.07f,.37f,.21f),Dome(-.11f,.39f,.2f),Dome(-.29f,.29f,.15f),Dome(-.43f,.13f,.09f),Dome(-.47f,.04f,.04f)],TwoCrabOlive,Surface.Mint);
            for(int k=0;k<6;k++)foreach(int s in new[]{-1,1})TwoShard(f,back.Hub,"Hel horn",-SX*(.03f+.07f*k)+SY*s*(.36f-.035f*k),-SX*(.13f+.07f*k)+SY*s*(.51f-.045f*k),.021f,5,TwoCrabHorn,Surface.Mint,.3f,0);
            var tail=rig.Add("Hel joint",back,-SX*.43f+SZ*.02f,t=>new Basis(SY,-.79f*Up(t)+.35f*Knock(t)+.07f*MathF.Sin(t*5))*new Basis(SZ,.13f*MathF.Sin(t*6+n)*(1-Brace(t))));TwoPlate(f,tail.Hub,"Hel sword",TwoSmooth(7,SX*.05f,-SX*.31f+SZ*.03f,-SX*.67f+SZ*.02f,-SX*1.03f),[.045f,.055f,.051f,.045f,.037f,.027f,.017f,.005f],SY,.041f,TwoCrabHorn,Surface.Mint);
            // Ten legs that cannot reach anything any more, and five books of gills with the light of its blood in them.
            foreach(int s in new[]{-1,1})for(int k=0;k<5;k++){int g=k,sd=s;var leg=rig.Add("Hel joint",shell,SX*(.31f-.11f*k)+SY*s*.13f-SZ*.02f,t=>new Basis(SX,sd*.31f*MathF.Sin(t*13+g*1.1f))*new Basis(SY,.21f*MathF.Sin(t*11+g)));TwoPart(f,leg.Hub,"Hel leg",TwoSmooth(6,default,SY*s*.17f-SZ*.11f,SY*s*.21f-SZ*.29f,SY*s*.13f-SZ*.37f),SX,'F',.023f,TwoCrabHorn,Surface.Mint);}
            for(int k=0;k<5;k++){int g=k;var gill=rig.Add("Hel joint",back,-SX*(.01f+.075f*k)-SZ*.04f,t=>new Basis(SY,.35f+.35f*MathF.Sin(t*9-g*.9f)));TwoPlate(f,gill.Hub,"Hel gill",[SY*(-.21f+.02f*k),default,SY*(.21f-.02f*k)],[.05f,.085f,.05f],SX,.013f,TwoBlueBlood,Surface.Mint);}
            // Three beads of its blood run up the helmet and hang on the rim when it braces.
            for(int k=0;k<7;k++){int g=k;float a=-1.2f+.4f*k;float go=1.053f+.011f*k;var bead=f.Hub("Hel joint",default);bead.StartAt=go;SpUntil(bead,go+.531f,0);bead.Animate=(p,t)=>{var r=shell.Pose(1.05f);var o=(r.Basis.Orthonormalized()*(SX*MathF.Cos(a)+SY*MathF.Sin(a)*.93f+SZ*.45f)).Normalized();p.Node.Position=r*(SX*(.5f*MathF.Cos(a))+SY*(.53f*MathF.Sin(a))+SZ*.13f)+o*(1.9f*t)-SZ*(3.1f*t*t);p.Node.Basis=TwoAlong(o,x);p.Node.Scale=TwoKeep(Vector3.One*(1-.93f*Ease(t,.337f,.521f)));};TwoFlesh(f,bead,"Hel bead",[TwoRing(-SX*.15f,SY,SZ,.007f,.007f,9),TwoRing(default,SY,SZ,.055f,.055f,9),TwoRing(SX*.07f,SY,SZ,.03f,.03f,9)],TwoBlueBlood,Surface.Mint,2);}
            Brief(f.Light("Helmet set",seat+SZ*1.1f+x*.4f+face*.4f,2.71f,TwoBlueBlood,Surface.Corona,.81f),1.023f,.331f,.3f);Quake(c,1.05f,.017f,.09f);
        }
        TwoCoat(f,"two_helmetcrab",p=>p.Name=="Hel shell"?0:p.Name is "Hel horn" or "Hel leg"?1:p.Name=="Hel ridge"?2:p.Name=="Hel eye"?3:p.Name is "Hel gill" or "Hel bead"?4:p.Name=="Hel sword"?5:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.673f,1.05f)*(1-Ease(t,1.953f,2.217f)));s.SetShaderParameter("knock",Crest((t-1.031f)/.41f));});
        TwoStrip(f);
        return .857f;
    }

    // ── Trident Parry. A barracuda for each friend. It is not angry. It is only waiting for somebody to start.
    float TwoBarracudaWatch(Casting c)
    {
        c.Beats(.671f,.873f,1.931f,2.771f);
        var f=DrillFloor(c,2.771f);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var palm=TwoPalm(c);var order=c.Marks.OrderBy(i=>HcFoot(c,i).Dot(x)).ToArray();int tried=order.Length-1;int foe=TwoStudy!.Foes[0];
        SocketLight(f,palm,.007f,.351f,TwoQuick);const float bite=1.441f,spit=1.571f,back_=1.741f;var guest=HcChest(c,order[tried]);var from=HcChest(c,foe);var meet=guest+x*1.13f+SZ*.21f+flat*.31f;var dir=(meet-from).Normalized();
        TwoLimb? jawOf=null;
        for(int i=0;i<order.Length;i++){
            int m=order[i],no=i;bool hot=i==tried;var heart=HcChest(c,m);float lag=.041f*i;
            // A long loop round the friend, low behind and high in front, with a stop in it when it hears something.
            Vector3 Loop(float t){float w=-2.1f+2.9f*(t-.671f)+2.1f*no;return heart+x*(1.05f*MathF.Cos(w))+flat*(.77f*MathF.Sin(w))+SZ*(.23f+.21f*MathF.Sin(w+.6f));}
            Vector3 Guard(float t){var a=Loop(t);if(!hot)return a;return a.Lerp(meet-x*.61f+x*(.19f*Crest((t-spit)/.17f)),Ease(t,1.133f,1.397f)*(1-Ease(t,1.871f,2.151f)));}
            Vector3 At(float t){float u=Ease(t,.131f+lag,.731f+lag),v=Ease(t,2.231f+lag,2.691f+lag);return palm().Lerp(Guard(t),u).Lerp(palm(),v)+SZ*(.81f*Crest(u)+.61f*Crest(v))+flat*(.31f*MathF.Sin(t*9)*Crest(u));}
            float Grow(float t)=>(.13f+.87f*Ease(t,.151f+lag,.671f+lag))*(1-.87f*Ease(t,2.351f+lag,2.701f+lag));float Gape(float t)=>.09f+.51f*(Ease(t,.931f,1.05f)-Ease(t,1.211f,1.371f))+(hot?.93f*(Ease(t,1.271f,1.401f)-Ease(t,bite-.027f,bite))+.71f*(Ease(t,spit-.03f,spit)-Ease(t,1.671f,1.791f)):0);
            Basis Lie(float t){var way=TwoHeading(At,t,x,.7f);if(hot)way=way.Lerp(x,Ease(t,1.133f,1.331f)*(1-Ease(t,1.871f,2.071f))).Normalized();return TwoAlong(way,SZ)*new Basis(SX,.13f*MathF.Sin(t*5+no));}
            var rig=new TwoRig(f,.127f+lag,2.707f+lag,t=>TwoPose(At(t),Lie(t),Grow(t)*1.13f));Vector3[] R(float u,float w,float h,float z=0,int s=14)=>TwoRing(SX*u+SZ*z,SY,SZ,w,h,s);
            var head=rig.Add("Bar joint",null,default,t=>new Basis(SZ,.09f*MathF.Sin(t*13))*(hot?new Basis(SX,.9f*MathF.Sin((t-bite)*41)*(t>bite&&t<spit?1:0)):Basis.Identity));
            TwoFlesh(f,head.Hub,"Bar skin",[R(.71f,.013f,.017f,.01f),R(.57f,.035f,.04f,.015f),R(.35f,.067f,.077f,.02f),R(.13f,.093f,.115f,.01f),R(-.13f,.105f,.135f)],TwoQuick,Surface.Mint);
            var jaw=rig.Add("Bar joint",head,SX*.17f-SZ*.045f,t=>new Basis(SY,Gape(t)));TwoFlesh(f,jaw.Hub,"Bar skin",[R(-.05f,.071f,.035f),R(.19f,.057f,.033f,-.005f),R(.41f,.035f,.027f,.0f),R(.6f,.013f,.015f,.021f)],TwoQuick,Surface.Mint);if(hot)jawOf=head;
            for(int k=0;k<7;k++)foreach(int s in new[]{-1,1}){float u=.13f+.075f*k,len=.045f+.035f*((k*3+1)%4)/3f;TwoShard(f,jaw.Hub,"Bar tooth",SX*u+SY*s*(.05f-.005f*k)+SZ*.015f,SX*(u+.01f)+SY*s*(.047f-.005f*k)+SZ*(.02f+len),.013f,4,TwoSprayWhite,Surface.Mint,.2f,0);TwoShard(f,head.Hub,"Bar tooth",SX*(u+.14f)+SY*s*(.055f-.006f*k)-SZ*.01f,SX*(u+.145f)+SY*s*(.05f-.006f*k)-SZ*(.02f+len*.9f),.013f,4,TwoSprayWhite,Surface.Mint,.2f,0);}
            foreach(int s in new[]{-1,1}){On(f.Ovoid("Bar eye",SX*.25f+SY*s*.071f+SZ*.055f,SY*s,.035f,.095f,TwoQuickGold,Surface.Mint),head.Hub);int sd=s;var fin=rig.Add("Bar joint",head,-SX*.07f+SY*s*.1f-SZ*.03f,t=>new Basis(SX,-sd*(.35f+.31f*MathF.Sin(t*11+no))));TwoPlate(f,fin.Hub,"Bar fin",TwoSmooth(4,default,SY*s*.11f-SX*.07f,SY*s*.19f-SX*.17f),[.035f,.055f,.05f,.035f,.005f],SX,.011f,TwoQuickDark,Surface.Mint);}
            // Five lengths of back. The wave starts at the shoulder and is the whole width of the tail by the time it gets there.
            var last=head;float[] wide=[.105f,.1f,.087f,.065f,.041f,.025f];float[] deep=[.135f,.131f,.117f,.089f,.057f,.043f];
            for(int k=0;k<5;k++){int g=k;last=rig.Add("Bar joint",last,k==0?-SX*.12f:-SX*.21f,t=>new Basis(SZ,(.05f+.055f*g)*MathF.Sin(t*(hot&&t>1.13f&&t<1.87f?9:15)-g*.85f+no)));TwoFlesh(f,last.Hub,"Bar skin",[R(.03f,wide[k],deep[k]),R(-.11f,(wide[k]+wide[k+1])*.5f,(deep[k]+deep[k+1])*.5f),R(-.24f,wide[k+1],deep[k+1])],TwoQuick,Surface.Mint);
                if(k is 1 or 3){TwoPlate(f,last.Hub,"Bar fin",TwoSmooth(4,SZ*deep[k]*.8f,SZ*(deep[k]+.13f)-SX*.07f,SZ*(deep[k]+.21f)-SX*.21f),[.05f,.055f,.045f,.03f,.005f],SY,.011f,TwoQuickDark,Surface.Mint);if(k==3)TwoPlate(f,last.Hub,"Bar fin",TwoSmooth(4,-SZ*deep[k]*.8f,-SZ*(deep[k]+.13f)-SX*.07f,-SZ*(deep[k]+.21f)-SX*.21f),[.05f,.055f,.045f,.03f,.005f],SY,.011f,TwoQuickDark,Surface.Mint);}}
            var fork=rig.Add("Bar joint",last,-SX*.21f,t=>new Basis(SZ,.37f*MathF.Sin(t*15-4.6f+no)));foreach(int s in new[]{-1,1})TwoPlate(f,fork.Hub,"Bar fin",TwoSmooth(5,SX*.03f,-SX*.13f+SZ*s*.13f,-SX*.33f+SZ*s*.31f),[.03f,.055f,.055f,.045f,.03f,.005f],SY,.013f,TwoQuickDark,Surface.Mint);
            Brief(f.Light("Teeth",heart+face*.4f,1.91f,TwoQuick,Surface.Corona,.6f),1.041f,.331f,.4f);
        }
        // Somebody starts. The knife is caught across the blade, broken, and the sharp half goes home faster than it came.
        foreach(int half in new[]{0,1}){int h=half;var knife=f.Hub("Bar joint",default);knife.StartAt=1.131f;SpUntil(knife,h==0?back_+.171f:2.011f,0);var held=jawOf!;
            knife.Animate=(p,t)=>{t+=1.131f;float u=Math.Clamp((t-1.131f)/(bite-1.131f),0,1);Vector3 at;Basis lie=TwoAlong(dir,SZ)*new Basis(SX,MathF.Min(t,bite)*9);float size=Ease(t,1.131f,1.221f);
                if(t<bite)at=from.Lerp(meet,u*u);else if(h==1){float w=t-bite;at=meet-dir*(.17f+.9f*w)-SZ*(3.9f*w*w)+SZ*(1.3f*w)+flat*(.7f*w);at.Z=Math.Max(.05f,at.Z);lie=TwoAlong(dir,SZ)*new Basis(SY,w*15);size=1-.93f*Ease(t,1.831f,2.001f);}
                else if(t<spit){var r=held.Pose(t);at=r*(SX*.61f);lie=r.Basis.Orthonormalized()*new Basis(SZ,1.57f);}
                else{float w=Math.Clamp((t-spit)/(back_-spit),0,1);at=(held.Pose(spit)*(SX*.61f)).Lerp(from-dir*.13f,w)+SZ*(.13f*Crest(w));lie=TwoAlong(-dir,SZ)*new Basis(SX,t*23);size=1-.93f*Ease(t,back_+.03f,back_+.161f);}
                p.Node.Position=at;p.Node.Basis=lie;p.Node.Scale=TwoKeep(Vector3.One*size);};
            if(h==0)TwoPlate(f,knife,"Bar knife",TwoSmooth(5,SX*.02f,SX*.31f,SX*.63f),[.13f,.137f,.121f,.091f,.053f,.005f],SY,.027f,TwoHarm,Surface.Mint);else{TwoPlate(f,knife,"Bar knife",TwoSmooth(3,-SX*.33f,-SX*.01f),[.09f,.111f,.125f,.13f],SY,.027f,TwoHarm,Surface.Mint);TwoBlock(f,knife,"Bar knife",-SX*.37f,SY,SZ,.21f,.035f,.04f,TwoHarm,Surface.Mint);TwoPart(f,knife,"Bar knife",[-SX*.37f,-SX*.61f],SZ,'F',.037f,TwoHarm,Surface.Mint);}}
        Quake(c,bite,.029f,.09f);Quake(c,back_,.031f,.09f);Slivers(f,meet,-dir,1.31f,11,TwoHarm,bite+.003f,.11f);Slivers(f,from,dir,1.23f,9,TwoQuick,back_+.003f,.11f);Brief(f.Light("Snap",meet+face*.4f,1.71f,TwoQuick,Surface.Starburst,.7f),bite-.02f,.191f,.3f);
        TwoCoat(f,"two_barracuda",p=>p.Name=="Bar skin"?0:p.Name=="Bar fin"?1:p.Name=="Bar tooth"?2:p.Name=="Bar eye"?3:p.Name=="Bar knife"?4:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.471f,1.05f)*(1-Ease(t,2.171f,2.571f)));s.SetShaderParameter("flash",Math.Max(Crest((t-1.021f)/.31f),Crest((t-1.421f)/.37f)));});
        TwoStrip(f);
        return .873f;
    }

    // ── Sunder. A woodpecker of blue stone. It knocks to find out where a thing is hollow.
    float TwoVeinWoodpecker(Casting c)
    {
        c.Beats(.571f,.871f,1.671f,2.437f);
        var f=DrillFloor(c,2.437f);int m=c.Marks[0];bool cracks=!TwoStudy!.Miss;var body=TwoBody(c);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);const float big=1.43f;
        SocketLight(f,()=>body()+SZ*.1f,.007f,.271f,TwoVeinBlue);var pane=q+x*.21f+flat*.57f+SZ*.13f;var front=(x*.23f+flat*.97f).Normalized();var cling=pane+front*.31f*big-SZ*.21f;
        // The knocks before the knock. Each is a little harder, and the last one is meant.
        float[] taps=[.671f,.743f,.811f,.875f];float Tap(float t){float v=0;foreach(float a in taps)v=Math.Max(v,1-Math.Clamp(MathF.Abs(t-a)/.034f,0,1));return v;}float Cock(float t)=>Ease(t,.899f,.981f)*(1-Ease(t,1.011f,1.05f));float Drive(float t)=>Ease(t,1.011f,1.05f)*(1-Ease(t,1.111f,1.291f));
        float Hold(float t)=>Ease(t,.471f,.601f)*(1-Ease(t,1.391f,1.511f));
        Vector3 At(float t){var a=(body()+SZ*.31f).Lerp(cling,Ease(t,.091f,.571f))+SZ*(.71f*Crest(Ease(t,.091f,.571f)))-flat*(.41f*Crest(Ease(t,.091f,.571f)));if(t>1.391f){float u=Ease(t,1.391f,2.191f);a=cling.Lerp(body()+SZ*.31f,u)+SZ*(.93f*Crest(u))+flat*(.57f*Crest(u));}return a;}
        var up_=(SZ*.97f-front*.13f).Normalized();
        Basis Lie(float t){var way=TwoHeading(At,t,x,.7f);var fly=TwoAlong(way,SZ).Orthonormalized();var sit=TwoAlong(up_,front).Orthonormalized();return new Basis(fly.GetRotationQuaternion().Slerp(sit.GetRotationQuaternion(),Hold(t)));}
        var rig=new TwoRig(f,.091f,2.231f,t=>TwoPose(At(t)+front*(.09f*Cock(t)),Lie(t),big*(.19f+.81f*Ease(t,.091f,.431f))*(1-.81f*Ease(t,1.871f,2.211f))));Vector3[] R(float u,float w,float h,float z=0,int n=16)=>TwoRing(SX*u+SZ*z,SY,SZ,w,h,n);
        var trunk=rig.Add("Pec joint");TwoFlesh(f,trunk.Hub,"Pec coat",[R(-.37f,.045f,.045f,.01f),R(-.23f,.11f,.11f),R(-.03f,.16f,.16f,-.01f),R(.15f,.15f,.15f,.0f),R(.27f,.095f,.1f,.03f),R(.33f,.07f,.075f,.05f)],TwoVeinBlue,Surface.Mint);
        for(int r=0;r<5;r++)for(int k=0;k<7;k++){float a=(k-3)*.41f+(r%2)*.2f;var o=SY*MathF.Sin(a)+SZ*MathF.Cos(a);float u=.21f-.115f*r,g=.155f-.013f*MathF.Abs(r-1.5f);TwoPlate(f,trunk.Hub,"Pec coat",[SX*u+o*g*.97f,SX*(u-.09f)+o*(g*1.07f),SX*(u-.17f)+o*(g*1.03f)],[.045f,.06f,.013f],o,.011f,TwoVeinBlue,Surface.Mint);}
        // The head goes back as far as it can and comes down like the hammer it is.
        var neck=rig.Add("Pec joint",trunk,SX*.31f+SZ*.05f,t=>new Basis(SY,Hold(t)*(1.13f-.83f*Cock(t)+.31f*Tap(t)+.43f*Drive(t))+.09f*MathF.Sin(t*9)*(1-Hold(t))));TwoFlesh(f,neck.Hub,"Pec coat",[R(-.05f,.07f,.075f),R(.07f,.077f,.083f,.01f),R(.17f,.095f,.1f,.02f),R(.27f,.079f,.081f,.02f),R(.34f,.031f,.031f,.01f)],TwoVeinBlue,Surface.Mint);
        TwoShard(f,neck.Hub,"Pec beak",SX*.29f+SZ*.01f,SX*.77f,.045f,6,TwoVeinGold,Surface.Mint,.13f,0);foreach(int s in new[]{-1,1}){On(f.Ovoid("Pec eye",SX*.21f+SY*s*.079f+SZ*.045f,SY*s,.03f,.055f,TwoVeinGold,Surface.Mint),neck.Hub);TwoPlate(f,neck.Hub,"Pec gold",TwoSmooth(4,SX*.29f+SY*s*.055f-SZ*.01f,SX*.17f+SY*s*.095f-SZ*.03f,SX*.03f+SY*s*.085f-SZ*.02f),[.007f,.017f,.021f,.017f,.004f],SY*s,.009f,TwoVeinGold,Surface.Mint);}
        for(int k=0;k<6;k++){int g=k;var flame=rig.Add("Pec joint",neck,SX*(.26f-.045f*k)+SZ*(.08f+.015f*MathF.Sin(k)),t=>new Basis(SY,-.27f-.35f*Cock(t)+.17f*MathF.Sin(t*15+g)+.35f*Tap(t)));TwoPlate(f,flame.Hub,"Pec crest",TwoSmooth(4,default,-SX*.07f+SZ*.13f,-SX*.23f+SZ*.19f),[.025f,.04f,.037f,.025f,.004f],SY,.013f,TwoVeinFlame,Surface.Mint);}
        foreach(int s in new[]{-1,1}){int sd=s;var wing=rig.Add("Pec joint",trunk,SX*.19f+SY*s*.13f+SZ*.07f,t=>{float shut=Hold(t);return new Basis(SX,sd*(shut*-.17f+(1-shut)*(.21f+.93f*MathF.Sin(t*27))))*new Basis(SZ,sd*(1.31f*shut));});for(int k=0;k<8;k++){float v=k/7f;var root=SY*s*(.03f+.27f*v)+SX*(.05f*MathF.Sin(v*3));var tip=root+SY*s*(.17f+.31f*v)-SX*(.37f-.13f*v);TwoPlate(f,wing.Hub,"Pec quill",TwoSmooth(5,root,root.Lerp(tip,.5f)+SX*.02f,tip),[.023f,.043f,.05f,.047f,.037f,.007f],SZ,.013f,TwoVeinBlue,Surface.Mint);}TwoPart(f,wing.Hub,"Pec gold",TwoSmooth(6,default,SY*s*.17f+SX*.07f,SY*s*.34f+SX*.03f),SZ,'F',.027f,TwoVeinGold,Surface.Mint);}
        for(int k=0;k<5;k++)TwoPlate(f,trunk.Hub,"Pec quill",TwoSmooth(5,-SX*.33f,-SX*.51f+SY*.035f*(k-2)-SZ*.05f,-SX*.77f+SY*.06f*(k-2)-SZ*.13f),[.025f,.04f,.045f,.04f,.027f,.005f],SZ,.015f,TwoVeinBlue,Surface.Mint);foreach(int s in new[]{-1,1})for(int j=0;j<3;j++)TwoPart(f,trunk.Hub,"Pec gold",TwoSmooth(4,-SX*.05f+SY*s*.07f-SZ*.13f,-SX*.01f+SY*s*.09f-SZ*.21f,SX*(.07f*(j-1))+SY*s*(.09f+.03f*(j-1))-SZ*.26f),SY,'F',.013f,TwoVeinGold,Surface.Mint);
        // The guard of the foe, as long as it is one: a pane of ward glass in nine pieces that do not know yet that they are nine.
        var strike=-SZ*.04f;var angles=new[]{.1f,.87f,1.45f,2.23f,2.91f,3.57f,4.21f,4.83f,5.57f};for(int k=0;k<9;k++){int g=k;float a0=angles[k],a1=k==8?angles[0]+Mathf.Tau:angles[k+1],mid=(a0+a1)*.5f;Vector3 Edge(float a,float r)=>strike+SY*(MathF.Cos(a)*r*.71f)+SZ*(MathF.Sin(a)*r*.97f);var hub=f.Hub("Pec joint",default);hub.StartAt=.391f;SpUntil(hub,cracks?1.831f:1.871f,0);var away=Edge(mid,.55f);
            hub.Animate=(p,t)=>{t+=.391f;float w=cracks?Math.Max(0,t-1.053f):0;var set=TwoAlong(-front,SZ);var o=set*(away-strike).Normalized();float shake=.011f*Tap(t);p.Node.Position=pane+set*(away*(1+.021f*Ease(t,.671f,.931f)))+(o*1.13f+front*(.71f+.13f*(g%3)))*w+SZ*(.6f*w-4.3f*w*w)+front*shake;if(p.Node.Position.Z<.05f)p.Node.Position=p.Node.Position with{Z=.05f};p.Node.Basis=set*new Basis(SY,(g%2==0?1:-1)*(3+g*.7f)*w)*new Basis(SX,(g%3-1)*4*w);p.Node.Scale=TwoKeep(Vector3.One*Ease(t,.391f+.011f*g,.551f+.011f*g)*(1-.93f*Ease(w,.55f,.77f))*(cracks?1:1-.95f*Ease(t,1.631f,1.861f)));};
            Vector3[] rim=[strike+(Edge(mid,.07f)-strike),Edge(a0+.03f,.55f),Edge(a0+.03f,.79f+.03f*(k%2)),Edge(mid,.87f),Edge(a1-.03f,.79f+.03f*((k+1)%2)),Edge(a1-.03f,.55f)];TwoCut(f,hub,"Pec pane",rim.Select(v=>v-away).ToArray(),SX*.031f,TwoWardGlass,Surface.Mint,.03f);}
        for(int k=0;k<9;k++){int g=k;float a=k*2.4f;var chip=f.Hub("Pec joint",default);float go=taps[k%4];chip.StartAt=go;SpUntil(chip,go+.291f,0);chip.Animate=(p,t)=>{var o=front*.7f+SZ*MathF.Sin(a)*.9f+x*MathF.Cos(a)*.9f;p.Node.Position=pane+front*.05f+o*(1.3f*t)-SZ*(2.9f*t*t);p.Node.Basis=TwoAlong(o.Normalized(),SZ)*new Basis(SX,t*19);p.Node.Scale=TwoKeep(Vector3.One*(1-.93f*Ease(t,.151f,.281f)));};TwoShard(f,chip,"Pec spark",-SX*.05f,SX*.09f,.021f,4,TwoVeinGold,Surface.Mint,.3f,0);}
        FuryReaction(c,m,1.05f,.057f);HcBurst(c,HcWorld(m),1.05f,3.1f,13);Quake(c,1.05f,.049f,.13f);Brief(f.Light("The knock",pane+face*.4f,2.31f,cracks?TwoVeinGold:TwoWardGlass,Surface.Starburst,.83f),1.021f,.211f,.3f);
        TwoCoat(f,"two_veinwoodpecker",p=>p.Name=="Pec coat"?0:p.Name=="Pec quill"?1:p.Name is "Pec gold" or "Pec beak" or "Pec spark"?2:p.Name=="Pec crest"?3:p.Name=="Pec eye"?4:p.Name=="Pec pane"?5:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.571f,1.05f)*(1-Ease(t,1.671f,2.071f)));s.SetShaderParameter("knock",Math.Max(.45f*Tap(t),Drive(t)));s.SetShaderParameter("crack",Ease(t,.671f,.931f)*.55f+(cracks?.45f:-.35f)*Ease(t,1.041f,1.081f));});
        TwoStrip(f);
        return .871f;
    }

    // ── Mana Burn. A hummingbird. It has to drink its own weight every day and it has just found out about magic.
    float TwoNectarBird(Casting c)
    {
        c.Beats(.671f,.887f,1.871f,2.751f);
        var f=DrillFloor(c,2.751f);int m=c.Marks[0],own=c.Who.Id;var body=TwoBody(c);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);const float big=1.61f;
        SocketLight(f,()=>body()+SZ*.1f,.007f,.271f,TwoNectarRuby);var bloom=q-x*.41f+flat*.31f+SZ*.11f;var way=(x*.95f-flat*.17f-SZ*.07f).Normalized();
        float Dip(float t)=>Ease(t,.971f,1.05f)-Ease(t,1.671f,1.791f);var wait=bloom-way*(1.03f*big);var drink=bloom-way*(.71f*big);
        // It never flies straight to anything. It stands in the air, thinks, is somewhere else, and then it is at the flower.
        float[] when=[.091f,.371f,.531f,.731f,.971f,1.05f,1.671f,1.831f,2.011f,2.531f];Vector3[] at=[body()+SZ*.31f,body()+x*1.13f+SZ*1.53f-flat*.41f,body()+x*1.27f+SZ*1.51f-flat*.43f,wait+SZ*.31f-flat*.21f,wait-way*.17f,drink,drink,wait+SZ*.45f,wait+SZ*.47f-x*.05f,body()+SZ*.31f];
        Vector3 At(float t)=>TwoCourse(t,when,at)+SZ*(.021f*MathF.Sin(t*23))+flat*(.017f*MathF.Sin(t*17));float Gulp(float t)=>MathF.Max(0,MathF.Sin((t-1.13f)*23))*Ease(t,1.091f,1.151f)*(1-Ease(t,1.631f,1.671f));float Full(float t)=>Ease(t,1.111f,1.671f)*(1-Ease(t,2.391f,2.531f));
        var rig=new TwoRig(f,.091f,2.591f,t=>{float home=Ease(t,2.011f,2.131f);var aim=way.Lerp(-x+flat*.31f,home).Normalized();return TwoPose(At(t),TwoAlong(aim,SZ)*new Basis(SY,.09f*MathF.Sin(t*13)),big*(.17f+.83f*Ease(t,.091f,.431f))*(1-.83f*Ease(t,2.271f,2.581f)));});Vector3[] R(float u,float w,float h,float z=0,int n=16)=>TwoRing(SX*u+SZ*z,SY,SZ,w,h,n);
        // The head looks along the beak, and the rest of it hangs underneath like a drop.
        var head=rig.Add("Hum joint",null,SX*.13f+SZ*.13f);TwoFlesh(f,head.Hub,"Hum coat",[R(-.13f,.075f,.08f,-.02f),R(-.03f,.11f,.115f),R(.07f,.1f,.1f),R(.15f,.045f,.045f,-.01f),R(.19f,.021f,.021f,-.015f)],TwoNectarGreen,Surface.Mint);TwoShard(f,head.Hub,"Hum beak",SX*.16f-SZ*.013f,SX*.71f-SZ*.03f,.021f,6,TwoQuickDark,Surface.Mint,.2f,0);foreach(int s in new[]{-1,1}){On(f.Ovoid("Hum eye",SX*.055f+SY*s*.095f+SZ*.025f,SY*s,.027f,.057f,TwoSprayWhite,Surface.Mint),head.Hub);}
        var tongue=rig.Add("Hum joint",head,SX*.7f-SZ*.03f,null,null,t=>-SX*(.19f*(1-Dip(t)))+SX*(.07f*Gulp(t)));TwoPart(f,tongue.Hub,"Hum nectar",TwoSmooth(4,default,SX*.09f-SZ*.01f,SX*.19f+SZ*.01f),SY,'F',.013f,TwoManaPetal,Surface.Mint);
        var chest=rig.Add("Hum joint",head,-SX*.07f-SZ*.05f,t=>new Basis(SY,-1.03f+.09f*MathF.Sin(t*19)-.17f*Dip(t)),t=>1+.09f*Gulp(t)+.15f*Full(t));TwoFlesh(f,chest.Hub,"Hum coat",[R(.03f,.075f,.075f),R(-.09f,.125f,.13f,-.01f),R(-.23f,.15f,.16f,-.02f),R(-.39f,.11f,.12f),R(-.53f,.055f,.06f,.02f),R(-.59f,.03f,.03f,.03f)],TwoNectarGreen,Surface.Mint);
        // The throat: forty scales that are black until something goes down past them.
        for(int r=0;r<6;r++)for(int k=0;k<7;k++){float a=(k-3)*.49f+(r%2)*.24f;var o=SY*MathF.Sin(a)-SZ*MathF.Cos(a);float u=.05f-.055f*r,g=.077f+.0105f*r;TwoPlate(f,chest.Hub,"Hum throat",[SX*u+o*g,SX*(u-.045f)+o*(g*1.13f),SX*(u-.083f)+o*(g*1.1f)],[.027f,.034f,.007f],o,.009f,TwoNectarRuby,Surface.Mint);}
        foreach(int s in new[]{-1,1}){int sd=s;var wing=rig.Add("Hum joint",chest,-SX*.13f+SY*s*.1f+SZ*.07f,t=>new Basis(SX,sd*(.17f+1.13f*MathF.Sin(t*43)))*new Basis(SY,.5f*MathF.Cos(t*43)));for(int k=0;k<9;k++){float v=k/8f;var root=SY*s*(.02f+.13f*v);var tip=SY*s*(.21f+.55f*v)-SX*(.23f-.21f*v*v)+SX*(.05f*v);TwoPlate(f,wing.Hub,"Hum quill",TwoSmooth(5,root,root.Lerp(tip,.5f)+SX*.03f,tip),[.017f,.031f,.037f,.035f,.027f,.005f],SZ,.009f,TwoWardGlass,Surface.Mint);}}
        for(int k=0;k<6;k++){int g=k;var hair=rig.Add("Hum joint",chest,-SX*.55f+SZ*.03f,t=>new Basis(SZ,(.17f+.05f*MathF.Sin(t*9))*(g-2.5f))*new Basis(SY,.35f*Dip(t)+.13f*MathF.Sin(t*11)));TwoPlate(f,hair.Hub,"Hum tail",TwoSmooth(5,default,-SX*.15f,-SX*(.33f+.05f*MathF.Abs(k-2.5f))),[.017f,.033f,.039f,.037f,.027f,.007f],SZ,.011f,TwoNectarGreen,Surface.Mint);}
        // What the foe had ready, opened as a flower. It burns from the rim inward once there is nothing left in it.
        float Wide(float t)=>Ease(t,.431f,.871f);float Burn(float t)=>Ease(t,1.391f,2.071f);var stem=new TwoRig(f,.391f,2.231f,t=>TwoPose(bloom+x*(.13f*Crest((t-1.05f)/.21f)),TwoAlong(-way,SZ)*new Basis(SX,.21f*t),1.13f*Ease(t,.391f,.671f)));
        for(int r=0;r<2;r++)for(int k=0;k<(r==0?8:6);k++){int g=k,ro=r;float a=k*Mathf.Tau/(r==0?8:6)+.3f*r;var petal=stem.Add("Hum joint",null,default,t=>new Basis(SX,a)*new Basis(SY,-(.13f+(ro==0?1.17f:.63f)*Wide(t)+.51f*Burn(t)+.07f*MathF.Sin(t*5+g))));float l=r==0?.73f:.51f;TwoPlate(f,petal.Hub,"Hum petal",TwoSmooth(6,default,SX*l*.4f+SZ*.05f,SX*l*.77f+SZ*.02f,SX*l-SZ*.07f),[.035f,.09f,.137f,.151f,.129f,.077f,.007f],SZ,.015f,TwoManaPetal,Surface.Mint);}
        for(int k=0;k<9;k++){float a=k*2.4f;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);TwoPart(f,stem.Add("Hum joint").Hub,"Hum nectar",TwoSmooth(4,o*.02f,SX*.17f+o*.05f,SX*(.31f+.03f*(k%3))+o*.11f),o.Cross(SX),'F',.013f,TwoManaPetal,Surface.Mint);}
        for(int k=0;k<17;k++){int g=k;float go=1.451f+.027f*k;var ash=f.Hub("Hum joint",default);ash.StartAt=go;SpUntil(ash,go+.471f,0);float a=k*2.4f;ash.Animate=(p,t)=>{var o=flat*MathF.Cos(a)+SZ*MathF.Sin(a);p.Node.Position=bloom+o*(.31f+.21f*(g%3)*.7f)+SZ*(1.31f*t)+x*(.17f*MathF.Sin(t*9+g));p.Node.Basis=TwoAlong(face,SZ)*new Basis(SX,t*7+g);p.Node.Scale=TwoKeep(Vector3.One*Ease(t,0,.07f)*(1-.93f*Ease(t,.231f,.461f)));};TwoShard(f,ash,"Hum cinder",-SZ*.03f,SZ*.07f,.035f,4,TwoManaPetal,Surface.Mint,.5f,.5f);}
        TwoDrawn(f,c,m,1.081f,.83f,.38f,TwoTide,()=>head.Pose(1.3f)*(SX*.13f),.43f);
        FuryReaction(c,m,1.05f,.073f);HcBurst(c,HcWorld(m),1.05f,3.3f,13);Quake(c,1.05f,.045f,.13f);Slivers(f,bloom,-x,1.51f,13,TwoManaPetal,1.053f,.13f);Brief(f.Light("Drinks",bloom+face*.4f,2.51f,TwoManaPetal,Surface.Starburst,.83f),1.021f,.231f,.3f);
        TwoCoat(f,"two_nectarbird",p=>p.Name is "Hum coat" or "Hum tail"?0:p.Name=="Hum throat"?1:p.Name=="Hum quill"?2:p.Name is "Hum beak" or "Hum eye"?3:p.Name is "Hum petal" or "Hum cinder"?4:p.Name=="Hum nectar"?5:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.571f,1.05f)*(1-Ease(t,1.871f,2.271f)));s.SetShaderParameter("full",Full(t));s.SetShaderParameter("burn",p.Name=="Hum cinder"?1:Burn(t));});
        TwoStrip(f);
        return .887f;
    }

    // ── Osira, Basalt Heart. A pomegranate of stone. Every curse that did not take has ripened in it.
    float TwoStonePomegranate(Casting c)
    {
        c.Beats(1.031f,1.391f,2.271f,3.391f);
        var f=DrillFloor(c,3.391f);bool full=!TwoStudy!.Off;int me=c.Who.Id;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var foot=HcFoot(c,me) with{Z=0};var q=HcChest(c,me);var body=TwoBody(c);
        SocketLight(f,TwoPalm(c),.007f,.331f,TwoAril);var vent=foot-flat*1.51f+x*2.97f;const float big=1.37f,R=.93f;float[] beat=[1.6f,1.811f,2.021f];float dress=full?2.151f:1.391f,worn=full?2.391f:1.6f;
        TwoGround(f,"two_ground_obsidian",5,vent,1.63f,.99f,x,.031f,3.351f,TwoRindStone,TwoAril,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.331f,.971f)*(1-Ease(t,2.671f,3.091f))));
        float Up(float t)=>Ease(t,.271f,.891f)-Ease(t,2.771f,3.171f);float Split(float t)=>full?Ease(t,1.031f,1.391f):.31f*Ease(t,1.031f,1.291f);float Beat(float t){float v=0;if(full)foreach(float b in beat)v=Math.Max(v,Crest((t-b+.03f)/.19f));return v;}
        var rig=new TwoRig(f,.271f,3.177f,t=>TwoPose(vent-SZ*(2.71f*(1-Up(t)))+SZ*(1.03f*big+.05f*MathF.Sin(t*2.7f)),new Basis(SX,.09f*MathF.Sin(t*2.1f))*new Basis(SZ,.21f*t),big*(1+.035f*Beat(t))));
        // The inside: a pale heart in six chambers, and in every chamber more than one would think fits.
        var core=rig.Add("Pom joint",null,default,null,t=>1-.09f*Ease(t,full?2.021f:1.5f,full?2.231f:1.7f));TwoFlesh(f,core.Hub,"Pom pith",Enumerable.Range(0,7).Select(j=>{float a=-1.45f+2.9f*j/6;return TwoRing(SZ*(.69f*R*MathF.Sin(a)),SX,SY,.57f*R*MathF.Cos(a)+.01f,.57f*R*MathF.Cos(a)+.01f,18);}).ToArray(),TwoRindSkin,Surface.Mint,2);
        for(int k=0;k<62;k++){float h=1-2*(k+.5f)/62,a=k*2.39996f;var o=(SX*MathF.Cos(a)+SY*MathF.Sin(a))*MathF.Sqrt(1-h*h)+SZ*h;float g=.11f+.02f*(k%3);TwoFlesh(f,core.Hub,"Pom seed",[TwoRing(o*.5f*R,o.Cross(MathF.Abs(o.Z)>.9f?SX:SZ).Normalized(),o.Cross(o.Cross(MathF.Abs(o.Z)>.9f?SX:SZ).Normalized()),g*.45f,g*.45f,6),TwoRing(o*.63f*R,o.Cross(MathF.Abs(o.Z)>.9f?SX:SZ).Normalized(),o.Cross(o.Cross(MathF.Abs(o.Z)>.9f?SX:SZ).Normalized()),g,g,6),TwoRing(o*.73f*R,o.Cross(MathF.Abs(o.Z)>.9f?SX:SZ).Normalized(),o.Cross(o.Cross(MathF.Abs(o.Z)>.9f?SX:SZ).Normalized()),g*.35f,g*.35f,6)],TwoAril,Surface.Mint,2);}
        // Six pieces of rind with a point of the crown on each. They open like a flower. Then they go where they are needed.
        for(int k=0;k<6;k++){int n=k;float a=k*Mathf.Tau/6+.26f;var o=SX*MathF.Cos(a)+SY*MathF.Sin(a);var side=SZ.Cross(o);var hinge=-SZ*(.86f*R)+o*(.17f*R);var mid=-hinge;var limb=rig.Add("Pom hinge",null,hinge,t=>new Basis(side,Split(t)*(.91f+.05f*(n%2))+.03f*Beat(t)));
            var at0=limb;var hub=f.Hub("Pom joint",default);hub.StartAt=.271f;SpUntil(hub,3.161f,0);float ang=n*Mathf.Tau/6+.5f;var ring=x*MathF.Cos(ang)+flat*MathF.Sin(ang);var wear=TwoAlong(SZ.Cross(ring).Normalized(),SZ)*new Basis(SZ,0);
            hub.Animate=(p,t)=>{t+=.271f;var was=at0.Pose(t);float v=Ease(t,dress+.013f*n,worn+.009f*n),sink=Ease(t,2.671f+.03f*n,2.951f+.03f*n);var b0=was.Basis.Orthonormalized().GetRotationQuaternion();var worn_=new Basis(TwoAlong(ring,SZ).Orthonormalized().GetRotationQuaternion()*new Quaternion(SZ,-a));var pos=body() with{Z=0};var goal=pos+ring*(1.23f-.71f*sink)+SZ*(.31f+.17f*(n%2));p.Node.Position=was.Origin.Lerp(goal,v)+SZ*(1.13f*Crest(v))-ring*0;p.Node.Basis=new Basis(b0.Slerp(worn_.GetRotationQuaternion(),v))*new Basis(side,-.17f*v);p.Node.Scale=TwoKeep(Vector3.One*Mathf.Lerp(big,1.07f,v)*(1-.93f*sink));};
            TwoFlesh(f,hub,"Pom rind",Enumerable.Range(0,9).Select(j=>{float e=-1.33f+2.61f*j/8;return TwoRing(mid+o*(R*MathF.Cos(e))+SZ*(R*MathF.Sin(e)),side,(o*MathF.Cos(e)+SZ*MathF.Sin(e)).Normalized(),R*MathF.Cos(e)*.56f+.015f,.075f,14);}).ToArray(),TwoRindStone,Surface.Mint,2);
            TwoPlate(f,hub,"Pom rind",TwoSmooth(5,mid+o*(.19f*R)+SZ*(.93f*R),mid+o*(.21f*R)+SZ*(1.11f*R),mid+o*(.39f*R)+SZ*(1.33f*R)),[.11f,.1f,.095f,.08f,.047f,.007f],o,.035f,TwoRindStone,Surface.Mint);
            // The stamens that dried in the crown still have a spark each.
            for(int j=0;j<3;j++)On(f.Ovoid("Pom seed",mid+o*(.11f*R)+side*(.05f*(j-1))+SZ*((1.03f+.03f*(j%2))*R),SZ,.09f,.035f,TwoAril,Surface.Mint),hub);}
        // One seed for each curse. It is thrown, and it is hot, and the statue takes it in.
        if(full)for(int k=0;k<3;k++){int n=k;float leave=beat[k]-.171f,land=beat[k];var big_=f.Hub("Pom joint",default);big_.StartAt=1.331f;SpUntil(big_,land+.331f,0);float a=-.9f+.9f*k;big_.Animate=(p,t)=>{t+=1.331f;var r=rig.Root(t);var seat=r.Origin+(face*.87f+x*(MathF.Sin(a)*.45f)+SZ*(.41f*MathF.Cos(a))).Normalized()*(.79f*R*big);var goal=q+face*.41f+SZ*(.17f-.17f*n)+x*(.17f*(n-1));float v=Math.Clamp((t-leave)/(land-leave),0,1),sink=Ease(t,land,land+.321f);p.Node.Position=seat.Lerp(goal,v)+SZ*(.71f*Crest(v))-face*(.45f*sink);p.Node.Basis=TwoAlong((goal-seat).Normalized(),SZ)*new Basis(SX,t*9+n);p.Node.Scale=TwoKeep(Vector3.One*Ease(t,1.331f,1.451f)*(1-.93f*sink));};
            TwoFlesh(f,big_,"Pom gem",[TwoRing(-SX*.37f,SY,SZ,.04f,.04f,7),TwoRing(-SX*.17f,SY,SZ,.19f,.19f,7),TwoRing(SX*.13f,SY,SZ,.25f,.23f,7),TwoRing(SX*.31f,SY,SZ,.1f,.1f,7)],TwoAril,Surface.Mint,3);for(int j=0;j<4;j++){int g=j;var drip=f.Hub("Pom joint",default);drip.StartAt=leave+.03f*j;SpUntil(drip,leave+.03f*j+.391f,0);drip.Animate=(p,t)=>{float s=leave+.03f*g;float v=(s-leave)/(land-leave);var from=rig.Root(s).Origin.Lerp(q,Math.Min(1,v))+SZ*(.71f*Crest(v)+.3f);p.Node.Position=from-SZ*(2.7f*t*t)+x*(.31f*MathF.Sin(g*3f)*t);p.Node.Basis=TwoAlong(SZ,x);p.Node.Scale=TwoKeep(Vector3.One*(1-.93f*Ease(t,.221f,.381f)));};TwoFlesh(f,drip,"Pom gem",[TwoRing(-SX*.05f,SY,SZ,.035f,.035f,7),TwoRing(SX*.11f,SY,SZ,.007f,.007f,7)],TwoAril,Surface.Mint,2);}
            Quake(c,beat[k],.057f-.007f*k,.13f);Brief(f.Light("Taken in",q+face*.5f,2.31f,TwoAril,Surface.Starburst,.83f),beat[k]-.02f,.211f,.3f);}
        Brief(f.Light("Rind shut",q+face*.9f,2.51f,TwoRindSkin,Surface.Starburst,.71f),worn-.02f,.261f,.3f);Quake(c,worn,.051f,.13f);
        TwoCoat(f,"two_stonepomegranate",p=>p.Name=="Pom rind"?0:p.Name=="Pom pith"?1:p.Name=="Pom seed"?2:p.Name=="Pom gem"?3:-1,(p,s,t)=>{s.SetShaderParameter("wake",full?Ease(t,.871f,1.6f)*(1-Ease(t,2.571f,3.071f)):.13f*Ease(t,.871f,1.6f));s.SetShaderParameter("beat",Beat(t));s.SetShaderParameter("spent",Ease(t,full?2.021f:.2f,full?2.271f:.3f));});
        TwoStrip(f);
        return 1.391f;
    }
}
