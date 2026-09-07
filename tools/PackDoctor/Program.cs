using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using ScrollsAndSlots.M0;

return PackDoctor.Run(args);

internal static class PackDoctor
{
    public static int Run(string[] arguments)
    {
        if (arguments.Length == 1 && arguments[0] == "--self-test")
        {
            return SelfTest();
        }

        if (arguments.Length == 2 && arguments[0] == "--create-smoke-pack")
        {
            CreateSmokePack(arguments[1]);
            Console.WriteLine($"Created synthetic vanilla-spike smoke pack: {Path.GetFullPath(arguments[1])}");
            return 0;
        }

        if (arguments.Length == 2 && arguments[0] == "--all")
        {
            string root = Path.GetFullPath(arguments[1]);
            string[] packs = Directory.GetDirectories(root).Where(p => File.Exists(Path.Combine(p, "manifest.json"))).Order(StringComparer.Ordinal).ToArray();
            if (packs.Length == 0) { Console.Error.WriteLine("No packs found."); return 1; }
            int failed = 0;
            foreach (string pack in packs) failed += PrintValidation(PackValidator.Validate(pack, requireModel: false)) == 0 ? 0 : 1;
            Console.WriteLine($"Verified {packs.Length} packs; {failed} failed."); return failed == 0 ? 0 : 1;
        }

        if (arguments.Length != 1)
        {
            Console.Error.WriteLine("Usage: PackDoctor <pack-directory> | --self-test | --create-smoke-pack <directory>");
            return 2;
        }

        return PrintValidation(PackValidator.Validate(arguments[0]));
    }

    private static int PrintValidation(PackValidationResult result)
    {
        if (result.IsValid)
        {
            Console.WriteLine($"VALID: {result.Manifest!.PackVersion} ({result.Manifest.ContentId})");
            if (result.SelectedAsset is not null) Console.WriteLine($"Model: {result.SelectedAsset.Id} -> {result.SelectedAssetPath}");
            return 0;
        }

        foreach (var error in result.Errors)
        {
            Console.Error.WriteLine($"ERROR: {error}");
        }

        return 1;
    }

    private static int SelfTest()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"scrolls-slots-pack-test-{Guid.NewGuid():N}");
        try
        {
            CreateSmokePack(directory);
            var valid = PackValidator.Validate(directory);
            Require(valid.IsValid, "synthetic pack should validate");

            var manifestPath = Path.Combine(directory, PackValidator.ManifestFileName);
            var original = File.ReadAllText(manifestPath);
            var manifest = JsonSerializer.Deserialize<PackManifest>(original)!;
            var objectPath = manifest.Assets[0].ObjectPath;
            File.WriteAllText(manifestPath, original.Replace(objectPath, "../proof.glb", StringComparison.Ordinal));
            var traversal = PackValidator.Validate(directory);
            Require(!traversal.IsValid && traversal.Errors.Any(error => error.Contains("dot segments", StringComparison.Ordinal)),
                "path traversal should be rejected");

            File.WriteAllText(manifestPath,
                original.Replace(objectPath, "objects/\\u0000bad.glb", StringComparison.Ordinal));
            var malformedPath = PackValidator.Validate(directory);
            Require(!malformedPath.IsValid && malformedPath.Errors.Any(error =>
                    error.Contains("could not be resolved", StringComparison.OrdinalIgnoreCase)),
                "malformed paths should be rejected without throwing");

            JsonObject nullAssetManifest = JsonNode.Parse(original)!.AsObject();
            nullAssetManifest["assets"]!.AsArray().Insert(0, null);
            File.WriteAllText(manifestPath, nullAssetManifest.ToJsonString());
            var nullAsset = PackValidator.Validate(directory);
            Require(!nullAsset.IsValid && nullAsset.Errors.Any(error =>
                    error.Contains("null entries", StringComparison.OrdinalIgnoreCase)),
                "null asset entries should be rejected without throwing");

            JsonObject nullDependencyManifest = JsonNode.Parse(original)!.AsObject();
            nullDependencyManifest["assets"]!.AsArray()[0]!["dependsOn"] = new JsonArray((string?)null);
            File.WriteAllText(manifestPath, nullDependencyManifest.ToJsonString());
            var nullDependency = PackValidator.Validate(directory);
            Require(!nullDependency.IsValid && nullDependency.Errors.Any(error =>
                    error.Contains("dependencies must not contain", StringComparison.OrdinalIgnoreCase)),
                "null dependency entries should be rejected without throwing");

            File.WriteAllText(manifestPath, original);
            var modelPath = Path.Combine(directory, objectPath.Replace('/', Path.DirectorySeparatorChar));
            var bytes = File.ReadAllBytes(modelPath);
            bytes[^1] ^= 0x01;
            File.WriteAllBytes(modelPath, bytes);
            var badHash = PackValidator.Validate(directory);
            Require(!badHash.IsValid && badHash.Errors.Any(error => error.Contains("mismatch", StringComparison.OrdinalIgnoreCase)),
                "incorrect hash should be rejected");

            var externalUriDirectory = Path.Combine(directory, "external-uri");
            CreateSmokePack(externalUriDirectory, externalUri: true);
            var externalUri = PackValidator.Validate(externalUriDirectory);
            Require(!externalUri.IsValid && externalUri.Errors.Any(error =>
                    error.Contains("external URI", StringComparison.OrdinalIgnoreCase)),
                "GLBs with external URIs should be rejected");

            string dataDirectory = Path.Combine(directory, "data-only");
            Directory.CreateDirectory(dataDirectory);
            byte[] payload = Encoding.UTF8.GetBytes("{}");
            string hash = Convert.ToHexStringLower(SHA256.HashData(payload));
            string dataObject = $"objects/sha256/{hash[..2]}/{hash}.json";
            Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(dataDirectory, dataObject))!);
            File.WriteAllBytes(Path.Combine(dataDirectory, dataObject), payload);
            var dataPayload = new PackManifest { SchemaVersion = 1, PackVersion = "data-test", Generator = "self-test",
                Source = new PackSource { Client = "world-of-warcraft", Era = "vanilla", Build = "1.12.1" },
                Assets = [new PackAsset { Id = "data/test", Kind = "data", MediaType = "application/json", ObjectPath = dataObject, Size = payload.Length, Sha256 = hash }] };
            var dataManifest = new PackManifest { SchemaVersion = dataPayload.SchemaVersion, PackVersion = dataPayload.PackVersion,
                Generator = dataPayload.Generator, Source = dataPayload.Source, Assets = dataPayload.Assets, ContentId = PackValidator.ComputeContentId(dataPayload) };
            File.WriteAllText(Path.Combine(dataDirectory, "manifest.json"), JsonSerializer.Serialize(dataManifest));
            Require(PackValidator.Validate(dataDirectory, requireModel: false).IsValid, "Data-only packs should validate without requiring a model.");
            Require(!PackValidator.Validate(dataDirectory).IsValid, "Model-required callers must still reject data-only packs.");
            Console.WriteLine("PackDoctor self-test passed: valid model/data packs, required-model checks, traversal, malformed/null entries, hash mismatch and external URI rejection.");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"PackDoctor self-test failed: {exception.Message}");
            return 1;
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, true);
            }
        }
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static void CreateSmokePack(string destination, bool externalUri = false)
    {
        var root = Path.GetFullPath(destination);
        var modelBytes = BuildTriangleGlb(externalUri);
        var hash = Convert.ToHexString(SHA256.HashData(modelBytes)).ToLowerInvariant();
        var objectPath = $"objects/sha256/{hash[..2]}/{hash}.glb";
        var modelPath = Path.Combine(root, objectPath.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(modelPath)!);
        File.WriteAllBytes(modelPath, modelBytes);

        var payload = new PackManifest
        {
            SchemaVersion = 1,
            PackVersion = "0.1.0",
            Generator = "scrolls-and-slots-packdoctor/0.1",
            Source = new PackSource { Client = "wow", Era = "vanilla", Build = "1.12.1" },
            Assets =
            [
                new PackAsset
                {
                    Id = "synthetic-character-proof",
                    Kind = "model",
                    MediaType = "model/gltf-binary",
                    ObjectPath = objectPath,
                    Sha256 = hash,
                    Size = modelBytes.Length,
                    DependsOn = [],
                    Metadata = new System.Text.Json.Nodes.JsonObject { ["scale"] = 1.0 }
                }
            ]
        };
        var manifest = new PackManifest
        {
            SchemaVersion = payload.SchemaVersion,
            PackVersion = payload.PackVersion,
            Generator = payload.Generator,
            Source = payload.Source,
            Assets = payload.Assets,
            ContentId = PackValidator.ComputeContentId(payload)
        };
        File.WriteAllText(Path.Combine(root, PackValidator.ManifestFileName),
            JsonSerializer.Serialize(manifest, new JsonSerializerOptions { WriteIndented = true }));
    }

    private static byte[] BuildTriangleGlb(bool externalUri = false)
    {
        const string embeddedJson = "{\"asset\":{\"version\":\"2.0\",\"generator\":\"Scrolls & Slots Vanilla Spike\"},\"scene\":0,\"scenes\":[{\"nodes\":[0]}],\"nodes\":[{\"mesh\":0,\"name\":\"ProofTriangle\"}],\"meshes\":[{\"primitives\":[{\"attributes\":{\"POSITION\":0},\"indices\":1}]}],\"buffers\":[{\"byteLength\":42}],\"bufferViews\":[{\"buffer\":0,\"byteOffset\":0,\"byteLength\":36,\"target\":34962},{\"buffer\":0,\"byteOffset\":36,\"byteLength\":6,\"target\":34963}],\"accessors\":[{\"bufferView\":0,\"componentType\":5126,\"count\":3,\"type\":\"VEC3\",\"max\":[0.8,1.6,0],\"min\":[-0.8,0,0]},{\"bufferView\":1,\"componentType\":5123,\"count\":3,\"type\":\"SCALAR\",\"max\":[2],\"min\":[0]}]}";
        var json = externalUri
            ? embeddedJson.Replace("\"byteLength\":42}", "\"byteLength\":42,\"uri\":\"../outside.bin\"}", StringComparison.Ordinal)
            : embeddedJson;
        var jsonBytes = Pad(Encoding.UTF8.GetBytes(json), 0x20);
        var binary = new byte[44];
        var positions = new[] { -0.8f, 0f, 0f, 0.8f, 0f, 0f, 0f, 1.6f, 0f };
        for (var index = 0; index < positions.Length; index++)
        {
            BinaryPrimitives.WriteSingleLittleEndian(binary.AsSpan(index * 4, 4), positions[index]);
        }
        BinaryPrimitives.WriteUInt16LittleEndian(binary.AsSpan(36, 2), 0);
        BinaryPrimitives.WriteUInt16LittleEndian(binary.AsSpan(38, 2), 1);
        BinaryPrimitives.WriteUInt16LittleEndian(binary.AsSpan(40, 2), 2);

        var totalLength = 12 + 8 + jsonBytes.Length + 8 + binary.Length;
        var glb = new byte[totalLength];
        BinaryPrimitives.WriteUInt32LittleEndian(glb.AsSpan(0, 4), 0x46546C67);
        BinaryPrimitives.WriteUInt32LittleEndian(glb.AsSpan(4, 4), 2);
        BinaryPrimitives.WriteUInt32LittleEndian(glb.AsSpan(8, 4), (uint)totalLength);
        BinaryPrimitives.WriteUInt32LittleEndian(glb.AsSpan(12, 4), (uint)jsonBytes.Length);
        BinaryPrimitives.WriteUInt32LittleEndian(glb.AsSpan(16, 4), 0x4E4F534A);
        jsonBytes.CopyTo(glb, 20);
        var binaryHeader = 20 + jsonBytes.Length;
        BinaryPrimitives.WriteUInt32LittleEndian(glb.AsSpan(binaryHeader, 4), (uint)binary.Length);
        BinaryPrimitives.WriteUInt32LittleEndian(glb.AsSpan(binaryHeader + 4, 4), 0x004E4942);
        binary.CopyTo(glb, binaryHeader + 8);
        return glb;
    }

    private static byte[] Pad(byte[] source, byte value)
    {
        var result = new byte[(source.Length + 3) & ~3];
        source.CopyTo(result, 0);
        result.AsSpan(source.Length).Fill(value);
        return result;
    }
}
