using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    static string wellDrawing="";
    // Sunwell boils in one open space. A jet reaches every ally, but each
    // actual removal makes its own little dark inclusion evaporate.
    float Sunwell(Casting c,string drawing,IReadOnlyDictionary<int,int>? removed)
    {
        float hit=c.Contact,start=hit-1.46f;
        c.Beats(start+.44f,hit-.65f,hit+.21f,hit+.99f);
        var site=K9Open(c.Centre,1.68f,K9Dir(c));
        var f=c.Stage(start,site);
        var indigo=Rgb(.062f,.14f,.37f);var azure=Rgb(.062f,.56f,.84f);var amber=Rgb(.97f,.72f,.21f);
        Ground(f,Vector3.Zero,3.46f,indigo,azure,true,2.39f);
        var fountain=f.Hub("Solar well",SZ*.37f);
        fountain.Animate=(p,t)=>{
            p.Node.Basis=new Basis(SZ,t*1.51f)*new Basis(SX,Mathf.Pi*.5f).Scaled(new(1,1,.46f));
            p.Node.Position+=SZ*(.19f*MathF.Sin(t*5)-2.04f*Mathf.SmoothStep(1.72f,2.18f,t));
        };
        DrawForms(f,fountain,drawing,SY,SX,indigo,azure,amber,.36f,1.46f,2.34f,.94f);
        var peak=SZ*1.67f;
        for(int j=0;j<14;j++){
            float a=j*2.39996f;
            var r=SX*MathF.Cos(a)+SY*MathF.Sin(a);
            var spout=f.Limb("Hot spring",r*.52f+SZ*.16f,peak+r*.21f,.146f,azure,Surface.Plasma,kind:Shape.Cone);
            HcGrow(spout,.22f+j*.031f,.36f,1.73f,.27f);
            var light=Brief(f.Light("Gilded steam",peak+r*.24f,.67f,amber,Surface.Smoke,.64f),.56f+j*.042f,.67f,.32f);
            light.Travel=SZ*.72f+r*.39f;
        }
        HcLamp(f.Hub("Solar heart",peak),c,amber,3.52f,2.31f,.46f,1.94f);
        foreach(int m in c.Marks){
            var target=W(Places[m]-site)+SZ*.91f;
            var arc=HcBend(peak,target,SZ*1.01f);
            var carrier=HcRide(f,"Boiling bead",arc,0,.86f,.6f);
            HcGrow(On(f.Ovoid("Water",peak,SZ,.32f,.44f,azure,Surface.Mint),carrier),.69f,.15f,1.5f);
            HcWake(f,"Sunlit spray",arc,.86f,.6f,16,.59f,amber,indigo);
            int count=removed!=null&&removed.TryGetValue(m,out int n)?Math.Clamp(n,0,2):0;
            Brief(f.Light("Restoration",target,2.07f+.52f*count,azure,Surface.Corona,.88f),1.42f,.54f,.15f);
            for(int j=0;j<count;j++){
                var p=target+HcCam(c).Cross(SZ)*(j==0?.74f:-.74f);
                var impurity=f.Ovoid("Scalded impurity",p,SZ,.49f,.62f,indigo,Surface.Masonry);
                Brief(impurity,1.23f+j*.1f,.48f);
                impurity.Travel=SZ*1.53f;
                var gold=Brief(f.Light("Evaporation",p+SZ*1.5f,1.89f,amber,Surface.Starburst,.98f),1.63f+j*.1f,.52f,.16f);
                gold.Sparks=(amber,14,1.07f,.72f);
            }
        }
        return start+.86f;
    }

    float PaleBreath(Casting c,string drawing)
    {
        float hit=c.Contact,start=hit-.98f;
        c.Beats(start+.26f,hit-.59f,hit+.16f,hit+.93f);
        var f=c.Stage(start,c.Centre);
        var (hand,forward,side)=HcFrame(c);
        var near=HcCam(c);
        var mouth=hand+forward*1.26f+SZ*.29f;
        var blue=Rgb(.067f,.19f,.43f);var mist=Rgb(.26f,.65f,.84f);var salt=Rgb(.71f,.89f,.96f);
        HcCharge(f,c,mouth,mist,salt,.38f);
        foreach(int m in c.Marks){
            var gap=HcChest(c,m);
            var course=HcBend(mouth,gap,SZ*.24f);
            var hub=HcRide(f,"Frost rill",course,0,.41f,.57f);
            DrawForms(f,hub,drawing,near,SZ.Cross(near),blue,mist,salt,.4f,.98f,1.12f,.65f);
            HcWake(f,"Freezing fog",course,.41f,.57f,22,.86f,mist,blue);
            for(int j=0;j<18;j++){
                float u=j/18f;
                var p=course(u);
                var q=course(u+.061f);
                var drift=side*(.52f*MathF.Sin(j*1.42f))+SZ*(.49f*MathF.Cos(j*1.48f));
                var rime=f.Limb("Hoar",p+drift*u,q+drift*(u+.061f),.13f+.33f*u,mist,Surface.Mint,kind:Shape.Cone);
                Brief(rime,.37f+u*.57f,.38f,.19f);
                rime.Travel=forward*.51f;
                var cloud=Brief(f.Light("Vapour",p,.69f+u*1.03f,salt,Surface.Smoke,.54f),.46f+u*.57f,.56f,.16f);
                cloud.Travel=drift*.84f+SZ*.21f;
            }
            var foot=W(Places[m]-c.Centre)+SZ*.108f;
            Brief(f.Floor("Rime",foot,2.87f,mist,Surface.Fracture,.94f),.91f,.89f,.24f);
            Brief(f.Light("Sublimation",gap,2.41f,salt,Surface.Starburst,.84f),.953f,.37f,.14f);
            HcLamp(hub,c,mist,3.82f,1.72f,.21f,1.21f);
            HcBurst(c,Places[m]+Vector3.Up,hit,.65f,7);
            Kits.Particles(this,116,"impact",2,6,Places[m]+Vector3.Up,c.Clock.Real(hit),c.K,c.Tone);
        }
        Kits.Sound(this,116,"cast",c.Clock.Real(start+.31f),-14);
        Kits.Sound(this,116,"impact",c.Clock.Real(hit),-11);
        return start+.41f;
    }
}
