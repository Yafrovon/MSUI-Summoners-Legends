namespace ScrollsAndSlots.Game.Core;

public static class CampaignPresentation
{
    /// <summary>Home identity/save progress stays stable; a stage may load a different world region.</summary>
    public static ZoneDefinition Scene(ZoneDefinition chapter, int stageNumber)
    {
        StageDefinition stage = chapter.Stages.Single(x => x.Number == stageNumber);
        if (stage.Backdrop is not { } backdrop) return chapter;
        const string prefix = "data/vanilla/regions/";
        if (backdrop.AssetId is null || !backdrop.AssetId.StartsWith(prefix, StringComparison.Ordinal)) return chapter;
        string region = backdrop.AssetId[prefix.Length..];
        if (region.Contains('/') || region.Contains('\\') || region.Contains("..")) throw new InvalidDataException("Invalid campaign region.");
        return chapter with { Id = region, Hub = backdrop, IsHome = false };
    }
}
