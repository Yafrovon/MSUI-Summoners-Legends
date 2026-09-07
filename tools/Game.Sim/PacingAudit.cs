using System.Text.Json;
using ScrollsAndSlots.Game.Core;

internal static class PacingAudit
{
    public static int Run(string root, string? output)
    {
        GameContent content = GameContentLoader.Load(root);
        var timing = new PresentationTiming(content, root);
        string[] members = ["human-female-warrior-earth", "dwarf-male-priest-light", "troll-male-hunter-earth", "gnome-female-mage-water", "tauren-male-shaman-water"];
        var rows = new List<object>(); double totalSeconds = 0, earnedGold = 0;
        int previousLevel = 1;
        foreach (int level in new[] { 20, 30, 40, 50, 60 })
        {
            int grade = Math.Max(3, (level + 9) / 10);
            var summons = members.Select((id, i) => OwnedSummonRules.Create(content, id, "pace-" + i) with
                { CurrentGrade = grade, Level = level, Awakened = level >= 30 }).ToArray();
            var profile = new PlayerProfile { ProfileId = "isolated-pacing-audit", Summons = summons, Team = summons.Select(x => x.Id).ToArray() };
            profile = AuthoredPartyGear.Equip(profile, content, grade, Math.Clamp((level / 10 - 1) * 3, 3, 12), 77621, accessories: level >= 40);
            var team = ProfileActions.Team(profile, content);
            (string Zone, int Stage, string Difficulty, double Seconds, double XpRate, double GoldRate) best = ("none", 0, "", 0, 0, 0);
            foreach (ZoneDefinition zone in content.Zones.Values.Where(x => x.Enabled))
            foreach (GameDifficulty difficulty in Enum.GetValues<GameDifficulty>())
            {
                StageDefinition stage = zone.Stages.Last(x => x.Kind == StageKind.Regular);
                double seconds = 0; bool won = true;
                for (ulong seed = 1; seed <= 3; seed++)
                {
                    BattleResult result = StageCombatSimulator.CreateSession(team, stage, content.Difficulty(difficulty), seed,
                        content.CombatRules with { MaximumTurns = 1500 }, content.Effects, content).RunAuto();
                    if (!result.Victory) { won = false; break; }
                    seconds += timing.Estimate(result, 3) + 2;
                }
                if (!won) continue;
                seconds /= 3;
                var rewards = CampaignRewards.For(content, zone, stage, difficulty);
                double xp = rewards.SharedExperience;
                double gold = rewards.Gold;
                // Selling surplus low-upgrade gear adds its expected raw sale value; no lucky high-grade summons assumed.
                double sale = Enumerable.Range(1, 20).Average(seed => LootGenerator.RollStageDrop(content, zone, stage, difficulty, (ulong)seed).Stars * content.AlphaRules.SaleGoldPerStar);
                if (xp / seconds > best.XpRate) best = (zone.Id, stage.Number, difficulty.ToString(), seconds, xp / seconds, (gold + sale) / seconds);
            }
            long xpNeeded = Enumerable.Range(previousLevel, level - previousLevel).Sum(l => content.AlphaRules.ExperienceToNextLevel(l)) * 5;
            double hours = xpNeeded / Math.Max(.001, best.XpRate) / 3600;
            totalSeconds += hours * 3600; earnedGold += hours * 3600 * best.GoldRate;
            rows.Add(new { fromLevel = previousLevel, toLevel = level, stars = grade, best.Zone, best.Stage, best.Difficulty, runSeconds = Math.Round(best.Seconds, 2),
                sharedXpPerHour = Math.Round(best.XpRate * 3600), xpNeeded, hours = Math.Round(hours, 2) });
            previousLevel = level;
        }
        SummonPool recruitment = content.SummoningRules.Pools.Single(x => x.Id == "recruitment");
        MaterialOffer offer = content.SummoningRules.Offers.Single(x => x.MaterialId == recruitment.MaterialId);
        double[] mass = [1, 2, 6, 24, 120, 720];
        double expectedMass = recruitment.Grades.Sum(x => mass[x.Grade - 1] * x.Weight) / recruitment.Grades.Sum(x => x.Weight);
        double recruitmentCount = (5 * mass[5] - 5 * mass[2]) / expectedMass;
        double fodderCost = recruitmentCount * (offer.GoldCost / (double)offer.Quantity + recruitment.GoldCost);
        // Conservative all-one-star merge cost; recruited two/three-stars make the actual bill smaller.
        long evolutionGold = Enumerable.Range(1, 5).Sum(g => (long)Math.Ceiling(5 * mass[5] / mass[g]) * content.AlphaRules.EvolutionGoldByGrade[g - 1]);
        double expectedFeedXp = recruitment.Grades.Sum(x => content.Training.FeedExperienceByGrade[x.Grade - 1] * (double)x.Weight) / recruitment.Grades.Sum(x => x.Weight);
        double expectedFeedGold = recruitment.GoldCost + offer.GoldCost / (double)offer.Quantity +
            recruitment.Grades.Sum(x => x.Grade * (double)x.Weight) / recruitment.Grades.Sum(x => x.Weight) * content.Training.FeedGoldPerGrade;
        double xpPerGold = expectedFeedXp / expectedFeedGold;
        double xpRequired = Enumerable.Range(1, 59).Sum(l => content.AlphaRules.ExperienceToNextLevel(l)) * 5.0;
        double farmHours = totalSeconds / 3600, xpPerHour = xpRequired / farmHours, goldPerHour = earnedGold / farmHours;
        double feedingHours = Math.Max(0, (xpRequired + (fodderCost + evolutionGold) * xpPerGold) / (xpPerHour + goldPerHour * xpPerGold));
        string json = JsonSerializer.Serialize(new { contentFingerprint = content.Fingerprint,
            calibratedSkills = timing.CalibratedSkills, assumptions = "Per-skill runtime calibration; unmeasured NPC actions use representative 8 m approach/return. Five low-grade staples, legal fixed gear, auto at 3x, 3 combat seeds per farming candidate, 2s result/entry allowance. Candidate chapters assumed unlocked. Each level band uses its endpoint strength: optimistic bound, not measured wall-clock playtime. No rested XP, quests, purchased boosts, or luck assumed. Gear and awakening acquisition time is additional.",
            xpHours = Math.Round(totalSeconds / 3600, 2), optimisticHoursWithSurplusGoldFeeding = Math.Round(feedingHours, 2), feedingAssumption = "Spends all surplus gold on expected recruitment fodder XP after evolution costs; ignores gear upgrade, awakening and manual management time. This is a lower-bound approximation, not measured playtime.", estimatedGoldDuringXp = Math.Round(earnedGold), recruitmentCount = Math.Ceiling(recruitmentCount),
            fodderPurchaseGold = Math.Ceiling(fodderCost), conservativeEvolutionGold = evolutionGold, bands = rows }, new JsonSerializerOptions { WriteIndented = true });
        if (output is not null) File.WriteAllText(Path.GetFullPath(output), json + Environment.NewLine);
        Console.WriteLine(json); return 0;
    }
}
