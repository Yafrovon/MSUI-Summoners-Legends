using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Arpg.Client.Vfx;
namespace ScrollsAndSlots;

// Quality rule 58: the object itself is magical. A finished cast keeps its forms, motion, timing and sound, and
// each of its bodies is given a power that lives in the material. A design names the body, the pattern the power
// takes inside it, where it enters, which way it runs, when it has gathered and when it has been spent.
public partial class Valley
{
    public enum Craft{Fissure,Grain,Runes,Stars,Crystal,Weave,Stream,Frost,Scales,Comb,Traces,Vines,Storm,Char}

    /// <param name="Part">The body's name in the cast, or the start of it.</param>
    /// <param name="Glow">The colour of the power. <paramref name="Core"/> is its hottest part.</param>
    public sealed record Matter(string Part,Craft Craft,string Glow,string Core)
    {
        /// <summary>Pattern cells across the body's longest side.</summary>
        public float Cells{get;init;}=4;
        /// <summary>Half the width of a lit line, as a share of one cell.</summary>
        public float Width{get;init;}=.07f;
        public float Power{get;init;}=1;
        /// <summary>How far under the skin the second layer lies, as a share of the longest side, and how strongly it shows.</summary>
        public float Deep{get;init;}=.08f;
        public float Inner{get;init;}=.35f;
        /// <summary>How far the skin parts along the lines, as a share of one cell. The light inside shows through.</summary>
        public float Gap{get;init;}
        public float Relief{get;init;}=.6f;
        /// <summary>The way the power runs, in the body's own axes. Left out, it spreads from the middle.</summary>
        public Vector3 Way{get;init;}
        /// <summary>Where it enters. Left out, it is the end that <see cref="Way"/> leads away from.</summary>
        public Vector3? From{get;init;}
        public float Span{get;init;}
        /// <summary>Authored seconds. Left out, it gathers from the body's arrival to just before the contact and is spent after it.</summary>
        public (float From,float To)? Gather{get;init;}
        public (float From,float To)? Spend{get;init;}
        public bool Keeps{get;init;}
        public float Dull{get;init;}=.55f;
        public float Beat{get;init;}=4;
        /// <summary>An end of the body that is still being made: a direction and how much of the body, 0 to 1, is whole.</summary>
        public Vector3 Fray{get;init;}
        public float Whole{get;init;}=1;
        public (float From,float To,float Whole)? Mend{get;init;}
        public string? Base{get;init;}
        public string? Second{get;init;}
        public float? Gloss{get;init;}
        public float? Metal{get;init;}
        /// <summary>Another form for the same place, for a body that read as a toy.</summary>
        public Func<ArrayMesh>? Form{get;init;}
    }
    /// <summary>A review switch. Hides everything a cast shows except its worked bodies.</summary>
    public static bool BareMatter;
    static readonly bool PlainTurf=OS.GetCmdlineUserArgs().Contains("--plain-turf");
    static readonly bool ListMatter=OS.GetCmdlineUserArgs().Contains("--list-matter");
    static readonly Dictionary<string,Matter[]> Worked=[];
    static void Work(string key,params Matter[] parts)=>Worked.Add(key,parts);
    static void InstallMatter()
    {
        WorkMatter();
        foreach(var key in BookEffects.Keys.ToArray()){
            if(!Worked.TryGetValue(key.StartsWith("retained:")?key[9..]:key,out var parts)){if(!ListMatter&&!ProbeGround)continue;parts=[];}
            if(key.StartsWith("kind:")||key.StartsWith("rule:"))continue;
            var plain=BookEffects[key];
            BookEffects[key]=plain with{Build=(v,c)=>{float release=plain.Build(v,c);v.Enchant(key,c,parts);if(!BareMatter&&!PlainTurf&&Turfs.TryGetValue(key.StartsWith("retained:")?key[9..]:key,out var turfs))v.OpenGround(key,c,turfs);if(ProbeGround)Probe(key,c);return release;}};
        }
    }
    static partial void WorkMatter();

    static float ContactOf(string key)=>BookStudies[key].Slot switch{1=>.72f,2=>1.05f,_=>1.6f};
    void Enchant(string key,Casting c,Matter[] parts)
    {
        var kept=new HashSet<Piece>();int seed=0;
        foreach(var stage in c.Stages)foreach(var p in stage.Pieces){
            if(ListMatter)ListPiece(key,p);
            var work=parts.FirstOrDefault(m=>p.Name.StartsWith(m.Part,StringComparison.Ordinal));
            if(work==null)continue;
            Infuse(p,work,ContactOf(key),++seed);
            for(var up=p;up!=null;up=up.Parent)kept.Add(up);
        }
        foreach(var m in parts)if(!c.Stages.Any(s=>s.Pieces.Any(p=>p.Name.StartsWith(m.Part,StringComparison.Ordinal))))GD.Print($"MATTER MISSING {key} {m.Part}");
        if(!BareMatter)return;
        foreach(var stage in c.Stages)foreach(var p in stage.Pieces.Where(p=>!kept.Contains(p)))p.Animate=(q,_)=>q.Node.Visible=false;
        foreach(var spark in GetChildren().OfType<VfxNode>())spark.Visible=false;
    }
    // Tells the review sheet where a worked body stands on the screen.
    static void Frame(Piece piece,MeshInstance3D body)
    {
        if(!piece.Node.IsVisibleInTree()||body.GetViewport().GetCamera3D() is not {} camera)return;
        var box=body.Mesh.GetAabb();Vector2 lo=new(1e6f,1e6f),hi=-lo;
        for(int k=0;k<8;k++){var at=camera.UnprojectPosition(body.GlobalTransform*box.GetEndpoint(k));lo=lo.Min(at);hi=hi.Max(at);}
        GD.Print($"BOX {Engine.GetProcessFrames()} {lo.X:0} {lo.Y:0} {hi.X:0} {hi.Y:0}");
    }
    static void ListPiece(string key,Piece p)
    {
        var before=p.Animate;bool told=false;
        p.Animate=(q,l)=>{
            before?.Invoke(q,l);if(told)return;told=true;
            foreach(var body in q.Node.GetChildren().OfType<MeshInstance3D>()){
                var paint=body.MaterialOverride as ShaderMaterial;var name=paint?.Shader?.ResourcePath.GetFile()??"none.gdshader";if(name is "sculpt_glow.gdshader" or "sculpt_mask.gdshader")continue;
                var box=body.Mesh.GetAabb();var tint=name=="cursed_matter.gdshader"?paint!.GetShaderParameter("base").AsColor():name=="sculpt_solid.gdshader"?q.Colour:Colors.Black;
                GD.Print($"MATTER {key}|{q.Name}|{name[..^9]}|{q.StartAt:0.00}|{q.StartAt+q.Duration:0.00}|{box.Position.X:0.00},{box.Position.Y:0.00},{box.Position.Z:0.00}|{box.Size.X:0.00},{box.Size.Y:0.00},{box.Size.Z:0.00}|{tint.ToHtml(false)}");
            }
        };
    }
    static void Infuse(Piece piece,Matter m,float hit,int seed)
    {
        var before=piece.Animate;ShaderMaterial? paint=null;ShaderMaterial? fire=null;MeshInstance3D? body=null,heart=null;bool solid=false;float reach=1,low=0,extent=1;
        float born=piece.StartAt,ends=piece.EndAtDuration?piece.StartAt+piece.Duration:hit+.9f;
        bool early=ends<hit+.2f;
        var gather=m.Gather??(born+.05f,early?born+Math.Max(.15f,(ends-born)*.55f):Math.Max(born+.2f,hit-.05f));var spend=m.Spend??(early?(ends+1,ends+2):(hit+.12f,Math.Max(hit+.4f,ends)));
        piece.Animate=(q,l)=>{
            before?.Invoke(q,l);
            if(paint==null){
                foreach(var part in q.Node.GetChildren().OfType<MeshInstance3D>())if(part.MaterialOverride is ShaderMaterial s&&s.Shader.ResourcePath.GetFile() is "cursed_matter.gdshader" or "sculpt_solid.gdshader"){body=part;break;}
                if(body==null)return;
                paint=(ShaderMaterial)body.MaterialOverride;solid=paint.Shader.ResourcePath.EndsWith("sculpt_solid.gdshader");
                paint.Shader=GD.Load<Shader>(solid?"res://shaders/enchanted_solid.gdshader":"res://shaders/enchanted_flesh.gdshader");paint.Worn();
                if(m.Form!=null)body.Mesh=m.Form();
                var box=body.Mesh.GetAabb();reach=Math.Max(box.Size.X,Math.Max(box.Size.Y,box.Size.Z));
                void Set(ShaderMaterial to){
                    float size=m.Cells/reach;to.SetShaderParameter("craft",(int)m.Craft);to.SetShaderParameter("glow",new Color(m.Glow));to.SetShaderParameter("core",new Color(m.Core));
                    to.SetShaderParameter("scale",size);to.SetShaderParameter("width",m.Width);to.SetShaderParameter("power",m.Power);to.SetShaderParameter("deep",m.Deep*reach);to.SetShaderParameter("inner",m.Inner);
                    to.SetShaderParameter("gap",m.Gap);to.SetShaderParameter("relief",m.Relief);to.SetShaderParameter("dull",m.Dull);to.SetShaderParameter("beat",m.Beat);to.SetShaderParameter("seed",seed*3.7f);
                    var way=m.Way.LengthSquared()>.01f?m.Way.Normalized():Vector3.Zero;var middle=box.GetCenter();float span=way==Vector3.Zero?box.Size.Length()*.5f:Math.Abs(way.X)*box.Size.X+Math.Abs(way.Y)*box.Size.Y+Math.Abs(way.Z)*box.Size.Z;
                    to.SetShaderParameter("way",way);to.SetShaderParameter("source",m.From??middle-way*(span*.5f));to.SetShaderParameter("span",m.Span>0?m.Span:span);
                }
                Set(paint);
                if(m.Base!=null)paint.SetShaderParameter(solid?"tint":"base",new Color(m.Base));if(m.Second!=null)paint.SetShaderParameter("second",new Color(m.Second));
                if(m.Gloss is {} g)paint.SetShaderParameter("gloss",g);if(m.Metal is {} t)paint.SetShaderParameter("metal",t);
                if(m.Fray!=Vector3.Zero){var f=m.Fray.Normalized();extent=Math.Abs(f.X)*box.Size.X+Math.Abs(f.Y)*box.Size.Y+Math.Abs(f.Z)*box.Size.Z;low=f.Dot(box.GetCenter())-extent*.5f;}
                if(m.Gap>0){
                    fire=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/enchanted_core.gdshader")}.Worn();Set(fire);fire.SetShaderParameter("shrink",reach*.022f);
                    q.Node.AddChild(heart=new MeshInstance3D{Mesh=body.Mesh,MaterialOverride=fire,ExtraCullMargin=6,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
                }
            }
            float now=l+q.StartAt;float full=Ease(now,gather.From,gather.To)*1.3f,gone=m.Keeps?0:Ease(now,spend.From,spend.To)*1.3f;
            float whole=m.Whole;if(m.Mend is {} mend)whole=Mathf.Lerp(m.Whole,mend.Whole,Ease(now,mend.From,mend.To));
            void Beat(ShaderMaterial to){
                to.SetShaderParameter("charge",full);to.SetShaderParameter("spend",gone);
                if(m.Fray!=Vector3.Zero){var f=m.Fray.Normalized();to.SetShaderParameter("fray",new Vector4(f.X,f.Y,f.Z,low+extent*whole+(whole>=1?1:0)));}
            }
            Beat(paint);if(solid){paint.SetShaderParameter("beatclock",now);if(m.Base!=null)paint.SetShaderParameter("tint",new Color(m.Base));}
            if(fire!=null){Beat(fire);fire.SetShaderParameter("clock",now);fire.SetShaderParameter("melt",solid?1-Math.Max(0,q.Shown):paint.GetShaderParameter("melt"));heart!.Transform=body!.Transform;heart.Visible=body.Visible;}
            if(BareMatter)Frame(q,body!);
        };
    }
}
