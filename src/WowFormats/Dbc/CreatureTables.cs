namespace ScrollsAndSlots.WowFormats;

/// <summary>
/// CreatureDisplayInfo.dbc + CreatureModelData.dbc + CreatureDisplayInfoExtra.dbc:
/// the display id to model path, texture and geoset chain. Beasts
/// (ExtendedDisplayId == 0) fill monster-skin texture slots 11/12/13 from the
/// display row's texture stems; humanoid NPCs use a character model whose
/// appearance comes from the extra row. Lifted from MSUIClient's CreatureDbc.
/// </summary>
public sealed class CreatureDisplayRow
{
    public uint Id;
    public uint ModelId;
    public uint ExtendedDisplayId;
    public float Scale = 1f;
    public uint ModelAlpha = 255;
    public string[] Textures = new string[3];
}

public sealed class CreatureDisplayInfoTable
{
    public const string MpqPath = @"DBFilesClient\CreatureDisplayInfo.dbc";

    private readonly Dictionary<uint, CreatureDisplayRow> _rows = new();
    public int Count => _rows.Count;
    public IReadOnlyCollection<CreatureDisplayRow> All => _rows.Values;
    public CreatureDisplayRow? Find(uint displayId) => _rows.TryGetValue(displayId, out var r) ? r : null;

    public static CreatureDisplayInfoTable Parse(byte[] data)
    {
        var dbc = DbcFile.Parse(data, "CreatureDisplayInfo");
        var table = new CreatureDisplayInfoTable();
        for (int r = 0; r < dbc.RecordCount; r++)
        {
            uint id = dbc.GetUInt(r, 0);
            if (id == 0) continue;
            var row = new CreatureDisplayRow
            {
                Id = id,
                ModelId = dbc.GetUInt(r, 1),
                ExtendedDisplayId = dbc.FieldCount > 3 ? dbc.GetUInt(r, 3) : 0,
                Scale = SaneScale(BitConverter.Int32BitsToSingle(dbc.GetInt(r, 4))),
                ModelAlpha = dbc.FieldCount > 5 ? Math.Min(255u, dbc.GetUInt(r, 5)) : 255u,
            };
            for (int t = 0; t < 3 && 6 + t < dbc.FieldCount; t++) row.Textures[t] = dbc.GetString(r, 6 + t);
            table._rows[id] = row;
        }
        return table;
    }

    private static float SaneScale(float s) => s > 0 && !float.IsNaN(s) ? s : 1f;
}

public sealed class CreatureModelRow
{
    public uint Id;
    public string ModelPath = "";
    public float Scale = 1f;
}

public sealed class CreatureModelDataTable
{
    public const string MpqPath = @"DBFilesClient\CreatureModelData.dbc";

    private readonly Dictionary<uint, CreatureModelRow> _rows = new();
    public int Count => _rows.Count;
    public IReadOnlyCollection<CreatureModelRow> All => _rows.Values;
    public CreatureModelRow? Find(uint modelId) => _rows.TryGetValue(modelId, out var r) ? r : null;

    public static CreatureModelDataTable Parse(byte[] data)
    {
        var dbc = DbcFile.Parse(data, "CreatureModelData");
        var table = new CreatureModelDataTable();
        for (int r = 0; r < dbc.RecordCount; r++)
        {
            uint id = dbc.GetUInt(r, 0);
            if (id == 0) continue;
            string path = dbc.GetString(r, 2);
            if (!LooksLikeModel(path)) path = ScanForModel(dbc, r);
            float scale = BitConverter.Int32BitsToSingle(dbc.GetInt(r, 4));
            table._rows[id] = new CreatureModelRow
            {
                Id = id,
                ModelPath = path,
                Scale = scale > 0 && !float.IsNaN(scale) ? scale : 1f,
            };
        }
        return table;
    }

    private static bool LooksLikeModel(string s) =>
        !string.IsNullOrEmpty(s) &&
        (s.EndsWith(".mdx", StringComparison.OrdinalIgnoreCase) ||
         s.EndsWith(".m2", StringComparison.OrdinalIgnoreCase) ||
         s.EndsWith(".mdl", StringComparison.OrdinalIgnoreCase));

    private static string ScanForModel(DbcFile dbc, int row)
    {
        for (int f = 0; f < dbc.FieldCount; f++)
        {
            string s;
            try { s = dbc.GetString(row, f); }
            catch (InvalidDataException) { continue; }
            if (LooksLikeModel(s)) return s;
        }
        return "";
    }
}

public sealed class CreatureDisplayExtraRow
{
    public uint Id;
    public byte Race;
    public byte Sex;
    public uint Skin;
    public uint Face;
    public byte HairStyle;
    public uint HairColor;
    public byte FacialHair;
    public uint[] Equipment = new uint[10];
    public string BakeName = "";
}

public sealed class CreatureDisplayExtraTable
{
    public const string MpqPath = @"DBFilesClient\CreatureDisplayInfoExtra.dbc";

    private readonly Dictionary<uint, CreatureDisplayExtraRow> _rows = new();
    public int Count => _rows.Count;
    public IReadOnlyCollection<CreatureDisplayExtraRow> All => _rows.Values;
    public CreatureDisplayExtraRow? Find(uint id) => id != 0 && _rows.TryGetValue(id, out var r) ? r : null;

    public static CreatureDisplayExtraTable Parse(byte[] data)
    {
        var dbc = DbcFile.Parse(data, "CreatureDisplayInfoExtra");
        int fc = dbc.FieldCount;
        var table = new CreatureDisplayExtraTable();
        for (int r = 0; r < dbc.RecordCount; r++)
        {
            uint id = dbc.GetUInt(r, 0);
            if (id == 0) continue;
            var row = new CreatureDisplayExtraRow
            {
                Id = id,
                Race = fc > 1 ? (byte)dbc.GetUInt(r, 1) : (byte)0,
                Sex = fc > 2 ? (byte)dbc.GetUInt(r, 2) : (byte)0,
                Skin = fc > 3 ? dbc.GetUInt(r, 3) : 0,
                Face = fc > 4 ? dbc.GetUInt(r, 4) : 0,
                HairStyle = fc > 5 ? (byte)dbc.GetUInt(r, 5) : (byte)0,
                HairColor = fc > 6 ? dbc.GetUInt(r, 6) : 0,
                FacialHair = fc > 7 ? (byte)dbc.GetUInt(r, 7) : (byte)0,
                BakeName = ScanForBake(dbc, r),
            };
            for (int i = 0; i < 10 && 8 + i < fc; i++) row.Equipment[i] = dbc.GetUInt(r, 8 + i);
            table._rows[id] = row;
        }
        return table;
    }

    private static string ScanForBake(DbcFile dbc, int row)
    {
        for (int f = dbc.FieldCount - 1; f >= 8; f--)
        {
            string s;
            try { s = dbc.GetString(row, f); }
            catch (InvalidDataException) { continue; }
            if (!string.IsNullOrEmpty(s) && s.EndsWith(".blp", StringComparison.OrdinalIgnoreCase)) return s;
        }
        return "";
    }
}

/// <summary>Everything needed to draw and texture one display id.</summary>
public readonly record struct CreatureModelInfo(
    uint DisplayId,
    string ModelPath,
    float Scale,
    float BaseAlpha,
    string[] Textures,
    CreatureDisplayExtraRow? Extra);

public sealed class CreatureModelResolver
{
    private readonly CreatureDisplayInfoTable _display;
    private readonly CreatureModelDataTable _model;
    private readonly CreatureDisplayExtraTable? _extra;

    public CreatureModelResolver(
        CreatureDisplayInfoTable display,
        CreatureModelDataTable model,
        CreatureDisplayExtraTable? extra = null)
    {
        _display = display;
        _model = model;
        _extra = extra;
    }

    public CreatureDisplayInfoTable Display => _display;
    public CreatureModelDataTable Model => _model;

    public bool TryResolve(uint displayId, out CreatureModelInfo info)
    {
        info = default;
        if (displayId == 0) return false;

        var d = _display.Find(displayId);
        if (d is null) return false;
        var m = _model.Find(d.ModelId);
        if (m is null || string.IsNullOrEmpty(m.ModelPath)) return false;

        var ex = d.ExtendedDisplayId != 0 ? _extra?.Find(d.ExtendedDisplayId) : null;
        info = new CreatureModelInfo(
            displayId,
            NormalizeModelPath(m.ModelPath),
            d.Scale * m.Scale,
            d.ModelAlpha / 255f,
            d.Textures,
            ex);
        return true;
    }

    /// <summary>
    /// Monster-skin texture paths for a beast display: the display row's stems
    /// resolved beside the model file, e.g. Creature\Kobold\KoboldSkinBlue.blp.
    /// </summary>
    public static IReadOnlyList<string> MonsterSkinPaths(CreatureModelInfo info)
    {
        string directory = Path.GetDirectoryName(info.ModelPath.Replace('/', '\\')) ?? string.Empty;
        var result = new List<string>(3);
        foreach (string stem in info.Textures)
        {
            if (string.IsNullOrWhiteSpace(stem)) { result.Add(string.Empty); continue; }
            string file = stem.EndsWith(".blp", StringComparison.OrdinalIgnoreCase) ? stem : stem + ".blp";
            result.Add(string.IsNullOrEmpty(directory) ? file : $@"{directory}\{file}");
        }
        return result;
    }

    /// <summary>DBC stores .mdx/.mdl; the MPQ files are .m2.</summary>
    public static string NormalizeModelPath(string p)
    {
        if (p.EndsWith(".mdx", StringComparison.OrdinalIgnoreCase) ||
            p.EndsWith(".mdl", StringComparison.OrdinalIgnoreCase))
        {
            return string.Concat(p.AsSpan(0, p.Length - 4), ".m2");
        }
        return p;
    }
}
