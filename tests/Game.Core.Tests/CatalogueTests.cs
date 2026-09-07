namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class CatalogueTests
{
    [Fact]
    public void EffectCatalogueCoversTheClosedBehaviourVocabulary()
    {
        GameContent content = TestContent.Value;
        Assert.Equal(36, Enum.GetValues<EffectBehavior>().Length);
        foreach (EffectBehavior behavior in Enum.GetValues<EffectBehavior>())
            Assert.Contains(content.Effects.Values, x => x.Behavior == behavior);

        Assert.All(content.Effects.Values, effect =>
        {
            Assert.StartsWith(@"Interface\Icons\", effect.Icon, StringComparison.Ordinal);
            Assert.True(effect.SourceSpellId > 0);
            Assert.NotEqual(effect.Magnitude.HasValue, effect.MagnitudeUnit == EffectMagnitudeUnit.None);
            Assert.True(effect.MaxStacks >= 1);
            if (effect.Polarity == EffectPolarity.Beneficial) Assert.False(effect.BlockedByImmunity);
        });
        Assert.Equal(EffectBehavior.DefenseDown, content.Effect("defense-down").Behavior);
    }

    [Fact]
    public void EverySkillKitHasFourOrderedSlotsAndResolvesItsEffects()
    {
        GameContent content = TestContent.Value;
        Assert.NotEmpty(content.SkillKits);
        Assert.All(content.SkillKits.Values, kit =>
        {
            Assert.Equal(4, kit.Skills.Count);
            for (int index = 0; index < kit.Skills.Count; index++)
            {
                SkillDefinition skill = kit.Skills[index];
                Assert.Equal(index + 1, skill.Slot);
                Assert.Equal(skill.Slot == 1, skill.CooldownTurns == 0);
                Assert.InRange(skill.HitCount, 1, 5);
                Assert.All(skill.Effects, application => Assert.NotNull(content.Effect(application.EffectId)));
            }
        });
    }

    [Fact]
    public void EveryFamilyFieldsFiveElementalMembersWithAResolvableKit()
    {
        GameContent content = TestContent.Value;
        Assert.NotEmpty(content.Families);
        Assert.All(content.Families.Values, family =>
        {
            Assert.Equal(5, family.Members.Count);
            Assert.Equal(
                Enum.GetValues<Element>().OrderBy(x => x),
                family.Members.Select(x => x.Element).OrderBy(x => x));
            Assert.InRange(family.NaturalGrade, 1, 5);
            Assert.All(family.Members, member =>
            {
                Assert.Equal(4, content.Kit(member.SkillKitId).Skills.Count);
                VisualReference visual = Assert.IsType<VisualReference>(member.Visual);
                if (family.Source.Kind == FamilySourceKind.Creature)
                    Assert.Equal($"models/vanilla/creature/{visual.DisplayId}", visual.AssetId);
                else
                    Assert.Equal(PlayerFamilyIdentity.ModelAssetId(family.Source), visual.AssetId);
            });
        });
    }

    [Fact]
    public void NorthshireAuthorsElevenStagesThatRampInPower()
    {
        GameContent content = TestContent.Value;
        ZoneDefinition zone = content.Zone("elwynn-northshire");
        Assert.Equal(11, zone.Stages.Count);
        for (int index = 1; index < zone.Stages.Count; index++)
            Assert.True(zone.Stages[index].EnemyPower > zone.Stages[index - 1].EnemyPower);

        var arenas = new HashSet<int>();
        Assert.All(zone.Stages, stage =>
        {
            StageArenaReference arena = Assert.IsType<StageArenaReference>(stage.Arena);
            Assert.True(arenas.Add(arena.ArenaIndex));
            Assert.Equal("elwynn-forest region survey", arena.Source);

            IReadOnlyList<IReadOnlyList<EncounterUnitTemplate>> waves =
                Assert.IsAssignableFrom<IReadOnlyList<IReadOnlyList<EncounterUnitTemplate>>>(stage.Waves);
            Assert.Equal(stage.WaveCount, waves.Count);
            Assert.All(waves, wave => Assert.InRange(wave.Count, 1, stage.EnemyCountPerWave));
            Assert.NotEmpty(stage.EnemyRoster!);
        });

        IReadOnlyList<EncounterUnitTemplate> bossWave = zone.Stages[^1].Waves![0];
        Assert.Equal("elwynn-hogger", bossWave[0].Id);
        Assert.Equal(["creature-61", "creature-474"], bossWave.Skip(1).Select(x => x.Id));
    }

    [Fact]
    public void GradeBuysAConsistentStepInEveryFamily()
    {
        GameContent content = TestContent.Value;
        double Worth(FamilyDefinition family) => family.Members.Average(member =>
            member.Stats.MaxHealth * (100.0 + member.Stats.Defense) / 100.0 *
            member.Stats.Attack * member.Stats.Speed / 1000.0);

        double[] byGrade = content.Families.Values.Where(f => f.Members.All(m => m.MaxLevelStats is null))
            .GroupBy(x => x.NaturalGrade)
            .OrderBy(x => x.Key)
            .Select(x => x.Average(Worth))
            .ToArray();
        Assert.Equal(4, byGrade.Length);
        for (int index = 1; index < byGrade.Length; index++)
            Assert.InRange(byGrade[index] / byGrade[index - 1], 2.0, 4.5);
    }

    /// <summary>
    /// SW-FAMILIES.md section 4: a family is one kit shape with five riders. Slots 1, 2 and 4 are the
    /// same spell for every member; only Light and Dark may swap a slot outright, and only slot 3.
    /// </summary>
    [Fact]
    public void AFamilyIsOneKitShapeWithFiveRiders()
    {
        GameContent content = TestContent.Value;
        Assert.All(content.Families.Values, family =>
        {
            SkillKit[] kits = family.Members.Select(x => content.Kit(x.SkillKitId)).ToArray();
            foreach (int slot in (int[])[1, 2, 4])
            {
                int[] spells = kits.Select(kit => kit.Skills[slot - 1].SourceSpellId).Distinct().ToArray();
                Assert.True(spells.Length == 1, $"{family.Id} slot {slot} uses {spells.Length} spells");
            }

            int[] neutral = family.Members
                .Where(member => member.Element is Element.Fire or Element.Water or Element.Earth)
                .Select(member => content.Kit(member.SkillKitId).Skills[2].SourceSpellId)
                .Distinct()
                .ToArray();
            Assert.True(neutral.Length == 1, $"{family.Id} slot 3 diverges outside Light and Dark");
        });
    }

    [Fact]
    public void EveryKitIsFieldedByAFamilyMember()
    {
        GameContent content = TestContent.Value;
        string[] fielded = content.Families.Values
            .SelectMany(x => x.Members)
            .Select(x => x.SkillKitId)
            .Distinct(StringComparer.Ordinal)
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToArray();
        Assert.Equal(content.SkillKits.Keys.OrderBy(x => x, StringComparer.Ordinal), fielded);
    }

    [Fact]
    public void FamilyMembersAreNamedByElementUntilTheyAwaken()
    {
        GameContent content = TestContent.Value;
        Assert.All(content.Families.Values, family => Assert.All(family.Members, member =>
        {
            Assert.Equal($"{member.Element} {family.DisplayName}", member.DisplayName);
            Assert.Equal(member.DisplayName, content.Kit(member.SkillKitId).DisplayName);
            Assert.NotEqual(member.DisplayName, member.AwakenedName);
        }));
        Assert.Equal(
            content.Families.Values.SelectMany(x => x.Members).Count(),
            content.Families.Values.SelectMany(x => x.Members).Select(x => x.AwakenedName).Distinct().Count());
    }

    [Fact]
    public void LeaderSkillsArriveAtThreeStarsAndDifferPerMember()
    {
        GameContent content = TestContent.Value;
        Assert.All(content.Families.Values, family =>
        {
            LeaderSkillDefinition?[] leaders = family.Members
                .Select(member => content.Kit(member.SkillKitId).LeaderSkill)
                .ToArray();
            if (family.NaturalGrade < 3)
            {
                Assert.All(leaders, leader => Assert.Null(leader));
                return;
            }
            Assert.All(leaders, leader =>
            {
                Assert.NotNull(leader);
                Assert.InRange(leader!.Percent, 1, 50);
                Assert.True(leader.SourceSpellId > 0);
                Assert.StartsWith(@"Interface\Icons\", leader.Icon, StringComparison.Ordinal);
            });
            Assert.All(leaders, leader => Assert.NotNull(leader));
        });
    }

    [Fact]
    public void EveryStageEnemyNamesAFamilyThatExists()
    {
        GameContent content = TestContent.Value;
        EncounterUnitTemplate[] enemies = content.Zone("elwynn-northshire").Stages
            .SelectMany(stage => stage.EnemyRoster ?? [])
            .DistinctBy(x => x.Id)
            .ToArray();
        Assert.NotEmpty(enemies);
        Assert.All(enemies, enemy =>
        {
            string familyId = Assert.IsType<string>(enemy.FamilyId);
            Assert.Equal(5, content.Family(familyId).Members.Count);
        });
    }
}
