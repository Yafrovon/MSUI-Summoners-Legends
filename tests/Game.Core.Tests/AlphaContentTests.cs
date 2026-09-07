using System.Text.Json.Nodes;

namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class AlphaContentTests
{
    [Fact]
    public void ARecordedHardStageCannotBypassTheNormalFinaleGate()
    {
        GameContent content = TestContent.Value;
        var progress = new CampaignProgress([new ClearedStage("elwynn-northshire", GameDifficulty.Hard, 1)]);
        Assert.False(progress.CanEnter(content, "elwynn-northshire", GameDifficulty.Hard, 2));
        Assert.False(progress.CanEnter(content, "missing-zone", GameDifficulty.Normal, 1));
        Assert.False(progress.CanEnter(content, "elwynn-northshire", (GameDifficulty)99, 1));
    }

    [Fact]
    public void MemberGradeOverrideAndAnAuthoredFifthSlotLoadTogether()
    {
        string root = Path.Combine(Path.GetTempPath(), $"alpha-content-{Guid.NewGuid():N}");
        try
        {
            string source = Path.Combine(AppContext.BaseDirectory, "content");
            foreach (string file in Directory.EnumerateFiles(source, "*.json", SearchOption.AllDirectories))
            {
                string destination = Path.Combine(root, Path.GetRelativePath(source, file));
                Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
                File.Copy(file, destination);
            }
            string familiesPath = Path.Combine(root, "families", "families.json");
            JsonNode families = JsonNode.Parse(File.ReadAllText(familiesPath))!;
            JsonNode member = families["families"]![0]!["members"]![0]!;
            string memberId = member["id"]!.GetValue<string>();
            string kitId = member["skillKitId"]!.GetValue<string>();
            member["naturalGrade"] = 4;
            File.WriteAllText(familiesPath, families.ToJsonString());

            string skillsPath = Path.Combine(root, "skills", "skills.json");
            JsonNode skills = JsonNode.Parse(File.ReadAllText(skillsPath))!;
            JsonNode kit = skills["kits"]!.AsArray().Single(x => x!["id"]!.GetValue<string>() == kitId)!;
            JsonArray abilities = kit["skills"]!.AsArray();
            JsonNode fifth = abilities[3]!.DeepClone();
            fifth["id"] = "test-authored-fifth-skill";
            fifth["slot"] = 5;
            fifth["icon"] = @"Interface\Icons\Ability_Marksmanship";
            abilities.Add(fifth);
            File.WriteAllText(skillsPath, skills.ToJsonString());
            string trainingPath = Path.Combine(root, "rules", "training.json");
            JsonNode training = JsonNode.Parse(File.ReadAllText(trainingPath))!;
            training["skills"]!["test-authored-fifth-skill"] = JsonNode.Parse("[{\"cooldownReduction\":1}]");
            File.WriteAllText(trainingPath, training.ToJsonString());

            string presentationsPath = Path.Combine(root, "visuals", "spell-variants.json");
            JsonNode presentations = JsonNode.Parse(File.ReadAllText(presentationsPath))!;
            JsonArray variants = presentations["variants"]!.AsArray();
            JsonNode presentation = variants.Single(x => x!["memberId"]!.GetValue<string>() == memberId && x["skillId"]!.GetValue<string>() == abilities[3]!["id"]!.GetValue<string>())!.DeepClone();
            presentation["id"] = "test-authored-fifth-presentation";
            presentation["skillId"] = "test-authored-fifth-skill";
            presentation["icon"]!["sourcePath"] = fifth["icon"]!.DeepClone();
            variants.Add(presentation);
            File.WriteAllText(presentationsPath, presentations.ToJsonString());

            GameContent loaded = GameContentLoader.Load(root);
            OwnedSummon summon = OwnedSummonRules.Create(loaded, memberId, "owned-test");
            Assert.Equal(4, summon.CurrentGrade);
            Assert.Equal(40, OwnedSummonRules.LevelCap(summon.CurrentGrade));
            Assert.Equal(5, loaded.SkillKits[kitId].Skills.Count);

            member["naturalGrade"] = 7;
            File.WriteAllText(familiesPath, families.ToJsonString());
            Assert.Throws<InvalidDataException>(() => GameContentLoader.Load(root));
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
        }
    }
}
