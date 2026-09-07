namespace ScrollsAndSlots.Game.Core;

/// <summary>Race, sex and class identify a family. The authored display name is independent.</summary>
public static class PlayerFamilyIdentity
{
    private static readonly IReadOnlyDictionary<string, string[]> ClassesByRace = new Dictionary<string, string[]>(StringComparer.Ordinal)
    {
        ["Human"] = ["Warrior", "Paladin", "Rogue", "Priest", "Mage", "Warlock"],
        ["Dwarf"] = ["Warrior", "Paladin", "Hunter", "Rogue", "Priest"],
        ["Gnome"] = ["Warrior", "Rogue", "Mage", "Warlock"],
        ["Night Elf"] = ["Warrior", "Hunter", "Rogue", "Priest", "Druid"],
        ["Orc"] = ["Warrior", "Hunter", "Rogue", "Shaman", "Warlock"],
        ["Troll"] = ["Warrior", "Hunter", "Rogue", "Priest", "Shaman", "Mage"],
        ["Tauren"] = ["Warrior", "Hunter", "Shaman", "Druid"],
        ["Undead"] = ["Warrior", "Rogue", "Priest", "Mage", "Warlock"],
    };

    public static string Key(FamilySource source)
    {
        if (source.Kind != FamilySourceKind.PlayerClass || source.PlayerRace is null ||
            !ClassesByRace.TryGetValue(source.PlayerRace, out string[]? classes) ||
            source.PlayerClass is null || !classes.Contains(source.PlayerClass) ||
            source.PlayerSex is not ("Male" or "Female"))
            throw new InvalidDataException("A player family needs a valid vanilla race, sex and class.");
        return $"{source.PlayerRace}|{source.PlayerSex}|{source.PlayerClass}";
    }

    public static string ModelAssetId(FamilySource source)
    {
        _ = Key(source);
        return $"models/vanilla/{source.PlayerRace!.ToLowerInvariant().Replace(' ', '-')}-{source.PlayerSex!.ToLowerInvariant()}";
    }
}
