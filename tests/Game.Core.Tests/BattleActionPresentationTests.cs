namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class BattleActionPresentationTests
{
    private static readonly GameContent Content = TestContent.Value;

    [Fact]
    public void FullCatalogueUsesExplicitAppropriateChoreography()
    {
        foreach (var recipe in Content.SpellPresentation.Variants)
        {
            var member = Content.Families[recipe.FamilyId].Members.Single(x => x.Id == recipe.MemberId);
            var skill = Content.Kit(member.SkillKitId).Skills.Single(x => x.Id == recipe.SkillId);
            recipe.Action.Validate();
            Assert.DoesNotContain("SpellCast", recipe.Action.Animations);
            if (skill.IsPassive || skill.Target.Scope is SkillTargetScope.Self or SkillTargetScope.SingleAlly or SkillTargetScope.AllAllies)
                Assert.DoesNotContain(recipe.Action.Style, new[] { "melee", "sweep", "shoot", "throw" });
            if (skill.SourceSpellId is 75 or 1978)
            { Assert.Equal("shoot", recipe.Action.Style); Assert.Equal(SkillDelivery.Ranged, skill.Delivery); }
            if (skill.SourceSpellId == 635)
            { Assert.Equal("cast", recipe.Action.Style); Assert.Contains("SpellCastOmni", recipe.Action.Animations); }
            if (skill.SourceSpellId == 78)
                Assert.Contains("Special1H", recipe.Action.Animations);
            Assert.NotEqual("zzDONOTREUSE", skill.DisplayName);
        }
    }

    [Fact]
    public void InvalidTimingsAndRecompositionAreRejectedAndChangesInvalidateCache()
    {
        var recipe = Content.SpellPresentation.Variants[0];
        foreach (double invalid in new[] { double.NaN, double.PositiveInfinity, -1, 0, 100 })
            Assert.Throws<InvalidDataException>(() => (recipe.Action with { RunSpeed = invalid }).Validate());
        Assert.Throws<InvalidDataException>(() => (recipe with { PhaseSources = new Dictionary<string, int> { ["oops"] = 133 } }).Validate());
        Assert.NotEqual(recipe.RecipeHash(), (recipe with { Action = recipe.Action with { Windup = .7 } }).RecipeHash());
        Assert.NotEqual(recipe.RecipeHash(), (recipe with { PhaseSources = new Dictionary<string, int> { ["travel"] = 133 } }).RecipeHash());
    }
}
