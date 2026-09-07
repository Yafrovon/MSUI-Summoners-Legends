from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
def edit(path, old, new):
    p=ROOT/path; s=p.read_text(encoding='utf-8-sig')
    if old not in s: raise ValueError(path+': '+old[:60])
    p.write_text(s.replace(old,new),encoding='utf-8')
for file in ['CatalogueTests.cs','ContentValidationTests.cs','LootTests.cs','GearTests.cs']:
    p=ROOT/'tests/Game.Core.Tests'/file;s=p.read_text(encoding='utf-8-sig').replace('zone.Stages[17]','zone.Stages[^1]').replace('content.Zone("elwynn-northshire").Stages[17]','content.Zone("elwynn-northshire").Stages[^1]')
    p.write_text(s,encoding='utf-8')
edit('tests/Game.Core.Tests/CatalogueTests.cs','NorthshireAuthorsEighteenStagesThatRampInPower','NorthshireAuthorsThirteenStagesThatRampInPower')
edit('tests/Game.Core.Tests/CatalogueTests.cs','Assert.Equal(18, zone.Stages.Count);','Assert.Equal(13, zone.Stages.Count);')
edit('tests/Game.Core.Tests/CombatProgressionTests.cs','ProgressionUnlocksInOrderAndHeroicRemainsDisabled','ProgressionUnlocksInOrderAndHardBossUnlocksHeroic')
edit('tests/Game.Core.Tests/CombatProgressionTests.cs','stage <= 18','stage <= content.Zone(zone).Stages.Count')
edit('tests/Game.Core.Tests/CombatProgressionTests.cs','''        Assert.False(progress.CanEnter(content, zone, GameDifficulty.Heroic, 1));
    }''','''        Assert.False(progress.CanEnter(content, zone, GameDifficulty.Heroic, 1));
        foreach (var stage in content.Zone(zone).Stages) progress.RecordVictory(content, zone, GameDifficulty.Hard, stage.Number);
        Assert.True(progress.CanEnter(content, zone, GameDifficulty.Heroic, 1));
    }''')
edit('tests/Game.Core.Tests/ContentValidationTests.cs','Assert.Equal(50, content.Zones.Count);','Assert.Equal(24, content.Zones.Count);')
edit('tests/Game.Core.Tests/ContentValidationTests.cs','ZoneDefinition zone = Assert.Single(content.Zones.Values.Where(x => x.Enabled));','ZoneDefinition zone = content.Zone("elwynn-northshire");')
edit('tests/Game.Core.Tests/ContentValidationTests.cs','Assert.Equal(18, zone.Stages.Count);','Assert.Equal(13, zone.Stages.Count);')
edit('tests/Game.Core.Tests/ContentValidationTests.cs','for (int index = 0; index < 17; index++)','GearSlot[] startingSlots = [GearSlot.Head, GearSlot.Shoulder, GearSlot.Chest, GearSlot.Wrist, GearSlot.Hands, GearSlot.Waist, GearSlot.Legs, GearSlot.Feet, GearSlot.Back, GearSlot.Tabard, GearSlot.MainHand, GearSlot.OffHand];\n        for (int index = 0; index < startingSlots.Length; index++)')
edit('tests/Game.Core.Tests/ContentValidationTests.cs','Assert.Equal(GearSlots.All[index], stage.TargetSlot);','Assert.Equal(startingSlots[index], stage.TargetSlot);')
edit('tests/Game.Core.Tests/ContentValidationTests.cs','Assert.Equal(18, boss.Number);','Assert.Equal(13, boss.Number);')
edit('tests/Game.Core.Tests/ContentValidationTests.cs','Assert.All(content.Zones.Values.Where(x => !x.Enabled), x => Assert.Equal(18, x.Stages.Count));','Assert.All(content.Zones.Values, x => Assert.True(x.Enabled));')
edit('tests/Game.Core.Tests/ContentValidationTests.cs','Assert.False(TestContent.Value.Difficulty(GameDifficulty.Heroic).Enabled);','Assert.True(TestContent.Value.Difficulty(GameDifficulty.Heroic).Enabled);')
edit('tests/Game.Core.Tests/ContentValidationTests.cs','RegularLootPool regular = Assert.Single(content.RegularLootPools.Values);','RegularLootPool regular = content.RegularLootPools["eastern-plaguelands-regular"];')
edit('tests/Game.Core.Tests/ContentValidationTests.cs','BossLootPool boss = Assert.Single(content.BossLootPools.Values);','BossLootPool boss = content.BossLootPools["elwynn-northshire-boss"];')
edit('tests/Game.Core.Tests/LootTests.cs','''    public void RegularAccessoryStagesDoNotDependOnBossEligibility()
    {
        GameContent content = TestContent.Value;
        ZoneDefinition zone = content.Zone("elwynn-northshire");''','''    public void LateChapterTargetsAllAccessories()
    {
        GameContent content = TestContent.Value;
        ZoneDefinition zone = content.Zone("eastern-plaguelands");''')
edit('tests/Game.Core.Tests/LootTests.cs','''    public void DisabledHeroicCannotRollLoot()
    {
        GameContent content = TestContent.Value;
        ZoneDefinition zone = content.Zone("elwynn-northshire");
        Assert.Throws<InvalidOperationException>(() =>
            LootGenerator.RollStageDrop(content, zone, zone.Stages[0], GameDifficulty.Heroic, 1));
    }''','''    public void HeroicRollsItsOwnAuthoredBand()
    {
        GameContent content = TestContent.Value;
        ZoneDefinition zone = content.Zone("elwynn-northshire");
        ItemInstance item = LootGenerator.RollStageDrop(content, zone, zone.Stages[0], GameDifficulty.Heroic, 1);
        Assert.InRange(item.Stars, 5, 6);
        Assert.True(item.Quality >= ItemQuality.Rare);
    }''')
