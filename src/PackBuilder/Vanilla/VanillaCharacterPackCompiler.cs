using System.Text;
using System.Text.Json.Nodes;
using ScrollsAndSlots.PackBuilder.Packaging;
using ScrollsAndSlots.PackBuilder.Recolor;
using ScrollsAndSlots.WowFormats;

namespace ScrollsAndSlots.PackBuilder.Vanilla;

/// <summary>
/// Builds the first real-client proof pack from a player-owned vanilla client.
/// The proof is intentionally narrow: the stock Human Male model, the exact
/// MSUIClient appearance, real body-atlas armor, locomotion/jump clips, and
/// five armor-only element recolors. Character skin and hair are never tinted.
/// </summary>
public sealed class VanillaCharacterPackCompiler(PackCompiler? packCompiler = null)
{
    private const string ModelMpqPath = @"Character\Human\Male\HumanMale.m2";
    private const string ModelSourceName = "human-male.glb";
    private const string NaturalBodySourceName = "human-male-natural.png";
    private const string NeutralArmorSourceName = "human-male-might-neutral.png";
    private const string ModelAssetId = "models/vanilla/human-male";
    private const string NaturalBodyAssetId = "textures/vanilla/human-male/body/natural";
    private const string NeutralArmorAssetId = "textures/vanilla/human-male/armor/might/neutral";
    private const string ElementArmorIdPrefix = "textures/vanilla/human-male/armor/might/elements";
    private const string HumanMalePackVersion = "vanilla-human-male-armor-v3";
    private const double HumanMaleScale = 1.0;
    private const uint HumanRaceId = 1;
    private const uint MaleSexId = 0;
    private const int SkinId = 0;
    private const int FaceId = 0;
    private const int HairColorId = 0;
    private const int FacialHairId = 0;

    private static readonly (string Name, uint DisplayId, int InventoryType)[] MightBodyKit =
    [
        ("Breastplate of Might", 31021, VanillaInventoryType.Chest),
        ("Legplates of Might", 31023, VanillaInventoryType.Legs),
        ("Sabatons of Might", 31025, VanillaInventoryType.Feet),
        ("Gauntlets of Might", 31022, VanillaInventoryType.Hands),
        ("Bracers of Might", 31020, VanillaInventoryType.Wrists),
        ("Belt of Might", 31019, VanillaInventoryType.Waist),
    ];

    private readonly PackCompiler _packCompiler = packCompiler ?? new PackCompiler();

    /// <summary>
    /// Extracts and compiles the vanilla 1.12 Human Male technical specimen.
    /// <paramref name="clientDataPath"/> must name the client's Data directory;
    /// derived files are staged beside <paramref name="outputRoot"/> and are
    /// removed after the content-addressed pack is installed.
    /// </summary>
    public async Task<PackBuildResult> BuildHumanMaleAsync(
        string clientDataPath,
        string outputRoot,
        bool replace = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(clientDataPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputRoot);

        string fullDataPath = Path.GetFullPath(clientDataPath);
        if (!Directory.Exists(fullDataPath))
        {
            throw new DirectoryNotFoundException(
                $"Vanilla client Data directory '{fullDataPath}' does not exist.");
        }

        string fullOutputRoot = Path.GetFullPath(outputRoot);
        PathSafety.EnsureNoOverlap(
            fullDataPath, "Vanilla client data", fullOutputRoot, "pack output");
        PathSafety.EnsureNoReparsePoints(fullDataPath, "Vanilla client data");
        PathSafety.EnsureNoReparsePoints(fullOutputRoot, "Pack output");
        string? outputParent = Path.GetDirectoryName(fullOutputRoot);
        string outputName = Path.GetFileName(fullOutputRoot);
        if (outputParent is null || string.IsNullOrWhiteSpace(outputName))
        {
            throw new InvalidDataException(
                "Vanilla pack output must be a named directory below a parent directory.");
        }

        Directory.CreateDirectory(outputParent);
        string temporaryPrefix = $".{outputName}.vanilla-human-male-source-";
        string temporaryRoot = Path.Combine(
            outputParent,
            $"{temporaryPrefix}{Guid.NewGuid():N}");
        Directory.CreateDirectory(temporaryRoot);

        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            using var mount = new MpqMount(fullDataPath);
            if (mount.ArchiveCount == 0)
            {
                throw new InvalidDataException(
                    $"No MPQ archives could be mounted from vanilla client Data directory '{fullDataPath}'.");
            }

            byte[] modelBytes = ReadRequiredMpqFile(mount, ModelMpqPath, "Human Male model");
            byte[] charSectionsBytes = ReadRequiredMpqFile(
                mount, CharSectionsTable.MpqPath, "CharSections appearance table");
            byte[] hairGeosetsBytes = ReadRequiredMpqFile(
                mount, CharHairGeosetsTable.MpqPath, "CharHairGeosets appearance table");
            byte[] facialHairBytes = ReadRequiredMpqFile(
                mount, CharacterFacialHairTable.MpqPath, "CharacterFacialHairStyles appearance table");
            byte[] itemDisplayBytes = ReadRequiredMpqFile(
                mount, ItemDisplayInfoTable.MpqPath, "ItemDisplayInfo equipment table");

            M2Model model = M2Reader.Parse(modelBytes)
                ?? throw new InvalidDataException(
                    $"'{ModelMpqPath}' is not a supported vanilla inline-view M2 model.");
            ValidateHumanMaleModel(model);

            CharSectionsTable sections = CharSectionsTable.Parse(charSectionsBytes);
            CharHairGeosetsTable hairGeosets = CharHairGeosetsTable.Parse(hairGeosetsBytes);
            CharacterFacialHairTable facialHair = CharacterFacialHairTable.Parse(facialHairBytes);
            ItemDisplayInfoTable itemDisplays = ItemDisplayInfoTable.Parse(itemDisplayBytes);
            IReadOnlyList<EquippedDisplay> equipment = ResolveEquipment(itemDisplays);
            CharacterHairAppearance hairAppearance = CharacterAppearanceRules.ResolvePreferredHair(
                HumanRaceId, MaleSexId, sections, hairGeosets);
            model.DefaultHairGeosetId = hairAppearance.GeosetId;

            CharSectionRow skinRow = sections.Find(
                HumanRaceId, MaleSexId, CharSectionsTable.SectionSkin, -1, SkinId)
                ?? throw new InvalidDataException("CharSections has no Human Male skin 0 row.");
            CharSectionRow faceRow = sections.Find(
                HumanRaceId, MaleSexId, CharSectionsTable.SectionFace, FaceId, SkinId)
                ?? throw new InvalidDataException("CharSections has no Human Male face 0 / skin 0 row.");
            CharSectionRow facialRow = sections.Find(
                HumanRaceId, MaleSexId, CharSectionsTable.SectionFacialHair, FacialHairId, HairColorId)
                ?? throw new InvalidDataException("CharSections has no Human Male facial-hair 0 / color 0 row.");
            CharSectionRow underwearRow = sections.Find(
                HumanRaceId, MaleSexId, CharSectionsTable.SectionUnderwear, 0, SkinId)
                ?? throw new InvalidDataException("CharSections has no Human Male underwear / skin 0 row.");

            var consumedAppearanceFiles = new Dictionary<string, byte[]>(StringComparer.Ordinal)
            {
                [ModelMpqPath] = modelBytes,
                [CharSectionsTable.MpqPath] = charSectionsBytes,
                [CharHairGeosetsTable.MpqPath] = hairGeosetsBytes,
                [CharacterFacialHairTable.MpqPath] = facialHairBytes,
                [ItemDisplayInfoTable.MpqPath] = itemDisplayBytes,
            };
            byte[] skinBlp = ReadRequiredCharacterTexture(
                mount, skinRow.Texture1, "Human", "Male", "Human Male base skin", consumedAppearanceFiles);
            var overlays = new List<AppearanceLayer>();
            AddAppearanceOverlay(
                mount, faceRow.Texture1, AppearanceRegion.FaceLower, "face lower", consumedAppearanceFiles, overlays);
            AddAppearanceOverlay(
                mount, faceRow.Texture2, AppearanceRegion.FaceUpper, "face upper", consumedAppearanceFiles, overlays);
            AddAppearanceOverlay(
                mount, facialRow.Texture1, AppearanceRegion.FaceLower, "facial-hair lower", consumedAppearanceFiles, overlays);
            AddAppearanceOverlay(
                mount, facialRow.Texture2, AppearanceRegion.FaceUpper, "facial-hair upper", consumedAppearanceFiles, overlays);
            AddAppearanceOverlay(
                mount, hairAppearance.Section.Texture2, AppearanceRegion.FaceLower, "hairline lower", consumedAppearanceFiles, overlays);
            AddAppearanceOverlay(
                mount, hairAppearance.Section.Texture3, AppearanceRegion.FaceUpper, "hairline upper", consumedAppearanceFiles, overlays);
            AddAppearanceOverlay(
                mount, underwearRow.Texture1, AppearanceRegion.LegUpper, "naked pelvis", consumedAppearanceFiles, overlays);
            AddAppearanceOverlay(
                mount, underwearRow.Texture2, AppearanceRegion.TorsoUpper, "naked torso", consumedAppearanceFiles, overlays);

            int bodyTextureSlot = FindBodyTextureSlot(model);
            CharacterAtlasImage naturalBody;
            try
            {
                naturalBody = CharacterAtlasCompositor.ComposeImage(skinBlp, overlays);
            }
            catch (Exception exception) when (
                exception is InvalidDataException or InvalidOperationException or
                    NotSupportedException or ArgumentException)
            {
                throw new InvalidDataException(
                    "The MSUIClient character-appearance layers could not be composed into the Human Male atlas.",
                    exception);
            }

            IReadOnlyList<EquipmentAtlasLayer> armorLayers =
                VanillaEquipmentCompositor.LoadLayers(
                    mount, equipment, consumedAppearanceFiles);
            byte[] naturalBodyPng = CharacterAtlasCompositor.EncodePng(naturalBody);
            byte[] neutralArmorPng = VanillaEquipmentCompositor.Compose(
                naturalBody, armorLayers, targetRgb: null);
            var elementArmorPngs = new Dictionary<string, byte[]>(StringComparer.Ordinal);
            foreach (string element in ElementPalette.ElementNames)
            {
                elementArmorPngs[element] = VanillaEquipmentCompositor.Compose(
                    naturalBody, armorLayers, ElementPalette.Default.Colors[element]);
            }

            Dictionary<int, byte[]> boundTextures = LoadEmbeddedTextures(
                mount, model, consumedAppearanceFiles);
            boundTextures[bodyTextureSlot] = neutralArmorPng;
            byte[] hairTexture = ReadRequiredCharacterTexture(
                mount,
                hairAppearance.Section.Texture1,
                "Human",
                "Male",
                $"Human Male hair style {hairAppearance.Style}",
                consumedAppearanceFiles);
            BindFirstExternalTextureSlot(model, boundTextures, 6, hairTexture, "character hair");
            if (!string.IsNullOrWhiteSpace(facialRow.Texture1))
            {
                byte[] facialTexture = ReadRequiredCharacterTexture(
                    mount,
                    facialRow.Texture1,
                    "Human",
                    "Male",
                    "Human Male facial hair",
                    consumedAppearanceFiles);
                BindAllExternalTextureSlotsIfPresent(model, boundTextures, 7, facialTexture);
            }

            int[] visibleGeosets = SelectVisibleGeosets(
                model,
                CharacterEquipmentAppearanceRules.VisibleGeosets(
                    HumanRaceId,
                    MaleSexId,
                    hairAppearance.Style,
                    FacialHairId,
                    hairGeosets,
                    facialHair,
                    equipment));

            string modelSourcePath = Path.Combine(temporaryRoot, ModelSourceName);
            cancellationToken.ThrowIfCancellationRequested();
            if (!SkinnedGlbWriter.SaveSkinnedGlb(model, boundTextures, modelSourcePath))
            {
                throw new InvalidDataException(
                    "The vanilla Human Male model parsed, but its skinned GLB could not be written. " +
                    "Check the model geometry, skeleton, and bound texture diagnostics above.");
            }

            if (!File.Exists(modelSourcePath) || new FileInfo(modelSourcePath).Length <= 20)
            {
                throw new InvalidDataException(
                    "The vanilla Human Male GLB writer reported success but produced no valid binary asset.");
            }

            string naturalBodySourcePath = Path.Combine(temporaryRoot, NaturalBodySourceName);
            await File.WriteAllBytesAsync(
                naturalBodySourcePath,
                naturalBodyPng,
                cancellationToken).ConfigureAwait(false);
            string neutralArmorSourcePath = Path.Combine(temporaryRoot, NeutralArmorSourceName);
            await File.WriteAllBytesAsync(
                neutralArmorSourcePath,
                neutralArmorPng,
                cancellationToken).ConfigureAwait(false);
            foreach ((string element, byte[] png) in elementArmorPngs)
            {
                await File.WriteAllBytesAsync(
                    Path.Combine(temporaryRoot, ElementArmorSourceName(element)),
                    png,
                    cancellationToken).ConfigureAwait(false);
            }

            PackRecipe recipe = CreateRecipe(
                model,
                bodyTextureSlot,
                visibleGeosets,
                hairAppearance,
                equipment,
                ComputeSourceFingerprint(consumedAppearanceFiles));

            return await _packCompiler.BuildAsync(
                recipe,
                temporaryRoot,
                fullOutputRoot,
                replace,
                cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            DeleteOwnedTemporaryDirectory(outputParent, temporaryRoot, temporaryPrefix);
        }
    }

    private static PackRecipe CreateRecipe(
        M2Model model,
        int bodyTextureSlot,
        IReadOnlyList<int> visibleGeosets,
        CharacterHairAppearance hairAppearance,
        IReadOnlyList<EquippedDisplay> equipment,
        string sourceFingerprint)
    {
        int[] animationIds = SkinnedGlbWriter.DefaultAnimationsToBake
            .Where(animationId => HasBakeableAnimation(model, animationId))
            .ToArray();
        string targetMaterial = $"mat_{bodyTextureSlot}";

        var animationIdNodes = new JsonArray();
        var animationNameNodes = new JsonArray();
        foreach (int animationId in animationIds)
        {
            animationIdNodes.Add(animationId);
            animationNameNodes.Add(DefaultAnimationName(animationId));
        }

        var visibleGeosetNodes = new JsonArray();
        foreach (int geosetId in visibleGeosets)
        {
            visibleGeosetNodes.Add(geosetId);
        }

        string[] textureDependencies =
        [
            NaturalBodyAssetId,
            NeutralArmorAssetId,
            .. ElementPalette.ElementNames.Select(
                element => $"{ElementArmorIdPrefix}/{element}"),
        ];

        var equipmentNodes = new JsonArray();
        foreach (EquippedDisplay piece in equipment)
        {
            equipmentNodes.Add(new JsonObject
            {
                ["name"] = piece.Name,
                ["displayId"] = piece.DisplayId,
                ["inventoryType"] = piece.InventoryType,
            });
        }

        var assets = new List<RecipeAsset>
        {
            new()
            {
                Id = ModelAssetId,
                Kind = "model",
                Source = ModelSourceName,
                MediaType = MediaTypes.GltfBinary,
                DependsOn = textureDependencies,
                Metadata = new JsonObject
                {
                    ["race"] = "Human",
                    ["gender"] = "Male",
                    ["skinId"] = SkinId,
                    ["faceId"] = FaceId,
                    ["hairStyleId"] = hairAppearance.Style,
                    ["hairColorId"] = HairColorId,
                    ["facialHairId"] = FacialHairId,
                    ["hairGeosetId"] = hairAppearance.GeosetId,
                    ["visualRules"] = "msuiclient-character-and-equipment-v1",
                    ["elementRule"] = "wearer-armor-only-v1",
                    ["equipmentSet"] = "Battlegear of Might body pieces",
                    ["equipment"] = equipmentNodes,
                    ["defaultAnimation"] = "Stand",
                    ["scale"] = HumanMaleScale,
                    ["animationIds"] = animationIdNodes,
                    ["animationNames"] = animationNameNodes,
                    ["visibleGeosets"] = visibleGeosetNodes,
                    ["bodyTextureSlot"] = bodyTextureSlot,
                },
            },
            new()
            {
                Id = NaturalBodyAssetId,
                Kind = "texture",
                Source = NaturalBodySourceName,
                MediaType = MediaTypes.Png,
                Metadata = new JsonObject
                {
                    ["role"] = "natural-character-atlas",
                    ["recolored"] = false,
                    ["targetMaterial"] = targetMaterial,
                },
            },
            new()
            {
                Id = NeutralArmorAssetId,
                Kind = "texture",
                Source = NeutralArmorSourceName,
                MediaType = MediaTypes.Png,
                Metadata = new JsonObject
                {
                    ["role"] = "equipped-armor-atlas-neutral",
                    ["recolored"] = false,
                    ["targetMaterial"] = targetMaterial,
                },
            },
        };
        foreach (string element in ElementPalette.ElementNames)
        {
            assets.Add(new RecipeAsset
            {
                Id = $"{ElementArmorIdPrefix}/{element}",
                Kind = "texture",
                Source = ElementArmorSourceName(element),
                MediaType = MediaTypes.Png,
                Metadata = new JsonObject
                {
                    ["role"] = "equipped-armor-atlas-element",
                    ["element"] = element,
                    ["recoloredRegion"] = "armor-layers-only",
                    ["targetMaterial"] = targetMaterial,
                },
            });
        }

        return new PackRecipe
        {
            SchemaVersion = PackSchema.RecipeVersion,
            PackVersion = HumanMalePackVersion,
            Source = new PackSource
            {
                Client = "world-of-warcraft",
                Era = "vanilla",
                Build = "1.12.1.5875",
                Fingerprint = sourceFingerprint,
            },
            Assets = assets,
        };
    }

    private static string ElementArmorSourceName(string element) =>
        $"human-male-might-{element}.png";

    private static IReadOnlyList<EquippedDisplay> ResolveEquipment(
        ItemDisplayInfoTable itemDisplays)
    {
        var equipment = new List<EquippedDisplay>(MightBodyKit.Length);
        foreach ((string name, uint displayId, int inventoryType) in MightBodyKit)
        {
            ItemDisplayInfoRow row = itemDisplays.Find(displayId)
                ?? throw new InvalidDataException(
                    $"ItemDisplayInfo has no {name} display row {displayId}.");
            if (!row.HasBodyTexture && !row.GeosetGroup.Any(static value => value != 0))
                throw new InvalidDataException(
                    $"{name} display row {displayId} has no body texture or geoset contribution.");
            equipment.Add(new EquippedDisplay(name, displayId, inventoryType, row));
            Console.WriteLine(
                $"[vanilla-armor] resolved {name} display {displayId}, " +
                $"geosets [{string.Join(",", row.GeosetGroup)}]");
        }
        return equipment;
    }

    private static Dictionary<int, byte[]> LoadEmbeddedTextures(
        MpqMount mount,
        M2Model model,
        IDictionary<string, byte[]> consumedFiles)
    {
        var textures = new Dictionary<int, byte[]>();
        var missing = new List<string>();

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
            consumedFiles.TryAdd(mpqPath, textureBytes);
        }

        if (missing.Count > 0)
        {
            throw new InvalidDataException(
                "The vanilla Human Male model references embedded textures that were not found: " +
                string.Join("; ", missing));
        }

        return textures;
    }

    private static int FindBodyTextureSlot(M2Model model)
    {
        int[] bodySlots = model.Textures
            .Select((texture, index) => (texture, index))
            .Where(entry => entry.texture.Type == 1)
            .Select(entry => entry.index)
            .ToArray();

        return bodySlots.Length switch
        {
            1 => bodySlots[0],
            0 => throw new InvalidDataException(
                "The vanilla Human Male M2 has no Type 1 character body texture slot."),
            _ => throw new InvalidDataException(
                $"The vanilla Human Male M2 has {bodySlots.Length} Type 1 body slots; exactly one was expected."),
        };
    }

    private static void ValidateHumanMaleModel(M2Model model)
    {
        if (model.Version != 256)
        {
            throw new InvalidDataException(
                $"The Human Male M2 uses version {model.Version}; this proof requires vanilla v256.");
        }

        if (!model.IsValid)
        {
            throw new InvalidDataException(
                "The vanilla Human Male M2 has no usable triangle geometry.");
        }

        if (!model.HasSkeleton)
        {
            throw new InvalidDataException(
                "The vanilla Human Male M2 has no skeleton; animation tracks cannot be exported.");
        }

        bool hasRoot = false;
        for (int boneIndex = 0; boneIndex < model.Bones.Count; boneIndex++)
        {
            int parent = model.Bones[boneIndex].ParentBone;
            if (parent == -1)
            {
                hasRoot = true;
                continue;
            }

            if (parent < 0 || parent >= boneIndex)
            {
                throw new InvalidDataException(
                    $"The vanilla Human Male skeleton has invalid parent {parent} on bone {boneIndex}; " +
                    "parents must precede their children.");
            }
        }

        if (!hasRoot)
        {
            throw new InvalidDataException(
                "The vanilla Human Male skeleton has no root bone.");
        }

        for (int vertexIndex = 0; vertexIndex < model.Vertices.Count; vertexIndex++)
        {
            M2Vertex vertex = model.Vertices[vertexIndex];
            ValidateBoneInfluence(vertex.BoneWeight0, vertex.BoneIndex0, vertexIndex, model.Bones.Count);
            ValidateBoneInfluence(vertex.BoneWeight1, vertex.BoneIndex1, vertexIndex, model.Bones.Count);
            ValidateBoneInfluence(vertex.BoneWeight2, vertex.BoneIndex2, vertexIndex, model.Bones.Count);
            ValidateBoneInfluence(vertex.BoneWeight3, vertex.BoneIndex3, vertexIndex, model.Bones.Count);
        }

        if (!HasBakeableAnimation(model, 0))
        {
            throw new InvalidDataException(
                "The vanilla Human Male skeleton has no bakeable Stand (animation ID 0) track.");
        }

        HashSet<int> geosets = model.Submeshes
            .Where(static submesh => submesh.IndexCount >= 3)
            .Select(static submesh => (int)submesh.Id)
            .ToHashSet();
        if (!geosets.Contains(0) || !geosets.Contains(1))
        {
            throw new InvalidDataException(
                "The vanilla Human Male M2 is missing required base geosets 0 and 1.");
        }
    }

    private static void ValidateBoneInfluence(
        byte weight,
        byte boneIndex,
        int vertexIndex,
        int boneCount)
    {
        if (weight > 0 && boneIndex >= boneCount)
        {
            throw new InvalidDataException(
                $"Vertex {vertexIndex} assigns weight {weight} to missing bone {boneIndex} " +
                $"in a {boneCount}-bone skeleton.");
        }
    }

    private static int[] SelectVisibleGeosets(M2Model model, IReadOnlySet<int> requested)
    {
        HashSet<int> authored = model.Submeshes
            .Where(static submesh => submesh.IndexCount >= 3)
            .Select(static submesh => (int)submesh.Id)
            .ToHashSet();
        int[] selected = requested.Where(authored.Contains).Order().ToArray();
        int[] absent = requested.Where(id => !authored.Contains(id)).Order().ToArray();
        if (absent.Length > 0)
            Console.WriteLine($"[vanilla-appearance] MSUIClient defaults absent from this M2: {string.Join(", ", absent)}");
        if (!selected.Contains(0) || !selected.Contains(model.DefaultHairGeosetId))
            throw new InvalidDataException(
                $"MSUIClient visual rules selected missing Human Male base/hair geosets " +
                $"0/{model.DefaultHairGeosetId}.");
        Console.WriteLine($"[vanilla-appearance] selected geosets: {string.Join(", ", selected)}");
        return selected;
    }

    private static bool HasBakeableAnimation(M2Model model, int animationId)
    {
        int sequenceIndex = model.TryFindSequenceIndexByAnimationId(animationId);
        return sequenceIndex >= 0 &&
            sequenceIndex < model.Sequences.Count &&
            model.Sequences[sequenceIndex].DurationMs > 0;
    }

    private static string DefaultAnimationName(int animationId) => animationId switch
    {
        0 => "Stand",
        4 => "Walk",
        5 => "Run",
        13 => "Walkbackwards",
        37 => "JumpStart",
        38 => "Jump",
        39 => "JumpEnd",
        40 => "Fall",
        _ => $"Anim{animationId}",
    };

    private static string ComputeSourceFingerprint(IReadOnlyDictionary<string, byte[]> sources)
    {
        var descriptorText = new StringBuilder();
        foreach ((string path, byte[] bytes) in sources.OrderBy(entry => entry.Key, StringComparer.Ordinal))
            descriptorText.Append(path.Replace('\\', '/')).Append(':')
                .Append(ContentHash.Sha256Hex(bytes)).Append('\n');
        byte[] descriptor = Encoding.UTF8.GetBytes(descriptorText.ToString());
        return ContentHash.AsContentId(ContentHash.Sha256Hex(descriptor));
    }

    private static void AddAppearanceOverlay(
        MpqMount mount,
        string partialPath,
        AppearanceRegion region,
        string description,
        IDictionary<string, byte[]> consumedFiles,
        ICollection<AppearanceLayer> overlays)
    {
        if (string.IsNullOrWhiteSpace(partialPath)) return;
        overlays.Add(new AppearanceLayer(
            ReadRequiredCharacterTexture(
                mount, partialPath, "Human", "Male", description, consumedFiles),
            region));
    }

    private static byte[] ReadRequiredCharacterTexture(
        MpqMount mount,
        string partialPath,
        string race,
        string gender,
        string description,
        IDictionary<string, byte[]> consumedFiles)
    {
        if (string.IsNullOrWhiteSpace(partialPath))
            throw new InvalidDataException($"CharSections names no texture for {description}.");

        foreach (string candidate in CharacterTextureCandidates(partialPath, race, gender))
        {
            byte[]? bytes = mount.ReadFile(candidate);
            if (bytes is null) continue;
            consumedFiles.TryAdd(candidate, bytes);
            Console.WriteLine($"[vanilla-appearance] {description}: {candidate}");
            return bytes;
        }

        throw new FileNotFoundException(
            $"The CharSections texture for {description} was not found: '{partialPath}'.",
            partialPath);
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

    private static void BindFirstExternalTextureSlot(
        M2Model model,
        IDictionary<int, byte[]> textures,
        uint textureType,
        byte[] bytes,
        string description)
    {
        int slot = model.Textures
            .Select((texture, index) => (texture, index))
            .Where(entry => entry.texture.Type == textureType)
            .OrderByDescending(entry => string.IsNullOrEmpty(entry.texture.Filename))
            .Select(entry => entry.index)
            .DefaultIfEmpty(-1)
            .First();
        if (slot < 0)
            throw new InvalidDataException(
                $"The Human Male M2 has no type {textureType} slot for {description}.");
        textures[slot] = bytes;
        Console.WriteLine($"[vanilla-appearance] bound {description} to texture slot {slot}");
    }

    private static void BindAllExternalTextureSlotsIfPresent(
        M2Model model,
        IDictionary<int, byte[]> textures,
        uint textureType,
        byte[] bytes)
    {
        foreach ((M2TextureRef texture, int index) in model.Textures.Select((texture, index) => (texture, index)))
            if (texture.Type == textureType) textures[index] = bytes;
    }

    private static byte[] ReadRequiredMpqFile(
        MpqMount mount,
        string mpqPath,
        string description) => mount.ReadFile(mpqPath)
        ?? throw new FileNotFoundException(
            $"{description} '{mpqPath}' was not found in the mounted vanilla MPQ archives.",
            mpqPath);

    private static void DeleteOwnedTemporaryDirectory(
        string outputParent,
        string temporaryRoot,
        string temporaryPrefix)
    {
        string fullParent = Path.GetFullPath(outputParent);
        string fullTemporaryRoot = Path.GetFullPath(temporaryRoot);
        string? actualParent = Path.GetDirectoryName(fullTemporaryRoot);
        StringComparison pathComparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

        if (!string.Equals(actualParent, fullParent, pathComparison) ||
            !Path.GetFileName(fullTemporaryRoot).StartsWith(
                temporaryPrefix,
                StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"Refusing to recursively delete unowned temporary directory '{fullTemporaryRoot}'.");
        }

        if (Directory.Exists(fullTemporaryRoot))
        {
            Directory.Delete(fullTemporaryRoot, recursive: true);
        }
    }
}
