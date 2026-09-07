using Godot;

namespace ScrollsAndSlots.M0.World;

public partial class WorldStage
{
    private Vector3? _waveFocus;
    private readonly List<Vector3> _waveRoute = [];
    public object WaveTravelDiagnostics => new { wave = _liveWave, transitioning = _waveTransition,
        focus = _waveFocus is { } p ? new[] { p.X, p.Y, p.Z } : null,
        route = _waveRoute.Select(p => new[] { p.X, p.Y, p.Z }).ToArray() };

    private void PrepareWaveRoute(int stage, int count)
    {
        _waveFocus = null; _waveRoute.Clear();
        if (_region is null || _zone is null || _zone.Id.StartsWith("activity-", StringComparison.Ordinal)) return;
        Vector3 start = GroundedStageFocus(stage);
        float yaw = Mathf.DegToRad(StageYawDegrees(stage));
        Vector3 forward = new(-Mathf.Sin(yaw), 0, -Mathf.Cos(yaw));
        var candidates = _region.Arenas.Select(a => a.Position)
            .Concat(_zone.Stages.Select(s => StageFocus(s.Number))).Distinct().ToList();
        _waveRoute.Add(start);
        for (int wave = 1; wave < count; wave++)
        {
            Vector3 previous = _waveRoute[^1];
            var next = candidates.Where(p => _waveRoute.All(used => used.DistanceTo(p) >= 14))
                .OrderBy(p => p.DistanceTo(previous) + Math.Max(0, -(p - previous).Dot(forward)) * 4)
                .Cast<Vector3?>().FirstOrDefault();
            if (next is null) break;
            _waveRoute.Add(next.Value);
        }
        _waveFocus = start;
    }

    private void DepartWave(float seconds)
    {
        float yaw = Mathf.DegToRad(StageYawDegrees(_liveStage));
        Vector3 forward = new(-Mathf.Sin(yaw), 0, -Mathf.Cos(yaw));
        foreach (var actor in _summons.Where(s => !s.Dead))
            RunTo(actor, actor.Body.Position, actor.Body.Position + forward * 4.5f, seconds, _liveSpeed);
        if (_camera is not null)
            _camera.GlideTo(_camera.Focus + forward * 3, _camera.Distance, Mathf.RadToDeg(_camera.Yaw), Mathf.RadToDeg(_camera.Pitch), seconds);
    }

    private void ArriveWave(float seconds)
    {
        float yaw = Mathf.DegToRad(StageYawDegrees(_liveStage));
        Vector3 forward = new(-Mathf.Sin(yaw), 0, -Mathf.Cos(yaw));
        foreach (var actor in _summons.Where(s => !s.Dead))
        {
            Vector3 destination = actor.Body.Position;
            actor.Body.Position -= forward * 3;
            RunTo(actor, actor.Body.Position, destination, seconds, _liveSpeed,
                () => { if (!actor.Dead) actor.Character?.Play("Stand"); });
        }
        FrameBattleCamera();
        if (_camera is not null)
        {
            Vector3 destination = _camera.Focus;
            _camera.LookAtFocus(destination - forward * 2.5f, _camera.Distance, Mathf.RadToDeg(_camera.Yaw), Mathf.RadToDeg(_camera.Pitch));
            _camera.GlideTo(destination, _camera.Distance, Mathf.RadToDeg(_camera.Yaw), Mathf.RadToDeg(_camera.Pitch), seconds);
        }
    }
}
