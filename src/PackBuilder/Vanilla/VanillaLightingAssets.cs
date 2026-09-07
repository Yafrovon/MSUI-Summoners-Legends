using System.Text.Json;
using System.Text.Json.Nodes;
using ScrollsAndSlots.Game.Core;
using ScrollsAndSlots.WowFormats;
using ScrollsAndSlots.PackBuilder.Packaging;
namespace ScrollsAndSlots.PackBuilder.Vanilla;

internal static class VanillaLightingAssets
{
    public static void Append(MpqMount mount, string directory, List<RecipeAsset> assets, List<string> fingerprints)
    {
        DbcFile Read(string name, int fields)
        {
            string path = @"DBFilesClient\" + name + ".dbc";
            byte[] bytes = mount.ReadFile(path) ?? throw new InvalidDataException("Required lighting table missing: " + path);
            fingerprints.Add(path.ToLowerInvariant() + ":" + ContentHash.Sha256Hex(bytes));
            DbcFile dbc = DbcFile.Parse(bytes, name);
            if (dbc.FieldCount < fields) throw new InvalidDataException("Wrong vanilla lighting layout: " + name);
            return dbc;
        }
        float Float(DbcFile d, int r, int f)
        { float v = BitConverter.Int32BitsToSingle(d.GetInt(r, f)); return float.IsFinite(v) ? v : throw new InvalidDataException("Non-finite lighting value."); }
        var lights = Read("Light", 12); var settings = Read("LightParams", 9);
        var colors = Read("LightIntBand", 34); var scalars = Read("LightFloatBand", 34);
        var colorRows = Enumerable.Range(0, colors.RecordCount).ToDictionary(r => colors.GetUInt(r, 0));
        var scalarRows = Enumerable.Range(0, scalars.RecordCount).ToDictionary(r => scalars.GetUInt(r, 0));
        ExteriorLightBand Band(uint id, bool color, int slot)
        {
            var dbc = color ? colors : scalars; var rows = color ? colorRows : scalarRows;
            if (!rows.TryGetValue(id, out int row)) return new([], []);
            int n = dbc.GetInt(row, 1);
            if (n < 0 || n > 16) throw new InvalidDataException("Invalid lighting key count.");
            var keys = Enumerable.Range(0, n).Select(i =>
            {
                uint packed = dbc.GetUInt(row, 18 + i);
                float[] value = color ? [((packed >> 16) & 255) / 255f, ((packed >> 8) & 255) / 255f, (packed & 255) / 255f] : [Float(dbc, row, 18 + i) / (slot == 0 ? 36 : 1)];
                return (Hour: dbc.GetUInt(row, 2 + i) / 120f, Value: value);
            }).OrderBy(x => x.Hour).ToArray();
            return new(keys.Select(x => x.Hour).ToArray(), keys.Select(x => x.Value).ToArray());
        }
        var catalog = new ExteriorLightCatalog(
            Enumerable.Range(0, lights.RecordCount).Select(r => new ExteriorLightZone(lights.GetUInt(r, 0), lights.GetInt(r, 1),
                [Float(lights,r,2)/36, Float(lights,r,3)/36, Float(lights,r,4)/36], Float(lights,r,5)/36, Float(lights,r,6)/36, lights.GetUInt(r,7))).ToArray(),
            Enumerable.Range(0, settings.RecordCount).ToDictionary(r => settings.GetUInt(r,0), r =>
            {
                uint id = settings.GetUInt(r,0);
                return new ExteriorLightSettings(Float(settings,r,3), Enumerable.Range(0,18).Select(i => Band(id*18-17+(uint)i,true,i)).ToArray(),
                    Enumerable.Range(0,6).Select(i => Band(id*6-5+(uint)i,false,i)).ToArray());
            }));
        // MSUIClient Parity112: max(day, night) intensity; zone colors stay raw.
        byte[] dnc = mount.ReadFile(@"World\dnc.db") ?? throw new InvalidDataException("Missing World/dnc.db.");
        fingerprints.Add("world/dnc.db:" + ContentHash.Sha256Hex(dnc));
        int columns = BitConverter.ToInt32(dnc, 0), start = 8 + columns * 8;
        var names = new string[columns]; int end = dnc.Length;
        for (int c = 0; c < columns; c++)
        {
            int offset = BitConverter.ToInt32(dnc, 12 + c * 8); end = Math.Min(end, offset);
            names[c] = System.Text.Encoding.ASCII.GetString(dnc, offset, Array.IndexOf(dnc, (byte)0, offset) - offset);
        }
        float Value(int row, string name) => BitConverter.ToSingle(dnc, start + row * columns * 8 + Array.IndexOf(names, name) * 8 + 4);
        int count = (end - start) / (columns * 8);
        catalog = catalog with { DirectionalIntensity = new ExteriorLightBand(
            Enumerable.Range(0, count).Select(r => Value(r, "Hour")).ToArray(),
            Enumerable.Range(0, count).Select(r => new[] { Math.Max(Value(r, "DayIntensity"), Value(r, "NightIntensity")) }).ToArray()) };
        File.WriteAllText(Path.Combine(directory, "exterior-lighting.json"), JsonSerializer.Serialize(catalog));
        assets.Add(new RecipeAsset { Id = "data/vanilla/exterior-lighting", Kind = "data", Source = "exterior-lighting.json", MediaType = "application/json",
            Metadata = new JsonObject { ["role"] = "exterior-lighting", ["source"] = "Light/LightParams/LightIntBand/LightFloatBand.dbc" } });
    }
}
