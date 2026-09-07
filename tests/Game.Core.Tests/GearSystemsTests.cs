namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class GearSystemsTests
{
    private static readonly GameContent Content = TestContent.Value;
    private static PlayerProfile Profile() => ProfileActions.NewGame(Content, "workshop", 900) with
    {
        Inventory = [], EquipmentBySummon = new Dictionary<string, Dictionary<GearSlot, string>>(),
        Gold = 1_000_000, Materials = new Dictionary<string, long> { ["enchanting-gem"] = 50, ["grindstone"] = 50, ["arcane-dust"] = 500 },
    };
    private static ItemInstance Item(int index = 0) => ItemRoller.Roll(Content.Items.Values.ElementAt(index), 6, ItemQuality.Legendary, (ulong)index + 1000, Content.GearRules);

    [Fact]
    public void SellingIsAtomicProtectedGearCannotBeLostAndBuybackRestoresTheExactItem()
    {
        ItemInstance first = Item(), second = Item(1) with { Locked = true };
        PlayerProfile profile = Profile() with { Inventory = [first, second] };
        Assert.Throws<InvalidOperationException>(() => GearSystems.SellMany(profile, Content, [first.Id, second.Id]));
        Assert.Equal(2, profile.Inventory.Count); Assert.Empty(profile.Buyback);
        PlayerProfile sold = GearSystems.SellMany(profile, Content, [first.Id]);
        Assert.Single(sold.Inventory); Assert.Single(sold.Buyback);
        PlayerProfile saved = ProfileSaveService.Deserialize(ProfileSaveService.Serialize(sold, Content), Content);
        PlayerProfile restored = GearSystems.Buyback(saved, Content, first.Id);
        Assert.Equal(profile.Gold, restored.Gold);
        Assert.Equal(ProfileSaveService.Serialize(profile, Content), ProfileSaveService.Serialize(restored, Content));
        Assert.Throws<InvalidOperationException>(() => GearSystems.Buyback(restored, Content, first.Id));
    }

    [Fact]
    public void GemPinsOnePositionAndGrindNeverReducesOrExceedsItsCeiling()
    {
        ItemInstance item = Item();
        PlayerProfile profile = Profile() with { Inventory = [item] };
        StatKind replacement = Content.GearRules.ForSlot(item.Slot).AllowedSubstats.First(x => x != item.MainStat.Kind && item.Substats.All(s => s.Kind != x));
        profile = GearSystems.Refine(profile, Content, item.Id, 0, replacement, false);
        Assert.Equal(0, profile.Inventory[0].EnchantedSlot);
        Assert.Equal(replacement, profile.Inventory[0].Substats[0].Kind);
        Assert.Throws<InvalidOperationException>(() => GearSystems.Refine(profile, Content, item.Id, 1, replacement, false));
        int position = profile.Inventory[0].Substats.ToList().FindIndex(x => Content.GearSystems.GrindMax.ContainsKey(x.Kind));
        StatKind stat = profile.Inventory[0].Substats[position].Kind;
        int last = 0, max = Content.GearSystems.GrindMax[stat];
        for (int attempt = 0; attempt < 20 && last < max; attempt++)
        {
            profile = GearSystems.Refine(profile, Content, item.Id, position, stat, true);
            int current = profile.Inventory[0].Grinds[stat]; Assert.InRange(current, last, max); last = current;
        }
        Assert.True(last > 0);
        Assert.Equal(49, profile.Materials["enchanting-gem"]);
        PlayerProfile restored = ProfileSaveService.Deserialize(ProfileSaveService.Serialize(profile, Content), Content);
        Assert.Equal(profile.Inventory[0].Grinds[stat], restored.Inventory[0].Grinds[stat]);
    }

    [Fact]
    public void InnatesCanOccurAtEveryQualityAndNeverDuplicateOtherStats()
    {
        foreach (ItemQuality quality in Enum.GetValues<ItemQuality>())
        {
            var samples = Enumerable.Range(1, 150).Select(seed => GearSystems.AddRollProperties(ItemRoller.Roll(Content.Items.Values.First(), 6, quality, (ulong)seed, Content.GearRules), Content)).ToArray();
            Assert.Contains(samples, x => x.Innate is not null); Assert.Contains(samples, x => x.Innate is null);
            foreach (ItemInstance item in samples) ItemRules.Validate(ItemUpgrader.UpgradeTo(item, 12, Content.GearRules), Content.GearRules);
        }
    }

    [Fact]
    public void TwoHanderCountsTwiceForSetsButItsStatsApplyOnlyOnce()
    {
        PlayerProfile profile = Profile(); string owner = profile.Team[0];
        ItemDefinition[] definitions = [Content.Items.Values.First(x => x.OccupiesBothHands),
            Content.Items.Values.First(x => x.Slot == GearSlot.Head), Content.Items.Values.First(x => x.Slot == GearSlot.Shoulder)];
        var items = definitions.Select((d, i) => ItemRoller.Roll(d, 6, ItemQuality.Legendary, (ulong)i + 100, Content.GearRules) with { SetId = "warband" }).ToArray();
        profile = profile with { Inventory = items };
        foreach (ItemInstance item in items) profile = PlayerProfileRules.Equip(profile, Content, owner, item.Id);
        Assert.Equal(1, GearSystems.ActiveSets(profile, Content, owner).Single().Count);
        CombatStats otherBase = ProfileActions.Unit(profile, Content, profile.Team[1], false).Stats;
        CombatStats otherTeam = ProfileActions.Team(profile, Content)[1].Stats;
        // The existing leader also supplies a bonus, so compare with the same leader and gear lacking sets.
        PlayerProfile noSet = profile with { Inventory = items.Select(x => x with { SetId = (string?)null }).ToArray() };
        Assert.Equal(otherBase.Attack * 8 / 100, otherTeam.Attack - ProfileActions.Team(noSet, Content)[1].Stats.Attack);
        Assert.Equal(ProfileActions.Unit(noSet, Content, owner).Stats, ProfileActions.Unit(profile, Content, owner).Stats);
        Assert.Equal(3, profile.Inventory.Count);
    }

    [Fact]
    public void CraftAndSalvageConsumeResourcesWithoutOverdrawOrDuplicatingSeeds()
    {
        PlayerProfile profile = Profile();
        PlayerProfile crafted = GearSystems.Craft(profile, Content, Content.Items.Values.First(x => x.Slot == GearSlot.Chest).Id, "fury");
        ItemInstance item = crafted.Inventory.Single();
        Assert.Equal("fury", item.SetId); Assert.InRange(item.Stars, 4, 6); Assert.Equal(profile.NextSeed + 1, crafted.NextSeed);
        Assert.True(crafted.Materials["arcane-dust"] < profile.Materials["arcane-dust"]);
        PlayerProfile salvaged = GearSystems.SellMany(crafted, Content, [item.Id], true);
        Assert.Empty(salvaged.Inventory); Assert.Empty(salvaged.Buyback); Assert.Equal(crafted.Gold, salvaged.Gold);
        Assert.Throws<InvalidOperationException>(() => GearSystems.Craft(profile with { Gold = 0 }, Content, item.DefinitionId, "fury"));
    }

    [Fact]
    public void SearchAndSuggestionsDoNotMoveEquipmentOrChangeTheProfile()
    {
        PlayerProfile profile = Profile() with { Inventory = [Item(), Item(1) with { Locked = true }] };
        string before = ProfileSaveService.Serialize(profile, Content);
        Assert.Single(GearSystems.Search(profile, Content, new GearSearch { UnlockedOnly = true }));
        Assert.Equal(2, GearSystems.Suggest(profile, Content, profile.Team[0], GearSlot.Head, StatKind.Speed).Count);
        Assert.Equal(before, ProfileSaveService.Serialize(profile, Content));
    }
}
