namespace ScrollsAndSlots.Game.Core;

public enum DungeonRole { Foe, Boss, AttackCrystal, DefenseCrystal, PoisonCrystal, ImmunityCrystal, BombCrystal, ShockCrystal, HealBlockCrystal, HealingCrystal, InvincibleCrystal, WardCrystal, AssaultCrystal, LifeCrystal }
public enum BossKind { Giant, Dragon, Lich, Keeper }

/// <summary>Source mechanics and explicitly tunable adaptation coefficients, never player-dependent scaling.</summary>
public sealed record BossContract
{
    public BossKind Kind { get; init; }
    public int KeeperDepletedMultiplierPercent { get; init; } = 1050;
    public int KeeperLivingMultiplierPercent { get; init; } = 700;
    public int CrystalBombDamage { get; init; } = 99999;
    public int CrystalLifePercent { get; init; } = 20;
    public int CounterHits { get; init; } = 7;
    public int CounterMultiplierPercent { get; init; } = 800;
    public int DisasterMultiplierPercent { get; init; } = 2400;
    public int DisasterFlatDamage { get; init; } = 720;
    public int BarrierHits { get; init; } = 7;
    public int SpeedCap { get; init; } = 130;
    public int RageHealthPercent { get; init; } = 30;
    public int RageAttackPercent { get; init; } = 100;
    public int DamagePerDebuffPercent { get; init; } = 30;
    public int DrainPercent { get; init; } = 50;
    public int AttackGrowthPercent { get; init; } = 20;
    public int DestroyPercent { get; init; } = 30;
    public int RevivePercent { get; init; } = 50;
    public int ReviveCooldown { get; init; } = 9;
    public int ReleaseHealthPercent { get; init; } = 50;
    public void Validate()
    {
        if (KeeperLivingMultiplierPercent < 0 || KeeperDepletedMultiplierPercent < KeeperLivingMultiplierPercent || KeeperDepletedMultiplierPercent > 100000 || CrystalBombDamage < 0 || CrystalLifePercent is < 0 or > 100 || CounterMultiplierPercent is < 0 or > 100000 || DisasterMultiplierPercent is < 0 or > 100000 || DisasterFlatDamage < 0 || !Enum.IsDefined(Kind) || CounterHits is < 1 or > 50 || BarrierHits is < 1 or > 50 || SpeedCap is < 1 or > 1000 ||
            RageHealthPercent is < 1 or > 100 || RageAttackPercent is < 0 or > 1000 || DamagePerDebuffPercent is < 0 or > 1000 ||
            DrainPercent is < 0 or > 100 || AttackGrowthPercent is < 0 or > 100 || DestroyPercent is < 0 or > 100 ||
            RevivePercent is < 1 or > 100 || ReviveCooldown < 1 || ReleaseHealthPercent is < 1 or > 100)
            throw new InvalidDataException("Invalid boss contract.");
    }
}

public sealed record DungeonFighter
{
    public int Level { get; init; } = 1;
    public required string MemberId { get; init; }
    public required CombatStats Stats { get; init; }
    public DungeonRole Role { get; init; }
    public int SourceMonsterId { get; init; }
    public bool NeutralAffinity { get; init; }
}
public sealed record DungeonFloor
{
    public required string ActivityId { get; init; }
    public int Floor { get; init; }
    public required string SourceUrl { get; init; }
    public required BossContract Boss { get; init; }
    public IReadOnlyList<IReadOnlyList<DungeonFighter>> Waves { get; init; } = [];
}
public sealed record DungeonEncounterFile
{
    public int SchemaVersion { get; init; }
    public required string Revision { get; init; }
    public required string AdaptationNote { get; init; }
    public double MaximumFloorHealthAttackScale { get; init; } = 1;
    public IReadOnlyList<DungeonFloor> Floors { get; init; } = [];
    public IReadOnlyDictionary<BossKind, SkillKit> Kits { get; init; } = new Dictionary<BossKind, SkillKit>();
    public void Validate(GameContent content)
    {
        if (!double.IsFinite(MaximumFloorHealthAttackScale) || MaximumFloorHealthAttackScale is <= 0 or > 1 || SchemaVersion != 1 || string.IsNullOrWhiteSpace(Revision) || string.IsNullOrWhiteSpace(AdaptationNote) ||
            Floors.Select(x => (x.ActivityId, x.Floor)).Distinct().Count() != Floors.Count)
            throw new InvalidDataException("Invalid dungeon encounters.");
        foreach (BossKind kind in Enum.GetValues<BossKind>())
            if (!Kits.TryGetValue(kind, out SkillKit? kit) || !kit.Skills.Any(x => x.Slot == 1 && x.CooldownTurns == 0 && !x.IsPassive) ||
                kit.Skills.Any(x => x.HitCount < 1 || x.CooldownTurns < 0 || x.Effects.Any(e => !content.Effects.ContainsKey(e.EffectId) || e.ChancePercent is < 0 or > 100)))
                throw new InvalidDataException("Invalid editable boss kit.");
        foreach (DungeonFloor floor in Floors)
        {
            floor.Boss.Validate();
            if (floor.Floor is < 1 or > 100 || !Uri.TryCreate(floor.SourceUrl, UriKind.Absolute, out _) || floor.Waves.Count is < 1 or > 5 ||
                floor.Waves.Any(x => x.Count is < 1 or > 6) || floor.Waves[^1].Count(x => x.Role == DungeonRole.Boss) != 1)
                throw new InvalidDataException("Invalid dungeon floor or boss wave.");
            foreach (DungeonFighter fighter in floor.Waves.SelectMany(x => x))
            {
                OwnedSummonRules.Definition(content, fighter.MemberId);
                CombatStats s = fighter.Stats;
                if (fighter.Level is < 1 or > 999 || !Enum.IsDefined(fighter.Role) || fighter.SourceMonsterId < 1 || s.MaxHealth < 1 || s.Attack < 0 || s.Defense < 0 || s.Speed < 1 ||
                    s.Hit is < 0 or > 100 || s.Resistance is < 0 or > 100 || s.CritRate is < 0 or > 100 || s.CritDamage < 100)
                    throw new InvalidDataException("Invalid dungeon fighter.");
            }
        }
    }
}

public static class DungeonEncounters
{
    public static CombatStats EffectiveStats(GameContent content, ActivityDefinition activity, int floor, DungeonFighter fighter)
    {
        var basis = fighter.Role == DungeonRole.Boss ? content.DungeonBenchmarks.Values.SingleOrDefault(x => x.ActivityId == activity.Id && x.Floor == floor)?.MappedStats ?? fighter.Stats : fighter.Stats;
        double scale = activity.Kind == ActivityKind.Dungeon
            ? 1 + (content.DungeonEncounters.MaximumFloorHealthAttackScale - 1) * (floor - 1d) / Math.Max(1, activity.Floors - 1) : 1;
        return basis with { MaxHealth = Math.Max(1, (int)Math.Round(basis.MaxHealth * scale)), Attack = Math.Max(0, (int)Math.Round(basis.Attack * scale)) };
    }

    public static BattleSession Create(PlayerProfile profile, GameContent content, ActiveEncounter run, ActivityDefinition activity)
    {
        DungeonFloor floor = content.DungeonEncounters.Floors.Single(x => x.ActivityId == activity.Id && x.Floor == run.Floor);
        var waves = floor.Waves.Select((wave, w) => (IReadOnlyList<CombatUnitTemplate>)wave.Select((fighter, i) =>
        {
            FamilyMember member = OwnedSummonRules.Definition(content, fighter.MemberId).Member;
            bool boss = fighter.Role == DungeonRole.Boss;
            return new CombatUnitTemplate
            {
                Id = $"{activity.Id}-b{run.Floor}-w{w}-u{i}", DisplayName = boss ? activity.BossName ?? activity.DisplayName + " Warden" : fighter.Role == DungeonRole.Foe ? member.DisplayName : fighter.Role.ToString(),
                Level = fighter.Level,
                GearVisualIds = (fighter.Role == DungeonRole.Foe || boss && activity.BossVisual is null) &&
                    OwnedSummonRules.Definition(content, member.Id).Family.StartingWeaponId is { } basicWeapon ? [basicWeapon] : [],
                Element = member.Element, Stats = EffectiveStats(content,activity,run.Floor,fighter), Visual = boss ? activity.BossVisual ?? member.Visual : member.Visual, IsBoss = boss,
                Boss = boss ? floor.Boss : null, DungeonRole = fighter.Role, NeutralAffinity = fighter.NeutralAffinity,
                SkillKit = boss ? BossKit(floor.Boss.Kind, content) : fighter.Role == DungeonRole.Foe ? content.Kit(member.SkillKitId) : null,
                ImmuneEffects = boss ? activity.BossImmuneEffects : []
            };
        }).ToArray()).ToArray();
        return new BattleSession(ProfileActions.Team(profile, content), waves, content.Effects, content.CombatRules, run.Seed);
    }

    public static SkillKit BossKit(BossKind kind, GameContent content) => content.DungeonEncounters.Kits[kind];
}
