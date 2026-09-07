using ScrollsAndSlots.WowFormats;

namespace ScrollsAndSlots.PackBuilder.Vanilla;

/// <summary>
/// The character-model steps both vanilla compilers need: locating the single
/// body texture slot, binding embedded and appearance textures, and reducing a
/// requested geoset set to the ones an M2 actually authors. The Human Male
/// proof and the humanoid NPC path share these so they cannot drift apart.
/// </summary>
internal static class CharacterModelBinding
{
    /// <summary>Records one client file that was read, for the pack fingerprint.</summary>
    internal delegate void SourceRecorder(string mpqPath, byte[] bytes);

    /// <summary>
    /// The locomotion and jump clips plus the combat clips the battle stage
    /// plays: death, wounds, unarmed and one-handed attacks, ready stances.
    /// </summary>
    internal static readonly int[] CharacterAnimationsToBake =
        [.. SkinnedGlbWriter.DefaultAnimationsToBake, 1, 2, 8, 9, 10, 16, 17, 18, 19, 25, 26, 27, 28, 29, 31, 32, 33, 46, 47, 48, 49, 51, 52, 53, 54, 55, 57, 58, 59, 62, 63, 85, 86, 87, 109, 110];

    /// <summary>The type 1 slot the client fills with the composed or baked body atlas.</summary>
    internal static bool TryFindBodyTextureSlot(M2Model model, out int slot, out int candidateCount)
    {
        int[] bodySlots = model.Textures
            .Select((texture, index) => (texture, index))
            .Where(entry => entry.texture.Type == 1)
            .Select(entry => entry.index)
            .ToArray();
        candidateCount = bodySlots.Length;
        slot = bodySlots.Length == 1 ? bodySlots[0] : -1;
        return slot >= 0;
    }

    internal static int FindBodyTextureSlot(M2Model model, string modelDescription)
    {
        if (TryFindBodyTextureSlot(model, out int slot, out int candidateCount)) return slot;
        throw new InvalidDataException(candidateCount == 0
            ? $"The {modelDescription} has no Type 1 character body texture slot."
            : $"The {modelDescription} has {candidateCount} Type 1 body slots; exactly one was expected.");
    }

    /// <summary>Binds every type 0 slot from its embedded file name; names what could not be read.</summary>
    internal static Dictionary<int, byte[]> LoadEmbeddedTextures(
        MpqMount mount,
        M2Model model,
        SourceRecorder record,
        out List<string> missing)
    {
        var textures = new Dictionary<int, byte[]>();
        missing = [];

        for (int textureSlot = 0; textureSlot < model.Textures.Count; textureSlot++)
        {
            M2TextureRef texture = model.Textures[textureSlot];
            if (texture.Type != 0) continue;

            if (string.IsNullOrWhiteSpace(texture.Filename))
            {
                missing.Add($"slot {textureSlot} has no embedded filename");
                continue;
            }

            string mpqPath = texture.Filename.Replace('/', '\\');
            byte[]? textureBytes = mount.ReadFile(mpqPath);
            if (textureBytes is null)
            {
                missing.Add($"slot {textureSlot}: {mpqPath}");
                continue;
            }

            textures[textureSlot] = textureBytes;
            record(mpqPath, textureBytes);
        }

        return textures;
    }

    /// <summary>
    /// Binds an external texture (hair, facial hair) to the first slot of its
    /// type, preferring a slot the model leaves unnamed.
    /// </summary>
    internal static bool TryBindFirstExternalTextureSlot(
        M2Model model,
        IDictionary<int, byte[]> textures,
        uint textureType,
        byte[] bytes,
        out int slot)
    {
        slot = model.Textures
            .Select((texture, index) => (texture, index))
            .Where(entry => entry.texture.Type == textureType)
            .OrderByDescending(entry => string.IsNullOrEmpty(entry.texture.Filename))
            .Select(entry => entry.index)
            .DefaultIfEmpty(-1)
            .First();
        if (slot < 0) return false;
        textures[slot] = bytes;
        return true;
    }

    internal static void BindFirstExternalTextureSlot(
        M2Model model,
        IDictionary<int, byte[]> textures,
        uint textureType,
        byte[] bytes,
        string modelDescription,
        string description)
    {
        if (!TryBindFirstExternalTextureSlot(model, textures, textureType, bytes, out int slot))
            throw new InvalidDataException(
                $"The {modelDescription} has no type {textureType} slot for {description}.");
        Console.WriteLine($"[vanilla-appearance] bound {description} to texture slot {slot}");
    }

    internal static int BindAllExternalTextureSlotsIfPresent(
        M2Model model,
        IDictionary<int, byte[]> textures,
        uint textureType,
        byte[] bytes)
    {
        int bound = 0;
        foreach ((M2TextureRef texture, int index) in model.Textures.Select((texture, index) => (texture, index)))
        {
            if (texture.Type != textureType) continue;
            textures[index] = bytes;
            bound++;
        }
        return bound;
    }

    /// <summary>
    /// Intersects the appearance rules' geoset set with the submeshes this M2
    /// authors; <paramref name="absent"/> names the requested ids it lacks.
    /// </summary>
    internal static int[] SelectVisibleGeosets(M2Model model, IReadOnlySet<int> requested, out int[] absent)
    {
        HashSet<int> authored = model.Submeshes
            .Where(static submesh => submesh.IndexCount >= 3)
            .Select(static submesh => (int)submesh.Id)
            .ToHashSet();
        absent = requested.Where(id => !authored.Contains(id)).Order().ToArray();
        return requested.Where(authored.Contains).Order().ToArray();
    }

    internal static bool HasBakeableAnimation(M2Model model, int animationId)
    {
        int sequenceIndex = model.TryFindSequenceIndexByAnimationId(animationId);
        return sequenceIndex >= 0 &&
            sequenceIndex < model.Sequences.Count &&
            model.Sequences[sequenceIndex].DurationMs > 0;
    }

    /// <summary>
    /// CharSections stores partial texture stems; the client resolves them
    /// against the character root and the race/gender model directory.
    /// </summary>
    internal static byte[]? TryReadCharacterTexture(
        MpqMount mount,
        string partialPath,
        string race,
        string gender,
        SourceRecorder record,
        out string? resolvedPath)
    {
        resolvedPath = null;
        if (string.IsNullOrWhiteSpace(partialPath)) return null;

        foreach (string candidate in CharacterTextureCandidates(partialPath, race, gender))
        {
            byte[]? bytes = mount.ReadFile(candidate);
            if (bytes is null) continue;
            record(candidate, bytes);
            resolvedPath = candidate;
            return bytes;
        }

        return null;
    }

    internal static byte[] ReadRequiredCharacterTexture(
        MpqMount mount,
        string partialPath,
        string race,
        string gender,
        string description,
        SourceRecorder record)
    {
        if (string.IsNullOrWhiteSpace(partialPath))
            throw new InvalidDataException($"CharSections names no texture for {description}.");

        byte[]? bytes = TryReadCharacterTexture(
            mount, partialPath, race, gender, record, out string? resolvedPath);
        if (bytes is null)
            throw new FileNotFoundException(
                $"The CharSections texture for {description} was not found: '{partialPath}'.",
                partialPath);

        Console.WriteLine($"[vanilla-appearance] {description}: {resolvedPath}");
        return bytes;
    }

    /// <summary>Race and gender directory names of a character model path, e.g. Human/Male.</summary>
    internal static (string Race, string Gender) ModelFolders(string modelPath)
    {
        string[] segments = modelPath.Replace('/', '\\').Split('\\', StringSplitOptions.RemoveEmptyEntries);
        return segments.Length >= 4
            ? (segments[^3], segments[^2])
            : (string.Empty, string.Empty);
    }

    private static IEnumerable<string> CharacterTextureCandidates(
        string partialPath,
        string race,
        string gender)
    {
        string stem = partialPath.Replace('/', '\\').TrimStart('\\');
        if (stem.EndsWith(".blp", StringComparison.OrdinalIgnoreCase)) stem = stem[..^4];
        yield return $"{stem}.blp";
        yield return $@"Character\{stem}.blp";
        yield return $@"Character\{race}\{gender}\{stem}.blp";
    }
}
