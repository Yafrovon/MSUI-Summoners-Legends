namespace ScrollsAndSlots.Game.Core;

/// <summary>Shared acquisition gates. Previously owned gear remains usable.</summary>
public static class GearProgression
{
    public static bool CanAcquire(PlayerProfile profile, GameContent content, GearSlot slot)
    {
        int tier = content.AlphaRules.GearSlotUnlockTiers.GetValueOrDefault(slot, 1);
        if (tier <= 1) return true;
        var progress = new CampaignProgress(profile.ClearedStages);
        return content.Zones.Values.Any(zone => zone.Enabled && zone.ProgressionTier >= tier &&
            progress.CanEnter(content, zone.Id, GameDifficulty.Normal, zone.Stages[0].Number));
    }
    public static string UnlockHint(GameContent content, GearSlot slot)
    {
        int tier = content.AlphaRules.GearSlotUnlockTiers.GetValueOrDefault(slot, 1);
        string[] parents = content.Zones.Values.Where(z => z.ProgressionTier == tier)
            .SelectMany(z => z.Prerequisites ?? []).Distinct().Select(id => content.Zone(id).DisplayName).ToArray();
        return parents.Length == 1 ? $"Complete {parents[0]} to unlock {slot}." : $"{slot} unlocks when a tier {tier} chapter opens.";
    }
    public static IReadOnlyList<ItemDefinition> AvailableItems(PlayerProfile profile, GameContent content) =>
        content.Items.Values.Where(item => CanAcquire(profile, content, item.Slot) && EquipmentLoot.Unlocked(profile, content, item)).OrderBy(item => item.Id, StringComparer.Ordinal).ToArray();
}
