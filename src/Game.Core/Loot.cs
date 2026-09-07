namespace ScrollsAndSlots.Game.Core;

public static class LootGenerator
{
    public static ItemInstance RollStageDrop(
        GameContent content,
        ZoneDefinition zone,
        StageDefinition stage,
        GameDifficulty difficulty,
        ulong seed)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(zone);
        ArgumentNullException.ThrowIfNull(stage);
        if (stage.ZoneId != zone.Id || zone.Stages.All(x => x.Number != stage.Number))
            throw new ArgumentException("The stage does not belong to the supplied zone.", nameof(stage));

        DifficultyDefinition difficultyRules = content.Difficulty(difficulty);
        if (!difficultyRules.Enabled)
            throw new InvalidOperationException($"Difficulty '{difficulty}' is not enabled.");
        var random = new DeterministicRng(seed);
        GearSlot slot;
        DropBand band;
        IReadOnlyDictionary<GearSlot, IReadOnlyList<string>> candidatesBySlot;
        string poolId;
        if (stage.Kind == StageKind.Boss)
        {
            if (stage.BossLootPoolId is null ||
                !content.BossLootPools.TryGetValue(stage.BossLootPoolId, out BossLootPool? pool))
            {
                throw new InvalidDataException($"Boss stage '{zone.Id}:{stage.Number}' has no boss loot pool.");
            }
            candidatesBySlot = pool.CandidatesBySlot;
            poolId = pool.Id;
            GearSlot[] eligible = GearSlots.All.Where(candidatesBySlot.ContainsKey).ToArray();
            if (eligible.Length == 0) throw new InvalidDataException($"Boss pool '{pool.Id}' has no eligible slots.");
            slot = eligible[random.NextInt(eligible.Length)];
            band = difficultyRules.BossDrops;
        }
        else
        {
            if (stage.RegularLootPoolId is null ||
                !content.RegularLootPools.TryGetValue(stage.RegularLootPoolId, out RegularLootPool? pool))
            {
                throw new InvalidDataException($"Regular stage '{zone.Id}:{stage.Number}' has no regular loot pool.");
            }
            candidatesBySlot = pool.CandidatesBySlot;
            poolId = pool.Id;
            slot = stage.TargetSlot ?? throw new InvalidDataException("A regular stage needs a target slot.");
            band = difficultyRules.RegularDrops;
        }

        if (!candidatesBySlot.TryGetValue(slot, out IReadOnlyList<string>? candidates) || candidates.Count == 0)
            throw new InvalidDataException($"Loot pool '{poolId}' does not have candidates for '{slot}'.");
        var sourced = EquipmentLoot.Campaign(content, zone, slot);
        string definitionId = sourced.Count > 0 ? sourced[random.NextInt(sourced.Count)].Id : candidates[random.NextInt(candidates.Count)];
        ItemDefinition definition = content.Items[definitionId];
        ItemQuality quality = RollQuality(band, random);
        int stars = random.NextInt(band.MinStars, checked(band.MaxStars + 1));
        ulong itemSeed = random.NextUInt64();
        return GearSystems.AddRollProperties(ItemRoller.Roll(definition, stars, quality, itemSeed, content.GearRules), content);
    }

    private static ItemQuality RollQuality(DropBand band, DeterministicRng random)
    {
        WeightedQuality[] choices = band.Qualities.OrderBy(x => x.Quality).ToArray();
        int total = choices.Sum(x => x.Weight);
        int roll = random.NextInt(total);
        foreach (WeightedQuality choice in choices)
        {
            if (roll < choice.Weight) return choice.Quality;
            roll -= choice.Weight;
        }
        throw new InvalidOperationException("Quality weight selection fell through.");
    }
}
