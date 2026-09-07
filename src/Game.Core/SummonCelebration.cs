namespace ScrollsAndSlots.Game.Core;

public static class SummonCelebration
{
    public static bool HasLightning(int naturalStars, string? scrollMaterial = null) =>
        naturalStars >= 4 || naturalStars >= 3 && scrollMaterial == "recruitment-scroll";
}
