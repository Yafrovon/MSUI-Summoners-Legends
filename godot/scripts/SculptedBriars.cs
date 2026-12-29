using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record BriarCase(int[] Allies,int Quick,int Blue,bool Awake,bool Success,bool Armed);
    public BriarCase? BriarStudy;
    static readonly Color Bole=new("593029"),Sapwood=new("ce8643"),Maybud=new("da2346"),
        BriarLeaf=new("509632"),WildLime=new("cfff5e"),Pith=new("ffffcd");

    // Work in the moving grip's frame until the head bites. During the bite
    // the tip stays put while the wrist follows through along the handle.
    static Piece CutHaft(Sculpt f,Func<Vector3> grip,Func<float,Vector3,Vector3> tip,Vector3 face,
        float open,float ready,float drop,float end)
    {
        var tool=f.Hub("Grip",default);
        // The cut wood is drawn into a fresh bud as the runner retreats.
        var bud=Brief(f.Light("Recall",default,2.149f,WildLime,Surface.Accretion,.847f),drop-.061f,end-drop+.312f,.227f);
        bud.Animate=(p,t)=>p.Node.Position=grip();
        bud.Sparks=(Wick,36,1.161f,.543f);
        var cuff=f.Add("Knot",Shape.Torus,default,1.149f,1.149f,Wick,Surface.Mint);
        cuff.Thickness=.139f;
        cuff.Animate=(p,t)=>{
            p.Node.Position=grip();
            Seat(p,t,drop-.088f,drop+.02f,end+.052f,end+.213f,HcTurnTo(SZ,face));
        };
        tool.Animate=(p,t)=>{
            var a=grip();
            var span=tip(t,a)-a;
            var z=span.Normalized();
            var x=z.Cross(face).Normalized();
            if(x.LengthSquared()<.01f)x=z.Cross(SZ).Normalized();
            p.Node.Position=a;
            Seat(p,t,open,ready,drop,end,new Basis(x,z.Cross(x),span));
        };
        return tool;
    }
    float HedgeAxe(Casting c)
    {
        c.Beats(.358f,.551f,.918f,1.738f);
        var f=SutureSocket(c,1,1.738f,out var hand);
        int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var hit=HcChest(c,m)+face*.27f;
        var axe=CutHaft(f,hand,(t,a)=>{
            var lift=a+SZ*2.178f-x*.837f;
            return lift.Lerp(hit,Ease(t,.542f,.773f)*(1-Ease(t,.847f,1.149f)))-SZ*.62f*Ease(t,.811f,.942f);
        },face,.047f,.359f,1.091f,1.409f);
        ShotLight(f,c,axe,default,WildLime,.022f,.637f,1.581f);
        On(f.Limb("Root",SZ*-.193f,SZ*.911f,.219f,Bole,Surface.Bark),axe);
        for(int j=0;j<4;j++)Rim(f,axe,SZ*(.144f+.141f*j),SZ,.241f,.211f,Sapwood);
        for(int i=-3;i<=3;i++){
            var p=SX*(i*.195f);
            var b=p+SZ*(.856f-i*i*.009f-(i==-2?.097f:0));
            On(f.Limb("Beard",p*.27f+SZ*.507f,b,.241f,i==-2?Bole:Sapwood,Surface.Bark),axe);
            On(f.Limb("Hone",b-SZ*.049f,b,.246f,Pith,Surface.Mint),axe);
            var spike=On(f.Limb("Bite",b,b+SZ*.202f+p*.091f,.235f,WildLime,Surface.Mint,kind:Shape.Cone),axe);
            HcGrow(spike,.46f+.029f*(i+3),.097f,.81f,.032f);
            var q=hit+x*i*.149f;
            var barb=Brief(f.Limb("Snapped tooth",q-SZ*.136f,q+SZ*.142f,.18f,WildLime,Surface.Mint,kind:Shape.Cone),.778f,.672f);
            barb.Path.AddRange([q,q,q+x*i*.143f-SZ*.241f,(q+x*.236f*i) with{Z=.094f}]);
            barb.PathAt.AddRange([0,.114f,.238f,.443f]);barb.SpinDegreesPerSecond=276;
        }
        Brief(f.Streak("Chop",hit+SZ*1.892f-x*.62f,hit-SZ*.311f,.587f,WildLime,.877f,Surface.Slipstream),.663f,.269f);
        HcBurst(c,HcWorld(m),.78f,4.183f,8);
        Slivers(f,hit,x,1.568f,7,Sapwood,.811f);
        if(BriarStudy!.Success){
            PlateLoss(f,c,m,.893f,Binding);
        }
        return .551f;
    }

    float LeafOath(Casting c)
    {
        var release=F65BriarWreath(c);
        var f=WakeRoom(c,2.101f);
        var site=K9Open(c.Source+new Vector3(0,0,-1.7f)+c.Facing*.7f,1,new Vector3(0,0,-1));
        var bed=W(site-c.Centre)+SZ*.091f;
        Brief(f.Floor("Root",bed,2.17f,WildLime,Surface.Fracture,.841f),.002f,1.982f,.157f);
        HcWake(f,"Opening",HcLob(HcFrame(c).Hand,bed,.223f),0,.181f,8,1.431f,WildLime,BriarLeaf);
        var crown=bed+SZ*2.658f;
        var face=HcCam(c);
        var bloom=f.Hub("Garland",crown);
        bloom.Hinge=face;bloom.Turn.AddRange([(0,0),(.667f,0),(1.73f,143)]);
        bloom.Sizes.AddRange([(0,.001f),(.308f,.001f),(.516f,.67f),(.704f,1.158f),(.889f,1),(1.503f,1),(1.594f,.73f)]);
        bloom.Path.AddRange([crown,crown,bed-SZ*1.349f]);
        bloom.PathAt.AddRange([0,1.519f,1.856f]);
        for(int j=0;j<10;j++){
            var d=SZ.Rotated(face,.6283f*j);
            On(f.Ovoid("Leaf",crown+d*.928f,d,.399f,.848f,j%2==0?WildLime:Wick,Surface.Mint),bloom);
            On(f.Ovoid("Fruit",crown+d*.602f+face*.13f,d,.278f,.281f,Maybud,Surface.Mint),bloom);
        }
        foreach(int m in c.Marks){
            var shoot=HcLob(crown,HcChest(c,m)+W(c.Facing)*.35f,1.281f);
            HcWake(f,"Sap",shoot,.694f,.356f,10,.671f,Wick,WildLime);
        }
        return release;
    }

    float BriarFist(Casting c)
    {
        c.Beats(.484f,.706f,1.142f,2.113f);
        var f=SutureSocket(c,1,2.113f,out var hand);
        int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var hit=HcChest(c,m)+face*.441f-SZ*.273f;
        var glove=f.Hub("Canes",default);
        glove.Animate=(p,t)=>{
            float thrust=Ease(t,.717f,.976f)*(1-Ease(t,1.021f,1.167f));
            p.Node.Position=(hand()+SZ*.249f).Lerp(hit,thrust);
            Seat(p,t,.071f,.484f,1.017f,1.172f,new Basis(face,-.893f*thrust).Scaled(Vector3.One*.692f));
        };
        RunningLine(f,(t,u)=>hand().Lerp(glove.Node.Position,u),5,.428f,BriarLeaf,.225f,1.129f);
        ShotLight(f,c,glove,default,Glowglass,.003f,1.121f,1.942f);
        for(int j=0;j<6;j++){
            var at=SZ*(.529f-j*.187f);
            var ring=Rim(f,glove,at,SZ,1.578f-.079f*Math.Abs(2-j),.263f,j%2==0?BriarLeaf:Sapwood);
            HcGrow(ring,.119f+j*.067f,.193f,1.125f);
            var d=SX.Rotated(SZ,j*1.0472f);var foot=HcFoot(c,m)+SZ*.078f;
            var loop=f.Hub("Pin",hit);
            loop.StartAt=.979f+.021f*j;
            var q=foot+d*.89f;
            loop.Path.AddRange([hit,hit+d*1.286f,q,q,q-SZ*1.136f]);
            loop.PathAt.AddRange([0,.121f,.251f,.497f,.838f]);
            On(f.Limb("Canes",hit-SZ*.191f,hit+SZ*.739f,.21f,BriarLeaf,Surface.Bark),loop);
            On(f.Limb("Twist",hit+SZ*.739f,hit+SZ*.879f-d*.661f,.231f,Glowglass,Surface.Mint,kind:Shape.Cone),loop);
        }
        for(int j=-1;j<3;j++){
            var at=x*(j-.5f)*.393f-SZ*.537f+face*.584f;
            HcGrow(On(f.Ovoid("Knuckle",at,SZ,.479f,.872f,Sapwood,Surface.Carving),glove),.28f+.055f*j,.142f,1.116f);
            On(f.Ovoid("Knot",at+face*.238f,face,.261f,.181f,Pith,Surface.Mint),glove);
        }
        HcBurst(c,HcWorld(m),.98f,5.299f,10);
        if(BriarStudy!.Success){
            var top=HcCrown(c,m)+SZ*1.349f;
            for(int j=0;j<21;j++){
            }
        }
        return .706f;
    }

    // A demonstration arrow breaks on the stand. Thorn Shield uses the
    // same ammunition but returns a real brand to the test attacker.
    static void BriarArrow(Sculpt f,Vector3 from,Vector3 at,Vector3 x,float fire,float hit,Color shaft)
    {
        var d=(at-from).Normalized();
        var curve=HcLob(from,at,.446f);
        var dart=HcRide(f,"Reed",curve,fire-.142f,fire,hit-fire,d);
        dart.Sizes.AddRange([(0,.033f),(.125f,1),(hit-fire+.133f,1),(hit-fire+.162f,.009f)]);
        On(f.Limb("Flight",from-d*2.272f,from-d*.236f,.163f,shaft,Surface.Bark),dart);
        On(f.Limb("Point",from-d*.623f,from,.431f,Pith,Surface.Mint,kind:Shape.Cone),dart);
        foreach(int s in new[]{1,-1}){
            On(f.Limb("Fletching",from-d*1.728f,from-d*2.411f+SZ*s*.279f,.234f,Maybud,Surface.Folio),dart);
            var p=at-d*(s==1?.514f:1.557f);
            var half=Brief(f.Limb("Broken shaft",p-d*.537f,p+d*.537f,.169f,shaft,Surface.Bark),hit,.702f);
            Arc(half,p,(p+x*s*1.352f) with{Z=.101f},.793f);
            half.Hinge=SZ;half.SwingDegrees=312*s;
        }
        Brief(f.Light("Splinter",at,2.713f,Pith,Surface.Starburst,.899f),hit-.022f,.276f);
        Slivers(f,at,x,1.372f,7,Sapwood,hit);
    }
    float GreenMail(Casting c)
    {
        c.Beats(.412f,.673f,1.216f,2.118f);
        var f=WakeRoom(c,2.118f);
        var face=HcCam(c);var x=SZ.Cross(face);
        var a=HcFrame(c).Hand;var from=HcChest(c,BriarStudy!.Blue);
        var b=W(K9Open(c.Source+c.Facing*3.262f,1.333f,c.Facing)-c.Centre);
        var p=b+SZ*1.779f;
        var seed=HcRide(f,"Pit",HcLob(a,b,1.113f),0,.074f,.221f);
        HcSpan(On(f.Ovoid("Seed",a,SZ,.464f,.672f,WildLime,Surface.Mint),seed),0,.338f);
        HcWake(f,"Tendril",HcLob(a,b,1.113f),.074f,.221f,9,.883f,WildLime,BriarLeaf);
        SuturePit(f,b,3.042f,.247f,2.062f,WildLime);
        var stand=f.Hub("Mannequin",b);
        stand.Path.AddRange([b-SZ*3.211f,b-SZ*3.211f,b,b,b-SZ*3.211f]);
        stand.PathAt.AddRange([0,.291f,.692f,1.518f,1.927f]);
        On(f.Limb("Stake",b-SZ*.259f,p+SZ*.717f,.296f,Bole,Surface.Bark),stand);
        On(f.Limb("Yoke",p-x*1.275f+SZ*.423f,p+x*1.275f+SZ*.423f,.296f,Sapwood,Surface.Bark),stand);
        for(int j=0;j<7;j++){
            var row=p+SZ*(.583f-.212f*j);
            var mid=row+face*.683f;
            foreach(int s in new[]{1,-1}){
                var end=row+x*s*(.754f+.062f*(6-j));
                On(f.Limb("Rib",mid,end,.308f,j%2==0?BriarLeaf:Bole,Surface.Bark),stand);
                On(f.Limb("Clasp",end,end+x*s*.345f+SZ*.362f,.313f,Maybud,Surface.Mint,kind:Shape.Cone),stand);
                if(j==0)On(f.Ovoid("Mantle",end,SZ,.842f,.574f,Sapwood,Surface.Carving),stand);
            }
        }
        On(f.Ovoid("Knot",p+face*.77f,SZ,.452f,.872f,WildLime,Surface.Mint),stand);
        var stop=p+face*.83f;
        BriarArrow(f,from,stop,x,.673f,1.05f,Sapwood);
        var reply=HcLob(stop,from,.844f);
        HcWake(f,"Rebound",reply,1.092f,.373f,15,1.238f,WildLime,Maybud);
        var thorn=HcRide(f,"Splinter",reply,1.073f,1.092f,.373f,SZ);
        HcSpan(On(f.Limb("Thorn",stop-SZ*1.041f,stop,.383f,WildLime,Surface.Mint,kind:Shape.Cone),thorn),1.073f,1.539f);
        Slivers(f,p,x,1.61f,9,BriarLeaf,1.352f);
        foreach(int m in c.Marks)WardShell(f,c,m,WildLime,1.067f,2.044f);
        return .673f;
    }

    float SapBill(Casting c)
    {
        c.Beats(.348f,.481f,1.127f,2.114f);
        var f=SutureSocket(c,1,2.114f,out var hand);
        var face=HcCam(c);var x=SZ.Cross(face);int m=c.Marks[0];
        var p=HcChest(c,m)+face*.392f;
        var blade=CutHaft(f,hand,(t,a)=>{
            float sweep=-1+2*Ease(t,.577f,.821f)-2*Ease(t,.857f,1.103f);
            var target=p+x*sweep*1.849f+SZ*(.341f-.663f*Ease(t,.774f,.992f));
            return (a+SZ*2.116f-x*1.167f).Lerp(target,Ease(t,.37f,.672f)*(1-Ease(t,1.095f,1.374f)));
        },face,.028f,.355f,1.261f,1.633f);
        On(f.Limb("Ivory",SZ*-.167f,SZ*.835f,.239f,Pith,Surface.Ivory),blade);
        ShotLight(f,c,blade,SZ*.111f,Wick,.027f,.653f,1.274f);
        for(int j=0;j<9;j++){
            Vector3 Hook(int i)=>SZ*(.756f+.29f*MathF.Sin(.282f*i))+SX*(.413f-.787f*MathF.Cos(.282f*i));
            On(f.Limb("Bill",Hook(j),Hook(j+1),.364f-.018f*j,StainedGold,Surface.Bronze),blade);
            On(f.Limb("Edge",Hook(j)-SZ*.048f,Hook(j+1)-SZ*.048f,.178f,Wick,Surface.Mint),blade);
        }
        var bed=HcFoot(c,m);
        Brief(f.Floor("Suckers",bed+SZ*.093f,3.731f,Wick,Surface.Fracture,.723f),.031f,1.668f);
        for(int i=0;i<9;i++){
            var d=x.Rotated(SZ,MathF.Tau*i/9);
            var a=bed+d*1.042f;
            var root=f.Hub("Coppice",a);
            root.Path.AddRange([a-SZ*2.61f,a,a,a-SZ*1.129f]);root.PathAt.AddRange([0,.353f+i*.029f,1.296f,1.783f]);
            var cut=a+SZ*.574f;var top=cut+d*.547f+SZ*(.333f+i%3*.203f);
            On(f.Limb("Stem",a,cut,.139f,Pith,Surface.Ivory),root);
            var branch=On(f.Hub("Sapling",cut),root);
            branch.Hinge=SZ.Cross(d);
            branch.Turn.AddRange([(0,0),(.685f,0),(.755f,24),(.927f,0),(.984f,6),(1.405f,123)]);
            On(f.Limb("Wood",cut,top,.132f,Pith,Surface.Ivory),branch);
            On(f.Limb("Spike",top-d*.153f-SZ*.527f,top+d*.403f,.178f,Wick,Surface.Mint,kind:Shape.Cone),branch);
            var sap=Brief(f.Ovoid("Sap",cut,SZ,.164f,.414f,Wick,Surface.Mint),1.011f+.021f*i,.663f);
            Arc(sap,cut,bed+d*.421f+SZ*.08f,.554f);
        }
        foreach(float t in new[]{.701f,.98f}){
            int s=t<.8f?1:-1;
            Brief(f.Streak("Cross cut",p-x*s*1.782f,p+x*s*1.782f,.633f,Wick,.931f,Surface.Slipstream),t-.063f,.212f);
            HcBurst(c,HcWorld(m),t,3.652f,7);
        }
        FuryReaction(c,m,.701f,.055f);
        Slivers(f,p,-x,1.658f,9,Wick,1.232f);
        return .481f;
    }

    float RosePennon(Casting c)
    {
        c.Beats(.606f,.979f,1.777f,2.814f);
        var f=WakeRoom(c,2.814f);var test=BriarStudy!;
        var face=HcCam(c);var x=SZ.Cross(face);int m=c.Marks[0];
        var bud=HcFrame(c).Hand;var a=bud+SZ*.81f+x*.764f;
        var p=HcChest(c,m)+face*.537f;
        Func<float,Vector3> path=u=>a.Lerp(p,u*(2-u))+SZ*(4.918f*Crest(u));
        HcWake(f,"Fast root",HcBend(bud,a,x*.226f),.017f,.206f,8,1.145f,WildLime,Maybud);
        var pole=HcRide(f,"Staff",path,0,.979f,.621f);
        pole.Hinge=face;pole.Turn.AddRange([(0,-11),(.588f,9),(.94f,4),(1.183f,46),(1.541f,21),(1.671f,-6)]);
        pole.Sizes.AddRange([(0,.004f),(.208f,.166f),(.606f,1),(1.626f,1),(1.773f,.858f),(1.946f,.021f)]);
        On(f.Limb("Shaft",a,a+SZ*3.067f,.194f,Bole,Surface.Bark),pole);
        On(f.Limb("Tip",a+SZ*.709f,a,.401f,Pith,Surface.Mint,kind:Shape.Cone),pole);
        var rose=a+SZ*2.923f;
        for(int j=0;j<8;j++){
            var d=x.Rotated(face,j*.7854f);
            HcGrow(On(f.Ovoid("Rose",rose+d*.31f,d,.402f,.722f,Maybud,Surface.Folio),pole),.167f+.047f*j,.211f,1.764f);
            var q=a+SZ*(.477f+.236f*j);
            On(f.Limb("Thorn",q,q+x*(j%2==0?.377f:-.377f)+SZ*.357f,.173f,WildLime,Surface.Mint,kind:Shape.Cone),pole);
        }
        On(f.Ovoid("Heart",rose+face*.23f,face,.412f,.291f,Wick,Surface.Mint),pole);
        ShotLight(f,c,pole,rose-a,Maybud,.068f,1.776f,1.987f);
        for(int j=0;j<16;j++){
            var top=rose-SZ*(.371f+.047f*j)-x*(.124f+.204f*j);
            float h=1.627f-.098f*j;
            var slice=On(f.Limb("Silk",top,top-SZ*h,.257f,j%5==0?StainedGold:Maybud,Surface.Folio),pole);
            HcGrow(slice,.43f+.029f*j,.142f,1.854f-.012f*j);
            slice.Travel=face*(.368f*MathF.Sin(j*.545f));
            HcGrow(On(f.Ovoid("Hem",top-SZ*h,SZ,.269f,.211f,Wick,Surface.Mint),pole),.54f+.029f*j,.086f,1.854f-.012f*j);
        }
        HcWake(f,"Petals",path,.979f,.621f,14,1.226f,Maybud,WildLime);
        HcBurst(c,HcWorld(m),1.6f,5.278f,11);
        var burn=Brief(f.Light("Spending stem",p+SZ*2.632f,2.67f,Maybud,Surface.Flame,.878f),1.608f,.511f,.258f);
        burn.Travel=-SZ*2.602f;
        burn.Sparks=(Wick,62,2.441f,.667f);
        Slivers(f,p+SZ*2.417f,x,2.484f,15,Maybud,1.606f,.299f);
        foreach(int id in test.Allies){
            var route=HcLob(p+SZ*1.577f,HcChest(c,id),.884f);
            HcWake(f,"Gift",route,1.681f,.378f,13,1.165f,Wick,Maybud);
        }
        return .979f;
    }

    float BarbWard(Casting c)
    {
        c.Beats(.621f,1.072f,1.785f,2.862f);
        var f=WakeRoom(c,2.862f);var test=BriarStudy!;
        int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var p=HcChest(c,m);var a=HcFrame(c).Hand;
        var curve=HcLob(a,p,1.011f);
        var knot=HcRide(f,"Seed",curve,.027f,.294f,.387f);
        ShotLight(f,c,knot,default,WildLime,.014f,.833f,1.744f);
        for(int j=0;j<4;j++)
            HcGrow(On(f.Ovoid("Burr",a,x.Rotated(face,.827f*j),.326f,.998f,BriarLeaf,Surface.Carving),knot),.069f+.028f*j,.122f,.867f);
        HcWake(f,"Shoot",curve,.294f,.387f,10,.773f,WildLime,BriarLeaf);
        var dome=f.Hub("Ward",p);
        dome.Sizes.AddRange([(0,.003f),(.627f,.003f),(.973f,.891f),(1.604f,1.11f),(1.717f,1),(2.209f,1),(2.477f,.197f),(2.557f,.011f)]);
        dome.Path.AddRange([p,p,HcCrown(c,m)+SZ*1.443f]);dome.PathAt.AddRange([0,2.155f,2.531f]);
        for(int i=0;i<12;i++){
            float ang=i*.523599f;
            var d=x.Rotated(SZ,ang);
            Vector3 Bow(int j)=>p+SZ*(.426f*j-1.055f)+d*(1.339f-.145f*(j-2.5f)*(j-2.5f));
            for(int j=0;j<5;j++){
                var rod=On(f.Limb("Cane",Bow(j),Bow(j+1),.126f,j%2==0?BriarLeaf:Sapwood,Surface.Bark),dome);
                HcGrow(rod,.674f+j*.137f+.021f*i,.127f,2.526f);
            }
            HcGrow(On(f.Limb("Barb",Bow(3),Bow(3)+d*.609f+SZ*.327f,.257f,WildLime,Surface.Mint,kind:Shape.Cone),dome),1.291f+.021f*i,.117f,2.36f);
        }
        Brief(f.Floor("Locked",HcFoot(c,m)+SZ*.097f,3.93f,WildLime,Surface.Wave,.821f),1.546f,.622f);
        if(test.Armed){
            var enemy=HcChest(c,test.Blue);
            var edge=p+(enemy-p).Normalized()*1.399f;
            BriarArrow(f,enemy,edge,x,1.744f,1.962f,Sapwood);
            var reply=HcLob(edge,enemy,1.237f);
            HcWake(f,"Retort",reply,2.019f,.324f,17,1.054f,Maybud,WildLime);
        }
        return .364f;
    }

    float RootLash(Casting c)
    {
        c.Beats(.539f,1.051f,1.768f,2.844f);
        var f=WakeRoom(c,2.844f);var face=HcCam(c);var x=SZ.Cross(face);
        var hand=HcFrame(c).Hand;
        int n=0;
        foreach(int m in c.Marks){
            int spin=n++%2==0?1:-1;
            var p=HcFoot(c,m)+SZ*.086f;
            Func<float,Vector3> run=u=>hand.Lerp(p-x*spin*1.945f,u) with{Z=.092f+hand.Z*MathF.Pow(1-u,7)};
            Scored(f,"Runner",Enumerable.Range(0,21).Select(i=>run(i/20f)).ToArray(),.168f,WildLime,.009f,.591f,.434f);
            Brief(f.Floor("Dirt",p,4.373f,Bole,Surface.Fracture,.882f),.523f,1.573f);
            for(int i=0;i<35;i++){
                Vector3 Curl(int j)=>p-x.Rotated(SZ,j*.325f*spin)*(2.081f-.047f*j)*spin;
                float at=.498f+.029f*i;
                var a=Curl(i);var b=Curl(i+1);
                HcGrow(f.Limb("Root",a,b,.277f,i%3==0?WildLime:BriarLeaf,Surface.Carving),at,.081f,1.945f+.011f*i);
                if(i%2==0){
                    var tip=f.Hub("Barb",a);
                    float h=1.123f+.733f*(i%7)/6;
                    var low=a-SZ*(h+.263f);
                    tip.Path.AddRange([low,low,a-SZ*(h-.307f),a-SZ*(h-.254f),a,a,low]);
                    tip.PathAt.AddRange([0,at,at+.064f,1.544f,1.634f,1.747f+.011f*i,2.021f+.011f*i]);
                    On(f.Limb("Spine",a,a+SZ*h+(p-a)*.392f,.342f,i%3==0?Pith:WildLime,Surface.Mint,kind:Shape.Cone),tip);
                }
            }
            HcBurst(c,HcWorld(m,.29f),1.6f,4.001f,7);
            HcWake(f,"Tug",HcBend(p,hand,SZ*.668f),1.857f,.351f,12,.991f,WildLime,Glowglass);
        }
        return 1.051f;
    }

    float BrokenFork(Casting c)
    {
        c.Beats(.458f,.621f,1.377f,2.551f);
        var f=SutureSocket(c,1,2.551f,out var grip);
        var face=HcCam(c);var x=SZ.Cross(face);
        Vector3 Fork(float t)=>grip()+SZ*(.417f+1.058f*(1-Ease(t,.578f,.797f)))+x*.418f;
        RunningLine(f,(t,u)=>grip().Lerp(Fork(t),u*Ease(t,.083f,.391f)*(1-Ease(t,1.538f,1.82f))),6,.346f,Bole,.078f,1.857f);
        var light=Brief(f.Light("Split",default,2.471f,WildLime,Surface.Corona,.879f),.019f,1.771f,.162f);
        light.Animate=(p,t)=>p.Node.Position=Fork(t+.019f);
        int lane=0;
        foreach(int m in c.Marks){
            var chest=HcChest(c,m)+face*.372f;
            int s=lane++==0?-1:1;
            Vector3 Reach(float t,float u){
                float first=Ease(t,.632f,.837f)*(1-Ease(t,.856f,1.008f));
                float last=Ease(t,1.028f,1.2f)*(1-Ease(t,1.251f,1.673f));
                var a=Fork(t);
                var end=(a+x*s*.922f+SZ*1.829f+face*1.284f).Lerp(chest,first+last);
                float sweep=.91f*first-.938f*last;
                return a.Lerp(end,u)+SZ*Crest(u)*sweep+x*s*Crest(u)*.711f;
            }
            float Grow(float t)=>Ease(t,.341f,.617f)*(1-Ease(t,1.408f,1.653f));
            RunningLine(f,(t,u)=>Reach(t,u*Grow(t)),13,.254f,Sapwood,.331f,1.721f);
            for(int j=0;j<6;j++){
                float u=.273f+j*.141f;
                var tip=Brief(f.Limb("Bud",default,SZ*.628f,.285f,j%2==0?WildLime:Pith,Surface.Mint,kind:Shape.Cone),.361f,1.343f);
                tip.Animate=(q,dt)=>{
                    float t=dt+.361f;
                    q.Node.Position=Reach(t,u*Grow(t));
                    Seat(q,dt,.024f,.237f,1.041f,1.282f,new Basis(face,s*(1.341f+.689f*MathF.Sin(t*9))));
                };
            }
            if(BriarStudy!.Armed){
                var guard=f.Ovoid("Ward",chest,SZ,2.558f,3.563f,Glowglass,Surface.Plasma,.394f);
                HcSpan(guard,.001f,.992f,.093f);
                HaloLoop(f,chest,face,2.856f,.089f,Glowglass,.003f,1.034f);
                Slivers(f,chest,x*s,1.684f,9,Glowglass,.944f);
            }
            FuryReaction(c,m,.837f,.061f);
            HcBurst(c,HcWorld(m),.837f,3.163f,7);
            HcBurst(c,HcWorld(m),1.2f,4.971f,9);
            for(int j=0;j<9;j++){
                float at=1.261f+.026f*j;
                var chip=Brief(f.Ovoid("Peel",chest,SZ,.124f,.484f,Sapwood,Surface.Bark),at,.638f);
                chip.Animate=(q,dt)=>{
                    float t=dt+at;
                    q.Node.Position=Reach(t,1-Ease(dt,0,.374f))+(x*s*4.244f-SZ*7.218f)*Math.Max(0,dt-.364f);
                    q.Node.Basis=new Basis(face,t*15);
                };
            }
        }
        return .621f;
    }
    float DewPoint(Casting c)
    {
        c.Beats(.578f,1.039f,1.744f,2.804f);
        var f=WakeRoom(c,2.804f);var face=HcCam(c);var x=SZ.Cross(face);
        int m=c.Marks[0];var p=HcChest(c,m)+face*.389f;
        var q=HcCrown(c,m)+SZ*.627f;
        Brief(f.Streak("Swing",p-x*1.25f+SZ*.613f,p+x*1.594f-SZ*.644f,.451f,Wick,.837f,Surface.Slipstream),.117f,.33f);
        var tip=p-x*1.569f+SZ*1.946f;
        HcWake(f,"Root",HcLob(q,tip,.474f),.309f,.321f,10,1.223f,Binding,Bole);
        var haft=f.Hub("Night thorn",tip);
        haft.Path.AddRange([tip,tip,p,p,tip]);haft.PathAt.AddRange([0,1.309f,1.6f,1.667f,1.972f]);
        haft.Sizes.AddRange([(0,.001f),(.373f,.001f),(.784f,1),(1.648f,1),(1.968f,.016f)]);
        var d=(tip-p).Normalized();
        foreach(int s in new[]{-1,1}){
            var spine=On(f.Limb("Thorn",tip+d*1.878f+x*s*.219f,tip,.618f,s==1?Bole:Maybud,Surface.Carving,kind:Shape.Cone),haft);
            spine.Path.AddRange([spine.Origin,spine.Origin,spine.Origin+x*s*1.41f]);
            spine.PathAt.AddRange([0,1.624f,1.946f]);
        }
        for(int i=0;i<8;i++){
            float at=.455f+i*.097f;
            var a=HcFoot(c,m)+x*(i%2==0?1:-1)*(1.182f+.135f*i);
            var drop=Brief(f.Ovoid("Drop",a,SZ,.374f,.537f,Maybud,Surface.Mint),at,1.41f-at);
            Arc(drop,a,tip,.386f,9);
            HcWake(f,"Red dew",HcLob(a,tip,.386f),at,1.307f-at,7,.552f,Binding,Bole);
        }
        var bead=On(f.Ovoid("Dew",tip,SZ,.921f,1.132f,Maybud,Surface.Mint),haft);
        HcGrow(bead,.707f,.627f,1.673f);
        ShotLight(f,c,haft,default,Binding,.39f,1.662f,1.871f);
        HcBurst(c,HcWorld(m),1.6f,4.716f,8);
        var end=HcChest(c,c.Who.Id);var route=HcLob(p,end,1.719f);
        var fall=HcRide(f,"Return",route,1.615f,1.736f,.487f);
        HcSpan(On(f.Ovoid("Blood",p,SZ,.644f,.864f,Maybud,Surface.Plasma,.825f),fall),1.615f,2.371f);
        var back=(p-end).Normalized();
        HcSpan(On(f.Limb("Tail",p,p+back*1.581f,.651f,Binding,Surface.Mint,kind:Shape.Cone),fall),1.639f,2.306f);
        HcSpan(On(f.Ovoid("Glint",p+face*.311f+SZ*.217f,back,.123f,.361f,Pith,Surface.Mint),fall),1.659f,2.289f);
        ShotLight(f,c,fall,default,Binding,0,.711f,1.643f);
        for(int j=0;j<7;j++){
            float at=1.759f+.029f*j;
            var dot=Brief(f.Ovoid("Splash",p,SZ,.117f+j%2*.091f,.265f,Binding,Surface.Mint),at,2.319f-at);
            Arc(dot,p,end,1.122f+.294f*(j%5));
        }
        Brief(f.Light("Absorb",end,2.867f,Binding,Surface.Accretion,.878f),2.164f,.474f);
        HcWake(f,"Trail",route,1.736f,.487f,18,1.39f,Binding,DeepSea);
        return 1.039f;
    }
}
