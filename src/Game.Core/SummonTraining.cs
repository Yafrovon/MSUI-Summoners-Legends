namespace ScrollsAndSlots.Game.Core;

public sealed record SkillGrowthStep(int DamagePercent = 0, int EffectChance = 0, int RecoveryPercent = 0, int CooldownReduction = 0);
public sealed record AwakeningGrowth(int HealthPercent, int AttackPercent, int DefensePercent, int Speed, int Accuracy, int Resistance, int CritRate);
public sealed record FusionIngredient(string MemberId, int Grade, int Level, bool Awakened);
public sealed record FusionRecipe(string Id, string DisplayName, string ResultMemberId, long GoldCost, IReadOnlyList<FusionIngredient> Ingredients);
public sealed record TrainingRules
{
    public int SchemaVersion { get; init; }
    public required string Revision { get; init; }
    public required string TuningNote { get; init; }
    public long FeedGoldPerGrade { get; init; } = 100;
    public IReadOnlyList<long> FeedExperienceByGrade { get; init; } = [1000, 5000, 15000, 50000, 150000, 450000];
    public IReadOnlyList<int> PiecesByNaturalGrade { get; init; } = [10, 20, 40, 50, 100];
    public IReadOnlyDictionary<string, IReadOnlyList<SkillGrowthStep>> Skills { get; init; } = new Dictionary<string, IReadOnlyList<SkillGrowthStep>>();
    public IReadOnlyDictionary<string, AwakeningGrowth> Awakenings { get; init; } = new Dictionary<string, AwakeningGrowth>();
    public IReadOnlyList<FusionRecipe> Fusions { get; init; } = [];

    public void Validate(GameContent content)
    {
        if (SchemaVersion != 1 || string.IsNullOrWhiteSpace(Revision) || string.IsNullOrWhiteSpace(TuningNote) || FeedGoldPerGrade < 0 ||
            FeedExperienceByGrade.Count != 6 || FeedExperienceByGrade.Any(x => x <= 0) || PiecesByNaturalGrade.Count != 5 || PiecesByNaturalGrade.Any(x => x <= 0))
            throw new InvalidDataException("Invalid training policy.");
        var skills = content.SkillKits.Values.SelectMany(x => x.Skills).ToDictionary(x => x.Id);
        foreach (var (id, steps) in Skills)
        {
            if (!skills.TryGetValue(id, out SkillDefinition? skill) || steps.Count > 10 || steps.Any(x => x.DamagePercent < 0 || x.EffectChance < 0 || x.RecoveryPercent < 0 || x.CooldownReduction < 0) ||
                steps.Sum(x => x.CooldownReduction) > skill.CooldownTurns || skill.Slot == 1 && steps.Any(x => x.CooldownReduction != 0))
                throw new InvalidDataException("Invalid skill-up track.");
        }
        if (skills.Keys.Any(id => !Skills.ContainsKey(id))) throw new InvalidDataException("Every skill needs an explicit skill-up track.");
        foreach (var (id, steps) in Skills)
        {
            SkillDefinition skill = skills[id]; int chance = 0, cooldown = skill.CooldownTurns;
            foreach (SkillGrowthStep step in steps)
            {
                bool meaningful = step.DamagePercent > 0 && skill.Damage is not null ||
                    step.RecoveryPercent > 0 && skill.Effects.Any(e => content.Effect(e.EffectId).Behavior is EffectBehavior.Heal or EffectBehavior.RecoveryOverTime) ||
                    step.CooldownReduction > 0 && cooldown >= step.CooldownReduction ||
                    step.EffectChance > 0 && skill.Effects.Any(e => Math.Min(e.ChancePercent, skill.UnawakenedEffectChance ?? e.ChancePercent) + chance < 100);
                if (!meaningful) throw new InvalidDataException("Ineffective skill-up step: " + id);
                chance += step.EffectChance; cooldown -= step.CooldownReduction;
            }
        }
        foreach (var (memberId, growth) in Awakenings)
        {
            OwnedSummonRules.Definition(content, memberId);
            if (new[] { growth.HealthPercent, growth.AttackPercent, growth.DefensePercent, growth.Speed, growth.Accuracy, growth.Resistance, growth.CritRate }.Any(x => x < 0 || x > 100))
                throw new InvalidDataException("Invalid awakening growth.");
        }
        if (Fusions.Select(x => x.Id).Distinct().Count() != Fusions.Count) throw new InvalidDataException("Duplicate fusion recipe.");
        foreach (FusionRecipe fusion in Fusions)
        {
            OwnedSummonRules.Definition(content, fusion.ResultMemberId);
            if (fusion.GoldCost < 0 || fusion.Ingredients.Count is < 1 or > 6) throw new InvalidDataException("Invalid fusion recipe.");
            foreach (FusionIngredient ingredient in fusion.Ingredients)
            {
                var definition = OwnedSummonRules.Definition(content, ingredient.MemberId);
                if (ingredient.Grade < (definition.Member.NaturalGrade ?? definition.Family.NaturalGrade) || ingredient.Grade > 6 || ingredient.Level < 1 || ingredient.Level > ingredient.Grade * 10 ||
                    ingredient.Awakened && !Awakenings.ContainsKey(ingredient.MemberId)) throw new InvalidDataException("Invalid fusion ingredient.");
            }
        }
    }
}

public static class SummonTraining
{
    public static SkillKit Kit(GameContent content, OwnedSummon owned)
    {
        SkillKit kit = content.Kit(OwnedSummonRules.Definition(content, owned.MemberId).Member.SkillKitId);
        return kit with { Skills = kit.Skills.Where(skill => owned.Awakened || !skill.RequiresAwakening).Select(skill =>
        {
            SkillGrowthStep[] steps = content.Training.Skills.GetValueOrDefault(skill.Id, []).Take(owned.SkillLevels.GetValueOrDefault(skill.Id, 1) - 1).ToArray();
            int chance = steps.Sum(x => x.EffectChance), recovery = steps.Sum(x => x.RecoveryPercent);
            return skill with { DamageBonusPercent = steps.Sum(x => x.DamagePercent), CooldownTurns = skill.CooldownTurns - steps.Sum(x => x.CooldownReduction),
                Effects = skill.Effects.Select(effect => effect with
                {
                    ChancePercent = Math.Min(100, (!owned.Awakened && skill.UnawakenedEffectChance is { } initial ? initial : effect.ChancePercent) + chance),
                    RecoveryBonusPercent = content.Effect(effect.EffectId).Behavior is EffectBehavior.Heal or EffectBehavior.RecoveryOverTime ? recovery : 0,
                }).ToArray() };
        }).ToArray() };
    }

    public static CombatStats AwakenedStats(GameContent content, OwnedSummon owned, CombatStats stats)
    {
        if (!owned.Awakened || !content.Training.Awakenings.TryGetValue(owned.MemberId, out AwakeningGrowth? growth)) return stats;
        int Scale(int value, int percent) => checked(value + (int)((long)value * percent / 100));
        return stats with { MaxHealth = Scale(stats.MaxHealth, growth.HealthPercent), Attack = Scale(stats.Attack, growth.AttackPercent), Defense = Scale(stats.Defense, growth.DefensePercent),
            Speed = checked(stats.Speed + growth.Speed), Hit = Math.Min(100, stats.Hit + growth.Accuracy), Resistance = Math.Min(100, stats.Resistance + growth.Resistance), CritRate = Math.Min(100, stats.CritRate + growth.CritRate) };
    }

    public static bool Consumable(PlayerProfile profile, OwnedSummon candidate, string targetId) => candidate.Id != targetId &&
        candidate.Location != SummonLocation.Shrine && !candidate.Locked && !candidate.Favorite && !profile.Team.Contains(candidate.Id);

    public static OwnedSummon SkillUp(GameContent content, OwnedSummon target, int count, DeterministicRng random)
    {
        var levels = target.SkillLevels.ToDictionary(x => x.Key, x => x.Value);
        SkillKit kit = content.Kit(OwnedSummonRules.Definition(content, target.MemberId).Member.SkillKitId);
        for (int i = 0; i < count; i++)
        {
            string[] eligible = kit.Skills.Where(s => levels.GetValueOrDefault(s.Id, 1) < 1 + content.Training.Skills.GetValueOrDefault(s.Id, []).Count).Select(s => s.Id).ToArray();
            if (eligible.Length == 0) break;
            string skill = eligible[random.NextInt(eligible.Length)]; levels[skill] = levels.GetValueOrDefault(skill, 1) + 1;
        }
        return target with { SkillLevels = levels };
    }

    public static PlayerProfile Feed(PlayerProfile profile, GameContent content, string targetId, IReadOnlyList<string> fodderIds)
    {
        PlayerProfileRules.Validate(profile, content, content.AlphaRules.Limits);
        OwnedSummon target = profile.Summons.Single(x => x.Id == targetId);
        if (target.Location == SummonLocation.Shrine || fodderIds.Count is < 1 or > 20 || fodderIds.Distinct().Count() != fodderIds.Count)
            throw new InvalidOperationException("Choose claimed target and distinct fodder.");
        OwnedSummon[] fodder = fodderIds.Select(id => profile.Summons.SingleOrDefault(x => x.Id == id) ?? throw new InvalidOperationException("Unknown fodder.")).ToArray();
        if (fodder.Any(x => !Consumable(profile, x, targetId))) throw new InvalidOperationException("Fodder must be claimed, unprotected and outside the team.");
        string familyId = OwnedSummonRules.Definition(content, target.MemberId).Family.Id;
        int skillUps = fodder.Count(x => OwnedSummonRules.Definition(content, x.MemberId).Family.Id == familyId);
        OwnedSummon trained = SkillUp(content, target, skillUps, new DeterministicRng(profile.NextSeed));
        long experience = fodder.Sum(x => content.Training.FeedExperienceByGrade[x.CurrentGrade - 1]);
        trained = ProfileActions.AddExperience(trained, experience, content.AlphaRules);
        if (trained.Level == target.Level && trained.Experience == target.Experience && trained.SkillLevels.OrderBy(x => x.Key).SequenceEqual(target.SkillLevels.OrderBy(x => x.Key)))
            throw new InvalidOperationException("This feeding would provide neither EXP nor a skill-up.");
        PlayerProfile result = GearSystems.Pay(profile, checked(fodder.Sum(x => (long)x.CurrentGrade) * content.Training.FeedGoldPerGrade)) with
        {
            NextSeed = checked(profile.NextSeed + 1),
            Summons = profile.Summons.Where(x => !fodderIds.Contains(x.Id)).Select(x => x.Id == targetId ? trained : x).ToArray(),
            EquipmentBySummon = profile.EquipmentBySummon.Where(x => !fodderIds.Contains(x.Key)).ToDictionary(x => x.Key, x => new Dictionary<GearSlot, string>(x.Value)),
        };
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits); return result;
    }

    public static PlayerProfile TrainWithTome(PlayerProfile profile, GameContent content, string targetId)
    {
        OwnedSummon target = profile.Summons.Single(x => x.Id == targetId);
        if (target.Location == SummonLocation.Shrine) throw new InvalidOperationException("Claim the summon before training.");
        OwnedSummon trained = SkillUp(content, target, 1, new DeterministicRng(profile.NextSeed));
        if (trained.SkillLevels.OrderBy(x => x.Key).SequenceEqual(target.SkillLevels.OrderBy(x => x.Key))) throw new InvalidOperationException("All skills are already complete.");
        PlayerProfile result = GearSystems.Pay(profile, 0, "training-tome", 1) with { NextSeed = checked(profile.NextSeed + 1), Summons = profile.Summons.Select(x => x.Id == targetId ? trained : x).ToArray() };
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits); return result;
    }

    public static PlayerProfile SummonPieces(PlayerProfile profile, GameContent content, string memberId)
    {
        var definition = OwnedSummonRules.Definition(content, memberId);
        int cost = content.Training.PiecesByNaturalGrade[(definition.Member.NaturalGrade ?? definition.Family.NaturalGrade) - 1];
        return Grant(GearSystems.Pay(profile, 0, "pieces-" + memberId, cost), content, memberId, "pieces");
    }

    public static PlayerProfile Fuse(PlayerProfile profile, GameContent content, string recipeId, IReadOnlyList<string> fodderIds)
    {
        FusionRecipe recipe = content.Training.Fusions.SingleOrDefault(x => x.Id == recipeId) ?? throw new InvalidOperationException("Unknown fusion recipe.");
        if (fodderIds.Count != recipe.Ingredients.Count || fodderIds.Distinct().Count() != fodderIds.Count) throw new InvalidOperationException("Fusion needs one distinct owned summon per ingredient.");
        for (int i = 0; i < fodderIds.Count; i++)
        {
            OwnedSummon? fodder = profile.Summons.SingleOrDefault(x => x.Id == fodderIds[i]); FusionIngredient required = recipe.Ingredients[i];
            if (fodder is null || !Consumable(profile, fodder, "") || fodder.MemberId != required.MemberId || fodder.CurrentGrade < required.Grade || fodder.Level < required.Level || required.Awakened && !fodder.Awakened)
                throw new InvalidOperationException("Fusion ingredient does not meet its identity, grade, level, awakening or protection requirements.");
        }
        PlayerProfile paid = GearSystems.Pay(profile, recipe.GoldCost) with
        {
            Summons = profile.Summons.Where(x => !fodderIds.Contains(x.Id)).ToArray(),
            EquipmentBySummon = profile.EquipmentBySummon.Where(x => !fodderIds.Contains(x.Key)).ToDictionary(x => x.Key, x => new Dictionary<GearSlot, string>(x.Value)),
        };
        return Grant(paid, content, recipe.ResultMemberId, "fusion");
    }

    internal static PlayerProfile Grant(PlayerProfile profile, GameContent content, string memberId, string source)
    {
        SummonLocation location = profile.Summons.Count(x => x.Location == SummonLocation.Active) < content.AlphaRules.Limits.ActiveSummons ? SummonLocation.Active : SummonLocation.Shrine;
        OwnedSummon summon = OwnedSummonRules.Create(content, memberId, $"{profile.ProfileId}-{source}-{profile.NextSeed:x16}", location);
        PlayerProfile result = profile with { NextSeed = checked(profile.NextSeed + 1), Summons = [.. profile.Summons, summon] };
        result = StarterEquipment.Grant(result, content, summon.Id);
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits); return result;
    }
}
