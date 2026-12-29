using Arpg.Formats;
using System.Text;

/// <summary>Raw table rows, because the shared tables follow the older column order.</summary>
static class ThreeLook
{
    public static IEnumerable<(uint[] Row, Func<int, string> Word)> Rows(byte[] d)
    {
        int n = BitConverter.ToInt32(d, 4), fields = BitConverter.ToInt32(d, 8), size = BitConverter.ToInt32(d, 12);
        int words = 20 + n * size;
        for (int i = 0; i < n; i++)
        {
            var row = new uint[size / 4];
            Buffer.BlockCopy(d, 20 + i * size, row, 0, row.Length * 4);
            yield return (row, f =>
            {
                int at = words + (int)row[f];
                if (row[f] == 0 || at >= d.Length) return "";
                return Encoding.UTF8.GetString(d, at, Array.IndexOf(d, (byte)0, at) - at);
            });
        }
    }

    /// <summary>
    /// A display built on a character model names a baked skin, a hair style and a beard, or tusks.
    /// Keeps only those parts and returns the texture file for each slot type. Clothes are baked
    /// into the skin, so a display that also wears shaped pieces is refused instead of half dressed.
    /// </summary>
    public static Dictionary<uint, string> Dress(uint display, Func<string, byte[]> need, M2Model model)
    {
        uint extra = Rows(need(CreatureDisplayInfoTable.MpqPath)).First(r => r.Row[0] == display).Row[3];
        if (extra == 0) return [];
        var (look, word) = Rows(need(CreatureDisplayExtraTable.MpqPath)).First(r => r.Row[0] == extra);
        if (look.Skip(8).Take(11).Any(v => v != 0)) throw new InvalidDataException($"Display {display} wears equipment");
        uint race = look[1], sex = look[2], hair = look[5], colour = look[6], beard = look[7];
        var strands = Rows(need(CharSectionsTable.MpqPath)).First(r =>
            r.Row[1] == race && r.Row[2] == sex && r.Row[3] == 3 && r.Row[8] == hair && r.Row[9] == colour);
        uint style = Rows(need(CharHairGeosetsTable.MpqPath)).First(r => r.Row[1] == race && r.Row[2] == sex && r.Row[3] == hair).Row[4];
        var face = Rows(need(CharacterFacialHairTable.MpqPath)).First(r => r.Row[0] == race && r.Row[1] == sex && r.Row[2] == beard).Row;
        // Bare hands and feet are variant 1 of their groups.
        var wanted = new HashSet<int> { 0, (int)style, 100 + (int)face[3], 401, 501 };
        var keep = Enumerable.Range(0, model.Submeshes.Count).Where(i => wanted.Contains(model.Submeshes[i].Id)).ToList();
        var absent = wanted.Except(keep.Select(i => (int)model.Submeshes[i].Id)).ToArray();
        if (absent.Length > 0) throw new InvalidDataException("Missing body parts " + string.Join(", ", absent));
        model.Batches = model.Batches.Where(b => keep.Contains(b.SubmeshIndex)).ToList();
        foreach (var b in model.Batches) b.SubmeshIndex = (ushort)keep.IndexOf(b.SubmeshIndex);
        model.Submeshes = keep.Select(i => model.Submeshes[i]).ToList();
        return new()
        {
            [1] = @"Textures\BakedNpcTextures\" + word(look.Length - 1), [6] = strands.Word(4),
        };
    }

    /// <summary>
    /// Hair fringes come as two back-to-back copies. The game draws cut-out skins on both sides, so
    /// the copies would flicker through each other. Only the copy that faces the way it is shaded is kept.
    /// </summary>
    public static int Unfold(M2Model model)
    {
        int folded = 0;
        System.Numerics.Vector3 At(int k) { var v = model.Vertices[model.Indices[k]]; return new(v.PosX, v.PosY, v.PosZ); }
        // Whether a triangle's winding agrees with its own shading. The copies share one shading direction.
        float Agrees(int i)
        {
            var face = System.Numerics.Vector3.Cross(At(i + 1) - At(i), At(i + 2) - At(i));
            return Enumerable.Range(i, 3).Select(k => model.Vertices[model.Indices[k]])
                .Sum(v => MathF.Sign(face.X * v.NormX + face.Y * v.NormY + face.Z * v.NormZ));
        }
        // The body itself shows which sign means the front.
        float front = MathF.Sign(Enumerable.Range(0, model.Indices.Count / 3).Sum(i => Agrees(i * 3)));
        foreach (var part in model.Batches.Where(b => model.RenderFlags[b.MaterialIndex].BlendingMode == 1).Select(b => b.SubmeshIndex).Distinct())
        {
            var sub = model.Submeshes[part]; var seen = new Dictionary<string, int>();
            for (int i = sub.IndexStart; i + 2 < sub.IndexStart + sub.IndexCount; i += 3)
            {
                string key = string.Join("|", Enumerable.Range(i, 3).Select(k => model.Vertices[model.Indices[k]])
                    .Select(v => $"{v.PosX:F4},{v.PosY:F4},{v.PosZ:F4}").Order(StringComparer.Ordinal));
                if (seen.TryAdd(key, i)) continue;
                int first = seen[key], drop = front * Agrees(first) >= front * Agrees(i) ? i : first;
                seen[key] = first + i - drop;
                model.Indices[drop + 1] = model.Indices[drop + 2] = model.Indices[drop]; folded++;
            }
        }
        return folded;
    }
}
