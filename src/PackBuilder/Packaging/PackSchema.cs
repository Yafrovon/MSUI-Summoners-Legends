using System.Text.Json.Nodes;

namespace ScrollsAndSlots.PackBuilder.Packaging;

public static class PackSchema
{
    public const int RecipeVersion = 1;
    public const int ManifestVersion = 1;
    public const string Generator = "scrolls-and-slots-packbuilder/0.1";
    public const string OwnershipMarkerFileName = ".scrolls-and-slots-pack";
    public const string OwnershipMarkerContents = "scrolls-and-slots-packbuilder-v1\n";
}

public sealed record PackSource
{
    public required string Client { get; init; }
    public required string Era { get; init; }
    public required string Build { get; init; }
    public string? Locale { get; init; }
    public string? Fingerprint { get; init; }
}

public sealed record PackRecipe
{
    public int SchemaVersion { get; init; }
    public required string PackVersion { get; init; }
    public required PackSource Source { get; init; }
    public IReadOnlyList<RecipeAsset> Assets { get; init; } = [];
    public IReadOnlyList<RecipeRecolorSet> RecolorSets { get; init; } = [];
}

public sealed record RecipeAsset
{
    public required string Id { get; init; }
    public required string Kind { get; init; }
    public required string Source { get; init; }
    public required string MediaType { get; init; }
    public IReadOnlyList<string> DependsOn { get; init; } = [];
    public JsonObject? Metadata { get; init; }
}

public sealed record RecipeRecolorSet
{
    public required string IdPrefix { get; init; }
    public required string Source { get; init; }
    public JsonObject? Metadata { get; init; }
    public IReadOnlyDictionary<string, string>? Palette { get; init; }
}

public sealed record PackManifestPayload
{
    public int SchemaVersion { get; init; }
    public required string PackVersion { get; init; }
    public required string Generator { get; init; }
    public required PackSource Source { get; init; }
    public required IReadOnlyList<ManifestAsset> Assets { get; init; }
}

public sealed record PackManifest
{
    public int SchemaVersion { get; init; }
    public required string PackVersion { get; init; }
    public required string Generator { get; init; }
    public required PackSource Source { get; init; }
    public required string ContentId { get; init; }
    public required IReadOnlyList<ManifestAsset> Assets { get; init; }

    public PackManifestPayload ToPayload() => new()
    {
        SchemaVersion = SchemaVersion,
        PackVersion = PackVersion,
        Generator = Generator,
        Source = Source,
        Assets = Assets,
    };
}

public sealed record ManifestAsset
{
    public required string Id { get; init; }
    public required string Kind { get; init; }
    public required string MediaType { get; init; }
    public required string ObjectPath { get; init; }
    public required string Sha256 { get; init; }
    public long Size { get; init; }
    public IReadOnlyList<string> DependsOn { get; init; } = [];
    public JsonObject? Metadata { get; init; }
}
