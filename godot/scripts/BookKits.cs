using Godot;
using System.Text.Json;
namespace ScrollsAndSlots;

// Local pack adapter. Import only the emitters used on the named beat of a
// sculpt. The host cast supplies attachment, timing and element. No client
// bytes in the source tree, and no build dependency on the optional pack.
sealed class BookKits
{
    readonly Dictionary<string,string> paths=[];
    readonly Dictionary<string,Texture2D> images=[];
    readonly HashSet<string> opaque=[];
    readonly JsonElement models;
    readonly Dictionary<int,JsonElement> spells=[];
    public BookKits()
    {
        string root=ProjectSettings.GlobalizePath("res://../_work/packs/book-spells");
        string file=Path.Combine(root,"manifest.json");
        if(!File.Exists(file))return;
        using var pack=JsonDocument.Parse(File.ReadAllText(file));
        foreach(var a in pack.RootElement.GetProperty("assets").EnumerateArray()){
            var path=Path.GetFullPath(Path.Combine(root,a.GetProperty("objectPath").GetString()!));
            if(path.StartsWith(Path.GetFullPath(root)+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))
                paths[a.GetProperty("id").GetString()!]=path;
        }
        if(!paths.TryGetValue("data/vanilla/spell-visuals",out var kits))return;
        using var data=JsonDocument.Parse(File.ReadAllText(kits));
        models=data.RootElement.GetProperty("models").Clone();
        foreach(var s in data.RootElement.GetProperty("spells").EnumerateArray())
            spells[s.GetProperty("spellId").GetInt32()]=s.Clone();
    }

    public bool StudyMixPlaying;
    public void Sound(Node owner,int id,string beat,float wait,float level)
    {
        if(StudyMixPlaying)return;
        if(!spells.TryGetValue(id,out var kit)||!kit.TryGetProperty(beat,out var phase))return;
        var cues=phase.GetProperty("sounds");
        if(cues.GetArrayLength()==0||!paths.TryGetValue(cues[0].GetString()!,out var file)||!file.EndsWith(".wav"))return;
        var sound=AudioStreamWav.LoadFromFile(file);
        if(sound==null)return;
        var player=new AudioStreamPlayer{Stream=sound,VolumeDb=level};
        owner.AddChild(player);player.Finished+=player.QueueFree;
        player.CreateTween().TweenCallback(Callable.From(()=>player.Play())).SetDelay(wait);
    }

    // Sample a bounded burst from the original animation ramps. A sheet's
    // frame runs over the particle lifetime, independent of rendered FPS.
    public void Particles(Node3D parent,int id,string beat,int index,int count,Vector3 at,
        float delay,float speed,Func<Color,bool,Color>? tint)
    {
        if(!spells.TryGetValue(id,out var kit)||!kit.TryGetProperty(beat,out var phase))return;
        var refs=phase.GetProperty("effects");
        if(refs.GetArrayLength()==0||!models.TryGetProperty(refs[0].GetProperty("effect").GetString()!,out var model))return;
        var list=model.GetProperty("emitters");
        if(index>=list.GetArrayLength())return;
        var e=list[index];
        string? key=e.GetProperty("texture").GetString();
        if(key==null||!paths.TryGetValue(key,out var file))return;
        if(!images.TryGetValue(key,out var tex)){
            var image=Image.LoadFromFile(file);
            if(image.DetectAlpha()==Image.AlphaMode.None)opaque.Add(key);
            images[key]=tex=ImageTexture.CreateFromImage(image);
        }
        var anim=e.GetProperty("animation");
        float mid=Math.Clamp(anim.GetProperty("midpoint").GetSingle(),.05f,.95f);
        float[] Ramp(string field)=>anim.GetProperty(field).EnumerateArray().Select(x=>x.GetSingle()).ToArray();
        var sizes=Ramp("scaleRamp");var opacity=Ramp("alphaRamp");
        var colors=anim.GetProperty("colorRamp").EnumerateArray().Select(x=>{
            var col=new Color(x[0].GetSingle(),x[1].GetSingle(),x[2].GetSingle());
            return tint?.Invoke(col,false)??col;}).ToArray();
        float life=Math.Clamp(e.GetProperty("lifespan").GetSingle(),.15f,.9f);
        float velocity=e.GetProperty("speed").GetSingle(),spin=anim.GetProperty("spin").GetSingle();
        int cols=e.GetProperty("columns").GetInt32(),rows=e.GetProperty("rows").GetInt32();
        // Some of the single-frame light maps have RGB energy on an
        // entirely opaque black background. With ordinary alpha blending the
        // whole square darkens the actor, even in the tail of a small heal.
        ShaderMaterial? light=null;
        if(cols==1&&rows==1&&e.TryGetProperty("blendMode",out var mode)&&mode.GetInt32()==4
            &&opaque.Contains(key)){
            light=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/book_light.gdshader")}.Worn();
            light.SetShaderParameter("light_map",tex);
        }
        for(int j=0;j<count;j++){
            var sprite=new Sprite3D{Texture=tex,Hframes=cols,Vframes=rows,Visible=false,
                Billboard=BaseMaterial3D.BillboardModeEnum.Enabled,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
            if(light!=null)sprite.MaterialOverride=light;
            parent.AddChild(sprite);
            float angle=2.4f*j;
            var dir=new Vector3(MathF.Cos(angle),0,MathF.Sin(angle));
            var from=at+dir*(velocity<0?.59f:.045f)*(1+j%3*.22f);
            var travel=(dir*.4f+Vector3.Up*(velocity<0?-.2f:.9f))*Math.Clamp(velocity*life,-1.55f,2.5f);
            var tw=sprite.CreateTween();
            tw.TweenInterval(delay+.018f*j*speed);
            tw.TweenMethod(Callable.From<float>(u=>{
                int a=u<mid?0:1;
                float w=a==0?u/mid:(u-mid)/(1-mid);
                var color=colors[a].Lerp(colors[a+1],w);
                color.A=Mathf.Lerp(opacity[a],opacity[a+1],w)*.8f;
                sprite.Modulate=color;sprite.Position=from+travel*u;
                sprite.Frame=Math.Min(rows*cols-1,(int)(rows*cols*u));
                sprite.Rotation=new Vector3(0,0,angle+u*spin*life);
                sprite.PixelSize=Math.Clamp(Mathf.Lerp(sizes[a],sizes[a+1],w)*2,.055f,1.8f)*cols/tex.GetWidth();
                sprite.Visible=true;
            }),0f,1f,life*speed);
            tw.TweenCallback(Callable.From(sprite.QueueFree));
        }
        GD.Print($"KIT {id}/{beat} · {model.GetProperty("sourcePath").GetString()} · emitter {index}");
    }
}
