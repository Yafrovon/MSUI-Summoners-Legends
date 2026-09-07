using System.Text.Json;
using System.Text.Json.Nodes;
using ScrollsAndSlots.PackBuilder.Packaging;
using ScrollsAndSlots.WowFormats;

namespace ScrollsAndSlots.PackBuilder.Vanilla;

internal static class VanillaLoginAssets
{
    internal static void Append(MpqMount mount, string temporary, List<RecipeAsset> assets, List<string> fingerprints)
    {
        byte[] Read(string path)
        {
            byte[] bytes = mount.ReadFile(path) ?? throw new InvalidDataException("Required vanilla login asset missing: " + path);
            fingerprints.Add(path.ToLowerInvariant() + ":" + ContentHash.Sha256Hex(bytes));
            return bytes;
        }
        void Asset(string id, string kind, string file, string media, byte[] bytes, string source)
        {
            File.WriteAllBytes(Path.Combine(temporary, file), bytes);
            assets.Add(new RecipeAsset { Id = id, Kind = kind, Source = file, MediaType = media,
                Metadata = new JsonObject { ["sourcePath"] = source } });
        }
        const string modelPath = @"Interface\Glues\Models\UI_MainMenu\UI_MainMenu.m2";
        byte[] data = Read(modelPath);
        M2Model model = M2Reader.Parse(data) ?? throw new InvalidDataException("Invalid classic login model.");
        var textures = new Dictionary<int, byte[]>();
        for (int i = 0; i < model.Textures.Count; i++)
            if (model.Textures[i].Type == 0) textures[i] = Read(model.Textures[i].Filename);
        if (!SkinnedGlbWriter.SaveSkinnedGlb(model, textures, Path.Combine(temporary, "login.glb"), [0]))
            throw new InvalidDataException("Could not compile the classic login model.");
        assets.Add(new RecipeAsset { Id = "models/vanilla/ui/login", Kind = "model", Source = "login.glb", MediaType = MediaTypes.GltfBinary,
            Metadata = new JsonObject { ["sourcePath"] = modelPath } });
        // Vanilla MD20 camera: header 0x124, 124-byte records, 28-byte tracks.
        // Layout verified against the client bytes and WoWee's vanilla M2CameraDisk.
        // AccountLogin.lua selects camera 0 and sequence 0.
        int offset = checked((int)BitConverter.ToUInt32(data, 0x128));
        if (BitConverter.ToUInt32(data, 0x124) != 1 || offset < 0x144 || offset + 124 > data.Length)
            throw new InvalidDataException("Unexpected classic login camera table.");
        float[] Position(int baseOffset, int trackOffset)
        {
            float[] value = Enumerable.Range(0, 3).Select(i => BitConverter.ToSingle(data, offset + baseOffset + i * 4)).ToArray();
            uint count = BitConverter.ToUInt32(data, offset + trackOffset + 20);
            if (count > 0)
            {
                int key = checked((int)BitConverter.ToUInt32(data, offset + trackOffset + 24));
                if (key < 0 || key + 12 > data.Length) throw new InvalidDataException("Invalid login camera track.");
                for (int i = 0; i < 3; i++) value[i] += BitConverter.ToSingle(data, key + i * 4);
            }
            return [value[0], value[2], -value[1]];
        }
        var camera = new { source = modelPath, position = Position(44, 16), target = Position(84, 56),
            fieldOfViewRadians = BitConverter.ToSingle(data, offset + 4), farClip = BitConverter.ToSingle(data, offset + 8),
            nearClip = BitConverter.ToSingle(data, offset + 12), animation = "Stand" };
        var settings = JsonSerializer.SerializeToNode(camera)!.AsObject();
        settings["rig"] = M2LoginRig.Read(model);
        var emitters = new JsonArray();
        for (int i = 0; i < model.ParticleEmitters.Count; i++)
        {
            var emitter = model.ParticleEmitters[i];
            if (string.IsNullOrEmpty(emitter.TextureName)) continue;
            byte[] png = TextureDecoding.TryDecodePng(Read(emitter.TextureName)) ?? throw new InvalidDataException("Invalid login particle texture.");
            string id = "textures/vanilla/ui/login-particle-" + i;
            Asset(id, "texture", "login-particle-" + i + ".png", MediaTypes.Png, png, emitter.TextureName);
            var motion = emitter.Motion;
            string Color(System.Numerics.Vector3 value) => $"#{(int)Math.Clamp(value.X,0,255):x2}{(int)Math.Clamp(value.Y,0,255):x2}{(int)Math.Clamp(value.Z,0,255):x2}";
            var white = new System.Numerics.Vector3(255);
            var animation = M2EffectTracks.Particle(model, i);
            foreach (var track in animation["tracks"]!.AsObject()) if (track.Value is JsonObject t) t["loop"] = true;
            emitters.Add(new JsonObject { ["texture"] = id, ["position"] = new JsonArray(emitter.Position.X, emitter.Position.Y, emitter.Position.Z),
                ["scale"] = emitter.Scale, ["blendMode"] = emitter.BlendMode, ["rows"] = emitter.TileRows, ["columns"] = emitter.TileCols,
                ["birth"] = Color(emitter.ColorRamp?.Start ?? emitter.ColorRgb ?? white), ["mid"] = Color(emitter.ColorRamp?.Mid ?? emitter.ColorRgb ?? white),
                ["death"] = Color(emitter.ColorRamp?.End ?? emitter.ColorRgb ?? white), ["animation"] = animation,
                ["speed"] = motion?.EmissionSpeed ?? 0, ["variation"] = motion?.SpeedVariation ?? 0, ["gravity"] = motion?.Gravity ?? 0,
                ["lifespan"] = motion?.Lifespan ?? 1, ["rate"] = motion?.EmissionRate ?? 10, ["spread"] = motion?.VerticalRange ?? 0,
                ["areaLength"] = motion?.EmissionAreaLength ?? 0, ["areaWidth"] = motion?.EmissionAreaWidth ?? 0 });
        }
        settings["rig"]!["emitters"] = emitters;
        Asset("data/vanilla/ui/login", "data", "login.json", MediaTypes.Json, JsonSerializer.SerializeToUtf8Bytes(settings), modelPath);
        const string fontPath = @"Fonts\FRIZQT__.TTF";
        Asset("fonts/vanilla/ui/friz", "font", "friz.ttf", "font/ttf", Read(fontPath), fontPath);
        const string musicPath = @"Sound\Music\GlueScreenMusic\wow_main_theme.mp3";
        Asset("audio/vanilla/ui/login", "audio", "login.mp3", "audio/mpeg", Read(musicPath), musicPath);
        // Retain source provenance without bundling raw XML/Lua in the code repository.
        Read(@"Interface\GlueXML\AccountLogin.xml"); Read(@"Interface\GlueXML\AccountLogin.lua");
        Read(@"Interface\GlueXML\GlueBasicControls.xml"); Read(@"Interface\FrameXML\UIPanelTemplates.xml");
    }
}
