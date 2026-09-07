using System.Text;
using Xunit;

namespace ScrollsAndSlots.WowFormats.Tests;

/// <summary>
/// Parses a synthetic ADT assembled from the documented chunk layout. No
/// client bytes are involved; the fixture is built in memory by the test.
/// </summary>
public sealed class AdtReaderTests
{
    [Fact]
    public void ParsesTexturesDoodadsWmosAndChunkGeometry()
    {
        byte[] adt = SyntheticAdt.Build();
        AdtTile? tile = AdtReader.Parse(adt, col: 32, row: 48);

        Assert.NotNull(tile);
        Assert.Equal(32, tile!.Col);
        Assert.Equal(48, tile.Row);
        Assert.Equal(new[] { @"Tileset\Elwynn\ElwynnGrass01.blp", @"Tileset\Elwynn\ElwynnDirt.blp" }, tile.Textures);

        DoodadPlacement doodad = Assert.Single(tile.Doodads);
        Assert.Equal(@"World\Azeroth\Elwynn\PassiveDoodads\Trees\ElwynnTree01.m2", doodad.ModelPath);
        Assert.Equal(17000f, doodad.PosX);
        Assert.Equal(80f, doodad.PosY);
        Assert.Equal(26000f, doodad.PosZ);
        Assert.Equal(1.5f, doodad.Scale, 3);
        Assert.Equal(7u, doodad.UniqueId);

        WmoPlacement wmo = Assert.Single(tile.Wmos);
        Assert.Equal(@"World\wmo\Azeroth\Buildings\NSAbbey\NSAbbey.wmo", wmo.ModelPath);
        Assert.Equal(2, wmo.DoodadSet);
        Assert.Equal(16990f, wmo.BbMinX);

        McnkChunk chunk = Assert.Single(tile.Chunks.Where(c => c is not null));
        Assert.Equal(3, chunk.IndexX);
        Assert.Equal(5, chunk.IndexY);
        Assert.Equal(83.5f, chunk.BaseZ);
        Assert.NotNull(chunk.Heights);
        Assert.Equal(AdtReader.VertexCountPerChunk, chunk.Heights!.Length);
        Assert.Equal(1.25f, chunk.OuterHeight(2, 0));
        Assert.Equal(83.5f + 1.25f, chunk.WorldHeightAt(2, 0));
        Assert.Equal(2, chunk.Layers.Length);
        Assert.Equal(1, chunk.Layers[1].TextureIndex);
        Assert.NotNull(chunk.Layers[1].AlphaMap);
        Assert.Equal(200, chunk.Layers[1].AlphaMap![10 * 64 + 20]);
        Assert.True(chunk.IsHole(0, 0));
        Assert.False(chunk.IsHole(7, 7));
        Assert.Equal((0f, 0f, 1f), chunk.NormalAt(0));
    }

    [Fact]
    public void RejectsBuffersWithoutChunks()
    {
        Assert.Null(AdtReader.Parse(new byte[4]));
    }

    [Fact]
    public void TilePathFollowsColumnThenRow()
    {
        Assert.Equal(@"World\Maps\Azeroth\Azeroth_32_48.adt", AdtReader.TilePath("Azeroth", 32, 48));
    }
}

internal static class SyntheticAdt
{
    public static byte[] Build()
    {
        var file = new MemoryStream();
        WriteChunk(file, "MVER", BitConverter.GetBytes(18u));

        string[] textures = [@"Tileset\Elwynn\ElwynnGrass01.blp", @"Tileset\Elwynn\ElwynnDirt.blp"];
        WriteChunk(file, "MTEX", NullSeparated(textures));

        byte[] mmdx = NullSeparated([@"World\Azeroth\Elwynn\PassiveDoodads\Trees\ElwynnTree01.m2"]);
        WriteChunk(file, "MMDX", mmdx);
        WriteChunk(file, "MMID", BitConverter.GetBytes(0u));

        byte[] mwmo = NullSeparated([@"World\wmo\Azeroth\Buildings\NSAbbey\NSAbbey.wmo"]);
        WriteChunk(file, "MWMO", mwmo);
        WriteChunk(file, "MWID", BitConverter.GetBytes(0u));

        var mddf = new MemoryStream();
        var w = new BinaryWriter(mddf);
        w.Write(0u); w.Write(7u);
        w.Write(17000f); w.Write(80f); w.Write(26000f);
        w.Write(0f); w.Write(90f); w.Write(0f);
        w.Write((ushort)(1024 * 1.5)); w.Write((ushort)0);
        WriteChunk(file, "MDDF", mddf.ToArray());

        var modf = new MemoryStream();
        w = new BinaryWriter(modf);
        w.Write(0u); w.Write(9u);
        w.Write(17010f); w.Write(84f); w.Write(26010f);
        w.Write(0f); w.Write(180f); w.Write(0f);
        w.Write(16990f); w.Write(80f); w.Write(25990f);
        w.Write(17030f); w.Write(100f); w.Write(26030f);
        w.Write((ushort)0); w.Write((ushort)2); w.Write((ushort)0); w.Write((ushort)0);
        WriteChunk(file, "MODF", modf.ToArray());

        WriteChunk(file, "MCNK", BuildMcnk());
        return file.ToArray();
    }

    private static byte[] BuildMcnk()
    {
        // 128-byte header, then MCVT, MCNR, MCLY, MCAL sub-chunks. Offsets in
        // the header are relative to the MCNK's own IFF magic (header - 8).
        var header = new byte[128];
        BitConverter.GetBytes(0u).CopyTo(header, 0x00);
        BitConverter.GetBytes(3u).CopyTo(header, 0x04);
        BitConverter.GetBytes(5u).CopyTo(header, 0x08);
        BitConverter.GetBytes(2u).CopyTo(header, 0x0C);
        BitConverter.GetBytes(12u).CopyTo(header, 0x34);
        BitConverter.GetBytes((ushort)0x0001).CopyTo(header, 0x3C);
        BitConverter.GetBytes(-132f).CopyTo(header, 0x68);
        BitConverter.GetBytes(-8949f).CopyTo(header, 0x6C);
        BitConverter.GetBytes(83.5f).CopyTo(header, 0x70);

        var heights = new float[AdtReader.VertexCountPerChunk];
        heights[2] = 1.25f;
        var mcvt = new MemoryStream();
        foreach (float h in heights) mcvt.Write(BitConverter.GetBytes(h));

        var normals = new byte[AdtReader.VertexCountPerChunk * 3];
        for (int i = 0; i < AdtReader.VertexCountPerChunk; i++) normals[i * 3 + 1] = 127;

        var mcly = new MemoryStream();
        var w = new BinaryWriter(mcly);
        w.Write(0u); w.Write(0u); w.Write(0u); w.Write(-1);
        w.Write(1u); w.Write(0x100u); w.Write(0u); w.Write(-1);

        var alpha = new byte[64 * 64];
        alpha[10 * 64 + 20] = 200;

        byte[] mcvtChunk = Chunk("MCVT", mcvt.ToArray());
        byte[] mcnrChunk = Chunk("MCNR", normals);
        byte[] mclyChunk = Chunk("MCLY", mcly.ToArray());
        byte[] mcalChunk = Chunk("MCAL", alpha);

        int ofsHeight = 8 + 128;
        int ofsNormal = ofsHeight + mcvtChunk.Length;
        int ofsLayer = ofsNormal + mcnrChunk.Length;
        int ofsAlpha = ofsLayer + mclyChunk.Length;
        BitConverter.GetBytes((uint)ofsHeight).CopyTo(header, 0x14);
        BitConverter.GetBytes((uint)ofsNormal).CopyTo(header, 0x18);
        BitConverter.GetBytes((uint)ofsLayer).CopyTo(header, 0x1C);
        BitConverter.GetBytes((uint)ofsAlpha).CopyTo(header, 0x24);
        BitConverter.GetBytes((uint)alpha.Length + 8).CopyTo(header, 0x28);

        var body = new MemoryStream();
        body.Write(header);
        body.Write(mcvtChunk);
        body.Write(mcnrChunk);
        body.Write(mclyChunk);
        body.Write(mcalChunk);
        return body.ToArray();
    }

    private static byte[] NullSeparated(IEnumerable<string> values)
    {
        var stream = new MemoryStream();
        foreach (string value in values)
        {
            stream.Write(Encoding.ASCII.GetBytes(value));
            stream.WriteByte(0);
        }
        return stream.ToArray();
    }

    private static byte[] Chunk(string magic, byte[] payload)
    {
        var stream = new MemoryStream();
        WriteChunk(stream, magic, payload);
        return stream.ToArray();
    }

    private static void WriteChunk(Stream stream, string magic, byte[] payload)
    {
        byte[] id = Encoding.ASCII.GetBytes(magic);
        Array.Reverse(id);
        stream.Write(id);
        stream.Write(BitConverter.GetBytes((uint)payload.Length));
        stream.Write(payload);
    }
}
