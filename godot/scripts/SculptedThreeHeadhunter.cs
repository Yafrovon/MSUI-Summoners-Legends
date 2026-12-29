using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Troll Headhunter. One carried spear with a detachable bone barb. The barb is what the
// rules call a lodged spear, so every signature reads how many of them stand in the foes.
public partial class Valley
{
    static readonly Color ThreeTusk=new("f6e3b4"),ThreeThong=new("c3271f"),ThreeIronwood=new("5e3626"),ThreeHide=new("8f5a34"),
        ThreeCoalPoint=new("ff8d2e"),ThreeRiver=new("52c9ff"),ThreeReed=new("8be36a"),ThreeSunWeave=new("ffc84f"),ThreeDusk=new("a45bff"),ThreeSapRot=new("9bd829");

    static void ThreeCastsHeadhunter(Dictionary<string,(Func<Valley,Casting,float>,float,CastMode)> t)
    {
        t["catalog:Troll Headhunter:1:Barbed Spear"]=((v,c)=>v.ThreeBarbedSpear(c),.08f,CastMode.Close);
        t["catalog:Troll Headhunter:2:Cross Throw"]=((v,c)=>v.ThreeCrossThrow(c),.08f,CastMode.Stand);
        t["catalog:Troll Headhunter:2:Skewer"]=((v,c)=>v.ThreeSkewer(c),.1f,CastMode.Close);
        t["book:Zek"]=((v,c)=>v.ThreeRecallSpears(c),.13f,CastMode.Stand);
        t["book:Kejin"]=((v,c)=>v.ThreeRunningQuarry(c),.12f,CastMode.Stand);
        t["book:Joro"]=((v,c)=>v.ThreeCrackedHaft(c),.13f,CastMode.Stand);
        t["book:Maza"]=((v,c)=>v.ThreeWovenSpears(c),0,CastMode.Stand);
        t["book:Ruljin"]=((v,c)=>v.ThreeFinalBarb(c),.16f,CastMode.Close);
    }

    public void ThreeHuntingSpear(int id)
    {
        ThreeUndress(id,"Geoset_1302");
        var w=ThreeArm(id,"Toggle spear");
        var wood=ThreeFinish("6b3d28");var hide=ThreeFinish("c3271f");var bone=ThreeFinish("f6e3b4",0,.55f);var cord=ThreeFinish("d9a441");
        ThreeTurned(w,"Shaft",-1.2f,1.16f,.058f,.052f,wood);
        ThreeTurned(w,"Butt",-1.36f,-1.14f,.03f,.085f,bone);
        ThreeTurned(w,"Grip",-.2f,.24f,.078f,.078f,hide);
        ThreeTurned(w,"Lash",.86f,1.05f,.084f,.084f,cord);
        ThreeTurned(w,"Socket",1.02f,1.3f,.074f,.112f,bone);
        var barb=new Node3D{Name="Barb"};w.AddChild(barb);
        ThreeTurned(barb,"Foreshaft",1.2f,1.62f,.066f,.074f,wood);
        ThreeTurned(barb,"Shoulder",1.56f,1.76f,.09f,.2f,bone,4,.42f);
        ThreeTurned(barb,"Point",1.76f,2.35f,.2f,.002f,bone,4,.42f);
        foreach(int s in new[]{-1,1}){
            var tooth=ThreeTurned(barb,"Tooth",1.3f,1.72f,.002f,.085f,bone,6);
            tooth.Position+=new Vector3(-.06f,.17f*s,0);tooth.RotationDegrees=new(0,0,-90-28*s);
        }
    }
    // Shows or hides the carried barb and slides a fresh one out of the socket.
    static void ThreeRefit(Node3D held,float t,float gone,float fresh)
    {
        var barb=held.GetNode<Node3D>("Barb");
        float u=t<gone?1:Ease(t,fresh,fresh+.17f);
        barb.Visible=u>.02f;barb.Position=Vector3.Right*(-1.08f*(1-u));barb.Scale=Vector3.One*Math.Max(.05f,u);
    }
    static void ThreeRefitOnExit(Sculpt f,Node3D held)=>f.TreeExiting+=()=>{if(GodotObject.IsInstanceValid(held))ThreeRefit(held,0,1,1);};
    // One lodged barb, tip at the hub, haft along `out`. Ivory teeth, dark foreshaft, red thong tails.
    static Piece ThreeBarbToken(Sculpt f,Vector3 tip,Vector3 outward,float size=1)
    {
        var hub=f.Hub("Lodged barb",tip);var o=outward.Normalized()*size;var side=HcAcross(o).Normalized()*size;if(side.LengthSquared()<.1f)side=SX*size;
        var point=On(f.Limb("Barb point",tip+o*.8f,tip,.33f*size,ThreeTusk,Surface.Ivory,kind:Shape.Cone),hub);point.Segments=6;
        foreach(int s in new[]{-1,1})On(f.Limb("Barb tooth",tip+o*.52f,tip+o*1.02f+side*(.34f*s),.17f*size,ThreeTusk,Surface.Ivory,kind:Shape.Cone),hub);
        On(f.Limb("Foreshaft",tip+o*.6f,tip+o*1.72f,.15f*size,ThreeIronwood,Surface.Bark),hub);
        On(f.Limb("Thong wrap",tip+o*1.36f,tip+o*1.66f,.22f*size,ThreeThong,Surface.Bark),hub);
        foreach(int s in new[]{-1,1})On(f.Limb("Thong tail",tip+o*1.6f,tip+o*1.78f+side*(.3f*s)-SZ*.46f,.08f*size,ThreeThong,Surface.Silk),hub);
        return hub;
    }
    // Where a barb stands in a foe, and which way its haft leans: up, back toward the thrower.
    (Vector3 Tip,Vector3 Out) ThreeWound(Casting c,int m)
        =>(HcChest(c,m)+SZ*.08f+HcCam(c)*.2f,(-W(K9Dir(c))*.75f+SZ*.72f+HcCam(c)*.5f).Normalized());

    // ── Barbed Spear · the detaching barb ────────────────────────────────────
    float ThreeBarbedSpear(Casting c)
    {
        c.Beats(.44f,.61f,.94f,1.86f);
        int m=c.Marks[0];var world=HcWorld(m);var held=weapons[c.Who.Id];
        var f=ThreeGrip(c,1.86f,2.35f,t=>(world,Ease(t,.1f,.42f)*(1-ThreeParting(c,.78f,t,.26f,.52f)),Ease(t,.6f,.78f)*(1-ThreeParting(c,.78f,t,.08f,.32f)),0),
            (w,t)=>ThreeRefit(w,t,.8f,1.44f));
        ThreeRefitOnExit(f,held);
        var (tip,o)=ThreeWound(c,m);
        var lodged=ThreeBarbToken(f,tip,o,1.3f);
        // It toggles: once inside, the haft swings from the line of the thrust to lie across the wound.
        var line=-W(K9Dir(c));
        ThreeMove(lodged,_=>tip,t=>Basis.Identity.Slerp(HcTurnTo(o,line),1-Ease(t,.8f,.97f)),t=>t<.78f?0:1-Ease(t,1.72f,1.85f));
        // The retrieving cord pays out from the socket, draws taut, then its hitch slips.
        var socket=ThreeAlong(c,1.24f);var eye=tip+o*1.5f;
        ThreeStrand(f,"Cord",9,(u,t)=>{
            var a=socket();float free=Ease(t,1.12f,1.4f);
            return a.Lerp(eye.Lerp(a-SZ*.8f,free),u)-SZ*(Crest(u)*(.16f+.5f*free));
        },_=>.075f,i=>i%2==0?ThreeThong:ThreeSunWeave,Surface.Silk,.8f,1.42f);
        SocketLight(f,ThreeAlong(c,2.2f),.2f,.56f,ThreeSunWeave);
        Brief(f.Light("Bite",tip,2.9f,WhiteEdge,Surface.Starburst,.9f),.765f,.22f);
        Slivers(f,tip,line,1.7f,11,ThreeTusk,.785f,.12f);
        Slivers(f,HcFoot(c,m),line,1.4f,7,ThreeHide,.8f,.11f);
        HcBurst(c,world,.78f,3.1f,8);
        if(ThreeStudy!.Miss)ThreeShrug(f,c,m,.98f,1.84f);
        return .78f;
    }

    // ── Cross Throw · four feathered darts ───────────────────────────────────
    float ThreeCrossThrow(Casting c)
    {
        c.Beats(.46f,.72f,1.44f,2.16f);
        var s=ThreeStudy!;var f=DrillFloor(c,2.16f);var d=W(K9Dir(c));var x=SZ.Cross(d).Normalized();
        var off=DrillHand(c,2);
        var shoulder=HcChest(c,c.Who.Id)+SZ*1.05f;
        var foes=c.Marks.OrderBy(m=>HcFoot(c,m).Dot(x)).ToArray();
        for(int volley=0;volley<2;volley++)for(int k=0;k<foes.Length;k++){
            int m=foes[k];float hit=1.05f+.37f*volley,go=hit-.36f;bool stays=volley==1;
            // The dart on the left goes to the right hand foe, so the pair makes an X above the line.
            float hand=(k==0?1:-1)*(volley==0?.62f:-.5f);
            var a=shoulder+x*hand+SZ*(volley==0?.5f:.2f);
            var (tip,o)=ThreeWound(c,m);var b=volley==1?tip:tip+SZ*.24f;
            var course=HcLob(a,b,volley==0?2.05f:1.15f);
            var dart=f.Hub("Dart",a);var way=(course(.06f)-a).Normalized();
            ThreeMove(dart,t=>{
                    // Drawn over the shoulder from the quiver, cocked back, then loosed.
                    if(t<go)return a-way*(.5f*Ease(t,go-.22f,go-.03f))-SZ*(.9f*(1-Ease(t,go-.42f,go-.2f)));
                    return course(Math.Clamp((t-go)/.36f,0,1))+(stays?ThreeLoose(t,1.7f,.42f,o,b.Z+.6f):Vector3.Zero);
                },t=>{
                    float u=Math.Clamp((t-go)/.36f,0,1);
                    var nose=course(Math.Min(1,u+.05f))-course(Math.Max(0,u-.05f));
                    return new Basis(x,stays?-1.5f*Ease(t,1.7f,2.06f):0)*HcTurnTo(way,nose);
                },t=>ThreeHeld(t,go-.42f,go-.24f,stays?2.11f:hit+.02f,stays?2.14f:hit+.07f));
            var tint=volley==0?ThreeCoalPoint:ThreeThong;
            On(f.Limb("Dart cane",a-way*1.75f,a-way*.4f,.115f,ThreeIronwood,Surface.Bark),dart);
            On(f.Limb("Dart leaf",a-way*.62f,a+way*.16f,.3f,ThreeTusk,Surface.Ivory,kind:Shape.Cone),dart).Segments=6;
            var fin=HcAcross(way);
            for(int j=0;j<3;j++){
                var r=(fin*MathF.Cos(j*2.09f)+fin.Cross(way)*MathF.Sin(j*2.09f))*.3f;
                On(f.Limb("Dart feather",a-way*1.28f,a-way*1.92f+r,.17f,tint,Surface.Feather,kind:Shape.FacetedBlade),dart);
            }
            for(int j=0;j<6;j++){
                float u0=j/6f,u1=(j+1)/6f;
                Brief(f.Streak("Dart wake",course(u0),course(u1),.34f,tint,.8f),go+.36f*u0,.24f);
            }
            Slivers(f,b,x*(k==0?1:-1),1.5f,volley==0?10:6,volley==0?ThreeIronwood:ThreeTusk,hit,.12f);
            Brief(f.Light("Dart bite",b,2.3f,WhiteEdge,Surface.Starburst,.85f),hit-.02f,.2f);
            HcBurst(c,HcWorld(m),hit,2.4f,5);
            if(volley==1){ThreeFlinch(c,m,hit,k==0?.07f:.0f);
                if(s.Miss&&k==foes.Length-1||s.Off)ThreeShrug(f,c,m,1.5f,2.14f);
                }
        }
        // The two crossings are lit so that the X reads at triple speed.
        for(int v=0;v<2;v++){
            var mid=shoulder.Lerp(HcChest(c,foes[0]).Lerp(HcChest(c,foes[^1]),.5f),.5f)+SZ*(v==0?2.3f:1.25f);
            Brief(f.Light("Crossing",mid,1.8f,ThreeSunWeave,Surface.Starburst,.85f),.83f+.37f*v,.2f);
        }
        SocketLight(f,off,.12f,.5f,ThreeCoalPoint);
        return .7f;
    }

    // ── Skewer · the turning blade ───────────────────────────────────────────
    float ThreeSkewer(Casting c)
    {
        c.Beats(.5f,.74f,1.28f,2.2f);
        int m=c.Marks[0];var world=HcWorld(m);var s=ThreeStudy!;var held=weapons[c.Who.Id];
        float Roll(float t)=>MathF.PI*1.5f*ThreeParting(c,.98f,t,.05f,.23f);
        var f=ThreeGrip(c,2.2f,2.35f,t=>(world,Ease(t,.12f,.5f)*(1-ThreeParting(c,.98f,t,.36f,.6f)),
            (Ease(t,.76f,.98f)+.07f*ThreeParting(c,.98f,t,.08f,.23f))*(1-ThreeParting(c,.98f,t,.22f,.36f)),Roll(t)),(w,t)=>ThreeRefit(w,t,1.27f,1.76f));
        ThreeRefitOnExit(f,held);
        var d=W(K9Dir(c));var tip=HcChest(c,m)+HcCam(c)*.2f;
        // Two sap grooves wound about the forward shaft. They ride it, and wring forward as the wrist turns.
        var from=ThreeAlong(c,.35f);var to=ThreeAlong(c,1.75f);
        foreach(int side in new[]{0,1})ThreeStrand(f,"Sap groove",16,(u,t)=>{
            var a=from();var b=to();var way=(b-a).Normalized();var r=HcAcross(way);var up=r.Cross(way);
            float slide=.55f*Ease(t,1.03f,1.21f);float at=Math.Min(1.12f,u*(.8f+slide)+slide*.3f);
            float q=u*8.5f+side*MathF.PI+Roll(t)*2;
            return a.Lerp(b,at)+(r*MathF.Cos(q)+up*MathF.Sin(q))*(.15f+.16f*Crest((t-1.0f)/.3f));
        },_=>.1f,i=>i%4==0?WhiteEdge:ThreeSapRot,Surface.Mint,.34f,1.36f,.16f);
        // Wrung out of the wound on the second hit: a corkscrew of torn hide, opening toward the camera.
        var face=HcCam(c);var side0=SZ.Cross(face);
        for(int i=0;i<15;i++){
            float q=i*.62f,r=.24f+.062f*i;
            Vector3 P(float v,float k)=>tip+(side0*MathF.Cos(v)+SZ*MathF.Sin(v))*k-d*(.07f*(v/.62f));
            var curl=HcGrow(f.Limb("Hide curl",P(q,r),P(q+.62f,r+.062f),.21f,i%3==0?ThreeTusk:ThreeHide,Surface.Bark),1.07f+i*.012f,.05f,1.5f+.008f*i,.1f);
            curl.Travel=default;
        }
        Slivers(f,tip,-d,1.5f,8,ThreeTusk,.985f,.12f);
        Slivers(f,tip,side0,2.4f,14,ThreeSapRot,1.22f,.14f);
        Brief(f.Light("Drive",tip,2.5f,WhiteEdge,Surface.Starburst,.9f),.96f,.2f);
        Brief(f.Light("Wrench",tip,3.4f,ThreeSapRot,Surface.Starburst,.9f),1.2f,.27f);
        HcBurst(c,world,.98f,3,8);HcBurst(c,world,1.22f,3.9f,12);
        ThreeFlinch(c,m,1.22f,.11f);
        var (seat,o)=ThreeWound(c,m);
        var left=ThreeBarbToken(f,seat,o,1.3f);
        ThreeMove(left,_=>seat,_=>new Basis(o,2),t=>t<1.27f?0:1-Ease(t,2.06f,2.19f));
        if(s.Miss||s.Off)ThreeShrug(f,c,m,1.4f,2.18f);
        return .98f;
    }

    // ── Recall Spears · the braided lash ─────────────────────────────────────
    float ThreeRecallSpears(Casting c)
    {
        c.Beats(.62f,1.02f,1.86f,2.9f);
        var s=ThreeStudy!;var held=weapons[c.Who.Id];var d=W(K9Dir(c));var x=SZ.Cross(d).Normalized();
        var high=c.Source+Vector3.Up*7+K9Dir(c)*-1.5f;var low=c.Source+K9Dir(c)*7+Vector3.Up*.6f;
        var f=ThreeGrip(c,2.9f,2.35f,t=>(high.Lerp(low,Ease(t,1.38f,1.6f)),Ease(t,.2f,.55f)*(1-Ease(t,2.02f,2.35f)),0,0));
        var tip=ThreeAlong(c,1.3f);
        const float rip=1.16f;
        foreach(int m in s.Hosts){
            var (w,o)=ThreeWound(c,m);var barb=ThreeBarbToken(f,w,o,1.15f);
            // Rip back through the host, over the thrower's head, and lie along the raised spear.
            var back=HcBend(w,HcCrown(c,c.Who.Id)+SZ*1.5f,x*(m==s.Hosts[0]?1.6f:-1.6f)+SZ*1.7f);
            ThreeMove(barb,t=>{float u=Ease(t,rip,1.42f);return t<rip?w+o*(.05f*MathF.Sin(t*60)*Ease(t,.7f,rip)):back(u);},
                t=>HcTurnTo(o,(o.Lerp(-d,Ease(t,rip,rip+.08f))).Normalized()),t=>1-Ease(t,1.4f,1.47f));
            // Its thong comes alight along the ground, lifts and draws taut to the raised spear.
            ThreeStrand(f,"Recall thong",12,(u,t)=>{
                var a=tip();var b=t<rip?w+o*1.6f:back(Ease(t,rip,1.42f));
                return a.Lerp(b,u)-SZ*(Crest(u)*2.1f*(1-Ease(t,.42f,.95f)));
            },_=>.11f,i=>i%3==0?ThreeCoalPoint:ThreeThong,Surface.Silk,.3f,1.45f);
            Slivers(f,w,-d,2.4f,14,ThreeTusk,rip,.14f);
            Brief(f.Light("Ripped",w,3.4f,ThreeCoalPoint,Surface.Starburst,.95f),rip-.02f,.27f);
            HcBurst(c,HcWorld(m),rip,3.6f,10);ThreeFlinch(c,m,rip,.09f);
        }
        // All of them plaited into one lash. It uncoils overhead and lands across the whole row at once.
        var foes=c.Marks.OrderBy(m=>HcFoot(c,m).Dot(x)).ToArray();
        var first=HcChest(c,foes[0])-x*1.5f;var last=HcChest(c,foes[^1])+x*1.7f;
        Vector3 Lash(float u,float t){
            var a=tip();float open=Ease(t,1.3f,1.58f);float gone=Ease(t,1.72f,2.12f);
            // Loose: a rising coil over the thrower. Struck: out to the near foe, then along the row.
            float q=u*9+t*7;var coil=a+SZ*(.5f+1.4f*u)+(x*MathF.Cos(q)+d*MathF.Sin(q))*(.35f+.8f*u);
            var row=u<.45f?a.Lerp(first,u/.45f)+SZ*(Crest(u/.45f)*1.3f):first.Lerp(last,(u-.45f)/.55f)-d*(.3f*Crest((u-.45f)/.55f));
            var p=coil.Lerp(row,open);
            return p.Lerp(a+SZ*(.2f-1.2f*u),gone);
        }
        foreach(int ply in new[]{0,1,2})ThreeStrand(f,"Lash ply",26,(u,t)=>{
            float q=u*46+ply*MathF.Tau/3;
            return Lash(u,t)+(SZ*MathF.Cos(q)+HcCam(c)*MathF.Sin(q))*(.1f+.03f*ply);
        },u=>.2f-.09f*u,i=>ply==0?ThreeCoalPoint:ply==1?ThreeThong:ThreeIronwood,Surface.Silk,1.2f,2.12f,.14f);
        foreach(int m in foes){
            var p=HcChest(c,m)+HcCam(c)*.25f;
            Brief(f.Streak("Lash cut",p-x*1.3f,p+x*1.3f,1.1f,ThreeCoalPoint,.95f,Surface.Edge),1.585f,.3f);
            Slivers(f,p,x,2.1f,11,ThreeCoalPoint,1.6f,.12f);
            HcBurst(c,HcWorld(m),1.6f,4.1f,11);
        }
        Slivers(f,HcFoot(c,foes[0]).Lerp(HcFoot(c,foes[^1]),.5f),x,3.4f,14,ThreeHide,1.62f,.15f);
        SocketLight(f,tip,.1f,.62f,ThreeCoalPoint);
        SocketLight(f,tip,2.02f,2.5f,ThreeCoalPoint);
        return 1.5f;
    }

    // ── Running Quarry · the bounding javelin ────────────────────────────────
    float ThreeRunningQuarry(Casting c)
    {
        c.Beats(.66f,1.0f,1.8f,2.92f);
        var s=ThreeStudy!;var f=DrillFloor(c,2.92f);int m=c.Marks[0];var d=W(K9Dir(c));var x=SZ.Cross(d).Normalized();
        var home=HcFoot(c,c.Who.Id);var goal=HcFoot(c,m);var way=(goal-home).Normalized();var across=SZ.Cross(way);
        var chest=HcChest(c,m)+HcCam(c)*.1f;
        // Three toed prints: pressed out of the turf, each with raised rims, running from the quarry back to the troll.
        for(int i=0;i<9;i++){
            var q=goal.Lerp(home,(i+1.1f)/10.4f)+across*(i%2==0?.34f:-.34f)+SZ*.07f;float at=.1f+i*.055f;
            for(int toe=-1;toe<=1;toe++){
                var v=(-way).Rotated(SZ,.52f*toe);
                HcGrow(f.Limb("Quarry toe",q,q+v*(toe==0?.66f:.5f),.2f,ThreeRiver,Surface.Mint,kind:Shape.Cone),at,.07f,1.02f+(8-i)*.062f,.12f);
            }
            HcGrow(f.Ovoid("Quarry heel",q,way,.24f,.3f,WhiteEdge,Surface.Mint),at,.07f,1.02f+(8-i)*.062f,.12f);
        }
        // The javelin follows that trail in three hops, each lower and faster, and the last takes the quarry.
        float[] land=[1.0f,1.22f,1.42f,1.6f];Vector3[] spot=[home+SZ*2.2f,home.Lerp(goal,.34f)+SZ*.16f,home.Lerp(goal,.68f)+SZ*.16f,chest];
        float[] hop=[1.2f,1.25f,.8f];
        Vector3 Bound(float t){
            for(int i=0;i<3;i++)if(t<land[i+1]){
                float u=Math.Clamp((t-land[i])/(land[i+1]-land[i]),0,1);
                return spot[i].Lerp(spot[i+1],u)+SZ*(Crest(u)*hop[i]);
            }
            return spot[3];
        }
        var spear=f.Hub("Running javelin",spot[0]);var nose=way;
        ThreeMove(spear,t=>t<1?spot[0]-way*(.7f*Ease(t,.62f,.9f)*(1-Ease(t,.94f,1f)))+SZ*(.25f*Ease(t,.3f,.6f)):Bound(t)+ThreeLoose(t,2.28f,.46f,-way,spot[3].Z+.7f),
            t=>new Basis(across,-1.2f*Ease(t,2.28f,2.7f))*HcTurnTo(nose,t<1.02f?(nose+SZ*.25f):(Bound(t+.02f)-Bound(t-.02f)).LengthSquared()>1e-4f?Bound(Math.Min(1.599f,t)+.0f)-Bound(Math.Min(1.599f,t)-.03f):nose),
            t=>ThreeHeld(t,.3f,.6f,2.73f,2.76f));
        On(f.Limb("Javelin ash",spot[0]-nose*2.7f,spot[0]-nose*.55f,.16f,ThreeIronwood,Surface.Bark),spear);
        On(f.Limb("Javelin head",spot[0]-nose*.92f,spot[0]+nose*.12f,.42f,new Color("b9e9ff"),Surface.Ivory,kind:Shape.Cone),spear).Segments=6;
        On(f.Limb("Javelin binding",spot[0]-nose*1.12f,spot[0]-nose*.74f,.24f,ThreeThong,Surface.Bark),spear);
        for(int j=0;j<4;j++){var r=(j%2==0?across:SZ)*(j<2?.42f:-.42f);
            On(f.Limb("Javelin plume",spot[0]-nose*2.1f,spot[0]-nose*3f+r,.24f,ThreeRiver,Surface.Feather,kind:Shape.FacetedBlade),spear);}
        for(int i=0;i<18;i++){float t0=1.0f+i*.6f/18,t1=t0+.6f/18;
            Brief(f.Streak("Running wake",Bound(t0),Bound(t1),.5f,ThreeRiver,.72f),t0,.3f);}
        for(int i=1;i<3;i++){
            Slivers(f,spot[i],-way,1.5f,9,ThreeHide,land[i],.13f);
            Brief(f.Floor("Hop ring",spot[i]-SZ*.08f,2.3f,ThreeRiver,Surface.Wave,.8f),land[i]-.01f,.4f,.3f);
            Quake(c,land[i],.03f,.08f);
        }
        Slivers(f,chest,across,2.7f,15,new Color("b9e9ff"),1.6f,.14f);
        Brief(f.Light("Caught",chest,4,WhiteEdge,Surface.Starburst,.95f),1.58f,.28f);
        HcBurst(c,HcWorld(m),1.6f,4.6f,15);
        // Each returning barb carries twelve of its host's action home.
        int k=0;
        foreach(int host in s.Foes){
            if(!s.Hosts.Contains(host))continue;
            var (w,o)=ThreeWound(c,host);var barb=ThreeBarbToken(f,w,o);float go=1.72f+.12f*k;
            var back=HcBend(w,HcChest(c,c.Who.Id)+SZ*.5f,SZ*1.9f+x*(k==0?.9f:-.9f));
            ThreeMove(barb,t=>back(Ease(t,go,go+.42f)),t=>new Basis(x,-5.6f*Ease(t,go,go+.42f)),t=>1-Ease(t,go+.4f,go+.47f));
            DenTrail(f,w,back(1),SZ*1.9f+x*(k==0?.9f:-.9f),ThreeRiver,go,.42f);
            k++;
        }
        SocketLight(f,DrillHand(c,2),.28f,.72f,ThreeRiver);
        return .96f;
    }

    // ── Cracked Haft · the prying lever ──────────────────────────────────────
    float ThreeCrackedHaft(Casting c)
    {
        c.Beats(.6f,.92f,1.8f,2.86f);
        var s=ThreeStudy!;var f=DrillFloor(c,2.86f);var d=W(K9Dir(c));var cam=HcCam(c);var x=SZ.Cross(cam);
        var plate=new Color("7d8b6b");var stud=new Color("e8c46b");
        foreach(int m in s.Hosts){
            var q=HcChest(c,m)+cam*.72f;var hub=f.Hub("Breastplate",q);float pop=1.04f;
            // The host's guard, given a body: four hide-bound slats on a hinge at one side.
            var hinge=q-x*.78f;
            ThreeMove(hub,t=>{float u=Ease(t,pop,pop+.52f);var swing=new Basis(SZ,-2.1f*Ease(t,.82f,pop+.1f));
                    return hinge+swing*(q-hinge)+cam*(.6f*u)-SZ*(u*u*(q.Z-.25f)+1.5f*Ease(t,1.74f,2.04f));},
                t=>new Basis(SZ,-2.1f*Ease(t,.82f,pop+.1f))*new Basis(x,1.4f*Ease(t,pop+.1f,pop+.5f)),t=>ThreeHeld(t,.16f,.42f,2.03f,2.06f));
            for(int i=0;i<4;i++){
                float z=(i-1.5f)*.4f,w=1.5f-.13f*MathF.Abs(i-1.1f)*2;
                On(f.Add("Slat",Shape.BevelBlock,q+SZ*z,w,.36f,i%2==0?plate:ThreeHide,Surface.Plank,new(0,0,Mathf.RadToDeg(MathF.Atan2(x.Y,x.X)))),hub);
                foreach(int e in new[]{-1,1})On(f.Ovoid("Slat stud",q+SZ*z+x*(e*w*.4f)+cam*.19f,cam,.15f,.13f,stud,Surface.Bronze),hub);
            }
            // The barb's haft goes under the edge, bends to the crack and throws the plate off.
            var root=q+x*.72f-cam*.05f;var rest=(x*.85f+SZ*.9f+cam*.2f).Normalized();
            float Pry(float t)=>1.25f*Ease(t,.7f,1.02f);
            Vector3 Lever(float u,float t){float a=Pry(t)*(1-.35f*u);return root+(rest*MathF.Cos(a)+(cam*.8f-SZ*.5f).Normalized()*MathF.Sin(a))*(1.9f*u);}
            ThreeStrand(f,"Lodged haft",7,Lever,u=>.2f-.04f*u,i=>i==5?ThreeThong:ThreeIronwood,Surface.Bark,.02f,pop);
            HcSpan(f.Limb("Haft barb",root+x*.05f,root-x*.5f,.32f,ThreeTusk,Surface.Ivory,kind:Shape.FacetedBlade),.02f,pop+.02f);
            // Two halves spring apart along the crack, with splinter ends.
            for(int h=0;h<2;h++){
                var a=root+(cam*.8f-SZ*.3f)*(.5f+.7f*h);var half=f.Hub("Snapped half",a);float turn=h==0?-1:1;
                half.StartAt=pop;
                half.Animate=(p,t)=>{float u=Math.Min(1,t/.62f);
                    p.Node.Position=a+x*(turn*1.5f*u)+cam*(.5f*u)+SZ*(Crest(u)*1.1f-u*(a.Z-.12f));
                    p.Node.Basis=new Basis(cam,turn*7*u).Scaled(Vector3.One*Math.Max(.001f,1-Ease(t,.72f,.9f)));};
                On(f.Limb("Half haft",a-SZ*.42f,a+SZ*.42f,.18f,ThreeIronwood,Surface.Bark),half);
                On(f.Limb("Half splinter",a+SZ*.36f*turn,a+SZ*.78f*turn+x*.08f,.15f,ThreeSunWeave,Surface.Bark,kind:Shape.Cone),half);
            }
            Brief(f.Light("Crack",root+cam*.4f,3,ThreeReed,Surface.Starburst,.95f),pop-.02f,.26f);
            Slivers(f,root+cam*.3f,x,2.2f,14,ThreeSunWeave,pop,.11f);
            HcBurst(c,HcWorld(m),pop,2.6f,6);Quake(c,pop,.06f,.1f);
        }
        // The sweep: one long cracked pole swung flat through the row, turning about a wind-bound middle.
        var foes=c.Marks.OrderBy(m=>HcFoot(c,m).Dot(x)).ToArray();
        var left=HcFoot(c,foes[0])-x*2.6f-d*1.3f+SZ*1.35f;var right=HcFoot(c,foes[^1])+x*2.4f-d*.9f+SZ*1.2f;
        var start=HcChest(c,c.Who.Id)+SZ*1.2f;
        bool extra=s.Off;int anchor=s.Foes[0];var over=HcCrown(c,anchor)+SZ*1.7f;var strike=HcChest(c,anchor)+cam*.3f;
        var pole=f.Hub("Cracked pole",start);
        Vector3 Course(float t)=>t<1.42f?start.Lerp(left,Ease(t,.98f,1.42f))+SZ*(1.1f*Crest((t-.98f)/.44f)):left.Lerp(right,Math.Clamp((t-1.42f)/.36f,0,1));
        ThreeMove(pole,t=>{
                if(!extra||t<1.8f)return t<1.78f?Course(t):right.Lerp(right+x*1.2f-SZ*1.1f,Ease(t,1.78f,2.12f))-SZ*(3f*Ease(t,2.12f,2.42f));
                return t<2.04f?right.Lerp(over,Ease(t,1.8f,2.04f)):over.Lerp(strike,Ease(t,2.06f,2.2f))+ThreeLoose(t,2.3f,.46f,cam,strike.Z+2.4f);
            },t=>{
                if(extra&&t>1.8f)return new Basis(cam,1.45f*Ease(t,1.8f,2.04f)-2.5f*Ease(t,2.06f,2.2f));
                return new Basis(SZ,15*Ease(t,.7f,1.78f)+3*(t-1));},
            t=>ThreeHeld(t,.44f,.72f,extra?2.74f:2.4f,extra?2.77f:2.43f));
        var px=x;
        On(f.Limb("Pole near",start,start-px*1.75f,.2f,ThreeIronwood,Surface.Bark),pole);
        On(f.Limb("Pole far",start,start+px*1.75f,.2f,ThreeHide,Surface.Bark),pole);
        foreach(int e in new[]{-1,1}){
            On(f.Limb("Pole splinter",start+px*(e*1.7f),start+px*(e*2.35f)+SZ*.1f,.17f,ThreeSunWeave,Surface.Bark,kind:Shape.Cone),pole);
            On(f.Limb("Pole crack",start+px*(e*1.6f),start+px*(e*2.1f)-SZ*.18f,.12f,ThreeTusk,Surface.Bark,kind:Shape.Cone),pole);
            for(int j=0;j<2;j++)On(f.Limb("Pole binding",start+px*(e*(.3f+.5f*j)),start+px*(e*(.46f+.5f*j)),.28f,j==0?ThreeThong:ThreeReed,Surface.Bark),pole);
        }
        for(int i=0;i<12;i++){float u=i/12f;
            Brief(f.Streak("Sweep",left.Lerp(right,u)-d*.2f,left.Lerp(right,u+.085f)-d*.2f,1.5f,ThreeReed,.7f,Surface.Edge),1.42f+.36f*u,.24f);}
        foreach(int m in foes){
            var p=HcChest(c,m)+cam*.3f;
            Slivers(f,p,x,2.2f,11,ThreeReed,1.6f,.12f);
            Brief(f.Light("Swept",p,2.9f,WhiteEdge,Surface.Starburst,.9f),1.58f,.24f);
            HcBurst(c,HcWorld(m),1.6f,3.9f,10);
        }
        if(extra){
            Slivers(f,strike,x,2.6f,16,ThreeSunWeave,2.2f,.14f);
            Brief(f.Light("Anchor blow",strike,3.9f,WhiteEdge,Surface.Starburst,.95f),2.18f,.28f);
            HcBurst(c,HcWorld(anchor),2.2f,4.4f,14);ThreeFlinch(c,anchor,2.2f,.12f);
        }
        SocketLight(f,DrillHand(c,2),.2f,.8f,ThreeReed);
        return 1.02f;
    }

    // ── Woven Spears · the wicker shield ─────────────────────────────────────
    float ThreeWovenSpears(Casting c)
    {
        c.Beats(.86f,1.2f,1.76f,2.94f);
        var s=ThreeStudy!;var f=DrillFloor(c,2.94f);var cam=HcCam(c);var x=SZ.Cross(cam);
        var knot=HcCrown(c,c.Who.Id)+SZ*1.35f;int back=s.Hosts.Length;
        int k=0;
        foreach(int host in s.Hosts){
            var (w,o)=ThreeWound(c,host);var barb=ThreeBarbToken(f,w,o,1.1f);float go=.3f+.13f*k;
            var home=HcBend(w,knot,SZ*1.7f+x*(k==0?1.1f:-1.1f));
            ThreeMove(barb,t=>home(Ease(t,go,go+.46f)),t=>new Basis(x,-7*Ease(t,go,go+.46f)),t=>1-Ease(t,go+.44f,go+.52f));
            DenTrail(f,w,knot,SZ*1.7f+x*(k==0?1.1f:-1.1f),ThreeSunWeave,go,.46f);
            Slivers(f,knot,x,1.1f,10,ThreeSunWeave,go+.46f,.1f);
            k++;
        }
        SocketLight(f,DrillHand(c,2),.06f,.6f,ThreeSunWeave);
        Brief(f.Light("Split",knot,2.6f,ThreeSunWeave,Surface.Corona,.85f),.74f,.34f);
        foreach(int m in c.Marks){
            var q=HcChest(c,m)+cam*1.02f+SZ*.02f;int rows=4+back;
            DenTrail(f,knot,q+SZ*.7f,SZ*.8f,ThreeSunWeave,.84f,.24f,.8f);
            var shield=f.Hub("Wicker shield",q);
            ThreeMove(shield,t=>q-SZ*(3.4f*MathF.Pow(Ease(t,2.44f,2.86f),1.6f)),t=>new Basis(cam,.05f*MathF.Sin(t*60)*Crest((t-2.4f)/.3f)));
            // Seven stakes bowed like a belly, then weavers that pass before one stake and behind the next.
            Vector3 Skin(float a,float z,float lift)=>q+x*(MathF.Sin(a)*(1.02f-.3f*z*z))+cam*((MathF.Cos(a)-1)*.62f+lift)+SZ*(z*.98f);
            for(int i=0;i<7;i++){
                float a=(i-3)*.36f;
                for(int j=0;j<4;j++){
                    float z0=-1+.5f*j,z1=z0+.5f;
                    HcGrow(On(f.Limb("Stake",Skin(a,z0,0),Skin(a,z1,0),.115f,i%2==0?ThreeIronwood:ThreeHide,Surface.Bark),shield),.98f+.03f*j+.012f*i,.09f,2.87f,.01f);
                }
            }
            for(int r=0;r<rows;r++){
                float z=-.82f+1.64f*r/(rows-1);bool red=r>=4;
                for(int i=0;i<6;i++){
                    float a0=(i-3)*.36f,a1=a0+.36f;float l=(i+r)%2==0?.13f:-.09f;
                    HcGrow(On(f.Limb("Weaver",Skin(a0,z,l),Skin(a1,z,-l),.175f,red?ThreeThong:r%2==0?ThreeSunWeave:ThreeTusk,Surface.Bark),shield),
                        1.2f+.07f*r+.022f*(r%2==0?i:5-i),.06f,2.87f,.01f);
                }
            }
            Vector3 Hoop(float v)=>q+x*(1.0f*MathF.Cos(v))+SZ*(1.08f*MathF.Sin(v))+cam*.02f;
            for(int i=0;i<16;i++)HcGrow(On(f.Limb("Hoop",Hoop(i*MathF.Tau/16),Hoop((i+1)*MathF.Tau/16),.16f,ThreeSunWeave,Surface.Bark),shield),1.56f+.006f*i,.05f,2.87f,.01f);
            Brief(f.Light("Bound",q,3.3f,ThreeSunWeave,Surface.Corona,.6f),1.58f,.36f);
        }
        return 1.0f;
    }

    // ── Final Barb · the stacked thrust ──────────────────────────────────────
    float ThreeFinalBarb(Casting c)
    {
        c.Beats(.7f,.98f,1.4f,2.62f);
        var s=ThreeStudy!;int m=c.Marks[0];var world=HcWorld(m);var held=weapons[c.Who.Id];var d=W(K9Dir(c));var cam=HcCam(c);var x=SZ.Cross(cam);
        // The thrower steps back at battle speed, not at spell speed, so the point is out of the wound before they go.
        float Gone(float t,float from,float to)=>ThreeParting(c,1.2f,t,from,to);
        var f=ThreeGrip(c,2.62f,2.35f,t=>(world,Ease(t,.1f,.4f)*(1-Gone(t,.24f,.5f)),(Ease(t,.99f,1.2f)*1.02f-.16f*Ease(t,.72f,.94f)*(1-Ease(t,.99f,1.1f)))*(1-Gone(t,.1f,.34f)),0));
        int n=0;
        foreach(int host in s.Hosts){
            var (w,o)=ThreeWound(c,host);var seat=ThreeAlong(c,1.52f-.34f*n);var nose=ThreeAlong(c,2.35f);float go=.2f+.12f*n;int me=n;
            var barb=ThreeBarbToken(f,w,o,1.05f);
            // Out of the host, round behind the thrower, and hard onto the shaft with its teeth facing back.
            ThreeMove(barb,t=>{float u=Ease(t,go,go+.42f);var end=seat();return w.Lerp(end,u)+(SZ*1.3f+cam*(me%2==0?1.4f:-.9f))*Crest(u);},
                t=>HcTurnTo(o,o.Lerp((seat()-nose()).Normalized(),Ease(t,go,go+.36f)).Normalized())*new Basis(o,me*1.57f),
                t=>1-Ease(t,2.1f,2.3f));
            Brief(f.Light("Seated",default,1.8f,ThreeDusk,Surface.Starburst,.9f),go+.4f,.22f).Animate=(p,_)=>p.Node.Position=seat();
            DenTrail(f,w,HcChest(c,c.Who.Id),SZ*1.3f,ThreeDusk,go,.4f);
            n++;
        }
        // Each seated barb adds two long dark fins to the driving head, so one, two and three are different spears.
        var root=ThreeAlong(c,1.3f);var point=ThreeAlong(c,2.7f);
        for(int i=0;i<2+2*n;i++){
            float a=i*MathF.Tau/(2+2*n);
            Vector3 Fin(float u,float t){var p=root();var q=point();var way=(q-p).Normalized();var r=HcAcross(way);var up=r.Cross(way);
                float swell=(.22f+.13f*n)*Crest(u*.94f+.06f);return p.Lerp(q,u)+(r*MathF.Cos(a+t*6)+up*MathF.Sin(a+t*6))*swell;}
            ThreeStrand(f,"Dusk fin",7,Fin,u=>.2f*(1.05f-u),j=>j<2?ThreeTusk:ThreeDusk,Surface.Ivory,.72f,1.5f,.16f);
        }
        var hit=HcChest(c,m)+cam*.2f;float power=3.8f+.7f*n;
        // It goes right through: a spray cone stands out of the far side.
        for(int i=0;i<6+4*n;i++){
            float a=i*2.4f;var r=(x*MathF.Cos(a)+SZ*MathF.Sin(a))*(.35f+.12f*(i%4));
            HcGrow(f.Limb("Exit spike",hit+d*.2f,hit+d*(1.3f+.16f*(i%3)+.3f*n)+r,.2f,i%3==0?ThreeTusk:ThreeDusk,Surface.Ivory,kind:Shape.Cone),1.19f+.006f*i,.07f,1.6f+.02f*(i%5),.16f);
        }
        Slivers(f,hit,d,2.2f+.4f*n,10+5*n,ThreeDusk,1.2f,.15f);
        Brief(f.Light("Final bite",hit,power,WhiteEdge,Surface.Starburst,.95f),1.17f,.3f);
        HcBurst(c,world,1.2f,power+.6f,10+4*n);
        bool kill=n>=2;
        if(kill){
            ThreeFell(c,m,1.42f);
            // Cross Throw is ready again: its two darts cross over his own head and lock.
            var q=HcCrown(c,c.Who.Id)+SZ*1.25f;
            foreach(int e in new[]{-1,1}){
                var way=(x*e+SZ*1.05f).Normalized();var hub=f.Hub("Ready dart",q);
                ThreeMove(hub,t=>q-way*(1.6f*(1-Ease(t,1.78f,1.98f)))-(SZ*2.1f+cam*.9f)*Ease(t,2.26f,2.5f),t=>new Basis(cam,-1.0f*e*Ease(t,2.24f,2.42f)),t=>Ease(t,1.72f,1.86f)*(1-.6f*Ease(t,2.3f,2.5f))*(t<2.52f?1:.001f));
                On(f.Limb("Ready cane",q-way*.95f,q+way*.6f,.12f,ThreeIronwood,Surface.Bark),hub);
                On(f.Limb("Ready leaf",q+way*.5f,q+way*1.2f,.3f,ThreeTusk,Surface.Ivory,kind:Shape.Cone),hub).Segments=6;
                foreach(int g in new[]{-1,1})On(f.Limb("Ready feather",q-way*.6f,q-way*1.08f+HcAcross(cam)*(.2f*g),.18f,ThreeDusk,Surface.Feather,kind:Shape.FacetedBlade),hub);
            }
            Brief(f.Light("Ready",q,2.4f,ThreeSunWeave,Surface.Corona,.75f),1.95f,.34f);
        }
        SocketLight(f,ThreeAlong(c,2.1f),.3f,.8f,ThreeDusk);
        return 1.2f;
    }
}
