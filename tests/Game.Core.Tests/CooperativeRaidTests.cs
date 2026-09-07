using System.Buffers.Binary;
using System.Text;

namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class CooperativeRaidTests
{
    private static GameContent Content => TestContent.Value;
    private static ActivityDefinition Raid => ActivityService.Definition(Content, "onyxia-raid");
    private static readonly DateTimeOffset Now = new(2026, 9, 4, 12, 0, 0, TimeSpan.Zero);
    private static PlayerProfile Profile(string id, ulong seed)
    {
        PlayerProfile profile = ProfileActions.NewGame(Content, id, seed);
        OwnedSummon[] units = profile.Summons.Select(x => x with { CurrentGrade = 6, Level = 60, Awakened = true }).ToArray();
        return profile with { Summons = units };
    }

    [Fact]
    public void PartySnapshotIncludesOnlySelectedSummonsAndTheirEquipment()
    {
        PlayerProfile profile = Profile("private", 10);
        OwnedSummon reserve = OwnedSummonRules.Create(Content, "warrior-earth", "reserve");
        profile = profile with { Summons = [.. profile.Summons, reserve], Gold = 999999, Materials = new Dictionary<string, long> { ["mystical-scroll"] = 12 } };
        PlayerProfile snapshot = CooperativeRaids.Snapshot(profile, Content);
        Assert.Equal(0, snapshot.Gold); Assert.Empty(snapshot.Materials); Assert.Null(snapshot.LastEncounter);
        Assert.DoesNotContain(snapshot.Summons, x => x.Id == reserve.Id); Assert.Equal(profile.Team, snapshot.Team);
        Assert.Equal(999999, profile.Gold);
    }

    [Fact]
    public void NonPartyStateCannotBeSmuggledIntoAPrivateSnapshot()
    {
        PlayerProfile clean = CooperativeRaids.Snapshot(Profile("closed-snapshot", 1), Content);
        Assert.Throws<InvalidDataException>(() => CooperativeRaids.Room(Content, Raid, "room", 2, [new CoopParty(0, "Host", clean with { Gold = 1 })]));
    }

    [Fact]
    public void DuplicateJsonFieldsAreRejectedAtAnyDepth()
    {
        Assert.Throws<InvalidDataException>(() => CoopCodec.Decode(Encoding.UTF8.GetBytes("{\"kind\":\"ready\",\"kind\":\"action\"}")));
        Assert.Throws<InvalidDataException>(() => CoopCodec.Decode(Encoding.UTF8.GetBytes("{\"kind\":\"ready\",\"party\":{\"seat\":0,\"seat\":1}}")));
    }

    [Fact]
    public void PreviousRoundCannotSubmitCommandsToANewRaid()
    {
        var run = CooperativeRaids.Room(Content, Raid, "round-test", 3, [new CoopParty(0, "Host", CooperativeRaids.Snapshot(Profile("host", 1), Content))]);
        PlayerProfile entered = CooperativeRaids.Begin(Profile("host", 1), Content, Raid.Id, 1, run, Now);
        CooperativeRaids.ValidateRound(entered, CooperativeRaids.RoundId(run));
        Assert.Throws<InvalidOperationException>(() => CooperativeRaids.ValidateRound(entered, CooperativeRaids.RoundId(run with { SharedSeed = 2 })));
    }

    [Fact]
    public void MissingSeatsUseFiniteAuthoredPartiesAndRejectModifiedHelpers()
    {
        PlayerProfile profile = Profile("host", 20);
        CoopRun run = CooperativeRaids.Room(Content, Raid, "room", 912, [new CoopParty(0, "Host", CooperativeRaids.Snapshot(profile, Content))]);
        Assert.Equal(2, run.Parties.Count(x => x.Helper));
        Assert.All(run.Parties.Where(x => x.Helper).SelectMany(x => x.Profile.Summons), x => { Assert.Equal(Raid.HelperGrade, x.CurrentGrade); Assert.Equal(Raid.HelperLevel, x.Level); });
        var changed = run.Parties.ToArray(); changed[1] = changed[1] with { Profile = changed[1].Profile with { Gold = 999 } };
        Assert.Throws<InvalidDataException>(() => CooperativeRaids.Validate(run with { Parties = changed }, Content, Raid));
        var units = CooperativeRaids.Team(run, Content);
        Assert.Equal(units.Count, units.Select(x => x.Id).Distinct().Count()); Assert.Equal([0, 1, 2], units.Select(x => x.PartyIndex).Distinct().Order());
    }

    [Fact]
    public void ThreeProfilesReplayIdenticalActionsUsingIndependentReservedSeedsAndSettleOnce()
    {
        PlayerProfile[] profiles = [Profile("a", 41), Profile("b", 713), Profile("c", 9001)];
        CoopRun run = CooperativeRaids.Room(Content, Raid, "room-shared", 20260904,
            profiles.Select((p, i) => new CoopParty(i, "Player " + i, CooperativeRaids.Snapshot(p, Content))).ToArray());
        PlayerProfile[] entered = profiles.Select((p, i) => CooperativeRaids.Begin(p, Content, Raid.Id, 1, run with { LocalSeat = i }, Now)).ToArray();
        for (int i = 0; i < 3; i++) Assert.Equal(profiles[i].NextSeed + 1, entered[i].NextSeed);
        int accepted = 0;
        while (entered[0].ActiveEncounter is { } active)
        {
            BattleSession session = EncounterActions.Replay(entered[0], Content);
            BattleChoice? choice = session.Choices().FirstOrDefault();
            int seat = choice is null ? 0 : CooperativeRaids.Seat(run, choice.ActorId);
            Assert.Throws<InvalidOperationException>(() => CooperativeRaids.Apply(entered[0], Content, seat, active.Commands.Count + 1, new BattleCommand(true)));
            if (choice is not null)
                Assert.Throws<InvalidOperationException>(() => CooperativeRaids.Apply(entered[0], Content, (seat + 1) % 3, active.Commands.Count, new BattleCommand(true)));
            for (int i = 0; i < 3; i++)
                entered[i] = CooperativeRaids.Apply(entered[i], Content, seat, active.Commands.Count, new BattleCommand(true));
            accepted++; Assert.InRange(accepted, 1, 10000);
        }
        Assert.True(accepted > 1, "The fixture must exercise actual shared turns, not only immediate defeat.");
        Assert.Equal(entered[0].LastEncounter!.Battle.Events, entered[1].LastEncounter!.Battle.Events);
        Assert.Equal(entered[1].LastEncounter!.Battle.Events, entered[2].LastEncounter!.Battle.Events);
        Assert.Equal(run.SharedSeed, entered[0].LastEncounter!.Battle.Seed);
        foreach (PlayerProfile done in entered)
            Assert.Throws<InvalidOperationException>(() => CooperativeRaids.Apply(done, Content, 0, accepted, new BattleCommand(true)));
    }

    [Fact]
    public void ReadyPartyChangesAreRejectedAndSavedRaidsResumeDeterministically()
    {
        PlayerProfile profile = Profile("ready", 71);
        CoopRun run = CooperativeRaids.Room(Content, Raid, "save-room", 511, [new CoopParty(0, "Ready", CooperativeRaids.Snapshot(profile, Content))]);
        Assert.Throws<InvalidOperationException>(() => CooperativeRaids.Begin(profile with { Team = profile.Team.Reverse().ToArray() }, Content, Raid.Id, 1, run, Now));
        PlayerProfile active = CooperativeRaids.Begin(profile, Content, Raid.Id, 1, run, Now);
        string saved = ProfileSaveService.Serialize(active, Content);
        PlayerProfile loaded = ProfileSaveService.Deserialize(saved, Content);
        Assert.Equal(EncounterActions.Replay(active, Content).Events, EncounterActions.Replay(loaded, Content).Events);
        PlayerProfile offline = loaded with { ActiveEncounter = loaded.ActiveEncounter! with { Coop = loaded.ActiveEncounter.Coop! with { OfflinePartners = true } } };
        PlayerProfileRules.Validate(offline, Content);
        Assert.Equal(EncounterActions.Replay(loaded, Content).Events, EncounterActions.Replay(offline, Content).Events);
    }

    [Fact]
    public async Task BoundedFrameProtocolRoundTripsWithoutAnyNetworkListener()
    {
        using var stream = new MemoryStream();
        var message = new CoopMessage { Kind = "action", Seat = 2, Revision = 9, Command = new BattleCommand(false, "coop-2/hero", "heroic-strike", "enemy") };
        await CoopFraming.Write(stream, message); stream.Position = 0;
        Assert.Equal(message, await CoopFraming.Read(stream));
        byte[] huge = new byte[4]; BinaryPrimitives.WriteInt32BigEndian(huge, CoopCodec.MaximumFrameBytes + 1);
        await Assert.ThrowsAsync<InvalidDataException>(() => CoopFraming.Read(new MemoryStream(huge)));
        await Assert.ThrowsAsync<EndOfStreamException>(() => CoopFraming.Read(new MemoryStream([0, 0, 0, 10, 1])));
        Assert.Throws<InvalidDataException>(() => CoopCodec.Decode(Encoding.UTF8.GetBytes("{\"kind\":\"action\",\"unknown\":1}")));
    }

    [Fact]
    public void JoinProofIsBoundToCodeAndFreshChallenge()
    {
        string proof = CoopCodec.Proof("ABCD-1234", "first nonce");
        Assert.True(CoopCodec.Verify("abcd1234", "first nonce", proof));
        Assert.False(CoopCodec.Verify("ABCD1234", "different nonce", proof));
        Assert.False(CoopCodec.Verify("ABCD5678", "first nonce", proof));
        Assert.False(CoopCodec.Verify("ABCD1234", "first nonce", "bad"));
    }
}
