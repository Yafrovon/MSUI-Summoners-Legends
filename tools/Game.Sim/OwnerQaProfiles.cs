using ScrollsAndSlots.Game.Core;

internal static class OwnerQaProfiles
{
    private static Dictionary<string, PlayerProfile> Create(GameContent content, DateTimeOffset now)
    {
        var starter = ProfileActions.NewGame(content, "OWNER-QA-STARTER-" + Guid.NewGuid().ToString("N"), 1741);
        var summons = content.Families.Values.SelectMany(x => x.Members).OrderBy(x => x.Id).Select((member, i) =>
            OwnedSummonRules.Create(content, member.Id, $"owner-qa-{i:000}") with
            {
                CurrentGrade = 6, Level = 60, Awakened = content.Training.Awakenings.ContainsKey(member.Id),
                SkillLevels = content.Kit(member.SkillKitId).Skills.ToDictionary(x => x.Id, x => 1 + content.Training.Skills.GetValueOrDefault(x.Id, []).Count)
            }).ToArray();
        string[] members = ["night-elf-male-druid-earth", "dwarf-male-priest-light", "gnome-male-mage-water", "tauren-male-shaman-water", "troll-male-hunter-earth"];
        var materials = content.SummoningRules.Pools.Select(x => x.MaterialId).Concat(content.AccountRules.Offers.Select(x => x.Material))
            .Concat(content.AccountRules.Upgrades.Select(x => x.Currency))
            .Concat([content.SelectionSummoning.ChoiceMaterial, content.SelectionSummoning.ExclusiveMaterial, "essence-common", "training-tome", "arcane-dust", "grindstone", "enchanting-gem"])
            .Concat(Enum.GetValues<Element>().Select(x => "essence-" + x.ToString().ToLowerInvariant()))
            .Concat(summons.Select(x => "pieces-" + x.MemberId)).Distinct().ToDictionary(x => x, _ => 10000L);
        var floors = new Dictionary<string, int>();
        foreach (var activity in content.Activities.Activities.Where(x => x.Kind is not ActivityKind.Arena and not ActivityKind.WorldBoss))
            foreach (var difficulty in activity.Kind == ActivityKind.Tower ? new[] { GameDifficulty.Normal, GameDifficulty.Hard } : new[] { GameDifficulty.Normal })
                floors[ActivityService.ProgressKey(activity, difficulty, now)] = activity.Floors;
        var endgame = new PlayerProfile
        {
            ProfileId = "OWNER-QA-ENDGAME-" + Guid.NewGuid().ToString("N"), NextSeed = 91741, Gold = 100000000, Materials = materials, Summons = summons,
            Team = members.Select(id => summons.Single(x => x.MemberId == id).Id).ToArray(),
            ClearedStages = content.Zones.Values.Where(x => x.Enabled).SelectMany(zone => Enum.GetValues<GameDifficulty>().SelectMany(difficulty => zone.Stages.Select(stage => new ClearedStage(zone.Id, difficulty, stage.Number)))).ToArray(),
            ActivityProgress = new ActivityProgress { HighestFloors = floors, ArenaWeek = ActivityService.Week(now) },
            PityCounters = content.SummoningRules.Pools.Where(x => x.PityGroup is not null && x.HardPity > 0).GroupBy(x => x.PityGroup!).ToDictionary(x => x.Key, x => x.First().HardPity - 1)
        };
        endgame = AuthoredPartyGear.Equip(endgame, content, 6, 12, 77201, accessories: true);
        endgame = endgame with { Inventory = endgame.Inventory.Select(x => x with { Locked = false }).ToArray() };
        endgame = TeamPresets.Save(endgame, content, "Classic sustain");
        foreach (var profile in new[] { starter, endgame }) PlayerProfileRules.Validate(profile, content, content.AlphaRules.Limits);
        return new() { ["starter.qa.json"] = starter, ["endgame.qa.json"] = endgame };
    }

    public static int Run(string root, string? destination)
    {
        GameContent content = GameContentLoader.Load(root);
        var profiles = Create(content, DateTimeOffset.UtcNow);
        var serialized = profiles.ToDictionary(x => x.Key, x => ProfileSaveService.Serialize(x.Value, content));
        foreach (var text in serialized.Values) _ = ProfileSaveService.Deserialize(text, content);
        if (destination is null)
        {
            Console.WriteLine($"Validated {profiles.Count} owner QA fixtures and save round-trips in memory. No profile files written.");
            return 0;
        }
        // OWNER-OPERATED ONLY. Never invoked by build-alpha or an agent to create runtime saves.
        string directory = Path.GetFullPath(destination);
        if (Directory.Exists(directory) && Directory.EnumerateFileSystemEntries(directory).Any())
            throw new InvalidOperationException("Choose a new or empty QA directory. Existing saves are never replaced.");
        Directory.CreateDirectory(directory);
        foreach (var (name, text) in serialized)
        {
            string path = Path.Combine(directory, name);
            using var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            using var writer = new StreamWriter(file); writer.Write(text);
            Console.WriteLine(path);
        }
        Console.WriteLine("QA fixtures only: boosted progression and stock do not represent the production economy. Launch explicitly with -ProfilePath; do not replace main.json.");
        return 0;
    }
}
