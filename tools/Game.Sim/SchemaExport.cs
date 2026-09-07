using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Schema;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using ScrollsAndSlots.Game.Core;

internal static class SchemaExport
{
    public static int Run(string directory)
    {
        var options = new JsonSerializerOptions
        { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            TypeInfoResolver = new DefaultJsonTypeInfoResolver(), Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, false) } };
        (string Name, Type Type)[] roots = [
            ("gear-roll-tables",typeof(GearRuleSetFile)), ("legacy-gear-roll-tables",typeof(GearRuleSetFile)), ("difficulties",typeof(DifficultyFile)), ("stage-layout",typeof(StageLayoutFile)),
            ("zones",typeof(ZonesFile)), ("items",typeof(ItemsFile)), ("starter-team",typeof(StarterTeamFile)), ("effects",typeof(EffectsFile)),
            ("skills",typeof(SkillsFile)), ("families",typeof(FamiliesFile)), ("spell-variants",typeof(SpellPresentationFile)),
            ("alpha-progression",typeof(AlphaRuleSet)), ("combat-reference",typeof(CombatRuleSet)), ("summoning",typeof(SummoningRuleSet)),
            ("selection-summoning",typeof(SelectionSummonRules)), ("training",typeof(TrainingRules)), ("gear-systems",typeof(GearSystemsRules)),
            ("activities",typeof(ActivityRules)), ("dungeon-benchmarks",typeof(DungeonBenchmarkFile)), ("dungeon-encounters",typeof(DungeonEncounterFile)),
            ("raid-encounters",typeof(RaidRules)), ("arena-encounters",typeof(ArenaEncounterRules)), ("tower-encounters",typeof(TowerEncounterRules)),
            ("account-services",typeof(AccountRules)), ("world-boss",typeof(WorldBossRules)), ("refuge",typeof(RefugePresentation)), ("item-icons",typeof(ItemIconCatalogue)),
            ("player-appearance",typeof(PlayerAppearanceRules)), ("player-profile",typeof(PlayerProfile)), ("coop-message",typeof(CoopMessage)) ];
        Directory.CreateDirectory(directory);
        foreach (var (name, type) in roots)
        {
            JsonObject schema = (JsonObject)options.GetJsonSchemaAsNode(type, new JsonSchemaExporterOptions { TreatNullObliviousAsNonNullable = true });
            schema["$schema"] = "https://json-schema.org/draft/2020-12/schema";
            schema["$id"] = "https://scrolls-and-slots.local/schemas/" + name + ".schema.json";
            schema["title"] = name;
            schema["$comment"] = "Generated from the serialization contract by Game.Sim --export-schemas. GameContentLoader and profile validators additionally enforce cross-reference, gameplay range and migration constraints.";
            File.WriteAllText(Path.Combine(directory, name + ".schema.json"), schema.ToJsonString(new JsonSerializerOptions { WriteIndented = true }) + Environment.NewLine);
        }
        Console.WriteLine($"Exported {roots.Length} serialization schemas to {Path.GetFullPath(directory)}.");
        return 0;
    }
}
