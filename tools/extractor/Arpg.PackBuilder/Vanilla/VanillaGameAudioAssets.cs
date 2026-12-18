using System.Text.Json;
using System.Text.Json.Nodes;
using Arpg.PackBuilder.Packaging;
using Arpg.Formats;

namespace Arpg.PackBuilder.Vanilla;

/// <summary>Client zone music and FrameXML cues, adapted from MSUIClient's soundscape tables.</summary>
internal static class VanillaGameAudioAssets
{
    public static void Append(MpqMount mount, string directory, List<RecipeAsset> assets, List<string> fingerprints)
    {
        byte[] Read(string source)
        {
            byte[] bytes = mount.ReadFile(source) ?? throw new InvalidDataException("Missing game audio source: " + source);
            fingerprints.Add(source.ToLowerInvariant() + ":" + ContentHash.Sha256Hex(bytes));
            return bytes;
        }
        DbcFile Table(string name) => DbcFile.Parse(Read(@"DBFilesClient\" + name + ".dbc"), name);
        var sounds = Table("SoundEntries"); var music = Table("ZoneMusic"); var areas = Table("AreaTable");
        if (sounds.FieldCount < 29 || music.FieldCount < 8 || areas.FieldCount < 20)
            throw new InvalidDataException("Unexpected vanilla audio table layout.");
        var soundRows = Enumerable.Range(0, sounds.RecordCount).ToDictionary(r => sounds.GetUInt(r, 0));
        var areaRows = Enumerable.Range(0, areas.RecordCount).ToDictionary(r => areas.GetUInt(r, 0));
        var kits = new JsonObject(); var sets = new JsonObject(); var zones = new JsonObject(); var cues = new JsonObject();
        void Kit(uint id)
        {
            if (id == 0 || kits.ContainsKey(id.ToString())) return;
            if (!soundRows.TryGetValue(id, out int row)) { Console.WriteLine("[audio] unavailable client kit " + id); return; }
            var variants = new JsonArray();
            for (int i = 3; i < 13; i++)
            {
                string file = sounds.GetString(row, i); if (file.Length == 0) continue;
                string source = sounds.GetString(row, 23).TrimEnd('\\') + "\\" + file;
                string ext = Path.GetExtension(file).ToLowerInvariant();
                string media = ext switch { ".mp3" => "audio/mpeg", ".wav" => "audio/wav", ".ogg" => "audio/ogg", _ => throw new InvalidDataException("Unsupported audio: " + source) };
                string asset = $"audio/vanilla/game/{id}-{i - 3}", local = $"sound-{id}-{i - 3}{ext}";
                byte[]? bytes = mount.ReadFile(source);
                if (bytes is null) { Console.WriteLine("[audio] unavailable client variant: " + source); continue; }
                fingerprints.Add(source.ToLowerInvariant() + ":" + ContentHash.Sha256Hex(bytes));
                File.WriteAllBytes(Path.Combine(directory, local), bytes);
                assets.Add(new RecipeAsset { Id = asset, Kind = "audio", Source = local, MediaType = media,
                    Metadata = new JsonObject { ["sourcePath"] = source, ["soundKit"] = id } });
                variants.Add(new JsonObject { ["asset"] = asset, ["weight"] = Math.Max(1, sounds.GetUInt(row, i + 10)) });
            }
            if (variants.Count == 0) return;
            float volume = BitConverter.Int32BitsToSingle(sounds.GetInt(row, 24));
            kits[id.ToString()] = new JsonObject { ["volume"] = float.IsFinite(volume) ? Math.Clamp(volume, 0, 1) : 1,
                ["variants"] = variants };
        }
        // Retain all named areas and their parent fallback, so content zone names need no invented music IDs.
        for (int row = 0; row < areas.RecordCount; row++)
        {
            string name = areas.GetString(row, 11); if (string.IsNullOrWhiteSpace(name)) continue;
            uint id = areas.GetUInt(row, 8); int parentRow = row; var visited = new HashSet<int>();
            while (id == 0 && visited.Add(parentRow) && areaRows.TryGetValue(areas.GetUInt(parentRow, 2), out parentRow))
                id = areas.GetUInt(parentRow, 8);
            if (id != 0) zones[name.ToLowerInvariant()] = id;
        }
        for (int row = 0; row < music.RecordCount; row++)
        {
            uint day = music.GetUInt(row, 6), night = music.GetUInt(row, 7);
            Kit(day); Kit(night);
            sets[music.GetUInt(row, 0).ToString()] = new JsonObject { ["day"] = kits.ContainsKey(day.ToString()) ? day : 0, ["night"] = kits.ContainsKey(night.ToString()) ? night : 0 };
        }
        foreach (var (cue, name) in new[] { ("click", "igMainMenuOption"), ("open", "igMainMenuOpen"),
            ("close", "igMainMenuClose"), ("shop-open", "igCharacterInfoOpen"), ("shop-close", "igCharacterInfoClose"),
            ("menu-switch", "igSpellBookSpellIconDrop") })
        {
            int row = Enumerable.Range(0, sounds.RecordCount).FirstOrDefault(r => sounds.GetString(r, 2).Equals(name, StringComparison.OrdinalIgnoreCase), -1);
            if (row < 0) throw new InvalidDataException("Missing UI sound " + name);
            uint id = sounds.GetUInt(row, 0); Kit(id);
            if (!kits.ContainsKey(id.ToString())) throw new InvalidDataException("Required UI sound has no available audio: " + name);
            cues[cue] = id;
        }
        var data = new JsonObject { ["schemaVersion"] = 1, ["kits"] = kits, ["music"] = sets, ["areas"] = zones, ["cues"] = cues };
        File.WriteAllBytes(Path.Combine(directory, "game-audio.json"), JsonSerializer.SerializeToUtf8Bytes(data));
        assets.Add(new RecipeAsset { Id = "data/vanilla/audio", Kind = "data", Source = "game-audio.json", MediaType = MediaTypes.Json });
    }
}
