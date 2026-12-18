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
        Assert.Equal(50, content.Zones.Count);
        ZoneDefinition zone = Assert.Single(content.Zones.Values.Where(x => x.Enabled));
        Assert.Equal("elwynn-northshire", zone.Id);
        Assert.Equal(18, zone.Stages.Count);

        for (int index = 0; index < 17; index++)
        {
            StageDefinition stage = zone.Stages[index];
            Assert.Equal(index + 1, stage.Number);
            Assert.Equal(StageKind.Regular, stage.Kind);
            Assert.Equal(GearSlots.All[index], stage.TargetSlot);
            Assert.Equal(3, stage.WaveCount);
            Assert.Equal(3, stage.EnemyCountPerWave);
            Assert.Equal("elwynn-northshire-regular", stage.RegularLootPoolId);
            Assert.Null(stage.BossLootPoolId);
        }

        StageDefinition boss = zone.Stages[17];
        Assert.Equal(18, boss.Number);
        Assert.Equal(StageKind.Boss, boss.Kind);
        Assert.Null(boss.TargetSlot);
        Assert.Equal(1, boss.WaveCount);
        Assert.Equal(1, boss.EnemyCountPerWave);
        Assert.Equal("elwynn-hogger", boss.BossId);
        Assert.Equal("Hogger", boss.BossDisplayName);
        Assert.Equal("elwynn-northshire-boss", boss.BossLootPoolId);
        Assert.Null(boss.RegularLootPoolId);
        Assert.All(content.Zones.Values.Where(x => !x.Enabled), x => Assert.Equal(18, x.Stages.Count));
    }

    [Fact]
    public void RulesExposeExactElementsSlotsAndDifficulties()
    {
        Assert.Equal(5, Enum.GetValues<Element>().Length);
        Assert.Equal(17, GearSlots.All.Count);
        Assert.Equal(17, GearSlots.All.Distinct().Count());
        Assert.True(TestContent.Value.Difficulty(GameDifficulty.Normal).Enabled);
        Assert.True(TestContent.Value.Difficulty(GameDifficulty.Hard).Enabled);
        Assert.False(TestContent.Value.Difficulty(GameDifficulty.Hell).Enabled);
    }

    [Fact]
    public void MainStatTablesMatchTheHtmlDecision()
    {
        GearRuleSet rules = TestContent.Value.GearRules;
        AssertMain(rules, GearSlot.MainHand, StatKind.AttackPower);
        AssertMain(rules, GearSlot.OffHand, StatKind.AttackPower);
        AssertMain(rules, GearSlot.Hands, StatKind.AttackPower);
        AssertMain(rules, GearSlot.Chest, StatKind.HitPoints);
        AssertMain(rules, GearSlot.Legs, StatKind.HitPoints);
        AssertMain(rules, GearSlot.Shoulder, StatKind.Defense);
        AssertMain(rules, GearSlot.Feet, StatKind.Defense);
        AssertMain(rules, GearSlot.Head, StatKind.Hit);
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
        RegularLootPool regular = Assert.Single(content.RegularLootPools.Values);
        Assert.Equal(17, regular.CandidatesBySlot.Count);
        foreach (GearSlot slot in GearSlots.All)
        {
            IReadOnlyList<string> candidates = regular.CandidatesBySlot[slot];
            Assert.Equal(2, candidates.Count);
            Assert.Equal(2, candidates.Distinct().Count());
            Assert.All(candidates, id => Assert.Equal(slot, content.Items[id].Slot));
        }

        BossLootPool boss = Assert.Single(content.BossLootPools.Values);
        GearSlot[] eligible =
        [
            GearSlot.Head, GearSlot.Shoulder, GearSlot.Chest, GearSlot.Wrist,
            GearSlot.Hands, GearSlot.Waist, GearSlot.Legs, GearSlot.Feet,
            GearSlot.Back, GearSlot.Tabard, GearSlot.MainHand, GearSlot.OffHand,
        ];
        Assert.Equal(eligible.OrderBy(x => x), boss.CandidatesBySlot.Keys.OrderBy(x => x));
        Assert.All(boss.CandidatesBySlot, pair =>
        {
            Assert.Equal(2, pair.Value.Count);
            Assert.Equal(2, pair.Value.Distinct().Count());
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
        Assert.Equal(hub, first.Backdrop);
        EncounterUnitTemplate[] roster = Assert.IsAssignableFrom<IEnumerable<EncounterUnitTemplate>>(
            first.EnemyRoster).ToArray();
        Assert.Collection(
            roster.OrderBy(x => x.CreatureTemplateId),
            vermin =>
            {
                Assert.Equal(6, vermin.CreatureTemplateId);
                Assert.Equal("Kobold Vermin", vermin.DisplayName);
                Assert.Equal("VMaNGOS creature_template", vermin.Source);
                Assert.Null(vermin.Visual);
            },
            laborer =>
            {
                Assert.Equal(80, laborer.CreatureTemplateId);
                Assert.Equal("Kobold Laborer", laborer.DisplayName);
                Assert.Equal("VMaNGOS creature_template", laborer.Source);
                Assert.Null(laborer.Visual);
            });

        StageDefinition boss = zone.Stages[17];
        Assert.Equal(448, boss.BossCreatureTemplateId);
        Assert.Equal("VMaNGOS creature_template", boss.BossSource);
        Assert.Null(boss.BossVisual);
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
            Assert.Null(item.Visual);
            Assert.DoesNotMatch(@"\s(?:I|II)$", item.DisplayName);
        });
    }

    [Fact]
    public void ItemsNeverStoreAnElement()
    {
        Assert.DoesNotContain(typeof(ItemDefinition).GetProperties(), x => x.PropertyType == typeof(Element));
        Assert.DoesNotContain(typeof(ItemInstance).GetProperties(), x => x.PropertyType == typeof(Element));
        Assert.Equal(GearVisualType.Dark, GearVisualResolver.ForWearer(Element.Dark));
    }

    private static void AssertMain(GearRuleSet rules, GearSlot slot, params StatKind[] expected) =>
        Assert.Equal(expected.OrderBy(x => x), rules.ForSlot(slot).AllowedMainStats.OrderBy(x => x));
}
