using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
namespace ScrollsAndSlots;

// The casts that were finished before the rules on magical material, ground and moving attacks were settled.
// Each keeps its forms, timing and sound, and is given what its own review found missing.
public partial class Valley
{
    public enum Hem{Flame,Frost,Smoke,Static,Motes,Bloom,Tide}
    /// <summary>Energy on the edge of a conjured body. A crisp edge stays the choice for steel, worked stone and anything the eye should be able to count.</summary>
    public sealed record Glim(string Part,Hem Hem,string Glow,string Core)
    {
        /// <summary>Metres from the body to the outermost wisp.</summary>
        public float Reach{get;init;}=.18f;
        public float Power{get;init;}=1;
        /// <summary>How far in from the outline the body's own edge burns, 0 to 1.</summary>
        public float Bite{get;init;}=.5f;
        /// <summary>How torn the outer wisps are.</summary>
        public float Rag{get;init;}=1;
        public float Grain{get;init;}=5;
        /// <summary>Takes light away instead of giving it.</summary>
        public bool Dark{get;init;}
        /// <summary>Authored seconds. Left out, it is there as long as the body.</summary>
        public (float From,float To)? When{get;init;}
        public int Layers{get;init;}=3;
        /// <summary>The colour of a body that has no hard surface at all: cloud, water, flame, spirit. Left out, the body stays solid.</summary>
        public string? Soft{get;init;}
        public float Thick{get;init;}=.9f;
        /// <summary>The most bodies one part name may dress.</summary>
        public int Most{get;init;}=24;
    }
    static readonly Dictionary<string,Glim[]> Edges=[];
    static void Edge(string key,params Glim[] auras)=>Edges.Add(key,auras);
    // Short ways to write a design down. Every number is still chosen for its own cast.
    static Matter W(string part,Craft craft,string glow,string core,float cells=2.6f,float power=.55f,float width=.05f,float gap=0,float inner=.14f,Vector3 way=default,string? skin=null,string? second=null)=>
        new(part,craft,glow,core){Cells=cells,Power=craft==Craft.Fissure?power*.85f:power,Width=craft==Craft.Fissure?width*.6f:width,Gap=gap,Inner=inner,Way=way,Base=skin,Second=second};
    static Glim G(string part,Hem hem,string glow,string core,float reach=.2f,float bite=.5f,float power=1,float grain=5,int most=24,float rag=1,bool dark=false,string? soft=null,float thick=.9f)=>
        new(part,hem,glow,core){Reach=reach,Bite=bite,Power=power,Grain=grain,Most=most,Rag=rag,Dark=dark,Soft=soft,Thick=thick};
    static Turf Hole(string parts,Mouth mouth,string glow,string core,string soil,Kerb kerb,int count,Poise poise=Poise.Bow,Order order=Order.Spiral,string? stuff=null,Craft craft=Craft.Fissure,float sides=7,float join=.62f,int most=8,float least=.42f,float share=.35f,float depth=1.1f,float tall=.5f)=>
        new(parts,mouth,glow,core,soil,kerb,count,poise,order){Stuff=stuff,Craft=craft,Sides=sides,Join=join,Most=most,Least=least,Share=share,Depth=depth,Tall=tall};
    static readonly bool CrispEdges=OS.GetCmdlineUserArgs().Contains("--crisp-edges");
    static readonly bool ProbeCaster=OS.GetCmdlineUserArgs().Contains("--probe-caster");
    static partial void HallowAll();

    static HashSet<string> worn=[];
    static void InstallHallowed()
    {
        worn=Worked.Keys.Concat(Turfs.Keys).ToHashSet();
        HallowAll();
        foreach(var key in BookEffects.Keys.ToArray()){
            if(key.StartsWith("kind:",StringComparison.Ordinal)||key.StartsWith("rule:",StringComparison.Ordinal)||key.StartsWith("basic:",StringComparison.Ordinal))continue;
            var plain=BookEffects[key];if(Hallowed(key,plain.Build) is {} build)BookEffects[key]=plain with{Build=build};
        }
    }
    static Func<Valley,Casting,float>? Hallowed(string key,Func<Valley,Casting,float> plain)
    {
        string bare=Bare(key);
        bool edged=Edges.TryGetValue(bare,out var auras),old=worn.Contains(bare);
        bool worked=Worked.TryGetValue(bare,out var parts)&&!old,opened=Turfs.TryGetValue(bare,out var turfs)&&!old;if(!edged&&!worked&&!opened&&!ProbeCaster)return null;
        return (v,c)=>{
            float release=plain(v,c);if(worked||BareMatter&&!old)v.Kindle(key,c,parts??[]);
            if(edged&&!CrispEdges)Hemmed(key,c,auras!);
            if(opened&&!BareMatter&&!PlainTurf&&!ListMatter&&!ProbeGround)v.OpenGround(key,c,turfs!);
            if(ProbeCaster){v.WatchCaster(key,c);WatchFloors(key,c);}
            return release;
        };
    }
    /// <summary>Some studies pick their builder from how the fight stands. That builder gets the same material, edges, ground and road as the one it replaces.</summary>
    static Sculptor Dressed(string key,Sculptor chosen)
    {
        if(ReferenceEquals(chosen.Build,BookEffects[key].Build))return chosen;
        if(Hallowed(key,chosen.Build) is {} build)chosen=chosen with{Build=build};
        if(key!="book:Vaeros"&&!StandStill&&Roads.TryGetValue(Bare(key),out var road)){var still=chosen.Build;chosen=chosen with{Build=(v,c)=>v.Travel(c,road,still)};}
        return chosen;
    }

    static readonly string[] Bodies=["cursed_matter.gdshader","sculpt_solid.gdshader","enchanted_flesh.gdshader","enchanted_solid.gdshader"];
    static readonly ConditionalWeakTable<Mesh,ArrayMesh> Round=[];
    // One rounded normal for every point in space, so a grown copy of a boxy form stays closed at its corners.
    static ArrayMesh Rounded(Mesh mesh)=>Round.GetValue(mesh,from=>{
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

    static void Hemmed(string key,Casting c,Glim[] auras)
    {
        int seed=0;var count=new int[auras.Length];
        foreach(var stage in c.Stages)foreach(var p in stage.Pieces){
            int i=Array.FindIndex(auras,a=>Names(a.Part,p.Name));if(i<0||count[i]>=auras[i].Most)continue;count[i]++;Hemmed(p,auras[i],++seed);
        }
        for(int i=0;i<auras.Length;i++)if(count[i]==0)GD.Print($"EDGE MISSING {key} {auras[i].Part}");
    }
    static void Hemmed(Piece piece,Glim a,int seed)
    {
        var before=piece.Animate;MeshInstance3D? body=null;ShaderMaterial? paint=null;var skins=new List<(MeshInstance3D Node,ShaderMaterial Paint)>();bool flesh=false;
        piece.Animate=(q,l)=>{
            before?.Invoke(q,l);if(Sculpt.Asking)return;
            if(body==null){
                body=q.Node.GetChildren().OfType<MeshInstance3D>().FirstOrDefault(m=>m.Mesh!=null&&m.MaterialOverride is ShaderMaterial s&&Bodies.Contains(s.Shader.ResourcePath.GetFile()));
                if(body==null)return;
                paint=(ShaderMaterial)body.MaterialOverride;flesh=paint.Shader.ResourcePath.GetFile() is "cursed_matter.gdshader" or "enchanted_flesh.gdshader";var form=Rounded(body.Mesh);
                void Add(string shader,float layer){
                    var s=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/"+shader+".gdshader")}.Worn();
                    s.SetShaderParameter("hem",(int)a.Hem);s.SetShaderParameter("glow",new Color(a.Glow));s.SetShaderParameter("core",new Color(a.Core));s.SetShaderParameter("layer",layer);
                    s.SetShaderParameter("reach",a.Reach);s.SetShaderParameter("rag",a.Rag);s.SetShaderParameter("grain",a.Grain);s.SetShaderParameter("power",a.Power);s.SetShaderParameter("seed",seed*2.7f);
                    if(shader=="hem_in")s.SetShaderParameter("bite",a.Bite);if(shader=="hem_soft"){s.SetShaderParameter("skin",new Color(a.Soft!));s.SetShaderParameter("thick",a.Thick);}
                    var m=new MeshInstance3D{Mesh=form,MaterialOverride=s,ExtraCullMargin=2,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};q.Node.AddChild(m);skins.Add((m,s));
                }
                if(a.Soft!=null){Add("hem_soft",0);body.Layers=0;body.CastShadow=GeometryInstance3D.ShadowCastingSetting.Off;}
                else{for(int i=1;i<=a.Layers;i++)Add(a.Dark?"hem_dark":"hem_out",i/(float)a.Layers);if(a.Bite>0)Add("hem_in",0);}
            }
            float now=l+q.StartAt,there=a.When is {} w?Ease(now,w.From,w.From+.15f)*(1-Ease(now,w.To-.2f,w.To)):1;
            float shown=flesh?1-paint!.GetShaderParameter("melt").AsSingle():Math.Clamp(q.Shown,0,1);float fade=there*Math.Clamp(shown,0,1);
            foreach(var (node,s) in skins){node.Transform=body.Transform;node.Visible=body.Visible&&fade>.01f&&!BareMatter;s.SetShaderParameter("fade",fade);s.SetShaderParameter("clock",now);}
        };
    }

    // A review aid. How far the caster's body really went, whatever moved it.
    // Every flat thing a cast lays on the turf, where it lies and how long it shows: the older grounds are made of these.
    static void WatchFloors(string key,Casting c)
    {
        foreach(var stage in c.Stages){
            var told=new List<Action>();
            foreach(var p in stage.Pieces.Where(p=>p.Facing==Facing.Flat)){
                var before=p.Animate;float from=-1,to=0,wide=0;Vector3 at=default;var home=stage;
                p.Animate=(q,l)=>{
                    before?.Invoke(q,l);if(Sculpt.Asking||!q.Node.Visible)return;float t=l+q.StartAt+home.Offset;if(from<0)from=t;to=t;
                    var b=q.Node.GlobalTransform.Basis;at=q.Node.GlobalPosition;wide=Math.Max(wide,Math.Max(b.X.Length(),b.Y.Length())*.5f*Math.Abs(q.Width));
                };
                told.Add(()=>{if(from>=0)GD.Print(FormattableString.Invariant($"FLOOR {key}|{p.Name}|{at.X:0.00}|{at.Z:0.00}|{wide:0.00}|{at.Y:0.00}|{from:0.00}|{to:0.00}"));});
            }
            stage.TreeExiting+=()=>{foreach(var t in told)t();};
        }
    }
    void WatchCaster(string key,Casting c)
    {
        var figure=Figures[c.Who.Id];var body=figure.GetChild<Node3D>(0);var home=figure.GlobalPosition;var high=body.GlobalPosition.Y;var foe=Places[c.Marks[0]];float all=(foe-home).Length(),far=0,up=0,near=all,when=0;
        bool told=false;var watch=figure.CreateTween();watch.TweenMethod(Callable.From<float>(t=>{
            var at=body.GlobalPosition;float d=new Vector2(at.X-home.X,at.Z-home.Z).Length();if(d>far){far=d;when=t;}up=Math.Max(up,at.Y-high);near=Math.Min(near,new Vector2(at.X-foe.X,at.Z-foe.Z).Length());
            if(!told&&t>(c.Contact+.2f)*c.K){told=true;GD.Print(FormattableString.Invariant($"CASTER {key}|{(all>3?"far":"near")}|{far:0.00}|{when:0.00}|{up:0.00}|{near:0.00}|{all:0.00}"));}
        }),0f,c.Length*c.K,c.Length*c.K);
    }
}
