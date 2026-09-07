using System.Numerics;
using System.Text.Json.Nodes;

namespace ScrollsAndSlots.WowFormats;

/// <summary>Vanilla glue-scene light rig, matching MSUIClient Engine/GlueScene.cs.</summary>
public static class M2LoginRig
{
    public static JsonObject Read(M2Model model)
    {
        byte[] data = model.SourceBytes ?? throw new InvalidDataException("Login requires source bytes.");
        uint U(int o) => o >= 0 && o <= data.Length - 4 ? BitConverter.ToUInt32(data, o) : throw new InvalidDataException("Invalid login rig offset.");
        float F(int o) => BitConverter.ToSingle(data, o);
        Vector3 V(int o) => new(F(o), F(o + 4), F(o + 8));
        Vector3 Y(Vector3 v) => new(v.X, v.Z, -v.Y);
        JsonArray A(Vector3 v) => new(v.X, v.Y, v.Z);
        int Key(int o, int size) { int k = checked((int)U(o + 24)); return U(o + 20) > 0 && k >= 0 && k <= data.Length - size ? k : -1; }
        float Scalar(int o) => Key(o, 4) is int k && k >= 0 ? F(k) : 0;
        Vector3 Color(int o) => Key(o, 12) is int k && k >= 0 ? V(k) : Vector3.One;
        Vector3 Direction(int bone)
        {
            var chain = new List<Quaternion>(); var seen = new HashSet<int>();
            while (bone >= 0 && bone < model.Bones.Count && seen.Add(bone))
            {
                int o = checked((int)U(0x38)) + bone * 108, k = Key(o + 40, 16);
                chain.Add(k < 0 ? Quaternion.Identity : new Quaternion(F(k), F(k + 4), F(k + 8), F(k + 12)));
                if ((U(o + 4) & 4) != 0) break;
                bone = BitConverter.ToInt16(data, o + 8);
            }
            Quaternion rotation = Quaternion.Identity;
            for (int i = chain.Count - 1; i >= 0; i--) rotation *= chain[i];
            Vector3 axis = Y(Vector3.Transform(Vector3.UnitZ, rotation));
            return axis.LengthSquared() > .000001f ? Vector3.Normalize(axis) : Vector3.UnitY;
        }
        uint count = U(0x11c); int offset = checked((int)U(0x120));
        if (count > 4 || offset < 0 || offset + count * 212 > data.Length) throw new InvalidDataException("Unexpected login light table.");
        var lights = new JsonArray(); Vector3 ambient = Vector3.Zero;
        for (int i = 0; i < count; i++)
        {
            int o = offset + i * 212, type = BitConverter.ToUInt16(data, o);
            ambient += Color(o + 16) * Scalar(o + 44);
            float intensity = Scalar(o + 100);
            if (intensity > .0001f) lights.Add(new JsonObject { ["type"] = type,
                ["position"] = A(type == 0 ? Direction(BitConverter.ToInt16(data, o + 2)) : Y(V(o + 4))),
                ["color"] = A(Color(o + 72) * intensity) });
        }
        var materials = M2EffectTracks.Materials(model);
        foreach (var (key, value) in materials)
        {
            var flags = model.RenderFlags[model.Batches[int.Parse(key)].MaterialIndex];
            value!["unlit"] = (flags.Flags & 1) != 0;
            value["twoSided"] = (flags.Flags & 4) != 0;
        }
        // Glue material tracks loop at their own last key unless a global sequence supplies the period.
        void Loop(JsonNode? node)
        {
            if (node is JsonObject obj)
            {
                if (obj["times"] is JsonArray times && times.Count > 0)
                {
                    if (obj["loop"]?.GetValue<bool>() != true) obj["duration"] = Math.Max(1, times[^1]!.GetValue<long>());
                    obj["loop"] = true;
                }
                foreach (var child in obj.ToArray()) Loop(child.Value);
            }
            else if (node is JsonArray array) foreach (var child in array) Loop(child);
        }
        Loop(materials);
        var bones = M2EffectTracks.Bones(model); Loop(bones);
        return new JsonObject { ["ambient"] = A(Vector3.Max(ambient, new Vector3(.03f))), ["lights"] = lights,
            ["materials"] = materials, ["bones"] = bones };
    }
}
