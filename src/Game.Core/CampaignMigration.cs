namespace ScrollsAndSlots.Game.Core;

/// <summary>Preserve stage identity when the original eighteen-stage starter chapter becomes thirteen.</summary>
public static class CampaignMigration
{
    public static PlayerProfile FromStarterLayout(PlayerProfile profile)
    {
        if (profile.ClearedStages is null || profile.ClearedStages.Distinct().Count() != profile.ClearedStages.Count) throw new InvalidDataException("Missing or repeated legacy campaign progress.");
        var clears = new List<ClearedStage>();
        foreach (ClearedStage stage in profile.ClearedStages ?? throw new InvalidDataException("Missing campaign progress."))
        {
            if (stage is null) throw new InvalidDataException("Invalid campaign progress.");
            if (stage.ZoneId != "elwynn-northshire") { clears.Add(stage); continue; }
            int number = stage.StageNumber switch { >= 1 and <= 10 => stage.StageNumber, 16 => 11, 17 => 12, 18 => 13, >= 11 and <= 15 => 0, _ => throw new InvalidDataException("Invalid legacy starter stage.") };
            if (number > 0) clears.Add(stage with { StageNumber = number });
        }
        return profile with { CampaignRevision = 1, ClearedStages = clears.Distinct().ToArray(), ActiveEncounter = null };
    }
    /// <summary>Remove the two opening armor stages without losing completed finales or owned gear.</summary>
    public static PlayerProfile FromEarlyArmorLayout(PlayerProfile profile, GameContent content)
    {
        if (profile.CampaignRevision != 1) return profile;
        if (profile.ClearedStages is null || profile.ClearedStages.Distinct().Count() != profile.ClearedStages.Count)
            throw new InvalidDataException("Missing or repeated campaign progress.");
        var clears = profile.ClearedStages.Select(stage =>
        {
            if (!content.Zones.TryGetValue(stage.ZoneId, out var zone) || zone.ProgressionTier >= 6) return stage;
            if (stage.StageNumber < 1 || stage.StageNumber > zone.Stages.Count + 2)
                throw new InvalidDataException("Invalid previous campaign stage.");
            // The removed introductory clears retain credit for the new opening stage.
            return stage with { StageNumber = Math.Max(1, stage.StageNumber - 2) };
        }).Distinct().ToArray();
        return profile with { CampaignRevision = 2, ClearedStages = clears };
    }
}
