using System.Text.Json;
using ScrollsAndSlots.Game.Core;

// Audit only: real engine, synthetic in-memory profiles, no save or content mutations.
internal static class RuneCombatAudit
{
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };
    public static int Run(string root, string output, bool starterOnly = false, bool planned = false)
    {
        Directory.CreateDirectory(output);
        GameContent content = GameContentLoader.Load(root);
        void Write(string file, object value) => File.WriteAllText(Path.Combine(output, file), JsonSerializer.Serialize(value, Json) + "\n");
        var progression = new List<object>();
        foreach (var (id, definition) in content.Families.Values.SelectMany(f => f.Members.Select(m => new KeyValuePair<string, (FamilyDefinition Family, FamilyMember Member)>(m.Id, (f, m)))).OrderBy(x => x.Key, StringComparer.Ordinal))
        {
            int natural = definition.Member.NaturalGrade ?? definition.Family.NaturalGrade;
            foreach (bool awakened in content.Training.Awakenings.ContainsKey(id) ? new[] { false, true } : new[] { false })
            for (int grade = natural; grade <= 6; grade++)
            for (int level = 1; level <= OwnedSummonRules.LevelCap(grade); level++)
            {
                var owned = OwnedSummonRules.Create(content, id, "unit") with { CurrentGrade = grade, Level = level, Awakened = awakened };
                var profile = new PlayerProfile { ProfileId = "audit", Summons = [owned], Team = [owned.Id] };
                CombatStats stats = ProfileActions.Unit(profile, content, owned.Id, false).Stats;
                progression.Add(new { member = id, natural, grade, level, awakened,
                    swLevelCoordinate = 1 + (level - 1.0) * (9 + grade * 5) / (grade * 10 - 1), stats });
            }
        }
        Write("progression.json", new { contentFingerprint = content.Fingerprint,
            planned, note = "All legal member/grade/level/awakening states. SW coordinate normalizes grade caps; it is not a source-stat parity claim.", rows = progression });
        Console.WriteLine($"Progression: {progression.Count} states.");
        string[][] rosters = [
            ["human-female-warrior-earth", "dwarf-male-priest-light", "troll-male-hunter-earth", "gnome-female-mage-water", "tauren-male-shaman-water"],
            ["gnome-male-mage-water", "dwarf-male-priest-light", "human-female-warrior-earth", "troll-male-hunter-earth", "tauren-male-shaman-water"],
            ["gnome-female-mage-water", "gnome-female-mage-fire", "gnome-female-mage-dark", "dwarf-male-priest-light", "dwarf-female-priest-water"],
            ["warrior-fire", "dwarf-male-priest-light", "troll-male-hunter-earth", "gnome-female-mage-water", "tauren-male-shaman-water"]
        ];
        var bands = new[] {
            new Band("entry", 3, 10, 2, 3, false, false), new Band("early", 3, 20, 3, 6, false, false),
            new Band("awakened", 3, 30, 3, 9, true, false), new Band("developing", 4, 40, 4, 9, true, false),
            new Band("advanced", 5, 50, 5, 12, true, false), new Band("max", 6, 60, 6, 12, true, true)
        };
        var rows = new List<Result>(); var builds = new List<object>();
        var date = new DateTimeOffset(2026, 9, 7, 12, 0, 0, TimeSpan.Zero);
        foreach (var band in bands.Where(b => !planned || b.Name == "max"))
        foreach (var (roster, party) in rosters.Select((r, i) => (r, party: i + 1)).Where(x => planned || (starterOnly ? x.party == 4 : x.party <= 3)))
        {
            var summons = roster.Select((id, i) => OwnedSummonRules.Create(content, id, "unit-" + i) with {
                CurrentGrade = Math.Max(band.Grade, OwnedSummonRules.Definition(content, id).Member.NaturalGrade ?? OwnedSummonRules.Definition(content, id).Family.NaturalGrade),
                Level = band.Level, Awakened = band.Awakened,
                SkillLevels = band.Skilled ? content.Kit(OwnedSummonRules.Definition(content, id).Member.SkillKitId).Skills.ToDictionary(x => x.Id, x => 1 + content.Training.Skills.GetValueOrDefault(x.Id, []).Count) : new Dictionary<string, int>()
            }).ToArray();
            var profile = new PlayerProfile { ProfileId = "rune-audit", Summons = summons, Team = summons.Select(x => x.Id).ToArray() };
            profile = AuthoredPartyGear.Equip(profile, content, band.Stars, band.Upgrade, 77621, accessories: band.Level >= 40);
            if (planned) profile = PlannedRuneBuild.Equip(profile,content);
            PlayerProfileRules.Validate(profile, content, content.AlphaRules.Limits);
            builds.Add(new { band, party, summons = profile.Summons,
                units = ProfileActions.Team(profile, content).Select(x => new { x.Id, x.DisplayName, x.Stats }),
                sets = profile.Summons.Select(s => new { s.Id, active = GearSystems.ActiveSets(profile, content, s.Id).Select(x => new { x.Set.Id, x.Count }) }),
                inventory = profile.Inventory, equipment = profile.EquipmentBySummon });
            foreach (var activity in content.Activities.Activities.Where(x => x.Kind is ActivityKind.Dungeon or ActivityKind.Elemental))
            foreach (int floor in Enumerable.Range(1, activity.Floors))
            foreach (var priority in new[] { AutoTargetPriority.Boss, AutoTargetPriority.Support })
            {
                int wins = 0, turns = 0, timeouts = 0, survivors = 0; var turnCounts = new List<int>();
                var events = new Dictionary<string, int>(); ulong? failureSeed = null; string[] lastFailure = [];
                for (ulong seed = 1; seed <= 20; seed++)
                {
                    var run = new ActiveEncounter { Id = "audit", ContentFingerprint = content.Fingerprint, ProfileFingerprint = "synthetic",
                        ActivityId = activity.Id, Floor = floor, Difficulty = GameDifficulty.Normal, Seed = seed, StartedAt = date };
                    BattleSession session = DungeonEncounters.Create(profile, content, run, activity);
                    BattleResult result = session.RunAuto(priority);
                    wins += result.Victory ? 1 : 0; turns += result.Turns; turnCounts.Add(result.Turns);
                    timeouts += result.Turns >= content.CombatRules.MaximumTurns ? 1 : 0;
                    survivors += session.Units.Count(x => x.Side == 0 && x.Health > 0);
                    foreach (var e in result.Events) {
                        string key = e.SkillId ?? "basic";
                        if (key.StartsWith("boss-", StringComparison.Ordinal) || key.StartsWith("tower-", StringComparison.Ordinal) || key.StartsWith("gear-", StringComparison.Ordinal))
                            events[key] = events.GetValueOrDefault(key) + 1;
                    }
                    if (!result.Victory && failureSeed is null) { failureSeed = seed; lastFailure = result.Events.TakeLast(5).Select(e => JsonSerializer.Serialize(e)).ToArray(); }
                }
                turnCounts.Sort();
                double p = wins / 20.0, z = 1.95996398454, denominator = 1 + z * z / 20;
                double center = (p + z * z / 40) / denominator, radius = z * Math.Sqrt(p * (1 - p) / 20 + z * z / 1600) / denominator;
                rows.Add(new Result(band.Name, party, activity.Id, floor, priority.ToString(), 20, wins,
                    Math.Round(center - radius, 4), Math.Round(center + radius, 4), turns / 20.0, turnCounts[18], survivors / 20.0, timeouts, failureSeed, lastFailure, events));
            }
            Write("dungeons.json", new { contentFingerprint = content.Fingerprint, complete = false, rows });
            Console.WriteLine($"{band.Name} party {party}: {rows.Sum(x => x.trials)} cumulative battles.");
        }
        Write("builds.json", new { contentFingerprint = content.Fingerprint, builds });
        Write("dungeons.json", new { contentFingerprint = content.Fingerprint, complete = true,
            planned, assumptions = (planned ? "Targeted core gear: each piece selected from 256 legal Rare +12 rolls, fixed main-stat/role scoring, no gems/grinds. Synthetic farm target, not acquisition measurement. " : "") + "90 floors; default parties 1-3, starter-only party 4; 6 bands; boss/support auto; seeds 1-20; default 10000-turn cap. Fixed legal Rare gear seed 77621, no roll selection/grinds/account upgrades. Synthetic fixtures bypass acquisition/unlocks/economy; grade at least natural grade. Rates conditional on ONE gear roll per build. Wilson intervals measure combat-seed uncertainty only. No manual/live/exhaustive-composition claim.", rows });
        Console.WriteLine($"Complete: {rows.Count} cases, {rows.Sum(x => x.trials)} battles.");
        return 0;
    }
    private sealed record Band(string Name, int Grade, int Level, int Stars, int Upgrade, bool Awakened, bool Skilled);
    private sealed record Result(string band, int party, string activity, int floor, string priority, int trials, int wins,
        double wilsonLow, double wilsonHigh, double averageTurns, int p95Turns, double averageSurvivors, int timeouts,
        ulong? firstFailureSeed, string[] lastFailure, Dictionary<string, int> mechanicEvents);
}
