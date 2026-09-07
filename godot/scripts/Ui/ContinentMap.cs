using Godot;
using ScrollsAndSlots.M0.World;

namespace ScrollsAndSlots.M0.Ui;

/// <summary>
/// The client's world map behaviour: the continent parchment with each zone's
/// authored highlight silhouette lighting up under the cursor and staying lit
/// once chosen. Hover ownership comes from the highlight shapes themselves,
/// smallest zone first, so nested zones win over the ones around them.
/// </summary>
public partial class ContinentMap : Control
{
    private readonly Dictionary<uint, TextureRect> _highlights = new();
    private WorldMapPack.Continent? _continent;
    private IReadOnlyList<WorldMapPack.Area> _areas = Array.Empty<WorldMapPack.Area>();
    private HashSet<uint> _selectable = new();
    private uint _hovered;
    private uint _selected;
    private Vector2 _mapOrigin;
    private Vector2 _mapSize;
    private Label? _caption;

    // The parchment is warm, so the chosen zone is a deep blue that cannot
    // be mistaken for the painting; hover stays a light wash.
    private static readonly Color HoverTint = new(0.55f, 0.75f, 1f, 0.35f);
    private static readonly Color SelectedTint = new(0.25f, 0.42f, 0.78f, 0.5f);
    private static readonly Color LaterTint = new(0.75f, 0.85f, 1f, 0.3f);

    private const float FingerRadius = 30f;

    public event Action<uint>? ZoneClicked;
    public event Action<uint>? ZoneHovered;

    public uint Selected => _selected;

    public void Show(
        WorldMapPack.Continent continent,
        IEnumerable<WorldMapPack.Area> areas,
        IEnumerable<uint> selectableAreaIds,
        uint selectedAreaId)
    {
        foreach (Node child in GetChildren()) child.QueueFree();
        _highlights.Clear();
        _continent = continent;
        _areas = areas.OrderBy(a => a.ContinentRect.Size.X * a.ContinentRect.Size.Y).ToList();
        _selectable = selectableAreaIds.ToHashSet();
        _selected = selectedAreaId;
        _hovered = 0;
        MouseFilter = MouseFilterEnum.Stop;

        float scale = Mathf.Min(Size.X / continent.Texture.GetWidth(), Size.Y / continent.Texture.GetHeight());
        _mapSize = new Vector2(continent.Texture.GetWidth(), continent.Texture.GetHeight()) * scale;
        _mapOrigin = (Size - _mapSize) / 2f;

        // ExpandMode must be set before Size: until it is, a TextureRect
        // refuses to be smaller than its texture and silently keeps that size.
        AddChild(new TextureRect
        {
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.Scale,
            Texture = continent.Texture,
            Position = _mapOrigin,
            Size = _mapSize,
            MouseFilter = MouseFilterEnum.Ignore,
        });

        foreach (WorldMapPack.Area area in _areas)
        {
            if (area.Highlight is null) continue;
            var rect = new TextureRect
            {
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.Scale,
                Texture = area.Highlight,
                Position = _mapOrigin + area.ContinentRect.Position * _mapSize,
                Size = area.ContinentRect.Size * _mapSize,
                MouseFilter = MouseFilterEnum.Ignore,
                Visible = false,
            };
            AddChild(rect);
            _highlights[area.AreaId] = rect;
        }

        _caption = new Label
        {
            Position = new Vector2(16, Size.Y - 44),
            Size = new Vector2(Size.X - 32, 30),
            HorizontalAlignment = HorizontalAlignment.Left,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        _caption.AddThemeFontSizeOverride("font_size", 15);
        _caption.AddThemeColorOverride("font_color", new Color("#f3e7c5"));
        _caption.AddThemeColorOverride("font_shadow_color", new Color(0f, 0f, 0f, 0.8f));
        _caption.AddThemeConstantOverride("shadow_offset_y", 2);
        AddChild(_caption);

        RefreshHighlights();
    }

    public override void _Process(double delta)
    {
        // On a touchscreen the emulated cursor stays where the last tap left it,
        // so a polled hover would latch a zone the player is not touching.
        if (_continent is null || DisplayServer.IsTouchscreenAvailable()) return;
        uint under = AreaUnder(GetLocalMousePosition());
        if (under == _hovered) return;
        _hovered = under;
        RefreshHighlights();
        if (under != 0) ZoneHovered?.Invoke(under);
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click) return;
        uint under = AreaUnder(click.Position);
        if (under == 0) under = AreaNear(click.Position);
        if (under == 0) return;
        AcceptEvent();
        if (!_selectable.Contains(under)) return;
        _selected = under;
        RefreshHighlights();
        ZoneClicked?.Invoke(under);
    }

    /// <summary>
    /// A fingertip covers far more than the single pixel <see cref="AreaUnder"/>
    /// samples, so a tap that lands just outside a zone's silhouette still
    /// selects it. Rings are probed inside out, nearest zone wins.
    /// </summary>
    private uint AreaNear(Vector2 local)
    {
        for (float radius = 6f; radius <= FingerRadius; radius += 6f)
        {
            for (int step = 0; step < 8; step++)
            {
                float angle = Mathf.Tau * step / 8f;
                uint area = AreaUnder(local + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius);
                if (area != 0) return area;
            }
        }
        return 0;
    }

    private uint AreaUnder(Vector2 local)
    {
        if (_mapSize.X <= 0 || _mapSize.Y <= 0) return 0;
        Vector2 normalized = (local - _mapOrigin) / _mapSize;
        if (normalized.X < 0 || normalized.Y < 0 || normalized.X > 1 || normalized.Y > 1) return 0;
        foreach (WorldMapPack.Area area in _areas)
        {
            if (area.HighlightContains(normalized)) return area.AreaId;
        }
        return 0;
    }

    private void RefreshHighlights()
    {
        foreach ((uint areaId, TextureRect rect) in _highlights)
        {
            bool selected = areaId == _selected;
            bool hovered = areaId == _hovered;
            rect.Visible = selected || hovered;
            rect.Modulate = selected ? SelectedTint : _selectable.Contains(areaId) ? HoverTint : LaterTint;
        }

        if (_caption is null) return;
        WorldMapPack.Area? shown = _areas.FirstOrDefault(a => a.AreaId == (_hovered != 0 ? _hovered : _selected));
        _caption.Text = shown is null
            ? string.Empty
            : _selectable.Contains(shown.AreaId)
                ? $"{shown.Name}  •  scenario available"
                : $"{shown.Name}  •  later content";
    }
}
