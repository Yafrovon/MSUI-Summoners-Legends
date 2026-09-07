using Xunit;
namespace ScrollsAndSlots.Game.Core.Tests;
public class CharacterGeosetNamesTests
{
    [Theory]
    [InlineData("scene_Geoset_0_c0_v0_s0",0)]
    [InlineData("Geoset_1302_c13",1302)]
    [InlineData("Geoset_501",501)]
    public void ReadsActualSurfaceIdentity(string name,int expected)
    { Assert.True(CharacterGeosetNames.TryParse(name,out int id)); Assert.Equal(expected,id); }
    [Theory]
    [InlineData("Armature_HairGeoset_6")]
    [InlineData("Mesh2")]
    [InlineData("Geoset_bad")]
    public void RejectsSkeletonHairHintsAndAnonymousNodes(string name)
    { Assert.False(CharacterGeosetNames.TryParse(name,out _)); }
}
