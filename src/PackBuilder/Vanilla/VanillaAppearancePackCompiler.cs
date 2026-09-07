using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using ScrollsAndSlots.PackBuilder.Packaging;
using ScrollsAndSlots.WowFormats;

namespace ScrollsAndSlots.PackBuilder.Vanilla;

/// <summary>Export natural appearance layers and legal combinations; never recolor skin or hair.</summary>
public sealed class VanillaAppearancePackCompiler
{
    public async Task<PackBuildResult> BuildAsync(string clientData, string contentRoot, string outputRoot, bool replace, CancellationToken token = default)
    {
        string client = Path.GetFullPath(clientData), output = Path.GetFullPath(outputRoot), content = Path.GetFullPath(contentRoot);
        PathSafety.EnsureNoOverlap(client, "Client", output, "Appearance pack");
        PathSafety.EnsureNoOverlap(client, "Client", content, "Appearance catalogue");
        PathSafety.EnsureNoOverlap(content, "Content", output, "Appearance pack");
        foreach (string path in new[] { client, output, content }) PathSafety.EnsureNoReparsePoints(path, "Appearance path");
        string parent = Path.GetDirectoryName(output) ?? throw new InvalidDataException("Output requires a parent.");
        const string prefix = ".appearance-source-";
        string temporary = Path.Combine(parent, prefix + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temporary);
        try
        {
            using var mount = new MpqMount(client);
            var consumed = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            byte[] Read(string path)
            {
                byte[] bytes = mount.ReadFile(path) ?? throw new InvalidDataException("Missing appearance source " + path);
                consumed[path] = ContentHash.Sha256Hex(bytes); return bytes;
            }
            var sections = CharSectionsTable.Parse(Read(CharSectionsTable.MpqPath));
            var hair = CharHairGeosetsTable.Parse(Read(CharHairGeosetsTable.MpqPath));
            var facial = CharacterFacialHairTable.Parse(Read(CharacterFacialHairTable.MpqPath));
            var assets = new List<RecipeAsset>(); var textureIds = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string? Texture(string path, VanillaPlayerAppearance identity, bool optional = false)
            {
                if (string.IsNullOrWhiteSpace(path)) return null;
                if (textureIds.TryGetValue(identity.Slug + "/" + path, out string? existing)) return existing;
                byte[] blp;
                try { blp = CharacterModelBinding.ReadRequiredCharacterTexture(mount, path, identity.ClientRace, identity.Sex, "appearance layer", (p, b) => consumed[p] = ContentHash.Sha256Hex(b)); }
                catch (FileNotFoundException) when (optional) { return null; }
                byte[] png = TextureDecoding.TryDecodePng(blp) ?? throw new InvalidDataException("Invalid appearance texture " + path);
                string hash = ContentHash.Sha256Hex(Encoding.UTF8.GetBytes(identity.Slug + "/" + path.ToLowerInvariant()));
                string id = "textures/vanilla/appearance/" + hash;
                File.WriteAllBytes(Path.Combine(temporary, hash + ".png"), png);
                assets.Add(new RecipeAsset { Id = id, Kind = "texture", Source = hash + ".png", MediaType = MediaTypes.Png });
                textureIds[identity.Slug + "/" + path] = id; return id;
            }
            var characters = new JsonArray(); var catalogue = new JsonArray();
            foreach (string race in new[] { "Human", "Orc", "Dwarf", "Night Elf", "Undead", "Tauren", "Gnome", "Troll" })
            foreach (string sex in new[] { "Male", "Female" })
            {
                token.ThrowIfCancellationRequested();
                VanillaPlayerAppearance identity = VanillaPlayerAppearance.Resolve(race, sex);
                M2Model model = M2Reader.Parse(Read(identity.ModelPath)) ?? throw new InvalidDataException("Invalid appearance model.");
                var rows = new JsonArray(); var available = new List<CharSectionRow>();
                foreach (CharSectionRow row in sections.Rows(identity.RaceId, identity.SexId))
                {
                    if (row.BaseSection > CharSectionsTable.SectionUnderwear) continue;
                    try
                    {
                        rows.Add(new JsonObject { ["section"] = row.BaseSection, ["variation"] = row.VariationIndex, ["color"] = row.ColorIndex,
                            ["texture1"] = Texture(row.Texture1, identity, (race == "Tauren" && row.BaseSection == CharSectionsTable.SectionFacialHair) || (row.BaseSection == CharSectionsTable.SectionHair && !model.Textures.Any(x => x.Type == 6))),
                            ["texture2"] = Texture(row.Texture2, identity, race == "Tauren" && row.BaseSection == CharSectionsTable.SectionFacialHair),
                            ["texture3"] = Texture(row.Texture3, identity, race == "Tauren" && row.BaseSection == CharSectionsTable.SectionHair) });
                        available.Add(row);
                    }
                    catch (IOException error) { Console.WriteLine($"[appearance] skip {race}/{sex} row {row.Id}: {error.Message}"); }
                }
                int[] skins = available.Where(x => x.BaseSection == CharSectionsTable.SectionSkin && available.Any(y => y.BaseSection == CharSectionsTable.SectionUnderwear && y.ColorIndex == x.ColorIndex) &&
                    available.Any(y => y.BaseSection == CharSectionsTable.SectionFace && y.ColorIndex == x.ColorIndex)).Select(x => (int)x.ColorIndex).Distinct().Order().ToArray();
                var faces = new JsonObject(); foreach (int skin in skins) faces[skin.ToString()] = Numbers(available.Where(x => x.BaseSection == CharSectionsTable.SectionFace && x.ColorIndex == skin).Select(x => (int)x.VariationIndex));
                var colors = new JsonObject(); var hairSets = new JsonObject();
                foreach (int style in hair.Styles(identity.RaceId, identity.SexId).Order())
                {
                    int[] palette = available.Where(x => x.BaseSection == CharSectionsTable.SectionHair && x.VariationIndex == style).Select(x => (int)x.ColorIndex).Distinct().Order().ToArray();
                    if (palette.Length == 0) continue;
                    colors[style.ToString()] = Numbers(palette); hairSets[style.ToString()] = hair.Find(identity.RaceId, identity.SexId, style);
                }
                int[] facialStyles = facial.Styles(identity.RaceId, identity.SexId).Order().ToArray();
                if (facialStyles.Length == 0) facialStyles = [0];
                if (skins.Length == 0 || colors.Count == 0) throw new InvalidDataException("Appearance has no legal combinations: " + identity.Slug);
                int hairStyle = colors.ContainsKey("9") ? 9 : int.Parse(colors.First().Key);
                int skinDefault = skins[0], faceDefault = faces[skinDefault.ToString()]![0]!.GetValue<int>(), hairColor = colors[hairStyle.ToString()]![0]!.GetValue<int>();
                var defaults = new JsonObject { ["skinId"] = skinDefault, ["faceId"] = faceDefault, ["hairStyleId"] = hairStyle, ["hairColorId"] = hairColor, ["facialHairId"] = facialStyles[0] };
                var faceSets = new JsonObject();
                foreach (int style in facialStyles) faceSets[style.ToString()] = Numbers(CharacterAppearanceRules.VisibleNakedGeosets(identity.RaceId, identity.SexId, hairStyle, style, hair, facial));
                JsonArray Slots(int type) => Numbers(model.Textures.Select((t, i) => (t, i)).Where(x => x.t.Type == type).Select(x => x.i));
                characters.Add(new JsonObject { ["race"] = race, ["sex"] = sex, ["rows"] = rows, ["hairGeosets"] = hairSets, ["facialGeosets"] = faceSets,
                    ["hairSlots"] = Slots(6), ["extraSkinSlots"] = Slots(8), ["facialSlots"] = Slots(7), ["capeSlots"] = Slots(2) });
                catalogue.Add(new JsonObject { ["race"] = race, ["sex"] = sex, ["skins"] = Numbers(skins), ["facesBySkin"] = faces, ["colorsByHairStyle"] = colors,
                    ["facialHairStyles"] = Numbers(facialStyles), ["defaults"] = defaults });
                Console.WriteLine($"[appearance] {identity.Slug}: {skins.Length} skins, {colors.Count} hair styles, {available.Count} source rows");
            }
            File.WriteAllText(Path.Combine(temporary, "appearance.json"), new JsonObject { ["schemaVersion"] = 1, ["characters"] = characters }.ToJsonString());
            assets.Add(new RecipeAsset { Id = "data/vanilla/appearance", Kind = "data", Source = "appearance.json", MediaType = MediaTypes.Json, DependsOn = assets.Select(x => x.Id).ToArray() });
            string fingerprint = ContentHash.Sha256Hex(Encoding.UTF8.GetBytes(string.Join('\n', consumed.Select(x => x.Key + ":" + x.Value))));
            var recipe = new PackRecipe { SchemaVersion = PackSchema.RecipeVersion, PackVersion = "vanilla-appearance-1",
                Source = new PackSource { Client = "world-of-warcraft", Era = "vanilla", Build = "1.12.1", Fingerprint = ContentHash.AsContentId(fingerprint) }, Assets = assets };
            PackBuildResult result = await new PackCompiler().BuildAsync(recipe, temporary, output, replace, token);
            string catalogPath = Path.Combine(content, "visuals", "player-appearance.json");
            Directory.CreateDirectory(Path.GetDirectoryName(catalogPath)!);
            File.WriteAllText(catalogPath, new JsonObject { ["schemaVersion"] = 1, ["revision"] = "vanilla-appearance-1", ["sourceFingerprint"] = fingerprint,
                ["characters"] = catalogue }.ToJsonString(new JsonSerializerOptions { WriteIndented = true }) + "\n");
            return result;
        }
        finally
        {
            string resolved = Path.GetFullPath(temporary);
            if (!string.Equals(Path.GetDirectoryName(resolved), parent, OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal) || !Path.GetFileName(resolved).StartsWith(prefix, StringComparison.Ordinal))
                throw new InvalidOperationException("Appearance cleanup escaped its owned temporary directory.");
            if (Directory.Exists(resolved)) Directory.Delete(resolved, true);
        }
    }
    private static JsonArray Numbers(IEnumerable<int> values) => new(values.Distinct().Order().Select(x => (JsonNode)x).ToArray());
}
