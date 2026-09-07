using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ScrollsAndSlots.Game.Core;

public sealed record CoopParty(int Seat, string Name, PlayerProfile Profile, bool Helper = false);
public sealed record CoopRun
{
    public required string RoomId { get; init; }
    public ulong SharedSeed { get; init; }
    public int LocalSeat { get; init; }
    public bool OfflinePartners { get; init; }
    public IReadOnlyList<CoopParty> Parties { get; init; } = [];
}

/// <summary>Private co-op locks three finite parties into the same deterministic raid transcript.</summary>
public static class CooperativeRaids
{
    public static string RoundId(CoopRun run) => $"{run.RoomId}/{run.SharedSeed:x16}";
    public static void ValidateRound(PlayerProfile profile, string? roundId)
    {
        if (profile.ActiveEncounter?.Coop is not { } run || roundId != RoundId(run)) throw new InvalidOperationException("This action belongs to another raid round.");
    }
    public static string FighterId(int seat, string ownedId) => $"coop-{seat}/{ownedId}";

    // The room receives the selected party and its worn gear, not the player's currency, reserve roster or history.
    public static PlayerProfile Snapshot(PlayerProfile profile, GameContent content)
    {
        if (profile.ActiveEncounter is not null) throw new InvalidOperationException("Finish the encounter before preparing a party.");
        var equipment = profile.EquipmentBySummon.Where(x => profile.Team.Contains(x.Key))
            .ToDictionary(x => x.Key, x => new Dictionary<GearSlot, string>(x.Value));
        var gearIds = equipment.Values.SelectMany(x => x.Values).ToHashSet(StringComparer.Ordinal);
        PlayerProfile result = profile with
        {
            PendingSummonChoice = null, NextSeed = 0, Gold = 0, Materials = new Dictionary<string, long>(), PityCounters = new Dictionary<string, int>(),
            Summons = profile.Summons.Where(x => profile.Team.Contains(x.Id)).ToArray(),
            Inventory = profile.Inventory.Where(x => gearIds.Contains(x.Id)).ToArray(), EquipmentBySummon = equipment,
            Account = new AccountState { UpgradeLevels = profile.Account.UpgradeLevels.ToDictionary(x => x.Key, x => x.Value) },
            TeamPresets = new Dictionary<string, IReadOnlyList<string>>(),
            Buyback = [], ClearedStages = [], ActivityProgress = new(), ActiveEncounter = null, LastEncounter = null
        };
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits);
        return result;
    }

    public static CoopParty Helper(GameContent content, ActivityDefinition raid, int seat)
    {
        string[] members = raid.HelperMembers.Skip((seat - 1) * 4).Take(4).ToArray();
        if (members.Length == 0) throw new InvalidDataException("The raid has no authored helper party.");
        OwnedSummon[] summons = members.Select((id, i) => OwnedSummonRules.Create(content, id, $"helper-{seat}-{i}") with
        { CurrentGrade = raid.HelperGrade, Level = raid.HelperLevel, Awakened = true }).ToArray();
        var profile = new PlayerProfile { ProfileId = $"helper-{raid.Id}-{seat}", Summons = summons, Team = summons.Select(x => x.Id).ToArray() };
        profile = AuthoredPartyGear.Equip(profile, content, content.Raids.HelperGearStars, content.Raids.HelperGearUpgrade, (ulong)(4400 + seat));
        return new CoopParty(seat, $"Expedition helpers {seat}", profile, true);
    }

    public static CoopRun Room(GameContent content, ActivityDefinition raid, string roomId, ulong seed, IReadOnlyList<CoopParty> joined)
    {
        if (raid.Kind != ActivityKind.Raid || joined.Count is < 1 or > 3 || !joined.Any(x => x.Seat == 0) ||
            joined.Select(x => x.Seat).Distinct().Count() != joined.Count || joined.Any(x => x.Helper || x.Seat is < 0 or > 2))
            throw new InvalidOperationException("A private raid needs its host and up to two partners.");
        var parties = Enumerable.Range(0, 3).Select(seat => joined.FirstOrDefault(x => x.Seat == seat) ?? Helper(content, raid, seat)).ToArray();
        var run = new CoopRun { RoomId = roomId, SharedSeed = seed, LocalSeat = 0, Parties = parties };
        Validate(run, content, raid);
        return run;
    }

    public static void Validate(CoopRun run, GameContent content, ActivityDefinition raid)
    {
        if (raid.Kind != ActivityKind.Raid || string.IsNullOrWhiteSpace(run.RoomId) || run.RoomId.Length > 128 || run.LocalSeat is < 0 or > 2 ||
            run.Parties is null || run.Parties.Count != 3 || run.Parties.Any(x => x is null) || run.Parties.Select(x => x.Seat).SequenceEqual([0, 1, 2]) == false ||
            run.Parties[run.LocalSeat].Helper)
            throw new InvalidDataException("Invalid private raid roster.");
        foreach (CoopParty party in run.Parties)
        {
            if (party.Profile is null || string.IsNullOrWhiteSpace(party.Name) || party.Name.Length > 48 ||
                party.Profile.ActiveEncounter is not null || party.Profile.LastEncounter is not null || party.Profile.Team is null || party.Profile.Summons is null || party.Profile.Team.Count is < 1 or > 5 ||
                party.Profile.Summons.Count != party.Profile.Team.Count || party.Profile.Summons.Any(x => !party.Profile.Team.Contains(x.Id)))
                throw new InvalidDataException("Invalid co-op party snapshot.");
            PlayerProfileRules.Validate(party.Profile, content, content.AlphaRules.Limits);
            if (!party.Helper && ProfileSaveService.GameplayFingerprint(Snapshot(party.Profile, content)) != ProfileSaveService.GameplayFingerprint(party.Profile))
                throw new InvalidDataException("Co-op snapshots may contain only the selected party, worn gear and account upgrades.");
            if (raid.UniqueMembers && party.Profile.Summons.Select(x => x.MemberId).Distinct().Count() != party.Profile.Summons.Count)
                throw new InvalidDataException("This raid forbids duplicate members within one party.");
            if (party.Helper && (party.Seat == 0 || ProfileSaveService.GameplayFingerprint(party.Profile) != ProfileSaveService.GameplayFingerprint(Helper(content, raid, party.Seat).Profile)))
                throw new InvalidDataException("Helper stats differ from the authored party.");
        }
        if (run.Parties.Where(x => !x.Helper).Select(x => x.Profile.ProfileId).Distinct().Count() != run.Parties.Count(x => !x.Helper))
            throw new InvalidDataException("A profile cannot occupy two party seats.");
    }

    public static PlayerProfile Begin(PlayerProfile profile, GameContent content, string activityId, int floor, CoopRun run, DateTimeOffset now)
    {
        ActivityDefinition raid = ActivityService.Definition(content, activityId); Validate(run, content, raid);
        CoopParty own = run.Parties.Single(x => x.Seat == run.LocalSeat);
        if (ProfileSaveService.GameplayFingerprint(Snapshot(profile, content)) != ProfileSaveService.GameplayFingerprint(own.Profile))
            throw new InvalidOperationException("Your party changed after readying. Return to the room and ready again.");
        PlayerProfile entered = EncounterActions.Begin(profile, content, activityId, null, GameDifficulty.Normal, floor, now);
        entered = entered with { ActiveEncounter = entered.ActiveEncounter! with { Coop = run } };
        PlayerProfileRules.Validate(entered, content, content.AlphaRules.Limits);
        return entered;
    }

    public static IReadOnlyList<CombatUnitTemplate> Team(CoopRun run, GameContent content) => run.Parties.OrderBy(x => x.Seat)
        .SelectMany(p => ProfileActions.Team(p.Profile, content).Select(unit => unit with { Id = FighterId(p.Seat, unit.Id), PartyIndex = p.Seat })).ToArray();

    public static IReadOnlyList<string> HumanFighters(CoopRun run) => run.Parties.Where(x => !x.Helper)
        .SelectMany(p => p.Profile.Team.Select(id => FighterId(p.Seat, id))).ToArray();

    public static int Seat(CoopRun run, string actorId) => run.Parties.FirstOrDefault(p => p.Profile.Team.Any(id => FighterId(p.Seat, id) == actorId))?.Seat
        ?? throw new InvalidOperationException("The actor does not belong to this room.");

    public static string LocalOwnedId(CoopRun run, string actorId)
    {
        string prefix = $"coop-{run.LocalSeat}/";
        if (!actorId.StartsWith(prefix, StringComparison.Ordinal)) throw new InvalidOperationException("This is another party's turn.");
        return actorId[prefix.Length..];
    }

    public static PlayerProfile Apply(PlayerProfile profile, GameContent content, int seat, int revision, BattleCommand command)
    {
        ActiveEncounter active = profile.ActiveEncounter ?? throw new InvalidOperationException("The raid has already settled.");
        CoopRun run = active.Coop ?? throw new InvalidOperationException("No private raid.");
        if (revision != active.Commands.Count) throw new InvalidOperationException("Out-of-order or repeated co-op action.");
        BattleSession session = EncounterActions.Replay(profile, content);
        BattleChoice? choice = session.Choices().FirstOrDefault();
        if (session.Finished && seat == 0) return EncounterActions.Step(profile, content, command);
        if (choice is null || Seat(run, choice.ActorId) != seat || run.Parties.Single(x => x.Seat == seat).Helper)
            throw new InvalidOperationException("That party does not control the pending turn.");
        return EncounterActions.Step(profile, content, command);
    }
}

public sealed record CoopMessage
{
    public required string Kind { get; init; }
    public int Seat { get; init; }
    public int Revision { get; init; }
    public string? RoundId { get; init; }
    public string? Text { get; init; }
    public string? Proof { get; init; }
    public string? ContentFingerprint { get; init; }
    public string? ActivityId { get; init; }
    public int Floor { get; init; }
    public CoopParty? Party { get; init; }
    public CoopRun? Run { get; init; }
    public BattleCommand? Command { get; init; }
}

/// <summary>Bounded UTF-8 messages and challenge proof for a user-operated private LAN room.</summary>
public static class CoopCodec
{
    public const int MaximumFrameBytes = 1_048_576;
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        MaxDepth = 32, Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, false) }
    };
    public static byte[] Encode(CoopMessage message)
    {
        byte[] encoded = JsonSerializer.SerializeToUtf8Bytes(message, Options);
        if (encoded.Length > MaximumFrameBytes) throw new InvalidDataException("Private room message is too large.");
        return encoded;
    }
    public static CoopMessage Decode(byte[] data)
    {
        if (data.Length == 0 || data.Length > MaximumFrameBytes) throw new InvalidDataException("Invalid private room message size.");
        try
        {
            using JsonDocument document = JsonDocument.Parse(data, new JsonDocumentOptions { MaxDepth = 32 });
            RejectDuplicates(document.RootElement);
            CoopMessage result = JsonSerializer.Deserialize<CoopMessage>(data, Options) ?? throw new InvalidDataException("Empty message.");
            if (string.IsNullOrWhiteSpace(result.Kind) || result.Kind.Length > 24 || result.Text?.Length > 4096 || result.RoundId?.Length > 160 || result.Revision < 0 || result.Seat is < 0 or > 2)
                throw new InvalidDataException("Invalid private room message fields.");
            return result;
        }
        catch (JsonException error) { throw new InvalidDataException("Invalid private room message.", error); }
    }
    private static void RejectDuplicates(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (JsonProperty property in value.EnumerateObject())
            {
                if (!names.Add(property.Name)) throw new InvalidDataException("Repeated field in private room message.");
                RejectDuplicates(property.Value);
            }
        }
        else if (value.ValueKind == JsonValueKind.Array) foreach (JsonElement child in value.EnumerateArray()) RejectDuplicates(child);
    }
    public static string Proof(string code, string nonce) => Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(code.Replace("-", "").Trim().ToUpperInvariant()), Encoding.UTF8.GetBytes(nonce)));
    public static bool Verify(string code, string nonce, string? proof)
    {
        if (proof is null || proof.Length != 64) return false;
        try { return CryptographicOperations.FixedTimeEquals(Convert.FromHexString(Proof(code, nonce)), Convert.FromHexString(proof)); }
        catch (FormatException) { return false; }
    }
}
