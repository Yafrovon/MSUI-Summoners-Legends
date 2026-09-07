namespace ScrollsAndSlots.Game.Core;

/// <summary>A sourced balancing reference. Availability and boss mechanics belong to encounter content.</summary>
public sealed record DungeonBenchmark
{
    public required string Id { get; init; }
    public required string ActivityId { get; init; }
    public int Floor { get; init; }
    public int ReferenceLevelId { get; init; }
    public int ReferenceMonsterId { get; init; }
    public required string SourceUrl { get; init; }
    public required string SourceElement { get; init; }
    public CombatStats SourceStats { get; init; } = new();
    public double HealthScale { get; init; } = 1;
    public double AttackScale { get; init; } = 1;
    public double DefenseScale { get; init; } = 1;
    public double SpeedScale { get; init; } = 1;
    public required string MappingStatus { get; init; }

    public CombatStats MappedStats => SourceStats with
    {
        MaxHealth = Scale(SourceStats.MaxHealth, HealthScale),
        Attack = Scale(SourceStats.Attack, AttackScale),
        Defense = Scale(SourceStats.Defense, DefenseScale),
        Speed = Scale(SourceStats.Speed, SpeedScale),
    };

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Id) || string.IsNullOrWhiteSpace(ActivityId) || Floor < 1 ||
            ReferenceLevelId < 1 || ReferenceMonsterId < 1 || !Uri.TryCreate(SourceUrl, UriKind.Absolute, out Uri? sourceUri) ||
            sourceUri.GetLeftPart(UriPartial.Path) != $"https://swarfarm.com/api/v2/levels/{ReferenceLevelId}/" ||
            string.IsNullOrWhiteSpace(SourceElement) || string.IsNullOrWhiteSpace(MappingStatus) || SourceStats is null ||
            SourceStats.MaxHealth <= 0 || SourceStats.Attack <= 0 || SourceStats.Defense < 0 || SourceStats.Speed <= 0 ||
            SourceStats.CritRate is < 0 or > 100 || SourceStats.CritDamage < 100 ||
            SourceStats.Resistance is < 0 or > 100 || SourceStats.Hit is < 0 or > 100 ||
            new[] { HealthScale, AttackScale, DefenseScale, SpeedScale }.Any(x => !double.IsFinite(x) || x <= 0))
            throw new InvalidDataException($"Invalid sourced dungeon benchmark: {Id}, reference {ReferenceLevelId}, {SourceUrl}, {SourceElement}, {SourceStats}.");
        _ = MappedStats;
    }
    private static int Scale(int value, double factor) => Math.Max(1, checked((int)Math.Round(value * factor)));
}

public sealed record DungeonBenchmarkFile
{
    public int SchemaVersion { get; init; }
    public required string Revision { get; init; }
    public string? PatchVersion { get; init; }
    public IReadOnlyList<DungeonBenchmark> Benchmarks { get; init; } = [];
}
