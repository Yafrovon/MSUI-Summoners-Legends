namespace ScrollsAndSlots.Game.Core;

public sealed record ClearedStage(string ZoneId, GameDifficulty Difficulty, int StageNumber);

public sealed class CampaignProgress
{
    private readonly HashSet<ClearedStage> _cleared;
    public CampaignProgress(IEnumerable<ClearedStage>? cleared = null) =>
        _cleared = cleared is null ? [] : new HashSet<ClearedStage>(cleared);
    public IReadOnlyCollection<ClearedStage> Cleared => _cleared;
    public bool IsCleared(string zoneId, GameDifficulty difficulty, int stageNumber) =>
        _cleared.Contains(new ClearedStage(zoneId, difficulty, stageNumber));

    public bool CanEnter(GameContent content, string zoneId, GameDifficulty difficulty, int stageNumber)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (!content.Zones.TryGetValue(zoneId, out ZoneDefinition? zone) || !zone.Enabled ||
            !content.Difficulties.TryGetValue(difficulty, out DifficultyDefinition? rules) || !rules.Enabled ||
            zone.Stages.All(x => x.Number != stageNumber)) return false;
        foreach (string prerequisite in zone.Prerequisites ?? [])
            if (!IsCleared(prerequisite, GameDifficulty.Normal, content.Zone(prerequisite).Stages.Max(x => x.Number))) return false;
        int finale = zone.Stages.Max(x => x.Number);
        bool difficultyUnlocked = difficulty switch
        {
            GameDifficulty.Normal => true,
            GameDifficulty.Hard => IsCleared(zoneId, GameDifficulty.Normal, finale),
            GameDifficulty.Heroic => IsCleared(zoneId, GameDifficulty.Hard, finale),
            _ => false,
        };
        if (!difficultyUnlocked) return false;
        StageDefinition? previous = zone.Stages.Where(x => x.Number < stageNumber)
            .OrderByDescending(x => x.Number).FirstOrDefault();
        return previous is null || IsCleared(zoneId, difficulty, previous.Number);
    }

    public void RecordVictory(GameContent content, string zoneId, GameDifficulty difficulty, int stageNumber)
    {
        if (!CanEnter(content, zoneId, difficulty, stageNumber) && !IsCleared(zoneId, difficulty, stageNumber))
            throw new InvalidOperationException($"Stage '{zoneId}:{difficulty}:{stageNumber}' is locked.");
        _cleared.Add(new ClearedStage(zoneId, difficulty, stageNumber));
    }
}
