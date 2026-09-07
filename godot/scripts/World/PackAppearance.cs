using Godot;
using System.Text.Json.Nodes;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0.World;

/// <summary>Natural client layers, selected independently of elemental clothing colors.</summary>
public sealed class PackAppearance
{
    private readonly RegionPack _pack;
    private readonly Dictionary<(string, string), JsonObject> _characters;
    private PackAppearance(RegionPack pack)
    {
        _pack = pack;
        JsonObject data = pack.ReadJson("data/vanilla/appearance");
        if (data["schemaVersion"]?.GetValue<int>() != 1) throw new InvalidDataException("Unsupported appearance pack.");
        _characters = ((JsonArray)data["characters"]!).OfType<JsonObject>().ToDictionary(x => (x["race"]!.GetValue<string>(), x["sex"]!.GetValue<string>()));
    }
    public static PackAppearance? Open(string path, out string? error)
    {
        RegionPack? pack = RegionPack.Open(path, out error);
        if (pack is null) return null;
        try { return new PackAppearance(pack); }
        catch (Exception ex) when (ex is InvalidDataException or InvalidOperationException or ArgumentException) { error = ex.Message; return null; }
    }
    public static string Key(AppearanceReference? a) => a is null ? "default" : $"{a.Race}/{a.Sex}/{a.SkinId}/{a.FaceId}/{a.HairStyleId}/{a.HairColorId}/{a.FacialHairId}";
    private JsonObject Character(AppearanceReference a) => _characters[(a.Race!, a.Sex!)];
    private JsonObject? Row(AppearanceReference a, int section, int variation, int color) => ((JsonArray)Character(a)["rows"]!).OfType<JsonObject>()
        .FirstOrDefault(x => x["section"]!.GetValue<int>() == section && x["variation"]!.GetValue<int>() == variation && x["color"]!.GetValue<int>() == color);
    private Image Read(string id)
    {
        var image = new Image();
        if (image.LoadPngFromBuffer(_pack.ReadBytes(id)) != Error.Ok) throw new InvalidDataException("Invalid appearance layer.");
        image.Convert(Image.Format.Rgba8); return image;
    }
    public AppearanceReference? Npc(JsonObject metadata)
    {
        string? race = metadata["raceId"]?.GetValue<int>() switch { 1 => "Human", 2 => "Orc", 3 => "Dwarf", 4 => "Night Elf", 5 => "Undead", 6 => "Tauren", 7 => "Gnome", 8 => "Troll", _ => null };
        string sex = metadata["sexId"]?.GetValue<int>() == 1 ? "Female" : "Male";
        if (race is null || !_characters.TryGetValue((race, sex), out JsonObject? c)) return null;
        JsonObject[] rows = ((JsonArray)c["rows"]!).OfType<JsonObject>().ToArray();
        int Pick(string field, int fallback = 0) => metadata[field]?.GetValue<int>() ?? fallback;
        int skin = Pick("skinId");
        if (!rows.Any(x => x["section"]!.GetValue<int>() == 0 && x["color"]!.GetValue<int>() == skin)) skin = rows.First(x => x["section"]!.GetValue<int>() == 0)["color"]!.GetValue<int>();
        var hairStyles = (JsonObject)c["hairGeosets"]!;
        int hair = Pick("hairStyleId");
        if (!hairStyles.ContainsKey(hair.ToString())) hair = int.Parse(hairStyles.First().Key);
        int color = Pick("hairColorId");
        var palette = rows.Where(x => x["section"]!.GetValue<int>() == 3 && x["variation"]!.GetValue<int>() == hair).ToArray();
        if (!palette.Any(x => x["color"]!.GetValue<int>() == color)) color = palette[0]["color"]!.GetValue<int>();
        int facial = Pick("facialHairId");
        if (((JsonObject)c["facialGeosets"]!).ContainsKey(facial.ToString()) == false) facial = int.Parse(((JsonObject)c["facialGeosets"]!).First().Key);
        return new AppearanceReference { Race = race, Sex = sex, SkinId = skin, FaceId = Pick("faceId"), HairStyleId = hair, HairColorId = color, FacialHairId = facial };
    }
    public JsonArray? CapeSlots(AppearanceReference a) => Character(a)["capeSlots"] as JsonArray;
    public Image Compose(AppearanceReference a)
    {
        Image image = Read(Row(a, 0, 0, a.SkinId!.Value)?["texture1"]?.GetValue<string>() ?? throw new InvalidDataException("Missing skin."));
        void Blend(JsonObject? row, string field, int x, int y, int width, int height)
        {
            if (row?[field]?.GetValue<string>() is not { } id) return;
            using Image layer = Read(id);
            int w = width * image.GetWidth() / 256, h = height * image.GetHeight() / 256;
            layer.Resize(w, h, Image.Interpolation.Nearest);
            image.BlendRect(layer, new Rect2I(0, 0, w, h), new Vector2I(x * image.GetWidth() / 256, y * image.GetHeight() / 256));
        }
        void Face(JsonObject? row, string lower, string upper) { Blend(row, lower, 0, 192, 128, 64); Blend(row, upper, 0, 160, 128, 32); }
        Face(Row(a, 1, a.FaceId!.Value, a.SkinId.Value), "texture1", "texture2");
        Face(Row(a, 2, a.FacialHairId!.Value, a.HairColorId!.Value), "texture1", "texture2");
        Face(Row(a, 3, a.HairStyleId!.Value, a.HairColorId.Value), "texture2", "texture3");
        JsonObject? underwear = Row(a, 4, 0, a.SkinId.Value);
        Blend(underwear, "texture1", 128, 96, 128, 64); Blend(underwear, "texture2", 128, 0, 128, 64);
        return image;
    }
    public HashSet<int> Visible(AppearanceReference a)
    {
        JsonObject c = Character(a);
        var result = ((JsonArray)c["facialGeosets"]![a.FacialHairId!.Value.ToString()]!).Select(x => x!.GetValue<int>()).ToHashSet();
        result.RemoveWhere(x => x is > 0 and < 100);
        int hair = c["hairGeosets"]![a.HairStyleId!.Value.ToString()]!.GetValue<int>();
        if (hair > 0) result.Add(hair);
        return result;
    }
    public void Bind(Node3D scene, AppearanceReference a)
    {
        void Slots(string name, JsonObject? row, string field)
        {
            if (row?[field]?.GetValue<string>() is not { } id) return;
            foreach (JsonNode? slot in (JsonArray)Character(a)[name]!) PackGear.ReplaceTexture(scene, "mat_" + slot!.GetValue<int>(), _pack.LoadTexture(id));
        }
        Slots("hairSlots", Row(a, 3, a.HairStyleId!.Value, a.HairColorId!.Value), "texture1");
        Slots("extraSkinSlots", Row(a, 0, 0, a.SkinId!.Value), "texture2");
        Slots("facialSlots", Row(a, 2, a.FacialHairId!.Value, a.HairColorId.Value), "texture1");
    }
}
