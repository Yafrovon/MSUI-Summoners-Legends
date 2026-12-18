using System.Text;

using System.Text.Json.Nodes;



using Arpg.PackBuilder.Packaging;

using Arpg.Formats;



namespace Arpg.PackBuilder.Vanilla;



/// <summary>Vanilla spell IDs resolve to client kits, models, emitter textures/motion, and sounds. Client files stay read-only.</summary>

public sealed class VanillaSpellVisualPackCompiler

{

    public async Task<PackBuildResult> BuildAsync(string clientDataPath, string contentRoot, string outputRoot, bool replace, CancellationToken token = default)

    {

        string client = Path.GetFullPath(clientDataPath), output = Path.GetFullPath(outputRoot);

        PathSafety.EnsureNoOverlap(client, "Client", output, "Spell visual pack");

        PathSafety.EnsureNoOverlap(Path.GetFullPath(contentRoot), "Content", output, "Spell visual pack");

        PathSafety.EnsureNoReparsePoints(client, "Client"); PathSafety.EnsureNoReparsePoints(output, "Spell visual pack");

        string parent = Path.GetDirectoryName(output) ?? throw new InvalidDataException("Output needs a parent.");

        const string prefix = ".spell-visual-source-";

        string temporary = Path.Combine(parent, prefix + Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(temporary);

        try

        {

            using var mount = new MpqMount(client);

            var consumed = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            byte[]? Read(string path)

            {

                byte[]? bytes = mount.ReadFile(path);

                if (bytes is not null) consumed[path] = ContentHash.Sha256Hex(bytes);

                return bytes;

            }

            DbcFile Table(string name, int fields)

            {

                DbcFile table = DbcFile.Parse(Read($@"DBFilesClient\{name}.dbc") ?? throw new InvalidDataException("Missing " + name), name);

                if (table.FieldCount != fields) throw new InvalidDataException($"Expected vanilla {name} ({fields} fields), got {table.FieldCount}.");

                return table;

            }

            // Field layouts: WoWDBDefs 1.0.0.3980–1.12.3.6141; Spell field 115 also verified by CMaNGOS classic DBCStructure.h.

            DbcFile spells = Table("Spell", 173), visuals = Table("SpellVisual", 16), kits = Table("SpellVisualKit", 35), effects = Table("SpellVisualEffectName", 5), sounds = Table("SoundEntries", 29);

            static Dictionary<uint, int> Index(DbcFile t) => Enumerable.Range(0, t.RecordCount).ToDictionary(r => t.GetUInt(r, 0));

            var spellRows = Index(spells); var visualRows = Index(visuals); var kitRows = Index(kits); var effectRows = Index(effects); var soundRows = Index(sounds);

            int[] spellsToBuild = AssetDefinitions.Spells(contentRoot);

            var assets = new List<RecipeAsset>(); var modelData = new JsonObject(); var spellData = new JsonArray(); var soundCache = new Dictionary<uint, JsonArray>();

            string AddBytes(byte[] bytes, string id, string extension, string mediaType, string kind)

            {

                if (assets.Any(x => x.Id == id)) return id;

                string source = ContentHash.Sha256Hex(Encoding.UTF8.GetBytes(id)) + extension;

                File.WriteAllBytes(Path.Combine(temporary, source), bytes);

                assets.Add(new RecipeAsset { Id = id, Source = source, Kind = kind, MediaType = mediaType });

                return id;

            }

            JsonArray Sound(uint soundId)

            {

                if (soundCache.TryGetValue(soundId, out JsonArray? cached)) return (JsonArray)cached.DeepClone();

                var result = new JsonArray();

                if (soundRows.TryGetValue(soundId, out int row))

                {

                    string directory = sounds.GetString(row, 23);

                    for (int i = 3; i < 13; i++)

                    {

                        string file = sounds.GetString(row, i);

                        if (file.Length == 0) continue;

                        string path = directory.TrimEnd('\\') + "\\" + file;

                        byte[]? bytes = Read(path); if (bytes is null) continue;

                        string extension = Path.GetExtension(file).ToLowerInvariant();

                        string? media = extension switch { ".wav" => "audio/wav", ".mp3" => "audio/mpeg", ".ogg" => "audio/ogg", _ => null };

                        if (media is null) continue;

                        result.Add(AddBytes(bytes, $"audio/vanilla/spells/{soundId}-{i - 3}", extension, media, "audio"));

                    }

                }

                soundCache[soundId] = result; return (JsonArray)result.DeepClone();

            }

            var geometryIds=new Dictionary<string,uint>(StringComparer.OrdinalIgnoreCase);
            string? Model(uint effectId, string? sourcePath = null, bool particleGeometry=false)

            {

                string key = effectId.ToString(System.Globalization.CultureInfo.InvariantCulture);

                if (modelData.ContainsKey(key)) return key;

                if (!effectRows.TryGetValue(effectId, out int row) && sourcePath is null) return null;

                string path = sourcePath ?? effects.GetString(row, 2);

                if (string.IsNullOrWhiteSpace(path)) return null;

                path = Path.ChangeExtension(path, ".m2");

                byte[]? bytes = Read(path);

                if (bytes is null) { Console.WriteLine("[spell-visual] missing source model " + path); return null; }

                M2Model model = M2Reader.ParseVisual(bytes) ?? throw new InvalidDataException("Invalid spell model: " + path);

                var entry = new JsonObject { ["effectId"] = effectId, ["sourcePath"] = path, ["sourceHash"] = ContentHash.Sha256Hex(bytes), ["emitters"] = new JsonArray() };

                entry["materials"] = M2EffectTracks.Materials(model);
                entry["bones"] = M2EffectTracks.Bones(model);
                string? RibbonTexture(int slot)
                {
                    if (slot < 0 || slot >= model.Textures.Count || Read(model.Textures[slot].Filename) is not { } raw || TextureDecoding.TryDecodePng(raw) is not { } png) return null;
                    return AddBytes(png, $"textures/vanilla/spells/{effectId}-ribbon-{slot}", ".png", MediaTypes.Png, "texture");
                }
                entry["ribbons"] = M2EffectTracks.Ribbons(model, RibbonTexture);
                // Animated fades may start at zero. Keep their geometry for live alpha tracks.
                for (int j = 0; j < model.TransparencyStaticAlphas.Count; j++) model.TransparencyStaticAlphas[j] = 1;
                foreach (int colorKey in model.ReachableRestColors.Keys.ToArray()) model.ReachableRestColors[colorKey] = model.ReachableRestColors[colorKey] with { Alpha = 1 };
                var primitives = M2StaticMeshBuilder.Build(model, Read);

                if (primitives.Count > 0)

                {

                    string source = "effect-" + effectId + ".glb", assetId = "models/vanilla/spells/" + effectId;

                    var textures = model.Textures.Select((t,i) => (t,i)).Where(x => x.t.Filename.Length > 0).ToDictionary(x => x.i, x => Read(x.t.Filename) ?? []);
                    bool animated = !particleGeometry && model.HasSkeleton && SkinnedGlbWriter.SaveSkinnedGlb(model, textures, Path.Combine(temporary, source), model.Sequences.Select(x => (int)x.AnimationId).Distinct().ToArray());
                    if (!animated) StaticGlbWriter.Save(primitives, Path.Combine(temporary, source), "spell-effect");
                    entry["skeletal"] = animated;

                    assets.Add(new RecipeAsset { Id = assetId, Source = source, Kind = "model", MediaType = MediaTypes.GltfBinary }); entry["model"] = assetId;

                }

                for (int i = 0; i < model.ParticleEmitters.Count; i++)

                {

                    M2ParticleEmitterInfo emitter = model.ParticleEmitters[i];

                    string? textureId = null;

                    if (emitter.TextureName is { Length: > 0 } texturePath && Read(texturePath) is { } blp && TextureDecoding.TryDecodePng(blp) is { } png)

                        textureId = AddBytes(png, $"textures/vanilla/spells/{effectId}-{i}", ".png", MediaTypes.Png, "texture");

                    M2EmitterMotion? m = emitter.Motion;
                    int particleOffset=(int)BitConverter.ToUInt32(bytes,0x140)+i*504;
                    int geometryLength=(int)BitConverter.ToUInt32(bytes,particleOffset+24),geometryOffset=(int)BitConverter.ToUInt32(bytes,particleOffset+28);
                    string? geometry=null;
                    if(!particleGeometry&&geometryLength>1&&geometryOffset>=0&&geometryOffset<=bytes.Length-geometryLength)
                    {
                        string geometryPath=Encoding.UTF8.GetString(bytes,geometryOffset,geometryLength).TrimEnd('\0');
                        if(!geometryIds.TryGetValue(geometryPath,out uint geometryId))geometryIds[geometryPath]=geometryId=(uint)(10000000+geometryIds.Count);
                        geometry=Model(geometryId,geometryPath,true);
                    }

                    ((JsonArray)entry["emitters"]!).Add(new JsonObject

                    {

                        ["geometry"] = geometry, ["index"] = i, ["texture"] = textureId, ["position"] = new JsonArray(emitter.Position.X, emitter.Position.Y, emitter.Position.Z),

                        ["scale"] = emitter.Scale, ["blendMode"] = emitter.BlendMode, ["rows"] = emitter.TileRows, ["columns"] = emitter.TileCols,

                        ["speed"] = m?.EmissionSpeed ?? .5, ["variation"] = m?.SpeedVariation ?? .2, ["gravity"] = m?.Gravity ?? 0,

                        ["lifespan"] = m?.Lifespan ?? .5, ["rate"] = m?.EmissionRate ?? 18, ["spread"] = m?.VerticalRange ?? 1,

                        ["areaLength"] = m?.EmissionAreaLength ?? 0, ["areaWidth"] = m?.EmissionAreaWidth ?? 0,

                        ["motionStatus"] = "source-keyframes", ["animation"] = M2EffectTracks.Particle(model, i),

                    });

                }

                modelData[key] = entry; return key;

            }

            JsonObject Phase(uint kitId)

            {

                var nodes = new JsonArray(); var phase = new JsonObject { ["kitId"] = kitId, ["effects"] = nodes, ["sounds"] = new JsonArray() };

                if (!kitRows.TryGetValue(kitId, out int row)) return phase;

                phase["animationId"] = kits.GetUInt(row, 2); phase["sounds"] = Sound(kits.GetUInt(row, 13));

                string[] attachments = ["head", "chest", "base", "left-hand", "right-hand", "breath", "special-0", "special-1", "special-2", "world"];

                for (int field = 3; field <= 12; field++)

                    if (Model(kits.GetUInt(row, field)) is { } model) nodes.Add(new JsonObject { ["effect"] = model, ["attachment"] = attachments[field - 3] });

                return phase;

            }

            foreach (int spellId in spellsToBuild.Distinct().Order())

            {

                token.ThrowIfCancellationRequested();

                if (!spellRows.TryGetValue((uint)spellId, out int sr)) throw new InvalidDataException("Unknown source spell " + spellId);

                uint visualId = spells.GetUInt(sr, 115);

                var entry = new JsonObject { ["spellId"] = spellId, ["visualId"] = visualId };

                if (visualRows.TryGetValue(visualId, out int vr))

                {

                    entry["precast"] = Phase(visuals.GetUInt(vr, 1)); entry["cast"] = Phase(visuals.GetUInt(vr, 2));

                    entry["impact"] = Phase(visuals.GetUInt(vr, 3)); entry["aura"] = Phase(visuals.GetUInt(vr, 4));
                    entry["channel"] = Phase(visuals.GetUInt(vr,5));
                    var area=Phase(visuals.GetUInt(vr,13));
                    if(visuals.GetUInt(vr,11)!=0&&Model(visuals.GetUInt(vr,12)) is {} areaModel)
                        area["effects"]!.AsArray().Add(new JsonObject{["effect"]=areaModel,["attachment"]="world"});
                    entry["area"]=area;

                    if (visuals.GetUInt(vr, 6) != 0 && Model(visuals.GetUInt(vr, 7)) is { } missile)

                        entry["travel"] = new JsonObject { ["effects"] = new JsonArray(new JsonObject { ["effect"] = missile, ["attachment"] = "missile" }), ["sounds"] = Sound(visuals.GetUInt(vr, 10)) };

                }

                spellData.Add(entry);

            }

            var markers=new JsonObject();
            string[] markerNames=["TalkToMe","TalkToMeQuestionMark","TalkToMeQuestion_Grey","TalkToMeGrey","TalkToMeQuestion_LTBlue"];
            for(int i=0;i<markerNames.Length;i++)
                markers[markerNames[i]]=Model((uint)(9000000+i),@"Interface\Buttons\"+markerNames[i]+".m2")??throw new InvalidDataException("Missing quest marker "+markerNames[i]);
            var data = new JsonObject { ["questMarkers"] = markers, ["schemaVersion"] = 1, ["revision"] = "vanilla-spell-visual-1", ["spells"] = spellData, ["models"] = modelData,

                ["adaptation"] = "Vanilla kit/model identity, skeletal clips, material/bone/emitter tracks, ribbon textures and geometry-particle models. Runtime particle simulation remains an adaptation." };

            File.WriteAllText(Path.Combine(temporary, "spell-visuals.json"), data.ToJsonString());

            assets.Add(new RecipeAsset { Id = "data/vanilla/spell-visuals", Source = "spell-visuals.json", Kind = "data", MediaType = MediaTypes.Json, DependsOn = assets.Select(x => x.Id).ToArray() });

            var recipe = new PackRecipe { SchemaVersion = PackSchema.RecipeVersion, PackVersion = "vanilla-spell-visual-1",

                Source = new PackSource { Client = "world-of-warcraft", Era = "vanilla", Build = "1.12.1", Fingerprint = ContentHash.AsContentId(ContentHash.Sha256Hex(Encoding.UTF8.GetBytes(string.Join('\n', consumed.Select(x => x.Key + ":" + x.Value))))) }, Assets = assets };

            Console.WriteLine($"[spell-visual] {spellData.Count} spells, {modelData.Count} effect models, {assets.Count} pack assets");

            return await new PackCompiler().BuildAsync(recipe, temporary, output, replace, token);

        }

        finally

        {

            string resolved = Path.GetFullPath(temporary);

            StringComparison comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

            if (!string.Equals(Path.GetDirectoryName(resolved), Path.GetFullPath(parent), comparison) || !Path.GetFileName(resolved).StartsWith(prefix, StringComparison.Ordinal)) throw new InvalidOperationException("Spell visual cleanup escaped its owned temporary directory.");

            if (Directory.Exists(resolved)) Directory.Delete(resolved, true);

        }

    }

}

