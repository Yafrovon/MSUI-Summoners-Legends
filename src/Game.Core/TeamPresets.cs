namespace ScrollsAndSlots.Game.Core;

/// <summary>Ordered owned-instance teams; loading never transfers or replaces equipment.</summary>
public static class TeamPresets
{
    public const int MaximumPresets = 32;
    public static void Validate(PlayerProfile profile, int teamSize)
    {
        if (profile.TeamPresets is null || profile.TeamPresets.Count > MaximumPresets || profile.TeamPresets.Any(x =>
            !ValidName(x.Key) || x.Value is null || x.Value.Count is < 1 || x.Value.Count > teamSize ||
            x.Value.Any(string.IsNullOrWhiteSpace) || x.Value.Distinct().Count() != x.Value.Count))
            throw new InvalidDataException("Invalid saved teams.");
    }
    private static bool ValidName(string name) => !string.IsNullOrWhiteSpace(name) && name.Length <= 40 && name == name.Trim() && !name.Any(char.IsControl);
    private static void Available(PlayerProfile profile)
    { if (profile.ActiveEncounter is not null) throw new InvalidOperationException("Finish the encounter before changing saved teams."); }
    public static PlayerProfile Save(PlayerProfile profile, GameContent content, string name)
    {
        Available(profile); name = name.Trim();
        if (!ValidName(name) || profile.Team.Count == 0) throw new InvalidOperationException("Give your nonempty team a name of up to 40 characters.");
        var presets = profile.TeamPresets.ToDictionary(x => x.Key, x => x.Value, StringComparer.Ordinal);
        presets[name] = profile.Team.ToArray();
        PlayerProfile result = profile with { TeamPresets = presets };
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits); return result;
    }
    public static PlayerProfile Load(PlayerProfile profile, GameContent content, string name)
    {
        Available(profile);
        if (!profile.TeamPresets.TryGetValue(name, out var team)) throw new InvalidOperationException("Saved team not found.");
        if (team.Any(id => profile.Summons.All(x => x.Id != id || x.Location != SummonLocation.Active)))
            throw new InvalidOperationException("A saved member is missing or in storage. Make its members active, or save a replacement team.");
        return ProfileActions.SetTeam(profile, content, team);
    }
    public static PlayerProfile Delete(PlayerProfile profile, GameContent content, string name)
    {
        Available(profile);
        PlayerProfile result = profile with { TeamPresets = profile.TeamPresets.Where(x => x.Key != name).ToDictionary(x => x.Key, x => x.Value) };
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits); return result;
    }
}
