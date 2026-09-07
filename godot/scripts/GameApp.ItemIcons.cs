using Godot;
using System.Text.RegularExpressions;

namespace ScrollsAndSlots.M0;

public partial class GameApp
{
    private bool _itemDecorationQueued;
    private (string Id, Regex Match)[]? _itemNames;
    private Dictionary<string, string>? _exactItemNames;
    private void QueueItemDecoration()
    {
        if (_itemDecorationQueued) return;
        _itemDecorationQueued = true;
        Callable.From(DecorateItemRows).CallDeferred();
    }
    private string? ItemInText(string text)
    {
        if (_spellIcons is null || string.IsNullOrEmpty(text)) return null;
        _exactItemNames ??= _spellIcons.ItemNames().GroupBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.First().Id, StringComparer.OrdinalIgnoreCase);
        foreach (string line in text.Split('\n'))
        {
            if (_exactItemNames.TryGetValue(line.Trim(), out var exact)) return exact;
            int colon = line.IndexOf(':');
            if (colon >= 0 && _exactItemNames.TryGetValue(line[(colon + 1)..].Trim(), out exact)) return exact;
        }
        // Source equipment rows bind their own icon. Only the small authored resource vocabulary
        // needs substring matching; thousands of source names must never become UI regex scans.
        _itemNames ??= _spellIcons.ItemNames().Where(x => !x.Id.StartsWith("pieces-") && !x.Id.StartsWith("source-"))
            .SelectMany(x => new[] { (x.Id, x.Name), (x.Id, x.Id.Replace('-', ' ')), (x.Id, x.Id.StartsWith("essence-") ? x.Id[8..] + " essence" : x.Name) })
            .Concat(new[] { ("enchanting-gem", "Gems"), ("grindstone", "Grindstones"), ("enchanting-gem", "GEM"), ("grindstone", "GRIND"), ("training-tome", "Tomes") })
            .Distinct().OrderBy(x => x.Item1 == "gold").ThenByDescending(x => x.Item2.Length)
            .Select(x => (x.Item1, new Regex(@"(?<![\p{L}])" + Regex.Escape(x.Item2) + @"(?![\p{L}])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))).ToArray();
        return _itemNames.FirstOrDefault(x => x.Match.IsMatch(text)).Id;
    }
    private void ItemIcon(Button button, string id)
    {
        if (ScrollsAndSlots.Game.Core.SupplyPacks.Gear.Any(x => x.Id == id))
            id = _content.Items.Values.First(x => x.Acquisition is null && x.Slot == ScrollsAndSlots.Game.Core.GearSlot.Chest).Id;
        if (_spellIcons?.Item(id) is not { } icon) return;
        button.Icon = icon; button.ExpandIcon = true; button.IconAlignment = HorizontalAlignment.Left;
        button.AddThemeConstantOverride("icon_max_width", button is OptionButton ? 36 : (int)Math.Clamp(Math.Max(button.Size.Y, button.CustomMinimumSize.Y) - 6, 28, 60));
        button.AddThemeConstantOverride("h_separation", 10);
    }
    private void DecorateItemRows()
    {
        _itemDecorationQueued = false;
        foreach (var root in _overlay.ToArray()) Visit(root);
        void Visit(Node node)
        {
            if (!GodotObject.IsInstanceValid(node) || node.IsQueuedForDeletion()) return;
            if (node is OptionButton options)
            {
                options.AddThemeConstantOverride("icon_max_width", 36);
                options.GetPopup().AddThemeConstantOverride("icon_max_width", 36);
                for (int i = 0; i < options.ItemCount; i++)
                    if (ItemInText(options.GetItemText(i)) is { } id && _spellIcons?.Item(id) is { } icon) options.SetItemIcon(i, icon);
            }
            else if (node is Button button && button.Icon is null && ItemInText(button.Text) is { } id) ItemIcon(button, id);
            else if (node is Label label && !label.HasMeta("item_icon") && label.Size.X >= 120 && label.Size.Y >= 23 &&
                ItemInText(label.Text) is { } labelId && _spellIcons?.Item(labelId) is { } texture)
            {
                // Preserve the label node for layout/accessibility and give its icon a reserved left gutter.
                label.SetMeta("item_icon", true);
                float side = Math.Min(48, label.Size.Y - 2);
                label.Position += new Vector2(side + 8, 0); label.Size -= new Vector2(side + 8, 0);
                float iconX = -side - 8;
                if (label.HorizontalAlignment is HorizontalAlignment.Center or HorizontalAlignment.Right)
                {
                    float width = label.Text.Split('\n').Max(line => label.GetThemeFont("font").GetStringSize(line, fontSize: label.GetThemeFontSize("font_size")).X);
                    iconX += Math.Max(0, (label.Size.X - width) / (label.HorizontalAlignment == HorizontalAlignment.Center ? 2 : 1));
                }
                label.AddChild(new TextureRect { Texture = texture, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                    Position = new Vector2(iconX, (label.Size.Y-side)/2), Size = new Vector2(side,side),
                    StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, MouseFilter = MouseFilterEnum.Ignore });
            }
            foreach (Node child in node.GetChildren()) Visit(child);
        }
    }

    private void AddItemArtwork(string id, Rect2 rect)
    {
        if (_spellIcons?.Item(id) is not { } icon) return;
        AddOverlay(new TextureRect { Texture = icon, Position = rect.Position, Size = rect.Size,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = MouseFilterEnum.Ignore });
    }

    private void AddResources(Rect2 rect, IEnumerable<(string Id, string Text)> items, int fontSize = 16)
    {
        var row = new HBoxContainer { Position = rect.Position, Size = rect.Size };
        row.AddThemeConstantOverride("separation", 18);
        foreach (var item in items)
        {
            var cell = new HBoxContainer(); cell.AddThemeConstantOverride("separation", 6);
            if (_spellIcons?.Item(item.Id) is { } icon) cell.AddChild(new TextureRect { Texture = icon,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                CustomMinimumSize = new Vector2(32,32), MouseFilter = MouseFilterEnum.Ignore });
            var label = new Label { Text = item.Text, VerticalAlignment = VerticalAlignment.Center }; label.SetMeta("item_icon",true);
            label.AddThemeFontSizeOverride("font_size",fontSize); label.AddThemeColorOverride("font_color",Parchment); cell.AddChild(label); row.AddChild(cell);
        }
        AddOverlay(row);
    }
}
