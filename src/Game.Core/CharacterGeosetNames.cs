namespace ScrollsAndSlots.Game.Core;
public static class CharacterGeosetNames
{
    public static bool TryParse(string name, out int id)
    {
        id = 0; int start = name.IndexOf("Geoset_", StringComparison.Ordinal);
        if (start < 0 || start > 0 && char.IsLetterOrDigit(name[start-1])) return false;
        start += 7; int end = start;
        while (end < name.Length && char.IsAsciiDigit(name[end])) end++;
        return end > start && int.TryParse(name.AsSpan(start,end-start),out id);
    }
}
