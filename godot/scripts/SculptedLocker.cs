using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Valley
{
    float ChainLocker(Casting c)
    {
        float hit=c.Contact;
        c.Beats(.78f,hit-.65f,hit+.16f,hit+1.04f);
        var f=c.Stage(0,c.Centre);
        var (hand,d,left)=HcFrame(c);
        var near=HcCam(c);var side=SZ.Cross(near);
        var pit=-side*2.78f+near*2.16f;
        var oak=new Color("522332");var black=new Color("16192c");var trim=new Color("c8814e");
        var pyre=new Color("b866ff");var embers=new Color("ffc481");
        GiantLens(c,false);
        HcCharge(f,c,hand,pyre,embers,.48f);
        HcWake(f,"Drowned key",HcBend(hand,pit,left*.47f+SZ*.67f),.14f,.52f,17,.67f,pyre,black);
        Ground(f,pit,4.56f,black,pyre,true,2.63f);
        var box=K9Rise(f,"Locker",pit,1.76f,.23f,.47f,1.89f,.42f);
        var hinge=pit-near*.79f+SZ*1.29f;
        var lid=On(f.Hub("Weathered lid",hinge),box);
        lid.Hinge=-side;
        lid.Turn.AddRange([(.48f,0),(.91f,105),(1.11f,89),(hit-.19f,98),(hit,0),(hit+.056f,9),(hit+.13f,0)]);
        for(int j=0;j<5;j++){
            float v=j*.31f+.19f;
            var plank=near*v+SZ*(.13f+.23f*MathF.Sin(v*1.99f));
            Forged(f,lid,"Lid plank",[plank-side*1.66f,plank-side*1.48f,plank+side*1.48f,plank+side*1.66f],
                SZ,'P',.193f,oak,Surface.Plank);
        }
        foreach(int sign in new[]{-1,1}){
            var end=side*sign*1.37f;
            for(int j=0;j<4;j++){
                var plank=near*(sign*.72f)+SZ*(.17f+j*.32f);
                Forged(f,box,"Broad board",[plank-side*1.63f,plank-side*1.46f,plank+side*1.46f,plank+side*1.63f],near,'P',
                    .185f,j is 0 or 3?black:oak,Surface.Plank);
                var shortPlank=end+SZ*(.17f+j*.32f);
                Forged(f,box,"End board",[shortPlank-near*.91f,shortPlank,shortPlank+near*.91f],side,'K',.19f,oak,Surface.Plank);
            }
            foreach(float offset in new[]{.36f,1.27f}){
                var band=side*(sign*offset);
                Forged(f,lid,"Forged strap",[band,band+SZ*.52f+near*.64f,band+SZ*.45f+near*1.21f,band+near*1.76f],SZ,'K',.118f,trim,Surface.Bronze);
                Forged(f,box,"Binding",[band+near*.86f,band+near*.86f+SZ*1.36f],near,'K',.113f,trim,Surface.Bronze);
                for(int i=0;i<4;i++)
                    On(f.Ovoid("Rivet",pit+band+near*.93f+SZ*(.18f+i*.31f),near,.136f,.125f,black,Surface.Stud),box).Natural=true;
            }
            var hingePoint=pit+end+SZ*1.01f;
            var wheel=On(f.Add("Brake wheel",Shape.Torus,hingePoint,.81f,.81f,trim,Surface.Bronze,Aim(side)),box);
            wheel.Natural=true;wheel.Thickness=.31f;
            var exit=hingePoint+near*.17f;
            var chest=HcChest(c,c.Marks[0]);
            Vector3 Line(float t,float u){
                float pay=Mathf.SmoothStep(.73f,1.35f,t);
                float brake=Mathf.SmoothStep(hit-.19f,hit,t);
                float drain=Mathf.SmoothStep(1.87f,2.23f,t);
                float roll=u*pay;
                float radius=1.58f-.96f*brake;
                var wrap=side.Rotated(SZ,sign*(roll-.59f)*7.51f);
                var knot=chest+wrap*radius+SZ*((roll-.6f)*sign);
                var p=exit.Lerp(knot,Math.Min(1,roll/.61f));
                p+=MathF.Sin(MathF.PI*Math.Min(1,roll/.61f))*(near*sign*1.42f+SZ*1.64f)*(1-brake);
                return p.Lerp(pit-SZ*.21f,drain);
            }
            Rigging(f,23,.73f,2.21f,.67f,black,trim,Line);
        }
        var keyhole=On(f.Add("Escutcheon",Shape.Torus,pit+near*.96f+SZ*.86f,.59f,.59f,trim,Surface.Bronze,Aim(near)),box);
        keyhole.Natural=true;
        var soul=Brief(f.Light("Violet flame",pit+SZ*1.36f,3.38f,pyre,Surface.Plasma,1.34f),.67f,.96f,.21f);
        soul.Sparks=(pyre,57,2.17f,1.51f);
        HcLamp(box,c,pyre,4.91f,3.54f,.68f,hit+.24f);
        var spool=On(f.Hub("Windlass",pit+SZ*1.18f),box);
        spool.Animate=(p,t)=>p.Node.Basis=new Basis(side,Math.Min(t,hit)*11.81f);
        for(int i=-4;i<=4;i++){
            var at=spool.Origin+side*(i*.24f);
            var ring=On(f.Add("Winding",Shape.Torus,at,.63f,.63f,i%2==0?trim:black,Surface.Bronze,Aim(side)),spool);
            ring.Thickness=.33f;ring.Natural=true;
            On(f.Ovoid("Catch",at+SZ*.36f,side,.12f,.23f,embers,Surface.Plain),spool);
        }
        HcBurst(c,c.Centre+Vector3.Up*.83f,hit,1.41f,13);
        Brief(f.Light("Latch",pit+SZ*1.12f+near,.93f,embers,Surface.Starburst,1.62f),hit,.31f);
        Brief(f.Floor("Crushed seal",SZ*.13f,3.37f,pyre,Surface.Fracture,.92f),hit,.69f,.26f);
        return .49f;
    }
}
