namespace ScrollsAndSlots.PackBuilder.Vanilla;

/// <summary>Vanilla DBC identity and MPQ spelling; public labels never depend on client folder names.</summary>
public sealed record VanillaPlayerAppearance(string Race, string Sex, uint RaceId, uint SexId, string ClientRace)
{
    public string Slug => Race.ToLowerInvariant().Replace(' ', '-') + "-" + Sex.ToLowerInvariant();
    public string ModelPath => $@"Character\{ClientRace}\{Sex}\{ClientRace}{Sex}.m2";
    public static VanillaPlayerAppearance Resolve(string race, string sex)
    {
        if (sex is not ("Male" or "Female")) throw new ArgumentException("Sex must be Male or Female.");
        (int id, string client) = race switch
        {
            "Human" => (1, "Human"), "Orc" => (2, "Orc"), "Dwarf" => (3, "Dwarf"), "Night Elf" => (4, "NightElf"),
            "Undead" => (5, "Scourge"), "Tauren" => (6, "Tauren"), "Gnome" => (7, "Gnome"), "Troll" => (8, "Troll"),
            _ => throw new ArgumentException("Unknown vanilla player race."),
        };
        return new(race, sex, (uint)id, sex == "Male" ? 0u : 1u, client);
    }
}
