namespace ScrollsAndSlots.Game.Core;

/// <summary>Versioned project adaptations. These numbers are tuning, not claimed SW exports.</summary>
public sealed record AlphaRuleSet
{
    public int SchemaVersion { get; init; } = 1;
    public string Revision { get; init; } = "alpha-economy-1";
    public ProfileLimits Limits { get; init; } = new();
    public IReadOnlyList<string> StarterMembers { get; init; } = [];
    public IReadOnlyDictionary<GearSlot, int> GearSlotUnlockTiers { get; init; } = new Dictionary<GearSlot, int>();
    public long StartingGold { get; init; }
    public long ExperienceCoefficient { get; init; } = 75;
    public long StageExperienceBase { get; init; } = 500;
    public long StageExperiencePerStage { get; init; } = 100;
    public long StageGoldBase { get; init; } = 100;
    public long StageGoldPerStage { get; init; } = 20;
    public long StageGoldPerTier { get; init; } = 80;
    public long StageExperiencePerTier { get; init; } = 25;
    public double HardGoldMultiplier { get; init; } = 1.5;
    public double HeroicGoldMultiplier { get; init; } = 2;
    public double HardExperienceMultiplier { get; init; } = 1.1;
    public double HeroicExperienceMultiplier { get; init; } = 1.2;
    public IReadOnlyList<long> EvolutionGoldByGrade { get; init; } = [100, 500, 2000, 10000, 50000];
    public IReadOnlyList<double> GradeStatFactors { get; init; } = [0.36, 0.6, 1, 1.65, 2.7, 4.4];
    public double LevelOneStatFraction { get; init; } = 0.45;
    public long UpgradeGoldPerStar { get; init; } = 100;
    public long SaleGoldPerStar { get; init; } = 50;

    public long ExperienceToNextLevel(int level) => level is >= 1 and < 60
        ? checked(ExperienceCoefficient * level * level)
        : throw new ArgumentOutOfRangeException(nameof(level));

    public void Validate(GameContent content)
    {
        if (SchemaVersion != 1 || string.IsNullOrWhiteSpace(Revision) || Limits is null ||
            StarterMembers is null || StarterMembers.Count is < 1 or > 5 ||
            StarterMembers.Count > Limits.ActiveSummons || StarterMembers.Count > Limits.TeamSize ||
            GearSlotUnlockTiers is null || GearSlotUnlockTiers.Any(x => !Enum.IsDefined(x.Key) || x.Value < 1 || !content.Zones.Values.Any(z => z.ProgressionTier == x.Value)) ||
            StartingGold < 0 || ExperienceCoefficient <= 0 || StageExperienceBase < 0 ||
            StageExperiencePerStage < 0 || StageGoldBase < 0 || StageGoldPerStage < 0 || StageGoldPerTier < 0 || StageExperiencePerTier < 0 ||
            new[] { HardGoldMultiplier, HeroicGoldMultiplier, HardExperienceMultiplier, HeroicExperienceMultiplier }.Any(x => !double.IsFinite(x) || x is < 1 or > 10) ||
            UpgradeGoldPerStar <= 0 || SaleGoldPerStar <= 0 ||
            EvolutionGoldByGrade is null || EvolutionGoldByGrade.Count != 5 || EvolutionGoldByGrade.Any(x => x < 0) ||
            GradeStatFactors is null || GradeStatFactors.Count != 6 || GradeStatFactors.Any(x => !double.IsFinite(x) || x <= 0) ||
            !double.IsFinite(LevelOneStatFraction) || LevelOneStatFraction is <= 0 or > 1)
            throw new InvalidDataException("Invalid alpha progression/economy policy.");
        foreach (string memberId in StarterMembers) OwnedSummonRules.Definition(content, memberId);
        for (int i = 1; i < GradeStatFactors.Count; i++)
            if (GradeStatFactors[i] <= GradeStatFactors[i - 1])
                throw new InvalidDataException("Grade stat factors must increase.");
    }
}
