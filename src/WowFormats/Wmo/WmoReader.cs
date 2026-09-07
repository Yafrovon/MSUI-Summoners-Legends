using System.Numerics;
using System.Text;

namespace ScrollsAndSlots.WowFormats;

/// <summary>
/// Reads WoW 1.12.1 WMO root and group files. Lifted from MSUIClient's
/// WmoReader; no coordinate conversion happens here. Vertices, normals,
/// doodad placements and liquid all come out in WMO local Z-up space.
///
/// Root chunks: MOHD, MOTX, MOMT, MOGN/MOGI, MODS/MODN/MODD, MOPV/MOPT/MOPR.
/// Group chunks: MOGP header, MOPY, MOVI, MOVT, MONR, MOTV, MOCV, MOBA,
/// MODR, MLIQ.
/// </summary>
public static class WmoReader
{
    private static uint ChunkId(string fourcc)
    {
        byte[] bytes = Encoding.ASCII.GetBytes(fourcc);
        Array.Reverse(bytes);
        return BitConverter.ToUInt32(bytes, 0);
    }

    private static readonly uint MagicMohd = ChunkId("MOHD");
    private static readonly uint MagicMotx = ChunkId("MOTX");
    private static readonly uint MagicMomt = ChunkId("MOMT");
    private static readonly uint MagicMogn = ChunkId("MOGN");
    private static readonly uint MagicMogi = ChunkId("MOGI");
    private static readonly uint MagicMods = ChunkId("MODS");
    private static readonly uint MagicModn = ChunkId("MODN");
    private static readonly uint MagicModd = ChunkId("MODD");
    private static readonly uint MagicMopv = ChunkId("MOPV");
    private static readonly uint MagicMopt = ChunkId("MOPT");
    private static readonly uint MagicMopr = ChunkId("MOPR");

    private static readonly uint MagicMogp = ChunkId("MOGP");
    private static readonly uint MagicMopy = ChunkId("MOPY");
    private static readonly uint MagicMovi = ChunkId("MOVI");
    private static readonly uint MagicMovt = ChunkId("MOVT");
    private static readonly uint MagicMonr = ChunkId("MONR");
    private static readonly uint MagicMotv = ChunkId("MOTV");
    private static readonly uint MagicMoba = ChunkId("MOBA");
    private static readonly uint MagicMocv = ChunkId("MOCV");
    private static readonly uint MagicModr = ChunkId("MODR");
    private static readonly uint MagicMliq = ChunkId("MLIQ");

    private const int LiquidHeaderSize = 30;
    private const int LiquidVertSize = 8;
    private const int LiquidTileSize = 1;

    /// <summary>The group file path for a root path: name_000.wmo, name_001.wmo, ...</summary>
    public static string GroupPath(string rootPath, int groupIndex)
    {
        string stem = rootPath.EndsWith(".wmo", StringComparison.OrdinalIgnoreCase)
            ? rootPath[..^4]
            : rootPath;
        return $"{stem}_{groupIndex:D3}.wmo";
    }

    public static WmoRootData? ParseRoot(byte[] data)
    {
        if (data is null || data.Length < 20) return null;

        var root = new WmoRootData();
        int pos = 0;
        while (pos + 8 <= data.Length)
        {
            uint chunkId = BitConverter.ToUInt32(data, pos);
            uint chunkSize = BitConverter.ToUInt32(data, pos + 4);
            int chunkData = pos + 8;
            long chunkEndLong = chunkData + (long)chunkSize;
            if (chunkEndLong > data.Length) break;
            int chunkEnd = (int)chunkEndLong;

            if (chunkId == MagicMohd)
            {
                if (chunkSize >= 64)
                {
                    root.NTextures = BitConverter.ToUInt32(data, chunkData + 0);
                    root.NGroups = BitConverter.ToUInt32(data, chunkData + 4);
                    root.NPortals = BitConverter.ToUInt32(data, chunkData + 8);
                    root.NLights = BitConverter.ToUInt32(data, chunkData + 12);
                    root.WmoId = BitConverter.ToUInt32(data, chunkData + 0x20);
                    root.AmbientB = data[chunkData + 0x1C];
                    root.AmbientG = data[chunkData + 0x1D];
                    root.AmbientR = data[chunkData + 0x1E];
                    root.AmbientA = data[chunkData + 0x1F];
                    root.Flags = BitConverter.ToUInt32(data, chunkData + 0x3C);
                    root.BbMinX = BitConverter.ToSingle(data, chunkData + 0x24);
                    root.BbMinY = BitConverter.ToSingle(data, chunkData + 0x28);
                    root.BbMinZ = BitConverter.ToSingle(data, chunkData + 0x2C);
                    root.BbMaxX = BitConverter.ToSingle(data, chunkData + 0x30);
                    root.BbMaxY = BitConverter.ToSingle(data, chunkData + 0x34);
                    root.BbMaxZ = BitConverter.ToSingle(data, chunkData + 0x38);
                }
            }
            else if (chunkId == MagicMotx)
            {
                root.TextureBlob = new byte[chunkSize];
                Array.Copy(data, chunkData, root.TextureBlob, 0, (int)chunkSize);
            }
            else if (chunkId == MagicMomt)
            {
                int matCount = (int)(chunkSize / 64);
                for (int i = 0; i < matCount; i++)
                {
                    int mOfs = chunkData + i * 64;
                    root.Materials.Add(new WmoMaterial
                    {
                        Flags = BitConverter.ToUInt32(data, mOfs + 0),
                        Shader = BitConverter.ToUInt32(data, mOfs + 4),
                        BlendMode = BitConverter.ToUInt32(data, mOfs + 8),
                        Texture0Offset = BitConverter.ToUInt32(data, mOfs + 0x0C),
                        Texture1Offset = BitConverter.ToUInt32(data, mOfs + 0x18),
                        GroundType = BitConverter.ToUInt32(data, mOfs + 0x20),
                        Texture2Offset = BitConverter.ToUInt32(data, mOfs + 0x24),
                        SidnColor = new Vector3(
                            data[mOfs + 0x12] / 255f, data[mOfs + 0x11] / 255f, data[mOfs + 0x10] / 255f),
                    });
                }
            }
            else if (chunkId == MagicMogn)
            {
                root.GroupNameBlob = new byte[chunkSize];
                Array.Copy(data, chunkData, root.GroupNameBlob, 0, (int)chunkSize);
            }
            else if (chunkId == MagicMogi)
            {
                int groupCount = (int)(chunkSize / 32);
                for (int i = 0; i < groupCount; i++)
                {
                    int offset = chunkData + i * 32;
                    root.GroupInfos.Add(new WmoGroupInfo
                    {
                        Flags = BitConverter.ToUInt32(data, offset),
                        NameOffset = BitConverter.ToInt32(data, offset + 28),
                    });
                }
            }
            else if (chunkId == MagicMods)
            {
                int setCount = (int)(chunkSize / 32);
                for (int i = 0; i < setCount; i++)
                {
                    int sOfs = chunkData + i * 32;
                    int nameLen = 0;
                    while (nameLen < 20 && data[sOfs + nameLen] != 0) nameLen++;
                    root.DoodadSets.Add(new WmoDoodadSet
                    {
                        Name = Encoding.ASCII.GetString(data, sOfs, nameLen),
                        FirstInstanceIndex = BitConverter.ToUInt32(data, sOfs + 20),
                        DoodadCount = BitConverter.ToUInt32(data, sOfs + 24),
                    });
                }
            }
            else if (chunkId == MagicModn)
            {
                root.DoodadNameBlob = new byte[chunkSize];
                Array.Copy(data, chunkData, root.DoodadNameBlob, 0, (int)chunkSize);
            }
            else if (chunkId == MagicModd)
            {
                int doodadCount = (int)(chunkSize / 40);
                for (int i = 0; i < doodadCount; i++)
                {
                    int dOfs = chunkData + i * 40;
                    uint packed = BitConverter.ToUInt32(data, dOfs + 0);
                    root.Doodads.Add(new WmoDoodadDef
                    {
                        NameOffset = packed & 0x00FFFFFFu,
                        Flags = (byte)((packed >> 24) & 0xFFu),
                        PosX = BitConverter.ToSingle(data, dOfs + 4),
                        PosY = BitConverter.ToSingle(data, dOfs + 8),
                        PosZ = BitConverter.ToSingle(data, dOfs + 12),
                        QuatX = BitConverter.ToSingle(data, dOfs + 16),
                        QuatY = BitConverter.ToSingle(data, dOfs + 20),
                        QuatZ = BitConverter.ToSingle(data, dOfs + 24),
                        QuatW = BitConverter.ToSingle(data, dOfs + 28),
                        Scale = BitConverter.ToSingle(data, dOfs + 32),
                        ColorB = data[dOfs + 36],
                        ColorG = data[dOfs + 37],
                        ColorR = data[dOfs + 38],
                        ColorA = data[dOfs + 39],
                    });
                }
            }
            else if (chunkId == MagicMopv)
            {
                int count = (int)(chunkSize / 12);
                for (int i = 0; i < count; i++)
                {
                    int o = chunkData + i * 12;
                    root.PortalVertices.Add(new Vector3(
                        BitConverter.ToSingle(data, o + 0),
                        BitConverter.ToSingle(data, o + 4),
                        BitConverter.ToSingle(data, o + 8)));
                }
            }
            else if (chunkId == MagicMopt)
            {
                int count = (int)(chunkSize / 20);
                for (int i = 0; i < count; i++)
                {
                    int o = chunkData + i * 20;
                    root.Portals.Add(new WmoPortal
                    {
                        StartVertex = BitConverter.ToUInt16(data, o + 0),
                        VertexCount = BitConverter.ToUInt16(data, o + 2),
                        NormalX = BitConverter.ToSingle(data, o + 4),
                        NormalY = BitConverter.ToSingle(data, o + 8),
                        NormalZ = BitConverter.ToSingle(data, o + 12),
                        PlaneDistance = BitConverter.ToSingle(data, o + 16),
                    });
                }
            }
            else if (chunkId == MagicMopr)
            {
                int count = (int)(chunkSize / 8);
                for (int i = 0; i < count; i++)
                {
                    int o = chunkData + i * 8;
                    root.PortalRefs.Add(new WmoPortalRef
                    {
                        PortalIndex = BitConverter.ToUInt16(data, o + 0),
                        GroupIndex = BitConverter.ToUInt16(data, o + 2),
                        Side = BitConverter.ToInt16(data, o + 4),
                    });
                }
            }

            pos = chunkEnd;
        }

        if (root.TextureBlob is not null)
        {
            foreach (var mat in root.Materials)
            {
                mat.Texture0Name = ReadStringFromBlob(root.TextureBlob, (int)mat.Texture0Offset);
                mat.Texture1Name = ReadStringFromBlob(root.TextureBlob, (int)mat.Texture1Offset);
                mat.Texture2Name = ReadStringFromBlob(root.TextureBlob, (int)mat.Texture2Offset);
            }
        }

        if (root.GroupNameBlob is not null)
        {
            foreach (var group in root.GroupInfos)
                group.Name = ReadStringFromBlob(root.GroupNameBlob, group.NameOffset);
        }

        if (root.DoodadNameBlob is not null)
        {
            foreach (var d in root.Doodads)
                d.ModelPath = ReadStringFromBlob(root.DoodadNameBlob, (int)d.NameOffset);
        }

        return root.NGroups > 0 ? root : null;
    }

    public static WmoGroupData? ParseGroup(byte[] data, uint mohdFlags = 0)
    {
        if (data is null || data.Length < 20) return null;

        var group = new WmoGroupData();
        int pos = 0;
        while (pos + 8 <= data.Length)
        {
            uint magic = BitConverter.ToUInt32(data, pos);
            uint chunkSize = BitConverter.ToUInt32(data, pos + 4);
            int chunkData = pos + 8;

            if (magic == MagicMogp)
            {
                if (chunkData + 68 > data.Length) return null;

                group.GroupFlags = BitConverter.ToUInt32(data, chunkData + 0x08);
                group.BbMinX = BitConverter.ToSingle(data, chunkData + 0x0C);
                group.BbMinY = BitConverter.ToSingle(data, chunkData + 0x10);
                group.BbMinZ = BitConverter.ToSingle(data, chunkData + 0x14);
                group.BbMaxX = BitConverter.ToSingle(data, chunkData + 0x18);
                group.BbMaxY = BitConverter.ToSingle(data, chunkData + 0x1C);
                group.BbMaxZ = BitConverter.ToSingle(data, chunkData + 0x20);
                group.PortalStart = BitConverter.ToUInt16(data, chunkData + 0x24);
                group.PortalCount = BitConverter.ToUInt16(data, chunkData + 0x26);
                group.TransBatchCount = BitConverter.ToUInt16(data, chunkData + 0x28);
                group.IntBatchCount = BitConverter.ToUInt16(data, chunkData + 0x2A);
                group.ExtBatchCount = BitConverter.ToUInt16(data, chunkData + 0x2C);
                group.GroupLiquid = BitConverter.ToUInt32(data, chunkData + 0x34);
                group.GroupWmoId = BitConverter.ToUInt32(data, chunkData + 0x38);

                int subPos = chunkData + 68;
                long mogpEndLong = chunkData + (long)chunkSize;
                int mogpEnd = mogpEndLong > data.Length ? data.Length : (int)mogpEndLong;

                while (subPos + 8 <= mogpEnd)
                {
                    uint subMagic = BitConverter.ToUInt32(data, subPos);
                    uint subSize = BitConverter.ToUInt32(data, subPos + 4);
                    int subData = subPos + 8;
                    long subEndLong = subData + (long)subSize;
                    if (subEndLong > mogpEnd) break;
                    int subEnd = (int)subEndLong;

                    if (subMagic == MagicMopy)
                    {
                        int triCount = (int)(subSize / 2);
                        for (int i = 0; i < triCount; i++)
                            group.TriMaterials.Add((data[subData + i * 2], data[subData + i * 2 + 1]));
                    }
                    else if (subMagic == MagicMovi)
                    {
                        int idxCount = (int)(subSize / 2);
                        for (int i = 0; i < idxCount; i++)
                            group.Indices.Add(BitConverter.ToUInt16(data, subData + i * 2));
                    }
                    else if (subMagic == MagicMovt)
                    {
                        int vertCount = (int)(subSize / 12);
                        for (int i = 0; i < vertCount; i++)
                        {
                            int vOfs = subData + i * 12;
                            group.Vertices.Add(new Vector3(
                                BitConverter.ToSingle(data, vOfs + 0),
                                BitConverter.ToSingle(data, vOfs + 4),
                                BitConverter.ToSingle(data, vOfs + 8)));
                        }
                    }
                    else if (subMagic == MagicMonr)
                    {
                        int normCount = (int)(subSize / 12);
                        for (int i = 0; i < normCount; i++)
                        {
                            int nOfs = subData + i * 12;
                            group.Normals.Add(new Vector3(
                                BitConverter.ToSingle(data, nOfs + 0),
                                BitConverter.ToSingle(data, nOfs + 4),
                                BitConverter.ToSingle(data, nOfs + 8)));
                        }
                    }
                    else if (subMagic == MagicMotv)
                    {
                        if (group.UVs.Count == 0)
                        {
                            int uvCount = (int)(subSize / 8);
                            for (int i = 0; i < uvCount; i++)
                            {
                                int uOfs = subData + i * 8;
                                group.UVs.Add(new Vector2(
                                    BitConverter.ToSingle(data, uOfs + 0),
                                    BitConverter.ToSingle(data, uOfs + 4)));
                            }
                        }
                    }
                    else if (subMagic == MagicMocv)
                    {
                        if (group.VertexColors.Length == 0)
                        {
                            int colorCount = (int)(subSize / 4);
                            var rgba = new byte[colorCount * 4];
                            for (int i = 0; i < colorCount; i++)
                            {
                                int cOfs = subData + i * 4;
                                rgba[i * 4 + 0] = data[cOfs + 2];
                                rgba[i * 4 + 1] = data[cOfs + 1];
                                rgba[i * 4 + 2] = data[cOfs + 0];
                                rgba[i * 4 + 3] = data[cOfs + 3];
                            }
                            group.VertexColors = rgba;
                        }
                    }
                    else if (subMagic == MagicMoba)
                    {
                        int batchCount = (int)(subSize / 24);
                        for (int i = 0; i < batchCount; i++)
                        {
                            int bOfs = subData + i * 24;
                            group.Batches.Add(new WmoBatch
                            {
                                IndexStart = BitConverter.ToUInt32(data, bOfs + 12),
                                IndexCount = BitConverter.ToUInt16(data, bOfs + 16),
                                VertexStart = BitConverter.ToUInt16(data, bOfs + 18),
                                VertexEnd = BitConverter.ToUInt16(data, bOfs + 20),
                                MaterialId = data[bOfs + 23],
                            });
                        }
                    }
                    else if (subMagic == MagicModr)
                    {
                        int refCount = (int)(subSize / 2);
                        group.DoodadRefs.Capacity = refCount;
                        for (int i = 0; i < refCount; i++)
                            group.DoodadRefs.Add(BitConverter.ToUInt16(data, subData + i * 2));
                    }
                    else if (subMagic == MagicMliq)
                    {
                        if (subSize >= LiquidHeaderSize)
                        {
                            int xverts = (int)BitConverter.ToUInt32(data, subData + 0x00);
                            int yverts = (int)BitConverter.ToUInt32(data, subData + 0x04);
                            int xtiles = (int)BitConverter.ToUInt32(data, subData + 0x08);
                            int ytiles = (int)BitConverter.ToUInt32(data, subData + 0x0C);
                            float cornerX = BitConverter.ToSingle(data, subData + 0x10);
                            float cornerY = BitConverter.ToSingle(data, subData + 0x14);
                            float cornerZ = BitConverter.ToSingle(data, subData + 0x18);
                            ushort mtlId = BitConverter.ToUInt16(data, subData + 0x1C);

                            long vertCount = (long)xverts * yverts;
                            long tileCount = (long)xtiles * ytiles;
                            long needed = LiquidHeaderSize + vertCount * LiquidVertSize + tileCount * LiquidTileSize;

                            if (xverts > 0 && yverts > 0 && xtiles > 0 && ytiles > 0 &&
                                needed <= subSize && subData + needed <= mogpEnd)
                            {
                                var liq = new WmoLiquid
                                {
                                    XVerts = xverts,
                                    YVerts = yverts,
                                    XTiles = xtiles,
                                    YTiles = ytiles,
                                    CornerX = cornerX,
                                    CornerY = cornerY,
                                    CornerZ = cornerZ,
                                    MaterialId = mtlId,
                                    VertexHeights = new float[vertCount],
                                    TileFlags = new byte[tileCount],
                                };
                                int vBase = subData + LiquidHeaderSize;
                                for (int i = 0; i < vertCount; i++)
                                    liq.VertexHeights[i] = BitConverter.ToSingle(data, vBase + i * LiquidVertSize + 4);
                                int tBase = vBase + (int)vertCount * LiquidVertSize;
                                Array.Copy(data, tBase, liq.TileFlags, 0, (int)tileCount);
                                group.Liquid = liq;
                            }
                        }
                    }

                    subPos = subEnd;
                }

                FixVertexColors(group, mohdFlags);
                break;
            }

            pos = (int)Math.Min(chunkData + (long)chunkSize, int.MaxValue);
        }

        return (group.Vertices.Count > 0 && group.Indices.Count >= 3) || group.Liquid is not null
            ? group
            : null;
    }

    /// <summary>
    /// CMapObjGroup::FixColorVertexAlpha, classic render path: the interior
    /// brightness boost in alpha is consumed into RGB and alpha becomes the
    /// "mix in runtime light" switch. Alpha is never opacity.
    /// </summary>
    private static void FixVertexColors(WmoGroupData group, uint mohdFlags)
    {
        var mocv = group.VertexColors;
        if (mocv.Length == 0 || group.VertexColorsFixed) return;
        group.VertexColorsFixed = true;

        int n = mocv.Length / 4;
        byte settledAlpha = (group.GroupFlags & 0x08) != 0 ? (byte)255 : (byte)0;

        int intStart = 0;
        if (group.TransBatchCount > 0 && group.TransBatchCount <= group.Batches.Count)
            intStart = group.Batches[group.TransBatchCount - 1].VertexEnd + 1;
        if (intStart > n) intStart = n;
        group.InteriorVertexStart = intStart;

        if ((mohdFlags & 0x08) != 0)
        {
            for (int i = intStart; i < n; i++) mocv[i * 4 + 3] = settledAlpha;
            return;
        }

        for (int i = intStart; i < n; i++)
        {
            int o = i * 4;
            int boost = mocv[o + 3];
            for (int c = 0; c < 3; c++)
            {
                int v = mocv[o + c];
                v += v * boost / 64;
                mocv[o + c] = v > 255 ? (byte)255 : (byte)v;
            }
            mocv[o + 3] = settledAlpha;
        }
    }

    private static string ReadStringFromBlob(byte[] blob, int offset)
    {
        if (offset < 0 || offset >= blob.Length) return "";
        int end = offset;
        while (end < blob.Length && blob[end] != 0) end++;
        return end == offset ? "" : Encoding.ASCII.GetString(blob, offset, end - offset);
    }
}

public sealed class WmoRootData
{
    public uint NTextures { get; set; }
    public uint NGroups { get; set; }
    public uint NPortals { get; set; }
    public uint NLights { get; set; }
    public uint WmoId { get; set; }
    public uint Flags { get; set; }
    public byte AmbientR { get; set; }
    public byte AmbientG { get; set; }
    public byte AmbientB { get; set; }
    public byte AmbientA { get; set; }
    public float BbMinX { get; set; }
    public float BbMinY { get; set; }
    public float BbMinZ { get; set; }
    public float BbMaxX { get; set; }
    public float BbMaxY { get; set; }
    public float BbMaxZ { get; set; }
    public byte[]? TextureBlob { get; set; }
    public List<WmoMaterial> Materials { get; set; } = new();
    public byte[]? GroupNameBlob { get; set; }
    public List<WmoGroupInfo> GroupInfos { get; set; } = new();
    public List<WmoDoodadSet> DoodadSets { get; set; } = new();
    public byte[]? DoodadNameBlob { get; set; }
    public List<WmoDoodadDef> Doodads { get; set; } = new();
    public List<Vector3> PortalVertices { get; set; } = new();
    public List<WmoPortal> Portals { get; set; } = new();
    public List<WmoPortalRef> PortalRefs { get; set; } = new();
}

public sealed class WmoPortal
{
    public ushort StartVertex { get; set; }
    public ushort VertexCount { get; set; }
    public float NormalX { get; set; }
    public float NormalY { get; set; }
    public float NormalZ { get; set; }
    public float PlaneDistance { get; set; }
}

public sealed class WmoPortalRef
{
    public ushort PortalIndex { get; set; }
    public ushort GroupIndex { get; set; }
    public short Side { get; set; }
}

public sealed class WmoGroupInfo
{
    public uint Flags { get; set; }
    public int NameOffset { get; set; }
    public string Name { get; set; } = "";
}

public sealed class WmoDoodadSet
{
    public string Name { get; set; } = "";
    public uint FirstInstanceIndex { get; set; }
    public uint DoodadCount { get; set; }
}

/// <summary>
/// A doodad placed inside a WMO, in the WMO's local Z-up space. Color is the
/// light the artist baked into this placement, meaningful for interior groups.
/// </summary>
public sealed class WmoDoodadDef
{
    public uint NameOffset { get; set; }
    public byte Flags { get; set; }
    public string ModelPath { get; set; } = "";
    public float PosX { get; set; }
    public float PosY { get; set; }
    public float PosZ { get; set; }
    public float QuatX { get; set; }
    public float QuatY { get; set; }
    public float QuatZ { get; set; }
    public float QuatW { get; set; }
    public float Scale { get; set; } = 1.0f;
    public byte ColorB { get; set; } = 255;
    public byte ColorG { get; set; } = 255;
    public byte ColorR { get; set; } = 255;
    public byte ColorA { get; set; } = 255;
}

public sealed class WmoMaterial
{
    public uint Flags { get; set; }
    public uint Shader { get; set; }
    public uint BlendMode { get; set; }
    public uint Texture0Offset { get; set; }
    public uint Texture1Offset { get; set; }
    public uint GroundType { get; set; }
    public uint Texture2Offset { get; set; }
    public string Texture0Name { get; set; } = "";
    public string Texture1Name { get; set; } = "";
    public string Texture2Name { get; set; } = "";
    public bool IsNoCull => (Flags & 0x04) != 0;
    public bool IsTransparent => BlendMode != 0;
    public bool IsUnlit => (Flags & 0x01) != 0;
    public bool IsSidn => (Flags & 0x10) != 0;
    public bool IsWindow => (Flags & 0x20) != 0;
    public Vector3 SidnColor { get; set; }
}

public sealed class WmoGroupData
{
    public string GroupName { get; set; } = "";
    public uint GroupFlags { get; set; }
    public uint GroupWmoId { get; set; }
    public float BbMinX { get; set; }
    public float BbMinY { get; set; }
    public float BbMinZ { get; set; }
    public float BbMaxX { get; set; }
    public float BbMaxY { get; set; }
    public float BbMaxZ { get; set; }
    public uint GroupLiquid { get; set; } = 0x0fu;
    public ushort PortalStart { get; set; }
    public ushort PortalCount { get; set; }
    public ushort TransBatchCount { get; set; }
    public ushort IntBatchCount { get; set; }
    public ushort ExtBatchCount { get; set; }
    public List<(byte flags, byte materialId)> TriMaterials { get; set; } = new();
    public List<ushort> Indices { get; set; } = new();
    public List<Vector3> Vertices { get; set; } = new();
    public List<Vector3> Normals { get; set; } = new();
    public List<Vector2> UVs { get; set; } = new();
    public List<WmoBatch> Batches { get; set; } = new();

    /// <summary>MOCV baked lighting as RGBA after FixVertexColors; empty for sun-lit exterior groups.</summary>
    public byte[] VertexColors { get; set; } = Array.Empty<byte>();

    public List<ushort> DoodadRefs { get; set; } = new();
    public int InteriorVertexStart { get; set; }
    public bool VertexColorsFixed { get; set; }
    public WmoLiquid? Liquid { get; set; }
    public bool IsExterior => (GroupFlags & 0x08) != 0;
    public bool IsInterior => (GroupFlags & 0x2000) != 0;
    public bool HasVertexColors => (GroupFlags & 0x04) != 0;
    public bool IsAntiportal => (GroupFlags & 0x04000000) != 0;
    public bool HasLiquid => (GroupFlags & 0x1000) != 0;
}

/// <summary>MLIQ surface in WMO local Z-up space; vertex (i, j) = (CornerX + i*U, CornerY + j*U, height).</summary>
public sealed class WmoLiquid
{
    public const float TileUnit = 33.3333f / 8.0f;

    public int XVerts { get; set; }
    public int YVerts { get; set; }
    public int XTiles { get; set; }
    public int YTiles { get; set; }
    public float CornerX { get; set; }
    public float CornerY { get; set; }
    public float CornerZ { get; set; }
    public ushort MaterialId { get; set; }
    public float[] VertexHeights { get; set; } = Array.Empty<float>();
    public byte[] TileFlags { get; set; } = Array.Empty<byte>();

    public bool IsHidden(int i, int j)
    {
        int k = j * XTiles + i;
        return (uint)k >= (uint)TileFlags.Length || (TileFlags[k] & 0x0F) == 0x0F;
    }

    public int BasicType(int i, int j)
    {
        int k = j * XTiles + i;
        return (uint)k >= (uint)TileFlags.Length ? 0 : TileFlags[k] & 0x03;
    }

    public float HeightAt(int i, int j)
    {
        int k = j * XVerts + i;
        return (uint)k >= (uint)VertexHeights.Length ? 0f : VertexHeights[k];
    }
}

public sealed class WmoBatch
{
    public uint IndexStart { get; set; }
    public ushort IndexCount { get; set; }
    public ushort VertexStart { get; set; }
    public ushort VertexEnd { get; set; }
    public byte MaterialId { get; set; }
}
