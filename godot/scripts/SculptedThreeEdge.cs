using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Godot;
namespace ScrollsAndSlots;

// Quality rule 59 for films 1053 to 1308: energy takes the hardness off an edge, sometimes. The working began as the lead's HallowedWork.cs.
// The SculptedThreeEdges files hold the choice for every cast: what stays crisp and why, and which bodies are edged or soft.
public partial class Valley
{
    public enum ThreeHem{Flame,Frost,Smoke,Static,Motes,Bloom,Tide}
    /// <summary>Energy on the edge of one body, or on every body whose name starts the same way.</summary>
    public sealed record ThreeRim(string Part,ThreeHem Hem,string Glow,string Core)
    {
        /// <summary>Metres from the body to the outermost wisp.</summary>
        public float Reach{get;init;}=.18f;
        public float Power{get;init;}=1;
        /// <summary>How far in from the outline the body's own edge burns, 0 to 1.</summary>
        public float Bite{get;init;}=.45f;
        public float Rag{get;init;}=1;
        public float Grain{get;init;}=5;
        /// <summary>Takes light away instead of giving it.</summary>
        public bool Dark{get;init;}
        /// <summary>Authored seconds. Left out, it is there as long as the body.</summary>
        public (float From,float To)? When{get;init;}
        public int Layers{get;init;}=2;
        /// <summary>The colour of a body with no hard surface at all. Left out, the body stays solid.</summary>
        public string? Soft{get;init;}
        public float Thick{get;init;}=.9f;
        /// <summary>A moving skin keeps its own power and loses its cut edge: how far in it comes apart, 0 to 1. Reach is then how far it swells.</summary>
        public float Melt{get;init;}
        /// <summary>For a moving skin that is a tongue: hot and whole at its foot, torn to nothing toward its end, 0 to 1.</summary>
        public float Tongue{get;init;}
        public int Most{get;init;}=12;
    }
    static readonly Dictionary<string,(string Crisp,ThreeRim[] Rims)> ThreeEdges=[];
    static readonly bool ThreeCrisp=OS.GetCmdlineUserArgs().Contains("--three-crisp");
    /// <param name="crisp">What stays hard in this cast, and why.</param>
    static void ThreeEdge(string key,string crisp,params ThreeRim[] rims)=>ThreeEdges.Add(key,(crisp,rims));
    static ThreeRim ThreeWisp(string part,ThreeHem hem,string glow,string core,float reach=.18f,float bite=.45f,float power=1,float grain=5,int most=12,float rag=1,int layers=2)=>
        new(part,hem,glow,core){Reach=reach,Bite=bite,Power=power,Grain=grain,Most=most,Rag=rag,Layers=layers};
    static ThreeRim ThreeShade(string part,string glow,float reach=.2f,float power=1,float grain=5,int most=12)=>new(part,ThreeHem.Smoke,glow,glow){Reach=reach,Bite=0,Power=power,Grain=grain,Most=most,Dark=true};
    static ThreeRim ThreeCloud(string part,ThreeHem hem,string skin,string glow,string core,float reach=.16f,float thick=.9f,float power=.8f,float grain=5,int most=12)=>
        new(part,hem,glow,core){Soft=skin,Reach=reach,Thick=thick,Power=power,Grain=grain,Most=most};

    static ThreeRim ThreeMelt(string part,float melt=.6f,float swell=.04f,float grain=5,int most=12)=>new(part,ThreeHem.Tide,"ffffff","ffffff"){Melt=melt,Reach=swell,Grain=grain,Most=most};
    static ThreeRim ThreeFlame(string part,float swell=.04f,float grain=5,int most=12,float tongue=1)=>ThreeMelt(part,.6f,swell,grain,most) with{Tongue=tongue};

    // Fire, water, the void and loose snow have no cut edge in any of my grounds either.
    static readonly ThreeRim[] ThreeBedRims=[
        ThreeFlame("Ground flame",.05f,5,60),ThreeFlame("Candle flame",.01f,5,40,.8f),ThreeMelt("Water lip",1.05f,.03f,11,6),ThreeFlame("Rift tongue",.02f,6,40,.55f),ThreeMelt("Drift heap|Drift puff",.6f,.09f,5,280)];
    // Every shader asked for here is kept. The engine can lose hold of one that is dropped and asked for again in the same moment ("Handle is not initialized"),
    // and that stops a cast half built. The weapon's own shader is asked for once a cast by Infuse, so it is kept too.
    static readonly Dictionary<string,Shader> ThreeShaders=[];
    static Shader ThreeShaderOf(string name)
    {
        if(ThreeShaders.Count==0&&name!="infuse")ThreeShaderOf("infuse");
        return ThreeShaders.TryGetValue(name,out var s)?s:ThreeShaders[name]=GD.Load<Shader>("res://shaders/"+name+".gdshader");
    }
    static void ThreeEdging()
    {
        foreach(var part in typeof(Valley).GetMethods(BindingFlags.Static|BindingFlags.NonPublic).Where(m=>m.Name.StartsWith("ThreeEdgesOf",StringComparison.Ordinal)&&m.GetParameters().Length==0))part.Invoke(null,null);
        if(ThreeCrisp)return;
        foreach(var (key,(_,rims)) in ThreeEdges){
            if(!BookEffects.TryGetValue(key,out var plain))continue;
            ThreeRim[] all=[..rims,..ThreeBedRims];
            BookEffects[key]=plain with{Build=(v,c)=>{float release=plain.Build(v,c);if(!BareMatter)ThreeHemmed(key,c,all,rims.Length);return release;}};
        }
    }

    // The open edges of a moving skin: u at 0 and 1, then v at 0 and 1. A seam that closes is no edge, and neither is a point.
    static Vector4 ThreeBrink(Piece p)
    {
        if(!ThreePaths.TryGetValue(p,out var path)||path.Skin is not {} at)return Vector4.One;
        float t=path.Start+(path.End-path.Start)*.45f;
        // How wide a line opens around its own middle. A pole that only wobbles along its axis does not count as a mouth.
        float Wide(Func<float,Vector3> line){var mid=Vector3.Zero;for(int i=0;i<16;i++)mid+=line(i/16f)/16;float sum=0;for(int i=0;i<16;i++)sum+=line(i/16f).DistanceTo(mid)/16;return sum;}
        float round=Math.Max(Wide(u=>at(u,.5f,t)),.0005f),first=Wide(u=>at(u,0,t)),last=Wide(u=>at(u,1,t));bool shut=at(0,.5f,t).DistanceTo(at(1,.5f,t))<Math.Max(.02f,round*.1f);
        return new(shut?0:1,shut?0:1,first>round*.36f?1:0,last>round*.36f?1:0);
    }

    // How thick a skin is at its middle and how long it runs, so a thin stream of air is not blown up into a pipe.
    static (float Girth,float Length) ThreeGirth(Piece p)
    {
        if(!ThreePaths.TryGetValue(p,out var path)||path.Skin is not {} at)return (1,1);
        float t=path.Start+(path.End-path.Start)*.45f,girth=0,length=0;Vector3 Mid(float v){var m=Vector3.Zero;for(int i=0;i<16;i++)m+=at(i/16f,v,t)/16;return m;}
        var mid=Mid(.5f);for(int i=0;i<16;i++)girth+=at(i/16f,.5f,t).DistanceTo(mid)/16;for(int i=0;i<12;i++)length+=Mid(i/12f).DistanceTo(Mid((i+1)/12f));
        return (Math.Max(girth,.01f),length);
    }

    static readonly string[] ThreeBodies=["cursed_matter.gdshader","sculpt_solid.gdshader","enchanted_flesh.gdshader","enchanted_solid.gdshader"];
    static readonly ConditionalWeakTable<Mesh,ArrayMesh> ThreeRoundForms=[];
    // One rounded normal for every point in space, so a grown copy of a boxy form stays closed at its corners.
    static ArrayMesh ThreeRoundForm(Mesh mesh)=>ThreeRoundForms.GetValue(mesh,from=>{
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

    static void ThreeHemmed(string key,Casting c,ThreeRim[] rims,int own)
    {
        int seed=0;var count=new int[rims.Length];
        foreach(var stage in c.Stages)foreach(var p in stage.Pieces.ToArray()){
            int i=Array.FindIndex(rims,a=>Names(a.Part,p.Name));if(i<0||count[i]>=rims[i].Most)continue;count[i]++;ThreeHemmed(p,rims[i],++seed);
        }
        for(int i=0;i<own;i++)if(count[i]==0)GD.Print($"EDGE MISSING {key} {rims[i].Part}");
    }
    static void ThreeHemmed(Piece piece,ThreeRim a,int seed)
    {
        var before=piece.Animate;MeshInstance3D? body=null;ShaderMaterial? paint=null;var coats=new List<(MeshInstance3D Node,ShaderMaterial Paint)>();bool flesh=false,moving=false;
        piece.Animate=(q,l)=>{
            before?.Invoke(q,l);
            if(body==null){
                foreach(var m in q.Node.GetChildren().OfType<MeshInstance3D>()){
                    if(m.Mesh==null)continue;
                    if(m.MaterialOverride is ShaderMaterial s&&ThreeBodies.Contains(s.Shader.ResourcePath.GetFile())){body=m;paint=s;break;}
                    // A moving skin makes its form again on every frame, so the coat shares the live form.
                    if(m.GetSurfaceOverrideMaterialCount()>0&&m.GetSurfaceOverrideMaterial(0) is ShaderMaterial wet&&wet.Shader.ResourcePath.GetFile() is "three_matter.gdshader" or "three_worked.gdshader"){body=m;paint=(ShaderMaterial)m.GetSurfaceOverrideMaterial(0);moving=true;break;}
                }
                if(body==null)return;
                if(a.Melt>0){
                    if(!moving){GD.Print($"EDGE WRONG {q.Name} is no moving skin");return;}
                    if(paint!.Shader.ResourcePath.EndsWith("three_matter.gdshader")){
                        if(a.Tongue>0){paint.Shader=ThreeShaderOf("three_hem_flame");paint.Worn();paint.SetShaderParameter("melt_grain",a.Grain);paint.SetShaderParameter("swell",a.Reach);paint.SetShaderParameter("tongue",a.Tongue);paint.SetShaderParameter("heat",a.Tongue<.6f?0f:1f);return;}
                        bool airy=paint.GetShaderParameter("soft").AsSingle()>0;var open=ThreeBrink(q);
                        // A closed ball or jet has no open edge to fray, so it is drawn as drift, and a burning one as fire.
                        if(!airy&&open==Vector4.Zero)paint.SetShaderParameter("heat",paint.GetShaderParameter("glow").AsSingle()>=.9f?1f:0f);
                        else if(!airy){paint.Shader=ThreeShaderOf("three_hem_open");paint.Worn();paint.SetShaderParameter("brink",open);paint.SetShaderParameter("melt",a.Melt);paint.SetShaderParameter("melt_grain",a.Grain);return;}
                        var (girth,length)=ThreeGirth(q);paint.Shader=ThreeShaderOf("three_hem_drift");paint.Worn();paint.SetShaderParameter("melt",a.Melt);paint.SetShaderParameter("swell",Math.Min(a.Reach,girth*.3f));paint.SetShaderParameter("jet",length>girth*8?1f:0f);return;}
                    paint.Shader=ThreeShaderOf("three_hem_melt");paint.Worn();paint.SetShaderParameter("melt",a.Melt);paint.SetShaderParameter("melt_grain",a.Grain);paint.SetShaderParameter("swell",a.Reach);paint.SetShaderParameter("tongue",a.Tongue);paint.SetShaderParameter("brink",ThreeBrink(q));return;
                }
                flesh=!moving&&paint!.Shader.ResourcePath.GetFile() is "cursed_matter.gdshader" or "enchanted_flesh.gdshader";var form=moving?body.Mesh:ThreeRoundForm(body.Mesh);
                void Add(string shader,float layer){
                    var s=new ShaderMaterial{Shader=ThreeShaderOf("three_"+shader)}.Worn();
                    s.SetShaderParameter("hem",(int)a.Hem);s.SetShaderParameter("glow",new Color(a.Glow));s.SetShaderParameter("core",new Color(a.Core));s.SetShaderParameter("layer",layer);
                    s.SetShaderParameter("reach",a.Reach);s.SetShaderParameter("rag",a.Rag);s.SetShaderParameter("grain",a.Grain);s.SetShaderParameter("power",a.Power);s.SetShaderParameter("seed",seed*2.7f);
                    if(shader=="hem_in")s.SetShaderParameter("bite",a.Bite);if(shader=="hem_soft"){s.SetShaderParameter("skin",new Color(a.Soft!));s.SetShaderParameter("thick",a.Thick);}
                    var m=new MeshInstance3D{Mesh=form,MaterialOverride=s,ExtraCullMargin=2,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};q.Node.AddChild(m);coats.Add((m,s));
                }
                if(a.Soft!=null){Add("hem_soft",0);body.Layers=0;body.CastShadow=GeometryInstance3D.ShadowCastingSetting.Off;}
                else{for(int i=1;i<=a.Layers;i++)Add(a.Dark?"hem_dark":"hem_out",i/(float)a.Layers);if(a.Bite>0)Add("hem_in",0);}
            }
            if(a.Melt>0)return;
            float now=l+q.StartAt,there=a.When is {} span?Ease(now,span.From,span.From+.15f)*(1-Ease(now,span.To-.2f,span.To)):1;
            float shown=moving?paint!.GetShaderParameter("fade").AsSingle():flesh?1-paint!.GetShaderParameter("melt").AsSingle():Math.Clamp(q.Shown,0,1);float fade=there*Math.Clamp(shown,0,1);
            foreach(var (node,s) in coats){node.Transform=body.Transform;node.Visible=body.Visible&&fade>.01f;s.SetShaderParameter("fade",fade);s.SetShaderParameter("clock",now);}
        };
    }
}
