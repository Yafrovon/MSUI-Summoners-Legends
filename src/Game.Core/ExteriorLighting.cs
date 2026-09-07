using System.Numerics;
namespace ScrollsAndSlots.Game.Core;

// Portable presentation data extracted from vanilla Light*.dbc, following
// MSUIClient/World/ExteriorLighting.cs. Positions use the DBC Y-up yard frame,
// which is also the region pack's frame before subtracting its origin.
public sealed record ExteriorLightZone(uint Id, int MapId, float[] Position, float Inner, float Outer, uint Params);
public sealed record ExteriorLightBand(float[] Hours, float[][] Values)
{
    public float[] Sample(float hour)
    {
        if (Hours.Length == 0) return [0, 0, 0];
        hour = (hour % 24 + 24) % 24;
        int a = Hours.Length - 1, b = 0;
        float from = Hours[a], to = Hours[0] + 24, at = hour < Hours[0] ? hour + 24 : hour;
        for (int i = 0; i + 1 < Hours.Length; i++)
            if (hour >= Hours[i] && hour < Hours[i + 1]) { a = i; b = i + 1; from = Hours[a]; to = Hours[b]; at = hour; break; }
        float t = to > from ? Math.Clamp((at - from) / (to - from), 0, 1) : 0;
        return Values[a].Select((v, i) => v + (Values[b][i] - v) * t).ToArray();
    }
}
public sealed record ExteriorLightSettings(float Glow, ExteriorLightBand[] Colors, ExteriorLightBand[] Scalars);
public sealed record ExteriorLightSample(float[][] Colors, float[] Scalars, float Glow, uint[] Contributors)
{
    public float FogEnd => Scalars[0];
    public float FogStart => Scalars[0] * Scalars[1];
}
public sealed record ExteriorLightCatalog(ExteriorLightZone[] Zones, Dictionary<uint, ExteriorLightSettings> Settings)
{
    public ExteriorLightBand? DirectionalIntensity { get; init; }
    public ExteriorLightSample Resolve(int mapId, Vector3 position, float hour)
    {
        bool Default(ExteriorLightZone z) => z.Outer <= 0 && z.Position.All(v => MathF.Abs(v) < .001f);
        var fallback = Zones.FirstOrDefault(z => z.MapId == mapId && Default(z)) ?? Zones.First(z => z.MapId == 0 && Default(z));
        var colors = Enumerable.Range(0, 18).Select(_ => new float[3]).ToArray();
        var scalars = new float[6]; float glow = .5f; var contributors = new List<uint>();
        void Apply(ExteriorLightZone zone, float weight)
        {
            if (!Settings.TryGetValue(zone.Params, out var data)) throw new InvalidDataException($"Missing lighting params {zone.Params}.");
            for (int i = 0; i < 18; i++)
            { var value = data.Colors[i].Sample(hour); for (int j = 0; j < 3; j++) colors[i][j] += (value[j] - colors[i][j]) * weight; }
            for (int i = 0; i < 6; i++) scalars[i] += (data.Scalars[i].Sample(hour)[0] - scalars[i]) * weight;
            glow += (data.Glow - glow) * weight; contributors.Add(zone.Id);
        }
        Apply(fallback, 1);
        foreach (var item in Zones.Where(z => z.MapId == mapId && !Default(z) && z.Outer > 0)
            .Select(z => (Zone: z, Distance: Vector3.Distance(position, new Vector3(z.Position[0], z.Position[1], z.Position[2]))))
            .Where(x => x.Distance < x.Zone.Outer).OrderByDescending(x => x.Distance))
            Apply(item.Zone, item.Distance <= item.Zone.Inner ? 1 : (item.Zone.Outer - item.Distance) / Math.Max(.001f, item.Zone.Outer - item.Zone.Inner));
        return new(colors, scalars, Math.Max(0, glow), contributors.ToArray());
    }
}
