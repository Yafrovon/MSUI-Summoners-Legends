using Godot;
using System.Text.Json.Nodes;

namespace ScrollsAndSlots.M0.World;

/// <summary>Composes owned gear over the natural atlas and attaches real item meshes to animated sockets.</summary>
public sealed class PackGear
{
    private readonly RegionPack _pack;
    private readonly LiveGearPalette _palette = new();
    private readonly Dictionary<string, JsonObject> _items;
    private readonly string[] _defaultClothes;
    private readonly Dictionary<string, Node3D> _models = new(StringComparer.Ordinal);
    private readonly Dictionary<string, ImageTexture> _atlases = new(StringComparer.Ordinal);
    private readonly Queue<string> _atlasOrder = new();
    private readonly Dictionary<string, Image> _layers = new(StringComparer.Ordinal);
    private PackGear(RegionPack pack)
    {
        _pack = pack;
        JsonObject data = pack.ReadJson("data/vanilla/equipment");
        if (data["schemaVersion"]?.GetValue<int>() != 1) throw new InvalidDataException("Unsupported equipment pack.");
        _defaultClothes = (data["defaultClothes"] as JsonArray)?.Select(x => x!.GetValue<string>()).ToArray() ?? [];
        _items = ((JsonArray)data["items"]!).Select(x => (JsonObject)x!).ToDictionary(x => x["id"]!.GetValue<string>());
    }
    public static PackGear? Open(string path, out string? error)
    {
        RegionPack? pack = RegionPack.Open(path, out error);
        if (pack is null) return null;
        try { return new PackGear(pack); }
        catch (Exception ex) when (ex is InvalidDataException or InvalidOperationException or ArgumentException) { error = ex.Message; return null; }
    }

    public void BindContent(ScrollsAndSlots.Game.Core.GameContent content)
    {
        foreach(var pair in _items)
        {
            if(!content.Items.TryGetValue(pair.Key,out var definition)) continue;
            string family=definition.Visual?.WeaponClass ?? "";
            pair.Value["weaponClass"]=family;
            int inventory=pair.Value["inventoryType"]?.GetValue<int>() ?? 0;
            if(inventory<=0) pair.Value["inventoryType"]=family.Contains("Bow",StringComparison.OrdinalIgnoreCase) && !family.Contains("Crossbow",StringComparison.OrdinalIgnoreCase) ? 15 :
                family.Contains("Gun",StringComparison.OrdinalIgnoreCase) || family.Contains("Crossbow",StringComparison.OrdinalIgnoreCase) ? 26 :
                definition.OccupiesBothHands ? 17 : definition.Slot==ScrollsAndSlots.Game.Core.GearSlot.MainHand ? 13 :
                definition.Slot==ScrollsAndSlots.Game.Core.GearSlot.OffHand ? (!string.IsNullOrEmpty(family) ? 13 : definition.Visual?.ArmorClass?.Contains("Shield",StringComparison.OrdinalIgnoreCase)==true ? 14 : 23) : 0;
        }
    }
    public void Apply(Node3D scene, RegionPack characterPack, PackAsset model, string element, IReadOnlyList<string> equipment, PackAppearance? appearances = null, ScrollsAndSlots.Game.Core.AppearanceReference? appearance = null)
    {
        string? race = model.Metadata?["race"]?.GetValue<string>(), sex = model.Metadata?["gender"]?.GetValue<string>();
        JsonObject[] items = equipment.Distinct().Where(_items.ContainsKey).Select(id => _items[id]).OrderBy(PaintOrder).ToArray();
        if (race is null && model.Metadata?["characterAppearance"] is JsonObject npc && appearances is not null)
        {
            appearance = appearances.Npc(npc); race = appearance?.Race; sex = appearance?.Sex;
        }
        if (race is null || sex is null)
        {
            Attach(scene, items.Where(x => x["slot"]?.GetValue<string>() is "MainHand" or "OffHand").ToArray(), null, null, element);
            return;
        }
        PackAsset? natural = characterPack.AssetsWithRole("natural-character-atlas").FirstOrDefault();
        if (natural is null && (appearances is null || appearance is null)) { Attach(scene, items, race, sex, element); return; }
        string key = model.Id + "/" + PackAppearance.Key(appearance) + "/" + element + "/" + string.Join(';', items.Select(x => x["id"]!.GetValue<string>()));
        if (!_atlases.TryGetValue(key, out ImageTexture? atlas))
        {
            using var image = appearances is not null && appearance is not null ? appearances.Compose(appearance) : new Image();
            if ((appearances is null || appearance is null) && image.LoadPngFromBuffer(characterPack.ReadBytes(natural!.Id)) != Error.Ok) throw new InvalidDataException("Invalid natural body atlas.");
            image.Convert(Image.Format.Rgba8);
            JsonObject[] clothes = _defaultClothes.Where(_items.ContainsKey).Select(x => _items[x]).Where(x => items.All(i => i["slot"]!.GetValue<string>() != x["slot"]!.GetValue<string>())).ToArray();
            foreach (JsonObject item in clothes.Concat(items).OrderBy(PaintOrder))
                if (item["layers"]?[sex + "/natural"]?.GetValue<string>() is { } layerId)
                {
                    Image layer = Layer(layerId);
                    using Image colored = LiveGearPalette.Recolor(layer, clothes.Contains(item) ? "natural" : element);
                    layer = colored;
                    if (layer.GetSize() != image.GetSize()) { layer = (Image)layer.Duplicate(); layer.Resize(image.GetWidth(), image.GetHeight(), Image.Interpolation.Nearest); }
                    image.BlendRect(layer, new Rect2I(Vector2I.Zero, layer.GetSize()), Vector2I.Zero);
                }
            image.GenerateMipmaps(); atlas = ImageTexture.CreateFromImage(image); _atlases[key] = atlas; _atlasOrder.Enqueue(key);
            while (_atlasOrder.Count > 128) _atlases.Remove(_atlasOrder.Dequeue());
        }
        int bodySlot = model.Metadata?["bodyTextureSlot"]?.GetValue<int>() ?? model.Metadata?["characterAppearance"]?["bodyTextureSlot"]?.GetValue<int>() ?? 0;
        ReplaceTexture(scene, "mat_" + bodySlot, atlas);
        if (appearances is not null && appearance is not null) appearances.Bind(scene, appearance);
        HashSet<int> visible = appearances is not null && appearance is not null ? appearances.Visible(appearance) : model.Metadata?["visibleGeosets"] is JsonArray baseSets ? baseSets.Select(x => x!.GetValue<int>()).ToHashSet() : [0];
        ApplyGeosets(visible, items);
        foreach (MeshInstance3D mesh in PackGltf.FindNodes<MeshInstance3D>(scene))
            if (Geoset(mesh, scene) is { } geoset) mesh.Visible = visible.Contains(geoset);
        foreach (JsonObject item in items)
            if (item["cloak"]?.GetValue<string>() is { } cloak && (model.Metadata?["capeTextureSlots"] as JsonArray ?? (appearance is null ? null : appearances?.CapeSlots(appearance))) is JsonArray capeSlots)
                {
                    var texture = _palette.Texture(_pack.LoadTexture(cloak), element);
                    foreach (JsonNode? slot in capeSlots) ReplaceTexture(scene, "mat_" + slot!.GetValue<int>(), texture);
                    // Old packs dropped the texture-slot name on unbound cape passes.
                    // Match only the cape geosets, never another missing body texture.
                    foreach (var mesh in PackGltf.FindNodes<MeshInstance3D>(scene))
                        if (Geoset(mesh, scene) is >= 1502 and <= 1599)
                            ReplaceTexture(mesh, "unbound_transparent", texture);
                }
        Attach(scene, items, race, sex, element);
    }
    private void Attach(Node3D scene, JsonObject[] items, string? race, string? sex, string element)
    {
        foreach (JsonObject item in items)
        {
            foreach (JsonObject binding in ((JsonArray)item["models"]!).OfType<JsonObject>())
            {
                if (binding["race"]?.GetValue<string>() is { } requiredRace && requiredRace != race || binding["sex"]?.GetValue<string>() is { } requiredSex && requiredSex != sex) continue;
                string id = binding["assetId"]!.GetValue<string>(); int socketId = binding["socket"]!.GetValue<int>();
                Node? socket = scene.FindChild("Attachment_" + socketId, true, false);
                if (socket is null) continue;
                if (!_models.TryGetValue(id, out Node3D? prototype)) { prototype = PackGltf.LoadScene(_pack.PathOf(id), _pack.Root); _models[id] = prototype; }
                var attachment = (Node3D)prototype.Duplicate(); attachment.Name = "Equipped_" + item["id"]!.GetValue<string>() + "_" + socketId;
                attachment.SetMeta("gear_slot", item["slot"]!.GetValue<string>());
                attachment.SetMeta("gear_weapon_class", item["weaponClass"]?.GetValue<string>() ?? "");
                attachment.SetMeta("gear_inventory", item["inventoryType"]?.GetValue<int>() ?? 0);
                attachment.SetMeta("gear_hand_socket", socketId);
                _palette.Apply(attachment, element);
                socket.AddChild(attachment);
            }
        }
    }
    public void Dispose() { foreach (Node3D model in _models.Values) model.Free(); _models.Clear(); _atlases.Clear(); _layers.Clear(); _palette.Clear(); }
    private Image Layer(string id)
    {
        if (_layers.TryGetValue(id, out Image? image)) return image;
        image = new Image(); if (image.LoadPngFromBuffer(_pack.ReadBytes(id)) != Error.Ok) throw new InvalidDataException("Invalid gear layer.");
        image.Convert(Image.Format.Rgba8); _layers[id] = image; return image;
    }
    private static int PaintOrder(JsonObject item) => item["slot"]?.GetValue<string>() switch
    { "Legs" => 2, "Chest" => 3, "Feet" => 4, "Wrist" => 5, "Waist" => 6, "Hands" => 7, "Tabard" => 8, "Back" => 9, _ => 10 };
    internal static void ReplaceTexture(Node3D scene, string target, Texture2D texture)
    {
        foreach (MeshInstance3D mesh in PackGltf.FindNodes<MeshInstance3D>(scene))
        {
            if (mesh.Mesh is null) continue;
            for (int i = 0; i < mesh.Mesh.GetSurfaceCount(); i++)
                if (mesh.GetActiveMaterial(i) is BaseMaterial3D material && (material.ResourceName == target || material.ResourceName.StartsWith(target + "__", StringComparison.Ordinal)))
                { var copy = (BaseMaterial3D)material.Duplicate(); copy.AlbedoTexture = texture;
                    if (material.ResourceName.Contains("unbound_transparent", StringComparison.Ordinal))
                    {
                        copy.AlbedoColor = Colors.White;
                        copy.Transparency = material.ResourceName.Contains("_blend1_", StringComparison.Ordinal)
                            ? BaseMaterial3D.TransparencyEnum.AlphaScissor : BaseMaterial3D.TransparencyEnum.Disabled;
                        copy.AlphaScissorThreshold = .35f;
                    }
                    copy.TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic; mesh.SetSurfaceOverrideMaterial(i, copy); }
        }
    }
    private static int? Geoset(Node node, Node root)
    {
        // Godot imports unnamed skinned nodes as Mesh, Mesh2, etc. The GLB
        // mesh resource keeps the real per-surface geoset. Armature_HairGeoset
        // describes a hair choice and must never control the entire body.
        if (node is MeshInstance3D mesh && mesh.Mesh is not null &&
            ScrollsAndSlots.Game.Core.CharacterGeosetNames.TryParse(mesh.Mesh.ResourceName, out int resourceId)) return resourceId;
        for (Node? current = node; current is not null && current != root; current = current.GetParent())
            if (ScrollsAndSlots.Game.Core.CharacterGeosetNames.TryParse(current.Name.ToString(), out int id)) return id;
        return null;
    }
    private static void ApplyGeosets(HashSet<int> visible, JsonObject[] items)
    {
        int? Group(string slot, int index)
        { JsonObject? item = items.FirstOrDefault(x => x["slot"]?.GetValue<string>() == slot); int value = item?["geosetGroups"]?[index]?.GetValue<int>() ?? 0; return value > 0 ? value : null; }
        void Hide(int min, int max) => visible.RemoveWhere(x => x >= min && x <= max);
        int? robe = Group("Chest", 2) ?? Group("Legs", 2);
        if (Group("Hands", 0) is { } gloves) { Hide(401,499);visible.Add(401+gloves); }
        else if (Group("Chest",0) is { } sleeves) visible.Add(801+sleeves);
        if (robe is { } skirt) { Hide(501,599);Hide(902,999);Hide(1100,1199);Hide(1300,1399);visible.Add(1301+skirt); }
        else if (Group("Feet",0) is { } boots) visible.Add(501+boots);
        else if (Group("Legs",1) is { } knees) visible.Add(901+knees);
        if (robe is null && Group("Tabard",0) is { } tabard) visible.Add(1201+tabard);
        if (robe is null && Group("Legs",0) is { } pants) visible.Add(1102+pants);
        if (items.Any(x => x["slot"]?.GetValue<string>()=="Back")) { Hide(1501,1599); visible.Add(1501+(Group("Back",0)??0)); }
        if (items.Any(x => x["slot"]?.GetValue<string>()=="Head")) Hide(1,99);
    }
}
