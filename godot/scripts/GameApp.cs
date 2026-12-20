using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0;

public enum GameView
{
    Start,
    Hub,
    Campaign,
    Battle,
    Gear,
}

/// <summary>
/// Thin Godot presentation shell. Campaign, combat, drops and upgrades come from Game.Core/content.
/// The painted world is original placeholder art, so the game is usable without a proprietary pack.
/// </summary>
public partial class GameApp : Control
{
    private static readonly Color Ink = new("#171b24");
    private static readonly Color Parchment = new("#f3e7c5");
    private static readonly Color Gold = new("#e3ad54");
    private static readonly Color Muted = new("#a9a89e");

    private readonly List<Control> _overlay = [];
    private readonly List<ItemInstance> _inventory = [];
    private GameCanvas _canvas = null!;
    private GameContent _content = null!;
    private ZoneDefinition _zone = null!;
    private GameView _view;
    private GameDifficulty _difficulty = GameDifficulty.Normal;
    private int _selectedStage = 1;
    private int _selectedSummon;
    private int _selectedItem;
    private BattleResult? _battle;
    private ItemInstance? _reward;
    private string? _capturePath;
    private string? _fatalError;

    public override void _Ready()
    {
        SetProcess(true);
        DisplayServer.WindowSetTitle("MSUI: Summoner's Legends — Northshire Prototype");
        _canvas = new GameCanvas
        {
            Name = "PaintedWorld",
            MouseFilter = MouseFilterEnum.Pass,
        };
        _canvas.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _canvas.HubClick += OnHubClick;
        AddChild(_canvas);

        string[] arguments = OS.GetCmdlineUserArgs();
        _capturePath = ReadArgument(arguments, "--capture-game");
        if (_capturePath is not null && !Path.IsPathFullyQualified(_capturePath))
        {
            _fatalError = "--capture-game requires an absolute PNG path.";
        }

        try
        {
            string contentRoot = ResolveContentRoot(arguments);
            _content = GameContentLoader.Load(contentRoot);
            _zone = _content.Zone("elwynn-northshire");
            BuildDemoInventory();
        }
        catch (Exception exception) when (exception is IOException or InvalidDataException or InvalidOperationException)
        {
            _fatalError = $"GAME CONTENT REJECTED\n{exception.Message}";
        }

        _difficulty = ParseDifficulty(ReadArgument(arguments, "--difficulty"));
        if (int.TryParse(ReadArgument(arguments, "--stage"), out int stage) && stage is >= 1 and <= 18)
            _selectedStage = stage;

        string requestedView = ReadArgument(arguments, "--screen") ?? "start";
        ShowView(ParseView(requestedView), runBattle: requestedView.Equals("battle", StringComparison.OrdinalIgnoreCase));

        if (_capturePath is not null)
            CaptureWhenSettled(_capturePath);
    }

    private void BuildDemoInventory()
    {
        _inventory.Clear();
        for (int stageNumber = 1; stageNumber <= 17; stageNumber++)
        {
            StageDefinition stage = _zone.Stages.Single(x => x.Number == stageNumber);
            ItemInstance item = LootGenerator.RollStageDrop(
                _content, _zone, stage, GameDifficulty.Normal, (ulong)(73_000 + stageNumber * 131));
            if (stageNumber == 1)
            {
                for (ulong seed = 1; item.Quality != ItemQuality.Common && seed < 500; seed++)
                    item = LootGenerator.RollStageDrop(_content, _zone, stage, GameDifficulty.Normal, seed);
                item = ItemUpgrader.UpgradeTo(item, _content.GearRules.MaximumUpgradeLevel, _content.GearRules);
            }
            _inventory.Add(item);
        }
    }

    private void ShowView(GameView view, bool runBattle = false)
    {
        _view = view;
        ClearOverlay();
        _canvas.View = view;
        _canvas.SelectedSummon = _selectedSummon;
        _canvas.StageNumber = _selectedStage;
        _canvas.Difficulty = _difficulty;
        if (_fatalError is not null)
        {
            BuildFatalError();
            _canvas.QueueRedraw();
            return;
        }

        if (view != GameView.Start) BuildTopNavigation();
        switch (view)
        {
            case GameView.Start: BuildStart(); break;
            case GameView.Hub: BuildHub(); break;
            case GameView.Campaign: BuildCampaign(); break;
            case GameView.Battle:
                if (runBattle || _battle is null) ResolveBattle();
                BuildBattle();
                break;
            case GameView.Gear: BuildGear(); break;
        }
        _canvas.QueueRedraw();
    }

    private void BuildStart()
    {
        AddLabel("MSUI: Summoner's Legends", new Rect2(70, 80, 860, 80), 48, Parchment, bold: true);
        AddLabel("THE NORTHSHIRE CHRONICLE", new Rect2(75, 146, 500, 34), 17, Gold, bold: true);
        AddLabel("A summons RPG in a living Azeroth-inspired world", new Rect2(75, 186, 550, 34), 20, new Color("#d7d2c3"));

        PanelContainer card = AddPanel(new Rect2(70, 380, 510, 265), new Color("#151922e8"), new Color("#b98b47"), 2, 14);
        AddLabel("Your foothold begins here", new Rect2(102, 410, 430, 35), 24, Parchment, bold: true);
        AddLabel("Gather five elemental summons, move through your\nNorthshire refuge, then push from Normal into Hard.",
            new Rect2(102, 458, 445, 64), 15, new Color("#c8c7c1"));
        AddButton("ENTER NORTHSHIRE", new Rect2(102, 548, 270, 58), () => ShowView(GameView.Hub), accent: true);
        AddLabel("DESKTOP FIRST\nDATA-DRIVEN PROTOTYPE", new Rect2(390, 553, 160, 51), 10, Muted,
            align: HorizontalAlignment.Center);
        card.MoveToFront();
        foreach (Control control in _overlay.Where(x => x != card)) control.MoveToFront();

        AddLabel("v0.1 playable slice", new Rect2(1090, 672, 150, 22), 12, new Color("#dbd5c4"));
    }

    private void BuildTopNavigation()
    {
        AddPanel(new Rect2(0, 0, 1280, 76), new Color("#121720f4"), new Color("#8e6e3d"), 1, 0);
        AddLabel("MSUI: Summoner's Legends", new Rect2(30, 17, 245, 38), 16, Parchment, bold: true);
        AddLabel("NORTHSHIRE", new Rect2(282, 23, 72, 26), 10, Gold, bold: true);
        AddNav("HUB", 365, GameView.Hub);
        AddNav("CAMPAIGN", 485, GameView.Campaign);
        AddNav("ROSTER / GEAR", 645, GameView.Gear);
        AddButton("ASSET LAB", new Rect2(1080, 17, 165, 42), OpenAssetLab, ghost: true);
    }

    private void AddNav(string label, float x, GameView target)
    {
        bool active = _view == target || (target == GameView.Campaign && _view == GameView.Battle);
        AddButton(label, new Rect2(x, 17, target == GameView.Gear ? 170 : 130, 42), () => ShowView(target),
            accent: active, ghost: !active);
    }

    private void BuildHub()
    {
        AddLabel("NORTHSHIRE REFUGE", new Rect2(36, 96, 500, 46), 31, new Color("#fff6df"), bold: true);
        AddLabel("Click a summon, then click the grass to move them", new Rect2(38, 137, 510, 28), 15, new Color("#eee5cd"));

        AddPanel(new Rect2(947, 96, 305, 588), new Color("#171c25ed"), new Color("#b48a4b"), 1, 12);
        CombatUnitTemplate summon = _content.StarterTeam[_selectedSummon];
        Color element = GameCanvas.ElementColor(summon.Element);
        AddLabel("SELECTED SUMMON", new Rect2(978, 125, 240, 24), 12, Gold, bold: true);
        AddLabel(summon.DisplayName, new Rect2(978, 154, 245, 36), 22, Parchment, bold: true);
        AddLabel(summon.Element.ToString().ToUpperInvariant(), new Rect2(978, 195, 170, 28), 15, element, bold: true);
        AddLabel($"HP  {summon.Stats.MaxHealth}\nATK {summon.Stats.Attack}\nDEF {summon.Stats.Defense}\nSPD {summon.Stats.Speed}",
            new Rect2(978, 242, 245, 118), 16, new Color("#d4d3cb"));
        AddPanel(new Rect2(973, 376, 253, 85), new Color("#202734"), new Color("#566273"), 1, 8);
        AddLabel("HUMAN MODEL", new Rect2(991, 390, 210, 18), 11, Muted, bold: true);
        AddLabel("Natural skin & hair\nElement colors armor only", new Rect2(991, 413, 215, 42), 14, new Color("#f0eadb"));
        AddButton("OPEN CAMPAIGN", new Rect2(978, 493, 245, 51), () => ShowView(GameView.Campaign), accent: true);
        AddButton("MANAGE GEAR", new Rect2(978, 557, 245, 51), () => ShowView(GameView.Gear));
        AddLabel("Prototype hub boundary", new Rect2(1010, 642, 190, 22), 12, Muted);
    }

    private void BuildCampaign()
    {
        AddLabel(_zone.DisplayName.ToUpperInvariant(), new Rect2(42, 93, 460, 40), 29, Parchment, bold: true);
        AddLabel("18-stage scenario  •  three waves per gear stage  •  named boss finale",
            new Rect2(44, 134, 670, 28), 15, Muted);
        AddDifficultyButton(GameDifficulty.Normal, 735);
        AddDifficultyButton(GameDifficulty.Hard, 850);
        AddButton("HELL — LATER", new Rect2(965, 103, 140, 42), () => { }, ghost: true, disabled: true);

        for (int index = 0; index < _zone.Stages.Count; index++)
        {
            StageDefinition stage = _zone.Stages[index];
            int column = index % 6;
            int row = index / 6;
            float x = 42 + column * 151;
            float y = 188 + row * 143;
            string label = stage.Kind == StageKind.Boss
                ? $"18  •  BOSS\n{BossName(stage).ToUpperInvariant()}"
                : $"{stage.Number:00}\n{PrettySlot(stage.TargetSlot!.Value)}";
            int stageNumber = stage.Number;
            AddButton(label, new Rect2(x, y, 133, 91), () =>
            {
                _selectedStage = stageNumber;
                ShowView(GameView.Campaign);
            }, accent: _selectedStage == stage.Number,
               danger: stage.Kind == StageKind.Boss && _selectedStage != stage.Number);
            AddLabel(stage.Kind == StageKind.Boss ? "1 boss wave" : "3 waves",
                new Rect2(x, y + 96, 133, 20), 11, stage.Kind == StageKind.Boss ? new Color("#e58a69") : Muted,
                align: HorizontalAlignment.Center);
        }

        StageDefinition selected = _zone.Stages.Single(x => x.Number == _selectedStage);
        AddPanel(new Rect2(960, 176, 292, 505), new Color("#171c25ed"), new Color("#a17a43"), 1, 12);
        AddLabel(selected.Kind == StageKind.Boss ? "NAMED ZONE BOSS" : "SELECTED STAGE",
            new Rect2(988, 203, 235, 22), 12, selected.Kind == StageKind.Boss ? new Color("#ef9672") : Gold, bold: true);
        AddLabel(selected.Kind == StageKind.Boss ? $"18 — {BossName(selected).ToUpperInvariant()}" : $"{selected.Number:00} — {PrettySlot(selected.TargetSlot!.Value)}",
            new Rect2(988, 235, 235, 38), 22, Parchment, bold: true);
        AddLabel(selected.Kind == StageKind.Boss
                ? "One boss wave\nBroad two-per-slot loot pool"
                : "Three combat waves\nTargeted gear-slot drop",
            new Rect2(988, 290, 235, 62), 15, new Color("#d2d0c6"));
        AddLabel($"MODE\n{_difficulty.ToString().ToUpperInvariant()}", new Rect2(988, 372, 105, 54), 12, Muted, bold: true);
        string lootBand = selected.Kind == StageKind.Boss && _difficulty == GameDifficulty.Normal
            ? "GREEN+\nrare BLUE"
            : _difficulty == GameDifficulty.Normal ? "mostly WHITE\nsome GREEN" : "stronger rolls";
        AddLabel($"DROP BAND\n{lootBand}", new Rect2(1110, 372, 116, 68), 12, Muted, bold: true);
        AddButton(selected.Kind == StageKind.Boss ? $"CHALLENGE {BossName(selected).ToUpperInvariant()}" : "BEGIN 3 WAVES",
            new Rect2(988, 478, 236, 56), () => ShowView(GameView.Battle, runBattle: true), accent: true);
        AddLabel("Stage 1–17 map exactly to the\n17 paper-doll gear slots.", new Rect2(988, 561, 238, 48), 13, Muted);
        AddLabel(_difficulty == GameDifficulty.Hard ? "Hard preview enabled" : "Clear Normal → unlock Hard",
            new Rect2(988, 632, 238, 21), 12, Gold);
    }

    private void AddDifficultyButton(GameDifficulty difficulty, float x)
    {
        AddButton(difficulty.ToString().ToUpperInvariant(), new Rect2(x, 103, 105, 42), () =>
        {
            _difficulty = difficulty;
            ShowView(GameView.Campaign);
        }, accent: _difficulty == difficulty, ghost: _difficulty != difficulty);
    }

    private void ResolveBattle()
    {
        StageDefinition stage = _zone.Stages.Single(x => x.Number == _selectedStage);
        ulong seed = 2_026_090_400UL + (ulong)_selectedStage * 97UL + (ulong)_difficulty * 10_003UL;
        _battle = StageCombatSimulator.Simulate(_content.StarterTeam, stage, _content.Difficulty(_difficulty), seed);
        _reward = _battle.Victory
            ? LootGenerator.RollStageDrop(_content, _zone, stage, _difficulty, seed)
            : null;
        if (_reward is not null && _inventory.All(x => x.Id != _reward.Id)) _inventory.Add(_reward);
    }

    private void BuildBattle()
    {
        StageDefinition stage = _zone.Stages.Single(x => x.Number == _selectedStage);
        AddLabel(stage.Kind == StageKind.Boss ? $"{BossName(stage).ToUpperInvariant()} — BOSS WAVE" : $"STAGE {stage.Number:00} — {PrettySlot(stage.TargetSlot!.Value)}",
            new Rect2(35, 96, 560, 38), 27, Parchment, bold: true);
        AddLabel($"{_difficulty.ToString().ToUpperInvariant()}  •  deterministic combat seed {_battle!.Seed}",
            new Rect2(37, 136, 560, 25), 13, Muted);

        int waveCount = stage.WaveCount;
        for (int wave = 1; wave <= waveCount; wave++)
        {
            Color color = wave <= _battle.WavesCleared ? new Color("#71c983") : new Color("#4b5360");
            AddLabel(stage.Kind == StageKind.Boss ? "BOSS WAVE  ✓" : $"WAVE {wave}  ✓",
                new Rect2(460 + (wave - 1) * 125, 103, 116, 26), 13, color, bold: true, align: HorizontalAlignment.Center);
        }

        AddPanel(new Rect2(886, 103, 350, 567), new Color("#171c25f2"), new Color("#b58b4c"), 1, 12);
        AddLabel(_battle.Victory ? "VICTORY" : "DEFEAT", new Rect2(917, 132, 286, 42), 31,
            _battle.Victory ? new Color("#81d68c") : new Color("#dc715f"), bold: true, align: HorizontalAlignment.Center);
        AddLabel($"{_battle.WavesCleared}/{waveCount} waves  •  {_battle.Turns} turns",
            new Rect2(917, 178, 286, 25), 14, Muted, align: HorizontalAlignment.Center);

        if (_reward is not null)
        {
            ItemDefinition definition = _content.Items[_reward.DefinitionId];
            Color quality = QualityColor(_reward.Quality);
            AddLabel("REWARD", new Rect2(916, 234, 287, 22), 12, Gold, bold: true, align: HorizontalAlignment.Center);
            AddPanel(new Rect2(916, 267, 287, 260), new Color("#202631"), quality, 2, 9);
            AddLabel(_reward.Quality.ToString().ToUpperInvariant(), new Rect2(936, 284, 245, 24), 12, quality, bold: true);
            AddLabel(definition.DisplayName, new Rect2(936, 316, 245, 52), 19, Parchment, bold: true);
            AddLabel($"{Stars(_reward.Stars)}  •  {PrettySlot(_reward.Slot)}\n{PrettyStat(_reward.MainStat)}",
                new Rect2(936, 377, 245, 58), 15, new Color("#e0dccf"));
            string substats = _reward.Substats.Count == 0
                ? $"No starting substats\n(Common gains them at {Milestones()})"
                : string.Join("\n", _reward.Substats.Select(PrettyStat));
            AddLabel(substats, new Rect2(936, 444, 245, 70), 12, Muted);
        }
        AddButton("CLAIM & VIEW GEAR", new Rect2(916, 552, 287, 52), () => ShowView(GameView.Gear), accent: true);
        AddButton("BACK TO CAMPAIGN", new Rect2(916, 614, 287, 38), () => ShowView(GameView.Campaign), ghost: true);
    }

    private void BuildGear()
    {
        AddLabel("ROSTER / GEAR", new Rect2(36, 94, 360, 40), 29, Parchment, bold: true);
        AddLabel("17 paper-doll slots  •  wearer element controls armor color", new Rect2(38, 135, 570, 24), 14, Muted);

        AddPanel(new Rect2(30, 176, 310, 500), new Color("#171c2555"), new Color("#856a42"), 1, 12);
        CombatUnitTemplate summon = _content.StarterTeam[_selectedSummon];
        AddLabel(summon.DisplayName, new Rect2(55, 199, 260, 32), 20, Parchment, bold: true, align: HorizontalAlignment.Center);
        AddLabel($"{summon.Element.ToString().ToUpperInvariant()} ARMOR", new Rect2(55, 235, 260, 22), 13,
            GameCanvas.ElementColor(summon.Element), bold: true, align: HorizontalAlignment.Center);
        AddLabel("Natural human skin / hair", new Rect2(55, 472, 260, 22), 12, Muted, align: HorizontalAlignment.Center);
        for (int index = 0; index < _content.StarterTeam.Count; index++)
        {
            int summonIndex = index;
            AddButton(_content.StarterTeam[index].Element.ToString()[..1],
                new Rect2(52 + index * 53, 508, 43, 38), () =>
                {
                    _selectedSummon = summonIndex;
                    ShowView(GameView.Gear);
                }, accent: _selectedSummon == index);
        }
        AddLabel("Armor adopts the selected wearer's type.\nItems never recolor the human model.",
            new Rect2(55, 565, 260, 55), 13, new Color("#d8d4c8"), align: HorizontalAlignment.Center);

        for (int index = 0; index < GearSlots.All.Count; index++)
        {
            int itemIndex = index;
            int column = index % 2;
            int row = index / 2;
            float x = 363 + column * 206;
            float y = 176 + row * 55;
            ItemInstance item = _inventory.FirstOrDefault(x => x.Slot == GearSlots.All[index]) ?? _inventory[0];
            string level = item.UpgradeLevel > 0 ? $"+{item.UpgradeLevel}" : "+0";
            AddButton($"{PrettySlot(GearSlots.All[index])}\n{item.Quality} {level}", new Rect2(x, y, 190, 47), () =>
            {
                _selectedItem = _inventory.IndexOf(item);
                ShowView(GameView.Gear);
            }, accent: _inventory[_selectedItem].Id == item.Id);
        }

        ItemInstance selected = _inventory[Math.Clamp(_selectedItem, 0, _inventory.Count - 1)];
        ItemDefinition definition = _content.Items[selected.DefinitionId];
        Color selectedQuality = QualityColor(selected.Quality);
        AddPanel(new Rect2(782, 176, 470, 500), new Color("#171c25f2"), selectedQuality, 2, 12);
        AddLabel($"{selected.Quality.ToString().ToUpperInvariant()}  •  {Stars(selected.Stars)}",
            new Rect2(815, 207, 400, 24), 13, selectedQuality, bold: true);
        AddLabel(definition.DisplayName, new Rect2(815, 243, 400, 55), 23, Parchment, bold: true);
        AddLabel($"{PrettySlot(selected.Slot)}   +{selected.UpgradeLevel} / +{_content.GearRules.MaximumUpgradeLevel}",
            new Rect2(815, 308, 400, 29), 16, new Color("#ded8c9"));
        AddLabel("MAIN STAT", new Rect2(815, 363, 150, 20), 11, Gold, bold: true);
        AddLabel(PrettyStat(selected.MainStat), new Rect2(815, 388, 370, 27), 18, Parchment, bold: true);
        AddLabel("SUBSTATS", new Rect2(815, 438, 150, 20), 11, Gold, bold: true);
        string selectedSubs = selected.Substats.Count == 0
            ? "No starting substats"
            : string.Join("   •   ", selected.Substats.Select(PrettyStat));
        AddLabel(selectedSubs, new Rect2(815, 465, 395, 60), 14, new Color("#d4d1c8"));
        AddPanel(new Rect2(810, 548, 414, 90), new Color("#242a34"), new Color("#626b76"), 1, 8);
        AddLabel($"ALL QUALITY TIERS UPGRADE TO +{_content.GearRules.MaximumUpgradeLevel}", new Rect2(830, 562, 375, 22), 13, new Color("#e9c575"), bold: true);
        AddLabel($"White/Common gear gains a substat at {Milestones()}.\nIf {_content.GearRules.MaximumSubstats} exist, the milestone improves one instead.",
            new Rect2(830, 589, 375, 44), 12, new Color("#d8d5cb"));
    }

    private void BuildFatalError()
    {
        AddPanel(new Rect2(190, 190, 900, 310), new Color("#21181bed"), new Color("#d46c61"), 2, 12);
        AddLabel("THE GAME COULD NOT START", new Rect2(230, 225, 820, 45), 29, new Color("#ef9b8e"), bold: true,
            align: HorizontalAlignment.Center);
        AddLabel(_fatalError!, new Rect2(235, 300, 810, 120), 16, Parchment, align: HorizontalAlignment.Center);
        AddLabel("No game rules are guessed when authoritative content fails validation.",
            new Rect2(235, 440, 810, 25), 13, Muted, align: HorizontalAlignment.Center);
    }

    private void OnHubClick(Vector2 point)
    {
        if (_view != GameView.Hub || point.X > 930 || point.Y < 76) return;
        int hit = _canvas.FindSummonAt(point);
        if (hit >= 0)
        {
            _selectedSummon = hit;
            ShowView(GameView.Hub);
            return;
        }
        _canvas.MoveSelected(point);
    }

    private void OpenAssetLab() => GetTree().ChangeSceneToFile("res://scenes/M0.tscn");

    private PanelContainer AddPanel(Rect2 rect, Color fill, Color border, int borderWidth, int radius)
    {
        var style = new StyleBoxFlat
        {
            BgColor = fill,
            BorderColor = border,
            BorderWidthLeft = borderWidth,
            BorderWidthTop = borderWidth,
            BorderWidthRight = borderWidth,
            BorderWidthBottom = borderWidth,
            CornerRadiusTopLeft = radius,
            CornerRadiusTopRight = radius,
            CornerRadiusBottomLeft = radius,
            CornerRadiusBottomRight = radius,
        };
        var panel = new PanelContainer { Position = rect.Position, Size = rect.Size, MouseFilter = MouseFilterEnum.Ignore };
        panel.AddThemeStyleboxOverride("panel", style);
        AddOverlay(panel);
        return panel;
    }

    private Label AddLabel(string text, Rect2 rect, int size, Color color, bool bold = false,
        HorizontalAlignment align = HorizontalAlignment.Left)
    {
        var label = new Label
        {
            Text = text,
            Position = rect.Position,
            Size = rect.Size,
            HorizontalAlignment = align,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
        };
        label.AddThemeFontSizeOverride("font_size", size);
        label.AddThemeColorOverride("font_color", color);
        if (bold) label.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.6f));
        label.AddThemeConstantOverride("shadow_offset_x", bold ? 1 : 0);
        label.AddThemeConstantOverride("shadow_offset_y", bold ? 2 : 0);
        AddOverlay(label);
        return label;
    }

    private Button AddButton(string text, Rect2 rect, Action action, bool accent = false, bool ghost = false,
        bool danger = false, bool disabled = false)
    {
        Color fill = danger ? new Color("#542d2c") : accent ? new Color("#9b6b2e") : ghost ? new Color("#212832b8") : new Color("#29313d");
        Color border = danger ? new Color("#c76d55") : accent ? new Color("#e0b569") : new Color("#596575");
        var button = new Button
        {
            Text = text,
            Position = rect.Position,
            Size = rect.Size,
            Disabled = disabled,
            FocusMode = FocusModeEnum.None,
        };
        button.AddThemeFontSizeOverride("font_size", rect.Size.Y > 70 ? 14 : 13);
        button.AddThemeColorOverride("font_color", disabled ? new Color("#757b83") : Parchment);
        button.AddThemeColorOverride("font_hover_color", Colors.White);
        button.AddThemeStyleboxOverride("normal", ButtonStyle(fill, border));
        button.AddThemeStyleboxOverride("hover", ButtonStyle(fill.Lightened(0.12f), border.Lightened(0.15f)));
        button.AddThemeStyleboxOverride("pressed", ButtonStyle(fill.Darkened(0.12f), Gold));
        button.AddThemeStyleboxOverride("disabled", ButtonStyle(new Color("#20242b"), new Color("#3c424b")));
        button.Pressed += action;
        AddOverlay(button);
        return button;
    }

    private static StyleBoxFlat ButtonStyle(Color fill, Color border) => new()
    {
        BgColor = fill,
        BorderColor = border,
        BorderWidthLeft = 1,
        BorderWidthTop = 1,
        BorderWidthRight = 1,
        BorderWidthBottom = 1,
        CornerRadiusTopLeft = 7,
        CornerRadiusTopRight = 7,
        CornerRadiusBottomLeft = 7,
        CornerRadiusBottomRight = 7,
        ContentMarginLeft = 9,
        ContentMarginRight = 9,
        ContentMarginTop = 5,
        ContentMarginBottom = 5,
    };

    private void AddOverlay(Control control)
    {
        AddChild(control);
        _overlay.Add(control);
    }

    private void ClearOverlay()
    {
        foreach (Control control in _overlay)
        {
            RemoveChild(control);
            control.QueueFree();
        }
        _overlay.Clear();
    }

    private async void CaptureWhenSettled(string path)
    {
        for (int frame = 0; frame < 12; frame++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        try
        {
            string? directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(directory)) Directory.CreateDirectory(directory);
            Error error = GetViewport().GetTexture().GetImage().SavePng(path);
            if (error != Error.Ok) throw new IOException($"SavePng returned {error}.");
            GD.Print($"Game capture saved: {path}");
            GetTree().Quit(0);
        }
        catch (Exception exception)
        {
            GD.PushError($"Game capture failed: {exception.Message}");
            GetTree().Quit(1);
        }
    }

    private static string ResolveContentRoot(string[] arguments)
    {
        string? requested = ReadArgument(arguments, "--content");
        if (!string.IsNullOrWhiteSpace(requested)) return Path.GetFullPath(requested);
        string project = ProjectSettings.GlobalizePath("res://");
        return Path.GetFullPath(Path.Combine(project, "..", "content"));
    }

    private static string? ReadArgument(string[] arguments, string name)
    {
        for (int index = 0; index < arguments.Length - 1; index++)
            if (arguments[index] == name) return arguments[index + 1];
        return null;
    }

    private static GameView ParseView(string value) => value.ToLowerInvariant() switch
    {
        "hub" => GameView.Hub,
        "campaign" => GameView.Campaign,
        "battle" => GameView.Battle,
        "gear" or "roster" => GameView.Gear,
        _ => GameView.Start,
    };

    private static GameDifficulty ParseDifficulty(string? value) =>
        Enum.TryParse(value, true, out GameDifficulty parsed) && parsed != GameDifficulty.Hell
            ? parsed
            : GameDifficulty.Normal;

    private static string PrettySlot(GearSlot slot) => slot switch
    {
        GearSlot.MainHand => "Main Hand",
        GearSlot.OffHand => "Off Hand",
        GearSlot.Ring1 => "Ring I",
        GearSlot.Ring2 => "Ring II",
        GearSlot.Trinket1 => "Trinket I",
        GearSlot.Trinket2 => "Trinket II",
        _ => slot.ToString(),
    };

    private static string BossName(StageDefinition stage) =>
        string.IsNullOrWhiteSpace(stage.BossDisplayName) ? "Unnamed Boss" : stage.BossDisplayName;

    private string Milestones() => string.Join(", ", _content.GearRules.UpgradeMilestones.Select(x => $"+{x}"));

    private static string PrettyStat(StatRoll stat)
    {
        string suffix = stat.Kind.ToString().EndsWith("Percent", StringComparison.Ordinal) ||
                        stat.Kind is StatKind.CritRate or StatKind.CritDamage or StatKind.Hit or StatKind.Resistance
            ? "%"
            : string.Empty;
        string name = stat.Kind switch
        {
            StatKind.AttackPower => "Attack",
            StatKind.AttackPowerPercent => "Attack",
            StatKind.HitPoints => "Health",
            StatKind.HitPointsPercent => "Health",
            StatKind.DefensePercent => "Defense",
            StatKind.CritRate => "Crit Rate",
            StatKind.CritDamage => "Crit Damage",
            _ => stat.Kind.ToString(),
        };
        return $"{name}  +{stat.Value}{suffix}";
    }

    private static string Stars(int count) => new('★', count);

    private static Color QualityColor(ItemQuality quality) => quality switch
    {
        ItemQuality.Common => new Color("#e4e4dc"),
        ItemQuality.Uncommon => new Color("#68cf6a"),
        ItemQuality.Rare => new Color("#66a7f0"),
        ItemQuality.Epic => new Color("#b886e6"),
        ItemQuality.Legendary => new Color("#e39b43"),
        _ => Colors.White,
    };
}
