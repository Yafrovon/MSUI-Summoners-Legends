using ScrollsAndSlots.PackBuilder.Vanilla;

namespace ScrollsAndSlots.PackBuilder.Tests;

public sealed class VanillaRegionIdTests
{
    [Theory]
    [InlineData(@"World\wmo\Azeroth\Buildings\NSAbbey\NSAbbey.wmo", "world/wmo/azeroth/buildings/nsabbey/nsabbey")]
    [InlineData(@"World\Azeroth\Elwynn\PassiveDoodads\Trees\Elwynn Tree 01.m2", "world/azeroth/elwynn/passivedoodads/trees/elwynn-tree-01")]
    [InlineData(@"Tileset\Elwynn\ElwynnGrass01.blp", "tileset/elwynn/elwynngrass01")]
    [InlineData(@"World\wmo\Azeroth\Collidable Doodads\Elwynn\AbbeyGate\AbbeyGate01.wmo", "world/wmo/azeroth/collidable-doodads/elwynn/abbeygate/abbeygate01")]
    public void SanitizedIdsAreLowercaseSlashSeparatedAndExtensionFree(string mpqPath, string expected)
    {
        Assert.Equal(expected, VanillaRegionPackCompiler.SanitizeId(mpqPath));
    }

    [Fact]
    public void SanitizedIdsSatisfyTheRecipeValidator()
    {
        string id = $"{VanillaRegionPackCompiler.WmoModelIdPrefix}/{VanillaRegionPackCompiler.SanitizeId(@"World\wmo\Azeroth\Buildings\Human_Farm\Farm.wmo")}";
        Assert.Matches("^[a-z0-9][a-z0-9._-]*(/[a-z0-9][a-z0-9._-]*)*$", id);
    }
}
