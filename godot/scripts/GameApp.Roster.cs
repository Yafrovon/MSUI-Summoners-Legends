using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0;

public partial class GameApp
{
    private static readonly Rect2 RosterListRect = new(24, 92, 374, 605);
    private static readonly Rect2 GearPanelRect = new(786, 92, 470, 605);
    private GearSlot? _gearFilter;
    private bool _backpackOnly;
    private string _collectionQuery = "";
    private int _collectionLocation;
    private int _collectionPage;
    private const int CollectionPageSize = 32;

    private void BuildRoster()
    {
        AddPanel(RosterListRect, new Color("#171c25ed"), new Color("#856a42"), 1, 12);
        AddLabel("COLLECTION", new Rect2(44, 104, 140, 26), 16, Gold, bold: true);
        AddButton("TEAMS", new Rect2(292, 104, 90, 36), BuildTeamPresets);
        AddLabel($"{_profile.Summons.Count} owned • {_profile.Team.Count} in team", new Rect2(44, 140, 330, 22), 14, Muted);
        var query = new LineEdit { Position = new Vector2(38, 172), Size = new Vector2(184, 40), Text = _collectionQuery, PlaceholderText = "Search + Enter" };
        AddOverlay(query);
        query.TextSubmitted += text => { _collectionQuery = text; _collectionPage = 0; ShowView(GameView.Gear); };
        OptionButton location = GearOption(new Rect2(234, 172, 150, 40), ["All", "Active", "Storage", "Shrine"], _collectionLocation);
        location.ItemSelected += value => { _collectionLocation = (int)value; _collectionPage = 0; ShowView(GameView.Gear); };
        var matches = _profile.Summons.Select((owned, index) => (Owned: owned, Index: index, Member: OwnedSummonRules.Definition(_content, owned.MemberId).Member))
            .Where(x => (_collectionLocation == 0 || (int)x.Owned.Location == _collectionLocation - 1) &&
                (x.Member.DisplayName.Contains(_collectionQuery, StringComparison.OrdinalIgnoreCase) || x.Member.AwakenedName.Contains(_collectionQuery, StringComparison.OrdinalIgnoreCase) ||
                 x.Member.Element.ToString().Contains(_collectionQuery, StringComparison.OrdinalIgnoreCase))).ToArray();
        int pages = Math.Max(1, (matches.Length + CollectionPageSize - 1) / CollectionPageSize);
        _collectionPage = Math.Clamp(_collectionPage, 0, pages - 1);
        AddButton("<", new Rect2(38, 501, 48, 40), () => { _collectionPage--; ShowView(GameView.Gear); }, disabled: _collectionPage == 0);
        AddLabel($"{_collectionPage + 1}/{pages} • {matches.Length} found", new Rect2(91, 501, 235, 40), 15, Muted, align: HorizontalAlignment.Center);
        AddButton(">", new Rect2(336, 501, 48, 40), () => { _collectionPage++; ShowView(GameView.Gear); }, disabled: _collectionPage + 1 >= pages);
        var scroll = new DragScrollContainer { Position = new Vector2(38, 223), Size = new Vector2(346, 266),
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        var rows = new GridContainer { Columns = 3, CustomMinimumSize = new Vector2(328, 0) };
        rows.AddThemeConstantOverride("h_separation", 6); rows.AddThemeConstantOverride("v_separation", 8);
        scroll.AddChild(rows);
        AddOverlay(scroll);
        foreach (var entry in matches.Skip(_collectionPage * CollectionPageSize).Take(CollectionPageSize))
        {
            int index = entry.Index, selection = index;
            FamilyMember unit = entry.Member;
            OwnedSummon owned = entry.Owned;
            var row = new Button { CustomMinimumSize = new Vector2(105, 116),
                TooltipText = (owned.Awakened ? unit.AwakenedName : unit.DisplayName) + $" • Lv {owned.Level}" };
            row.AddThemeStyleboxOverride("normal", new StyleBoxFlat {
                BgColor = new Color(index == _selectedSummon ? "#5d4528" : "#191713"),
                BorderColor = index == _selectedSummon ? Gold : GameCanvas.ElementColor(unit.Element).Darkened(.2f),
                BorderWidthLeft = 2, BorderWidthRight = 2, BorderWidthTop = 2, BorderWidthBottom = 2,
                CornerRadiusTopLeft = 8, CornerRadiusTopRight = 8, CornerRadiusBottomLeft = 8, CornerRadiusBottomRight = 8 });
            if (_world?.CreatePortraitBody(ProfileActions.Unit(_profile, _content, owned.Id)) is { } portrait)
                row.AddChild(new World.SummonPortrait(portrait) { Position = new Vector2(5, 4), Size = new Vector2(95, 88) });
            var rank = new Label { Text = Stars(owned.CurrentGrade), Position = new Vector2(4, 88), Size = new Vector2(97, 24),
                HorizontalAlignment = HorizontalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
            rank.AddThemeFontSizeOverride("font_size", 16); rank.AddThemeColorOverride("font_color", Gold); row.AddChild(rank);
            var level = new Label { Text = owned.Level.ToString(), Position = new Vector2(7, 5), MouseFilter = MouseFilterEnum.Ignore };
            level.AddThemeFontSizeOverride("font_size", 19); level.AddThemeConstantOverride("outline_size", 5); row.AddChild(level);
            if (_profile.Team.Contains(owned.Id))
            {
                var team = new Label { Text = "✓", Position = new Vector2(79, 4), MouseFilter = MouseFilterEnum.Ignore };
                team.AddThemeFontSizeOverride("font_size", 22); team.AddThemeColorOverride("font_color", new Color("#83e87e")); row.AddChild(team);
            }
            row.Pressed += () => { _selectedSummon = selection; ShowView(GameView.Gear); };
            rows.AddChild(row);
        }
        if (_profile.Summons.Count == 0)
        {
            AddLabel("Your collection is empty.", new Rect2(40, 530, 230, 40), 14, Muted);
            return;
        }
        OwnedSummon selected = SelectedOwned;
        bool inTeam = _profile.Team.Contains(selected.Id);
        AddButton(inTeam ? "REMOVE FROM TEAM" : "ADD TO TEAM", new Rect2(40, 551, 342, 42),
            () => ProfileAction(() => ProfileActions.SetTeam(_profile, _content, inTeam ?
                _profile.Team.Where(x => x != selected.Id).ToArray() : [.. _profile.Team, selected.Id]), "Team saved."),
            disabled: !inTeam && (selected.Location != SummonLocation.Active || _profile.Team.Count >= _content.AlphaRules.Limits.TeamSize));
        AddButton(selected.Location == SummonLocation.Active ? "MOVE TO STORAGE" : "CLAIM / MAKE ACTIVE",
            new Rect2(40, 600, 342, 42), () => ProfileAction(() => ProfileActions.MoveSummon(_profile, _content, selected.Id,
                selected.Location == SummonLocation.Active ? SummonLocation.Storage : SummonLocation.Active), "Collection saved."), disabled: inTeam);
        AddButton(selected.Locked ? "UNLOCK" : "LOCK", new Rect2(40, 651, 165, 36),
            () => ProfileAction(() => ProfileActions.Protect(_profile, _content, selected.Id, !selected.Locked, selected.Favorite), "Protection saved."));
        AddButton(selected.Favorite ? "UNFAVORITE" : "FAVORITE", new Rect2(215, 651, 167, 36),
            () => ProfileAction(() => ProfileActions.Protect(_profile, _content, selected.Id, selected.Locked, !selected.Favorite), "Favorite saved."));
        AddButton("MAKE LEADER", new Rect2(440, 432, 190, 38),
            () => ProfileAction(() => ProfileActions.SetTeam(_profile, _content,
                [selected.Id, .. _profile.Team.Where(x => x != selected.Id)]), "Leader saved."), disabled: !inTeam);

        CombatUnitTemplate summon = ProfileActions.Unit(_profile, _content, selected.Id);
        if (!WorldActive) AddLabel("3D view needs the world packs", new Rect2(300, 380, 470, 24), 14, Muted, align: HorizontalAlignment.Center);
        AddPanel(new Rect2(410, 584, 360, 104), new Color("#171c25c8"), new Color("#856a42"), 1, 10);
        AddLabel(summon.DisplayName + (selected.Awakened ? " · Awakened" : ""), new Rect2(420, 588, 340, 40), 22, Parchment, bold: true, align: HorizontalAlignment.Center);
        AddLabel($"{Stars(selected.CurrentGrade)} Lv {selected.Level}/{OwnedSummonRules.LevelCap(selected.CurrentGrade)} • HP {summon.Stats.MaxHealth} • ATK {summon.Stats.Attack}\nDEF {summon.Stats.Defense} • SPD {summon.Stats.Speed}",
            new Rect2(420, 633, 340, 49), 14, GameCanvas.ElementColor(summon.Element), align: HorizontalAlignment.Center);
        SkillKit kit = _content.Kit(OwnedSummonRules.Definition(_content, selected.MemberId).Member.SkillKitId);
        float iconStart = 590 - (kit.Skills.Count * 56 - 8) / 2f;
        for (int i = 0; i < kit.Skills.Count; i++)
        {
            SkillDefinition skill = kit.Skills[i];
            SpellPresentationVariant variant = _content.Presentation(selected.MemberId, skill.Id);
            string tooltip = skill.DisplayName + (skill.IsPassive ? " • Passive" : $" • Cooldown {skill.CooldownTurns} turns");
            if (_spellIcons is not null)
                AddOverlay(new TextureRect { Position = new Vector2(iconStart + i * 56, 526), Size = new Vector2(48, 48),
                    Texture = _spellIcons.Get(variant), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                    StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, TooltipText = tooltip });
            else AddLabel(skill.DisplayName, new Rect2(iconStart + i * 56, 526, 48, 48), 9, Muted);
        }
        if (_content.PlayerAppearance.For(summon.Visual) is not null)
            AddButton("APPEARANCE", new Rect2(440, 478, 190, 32), () => BuildAppearanceEditor(), disabled: selected.Location == SummonLocation.Shrine);
        BuildGearPanel();
    }

    private void BuildGearPanel()
    {
        AddPanel(GearPanelRect, new Color("#171c25ed"), new Color("#856a42"), 1, 12);
        AddLabel("GEAR & BACKPACK", new Rect2(806, 104, 280, 26), 16, Gold, bold: true);
        AddButton("GEAR MANAGER", new Rect2(1090, 104, 154, 28), BuildGearWorkshop);
        OwnedSummon owner = SelectedOwned;
        Dictionary<GearSlot, string> worn = _profile.EquipmentBySummon.TryGetValue(owner.Id, out var equipment) ? equipment : [];
        GearSlot[] displayedSlots = [.. RuneEquipment.Slots, .. GearSlots.All.Where(s => !RuneEquipment.IsCore(s))];
        for (int index = 0; index < displayedSlots.Length; index++)
        {
            GearSlot slot = displayedSlots[index];
            ItemInstance? equipped = worn.TryGetValue(slot, out string? itemId) ? _inventory.First(x => x.Id == itemId) : null;
            string text = equipped is null ? $"{PrettySlot(slot)} — empty" : $"{PrettySlot(slot)} +{equipped.UpgradeLevel} {Stars(equipped.Stars)}";
            var slotButton = AddButton("", new Rect2(804 + index % 6 * 74, 142 + index / 6 * 72, 70, 68), () =>
            {
                _gearFilter = slot;
                if (equipped is not null) _selectedItem = _inventory.IndexOf(equipped);
                ShowView(GameView.Gear);
            }, accent: _gearFilter == slot);
            string? iconId = equipped?.DefinitionId ?? _content.Items.Values.FirstOrDefault(x => x.Slot == slot)?.Id;
            if (iconId is not null && _spellIcons?.Item(iconId) is { } icon)
                slotButton.AddChild(new TextureRect { Texture = icon, Position = new Vector2(13, 3), Size = new Vector2(44, 44),
                    ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                    Modulate = equipped is null ? new Color(.35f, .35f, .35f, .75f) : Colors.White, MouseFilter = MouseFilterEnum.Ignore });
            slotButton.TooltipText = text + "\n" + RuneEquipment.SlotDescription(slot) + (equipped is null ? "" : "\n" + _content.Items[equipped.DefinitionId].DisplayName);
            var slotLabel = new Label { Text = (RuneEquipment.IsCore(slot) ? RuneEquipment.RuneNumber(slot) + " " : "") + PrettySlot(slot), Position = new Vector2(2, 47), Size = new Vector2(66, 18), HorizontalAlignment = HorizontalAlignment.Center,
                TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis, MouseFilter = MouseFilterEnum.Ignore };
            slotLabel.AddThemeFontSizeOverride("font_size", 11); slotButton.AddChild(slotLabel);
        }
        var active = GearSystems.ActiveSets(_profile,_content,owner.Id);
        var activeLabel = AddLabel(string.Join(" · ",active.Select(x=>x.Set.DisplayName+" ×"+x.Count)),new Rect2(806,356,212,40),12,Gold);
        activeLabel.TooltipText = "Active inscriptions: " + string.Join(", ",active.Select(x=>x.Set.DisplayName+" ×"+x.Count)) + "\nOnly the numbered first row counts toward sets.";
        AddButton("ALL SLOTS", new Rect2(1026, 366, 102, 26), () => { _gearFilter = null; ShowView(GameView.Gear); });
        AddButton(_backpackOnly ? "BACKPACK" : "ALL OWNERS", new Rect2(1134, 366, 108, 26),
            () => { _backpackOnly = !_backpackOnly; ShowView(GameView.Gear); });
        ItemInstance[] matches = _inventory.Where(item => (_gearFilter is null || item.Slot == _gearFilter) &&
            (!_backpackOnly || PlayerProfileRules.EquipmentOwner(_profile, item.Id) is null)).ToArray();
        ItemInstance? current = _inventory.Count == 0 ? null : _inventory[Math.Clamp(_selectedItem, 0, _inventory.Count - 1)];
        ItemInstance? selected = matches.FirstOrDefault(x => x.Id == current?.Id) ?? matches.FirstOrDefault();
        if (selected is null)
        {
            AddLabel("No matching gear.\nWin campaign stages to earn equipment.", new Rect2(820, 444, 406, 80), 17, Muted);
            return;
        }
        _selectedItem = _inventory.IndexOf(selected);
        int position = Array.IndexOf(matches, selected);
        void Browse(int direction) { _selectedItem = _inventory.IndexOf(matches[(position + direction + matches.Length) % matches.Length]); ShowView(GameView.Gear); }
        AddButton("PREVIOUS", new Rect2(806, 402, 102, 30), () => Browse(-1));
        AddLabel($"{position + 1} / {matches.Length} matching", new Rect2(913, 402, 220, 30), 12, Muted, align: HorizontalAlignment.Center);
        AddButton("NEXT", new Rect2(1140, 402, 102, 30), () => Browse(1));
        string? ownerId = PlayerProfileRules.EquipmentOwner(_profile, selected.Id);
        string ownership = ownerId is null ? "Backpack" : ProfileActions.Unit(_profile, _content, ownerId).DisplayName;
        AddItemArtwork(selected.DefinitionId, new Rect2(814, 440, 64, 64));
        AddLabel(_content.Items[selected.DefinitionId].DisplayName, new Rect2(890, 440, 346, 30), 18, QualityColor(selected.Quality), bold: true).SetMeta("item_icon", true);
        AddLabel($"{selected.Quality} • {Stars(selected.Stars)} • +{selected.UpgradeLevel} • {ownership}",
            new Rect2(890, 473, 346, 26), 14, Muted);
        AddLabel(PrettyStat(selected.MainStat), new Rect2(814, 504, 422, 24), 15, Parchment, bold: true);
        AddLabel(string.Join(" • ", selected.Substats.Select(PrettyStat)), new Rect2(814, 532, 422, 42), 14, Muted);
        bool mine = ownerId == owner.Id;
        AddButton(mine ? "UNEQUIP" : ownerId is null ? "EQUIP" : "TRANSFER HERE", new Rect2(806, 581, 213, 36),
            () => ProfileAction(() => mine ? PlayerProfileRules.Unequip(_profile, _content, owner.Id, selected.Slot) :
                PlayerProfileRules.Equip(_profile, _content, owner.Id, selected.Id), "Equipment saved."),
            disabled: owner.Location == SummonLocation.Shrine);
        AddButton("SELL", new Rect2(1026, 581, 216, 36),
            () => ProfileAction(() => ProfileActions.Sell(_profile, _content, selected.Id), "Item sold."), disabled: ownerId is not null || selected.Locked);
        int next = Math.Min(selected.UpgradeLevel + 1, _content.GearRules.MaximumUpgradeLevel);
        int milestone = _content.GearRules.UpgradeMilestones.FirstOrDefault(x => x > selected.UpgradeLevel, _content.GearRules.MaximumUpgradeLevel);
        bool max = selected.UpgradeLevel == _content.GearRules.MaximumUpgradeLevel;
        long costOne = max ? 0 : ProfileActions.UpgradeCost(selected, next, _content);
        long costMilestone = max ? 0 : ProfileActions.UpgradeCost(selected, milestone, _content);
        AddButton($"+1 • {costOne} GOLD", new Rect2(806, 627, 213, 36),
            () => ProfileAction(() => ProfileActions.Upgrade(_profile, _content, selected.Id, next), "Gear upgraded."), disabled: max || _profile.Gold < costOne);
        AddButton($"TO +{milestone} • {costMilestone} GOLD", new Rect2(1026, 627, 216, 36),
            () => ProfileAction(() => ProfileActions.Upgrade(_profile, _content, selected.Id, milestone), "Gear upgraded."), disabled: max || _profile.Gold < costMilestone);
    }
}
