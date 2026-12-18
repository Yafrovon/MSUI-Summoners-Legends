using ScrollsAndSlots.Game.Core;
if(args.FirstOrDefault()=="--roles"){
    var rows=from kind in Enumerable.Range(0,War.Book.Families.Length)
        from school in Enum.GetValues<War.School>()
        let member=new War.Ally{Kind=kind,School=school,Awakened=true,Stars=6,Level=60}
        let actor=War.Fighter.Create(member,[])
        select new {Family=member.Family.Name,School=school.ToString(),member.Name,
            actor.Category,actor.Job,Build=actor.Build.ToString(),actor.Max,actor.Atk,actor.Def,actor.Speed,
            Gift=new {actor.Gift.Slot,actor.Gift.Change},
            Skills=Enumerable.Range(0,3).Select(i=>new {Name=actor.Skill(i),Stat=actor.StatLabel(i),
                Formula=actor.Formula(i),Effect=actor.Describe(i),Motion=actor.Motion(i),
                Rule=i==0?actor.Skill(0):i==1?actor.Second.ToString():actor.Signature.ToString(),
                Extra=i==2?actor.Bonus:"",Key=actor.Icon(i),Art=War.Book.Artwork[actor.Icon(i)]})};
    File.WriteAllText(args[1],System.Text.Json.JsonSerializer.Serialize(rows));
    return 0;
}
if(args.FirstOrDefault()=="--ladder")return Ladder.Run(int.Parse(args[1]),int.Parse(args[2]),args[3]);
if(args.FirstOrDefault()=="--expedition")return Expedition.Play();

if(args.FirstOrDefault()=="--balance")return Balance.Audit(args.Length>1?double.Parse(args[1]):45);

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
