using System.Numerics;

namespace Arpg.Formats;

/// <summary>Experimental architectural ownership. Labels original triangles;
/// never clips, moves, simplifies or changes their source material attributes.</summary>
public static class WmoVisibility
{
    public sealed record Unit(int Id, int[] Groups, float[] Min, float[] Max, float[] Normal, float Area, string Kind)
    {
        public float[]? OrientedMin{get;init;}
        public float[]? OrientedMax{get;init;}
    }
    public sealed record Partition(int[][] TriangleUnits, Unit[] Units);
    private readonly record struct Point(int X,int Y,int Z);
    private sealed record Face(int Group,int Triangle,Vector3 A,Vector3 B,Vector3 C,Vector3 Normal,float Area,int Kind);
    private static Point Key(Vector3 p)=>new((int)MathF.Round(p.X*100),(int)MathF.Round(p.Y*100),(int)MathF.Round(p.Z*100));
    private static float[] Array(Vector3 p)=>[p.X,p.Y,p.Z];

    public static Partition Build(WmoModel model)
    {
        var faces=new List<Face>();
        var labels=model.Groups.Select(g=>Enumerable.Repeat(-1,(g?.Indices.Count??0)/3).ToArray()).ToArray();
        for(int gi=0;gi<model.Groups.Count;gi++)
        {
            var g=model.Groups[gi];if(g is null||g.IsAntiportal)continue;
            var drawn=new HashSet<int>();
            foreach(var batch in g.Batches)
                for(int index=(int)batch.IndexStart;index+2<Math.Min(g.Indices.Count,batch.IndexStart+(long)batch.IndexCount);index+=3)drawn.Add(index/3);
            foreach(int triangle in drawn.Order())
            {
                int offset=triangle*3;
                if(g.Indices.Skip(offset).Take(3).Any(i=>i>=g.Vertices.Count))continue;
                Vector3 P(int n)=>Vector3.Transform(g.Vertices[g.Indices[offset+n]],WorldPlacement.WmoBasis);
                var a=P(0);var b=P(1);var c=P(2);var cross=Vector3.Cross(b-a,c-a);float area=cross.Length()*.5f;
                var normal=area>1e-8f?Vector3.Normalize(cross):Vector3.UnitY;
                var authored=Vector3.Zero;
                for(int v=0;v<3;v++){int index=g.Indices[offset+v];if(index<g.Normals.Count)authored+=Vector3.TransformNormal(g.Normals[index],WorldPlacement.WmoBasis);}
                if(Vector3.Dot(normal,authored)<0)normal=-normal;
                int kind=normal.Y>.55f?1:normal.Y<-.55f?2:0;
                faces.Add(new(gi,triangle,a,b,c,normal,area,kind));
            }
        }
        int[] parent=Enumerable.Range(0,faces.Count).ToArray();
        int Find(int i){while(parent[i]!=i){parent[i]=parent[parent[i]];i=parent[i];}return i;}
        void Join(int a,int b){a=Find(a);b=Find(b);if(a!=b)parent[Math.Max(a,b)]=Math.Min(a,b);}
        var vertices=new Dictionary<Point,List<int>>();
        for(int i=0;i<faces.Count;i++)
        {
            var f=faces[i];
            foreach(var p in new[]{Key(f.A),Key(f.B),Key(f.C)}.Distinct())
            {
                if(!vertices.TryGetValue(p,out var touching))vertices[p]=touching=[];
                foreach(int j in touching)
                {
                    var other=faces[j];
                    // Weld positional seams across materials. Corners and changes
                    // between support and overhead remain boundaries.
                    if(f.Kind==other.Kind&&Vector3.Dot(f.Normal,other.Normal)>.985f)Join(i,j);
                }
                touching.Add(i);
            }
        }
        var components=Enumerable.Range(0,faces.Count).GroupBy(Find).ToDictionary(g=>g.Key,g=>g.ToArray());
        // Small bevel strips touching a substantial surface follow that surface.
        // Never absorb an extensive floor into a wall or join across an empty gap.
        var areaByRoot=components.ToDictionary(p=>p.Key,p=>p.Value.Sum(i=>faces[i].Area));
        foreach(var component in components.Where(p=>areaByRoot[p.Key]<1.5f).OrderBy(p=>areaByRoot[p.Key]))
        {
            var votes=new Dictionary<int,int>();
            foreach(int i in component.Value)
                foreach(var p in new[]{Key(faces[i].A),Key(faces[i].B),Key(faces[i].C)}.Distinct())
                    foreach(int neighbor in vertices[p])
                    {
                        int owner=Find(neighbor);
                        if(owner==Find(i)||areaByRoot.GetValueOrDefault(owner)<4)continue;
                        votes[owner]=votes.GetValueOrDefault(owner)+1;
                    }
            if(votes.Count>0)
            {
                int target=votes.OrderByDescending(p=>p.Value).ThenBy(p=>p.Key).First().Key;
                // Preserve the dominant owner's root when attaching detail.
                parent[Find(component.Key)]=Find(target);
            }
        }
        var units=new List<Unit>();
        foreach(var component in Enumerable.Range(0,faces.Count).GroupBy(Find).OrderBy(g=>g.Key))
        {
            int id=units.Count;var low=new Vector3(float.MaxValue);var high=new Vector3(float.MinValue);var normal=Vector3.Zero;float area=0;
            var groups=new HashSet<int>();var kinds=new float[3];
            foreach(int i in component)
            {
                var f=faces[i];foreach(var point in new[]{f.A,f.B,f.C}){low=Vector3.Min(low,point);high=Vector3.Max(high,point);}
                normal+=f.Normal*f.Area;area+=f.Area;kinds[f.Kind]+=f.Area;groups.Add(f.Group);labels[f.Group][f.Triangle]=id;
            }
            if(normal.LengthSquared()>1e-8f)normal=Vector3.Normalize(normal);
            int kind=System.Array.IndexOf(kinds,kinds.Max());
            units.Add(new(id,groups.Order().ToArray(),Array(low),Array(high),Array(normal),area,kind==1?"support":kind==2?"overhead":"wall"));
        }
        if(units.Count>65535)throw new InvalidDataException("Visibility atlas exceeds 256 by 256 units.");
        // Complete facade ownership: opposite skins and shallow moldings follow
        // a substantial wall plane across material and original group seams.
        int[] owners=Enumerable.Range(0,units.Count).ToArray();
        int Owner(int i){while(owners[i]!=i){owners[i]=owners[owners[i]];i=owners[i];}return i;}
        Vector3 V(float[] p)=>new(p[0],p[1],p[2]);
        bool Touch(Unit a,Unit b,float margin){for(int axis=0;axis<3;axis++)if(a.Min[axis]>b.Max[axis]+margin||b.Min[axis]>a.Max[axis]+margin)return false;return true;}
        var walls=units.Where(u=>u.Kind=="wall"&&u.Area>=30&&u.Max[1]-u.Min[1]>=4&&Math.Abs(u.Normal[1])<.25f).OrderByDescending(u=>u.Area).ToArray();
        foreach(var wall in walls)
        {
            if(Owner(wall.Id)!=wall.Id)continue;
            var n=V(wall.Normal);var centre=(V(wall.Min)+V(wall.Max))*.5f;
            foreach(var part in units)
            {
                // A trim strip at a corner may touch two walls. Once assigned,
                // it must never act as a connector that merges both walls.
                if(Owner(part.Id)!=part.Id||part.Id==wall.Id||!Touch(wall,part,1.25f))continue;
                var pc=(V(part.Min)+V(part.Max))*.5f;var half=(V(part.Max)-V(part.Min))*.5f;
                float extent=Math.Abs(n.X)*half.X+Math.Abs(n.Y)*half.Y+Math.Abs(n.Z)*half.Z;
                if(Math.Abs(Vector3.Dot(pc-centre,n))+extent>1.25f)continue;
                // Depth, rather than the normal of a narrow side face, decides
                // ownership. A gate bar's side belongs to its complete frame.
                // Full perpendicular walls fail the plane-depth test above.
                owners[Owner(part.Id)]=Owner(wall.Id);
            }
        }
        var merged=new List<Unit>();var ids=new int[units.Count];
        foreach(var set in units.GroupBy(u=>Owner(u.Id)).OrderBy(g=>g.Key))
        {
            var source=units[set.Key];var low=new Vector3(float.MaxValue);var high=new Vector3(float.MinValue);float area=0;var groups=new HashSet<int>();
            foreach(var unit in set){ids[unit.Id]=merged.Count;low=Vector3.Min(low,V(unit.Min));high=Vector3.Max(high,V(unit.Max));area+=unit.Area;groups.UnionWith(unit.Groups);}
            merged.Add(new(merged.Count,groups.Order().ToArray(),Array(low),Array(high),source.Normal,area,source.Kind));
        }
        foreach(var group in labels)for(int i=0;i<group.Length;i++)if(group[i]>=0)group[i]=ids[group[i]];
        var axes=merged.Select(u=>{var n=V(u.Normal);if(n.LengthSquared()<.5f)n=Vector3.UnitY;var t=Vector3.Normalize(Vector3.Cross(Math.Abs(n.Y)>.9f?Vector3.UnitX:Vector3.UnitY,n));return(T:t,B:Vector3.Normalize(Vector3.Cross(n,t)),N:n);}).ToArray();
        var orientedLow=merged.Select(_=>new Vector3(float.MaxValue)).ToArray();var orientedHigh=merged.Select(_=>new Vector3(float.MinValue)).ToArray();
        foreach(var face in faces)
        {
            int id=labels[face.Group][face.Triangle];var axis=axes[id];
            foreach(var p in new[]{face.A,face.B,face.C})
            {var q=new Vector3(Vector3.Dot(p,axis.T),Vector3.Dot(p,axis.B),Vector3.Dot(p,axis.N));orientedLow[id]=Vector3.Min(orientedLow[id],q);orientedHigh[id]=Vector3.Max(orientedHigh[id],q);}
        }
        for(int i=0;i<merged.Count;i++)merged[i]=merged[i] with{OrientedMin=Array(orientedLow[i]),OrientedMax=Array(orientedHigh[i])};
        return new(labels,merged.ToArray());
    }
}
