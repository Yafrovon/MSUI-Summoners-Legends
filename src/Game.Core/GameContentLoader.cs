using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace ScrollsAndSlots.Game.Core;

public static partial class GameContentLoader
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
        EffectsFile effectsFile = Read<EffectsFile>(root, "skills", "effects.json");
        SkillsFile skillsFile = Read<SkillsFile>(root, "skills", "skills.json");
        FamiliesFile familiesFile = Read<FamiliesFile>(root, "families", "families.json");

        ValidateSchema(difficultyFile.SchemaVersion, "difficulties");
        ValidateSchema(layout.SchemaVersion, "stage layout");
        ValidateSchema(zonesFile.SchemaVersion, "zones");
        ValidateSchema(itemsFile.SchemaVersion, "items");
        ValidateSchema(starterFile.SchemaVersion, "starter team");
        ValidateSchema(effectsFile.SchemaVersion, "effects");
        ValidateSchema(skillsFile.SchemaVersion, "skills");
        ValidateSchema(familiesFile.SchemaVersion, "families");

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
        Dictionary<string, EffectDefinition> effects = BuildEffects(effectsFile);
        Dictionary<string, SkillKit> kits = BuildSkillKits(skillsFile, effects);
        Dictionary<string, FamilyDefinition> families = BuildFamilies(familiesFile, kits);
        Dictionary<string, ZoneDefinition> zones = BuildZones(zonesFile, layout, regularPools, bossPools, families);
        ValidateStarterTeam(starterFile.Units);
        ValidateGlobalIdUniqueness(items, zonesFile, effects, kits, families, starterFile.Units);

        var content = new GameContent(
            gearRules,
            new Dictionary<GameDifficulty, DifficultyDefinition>(difficultyFile.Difficulties),
            items,
            regularPools,
            bossPools,
            zones,
            starterFile.Units.ToArray(),
            effects,
            kits,
            families);
        content.SpellPresentation = Read<SpellPresentationFile>(root, "visuals", "spell-variants.json");
        content.SpellPresentation.Validate(content);
        content.LegacyGearRules = new GearRuleSet(Read<GearRuleSetFile>(root, "rules", "legacy-gear-roll-tables.json"));
        content.GearSystems = Read<GearSystemsRules>(root, "rules", "gear-systems.json");
        content.GearSystems.Validate();
        StarterEquipment.ValidateContent(content);
        content.AlphaRules = Read<AlphaRuleSet>(root, "rules", "alpha-progression.json");
        content.AlphaRules.Validate(content);
        content.CombatRules = Read<CombatRuleSet>(root, "rules", "combat-reference.json");
        content.CombatRules.Validate();
        content.Training = Read<TrainingRules>(root, "rules", "training.json");
        content.Training.Validate(content);
        content.SummoningRules = Read<SummoningRuleSet>(root, "rules", "summoning.json");
        content.SummoningRules.Validate(content);
        content.SelectionSummoning = Read<SelectionSummonRules>(root, "rules", "selection-summoning.json");
        content.SelectionSummoning.Validate(content);
        DungeonBenchmarkFile benchmarkFile = Read<DungeonBenchmarkFile>(root, "rules", "dungeon-benchmarks.json");
        ValidateSchema(benchmarkFile.SchemaVersion, "dungeon benchmarks");
        if (string.IsNullOrWhiteSpace(benchmarkFile.Revision)) throw new InvalidDataException("Benchmarks need a revision.");
        foreach (DungeonBenchmark benchmark in benchmarkFile.Benchmarks) benchmark.Validate();
        content.DungeonBenchmarks = UniqueById(benchmarkFile.Benchmarks, x => x.Id, "dungeon benchmark");
        content.WorldBoss = Read<WorldBossRules>(root, "rules", "world-boss.json");
        content.WorldBoss.Validate();
        content.Activities = Read<ActivityRules>(root, "rules", "activities.json");
        content.Activities.Validate(content);
        content.AccountRules = Read<AccountRules>(root, "rules", "account-services.json");
        content.AccountRules.Validate(content);
        content.DungeonEncounters = Read<DungeonEncounterFile>(root, "rules", "dungeon-encounters.json");
        content.DungeonEncounters.Validate(content);
        content.Raids = Read<RaidRules>(root, "rules", "raid-encounters.json");
        content.Raids.Validate(content);
        content.ArenaEncounters = Read<ArenaEncounterRules>(root, "rules", "arena-encounters.json");
        content.ArenaEncounters.Validate(content);
        content.TowerEncounters = Read<TowerEncounterRules>(root, "rules", "tower-encounters.json");
        content.TowerEncounters.Validate(content);
        content.Refuge = Read<RefugePresentation>(root, "visuals", "refuge.json");
        content.Refuge.Validate(content);
        content.PlayerAppearance = Read<PlayerAppearanceRules>(root, "visuals", "player-appearance.json");
        content.PlayerAppearance.Validate();
        foreach (ActivityDefinition activity in content.Activities.Activities.Where(x => x.BenchmarkActivityId is not null))
            if (Enumerable.Range(1, activity.Floors).Any(f => !content.DungeonEncounters.Floors.Any(x => x.ActivityId == activity.Id && x.Floor == f)))
                throw new InvalidDataException("Missing authored dungeon floor.");
        EquipmentLoot.Validate(content);
        var fingerprints = new List<string>();
        foreach (string folder in new[] { "rules", "skills", "families", "items", "zones", "starter", "visuals" })
            foreach (string file in Directory.EnumerateFiles(Path.Combine(root, folder), "*.json", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
                fingerprints.Add(Path.GetRelativePath(root, file).Replace('\\', '/') + ":" + Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(file))));
        content.Fingerprint = Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(string.Join('\n', fingerprints))));
        return content;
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
        // Heroic availability is authored content, not a permanently disabled engine rule.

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
        if (string.IsNullOrWhiteSpace(layout.Id) || layout.Stages.Count is < 2 or > 18)
            throw new InvalidDataException("A chapter needs two to eighteen stages and a layout id.");
        var slots = new HashSet<GearSlot>();
        for (int i = 0; i < layout.Stages.Count - 1; i++)
        {
            StageTemplate stage = layout.Stages[i];
            if (stage.Number != i + 1 || stage.Kind != StageKind.Regular || stage.TargetSlot is null ||
                !slots.Add(stage.TargetSlot.Value) || stage.WaveCount is < 1 or > 5 || stage.EnemyCountPerWave is < 1 or > 5 ||
                stage.PowerOffset < 0 || i > 0 && stage.PowerOffset <= layout.Stages[i - 1].PowerOffset)
                throw new InvalidDataException($"Invalid regular stage {i + 1} in '{layout.Id}'.");
        }
        StageTemplate boss = layout.Stages[^1];
        if (boss.Number != layout.Stages.Count || boss.Kind != StageKind.Boss || boss.TargetSlot is not null ||
            boss.WaveCount != 1 || boss.EnemyCountPerWave is < 1 or > 5 || boss.PowerOffset <= layout.Stages[^2].PowerOffset)
            throw new InvalidDataException("The chapter must end in a stronger boss wave without a target slot.");
    }

    private static Dictionary<string, ZoneDefinition> BuildZones(
        ZonesFile source,
        StageLayoutFile layout,
        IReadOnlyDictionary<string, RegularLootPool> regularPools,
        IReadOnlyDictionary<string, BossLootPool> bossPools,
        IReadOnlyDictionary<string, FamilyDefinition> families)
    {
        if (source.Zones.Count == 0) throw new InvalidDataException("The campaign needs chapters.");

        var result = new Dictionary<string, ZoneDefinition>(StringComparer.Ordinal);
        foreach (ZoneSeed seed in source.Zones)
        {
            if (string.IsNullOrWhiteSpace(seed.Id) || string.IsNullOrWhiteSpace(seed.DisplayName))
                throw new InvalidDataException("Every zone needs an id and display name.");
            if (seed.StageLayoutId != layout.Id)
                throw new InvalidDataException($"Zone '{seed.Id}' references unknown layout '{seed.StageLayoutId}'.");
            StageLayoutFile chapterLayout = seed.StageTemplates.Count == 0 ? layout : layout with { Stages = seed.StageTemplates };
            ValidateLayout(chapterLayout);
            if (seed.ProgressionTier is < 1 or > 100 || seed.Prerequisites.Distinct().Count() != seed.Prerequisites.Count)
                throw new InvalidDataException($"Chapter '{seed.Id}' has invalid progression metadata.");
            if (seed.Enabled && seed.BaseEnemyPower <= 0)
                throw new InvalidDataException($"Enabled zone '{seed.Id}' needs positive enemy power.");
            RegularLootPool? regularPool = seed.RegularLootPoolId is null
                ? null
                : regularPools.GetValueOrDefault(seed.RegularLootPoolId);
            if (seed.Enabled && regularPool is null)
            {
                throw new InvalidDataException($"Enabled zone '{seed.Id}' needs a valid regular loot pool.");
            }
            if (seed.Enabled && chapterLayout.Stages.Where(x => x.Kind == StageKind.Regular)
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
                if (enemy.LevelMin is <= 0 || enemy.LevelMax is <= 0 || enemy.Rank is < 0 or > 4 ||
                    enemy.LevelMin.HasValue != enemy.LevelMax.HasValue ||
                    enemy.LevelMax < enemy.LevelMin)
                {
                    throw new InvalidDataException($"Stage enemy '{enemy.Id}' has an invalid client level or rank.");
                }
                if (enemy.FamilyId is not null && !families.ContainsKey(enemy.FamilyId))
                    throw new InvalidDataException($"Stage enemy '{enemy.Id}' references unknown family '{enemy.FamilyId}'.");
                ValidateVisual(enemy.Visual, $"Stage enemy '{enemy.Id}'");
            }
            if (seed.BossCreatureTemplateId is <= 0 ||
                seed.BossCreatureTemplateId.HasValue && string.IsNullOrWhiteSpace(seed.BossSource))
                throw new InvalidDataException($"Boss '{seed.BossId}' has an invalid creature-template reference.");
            if (seed.BossFamilyId is not null && !families.ContainsKey(seed.BossFamilyId)) throw new InvalidDataException("Unknown boss family.");
            ValidateVisual(seed.BossVisual, $"Boss '{seed.BossId}'");

            IReadOnlyList<ZoneStageSeed> authored = seed.Enabled ? ValidateStages(seed, chapterLayout) : [];
            Dictionary<string, EncounterUnitTemplate> known =
                seed.StageEnemies.ToDictionary(x => x.Id, StringComparer.Ordinal);
            EncounterUnitTemplate? bossUnit = seed.BossId is null ? null : new EncounterUnitTemplate
            {
                Id = seed.BossId,
                DisplayName = seed.BossDisplayName ?? seed.BossId,
                Element = seed.EnemyElement,
                CreatureTemplateId = seed.BossCreatureTemplateId,
                Source = seed.BossSource,
                FamilyId = seed.BossFamilyId,
                Visual = seed.BossVisual,
            };

            StageDefinition[] stages = chapterLayout.Stages.Select((stage, index) =>
            {
                ZoneStageSeed? authoredStage = index < authored.Count ? authored[index] : null;
                return new StageDefinition(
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
                    authoredStage is null
                        ? seed.StageEnemies.ToArray()
                        : authoredStage.Roster.Select(id => known[id]).ToArray(),
                    stage.Kind == StageKind.Boss ? seed.BossVisual : null,
                    seed.Backdrop,
                    stage.Kind == StageKind.Boss ? seed.BossCreatureTemplateId : null,
                    stage.Kind == StageKind.Boss ? seed.BossSource : null,
                    authoredStage?.Waves
                        .Select(wave => (IReadOnlyList<EncounterUnitTemplate>)wave.Enemies
                            .Select(id => known.TryGetValue(id, out EncounterUnitTemplate? unit) ? unit : bossUnit!)
                            .ToArray())
                        .ToArray(),
                    authoredStage?.Arena);
            }).ToArray();

            if (!result.TryAdd(seed.Id, new ZoneDefinition(
                    seed.Id, seed.DisplayName, seed.Enabled, stages, seed.Hub, seed.Prerequisites, seed.ProgressionTier, seed.IsHome)))
            {
                throw new InvalidDataException($"Duplicate zone id '{seed.Id}'.");
            }
        }

        var visited = new HashSet<string>();
        var visiting = new HashSet<string>();
        void Visit(string id)
        {
            if (visited.Contains(id)) return;
            if (!visiting.Add(id)) throw new InvalidDataException("Campaign prerequisites contain a cycle.");
            foreach (string parent in result[id].Prerequisites ?? [])
            {
                if (!result.TryGetValue(parent, out ZoneDefinition? prerequisite) || result[id].Enabled && !prerequisite.Enabled)
                    throw new InvalidDataException($"Chapter '{id}' has an unavailable prerequisite '{parent}'.");
                Visit(parent);
            }
            visiting.Remove(id); visited.Add(id);
        }
        foreach (string id in result.Keys) Visit(id);
        if (!result.Values.Any(x => x.Enabled)) throw new InvalidDataException("The campaign needs an enabled chapter.");
        return result;
    }

    private static IReadOnlyList<ZoneStageSeed> ValidateStages(ZoneSeed seed, StageLayoutFile layout)
    {
        if (seed.Stages.Count != layout.Stages.Count)
            throw new InvalidDataException($"Zone '{seed.Id}' must author all {layout.Stages.Count} stages.");

        var known = seed.StageEnemies.ToDictionary(x => x.Id, StringComparer.Ordinal);
        var arenas = new HashSet<int>();
        for (int index = 0; index < seed.Stages.Count; index++)
        {
            ZoneStageSeed stage = seed.Stages[index];
            StageTemplate template = layout.Stages[index];
            if (stage.Number != template.Number)
                throw new InvalidDataException($"Zone '{seed.Id}' stage {index + 1} is out of order.");
            if (stage.Roster.Count == 0 ||
                stage.Roster.Distinct(StringComparer.Ordinal).Count() != stage.Roster.Count ||
                stage.Roster.Any(id => !known.ContainsKey(id)))
            {
                throw new InvalidDataException($"Zone '{seed.Id}' stage {stage.Number} has an invalid roster.");
            }
            if (stage.Waves.Count != template.WaveCount)
                throw new InvalidDataException($"Zone '{seed.Id}' stage {stage.Number} needs {template.WaveCount} waves.");
            for (int wave = 0; wave < stage.Waves.Count; wave++)
            {
                StageWaveSeed composition = stage.Waves[wave];
                if (composition.Number != wave + 1 || composition.Enemies.Count < 1 || composition.Enemies.Count > template.EnemyCountPerWave)
                    throw new InvalidDataException($"Zone '{seed.Id}' stage {stage.Number} wave {wave + 1} is malformed.");
                foreach (string id in composition.Enemies)
                {
                    bool boss = template.Kind == StageKind.Boss && id == seed.BossId;
                    if (!boss && !stage.Roster.Contains(id, StringComparer.Ordinal))
                        throw new InvalidDataException($"Zone '{seed.Id}' stage {stage.Number} fields unknown '{id}'.");
                }
            }
            if (stage.Arena is null || stage.Arena.ArenaIndex < 0 ||
                string.IsNullOrWhiteSpace(stage.Arena.Source) || !arenas.Add(stage.Arena.ArenaIndex))
            {
                throw new InvalidDataException($"Zone '{seed.Id}' stage {stage.Number} needs a distinct authored arena.");
            }
        }
        return seed.Stages;
    }

    private static Dictionary<string, EffectDefinition> BuildEffects(EffectsFile source)
    {
        Dictionary<string, EffectDefinition> effects = UniqueById(source.Effects, x => x.Id, "effect");
        foreach (EffectDefinition effect in effects.Values)
        {
            if (effect.DefaultDurationTurns < 0 || effect.MaxStacks < 1)
                throw new InvalidDataException($"Effect '{effect.Id}' has an invalid duration or stack limit.");
            if (effect.Magnitude.HasValue == (effect.MagnitudeUnit == EffectMagnitudeUnit.None))
                throw new InvalidDataException($"Effect '{effect.Id}' must pair a magnitude with a unit.");
            if (effect.Magnitude is < 0)
                throw new InvalidDataException($"Effect '{effect.Id}' cannot carry a negative magnitude.");
            if (effect.SourceSpellId <= 0 || !effect.Icon.StartsWith(@"Interface\Icons\", StringComparison.Ordinal))
                throw new InvalidDataException($"Effect '{effect.Id}' needs a client spell id and icon.");
            if (effect.Polarity == EffectPolarity.Beneficial && effect.BlockedByImmunity)
                throw new InvalidDataException($"Effect '{effect.Id}' is beneficial and cannot be blocked by immunity.");
        }

        EffectBehavior[] missing = Enum.GetValues<EffectBehavior>()
            .Where(behavior => effects.Values.All(x => x.Behavior != behavior))
            .ToArray();
        if (missing.Length > 0)
            throw new InvalidDataException($"The effect catalogue is missing '{string.Join(", ", missing)}'.");
        return effects;
    }

    private static Dictionary<string, SkillKit> BuildSkillKits(
        SkillsFile source,
        IReadOnlyDictionary<string, EffectDefinition> effects)
    {
        Dictionary<string, SkillKit> kits = UniqueById(source.Kits, x => x.Id, "skill kit");
        foreach (SkillKit kit in kits.Values)
        {
            if (kit.Skills.Count is < 4 or > 5)
                throw new InvalidDataException($"Skill kit '{kit.Id}' must declare four slots, or an authored fifth.");
            ValidateSource(kit.Source, $"Skill kit '{kit.Id}'");
            if (kit.LeaderSkill is { } leader &&
                (string.IsNullOrWhiteSpace(leader.DisplayName) || leader.SourceSpellId <= 0 ||
                 !leader.Icon.StartsWith(@"Interface\Icons\", StringComparison.Ordinal) ||
                 leader.Percent is < 1 or > 50))
            {
                throw new InvalidDataException($"Skill kit '{kit.Id}' has an invalid leader skill.");
            }

            for (int index = 0; index < kit.Skills.Count; index++)
            {
                SkillDefinition skill = kit.Skills[index];
                if (skill.Slot != index + 1)
                    throw new InvalidDataException($"Skill '{skill.Id}' is out of slot order in kit '{kit.Id}'.");
                if (!Enum.IsDefined(skill.PassiveTrigger) || skill.CooldownTurns is < 0 or > 6 ||
                    (skill.Slot == 1 && (skill.IsPassive || skill.CooldownTurns != 0)) ||
                    (!skill.IsPassive && skill.Slot != 1 && skill.CooldownTurns == 0))
                    throw new InvalidDataException($"Skill '{skill.Id}' has an illegal cooldown for slot {skill.Slot}.");
                if (skill.UnawakenedEffectChance is < 1 or > 100 || skill.RequiresAwakening && skill.Slot == 1 || skill.ReferenceSkillId <= 0)
                    throw new InvalidDataException("Invalid awakening or skill reference binding.");
                if (skill.SourceSpellId <= 0 || !skill.Icon.StartsWith(@"Interface\Icons\", StringComparison.Ordinal))
                    throw new InvalidDataException($"Skill '{skill.Id}' needs a client spell id and icon.");
                if (skill.DrainDamagePercent is < 0 or > 100 || skill.FinalHitMultiplierPercent is < 1 or > 1000 ||
                    skill.FinalHitAllEnemies && (skill.HitCount < 2 || skill.Target.Scope != SkillTargetScope.SingleEnemy) ||
                    skill.SeekLowestHealth && skill.Target.Scope != SkillTargetScope.SingleEnemy) throw new InvalidDataException("Invalid repeated-hit targeting or drain.");
                if (skill.HitCount is < 1 or > 5)
                    throw new InvalidDataException($"Skill '{skill.Id}' must land one to five hits.");
                if (skill.Target.Count is < 1 or > 5 ||
                    (skill.Target.Count != 1 &&
                     skill.Target.Scope is not (SkillTargetScope.RandomEnemy or SkillTargetScope.RandomAlly)))
                {
                    throw new InvalidDataException($"Skill '{skill.Id}' has an illegal target count.");
                }
                if (skill.Damage is { } damage &&
                    (damage.MultiplierPercent is < 1 or > 2000 || damage.FlatBonus is < -1000 or > 100000 ||
                     damage.TargetMaxHealthPercent is < 0 or > 100 || damage.SpeedDivisor is < 0 or > 1000 || damage.SpeedOffset is < 0 or > 1000))
                {
                    throw new InvalidDataException($"Skill '{skill.Id}' has an invalid damage expression.");
                }
                foreach (EffectApplication application in skill.Effects)
                {
                    if (!effects.ContainsKey(application.EffectId))
                        throw new InvalidDataException($"Skill '{skill.Id}' references unknown effect '{application.EffectId}'.");
                    if (application.ChancePercent is < 1 or > 100)
                        throw new InvalidDataException($"Skill '{skill.Id}' has an out-of-range effect chance.");
                    if (application.DurationTurns is < 0 || application.Magnitude is < 0)
                        throw new InvalidDataException($"Skill '{skill.Id}' overrides an effect with a negative value.");
                }
            }
        }
        return kits;
    }

    private static Dictionary<string, FamilyDefinition> BuildFamilies(
        FamiliesFile source,
        IReadOnlyDictionary<string, SkillKit> kits)
    {
        Dictionary<string, FamilyDefinition> families = UniqueById(source.Families, x => x.Id, "family");
        var playerIdentities = new HashSet<string>(StringComparer.Ordinal);
        var awakenedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (FamilyDefinition family in families.Values)
        {
            if (family.Source.Kind == FamilySourceKind.PlayerClass && !playerIdentities.Add(PlayerFamilyIdentity.Key(family.Source)))
                throw new InvalidDataException("A player family repeats a race/sex/class identity.");
            if (family.NaturalGrade is < 1 or > 5)
                throw new InvalidDataException($"Family '{family.Id}' needs a natural grade of 1-5.");
            ValidateSource(family.Source, $"Family '{family.Id}'");
            if (family.Members.Count != 5 || family.Members.Select(x => x.Element).Distinct().Count() != 5)
                throw new InvalidDataException($"Family '{family.Id}' must field one member per element.");

            foreach (FamilyMember member in family.Members)
            {
                if (string.IsNullOrWhiteSpace(member.Id) || string.IsNullOrWhiteSpace(member.DisplayName) ||
                    string.IsNullOrWhiteSpace(member.AwakenedName) || !awakenedNames.Add(member.AwakenedName))
                    throw new InvalidDataException($"Family '{family.Id}' has an unnamed member.");
                // Unawakened a member is "<Element> <Family>"; the proper name arrives with awakening.
                if (member.DisplayName != $"{member.Element} {family.DisplayName}" ||
                    member.AwakenedName == member.DisplayName)
                {
                    throw new InvalidDataException($"Family member '{member.Id}' is not named '<Element> {family.DisplayName}'.");
                }
                if (member.Stats.MaxHealth <= 0 || member.Stats.Attack <= 0 || member.Stats.Defense < 0 ||
                    member.Stats.Speed <= 0 || member.Stats.CritRate is < 0 or > 100 ||
                    member.Stats.CritDamage < 100 || member.Stats.Hit is < 0 or > 100 ||
                    member.Stats.Resistance is < 0 or > 100)
                {
                    throw new InvalidDataException($"Family member '{member.Id}' has invalid combat stats.");
                }
                if (member.ReferenceGrowth is { } growth && (growth.Base is null || growth.Awakened is null ||
                    !double.IsFinite(growth.BudgetMultiplier) || growth.BudgetMultiplier <= 0 || growth.BudgetMultiplier > 10 ||
                    new[] { growth.Base, growth.Awakened }.Any(r => r.HitPoints <= 0 || r.Attack <= 0 || r.Defense <= 0)))
                    throw new InvalidDataException("Invalid reference growth.");
                foreach (CombatStats anchor in new[] { member.MaxLevelStats, member.AwakenedMaxLevelStats }.OfType<CombatStats>())
                    if (anchor.MaxHealth <= 0 || anchor.Attack <= 0 || anchor.Defense < 0 || anchor.Speed <= 0 || anchor.CritRate is < 0 or > 100 ||
                        anchor.CritDamage < 100 || anchor.Hit is < 0 or > 100 || anchor.Resistance is < 0 or > 100)
                        throw new InvalidDataException("Invalid source stat anchor.");
                if (member.AwakenedMaxLevelStats is not null && member.MaxLevelStats is null) throw new InvalidDataException("Awakened anchor needs the base endpoint.");
                ValidateMemberVisual(family, member);
                ValidateVisual(member.Visual, $"Family member '{member.Id}'");
                if (!kits.TryGetValue(member.SkillKitId, out SkillKit? kit))
                    throw new InvalidDataException($"Family member '{member.Id}' references unknown kit '{member.SkillKitId}'.");
                if (family.Source.Kind == FamilySourceKind.PlayerClass &&
                    (string.IsNullOrWhiteSpace(member.SpecIdentity) || PlayerFamilyIdentity.Key(kit.Source) != PlayerFamilyIdentity.Key(family.Source)))
                    throw new InvalidDataException($"Member '{member.Id}' must preserve its family race, sex and class and author its spec/element identity.");
                int naturalGrade = member.NaturalGrade ?? family.NaturalGrade;
                if (naturalGrade is < 1 or > 5)
                    throw new InvalidDataException($"Member '{member.Id}' needs a natural grade of 1-5.");
                // Leader presence is authored per member; mixed-grade families do not share a forced rule.
                if (kit.DisplayName != member.DisplayName)
                    throw new InvalidDataException($"Kit '{kit.Id}' and member '{member.Id}' disagree on the unawakened name.");
            }
        }

        // Half the catalogue drifting out of reach is how the two documents stopped agreeing before.
        string[] orphans = kits.Keys
            .Except(families.Values.SelectMany(x => x.Members).Select(x => x.SkillKitId), StringComparer.Ordinal)
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToArray();
        if (orphans.Length > 0)
            throw new InvalidDataException($"No family member fields skill kit '{string.Join("', '", orphans)}'.");
        return families;
    }

    /// <summary>
    /// A creature family wears the creature display it was extracted from; a player-class family wears the
    /// summon model published by the vanilla character pack, which has no creature display id at all.
    /// </summary>
    private static void ValidateMemberVisual(FamilyDefinition family, FamilyMember member)
    {
        VisualReference? visual = member.Visual;
        bool valid = family.Source.Kind switch
        {
            FamilySourceKind.Creature => visual is { DisplayId: > 0 } &&
                                         visual.AssetId == $"models/vanilla/creature/{visual.DisplayId}",
            _ => visual is { DisplayId: null } && visual.AssetId == PlayerFamilyIdentity.ModelAssetId(family.Source) &&
                 (visual.Appearance is null || (visual.Appearance.Race == family.Source.PlayerRace && visual.Appearance.Sex == family.Source.PlayerSex)),
        };
        if (!valid)
            throw new InvalidDataException($"Family member '{member.Id}' needs a client display id.");
    }

    private static void ValidateSource(FamilySource source, string label)
    {
        if (source.Kind == FamilySourceKind.Creature && source.CreatureEntries.Count == 0)
            throw new InvalidDataException($"{label} needs at least one creature entry.");
        if (source.Kind == FamilySourceKind.PlayerClass) _ = PlayerFamilyIdentity.Key(source);
        if (string.IsNullOrWhiteSpace(source.SourceTable))
            throw new InvalidDataException($"{label} needs a named source table.");
    }

    private static void ValidateGlobalIdUniqueness(
        IReadOnlyDictionary<string, ItemDefinition> items,
        ZonesFile zones,
        IReadOnlyDictionary<string, EffectDefinition> effects,
        IReadOnlyDictionary<string, SkillKit> kits,
        IReadOnlyDictionary<string, FamilyDefinition> families,
        IReadOnlyList<CombatUnitTemplate> starterTeam)
    {
        IEnumerable<string> all = items.Keys
            .Concat(zones.Zones.Select(zone => zone.Id))
            .Concat(zones.Zones.SelectMany(zone => zone.StageEnemies).Select(enemy => enemy.Id))
            .Concat(effects.Keys)
            .Concat(kits.Keys)
            .Concat(kits.Values.SelectMany(kit => kit.Skills).Select(skill => skill.Id))
            .Concat(families.Keys)
            .Concat(families.Values.SelectMany(family => family.Members).Select(member => member.Id))
            .Concat(starterTeam.Select(unit => unit.Id));

        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (string id in all)
        {
            if (!KebabCase().IsMatch(id))
                throw new InvalidDataException($"Content id '{id}' is not kebab-case.");
            if (!seen.Add(id))
                throw new InvalidDataException($"Content id '{id}' is used by more than one document.");
        }
    }

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
    private static partial Regex KebabCase();

    private static void ValidateRegularPools(
        IEnumerable<RegularLootPool> pools,
        IReadOnlyDictionary<string, ItemDefinition> items)
    {
        foreach (RegularLootPool pool in pools)
        {
            if (pool.CandidatesBySlot.Count == 0)
                throw new InvalidDataException($"Regular loot pool '{pool.Id}' is empty.");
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
            if (candidates.Count == 0 || candidates.Distinct(StringComparer.Ordinal).Count() != candidates.Count)
                throw new InvalidDataException($"{label} loot pool '{poolId}' slot '{slot}' needs distinct nonempty candidates.");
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
            if (item.Delivery is not null && item.Slot is not (GearSlot.MainHand or GearSlot.OffHand))
                throw new InvalidDataException($"Item '{item.Id}' declares a delivery outside a weapon slot.");
            if (item.Delivery == SkillDelivery.Spell)
                throw new InvalidDataException($"Item '{item.Id}' cannot declare spell delivery; skills own that.");
            if (item.SourceItemEntry is <= 0 ||
                item.SourceItemEntry.HasValue && string.IsNullOrWhiteSpace(item.Source))
            {
                throw new InvalidDataException($"Item '{item.Id}' has an invalid source item entry.");
            }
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
