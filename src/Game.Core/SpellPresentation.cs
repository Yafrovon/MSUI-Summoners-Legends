using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace ScrollsAndSlots.Game.Core;

/// <summary>Original authoring data only. Client textures and models are resolved during a local pack build.</summary>
public sealed record SpellPresentationFile
{
    public int SchemaVersion { get; init; }
    public required string Revision { get; init; }
    public IReadOnlyList<SpellPresentationVariant> Variants { get; init; } = [];

    public void Validate(GameContent content)
    {
        if (SchemaVersion != 1 || string.IsNullOrWhiteSpace(Revision))
            throw new InvalidDataException("Spell presentation needs schema 1 and a revision.");
        var ids = new HashSet<string>(StringComparer.Ordinal);
        var bindings = new HashSet<(string, string)>();
        var memberIcons = new HashSet<(string, string)>();
        foreach (SpellPresentationVariant variant in Variants)
        {
            variant.Validate();
            string iconPath = variant.Icon.SourcePath.ToLowerInvariant();
            if (iconPath.EndsWith(".blp", StringComparison.Ordinal)) iconPath = iconPath[..^4];
            if (!memberIcons.Add((variant.MemberId, iconPath)))
                throw new InvalidDataException($"Duplicate skill icon on {variant.MemberId}: {variant.Icon.SourcePath}.");
            if (!ids.Add(variant.Id) || !bindings.Add((variant.MemberId, variant.SkillId)))
                throw new InvalidDataException($"Duplicate spell presentation: {variant.Id}.");
            if (!content.Families.TryGetValue(variant.FamilyId, out FamilyDefinition? family))
                throw new InvalidDataException($"Unknown presentation family: {variant.FamilyId}.");
            FamilyMember? member = family.Members.SingleOrDefault(x => x.Id == variant.MemberId);
            SkillDefinition? skill = member is null ? null : content.Kit(member.SkillKitId).Skills.SingleOrDefault(x => x.Id == variant.SkillId);
            if (skill is null || skill.SourceSpellId != variant.SourceSpellId || skill.Icon != variant.Icon.SourcePath || member!.Element != variant.Element)
                throw new InvalidDataException($"Presentation {variant.Id} does not match its member, spell ID, element or icon.");
            if (variant.PlayerRace != family.Source.PlayerRace || variant.PlayerSex != family.Source.PlayerSex || variant.PlayerClass != family.Source.PlayerClass)
                throw new InvalidDataException($"Presentation {variant.Id} does not match its race/sex/class family.");
        }
        foreach (FamilyDefinition family in content.Families.Values)
        foreach (FamilyMember member in family.Members)
        foreach (SkillDefinition skill in content.Kit(member.SkillKitId).Skills)
            if (!bindings.Contains((member.Id, skill.Id)))
                throw new InvalidDataException($"Missing spell presentation for {member.Id}/{skill.Id}.");
    }
}

public sealed record SpellPresentationVariant
{
    public required string Id { get; init; }
    public required string FamilyId { get; init; }
    public required string MemberId { get; init; }
    public required string SkillId { get; init; }
    public int SourceSpellId { get; init; }
    public string? PlayerRace { get; init; }
    public string? PlayerSex { get; init; }
    public string? PlayerClass { get; init; }
    public Element Element { get; init; }
    // Pending bindings are intentionally not represented as audited client emitter indices.
    public string EmitterBindingStatus { get; init; } = "pending-client-visual-audit";
    public IReadOnlyList<SpellEmitterRecipe> Emitters { get; init; } = [];
    public BattleActionPresentation Action { get; init; } = new();
    public IReadOnlyDictionary<string, int> PhaseSources { get; init; } = new Dictionary<string, int>();
    public required IconRecolorRecipe Icon { get; init; }

    public void Validate()
    {
        if (!Regex.IsMatch(Id, "^[a-z0-9]+(-[a-z0-9]+)*$") || SourceSpellId <= 0 ||
            string.IsNullOrWhiteSpace(FamilyId) || string.IsNullOrWhiteSpace(MemberId) || string.IsNullOrWhiteSpace(SkillId) ||
            !Enum.IsDefined(Element) || EmitterBindingStatus is not ("pending-client-visual-audit" or "verified-client-visual"))
            throw new InvalidDataException("Invalid spell presentation identity.");
        if (Emitters.Count == 0) throw new InvalidDataException($"{Id} has no emitter recipe.");
        var selectors = new HashSet<(string, int?)>();
        foreach (SpellEmitterRecipe emitter in Emitters)
        {
            emitter.Validate();
            if (!selectors.Add((emitter.Phase, emitter.EmitterIndex))) throw new InvalidDataException("Duplicate emitter selector.");
        }
        foreach (var phase in Emitters.GroupBy(x => x.Phase))
            if (phase.Count() > 1 && phase.Any(x => x.EmitterIndex is null))
                throw new InvalidDataException("An all-emitter selector cannot overlap indexed selectors in the same phase.");
        Action.Validate();
        if (PhaseSources.Any(x => x.Key is not ("precast" or "cast" or "travel" or "impact" or "aura") || x.Value <= 0))
            throw new InvalidDataException("Invalid recomposed phase source.");
        Icon.Validate();
    }

    /// <summary>All settings participate, so two uses of one source spell never share a stale derived asset.</summary>
    public string RecipeHash() => Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(
        JsonSerializer.SerializeToUtf8Bytes(this, SpellPresentationJson.Options)));
}

public sealed record SpellEmitterRecipe
{
    public string Phase { get; init; } = "impact";
    /// <summary>Null selects all emitters of the phase; an index is local to its resolved client model.</summary>
    public int? EmitterIndex { get; init; }
    public required string BirthColor { get; init; }
    public required string MidColor { get; init; }
    public required string DeathColor { get; init; }
    public double Intensity { get; init; } = 1;
    public double EmissionRateMultiplier { get; init; } = 1;
    public double SizeMultiplier { get; init; } = 1;
    public double LifetimeMultiplier { get; init; } = 1;
    public double SpeedMultiplier { get; init; } = 1;

    public void Validate()
    {
        if (Phase is not ("cast" or "travel" or "impact" or "aura") || EmitterIndex < 0)
            throw new InvalidDataException("Invalid emitter phase/index.");
        _ = IconRecolorRecipe.ParseColor(BirthColor); _ = IconRecolorRecipe.ParseColor(MidColor); _ = IconRecolorRecipe.ParseColor(DeathColor);
        foreach (double value in new[] { Intensity, EmissionRateMultiplier, SizeMultiplier, LifetimeMultiplier, SpeedMultiplier })
            if (!double.IsFinite(value) || value < 0 || value > 8) throw new InvalidDataException("Emitter multipliers must be finite and in [0,8].");
    }
}

public sealed record IconRecolorRecipe
{
    public const string CurrentAlgorithm = "hsl-masked-tint-v1";
    public string Algorithm { get; init; } = CurrentAlgorithm;
    public required string SourcePath { get; init; }
    public required string TargetColor { get; init; }
    public double Strength { get; init; } = 1;
    public double SaturationMultiplier { get; init; } = 1;
    public double LightnessMultiplier { get; init; } = 1;
    public bool PreserveNeutralPixels { get; init; } = true;
    public double NeutralSaturationThreshold { get; init; } = 0.08;
    // Inclusive hue mask in degrees; min > max crosses zero. [0,360] selects every hue.
    public double HueMin { get; init; }
    public double HueMax { get; init; } = 360;
    public bool PreserveAlpha { get; init; } = true;

    public void Validate()
    {
        if (Algorithm != CurrentAlgorithm || !Regex.IsMatch(SourcePath, @"^Interface\\Icons\\[A-Za-z0-9_.-]+$") || SourcePath.Contains("..", StringComparison.Ordinal) || !PreserveAlpha)
            throw new InvalidDataException("Invalid icon algorithm, source path or alpha policy.");
        _ = ParseColor(TargetColor);
        Range(Strength, 1); Range(SaturationMultiplier, 3); Range(LightnessMultiplier, 3);
        Range(NeutralSaturationThreshold, 1); Range(HueMin, 360); Range(HueMax, 360);
    }

    public static uint ParseColor(string color) => color is not null && Regex.IsMatch(color, "^#[0-9a-fA-F]{6}$")
        ? uint.Parse(color.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture)
        : throw new InvalidDataException("Colors must be #RRGGBB.");

    private static void Range(double value, double max)
    {
        if (!double.IsFinite(value) || value < 0 || value > max) throw new InvalidDataException($"Icon setting must be finite and in [0,{max}].");
    }
}

public static class SpellPresentationJson
{
    public static JsonSerializerOptions Options { get; } = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };
}
