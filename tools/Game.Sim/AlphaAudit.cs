using System.Text.Json;
using ScrollsAndSlots.Game.Core;

internal static class AlphaAudit
{
    // Pure in-memory balance simulation. No profile files, server, listener, or game scene is opened.
    public static int Run(string root, string? output)
    {
        GameContent content = GameContentLoader.Load(root);
        ActivityDefinition raid = ActivityService.Definition(content, "onyxia-raid");
        string[] members = ["human-female-warrior-earth", "human-male-paladin-light", "dwarf-male-priest-light", "tauren-female-shaman-water", "gnome-male-mage-water"];
        var rows = new List<object>();
        foreach (var config in new (string Name, int Grade, int Level, int Stars, int Upgrade)[] { ("unprepared", 3, 15, 0, 0),
            ("developing", 5, 40, 4, 6), ("developed", 6, 60, 6, 12), ("three-developed-parties", 6, 60, 6, 12) })
        {
            OwnedSummon[] summons = members.Select((id, i) => OwnedSummonRules.Create(content, id, "audit-" + i) with
                { CurrentGrade = Math.Max(config.Grade, (OwnedSummonRules.Definition(content, id).Member.NaturalGrade ?? OwnedSummonRules.Definition(content, id).Family.NaturalGrade)), Level = config.Level, Awakened = config.Stars > 0,
                    SkillLevels = config.Grade == 6 ? content.Kit(OwnedSummonRules.Definition(content, id).Member.SkillKitId).Skills.ToDictionary(x => x.Id, x => 1 + content.Training.Skills.GetValueOrDefault(x.Id, []).Count) : new Dictionary<string, int>() }).ToArray();
            var profile = new PlayerProfile { ProfileId = "isolated-balance-audit", Summons = summons, Team = summons.Select(x => x.Id).ToArray() };
            if (config.Stars > 0) profile = AuthoredPartyGear.Equip(profile, content, config.Stars, config.Upgrade, 99271, accessories: true);
            for (int floor = 1; floor <= 5; floor++)
            {
                int wins = 0, turns = 0; long health = 0;
                for (ulong seed = 1; seed <= 20; seed++)
                {
                    var run = new ActiveEncounter { Id = "audit", ContentFingerprint = content.Fingerprint, ProfileFingerprint = "in-memory-only",
                        ActivityId = raid.Id, Difficulty = GameDifficulty.Normal, Floor = floor, Seed = seed };
                    if (config.Name == "three-developed-parties") run = run with { Coop = new CoopRun { RoomId = "audit", SharedSeed = seed, LocalSeat = 0,
                        Parties = Enumerable.Range(0, 3).Select(seat => new CoopParty(seat, "Audit " + seat, profile with { ProfileId = "audit-party-" + seat })).ToArray() } };
                    BattleSession session = RaidEncounters.Create(profile, content, run, raid);
                    BattleResult result = session.RunAuto(); wins += result.Victory ? 1 : 0; turns += result.Turns;
                    health += session.Units.Where(x => x.Side == 1).Sum(x => (long)x.Health);
                }
                rows.Add(new { party = config.Name, floor, trials = 20, wins, averageTurns = turns / 20.0, averageBossHealth = health / 20.0 });
            }
        }
        string json = JsonSerializer.Serialize(new { contentFingerprint = content.Fingerprint, raidTuning = content.Raids.Revision,
            note = "Fixed player loadouts plus two fixed helper parties. Pure simulations; no runtime or save access. Auto AI, seeds 1-20.", raids = rows }, new JsonSerializerOptions { WriteIndented = true });
        if (output is not null) File.WriteAllText(Path.GetFullPath(output), json + Environment.NewLine);
        Console.WriteLine(json);
        return 0;
    }
}
