namespace ScrollsAndSlots.Game.Core;

public static class CampaignRewards
{
    public static (long Gold, long SharedExperience) For(GameContent content, ZoneDefinition zone, StageDefinition stage, GameDifficulty difficulty)
    {
        AlphaRuleSet rules = content.AlphaRules;
        double goldMultiplier = difficulty == GameDifficulty.Heroic ? rules.HeroicGoldMultiplier : difficulty == GameDifficulty.Hard ? rules.HardGoldMultiplier : 1;
        double xpMultiplier = difficulty == GameDifficulty.Heroic ? rules.HeroicExperienceMultiplier : difficulty == GameDifficulty.Hard ? rules.HardExperienceMultiplier : 1;
        return (checked((long)Math.Round((rules.StageGoldBase + stage.Number * rules.StageGoldPerStage + (zone.ProgressionTier - 1) * rules.StageGoldPerTier) * goldMultiplier)),
            checked((long)Math.Round((rules.StageExperienceBase + stage.Number * rules.StageExperiencePerStage + (zone.ProgressionTier - 1) * rules.StageExperiencePerTier) * xpMultiplier)));
    }
}
