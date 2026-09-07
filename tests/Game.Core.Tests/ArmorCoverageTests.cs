namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class ArmorCoverageTests
{
    private static readonly GearSlot[] BodySlots =
        [GearSlot.Head, GearSlot.Shoulder, GearSlot.Chest, GearSlot.Wrist,
         GearSlot.Hands, GearSlot.Waist, GearSlot.Legs, GearSlot.Feet];

    [Fact]
    public void EveryArmorClassCanFarmEveryBodySlotOnceItOpens()
    {
        GameContent content = TestContent.Value;
        foreach (GearSlot slot in BodySlots)
        {
            ZoneDefinition zone = content.Zone(slot is GearSlot.Head or GearSlot.Shoulder ? "stranglethorn-vale" : "elwynn-northshire");
            StageDefinition stage = Assert.Single(zone.Stages.Where(x => x.TargetSlot == slot));
            var droppedClasses = new HashSet<string>();
            for (ulong seed = 0; seed < 500; seed++)
            {
                ItemInstance drop = LootGenerator.RollStageDrop(content, zone, stage, GameDifficulty.Normal, seed);
                droppedClasses.Add(content.Items[drop.DefinitionId].Visual!.ArmorClass!);
            }
            Assert.Equal(new[] { "Cloth", "Leather", "Mail", "Plate" }, droppedClasses.OrderBy(x => x));
        }
    }

    [Fact]
    public void ClothAndPlateHaveIdenticalRollAndUpgradeBudgets()
    {
        GameContent content = TestContent.Value;
        foreach (GearSlot slot in BodySlots)
        foreach (int stars in Enumerable.Range(1, 6))
        foreach (ItemQuality quality in Enum.GetValues<ItemQuality>())
        {
            ItemDefinition cloth = content.Items.Values.First(x => x.Slot == slot && x.Visual?.ArmorClass == "Cloth");
            ItemDefinition plate = content.Items.Values.First(x => x.Slot == slot && x.Visual?.ArmorClass == "Plate");
            ItemInstance left = ItemRoller.Roll(cloth, stars, quality, 91827, content.GearRules);
            ItemInstance right = ItemRoller.Roll(plate, stars, quality, 91827, content.GearRules);
            for (int level = 0; level <= 12; level++)
            {
                Assert.Equal(left.MainStat, right.MainStat);
                Assert.Equal(left.Substats.ToArray(), right.Substats.ToArray());
                if (level == 12) break;
                left = ItemUpgrader.UpgradeOne(left, content.GearRules);
                right = ItemUpgrader.UpgradeOne(right, content.GearRules);
            }
        }
    }
}
