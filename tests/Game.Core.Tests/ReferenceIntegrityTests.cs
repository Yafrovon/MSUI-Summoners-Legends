using System.Security.Cryptography;
using System.Text.Json;

namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class ReferenceIntegrityTests
{
    [Fact]
    public void CapturedReferencesMatchTheirManifestHashesAndEveryBossMapping()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "content", "references", "swarfarm", "2026-09-04");
        using JsonDocument manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "manifest.json")));
        foreach (string section in new[] { "levels", "monsters" })
            foreach (JsonElement entry in manifest.RootElement.GetProperty(section).EnumerateArray())
            {
                string filename = entry.GetProperty("file").GetString()!;
                Assert.Equal(Path.GetFileName(filename), filename);
                byte[] bytes = File.ReadAllBytes(Path.Combine(root, filename));
                Assert.Equal(entry.GetProperty("sha256").GetString(), Convert.ToHexStringLower(SHA256.HashData(bytes)));
            }
        Assert.Equal(30, TestContent.Value.DungeonBenchmarks.Count);
        foreach (DungeonBenchmark benchmark in TestContent.Value.DungeonBenchmarks.Values)
        {
            using JsonDocument raw = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, $"level-{benchmark.ReferenceLevelId}.json")));
            JsonElement[] waves = raw.RootElement.GetProperty("waves").EnumerateArray().ToArray();
            JsonElement boss = waves[^1].GetProperty("enemies").EnumerateArray().Single(x => x.GetProperty("monster").GetInt32() == benchmark.ReferenceMonsterId);
            Assert.Equal(raw.RootElement.GetProperty("floor").GetInt32(), benchmark.Floor);
            Assert.Equal(boss.GetProperty("hp").GetInt32(), benchmark.SourceStats.MaxHealth);
            Assert.Equal(boss.GetProperty("attack").GetInt32(), benchmark.SourceStats.Attack);
            Assert.Equal(boss.GetProperty("defense").GetInt32(), benchmark.SourceStats.Defense);
            Assert.Equal(boss.GetProperty("speed").GetInt32(), benchmark.SourceStats.Speed);
            Assert.Equal(boss.GetProperty("resist").GetInt32(), benchmark.SourceStats.Resistance);
            // Source facts stay immutable; explicit project mapping scales may differ.
        }
    }

    [Fact]
    public void PlayerFamilyPlanHasEightySexSpecificFamiliesAndFourHundredUniqueAwakenedNames()
    {
        using JsonDocument plan = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "content", "planning", "family-plan.json")));
        JsonElement[] families = plan.RootElement.GetProperty("families").EnumerateArray().ToArray();
        Assert.Equal(80, families.Length);
        Assert.Equal(20, families.Count(x => x.GetProperty("initialAlpha").GetBoolean()));
        Assert.Equal(8, families.Select(x => x.GetProperty("race").GetString()).Distinct().Count());
        Assert.Equal(80, families.Select(x => x.GetProperty("id").GetString()).Distinct().Count());
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (JsonElement family in families)
        {
            JsonElement[] members = family.GetProperty("members").EnumerateArray().ToArray();
            Assert.Equal(5, members.Length);
            Assert.Equal(5, members.Select(x => x.GetProperty("element").GetString()).Distinct().Count());
            foreach (JsonElement member in members) Assert.True(names.Add(member.GetProperty("awakenedName").GetString()!));
        }
        Assert.Equal(400, names.Count);
        Assert.Equal(2, families.Select(x => x.GetProperty("sex").GetString()).Distinct().Count());
    }
}
