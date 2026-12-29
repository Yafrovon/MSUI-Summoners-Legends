using Godot;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;
public partial class Valley
{
    float RotorRush(Casting c)
    {
        float hit=c.Contact,again=hit+.28f;
        c.Beats(.37f,.55f,again+.09f,hit+.83f);
        var (hand,d,left)=HcFrame(c);
        var f=c.Stage(0,c.Centre);
        var iron=new Color("343139");var gold=new Color("d67828");var hot=new Color("ffda88");
        var chest=HcChest(c,c.Marks[0]);
        var near=HcCam(c);
        var cross=SZ.Cross(near);
        var hub=hand+d*.43f;
        Vector3 Rotor(float t){
            if(t<hit)return HcBend(hub,chest,left*1.65f+SZ*.6f)(Mathf.SmoothStep(.36f,hit+.004f,t));
            if(t<again){
                float u=(t-hit)/.28f;
                return chest+MathF.Sin(MathF.PI*u)*(d*1.12f+SZ*1.21f)+cross*MathF.Sin(MathF.Tau*u)*.68f;
            }
            return HcBend(chest,hub,-left*1.26f+SZ*.54f)(Mathf.SmoothStep(again,again+.39f,t))
                -d*.58f*Mathf.SmoothStep(again+.39f,again+.58f,t);
        }
        HcCharge(f,c,hub,gold,hot,.39f);
        var wheel=HcTour(f,"Reversing impeller",Rotor,0,again+.59f);
        // The same heated chuck ejects and catches the drive spindle.
        foreach(float at in new[]{0f,again+.26f}){
            var chuck=Brief(f.Add("Drive socket",Shape.Torus,hub,1.52f,1.52f,hot,Surface.Bronze,Aim(near)),at,.48f,.12f);
            chuck.Thickness=.18f;chuck.Segments=12;
            var weld=Brief(f.Light("Clutch sparks",hub+near*.13f,2.06f,hot,Surface.Flame,.87f),at,.53f,.09f);
            weld.Sparks=(gold,21,1.28f,.61f);
        }
        wheel.Animate=(p,t)=>{
            float flip=Mathf.SmoothStep(hit-.06f,again+.03f,t);
            p.Node.Basis=HcTurnTo(SZ,(near+SZ*.47f).Normalized())*new Basis(SX,.58f-flip*1.4f)*new Basis(SZ,18*t+4*t*t);
            p.Node.Scale=Vector3.One*Math.Max(.001f,Mathf.SmoothStep(.09f,.38f,t)*(1-Mathf.SmoothStep(again+.41f,again+.59f,t)));
        };
        On(f.Ovoid("Axle",hub,SZ,.85f,.57f,iron,Surface.Carving),wheel).Natural=true;
        var lip=On(f.Add("Brass rim",Shape.Torus,hub+SZ*.16f,.93f,.93f,gold,Surface.Bronze),wheel);
        lip.Natural=true;lip.Thickness=.21f;
        for(int j=0;j<6;j++){
            var r=SX.Rotated(SZ,j*MathF.Tau/6);
            var q=SZ.Cross(r);
            Forged(f,wheel,"Swept blade",[r*.26f,r*.66f,r*.96f+q*.13f,r*1.24f+q*.64f],SZ,'K',.26f,j%2==0?gold:iron,Surface.Bronze);
            Forged(f,wheel,"Bevel",[r*.52f-q*.17f+SZ*.12f,r*1.12f+SZ*.13f,r*1.24f+q*.64f],SZ,'V',.095f,hot,Surface.Ivory);
            var spark=On(f.Light("Burning tip",hub+r*1.22f+q*.45f,.38f,hot,Surface.Spark,.82f),wheel);
            spark.Sparks=(gold,8,.96f,.68f);
        }
        HcWake(f,"Exhaust",u=>Rotor(.39f+u*(hit-.39f)),.39f,hit-.39f,15,.67f,hot,iron);
        HcLamp(wheel,c,gold,3.88f,2.19f,.29f,again+.43f);
        foreach(float t in new[]{hit,again}){
            var travel=t==hit?d:-d;
            var skid=Brief(f.Floor("Furrow",travel*.44f+SZ*.07f,2.43f,gold,Surface.Fracture,.94f),t,.49f,.17f);
            skid.Travel=travel*.62f;
            HcBurst(c,Places[c.Marks[0]]+Vector3.Up*.73f,t,.73f,6);
        }
        return .36f;
    }

    float StripRivets(Casting c)
    {
        float hit=c.Contact;
        c.Beats(.43f,.68f,hit+.14f,hit+.82f);
        var f=c.Stage(0,c.Centre);
        var (hand,d,left)=HcFrame(c);
        var dark=new Color("302936");var brass=new Color("c07739");var steel=new Color("8196ac");var blue=new Color("80f8ff");
        var near=HcCam(c);var across=SZ.Cross(near);
        var chest=HcChest(c,c.Marks[0]);var grip=chest-d*.56f;
        HcCharge(f,c,hand,steel,blue,.28f);
        Brief(f.Light("Ward source",grip,2.1f,blue,Surface.Spark,.81f),.09f,.54f,.16f);
        var shear=grip+SZ*1.55f-d*1.26f;
        var torn=Brief(f.Light("Sheared ward",shear,2.52f,blue,Surface.Starburst,.94f),.84f,.42f,.1f);
        torn.Sparks=(blue,22,2.36f,.78f);
        for(int k=0;k<7;k++){
            var ray=across.Rotated(near,k*MathF.Tau/7);
            var chip=Brief(f.Limb("Ward shard",shear,shear+ray*.56f,.19f,blue,Surface.Mint,kind:Shape.Cone),.92f,.39f,.12f);
            chip.Travel=ray*1.31f-SZ*.71f;
        }
        var plate=f.Hub("Ward",grip);
        plate.Animate=(p,t)=>{
            float u=Mathf.SmoothStep(.72f,hit,t);
            p.Node.Position=grip+SZ*(u*1.63f)-d*(u*1.37f);
            p.Node.Basis=new Basis(across,u*1.39f);
            p.Node.Scale=Vector3.One*Math.Max(.001f,Mathf.SmoothStep(.19f,.45f,t)*(1-Mathf.SmoothStep(.9f,hit+.039f,t)));
        };
        On(f.Ovoid("Shield plate",grip,near,1.72f,.24f,steel,Surface.Mint),plate);
        var ring=On(f.Add("Gasket",Shape.Torus,grip+near*.16f,1.7f,1.7f,brass,Surface.Bronze,Aim(near)),plate);
        ring.Natural=true;ring.Thickness=.19f;ring.Segments=8;
        Vector3 Ram(float t)=>hand.Lerp(grip,Mathf.SmoothStep(.2f,.63f,t))-
            d*(1.42f*Mathf.SmoothStep(.7f,.94f,t)-1.95f*Mathf.SmoothStep(.94f,hit,t))-
            (chest-hand)*Mathf.SmoothStep(hit+.11f,hit+.59f,t);
        for(int k=0;k<6;k++){
            float a=k/6f;
            var tube=f.Hub("Telescoping cylinder",hand);
            tube.Animate=(p,t)=>{
                var delta=Ram(t)-hand;
                p.Node.Position=hand+delta*a;
                p.Node.Basis=HcTurnTo(SZ,d).ScaledLocal(new(1,1,Math.Max(.001f,delta.Length()/6)));
                p.Node.Visible=t>.14f&&t<hit+.59f;
            };
            Forged(f,tube,"Piston sleeve",[Vector3.Zero,SZ*.59f,SZ*1.07f],SX,'J',.32f-a*.19f,k%2==0?dark:brass,Surface.Bronze);
        }
        var head=HcTour(f,"Puller",Ram,0,hit+.62f);
        HcLamp(head,c,blue,3.8f,1.9f,.44f,hit+.28f);
        foreach(int side in new[]{-1,1}){
            var claw=On(f.Hub("Clamp",hand),head);
            claw.Animate=(p,t)=>{
                float fold=Mathf.SmoothStep(.54f,.71f,t)-Mathf.SmoothStep(hit+.02f,hit+.25f,t);
                p.Node.Basis=new Basis(left,side*fold*.47f);
                p.Node.Scale=Vector3.One*Math.Max(.001f,Mathf.SmoothStep(.14f,.34f,t)*(1-Mathf.SmoothStep(hit+.29f,hit+.55f,t)));
            };
            var q=SZ*side;
            Forged(f,claw,"Talon",[-d*.61f,q*.81f-d*.35f,q*1.14f+d*.68f,q*.62f+d*.87f],left,'K',.19f,steel,Surface.Carving);
            Forged(f,claw,"Copper edge",[-d*.47f,q*.73f,q*1.18f+d*.65f],left,'V',.091f,brass,Surface.Bronze);
        }
        for(int j=0;j<8;j++){
            var r=across.Rotated(near,MathF.Tau*j/8);
            var from=grip+near*.27f+r*.62f;
            var to=near*(1.46f+.61f*MathF.Cos(j*4))+across*((j-3.5f)*.77f)+SZ*.12f;
            var flight=HcLob(from,to,1.24f+.65f*MathF.Sin(j*5));
            var bolt=HcRide(f,"Rivet",flight,0,.73f,.55f+.048f*j);
            HcSpin(bolt,near,12+j);
            var cap=On(f.Ovoid("Cap",from,near,.29f,.21f,brass,Surface.Bronze),bolt);
            bolt.Path.Add(to+r*.27f-SZ*.35f);bolt.PathAt.Add(1.46f+.048f*j);
            cap.Natural=true;HcGrow(cap,.33f,.12f,1.91f);
            var glint=On(f.Light("Glint",from,.61f,blue,Surface.Spark,.82f),bolt);
            Brief(glint,.73f,.49f);glint.Sparks=(blue,4,.74f,.57f);
        }
        HcWake(f,"Pressure",u=>hand.Lerp(grip,u),.24f,.41f,11,.46f,blue,dark);
        HcBurst(c,Places[c.Marks[0]]+Vector3.Up,hit,.88f,9);
        return .22f;
    }
}
