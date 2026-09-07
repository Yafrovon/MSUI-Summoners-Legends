using System.Text.Json.Nodes;
namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class StarterEquipmentTests
{
    private static GameContent Content => TestContent.Value;
    [Fact]
    public void EveryArmedFamilyReceivesAnOwnedCommonWeaponWithRealStatsAndVisuals()
    {
        foreach (var family in Content.Families.Values)
        {
            var owned = OwnedSummonRules.Create(Content, family.Members[0].Id, "starter-check");
            var profile = StarterEquipment.GrantAll(new PlayerProfile { ProfileId = "check", Summons = [owned], Team = [owned.Id] }, Content);
            PlayerProfileRules.Validate(profile, Content);
            if (family.StartingWeaponId is null) { Assert.Empty(profile.Inventory); continue; }
            var item = Assert.Single(profile.Inventory);
            Assert.Equal(family.StartingWeaponId, item.DefinitionId);
            Assert.Equal(ItemQuality.Common, item.Quality); Assert.Equal(1, item.Stars); Assert.Equal(0, item.UpgradeLevel);
            Assert.Empty(item.Substats); Assert.Null(item.SetId); Assert.Null(item.Innate);
            Assert.Equal(item.Id, profile.EquipmentBySummon[owned.Id][GearSlot.MainHand]);
            Assert.Contains(item.DefinitionId, ProfileActions.Unit(profile, Content, owned.Id).GearVisualIds);
            Assert.True(ProfileActions.Unit(profile, Content, owned.Id).Stats.Attack > ProfileActions.Unit(profile, Content, owned.Id, false).Stats.Attack);
        }
    }
    [Fact]
    public void OldUnarmedSavesGainWeaponsOnceAndIntentionalUnequippingSurvivesReload()
    {
        var original = ProfileActions.NewGame(Content, "old", 55);
        var bare = original with { Inventory = [], EquipmentBySummon = new Dictionary<string, Dictionary<GearSlot, string>>() };
        var json = JsonNode.Parse(ProfileSaveService.Serialize(bare, Content))!;
        json.AsObject().Remove("startingEquipmentRevision");
        var migrated = ProfileSaveService.Deserialize(json.ToJsonString(), Content);
        Assert.Equal(3, migrated.Inventory.Count); Assert.Equal(original.NextSeed, migrated.NextSeed);
        var saved = ProfileSaveService.Serialize(migrated, Content);
        Assert.Equal(saved, ProfileSaveService.Serialize(ProfileSaveService.Deserialize(saved, Content), Content));
        var unequipped = migrated with { EquipmentBySummon = new Dictionary<string, Dictionary<GearSlot, string>>() };
        var restored = ProfileSaveService.Deserialize(ProfileSaveService.Serialize(unequipped, Content), Content);
        Assert.Empty(restored.EquipmentBySummon); Assert.Equal(3, restored.Inventory.Count);
    }
    [Fact]
    public void MigrationKeepsExistingWeaponsAndOwnedLevelsReachCombatTemplates()
    {
        var original = ProfileActions.NewGame(Content, "equipped", 64);
        var json = JsonNode.Parse(ProfileSaveService.Serialize(original, Content))!;
        json.AsObject().Remove("startingEquipmentRevision");
        var migrated = ProfileSaveService.Deserialize(json.ToJsonString(), Content);
        Assert.Equal(original.Inventory.Select(x => x.Id), migrated.Inventory.Select(x => x.Id));
        var leveled = migrated with { Summons = migrated.Summons.Select(x => x with { Level = 17 }).ToArray() };
        Assert.All(ProfileActions.Team(leveled, Content), x => Assert.Equal(17, x.Level));
    }
    [Fact]
    public void PieceAndChoiceRecruitmentEquipTheNewOwnerWithoutStealingExistingGear()
    {
        var profile = ProfileActions.NewGame(Content, "recruits", 71) with { Gold = 1000000,
            Materials = new Dictionary<string, long> { ["pieces-warrior-water"] = 100, ["divination-scroll"] = 1 } };
        var pieces = SummonTraining.SummonPieces(profile, Content, "warrior-water");
        Assert.Equal(profile.Inventory.Count + 1, pieces.Inventory.Count);
        Assert.NotEmpty(ProfileActions.Unit(pieces, Content, pieces.Summons.Last().Id).GearVisualIds);
        var choice = SelectionSummoning.Choose(SelectionSummoning.BeginChoice(pieces, Content), Content, 0);
        var owner = choice.Summons.Last();
        if (OwnedSummonRules.Definition(Content, owner.MemberId).Family.StartingWeaponId is not null)
            Assert.NotEmpty(ProfileActions.Unit(choice, Content, owner.Id).GearVisualIds);
        Assert.All(profile.Inventory, x => Assert.Contains(choice.Inventory, y => y.Id == x.Id));
    }
    [Fact]
    public void ShrineHoldingWaitsForClaimBeforeEquippingAndClaimCannotDuplicateGear()
    {
        var owner = OwnedSummonRules.Create(Content, "warrior-water", "held", SummonLocation.Shrine);
        var profile = StarterEquipment.GrantAll(new PlayerProfile { ProfileId = "holding", Summons = [owner] }, Content);
        Assert.Empty(profile.Inventory);
        var claimed = ProfileActions.MoveSummon(profile, Content, owner.Id, SummonLocation.Active);
        Assert.Single(claimed.Inventory);
        Assert.NotEmpty(ProfileActions.Unit(claimed, Content, owner.Id).GearVisualIds);
        Assert.Single(ProfileActions.MoveSummon(claimed, Content, owner.Id, SummonLocation.Storage).Inventory);
    }

}
