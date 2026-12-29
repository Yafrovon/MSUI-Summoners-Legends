using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Ethereal. A trader between places: openings in the air, folded time, and goods held in trust.
public partial class Valley
{
    static readonly Color ThreeGulf=new("1a0a3c"),ThreeRift=new("a56bff"),ThreeRiftPale=new("efe2ff"),ThreeVaultIron=new("4a4668"),ThreeVaultBrass=new("e0aa4c"),
        ThreeStarCloth=new("5a37c8"),ThreeInk=new("130a24");

    static void ThreeCastsEthereal(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Ethereal:1:Phase Edge"]=((v,c)=>v.ThreePhaseEdge(c),.06f,CastMode.Stand);
        t["catalog:Ethereal:2:Fold Time"]=((v,c)=>v.ThreeFoldTime(c),0,CastMode.Stand);
        t["catalog:Ethereal:2:Phase Shift"]=((v,c)=>v.ThreePhaseShift(c),0,CastMode.Stand);
        t["book:Zahir"]=((v,c)=>v.ThreeSafeDeposit(c),0,CastMode.Stand);
        t["book:Qamar"]=((v,c)=>v.ThreeSeizedGoods(c),0,CastMode.Stand);
        t["book:Miraj"]=((v,c)=>v.ThreeEscrow(c),0,CastMode.Stand);
        t["book:Isra"]=((v,c)=>v.ThreeParcel(c),0,CastMode.Stand);
        t["book:Rafiq"]=((v,c)=>v.ThreeBlackReceipt(c),.08f,CastMode.Stand);
    }

    // ── Phase Edge · the razor in three pieces ───────────────────────────────
    float ThreePhaseEdge(Casting c)
    {
        c.Beats(.36f,.5f,0.86f,1.76f);
        var f=DrillFloor(c,1.76f);int m=c.Marks[0];var s=ThreeStudy!;var cam=HcCam(c);
        var from=HcFoot(c,c.Who.Id)+W(K9Dir(c))*1.6f+SZ*2.3f;var hit=HcChest(c,m)+SZ*.1f;var dir=(hit-from).Normalized();var to=hit+dir*2.3f;
        var up=dir.Cross(cam).Normalized();if(up.Z<0)up=-up;var side=dir.Cross(up).Normalized();float run=from.DistanceTo(to),near=from.DistanceTo(hit);
        // Two torn openings, turned half toward us, with a thick lit lip.
        void Slit(Vector3 at,float open,float shut,float tall)
        {
            var n=(dir+cam*1.1f).Normalized();var across=up.Cross(n).Normalized();
            float Wide(float t)=>.7f*Ease(t,open,open+.14f)*(1-Ease(t,shut-.16f,shut));
            Vector3 Lip(float a,float t)=>at+up*(tall*MathF.Cos(a))+across*(MathF.Sin(a)*Wide(t)*(1+.22f*MathF.Sin(a*7+t*8)));
            ThreeLoft(f,"Opening",18,16,(u,v,t)=>{float a=u*MathF.Tau;return at.Lerp(Lip(a,t),v)-n*(.75f*(1-v)*Wide(t));},ThreeMatter(new("05010f"),new("4b2596"),ThreeRift,1,.35f,new(7,5),new(.5f,-1.2f),.74f,0,.5f),open,shut,0,0);
            ThreeTube(f,"Torn lip",40,7,(u,t)=>Lip(u*MathF.Tau,t),(u,t)=>(.03f+.05f*MathF.Abs(MathF.Sin(u*17)))*Ease(t,open,open+.1f),ThreeMatter(new("5b24c0"),ThreeRift,ThreeRiftPale,1,.6f,new(5,16),new(0,2),.72f),open,shut,0,0);
        }
        Slit(from,.0f,.84f,1.5f);Slit(to,.6f,1.16f,1.5f);
        // Butt, middle and point hang out of step until the moment they arrive.
        const float len=4.3f;
        float Tip(float t)=>t<.5f?2.5f*Ease(t,.08f,.4f)+.05f*MathF.Sin(t*30):Mathf.Lerp(2.5f,near,Math.Clamp((t-.5f)/.22f,0,1))+(t>.72f?(t-.72f)*24f:0);
        for(int i=0;i<3;i++){
            float a=i/3f,b=(i+.94f)/3f;int k=i;
            ThreeLoft(f,"Razor piece",8,8,(u,v,t)=>{
                float ang=u*MathF.Tau;float q=Mathf.Lerp(a,b,v)+.06f*MathF.Cos(ang)*(k==0&&v<.1f?0:1);q=Math.Clamp(q,0,1);float d=Tip(t)-len*(1-q);bool hidden=d<=0||d>=run;d=Math.Clamp(d,0,run);
                float loose=1-Ease(t,.6f,.71f)+.8f*Ease(t,.76f,.84f),jump=(k-1)*.42f*loose+.05f*loose*MathF.Sin(t*41+k*2);
                float wide=hidden?0:.6f*ThreeSabre(q);
                return from+dir*d+up*(jump+ThreeSabreBow(q)+wide*MathF.Cos(ang))+side*(.3f*wide*MathF.Sin(ang));
            },ThreeMatter(new("2a1270"),new("a06cff"),Colors.White,.96f,.55f,new(3,9),new(0,-2.4f),.74f),.08f,1.16f,0,0);
            // Its two edges burn, and the point is the brightest thing on it.
            {ThreeTube(f,"Burning edge",14,5,(u,t)=>{
                float q=Math.Clamp(Mathf.Lerp(a,b,u)-.06f,0,1),d=Math.Clamp(Tip(t)-len*(1-q),0,run);float loose=1-Ease(t,.6f,.71f)+.8f*Ease(t,.76f,.84f),jump=(k-1)*.42f*loose+.05f*loose*MathF.Sin(t*41+k*2);
                return from+dir*d+up*(jump+ThreeSabreBow(q)-.6f*ThreeSabre(q));},
                (u,t)=>{float q=Mathf.Lerp(a,b,u),d=Tip(t)-len*(1-q);return d<=0||d>=run?.0005f:.045f+.05f*q;},ThreeMatter(ThreeRiftPale,Colors.White,Colors.White,1,1.1f,new(2,6),new(0,-3),.5f),.08f,1.16f,0,0);}
        }
        // Where it passed, the place itself is cut: a sheet of violet glass stands through the body on the razor's
        // own plane, wide at first, then drawn away after the blade into the second opening.
        float shut=s.Miss?1.1f:1.42f;
        ThreeLoft(f,"Cut plane",20,7,(u,v,t)=>{
            float a=u*MathF.Tau,g=Ease(t,.7f,.8f),away=Ease(t,shut-.26f,shut);float r=1.45f*g*v*(1+.1f*MathF.Sin(a*9)*v);
            var p=hit+dir*(MathF.Cos(a)*r*1.3f)+(side*.62f+up*.78f).Normalized()*(MathF.Sin(a)*r)+up*(.05f*MathF.Sin(v*12-t*18));return p.Lerp(to,away*(1-.35f*(1-(p-hit).Dot(dir)/2f)*(1-away)));
        },ThreeMatter(new("4a1fb0"),ThreeRift,ThreeRiftPale,.26f,.7f,new(7,4),new(.3f,-1.6f),.8f,0,.75f),.7f,shut,0,0);
        HcBurst(c,HcWorld(m),.72f,2.4f,0);
        Slivers(f,hit,dir,1.4f,9,ThreeRiftPale,.73f,.12f);
        if(s.Miss)ThreeShrug(f,c,m,.98f,1.72f);
        return .5f;
    }

    // The razor is a long curved sabre: a slim tang, a full belly past the middle and a needle point.
    static float ThreeSabre(float q)=>MathF.Min(1,.34f+1.1f*q)*MathF.Pow(Math.Clamp((1-q)*2.6f,0,1),.8f)*(q<.04f?q/.04f:1);
    static float ThreeSabreBow(float q)=>1.05f*q*(1-q)*2-.35f;

    // ── Fold Time · the hour cloth ───────────────────────────────────────────
    float ThreeFoldTime(Casting c)
    {
        c.Beats(.6f,.8f,1.2f,2.5f);
        var f=DrillFloor(c,2.5f);var cam=HcCam(c);var (mid,along,order)=ThreeRank(c,c.Marks);
        float half=HcFoot(c,order[0]).DistanceTo(HcFoot(c,order[^1]))*.5f+1.9f,wide=2*half,tuck=1.5f;
        var hang=mid-along*half-cam*1.6f+SZ*3.7f;
        // One long cloth. A pleat is pinched out of its middle and the ends come together by exactly that much.
        Vector3 Cloth(float s,float v,float t)
        {
            float roll=wide*Ease(t,.04f,.56f),q=Math.Min(s*wide,roll);float fold=Ease(t,.56f,.82f);
            float off=q-half;float x,loop=0,sink=0;
            if(MathF.Abs(off)<tuck){float a=(off/tuck)*MathF.PI;x=Mathf.Lerp(off,.42f*MathF.Sin(a),fold);loop=fold*.75f*tuck*(1+MathF.Cos(a))*.5f*1.5f;}
            else x=off-MathF.Sign(off)*tuck*fold;
            float draw=Ease(t,.88f,1.42f);
            float wave=.1f*MathF.Sin(q*2.3f-t*6+v*2);
            float down=1.75f*v+.07f*MathF.Sin(q*5+t*4)*v;
            // Then it is drawn forward over all of them and down into the grass in front.
            var at=hang+along*(half+x)-SZ*(down+sink)+cam*(loop+wave);
            return at+cam*(3.6f*draw)-SZ*(4.6f*draw*draw);
        }
        bool Loop(float s)=>MathF.Abs(s*wide-half)<tuck;
        var skin=ThreeMatter(new("241263"),new("6a52d6"),new("ffdf8a"),1,.2f,new(26,5),Vector2.Zero,.77f,0,.35f,wet:.15f);
        float lo=.5f-tuck/wide,hi=.5f+tuck/wide;
        Vector3 Slice(float s,float v,float t){
            // Cut free, the pleat closes into a loop of cloth and tumbles forward past the party.
            float d=t-.84f;var at=Cloth(s,v,Math.Min(t,.84f));if(d<=0)return at;
            float g=d/.62f;var heart=Cloth(.5f,.5f,.84f);var rel=at-heart;var spin=new Basis(along,5.2f*g);
            return heart+spin*rel*(1-.25f*g)+cam*(1.9f*g)+SZ*(1.3f*g-6.4f*g*g);}
        ThreeLoft(f,"Hour cloth",24,8,(u,v,t)=>Cloth(u*lo,v,t),skin,.04f,1.5f,0,0);
        ThreeLoft(f,"Hour cloth",24,8,(u,v,t)=>Cloth(hi+(1-hi)*u,v,t),ThreeMatter(new("241263"),new("6a52d6"),new("ffdf8a"),1,.2f,new(26,5),Vector2.Zero,.77f,0,.35f,wet:.15f),.04f,1.5f,0,0);
        ThreeLoft(f,"Taken slice",30,8,(u,v,t)=>Slice(lo+(hi-lo)*u,v,t),ThreeMatter(new("5a2a8c"),new("c99aff"),new("fff0c0"),1,.35f,new(10,5),Vector2.Zero,.74f,0,.35f,wet:.15f),.04f,1.6f,0,0);
        for(int e=0;e<2;e++){float v0=e*.985f+.008f;
            ThreeTube(f,"Gold braid",70,6,(u,t)=>{float s=u;return Loop(s)?Slice(s,v0,t):Cloth(s,v0,t);},(u,t)=>t>.84f&&MathF.Abs(MathF.Abs(u*wide-half)-tuck)<.12f?.001f:.06f+.02f*MathF.Abs(MathF.Sin(u*170)),ThreeMatter(new("a8701c"),LionGold,new("fff2c4"),1,.3f,new(3,60),Vector2.Zero,.6f),.04f,1.5f,0,0);}
        // The hours, struck in gold, and the shorter ones between them.
        for(int i=0;i<23;i++){
            float s=(i+.5f)/23;bool hour=i%2==0;var home=Cloth(s,.5f,.84f);var stud=f.Hub("Hour",home);
            Vector3 At(float t)=>(Loop(s)?Slice(s,.5f,t):Cloth(s,.5f,t))+cam*.07f;
            float born=.04f+.52f*MathF.Acos(Math.Clamp(1-2*s,-1,1))/MathF.PI;
            ThreeMove(stud,At,null,t=>Ease(t,born,born+.08f));HcSpan(stud,0,1.6f,0);
            var x=SZ.Cross(cam);
            var mark=On(ThreeSlab(f,"Hour mark",home,x,SZ,hour?[new(0,.5f),new(.13f,.12f),new(.1f,-.42f),new(0,-.52f),new(-.1f,-.42f),new(-.13f,.12f)]:ThreeOval(.2f,.2f,6),.09f,hour?LionGold:new Color("fff2c4"),Surface.Mint,.025f),stud);mark.Natural=true;
        }
        // Its bolt: a rod with turned finials that runs ahead of the cloth, and one that holds the start.
        foreach(float s0 in new[]{0f,1f}){
            var home=Cloth(s0,.5f,.04f);var rod=f.Hub("Cloth rod",home);ThreeMove(rod,t=>Cloth(s0,.5f,t)+cam*.05f,t=>new Basis(SZ,s0*(1-Ease(t,.04f,.56f))*14));HcSpan(rod,0,1.5f,0);
            On(ThreeSpun(f,"Rod",home,SZ,[(0,-1.3f),(.16f,-1.2f),(.2f,-1.08f),(.08f,-.98f),(.12f,-.9f),(.12f,.9f),(.08f,.98f),(.2f,1.08f),(.16f,1.2f),(0,1.3f)],10,ThreeVaultBrass,Surface.Bronze),rod).Natural=true;
        }
        Brief(f.Light("Pinch",hang+along*half+cam*1.7f-SZ*.9f,1.9f,ThreeRiftPale,Surface.Starburst,.9f),.82f,.2f);
        foreach(int m in c.Marks){
            Brief(f.Floor("Drawn past",HcFoot(c,m)+SZ*.06f,2.8f,ThreeRift,Surface.Wave,.7f),1.08f,.5f,.3f);
        }
        return .8f;
    }

    // ── Phase Shift · three prisms ───────────────────────────────────────────
    float ThreePhaseShift(Casting c)
    {
        c.Beats(.66f,.86f,1.2f,2.5f);
        var f=DrillFloor(c,2.5f);var cam=HcCam(c);var x=SZ.Cross(cam);var ahead=W(K9Dir(c));int k=0;
        foreach(int m in c.Marks){
            float d=.06f*k++;var foot=HcFoot(c,m);const float R=1.42f,H=2.55f,Tip=3.35f;
            float Up(float t)=>Ease(t,.06f+d,.6f+d)*(1-Ease(t,1.94f+d,2.32f+d));
            float Turn(float t)=>.52f+2.4f*(1-Ease(t,.06f+d,.74f+d))+1.7f*Ease(t,1.9f+d,2.34f+d);
            float Low(float t)=>-Tip-.2f+(Tip+.24f)*Up(t);
            Vector3 Corner(int i,float t,float r=R){float a=i*MathF.Tau/3+Turn(t)+MathF.Atan2(cam.Y,cam.X);return foot+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*r;}
            // A cut stone, not a frame: three tall faces, three sloping shoulders and a bright girdle where they meet.
            for(int i=0;i<3;i++){
                int a=i,b=(i+1)%3;Color deep=i==0?new("3d22b8"):i==1?new("1f58c8"):new("7a2fd0"),rim=i==1?new("9fe6ff"):new("d3b4ff");
                ThreeLoft(f,"Prism face",8,10,(u,v,t)=>Corner(a,t).Lerp(Corner(b,t),u)+SZ*(Low(t)+H*v),ThreeMatter(deep,rim,Colors.White,.26f,.55f,new(1.4f,3.2f),new(.12f,-.2f),.8f,.55f,.6f),.06f+d,2.34f+d,0,0);
                ThreeLoft(f,"Prism shoulder",8,5,(u,v,t)=>Corner(a,t,Mathf.Lerp(R,.42f,v)).Lerp(Corner(b,t,Mathf.Lerp(R,.42f,v)),u)+SZ*(Low(t)+Mathf.Lerp(H,Tip,v)),ThreeMatter(deep,rim,Colors.White,.46f,.6f,new(1.2f,1.4f),new(-.1f,.16f),.8f,.5f,.4f),.06f+d,2.34f+d,0,0);
                ThreeTube(f,"Prism arris",12,6,(u,t)=>u<.75f?Corner(a,t)+SZ*(Low(t)+H*u/.75f):Corner(a,t,Mathf.Lerp(R,.42f,(u-.75f)*4))+SZ*(Low(t)+Mathf.Lerp(H,Tip,(u-.75f)*4)),(u,t)=>.026f,ThreeMatter(rim,Colors.White,Colors.White,1,.8f,new(2,9),new(0,2),.6f),.06f+d,2.34f+d,0,0);
                ThreeTube(f,"Prism girdle",6,6,(u,t)=>Corner(a,t).Lerp(Corner(b,t),u)+SZ*(Low(t)+H),(u,t)=>.024f,ThreeMatter(rim,Colors.White,Colors.White,1,.8f,new(2,6),new(0,2),.6f),.06f+d,2.34f+d,0,0);
            }
            // Light already caught inside runs round the three walls.
            for(int i=0;i<3;i++){float o=i/3f;var g=f.Light("Caught light",foot,.8f,i==1?ThreeClear:ThreeRiftPale,Surface.Starburst,.8f);HcSpan(g,.7f+d,1.98f+d,.1f);
                g.Animate=(p,l)=>{float t=.7f+d+l,q=((t*.55f+o)%1f)*3;int w=(int)q%3;p.Node.Position=Corner(w,t,R*.96f).Lerp(Corner((w+1)%3,t,R*.96f),q-MathF.Floor(q))+SZ*(Low(t)+1.3f+.7f*MathF.Sin(t*5+o*6));};}
            // A test ray strikes the wall. One part in three goes straight back, the rest is laid on the grass as colour.
            var face=foot+ahead*.8f+SZ*1.7f;var lamp=face+ahead*2.5f+SZ*2.1f;float on=.9f+d,off=1.62f+d;
            var star=f.Hub("Ray source",lamp);ThreeMove(star,_=>lamp,t=>new Basis(cam,t*2),t=>ThreeHeld(t,.62f+d,.86f+d,1.7f+d,1.84f+d));
            On(ThreeSlab(f,"Source star",lamp,x,SZ,Enumerable.Range(0,16).Select(i=>new Vector2(MathF.Cos(i*MathF.Tau/16),MathF.Sin(i*MathF.Tau/16))*(i%4==0?.62f:i%2==0?.34f:.17f)).ToArray(),.16f,ThreePale,Surface.Mint,.03f),star).Natural=true;
            ThreeTube(f,"White ray",10,8,(u,t)=>lamp.Lerp(face,Mathf.Lerp(Ease(t,off-.16f,off),Ease(t,on,on+.15f),u)),(u,t)=>.08f,ThreeMatter(new("bda8ff"),new("efe8ff"),Colors.White,1,.9f,new(2,8),new(0,-4),.5f),on,off,0,0);
            var bounce=lamp-x*.5f+SZ*.3f;
            ThreeTube(f,"Returned ray",10,8,(u,t)=>face.Lerp(bounce,Mathf.Lerp(Ease(t,off-.02f,off+.14f),Ease(t,on+.17f,on+.34f),u)),(u,t)=>.06f,ThreeMatter(new("ffd98a"),ThreePale,Colors.White,1,.9f,new(2,8),new(0,-4),.5f),on+.17f,off+.14f,0,0);
            Color[] band=[new("ff5a4e"),new("ffc24a"),new("6fe08a"),new("55b8ff"),new("a56bff")];
            for(int i=0;i<5;i++){int me=i;
                ThreeLoft(f,"Spectrum",3,8,(u,v,t)=>{float w=Ease(t,on+.16f,on+.44f)*(1-Ease(t,off,off+.26f));float a=(me-2)*.21f+(u-.5f)*.21f;var way=(cam-SZ*cam.Dot(SZ)).Normalized();var out1=new Basis(SZ,a)*way;return foot+out1*(1.05f+2.0f*v*w)+SZ*.09f;},
                    ThreeMatter(band[i],band[i].Lightened(.3f),Colors.White,.85f,.7f,new(2,3),new(0,-.6f),.86f,0,.3f),on+.16f,off+.26f,0,0);}
            Brief(f.Light("Struck pane",face,2.1f,Colors.White,Surface.Starburst,.85f),on+.14f,.24f);
        }
        return .86f;
    }

    // ── Safe Deposit · the strongbox ─────────────────────────────────────────
    float ThreeSafeDeposit(Casting c)
    {
        c.Beats(.8f,1.2f,1.74f,3.14f);
        var f=DrillFloor(c,3.14f);var s=ThreeStudy!;int donor=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam);int weak=s.Pick>=0?s.Pick:donor;
        var flat=(cam-SZ*cam.Dot(SZ)).Normalized();var spot=s.Off?HcFoot(c,c.Who.Id)+flat*2f+x*1.4f:(HcFoot(c,donor)+HcFoot(c,weak))*.5f-flat*2.5f;
        var heart=spot+SZ*1.35f;
        Vector3 Seat(float t)=>heart-SZ*(3.1f*(1-Ease(t,.04f,.4f))+3.1f*Ease(t,s.Off?1.3f:2.74f,s.Off?1.62f:3.08f));
        var box=f.Hub("Strongbox",heart);ThreeMove(box,Seat);
        // Four walls and a back round a lit hollow, banded and riveted.
        void Panel(string n,Vector3 at,Vector3 ax,Vector3 ay,float w,float h,float thick,Color tint,Surface surf,Piece on)=>On(ThreeSlab(f,n,at,ax,ay,ThreeBoxed(w,h),thick,tint,surf,.05f),on).Natural=true;
        Panel("Back",heart-flat*.8f,x,SZ,2.5f,2.5f,.2f,ThreeGulf,Surface.Runestone,box);
        Panel("Wall",heart-x*1.18f,flat,SZ,1.8f,2.5f,.26f,ThreeVaultIron,Surface.Bronze,box);Panel("Wall",heart+x*1.18f,flat,SZ,1.8f,2.5f,.26f,ThreeVaultIron,Surface.Bronze,box);
        Panel("Lid",heart+SZ*1.18f,x,flat,2.62f,1.8f,.26f,ThreeVaultIron,Surface.Bronze,box);Panel("Base",heart-SZ*1.18f,x,flat,2.62f,1.8f,.26f,ThreeVaultIron,Surface.Bronze,box);
        foreach(float e in new[]{-1f,1f})foreach(float g in new[]{-1f,1f}){
            var at=heart+x*(1.2f*e)+SZ*(1.2f*g)+flat*.84f;On(ThreeSlab(f,"Corner",at,x*e,SZ*g,[new(.2f,.2f),new(-.55f,.2f),new(-.3f,-.05f),new(-.05f,-.3f),new(.2f,-.55f)],.2f,ThreeVaultBrass,Surface.Bronze,.05f),box).Natural=true;}
        var glow=On(f.Light("Held light",heart-flat*.4f,2.2f,ThreeRift,Surface.Corona,.7f),box);
        // The door hangs on the left. It carries the slot, a ring of bolts and a five armed wheel.
        var hinge=heart-x*1.08f+flat*.95f;var door=On(f.Hub("Door",hinge),box);
        float shut=s.Off?.9f:.92f,open=s.Off?9:1.62f;
        door.Animate=(p,t)=>{p.Node.Position=hinge-heart;p.Node.Basis=new Basis(SZ,-1.9f*(1-Ease(t,shut-.2f,shut)+Ease(t,open-.1f,open+.1f)-Ease(t,2.36f,2.6f)));};
        var face=hinge+x*1.08f;
        On(ThreeSlab(f,"Door plate",face,x,SZ,[new(-1.05f,-.8f),new(-.8f,-1.05f),new(.8f,-1.05f),new(1.05f,-.8f),new(1.05f,.8f),new(.8f,1.05f),new(-.8f,1.05f),new(-1.05f,.8f)],.24f,new("6a6494"),Surface.Bronze,.07f),door).Natural=true;
        On(ThreeSlab(f,"Slot",face+SZ*.72f+flat*.13f,x,SZ,ThreeBoxed(.95f,.16f),.05f,ThreeRift,Surface.Mint,.02f),door).Natural=true;
        for(int i=0;i<10;i++){float a=i*MathF.Tau/10;On(f.Ovoid("Bolt",face+x*(.9f*MathF.Cos(a))+SZ*(.9f*MathF.Sin(a))+flat*.13f,flat,.17f,.14f,ThreeVaultBrass,Surface.Stud),door).Natural=true;}
        var hubAt=face+flat*.26f-SZ*.12f;var wheel=On(f.Hub("Wheel",hubAt),door);
        wheel.Animate=(p,t)=>{p.Node.Position=hubAt-hinge;p.Node.Basis=new Basis(flat,-7.5f*Ease(t,shut,shut+.36f)+7.5f*Ease(t,open-.3f,open-.06f));};
        var rim=On(f.Add("Wheel rim",Shape.Torus,hubAt,1.05f,1.05f,ThreeVaultBrass,Surface.Bronze,Aim(flat)),wheel);rim.Thickness=.15f;rim.Natural=true;
        for(int i=0;i<5;i++){float a=i*MathF.Tau/5;var o=x*MathF.Cos(a)+SZ*MathF.Sin(a);On(f.Limb("Wheel arm",hubAt,hubAt+o*.72f,.1f,LionGold,Surface.Bronze),wheel).Natural=true;On(f.Ovoid("Wheel grip",hubAt+o*.74f,o,.18f,.24f,ThreePale,Surface.Ivory),wheel).Natural=true;}
        if(s.Off){
            // Nothing to hold: the door leaves its hinges and stands before the trader instead.
            Brief(f.Light("Empty",heart,1.4f,new("6c6a86"),Surface.Corona,.6f),.5f,.4f);
            var guard=HcFoot(c,c.Who.Id)+flat*1.35f+SZ*1.5f;var plate=f.Hub("Own plate",guard);
            ThreeMove(plate,t=>face.Lerp(guard,Ease(t,1.3f,1.6f))+SZ*(1.1f*Crest(Ease(t,1.3f,1.6f)))-SZ*(3.4f*Ease(t,2.68f,3.06f)),null,t=>t<1.3f?.001f:1);
            On(ThreeSlab(f,"Shield plate",guard,x,SZ,[new(-.95f,.95f),new(0,1.15f),new(.95f,.95f),new(.85f,-.4f),new(0,-1.25f),new(-.85f,-.4f)],.24f,new("6a6494"),Surface.Bronze,.08f),plate).Natural=true;
            On(ThreeSpun(f,"Shield boss",guard+flat*.12f,flat,[(.42f,0),(.36f,.12f),(.16f,.22f),(0,.24f)],14,ThreeVaultBrass,Surface.Bronze),plate).Natural=true;
            for(int i=0;i<6;i++){float a=i*MathF.Tau/6;On(f.Ovoid("Shield bolt",guard+x*(.62f*MathF.Cos(a))+SZ*(.62f*MathF.Sin(a))+flat*.14f,flat,.15f,.12f,ThreeVaultBrass,Surface.Stud),plate).Natural=true;}
            return 1.2f;
        }
        // The gift: lifted off the donor, posted, and paid out again with a turn added.
        var home=HcCrown(c,donor)+SZ*1.25f;var slot=heart+flat*.4f+SZ*.2f;var last=HcCrown(c,weak)+SZ*1.25f;
        ThreeEssence(f,c,"atkup",.06f,.94f,t=>{float u=Ease(t,.4f,.76f);return home.Lerp(slot,u)+SZ*(1.1f*Crest(u));},t=>.72f*Ease(t,.06f,.16f)*(1-.35f*Ease(t,.5f,.76f)));
        ThreeEssence(f,c,"atkup",1.6f,3.06f,t=>{float u=Ease(t,1.7f,2.06f);return slot.Lerp(last,u)+SZ*(1.2f*Crest(u));},t=>(.47f+.25f*Ease(t,1.7f,2.0f))*(1-Ease(t,2.94f,3.04f)));
        Brief(f.Floor("Paid out",HcFoot(c,weak)+SZ*.06f,3f,LionGold,Surface.Wave,.8f),2.02f,.5f,.3f);
        if(!s.Miss){
            // The donor was struck while it was in store: one bolt comes out of the wheel and goes back at the striker.
            var struck=HcChest(c,donor);Brief(f.Light("Donor struck",struck,1.9f,ThreeBad,Surface.Starburst,.9f),1.22f,.2f);
            var foe=HcChest(c,s.Foes[0]);var shot=HcLob(heart+flat*1.2f,foe,.8f);var bolt=f.Hub("Counter bolt",heart);
            ThreeMove(bolt,t=>shot(Math.Clamp((t-1.3f)/.26f,0,1))+(t>1.6f?-SZ*(6f*MathF.Pow(t-1.6f,2)*4):Vector3.Zero),t=>{float u=Math.Clamp((t-1.3f)/.26f,0,.96f);return HcTurnTo(SX,shot(u+.04f)-shot(u));},t=>t<1.3f||t>2.1f?.001f:1);
            On(ThreeSpun(f,"Bolt shank",heart,SX,[(0,-1.1f),(.24f,-1f),(.24f,.5f),(.46f,.52f),(0,1.35f)],8,new("c9a6ff"),Surface.Mint),bolt).Natural=true;
            HcWake(f,"Bolt wake",u=>shot(u),1.3f,.26f,7,.34f,ThreePale,ThreeRift);
            HcBurst(c,HcWorld(s.Foes[0]),1.56f,2f,0);ThreeFlinch(c,s.Foes[0],1.56f);
        }
        return 1.2f;
    }

    // ── Seized Goods · the merchant's balance ────────────────────────────────
    float ThreeSeizedGoods(Casting c)
    {
        c.Beats(.8f,1.2f,1.74f,3.12f);
        var f=DrillFloor(c,3.12f);var s=ThreeStudy!;int m=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        var crown=HcCrown(c,m);var stand=HcFoot(c,m)+flat*1.7f-x*2.35f;var pivot=stand+SZ*3.5f;const float arm=1.6f;
        // It stands up out of the ground on a clawed foot and goes back down the same way.
        Vector3 Hang(float t)=>pivot-SZ*(5.2f*(1-Ease(t,.05f,.5f))+5.2f*Ease(t,2.62f,3.04f));
        // Tilt: level, down on the seized side, then the weight wins.
        float Lean(float t)=>s.Off?.1f*MathF.Sin(t*9)*Ease(t,.45f,.6f)*(1-Ease(t,.9f,1.1f))-.55f*Ease(t,1.02f,1.2f)*(1-Ease(t,1.58f,1.62f))+.42f*Ease(t,1.6f,1.68f)*(1-Ease(t,1.9f,2.2f))
            :.34f*Ease(t,.92f,1.1f)-.72f*Ease(t,1.42f,1.6f)+.38f*Ease(t,2.1f,2.4f);
        Vector3 End(float side,float t)=>Hang(t)+(x*MathF.Cos(Lean(t)*1)-SZ*MathF.Sin(Lean(t)))*(arm*side);
        var beam=f.Hub("Balance beam",pivot);ThreeMove(beam,Hang,t=>new Basis(cam,-Lean(t)));
        On(ThreeSlab(f,"Beam",pivot,x,SZ,[new(-1.7f,-.02f),new(-1.55f,-.14f),new(-.5f,.02f),new(0,-.2f),new(.5f,.02f),new(1.55f,-.14f),new(1.7f,-.02f),new(1.55f,.1f),new(.55f,.26f),new(0,.36f),new(-.55f,.26f),new(-1.55f,.1f)],.2f,ThreeVaultBrass,Surface.Bronze,.05f),beam).Natural=true;
        On(ThreeSpun(f,"Pivot jewel",pivot+cam*.1f,cam,[(.3f,0),(.26f,.12f),(.1f,.2f),(0,.21f)],8,ThreeRift,Surface.Mint),beam);
        var post=f.Hub("Stand",stand);ThreeMove(post,t=>stand+Hang(t)-pivot);
        On(ThreeSpun(f,"Post",stand,SZ,[(0,0),(.5f,.02f),(.42f,.16f),(.17f,.3f),(.11f,.6f),(.2f,.74f),(.11f,.9f),(.09f,2.5f),(.17f,2.66f),(.1f,2.82f),(.1f,3.62f),(.2f,3.8f),(.06f,4.05f),(0,4.1f)],12,LionGold,Surface.Mint),post).Natural=true;
        for(int i=0;i<3;i++){float a=i*MathF.Tau/3+.4f;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);On(ThreeSlab(f,"Claw foot",stand+o*.3f,o,SZ,[new(0,.36f),new(.42f,.26f),new(.78f,0),new(.62f,-.02f),new(.34f,.1f),new(0,.1f)],.16f,LionGold,Surface.Mint,.04f),post).Natural=true;}
        foreach(float e in new[]{-1f,1f})On(ThreeSlab(f,"Eye of the scale",stand+SZ*3.1f+cam*.08f,x*e,SZ,[new(0,.28f),new(.34f,0),new(0,-.28f)],.1f,ThreeRift,Surface.Mint,.03f),post);
        Vector3 Pan(float side,float t)=>End(side,t)-SZ*1.35f+x*(.06f*MathF.Sin(t*7+side));
        foreach(float side in new[]{-1f,1f}){
            for(int i=0;i<3;i++){float a=i*MathF.Tau/3+.5f;var rim=new Vector3(MathF.Cos(a),MathF.Sin(a),0)*.62f;ThreeSpan(f,"Pan chain",t=>End(side,t),t=>Pan(side,t)+rim,.06f,LionGold,Surface.Bronze,.05f,3.06f,fade:0).Natural=true;}
            var pan=f.Hub("Pan",pivot);ThreeMove(pan,t=>Pan(side,t));
            On(ThreeSpun(f,"Pan bowl",pivot,SZ,[(0,-.24f),(.4f,-.17f),(.66f,.02f),(.72f,.06f),(.6f,.04f),(.36f,-.08f),(0,-.13f)],22,ThreeVaultBrass,Surface.Bronze),pan).Natural=true;
        }
        // The weight: a faceted iron bell with a lit seal, on the far pan.
        var foot=HcFoot(c,m);var strike=HcChest(c,m)+SZ*.6f;
        Vector3 Mass(float t){
            var on=Pan(1,t)+SZ*.42f;if(!s.Off||t<1.3f)return on;
            float u=Math.Clamp((t-1.3f)/.3f,0,1);if(u<1)return on.Lerp(strike,u*u)+SZ*(.9f*Crest(u));
            float g=t-1.6f;return strike+x*(1.4f*Math.Min(g,.5f))+SZ*(1.2f*g-9f*g*g);}
        var weight=f.Hub("Weight",pivot);ThreeMove(weight,Mass,t=>new Basis(cam,s.Off?-3.5f*Math.Max(0,t-1.6f):0),t=>s.Off&&t>2.3f?.001f:1);
        On(ThreeSpun(f,"Weight iron",pivot,SZ,[(0,-.42f),(.5f,-.42f),(.54f,-.3f),(.34f,.2f),(.2f,.32f),(.26f,.42f),(.14f,.56f),(0,.58f)],8,ThreeVaultIron,Surface.Bronze),weight);
        On(ThreeSlab(f,"Weight seal",pivot+cam*.42f-SZ*.1f,x,SZ,[new(0,.24f),new(.2f,0),new(0,-.24f),new(-.2f,0)],.08f,ThreeRift,Surface.Mint,.02f),weight);
        var own=crown+SZ*1.3f;
        if(s.Off){
            // Empty pan. The trader keeps a guard for itself and the weight itself is sent down.
            HcBurst(c,HcWorld(m),1.6f,2.8f,3);Brief(f.Floor("Weight ring",foot+SZ*.06f,3.6f,ThreeRift,Surface.Wave,.8f),1.62f,.45f,.3f);ThreeFlinch(c,m,1.6f,.1f);
            return 1.2f;
        }
        // The blessing is lifted off the foe, weighed, and burned away in the pan.
        ThreeEssence(f,c,"buff",.1f,1.92f,t=>{float u=Ease(t,.56f,.9f);return own.Lerp(Pan(-1,t)+SZ*.5f,u)+SZ*(.8f*Crest(u))-SZ*(.5f*Ease(t,1.5f,1.9f));},t=>.78f*Ease(t,.1f,.2f)*(1-.25f*Ease(t,.6f,.9f)));
        ThreeTurn(f,"Pan fire",16,12,t=>Pan(-1,t),_=>Basis.Identity,(u,v,t)=>{
            float g=Ease(t,1.42f,1.6f)*(1-Ease(t,1.92f,2.16f));float a=u*MathF.Tau;
            return ((.56f*(1-v)*(.8f+.45f*v)+.08f*MathF.Sin(3*a+t*17+v*8)*(1-v))*g,1.55f*v*g*(1+.22f*MathF.Sin(2*a-t*13)*v));
        },ThreeMatter(new("4d17b0"),ThreeRift,ThreeRiftPale,.9f,.75f,new(5,4),new(.4f,3.4f),.62f),1.42f,2.18f,0,.03f);
        for(int i=0;i<9;i++){float go=1.6f+.04f*i,a=i*2.4f;var at=Pan(-1,1.7f)+SZ*.5f;var ash=ThreeSlab(f,"Burned scrap",at,x,SZ,[new(-.12f,-.06f),new(.05f,-.12f),new(.13f,.05f),new(-.04f,.12f)],.04f,i%2==0?ThreeInk:LionGold,Surface.Bark,.01f);
            Arc(ash,at,foot+x*(MathF.Cos(a)*1.3f-.9f)+flat*(MathF.Sin(a)*.8f)-SZ*.1f,1f+.12f*(i%3));Brief(ash,go,.62f);ash.FadeOut=.02f;ash.SpinDegreesPerSecond=420;}
        // With its goods gone, the owner's mouth is stitched shut by a cord from the emptied pan.
        var lip=HcCrown(c,m)-SZ*.42f+cam*.55f;
        ThreeTube(f,"Silencing cord",18,7,(u,t)=>{float g=Ease(t,1.72f,1.98f);var a=Pan(-1,t);float w=(u-.5f)*2;var cord=lip+x*(.5f*w)+SZ*(.1f*MathF.Cos(u*31));return a.Lerp(cord,g)-SZ*(3.6f*Ease(t,2.7f,3.02f));},(u,t)=>.065f*Ease(t,1.68f,1.76f),ThreeMatter(new("4d17b0"),ThreeHex,ThreeRiftPale,1,.6f,new(3,20),new(0,1),.6f),1.68f,3.04f,0,0);
        return 1.2f;
    }

    // ── Escrow · the glass case ──────────────────────────────────────────────
    float ThreeEscrow(Casting c)
    {
        c.Beats(.8f,1.2f,1.74f,3.14f);
        var f=DrillFloor(c,3.14f);var s=ThreeStudy!;int donor=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();int thin=s.Pick>=0?s.Pick:donor;
        int over=s.Off?c.Who.Id:donor;var seat=HcCrown(c,over)+SZ*1.75f;bool broken=s.Improved&&!s.Off;
        // Six leaves of glass in brass frames open like a flower, take the deposit and close over it.
        var core=seat+SZ*.1f;float part=broken?1.6f:1.62f;
        float Rise(float t)=>-4.6f*(1-Ease(t,.16f,.54f));
        Vector3 Seat(float t)=>seat+SZ*Rise(t)-flat*(1.7f*(1-Ease(t,.16f,.54f)))+SZ*(.06f*MathF.Sin(t*4))-(broken?Vector3.Zero:(SZ*5f-(-flat)*1.6f)*Ease(t,s.Off?1.42f:2.5f,s.Off?1.42f+.4f:2.94f));
        var tray=f.Hub("Escrow tray",seat);ThreeMove(tray,t=>Seat(t)-(broken?SZ*(5.4f*MathF.Pow(Math.Clamp((t-1.68f)/.5f,0,1),2)):Vector3.Zero),t=>new Basis(SZ,.7f*t));if(broken)HcSpan(tray,0,2.2f,0);
        On(ThreeSpun(f,"Tray",seat,SZ,[(0,-.95f),(.18f,-.86f),(.3f,-.72f),(.7f,-.6f),(.78f,-.5f),(.7f,-.42f),(0,-.42f)],6,ThreeVaultBrass,Surface.Bronze),tray).Natural=true;
        On(ThreeSpun(f,"Tray jewel",seat-SZ*.98f,-SZ,[(.16f,0),(.12f,.14f),(0,.22f)],6,ThreeClear,Surface.Mint),tray).Natural=true;
        for(int i=0;i<6;i++){
            float a=i*MathF.Tau/6;var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var side=SZ.Cross(o);var root=seat+o*.7f-SZ*.44f;int me=i;
            var leaf=f.Hub("Glass leaf",root);var pane=new Vector2[]{new(-.4f,0),new(.4f,0),new(.42f,.9f),new(.13f,1.42f),new(-.13f,1.42f),new(-.42f,.9f)};
            ThreeMove(leaf,t=>{
                    float whirl=.7f*t;var spun=new Basis(SZ,whirl);var at=Seat(t)+spun*(root-seat);if(!broken||t<part)return at;
                    float g=t-part;var w=new Basis(SZ,.7f*part)*o;return at+w*(3.4f*g)+SZ*(1.6f*g-8.6f*g*g);},
                t=>{var whirl=new Basis(SZ,.7f*Math.Min(t,part));float lean=1.15f*(1-Ease(t,.86f,1.04f))+(broken?0:1.15f*Ease(t,part-.04f,part+.16f)-1.0f*Ease(t,2.3f,2.5f));
                    var b=whirl*new Basis(side,lean-.24f*(1-lean/1.15f));return broken&&t>part?new Basis(side,(5+me)*(t-part))*b:b;});
            if(broken)HcSpan(leaf,0,2.34f,0);
            var glass=On(ThreeSlab(f,"Leaf glass",root,side,SZ,pane,.05f,new Color("5cc4f0"),Surface.Mint,.02f),leaf);glass.Natural=true;glass.Blend=Blend.Alpha;glass.Alpha=.42f;
            for(int j=0;j<6;j++){var p=pane[j];var q=pane[(j+1)%6];On(f.Limb("Leaf frame",root+side*p.X+SZ*p.Y,root+side*q.X+SZ*q.Y,.085f,ThreeVaultBrass,Surface.Bronze),leaf).Natural=true;}
        }
        Brief(f.Light("Case light",core+SZ*.3f,2f,ThreeClear,Surface.Corona,.45f),.95f,broken?.65f:.7f);
        if(s.Off){
            // An empty case: it is brought down over the trader and stands as its own guard.
            var foot0=HcFoot(c,c.Who.Id)+SZ*.04f;
            ThreeTurn(f,"Own case",6,6,_=>foot0,_=>Basis.Identity,(u,v,t)=>{float g=Ease(t,1.3f,1.62f)*(1-Ease(t,2.7f,3.02f));return (1.5f-.35f*v,3.4f*v*g);},ThreeMatter(new("3d7f93"),ThreeClear,Colors.White,.2f,.35f,new(6,3),new(0,-.4f),.76f,0,.6f),1.3f,3.04f,.04f,.04f);
            return 1.2f;
        }
        var home=HcCrown(c,donor)+SZ*1.0f+x*.05f;var last=HcCrown(c,thin)+SZ*1.2f;var back=HcCrown(c,donor)+SZ*1.0f;
        ThreeEssence(f,c,"critup",.06f,1.64f,t=>{float u=Ease(t,.54f,.86f);return home.Lerp(Seat(t)+SZ*.28f,u)+(cam*.9f+SZ*.3f)*Crest(u);},t=>.72f*Ease(t,.06f,.16f)*(1-.2f*u01(t)));
        static float u01(float t)=>Ease(t,.6f,.84f);
        ThreeEssence(f,c,"critup",1.6f,3.08f,t=>{float u=Ease(t,1.7f,2.08f);return (seat+SZ*.28f).Lerp(last,u)+SZ*(1.3f*Crest(u));},t=>.6f+.12f*Ease(t,1.8f,2.1f)-(.72f*Ease(t,2.98f,3.07f)));
        if(broken){
            // Damage broke the case, so the deposit leaves as two: one paid out, one handed back.
            ThreeEssence(f,c,"critup",1.6f,3.08f,t=>{float u=Ease(t,1.78f,2.12f);return (seat+SZ*.28f).Lerp(back,u)+SZ*(.7f*Crest(u));},t=>.6f+.12f*Ease(t,1.8f,2.1f)-(.72f*Ease(t,2.98f,3.07f)));
            Brief(f.Light("Case struck",core+cam*.5f,3f,Colors.White,Surface.Starburst,.9f),1.58f,.24f);Slivers(f,core,cam,2.2f,14,ThreeClear,1.6f,.15f);
        }
        // Held goods earn a guard: a six sided glass, the shape of the case, stands round the donor.
        var foot=HcFoot(c,donor)+SZ*.04f;float drop=broken?1.6f:2.5f;
        ThreeTurn(f,"Donor guard",6,5,_=>foot,_=>Basis.Identity,(u,v,t)=>{float g=Ease(t,1.06f,1.34f)*(1-Ease(t,drop,drop+.3f));return (1.32f-.2f*v,2.5f*v*g);},ThreeMatter(new("3d7f93"),ThreeClear,Colors.White,.2f,.32f,new(6,3),new(0,-.4f),.78f,0,.6f),1.06f,drop+.32f,.04f,.04f);
        Brief(f.Floor("Released",HcFoot(c,thin)+SZ*.06f,3f,ThreeClear,Surface.Wave,.8f),2.06f,.5f,.3f);
        return 1.2f;
    }

    // ── Parcel · light under wraps ───────────────────────────────────────────
    float ThreeParcel(Casting c)
    {
        c.Beats(.8f,1.2f,1.74f,3.12f);
        var f=DrillFloor(c,3.12f);var s=ThreeStudy!;int donor=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();int fast=s.Pick>=0?s.Pick:donor;
        int giver=s.Off?c.Who.Id:donor;var table=HcCrown(c,giver)+SZ*1.55f;var goal=HcCrown(c,fast)+SZ*1.5f;
        // Four flaps of night coloured star cloth, stiffened with gold, on a square base. They fold in one after another, and later all open together.
        const float half=.62f;
        Vector3 Way(float t){
            var at=table-(SZ*4.6f+flat*1.7f)*(1-Ease(t,.14f,.5f));if(s.Off)return at+(flat*1.5f-SZ*1.75f)*Ease(t,1.3f,1.6f)-SZ*(3.4f*Ease(t,2.68f,3.02f));
            if(t<1.46f)return at+SZ*(.08f*MathF.Sin(t*5));
            // Two bounds: it touches down beside the way there and springs on.
            var step=table.Lerp(goal,.46f);step.Z=HcFoot(c,donor).Z+.62f;step+=flat*.7f;float a=Math.Clamp((t-1.46f)/.26f,0,1),b=Math.Clamp((t-1.72f)/.3f,0,1);
            var p=a<1?table.Lerp(step,a)+SZ*(1.0f*4*a*(1-a)*.6f):step.Lerp(goal,b)+SZ*(1.3f*4*b*(1-b));
            return p-(SZ*5.2f+flat*1.2f)*Ease(t,2.62f,3.04f);}
        float Tumble(float t)=>s.Off?0:-MathF.Tau*Ease(t,1.46f,2.02f);
        Basis Turned(float t)=>new Basis(flat,Tumble(t))*new Basis(SZ,.6f);
        var parcel=f.Hub("Parcel",table);ThreeMove(parcel,Way,Turned);
        On(ThreeSlab(f,"Paper base",table-SZ*half,x,flat,ThreeBoxed(2*half,2*half),.08f,ThreeStarCloth,Surface.Runestone,.02f),parcel).Natural=true;
        for(int i=0;i<4;i++){
            var o=(i%2==0?x:flat)*(i<2?1:-1);var across=SZ.Cross(o);var root=table-SZ*half+o*half;int me=i;float go=.78f+.075f*i;
            var flap=On(f.Hub("Flap",root),parcel);
            float Fold(float t)=>s.Off?Ease(t,go+.5f,go+.7f)*0:Ease(t,go,go+.13f)*(1-Ease(t,2.06f,2.24f));
            flap.Animate=(p,t)=>{p.Node.Position=root-table;p.Node.Basis=new Basis(across,Mathf.Lerp(.98f,0,Fold(t)));};
            On(ThreeSlab(f,"Paper wall",root+SZ*half,across,SZ,ThreeBoxed(2*half,2*half),.06f,i%2==0?ThreeStarCloth:new Color("7350e0"),Surface.Runestone,.02f),flap).Natural=true;
            foreach(float e in new[]{-1f,1f})On(f.Limb("Gold hem",root+across*(half*e),root+across*(half*e)+SZ*(2*half),.085f,LionGold,Surface.Mint),flap).Natural=true;
            var top=On(f.Hub("Paper lid",root+SZ*(2*half)),flap);var edge=root+SZ*(2*half);
            top.Animate=(p,t)=>{p.Node.Position=edge-root;p.Node.Basis=new Basis(across,Mathf.Lerp(.25f,-1.52f,s.Off?0:Ease(t,go+.12f,go+.24f)*(1-Ease(t,2.02f,2.16f))));};
            On(ThreeSlab(f,"Paper point",edge,across,SZ,[new(-half,0),new(half,0),new(0,half*1.05f)],.05f,i%2==0?new Color("8a63f0"):ThreeStarCloth,Surface.Runestone,.015f),top).Natural=true;
            foreach(float e in new[]{-1f,1f})On(f.Limb("Gold hem",edge+across*(half*e),edge+SZ*(half*1.05f),.07f,LionGold,Surface.Mint),top).Natural=true;
        }
        if(s.Off){
            // Nothing to wrap: the open sheet turns up on edge and stands before the trader as a stiff folded guard.
            var guard=table+flat*1.5f-SZ*1.75f;var sheet=f.Hub("Folded guard",guard);
            ThreeMove(sheet,t=>Way(t),t=>new Basis(x,-1.2f*(1-Ease(t,1.34f,1.6f))),t=>t<1.34f?.001f:1);
            On(ThreeSlab(f,"Guard sheet",guard,x,SZ,[new(0,-1.35f),new(1.0f,-.5f),new(1.0f,.95f),new(0,1.25f),new(-1.0f,.95f),new(-1.0f,-.5f)],.12f,ThreeStarCloth,Surface.Runestone,.04f),sheet).Natural=true;
            foreach(float e in new[]{-1f,1f})On(ThreeSlab(f,"Guard fold",guard+flat*.1f,x*e,SZ,[new(.04f,-1.1f),new(.86f,-.4f),new(.5f,.2f),new(.04f,.2f)],.08f,LionGold,Surface.Mint,.03f),sheet).Natural=true;
            On(ThreeSpun(f,"Guard wax",guard+flat*.16f+SZ*.2f,flat,[(.34f,0),(.38f,.06f),(.28f,.12f),(.26f,.08f),(0,.09f)],11,new Color("a3283c"),Surface.Mint),sheet).Natural=true;
            return 1.2f;
        }
        // Cord crosses over the closed parcel and a wax seal is set on it. Both let go when it is opened.
        for(int i=0;i<2;i++){var o=i==0?x:flat;var q=On(f.Hub("Cord loop",table),parcel);q.Animate=(p,t)=>{float away=MathF.Pow(Math.Clamp((t-2.02f)/.5f,0,1),2);p.Node.Position=Turned(t).Inverse()*(flat*(1.7f*Ease(t,2.02f,2.3f))-SZ*(5.4f*away));p.Node.Basis=Basis.Identity.Scaled(Vector3.One*Math.Max(.001f,Ease(t,1.08f+.05f*i,1.2f+.05f*i)*(1+.1f*Ease(t,2.02f,2.1f))));};
            const float g=half+.07f;Vector3[] ring=[-o*g-SZ*g,o*g-SZ*g,o*g+SZ*g,-o*g+SZ*g];HcSpan(q,0,2.5f,0);
            for(int j=0;j<4;j++)On(f.Limb("Cord",table+ring[j],table+ring[(j+1)%4],.13f,LionGold,Surface.Mint),q).Natural=true;}
        var wax=On(ThreeSpun(f,"Wax seal",table+SZ*(half+.09f),SZ,[(.32f,0),(.37f,.06f),(.27f,.13f),(.25f,.09f),(0,.1f)],11,new Color("a3283c"),Surface.Mint),parcel);wax.Natural=true;HcGrow(wax,1.2f,.08f,2.06f,.01f);
        // What it holds shines out of every seam.
        var home=HcCrown(c,donor)+SZ*1.0f;
        ThreeEssence(f,c,"atkup",.06f,1.0f,t=>{float u=Ease(t,.48f,.74f);return home.Lerp(Way(t),u)+(cam*.8f+SZ*.3f)*Crest(u);},t=>.72f*Ease(t,.06f,.16f)*(1-.4f*Ease(t,.5f,.72f)));
        var inner=On(f.Light("Wrapped light",table,1.9f,ThreePale,Surface.Corona,.95f),parcel);inner.Sizes.AddRange([(0,.001f),(.7f,.001f),(.95f,1),(2.1f,1.5f),(2.4f,.001f)]);
        for(int i=0;i<2;i++)Brief(f.Light("Seam light",table,2.3f+.5f*i,i==0?LionGold:ThreePale,Surface.Starburst,.6f),.92f+.12f*i,.4f);
        HcWake(f,"Parcel trail",u=>Way(1.46f+.56f*u),1.46f,.56f,12,.4f,ThreePale,LionGold);
        ThreeEssence(f,c,"atkup",2.06f,3.06f,t=>goal+SZ*(.55f*Ease(t,2.06f,2.3f)),t=>.72f*Ease(t,2.06f,2.24f)*(1-Ease(t,2.96f,3.05f)));
        Brief(f.Floor("Bound",table.Lerp(goal,.46f)*new Vector3(1,1,0)+SZ*(HcFoot(c,donor).Z+.06f)+flat*.7f,2.2f,LionGold,Surface.Wave,.8f),1.72f,.4f,.3f);
        return 1.2f;
    }

    // ── Black Receipt · paper into ink ───────────────────────────────────────
    float ThreeBlackReceipt(Casting c)
    {
        c.Beats(.8f,1.2f,1.74f,3.12f);
        var f=DrillFloor(c,3.12f);var s=ThreeStudy!;int m=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam);var flat=(cam-SZ*cam.Dot(SZ)).Normalized();
        var hit=HcChest(c,m)+SZ*.1f;var hand=HcFoot(c,c.Who.Id)+W(K9Dir(c))*1.5f+SZ*2.4f;var dir=(hit-hand).Normalized();
        // First blow: a stylus of black glass, thrown.
        var fly=HcLob(hand,hit,.9f);var pen=f.Hub("Stylus",hand);
        ThreeMove(pen,t=>t<1.3f?hand+SZ*(.1f*MathF.Sin(t*6)):t<1.6f?fly((t-1.3f)/.3f):hit-dir*.3f+ThreeLoose(t,1.9f,.44f,-dir+x*.4f,3.4f),
            t=>{float u=Math.Clamp((t-1.3f)/.3f,0,.95f);var aim=t<1.3f?dir.Slerp(SZ,.55f*(1-Ease(t,.9f,1.28f))):fly(u+.05f)-fly(u);return HcTurnTo(SX,aim)*new Basis(SX,t*8);},t=>Ease(t,.3f,.66f)*(t>2.36f?.001f:1));
        On(ThreeSpun(f,"Stylus point",hand,SX,[(0,.95f),(.14f,.45f),(.2f,.3f),(.13f,.2f)],7,ThreeVaultBrass,Surface.Bronze),pen).Natural=true;
        On(ThreeSpun(f,"Stylus barrel",hand,SX,[(.13f,.2f),(.16f,-.1f),(.11f,-.8f),(.16f,-1.05f),(0,-1.25f)],7,new Color("35215e"),Surface.Mint),pen);
        On(ThreeSlab(f,"Stylus vane",hand-SX*.95f,SX,SZ,[new(.35f,0),new(-.1f,.34f),new(-.55f,.3f),new(-.3f,0),new(-.55f,-.3f),new(-.1f,-.34f)],.05f,ThreeRift,Surface.Feather,.015f),pen);
        HcWake(f,"Stylus wake",fly,1.3f,.3f,8,.32f,ThreeRiftPale,ThreeRift);
        HcBurst(c,HcWorld(m),1.6f,3.2f,0);
        if(s.Off){return 1.2f;}
        // The foe's gain is written up on a long black strip that comes down out of the air beside it.
        var head=HcCrown(c,m)+SZ*1.75f-x*2.05f+flat*.5f;const float tall=3.3f;float melt=1.94f;
        Vector3 Strip(float u,float v,float t)
        {
            float q=v*tall*Ease(t,.42f,1.18f);float curl=MathF.Max(0,v-.82f)/.18f*(1-Ease(t,1.7f,1.9f));
            var p=head+x*((u-.5f)*1.25f)-SZ*(q-.42f*curl)+flat*(.13f*MathF.Sin(v*6-t*5)+.4f*MathF.Sin(curl*2.4f));
            // Then the paper sags, runs, and all of it pours toward the wound as one black wave.
            float g=Ease(t,1.74f+.1f*v,melt+.16f);if(g<=0)return p;
            float a=u*MathF.Tau;var rope=head.Lerp(hit,Ease(t,1.8f,2.06f)*(1-.55f*v))+SZ*(1.0f*MathF.Sin(MathF.PI*(1-v))*(1-Ease(t,2f,2.14f)))+(x*MathF.Cos(a)+flat*MathF.Sin(a))*(.36f*MathF.Sin(MathF.PI*Math.Clamp(v*.9f+.08f,0,1)));
            return p.Lerp(rope,g);
        }
        ThreeLoft(f,"Black receipt",14,28,Strip,ThreeMatter(ThreeInk,new("3a1c73"),new("d9b8ff"),1,.18f,new(5,40),new(0,.6f),.79f,.8f,0,wet:.4f),.42f,2.16f,0,.03f);
        // Entries strike themselves onto it: short raised gold lines, no two the same length, and the total.
        for(int i=0;i<11;i++){
            float v=.07f+.077f*i,w=i==10?.86f:.24f+.17f*((i*3)%5);float born=.42f+.76f*MathF.Acos(Math.Clamp(1-2*v,-1,1))/MathF.PI+.05f;int me=i;
            for(int side=0;side<(i==10?1:2);side++){float u0=side==0?.12f:.72f,u1=side==0?.12f+w*.62f:.72f+.18f;float k0=u0,k1=u1;
                ThreeSpan(f,"Entry",t=>Strip(k0,v,t)+flat*.05f-SZ*(3f*MathF.Pow(Math.Clamp((t-1.76f)/.4f,0,1),2)),t=>Strip(k1,v,t)+flat*.05f-SZ*(3f*MathF.Pow(Math.Clamp((t-1.76f)/.4f,0,1),2)),i==10?.13f:.075f,i==10?LionGold:ThreeRiftPale,Surface.Mint,born,2.16f,fade:.02f).Natural=true;}
        }
        ThreeEssence(f,c,"buff",.08f,1.02f,t=>{float u=Ease(t,.5f,.94f);return (HcCrown(c,m)+SZ*1.2f).Lerp(head-SZ*(tall*.5f*Ease(t,.42f,1.18f)),u)+SZ*(.5f*Crest(u));},t=>.78f*Ease(t,.08f,.18f)*(1-.55f*Ease(t,.66f,1f)));
        // Second blow: the ink goes in and comes out again as a splash that falls and soaks away.
        var foot=HcFoot(c,m)+SZ*.04f;
        ThreeTurn(f,"Ink splash",28,7,_=>foot,_=>Basis.Identity,(u,v,t)=>{float k=Math.Clamp((t-2.08f)/.62f,0,1);float point=.6f+.55f*MathF.Pow(.5f+.5f*MathF.Cos(7*u*MathF.Tau+1),3);
            return (.4f+1.35f*MathF.Pow(k,.6f)+.6f*v*k,Math.Max(.03f,2f*MathF.Sin(MathF.PI*MathF.Pow(k,.7f))*point)*v);},ThreeMatter(ThreeInk,new("4a218f"),ThreeRift,.95f,.25f,new(12,4),new(0,-2),.72f,0,.5f),2.08f,2.7f,0,.06f);
        for(int i=0;i<8;i++){float a=i*2.4f;var dirn=new Vector3(MathF.Cos(a),MathF.Sin(a),0);var blot=f.Ovoid("Ink bead",hit,SZ,.24f+.07f*(i%3),.3f,ThreeInk,Surface.Mint);blot.Natural=true;Arc(blot,hit,foot+dirn*(1.5f+.4f*(i%3))-SZ*.2f,.8f+.2f*(i%3));Brief(blot,2.08f+.01f*i,.46f);blot.FadeOut=.02f;}
        ThreeTurn(f,"Ink pool",26,4,_=>foot,_=>Basis.Identity,(u,v,t)=>(1.7f*v*Ease(t,2.14f,2.4f)*(1-Ease(t,2.7f,3.06f))*(1+.12f*MathF.Sin(5*u*MathF.Tau)),.04f+.02f*MathF.Sin(v*12-t*9)),ThreeMatter(ThreeInk,new("4a218f"),ThreeRift,.95f,.2f,new(5,5),new(.2f,.5f),.76f,0,.6f),2.14f,3.08f,0,0);
        HcBurst(c,HcWorld(m),2.08f,3f,0);ThreeFlinch(c,m,2.08f,.1f);
        if(s.Improved){
            // The improved ink eats through guard before it lands: a plate stands up, is holed, and falls in two.
            var plate=hit+flat*1.15f+x*.1f;foreach(float e in new[]{-1f,1f}){float g=e;var bit=f.Hub("Holed guard",plate);
                ThreeMove(bit,t=>plate-SZ*(2.6f*(1-Ease(t,1.7f,1.94f)))+x*(1.3f*g*Ease(t,2.08f,2.4f))-SZ*(3.4f*MathF.Pow(Math.Clamp((t-2.08f)/.5f,0,1),2)),t=>new Basis(flat,-1.3f*g*Ease(t,2.08f,2.5f)),t=>t<1.7f||t>2.6f?.001f:1);
                On(ThreeSlab(f,"Guard half",plate,x*g,SZ,[new(.0f,.95f),new(.75f,.8f),new(.7f,-.3f),new(0,-1),new(.12f,-.5f),new(.36f,-.24f),new(.3f,.2f),new(.05f,.36f)],.16f,ThreeVaultIron,Surface.Bronze,.05f),bit).Natural=true;}
        }
        return 1.2f;
    }
}
