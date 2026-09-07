using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0;

public partial class GameApp
{
    private GearSearch _gearSearch = new();
    private string? _workshopItem;
    private int _gearPage;
    private const int GearPageSize = 64;
    private readonly HashSet<string> _bulkGear = new(StringComparer.Ordinal);

    private OptionButton GearOption(Rect2 rect, IEnumerable<string> labels, int selected = 0)
    {
        var control = new OptionButton { Position = rect.Position, Size = rect.Size };
        control.AddThemeFontSizeOverride("font_size", 16);
        control.GetPopup().AddThemeFontSizeOverride("font_size", 18);
        control.GetPopup().AddThemeConstantOverride("v_separation", 14);
        foreach (string label in labels) control.AddItem(label);
        control.Selected = Math.Clamp(selected, 0, control.ItemCount - 1);
        AddOverlay(control); return control;
    }

    private void GearAction(Func<PlayerProfile> action, string message)
    {
        ProfileAction(action, message);
        BuildGearWorkshop();
    }

    private static string StatMenuName(StatKind kind) => System.Text.RegularExpressions.Regex.Replace(kind.ToString(), "([a-z])([A-Z])", "$1 $2").Replace(" Percent", " %");

    private void BuildGearWorkshop()
    {
        ClearOverlay(); BuildTopNavigation();
        AddPanel(new Rect2(24, 92, 1232, 610), new Color("#171c25fa"), new Color("#856a42"), 2, 12);
        var search = new LineEdit { Position = new Vector2(40, 108), Size = new Vector2(270, 32), Text = _gearSearch.Text, PlaceholderText = "Name or set…" };
        AddOverlay(search);
        GearSlot[] slots = GearSlots.All.ToArray();
        var slot = GearOption(new Rect2(320, 108, 160, 32), new[] { "Any slot" }.Concat(slots.Select(PrettySlot)), _gearSearch.Slot is { } s ? Array.IndexOf(slots, s) + 1 : 0);
        var set = GearOption(new Rect2(490, 108, 170, 32), new[] { "Any set" }.Concat(_content.GearSystems.Sets.Select(x => x.DisplayName)),
            _gearSearch.SetId is null ? 0 : _content.GearSystems.Sets.ToList().FindIndex(x => x.Id == _gearSearch.SetId) + 1);
        var stars = GearOption(new Rect2(670, 108, 110, 32), Enumerable.Range(1, 6).Select(x => $"{x}★ or more"), _gearSearch.MinStars - 1);
        ItemQuality[] qualities = Enum.GetValues<ItemQuality>();
        var quality = GearOption(new Rect2(790, 108, 140, 32), new[] { "Any quality" }.Concat(qualities.Select(x => x.ToString())), _gearSearch.Quality is { } q ? Array.IndexOf(qualities, q) + 1 : 0);
        StatKind[] stats = Enum.GetValues<StatKind>();
        var main = GearOption(new Rect2(40, 150, 190, 32), new[] { "Any main stat" }.Concat(stats.Select(StatMenuName)), _gearSearch.MainStat is { } m ? Array.IndexOf(stats, m) + 1 : 0);
        var sub = GearOption(new Rect2(240, 150, 190, 32), new[] { "Any substat" }.Concat(stats.Select(StatMenuName)), _gearSearch.Substat is { } u ? Array.IndexOf(stats, u) + 1 : 0);
        var owner = GearOption(new Rect2(440, 150, 220, 32), new[] { "All owners", "Backpack only", "Selected summon" }, _gearSearch.BackpackOnly ? 1 : _gearSearch.OwnerId is not null ? 2 : 0);
        var protection = new CheckButton { Position = new Vector2(675, 146), Size = new Vector2(220, 36), Text = "Unlocked only", ButtonPressed = _gearSearch.UnlockedOnly };
        AddOverlay(protection);
        AddButton("APPLY FILTERS", new Rect2(940, 108, 140, 32), () =>
        {
            _gearPage = 0;
            _gearSearch = new GearSearch { Text = search.Text.Trim(), Slot = slot.Selected == 0 ? null : slots[slot.Selected - 1],
                SetId = set.Selected == 0 ? null : _content.GearSystems.Sets[set.Selected - 1].Id, MinStars = stars.Selected + 1,
                Quality = quality.Selected == 0 ? null : qualities[quality.Selected - 1], MainStat = main.Selected == 0 ? null : stats[main.Selected - 1],
                Substat = sub.Selected == 0 ? null : stats[sub.Selected - 1], BackpackOnly = owner.Selected == 1,
                OwnerId = owner.Selected == 2 && _profile.Summons.Count > 0 ? SelectedOwned.Id : null, UnlockedOnly = protection.ButtonPressed };
            BuildGearWorkshop();
        });
        AddButton("COLLECTION", new Rect2(1090, 108, 145, 32), () => ShowView(GameView.Gear));
        AddButton("CRAFT", new Rect2(940, 150, 140, 32), BuildCraftOverlay);
        AddButton("BUYBACK", new Rect2(1090, 150, 145, 32), BuildBuybackOverlay);
        ItemInstance[] items = GearSystems.Search(_profile, _content, _gearSearch).ToArray();
        _bulkGear.RemoveWhere(id => _profile.Inventory.All(x => x.Id != id));
        AddLabel($"{items.Length} matches • {_profile.Inventory.Count}/{_content.AlphaRules.Limits.GearItems} owned", new Rect2(40, 193, 350, 24), 13, Muted);
        var scroll = new DragScrollContainer { Position = new Vector2(40, 224), Size = new Vector2(550, 390), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        var rows = new VBoxContainer { CustomMinimumSize = new Vector2(530, 0) }; scroll.AddChild(rows); AddOverlay(scroll);
        int pages = Math.Max(1, (items.Length + GearPageSize - 1) / GearPageSize);
        _gearPage = Math.Clamp(_gearPage, 0, pages - 1);
        AddButton("‹", new Rect2(395, 190, 42, 28), () => { _gearPage--; BuildGearWorkshop(); }, disabled: _gearPage == 0);
        AddLabel($"{_gearPage + 1}/{pages}", new Rect2(443, 193, 90, 24), 13, Muted);
        AddButton("›", new Rect2(543, 190, 42, 28), () => { _gearPage++; BuildGearWorkshop(); }, disabled: _gearPage == pages - 1);
        foreach (ItemInstance item in items.Skip(_gearPage * GearPageSize).Take(GearPageSize))
        {
            var row = new HBoxContainer();
            var check = new CheckBox { ButtonPressed = _bulkGear.Contains(item.Id), Disabled = item.Locked || PlayerProfileRules.EquipmentOwner(_profile, item.Id) is not null };
            check.Toggled += active => { if (active) _bulkGear.Add(item.Id); else _bulkGear.Remove(item.Id); };
            var button = new Button { Text = $"{_content.Items[item.DefinitionId].DisplayName} {Stars(item.Stars)} +{item.UpgradeLevel}\n{item.SetId ?? "No set"} • {item.Quality} • {(item.Locked ? "Locked" : "Unlocked")}",
                CustomMinimumSize = new Vector2(480, 68), Alignment = HorizontalAlignment.Left, TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis };
            _frameXmlUi?.Apply(button); button.AddThemeFontSizeOverride("font_size", 16);
            ItemIcon(button, item.DefinitionId);
            button.Pressed += () => { _workshopItem = item.Id; BuildGearWorkshop(); };
            row.AddChild(check); row.AddChild(button); rows.AddChild(row);
        }
        AddButton("SELECT MATCHES", new Rect2(40, 632, 175, 36), () => { foreach (ItemInstance item in items.Where(x => !x.Locked && PlayerProfileRules.EquipmentOwner(_profile, x.Id) is null)) _bulkGear.Add(item.Id); BuildGearWorkshop(); });
        AddButton("SELL SELECTED", new Rect2(223, 632, 175, 36), () => GearAction(() => GearSystems.SellMany(_profile, _content, _bulkGear.ToArray()), "Selected gear sold; buyback available."));
        AddButton("SALVAGE SELECTED", new Rect2(406, 632, 184, 36), () => GearAction(() => GearSystems.SellMany(_profile, _content, _bulkGear.ToArray(), true), "Selected gear salvaged into arcane dust."));
        ItemInstance? selected = items.FirstOrDefault(x => x.Id == _workshopItem) ?? items.FirstOrDefault();
        if (selected is null) { AddLabel("No matching items", new Rect2(630, 235, 570, 40), 22, Gold); return; }
        _workshopItem = selected.Id;
        string? wornBy = PlayerProfileRules.EquipmentOwner(_profile, selected.Id);
        AddItemArtwork(selected.DefinitionId, new Rect2(630, 208, 80, 80));
        AddLabel(_content.Items[selected.DefinitionId].DisplayName, new Rect2(726, 208, 479, 40), 22, Gold, bold: true).SetMeta("item_icon", true);
        GearSetDefinition? selectedSet = _content.GearSystems.Sets.FirstOrDefault(x => x.Id == selected.SetId);
        AddLabel($"{PrettySlot(selected.Slot)} • {selected.Quality} • {Stars(selected.Stars)} +{selected.UpgradeLevel}\nOwner: {(wornBy is null ? "Backpack" : ProfileActions.Unit(_profile, _content, wornBy).DisplayName)}\n{selectedSet?.DisplayName ?? "No set"} • {selectedSet?.Pieces ?? 0} pieces\n{PrettyStat(selected.MainStat)}",
            new Rect2(726, 254, 479, 115), 15, Parchment);
        var acquisition = _content.Items[selected.DefinitionId].Acquisition;
        if (acquisition?.SourceSetName is { } sourceSet)
            AddLabel($"Appearance: {sourceSet} · Inscription: {selectedSet?.ReferenceSet ?? "None"}", new Rect2(630, 353, 575, 24), 13, Gold);
        string detail = string.Join("\n", selected.Substats.Select((x, i) => $"{i + 1}. {PrettyStat(x)}" + (selected.Grinds.GetValueOrDefault(x.Kind) > 0 ? $" +{selected.Grinds[x.Kind]} grind" : "") + (selected.EnchantedSlot == i ? " • Gemmed" : "")));
        if (selected.Innate is not null) detail += "\nInnate: " + PrettyStat(selected.Innate);
        detail += "\n" + RuneEquipment.SlotDescription(selected.Slot);
        if (selected.LegacyRolls is not null) detail += "\nConverted from legacy gear; original rolls retained in save.";
        AddLabel(detail, new Rect2(630, 375, 575, 140), 14, Muted);
        AddButton(selected.Locked ? "UNLOCK" : "LOCK", new Rect2(630, 524, 170, 36), () => GearAction(() => GearSystems.Protect(_profile, _content, selected.Id, !selected.Locked), "Gear protection saved."));
        AddButton("GEM / GRIND", new Rect2(810, 524, 190, 36), () => BuildRefinementOverlay(selected.Id), disabled: selected.Locked || selected.Substats.Count == 0);
        AddButton("COMPARE / SUGGEST", new Rect2(1010, 524, 215, 36), () => BuildSuggestionOverlay(selected.Slot), disabled: _profile.Summons.Count == 0 || SelectedOwned.Location == SummonLocation.Shrine);
        AddButton("EQUIP ON SELECTED", new Rect2(630, 576, 280, 36), () => GearAction(() => PlayerProfileRules.Equip(_profile, _content, SelectedOwned.Id, selected.Id, _content.AlphaRules.Limits), "Equipment transferred."),
            disabled: _profile.Summons.Count == 0 || SelectedOwned.Location == SummonLocation.Shrine || !GearSystems.CanWear(_content, SelectedOwned, selected));
        AddButton("UNEQUIP", new Rect2(925, 576, 300, 36), () => GearAction(() => PlayerProfileRules.Unequip(_profile, _content, wornBy!, selected.Slot, _content.AlphaRules.Limits), "Item returned to backpack."), disabled: wornBy is null);
        AddLabel("Salvaging consumes gear permanently. Selling retains the latest 50 items for buyback.\nSuggestions preview gains; equipping remains your choice.", new Rect2(630, 635, 580, 43), 12, Muted);
    }

    private void BuildRefinementOverlay(string itemId)
    {
        ClearOverlay(); BuildTopNavigation();
        ItemInstance item = _profile.Inventory.Single(x => x.Id == itemId);
        AddPanel(new Rect2(140, 125, 1000, 490), new Color("#171c25fa"), Gold, 2, 12);
        AddLabel("GEMS & ENCHANTMENTS", new Rect2(180, 150, 900, 40), 25, Gold);
        AddLabel("A gem replaces one chosen substat position; later gems must use that same position.\nGrinds improve eligible existing substats to bounded ceilings and never reduce them.", new Rect2(180, 200, 900, 60), 17, Muted);
        var position = GearOption(new Rect2(180, 282, 400, 38), item.Substats.Select((x, i) => $"{i + 1}. {PrettyStat(x)}"));
        StatKind[] kinds = _content.GearRules.ForSlot(item.Slot).AllowedSubstats.ToArray();
        var kind = GearOption(new Rect2(605, 282, 440, 38), kinds.Select(x => x.ToString()));
        AddResources(new Rect2(180,350,865,35), [("enchanting-gem", $"{_profile.Materials.GetValueOrDefault("enchanting-gem")} gems"), ("grindstone", $"{_profile.Materials.GetValueOrDefault("grindstone")} grindstones")]);
        AddButton($"GEM • {_content.GearSystems.GemGoldCost} GOLD", new Rect2(180, 410, 400, 46), () => GearAction(() => GearSystems.Refine(_profile, _content, item.Id, position.Selected, kinds[kind.Selected], false), "Gem applied."));
        AddButton($"GRIND • {_content.GearSystems.GrindGoldCost} GOLD", new Rect2(605, 410, 440, 46), () => GearAction(() => GearSystems.Refine(_profile, _content, item.Id, position.Selected, item.Substats[position.Selected].Kind, true), "Grind resolved."));
        AddButton("BACK", new Rect2(180, 526, 865, 42), BuildGearWorkshop);
    }

    private void BuildCraftOverlay()
    {
        ClearOverlay(); BuildTopNavigation();
        AddPanel(new Rect2(140, 125, 1000, 490), new Color("#171c25fa"), Gold, 2, 12);
        AddLabel("ENCHANTER'S FORGE", new Rect2(180, 150, 900, 40), 25, Gold);
        if (!GearProgression.CanAcquire(_profile, _content, GearSlot.Head))
            AddLabel("Open a tier 6 chapter to unlock helmets and shoulders.", new Rect2(180, 192, 900, 26), 15, Muted);
        ItemDefinition[] patterns = GearProgression.AvailableItems(_profile, _content).OrderBy(x => x.Slot).ThenBy(x => x.DisplayName).ToArray();
        var pattern = GearOption(new Rect2(180, 225, 500, 40), patterns.Select(x => $"{x.Slot}: {x.DisplayName}"));
        var set = GearOption(new Rect2(700, 225, 345, 40), _content.GearSystems.Sets.Select(x => x.DisplayName));
        void BindPatternSet()
        {
            set.Disabled = !RuneEquipment.IsCore(patterns[pattern.Selected].Slot);
            set.TooltipText = RuneEquipment.SlotDescription(patterns[pattern.Selected].Slot);
        }
        pattern.ItemSelected += _ => BindPatternSet(); BindPatternSet();
        AddLabel("Choose appearance and inscription separately. Rolls: 4–6 stars, Rare–Legendary.", new Rect2(180,300,900,35),18,Parchment);
        AddResources(new Rect2(180,350,900,36), [("gold", $"{_content.GearSystems.CraftGoldCost:N0} gold"), ("arcane-dust", $"{_content.GearSystems.CraftDustCost} arcane dust • {_profile.Materials.GetValueOrDefault("arcane-dust"):N0} owned")]);
        AddButton("CRAFT", new Rect2(180, 440, 865, 48), () => GearAction(() => GearSystems.Craft(_profile, _content, patterns[pattern.Selected].Id, _content.GearSystems.Sets[set.Selected].Id), "Item crafted."));
        AddButton("BACK", new Rect2(180, 526, 865, 42), BuildGearWorkshop);
    }

    private void BuildBuybackOverlay()
    {
        ClearOverlay(); BuildTopNavigation();
        AddPanel(new Rect2(140, 100, 1000, 580), new Color("#171c25fa"), Gold, 2, 12);
        AddLabel("BUYBACK", new Rect2(180, 125, 900, 38), 25, Gold);
        var scroll = new DragScrollContainer { Position = new Vector2(180, 182), Size = new Vector2(865, 390), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        var rows = new VBoxContainer { CustomMinimumSize = new Vector2(840, 0) }; scroll.AddChild(rows); AddOverlay(scroll);
        foreach (SoldItem sold in _profile.Buyback.Reverse())
        {
            var button = new Button { Text = $"{_content.Items[sold.Item.DefinitionId].DisplayName} {Stars(sold.Item.Stars)} +{sold.Item.UpgradeLevel} • {sold.Price} gold", CustomMinimumSize = new Vector2(840, 42) };
            _frameXmlUi?.Apply(button); button.Pressed += () => GearAction(() => GearSystems.Buyback(_profile, _content, sold.Item.Id), "Item bought back."); rows.AddChild(button);
        }
        AddButton("BACK", new Rect2(180, 607, 865, 42), BuildGearWorkshop);
    }

    private void BuildSuggestionOverlay(GearSlot slot)
    {
        ClearOverlay(); BuildTopNavigation();
        AddPanel(new Rect2(70, 100, 1140, 580), new Color("#171c25fa"), Gold, 2, 12);
        AddLabel($"SUGGESTIONS • {PrettySlot(slot)} • {ProfileActions.Unit(_profile, _content, SelectedOwned.Id).DisplayName}", new Rect2(100, 120, 1070, 40), 22, Gold);
        StatKind[] priorities = [StatKind.AttackPower, StatKind.Speed, StatKind.HitPoints, StatKind.Defense, StatKind.Hit, StatKind.Resistance];
        string Metric(StatKind kind) => kind == StatKind.AttackPower ? "Attack incl. crit" : StatMenuName(kind);
        var priority = GearOption(new Rect2(100, 176, 360, 36), priorities.Select(Metric));
        var scroll = new DragScrollContainer { Position = new Vector2(100, 235), Size = new Vector2(1070, 350), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        var results = new VBoxContainer { CustomMinimumSize = new Vector2(1048, 0) }; scroll.AddChild(results); AddOverlay(scroll);
        void Refresh()
        {
            foreach (Node child in results.GetChildren()) { results.RemoveChild(child); child.QueueFree(); }
            foreach (GearSuggestion suggestion in GearSystems.Suggest(_profile, _content, SelectedOwned.Id, slot, priorities[priority.Selected]).Take(6))
            {
                ItemInstance item = _profile.Inventory.Single(x => x.Id == suggestion.ItemId);
                string? ownerId = PlayerProfileRules.EquipmentOwner(_profile, item.Id);
                string owner = ownerId is null ? "Backpack" : ProfileActions.Unit(_profile, _content, ownerId).DisplayName;
                string explanation = $"{Metric(priorities[priority.Selected])}: {suggestion.Score:+0.##;-0.##;0} across the selected team • {owner}";
                var row = new Button { Text = $"{_content.Items[item.DefinitionId].DisplayName} {Stars(item.Stars)} +{item.UpgradeLevel}\n{explanation}", TooltipText = explanation, CustomMinimumSize = new Vector2(1048, 68), Alignment = HorizontalAlignment.Left, TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis };
                row.AddThemeFontSizeOverride("font_size", 16); _frameXmlUi?.Apply(row);
                row.Pressed += () => { _workshopItem = item.Id; _gearSearch = new(); BuildGearWorkshop(); }; results.AddChild(row);
            }
        }
        priority.ItemSelected += _ => Refresh(); Refresh();
        AddButton("BACK", new Rect2(100, 615, 1070, 42), BuildGearWorkshop);
    }
}
