using ScrollsAndSlots.PackBuilder.Vanilla;
using ScrollsAndSlots.WowFormats;

namespace ScrollsAndSlots.PackBuilder.Tests;

public sealed class CharacterModelBindingTests
{
    [Fact]
    public void SelectVisibleGeosetsKeepsAuthoredSubmeshesAndNamesTheRest()
    {
        var model = new M2Model
        {
            Submeshes =
            [
                new M2Submesh { Id = 0, IndexStart = 0, IndexCount = 3 },
                new M2Submesh { Id = 501, IndexStart = 3, IndexCount = 3 },
                new M2Submesh { Id = 1301, IndexStart = 6, IndexCount = 0 },
            ],
        };

        int[] selected = CharacterModelBinding.SelectVisibleGeosets(
            model, new HashSet<int> { 1301, 501, 0, 901 }, out int[] absent);

        Assert.Equal([0, 501], selected);
        Assert.Equal([901, 1301], absent);
    }

    [Fact]
    public void TryFindBodyTextureSlotRequiresExactlyOneType1Slot()
    {
        var single = new M2Model
        {
            Textures = [new M2TextureRef { Type = 0 }, new M2TextureRef { Type = 1 }],
        };
        Assert.True(CharacterModelBinding.TryFindBodyTextureSlot(single, out int slot, out int count));
        Assert.Equal(1, slot);
        Assert.Equal(1, count);

        var none = new M2Model { Textures = [new M2TextureRef { Type = 6 }] };
        Assert.False(CharacterModelBinding.TryFindBodyTextureSlot(none, out _, out int missing));
        Assert.Equal(0, missing);
    }

    [Fact]
    public void ModelFoldersReadsRaceAndGenderFromACharacterModelPath()
    {
        Assert.Equal(("Human", "Female"), CharacterModelBinding.ModelFolders(@"Character\Human\Female\HumanFemale.m2"));
        Assert.Equal((string.Empty, string.Empty), CharacterModelBinding.ModelFolders(@"Creature\Wolf\Wolf.m2"));
    }
}
