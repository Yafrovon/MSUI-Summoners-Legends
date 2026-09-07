using System.Text.Json;
using ScrollsAndSlots.Game.Core;

/// <summary>Bounded fresh-profile progression estimate, without granting gear, XP or clears.</summary>
internal static class EarlyGearPacingAudit
{
    public static int Run(string root, string? output)
    {
        GameContent content = GameContentLoader.Load(root);
        var timing = new PresentationTiming(content, root);
        var reports = new List<object>();
        foreach (ulong seed in new ulong[] { 71, 172, 273 })
        {
            PlayerProfile profile = ProfileActions.NewGame(content, "early-gear-audit", seed);
            int runs = 0, losses = 0, farmRuns = 0;
            double combatSeconds = 0, combatSeconds3 = 0;
            var cleared = new List<(string Zone, int Stage, double Rate)>();
            var milestones = new List<object>();
            foreach (string zoneId in new[] { "elwynn-northshire", "elwynn-forest", "westfall", "redridge-mountains", "duskwood" })
            {
                foreach (StageDefinition stage in content.Zone(zoneId).Stages)
                {
                    bool won = false;
                    while (!won && runs < 1500)
                    {
                        var result = Fight(zoneId, stage.Number);
                        won = result.Battle.Victory;
                        if (won) cleared.Add((zoneId, stage.Number, result.ExperiencePerParticipant / Math.Max(1, timing.Estimate(result.Battle))));
                        else if (cleared.Count > 0)
                        {
                            var farm = cleared.MaxBy(x => x.Rate);
                            for (int i = 0; i < 10 && runs < 1500; i++) { Fight(farm.Zone, farm.Stage); farmRuns++; }
                        }
                        else break;
                    }
                    if (!won) break;
                }
                milestones.Add(new { zoneId, completed = profile.ClearedStages.Any(x => x.ZoneId == zoneId && x.StageNumber == content.Zone(zoneId).Stages.Count), runs, hoursAt1x = Math.Round((combatSeconds + runs * 2) / 3600, 2), hoursAt3x = Math.Round((combatSeconds3 + runs * 2) / 3600, 2), levels = profile.Summons.Select(x => x.Level).ToArray() });
                if (runs >= 1500) break;
            }
            reports.Add(new { seed, unlocked = GearProgression.CanAcquire(profile, content, GearSlot.Head), runs, losses, farmRuns, milestones });

            StageRewardTransaction Fight(string zone, int stage)
            {
                var result = ProfileActions.FightStage(profile, content, zone, GameDifficulty.Normal, stage);
                profile = result.Profile; runs++; combatSeconds += timing.Estimate(result.Battle); combatSeconds3 += timing.Estimate(result.Battle, 3);
                if (!result.Battle.Victory) losses++;
                if (result.Item is { } item)
                {
                    double bestGain = 0; PlayerProfile? best = null;
                    foreach (var summon in profile.Summons.Where(x => profile.Team.Contains(x.Id) && GearSystems.CanWear(content, x, item)))
                    {
                        if (profile.Gold < content.GearSystems.TransferGoldCost) continue;
                        var candidate = PlayerProfileRules.Equip(profile, content, summon.Id, item.Id, content.AlphaRules.Limits);
                        double gain = Score(candidate, summon.Id) - Score(profile, summon.Id);
                        if (gain > bestGain) { bestGain = gain; best = candidate; }
                    }
                    if (best is not null)
                    {
                        profile = best;
                        if (profile.Gold >= ProfileActions.UpgradeCost(item, 3, content)) profile = ProfileActions.Upgrade(profile, content, item.Id, 3);
                    }
                    foreach (var spare in profile.Inventory.Where(x => PlayerProfileRules.EquipmentOwner(profile, x.Id) is null).ToArray())
                        profile = ProfileActions.Sell(profile, content, spare.Id);
                }
                return result;
            }
            double Score(PlayerProfile candidate, string id)
            {
                var stats = ProfileActions.Unit(candidate, content, id).Stats;
                return stats.MaxHealth / 10.0 + stats.Attack * 2 + stats.Defense + stats.Speed * 3;
            }
        }
        string json = JsonSerializer.Serialize(new { contentFingerprint = content.Fingerprint,
            calibratedSkills = timing.CalibratedSkills, assumptions = "Three original starters; Normal Northshire through the southern campaign branch to Duskwood; no injected resources, recruitment, feeding or awakening. On defeat farm the best previously won XP/time stage ten times. Equip beneficial legal drops, upgrade new equipment to +3 when affordable, sell spares. Combat timing uses per-skill runtime calibration, with representative 8 m approach/return for unmeasured NPC actions, plus 2s per result. Excludes human decisions, UI management and exploration. Bounded at 1500 battles per seed; this is not measured playtime.", reports }, new JsonSerializerOptions { WriteIndented = true });
        if (output is not null) File.WriteAllText(Path.GetFullPath(output), json + Environment.NewLine);
        Console.WriteLine(json); return 0;
    }
}
