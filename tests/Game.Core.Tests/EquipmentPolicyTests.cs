using System.Text.Json.Nodes;

namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class EquipmentPolicyTests
{
    private static GameContent Content => TestContent.Value;
    private static ItemInstance Item(string id) => ItemRoller.Roll(Content.Items[id], 4, ItemQuality.Rare, 11, Content.GearRules);

    [Fact]
    public void CastersHaveFocusAndStaffOptionsButCannotWearShieldsOrDualWieldDaggers()
    {
        OwnedSummon mage = OwnedSummonRules.Create(Content, "gnome-female-mage-water", "mage");
        OwnedSummon warrior = OwnedSummonRules.Create(Content, "warrior-earth", "warrior");
        Assert.True(GearSystems.CanWear(Content, mage, Item("focus-off-hand-01")));
        Assert.False(GearSystems.CanWear(Content, mage, Item("elwynn-off-hand-01")));
        Assert.False(GearSystems.CanWear(Content, mage, Item("elwynn-off-hand-03")));
        Assert.True(GearSystems.CanWear(Content, warrior, Item("elwynn-off-hand-01")));
        Assert.False(GearSystems.CanWear(Content, warrior, Item("focus-off-hand-01")));
    }

    [Fact]
    public void LegacyIncompatibleEquipmentReturnsToBackpackWithoutLosingItsRolls()
    {
        OwnedSummon mage = OwnedSummonRules.Create(Content, "gnome-female-mage-water", "mage");
        ItemInstance shield = Item("elwynn-off-hand-01");
        var profile = new PlayerProfile { ProfileId = "legacy-gear", Summons = [mage], Team = [mage.Id], Inventory = [shield] };
        JsonObject json = JsonNode.Parse(ProfileSaveService.Serialize(profile, Content))!.AsObject();
        json.Remove("equipmentRevision");
        json["equipmentBySummon"] = new JsonObject { [mage.Id] = new JsonObject { ["offHand"] = shield.Id } };
        PlayerProfile migrated = ProfileSaveService.Deserialize(json.ToJsonString(), Content);
        Assert.Single(migrated.Inventory); Assert.Null(PlayerProfileRules.EquipmentOwner(migrated, shield.Id));
        Assert.Equal(shield.MainStat, migrated.Inventory[0].MainStat); Assert.Equal(shield.Substats, migrated.Inventory[0].Substats);
    }

    [Fact]
    public void SuggestionsWorkForStorageSummonsWithoutMutatingOwners()
    {
        OwnedSummon mage = OwnedSummonRules.Create(Content, "gnome-female-mage-water", "stored") with { Location = SummonLocation.Storage };
        var profile = new PlayerProfile { ProfileId = "stored-gear", Summons = [mage], Inventory = [Item("focus-off-hand-01"), Item("elwynn-off-hand-01")] };
        string before = ProfileSaveService.Serialize(profile, Content);
        var suggested = GearSystems.Suggest(profile, Content, mage.Id, GearSlot.OffHand, StatKind.AttackPower);
        Assert.Single(suggested); Assert.Equal(profile.Inventory[0].Id, suggested[0].ItemId);
        Assert.Equal(before, ProfileSaveService.Serialize(profile, Content));
    }
}
