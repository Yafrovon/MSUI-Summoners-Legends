using System.Text.Json.Nodes;
using Arpg.Formats;
using Arpg.PackBuilder.Packaging;
namespace Arpg.PackBuilder.Vanilla;
internal sealed class VanillaSourceIconCompiler
{
    public async Task<PackBuildResult> BuildAsync(string client,string recipes,string output,bool force,CancellationToken token)
    {
        PathSafety.EnsureNoOverlap(client,"Client",output,"Icons");
        string stage=Path.GetFullPath(output)+".icon-source";PathSafety.EnsureNoOverlap(client,"Client",stage,"Icon staging");PathSafety.EnsureNoReparsePoints(stage,"Icon staging");Directory.CreateDirectory(stage);
        using var mount=new MpqMount(client);var assets=new List<RecipeAsset>();
        foreach(var icon in JsonNode.Parse(File.ReadAllText(Path.Combine(recipes,"spell-icons.json")))!["icons"]!.AsArray())
        {
            int id=icon!["spellId"]!.GetValue<int>();string path=icon["sourcePath"]!.GetValue<string>();if(!path.EndsWith(".blp",StringComparison.OrdinalIgnoreCase))path+=".blp";
            byte[] png=TextureDecoding.TryDecodePng(mount.ReadFile(path)??throw new InvalidDataException(path))??throw new InvalidDataException(path);
            File.WriteAllBytes(Path.Combine(stage,id+".png"),png);assets.Add(new RecipeAsset{Id="textures/spells/source-"+id,Kind="texture",Source=id+".png",MediaType=MediaTypes.Png,Metadata=new JsonObject{["sourceSpellId"]=id,["sourcePath"]=path}});
        }
        return await new PackCompiler().BuildAsync(new PackRecipe{SchemaVersion=1,PackVersion="arpg-source-icons-v1",Source=new PackSource{Client="wow",Era="vanilla",Build="1.12.1"},Assets=assets},stage,output,force,token);
    }
}
