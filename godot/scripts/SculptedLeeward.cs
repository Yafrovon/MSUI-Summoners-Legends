using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    public sealed record KiteOutcome(string Phase,bool Improved,int Fastest,int Killer,int Receiver);
    public KiteOutcome? KiteStudy;
    static readonly Color KiteHorn=new("e9c284"),KiteTip=new("503340"),KiteDown=new("b4d0e3");

    static void KiteMoult(Sculpt f,Vector3 q,Vector3 d,float at,Color hue,int count)
    {
        for(int j=0;j<count;j++){
            var side=SZ.Cross(d)*(j%2==0?1:-1);
            var a=q+side*(.132f*(j%3));
            var b=a+side*(.792f+.391f*(j%4))+d*(1.421f-.28f*j);
            var vane=Brief(f.Limb("Down",a,a+side*.572f+SZ*.233f,.191f,hue,Surface.Ivory,kind:Shape.FacetedBlade),at+j*.027f,.633f,.197f);
            Arc(vane,a,b with{Z=.094f},.338f+j*.126f,9);
            vane.SwingDegrees=237-49*j;
        }
    }
    // Keep retained target geometry in world units. Subscribe to the head's
    // transform for the last pose of the frame, after both motion and the rig.
    static void KiteLink(Sculpt stage,Sculpt jaw,Casting c)
    {
        var basis=stage.Basis*stage.Frame.Basis;
        stage.Socket=jaw.Socket;
        stage.AimAfterMotion=true;
        stage.Transform=Transform3D.Identity;
        stage.Rig=(_,_)=>stage.Frame.GlobalTransform=new(basis,c.Centre);
    }
    float KiteTear(Casting c)
    {
        c.Beats(.517f,.665f,.953f,1.812f);
        var lead=F27BeakTear(c);
        var old=c.Stages[0];
        var jaw=old.Pieces.Single(p=>p.Name=="Beak");
        var f=DogJaw(c,1.812f,out var bill);
        var d=W(K9Dir(c));var q=HcChest(c,c.Marks[0]);
        SocketLight(f,bill,.129f,.593f,LionGold);
        KiteMoult(f,HcChest(c,c.Who.Id),d,.057f,KiteDown,4);
        // The retained stage is oriented down the attack lane. Re-seat the
        // horn on the moving face, then drive the hook down through the guard.
        var x=SZ.Cross(d);
        jaw.Animate=(p,t)=>{
            var pos=bill();
            var local=new Vector3(pos.Dot(d),pos.Dot(x),pos.Z);
            var strike=Ease(t,.137f,.309f);
            var to=new Vector3(.351f,.512f*x.Dot(HcCam(c)),q.Z+1.317f-.862f*strike);
            var axis=to-local;
            p.Node.Position=local;
            var bend=HcTurnTo(SX,axis)*Basis.FromScale(new(Math.Max(.431f,axis.Length()),1.032f,1.037f));
            Seat(p,t,0,.123f,.327f,.436f,bend);
        };
        KiteLink(old,f,c);
        old.Pieces.Remove(old.Pieces.Single(p=>p.Name=="Hook"));
        var elbow=jaw.Origin+SX*.719f;
        var crook=elbow+SX*.412f-SZ*.194f;
        var edge=crook+SX*.071f-SZ*.492f;
        On(old.Limb("Cutting ridge",elbow,crook,.389f,KiteHorn,Surface.Ivory),jaw);
        On(old.Limb("Crescent",crook,edge,.323f,WhiteEdge,Surface.Ivory),jaw);
        On(old.Limb("Recurve",edge,edge-SX*.397f-SZ*.303f,.289f,WhiteEdge,Surface.Mint,kind:Shape.Cone),jaw);
        On(old.Light("Cut light",edge,.847f,LionGold,Surface.Spark,.967f),jaw);
        Slivers(f,q,x,1.815f,7,KiteHorn,.817f);
        return lead;
    }
    float KiteSail(Casting c)
    {
        var lead=F27HcGust(c);
        var f=DrillFloor(c,2.062f);
        return lead;
    }
    float KiteFork(Casting c)
    {
        c.Beats(.631f,.821f,1.179f,2.189f);
        int m=c.Marks[0];var s=KiteStudy!;
        float left=s.Phase=="off"?.20f:.85f;
        float steal=Math.Min(left,s.Improved&&s.Phase!="resist"?.55f:.45f);
        var lead=F27Scavenge(c);
        var bone=c.Stages[0];var prize=bone.Pieces.Single(p=>p.Name=="Prize");
        var f=DogJaw(c,2.189f,out var bill);
        var d=W(K9Dir(c));var side=SZ.Cross(d);var q=HcChest(c,m);
        DenTrail(f,HcChest(c,c.Who.Id),q+SZ*.76f,SZ*.581f,MoonHeal,.017f,.469f,1.36f);
        var leftArm=new Vector3(-.55f,.72f,-1.1f);
        var apex=prize.Origin;
        prize.Path.Clear();prize.PathAt.Clear();prize.Sizes.Clear();
        prize.Duration=1.448f;
        KiteLink(bone,f,c);
        prize.Animate=(p,t)=>{
            var pos=bill();
            var grip=new Vector3(pos.Dot(d),pos.Dot(side),pos.Z);
            var tug=Ease(t,.497f,.626f);
            var meet=apex+leftArm;
            var neck=meet.Lerp(grip,tug);
            Seat(p,t,0,.148f,1.116f,1.353f,Basis.Identity);
            p.Node.Position=t<.497f?apex:neck-p.Node.Basis*leftArm;
        };
        var lost=bone.Pieces.Single(p=>p.Name=="Lost arm");
        lost.Width*=1.484f;
        var kept=bone.Pieces.Single(p=>p.Name=="Arm");kept.Width*=1.462f;
        SocketLight(f,bill,.648f,1.183f,MoonHeal);
        var home=HcChest(c,c.Who.Id);
        Brief(f.Light("Marrow",home,3.371f,MoonHeal,Surface.Corona,.957f),1.533f,.549f);
        return lead;
    }

    float KiteShred(Casting c)
    {
        c.Beats(.832f,1.064f,1.442f,2.521f);
        var f=DogJaw(c,2.521f,out var bill);int m=c.Marks[0];
        var q=HcChest(c,m);var d=W(K9Dir(c));var x=SZ.Cross(HcCam(c));
        KiteMoult(f,HcChest(c,c.Who.Id),d,.045f,TornSeal,6);
        SocketLight(f,bill,.355f,1.411f,MoonRed);
        var lip=q+HcCam(c)*.409f;
        foreach(int j in new[]{-1,1}){
            var tooth=f.Hub("Pluck",default);
            tooth.Animate=(p,t)=>{
                var a=bill();var b=lip+x*j*(.467f-.316f*Ease(t,.959f,1.189f))+SZ*(.434f+1.563f*Ease(t,1.193f,1.417f));
                p.Node.Position=a;
                Seat(p,t,.733f,1.091f,1.328f,1.542f,HcTurnTo(SX,b-a)*Basis.FromScale(new(a.DistanceTo(b),1,1)));
            };
            On(f.Limb("Digit",default,SX,.273f,KiteTip,Surface.Runestone),tooth);
            On(f.Limb("Talon",SX,SX-SZ*.552f,.262f,KiteHorn,Surface.Ivory,kind:Shape.Cone),tooth);
        }
        for(int j=0;j<10;j++){
            int k=j;var a=lip+SZ*(.769f-.155f*j);
            var strip=f.Hub("Flayed strip",a);
            strip.Animate=(p,t)=>{
                float u=Ease(t,1.148f+.024f*k,1.592f+.024f*k);
                p.Node.Position=a+SZ*u*2.341f+x*(.439f*MathF.Sin(5*u)+u*k*.147f);
                Seat(p,t,.798f+.017f*k,1.065f+.011f*k,1.511f+.031f*k,1.69f+.037f*k,new Basis(HcCam(c),u*2.665f));
            };
            On(f.Limb("Film",a-x*.453f,a+x*.453f,.193f,k%3==0?KiteHorn:TornSeal,Surface.Ivory),strip);
        }
        HcBurst(c,HcWorld(m),1.2f,3.881f,13);
        KiteMoult(f,q+SZ*1.772f,d,1.514f,KiteHorn,7);
        return .82f;
    }
    float KiteLift(Casting c)
    {
        c.Beats(.787f,1.08f,1.798f,2.792f);
        var f=DrillFloor(c,2.792f);int m=c.Marks[0];var s=KiteStudy!;
        var foot=HcFoot(c,m);var cam=HcCam(c);var x=SZ.Cross(cam);
        var start=foot-cam*.51f+SZ*.123f;
        var top=foot+SZ*2.892f+x*.612f;
        DenTrail(f,HcChest(c,c.Who.Id),start,SZ*.867f,MoonIce,.018f,.551f,1.654f);
        for(int j=-1;j<=1;j++){
            int k=j;
            var toe=f.Hub("Toe",start);
            toe.Animate=(p,t)=>{
                float rise=Ease(t,.785f,1.16f);
                var close=Ease(t,.577f,.853f);
                p.Node.Position=start.Lerp(top,rise)+cam*(.198f*close+1.067f*rise)-SZ*2.117f*Ease(t,1.431f,1.64f);
                Seat(p,t,.484f,.77f,1.637f,1.825f,new Basis(SZ,k*(.569f-.298f*close))*new Basis(x,-.312f+.64f*close-1.374f*Ease(t,1.348f,1.632f)));
            };
            var a=start+cam*1.02f;
            var b=a+SZ*.596f+cam*.337f;
            On(f.Limb("Bone",start,a,.327f,KiteHorn,Surface.Ivory),toe);
            On(f.Ovoid("Knuckle",a,SZ,.394f,.391f,KiteHorn,Surface.Ivory),toe);
            On(f.Limb("Grip",a,b,.267f,KiteTip,Surface.Runestone),toe);
            On(f.Limb("Hook",b,b-cam*.689f+SZ*.097f,.289f,WhiteEdge,Surface.Ivory,kind:Shape.Cone),toe);
            Brief(f.Streak("Kick",top+x*j*.476f,foot+SZ*.689f+x*j*.476f,.574f,MoonIce,.899f),1.478f,.421f);
        }
        if(s.Phase!="off"){
            DenTrail(f,HcCrown(c,m)+SZ,top,x*.591f,LionGold,.863f,.239f);
            DenTrail(f,top,HcChest(c,s.Receiver),SZ*1.061f,LionGold,1.085f,.362f,1.644f);
        }
        HcBurst(c,HcWorld(m),1.6f,3.685f,9);
        Slivers(f,HcChest(c,m),x,1.633f,9,MoonIce,1.649f);
        return .956f;
    }

    float KiteDraft(Casting c)
    {
        c.Beats(.777f,1.301f,1.83f,2.891f);
        var f=DrillFloor(c,2.891f);var d=W(K9Dir(c));var x=SZ.Cross(d);
        foreach(int m in c.Marks){
            var root=HcFoot(c,m)+SZ*.091f;
            DenTrail(f,HcChest(c,c.Who.Id),root,x*(m==c.Marks[0]?1:-1),KiteDown,.012f,.469f,1.371f);
            Brief(f.Floor("Thermal",root,3.667f,KiteDown,Surface.Wave,.876f),.385f,1.712f,.476f);
            bool fast=m==KiteStudy!.Fastest;
            for(int j=0;j<14;j++){
                int k=j;
                float birth=.394f+.039f*j;
                var mote=f.Hub("Feather",root);
                mote.Animate=(p,t)=>{
                    float u=Ease(t,birth,1.73f+k*.031f);
                    var angle=k*2.39996f+u*10;
                    var radial=d.Rotated(SZ,angle);
                    float fall=Ease(t,1.873f,2.34f+.031f*k);
                    p.Node.Position=root+radial*(1.263f+.362f*MathF.Sin(5*u+k)+fall*.876f)+SZ*((.22f+u*(2.52f+.152f*(k%6)))*(1-fall));
                    Seat(p,t,birth,birth+.218f,2.297f+.028f*k,2.434f+.029f*k,new Basis(SZ,angle)*new Basis(d,.629f+fall*2.7f));
                };
                On(f.Limb("Vane",root-x*.641f,root+x*.591f,.283f,j%3==0?KiteTip:KiteDown,Surface.Ivory,kind:Shape.FacetedBlade),mote);
                On(f.Streak("Slipstream",root-x*1.391f,root+x*.144f,.45f,WhiteEdge,.723f),mote);
            }
            HcBurst(c,HcWorld(m),1.6f,3.601f,11);
        }
        return 1.095f;
    }

    void KiteDeath(Casting c,int m,float t)
    {
        var death=Figures[m].CreateTween();
        death.TweenInterval(c.Clock.Real(t));
        death.TweenCallback(Callable.From(()=>Fall(m,(int)MathF.Round(1/c.K))));
    }

    float KiteShade(Casting c)
    {
        c.Beats(.671f,1.161f,1.798f,2.867f);
        var f=DrillFloor(c,2.867f);int m=c.Marks[0],killer=KiteStudy!.Killer;
        var origin=HcFoot(c,c.Who.Id)+SZ*.136f;var prey=HcFoot(c,m)+SZ*.136f;
        var back=HcFoot(c,killer)+SZ*.136f;var x=SZ.Cross(HcCam(c));
        DenTrail(f,HcChest(c,killer),HcChest(c,m),SZ*.831f,LionGold,.018f,.386f,1.819f);
        HcBurst(c,HcWorld(m),.404f,3.887f,13);
        KiteDeath(c,m,.404f);
        var bird=f.Hub("Wheeling shadow",origin);
        Vector3 Point(float t){
            float u=Ease(t,.448f,.965f),v=Ease(t,.965f,1.61f);
            return origin.Lerp(prey,u).Lerp(back,v)+x*(Crest(u)*2.101f-Crest(v)*2.306f);
        }
        bird.Animate=(p,t)=>{
            var way=Point(t+.068f)-Point(t-.063f);
            p.Node.Position=Point(t);
            Seat(p,t,.422f,.698f,1.354f,1.612f,new Basis(SZ,MathF.Atan2(way.Y,way.X)));
        };
        var shade=new Color("302738");
        On(f.Ovoid("Shadow",origin,SX,.527f,2.15f,shade,Surface.Runestone),bird);
        foreach(int j in new[]{-1,1})for(int i=0;i<8;i++){
            var a=origin+SY*j*i*.147f+SX*(.42f-.028f*i);
            var b=origin+SY*j*(1.09f+.235f*i)-SX*(.0107f*i*i);
            On(f.Limb("Primary",a,b,.362f,shade,Surface.Runestone,kind:Shape.FacetedBlade),bird);
        }
        Brief(f.Floor("Credit",back,3.591f,LionGold,Surface.Wave,.93f),1.523f,.695f);
        return 1.06f;
    }

    float KiteBasket(Casting c)
    {
        c.Beats(.853f,1.303f,1.865f,2.974f);
        var f=DrillFloor(c,2.974f);int m=c.Marks[0];var cam=HcCam(c);var x=SZ.Cross(cam);
        var q=HcChest(c,m);var home=HcChest(c,c.Who.Id);
        var root=q+SZ*2.196f-x*1.697f;
        DenTrail(f,home,root,SZ*1.027f,LionGold,.012f,.438f,1.673f);
        Brief(f.Light("Weave",root,3.118f,LionGold,Surface.Corona,.875f),.321f,.767f);
        var tub=f.Hub("Wicker",root);
        tub.Animate=(p,t)=>{
            p.Node.Position=root+x*.927f*Ease(t,.97f,1.44f)-x*1.084f*Ease(t,1.388f,1.944f)-SZ*2.817f*Ease(t,1.484f,1.952f);
            Seat(p,t,.431f,.84f,1.932f,2.065f,new Basis(cam,-3.17f*Ease(t,.957f,1.421f)-1.242f*Ease(t,1.512f,1.935f)));
        };
        for(int i=0;i<14;i++){
            var ray=cam.Rotated(SZ,i*MathF.Tau/14);
            var a=root+ray*.683f-SZ*.707f;
            HcGrow(On(f.Limb("Stake",a,root+ray*1.044f+SZ*.673f,.183f,KiteHorn,Surface.Bark),tub),.417f+.016f*i,.237f,2.06f);
        }
        for(int i=0;i<7;i++){
            float r=1.462f+.112f*i;
            var band=On(f.Add("Reed",Shape.Torus,root+SZ*(.216f*i-.615f),r,r,i%2==0?new Color("854421"):KiteHorn,Surface.Bark),tub);
            band.Thickness=.149f;
            HcGrow(band,.463f+.051f*i,.164f,2.056f);
        }
        for(int i=0;i<8;i++){
            int j=i;
            var gem=f.Ovoid("Spoil",root,SZ,.628f,.719f,i%3==0?MoonRed:LionGold,Surface.Mint);
            gem.Animate=(p,t)=>{
                var tilt=Ease(t,.97f,1.44f);
                var a=root+x*.927f*tilt+cam.Rotated(SZ,j*2.39996f)*.569f+SZ*(.314f-.737f*tilt);
                float u=Ease(t,1.206f+.019f*j,1.596f);
                p.Node.Position=a.Lerp(q,u)+(x*(.742f+.164f*j)+cam*.434f)*Crest(u);
                Seat(p,t,.681f+.02f*j,.951f+.013f*j,1.586f,1.714f,Basis.Identity);
            };
        }
        HcBurst(c,HcWorld(m),1.6f,4.228f,19);
        Slivers(f,q,x,2.33f,12,LionGold,1.604f);
        Slivers(f,HcFoot(c,m)-x*1.841f+SZ*.36f,x,1.42f,19,KiteHorn,1.913f,.219f);
        if(KiteStudy!.Phase!="off"){
            KiteDeath(c,m,1.654f);
            DenTrail(f,q,home,SZ*1.831f,MoonHeal,1.784f,.459f,1.891f);
            GreenRise(f,c,c.Who.Id,2.214f);
        }
        return .967f;
    }
}
