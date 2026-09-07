using Godot;
using System.Text.Json.Nodes;
using ScrollsAndSlots.Game.Core;
namespace ScrollsAndSlots.M0.World;

internal sealed class SpellCurve
{
    private readonly double[] _times; private readonly float[][] _values, _in, _out;
    private readonly double _duration; private readonly bool _loop; private readonly int _interpolation;
    public SpellCurve(JsonNode node)
    {
        _times=node["times"]!.AsArray().Select(x=>x!.GetValue<double>()).ToArray();
        float[][] Values(string key)=>node[key]!.AsArray().Select(x=>x!.AsArray().Select(v=>v!.GetValue<float>()).ToArray()).ToArray();
        _values=Values("values");_in=Values("in");_out=Values("out");_duration=Math.Max(1,node["duration"]!.GetValue<double>());
        _loop=node["loop"]!.GetValue<bool>();_interpolation=node["interpolation"]!.GetValue<int>();
    }
    public static SpellCurve? Read(JsonNode? data,string key)=>data?[key] is { } value?new(value):null;
    public float At(double seconds,int component=0)
    {
        double time=_loop?seconds*1000%_duration:Math.Min(seconds*1000,_duration);
        int next=Array.BinarySearch(_times,time);if(next>=0)return _values[next][component];next=~next;
        if(next<=0)return _values[0][component];if(next>=_times.Length)return _values[^1][component];
        int prev=next-1;float a=_values[prev][component],b=_values[next][component];
        float t=(float)Math.Clamp((time-_times[prev])/Math.Max(.001,_times[next]-_times[prev]),0,1);
        if(_interpolation==0)return a;
        if(_interpolation is 2 or 3 && _in.Length==_values.Length)
        {
            float outgoing=_out[prev][component],incoming=_in[next][component],u=1-t;
            return _interpolation==2 ? (2*t*t*t-3*t*t+1)*a+(t*t*t-2*t*t+t)*outgoing+(-2*t*t*t+3*t*t)*b+(t*t*t-t*t)*incoming
                :u*u*u*a+3*u*u*t*outgoing+3*u*t*t*incoming+t*t*t*b;
        }
        return Mathf.Lerp(a,b,t);
    }
    public Vector3 Vector(double time,Vector3 fallback)=>new(At(time),At(time,1),At(time,2));
}

/// <summary>Shared source clock for mesh materials, animated emitter bones and emission tracks.</summary>
public partial class SpellSourceMotion : Node3D
{
    private readonly List<Action<double>> _steps=[]; private readonly List<Action> _billboardSteps=[]; private Node3D[] _bones=[];private Vector3[] _pivots=[];
    private double _time; private float _speed=1;
    private readonly List<(Skeleton3D Skeleton, int Bone)> _billboards = [];
    internal IEnumerable<Vector2> BillboardAlignment()
    {
        if (GetViewport().GetCamera3D() is not { } camera) yield break;
        foreach (var (skeleton, bone) in _billboards)
        {
            Basis basis = skeleton.GlobalBasis * skeleton.GetBoneGlobalPose(bone).Basis;
            yield return new Vector2(basis.X.Normalized().Dot(camera.GlobalBasis.Z.Normalized()),
                basis.Y.Normalized().Dot(camera.GlobalBasis.Y.Normalized()));
        }
    }
    public void Initialize(JsonObject model,float speed)
    {
        _speed=speed;ProcessPriority=10;var bones=model["bones"]?.AsArray()??new JsonArray();_bones=new Node3D[bones.Count];_pivots=new Vector3[bones.Count];
        for(int i=0;i<bones.Count;i++)
        {
            JsonNode b=bones[i]!;Vector3 pivot=Vec(b["pivot"]);int parent=b["parent"]!.GetValue<int>();
            var bone=new Node3D {Name="SourceBone_"+i};_bones[i]=bone;_pivots[i]=pivot;
            bool hasParent=parent>=0&&parent<i;Node3D host=hasParent?_bones[parent]:this;host.AddChild(bone);
            Vector3 rest=hasParent?pivot-_pivots[parent]:pivot;bone.Position=rest;
            var translation=SpellCurve.Read(b,"translation");var rotation=SpellCurve.Read(b,"rotation");var scale=SpellCurve.Read(b,"scale");bool billboard=b["billboard"]?.GetValue<bool>()==true;
            _steps.Add(time=>{
                Vector3 move=translation?.Vector(time,Vector3.Zero)??Vector3.Zero;
                bone.Position=rest+new Vector3(move.X,move.Z,-move.Y);
                if(rotation is not null){var q=new Quaternion(rotation.At(time),rotation.At(time,2),-rotation.At(time,1),rotation.At(time,3));if(q.LengthSquared()>.0001)bone.Quaternion=q.Normalized();}
                if(scale is not null){Vector3 v=scale.Vector(time,Vector3.One);bone.Scale=new Vector3(v.X,v.Z,v.Y);}
            });
            if (billboard) _billboardSteps.Add(() =>
            {
                if (GetViewport().GetCamera3D() is { } camera)
                    bone.Quaternion=(SourceRotation(host.GlobalBasis).Inverse()*SourceRotation(CameraFacingBasis(camera.GlobalBasis))).Normalized();
            });
        }
    }
    public void Mount(Node3D node,int bone,Vector3 point)
    {if(bone>=0&&bone<_bones.Length){_bones[bone].AddChild(node);node.Position=point-_pivots[bone];}else{AddChild(node);node.Position=point;}}
    public void BindBillboards(Node3D visual,JsonObject model)
    {
        var bones=model["bones"]?.AsArray()??new JsonArray();
        foreach(var skeleton in PackGltf.FindNodes<Skeleton3D>(visual))
        for(int i=0;i<bones.Count;i++)
        {
            if(bones[i]?["billboard"]?.GetValue<bool>()!=true)continue;
            int bone=-1;
            for(int j=0;j<skeleton.GetBoneCount();j++)if(skeleton.GetBoneName(j).ToString()=="Bone_"+i||skeleton.GetBoneName(j).ToString().StartsWith("Bone_"+i+"_",StringComparison.Ordinal)){bone=j;break;}
            if(bone<0)continue;int target=bone;
            _billboards.Add((skeleton, target));
            _billboardSteps.Add(()=>{
                if(GetViewport().GetCamera3D() is not { } camera)return;
                int parent=skeleton.GetBoneParent(target);Basis parentBasis=parent<0?Basis.Identity:skeleton.GetBoneGlobalPose(parent).Basis;
                var rotation=(SourceRotation(parentBasis).Inverse()*SourceRotation(skeleton.GlobalBasis).Inverse()*SourceRotation(CameraFacingBasis(camera.GlobalBasis))).Normalized();
                skeleton.SetBonePoseRotation(target,rotation);
            });
        }
    }
    // Exported M2 billboard cards have a +X normal and +Y up. Align +X
    // with the camera's +Z (toward the viewer), preserving vertical orientation.
    // Rotating around X left the normal edge-on to the camera.
    internal static Basis CameraFacingBasis(Basis cameraBasis) =>
        cameraBasis.Orthonormalized() * new Basis(Vector3.Up, -Mathf.Pi / 2);

    private static Quaternion SourceRotation(Basis basis)
    {
        float determinant=basis.Determinant();
        if(!float.IsFinite(determinant)||Math.Abs(determinant)<.00000001f)return Quaternion.Identity;
        Quaternion value=basis.Orthonormalized().GetRotationQuaternion();float length=value.LengthSquared();
        return float.IsFinite(length)&&length>.00000001f?value.Normalized():Quaternion.Identity;
    }
    internal void Step(Action<double> action)=>_steps.Add(action);
    internal void SyncBillboards() { foreach (var step in _billboardSteps) step(); }
    public override void _Process(double delta){_time+=delta*_speed;foreach(var step in _steps)step(_time);SyncBillboards();}
    internal static Vector3 Vec(JsonNode? a)=>a is null?Vector3.Zero:new(a[0]!.GetValue<float>(),a[1]!.GetValue<float>(),a[2]!.GetValue<float>());
    public void BindMaterial(MeshInstance3D mesh,int surface,StandardMaterial3D original,JsonNode? tracks,Color tint)
    {
        int blend = tracks?["blendMode"]?.GetValue<int>() ?? (original.BlendMode==BaseMaterial3D.BlendModeEnum.Add ? 4 : 2);
        var material=new ShaderMaterial {Shader=EffectShader(blend is 3 or 4)};
        material.SetShaderParameter("alpha_cutoff", blend == 1 ? .5f : 0f);
        material.SetShaderParameter("albedo_tex",original.AlbedoTexture??WhiteTexture());material.SetShaderParameter("tint",tint);
        mesh.SetSurfaceOverrideMaterial(surface,material);
        var rgb=SpellCurve.Read(tracks,"rgb");var alpha=SpellCurve.Read(tracks,"alpha");var weight=SpellCurve.Read(tracks,"weight");
        var translate=SpellCurve.Read(tracks,"translate");var rotate=SpellCurve.Read(tracks,"rotate");var scale=SpellCurve.Read(tracks,"scale");
        _steps.Add(time=>{
            float brightness=rgb is null?1:Math.Max(rgb.At(time),Math.Max(rgb.At(time,1),rgb.At(time,2)));
            // Element tint replaces hue while source luminance/opacity retain their authored motion.
            var color=new Color(tint.R*brightness,tint.G*brightness,tint.B*brightness,tint.A*Math.Clamp((alpha?.At(time)??1)*(weight?.At(time)??1),0,1));
            // Effects die softly even when their source consists only of static geometry.
            color.A*=1-Math.Clamp((float)(time-2.7)/.7f,0,1);material.SetShaderParameter("tint",color);
            material.SetShaderParameter("uv_offset",translate is null?Vector2.Zero:new Vector2(translate.At(time),translate.At(time,1)));
            material.SetShaderParameter("uv_scale",scale is null?Vector2.One:new Vector2(scale.At(time),scale.At(time,1)));
            material.SetShaderParameter("uv_angle",rotate is null?0:2*MathF.Atan2(rotate.At(time,2),rotate.At(time,3)));
        });
    }
    private static Shader? _addShader,_mixShader;private static ImageTexture? _white;
    private static Texture2D WhiteTexture(){if(_white is null){using var image=Image.CreateEmpty(1,1,false,Image.Format.Rgba8);image.Fill(Colors.White);_white=ImageTexture.CreateFromImage(image);}return _white;}
    private static Shader EffectShader(bool additive)
    {
        ref Shader? cached=ref (additive?ref _addShader:ref _mixShader);
        return cached??=new Shader {Code="shader_type spatial; render_mode unshaded, cull_disabled, depth_draw_never, "+(additive?"blend_add":"blend_mix")+";\n"+"""
            uniform sampler2D albedo_tex : source_color, filter_linear_mipmap, repeat_enable;
            uniform vec4 tint : source_color = vec4(1.0);
            uniform vec2 uv_offset = vec2(0.0);
            uniform vec2 uv_scale = vec2(1.0);
            uniform float uv_angle = 0.0;
            uniform float alpha_cutoff = 0.0;
            void fragment() {
                float c=cos(uv_angle),s=sin(uv_angle);
                vec2 uv=mat2(vec2(c,s),vec2(-s,c))*((UV-vec2(0.5))*uv_scale)+vec2(0.5)+uv_offset;
                vec4 color=texture(albedo_tex,uv)*tint;
                if (color.a < alpha_cutoff) discard;
                ALBEDO=color.rgb; ALPHA=color.a;
            }
            """};
    }
    public void BindParticles(CpuParticles3D cpu,JsonObject emitter,SpellEmitterRecipe? settings,string phase,float speed,bool continuous=false)
    {
        JsonNode? animation=emitter["animation"],tracks=animation?["tracks"];
        SpellCurve? Track(string key)=>SpellCurve.Read(tracks,key);
        var velocity=Track("speed");var variation=Track("variation");var gravity=Track("gravity");var spread=Track("spread");var rate=Track("rate");var enabled=Track("enabled");
        var length=Track("areaLength");var width=Track("areaWidth");var lifetime=Track("lifespan");
        float Read(string key)=>emitter[key]!.GetValue<float>();
        float sizePeak=Math.Max(.001f,Read("scale"));float midpoint=Math.Clamp(animation?["midpoint"]?.GetValue<float>()??.5f,.05f,.95f);
        if(animation?["scaleRamp"] is JsonArray sizes)
        {
            var curve=new Curve();curve.AddPoint(new Vector2(0,Math.Max(0,sizes[0]!.GetValue<float>())/sizePeak));curve.AddPoint(new Vector2(midpoint,Math.Max(0,sizes[1]!.GetValue<float>())/sizePeak));curve.AddPoint(new Vector2(1,Math.Max(0,sizes[2]!.GetValue<float>())/sizePeak));cpu.ScaleAmountCurve=curve;
        }
        float[] alpha=animation?["alphaRamp"]?.AsArray().Select(x=>x!.GetValue<float>()).ToArray()??[1,1,0];
        if(alpha.All(x=>x==0))alpha=[1,1,0];
        Color Tint(string html,int i){var c=new Color(html);float intensity=(float)(settings?.Intensity??1);return new Color(c.R*intensity,c.G*intensity,c.B*intensity,c.A*alpha[i]);}
        cpu.ColorRamp=new Gradient {Offsets=[0,midpoint,1],Colors=[Tint(settings?.BirthColor??"#ffffff",0),Tint(settings?.MidColor??"#ffffff",1),Tint(settings?.DeathColor??"#ffffff",2)]};
        cpu.AngularVelocityMin=cpu.AngularVelocityMax=Mathf.RadToDeg(animation?["spin"]?.GetValue<float>()??0)*speed;
        cpu.DampingMin=cpu.DampingMax=Math.Max(0,animation?["drag"]?.GetValue<float>()??0)*speed;
        if(cpu.Mesh is QuadMesh quad&&quad.Material is StandardMaterial3D sprite)
        {int cells=Math.Max(1,sprite.ParticlesAnimHFrames*sprite.ParticlesAnimVFrames);int first=Math.Clamp(animation?["headStart"]?.GetValue<int>()??0,0,cells-1);int last=Math.Clamp(animation?["headEnd"]?.GetValue<int>()??cells-1,first,cells-1);
            cpu.AnimOffsetMin=cpu.AnimOffsetMax=(float)first/cells;cpu.AnimSpeedMin=cpu.AnimSpeedMax=(last-first+1f)/cells/(float)cpu.Lifetime*Math.Max(1,animation?["headRepeat"]?.GetValue<int>()??1);}
        float maximumRate=Math.Max(1, tracks?["rate"]?["values"]?.AsArray().Max(x=>x![0]!.GetValue<float>())??Read("rate"));double emissionDebt=0;double previousTime=0;cpu.OneShot=false;
        float emissionWindow=phase is "impact"? .28f:phase is "travel"? .8f:.65f;
        _steps.Add(time=>{
            float v=velocity?.At(time)??Read("speed"),spreadValue=spread?.At(time)??Read("spread"),variationValue=Math.Abs(variation?.At(time)??Read("variation"));
            cpu.Direction=v<0?Vector3.Down:Vector3.Up;cpu.InitialVelocityMin=Math.Max(0,Math.Abs(v)*(1-variationValue))*(float)(settings?.SpeedMultiplier??1)*speed;
            cpu.InitialVelocityMax=Math.Abs(v)*(1+variationValue)*(float)(settings?.SpeedMultiplier??1)*speed;
            if(lifetime is not null)cpu.Lifetime=Math.Clamp(lifetime.At(time)*(float)(settings?.LifetimeMultiplier??1),.08f,continuous?60f:3f)/speed;
            cpu.Gravity=new Vector3(0,-(gravity?.At(time)??Read("gravity"))*speed*speed,0);cpu.Spread=Math.Clamp(Mathf.RadToDeg(spreadValue),0,180);
            cpu.EmissionBoxExtents=new Vector3(Math.Abs(length?.At(time)??Read("areaLength")),.02f,Math.Abs(width?.At(time)??Read("areaWidth")))*.5f;
            // Changing CPU Amount clears live particles. Modulate emission time instead, preserving each existing particle.
            double dt=Math.Max(.00001,time-previousTime);previousTime=time;
            emissionDebt+=dt*Math.Clamp((rate?.At(time)??Read("rate"))/maximumRate,0,1);
            bool emit=emissionDebt>=dt*.5;if(emit)emissionDebt-=dt;
            cpu.Emitting=(continuous||time<emissionWindow)&&(enabled?.At(time)??1)>.5f&&emit;
        });
    }
}

/// <summary>Bounded, fading ribbon history sampled from the animated source bone.</summary>
public partial class SpellRibbon : MeshInstance3D
{
    private readonly List<(Vector3 point,Vector3 up,double time)> _history=[];
    private Node3D _source=null!;private JsonNode _data=null!;private SpellCurve? _above,_below,_alpha,_enabled,_tile,_rgb;
    private Vector3 _previousPoint, _previousUp; private bool _hasPrevious;
    private double _time,_next;private float _speed,_life,_rate;private Color _color;
    public void Initialize(Node3D source,JsonNode data,Texture2D? texture,Color color,float speed)
    {
        ProcessPriority=20;_source=source;_data=data;_speed=speed;_color=color;_life=Math.Clamp(data["lifetime"]!.GetValue<float>(),.06f,1.5f);_rate=Math.Clamp(data["rate"]!.GetValue<float>(),30,120);
        _rgb=SpellCurve.Read(data,"rgb");_above=SpellCurve.Read(data,"above");_below=SpellCurve.Read(data,"below");_alpha=SpellCurve.Read(data,"alpha");_enabled=SpellCurve.Read(data,"enabled");_tile=SpellCurve.Read(data,"tile");
        TopLevel=true;Mesh=new ImmediateMesh();MaterialOverride=new StandardMaterial3D {AlbedoTexture=texture,AlbedoColor=Colors.White,VertexColorUseAsAlbedo=true,
            Transparency=BaseMaterial3D.TransparencyEnum.Alpha,BlendMode=BaseMaterial3D.BlendModeEnum.Add,ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,CullMode=BaseMaterial3D.CullModeEnum.Disabled};
    }
    public override void _Process(double delta)
    {
        double previousTime = _time; _time += delta * _speed;
        Vector3 point = _source.GlobalPosition, up = _source.GlobalBasis.Y.Normalized();
        if (!_hasPrevious) { _previousPoint = point; _previousUp = up; _hasPrevious = true; }
        // Fixed source-time samples retain smooth trails at accelerated battle speeds and uneven frames.
        _next = Math.Max(_next, _time - _life);
        while (_next <= _time && _next < 1.2)
        {
            float fraction = (float)Math.Clamp((_next - previousTime) / Math.Max(.00001, _time - previousTime), 0, 1);
            if ((_enabled?.At(_next) ?? 1) > .5f)
                _history.Add((_previousPoint.Lerp(point, fraction), _previousUp.Lerp(up, fraction).Normalized(), _next));
            _next += 1 / _rate;
        }
        _previousPoint = point; _previousUp = up;
        _history.RemoveAll(x => _time - x.time > _life);
        if (_history.Count > 192) _history.RemoveRange(0, _history.Count - 192);
        var mesh=(ImmediateMesh)Mesh!;mesh.ClearSurfaces();if(_history.Count<2)return;
        mesh.SurfaceBegin(Mesh.PrimitiveType.Triangles);
        for(int i=1;i<_history.Count;i++)
        {
            void Vertex(int index,bool top)
            {
                var sample=_history[index];float age=(float)((_time-sample.time)/_life);
                float extent=top?Math.Max(.015f,_above?.At(sample.time)??.15f):-Math.Max(.015f,_below?.At(sample.time)??.15f);
                float brightness=_rgb is null?1:Math.Max(_rgb.At(sample.time),Math.Max(_rgb.At(sample.time,1),_rgb.At(sample.time,2)));
                var color=new Color(_color.R*brightness,_color.G*brightness,_color.B*brightness,_color.A);color.A*=Math.Clamp(_alpha?.At(sample.time)??1,0,1)*(1-age);mesh.SurfaceSetColor(color);
                int rows=Math.Max(1,_data["rows"]!.GetValue<int>()),cols=Math.Max(1,_data["columns"]!.GetValue<int>()),tile=Math.Clamp((int)(_tile?.At(sample.time)??0),0,rows*cols-1);
                mesh.SurfaceSetUV(new Vector2((tile%cols+age)/cols,(tile/cols+(top?0:1f))/rows));
                mesh.SurfaceAddVertex(sample.point+sample.up*extent+Vector3.Down*(_data["gravity"]!.GetValue<float>()*age*age*.5f));
            }
            Vertex(i-1,false);Vertex(i-1,true);Vertex(i,true);Vertex(i-1,false);Vertex(i,true);Vertex(i,false);
        }
        mesh.SurfaceEnd();
    }
}
