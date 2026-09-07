using System.Text;

namespace ScrollsAndSlots.WowFormats;

/// <summary>
/// Reads WoW 1.12.1 ADT terrain tiles: MTEX texture names, per-chunk MCLY
/// layers with decoded MCAL alpha maps, MCVT heights, MCNR normals, MCSH
/// shadow masks, MCLQ liquid, MDDF doodad placements and MODF WMO placements.
///
/// Lifted from MSUIClient's AdtTerrainReader with the archive access, splat
/// map, and viewer-specific helpers removed. Parsing is byte-for-byte the
/// proven client behaviour; consumers decide what to do with the data.
///
/// ADT files are IFF-style: char[4] magic (stored reversed) + uint32 size +
/// payload. One tile covers 533.33 yards as a 16x16 grid of 33.33-yard MCNK
/// chunks, each with up to four texture layers blended by alpha maps.
/// </summary>
public static class AdtReader
{
    private static readonly uint MagicMtex = ChunkId("MTEX");
    private static readonly uint MagicMmdx = ChunkId("MMDX");
    private static readonly uint MagicMmid = ChunkId("MMID");
    private static readonly uint MagicMwmo = ChunkId("MWMO");
    private static readonly uint MagicMwid = ChunkId("MWID");
    private static readonly uint MagicMddf = ChunkId("MDDF");
    private static readonly uint MagicModf = ChunkId("MODF");
    private static readonly uint MagicMcnk = ChunkId("MCNK");
    private static readonly uint MagicMcly = ChunkId("MCLY");
    private static readonly uint MagicMcal = ChunkId("MCAL");
    private static readonly uint MagicMcsh = ChunkId("MCSH");
    private static readonly uint MagicMcvt = ChunkId("MCVT");
    private static readonly uint MagicMcnr = ChunkId("MCNR");
    private static readonly uint MagicMclq = ChunkId("MCLQ");

    public const int ChunksPerSide = 16;
    public const float ChunkSize = 33.3333f;
    public const float TileSize = 533.3333f;
    public const float CellSize = ChunkSize / 8.0f;

    public const int AlphaSizeFull = 64;
    public const int AlphaSizeHalf = 32;

    public const int ShadowSize = 64;
    public const int ShadowPackedBytes = ShadowSize * ShadowSize / 8;
    public const int ShadowTexelBytes = ShadowSize * ShadowSize;

    private const uint MclyFlagCompressedAlpha = 0x200;
    private const uint MclyFlagBigAlpha = 0x100;
    private const int McnkHeaderSize = 128;

    /// <summary>9 outer rows of 9 + 8 inner rows of 8 = 145 interleaved vertices.</summary>
    public const int VertexCountPerChunk = 145;

    private const int MclqLayerSize = 4 + 4 + 9 * 9 * 8 + 8 * 8 + 4 + 2 * 38;

    /// <summary>The MPQ path of a tile: World\Maps\{map}\{map}_{col}_{row}.adt.</summary>
    public static string TilePath(string mapDirectory, int col, int row) =>
        $@"World\Maps\{mapDirectory}\{mapDirectory}_{col}_{row}.adt";

    /// <summary>Read and parse one tile from a mounted client, or null when it does not exist.</summary>
    public static AdtTile? Read(MpqMount mount, string mapDirectory, int col, int row)
    {
        ArgumentNullException.ThrowIfNull(mount);
        byte[]? bytes = mount.ReadFile(TilePath(mapDirectory, col, row));
        return bytes is null ? null : Parse(bytes, col, row);
    }

    /// <summary>Parse raw ADT bytes. Returns null for an unreadable buffer.</summary>
    public static AdtTile? Parse(byte[] data, int col = 0, int row = 0)
    {
        if (data is null || data.Length < 8) return null;

        var tile = new AdtTile { Col = col, Row = row };
        var chunks = ParseTopLevelChunks(data);

        if (chunks.TryGetValue(MagicMtex, out var mtex))
            tile.Textures = ParseNullSeparatedStrings(data, mtex.offset, mtex.size);

        // MDDF.nameId indexes MMID; MMID holds byte offsets into MMDX. Same
        // two-step shape for MODF/MWID/MWMO. Treating nameId as a byte offset
        // directly silently mis-resolves dense zones.
        uint[]? mmidOffsets = null;
        if (chunks.TryGetValue(MagicMmid, out var mmid))
            mmidOffsets = ParseUint32Array(data, mmid.offset, mmid.size);

        Dictionary<uint, string>? mmdxByOffset = null;
        if (chunks.TryGetValue(MagicMmdx, out var mmdx))
            mmdxByOffset = BuildOffsetStringMap(data, mmdx.offset, mmdx.size);

        uint[]? mwidOffsets = null;
        if (chunks.TryGetValue(MagicMwid, out var mwid))
            mwidOffsets = ParseUint32Array(data, mwid.offset, mwid.size);

        Dictionary<uint, string>? mwmoByOffset = null;
        if (chunks.TryGetValue(MagicMwmo, out var mwmo))
            mwmoByOffset = BuildOffsetStringMap(data, mwmo.offset, mwmo.size);

        if (chunks.TryGetValue(MagicMddf, out var mddf) && mmdxByOffset is not null)
            tile.Doodads = ParseMddf(data, mddf.offset, mddf.size, mmidOffsets, mmdxByOffset);

        if (chunks.TryGetValue(MagicModf, out var modf) && mwmoByOffset is not null)
            tile.Wmos = ParseModf(data, modf.offset, modf.size, mwidOffsets, mwmoByOffset);

        tile.Chunks = ParseAllMcnk(data);
        return tile;
    }

    private static uint ChunkId(string fourcc)
    {
        byte[] bytes = Encoding.ASCII.GetBytes(fourcc);
        Array.Reverse(bytes);
        return BitConverter.ToUInt32(bytes, 0);
    }

    private static Dictionary<uint, (int offset, int size)> ParseTopLevelChunks(byte[] data)
    {
        var result = new Dictionary<uint, (int offset, int size)>();
        int pos = 0;
        while (pos + 8 <= data.Length)
        {
            uint magic = BitConverter.ToUInt32(data, pos);
            uint size = BitConverter.ToUInt32(data, pos + 4);
            int dataStart = pos + 8;
            if (dataStart + (long)size > data.Length) break;

            if (magic != MagicMcnk && !result.ContainsKey(magic))
                result[magic] = (dataStart, (int)size);

            pos = dataStart + (int)size;
        }
        return result;
    }

    private static List<string> ParseNullSeparatedStrings(byte[] data, int offset, int size)
    {
        var result = new List<string>();
        int end = Math.Min(offset + size, data.Length);
        int strStart = offset;
        for (int i = offset; i < end; i++)
        {
            if (data[i] != 0) continue;
            if (i > strStart) result.Add(Encoding.ASCII.GetString(data, strStart, i - strStart));
            strStart = i + 1;
        }
        return result;
    }

    private static Dictionary<uint, string> BuildOffsetStringMap(byte[] data, int chunkDataOffset, int chunkDataSize)
    {
        var map = new Dictionary<uint, string>();
        int end = Math.Min(chunkDataOffset + chunkDataSize, data.Length);
        int strStart = chunkDataOffset;
        for (int i = chunkDataOffset; i < end; i++)
        {
            if (data[i] != 0) continue;
            if (i > strStart)
            {
                uint offsetInChunk = (uint)(strStart - chunkDataOffset);
                map[offsetInChunk] = Encoding.ASCII.GetString(data, strStart, i - strStart);
            }
            strStart = i + 1;
        }
        return map;
    }

    private static uint[] ParseUint32Array(byte[] data, int offset, int size)
    {
        int count = size / 4;
        int end = Math.Min(offset + count * 4, data.Length);
        int actual = Math.Max(0, (end - offset) / 4);
        var arr = new uint[actual];
        for (int i = 0; i < actual; i++) arr[i] = BitConverter.ToUInt32(data, offset + i * 4);
        return arr;
    }

    private static List<DoodadPlacement> ParseMddf(
        byte[] data, int offset, int size, uint[]? mmidOffsets, Dictionary<uint, string> mmdxByOffset)
    {
        var result = new List<DoodadPlacement>();
        const int entrySize = 36;
        int count = size / entrySize;
        for (int i = 0; i < count; i++)
        {
            int pos = offset + i * entrySize;
            if (pos + entrySize > data.Length) break;

            uint nameId = BitConverter.ToUInt32(data, pos);
            uint uniqueId = BitConverter.ToUInt32(data, pos + 4);
            uint mmdxOffset = mmidOffsets is not null && nameId < mmidOffsets.Length
                ? mmidOffsets[nameId]
                : nameId;

            result.Add(new DoodadPlacement
            {
                ModelPath = mmdxByOffset.TryGetValue(mmdxOffset, out var name) ? name : $"Unknown_{nameId}",
                UniqueId = uniqueId,
                PosX = BitConverter.ToSingle(data, pos + 8),
                PosY = BitConverter.ToSingle(data, pos + 12),
                PosZ = BitConverter.ToSingle(data, pos + 16),
                RotX = BitConverter.ToSingle(data, pos + 20),
                RotY = BitConverter.ToSingle(data, pos + 24),
                RotZ = BitConverter.ToSingle(data, pos + 28),
                Scale = BitConverter.ToUInt16(data, pos + 32) / 1024.0f,
                Flags = BitConverter.ToUInt16(data, pos + 34),
            });
        }
        return result;
    }

    private static List<WmoPlacement> ParseModf(
        byte[] data, int offset, int size, uint[]? mwidOffsets, Dictionary<uint, string> mwmoByOffset)
    {
        var result = new List<WmoPlacement>();
        const int entrySize = 64;
        int count = size / entrySize;
        for (int i = 0; i < count; i++)
        {
            int pos = offset + i * entrySize;
            if (pos + entrySize > data.Length) break;

            uint nameId = BitConverter.ToUInt32(data, pos);
            uint uniqueId = BitConverter.ToUInt32(data, pos + 4);
            uint mwmoOffset = mwidOffsets is not null && nameId < mwidOffsets.Length
                ? mwidOffsets[nameId]
                : nameId;

            result.Add(new WmoPlacement
            {
                ModelPath = mwmoByOffset.TryGetValue(mwmoOffset, out var name) ? name : $"Unknown_{nameId}",
                UniqueId = uniqueId,
                PosX = BitConverter.ToSingle(data, pos + 8),
                PosY = BitConverter.ToSingle(data, pos + 12),
                PosZ = BitConverter.ToSingle(data, pos + 16),
                RotX = BitConverter.ToSingle(data, pos + 20),
                RotY = BitConverter.ToSingle(data, pos + 24),
                RotZ = BitConverter.ToSingle(data, pos + 28),
                BbMinX = BitConverter.ToSingle(data, pos + 32),
                BbMinY = BitConverter.ToSingle(data, pos + 36),
                BbMinZ = BitConverter.ToSingle(data, pos + 40),
                BbMaxX = BitConverter.ToSingle(data, pos + 44),
                BbMaxY = BitConverter.ToSingle(data, pos + 48),
                BbMaxZ = BitConverter.ToSingle(data, pos + 52),
                Flags = BitConverter.ToUInt16(data, pos + 56),
                DoodadSet = BitConverter.ToUInt16(data, pos + 58),
                NameSetId = BitConverter.ToUInt16(data, pos + 60),
            });
        }
        return result;
    }

    private static McnkChunk[] ParseAllMcnk(byte[] data)
    {
        var chunks = new McnkChunk[ChunksPerSide * ChunksPerSide];
        int pos = 0;
        int chunkIdx = 0;
        while (pos + 8 <= data.Length && chunkIdx < 256)
        {
            uint magic = BitConverter.ToUInt32(data, pos);
            uint size = BitConverter.ToUInt32(data, pos + 4);
            int dataStart = pos + 8;
            if (dataStart + (long)size > data.Length) break;

            if (magic == MagicMcnk)
            {
                chunks[chunkIdx] = ParseMcnk(data, dataStart, (int)size);
                chunkIdx++;
            }
            pos = dataStart + (int)size;
        }
        return chunks;
    }

    /// <summary>
    /// MCNK header offsets are relative to the chunk's IFF magic (data start - 8),
    /// not to the payload.
    /// </summary>
    private static McnkChunk ParseMcnk(byte[] data, int mcnkDataStart, int mcnkSize)
    {
        var chunk = new McnkChunk();
        int mcnkEnd = mcnkDataStart + mcnkSize;
        int mcnkBase = mcnkDataStart - 8;

        if (mcnkDataStart + McnkHeaderSize > data.Length) return chunk;

        chunk.Flags = BitConverter.ToUInt32(data, mcnkDataStart + 0x00);
        chunk.IndexX = (int)BitConverter.ToUInt32(data, mcnkDataStart + 0x04);
        chunk.IndexY = (int)BitConverter.ToUInt32(data, mcnkDataStart + 0x08);
        chunk.AreaId = BitConverter.ToUInt32(data, mcnkDataStart + 0x34);
        chunk.Holes = BitConverter.ToUInt16(data, mcnkDataStart + 0x3C);

        chunk.GroundEffectLayerMap = new byte[16];
        Buffer.BlockCopy(data, mcnkDataStart + 0x40, chunk.GroundEffectLayerMap, 0, 16);
        chunk.NoEffectDoodad = BitConverter.ToUInt64(data, mcnkDataStart + 0x50);

        int nLayers = (int)BitConverter.ToUInt32(data, mcnkDataStart + 0x0C);

        // Header stores the origin as (Y, X, Z); untangled here into WoW's
        // convention (X north, Y west, Z up). MCVT heights are relative to BaseZ.
        chunk.BaseY = BitConverter.ToSingle(data, mcnkDataStart + 0x68);
        chunk.BaseX = BitConverter.ToSingle(data, mcnkDataStart + 0x6C);
        chunk.BaseZ = BitConverter.ToSingle(data, mcnkDataStart + 0x70);

        uint ofsHeight = BitConverter.ToUInt32(data, mcnkDataStart + 0x14);
        uint ofsNormal = BitConverter.ToUInt32(data, mcnkDataStart + 0x18);
        uint ofsLayer = BitConverter.ToUInt32(data, mcnkDataStart + 0x1C);
        uint ofsAlpha = BitConverter.ToUInt32(data, mcnkDataStart + 0x24);
        uint sizeAlpha = BitConverter.ToUInt32(data, mcnkDataStart + 0x28);
        uint ofsShadow = BitConverter.ToUInt32(data, mcnkDataStart + 0x2C);
        uint sizeShadow = BitConverter.ToUInt32(data, mcnkDataStart + 0x30);
        uint ofsLiquid = BitConverter.ToUInt32(data, mcnkDataStart + 0x60);
        uint sizeLiquid = BitConverter.ToUInt32(data, mcnkDataStart + 0x64);

        if (ofsHeight > 0 && mcnkBase + ofsHeight + 8 <= data.Length)
        {
            int mcvtPos = mcnkBase + (int)ofsHeight;
            if (BitConverter.ToUInt32(data, mcvtPos) == MagicMcvt)
            {
                int mcvtData = mcvtPos + 8;
                if (mcvtData + VertexCountPerChunk * 4 <= data.Length)
                {
                    var heights = new float[VertexCountPerChunk];
                    for (int i = 0; i < VertexCountPerChunk; i++)
                        heights[i] = BitConverter.ToSingle(data, mcvtData + i * 4);
                    chunk.Heights = heights;
                }
            }
        }

        if (ofsNormal > 0 && mcnkBase + ofsNormal + 8 <= data.Length)
        {
            int mcnrPos = mcnkBase + (int)ofsNormal;
            if (BitConverter.ToUInt32(data, mcnrPos) == MagicMcnr)
            {
                int mcnrData = mcnrPos + 8;
                if (mcnrData + VertexCountPerChunk * 3 <= data.Length)
                {
                    var normals = new sbyte[VertexCountPerChunk * 3];
                    for (int i = 0; i < normals.Length; i++)
                        normals[i] = unchecked((sbyte)data[mcnrData + i]);
                    chunk.Normals = normals;
                }
            }
        }

        if (ofsLayer > 0 && mcnkBase + ofsLayer + 8 <= data.Length)
        {
            int mclyPos = mcnkBase + (int)ofsLayer;
            if (BitConverter.ToUInt32(data, mclyPos) == MagicMcly)
            {
                uint mclySize = BitConverter.ToUInt32(data, mclyPos + 4);
                chunk.Layers = ParseMcly(data, mclyPos + 8, (int)mclySize, nLayers);
            }
        }

        if (ofsAlpha > 0 && sizeAlpha > 0 && chunk.Layers.Length > 0 && mcnkBase + ofsAlpha + 8 <= data.Length)
        {
            int mcalPos = mcnkBase + (int)ofsAlpha;
            if (BitConverter.ToUInt32(data, mcalPos) == MagicMcal)
            {
                uint mcalSize = BitConverter.ToUInt32(data, mcalPos + 4);
                ParseMcal(data, mcalPos + 8, (int)mcalSize, chunk.Layers);
            }
            else
            {
                ParseMcal(data, mcalPos, (int)sizeAlpha, chunk.Layers);
            }
        }

        chunk.ShadowMap = TryParseMcsh(data, mcnkBase, mcnkEnd, ofsShadow, sizeShadow);

        if (sizeLiquid > 8 && ofsLiquid > 0 && mcnkBase + ofsLiquid + 8 <= data.Length)
        {
            int mclqPos = mcnkBase + (int)ofsLiquid;
            if (BitConverter.ToUInt32(data, mclqPos) == MagicMclq)
            {
                int layerCount = ((int)sizeLiquid - 8) / MclqLayerSize;
                if (layerCount > 0) chunk.Liquid = ParseMclqLayers(data, mclqPos + 8, layerCount);
            }
        }

        return chunk;
    }

    /// <summary>Expand a packed MCSH payload to R8 texels: 255 is authored shadow.</summary>
    public static byte[]? DecodeShadowMask(ReadOnlySpan<byte> packed)
    {
        if (packed.Length < ShadowPackedBytes) return null;
        var expanded = new byte[ShadowTexelBytes];
        for (int y = 0; y < ShadowSize; y++)
        for (int x = 0; x < ShadowSize; x++)
        {
            int byteIndex = y * (ShadowSize / 8) + x / 8;
            int bitIndex = x & 7;
            expanded[y * ShadowSize + x] = (packed[byteIndex] & (1 << bitIndex)) != 0 ? (byte)255 : (byte)0;
        }
        return expanded;
    }

    private static byte[]? TryParseMcsh(byte[] data, int mcnkBase, int mcnkEnd, uint ofsShadow, uint sizeShadow)
    {
        if (ofsShadow == 0 || sizeShadow < ShadowPackedBytes) return null;
        int boundedEnd = Math.Min(mcnkEnd, data.Length);
        long blockLong = (long)mcnkBase + ofsShadow;
        if (blockLong < mcnkBase || blockLong > boundedEnd) return null;
        int block = (int)blockLong;
        if ((long)block + sizeShadow > boundedEnd) return null;
        int payload = block;
        if ((long)block + 8 <= boundedEnd && BitConverter.ToUInt32(data, block) == MagicMcsh)
        {
            uint declaredPayload = BitConverter.ToUInt32(data, block + 4);
            if (declaredPayload < ShadowPackedBytes || (long)block + 8 + declaredPayload > boundedEnd) return null;
            payload += 8;
        }
        if ((long)payload + ShadowPackedBytes > boundedEnd) return null;
        return DecodeShadowMask(data.AsSpan(payload, ShadowPackedBytes));
    }

    private static MclyLayer[] ParseMcly(byte[] data, int offset, int size, int expectedCount)
    {
        const int entrySize = 16;
        int count = Math.Min(Math.Min(size / entrySize, expectedCount), 4);
        var layers = new MclyLayer[count];
        for (int i = 0; i < count; i++)
        {
            int pos = offset + i * entrySize;
            if (pos + entrySize > data.Length) break;
            layers[i] = new MclyLayer
            {
                TextureIndex = (int)BitConverter.ToUInt32(data, pos),
                Flags = BitConverter.ToUInt32(data, pos + 4),
                OffsetInMcal = BitConverter.ToUInt32(data, pos + 8),
                EffectId = BitConverter.ToInt32(data, pos + 12),
            };
        }
        for (int i = 0; i < layers.Length; i++) layers[i] ??= new MclyLayer();
        return layers;
    }

    private static List<MclqLayer> ParseMclqLayers(byte[] data, int payloadStart, int layerCount)
    {
        var result = new List<MclqLayer>(layerCount);
        int pos = payloadStart;
        for (int li = 0; li < layerCount; li++)
        {
            if (pos + MclqLayerSize > data.Length) break;

            float minH = BitConverter.ToSingle(data, pos + 0);
            float maxH = BitConverter.ToSingle(data, pos + 4);

            var heights = new float[81];
            int vbase = pos + 8;
            for (int i = 0; i < 81; i++) heights[i] = BitConverter.ToSingle(data, vbase + i * 8 + 4);

            int tbase = vbase + 81 * 8;
            var tileRender = new bool[64];
            var tileNibbles = new byte[64];
            var nibbleCounts = new int[16];
            for (int i = 0; i < 64; i++)
            {
                byte nibble = (byte)(data[tbase + i] & 0x0f);
                tileNibbles[i] = nibble;
                tileRender[i] = nibble != 0x0f;
                if (nibble != 0x0f) nibbleCounts[nibble]++;
            }

            byte soundNibble = 0;
            int bestCount = 0;
            for (byte nibble = 0; nibble < 15; nibble++)
            {
                if (nibbleCounts[nibble] > 0 && nibbleCounts[nibble] >= bestCount)
                {
                    soundNibble = nibble;
                    bestCount = nibbleCounts[nibble];
                }
            }
            byte shaderType = (soundNibble & 3) switch { 1 => (byte)1, 2 => (byte)6, 3 => (byte)3, _ => (byte)4 };

            result.Add(new MclqLayer
            {
                LiquidType = shaderType,
                SoundNibble = soundNibble,
                MinHeight = minH,
                MaxHeight = maxH,
                VertexHeights = heights,
                TileRender = tileRender,
                TileNibbles = tileNibbles,
            });
            pos += MclqLayerSize;
        }
        return result;
    }

    /// <summary>
    /// Attach decoded 64x64 alpha maps to layers 1..3. The bigAlpha flag is
    /// not trusted: the real size comes from the gap between layer offsets.
    /// 2048-byte maps are 4-bit packed pairs and carry garbage in their last
    /// row and column, which is replicated from the neighbour to avoid seams.
    /// </summary>
    private static void ParseMcal(byte[] data, int mcalStart, int mcalSize, MclyLayer[] layers)
    {
        for (int i = 1; i < layers.Length; i++)
        {
            var layer = layers[i];
            bool compressed = (layer.Flags & MclyFlagCompressedAlpha) != 0;
            int alphaOffset = mcalStart + (int)layer.OffsetInMcal;
            byte[]? rawAlpha = null;

            if (compressed)
            {
                rawAlpha = DecompressAlpha(data, alphaOffset, mcalStart + mcalSize, AlphaSizeFull * AlphaSizeFull);
            }
            else
            {
                int actualSize;
                if (i + 1 < layers.Length && (layers[i + 1].Flags & MclyFlagCompressedAlpha) == 0)
                    actualSize = (int)(layers[i + 1].OffsetInMcal - layer.OffsetInMcal);
                else
                    actualSize = mcalSize - (int)layer.OffsetInMcal;

                int readSize = actualSize >= AlphaSizeFull * AlphaSizeFull
                    ? AlphaSizeFull * AlphaSizeFull
                    : AlphaSizeHalf * AlphaSizeFull;

                if (alphaOffset >= 0 && alphaOffset + readSize <= data.Length)
                {
                    rawAlpha = new byte[readSize];
                    Array.Copy(data, alphaOffset, rawAlpha, 0, readSize);
                }
            }

            if (rawAlpha is null) continue;

            byte[] fullAlpha;
            if (rawAlpha.Length == AlphaSizeHalf * AlphaSizeFull)
            {
                fullAlpha = new byte[AlphaSizeFull * AlphaSizeFull];
                int inIdx = 0;
                for (int x = 0; x < AlphaSizeFull; x++)
                {
                    for (int y = 0; y < AlphaSizeFull; y += 2)
                    {
                        byte packed = rawAlpha[inIdx++];
                        byte lower = (byte)(packed & 0x0F);
                        byte upper = (byte)((packed >> 4) & 0x0F);
                        fullAlpha[x * AlphaSizeFull + y + 0] = (byte)(lower | (lower << 4));
                        fullAlpha[x * AlphaSizeFull + y + 1] = (byte)(upper | (upper << 4));
                    }
                }
                for (int e = 0; e < AlphaSizeFull; e++)
                {
                    fullAlpha[e * AlphaSizeFull + 63] = fullAlpha[e * AlphaSizeFull + 62];
                    fullAlpha[63 * AlphaSizeFull + e] = fullAlpha[62 * AlphaSizeFull + e];
                }
                fullAlpha[63 * AlphaSizeFull + 63] = fullAlpha[62 * AlphaSizeFull + 62];
            }
            else
            {
                fullAlpha = rawAlpha;
            }

            layer.AlphaMap = fullAlpha;
        }
    }

    private static byte[] DecompressAlpha(byte[] data, int offset, int maxOffset, int targetSize)
    {
        var result = new byte[targetSize];
        int outPos = 0;
        int inPos = offset;
        maxOffset = Math.Min(maxOffset, data.Length);
        while (outPos < result.Length && inPos < maxOffset)
        {
            byte control = data[inPos++];
            int count = control & 0x7F;
            if ((control & 0x80) != 0)
            {
                if (inPos >= maxOffset) break;
                byte fillValue = data[inPos++];
                for (int j = 0; j < count && outPos < result.Length; j++) result[outPos++] = fillValue;
            }
            else
            {
                for (int j = 0; j < count && outPos < result.Length && inPos < maxOffset; j++)
                    result[outPos++] = data[inPos++];
            }
        }
        return result;
    }
}

/// <summary>One parsed ADT tile.</summary>
public sealed class AdtTile
{
    /// <summary>Tile column (the first number in the ADT file name).</summary>
    public int Col { get; set; }

    /// <summary>Tile row (the second number in the ADT file name).</summary>
    public int Row { get; set; }

    /// <summary>MTEX texture paths, e.g. Tileset\Elwynn\ElwynnGrass01.blp.</summary>
    public List<string> Textures { get; set; } = new();

    public List<DoodadPlacement> Doodads { get; set; } = new();
    public List<WmoPlacement> Wmos { get; set; } = new();

    /// <summary>256 chunks in file order; each carries its own IndexX/IndexY.</summary>
    public McnkChunk[] Chunks { get; set; } = Array.Empty<McnkChunk>();

    /// <summary>Chunk by its (x, y) index inside the tile, or null when absent.</summary>
    public McnkChunk? Chunk(int x, int y)
    {
        foreach (var chunk in Chunks)
        {
            if (chunk is not null && chunk.IndexX == x && chunk.IndexY == y) return chunk;
        }
        return null;
    }
}

/// <summary>A single 33-yard terrain chunk.</summary>
public sealed class McnkChunk
{
    private const uint McnkImpassable = 0x0000_0002;

    public uint Flags { get; set; }
    public bool Impassable => (Flags & McnkImpassable) != 0;

    public int IndexX { get; set; }
    public int IndexY { get; set; }
    public uint AreaId { get; set; }
    public MclyLayer[] Layers { get; set; } = Array.Empty<MclyLayer>();

    /// <summary>Chunk origin in WoW world space (X north, Y west, Z up).</summary>
    public float BaseX { get; set; }
    public float BaseY { get; set; }
    public float BaseZ { get; set; }

    /// <summary>145 MCVT heights relative to BaseZ, interleaved 9/8/9/8...; null when absent.</summary>
    public float[]? Heights { get; set; }

    /// <summary>145 MCNR normals, 3 signed bytes each, stored (x, z, y) with 127 = 1.0.</summary>
    public sbyte[]? Normals { get; set; }

    /// <summary>64x64 R8 shadow mask, 255 = authored shadow; null when absent.</summary>
    public byte[]? ShadowMap { get; set; }

    /// <summary>4x4 hole bitmask over the 8x8 cell grid.</summary>
    public ushort Holes { get; set; }

    public List<MclqLayer>? Liquid { get; set; }

    public byte[] GroundEffectLayerMap { get; set; } = Array.Empty<byte>();
    public ulong NoEffectDoodad { get; set; }

    public float OuterHeight(int col, int row)
    {
        if (Heights is null) return 0f;
        int i = row * 17 + col;
        return (uint)i < (uint)Heights.Length ? Heights[i] : 0f;
    }

    public float InnerHeight(int col, int row)
    {
        if (Heights is null) return 0f;
        int i = row * 17 + 9 + col;
        return (uint)i < (uint)Heights.Length ? Heights[i] : 0f;
    }

    public float WorldHeightAt(int col, int row) => BaseZ + OuterHeight(col, row);

    /// <summary>Unit normal by raw MCVT index in WoW axes (X north, Y west, Z up).</summary>
    public (float X, float Y, float Z) NormalAt(int index)
    {
        if (Normals is null || index < 0 || index * 3 + 2 >= Normals.Length) return (0f, 0f, 1f);
        return (Normals[index * 3 + 0] / 127f, Normals[index * 3 + 2] / 127f, Normals[index * 3 + 1] / 127f);
    }

    public bool IsHole(int col, int row)
    {
        if (Holes == 0) return false;
        int bit = (row / 2) * 4 + (col / 2);
        return (Holes & (1 << bit)) != 0;
    }

    public bool NoGroundEffect(int col, int row)
    {
        if (NoEffectDoodad == 0) return false;
        return (NoEffectDoodad & (1UL << (row * 8 + col))) != 0;
    }
}

public sealed class MclqLayer
{
    public byte LiquidType { get; set; }
    public byte SoundNibble { get; set; }
    public float MinHeight { get; set; }
    public float MaxHeight { get; set; }
    public float[] VertexHeights { get; set; } = Array.Empty<float>();
    public bool[] TileRender { get; set; } = Array.Empty<bool>();
    public byte[] TileNibbles { get; set; } = Array.Empty<byte>();
}

public sealed class MclyLayer
{
    public int TextureIndex { get; set; }
    public uint Flags { get; set; }
    public uint OffsetInMcal { get; set; }
    public int EffectId { get; set; }

    /// <summary>Decoded 64x64 alpha, row-major (py * 64 + px); null for layer 0.</summary>
    public byte[]? AlphaMap { get; set; }
}

/// <summary>Raw MDDF entry. Positions are in ADT placement space (Y-up, origin at the map corner).</summary>
public sealed class DoodadPlacement
{
    public string ModelPath { get; set; } = "";
    public uint UniqueId { get; set; }
    public float PosX { get; set; }
    public float PosY { get; set; }
    public float PosZ { get; set; }
    public float RotX { get; set; }
    public float RotY { get; set; }
    public float RotZ { get; set; }
    public float Scale { get; set; } = 1.0f;
    public ushort Flags { get; set; }
}

/// <summary>Raw MODF entry. Same placement space as MDDF, plus the placed bounding box.</summary>
public sealed class WmoPlacement
{
    public string ModelPath { get; set; } = "";
    public uint UniqueId { get; set; }
    public float PosX { get; set; }
    public float PosY { get; set; }
    public float PosZ { get; set; }
    public float RotX { get; set; }
    public float RotY { get; set; }
    public float RotZ { get; set; }
    public float BbMinX { get; set; }
    public float BbMinY { get; set; }
    public float BbMinZ { get; set; }
    public float BbMaxX { get; set; }
    public float BbMaxY { get; set; }
    public float BbMaxZ { get; set; }
    public ushort Flags { get; set; }
    public ushort DoodadSet { get; set; }
    public ushort NameSetId { get; set; }
}
