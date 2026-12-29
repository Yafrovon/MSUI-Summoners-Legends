using System.Text;
using System.Text.Json.Nodes;
using Arpg.Formats;
using Arpg.PackBuilder.Packaging;
using Arpg.PackBuilder.Vanilla;

// Builds a private creature pack from a 3.3.5 client. The client is only read.
//   three-bodies <client Data folder> <pack folder> <display id>...
// Give "list" as the pack folder to print what each display contains without writing.
if (args.Length < 3) { Console.Error.WriteLine("three-bodies <Data> <pack folder | list> <display id>..."); return 2; }
string data = Path.GetFullPath(args[0]);
string locale = Directory.EnumerateDirectories(data, "????").First(p => File.Exists(Path.Combine(p, $"locale-{Path.GetFileName(p)}.MPQ")));
using var mount = new MpqMount(data);
using var words = new MpqMount(locale);
var used = new SortedDictionary<string, string>(StringComparer.Ordinal);
byte[]? Find(string path)
{
    // The tables live in the locale archives. Everything else lives beside them.
    byte[]? bytes = path.EndsWith(".dbc", StringComparison.OrdinalIgnoreCase)
        ? words.ReadFile(path) ?? mount.ReadFile(path) : mount.ReadFile(path) ?? words.ReadFile(path);
    if (bytes != null) used[path] = ContentHash.Sha256Hex(bytes);
    return bytes;
}
byte[] Need(string path) => Find(path) ?? throw new FileNotFoundException(path);

var resolver = new CreatureModelResolver(CreatureDisplayInfoTable.Parse(Need(CreatureDisplayInfoTable.MpqPath)),
    CreatureModelDataTable.Parse(Need(CreatureModelDataTable.MpqPath)));
var wanted = VanillaCreaturePackCompiler.CreatureAnimationsToBake.ToHashSet();
bool list = args[1] == "list";
string temp = Path.Combine(Path.GetTempPath(), $"three-bodies-{Guid.NewGuid():N}");
Directory.CreateDirectory(temp);
try
{
    var assets = new List<RecipeAsset>();
    foreach (uint id in args.Skip(2).Select(uint.Parse))
    {
        if (!resolver.TryResolve(id, out var info)) throw new InvalidDataException($"No display {id}");
        string path = info.ModelPath.Replace('/', '\\'), stem = path[..^3];
        Console.WriteLine($"{id}: {path}, scale {info.Scale:F2}, skins {string.Join(" / ", CreatureModelResolver.MonsterSkinPaths(info))}");
        byte[] source = Need(path);
        byte[] flat = ThreeWrathModel.Convert(source, Need(stem + "00.skin"),
            (clip, variation) => Find($"{stem}{clip:D4}-{variation:D2}.anim"), wanted, Console.Out);
        var model = M2Reader.Parse(flat) ?? throw new InvalidDataException($"The rewritten {path} does not parse");
        var skins = CreatureModelResolver.MonsterSkinPaths(info);
        var look = ThreeLook.Dress(id, Need, model);
        Console.WriteLine($"  {ThreeLook.Unfold(model)} doubled triangles removed");
        var textures = new Dictionary<int, byte[]>();
        for (int i = 0; i < model.Textures.Count; i++)
        {
            var t = model.Textures[i];
            string? file = t.Type switch { 0 => t.Filename.Replace('/', '\\'), 11 => skins[0], 12 => skins[1], 13 => skins[2], _ => look.GetValueOrDefault(t.Type) };
            if (string.IsNullOrWhiteSpace(file) && t.Type is 11 or 12 or 13) file = skins.FirstOrDefault(s => s.Length > 0);
            byte[]? bytes = string.IsNullOrWhiteSpace(file) ? null : Find(file);
            Console.WriteLine($"  texture {i} type {t.Type}: {file ?? "none"}{(bytes == null ? "  MISSING" : "")}");
            if (bytes != null) textures[i] = bytes;
        }
        Console.WriteLine("  parts " + string.Join(" ", model.Submeshes.Select(s => s.Id)) + ", blends " +
            string.Join(" ", model.RenderFlags.Select(f => f.BlendingMode)));
        if (list) continue;
        int[] clips = VanillaCreaturePackCompiler.CreatureAnimationsToBake.Where(c =>
            model.TryFindSequenceIndexByAnimationId(c) is >= 0 and var n && model.Sequences[n].DurationMs > 0).ToArray();
        string glb = $"{id}.glb";
        if (!SkinnedGlbWriter.SaveSkinnedGlb(model, textures, Path.Combine(temp, glb), clips))
            throw new InvalidDataException($"Could not write {id}");
        assets.Add(new RecipeAsset
        {
            Id = $"models/wrath/creature/{id}", Kind = "model", Source = glb, MediaType = MediaTypes.GltfBinary,
            Metadata = new JsonObject
            {
                ["role"] = "creature", ["displayId"] = id, ["wowPath"] = path,
                ["scale"] = Math.Round(Math.Clamp(info.Scale, .05f, 20f), 4), ["defaultAnimation"] = "Stand",
                ["animationIds"] = new JsonArray(clips.Select(c => (JsonNode)c).ToArray()),
                ["animations"] = new JsonArray(clips.Select(c => (JsonNode)SkinnedGlbWriter.AnimationName(c)).ToArray()),
                ["monsterSkins"] = new JsonArray(skins.Select(s => (JsonNode)s).ToArray()),
            },
        });
    }
    if (list) return 0;
    string print = string.Concat(used.Select(x => x.Key.Replace('\\', '/').ToLowerInvariant() + ":" + x.Value + "\n"));
    await new PackCompiler().BuildAsync(new PackRecipe
    {
        SchemaVersion = PackSchema.RecipeVersion, PackVersion = $"wrath-creatures-{Path.GetFileName(args[1])}-v1",
        Source = new PackSource { Client = "world-of-warcraft", Era = "wrath", Build = "3.3.5.12340",
            Fingerprint = ContentHash.AsContentId(ContentHash.Sha256Hex(Encoding.UTF8.GetBytes(print))) },
        Assets = assets,
    }, temp, Path.GetFullPath(args[1]), replace: true);
    Console.WriteLine($"Packed {assets.Count} bodies into {args[1]}");
    return 0;
}
finally { Directory.Delete(temp, true); }   // This run's own scratch folder.
