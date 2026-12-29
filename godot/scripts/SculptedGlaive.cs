using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    float GlaiveRend(Casting c)
    {
        float h=c.Contact;
        c.Beats(.38f,h-.21f,h+.09f,h+.66f);
        var f=c.Stage(0,c.Centre);
        var near=HcCam(c);var across=SZ.Cross(near);
        var iron=new Color("685d73");var tip=new Color("ffbd79");
        var pt=HcChest(c,c.Marks[0])+near*.46f;
        Vector3 Hook(float u)=>pt+across*(3.67f*u-1.78f)+SZ*(1.12f-1.83f*Crest(.08f+u*.63f))+near*(u*.32f);
        for(int i=0;i<14;i++){
            float u=i/14f;
            var shaving=Brief(f.Limb("Hooked cut",Hook(u),Hook(u+.08f),.26f*Crest(u)+.03f,iron,Surface.Carving),h-.156f+u*.32f,.23f);
            shaving.Travel=SZ*.24f;
            Brief(f.Streak("Fiery edge",Hook(u),Hook(u+.13f),.3f,tip,.92f),h-.14f+u*.32f,.28f);
        }
        Slivers(f,pt-SZ*.43f,across,1.44f,8,iron,h,.094f);
        HcBurst(c,HcWorld(c.Marks[0]),h,.67f,5);
        return h-.17f;
    }
    float ExecutionMark(Casting c)
    {
        float h=c.Contact;
        c.Beats(.4f,.62f,h+.16f,h+.83f);
        var f=c.Stage(0,c.Centre);
        var near=HcCam(c);var x=SZ.Cross(near);
        var (hand,d,_)=HcFrame(c);
        var hot=new Color("ff8b56");var red=new Color("ac142c");
        var pt=HcChest(c,c.Marks[0])+near*.72f;
        HcCharge(f,c,hand,red,hot,.45f);
        foreach(int s in new[]{-1,1}){
            var start=hand+x*(s*.27f);
            var path=HcBend(start,pt+SZ*.57f+x*(s*.62f),SZ*.52f+x*(s*.81f));
            var barb=HcRide(f,"Red hot forks",path,0,.38f,.49f,d);
            var limb=On(f.Limb("Needle",start-d*.92f,start,.28f,red,Surface.Bronze,kind:Shape.Cone),barb);
            HcGrow(limb,.04f,.3f,h+.18f);
            ShotLight(f,c,barb,Vector3.Zero,hot,.28f,h+.08f,.74f);
            HcWake(f,"Fire trail",path,.38f,.49f,12,.54f,hot,red);
            Scored(f,"Incision",[path(1),pt-x*.13f*s,pt+x*.41f*s-SZ*.08f,pt-SZ*.81f],.123f,hot,.87f,.23f,.59f);
        }
        HcBurst(c,HcWorld(c.Marks[0]),h,.8f,6);
        return .38f;
    }
    float IronJudgment(Casting c)
    {
        float h=c.Contact;
        c.Beats(.39f,h-.29f,h+.13f,h+.88f);
        var f=c.Stage(0,c.Centre);
        var near=HcCam(c);var x=SZ.Cross(near);
        var steel=new Color("5179a4");var pale=new Color("e0e1fe");
        var root=near*.58f-x*.61f;
        Ground(f,root,2.82f,steel,pale,false,h+.72f);
        var fist=f.Hub("Plated knuckles",root);
        fist.Animate=(p,t)=>{
            float lift=Ease(t,h-.19f,h+.17f);
            float sink=Ease(t,h+.18f,h+.53f);
            p.Node.Position=root+SZ*(.11f+lift*2.26f-1.28f*(1-Ease(t,.23f,.59f))-3.57f*sink)+x*(.94f*lift);
            p.Node.Basis=new Basis(near,-.54f+.8f*lift);
        };
        for(int i=0;i<4;i++){
            var k=x*(i-1.5f)*.35f;
            Vane(f,fist,"Gauntlet",[k-SZ*.67f,k,k+SZ*.29f,k+near*.35f+SZ*.23f],x,.19f,steel,Surface.Bronze);
            Rim(f,fist,k+SZ*.21f,near,.37f,.33f,pale,6);
        }
        Slivers(f,root,x,1.63f,11,steel,h-.12f);
        Slivers(f,root+x*.92f,-x,.91f,6,steel,h+.37f,.12f);
        HcBurst(c,HcWorld(c.Marks[0]),h,.94f,8);
        return h-.19f;
    }
}
