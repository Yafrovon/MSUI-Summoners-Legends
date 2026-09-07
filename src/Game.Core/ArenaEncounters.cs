namespace ScrollsAndSlots.Game.Core;

public sealed record ArenaDefense
{
    public int Index { get; init; }
    public required string Name { get; init; }
    public IReadOnlyList<string> Members { get; init; } = [];
    public int Grade { get; init; }
    public int Level { get; init; }
    public int GearStars { get; init; }
    public int GearUpgrade { get; init; }
    public int Rating { get; init; }
}
public sealed record ArenaEncounterRules
{
    public int SchemaVersion { get; init; }
    public required string Revision { get; init; }
    public required string AdaptationNote { get; init; }
    public IReadOnlyList<ArenaDefense> Defenses { get; init; } = [];
    public void Validate(GameContent content)
    {
        if (SchemaVersion != 1 || string.IsNullOrWhiteSpace(Revision) || string.IsNullOrWhiteSpace(AdaptationNote) || Defenses is null ||
            !Defenses.Select(x => x.Index).Order().SequenceEqual(Enumerable.Range(1, content.Activities.ArenaOpponentCount))) throw new InvalidDataException("Incomplete arena defenses.");
        foreach (ArenaDefense defense in Defenses)
        {
            if (string.IsNullOrWhiteSpace(defense.Name) || defense.Rating < 0 || defense.Grade is < 1 or > 6 || defense.Level < 1 || defense.Level > defense.Grade * 10 ||
                defense.GearStars is < 1 or > 6 || defense.GearUpgrade is < 0 or > 12 || defense.Members is null || defense.Members.Count != 4 || defense.Members.Distinct().Count() != 4)
                throw new InvalidDataException("Invalid arena defense.");
            foreach (string id in defense.Members)
                if (OwnedSummonRules.Create(content, id, "validate").CurrentGrade > defense.Grade) throw new InvalidDataException("Arena member exceeds its authored grade.");
        }
    }
}

public static class ArenaEncounters
{
    public static PlayerProfile Defense(GameContent content, int index, DateTimeOffset week)
    {
        ArenaDefense defense = content.ArenaEncounters.Defenses.Single(x => x.Index == index);
        var summons = defense.Members.Select((id, i) => OwnedSummonRules.Create(content, id, $"arena-{index}-{i}") with
            { CurrentGrade = defense.Grade, Level = defense.Level, Awakened = true }).ToArray();
        var profile = new PlayerProfile { ProfileId = $"arena-{ActivityService.Week(week)}-{index}", Summons = summons, Team = summons.Select(x => x.Id).ToArray() };
        ulong seed = (ulong)(System.Globalization.ISOWeek.GetYear(week.UtcDateTime) * 10000 + System.Globalization.ISOWeek.GetWeekOfYear(week.UtcDateTime) * 100 + index);
        return AuthoredPartyGear.Equip(profile, content, defense.GearStars, defense.GearUpgrade, seed, accessories: true);
    }
    public static BattleSession Create(PlayerProfile profile, GameContent content, ActiveEncounter run) =>
        new(ProfileActions.Team(profile, content), [ProfileActions.Team(Defense(content, run.Floor, run.StartedAt), content)], content.Effects, content.CombatRules, run.Seed);
}
