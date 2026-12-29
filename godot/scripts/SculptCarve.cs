using Godot;
namespace ScrollsAndSlots;

// Carving. A form is written as a distance to its surface and cut out of a block as one skin, so a jaw,
// a knuckle or a boot is a single shape with soft joins instead of a pile of balls and rods.
public static class Carved
{
    static readonly Dictionary<string,ArrayMesh> kept=[];
    public static void Release(){foreach(var mesh in kept.Values)mesh.Dispose();kept.Clear();}

    public static float Egg(Vector3 p,Vector3 at,Vector3 r){p-=at;float a=(p/r).Length(),b=(p/(r*r)).Length();return b<1e-6f?-Math.Min(r.X,Math.Min(r.Y,r.Z)):a*(a-1)/b;}
    public static float Rod(Vector3 p,Vector3 a,Vector3 b,float ra,float rb){var pa=p-a;var ba=b-a;float h=Math.Clamp(pa.Dot(ba)/ba.LengthSquared(),0,1);return(pa-ba*h).Length()-Mathf.Lerp(ra,rb,h);}
    public static float Slab(Vector3 p,Vector3 at,Vector3 half,float round){var q=(p-at).Abs()-half+Vector3.One*round;return new Vector3(Math.Max(q.X,0),Math.Max(q.Y,0),Math.Max(q.Z,0)).Length()+Math.Min(Math.Max(q.X,Math.Max(q.Y,q.Z)),0)-round;}
    // A ring lying across an axis.
    public static float Hoop(Vector3 p,Vector3 at,Vector3 axis,float r,float gauge){p-=at;float h=p.Dot(axis);float o=(p-axis*h).Length()-r;return MathF.Sqrt(o*o+h*h)-gauge;}
    public static float Join(float a,float b,float soft){float h=Math.Max(soft-MathF.Abs(a-b),0)/soft;return Math.Min(a,b)-h*h*soft*.25f;}
    public static float Bite(float a,float tool,float soft)=>-Join(-a,tool,soft);
    // Bends a chain of points into one tapering limb.
    public static float Chain(Vector3 p,float soft,params (Vector3 At,float R)[] q){float d=1e9f;for(int j=0;j+1<q.Length;j++)d=Join(d,Rod(p,q[j].At,q[j+1].At,q[j].R,q[j+1].R),soft);return d;}

    /// <param name="paint">Red is inner light, green is the second colour, blue is shade.</param>
    public static ArrayMesh Of(string key,Func<Vector3,float> form,Vector3 lo,Vector3 hi,float step,Func<Vector3,Color>? paint=null)
    {
        if(kept.TryGetValue(key,out var old)&&GodotObject.IsInstanceValid(old))return old;
        int nx=(int)MathF.Ceiling((hi.X-lo.X)/step)+1,ny=(int)MathF.Ceiling((hi.Y-lo.Y)/step)+1,nz=(int)MathF.Ceiling((hi.Z-lo.Z)/step)+1;
        var field=new float[nx*ny*nz];Array.Fill(field,1e6f);int I(int x,int y,int z)=>(z*ny+y)*nx+x;Vector3 At(int x,int y,int z)=>lo+new Vector3(x,y,z)*step;
        // Only blocks that the skin may pass through are measured in full.
        const int block=5;float reach=block*step*.87f*1.7f;
        for(int z=0;z<nz;z+=block)for(int y=0;y<ny;y+=block)for(int x=0;x<nx;x+=block){
            float d=form(At(x,y,z)+Vector3.One*(step*(block-1)*.5f));
            for(int c=z;c<Math.Min(nz,z+block);c++)for(int b=y;b<Math.Min(ny,y+block);b++)for(int a=x;a<Math.Min(nx,x+block);a++)field[I(a,b,c)]=MathF.Abs(d)>reach?d:form(At(a,b,c));
        }
        var cell=new int[nx*ny*nz];Array.Fill(cell,-1);var spots=new List<Vector3>();
        for(int z=0;z+1<nz;z++)for(int y=0;y+1<ny;y++)for(int x=0;x+1<nx;x++){
            int inside=0;for(int k=0;k<8;k++)if(field[I(x+(k&1),y+(k>>1&1),z+(k>>2))]<0)inside++;
            if(inside is 0 or 8)continue;
            var sum=Vector3.Zero;int n=0;
            for(int k=0;k<8;k++)for(int axis=0;axis<3;axis++){
                if((k>>axis&1)!=0)continue;int m=k|1<<axis;var a=new Vector3I(x+(k&1),y+(k>>1&1),z+(k>>2));var b=new Vector3I(x+(m&1),y+(m>>1&1),z+(m>>2));
                float u=field[I(a.X,a.Y,a.Z)],v=field[I(b.X,b.Y,b.Z)];if(u<0==v<0)continue;
                sum+=At(a.X,a.Y,a.Z).Lerp(At(b.X,b.Y,b.Z),u/(u-v));n++;
            }
            cell[I(x,y,z)]=spots.Count;spots.Add(sum/n);
        }
        var tool=new SurfaceTool();tool.Begin(Mesh.PrimitiveType.Triangles);float e=step*.6f;var normals=new Vector3[spots.Count];
        for(int j=0;j<spots.Count;j++){
            var p=spots[j];var g=new Vector3(form(p+new Vector3(e,0,0))-form(p-new Vector3(e,0,0)),form(p+new Vector3(0,e,0))-form(p-new Vector3(0,e,0)),form(p+new Vector3(0,0,e))-form(p-new Vector3(0,0,e)));
            normals[j]=g.LengthSquared()<1e-12f?new(0,0,1):g.Normalized();
            tool.SetNormal(normals[j]);tool.SetColor(paint?.Invoke(p)??new Color(0,0,0));tool.AddVertex(p);
        }
        void Face(int a,int b,int c){if(a<0||b<0||c<0)return;bool turned=(spots[b]-spots[a]).Cross(spots[c]-spots[a]).Dot(normals[a]+normals[b]+normals[c])>0;tool.AddIndex(a);tool.AddIndex(turned?c:b);tool.AddIndex(turned?b:c);}
        for(int z=1;z+1<nz;z++)for(int y=1;y+1<ny;y++)for(int x=1;x+1<nx;x++){
            bool here=field[I(x,y,z)]<0;
            if(here!=field[I(x+1,y,z)]<0){int a=cell[I(x,y-1,z-1)],b=cell[I(x,y,z-1)],c=cell[I(x,y,z)],d=cell[I(x,y-1,z)];Face(a,b,c);Face(a,c,d);}
            if(here!=field[I(x,y+1,z)]<0){int a=cell[I(x-1,y,z-1)],b=cell[I(x,y,z-1)],c=cell[I(x,y,z)],d=cell[I(x-1,y,z)];Face(a,b,c);Face(a,c,d);}
            if(here!=field[I(x,y,z+1)]<0){int a=cell[I(x-1,y-1,z)],b=cell[I(x,y-1,z)],c=cell[I(x,y,z)],d=cell[I(x-1,y,z)];Face(a,b,c);Face(a,c,d);}
        }
        return kept[key]=tool.Commit();
    }
}
