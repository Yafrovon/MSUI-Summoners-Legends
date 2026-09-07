using System.Buffers.Binary;
using Xunit;

namespace ScrollsAndSlots.WowFormats.Tests;

public sealed class ParticleOnlyModelTests
{
    [Fact]
    public void VisualReaderAcceptsParticlesWithoutGeometryButMeshReaderRemainsStrict()
    {
        byte[] data = new byte[0x144 + 504];
        "MD20"u8.CopyTo(data);
        void UInt(int offset, uint value) => BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(offset), value);
        UInt(4, 256); UInt(0x13c, 1); UInt(0x140, 0x144);
        UInt(0x144 + 348, BitConverter.SingleToUInt32Bits(1.25f));
        Assert.Null(M2Reader.Parse(data));
        M2Model? visual = M2Reader.ParseVisual(data);
        Assert.NotNull(visual); Assert.Single(visual.ParticleEmitters); Assert.Empty(visual.Vertices);
        Assert.Equal(1.25f, visual.ParticleEmitters[0].Scale);
        Assert.Null(M2Reader.ParseVisual(data[..^1]));
        UInt(0x13c, uint.MaxValue); Assert.Null(M2Reader.ParseVisual(data));
    }
}
