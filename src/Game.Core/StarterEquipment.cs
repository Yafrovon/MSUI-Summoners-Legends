namespace ScrollsAndSlots.Game.Core;

/// <summary>Real, individually owned Common +0 weapons. Never a cosmetic-only fallback.</summary>
public static class StarterEquipment
{
    public static void ValidateContent(GameContent content)
    {
        foreach (FamilyDefinition family in content.Families.Values)
        {
            if (family.StartingWeaponId is not { } id)
            {
                if (family.Source.Kind == FamilySourceKind.PlayerClass) throw new InvalidDataException("Player families need a starting weapon.");
                continue;
            }
            if (!content.Items.TryGetValue(id, out var definition) || definition.Slot != GearSlot.MainHand || definition.Visual?.WeaponClass is null)
                throw new InvalidDataException("Invalid starting weapon for " + family.Id);
            var item = ItemRoller.Roll(definition, 1, ItemQuality.Common, 0, content.GearRules);
            var owner = new OwnedSummon { Id = "starting-weapon-check", MemberId = family.Members[0].Id };
            if (!GearSystems.CanWear(content, owner, item)) throw new InvalidDataException("Incompatible starting weapon for " + family.Id);
        }
    }

    public static PlayerProfile Grant(PlayerProfile profile, GameContent content, string summonId)
    {
        OwnedSummon summon = profile.Summons.Single(x => x.Id == summonId);
        string? definitionId = OwnedSummonRules.Definition(content, summon.MemberId).Family.StartingWeaponId;
        if (summon.Location == SummonLocation.Shrine || definitionId is null || profile.EquipmentBySummon.GetValueOrDefault(summonId)?.ContainsKey(GearSlot.MainHand) == true)
            return profile;
        if (profile.Inventory.Count >= content.AlphaRules.Limits.GearItems)
            throw new InvalidOperationException("Free one gear slot before recruiting a character with starting equipment.");
        ItemDefinition definition = content.Items[definitionId];
        ItemInstance weapon = ItemRoller.Roll(definition, 1, ItemQuality.Common, 0, content.GearRules) with
        { Id = summon.Id + "-starting-weapon", SetId = null, Innate = null };
        if (!GearSystems.CanWear(content, summon, weapon)) throw new InvalidDataException("Starting weapon violates class proficiency.");
        if (profile.Inventory.Any(x => x.Id == weapon.Id)) return profile; // Never duplicate an unequipped grant.
        var equipment = profile.EquipmentBySummon.ToDictionary(x => x.Key, x => new Dictionary<GearSlot, string>(x.Value));
        var hands = equipment.GetValueOrDefault(summonId) ?? new Dictionary<GearSlot, string>();
        // An existing off-hand remains owned and returns to the backpack if the
        // basic weapon needs both hands. No existing main-hand is replaced.
        hands[GearSlot.MainHand] = weapon.Id;
        if (weapon.OccupiesBothHands) hands[GearSlot.OffHand] = weapon.Id;
        equipment[summonId] = hands;
        return profile with { Inventory = [..profile.Inventory, weapon], EquipmentBySummon = equipment };
    }

    public static PlayerProfile GrantAll(PlayerProfile profile, GameContent content)
    {
        foreach (OwnedSummon summon in profile.Summons) profile = Grant(profile, content, summon.Id);
        return profile with { StartingEquipmentRevision = 1 };
    }

    public static PlayerProfile Migrate(PlayerProfile profile, GameContent content)
    {
        bool complete = true;
        foreach (OwnedSummon summon in profile.Summons)
        {
            if (summon.Location != SummonLocation.Shrine && profile.Inventory.Count >= content.AlphaRules.Limits.GearItems &&
                OwnedSummonRules.Definition(content, summon.MemberId).Family.StartingWeaponId is not null &&
                profile.EquipmentBySummon.GetValueOrDefault(summon.Id)?.ContainsKey(GearSlot.MainHand) != true)
            { complete = false; continue; }
            profile = Grant(profile, content, summon.Id);
        }
        return profile with { StartingEquipmentRevision = complete ? 1 : 0 };
    }
}
