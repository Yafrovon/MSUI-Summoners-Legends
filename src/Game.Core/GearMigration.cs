namespace ScrollsAndSlots.Game.Core;

/// <summary>One-way migration from the prototype's Defense-main off-hands to the approved Attack Power slot.</summary>
public static class GearMigration
{
    public static ItemInstance OffHandAttack(ItemInstance item, GameContent content, bool legacyRules = false)
    {
        if (item is null || item.MainStat is null || item.Substats is null || item.Grinds is null)
            throw new InvalidDataException("Invalid gear in save migration.");
        if (item.MainStat.Value <= 0) throw new InvalidDataException("Invalid legacy main stat.");
        if (item.Slot != GearSlot.OffHand || item.MainStat.Kind != StatKind.Defense) return item;
        if (item.Substats.Any(s => s.Kind == StatKind.Defense) || item.Innate?.Kind == StatKind.Defense) throw new InvalidDataException("Invalid prototype off-hand rolls.");
        GearRuleSet rules = legacyRules ? content.LegacyGearRules : content.GearRules;
        // Defense was excluded from every old off-hand's other rolls. Swapping an existing Attack
        // substat/innate to Defense therefore preserves rolls without creating duplicate stat kinds.
        StatRoll Swap(StatRoll stat) => stat.Kind == StatKind.AttackPower ? stat with { Kind = StatKind.Defense } : stat;
        return item with
        {
            LegacyRolls = item.LegacyRolls ?? new LegacyItemRolls(item.MainStat, item.Substats, item.Innate, item.Grinds, item.SetId),
            MainStat = new StatRoll(StatKind.AttackPower, checked(rules.MainValue(StatKind.AttackPower, item.Stars, item.UpgradeLevel))),
            Substats = item.Substats.Select(Swap).ToArray(), Innate = item.Innate is null ? null : Swap(item.Innate),
            Grinds = item.Grinds.ToDictionary(x => x.Key == StatKind.AttackPower ? StatKind.Defense : x.Key, x => x.Value),
        };
    }

    public static PlayerProfile FromUnrestrictedWeapons(PlayerProfile profile, GameContent content)
    {
        var items = profile.Inventory.ToDictionary(x => x.Id);
        var equipment = profile.EquipmentBySummon.ToDictionary(x => x.Key, x => new Dictionary<GearSlot, string>(x.Value));
        foreach (var owner in equipment)
        {
            OwnedSummon summon = profile.Summons.Single(x => x.Id == owner.Key);
            foreach (GearSlot slot in owner.Value.Keys.ToArray())
                if (!GearSystems.CanWear(content, summon, items[owner.Value[slot]])) owner.Value.Remove(slot);
        }
        return profile with { EquipmentRevision = 1, EquipmentBySummon = equipment, ActiveEncounter = null };
    }

    public static PlayerProfile Upgrade(PlayerProfile profile, GameContent content)
    {
        if (profile.Inventory is null || profile.Buyback is null || profile.Buyback.Any(x => x is null || x.Item is null) ||
            profile.Inventory.Any(x => x is null || x.MainStat is null) || profile.Buyback.Any(x => x.Item.MainStat is null))
            throw new InvalidDataException("Invalid inventory in save migration.");
        bool legacy = profile.Inventory.Concat(profile.Buyback.Select(x => x.Item)).Any(x => x.Slot == GearSlot.OffHand && x.MainStat.Kind == StatKind.Defense);
        if (profile.ActiveEncounter is { } active && (legacy || active.ContentFingerprint != content.Fingerprint))
            profile = profile with { ActiveEncounter = null, LastEncounter = new EncounterOutcome(active.Id, "Encounter cancelled after a content update", new BattleResult(false, 0, 0, active.Seed, []), 0, 0, null, new Dictionary<string, long>(), 0) };
        return profile with
        {
            Inventory = profile.Inventory.Select(x => OffHandAttack(x, content, profile.RuneGearRevision == 1)).ToArray(),
            Buyback = profile.Buyback.Select(x => x with { Item = OffHandAttack(x.Item, content, profile.RuneGearRevision == 1) }).ToArray(),
            LastEncounter = profile.LastEncounter is { Item: { } item } outcome ? outcome with { Item = OffHandAttack(item, content, profile.RuneGearRevision == 1) } : profile.LastEncounter,
        };
    }
}
