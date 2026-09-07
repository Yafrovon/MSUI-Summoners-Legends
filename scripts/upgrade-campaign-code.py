"""One-time, guarded source migration away from the starter-only scaffold."""
from pathlib import Path
ROOT = Path(__file__).resolve().parents[1]
def edit(path, old, new):
    p = ROOT / path
    text = p.read_text(encoding='utf-8-sig')
    if old not in text:
        if new in text: return
        raise ValueError(path + ': missing anchor ' + old[:80])
    p.write_text(text.replace(old, new), encoding='utf-8')

edit('src/Game.Core/ContentModels.cs', 'public required string StageLayoutId { get; init; }', '''public required string StageLayoutId { get; init; }
    public IReadOnlyList<StageTemplate> StageTemplates { get; init; } = [];
    public IReadOnlyList<string> Prerequisites { get; init; } = [];
    public int ProgressionTier { get; init; } = 1;
    public bool IsHome { get; init; }''')
edit('src/Game.Core/ContentModels.cs', 'WorldSceneReference? Hub = null);', '''WorldSceneReference? Hub = null,
    IReadOnlyList<string>? Prerequisites = null,
    int ProgressionTier = 1,
    bool IsHome = false);''')
p = ROOT / 'src/Game.Core/GameContentLoader.cs'
s = p.read_text(encoding='utf-8-sig')
start = s.index('    private static void ValidateLayout(')
end = s.index('    private static Dictionary<string, ZoneDefinition> BuildZones(', start)
s = s[:start] + '''    private static void ValidateLayout(StageLayoutFile layout)
    {
        if (string.IsNullOrWhiteSpace(layout.Id) || layout.Stages.Count is < 2 or > 18)
            throw new InvalidDataException("A chapter needs two to eighteen stages and a layout id.");
        var slots = new HashSet<GearSlot>();
        for (int i = 0; i < layout.Stages.Count - 1; i++)
        {
            StageTemplate stage = layout.Stages[i];
            if (stage.Number != i + 1 || stage.Kind != StageKind.Regular || stage.TargetSlot is null ||
                !slots.Add(stage.TargetSlot.Value) || stage.WaveCount is < 1 or > 5 || stage.EnemyCountPerWave is < 1 or > 5 ||
                stage.PowerOffset < 0 || i > 0 && stage.PowerOffset <= layout.Stages[i - 1].PowerOffset)
                throw new InvalidDataException($"Invalid regular stage {i + 1} in '{layout.Id}'.");
        }
        StageTemplate boss = layout.Stages[^1];
        if (boss.Number != layout.Stages.Count || boss.Kind != StageKind.Boss || boss.TargetSlot is not null ||
            boss.WaveCount != 1 || boss.EnemyCountPerWave is < 1 or > 5 || boss.PowerOffset <= layout.Stages[^2].PowerOffset)
            throw new InvalidDataException("The chapter must end in a stronger boss wave without a target slot.");
    }

''' + s[end:]
s = s.replace('if (source.Zones.Count is < 45 or > 55)\n            throw new InvalidDataException("The scenario scaffold should stay close to fifty zones.");', 'if (source.Zones.Count == 0) throw new InvalidDataException("The campaign needs chapters.");')
s = s.replace('            if (seed.Enabled && seed.BaseEnemyPower <= 0)', '''            StageLayoutFile chapterLayout = seed.StageTemplates.Count == 0 ? layout : layout with { Stages = seed.StageTemplates };
            ValidateLayout(chapterLayout);
            if (seed.ProgressionTier is < 1 or > 100 || seed.Prerequisites.Distinct().Count() != seed.Prerequisites.Count)
                throw new InvalidDataException($"Chapter '{seed.Id}' has invalid progression metadata.");
            if (seed.Enabled && seed.BaseEnemyPower <= 0)''')
s = s.replace('seed.Enabled && layout.Stages.Where', 'seed.Enabled && chapterLayout.Stages.Where')
s = s.replace('ValidateStages(seed, layout)', 'ValidateStages(seed, chapterLayout)')
s = s.replace('StageDefinition[] stages = layout.Stages.Select', 'StageDefinition[] stages = chapterLayout.Stages.Select')
s = s.replace('seed.Id, seed.DisplayName, seed.Enabled, stages, seed.Hub)))', 'seed.Id, seed.DisplayName, seed.Enabled, stages, seed.Hub, seed.Prerequisites, seed.ProgressionTier, seed.IsHome)))')
s = s.replace('''        if (result.Values.Count(x => x.Enabled) != 1)
            throw new InvalidDataException("The starter scaffold must enable exactly one zone.");''', '''        var visited = new HashSet<string>();
        var visiting = new HashSet<string>();
        void Visit(string id)
        {
            if (visited.Contains(id)) return;
            if (!visiting.Add(id)) throw new InvalidDataException("Campaign prerequisites contain a cycle.");
            foreach (string parent in result[id].Prerequisites ?? [])
            {
                if (!result.TryGetValue(parent, out ZoneDefinition? prerequisite) || result[id].Enabled && !prerequisite.Enabled)
                    throw new InvalidDataException($"Chapter '{id}' has an unavailable prerequisite '{parent}'.");
                Visit(parent);
            }
            visiting.Remove(id); visited.Add(id);
        }
        foreach (string id in result.Keys) Visit(id);
        if (!result.Values.Any(x => x.Enabled)) throw new InvalidDataException("The campaign needs an enabled chapter.");''')
p.write_text(s, encoding='utf-8')
edit('src/Game.Core/Progression.cs', '        int finale = zone.Stages.Max(x => x.Number);', '''        foreach (string prerequisite in zone.Prerequisites ?? [])
            if (!IsCleared(prerequisite, GameDifficulty.Normal, content.Zone(prerequisite).Stages.Max(x => x.Number))) return false;
        int finale = zone.Stages.Max(x => x.Number);''')
edit('src/Game.Core/PlayerProfile.cs', 'public IReadOnlyList<ClearedStage> ClearedStages { get; init; } = [];', '''public int CampaignRevision { get; init; } = 1;
    public string HomeZoneId { get; init; } = "elwynn-northshire";
    public IReadOnlyList<ClearedStage> ClearedStages { get; init; } = [];''')
edit('src/Game.Core/ProfileSaveService.cs', '            profile = GearMigration.Upgrade(profile, content);', '''            if (!document.RootElement.TryGetProperty("campaignRevision", out _))
                profile = CampaignMigration.FromStarterLayout(profile);
            profile = GearMigration.Upgrade(profile, content);''')
edit('src/WowFormats/M2/SkinnedGlbWriter.cs', '        30 => "Dodge",', '''        30 => "Dodge",
        31 => "SpellPrecast",
        32 => "SpellCast",
        33 => "SpellCastArea",
        46 => "AttackBow",
        47 => "FireBow",
        48 => "ReadyRifle",
        49 => "AttackRifle",
        51 => "ReadySpellDirected",
        52 => "ReadySpellOmni",
        53 => "SpellCastDirected",
        54 => "SpellCastOmni",''')
edit('src/PackBuilder/Vanilla/CharacterModelBinding.cs', '31, 32, 33, 34, 35, 36, 48, 49, 50, 51, 52, 53];', '31, 32, 33, 46, 47, 48, 49, 51, 52, 53, 54];')
edit('godot/scripts/World/WorldStage.LiveBattle.cs', 'string animation = actor.Character?.Has("SpellCast") == true ? "SpellCast" : PickAttack(actor.Character);', '''string animation = skill?.Delivery == SkillDelivery.Ranged && actor.Character?.Has("AttackBow") == true ? "AttackBow" :
                    actor.Character?.Has("SpellCast") == true ? "SpellCast" : PickAttack(actor.Character);''')
