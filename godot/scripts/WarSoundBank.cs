using Godot;
using System.Text.Json;
using War;

namespace ScrollsAndSlots;

// Local media is optional. The two flat PCM archives stay on disk, including
// on Android. Read only the short spans needed by the visible fight.
sealed class WarSoundBank : IDisposable
{
    readonly Dictionary<string,int[]> spans;
    readonly FileStream[] files;
    readonly Dictionary<string,AudioStreamWav> cache=[];
    readonly Queue<string> arrivals=[];
    readonly AudioStreamPlayer[] voices;
    int cursor;
    const int Limit=48;

    public WarSoundBank(WarGame owner,Media media)
    {
        spans=JsonSerializer.Deserialize<Dictionary<string,int[]>>(File.ReadAllText(media.FileName("effects.json")))
            ??throw new InvalidDataException("Missing audio ranges");
        string[] paths=[media.FileName("effects.wav"),media.FileName("effects-stereo.wav")];
        long[] lengths=paths.Select(path=>new FileInfo(path).Length).ToArray();
        foreach(var (key,span) in spans){
            if(span is not [>=44,>0 and <=2000000,0 or 1]||span[0]+(long)span[1]>lengths[span[2]]
                ||span[1]%(span[2]==1?4:2)!=0)
                throw new InvalidDataException("Invalid audio range "+key);
        }
        files=[File.OpenRead(paths[0])];
        try{files=[files[0],File.OpenRead(paths[1])];}
        catch{files[0].Dispose();throw;}
        voices=Enumerable.Range(0,10).Select(_=>new AudioStreamPlayer()).ToArray();
        foreach(var player in voices)owner.AddChild(player);
    }

    public bool Has(string id)=>spans.ContainsKey(id);
    public int Count=>spans.Count;
    public IEnumerable<string> Keys=>spans.Keys;
    public AudioStreamWav Read(string id)
    {
        if(cache.TryGetValue(id,out var current))return current;
        var s=spans[id];
        var file=files[s[2]];
        file.Position=s[0];
        byte[] bytes=new byte[s[1]];
        file.ReadExactly(bytes);
        var result=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,
            MixRate=s[2]==1?48000:24000,Stereo=s[2]==1,Data=bytes};
        cache.Add(id,result);
        arrivals.Enqueue(id);
        // The stream held by a voice must stay alive until playback ends.
        while(cache.Count>Limit){
            var old=arrivals.Dequeue();
            if(voices.Any(v=>v.Stream==cache[old])){arrivals.Enqueue(old);continue;}
            cache[old].Dispose();
            cache.Remove(old);
        }
        return result;
    }

    public void Play(string id,float db,float lead)
    {
        var clip=Read(id);
        var player=voices[cursor++%voices.Length];
        player.Stream=clip;
        player.VolumeDb=db;
        // Each speed has a separately edited rise. Correct the last fraction
        // for boss staging or camera time, never pitch up an impact.
        player.PitchScale=lead>0?Math.Clamp((float)clip.GetLength()/lead,.77f,1.20f):1f;
        player.Play();
    }

    public void Stop()
    {
        foreach(var v in voices)if(GodotObject.IsInstanceValid(v)){v.Stop();v.Stream=null;}
    }

    public void Dispose()
    {
        Stop();
        foreach(var item in cache.Values)item.Dispose();
        foreach(var file in files)file.Dispose();
    }
}

public partial class WarGame
{
    WarSoundBank? bank;
    bool quietOutput;
    void OpenBank()
    {
        quietOutput=AudioServer.GetDriverName()=="Dummy"&&string.IsNullOrEmpty(Engine.GetWriteMoviePath());
        if(!File.Exists(media.FileName("effects.json")))return;
        try{
            bank=new WarSoundBank(this,media);
            if(tour!="")GD.Print($"AUDIO BANK {bank.Count}");
        }catch(Exception ex) when(ex is IOException or InvalidDataException or JsonException or UnauthorizedAccessException){
            GD.PushWarning("Local sound pack unavailable. "+ex.Message);
        }
    }
    void CloseBank(){bank?.Dispose();bank=null;}

    bool Sample(string key,float db=0,float lead=0)
    {
        if(bank==null||!bank.Has(key))return false;
        if(!quietOutput&&p.Sound&&!suspended&&page!="low")bank.Play(key,db,lead);
        if(tour=="sound"||tour=="sculpt"||tour=="showcase"||tour=="vineyard")
            GD.Print($"AUDIO {frames} {key}");
        return true;
    }
    bool EventSound(string id,float db=-4)=>Sample("event:"+id,db);
    bool CastSound(Fighter caster,ActionLog move,int speed,bool impact,bool wide=false,float lead=0,float gain=0)
    {
        if(bank==null||Pilot&&!useRecordings)return false;
        if(move.Name is "Poison" or "Controlled")
            return !impact||EventSound(move.Name=="Poison"?"poison":"held");
        var key=Valley.CastKey(caster,move.Skill);
        if(impact)return ImpactSound(key,speed,gain);
        var part=wide&&bank.Has(key+":wide1")?"wide":"rise";
        return Sample($"{key}:{part}{speed}",gain,bank.Has(key+":hit1")?0:lead);
    }
    bool ImpactSound(string key,int speed,float gain)
    {
        // Keep the original unsuffixed 1x hit usable in older clients.
        string timed=$"{key}:hit{speed}";
        return Sample(bank?.Has(timed)==true?timed:key+":hit",gain);
    }

    void QuietEffects()
    {
        bank?.Stop();
        foreach(var voice in voices)voice.Stop();
        foreach(var voice in sounds)voice.Stop();
        click.Stop();
        breeze?.Stop();
    }

    void SoundTour()
    {
        if(frames!=1)return;
        if(bank==null)throw new InvalidDataException("Missing sound bank");
        bool stereoBattle=bank.Has("event:triumph");
        if(stereoBattle)
            foreach(string id in new[]{"finish1","finish2","finish3","victory","encore","defeat",
                                       "star1","star2","star3","spoils","prize"})
                if(!bank.Has("event:"+id))throw new InvalidDataException("Missing battle cue "+id);
        var seen=new HashSet<string>();
        int members=0,mismatches=0;
        void Check(Fighter f,int slot){
            string key=Valley.CastKey(f,slot);
            if(stereoBattle){
                var action=new ActionLog(f.Id,slot,"Check",[]);
                foreach(bool wide in slot>=2?new[]{false,true}:new[]{false}){
                    var timing=Valley.Timing(f,action,wide);
                    string part=wide?"wide":"rise";
                    for(int speed=1;speed<=3;speed++){
                        string rise=$"{key}:{part}{speed}";
                        // Five pilot edits let the anticipation ring across contact.
                        float expected=(timing.Contact+(bank.Has(key+":hit1")?.64f:0))/speed;
                        if(!bank.Has(rise)||Math.Abs(bank.Read(rise).GetLength()-expected)>.001){
                            if(mismatches++<36)GD.Print($"Contact mismatch {rise} expected {expected}");
                        }
                    }
                }
            }
            if(!seen.Add(key))return;
            foreach(int speed in new[]{1,2,3}){
                if(!bank.Has(key+":rise"+speed)||!(bank.Has(key+":hit"+speed)||((!stereoBattle||speed==1)&&bank.Has(key+":hit"))))
                    throw new InvalidDataException("Missing sound for "+key);
            }
        }
        for(int kind=0;kind<Book.Families.Length;kind++)
        foreach(var school in Enum.GetValues<School>()){
            var f=new Fighter{Id=1,Kind=kind,School=school};
            for(int slot=0;slot<f.Slots;slot++){
                if(slot==3&&!Valley.SculptedKeys.Contains($"kind:{kind}:3"))continue;
                Check(f,slot);
                members++;
            }
        }
        foreach(int model in new[]{2353,3222,11121,12110}){
            var f=new Fighter{Id=-1,Model=model,Boss=model is 2353 or 11121,MidBoss=model is 3222 or 12110};
            for(int slot=0;slot<3;slot++)Check(f,slot);
        }
        if(mismatches!=0)throw new InvalidDataException($"{mismatches} contact mismatches");
        foreach(string key in bank.Keys)
            if(bank.Read(key).GetLength()<=0)throw new InvalidDataException("Empty "+key);
        if(seen.Count!=712||members!=1520)throw new InvalidDataException($"Coverage {seen.Count}/{members}");
        GD.Print($"SOUND PASS casts={seen.Count} slots={members} files={bank.Count}");
        CloseGame();
    }
}
