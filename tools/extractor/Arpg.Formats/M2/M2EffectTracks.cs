using System.Text.Json.Nodes;
namespace Arpg.Formats;

/// <summary>Read-only vanilla effect animation export. Layouts follow the local MSUI M2 reader/creator.</summary>
public static class M2EffectTracks
{
    public static JsonNode? Track(M2Model model, int offset, int components = 1, string kind = "float")
    {
        byte[] d = model.SourceBytes ?? []; int stride = kind is "fixed16" or "ushort" ? 2 : kind == "byte" ? 1 : components * 4;
        if (!Bounds(d, offset, 28)) return null;
        int interpolation = U16(d, offset), global = (short)U16(d, offset + 2);
        int count = (int)U32(d, offset + 20), keys = (int)U32(d, offset + 24), times = (int)U32(d, offset + 16);
        int timeCount = (int)U32(d, offset + 12), stored = stride * (interpolation is 2 or 3 ? 3 : 1);
        if (count is < 1 or > 4096 || !Bounds(d, keys, (long)count * stored) || timeCount != count || !Bounds(d, times, count * 4L)) return null;
        uint start = global >= 0 ? 0 : model.Sequences.FirstOrDefault()?.StartTimestamp ?? 0;
        uint end = global >= 0 && global < model.GlobalSequenceDurations.Count ? model.GlobalSequenceDurations[global] : model.Sequences.FirstOrDefault()?.EndTimestamp ?? U32(d, times + (count - 1) * 4);
        if (end <= start) end = start + Math.Max(1u, U32(d, times + (count - 1) * 4));
        var ts = new JsonArray(); var vs = new JsonArray(); var incoming = new JsonArray(); var outgoing = new JsonArray();
        JsonNode Value(int o)
        {
            var result = new JsonArray();
            for (int j = 0; j < components; j++)
            {
                float value = kind switch { "fixed16" => (short)U16(d, o) / 32767f, "ushort" => U16(d,o), "byte" => d[o], _ => F32(d,o + j*4) };
                result.Add(float.IsFinite(value) ? value : 0);
            }
            return result;
        }
        for (int i = 0; i < count; i++)
        {
            uint t = U32(d, times+i*4);
            if (i > 0 && t < U32(d,times+(i-1)*4)) return null;
            // Preserve the neighboring keys needed to interpolate either sequence boundary.
            if (global < 0 && count > 1 && (t < start && i+1<count && U32(d,times+(i+1)*4)<start || t > end && i>0 && U32(d,times+(i-1)*4)>end)) continue;
            ts.Add((long)t-start); vs.Add(Value(keys+i*stored));
            if (interpolation is 2 or 3) { incoming.Add(Value(keys+i*stored+stride)); outgoing.Add(Value(keys+i*stored+stride*2)); }
        }
        if (ts.Count == 0) return null;
        return new JsonObject { ["duration"] = end-start, ["loop"] = global >= 0, ["interpolation"] = interpolation,
            ["times"] = ts, ["values"] = vs, ["in"] = incoming, ["out"] = outgoing };
    }
    public static JsonObject Materials(M2Model model)
    {
        byte[] d = model.SourceBytes ?? []; var result = new JsonObject();
        for (int i=0;i<model.Batches.Count;i++)
        {
            var b=model.Batches[i];var material=new JsonObject { ["blendMode"] = b.MaterialIndex < model.RenderFlags.Count ? model.RenderFlags[b.MaterialIndex].BlendingMode : 0 };
            if(b.ColorIndex>=0 && b.ColorIndex<U32(d,0x54))
            { int o=(int)U32(d,0x58)+b.ColorIndex*56;material["rgb"]=Track(model,o,3);material["alpha"]=Track(model,o+28,1,"fixed16"); }
            if(b.TextureWeightIndex<model.TransparencyLookup.Count)
            {int track=model.TransparencyLookup[b.TextureWeightIndex];if(track<U32(d,0x64))material["weight"]=Track(model,(int)U32(d,0x68)+track*28,1,"fixed16");}
            if(b.TextureTransformIndex<model.TextureTransformLookup.Count)
            {int track=model.TextureTransformLookup[b.TextureTransformIndex];if(track<U32(d,0x74))
                {int o=(int)U32(d,0x78)+track*84;material["translate"]=Track(model,o,3);material["rotate"]=Track(model,o+28,4);material["scale"]=Track(model,o+56,3);} }
            result[i.ToString()]=material;
        }
        return result;
    }
    public static JsonArray Bones(M2Model model)
    {
        byte[] d=model.SourceBytes??[];var result=new JsonArray();int offset=(int)U32(d,0x38);
        for(int i=0;i<model.Bones.Count;i++)
        {var b=model.Bones[i];int o=offset+i*108;result.Add(new JsonObject { ["parent"]=b.ParentBone,["pivot"]=new JsonArray(b.Pivot.X,b.Pivot.Y,b.Pivot.Z),
            ["translation"]=Track(model,o+12,3),["rotation"]=Track(model,o+40,4),["scale"]=Track(model,o+68,3),["billboard"]=(b.Flags & 8)!=0 });}
        return result;
    }
    public static JsonObject Particle(M2Model model,int index)
    {
        byte[] d=model.SourceBytes??[];int o=(int)U32(d,0x140)+index*504;
        string[] names=["speed","variation","spread","horizontalRange","gravity","lifespan","rate","areaLength","areaWidth","zSource"];
        var tracks=new JsonObject();for(int i=0;i<names.Length;i++)tracks[names[i]]=Track(model,o+52+i*28);
        tracks["enabled"]=Track(model,o+476,1,"byte");
        var rgb=new JsonArray();for(int i=0;i<3;i++){int c=o+336+i*4;rgb.Add(new JsonArray(d[c+2]/255f,d[c+1]/255f,d[c]/255f));}
        var scale=new JsonArray();var alpha=new JsonArray();for(int i=0;i<3;i++){scale.Add(F32(d,o+348+i*4));alpha.Add(Bounds(d,o+339+i*4,1)?d[o+339+i*4]/255f:1);}
        return new JsonObject { ["tracks"]=tracks,["bone"]=U16(d,o+20),["colorRamp"]=rgb,["scaleRamp"]=scale,["alphaRamp"]=alpha,["midpoint"]=F32(d,o+332),
            ["emitterType"]=Bounds(d,o+42,1)?d[o+42]:0,["spin"]=F32(d,o+408),["drag"]=F32(d,o+404),
            ["headStart"]=U16(d,o+360),["headEnd"]=U16(d,o+362),["headRepeat"]=U16(d,o+364) };
    }
    public static JsonArray Ribbons(M2Model model,Func<int,string?> texture)
    {
        byte[] d=model.SourceBytes??[];var result=new JsonArray();int count=(int)U32(d,0x134),offset=(int)U32(d,0x138);
        if(count>512 || !Bounds(d,offset,count*220L))return result;
        for(int i=0;i<count;i++)
        {
            int o=offset+i*220;int tex=U32(d,o+20)>0?(int)U16(d,(int)U32(d,o+24)):-1;
            result.Add(new JsonObject { ["texture"]=texture(tex),["bone"]=U16(d,o+4),["position"]=new JsonArray(F32(d,o+8),F32(d,o+16),-F32(d,o+12)),
                ["rgb"]=Track(model,o+36,3),["alpha"]=Track(model,o+64,1,"fixed16"),["above"]=Track(model,o+92),["below"]=Track(model,o+120),
                ["rate"]=F32(d,o+148),["lifetime"]=F32(d,o+152),["gravity"]=F32(d,o+156),["rows"]=U16(d,o+160),["columns"]=U16(d,o+162),
                ["tile"]=Track(model,o+164,1,"ushort"),["enabled"]=Track(model,o+192,1,"byte") });
        }
        return result;
    }
    private static bool Bounds(byte[] d,long o,long n)=>o>=0 && n>=0 && o<=d.Length-n;
    private static uint U32(byte[] d,int o)=>Bounds(d,o,4)?BitConverter.ToUInt32(d,o):0;
    private static ushort U16(byte[] d,int o)=>Bounds(d,o,2)?BitConverter.ToUInt16(d,o):(ushort)0;
    private static float F32(byte[] d,int o)=>Bounds(d,o,4)&&float.IsFinite(BitConverter.ToSingle(d,o))?BitConverter.ToSingle(d,o):0;
}
