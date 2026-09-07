using ScrollsAndSlots.Game.Core;

if (args.Length == 4 && args[0] == "--mode-party-audit" && int.TryParse(args[3], out int auditParty) && auditParty is >= 1 and <= 8) return ModeAudit.Run(args[1], args[2], auditParty);
if (args.Length == 4 && args[0] == "--rune-guide-audit") return RuneGuideAudit.Run(args[1], args[2], args[3]);
if (args.Length == 3 && args[0] == "--rune-balance-probe") return RuneBalanceProbe.Run(args[1],args[2]);
if (args.Length > 0 && args[0] == "--rune-planned-audit") return RuneCombatAudit.Run(args.Length > 1 ? args[1] : "content", args.Length > 2 ? args[2] : "_work/rune-planned-audit", planned: true);
if (args.Length > 0 && args[0] == "--rune-starter-audit") return RuneCombatAudit.Run(args.Length > 1 ? args[1] : "content", args.Length > 2 ? args[2] : "_work/rune-starter-audit", starterOnly: true);
if (args.Length > 0 && args[0] == "--rune-combat-audit") return RuneCombatAudit.Run(args.Length > 1 ? args[1] : "content", args.Length > 2 ? args[2] : "_work/rune-audit");
if (args.Length == 3 && args[0] == "--presentation-timing-audit") return PresentationTiming.Inspect(args[1], args[2]);
if (args.Length > 0 && args[0] == "--validate-owner-qa") return OwnerQaProfiles.Run(args.Length > 1 ? args[1] : "content", null);
if (args.Length == 3 && args[0] == "--write-owner-qa") return OwnerQaProfiles.Run(args[1], args[2]);
if (args.Length > 0 && args[0] == "--content-audit") return ContentAudit.Run(args.Length > 1 ? args[1] : "content", args.Length > 2 ? args[2] : null);
if (args.Length > 0 && args[0] == "--export-schemas") return SchemaExport.Run(args.Length > 1 ? args[1] : "content/schemas");
if (args.Length > 0 && args[0] == "--inventory-audit") return InventoryAudit.Run(args.Length > 1 ? args[1] : "content", args.Length > 2 ? args[2] : null);
if (args.Length > 0 && args[0] == "--early-gear-audit") return EarlyGearPacingAudit.Run(args.Length > 1 ? args[1] : "content", args.Length > 2 ? args[2] : null);
if (args.Length > 0 && args[0] == "--pacing-audit") return PacingAudit.Run(args.Length > 1 ? args[1] : "content", args.Length > 2 ? args[2] : null);
if (args.Length > 0 && args[0] == "--mode-audit") return ModeAudit.Run(args.Length > 1 ? args[1] : "content", args.Length > 2 ? args[2] : null);
if (args.Length > 0 && args[0] == "--alpha-audit") return AlphaAudit.Run(args.Length > 1 ? args[1] : "content", args.Length > 2 ? args[2] : null);

string contentRoot = args.Length > 0
    ? Path.GetFullPath(args[0])
    : Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "content"));
int stageNumber = args.Length > 1 && int.TryParse(args[1], out int parsedStage) ? parsedStage : 1;
GameDifficulty difficulty = args.Length > 2 &&
    Enum.TryParse(args[2], ignoreCase: true, out GameDifficulty parsedDifficulty)
        ? parsedDifficulty
        : GameDifficulty.Normal;
ulong seed = args.Length > 3 && ulong.TryParse(args[3], out ulong parsedSeed) ? parsedSeed : 1UL;

try
{
    GameContent content = GameContentLoader.Load(contentRoot);
    ZoneDefinition zone = content.Zone("elwynn-northshire");
    StageDefinition stage = zone.Stages.Single(x => x.Number == stageNumber);
    DifficultyDefinition difficultyRules = content.Difficulty(difficulty);
    BattleResult battle = StageCombatSimulator.Simulate(content.StarterTeam, stage, difficultyRules, seed);
    Console.WriteLine(
        $"{zone.DisplayName} {difficulty} {stage.Number}: " +
        $"{(battle.Victory ? "VICTORY" : "DEFEAT")} in {battle.Turns} turns, " +
        $"waves {battle.WavesCleared}/{stage.WaveCount}, seed {seed}");

    if (battle.Victory)
    {
        ItemInstance drop = LootGenerator.RollStageDrop(content, zone, stage, difficulty, seed);
        ItemDefinition definition = content.Items[drop.DefinitionId];
        Console.WriteLine(
            $"Drop: {drop.Quality} {drop.Stars}★ {definition.DisplayName} " +
            $"[{drop.Slot}] {drop.MainStat.Kind}+{drop.MainStat.Value}, " +
            $"{drop.Substats.Count} substat(s)");
    }

    return battle.Victory ? 0 : 2;
}
catch (Exception exception) when (
    exception is IOException or InvalidDataException or ArgumentException or InvalidOperationException)
{
    Console.Error.WriteLine($"simulation failed: {exception.Message}");
    return 1;
}
