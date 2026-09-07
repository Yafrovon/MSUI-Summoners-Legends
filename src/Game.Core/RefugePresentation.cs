namespace ScrollsAndSlots.Game.Core;

public sealed record RefugeProp(string Id, string Name, string AssetId, string Service, string? UpgradeId, float X, float Z, float Scale) { public string? PackId { get; init; } }
public sealed record RefugePresentation
{
    public int SchemaVersion { get; init; }
    public required string Revision { get; init; }
    public required string SourcePack { get; init; }
    public IReadOnlyList<RefugeProp> Props { get; init; } = [];
    public void Validate(GameContent content)
    {
        if (SchemaVersion != 1 || string.IsNullOrWhiteSpace(Revision) || string.IsNullOrWhiteSpace(SourcePack) || SourcePack.Contains('/') || SourcePack.Contains('\\') || SourcePack.Contains("..") ||
            Props is null || Props.Count > 20 || Props.Select(x => x.Id).Distinct().Count() != Props.Count ||
            Props.Any(x => (x.PackId is { } pack && (string.IsNullOrWhiteSpace(pack) || pack.Contains('/') || pack.Contains('\\') || pack.Contains(".."))) || string.IsNullOrWhiteSpace(x.Id) || string.IsNullOrWhiteSpace(x.Name) || !x.AssetId.StartsWith("models/vanilla/", StringComparison.Ordinal) ||
                x.Service is not ("shrine" or "gear" or "services" or "activities" or "shop") || !float.IsFinite(x.X) || !float.IsFinite(x.Z) || Math.Abs(x.X) > 30 || Math.Abs(x.Z) > 30 ||
                !float.IsFinite(x.Scale) || x.Scale is <= 0 or > 4 || x.UpgradeId is not null && content.AccountRules.Upgrades.All(u => u.Id != x.UpgradeId)))
            throw new InvalidDataException("Invalid refuge presentation.");
    }
}
