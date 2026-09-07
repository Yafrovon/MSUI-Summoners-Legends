from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
def edit(path, old, new):
    p=ROOT/path;s=p.read_text(encoding='utf-8-sig')
    if old not in s:
        if new in s:return
        raise ValueError(path+': '+old[:75])
    p.write_text(s.replace(old,new),encoding='utf-8')
edit('src/Game.Core/ContentModels.cs','    public bool IsBoss { get; init; }','''    public bool IsBoss { get; init; }
    [JsonIgnore]
    public BossContract? Boss { get; init; }
    [JsonIgnore]
    public DungeonRole DungeonRole { get; init; }''')
edit('src/Game.Core/ContentModels.cs','    public ActivityRules Activities { get; internal set; }', '''    public DungeonEncounterFile DungeonEncounters { get; internal set; } = new() { Revision = "unloaded", AdaptationNote = "unloaded" };
    public ActivityRules Activities { get; internal set; }''')
edit('src/Game.Core/GameContentLoader.cs','        content.Activities.Validate(content);','''        content.Activities.Validate(content);
        content.DungeonEncounters = Read<DungeonEncounterFile>(root, "rules", "dungeon-encounters.json");
        content.DungeonEncounters.Validate(content);
        foreach (ActivityDefinition activity in content.Activities.Activities.Where(x => x.BenchmarkActivityId is not null))
            if (Enumerable.Range(1, activity.Floors).Any(f => !content.DungeonEncounters.Floors.Any(x => x.ActivityId == activity.Id && x.Floor == f)))
                throw new InvalidDataException("Missing authored dungeon floor.");''')
edit('src/Game.Core/Activities.cs','        var players = ProfileActions.Team(profile, content).ToList();','''        if (activity.BenchmarkActivityId is not null) return DungeonEncounters.Create(profile, content, run, activity);
        var players = ProfileActions.Team(profile, content).ToList();''')
edit('src/Game.Core/Activities.cs','return new BattleSession(players, waves, content.Effects, content.CombatRules, run.Seed, maximumPlayers:', 'return new BattleSession(players, waves, content.Effects, activity.Kind == ActivityKind.Raid ? content.CombatRules with { AttackBarPerSpeedTick = content.CombatRules.RaidAttackBarPerSpeedTick } : content.CombatRules, run.Seed, maximumPlayers:')
edit('src/Game.Core/CombatMath.cs','    public double AttackBarPerSpeedTick { get; init; } = 0.07;','''    public double AttackBarPerSpeedTick { get; init; } = 0.07;
    public double RaidAttackBarPerSpeedTick { get; init; } = 0.045;''')
edit('src/Game.Core/CombatMath.cs','!double.IsFinite(AttackBarPerSpeedTick) || AttackBarPerSpeedTick <= 0 || MaximumTurns < 1)', '!double.IsFinite(RaidAttackBarPerSpeedTick) || RaidAttackBarPerSpeedTick <= 0 ||\n            !double.IsFinite(AttackBarPerSpeedTick) || AttackBarPerSpeedTick <= 0 || MaximumTurns < 1)')
edit('src/Game.Core/Encounters.cs','choices.Count == 0 || controlled.Contains(choices[0].ActorId)', 'choices.Count == 0 || controlled.Contains(choices[0].ActorId) && session.IsPlayerControlled(choices[0].ActorId)')
edit('src/Game.Core/BattleSession.cs','double AttackBar, IReadOnlyDictionary<string, int> Cooldowns, IReadOnlyList<BattleStatus> Statuses);', 'double AttackBar, IReadOnlyDictionary<string, int> Cooldowns, IReadOnlyList<BattleStatus> Statuses, bool Captured = false, int BarrierHits = 0);')
edit('src/Game.Core/BattleSession.cs','s.SourceId)).ToArray())).ToArray();','s.SourceId)).ToArray(), x.CapturedBy is not null, x.Barrier)).ToArray();')
edit('src/Game.Core/BattleSession.cs','x.Target.Scope == SkillTargetScope.SingleEnemy)', 'x.Target.Scope is SkillTargetScope.SingleEnemy or SkillTargetScope.AllEnemies or SkillTargetScope.RandomEnemy)')
edit('src/Game.Core/BattleSession.cs','        _rules = rules; _effects = effects;', '        foreach (CombatUnitTemplate unit in players.Concat(waves.SelectMany(x => x))) unit.Boss?.Validate();\n        _rules = rules; _effects = effects;')
edit('src/Game.Core/BattleSession.cs','private IEnumerable<Unit> Allies(Unit unit) => (unit.Side == 0 ? _players : _enemies).Where(x => x.Template.PartyIndex == unit.Template.PartyIndex);', 'private IEnumerable<Unit> Allies(Unit unit) => All.Where(x => x.Allegiance == unit.Allegiance && x.Template.PartyIndex == unit.Template.PartyIndex);')
edit('src/Game.Core/BattleSession.cs','private IEnumerable<Unit> Enemies(Unit unit) => unit.Side == 0 ? _enemies : _players;', 'private IEnumerable<Unit> Enemies(Unit unit) => All.Where(x => x.Allegiance != unit.Allegiance);')
edit('src/Game.Core/BattleSession.cs','        foreach (Unit unit in All) unit.Bar = 0;', '        foreach (Unit unit in All) unit.Bar = 0;\n        BeginBossWave();')
edit('src/Game.Core/BattleSession.cs','if (!_players.Any(x => x.Alive))', 'if (!_players.Any(x => x.Alive && x.CapturedBy is null))')
edit('src/Game.Core/BattleSession.cs','            _turnStatuses = actor.Statuses.ToList();', '            BeginBossTurn(actor);\n            _turnStatuses = actor.Statuses.ToList();')
edit('src/Game.Core/BattleSession.cs','            _actor = actor;\n            return;', '            if (TowerTurn(actor)) { FinishTurn(actor); continue; }\n            _actor = actor;\n            return;')
edit('src/Game.Core/BattleSession.cs','''        Unit[] candidates = ValidTargets(actor, skill).ToArray();''','''        if (ExecuteBossSpecial(actor, skill)) return;
        int actionDamage = 0;
        Unit[] candidates = ValidTargets(actor, skill).ToArray();''')
edit('src/Game.Core/BattleSession.cs','''            foreach (Unit target in targets)
            {
                if (!target.Alive''','''            foreach (Unit target in targets)
            {
                if (!actor.Alive) return;
                if (!target.Alive''')
edit('src/Game.Core/BattleSession.cs','                int healthBefore = target.Health;', '                int healthBefore = target.Health;\n                bool barrierBlocked = BarrierBlocks(target);')
edit('src/Game.Core/BattleSession.cs','                    raw *= damageScale;', '                    raw = Math.Max(0, BossRawDamage(actor, target, skill, raw)) * damageScale;')
edit('src/Game.Core/BattleSession.cs','                bool canLand = roll?.Glancing != true;', '                actionDamage += Math.Max(0, healthBefore - target.Health);\n                bool canLand = roll?.Glancing != true && !barrierBlocked;')
edit('src/Game.Core/BattleSession.cs','if (roll is not null) GearAfterHit(actor, target, Math.Max(0, healthBefore - target.Health), firstHits.Add(target), destroyed);', 'if (roll is not null) { if (!barrierBlocked) GearAfterHit(actor, target, Math.Max(0, healthBefore - target.Health), firstHits.Add(target), destroyed); BossAfterHit(actor, target); }')
edit('src/Game.Core/BattleSession.cs','''        if (!reaction && skill.Damage is not null && actor.Alive)''','''        BossAfterAction(actor, skill, actionDamage);
        if (!reaction && skill.Damage is not null && actor.Alive)''')
edit('src/Game.Core/BattleSession.cs','        bool hostile = actor.Side != target.Side;', '''        bool hostile = actor.Allegiance != target.Allegiance;
        if (Lich is not null && effect.Behavior is EffectBehavior.AttackBarIncrease or EffectBehavior.AttackBarDecrease) return;
        if (target.Template.Boss?.Kind == BossKind.Lich && (effect.Polarity == EffectPolarity.Beneficial || effect.Behavior == EffectBehavior.Silence || hostile && BarrierBlocks(target))) return;''')
edit('src/Game.Core/BattleSession.cs','        if (!target.Alive) return;\n        if (target.Has(EffectBehavior.Invincibility))', '        if (!target.Alive) return;\n        damage = BossDamage(actor, target, damage, roll);\n        if (target.Has(EffectBehavior.Invincibility))')
edit('src/Game.Core/BattleSession.cs','        GearOnDamage(target, oldHealth - target.Health);','        if (Lich is null) GearOnDamage(target, oldHealth - target.Health);\n        BossOnDamage(actor, target, oldHealth - target.Health);')
edit('src/Game.Core/BattleSession.cs','''        if (!target.Alive) { Trigger(target, PassiveTrigger.Death, actor);''','''        if (!target.Alive) BossOnDeath(target, actor);
        if (!target.Alive) { Trigger(target, PassiveTrigger.Death, actor);''')
edit('src/Game.Core/BattleSession.cs','        CombatStats stats = unit.Template.Stats with { MaxHealth = unit.MaxHealth };','''        CombatStats stats = unit.Template.Stats with { MaxHealth = unit.MaxHealth };
        if (Lich?.Template.Boss is { } time) stats = stats with { Speed = Math.Min(stats.Speed, time.SpeedCap) };
        int attackBonus = unit.PermanentAttackPercent;
        if (unit.Template.Boss is { Kind: BossKind.Dragon } dragon && unit.Health * 100L < unit.MaxHealth * (long)dragon.RageHealthPercent) attackBonus += dragon.RageAttackPercent;
        stats = stats with { Attack = checked((int)Math.Ceiling(stats.Attack * (1 + attackBonus / 100.0))) };''')
edit('src/Game.Core/BattleSession.cs','        double score = skill.Damage?.MultiplierPercent ?? 0;', '        double score = skill.Damage?.MultiplierPercent ?? 0;\n        if (skill.Id == "boss-imprison-soul" && !_players.Any(x => x.CapturedBy == actor.Id)) score += 2000;')
edit('src/Game.Core/BattleSession.cs','        public int Health { get; set; } = template.Stats.MaxHealth;', '''        public int Health { get; set; } = template.Stats.MaxHealth;
        public string? CapturedBy { get; set; }
        public int Allegiance => CapturedBy is null ? Side : 1;
        public int Barrier { get; set; }
        public int ReceivedHits { get; set; }
        public int BossTurns { get; set; }
        public int ReviveReadyAt { get; set; }
        public int PermanentAttackPercent { get; set; }
        public long DamageToBoss { get; set; }''')
edit('src/Game.Core/BattleSession.Gear.cs','if (actor.Side == target.Side) return;', 'if (actor.Allegiance == target.Allegiance) return;')
edit('src/Game.Core/DungeonEncounters.cs','return new SkillKit { Id = "boss-" + kind.ToString().ToLowerInvariant(), Skills = skills };', 'return new SkillKit { Id = "boss-" + kind.ToString().ToLowerInvariant(), DisplayName = kind.ToString(), Source = content.Families.Values.First().Source, Skills = skills };')
