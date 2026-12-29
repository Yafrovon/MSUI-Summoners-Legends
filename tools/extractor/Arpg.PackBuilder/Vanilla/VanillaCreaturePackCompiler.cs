using System.Text;
using System.Text.Json.Nodes;
using Arpg.PackBuilder.Packaging;
using Arpg.Formats;

namespace Arpg.PackBuilder.Vanilla;

/// <summary>One creature to extract: its CreatureDisplayInfo id and an optional readable alias.</summary>
public sealed record CreatureRequest(uint DisplayId, string? Alias = null);

/// <summary>
/// Extracts vanilla creature displays into skinned GLBs with the combat clips
/// the game plays: idle, locomotion, attacks, wounds, and death. Beasts fill
/// monster-skin slots from the display row; humanoid NPCs ride a player
/// character model, wear the client's pre-baked NPC body texture, and carry
/// the geoset set their CreatureDisplayInfoExtra appearance selects.
/// </summary>
public sealed class VanillaCreaturePackCompiler(PackCompiler? packCompiler = null)
{
    public const string CreatureModelIdPrefix = "models/vanilla/creature";

    /// <summary>AnimationData ids baked when present: Stand, Death, Walk, Run, wounds, attacks, ready stances.</summary>
    public static readonly int[] CreatureAnimationsToBake = [0, 1, 4, 5, 8, 9, 10, 16, 17, 18, 25, 26, 27];

    private const string BakedNpcTextureDirectory = @"Textures\BakedNpcTextures";

    /// <summary>
    /// CreatureDisplayInfoExtra.Equipment slot order. Head and shoulder are
    /// attached models rather than body geosets, so they contribute nothing to
    /// the geoset selection; vanilla NPCs routinely wear their torso piece in
    /// the shirt slot and leave chest empty.
    /// </summary>
    private static readonly (string Name, int InventoryType)[] NpcEquipmentSlots =
    [
        ("Head", VanillaInventoryType.Head),
        ("Shoulder", VanillaInventoryType.Shoulders),
        ("Shirt", VanillaInventoryType.Shirt),
        ("Chest", VanillaInventoryType.Chest),
        ("Waist", VanillaInventoryType.Waist),
        ("Legs", VanillaInventoryType.Legs),
        ("Feet", VanillaInventoryType.Feet),
        ("Wrists", VanillaInventoryType.Wrists),
        ("Hands", VanillaInventoryType.Hands),
        ("Tabard", VanillaInventoryType.Tabard),
    ];

    private readonly PackCompiler _packCompiler = packCompiler ?? new PackCompiler();

    public async Task<PackBuildResult> BuildAsync(
        string clientDataPath,
        string outputRoot,
        string packId,
        IReadOnlyList<CreatureRequest> creatures,
        bool replace = false,
        TextWriter? log = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(clientDataPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputRoot);
        ArgumentException.ThrowIfNullOrWhiteSpace(packId);
        ArgumentNullException.ThrowIfNull(creatures);
        if (creatures.Count == 0) throw new ArgumentException("At least one creature display id is required.", nameof(creatures));
        log ??= TextWriter.Null;

        string fullDataPath = Path.GetFullPath(clientDataPath);
        if (!Directory.Exists(fullDataPath))
            throw new DirectoryNotFoundException($"Vanilla client Data directory '{fullDataPath}' does not exist.");

        string fullOutputRoot = Path.GetFullPath(outputRoot);
        PathSafety.EnsureNoOverlap(fullDataPath, "Vanilla client data", fullOutputRoot, "pack output");
        PathSafety.EnsureNoReparsePoints(fullDataPath, "Vanilla client data");
        PathSafety.EnsureNoReparsePoints(fullOutputRoot, "Pack output");

        string? outputParent = Path.GetDirectoryName(fullOutputRoot);
        string outputName = Path.GetFileName(fullOutputRoot);
        if (outputParent is null || string.IsNullOrWhiteSpace(outputName))
            throw new InvalidDataException("Creature pack output must be a named directory below a parent directory.");

        Directory.CreateDirectory(outputParent);
        string temporaryPrefix = $".{outputName}.vanilla-creatures-source-";
        string temporaryRoot = Path.Combine(outputParent, $"{temporaryPrefix}{Guid.NewGuid():N}");
        Directory.CreateDirectory(temporaryRoot);

        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            using var mount = new MpqMount(fullDataPath);
            if (mount.ArchiveCount == 0)
                throw new InvalidDataException($"No MPQ archives could be mounted from '{fullDataPath}'.");

            // Some local 2.4.3 clients keep the creature tables only in the locale archives.
            // Keep single-directory mounts authoritative for original vanilla installations.
            string? locale = null;
            if (mount.ReadFile(CreatureDisplayInfoTable.MpqPath) is null)
            {
                var candidates = Directory.EnumerateDirectories(fullDataPath, "????")
                    .Where(path => File.Exists(Path.Combine(path, $"locale-{Path.GetFileName(path)}.MPQ")))
                    .OrderBy(path => path, StringComparer.Ordinal).ToArray();
                if (candidates.Length > 0)
                {
                    locale = candidates[0];
                    PathSafety.EnsureNoReparsePoints(locale, "Client locale");
                }
            }
            using var tables = locale is null ? null : new MpqMount(locale);
            var consumed = new SortedDictionary<string, string>(StringComparer.Ordinal);
            byte[] Read(string path, string what)
            {
                byte[] bytes = mount.ReadFile(path)
                    ?? (path.EndsWith(".dbc", StringComparison.OrdinalIgnoreCase) ? tables?.ReadFile(path) : null)
                    ?? throw new InvalidDataException($"The vanilla client has no {what} at '{path}'.");
                consumed[path] = ContentHash.Sha256Hex(bytes);
                return bytes;
            }

            var displays = CreatureDisplayInfoTable.Parse(Read(CreatureDisplayInfoTable.MpqPath, "CreatureDisplayInfo table"));
            var models = CreatureModelDataTable.Parse(Read(CreatureModelDataTable.MpqPath, "CreatureModelData table"));
            CreatureDisplayExtraTable? extras = null;
            byte[]? extraBytes = mount.ReadFile(CreatureDisplayExtraTable.MpqPath) ?? tables?.ReadFile(CreatureDisplayExtraTable.MpqPath);
            if (extraBytes is not null)
            {
                extras = CreatureDisplayExtraTable.Parse(extraBytes);
                consumed[CreatureDisplayExtraTable.MpqPath] = ContentHash.Sha256Hex(extraBytes);
            }
            var resolver = new CreatureModelResolver(displays, models, extras);

            var assets = new List<RecipeAsset>();
            CharacterAppearanceSources? appearance = null;
            int index = 0;
            foreach (CreatureRequest request in creatures)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (!resolver.TryResolve(request.DisplayId, out CreatureModelInfo info))
                {
                    await log.WriteLineAsync($"[creature] display {request.DisplayId}: not in CreatureDisplayInfo/CreatureModelData").ConfigureAwait(false);
                    continue;
                }

                string modelPath = info.ModelPath.Replace('/', '\\');
                byte[]? modelBytes = mount.ReadFile(modelPath);
                M2Model? model = modelBytes is null ? null : M2Reader.Parse(modelBytes);
                if (model is null || !model.IsValid || !model.HasSkeleton)
                {
                    await log.WriteLineAsync($"[creature] display {request.DisplayId}: model '{modelPath}' is missing or has no skeleton").ConfigureAwait(false);
                    continue;
                }
                consumed[modelPath] = ContentHash.Sha256Hex(modelBytes!);

                Dictionary<int, byte[]> textures;
                int[] animations;
                List<string> unbound;
                HumanoidBinding? humanoid = null;
                if (info.Extra is null)
                {
                    textures = BindTextures(mount, model, info, consumed, out unbound);
                    animations = CreatureAnimationsToBake
                        .Where(id => HasBakeableAnimation(model, id))
                        .ToArray();
                }
                else
                {
                    appearance ??= LoadCharacterAppearanceSources(Read);
                    humanoid = BindHumanoid(mount, model, modelPath, info.Extra, appearance, consumed, out unbound);
                    textures = humanoid.Textures;
                    // Keep dramatic gestures out of the combat and collectible rigs.
                    int[] clips = packId == "story-cast"
                        ? [0, 4, 5, 60, 62, 63, 64, 65, 66, 67, 70, 75, 84, 113, 114, 115, 116, 185, 186]
                        // A marksman also needs the shouldered stance and the shot.
                        : packId == "book-riflemen"
                        ? [.. CharacterModelBinding.CharacterAnimationsToBake, 48, 49]
                        // Two-handed fighters: swings, ready stance, special and spin.
                        : packId == "book-greatarms"
                        ? [.. CharacterModelBinding.CharacterAnimationsToBake, 18, 19, 27, 28, 58, 95, 126]
                        : CharacterModelBinding.CharacterAnimationsToBake;
                    animations = clips
                        .Where(id => HasBakeableAnimation(model, id))
                        .ToArray();
                }

                foreach (string note in unbound)
                    await log.WriteLineAsync($"[creature] display {request.DisplayId}: {note}").ConfigureAwait(false);

                // A humanoid whose body atlas could not be bound would ship an
                // entirely magenta NPC, so it is dropped the way a missing
                // model is rather than passed off as a success.
                if (humanoid is not null)
                {
                    if (humanoid.Failure is not null)
                    {
                        await log.WriteLineAsync(
                            $"[creature] display {request.DisplayId}: {humanoid.Failure}; display skipped").ConfigureAwait(false);
                        continue;
                    }
                    await log.WriteLineAsync($"[creature] display {request.DisplayId}: {humanoid.Summary}").ConfigureAwait(false);
                }

                string source = $"creature-{index++:D3}.glb";
                string sourcePath = Path.Combine(temporaryRoot, source);
                if (!SkinnedGlbWriter.SaveSkinnedGlb(model, textures, sourcePath, animations))
                {
                    await log.WriteLineAsync($"[creature] display {request.DisplayId}: GLB writer failed for '{modelPath}'").ConfigureAwait(false);
                    continue;
                }

                var animationNames = new JsonArray(animations.Select(id => (JsonNode)SkinnedGlbWriter.AnimationName(id)).ToArray());
                var animationIds = new JsonArray(animations.Select(id => (JsonNode)id).ToArray());
                string assetId = $"{CreatureModelIdPrefix}/{request.DisplayId}";
                var metadata = new JsonObject
                {
                    ["role"] = "creature",
                    ["displayId"] = request.DisplayId,
                    ["alias"] = request.Alias,
                    ["wowPath"] = modelPath,
                    ["scale"] = Math.Round(Math.Clamp(info.Scale, 0.05f, 20f), 4),
                    ["defaultAnimation"] = animations.Contains(0) ? "Stand" : (animationNames.Count > 0 ? animationNames[0]!.GetValue<string>() : null),
                    ["animationIds"] = animationIds,
                    ["animations"] = animationNames,
                    ["monsterSkins"] = new JsonArray(CreatureModelResolver.MonsterSkinPaths(info).Select(p => (JsonNode)p).ToArray()),
                };
                if (humanoid is not null) AddHumanoidMetadata(metadata, info.Extra!, humanoid);
                assets.Add(new RecipeAsset
                {
                    Id = assetId,
                    Kind = "model",
                    Source = source,
                    MediaType = MediaTypes.GltfBinary,
                    Metadata = metadata,
                });
                await log.WriteLineAsync(
                    $"[creature] display {request.DisplayId} ({request.Alias ?? "no alias"}): {modelPath}, scale {info.Scale:F2}, " +
                    $"{textures.Count} texture(s), clips {string.Join("/", animationNames.Select(n => n!.GetValue<string>()))}").ConfigureAwait(false);
            }

            if (assets.Count == 0)
                throw new InvalidDataException("No requested creature display could be extracted.");

            var recipe = new PackRecipe
            {
                SchemaVersion = PackSchema.RecipeVersion,
                PackVersion = $"vanilla-creatures-{packId}-v1",
                Source = new PackSource
                {
                    Client = "world-of-warcraft",
                    Era = "vanilla",
                    Build = "1.12.1.5875",
                    Fingerprint = Fingerprint(consumed),
                },
                Assets = assets,
            };

            await log.WriteLineAsync($"[creature] compiling {assets.Count} creature(s) into {fullOutputRoot}").ConfigureAwait(false);
            return await _packCompiler.BuildAsync(recipe, temporaryRoot, fullOutputRoot, replace, cancellationToken)
                .ConfigureAwait(false);
        }
        finally
        {
            DeleteOwnedTemporaryDirectory(outputParent, temporaryRoot, temporaryPrefix);
        }
    }

    /// <summary>
    /// Bind the model's texture slots: type 0 by file name, monster-skin
    /// types 11/12/13 from the display row's three texture stems. Anything
    /// else stays unbound and the writer reports it.
    /// </summary>
    private static Dictionary<int, byte[]> BindTextures(
        MpqMount mount,
        M2Model model,
        CreatureModelInfo info,
        IDictionary<string, string> consumed,
        out List<string> unbound)
    {
        var textures = new Dictionary<int, byte[]>();
        unbound = new List<string>();
        IReadOnlyList<string> skins = CreatureModelResolver.MonsterSkinPaths(info);

        for (int slot = 0; slot < model.Textures.Count; slot++)
        {
            M2TextureRef texture = model.Textures[slot];
            string? path = texture.Type switch
            {
                0 => string.IsNullOrWhiteSpace(texture.Filename) ? null : texture.Filename.Replace('/', '\\'),
                11 => skins.Count > 0 ? skins[0] : null,
                12 => skins.Count > 1 ? skins[1] : null,
                13 => skins.Count > 2 ? skins[2] : null,
                _ => null,
            };

            // A missing variation stem falls back to the first skin, which is
            // what the client does for creatures with one texture.
            if (string.IsNullOrWhiteSpace(path) && texture.Type is 11 or 12 or 13)
                path = skins.FirstOrDefault(s => !string.IsNullOrWhiteSpace(s));

            if (string.IsNullOrWhiteSpace(path))
            {
                unbound.Add($"texture slot {slot} (type {texture.Type}) has no source");
                continue;
            }

            byte[]? bytes = mount.ReadFile(path);
            if (bytes is null)
            {
                unbound.Add($"texture slot {slot} (type {texture.Type}) missing: {path}");
                continue;
            }
            textures[slot] = bytes;
            consumed[path] = ContentHash.Sha256Hex(bytes);
        }

        return textures;
    }

    /// <summary>The character tables a humanoid NPC needs; read on first humanoid request.</summary>
    private sealed record CharacterAppearanceSources(
        CharSectionsTable Sections,
        CharHairGeosetsTable HairGeosets,
        CharacterFacialHairTable FacialHair,
        ItemDisplayInfoTable ItemDisplays);

    /// <summary>
    /// One humanoid NPC's bound textures, geoset selection and provenance.
    /// <paramref name="Failure"/> names the reason the display cannot be shipped
    /// at all; it is null when the NPC is renderable.
    /// </summary>
    private sealed record HumanoidBinding(
        Dictionary<int, byte[]> Textures,
        int[] VisibleGeosets,
        IReadOnlyList<EquippedDisplay> Equipment,
        int BodyTextureSlot,
        string? BakedSkinPath,
        bool Bald,
        string Summary,
        string? Failure);

    private static CharacterAppearanceSources LoadCharacterAppearanceSources(Func<string, string, byte[]> read) =>
        new(
            CharSectionsTable.Parse(read(CharSectionsTable.MpqPath, "CharSections table")),
            CharHairGeosetsTable.Parse(read(CharHairGeosetsTable.MpqPath, "CharHairGeosets table")),
            CharacterFacialHairTable.Parse(read(CharacterFacialHairTable.MpqPath, "CharacterFacialHairStyles table")),
            ItemDisplayInfoTable.Parse(read(ItemDisplayInfoTable.MpqPath, "ItemDisplayInfo table")));

    /// <summary>
    /// Dresses a player character model as one NPC: the client's pre-baked body
    /// texture in the type 1 slot, hair and facial hair from CharSections, and
    /// the geoset set the appearance plus the equipped item displays select.
    /// Missing appearance sources change the output rather than only the log:
    /// hair the archives cannot supply drops the styled hair geoset so the NPC
    /// ships bald, and a body atlas that cannot be bound fails the display
    /// outright instead of shipping a magenta NPC.
    /// </summary>
    private static HumanoidBinding BindHumanoid(
        MpqMount mount,
        M2Model model,
        string modelPath,
        CreatureDisplayExtraRow extra,
        CharacterAppearanceSources appearance,
        IDictionary<string, string> consumed,
        out List<string> notes)
    {
        notes = [];
        void Record(string path, byte[] bytes) => consumed[path] = ContentHash.Sha256Hex(bytes);

        Dictionary<int, byte[]> textures = CharacterModelBinding.LoadEmbeddedTextures(
            mount, model, Record, out List<string> missingEmbedded);
        foreach (string missing in missingEmbedded)
            notes.Add($"embedded texture {missing} is missing");

        (string race, string gender) = CharacterModelBinding.ModelFolders(modelPath);
        string? bakedSkinPath = null;
        string? failure = null;
        if (!CharacterModelBinding.TryFindBodyTextureSlot(model, out int bodyTextureSlot, out int bodySlotCount))
        {
            failure = $"character model has {bodySlotCount} type 1 body texture slot(s); the baked NPC skin cannot be bound";
        }
        else if (string.IsNullOrWhiteSpace(extra.BakeName))
        {
            failure = "CreatureDisplayInfoExtra names no baked NPC skin";
        }
        else
        {
            foreach (string candidate in BakedNpcTextureCandidates(extra.BakeName))
            {
                byte[]? baked = mount.ReadFile(candidate);
                if (baked is null) continue;
                textures[bodyTextureSlot] = baked;
                Record(candidate, baked);
                bakedSkinPath = candidate;
                break;
            }
            if (bakedSkinPath is null)
                failure = $"baked NPC skin '{extra.BakeName}' is not in the archives";
        }

        // Hair the archives cannot supply must not leave the type 6 slot empty
        // on a drawn scalp: the GLB writer paints an unbound non-client slot
        // magenta, so the hair geoset is dropped and the NPC ships bald.
        bool hairBound = false;
        CharSectionRow? hairRow = appearance.Sections.Find(
            extra.Race, extra.Sex, CharSectionsTable.SectionHair, extra.HairStyle, (int)extra.HairColor);
        if (hairRow is null)
        {
            notes.Add($"CharSections has no hair style {extra.HairStyle} / color {extra.HairColor} row");
        }
        else if (string.IsNullOrWhiteSpace(hairRow.Texture1))
        {
            notes.Add($"CharSections hair style {extra.HairStyle} / color {extra.HairColor} names no texture");
        }
        else
        {
            byte[]? hair = CharacterModelBinding.TryReadCharacterTexture(
                mount, hairRow.Texture1, race, gender, Record, out _);
            if (hair is null)
                notes.Add($"hair texture '{hairRow.Texture1}' is not in the archives");
            else if (!CharacterModelBinding.TryBindFirstExternalTextureSlot(model, textures, 6, hair, out _))
                notes.Add("character model has no type 6 hair texture slot");
            else
                hairBound = true;
        }

        CharSectionRow? facialRow = appearance.Sections.Find(
            extra.Race, extra.Sex, CharSectionsTable.SectionFacialHair, extra.FacialHair, (int)extra.HairColor);
        if (facialRow is not null && !string.IsNullOrWhiteSpace(facialRow.Texture1))
        {
            byte[]? facial = CharacterModelBinding.TryReadCharacterTexture(
                mount, facialRow.Texture1, race, gender, Record, out _);
            if (facial is null)
                notes.Add($"facial hair texture '{facialRow.Texture1}' is not in the archives");
            else
                CharacterModelBinding.BindAllExternalTextureSlotsIfPresent(model, textures, 7, facial);
        }

        var equipment = new List<EquippedDisplay>();
        for (int slot = 0; slot < NpcEquipmentSlots.Length && slot < extra.Equipment.Length; slot++)
        {
            uint displayId = extra.Equipment[slot];
            if (displayId == 0) continue;
            (string name, int inventoryType) = NpcEquipmentSlots[slot];
            ItemDisplayInfoRow? row = appearance.ItemDisplays.Find(displayId);
            if (row is null)
            {
                notes.Add($"{name} item display {displayId} is not in ItemDisplayInfo");
                continue;
            }
            equipment.Add(new EquippedDisplay(name, displayId, inventoryType, row));
        }

        model.DefaultHairGeosetId = appearance.HairGeosets.Find(extra.Race, extra.Sex, extra.HairStyle);
        HashSet<int> requested = CharacterEquipmentAppearanceRules.VisibleGeosets(
            extra.Race,
            extra.Sex,
            extra.HairStyle,
            extra.FacialHair,
            appearance.HairGeosets,
            appearance.FacialHair,
            equipment);
        bool bald = false;
        if (!hairBound)
        {
            // Group 0 is the hair/scalp group: id 0 is the bald scalp every
            // character keeps, 1-99 are the styled hair meshes that need the
            // type 6 texture.
            int[] styled = requested.Where(id => id is > 0 and < 100).ToArray();
            if (styled.Length > 0)
            {
                requested.ExceptWith(styled);
                requested.Add(0);
                bald = true;
                notes.Add($"hair geoset(s) {string.Join(", ", styled)} dropped; the NPC renders bald rather than untextured");
            }
            model.DefaultHairGeosetId = 0;
        }

        int[] visibleGeosets = CharacterModelBinding.SelectVisibleGeosets(model, requested, out int[] absent);
        if (absent.Length > 0)
            notes.Add($"appearance geosets absent from this model: {string.Join(", ", absent)}");

        string worn = equipment.Count == 0
            ? "no equipment"
            : string.Join("/", equipment.Select(piece => $"{piece.Name} {piece.DisplayId}"));
        string summary =
            $"humanoid on {race} {gender}, skin {bakedSkinPath ?? "unbound"}, hair style {extra.HairStyle} " +
            $"color {extra.HairColor}{(bald ? " (bald: no hair texture)" : string.Empty)}, " +
            $"facial hair {extra.FacialHair}, {worn}, geosets {string.Join(", ", visibleGeosets)}";

        return new HumanoidBinding(
            textures, visibleGeosets, equipment, bodyTextureSlot, bakedSkinPath, bald, summary, failure);
    }

    internal static IEnumerable<string> BakedNpcTextureCandidates(string bakeName)
    {
        string name = bakeName.Replace('/', '\\').TrimStart('\\');
        yield return $@"{BakedNpcTextureDirectory}\{name}";
        yield return name;
    }

    private static void AddHumanoidMetadata(JsonObject metadata, CreatureDisplayExtraRow extra, HumanoidBinding humanoid)
    {
        metadata["visibleGeosets"] = new JsonArray(humanoid.VisibleGeosets.Select(id => (JsonNode)id).ToArray());
        metadata["characterAppearance"] = new JsonObject
        {
            ["raceId"] = extra.Race,
            ["sexId"] = extra.Sex,
            ["skinId"] = extra.Skin,
            ["faceId"] = extra.Face,
            ["hairStyleId"] = extra.HairStyle,
            ["hairColorId"] = extra.HairColor,
            ["facialHairId"] = extra.FacialHair,
            ["bakedSkin"] = humanoid.BakedSkinPath,
            ["bodyTextureSlot"] = humanoid.BodyTextureSlot,
            ["bald"] = humanoid.Bald,
        };
        metadata["equipment"] = new JsonArray(humanoid.Equipment
            .Select(piece => (JsonNode)new JsonObject
            {
                ["slot"] = piece.Name,
                ["displayId"] = piece.DisplayId,
                ["inventoryType"] = piece.InventoryType,
            })
            .ToArray());
    }

    private static bool HasBakeableAnimation(M2Model model, int animationId) =>
        CharacterModelBinding.HasBakeableAnimation(model, animationId);

    private static string Fingerprint(IReadOnlyDictionary<string, string> consumed)
    {
        var text = new StringBuilder();
        foreach ((string path, string hash) in consumed)
            text.Append(path.Replace('\\', '/').ToLowerInvariant()).Append(':').Append(hash).Append('\n');
        return ContentHash.AsContentId(ContentHash.Sha256Hex(Encoding.UTF8.GetBytes(text.ToString())));
    }

    private static void DeleteOwnedTemporaryDirectory(string outputParent, string temporaryRoot, string temporaryPrefix)
    {
        string fullParent = Path.GetFullPath(outputParent);
        string fullTemporaryRoot = Path.GetFullPath(temporaryRoot);
        string? actualParent = Path.GetDirectoryName(fullTemporaryRoot);
        StringComparison comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (!string.Equals(actualParent, fullParent, comparison) ||
            !Path.GetFileName(fullTemporaryRoot).StartsWith(temporaryPrefix, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Refusing to recursively delete unowned temporary directory '{fullTemporaryRoot}'.");
        }
        if (Directory.Exists(fullTemporaryRoot)) Directory.Delete(fullTemporaryRoot, recursive: true);
    }
}
