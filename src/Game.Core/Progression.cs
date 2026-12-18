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

    public bool CanEnter(
        GameContent content,
        string zoneId,
        GameDifficulty difficulty,
        int stageNumber)
    {
        ArgumentNullException.ThrowIfNull(content);
        ZoneDefinition zone = content.Zone(zoneId);
        if (!zone.Enabled || !content.Difficulty(difficulty).Enabled) return false;
        if (stageNumber is < 1 or > 18 || zone.Stages.All(x => x.Number != stageNumber)) return false;
        if (stageNumber > 1) return IsCleared(zoneId, difficulty, stageNumber - 1);

        return difficulty switch
        {
            GameDifficulty.Normal => true,
            GameDifficulty.Hard => IsCleared(zoneId, GameDifficulty.Normal, 18),
            GameDifficulty.Hell => IsCleared(zoneId, GameDifficulty.Hard, 18),
            _ => false,
        };
    }

    public void RecordVictory(
        GameContent content,
        string zoneId,
        GameDifficulty difficulty,
        int stageNumber)
    {
        if (!CanEnter(content, zoneId, difficulty, stageNumber) &&
            !IsCleared(zoneId, difficulty, stageNumber))
        {
            throw new InvalidOperationException($"Stage '{zoneId}:{difficulty}:{stageNumber}' is locked.");
        }
        _cleared.Add(new ClearedStage(zoneId, difficulty, stageNumber));
    }
}
