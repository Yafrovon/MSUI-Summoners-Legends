namespace ScrollsAndSlots.Game.Core.Tests;
public sealed class BattleFeedbackTests
{
    private static readonly GameContent Content = TestContent.Value;
    [Fact]
    public void ThirdTargetSurvivesAnOpeningBasicAttackWithoutAdvancingTheWave()
    {
        var profile = ProfileActions.NewGame(Content, "third-target", 1741);
        var active = EncounterActions.Begin(profile, Content, null, "elwynn-northshire", GameDifficulty.Normal, 1, DateTimeOffset.UtcNow);
        var battle = EncounterActions.Replay(active, Content);
        var choice = battle.Choices()[0];
        string target = battle.Units.Single(x => x.Side == 1 && x.Order == 2).Id;
        int before = battle.Units.Single(x => x.Id == target).Health;
        battle.Act(choice.ActorId, choice.SkillId, target);
        _ = battle.Choices();
        Assert.Equal(1, battle.Wave);
        Assert.Equal(3, battle.Units.Count(x => x.Side == 1 && x.Health > 0));
        Assert.InRange(battle.Units.Single(x => x.Id == target).Health, 1, before - 1);
        var hit = battle.Events.Last(x => x.TargetId == target && x.Damage > 0);
        Assert.Equal(hit.TargetHealth, hit.TargetState!.Health);
        int recorded = hit.TargetState.Health;
        battle.RunAuto();
        Assert.Equal(recorded, hit.TargetState.Health);
    }
    [Fact]
    public void GearDungeonsRequireEverySelectedMemberToReachEntryLevel()
    {
        var profile = ProfileActions.NewGame(Content, "dungeon-entry", 13);
        foreach (var activity in Content.Activities.Activities.Where(x => x.Kind == ActivityKind.Dungeon))
        {
            Assert.Throws<InvalidOperationException>(() => EncounterActions.Begin(profile, Content, activity.Id, null, GameDifficulty.Normal, 1, DateTimeOffset.UtcNow));
            var eligible = profile with { Summons = profile.Summons.Select(x => x with { Level = activity.MinimumTeamLevel }).ToArray() };
            Assert.NotNull(EncounterActions.Begin(eligible, Content, activity.Id, null, GameDifficulty.Normal, 1, DateTimeOffset.UtcNow).ActiveEncounter);
            eligible = eligible with { Summons = eligible.Summons.Select((x, i) => i == 0 ? x with { Level = 1 } : x).ToArray() };
            Assert.NotNull(EncounterActions.ActivityEntryReason(eligible, activity));
        }
    }
    [Fact]
    public void GearDungeonWavesUseDistinctInteriorRooms()
    {
        foreach (var activity in Content.Activities.Activities.Where(x => x.Kind == ActivityKind.Dungeon))
        {
            Assert.EndsWith("-interior", activity.Scene!.RegionId);
            Assert.Equal(activity.Waves, activity.Scene.Rooms.Count);
            Assert.Equal(activity.Waves, activity.Scene.Rooms.Select(x => (x.WorldX, x.WorldY, x.WorldZ)).Distinct().Count());
            Assert.Equal(activity.Waves, activity.Scene.AsZone(Content, activity).Stages.Count);
        }
    }
    [Fact]
    public void EveryMultiwaveActivityHasDistinctAuthoredWaveLocations()
    {
        foreach (var activity in Content.Activities.Activities.Where(x => x.Waves > 1))
        {
            Assert.Equal(activity.Waves, activity.Scene!.Rooms.Count);
            Assert.Equal(activity.Waves, activity.Scene.Rooms.Select(x => (x.WorldX, x.WorldY, x.WorldZ)).Distinct().Count());
        }
    }
}
