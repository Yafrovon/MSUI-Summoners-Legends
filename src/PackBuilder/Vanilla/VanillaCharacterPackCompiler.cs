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
public sealed class VanillaCharacterPackCompiler(PackCompiler? packCompiler = null, string race = "Human", string sex = "Male", bool previewArmor = true)
{
    private readonly VanillaPlayerAppearance _appearance = VanillaPlayerAppearance.Resolve(race, sex);
    private string ModelMpqPath => _appearance.ModelPath;
    private string ModelSourceName => _appearance.Slug + ".glb";
    private string NaturalBodySourceName => _appearance.Slug + "-natural.png";
    private string NeutralArmorSourceName => _appearance.Slug + "-armor-neutral.png";
    private string ModelAssetId => "models/vanilla/" + _appearance.Slug;
    private string NaturalBodyAssetId => "textures/vanilla/" + _appearance.Slug + "/body/natural";
    private string NeutralArmorAssetId => "textures/vanilla/" + _appearance.Slug + "/armor/might/neutral";
    private string ElementArmorIdPrefix => "textures/vanilla/" + _appearance.Slug + "/armor/might/elements";
    private string HumanMalePackVersion => "vanilla-" + _appearance.Slug + "-appearance-v5";

    /// <summary>
    /// The proof's locomotion and jump clips plus the combat clips the battle
    /// stage plays: death, wounds, unarmed and one-handed attacks, ready stances.
    /// </summary>
    public static readonly int[] CharacterAnimationsToBake = CharacterModelBinding.CharacterAnimationsToBake;
    private const double HumanMaleScale = 1.0;
    private uint HumanRaceId => _appearance.RaceId;
    private uint MaleSexId => _appearance.SexId;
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
    public Task<PackBuildResult> BuildHumanMaleAsync(string clientDataPath, string outputRoot, bool replace = false, CancellationToken cancellationToken = default) =>
        BuildCharacterAsync(clientDataPath, outputRoot, replace, cancellationToken);

    public async Task<PackBuildResult> BuildCharacterAsync(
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
            IReadOnlyList<EquippedDisplay> equipment = previewArmor ? ResolveEquipment(itemDisplays) : [];
            CharacterHairAppearance hairAppearance = CharacterAppearanceRules.ResolvePreferredHair(
                HumanRaceId, MaleSexId, sections, hairGeosets);
            model.DefaultHairGeosetId = hairAppearance.GeosetId;

            CharSectionRow skinRow = sections.Find(
                HumanRaceId, MaleSexId, CharSectionsTable.SectionSkin, -1, SkinId)
                ?? throw new InvalidDataException("CharSections has no Human Male skin 0 row.");
            CharSectionRow faceRow = sections.Find(
                HumanRaceId, MaleSexId, CharSectionsTable.SectionFace, FaceId, SkinId)
                ?? throw new InvalidDataException("CharSections has no Human Male face 0 / skin 0 row.");
            CharSectionRow? facialRow = sections.Find(
                HumanRaceId, MaleSexId, CharSectionsTable.SectionFacialHair, FacialHairId, HairColorId);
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
            void Record(string mpqPath, byte[] bytes) => consumedAppearanceFiles.TryAdd(mpqPath, bytes);

            byte[] skinBlp = CharacterModelBinding.ReadRequiredCharacterTexture(
                mount, skinRow.Texture1, _appearance.ClientRace, sex, "Human Male base skin", Record);
            var overlays = new List<AppearanceLayer>();
            AddAppearanceOverlay(
                mount, faceRow.Texture1, AppearanceRegion.FaceLower, "face lower", Record, overlays);
            AddAppearanceOverlay(
                mount, faceRow.Texture2, AppearanceRegion.FaceUpper, "face upper", Record, overlays);
            AddAppearanceOverlay(
                mount, facialRow?.Texture1 ?? "", AppearanceRegion.FaceLower, "facial-hair lower", Record, overlays);
            AddAppearanceOverlay(
                mount, facialRow?.Texture2 ?? "", AppearanceRegion.FaceUpper, "facial-hair upper", Record, overlays);
            AddAppearanceOverlay(
                mount, hairAppearance.Section.Texture2, AppearanceRegion.FaceLower, "hairline lower", Record, overlays);
            AddAppearanceOverlay(
                mount, hairAppearance.Section.Texture3, AppearanceRegion.FaceUpper, "hairline upper", Record, overlays);
            AddAppearanceOverlay(
                mount, underwearRow.Texture1, AppearanceRegion.LegUpper, "naked pelvis", Record, overlays);
            AddAppearanceOverlay(
                mount, underwearRow.Texture2, AppearanceRegion.TorsoUpper, "naked torso", Record, overlays);

            int bodyTextureSlot = CharacterModelBinding.FindBodyTextureSlot(model, "vanilla Human Male M2");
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
                equipment.Count == 0 ? [] : VanillaEquipmentCompositor.LoadLayers(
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

            Dictionary<int, byte[]> boundTextures = CharacterModelBinding.LoadEmbeddedTextures(
                mount, model, Record, out List<string> missingEmbeddedTextures);
            if (missingEmbeddedTextures.Count > 0)
            {
                throw new InvalidDataException(
                    "The vanilla Human Male model references embedded textures that were not found: " +
                    string.Join("; ", missingEmbeddedTextures));
            }

            boundTextures[bodyTextureSlot] = neutralArmorPng;
            if (model.Textures.Any(x => x.Type == 6))
            {
            byte[] hairTexture = CharacterModelBinding.ReadRequiredCharacterTexture(
                mount,
                hairAppearance.Section.Texture1,
                _appearance.ClientRace,
                sex,
                $"Human Male hair style {hairAppearance.Style}",
                Record);
            CharacterModelBinding.BindFirstExternalTextureSlot(
                model, boundTextures, 6, hairTexture, "vanilla player M2", "character hair");
            }
            if (model.Textures.Any(x => x.Type == 8) && !string.IsNullOrWhiteSpace(skinRow.Texture2))
            {
                byte[] extraSkin = CharacterModelBinding.ReadRequiredCharacterTexture(mount, skinRow.Texture2, _appearance.ClientRace, sex, "extra skin", Record);
                CharacterModelBinding.BindAllExternalTextureSlotsIfPresent(model, boundTextures, 8, extraSkin);
            }
            if (!string.IsNullOrWhiteSpace(facialRow?.Texture1) && model.Textures.Any(x => x.Type == 7))
            {
                byte[] facialTexture = CharacterModelBinding.ReadRequiredCharacterTexture(
                    mount,
                    facialRow.Texture1,
                    _appearance.ClientRace,
                    sex,
                    "Human Male facial hair",
                    Record);
                CharacterModelBinding.BindAllExternalTextureSlotsIfPresent(model, boundTextures, 7, facialTexture);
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
            int[] bakedAnimations = CharacterAnimationsToBake
                .Where(animationId => HasBakeableAnimation(model, animationId))
                .ToArray();
            if (!SkinnedGlbWriter.SaveSkinnedGlb(model, boundTextures, modelSourcePath, bakedAnimations))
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

    private PackRecipe CreateRecipe(
        M2Model model,
        int bodyTextureSlot,
        IReadOnlyList<int> visibleGeosets,
        CharacterHairAppearance hairAppearance,
        IReadOnlyList<EquippedDisplay> equipment,
        string sourceFingerprint)
    {
        int[] animationIds = CharacterAnimationsToBake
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
                    ["race"] = race,
                    ["gender"] = sex,
                    ["skinId"] = SkinId,
                    ["faceId"] = FaceId,
                    ["hairStyleId"] = hairAppearance.Style,
                    ["hairColorId"] = HairColorId,
                    ["facialHairId"] = FacialHairId,
                    ["hairGeosetId"] = hairAppearance.GeosetId,
                    ["visualRules"] = "msuiclient-character-and-equipment-v1",
                    ["elementRule"] = "wearer-armor-only-v1",
                    ["equipmentSet"] = previewArmor ? "Battlegear of Might body pieces" : "Unequipped base appearance",
                    ["equipment"] = equipmentNodes,
                    ["defaultAnimation"] = "Stand",
                    ["scale"] = HumanMaleScale,
                    ["animationIds"] = animationIdNodes,
                    ["animationNames"] = animationNameNodes,
                    ["visibleGeosets"] = visibleGeosetNodes,
                    ["bodyTextureSlot"] = bodyTextureSlot,
                    ["capeTextureSlots"] = new JsonArray(model.Textures.Select((t, i) => (t, i)).Where(x => x.t.Type == 2).Select(x => (JsonNode)x.i).ToArray()),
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

    private string ElementArmorSourceName(string element) =>
        $"{_appearance.Slug}-armor-{element}.png";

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
        if (!geosets.Contains(0))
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
        int[] selected = CharacterModelBinding.SelectVisibleGeosets(model, requested, out int[] absent);
        if (absent.Length > 0)
            Console.WriteLine($"[vanilla-appearance] MSUIClient defaults absent from this M2: {string.Join(", ", absent)}");
        if (!selected.Contains(0) || !selected.Contains(model.DefaultHairGeosetId))
            throw new InvalidDataException(
                $"MSUIClient visual rules selected missing Human Male base/hair geosets " +
                $"0/{model.DefaultHairGeosetId}.");
        Console.WriteLine($"[vanilla-appearance] selected geosets: {string.Join(", ", selected)}");
        return selected;
    }

    private static bool HasBakeableAnimation(M2Model model, int animationId) =>
        CharacterModelBinding.HasBakeableAnimation(model, animationId);

    private static string DefaultAnimationName(int animationId) => SkinnedGlbWriter.AnimationName(animationId);

    private static string ComputeSourceFingerprint(IReadOnlyDictionary<string, byte[]> sources)
    {
        var descriptorText = new StringBuilder();
        foreach ((string path, byte[] bytes) in sources.OrderBy(entry => entry.Key, StringComparer.Ordinal))
            descriptorText.Append(path.Replace('\\', '/')).Append(':')
                .Append(ContentHash.Sha256Hex(bytes)).Append('\n');
        byte[] descriptor = Encoding.UTF8.GetBytes(descriptorText.ToString());
        return ContentHash.AsContentId(ContentHash.Sha256Hex(descriptor));
    }

    private void AddAppearanceOverlay(
        MpqMount mount,
        string partialPath,
        AppearanceRegion region,
        string description,
        CharacterModelBinding.SourceRecorder record,
        ICollection<AppearanceLayer> overlays)
    {
        if (string.IsNullOrWhiteSpace(partialPath)) return;
        try
        {
            overlays.Add(new AppearanceLayer(
                CharacterModelBinding.ReadRequiredCharacterTexture(
                    mount, partialPath, _appearance.ClientRace, sex, description, record), region));
        }
        catch (FileNotFoundException) when (_appearance.Race == "Tauren" && description is "hairline upper" or "facial-hair lower" or "facial-hair upper")
        {
            // Vanilla Tauren CharSections declares humanoid face/hair overlays absent from its MPQs.
            // These optional decals do not supply the required skin, face, hair material or geometry.
            Console.WriteLine($"[vanilla-appearance] unused Tauren overlay absent from client: {partialPath}");
        }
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
