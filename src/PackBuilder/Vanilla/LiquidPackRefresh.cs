using System.Text.Json.Nodes;
using ScrollsAndSlots.PackBuilder.Packaging;
using System.Security.Cryptography;
using ScrollsAndSlots.WowFormats;
namespace ScrollsAndSlots.PackBuilder.Vanilla;
public static class LiquidPackRefresh
{
    public static async Task<int> Run(string[] args, TextWriter output)
    {
        if(args.Length!=2) throw new ArgumentException("refresh-liquids <client Data directory> <local packs directory>");
        args[0]=Path.GetFullPath(args[0]);args[1]=Path.GetFullPath(args[1]);
        PathSafety.EnsureNoOverlap(args[0],"Client data",args[1],"Local packs");
        PathSafety.EnsureNoReparsePoints(args[1],"Local packs");
        using var mount=new MpqMount(args[0]);
        var textureCache=new Dictionary<int,LiquidTextureExporter.Atlas>();
        foreach(string manifestPath in Directory.EnumerateFiles(args[1],"manifest.json",SearchOption.AllDirectories))
        {
            string root=Path.GetDirectoryName(manifestPath)!;
            var manifest=JsonNode.Parse(await File.ReadAllTextAsync(manifestPath))!.AsObject();
            var assets=manifest["assets"]!.AsArray().OfType<JsonObject>().ToArray();
            foreach(var asset in assets.Where(a=>a["metadata"]?["role"]?.GetValue<string>()=="region"))
            {
                string objectPath=Path.GetFullPath(Path.Combine(root,asset["objectPath"]!.GetValue<string>()));
                if(!objectPath.StartsWith(Path.GetFullPath(root)+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Region object escapes its pack.");
                PathSafety.EnsureNoReparsePoints(objectPath,"Region object");
                var region=JsonNode.Parse(await File.ReadAllTextAsync(objectPath))!.AsObject();
                var liquids=VanillaLiquidExporter.Build(mount,region,id=>assets.FirstOrDefault(a=>a["id"]!.GetValue<string>()==id)?["metadata"]?["wowPath"]?.GetValue<string>());
                region["liquids"]=liquids;
                var textures=new JsonObject();
                foreach(int type in liquids.SelectMany(l=>l!["cells"]!.AsArray()).Select(c=>c![0]!.GetValue<int>()).Distinct())
                {
                    if(!textureCache.TryGetValue(type,out var atlas))textureCache[type]=atlas=LiquidTextureExporter.Build(mount,type);
                    string hashTexture=ContentHash.Sha256Hex(atlas.Png),texturePath=$"objects/sha256/{hashTexture[..2]}/{hashTexture}.png",id="textures/vanilla/liquid/"+type;
                    Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(root,texturePath))!);await File.WriteAllBytesAsync(Path.Combine(root,texturePath),atlas.Png);
                    var manifestAssets=manifest["assets"]!.AsArray();
                    if(manifestAssets.OfType<JsonObject>().FirstOrDefault(a=>a["id"]!.GetValue<string>()==id) is {} existing)manifestAssets.Remove(existing);
                    manifestAssets.Add(new JsonObject{["id"]=id,["kind"]="texture",["mediaType"]="image/png",["objectPath"]=texturePath,["sha256"]=hashTexture,["size"]=atlas.Png.Length,["dependsOn"]=new JsonArray(),["metadata"]=new JsonObject{["role"]="liquid-frames"}});
                    textures[type.ToString()]=new JsonObject{["assetId"]=id,["frames"]=atlas.Frames,["columns"]=atlas.Columns,["rows"]=atlas.Rows};
                }
                region["liquidTextures"]=textures;
                byte[] bytes=JsonSupport.SerializeCanonical(region);
                string hash=Convert.ToHexStringLower(SHA256.HashData(bytes));string relative=$"objects/sha256/{hash[..2]}/{hash}.json";
                Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(root,relative))!);
                await File.WriteAllBytesAsync(Path.Combine(root,relative),bytes);
                asset["objectPath"]=relative;asset["sha256"]=hash;asset["size"]=bytes.Length;
                await output.WriteLineAsync($"{region["regionId"]}: {liquids.Count} surfaces, {liquids.Sum(x=>x!["cells"]!.AsArray().Count)} cells");
            }
            if(!assets.Any(a=>a["metadata"]?["role"]?.GetValue<string>()=="region")) continue;
            string backup=manifestPath+".before-liquids"; if(!File.Exists(backup)) File.Copy(manifestPath,backup);
            var typed=JsonSupport.DeserializeStrict<PackManifest>(System.Text.Encoding.UTF8.GetBytes(manifest.ToJsonString()));
            typed=typed with {Assets=typed.Assets.OrderBy(a=>a.Id,StringComparer.Ordinal).ToArray()};
            typed=typed with {ContentId=ContentHash.AsContentId(ContentHash.Sha256Hex(JsonSupport.SerializeCanonical(typed.ToPayload())))};
            await File.WriteAllBytesAsync(manifestPath+".tmp",JsonSupport.SerializeCanonical(typed));File.Move(manifestPath+".tmp",manifestPath,true);
            var referenced=typed.Assets.Select(a=>Path.GetFullPath(Path.Combine(root,a.ObjectPath))).ToHashSet(StringComparer.OrdinalIgnoreCase);
            // Preserve replaced region objects outside the content store so strict verification remains useful.
            foreach(string old in Directory.EnumerateFiles(Path.Combine(root,"objects"),"*.json",SearchOption.AllDirectories).Where(p=>!referenced.Contains(Path.GetFullPath(p))))
            {
                var oldData=JsonNode.Parse(await File.ReadAllTextAsync(old)); if(oldData?["regionId"] is null)continue;
                string backupDir=Path.Combine(root,"liquid-backup");Directory.CreateDirectory(backupDir);
                string target=Path.Combine(backupDir,Path.GetFileName(old)); if(!File.Exists(target))File.Move(old,target);
            }
        }
        return 0;
    }
}
