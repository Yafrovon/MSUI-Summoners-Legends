using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// A living surface for Agent Two. The rings a cast supplies are joined by curves and shaded as one skin, so a body has no
// bands on it. The rings, their sizes and their places all belong to the caller.
public partial class Valley
{
    static Piece TwoFlesh(Sculpt f,Piece hub,string name,Vector3[][] marks,Color tint,Surface finish,int between=4)
    {
        int sides=marks[0].Length,rows=(marks.Length-1)*between+1;Vector3 M(int i,int k)=>marks[Math.Clamp(i,0,marks.Length-1)][k];
        var skin=new Vector3[rows][];
        for(int j=0;j<rows;j++){int i=Math.Min(j/between,marks.Length-2);float u=(j-i*between)/(float)between;skin[j]=Enumerable.Range(0,sides).Select(k=>{Vector3 a=M(i-1,k),b=M(i,k),c=M(i+1,k),d=M(i+2,k);return .5f*(2*b+(c-a)*u+(2*a-5*b+4*c-d)*u*u+(3*b-a-3*c+d)*u*u*u);}).ToArray();}
        var mid=skin.Select(r=>r.Aggregate(Vector3.Zero,(a,b)=>a+b)/sides).ToArray();
        List<Vector3> v=[],n=[];List<Vector2> uv=[];List<int> idx=[];
        for(int j=0;j<rows;j++)for(int k=0;k<=sides;k++){
            int q=k%sides;var along=skin[Math.Min(j+1,rows-1)][q]-skin[Math.Max(j-1,0)][q];var round=skin[j][(q+1)%sides]-skin[j][(q+sides-1)%sides];
            var up=along.Cross(round);var away=skin[j][q]-mid[j];if(up.LengthSquared()<1e-14f)up=away;if(up.Dot(away)<0)up=-up;
            v.Add(skin[j][q]-hub.Origin);n.Add(up.LengthSquared()<1e-14f?SZ:up.Normalized());uv.Add(new((float)k/sides,(float)j/(rows-1)));
        }
        void Tri(int a,int b,int c){var cross=(v[b]-v[a]).Cross(v[c]-v[a]);if(cross.LengthSquared()<1e-14f)return;if(cross.Dot(n[a]+n[b]+n[c])<0)(b,c)=(c,b);idx.Add(a);idx.Add(c);idx.Add(b);}
        int w=sides+1;for(int j=0;j<rows-1;j++)for(int k=0;k<sides;k++){int a=j*w+k;Tri(a,a+1,a+w);Tri(a+1,a+w+1,a+w);}
        foreach(int j in new[]{0,rows-1}){var up=(mid[j]-mid[j==0?1:rows-2]).Normalized();int o=v.Count;v.Add(mid[j]-hub.Origin);n.Add(up);uv.Add(new(.5f,j==0?0:1));for(int k=0;k<sides;k++){v.Add(skin[j][k]-hub.Origin);n.Add(up);uv.Add(new((float)k/sides,j==0?0:1));}for(int k=0;k<sides;k++)Tri(o,o+1+k,o+1+(k+1)%sides);}
        var data=new Godot.Collections.Array();data.Resize((int)Mesh.ArrayType.Max);
        data[(int)Mesh.ArrayType.Vertex]=v.ToArray();data[(int)Mesh.ArrayType.Normal]=n.ToArray();data[(int)Mesh.ArrayType.TexUV]=uv.ToArray();data[(int)Mesh.ArrayType.Index]=idx.ToArray();
        var mesh=new ArrayMesh();mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,data);
        var piece=On(f.Add(name,Shape.Sphere,hub.Origin,1,1,tint,finish),hub);piece.Loft=mesh;piece.Natural=true;
        return piece;
    }
}
