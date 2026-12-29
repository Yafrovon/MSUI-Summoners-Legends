using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Bone Golem. Ivory joinery. Five books take three blows of one action and change with each of them; only the
// third pays out, so every one of these objects keeps its count in its own shape.
public partial class Valley
{
    static readonly Color ThreeBone=new("efe2bf"),ThreeBoneOld=new("cdb585"),ThreeBoneDark=new("6a5238"),ThreeBoneLit=new("fffbe6"),ThreeMarrow=new("ffb63c"),ThreeBoneViolet=new("a47aff"),ThreeBoneSea=new("4cc4f0"),ThreeBoneGreen=new("62d98a"),ThreeBoneRed=new("f0583a");
    static readonly float[] ThreeBlowTimes=[.5f,.86f,1.22f];

    // The packed golem's other clips expect its root bone to stand a quarter turn round, and that turn is stored in a
    // one-key loop which the valley never plays. Without it the body lies on its back, so the turn is set here once.
    public void ThreeUpright(int id)
    {
        foreach(var rig in Figures[id].GetChild<Node3D>(0).FindChildren("*","Skeleton3D",true,false).OfType<Skeleton3D>())
            if(rig.FindBone("Bone_0") is >=0 and var root)rig.SetBonePoseRotation(root,new Quaternion(Vector3.Forward,MathF.PI*.5f));
    }
    static void ThreeCastsGolem(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Bone Golem:1:Rib Club"]=((v,c)=>v.ThreeBoneNunchaku(c),.09f,CastMode.Stand);
        t["catalog:Bone Golem:2:Rib Cage"]=((v,c)=>v.ThreeClosingRibs(c),.1f,CastMode.Stand);
        t["catalog:Bone Golem:2:Bone Wall"]=((v,c)=>v.ThreeIvoryTrowel(c),.03f,CastMode.Stand);
        t["book:Knell"]=((v,c)=>v.ThreeRibTrebuchet(c),.12f,CastMode.Stand);
        t["book:Rook"]=((v,c)=>v.ThreeFoldingScreen(c),.03f,CastMode.Stand);
        t["book:Grist"]=((v,c)=>v.ThreePuzzleCube(c),.03f,CastMode.Stand);
        t["book:Cair"]=((v,c)=>v.ThreeMendedJug(c),.03f,CastMode.Stand);
        t["book:Varn"]=((v,c)=>v.ThreeBoneTrap(c),.11f,CastMode.Stand);
    }
    // One action, three blows, all stopped by the thing that stands before the golem.
    void ThreeBlows(Sculpt f,Casting c,Func<int,Vector3> at){for(int i=0;i<3;i++){ThreeFoeBolt(f,c,at(i),ThreeBlowTimes[i]);ThreeFlinch(c,c.Who.Id,ThreeBlowTimes[i]+.02f,.03f);}}
    // A long bone between two points, thick at both heads.
    static void ThreeLongBone(Sculpt f,Action<Piece> put,Vector3 a,Vector3 b,float r,Color tint)
    {
        var d=(b-a);float n=d.Length();d/=n;var w=MathF.Abs(d.Z)>.9f?new Vector3(1,0,0):SZ.Cross(d).Normalized();put(ThreeSpun(f,"Bone shaft",a,d,[(0,0),(r*1.25f,.02f*n),(r*1.1f,.12f*n),(r*.72f,.3f*n),(r*.66f,.5f*n),(r*.74f,.7f*n),(r*1.15f,.88f*n),(r*1.3f,.98f*n),(0,n)],12,tint,Surface.Mint));
        foreach(var end in new[]{a,b})foreach(float e in new[]{-1f,1f})put(f.Ovoid("Bone knuckle",end+w*(r*.8f*e),d,r*1.9f,r*2.1f,tint.Lightened(.12f),Surface.Mint));
    }

    // ── Rib Club · the bone nunchaku ─────────────────────────────────────────
    float ThreeBoneNunchaku(Casting c)
    {
        c.Beats(.32f,.44f,.86f,1.88f);
        var f=DrillFloor(c,1.88f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);var dir=W(K9Dir(c));dir=(dir-SZ*dir.Z).Normalized();var hit=HcChest(c,m)+cam*.3f+SZ*.1f;var rest=HcCrown(c,c.Who.Id)+SZ*1.0f+dir*.6f;
        // Two thigh bones on a short chain. One leads, the other is whipped round it and does the work.
        var axis=dir.Cross(SZ).Normalized();const float L=1.5f,gap=.62f;float Spin(float t)=>-14.5f*(Math.Min(t,.72f)-.72f);float aim=.25f;
        float A(float t)=>t<.72f?aim+Spin(t):aim+(s.Miss?2.6f:1.1f)*(1-MathF.Exp(-(t-.72f)*7));Vector3 Ray(float a)=>dir*MathF.Cos(a)+SZ*MathF.Sin(a);
        var grip=hit-Ray(aim)*(L+gap)-dir*.05f;Vector3 Lead(float t){var p=rest.Lerp(grip,Ease(t,.34f,.7f))+SZ*(.7f*Crest(Ease(t,.34f,.7f))-3.4f*(1-Ease(t,.02f,.24f)));float g=MathF.Max(0,t-.78f);return p-dir*(1.2f*(1-MathF.Exp(-g*4)))+SZ*(1.1f*g-(s.Miss?6.4f:5.8f)*g*g);}
        var lead=f.Hub("Leading bone",rest);ThreeMove(lead,Lead,t=>new Basis(axis,A(t)*.55f+1.9f),t=>.25f+.75f*Ease(t,.02f,.22f));var whip=f.Hub("Whipped bone",rest);
        Vector3 Whip(float t)=>Lead(t)+Ray(A(t))*gap;ThreeMove(whip,Whip,t=>new Basis(axis,A(t)),t=>.25f+.75f*Ease(t,.02f,.22f));
        // Rotation about dir×up turns dir toward up, so both bones are modelled lying along dir.
        void Put(Piece h,float from,float to,Color tone,Color wrap){ThreeLongBone(f,p=>On(p,h).Natural=true,rest+dir*from,rest+dir*to,.2f,tone);for(int i=0;i<4;i++){float u=Mathf.Lerp(from,to,.34f+.1f*i);On(ThreeSpun(f,"Bound cord",rest+dir*u,dir*MathF.Sign(to-from),[(.12f,-.05f),(.2f,0),(.12f,.05f)],12,wrap,Surface.Mint),h).Natural=true;}}
        Put(lead,-.12f,-L,ThreeBoneOld,ThreeBoneRed);Put(whip,.08f,L,ThreeBone,ThreeBoneViolet);for(int i=0;i<3;i++)On(ThreeSlab(f,"Cut rune",rest+dir*(.95f+.17f*i)+axis*.17f,dir,SZ,[new(-.05f,-.1f),new(.05f,-.03f),new(-.01f,.02f),new(.05f,.1f),new(-.05f,.03f),new(.01f,-.02f)],.08f,ThreeBoneViolet.Lightened(.3f),Surface.Mint,.01f),whip).Natural=true;
        for(int i=0;i<4;i++){int k=i;var link=f.Hub("Chain link",rest);ThreeMove(link,t=>Lead(t).Lerp(Whip(t),(k+.5f)/4),t=>new Basis(axis,A(t))*new Basis(dir,k%2*1.5f),t=>Ease(t,.04f,.22f));On(ThreeSpun(f,"Link",rest,axis,[(.08f,-.04f),(.15f,-.03f),(.15f,.03f),(.08f,.04f),(.08f,-.04f)],12,ThreeMarrow,Surface.Mint),link).Natural=true;}
        // The whipped end cuts a fan of bone light through the air as it comes round.
        ThreeLoft(f,"Whirled fan",40,6,(u,v,t)=>{float at=Math.Min(t,.73f)-.16f*(1-u)*Ease(t,.3f,.5f);float fade=1-Ease(t,.73f,.9f);return Lead(at)+Ray(A(at))*(gap+L*(1-.62f*v*fade));},ThreeMatter(ThreeBoneViolet,ThreeBoneLit,Colors.White,.55f,.9f,new(6,3),new(-2,0),.66f,.3f,.2f,.2f),.32f,.9f,0,0);
        HcBurst(c,HcWorld(m),.72f,4f,2);Slivers(f,hit,dir+SZ*.7f,1.8f,12,ThreeBoneLit,.73f,.13f);if(s.Miss)ThreeShrug(f,c,m,1.0f,1.82f);
        return .44f;
    }

    // ── Rib Cage · the closing ribs ──────────────────────────────────────────
    float ThreeClosingRibs(Casting c)
    {
        c.Beats(.52f,.72f,1.2f,2.42f);
        var f=DrillFloor(c,2.42f);var s=ThreeStudy!;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var (mid,along,order)=ThreeRank(c,c.Marks);var out1=SZ.Cross(along).Normalized();float reach=HcFoot(c,order[0]).DistanceTo(HcFoot(c,order[^1]))*.5f+1.15f;
        // A spine lies along the ground under the foes. Seven pairs of ribs stand open like a boat and slam shut over them.
        Vector3 Base(float t)=>mid-SZ*(3.8f*(1-Ease(t,.04f,.48f))+4.4f*MathF.Pow(Ease(t,1.92f,2.36f),1.4f));float Gape(float t)=>t<.72f?.62f+.42f*Ease(t,.3f,.6f):t<1.05f?1.04f*(1-MathF.Pow((t-.72f)/.33f,2.4f)):.07f*MathF.Abs(MathF.Sin((t-1.05f)*24))*MathF.Exp(-(t-1.05f)*9)+.8f*Ease(t,1.72f,2.0f);
        var spine=f.Hub("Long spine",mid);ThreeMove(spine,Base);for(int i=0;i<13;i++){float u=(i-6)/6f;var p=mid+along*(reach*1.08f*u)+SZ*.12f;On(ThreeSpun(f,"Vertebra",p-along*.13f,along,[(0,0),(.22f,.02f),(.17f,.13f),(.24f,.25f),(0,.27f)],10,i%2==0?ThreeBone:ThreeBoneOld,Surface.Mint),spine).Natural=true;On(ThreeSlab(f,"Spine thorn",p+SZ*.16f,along,SZ,[new(-.1f,-.08f),new(.1f,-.08f),new(.02f,.24f)],.1f,ThreeBoneOld,Surface.Mint,.03f),spine).Natural=true;}
        const float R=1.55f,H=2.95f;foreach(int e in new[]{-1,1}){int k=e;var half=f.Hub("Rib half",mid);ThreeMove(half,Base,t=>new Basis(along,-k*Gape(t)));
            for(int i=0;i<7;i++){int q=i;float u=(i-3)/3f;float slim=1-.1f*u*u,z=reach*u;var o=mid+along*z;On(ThreeTube(f,"Rib",26,9,(w,t)=>o+out1*(k*R*slim*MathF.Pow(MathF.Max(0,MathF.Sin(MathF.PI*(.03f+.93f*w))),.82f))+SZ*(.1f+H*slim*(1-MathF.Cos(MathF.PI*.985f*w))*.5f)+along*(.16f*MathF.Sin(w*MathF.PI)),(w,t)=>(.17f-.075f*w)*(1+.12f*MathF.Sin(w*20+q)),ThreeMatter(ThreeBoneDark,q%2==0?ThreeBone:ThreeBoneOld,ThreeBoneLit,1,.16f,new(3,10),Vector2.Zero,.8f,0,0,0,0,.4f),0,2.42f,0,0),half).Natural=true;}
            // Half a breastbone rides on the tips of each side. Their teeth fit into one another.
            Vector2[] edge=[new(-reach*1.0f,-.05f),new(reach*1.0f,-.05f),..Enumerable.Range(0,14).Select(i=>new Vector2(reach*(1f-i*2f/13),i%2==(k>0?0:1)?.3f:.12f))];On(ThreeSlab(f,"Half breastbone",mid+SZ*(H*.97f+.1f)+out1*(k*.16f),along,out1*-k,edge,.24f,ThreeBoneLit,Surface.Mint,.05f),half).Natural=true;for(int i=0;i<4;i++)On(ThreeSlab(f,"Breast rune",mid+SZ*(H*.97f+.24f)+out1*(k*.17f)+along*(reach*(-.66f+.44f*i)),along,out1,ThreeOval(.34f,.13f,10),.06f,ThreeBoneViolet,Surface.Mint,.02f),half).Natural=true;}
        Brief(f.Light("Breastbone shuts",mid+SZ*(H+.2f)+cam*.3f,4.2f,ThreeBoneLit,Surface.Starburst,.9f),1.05f,.22f);Brief(f.Floor("Shut ground",mid+SZ*.05f,reach*2.3f,ThreeBoneViolet,Surface.Wave,.8f),1.05f,.5f,.3f);
        foreach(int m in s.Foes){HcBurst(c,HcWorld(m,.2f),1.05f,3.0f,2);Slivers(f,HcChest(c,m)+cam*.3f,SX+SZ*.5f,1.6f,8,ThreeBoneLit,1.06f,.12f);if(s.Miss&&m!=s.Foes[0])ThreeShrug(f,c,m,1.34f,2.36f);}
        return .72f;
    }

    // ── Bone Wall · the ivory trowel ─────────────────────────────────────────
    float ThreeIvoryTrowel(Casting c)
    {
        c.Beats(.36f,.62f,1.2f,2.42f);
        var f=DrillFloor(c,2.42f);var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(flat).Normalized();var (mid,_,_)=ThreeRank(c,c.Marks);var row=ThreeAcross(c,c.Marks);var root=mid-flat*2.35f;
        // Three courses of knuckle bricks, laid from left to right by a trowel with nobody holding it.
        Vector3 Line(float q,float z)=>root+x*(3.7f*q)+flat*(.75f*q*q)+SZ*z;int laid=0;const int total=24;float Lay(int i)=>.2f+.76f*i/total;
        float Sink(float t,float q)=>3.4f*MathF.Pow(Ease(t,1.92f+.05f*MathF.Abs(q),2.34f),1.5f);
        for(int j=0;j<3;j++){int n=j==1?7:8;for(int i=0;i<n;i++){float q=(i-(n-1)*.5f)/3.9f,z=.3f+.52f*j;int k=laid++;float at=Lay(k);var home=Line(q,z);var tan=(Line(q+.05f,z)-Line(q-.05f,z)).Normalized();var face=tan.Cross(SZ).Normalized();if(face.Dot(cam)<0)face=-face;var brick=f.Hub("Knuckle brick",home);ThreeMove(brick,t=>home+SZ*(1.5f*(1-MathF.Pow(Ease(t,at,at+.13f),1.8f)))-SZ*Sink(t,q),t=>new Basis(face,.7f*(1-Ease(t,at,at+.13f))*(k%2==0?1:-1)),t=>Ease(t,at,at+.06f));
                On(ThreeSlab(f,"Brick",home,tan,SZ,[new(-.43f,-.2f),new(-.36f,-.24f),new(.36f,-.24f),new(.43f,-.2f),new(.45f,.0f),new(.43f,.2f),new(.36f,.24f),new(-.36f,.24f),new(-.43f,.2f),new(-.45f,0)],.62f,k%5==2?ThreeBoneOld:k%3==0?ThreeBoneLit:ThreeBone,Surface.Mint,.08f),brick).Natural=true;
                if(k%3==1)On(ThreeSlab(f,"Brick rune",home+face*.33f,tan,SZ,k%2==0?[new(-.16f,-.1f),new(0,.14f),new(.16f,-.1f),new(.08f,-.12f),new(0,.02f),new(-.08f,-.12f)]:[new(-.05f,-.15f),new(.05f,-.15f),new(.05f,-.03f),new(.17f,-.03f),new(.17f,.06f),new(.05f,.06f),new(.05f,.15f),new(-.05f,.15f)],.06f,ThreeBoneViolet.Lightened(.1f),Surface.Mint,.015f),brick).Natural=true;else foreach(float e in new[]{-1f,1f})On(f.Ovoid("Brick pit",home+face*.31f+tan*(.2f*e),face,.1f,.06f,ThreeBoneDark,Surface.Mint),brick).Natural=true;}}
        // Marrow mortar is spread along the top of each course just ahead of the bricks.
        for(int j=0;j<2;j++){int k=j;float a=Lay(8*j),b=Lay(8*(j+1));ThreeTube(f,"Marrow mortar",30,8,(u,t)=>Line(Mathf.Lerp(-1.0f,Mathf.Lerp(-1,1,Ease(t,a+.05f,b+.04f)),u)*.98f,.56f+.52f*k)+SZ*(.03f*MathF.Sin(u*26))-SZ*Sink(t,0),(u,t)=>.13f*(1+.25f*MathF.Sin(u*37+k))*Ease(t,a+.05f,a+.1f)+.001f,ThreeMatter(new("a85a10"),ThreeMarrow,ThreeBoneLit,1,.5f,new(2,14),Vector2.Zero,.8f),a+.05f,2.4f,0,0);}
        // The trowel: an ivory blade, a bent gold neck, a turned grip.
        Vector3 Hand(float t){float k=Math.Clamp((t-.2f)/.76f,0,.999f)*total;int j=k<8?0:k<15?1:2;float n=j==1?7:8,i=k-(j==0?0:j==1?8:15);float q=(i-(n-1)*.5f)/3.9f;return Line(Math.Clamp(q,-1.05f,1.05f),.3f+.52f*j)+SZ*(.62f+.09f*MathF.Sin(k*MathF.Tau))+flat*.35f;}
        Vector3 Smooth(float t)=>(Hand(t-.03f)+Hand(t)+Hand(t+.03f))/3;var start=Smooth(.2f);Vector3 Place(float t)=>t<.2f?start+SZ*(3.0f*(1-Ease(t,.02f,.2f))):t<1.0f?Smooth(t):t<1.05f?Smooth(1).Lerp(Line(0,1.75f)+flat*.3f,Ease(t,1.0f,1.05f)):Line(0,1.75f)+flat*.3f+SZ*(.5f*Crest(Ease(t,1.05f,1.3f)))+SZ*(7.5f*MathF.Pow(Ease(t,1.5f,2.1f),1.7f));
        var hub=f.Hub("Ivory trowel",start);ThreeMove(hub,Place,t=>new Basis(x,.35f)*new Basis(flat,.22f*MathF.Sin(t*30)*(1-Ease(t,1.0f,1.05f))));Piece P(Piece p){On(p,hub).Natural=true;return p;}
        P(ThreeSlab(f,"Trowel blade",start,x,flat,[new(-1.0f,0),new(-.6f,-.3f),new(.25f,-.4f),new(.45f,-.2f),new(.45f,.2f),new(.25f,.4f),new(-.6f,.3f)],.1f,ThreeBoneLit,Surface.Mint,.03f));P(ThreeSlab(f,"Blade rune",start+SZ*.07f,x,flat,[new(-.6f,0),new(-.2f,-.12f),new(.2f,0),new(-.2f,.12f)],.05f,ThreeBoneViolet,Surface.Mint,.02f));P(f.Limb("Trowel neck",start+x*.3f+SZ*.05f,start+x*.42f+SZ*.42f,.13f,ThreeMarrow,Surface.Mint));P(f.Limb("Trowel neck",start+x*.4f+SZ*.42f,start+x*.72f+SZ*.46f,.13f,ThreeMarrow,Surface.Mint));P(ThreeSpun(f,"Trowel grip",start+x*.68f+SZ*.46f,x,[(0,0),(.14f,0),(.19f,.14f),(.14f,.36f),(.2f,.66f),(.13f,.84f),(0,.88f)],14,ThreeBoneRed,Surface.Mint));
        // The last tap sets the wall. It answers in every rune and each ally behind it is covered.
        Brief(f.Light("Wall set",Line(0,1.4f)+cam*.5f,4.4f,ThreeMarrow,Surface.Starburst,.8f),1.05f,.24f);for(int i=0;i<row.Length;i++){int m=row[i];float at=1.05f+.05f*i;Brief(f.Floor("Cover drawn",HcFoot(c,m)+SZ*.06f,2.8f,ThreeMarrow,Surface.Wave,.85f),at,.45f,.3f);}
        return .62f;
    }

    // ── Knell · the rib trebuchet ────────────────────────────────────────────
    float ThreeRibTrebuchet(Casting c)
    {
        c.Beats(.44f,1.24f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int m=c.Marks[0],id=c.Who.Id;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(flat).Normalized();var (mid,_,_)=ThreeRank(c,s.Allies);var foot=mid-flat*2.9f-x*.5f;var hit=HcChest(c,m)+cam*.2f;var go=hit-foot;go=(go-SZ*go.Z).Normalized();var side=SZ.Cross(go).Normalized();
        Vector3 Place(float t)=>foot-SZ*(5.8f*(1-Ease(t,.03f,.4f))+6.2f*MathF.Pow(Ease(t,2.5f,3.0f),1.4f));var hub=f.Hub("Rib trebuchet",foot);ThreeMove(hub,Place,t=>new Basis(side,-.05f*MathF.Sin((t-1.3f)*24)*MathF.Exp(-MathF.Max(0,t-1.3f)*6)*(t>1.3f?1:0)));void P(Piece p)=>On(p,hub).Natural=true;
        // Two sledges, four leg bones and an axle.
        var axle=foot+SZ*2.5f;foreach(float e in new[]{-1f,1f}){ThreeLongBone(f,P,foot+side*(.72f*e)-go*1.45f+SZ*.16f,foot+side*(.72f*e)+go*1.45f+SZ*.16f,.17f,ThreeBoneOld);ThreeLongBone(f,P,foot+side*(.72f*e)-go*1.05f+SZ*.25f,axle+side*(.62f*e),.16f,ThreeBone);ThreeLongBone(f,P,foot+side*(.72f*e)+go*1.05f+SZ*.25f,axle+side*(.62f*e),.16f,ThreeBone);}P(f.Limb("Axle",axle-side*.85f,axle+side*.85f,.2f,ThreeMarrow,Surface.Mint));P(f.Limb("Cross tie",foot+side*.72f+go*1.1f+SZ*.2f,foot-side*.72f+go*1.1f+SZ*.2f,.18f,ThreeBoneOld,Surface.Mint));
        // The blows strike the round winding shield on the near side. Each turns it one notch and hauls the arm lower.
        float Notch(float t){float n=0;foreach(var b in ThreeBlowTimes)n+=Ease(t,b,b+.1f);return n/3;}float Arm(float t)=>t<1.3f?-.25f+1.0f*Notch(t):.75f-2.75f*MathF.Pow(Ease(t,1.3f,1.44f),1.4f)+.35f*Ease(t,1.46f,1.7f)+.12f*MathF.Sin((t-1.46f)*9)*Ease(t,1.46f,1.6f)*MathF.Exp(-MathF.Max(0,t-1.46f)*3);
        // Arm: positive angle brings the long end down at the back.
        var beam=On(f.Hub("Throwing arm",axle),hub);beam.Animate=(p,t)=>{p.Node.Position=axle-foot;p.Node.Basis=new Basis(side,-Arm(t));};void B(Piece p)=>On(p,beam).Natural=true;var tip=axle-go*2.5f;ThreeLongBone(f,B,axle+go*.95f,tip,.19f,ThreeBoneLit);
        // A heavy skull is the counterweight.
        var skull=axle+go*1.15f-SZ*.55f;B(f.Limb("Skull strap",axle+go*1.0f,skull+SZ*.3f,.16f,ThreeMarrow,Surface.Mint));B(f.Ovoid("Skull weight",skull,go,1.0f,1.12f,ThreeBone,Surface.Mint));B(ThreeSlab(f,"Skull jaw",skull+go*.28f-SZ*.44f,side,SZ,[new(-.32f,-.18f),new(.32f,-.18f),new(.38f,.18f),new(-.38f,.18f)],.5f,ThreeBoneOld,Surface.Mint,.06f));foreach(float e in new[]{-1f,1f}){B(f.Ovoid("Skull socket",skull+go*.44f+side*(.22f*e)+SZ*.06f,go,.3f,.2f,ThreeBoneDark,Surface.Mint));B(f.Ovoid("Socket ember",skull+go*.52f+side*(.22f*e)+SZ*.06f,go,.15f,.12f,ThreeMarrow,Surface.Mint));B(f.Ovoid("Side socket",skull+side*(.42f*e)+go*.16f+SZ*.04f,side,.28f,.2f,ThreeBoneDark,Surface.Mint));}
        var near=side.Dot(cam)>0?side:-side;var disc=axle+near*1.0f-SZ*.0f;var wheel=On(f.Hub("Winding shield",disc),hub);wheel.Animate=(p,t)=>{p.Node.Position=disc-foot;p.Node.Basis=new Basis(near,-2.1f*Notch(t)+(t>1.3f?6f*MathF.Pow(Ease(t,1.3f,1.7f),.7f):0));};void D(Piece p)=>On(p,wheel).Natural=true;D(ThreeSpun(f,"Shield disc",disc-near*.1f,near,[(0,0),(.82f,0),(.92f,.08f),(.82f,.2f),(.3f,.22f),(.22f,.36f),(0,.38f)],24,ThreeBoneRed,Surface.Mint));for(int i=0;i<9;i++){float a=i*MathF.Tau/9;var o=SZ*MathF.Cos(a)+near.Cross(SZ)*MathF.Sin(a);D(ThreeSlab(f,"Ratchet tooth",disc+o*.96f,o,near.Cross(o),[new(-.1f,-.14f),new(.18f,-.1f),new(-.02f,.14f)],.18f,ThreeMarrow,Surface.Mint,.03f));if(i%3==0)D(f.Limb("Shield spoke",disc+near*.16f+o*.25f,disc+near*.14f+o*.78f,.12f,ThreeBoneLit,Surface.Mint));}
        ThreeBlows(f,c,_=>disc+near*.15f);
        // A broken rib burns in the sling and leaves at the top of the swing.
        Vector3 Tip(float t)=>Place(t)+(axle-foot)+new Basis(side,-Arm(t))*(tip-axle);const float let=1.38f;var free=Tip(let)+SZ*.1f;var arc=HcLob(free,hit,1.5f);var rib=f.Hub("Burning rib",tip);Vector3 Rib(float t){if(t<let)return Tip(t)-SZ*(.38f*(1-Ease(t,1.3f,1.36f)));if(t<1.6f)return arc((t-let)/(1.6f-let));float g=t-1.6f;return hit-go*(.9f*(1-MathF.Exp(-g*5)))+SZ*(1.8f*g-5f*g*g);}
        ThreeMove(rib,Rib,t=>new Basis(side,t<let?.2f:-18f*(Math.Min(t,1.6f)-let)-5f*MathF.Max(0,t-1.6f)),t=>Ease(t,.1f,.3f));On(ThreeTube(f,"Rib shot",22,9,(u,t)=>{float a=(u-.5f)*2.5f;return tip+go*(1.05f*MathF.Sin(a))+SZ*(1.05f*(1-MathF.Cos(a))-.3f);},(u,t)=>.1f+.12f*MathF.Sin(u*MathF.PI),ThreeMatter(ThreeBoneDark,ThreeBoneLit,ThreeMarrow,1,.35f,new(2,8),Vector2.Zero,.74f),0,3.0f,0,0),rib).Natural=true;
        for(int i=0;i<10;i++){int k=i;ThreePuff(f,"Rib fire",t=>{float lag=t>let&&t<1.66f?.011f*k:0;var p=Rib(t-lag);return p+go*(t<let?.09f*(k-5):0)+SZ*(.12f+.05f*(k%3)*(t<let?2:1));},t=>(.33f-.02f*k)*Ease(t,.98f,1.22f)*(1-Ease(t,1.72f,1.96f))+.001f,k*1.7f,ThreeFlare(k),.98f,2.0f);}
        HcBurst(c,HcWorld(m),1.6f,5f,3);Slivers(f,hit,-go+SZ*.7f,2.2f,14,ThreeMarrow,1.61f,.15f);
        Brief(f.Light("Marrow mends",HcChest(c,id)+cam*.7f,2.4f,ThreeGood,Surface.Starburst,.8f),1.98f,.26f);
        return 1.24f;
    }

    // ── Rook · the folding screen ────────────────────────────────────────────
    float ThreeFoldingScreen(Casting c)
    {
        c.Beats(.44f,1.24f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(flat).Normalized();var (mid,_,_)=ThreeRank(c,s.Allies);const float w=1.75f,h=2.75f;
        // Four panels on hinges. Folded, they are one narrow post by the golem; every blow drives one more leaf open.
        var root=mid-flat*2.7f-x*(w*1.95f);float Open(int i,float t)=>i==0?1:Ease(t,ThreeBlowTimes[i-1],ThreeBlowTimes[i-1]+.2f);float Sink(float t)=>4.6f*(1-Ease(t,.03f,.4f))+4.9f*MathF.Pow(Ease(t,2.5f,3.0f),1.4f);
        float Turn(int i,float t){float z=(i%2==0?1:-1);float shut=z*1.46f,wide=z*.3f;return Mathf.Lerp(shut,wide,Open(i,t)*(i==0?Ease(t,.5f,.7f):1));}
        Vector3 Corner(int i,float t){var p=root-SZ*Sink(t);for(int j=0;j<i;j++){float a=Turn(j,t);p+=(x*MathF.Cos(a)+flat*MathF.Sin(a))*w;}return p;}
        for(int i=0;i<4;i++){int k=i;var o=root;var leaf=f.Hub("Screen leaf",o);ThreeMove(leaf,t=>Corner(k,t),t=>new Basis(SZ,Turn(k,t)));void L(Piece p)=>On(p,leaf).Natural=true;
            // Bone posts and rails, a gallery of bent ribs along the top, blue skin below with a painted wave.
            foreach(float e in new[]{.06f,w-.06f})ThreeLongBone(f,L,o+x*e+SZ*.1f,o+x*e+SZ*(h+.15f),.11f,ThreeBone);foreach(float z in new[]{.32f,1.7f,h-.1f})L(f.Limb("Screen rail",o+x*.08f+SZ*z,o+x*(w-.08f)+SZ*z,.13f,ThreeBoneOld,Surface.Mint));
            L(ThreeSlab(f,"Screen skin",o+x*(w*.5f)+SZ*1.0f,x,SZ,ThreeBoxed(w-.2f,1.32f),.07f,new Color("2c6fb4"),Surface.Mint,.02f));L(ThreeSlab(f,"Painted wave",o+x*(w*.5f)+SZ*.7f,x,SZ,[new(-.76f,-.32f),new(.76f,-.32f),new(.76f,.02f),new(.5f,.18f),new(.3f,.1f),new(.18f,.3f),new(-.06f,.44f),new(-.3f,.36f),new(-.16f,.28f),new(-.12f,.12f),new(-.36f,.02f),new(-.76f,.16f)],.11f,ThreeBoneSea,Surface.Mint,.02f));L(ThreeSlab(f,"Wave cap",o+x*(w*.5f)+SZ*.7f,x,SZ,[new(.18f,.3f),new(-.06f,.46f),new(-.34f,.38f),new(-.16f,.3f),new(0,.32f)],.14f,ThreeBoneLit,Surface.Mint,.02f));if(k is 1 or 2)L(ThreeSlab(f,"Painted moon",o+x*(w*(k==1?.72f:.3f))+SZ*1.38f,x,SZ,ThreeOval(.4f,.4f,16),.11f,ThreeBoneLit,Surface.Mint,.02f));
            for(int j=0;j<4;j++){float a=w*(.2f+.2f*j);L(ThreeTube(f,"Gallery rib",12,7,(u,t)=>o+x*(a+.1f*MathF.Sin(u*MathF.PI))+SZ*Mathf.Lerp(1.72f,h-.12f,u),(u,t)=>.055f+.03f*MathF.Sin(u*MathF.PI),ThreeCarvedSkin(ThreeBoneDark,ThreeBone,ThreeBoneLit),0,3.06f,0,0));}}
        // Every blow lands on the leaf that it opens.
        ThreeBlows(f,c,i=>Corner(i+1,ThreeBlowTimes[i]+.02f)+SZ*1.4f+x*.2f+cam*.12f);
        var others=ThreeAcross(c,c.Marks);for(int i=0;i<others.Length;i++){int m=others[i];float at=1.6f+.07f*i;var home=HcFoot(c,m);
            // A run of ribs, one bent bay of the gallery, comes down off the screen and stands over each ally.
            var a0=Corner(2,1.5f)+SZ*2.2f;int kk=i;for(int j=0;j<5;j++){int q=j;float a=MathF.PI*(.14f+.18f*j);var o=home+x*(1.12f*MathF.Cos(a))-flat*(1.12f*MathF.Sin(a));var arc=HcLob(a0+x*(.3f*j),o,1.1f);var bay=f.Hub("Gallery bay",o);ThreeMove(bay,t=>arc(MathF.Pow(Ease(t,at-.3f+.012f*q,at+.012f*q),1.3f))-SZ*(2.2f*MathF.Pow(Ease(t,2.52f,2.92f),1.4f)),t=>new Basis(SZ,3*(1-Ease(t,at-.3f,at))),t=>t<at-.3f+.012f*q?.001f:Ease(t,at-.3f+.012f*q,at-.16f));On(ThreeTube(f,"Bay rib",14,8,(u,t)=>o+SZ*(1.35f*u)+(home-o)*(.42f*u*u),(u,t)=>.1f-.05f*u,ThreeCarvedSkin(ThreeBoneDark,ThreeBone,ThreeBoneSea),0,3.06f,0,0),bay).Natural=true;On(f.Ovoid("Bay foot",o+SZ*.08f,SZ,.3f,.22f,ThreeBoneSea,Surface.Mint),bay).Natural=true;}
            Brief(f.Floor("Bay stands",home+SZ*.06f,2.8f,ThreeBoneSea,Surface.Wave,.85f),at,.45f,.3f);}
        return 1.24f;
    }

    // ── Grist · the puzzle cube ──────────────────────────────────────────────
    float ThreePuzzleCube(Casting c)
    {
        c.Beats(.44f,1.24f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int id=c.Who.Id;var cam=HcCam(c);var x=SZ.Cross(cam).Normalized();var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var seat=HcCrown(c,id)+SZ*1.55f+x*.95f;const float z=.62f;
        // Twenty-seven carved bone cubes. It starts three turns away from solved, and every blow makes one of them.
        var ex=(x+flat).Normalized();var ey=SZ.Cross(ex).Normalized();var ez=SZ;var frame=new Basis(ex,ey,ez);Vector3[] axes=[ez,ex,ey];int[] sides=[1,1,-1];
        float Quarter(int i,float t)=>MathF.PI*.5f*Ease(t,ThreeBlowTimes[i],ThreeBlowTimes[i]+.15f);
        Vector3 Way(float t)=>seat-SZ*(4.4f*(1-Ease(t,.03f,.4f)))+SZ*(.07f*MathF.Sin(t*5)+.75f*Crest(Ease(t,1.36f,1.72f)))-SZ*((seat.Z-HcFoot(c,id).Z+1.6f)*MathF.Pow(Ease(t,2.42f,3.0f),1.8f))-flat*(1.3f*Ease(t,2.3f,2.7f));
        Basis Look(float t)=>new Basis(x,.42f)*new Basis(SZ,.12f*MathF.Sin(t*2.2f)+MathF.Tau*Ease(t,1.38f,1.72f));var hub=f.Hub("Puzzle cube",seat);ThreeMove(hub,Way,Look,t=>(.3f+.7f*Ease(t,.03f,.32f))*(1+.14f*Crest(Ease(t,1.54f,1.74f))));
        On(f.Ovoid("Cube heart",seat,SZ,1.2f,1.2f,ThreeMarrow,Surface.Mint),hub).Natural=true;Color[] paint=[ThreeBoneGreen,ThreeBoneSea,ThreeMarrow,ThreeBoneRed,ThreeBoneViolet,ThreeBoneLit];
        for(int a=-1;a<=1;a++)for(int b=-1;b<=1;b++)for(int d=-1;d<=1;d++){if(a==0&&b==0&&d==0)continue;Vector3 solved=new(a,b,d);
            // Undo the three turns, last one first, to find where this cube starts.
            Vector3[] local=[new(0,0,1),new(1,0,0),new(0,1,0)];var turn=Basis.Identity;var p0=solved;bool[] inside=new bool[3];for(int i=2;i>=0;i--){inside[i]=MathF.Abs(p0.Dot(local[i])-sides[i])<.1f;if(inside[i]){var undo=new Basis(local[i],-MathF.PI*.5f);p0=undo*p0;turn=undo*turn;}}
            var begin=turn;Basis Now(float t){var r=begin;for(int i=0;i<3;i++)if(inside[i])r=new Basis(local[i],Quarter(i,t))*r;return r;}
            Vector3 World(Vector3 v)=>ex*v.X+ey*v.Y+ez*v.Z;var home=seat+World(solved)*z;var cube=On(f.Hub("Small cube",home),hub);cube.Animate=(p,t)=>{var r=Now(t);var full=frame*r*frame.Transposed();p.Node.Basis=full;p.Node.Position=full*(World(solved)*z);};
            On(ThreeSlab(f,"Cube bone",home,ex,ey,ThreeBoxed(z*.95f,z*.95f),z*.95f,(a+b+d)%2==0?ThreeBone:ThreeBoneOld,Surface.Mint,.07f),cube).Natural=true;
            void Face(Vector3 n,Vector3 u,Vector3 v,Color tone,int seed){On(ThreeSlab(f,"Carved tile",home+n*(z*.485f),u,v,[new(-.19f,-.23f),new(.19f,-.23f),new(.23f,-.19f),new(.23f,.19f),new(.19f,.23f),new(-.19f,.23f),new(-.23f,.19f),new(-.23f,-.19f)],.07f,tone,Surface.Mint,.025f),cube).Natural=true;}
            if(a!=0)Face(ex*a,ey,ez,a>0?paint[0]:paint[1],b+d);if(b!=0)Face(ey*b,ez,ex,b>0?paint[2]:paint[3],a+d);if(d!=0)Face(ez*d,ex,ey,d>0?paint[4]:paint[5],a+b);}
        ThreeBlows(f,c,_=>seat+cam*.9f+SZ*.2f);for(int i=0;i<3;i++)Slivers(f,seat+axes[i]*(sides[i]*.9f)+cam*.4f,axes[i]*sides[i]+SZ*.3f,1.2f,6,ThreeBoneLit,ThreeBlowTimes[i]+.13f,.1f);
        // Solved, it spins once and lets out its stored turns as a quick green ring down over the golem.
        var foot=HcFoot(c,id);Brief(f.Light("Cube solved",seat+cam*1.1f,4.2f,ThreeBoneGreen,Surface.Starburst,.9f),1.56f,.28f);for(int i=0;i<9;i++){int k=i;float go=1.54f+.035f*i;var bit=f.Hub("Let-out turn",seat);ThreeMove(bit,t=>{float q=Math.Clamp((t-go)/.4f,0,1);float a=k*.8f+q*4.6f;return seat.Lerp(foot,q)+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*(.5f+.75f*MathF.Sin(q*2.6f))+SZ*(.9f*4*q*(1-q)*.6f+.3f-.75f*MathF.Pow(q,8));},t=>new Basis(x,(t-go)*13+k)*new Basis(SZ,k),t=>t<go||t>go+.42f?.001f:Ease(t,go,go+.06f));On(ThreeSlab(f,"Turn cube",seat,ex,ey,ThreeBoxed(.36f,.36f),.36f,i%3==0?ThreeBone:ThreeBoneGreen,Surface.Mint,.05f),bit).Natural=true;foreach(float e in new[]{-1f,1f})On(ThreeSlab(f,"Turn tile",seat+ez*(.19f*e),ex,ey,ThreeBoxed(.24f,.24f),.04f,ThreeBoneLit,Surface.Mint,.01f),bit).Natural=true;}
        if(s.Improved){int next=s.Pick;var to=HcChest(c,next)+cam*.3f;var arc=HcLob(seat,to,1.6f);var bit=f.Hub("Spare cube",seat);ThreeMove(bit,t=>arc(MathF.Pow(Math.Clamp((t-1.78f)/.34f,0,1),1.1f))-SZ*(2.4f*MathF.Pow(Ease(t,2.2f,2.6f),1.5f)),t=>new Basis(x,t*12)*new Basis(SZ,t*9),t=>t<1.78f||t>2.6f?.001f:Ease(t,1.78f,1.86f));On(ThreeSlab(f,"Spare bone",seat,ex,ey,ThreeBoxed(.6f,.6f),.6f,ThreeBone,Surface.Mint,.07f),bit).Natural=true;foreach(var (n,u,v,q) in new[]{(ez,ex,ey,4),(ex,ey,ez,0),(ey,ez,ex,2),(-ex,ey,ez,1),(-ey,ez,ex,3),(-ez,ex,ey,5)})On(ThreeSlab(f,"Spare tile",seat+n*.31f,u,v,ThreeBoxed(.44f,.44f),.06f,paint[q],Surface.Mint,.02f),bit).Natural=true;HcWake(f,"Spare pace",u=>arc(u),1.78f,.34f,10,.4f,ThreeBoneGreen,ThreeBoneLit);Brief(f.Light("Pace shared",to+cam*.3f,2f,ThreeBoneGreen,Surface.Starburst,.8f),2.12f,.2f);}
        return 1.24f;
    }

    // ── Cair · the mended jug ────────────────────────────────────────────────
    float ThreeMendedJug(Casting c)
    {
        c.Beats(.44f,1.24f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int id=c.Who.Id;var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(flat).Normalized();var foot=HcFoot(c,id)-flat*2.2f+x*.7f;var chest=HcChest(c,id)+cam*.5f;
        (float R,float Z)[] form=[(0,0),(.62f,0),(.7f,.1f),(1.02f,.62f),(1.16f,1.15f),(1.06f,1.68f),(.7f,2.12f),(.44f,2.36f),(.4f,2.72f),(.6f,3.0f),(.64f,3.08f),(.5f,3.06f),(.3f,2.7f),(0,2.66f)];float Rad(float z){for(int i=2;i<9;i++)if(z<=form[i+1].Z)return Mathf.Lerp(form[i].R,form[i+1].R,(z-form[i].Z)/(form[i+1].Z-form[i].Z));return .6f;}
        // A bone-white jug on a carved ring. It takes the blows, cracks a little further each time, and is mended with marrow.
        float Knock(float t){float n=0;foreach(var b in ThreeBlowTimes)if(t>b)n+=.09f*MathF.Sin((t-b)*34)*MathF.Exp(-(t-b)*9);return n;}float Pour(float t)=>.95f*Ease(t,1.36f,1.56f)*(1-Ease(t,2.16f,2.42f));Vector3 Place(float t)=>foot-SZ*(4.6f*(1-Ease(t,.03f,.4f))+5.2f*MathF.Pow(Ease(t,2.52f,3.0f),1.4f))+SZ*(1.0f*Ease(t,1.3f,1.5f)*(1-Ease(t,2.16f,2.44f)))+flat*(.5f*Ease(t,1.3f,1.5f)*(1-Ease(t,2.16f,2.44f)));
        Basis Pose(float t)=>new Basis(x,Pour(t))*new Basis(flat,Knock(t));var hub=f.Hub("Bone jug",foot);ThreeMove(hub,Place,Pose);void P(Piece p)=>On(p,hub).Natural=true;P(ThreeSpun(f,"Jug wall",foot,SZ,form,30,ThreeBoneLit,Surface.Mint));P(ThreeSpun(f,"Shoulder band",foot+SZ*1.74f,SZ,[(1.0f,-.08f),(1.08f,0),(.94f,.12f)],30,new Color("d8a24a"),Surface.Mint));P(ThreeSpun(f,"Foot ring",foot+SZ*.05f,SZ,[(.6f,-.06f),(.78f,-.02f),(.78f,.1f),(.68f,.14f)],24,new Color("d8a24a"),Surface.Mint));
        P(ThreeTube(f,"Jug handle",20,8,(u,t)=>foot-x*(.52f+.86f*MathF.Sin(u*MathF.PI))+SZ*(2.86f-1.3f*u)-x*(.42f*u),(u,t)=>.12f,ThreeCarvedSkin(ThreeBoneOld,ThreeBone,ThreeBoneLit),0,3.06f,0,0));P(ThreeSlab(f,"Jug lip",foot+flat*.68f+SZ*3.04f,x,flat,[new(-.3f,-.16f),new(.3f,-.16f),new(.1f,.24f),new(-.1f,.24f)],.12f,ThreeBoneLit,Surface.Mint,.03f));
        // Cracks: three branching lines, one set for each blow. Marrow rises in them from the bottom after the third.
        var rnd=new[]{.12f,-.2f,.16f,-.1f,.2f,-.15f,.1f,-.18f};float baseA=MathF.Atan2(flat.Y,flat.X);for(int b=0;b<3;b++)for(int g=0;g<3;g++){int bb=b,gg=g;float a0=baseA+(b-1)*.62f+.05f*g,z0=1.35f-.22f*b,dirA=g==0?.09f:g==1?-.12f:.3f,dirZ=g==0?.98f:g==1?-.95f:.3f;Vector3 Crack(float u,float lift){float q=u*7;int i=(int)MathF.Min(6,q);float jag=Mathf.Lerp(rnd[(i+gg*2+bb)%8],rnd[(i+1+gg*2+bb)%8],q-i);float zz=Math.Clamp(z0+dirZ*u*(gg==2?.6f:1.0f)+(gg==2?jag*.8f:0),.14f,2.2f),a=a0+dirA*u*(gg==2?3.2f:1)+(gg==2?0:jag);float r=Rad(zz)+lift;return foot+new Vector3(MathF.Cos(a)*r,MathF.Sin(a)*r,zz);}
            float at=ThreeBlowTimes[b];On(ThreeTube(f,"Crack",24,5,(u,t)=>Crack(u*Ease(t,at,at+.1f),.0f),(u,t)=>.042f*(1-.5f*u)*Ease(t,at,at+.02f)+.0005f,ThreeMatter(new("2a1c12"),new("4a3422"),new("6a4c30"),1,.02f,new(2,8),Vector2.Zero,.9f),at,3.06f,0,0),hub).Natural=true;
            On(ThreeTube(f,"Marrow seam",24,6,(u,t)=>Crack(u*Ease(t,1.24f+.03f*bb,1.42f+.03f*bb),.02f),(u,t)=>.075f*(1-.35f*u)*Ease(t,1.24f+.03f*bb,1.3f+.03f*bb)+.0005f,ThreeMatter(new("c4700c"),ThreeMarrow,new("fff3c0"),1,.75f,new(2,8),new(0,-3),.66f),1.24f,3.06f,0,0),hub).Natural=true;}
        ThreeBlows(f,c,i=>foot+SZ*(1.35f-.22f*i)+flat*1.12f+x*((i-1)*-.4f));
        // Whole again, it leans over the golem and pours.
        Vector3 Lip(float t)=>Place(t)+Pose(t)*(flat*.86f+SZ*3.06f);ThreeTube(f,"Poured marrow",34,11,(u,t)=>{float h=Ease(t,1.46f,1.6f),l=Ease(t,2.06f,2.24f);float q=Mathf.Lerp(l,h,u);var a=Lip(t);return a.Lerp(chest,q)+flat*(.5f*q*(1-q)*2)+SZ*(.5f*q*(1-q)*2);},(u,t)=>(.2f+.05f*MathF.Sin(u*15-t*30))*Ease(t,1.46f,1.52f)*(1-Ease(t,2.16f,2.25f))+.001f,ThreeMatter(new("c4700c"),ThreeMarrow,new("fff3c0"),1,.6f,new(4,9),new(0,-6),.7f),1.46f,2.26f,0,0);
        var home=HcFoot(c,id);ThreeLoft(f,"Marrow pool",44,10,(u,v,t)=>{float a=u*MathF.Tau,g=Ease(t,1.62f,1.9f),d=Ease(t,2.5f,2.94f);float r=(1.35f+.12f*MathF.Sin(a*3+1)+.07f*MathF.Sin(a*5))*g*v;return home+new Vector3(MathF.Cos(a)*r,MathF.Sin(a)*r,.05f+(.16f*(1-v*v)+.04f*MathF.Sin(v*14-t*13)*(1-v))*g-.4f*d);},ThreeMatter(new("c4700c"),ThreeMarrow,new("fff3c0"),1,.55f,new(8,5),new(.8f,-1.2f),.72f,0,.1f),1.62f,2.96f,0,0);
        if(s.Improved)ThreeLifted(f,c,id,"poison",1.5f,.8f);Brief(f.Light("Marrow goes in",chest+cam*.3f,3f,ThreeMarrow,Surface.Starburst,.85f),1.6f,.3f);
        return 1.24f;
    }

    // ── Varn · the bone trap ─────────────────────────────────────────────────
    float ThreeBoneTrap(Casting c)
    {
        c.Beats(.44f,1.26f,1.74f,3.06f);
        var f=DrillFloor(c,3.06f);var s=ThreeStudy!;int id=c.Who.Id,m=c.Marks[0];var cam=HcCam(c);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var x=SZ.Cross(flat).Normalized();var go=HcFoot(c,m)-HcFoot(c,id);go=(go-SZ*go.Z).Normalized();var foot=HcFoot(c,id)+go*2.5f-flat*.5f+SZ*.12f;var land=HcFoot(c,m)+SZ*.5f;
        // Two collar bones set with teeth on a springed plate. The blows fall on the plate and press the jaws open, a notch each.
        float Gape(float t){float n=0;foreach(var b in ThreeBlowTimes)n+=Ease(t,b,b+.09f)/3;return (.2f+1.2f*n)*(1-MathF.Pow(Ease(t,1.55f,1.6f),2))+.1f*MathF.Abs(MathF.Sin((t-1.6f)*30))*MathF.Exp(-MathF.Max(0,t-1.6f)*10)*(t>1.6f?1:0);}
        var arc=HcLob(foot,land,2.0f);Vector3 Way(float t)=>(t<1.3f?foot-SZ*(.12f*Ease(t,1.22f,1.28f)):arc(Ease(t,1.3f,1.6f)))-SZ*(1.6f*(1-Ease(t,.03f,.36f))+2.6f*MathF.Pow(Ease(t,2.5f,2.96f),1.5f))+x*(.1f*MathF.Sin((t-1.6f)*30)*MathF.Exp(-MathF.Max(0,t-1.6f)*6)*(t>1.6f?1:0));
        var hub=f.Hub("Bone trap",foot);ThreeMove(hub,Way,t=>new Basis(SZ,-MathF.Tau*Ease(t,1.3f,1.58f)),t=>1.12f);void P(Piece p)=>On(p,hub).Natural=true;
        P(f.Limb("Trap bar",foot-x*1.55f,foot+x*1.55f,.2f,ThreeBoneOld,Surface.Mint));P(ThreeSpun(f,"Trap pan",foot-SZ*.02f,SZ,[(0,0),(.46f,0),(.52f,.06f),(.4f,.14f),(0,.12f)],18,ThreeBoneViolet,Surface.Mint));P(ThreeSlab(f,"Pan mark",foot+SZ*.13f,x,flat,[new(0,-.28f),new(.1f,-.06f),new(.28f,0),new(.1f,.06f),new(0,.28f),new(-.1f,.06f),new(-.28f,0),new(-.1f,-.06f)],.05f,ThreeBoneLit,Surface.Mint,.015f));foreach(float e in new[]{-1f,1f})for(int i=0;i<4;i++)P(ThreeSpun(f,"Trap spring",foot+x*((1.12f+.13f*i)*e)+SZ*.02f,x,[(.13f,-.04f),(.23f,0),(.13f,.04f)],14,ThreeMarrow,Surface.Mint));
        foreach(int e in new[]{-1,1}){int k=e;var jaw=On(f.Hub("Trap jaw",foot),hub);jaw.Animate=(p,t)=>{p.Node.Position=Vector3.Zero;p.Node.Basis=new Basis(x,-k*Gape(t));};
            // Each jaw is a bow over the bar; upright when shut, flat on the grass when set.
            Vector3 Bow(float u){float a=MathF.PI*u;return foot-x*(1.08f*MathF.Cos(a))+SZ*(1.12f*MathF.Sin(a))+flat*(.07f*k);}On(ThreeTube(f,"Collar bone",30,9,(u,t)=>Bow(u)+SZ*(.08f*MathF.Sin(u*MathF.Tau)),(u,t)=>.1f+.05f*MathF.Abs(MathF.Cos(u*MathF.PI)),ThreeCarvedSkin(ThreeBoneDark,ThreeBone,ThreeBoneLit),0,3.06f,0,0),jaw).Natural=true;
            for(int i=0;i<7;i++){float u=(i+1+(k>0?.25f:-.25f))/8f;var o=Bow(u);var inn=(foot+SZ*.25f-o).Normalized();On(ThreeSpun(f,"Trap tooth",o,(inn*.55f-flat*(k*.75f)).Normalized(),[(0,-.06f),(.11f,0),(.07f,.22f),(0,.42f)],8,i==3?ThreeMarrow:ThreeBoneLit,Surface.Mint),jaw).Natural=true;}}
        ThreeBlows(f,c,_=>foot+SZ*.35f);
        // The chain stays with the golem. Once the jaws shut it is pulled tight.
        var hold=HcChest(c,id)+go*.5f-SZ*.3f;const int links=17;for(int i=0;i<links;i++){int k=i;float u=(i+.5f)/links;var link=f.Hub("Trap chain",foot);Vector3 At(float w,float t){var a=hold;var b=Way(t);float slack=Mathf.Lerp(.45f,.06f,Ease(t,1.64f,1.8f));if(t>1.3f&&t<1.64f)slack=.7f;return a.Lerp(b,w)-SZ*(slack*4*w*(1-w))-SZ*(3.0f*MathF.Pow(Ease(t,2.5f,2.96f),1.5f)*(1-w));}
            ThreeMove(link,t=>{var p=At(u,t);float floor=HcFoot(c,id).Z+.08f;if(p.Z<floor&&t<2.5f)p.Z=floor;return p;},t=>HcTurnTo(x,(At(Math.Min(1,u+.03f),t)-At(u-.03f,t)).Normalized())*new Basis(x,k%2*1.5f),t=>Ease(t,.1f,.34f)*Mathf.Lerp(.75f,1.25f,Ease(t,1.3f,1.6f)));On(ThreeSlab(f,"Chain link",foot,x,flat,ThreeOval(.42f,.26f,14),.1f,k%2==0?ThreeBoneViolet.Darkened(.25f):ThreeMarrow,Surface.Mint,.03f),link).Natural=true;}
        HcBurst(c,HcWorld(m,.2f),1.6f,3.6f,2);Slivers(f,land+cam*.3f,SX+SZ*.5f,1.8f,12,ThreeBoneLit,1.61f,.13f);Brief(f.Floor("Caught",HcFoot(c,m)+SZ*.06f,2.9f,ThreeBoneViolet,Surface.Wave,.85f),1.6f,.45f,.3f);
        return 1.26f;
    }
}
