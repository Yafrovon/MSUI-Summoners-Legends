namespace ScrollsAndSlots.Game.Core;

public sealed record RaidFloor(int Floor, CombatStats Stats, int BreathChancePercent)
{
    public int Level { get; init; } = 60;
}
public sealed record RaidRules
{
    public int SchemaVersion { get; init; }
    public required string Revision { get; init; }
    public required string SourceUrl { get; init; }
    public required string AdaptationNote { get; init; }
    public IReadOnlyList<RaidFloor> Floors { get; init; } = [];
    public required SkillKit Kit { get; init; }
    public required SkillDefinition Roar { get; init; }
    public required SkillDefinition Transition { get; init; }
    public int FrontlineSlots { get; init; } = 2;
    public int EnrageTurns { get; init; } = 16;
    public int TransitionHealthPercent { get; init; } = 50;
    public int AdditionalHits { get; init; } = 2;
    public int RoarAttackGrowthPercent { get; init; } = 10;
    public double HealPerBuffPercent { get; init; } = 0.1;
    public int TransitionStatGrowthPercent { get; init; } = 20;
    public double CrushCoefficient { get; init; } = 5.18096805633874;
    public double CrushExponentialBase { get; init; } = 0.85;
    public double CrushDefenseFactor { get; init; } = 0.01;
    public double CrushOffset { get; init; } = 1.2;
    public int HelperGearStars { get; init; } = 4;
    public int HelperGearUpgrade { get; init; } = 6;
    public void Validate(GameContent content)
    {
        if (SchemaVersion != 1 || string.IsNullOrWhiteSpace(Revision) || string.IsNullOrWhiteSpace(AdaptationNote) ||
            !Uri.TryCreate(SourceUrl, UriKind.Absolute, out _) || Floors is null || Floors.Count != 5 ||
            !Floors.Select(x => x.Floor).Order().SequenceEqual(Enumerable.Range(1, 5)) ||
            FrontlineSlots is < 1 or > 4 || EnrageTurns is < 1 or > 100 || TransitionHealthPercent is < 1 or > 99 ||
            AdditionalHits is < 0 or > 10 || RoarAttackGrowthPercent is < 0 or > 100 || TransitionStatGrowthPercent is < 0 or > 100 ||
            !double.IsFinite(HealPerBuffPercent) || HealPerBuffPercent is < 0 or > 10 || HelperGearStars is < 1 or > 6 || HelperGearUpgrade is < 0 or > 12 ||
            new[] { CrushCoefficient, CrushExponentialBase, CrushDefenseFactor, CrushOffset }.Any(x => !double.IsFinite(x) || x <= 0) || CrushExponentialBase >= 1)
            throw new InvalidDataException("Invalid raid tuning.");
        if (Kit is null || Roar is null || Transition is null || Kit.Skills.Count != 2 || Kit.Skills[0].Id != "raid-breath" || Kit.Skills[1].Id != "raid-crush" ||
            Kit.Skills[0].Slot != 1 || Kit.Skills[0].CooldownTurns != 0 || Roar.Id != "raid-roar" || Transition.Id != "raid-annihilation")
            throw new InvalidDataException("Missing authored raid skills.");
        foreach (SkillDefinition skill in Kit.Skills.Concat([Roar, Transition]))
            if (skill.SourceSpellId < 1 || skill.IsPassive || skill.HitCount is < 1 or > 10 || skill.Damage is null || skill.CooldownTurns < 0 ||
                skill.Target.Scope != SkillTargetScope.AllEnemies || skill.Effects.Any(x => !content.Effects.ContainsKey(x.EffectId) || x.ChancePercent is < 0 or > 100))
                throw new InvalidDataException("Invalid raid skill.");
        foreach (RaidFloor floor in Floors)
        {
            CombatStats s = floor.Stats;
            if (floor.BreathChancePercent is < 0 or > 100 || s.MaxHealth < 2 || s.Attack < 1 || s.Defense < 0 || s.Speed < 1 || s.Hit is < 0 or > 100 ||
                s.Resistance is < 0 or > 100 || s.CritRate is < 0 or > 100 || s.CritDamage < 100) throw new InvalidDataException("Invalid raid floor.");
        }
    }
}

public static class RaidEncounters
{
    public static double CrushMultiplier(RaidRules rules, int defense) => rules.CrushCoefficient * Math.Pow(rules.CrushExponentialBase, rules.CrushDefenseFactor * Math.Max(0, defense)) + rules.CrushOffset;

    public static BattleSession Create(PlayerProfile profile, GameContent content, ActiveEncounter run, ActivityDefinition activity)
    {
        RaidRules rules = content.Raids;
        RaidFloor floor = rules.Floors.Single(x => x.Floor == run.Floor);
        var players = (run.Coop is { } coop ? CooperativeRaids.Team(coop, content) : ProfileActions.Team(profile, content)).ToList();
        if (run.Coop is null)
            foreach (int seat in new[] { 1, 2 })
                players.AddRange(ProfileActions.Team(CooperativeRaids.Helper(content, activity, seat).Profile, content).Select(x => x with { PartyIndex = seat }));
        CombatUnitTemplate[] formed = players.GroupBy(x => x.PartyIndex).SelectMany(p => p.Select((x, i) => x with { RaidFrontline = i < rules.FrontlineSlots })).ToArray();
        var kit = rules.Kit with { Skills = rules.Kit.Skills.Select(s => s.Id == "raid-breath" ? s with
            { Effects = s.Effects.Select(e => e with { ChancePercent = floor.BreathChancePercent }).ToArray() } : s).ToArray() };
        var boss = new CombatUnitTemplate { Id = activity.Id + "-boss", DisplayName = activity.BossName ?? activity.DisplayName,
            Level = floor.Level, Element = Element.Fire, NeutralAffinity = true, Stats = floor.Stats, SkillKit = kit, IsBoss = true, Raid = rules,
            ImmuneEffects = activity.BossImmuneEffects, Visual = activity.BossVisual };
        return new BattleSession(formed, [[boss]], content.Effects, content.CombatRules with { AttackBarPerSpeedTick = content.CombatRules.RaidAttackBarPerSpeedTick },
            run.Coop?.SharedSeed ?? run.Seed, maximumPlayers: 15);
    }
}

/// <summary>Reproducible, finite NPC inventories use the same equipment rules as player inventories.</summary>
public static class AuthoredPartyGear
{
    public static PlayerProfile Equip(PlayerProfile profile, GameContent content, int stars, int upgrade, ulong seed, bool accessories = false)
    {
        var inventory = new List<ItemInstance>();
        var equipment = new Dictionary<string, Dictionary<GearSlot, string>>();
        int sequence = 0;
        foreach (OwnedSummon summon in profile.Summons)
        {
            var slots = new Dictionary<GearSlot, string>();
            foreach (GearSlot slot in Enum.GetValues<GearSlot>())
            {
                if (!accessories && slot is GearSlot.Neck or GearSlot.Ring1 or GearSlot.Ring2 or GearSlot.Trinket1 or GearSlot.Trinket2) continue;
                if (slots.ContainsKey(slot)) continue;
                foreach (ItemDefinition definition in content.Items.Values.Where(x => x.Slot == slot).OrderBy(x => x.Id, StringComparer.Ordinal))
                {
                    ItemInstance item = ItemRoller.Roll(definition, stars, ItemQuality.Rare, SeedMixer.Mix(seed, ++sequence), content.GearRules);
                    if (!GearSystems.CanWear(content, summon, item)) continue;
                    item = GearSystems.AddRollProperties(item, content, sequence % 3 == 0 ? "bulwark" : "vitality") with { Id = $"{profile.ProfileId}-gear-{sequence}", Locked = true };
                    for (int i = 0; i < upgrade; i++) item = ItemUpgrader.UpgradeOne(item, content.GearRules);
                    inventory.Add(item); slots[slot] = item.Id;
                    if (item.OccupiesBothHands) slots[GearSlot.OffHand] = item.Id;
                    break;
                }
            }
            equipment[summon.Id] = slots;
        }
        PlayerProfile result = profile with { Inventory = inventory, EquipmentBySummon = equipment };
        PlayerProfileRules.Validate(result, content, content.AlphaRules.Limits);
        return result;
    }
}
