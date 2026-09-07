namespace ScrollsAndSlots.Game.Core;

/// <summary>
/// A tiny SplitMix64 generator with a frozen algorithm. Unlike System.Random, its sequence is part
/// of the replay contract and cannot change with a runtime update.
/// </summary>
public sealed class DeterministicRng
{
    private ulong _state;

    public DeterministicRng(ulong seed) => _state = seed;

    public ulong NextUInt64()
    {
        _state += 0x9E3779B97F4A7C15UL;
        ulong value = _state;
        value = (value ^ (value >> 30)) * 0xBF58476D1CE4E5B9UL;
        value = (value ^ (value >> 27)) * 0x94D049BB133111EBUL;
        return value ^ (value >> 31);
    }

    public int NextInt(int exclusiveMaximum)
    {
        if (exclusiveMaximum <= 0)
            throw new ArgumentOutOfRangeException(nameof(exclusiveMaximum));

        // Rejection sampling removes modulo bias and is stable across platforms.
        ulong bound = (ulong)exclusiveMaximum;
        ulong threshold = unchecked(0UL - bound) % bound;
        while (true)
        {
            ulong value = NextUInt64();
            if (value >= threshold) return (int)(value % bound);
        }
    }

    public int NextInt(int inclusiveMinimum, int exclusiveMaximum)
    {
        if (exclusiveMaximum <= inclusiveMinimum)
            throw new ArgumentOutOfRangeException(nameof(exclusiveMaximum));
        return checked(inclusiveMinimum + NextInt(exclusiveMaximum - inclusiveMinimum));
    }

    public double NextUnitDouble() => (NextUInt64() >> 11) * (1.0 / (1UL << 53));
}

internal static class SeedMixer
{
    public static ulong Mix(ulong seed, int discriminator)
    {
        ulong value = seed ^ (unchecked((ulong)discriminator) * 0xD6E8FEB86659FD93UL);
        value ^= value >> 32;
        value *= 0xD6E8FEB86659FD93UL;
        value ^= value >> 32;
        return value;
    }
}
