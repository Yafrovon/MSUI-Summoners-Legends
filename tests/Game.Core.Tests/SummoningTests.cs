using System.Text.Json.Nodes;

namespace ScrollsAndSlots.Game.Core.Tests;

public sealed class SummoningTests
{
    [Fact]
    public void SummoningConsumesOncePersistsAndAllowsDuplicateMembersAsDistinctIndividuals()
    {
        GameContent content = TestContent.Value;
        PlayerProfile original = ProfileActions.NewGame(content, "summoner", 44) with
        { Materials = new Dictionary<string, long> { ["recruitment-scroll"] = 30 } };
        PlayerProfile profile = original;
        var received = new List<OwnedSummon>();
        for (int i = 0; i < 30; i++)
        {
            SummonTransaction transaction = SummoningActions.Summon(profile, content, "recruitment");
            received.Add(transaction.Summon);
            profile = ProfileSaveService.Deserialize(ProfileSaveService.Serialize(transaction.Profile, content), content);
        }
        Assert.Equal(30, received.Select(x => x.Id).Distinct().Count());
        Assert.True(received.Select(x => x.MemberId).Distinct().Count() < received.Count);
        Assert.Equal(original.Gold - 3000, profile.Gold);
        Assert.Equal(0, profile.Materials["recruitment-scroll"]);
        Assert.Equal(74UL, profile.NextSeed);
        Assert.Equal(3, original.Summons.Count);
        Assert.Throws<InvalidOperationException>(() => SummoningActions.Summon(profile, content, "recruitment"));
        Assert.Throws<InvalidOperationException>(() => SummoningActions.Summon(original, content, "mystical"));
    }

    [Fact]
    public void FullActiveStorageQueuesWithoutDroppingOrEquippingTheSummon()
    {
        using var fixture = new ContentFixture();
        fixture.Edit("rules/alpha-progression.json", data => data["limits"]!["activeSummons"] = 3);
        GameContent content = fixture.Load();
        PlayerProfile profile = ProfileActions.NewGame(content, "full", 24);
        SummonTransaction transaction = SummoningActions.Summon(profile, content, "recruitment");
        Assert.Equal(SummonLocation.Shrine, transaction.Summon.Location);
        Assert.Equal(4, transaction.Profile.Summons.Count);
        Assert.Throws<InvalidDataException>(() => ProfileActions.MoveSummon(transaction.Profile, content, transaction.Summon.Id, SummonLocation.Active));
        Assert.Throws<InvalidOperationException>(() => SummoningActions.Awaken(transaction.Profile, content, transaction.Summon.Id));
    }

    [Fact]
    public void HardPityGuaranteesTheConfiguredGradeAndLeavesOtherGroupsUntouched()
    {
        using var fixture = new ContentFixture();
        // The production catalogue now supplies genuine natural-five entries.
        fixture.Edit("rules/summoning.json", data => data["pools"]![1]!["enabled"] = true);
        GameContent content = fixture.Load();
        PlayerProfile profile = ProfileActions.NewGame(content, "pity", 72) with
        {
            Materials = new Dictionary<string, long> { ["mystical-scroll"] = 1 },
            PityCounters = new Dictionary<string, int> { ["ordinary-elemental"] = 399, ["light-dark"] = 44 },
        };
        SummonTransaction transaction = SummoningActions.Summon(profile, content, "mystical");
        Assert.True(transaction.PityTriggered);
        Assert.Equal(5, transaction.Summon.CurrentGrade);
        Assert.Equal(0, transaction.Profile.PityCounters["ordinary-elemental"]);
        Assert.Equal(44, transaction.Profile.PityCounters["light-dark"]);
        Assert.Equal(399, profile.PityCounters["ordinary-elemental"]);
    }

    [Fact]
    public void EnablingAPoolWithMissingRareContentIsRejectedInsteadOfChangingItsOdds()
    {
        using var fixture = new ContentFixture();
        fixture.Edit("rules/summoning.json", data => { data["pools"]![1]!["enabled"] = true; data["pools"]![1]!["grades"]![2]!["grade"] = 1; });
        fixture.Edit("families/families.json", data => { foreach (var family in data["families"]!.AsArray()) { if (family!["naturalGrade"]!.GetValue<int>() == 1) family["naturalGrade"] = 2; } });
        Assert.Throws<InvalidDataException>(() => fixture.Load());
    }

    [Fact]
    public void AwakeningConsumesTheRecipeOnceAndRevealsTheInventedCatalogueName()
    {
        GameContent content = TestContent.Value;
        PlayerProfile original = ProfileActions.NewGame(content, "awakener", 42);
        OwnedSummon summon = original.Summons[0];
        var cost = SummoningActions.AwakeningCost(content, summon);
        PlayerProfile profile = original with { Materials = new Dictionary<string, long>
            { ["essence-common"] = cost.CommonCount, [cost.ElementEssence] = cost.ElementCount } };
        PlayerProfile awakened = SummoningActions.Awaken(profile, content, summon.Id);
        Assert.Equal(OwnedSummonRules.Definition(content, summon.MemberId).Member.AwakenedName,
            ProfileActions.Unit(awakened, content, summon.Id).DisplayName);
        Assert.Equal(profile.Gold - cost.Gold, awakened.Gold);
        Assert.Equal(0, awakened.Materials["essence-common"]);
        Assert.Equal(0, awakened.Materials[cost.ElementEssence]);
        Assert.False(profile.Summons[0].Awakened);
        Assert.Equal(summon.Level, awakened.Summons[0].Level);
        Assert.Equal(summon.CurrentGrade, awakened.Summons[0].CurrentGrade);
        Assert.Throws<InvalidOperationException>(() => SummoningActions.Awaken(awakened, content, summon.Id));
    }

    [Fact]
    public void ShopPurchaseCannotOverdrawAndNeverReseedsOrGrantsStartupMaterialsAgain()
    {
        GameContent content = TestContent.Value;
        PlayerProfile profile = ProfileActions.NewGame(content, "merchant", 42);
        PlayerProfile purchase = SummoningActions.BuyMaterial(profile, content, "buy-recruitment");
        Assert.Equal(profile.Materials["recruitment-scroll"] + 1, purchase.Materials["recruitment-scroll"]);
        Assert.Equal(profile.NextSeed, purchase.NextSeed);
        PlayerProfile restored = ProfileSaveService.Deserialize(ProfileSaveService.Serialize(purchase, content), content);
        Assert.Equal(purchase.Materials, restored.Materials);
        Assert.Throws<InvalidOperationException>(() => SummoningActions.BuyMaterial(profile with { Gold = 0 }, content, "buy-recruitment"));
    }

    private sealed class ContentFixture : IDisposable
    {
        private readonly string _root = Path.Combine(Path.GetTempPath(), $"summoning-content-{Guid.NewGuid():N}");
        public ContentFixture()
        {
            string source = Path.Combine(AppContext.BaseDirectory, "content");
            foreach (string file in Directory.EnumerateFiles(source, "*.json", SearchOption.AllDirectories))
            {
                string destination = Path.Combine(_root, Path.GetRelativePath(source, file));
                Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
                File.Copy(file, destination);
            }
        }
        public void Edit(string relative, Action<JsonNode> edit)
        {
            string path = Path.Combine(_root, relative);
            JsonNode json = JsonNode.Parse(File.ReadAllText(path))!;
            edit(json); File.WriteAllText(path, json.ToJsonString());
        }
        public GameContent Load() => GameContentLoader.Load(_root);
        public void Dispose()
        {
            string full = Path.GetFullPath(_root);
            string parent = Path.GetFullPath(Path.GetTempPath()).TrimEnd(Path.DirectorySeparatorChar);
            if (Path.GetDirectoryName(full) != parent || !Path.GetFileName(full).StartsWith("summoning-content-", StringComparison.Ordinal))
                throw new InvalidOperationException("Fixture cleanup escaped its owned temporary directory.");
            if (Directory.Exists(full)) Directory.Delete(full, recursive: true);
        }
    }
}
