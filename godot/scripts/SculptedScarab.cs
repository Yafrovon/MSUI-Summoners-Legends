using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record ScarabCase(bool Awake,bool Success);
    public ScarabCase? ScarabStudy;
    static readonly Color Nile=new("3262c9"),Bullion=new("ffce53"),Ochre=new("cc8039"),WetSand=new("5a3543"),ShellInlay=new("67f9ff");

    static Sculpt ScarabFloor(Casting c,float end)
    {
        var f=c.Stage(0,default);f.Tone=null;f.Lasts(end);
        var axes=f.Frame.Basis;f.Rig=(_,_)=>f.Frame.GlobalTransform=new(axes,c.Centre);
        f.AimAfterMotion=true;
        return f;
    }
    static void SandPocket(Sculpt f,Vector3 q,float diameter,float at,float until)
    {
        var bed=Brief(f.Floor("Sand pocket",q+SZ*.09f,diameter,WetSand,Surface.Veil,.93f),at,until-at,.163f);
        bed.Blend=Blend.Alpha;
        bed.Sizes.AddRange([(0,.1f),(.177f,1),(until-at-.211f,1),(until-at,.367f)]);
        Brief(f.Floor("Split",q+SZ*.11f,diameter*.971f,Ochre,Surface.Fracture,.822f),at,.428f);
    }
    static void Plume(Sculpt f,Vector3 a,Vector3 b,float at,float fly,float radius,Color hue,int n=14)
    {
        var side=SZ.Cross((b-a).Normalized());
        for(int i=0;i<n;i++){
            float u=i/(float)n;var spray=side*MathF.Cos(i*2.41f)+SZ*MathF.Sin(i*2.41f);
            var q=b+spray*radius*(.335f+.623f*u);
            var speck=Brief(f.Ovoid("Sand",a,b-a,.105f+.046f*(i%3),.393f,i%3==1?Bullion:hue,Surface.Masonry),at+u*.102f,fly+.179f,.272f);
            speck.Path.AddRange([a,a.Lerp(q,.56f)+SZ*.424f,q,q-SZ*.597f]);
            speck.PathAt.AddRange([0,fly*.54f,fly,fly+.173f]);
            if(i%3==1){
                var puff=Brief(f.Light("Dust",a,1.917f*radius,hue,Surface.Smoke,.482f),at+u*.071f,fly+.318f,.272f);
                puff.Travel=q-a;
            }
        }
    }
    // Both head pieces move with the brow, even as the actor turns home.
    Piece ScarabBrow(Casting c,Sculpt f,float hit,bool fork)
    {
        var actor=Figures[c.Who.Id];var body=actor.GetChild<Node3D>(0);
        var dir=W(c.Centre-c.Source).Normalized();var side=SZ.Cross(dir);
        var chest=HcChest(c,c.Marks[0]);
        Vector3 Base()=>W(actor.GlobalPosition-c.Centre)+W(body.GlobalBasis*Vector3.Right).Normalized()*.946f+SZ*.711f;
        var glint=Brief(f.Light("Head seam",default,2.145f,fork?Nile:Bullion,Surface.Accretion,.926f),.054f,hit+.447f);
        glint.Animate=(p,t)=>p.Node.Position=Base();
        var hub=f.Hub("Sliding brow",default);
        hub.Animate=(p,t)=>{
            var a=Base();float reach=Ease(t,hit-.304f,hit-.05f)*(1-Ease(t,hit+.101f,hit+.329f));
            var aim=chest+dir*.212f+SZ*(Ease(t,hit-.095f,hit+.084f)*1.353f-.691f);
            var length=dir*.943f-SZ*.224f;
            var span=length.Lerp(aim-a,reach);
            var unit=span.Normalized();
            p.Node.Position=a;
            Seat(p,t,.123f,hit-.304f,hit+.234f,hit+.459f,new Basis(side,unit.Cross(side).Normalized(),span));
        };
        return hub;
    }
    float SpadeHead(Casting c)
    {
        c.Beats(.304f,.567f,.931f,1.711f);
        var f=ScarabFloor(c,1.711f);var brow=ScarabBrow(c,f,.78f,false);
        int m=c.Marks[0];var q=HcChest(c,m);
        for(int j=-4;j<=4;j++){
            var a=SX*j*.088f+SY*.068f;
            var b=SX*j*.224f+SZ*(1-.011f*j*j)+SY*(.012f*j*j);
            On(f.Limb("Gold scoop",a,b,.254f,j%3==0?Ochre:Bullion,Surface.Bronze),brow);
            On(f.Ovoid("Lip",b,SX,.243f,.296f,Nile,Surface.Mint),brow);
            if(j%2==0)On(f.Ovoid("Rivet",a.Lerp(b,.59f)+SY*.143f,SY,.176f,.148f,ShellInlay,Surface.Mint),brow);
        }
        Brief(f.Streak("Lever",q-SZ*.837f,q+SZ*1.445f,.813f,Bullion,.884f),.711f,.268f);
        HcBurst(c,HcWorld(m),.78f,4.113f,11);
        Slivers(f,q,HcCam(c),1.579f,8,Ochre,.803f);
        return .567f;
    }
    float LapisRam(Casting c)
    {
        c.Beats(.433f,.742f,1.136f,2.083f);
        var f=ScarabFloor(c,2.083f);var brow=ScarabBrow(c,f,.98f,true);
        var dir=W(c.Centre-c.Source).Normalized();var x=SZ.Cross(dir);int m=c.Marks[0];
        var bed=HcFoot(c,m)+dir*1.162f;
        SandPocket(f,bed,3.797f,.087f,1.941f);
        for(int s=-1;s<=1;s+=2){
            Vector3 T(float u)=>SX*s*(.163f+.466f*Crest(u*.61f))+SZ*u+SY*(.197f-.343f*Crest(u));
            for(int j=0;j<8;j++)
                On(f.Limb("Lapis",T(j/8f),T((j+1)/8f),.522f-j*.041f,j==5?Bullion:Nile,Surface.Mint),brow);
            On(f.Limb("Horn",T(.94f),T(1)+SY*.444f,.293f,ShellInlay,Surface.Ivory,kind:Shape.Cone),brow);
            var wall=f.Hub("Sandstone",default);
            wall.Animate=Stone(s);
            Action<Piece,float> Stone(int sign)=>(p,t)=>{
                float split=Ease(t,.968f,1.337f);
                p.Node.Position=bed+x*sign*(.481f+.826f*split)+SZ*(1.195f-3.32f*(1-Ease(t,.149f,.687f)+Ease(t,1.204f,1.69f)));
                p.Node.Basis=new Basis(dir,-sign*split*.664f);
            };
            for(int j=0;j<5;j++){
                var q=SZ*(j-2)*.563f+x*s*(j%2==0?.111f:0);
                On(f.Add("Block",Shape.BevelBlock,q,1.216f,.591f,j%2==1?Ochre:WetSand,Surface.Masonry),wall);
                On(f.Limb("Inlay",q-dir*.628f-x*.412f,q-dir*.628f+x*.412f,.117f,Bullion,Surface.Mint),wall);
            }
        }
        Slivers(f,bed+SZ*.22f,x,1.966f,10,Ochre,.172f);
        Slivers(f,bed+SZ*1.473f,x,2.328f,23,Ochre,.967f,.288f);
        HcBurst(c,HcWorld(m),.98f,5.437f,16);
        return .742f;
    }

    float ReturnBall(Casting c)
    {
        c.Beats(.38f,.75f,1.23f,2.3f);
        var f=ScarabFloor(c,2.3f);var dir=K9Dir(c);var left=SZ.Cross(W(dir));
        var a=W(K9Open(c.Source+dir*2.118f,1.182f,dir)-c.Centre);
        var lo=HcFoot(c,c.Marks[0])-W(dir)*1.681f;
        var hi=HcFoot(c,c.Marks[^1])-W(dir)*1.681f;
        SandPocket(f,a,3.375f,.012f,2.178f);
        Slivers(f,a,left,1.173f,9,Ochre,.061f);
        Vector3 Roll(float t)=>a.Lerp(lo,Ease(t,.401f,.863f)).Lerp(hi,Ease(t,.85f,1.244f)).Lerp(a,Ease(t,1.217f,1.612f))
            +SZ*(.984f-2.32f*(1-Ease(t,.081f,.384f)+Ease(t,1.624f,1.851f)));
        var ball=f.Hub("Gold bands",default);
        var turn=Basis.Identity;var previous=a;
        ball.Animate=(p,t)=>{
            var q=Roll(t);var travel=q-previous;travel.Z=0;
            if(travel.LengthSquared()>.000001f)turn=new Basis(SZ.Cross(travel).Normalized(),travel.Length()/.984f)*turn;
            p.Node.Position=q;p.Node.Basis=turn;previous=q;
        };
        On(f.Ovoid("Packed sand",default,SZ,1.956f,1.956f,Ochre,Surface.Masonry),ball);
        for(int j=0;j<3;j++){
            var axis=SX.Rotated(SZ,j*1.047f);
            Rim(f,ball,default,axis,2.042f,.138f,Bullion);
            On(f.Ovoid("Lapis",axis*.958f,axis,.584f,.239f,Nile,Surface.Mint),ball);
        }
        for(int j=0;j<18;j++){
            var at=.427f+j*.067f;
            Brief(f.Light("Roll",Roll(at)-SZ*.627f,1.654f,Ochre,Surface.Smoke,.61f),at,.334f);
        }
        foreach(int m in c.Marks){
            var p=HcChest(c,m);
            Brief(f.Streak("Lapis",Roll(1.05f),p,.655f,ShellInlay,.938f),.976f,.224f);
            HcBurst(c,HcWorld(m),1.05f,3.867f,9);
            if(!ScarabStudy!.Success)continue;
        }
        Slivers(f,a+SZ*.839f,left,1.818f,22,Ochre,1.603f,.271f);
        Slivers(f,a+SZ*1.112f,left,1.428f,10,Bullion,1.657f,.173f);
        return .75f;
    }

    float PuffDome(Casting c)
    {
        c.Beats(.344f,.478f,1.196f,2.104f);int m=c.Marks[0];
        var f=ScarabFloor(c,2.104f);var dir=W(K9Dir(c));var x=SZ.Cross(dir);
        var mouth=HcFoot(c,c.Who.Id)+dir*3.493f+SZ*1.336f;
        var chest=HcChest(c,m);
        for(int j=0;j<5;j++){
            var portal=Brief(f.Light("Breath",mouth-dir*1.484f,3.244f,Bullion,Surface.Accretion,.312f),.009f+j*.022f,.498f);
            portal.SpinDegreesPerSecond=182+j*26;
            var whorl=Brief(f.Light("Inhale",mouth-dir*1.484f,3.828f,Bullion,Surface.Accretion,.294f),1.233f+j*.038f,.636f);
            whorl.SpinDegreesPerSecond=-262-j*35;
        }
        var tool=f.Hub("Bellows",default);
        float[] pumps=[.386f,.609f,.828f];
        float Close(float t)=>pumps.Sum(q=>Ease(t,q-.101f,q+.052f)*(1-Ease(t,q+.072f,q+.182f)))+Ease(t,1.113f,1.404f);
        tool.Animate=(p,t)=>{
            p.Node.Position=mouth-dir*.182f*Close(t);
            Seat(p,t,.069f,.289f,1.369f,1.721f,Basis.Identity);
        };
        On(f.Limb("Nozzle",-dir*.976f,dir*.315f,.539f,Bullion,Surface.Bronze,kind:Shape.Cone),tool);
        Rim(f,tool,-dir*.459f,dir,.521f,.117f,Bullion);
        for(int s=-1;s<=1;s+=2){
            int sign=s;
            var board=On(f.Hub("Hinge",default),tool);
            board.Animate=(p,t)=>p.Node.Basis=new Basis(x,sign*(.29f-.189f*Close(t)));
            var edge=-dir*1.968f;
            On(f.Ovoid("Board",edge,SZ,1.785f,.199f,Ochre,Surface.Plank),board);
            On(f.Limb("Handle",-dir*.713f,-dir*3.194f,.235f,WetSand,Surface.Plank),board);
            On(f.Limb("Lip",edge+x*.835f,edge-x*.835f,.259f,Bullion,Surface.Bronze),board);
        }
        for(int j=0;j<6;j++){
            float u=j/5f;var q=-dir*(1.102f+1.345f*u);
            var fold=On(f.Hub("Leather",default),tool);
            fold.Animate=(p,t)=>p.Node.Basis=Basis.FromScale(new(1,1,1-.617f*Close(t)));
            On(f.Ovoid("Gusset",q,SZ,.749f+.508f*Crest(u),.734f+.564f*u,j%2==0?WetSand:Ochre,Surface.Bark),fold);
        }
        bool strip=ScarabStudy!.Success;
        var dome=f.Hub("Ward",default);
        dome.Animate=(p,t)=>{
            p.Node.Position=chest;
            var k=strip?1-.147f*Ease(t,.473f,.638f)-.159f*Ease(t,.736f,.887f):1;
            Seat(p,t,0,.084f,strip?.94f:1.783f,strip?1.008f:2.02f,Basis.FromScale(Vector3.One*k));
        };
        var glass=On(f.Ovoid("Glass",default,SZ,2.599f,3.214f,ShellInlay,Surface.Plasma,.284f),dome);
        glass.Blend=Blend.Alpha;
        for(int j=0;j<4;j++)Rim(f,dome,default,x.Rotated(SZ,j*.785f),3.071f,.091f,ShellInlay);
        foreach(float t in pumps){
            Plume(f,mouth,chest-dir*.755f,t,.126f,1.162f,Ochre,21);
            Brief(f.Streak("Air",mouth,chest-dir*.711f,.758f,Bullion,.781f),t,.144f);
            if(strip)Slivers(f,chest-dir*.642f,x,1.467f,t>.79f?18:5,ShellInlay,t+.11f);
        }
        HcBurst(c,HcWorld(m),1.05f,4.246f,12);
        return .478f;
    }

    // The slip face grows to one side, then each layer overtakes the layer
    // below. The caster only gets a returning current on a successful steal.
    float DuneCrest(Casting c)
    {
        c.Beats(.866f,1.178f,1.803f,2.814f);int m=c.Marks[0];
        var f=ScarabFloor(c,2.814f);var face=HcCam(c);var x=SZ.Cross(face);
        var foot=HcFoot(c,m);var side=foot+x*2.338f+face*.399f;var home=HcFoot(c,c.Who.Id);
        Plume(f,home+SZ*.415f,side+SZ*.471f,.058f,.631f,1.022f,Ochre,25);
        SandPocket(f,side,5.147f,.374f,2.35f);
        for(int j=0;j<13;j++){
            float u=j/12f;
            var q=side+x*(u*1.637f-1.47f)+face*.367f*MathF.Sin(j*.601f);
            float at=.293f+u*.582f;
            var bank=f.Hub("Slip face",default);
            bank.Animate=(p,t)=>{
                float slip=Ease(t,1.292f-.136f*u,1.611f+.168f*(1-u));
                var front=q.Lerp(foot-x*(.193f+.899f*u),slip);
                float height=(.211f+u*2.579f)*(1-slip);
                p.Node.Position=front+SZ*(height-(1-Ease(t,at,at+.526f))*4.371f-.987f*Ease(t,1.718f,2.216f));
                p.Node.Basis=new Basis(face,-.171f-.401f*Crest(slip));
            };
            for(int z=-2;z<=2;z++){
                var flank=face*z*(.852f-.613f*u)+x*.179f*MathF.Cos(j+z);
                var tint=Ochre.Lerp(Bullion,.261f+.237f*MathF.Sin(z*1.136f+j*1.861f));
                On(f.Ovoid("Dune",flank,x,1.217f-.363f*u,3.718f-2.43f*u,tint,Surface.Masonry),bank);
            }
            if(j%2==1)Slivers(f,q+SZ*(.291f+u*2.432f),-x,2.188f,9,Ochre,1.336f-.117f*u,.225f);
            if(j%2==0)Plume(f,q+SZ*u*3.361f,foot+SZ*.733f,1.302f-u*.156f,.482f,1.372f,Ochre,9);
        }
        HcBurst(c,HcWorld(m),1.6f,5.642f,17);
        Slivers(f,foot+SZ*.743f,-x,2.67f,18,Ochre,1.628f,.214f);
        bool take=ScarabStudy!.Success;
        if(take){
            var start=HcCrown(c,m);var end=HcCrown(c,c.Who.Id);
            for(int j=0;j<15;j++){
                float u=j/14f;
                var a=start.Lerp(end,u)+face*Crest(u)*2.851f;
                var token=Brief(f.Ovoid("Stolen time",a,x,.284f,.531f,ShellInlay,Surface.Mint),1.692f+u*.528f,.216f);
                token.Travel=(end-start)*.087f;
            }
        }
        return 1.178f;
    }
    float WetCap(Casting c)
    {
        c.Beats(.701f,1.223f,1.748f,2.821f);
        var f=ScarabFloor(c,2.821f);var face=HcCam(c);var x=SZ.Cross(face);
        int m=c.Marks[0];var floor=HcFoot(c,m);
        var a=HcFoot(c,c.Who.Id)+SZ*.111f;
        for(int i=0;i<11;i++){
            var ring=Brief(f.Floor("Soak",a.Lerp(floor+SZ*.091f,i/10f),2.935f,ShellInlay,Surface.Wave,.696f),.024f+i*.049f,.479f);
            ring.GrowTo=1.389f;
        }
        SandPocket(f,floor,5.011f,.381f,2.673f);
        for(int k=0;k<6;k++){
            float u=k/5f;
            for(int j=0;j<8;j++){
                var radial=x.Rotated(SZ,j*MathF.PI/4+k*.228f);
                if(radial.Dot(face)>.582f&&u>.22f)continue;
                var q=floor+radial*(1.536f-.761f*u);
                float at=.373f+u*.674f+j*.018f;float turn=j*MathF.PI/4;
                var block=f.Add("Wet brick",Shape.BevelBlock,q,1.166f-.451f*u,.547f,(j+k)%3==0?WetSand:Ochre,Surface.Masonry);
                block.Animate=(p,t)=>{
                    float pack=Ease(t,at,at+.381f),slump=Ease(t,1.641f+.104f*u,2.277f+.17f*u);
                    p.Node.Position=q+radial*(1-pack+1.347f*slump)+SZ*((.262f+2.172f*u)*pack*(1-slump)-.894f*(1-pack+slump));
                    p.Node.Basis=new Basis(SZ,turn)*new Basis(x,slump*2.391f);
                };
            }
        }
        for(int j=0;j<8;j++){
            var nozzle=floor+x.Rotated(SZ,j*.785f)*1.127f;
            Plume(f,nozzle,floor+SZ*3.19f,.763f,.393f,.529f,Ochre,7);
        }
        var cap=f.Hub("Keystone",default);
        cap.Animate=(p,t)=>{
            float up=Ease(t,.767f,1.326f),fall=Ease(t,1.406f,1.6f);
            p.Node.Position=floor+SZ*(-1.105f+4.914f*up-1.083f*fall-3.792f*Ease(t,1.664f,2.184f));
            p.Node.Basis=new Basis(SZ,up*2.298f);
        };
        On(f.Limb("Cap",SZ*.556f,-SZ*.374f,2.748f,Bullion,Surface.Masonry,kind:Shape.Cone),cap);
        Rim(f,cap,SZ*.507f,SZ,2.719f,.191f,Nile);
        On(f.Ovoid("Moon",SZ*.448f,SZ,1.207f,.539f,ShellInlay,Surface.Mint),cap);
        HcBurst(c,HcWorld(m),1.6f,5.617f,17);
        Slivers(f,floor+SZ*1.983f,x,2.653f,18,Ochre,1.665f,.312f);
        Brief(f.Floor("Undertow",floor+SZ*.116f,4.974f,ShellInlay,Surface.Wave,.856f),1.649f,.995f);
        return 1.223f;
    }
    float GritVeil(Casting c)
    {
        c.Beats(.719f,1.131f,1.76f,2.796f);var f=ScarabFloor(c,2.796f);
        var face=HcCam(c);var x=SZ.Cross(face);var home=HcFoot(c,c.Who.Id)+SZ*.954f;
        foreach(int s in new[]{-1,1}){
            var cover=f.Hub("Wing case",default);
            cover.Animate=(p,t)=>{
                p.Node.Position=home+x*s*.219f;
                var opened=Ease(t,.028f,.548f)*(1-Ease(t,1.713f,2.041f));
                Seat(p,t,.01f,.305f,1.869f,2.165f,new Basis(face,s*(1.485f-.829f*opened)));
            };
            On(f.Ovoid("Lid",SZ*1.204f,SZ,1.003f,2.67f,WetSand,Surface.Carving),cover);
            On(f.Ovoid("Band",SZ*1.186f+face*.345f,SZ,.404f,2.483f,Bullion,Surface.Mint),cover);
            for(int j=0;j<8;j++){
                float angle=.157f*j;
                var rib=f.Hub("Rib",default);
                rib.Animate=(p,t)=>{
                    p.Node.Position=home+face*.429f;
                    float u=Ease(t,.242f,.672f)*(1-Ease(t,1.419f,1.913f));
                    Seat(p,t,.287f,.62f,1.573f,1.904f,new Basis(face,s*(.447f+angle*u+.216f*u*MathF.Sin(t*39))));
                };
                On(f.Ovoid("Membrane",SZ*1.448f,SZ,.582f,2.963f,ShellInlay,Surface.Silk,.324f),rib).Blend=Blend.Alpha;
                On(f.Limb("Rib",default,SZ*2.83f,.127f,Bullion,Surface.Mint),rib);
            }
        }
        for(int j=0;j<15;j++){
            float u=(j-7)/7f;
            Plume(f,home+x*1.87f*u,x*u*(c.Spread+1.217f)+SZ*(1.873f-.981f*u*u),.973f+.036f*MathF.Sin(j*2.47f),.534f,1.536f,Ochre,11);
        }
        foreach(int m in c.Marks){
            HcBurst(c,HcWorld(m),1.6f,4.15f,10);
            Slivers(f,HcChest(c,m),x,1.766f,11,Ochre,1.619f);
        }
        return 1.131f;
    }

    float GoldHusk(Casting c)
    {
        c.Beats(.79f,1.161f,1.763f,2.887f);int m=c.Marks[0];
        var f=ScarabFloor(c,2.887f);var face=HcCam(c);var x=SZ.Cross(face);
        var start=HcCrown(c,c.Who.Id);var centre=HcChest(c,m)+face*.284f;
        for(int s=-1;s<=1;s+=2){
            var root=centre+x*s*1.403f;
            Vector3 Filament(int j){
                float u=j/15f;
                return start.Lerp(root,u)+SZ*Crest(u)*(s==1?1.193f:-.631f);
            }
            Scored(f,"Gold thread",Enumerable.Range(0,16).Select(Filament).ToArray(),.077f,Bullion,.043f,.463f,.574f);
            var lid=f.Hub("Half shell",default);
            lid.Animate=(p,t)=>{
                float close=Ease(t,1.281f,1.629f);float seal=Ease(t,1.719f,2.207f);
                p.Node.Position=centre+x*s*.432f*(1-close)+SZ*1.386f*seal;
                Seat(p,t,.319f,.48f,1.843f,2.269f,Basis.Identity);
            };
            Vector3 Point(int j)=>x*s*(.087f+1.125f*Crest(j/14f))+SZ*(1.362f-.194f*j);
            for(int j=0;j<14;j++){
                float at=.392f+j*.039f;
                On(HcGrow(f.Limb("Outline",Point(j),Point(j+1),.173f,Bullion,Surface.Mint),at,.074f,2.284f),lid);
                var band=Point(j);
                On(HcGrow(f.Limb("Leaf",SZ*band.Z,band+face*.093f,.22f,j%4==0?Nile:Ochre,Surface.Bronze),.941f+.027f*j,.217f,2.277f),lid);
            }
            On(HcGrow(f.Limb("Seam",Point(0),Point(14),.136f,Bullion,Surface.Mint),.779f,.201f,2.283f),lid);
            Slivers(f,HcCrown(c,m)+SZ*(s==1?.837f:2.287f),x*s,1.861f,9,ShellInlay,1.558f+.059f*s);
        }
        Brief(f.Light("Lock",centre,4.172f,Bullion,Surface.Starburst,.894f),1.534f,.613f);
        return 1.161f;
    }

    float SandNoose(Casting c)
    {
        c.Beats(.811f,1.234f,1.748f,2.823f);int m=c.Marks[0];
        var f=ScarabFloor(c,2.823f);var face=HcCam(c);var x=SZ.Cross(face);
        var start=HcChest(c,m);var home=HcChest(c,c.Who.Id)+SZ*.391f;
        var floor=HcFoot(c,m);
        var glance=Brief(f.Streak("Glance",start,start+(home-start).Normalized()*1.693f,.585f,ShellInlay,.976f),.006f,.481f);
        glance.Path.AddRange([glance.Origin,home,home-x*1.436f+SZ*.909f]);
        glance.PathAt.AddRange([0,.41f,.476f]);
        Slivers(f,home,-x,1.364f,9,Bullion,.417f);
        for(int j=0;j<10;j++){
            var q=HcFoot(c,c.Who.Id).Lerp(floor,j/9f)+SZ*.067f;
            Brief(f.Floor("Ripple",q,1.942f,Ochre,Surface.Wave,.749f),.412f+.048f*j,.421f);
        }
        SandPocket(f,floor,5.408f,.702f,2.557f);
        Vector3 Loop(float u,float t){
            float grip=Ease(t,1.242f,1.597f);
            float retreat=Ease(t,1.721f+MathF.Abs(u-.5f)*.314f,2.249f);
            var d=x.Rotated(SZ,u*MathF.Tau);
            var knot=floor+face*.494f-x*.493f;
            var at=floor+d*(2.246f-1.869f*grip)+SZ*(.193f+.576f*grip+.216f*MathF.Sin(u*14.9f));
            return at.Lerp(knot-SZ*.493f,retreat)-SZ*.697f*(1-Ease(t,.767f+.157f*u,1.101f+.101f*u));
        }
        for(int j=0;j<32;j++){
            float u=j/32f;var strand=f.Hub("Hemp",default);
            strand.Animate=(p,t)=>{
                var a=Loop(u,t);var v=Loop(u+1/32f,t)-a;
                p.Node.Position=a;
                p.Node.Basis=HcTurnTo(SZ,v)*Basis.FromScale(new(1,1,Math.Max(.001f,v.Length()+.036f)));
            };
            On(f.Limb("Braid",default,SZ,.206f,j%3==0?WetSand:Bullion,Surface.Carving),strand);
            if(j%4==0)On(f.Ovoid("Bead",default,SZ,.347f,.442f,Nile,Surface.Mint),strand);
        }
        Slivers(f,floor,x,2.24f,16,Ochre,.872f);
        var victim=Figures[m].GetChild<Node3D>(0);
        var rest=victim.Position;var prior=victim.Rotation;var tug=victim.CreateTween();
        tug.TweenMethod(Callable.From<float>(s=>{
            float t=c.Clock.Map(s);
            float jerk=Ease(t,1.496f,1.618f)*(1-Ease(t,1.666f,1.968f));
            victim.Position=rest+new Vector3(.136f,.274f,.227f)*jerk;
            victim.Rotation=prior+new Vector3(.042f,0,.489f)*jerk;
        }),0f,c.Clock.Real(2.008f),c.Clock.Real(2.008f));
        HcBurst(c,Places[m],1.6f,4.881f,12);
        Slivers(f,floor+SZ*.814f,-x,1.833f,16,Bullion,1.737f);
        return 1.234f;
    }
}
