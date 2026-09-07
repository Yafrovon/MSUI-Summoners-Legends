using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0;

public partial class GameApp
{
    private string? _activitySelection;
    private int _activityFloor = 1;
    private GameDifficulty _activityDifficulty;
    private BattleChoice? _chosenSkill;
    private bool _autoEncounter;
    private AutoTargetPriority _autoPriority;
    private int _encounterSpeed = 1;
    private int _repeatCount = 1;
    private int _repeatRemaining;
    private bool _stopOnLegendary = true;
    private double _encounterClock;
    private ActiveEncounter? _repeatRequest;
    private bool _encounterVisualBusy;

    private void StartEncounter(string? activityId, string? zoneId, GameDifficulty difficulty, int floor)
    {
        try
        {
            PlayerProfile candidate = EncounterActions.Begin(_profile, _content, activityId, zoneId, difficulty, floor, DateTimeOffset.UtcNow);
            CommitProfile(candidate); _repeatRequest = candidate.ActiveEncounter; _chosenSkill = null;
            _battleRevealPending = false; ShowView(GameView.Battle);
        }
        catch (Exception error) when (error is IOException or InvalidOperationException or InvalidDataException or OverflowException)
        { _autoEncounter = false; _profileMessage = error.Message; GD.PrintErr(error); ShowView(activityId is null ? GameView.Campaign : GameView.Activities); }
    }

    private void BuildActivities()
    {
        _activitySelection ??= _content.Activities.Activities[0].Id;
        ActivityDefinition selected = ActivityService.Definition(_content, _activitySelection);
        AddPanel(new Rect2(24, 92, 365, 603), new Color("#171c25ef"), Gold, 1, 12);
        AddPanel(new Rect2(410, 92, 846, 603), new Color("#171c25ef"), Gold, 1, 12);
        AddLabel("ACTIVITIES", new Rect2(44, 109, 320, 35), 23, Gold);
        var scroll = new DragScrollContainer { Position = new Vector2(40, 160), Size = new Vector2(330, 515), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        var rows = new VBoxContainer { CustomMinimumSize = new Vector2(310, 0) }; scroll.AddChild(rows); AddOverlay(scroll);
        foreach (ActivityDefinition activity in _content.Activities.Activities)
        {
            var button = new Button { Text = $"{activity.DisplayName}\n{activity.Kind}", CustomMinimumSize = new Vector2(310, 60) };
            _frameXmlUi?.Apply(button); button.AddThemeFontSizeOverride("font_size", 18);
            button.Pressed += () => { _activitySelection = activity.Id; _activityFloor = 1; _activityDifficulty = GameDifficulty.Normal; ShowView(GameView.Activities); }; rows.AddChild(button);
        }
        if (selected.Kind == ActivityKind.WorldBoss) { BuildWorldBossSelection(selected); return; }
        AddLabel(selected.DisplayName, new Rect2(435, 112, 780, 40), 29, Gold);
        AddLabel(selected.Location, new Rect2(437, 160, 780, 30), 18, Parchment);
        AddLabel($"Team: {_profile.Team.Count}/{selected.TeamSize} • {selected.Waves} waves" + (selected.UniqueMembers ? " • No duplicate members" : " • Distinct owned summons") +
            (selected.Kind == ActivityKind.Tower ? $"\nMonthly rotation: {ActivityService.Month(DateTimeOffset.UtcNow)}" : ""), new Rect2(437, 207, 780, 58), 17, Muted);
        var floor = GearOption(new Rect2(437, 282, 465, 40), Enumerable.Range(1, selected.Floors).Select(x => selected.Kind == ActivityKind.Arena ? $"Opponent {x}" : $"Floor {x}"), _activityFloor - 1);
        floor.ItemSelected += index => { _activityFloor = (int)index + 1; ShowView(GameView.Activities); };
        if (selected.Kind == ActivityKind.Tower)
        {
            var difficulty = GearOption(new Rect2(925, 282, 270, 40), ["Normal", "Hard"], _activityDifficulty == GameDifficulty.Hard ? 1 : 0);
            difficulty.ItemSelected += index => { _activityDifficulty = index == 0 ? GameDifficulty.Normal : GameDifficulty.Hard; ShowView(GameView.Activities); };
        }
        string key = ActivityService.ProgressKey(selected, _activityDifficulty, DateTimeOffset.UtcNow);
        AddLabel($"Highest floor: {_profile.ActivityProgress.HighestFloors.GetValueOrDefault(key)}\nVictory: {selected.GoldReward} gold • {selected.ExperienceReward} shared EXP\n{(selected.GearDrop ? "Gear reward" : selected.MaterialReward ?? "Score reward")}", new Rect2(437, 353, 780, 85), 18, Parchment);
        if (selected.Kind == ActivityKind.Arena)
        {
            ArenaOpponent opponent = ActivityService.Opponents(_profile, _content, DateTimeOffset.UtcNow).Single(x => x.Index == _activityFloor);
            ArenaDefense defense = _content.ArenaEncounters.Defenses.Single(x => x.Index == _activityFloor);
            var defenders = ProfileActions.Team(ArenaEncounters.Defense(_content, _activityFloor, DateTimeOffset.UtcNow), _content);
            AddLabel($"{opponent.Name} • {opponent.Rating} rating / yours {_profile.ActivityProgress.ArenaRating} • {defense.Grade}★ Lv{defense.Level} • {defense.GearStars}★ gear +{defense.GearUpgrade}\n" +
                string.Join("\n", defenders.Select((x, i) => $"{(i == 0 ? "Leader: " : "")}{x.DisplayName} • HP {x.Stats.MaxHealth:N0} ATK {x.Stats.Attack} DEF {x.Stats.Defense} SPD {x.Stats.Speed}")),
                new Rect2(437, 442, 780, 98), 12, Muted);
            AddButton("CLAIM WEEKLY ARENA REWARD", new Rect2(437, 544, 758, 36), () => ProfileAction(() => ActivityService.ClaimArenaWeek(_profile, _content, DateTimeOffset.UtcNow), "Arena weekly reward claimed."));
        }
        else if (selected.HelperMembers.Count > 0)
            AddLabel($"{selected.HelperMembers.Count} helpers • {selected.HelperGrade}★ Lv {selected.HelperLevel} • {_content.Raids.HelperGearStars}★ gear +{_content.Raids.HelperGearUpgrade}\nFirst two slots per party are frontline. Helpers use ordinary AI.\nThe raid can fail; private co-op lets you replace helpers with partners.", new Rect2(437, 451, 780, 85), 16, Muted);
        else if (selected.Kind == ActivityKind.Tower)
            AddLabel("Boss every tenth floor. First-clear rewards reset monthly.\nChange your team between floors; each entry keeps its team through every wave.", new Rect2(437, 451, 780, 75), 17, Muted);
        if (selected.Kind is ActivityKind.Dungeon or ActivityKind.Elemental)
            AddButton("BOSS GUIDE & STARTER TEAMS", new Rect2(437, 474, 758, 48), () => BuildDungeonGuide(selected, _activityFloor));
        if (selected.Kind == ActivityKind.Raid) AddButton("PRIVATE CO-OP", new Rect2(437, 544, 758, 36), () => { _coopActivity = selected.Id; _coopFloor = _activityFloor; ShowView(GameView.Coop); });
        string? entryReason = EncounterActions.ActivityEntryReason(_profile, selected);
        AddLabel(entryReason ?? $"Entry level {selected.MinimumTeamLevel} • Team ready", new Rect2(437, 574, 758, 29), 16, entryReason is null ? Muted : new Color("#eeaa79"));
        var enter = AddButton("ENTER", new Rect2(437, 608, 360, 48), () => { _repeatRemaining = 0; _autoEncounter = false; StartEncounter(selected.Id, null, _activityDifficulty, _activityFloor); }, accent: true);
        enter.Disabled = entryReason is not null;
        AddButton("CHOOSE TEAM", new Rect2(825, 608, 370, 48), () => ShowView(GameView.Gear));
    }

    private void BuildEncounterRoom()
    {
        if (_profile.ActiveEncounter is not { } run) { BuildEncounterOutcome(); return; }
        if (run.WorldBossRoster.Count > 0) { BuildWorldBossExpedition(); return; }
        _repeatRequest ??= run;


        string title = run.ActivityId is null ? _content.Zone(run.ZoneId!).DisplayName : ActivityService.Definition(_content, run.ActivityId).DisplayName;
        AddLabel($"{title} • {run.Difficulty} • {run.Floor}", new Rect2(24, 18, 1030, 28), 17, Gold);
        BattleSession session;
        try { session = EncounterActions.Replay(_profile, _content); }
        catch (Exception error) when (error is InvalidOperationException or InvalidDataException)
        {
            AddLabel(error.Message, new Rect2(70, 250, 1130, 100), 21, Parchment);
            AddButton("ABANDON ENCOUNTER", new Rect2(70, 450, 1130, 48), () => EncounterCommand(null, abandon: true)); return;
        }
        if (WorldActive)
        {
            ActivityDefinition? worldActivity = run.ActivityId is null ? null : ActivityService.Definition(_content, run.ActivityId);
            ZoneDefinition scene = worldActivity is null ? CampaignPresentation.Scene(_content.Zone(run.ZoneId!), run.Floor) : worldActivity.Scene!.AsZone(_content, worldActivity);
            if (!_world!.TravelTo(scene, DefaultPacksRoot()))
            {
                _autoEncounter = false;
                AddLabel("The chapter's world pack could not be loaded. Your encounter is saved.", new Rect2(70, 250, 1130, 100), 22, Parchment);
                AddButton("RETRY WORLD LOAD", new Rect2(70, 410, 540, 48), () => ShowView(GameView.Battle));
                AddButton("ABANDON ENCOUNTER", new Rect2(640, 410, 560, 48), () => EncounterCommand(null, abandon: true));
                return;
            }
            _world!.SetBattleCamera(_battleCamera);
            _world.PresentEncounter(run.Id, run.ZoneId is null ? 1 : run.Floor, session, _content, _encounterSpeed, run.Commands.Count > 0);
            _encounterVisualBusy = _world.LiveBusy;
        }
        IReadOnlyList<BattleChoice> choices = session.Choices();
        BuildPrivateBattleNotice();
        if (session.Finished)
        {
            AddLabel(_profileMessage ?? "The encounter has ended. Collect its result.", new Rect2(70, 260, 1130, 100), 21, Parchment);
            AddButton("COLLECT RESULT", new Rect2(70, 450, 1130, 48), () => EncounterCommand(new BattleCommand(true))); return;
        }
        if (_chosenSkill is null || choices.All(x => x.ActorId != _chosenSkill.ActorId || x.SkillId != _chosenSkill.SkillId))
        {
            // Each new decision starts on the actor's basic attack, including extra turns.
            _chosenSkill = choices.FirstOrDefault(choice => session.PlayerTemplates.FirstOrDefault(x => x.Id == choice.ActorId)?.SkillKit?.Skills.Any(x => x.Id == choice.SkillId && x.Slot == 1) == true) ?? choices.FirstOrDefault();
            _inspectedBattleSkill = null;
        }
        else _chosenSkill = choices.First(x => x.ActorId == _chosenSkill.ActorId && x.SkillId == _chosenSkill.SkillId);
        _armedBattleSkill = _chosenSkill?.SkillId;
        AddOverlay(new World.LiveWaveLabel(_world, session.Wave, session.EnemyWaveTemplates.Count) {
            Position = new Vector2(1090, 18), Size = new Vector2(164, 34), HorizontalAlignment = HorizontalAlignment.Right });
        bool canTarget = !_battleMenuOpen && !_autoEncounter && !_encounterVisualBusy && !_coopPending && _chosenSkill is { } selected &&
            PrivateLocalTurn(selected.ActorId) && _armedBattleSkill == selected.SkillId;
        _world?.SetBattleTargets(canTarget ? _chosenSkill!.TargetIds : [], _encounterVisualBusy ? null : _chosenSkill?.ActorId);
        if (WorldActive) AddOverlay(new World.BattleUnitOverlay(_world!, _content, id => _spellIcons?.Effect(id)));
        if (_chosenSkill is { } waiting && !PrivateLocalTurn(waiting.ActorId)) AddLabel("Waiting for the other party to act…", new Rect2(32, 640, 400, 45), 22, Gold);
        BuildBattleControls(run);
        if (!_battleMenuOpen) BuildBattleSkills(run, session, choices);
    }

    private void EncounterCommand(BattleCommand? command, bool abandon = false)
    {
        try
        {
            if (_profile.ActiveEncounter?.Coop is not null && !abandon) { SubmitPrivateAction(command!); return; }
            if (abandon && _profile.ActiveEncounter?.Coop is not null) ClosePrivateRaid();
            PlayerProfile candidate = abandon ? EncounterActions.Abandon(_profile, _content) : EncounterActions.Step(_profile, _content, command!);
            CommitProfile(candidate); _chosenSkill = null; _inspectedBattleSkill = null; _armedBattleSkill = null;
            if (candidate.ActiveEncounter is null && candidate.LastEncounter is { } complete && !abandon) _world?.PresentFinal(complete.Battle);
            if (abandon || candidate.LastEncounter is { } result && (!result.Battle.Victory || _stopOnLegendary && result.Item?.Quality == ItemQuality.Legendary)) { _autoEncounter = false; _repeatRemaining = 0; }
        }
        catch (Exception error) when (error is IOException or InvalidDataException or InvalidOperationException or OverflowException)
        { _autoEncounter = false; _profileMessage = error.Message; GD.PrintErr(error); }
        ShowView(GameView.Battle);
    }

    private void TickEncounter(double delta)
    {
        if (_view != GameView.Battle) return;
        if (TickWorldBoss(delta)) return;
        bool busy = WorldActive && _world!.LiveBusy;
        if (_encounterVisualBusy && !busy) { _encounterVisualBusy = false; ShowView(GameView.Battle); }
        _encounterVisualBusy = busy;
        if (TickPrivateBattle(delta, busy)) return;
        if (!_autoEncounter || busy) return;
        _encounterClock += delta;
        if (_encounterClock < 0.65 / _encounterSpeed) return;
        _encounterClock = 0;
        if (_profile.ActiveEncounter is not null) EncounterCommand(new BattleCommand(true, Priority: _autoPriority));
        else if (_repeatRemaining > 0 && _repeatRequest is { } request && _profile.LastEncounter?.Battle.Victory == true)
        { _repeatRemaining--; StartEncounter(request.ActivityId, request.ZoneId, request.Difficulty, request.Floor); }
        else _autoEncounter = false;
    }

    private void BuildEncounterOutcome()
    {
        EncounterOutcome? outcome = _profile.LastEncounter;
        if (outcome is null) { ShowView(GameView.Campaign); return; }
        if (outcome.WorldBoss is not null) { BuildWorldBossResult(outcome); return; }
        if (WorldActive && _world!.LiveBusy)
        {
            _encounterVisualBusy = true;
            AddOverlay(new World.BattleUnitOverlay(_world!, _content, id => _spellIcons?.Effect(id)));
            AddLabel("Resolving the final action…", new Rect2(250, 100, 780, 40), 24, Gold, align: HorizontalAlignment.Center); return;
        }
        AddPanel(new Rect2(160, 130, 960, 500), new Color("#171c25f5"), Gold, 2, 12);
        AddLabel(outcome.Battle.Victory ? "VICTORY" : "DEFEAT", new Rect2(200, 157, 880, 65), 44, Gold, align: HorizontalAlignment.Center);
        AddLabel($"{outcome.Name}\n{outcome.Battle.Turns} turns • {outcome.Battle.WavesCleared} waves cleared\n{outcome.Gold} gold • {outcome.ExperiencePerParticipant} EXP per participant",
            new Rect2(200, 241, 880, 112), 21, Parchment, align: HorizontalAlignment.Center);
        int summonerLevel = SummonerJourney.Level(_profile, _content);
        AddLabel($"+{outcome.SummonerExperience} Summoner XP • Level {summonerLevel}" + (outcome.SummonerLevelBefore > 0 && summonerLevel > outcome.SummonerLevelBefore ? " • LEVEL UP!" : ""),
            new Rect2(200, 347, 880, 24), 17, Gold, align: HorizontalAlignment.Center);
        AddButton("SUMMONER & ZONE REWARDS", new Rect2(390, 472, 500, 40), () => { _autoEncounter = false; _repeatRemaining = 0; OpenJourney(); });
        string rewards = string.Join(" • ", outcome.Materials.Select(x => $"{x.Key} ×{x.Value}"));
        if (outcome.Item is { } item) rewards += $"\n{_content.Items[item.DefinitionId].DisplayName} {Stars(item.Stars)} • {item.Quality} • {item.SetId}";
        AddLabel(rewards, new Rect2(200, 371, 880, 90), 19, Muted, align: HorizontalAlignment.Center);
        AddButton("CAMPAIGN", new Rect2(200, 526, 270, 48), () => { _autoEncounter = false; _repeatRemaining = 0; ShowView(GameView.Campaign); });
        AddButton("ACTIVITIES", new Rect2(500, 526, 270, 48), () => { _autoEncounter = false; _repeatRemaining = 0; ShowView(GameView.Activities); });
        AddButton("COLLECTION", new Rect2(800, 526, 280, 48), () => { _autoEncounter = false; _repeatRemaining = 0; ShowView(GameView.Gear); });
    }
}
