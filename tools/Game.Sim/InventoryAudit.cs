using System.Diagnostics;
using System.Text.Json;
using ScrollsAndSlots.Game.Core;

internal static class InventoryAudit
{
    public static int Run(string root, string? output)
    {
        GameContent content = GameContentLoader.Load(root);
        PlayerProfile profile = ProfileActions.NewGame(content, "isolated-inventory-audit", 917);
        string member = profile.Summons[0].MemberId;
        profile = profile with { Summons = [.. profile.Summons, .. Enumerable.Range(0, 2000).Select(i => OwnedSummonRules.Create(content, member, "stored-" + i, SummonLocation.Storage))] };
        ItemDefinition[] definitions = content.Items.Values.ToArray();
        profile = profile with { Inventory = profile.Inventory.Concat(Enumerable.Range(0, 10000 - profile.Inventory.Count).Select(i => GearSystems.AddRollProperties(
            ItemRoller.Roll(definitions[i % definitions.Length], 1 + i % 6, ItemQuality.Rare, (ulong)i + 1, content.GearRules), content) with { Id = "audit-item-" + i })).ToArray() };
        var timings = new Dictionary<string, double>();
        void Measure(string name, Action action) { var watch = Stopwatch.StartNew(); action(); timings[name] = watch.Elapsed.TotalMilliseconds; }
        Measure("validate", () => PlayerProfileRules.Validate(profile, content, content.AlphaRules.Limits));
        int matches = 0; Measure("searchBackpack", () => matches = GearSystems.Search(profile, content, new GearSearch { BackpackOnly = true }).Count());
        string json = ""; Measure("serialize", () => json = ProfileSaveService.Serialize(profile, content));
        Measure("deserialize", () => ProfileSaveService.Deserialize(json, content));
        IReadOnlyList<GearSuggestion> suggestions = [];
        Measure("suggestHeadForParty", () => suggestions = GearSystems.Suggest(profile, content, profile.Team[0], GearSlot.Head, StatKind.HitPoints));
        string result = JsonSerializer.Serialize(new { contentFingerprint = content.Fingerprint, summons = profile.Summons.Count, gear = profile.Inventory.Count,
            matches, suggestions = suggestions.Count, serializedBytes = System.Text.Encoding.UTF8.GetByteCount(json), milliseconds = timings,
            note = "Single local measurement, pure in-memory profile, no live save or renderer. Includes first-use overhead; not a timing assertion." }, new JsonSerializerOptions { WriteIndented = true });
        if (output is not null) File.WriteAllText(Path.GetFullPath(output), result + Environment.NewLine);
        Console.WriteLine(result); return 0;
    }
}
