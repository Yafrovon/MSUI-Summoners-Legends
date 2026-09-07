using System.Globalization;
using System.Text;
using ScrollsAndSlots.WowFormats;

// Dumps the client's spell and skill-line tables to TSV so game content can be
// authored against the player's own data instead of transcribed by hand.
// Field indices are probed against known vanilla rows rather than hard coded,
// because the 1.12 Spell.dbc layout is easy to get subtly wrong.

string clientData = args.Length > 0
    ? Path.GetFullPath(args[0])
    : @"C:\Users\nico\source\repos\MSUIClient\GameData\Data";
string outputRoot = args.Length > 1
    ? Path.GetFullPath(args[1])
    : Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "_work", "dbc"));

Directory.CreateDirectory(outputRoot);
using var mpq = new MpqMount(clientData);

DbcFile Load(string name)
{
    byte[] data = mpq.ReadFile($@"DBFilesClient\{name}.dbc")
        ?? throw new FileNotFoundException($"{name}.dbc is not in the mounted archives.");
    return DbcFile.Parse(data, name);
}

// A field holds strings when most sampled rows decode to printable text.
static bool LooksLikeStringField(DbcFile dbc, int field)
{
    int printable = 0;
    int sampled = 0;
    int step = Math.Max(1, dbc.RecordCount / 400);
    for (int row = 0; row < dbc.RecordCount && sampled < 400; row += step)
    {
        sampled++;
        string value;
        try
        {
            value = dbc.GetString(row, field);
        }
        catch (Exception)
        {
            return false;
        }
        if (value.Length == 0) continue;
        if (value.Any(char.IsLetter)) printable++;
    }
    return sampled > 0 && printable >= sampled / 3;
}

// Find the field whose value for a set of known ids equals their known names.
static int ProbeNameField(DbcFile dbc, IReadOnlyList<(uint Id, string Name)> probes, string table)
{
    for (int field = 1; field < dbc.FieldCount; field++)
    {
        if (!LooksLikeStringField(dbc, field)) continue;
        int matched = 0;
        for (int row = 0; row < dbc.RecordCount; row++)
        {
            uint id = dbc.GetUInt(row, 0);
            foreach ((uint probeId, string probeName) in probes)
            {
                if (id != probeId) continue;
                if (string.Equals(dbc.GetString(row, field), probeName, StringComparison.Ordinal)) matched++;
            }
        }
        if (matched == probes.Count) return field;
    }
    throw new InvalidDataException($"Could not locate the name field in {table}.dbc.");
}

static string Tsv(string? value) =>
    (value ?? string.Empty).Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');

var report = new StringBuilder();
void Say(string line)
{
    Console.WriteLine(line);
    report.AppendLine(line);
}

Say($"client data : {clientData}");
Say($"output      : {outputRoot}");

// ---------------------------------------------------------------- SpellIcon
DbcFile icons = Load("SpellIcon");
int iconPathField = Enumerable.Range(1, icons.FieldCount - 1).First(f => LooksLikeStringField(icons, f));
var iconById = new Dictionary<uint, string>();
for (int row = 0; row < icons.RecordCount; row++)
{
    iconById[icons.GetUInt(row, 0)] = icons.GetString(row, iconPathField);
}
Say($"SpellIcon   : {icons.RecordCount} rows, path field {iconPathField}");

// -------------------------------------------------------------------- Spell
DbcFile spells = Load("Spell");
int spellNameField = ProbeNameField(spells, [(78u, "Heroic Strike"), (133u, "Fireball"), (585u, "Smite")], "Spell");
int spellRankField = spellNameField + 9;   // localized blocks are 8 locales plus one flag word
int spellDescField = spellNameField + 18;
Say($"Spell       : {spells.RecordCount} rows, {spells.FieldCount} fields, name field {spellNameField}");

// The icon id is the field that resolves to a real icon path for most rows AND
// spans the widest set of icons. Index-like fields (cast time, duration) also
// resolve to low icon ids, so hit rate alone picks the wrong column.
int spellIconField = -1;
int bestDistinct = 0;
for (int field = 1; field < spells.FieldCount; field++)
{
    if (field >= spellNameField && field < spellNameField + 27) continue;
    int hits = 0;
    int sampled = 0;
    var distinct = new HashSet<string>(StringComparer.Ordinal);
    for (int row = 0; row < spells.RecordCount; row += 5)
    {
        sampled++;
        uint value = spells.GetUInt(row, field);
        if (value != 0 && iconById.TryGetValue(value, out string? path) &&
            path.StartsWith("Interface", StringComparison.OrdinalIgnoreCase))
        {
            hits++;
            distinct.Add(path);
        }
    }
    if (sampled > 0 && hits > sampled * 3 / 5 && distinct.Count > bestDistinct)
    {
        bestDistinct = distinct.Count;
        spellIconField = field;
    }
}
Say($"Spell icon field: {(spellIconField < 0 ? "not found" : spellIconField.ToString(CultureInfo.InvariantCulture))} ({bestDistinct} distinct icons)");

var spellName = new Dictionary<uint, string>();
var spellRank = new Dictionary<uint, string>();
var spellIcon = new Dictionary<uint, string>();
using (var writer = new StreamWriter(Path.Combine(outputRoot, "spells.tsv"), false, new UTF8Encoding(false)))
{
    writer.WriteLine("id\tname\trank\ticon\tdescription");
    for (int row = 0; row < spells.RecordCount; row++)
    {
        uint id = spells.GetUInt(row, 0);
        string name = spells.GetString(row, spellNameField);
        if (id == 0 || name.Length == 0) continue;
        string rank = spellRankField < spells.FieldCount ? spells.GetString(row, spellRankField) : string.Empty;
        string description = spellDescField < spells.FieldCount ? spells.GetString(row, spellDescField) : string.Empty;
        string icon = spellIconField >= 0 && iconById.TryGetValue(spells.GetUInt(row, spellIconField), out string? p)
            ? p
            : string.Empty;
        spellName[id] = name;
        spellRank[id] = rank;
        spellIcon[id] = icon;
        writer.WriteLine($"{id}\t{Tsv(name)}\t{Tsv(rank)}\t{Tsv(icon)}\t{Tsv(description)}");
    }
}
Say($"wrote spells.tsv ({spellName.Count} named spells)");

// ---------------------------------------------------------------- SkillLine
DbcFile skillLines = Load("SkillLine");
int skillNameField = ProbeNameField(skillLines, [(26u, "Arms"), (38u, "Combat"), (56u, "Holy")], "SkillLine");
var skillName = new Dictionary<uint, string>();
var skillCategory = new Dictionary<uint, uint>();
for (int row = 0; row < skillLines.RecordCount; row++)
{
    uint id = skillLines.GetUInt(row, 0);
    skillName[id] = skillLines.GetString(row, skillNameField);
    skillCategory[id] = skillLines.GetUInt(row, 1);
}
Say($"SkillLine   : {skillLines.RecordCount} rows, name field {skillNameField}");

// -------------------------------------------------------- SkillRaceClassInfo
DbcFile raceClass = Load("SkillRaceClassInfo");
var classMaskBySkill = new Dictionary<uint, uint>();
for (int row = 0; row < raceClass.RecordCount; row++)
{
    uint skill = raceClass.GetUInt(row, 1);
    uint mask = raceClass.GetUInt(row, 3);
    if (mask == 0) continue;
    classMaskBySkill[skill] = classMaskBySkill.TryGetValue(skill, out uint existing) ? existing | mask : mask;
}
Say($"SkillRaceClassInfo: {raceClass.RecordCount} rows, {classMaskBySkill.Count} skills carry a class mask");

// --------------------------------------------------------------- ChrClasses
DbcFile chrClasses = Load("ChrClasses");
int classNameField = ProbeNameField(chrClasses, [(1u, "Warrior"), (2u, "Paladin"), (8u, "Mage")], "ChrClasses");
var className = new Dictionary<uint, string>();
for (int row = 0; row < chrClasses.RecordCount; row++)
{
    className[chrClasses.GetUInt(row, 0)] = chrClasses.GetString(row, classNameField);
}

string ClassesFor(uint mask)
{
    if (mask == 0) return string.Empty;
    var names = new List<string>();
    foreach ((uint id, string name) in className.OrderBy(kv => kv.Key))
    {
        if (id >= 1 && (mask & (1u << (int)(id - 1))) != 0) names.Add(name);
    }
    return string.Join('|', names);
}

Say($"ChrClasses  : {string.Join(", ", className.OrderBy(kv => kv.Key).Select(kv => $"{kv.Key}={kv.Value}"))}");

// ---------------------------------------------------------- SkillLineAbility
DbcFile abilities = Load("SkillLineAbility");
const int AbilitySkillField = 1;
const int AbilitySpellField = 2;
bool verified = false;
for (int row = 0; row < abilities.RecordCount && !verified; row++)
{
    if (abilities.GetUInt(row, AbilitySpellField) == 78 && abilities.GetUInt(row, AbilitySkillField) == 26) verified = true;
}
if (!verified) throw new InvalidDataException("SkillLineAbility layout probe failed: spell 78 is not in skill line 26.");
Say($"SkillLineAbility: {abilities.RecordCount} rows, layout verified");

int written = 0;
using (var writer = new StreamWriter(Path.Combine(outputRoot, "class-abilities.tsv"), false, new UTF8Encoding(false)))
{
    writer.WriteLine("class\tskillLineId\tskillLine\tskillCategory\tspellId\tname\trank\ticon");
    var rows = new List<(string Classes, uint Skill, uint Spell)>();
    for (int row = 0; row < abilities.RecordCount; row++)
    {
        uint skill = abilities.GetUInt(row, AbilitySkillField);
        uint spell = abilities.GetUInt(row, AbilitySpellField);
        if (!spellName.ContainsKey(spell)) continue;
        if (!classMaskBySkill.TryGetValue(skill, out uint mask)) continue;
        string classes = ClassesFor(mask);
        if (classes.Length == 0) continue;
        rows.Add((classes, skill, spell));
    }
    foreach ((string classes, uint skill, uint spell) in rows
        .OrderBy(x => x.Classes, StringComparer.Ordinal)
        .ThenBy(x => x.Skill)
        .ThenBy(x => spellName[x.Spell], StringComparer.Ordinal)
        .ThenBy(x => x.Spell))
    {
        writer.WriteLine(
            $"{Tsv(classes)}\t{skill}\t{Tsv(skillName.GetValueOrDefault(skill))}\t{skillCategory.GetValueOrDefault(skill)}\t" +
            $"{spell}\t{Tsv(spellName[spell])}\t{Tsv(spellRank.GetValueOrDefault(spell))}\t{Tsv(spellIcon.GetValueOrDefault(spell))}");
        written++;
    }
}
Say($"wrote class-abilities.tsv ({written} rows)");

using (var writer = new StreamWriter(Path.Combine(outputRoot, "skill-lines.tsv"), false, new UTF8Encoding(false)))
{
    writer.WriteLine("skillLineId\tname\tcategory\tclasses");
    foreach ((uint id, string name) in skillName.OrderBy(kv => kv.Key))
    {
        writer.WriteLine(
            $"{id}\t{Tsv(name)}\t{skillCategory.GetValueOrDefault(id)}\t{Tsv(ClassesFor(classMaskBySkill.GetValueOrDefault(id)))}");
    }
}
Say("wrote skill-lines.tsv");

File.WriteAllText(Path.Combine(outputRoot, "extract-report.txt"), report.ToString());
Console.WriteLine("done");

foreach (string table in new[] { "AnimationData", "SpellVisual", "SpellVisualKit", "SpellVisualEffectName", "Spell", "AreaTable", "WorldMapArea", "WorldSafeLocs" })
{
    byte[] bytes = mpq.ReadFile($@"DBFilesClient\{table}.dbc") ?? throw new FileNotFoundException(table);
    File.WriteAllBytes(Path.Combine(outputRoot, table + ".dbc"), bytes);
}
DbcFile animations = Load("AnimationData");
File.WriteAllLines(Path.Combine(outputRoot, "animations.tsv"), Enumerable.Range(0, animations.RecordCount)
    .Select(row => $"{animations.GetUInt(row, 0)}\t{animations.GetString(row, 1)}"));
