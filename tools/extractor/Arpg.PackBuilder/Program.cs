using Arpg.PackBuilder.Cli;
using Arpg.Formats;
using Arpg.PackBuilder.Vanilla;

if (args is ["war-mara", var dataPath, var portrait])
{
    using var mount = new MpqMount(dataPath);
    byte[] Read(string path) => mount.ReadFile(path) ?? throw new FileNotFoundException(path);
    var wizard = CreatureDisplayInfoTable.Parse(Read(CreatureDisplayInfoTable.MpqPath)).Find(10129);
    var look = CreatureDisplayExtraTable.Parse(Read(CreatureDisplayExtraTable.MpqPath)).Find(wizard?.ExtendedDisplayId ?? 0)
        ?? throw new InvalidDataException("Missing Human Wizard appearance");
    var sections = CharSectionsTable.Parse(Read(CharSectionsTable.MpqPath));
    CharSectionRow Section(uint type, int style, uint color) =>
        sections.Find(look.Race, look.Sex, type, style, (int)color) ?? throw new InvalidDataException("Missing face layer");
    byte[] Part(string path) => CharacterModelBinding.ReadRequiredCharacterTexture(
        mount, path, "Human", "Female", "Mara", (_, _) => {});
    var skin = Section(CharSectionsTable.SectionSkin, -1, look.Skin);
    var hair = Section(CharSectionsTable.SectionHair, look.HairStyle, look.HairColor);
    var baseAtlas = VanillaCreaturePackCompiler.BakedNpcTextureCandidates(look.BakeName)
        .Select(path => mount.ReadFile(path)).FirstOrDefault(bytes => bytes != null)
        ?? throw new InvalidDataException("Missing Human Wizard atlas");
    var face = Section(CharSectionsTable.SectionFace, 8, look.Skin);
    var layers = new List<AppearanceLayer>{
        new(Part(face.Texture1), AppearanceRegion.FaceLower),
        new(Part(face.Texture2), AppearanceRegion.FaceUpper)
    };
    if (hair.Texture2.Length > 0) layers.Add(new(Part(hair.Texture2), AppearanceRegion.FaceLower));
    if (hair.Texture3.Length > 0) layers.Add(new(Part(hair.Texture3), AppearanceRegion.FaceUpper));
    var head = CharacterAtlasCompositor.ComposeImage(Part(skin.Texture1), layers);
    var body = CharacterAtlasCompositor.ComposeImage(baseAtlas, []);
    if (head.Width != body.Width || head.Height != body.Height)
        throw new InvalidDataException("Mismatched human character atlases");
    // Only replace the two facial atlas regions. Keep the baked robe and the separate hair mesh.
    for (int y = head.Height * 160 / 256; y < head.Height; y++)
        Array.Copy(head.Bgra, 4*y*head.Width, body.Bgra, 4*y*body.Width, 2*head.Width);
    File.WriteAllBytes(portrait, CharacterAtlasCompositor.EncodePng(body));
    return 0;
}

if (args is ["war-icons", var client, var list, var folder])
{
    using var mount = new Arpg.Formats.MpqMount(client);
    Directory.CreateDirectory(folder);
    var seen = new HashSet<string>();
    foreach (var line in File.ReadLines(list).Where(l => l.Length > 0 && !l.StartsWith('#')))
    {
        var row = line.Split('|');
        if (row.Length != 3 || row.Take(2).Any(s => !System.Text.RegularExpressions.Regex.IsMatch(s, "^[a-z0-9_-]+$"))
            || !seen.Add(row[0])) throw new InvalidDataException(line);
        var path = $@"Interface\Icons\{row[1]}.blp";
        var bytes = mount.ReadFile(path);
        var png = bytes == null ? null : TextureDecoding.TryDecodePng(bytes);
        if (png == null) throw new InvalidDataException("Missing or invalid reward icon " + path);
        File.WriteAllBytes(Path.Combine(folder, "mark-" + row[0] + ".png"), png);
    }
    Console.WriteLine($"Extracted {seen.Count} interface icons");
    return 0;
}

if (args is ["war-maps", var data, var output])
{
    using var mount = new Arpg.Formats.MpqMount(data);
    MapArtwork.Export(output, mount);
    return 0;
}

using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    cancellation.Cancel();
};

return await PackBuilderCli.RunAsync(
    args,
    Console.Out,
    Console.Error,
    cancellation.Token);
