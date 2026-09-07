using System.Collections.ObjectModel;
using System.Globalization;

namespace ScrollsAndSlots.PackBuilder.Recolor;

public sealed class ElementPalette
{
    private static readonly IReadOnlyDictionary<string, uint> DefaultColors =
        new ReadOnlyDictionary<string, uint>(new Dictionary<string, uint>(StringComparer.Ordinal)
        {
            ["fire"] = 0xc6431e,
            ["water"] = 0x2264c4,
            ["earth"] = 0x6a7d2a,
            ["light"] = 0xa8862a,
            ["dark"] = 0x5b3d9c,
        });

    private ElementPalette(IReadOnlyDictionary<string, uint> colors)
    {
        Colors = colors;
    }

    public static IReadOnlyList<string> ElementNames { get; } =
        ["fire", "water", "earth", "light", "dark"];

    public IReadOnlyDictionary<string, uint> Colors { get; }

    public static ElementPalette Default { get; } = new(DefaultColors);

    public static ElementPalette FromOverrides(IReadOnlyDictionary<string, string>? colors)
    {
        if (colors is null)
        {
            return Default;
        }

        if (colors.Count != ElementNames.Count ||
            ElementNames.Any(element => !colors.ContainsKey(element)))
        {
            throw new InvalidDataException(
                "A custom palette must define exactly fire, water, earth, light, and dark.");
        }

        var parsed = new Dictionary<string, uint>(StringComparer.Ordinal);
        foreach (string element in ElementNames)
        {
            parsed.Add(element, ParseRgb(colors[element], element));
        }

        return new ElementPalette(new ReadOnlyDictionary<string, uint>(parsed));
    }

    public static string FormatRgb(uint rgb) => $"#{rgb:x6}";

    private static uint ParseRgb(string value, string element)
    {
        if (value.Length != 7 || value[0] != '#' ||
            !uint.TryParse(value.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint rgb))
        {
            throw new InvalidDataException(
                $"Palette color for '{element}' must use #rrggbb notation.");
        }

        return rgb;
    }
}
