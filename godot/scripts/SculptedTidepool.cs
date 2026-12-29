using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public OrchardCase? PoolStudy;
    static readonly Color CrabRed=new("eb573b"),CrabInk=new("432438"),ShoreWater=new("54e1cb"),Salt=new("c8f2ff");

    static void CrabScuff(Sculpt f,Vector3 at,float t,Vector3 d)
    {
        Slivers(f,at+SZ*.072f,d,1.623f,9,new Color("dfaa63"),t,.103f);
        var dust=Brief(f.Light("Sand",at+SZ*.181f,1.691f,new Color("dbad76"),Surface.Smoke,.563f),t,.376f);
        dust.Travel=d*.845f+SZ*.379f;dust.Blend=Blend.Alpha;
    }
    float PearlShears(Casting c)
    {
        c.Beats(.553f,.689f,.942f,1.713f);
        var lead=F25SidleSnip(c);var f=DrillFloor(c,1.713f);
        int m=c.Marks[0];var d=W(K9Dir(c));var x=SZ.Cross(d);
        CrabScuff(f,HcFoot(c,c.Who.Id),.012f,-d);
        CrabScuff(f,-d*2.793f,.437f,x);
        DenTrail(f,-d*2.168f+SZ*.552f,-d*1.337f+SZ*1.145f,-x*.367f,ShoreWater,.359f,.148f);
        var hinge=c.Stages[0].Pieces.Single(p=>p.Name=="Rivet");
        hinge.Sizes.AddRange([(0,.011f),(.091f,1.33f),(.503f,1.33f),(.69f,.012f)]);
        var pivot=-d*1.364f+SZ*1.157f;
        HcGrow(f.Limb("Carrier",pivot-d*.865f-SZ*.589f,pivot,.328f,CrabInk,Surface.Bronze),.448f,.101f,1.09f,.199f);
        return lead;
    }
    float PearlShelter(Casting c)
    {
        float lead=F25ShellScreens(c);var f=DrillFloor(c,2.075f);
        for(int i=0;i<c.Marks.Length;i++){
            int m=c.Marks[i];var shell=c.Stages[i];
            var bead=shell.Pieces.Single(p=>p.Name=="Bead");
            // Start the shells in sequence, release all the beads at once.
            bead.StartAt-=i*.04f+.189f;bead.Duration=.331f;bead.Scale=2.376f;
            bead.Sparks=(ShoreWater,19,.513f,.418f);
            var lip=bead.Path[0]+SZ*.634f;
            var pearl=shell.Ovoid("Pool pearl",lip,SZ,.467f,.468f,WhiteEdge,Surface.Mint);
            HcGrow(pearl,bead.StartAt-.085f,.098f,bead.StartAt+.388f,.079f);
            var dest=bead.Path[1];bead.Path.Clear();
            for(int j=0;j<=10;j++){
                float u=j*.1f;
                var p=lip.Lerp(dest,u)+(-SX*1.037f+SZ*1.144f)*Crest(u);
                bead.Path.Add(p);pearl.Path.Add(p);
                bead.PathAt.Add(.322f*u);pearl.PathAt.Add(.085f+.322f*u);
            }
            foreach(var piece in shell.Pieces.Where(p=>p.Name is "Warded" or "Ward ring" or "Ward"))piece.StartAt-=i*.04f;
            var q=HcFoot(c,m)+W(c.Facing.Normalized())*.95f+SZ*.067f;
            Brief(f.Floor("Tide",q,2.946f,ShoreWater,Surface.Wave,.828f),.018f+.039f*i,1.93f,.467f);


        }
        return lead;
    }
    float HeavyPincer(Casting c)
    {
        c.Beats(.554f,.816f,1.172f,2.087f);
        float lead=F25ClawSmash(c);int m=c.Marks[0];var s=PoolStudy!;
        var f=DrillFloor(c,2.087f);var d=W(K9Dir(c));var x=SZ.Cross(d);
        float before=s.Off?.15f:.85f;
        DenTrail(f,HcFoot(c,c.Who.Id),x*1.552f,SZ*.217f,LionGold,.011f,.196f);
        CrabScuff(f,x*1.55f,.187f,-x);
        return lead;
    }
    float BarnacleGuard(Casting c)
    {
        c.Beats(.812f,1.342f,1.797f,2.897f);
        var f=DrillFloor(c,2.897f);var cam=HcCam(c);var x=SZ.Cross(cam);
        foreach(int m in c.Marks){
            var floor=HcFoot(c,m);
            if(m!=c.Who.Id)DenTrail(f,HcFoot(c,c.Who.Id),floor,SZ*.149f,ShoreWater,.073f,.349f,1.272f);
            Brief(f.Floor("Wash",floor+SZ*.081f,3.955f,ShoreWater,Surface.Wave,.806f),.063f,2.573f,.581f);
            for(int i=-1;i<=1;i++){
                int j=i;float t0=.373f+Math.Abs(j)*.146f;
                var cup=floor+x*j*1.199f+cam*(j==0?1.349f:.26f);
                float height=j==0?.524f:.817f;
                var stalk=K9Rise(f,"Barnacle",cup,1.771f,t0,.291f,1.928f,.448f);
                On(f.Limb("Base",cup-SZ*.319f,cup+SZ*.388f,.794f,CrabInk,Surface.Runestone),stalk);
                for(int k=0;k<6;k++){
                    var axis=cam.Rotated(SZ,k*MathF.Tau/6);
                    var a=cup+SZ*.117f+axis*.332f;
                    var valve=On(f.Hub("Cup lip",a),stalk);
                    valve.Hinge=SZ.Cross(axis);
                    valve.Turn.AddRange([(0,-19),(.841f,-19),(1.376f,27),(1.724f,33),(2.05f,-9)]);
                    var b=a+SZ*height;
                    On(f.Limb("Flute",a,b,.361f,k%2==0?new Color("416879"):new Color("596778"),Surface.Runestone),valve);
                    On(f.Ovoid("Rim",b,axis,.317f,.238f,new Color("f1cba0"),Surface.Ivory),valve);
                }
                var start=cup+SZ*(height-.166f);
                On(f.Ovoid("Sea glass",start,SZ,.568f,.539f,ShoreWater,Surface.Mint),stalk);
                DenTrail(f,start,HcChest(c,m),SZ*1.324f+x*j*.368f,ShoreWater,1.294f,.306f,1.461f);
            }
            Brief(f.Light("Shell",HcChest(c,m),2.867f,AquaEdge,Surface.Corona,.863f),1.608f,.396f);
        }
        return .837f;
    }
    float SaltLock(Casting c)
    {
        c.Beats(.826f,1.328f,1.785f,2.913f);
        var f=DrillFloor(c,2.913f);int m=c.Marks[0];var s=PoolStudy!;
        bool held=!s.Resist&&!s.Off;
        var cam=HcCam(c);var x=SZ.Cross(cam);var q=HcChest(c,m);var foot=HcFoot(c,m);
        DenTrail(f,HcChest(c,c.Who.Id),foot,SZ*.872f,MoonIce,.023f,.427f,1.474f);
        Brief(f.Floor("Salt pan",foot+SZ*.076f,4.119f,MoonIce,Surface.Fracture,.911f),.362f,1.969f,.391f);
        foreach(int j in new[]{-1,1}){
            var root=foot+x*j*1.575f;
            var jaw=K9Rise(f,"Salt trap",root,2.73f,.37f,.462f,1.811f,.454f);
            var pivot=root+SZ*.694f;
            On(f.Limb("Ankle",root-SZ*.257f,pivot,.412f,SteelBlue,Surface.Bronze),jaw);
            var hinge=On(f.Hub("Hinge",pivot),jaw);
            hinge.Hinge=cam;hinge.Turn.AddRange([(0,-j*39),(1.318f,-j*39),(1.6f,j*21),(1.811f,j*16),(2.074f,-j*13)]);
            On(f.Ovoid("Joint",pivot,cam,.586f,.513f,WhiteEdge,Surface.Bronze),hinge);
            for(int k=0;k<5;k++){
                var a=pivot+SZ*(.137f+.324f*k);
                var b=a-x*j*(.552f+.084f*k)+SZ*.295f;
                HcGrow(On(f.Limb("Salt",a,b,.394f,Salt,Surface.Mint,kind:Shape.FacetedBlade),hinge),.639f+k*.099f,.181f,2.067f);
            }
            On(f.Limb("Iron",pivot,pivot+SZ*1.718f,.268f,CrabInk,Surface.Runestone),hinge);
        }
        HcBurst(c,HcWorld(m),1.6f,3.885f,14);
        Slivers(f,q,x,2.683f,16,Salt,1.783f);
        if(held){
            // Salt climbs the shins and holds them.
            for(int i=0;i<9;i++){
                var dir=x*MathF.Cos(i*.698f)+cam*MathF.Sin(i*.698f);
                HcGrow(f.Limb("Salt boot",foot+dir*.83f-SZ*.11f,foot+dir*.41f+SZ*(.93f+.17f*(i%3)),.38f,i%3==0?MoonIce:Salt,Surface.Mint,kind:Shape.FacetedBlade),1.628f+.011f*i,.132f,2.819f);
            }
        }else if(s.Awake){
            DenTrail(f,q,HcChest(c,c.Who.Id),SZ*.872f,ShoreWater,1.691f,.308f,1.267f);
            WardShell(f,c,c.Who.Id,AquaEdge,2.014f,2.848f);
        }
        return .91f;
    }

    float HeelSpur(Casting c)
    {
        c.Beats(.816f,1.056f,1.411f,2.477f);
        int m=c.Marks[0];var f=DrillFloor(c,2.477f);var d=W(K9Dir(c));var side=SZ.Cross(d);
        var root=HcFoot(c,m)-d*2.209f+SZ*.384f;
        CrabScuff(f,HcFoot(c,c.Who.Id),.023f,-side);
        CrabScuff(f,root-SZ*.36f,.675f,-d);
        var heel=f.Hub("Heel hook",root);
        heel.Animate=(p,t)=>{
            var close=Ease(t,.91f,1.19f);
            p.Node.Position=root-d*(.564f*Ease(t,1.2f,1.365f));
            Seat(p,t,.538f,.912f,1.354f,1.574f,new Basis(SZ,-.717f+.748f*close-.491f*Ease(t,1.247f,1.566f)));
        };
        Vector3 Curl(float u)=>root+d*(MathF.Sin(2.077f*u)*2.993f)+side*(1.467f*u*u-.561f*u);
        for(int i=0;i<10;i++){
            var a=Curl(i*.1f);var b=Curl(i*.1f+.1f);
            On(f.Limb("Hook",a,b,.401f-.013f*i,i<7?CrabRed:WhiteEdge,Surface.Ivory),heel);
            if(i%2==1)On(f.Ovoid("Stud",b,SZ,.296f,.496f,CrabInk,Surface.Bronze),heel);
        }
        On(f.Limb("Catch",Curl(1),Curl(1)-d*.891f-side*.624f,.356f,WhiteEdge,Surface.Ivory,kind:Shape.Cone),heel);
        Brief(f.Streak("Heel track",Curl(.69f),Curl(1),.872f,ShoreWater,.921f),1.11f,.326f);
        HcBurst(c,HcWorld(m),1.2f,3.067f,8);
        CrabScuff(f,HcFoot(c,m),1.241f,-d);
        return .781f;
    }
    float CarapaceRiposte(Casting c)
    {
        c.Beats(.932f,1.254f,1.765f,2.819f);
        var f=DrillFloor(c,2.819f);int m=c.Marks[0];
        var x=SZ.Cross(HcCam(c));var d=W(K9Dir(c));var q=HcChest(c,m);
        var back=HcChest(c,c.Who.Id)+SZ*.156f;
        DenTrail(f,q,back,SZ*1.465f,MoonRed,.025f,.371f,1.484f);
        FuryReaction(c,c.Who.Id,.396f,.091f);
        Brief(f.Light("Critical",back,3.29f,MoonRed,Surface.Starburst,.972f),.376f,.256f);
        for(int i=-3;i<=3;i++){
            var a=back+x*i*.377f-SZ*(i*i*.038f);
            var v=(SZ+x*i*.343f).Normalized();
            var tube=f.Hub("Socket",a);bool shot=i==0;
            var tip=a+v*1.265f;
            tube.Animate=(p,t)=>{
                float launch=shot?Ease(t,1.246f,1.6f):0;
                p.Node.Position=a.Lerp(q-d*1.219f,launch)+SZ*.76f*Crest(launch);
                Seat(p,t,.422f,.835f,shot?1.63f:1.371f,shot?1.693f:1.837f,HcTurnTo(v,v.Lerp(d,launch)));
            };
            On(f.Limb("Teal casing",a,a+v*.693f,.333f,ShoreWater,Surface.Bronze),tube);
            var pin=On(f.Limb("Pearl pin",a+v*.37f,tip,.243f,WhiteEdge,Surface.Ivory,kind:Shape.Cone),tube);
            pin.Path.AddRange([a+v*.04f,a+v*.04f,a+v*.447f,a+v*.447f,a+v*.04f]);
            pin.PathAt.AddRange([0,.644f,.949f,shot?1.673f:1.302f,1.775f]);
        }
        HcBurst(c,HcWorld(m),1.6f,3.461f,12);
        Slivers(f,q,x,1.853f,11,WhiteEdge,1.591f,.168f);
        return 1.092f;
    }
    float SplitNut(Casting c)
    {
        c.Beats(.617f,.969f,1.429f,2.528f);
        var f=DrillFloor(c,2.528f);int m=c.Marks[0];bool broken=!PoolStudy!.Off;
        var q=HcChest(c,m);var d=W(K9Dir(c));var side=SZ.Cross(d);
        CrabScuff(f,HcFoot(c,c.Who.Id),.041f,-d);
        CrabScuff(f,-d*2.596f,.477f,side);
        foreach(int j in new[]{-1,1}){
            var a=q-d*1.896f+side*j*.176f;
            var palm=f.Hub("Mandible",a);
            palm.Animate=(p,t)=>{
                float angle=.824f-.516f*Ease(t,.648f,.871f)+.192f*Ease(t,.876f,1.045f)-.491f*Ease(t,1.041f,1.202f)+.769f*Ease(t,1.346f,1.652f);
                Seat(p,t,.326f,.619f,1.453f,1.718f,new Basis(SZ,j*angle));
            };
            On(f.Ovoid("Palm",a+d*.591f+side*j*.309f,d,.974f,1.586f,CrabInk,Surface.Runestone),palm);
            for(int i=0;i<5;i++){
                var at=a+d*(.51f+.288f*i)+side*j*(.313f+.256f*MathF.Sin(i*.807f));
                On(f.Ovoid("Plate",at,SZ,.511f,1.008f-.086f*i,i==2?WhiteEdge:CrabRed,Surface.Ivory),palm);
                On(f.Limb("Tooth",at,at-side*j*.41f,.262f,WhiteEdge,Surface.Ivory,kind:Shape.Cone),palm);
            }
            var edge=a+d*1.617f+side*j*.348f;
            On(f.Limb("Tip",edge,a+d*2.587f,.486f,WhiteEdge,Surface.Ivory,kind:Shape.FacetedBlade),palm);
            Slivers(f,q,side*j,broken?2.967f:1.707f,broken?13:6,CrabRed,1.231f,.196f);
        }
        Brief(f.Light("Crack",q,broken?3.981f:2.658f,LionGold,Surface.Starburst,.961f),1.178f,.274f);
        HcBurst(c,HcWorld(m),1.2f,broken?4.917f:2.897f,broken?17:7);
        return .753f;
    }
}
