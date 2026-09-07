using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ScrollsAndSlots.Game.Core;

/// <summary>Owned-profile v2. Legacy v1 migration requires explicit ownership, never guessed identities.</summary>
public static class ProfileSaveService
{
    public const int CurrentSchemaVersion = 2;
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = false,
        WriteIndented = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Converters = { new GameDifficultySaveConverter(), new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false) },
    };

    public static string Serialize(PlayerProfile profile, GameContent content, ProfileLimits? limits = null)
    {
        PlayerProfileRules.Validate(profile, content, limits);
        return JsonSerializer.Serialize(Normalize(profile), Options) + "\n";
    }

    public static PlayerProfile Deserialize(string json, GameContent content, ProfileLimits? limits = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        try
        {
            using JsonDocument document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind != JsonValueKind.Object ||
                !document.RootElement.TryGetProperty("schemaVersion", out JsonElement version) ||
                version.ValueKind != JsonValueKind.Number || !version.TryGetInt32(out int value) || value != CurrentSchemaVersion)
                throw new InvalidDataException("Expected profile schema 2; legacy saves require explicit ownership migration.");
            RejectDuplicateProperties(document.RootElement);
            PlayerProfile profile = JsonSerializer.Deserialize<PlayerProfile>(json, Options)
                ?? throw new InvalidDataException("The profile is empty.");
            if (profile.Summons is null || profile.Summons.Any(x => x is null) || profile.Inventory is null || profile.Inventory.Any(x => x is null) ||
                profile.EquipmentBySummon is null || profile.EquipmentBySummon.Any(x => x.Value is null) || profile.ClearedStages is null || profile.ClearedStages.Any(x => x is null) ||
                profile.Summons.Select(x => x.Id).Distinct().Count() != profile.Summons.Count || profile.Inventory.Select(x => x.Id).Distinct().Count() != profile.Inventory.Count)
                throw new InvalidDataException("Malformed profile ownership collections.");
            if (!document.RootElement.TryGetProperty("campaignRevision", out _))
                profile = CampaignMigration.FromStarterLayout(profile);
            profile = CampaignMigration.FromEarlyArmorLayout(profile, content);
            if (!document.RootElement.TryGetProperty("runeGearRevision", out _))
                profile = profile with { RuneGearRevision = 1 };
            profile = GearMigration.Upgrade(profile, content);
            profile = RuneEquipment.Migrate(profile, content);
            if (!document.RootElement.TryGetProperty("equipmentRevision", out _)) profile = GearMigration.FromUnrestrictedWeapons(profile, content);
            if (!document.RootElement.TryGetProperty("startingEquipmentRevision", out _) || profile.StartingEquipmentRevision == 0)
                profile = StarterEquipment.Migrate(profile, content);
            PlayerProfileRules.Validate(profile, content, limits);
            return Normalize(profile);
        }
        catch (Exception exception) when (exception is JsonException or ArgumentException or KeyNotFoundException or NullReferenceException)
        {
            throw new InvalidDataException("Invalid profile JSON.", exception);
        }
    }

    public static PlayerProfile MigrateV1(GameSaveV1 legacy, IReadOnlyList<OwnedSummon> summons,
        IReadOnlyList<string> team, GameContent content, ProfileLimits? limits = null)
    {
        if (legacy.RuneGearRevision == 1)
            legacy = legacy with { RuneGearRevision = 2, Inventory = legacy.Inventory.Select(i => RuneEquipment.ConvertLegacy(GearMigration.OffHandAttack(i,content,true),content)).ToArray() };
        GameSaveService.Validate(legacy, content);
        var result = new PlayerProfile
        {
            ProfileId = legacy.ProfileId, NextSeed = legacy.NextSeed,
            Summons = summons, Team = team, Inventory = legacy.Inventory,
            EquipmentBySummon = legacy.EquipmentByUnit.ToDictionary(x => x.Key,
                x => new Dictionary<GearSlot, string>(x.Value), StringComparer.Ordinal),
            ClearedStages = legacy.ClearedStages,
        };
        PlayerProfileRules.Validate(result, content, limits);
        return Normalize(result);
    }

    public static PlayerProfile LoadFile(string path, GameContent content, ProfileLimits? limits = null)
    {
        if (new FileInfo(path).Length > 64L * 1024 * 1024) throw new InvalidDataException("Profile exceeds the 64 MiB read limit.");
        return Deserialize(File.ReadAllText(path, Encoding.UTF8), content, limits);
    }

    /// <summary>Validate before touching disk; retain the preceding file at path + ".bak".</summary>
    public static void SaveFile(string path, PlayerProfile profile, GameContent content, ProfileLimits? limits = null)
    {
        string json = Serialize(profile, content, limits);
        string destination = Path.GetFullPath(path);
        string directory = Path.GetDirectoryName(destination)
            ?? throw new ArgumentException("A profile needs a parent directory.", nameof(path));
        Directory.CreateDirectory(directory);
        string temporary = Path.Combine(directory, $".{Path.GetFileName(destination)}.{Guid.NewGuid():N}.tmp");
        try
        {
            File.WriteAllText(temporary, json, new UTF8Encoding(false));
            if (File.Exists(destination)) File.Replace(temporary, destination, destination + ".bak");
            else File.Move(temporary, destination);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }

    internal static string GameplayFingerprint(PlayerProfile profile) => Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(
        JsonSerializer.SerializeToUtf8Bytes(Normalize(profile with { ActiveEncounter = null, LastEncounter = null }), Options)));

    private static PlayerProfile Normalize(PlayerProfile profile) => profile with
    {
        LastEncounter = profile.LastEncounter is { } outcome ? outcome with { Battle = BattleDiagnostics.Bounded(outcome.Battle) } : null,
        Summons = profile.Summons.OrderBy(x => x.Id, StringComparer.Ordinal).Select(x => x with
        {
            SkillLevels = x.SkillLevels.OrderBy(y => y.Key, StringComparer.Ordinal).ToDictionary(y => y.Key, y => y.Value),
        }).ToArray(),
        Materials = profile.Materials.OrderBy(x => x.Key, StringComparer.Ordinal).ToDictionary(x => x.Key, x => x.Value),
        PityCounters = profile.PityCounters.OrderBy(x => x.Key, StringComparer.Ordinal).ToDictionary(x => x.Key, x => x.Value),
        ActivityProgress = profile.ActivityProgress with
        {
            HighestFloors = profile.ActivityProgress.HighestFloors.OrderBy(x => x.Key, StringComparer.Ordinal).ToDictionary(x => x.Key, x => x.Value),
            CompletedArenaWeeks = profile.ActivityProgress.CompletedArenaWeeks.OrderBy(x => x.Key, StringComparer.Ordinal).ToDictionary(x => x.Key, x => x.Value),
            BestScores = profile.ActivityProgress.BestScores.OrderBy(x => x.Key, StringComparer.Ordinal).ToDictionary(x => x.Key, x => x.Value),
            ClaimedRewards = profile.ActivityProgress.ClaimedRewards.Order(StringComparer.Ordinal).ToArray(),
        },
        Account = profile.Account with
        {
            UpgradeLevels = profile.Account.UpgradeLevels.OrderBy(x => x.Key, StringComparer.Ordinal).ToDictionary(x => x.Key, x => x.Value),
            ClaimedMilestones = profile.Account.ClaimedMilestones.Order(StringComparer.Ordinal).ToArray(),
            Purchases = profile.Account.Purchases.OrderBy(x => x.Key, StringComparer.Ordinal).ToDictionary(x => x.Key, x => x.Value),
        },
        Journey = profile.Journey is { } journey ? journey with {
            ClaimedZones = journey.ClaimedZones.Order(StringComparer.Ordinal).ToArray(),
            ClaimedLevels = journey.ClaimedLevels.Order().ToArray() } : null,
        // Team order is meaningful: the first member is the leader. Never sort it.
        Team = profile.Team.ToArray(),
        TeamPresets = profile.TeamPresets.OrderBy(x => x.Key, StringComparer.Ordinal).ToDictionary(x => x.Key, x => (IReadOnlyList<string>)x.Value.ToArray()),
        Inventory = profile.Inventory.OrderBy(x => x.Id, StringComparer.Ordinal).ToArray(),
        EquipmentBySummon = profile.EquipmentBySummon.OrderBy(x => x.Key, StringComparer.Ordinal)
            .ToDictionary(x => x.Key, x => x.Value.OrderBy(y => y.Key).ToDictionary(y => y.Key, y => y.Value)),
        ClearedStages = profile.ClearedStages.OrderBy(x => x.ZoneId, StringComparer.Ordinal)
            .ThenBy(x => x.Difficulty).ThenBy(x => x.StageNumber).ToArray(),
    };

    private static void RejectDuplicateProperties(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (JsonProperty property in value.EnumerateObject())
            {
                if (!names.Add(property.Name)) throw new InvalidDataException($"Repeated JSON field '{property.Name}'.");
                RejectDuplicateProperties(property.Value);
            }
        }
        else if (value.ValueKind == JsonValueKind.Array)
            foreach (JsonElement child in value.EnumerateArray()) RejectDuplicateProperties(child);
    }
}

/// <summary>Read the historical name only in saves; always emit the product name Heroic.</summary>
public sealed class GameDifficultySaveConverter : JsonConverter<GameDifficulty>
{
    public override GameDifficulty Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String) throw new JsonException("A difficulty must be named.");
        return reader.GetString() switch
        {
            "normal" => GameDifficulty.Normal,
            "hard" => GameDifficulty.Hard,
            "heroic" or "hell" => GameDifficulty.Heroic,
            _ => throw new JsonException("Unknown difficulty."),
        };
    }

    public override void Write(Utf8JsonWriter writer, GameDifficulty value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value switch
        {
            GameDifficulty.Normal => "normal", GameDifficulty.Hard => "hard", GameDifficulty.Heroic => "heroic",
            _ => throw new JsonException("Unknown difficulty."),
        });
}
