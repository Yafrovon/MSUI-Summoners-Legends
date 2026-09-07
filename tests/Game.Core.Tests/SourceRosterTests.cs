namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class SourceRosterTests
{
    private static readonly GameContent Content = TestContent.Value;
    [Fact]
    public void InitialRosterCoversEveryRaceBothSexesAndPreservesInventedNames()
    {
        var families = Content.Families.Values.Where(x => x.Source.Kind == FamilySourceKind.PlayerClass).ToArray();
        Assert.Equal(20, families.Length);
        Assert.Equal(8, families.Select(x => x.Source.PlayerRace).Distinct().Count());
        Assert.All(families.GroupBy(x => (x.Source.PlayerRace, x.Source.PlayerClass)), group =>
            Assert.Equal(new[] { "Female", "Male" }, group.Select(x => x.Source.PlayerSex).Order()));
        var starters = ProfileActions.NewGame(Content, "source-starters", 1);
        Assert.Equal(3, starters.Summons.Count);
        Assert.Equal(3, starters.Summons.Select(x => OwnedSummonRules.Definition(Content, x.MemberId).Family.Id).Distinct().Count());
    }

    [Theory]
    [InlineData("dwarf-male-priest-light", 9885, 472, 681, 108)]
    [InlineData("troll-male-hunter-earth", 10380, 417, 703, 111)]
    [InlineData("night-elf-male-druid-earth", 8730, 505, 560, 111)]
    public void SixStarLevelSixtyUsesTheSelectedFirstAwakeningSourceEndpoint(string member, int hp, int attack, int defense, int speed)
    {
        OwnedSummon unit = OwnedSummonRules.Create(Content, member, "reference") with { CurrentGrade = 6, Level = 60, Awakened = true };
        var profile = new PlayerProfile { ProfileId = "reference", Summons = [unit], Team = [unit.Id] };
        CombatStats result = ProfileActions.Unit(profile, Content, unit.Id, false).Stats;
        Assert.Equal(hp, result.MaxHealth); Assert.Equal(attack, result.Attack); Assert.Equal(defense, result.Defense); Assert.Equal(speed, result.Speed);
    }

    [Fact]
    public void ShannonUnlocksHerTeamBuffAndBelladeonImprovesTheBasicDefenseBreak()
    {
        OwnedSummon shannon = OwnedSummonRules.Create(Content, "night-elf-male-druid-earth", "shannon");
        Assert.DoesNotContain(SummonTraining.Kit(Content, shannon).Skills, x => x.Slot == 3);
        SkillDefinition buff = SummonTraining.Kit(Content, shannon with { Awakened = true }).Skills.Single(x => x.Slot == 3);
        Assert.Equal(5, buff.CooldownTurns); Assert.Equal(2, buff.Effects.Count); Assert.All(buff.Effects, x => Assert.Equal(3, x.DurationTurns));
        OwnedSummon bella = OwnedSummonRules.Create(Content, "dwarf-male-priest-light", "bella");
        Assert.Equal(50, SummonTraining.Kit(Content, bella).Skills[0].Effects.Single().ChancePercent);
        Assert.Equal(100, SummonTraining.Kit(Content, bella with { Awakened = true }).Skills[0].Effects.Single().ChancePercent);
        Assert.Equal(370, SummonTraining.Kit(Content, bella).Skills[0].Damage!.MultiplierPercent);
    }

    [Fact]
    public void EveryEnabledPoolCanDrawItsDeclaredGradesAndElementalPityIsShared()
    {
        foreach (SummonPool pool in Content.SummoningRules.Pools.Where(x => x.Enabled))
        {
            var profile = ProfileActions.NewGame(Content, "pool-check", 812) with { Gold = 1000000,
                Materials = new Dictionary<string, long> { [pool.MaterialId] = 1 } };
            SummonTransaction result = SummoningActions.Summon(profile, Content, pool.Id);
            var definition = OwnedSummonRules.Definition(Content, result.Summon.MemberId);
            Assert.Contains(definition.Member.Element, pool.Elements);
            Assert.Contains(pool.Grades, x => x.Grade == result.Summon.CurrentGrade);
        }
        var pity = ProfileActions.NewGame(Content, "elemental-pity", 100) with { Gold = 100000,
            Materials = new Dictionary<string, long> { ["fire-scroll"] = 1 }, PityCounters = new Dictionary<string, int> { ["ordinary-elemental"] = 399, ["light-dark"] = 80 } };
        SummonTransaction forced = SummoningActions.Summon(pity, Content, "fire-scroll");
        Assert.True(forced.PityTriggered); Assert.Equal(5, forced.Summon.CurrentGrade);
        Assert.Equal(0, forced.Profile.PityCounters["ordinary-elemental"]); Assert.Equal(80, forced.Profile.PityCounters["light-dark"]);
    }
}
