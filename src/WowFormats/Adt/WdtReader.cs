using System.Text;

namespace ScrollsAndSlots.WowFormats;

/// <summary>
/// A map's WDT table of contents: which of the 64x64 tiles have an ADT, and
/// whether the map is instead one global WMO placed at the origin.
///
/// MAIN's x is the tile column and y is the tile row; the ADT file for entry
/// (col, row) is {map}_{col}_{row}.adt. Lifted from MSUIClient's WdtReader.
/// </summary>
public sealed class WdtFile
{
    public const uint FlagGlobalWmo = 0x0001;

    public uint Version { get; private set; }
    public uint Flags { get; private set; }
    public bool UsesGlobalWmo => (Flags & FlagGlobalWmo) != 0;

    private readonly bool[] _has = new bool[64 * 64];
    private readonly List<(int Col, int Row)> _tiles = [];

    public IReadOnlyList<(int Col, int Row)> Tiles => _tiles;
    public int TileCount => _tiles.Count;

    public int MinCol { get; private set; } = -1;
    public int MaxCol { get; private set; } = -1;
    public int MinRow { get; private set; } = -1;
    public int MaxRow { get; private set; } = -1;

    public string? GlobalWmoPath { get; private set; }
    public WmoPlacement? GlobalWmo { get; private set; }

    public bool HasTile(int col, int row) =>
        (uint)col < 64 && (uint)row < 64 && _has[row * 64 + col];

    public static string MapPath(string mapDirectory) => $@"World\Maps\{mapDirectory}\{mapDirectory}.wdt";

    public static WdtFile? Read(MpqMount mount, string mapDirectory)
    {
        ArgumentNullException.ThrowIfNull(mount);
        if (string.IsNullOrWhiteSpace(mapDirectory)) return null;
        byte[]? bytes = mount.ReadFile(MapPath(mapDirectory));
        return bytes is null ? null : Parse(bytes);
    }

    public static WdtFile? Parse(byte[] data)
    {
        if (data is null || data.Length < 8) return null;

        var wdt = new WdtFile();
        var mwmoByOffset = new Dictionary<uint, string>();
        int modfOffset = -1, modfSize = 0;
        bool sawAnyChunk = false;

        int pos = 0;
        while (pos + 8 <= data.Length)
        {
            uint magic = BitConverter.ToUInt32(data, pos);
            uint size = BitConverter.ToUInt32(data, pos + 4);
            int body = pos + 8;
            if (size > int.MaxValue || body + (long)size > data.Length) break;
            sawAnyChunk = true;

            if (magic == MagicMver)
            {
                if (size >= 4) wdt.Version = BitConverter.ToUInt32(data, body);
            }
            else if (magic == MagicMphd)
            {
                if (size >= 4) wdt.Flags = BitConverter.ToUInt32(data, body);
            }
            else if (magic == MagicMain)
            {
                wdt.ReadMain(data, body, (int)size);
            }
            else if (magic == MagicMwmo)
            {
                ReadStringBlock(data, body, (int)size, mwmoByOffset);
            }
            else if (magic == MagicModf)
            {
                modfOffset = body;
                modfSize = (int)size;
            }

            pos = body + (int)size;
        }

        if (!sawAnyChunk) return null;

        if (modfOffset >= 0 && modfSize >= 64) wdt.ReadModf(data, modfOffset, mwmoByOffset);

        if (wdt.GlobalWmo is not null) wdt.GlobalWmoPath = wdt.GlobalWmo.ModelPath;
        else if (mwmoByOffset.TryGetValue(0u, out var only)) wdt.GlobalWmoPath = only;

        return wdt;
    }

    private void ReadMain(byte[] data, int offset, int size)
    {
        const int entry = 8;
        int count = Math.Min(size / entry, 64 * 64);
        for (int i = 0; i < count; i++)
        {
            uint flags = BitConverter.ToUInt32(data, offset + i * entry);
            if ((flags & 1) == 0) continue;
            int col = i % 64;
            int row = i / 64;
            _has[row * 64 + col] = true;
            _tiles.Add((col, row));
            if (MinCol < 0 || col < MinCol) MinCol = col;
            if (MaxCol < 0 || col > MaxCol) MaxCol = col;
            if (MinRow < 0 || row < MinRow) MinRow = row;
            if (MaxRow < 0 || row > MaxRow) MaxRow = row;
        }
    }

    private void ReadModf(byte[] data, int pos, Dictionary<uint, string> mwmoByOffset)
    {
        uint nameId = BitConverter.ToUInt32(data, pos);
        string path = mwmoByOffset.TryGetValue(nameId, out var found)
            ? found
            : (mwmoByOffset.TryGetValue(0u, out var first) ? first : $"Unknown_{nameId}");

        GlobalWmo = new WmoPlacement
        {
            ModelPath = path,
            UniqueId = BitConverter.ToUInt32(data, pos + 4),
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
        };
    }

    private static void ReadStringBlock(byte[] data, int offset, int size, Dictionary<uint, string> into)
    {
        int start = 0;
        for (int i = 0; i < size; i++)
        {
            if (data[offset + i] != 0) continue;
            if (i > start) into[(uint)start] = Encoding.ASCII.GetString(data, offset + start, i - start);
            start = i + 1;
        }
        if (start < size) into[(uint)start] = Encoding.ASCII.GetString(data, offset + start, size - start);
    }

    private static uint ChunkId(string id)
    {
        byte[] b = Encoding.ASCII.GetBytes(id);
        Array.Reverse(b);
        return BitConverter.ToUInt32(b, 0);
    }

    private static readonly uint MagicMver = ChunkId("MVER");
    private static readonly uint MagicMphd = ChunkId("MPHD");
    private static readonly uint MagicMain = ChunkId("MAIN");
    private static readonly uint MagicMwmo = ChunkId("MWMO");
    private static readonly uint MagicModf = ChunkId("MODF");
}
