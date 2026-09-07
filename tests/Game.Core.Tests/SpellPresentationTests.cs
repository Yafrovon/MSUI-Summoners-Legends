namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class SpellPresentationTests
{
    private static readonly GameContent Content = TestContent.Value;

    [Fact]
    public void EveryMemberSkillHasASeparatePresentationLinkedToItsSource()
    {
        Assert.Equal(560, Content.SpellPresentation.Variants.Count);
        foreach (FamilyDefinition family in Content.Families.Values)
        foreach (FamilyMember member in family.Members)
        foreach (SkillDefinition skill in Content.Kit(member.SkillKitId).Skills)
        {
            SpellPresentationVariant variant = Content.Presentation(member.Id, skill.Id);
            Assert.Equal(skill.SourceSpellId, variant.SourceSpellId);
            Assert.Equal(skill.Icon, variant.Icon.SourcePath);
            Assert.Equal(family.Source.PlayerSex, variant.PlayerSex);
        }
        var reused = Content.SpellPresentation.Variants.GroupBy(x => x.SourceSpellId).First(x => x.Count() > 1).ToArray();
        Assert.Equal(reused.Length, reused.Select(x => x.Id).Distinct().Count());
        Assert.Equal(reused.Length, reused.Select(x => x.RecipeHash()).Distinct().Count());
    }

    [Fact]
    public void WrongSpellOrSexAndDuplicateOrMissingBindingsAreRejected()
    {
        SpellPresentationFile file = Content.SpellPresentation;
        SpellPresentationVariant first = file.Variants[0];
        void Reject(SpellPresentationVariant variant) => Assert.Throws<InvalidDataException>(() =>
            (file with { Variants = [variant, .. file.Variants.Skip(1)] }).Validate(Content));
        Reject(first with { SourceSpellId = first.SourceSpellId + 1 });
        Reject(first with { PlayerSex = "Female" });
        Reject(first with { Icon = first.Icon with { SourcePath = @"Interface\Icons\Missing" } });
        Assert.Throws<InvalidDataException>(() => (file with { Variants = [.. file.Variants, first] }).Validate(Content));
        Assert.Throws<InvalidDataException>(() => (file with { Variants = file.Variants.Skip(1).ToArray() }).Validate(Content));
    }

    [Fact]
    public void EveryCharacterHasDistinctSkillIconsAndAliasesAreRejected()
    {
        SpellPresentationFile file = Content.SpellPresentation;
        foreach (var member in file.Variants.GroupBy(x => x.MemberId))
            Assert.Equal(member.Count(), member.Select(x => x.Icon.SourcePath).Distinct(StringComparer.OrdinalIgnoreCase).Count());
        SpellPresentationVariant first = file.Variants[0];
        SpellPresentationVariant second = file.Variants.First(x => x.MemberId == first.MemberId && x.Id != first.Id);
        foreach (string alias in new[] { first.Icon.SourcePath, first.Icon.SourcePath.ToUpperInvariant() + ".blp" })
        {
            var duplicate = second with { Icon = second.Icon with { SourcePath = alias.Replace("INTERFACE\\ICONS\\", "Interface\\Icons\\") } };
            var exception = Assert.Throws<InvalidDataException>(() => (file with
            {
                Variants = file.Variants.Select(x => x.Id == second.Id ? duplicate : x).ToArray(),
            }).Validate(Content));
            Assert.Contains("Duplicate skill icon", exception.Message);
        }
    }

    [Fact]
    public void IconAndEmitterChangesBothInvalidateRecipeHash()
    {
        SpellPresentationVariant first = Content.SpellPresentation.Variants[0];
        Assert.NotEqual(first.RecipeHash(), (first with { Icon = first.Icon with { Strength = 0.1 } }).RecipeHash());
        Assert.NotEqual(first.RecipeHash(), (first with { Emitters = [first.Emitters[0] with { Intensity = 2 }] }).RecipeHash());
        Assert.Equal(first.RecipeHash(), (first with { }).RecipeHash());
    }

    [Fact]
    public void InvalidRecipesAndOverlappingEmitterSelectorsAreRejected()
    {
        SpellPresentationVariant first = Content.SpellPresentation.Variants[0];
        Assert.Throws<InvalidDataException>(() => (first.Icon with { Strength = double.NaN }).Validate());
        Assert.Throws<InvalidDataException>(() => (first.Icon with { TargetColor = "red" }).Validate());
        Assert.Throws<InvalidDataException>(() => (first.Icon with { SourcePath = @"Interface\Icons\.." }).Validate());
        Assert.Throws<InvalidDataException>(() => (first.Icon with { PreserveAlpha = false }).Validate());
        Assert.Throws<InvalidDataException>(() => (first.Emitters[0] with { Intensity = double.PositiveInfinity }).Validate());
        Assert.Throws<InvalidDataException>(() => (first with { Emitters = [first.Emitters[0], first.Emitters[0] with { EmitterIndex = 1 }] }).Validate());
    }
}
