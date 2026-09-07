namespace ScrollsAndSlots.Game.Core;

public static class HomeActions
{
    public static PlayerProfile Travel(PlayerProfile profile, GameContent content, string zoneId)
    {
        if (profile.ActiveEncounter is not null) throw new InvalidOperationException("Finish the encounter before traveling.");
        ZoneDefinition zone = content.Zone(zoneId);
        if (!zone.Enabled || !zone.IsHome || !new CampaignProgress(profile.ClearedStages).CanEnter(content, zoneId, GameDifficulty.Normal, 1))
            throw new InvalidOperationException("This refuge is not unlocked.");
        PlayerProfile result = profile with { HomeZoneId = zoneId };
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits);
        return result;
    }
}
