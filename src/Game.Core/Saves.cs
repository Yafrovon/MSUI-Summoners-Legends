using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ScrollsAndSlots.Game.Core;

public sealed record GameSaveV1
{
    public int SchemaVersion { get; init; } = 1;
    public int RuneGearRevision { get; init; } = 2;
    public required string ProfileId { get; init; }
    public ulong NextSeed { get; init; }
    public IReadOnlyList<ItemInstance> Inventory { get; init; } = [];
    public Dictionary<string, Dictionary<GearSlot, string>> EquipmentByUnit { get; init; } =
        new(StringComparer.Ordinal);
    public IReadOnlyList<ClearedStage> ClearedStages { get; init; } = [];
}

/// <summary>Strict v1 JSON persistence. Unknown/future fields are rejected rather than discarded.</summary>
public static class GameSaveService
{
    public const int CurrentSchemaVersion = 1;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = false,
        WriteIndented = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Converters = { new GameDifficultySaveConverter(), new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    public static string Serialize(GameSaveV1 save, GameContent content)
    {
        Validate(save, content);
        GameSaveV1 normalized = Normalize(save);
        return JsonSerializer.Serialize(normalized, JsonOptions) + Environment.NewLine;
    }

    public static GameSaveV1 Deserialize(string json, GameContent content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        try
        {
            using JsonDocument document = JsonDocument.Parse(json);
            if (!document.RootElement.TryGetProperty("schemaVersion", out JsonElement versionElement) ||
                versionElement.ValueKind != JsonValueKind.Number ||
                !versionElement.TryGetInt32(out int version))
            {
                throw new InvalidDataException("A save must declare numeric schemaVersion.");
            }
            if (version != CurrentSchemaVersion)
                throw new InvalidDataException($"Unsupported save schema {version}; expected {CurrentSchemaVersion}.");

            GameSaveV1 save = JsonSerializer.Deserialize<GameSaveV1>(json, JsonOptions)
                ?? throw new InvalidDataException("The save is empty.");
            if (save.Inventory is null) throw new InvalidDataException("Missing inventory.");
            bool legacy = !document.RootElement.TryGetProperty("runeGearRevision", out _) || save.RuneGearRevision == 1;
            if (save.RuneGearRevision is not (1 or 2)) throw new InvalidDataException("Unsupported inscription revision.");
            save = save with { RuneGearRevision = 2, Inventory = save.Inventory.Select(x => legacy
                ? RuneEquipment.ConvertLegacy(GearMigration.OffHandAttack(x, content, true), content)
                : GearMigration.OffHandAttack(x, content)).ToArray() };
            Validate(save, content);
            return Normalize(save);
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException($"The save JSON is invalid: {exception.Message}", exception);
        }
    }

    public static GameSaveV1 LoadFile(string path, GameContent content) =>
        Deserialize(File.ReadAllText(path, Encoding.UTF8), content);

    public static void SaveFile(string path, GameSaveV1 save, GameContent content)
    {
        string fullPath = Path.GetFullPath(path);
        string? directory = Path.GetDirectoryName(fullPath);
        if (string.IsNullOrWhiteSpace(directory))
            throw new ArgumentException("The save path needs a parent directory.", nameof(path));
        Directory.CreateDirectory(directory);

        string temporary = Path.Combine(directory, $".{Path.GetFileName(fullPath)}.{Guid.NewGuid():N}.tmp");
        try
        {
            File.WriteAllText(temporary, Serialize(save, content), new UTF8Encoding(false));
            File.Move(temporary, fullPath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }

    public static void Validate(GameSaveV1 save, GameContent content)
    {
        ArgumentNullException.ThrowIfNull(save);
        ArgumentNullException.ThrowIfNull(content);
        if (save.RuneGearRevision != 2) throw new InvalidDataException("Expected current inscription revision.");
        if (save.SchemaVersion != CurrentSchemaVersion)
            throw new InvalidDataException($"Unsupported save schema {save.SchemaVersion}.");
        if (string.IsNullOrWhiteSpace(save.ProfileId))
            throw new InvalidDataException("A save needs a profile id.");

        var inventory = new Dictionary<string, ItemInstance>(StringComparer.Ordinal);
        foreach (ItemInstance item in save.Inventory)
        {
            if (!inventory.TryAdd(item.Id, item))
                throw new InvalidDataException($"Duplicate inventory item '{item.Id}'.");
            ItemRules.Validate(item, content.GearRules);
            if (!content.Items.TryGetValue(item.DefinitionId, out ItemDefinition? definition))
                throw new InvalidDataException($"Item '{item.Id}' has unknown definition '{item.DefinitionId}'.");
            if (definition.Slot != item.Slot || definition.OccupiesBothHands != item.OccupiesBothHands)
                throw new InvalidDataException($"Item '{item.Id}' disagrees with its definition.");
        }

        foreach ((string unitId, Dictionary<GearSlot, string> equipment) in save.EquipmentByUnit)
        {
            if (string.IsNullOrWhiteSpace(unitId)) throw new InvalidDataException("An equipment owner id is blank.");
            foreach ((GearSlot slot, string itemId) in equipment)
            {
                if (!inventory.TryGetValue(itemId, out ItemInstance? item))
                    throw new InvalidDataException($"Unit '{unitId}' equips missing item '{itemId}'.");
                bool validSlot = item.Slot == slot ||
                    (item.OccupiesBothHands && item.Slot == GearSlot.MainHand && slot == GearSlot.OffHand);
                if (!validSlot)
                    throw new InvalidDataException($"Item '{itemId}' cannot be equipped in '{slot}'.");
            }
        }

        if (save.ClearedStages.Any(x => x.StageNumber is < 1 or > 18))
            throw new InvalidDataException("A cleared stage number must be 1-18.");
        if (save.ClearedStages.Distinct().Count() != save.ClearedStages.Count)
            throw new InvalidDataException("A save repeats a cleared stage.");
        foreach (ClearedStage stage in save.ClearedStages)
        {
            if (!content.Zones.ContainsKey(stage.ZoneId) || !content.Difficulties.ContainsKey(stage.Difficulty))
                throw new InvalidDataException("A cleared stage references unknown content.");
        }
    }

    private static GameSaveV1 Normalize(GameSaveV1 save)
    {
        var equipment = new Dictionary<string, Dictionary<GearSlot, string>>(StringComparer.Ordinal);
        foreach ((string unitId, Dictionary<GearSlot, string> slots) in save.EquipmentByUnit
                     .OrderBy(x => x.Key, StringComparer.Ordinal))
        {
            var sortedSlots = new Dictionary<GearSlot, string>();
            foreach ((GearSlot slot, string itemId) in slots.OrderBy(x => x.Key))
                sortedSlots.Add(slot, itemId);
            equipment.Add(unitId, sortedSlots);
        }

        return save with
        {
            Inventory = save.Inventory.OrderBy(x => x.Id, StringComparer.Ordinal).ToArray(),
            EquipmentByUnit = equipment,
            ClearedStages = save.ClearedStages
                .OrderBy(x => x.ZoneId, StringComparer.Ordinal)
                .ThenBy(x => x.Difficulty)
                .ThenBy(x => x.StageNumber)
                .ToArray(),
        };
    }
}
