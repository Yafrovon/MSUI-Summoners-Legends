using ScrollsAndSlots.WowFormats;

if (args.Length != 2) throw new ArgumentException("Source.Catalog <client-data> <output-directory>");
using var mount = new MpqMount(args[0]);
Directory.CreateDirectory(args[1]);
foreach (string name in new[] { "ItemSet", "ItemDisplayInfo", "Map" })
{
    byte[] data = mount.ReadFile($@"DBFilesClient\{name}.dbc") ?? throw new InvalidDataException("Missing " + name);
    File.WriteAllBytes(Path.Combine(args[1], name + ".dbc"), data);
    Console.WriteLine($"{name}: {data.Length} bytes; {BitConverter.ToInt32(data,4)} rows, {BitConverter.ToInt32(data,8)} fields");
}
