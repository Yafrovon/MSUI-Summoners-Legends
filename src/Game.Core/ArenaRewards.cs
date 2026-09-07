namespace ScrollsAndSlots.Game.Core;

public static class ArenaRewards
{
    public static bool ValidWeek(string week) => week.Length == 8 && week[4..6] == "-W" &&
        int.TryParse(week[..4], out int year) && year is >= 1 and <= 9999 && int.TryParse(week[6..], out int number) &&
        number >= 1 && number <= System.Globalization.ISOWeek.GetWeeksInYear(year);

    public static PlayerProfile Rollover(PlayerProfile profile, DateTimeOffset now)
    {
        string current = ActivityService.Week(now);
        ActivityProgress progress = profile.ActivityProgress;
        if (progress.ArenaWeek == current) return profile;
        if (progress.ArenaWeek is { } previous && string.CompareOrdinal(previous, current) > 0) throw new InvalidOperationException("The arena clock moved backward.");
        var completed = progress.CompletedArenaWeeks.ToDictionary(x => x.Key, x => x.Value);
        if (progress.ArenaWeek is { } old && !progress.ClaimedRewards.Contains("arena/" + old)) completed[old] = progress.WeeklyPeakRating;
        return profile with { ActivityProgress = progress with { ArenaWeek = current, WeeklyPeakRating = progress.ArenaRating, CompletedArenaWeeks = completed } };
    }

    public static PlayerProfile Claim(PlayerProfile profile, GameContent content, DateTimeOffset now)
    {
        if (profile.ActiveEncounter is not null) throw new InvalidOperationException("Finish the current encounter first.");
        PlayerProfile rolled = Rollover(profile, now);
        ActivityProgress progress = rolled.ActivityProgress;
        string? week = progress.CompletedArenaWeeks.Keys.Order(StringComparer.Ordinal).FirstOrDefault();
        if (week is null) throw new InvalidOperationException("No unclaimed completed arena week.");
        ArenaRank rank = content.Activities.ArenaRanks.Where(x => x.MinimumRating <= progress.CompletedArenaWeeks[week]).MaxBy(x => x.MinimumRating)!;
        var materials = rolled.Materials.ToDictionary(x => x.Key, x => x.Value);
        materials["glory"] = checked(materials.GetValueOrDefault("glory") + rank.WeeklyGlory);
        var remaining = progress.CompletedArenaWeeks.Where(x => x.Key != week).ToDictionary(x => x.Key, x => x.Value);
        PlayerProfile result = rolled with { Gold = checked(rolled.Gold + rank.WeeklyGold), Materials = materials,
            ActivityProgress = progress with { CompletedArenaWeeks = remaining, ClaimedRewards = [.. progress.ClaimedRewards, "arena/" + week] } };
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits);
        return result;
    }
}
