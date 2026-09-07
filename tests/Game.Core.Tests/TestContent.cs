namespace ScrollsAndSlots.Game.Core.Tests;

internal static class TestContent
{
    private static readonly Lazy<GameContent> Loaded = new(() =>
        GameContentLoader.Load(Path.Combine(AppContext.BaseDirectory, "content")));

    public static GameContent Value => Loaded.Value;
}
