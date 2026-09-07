using System.Text.Json;
using ScrollsAndSlots.Game.Core;

internal static class ModeAudit
{
    // Fixed synthetic profiles, no live save, scene, listener or external state.
    public static int Run(string root, string? output, int? onlyParty = null)
    {
        GameContent content = GameContentLoader.Load(root);
        DateTimeOffset date = new(2026, 9, 5, 12, 0, 0, TimeSpan.Zero);
        string[][] rosters = [
            ["human-female-warrior-earth", "human-male-paladin-light", "dwarf-male-priest-light", "tauren-female-shaman-water", "gnome-male-mage-water"],
            ["gnome-female-mage-water", "gnome-male-mage-water", "dwarf-male-priest-light", "tauren-female-shaman-water", "troll-male-hunter-earth"],
            ["night-elf-female-druid-earth", "night-elf-male-druid-earth", "dwarf-male-priest-light", "tauren-female-shaman-water", "gnome-female-mage-water"],
            ["gnome-female-mage-water", "dwarf-female-priest-water", "dwarf-male-priest-light", "tauren-female-shaman-earth", "gnome-male-mage-water"],
            ["gnome-female-mage-water", "gnome-female-mage-water", "dwarf-female-priest-water", "dwarf-male-priest-light", "human-female-paladin-water"],
            ["gnome-female-mage-water", "gnome-female-mage-fire", "gnome-female-mage-dark", "dwarf-male-priest-light", "dwarf-female-priest-water"],
            ["night-elf-male-druid-earth", "dwarf-male-priest-light", "gnome-male-mage-water", "tauren-male-shaman-water", "troll-male-hunter-earth"],
            ["gnome-female-mage-water", "gnome-female-mage-fire", "gnome-female-mage-dark", "dwarf-male-priest-light", "dwarf-female-priest-water"]
        ];
        var results = new List<ModeResult>();
        foreach (var (members, index) in rosters.Select((x, i) => (x, i)).Where(x => onlyParty is null || x.i + 1 == onlyParty))
        {
            var summons = members.Select((id, i) => OwnedSummonRules.Create(content, id, "audit-" + i) with
            { CurrentGrade = 6, Level = 60, Awakened = true,
                SkillLevels = content.Kit(OwnedSummonRules.Definition(content, id).Member.SkillKitId).Skills.ToDictionary(x => x.Id, x => 1 + content.Training.Skills.GetValueOrDefault(x.Id, []).Count) }).ToArray();
            var profile = AuthoredPartyGear.Equip(new PlayerProfile { ProfileId = "mode-audit", Summons = summons, Team = summons.Select(x => x.Id).ToArray() }, content, 6, 12, 99271, accessories: true);
            if (index == 7) profile = Optimized(profile, content);
            foreach (var activity in content.Activities.Activities.Where(x => x.Kind is ActivityKind.Dungeon or ActivityKind.Elemental or ActivityKind.Tower or ActivityKind.Arena))
            foreach (var difficulty in activity.Kind == ActivityKind.Tower ? new[] { GameDifficulty.Normal, GameDifficulty.Hard } : new[] { GameDifficulty.Normal })
            foreach (int floor in Enumerable.Range(1, activity.Floors))
            {
                if (activity.UniqueMembers && members.Distinct().Count() != members.Length) continue;
                int wins = 0, turns = 0, waves = 0;
                object? firstFailure = null;
                for (ulong seed = 1; seed <= 5; seed++)
                {
                    var run = new ActiveEncounter { Id = "audit", ContentFingerprint = content.Fingerprint, ProfileFingerprint = "in-memory-only", ActivityId = activity.Id,
                        Difficulty = difficulty, Floor = floor, Seed = seed, StartedAt = date };
                    var party = activity.Kind == ActivityKind.Arena ? profile with { Team = profile.Team.Take(4).ToArray() } : profile;
                    BattleSession session = activity.Kind switch
                    { ActivityKind.Tower => TowerEncounters.Create(party, content, run), ActivityKind.Arena => ArenaEncounters.Create(party, content, run), _ => DungeonEncounters.Create(party, content, run, activity) };
                    var result = session.RunAuto(activity.Kind is ActivityKind.Elemental or ActivityKind.Tower ? AutoTargetPriority.Support : AutoTargetPriority.Boss); wins += result.Victory ? 1 : 0; turns += result.Turns; waves += result.WavesCleared;
                    if (!result.Victory && firstFailure is null) firstFailure = new { seed, enemies = session.Units.Where(x => x.Side == 1).Select(x => new { x.Name, x.Health }).ToArray(), lastEvents = result.Events.TakeLast(8).ToArray() };
                }
                results.Add(new ModeResult(index + 1, activity.Id, difficulty.ToString(), floor, 5, wins, turns / 5.0, waves / 5.0, firstFailure));
            }
        }
        var combinations = results.GroupBy(x => new { x.activity, x.difficulty, x.floor }).ToArray();
        var uncleared = combinations.Where(x => x.All(row => row.wins == 0)).Select(x => x.Key).ToArray();
        var coverage = new { combinations = combinations.Length, battles = results.Sum(x => x.trials), uncleared };
        string json = JsonSerializer.Serialize(new { contentFingerprint = content.Fingerprint, coverage,
            assumptions = "Max-level, awakened, fully skilled parties (eight in the full run; --mode-party-audit selects one). Parties 1-7 use ordinary generated Rare 6-star +12 gear. Party 8 selects each item from 96 legal Legendary rolls with four Onslaught and two Reprisal core pieces, without gems/grinds/account upgrades. Five auto seeds, boss focus (essences and tower clear supports), September 2026 rotation. Party 5 intentionally uses two owned Lapis-mapped members where allowed. Losses identify balance/composition questions; this tests every floor in one monthly rotation, not every rotation or manual strategy.", results }, new JsonSerializerOptions { WriteIndented = true });
        if (output is not null) File.WriteAllText(Path.GetFullPath(output), json + Environment.NewLine);
        if (output is null) Console.WriteLine(json);
        else Console.WriteLine(JsonSerializer.Serialize(coverage));
        return uncleared.Length == 0 ? 0 : 1;
    }

    private sealed record ModeResult(int party, string activity, string difficulty, int floor, int trials, int wins,
        double averageTurns, double averageWavesCleared, object? firstFailure);

    private static PlayerProfile Optimized(PlayerProfile profile, GameContent content)
    {
        var replacements = new Dictionary<string, ItemInstance>();
        int sequence = 0;
        foreach (var summon in profile.Summons)
        {
            bool attacker = summon.MemberId.StartsWith("gnome-female-mage", StringComparison.Ordinal);
            int setPieces = 0;
            foreach (string id in profile.EquipmentBySummon[summon.Id].OrderBy(x => x.Key).Select(x => x.Value).Distinct())
            {
                var old = profile.Inventory.Single(x => x.Id == id);
                var definition = content.Items[old.DefinitionId];
                string set = setPieces < 4 ? "onslaught" : "reprisal";
                if (RuneEquipment.IsCore(old.Slot)) setPieces++;
                var candidates = new List<ItemInstance>();
                for (int trial = 0; trial < 96; trial++)
                {
                    var item = ItemRoller.Roll(definition, 6, ItemQuality.Legendary, 1901UL + (ulong)++sequence * 7919UL, content.GearRules);
                    item = GearSystems.AddRollProperties(item, content, set);
                    for (int level = 0; level < 12; level++) item = ItemUpgrader.UpgradeOne(item, content.GearRules);
                    candidates.Add(item);
                }
                double Score(ItemInstance item) => item.Substats.Append(item.MainStat).Sum(s => s.Value * (s.Kind switch
                {
                    StatKind.AttackPowerPercent => attacker ? 1.3 : .1, StatKind.CritRate => attacker ? 1.5 : .1,
                    StatKind.CritDamage => attacker ? 1.0 : .1, StatKind.AttackPower => attacker ? .12 : .01,
                    StatKind.HitPointsPercent => attacker ? .6 : 1.4, StatKind.HitPoints => attacker ? .003 : .007,
                    StatKind.DefensePercent => attacker ? .5 : 1.2, StatKind.Defense => attacker ? .04 : .1,
                    StatKind.Speed => .3, StatKind.Hit => .3, _ => .1
                }));
                replacements[id] = candidates.OrderByDescending(Score).First() with { Id = id, Locked = true };
            }
        }
        var result = profile with { Inventory = profile.Inventory.Select(x => replacements[x.Id]).ToArray() };
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits); return result;
    }
}
