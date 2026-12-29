using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    float Whiteout(Casting c)
    {
        float hit=c.Contact;
        c.Beats(.33f,.46f,hit+.16f,hit+.93f);
        var f=DrillFloor(c,hit+1);
        var jaw=MoonSocket(f,c,17);
        var forward=W(K9Dir(c));var side=SZ.Cross(forward);
        var cold=new Color("71d9ff");var pearl=new Color("e2fbff");var shade=new Color("3c79a2");
        var a=HcChest(c,c.Marks[0]);var b=HcChest(c,c.Marks[^1]);
        SocketLight(f,jaw,.08f,.969f,cold);
        for(int j=0;j<14;j++){
            var wind=side.Rotated(forward,2.4f*j)*(.53f+.217f*(j%4))+forward*.826f;
            var dust=Brief(f.Light("Inhale",default,.414f,pearl,Surface.Starburst,.96f),.014f+j*.013f,.315f);
            dust.Animate=(p,t)=>p.Node.Position=jaw()+wind.Rotated(forward,4*t)*(1-Math.Clamp(t/.315f,0,1));
        }
        // One leading edge. As the valve closes, the tail chases the front.
        for(int i=0;i<25;i++)foreach(int bank in new[]{-1,1}){
            float u=i/24f;
            float at=.41f+u*(hit-.41f),life=.429f+.25f*u;
            var line=a.Lerp(b,.5f+bank*(.39f+.126f*MathF.Sin(i*2.4f)));
            var drift=bank*side.Rotated(forward,i*2.4f)*(.081f+.41f*u);
            var wind=f.Hub("Crosswind",default);
            wind.Animate=(p,t)=>{
                float v=Math.Clamp((t-at)/life,0,1);
                var edge=line.Lerp(a.Lerp(b,.5f),1-u);
                p.Node.Position=jaw().Lerp(edge,u)+drift.Rotated(forward,v*2.46f)
                    +SZ*(1.12f*MathF.Sin(MathF.PI*u)+.48f*v*v)+forward*(v*1.055f);
            };
            var body=Brief(On(f.Light("Spindrift",default,1.03f+1.78f*u,shade,Surface.Smoke,.58f),wind),at,life,.22f);
            body.Blend=Blend.Alpha;body.GrowTo=1.68f;
            var lit=Brief(On(f.Light("Icy air",SZ*.071f,1.08f+1.76f*u,cold,Surface.Smoke,.49f),wind),at,.87f*life,.21f);
            lit.GrowTo=1.28f;
            var glint=Brief(On(f.Limb("Sleet",default,forward*(.385f+.583f*u),.092f,pearl,Surface.Mint,kind:Shape.Cone),wind),at,.294f,.15f);
            glint.Travel=forward*.93f;
        }
        foreach(int m in c.Marks){
            var point=HcChest(c,m)+HcCam(c)*.516f;
            for(int j=0;j<11;j++){
                // Sharpen the terminal edge as the wide cloud breaks on the armor.
                var spray=side.Rotated(forward,j*2.4f);
                var root=point+spray*.137f;
                var flash=Brief(f.Limb("Broken frost",root,root+spray*(.456f+.25f*(j%3)),.169f,
                    j%2==0?pearl:cold,Surface.Mint,kind:Shape.Cone),hit-.029f+j*.003f,.279f,.245f);
                flash.Travel=spray*(1.045f+.179f*(j%4))+forward*.335f;
            }
            Brief(f.Light("White point",point,2.19f,pearl,Surface.Corona,.94f),hit-.044f,.25f,.27f);
            Brief(f.Floor("Rime",W(Places[m]-c.Centre)+SZ*.097f,2.93f,cold,Surface.Fracture,.86f),hit-.041f,.879f,.25f);
            Brief(f.Light("Salt flare",point,3.28f,pearl,Surface.Starburst,.91f),hit-.047f,.39f,.18f);
            HcLamp(f.Hub("Glare",point),c,cold,3.6f,1.93f,hit-.084f,hit+.357f);
            HcBurst(c,Places[m]+Vector3.Up,hit,.65f,7);
            Kits.Particles(this,116,"impact",2,6,Places[m]+Vector3.Up,c.Clock.Real(hit),c.K,c.Tone);
        }
        Kits.Sound(this,116,"cast",c.Clock.Real(.38f),-14);
        Kits.Sound(this,116,"impact",c.Clock.Real(hit),-11);
        return .46f;
    }
}
