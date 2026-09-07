namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class CombatProgressionTests
{
    [Fact]
    public void CombatIsReplayableAndStarterTeamCanClearTheFirstStage()
    {
        GameContent content = TestContent.Value;
        StageDefinition stage = content.Zone("elwynn-northshire").Stages[0];
        BattleResult first = StageCombatSimulator.Simulate(
            content.StarterTeam, stage, content.Difficulty(GameDifficulty.Normal), 8675309);
        BattleResult replay = StageCombatSimulator.Simulate(
            content.StarterTeam, stage, content.Difficulty(GameDifficulty.Normal), 8675309);
        Assert.True(first.Victory);
        Assert.Equal(3, first.WavesCleared);
        Assert.Equal(first.Victory, replay.Victory);
        Assert.Equal(first.WavesCleared, replay.WavesCleared);
        Assert.Equal(first.Turns, replay.Turns);
        Assert.Equal(first.Events, replay.Events);
        Assert.NotEmpty(first.Events);
    }

    [Fact]
    public void ElementCycleAndLightDarkTradeAreExplicit()
    {
        Assert.Equal(ElementalOutcome.Advantage, StageCombatSimulator.Affinity(Element.Fire, Element.Earth));
        Assert.Equal(ElementalOutcome.Advantage, StageCombatSimulator.Affinity(Element.Earth, Element.Water));
        Assert.Equal(ElementalOutcome.Advantage, StageCombatSimulator.Affinity(Element.Water, Element.Fire));
        Assert.Equal(ElementalOutcome.Disadvantage, StageCombatSimulator.Affinity(Element.Earth, Element.Fire));
        Assert.Equal(ElementalOutcome.Advantage, StageCombatSimulator.Affinity(Element.Light, Element.Dark));
        Assert.Equal(ElementalOutcome.Advantage, StageCombatSimulator.Affinity(Element.Dark, Element.Light));
    }

    [Fact]
    public void AccuracyResistanceHookIsClampedAndReplayable()
    {
        var attacker = new CombatStats { Hit = 25 };
        var defender = new CombatStats { Resistance = 10 };
        AccuracyResistanceRoll first = StageCombatSimulator.ResolveAccuracyResistance(
            70, attacker, defender, 8675309);
        AccuracyResistanceRoll replay = StageCombatSimulator.ResolveAccuracyResistance(
            70, attacker, defender, 8675309);
        Assert.Equal(first, replay);
        Assert.Equal(59.5, first.EffectiveChance);
        Assert.InRange(first.Roll, 0, 99);

        AccuracyResistanceRoll guaranteed = StageCombatSimulator.ResolveAccuracyResistance(
            95, new CombatStats { Hit = 100 }, new CombatStats(), 1);
        AccuracyResistanceRoll resisted = StageCombatSimulator.ResolveAccuracyResistance(
            5, new CombatStats(), new CombatStats { Resistance = 100 }, 1);
        Assert.Equal(80.75, guaranteed.EffectiveChance);
        Assert.Equal(15, guaranteed.ResistanceChance);
        Assert.Equal(0, resisted.EffectiveChance);
        Assert.False(resisted.Success);
    }

    [Fact]
    public void ProgressionUnlocksInOrderAndHardBossUnlocksHeroic()
    {
        GameContent content = TestContent.Value;
        var progress = new CampaignProgress();
        const string zone = "elwynn-northshire";
        Assert.True(progress.CanEnter(content, zone, GameDifficulty.Normal, 1));
        Assert.False(progress.CanEnter(content, zone, GameDifficulty.Normal, 2));
        Assert.False(progress.CanEnter(content, zone, GameDifficulty.Hard, 1));

        for (int stage = 1; stage <= content.Zone(zone).Stages.Count; stage++)
        {
            Assert.True(progress.CanEnter(content, zone, GameDifficulty.Normal, stage));
            progress.RecordVictory(content, zone, GameDifficulty.Normal, stage);
        }
        Assert.True(progress.CanEnter(content, zone, GameDifficulty.Hard, 1));
        Assert.False(progress.CanEnter(content, zone, GameDifficulty.Heroic, 1));
        foreach (var stage in content.Zone(zone).Stages) progress.RecordVictory(content, zone, GameDifficulty.Hard, stage.Number);
        Assert.True(progress.CanEnter(content, zone, GameDifficulty.Heroic, 1));
    }
}
