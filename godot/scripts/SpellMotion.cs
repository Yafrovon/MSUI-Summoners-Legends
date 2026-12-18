using Arpg.Client.Vfx;
using Godot;
using War;
using static Arpg.Client.Vfx.VfxBuild;
namespace ScrollsAndSlots;

public partial class Valley
{
    // Build the swept path once. The shader moves a hot core and fading
    // filaments along it without rebuilding geometry each rendered frame.
    static Vector3 Orbit(float angle,float radius,float height=0)=>new(MathF.Cos(angle)*radius,height,MathF.Sin(angle)*radius);
    static float Arch(float t)=>4*t*(1-t);
    static readonly Vector3 Up=Vector3.Up;
    static void Trail(VfxNode fx,VfxPalette pal,Func<float,Vector3> path,float delay,float length,float width,float tail=.46f,float power=1,float roll=0){
        const int steps=32;
        var mesh=new ImmediateMesh();
        mesh.SurfaceBegin(Mesh.PrimitiveType.TriangleStrip);
        var eye=new Vector3(0,.49f,.87f);
        for(int i=0;i<=steps;i++){
            float t=i/(float)steps;
            var at=path(t);
            var direction=(path(Math.Min(1,t+.01f))-path(Math.Max(0,t-.01f))).Normalized();
            var side=direction.Cross(eye);
            if(side.LengthSquared()<.0001f)side=Vector3.Right;
            side=side.Normalized()*width;
            if(roll!=0&&direction.LengthSquared()>.9f)side=side.Rotated(direction,roll);
            mesh.SurfaceSetUV(new(t,0));mesh.SurfaceAddVertex(at-side);
            mesh.SurfaceSetUV(new(t,1));mesh.SurfaceAddVertex(at+side);
        }
        mesh.SurfaceEnd();
        var mat=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/spell_trail.gdshader")};
        mat.SetShaderParameter("core",pal.Hot);mat.SetShaderParameter("body",pal.Mid);
        mat.SetShaderParameter("edge",pal.Cool);mat.SetShaderParameter("tail",tail);
        mat.SetShaderParameter("power",power);mat.SetShaderParameter("seed",fx.PartCount*2.4f);
        fx.Add(Instance(mesh,mat,Vector3.Zero,Vector3.One),delay,length*(1+tail),mat);
    }
    static void Flash(VfxNode fx,VfxPalette pal,Vector3 at,float start,float life,float strength){
        var lamp=new OmniLight3D{OmniRange=4.6f,LightColor=pal.Mid,Position=at,LightEnergy=0};
        fx.Add(lamp,start,life,animate:(_,t)=>lamp.LightEnergy=strength*Arch(t)*(1-t));
    }
    static void Gather(VfxNode fx,VfxPalette p,Vector3 at,float start,float life,int count,float radius,float rise){
        for(int j=0;j<count;j++){
            float phi=j*Mathf.Tau/count;
            int parity=j%2;
            Vector3 Path(float t)=>at+Orbit(phi+t*2.35f,radius*(1-t),rise*(1-t)*(parity==0?1:.68f));
            float d=parity*.1f*life;
            Trail(fx,p,Path,start+d,life-d,.105f,.51f);
        }
        Glow(fx,p,at,1.72f,start,life*1.1f,2.1f,(a,t)=>a.Node.Scale=a.BaseScale*(.17f+t));
    }
    static void Flight(VfxNode fx,VfxPalette p,Func<float,Vector3> path,float start,float life,float size,bool prism=false){
        Trail(fx,p,path,start,life,size*.4f,.54f,1.23f);
        var tip=Instance(prism?Cone:Ball,SolidMaterial(1,p.Light,p.Hot,1.7f),path(0),
            (prism?new Vector3(.12f,1.22f,.12f):new Vector3(.145f,.145f,.145f))*size);
        fx.Add(tip,start,life,animate:(part,t)=>{
            tip.Position=path(t);
            if(prism){
                var v=(path(Math.Min(1,t+.01f))-path(Math.Max(0,t-.01f))).Normalized();
                if(v.LengthSquared()>.9f)tip.Quaternion=new Quaternion(Up,v);
            }
        });
        Glow(fx,p,path(0),size*1.7f,start,life,2.6f,(a,t)=>a.Node.Position=path(t));
    }
    static void Ripples(VfxNode fx,VfxPalette pal,float hit,float d,bool rising){
        for(int i=0;i<3;i++){
            float t0=.04f+i*.086f;
            Shockwave(fx,pal,1.36f-i*.12f,t0*d,d*.53f,2.3f,.08f);
            float phi=i*2.0944f;
            Trail(fx,pal,t=>Orbit(phi+5.9f*t,.99f-.3f*t,.12f+2.35f*t),d*t0,d*.55f,.11f,.5f);
        }
        if(!rising)return;
        for(int j=0;j<11;j++){
            float phi=2.4f*j;
            var at=Orbit(phi,.43f+j%4*.2f,.12f);
            float h=1.5f+j%5*.29f;
            Vector3 Path(float t)=>at+Up*(t*h);
            Flight(fx,pal,Path,d*(j%5)*.055f,d*.48f,.26f);
        }
        Shell(fx,pal,Up,1.14f,hit,d*.4f,1.25f);
    }
    static void Star(VfxNode fx,VfxPalette p,Vector3 at,float start,float life,float size){
        Glow(fx,p,at,size*1.7f,start,life,2.8f);
        for(int i=0;i<2;i++){
            Vector3 r=(i==0?Up:Vector3.Right*.75f)*size;
            var part=Beam(fx,p,r.Length()*2,.1f*size,start,life,3.25f);
            part.Node.Position=at-r;
            part.Node.Basis=Basis.LookingAt(r.Normalized(),Vector3.Back).ScaledLocal(part.BaseScale);
        }
    }
    static void Scatter(VfxNode fx,VfxPalette pal,Vector3 at,float hit,float duration,int count,bool debris=false){
        Particles(fx,pal,new Burst{Amount=count,Direction=Up,Spread=debris?70:135,VelocityMax=debris?7:5,
            VelocityMin=2,Gravity=debris?13:3,Lifetime=Math.Min(.55f,duration*.55f),Size=.16f,Shape=1,AlignVelocity=true},at,hit);
    }
    static void Cut(VfxNode fx,VfxPalette p,float delay,float life,float angle,float offset=0,float radius=1.42f){
        var along=new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),-.4f)*radius;
        Vector3 Path(float t)=>Up*(1+offset)+along*(t*2-1)+Vector3.Back*(Arch(t)*.67f);
        Trail(fx,p,Path,delay,life,.31f,.8f,1.5f);
        Star(fx,p,Path(.52f),delay+life*.32f,life,.6f);
    }
    ArrayMesh? basalt;
    ArrayMesh Basalt(){
        if(basalt!=null)return basalt;
        using var mesh=new SurfaceTool();
        mesh.Begin(Mesh.PrimitiveType.Triangles);
        void Face(Vector3 a,Vector3 b,Vector3 c){
            var normal=(b-a).Cross(c-a).Normalized();
            mesh.SetNormal(normal.Dot(a)<0?-normal:normal);
            mesh.AddVertex(a);mesh.AddVertex(b);mesh.AddVertex(c);
        }
        Vector3 Corner(int i,bool high){
            i%=6;
            return Orbit(i*Mathf.Tau/6+(high?.34f:0),.43f+.12f*MathF.Cos(5*i),high?.26f+.15f*MathF.Sin(i*4):-.32f);
        }
        for(int i=0;i<6;i++){
            var a=Corner(i,true);var b=Corner(i+1,true);
            var c=Corner(i,false);var e=Corner(i+1,false);
            Face(a,b,new(.12f,.54f,-.11f));Face(c,e,-Up*.52f);
            Face(a,b,c);Face(b,c,e);
        }
        return basalt=mesh.Commit();
    }
    void Stone(VfxNode fx,VfxPalette p,float hit,float d,int count,float scale){
        var mat=SolidMaterial(0,new Color("352333"),p.Mid,.35f);
        for(int i=0;i<count;i++){
            float a=i*Mathf.Tau/count;
            float h=scale*(1.18f+i%3*.55f);
            var at=Orbit(a,scale*.91f);
            var slab=Instance(Basalt(),mat,at,new(.59f,h,.59f));
            slab.Rotation=new(.38f,-a+.5f,.28f);
            fx.Add(slab,hit+(i%3)*.022f*d,.37f*d,animate:(part,t)=>{
                var k=MathF.Pow(Arch(t),.5f);
                slab.Position=at+Up*(h*(k-.55f));
                slab.Scale=part.BaseScale*(.1f+.9f*k);
            });
            Trail(fx,p,t=>at+Up*(t*h)+at*.16f*t,hit,.21f*d,.16f,.63f);
        }
        Disc(fx,4,p,scale*1.96f,hit-.09f*d,d*.57f,3.3f,pattern:2);
        Scatter(fx,p,Up*.1f,hit,d,42,true);
    }
}
