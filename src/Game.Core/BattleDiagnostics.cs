using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ScrollsAndSlots.Game.Core;

public static class BattleDiagnostics
{
    public const int RetainedEvents = 4000;
    public const int RetainedFiles = 20;
    public static BattleResult Bounded(BattleResult battle) => battle with
    { TotalEventCount = Math.Max(battle.TotalEventCount, battle.Events.Count), Events = battle.Events.TakeLast(RetainedEvents).ToArray() };

    public static void Write(string directory, EncounterOutcome outcome, GameContent content)
    {
        Directory.CreateDirectory(directory);
        string hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(outcome.EncounterId)))[..16];
        string path = Path.Combine(directory, $"combat-{DateTimeOffset.UtcNow:yyyyMMddHHmmssfffffff}-{hash}.json");
        var report = new { schemaVersion = 1, contentFingerprint = content.Fingerprint, combatRevision = content.CombatRules.Revision,
            economyRevision = content.AlphaRules.Revision, raidRevision = content.Raids.Revision,
            note = "Bounded diagnostic tail. Seed and content fingerprint identify the rules; totalEventCount reports omitted history. No private co-op partner profiles are exported.",
            outcome = outcome with { Battle = Bounded(outcome.Battle) } };
        File.WriteAllText(path, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
        foreach (string stale in Directory.EnumerateFiles(directory, "combat-*.json").Where(p => System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p), @"^combat-\d{21}-[0-9a-f]{16}\.json$"))
            .OrderByDescending(Path.GetFileName, StringComparer.Ordinal).Skip(RetainedFiles)) File.Delete(stale);
    }
}
