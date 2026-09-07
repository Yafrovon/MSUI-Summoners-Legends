using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0.World;

/// <summary>
/// The 3D world under the game UI: the region slice, sun and sky, an orbit
/// camera, the player's summons walking the hub, and the battle stage that
/// replays the deterministic combat log with real creature models. The rules
/// never see any of this; it only presents content ids and coordinates.
/// </summary>
public partial class WorldStage : Node3D
{
    public const uint UnitLayer = 1u << 2;
    private const float MoveSpeed = 7.0f;
    private const double EventSpacing = 1.05;
    private const double HitDelay = 0.42;
    private const double WavePause = 2.2;
    private const float WaveAdvance = 11f;
    private const float TapSlop = 20f;
    private const float FingerRadius = 44f;

    private readonly List<Summon> _summons = new();
    private readonly List<Combatant?> _enemies = new();
    private readonly List<(double At, Action Act)> _scheduled = new();
    private RegionScene? _region;
    private OrbitCamera? _camera;
    private PackCharacter? _characters;
    private readonly Dictionary<string, PackCharacter?> _playerCharacters = new(StringComparer.Ordinal);
    private string _playerPacksRoot = "";
    private CreatureLibrary? _creatures;
    private CreatureLibrary? _activityCreatures;
    private MeshInstance3D? _selectionRing;
    private Node3D? _enemyRoot;
    private Node3D? _effectRoot;
    private ZoneDefinition? _zone;
    private string[] _teamElements = [];
    private IReadOnlyList<CombatUnitTemplate> _roster = [];
    private Vector3 _hubFocus;
    private bool _hubMode;
    private int _lastStage;
    private int _groundSnapFrames;
    private CameraOverride? _cameraOverride;
    private BattlePlayback? _battle;
    private PackGear? _gearAppearance;
    private PackAppearance? _playerAppearance;
    private PackSpellVisuals? _spellVisuals;
    private GameContent? _presentationContent;
    private float _waveYawOffset;
    private CanvasLayer? _bannerLayer;
    private Label? _banner;
    private bool _monsterMode;
    private Vector2? _pressedAt;
    private float _pointerTravel;

    public bool IsReady { get; private set; }
    public string StatusText { get; private set; } = "World not loaded";
    public int SelectedSummon { get; private set; }
    public event Action<int>? SummonSelected;

    public OrbitCamera? Camera => _camera;
    public RegionScene? Region => _region;
    public bool BattlePlaying => _battle is not null && !_battle.Finished;

    private sealed record CameraOverride(float Distance, float Yaw, float Pitch);

    private class Combatant
    {
        public required CharacterInstance? Character { get; init; }
        public required Node3D Body { get; init; }
        public bool Dead { get; set; }
    }

    private sealed class Summon : Combatant
    {
        public required string Element { get; init; }
        public Vector3? Target { get; set; }
        public double NextWander { get; set; }
    }

    private sealed class BattlePlayback
    {
        public required StageDefinition Stage { get; init; }
        public required BattleResult Result { get; init; }
        public Vector3 Focus { get; set; }
        public required Vector3 Forward { get; init; }
        public required Vector3 Right { get; init; }
        public double Clock;
        public int NextEvent;
        public int CurrentWave;
        public double NextEventAt;
        public bool Finished;
    }

    /// <summary>Load the region, character, and creature packs. Failures land in <see cref="StatusText"/>.</summary>
    public void Initialize(
        GameContent content,
        ZoneDefinition zone,
        string regionPackPath,
        string unitPackPath,
        string creaturePackPath)
    {
        _presentationContent = content;
        _zone = zone;
        _gearAppearance = PackGear.Open(Path.Combine(Path.GetDirectoryName(unitPackPath)!, "vanilla-gear"), out string? gearError);
        _gearAppearance?.BindContent(content);
        if (_gearAppearance is null) GD.PrintErr("Gear appearance pack unavailable: " + gearError);
        _playerAppearance = PackAppearance.Open(Path.Combine(Path.GetDirectoryName(unitPackPath)!, "vanilla-appearance"), out string? appearanceError);
        if (_playerAppearance is null) GD.PrintErr("Player appearance pack unavailable: " + appearanceError);
        _spellVisuals = PackSpellVisuals.Open(Path.Combine(Path.GetDirectoryName(unitPackPath)!, "vanilla-spell-visuals"), out string? spellVisualError);
        if (_spellVisuals is null) GD.PrintErr("Spell visual pack unavailable: " + spellVisualError);
        _roster = content.StarterTeam;
        _teamElements = _roster.Select(unit => unit.Element.ToString().ToLowerInvariant()).ToArray();
        try
        {
            RegionPack? pack = RegionPack.Open(regionPackPath, out string? packError);
            if (pack is null)
            {
                StatusText = $"REGION PACK REJECTED\n{regionPackPath}\n{packError}";
                return;
            }

            LoadExteriorLighting();
            _region = new RegionScene { Name = "Region" };
            AddChild(_region);
            _region.Load(pack, zone.Id);

            BuildLighting();

            _camera = new OrbitCamera { Name = "Camera", GroundHeight = (x, z) => _region.GroundHeight(x, z) };
            AddChild(_camera);

            _selectionRing = BuildSelectionRing();
            AddChild(_selectionRing);
            _enemyRoot = new Node3D { Name = "Enemies" };
            AddChild(_enemyRoot);
            _effectRoot = new Node3D { Name = "Effects" };
            AddChild(_effectRoot);
            BuildBanner();

            WorldSceneReference hub = zone.Hub
                ?? throw new InvalidDataException($"Zone '{zone.Id}' has no hub scene reference.");
            _hubFocus = _region.WorldToLocal(
                (float)(hub.WorldX ?? 0), (float)(hub.WorldY ?? 0), (float)(hub.WorldZ ?? 0));

            _playerPacksRoot = Path.GetDirectoryName(unitPackPath) ?? "";
            _characters = PackCharacter.Open(unitPackPath, out string? unitError);
            string unitLine = _characters is null
                ? $"summons unavailable: {unitError?.Split('\n')[0]}"
                : $"{content.StarterTeam.Count} summons";

            _creatures = CreatureLibrary.Open(creaturePackPath, out string? creatureError);
            _activityCreatures = CreatureLibrary.Open(Path.Combine(_playerPacksRoot, "activity-creatures"), out string? activityCreatureError);
            if (_activityCreatures is null) GD.PrintErr("Activity creature pack unavailable: " + activityCreatureError);
            string creatureLine = _creatures is null
                ? $"creatures unavailable: {creatureError?.Split('\n')[0]}"
                : $"{_creatures.Count} creatures";

            StatusText = $"{zone.DisplayName}: {_region.ChunkCount} chunks, {_region.PlacementCount} placements, {unitLine}, {creatureLine}";
            IsReady = true;
            // The app supplies the owned roster after initialization.
        }
        catch (Exception exception) when (exception is IOException or InvalidDataException or InvalidOperationException)
        {
            StatusText = $"WORLD LOAD FAILED\n{exception.Message}";
        }
    }

    /// <summary>Optional capture-time camera override: --cam-distance, --cam-yaw, --cam-pitch.</summary>
    public void SetCameraOverride(float? distance, float? yaw, float? pitch)
    {
        if (distance is null && yaw is null && pitch is null) { _cameraOverride = null; return; }
        _cameraOverride = new CameraOverride(distance ?? 30f, yaw ?? 12f, pitch ?? 30f);
    }

    /// <summary>Enter the hub. Re-entering while already there keeps camera and summons where they are.</summary>
    public void ShowHub()
    {
        if (!IsReady || _region is null || _camera is null) return;
        bool alreadyInHub = Visible && _hubMode;
        Visible = true;
        _hubMode = true;
        _monsterMode = false;
        _camera.MinDistance = 6f;
        _camera.Current = true;
        _camera.InputEnabled = true;
        EndBattle();
        if (alreadyInHub) return;
        float ground = _region.GroundHeight(_hubFocus.X, _hubFocus.Z, _hubFocus.Y) ?? _hubFocus.Y;
        // Yaw 0 puts the camera south of the focus looking north, which is
        // where the abbey stands relative to the human spawn point.
        _camera.LookAtFocus(
            new Vector3(_hubFocus.X, ground, _hubFocus.Z),
            _cameraOverride?.Distance ?? 34f,
            _cameraOverride?.Yaw ?? 12f,
            _cameraOverride?.Pitch ?? 30f);
        ArrangeSummonsAroundHub();
        UpdateSelectionRing();
    }

    /// <summary>A stage vantage with the summons lined up and no fight running.</summary>
    public void ShowStage(int stageNumber)
    {
        if (!IsReady || _region is null || _camera is null) return;
        Visible = true;
        _hubMode = false;
        _camera.Current = true;
        _camera.InputEnabled = true;
        EndBattle();
        _monsterMode = false;
        _waveYawOffset = 0f;
        _camera.MinDistance = 6f;
        _lastStage = stageNumber;
        Vector3 focus = GroundedStageFocus(stageNumber);
        _camera.LookAtFocus(
            focus,
            _cameraOverride?.Distance ?? 26f,
            _cameraOverride?.Yaw ?? StageYawDegrees(stageNumber),
            _cameraOverride?.Pitch ?? 26f);
        ArrangeSummonsForStage(stageNumber);
        foreach(var summon in _summons) { summon.Character?.SetCombatReady(true);summon.Character?.Play("Stand"); }
        UpdateSelectionRing();
    }

    /// <summary>Stage the fight the rules already resolved and replay its log.</summary>
    public void BeginBattle(StageDefinition stage, BattleResult result)
    {
        ShowStage(stage.Number);
        if (!IsReady || _region is null) return;

        Vector3 focus = GroundedStageFocus(stage.Number);
        float yaw = Mathf.DegToRad(StageYawDegrees(stage.Number));
        var right = new Vector3(Mathf.Cos(yaw), 0f, -Mathf.Sin(yaw));
        var forward = new Vector3(-Mathf.Sin(yaw), 0f, -Mathf.Cos(yaw));
        _battle = new BattlePlayback
        {
            Stage = stage,
            Result = result,
            Focus = focus,
            Forward = forward,
            Right = right,
            CurrentWave = 0,
            NextEventAt = 0.8,
        };
        foreach (Summon summon in _summons) summon.Dead = false;
        SpawnWave(1);
    }

    public void HideWorld()
    {
        Visible = false;
        if (_camera is not null) _camera.InputEnabled = false;
        EndBattle();
    }

    public void SelectSummon(int index)
    {
        if (index < 0 || index >= _summons.Count) return;
        SelectedSummon = index;
        UpdateSelectionRing();
    }

    public override void _ExitTree()
    {
        _gearAppearance?.Dispose();
        _characters?.Dispose();
        _creatures?.Dispose();
        _activityCreatures?.Dispose();
        foreach (PackCharacter? character in _playerCharacters.Values) character?.Dispose();
        _playerCharacters.Clear();
        PackTextureCache.Clear();
    }

    /// <summary>
    /// The world reacts on release, not on press, and only when the pointer
    /// barely travelled. A touch drag that orbits the camera also emits an
    /// emulated left press, motion and release, so acting on the press would
    /// make every orbit select a summon and order it to walk.
    /// </summary>
    public override void _UnhandledInput(InputEvent @event)
    {
        if (!Visible || (!_hubMode && _liveId is null) || _camera is null || _region is null) return;

        switch (@event)
        {
            case InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } press:
                _pressedAt = press.Position;
                _pointerTravel = 0f;
                return;
            case InputEventMouseMotion motion when _pressedAt is not null:
                _pointerTravel += motion.Relative.Length();
                return;
            case InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: false } release
                when _pressedAt is not null:
                Vector2 pressedAt = _pressedAt.Value;
                float travel = _pointerTravel;
                _pressedAt = null;
                if (travel > TapSlop || pressedAt.DistanceTo(release.Position) > TapSlop) return;
                if (_liveId is not null) TapBattleUnit(release.Position); else Tap(release.Position);
                return;
            default:
                return;
        }
    }

    private void Tap(Vector2 point)
    {
        if (_camera is null || _region is null) return;

        Vector3 from = _camera.ProjectRayOrigin(point);
        Vector3 direction = _camera.ProjectRayNormal(point);
        PhysicsDirectSpaceState3D space = GetWorld3D().DirectSpaceState;

        var unitQuery = PhysicsRayQueryParameters3D.Create(from, from + direction * 600f, UnitLayer);
        var unitHit = space.IntersectRay(unitQuery);
        if (_hubMode && unitHit.Count > 0 && unitHit["collider"].As<Node>() is { } service && service.HasMeta("refuge_service"))
        { RefugeServiceSelected?.Invoke(service.GetMeta("refuge_service").AsString()); GetViewport().SetInputAsHandled(); return; }
        int index = unitHit.Count > 0 && unitHit["collider"].As<Node>() is StaticBody3D body
            ? _summons.FindIndex(s => s.Body == body)
            : NearestSummonOnScreen(point);
        if (index >= 0)
        {
            SelectSummon(index);
            SummonSelected?.Invoke(index);
            GetViewport().SetInputAsHandled();
            return;
        }

        var groundQuery = PhysicsRayQueryParameters3D.Create(from, from + direction * 600f, RegionScene.TerrainLayer);
        var groundHit = space.IntersectRay(groundQuery);
        if (groundHit.Count > 0 && SelectedSummon < _summons.Count)
        {
            var target = (Vector3)groundHit["position"];
            if (_region.Bounds.HasPoint(new Vector3(target.X, _region.Bounds.Position.Y, target.Z)))
            {
                _summons[SelectedSummon].Target = target;
                _summons[SelectedSummon].Character?.Play("Run");
                GetViewport().SetInputAsHandled();
            }
        }
    }

    /// <summary>
    /// A summon's capsule is only a few dozen pixels wide at hub distance, well
    /// under a fingertip, so a near miss still counts as picking the closest one.
    /// </summary>
    private int NearestSummonOnScreen(Vector2 point)
    {
        if (_camera is null) return -1;
        int nearest = -1;
        float best = FingerRadius;
        for (int index = 0; index < _summons.Count; index++)
        {
            Summon summon = _summons[index];
            Vector3 head = summon.Body.GlobalPosition + Vector3.Up * 1.1f;
            if (_camera.IsPositionBehind(head)) continue;
            float distance = _camera.UnprojectPosition(head).DistanceTo(point);
            if (distance >= best) continue;
            best = distance;
            nearest = index;
        }
        return nearest;
    }

    public override void _Process(double delta)
    {
        if (!Visible) return;
        UpdateExteriorLighting(delta);
        WanderRefuge(delta);
        AdvanceBattle(delta);
        AdvanceLiveBattle(delta);
        RunScheduled(delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!Visible || _region is null) return;

        // Terrain collision only answers raycasts once the physics server has
        // seen the shapes, so anything placed during load is snapped to the
        // ground on the first physics frames instead.
        if (_groundSnapFrames > 0)
        {
            _groundSnapFrames--;
            var portraitBody = _monsterMode && _summons.Count > 0 ? _summons[Math.Clamp(SelectedSummon, 0, _summons.Count - 1)].Body : null;
            float portraitY = portraitBody?.Position.Y ?? 0;
            foreach (Summon summon in _summons) SnapToGround(summon.Body);
            foreach (Combatant? enemy in _enemies) if (enemy is not null) SnapToGround(enemy.Body);
            if (_camera is not null)
            {
                float? ground = _region.GroundHeight(_camera.Focus.X, _camera.Focus.Z, _camera.Focus.Y);
                if (ground is not null)
                    _camera.LookAtFocus(new Vector3(_camera.Focus.X, portraitBody is null ? ground.Value : _camera.Focus.Y + portraitBody.Position.Y - portraitY, _camera.Focus.Z), _camera.Distance,
                        Mathf.RadToDeg(_camera.Yaw), Mathf.RadToDeg(_camera.Pitch));
            }
        }

        foreach (Summon summon in _summons)
        {
            if (summon.Target is not Vector3 target) continue;
            Vector3 position = summon.Body.Position;
            var flat = new Vector3(target.X - position.X, 0f, target.Z - position.Z);
            float distance = flat.Length();
            if (distance < 0.25f)
            {
                summon.Target = null;
                summon.Character?.Play("Stand");
                continue;
            }
            Vector3 step = flat / distance * MathF.Min(distance, MoveSpeed * (float)delta);
            Vector3 next = position + step;
            next.Y = _region.GroundHeight(next.X, next.Z, next.Y) ?? position.Y;
            summon.Body.Position = next;
            FaceDirection(summon.Body, flat);
        }
        UpdateSelectionRing();
    }

    // ── Battle playback ─────────────────────────────────────────────────────

    private void AdvanceBattle(double delta)
    {
        if (_battle is null || _battle.Finished) return;
        _battle.Clock += delta;
        IReadOnlyList<CombatEvent> events = _battle.Result.Events;

        while (_battle.NextEvent < events.Count && _battle.Clock >= _battle.NextEventAt)
        {
            CombatEvent combat = events[_battle.NextEvent];
            if (combat.Wave != _battle.CurrentWave)
            {
                if (_battle.CurrentWave != 0)
                {
                    // Wave transition: the fallen stay down while the banner
                    // shows and the camera swings to a fresh angle; the next
                    // wave walks in and the corpses are cleared as it engages.
                    BeginWaveTransition(combat.Wave);
                    _battle.NextEventAt = _battle.Clock + WavePause;
                    _battle.CurrentWave = combat.Wave;
                    break;
                }
                _battle.CurrentWave = combat.Wave;
                ShowBanner(_battle.Stage.Kind == StageKind.Boss ? "BOSS" : "WAVE 1", 1.1);
            }

            var action = new List<CombatEvent> { combat };
            _battle.NextEvent++;
            while (_battle.NextEvent < events.Count &&
                (events[_battle.NextEvent].Wave, events[_battle.NextEvent].Turn, events[_battle.NextEvent].ActorId, events[_battle.NextEvent].SkillId) ==
                (combat.Wave, combat.Turn, combat.ActorId, combat.SkillId)) action.Add(events[_battle.NextEvent++]);
            _liveSpeed = 1;
            SkillDefinition? skill = _presentationContent?.SkillKits.Values.SelectMany(x => x.Skills).FirstOrDefault(x => x.Id == combat.SkillId);
            SpellPresentationVariant? recipe = _presentationContent?.SpellPresentation.Variants.FirstOrDefault(x => x.SkillId == combat.SkillId);
            _battle.NextEventAt = _battle.Clock + Choreograph(action.ToArray(), skill, recipe);
        }

        if (_battle.NextEvent >= events.Count && _battle.Clock >= _battle.NextEventAt)
        {
            _battle.Finished = true;
            if (_battle.Result.Victory)
            {
                foreach (Summon summon in _summons) if (!summon.Dead) summon.Character?.Play("Stand");
            }
        }
    }

    private static string PickAttack(CharacterInstance? character)
    {
        if (character is null) return "Stand";
        if (character.Has("Attack1H")) return "Attack1H";
        if (character.Has("AttackUnarmed")) return "AttackUnarmed";
        if (character.Has("Attack2H")) return "Attack2H";
        return "Stand";
    }

    private Combatant? Resolve(int side, int order)
    {
        if (side == 0) return order < _summons.Count ? _summons[order] : null;
        return order < _enemies.Count ? _enemies[order] : null;
    }

    private void SpawnWave(int wave)
    {
        if (_battle is null || _region is null || _enemyRoot is null) return;
        StageDefinition stage = _battle.Stage;
        int count = Math.Max(1, stage.EnemyCountPerWave);
        IReadOnlyList<EncounterUnitTemplate> roster = stage.EnemyRoster ?? [];

        for (int i = 0; i < count; i++)
        {
            // The simulator gives the boss slot to the first enemy only; the rest are its adds.
            bool boss = stage.Kind == StageKind.Boss && i == 0;
            // Same selection the simulator uses, so the log's (side, order)
            // pairs land on the creature the rules actually fought.
            EncounterUnitTemplate? authored = stage.Waves is { } waves
                ? waves[wave - 1][i]
                : roster.Count == 0
                    ? null
                    : roster[(stage.Number - 1 + wave - 1 + i) % roster.Count];
            string? assetId = boss ? stage.BossVisual?.AssetId : authored?.Visual?.AssetId;

            CharacterInstance? character = assetId is not null && _creatures?.Get(assetId) is { } prototype
                ? prototype.Instantiate(null)
                : null;
            if (assetId is not null && character is null)
                GD.PushWarning($"Creature pack has no '{assetId}'; stage {stage.Number} falls back to a capsule.");

            var body = new Node3D { Name = $"Enemy_w{wave}_{i}" };
            if (character is not null)
            {
                character.Root.Scale = Vector3.One * character.Scale * (boss ? 1.15f : 1f);
                body.AddChild(character.Root);
            }
            else
            {
                body.AddChild(BuildPlaceholderEnemy(boss));
            }
            _enemyRoot.AddChild(body);

            Vector3 spot = _battle.Focus + _battle.Forward * (boss ? 7.5f : 6.5f)
                + _battle.Right * ((i - (count - 1) / 2f) * 3.2f);
            spot.Y = _region.GroundHeight(spot.X, spot.Z, spot.Y) ?? spot.Y;
            body.Position = spot;
            FaceDirection(body, -_battle.Forward);
            _enemies.Add(new Combatant { Character = character, Body = body });
        }
        _groundSnapFrames = 3;
    }

    /// <summary>
    /// Between waves the party advances: the fight moves a stretch further
    /// along the arena's forward line, the summons run to their new marks,
    /// the camera follows with a slight turn, and the next wave stands
    /// waiting ahead. The fallen stay where they dropped until the party
    /// has moved on.
    /// </summary>
    private void BeginWaveTransition(int wave)
    {
        if (_battle is null || _camera is null || _region is null) return;
        var fallen = _enemies.ToList();
        _enemies.Clear();
        ShowBanner($"WAVE {wave}", 1.3);

        Vector3 next = _battle.Focus + _battle.Forward * WaveAdvance;
        next.Y = _region.GroundHeight(next.X, next.Z, next.Y) ?? _battle.Focus.Y;
        _battle.Focus = next;
        _waveYawOffset += 12f;
        float yaw = StageYawDegrees(_battle.Stage.Number);
        _camera.GlideTo(next, _camera.Distance, yaw, Mathf.RadToDeg(_camera.Pitch), (float)(WavePause * 0.8));

        for (int index = 0; index < _summons.Count; index++)
        {
            Summon summon = _summons[index];
            if (summon.Dead) continue;
            Vector3 mark = next - _battle.Forward * 6f + _battle.Right * ((index - (_summons.Count - 1) / 2f) * 2.6f);
            mark.Y = _region.GroundHeight(mark.X, mark.Z, mark.Y) ?? mark.Y;
            summon.Target = mark;
            summon.Character?.Play("Run");
        }

        SpawnWave(wave);
        Schedule(WavePause - 0.1, () =>
        {
            foreach (Combatant? corpse in fallen) corpse?.Body.QueueFree();
            foreach (Summon summon in _summons)
            {
                if (summon.Dead) continue;
                summon.Target = null;
                summon.Character?.Play("Stand");
                FaceDirection(summon.Body, _battle.Forward);
            }
        });
    }

    private void ClearEnemies()
    {
        foreach (Combatant? enemy in _enemies) enemy?.Body.QueueFree();
        _enemies.Clear();
    }

    private void BuildBanner()
    {
        _bannerLayer = new CanvasLayer { Name = "BattleBanner", Layer = 5 };
        _banner = new Label
        {
            Text = string.Empty,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Modulate = new Color(1f, 1f, 1f, 0f),
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        _banner.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _banner.OffsetTop = -120;
        _banner.AddThemeFontSizeOverride("font_size", 58);
        _banner.AddThemeColorOverride("font_color", new Color("#f3e7c5"));
        _banner.AddThemeColorOverride("font_shadow_color", new Color(0f, 0f, 0f, 0.8f));
        _banner.AddThemeConstantOverride("shadow_offset_x", 2);
        _banner.AddThemeConstantOverride("shadow_offset_y", 3);
        _bannerLayer.AddChild(_banner);
        AddChild(_bannerLayer);
    }

    private void ShowBanner(string text, double seconds)
    {
        if (_banner is null) return;
        _banner.Text = text;
        _banner.Modulate = new Color(1f, 1f, 1f, 0f);
        var tween = _banner.CreateTween();
        tween.TweenProperty(_banner, "modulate:a", 1f, 0.2);
        tween.TweenInterval(seconds);
        tween.TweenProperty(_banner, "modulate:a", 0f, 0.35);
    }

    /// <summary>
    /// Close-up on one summon for the roster screen: no click-to-move, the
    /// camera at chest height, the summon turned to face it.
    /// </summary>
    public void ShowMonster(int index)
    {
        if (!IsReady || _region is null || _camera is null) return;
        Visible = true;
        _hubMode = false;
        _monsterMode = true;
        _camera.Current = true;
        _camera.InputEnabled = true;
        EndBattle();
        if (_summons.Count == 0)
        {
            SelectedSummon = index;
            return;
        }
        SelectSummon(index);
        Summon summon = _summons[Math.Clamp(index, 0, _summons.Count - 1)];
        // Battle positions belong to the previous region origin, never the home preview.
        ArrangeSummonsAroundHub();
        summon.Target = null;
        summon.Character?.Play("Stand");
        FaceDirection(summon.Body, new Vector3(0f, 0f, 1f));
        Vector3 focus = summon.Body.Position + new Vector3(0f, 1.15f, 0f);
        _camera.MinDistance = 2.5f;
        _camera.LookAtFocus(focus, 5.2f, 0f, 9f);
        UpdateSelectionRing();
    }

    public object MonsterPreviewDiagnostics()
    {
        Node3D? body = _monsterMode && _summons.Count > 0 ? _summons[Math.Clamp(SelectedSummon, 0, _summons.Count - 1)].Body : null;
        float? ground = body is null ? null : _region?.GroundHeight(body.Position.X, body.Position.Z, body.Position.Y);
        return new { region = _region?.RegionId, preview = _monsterMode, supported = ground.HasValue,
            groundError = ground.HasValue && body is not null ? Math.Abs(body.Position.Y - ground.Value) : (float?)null,
            cameraFocus = _camera?.Focus.ToString(), position = body?.Position.ToString() };
    }

    private void EndBattle()
    {
        _battle = null;
        if (_refugeRoot is not null) _refugeRoot.Visible = false;
        EndLiveBattle();
        _scheduled.Clear();
        foreach (Summon summon in _summons) summon.Body.Visible = true;
        ClearEnemies();
        if (_effectRoot is not null)
            foreach (Node child in _effectRoot.GetChildren()) child.QueueFree();
    }

    private void Schedule(double delay, Action action) => _scheduled.Add((delay, action));

    private void RunScheduled(double delta)
    {
        if (_scheduled.Count == 0) return;
        var previous = _scheduled.ToArray(); _scheduled.Clear();
        foreach (var item in previous.Where(x => x.At > delta)) _scheduled.Add((item.At - delta, item.Act));
        // Stable chronological order also preserves multiple hits/deaths when
        // a slow frame crosses several markers at once.
        foreach (var item in previous.Where(x => x.At <= delta).OrderBy(x => x.At)) item.Act();
    }

    private void SpawnDamageNumber(Vector3 at, int damage, bool critical, bool glancing, bool crushing)
    {
        if (_effectRoot is null) return;
        var label = new Label3D
        {
            Text = damage < 0 ? $"+{-damage}" : critical ? $"{damage}!" : damage.ToString(),
            FontSize = critical ? 96 : 64,
            Modulate = damage < 0 ? new Color("#71d68c") : critical ? new Color(1f, 0.82f, 0.25f) : glancing ? new Color(0.8f, 0.8f, 0.85f) : crushing ? new Color(1f, 0.5f, 0.3f) : Colors.White,
            OutlineSize = 12,
            OutlineModulate = new Color(0f, 0f, 0f, 0.85f),
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            NoDepthTest = true,
            PixelSize = 0.012f,
            Position = at + new Vector3(0f, 2.6f, 0f),
        };
        _effectRoot.AddChild(label);
        var tween = label.CreateTween();
        tween.TweenProperty(label, "position", label.Position + new Vector3(0f, 1.8f, 0f), 1.1);
        tween.Parallel().TweenProperty(label, "modulate:a", 0f, 1.1).SetDelay(0.35);
        tween.TweenCallback(Callable.From(label.QueueFree));
    }

    private static Node3D BuildPlaceholderEnemy(bool boss)
    {
        var mesh = new MeshInstance3D
        {
            Mesh = new CapsuleMesh { Radius = boss ? 0.8f : 0.5f, Height = boss ? 3.2f : 2f },
            Position = new Vector3(0f, boss ? 1.6f : 1f, 0f),
            MaterialOverride = new StandardMaterial3D { AlbedoColor = new Color(0.45f, 0.35f, 0.3f) },
        };
        return mesh;
    }

    // ── Summons and layout ──────────────────────────────────────────────────

    private PackCharacter? ResolveSummonModel(string? assetId)
    {
        if (assetId is null) return null;
        if (assetId == "models/vanilla/human-male") return _characters;
        if (assetId.StartsWith("models/vanilla/creature/", StringComparison.Ordinal)) return _creatures?.Get(assetId) ?? _activityCreatures?.Get(assetId);
        if (!System.Text.RegularExpressions.Regex.IsMatch(assetId, "^models/vanilla/(human|dwarf|gnome|night-elf|orc|troll|tauren|undead)-(male|female)$"))
            return null;
        if (_playerCharacters.TryGetValue(assetId, out PackCharacter? cached)) return cached;
        string folder = "vanilla-" + assetId["models/vanilla/".Length..];
        PackCharacter? loaded = PackCharacter.Open(Path.Combine(_playerPacksRoot, folder), out string? error);
        if (loaded is null) GD.PrintErr($"Summon model unavailable: {assetId}: {error}");
        _playerCharacters[assetId] = loaded;
        return loaded;
    }

    public void SetRoster(IReadOnlyList<CombatUnitTemplate> roster)
    {
        if (!IsReady) return;
        bool same = roster.Select(x => (x.Id, x.Element, x.Visual?.AssetId, x.Visual?.Appearance, string.Join(';', x.GearVisualIds)))
            .SequenceEqual(_roster.Select(x => (x.Id, x.Element, x.Visual?.AssetId, x.Visual?.Appearance, string.Join(';', x.GearVisualIds))));
        if (same && _summons.Count == roster.Count) return;
        EndBattle();
        foreach (Summon summon in _summons)
        {
            RemoveChild(summon.Body);
            summon.Body.QueueFree();
        }
        _summons.Clear();
        _roster = roster.ToArray();
        _teamElements = roster.Select(x => x.Element.ToString().ToLowerInvariant()).ToArray();
        SelectedSummon = Math.Clamp(SelectedSummon, 0, Math.Max(0, roster.Count - 1));
        SpawnSummons(roster.Count);
    }

    private void SpawnSummons(int count)
    {
        if (_region is null || _zone is null) return;
        string[] elements = _teamElements.Length > 0 ? _teamElements : ["fire", "water", "earth", "light", "dark"];
        for (int index = 0; index < count; index++)
        {
            string element = elements[index % elements.Length];
            string? assetId = _roster[index].Visual?.AssetId;
            PackCharacter? model = ResolveSummonModel(assetId);
            CharacterInstance? character = model?.Instantiate(element, _gearAppearance, _roster[index].GearVisualIds, _playerAppearance, _roster[index].Visual?.Appearance, _roster[index].Awakened);
            var body = new StaticBody3D
            {
                Name = $"Summon_{index}_{element}",
                CollisionLayer = UnitLayer,
                CollisionMask = 0,
            };
            var shape = new CollisionShape3D
            {
                Shape = new CapsuleShape3D { Radius = 0.55f, Height = 2.2f },
                Position = new Vector3(0f, 1.1f, 0f),
            };
            body.AddChild(shape);
            if (character is not null)
            {
                character.Root.Scale = Vector3.One * character.Scale;
                body.AddChild(character.Root);
            }
            else body.AddChild(BuildPlaceholderEnemy(false));
            AddChild(body);
            ContactShadow.Attach(body);
            _summons.Add(new Summon { Character = character, Body = body, Element = element });
        }

        // Spawning is deferred past _Ready, so whichever view was requested
        // first has already run its layout; replay it for the new bodies.
        if (_hubMode) ArrangeSummonsAroundHub();
        else if (_monsterMode)
        {
            ArrangeSummonsAroundHub();
            ShowMonster(SelectedSummon);
        }
        else if (_lastStage > 0) ArrangeSummonsForStage(_lastStage);
        UpdateSelectionRing();
    }

    private void ArrangeSummonsAroundHub()
    {
        if (_region is null) return;
        // A loose arc south of the focus, everyone facing the camera.
        for (int index = 0; index < _summons.Count; index++)
        {
            float angle = Mathf.DegToRad(30f + index * 30f);
            var spot = new Vector3(
                _hubFocus.X + Mathf.Cos(angle) * 6.5f,
                _hubFocus.Y,
                _hubFocus.Z + Mathf.Sin(angle) * 4.5f);
            PlaceSummon(_summons[index], spot, new Vector3(0f, 0f, 1f));
        }
    }

    /// <summary>
    /// Camera yaw for a stage: look outward from the hub across the arena, so
    /// the enemies stand against the valley rather than the abbey courtyard.
    /// </summary>
    private float StageYawDegrees(int stageNumber)
    {
        if (_zone?.Stages.FirstOrDefault(x => x.Number == stageNumber)?.Arena is { } authored) return (float)authored.ViewYawDegrees + _waveYawOffset;
        RegionScene.Arena? arena = StageArena(stageNumber);
        if (arena is not null && arena.HasViewYaw) return arena.ViewYawDegrees + _waveYawOffset;
        Vector3 focus = StageFocus(stageNumber);
        var away = new Vector3(focus.X - _hubFocus.X, 0f, focus.Z - _hubFocus.Z);
        if (away.LengthSquared() < 1f) return 150f + stageNumber * 9f;
        // Camera sits at focus + (sin yaw, ., cos yaw) * d, i.e. opposite the
        // direction it looks; looking along `away` means sitting at -away.
        return Mathf.RadToDeg(Mathf.Atan2(-away.X, -away.Z));
    }

    private void ArrangeSummonsForStage(int stageNumber)
    {
        if (_region is null) return;
        Vector3 focus = GroundedStageFocus(stageNumber);
        float yaw = Mathf.DegToRad(StageYawDegrees(stageNumber));
        var right = new Vector3(Mathf.Cos(yaw), 0f, -Mathf.Sin(yaw));
        var forward = new Vector3(-Mathf.Sin(yaw), 0f, -Mathf.Cos(yaw));
        for (int index = 0; index < _summons.Count; index++)
        {
            Vector3 spot = focus - forward * (_roster.Count > 5 ? 6f : 4f) + right * ((index - (_summons.Count - 1) / 2f) * 2.6f);
            if (_roster.Count > 15) spot = focus - forward * (5f + index / 5 * 2.5f) + right * ((index % 5 - 2) * 3f);
            if (_roster.Any(x => x.RaidFrontline))
            {
                CombatUnitTemplate unit = _roster[index];
                int[] row = Enumerable.Range(0, _roster.Count).Where(i => _roster[i].PartyIndex == unit.PartyIndex && _roster[i].RaidFrontline == unit.RaidFrontline).ToArray();
                float offset = (Array.IndexOf(row, index) - (row.Length - 1) / 2f) * 2.1f;
                spot = focus - forward * (unit.RaidFrontline ? 5f : 8.5f) + right * ((unit.PartyIndex - 1) * 8f + offset);
            }
            PlaceSummon(_summons[index], spot, forward);
        }
    }

    private void PlaceSummon(Summon summon, Vector3 spot, Vector3 facing)
    {
        if (_region is null) return;
        summon.Target = null;
        summon.Dead = false;
        summon.Character?.Play("Stand");
        spot.Y = _region.GroundHeight(spot.X, spot.Z, spot.Y) ?? spot.Y;
        summon.Body.Position = spot;
        FaceDirection(summon.Body, facing);
        _groundSnapFrames = 3;
    }

    private void SnapToGround(Node3D body)
    {
        if (_region is null) return;
        Vector3 position = body.Position;
        float? ground = _region.GroundHeight(position.X, position.Z, position.Y);
        if (ground is not null) body.Position = new Vector3(position.X, ground.Value, position.Z);
    }

    /// <summary>WoW models face +X; rotate about Y so +X points along the direction.</summary>
    private static void FaceDirection(Node3D node, Vector3 direction)
    {
        if (direction.LengthSquared() < 1e-6f) return;
        node.Rotation = new Vector3(0f, Mathf.Atan2(-direction.Z, direction.X), 0f);
    }

    private Vector3 GroundedStageFocus(int stageNumber)
    {
        Vector3 focus = StageFocus(stageNumber);
        if (_region is not null) focus.Y = _region.GroundHeight(focus.X, focus.Z, focus.Y) ?? focus.Y;
        return focus;
    }

    /// <summary>
    /// Where a stage is fought. Surveyed arenas are ordered by bearing around
    /// the hub and dealt out across stages 1-17 so a run through the campaign
    /// walks the whole valley; the boss takes the most open arena. Without a
    /// survey the vantages fan out procedurally and clamp to the slice.
    /// </summary>
    private RegionScene.Arena? StageArena(int stageNumber)
    {
        if (_region is null) return null;
        IReadOnlyList<RegionScene.Arena> arenas = _region.Arenas;
        if (arenas.Count == 0) return null;
        int finale = _zone?.Stages.Count ?? 18;
        if (stageNumber >= finale)
            return arenas.OrderBy(a => a.ViewObstruction).ThenByDescending(a => a.NearestObstacle).ThenBy(a => a.Score).First();

        var byBearing = arenas
            .Where(a => (a.Position - _hubFocus).LengthSquared() > 12f * 12f)
            .OrderBy(a => Mathf.Atan2(a.Position.Z - _hubFocus.Z, a.Position.X - _hubFocus.X))
            .ToList();
        if (byBearing.Count == 0) byBearing = arenas.ToList();
        int index = (int)Math.Floor((stageNumber - 1) * byBearing.Count / (double)(finale - 1));
        return byBearing[Math.Clamp(index, 0, byBearing.Count - 1)];
    }

    private Vector3 StageFocus(int stageNumber)
    {
        if (_region is null) return _hubFocus;
        if (_liveId is not null && _waveFocus is { } waveFocus) return waveFocus;
        if (_zone?.Stages.FirstOrDefault(x => x.Number == stageNumber)?.Arena is { } authored)
            return _region.WorldToLocal((float)authored.WorldX, (float)authored.WorldY, (float)authored.WorldZ);
        RegionScene.Arena? arena = StageArena(stageNumber);
        if (arena is not null) return arena.Position;

        float angle = Mathf.DegToRad(-30f + stageNumber * 19f);
        float radius = 45f + (stageNumber % 5) * 22f;
        var focus = new Vector3(_hubFocus.X + Mathf.Cos(angle) * radius, _hubFocus.Y, _hubFocus.Z + Mathf.Sin(angle) * radius);
        Aabb bounds = _region.Bounds;
        focus.X = Mathf.Clamp(focus.X, bounds.Position.X + 20f, bounds.End.X - 20f);
        focus.Z = Mathf.Clamp(focus.Z, bounds.Position.Z + 20f, bounds.End.Z - 20f);
        return focus;
    }

    private void UpdateSelectionRing()
    {
        if (_selectionRing is null) return;
        if (SelectedSummon >= _summons.Count || !_hubMode)
        {
            _selectionRing.Visible = false;
            return;
        }
        _selectionRing.Visible = Visible;
        _selectionRing.Position = _summons[SelectedSummon].Body.Position + new Vector3(0f, 0.06f, 0f);
    }

    private void BuildLighting()
    {
        _skyPalette = new ProceduralSkyMaterial();
        _environment = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Sky, Sky = new Sky { SkyMaterial = _skyPalette },
            AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightEnergy = 1,
            TonemapMode = Godot.Environment.ToneMapper.Linear, FogEnabled = false,
        };
        AddChild(new WorldEnvironment { Name = "Environment", Environment = _environment });
        UpdateExteriorLighting(1);
    }
    private static MeshInstance3D BuildSelectionRing()
    {
        return new MeshInstance3D
        {
            Name = "SelectionRing",
            Mesh = new TorusMesh { InnerRadius = 0.75f, OuterRadius = 0.95f, Rings = 24, RingSegments = 6 },
            MaterialOverride = new StandardMaterial3D
            {
                AlbedoColor = new Color(0.98f, 0.85f, 0.35f),
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            },
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            Visible = false,
        };
    }
}
