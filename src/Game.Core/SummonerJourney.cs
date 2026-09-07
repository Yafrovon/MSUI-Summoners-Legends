namespace ScrollsAndSlots.Game.Core;

public sealed record JourneyProgress
{
    public long Experience { get; init; }
    public IReadOnlyList<string> ClaimedZones { get; init; } = [];
    public IReadOnlyList<int> ClaimedLevels { get; init; } = [];
}

/// <summary>Account progression is independent of the selected team and its character levels.</summary>
public static class SummonerJourney
{
    public const int MaximumLevel = 50;
    public static readonly IReadOnlyList<int> MilestoneLevels = [2, 5, 10, 15, 20, 25, 30, 35, 40, 45, 50];
    public static long Threshold(int level)
    {
        if (level is < 1 or > MaximumLevel) throw new ArgumentOutOfRangeException(nameof(level));
        return (level - 1L) * 120 + (level - 1L) * (level - 2L) * 30;
    }
    public static long CampaignExperience(ZoneDefinition zone, GameDifficulty difficulty, int stage) =>
        (40 + zone.ProgressionTier * 6L + stage * 2L) * (1 + (int)difficulty);
    // Existing saves receive credit for verifiable unique clears, without inventing replay counts.
    // A null journey serializes exactly as the old profile, preserving active replay fingerprints.
    public static long Experience(PlayerProfile profile, GameContent content) => profile.Journey?.Experience ??
        Math.Min(Threshold(MaximumLevel), profile.ClearedStages.Distinct().Sum(x => CampaignExperience(content.Zone(x.ZoneId), x.Difficulty, x.StageNumber)));
    public static int Level(PlayerProfile profile, GameContent content)
    {
        long xp = Experience(profile, content);
        return Enumerable.Range(1, MaximumLevel).Last(level => xp >= Threshold(level));
    }
    public static JourneyProgress State(PlayerProfile profile, GameContent content) => profile.Journey ?? new() { Experience = Experience(profile, content) };
    public static PlayerProfile Award(PlayerProfile result, PlayerProfile before, GameContent content, long amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        return result with { Journey = State(result, content) with { Experience = Math.Min(Threshold(MaximumLevel), checked(Experience(before, content) + amount)) } };
    }
    public static string ZoneKey(string zone, GameDifficulty difficulty) => zone + "/" + difficulty;
    public static bool Complete(PlayerProfile profile, ZoneDefinition zone, GameDifficulty difficulty) =>
        zone.Stages.All(s => profile.ClearedStages.Contains(new ClearedStage(zone.Id, difficulty, s.Number)));
    public static bool Claimed(PlayerProfile profile, string zone, GameDifficulty difficulty) =>
        profile.Journey?.ClaimedZones.Contains(ZoneKey(zone, difficulty)) == true;
    public static AccountReward ZoneReward(ZoneDefinition zone, GameDifficulty difficulty)
    {
        int d = (int)difficulty;
        string pack = d == 2 ? "champion-gear-pack" : d == 1 ? "adventurer-gear-pack" : "scout-gear-pack";
        var materials = new Dictionary<string, long> { [pack] = 1, ["aether-shard"] = 5 + zone.ProgressionTier * 2L + d * 10,
            ["mystical-scroll"] = 1 + d };
        if (d == 0) materials["recruitment-scroll"] = 3;
        if (d == 2 && zone.ProgressionTier >= 5) materials["legendary-scroll"] = 1;
        return new((1500 + zone.ProgressionTier * 500L) * (d + 1), materials);
    }
    public static AccountReward LevelReward(int level)
    {
        if (!MilestoneLevels.Contains(level)) throw new InvalidOperationException("Unknown summoner milestone.");
        var materials = new Dictionary<string, long> { ["aether-shard"] = level * 2L,
            ["mystical-scroll"] = 1 + level / 10,
            [level >= 30 ? "champion-gear-pack" : level >= 10 ? "adventurer-gear-pack" : "scout-gear-pack"] = 1 };
        if (level % 10 == 0) materials["legendary-scroll"] = 1;
        return new(level * 1000L, materials);
    }
    public static PlayerProfile ClaimZone(PlayerProfile profile, GameContent content, string id, GameDifficulty difficulty)
    {
        EnsureIdle(profile);
        if (!content.Zones.TryGetValue(id, out var zone) || !zone.Enabled || !content.Difficulties.TryGetValue(difficulty, out var rules) || !rules.Enabled)
            throw new InvalidOperationException("Unknown scenario reward.");
        if (!Complete(profile, zone, difficulty) || Claimed(profile, id, difficulty)) throw new InvalidOperationException("Clear every stage first; each scenario reward can only be claimed once per difficulty.");
        var journey = State(profile, content);
        return Checked(Grant(profile, ZoneReward(zone, difficulty)) with { Journey = journey with { ClaimedZones = [..journey.ClaimedZones, ZoneKey(id, difficulty)] } }, content);
    }
    public static PlayerProfile ClaimLevel(PlayerProfile profile, GameContent content, int level)
    {
        EnsureIdle(profile);
        var reward = LevelReward(level); var journey = State(profile, content);
        if (Level(profile, content) < level || journey.ClaimedLevels.Contains(level)) throw new InvalidOperationException("This summoner milestone is incomplete or already claimed.");
        return Checked(Grant(profile, reward) with { Journey = journey with { ClaimedLevels = [..journey.ClaimedLevels, level] } }, content);
    }
    internal static PlayerProfile Grant(PlayerProfile profile, AccountReward reward)
    {
        var materials = profile.Materials.ToDictionary(x => x.Key, x => x.Value);
        foreach (var entry in reward.Materials) materials[entry.Key] = checked(materials.GetValueOrDefault(entry.Key) + entry.Value);
        return profile with { Gold = checked(profile.Gold + reward.Gold), Materials = materials };
    }
    internal static void EnsureIdle(PlayerProfile profile)
    {
        if (profile.ActiveEncounter is not null) throw new InvalidOperationException("Finish the current encounter first.");
    }
    internal static PlayerProfile Checked(PlayerProfile profile, GameContent content)
    {
        PlayerProfileRules.Validate(profile, content, content.AlphaRules.Limits); return profile;
    }
    public static void Validate(PlayerProfile profile, GameContent content)
    {
        if (profile.Journey is not { } j) return;
        var keys = content.Zones.Values.Where(z => z.Enabled).SelectMany(z => content.Difficulties.Where(d => d.Value.Enabled).Select(d => ZoneKey(z.Id, d.Key))).ToHashSet();
        if (j.Experience < 0 || j.Experience > Threshold(MaximumLevel) || j.ClaimedZones is null || j.ClaimedLevels is null ||
            j.ClaimedZones.Distinct().Count() != j.ClaimedZones.Count || j.ClaimedZones.Any(x => !keys.Contains(x)) ||
            j.ClaimedLevels.Distinct().Count() != j.ClaimedLevels.Count || j.ClaimedLevels.Any(x => !MilestoneLevels.Contains(x) || x > Level(profile, content)))
            throw new InvalidDataException("Invalid summoner progression or reward claims.");
    }
}
