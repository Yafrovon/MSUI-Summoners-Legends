using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0;

public partial class GameApp
{
    private readonly HashSet<string> _evolutionFodder = new(StringComparer.Ordinal);

    private string? _selectedPool;
    private int _shrineScroll;
    private void BuildShrine()
    {
        AddPanel(new Rect2(28, 94, 420, 594), new Color("#171c25ed"), new Color("#856a42"), 1, 12);
        AddLabel("SUMMONHENGE", new Rect2(50, 108, 370, 38), 24, Gold, bold: true);
        var pools = _content.SummoningRules.Pools;
        SummonPool selected = pools.FirstOrDefault(x => x.Id == _selectedPool) ?? pools.First();
        var scroll = new DragScrollContainer { Position = new Vector2(48, 158), Size = new Vector2(380, 390), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        var rows = new VBoxContainer { CustomMinimumSize = new Vector2(358, 0) }; rows.AddThemeConstantOverride("separation", 10);
        scroll.AddChild(rows); AddOverlay(scroll);
        scroll.SetDeferred(ScrollContainer.PropertyName.ScrollVertical, _shrineScroll);
        foreach (SummonPool pool in pools)
        {
            var choice = new Button { Text = $"{pool.DisplayName}\n{_profile.Materials.GetValueOrDefault(pool.MaterialId):N0} scrolls", CustomMinimumSize = new Vector2(358, 76),
                Modulate = pool.Id == selected.Id ? new Color("#ffe1a3") : Colors.White };
            ItemIcon(choice, pool.MaterialId);
            choice.AddThemeConstantOverride("icon_max_width", 60);
            choice.AddThemeFontSizeOverride("font_size", 19); _frameXmlUi?.Apply(choice);
            choice.Pressed += () => { _shrineScroll = scroll.ScrollVertical; _selectedPool = pool.Id; ShowView(GameView.Shrine); }; rows.AddChild(choice);
        }
        AddButton("SPECIAL SUMMONS", new Rect2(48, 565, 380, 46), BuildSpecialSummons);
        AddButton("MATERIAL MERCHANT", new Rect2(48, 622, 380, 46), () => { _accountTab = 2; ShowView(GameView.Services); });
        AddPanel(new Rect2(472, 94, 780, 594), new Color("#171c2530"), new Color("#856a42"), 1, 12);
        AddLabel(selected.DisplayName, new Rect2(502, 112, 720, 48), 28, Gold, bold: true, align: HorizontalAlignment.Center);
        int total = selected.Grades.Sum(x => x.Weight);
        AddLabel(string.Join("     ", selected.Grades.Select(x => $"{x.Grade}★  {100.0 * x.Weight / total:0.##}%")), new Rect2(502, 178, 720, 42), 19, Parchment, align: HorizontalAlignment.Center);
        AddResources(new Rect2(700,442,500,30), [(selected.MaterialId, $"{_profile.Materials.GetValueOrDefault(selected.MaterialId):N0} scrolls"), ("gold", $"{selected.GoldCost:N0} gold per summon")]);
        if (selected.HardPity > 0) AddLabel($"Pity: {_profile.PityCounters.GetValueOrDefault(selected.PityGroup!)}/{selected.HardPity}",new Rect2(700,478,500,24),14,Muted);
        string? blocked = !selected.Enabled ? "This summon is unavailable." : RepeatBlock(selected.GoldCost, selected.MaterialId, 1);
        AddButton("SUMMON", new Rect2(602, 507, 520, 48), () => RevealPoolSummon(selected.Id), accent: true, disabled: blocked is not null);
        AddLabel(blocked ?? "Summon again directly from the reveal.", new Rect2(502, 665, 720, 20), 16, Muted, align: HorizontalAlignment.Center);
        long queued = _profile.Summons.Count(x => x.Location == SummonLocation.Shrine);
        AddLabel($"{queued} waiting in shrine storage", new Rect2(502, 216, 720, 30), 16, Muted, align: HorizontalAlignment.Center);
        AddButton("COLLECTION", new Rect2(502, 565, 345, 40), () => ShowView(GameView.Gear));
        AddButton("POWER-UP / SKILLS", new Rect2(867, 565, 345, 40), BuildPowerUpOverlay, disabled: _profile.Summons.Count == 0);
        AddButton("AWAKEN / EVOLVE", new Rect2(502, 613, 345, 46), BuildTrainingOverlay, disabled: _profile.Summons.Count == 0);
        AddButton("FUSION / PIECES", new Rect2(867, 613, 345, 46), BuildFusionOverlay);
    }

    private void BuildMaterialMerchant()
    {
        ClearOverlay(); BuildTopNavigation();
        AddPanel(new Rect2(210, 100, 860, 588), new Color("#171c25f5"), new Color("#856a42"), 1, 12);
        AddLabel("MATERIAL MERCHANT", new Rect2(240, 116, 530, 42), 24, Gold, bold: true);
        AddButton("BACK TO SHRINE", new Rect2(810, 116, 230, 42), () => ShowView(GameView.Shrine));
        var scroll = new DragScrollContainer { Position = new Vector2(240, 180), Size = new Vector2(800, 480), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        var rows = new VBoxContainer { CustomMinimumSize = new Vector2(778, 0) }; rows.AddThemeConstantOverride("separation", 12); scroll.AddChild(rows); AddOverlay(scroll);
        foreach (MaterialOffer offer in _content.SummoningRules.Offers)
        {
            var purchase = new Button { Text = $"{offer.DisplayName} • {offer.GoldCost:N0} gold\nOwned: {_profile.Materials.GetValueOrDefault(offer.MaterialId):N0}", CustomMinimumSize = new Vector2(778, 68), Disabled = _profile.Gold < offer.GoldCost };
            ItemIcon(purchase, offer.MaterialId); purchase.AddThemeFontSizeOverride("font_size", 19); _frameXmlUi?.Apply(purchase);
            purchase.Pressed += () => { ProfileAction(() => SummoningActions.BuyMaterial(_profile, _content, offer.Id), "Materials purchased."); BuildMaterialMerchant(); }; rows.AddChild(purchase);
        }
    }

    private void BuildTrainingOverlay()
    {
        ClearOverlay();
        BuildTopNavigation();
        OwnedSummon selected = SelectedOwned;
        FamilyMember member = OwnedSummonRules.Definition(_content, selected.MemberId).Member;
        AddPanel(new Rect2(54, 100, 1170, 562), new Color("#171c25fa"), new Color("#856a42"), 2, 12);
        AddLabel(ProfileActions.Unit(_profile, _content, selected.Id).DisplayName, new Rect2(80, 115, 700, 40), 26, Gold, bold: true);
        AddLabel($"{Stars(selected.CurrentGrade)} • Lv {selected.Level} • {selected.Location}", new Rect2(80, 158, 650, 30), 16, Muted);
        var cost = SummoningActions.AwakeningCost(_content, selected);
        AddLabel($"AWAKEN AS {member.AwakenedName}", new Rect2(80,210,640,28),18,Parchment);
        AddResources(new Rect2(80,249,640,30), [("gold", $"{cost.Gold:N0} gold"), ("essence-common", $"{cost.CommonCount} common essence"), (cost.ElementEssence, $"{cost.ElementCount} {member.Element} essence")],15);
        AddButton(selected.Awakened ? "ALREADY AWAKENED" : "AWAKEN", new Rect2(80, 300, 640, 48),
            () => ProfileAction(() => SummoningActions.Awaken(_profile, _content, selected.Id), $"Awakened as {member.AwakenedName}."),
            disabled: !_content.Training.Awakenings.ContainsKey(selected.MemberId) || selected.Awakened || selected.Location == SummonLocation.Shrine || _profile.Gold < cost.Gold ||
                _profile.Materials.GetValueOrDefault("essence-common") < cost.CommonCount || _profile.Materials.GetValueOrDefault(cost.ElementEssence) < cost.ElementCount);
        AddLabel("Evolution preserves the current level.\nSelect distinct, unprotected same-grade fodder.\nFodder equipment returns to your backpack.", new Rect2(80, 376, 640, 84), 17, Muted);
        _evolutionFodder.RemoveWhere(id => !_profile.Summons.Any(x => x.Id == id && x.CurrentGrade == selected.CurrentGrade && SummonTraining.Consumable(_profile, x, selected.Id)));
        long evolutionCost = selected.CurrentGrade < 6 ? _content.AlphaRules.EvolutionGoldByGrade[selected.CurrentGrade - 1] : 0;
        AddButton($"EVOLVE • {evolutionCost} GOLD", new Rect2(80, 499, 640, 50),
            () => ProfileAction(() => ProfileActions.Evolve(_profile, _content, selected.Id, _evolutionFodder.ToArray()), "Summon evolved."),
            disabled: selected.CurrentGrade == 6 || _evolutionFodder.Count != selected.CurrentGrade || _profile.Gold < evolutionCost || selected.Location == SummonLocation.Shrine);
        AddButton("BACK TO SHRINE", new Rect2(80, 579, 640, 42), () => ShowView(GameView.Shrine));
        var scroll = new DragScrollContainer { Position = new Vector2(754, 150), Size = new Vector2(442, 470), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        var rows = new VBoxContainer { CustomMinimumSize = new Vector2(420, 0) };
        scroll.AddChild(rows); AddOverlay(scroll);
        scroll.SetDeferred(ScrollContainer.PropertyName.ScrollVertical, _shrineScroll);
        foreach (OwnedSummon fodder in _profile.Summons.Where(x => x.Id != selected.Id && x.CurrentGrade == selected.CurrentGrade &&
            !x.Locked && !x.Favorite && x.Location != SummonLocation.Shrine && !_profile.Team.Contains(x.Id)))
        {
            var row = new CheckButton { Text = $"{ProfileActions.Unit(_profile, _content, fodder.Id).DisplayName} Lv {fodder.Level}", ButtonPressed = _evolutionFodder.Contains(fodder.Id), CustomMinimumSize = new Vector2(420, 44), TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis };
            row.AddThemeFontSizeOverride("font_size", 17);
            row.Toggled += active => { if (active) _evolutionFodder.Add(fodder.Id); else _evolutionFodder.Remove(fodder.Id); BuildTrainingOverlay(); };
            rows.AddChild(row);
        }
    }
}
