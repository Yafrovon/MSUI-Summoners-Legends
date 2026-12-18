using System.Text.Json.Serialization;

namespace ScrollsAndSlots.Game.Core;

public sealed record SlotRollTable
{
    public IReadOnlyList<StatKind> AllowedMainStats { get; init; } = [];
    public IReadOnlyList<StatKind> AllowedSubstats { get; init; } = [];
}

public sealed record StatValueTable
{
    public IReadOnlyList<int> InitialMinByStars { get; init; } = [];
    public IReadOnlyList<int> InitialMaxByStars { get; init; } = [];
    public IReadOnlyList<int> MainBaseByStars { get; init; } = [];
    public IReadOnlyList<int> MainUpgradeByStars { get; init; } = [];
}

public sealed record GearRuleSetFile
{
    public int SchemaVersion { get; init; }
    public int MaximumUpgradeLevel { get; init; }
    public int MaximumSubstats { get; init; }
    public IReadOnlyList<int> UpgradeMilestones { get; init; } = [];
    public Dictionary<ItemQuality, int> QualityStartingSubstats { get; init; } = [];
    public Dictionary<GearSlot, SlotRollTable> Slots { get; init; } = [];
    public Dictionary<StatKind, StatValueTable> Stats { get; init; } = [];
}

public sealed class GearRuleSet
{
    private readonly IReadOnlyDictionary<GearSlot, SlotRollTable> _slots;
    private readonly IReadOnlyDictionary<StatKind, StatValueTable> _stats;

    internal GearRuleSet(GearRuleSetFile file)
    {
        if (file.SchemaVersion != 1)
            throw new InvalidDataException($"Unsupported gear rules schema {file.SchemaVersion}.");
        if (file.MaximumUpgradeLevel != 12 || file.MaximumSubstats != 4 ||
            !file.UpgradeMilestones.SequenceEqual([3, 6, 9, 12]))
        {
            throw new InvalidDataException("Gear rules must declare +12, four substats, and +3/+6/+9/+12 milestones.");
        }
        foreach (ItemQuality quality in Enum.GetValues<ItemQuality>())
        {
            if (!file.QualityStartingSubstats.TryGetValue(quality, out int count) ||
                count != quality.StartingSubstatCount())
            {
                throw new InvalidDataException($"Quality '{quality}' has the wrong starting substat count.");
            }
        }
        if (file.QualityStartingSubstats.Count != Enum.GetValues<ItemQuality>().Length)
            throw new InvalidDataException("Starting substats must be declared for exactly five qualities.");

        foreach (GearSlot slot in GearSlots.All)
        {
            if (!file.Slots.TryGetValue(slot, out SlotRollTable? table))
                throw new InvalidDataException($"Gear rules are missing slot '{slot}'.");
            if (table.AllowedMainStats.Count == 0)
                throw new InvalidDataException($"Slot '{slot}' has no allowed main stats.");
            if (table.AllowedMainStats.Distinct().Count() != table.AllowedMainStats.Count)
                throw new InvalidDataException($"Slot '{slot}' repeats an allowed main stat.");
            if (table.AllowedSubstats.Distinct().Count() != table.AllowedSubstats.Count)
                throw new InvalidDataException($"Slot '{slot}' repeats an allowed substat.");
            if (table.AllowedSubstats.Count < 4)
                throw new InvalidDataException($"Slot '{slot}' needs at least four substat candidates.");
        }

        if (file.Slots.Count != GearSlots.All.Count)
            throw new InvalidDataException("Gear rules must define exactly the seventeen supported slots.");

        foreach (StatKind stat in Enum.GetValues<StatKind>())
        {
            if (!file.Stats.TryGetValue(stat, out StatValueTable? values))
                throw new InvalidDataException($"Gear rules are missing value table '{stat}'.");
            ValidateSix(values.InitialMinByStars, stat, nameof(values.InitialMinByStars));
            ValidateSix(values.InitialMaxByStars, stat, nameof(values.InitialMaxByStars));
            ValidateSix(values.MainBaseByStars, stat, nameof(values.MainBaseByStars));
            ValidateSix(values.MainUpgradeByStars, stat, nameof(values.MainUpgradeByStars));
            for (int i = 0; i < 6; i++)
            {
                if (values.InitialMinByStars[i] <= 0 ||
                    values.InitialMaxByStars[i] < values.InitialMinByStars[i])
                {
                    throw new InvalidDataException($"Invalid {stat} roll range for {i + 1} stars.");
                }
                if (values.MainBaseByStars[i] <= 0 || values.MainUpgradeByStars[i] <= 0)
                    throw new InvalidDataException($"Invalid {stat} main-stat values for {i + 1} stars.");
            }
        }

        _slots = new Dictionary<GearSlot, SlotRollTable>(file.Slots);
        _stats = new Dictionary<StatKind, StatValueTable>(file.Stats);
        MaximumUpgradeLevel = file.MaximumUpgradeLevel;
        MaximumSubstats = file.MaximumSubstats;
        UpgradeMilestones = file.UpgradeMilestones.ToArray();
        QualityStartingSubstats = new Dictionary<ItemQuality, int>(file.QualityStartingSubstats);
    }

    public int MaximumUpgradeLevel { get; }
    public int MaximumSubstats { get; }
    public IReadOnlyList<int> UpgradeMilestones { get; }
    public IReadOnlyDictionary<ItemQuality, int> QualityStartingSubstats { get; }

    public int StartingSubstats(ItemQuality quality) => QualityStartingSubstats.TryGetValue(quality, out int count)
        ? count
        : throw new ArgumentOutOfRangeException(nameof(quality), quality, null);

    public SlotRollTable ForSlot(GearSlot slot) => _slots.TryGetValue(slot, out SlotRollTable? value)
        ? value
        : throw new ArgumentOutOfRangeException(nameof(slot), slot, null);

    public int MainBase(StatKind stat, int stars) => AtStars(_stats[stat].MainBaseByStars, stars);

    public int MainUpgrade(StatKind stat, int stars) => AtStars(_stats[stat].MainUpgradeByStars, stars);

    public int RollSubstat(StatKind stat, int stars, DeterministicRng random)
    {
        StatValueTable table = _stats[stat];
        int minimum = AtStars(table.InitialMinByStars, stars);
        int maximum = AtStars(table.InitialMaxByStars, stars);
        return random.NextInt(minimum, checked(maximum + 1));
    }

    private static int AtStars(IReadOnlyList<int> values, int stars)
    {
        if (stars is < 1 or > 6) throw new ArgumentOutOfRangeException(nameof(stars));
        return values[stars - 1];
    }

    private static void ValidateSix(IReadOnlyList<int> values, StatKind stat, string field)
    {
        if (values.Count != 6)
            throw new InvalidDataException($"{stat}.{field} must contain one value for each of 1-6 stars.");
    }
}

public sealed record WeightedQuality
{
    public ItemQuality Quality { get; init; }
    public int Weight { get; init; }
}

public sealed record DropBand
{
    public int MinStars { get; init; }
    public int MaxStars { get; init; }
    public IReadOnlyList<WeightedQuality> Qualities { get; init; } = [];
}

public sealed record DifficultyDefinition
{
    public bool Enabled { get; init; }
    public double EnemyPowerMultiplier { get; init; }
    public DropBand RegularDrops { get; init; } = new();
    public DropBand BossDrops { get; init; } = new();
}

public sealed record DifficultyFile
{
    public int SchemaVersion { get; init; }
    public Dictionary<GameDifficulty, DifficultyDefinition> Difficulties { get; init; } = [];
}

public sealed record StageTemplate
{
    public int Number { get; init; }
    public StageKind Kind { get; init; }
    public GearSlot? TargetSlot { get; init; }
    public int WaveCount { get; init; }
    public int EnemyCountPerWave { get; init; }
    public int PowerOffset { get; init; }
}

public sealed record StageLayoutFile
{
    public int SchemaVersion { get; init; }
    public required string Id { get; init; }
    public IReadOnlyList<StageTemplate> Stages { get; init; } = [];
}

public sealed record ZoneSeed
{
    public required string Id { get; init; }
    public required string DisplayName { get; init; }
    public bool Enabled { get; init; }
    public required string StageLayoutId { get; init; }
    public int BaseEnemyPower { get; init; }
    public Element EnemyElement { get; init; }
    public string? RegularLootPoolId { get; init; }
    public string? BossLootPoolId { get; init; }
    public string? BossId { get; init; }
    public string? BossDisplayName { get; init; }
    public int? BossCreatureTemplateId { get; init; }
    public string? BossSource { get; init; }
    public WorldSceneReference? Hub { get; init; }
    public WorldSceneReference? Backdrop { get; init; }
    public IReadOnlyList<EncounterUnitTemplate> StageEnemies { get; init; } = [];
    public VisualReference? BossVisual { get; init; }
}

public sealed record ZonesFile
{
    public int SchemaVersion { get; init; }
    public IReadOnlyList<ZoneSeed> Zones { get; init; } = [];
}

public sealed record BossLootPool
{
    public required string Id { get; init; }
    public Dictionary<GearSlot, IReadOnlyList<string>> CandidatesBySlot { get; init; } = [];
}

public sealed record RegularLootPool
{
    public required string Id { get; init; }
    public Dictionary<GearSlot, IReadOnlyList<string>> CandidatesBySlot { get; init; } = [];
}

public sealed record ItemsFile
{
    public int SchemaVersion { get; init; }
    public IReadOnlyList<ItemDefinition> Items { get; init; } = [];
    public IReadOnlyList<RegularLootPool> RegularLootPools { get; init; } = [];
    public IReadOnlyList<BossLootPool> BossLootPools { get; init; } = [];
}

/// <summary>
/// Optional, explicit model identity. Null fields are intentional when no verified source id exists;
/// clients must not infer an asset or display id from a unit's display name.
/// </summary>
public sealed record VisualReference
{
    public string? AssetId { get; init; }
    public int? DisplayId { get; init; }
    public string? SourceEra { get; init; }
    public AppearanceReference? Appearance { get; init; }
    public string? DefaultAnimation { get; init; }
}

public sealed record AppearanceReference
{
    public string? Race { get; init; }
    public string? Sex { get; init; }
    public int? SkinId { get; init; }
    public int? FaceId { get; init; }
    public int? HairStyleId { get; init; }
    public int? HairColorId { get; init; }
    public int? FacialHairId { get; init; }
}

/// <summary>Authored world placement copied from a verified map/preset source.</summary>
public sealed record WorldSceneReference
{
    public string? AssetId { get; init; }
    public string? Preset { get; init; }
    public int? MapId { get; init; }
    public string? MapName { get; init; }
    public int? GridX { get; init; }
    public int? GridY { get; init; }
    public double? WorldX { get; init; }
    public double? WorldY { get; init; }
    public double? WorldZ { get; init; }
}

public sealed record EncounterUnitTemplate
{
    public required string Id { get; init; }
    public required string DisplayName { get; init; }
    public Element Element { get; init; }
    public int? CreatureTemplateId { get; init; }
    public string? Source { get; init; }
    public VisualReference? Visual { get; init; }
}

public sealed record CombatStats
{
    public int MaxHealth { get; init; }
    public int Attack { get; init; }
    public int Defense { get; init; }
    public int Speed { get; init; }
    public int CritRate { get; init; }
    public int CritDamage { get; init; } = 150;
    public int Hit { get; init; }
    public int Resistance { get; init; }
}

public sealed record CombatUnitTemplate
{
    public required string Id { get; init; }
    public required string DisplayName { get; init; }
    public Element Element { get; init; }
    public CombatStats Stats { get; init; } = new();
    public VisualReference? Visual { get; init; }
}

public sealed record StarterTeamFile
{
    public int SchemaVersion { get; init; }
    public IReadOnlyList<CombatUnitTemplate> Units { get; init; } = [];
}

public sealed record StageDefinition(
    string ZoneId,
    int Number,
    StageKind Kind,
    GearSlot? TargetSlot,
    int WaveCount,
    int EnemyCountPerWave,
    int EnemyPower,
    Element EnemyElement,
    string? BossLootPoolId,
    string? BossId,
    string? BossDisplayName,
    string? RegularLootPoolId = null,
    IReadOnlyList<EncounterUnitTemplate>? EnemyRoster = null,
    VisualReference? BossVisual = null,
    WorldSceneReference? Backdrop = null,
    int? BossCreatureTemplateId = null,
    string? BossSource = null);

public sealed record ZoneDefinition(
    string Id,
    string DisplayName,
    bool Enabled,
    IReadOnlyList<StageDefinition> Stages,
    WorldSceneReference? Hub = null);

public sealed class GameContent
{
    internal GameContent(
        GearRuleSet gearRules,
        IReadOnlyDictionary<GameDifficulty, DifficultyDefinition> difficulties,
        IReadOnlyDictionary<string, ItemDefinition> items,
        IReadOnlyDictionary<string, RegularLootPool> regularLootPools,
        IReadOnlyDictionary<string, BossLootPool> bossLootPools,
        IReadOnlyDictionary<string, ZoneDefinition> zones,
        IReadOnlyList<CombatUnitTemplate> starterTeam)
    {
        GearRules = gearRules;
        Difficulties = difficulties;
        Items = items;
        RegularLootPools = regularLootPools;
        BossLootPools = bossLootPools;
        Zones = zones;
        StarterTeam = starterTeam;
    }

    public GearRuleSet GearRules { get; }
    public IReadOnlyDictionary<GameDifficulty, DifficultyDefinition> Difficulties { get; }
    public IReadOnlyDictionary<string, ItemDefinition> Items { get; }
    public IReadOnlyDictionary<string, RegularLootPool> RegularLootPools { get; }
    public IReadOnlyDictionary<string, BossLootPool> BossLootPools { get; }
    public IReadOnlyDictionary<string, ZoneDefinition> Zones { get; }
    public IReadOnlyList<CombatUnitTemplate> StarterTeam { get; }

    public ZoneDefinition Zone(string id) => Zones.TryGetValue(id, out ZoneDefinition? zone)
        ? zone
        : throw new KeyNotFoundException($"Unknown zone '{id}'.");

    public DifficultyDefinition Difficulty(GameDifficulty difficulty) =>
        Difficulties.TryGetValue(difficulty, out DifficultyDefinition? value)
            ? value
            : throw new KeyNotFoundException($"Unknown difficulty '{difficulty}'.");
}
