namespace ScrollsAndSlots.Game.Core;

public sealed record StageRewardTransaction(PlayerProfile Profile, BattleResult Battle,
    ItemInstance? Item, long Gold, long ExperiencePerParticipant);

/// <summary>Pure profile transactions. Persist the candidate before publishing it to the UI.</summary>
public static class ProfileActions
{
    public static PlayerProfile NewGame(GameContent content, string profileId, ulong seed)
    {
        var summons = content.AlphaRules.StarterMembers.Select((member, i) =>
            OwnedSummonRules.Create(content, member, $"{profileId}-starter-{i + 1:00}")).ToArray();
        return Checked(StarterEquipment.GrantAll(new PlayerProfile
        {
            ProfileId = profileId, NextSeed = seed, Gold = content.AlphaRules.StartingGold,
            Materials = content.SummoningRules.StarterMaterials.ToDictionary(x => x.Key, x => x.Value),
            Summons = summons, Team = summons.Select(x => x.Id).ToArray(),
        }, content), content);
    }

    public static CombatUnitTemplate Unit(PlayerProfile profile, GameContent content, string summonId, bool includeGear = true)
    {
        OwnedSummon owned = Get(profile, summonId);
        (FamilyDefinition family, FamilyMember member) = OwnedSummonRules.Definition(content, owned.MemberId);
        AlphaRuleSet rules = content.AlphaRules;
        int naturalGrade = member.NaturalGrade ?? family.NaturalGrade;
        double levelFactor = rules.LevelOneStatFraction + (1 - rules.LevelOneStatFraction) *
            (owned.Level - 1.0) / (OwnedSummonRules.LevelCap(owned.CurrentGrade) - 1);
        double scale = rules.GradeStatFactors[owned.CurrentGrade - 1] /
            rules.GradeStatFactors[naturalGrade - 1] * levelFactor;
        CombatStats basis = owned.Awakened ? member.AwakenedMaxLevelStats ?? member.MaxLevelStats ?? member.Stats : member.MaxLevelStats ?? member.Stats;
        if (member.MaxLevelStats is not null) scale = rules.GradeStatFactors[owned.CurrentGrade - 1] / rules.GradeStatFactors[5] * levelFactor;
        int Scaled(int value) => Math.Max(1, checked((int)Math.Round(value * scale)));
        var unit = new CombatUnitTemplate
        {
            Id = owned.Id, Level = owned.Level, DisplayName = owned.Awakened ? member.AwakenedName : member.DisplayName,
            Element = member.Element, Visual = member.Visual is null ? null : member.Visual with { Appearance = owned.Appearance ?? content.PlayerAppearance.For(member.Visual)?.Default ?? member.Visual.Appearance }, SkillKit = SummonTraining.Kit(content, owned),
            Stats = basis with { MaxHealth = Scaled(basis.MaxHealth),
                Attack = Scaled(basis.Attack), Defense = Scaled(basis.Defense) },
        };
        if (member.AwakenedMaxLevelStats is null) unit = unit with { Stats = SummonTraining.AwakenedStats(content, owned, unit.Stats) };
        if (!includeGear) return unit;
        var inventory = new Inventory();
        var equippedIds = profile.EquipmentBySummon.GetValueOrDefault(owned.Id)?.Values.ToHashSet(StringComparer.Ordinal) ?? [];
        foreach (ItemInstance item in profile.Inventory.Where(x => equippedIds.Contains(x.Id))) inventory.Add(item);
        var loadout = new EquipmentLoadout();
        if (profile.EquipmentBySummon.TryGetValue(owned.Id, out Dictionary<GearSlot, string>? gear))
            foreach (string itemId in gear.Values.Distinct(StringComparer.Ordinal)) loadout.Equip(inventory, itemId);
        CombatUnitTemplate geared = LoadoutStats.Equip(unit, inventory, loadout);
        return geared with { GearVisualIds = profile.EquipmentBySummon.TryGetValue(owned.Id, out var equippedVisuals)
                ? equippedVisuals.Values.Distinct().Select(id => profile.Inventory.Single(x => x.Id == id).DefinitionId).Order(StringComparer.Ordinal).ToArray() : [],
            Stats = AccountServices.Apply(profile, content, GearSystems.ApplySets(geared.Stats, unit.Stats, GearSystems.ActiveSets(profile, content, summonId).Where(x => !x.Set.Team)), unit.Stats),
            GearEffects = GearSystems.ActiveSets(profile, content, summonId).Where(x => x.Set.Behavior != GearSetBehavior.None).ToDictionary(x => x.Set.Behavior, x => x.Set.Value * x.Count) };
    }

    public static IReadOnlyList<CombatUnitTemplate> Team(PlayerProfile profile, GameContent content)
    {
        CombatUnitTemplate[] units = profile.Team.Select(id => Unit(profile, content, id)).ToArray();
        var teamSets = profile.Team.SelectMany(id => GearSystems.ActiveSets(profile, content, id)).Where(x => x.Set.Team).ToArray();
        units = units.Select(unit => unit with { Stats = GearSystems.ApplySets(unit.Stats, Unit(profile, content, unit.Id, false).Stats, teamSets) }).ToArray();
        LeaderSkillDefinition? leader = units.FirstOrDefault()?.SkillKit?.LeaderSkill;
        if (leader is null) return units;
        return units.Select(unit =>
        {
            if (leader.Condition == LeaderSkillCondition.SameElement && unit.Element != units[0].Element) return unit;
            CombatStats basis = Unit(profile, content, unit.Id, false).Stats;
            CombatStats stats = unit.Stats;
            int Add(int value) => checked((int)Math.Ceiling(value * leader.Percent / 100.0));
            return unit with { Stats = leader.Stat switch
            {
                LeaderSkillStat.MaxHealth => stats with { MaxHealth = checked(stats.MaxHealth + Add(basis.MaxHealth)) },
                LeaderSkillStat.Attack => stats with { Attack = checked(stats.Attack + Add(basis.Attack)) },
                LeaderSkillStat.Defense => stats with { Defense = checked(stats.Defense + Add(basis.Defense)) },
                LeaderSkillStat.Speed => stats with { Speed = checked(stats.Speed + Add(basis.Speed)) },
                LeaderSkillStat.CritRate => stats with { CritRate = Math.Clamp(stats.CritRate + leader.Percent, 0, 100) },
                LeaderSkillStat.Hit => stats with { Hit = Math.Clamp(stats.Hit + leader.Percent, 0, 100) },
                LeaderSkillStat.Resistance => stats with { Resistance = Math.Clamp(stats.Resistance + leader.Percent, 0, 100) },
                _ => throw new InvalidDataException("Unknown leader stat."),
            } };
        }).ToArray();
    }

    public static StageRewardTransaction FightStage(PlayerProfile profile, GameContent content,
        string zoneId, GameDifficulty difficulty, int stageNumber)
    {
        PlayerProfile started = EncounterActions.Begin(profile, content, null, zoneId, difficulty, stageNumber, DateTimeOffset.UtcNow);
        PlayerProfile result = EncounterActions.ResolveAuto(started, content);
        EncounterOutcome outcome = result.LastEncounter!;
        return new StageRewardTransaction(result, outcome.Battle, outcome.Item, outcome.Gold, outcome.ExperiencePerParticipant);
    }

    public static OwnedSummon AddExperience(OwnedSummon summon, long amount, AlphaRuleSet rules)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        int cap = OwnedSummonRules.LevelCap(summon.CurrentGrade);
        if (summon.Level == cap) return summon with { Experience = 0 };
        long experience = checked(summon.Experience + amount);
        int level = summon.Level;
        while (level < cap && experience >= rules.ExperienceToNextLevel(level))
            experience -= rules.ExperienceToNextLevel(level++);
        return summon with { Level = level, Experience = level == cap ? 0 : experience };
    }

    public static PlayerProfile SetTeam(PlayerProfile profile, GameContent content, IReadOnlyList<string> members) =>
        Checked(profile with { Team = members.ToArray() }, content);

    public static PlayerProfile MoveSummon(PlayerProfile profile, GameContent content, string id, SummonLocation location)
    {
        OwnedSummon summon = Get(profile, id);
        if (location == SummonLocation.Shrine && summon.Location != SummonLocation.Shrine)
            throw new InvalidOperationException("Claimed summons cannot return to the shrine queue.");
        if (profile.Team.Contains(id) && location != SummonLocation.Active)
            throw new InvalidOperationException("Remove the summon from its team first.");
        var moved = profile with { Summons = profile.Summons.Select(x => x.Id == id ? x with { Location = location } : x).ToArray() };
        if (summon.Location == SummonLocation.Shrine && location != SummonLocation.Shrine) moved = StarterEquipment.Grant(moved, content, id);
        return Checked(moved, content);
    }

    public static PlayerProfile Protect(PlayerProfile profile, GameContent content, string id, bool locked, bool favorite)
    {
        Get(profile, id);
        return Checked(profile with { Summons = profile.Summons.Select(x => x.Id == id ? x with { Locked = locked, Favorite = favorite } : x).ToArray() }, content);
    }

    public static PlayerProfile Evolve(PlayerProfile profile, GameContent content, string id, IReadOnlyList<string> fodderIds)
    {
        Checked(profile, content);
        OwnedSummon summon = Get(profile, id);
        if (summon.Location == SummonLocation.Shrine || summon.CurrentGrade == 6 ||
            fodderIds.Count != summon.CurrentGrade || fodderIds.Distinct(StringComparer.Ordinal).Count() != fodderIds.Count || fodderIds.Contains(id))
            throw new InvalidOperationException("Evolution needs distinct same-grade fodder, equal to the current star count.");
        foreach (string fodderId in fodderIds)
        {
            OwnedSummon fodder = Get(profile, fodderId);
            if (fodder.CurrentGrade != summon.CurrentGrade || fodder.Locked || fodder.Favorite ||
                fodder.Location == SummonLocation.Shrine || profile.Team.Contains(fodder.Id))
                throw new InvalidOperationException("Fodder must be claimed, unprotected, outside the team, and the same grade.");
        }
        long cost = content.AlphaRules.EvolutionGoldByGrade[summon.CurrentGrade - 1];
        RequireGold(profile, cost);
        var removed = fodderIds.ToHashSet(StringComparer.Ordinal);
        string familyId = OwnedSummonRules.Definition(content, summon.MemberId).Family.Id;
        int skillUps = profile.Summons.Count(x => removed.Contains(x.Id) && OwnedSummonRules.Definition(content, x.MemberId).Family.Id == familyId);
        OwnedSummon evolved = SummonTraining.SkillUp(content, summon with { CurrentGrade = summon.CurrentGrade + 1 }, skillUps, new DeterministicRng(profile.NextSeed));
        return Checked(profile with
        {
            Gold = profile.Gold - cost, NextSeed = checked(profile.NextSeed + 1),
            Summons = profile.Summons.Where(x => !removed.Contains(x.Id)).Select(x => x.Id == id ? evolved : x).ToArray(),
            EquipmentBySummon = profile.EquipmentBySummon.Where(x => !removed.Contains(x.Key))
                .ToDictionary(x => x.Key, x => new Dictionary<GearSlot, string>(x.Value)),
        }, content);
    }

    public static long UpgradeCost(ItemInstance item, int target, GameContent content)
    {
        if (target <= item.UpgradeLevel || target > content.GearRules.MaximumUpgradeLevel)
            throw new InvalidOperationException("Choose a higher valid upgrade level.");
        return checked(Enumerable.Range(item.UpgradeLevel + 1, target - item.UpgradeLevel)
            .Sum(level => checked(content.AlphaRules.UpgradeGoldPerStar * item.Stars * level)));
    }

    public static PlayerProfile Upgrade(PlayerProfile profile, GameContent content, string itemId, int target)
    {
        ItemInstance item = profile.Inventory.Single(x => x.Id == itemId);
        long cost = UpgradeCost(item, target, content);
        RequireGold(profile, cost);
        ItemInstance upgraded = ItemUpgrader.UpgradeTo(item, target, content.GearRules);
        return Checked(profile with { Gold = profile.Gold - cost,
            Inventory = profile.Inventory.Select(x => x.Id == itemId ? upgraded : x).ToArray() }, content);
    }

    public static PlayerProfile Sell(PlayerProfile profile, GameContent content, string itemId) => GearSystems.SellMany(profile, content, [itemId]);

    private static OwnedSummon Get(PlayerProfile profile, string id) => profile.Summons.FirstOrDefault(x => x.Id == id)
        ?? throw new InvalidOperationException($"No owned summon '{id}'.");
    private static void RequireGold(PlayerProfile profile, long cost)
    {
        if (cost < 0 || profile.Gold < cost) throw new InvalidOperationException("Not enough gold.");
    }
    private static PlayerProfile Checked(PlayerProfile profile, GameContent content)
    {
        PlayerProfileRules.Validate(profile, content, content.AlphaRules.Limits);
        return profile;
    }
}
