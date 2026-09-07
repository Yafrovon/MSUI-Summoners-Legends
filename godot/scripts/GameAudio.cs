using Godot;
using System.Text.Json.Nodes;
using ScrollsAndSlots.M0.World;

namespace ScrollsAndSlots.M0;

/// <summary>Persistent, bounded music transport and UI voices using locally compiled client audio.</summary>
public partial class GameAudio : Node
{
    public const string MusicBus = "Music", CombatBus = "Combat", UiBus = "UI";
    private RegionPack _pack = null!;
    private JsonObject? _data;
    private readonly AudioStreamPlayer[] _music = [new(), new()];
    private readonly AudioStreamPlayer[] _ui = [new(), new(), new(), new()];
    private readonly Dictionary<string, AudioStream> _uiCache = new();
    private readonly Dictionary<string, float> _levels = new() { ["Master"] = 1, [MusicBus] = .65f, [CombatBus] = 1, [UiBus] = .8f };
    private string _preferences = "", _context = "", _lastTrack = "";
    private int _active, _uiIndex;
    private uint _kit;
    private float _fade = 1, _incomingGain = 1, _outgoingGain = 1;
    private bool _login;
    private string? _pendingCue;
    public string CurrentTrack { get; private set; } = "";
    public int CueCount { get; private set; }
    public bool MusicPlaying => _music[_active].Playing;
    public double MusicPosition => _music[_active].GetPlaybackPosition();

    public void Initialize(RegionPack pack, string profilePath)
    {
        _pack = pack; _preferences = profilePath + ".audio.cfg";
        foreach (string bus in new[] { MusicBus, CombatBus, UiBus })
            if (AudioServer.GetBusIndex(bus) < 0) { AudioServer.AddBus(); int i = AudioServer.BusCount - 1; AudioServer.SetBusName(i, bus); AudioServer.SetBusSend(i, "Master"); }
        var config = new ConfigFile();
        if (config.Load(_preferences) == Error.Ok)
            foreach (string bus in _levels.Keys.ToArray()) _levels[bus] = Clamp((float)config.GetValue("volume", bus, _levels[bus]).AsDouble());
        foreach (var level in _levels) ApplyLevel(level.Key, level.Value);
        foreach (var voice in _music) { voice.Bus = MusicBus; AddChild(voice); }
        foreach (var voice in _ui) { voice.Bus = UiBus; AddChild(voice); }
        if (pack.Has("data/vanilla/audio")) _data = pack.ReadJson("data/vanilla/audio");
        else GD.PushWarning("Game music/UI cues need a rebuilt vanilla-ui pack.");
    }


    public object Diagnostics() => new { CurrentTrack, MusicPlaying, MusicPosition, CueCount,
        musicVoices = _music.Count(x => x.Playing), uiVoices = _ui.Count(x => x.Playing), levels = _levels,
        peakDb = AudioServer.GetBusPeakVolumeLeftDb(AudioServer.GetBusIndex(MusicBus), 0) };
    public void AuditDecoding(string output)
    {
        var results = new List<object>();
        foreach (var asset in _pack.Manifest.Assets.Where(x => x.MediaType.StartsWith("audio/")))
        {
            using var stream = Load(asset.Id);
            double seconds = stream?.GetLength() ?? 0;
            if (seconds <= 0 || !double.IsFinite(seconds)) throw new InvalidDataException("Audio decode failed: " + asset.Id);
            results.Add(new { asset.Id, seconds });
        }
        File.WriteAllText(output, System.Text.Json.JsonSerializer.Serialize(new { passed = true, decoded = results.Count, results }));
    }

    private static float Clamp(float value) => float.IsFinite(value) ? Math.Clamp(value, 0, 1) : 1;
    public float Level(string bus) => _levels[bus];
    public void SetLevel(string bus, float value)
    {
        _levels[bus] = Clamp(value); ApplyLevel(bus, _levels[bus]);
        var config = new ConfigFile();
        foreach (var level in _levels) config.SetValue("volume", level.Key, level.Value);
        if (config.Save(_preferences) != Error.Ok) GD.PushWarning("Could not save audio preferences.");
    }
    private static void ApplyLevel(string bus, float value)
    {
        int index = AudioServer.GetBusIndex(bus);
        AudioServer.SetBusMute(index, value <= 0);
        AudioServer.SetBusVolumeDb(index, Mathf.LinearToDb(Math.Max(.0001f, value)));
    }

    public void SetContext(bool login, string areaName, bool day)
    {
        uint kit = 0;
        if (!login && _data is not null)
        {
            string area = areaName == "Elwynn: Northshire" ? "northshire valley" : areaName.ToLowerInvariant();
            uint set = _data["areas"]?[area]?.GetValue<uint>() ?? 0;
            kit = _data["music"]?[set.ToString()]?[day ? "day" : "night"]?.GetValue<uint>() ?? 0;
            if (kit == 0) kit = _data["music"]?[set.ToString()]?[day ? "night" : "day"]?.GetValue<uint>() ?? 0;
        }
        string context = login ? "login" : kit.ToString();
        if (_context == context) return;
        _context = context; _login = login; _kit = kit;
        StartTrack();
    }

    private (string Asset, float Volume) Pick(uint kit, string? avoid = null)
    {
        if (_data?["kits"]?[kit.ToString()] is not JsonObject entry) return ("", 1);
        var all = entry["variants"]!.AsArray().Select(x => x!.AsObject()).ToArray();
        var choices = all.Length > 1 ? all.Where(x => x["asset"]!.GetValue<string>() != avoid).ToArray() : all;
        double total = choices.Sum(x => (double)x["weight"]!.GetValue<uint>()), roll = GD.Randf() * total;
        var selected = choices[^1];
        foreach (var candidate in choices) { roll -= candidate["weight"]!.GetValue<uint>(); if (roll <= 0) { selected = candidate; break; } }
        return (selected["asset"]!.GetValue<string>(), entry["volume"]!.GetValue<float>());
    }
    private AudioStream? Load(string asset)
    {
        if (!_pack.Has(asset)) return null;
        byte[] bytes = _pack.ReadBytes(asset);
        return _pack.Find(asset)!.MediaType switch {
            "audio/mpeg" => new AudioStreamMP3 { Data = bytes },
            "audio/wav" => AudioStreamWav.LoadFromBuffer(bytes),
            "audio/ogg" => AudioStreamOggVorbis.LoadFromBuffer(bytes), _ => null };
    }
    private void StartTrack()
    {
        _music[1 - _active].Stop(); _music[1 - _active].Stream = null;
        _outgoingGain = _incomingGain * _fade;
        _active = 1 - _active; _fade = 0;
        var selected = _login ? (Asset: "audio/vanilla/ui/login", Volume: 1f) : Pick(_kit, _lastTrack);
        CurrentTrack = selected.Asset; _incomingGain = selected.Volume;
        if (selected.Asset.Length == 0 || _levels[MusicBus] <= 0 || _levels["Master"] <= 0) return;
        try
        {
            _music[_active].Stream = Load(selected.Asset);
            _music[_active].VolumeDb = -80;
            if (_music[_active].Stream is not null) { _music[_active].Play(); _lastTrack = selected.Asset; GD.Print("[audio] music " + selected.Asset); }
            else { CurrentTrack = ""; GD.PushWarning("Could not decode music " + selected.Asset); }
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException) { CurrentTrack = ""; GD.PushWarning("Music: " + ex.Message); }
    }

    // Flush once per frame: a semantic shop/menu cue replaces the generic click from that same action.
    public void Cue(string cue) { if (_pendingCue is null || cue != "click") _pendingCue = cue; }
    public override void _Process(double delta)
    {
        if (_pendingCue is { } cue)
        {
            _pendingCue = null;
            uint kit = _data?["cues"]?[cue]?.GetValue<uint>() ?? 0;
            var selected = Pick(kit);
            if (selected.Asset.Length > 0 && _levels[UiBus] > 0 && _levels["Master"] > 0)
            {
                try
                {
                    if (!_uiCache.TryGetValue(selected.Asset, out var stream) && Load(selected.Asset) is { } loaded) _uiCache[selected.Asset] = stream = loaded;
                    if (stream is not null) { var voice = _ui[_uiIndex++ % _ui.Length]; voice.Stream = stream; voice.VolumeDb = -10 + Mathf.LinearToDb(Math.Max(.0001f, selected.Volume)); voice.Play(); CueCount++; GD.Print("[audio] cue " + cue); }
                }
                catch (Exception ex) when (ex is IOException or InvalidDataException) { GD.PushWarning("UI sound: " + ex.Message); }
            }
        }
        _fade = Math.Min(1, _fade + (float)delta / 2);
        _music[_active].VolumeDb = -15 + Mathf.LinearToDb(Math.Max(.0001f, _incomingGain * _fade));
        _music[1 - _active].VolumeDb = -15 + Mathf.LinearToDb(Math.Max(.0001f, _outgoingGain * (1 - _fade)));
        if (_fade >= 1) { _music[1 - _active].Stop(); _music[1 - _active].Stream = null; }
        if (_levels[MusicBus] <= 0 || _levels["Master"] <= 0)
        {
            foreach (var voice in _music) { voice.Stop(); voice.Stream = null; }
        }
        else if (!_music[_active].Playing && CurrentTrack.Length > 0) StartTrack();
    }
}
