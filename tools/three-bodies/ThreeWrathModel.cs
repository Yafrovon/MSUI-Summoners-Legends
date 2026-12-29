using System.Text;

/// <summary>
/// Rewrites a 3.3.5 model (version 264, separate skin and animation files) as one version 263
/// file, the newest layout the shared reader accepts. Every wanted sequence gets its own window
/// on one shared timeline. Emitters, events, lights, cameras and collision are left out.
/// </summary>
static class ThreeWrathModel
{
    const uint Gap = 1000;                       // Empty time between two sequences.
    readonly record struct Clip(ushort Id, ushort Variation, uint Length, uint Flags, int Source, byte[] Keys, uint Start);

    public static byte[] Convert(byte[] m2, byte[] skin, Func<int, int, byte[]?> anim, ISet<int> wanted, TextWriter log)
    {
        if (Text(m2, 0, 4) != "MD20" || U32(m2, 4) != 264) throw new InvalidDataException("Not a version 264 model");
        if (Text(skin, 0, 4) != "SKIN") throw new InvalidDataException("Not a skin file");
        var clips = Clips(m2, anim, wanted, log);
        var o = new Out();
        o.Bytes(Encoding.ASCII.GetBytes("MD20")); o.U32(263);
        o.Pad(0x144);

        o.Array(0x08, U32(m2, 0x08), Copy(m2, 0x08, 1));
        o.Put(0x10, 0);
        o.Array(0x14, U32(m2, 0x14), Copy(m2, 0x14, 4));

        int at = o.Align();
        foreach (var c in clips)
        {
            o.U16(c.Id); o.U16(c.Variation); o.U32(c.Start); o.U32(c.Start + c.Length);
            o.U32(0); o.U32(c.Id == 1 ? 0u : 0x20u); o.Zero(68 - 20);
        }
        o.Point(0x1C, (uint)clips.Count, at);

        // Bones. The key data goes first because each record holds absolute offsets.
        uint bones = U32(m2, 0x2C), bone = U32(m2, 0x30);
        var records = new List<byte[]>();
        for (int i = 0; i < bones; i++)
        {
            int p = checked((int)bone + i * 88);
            var r = new Out();
            r.Bytes(Slice(m2, p, 16));           // Key bone, flags, parent, submesh and name checksum.
            r.Bytes(Track(o, m2, p + 16, 12, clips, Floats(0, 0, 0)));
            r.Bytes(Track(o, m2, p + 36, 8, clips, Shorts(32767, 32767, 32767, 65534)));
            r.Bytes(Track(o, m2, p + 56, 12, clips, Floats(1, 1, 1)));
            r.Bytes(Slice(m2, p + 76, 12));
            records.Add(r.Done());
        }
        at = o.Align();
        foreach (var r in records) o.Bytes(r);
        o.Point(0x34, bones, at);
        o.Array(0x3C, U32(m2, 0x34), Copy(m2, 0x34, 2));
        o.Array(0x44, U32(m2, 0x3C), Copy(m2, 0x3C, 48));

        // The first and most detailed skin becomes the inline view.
        var view = new[] { (4, 2), (12, 2), (20, 4), (28, 48), (36, 24) }
            .Select(x => (Count: U32(skin, x.Item1), At: o.Write(Copy(skin, x.Item1, x.Item2)))).ToArray();
        at = o.Align();
        foreach (var x in view) { o.U32(x.Count); o.U32((uint)x.At); }
        o.U32(0);
        o.Put(0x4C, 1); o.Put(0x50, (uint)at);

        // Colours, weights and texture movement keep the value they hold while standing.
        Still(o, 0x54, m2, 0x48, [(12, Floats(1, 1, 1)), (2, Shorts(32767))], clips);
        Still(o, 0x64, m2, 0x58, [(2, Shorts(32767))], clips);
        Still(o, 0x74, m2, 0x60, [(12, Floats(0, 0, 0)), (8, Shorts(32767, 32767, 32767, 65534)), (12, Floats(1, 1, 1))], clips);

        uint textures = U32(m2, 0x50), texture = U32(m2, 0x54);
        var names = new List<(uint Type, uint Flags, uint Size, int At)>();
        for (int i = 0; i < textures; i++)
        {
            int p = checked((int)texture + i * 16);
            names.Add((U32(m2, p), U32(m2, p + 4), U32(m2, p + 8), o.Write(Copy(m2, p + 8, 1))));
        }
        at = o.Align();
        foreach (var n in names) { o.U32(n.Type); o.U32(n.Flags); o.U32(n.Size); o.U32((uint)n.At); }
        o.Point(0x5C, textures, at);

        foreach (var (to, from, size) in new[] { (0x7C, 0x68, 2), (0x84, 0x70, 4), (0x8C, 0x78, 2), (0x94, 0x80, 2),
                     (0x9C, 0x88, 2), (0xA4, 0x90, 2), (0xAC, 0x98, 2), (0x10C, 0xF8, 2) })
            o.Array(to, U32(m2, from), Copy(m2, from, size));

        uint attachments = U32(m2, 0xF0), attachment = U32(m2, 0xF4);
        at = o.Align();
        for (int i = 0; i < attachments; i++) { o.Bytes(Slice(m2, checked((int)attachment + i * 40), 20)); o.Zero(28); }
        o.Point(0x104, attachments, at);
        log.WriteLine($"  {U32(m2, 0x3C)} vertices, {bones} bones, {attachments} attachments, " +
            $"{U32(m2, 0x120)} ribbons and {U32(m2, 0x128)} emitters left out");
        return o.Done();
    }

    static List<Clip> Clips(byte[] m2, Func<int, int, byte[]?> anim, ISet<int> wanted, TextWriter log)
    {
        int count = (int)U32(m2, 0x1C), at = (int)U32(m2, 0x20);
        var clips = new List<Clip>();
        uint start = Gap;
        for (int i = 0; i < count; i++)
        {
            int p = at + i * 64;
            ushort id = U16(m2, p), variation = U16(m2, p + 2);
            if (!wanted.Contains(id)) continue;
            // An alias borrows another sequence's keys.
            int source = i;
            for (int hop = 0; hop < count && (U32(m2, at + source * 64 + 12) & 0x40) != 0; hop++)
            {
                int next = U16(m2, at + source * 64 + 62);
                if (next == source || next >= count) break;
                source = next;
            }
            int q = at + source * 64;
            uint length = U32(m2, q + 4), flags = U32(m2, q + 12);
            byte[]? keys = (flags & 0x20) != 0 ? m2 : anim(U16(m2, q), U16(m2, q + 2));
            if (keys is null) { log.WriteLine($"  clip {id}-{variation}: animation file missing"); continue; }
            clips.Add(new(id, variation, length, flags, source, keys, start));
            log.WriteLine($"  clip {id}-{variation}: {length} ms{(ReferenceEquals(keys, m2) ? "" : ", separate file")}{(source == i ? "" : ", borrowed")}");
            start += length + Gap;
        }
        return clips;
    }

    /// <summary>One animated value. A sequence without keys holds the neutral pose, as the client does.</summary>
    static byte[] Track(Out o, byte[] m2, int p, int size, List<Clip> clips, byte[] neutral)
    {
        ushort blend = U16(m2, p); short global = (short)U16(m2, p + 2);
        uint lists = U32(m2, p + 4), times = U32(m2, p + 8), values = U32(m2, p + 16);
        if (U32(m2, p + 12) != lists) throw new InvalidDataException("Track lists differ");
        var ranges = new Out(); var stamps = new Out(); var keys = new Out(); uint total = 0; bool any = false;
        (uint, uint, uint, uint) Inner(int list) => (U32(m2, checked((int)times + list * 8)), U32(m2, checked((int)times + list * 8 + 4)),
            U32(m2, checked((int)values + list * 8)), U32(m2, checked((int)values + list * 8 + 4)));
        void Add(byte[] from, (uint N, uint T, uint K, uint V) a, uint start, uint limit)
        {
            if (a.N != a.K) throw new InvalidDataException("Track keys differ");
            for (int i = 0; i < a.N; i++)
            {
                stamps.U32(start + Math.Min(limit, U32(from, checked((int)a.T + i * 4))));
                keys.Bytes(Slice(from, checked((int)a.V + i * size), size)); total++;
            }
            any |= a.N > 0;
        }
        if (global >= 0) { if (lists > 0) Add(m2, Inner(0), 0, uint.MaxValue); }
        else if (lists > 0)
            foreach (var c in clips)
            {
                uint first = total;
                // Some tracks carry one shared constant instead of a list per sequence.
                if (c.Source < lists) Add(c.Keys, Inner(c.Source), c.Start, c.Length);
                else if (lists == 1) Add(m2, Inner(0), c.Start, c.Length);
                if (total == first) { stamps.U32(c.Start); keys.Bytes(neutral); total++; }
                ranges.U32(first); ranges.U32(total - 1);
            }
        var r = new Out(); r.U16((ushort)Math.Min(blend, (ushort)1)); r.U16((ushort)global);
        if (!any) { r.Zero(24); return r.Done(); }
        r.U32(global >= 0 ? 0 : (uint)clips.Count); r.U32(global >= 0 ? 0 : (uint)o.Write(ranges.Done()));
        r.U32(total); r.U32((uint)o.Write(stamps.Done())); r.U32(total); r.U32((uint)o.Write(keys.Done()));
        return r.Done();
    }

    static void Still(Out o, int to, byte[] m2, int from, (int Size, byte[] Neutral)[] parts, List<Clip> clips)
    {
        uint count = U32(m2, from), at = U32(m2, from + 4);
        var records = new Out();
        int stand = clips.FirstOrDefault(c => c.Id == 0).Source;
        for (int i = 0; i < count; i++)
            for (int j = 0; j < parts.Length; j++)
            {
                int p = checked((int)at + (i * parts.Length + j) * 20);
                uint lists = U32(m2, p + 12), values = U32(m2, p + 16);
                byte[] rest = parts[j].Neutral;
                int list = (short)U16(m2, p + 2) >= 0 || stand >= lists ? 0 : stand;
                if (lists > 0 && U32(m2, checked((int)values + list * 8)) > 0)
                {
                    long v = U32(m2, checked((int)values + list * 8 + 4));
                    if (v + parts[j].Size <= m2.Length) rest = Slice(m2, (int)v, parts[j].Size);
                }
                records.U16(0); records.U16(0xFFFF); records.U32(0); records.U32(0);
                records.U32(1); records.U32((uint)o.Write(new byte[4]));
                records.U32(1); records.U32((uint)o.Write(rest));
            }
        o.Point(to, count, o.Write(records.Done()));
    }

    static byte[] Copy(byte[] d, int p, int size) => Slice(d, checked((int)U32(d, p + 4)), checked((int)U32(d, p) * size));
    static byte[] Slice(byte[] d, int p, int n) => n == 0 ? [] : d.AsSpan(p, n).ToArray();
    static string Text(byte[] d, int p, int n) => Encoding.ASCII.GetString(d, p, n);
    public static uint U32(byte[] d, int p) => BitConverter.ToUInt32(d, p);
    public static ushort U16(byte[] d, int p) => BitConverter.ToUInt16(d, p);
    static byte[] Floats(params float[] x) => x.SelectMany(BitConverter.GetBytes).ToArray();
    static byte[] Shorts(params int[] x) => x.SelectMany(v => BitConverter.GetBytes((ushort)v)).ToArray();

    sealed class Out
    {
        readonly MemoryStream s = new();
        public void Bytes(byte[] b) => s.Write(b);
        public void U16(ushort v) => s.Write(BitConverter.GetBytes(v));
        public void U32(uint v) => s.Write(BitConverter.GetBytes(v));
        public void Zero(int n) => s.Write(new byte[n]);
        public void Pad(int size) => Zero(size - (int)s.Length);
        public int Align() { while (s.Length % 16 != 0) s.WriteByte(0); return (int)s.Length; }
        public int Write(byte[] b) { int at = Align(); Bytes(b); return at; }
        public void Array(int header, uint count, byte[] b) => Point(header, count, Write(b));
        public void Point(int header, uint count, int at) { Put(header, count); Put(header + 4, count == 0 ? 0 : (uint)at); }
        public void Put(int at, uint v) { s.Position = at; U32(v); s.Position = s.Length; }
        public byte[] Done() => s.ToArray();
    }
}
