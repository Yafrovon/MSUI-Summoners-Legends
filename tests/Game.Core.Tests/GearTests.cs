namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class GearTests
{
    [Theory]
    [InlineData(ItemQuality.Common, 0)]
    [InlineData(ItemQuality.Uncommon, 1)]
    [InlineData(ItemQuality.Rare, 2)]
    [InlineData(ItemQuality.Epic, 3)]
    [InlineData(ItemQuality.Legendary, 4)]
    public void QualitySetsExactStartingSubstatCount(ItemQuality quality, int expected)
    {
        ItemDefinition definition = TestContent.Value.Items.Values.First(x => x.Slot == GearSlot.Neck);
        ItemInstance item = ItemRoller.Roll(definition, 3, quality, 42, TestContent.Value.GearRules);
        Assert.Equal(expected, item.Substats.Count);
    }

    [Fact]
    public void RollsAreSeededDistinctAndNeverDuplicateMainStat()
    {
        foreach (ItemDefinition definition in TestContent.Value.Items.Values.Take(34))
        {
            for (ulong seed = 0; seed < 20; seed++)
            {
                ItemInstance first = ItemRoller.Roll(
                    definition, 6, ItemQuality.Legendary, seed, TestContent.Value.GearRules);
                ItemInstance second = ItemRoller.Roll(
                    definition, 6, ItemQuality.Legendary, seed, TestContent.Value.GearRules);
                Assert.Equal(first.MainStat, second.MainStat);
                Assert.Equal(first.Substats, second.Substats);
                Assert.Equal(4, first.Substats.Select(x => x.Kind).Distinct().Count());
                Assert.DoesNotContain(first.Substats, x => x.Kind == first.MainStat.Kind);
            }
        }
    }

    [Fact]
    public void MilestonesAddMissingStatsThenUpgradeExistingAtPlusTwelve()
    {
        ItemDefinition definition = TestContent.Value.Items.Values.First(x => x.Slot == GearSlot.Wrist);
        ItemInstance common = ItemRoller.Roll(
            definition, 4, ItemQuality.Common, 1234, TestContent.Value.GearRules);
        int baseMain = common.MainStat.Value;

        ItemInstance plusThree = ItemUpgrader.UpgradeTo(common, 3, TestContent.Value.GearRules);
        ItemInstance plusSix = ItemUpgrader.UpgradeTo(common, 6, TestContent.Value.GearRules);
        ItemInstance plusNine = ItemUpgrader.UpgradeTo(common, 9, TestContent.Value.GearRules);
        ItemInstance plusTwelve = ItemUpgrader.UpgradeTo(common, 12, TestContent.Value.GearRules);
        Assert.Single(plusThree.Substats);
        Assert.Equal(2, plusSix.Substats.Count);
        Assert.Equal(3, plusNine.Substats.Count);
        Assert.Equal(4, plusTwelve.Substats.Count);
        Assert.True(plusTwelve.MainStat.Value > baseMain);
        Assert.Throws<InvalidOperationException>(() =>
            ItemUpgrader.UpgradeOne(plusTwelve, TestContent.Value.GearRules));

        ItemInstance legendary = ItemRoller.Roll(
            definition, 4, ItemQuality.Legendary, 5678, TestContent.Value.GearRules);
        int initialTotal = legendary.Substats.Sum(x => x.Value);
        ItemInstance upgraded = ItemUpgrader.UpgradeTo(legendary, 12, TestContent.Value.GearRules);
        Assert.Equal(4, upgraded.Substats.Count);
        Assert.True(upgraded.Substats.Sum(x => x.Value) > initialTotal);
    }

    [Fact]
    public void InventoryAndTwoHandedEquipmentRespectTheSeventeenSlots()
    {
        ItemDefinition baseDefinition = TestContent.Value.Items.Values.First(x => x.Slot == GearSlot.MainHand);
        ItemDefinition twoHanderDefinition = baseDefinition with
        {
            Id = "test-two-hander",
            OccupiesBothHands = true,
        };
        ItemInstance twoHander = ItemRoller.Roll(
            twoHanderDefinition, 2, ItemQuality.Common, 99, TestContent.Value.GearRules);
        var inventory = new Inventory();
        inventory.Add(twoHander);
        var equipment = new EquipmentLoadout();
        equipment.Equip(inventory, twoHander.Id);
        Assert.Equal(twoHander.Id, equipment.Equipped[GearSlot.MainHand]);
        Assert.Equal(twoHander.Id, equipment.Equipped[GearSlot.OffHand]);
        Assert.Equal(GearVisualType.Water, equipment.VisualTypeFor(GearSlot.MainHand, Element.Water));
        equipment.Unequip(GearSlot.OffHand);
        Assert.Empty(equipment.Equipped);
    }

    [Fact]
    public void TwoHandersDoubleMainAndSubstatMagnitudeButNotSubstatCount()
    {
        ItemDefinition oneHanded = TestContent.Value.Items.Values.First(x => x.Slot == GearSlot.MainHand);
        ItemDefinition twoHanded = oneHanded with { Id = "test-two-handed-roll", OccupiesBothHands = true };
        ItemInstance one = ItemRoller.Roll(
            oneHanded, 5, ItemQuality.Legendary, 765, TestContent.Value.GearRules);
        ItemInstance two = ItemRoller.Roll(
            twoHanded, 5, ItemQuality.Legendary, 765, TestContent.Value.GearRules);
        Assert.Equal(one.MainStat.Kind, two.MainStat.Kind);
        Assert.Equal(one.MainStat.Value * 2, two.MainStat.Value);
        Assert.Equal(4, one.Substats.Count);
        Assert.Equal(4, two.Substats.Count);
        for (int index = 0; index < one.Substats.Count; index++)
        {
            Assert.Equal(one.Substats[index].Kind, two.Substats[index].Kind);
            Assert.Equal(one.Substats[index].Value * 2, two.Substats[index].Value);
        }

        ItemInstance onePlusThree = ItemUpgrader.UpgradeTo(one, 3, TestContent.Value.GearRules);
        ItemInstance twoPlusThree = ItemUpgrader.UpgradeTo(two, 3, TestContent.Value.GearRules);
        Assert.Equal(
            (onePlusThree.MainStat.Value - one.MainStat.Value) * 2,
            twoPlusThree.MainStat.Value - two.MainStat.Value);
    }
}
