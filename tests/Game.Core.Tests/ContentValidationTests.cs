namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class ContentValidationTests
{
    [Fact]
    public void EveryContentFamilyHasAWellFormedCheckedInSchema()
    {
        string directory = Path.Combine(AppContext.BaseDirectory, "content", "schemas");
        string[] expected =
        [
            "gear-roll-tables.schema.json",
            "difficulties.schema.json",
            "stage-layout.schema.json",
            "zones.schema.json",
            "items.schema.json",
            "starter-team.schema.json",
            "families.schema.json",
            "effects.schema.json",
            "skills.schema.json",
        ];
        foreach (string name in expected)
        {
            string path = Path.Combine(directory, name);
            Assert.True(File.Exists(path), $"Missing schema {name}");
            using System.Text.Json.JsonDocument schema =
                System.Text.Json.JsonDocument.Parse(File.ReadAllText(path));
            Assert.Equal(
                "https://json-schema.org/draft/2020-12/schema",
                schema.RootElement.GetProperty("$schema").GetString());
        }
    }

    [Fact]
    public void StarterContentHasExactScenarioShape()
    {
        GameContent content = TestContent.Value;
        Assert.Equal(24, content.Zones.Count);
        ZoneDefinition zone = content.Zone("elwynn-northshire");
        Assert.Equal("elwynn-northshire", zone.Id);
        Assert.Equal(11, zone.Stages.Count);

        GearSlot[] startingSlots = [GearSlot.Chest, GearSlot.Wrist, GearSlot.Hands, GearSlot.Waist, GearSlot.Legs, GearSlot.Feet, GearSlot.Back, GearSlot.Tabard, GearSlot.MainHand, GearSlot.OffHand];
        for (int index = 0; index < startingSlots.Length; index++)
        {
            StageDefinition stage = zone.Stages[index];
            Assert.Equal(index + 1, stage.Number);
            Assert.Equal(StageKind.Regular, stage.Kind);
            Assert.Equal(startingSlots[index], stage.TargetSlot);
            Assert.InRange(stage.WaveCount, 3, 5);
            Assert.Equal(5, stage.EnemyCountPerWave);
            Assert.Equal("elwynn-northshire-regular", stage.RegularLootPoolId);
            Assert.Null(stage.BossLootPoolId);
        }

        StageDefinition boss = zone.Stages[^1];
        Assert.Equal(11, boss.Number);
        Assert.Equal(StageKind.Boss, boss.Kind);
        Assert.Null(boss.TargetSlot);
        Assert.Equal(1, boss.WaveCount);
        Assert.Equal(3, boss.EnemyCountPerWave);
        Assert.Equal("elwynn-hogger", boss.BossId);
        Assert.Equal("Hogger", boss.BossDisplayName);
        Assert.Equal("elwynn-northshire-boss", boss.BossLootPoolId);
        Assert.Null(boss.RegularLootPoolId);
        Assert.All(content.Zones.Values, x => Assert.True(x.Enabled));
    }

    [Fact]
    public void RulesExposeExactElementsSlotsAndDifficulties()
    {
        Assert.Equal(5, Enum.GetValues<Element>().Length);
        Assert.Equal(17, GearSlots.All.Count);
        Assert.Equal(17, GearSlots.All.Distinct().Count());
        Assert.True(TestContent.Value.Difficulty(GameDifficulty.Normal).Enabled);
        Assert.True(TestContent.Value.Difficulty(GameDifficulty.Hard).Enabled);
        Assert.True(TestContent.Value.Difficulty(GameDifficulty.Heroic).Enabled);
    }

    [Fact]
    public void MainStatTablesMatchSixInscriptionAnatomy()
    {
        GearRuleSet rules = TestContent.Value.GearRules;
        AssertMain(rules, GearSlot.MainHand, StatKind.AttackPower);
        AssertMain(rules, GearSlot.OffHand, StatKind.AttackPower);
        AssertMain(rules, GearSlot.Hands, StatKind.AttackPower);
        AssertMain(rules, GearSlot.Chest, StatKind.Defense);
        AssertMain(rules, GearSlot.Legs, StatKind.HitPoints);
        StatKind[] flexible = [StatKind.AttackPower, StatKind.AttackPowerPercent, StatKind.HitPoints, StatKind.HitPointsPercent, StatKind.Defense, StatKind.DefensePercent];
        AssertMain(rules, GearSlot.Shoulder, [.. flexible, StatKind.Hit, StatKind.Resistance]);
        AssertMain(rules, GearSlot.Feet, [.. flexible, StatKind.Speed]);
        AssertMain(rules, GearSlot.Head, [.. flexible, StatKind.CritRate, StatKind.CritDamage]);
        AssertMain(rules, GearSlot.Back, StatKind.Speed);

        StatKind[] percent = [StatKind.AttackPowerPercent, StatKind.HitPointsPercent, StatKind.DefensePercent];
        AssertMain(rules, GearSlot.Wrist, percent);
        AssertMain(rules, GearSlot.Waist, percent);
        AssertMain(rules, GearSlot.Tabard, percent);
        AssertMain(rules, GearSlot.Ring1, StatKind.CritRate, StatKind.CritDamage, StatKind.AttackPowerPercent);
        AssertMain(rules, GearSlot.Ring2, StatKind.CritRate, StatKind.CritDamage, StatKind.AttackPowerPercent);
        AssertMain(rules, GearSlot.Trinket1, StatKind.Hit, StatKind.Resistance, StatKind.HitPointsPercent);
        AssertMain(rules, GearSlot.Trinket2, StatKind.Hit, StatKind.Resistance, StatKind.HitPointsPercent);
        AssertMain(
            rules,
            GearSlot.Neck,
            StatKind.AttackPowerPercent,
            StatKind.HitPointsPercent,
            StatKind.DefensePercent,
            StatKind.CritRate,
            StatKind.CritDamage,
            StatKind.Hit,
            StatKind.Resistance);
    }

    [Fact]
    public void RegularAndBossPoolsHaveIndependentAuthoredEligibility()
    {
        GameContent content = TestContent.Value;
        RegularLootPool regular = content.RegularLootPools["eastern-plaguelands-regular"];
        Assert.Equal(17, regular.CandidatesBySlot.Count);
        foreach (GearSlot slot in GearSlots.All)
        {
            IReadOnlyList<string> candidates = regular.CandidatesBySlot[slot];
            Assert.NotEmpty(candidates);
            Assert.Equal(candidates.Count, candidates.Distinct().Count());
            Assert.All(candidates, id => Assert.Equal(slot, content.Items[id].Slot));
        }

        BossLootPool boss = content.BossLootPools["elwynn-northshire-boss"];
        GearSlot[] eligible =
        [
            GearSlot.Chest, GearSlot.Wrist,
            GearSlot.Hands, GearSlot.Waist, GearSlot.Legs, GearSlot.Feet,
            GearSlot.Back, GearSlot.Tabard, GearSlot.MainHand, GearSlot.OffHand,
        ];
        Assert.Equal(eligible.OrderBy(x => x), boss.CandidatesBySlot.Keys.OrderBy(x => x));
        Assert.All(boss.CandidatesBySlot, pair =>
        {
            Assert.NotEmpty(pair.Value);
            Assert.Equal(pair.Value.Count, pair.Value.Distinct().Count());
            Assert.All(pair.Value, id => Assert.Equal(pair.Key, content.Items[id].Slot));
        });
        Assert.DoesNotContain(GearSlot.Neck, boss.CandidatesBySlot.Keys);
        Assert.DoesNotContain(GearSlot.Ring1, boss.CandidatesBySlot.Keys);
        Assert.DoesNotContain(GearSlot.Ring2, boss.CandidatesBySlot.Keys);
        Assert.DoesNotContain(GearSlot.Trinket1, boss.CandidatesBySlot.Keys);
        Assert.DoesNotContain(GearSlot.Trinket2, boss.CandidatesBySlot.Keys);
    }

    [Fact]
    public void NorthshireSceneAndCreatureReferencesMatchVerifiedSources()
    {
        ZoneDefinition zone = TestContent.Value.Zone("elwynn-northshire");
        WorldSceneReference hub = Assert.IsType<WorldSceneReference>(zone.Hub);
        Assert.Equal("northshire", hub.Preset);
        Assert.Equal(0, hub.MapId);
        Assert.Equal("Azeroth", hub.MapName);
        Assert.Equal(48, hub.GridX);
        Assert.Equal(32, hub.GridY);
        Assert.Equal(-8949.95, hub.WorldX);
        Assert.Equal(-132.493, hub.WorldY);
        Assert.Equal(83.5312, hub.WorldZ);

        StageDefinition first = zone.Stages[0];
        Assert.NotEqual(hub, first.Backdrop);
        Assert.Equal("data/vanilla/regions/elwynn-forest", first.Backdrop!.AssetId);
        EncounterUnitTemplate[] roster = Assert.IsAssignableFrom<IEnumerable<EncounterUnitTemplate>>(
            first.EnemyRoster).ToArray();
        Assert.Collection(
            roster.OrderBy(x => x.CreatureTemplateId),
            vermin =>
            {
                Assert.Equal(6, vermin.CreatureTemplateId);
                Assert.Equal("Kobold Vermin", vermin.DisplayName);
                Assert.Equal("VMaNGOS creature_template", vermin.Source);
                VisualReference verminVisual = Assert.IsType<VisualReference>(vermin.Visual);
                Assert.Equal("models/vanilla/creature/10913", verminVisual.AssetId);
                Assert.Equal(10913, verminVisual.DisplayId);
            },
            laborer =>
            {
                Assert.Equal(80, laborer.CreatureTemplateId);
                Assert.Equal("Kobold Laborer", laborer.DisplayName);
                Assert.Equal("VMaNGOS creature_template", laborer.Source);
                VisualReference laborerVisual = Assert.IsType<VisualReference>(laborer.Visual);
                Assert.Equal("models/vanilla/creature/365", laborerVisual.AssetId);
                Assert.Equal(365, laborerVisual.DisplayId);
            });

        StageDefinition boss = zone.Stages[^1];
        Assert.Equal(448, boss.BossCreatureTemplateId);
        Assert.Equal("VMaNGOS creature_template", boss.BossSource);
        VisualReference hogger = Assert.IsType<VisualReference>(boss.BossVisual);
        Assert.Equal("models/vanilla/creature/384", hogger.AssetId);
        Assert.Equal(384, hogger.DisplayId);
        Assert.Equal("data/vanilla/regions/elwynn-northshire", hub.AssetId);
    }

    [Fact]
    public void UnknownVisualIdsRemainExplicitlyNullableAndItemNamesAreAuthored()
    {
        GameContent content = TestContent.Value;
        Assert.All(content.StarterTeam, unit =>
        {
            Assert.Null(unit.Visual);
            Assert.InRange(unit.Stats.Hit, 0, 100);
            Assert.InRange(unit.Stats.Resistance, 0, 100);
        });
        Assert.All(content.Items.Values, item =>
        {
            if (item.Visual is null)
            {
                Assert.Null(item.Visual);
                Assert.Null(item.Delivery);
                Assert.Null(item.Source);
            }
            else
            {
                ItemVisualMetadata visual = Assert.IsType<ItemVisualMetadata>(item.Visual);
                Assert.True(visual.DisplayId > 0);
                Assert.Contains(visual.SourceEra, new[] { "vanilla", "tbc" });
                Assert.NotNull(item.Source);
                Assert.True(item.Delivery is null || item.Slot is GearSlot.MainHand or GearSlot.OffHand);
            }
            if (item.Acquisition is null) Assert.DoesNotMatch(@"\s(?:I|II)$", item.DisplayName);
        });
    }

    [Fact]
    public void ItemsNeverStoreAnElement()
    {
        Assert.DoesNotContain(typeof(ItemDefinition).GetProperties(), x => x.PropertyType == typeof(Element));
        Assert.DoesNotContain(typeof(ItemInstance).GetProperties(), x => x.PropertyType == typeof(Element));
        Assert.Equal(GearVisualType.Dark, GearVisualResolver.ForWearer(Element.Dark));
    }

    /// <summary>
    /// A display id content names but the pack recipe does not build renders as a placeholder capsule
    /// at runtime, silently. The recipe is the only place that list lives, so compare against it.
    /// </summary>
    [Fact]
    public void ContentDisplayIdsAreAllBuiltByThePackRecipe()
    {
        GameContent content = TestContent.Value;
        int[] referenced = content.Zones.Values
            .SelectMany(zone => zone.Stages)
            .SelectMany(stage => (stage.EnemyRoster ?? []).Select(x => x.Visual).Append(stage.BossVisual))
            .Concat(content.Families.Values.SelectMany(x => x.Members).Select(x => x.Visual))
            .Select(visual => visual?.DisplayId)
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .Distinct()
            .OrderBy(id => id)
            .ToArray();

        string recipe = File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "tools", "build-northshire.ps1"));
        int[] built = System.Text.RegularExpressions.Regex.Matches(recipe, @"""(\d+):[a-z0-9-]+""")
            .Select(match => int.Parse(match.Groups[1].Value))
            .ToArray();

        Assert.NotEmpty(referenced);
        Assert.Equal(built.Length, built.Distinct().Count());
        Assert.Empty(referenced.Except(built));
    }

    private static void AssertMain(GearRuleSet rules, GearSlot slot, params StatKind[] expected) =>
        Assert.Equal(expected.OrderBy(x => x), rules.ForSlot(slot).AllowedMainStats.OrderBy(x => x));
}
