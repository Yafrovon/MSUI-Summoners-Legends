using System.Text.Json;
using ScrollsAndSlots.Game.Core;

// Exports live guide contracts and exercises all raid floors using recorded planned builds.
internal static class RuneGuideAudit
{
    public static int Run(string root, string output, string buildsPath)
    {
        Directory.CreateDirectory(output);
        GameContent content = GameContentLoader.Load(root);
        var json = new JsonSerializerOptions { WriteIndented = true };
        var pages = content.Activities.Activities.Where(a => a.Kind is ActivityKind.Dungeon or ActivityKind.Elemental)
            .Select(a => new { a.Id, a.DisplayName, floors = Enumerable.Range(1,a.Floors).Select(f => new { floor = f, guide = DungeonGuide.For(content,a,f) }) });
        File.WriteAllText(Path.Combine(output,"guides.json"),JsonSerializer.Serialize(new { contentFingerprint = content.Fingerprint, pages },json));
        using var builds = JsonDocument.Parse(File.ReadAllText(buildsPath));
        var rows = new List<object>();
        var activity = content.Activities.Activities.Single(a => a.Kind == ActivityKind.Raid);
        foreach (var build in builds.RootElement.GetProperty("builds").EnumerateArray())
        {
            var summons = build.GetProperty("summons").Deserialize<OwnedSummon[]>()!;
            var profile = new PlayerProfile { ProfileId = "raid-audit", Summons = summons, Team = summons.Select(s => s.Id).ToArray(),
                Inventory = build.GetProperty("inventory").Deserialize<ItemInstance[]>()!,
                EquipmentBySummon = build.GetProperty("equipment").Deserialize<Dictionary<string, Dictionary<GearSlot,string>>>()! };
            PlayerProfileRules.Validate(profile,content,content.AlphaRules.Limits);
            foreach (int floor in Enumerable.Range(1,activity.Floors))
            {
                int wins = 0, turns = 0, timeouts = 0;
                for (ulong seed = 1; seed <= 20; seed++)
                {
                    var run = new ActiveEncounter { Id = "raid-audit", ContentFingerprint = content.Fingerprint, ProfileFingerprint = "synthetic",
                        ActivityId = activity.Id, Floor = floor, Seed = seed };
                    var result = RaidEncounters.Create(profile,content,run,activity).RunAuto(AutoTargetPriority.Boss);
                    wins += result.Victory ? 1 : 0; turns += result.Turns;
                    timeouts += result.Turns >= content.CombatRules.MaximumTurns ? 1 : 0;
                }
                rows.Add(new { party = build.GetProperty("party").GetInt32(), floor, trials = 20, wins, averageTurns = turns / 20.0, timeouts });
            }
        }
        File.WriteAllText(Path.Combine(output,"raids.json"),JsonSerializer.Serialize(new { contentFingerprint = content.Fingerprint, complete = true,
            assumptions = "Four recorded planned max-level parties, default two authored helper parties, all five floors, seeds 1-20, automatic boss focus. Synthetic diagnostic; helpers are not fully developed player teams.", rows },json));
        Console.WriteLine($"Exported 90 guide pages and {rows.Count * 20} raid battles.");
        return 0;
    }
}
