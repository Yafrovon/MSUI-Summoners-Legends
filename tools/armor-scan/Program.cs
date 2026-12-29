using ScrollsAndSlots.WowFormats;
using ScrollsAndSlots.WowFormats.Mpq;

// Keep local client tables and path checks in ignored working storage.
if (args.Length != 1) throw new ArgumentException("Pass the vanilla client Data directory.");
var folder = Path.Combine("_work", "armor-review");
Directory.CreateDirectory(folder);
var archives = MpqMount.OrderArchives(Directory.GetFiles(args[0], "*.MPQ"))
    .Select(MpqArchive.Open).OfType<MpqArchive>().ToList();
try
{
    foreach (var name in new[] { "ItemDisplayInfo", "ItemSet", "CreatureDisplayInfo", "CreatureDisplayInfoExtra" })
    {
        var path = @"DBFilesClient\" + name + ".dbc";
        var bytes = archives.Select(a => a.ReadFile(path)).FirstOrDefault(b => b != null)
            ?? throw new FileNotFoundException(path);
        File.WriteAllBytes(Path.Combine(folder, name + ".dbc"), bytes);
    }
    // Optional exact paths sent by the catalog builder. No alternate race fallback.
    string? request;
    while (Console.IsInputRedirected && (request = Console.ReadLine()) != null)
    {
        if (!request.StartsWith(@"Item\ObjectComponents\", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Only equipment model requests are allowed.");
        if (archives.Any(a => a.HasFile(request))) Console.WriteLine(request);
    }
}
finally
{
    foreach (var archive in archives) archive.Dispose();
}
