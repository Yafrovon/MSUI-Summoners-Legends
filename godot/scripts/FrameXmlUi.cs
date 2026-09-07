using Godot;
using ScrollsAndSlots.M0.World;

namespace ScrollsAndSlots.M0;

/// <summary>Vanilla FrameXML artwork loaded from the user's external, hash-verified asset pack.</summary>
public sealed class FrameXmlUi
{
    private readonly RegionPack _pack;
    public RegionPack Pack => _pack;
    public FontFile Font { get; }
    public Texture2D LoginArtwork(string role) => _pack.LoadTexture("textures/vanilla/ui/" + role, mipmaps: false);
    public Control LoginBackground() => new ClassicLoginBackground { Pack = _pack, Position = Vector2.Zero, Size = new Vector2(1280, 720) };
    private readonly Dictionary<string, Texture2D> _textures = new(StringComparer.Ordinal);

    private FrameXmlUi(RegionPack pack)
    {
        _pack = pack;
        Font = new FontFile { Data = pack.ReadBytes("fonts/vanilla/ui/friz") };
        foreach (string role in new[] { "action-slot", "button-up", "button-down", "button-disabled", "button-highlight", "dialog-background", "dialog-border" })
        {
            Texture2D source = pack.LoadTexture("textures/vanilla/ui/" + role, mipmaps: false);
            // GlueBasicControls / UIPanelTemplates use this rectangle, not the whole texture sheet.
            _textures[role] = role.StartsWith("button-", StringComparison.Ordinal)
                ? new AtlasTexture { Atlas = source, Region = new Rect2(0, 0, source.GetWidth() * .625f, source.GetHeight() * .6875f), FilterClip = true }
                : source;
        }
    }

    public static FrameXmlUi? Load(string path, out string? error)
    {
        RegionPack? pack = RegionPack.Open(path, out error);
        if (pack is null) return null;
        try { return new FrameXmlUi(pack); }
        catch (Exception exception) when (exception is IOException or InvalidDataException or InvalidOperationException)
        { error = exception.Message; return null; }
    }

    public StyleBoxTexture Button(string role = "button-up", bool hover = false) => new()
    {
        Texture = _textures[role], TextureMarginLeft = 12, TextureMarginRight = 12,
        TextureMarginTop = 7, TextureMarginBottom = 7,
        ContentMarginLeft = 12, ContentMarginRight = 12, ContentMarginTop = 4, ContentMarginBottom = 4,
        ModulateColor = hover ? new Color(1.2f, 1.2f, 1.2f) : Colors.White,
    };

    public void Apply(Button button)
    {
        button.AddThemeFontOverride("font", Font);
        button.AddThemeColorOverride("font_color", new Color("#ffd100"));
        button.AddThemeColorOverride("font_hover_color", Colors.White);
        button.AddThemeStyleboxOverride("normal", Button());
        button.AddThemeStyleboxOverride("hover", Button(hover: true));
        button.AddThemeStyleboxOverride("pressed", Button("button-down"));
        button.AddThemeStyleboxOverride("disabled", Button("button-disabled"));
    }

    public Texture2D ActionSlot => new AtlasTexture { Atlas = _textures["action-slot"], Region = new Rect2(12, 12, 40, 40), FilterClip = true };

    public Control Panel() => new FrameXmlPanel
    {
        Background = _textures["dialog-background"], Border = _textures["dialog-border"],
        MouseFilter = Control.MouseFilterEnum.Ignore,
    };
}

public partial class FrameXmlPanel : Control
{
    public Texture2D? Background { get; init; }
    public Texture2D? Border { get; init; }
    public override void _Ready() => Resized += QueueRedraw;

    public override void _Draw()
    {
        if (Background is null || Border is null) return;
        float edge = Mathf.Min(16, Mathf.Min(Size.X / 2, Size.Y / 2));
        DrawTextureRect(Background, new Rect2(Vector2.Zero, Size), tile: true);
        // WoW backdrop edgeFile layout: L, R, T, B, TL, TR, BL, BR in an eight-cell strip.
        float source = Border.GetWidth() / 8f;
        Rect2[] destinations =
        [
            new(0, edge, edge, Size.Y - edge * 2), new(Size.X - edge, edge, edge, Size.Y - edge * 2),
            new(edge, 0, Size.X - edge * 2, edge), new(edge, Size.Y - edge, Size.X - edge * 2, edge),
            new(0, 0, edge, edge), new(Size.X - edge, 0, edge, edge),
            new(0, Size.Y - edge, edge, edge), new(Size.X - edge, Size.Y - edge, edge, edge),
        ];
        for (int i = 0; i < destinations.Length; i++)
        {
            Rect2 d = destinations[i];
            if (i is not (2 or 3)) { DrawTextureRectRegion(Border, d, new Rect2(i * source, 0, source, Border.GetHeight())); continue; }
            // Rotate source UVs only; transpose would also swap destination dimensions.
            float u0 = i / 8f, u1 = (i + 1) / 8f;
            DrawPolygon([d.Position, new Vector2(d.End.X, d.Position.Y), d.End, new Vector2(d.Position.X, d.End.Y)],
                [Colors.White], [new Vector2(u0, 0), new Vector2(u0, 1), new Vector2(u1, 1), new Vector2(u1, 0)], Border);
        }
    }
}
