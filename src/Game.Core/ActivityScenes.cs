namespace ScrollsAndSlots.Game.Core;

public sealed record ActivityScene(string RegionId, double WorldX, double WorldY, double WorldZ, double ViewYawDegrees, string Source)
{
    public IReadOnlyList<ActivityRoom> Rooms { get; init; } = [];
    public void Validate()
    {
        foreach (var room in Rooms) room.Validate();
        if (!System.Text.RegularExpressions.Regex.IsMatch(RegionId, "^[a-z0-9]+(-[a-z0-9]+)*$") ||
            new[] { WorldX, WorldY, WorldZ, ViewYawDegrees }.Any(x => !double.IsFinite(x)) || string.IsNullOrWhiteSpace(Source)) throw new InvalidDataException("Invalid activity world scene.");
    }
    public ZoneDefinition AsZone(GameContent content, ActivityDefinition activity)
    {
        StageDefinition stage = content.Zone("elwynn-northshire").Stages[0] with { ZoneId = RegionId, Number = 1,
            Arena = new StageArenaReference { ArenaIndex = 0, WorldX = WorldX, WorldY = WorldY, WorldZ = WorldZ, ViewYawDegrees = ViewYawDegrees, Source = Source } };
        var stages = Rooms.Count == 0 ? new[] { stage } : Rooms.Select((room, i) => stage with {
            Number = i + 1, Arena = new StageArenaReference { ArenaIndex = i, WorldX = room.WorldX,
                WorldY = room.WorldY, WorldZ = room.WorldZ, ViewYawDegrees = room.ViewYawDegrees,
                Source = Source + "; " + room.Name } }).ToArray();
        return new ZoneDefinition(RegionId, activity.DisplayName, true, stages, new WorldSceneReference { WorldX = WorldX, WorldY = WorldY, WorldZ = WorldZ });
    }
}

public sealed record ActivityRoom(string Name, double WorldX, double WorldY, double WorldZ, double ViewYawDegrees)
{
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name) || new[] { WorldX, WorldY, WorldZ, ViewYawDegrees }.Any(x => !double.IsFinite(x)))
            throw new InvalidDataException("Invalid dungeon room.");
    }
}
