using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record PitCase(int Ally,bool Active,bool Success,bool Awake,bool Alone);
    public PitCase? PitStudy;
    static readonly Color PitInk=new("292335"),PitEdge=new("ffc661"),PitRed=new("e44537"),
        PitGlass=new("75dee8"),PitDust=new("e6c8a2");

    static Sculpt PitFloor(Casting c,float until)
    {
        var f=c.Stage(0,default);f.Lasts(until);f.Tone=null;
        var basis=f.Frame.Basis;
        f.Rig=(_,_)=>f.Frame.GlobalTransform=new(basis,c.Centre);
        return f;
    }

    // The pins stay on the two separate animated pincers. Each projected cutting
    // edge can change angle and reach during the plant without moving its pivot.
    static Piece PitHinge(Sculpt f,string name,Func<Vector3> pin,Func<float,Vector3> tip,
        Vector3 face,float open,float full,float down,float end,Color hue)
    {
        var root=f.Hub(name,default);
        root.Animate=(p,t)=>{
            var a=pin();var span=tip(t)-a;
            var z=span.Normalized();
            var side=z.Cross(Math.Abs(z.Dot(face))>.963f?SZ:face).Normalized();
            p.Node.Position=a;
            Seat(p,t,open,full,down,end,new Basis(side,z.Cross(side),span));
        };
        On(f.Ovoid("Pin",default,SY,.447f,.197f,hue,Surface.Mint),root);
        var flare=Brief(f.Light("Joint",default,1.635f,hue,Surface.Accretion,.811f),Math.Max(0,open-.104f),end-open+.207f);
        flare.Animate=(p,t)=>p.Node.Position=pin();
        return root;
    }
    float WristClick(Casting c)
    {
        c.Beats(.317f,.566f,.941f,1.684f);
        int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var f=SutureSocket(c,21,1.684f,out var pin);
        var p=HcChest(c,m)+face*.228f;
        Vector3 Tip(float t){
            var folded=pin()-x*.944f-SZ*.504f;
            var raised=pin()+SZ*1.692f+x*.493f;
            var tip=folded.Lerp(raised,Ease(t,.133f,.428f)*(1-Ease(t,1.054f,1.261f)));
            return tip.Lerp(p,Ease(t,.527f,.775f)*(1-Ease(t,.847f,1.048f)));
        }
        var hub=PitHinge(f,"Clasp",pin,Tip,face,.107f,.273f,1.177f,1.341f,PitEdge);
        Vector3 Curve(float u)=>SX*(.529f*Crest(u))+SZ*u;
        for(int i=0;i<9;i++){
            var a=Curve(i/9f);var b=Curve((i+1)/9f);float r=.436f-.032f*i;
            On(f.Limb("Shell",a,b,r,PitInk,Surface.Bronze),hub);
            var rim=-SX*r*.412f+SY*.101f;
            On(f.Limb("Hone",a+rim,b+rim,.116f,PitEdge,Surface.Mint),hub);
            if(i%2==0)On(f.Ovoid("Knuckle",a,SY,r*.806f,.368f,PitRed,Surface.Carving),hub);
        }
        HcBurst(c,HcWorld(m),.78f,4.176f,12);
        Scored(f,"Tear",[p-SZ*.374f,p+x*.693f,p+SZ*.641f+x*.87f],.096f,PitRed,.781f,.126f,.219f);
        return .566f;
    }
    float BronzeLeaves(Casting c)
    {
        float start=F51HcRally(c);var f=PitFloor(c,2.16f);
        var face=HcCam(c);var x=SZ.Cross(face);
        var from=SpMouth(c)+SZ*.242f;
        Brief(f.Light("Bellow",from,2.913f,PitRed,Surface.Corona,.853f),.053f,.705f);
        Slivers(f,from,x,1.514f,10,PitEdge,.144f,.139f);
        foreach(int m in c.Marks){
            var q=HcCrown(c,m)+SZ*1.055f;
            for(int j=0;j<9;j++){
                var r=x.Rotated(SZ,j*.698f);
                var a=q-SZ*.819f+r*.516f;
                var frond=Brief(f.Ovoid("Laurel",a,r,.196f,.447f,j%2==0?PitRed:PitEdge,Surface.Folio),1.332f+j*.017f,.642f);
                Arc(frond,a,HcFoot(c,m)+r*1.658f,.418f);frond.SpinDegreesPerSecond=388;
            }
        }
        return start;
    }
    float TwinSickle(Casting c)
    {
        c.Beats(.333f,.561f,1.153f,2.103f);
        int m=c.Marks[0];var x=SZ.Cross(HcCam(c));var face=HcCam(c);
        var foot=HcFoot(c,m);
        foreach(int s in new[]{-1,1}){
            var f=SutureSocket(c,s==1?21:22,2.103f,out var hand);
            float when=s==1?.662f:.98f;float release=when-.263f;
            var p=HcChest(c,m)+face*.162f;
            var rest=foot+x*s*.948f-face*.816f+SZ*.314f;
            var blade=f.Hub("Sickle",default);
            Vector3 source=default;
            blade.Animate=(q,t)=>{
                if(t<=release||source==default)source=hand();
                float u=Ease(t,release,when);float v=Ease(t,when,when+.144f);
                var a=source.Lerp(p,u)+Crest(u)*(SZ*1.342f-x*s*1.558f);
                a=a.Lerp(rest,v);
                q.Node.Position=a;
                float spin=s*(u*5.683f+v*1.05f+.137f*MathF.Sin(v*3+t*67)*(1-Ease(t,when+.162f,when+.395f)));
                Seat(q,t,.157f,.346f,when+.426f,when+.487f,new Basis(face,spin));
            };
            var seam=Brief(f.Light("Seam",default,1.934f,PitGlass,Surface.Accretion,.79f),.052f,release+.096f);
            seam.Animate=(q,t)=>q.Node.Position=hand();
            for(int j=0;j<9;j++){
                Vector3 ArcPoint(int k)=>x*s*(.659f*Crest(k/9f))+SZ*(k-4.5f)*.246f;
                var a=ArcPoint(j);var b=ArcPoint(j+1);
                On(f.Limb("Glass",a,b,.312f,PitInk,Surface.Carving),blade);
                On(f.Limb("Edge",a+face*.156f,b+face*.156f,.126f,PitGlass,Surface.Mint),blade);
                On(f.Limb("Tooth",a,a-x*s*.391f-SZ*.18f,.222f,PitGlass,Surface.Mint,kind:Shape.Cone),blade);
            }
            Brief(f.Light("Chip",p,2.592f,PitGlass,Surface.Starburst,.835f),when-.019f,.258f);
            HcBurst(c,HcWorld(m),when,3.679f,8);
            Brief(f.Floor("Sand",rest-SZ*.217f,2.13f,PitDust,Surface.Fracture,.894f),when+.095f,.954f);
            Slivers(f,rest+SZ*.296f,x*s,1.098f,11,PitGlass,when+.41f,.187f);
            if(s==1)FuryReaction(c,m,when,.064f);
            if(s==1||!PitStudy!.Success)continue;
        }
        return .561f;
    }


    float ChalkFist(Casting c)
    {
        c.Beats(.622f,.939f,1.398f,2.496f);
        int m=c.Marks[0];var f=SutureSocket(c,21,2.496f,out var hand);
        bool heavy=PitStudy!.Active;
        var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m)+SZ*.106f;
        var target=HcChest(c,m)+face*.235f-SZ*.331f;
        var chalk=HcFoot(c,c.Who.Id)+SZ*.119f;
        var rim=foot-x*1.986f;
        HcWake(f,"Dust",u=>chalk.Lerp(rim,u),.104f,.307f,17,1.125f,StormCore,PitDust);
        for(int s=-1;s<=1;s+=2){
            int side=s;
            Vector3 Mark(int k)=>foot-x.Rotated(SZ,side*k*MathF.PI/20)*1.986f;
            Scored(f,"Chalk",Enumerable.Range(0,21).Select(Mark).ToArray(),.141f,StormCore,.381f,.663f,.986f);
            for(int j=0;j<10;j++){
                var point=Mark(j*2);
                var fleck=Brief(f.Light("Powder",point,.857f,PitDust,Surface.Smoke,.648f),.381f+j*.062f,.452f);
                fleck.Travel=SZ*.317f;
            }
        }
        // Pose the model child without disturbing the root's run home.
        var body=Figures[c.Who.Id].GetChild<Node3D>(0);
        var stand=body.Position;var knee=body.CreateTween();
        knee.TweenMethod(Callable.From<float>(s=>{
            float t=c.Clock.Map(s);
            float down=Ease(t,.964f,1.194f)*(1-Ease(t,1.326f,1.567f));
            body.Position=stand-Vector3.Up*(.312f*down);
            body.Rotation=body.Rotation with{Z=-.391f*down};
        }),0f,c.Clock.Real(1.634f),c.Clock.Real(1.634f));
        Vector3 Tip(float t)=>(hand()+SZ*1.857f).Lerp(target,Ease(t,.937f,1.193f)*(1-Ease(t,1.265f,1.506f)));
        var glove=PitHinge(f,"Knuckle",hand,Tip,face,.42f,.826f,1.378f,1.619f,PitRed);
        On(f.Limb("Bracer",default,SZ*.89f,.738f,PitInk,Surface.Bronze),glove);
        for(int j=0;j<5;j++){
            var axis=SX.Rotated(SZ,1.257f*j);
            On(f.Limb("Tie",axis*.341f,axis*.484f+SZ*.837f,.164f,PitEdge,Surface.Bronze),glove);
            var knuckle=axis*.398f+SZ*.902f;
            On(f.Limb("Knuckle",knuckle-SZ*.229f,knuckle+SZ*.135f,.503f,PitRed,Surface.Carving),glove).Segments=6;
            On(f.Limb("Spur",knuckle+SZ*.101f,knuckle+SZ*.228f,.366f,PitEdge,Surface.Bronze,kind:Shape.Cone),glove);
        }
        foreach(float z in new[]{.17f,.41f,.64f})Rim(f,glove,SZ*z,SZ,.962f,.154f,PitEdge);
        HcBurst(c,HcWorld(m),1.2f,heavy?7.557f:4.138f,heavy?24:11);
        Brief(f.Floor("Verdict",foot,4.111f,PitEdge,Surface.Wave,.887f),1.179f,.594f);
        if(heavy)Brief(f.Floor("Outer split",foot+SZ*.044f,6.531f,PitRed,Surface.Fracture,.926f),1.201f,.791f);
        for(int i=0;i<17;i++){
            var r=x.Rotated(SZ,i*.3696f);
            var dust=Brief(f.Light("Break",foot+r*1.854f,heavy?2.163f:1.228f,PitDust,Surface.Smoke,.734f),1.218f,.751f);
            dust.Travel=r*(heavy?1.791f:.864f)+SZ*.736f;dust.Blend=Blend.Alpha;
        }
        Slivers(f,foot,x,heavy?3.117f:2.049f,16,PitDust,1.214f,.311f);
        return .939f;
    }

    float JawDance(Casting c)
    {
        c.Beats(.361f,.514f,1.357f,2.426f);
        int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);
        var p=HcChest(c,m);bool pierce=PitStudy!.Active;
        var main=PitFloor(c,2.426f);
        if(pierce){
            var owner=Figures[c.Who.Id];
            int begin=main.Pieces.Count;
            ShellSeal(main,c,c.Who.Id,.038f,.859f,false);
            var guard=main.Hub("Guard on owner",default);
            guard.Animate=(g,t)=>g.Node.Position=W(owner.GlobalPosition-c.Source);
            for(int j=begin;j<main.Pieces.Count-1;j++)On(main.Pieces[j],guard);
            var shield=HcChest(c,m)+face*.372f-SZ*.28f;
            foreach(int s in new[]{-1,1}){
                var half=main.Hub("Half plate",shield);
                var end=shield+x*s*1.196f;
                for(int i=0;i<5;i++){
                    var root=shield+SZ*(i-2)*.256f+x*s*.458f;
                    On(main.Limb("Plate",root,root+x*s*(.486f-.092f*Math.Abs(2-i)),.262f,PitInk,Surface.Bronze),half);
                    On(main.Ovoid("Rivet",root+x*s*.237f+face*.153f,face,.115f,.114f,PitEdge,Surface.Mint),half);
                }
                half.Sizes.AddRange([(0,.001f),(.924f,.001f),(1.083f,1),(1.209f,1),(1.484f,.003f)]);
                half.Path.AddRange([shield,shield,s==1?end+SZ*.991f:shield]);
                half.PathAt.AddRange([0,1.193f,1.481f]);
                if(s==1)Slivers(main,end,x,1.841f,9,PitEdge,1.197f);
            }
        }
        foreach(int s in new[]{-1,1}){
            float first=s==1?.61f:.906f;
            var f=SutureSocket(c,s==1?21:22,2.426f,out var pin);
            Vector3 Tip(float t){
                float Beat(float hit)=>Ease(t,hit-.154f,hit-.006f)*(1-Ease(t,hit+.02f,hit+.147f));
                var rest=pin()+x*s*1.318f+SZ*1.693f;
                var contact=p-x*s*.249f+SZ*s*.247f;
                return rest.Lerp(contact,Math.Max(Beat(first),Beat(1.2f)));
            }
            var hinge=PitHinge(f,"Pincer",pin,Tip,face,.14f,.414f,1.422f,1.621f,PitGlass);
            Vector3 Point(int j)=>SZ*(j*.125f)+SX*s*.636f*Crest(j*.125f);
            for(int i=0;i<8;i++){
                On(f.Limb("Ivory",Point(i),Point(i+1),.373f-.03f*i,PitDust,Surface.Ivory),hinge);
                On(f.Limb("Chitin",Point(i)+SY*.137f,Point(i+1)+SY*.137f,.149f,PitInk,Surface.Bronze),hinge);
                if(i%2==1)On(f.Limb("Barb",Point(i),Point(i)-SX*s*.46f,.246f,PitGlass,Surface.Mint,kind:Shape.Cone),hinge);
            }
            FuryReaction(c,m,first,.054f);
            HcBurst(c,HcWorld(m),first,2.876f,7);
            Brief(f.Streak("Cut",p+x*s*1.625f,p-x*s*.541f,.615f,StormCore,.894f),first-.04f,.173f);
        }
        HcBurst(c,HcWorld(m),1.2f,5.645f,12);
        Brief(main.Light("Cross",p,3.318f,PitGlass,Surface.Starburst,.881f),1.182f,.264f);
        return .514f;
    }


    float BloodLash(Casting c)
    {
        c.Beats(.521f,.722f,1.756f,2.874f);
        int m=c.Marks[0];var f=PitFloor(c,2.874f);
        var face=HcCam(c);var x=SZ.Cross(face);
        var a=HcFrame(c).Hand;var p=HcChest(c,m);var peak=p+SZ*1.913f;
        var chest=HcChest(c,c.Who.Id);
        var arch=HcBend(a,peak,face*4.911f-SZ*.386f);
        Brief(f.Light("Draw",a,2.144f,PitRed,Surface.Accretion,.921f),.008f,.474f);
        HcWake(f,"Blood",arch,.061f,.397f,18,1.333f,PitRed,Binding);
        var droplet=HcRide(f,"Bead",arch,.018f,.061f,.397f);
        HcSpan(On(f.Ovoid("Heart",a,SZ,.524f,.574f,PitRed,Surface.Mint),droplet),.018f,.51f);
        for(int j=0;j<3;j++){
            float time=.823f+j*.389f;
            var knot=f.Hub("Whip",peak);
            knot.Hinge=SZ;knot.Turn.AddRange([(0,j*120),(.437f,j*120),(time-.179f,271+j*120),(time,411+j*120)]);
            knot.Path.AddRange([peak,peak,p,p]);
            knot.PathAt.AddRange([0,time-.191f,time,time+.079f]);
            knot.Sizes.AddRange([(0,.001f),(.347f,.001f),(.566f,1),(time-.171f,1),(time,.473f),(time+.086f,.001f)]);
            Vector3 Strand(int i){
                float u=i/19f;
                return peak+x.Rotated(SZ,u*5.394f)*(.22f+1.48f*u)+SZ*(u*1.285f-.845f);
            }
            for(int i=0;i<19;i++){
                var begin=Strand(i);var end=Strand(i+1);
                On(f.Limb("Lash",begin,end,.112f+.182f*i/19,PitRed,Surface.Mint),knot);
                if(i%3==1)On(f.Ovoid("Gleam",end+face*.161f,SZ,.156f,.186f,StormCore,Surface.Mint),knot);
            }
            if(j<2)FuryReaction(c,m,time,.056f);
            HcBurst(c,HcWorld(m),time,3.462f,8);
            Brief(f.Light("Snap",p,2.67f,PitRed,Surface.Starburst,.87f),time-.009f,.208f);
            Slivers(f,p,x,1.16f,8,PitRed,time,.157f);
        }
        var path=HcBend(p,chest,face*2.911f+SZ*.325f);
        HcWake(f,"Return",path,1.618f,.412f,20,1.28f,PitRed,Vow);
        GreenRise(f,c,c.Who.Id,2.032f);
        if(PitStudy!.Alone)GreenRise(f,c,c.Who.Id,2.321f);
        if(PitStudy.Awake&&PitStudy.Active){
            ShellSeal(f,c,c.Who.Id,2.269f,2.83f,false);
        }
        return .722f;
    }

    float PryGuard(Casting c)
    {
        c.Beats(.332f,.651f,1.402f,2.502f);
        int m=c.Marks[0];var f=PitFloor(c,2.502f);
        bool stolen=PitStudy!.Success;
        var face=HcCam(c);var x=SZ.Cross(face);var p=HcChest(c,m);
        var q=p+SZ*.13f+face*.753f;
        var actor=Figures[c.Who.Id];
        foreach(int s in new[]{-1,1}){
            var plate=f.Hub("Buckler",default);
            plate.Animate=(b,t)=>{
                var a=q+x*s*1.287f-SZ*.269f;
                var shoulder=W(actor.GlobalPosition-c.Centre)+SZ*1.648f+x*s*.714f;
                float split=stolen?Ease(t,.519f,.743f):0;
                float turn=stolen?Ease(t,1.29f,1.817f):0;
                var pos=q.Lerp(a,split);
                b.Node.Position=pos.Lerp(shoulder,turn)+SZ*.744f*Crest(turn);
                Seat(b,t,-.17f,0,2.044f,2.351f,new Basis(face,s*split*(.37f+turn*1.158f)));
            };
            for(int j=0;j<6;j++){
                var root=SZ*(j-2.5f)*.229f;
                var end=root+x*s*(.395f+.339f*Crest(j/5f));
                On(f.Limb("Guard",root,end,.321f,DeepSea,Surface.Carving),plate);
                On(f.Ovoid("Edge",end,face,.291f,.314f,PitEdge,Surface.Mint),plate);
            }
            On(f.Limb("Stripe",SZ*.699f+face*.196f,-SZ*.702f+face*.196f,.131f,Wick,Surface.Mint),plate);
            float at=s==1?.862f:1.2f;
            var arm=SutureSocket(c,s==1?21:22,2.502f,out var pin);
            Vector3 Tip(float t){
                float reach=Ease(t,.233f,.473f)*(1-Ease(t,.679f,.784f));
                var hold=q+x*s*(.437f+.986f*Ease(t,.514f,.691f));
                var rest=pin()+x*s*1.346f+SZ*.962f;
                float slash=Ease(t,at-.174f,at)*(1-Ease(t,at+.044f,at+.197f));
                return rest.Lerp(hold,reach).Lerp(p-x*s*.285f,slash);
            }
            var hook=PitHinge(arm,"Pry",pin,Tip,face,.139f,.316f,1.413f,1.582f,PitEdge);
            On(arm.Limb("Hook",default,SZ*.929f,.251f,PitInk,Surface.Bronze),hook);
            On(arm.Limb("Gold",SY*.127f,SY*.127f+SZ*.928f,.093f,PitEdge,Surface.Mint),hook);
            On(arm.Limb("Pull",SZ*.912f,SZ-SX*s*.595f,.339f,StormCore,Surface.Ivory,kind:Shape.Cone),hook);
            var cut=x+SZ*s;
            Brief(f.Streak("Slash",p+cut,p-cut,.769f,PitEdge,.89f),at-.041f,.271f);
            HcBurst(c,HcWorld(m),at,4.433f,8);
        }
        FuryReaction(c,m,.862f,.057f);
        if(stolen){
            Slivers(f,q,x,1.367f,10,PitEdge,.546f);
            ShellSeal(f,c,c.Who.Id,1.829f,2.448f,false);
        }
        return .651f;
    }

    float PitClap(Casting c)
    {
        c.Beats(.726f,1.113f,1.79f,2.799f);
        int m=c.Marks[0];var f=PitFloor(c,2.799f);var face=HcCam(c);var x=SZ.Cross(face);
        var a=HcChest(c,PitStudy!.Ally);var p=HcChest(c,m);
        var chest=HcChest(c,c.Who.Id)+SZ*.428f;
        HcWake(f,"Ally hit",HcBend(a,p,face*1.032f),.023f,.311f,13,1.046f,Glowglass,DeepSea);
        FuryReaction(c,m,.334f,.031f);
        HcBurst(c,HcWorld(m),.334f,2.735f,5);
        HcWake(f,"Claim",HcBend(p,chest,face*2.584f),.369f,.344f,16,1.129f,PitEdge,PitRed);
        for(int i=0;i<3;i++){
            float when=.879f+i*.151f;var center=chest+SZ*(.644f+i*.681f);
            foreach(int s in new[]{-1,1}){
                var wide=center+x*s*(1.491f+.142f*i);
                var hand=f.Hub("Spectator",wide);
                hand.Path.AddRange([wide,wide,center+x*s*.112f,wide]);
                hand.PathAt.AddRange([0,when-.156f,when,when+.294f]);
                hand.Sizes.AddRange([(0,.006f),(when-.321f,.006f),(when-.167f,1),(when+.074f,1),(when+.307f,.006f)]);
                var hue=i==1?PitRed:PitEdge;
                for(int j=-1;j<=1;j++){
                    var heel=wide+x*s*.837f+SZ*j*.086f;
                    var tip=wide+SZ*j*.331f;
                    var joint=heel.Lerp(tip,.573f)+SZ*j*.266f;
                    On(f.Limb("Palm",heel,joint,.291f,hue,Surface.Carving),hand);
                    On(f.Limb("Claw",joint,tip,.283f,Wick,Surface.Mint,kind:Shape.Cone),hand);
                }
                Brief(f.Light("Echo",wide,1.592f,hue,Surface.Spark,.385f),when-.367f,.741f);
                Slivers(f,wide,x*s,.941f,7,hue,when+.11f,.161f);
            }
        }
        var from=chest+SZ*1.817f;
        var route=HcBend(from,p,face*2.853f+SZ*.197f);
        HcWake(f,"Answer",route,1.168f,.432f,22,1.627f,PitEdge,Binding);
        var wave=HcRide(f,"Roar",route,1.122f,1.168f,.432f);
        for(int j=0;j<3;j++){
            var hoop=On(f.Add("Echo ring",Shape.Torus,from+(from-p).Normalized()*.33f*j,
                1.483f-.31f*j,1.483f-.31f*j,j==1?PitRed:PitEdge,Surface.Mint,Aim(p-from),.447f),wave);
            hoop.Thickness=.118f;hoop.Segments=22;
            HcSpan(hoop,1.122f,1.607f);
        }
        HcBurst(c,HcWorld(m),1.6f,5.537f,14);
        Slivers(f,p,x,1.965f,17,PitEdge,1.608f);
        if(PitStudy.Success){
            var fall=Figures[m].CreateTween();
            fall.TweenInterval(c.Clock.Real(1.663f));
            fall.TweenCallback(Callable.From(()=>Play(m,"Death",2.116f,.041f)));
        }
        return 1.113f;
    }
}
