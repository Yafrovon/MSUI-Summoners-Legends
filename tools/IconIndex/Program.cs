using System.Text;
using System.Security.Cryptography;
using ScrollsAndSlots.WowFormats;
using ScrollsAndSlots.WowFormats.Mpq;

// Retain every supplier, including artwork masked by a later patch.
// Cross-probe the union of client listfiles and SpellIcon.dbc in all MPQs.
if(args.Length==0)throw new ArgumentException("Supply Vanilla=path and any optional additional Name=path clients.");
var clients=new Dictionary<string,string>();
foreach(var option in args){
    var kv=option.Split('=',2);
    if(kv.Length!=2 || !System.Text.RegularExpressions.Regex.IsMatch(kv[0],"^[A-Za-z0-9_]+$"))
        throw new ArgumentException("Expected Name=path.");
    clients[kv[0]]=kv[1];
}
const string dest="_work/icon-source";
Directory.CreateDirectory(dest+"/art");
using var log=new StreamWriter(dest+"/index.tsv");
using var failures=new StreamWriter(dest+"/issues.tsv");
var mounts=new List<(string Client,MpqArchive File)>();
var files=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
var seen=new HashSet<string>();
const string root=@"Interface\Icons\";
void Candidate(string path){
    path=path.Trim().Replace('/','\\');
    if((path.StartsWith(root,StringComparison.OrdinalIgnoreCase)||path.Contains(@"\Icons\",StringComparison.OrdinalIgnoreCase)
        ||path.StartsWith(@"Spells\Icon\",StringComparison.OrdinalIgnoreCase)||path.StartsWith(@"Interface\Spellbook\UI-Glyph-Rune",StringComparison.OrdinalIgnoreCase))
        &&Path.GetExtension(path).ToLowerInvariant() is ".blp" or ".tga")
        files.Add(path);
}
foreach(var (key,dir) in clients){
    if(!Directory.Exists(dir)){failures.WriteLine(key+"\tmissing client");continue;}
    var folders=Directory.GetDirectories(dir).Where(x=>Path.GetFileName(x).Length==4).Prepend(dir);
    foreach(string path in MpqMount.OrderArchives(folders.SelectMany(d=>Directory.GetFiles(d,"*.MPQ")))){
        var archive=MpqArchive.Open(path);
        if(archive==null){failures.WriteLine(key+"\t"+path);continue;}
        mounts.Add((key,archive));
        if(archive.ReadFile("(listfile)") is byte[] list)
            foreach(var s in Encoding.UTF8.GetString(list).Split('\n'))Candidate(s);
        foreach(var table in new[]{"SpellIcon","Spell","ItemDisplayInfo"}){
            var dst=$"{dest}/{key}-{table}.dbc";
            if(!seen.Add(dst))continue;
            if(archive.ReadFile(@"DBFilesClient\"+table+".dbc") is not byte[] data){seen.Remove(dst);continue;}
            File.WriteAllBytes(dst,data);
            if(table=="Spell")continue;
            int n=BitConverter.ToInt32(data,4),stride=BitConverter.ToInt32(data,12);
            for(int i=0;i<n;i++){
                int p=20+n*stride+BitConverter.ToInt32(data,20+(table=="SpellIcon"?4:20)+i*stride);
                if(p<data.Length){
                    var s=Encoding.UTF8.GetString(data,p,Array.IndexOf(data,(byte)0,p)-p);
                    if(s.Length==0)continue;
                    if(table=="ItemDisplayInfo"&&!s.Contains('\\'))s=root+s;
                    if(!Path.HasExtension(s))s+=".blp";
                    Candidate(s);
                }
            }
        }
    }
    Console.WriteLine($"{key} | {files.Count} names cumulative");
}
var hashes=new Dictionary<string,string>();
foreach(var (key,archive) in mounts){
    using(archive){
        string provider=Path.GetFileName(archive.ArchivePath);
        foreach(string name in files.Order(StringComparer.OrdinalIgnoreCase)){
            if(!archive.HasFile(name))continue;
            try{
                var bytes=archive.ReadFile(name);
                if(bytes is not {Length:>0})continue;
                var hash=Convert.ToHexString(SHA256.HashData(bytes));
                if(!hashes.TryGetValue(hash,out var local)){
                    bool tga=name.EndsWith(".tga",StringComparison.OrdinalIgnoreCase);
                    local=hash[..24]+(tga?".tga":".png");
                    var file=Path.Combine(dest,"art",local);
                    if(!File.Exists(file))File.WriteAllBytes(file,tga?bytes:BlpDecoder.DecodePng(bytes));
                    hashes.Add(hash,local);
                }
                log.WriteLine($"{key}\t{provider}\t{name}\t{local}");
            }catch(Exception ex){failures.WriteLine($"{key}\t{provider}\t{name}\t{ex.Message}");}
        }
    }
}
Console.WriteLine($"{mounts.Count} archives | {hashes.Count} distinct source files");
