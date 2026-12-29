using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Flat-faced solids for Agent Two. The sweeps round every edge, so cut stone, crystal and metal plate are built from
// rings of points that the cast supplies. The outline, proportions and place all belong to the caller.
public partial class Valley
{
    // Skin a stack of rings with one flat normal for each face and close both ends. Points are in stage space.
    static Piece TwoSolid(Sculpt f,Piece hub,string name,Vector3[][] rings,Color tint,Surface finish,bool round=false)
    {
        List<Vector3> v=[],n=[];List<Vector2> uv=[];List<int> idx=[];
        int sides=rings[0].Length,last=rings.Length-1;var mid=rings.Select(r=>r.Aggregate(Vector3.Zero,(a,b)=>a+b)/r.Length).ToArray();
        void Tri(Vector3 a,Vector3 b,Vector3 c,Vector2 ta,Vector2 tb,Vector2 tc,Vector3 inside){
            var cross=(b-a).Cross(c-a);if(cross.LengthSquared()<1e-12f)return;
            var up=cross.Normalized();var centre=(a+b+c)/3;
            if(up.Dot(centre-inside)<0)up=-up;else (b,c,tb,tc)=(c,b,tc,tb);
            foreach(var (p,t) in new[]{(a,ta),(b,tb),(c,tc)}){
                idx.Add(v.Count);v.Add(p-hub.Origin);uv.Add(t);n.Add(round?(p-inside).Normalized():up);
            }
        }
        for(int j=0;j<last;j++)for(int k=0;k<sides;k++){
            int q=(k+1)%sides;var inside=(mid[j]+mid[j+1])*.5f;float u0=(float)k/sides,u1=(k+1f)/sides,v0=(float)j/last,v1=(j+1f)/last;
            Tri(rings[j][k],rings[j][q],rings[j+1][k],new(u0,v0),new(u1,v0),new(u0,v1),inside);
            Tri(rings[j][q],rings[j+1][q],rings[j+1][k],new(u1,v0),new(u1,v1),new(u0,v1),inside);
        }
        foreach(int j in new[]{0,last}){
            var inside=mid[j==0?1:last-1];
            for(int k=0;k<sides;k++)Tri(mid[j],rings[j][k],rings[j][(k+1)%sides],new(.5f,j==0?0:1),new((float)k/sides,j==0?0:1),new((k+1f)/sides,j==0?0:1),inside);
        }
        var data=new Godot.Collections.Array();data.Resize((int)Mesh.ArrayType.Max);
        data[(int)Mesh.ArrayType.Vertex]=v.ToArray();data[(int)Mesh.ArrayType.Normal]=n.ToArray();
        data[(int)Mesh.ArrayType.TexUV]=uv.ToArray();data[(int)Mesh.ArrayType.Index]=idx.ToArray();
        var mesh=new ArrayMesh();mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,data);
        var piece=On(f.Add(name,Shape.Sphere,hub.Origin,1,1,tint,finish),hub);piece.Loft=mesh;piece.Natural=true;
        return piece;
    }
    // One ring of points on the plane of two axes.
    static Vector3[] TwoRing(Vector3 centre,Vector3 a,Vector3 b,float ra,float rb,int sides,float phase=0)=>
        Enumerable.Range(0,sides).Select(k=>centre+a*(ra*MathF.Cos(phase+k*Mathf.Tau/sides))+b*(rb*MathF.Sin(phase+k*Mathf.Tau/sides))).ToArray();
    // A closed outline cut to a depth, with both rims chamfered.
    static Piece TwoCut(Sculpt f,Piece hub,string name,Vector3[] outline,Vector3 depth,Color tint,Surface finish,float chamfer=.13f)
    {
        var mid=outline.Aggregate(Vector3.Zero,(a,b)=>a+b)/outline.Length;
        Vector3[] Rim(float k,float along)=>outline.Select(p=>mid+(p-mid)*k+depth*along).ToArray();
        return TwoSolid(f,hub,name,[Rim(1-chamfer,-1),Rim(1,-1+chamfer*2),Rim(1,1-chamfer*2),Rim(1-chamfer,1)],tint,finish);
    }
    // A squared block given by its middle, two axes and three half sizes.
    static Piece TwoBlock(Sculpt f,Piece hub,string name,Vector3 mid,Vector3 along,Vector3 depth,float length,float width,float thick,Color tint,Surface finish,float chamfer=.09f)
    {
        along=along.Normalized();depth=depth.Normalized();var across=depth.Cross(along).Normalized();
        float c=Math.Min(length,width)*chamfer*1.7f;
        return TwoCut(f,hub,name,[
            mid+along*(length-c)+across*width,mid+along*length+across*(width-c),mid+along*length-across*(width-c),mid+along*(length-c)-across*width,
            mid-along*(length-c)-across*width,mid-along*length-across*(width-c),mid-along*length+across*(width-c),mid-along*(length-c)+across*width],
            depth*thick,tint,finish,chamfer);
    }
    // A faceted crystal: a shaft on an axis and an off-centre point.
    static Piece TwoShard(Sculpt f,Piece hub,string name,Vector3 root,Vector3 tip,float radius,int sides,Color tint,Surface finish,float shoulder=.67f,float skew=.31f)
    {
        var d=tip-root;var a=d.Cross(Math.Abs(d.Normalized().Z)<.9f?SZ:SX).Normalized();var b=d.Normalized().Cross(a);
        return TwoSolid(f,hub,name,[TwoRing(root,a,b,radius*.83f,radius*.83f,sides,.3f),TwoRing(root+d*shoulder*.5f,a,b,radius,radius*.91f,sides,.3f),
            TwoRing(root+d*shoulder,a,b,radius*.87f,radius*.79f,sides,.3f),TwoRing(tip+a*radius*skew*.3f,a,b,radius*.03f,radius*.03f,sides,.3f)],tint,finish);
    }
    // The middle of the caster where it stands now. A close cast leaves its place.
    Func<Vector3> TwoBody(Casting c,float up=.62f)=>()=>W(Figures[c.Who.Id].GlobalPosition-c.Centre)+SZ*(SpEyes(c.Who.Id)*up);
}
