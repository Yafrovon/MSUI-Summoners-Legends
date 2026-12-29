using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Felhunter, the signatures: a nose that can follow a spell home, a frame with hounds for holes, a beast that eats dreams,
// and a snake that was never told which end of it is the front.
public partial class Valley
{
    static readonly Color TwoPillWood=new("2a3a2f"),TwoPillIron=new("8fa79a"),TwoBakuMilk=new("f4efff"),TwoBakuNight=new("2a2250"),TwoBakuGold=new("ffdc8a"),TwoTwinBlack=new("241033"),TwoTwinRose=new("ff4f8a"),TwoTwinLime=new("b8ff57");

    // ── Ulro. Spell Scent. A great anteater with a comet for a stripe. It does not look for the spell. It smells who wrote it.
    float TwoCometAnteater(Casting c)
    {
        c.Beats(1.031f,1.391f,2.271f,3.391f);
        var f=DrillFloor(c,3.391f);int m=c.Marks[0],own=c.Who.Id;bool boon=!TwoStudy!.Off;int giver=TwoStudy.Foes.FirstOrDefault(i=>i!=m,m);var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var body=TwoBody(c);
        SocketLight(f,()=>body()+SZ*.23f+x*.31f,.007f,.331f,TwoAntStripe);const float big=1.47f;
        var start=HcFoot(c,own)+flat*1.31f+x*.51f;start.Z=.71f;TwoGround(f,"two_ground_kennel",4,start with{Z=0},1.67f,1.07f,x,.031f,3.363f,TwoAntSlate,TwoAntStripe,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.231f,.571f)*(1-Ease(t,2.871f,3.231f))));var stand=q-x*2.77f+flat*1.21f;stand.Z=.71f;float Walk(float t)=>Ease(t,.471f,.571f)*(1-Ease(t,1.071f,1.171f))+Ease(t,2.371f,2.471f)*(1-Ease(t,3.031f,3.131f));
        Vector3 At(float t){float u=Ease(t,.471f,1.131f)-Ease(t,2.371f,3.091f);float up=Ease(t,.111f,.451f)-Ease(t,3.031f,3.271f);return start.Lerp(stand,u)+SZ*(.05f*MathF.Abs(MathF.Sin(t*11))*Walk(t)-2.3f*(1-up));}
        Basis Lie(float t){var d=((q-stand) with{Z=0}).Normalized().Lerp(x,.35f).Normalized();float turn=Ease(t,2.331f,2.491f);return TwoAlong(d.Rotated(SZ,MathF.PI*turn),SZ);}
        var rig=new TwoRig(f,.111f,3.277f,t=>TwoPose(At(t),Lie(t),big));Vector3[] R(float u,float w,float h,float z=0)=>TwoRing(SX*u+SZ*z,SY,SZ,w,h,16);
        var trunk=rig.Add("Ant trunk",null,default,t=>new Basis(SY,.05f*MathF.Sin(t*11)*Walk(t)));TwoFlesh(f,trunk.Hub,"Ant hide",[R(-.51f,.11f,.13f,.05f),R(-.37f,.2f,.23f,.02f),R(-.05f,.21f,.25f,.03f),R(.23f,.19f,.25f,.05f),R(.43f,.13f,.17f,.09f)],TwoAntSlate,Surface.Mint);
        // The coat hangs in strands from the spine to the knee, and every strand ends in a little of the sky.
        foreach(int s in new[]{-1,1})for(int k=0;k<23;k++){float u=.41f-.041f*k,d=.05f*(k*7%5);TwoPart(f,trunk.Hub,"Ant plume",TwoSmooth(5,SX*u+SY*s*.15f+SZ*(.17f-.03f*(k%3)),SX*(u-.05f)+SY*s*.225f+SZ*.01f,SX*(u-.13f)+SY*s*(.235f+.013f*(k%2))-SZ*(.13f+d),SX*(u-.25f)+SY*s*.21f-SZ*(.21f+d)),SX,'F',.021f+.004f*(k%3),TwoAntSlate,Surface.Mint);}
        foreach(int s in new[]{-1,1})TwoPlate(f,trunk.Hub,"Ant stripe",TwoSmooth(7,SX*.53f+SY*s*.13f+SZ*.0f,SX*.25f+SY*s*.205f+SZ*.07f,-SX*.05f+SY*s*.215f+SZ*.15f,-SX*.41f+SY*s*.15f+SZ*.22f),[.03f,.07f,.08f,.075f,.06f,.045f,.025f,.005f],SY*s,.017f,TwoAntStripe,Surface.Mint);
        // The tail is a comet's. It is as long as the rest of the beast and it never quite stops arriving.
        var tail=rig.Add("Ant tail",trunk,-SX*.49f+SZ*.07f,t=>new Basis(SZ,.23f*MathF.Sin(t*3.7f))*new Basis(SY,.13f+.11f*MathF.Sin(t*5)));for(int k=0;k<17;k++){float a=k*2.4f,l=.71f+.13f*(k%4);var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);TwoPlate(f,tail.Hub,"Ant plume",TwoSmooth(5,o*.05f,-SX*(l*.37f)+o*.17f,-SX*(l*.77f)+o*.21f,-SX*(l*1.31f)+o*(.07f+.05f*(k%3))-SZ*.09f),[.03f,.065f,.085f,.08f,.05f,.005f],o,.019f,k%3==0?TwoAntStripe:TwoAntSlate,Surface.Mint);}
        foreach(int s in new[]{-1,1})foreach(int e in new[]{1,-1}){int en=e;float ph=(e>0?0:1.57f)+(s>0?0:3.14f);var hip=rig.Add("Ant leg",trunk,SX*(e>0?.31f:-.33f)+SY*s*.15f-SZ*.05f,t=>new Basis(SY,.47f*MathF.Sin(t*11+ph)*Walk(t)));TwoFlesh(f,hip.Hub,"Ant hide",[TwoRing(SZ*.11f,SX,SY,.11f,.07f,12),TwoRing(-SZ*.13f,SX,SY,.1f,.08f,12),TwoRing(-SZ*.33f,SX,SY,.07f,.07f,12),TwoRing(-SZ*.41f,SX,SY,.09f,.075f,12),TwoRing(-SZ*.44f,SX,SY,.07f,.06f,12)],TwoAntSlate,Surface.Mint);if(e>0)for(int k=0;k<3;k++)TwoPart(f,hip.Hub,"Ant claw",TwoSmooth(4,SX*.05f+SY*.04f*(k-1)-SZ*.39f,SX*.17f+SY*.05f*(k-1)-SZ*.37f,SX*.21f+SY*.05f*(k-1)-SZ*.44f),SY,'F',.017f,TwoToothBone,Surface.Mint);}
        var neck=rig.Add("Ant head",trunk,SX*.41f+SZ*.11f,t=>new Basis(SZ,.19f*MathF.Sin(t*6.7f)*Ease(t,.431f,.531f)*(1-Ease(t,1.071f,1.171f))+(boon?-.0f+.41f*Ease(t,1.831f,1.951f)*(1-Ease(t,2.251f,2.351f)):0))*new Basis(SY,.37f*(1-Ease(t,1.071f,1.231f))-.13f*Ease(t,1.071f,1.231f)));
        TwoFlesh(f,neck.Hub,"Ant hide",[R(-.13f,.12f,.14f),R(.03f,.105f,.11f),R(.21f,.075f,.075f,-.01f),R(.47f,.05f,.047f,-.03f),R(.71f,.039f,.037f,-.06f),R(.77f,.025f,.025f,-.065f)],TwoAntSlate,Surface.Mint);
        foreach(int s in new[]{-1,1}){On(f.Ovoid("Ant eye",SX*.13f+SY*s*.085f+SZ*.045f,SY*s+SX*.4f,.05f,.043f,TwoAntStripe,Surface.Mint),neck.Hub);TwoPlate(f,neck.Hub,"Ant hide",TwoSmooth(3,-SX*.03f+SY*s*.09f+SZ*.07f,-SX*.05f+SY*s*.13f+SZ*.13f,-SX*.07f+SY*s*.14f+SZ*.18f),[.03f,.045f,.04f,.015f],SX,.021f,TwoAntSlate,Surface.Mint);}
        // It smells along the lawn. Small lit prints show under its nose, and they lead from the one who has the spell to the one who gave it.
        Vector3 Snout(float t)=>neck.Pose(t)*(SX*.77f-SZ*.065f);
        // Three strokes of one tongue. It takes the blessing, it strikes, and it goes on to the giver.
        void Lick(Vector3 to,float at,float touch,float back,Color hue,float fat){const int joints=11;Vector3 P(float v,float t){var a=Snout(t);float u=Ease(t,at,touch)-Ease(t,touch+.071f,back);var b=a.Lerp(to,u);return a.Lerp(b,v)+SZ*(.41f*Crest(v)*u)+flat*(.13f*MathF.Sin(v*9-t*31)*Crest(v)*u);}
            for(int j=0;j<joints;j++){int i=j;TwoPart(f,TwoCord(f,"Ant tongue",at,back+.003f,t=>P(i/(float)joints,t),t=>P((i+1.09f)/joints,t)),"Ant tongue",[-SX*.5f,default,SX*.5f],SY,'F',fat*(1-.045f*i),hue,Surface.Mint);}
            var tip=f.Hub("Ant tongue",default);tip.StartAt=at;SpUntil(tip,back+.003f,0);tip.Animate=(p,t)=>{p.Node.Position=P(1,t+at);p.Node.Basis=Basis.Identity;p.Node.Scale=Vector3.One;};On(f.Ovoid("Ant tongue",default,x,fat*3.7f,fat*3.1f,hue,Surface.Mint),tip);}
        var over=HcCrown(c,m)+SZ*1.0f;
        if(boon){Lick(over,1.151f,1.251f,1.451f,TwoTongueRose,.037f);var gift=f.Hub("Ant morsel",default);gift.StartAt=1.091f;SpUntil(gift,1.631f,0);gift.Animate=(p,t)=>{t+=1.091f;float u=Ease(t,1.311f,1.451f);var a=over.Lerp(Snout(t),u)+SZ*(.41f*Crest(u)*0);float g=Ease(t,1.451f,1.621f);p.Node.Position=a.Lerp(neck.Pose(t)*(SX*.0f),g);p.Node.Basis=TwoAlong(face,SZ)*new Basis(SX,t*8);p.Node.Scale=TwoKeep(Vector3.One*(Ease(t,1.091f,1.151f)*(1-.71f*Ease(t,1.391f,1.471f))));};for(int k=0;k<6;k++){float a=k*1.0472f;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);TwoShard(f,gift,"Ant morsel",o*.09f,o*.39f,.071f,4,TwoNutGold,Surface.Mint,.4f,0);}On(f.Ovoid("Ant morsel",default,SX,.19f,.31f,TwoNutGold,Surface.Mint),gift);}
        Lick(q+face*.1f,1.491f,1.6f,1.831f,TwoTongueRose,.053f);
        if(boon){var g=HcChest(c,giver);Lick(g+SZ*.31f,1.871f,1.991f,2.271f,TwoTongueRose,.043f);TwoDrawn(f,c,giver,1.991f,.87f,.57f,TwoTide,()=>Snout(2.13f),.31f);
            var first=q with{Z=.05f};var last=g with{Z=.05f};for(int k=0;k<9;k++){int n=k;float at=1.631f+.031f*k;var print=f.Hub("Ant print",default);print.StartAt=at;SpUntil(print,2.571f,0);print.Animate=(p,t)=>{p.Node.Position=first.Lerp(last,(n+.5f)/9)+(last-first).Normalized().Cross(SZ)*(.13f*(n%2*2-1))+SZ*.02f;p.Node.Basis=Basis.Identity;p.Node.Scale=TwoKeep(Vector3.One*(Ease(t,0,.09f)*(1-Ease(t+at,2.391f,2.561f))));};On(f.Ovoid("Ant print",default,SX,.17f,.13f,TwoAntStripe,Surface.Mint),print);for(int j=0;j<3;j++)On(f.Ovoid("Ant print",SX.Rotated(SZ,(j-1)*.7f)*.15f,SX,.07f,.06f,TwoAntStripe,Surface.Mint),print);}
            Brief(f.Light("Giver found",g+SZ*.31f+face*.5f,2.1f,TwoAntStripe,Surface.Starburst,.8f),1.961f,.231f,.3f);FuryReaction(c,giver,1.991f,.037f);}
        else TwoDrawn(f,c,m,1.6f,.77f,.61f,TwoTide,()=>q+x*.9f-SZ*1.3f,.41f);
        // What was taken goes down the snout, along the stripe, and out of the tail into the hunter.
        if(boon)for(int k=0;k<6;k++){int n=k;float at=2.291f+.043f*k;var cell=f.Hub("Ant cell",default);cell.StartAt=at;SpUntil(cell,at+.571f,0);cell.Animate=(p,t)=>{float u=t/.571f;var a=u<.6f?trunk.Pose(t+at)*(SX*(.41f-1.51f*(u/.6f))+SY*.23f+SZ*.17f):trunk.Pose(t+at)*(-SX*1.1f+SZ*.17f);p.Node.Position=a.Lerp(body()+SZ*1.4f,Ease(u,.6f,1));p.Node.Basis=TwoAlong(x,SZ);p.Node.Scale=TwoKeep(Vector3.One*Ease(u,0,.1f));};TwoBlock(f,cell,"Eel cell",default,SZ,SX,.15f,.045f,.035f,TwoTide,Surface.Mint,.03f);}
        FuryReaction(c,m,1.6f,.091f);HcBurst(c,HcWorld(m),1.6f,4.1f,17);Quake(c,1.6f,.071f,.16f);Slivers(f,q,x,2.17f,17,TwoAntStripe,1.605f,.16f);Brief(f.Light("Tongue lands",q+face*.6f,3.01f,TwoTongueRose,Surface.Starburst,.86f),1.571f,.241f,.3f);
        TwoCoat(f,"two_cometnose",p=>p.Name=="Ant hide"?0:p.Name=="Ant stripe"?1:p.Name=="Ant plume"?2:p.Name=="Ant claw"?3:p.Name=="Ant eye"?4:p.Name=="Ant tongue"?5:p.Name=="Ant morsel"?6:p.Name is "Ant print" or "Eel cell"?7:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.671f,1.391f)*(1-Ease(t,2.671f,3.071f)));s.SetShaderParameter("fed",boon?Ease(t,1.471f,1.671f)*(1-Ease(t,2.671f,2.971f)):0f);s.SetShaderParameter("gone",p.Name.StartsWith("Ant p")&&p.Name!="Ant plume"||p.Name is "Ant tongue" or "Eel cell" or "Ant morsel"?0f:0f);});
        TwoStrip(f);
        return 1.391f;
    }

    // ── Threk. Empty Kennel. A frame of black wood grows up round the foe. The holes in it are mouths, and they have been empty a long time.
    float TwoHoundPillory(Casting c)
    {
        c.Beats(1.031f,1.391f,2.271f,3.391f);
        var f=DrillFloor(c,3.391f);int m=c.Marks[0];bool bare=!TwoStudy!.Off;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var foot=HcFoot(c,m) with{Z=0};var body=TwoBody(c);
        SocketLight(f,()=>body()+SZ*.23f+x*.31f,.007f,.331f,TwoFelEye);var seat=foot+flat*.31f;float neck=q.Z+.31f;
        TwoGround(f,"two_ground_kennel",3,foot+flat*.13f,1.61f,1.07f,x,.111f,3.351f,TwoPillIron,TwoFelEye,0,(s,t)=>s.SetShaderParameter("run",Ease(t,.971f,1.6f)*(1-Ease(t,2.371f,2.771f))));
        float Up(float t)=>Ease(t,.391f,.891f)-Ease(t,2.631f,3.171f);float Shut(float t)=>Ease(t,1.511f,1.6f)-Ease(t,2.431f,2.591f);
        var rig=new TwoRig(f,.391f,3.177f,t=>TwoPose(seat-SZ*(4.1f*(1-Up(t))),TwoAlong(face with{Z=0},SZ),1));
        // Local axes: X toward the camera, Y across, Z up.
        foreach(int s in new[]{-1,1}){TwoFlesh(f,rig.Add("Pill post").Hub,"Pill wood",Enumerable.Range(0,9).Select(k=>{float z=-.31f+k*.41f;return TwoRing(SY*(s*(.97f+.05f*MathF.Sin(k*1.7f)))+SX*(.05f*MathF.Cos(k*2.1f))+SZ*z,SX,SY,.13f-.004f*k,.13f-.004f*k,10);}).ToArray(),TwoPillWood,Surface.Mint);
            for(int k=0;k<4;k++)TwoPart(f,rig.Add("Pill root").Hub,"Pill wood",TwoSmooth(4,SY*s*.97f+SZ*.41f,SY*s*(1.07f+.05f*k)+SX*(.17f*(k-1.5f))+SZ*.17f,SY*s*(1.21f+.07f*k)+SX*(.31f*(k-1.5f))-SZ*.09f),SX,'F',.047f,TwoPillWood,Surface.Mint);
            // A chain with no hound on it hangs from each post. Its collar is open.
            for(int k=0;k<5;k++){int n=k;var link=rig.Add("Pill chain",null,SY*s*1.07f+SX*.13f+SZ*(neck+.05f-.13f*k),t=>new Basis(SZ,n%2*1.571f)*new Basis(SX,.13f*MathF.Sin(t*5+n)));TwoPart(f,link.Hub,"Pill iron",Enumerable.Range(0,11).Select(j=>{float a=j*Mathf.Tau/10;return SY*(.045f*MathF.Cos(a))+SZ*(.085f*MathF.Sin(a));}).ToArray(),SX,'F',.017f,TwoPillIron,Surface.Mint);}}
        // Two boards, cut so that a neck and two wrists go between them. The upper one is a hound's brow and muzzle, the lower one its jaw.
        foreach(int up in new[]{1,-1}){int u=up;var board=rig.Add(up>0?"Pill upper":"Pill lower",null,SZ*neck,t=>new Basis(SX,u>0?.05f*MathF.Sin(t*31)*Crest((t-1.6f)/.23f):0),null,t=>SZ*(u*(u>0?.83f*(1-Shut(t)):.11f*(1-Shut(t)))));
            foreach(int slab in new[]{0,1}){}
            TwoCutHoled(f,board.Hub,up);
            // Teeth round the neck and round the wrists, and iron along the edge that shuts.
            for(int k=0;k<7;k++){float a=(k+.5f)*MathF.PI/7;TwoShard(f,board.Hub,"Pill tooth",SY*(.33f*MathF.Cos(a))+SZ*(up*.33f*MathF.Sin(a))+SX*.09f,SY*(.21f*MathF.Cos(a))+SZ*(up*.19f*MathF.Sin(a))+SX*.11f,.033f,5,TwoToothBone,Surface.Mint,.1f,0);}
            foreach(int s in new[]{-1,1}){for(int k=0;k<4;k++){float a=(k+.5f)*MathF.PI/4;TwoShard(f,board.Hub,"Pill tooth",SY*(s*.63f+.16f*MathF.Cos(a))+SZ*(up*.16f*MathF.Sin(a))+SX*.09f,SY*(s*.63f+.09f*MathF.Cos(a))+SZ*(up*.08f*MathF.Sin(a))+SX*.1f,.021f,4,TwoToothBone,Surface.Mint,.1f,0);}
                if(up>0){On(f.Ovoid("Pill eye",SY*s*.19f+SZ*.47f+SX*.1f,SX+SY*s*.3f,.27f,.13f,TwoFelEye,Surface.Mint),board.Hub);TwoPlate(f,board.Hub,"Pill wood",TwoSmooth(4,SY*s*.27f+SZ*.51f+SX*.05f,SY*s*.41f+SZ*.77f+SX*.02f,SY*s*.45f+SZ*1.03f-SX*.05f),[.11f,.13f,.1f,.05f,.005f],SX,.06f,TwoPillWood,Surface.Mint);On(f.Ovoid("Pill eye",SY*s*.63f+SZ*.27f+SX*.1f,SX,.1f,.05f,TwoFelEye,Surface.Mint),board.Hub);}
                TwoBlock(f,board.Hub,"Pill iron",SY*s*.93f+SZ*(up*.17f),SZ,SX,.15f,.05f,.11f,TwoPillIron,Surface.Mint,.02f);}
            if(up>0){TwoFlesh(f,board.Hub,"Pill wood",[TwoRing(SZ*.43f+SX*.05f,SY,SZ,.13f,.11f,12),TwoRing(SZ*.39f+SX*.21f,SY,SZ,.11f,.1f,12),TwoRing(SZ*.35f+SX*.37f,SY,SZ,.085f,.075f,12),TwoRing(SZ*.34f+SX*.41f,SY,SZ,.03f,.03f,12)],TwoPillWood,Surface.Mint);On(f.Ovoid("Pill iron",SZ*.38f+SX*.41f,SX,.09f,.07f,TwoPillIron,Surface.Mint),board.Hub);}
        }
        // If nothing guards the foe, a muzzle swings over from the side and takes the voice too.
        if(bare){var gag=rig.Add("Pill gag",null,SY*.41f+SZ*(neck+.13f)+SX*.37f,t=>new Basis(SZ,-1.9f*(1-Ease(t,1.831f,1.971f)+Ease(t,2.371f,2.451f))),t=>Ease(t,1.771f,1.831f));for(int k=0;k<5;k++)TwoPart(f,gag.Hub,"Pill iron",TwoSmooth(5,SY*0+SZ*(.13f-.065f*k),-SY*.21f+SX*.13f+SZ*(.12f-.06f*k),-SY*.43f+SX*.17f+SZ*(.12f-.06f*k),-SY*.65f+SX*.13f+SZ*(.12f-.06f*k),-SY*.83f+SZ*(.13f-.065f*k)),SZ,'F',.021f,TwoPillIron,Surface.Mint);for(int k=0;k<4;k++)TwoPart(f,gag.Hub,"Pill iron",[-SY*(.17f+.17f*k)+SX*.14f+SZ*.15f,-SY*(.17f+.17f*k)+SX*.17f,-SY*(.17f+.17f*k)+SX*.14f-SZ*.15f],SY,'F',.019f,TwoPillIron,Surface.Mint);}

        FuryReaction(c,m,1.6f,.095f);HcBurst(c,HcWorld(m),1.6f,4.3f,17);Quake(c,1.6f,.089f,.17f);Slivers(f,q+SZ*.3f+face*.4f,x,2.07f,17,TwoFelEye,1.605f,.16f);Brief(f.Light("Boards shut",q+SZ*.27f+face*.7f,3.11f,TwoFelEye,Surface.Starburst,.86f),1.571f,.241f,.3f);
        TwoCoat(f,"two_houndframe",p=>p.Name=="Pill wood"?0:p.Name=="Pill iron"?1:p.Name=="Pill tooth"?2:p.Name=="Pill eye"?3:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,1.031f,1.6f)*(1-Ease(t,2.471f,2.871f)));s.SetShaderParameter("bite",Crest((t-1.571f)/.43f));});
        TwoStrip(f);
        return 1.391f;
    }
    // The two halves of the frame, sawn out of planks a hand thick. The cuts are for one neck and two wrists.
    static void TwoCutHoled(Sculpt f,Piece hub,int up)
    {
        // Between the holes the plank is whole, so it is built from the pieces that a saw would leave, set edge to edge.
        void Arc(float y,float r,float top0,float top1){const int n=8;for(int k=0;k<n;k++){float a=MathF.PI-k*MathF.PI/n,b=MathF.PI-(k+1)*MathF.PI/n;float ya=y+r*MathF.Cos(a),yb=y+r*MathF.Cos(b);float ta=Mathf.Lerp(top0,top1,k/(float)n),tb=Mathf.Lerp(top0,top1,(k+1f)/n);TwoCut(f,hub,"Pill wood",[SY*ya+SZ*(up*r*MathF.Sin(a)),SY*yb+SZ*(up*r*MathF.Sin(b)),SY*yb+SZ*(up*tb),SY*ya+SZ*(up*ta)],SX*.075f,TwoPillWood,Surface.Mint,.02f);}}
        void Slab(float a,float b,float ta,float tb)=>TwoCut(f,hub,"Pill wood",[SY*a,SY*b,SY*b+SZ*(up*tb),SY*a+SZ*(up*ta)],SX*.075f,TwoPillWood,Surface.Mint,.02f);
        float crown=up>0?.67f:.49f;Slab(-.95f,-.76f,.31f,.36f);Arc(-.63f,.13f,.36f,.41f);Slab(-.5f,-.29f,.41f,.53f);Arc(0,.29f,.53f+.0f*crown,.53f);Slab(.29f,.5f,.53f,.41f);Arc(.63f,.13f,.41f,.36f);Slab(.76f,.95f,.36f,.31f);
        if(up>0)TwoCut(f,hub,"Pill wood",[SY*-.31f+SZ*.51f,SY*.31f+SZ*.51f,SY*.23f+SZ*.71f,SY*.0f+SZ*.79f,SY*-.23f+SZ*.71f],SX*.075f,TwoPillWood,Surface.Mint,.03f);
    }

    // ── Esha. Collar of Wards. A baku walks on small clouds. It eats bad dreams as a rule, but a ward is only a dream of being safe.
    float TwoDreamTapir(Casting c)
    {
        c.Beats(1.031f,1.391f,2.271f,3.391f);
        var f=DrillFloor(c,3.391f);int own=c.Who.Id,foe=TwoStudy!.Foes.Length>0?TwoStudy.Foes[0]:c.Marks[0];bool failed=TwoStudy.Awake||TwoStudy.Miss;int ally=failed?own:TwoStudy.Low.FirstOrDefault(i=>i!=own,TwoStudy.Team.FirstOrDefault(i=>i!=own,own));bool pays=!failed||TwoStudy.Awake;
        var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,foe);var a0=HcChest(c,ally);var body=TwoBody(c);const float big=1.33f;
        SocketLight(f,()=>body()+SZ*.23f+x*.31f,.007f,.331f,TwoBakuGold);
        var spring=HcChest(c,own)+SZ*.21f;var before=q-x*2.11f+flat*.71f+SZ*.61f;var last=a0+x*1.31f+SZ*.67f-flat*.31f;
        Vector3 At(float t){float u=Ease(t,.391f,1.171f),v=Ease(t,1.811f,2.331f),w=Ease(t,2.771f,3.151f);var a=spring.Lerp(before,u)+SZ*(.71f*Crest(u));a=a.Lerp(last,v)+SZ*(.67f*Crest(v));return a.Lerp(spring,w)+SZ*(.05f*MathF.Sin(t*5));}
        Basis Lie(float t){float turn=Ease(t,1.791f,2.011f);var d=(x*.93f+flat*.21f).Normalized().Rotated(SZ,MathF.PI*turn);return TwoAlong(d,SZ);}
        float Fed(float t)=>failed?0:Ease(t,1.411f,1.671f)-Ease(t,2.371f,2.671f);
        var rig=new TwoRig(f,.131f,3.171f,t=>TwoPose(At(t),Lie(t),big*Ease(t,.131f,.471f)*(1-.8f*Ease(t,2.991f,3.151f))));Vector3[] R(float u,float w,float h,float z=0)=>TwoRing(SX*u+SZ*z,SY,SZ,w,h,18);
        var trunk=rig.Add("Baku trunk");var belly=rig.Add("Baku belly",trunk,default,null,t=>1+.27f*Fed(t));TwoFlesh(f,trunk.Hub,"Baku night",[R(-.17f,.13f,.15f,.01f),R(-.03f,.19f,.21f,.01f),R(.17f,.21f,.23f,.02f),R(.33f,.16f,.18f,.05f),R(.41f,.13f,.14f,.07f)],TwoBakuNight,Surface.Mint);
        // From the ribs back it is weather. Nineteen banks of cloud lie over one another, and the last of them are drawn out into wisps.
        for(int k=0;k<19;k++){float g=k*2.4f,u=k/18f,wide=.17f*MathF.Sqrt(Math.Max(.03f,1-u*u));int n=k;var puff=rig.Add("Baku puff",belly,-SX*(.01f+.77f*u*u+.13f*u)+SY*(wide*MathF.Cos(g))+SZ*(wide*.9f*MathF.Sin(g)+.01f+.15f*u*u),t=>new Basis(SX,.3f*MathF.Sin(t*1.7f+n)),t=>.93f+.09f*MathF.Sin(t*3.1f+n*1.3f));On(f.Ovoid("Baku cloud",default,(SX-SZ*.2f*u).Normalized(),.45f*(1-.73f*u),.51f*(1-.31f*u)+.23f*u*u,TwoBakuMilk,Surface.Mint),puff.Hub);}
        foreach(int s in new[]{-1,1})foreach(int e in new[]{1,-1}){float ph=(e>0?0:1.57f)+(s>0?0:3.14f);var hip=rig.Add("Baku leg",trunk,SX*(e>0?.23f:-.29f)+SY*s*.13f-SZ*.13f,t=>new Basis(SY,.41f*MathF.Sin(t*9+ph)*(Ease(t,.391f,.491f)*(1-Ease(t,1.071f,1.171f))+Ease(t,1.811f,1.911f)*(1-Ease(t,2.231f,2.331f)))));TwoFlesh(f,hip.Hub,"Baku night",[TwoRing(SZ*.07f,SX,SY,.09f,.07f,12),TwoRing(-SZ*.11f,SX,SY,.08f,.07f,12),TwoRing(-SZ*.27f,SX,SY,.065f,.06f,12),TwoRing(-SZ*.31f,SX,SY,.075f,.07f,12)],TwoBakuNight,Surface.Mint);
            // Under every foot there is a cloud just big enough to stand on.
            var cloud=rig.Add("Baku cloud",hip,-SZ*.37f,null,t=>1+.17f*MathF.Sin(t*9+ph));for(int k=0;k<5;k++){float an=k*1.2566f;On(f.Ovoid("Baku cloud",SX*(.1f*MathF.Cos(an))+SY*(.1f*MathF.Sin(an)),SX,.17f+.03f*(k%2),.11f,TwoBakuMilk,Surface.Mint),cloud.Hub);}}
        var neck=rig.Add("Baku head",trunk,SX*.33f+SZ*.11f,t=>new Basis(SY,-.05f+.23f*MathF.Sin(t*2.7f)*(1-Ease(t,1.031f,1.171f))-.21f*Ease(t,1.031f,1.171f)));TwoFlesh(f,neck.Hub,"Baku night",[R(-.13f,.15f,.17f),R(.05f,.15f,.16f,.03f),R(.19f,.115f,.12f,.01f),R(.31f,.075f,.08f,-.02f)],TwoBakuNight,Surface.Mint);
        foreach(int s in new[]{-1,1}){On(f.Ovoid("Baku eye",SX*.14f+SY*s*.12f+SZ*.07f,SY*s+SX*.6f,.065f,.05f,TwoBakuGold,Surface.Mint),neck.Hub);TwoPlate(f,neck.Hub,"Baku hide",TwoSmooth(3,-SX*.01f+SY*s*.11f+SZ*.13f,-SX*.05f+SY*s*.17f+SZ*.23f,-SX*.09f+SY*s*.18f+SZ*.31f),[.045f,.075f,.06f,.013f],SX,.025f,TwoBakuMilk,Surface.Mint);TwoPart(f,neck.Hub,"Baku tusk",TwoSmooth(4,SX*.25f+SY*s*.07f-SZ*.05f,SX*.35f+SY*s*.11f-SZ*.09f,SX*.43f+SY*s*.12f+SZ*.0f),SY,'F',.017f,TwoToothBone,Surface.Mint);}
        for(int k=0;k<13;k++){int n=k;var lock_=rig.Add("Baku lock",trunk,SX*(.41f-.045f*k)+SY*(.05f*(k%3-1))+SZ*(.25f-.004f*k),t=>new Basis(SX,.17f*MathF.Sin(t*5+n*.9f)+.35f*(n%3-1)));TwoPart(f,lock_.Hub,"Baku mane",TwoSmooth(6,default,-SX*.07f+SZ*.13f,-SX*.19f+SZ*(.21f+.03f*(k%4)),-SX*.29f+SZ*(.17f+.03f*(k%4)),-SX*.27f+SZ*.11f),SY,'F',.027f,TwoBakuGold,Surface.Mint);}
        // The snout is a short trunk that can point. Five rings of it stretch when it draws in and again when it blows.
        float Draw(float t)=>Ease(t,1.171f,1.311f)*(1-Ease(t,1.631f,1.751f))+Ease(t,2.271f,2.371f)*(1-Ease(t,2.611f,2.711f))*(pays&&!failed?1:0);TwoLimb seg=neck;for(int k=0;k<5;k++){int n=k;seg=rig.Add("Baku snout",seg,n==0?SX*.29f-SZ*.01f:SX*.07f,t=>new Basis(SY,Mathf.Lerp(.29f,-.09f,Draw(t))+.07f*MathF.Sin(t*7+n)),null,t=>SX*(.05f*Draw(t)));float r=.083f-.008f*k;TwoSolid(f,seg.Hub,"Baku night",[TwoRing(-SX*.05f,SY,SZ,r*.8f,r*.8f,14),TwoRing(default,SY,SZ,r,r,14),TwoRing(SX*.07f,SY,SZ,r*.97f,r*.97f,14),TwoRing(SX*.11f,SY,SZ,r*(k==4?1.31f:.7f),r*(k==4?1.31f:.7f),14)],TwoBakuNight,Surface.Mint,true);}
        var nose=seg;Vector3 Nose(float t)=>nose.Pose(t)*(SX*.13f);
        // The ward: thirty tiles of light in three rows, set round whoever wears it. Tile by tile it goes up the snout, and tile by tile it comes out again.
        void Ward(Vector3 at,float born,float lay,Func<int,float> leave,Func<float,Vector3> from,Func<float,Vector3>? to,float end){for(int row=0;row<3;row++)for(int k=0;k<(row==2?6:10);k++){int id=row*10+k,many=row==2?6:10;float a=(k+.5f*(row%2))*Mathf.Tau/many;float r=row==0?.93f:row==1?.81f:.47f;var o=x*MathF.Cos(a)+flat*MathF.Sin(a);var spot=at+o*r+SZ*(row==0?-.43f:row==1?.21f:.67f);var tilt=(o+SZ*(row==0?-.1f:row==1?.37f:1.3f)).Normalized();float b=born+lay*id/26f,l=leave(id);var tile=f.Hub("Baku tile",default);tile.StartAt=b;SpUntil(tile,to==null?end:l+.231f,0);
                tile.Animate=(p,t)=>{t+=b;float u=Ease(t,b,b+.171f);float v=to==null?0:Ease(t,l,l+.223f);var w=from(t).Lerp(spot,u);if(v>0)w=w.Lerp(to!(t),v*v)+SZ*(.31f*Crest(v));p.Node.Position=w;p.Node.Basis=TwoAlong(tilt,SZ+x*.01f)*new Basis(SX,v*9+.13f*MathF.Sin(t*3+id));p.Node.Scale=TwoKeep(Vector3.One*(u*(1-.81f*v)*(to==null?1-Ease(t,end-.271f+.007f*(id%9),end-.011f):1)));};
                TwoCut(f,tile,"Baku tile",Enumerable.Range(0,6).Select(j=>{float g=j*1.0472f;return SY*(.27f*MathF.Cos(g))+SZ*(.31f*MathF.Sin(g));}).ToArray(),SX*.021f,TwoBakuGold,Surface.Mint,.2f);}}
        Ward(q,.071f,.271f,id=>failed?9:1.331f+.0093f*id,_=>q-SZ*.4f,failed?null:Nose,3.051f);
        if(!failed)Brief(f.Light("Ward goes in",before+x*.9f+face*.3f,2.1f,TwoBakuGold,Surface.Starburst,.8f),1.571f,.251f,.3f);else {Slivers(f,Nose(1.6f),-x,1.51f,11,TwoBakuGold,1.605f,.13f);}
        if(pays)Ward(a0,failed?1.811f:2.331f,failed?.231f:.291f,_=>9,failed?_=>spring:Nose,null,3.291f);
        if(!failed)HcBurst(c,HcWorld(foe),1.6f,2.3f,9);Quake(c,1.6f,.013f,.09f);
        TwoCoat(f,"two_dreambaku",p=>p.Name=="Baku hide"?0:p.Name=="Baku night"?6:p.Name=="Baku mane"?1:p.Name=="Baku cloud"?2:p.Name=="Baku eye"?3:p.Name=="Baku tusk"?4:p.Name=="Baku tile"?5:-1,(p,s,t)=>{s.SetShaderParameter("wake",Ease(t,.971f,1.6f)*(1-Ease(t,2.571f,3.071f)));s.SetShaderParameter("fed",Fed(t));s.SetShaderParameter("gone",p.Name=="Baku tile"?0f:Ease(t,2.931f,3.161f));});
        TwoStrip(f);
        return 1.391f;
    }

    // ── Vrak. Master Hunt. A snake with a head at both ends. If there are two to bite it need not choose, and if there is one it bites itself and runs.
    float TwoTwinSnake(Casting c)
    {
        c.Beats(1.031f,1.391f,2.271f,3.391f);
        var f=DrillFloor(c,3.391f);int m=c.Marks[0],own=c.Who.Id;int giver=TwoStudy!.Foes.FirstOrDefault(i=>i!=m,m);bool two=!TwoStudy.Off&&giver!=m;var face=HcCam(c);var x=SZ.Cross(face);var flat=(face with{Z=0}).Normalized();var q=HcChest(c,m);var g=HcChest(c,giver);var body=TwoBody(c);var over=HcCrown(c,m)+SZ*1.0f;
        SocketLight(f,()=>body()+SZ*.31f,.007f,.331f,TwoTwinRose);const float big=1.29f;const int joints=23;
        // At rest it lies over the hunter's shoulders like a collar with both heads up.
        Vector3 RestA(float t)=>body()+x*(1.03f+.07f*MathF.Sin(t*4))+SZ*(.83f+.09f*MathF.Sin(t*5))+flat*.31f;Vector3 RestB(float t)=>body()-x*(.57f+.07f*MathF.Sin(t*3))+SZ*(1.07f+.09f*MathF.Sin(t*6+1))+flat*.67f;
        Vector3 HeadA(float t){var a=RestA(t);float e=Ease(t,1.191f,1.301f)*(1-Ease(t,1.371f,1.491f));a=a.Lerp(over-x*.17f,e);float b=Ease(t,1.491f,1.591f)*(1-Ease(t,1.911f,2.071f));return a.Lerp(q-x*.31f+face*.21f,b);}
        Vector3 HeadB(float t){var a=RestB(t);if(!two)return a;float b=Ease(t,1.811f,1.961f)*(1-Ease(t,2.211f,2.391f));return a.Lerp(g+x*.31f+face*.21f,b)+SZ*(.41f*Crest(b));}
        float Hoop(float t)=>two?0:Ease(t,2.031f,2.291f)*(1-Ease(t,2.871f,3.051f));float Come(float t)=>Ease(t,.091f,.571f)*(1-Ease(t,2.971f,3.231f));
        Vector3 S(float v,float t){var a=HeadA(t);var b=HeadB(t);var mid=body()+SZ*.47f+flat*.11f;float w=1-v;var soft=a*(w*w*w)+(a.Lerp(mid,.61f)-SZ*.31f+flat*.61f)*(3*w*w*v)+(b.Lerp(mid,.61f)-SZ*.27f+flat*.71f)*(3*w*v*v)+b*(v*v*v);soft+=(flat*MathF.Sin(v*19-t*11)+SZ*.6f*MathF.Cos(v*17-t*9))*(.13f*Crest(v));
            float an=v*Mathf.Tau*.97f-t*13;var ring=body()+SZ*.43f+(x*MathF.Cos(an)+SZ*MathF.Sin(an))*1.17f+flat*.47f;var p=soft.Lerp(ring,Hoop(t));return (body()+SZ*.31f+(p-body()-SZ*.31f)*Math.Max(.05f,Come(t)));}
        float Fat(float v)=>.075f+.075f*MathF.Sin(MathF.PI*Math.Clamp(.09f+v*.82f,0,1));
        for(int j=0;j<joints;j++){int i=j;var h=f.Hub($"Twin link {j}",default);h.StartAt=.091f;SpUntil(h,3.237f,0);h.Animate=(p,t)=>{t+=.091f;var a=S(i/(float)joints,t);var b=S((i+1f)/joints,t);var d=a-b;if(d.LengthSquared()<1e-6f)d=x*.01f;p.Node.Position=(a+b)*.5f;p.Node.Basis=TwoAlong(d.Normalized(),MathF.Abs(d.Normalized().Z)>.93f?flat:SZ);float s=big*Come(t);float bulge=1+.61f*MathF.Exp(-MathF.Pow((i/(float)joints-Ease(t,1.411f,2.171f)*.93f)*11,2))*Ease(t,1.391f,1.431f)*(1-Ease(t,2.171f,2.251f))*(two||t<9?1:0);p.Node.Scale=TwoKeep(new Vector3(d.Length()*1.15f,s*bulge,s*bulge));};
            float r0=Fat((j+1f)/joints),r1=Fat((j+.5f)/joints),r2=Fat(j/(float)joints);TwoSolid(f,h,"Twin hide",[TwoRing(-SX*.5f,SY,SZ,r0,r0,14),TwoRing(default,SY,SZ,r1,r1,14),TwoRing(SX*.5f,SY,SZ,r2,r2,14)],TwoTwinBlack,Surface.Mint,true);}
        foreach(int end in new[]{0,1}){int e=end;Color hue=e==0?TwoTwinRose:TwoTwinLime;Transform3D Skull(float t){var a=S(e,t);var b=S(e==0?.05f:.95f,t);var d=a-b;d=d.LengthSquared()<1e-6f?x:d.Normalized();if(Hoop(t)<.5f){float look=e==0?1:.8f;d=d.Lerp((x*(e==0?1:two?.9f:.6f)+flat*.21f+SZ*.05f).Normalized(),.67f*look*(1-Hoop(t)*2)).Normalized();}return TwoPose(a,TwoAlong(d,MathF.Abs(d.Z)>.93f?flat:SZ),big*Math.Max(.05f,Come(t)));}
            var rig=new TwoRig(f,.091f,3.237f,Skull);Vector3[] R(float u,float w,float hh,float z=0)=>TwoRing(SX*u+SZ*z,SY,SZ,w,hh,14);float Gape(float t)=>.11f+(e==0?Ease(t,1.171f,1.271f)*(1-Ease(t,1.301f,1.331f))+Ease(t,1.451f,1.551f)*(1-Ease(t,1.587f,1.603f)):two?Ease(t,1.791f,1.911f)*(1-Ease(t,1.957f,1.973f)):0)*1.07f+.17f*Hoop(t);
            var head=rig.Add("Twin head");TwoFlesh(f,head.Hub,"Twin hide",[R(-.09f,.09f,.085f),R(.05f,.17f,.105f,.01f),R(.17f,.15f,.09f,.01f),R(.31f,.08f,.055f),R(.37f,.03f,.02f)],TwoTwinBlack,Surface.Mint);var jaw=rig.Add("Twin jaw",head,SX*.0f-SZ*.04f,t=>new Basis(SY,Gape(t)));TwoFlesh(f,jaw.Hub,"Twin hide",[R(-.03f,.09f,.03f),R(.13f,.11f,.03f),R(.29f,.055f,.025f),R(.33f,.02f,.01f)],TwoTwinBlack,Surface.Mint);
            // A hood behind each head, with a mask painted on it that looks the other way.
            foreach(int s in new[]{-1,1}){TwoPlate(f,head.Hub,"Twin hood",TwoSmooth(5,-SX*.05f+SY*s*.05f+SZ*.05f,-SX*.13f+SY*s*.25f+SZ*.05f,-SX*.33f+SY*s*.27f,-SX*.49f+SY*s*.07f-SZ*.03f),[.05f,.11f,.15f,.15f,.11f,.03f],SZ,.021f,hue,Surface.Mint);On(f.Ovoid("Twin eye",SX*.17f+SY*s*.115f+SZ*.06f,SX+SY*s,.065f,.045f,hue,Surface.Mint),head.Hub);TwoPart(f,head.Hub,"Twin fang",TwoSmooth(4,SX*.25f+SY*s*.055f-SZ*.02f,SX*.27f+SY*s*.055f-SZ*.11f,SX*.23f+SY*s*.055f-SZ*.18f),SY,'F',.013f,TwoToothBone,Surface.Mint);TwoPart(f,rig.Add("Twin lick",jaw,default,null,null,t=>SX*(.07f*MathF.Sin(t*13+s*.3f))).Hub,"Twin tongue",TwoSmooth(3,SX*.21f+SZ*.02f,SX*.37f+SY*s*.01f+SZ*.02f,SX*.47f+SY*s*.05f+SZ*.03f),SZ,'F',.009f,hue,Surface.Mint);}}
        var gift=f.Hub("Twin morsel",default);gift.StartAt=1.111f;SpUntil(gift,1.447f,0);gift.Animate=(p,t)=>{t+=1.111f;p.Node.Position=t<1.301f?over:HeadA(t)+x*.13f;p.Node.Basis=TwoAlong(face,SZ)*new Basis(SX,t*9);p.Node.Scale=TwoKeep(Vector3.One*(Ease(t,1.111f,1.191f)*(1-.7f*Ease(t,1.301f,1.431f))));};for(int k=0;k<5;k++){float a=k*1.2566f+1.571f;var o=SY*MathF.Cos(a)+SZ*MathF.Sin(a);TwoShard(f,gift,"Twin morsel",o*.07f,o*.41f,.083f,4,TwoNutGold,Surface.Mint,.4f,0);}On(f.Ovoid("Twin morsel",default,SX,.17f,.27f,TwoNutGold,Surface.Mint),gift);
        FuryReaction(c,m,1.6f,.095f);HcBurst(c,HcWorld(m),1.6f,4.3f,17);Quake(c,1.6f,.075f,.16f);Slivers(f,q,x,2.13f,17,TwoTwinRose,1.605f,.16f);Brief(f.Light("First head",q+face*.6f,3.01f,TwoTwinRose,Surface.Starburst,.86f),1.571f,.241f,.3f);
        if(two){FuryReaction(c,giver,1.971f,.067f);HcBurst(c,HcWorld(giver),1.971f,3.1f,12);Quake(c,1.971f,.049f,.13f);Slivers(f,g,-x,1.79f,13,TwoTwinLime,1.973f,.14f);Brief(f.Light("Second head",g+face*.6f,2.51f,TwoTwinLime,Surface.Starburst,.83f),1.943f,.231f,.3f);}

        TwoCoat(f,"two_twinsnake",p=>p.Name=="Twin hide"?0:p.Name=="Twin hood"?1:p.Name=="Twin eye"?2:p.Name=="Twin fang"?3:p.Name=="Twin tongue"?4:p.Name=="Twin morsel"?5:-1,(p,s,t)=>{s.SetShaderParameter("along",p.Parent!.Name.StartsWith("Twin link ")&&int.TryParse(p.Parent.Name["Twin link ".Length..],out int no)?no:-1);s.SetShaderParameter("fed",Ease(t,1.411f,2.171f));s.SetShaderParameter("wake",Ease(t,.971f,1.571f)*(1-Ease(t,2.671f,3.071f)));});
        TwoStrip(f);
        return 1.391f;
    }
}
