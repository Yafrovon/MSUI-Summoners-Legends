using System.Numerics;

namespace ScrollsAndSlots.Game.Core;

/// <summary>MSUIClient's Parity112 light direction, converted from WoW Z-up to region Y-up.</summary>
public static class VanillaLighting
{
    public static Vector3 Direction(float hour)
    {
        float h = (hour % 24 + 24) % 24;
        float t = (h % 12) / 6;
        if (t > 1) t = 2 - t;
        float phi = 2.2165682f + (1.9198623f - 2.2165682f) * t;
        const float theta = 3.926991f;
        float sin = MathF.Sin(phi);
        // Region X = -WoW Y, Y = WoW Z, Z = -WoW X.
        return Vector3.Normalize(new(sin * MathF.Sin(theta), -MathF.Cos(phi), sin * MathF.Cos(theta)));
    }
}
