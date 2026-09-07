using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0.World;

public partial class WorldStage
{
    /// <summary>Replace a bounded region while retaining the owned character library and camera.</summary>
    public bool TravelTo(ZoneDefinition zone, string packsRoot)
    {
        if (!IsReady || _region is null) return false;
        if (_zone?.Id == zone.Id)
        {
            _zone = zone;
            if (zone.Hub is { WorldX: { } x, WorldY: { } y, WorldZ: { } z }) _hubFocus = _region.WorldToLocal((float)x, (float)y, (float)z);
            return true;
        }
        RegionPack? pack = RegionPack.Open(Path.Combine(packsRoot, zone.Id), out string? error);
        if (pack is null) { GD.PrintErr($"Travel to {zone.Id}: {error}"); return false; }
        var next = new RegionScene { Name = "Region" };
        AddChild(next);
        try { next.Load(pack, zone.Id); }
        catch (Exception exception) when (exception is IOException or InvalidDataException or InvalidOperationException)
        { next.QueueFree(); GD.PrintErr(exception); return false; }
        EndBattle();
        RegionScene previous = _region;
        RemoveChild(previous); previous.QueueFree();
        _region = next; _zone = zone; _hubMode = false;
        WorldSceneReference hub = zone.Hub!;
        _hubFocus = next.WorldToLocal((float)hub.WorldX!.Value, (float)hub.WorldY!.Value, (float)hub.WorldZ!.Value);
        StatusText = zone.DisplayName;
        return true;
    }
}
