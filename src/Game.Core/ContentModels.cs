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
    public IReadOnlyList<int> MainMaximumByStars { get; init; } = [];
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
            if (values.MainMaximumByStars.Count != 0) ValidateSix(values.MainMaximumByStars, stat, nameof(values.MainMaximumByStars));
            for (int i = 0; i < 6; i++)
            {
                if (values.InitialMinByStars[i] <= 0 ||
                    values.InitialMaxByStars[i] < values.InitialMinByStars[i])
                {
                    throw new InvalidDataException($"Invalid {stat} roll range for {i + 1} stars.");
                }
                if (values.MainMaximumByStars.Count > 0 && values.MainMaximumByStars[i] < values.MainBaseByStars[i]) throw new InvalidDataException("Main ceiling is below its starting value.");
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

    public double SubstatMean(StatKind stat, int stars) => (AtStars(_stats[stat].InitialMinByStars, stars) + AtStars(_stats[stat].InitialMaxByStars, stars)) / 2d;

    public int MainValue(StatKind stat, int stars, int upgrade)
    {
        if (upgrade < 0 || upgrade > MaximumUpgradeLevel) throw new ArgumentOutOfRangeException(nameof(upgrade));
        var maximum = _stats[stat].MainMaximumByStars;
        return maximum.Count == 0 ? MainBase(stat, stars) + MainUpgrade(stat, stars) * upgrade
            : checked((int)Math.Round(MainBase(stat, stars) + (AtStars(maximum, stars) - MainBase(stat, stars)) * upgrade / (double)MaximumUpgradeLevel));
    }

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
    /// <summary>Maximum authored formation size; used as the fallback count when explicit waves are absent.</summary>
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
    public IReadOnlyList<StageTemplate> StageTemplates { get; init; } = [];
    public IReadOnlyList<string> Prerequisites { get; init; } = [];
    public int ProgressionTier { get; init; } = 1;
    public bool IsHome { get; init; }
    public int BaseEnemyPower { get; init; }
    public Element EnemyElement { get; init; }
    public string? RegularLootPoolId { get; init; }
    public string? BossLootPoolId { get; init; }
    public string? BossId { get; init; }
    public string? BossDisplayName { get; init; }
    public int? BossCreatureTemplateId { get; init; }
    public string? BossSource { get; init; }
    public string? BossFamilyId { get; init; }
    public WorldSceneReference? Hub { get; init; }
    public WorldSceneReference? Backdrop { get; init; }
    public IReadOnlyList<EncounterUnitTemplate> StageEnemies { get; init; } = [];
    public VisualReference? BossVisual { get; init; }
    public IReadOnlyList<ZoneStageSeed> Stages { get; init; } = [];
}

/// <summary>An arena picked out of the region survey, so a stage is fought in an authored spot.</summary>
public sealed record StageArenaReference
{
    public int ArenaIndex { get; init; }
    public double WorldX { get; init; }
    public double WorldY { get; init; }
    public double WorldZ { get; init; }
    public double ViewYawDegrees { get; init; }
    public required string Source { get; init; }
}

public sealed record StageWaveSeed
{
    public int Number { get; init; }
    public IReadOnlyList<string> Enemies { get; init; } = [];
}

public sealed record ZoneStageSeed
{
    public int Number { get; init; }
    public IReadOnlyList<string> Roster { get; init; } = [];
    public IReadOnlyList<StageWaveSeed> Waves { get; init; } = [];
    public StageArenaReference? Arena { get; init; }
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

    /// <summary>Client spawn level and rank, verbatim from the creature export. See <see cref="PowerScale"/>.</summary>
    public int? LevelMin { get; init; }
    public int? LevelMax { get; init; }
    public int? Rank { get; init; }
    public string? Source { get; init; }
    public VisualReference? Visual { get; init; }
    public string? FamilyId { get; init; }

    /// <summary>
    /// What the authored roster is worth against the stage's own power. A level-11 rare leads harder
    /// than a level-1 vermin, so the roster the author picked moves the fight instead of only the model.
    /// </summary>
    public double PowerScale => LevelMin is null || LevelMax is null
        ? 1.0
        : (0.85 + 0.03 * ((LevelMin.Value + LevelMax.Value) / 2.0)) * (Rank is > 0 ? 1.25 : 1.0);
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
    public bool Awakened { get; init; }
    [JsonIgnore]
    public int Level { get; init; } = 1;
    [JsonIgnore]
    public IReadOnlyList<string> GearVisualIds { get; init; } = [];
    public required string Id { get; init; }
    public required string DisplayName { get; init; }
    public Element Element { get; init; }
    public CombatStats Stats { get; init; } = new();
    public VisualReference? Visual { get; init; }
    [System.Text.Json.Serialization.JsonIgnore]
    public SkillKit? SkillKit { get; init; }
    [JsonIgnore]
    public IReadOnlyList<EffectBehavior> ImmuneEffects { get; init; } = [];
    [JsonIgnore]
    public IReadOnlyDictionary<GearSetBehavior, int> GearEffects { get; init; } = new Dictionary<GearSetBehavior, int>();
    [JsonIgnore]
    public bool IsBoss { get; init; }
    [JsonIgnore]
    public BossContract? Boss { get; init; }
    [JsonIgnore]
    public RaidRules? Raid { get; init; }
    [JsonIgnore]
    public bool RaidFrontline { get; init; }
    [JsonIgnore]
    public DungeonRole DungeonRole { get; init; }
    [JsonIgnore]
    public bool NeutralAffinity { get; init; }
    [JsonIgnore]
    public int PartyIndex { get; init; }
}

public sealed record StarterTeamFile
{
    public int SchemaVersion { get; init; }
    public IReadOnlyList<CombatUnitTemplate> Units { get; init; } = [];
}

public sealed record EffectDefinition
{
    public required string Id { get; init; }
    public required string DisplayName { get; init; }
    public EffectPolarity Polarity { get; init; }
    public EffectBehavior Behavior { get; init; }
    public int DefaultDurationTurns { get; init; }
    public int? Magnitude { get; init; }
    public EffectMagnitudeUnit MagnitudeUnit { get; init; }
    public int MaxStacks { get; init; }
    public bool Cleansable { get; init; }
    public bool Stripable { get; init; }
    public bool BlockedByImmunity { get; init; }
    public required string Icon { get; init; }
    public int SourceSpellId { get; init; }
    public required string Description { get; init; }
}

public sealed record EffectsFile
{
    public int SchemaVersion { get; init; }
    public IReadOnlyList<EffectDefinition> Effects { get; init; } = [];
}

public sealed record SkillTarget
{
    public SkillTargetScope Scope { get; init; }
    public int Count { get; init; } = 1;
}

public sealed record DamageExpression
{
    public int TargetMaxHealthPercent { get; init; }
    public int SpeedOffset { get; init; }
    public int SpeedDivisor { get; init; }
    public DamageStat Stat { get; init; }
    public int MultiplierPercent { get; init; }
    public bool PerHit { get; init; }
    public int FlatBonus { get; init; }
}

public sealed record EffectApplication
{
    [JsonIgnore]
    public int RecoveryBonusPercent { get; init; }
    public bool PerHit { get; init; } = true;
    public required string EffectId { get; init; }
    public int ChancePercent { get; init; }
    public EffectApplyTo ApplyTo { get; init; }
    public int? DurationTurns { get; init; }
    public int? Magnitude { get; init; }
}

public sealed record SkillDefinition
{
    public int? ReferenceSkillId { get; init; }
    public bool RequiresAwakening { get; init; }
    public int? UnawakenedEffectChance { get; init; }
    [JsonIgnore]
    public int DamageBonusPercent { get; init; }
    public bool IsPassive { get; init; }
    public PassiveTrigger PassiveTrigger { get; init; } = PassiveTrigger.TurnStart;
    public required string Id { get; init; }
    public required string DisplayName { get; init; }
    public int SourceSpellId { get; init; }
    public required string Icon { get; init; }
    public int Slot { get; init; }
    public int CooldownTurns { get; init; }
    public SkillDelivery Delivery { get; init; }
    public SkillTarget Target { get; init; } = new();
    public int HitCount { get; init; } = 1;
    public bool FinalHitAllEnemies { get; init; }
    public int FinalHitMultiplierPercent { get; init; } = 100;
    public bool SeekLowestHealth { get; init; }
    public int DrainDamagePercent { get; init; }
    public DamageExpression? Damage { get; init; }
    public IReadOnlyList<EffectApplication> Effects { get; init; } = [];
}

/// <summary>Where a family's models and skills were taken from in the client export.</summary>
public sealed record FamilySource
{
    public FamilySourceKind Kind { get; init; }
    public IReadOnlyList<int> CreatureEntries { get; init; } = [];
    public string? PlayerRace { get; init; }
    public string? PlayerSex { get; init; }
    public string? PlayerClass { get; init; }
    public string? PlayerSpec { get; init; }
    public required string SourceTable { get; init; }
}

/// <summary>
/// The passive team bonus a member grants while it leads the party. Separate from the four actives,
/// absent below three stars, and the reason a family's five members are worth owning individually.
/// </summary>
public sealed record LeaderSkillDefinition
{
    public required string DisplayName { get; init; }
    public int SourceSpellId { get; init; }
    public required string Icon { get; init; }
    public LeaderSkillStat Stat { get; init; }
    public int Percent { get; init; }
    public LeaderSkillCondition Condition { get; init; }
}

public sealed record SkillKit
{
    public required string Id { get; init; }
    public required string DisplayName { get; init; }
    public required FamilySource Source { get; init; }
    public LeaderSkillDefinition? LeaderSkill { get; init; }
    public IReadOnlyList<SkillDefinition> Skills { get; init; } = [];
}

public sealed record SkillsFile
{
    public int SchemaVersion { get; init; }
    public IReadOnlyList<SkillKit> Kits { get; init; } = [];
}

public sealed record RawGrowthStats(int HitPoints, int Attack, int Defense);
public sealed record ReferenceGrowth(RawGrowthStats Base, RawGrowthStats Awakened, double BudgetMultiplier);

public sealed record FamilyMember
{
    /// <summary>Source-mapped six-star max-level anchors; alpha remaps that endpoint to level 60.</summary>
    public ReferenceGrowth? ReferenceGrowth { get; init; }
    public CombatStats? MaxLevelStats { get; init; }
    public CombatStats? AwakenedMaxLevelStats { get; init; }
    public string? ReferenceMonster { get; init; }
    public string? SpecIdentity { get; init; }
    public required string Id { get; init; }
    public required string DisplayName { get; init; }

    /// <summary>The unique proper name the member takes on awakening, replacing "&lt;Element&gt; &lt;Family&gt;".</summary>
    public required string AwakenedName { get; init; }
    /// <summary>Member override; null inherits the legacy family default.</summary>
    public int? NaturalGrade { get; init; }
    public Element Element { get; init; }
    public CombatStats Stats { get; init; } = new();
    public VisualReference? Visual { get; init; }
    public required string SkillKitId { get; init; }
}

public sealed record FamilyDefinition
{
    public string? StartingWeaponId { get; init; }
    public required string Id { get; init; }
    public required string DisplayName { get; init; }
    public int NaturalGrade { get; init; }
    public FamilyArchetype Archetype { get; init; }
    public required FamilySource Source { get; init; }
    public IReadOnlyList<FamilyMember> Members { get; init; } = [];
}

public sealed record FamiliesFile
{
    public int SchemaVersion { get; init; }
    public IReadOnlyList<FamilyDefinition> Families { get; init; } = [];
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
    string? BossSource = null,
    IReadOnlyList<IReadOnlyList<EncounterUnitTemplate>>? Waves = null,
    StageArenaReference? Arena = null);

public sealed record ZoneDefinition(
    string Id,
    string DisplayName,
    bool Enabled,
    IReadOnlyList<StageDefinition> Stages,
    WorldSceneReference? Hub = null,
    IReadOnlyList<string>? Prerequisites = null,
    int ProgressionTier = 1,
    bool IsHome = false);

public sealed class GameContent
{
    internal GameContent(
        GearRuleSet gearRules,
        IReadOnlyDictionary<GameDifficulty, DifficultyDefinition> difficulties,
        IReadOnlyDictionary<string, ItemDefinition> items,
        IReadOnlyDictionary<string, RegularLootPool> regularLootPools,
        IReadOnlyDictionary<string, BossLootPool> bossLootPools,
        IReadOnlyDictionary<string, ZoneDefinition> zones,
        IReadOnlyList<CombatUnitTemplate> starterTeam,
        IReadOnlyDictionary<string, EffectDefinition> effects,
        IReadOnlyDictionary<string, SkillKit> skillKits,
        IReadOnlyDictionary<string, FamilyDefinition> families)
    {
        GearRules = gearRules;
        Difficulties = difficulties;
        Items = items;
        RegularLootPools = regularLootPools;
        BossLootPools = bossLootPools;
        Zones = zones;
        StarterTeam = starterTeam;
        Effects = effects;
        SkillKits = skillKits;
        Families = families;
        MemberDefinitions = families.Values.SelectMany(f => f.Members.Select(m => (m.Id, Family: f, Member: m))).ToDictionary(x => x.Id, x => (x.Family, x.Member), StringComparer.Ordinal);
    }

    public SpellPresentationFile SpellPresentation { get; internal set; } = new() { Revision = "unloaded" };
    public SpellPresentationVariant Presentation(string memberId, string skillId) => SpellPresentation.Variants.Single(x => x.MemberId == memberId && x.SkillId == skillId);
    public SelectionSummonRules SelectionSummoning { get; internal set; } = new() { Revision = "unloaded" };
    public AccountRules AccountRules { get; internal set; } = new() { Revision = "unloaded" };
    public WorldBossRules WorldBoss { get; internal set; } = new() { Revision = "unloaded", FormulaStatus = "unloaded" };
    public string Fingerprint { get; internal set; } = "unloaded";
    public DungeonEncounterFile DungeonEncounters { get; internal set; } = new() { Revision = "unloaded", AdaptationNote = "unloaded" };
    public ActivityRules Activities { get; internal set; } = new() { Revision = "unloaded" };
    public TrainingRules Training { get; internal set; } = new() { Revision = "unloaded", TuningNote = "unloaded" };
    public GearSystemsRules GearSystems { get; internal set; } = new() { Revision = "unloaded", SetReferenceUrl = "https://sw.com2us.com/en/skyarena/game" };
    public GearRuleSet GearRules { get; }
    public GearRuleSet LegacyGearRules { get; internal set; } = null!;
    public IReadOnlyDictionary<GameDifficulty, DifficultyDefinition> Difficulties { get; }
    public IReadOnlyDictionary<string, ItemDefinition> Items { get; }
    public IReadOnlyDictionary<string, RegularLootPool> RegularLootPools { get; }
    public IReadOnlyDictionary<string, BossLootPool> BossLootPools { get; }
    public IReadOnlyDictionary<string, ZoneDefinition> Zones { get; }
    public SummoningRuleSet SummoningRules { get; internal set; } = new() { SchemaVersion = 1, Revision = "unloaded" };
    public AlphaRuleSet AlphaRules { get; internal set; } = new();
    public CombatRuleSet CombatRules { get; internal set; } = new();
    public RaidRules Raids { get; internal set; } = null!;
    public ArenaEncounterRules ArenaEncounters { get; internal set; } = null!;
    public TowerEncounterRules TowerEncounters { get; internal set; } = null!;
    public RefugePresentation Refuge { get; internal set; } = null!;
    public PlayerAppearanceRules PlayerAppearance { get; internal set; } = null!;
    public IReadOnlyDictionary<string, DungeonBenchmark> DungeonBenchmarks { get; internal set; } = new Dictionary<string, DungeonBenchmark>();
    public IReadOnlyList<CombatUnitTemplate> StarterTeam { get; }
    public IReadOnlyDictionary<string, EffectDefinition> Effects { get; }
    public IReadOnlyDictionary<string, SkillKit> SkillKits { get; }
    public IReadOnlyDictionary<string, FamilyDefinition> Families { get; }
    internal IReadOnlyDictionary<string, (FamilyDefinition Family, FamilyMember Member)> MemberDefinitions { get; }

    public ZoneDefinition Zone(string id) => Zones.TryGetValue(id, out ZoneDefinition? zone)
        ? zone
        : throw new KeyNotFoundException($"Unknown zone '{id}'.");

    public EffectDefinition Effect(string id) => Effects.TryGetValue(id, out EffectDefinition? value)
        ? value
        : throw new KeyNotFoundException($"Unknown effect '{id}'.");

    public SkillKit Kit(string id) => SkillKits.TryGetValue(id, out SkillKit? value)
        ? value
        : throw new KeyNotFoundException($"Unknown skill kit '{id}'.");

    public FamilyDefinition Family(string id) => Families.TryGetValue(id, out FamilyDefinition? value)
        ? value
        : throw new KeyNotFoundException($"Unknown family '{id}'.");

    public DifficultyDefinition Difficulty(GameDifficulty difficulty) =>
        Difficulties.TryGetValue(difficulty, out DifficultyDefinition? value)
            ? value
            : throw new KeyNotFoundException($"Unknown difficulty '{difficulty}'.");
}
