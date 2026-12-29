using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Nether Ray. Instruments that catch motion. The five books wait for a foe to be hasted, take the haste into an
// instrument, slow the whole line with what is left over, and then spend it. Each instrument spends it its own way.
public partial class Valley
{
    static readonly Color ThreeRayViolet=new("a56bff"),ThreeRayDeep=new("3a2470"),ThreeRayPink=new("ff7ad8"),ThreeRayBlue=new("62b8ff"),ThreeRayBrass=new("f0b94a"),ThreeRayBlack=new("352c58"),ThreeRayPale=new("efe4ff");

    static void ThreeCastsRay(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Nether Ray:1:Ray Lash"]=((v,c)=>v.ThreeBolas(c),.06f,CastMode.Stand);
        t["catalog:Nether Ray:2:Static Field"]=((v,c)=>v.ThreeStaticWheel(c),.06f,CastMode.Stand);
        t["catalog:Nether Ray:2:Void Draw"]=((v,c)=>v.ThreeBrassFunnel(c),.08f,CastMode.Stand);
        t["book:Ixi"]=((v,c)=>v.ThreeBurner(c),.08f,CastMode.Stand);
        t["book:Nelra"]=((v,c)=>v.ThreeCorkedBottle(c),.04f,CastMode.Stand);
        t["book:Zephi"]=((v,c)=>v.ThreeGyroscope(c),.03f,CastMode.Stand);
        t["book:Aven"]=((v,c)=>v.ThreeSundial(c),.03f,CastMode.Stand);
        t["book:Vusk"]=((v,c)=>v.ThreePocketWatch(c),.09f,CastMode.Stand);
    }
    // The line is slowed once the haste is safely caught.
    void ThreeLineSlowed(Sculpt f,Casting c,float at,float end,float shift=0)
    {
        foreach(int foe in ThreeStudy!.Foes){var foot=HcFoot(c,foe);int k=foe;ThreeTurn(f,"Heavy ring",40,8,_=>foot,_=>Basis.Identity,(u,v,t)=>{float q=Ease(t,at-.2f,at),d=Ease(t,at+.2f,at+.5f);float a=v*MathF.Tau;float w=.13f*(1-d);return ((2.1f-1.15f*q)+w*MathF.Cos(a)*(1+.3f*MathF.Sin(u*MathF.Tau*9)),.16f+w*MathF.Sin(a));},ThreeMatter(ThreeRayDeep,ThreeRayViolet,ThreeRayPale,.94f,.5f,new(20,2),new(2,0),.76f),at-.22f,at+.52f,.04f,0);}
    }
    // The hasted foe. Taken: the chevrons leave along the course. Kept: they stay over its head to the end.
    void ThreeHasteTaken(Sculpt f,Casting c,int foe,float go,float gone,Func<float,Vector3> into)
    {
        var at=HcCrown(c,foe)+SZ*1.35f;if(ThreeStudy!.Miss){return;}
        var to=into(gone);ThreeEssence(f,c,"haste",.05f,gone,t=>{float q=MathF.Pow(Math.Clamp((t-go)/(gone-go),0,1),1.4f);return at.Lerp(into(t),q)+SZ*(.55f*4*q*(1-q));},t=>.74f*Ease(t,.05f,.16f)*(1-.62f*Ease(t,go,gone)));HcWake(f,"Haste drawn off",u=>at.Lerp(to,u)+SZ*(.55f*4*u*(1-u)),go,gone-go,12,.36f,ThreeRayPink,ThreeRayViolet);
    }

    // ── Ray Lash · the bolas ─────────────────────────────────────────────────
    float ThreeBolas(Casting c)
    {
        c.Beats(.36f,.46f,.86f,1.88f);
        var f=DrillFloor(c,1.88f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(cam).Normalized();var from=HcCrown(c,c.Who.Id)+SZ*1.0f+W(K9Dir(c))*.9f;var legs=HcFoot(c,m)+SZ*.85f;var lob=HcLob(from,legs,.75f);var road=ThreeRoad(c,m);
        Vector3 Mid(float t)=>t<.72f?lob(Math.Clamp((t-.44f)/.28f,0,1)):s.Miss?legs+road*(1.5f*Ease(t,.72f,1.05f))+SZ*(.5f*Crest(Math.Clamp((t-.72f)/.33f,0,1))-.7f*Ease(t,.72f,1.05f)-1.1f*Ease(t,1.3f,1.7f)):legs-SZ*(.25f*Ease(t,.8f,1.1f)+1.5f*MathF.Pow(Ease(t,1.52f,1.84f),1.4f));
        // Three weights on three cords whirl level, then lap the shins three times in tightening circles.
        float Reach(float t)=>(.35f+.75f*Ease(t,.08f,.4f))*(s.Miss?1-.3f*Ease(t,.72f,1.0f):1-.38f*Ease(t,.72f,1.06f));float Turn(float t)=>t<.72f?17*t:12.24f+(s.Miss?5:13)*(1-MathF.Exp(-(t-.72f)*(s.Miss?3:4.4f)))/(s.Miss?3:1.6f);
        Vector3 Ball(int i,float t){float a=Turn(t)+i*MathF.Tau/3;return Mid(t)+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*Reach(t)+SZ*(.22f*(i-1)*Ease(t,.74f,1.0f)+.1f*MathF.Sin(a));}
        for(int i=0;i<3;i++){int k=i;var tone=i==0?ThreeRayViolet:i==1?ThreeRayPink:ThreeRayBlue;var ball=f.Hub("Bolas weight",from);ThreeMove(ball,t=>Ball(k,t),t=>new Basis(SZ,Turn(t)),t=>Ease(t,.02f,.18f));On(f.Ovoid("Static weight",from,SZ,.62f,.62f,tone,Surface.Mint),ball).Natural=true;foreach(float e in new[]{-1f,0f,1f})On(ThreeSpun(f,"Weight band",from,(SZ+SX*e).Normalized(),[(.28f,-.06f),(.36f,-.04f),(.36f,.04f),(.28f,.06f)],14,ThreeRayBrass,Surface.Mint),ball).Natural=true;On(f.Ovoid("Weight stud",from-SX*.32f,SX,.2f,.2f,ThreeRayBrass,Surface.Mint),ball).Natural=true;
            ThreeTube(f,"Bolas cord",20,6,(u,t)=>{var a=Mid(t);var b=Ball(k,t);float curl=(s.Miss?0:Ease(t,.72f,1.06f))*2.6f;var d=b-a;return a+new Basis(SZ,-curl*(1-u))*d*u+SZ*(.05f*MathF.Sin(u*16-t*30));},(u,t)=>.06f*Ease(t,.06f,.16f)+.001f,ThreeMatter(ThreeRayDeep,ThreeRayViolet,ThreeRayPale,1,.6f,new(2,14),new(0,-6),.72f),.04f,1.86f,0,0);}
        if(!s.Miss)for(int j=0;j<3;j++){int k=j;ThreeTurn(f,"Cord lap",30,7,t=>Mid(t)+SZ*(.2f*(k-1)),_=>new Basis(x,.13f*(k-1)),(u,v,t)=>{float a=v*MathF.Tau;float g=Ease(t,.74f+.1f*k,.86f+.1f*k);return ((.62f+.5f*(1-g))+.065f*MathF.Cos(a),.065f*MathF.Sin(a));},ThreeMatter(ThreeRayDeep,ThreeRayViolet,ThreeRayPale,1,.6f,new(18,2),new(3,0),.74f),.74f+.1f*j,1.86f,.02f,0);}
        for(int i=0;i<3;i++)Brief(f.Light("Static snap",legs+new Vector3(MathF.Cos(i*2.1f),MathF.Sin(i*2.1f),.15f)*.7f+cam*.3f,1.2f,i==1?ThreeRayPink:ThreeRayPale,Surface.Starburst,.9f),.72f+.09f*i,.14f);
        HcBurst(c,HcWorld(m,-.4f),.72f,2.8f,1);if(s.Miss)ThreeShrug(f,c,m,1.0f,1.82f);
        return .46f;
    }

    // ── Static Field · the static wheel ──
    float ThreeStaticWheel(Casting c)
    {
        c.Beats(.5f,.78f,1.2f,2.42f);
        var f=DrillFloor(c,2.42f);var s=ThreeStudy!;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);var road=ThreeRoad(c,order[0]);road.Z=0;road=road.Normalized();var toward=(cam-SZ*cam.Dot(SZ)).Normalized();var foot=mid+toward*2.6f+road*.8f-x*4.3f;foot.Z=mid.Z;Vector3 Sunk(float t)=>-SZ*(4.9f*(1-Ease(t,.02f,.44f))+5.0f*MathF.Pow(Ease(t,1.86f,2.26f),1.4f));
        // Two glass wheels turn against each other on one axle, and the charge they part climbs to two brass balls.
        var axle=foot+SZ*1.95f;var face=(toward*.94f+SZ*.34f).Normalized();var fx=SZ.Cross(face).Normalized();var fy=face.Cross(fx).Normalized();Vector3 Ball(int e,float t)=>axle+fy*1.78f+fx*(e*(.72f-.3f*Ease(t,.5f,.8f)))+Sunk(t);
        var hub=f.Hub("Static machine",foot);ThreeMove(hub,t=>foot+Sunk(t));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSlab(f,"Machine bed",foot+SZ*.14f,fx,toward,[new(-1.35f,-.5f),new(1.35f,-.5f),new(1.5f,0),new(1.35f,.5f),new(-1.35f,.5f),new(-1.5f,0)],.28f,ThreeRayBlack,Surface.Mint,.07f));P(ThreeSlab(f,"Bed inlay",foot+SZ*.3f,fx,toward,[new(-1.1f,-.3f),new(1.1f,-.3f),new(1.1f,.3f),new(-1.1f,.3f)],.08f,ThreeRayViolet,Surface.Mint,.03f));
        foreach(float e in new[]{-1f,1f}){var stand=foot+fx*(e*1.1f)+SZ*.28f;P(ThreeSpun(f,"Glass pillar",stand,SZ,[(0,0),(.22f,0),(.24f,.12f),(.12f,.24f),(.15f,.7f),(.1f,1.2f),(.15f,1.6f),(.2f,1.7f),(0,1.76f)],12,ThreeRayBlue,Surface.Mint));P(ThreeSpun(f,"Pillar band",stand+SZ*.72f,SZ,[(.12f,-.08f),(.2f,-.06f),(.2f,.06f),(.12f,.08f)],12,ThreeRayBrass,Surface.Mint));}
        P(f.Limb("Axle",axle-face*.5f,axle+face*.42f,.17f,ThreeRayBrass,Surface.Mint));P(f.Limb("Bearing",foot+SZ*.3f-face*.42f,axle-face*.42f,.2f,ThreeRayBlack,Surface.Mint));
        for(int d=0;d<2;d++){int k=d;float dirn=d==0?1:-1;var at=axle+face*(d==0?.12f:-.14f);var disc=f.Hub("Glass wheel",at);ThreeMove(disc,t=>at+Sunk(t),t=>new Basis(face,dirn*(1.4f*t+3.6f*MathF.Max(0,t-.4f)*(1-.55f*Ease(t,1.3f,1.8f)))));Piece Q(Piece p){On(p,disc).Natural=true;return p;}
            Q(ThreeSpun(f,"Wheel rim",at-face*.03f,face,[(1.33f,0),(1.41f,.0f),(1.41f,.07f),(1.33f,.07f),(1.33f,0)],32,d==0?ThreeRayPale:ThreeRayViolet,Surface.Mint));
            for(int i=0;i<8;i++){float a=i*MathF.Tau/8+.2f*d;var o=fx*MathF.Cos(a)+fy*MathF.Sin(a);Q(ThreeSlab(f,"Foil leaf",at+o*(d==0?.96f:.62f)+face*.05f,o,face.Cross(o),d==0?[new(-.26f,-.1f),new(.24f,-.2f),new(.3f,0),new(.24f,.2f),new(-.26f,.1f)]:[new(-.3f,-.06f),new(.3f,-.13f),new(.3f,.13f),new(-.3f,.06f)],.07f,d==0?(i%2==0?ThreeRayPink:ThreeRayBrass):ThreeRayBlue,Surface.Mint,.02f));}
            Q(ThreeSpun(f,"Wheel boss",at,face*(d==0?1:-1),[(0,0),(.26f,0),(.26f,.1f),(.12f,.2f),(0,.22f)],12,ThreeRayBrass,Surface.Mint));}
        for(int d=0;d<2;d++){int k=d;var glass=ThreeMatter(d==0?new("7a4ae0"):new("2f5ae0"),d==0?new("c9b0ff"):new("8ac4ff"),Colors.White,d==0?.16f:.42f,.45f,new(5,3),new(d==0?1.6f:-1.6f,0),.84f);glass.RenderPriority=d==0?1:-1;ThreeTurn(f,"Wheel glass",40,6,t=>axle+face*(k==0?.12f:-.14f)+Sunk(t),_=>HcTurnTo(SZ,face),(u,v,t)=>(1.34f*MathF.Sin(v*MathF.PI),.05f*MathF.Cos(v*MathF.PI)),glass,.02f,2.4f,0,0);}
        // Brass combs hang beside the wheels and lead up to the balls, which swing together before the leap.
        foreach(int e in new[]{-1,1}){int k=e;var comb=axle+fx*(e*1.5f);P(f.Limb("Comb arm",foot+fx*(e*1.1f)+SZ*1.9f,comb,.1f,ThreeRayBrass,Surface.Mint));for(int i=0;i<4;i++)P(f.Limb("Comb tooth",comb+fy*(.24f-.16f*i),comb+fy*(.24f-.16f*i)-fx*(e*.2f)+face*.1f,.05f,ThreeRayPale,Surface.Mint));
            ThreeTube(f,"Ball rod",12,8,(u,t)=>{var a=comb+Sunk(t);var b=Ball(k,t);return a.Lerp(b,u)+fx*(k*.34f*MathF.Sin(u*MathF.PI));},(u,t)=>.065f,ThreeMatter(new("8a5a1c"),ThreeRayBrass,ThreeRayPale,1,.2f,new(2,6),Vector2.Zero,.86f),.02f,2.4f,0,0);var ball=f.Hub("Brass ball",Ball(k,0));ThreeMove(ball,t=>Ball(k,t));On(f.Ovoid("Brass ball",Ball(k,0),SZ,.44f,.44f,ThreeRayBrass,Surface.Mint),ball).Natural=true;On(f.Ovoid("Ball shine",Ball(k,0)+cam*.19f+SZ*.07f,cam,.14f,.08f,Colors.White,Surface.Mint),ball).Natural=true;}
        // Charge crawls out of the foil to the combs, and a spark ticks between the balls faster and faster.
        for(int i=0;i<6;i++){int k=i;int e=i%2==0?1:-1;var tone=i%3==0?ThreeRayPink:i%3==1?ThreeRayViolet:ThreeRayBlue;ThreeTube(f,"Crawling charge",12,5,(u,t)=>{float a=k*1.05f+t*5*e;var from=axle+(fx*MathF.Cos(a)+fy*MathF.Sin(a))*.7f+face*.24f;var to=axle+fx*(e*1.42f)+fy*(.2f-.12f*(k/2))+face*.16f;var p=from.Lerp(to,u);return p+Sunk(t)+fy*(.16f*MathF.Sin(u*11+t*37+k)*MathF.Sin(u*MathF.PI));},(u,t)=>.045f*(1-.4f*u)*Ease(t,.44f,.6f)*(.5f+.5f*MathF.Max(0,MathF.Sin(t*23+k*2)))*(1-Ease(t,1.5f,1.7f))+.001f,ThreeMatter(tone,tone,Colors.White,1,1,new(2,6),new(0,-6),.55f),.44f,1.72f,0,0);}
        ThreeTube(f,"Ticking spark",12,5,(u,t)=>Ball(-1,t).Lerp(Ball(1,t),u)+fy*(.18f*MathF.Sin(u*MathF.PI)+.1f*MathF.Sin(u*17+MathF.Floor(t*30)*2.1f)*MathF.Sin(u*MathF.PI)),(u,t)=>t<.98f&&MathF.Sin(t*t*52)>.1f?.055f*Ease(t,.56f,.62f):.001f,ThreeMatter(ThreeRayPink,ThreeRayPale,Colors.White,1,1.1f,new(2,4),new(0,-8),.4f),.56f,1.0f,0,0);
        foreach(int m in order){int mm=m;var chest=HcChest(c,m)+cam*.3f;for(int i=0;i<4;i++){int k=i;var a=Ball(mm==order[0]?-1:1,1.0f)+along*(.06f*(i-1.5f));var b=chest+SZ*(.45f*(i-1.5f));var p=(b-a).Cross(SZ).Normalized();ThreeTube(f,"Leaping arc",41,5,(u,t)=>{float jag=MathF.Floor(t*24)*1.7f+k*2+mm;float Kink(float z,float o){float g=z*8;int n=(int)MathF.Floor(g);float H(int q){float h=MathF.Sin((q+1)*12.9898f+jag*3.1f+o)*43.7f;return 2*(h-MathF.Floor(h))-1;}return Mathf.Lerp(H(n),H(n+1),g-n);}float w=MathF.Min(1,5*u*(1-u));return a.Lerp(b,u*Ease(t,.98f,1.05f))+p*(.34f*Kink(u,0)*w)+SZ*(.34f*Kink(u,5)*w+.3f*MathF.Sin(u*MathF.PI));},(u,t)=>(.075f-.045f*u+.02f*MathF.Sin(u*40+t*60))*(1-Ease(t,1.3f,1.48f))+.001f,ThreeMatter(k%2==0?ThreeRayViolet:ThreeRayPink,k%2==0?ThreeRayPink:ThreeRayBlue,Colors.White,1,1,new(2,8),new(0,-8),.5f),.98f,1.5f,0,0);}
            HcBurst(c,HcWorld(m),1.05f,3.4f,1);Slivers(f,chest,road+SZ*.6f,1.6f,8,ThreeRayPink,1.06f,.12f);
            // Their hair stands on end: short bristles of static all over the body.
            for(int i=0;i<12;i++){float a=i*2.4f,z=.4f+1.7f*((i*5)%12)/12f;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),.25f).Normalized();var at=HcFoot(c,m)+SZ*z+o*.55f;int k=i;ThreeTube(f,"Static bristle",6,5,(u,t)=>at+o*(.5f*u*Ease(t,1.08f+.01f*k,1.2f+.01f*k))+SZ*(.06f*MathF.Sin(t*40+k)*u),(u,t)=>.045f*(1-u)*(1-Ease(t,1.7f,1.95f))+.001f,ThreeMatter(ThreeRayViolet,ThreeRayPink,Colors.White,1,.9f,new(1,3),new(0,-3),.6f),1.08f,1.96f,0,0);}
            // One old trouble gains a turn, then new buffs are shut out.
            Brief(f.Light("One more turn",HcChest(c,m)-along*.3f+cam*.5f,1.3f,ThreeRayPink,Surface.Starburst,.85f),1.2f,.18f);if(!(!(s.Miss&&m!=s.Foes[0])))ThreeShrug(f,c,m,1.42f,2.36f,.5f);}
        return .78f;
    }

    // ── Void Draw · the brass funnel ─────────────────────────────────────────
    float ThreeBrassFunnel(Casting c)
    {
        c.Beats(.5f,.72f,1.2f,2.42f);
        var f=DrillFloor(c,2.42f);int m=c.Marks[0],id=c.Who.Id;var cam=HcCam(c);var chest=HcChest(c,m);var home=HcChest(c,id);var axis=(chest-home);axis.Z*=.4f;axis=axis.Normalized();var side=axis.Cross(SZ).Normalized();var up=side.Cross(axis);var rest=chest-axis*3.1f+SZ*.2f;
        Vector3 Way(float t)=>rest-axis*(.9f*(1-Ease(t,.1f,.5f)))+SZ*(3.2f*(1-Ease(t,.02f,.44f)))+axis*(.35f*Crest(Math.Clamp((t-1.0f)/.3f,0,1)))-SZ*(4.2f*MathF.Pow(Ease(t,1.82f,2.34f),1.6f));Basis Lean(float t)=>new Basis(side,.6f*(1-Ease(t,.1f,.5f))-.9f*Ease(t,1.82f,2.3f))*new Basis(axis,.05f*MathF.Sin(t*44)*Ease(t,.7f,.86f)*(1-Ease(t,1.6f,1.8f)));
        var hub=f.Hub("Brass funnel",rest);ThreeMove(hub,Way,Lean);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSpun(f,"Funnel horn",rest,axis,[(.1f,-1.75f),(.2f,-1.75f),(.22f,-1.0f),(.34f,-.72f),(.7f,-.2f),(1.16f,.42f),(1.3f,.5f),(1.34f,.62f),(1.22f,.62f),(1.08f,.5f),(.62f,-.12f),(.24f,-.66f),(.1f,-1.0f),(.1f,-1.75f)],28,ThreeRayBrass,Surface.Mint));foreach(var (z,r) in new[]{(-1.7f,.2f),(-1.0f,.22f),(-.45f,.52f)})P(ThreeSpun(f,"Funnel collar",rest+axis*z,axis,[(r-.03f,-.08f),(r+.09f,-.05f),(r+.09f,.05f),(r-.03f,.08f)],20,ThreeRayViolet,Surface.Mint));P(ThreeSpun(f,"Dark throat",rest+axis*.0f,axis,[(0,0),(.68f,.02f),(0,.05f)],20,ThreeRayBlack,Surface.Mint));foreach(float e in new[]{-1f,1f})P(f.Limb("Funnel handle",rest+side*(.5f*e)-axis*.4f,rest+side*(1.0f*e)-axis*.1f,.13f,ThreeRayBlack,Surface.Mint));
        // Six cords of the foe's own pace are wound into the mouth and leave by the spout.
        for(int i=0;i<6;i++){int k=i;ThreeTube(f,"Drawn pace",44,8,(u,t)=>{float h=Ease(t,.98f+.025f*k,1.24f+.025f*k),l=Ease(t,1.34f+.02f*k,1.76f+.02f*k);float q=Mathf.Lerp(l,h,u);float a=k*MathF.Tau/6+q*11;float r=.5f+.62f*MathF.Sin(MathF.PI*Math.Clamp(q*1.05f,0,1))*(1-q)-.42f*q;var p=chest.Lerp(Way(t)+axis*.05f,q);return p+(side*MathF.Cos(a)+up*MathF.Sin(a))*Math.Max(.05f,r);},(u,t)=>(.04f+.12f*MathF.Sin(u*MathF.PI))*Ease(t,.98f,1.08f)*(1-Ease(t,1.62f,1.78f))+.001f,ThreeMatter(new("2a5ad0"),ThreeRayBlue,Colors.White,.94f,.6f,new(3,14),new(0,-6),.78f),.98f,1.8f,0,0);}
        ThreeTube(f,"Poured pace",26,8,(u,t)=>{float h=Ease(t,1.24f,1.44f),l=Ease(t,1.72f,1.92f);float q=Mathf.Lerp(l,h,u);var a=Way(t)-axis*1.75f;return a.Lerp(home,q)-SZ*(.35f*4*q*(1-q))+side*(.1f*MathF.Sin(q*14-t*18));},(u,t)=>(.08f+.1f*MathF.Sin(u*MathF.PI))*Ease(t,1.24f,1.32f)*(1-Ease(t,1.82f,1.94f))+.001f,ThreeMatter(new("2a5ad0"),ThreeRayBlue,Colors.White,.94f,.6f,new(3,9),new(0,-6),.78f),1.24f,1.96f,0,0);
        HcBurst(c,HcWorld(m),1.05f,4.2f,2);Slivers(f,chest,-axis+SZ*.4f,2f,12,ThreeRayBlue,1.06f,.13f);
        return .72f;
    }

    // ── Ixi · the burner that runs on haste ──
    float ThreeBurner(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int foe=s.Foes[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var toward=(cam-SZ*cam.Dot(SZ)).Normalized();var road=ThreeRoad(c,foe);road.Z=0;road=road.Normalized();var chest=HcChest(c,foe)+cam*.25f;var foot=HcFoot(c,foe)+road*2.7f+toward*.5f;Vector3 Sunk(float t)=>-SZ*(3.6f*(1-Ease(t,.06f,.5f))+4.4f*MathF.Pow(Ease(t,2.2f,2.78f),1.5f));
        // A laboratory burner on an iron foot. The barrel tips on a pin so its mouth can look at the foe.
        var pin=foot+SZ*.82f;var aim=(chest-pin).Normalized();var axis=SZ.Cross(aim).Normalized();float full=MathF.Acos(Math.Clamp(aim.Dot(SZ),-1,1));float Tip(float t)=>s.Miss?0:full*(Ease(t,1.26f,1.52f)-Ease(t,2.0f,2.2f))-.1f*Crest(Math.Clamp((t-1.6f)/.24f,0,1));Vector3 Mouth(float t)=>pin+Sunk(t)+new Basis(axis,Tip(t))*(SZ*1.72f);Vector3 Collar(float t)=>pin+Sunk(t)+new Basis(axis,Tip(t))*(SZ*.3f)+cam*.3f;
        var stand=f.Hub("Burner foot",foot);ThreeMove(stand,t=>foot+Sunk(t));Piece B(Piece p){On(p,stand).Natural=true;return p;}
        B(ThreeSpun(f,"Iron foot",foot,SZ,[(0,0),(1.02f,0),(1.08f,.1f),(.96f,.24f),(.46f,.36f),(.3f,.52f),(0,.52f)],6,ThreeRayBlack,Surface.Mint));B(ThreeSpun(f,"Foot ring",foot+SZ*.2f,SZ,[(.8f,0),(1.04f,.02f),(1.0f,.12f),(.78f,.14f)],24,ThreeRayBrass,Surface.Mint));for(int i=0;i<6;i++){float a=(i+.5f)*MathF.Tau/6;B(f.Ovoid("Foot stud",foot+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*.66f+SZ*.33f,SZ,.16f,.12f,ThreeRayPink,Surface.Mint));}
        foreach(float e in new[]{-1f,1f}){B(ThreeSlab(f,"Pin cheek",foot+axis*(e*.3f)+SZ*.7f,axis.Cross(SZ),SZ,[new(-.24f,-.4f),new(.24f,-.4f),new(.17f,.2f),new(0,.32f),new(-.17f,.2f)],.13f,ThreeRayBrass,Surface.Mint,.04f));B(f.Ovoid("Pin head",pin+axis*(e*.4f),axis,.2f,.14f,ThreeRayPink,Surface.Mint));}
        var barrel=f.Hub("Burner barrel",pin);ThreeMove(barrel,t=>pin+Sunk(t),t=>new Basis(axis,Tip(t)));Piece P(Piece p){On(p,barrel).Natural=true;return p;}
        P(ThreeSpun(f,"Burner barrel",pin-SZ*.12f,SZ,[(0,0),(.22f,0),(.24f,.1f),(.17f,.2f),(.17f,1.42f),(.2f,1.5f),(.3f,1.66f),(.31f,1.76f),(.23f,1.8f),(.17f,1.6f),(0,1.5f)],16,ThreeRayBrass,Surface.Mint));foreach(float z in new[]{.78f,1.12f})P(ThreeSpun(f,"Barrel band",pin+SZ*z,SZ,[(.16f,-.05f),(.23f,-.04f),(.23f,.04f),(.16f,.05f)],16,ThreeRayViolet,Surface.Mint));
        // The air collar turns open to take the stolen haste in.
        var ring=f.Hub("Air collar",pin);ThreeMove(ring,t=>pin+Sunk(t),t=>new Basis(axis,Tip(t))*new Basis(SZ,1.9f*Ease(t,.56f,.94f)*(s.Miss?0:1)));Piece R(Piece p){On(p,ring).Natural=true;return p;}R(ThreeSpun(f,"Air collar",pin+SZ*.08f,SZ,[(.2f,0),(.33f,.02f),(.36f,.08f),(.36f,.36f),(.33f,.42f),(.2f,.44f)],16,ThreeRayViolet,Surface.Mint));for(int i=0;i<5;i++){float a=i*MathF.Tau/5;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);R(f.Ovoid("Air hole",pin+SZ*.3f+o*.345f,o,.19f,.06f,ThreeRayDeep.Darkened(.4f),Surface.Mint));}
        B(f.Limb("Gas tap",foot+SZ*.4f+x*.2f,foot+SZ*.46f+x*.86f,.15f,ThreeRayBrass,Surface.Mint));B(ThreeSlab(f,"Tap key",foot+SZ*.72f+x*.66f,x,SZ,[new(-.05f,-.22f),new(.05f,-.22f),new(.07f,0),new(.24f,.08f),new(.24f,.2f),new(-.24f,.2f),new(-.24f,.08f),new(-.07f,0)],.1f,ThreeRayPink,Surface.Mint,.03f));
        ThreeHasteTaken(f,c,foe,.62f,.94f,Collar);if(s.Miss)return 1.2f;
        // It has no fire of its own. Fed, it lights small, draws in to a hard blue cone and then reaches.
        float far=(chest-(pin+aim*1.72f)).Length();float Long(float t)=>(.95f*Ease(t,.96f,1.1f)+.5f*Ease(t,1.1f,1.4f)-.45f*Crest(Math.Clamp((t-1.34f)/.24f,0,1)))*(1-Ease(t,1.5f,1.58f))+(far+.25f)*Ease(t,1.48f,1.6f)*(1-Ease(t,1.8f,1.98f));float Wide(float t)=>(.34f*Ease(t,.96f,1.08f)+.12f*MathF.Sin(t*47)*.3f+.2f*Ease(t,1.5f,1.6f))*(1-Ease(t,1.8f,1.99f));
        void Fire(string name,float wide,float high,ShaderMaterial skin,int first){skin.RenderPriority=first;ThreeTurn(f,name,18,22,Mouth,t=>new Basis(axis,Tip(t)),(u,v,t)=>{float body=MathF.Pow(MathF.Sin(MathF.PI*MathF.Pow(v,.55f)),.8f);float lick=1+.16f*MathF.Sin(v*13-t*46+u*MathF.Tau)+.1f*MathF.Sin(v*23-t*61+u*MathF.Tau*2);return (Wide(t)*wide*MathF.Max(0,body)*lick+.001f,Long(t)*high*v);},skin,.95f,2.0f,0,0);}
        Fire("Fire mantle",1,1,ThreeMatter(new("5a2cff"),ThreeRayViolet,ThreeRayPink,.55f,1,new(4,6),new(0,-7),.62f),0);Fire("Fire heart",.55f,.86f,ThreeMatter(new("2a6cff"),ThreeRayBlue,Colors.White,1,1.2f,new(3,5),new(0,-8),.42f),-1);
        var glow=f.Hub("Mouth glow",Mouth(1));ThreeMove(glow,t=>Mouth(t)+new Basis(axis,Tip(t))*(SZ*.3f),null,t=>t<.95f||t>1.98f?.001f:Ease(t,.95f,1.05f)*(1-Ease(t,1.8f,1.98f))*(1+.07f*MathF.Sin(t*50)));On(f.Light("Mouth glow",Mouth(1),1.7f,ThreeRayBlue,Surface.Corona,.6f),glow);Brief(f.Light("Haste lights it",Mouth(.96f)+cam*.2f,1.7f,ThreeRayPink,Surface.Starburst,.9f),.95f,.18f);
        ThreeLineSlowed(f,c,1.2f,3.0f);
        HcBurst(c,HcWorld(foe),1.6f,4.8f,3);Slivers(f,chest,aim+SZ*.7f,2.2f,14,ThreeRayBlue,1.61f,.15f);
        for(int i=0;i<11;i++){int k=i;float a=i*2.4f;var o=x*(.42f*MathF.Cos(a))+cam*(.2f*MathF.Sin(a));ThreePuff(f,"Burning mark",t=>{float g=Math.Max(0,t-1.6f-.012f*k);return chest+o*(1+g)+SZ*(-.7f+.13f*k+1.1f*(1-MathF.Exp(-g*4))-4.5f*MathF.Pow(Math.Max(0,g-.34f),1.7f));},t=>(.2f+.03f*(k%5))*(1-MathF.Exp(-Math.Max(0,t-1.6f-.012f*k)*18)),k*1.4f,ThreeMatter(new("3a1ca0"),k%2==0?ThreeRayViolet:ThreeRayBlue,k%3==0?ThreeRayPink:Colors.White,1,1.05f,new(5,6),new(.3f,-2.4f),.7f,0,0,0,0,0),1.6f+.012f*i,2.5f);}
        return 1.2f;
    }

    // ── Nelra · the corked bottle ────────────────────────────────────────────
    float ThreeCorkedBottle(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int foe=s.Foes[0];var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var road=ThreeRoad(c,foe);road.Z=0;road=road.Normalized();var foot=HcFoot(c,foe)+road*2.5f+flat*.3f;
        Vector3 Way(float t)=>foot+SZ*(.12f*Crest(Math.Clamp((t-1.5f)/.1f,0,1))*3-3.9f*(1-Ease(t,.02f,.4f))-4.1f*MathF.Pow(Ease(t,2.44f,2.96f),1.4f));Basis Lean(float t)=>new Basis(cam,.09f*MathF.Sin(t*34)*Ease(t,1.08f,1.16f)*(1-Ease(t,1.4f,1.5f)));var hub=f.Hub("Glass bottle",foot);ThreeMove(hub,Way,Lean);Piece P(Piece p){On(p,hub).Natural=true;return p;}
        // Sea glass with a brass foot and a label tied on. The neck is wide enough to take the chevrons.
        (float,float)[] shape=[(.78f,.1f),(.95f,.24f),(.98f,1.2f),(.9f,1.5f),(.5f,1.86f),(.36f,2.05f),(.36f,2.46f),(.46f,2.5f),(.46f,2.64f),(.36f,2.66f)];
        ThreeTurn(f,"Bottle glass",30,20,Way,Lean,(u,v,t)=>{float w=v*(shape.Length-1);int i=Math.Min(shape.Length-2,(int)w);float q=w-i;return (Mathf.Lerp(shape[i].Item1,shape[i+1].Item1,q),Mathf.Lerp(shape[i].Item2,shape[i+1].Item2,q));},ThreeMatter(new("1c6fa8"),new("7fe0f0"),Colors.White,.34f,.3f,new(3,5),new(.05f,.05f),.9f),.02f,2.98f,0,0);
        P(ThreeSpun(f,"Bottle foot",foot,SZ,[(0,0),(.94f,0),(1.04f,.1f),(1.02f,.26f),(.92f,.3f),(0,.22f)],24,ThreeRayBrass,Surface.Mint));P(ThreeSpun(f,"Neck ring",foot+SZ*2.0f,SZ,[(.36f,-.08f),(.48f,-.05f),(.48f,.05f),(.36f,.08f)],18,ThreeRayBrass,Surface.Mint));P(ThreeSlab(f,"Bottle label",foot+SZ*.95f+flat*.98f,SZ.Cross(flat),SZ,[new(-.4f,-.26f),new(.4f,-.26f),new(.4f,.26f),new(.0f,.36f),new(-.4f,.26f)],.08f,ThreeRayPale,Surface.Mint,.03f));P(ThreeSlab(f,"Label mark",foot+SZ*.95f+flat*1.04f,SZ.Cross(flat),SZ,[new(-.2f,.1f),new(0,-.12f),new(.2f,.1f),new(.2f,-.02f),new(0,-.24f),new(-.2f,-.02f)],.06f,ThreeRayViolet,Surface.Mint,.02f));
        ThreeHasteTaken(f,c,foe,.56f,.86f,t=>Way(t)+SZ*2.7f);
        // The cork waits above and is driven home once something is inside. If nothing came it stays out.
        var cork=f.Hub("Cork",foot);ThreeMove(cork,t=>Way(t)+SZ*(2.5f+(s.Miss?1.0f-2.4f*Ease(t,2.44f,2.94f):1.0f*(1-MathF.Pow(Math.Clamp((t-.88f)/.12f,0,1),2)))),t=>Lean(t)*new Basis(SZ,3*Math.Min(t,1f)),t=>Ease(t,.3f,.44f));On(ThreeSpun(f,"Cork plug",foot,SZ,[(0,0),(.3f,.02f),(.36f,.3f),(.44f,.34f),(.44f,.62f),(.36f,.68f),(0,.7f)],16,new Color("c98a4e"),Surface.Mint),cork).Natural=true;On(ThreeSpun(f,"Cork cap",foot+SZ*.62f,SZ,[(0,0),(.3f,0),(.24f,.14f),(0,.16f)],12,ThreeRayBrass,Surface.Mint),cork).Natural=true;
        if(s.Miss)return 1.2f;
        // Inside it still runs round and round, and the sea in the bottle runs with it.
        for(int i=0;i<4;i++){int k=i;ThreeTube(f,"Bottled haste",26,7,(u,t)=>{float a=k*MathF.PI/2+t*13-u*2.4f;float z=.45f+.9f*(.5f+.5f*MathF.Sin(t*5+k*1.7f+u));return Way(t)+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*(.66f-.1f*MathF.Sin(u*5))+SZ*z;},(u,t)=>(.02f+.12f*u)*Ease(t,.86f,1.0f)*(1-.6f*Ease(t,1.66f,2.2f))+.001f,ThreeMatter(new("7a2ad0"),k%2==0?ThreeRayPink:ThreeRayBlue,Colors.White,1,.8f,new(2,6),new(0,-3),.7f),.86f,2.98f,0,0);}
        Brief(f.Light("Corked",foot+SZ*2.7f+cam*.4f,1.8f,ThreeRayPale,Surface.Starburst,.9f),1.0f,.18f);ThreeLineSlowed(f,c,1.24f,3.0f,-.9f);
        // Its spare cork hangs at the shoulder. The thump shakes it loose: it hops over and jams down over the foe's head and arms, so nothing gets in or out.
        var crown=HcCrown(c,foe);var body=HcFoot(c,foe);var hook=flat*.55f-road*.75f+SZ*1.5f;var seat=crown-SZ*1.12f;var hop=HcLob(foot+hook,seat+SZ*.0f,1.5f);var gag=f.Hub("Gag cork",foot);var topple=(flat*.8f+road*.6f).Normalized();
        Basis Tip(float t)=>t<1.42f?new Basis(cam,.35f+.12f*MathF.Sin(t*9)):new Basis(cam,(.35f-6.633f*Ease(t,1.42f,1.6f)+6.283f*Ease(t,1.42f,1.6f))+.16f*MathF.Sin(MathF.Max(0,t-1.6f)*26)*MathF.Exp(-MathF.Max(0,t-1.6f)*6))*new Basis(SZ.Cross(topple),1.45f*Ease(t,2.46f,2.74f));
        ThreeMove(gag,t=>t<1.42f?Way(t)+hook:hop(Math.Clamp((t-1.42f)/.18f,0,1))-SZ*(.12f*Crest(Math.Clamp((t-1.6f)/.14f,0,1)))+topple*(1.1f*Ease(t,2.46f,2.74f))-SZ*((seat.Z-body.Z-.4f)*MathF.Pow(Ease(t,2.46f,2.74f),2)+1.8f*Ease(t,2.74f,3.02f)),Tip,t=>1);Piece G(Piece p){On(p,gag).Natural=true;return p;}
        G(ThreeSpun(f,"Gag body",foot,SZ,[(.5f,0),(.62f,.04f),(.66f,.5f),(.78f,.56f),(.78f,1.08f),(.68f,1.18f),(0,1.2f)],18,new Color("c98a4e"),Surface.Mint));G(ThreeSpun(f,"Gag band",foot+SZ*.82f,SZ,[(.74f,-.1f),(.84f,-.07f),(.84f,.07f),(.74f,.1f)],18,ThreeRayBrass,Surface.Mint));G(ThreeSpun(f,"Gag crown",foot+SZ*1.16f,SZ,[(0,0),(.5f,0),(.4f,.18f),(.16f,.24f),(.2f,.4f),(0,.46f)],14,ThreeRayViolet,Surface.Mint));
        for(int i=0;i<9;i++){float a=i*2.4f;int k=i;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0).Normalized();G(f.Ovoid("Cork pore",foot+o*.64f+SZ*(.12f+.1f*(i%4)),o,.1f+.03f*(i%3),.06f,new Color("8a5226"),Surface.Mint));
            // Sea water squeezes out under it and falls.
            var from=seat+o*.6f;var drop=f.Ovoid("Squeezed drop",from,SZ,.18f+.03f*(i%3),.24f,i%3==0?new Color("d8f8ff"):ThreeRayBlue,Surface.Mint);drop.Natural=true;ThreeMove(drop,t=>{float g=MathF.Max(0,t-1.6f);return from+o*((1.7f+.25f*(k%3))*g)+SZ*((2.2f+.4f*(k%4))*g-8.5f*g*g);},t=>new Basis(o,t*5),t=>t<1.6f||t>2.4f?.001f:1);}
        HcBurst(c,HcWorld(foe,.3f),1.6f,2.8f,1);Slivers(f,crown-SZ*.4f,SX+SZ*.5f,1.6f,9,ThreeRayBlue,1.61f,.12f);
        return 1.2f;
    }

    // ── Zephi · the gyroscope ────────────────────────────────────────────────
    float ThreeGyroscope(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int id=c.Who.Id,foe=s.Foes[0];var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var toward=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,_)=ThreeRank(c,s.Allies);var foot=mid-toward*2.9f;var heart=foot+SZ*2.35f;var allies=s.Allies;
        Vector3 Sunk(float t)=>-SZ*(4.2f*(1-Ease(t,.02f,.4f))+4.4f*MathF.Pow(Ease(t,2.46f,2.96f),1.4f));var stand=f.Hub("Gyro stand",foot);ThreeMove(stand,t=>foot+Sunk(t));On(ThreeSpun(f,"Stand",foot,SZ,[(0,0),(.8f,0),(.84f,.1f),(.44f,.26f),(.14f,.5f),(.11f,1.0f),(.2f,1.1f),(0,1.14f)],16,ThreeRayBlack,Surface.Mint),stand).Natural=true;On(ThreeSpun(f,"Stand ring",foot+SZ*.1f,SZ,[(.76f,-.05f),(.92f,-.03f),(.9f,.06f),(.74f,.07f)],18,ThreeRayBrass,Surface.Mint),stand).Natural=true;
        // Three rings turn about three different lines. They idle, race once the haste is in, and coast to rest.
        bool got=!s.Miss;float Spin(float t)=>1.6f*t+(got?16*MathF.Max(0,MathF.Min(t,1.7f)-.9f)+9*(1-MathF.Exp(-MathF.Max(0,t-1.7f)*1.8f))/1.8f:0);
        Basis Outer(float t)=>new Basis(SZ,Spin(t)*.5f)*new Basis(x,.3f+(got?.22f*MathF.Sin(t*4):.05f));Basis Inner(float t)=>Outer(t)*new Basis(SX,Spin(t)*.8f);Basis Core(float t)=>Inner(t)*new Basis(SY,Spin(t)*1.5f);
        Piece Ring(string name,Func<float,Basis> turn,float r,float w,Vector3 ax,Color tone){var h=f.Hub(name,heart);ThreeMove(h,t=>heart+Sunk(t),turn);On(ThreeSpun(f,name+" band",heart,ax,[(r-w,-w),(r+w*.5f,-w*1.2f),(r+w,0),(r+w*.5f,w*1.2f),(r-w,w),(r-w,-w)],36,tone,Surface.Mint),h).Natural=true;return h;}
        var o1=Ring("Outer ring",Outer,1.16f,.09f,SY,ThreeRayBrass);var o2=Ring("Middle ring",Inner,.95f,.085f,SZ,new("7ce0c0"));var o3=Ring("Rotor",Core,.66f,.14f,SY,ThreeRayViolet);foreach(float e in new[]{-1f,1f}){On(f.Ovoid("Outer pivot",heart+SX*(1.1f*e),SX,.26f,.3f,ThreeRayPale,Surface.Mint),o1).Natural=true;On(f.Ovoid("Middle pivot",heart+SY*(.9f*e),SY,.22f,.26f,ThreeRayPale,Surface.Mint),o2).Natural=true;}for(int i=0;i<3;i++){float a=i*MathF.PI/3;var o=SX*MathF.Cos(a)+SZ*MathF.Sin(a);On(f.Limb("Rotor spoke",heart-o*.6f,heart+o*.6f,.1f,ThreeRayPale,Surface.Mint),o3).Natural=true;}On(ThreeSpun(f,"Rotor hub",heart-SY*.26f,SY,[(0,0),(.12f,.04f),(.24f,.18f),(.24f,.34f),(.12f,.48f),(0,.52f)],14,ThreeRayPink,Surface.Mint),o3).Natural=true;
        ThreeHasteTaken(f,c,foe,.56f,.92f,t=>heart+Sunk(t));if(!got)return 1.2f;
        Brief(f.Light("Haste caught",heart+cam*.6f,2.6f,ThreeRayPink,Surface.Starburst,.9f),.92f,.2f);ThreeLineSlowed(f,c,1.24f,3.0f);
        // Whatever it can no longer hold is thrown off the rim, one slug of wind to each friend.
        for(int i=0;i<allies.Length;i++){int m=allies[i],k=i;float land=1.60f+.05f*i,go=land-.3f;var to=HcChest(c,m)+SZ*.2f;var arc=HcLob(heart,to,1.1f+.3f*i);
            ThreeTube(f,"Thrown pace",28,9,(u,t)=>arc(Math.Clamp(Ease(t,go,land)-.24f*(1-u)*(1-Ease(t,land,land+.16f)),0,1)),(u,t)=>(.02f+.2f*MathF.Pow(u,1.4f)*(1-MathF.Pow(u,9)))*Ease(t,go,go+.05f)*(1-Ease(t,land+.02f,land+.18f))+.001f,ThreeMatter(new("2f9a80"),new("a4ffdc"),Colors.White,.96f,.6f,new(3,7),new(0,-7),.74f),go,land+.2f,0,0);
            var foot2=HcFoot(c,m);for(int j=0;j<3;j++){int q=j;var vane=f.Hub("Wind sickle",foot2);float A(float t)=>q*MathF.Tau/3+k+9.5f*(t-land)-5f*(t-land)*(t-land);ThreeMove(vane,t=>{float a=A(t),fling=MathF.Pow(Ease(t,land+.34f,land+.66f),1.6f);var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);return foot2+o*(1.08f+1.1f*fling)+SZ*(.35f+.3f*q+.5f*Ease(t,land,land+.3f)-(1.7f+.3f*q)*fling);},t=>new Basis(SZ,A(t))*new Basis(SX,.35f),t=>t<land||t>land+.68f?.001f:.35f+.65f*Ease(t,land,land+.12f));On(ThreeSlab(f,"Sickle of wind",foot2,SY,SZ,[new(-.62f,-.1f),new(-.3f,.2f),new(.1f,.27f),new(.46f,.14f),new(.74f,-.2f),new(.34f,-.02f),new(.02f,.05f),new(-.28f,.0f)],.1f,q==0?new Color("e6fff6"):new Color("8df0cc"),Surface.Mint,.03f,.5f),vane).Natural=true;}
            bool extra=s.Improved&&m==s.Pick;if(extra){var arc2=HcLob(heart,to,1.4f);ThreeTube(f,"Last slug",24,8,(u,t)=>arc2(Math.Clamp(Ease(t,2.02f,2.32f)-.2f*(1-u),0,1)),(u,t)=>.16f*u*(1-MathF.Pow(u,9))*Ease(t,2.02f,2.08f)*(1-Ease(t,2.34f,2.46f))+.001f,ThreeMatter(ThreeRayDeep,ThreeRayPink,Colors.White,.96f,.6f,new(3,7),new(0,-7),.74f),2.02f,2.48f,0,0);}
            }
        return 1.2f;
    }

    // ── Aven · the sundial ───────────────────────────────────────────────────
    float ThreeSundial(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int foe=s.Foes[0];var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,_)=ThreeRank(c,s.Allies);var foot=mid-flat*2.9f;var up=(SZ*.62f+flat*.78f).Normalized();var dx=SZ.Cross(up).Normalized();var dy=up.Cross(dx).Normalized();var face=foot+SZ*1.75f;
        Vector3 Sunk(float t)=>-SZ*(3.9f*(1-Ease(t,.02f,.4f))+4.1f*MathF.Pow(Ease(t,2.46f,2.96f),1.4f));var hub=f.Hub("Sundial",foot);ThreeMove(hub,t=>foot+Sunk(t));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSpun(f,"Dial post",foot,SZ,[(0,0),(.78f,0),(.82f,.14f),(.5f,.3f),(.3f,.6f),(.28f,1.1f),(.5f,1.4f),(0,1.46f)],8,new Color("a79ad0"),Surface.Mint));P(ThreeSpun(f,"Dial stone",face,up,[(0,-.14f),(1.3f,-.14f),(1.5f,-.04f),(1.5f,.08f),(1.4f,.14f),(0,.14f)],32,new Color("d8cdf2"),Surface.Mint));P(ThreeSpun(f,"Dial band",face+up*.13f,up,[(1.18f,0),(1.38f,0),(1.36f,.06f),(1.2f,.06f),(1.18f,0)],32,ThreeRayBrass,Surface.Mint));
        for(int i=0;i<9;i++){float a=MathF.PI*(-.06f+1.12f*i/8f);var o=-(dx*MathF.Cos(a))-dy*MathF.Sin(a);bool taken=i==2||i==4||i==6;if(!taken)P(ThreeSlab(f,"Hour mark",face+up*.18f+o*.98f,o,up.Cross(o),ThreeBoxed(.34f,.13f),.08f,ThreeRayBlack,Surface.Mint,.02f));}
        P(ThreeSlab(f,"Gnomon",face+up*.16f,dy,up,[new(-.62f,0),new(.72f,0),new(.72f,1.0f),new(.56f,1.06f)],.13f,ThreeRayBrass,Surface.Mint,.03f));
        // The shadow runs with the hasted foe. When the haste is caught it stops dead.
        bool got=!s.Miss;float Hour(float t)=>got?-1.2f+5*Math.Min(t,.94f)*.42f+.1f*MathF.Sin(Math.Max(0,t-.94f)*40)*MathF.Exp(-Math.Max(0,t-.94f)*9):-1.2f+.8f*t;var shade=On(f.Hub("Dial shadow",face),hub);shade.Animate=(p,t)=>p.Node.Basis=new Basis(up,Hour(t));On(ThreeSlab(f,"Shadow",face+up*.17f,-dy,up.Cross(-dy),[new(.0f,-.14f),new(1.12f,-.05f),new(1.12f,.05f),new(.0f,.14f)],.05f,ThreeRayDeep,Surface.Mint,.01f),shade).Natural=true;
        ThreeHasteTaken(f,c,foe,.58f,.94f,t=>face+Sunk(t)+up*.4f);if(!got)return 1.2f;
        ThreeTurn(f,"Light in the dial",40,6,t=>face+up*.2f+Sunk(t),_=>HcTurnTo(SZ,up),(u,v,t)=>{float q=Ease(t,.94f,1.4f);float a=v*MathF.Tau;return (.2f+.92f*q+.07f*MathF.Cos(a),.07f*MathF.Sin(a));},ThreeMatter(new("f0a030"),new("ffe28a"),Colors.White,1,.9f,new(20,2),new(3,0),.6f),.94f,2.6f,.03f,.2f);Brief(f.Light("Hour stopped",face+up*.6f,2.8f,new Color("ffe28a"),Surface.Starburst,.9f),.94f,.2f);
        ThreeLineSlowed(f,c,1.24f,3.0f);
        // Three hours lift off the dial as thick plates of light and stand before the party.
        for(int i=0;i<s.Allies.Length;i++){int m=s.Allies[i],k=i;float a0=MathF.PI*(-.06f+1.12f*(2+2*i)/8f);var o=-(dx*MathF.Cos(a0))-dy*MathF.Sin(a0);var lie=face+up*.2f+o*.98f;var stand=HcChest(c,m)+cam*1.05f-SZ*.15f;float land=1.60f+.04f*i,go=land-.36f;var arc=HcLob(lie,stand,1.0f);var bx=SZ.Cross(cam).Normalized();var by=cam.Cross(bx).Normalized();var from=new Basis(o.Cross(up),o,up).Orthonormalized();var to=new Basis(bx,by,cam).Orthonormalized();
            var plate=f.Hub("Hour plate",lie);ThreeMove(plate,t=>t<go?lie+Sunk(t):arc(Ease(t,go,land))-SZ*(3.4f*MathF.Pow(Ease(t,2.5f+.04f*k,2.98f),1.5f)),t=>from.Slerp(to,Ease(t,go,land)),t=>.34f+.66f*Ease(t,go,land));Piece Q(Vector3 u2,Vector2[] shape,float thick,Color tone,float lift){var p=ThreeSlab(f,"Hour pane",lie+u2+SZ*lift,SX,SY,shape,thick,tone,Surface.Mint,.05f);On(p,plate).Natural=true;return p;}
            // An open frame, so the ally still reads through the middle.
            foreach(float e in new[]{-1f,1f})Q(SX*(.62f*e),[new(-.13f,-.95f),new(.13f,-.95f),new(.13f,.95f),new(-.13f,.95f)],.18f,new Color("ffe28a"),0);Q(SY*.98f,[new(-.75f,-.14f),new(.75f,-.14f),new(.5f,.18f),new(-.5f,.18f)],.18f,ThreeRayBrass,0);Q(-SY*.98f,[new(-.75f,.14f),new(.75f,.14f),new(0,-.4f)],.18f,ThreeRayBrass,0);On(f.Ovoid("Hour gem",lie+SY*1.0f+SZ*.12f,SZ,.24f,.16f,ThreeRayPink,Surface.Mint),plate).Natural=true;
            Brief(f.Light("Plate stands",stand+cam*.3f,2f,new Color("ffe28a"),Surface.Starburst,.85f),land,.2f);}
        return 1.2f;
    }

    // ── Vusk · the pocket watch ──────────────────────────────────────────────
    float ThreePocketWatch(Casting c)
    {
        c.Beats(.5f,1.2f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int id=c.Who.Id,foe=s.Foes[0];bool leads=!s.Miss;var cam=HcCam(c);var road=ThreeRoad(c,foe);road.Z=0;road=road.Normalized();var chest=HcChest(c,foe);
        // The watch hangs from a chain whose top end is held high between the lines, so every blow is a swing of one arc.
        var top=chest+road*1.95f+SZ*2.9f+cam*.35f;float len=(chest+road*.55f+cam*.35f).DistanceTo(top);var axis=road.Cross(SZ).Normalized();var hitDir=(chest+road*.55f+cam*.35f-top).Normalized();float hitA=MathF.Atan2(-hitDir.Dot(road),-hitDir.Z);
        float A(float t){float idle=-.1f+.14f*MathF.Sin(t*4);if(t<1.3f)return Mathf.Lerp(idle,-1.5f,Ease(t,1.02f,1.3f));if(t<1.6f)return Mathf.Lerp(-1.5f,hitA,MathF.Pow((t-1.3f)/.3f,2));if(!leads)return Mathf.Lerp(hitA,0,Ease(t,1.62f,2.1f))+.12f*MathF.Sin((t-1.6f)*7)*Ease(t,1.7f,2.0f);if(t<1.92f)return Mathf.Lerp(hitA,-1.25f,Ease(t,1.62f,1.92f));if(t<2.16f)return Mathf.Lerp(-1.25f,hitA,MathF.Pow((t-1.92f)/.24f,2));return Mathf.Lerp(hitA,0,Ease(t,2.18f,2.6f));}
        float High(float t)=>4.6f*(1-Ease(t,.02f,.42f))+6.5f*MathF.Pow(Ease(t,2.5f,2.98f),1.5f);Vector3 Top(float t)=>top+SZ*High(t);Vector3 Way(float t){float a=A(t);return Top(t)+(-road*MathF.Sin(a)-SZ*MathF.Cos(a))*len;}
        var face=cam;var fx=SZ.Cross(face).Normalized();var fy=face.Cross(fx).Normalized();var rest=top-SZ*len;float Sweep(float t){var d=(Top(t)-Way(t)).Normalized();return MathF.Atan2(-d.Dot(fx),d.Dot(fy));}
        var hub=f.Hub("Pocket watch",rest);ThreeMove(hub,Way,t=>new Basis(face,Sweep(t)));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSpun(f,"Watch case",rest-face*.2f,face,[(0,0),(.7f,.02f),(.92f,.12f),(.98f,.24f),(.92f,.38f),(.8f,.4f),(.78f,.3f),(0,.3f)],30,ThreeRayBlack,Surface.Mint));P(ThreeSpun(f,"Watch rim",rest+face*.14f,face,[(.78f,-.04f),(.94f,-.03f),(.94f,.05f),(.8f,.08f),(.78f,-.04f)],30,ThreeRayBrass,Surface.Mint));P(ThreeSpun(f,"Watch dial",rest+face*.1f,face,[(0,0),(.78f,0),(.78f,.03f),(0,.03f)],28,ThreeRayPale,Surface.Mint));for(int i=0;i<12;i++){float a=i*MathF.Tau/12;var o=fx*MathF.Cos(a)+fy*MathF.Sin(a);P(ThreeSlab(f,"Hour stroke",rest+face*.16f+o*.63f,o,face.Cross(o),ThreeBoxed(i%3==0?.2f:.12f,.07f),.04f,i%3==0?ThreeRayViolet:ThreeRayBlack,Surface.Mint,.01f));}
        P(ThreeSpun(f,"Crown",rest+fy*.96f,fy,[(0,-.05f),(.14f,-.02f),(.14f,.1f),(.21f,.12f),(.21f,.28f),(0,.3f)],12,ThreeRayBrass,Surface.Mint));P(ThreeSpun(f,"Bow",rest+fy*1.38f,face,[(.13f,-.05f),(.23f,-.04f),(.23f,.04f),(.13f,.05f),(.13f,-.05f)],16,ThreeRayBrass,Surface.Mint));
        float Run(float t)=>t<.96f?-9*t:-8.64f+.12f*MathF.Sin((t-.96f)*50)*MathF.Exp(-(t-.96f)*7);foreach(var (l,w,g) in new[]{(.56f,.09f,1f),(.38f,.12f,.2f)}){var hand=On(f.Hub("Watch hand",rest),hub);float gg=g;hand.Animate=(p,t)=>p.Node.Basis=new Basis(face,Run(t)*gg);On(ThreeSlab(f,"Hand",rest+face*.2f,fy,fx,[new(-.1f,-w*.5f),new(l*.7f,-w*.5f),new(l,0),new(l*.7f,w*.5f),new(-.1f,w*.5f)],.05f,ThreeRayDeep,Surface.Mint,.01f),hand).Natural=true;}P(f.Ovoid("Hand pin",rest+face*.24f,face,.15f,.1f,ThreeRayPink,Surface.Mint));
        // The lid stands open on its hinge until the chevrons are in.
        var hinge=rest-fx*.9f+face*.2f;var lid=On(f.Hub("Watch lid",hinge),hub);lid.Animate=(p,t)=>{p.Node.Position=hinge-rest;p.Node.Basis=new Basis(fy,-2.1f*(1-Ease(t,.9f,.98f)));};On(ThreeSpun(f,"Lid",rest+face*.2f,face,[(.0f,.12f),(.5f,.1f),(.84f,.02f),(.94f,-.02f),(.94f,.06f),(.8f,.12f),(.5f,.2f),(0,.23f)],30,ThreeRayViolet,Surface.Mint),lid).Natural=true;On(ThreeSlab(f,"Lid crest",rest+face*.42f,fx,fy,[new(-.34f,.22f),new(0,-.16f),new(.34f,.22f),new(.34f,-.02f),new(0,-.42f),new(-.34f,-.02f)],.08f,ThreeRayBrass,Surface.Mint,.02f),lid).Natural=true;
        int links=11;for(int i=0;i<links;i++){int k=i;float u=(i+.5f)/links;var link=f.Hub("Watch chain",rest);ThreeMove(link,t=>(Way(t)+(Top(t)-Way(t)).Normalized()*1.5f).Lerp(Top(t)+SZ*1.6f,u),t=>new Basis(face,Sweep(t))*new Basis(fy,k%2==0?.3f:1.75f));On(ThreeSpun(f,"Chain link",rest,face,[(.1f,-.04f),(.17f,-.03f),(.17f,.03f),(.1f,.04f),(.1f,-.04f)],12,ThreeRayBrass,Surface.Mint),link).Natural=true;}
        // Resist stands for the bearer no longer leading here, so the haste is always taken.
        var crown=HcCrown(c,foe)+SZ*1.35f;ThreeEssence(f,c,"haste",.05f,.92f,t=>{float q=MathF.Pow(Math.Clamp((t-.56f)/.36f,0,1),1.4f);return crown.Lerp(Way(t)+face*.3f,q)+SZ*(.5f*4*q*(1-q));},t=>.74f*Ease(t,.05f,.16f)*(1-.6f*Ease(t,.56f,.92f)));Brief(f.Light("Lid shut",Way(.98f)+cam*.5f,1.9f,ThreeRayPink,Surface.Starburst,.9f),.98f,.18f);
        ThreeLineSlowed(f,c,1.24f,3.0f);
        ThreeStrand(f,"Swing trail",6,(u,t)=>Way(Math.Max(1.3f,t-.13f*u)),t=>.5f*Ease(t,1.36f,1.46f)*(1-Ease(t,1.6f,1.7f)),i=>i%2==0?ThreeRayViolet:ThreeRayPink,Surface.Wave,1.34f,1.72f);HcBurst(c,HcWorld(foe),1.6f,4.2f,3);Slivers(f,chest+road*.3f,-road+SZ*.6f,2f,12,ThreeRayPink,1.61f,.14f);
        if(leads){HcBurst(c,HcWorld(foe),2.16f,3.6f,2);ThreeFlinch(c,foe,2.16f,.09f);Slivers(f,chest+road*.3f,-road+SZ*.6f,1.8f,10,ThreeRayViolet,2.17f,.13f);
            if(s.Improved){var home=HcChest(c,id);var arc=HcLob(chest,home,1.3f);ThreeTube(f,"Stolen pace",26,8,(u,t)=>arc(Math.Clamp(Ease(t,2.2f,2.56f)-.2f*(1-u),0,1)),(u,t)=>.16f*u*(1-MathF.Pow(u,9))*Ease(t,2.2f,2.26f)*(1-Ease(t,2.58f,2.7f))+.001f,ThreeMatter(new("2a5ad0"),ThreeRayBlue,Colors.White,.96f,.6f,new(3,7),new(0,-7),.74f),2.2f,2.72f,0,0);}}
        return 1.2f;
    }
}
