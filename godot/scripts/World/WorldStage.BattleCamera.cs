using Godot;
using System.Text.Json.Serialization;

namespace ScrollsAndSlots.M0.World;

[JsonConverter(typeof(JsonStringEnumConverter<BattleCameraPreset>))]
public enum BattleCameraPreset { SummonersWar, Close, Tactical }

public partial class WorldStage
{
    private BattleCameraPreset _battleCameraPreset;
    public string BattleCameraName => _battleCameraPreset.ToString();
    public void SetBattleCamera(BattleCameraPreset preset)
    {
        if (!Enum.IsDefined(preset)) preset = BattleCameraPreset.SummonersWar;
        if (_battleCameraPreset == preset) return;
        _battleCameraPreset = preset;
        if (_liveId is not null) FrameBattleCamera(true);
    }
    private void FrameBattleCamera(bool blend = false)
    {
        if (_camera is null) return;
        float distance = _roster.Count > 5 ? 34 : _roster.Count > 3 ? 16.5f : 13.5f;
        float yaw = StageYawDegrees(_liveStage), pitch = 31;
        if (_battleCameraPreset == BattleCameraPreset.SummonersWar) { yaw += 30; pitch = 32; distance += 1; }
        else if (_battleCameraPreset == BattleCameraPreset.Tactical) { yaw += 10; pitch = 55; distance += 5; }
        if (blend) _camera.GlideTo(GroundedStageFocus(_liveStage), distance, yaw, pitch, .45f);
        else _camera.LookAtFocus(GroundedStageFocus(_liveStage), distance, yaw, pitch);
    }
}
