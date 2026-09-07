namespace ScrollsAndSlots.Game.Core;

/// <summary>Six armor inscriptions share 90% of six roll budgets; eleven auxiliary slots share 10%.</summary>
public static class RuneEquipment
{
    public static IReadOnlyList<GearSlot> Slots { get; } = [GearSlot.Hands, GearSlot.Feet, GearSlot.Chest, GearSlot.Head, GearSlot.Legs, GearSlot.Shoulder];
    public static bool IsCore(GearSlot slot) => Slots.Contains(slot);
    public static int RuneNumber(GearSlot slot) => Slots.ToList().IndexOf(slot) + 1;
    public static double StatWeight(GearSlot slot) => IsCore(slot) ? .9 : .6 / 11;
    public static string SlotDescription(GearSlot slot) => IsCore(slot)
        ? $"Inscription {RuneNumber(slot)} · counts as one set piece · 90% roll strength"
        : "Auxiliary equipment · no set piece · 5.45% roll strength";

    public static PlayerProfile Migrate(PlayerProfile profile, GameContent content)
    {
        if (profile.RuneGearRevision == 2) return profile;
        if (profile.RuneGearRevision != 1) throw new InvalidDataException("Unsupported inscription revision.");
        var result = profile with
        {
            RuneGearRevision = 2,
            Inventory = profile.Inventory.Select(i => ConvertLegacy(i, content)).ToArray(),
            Buyback = profile.Buyback.Select(s => s with { Item = ConvertLegacy(s.Item, content) }).ToArray(),
            LastEncounter = profile.LastEncounter is { Item: { } item } outcome
                ? outcome with { Item = ConvertLegacy(item, content) } : profile.LastEncounter,
        };
        if (result.ActiveEncounter is { } active)
            result = result with { ActiveEncounter = null, LastEncounter = new EncounterOutcome(active.Id,
                "Encounter cancelled after inscription migration", new BattleResult(false, 0, 0, active.Seed, []),
                0, 0, null, new Dictionary<string, long>(), 0) };
        return result;
    }

    public static ItemInstance ConvertLegacy(ItemInstance item, GameContent content)
    {
        ItemRules.Validate(item, content.LegacyGearRules);
        GearSystems.Validate(item, content);
        var rules = content.GearRules;
        var slot = rules.ForSlot(item.Slot);
        StatKind main = slot.AllowedMainStats.Contains(item.MainStat.Kind) ? item.MainStat.Kind : slot.AllowedMainStats[0];
        var used = new HashSet<StatKind> { main };
        var mapping = new Dictionary<StatKind, StatKind>();
        StatRoll Convert(StatRoll roll)
        {
            StatKind kind = slot.AllowedSubstats.Contains(roll.Kind) && !used.Contains(roll.Kind)
                ? roll.Kind : slot.AllowedSubstats.First(k => !used.Contains(k));
            used.Add(kind);
            mapping[roll.Kind] = kind;
            double ratio = rules.SubstatMean(kind, item.Stars) / content.LegacyGearRules.SubstatMean(roll.Kind, item.Stars);
            return new StatRoll(kind, Math.Max(1, checked((int)Math.Round(roll.Value * ratio))));
        }
        var subs = item.Substats.Select(Convert).ToArray();
        var innate = item.Innate is { } oldInnate ? Convert(oldInnate) : null;
        var grinds = new Dictionary<StatKind, int>();
        foreach (var grind in item.Grinds)
            if (mapping.TryGetValue(grind.Key, out var kind) && content.GearSystems.GrindMax.TryGetValue(kind, out int max))
                grinds[kind] = Math.Min(max * (item.OccupiesBothHands ? 2 : 1),
                    Math.Max(0, (int)Math.Round(grind.Value * rules.SubstatMean(kind, item.Stars) / content.LegacyGearRules.SubstatMean(grind.Key, item.Stars))));
        var converted = item with
        {
            MainStat = new StatRoll(main, rules.MainValue(main, item.Stars, item.UpgradeLevel) * (item.OccupiesBothHands ? 2 : 1)),
            Substats = subs, Innate = innate, Grinds = grinds,
            SetId = IsCore(item.Slot) ? item.SetId : null,
            LegacyRolls = item.LegacyRolls ?? new LegacyItemRolls(item.MainStat, item.Substats, item.Innate, item.Grinds, item.SetId),
        };
        ItemRules.Validate(converted, rules);
        return converted;
    }
}
