using Godot;
using ScrollsAndSlots.Game.Core;
using ScrollsAndSlots.M0.World;

namespace ScrollsAndSlots.M0;

/// <summary>
/// The scenario screen the way Summoners War lays it out: the continent map
/// on the left with the zones as markers, and the chosen zone's stage list
/// with difficulty tabs and a start button on the right.
/// </summary>
public partial class GameApp
{
    private WorldMapPack? _worldMap;
    private string? _worldMapError;
    private uint _scenarioMapId;
    private string? _scenarioZoneId;
    private ScrollContainer? _stageScroll;

    private static readonly Rect2 MapRect = new(24, 92, 900, 600);
    private static readonly Rect2 StagePanelRect = new(944, 92, 312, 605);

    private void EnsureWorldMap(string[] arguments)
    {
        if (_worldMap is not null || _worldMapError is not null) return;
        string packsRoot = DefaultPacksRoot();
        string worldMapPack = ReadArgument(arguments, "--worldmap-pack")
            ?? System.Environment.GetEnvironmentVariable("SCROLLS_SLOTS_WORLDMAP_PACK")
            ?? Path.Combine(packsRoot, "vanilla-worldmap");
        _worldMap = WorldMapPack.Open(Path.GetFullPath(worldMapPack), out _worldMapError);
        if (_worldMap is null) GD.Print($"World map: {_worldMapError?.Split('\n')[0]}");
    }

    private void BuildScenarioMap()
    {
        if (_scenarioZoneId is null) { _scenarioZoneId = _zone.Id; _scenarioMapId = (uint)(_zone.Hub?.MapId ?? 0); }
        ZoneDefinition selectedZone = _content.Zone(_scenarioZoneId);
        _selectedStage = Math.Clamp(_selectedStage, 1, selectedZone.Stages.Count);

        AddPanel(MapRect, new Color("#0f1319"), new Color("#7d6540"), 1, 10);
        WorldMapPack.Continent? continent = _worldMap?.ContinentOf(_scenarioMapId);
        if (continent is null)
        {
            AddLabel("WORLD MAP UNAVAILABLE", new Rect2(60, 300, 830, 40), 26, Parchment, bold: true, align: HorizontalAlignment.Center);
            AddLabel(_worldMapError ?? "Build the vanilla-worldmap pack with tools\\build-northshire.ps1.",
                new Rect2(60, 350, 830, 80), 14, Muted, align: HorizontalAlignment.Center);
        }
        else
        {
            BuildContinent(continent, selectedZone);
        }

        ZoneDefinition[] chapters = _content.Zones.Values.Where(x => x.Enabled && x.Hub?.MapId == _scenarioMapId).OrderBy(x => x.ProgressionTier).ThenBy(x => x.DisplayName).ToArray();
        var chapterChoice = GearOption(new Rect2(40, 642, 865, 38), chapters.Select(x => $"Tier {x.ProgressionTier} • {x.DisplayName}"), Math.Max(0, Array.FindIndex(chapters, x => x.Id == selectedZone.Id)));
        chapterChoice.ItemSelected += index => { _scenarioZoneId = chapters[(int)index].Id; _selectedStage = 1; ShowView(GameView.Campaign); };
        BuildStagePanel(selectedZone);
    }

    private void BuildContinent(WorldMapPack.Continent continent, ZoneDefinition selectedZone)
    {
        // Which zones have content: match every enabled zone's hub position
        // to the client's zone window. Those zones can be chosen; every other
        // zone still lights up under the cursor the way the client's map does.
        var contentByArea = new Dictionary<uint, ZoneDefinition>();
        foreach (ZoneDefinition zone in _content.Zones.Values)
        {
            if (zone.Hub?.MapId is not int zoneMap || zone.Hub.WorldX is null || zone.Hub.WorldY is null) continue;
            WorldMapPack.Area? area = _worldMap!.AreaAt((uint)zoneMap, (float)zone.Hub.WorldX.Value, (float)zone.Hub.WorldY.Value);
            if (area is not null && !contentByArea.ContainsKey(area.AreaId)) contentByArea[area.AreaId] = zone;
        }
        uint selectedArea = contentByArea.FirstOrDefault(pair => pair.Value.Id == selectedZone.Id).Key;

        Rect2 inner = MapRect.Grow(-8);
        var map = new Ui.ContinentMap { Position = inner.Position, Size = inner.Size };
        AddOverlay(map);
        map.Show(continent, _worldMap!.Areas.Where(a => a.MapId == continent.MapId), contentByArea.Keys, selectedArea);
        map.ZoneClicked += areaId =>
        {
            if (!contentByArea.TryGetValue(areaId, out ZoneDefinition? zone)) return;
            _scenarioZoneId = zone.Id;
            _selectedStage = 1;
            ShowView(GameView.Campaign);
        };

        foreach (WorldMapPack.Continent other in _worldMap.Continents)
        {
            bool active = other.MapId == continent.MapId;
            uint otherMapId = other.MapId;
            AddButton(other.Directory == "Azeroth" ? "EASTERN KINGDOMS" : other.Directory.ToUpperInvariant(),
                new Rect2(40 + (other.MapId == 0 ? 0 : 190), 104, 180, 34),
                () => { _scenarioMapId = otherMapId; ShowView(GameView.Campaign); },
                accent: active, ghost: !active);
        }
    }

    private void BuildStagePanel(ZoneDefinition zone)
    {
        AddPanel(StagePanelRect, new Color("#171c25ed"), new Color("#a17a43"), 1, 12);
        AddLabel(zone.DisplayName.ToUpperInvariant(), new Rect2(962, 106, 280, 30), 20, Parchment, bold: true);
        AddLabel($"Tier {zone.ProgressionTier} • {zone.Stages.Count} stages • boss finale", new Rect2(962, 136, 285, 20), 11, Muted);

        AddDifficultyTab(GameDifficulty.Normal, 962);
        AddDifficultyTab(GameDifficulty.Hard, 1058);
        AddButton("HEROIC", new Rect2(1154, 162, 88, 34), () =>
        {
            _difficulty = GameDifficulty.Heroic;
            ShowView(GameView.Campaign);
        }, accent: _difficulty == GameDifficulty.Heroic,
            disabled: !_content.Difficulty(GameDifficulty.Heroic).Enabled);

        var scroll = new DragScrollContainer
        {
            Position = new Vector2(956, 206),
            Size = new Vector2(290, 326),
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
        };
        var rows = new VBoxContainer { CustomMinimumSize = new Vector2(272, 0) };
        rows.AddThemeConstantOverride("separation", 6);
        scroll.AddChild(rows);
        AddOverlay(scroll);
        _stageScroll = scroll;

        foreach (StageDefinition stage in zone.Stages)
        {
            int stageNumber = stage.Number;
            bool selected = stageNumber == _selectedStage;
            bool unlocked = new CampaignProgress(_profile.ClearedStages).CanEnter(_content, zone.Id, _difficulty, stageNumber);
            string title = stage.Kind == StageKind.Boss
                ? $"{stage.Number:00}   BOSS — {BossName(stage)}"
                : $"{stage.Number:00}   {PrettySlot(stage.TargetSlot!.Value)}";
            string detail = stage.Kind == StageKind.Boss ? "1 boss wave  •  green or better" : $"{stage.WaveCount} waves  •  {stage.TargetSlot} drop";
            var row = new Button
            {
                Text = unlocked ? $"{title}\n{detail}" : $"{title}\nLOCKED — stage, chapter or difficulty",
                Disabled = !unlocked,
                CustomMinimumSize = new Vector2(272, 52),
                FocusMode = FocusModeEnum.None,
                Alignment = HorizontalAlignment.Left,
            };
            Color fill = stage.Kind == StageKind.Boss ? new Color("#542d2c") : selected ? new Color("#9b6b2e") : new Color("#212832");
            Color border = selected ? new Color("#e0b569") : stage.Kind == StageKind.Boss ? new Color("#c76d55") : new Color("#3d4652");
            row.AddThemeFontSizeOverride("font_size", 13);
            row.AddThemeColorOverride("font_color", Parchment);
            row.AddThemeStyleboxOverride("normal", ButtonStyle(fill, border));
            row.AddThemeStyleboxOverride("hover", ButtonStyle(fill.Lightened(0.12f), border.Lightened(0.15f)));
            row.AddThemeStyleboxOverride("pressed", ButtonStyle(fill.Darkened(0.12f), Gold));
            row.Pressed += () =>
            {
                _selectedStage = stageNumber;
                ShowView(GameView.Campaign);
            };
            rows.AddChild(row);
        }

        BuildScenarioReward(zone);
        StageDefinition selectedDefinition = zone.Stages.Single(x => x.Number == _selectedStage);
        AddButton(selectedDefinition.Kind == StageKind.Boss
                ? $"CHALLENGE {BossName(selectedDefinition).ToUpperInvariant()}"
                : $"START STAGE {selectedDefinition.Number:00}",
            new Rect2(962, 622, 282, 52), () =>
            {
                _zone = zone;
                ShowView(GameView.Battle, runBattle: true);
            }, accent: true, disabled: !CanEnterSelected(zone));
    }

    private void AddDifficultyTab(GameDifficulty difficulty, float x)
    {
        AddButton(difficulty.ToString().ToUpperInvariant(), new Rect2(x, 162, 88, 34), () =>
        {
            _difficulty = difficulty;
            ShowView(GameView.Campaign);
        }, accent: _difficulty == difficulty, ghost: _difficulty != difficulty);
    }
}
