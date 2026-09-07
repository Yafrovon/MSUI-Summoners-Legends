using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0;

public partial class GameApp
{
    private readonly HashSet<string> _worldBossSelection = [];
    private string? _worldBossPlaybackId;
    private double _worldBossPlayback;
    private Label? _worldBossProgressLabel;
    private WorldBossReport? _worldBossCachedReport;
    private Button? _worldBossCollect;
    private int _worldBossPresented;

    private void BuildWorldBossSelection(ActivityDefinition activity)
    {
        AddLabel(activity.DisplayName + " • WORLD BOSS", new Rect2(435, 112, 780, 40), 27, Gold);
        AddLabel($"{activity.Location}\nChoose up to {_content.Activities.WorldBossRosterLimit} summons, level {_content.WorldBoss.MinimumLevel} or higher. Storage summons can participate.", new Rect2(437, 165, 755, 60), 16, Parchment);
        var eligible = WorldBossService.Eligible(_profile, _content);
        _worldBossSelection.IntersectWith(eligible.Select(x => x.Id));
        var contributions = WorldBossService.Preview(_profile, _content, eligible.Select(x => x.Id)).OrderByDescending(x => x.Score).ThenBy(x => x.SummonId).ToArray();
        AddButton("SUGGEST STRONGEST 20", new Rect2(437, 235, 360, 37), () =>
        { _worldBossSelection.Clear(); _worldBossSelection.UnionWith(WorldBossService.Suggest(_profile, _content)); ShowView(GameView.Activities); });
        AddButton("CLEAR SELECTION", new Rect2(825, 235, 370, 37), () => { _worldBossSelection.Clear(); ShowView(GameView.Activities); });
        AddLabel($"Selected {_worldBossSelection.Count}/{_content.Activities.WorldBossRosterLimit} • Estimated score {contributions.Where(x => _worldBossSelection.Contains(x.SummonId)).Sum(x => x.Score):N0}\nPersonal best: {_profile.ActivityProgress.BestScores.GetValueOrDefault(activity.Id):N0}", new Rect2(437, 282, 755, 50), 17, Parchment);
        var scroll = new DragScrollContainer { Position = new Vector2(437, 340), Size = new Vector2(758, 228), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        var rows = new VBoxContainer { CustomMinimumSize = new Vector2(725, 0) }; scroll.AddChild(rows); AddOverlay(scroll);
        foreach (WorldBossContribution contribution in contributions)
        {
            OwnedSummon summon = _profile.Summons.Single(x => x.Id == contribution.SummonId);
            var check = new CheckButton { Text = $"{contribution.Name} • {summon.CurrentGrade}★ Lv {summon.Level} • {contribution.Score:N0}", ButtonPressed = _worldBossSelection.Contains(summon.Id),
                Disabled = !_worldBossSelection.Contains(summon.Id) && _worldBossSelection.Count >= _content.Activities.WorldBossRosterLimit, CustomMinimumSize = new Vector2(720, 38) };
            check.Toggled += enabled => { if (enabled) _worldBossSelection.Add(summon.Id); else _worldBossSelection.Remove(summon.Id); ShowView(GameView.Activities); }; rows.AddChild(check);
        }
        if (eligible.Count == 0) AddLabel("Raise a summon to level 15 to join the expedition.", new Rect2(437, 400, 750, 50), 20, Muted);
        AddLabel(_profileMessage ?? "Gear, attributes, awakening, and skill training contribute to the score.", new Rect2(437, 575, 750, 28), 13, Muted);
        AddButton("BEGIN EXPEDITION", new Rect2(437, 616, 758, 45), () =>
        {
            try
            {
                CommitProfile(EncounterActions.Begin(_profile, _content, activity.Id, null, GameDifficulty.Normal, 1, DateTimeOffset.UtcNow, _worldBossSelection.Order(StringComparer.Ordinal).ToArray()));
                _repeatRemaining = 0; _autoEncounter = false; ShowView(GameView.Battle);
            }
            catch (Exception error) when (error is IOException or InvalidOperationException or OverflowException) { _profileMessage = error.Message; ShowView(GameView.Activities); }
        }, accent: true, disabled: _worldBossSelection.Count == 0);
    }

    private void BuildWorldBossExpedition()
    {
        ActiveEncounter run = _profile.ActiveEncounter!;
        if (_worldBossPlaybackId != run.Id) { _worldBossPlaybackId = run.Id; _worldBossPlayback = 0; _worldBossPresented = 0; _worldBossCachedReport = WorldBossService.Report(_profile, _content); }
        WorldBossReport report = _worldBossCachedReport!;
        ActivityDefinition activity = ActivityService.Definition(_content, run.ActivityId!);
        bool sceneReady = WorldActive && _world!.TravelTo(activity.Scene!.AsZone(_content, activity), DefaultPacksRoot());
        if (sceneReady) _world!.PresentExpedition(run, _profile, _content, activity);
        AddPanel(new Rect2(120, 105, 1040, 112), new Color("#171c25d0"), Gold, 1, 12);
        AddPanel(new Rect2(120, 435, 1040, 245), new Color("#171c25d0"), Gold, 1, 12);
        AddLabel(ActivityService.Definition(_content, run.ActivityId!).DisplayName + " • EXPEDITION", new Rect2(145, 125, 990, 45), 28, Gold);
        AddLabel($"{report.Contributions.Count} summons confront the world boss together.", new Rect2(145, 190, 990, 40), 21, Parchment);
        _worldBossProgressLabel = AddLabel("The expedition approaches…", new Rect2(145, 445, 990, 123), 16, Parchment);
        AddLabel(sceneReady ? "Your expedition is saved. Returning preserves the same participants and result." : "The expedition is saved, but its 3D scene could not load. Check the local activity pack.", new Rect2(145, 569, 990, 23), 12, Muted);
        _worldBossCollect = AddButton("EXPEDITION UNDERWAY", new Rect2(145, 595, 645, 45), () => EncounterCommand(new BattleCommand(true)), accent: true, disabled: true);
        AddButton("WITHDRAW", new Rect2(815, 595, 320, 45), () => EncounterCommand(null, abandon: true));
    }

    private bool TickWorldBoss(double delta)
    {
        if (_profile.ActiveEncounter?.WorldBossRoster.Count is not > 0) return false;
        _worldBossPlayback += delta;
        WorldBossReport report = _worldBossCachedReport ??= WorldBossService.Report(_profile, _content);
        int revealed = Math.Min(report.Contributions.Count, (int)(_worldBossPlayback / 0.8));
        if (WorldActive) while (_worldBossPresented < revealed) _world!.PresentContribution(_worldBossPresented++);
        double remaining = WorldBossService.SecondsRemaining(_profile, _content, DateTimeOffset.UtcNow);
        if (_worldBossCollect is not null && IsInstanceValid(_worldBossCollect))
        { _worldBossCollect.Disabled = remaining > 0; _worldBossCollect.Text = remaining > 0 ? $"EXPEDITION • {Math.Ceiling(remaining)}s" : "COLLECT REWARDS"; }
        if (_worldBossProgressLabel is not null && IsInstanceValid(_worldBossProgressLabel))
            _worldBossProgressLabel.Text = string.Join("\n", report.Contributions.Take(revealed).TakeLast(5).Select(x => $"{x.Name} contributes {x.Score:N0}")) + $"\n\nCombined score: {report.Contributions.Take(revealed).Sum(x => x.Score):N0}";
        if (remaining <= 0 && _worldBossPlayback > (report.Contributions.Count + 2) * 0.8) EncounterCommand(new BattleCommand(true));
        return true;
    }

    private void BuildWorldBossResult(EncounterOutcome outcome)
    {
        WorldBossReport report = outcome.WorldBoss!;
        AddPanel(new Rect2(120, 105, 1040, 575), new Color("#171c25ed"), Gold, 1, 12);
        AddLabel($"{outcome.Name} • Rank {report.Rank} • {report.Score:N0}", new Rect2(145, 125, 990, 45), 29, Gold);
        AddLabel($"+{outcome.Gold:N0} gold\n" + string.Join(" • ", outcome.Materials.Select(x => $"+{x.Value} {x.Key}")), new Rect2(145, 186, 990, 60), 20, Parchment);
        AddLabel($"+{outcome.SummonerExperience} Summoner XP • Level {SummonerJourney.Level(_profile, _content)}", new Rect2(145, 245, 990, 23), 16, Gold);
        var scroll = new DragScrollContainer { Position = new Vector2(145, 268), Size = new Vector2(990, 290), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        var rows = new VBoxContainer(); scroll.AddChild(rows); AddOverlay(scroll);
        foreach (WorldBossContribution contribution in report.Contributions.OrderByDescending(x => x.Score)) rows.AddChild(new Label { Text = $"{contribution.Name} • {contribution.Score:N0}" });
        AddButton("RETURN TO WORLD BOSS", new Rect2(145, 597, 990, 45), () => ShowView(GameView.Activities), accent: true);
    }
}
