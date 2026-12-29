using System.Runtime.CompilerServices;
using Godot;
namespace ScrollsAndSlots;

// Quality rule 59. What a body does where it ends: it stays crisp, it wears an edge of its own element, or it has no surface at all.
// Taken over from the lead's HallowedWork.cs under names of its own. Bodies that are not in the list below stay crisp on purpose.
public partial class Valley
{
    enum TwoHem{Flame,Frost,Smoke,Static,Motes,Bloom,Tide}
    sealed record TwoRim(string Part,TwoHem Hem,string Glow,string Core)
    {
        public float Reach{get;init;}=.17f;public float Power{get;init;}=.9f;public float Bite{get;init;}=.45f;public float Rag{get;init;}=1;public float Grain{get;init;}=5;
        public int Layers{get;init;}=3;public int Most{get;init;}=16;public bool Dark{get;init;}public string? Soft{get;init;}public float Thick{get;init;}=.9f;
        // How long before the end of its piece an edge starts to go, in cast seconds.
        public (float From,float To)? When{get;init;}
    }
    static readonly Dictionary<string,TwoRim[]> TwoRims=[];
    static void Rim(string key,params TwoRim[] rims)=>TwoRims.Add(key,rims);
    static readonly bool TwoCrisp=System.Environment.GetEnvironmentVariable("TWO_CRISP")=="1";
    static void TwoInstallRims()
    {
        TwoPlanRims();
        foreach(var key in TwoRims.Keys)foreach(var name in new[]{key,"retained:"+key})if(BookEffects.TryGetValue(name,out var still))
            BookEffects[name]=still with{Build=(v,c)=>{float t=still.Build(v,c);if(!TwoCrisp&&!TwoBare)TwoDress(key,c,TwoRims[key]);return t;}};
    }
    // The study room still lays an older volley over one of these keys after the cast is built. Its stage arrives after ours, so ours turns it away.
    static void TwoOnly(Casting c,Sculpt mine)
    {
        mine.TreeEntered+=()=>{foreach(var other in c.Stages)if(other!=mine)foreach(var p in other.Pieces){p.Unseen=true;p.Sparks=null;}};
    }
    static readonly ConditionalWeakTable<Mesh,ArrayMesh> TwoRounds=[];
    static ArrayMesh TwoRounded(Mesh mesh)=>TwoRounds.GetValue(mesh,from=>{
        var made=new ArrayMesh();
        for(int s=0;s<from.GetSurfaceCount();s++){
            var a=from.SurfaceGetArrays(s);var v=a[(int)Mesh.ArrayType.Vertex].AsVector3Array();var n=a[(int)Mesh.ArrayType.Normal].AsVector3Array();if(n.Length!=v.Length)continue;
            var sum=new Dictionary<Vector3I,Vector3>();Vector3I Cell(Vector3 p)=>new(Mathf.RoundToInt(p.X*400),Mathf.RoundToInt(p.Y*400),Mathf.RoundToInt(p.Z*400));
            for(int i=0;i<v.Length;i++){var k=Cell(v[i]);sum[k]=sum.GetValueOrDefault(k)+n[i];}
            var round=new Vector3[v.Length];for(int i=0;i<v.Length;i++){var m=sum[Cell(v[i])];round[i]=m.LengthSquared()>.001f?m.Normalized():n[i];}
            var b=new Godot.Collections.Array();b.Resize((int)Mesh.ArrayType.Max);b[(int)Mesh.ArrayType.Vertex]=v;b[(int)Mesh.ArrayType.Normal]=round;b[(int)Mesh.ArrayType.Index]=a[(int)Mesh.ArrayType.Index];
            made.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,b);
        }
        return made;
    });
    static void TwoDress(string key,Casting c,TwoRim[] rims)
    {
        int seed=0;var count=new int[rims.Length];
        foreach(var stage in c.Stages)foreach(var p in stage.Pieces.ToArray()){
            if(p.Blend!=Blend.Solid)continue;int i=Array.FindIndex(rims,a=>a.Part==p.Name);if(i<0||p.Kind==default&&p.Loft==null&&p.Parent==null&&p.Unseen||count[i]>=rims[i].Most)continue;count[i]++;TwoHemmed(p,rims[i],++seed);
        }
        for(int i=0;i<rims.Length;i++)if(count[i]==0)GD.Print($"RIM MISSING {key} {rims[i].Part}");
    }
    static void TwoHemmed(Piece piece,TwoRim a,int seed)
    {
        var before=piece.Animate;MeshInstance3D? body=null;var skins=new List<(MeshInstance3D Node,ShaderMaterial Paint)>();
        piece.Animate=(q,l)=>{
            before?.Invoke(q,l);if(Sculpt.Asking||q.Material==null)return;
            if(body==null||!GodotObject.IsInstanceValid(body)){
                skins.Clear();body=q.Node.GetChildren().OfType<MeshInstance3D>().FirstOrDefault(m=>m.Mesh!=null&&m.MaterialOverride==q.Material);if(body==null)return;var form=TwoRounded(body.Mesh);
                void Add(string shader,float layer){
                    var s=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/two_hem_"+shader+".gdshader")}.Worn();
                    s.SetShaderParameter("hem",(int)a.Hem);s.SetShaderParameter("glow",new Color(a.Glow));s.SetShaderParameter("core",new Color(a.Core));s.SetShaderParameter("layer",layer);
                    s.SetShaderParameter("reach",a.Reach);s.SetShaderParameter("rag",a.Rag);s.SetShaderParameter("grain",a.Grain);s.SetShaderParameter("power",a.Power);s.SetShaderParameter("seed",seed*2.7f);
                    if(shader=="in")s.SetShaderParameter("bite",a.Bite);if(shader=="soft"){s.SetShaderParameter("skin",new Color(a.Soft!));s.SetShaderParameter("thick",a.Thick);}
                    var m=new MeshInstance3D{Mesh=form,MaterialOverride=s,ExtraCullMargin=2,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};q.Node.AddChild(m);skins.Add((m,s));
                }
                if(a.Soft!=null){Add("soft",0);body.Layers=0;body.CastShadow=GeometryInstance3D.ShadowCastingSetting.Off;}
                else{for(int i=1;i<=a.Layers;i++)Add(a.Dark?"dark":"out",i/(float)a.Layers);if(a.Bite>0)Add("in",0);}
            }
            float now=l+q.StartAt,there=a.When is {} w?Ease(now,w.From,w.From+.15f)*(1-Ease(now,w.To-.2f,w.To)):1;
            float fade=there*(q.Shown<0?1:Math.Clamp(q.Shown,0,1));
            foreach(var (node,s) in skins){node.Transform=body.Transform;node.Visible=body.Visible&&fade>.01f;s.SetShaderParameter("fade",fade);s.SetShaderParameter("clock",now);}
        };
    }
}
