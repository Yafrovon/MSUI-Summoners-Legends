namespace ScrollsAndSlots.Game.Core;

public sealed record PlayerAppearanceChoices
{
    public required string Race { get; init; }
    public required string Sex { get; init; }
    public IReadOnlyList<int> Skins { get; init; } = [];
    public IReadOnlyDictionary<int, int[]> FacesBySkin { get; init; } = new Dictionary<int, int[]>();
    public IReadOnlyDictionary<int, int[]> ColorsByHairStyle { get; init; } = new Dictionary<int, int[]>();
    public IReadOnlyList<int> FacialHairStyles { get; init; } = [];
    public required AppearanceReference Defaults { get; init; }
    public AppearanceReference Default => Defaults with { Race = Race, Sex = Sex };
    public bool Allows(AppearanceReference appearance) => appearance.Race == Race && appearance.Sex == Sex &&
        appearance.SkinId is { } skin && Skins.Contains(skin) &&
        appearance.FaceId is { } face && FacesBySkin.TryGetValue(skin, out int[]? faces) && faces.Contains(face) &&
        appearance.HairStyleId is { } hair && appearance.HairColorId is { } color &&
        ColorsByHairStyle.TryGetValue(hair, out int[]? colors) && colors.Contains(color) &&
        appearance.FacialHairId is { } facial && FacialHairStyles.Contains(facial);
}

public sealed record PlayerAppearanceRules
{
    public int SchemaVersion { get; init; }
    public required string Revision { get; init; }
    public required string SourceFingerprint { get; init; }
    public IReadOnlyList<PlayerAppearanceChoices> Characters { get; init; } = [];
    public PlayerAppearanceChoices? For(VisualReference? visual) => Characters.FirstOrDefault(x =>
        x.Race == visual?.Appearance?.Race && x.Sex == visual.Appearance.Sex);
    public void Validate()
    {
        if (SchemaVersion != 1 || string.IsNullOrWhiteSpace(Revision) || SourceFingerprint.Length != 64 ||
            Characters.Count != 16 || Characters.Select(x => (x.Race, x.Sex)).Distinct().Count() != 16 ||
            Characters.Any(x => !x.Allows(x.Default) || x.Skins.Any(s => s < 0 || !x.FacesBySkin.TryGetValue(s, out int[]? f) || f.Length == 0 || f.Any(n => n < 0)) ||
                x.ColorsByHairStyle.Any(h => h.Key < 0 || h.Value.Length == 0 || h.Value.Any(n => n < 0)) || x.FacialHairStyles.Any(n => n < 0)))
            throw new InvalidDataException("Invalid player appearance catalogue.");
    }

    public static PlayerProfile Change(PlayerProfile profile, GameContent content, string summonId, AppearanceReference choice)
    {
        if (profile.ActiveEncounter is not null) throw new InvalidOperationException("Finish the encounter before changing appearance.");
        OwnedSummon summon = profile.Summons.Single(x => x.Id == summonId);
        if (summon.Location == SummonLocation.Shrine) throw new InvalidOperationException("Claim this summon first.");
        var definition = OwnedSummonRules.Definition(content, summon.MemberId);
        if (content.PlayerAppearance.For(definition.Member.Visual)?.Allows(choice) != true)
            throw new InvalidOperationException("Choose an available appearance for this family’s race and sex.");
        PlayerProfile result = profile with { Summons = profile.Summons.Select(x => x.Id == summonId ? x with { Appearance = choice } : x).ToArray() };
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits);
        return result;
    }
}
