namespace ScrollsAndSlots.Game.Core;

public enum SummonLocation { Active, Storage, Shrine }

/// <summary>An owned individual, never a substitute for its shared content definition.</summary>
public sealed record OwnedSummon
{
    public required string Id { get; init; }
    public required string MemberId { get; init; }
    public int CurrentGrade { get; init; }
    public int Level { get; init; } = 1;
    public long Experience { get; init; }
    public bool Awakened { get; init; }
    public bool Locked { get; init; }
    public bool Favorite { get; init; }
    public AppearanceReference? Appearance { get; init; }
    public SummonLocation Location { get; init; }
    public IReadOnlyDictionary<string, int> SkillLevels { get; init; } = new Dictionary<string, int>();
}

/// <summary>Editable policy supplied by the caller; not stored separately on every item.</summary>
public sealed record ProfileLimits
{
    public int ActiveSummons { get; init; } = 200;
    public int StoredSummons { get; init; } = 2_000;
    public int GearItems { get; init; } = 10_000;
    public int TeamSize { get; init; } = 5;
}

public sealed record PlayerProfile
{
    public int SchemaVersion { get; init; } = 2;
    public required string ProfileId { get; init; }
    public ulong NextSeed { get; init; }
    public long Gold { get; init; }
    public IReadOnlyDictionary<string, long> Materials { get; init; } = new Dictionary<string, long>();
    public IReadOnlyDictionary<string, int> PityCounters { get; init; } = new Dictionary<string, int>();
    public IReadOnlyList<OwnedSummon> Summons { get; init; } = [];
    public IReadOnlyList<string> Team { get; init; } = [];
    public IReadOnlyDictionary<string, IReadOnlyList<string>> TeamPresets { get; init; } = new Dictionary<string, IReadOnlyList<string>>();
    // Inventory is the item registry; equipped items remain here exactly once.
    // Backpack membership means no equipment owner references that item id.
    public IReadOnlyList<ItemInstance> Inventory { get; init; } = [];
    public IReadOnlyList<SoldItem> Buyback { get; init; } = [];
    public IReadOnlyDictionary<string, Dictionary<GearSlot, string>> EquipmentBySummon { get; init; } =
        new Dictionary<string, Dictionary<GearSlot, string>>(StringComparer.Ordinal);
    public int EquipmentRevision { get; init; } = 1;
    public int RuneGearRevision { get; init; } = 2;
    public int StartingEquipmentRevision { get; init; } = 1;
    public int CampaignRevision { get; init; } = 2;
    public string HomeZoneId { get; init; } = "elwynn-northshire";
    public IReadOnlyList<ClearedStage> ClearedStages { get; init; } = [];
    public ActivityProgress ActivityProgress { get; init; } = new();
    public AccountState Account { get; init; } = new();
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public JourneyProgress? Journey { get; init; }
    public PendingSummonChoice? PendingSummonChoice { get; init; }
    public ActiveEncounter? ActiveEncounter { get; init; }
    public EncounterOutcome? LastEncounter { get; init; }
}

public static class OwnedSummonRules
{
    public static int LevelCap(int grade) => grade is >= 1 and <= 6
        ? grade * 10 : throw new ArgumentOutOfRangeException(nameof(grade));

    public static (FamilyDefinition Family, FamilyMember Member) Definition(GameContent content, string memberId)
    {
        if (content.MemberDefinitions.TryGetValue(memberId, out var definition)) return definition;
        throw new InvalidDataException($"Unknown summon member '{memberId}'.");
    }

    public static OwnedSummon Create(GameContent content, string memberId, string instanceId,
        SummonLocation location = SummonLocation.Active)
    {
        (FamilyDefinition family, FamilyMember member) = Definition(content, memberId);
        var summon = new OwnedSummon
        {
            Id = instanceId, MemberId = memberId,
            CurrentGrade = member.NaturalGrade ?? family.NaturalGrade, Location = location,
        };
        Validate(summon, content);
        return summon;
    }

    public static void Validate(OwnedSummon summon, GameContent content)
    {
        if (summon is null || string.IsNullOrWhiteSpace(summon.Id) ||
            string.IsNullOrWhiteSpace(summon.MemberId) || summon.SkillLevels is null)
            throw new InvalidDataException("An owned summon needs instance/member ids and skill state.");
        (FamilyDefinition family, FamilyMember member) = Definition(content, summon.MemberId);
        int naturalGrade = member.NaturalGrade ?? family.NaturalGrade;
        if (summon.Appearance is not null && content.PlayerAppearance.For(member.Visual)?.Allows(summon.Appearance) != true)
            throw new InvalidDataException("Invalid owned appearance or changed family identity.");
        if (naturalGrade is < 1 or > 5 || summon.CurrentGrade < naturalGrade || summon.CurrentGrade > 6 ||
            summon.Level < 1 || summon.Level > LevelCap(summon.CurrentGrade) || summon.Experience < 0 ||
            !Enum.IsDefined(summon.Location))
            throw new InvalidDataException($"Summon '{summon.Id}' has invalid progression or location.");
        if (summon.Awakened && !content.Training.Awakenings.ContainsKey(summon.MemberId)) throw new InvalidDataException("This material summon cannot awaken.");
        SkillKit kit = content.SkillKits[member.SkillKitId];
        foreach ((string skillId, int level) in summon.SkillLevels)
            if (level < 1 || kit.Skills.All(x => x.Id != skillId) || level > 1 + content.Training.Skills.GetValueOrDefault(skillId, []).Count)
                throw new InvalidDataException($"Summon '{summon.Id}' has invalid skill '{skillId}'.");
    }
}

public static class PlayerProfileRules
{
    public static void Validate(PlayerProfile profile, GameContent content, ProfileLimits? limits = null)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(content);
        limits ??= new ProfileLimits();
        if (limits.ActiveSummons < 0 || limits.StoredSummons < 0 || limits.GearItems < 0 || limits.TeamSize < 1)
            throw new ArgumentOutOfRangeException(nameof(limits));
        if (profile.SchemaVersion != 2 || string.IsNullOrWhiteSpace(profile.ProfileId) || profile.Gold < 0 ||
            profile.Summons is null || profile.Team is null || profile.Inventory is null ||
            profile.EquipmentBySummon is null || profile.ClearedStages is null || profile.Materials is null || profile.PityCounters is null)
            throw new InvalidDataException("Invalid profile header or missing collections.");

        TeamPresets.Validate(profile, limits.TeamSize);

        if (profile.Materials.Any(x => string.IsNullOrWhiteSpace(x.Key) || x.Value < 0) ||
            profile.PityCounters.Any(x => string.IsNullOrWhiteSpace(x.Key) || x.Value < 0))
            throw new InvalidDataException("Invalid material wallet or pity counters.");

        if (profile.Buyback is null || profile.Buyback.Count > content.GearSystems.BuybackCapacity ||
            profile.Buyback.Select(x => x.Item.Id).Distinct().Count() != profile.Buyback.Count)
            throw new InvalidDataException("Invalid buyback list.");
        foreach (SoldItem sold in profile.Buyback)
        {
            if (sold.Price < 0 || profile.Inventory.Any(x => x.Id == sold.Item.Id) || !content.Items.TryGetValue(sold.Item.DefinitionId, out ItemDefinition? definition) || definition.Slot != sold.Item.Slot || definition.OccupiesBothHands != sold.Item.OccupiesBothHands)
                throw new InvalidDataException("Invalid sold item.");
            ItemRules.Validate(sold.Item, content.GearRules);
            GearSystems.Validate(sold.Item, content);
        }
        var summons = new Dictionary<string, OwnedSummon>(StringComparer.Ordinal);
        foreach (OwnedSummon summon in profile.Summons)
        {
            OwnedSummonRules.Validate(summon, content);
            if (!summons.TryAdd(summon.Id, summon))
                throw new InvalidDataException($"Repeated summon instance '{summon.Id}'.");
        }
        if (profile.Summons.Count(x => x.Location == SummonLocation.Active) > limits.ActiveSummons ||
            profile.Summons.Count(x => x.Location == SummonLocation.Storage) > limits.StoredSummons ||
            profile.Inventory.Count > limits.GearItems)
            throw new InvalidDataException("Profile capacity exceeded; shrine holding has no capacity limit.");
        if (profile.Team.Count > limits.TeamSize || profile.Team.Distinct(StringComparer.Ordinal).Count() != profile.Team.Count)
            throw new InvalidDataException("A team must fit its limit and use distinct owned instances.");
        foreach (string id in profile.Team)
            if (string.IsNullOrWhiteSpace(id) || !summons.TryGetValue(id, out OwnedSummon? summon) ||
                summon.Location != SummonLocation.Active)
                throw new InvalidDataException($"Team member '{id}' is not an active owned summon.");

        var items = new Dictionary<string, ItemInstance>(StringComparer.Ordinal);
        foreach (ItemInstance item in profile.Inventory)
        {
            if (item is null || string.IsNullOrWhiteSpace(item.Id) || item.MainStat is null || item.Substats is null || item.Substats.Any(x => x is null))
                throw new InvalidDataException("An inventory item is malformed.");
            ItemRules.Validate(item, content.GearRules);
            GearSystems.Validate(item, content);
            if (!Enum.IsDefined(item.Quality) || !items.TryAdd(item.Id, item) ||
                !content.Items.TryGetValue(item.DefinitionId, out ItemDefinition? definition) ||
                definition.Slot != item.Slot || definition.OccupiesBothHands != item.OccupiesBothHands)
                throw new InvalidDataException($"Item '{item.Id}' is duplicated or disagrees with content.");
        }

        var owners = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach ((string summonId, Dictionary<GearSlot, string> equipment) in profile.EquipmentBySummon)
        {
            if (equipment is null || !summons.TryGetValue(summonId, out OwnedSummon? summon) ||
                summon.Location == SummonLocation.Shrine)
                throw new InvalidDataException($"Equipment owner '{summonId}' must be a claimed summon.");
            foreach ((GearSlot slot, string itemId) in equipment)
            {
                if (!Enum.IsDefined(slot) || string.IsNullOrWhiteSpace(itemId) ||
                    !items.TryGetValue(itemId, out ItemInstance? item))
                    throw new InvalidDataException($"Summon '{summonId}' equips an unknown slot/item.");
                if (!GearSystems.CanWear(content, summon, item)) throw new InvalidDataException("Summon lacks armor proficiency.");
                if (item.Slot != slot && !(item.OccupiesBothHands && slot == GearSlot.OffHand))
                    throw new InvalidDataException($"Item '{itemId}' cannot occupy '{slot}'.");
                if (owners.TryGetValue(itemId, out string? owner) && owner != summonId)
                    throw new InvalidDataException($"Item '{itemId}' is equipped by more than one summon.");
                owners[itemId] = summonId;
                if (item.OccupiesBothHands &&
                    (equipment.GetValueOrDefault(GearSlot.MainHand) != itemId ||
                     equipment.GetValueOrDefault(GearSlot.OffHand) != itemId))
                    throw new InvalidDataException($"Two-handed item '{itemId}' must occupy both hands of one summon.");
            }
        }

        foreach (var loadout in profile.EquipmentBySummon.Values)
            if (loadout.Values.Distinct().Count(id => profile.Inventory.Any(i => i.Id == id && RuneEquipment.IsCore(i.Slot) && i.SetId == "echo")) > 1)
                throw new InvalidDataException("Only one Echo inscription may be equipped per summon.");
        if (profile.RuneGearRevision != 2 || profile.StartingEquipmentRevision is < 0 or > 1 || profile.EquipmentRevision != 1 || profile.CampaignRevision != 2 || !content.Zones.TryGetValue(profile.HomeZoneId, out ZoneDefinition? home) || !home.Enabled || !home.IsHome)
            throw new InvalidDataException("Invalid campaign revision or refuge.");
        ActivityService.ValidateProgress(profile, content);
        AccountServices.Validate(profile, content);
        SummonerJourney.Validate(profile, content);
        SelectionSummoning.ValidatePending(profile, content);
        if (profile.LastEncounter is { } outcome && (string.IsNullOrWhiteSpace(outcome.EncounterId) || string.IsNullOrWhiteSpace(outcome.Name) ||
            outcome.Gold < 0 || outcome.ExperiencePerParticipant < 0 || outcome.Score < 0 || outcome.Materials is null || outcome.Materials.Any(x => string.IsNullOrWhiteSpace(x.Key) || x.Value < 0) ||
            outcome.Battle is null || outcome.Battle.Events is null || outcome.Battle.TotalEventCount < 0 || outcome.Battle.Turns is < 0 or > 10001 || outcome.Battle.WavesCleared is < 0 or > 5 ||
            outcome.Battle.Events.Count > 1000000 || outcome.Battle.Events.Any(x => x is null || x.TargetHealth < 0 || x.Wave is < 1 or > 5 || x.Turn is < 0 or > 10001 || x.ActorSide is < 0 or > 1 || x.TargetSide is < 0 or > 1)))
            throw new InvalidDataException("Invalid encounter result.");
        EncounterActions.ValidateActive(profile);
        if (profile.ActiveEncounter is { } expedition && expedition.WorldBossRoster.Count > 0)
        {
            if (expedition.ActivityId is null || ActivityService.Definition(content, expedition.ActivityId).Kind != ActivityKind.WorldBoss || expedition.Coop is not null || expedition.Commands.Count > 0)
                throw new InvalidDataException("Invalid world boss expedition state.");
            WorldBossService.ValidateRoster(profile, content, expedition.WorldBossRoster);
        }
        if (profile.ActiveEncounter?.Coop is { } coop) CooperativeRaids.Validate(coop, content, ActivityService.Definition(content, profile.ActiveEncounter.ActivityId!));
        if (profile.ClearedStages.Distinct().Count() != profile.ClearedStages.Count)
            throw new InvalidDataException("A profile repeats a cleared stage.");
        foreach (ClearedStage stage in profile.ClearedStages)
            if (stage is null || string.IsNullOrWhiteSpace(stage.ZoneId) || !content.Zones.TryGetValue(stage.ZoneId, out ZoneDefinition? zone) ||
                !content.Difficulties.ContainsKey(stage.Difficulty) || zone.Stages.All(x => x.Number != stage.StageNumber))
                throw new InvalidDataException("A cleared stage references unknown content.");
    }

    public static string? EquipmentOwner(PlayerProfile profile, string itemId) =>
        profile.EquipmentBySummon.FirstOrDefault(x => x.Value.ContainsValue(itemId)).Key;

    public static IReadOnlyList<ItemInstance> Backpack(PlayerProfile profile)
    {
        var equipped = profile.EquipmentBySummon.Values.SelectMany(x => x.Values).ToHashSet(StringComparer.Ordinal);
        return profile.Inventory.Where(x => !equipped.Contains(x.Id)).ToArray();
    }

    /// <summary>Transfer a unique item; displaced gear returns to the backpack. Input is unchanged.</summary>
    public static PlayerProfile Equip(PlayerProfile profile, GameContent content, string summonId, string itemId,
        ProfileLimits? limits = null)
    {
        Validate(profile, content, limits);
        OwnedSummon target = profile.Summons.SingleOrDefault(x => x.Id == summonId)
            ?? throw new InvalidOperationException("The target summon is not owned.");
        if (target.Location == SummonLocation.Shrine)
            throw new InvalidOperationException("Claim a summon before equipping it.");
        var inventory = new Inventory();
        foreach (ItemInstance item in profile.Inventory) inventory.Add(item);
        ItemInstance chosen = inventory.Get(itemId);
        if (!GearSystems.CanWear(content, target, chosen)) throw new InvalidOperationException("This summon lacks the item's armor proficiency.");
        long transferCost = EquipmentOwner(profile, itemId) == summonId ? 0 : content.GearSystems.TransferGoldCost;
        if (profile.Gold < transferCost) throw new InvalidOperationException("Not enough gold to transfer equipment.");
        var equipment = CopyEquipment(profile);
        foreach (Dictionary<GearSlot, string> slots in equipment.Values)
            foreach (GearSlot slot in slots.Where(x => x.Value == itemId).Select(x => x.Key).ToArray())
                slots.Remove(slot);
        var loadout = new EquipmentLoadout();
        if (equipment.TryGetValue(summonId, out Dictionary<GearSlot, string>? current))
            foreach (string id in current.Values.Distinct(StringComparer.Ordinal)) loadout.Equip(inventory, id);
        loadout.Equip(inventory, itemId);
        equipment[summonId] = loadout.Equipped.ToDictionary(x => x.Key, x => x.Value);
        PlayerProfile result = profile with { EquipmentBySummon = equipment, Gold = profile.Gold - transferCost };
        Validate(result, content, limits);
        return result;
    }

    public static PlayerProfile Unequip(PlayerProfile profile, GameContent content, string summonId, GearSlot slot,
        ProfileLimits? limits = null)
    {
        Validate(profile, content, limits);
        if (!Enum.IsDefined(slot) || profile.Summons.All(x => x.Id != summonId))
            throw new InvalidOperationException("Unknown summon or equipment slot.");
        var equipment = CopyEquipment(profile);
        if (equipment.TryGetValue(summonId, out Dictionary<GearSlot, string>? slots) && slots.TryGetValue(slot, out string? itemId))
            foreach (GearSlot occupied in slots.Where(x => x.Value == itemId).Select(x => x.Key).ToArray())
                slots.Remove(occupied);
        PlayerProfile result = profile with { EquipmentBySummon = equipment };
        Validate(result, content, limits);
        return result;
    }

    private static Dictionary<string, Dictionary<GearSlot, string>> CopyEquipment(PlayerProfile profile) =>
        profile.EquipmentBySummon.ToDictionary(x => x.Key,
            x => new Dictionary<GearSlot, string>(x.Value), StringComparer.Ordinal);
}
