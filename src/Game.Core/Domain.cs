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
    Hell,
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
    public ItemVisualMetadata? Visual { get; init; }
}

/// <summary>
/// Optional source-catalog identity. Rules use only ids/classifications; the client display id owns
/// the eventual mesh and textures, and can remain unset for game-owned placeholder content.
/// </summary>
public sealed record ItemVisualMetadata
{
    public int? DisplayId { get; init; }
    public string? SourceEra { get; init; }
    public string? ArmorClass { get; init; }
    public string? WeaponClass { get; init; }
    public int? SetId { get; init; }
}
