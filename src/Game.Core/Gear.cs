namespace ScrollsAndSlots.Game.Core;

public sealed record ItemInstance
{
    public required string Id { get; init; }
    public required string DefinitionId { get; init; }
    public GearSlot Slot { get; init; }
    public bool OccupiesBothHands { get; init; }
    public int Stars { get; init; }
    public ItemQuality Quality { get; init; }
    public StatRoll MainStat { get; init; } = new(StatKind.AttackPower, 1);
    public IReadOnlyList<StatRoll> Substats { get; init; } = [];
    public int UpgradeLevel { get; init; }
    public ulong RollSeed { get; init; }
}

public static class ItemRoller
{
    public static ItemInstance Roll(
        ItemDefinition definition,
        int stars,
        ItemQuality quality,
        ulong seed,
        GearRuleSet rules)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(rules);
        if (stars is < 1 or > 6) throw new ArgumentOutOfRangeException(nameof(stars));
        if (definition.OccupiesBothHands && definition.Slot != GearSlot.MainHand)
            throw new InvalidDataException("A two-handed item must use the main-hand slot.");

        var random = new DeterministicRng(seed);
        int magnitude = definition.OccupiesBothHands ? 2 : 1;
        SlotRollTable slotRules = rules.ForSlot(definition.Slot);
        StatKind mainKind = slotRules.AllowedMainStats[random.NextInt(slotRules.AllowedMainStats.Count)];
        var candidates = slotRules.AllowedSubstats
            .Where(stat => stat != mainKind)
            .Distinct()
            .ToList();
        int count = rules.StartingSubstats(quality);
        if (candidates.Count < count)
            throw new InvalidDataException($"Slot '{definition.Slot}' cannot roll {count} distinct substats.");

        var substats = new List<StatRoll>(count);
        for (int i = 0; i < count; i++)
        {
            int index = random.NextInt(candidates.Count);
            StatKind kind = candidates[index];
            candidates.RemoveAt(index);
            substats.Add(new StatRoll(kind, checked(rules.RollSubstat(kind, stars, random) * magnitude)));
        }

        var item = new ItemInstance
        {
            Id = $"{definition.Id}-{seed:x16}",
            DefinitionId = definition.Id,
            Slot = definition.Slot,
            OccupiesBothHands = definition.OccupiesBothHands,
            Stars = stars,
            Quality = quality,
            MainStat = new StatRoll(mainKind, checked(rules.MainBase(mainKind, stars) * magnitude)),
            Substats = substats.ToArray(),
            UpgradeLevel = 0,
            RollSeed = seed,
        };
        ItemRules.Validate(item, rules);
        return item;
    }
}

public static class ItemUpgrader
{
    public static ItemInstance UpgradeOne(ItemInstance item, GearRuleSet rules)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(rules);
        ItemRules.Validate(item, rules);
        if (item.UpgradeLevel >= rules.MaximumUpgradeLevel)
            throw new InvalidOperationException("Items cannot be upgraded past +12.");

        int newLevel = item.UpgradeLevel + 1;
        int magnitude = item.OccupiesBothHands ? 2 : 1;
        var substats = item.Substats.ToList();
        if (rules.UpgradeMilestones.Contains(newLevel))
        {
            var random = new DeterministicRng(SeedMixer.Mix(item.RollSeed, newLevel));
            IReadOnlyList<StatKind> allowed = rules.ForSlot(item.Slot).AllowedSubstats;
            StatKind[] missing = allowed
                .Where(stat => stat != item.MainStat.Kind && substats.All(x => x.Kind != stat))
                .Distinct()
                .OrderBy(stat => stat)
                .ToArray();

            if (substats.Count < rules.MaximumSubstats && missing.Length > 0)
            {
                StatKind added = missing[random.NextInt(missing.Length)];
                substats.Add(new StatRoll(
                    added,
                    checked(rules.RollSubstat(added, item.Stars, random) * magnitude)));
            }
            else
            {
                if (substats.Count == 0)
                    throw new InvalidDataException("A milestone has no legal substat to add or upgrade.");
                int index = random.NextInt(substats.Count);
                StatRoll existing = substats[index];
                substats[index] = existing with
                {
                    Value = checked(
                        existing.Value + rules.RollSubstat(existing.Kind, item.Stars, random) * magnitude),
                };
            }
        }

        ItemInstance result = item with
        {
            UpgradeLevel = newLevel,
            MainStat = item.MainStat with
            {
                Value = checked(
                    item.MainStat.Value + rules.MainUpgrade(item.MainStat.Kind, item.Stars) * magnitude),
            },
            Substats = substats.ToArray(),
        };
        ItemRules.Validate(result, rules);
        return result;
    }

    public static ItemInstance UpgradeTo(ItemInstance item, int targetLevel, GearRuleSet rules)
    {
        if (targetLevel < item.UpgradeLevel || targetLevel > rules.MaximumUpgradeLevel)
            throw new ArgumentOutOfRangeException(nameof(targetLevel));
        ItemInstance result = item;
        while (result.UpgradeLevel < targetLevel) result = UpgradeOne(result, rules);
        return result;
    }
}

public static class ItemRules
{
    public static void Validate(ItemInstance item, GearRuleSet rules)
    {
        if (string.IsNullOrWhiteSpace(item.Id) || string.IsNullOrWhiteSpace(item.DefinitionId))
            throw new InvalidDataException("An item instance needs stable ids.");
        if (item.Stars is < 1 or > 6) throw new InvalidDataException("Item stars must be 1-6.");
        if (item.UpgradeLevel < 0 || item.UpgradeLevel > rules.MaximumUpgradeLevel)
            throw new InvalidDataException("Item upgrade level must be 0-12.");
        if (item.OccupiesBothHands && item.Slot != GearSlot.MainHand)
            throw new InvalidDataException("Only a main-hand item can occupy both hands.");

        SlotRollTable slot = rules.ForSlot(item.Slot);
        if (!slot.AllowedMainStats.Contains(item.MainStat.Kind) || item.MainStat.Value <= 0)
            throw new InvalidDataException("The item has an illegal main stat.");
        if (item.Substats.Count > rules.MaximumSubstats || item.Substats.Any(x => x.Value <= 0))
            throw new InvalidDataException("An item may have at most four positive substats.");
        if (item.Substats.Select(x => x.Kind).Distinct().Count() != item.Substats.Count)
            throw new InvalidDataException("An item's substats cannot repeat.");
        if (item.Substats.Any(x => x.Kind == item.MainStat.Kind))
            throw new InvalidDataException("An item's substat cannot duplicate its main stat.");
        if (item.Substats.Any(x => !slot.AllowedSubstats.Contains(x.Kind)))
            throw new InvalidDataException("The item has a substat that is not allowed for its slot.");
    }
}

public sealed class Inventory
{
    private readonly Dictionary<string, ItemInstance> _items = new(StringComparer.Ordinal);

    public IReadOnlyCollection<ItemInstance> Items => _items.Values;

    public void Add(ItemInstance item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (!_items.TryAdd(item.Id, item))
            throw new InvalidOperationException($"Inventory already contains item '{item.Id}'.");
    }

    public bool Remove(string itemId) => _items.Remove(itemId);

    public ItemInstance Get(string itemId) => _items.TryGetValue(itemId, out ItemInstance? item)
        ? item
        : throw new KeyNotFoundException($"Inventory does not contain item '{itemId}'.");

    public bool Contains(string itemId) => _items.ContainsKey(itemId);
}

public sealed class EquipmentLoadout
{
    private readonly Dictionary<GearSlot, string> _equipped = [];

    public IReadOnlyDictionary<GearSlot, string> Equipped => _equipped;

    public void Equip(Inventory inventory, string itemId)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        ItemInstance item = inventory.Get(itemId);

        if (item.Slot == GearSlot.OffHand &&
            _equipped.TryGetValue(GearSlot.MainHand, out string? mainId) &&
            _equipped.TryGetValue(GearSlot.OffHand, out string? offId) &&
            mainId == offId)
        {
            _equipped.Remove(GearSlot.MainHand);
            _equipped.Remove(GearSlot.OffHand);
        }

        if (item.Slot == GearSlot.MainHand &&
            _equipped.TryGetValue(GearSlot.MainHand, out string? oldMain) &&
            _equipped.TryGetValue(GearSlot.OffHand, out string? oldOff) &&
            oldMain == oldOff)
        {
            _equipped.Remove(GearSlot.OffHand);
        }

        _equipped[item.Slot] = item.Id;
        if (item.OccupiesBothHands)
            _equipped[GearSlot.OffHand] = item.Id;
    }

    public bool Unequip(GearSlot slot)
    {
        if (!_equipped.Remove(slot, out string? removed)) return false;
        if (slot is GearSlot.MainHand or GearSlot.OffHand)
        {
            GearSlot other = slot == GearSlot.MainHand ? GearSlot.OffHand : GearSlot.MainHand;
            if (_equipped.TryGetValue(other, out string? otherId) && otherId == removed)
                _equipped.Remove(other);
        }
        return true;
    }

    public GearVisualType VisualTypeFor(GearSlot slot, Element wearerElement)
    {
        if (!_equipped.ContainsKey(slot))
            throw new InvalidOperationException($"Nothing is equipped in '{slot}'.");
        return GearVisualResolver.ForWearer(wearerElement);
    }
}
