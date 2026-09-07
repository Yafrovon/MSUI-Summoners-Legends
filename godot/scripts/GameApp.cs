using Godot;
using ScrollsAndSlots.Game.Core;
using ScrollsAndSlots.M0.World;

namespace ScrollsAndSlots.M0;

public enum GameView
{
    Start,
    Hub,
    Campaign,
    Battle,
    Gear,
    Shrine,
    Activities,
    Coop,
    Services,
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
    private WorldStage? _world;
    private GameContent _content = null!;
    private FrameXmlUi? _frameXmlUi;
    private SpellVariantIcons? _spellIcons;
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
    private bool _battleRevealPending;

    public override void _Ready()
    {
        SetProcess(true);
        // The scene sets this too, but a full-rect Control defaults to STOP and
        // would consume every pointer event before the 3D world's
        // _UnhandledInput ever runs. Buttons are picked independently.
        MouseFilter = MouseFilterEnum.Ignore;
        DisplayServer.WindowSetTitle("SuperUI Summoner's Legends");
        _canvas = new GameCanvas
        {
            Name = "PaintedWorld",
            MouseFilter = MouseFilterEnum.Pass,
        };
        _canvas.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _canvas.HubClick += OnHubClick;
        AddChild(_canvas);

        string[] arguments = LiveQaArguments(OS.GetCmdlineUserArgs());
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
            _frameXmlUi = FrameXmlUi.Load(ReadArgument(arguments, "--ui-pack") ?? Path.Combine(DefaultPacksRoot(), "vanilla-ui"), out string? uiError);
            if (_frameXmlUi is null) GD.PrintErr($"FrameXML UI pack unavailable: {uiError}");
            else Theme = new Theme { DefaultFont = _frameXmlUi.Font };
            _spellIcons = SpellVariantIcons.Load(ReadArgument(arguments, "--spell-icons-pack") ?? Path.Combine(DefaultPacksRoot(), "vanilla-spell-icons"), _content, out string? spellIconError);
            if (_spellIcons is null) GD.PrintErr($"Spell icon pack unavailable: {spellIconError}");
            LoadProfile(arguments);
            LoadBattlePreferences();
            LoadGraphicsPreferences();
            if (_frameXmlUi is not null) { _audio = new GameAudio(); AddChild(_audio); _audio.Initialize(_frameXmlUi.Pack, _profilePath); }
            BuildWorld(arguments);
        }
        catch (Exception exception) when (exception is IOException or InvalidDataException or InvalidOperationException)
        {
            _fatalError = $"GAME CONTENT REJECTED\n{exception.Message}";
        }

        _difficulty = ParseDifficulty(ReadArgument(arguments, "--difficulty"));
        if (int.TryParse(ReadArgument(arguments, "--stage"), out int stage) && stage >= 1 && _zone is not null && stage <= _zone.Stages.Count)
            _selectedStage = stage;

        string requestedView = ReadArgument(arguments, "--screen") ?? "start";
        ShowView(ParseView(requestedView), runBattle: requestedView.Equals("battle", StringComparison.OrdinalIgnoreCase));

        InitializeLiveQa(arguments);

        if (_capturePath is not null)
            CaptureWhenSettled(_capturePath);
    }

    /// <summary>
    /// The 3D world loads from two PackBuilder outputs: the zone's region
    /// slice and the character proof. Command line, environment, then the
    /// repository's ignored _work/packs directory are tried in that order.
    /// </summary>
    private void BuildWorld(string[] arguments)
    {
        string packsRoot = DefaultPacksRoot();
        string regionPack = ReadArgument(arguments, "--region-pack")
            ?? System.Environment.GetEnvironmentVariable("SCROLLS_SLOTS_REGION_PACK")
            ?? Path.Combine(packsRoot, _zone.Id);
        string unitPack = ReadArgument(arguments, "--pack")
            ?? System.Environment.GetEnvironmentVariable("SCROLLS_SLOTS_PACK")
            ?? Path.Combine(packsRoot, "vanilla-human-male");
        string creaturePack = ReadArgument(arguments, "--creature-pack")
            ?? System.Environment.GetEnvironmentVariable("SCROLLS_SLOTS_CREATURE_PACK")
            ?? Path.Combine(packsRoot, "northshire-creatures");

        EnsureWorldMap(arguments);
        _world = new WorldStage { Name = "World", Visible = false };
        AddChild(_world);
        MoveChild(_world, 0);
        _world.SetCameraOverride(
            ReadFloatArgument(arguments, "--cam-distance"),
            ReadFloatArgument(arguments, "--cam-yaw"),
            ReadFloatArgument(arguments, "--cam-pitch"));
        _world.Initialize(_content, _zone, Path.GetFullPath(regionPack), Path.GetFullPath(unitPack), Path.GetFullPath(creaturePack));
        _world.RefugeServiceSelected += service => { if (service == "shop") OpenHourlyMarket(); else ShowView(service switch { "shrine" => GameView.Shrine, "gear" => GameView.Gear, "activities" => GameView.Activities, _ => GameView.Services }); };
        _world.BattleUnitSelected += id =>
        {
            if (_view != GameView.Battle || _autoEncounter || _world.LiveBusy || _coopPending ||
                _profile.ActiveEncounter is null || _chosenSkill is not { } choice ||
                _armedBattleSkill != choice.SkillId || !PrivateLocalTurn(choice.ActorId)) return;
            BattleChoice? legal = EncounterActions.Replay(_profile, _content).Choices()
                .FirstOrDefault(x => x.ActorId == choice.ActorId && x.SkillId == choice.SkillId && x.TargetIds.Contains(id));
            if (legal is not null) EncounterCommand(new BattleCommand(false, legal.ActorId, legal.SkillId, id));
        };
        _world.SummonSelected += index =>
        {
            OwnedSummon[] active = RefugeRoster();
            if (_view != GameView.Hub || index < 0 || index >= active.Length) return;
            _selectedSummon = _profile.Summons.ToList().FindIndex(x => x.Id == active[index].Id);
            if (_view == GameView.Hub) ShowView(GameView.Hub);
        };
        GD.Print($"World: {_world.StatusText.Replace('\n', ' ')}");
    }

    /// <summary>
    /// Packs live beside the repository on a desktop checkout; on a device
    /// (or any install without that directory) they live under user://packs,
    /// which is where tools/deploy-android.ps1 copies them.
    /// </summary>
    internal static string DefaultPacksRoot()
    {
        string beside = Path.GetFullPath(Path.Combine(ProjectSettings.GlobalizePath("res://"), "..", "_work", "packs"));
        if (Directory.Exists(beside)) return beside;
        return ProjectSettings.GlobalizePath("user://packs");
    }

    private bool WorldActive => _world?.IsReady == true;

    private void ShowView(GameView view, bool runBattle = false)
    {
        if (_profileRecovery is not null) { BuildProfileRecovery(); return; }
        if (_fatalError is null && _profile is not null)
        {
            if (_profile.ActiveEncounter is null && view == GameView.Battle && (runBattle || _profile.LastEncounter is null))
            { _repeatRemaining = 0; _autoEncounter = false; StartEncounter(null, _zone.Id, _difficulty, _selectedStage); return; }
            if (_profile.ActiveEncounter is not null || view == GameView.Battle && _profile.LastEncounter is not null)
            {
                _view = GameView.Battle; ClearOverlay(); _canvas.View = GameView.Battle;
                _canvas.WorldActive = WorldActive; _battleRevealPending = false;
                if (WorldActive) AddWorldEffects();
                BuildEncounterRoom();
                if (_profileMessage is not null) AddLabel(_profileMessage, new Rect2(300, 680, 680, 25), 12, Gold);
                _canvas.QueueRedraw(); return;
            }
        }
        if (!_homeViewLoading && WorldActive && _profile is not null && view is GameView.Hub or GameView.Gear &&
            _world!.Region?.RegionId != _profile.HomeZoneId)
        { _ = ShowHomeViewAsync(view); return; }
        if (_profile is not null && _profile.Summons.Count == 0 && view is GameView.Hub or GameView.Gear) view = GameView.Gear;
        _view = view;
        ClearOverlay();
        _canvas.View = view;
        _canvas.WorldActive = WorldActive;
        _canvas.SelectedSummon = _selectedSummon;
        _canvas.StageNumber = _selectedStage;
        _canvas.Difficulty = _difficulty;
        if (_fatalError is not null)
        {
            BuildFatalError();
            _canvas.QueueRedraw();
            return;
        }

        if (_world is not null && WorldActive)
        {
            if (view is GameView.Hub or GameView.Gear) _world.TravelTo(_content.Zone(_profile!.HomeZoneId), DefaultPacksRoot());
            SetWorldRoster(view);
            _world.SelectSummon(view == GameView.Gear ? 0 : Array.FindIndex(RefugeRoster(), x => x.Id == SelectedOwned.Id));
            switch (view)
            {
                case GameView.Hub: _world.ShowHub(); break;
                case GameView.Gear: _world.ShowMonster(0); break;
                case GameView.Shrine: _world.ShowHub(); _world.ShowRefuge(_content, _profile!, DefaultPacksRoot()); _world.FocusSummonhenge(); break;
                case GameView.Battle:
                    if (runBattle || _battle is null)
                    {
                        if (!ResolveBattle()) { ShowView(GameView.Campaign); return; }
                        _world.BeginBattle(_zone.Stages.Single(x => x.Number == _selectedStage), _battle!);
                    }
                    else if (!_world.BattlePlaying)
                    {
                        _world.ShowStage(_selectedStage);
                    }
                    break;
                default: _world.HideWorld(); break;
            }
        }

        if (view != GameView.Start && WorldActive) AddWorldEffects();
        if (view is not GameView.Start and not GameView.Battle and not GameView.Hub) BuildTopNavigation();
        switch (view)
        {
            case GameView.Start: BuildStart(); break;
            case GameView.Hub: BuildHubIsland(); break;
            case GameView.Campaign: BuildScenarioMap(); break;
            case GameView.Battle:
                if ((_battle is null || (runBattle && !WorldActive)) && !ResolveBattle())
                { ShowView(GameView.Campaign); return; }
                BuildBattle();
                break;
            case GameView.Gear: BuildRoster(); break;
            case GameView.Shrine: BuildShrine(); break;
            case GameView.Activities: BuildActivities(); break;
            case GameView.Coop: BuildCoopLobby(); break;
            case GameView.Services: BuildAccountServices(); break;
        }
        if (_profileMessage is not null)
            AddLabel(_profileMessage, new Rect2(300, 680, 600, 30), 13, Gold, align: HorizontalAlignment.Center);
        _canvas.QueueRedraw();
    }

    private void BuildStart()
    {
        if (_frameXmlUi is null)
        {
            AddLabel("The classic login assets could not be loaded.", new Rect2(240, 230, 800, 60), 24, Gold, align: HorizontalAlignment.Center);
            AddLabel("Rebuild the vanilla UI pack to continue.", new Rect2(240, 300, 800, 40), 18, Parchment, align: HorizontalAlignment.Center);
            return;
        }
        AddOverlay(_frameXmlUi.LoginBackground());
        // MSUIClient's glue layout is measured at 768px high. Keep its art and one local Play control.
        const float scale = 720f / 768f;
        void Artwork(string role, Rect2 rect) => AddOverlay(new TextureRect {
            Texture = _frameXmlUi.LoginArtwork(role), Position = rect.Position, Size = rect.Size,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.Scale,
            MouseFilter = Control.MouseFilterEnum.Ignore });
        Artwork("login-logo", new Rect2(3 * scale, 7 * scale, 256 * scale, 128 * scale));
        Artwork("login-blizzard", new Rect2(640 - 50 * scale, 720 - 108 * scale, 100 * scale, 100 * scale));
        var play = AddButton("Play", new Rect2(640 - 115 * scale, 505 * scale, 230 * scale, 45 * scale * 1.086f), () => ShowView(GameView.Hub));
        play.AddThemeFontSizeOverride("font_size", 22);
    }

    private void BuildTopNavigation()
    {
        AddPanel(new Rect2(0, 0, 1280, 76), new Color("#121720f4"), new Color("#8e6e3d"), 1, 0);
        AddLabel("SUPERUI\nSUMMONER'S LEGENDS", new Rect2(25, 10, 260, 52), 17, Gold, bold: true, align: HorizontalAlignment.Center);
        AddNav("HUB", 300, GameView.Hub);
        AddNav("CAMPAIGN", 440, GameView.Campaign);
        AddNav("MONSTERS", 580, GameView.Gear);
        AddNav("SUMMONS", 720, GameView.Shrine);
        AddNav("ACTIVITIES", 860, GameView.Activities);
        AddResources(new Rect2(1010, 7, 250, 30), [("gold", $"{_profile.Gold:N0} gold")], 14);
        AddResources(new Rect2(1010, 39, 250, 30), [("aether-shard", $"{_profile.Materials.GetValueOrDefault("aether-shard"):N0} shards")], 14);
    }

    private void AddNav(string label, float x, GameView target)
    {
        bool active = _view == target || (target == GameView.Campaign && _view == GameView.Battle);
        AddButton(label, new Rect2(x, 17, 130, 42), () => ShowView(target),
            accent: active, ghost: !active);
    }

    /// <summary>True when the build is running on a touchscreen device.</summary>
    private static bool Touch => DisplayServer.IsTouchscreenAvailable();

    private static string CameraHelp => Touch
        ? "one finger orbits, pinch zooms"
        : "right-drag orbits, wheel zooms";

    private static string PointerHelp => Touch
        ? "Tap a summon, then tap the ground to move them.  One finger orbits, pinch zooms, two fingers pan."
        : "Click a summon, then click the ground to move them.  Right-drag orbits, wheel zooms, WASD pans.";

    private bool ResolveBattle()
    {
        try
        {
            StageRewardTransaction transaction = ProfileActions.FightStage(_profile, _content, _zone.Id, _difficulty, _selectedStage);
            CommitProfile(transaction.Profile);
            _battle = transaction.Battle;
            _reward = transaction.Item;
            _profileMessage = _battle.Victory ? $"+{transaction.Gold} gold • +{transaction.ExperiencePerParticipant} EXP per participant" : "Defeat — improve your team and try again.";
            return true;
        }
        catch (Exception error) when (error is IOException or InvalidDataException or InvalidOperationException or OverflowException or UnauthorizedAccessException)
        {
            _profileMessage = error.Message;
            GD.PrintErr($"Battle transaction rejected: {error}");
            return false;
        }
    }

    private void BuildBattle()
    {
        if (_battle is null) throw new InvalidOperationException("A battle result is required.");
        StageDefinition stage = _zone.Stages.Single(x => x.Number == _selectedStage);
        if (WorldActive && _world!.BattlePlaying)
        {
            BuildBattleInProgress(stage);
            return;
        }
        AddLabel(stage.Kind == StageKind.Boss ? $"{BossName(stage).ToUpperInvariant()} — BOSS WAVE" : $"STAGE {stage.Number:00} — {PrettySlot(stage.TargetSlot!.Value)}",
            new Rect2(35, 96, 560, 38), 27, Parchment, bold: true);
        AddLabel($"{_difficulty.ToString().ToUpperInvariant()}  •  TEAM {_profile.Team.Count}",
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
        AddButton("VIEW GEAR", new Rect2(916, 552, 287, 52), () => ShowView(GameView.Gear), accent: true);
        AddButton("BACK TO CAMPAIGN", new Rect2(916, 614, 287, 38), () => ShowView(GameView.Campaign), ghost: true);
    }

    /// <summary>The fight is still being replayed in 3D; the result stays sealed until it ends.</summary>
    private void BuildBattleInProgress(StageDefinition stage)
    {
        AddLabel(stage.Kind == StageKind.Boss ? $"{BossName(stage).ToUpperInvariant()} — BOSS WAVE" : $"STAGE {stage.Number:00} — {PrettySlot(stage.TargetSlot!.Value)}",
            new Rect2(35, 96, 560, 38), 27, Parchment, bold: true);
        AddLabel($"{_difficulty.ToString().ToUpperInvariant()}  •  TEAM {_profile.Team.Count}  •  {CameraHelp}",
            new Rect2(37, 136, 700, 25), 13, Muted);
        AddPanel(new Rect2(886, 103, 350, 120), new Color("#171c25f2"), new Color("#b58b4c"), 1, 12);
        AddLabel("FIGHTING", new Rect2(917, 128, 286, 36), 26, Gold, bold: true, align: HorizontalAlignment.Center);
        AddLabel(stage.Kind == StageKind.Boss ? "one boss wave" : $"{stage.WaveCount} waves of {stage.EnemyCountPerWave}",
            new Rect2(917, 172, 286, 25), 14, Muted, align: HorizontalAlignment.Center);
        AddButton("SKIP TO RESULT", new Rect2(916, 236, 320, 40), () =>
        {
            _world!.HideWorld();
            _world.ShowStage(_selectedStage);
            ShowView(GameView.Battle);
        }, ghost: true);
        _battleRevealPending = true;
    }

    public override void _Process(double delta)
    {
        UpdateAudioContext();
        PollPrivateRaid();
        if (!GraphicsOptionsOpen && !AudioOptionsOpen) TickEncounter(delta);
        if (!GraphicsOptionsOpen && !AudioOptionsOpen && _battleRevealPending && _view == GameView.Battle && WorldActive && !_world!.BattlePlaying)
        {
            _battleRevealPending = false;
            ShowView(GameView.Battle);
        }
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
        if (WorldActive) return;
        if (_view != GameView.Hub || point.X > 930 || point.Y < 76) return;
        int hit = _canvas.FindSummonAt(point);
        if (hit >= 0 && hit < _profile.Summons.Count)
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
        if (_graphics.SquareUi) { style.CornerRadiusTopLeft=0;style.CornerRadiusTopRight=0;style.CornerRadiusBottomLeft=0;style.CornerRadiusBottomRight=0; }
        var panel = new PanelContainer { Position = rect.Position, Size = rect.Size, MouseFilter = MouseFilterEnum.Ignore };
        panel.AddThemeStyleboxOverride("panel", style);
        if (_frameXmlUi is not null && !_graphics.SquareUi)
        {
            Control artwork = _frameXmlUi.Panel();
            panel.AddChild(artwork);
            artwork.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        }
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
        button.AddThemeFontSizeOverride("font_size", rect.Size.Y >= 46 ? 18 : rect.Size.Y >= 36 ? 16 : 14);
        button.AddThemeColorOverride("font_color", disabled ? new Color("#757b83") : Parchment);
        button.AddThemeColorOverride("font_hover_color", Colors.White);
        button.AddThemeStyleboxOverride("normal", ButtonStyle(fill, border));
        button.AddThemeStyleboxOverride("hover", ButtonStyle(fill.Lightened(0.12f), border.Lightened(0.15f)));
        button.AddThemeStyleboxOverride("pressed", ButtonStyle(fill.Darkened(0.12f), Gold));
        button.AddThemeStyleboxOverride("disabled", ButtonStyle(new Color("#20242b"), new Color("#3c424b")));
        _frameXmlUi?.Apply(button);
        if (_graphics.SquareUi) ApplySquareButton(button);
        button.Pressed += action;
        AddOverlay(button);
        return button;
    }

    private StyleBox ButtonStyle(Color fill, Color border) => _frameXmlUi is not null
        ? _frameXmlUi.Button() : new StyleBoxFlat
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
        QueueItemDecoration();
        QueueAudioButtons();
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
        string beside = Path.GetFullPath(Path.Combine(project, "..", "content"));
        // A device install has no repository beside it; the deploy script
        // copies the content directory next to the packs under user://.
        return Directory.Exists(beside) ? beside : ProjectSettings.GlobalizePath("user://content");
    }

    private static float? ReadFloatArgument(string[] arguments, string name) =>
        float.TryParse(ReadArgument(arguments, name), System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out float value)
            ? value
            : null;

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
        Enum.TryParse(value, true, out GameDifficulty parsed) && Enum.IsDefined(parsed)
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
