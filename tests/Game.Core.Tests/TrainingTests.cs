namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class TrainingTests
{
    private static readonly GameContent Content = TestContent.Value;
    private static PlayerProfile Profile() => ProfileActions.NewGame(Content, "training", 72) with
    {
        Gold = 1_000_000,
        Materials = new Dictionary<string, long> { ["training-tome"] = 100, ["essence-common"] = 100, ["essence-fire"] = 100, ["pieces-warrior-water"] = 100 },
    };

    [Fact]
    public void FamilyFodderRaisesSkillsAndExperienceAndReturnsItsEquipment()
    {
        PlayerProfile profile = Profile(); string target = profile.Team[0], fodder = "family-feed";
        profile = profile with { Summons = [.. profile.Summons, OwnedSummonRules.Create(Content, "warrior-water", fodder)] };
        profile = ProfileActions.SetTeam(profile, Content, [target]);
        ItemInstance item = ItemRoller.Roll(Content.Items.Values.First(), 3, ItemQuality.Common, 8, Content.GearRules);
        profile = PlayerProfileRules.Equip(profile with { Inventory = [item], EquipmentBySummon = new Dictionary<string, Dictionary<GearSlot, string>>() }, Content, fodder, item.Id);
        PlayerProfile protectedProfile = ProfileActions.Protect(profile, Content, fodder, true, false);
        Assert.Throws<InvalidOperationException>(() => SummonTraining.Feed(protectedProfile, Content, target, [fodder]));
        PlayerProfile trained = SummonTraining.Feed(profile, Content, target, [fodder]);
        OwnedSummon summon = trained.Summons.Single(x => x.Id == target);
        Assert.Single(summon.SkillLevels); Assert.Equal(2, summon.SkillLevels.Values.Single());
        Assert.True(summon.Level > 1); Assert.DoesNotContain(trained.Summons, x => x.Id == fodder);
        Assert.Null(PlayerProfileRules.EquipmentOwner(trained, item.Id));
        Assert.Equal(4, profile.Summons.Count); Assert.Equal(profile.NextSeed + 1, trained.NextSeed);
        Assert.Equal(ProfileSaveService.Serialize(trained, Content), ProfileSaveService.Serialize(ProfileSaveService.Deserialize(ProfileSaveService.Serialize(trained, Content), Content), Content));
    }

    [Fact]
    public void TomesStopAtAuthoredCapsAndModifyTheRuntimeKit()
    {
        PlayerProfile profile = Profile(); string target = profile.Team[0];
        SkillKit before = ProfileActions.Unit(profile, Content, target).SkillKit!;
        int total = before.Skills.Sum(x => Content.Training.Skills.GetValueOrDefault(x.Id, []).Count);
        for (int i = 0; i < total; i++) profile = SummonTraining.TrainWithTome(profile, Content, target);
        SkillKit after = ProfileActions.Unit(profile, Content, target).SkillKit!;
        Assert.Contains(after.Skills, x => x.DamageBonusPercent > 0);
        Assert.Contains(after.Skills, x => x.CooldownTurns < before.Skills.Single(y => y.Id == x.Id).CooldownTurns);
        long tomes = profile.Materials["training-tome"];
        Assert.Throws<InvalidOperationException>(() => SummonTraining.TrainWithTome(profile, Content, target));
        Assert.Equal(tomes, profile.Materials["training-tome"]);
    }

    [Fact]
    public void AwakeningImprovesStatsAndMaterialCreaturesCannotAwaken()
    {
        PlayerProfile profile = Profile(); string target = profile.Team[0];
        CombatStats before = ProfileActions.Unit(profile, Content, target, false).Stats;
        PlayerProfile awakened = SummoningActions.Awaken(profile, Content, target);
        CombatStats after = ProfileActions.Unit(awakened, Content, target, false).Stats;
        Assert.True(after.MaxHealth > before.MaxHealth && after.Attack > before.Attack && after.Speed > before.Speed);
        FamilyMember material = Content.Families.Values.First(x => x.NaturalGrade == 1).Members[0];
        OwnedSummon fodder = OwnedSummonRules.Create(Content, material.Id, "material");
        Assert.Throws<InvalidOperationException>(() => SummoningActions.Awaken(profile with { Summons = [.. profile.Summons, fodder] }, Content, fodder.Id));
    }

    [Fact]
    public void PiecesAndFusionLeavePityUnchangedAndValidateEveryIngredient()
    {
        PlayerProfile profile = Profile() with { PityCounters = new Dictionary<string, int> { ["ordinary-elemental"] = 399 } };
        PlayerProfile assembled = SummonTraining.SummonPieces(profile, Content, "warrior-water");
        Assert.Equal(4, assembled.Summons.Count); Assert.Equal(399, assembled.PityCounters["ordinary-elemental"]);
        FusionRecipe recipe = Content.Training.Fusions.Single();
        OwnedSummon[] ingredients = recipe.Ingredients.Select((ingredient, i) => OwnedSummonRules.Create(Content, ingredient.MemberId, $"ingredient-{i}") with { CurrentGrade = ingredient.Grade, Level = ingredient.Level, Awakened = ingredient.Awakened }).ToArray();
        profile = profile with { Summons = [.. profile.Summons, .. ingredients] };
        string[] ids = ingredients.Select(x => x.Id).ToArray();
        Assert.Throws<InvalidOperationException>(() => SummonTraining.Fuse(profile, Content, recipe.Id, [ids[0], ids[0], ids[1]]));
        PlayerProfile fused = SummonTraining.Fuse(profile, Content, recipe.Id, ids);
        Assert.Equal(4, fused.Summons.Count); Assert.Equal(399, fused.PityCounters["ordinary-elemental"]);
        Assert.Contains(fused.Summons, x => x.MemberId == recipe.ResultMemberId && x.Id.Contains("fusion"));
        Assert.All(ids, id => Assert.DoesNotContain(fused.Summons, x => x.Id == id));
    }

    [Fact]
    public void EveryAuthoredSkillUpChangesItsRuntimeSkill()
    {
        foreach (var member in Content.Families.Values.SelectMany(f => f.Members))
        foreach (var skill in Content.Kit(member.SkillKitId).Skills)
        for (int step = 0; step < Content.Training.Skills[skill.Id].Count; step++)
        {
            bool changes = new[] { false, true }.Any(awakened =>
            {
                var owned = OwnedSummonRules.Create(Content, member.Id, "growth-audit") with { Awakened = awakened,
                    SkillLevels = new Dictionary<string,int> { [skill.Id] = step + 1 } };
                var before = SummonTraining.Kit(Content, owned).Skills.FirstOrDefault(x => x.Id == skill.Id);
                var after = SummonTraining.Kit(Content, owned with { SkillLevels = new Dictionary<string,int> { [skill.Id] = step + 2 } }).Skills.FirstOrDefault(x => x.Id == skill.Id);
                return before is not null && after is not null && (before.DamageBonusPercent != after.DamageBonusPercent ||
                    before.CooldownTurns != after.CooldownTurns || !before.Effects.SequenceEqual(after.Effects));
            });
            Assert.True(changes, $"{skill.Id} level {step+2} must improve combat.");
        }
    }
    [Theory]
    [InlineData(1001, 15, 5, 157)]
    [InlineData(1001, 15, 30, 195)]
    [InlineData(1001, 30, 20, 360)]
    public void HealingRoundsOnlyTheFinalHp(int health, int percent, int bonus, int expected) =>
        Assert.Equal(expected, CombatMath.RecoveryAmount(health, percent, bonus));

    [Fact]
    public void CampaignSessionUsesEachAuthoredFormationExactly()
    {
        var profile = Profile();
        foreach (var stage in Content.Zone("elwynn-northshire").Stages)
        {
            var session = StageCombatSimulator.CreateSession(ProfileActions.Team(profile, Content), stage, Content.Difficulty(GameDifficulty.Normal), 42,
                Content.CombatRules, Content.Effects, Content);
            Assert.Equal(stage.Waves!.Select(w => w.Count), session.EnemyWaveTemplates.Select(w => w.Count));
        }
    }
}
