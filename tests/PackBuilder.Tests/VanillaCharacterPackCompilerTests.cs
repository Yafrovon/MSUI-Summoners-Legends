using ScrollsAndSlots.PackBuilder.Vanilla;

namespace ScrollsAndSlots.PackBuilder.Tests;

public sealed class VanillaCharacterPackCompilerTests
{
    [Fact]
    public async Task BuildHumanMaleAsync_RejectsClientDataOutputOverlapBeforeMounting()
    {
        using var temporary = new TemporaryDirectory();
        string data = temporary.CreateDirectory("client/Data");
        string output = temporary.GetPath("client/Data/generated-pack");

        InvalidDataException exception = await Assert.ThrowsAsync<InvalidDataException>(() =>
            new VanillaCharacterPackCompiler().BuildHumanMaleAsync(data, output, replace: true));

        Assert.Contains("must not overlap", exception.Message, StringComparison.Ordinal);
        Assert.True(Directory.Exists(data));
        Assert.False(Directory.Exists(output));
    }
}
