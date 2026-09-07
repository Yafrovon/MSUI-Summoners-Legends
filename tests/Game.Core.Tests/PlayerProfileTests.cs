namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class PlayerProfileTests
{
    private static GameContent Content => TestContent.Value;
    private static OwnedSummon Summon(string id, SummonLocation location = SummonLocation.Active) =>
        OwnedSummonRules.Create(Content, "warrior-fire", id, location);
    private static ItemInstance Item(GearSlot slot, ulong seed = 17, bool twoHands = false) =>
        ItemRoller.Roll(Content.Items.Values.First(x => x.Slot == slot && x.OccupiesBothHands == twoHands),
            3, ItemQuality.Rare, seed, Content.GearRules);
    private static PlayerProfile Profile(params ItemInstance[] items) => new()
    {
        ProfileId = "test-profile", NextSeed = 83, Gold = 250,
        Summons = [Summon("first"), Summon("second")], Team = ["second", "first"], Inventory = items,
    };

    [Fact]
    public void SameMemberCanHaveTwoIndependentOwnedInstances()
    {
        PlayerProfile profile = Profile();
        PlayerProfileRules.Validate(profile, Content);
        Assert.Equal(profile.Summons[0].MemberId, profile.Summons[1].MemberId);
        Assert.NotEqual(profile.Summons[0].Id, profile.Summons[1].Id);
        Assert.Throws<InvalidDataException>(() => PlayerProfileRules.Validate(profile with
        {
            Summons = [profile.Summons[0], profile.Summons[0]],
        }, Content));
    }

    [Theory]
    [InlineData(1, 10)] [InlineData(2, 20)] [InlineData(3, 30)]
    [InlineData(4, 40)] [InlineData(5, 50)] [InlineData(6, 60)]
    public void CurrentStarsDetermineLevelCap(int grade, int cap) =>
        Assert.Equal(cap, OwnedSummonRules.LevelCap(grade));

    [Fact]
    public void InvalidProgressionAndUnknownMembersAreRejected()
    {
        OwnedSummon summon = Summon("first");
        Assert.Throws<InvalidDataException>(() => OwnedSummonRules.Validate(summon with { CurrentGrade = 2 }, Content));
        Assert.Throws<InvalidDataException>(() => OwnedSummonRules.Validate(summon with { Level = 31 }, Content));
        Assert.Throws<InvalidDataException>(() => OwnedSummonRules.Validate(summon with { Experience = -1 }, Content));
        Assert.Throws<InvalidDataException>(() => OwnedSummonRules.Validate(summon with { MemberId = "missing" }, Content));
        OwnedSummonRules.Validate(summon with { CurrentGrade = 6, Level = 60 }, Content);
    }

    [Fact]
    public void TeamRequiresClaimedActiveDistinctInstances()
    {
        PlayerProfile profile = Profile();
        Assert.Throws<InvalidDataException>(() => PlayerProfileRules.Validate(profile with { Team = ["first", "first"] }, Content));
        Assert.Throws<InvalidDataException>(() => PlayerProfileRules.Validate(profile with { Team = ["missing"] }, Content));
        foreach (SummonLocation location in new[] { SummonLocation.Storage, SummonLocation.Shrine })
            Assert.Throws<InvalidDataException>(() => PlayerProfileRules.Validate(profile with
            {
                Summons = [Summon("first", location), Summon("second")],
            }, Content));
    }

    [Fact]
    public void TransfersMoveOneItemWithoutMutatingTheOriginalProfile()
    {
        ItemInstance helmet = Item(GearSlot.Head);
        PlayerProfile original = Profile(helmet);
        PlayerProfile first = PlayerProfileRules.Equip(original, Content, "first", helmet.Id);
        PlayerProfile second = PlayerProfileRules.Equip(first, Content, "second", helmet.Id);
        Assert.Null(PlayerProfileRules.EquipmentOwner(original, helmet.Id));
        Assert.Equal("first", PlayerProfileRules.EquipmentOwner(first, helmet.Id));
        Assert.Equal("second", PlayerProfileRules.EquipmentOwner(second, helmet.Id));
        Assert.Empty(PlayerProfileRules.Backpack(second));
        Assert.Single(second.Inventory);
        Assert.Equal(original.Gold, second.Gold);
        Assert.Equal(original.NextSeed, second.NextSeed);
        Assert.Empty(second.EquipmentBySummon["first"]);
    }

    [Fact]
    public void AnItemCannotBeOwnedByTwoEquipmentLoadouts()
    {
        ItemInstance helmet = Item(GearSlot.Head);
        PlayerProfile invalid = Profile(helmet) with
        {
            EquipmentBySummon = new Dictionary<string, Dictionary<GearSlot, string>>
            {
                ["first"] = new() { [GearSlot.Head] = helmet.Id },
                ["second"] = new() { [GearSlot.Head] = helmet.Id },
            },
        };
        Assert.Throws<InvalidDataException>(() => PlayerProfileRules.Validate(invalid, Content));
        Assert.Throws<InvalidDataException>(() => ProfileSaveService.Serialize(invalid, Content));
    }

    [Fact]
    public void TwoHandedTransferAndOffHandReplacementReleaseBothSlots()
    {
        ItemInstance weapon = Item(GearSlot.MainHand, 20, twoHands: true);
        ItemInstance shield = Item(GearSlot.OffHand, 21);
        PlayerProfile profile = PlayerProfileRules.Equip(Profile(weapon, shield), Content, "first", weapon.Id);
        Assert.Equal(weapon.Id, profile.EquipmentBySummon["first"][GearSlot.OffHand]);
        profile = PlayerProfileRules.Equip(profile, Content, "second", weapon.Id);
        Assert.Empty(profile.EquipmentBySummon["first"]);
        profile = PlayerProfileRules.Equip(profile, Content, "second", shield.Id);
        Assert.False(profile.EquipmentBySummon["second"].ContainsKey(GearSlot.MainHand));
        Assert.Equal(shield.Id, profile.EquipmentBySummon["second"][GearSlot.OffHand]);
        Assert.Contains(PlayerProfileRules.Backpack(profile), x => x.Id == weapon.Id);
        profile = PlayerProfileRules.Equip(profile, Content, "second", weapon.Id);
        profile = PlayerProfileRules.Unequip(profile, Content, "second", GearSlot.OffHand);
        Assert.Empty(profile.EquipmentBySummon["second"]);
        Assert.Equal(2, PlayerProfileRules.Backpack(profile).Count);
    }

    [Fact]
    public void HalfEquippedTwoHanderAndUnclaimedOwnerAreInvalid()
    {
        ItemInstance weapon = Item(GearSlot.MainHand, twoHands: true);
        PlayerProfile profile = Profile(weapon) with
        {
            EquipmentBySummon = new Dictionary<string, Dictionary<GearSlot, string>>
            {
                ["first"] = new() { [GearSlot.MainHand] = weapon.Id },
            },
        };
        Assert.Throws<InvalidDataException>(() => PlayerProfileRules.Validate(profile, Content));
        profile = Profile(weapon) with { Summons = [Summon("first", SummonLocation.Shrine)], Team = [] };
        Assert.Throws<InvalidOperationException>(() => PlayerProfileRules.Equip(profile, Content, "first", weapon.Id));
    }

    [Fact]
    public void CapacityPolicyDoesNotCapShrineHolding()
    {
        var limits = new ProfileLimits { ActiveSummons = 1, StoredSummons = 1, GearItems = 0 };
        Assert.Throws<InvalidDataException>(() => PlayerProfileRules.Validate(Profile(), Content, limits));
        PlayerProfile shrine = Profile() with
        {
            Summons = Enumerable.Range(0, 20).Select(x => Summon($"pending-{x}", SummonLocation.Shrine)).ToArray(),
            Team = [],
        };
        PlayerProfileRules.Validate(shrine, Content, limits);
    }

    [Fact]
    public void SaveRoundTripPreservesTeamOrderIndividualStateAndOwnership()
    {
        ItemInstance item = Item(GearSlot.Head);
        PlayerProfile profile = PlayerProfileRules.Equip(Profile(item), Content, "second", item.Id);
        profile = profile with
        {
            Summons = [profile.Summons[0] with { Level = 17, Locked = true, Favorite = true }, profile.Summons[1]],
            ClearedStages = [new ClearedStage("elwynn-northshire", GameDifficulty.Normal, 1)],
        };
        string json = ProfileSaveService.Serialize(profile, Content);
        PlayerProfile loaded = ProfileSaveService.Deserialize(json, Content);
        Assert.Equal(json, ProfileSaveService.Serialize(loaded, Content));
        Assert.Equal(new[] { "second", "first" }, loaded.Team);
        Assert.Equal(17, loaded.Summons.Single(x => x.Id == "first").Level);
        Assert.True(loaded.Summons.Single(x => x.Id == "first").Locked);
        Assert.Equal("second", PlayerProfileRules.EquipmentOwner(loaded, item.Id));
        Assert.Equal(profile.NextSeed, loaded.NextSeed);
    }

    [Theory]
    [InlineData("{\"schemaVersion\":3,\"profileId\":\"x\"}")]
    [InlineData("{\"schemaVersion\":2,\"profileId\":\"x\",\"gold\":1,\"gold\":2}")]
    [InlineData("{\"schemaVersion\":2,\"profileId\":\"x\",\"unknown\":true}")]
    [InlineData("{\"schemaVersion\":2,\"profileId\":\"x\",\"summons\":null}")]
    [InlineData("[]")]
    public void InvalidSaveDataIsRejectedRatherThanDiscarded(string json) =>
        Assert.Throws<InvalidDataException>(() => ProfileSaveService.Deserialize(json, Content));

    [Fact]
    public void LegacyMigrationRequiresExplicitRealOwners()
    {
        ItemInstance item = Item(GearSlot.Head);
        var legacy = new GameSaveV1
        {
            ProfileId = "old-profile", NextSeed = 42, Inventory = [item],
            EquipmentByUnit = new() { ["old-owner"] = new() { [GearSlot.Head] = item.Id } },
        };
        Assert.Throws<InvalidDataException>(() => ProfileSaveService.MigrateV1(legacy, [], [], Content));
        PlayerProfile migrated = ProfileSaveService.MigrateV1(legacy, [Summon("old-owner")], ["old-owner"], Content);
        Assert.Equal("old-owner", PlayerProfileRules.EquipmentOwner(migrated, item.Id));
        Assert.Equal(42UL, migrated.NextSeed);
        Assert.Equal(2, migrated.SchemaVersion);
    }

    [Fact]
    public void HistoricalHellNameReadsButOnlyHeroicIsWritten()
    {
        PlayerProfile profile = Profile() with
        {
            ClearedStages = [new ClearedStage("elwynn-northshire", GameDifficulty.Heroic, 1)],
        };
        string json = ProfileSaveService.Serialize(profile, Content);
        Assert.Contains("\"heroic\"", json);
        PlayerProfile loaded = ProfileSaveService.Deserialize(json.Replace("\"heroic\"", "\"hell\""), Content);
        Assert.Equal(GameDifficulty.Heroic, Assert.Single(loaded.ClearedStages).Difficulty);
        Assert.DoesNotContain("\"hell\"", ProfileSaveService.Serialize(loaded, Content));
    }

    [Fact]
    public void ReplacingSaveRetainsThePreviousProfileAndRejectsBadWritesFirst()
    {
        string directory = Path.Combine(Path.GetTempPath(), $"profile-test-{Guid.NewGuid():N}");
        string path = Path.Combine(directory, "profile.json");
        try
        {
            ProfileSaveService.SaveFile(path, Profile(), Content);
            ProfileSaveService.SaveFile(path, Profile() with { Gold = 999 }, Content);
            Assert.Equal(999L, ProfileSaveService.LoadFile(path, Content).Gold);
            Assert.Equal(250L, ProfileSaveService.LoadFile(path + ".bak", Content).Gold);
            Assert.Throws<InvalidDataException>(() => ProfileSaveService.SaveFile(path, Profile() with { Gold = -1 }, Content));
            Assert.Equal(999L, ProfileSaveService.LoadFile(path, Content).Gold);
            Assert.Empty(Directory.GetFiles(directory, "*.tmp"));
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        }
    }
}
