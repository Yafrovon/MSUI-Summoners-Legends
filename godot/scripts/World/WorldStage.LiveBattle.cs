using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0.World;

public partial class WorldStage
{
    private string? _liveId;
    private int _liveSeen, _liveWave, _liveStage;
    private double _liveRemaining;
    private int _pendingWave;
    private IReadOnlyList<BattleUnitView> _pendingSnapshot = [];
    private ColorRect? _waveFade;
    private bool _waveTransition;
    public int DisplayedWave => _liveWave;
    private readonly Queue<CombatEvent[]> _liveEvents = new();
    private IReadOnlyList<IReadOnlyList<CombatUnitTemplate>> _liveWaves = [];
    private IReadOnlyList<BattleUnitView> _liveSnapshot = [];
    private readonly Dictionary<string, CombatUnitTemplate> _liveTemplates = new(StringComparer.Ordinal);
    private readonly Dictionary<string, SpellPresentationVariant> _liveSpells = new(StringComparer.Ordinal);
    private readonly List<Tween> _liveTweens = [];
    private float _liveSpeed = 1;
    public bool LiveBusy => _liveEvents.Count > 0 || _liveRemaining > 0 || _waveTransition || _pendingWave > _liveWave;

    public void PresentEncounter(string id, int locationStage, BattleSession session, GameContent content, int speed, bool resume = false)
    {
        if (!IsReady || _region is null) return;
        _liveSpeed = Math.Clamp(speed, 1, 3);
        if (_liveId != id)
        {
            SetRoster(session.PlayerTemplates);
            ShowStage(locationStage);
            _battleBounds.Clear();
            PrepareWaveRoute(locationStage, session.EnemyWaveTemplates.Count);
            if (_waveRoute.Count > 0) _waveFocus = _waveRoute[Math.Min((resume ? session.Wave : 1) - 1, _waveRoute.Count - 1)];
            _liveId = id; _liveStage = resume && _zone?.Id.StartsWith("activity-", StringComparison.Ordinal) == true && _zone.Stages.Count > 1 ? Math.Min(session.Wave, _zone.Stages.Count) : locationStage;
            _lastStage = _liveStage; ArrangeSummonsForStage(_liveStage); _liveSeen = resume ? session.Events.Count : 0;
            foreach (var summon in _summons) { summon.Dead = false; summon.Character?.SetCombatReady(true); summon.Character?.Play("Stand"); }
            _liveWaves = session.EnemyWaveTemplates;
            _liveTemplates.Clear();
            foreach (CombatUnitTemplate unit in session.PlayerTemplates) _liveTemplates[unit.Id] = unit;
            for (int wave = 0; wave < _liveWaves.Count; wave++)
                for (int i = 0; i < _liveWaves[wave].Count; i++) _liveTemplates[$"enemy-w{wave+1}-{i}-{_liveWaves[wave][i].Id}"] = _liveWaves[wave][i];
            _liveSpells.Clear(); foreach (var presentation in content.SpellPresentation.Variants) _liveSpells[presentation.SkillId] = presentation;
            var skillIds = _liveTemplates.Values.SelectMany(u => u.SkillKit?.Skills.Select(s => s.Id) ?? []).ToHashSet();
            _spellVisuals?.Preload(_liveSpells.Values.Where(r => skillIds.Contains(r.SkillId)));
            _liveSnapshot = session.PlayerTemplates.Select((x, i) => InitialView(x, x.Id, 0, i)).ToArray();
            SpawnLiveWave(resume ? session.Wave : 1);
            FrameBattleCamera();
        }
        Visible = true;
        _pendingSnapshot = session.Units; _pendingWave = session.Wave;
        QueueLive(session.Events);
        if (!LiveBusy) SettleLiveSnapshot();
    }

    public void PresentFinal(BattleResult result)
    {
        if (_liveId is not null) { _pendingSnapshot = []; QueueLive(result.Events); }
    }

    private void QueueLive(IReadOnlyList<CombatEvent> events)
    {
        var group = new List<CombatEvent>();
        foreach (CombatEvent item in events.Skip(_liveSeen))
        {
            if (group.Count > 0 && (group[0].Wave, group[0].Turn, group[0].ActorId, group[0].SkillId) != (item.Wave, item.Turn, item.ActorId, item.SkillId))
            { _liveEvents.Enqueue(group.ToArray()); group.Clear(); }
            group.Add(item);
        }
        if (group.Count > 0) _liveEvents.Enqueue(group.ToArray());
        _liveSeen = events.Count;
    }

    private void AdvanceLiveBattle(double delta)
    {
        if (_liveId is null) return;
        _liveRemaining -= delta;
        if (_liveRemaining > 0) return;
        if (_waveTransition) return;
        int nextWave = _liveEvents.Count > 0 ? _liveEvents.Peek()[0].Wave : _pendingWave;
        if (nextWave > _liveWave) { TransitionLiveWave(nextWave); return; }
        if (_liveEvents.Count == 0) { _liveRemaining = 0; SettleLiveSnapshot(); return; }
        _liveRemaining = PlayLiveAction(_liveEvents.Dequeue());
    }

    private static BattleUnitView InitialView(CombatUnitTemplate unit, string id, int side, int order) =>
        new(id, unit.DisplayName, side, order, unit.Stats.MaxHealth, unit.Stats.MaxHealth, 0,
            new Dictionary<string, int>(), []);

    private void ApplyLiveImpact(CombatEvent hit)
    {
        // Stable fighter ids include the wave; an old hit cannot affect a replacement enemy.
        _liveSnapshot = _liveSnapshot.Select(x => x.Id == hit.TargetId
            ? hit.TargetState ?? x with { Health = Math.Clamp(hit.TargetHealth, 0, x.MaxHealth) } : x).ToArray();
    }

    private void SettleLiveSnapshot()
    {
        if (_pendingWave != _liveWave || _pendingSnapshot.Count == 0) return;
        _liveSnapshot = _pendingSnapshot;
        _pendingSnapshot = [];
        SyncLiveDeaths();
    }

    private void TransitionLiveWave(int wave)
    {
        _waveTransition = true;
        if (_waveFade is null)
        {
            var layer = new CanvasLayer { Layer = 90 }; AddChild(layer);
            _waveFade = new ColorRect { Color = Colors.Black, MouseFilter = Control.MouseFilterEnum.Ignore };
            layer.AddChild(_waveFade); _waveFade.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        }
        _waveFade.Modulate = new Color(1, 1, 1, 0); _waveFade.Show();
        Tween fade = CreateTween(); _liveTweens.Add(fade);
        float travelSeconds = .85f / MathF.Sqrt(_liveSpeed);
        DepartWave(travelSeconds);
        fade.TweenInterval(travelSeconds * .35);
        fade.TweenProperty(_waveFade, "modulate:a", 1f, travelSeconds * .65).SetTrans(Tween.TransitionType.Sine);
        fade.TweenCallback(Callable.From(() =>
        {
            foreach (var summon in _summons) summon.Character?.SetCombatReady(false);
        RestoreBattleScenery();
            if (_zone?.Stages.Count > 1 && _zone.Id.StartsWith("activity-", StringComparison.Ordinal))
            {
                _liveStage = Math.Min(wave, _zone.Stages.Count); _lastStage = _liveStage;
            }
            if (_waveRoute.Count > 0) _waveFocus = _waveRoute[Math.Min(wave - 1, _waveRoute.Count - 1)];
            ArrangeSummonsForStage(_liveStage);
            SpawnLiveWave(wave); SyncLiveDeaths(); ArriveWave(travelSeconds);
        }));
        fade.TweenProperty(_waveFade, "modulate:a", 0f, travelSeconds).SetTrans(Tween.TransitionType.Sine);
        fade.TweenCallback(Callable.From(() => { _waveFade.Hide(); _waveTransition = false; }));
    }

    private void SpawnLiveWave(int wave)
    {
        if (_region is null || _enemyRoot is null || wave < 1 || wave > _liveWaves.Count) return;
        ClearEnemies(); _liveWave = wave;
        _liveSnapshot = _liveSnapshot.Where(x => x.Side == 0).Concat(_liveWaves[wave - 1].Select((x, i) =>
            InitialView(x, $"enemy-w{wave}-{i}-{x.Id}", 1, i))).ToArray();
        Vector3 focus = GroundedStageFocus(_liveStage);
        float yaw = Mathf.DegToRad(StageYawDegrees(_liveStage));
        var right = new Vector3(Mathf.Cos(yaw), 0, -Mathf.Sin(yaw));
        var forward = new Vector3(-Mathf.Sin(yaw), 0, -Mathf.Cos(yaw));
        for (int i = 0; i < _liveWaves[wave - 1].Count; i++)
        {
            CombatUnitTemplate template = _liveWaves[wave - 1][i];
            PackCharacter? source = ResolveSummonModel(template.Visual?.AssetId);
            CharacterInstance? character = source?.Instantiate(template.Element.ToString().ToLowerInvariant(), _gearAppearance, template.GearVisualIds, _playerAppearance, template.Visual?.Appearance, template.Awakened);
            character?.SetCombatReady(true);
            character?.Play("Stand");
            var body = new Node3D { Name = "LiveEnemy_" + i };
            if (character is not null) { character.Root.Scale = Vector3.One * character.Scale * (template.IsBoss ? 1.3f : 1f); body.AddChild(character.Root); }
            else body.AddChild(BuildPlaceholderEnemy(template.IsBoss));
            _enemyRoot.AddChild(body);
            if (template.IsBoss && character is not null)
            {
                // MMO raid displays can span dozens of yards. Keep battle bosses
                // large, but within the encounter space and all camera presets.
                string unitId = $"enemy-w{wave}-{i}-{template.Id}";
                _battleBounds.Remove(unitId);
                Aabb bounds = BattleBounds(unitId, body);
                float fit = Math.Min(1, Math.Min(10 / Math.Max(.01f, bounds.Size.Y),
                    18 / Math.Max(.01f, Math.Max(bounds.Size.X, bounds.Size.Z))));
                character.Root.Scale *= fit;
                _battleBounds.Remove(unitId);
            }
            if (!template.IsBoss && character is not null)
            {
                string unitId = $"enemy-w{wave}-{i}-{template.Id}";
                Aabb bounds = BattleBounds(unitId, body);
                // Small MMO creatures need a readable silhouette in a fixed battle camera.
                float grow = Math.Clamp(1.35f / Math.Max(.1f, bounds.Size.Y), 1, 1.8f);
                character.Root.Scale *= grow; _battleBounds.Remove(unitId);
            }
            ContactShadow.Attach(body, template.IsBoss ? 2.3f : .65f);
            Vector3 point = focus + forward * (_roster.Count > 5 ? 5.5f : 4f) + right * ((i - (_liveWaves[wave - 1].Count - 1) / 2f) * 3f);
            point.Y = _region.GroundHeight(point.X, point.Z, point.Y) ?? point.Y; body.Position = point; FaceDirection(body, -forward);
            _enemies.Add(new Combatant { Character = character, Body = body });
        }
        ClearIntersectingBattleScenery();

    }

    private double PlayLiveAction(CombatEvent[] events)
    {
        CombatEvent first = events[0];
        _battleActor = first.ActorId; _battleTargets.Clear();
        SkillDefinition? skill = _liveTemplates.GetValueOrDefault(first.ActorId)?.SkillKit?.Skills.FirstOrDefault(x => x.Id == first.SkillId);
        if (skill is null && _liveTemplates.GetValueOrDefault(first.ActorId)?.Raid is { } raid)
            skill = new[] { raid.Roar, raid.Transition }.FirstOrDefault(x => x.Id == first.SkillId);
        SpellPresentationVariant? recipe = first.SkillId is null ? null : _liveSpells.GetValueOrDefault(first.SkillId);
        if (recipe is null && _liveTemplates.TryGetValue(first.ActorId, out var castingUnit))
        {
            SpellPresentationVariant? palette = _liveSpells.Values.FirstOrDefault(x => x.Element == castingUnit.Element);
            if (palette is not null) recipe = palette with { SourceSpellId = skill?.SourceSpellId ?? 0, Action = BattleActionPresentation.For(skill), PhaseSources = new Dictionary<string, int>() };
        }
        double duration = Choreograph(events, skill, recipe);
        _liveTweens.RemoveAll(x => !GodotObject.IsInstanceValid(x) || !x.IsRunning());
        return duration;
    }

    private void LiveProjectile(Vector3 start, Vector3 end, SpellPresentationVariant? recipe, double duration)
    {
        if (_effectRoot is null) return;
        Color color = new(recipe?.Emitters.FirstOrDefault(x => x.Phase == "travel")?.BirthColor ?? "#cfe5ff");
        Node3D? sourced = recipe is null ? null : _spellVisuals?.Instantiate(recipe, "travel", _liveSpeed);
        Node3D projectile = sourced ?? new Node3D();
        if (sourced is null || sourced.HasMeta("audio_only"))
        {
            bool shot = recipe?.Action.Style == "shoot";
            Mesh mesh = shot ? new CylinderMesh { TopRadius = .025f, BottomRadius = .045f, Height = .85f }
                : new SphereMesh { Radius = .18f, Height = .36f };
            projectile.AddChild(new MeshInstance3D { Mesh = mesh, RotationDegrees = new Vector3(0, 0, shot ? 90 : 0),
                MaterialOverride = new StandardMaterial3D { AlbedoColor = color,
                    ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded } });
        }
        projectile.Position = start;
        FaceDirection(projectile, end - start);
        _effectRoot.AddChild(projectile); Tween tween = projectile.CreateTween(); _liveTweens.Add(tween);
        tween.TweenProperty(projectile, "position", end, duration); tween.TweenCallback(Callable.From(projectile.QueueFree));
    }

    private bool EmitSourceSpell(Vector3 point, SpellPresentationVariant? recipe, string phase, bool sound = true, Node3D? anchor = null)
    {
        if (_effectRoot is null || recipe is null || _spellVisuals is null || _effectRoot.GetChildCount() > 160) return false;
        Node3D? effect = _spellVisuals.Instantiate(recipe, phase, _liveSpeed, sound, anchor);
        if (effect is null) return false;
        effect.Position = point; _effectRoot.AddChild(effect);
        if (_camera is not null)
        {
            Vector3 viewer = _camera.GlobalPosition; viewer.Y = point.Y;
            if (viewer.DistanceSquaredTo(point) > .001f)
            {
                effect.LookAt(viewer, Vector3.Up);
                effect.Basis *= new Basis(Vector3.Up, Mathf.Pi / 2); // Source forward is +X.
            }
        }
        foreach (var follower in PackGltf.FindNodes<SpellSocketFollower>(effect)) follower.SyncNow();
        Schedule(3.5 / _liveSpeed, () => { if (GodotObject.IsInstanceValid(effect)) effect.QueueFree(); });
        return !effect.HasMeta("audio_only");
    }

    private void EmitLiveImpact(Vector3 point, SpellPresentationVariant? recipe, bool healing)
    {
        if (_effectRoot is null) return;
        SpellEmitterRecipe? settings = recipe?.Emitters.FirstOrDefault(x => x.Phase == "impact") ?? recipe?.Emitters.FirstOrDefault();
        Color color = new(settings?.BirthColor ?? (healing ? "#71d68c" : "#f2d69b"));
        var particles = new GpuParticles3D { Position = point, Amount = Math.Clamp((int)(18 * (settings?.EmissionRateMultiplier ?? 1)), 1, 144),
            Lifetime = Math.Max(.1, .55 * (settings?.LifetimeMultiplier ?? 1)) / _liveSpeed, OneShot = true, Explosiveness = 1,
            DrawPass1 = new SphereMesh { Radius = .06f, Height = .12f, Material = new StandardMaterial3D { AlbedoColor = Colors.White, VertexColorUseAsAlbedo = true,
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha, EmissionEnabled = true,
                Emission = Colors.White, EmissionEnergyMultiplier = (float)(settings?.Intensity ?? 1), ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded } },
            ProcessMaterial = new ParticleProcessMaterial { Direction = Vector3.Up, Spread = 180, Gravity = new Vector3(0, -.3f, 0),
                ColorRamp = new GradientTexture1D { Gradient = new Gradient { Offsets = [0f, .5f, 1f], Colors = [color, new Color(settings?.MidColor ?? color.ToHtml()), new Color(settings?.DeathColor ?? color.ToHtml()) with { A = 0 }] } },
                InitialVelocityMin = .3f, InitialVelocityMax = (float)(2 * (settings?.SpeedMultiplier ?? 1)),
                ScaleMin = (float)(settings?.SizeMultiplier ?? 1), ScaleMax = (float)(settings?.SizeMultiplier ?? 1) } };
        var cpu = new CpuParticles3D(); cpu.ConvertFromParticles(particles); cpu.Position = particles.Position;
        particles.Free(); _effectRoot.AddChild(cpu); cpu.Emitting = true;
        Schedule(cpu.Lifetime + .3, () => { if (GodotObject.IsInstanceValid(cpu)) cpu.QueueFree(); });
    }
    private void SyncLiveDeaths()
    {
        foreach (BattleUnitView unit in _liveSnapshot)
            if (Resolve(unit.Side, unit.Order) is { } target) { target.Dead = unit.Health <= 0; target.Character?.Play(target.Dead ? "Death" : "Stand"); }
    }
    private void EndLiveBattle()
    {
        foreach (var summon in _summons) summon.Character?.SetCombatReady(false);
        RestoreBattleScenery();
        _waveFocus = null; _waveRoute.Clear();
        _liveId = null; _liveSeen = 0; _pendingWave = 0; _pendingSnapshot = []; _liveSnapshot = []; _waveTransition = false; _waveFade?.Hide(); _liveEvents.Clear(); _liveRemaining = 0;
        foreach (Tween tween in _liveTweens) if (GodotObject.IsInstanceValid(tween) && tween.IsRunning()) tween.Kill();
        _liveTweens.Clear();
    }
}
