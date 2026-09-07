namespace ScrollsAndSlots.Game.Core;

/// <summary>Source provenance and acquisition rules; source level never gates equipping or sets item power.</summary>
public sealed record EquipmentAcquisition
{
    public string? SourceSetName { get; init; }
    public string? SourceTier { get; init; }
    public int SourceLevel { get; init; }
    public IReadOnlyList<int> SourceMaps { get; init; } = [];
    public IReadOnlyList<string> ScenarioZones { get; init; } = [];
    public IReadOnlyList<string> Activities { get; init; } = [];
    public int MinimumFloor { get; init; } = 1;
    public int MaximumFloor { get; init; } = 10;
}

public static class EquipmentLoot
{
    public static void Validate(GameContent content)
    {
        foreach (var item in content.Items.Values)
        {
            if (item.GearSetId is { } set && !content.GearSystems.Sets.Any(x => x.Id == set))
                throw new InvalidDataException("Unknown source gear set: " + item.Id);
            if (item.Acquisition is not { } a) continue;
            if (a.SourceLevel < 0 || a.MinimumFloor < 1 || a.MaximumFloor < a.MinimumFloor || a.MaximumFloor > 10 ||
                (a.ScenarioZones.Count == 0 && a.Activities.Count == 0) || a.SourceMaps.Any(x => x < 0) || a.ScenarioZones.Any(x => !content.Zones.ContainsKey(x)) ||
                a.Activities.Any(x => !content.Activities.Activities.Any(y => y.Id == x)) ||
                a.SourceTier is { } tier && !new[] { "T0", "T0.5", "T1", "T2", "T2.5", "T3", "T4", "T5", "T6" }.Contains(tier))
                throw new InvalidDataException("Invalid equipment acquisition: " + item.Id);
        }
    }

    public static IReadOnlyList<ItemDefinition> Campaign(GameContent content, ZoneDefinition zone, GearSlot slot) =>
        content.Items.Values.Where(x => x.Slot == slot && x.Acquisition is { } a && a.ScenarioZones.Contains(zone.Id))
            .OrderBy(x => x.Id, StringComparer.Ordinal).ToArray();

    // Source appearance bands use ten floors; the five-floor raid maps to the same scale.
    private static int SourceFloor(ActivityDefinition activity, int floor) => activity.Kind == ActivityKind.Raid
        ? (int)Math.Ceiling(floor * 10d / activity.Floors) : floor;

    public static IReadOnlyList<ItemDefinition> Activity(PlayerProfile profile, GameContent content, ActivityDefinition activity, int floor)
    {
        int sourceFloor = SourceFloor(activity, floor);
        var eligible = content.Items.Values.Where(x => x.Acquisition is { } a && a.Activities.Contains(activity.Id) &&
            sourceFloor >= a.MinimumFloor && sourceFloor <= a.MaximumFloor && GearProgression.CanAcquire(profile, content, x.Slot))
            .OrderBy(x => x.Id, StringComparer.Ordinal).ToArray();
        var pool = (eligible.Length > 0 ? eligible : GearProgression.AvailableItems(profile, content)).ToList();
        if (activity.Kind == ActivityKind.Dungeon)
            foreach (string armor in new[] { "Cloth", "Leather", "Mail", "Plate" })
            foreach (GearSlot slot in RuneEquipment.Slots)
                if (!pool.Any(x => x.Slot == slot && x.Visual?.ArmorClass == armor))
                {
                    var fallback = content.Items.Values.Where(x => x.Slot == slot && x.Visual?.ArmorClass == armor && x.Acquisition is null)
                        .OrderBy(x => x.Id, StringComparer.Ordinal).FirstOrDefault()
                        ?? content.Items.Values.Where(x => x.Slot == slot && x.Visual?.ArmorClass == armor && x.Acquisition?.MinimumFloor <= sourceFloor)
                            .OrderBy(x => x.Id, StringComparer.Ordinal).First();
                    pool.Add(fallback);
                }
        return pool.OrderBy(x => x.Id, StringComparer.Ordinal).ToArray();
    }

    public static bool Unlocked(PlayerProfile profile, GameContent content, ItemDefinition item)
    {
        if (item.Acquisition is not { } a) return true;
        var progress = new CampaignProgress(profile.ClearedStages);
        return a.ScenarioZones.Any(id => content.Zones.TryGetValue(id,out var z) && progress.CanEnter(content,id,GameDifficulty.Normal,z.Stages[0].Number)) ||
            a.Activities.Any(id => profile.ActivityProgress.HighestFloors.Any(f => f.Key.StartsWith(id+"/",StringComparison.Ordinal) && SourceFloor(ActivityService.Definition(content,id), f.Value)>=a.MinimumFloor));
    }
}
