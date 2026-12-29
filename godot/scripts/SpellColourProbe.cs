using Godot;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using War;
namespace ScrollsAndSlots;

// The colour check's eyes, for quality rule 13. A review aid that does nothing unless a sculpt tour is started with
// --colour-read FOLDER. It writes one line a spell with the final colour of everything the spell put in the scene:
// pieces, custom materials, sparks, ground, lamps and overlays on a fighter. That part needs no window.
// With a window it also films the spell alone on black, with the party, the lawn and the menu hidden, because a colour
// written inside a shader file can only be seen drawn. tools/roster-map/design/visuals/spell_colour.py judges both.
public partial class WarGame
{
    static readonly bool ColourRead=OS.GetCmdlineUserArgs().Contains("--colour-read");
    const int ColourSpan=36,ColourCast=3,ColourRate=10;
    sealed class Reading
    {
        public string Name="",Shader="",Kind="";
        public bool Natural,Untoned,Overlay;
        public float Sum,Most,From=-1,To;
        public int Seen;
        public Dictionary<string,Color> Colours=[];
        public Dictionary<string,float> Numbers=[];
    }
    List<Node>? colourFresh;
    Dictionary<ulong,Reading> colourOf=[];
    Dictionary<MeshInstance3D,(Material?,Material?)> colourBodies=[];
    Dictionary<Node3D,(Sculpt Stage,Piece Piece)> colourPivots=[];
    readonly HashSet<ulong> colourMapped=[];
    SceneTree.NodeAddedEventHandler? colourWatch;
    StreamWriter? colourOut;
    string colourKey="";
    School colourSchool;
    // Pictures, only when there is a window.
    readonly List<(Image Alone,Image? Whole)> colourFilm=[];
    Godot.Environment? colourEnv,colourSceneEnv;
    int colourShows;
    static readonly Dictionary<Shader,(string Type,string Name,bool Colour,float[]? Default)[]> colourUniforms=[];

    void ColourBegin(string key,School school)
    {
        colourKey=key;colourSchool=school;colourOf=[];colourPivots=[];colourMapped.Clear();colourBodies=[];colourFresh=[];colourShows=0;
        foreach(var (a,b) in colourFilm){a.Dispose();b?.Dispose();}
        colourFilm.Clear();
        bool window=DisplayServer.GetName()!="headless";
        foreach(var figure in valley.Figures.Values)
            foreach(var body in figure.FindChildren("*","MeshInstance3D",true,false).OfType<MeshInstance3D>())
                colourBodies[body]=(body.MaterialOverlay,body.MaterialOverride);
        if(window){
            // Whatever stood in the scene before the spell goes to a layer of its own.
            foreach(var old in valley.FindChildren("*","VisualInstance3D",true,false).OfType<VisualInstance3D>())
                if(old is not Light3D&&old.Layers!=0)old.Layers=1u<<18;
            colourSceneEnv=valley.GetChildren().OfType<WorldEnvironment>().First().Environment;
            colourEnv=(Godot.Environment)colourSceneEnv.Duplicate();
            colourEnv.BackgroundMode=Godot.Environment.BGMode.Color;colourEnv.BackgroundColor=Colors.Black;
            colourEnv.FogEnabled=false;colourEnv.GlowEnabled=false;colourEnv.AmbientLightColor=Colors.White;
        }
        if(colourWatch==null){
            colourWatch=n=>{if(colourFresh!=null&&n is GeometryInstance3D or Light3D or Sculpt)colourFresh!.Add(n);};
            GetTree().NodeAdded+=colourWatch;
        }
    }
    void ColourStep(int tick)
    {
        if(colourFresh==null)return;
        bool window=DisplayServer.GetName()!="headless";
        if(window)ColourPicture(tick);
        ColourSample((tick-ColourCast)/(float)ColourRate);
        if(tick==ColourSpan-1)ColourWrite(window);
    }
    // The picture of the frame drawn last, and what the next frame is to show.
    void ColourPicture(int tick)
    {
        if(colourShows!=0){
            var shot=GetViewport().GetTexture().GetImage();
            if(colourShows==1){shot.Resize(192,108,Image.Interpolation.Bilinear);shot.Convert(Image.Format.Rgb8);colourFilm.Add((shot,null));}
            else{shot.Resize(480,270,Image.Interpolation.Lanczos);shot.Convert(Image.Format.Rgb8);if(colourFilm.Count>0)colourFilm[^1]=(colourFilm[^1].Alone,shot);else shot.Dispose();}
        }
        colourShows=tick>=ColourSpan-2?0:tick%2==1?1:2;
        bool alone=colourShows==1;
        valley.Camera.CullMask=alone?0xFFFFFu&~(1u<<18):0xFFFFFu;
        valley.Camera.Environment=alone?colourEnv:null;
        GetViewport().CanvasCullMask=alone?0u:0xFFFFFFFFu;
        var sun=valley.GetChildren().OfType<DirectionalLight3D>().FirstOrDefault();
        if(sun!=null){if(alone){sun.SetMeta("was",sun.LightColor);sun.LightColor=Colors.White;}else if(sun.HasMeta("was"))sun.LightColor=sun.GetMeta("was").AsColor();}
    }
    void ColourSample(float now)
    {
        var camera=valley.Camera;
        foreach(var node in colourFresh!){
            if(!IsInstanceValid(node)||!node.IsInsideTree())continue;
            if(node is Sculpt stage){
                if(colourMapped.Contains(stage.GetInstanceId())&&now>.5f)continue;
                colourMapped.Add(stage.GetInstanceId());
                foreach(var p in stage.Pieces)if(p.Pivot!=null)colourPivots.TryAdd(p.Pivot,(stage,p));
                continue;
            }
            if(node is Light3D lamp){
                if(!lamp.IsVisibleInTree()||lamp.LightEnergy<.02f)continue;
                var l=Of(lamp,"lamp");l.Shader="lamp";
                float strength=lamp.LightEnergy*(lamp is OmniLight3D o?o.OmniRange*o.OmniRange:4);
                Mark(l,strength,now);if(strength>=l.Most)l.Colours["light"]=lamp.LightColor;
                continue;
            }
            var body=(GeometryInstance3D)node;
            if(!body.IsVisibleInTree()||body.Layers==0)continue;
            float area=Area(body,camera);
            if(area<=.5f)continue;
            Read(body,area,now);
        }
        foreach(var (body,(overlay,cover)) in colourBodies){
            if(!IsInstanceValid(body)||!body.IsVisibleInTree())continue;
            if(body.MaterialOverlay!=null&&body.MaterialOverlay!=overlay)Over(body,body.MaterialOverlay);
            if(body.MaterialOverride!=null&&body.MaterialOverride!=cover)Over(body,body.MaterialOverride);
        }
        void Over(MeshInstance3D body,Material paint)
        {
            float area=Area(body,camera);if(area<=.5f)return;
            var r=Of(body,"overlay");r.Overlay=true;Mark(r,area,now);if(area>=r.Most)Paint(r,paint);
        }
    }
    Reading Of(Node node,string kind)
    {
        ulong id=node.GetInstanceId();
        if(colourOf.TryGetValue(id,out var r))return r;
        r=new(){Kind=kind};
        // The nearest named piece says what this is and whether the palette was skipped.
        for(Node? up=node;up!=null&&up!=valley;up=up.GetParent())
            if(up is Node3D at&&colourPivots.TryGetValue(at,out var own)){r.Name=own.Piece.Name;r.Natural=own.Piece.Natural;r.Untoned=own.Stage.Tone==null;break;}
        if(r.Name=="")r.Name=node.GetParent()?.Name+"/"+node.Name;
        return colourOf[id]=r;
    }
    static void Mark(Reading r,float area,float now)
    {
        if(r.From<0)r.From=now;
        r.To=now;r.Seen++;r.Sum+=area;r.Most=Math.Max(r.Most,area);
    }
    // Share of the picture that the body's box covers, in points of a 480 by 270 frame.
    static float Area(GeometryInstance3D body,Camera3D camera)
    {
        Aabb box;int many=1;
        switch(body){
            case CpuParticles3D dust:
                if(!dust.Emitting||dust.Mesh==null)return 0;
                box=dust.Mesh.GetAabb();many=Math.Max(1,dust.Amount/2);break;
            case GpuParticles3D mist:
                if(!mist.Emitting||mist.DrawPass1==null)return 0;
                box=mist.DrawPass1.GetAabb();many=Math.Max(1,mist.Amount/2);break;
            case MultiMeshInstance3D set:if(set.Multimesh==null)return 0;box=set.Multimesh.GetAabb();break;
            case MeshInstance3D one:if(one.Mesh==null)return 0;box=one.Mesh.GetAabb();break;
            default:box=body.GetAabb();break;
        }
        var at=body.GlobalTransform;if(!at.IsFinite())return 0;
        Vector2 lo=new(1e6f,1e6f),hi=-lo;var screen=body.GetViewport().GetVisibleRect().Size;
        for(int k=0;k<8;k++){
            var spot=at*box.GetEndpoint(k);if(camera.IsPositionBehind(spot))return 0;
            var s=camera.UnprojectPosition(spot)/screen*new Vector2(480,270);lo=lo.Min(s);hi=hi.Max(s);
        }
        if(many==1){lo=lo.Max(Vector2.Zero);hi=hi.Min(new Vector2(480,270));}
        return lo.X>=hi.X||lo.Y>=hi.Y?0:(hi.X-lo.X)*(hi.Y-lo.Y)*many;
    }
    void Read(GeometryInstance3D body,float area,float now)
    {
        var r=Of(body,body is CpuParticles3D or GpuParticles3D?"sparks":"piece");
        Mark(r,area,now);
        var paints=new List<Material>();
        if(body.MaterialOverride!=null)paints.Add(body.MaterialOverride);
        else switch(body){
            case MeshInstance3D m:
                for(int s=0;s<m.Mesh.GetSurfaceCount();s++)if((m.GetSurfaceOverrideMaterial(s)??m.Mesh.SurfaceGetMaterial(s)) is {} own)paints.Add(own);
                break;
            case MultiMeshInstance3D set:if(set.Multimesh.Mesh?.SurfaceGetMaterial(0) is {} each)paints.Add(each);break;
            case CpuParticles3D dust:if(dust.Mesh.SurfaceGetMaterial(0) is {} grain)paints.Add(grain);break;
            case GpuParticles3D mist:if(mist.DrawPass1.SurfaceGetMaterial(0) is {} drop)paints.Add(drop);break;
        }
        if(body is CpuParticles3D {Color:var ink})r.Colours["particle"]=ink;
        if(body is CpuParticles3D {ColorRamp:{} ramp})for(int i=0;i<ramp.Colors.Length;i++)if(ramp.Colors[i].A>.05f)r.Colours["ramp"+i]=ramp.Colors[i];
        foreach(var paint in paints)Paint(r,paint);
        if(body.MaterialOverlay!=null)Paint(r,body.MaterialOverlay);
    }
    // Colours are added up over the visible time, so one that changes in flight keeps each of its faces.
    static void Paint(Reading r,Material paint)
    {
        void Set(string name,Color c)
        {
            if(r.Colours.TryGetValue(name,out var had)&&(Math.Abs(had.R-c.R)+Math.Abs(had.G-c.G)+Math.Abs(had.B-c.B))>.25f){for(int k=2;k<6;k++)if(r.Colours.TryAdd(name+"~"+k,c))return;return;}
            r.Colours.TryAdd(name,c);
        }
        if(paint is BaseMaterial3D plain){
            r.Shader=plain.BlendMode==BaseMaterial3D.BlendModeEnum.Add?"standard-glow":"standard";
            Set("albedo",plain.AlbedoColor);if(plain.EmissionEnabled)Set("emission",plain.Emission);
            if(plain.AlbedoTexture is {} art)r.Numbers["texture"]=1;
            return;
        }
        if(paint is not ShaderMaterial made||made.Shader==null)return;
        r.Shader=made.Shader.ResourcePath.GetFile().Replace(".gdshader","");if(r.Shader=="")r.Shader="unnamed";
        // The colour as it leaves the shader, after the element is put on.
        float mark=made.GetShaderParameter("elem_on").AsSingle();int worn=(int)mark;bool toned=worn>0&&made.GetShaderParameter("elem_pale").AsVector4().W<.4f;bool light=made.Shader.Code.Contains("unshaded");
        foreach(var (type,name,colour,normal) in Uniforms(made.Shader)){
            var v=made.GetShaderParameter(name);
            if(type is "vec3" or "vec4"){
                Color c;
                if(v.VariantType==Variant.Type.Color)c=v.AsColor();
                else if(v.VariantType==Variant.Type.Vector3){var x=v.AsVector3();c=new(x.X,x.Y,x.Z);}
                else if(v.VariantType==Variant.Type.Vector4){var x=v.AsVector4();c=new(x.X,x.Y,x.Z,x.W);}
                else if(normal is {Length:>=3})c=new(normal[0],normal[1],normal[2]);
                else continue;
                if(colour||v.VariantType==Variant.Type.Color)Set(name,worn<1?c:ElementWear.Worn(new((School)(worn-1),mark>worn),c,!light&&name is not ("glow" or "core" or "vein" or "heart" or "spark" or "light"),toned));
            }else if(type is "float" or "int" or "bool"){
                float x=v.VariantType switch{Variant.Type.Nil=>normal?[0]??0,Variant.Type.Bool=>v.AsBool()?1:0,_=>v.AsSingle()};
                if(name is not ("clock" or "seed" or "beatclock"))r.Numbers[name]=r.Numbers.TryGetValue(name,out var had)?Math.Max(had,x):x;
            }
        }
    }
    static (string,string,bool,float[]?)[] Uniforms(Shader shader)
    {
        if(colourUniforms.TryGetValue(shader,out var known))return known;
        string code=shader.Code;
        foreach(Match file in Regex.Matches(code,"#include \"([^\"]+)\"")){
            var path=file.Groups[1].Value;if(!path.StartsWith("res://"))path="res://shaders/"+path;
            using var more=Godot.FileAccess.Open(path,Godot.FileAccess.ModeFlags.Read);if(more!=null)code+="\n"+more.GetAsText();
        }
        var list=new List<(string,string,bool,float[]?)>();
        foreach(Match u in Regex.Matches(code,@"^\s*uniform\s+(?:lowp\s+|mediump\s+|highp\s+)?(\w+)\s+(\w+)\s*(:[^=;]*)?(?:=\s*([^;]+))?;",RegexOptions.Multiline)){
            float[]? normal=null;
            if(u.Groups[4].Success){
                var n=Regex.Matches(u.Groups[4].Value.Replace("vec3","").Replace("vec4",""),@"-?\d*\.?\d+").Select(m=>float.Parse(m.Value,CultureInfo.InvariantCulture)).ToArray();
                if(n.Length==1)n=[n[0],n[0],n[0]];
                if(u.Groups[4].Value.Contains("true"))n=[1];
                normal=n.Length==0?null:n;
            }
            list.Add((u.Groups[1].Value,u.Groups[2].Value,u.Groups[3].Value.Contains("source_color"),normal));
        }
        return colourUniforms[shader]=list.ToArray();
    }
    void ColourWrite(bool window)
    {
        var folder=Arg("colour-read");Directory.CreateDirectory(folder);
        string run=Arg("colour-run","0");
        colourOut??=new StreamWriter(Path.Combine(folder,$"read-{run}.jsonl"),false,new UTF8Encoding(false));
        static string N(float x)=>float.IsFinite(x)?x.ToString("0.###",CultureInfo.InvariantCulture):"0";
        static string S(string s)=>System.Text.Json.JsonSerializer.Serialize(s);
        var line=new StringBuilder($"{{\"key\":{S(colourKey)},\"element\":\"{colourSchool}\",\"pieces\":[");
        bool first=true;
        foreach(var r in colourOf.Values){
            if(!first)line.Append(',');first=false;
            line.Append($"{{\"n\":{S(r.Name)},\"k\":\"{r.Kind}\",\"s\":{S(r.Shader)},\"nat\":{(r.Natural?1:0)},\"off\":{(r.Untoned?1:0)},\"sum\":{N(r.Sum)},\"most\":{N(r.Most)},\"seen\":{r.Seen},\"from\":{N(r.From)},\"to\":{N(r.To)},\"c\":{{");
            line.Append(string.Join(',',r.Colours.Select(c=>$"{S(c.Key)}:[{N(c.Value.R)},{N(c.Value.G)},{N(c.Value.B)},{N(c.Value.A)}]")));
            line.Append("},\"f\":{");line.Append(string.Join(',',r.Numbers.Select(c=>$"{S(c.Key)}:{N(c.Value)}")));line.Append("}}");
        }
        line.Append("]}");colourOut.WriteLine(line);colourOut.Flush();
        if(window&&colourFilm.Count>0){
            string name=Regex.Replace(colourKey,"[^A-Za-z0-9]+","_")+"-"+colourSchool;
            // Sixteen moments of the spell alone, four to a row, kept exact.
            using var alone=Image.CreateEmpty(192*4,108*4,false,Image.Format.Rgb8);
            for(int i=0;i<Math.Min(16,colourFilm.Count);i++)alone.BlitRect(colourFilm[i].Alone,new(0,0,192,108),new(i%4*192,i/4*108));
            if(alone.SaveWebp(Path.Combine(folder,name+".webp"),false)!=Error.Ok)throw new IOException(name);
            // Three moments as the player sees them: coming, largest, leaving.
            var lit=colourFilm.Select(f=>{var d=f.Alone.GetData();long sum=0;for(int i=0;i<d.Length;i+=3)if(d[i]+d[i+1]+d[i+2]>70)sum++;return sum;}).ToArray();
            int best=Array.IndexOf(lit,lit.Max());long some=Math.Max(1,lit[best]/4);
            int early=Array.FindIndex(lit,x=>x>=some),late=Array.FindLastIndex(lit,x=>x>=some);
            int[] three=[Math.Max(0,(early+best)/2),best,Math.Min(colourFilm.Count-1,(best+late+1)/2)];
            using var whole=Image.CreateEmpty(480*3,270,false,Image.Format.Rgb8);
            for(int i=0;i<3;i++)if((colourFilm[three[i]].Whole??colourFilm[Math.Max(0,three[i]-1)].Whole) is {} w)whole.BlitRect(w,new(0,0,480,270),new(i*480,0));
            if(whole.SaveJpg(Path.Combine(folder,name+".jpg"),.88f)!=Error.Ok)throw new IOException(name);
        }
        GD.Print($"COLOUR READ {colourKey}|{colourSchool}|{colourOf.Count}");
        colourFresh=null;
        if(window){valley.Camera.CullMask=0xFFFFFu;valley.Camera.Environment=null;GetViewport().CanvasCullMask=0xFFFFFFFFu;}
    }
}
