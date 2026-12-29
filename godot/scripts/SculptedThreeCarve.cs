using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Two ways to cut a solid for one cast: a flat outline given thickness, and a turned profile.
// The outline or the profile is always the cast's own.
public partial class Valley
{
    static Piece ThreeSolid(Sculpt f,string name,Vector3 at,List<Vector3> tri,List<Vector2> uv,Color tint,Surface surface,float glow=0)
    {
        var st=new SurfaceTool();st.Begin(Mesh.PrimitiveType.Triangles);
        for(int i=0;i<tri.Count;i+=3){
            var n=(tri[i+2]-tri[i]).Cross(tri[i+1]-tri[i]).Normalized();
            for(int k=0;k<3;k++){st.SetNormal(n);st.SetUV(uv[i+k]);st.AddVertex(tri[i+k]);}
        }
        var p=f.Add(name,Shape.BevelBlock,at,1,1,tint,surface);p.Loft=st.Commit();p.Blend=glow>0?Blend.Additive:Blend.Solid;if(glow>0)p.Alpha=glow;st.Dispose();
        return p;
    }
    // A broken pane with a live skin, for ice and glass: outline in its own plane, bulged faces and a lit rim.
    static Piece ThreePane(Sculpt f,string name,Vector2[] outline,float thick,Func<float,(Vector3 At,Basis Pose)> pose,ShaderMaterial skin,float start,float end)
    {
        int n=outline.Length;Vector2 mid=Vector2.Zero;foreach(var o in outline)mid+=o/n;
        return ThreeLoft(f,name,n*2,8,(u,v,t)=>{
            float q=Math.Clamp(u,0,1)*n;int i=(int)q%n;var rim=outline[i].Lerp(outline[(i+1)%n],q-MathF.Floor(q));
            float fold=1-MathF.Abs(v*2-1),r=Math.Min(1,fold*1.34f);float z=(v<.5f?1:-1)*thick*.5f*(fold>.74f?(1-fold)/.26f:1.12f-.12f*r);
            var (at,b)=pose(t);var p=mid.Lerp(rim,r);return at+b*new Vector3(p.X,p.Y,z);
        },skin,start,end,0,0);
    }
    // Outline points run round the shape in the plane of x and y. The rim is chamfered on both faces.
    static Piece ThreeSlab(Sculpt f,string name,Vector3 at,Vector3 x,Vector3 y,Vector2[] outline,float thick,Color tint,Surface surface,float chamfer=.06f,float glow=0)
    {
        x=x.Normalized();y=y.Normalized();var z=x.Cross(y).Normalized();
        float area=0;for(int i=0;i<outline.Length;i++){var a=outline[i];var b=outline[(i+1)%outline.Length];area+=a.X*b.Y-b.X*a.Y;}
        if(area<0)outline=outline.Reverse().ToArray();
        int n=outline.Length;var inner=new Vector2[n];
        for(int i=0;i<n;i++){
            var p=outline[(i+n-1)%n];var q=outline[i];var r=outline[(i+1)%n];
            var a=(q-p).Normalized();var b=(r-q).Normalized();var m=new Vector2(-a.Y-b.Y,a.X+b.X);
            m=m.LengthSquared()>1e-6f?m.Normalized():new Vector2(-a.Y,a.X);inner[i]=q+m*chamfer;
        }
        var lo=new Vector2(outline.Min(v=>v.X),outline.Min(v=>v.Y));var hi=new Vector2(outline.Max(v=>v.X),outline.Max(v=>v.Y));float span=Math.Max(.01f,Math.Max(hi.X-lo.X,hi.Y-lo.Y));
        var tri=new List<Vector3>();var uv=new List<Vector2>();
        void Put(Vector2 v,float d){tri.Add(x*v.X+y*v.Y+z*d);uv.Add(new((v.X-lo.X)/span,1-(v.Y-lo.Y)/span));}
        float half=thick*.5f,wall=Math.Max(.005f,half-chamfer);
        var faces=Geometry2D.TriangulatePolygon(inner);var shape=inner;
        if(faces.Length==0){faces=Geometry2D.TriangulatePolygon(outline);shape=outline;}
        for(int i=0;i<faces.Length;i+=3){
            Vector2 a=shape[faces[i]],b=shape[faces[i+1]],c=shape[faces[i+2]];if((b-a).Cross(c-a)<0)(b,c)=(c,b);
            Put(a,half);Put(c,half);Put(b,half);Put(a,-half);Put(b,-half);Put(c,-half);
        }
        void Quad(Vector2 a,float da,Vector2 b,float db,Vector2 c,float dc,Vector2 d,float dd){Put(a,da);Put(c,dc);Put(b,db);Put(b,db);Put(c,dc);Put(d,dd);}
        for(int i=0;i<n;i++){
            int j=(i+1)%n;
            Quad(outline[i],-wall,outline[j],-wall,outline[i],wall,outline[j],wall);
            Quad(outline[i],wall,outline[j],wall,shape[i],half,shape[j],half);
            Quad(shape[i],-half,shape[j],-half,outline[i],-wall,outline[j],-wall);
        }
        return ThreeSolid(f,name,at,tri,uv,tint,surface,glow);
    }
    // A profile of (radius, height) turned about an axis, faceted by its number of sides.
    static Piece ThreeSpun(Sculpt f,string name,Vector3 at,Vector3 axis,(float R,float Z)[] profile,int sides,Color tint,Surface surface,float glow=0)
    {
        var turn=HcTurnTo(SZ,axis);var tri=new List<Vector3>();var uv=new List<Vector2>();
        float lo=profile.Min(p=>p.Z),span=Math.Max(.01f,profile.Max(p=>p.Z)-lo);
        void Put(int i,int k){float a=i*MathF.Tau/sides;var p=profile[k];tri.Add(turn*new Vector3(p.R*MathF.Cos(a),p.R*MathF.Sin(a),p.Z));uv.Add(new(3f*i/sides,1-(p.Z-lo)/span));}
        for(int k=0;k+1<profile.Length;k++)for(int i=0;i<sides;i++){
            if(profile[k].R>1e-4f){Put(i,k);Put(i+1,k+1);Put(i+1,k);}
            if(profile[k+1].R>1e-4f){Put(i,k);Put(i,k+1);Put(i+1,k+1);}
        }
        return ThreeSolid(f,name,at,tri,uv,tint,surface,glow);
    }
    static Vector2[] ThreeBoxed(float w,float h)=>[new(-w*.5f,-h*.5f),new(w*.5f,-h*.5f),new(w*.5f,h*.5f),new(-w*.5f,h*.5f)];
    static Vector2[] ThreeOval(float w,float h,int n,float turn=0)=>Enumerable.Range(0,n).Select(i=>{float a=turn+i*MathF.Tau/n;return new Vector2(w*.5f*MathF.Cos(a),h*.5f*MathF.Sin(a));}).ToArray();
}
