namespace ScrollsAndSlots.Game.Core;

public enum AutoTargetPriority { LowestHealth, Boss, Support }
public sealed record BattleCommand(bool Auto, string? ActorId = null, string? SkillId = null, string? TargetId = null, AutoTargetPriority Priority = AutoTargetPriority.LowestHealth);
public sealed record ActiveEncounter
{
    public required string Id { get; init; }
    public required string ContentFingerprint { get; init; }
    public required string ProfileFingerprint { get; init; }
    public string? ZoneId { get; init; }
    public string? ActivityId { get; init; }
    public GameDifficulty Difficulty { get; init; }
    public int Floor { get; init; }
    public ulong Seed { get; init; }
    public DateTimeOffset StartedAt { get; init; }
    public IReadOnlyList<BattleCommand> Commands { get; init; } = [];
    public CoopRun? Coop { get; init; }
    public IReadOnlyList<string> WorldBossRoster { get; init; } = [];
}
public sealed record EncounterOutcome(string EncounterId, string Name, BattleResult Battle, long Gold, long ExperiencePerParticipant,
    ItemInstance? Item, IReadOnlyDictionary<string, long> Materials, long Score)
{
    public WorldBossReport? WorldBoss { get; init; }
    public long SummonerExperience { get; init; }
    public int SummonerLevelBefore { get; init; }
}

/// <summary>Reserve the seed on entry, persist each chosen action, and settle rewards once. All mutations are pure.</summary>
public static class EncounterActions
{
    public static PlayerProfile Begin(PlayerProfile profile, GameContent content, string? activityId, string? zoneId,
        GameDifficulty difficulty, int floor, DateTimeOffset now, IReadOnlyList<string>? worldBossRoster = null)
    {
        PlayerProfileRules.Validate(profile, content, content.AlphaRules.Limits);
        if (profile.ActiveEncounter is not null) throw new InvalidOperationException("Finish or abandon the active encounter first.");
        if (profile.Team.Count == 0 && worldBossRoster is null) throw new InvalidOperationException("Select an active battle team.");
        if (!Enum.IsDefined(difficulty)) throw new InvalidOperationException("Unknown difficulty.");
        bool gearDrop;
        if (activityId is null)
        {
            if (zoneId is null || !new CampaignProgress(profile.ClearedStages).CanEnter(content, zoneId, difficulty, floor)) throw new InvalidOperationException("Clear the previous stage and difficulty first.");
            gearDrop = true;
        }
        else
        {
            ActivityDefinition activity = ActivityService.Definition(content, activityId);
            string? entryReason = ActivityEntryReason(profile, activity);
            if (entryReason is not null) throw new InvalidOperationException(entryReason);
            if (activity.Kind == ActivityKind.Arena) profile = ArenaRewards.Rollover(profile, now);
            if (activity.Kind == ActivityKind.WorldBoss) WorldBossService.ValidateRoster(profile, content, worldBossRoster ?? []);
            else if (worldBossRoster is not null) throw new InvalidOperationException("Only world boss expeditions accept a broad roster.");
            if (profile.Team.Count > activity.TeamSize || floor < 1 || floor > activity.Floors ||
                activity.UniqueMembers && profile.Team.Select(id => profile.Summons.Single(x => x.Id == id).MemberId).Distinct().Count() != profile.Team.Count)
                throw new InvalidOperationException($"This activity requires at most {activity.TeamSize} summons and its listed duplicate/floor rules.");
            if (activity.Kind == ActivityKind.Arena && profile.Team.Count != 4) throw new InvalidOperationException("Arena requires four active summons.");
            if (activity.Kind == ActivityKind.Tower && difficulty == GameDifficulty.Heroic || activity.Kind != ActivityKind.Tower && difficulty != GameDifficulty.Normal)
                throw new InvalidOperationException("This activity uses its listed tiers; this difficulty is unavailable.");
            if (activity.PrerequisiteZone is { } prerequisite && !profile.ClearedStages.Contains(new ClearedStage(prerequisite, GameDifficulty.Normal, content.Zone(prerequisite).Stages.Max(x => x.Number))))
                throw new InvalidOperationException("Clear the required chapter first.");
            string progressKey = ActivityService.ProgressKey(activity, difficulty, now);
            if (activity.Kind is not (ActivityKind.Arena or ActivityKind.WorldBoss) && floor > profile.ActivityProgress.HighestFloors.GetValueOrDefault(progressKey) + 1)
                throw new InvalidOperationException("Clear the previous floor first.");
            gearDrop = activity.GearDrop;
        }
        if (gearDrop && profile.Inventory.Count >= content.AlphaRules.Limits.GearItems) throw new InvalidOperationException("Make room for the gear reward before entry.");
        PlayerProfile reserved = profile with { NextSeed = checked(profile.NextSeed + 1), LastEncounter = null };
        var run = new ActiveEncounter { Id = $"{profile.ProfileId}-encounter-{profile.NextSeed:x16}", Seed = profile.NextSeed,
            ContentFingerprint = content.Fingerprint, ProfileFingerprint = ProfileSaveService.GameplayFingerprint(reserved),
            ActivityId = activityId, ZoneId = zoneId, Difficulty = difficulty, Floor = floor, StartedAt = now, WorldBossRoster = worldBossRoster?.ToArray() ?? [] };
        PlayerProfile result = reserved with { ActiveEncounter = run };
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits); return result;
    }

    public static string? ActivityEntryReason(PlayerProfile profile, ActivityDefinition activity)
    {
        if (profile.Team.Count == 0) return "Choose your battle team first.";
        return profile.Team.Any(id => profile.Summons.Single(x => x.Id == id).Level < activity.MinimumTeamLevel)
            ? $"Every team member must reach level {activity.MinimumTeamLevel} to enter {activity.DisplayName}." : null;
    }

    public static void ValidateActive(PlayerProfile profile)
    {
        if (profile.ActiveEncounter is not { } run) return;
        if (string.IsNullOrWhiteSpace(run.Id) || run.Floor < 1 || run.Commands is null || run.WorldBossRoster is null || run.Commands.Count > 10000 || run.Commands.Any(x => x is null || !x.Auto && (string.IsNullOrWhiteSpace(x.ActorId) || string.IsNullOrWhiteSpace(x.SkillId) || string.IsNullOrWhiteSpace(x.TargetId))) ||
            run.Seed == ulong.MaxValue || profile.NextSeed != run.Seed + 1 || (run.ActivityId is null) == (run.ZoneId is null) ||
            string.IsNullOrWhiteSpace(run.ContentFingerprint) || run.ProfileFingerprint != ProfileSaveService.GameplayFingerprint(profile))
            throw new InvalidDataException("An active encounter's locked profile or replay data changed.");
    }

    public static BattleSession Replay(PlayerProfile profile, GameContent content)
    {
        ActiveEncounter run = profile.ActiveEncounter ?? throw new InvalidOperationException("No active encounter.");
        ValidateActive(profile);
        if (run.ContentFingerprint != content.Fingerprint) throw new InvalidOperationException("Content changed since this encounter began. Abandon it before starting a new encounter.");
        if (run.WorldBossRoster.Count > 0) throw new InvalidOperationException("World boss expeditions use their contribution report.");
        BattleSession session = ActivityService.CreateSession(profile, content, run);
        foreach (BattleCommand command in run.Commands)
        {
            AdvanceOpponents(session, Controlled(profile));
            if (session.Finished) throw new InvalidDataException("Replay contains actions after the encounter ended.");
            Execute(session, Controlled(profile), command);
        }
        AdvanceOpponents(session, Controlled(profile));
        return session;
    }

    public static PlayerProfile Step(PlayerProfile profile, GameContent content, BattleCommand command)
    {
        if (profile.ActiveEncounter?.WorldBossRoster.Count > 0) return WorldBossService.Settle(profile, content);
        BattleSession session = Replay(profile, content);
        if (session.Finished) return Settle(profile, content, session.Result());
        Execute(session, Controlled(profile), command);
        PlayerProfile changed = profile with { ActiveEncounter = profile.ActiveEncounter! with { Commands = [.. profile.ActiveEncounter!.Commands, command] } };
        AdvanceOpponents(session, Controlled(profile));
        if (session.Finished) return Settle(changed, content, session.Result());
        PlayerProfileRules.Validate(changed, content, content.AlphaRules.Limits); return changed;
    }

    public static PlayerProfile ResolveAuto(PlayerProfile profile, GameContent content)
    {
        if (profile.ActiveEncounter?.WorldBossRoster.Count > 0) return WorldBossService.Settle(profile, content);
        BattleSession session = Replay(profile, content);
        var commands = profile.ActiveEncounter!.Commands.ToList();
        while (!session.Finished)
        {
            commands.Add(new BattleCommand(true)); session.AutoStep(); AdvanceOpponents(session, Controlled(profile));
        }
        return Settle(profile with { ActiveEncounter = profile.ActiveEncounter with { Commands = commands } }, content, session.Result());
    }

    public static PlayerProfile Abandon(PlayerProfile profile, GameContent content)
    {
        ActiveEncounter run = profile.ActiveEncounter ?? throw new InvalidOperationException("No active encounter.");
        PlayerProfile result = profile with { ActiveEncounter = null, LastEncounter = new EncounterOutcome(run.Id, "Abandoned encounter", new BattleResult(false, 0, 0, run.Seed, []), 0, 0, null, new Dictionary<string, long>(), 0) };
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits); return result;
    }

    private static IReadOnlyList<string> Controlled(PlayerProfile profile) => profile.ActiveEncounter?.Coop is { } coop ? CooperativeRaids.HumanFighters(coop) : profile.Team;

    private static void Execute(BattleSession session, IReadOnlyList<string> controlled, BattleCommand command)
    {
        if (command.Auto) { session.AutoStep(command.Priority); return; }
        if (command.ActorId is null || command.SkillId is null || command.TargetId is null || !controlled.Contains(command.ActorId)) throw new InvalidOperationException("Choose your active summon's skill and valid target.");
        session.Act(command.ActorId, command.SkillId, command.TargetId);
    }

    private static void AdvanceOpponents(BattleSession session, IReadOnlyList<string> controlled)
    {
        while (!session.Finished)
        {
            IReadOnlyList<BattleChoice> choices = session.Choices();
            if (session.Finished || choices.Count == 0 || controlled.Contains(choices[0].ActorId) && session.IsPlayerControlled(choices[0].ActorId)) return;
            session.AutoStep();
        }
    }

    private static PlayerProfile Settle(PlayerProfile profile, GameContent content, BattleResult battle)
    {
        ActiveEncounter run = profile.ActiveEncounter ?? throw new InvalidOperationException("Rewards already settled.");
        ActivityDefinition? activity = run.ActivityId is null ? null : ActivityService.Definition(content, run.ActivityId);
        long gold = 0, experience = 0, score = battle.Events.Where(x => x.ActorSide == 0 && x.TargetSide == 1 && x.Damage > 0).Sum(x => (long)x.Damage);
        ItemInstance? item = null;
        var rewardMaterials = new Dictionary<string, long>();
        PlayerProfile result = profile with { ActiveEncounter = null };
        if (battle.Victory)
        {
            gold = activity?.GoldReward ?? checked(content.AlphaRules.StageGoldBase + run.Floor * content.AlphaRules.StageGoldPerStage);
            experience = (activity?.ExperienceReward ?? checked(content.AlphaRules.StageExperienceBase + run.Floor * content.AlphaRules.StageExperiencePerStage)) / profile.Team.Count;
            if (activity is null)
            {
                ZoneDefinition zone = content.Zone(run.ZoneId!); StageDefinition stage = zone.Stages.Single(x => x.Number == run.Floor);
                var rewards = CampaignRewards.For(content, zone, stage, run.Difficulty); gold = rewards.Gold; experience = rewards.SharedExperience / profile.Team.Count;
                item = LootGenerator.RollStageDrop(content, zone, stage, run.Difficulty, new DeterministicRng(run.Seed).NextUInt64());
                var progress = new CampaignProgress(profile.ClearedStages); progress.RecordVictory(content, zone.Id, run.Difficulty, run.Floor);
                result = result with { ClearedStages = progress.Cleared.ToArray() };
            }
            else
            {
                string key = ActivityService.ProgressKey(activity, run.Difficulty, run.StartedAt);
                var floors = profile.ActivityProgress.HighestFloors.ToDictionary(x => x.Key, x => x.Value);
                bool first = run.Floor > floors.GetValueOrDefault(key);
                floors[key] = Math.Max(run.Floor, floors.GetValueOrDefault(key));
                if (activity.Kind == ActivityKind.Tower && !first) { gold = 0; experience = 0; }
                if (activity.MaterialReward is not null && (activity.Kind != ActivityKind.Tower || first)) rewardMaterials[activity.MaterialReward] = activity.MaterialCount;
                if (activity.Kind == ActivityKind.Tower && first && run.Floor % 10 == 0) rewardMaterials["mystical-scroll"] = 1;
                if (activity.GearDrop)
                {
                    var random = new DeterministicRng(SeedMixer.Mix(run.Seed, 941));
                    ItemDefinition[] definitions = EquipmentLoot.Activity(profile, content, activity, run.Floor).ToArray();
                    ItemDefinition definition = definitions[random.NextInt(definitions.Length)];
                    int min = Math.Clamp(1 + run.Floor / 2, 1, 5);
                    item = GearSystems.AddRollProperties(ItemRoller.Roll(definition, random.NextInt(min, Math.Min(6, min + 1) + 1), (ItemQuality)random.NextInt(1, 5), random.NextUInt64(), content.GearRules), content,
                        activity.GearSets.Count == 0 ? null : activity.GearSets[random.NextInt(activity.GearSets.Count)]);
                }
                result = result with { ActivityProgress = result.ActivityProgress with { HighestFloors = floors } };
            }
        }
        if (activity?.Kind == ActivityKind.Arena)
        {
            int rating = Math.Max(0, profile.ActivityProgress.ArenaRating + (battle.Victory ? content.Activities.ArenaRatingWin : -content.Activities.ArenaRatingLoss));
            string week = profile.ActivityProgress.ArenaWeek ?? ActivityService.Week(run.StartedAt);
            int peak = Math.Max(profile.ActivityProgress.WeeklyPeakRating, rating);
            result = result with { ActivityProgress = result.ActivityProgress with { ArenaRating = rating, ArenaWeek = week, WeeklyPeakRating = peak,
                ArenaWins = checked(profile.ActivityProgress.ArenaWins + (battle.Victory ? 1 : 0)), ArenaLosses = checked(profile.ActivityProgress.ArenaLosses + (battle.Victory ? 0 : 1)) } };
        }
        if (activity?.Kind == ActivityKind.WorldBoss)
        {
            var scores = profile.ActivityProgress.BestScores.ToDictionary(x => x.Key, x => x.Value); scores[activity.Id] = Math.Max(score, scores.GetValueOrDefault(activity.Id));
            result = result with { ActivityProgress = result.ActivityProgress with { BestScores = scores } };
        }
        if (battle.Victory && (gold > 0 || experience > 0 || rewardMaterials.Count > 0))
            rewardMaterials["aether-shard"] = activity is null ? 1 + (int)run.Difficulty
                : activity.Kind == ActivityKind.Raid ? 8 + run.Floor * 2
                : activity.Kind == ActivityKind.Arena ? 3 : 2 + run.Floor / 3;
        long summonerXp = battle.Victory && (gold > 0 || experience > 0 || rewardMaterials.Count > 0)
            ? activity is null ? SummonerJourney.CampaignExperience(content.Zone(run.ZoneId!), run.Difficulty, run.Floor)
                : (80 + run.Floor * 12L) * (activity.Kind == ActivityKind.Raid ? 2 : 1) : 0;
        if (summonerXp > 0) result = SummonerJourney.Award(result, profile, content, summonerXp);
        var materials = result.Materials.ToDictionary(x => x.Key, x => x.Value);
        foreach (var reward in rewardMaterials) materials[reward.Key] = checked(materials.GetValueOrDefault(reward.Key) + reward.Value);
        if (item is not null) item = item with { Id = $"{profile.ProfileId}-drop-{run.Seed:x16}" };
        result = result with { Gold = checked(profile.Gold + gold), Materials = materials,
            Inventory = item is null ? profile.Inventory : [.. profile.Inventory, item],
            Summons = profile.Summons.Select(x => profile.Team.Contains(x.Id) ? ProfileActions.AddExperience(x, experience, content.AlphaRules) : x).ToArray(),
            LastEncounter = new EncounterOutcome(run.Id, activity?.DisplayName ?? content.Zone(run.ZoneId!).DisplayName, battle, gold, experience, item, rewardMaterials, score) { SummonerExperience = SummonerJourney.Experience(result, content) - SummonerJourney.Experience(profile, content), SummonerLevelBefore = SummonerJourney.Level(profile, content) } };
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits); return result;
    }
}
