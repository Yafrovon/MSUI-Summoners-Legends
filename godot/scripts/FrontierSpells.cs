using Arpg.Client.Vfx;
using Godot;
using static Arpg.Client.Vfx.VfxBuild;
namespace ScrollsAndSlots;

public partial class Valley
{
    void CollapseMine(VfxNode fx,VfxPalette p,float h,float d){
        Vector3 Pendulum(float t)=>new(MathF.Sin(5.8f*t)*1.21f,2.28f+.77f*Arch(t),.44f);
        Flight(fx,p,Pendulum,0,.4f*d,.88f);
        for(int j=-1;j<=1;j++){
            float x=j*1.05f;
            var mark=new Vector3(x,.1f,.28f-MathF.Abs(x)*.48f);
            var top=mark+Up*(3.5f+.76f*MathF.Abs(x));
            float end=h+MathF.Abs(x)*.103f*d;
            Lightning(fx,p,Pendulum(.64f),top,.058f,.18f*d,.24f*d,2,1);
            var beam=Instance(Basalt(),SolidMaterial(0,new("55301c"),p.Mid,.6f),top,new(.59f,1.17f,.58f));
            fx.Add(beam,.21f*d,end-.13f*d,animate:(part,t)=>{
                beam.Position=top.Lerp(mark,Mathf.Min(1,1.43f*t*t));
                beam.Scale=part.BaseScale*Mathf.Min(1,(1-t)*7);
                beam.Rotation=new(.45f+t*2.6f,1,x*t);
            });
            Flame(fx,p,mark,.8f,end,.27f*d);
            Scatter(fx,p,mark,end,d*.68f,11,true);
        }
        Disc(fx,4,p,1.73f,h,.4f*d,pattern:2);
    }
    void FaultRidge(VfxNode fx,VfxPalette p,float h,float d){
        for(int j=-1;j<=1;j+=2){
            float side=j;
            float start=j<0?0:.13f*d;
            Trail(fx,p,t=>new(side*(1.83f-.69f*t),3*(1-t*t),.7f),start,.28f*d,.38f);
            var at=new Vector3(side*1.14f,.07f,.7f);
            Scatter(fx,p,at,start+.28f*d,d,11,true);
            for(int i=0;i<5;i++){
                float run=i*.25f;
                var basePoint=new Vector3(side*(1.42f-run),0,1.07f-2.04f*run);
                var slab=Instance(Basalt(),SolidMaterial(0,new("473225"),p.Mid,.56f),basePoint,new(.52f,.88f+run*.6f,.46f));
                fx.Add(slab,(.26f+.067f*i)*d,.4f*d,animate:(part,t)=>{
                    slab.Scale=part.BaseScale*Arch(t);
                    slab.Position=basePoint+new Vector3(-side*t*.39f,.58f*Arch(t),0);
                    slab.Rotation=new(.31f,run,-side*(.62f-1.7f*t));
                });
            }
        }
        Shockwave(fx,p,2.09f,h,.41f*d);
    }
    static void VenomWeb(VfxNode fx,VfxPalette p,float h,float d){
        var hub=Up*3.22f;
        for(int j=0;j<7;j++){
            float a=j*Mathf.Tau/7;
            var knot=Orbit(a,1.62f,2.32f+.32f*Mathf.Cos(2*a));
            Trail(fx,p,t=>hub.Lerp(knot,t)-Up*.18f*Arch(t),.02f*d,.61f*d,.045f,1.7f);
            Trail(fx,p,t=>Orbit(a+t*Mathf.Tau/7,1.62f-.26f*Arch(t),2.32f+.32f*Mathf.Cos(2*(a+t*Mathf.Tau/7))-.31f*Arch(t)),.12f*d,.54f*d,.05f,1.6f);
            var point=Orbit(a,1.02f,.07f);
            float delay=d*(.24f+.035f*(j*3%7));
            Glow(fx,p,knot,.63f,.15f*d,delay,.92f);
            Flight(fx,p,t=>knot.Lerp(point,t*t),delay,.26f*d,.56f);
            Flame(fx,p,point,.59f,delay+.26f*d,.24f*d);
        }
        Disc(fx,4,p,1.62f,h-.07f*d,.49f*d,pattern:4,spin:-.5f);
    }
    static void Shackles(VfxNode fx,VfxPalette p,float h,float d){
        int count=VfxQuality.High?8:5;
        for(int j=0;j<3;j++){
            float a=j*Mathf.Tau/3;
            for(int i=0;i<count;i++){
                float k=(i+1f)/count;
                var link=Instance(Link,SolidMaterial(0,new("492529"),p.Mid,1.34f),Vector3.Zero,new(.63f,.61f,.37f));
                link.Rotation=new(i%2*Mathf.Pi/2,-a,-.72f);
                fx.Add(link,d*(.05f+.2f*k),d*(.82f-.2f*k),animate:(part,t)=>{
                    link.Position=Orbit(a-.31f*Arch(t),2.35f-2.08f*k,(1.15f*k+.74f*Mathf.Sin(k*Mathf.Pi))*Mathf.Min(1,t*2));
                    link.Scale=part.BaseScale*Mathf.Min(1,5*Arch(t));
                });
            }
            var tooth=Instance(Cone,SolidMaterial(1,p.Mid,p.Light,1.31f),Vector3.Zero,new(.24f,1.2f,.24f));
            fx.Add(tooth,.31f*d,.48f*d,animate:(part,t)=>{
                tooth.Position=Orbit(a,1.27f-.84f*Arch(t),1.37f);
                tooth.Rotation=new(0,-a,1.56f);tooth.Scale=part.BaseScale*Arch(t);
            });
        }
        Shell(fx,p,Up*1.25f,.77f,h,.29f*d);
        Disc(fx,4,p,1.95f,.02f*d,.8f*d,pattern:0);
    }
    static void FoldNight(VfxNode fx,VfxPalette p,float h,float d){
        for(int j=-1;j<=1;j+=2){
            float s=j;
            for(int i=0;i<5;i++){
                float k=i*.25f;
                Vector3 Wing(float t)=>new(s*(2.6f-.97f*k)*MathF.Pow(Arch(t),.72f),.85f+(2.45f-2.12f*k)*Arch(t),.68f-1.45f*Arch(t));
                Trail(fx,p,Wing,.028f*i*d,h-.028f*i*d,.235f,.56f,1.07f);
            }
        }
        var eclipse=Instance(Ball,SolidMaterial(0,new("10031c"),p.Cool,.07f),Up*1.21f,Vector3.One);
        fx.Add(eclipse,.35f*d,.54f*d,animate:(_,t)=>eclipse.Scale=Vector3.One*Mathf.Max(.003f,Arch(t)*1.04f));
        for(int i=0;i<2;i++){
            float a=i*Mathf.Pi;
            Trail(fx,p,t=>Up*1.21f+Orbit(a+4.8f*t,Arch(t)*1.15f).Rotated(Vector3.Right,1.33f),.35f*d,.54f*d,.14f,.47f);
        }
        Cut(fx,p,h,.33f*d,.04f,.23f,2.23f);
    }
    static void Moonstring(VfxNode fx,VfxPalette p,Vector3 from,float h,float d){
        var delta=(Up-from).Normalized();
        var bow=from+delta*1.03f;
        Trail(fx,p,t=>bow+Up*(t*3-1.5f)+delta*.69f*Arch(t),.02f*d,.55f*d,.135f,2);
        for(int j=-1;j<=1;j+=2){
            float s=j;
            Trail(fx,p,t=>bow+Up*s*1.5f*(1-t)-delta*.97f*t,.06f*d,.34f*d,.048f,2);
            Star(fx,p,bow+Up*s*1.5f,.04f*d,.43f*d,.69f);
        }
        for(int i=-1;i<=1;i++){
            float lane=i;
            Flight(fx,p,t=>from.Lerp(Up,t)+new Vector3(0,lane*1.21f,.62f*lane)*Arch(t),.31f*d,h-.31f*d+.044f*d*i,.75f,true);
            Trail(fx,p,t=>Up+delta*t*1.88f+Up*lane*t*.74f,h+.044f*d*i,.23f*d,.093f);
        }
        Star(fx,p,Up,h,.39f*d,1.18f);
    }
    static void Harvest(VfxNode fx,VfxPalette p,Vector3 from,float h,float d){
        for(int j=0;j<4;j++){
            float a=j*1.57f;
            Vector3 Vine(float t)=>Orbit(a+t*2.9f,(1-t*t)*1.49f,.06f+1.77f*t+Arch(t)*.52f);
            Trail(fx,p,Vine,.03f*j*d,h-.03f*j*d,.14f,1.31f);
            for(int i=1;i<=3;i++){
                float k=i*.23f;
                var thorn=Instance(Cone,SolidMaterial(0,new("312712"),p.Mid,.81f),Vine(k),new(.16f,.71f,.16f));
                thorn.Rotation=new(0,-a-k*2.9f,.95f);
                fx.Add(thorn,k*.4f*d,.56f*d,animate:(part,t)=>thorn.Scale=part.BaseScale*Arch(t));
            }
            var seed=Vine(1);
            Flight(fx,p,t=>seed.Lerp(from,t)+Orbit(a+5*t,.93f*Arch(t),.55f*Arch(t)),h,.37f*d,.53f);
        }
        Star(fx,p,from,.78f*d,.22f*d,.93f);
    }
    static void Stampede(VfxNode fx,VfxPalette p,Vector3 origin,float h,float d){
        var axis=origin.Normalized();
        var cross=axis.Cross(Up);
        for(int j=-1;j<=1;j++){
            float lane=j;
            float offset=Mathf.Abs(lane)*.076f*d;
            Vector3 Track(float t)=>origin.Lerp(-axis*1.66f,t)+cross*lane*(1.14f-.47f*t)+Up*(.1f+Mathf.Abs(Mathf.Sin(t*9.42f))*.68f);
            Trail(fx,p,Track,offset,h+.04f*d,.29f,.38f);
            for(int i=0;i<3;i++){
                var step=Track(i/3f);
                Flame(fx,p,step,.67f,offset+i*h/3,.26f*d);
            }
            Slash(fx,p,1.69f,164,h+offset-.09f*d,.27f*d,2.52f,.18f,.87f+lane*.48f,lane*.51f,lane<0);
        }
        Scatter(fx,p,Up*.18f,h,d,15,true);
    }
    static void Brand(VfxNode fx,VfxPalette p,float h,float d){
        Disc(fx,4,p,1.74f,0,.93f*d,2.14f,0,spin:.28f);
        for(int j=0;j<3;j++){
            float a=j*Mathf.Tau/3;
            Trail(fx,p,t=>Orbit(a,1.67f,.13f).Lerp(Orbit(a+Mathf.Tau/3,1.67f,.13f),t),j*.06f*d,.58f*d,.084f,2);
        }
        for(int i=-3;i<=3;i++){
            float x=i*.43f,start=h+i*.044f*d;
            var point=new Vector3(x,.12f,0);
            Flame(fx,p,point,1.35f-.43f*Mathf.Abs(x),start,.29f*d);
            Trail(fx,p,t=>point+Up*t*(3.85f-1.59f*Mathf.Abs(x)),start,.26f*d,.16f,.88f);
        }
        Star(fx,p,Up*2,h,.35f*d,1.13f);
    }
}
