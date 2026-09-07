using ScrollsAndSlots.PackBuilder.Vanilla;

namespace ScrollsAndSlots.PackBuilder.Tests;

public sealed class PlayerAppearanceTests
{
    [Theory]
    [InlineData("Night Elf", "Female", 4, 1, "night-elf-female", "NightElfFemale")]
    [InlineData("Undead", "Male", 5, 0, "undead-male", "ScourgeMale")]
    [InlineData("Tauren", "Male", 6, 0, "tauren-male", "TaurenMale")]
    public void PublicFamilyIdentityMapsToActualClientSpelling(string race, string sex, int raceId, int sexId, string slug, string model)
    {
        VanillaPlayerAppearance appearance = VanillaPlayerAppearance.Resolve(race, sex);
        Assert.Equal((uint)raceId, appearance.RaceId); Assert.Equal((uint)sexId, appearance.SexId);
        Assert.Equal(slug, appearance.Slug); Assert.EndsWith(model + ".m2", appearance.ModelPath);
        Assert.Throws<ArgumentException>(() => VanillaPlayerAppearance.Resolve("../Human", sex));
    }
    [Fact]
    public void TransparentArmorLayerKeepsItsEdgeAlphaAndDoesNotBakeABlackFringe()
    {
        byte[] empty = new byte[4], edge = [200, 100, 50, 128];
        CharacterAtlasCompositor.Blit(empty, 1, 1, edge, 1, 1, 0, 0, 1, 1);
        Assert.Equal(edge, empty);
        byte[] skin = [100, 80, 60, 255];
        CharacterAtlasCompositor.Blit(skin, 1, 1, edge, 1, 1, 0, 0, 1, 1);
        Assert.Equal(255, skin[3]); Assert.InRange(skin[0], 149, 151); Assert.InRange(skin[1], 89, 91);
    }
}
