using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    float LastAppeal(Casting c)
    {
        float h=c.Contact;
        c.Beats(.42f,.65f,h+.17f,h+1.08f);
        var f=c.Stage(0,c.Centre);
        var (hand,d,left)=HcFrame(c);
        var near=HcCam(c);var x=SZ.Cross(near);
        var pale=new Color("a6faff");var glow=new Color("14bcff");var dark=new Color("12265b");
        var gold=new Color("d19241");var plate=new Color("3875a6");
        var start=hand+d*.81f+SZ*.19f+near*.63f;
        var chest=HcChest(c,c.Marks[0])+near*.59f;
        var cock=chest-x*2.37f+near*.32f+SZ*.95f;
        // Move away from the other enemy when drawing back the fist.
        float Clearance(Vector3 side)=>Places.Where(kv=>kv.Key!=c.Marks[0]&&kv.Key!=c.Who.Id)
            .Select(kv=>W(kv.Value-c.Centre)).Where(p=>MathF.Abs(p.Dot(near))<3.6f)
            .Select(p=>MathF.Abs(p.Dot(side)+2.37f)).DefaultIfEmpty(10).Min();
        if(Clearance(-x)>Clearance(x)){
            x=-x;cock=chest-x*2.37f+near*.32f+SZ*.95f;
        }
        Vector3 Core(float t){
            float u=Ease(t,.49f,1.18f),s=Ease(t,1.28f,1.69f),r=Ease(t,1.74f,2.13f);
            return start.Lerp(cock,u)+SZ*(1.06f*Crest(u)-.92f*s+.49f*r)
                +x*(2.77f*s-2.08f*r)+near*(2.19f*Crest(u)+.42f*Crest(s));
        }
        HcCharge(f,c,start,dark,pale,.58f);
        var heart=HcTour(f,"Appeal",Core,0,2.31f);
        var sun=On(f.Add("Soul",Shape.Sphere,start,1.45f,1.45f,pale,Surface.Plasma,glow:.73f),heart);
        sun.Segments=24;sun.SpinDegreesPerSecond=182;
        HcGrow(sun,.03f,.39f,2.19f,.14f);
        sun.Sparks=(glow,31,1.39f,.62f);
        HcLamp(heart,c,glow,5.65f,5.4f,.09f,2.29f);
        for(int i=0;i<3;i++){
            var shell=On(f.Light("Vortex",start,2.49f+.42f*i,i==1?glow:dark,i==0?Surface.Corona:Surface.Accretion,.54f),heart);
            shell.SpinDegreesPerSecond=i==1?-221:166;
            HcGrow(shell,.08f*i,.34f,2.14f,.17f);
        }
        HcWake(f,"Backwash",u=>Core(.49f+.76f*u),.49f,.76f,21,1.21f,glow,dark);
        for(int j=0;j<3;j++){
            float phase=j*Mathf.Tau/3;
            Vector3 Loop(float t){
                float a=t*9+phase;
                return Core(t)+(SZ*MathF.Cos(a)+left*MathF.Sin(a))*(.14f+Ease(t,.12f,.56f)*(1-Ease(t,1.87f,2.16f))*1.21f);
            }
            for(int i=0;i<39;i++){
                float at=.18f+i*.051f;
                Brief(f.Streak("Enchantment",Loop(at),Loop(at+.068f),.19f,i%4==0?pale:glow,.9f),at,.18f);
            }
        }
        var fist=On(f.Hub("Wrist roll",start),heart);
        fist.Animate=(p,t)=>p.Node.Basis=new Basis(near,-.47f+1.66f*Ease(t,1.27f,1.7f)-.89f*Ease(t,1.71f,2.07f));
        // Each piece travels through the luminous shell on both passes.
        Piece Socket(Vector3 at,int order){
            var segment=On(f.Hub("Forged from the core",start+at),fist);
            float go=.64f+order*.048f;
            segment.Animate=(p,t)=>{
                float k=Ease(t,go,go+.24f)*(1-Ease(t,1.8f+.023f*order,2.035f+.017f*order));
                p.Node.Position=at*k+near*(.42f*Crest(k));
                p.Node.Basis=new Basis(SZ,(1-k)*1.64f).Scaled(Vector3.One*Math.Max(.0001f,k));
                p.Node.Visible=k>.004f;
            };
            return segment;
        }
        for(int j=0;j<3;j++){
            var cuff=Socket(-SZ*(.46f+.39f*j),j);
            Rim(f,cuff,Vector3.Zero,SZ,1.38f+.17f*j,.24f,j==1?plate:gold,10);
            var ring=On(f.Add("Cuff",Shape.Cylinder,cuff.Origin,1.21f+.16f*j,.42f,dark,Surface.Carving),cuff);
            ring.Natural=true;
        }
        for(int j=0;j<4;j++){
            var joint=Socket(x*((j-1.5f)*.46f)+SZ*.06f,3+j);
            Vane(f,joint,"Metacarpal",[-SZ*.54f,Vector3.Zero,SZ*.54f],near,.28f,plate,Surface.Bronze);
            Rim(f,joint,SZ*.4f,near,.51f,.27f,gold,8);
            var finger=On(f.Hub("Finger",joint.Origin+SZ*.51f),joint);
            float at=1.05f+.031f*j;
            finger.Animate=(p,t)=>p.Node.Basis=new Basis(x,-1.63f*Ease(t,at,at+.19f));
            Vane(f,finger,"Iron finger",[Vector3.Zero,SZ*.49f,SZ*.72f+near*.17f,SZ*.76f+near*.61f],x,.224f,plate,Surface.Carving);
            Rim(f,finger,SZ*.39f,SZ,.44f,.23f,gold,8);
        }
        var thumb=Socket(x*.76f+near*.34f,7);
        Vane(f,thumb,"Thumb",[Vector3.Zero,near*.44f,near*.54f-x*.76f+SZ*.15f],SZ,.26f,gold,Surface.Bronze);
        HcWake(f,"Backhand",u=>Core(1.28f+u*.48f),1.28f,.48f,13,.83f,pale,dark);
        HcBurst(c,HcWorld(c.Marks[0]),h,1.42f,14);
        for(int j=0;j<11;j++){
            var v=(x*MathF.Cos(j*.571f)+SZ*MathF.Sin(j*.571f));
            var spark=Brief(f.Streak("Contact",chest+near*.85f+v*.44f,chest+near*.86f+v*1.54f,.32f,pale,.96f),h,.24f);
            spark.Travel=v*1.12f;
        }
        Brief(f.Floor("Seal",SZ*.09f,3.87f,glow,Surface.Sundial,.89f),h,.96f,.26f);
        var end=Core(2.15f);
        Brief(f.Light("Breaking core",end,3.27f,glow,Surface.Corona,.96f),2.065f,.32f,.32f).GrowTo=1.44f;
        for(int j=0;j<16;j++){
            var r=x.Rotated(SZ,j*2.4f)+SZ*(.53f*MathF.Sin(j*4));
            var mist=Brief(f.Light("Quench",end,1.23f,j%2==0?glow:dark,Surface.Smoke,.73f),2.12f,.5f,.18f);
            mist.Blend=Blend.Alpha;
            mist.Travel=r*(1.11f+j%4*.34f);mist.GrowTo=1.92f;
            Brief(f.Streak("Spray",end+r*.35f,end+r*1.39f,.2f,pale,.92f),2.14f,.19f).Travel=r*.78f;
        }
        return .49f;
    }
}
