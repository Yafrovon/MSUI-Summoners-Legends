namespace ScrollsAndSlots.Game.Core;

public enum GearSetBehavior { None, Will, Shield, Vampire, Violent, Despair, Revenge, Nemesis, Destroy, Seal, Wildcard }

public sealed record GearSetDefinition
{
    public required string Id { get; init; }
    public required string DisplayName { get; init; }
    public required string ReferenceSet { get; init; }
    public int Pieces { get; init; }
    public StatKind? Stat { get; init; }
    public int Value { get; init; }
    public GearSetBehavior Behavior { get; init; }
    public int MaxActivations { get; init; } = 4;
    public bool Team { get; init; }
    public bool BaseSpeedPercent { get; init; }
}

public sealed record GearSystemsRules
{
    public int SchemaVersion { get; init; }
    public required string Revision { get; init; }
    public required string SetReferenceUrl { get; init; }
    public int InnateChancePercent { get; init; }
    public int BuybackCapacity { get; init; } = 50;
    public long TransferGoldCost { get; init; }
    public long GemGoldCost { get; init; } = 1000;
    public long GrindGoldCost { get; init; } = 1000;
    public long CraftGoldCost { get; init; } = 5000;
    public int CraftDustCost { get; init; } = 30;
    public IReadOnlyDictionary<StatKind, int> GrindMax { get; init; } = new Dictionary<StatKind, int>();
    public IReadOnlyList<GearSetDefinition> Sets { get; init; } = [];
    public IReadOnlyDictionary<string, IReadOnlyList<string>> WeaponProficiencies { get; init; } = new Dictionary<string, IReadOnlyList<string>>();
    public IReadOnlyList<string> ShieldClasses { get; init; } = [];
    public IReadOnlyList<string> DualWieldClasses { get; init; } = [];

    public void Validate()
    {
        if (SchemaVersion != 1 || string.IsNullOrWhiteSpace(Revision) || !Uri.TryCreate(SetReferenceUrl, UriKind.Absolute, out _) ||
            InnateChancePercent is < 0 or > 100 || BuybackCapacity is < 1 or > 1000 || TransferGoldCost < 0 ||
            GemGoldCost < 0 || GrindGoldCost < 0 || CraftGoldCost < 0 || CraftDustCost <= 0 || Sets.Count == 0 ||
            Sets.Select(x => x.Id).Distinct().Count() != Sets.Count || GrindMax.Any(x => !Enum.IsDefined(x.Key) || x.Value <= 0))
            throw new InvalidDataException("Invalid gear systems rules.");
        string[] classes = ["Warrior", "Paladin", "Hunter", "Shaman", "Rogue", "Druid", "Priest", "Mage", "Warlock"];
        if (WeaponProficiencies.Count != classes.Length || classes.Any(c => !WeaponProficiencies.TryGetValue(c, out var weapons) || weapons.Count == 0 || weapons.Any(string.IsNullOrWhiteSpace) || weapons.Distinct().Count() != weapons.Count) ||
            ShieldClasses.Any(c => !classes.Contains(c)) || DualWieldClasses.Any(c => !classes.Contains(c))) throw new InvalidDataException("Incomplete equipment proficiencies.");
        foreach (GearSetDefinition set in Sets)
            if (string.IsNullOrWhiteSpace(set.Id) || string.IsNullOrWhiteSpace(set.DisplayName) || (set.Behavior == GearSetBehavior.Wildcard ? set.Pieces != 1 : set.Pieces is not (2 or 4)) ||
                set.Value <= 0 || set.MaxActivations < 1 || !Enum.IsDefined(set.Behavior) || (set.Stat is null) == (set.Behavior == GearSetBehavior.None) || set.Stat is { } stat && !Enum.IsDefined(stat) || set.BaseSpeedPercent && set.Stat != StatKind.Speed)
                throw new InvalidDataException("Invalid gear set definition.");
    }
}

public sealed record SoldItem(ItemInstance Item, long Price);
public sealed record GearSuggestion(string ItemId, double Score, string Explanation);
public sealed record GearSearch
{
    public string Text { get; init; } = "";
    public GearSlot? Slot { get; init; }
    public string? SetId { get; init; }
    public int MinStars { get; init; } = 1;
    public ItemQuality? Quality { get; init; }
    public StatKind? MainStat { get; init; }
    public StatKind? Substat { get; init; }
    public string? OwnerId { get; init; }
    public bool BackpackOnly { get; init; }
    public bool UnlockedOnly { get; init; }
}

public static class GearSystems
{
    public static IEnumerable<ItemInstance> Search(PlayerProfile profile, GameContent content, GearSearch filter)
    {
        var owners = profile.EquipmentBySummon.SelectMany(x => x.Value.Values.Distinct().Select(id => (Id: id, Owner: x.Key))).ToDictionary(x => x.Id, x => x.Owner, StringComparer.Ordinal);
        return profile.Inventory.Where(x => (filter.Slot is null || x.Slot == filter.Slot) &&
            (filter.SetId is null || x.SetId == filter.SetId) && x.Stars >= filter.MinStars &&
            (filter.Quality is null || x.Quality == filter.Quality) && (filter.MainStat is null || x.MainStat.Kind == filter.MainStat) &&
            (filter.Substat is null || x.Substats.Any(s => s.Kind == filter.Substat)) &&
            (!filter.UnlockedOnly || !x.Locked) && (!filter.BackpackOnly || !owners.ContainsKey(x.Id)) &&
            (filter.OwnerId is null || owners.GetValueOrDefault(x.Id) == filter.OwnerId) &&
            (content.Items[x.DefinitionId].DisplayName.Contains(filter.Text, StringComparison.OrdinalIgnoreCase) ||
                (x.SetId?.Contains(filter.Text, StringComparison.OrdinalIgnoreCase) ?? false)))
            .OrderByDescending(x => x.Stars).ThenByDescending(x => x.Quality).ThenByDescending(x => x.UpgradeLevel).ThenBy(x => x.Id, StringComparer.Ordinal);
    }

    public static ItemInstance AddRollProperties(ItemInstance item, GameContent content, string? setId = null)
    {
        var random = new DeterministicRng(SeedMixer.Mix(item.RollSeed, 731));
        GearSystemsRules rules = content.GearSystems;
        setId = setId ?? content.Items[item.DefinitionId].GearSetId ?? rules.Sets[random.NextInt(rules.Sets.Count)].Id;
        if (!rules.Sets.Any(x => x.Id == setId)) throw new InvalidOperationException("Unknown gameplay set.");
        StatKind[] choices = content.GearRules.ForSlot(item.Slot).AllowedSubstats
            .Where(x => x != item.MainStat.Kind && item.Substats.All(s => s.Kind != x)).ToArray();
        StatRoll? innate = null;
        if (random.NextInt(100) < rules.InnateChancePercent && choices.Length > 0)
        {
            StatKind stat = choices[random.NextInt(choices.Length)];
            innate = new StatRoll(stat, content.GearRules.RollSubstat(stat, item.Stars, random) * (item.OccupiesBothHands ? 2 : 1));
        }
        return item with { SetId = RuneEquipment.IsCore(item.Slot) ? setId : null, Innate = innate };
    }

    public static void Validate(ItemInstance item, GameContent content)
    {
        if (item.SetId is not null && content.GearSystems.Sets.All(x => x.Id != item.SetId)) throw new InvalidDataException("Unknown item set.");
        if (item.EnchantedSlot is { } slot && (slot < 0 || slot >= item.Substats.Count)) throw new InvalidDataException("Invalid gem position.");
        if (item.Grinds is null || item.Grinds.Any(x => !item.Substats.Any(s => s.Kind == x.Key) ||
            !content.GearSystems.GrindMax.TryGetValue(x.Key, out int max) || x.Value < 0 || x.Value > max * (item.OccupiesBothHands ? 2 : 1)))
            throw new InvalidDataException("Invalid grind values.");
    }

    public static bool CanWear(GameContent content, OwnedSummon summon, ItemInstance item)
    {
        FamilySource source = OwnedSummonRules.Definition(content, summon.MemberId).Family.Source;
        if (source.Kind != FamilySourceKind.PlayerClass) return true;
        string? armor = content.Items[item.DefinitionId].Visual?.ArmorClass;
        int tier = armor switch { "Cloth" => 1, "Leather" => 2, "Mail" => 3, "Plate" => 4, _ => 0 };
        int proficiency = source.PlayerClass switch { "Warrior" or "Paladin" => 4, "Hunter" or "Shaman" => 3, "Rogue" or "Druid" => 2, _ => 1 };
        if (tier > proficiency) return false;
        if (armor == "Shield") return content.GearSystems.ShieldClasses.Contains(source.PlayerClass!);
        string? weapon = content.Items[item.DefinitionId].Visual?.WeaponClass;
        if (weapon is null) return true;
        if (!content.GearSystems.WeaponProficiencies.TryGetValue(source.PlayerClass!, out var weapons) || !weapons.Contains(weapon)) return false;
        return item.Slot != GearSlot.OffHand || weapon == "Focus" || content.GearSystems.DualWieldClasses.Contains(source.PlayerClass!);
    }

    public static IReadOnlyList<(GearSetDefinition Set, int Count)> ActiveSets(PlayerProfile profile, GameContent content, string ownerId)
    {
        if (!profile.EquipmentBySummon.TryGetValue(ownerId, out var equipped)) return [];
        var pieces = equipped.Values.Distinct().Select(id => profile.Inventory.Single(x => x.Id == id))
            .Where(x => RuneEquipment.IsCore(x.Slot) && x.SetId is not null)
            .GroupBy(x => x.SetId!).ToDictionary(x => x.Key, x => x.Count());
        var ordinary = content.GearSystems.Sets.Where(s => s.Behavior != GearSetBehavior.Wildcard).ToArray();
        if (pieces.GetValueOrDefault("echo") == 1)
        {
            var incomplete = ordinary.Where(s => pieces.GetValueOrDefault(s.Id) % s.Pieces == s.Pieces - 1 &&
                pieces.GetValueOrDefault(s.Id) / s.Pieces < s.MaxActivations).ToArray();
            if (incomplete.Length == 1) pieces[incomplete[0].Id] = pieces.GetValueOrDefault(incomplete[0].Id) + 1;
        }
        return ordinary.Select(s => (Set: s, Count: Math.Min(s.MaxActivations, pieces.GetValueOrDefault(s.Id) / s.Pieces))).Where(x => x.Count > 0).ToArray();
    }

    public static CombatStats ApplySets(CombatStats stats, CombatStats basis, IEnumerable<(GearSetDefinition Set, int Count)> sets)
    {
        foreach (var (set, count) in sets)
        {
            if (set.Stat is null) continue;
            int value = checked(set.Value * count);
            int Percent(int original) => checked((int)((long)original * value / 100));
            stats = set.Stat switch
            {
                StatKind.AttackPowerPercent => stats with { Attack = checked(stats.Attack + Percent(basis.Attack)) },
                StatKind.HitPointsPercent => stats with { MaxHealth = checked(stats.MaxHealth + Percent(basis.MaxHealth)) },
                StatKind.DefensePercent => stats with { Defense = checked(stats.Defense + Percent(basis.Defense)) },
                StatKind.Speed => stats with { Speed = checked(stats.Speed + (set.BaseSpeedPercent ? Percent(basis.Speed) : value)) },
                StatKind.CritRate => stats with { CritRate = Math.Min(100, stats.CritRate + value) },
                StatKind.CritDamage => stats with { CritDamage = checked(stats.CritDamage + value) },
                StatKind.Hit => stats with { Hit = Math.Min(100, stats.Hit + value) },
                StatKind.Resistance => stats with { Resistance = Math.Min(100, stats.Resistance + value) },
                _ => throw new InvalidDataException("Unsupported set stat."),
            };
        }
        return stats;
    }

    public static PlayerProfile Protect(PlayerProfile profile, GameContent content, string itemId, bool locked) =>
        Replace(profile, content, Find(profile, itemId) with { Locked = locked });

    public static PlayerProfile Refine(PlayerProfile profile, GameContent content, string itemId, int position, StatKind stat, bool grind)
    {
        PlayerProfileRules.Validate(profile, content, content.AlphaRules.Limits);
        ItemInstance item = Find(profile, itemId);
        if (position < 0 || position >= item.Substats.Count || item.Locked) throw new InvalidOperationException("Choose an unlocked item's existing substat.");
        if (grind && item.Substats[position].Kind != stat) throw new InvalidOperationException("Grinds improve the existing stat.");
        if (!grind && (item.EnchantedSlot is { } gemPosition && gemPosition != position || item.MainStat.Kind == stat || item.Innate?.Kind == stat ||
            item.Substats.Where((_, i) => i != position).Any(x => x.Kind == stat) || !content.GearRules.ForSlot(item.Slot).AllowedSubstats.Contains(stat)))
            throw new InvalidOperationException("Only one chosen substat position can be gemmed, without duplicate stats.");
        if (grind && !content.GearSystems.GrindMax.ContainsKey(stat)) throw new InvalidOperationException("This stat cannot be ground.");
        string material = grind ? "grindstone" : "enchanting-gem";
        long gold = grind ? content.GearSystems.GrindGoldCost : content.GearSystems.GemGoldCost;
        PlayerProfile result = Pay(profile, gold, material, 1);
        var random = new DeterministicRng(profile.NextSeed);
        int magnitude = item.OccupiesBothHands ? 2 : 1;
        var grinds = item.Grinds.ToDictionary(x => x.Key, x => x.Value);
        if (grind)
        {
            int max = content.GearSystems.GrindMax[stat] * magnitude;
            int previous = grinds.GetValueOrDefault(stat);
            if (previous == max) throw new InvalidOperationException("This grind is already at its ceiling.");
            grinds[stat] = Math.Max(previous, random.NextInt(Math.Max(1, max / 2), max + 1));
            item = item with { Grinds = grinds };
        }
        else
        {
            StatRoll[] subs = item.Substats.ToArray();
            grinds.Remove(subs[position].Kind);
            subs[position] = new StatRoll(stat, content.GearRules.RollSubstat(stat, item.Stars, random) * magnitude);
            item = item with { Substats = subs, Grinds = grinds, EnchantedSlot = position };
        }
        return Replace(result with { NextSeed = checked(profile.NextSeed + 1) }, content, item);
    }

    public static PlayerProfile SellMany(PlayerProfile profile, GameContent content, IReadOnlyList<string> ids, bool salvage = false)
    {
        PlayerProfileRules.Validate(profile, content, content.AlphaRules.Limits);
        if (ids.Count == 0 || ids.Distinct().Count() != ids.Count) throw new InvalidOperationException("Choose distinct items.");
        ItemInstance[] selected = ids.Select(id => Find(profile, id)).ToArray();
        if (selected.Any(x => x.Locked || PlayerProfileRules.EquipmentOwner(profile, x.Id) is not null)) throw new InvalidOperationException("Equipped or locked items cannot be sold or salvaged.");
        long Price(ItemInstance item) => checked(content.AlphaRules.SaleGoldPerStar * item.Stars * (item.UpgradeLevel + 1));
        var materials = profile.Materials.ToDictionary(x => x.Key, x => x.Value);
        if (salvage) materials["arcane-dust"] = checked(materials.GetValueOrDefault("arcane-dust") + selected.Sum(x => (long)x.Stars * ((int)x.Quality + 1)));
        var result = profile with
        {
            Inventory = profile.Inventory.Where(x => !ids.Contains(x.Id)).ToArray(), Materials = materials,
            Gold = checked(profile.Gold + (salvage ? 0 : selected.Sum(Price))),
            Buyback = salvage ? profile.Buyback : profile.Buyback.Concat(selected.Select(x => new SoldItem(x, Price(x)))).TakeLast(content.GearSystems.BuybackCapacity).ToArray(),
        };
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits);
        return result;
    }

    public static PlayerProfile Buyback(PlayerProfile profile, GameContent content, string itemId)
    {
        SoldItem sold = profile.Buyback.SingleOrDefault(x => x.Item.Id == itemId) ?? throw new InvalidOperationException("Item no longer available for buyback.");
        PlayerProfile result = Pay(profile, sold.Price) with { Inventory = [.. profile.Inventory, sold.Item], Buyback = profile.Buyback.Where(x => x.Item.Id != itemId).ToArray() };
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits);
        return result;
    }

    public static PlayerProfile Craft(PlayerProfile profile, GameContent content, string definitionId, string setId)
    {
        if (!content.Items.TryGetValue(definitionId, out ItemDefinition? definition)) throw new InvalidOperationException("Unknown gear pattern.");
        if (!GearProgression.CanAcquire(profile, content, definition.Slot)) throw new InvalidOperationException(GearProgression.UnlockHint(content, definition.Slot));
        PlayerProfile paid = Pay(profile, content.GearSystems.CraftGoldCost, "arcane-dust", content.GearSystems.CraftDustCost);
        var random = new DeterministicRng(profile.NextSeed);
        ItemInstance item = AddRollProperties(ItemRoller.Roll(definition, random.NextInt(4, 7), (ItemQuality)random.NextInt(2, 5), random.NextUInt64(), content.GearRules), content, setId)
            with { Id = $"{profile.ProfileId}-craft-{profile.NextSeed:x16}" };
        PlayerProfile result = paid with { NextSeed = checked(profile.NextSeed + 1), Inventory = [.. profile.Inventory, item] };
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits);
        return result;
    }

    public static IReadOnlyList<GearSuggestion> Suggest(PlayerProfile profile, GameContent content, string summonId, GearSlot slot, StatKind priority)
    {
        PlayerProfileRules.Validate(profile, content, content.AlphaRules.Limits);
        OwnedSummon summon = profile.Summons.Single(x => x.Id == summonId);
        string[] considered = profile.Team.Contains(summonId) ? profile.Team.ToArray() : [summonId];
        var equipment = profile.EquipmentBySummon.Where(x => considered.Contains(x.Key)).ToDictionary(x => x.Key, x => new Dictionary<GearSlot, string>(x.Value));
        var worn = equipment.Values.SelectMany(x => x.Values).ToHashSet(StringComparer.Ordinal);
        ItemInstance[] wornItems = profile.Inventory.Where(x => worn.Contains(x.Id)).ToArray();
        bool party = profile.Team.Contains(summonId);
        var compact = profile with { Summons = profile.Summons.Where(x => considered.Contains(x.Id)).ToArray(), Team = party ? considered : [],
            Inventory = wornItems, EquipmentBySummon = equipment, ActiveEncounter = null, LastEncounter = null, PendingSummonChoice = null, Buyback = [], ClearedStages = [] };
        IReadOnlyList<CombatUnitTemplate> Compared(PlayerProfile p) => party ? ProfileActions.Team(p, content) : [ProfileActions.Unit(p, content, summonId)];
        var before = Compared(compact);
        double Score(CombatStats s) => priority switch
        {
            StatKind.Speed => s.Speed, StatKind.HitPoints or StatKind.HitPointsPercent => s.MaxHealth,
            StatKind.Defense or StatKind.DefensePercent => s.Defense, StatKind.CritRate => s.CritRate,
            StatKind.CritDamage => s.CritDamage, StatKind.Hit => s.Hit, StatKind.Resistance => s.Resistance,
            _ => s.Attack * (1 + s.CritRate / 100.0 * (s.CritDamage / 100.0 - 1)),
        };
        bool HasOtherEcho() => equipment.GetValueOrDefault(summonId)?.Where(x => x.Key != slot).Any(x => wornItems.Any(i => i.Id == x.Value && RuneEquipment.IsCore(i.Slot) && i.SetId == "echo")) == true;
        return profile.Inventory.Where(x => x.Slot == slot && CanWear(content, summon, x) && (x.SetId != "echo" || !HasOtherEcho())).Select(item =>
        {
            // Candidate simulation changes only a copy; suggestions never equip or transfer anything.
            PlayerProfile preview = compact with { Inventory = worn.Contains(item.Id) ? wornItems : [.. wornItems, item], Gold = Math.Max(profile.Gold, content.GearSystems.TransferGoldCost) };
            PlayerProfile candidate = PlayerProfileRules.Equip(preview, content, summonId, item.Id, content.AlphaRules.Limits);
            double gain = Compared(candidate).Sum(x => Score(x.Stats)) - before.Sum(x => Score(x.Stats));
            string Sets(PlayerProfile p) => string.Join(", ", ActiveSets(p,content,summonId).Select(x => x.Set.DisplayName + " ×" + x.Count));
            string change = $" Sets: [{Sets(compact)}] → [{Sets(candidate)}].";
            return new GearSuggestion(item.Id, gain, $"{priority}: {gain:+0.##;-0.##;0} across the selected party, including replaced gear, leader bonuses, personal and party sets; owner {PlayerProfileRules.EquipmentOwner(profile, item.Id) ?? "backpack"}.{change}");
        }).OrderByDescending(x => x.Score).ThenBy(x => x.ItemId, StringComparer.Ordinal).Take(10).ToArray();
    }

    internal static PlayerProfile Pay(PlayerProfile profile, long gold, string? material = null, long amount = 0)
    {
        if (gold < 0 || amount < 0 || profile.Gold < gold || material is not null && profile.Materials.GetValueOrDefault(material) < amount)
            throw new InvalidOperationException("Not enough gold or materials.");
        var wallet = profile.Materials.ToDictionary(x => x.Key, x => x.Value);
        if (material is not null) wallet[material] = wallet.GetValueOrDefault(material) - amount;
        return profile with { Gold = profile.Gold - gold, Materials = wallet };
    }
    private static ItemInstance Find(PlayerProfile profile, string id) => profile.Inventory.SingleOrDefault(x => x.Id == id) ?? throw new InvalidOperationException("Unknown owned item.");
    private static PlayerProfile Replace(PlayerProfile profile, GameContent content, ItemInstance item)
    {
        PlayerProfile result = profile with { Inventory = profile.Inventory.Select(x => x.Id == item.Id ? item : x).ToArray() };
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits); return result;
    }
}
