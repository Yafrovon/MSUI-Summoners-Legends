namespace ScrollsAndSlots.Game.Core;

public enum Element
{
    Fire,
    Water,
    Earth,
    Light,
    Dark,
}

/// <summary>The exact seventeen paper-doll slots selected by the game design.</summary>
public enum GearSlot
{
    Head,
    Shoulder,
    Chest,
    Wrist,
    Hands,
    Waist,
    Legs,
    Feet,
    Back,
    Tabard,
    Neck,
    Ring1,
    Ring2,
    Trinket1,
    Trinket2,
    MainHand,
    OffHand,
}

public static class GearSlots
{
    public static readonly IReadOnlyList<GearSlot> All =
    [
        GearSlot.Head,
        GearSlot.Shoulder,
        GearSlot.Chest,
        GearSlot.Wrist,
        GearSlot.Hands,
        GearSlot.Waist,
        GearSlot.Legs,
        GearSlot.Feet,
        GearSlot.Back,
        GearSlot.Tabard,
        GearSlot.Neck,
        GearSlot.Ring1,
        GearSlot.Ring2,
        GearSlot.Trinket1,
        GearSlot.Trinket2,
        GearSlot.MainHand,
        GearSlot.OffHand,
    ];
}

public enum GameDifficulty
{
    Normal,
    Hard,
    Heroic,
}

public enum ItemQuality
{
    Common,
    Uncommon,
    Rare,
    Epic,
    Legendary,
}

public static class ItemQualityRules
{
    public static int StartingSubstatCount(this ItemQuality quality) => quality switch
    {
        ItemQuality.Common => 0,
        ItemQuality.Uncommon => 1,
        ItemQuality.Rare => 2,
        ItemQuality.Epic => 3,
        ItemQuality.Legendary => 4,
        _ => throw new ArgumentOutOfRangeException(nameof(quality), quality, null),
    };
}

public enum StatKind
{
    AttackPower,
    AttackPowerPercent,
    HitPoints,
    HitPointsPercent,
    Defense,
    DefensePercent,
    Speed,
    CritRate,
    CritDamage,
    Hit,
    Resistance,
}

public enum StageKind
{
    Regular,
    Boss,
}

/// <summary>How a skill or a weapon's auto-attack reaches its target on the world stage.</summary>
public enum SkillDelivery
{
    Melee,
    Ranged,
    Spell,
}

public enum SkillTargetScope
{
    SingleEnemy,
    AllEnemies,
    RandomEnemy,
    Self,
    SingleAlly,
    AllAllies,
    RandomAlly,
}

public enum DamageStat
{
    Attack,
    MaxHealth,
    Defense,
    Speed,
}

public enum EffectApplyTo
{
    Target,
    Self,
    CasterTeam,
    EnemyTeam,
}

public enum EffectPolarity
{
    Beneficial,
    Harmful,
}

public enum EffectMagnitudeUnit
{
    None,
    Percent,
    Count,
    Flat,
}

/// <summary>The Summoners War effect vocabulary the rules engine switches on. Closed by design.</summary>
public enum EffectBehavior
{
    AttackUp,
    AttackDown,
    DefenseUp,
    DefenseDown,
    SpeedUp,
    SpeedDown,
    CritRateUp,
    CritRateDown,
    CritDamageUp,
    GlancingRateUp,
    Immunity,
    Endure,
    Invincibility,
    Shield,
    ReflectDamage,
    Counterattack,
    RecoveryOverTime,
    ContinuousDamage,
    DelayedBomb,
    HealBlock,
    Brand,
    Oblivion,
    Seal,
    Silence,
    Provoke,
    Stun,
    Freeze,
    Sleep,
    AttackBarIncrease,
    AttackBarDecrease,
    AttackBarAbsorb,
    StripBeneficial,
    StealBeneficial,
    Cleanse,
    Revive,
    Heal,
}

/// <summary>The stats a leader skill may raise for the team it leads.</summary>
public enum LeaderSkillStat
{
    Attack,
    MaxHealth,
    Defense,
    Speed,
    CritRate,
    Hit,
    Resistance,
}

/// <summary>Who a leader skill's bonus reaches: the whole team, or only the leader's own element.</summary>
public enum LeaderSkillCondition
{
    AllAllies,
    SameElement,
}

public enum FamilyArchetype
{
    Attack,
    Defense,
    Hp,
    Support,
}

public enum FamilySourceKind
{
    Creature,
    PlayerClass,
}

/// <summary>
/// Rendering chooses one of these from the wearer. Items deliberately do not own an element.
/// </summary>
public enum GearVisualType
{
    Fire,
    Water,
    Earth,
    Light,
    Dark,
}

public static class GearVisualResolver
{
    public static GearVisualType ForWearer(Element wearerElement) => wearerElement switch
    {
        Element.Fire => GearVisualType.Fire,
        Element.Water => GearVisualType.Water,
        Element.Earth => GearVisualType.Earth,
        Element.Light => GearVisualType.Light,
        Element.Dark => GearVisualType.Dark,
        _ => throw new ArgumentOutOfRangeException(nameof(wearerElement), wearerElement, null),
    };
}

public sealed record StatRoll(StatKind Kind, int Value);

public sealed record ItemDefinition
{
    public required string Id { get; init; }
    public required string DisplayName { get; init; }
    public GearSlot Slot { get; init; }
    public bool OccupiesBothHands { get; init; }
    public SkillDelivery? Delivery { get; init; }
    public int? SourceItemEntry { get; init; }
    public string? Source { get; init; }
    public ItemVisualMetadata? Visual { get; init; }
    public string? GearSetId { get; init; }
    public EquipmentAcquisition? Acquisition { get; init; }
}

/// <summary>
/// Optional source-catalog identity. Rules use only ids/classifications; the client display id owns
/// the eventual mesh and textures, and can remain unset for game-owned placeholder content.
/// </summary>
public sealed record ItemVisualMetadata
{
    public int? InventoryType { get; init; }
    public int? DisplayId { get; init; }
    public string? SourceEra { get; init; }
    public string? ArmorClass { get; init; }
    public string? WeaponClass { get; init; }
    public int? SetId { get; init; }
}
