using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Moving surfaces for Agent Three's casts: a cast states where every point of a skin is at every
// moment, and this keeps the mesh, its normals and its light in step. It holds no shapes of its own.
public partial class Valley
{
    static ShaderMaterial ThreeMatter(Color deep,Color crest,Color foam,float body=.88f,float glow=.25f,Vector2? grain=null,Vector2? flow=null,float foaming=.7f,float edgeU=0,float edgeV=0,float fray=0,float soft=0,float wet=1)
    {
        var m=new ShaderMaterial{Shader=ThreeShaderOf("three_matter")}.Worn();
        m.SetShaderParameter("deep",deep);m.SetShaderParameter("crest",crest);m.SetShaderParameter("foam",foam);
        m.SetShaderParameter("body",body);m.SetShaderParameter("glow",glow);
        m.SetShaderParameter("grain",grain??new Vector2(6,6));m.SetShaderParameter("flow",flow??new Vector2(0,1));
        m.SetShaderParameter("foaming",foaming);m.SetShaderParameter("edge_u",edgeU);m.SetShaderParameter("edge_v",edgeV);m.SetShaderParameter("fray",fray);m.SetShaderParameter("soft",soft);m.SetShaderParameter("wet",wet);
        return m;
    }
    // at(u,v,t): u and v run 0..1 over the skin, t is the turn second.
    static Piece ThreeLoft(Sculpt f,string name,int nu,int nv,Func<float,float,float,Vector3> at,ShaderMaterial skin,float start,float end,float fadeIn=0,float fadeOut=.12f)
    {
        var hub=HcSpan(f.Hub(name,default),start,end,0);
        ThreeNote(hub,new(null,null,null,at,start,end));
        var mesh=new ArrayMesh();MeshInstance3D? shown=null;
        int stride=nu+1;var verts=new Vector3[stride*(nv+1)];var normals=new Vector3[verts.Length];var uvs=new Vector2[verts.Length];var idx=new int[nu*nv*6];
        for(int j=0;j<=nv;j++)for(int i=0;i<=nu;i++)uvs[j*stride+i]=new((float)i/nu,(float)j/nv);
        for(int j=0,k=0;j<nv;j++)for(int i=0;i<nu;i++){int a=j*stride+i,b=a+1,d=a+stride,e=d+1;idx[k++]=a;idx[k++]=d;idx[k++]=b;idx[k++]=b;idx[k++]=d;idx[k++]=e;}
        hub.Animate=(p,local)=>{
            float t=start+local;
            if(shown==null){shown=new MeshInstance3D{Mesh=mesh,CastShadow=GeometryInstance3D.ShadowCastingSetting.On,GIMode=GeometryInstance3D.GIModeEnum.Disabled};p.Node.AddChild(shown);}
            for(int j=0;j<=nv;j++)for(int i=0;i<=nu;i++)verts[j*stride+i]=at((float)i/nu,(float)j/nv,t);
            // A skin that closes on itself shades across its seam.
            bool closed=verts[(nv/2)*stride].DistanceSquaredTo(verts[(nv/2)*stride+nu])<1e-5f&&verts[(nv/2)*stride].DistanceSquaredTo(verts[(nv/2)*stride+nu/2])>1e-5f;
            for(int j=0;j<=nv;j++)for(int i=0;i<=nu;i++){
                var du=closed?verts[j*stride+(i+1>nu?1:i+1)]-verts[j*stride+(i<1?nu-1:i-1)]:verts[j*stride+Math.Min(nu,i+1)]-verts[j*stride+Math.Max(0,i-1)];
                var dv=verts[Math.Min(nv,j+1)*stride+i]-verts[Math.Max(0,j-1)*stride+i];
                var n=du.Cross(dv);normals[j*stride+i]=n.LengthSquared()>1e-10f?n.Normalized():Vector3.Back;
            }
            var data=new Godot.Collections.Array();data.Resize((int)Mesh.ArrayType.Max);
            data[(int)Mesh.ArrayType.Vertex]=verts;data[(int)Mesh.ArrayType.Normal]=normals;data[(int)Mesh.ArrayType.TexUV]=uvs;data[(int)Mesh.ArrayType.Index]=idx;
            mesh.ClearSurfaces();mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,data);
            shown.SetSurfaceOverrideMaterial(0,skin);
            skin.SetShaderParameter("clock",t);
            skin.SetShaderParameter("fade",(fadeIn>0?Math.Clamp(local/fadeIn,0,1):1)*(fadeOut>0?Math.Clamp((end-t)/fadeOut,0,1):1));
        };
        f.TreeExiting+=()=>{mesh.Dispose();skin.Dispose();};
        return hub;
    }
    // A smooth tube along a moving course: course(u,t) with radius(u,t).
    static Piece ThreeTube(Sculpt f,string name,int n,int sides,Func<float,float,Vector3> course,Func<float,float,float> radius,ShaderMaterial skin,float start,float end,float fadeIn=0,float fadeOut=.12f)
        =>ThreeLoft(f,name,sides,n,(u,v,t)=>{
            var way=course(Math.Min(1,v+.02f),t)-course(Math.Max(0,v-.02f),t);
            way=way.LengthSquared()>1e-8f?way.Normalized():SX;
            var r=way.Cross(new Vector3(.31f,.53f,.79f)).Normalized();var up=way.Cross(r);
            float a=u*MathF.Tau;
            return course(v,t)+(r*MathF.Cos(a)+up*MathF.Sin(a))*radius(v,t);
        },skin,start,end,fadeIn,fadeOut);
    // A turned body about an upright or tilted axis: profile(v,t) gives radius and height.
    static Piece ThreeTurn(Sculpt f,string name,int sides,int rings,Func<float,Vector3> foot,Func<float,Basis> pose,Func<float,float,float,(float R,float Z)> profile,ShaderMaterial skin,float start,float end,float fadeIn=0,float fadeOut=.12f)
        =>ThreeLoft(f,name,sides,rings,(u,v,t)=>{
            var (r,z)=profile(u,v,t);float a=u*MathF.Tau;
            return foot(t)+pose(t)*new Vector3(r*MathF.Cos(a),r*MathF.Sin(a),z);
        },skin,start,end,fadeIn,fadeOut);
}
