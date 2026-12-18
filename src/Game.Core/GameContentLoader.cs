using System.Text.Json;
using System.Text.Json.Serialization;

namespace ScrollsAndSlots.Game.Core;

public static class GameContentLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    public static GameContent Load(string contentRoot)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentRoot);
        string root = Path.GetFullPath(contentRoot);
        GearRuleSetFile gearFile = Read<GearRuleSetFile>(root, "rules", "gear-roll-tables.json");
        DifficultyFile difficultyFile = Read<DifficultyFile>(root, "rules", "difficulties.json");
        StageLayoutFile layout = Read<StageLayoutFile>(root, "zones", "stage-layout.json");
        ZonesFile zonesFile = Read<ZonesFile>(root, "zones", "zones.json");
        ItemsFile itemsFile = Read<ItemsFile>(root, "items", "elwynn-northshire-items.json");
        StarterTeamFile starterFile = Read<StarterTeamFile>(root, "starter", "starter-team.json");

        ValidateSchema(difficultyFile.SchemaVersion, "difficulties");
        ValidateSchema(layout.SchemaVersion, "stage layout");
        ValidateSchema(zonesFile.SchemaVersion, "zones");
        ValidateSchema(itemsFile.SchemaVersion, "items");
        ValidateSchema(starterFile.SchemaVersion, "starter team");

        var gearRules = new GearRuleSet(gearFile);
        ValidateDifficulties(difficultyFile.Difficulties);
        ValidateLayout(layout);

        Dictionary<string, ItemDefinition> items = UniqueById(itemsFile.Items, x => x.Id, "item");
        ValidateItemVisuals(items.Values);
        Dictionary<string, RegularLootPool> regularPools =
            UniqueById(itemsFile.RegularLootPools, x => x.Id, "regular loot pool");
        Dictionary<string, BossLootPool> bossPools =
            UniqueById(itemsFile.BossLootPools, x => x.Id, "boss loot pool");
        ValidateRegularPools(regularPools.Values, items);
        ValidateBossPools(bossPools.Values, items);
        Dictionary<string, ZoneDefinition> zones = BuildZones(zonesFile, layout, regularPools, bossPools);
        ValidateStarterTeam(starterFile.Units);

        return new GameContent(
            gearRules,
            new Dictionary<GameDifficulty, DifficultyDefinition>(difficultyFile.Difficulties),
            items,
            regularPools,
            bossPools,
            zones,
            starterFile.Units.ToArray());
    }

    private static T Read<T>(string root, params string[] parts)
    {
        string path = parts.Aggregate(root, Path.Combine);
        if (!File.Exists(path)) throw new FileNotFoundException($"Required game content is missing: {path}", path);
        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path), JsonOptions)
                ?? throw new InvalidDataException($"Game content '{path}' is empty.");
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException($"Game content '{path}' is invalid: {exception.Message}", exception);
        }
    }

    private static void ValidateSchema(int version, string label)
    {
        if (version != 1) throw new InvalidDataException($"Unsupported {label} schema {version}.");
    }

    private static void ValidateDifficulties(IReadOnlyDictionary<GameDifficulty, DifficultyDefinition> values)
    {
        foreach (GameDifficulty difficulty in Enum.GetValues<GameDifficulty>())
        {
            if (!values.TryGetValue(difficulty, out DifficultyDefinition? definition))
                throw new InvalidDataException($"Difficulty content is missing '{difficulty}'.");
            if (definition.EnemyPowerMultiplier <= 0)
                throw new InvalidDataException($"Difficulty '{difficulty}' needs a positive enemy multiplier.");
            ValidateBand(definition.RegularDrops, $"{difficulty} regular");
            ValidateBand(definition.BossDrops, $"{difficulty} boss");
        }

        if (!values[GameDifficulty.Normal].Enabled || !values[GameDifficulty.Hard].Enabled)
            throw new InvalidDataException("Normal and Hard must be enabled.");
        if (values[GameDifficulty.Hell].Enabled)
            throw new InvalidDataException("Hell is represented in content but is not enabled yet.");

        ItemQuality[] normalRegular = values[GameDifficulty.Normal].RegularDrops.Qualities
            .Select(x => x.Quality).Distinct().ToArray();
        ItemQuality[] normalBoss = values[GameDifficulty.Normal].BossDrops.Qualities
            .Select(x => x.Quality).Distinct().ToArray();
        if (normalRegular.Except([ItemQuality.Common, ItemQuality.Uncommon]).Any() ||
            !normalRegular.Contains(ItemQuality.Common) || !normalRegular.Contains(ItemQuality.Uncommon))
        {
            throw new InvalidDataException("Normal regular stages must roll only Common/Uncommon.");
        }
        if (normalBoss.Except([ItemQuality.Uncommon, ItemQuality.Rare]).Any() ||
            !normalBoss.Contains(ItemQuality.Uncommon) || !normalBoss.Contains(ItemQuality.Rare))
        {
            throw new InvalidDataException("Normal bosses must be Uncommon-or-better with Rare as the maximum.");
        }
        int commonWeight = values[GameDifficulty.Normal].RegularDrops.Qualities
            .Where(x => x.Quality == ItemQuality.Common).Sum(x => x.Weight);
        int uncommonWeight = values[GameDifficulty.Normal].RegularDrops.Qualities
            .Where(x => x.Quality == ItemQuality.Uncommon).Sum(x => x.Weight);
        if (commonWeight <= uncommonWeight)
            throw new InvalidDataException("Normal regular stages must be mostly Common.");
    }

    private static void ValidateBand(DropBand band, string label)
    {
        if (band.MinStars is < 1 or > 6 || band.MaxStars < band.MinStars || band.MaxStars > 6)
            throw new InvalidDataException($"{label} has an invalid star range.");
        if (band.Qualities.Count == 0 || band.Qualities.Any(x => x.Weight <= 0))
            throw new InvalidDataException($"{label} needs positive quality weights.");
    }

    private static void ValidateLayout(StageLayoutFile layout)
    {
        if (string.IsNullOrWhiteSpace(layout.Id)) throw new InvalidDataException("Stage layout id is required.");
        if (layout.Stages.Count != 18) throw new InvalidDataException("Every zone layout must contain exactly 18 stages.");
        for (int i = 0; i < 17; i++)
        {
            StageTemplate stage = layout.Stages[i];
            if (stage.Number != i + 1 || stage.Kind != StageKind.Regular ||
                stage.TargetSlot != GearSlots.All[i] || stage.WaveCount != 3 || stage.EnemyCountPerWave <= 0)
            {
                throw new InvalidDataException(
                    $"Stage {i + 1} must be a three-wave regular stage targeting {GearSlots.All[i]}.");
            }
        }

        StageTemplate boss = layout.Stages[17];
        if (boss.Number != 18 || boss.Kind != StageKind.Boss || boss.TargetSlot is not null ||
            boss.WaveCount != 1 || boss.EnemyCountPerWave != 1)
        {
            throw new InvalidDataException("Stage 18 must be a one-enemy boss wave with no target slot.");
        }
    }

    private static Dictionary<string, ZoneDefinition> BuildZones(
        ZonesFile source,
        StageLayoutFile layout,
        IReadOnlyDictionary<string, RegularLootPool> regularPools,
        IReadOnlyDictionary<string, BossLootPool> bossPools)
    {
        if (source.Zones.Count is < 45 or > 55)
            throw new InvalidDataException("The scenario scaffold should stay close to fifty zones.");

        var result = new Dictionary<string, ZoneDefinition>(StringComparer.Ordinal);
        foreach (ZoneSeed seed in source.Zones)
        {
            if (string.IsNullOrWhiteSpace(seed.Id) || string.IsNullOrWhiteSpace(seed.DisplayName))
                throw new InvalidDataException("Every zone needs an id and display name.");
            if (seed.StageLayoutId != layout.Id)
                throw new InvalidDataException($"Zone '{seed.Id}' references unknown layout '{seed.StageLayoutId}'.");
            if (seed.Enabled && seed.BaseEnemyPower <= 0)
                throw new InvalidDataException($"Enabled zone '{seed.Id}' needs positive enemy power.");
            RegularLootPool? regularPool = seed.RegularLootPoolId is null
                ? null
                : regularPools.GetValueOrDefault(seed.RegularLootPoolId);
            if (seed.Enabled && regularPool is null)
            {
                throw new InvalidDataException($"Enabled zone '{seed.Id}' needs a valid regular loot pool.");
            }
            if (seed.Enabled && layout.Stages.Where(x => x.Kind == StageKind.Regular)
                    .Any(x => x.TargetSlot is null || !regularPool!.CandidatesBySlot.ContainsKey(x.TargetSlot.Value)))
            {
                throw new InvalidDataException(
                    $"Regular loot pool '{seed.RegularLootPoolId}' does not cover every targeted stage slot.");
            }
            if (seed.Enabled && (seed.BossLootPoolId is null || !bossPools.ContainsKey(seed.BossLootPoolId)))
                throw new InvalidDataException($"Enabled zone '{seed.Id}' needs a valid boss loot pool.");
            if (seed.Enabled && (string.IsNullOrWhiteSpace(seed.BossId) ||
                                 string.IsNullOrWhiteSpace(seed.BossDisplayName)))
            {
                throw new InvalidDataException($"Enabled zone '{seed.Id}' needs an authored boss id and display name.");
            }
            if (seed.Enabled && (seed.Hub is null || seed.Backdrop is null))
                throw new InvalidDataException($"Enabled zone '{seed.Id}' needs authored hub and backdrop references.");
            if (seed.Hub is not null) ValidateWorldScene(seed.Hub, $"Zone '{seed.Id}' hub");
            if (seed.Backdrop is not null) ValidateWorldScene(seed.Backdrop, $"Zone '{seed.Id}' backdrop");
            if (seed.Enabled && seed.StageEnemies.Count == 0)
                throw new InvalidDataException($"Enabled zone '{seed.Id}' needs an authored stage-enemy roster.");
            if (seed.StageEnemies.Select(x => x.Id).Distinct(StringComparer.Ordinal).Count() != seed.StageEnemies.Count)
                throw new InvalidDataException($"Zone '{seed.Id}' repeats an authored stage-enemy id.");
            foreach (EncounterUnitTemplate enemy in seed.StageEnemies)
            {
                if (string.IsNullOrWhiteSpace(enemy.Id) || string.IsNullOrWhiteSpace(enemy.DisplayName) ||
                    enemy.CreatureTemplateId is <= 0 ||
                    enemy.CreatureTemplateId.HasValue && string.IsNullOrWhiteSpace(enemy.Source))
                    throw new InvalidDataException($"Zone '{seed.Id}' has an invalid authored stage enemy.");
                ValidateVisual(enemy.Visual, $"Stage enemy '{enemy.Id}'");
            }
            if (seed.BossCreatureTemplateId is <= 0 ||
                seed.BossCreatureTemplateId.HasValue && string.IsNullOrWhiteSpace(seed.BossSource))
                throw new InvalidDataException($"Boss '{seed.BossId}' has an invalid creature-template reference.");
            ValidateVisual(seed.BossVisual, $"Boss '{seed.BossId}'");

            StageDefinition[] stages = layout.Stages.Select(stage => new StageDefinition(
                seed.Id,
                stage.Number,
                stage.Kind,
                stage.TargetSlot,
                stage.WaveCount,
                stage.EnemyCountPerWave,
                checked(seed.BaseEnemyPower + stage.PowerOffset),
                seed.EnemyElement,
                stage.Kind == StageKind.Boss ? seed.BossLootPoolId : null,
                stage.Kind == StageKind.Boss ? seed.BossId : null,
                stage.Kind == StageKind.Boss ? seed.BossDisplayName : null,
                stage.Kind == StageKind.Regular ? seed.RegularLootPoolId : null,
                seed.StageEnemies.ToArray(),
                stage.Kind == StageKind.Boss ? seed.BossVisual : null,
                seed.Backdrop,
                stage.Kind == StageKind.Boss ? seed.BossCreatureTemplateId : null,
                stage.Kind == StageKind.Boss ? seed.BossSource : null)).ToArray();

            if (!result.TryAdd(seed.Id, new ZoneDefinition(
                    seed.Id, seed.DisplayName, seed.Enabled, stages, seed.Hub)))
            {
                throw new InvalidDataException($"Duplicate zone id '{seed.Id}'.");
            }
        }

        if (result.Values.Count(x => x.Enabled) != 1)
            throw new InvalidDataException("The starter scaffold must enable exactly one zone.");
        return result;
    }

    private static void ValidateRegularPools(
        IEnumerable<RegularLootPool> pools,
        IReadOnlyDictionary<string, ItemDefinition> items)
    {
        foreach (RegularLootPool pool in pools)
        {
            if (pool.CandidatesBySlot.Count != GearSlots.All.Count ||
                GearSlots.All.Any(slot => !pool.CandidatesBySlot.ContainsKey(slot)))
                throw new InvalidDataException($"Regular loot pool '{pool.Id}' must cover all seventeen stage slots.");
            ValidatePool(pool.Id, "Regular", pool.CandidatesBySlot, items);
        }
    }

    private static void ValidateBossPools(
        IEnumerable<BossLootPool> pools,
        IReadOnlyDictionary<string, ItemDefinition> items)
    {
        foreach (BossLootPool pool in pools)
        {
            if (pool.CandidatesBySlot.Count == 0)
                throw new InvalidDataException($"Boss loot pool '{pool.Id}' is empty.");
            ValidatePool(pool.Id, "Boss", pool.CandidatesBySlot, items);
        }
    }

    private static void ValidatePool(
        string poolId,
        string label,
        IReadOnlyDictionary<GearSlot, IReadOnlyList<string>> candidatesBySlot,
        IReadOnlyDictionary<string, ItemDefinition> items)
    {
        foreach ((GearSlot slot, IReadOnlyList<string> candidates) in candidatesBySlot)
        {
            if (candidates.Count != 2 || candidates.Distinct(StringComparer.Ordinal).Count() != 2)
                throw new InvalidDataException($"{label} loot pool '{poolId}' slot '{slot}' needs exactly two candidates.");
            foreach (string id in candidates)
            {
                if (!items.TryGetValue(id, out ItemDefinition? item))
                    throw new InvalidDataException($"{label} loot pool '{poolId}' references unknown item '{id}'.");
                if (item.Slot != slot)
                    throw new InvalidDataException($"Item '{id}' does not belong to pool slot '{slot}'.");
            }
        }
    }

    private static void ValidateStarterTeam(IReadOnlyList<CombatUnitTemplate> units)
    {
        if (units.Count != 5) throw new InvalidDataException("The playable starter team must contain five units.");
        if (units.Select(x => x.Id).Distinct(StringComparer.Ordinal).Count() != units.Count)
            throw new InvalidDataException("Starter unit ids must be unique.");
        if (units.Select(x => x.Element).Distinct().Count() != 5)
            throw new InvalidDataException("The starter mock must exercise all five elements.");
        foreach (CombatUnitTemplate unit in units)
        {
            if (unit.Stats.MaxHealth <= 0 || unit.Stats.Attack <= 0 || unit.Stats.Defense < 0 ||
                unit.Stats.Speed <= 0 || unit.Stats.CritRate is < 0 or > 100 || unit.Stats.CritDamage < 100 ||
                unit.Stats.Hit is < 0 or > 100 || unit.Stats.Resistance is < 0 or > 100)
            {
                throw new InvalidDataException($"Starter unit '{unit.Id}' has invalid combat stats.");
            }
            ValidateVisual(unit.Visual, $"Starter unit '{unit.Id}'");
        }
    }

    private static void ValidateItemVisuals(IEnumerable<ItemDefinition> items)
    {
        foreach (ItemDefinition item in items)
        {
            ItemVisualMetadata? visual = item.Visual;
            if (visual is null) continue;
            if (visual.DisplayId is <= 0 || visual.SetId is <= 0 ||
                visual.SourceEra is not null && string.IsNullOrWhiteSpace(visual.SourceEra) ||
                visual.ArmorClass is not null && string.IsNullOrWhiteSpace(visual.ArmorClass) ||
                visual.WeaponClass is not null && string.IsNullOrWhiteSpace(visual.WeaponClass) ||
                visual.ArmorClass is not null && visual.WeaponClass is not null)
            {
                throw new InvalidDataException($"Item '{item.Id}' has invalid visual metadata.");
            }
        }
    }

    private static void ValidateVisual(VisualReference? visual, string label)
    {
        if (visual is null) return;
        if (visual.DisplayId is <= 0 ||
            visual.AssetId is not null && string.IsNullOrWhiteSpace(visual.AssetId) ||
            visual.SourceEra is not null && string.IsNullOrWhiteSpace(visual.SourceEra) ||
            visual.DefaultAnimation is not null && string.IsNullOrWhiteSpace(visual.DefaultAnimation))
        {
            throw new InvalidDataException($"{label} has an invalid visual reference.");
        }
        AppearanceReference? appearance = visual.Appearance;
        if (appearance is not null &&
            (appearance.Race is not null && string.IsNullOrWhiteSpace(appearance.Race) ||
             appearance.Sex is not null && string.IsNullOrWhiteSpace(appearance.Sex) ||
             appearance.SkinId is < 0 || appearance.FaceId is < 0 || appearance.HairStyleId is < 0 ||
             appearance.HairColorId is < 0 || appearance.FacialHairId is < 0))
        {
            throw new InvalidDataException($"{label} has an invalid appearance reference.");
        }
        bool hasIdentity = !string.IsNullOrWhiteSpace(visual.AssetId) || visual.DisplayId.HasValue || appearance is not null;
        if (!hasIdentity)
            throw new InvalidDataException($"{label} visual metadata must carry an explicit asset, display, or appearance reference.");
    }

    private static void ValidateWorldScene(WorldSceneReference scene, string label)
    {
        bool hasAsset = !string.IsNullOrWhiteSpace(scene.AssetId);
        bool hasMap = scene.MapId is >= 0 && !string.IsNullOrWhiteSpace(scene.MapName) &&
                      scene.GridX is >= 0 && scene.GridY is >= 0 &&
                      scene.WorldX.HasValue && scene.WorldY.HasValue && scene.WorldZ.HasValue;
        if (!hasAsset && !hasMap)
            throw new InvalidDataException($"{label} needs an explicit asset id or complete map placement.");
        if (string.IsNullOrWhiteSpace(scene.Preset))
            throw new InvalidDataException($"{label} needs an authored preset name.");
    }

    private static Dictionary<string, T> UniqueById<T>(
        IEnumerable<T> values,
        Func<T, string> idSelector,
        string label)
    {
        var result = new Dictionary<string, T>(StringComparer.Ordinal);
        foreach (T value in values)
        {
            string id = idSelector(value);
            if (string.IsNullOrWhiteSpace(id) || !result.TryAdd(id, value))
                throw new InvalidDataException($"Invalid or duplicate {label} id '{id}'.");
        }
        return result;
    }
}
