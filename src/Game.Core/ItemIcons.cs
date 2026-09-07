namespace ScrollsAndSlots.Game.Core;

public sealed record ItemIconBinding(string Id, string DisplayName, string SourcePath, string Provenance);
public sealed record ItemIconCatalogue
{
    public int SchemaVersion { get; init; }
    public IReadOnlyList<ItemIconBinding> Materials { get; init; } = [];
    public void Validate()
    {
        if (SchemaVersion != 1 || Materials.Select(x => x.Id).Distinct().Count() != Materials.Count ||
            Materials.Any(x => string.IsNullOrWhiteSpace(x.Id) || x.Id.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-') ||
                string.IsNullOrWhiteSpace(x.DisplayName) || string.IsNullOrWhiteSpace(x.Provenance) ||
                !x.SourcePath.StartsWith(@"Interface\Icons\", StringComparison.OrdinalIgnoreCase) ||
                !x.SourcePath.EndsWith(".blp", StringComparison.OrdinalIgnoreCase) || x.SourcePath.Contains("..")))
            throw new InvalidDataException("Invalid inventory icon bindings.");
    }
}
