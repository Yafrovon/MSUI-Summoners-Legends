using System.Text.Json;
using ScrollsAndSlots.Game.Core;

internal static class ContentAudit
{
    public static int Run(string root, string? output)
    {
        GameContent content = GameContentLoader.Load(root);
        var inventoryIcons = JsonSerializer.Deserialize<ItemIconCatalogue>(File.ReadAllText(Path.Combine(root,"visuals","item-icons.json")), new JsonSerializerOptions { PropertyNameCaseInsensitive=true })!; inventoryIcons.Validate();
        var visuals = content.Families.Values.SelectMany(x => x.Members).Select(x => x.Visual)
            .Concat(content.Zones.Values.SelectMany(x => x.Stages).SelectMany(x => x.EnemyRoster ?? []).Select(x => x.Visual))
            .Concat(content.Activities.Activities.Select(x => x.BossVisual));
        string json = JsonSerializer.Serialize(new
        {
            contentFingerprint = content.Fingerprint,
            families = content.Families.Count,
            members = content.Families.Values.Sum(x => x.Members.Count),
            chapters = content.Zones.Values.Count(x => x.Enabled), stages = content.Zones.Values.Where(x => x.Enabled).Sum(x => x.Stages.Count),
            activities = content.Activities.Activities.Count, dungeonFloors = content.DungeonEncounters.Floors.Count,
            models = visuals.Where(x => x?.AssetId is not null).Select(x => x!.AssetId!).Distinct().Order().ToArray(),
            items = content.Items.Keys.Order().ToArray(),
            itemDisplays = content.Items.Values.OrderBy(x => x.Id).Select(x => new { id = x.Id, displayId = x.Visual?.DisplayId ?? 0 }).ToArray(),
            appearances = content.PlayerAppearance.Characters.Select(x => new { x.Race, x.Sex }).ToArray(),
            appearanceFingerprint = content.PlayerAppearance.SourceFingerprint,
            icons = content.SpellPresentation.Variants.Select(x => new { id = "textures/spells/" + x.Id, hash = x.RecipeHash() }).ToArray(),
            spells = content.SpellPresentation.Variants.Select(x => x.SourceSpellId).Concat(content.DungeonEncounters.Kits.Values.SelectMany(x => x.Skills).Select(x => x.SourceSpellId))
                .Concat(content.Raids.Kit.Skills.Concat([content.Raids.Roar, content.Raids.Transition]).Select(x => x.SourceSpellId)).Distinct().Order().ToArray(),
            regions = content.Zones.Values.Where(x => x.Enabled).Select(x => x.Id).Concat(content.Activities.Activities.Select(x => x.Scene!.RegionId)).Distinct().Order().ToArray(),
            refugePack = content.Refuge.SourcePack, refugeProps = content.Refuge.Props.Select(x => new { pack = x.PackId ?? content.Refuge.SourcePack, id = x.AssetId }).ToArray(),
            inventoryIcons = content.Items.Keys.Concat(inventoryIcons.Materials.Select(x => x.Id)).Select(id => "textures/items/"+id).ToArray()
        }, new JsonSerializerOptions { WriteIndented = true });
        if (output is not null) File.WriteAllText(Path.GetFullPath(output), json + Environment.NewLine);
        Console.WriteLine($"Content valid: {content.Families.Count} families, {content.Zones.Values.Count(x => x.Enabled)} chapters, {content.Activities.Activities.Count} activities, {content.DungeonEncounters.Floors.Count} dungeon floors.");
        return 0;
    }
}
