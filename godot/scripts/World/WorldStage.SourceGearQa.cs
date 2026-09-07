using Godot;
using ScrollsAndSlots.Game.Core;
using System.Text.Json;

namespace ScrollsAndSlots.M0.World;

public partial class WorldStage
{
    public async Task AuditSourceGear(GameContent content, string directory)
    {
        var results = new List<object>();
        foreach (var (armor, playerClass) in new[] { ("Plate", "Warrior"), ("Mail", "Shaman"), ("Leather", "Rogue"), ("Cloth", "Priest") })
        foreach (string tier in new[] { "T2", "T6" })
        {
            var family = content.Families.Values.First(x => x.Source.PlayerClass == playerClass);
            var gear = content.Items.Values.Where(x => x.Acquisition?.SourceTier == tier && x.Visual?.ArmorClass == armor)
                .GroupBy(x => x.Slot).Select(x => x.First().Id).ToList();
            var owned = OwnedSummonRules.Create(content, family.Members[0].Id, "qa-gear-owner");
            var sourceWeapon = content.Items.Values.FirstOrDefault(x => x.Visual?.SourceEra == "tbc" && x.Slot == GearSlot.MainHand &&
                GearSystems.CanWear(content, owned, ItemRoller.Roll(x, 4, ItemQuality.Rare, 4, content.GearRules)));
            gear.Add(sourceWeapon?.Id ?? family.StartingWeaponId!);
            foreach (var member in family.Members)
            {
                var unit = new CombatUnitTemplate { Id = "qa-source-gear", DisplayName = member.DisplayName, Element = member.Element,
                    Visual = member.Visual, Stats = member.Stats, SkillKit = content.Kit(member.SkillKitId), GearVisualIds = gear };
                EndBattle(); SetRoster([unit]); ShowSummonReveal(0);
                for (int f = 0; f < 18; f++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                string capture = Path.Combine(directory, $"{armor}-{tier}-{member.Element}.png");
                using var image = GetViewport().GetTexture().GetImage(); image.SavePng(capture);
                results.Add(new { armor, tier, element = member.Element.ToString(), gear, pixelColors = CaptureColors(image), capture });
                File.WriteAllText(Path.Combine(directory, "audit.json"), JsonSerializer.Serialize(results));
            }
        }
    }

    public async Task AuditSummonLightning(GameContent content, string directory)
    {
        var results = new List<object>();
        foreach (var (grade, scroll) in new[] { (2, "recruitment-scroll"), (3, "recruitment-scroll"), (3, "mystical-scroll"), (4, "mystical-scroll"), (5, "legendary-scroll") })
        {
            var family = content.Families.Values.First(); var member = family.Members[0];
            EndBattle(); SetRoster([new CombatUnitTemplate { Id = "qa-lightning", DisplayName = member.DisplayName, Element = member.Element,
                Visual = member.Visual, Stats = member.Stats, SkillKit = content.Kit(member.SkillKitId), GearVisualIds = [family.StartingWeaponId!] }]);
            ShowSummonReveal(0);
            bool expected = SummonCelebration.HasLightning(grade, scroll);
            PlaySummonRitual(content.SpellPresentation.Variants.First(x => x.MemberId == member.Id), expected);
            for (int f = 0; f < 12; f++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            int bolts = _effectRoot!.GetChildren().OfType<SummonLightning>().Count();
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            string capture = Path.Combine(directory, $"{grade}-{scroll}.png");
            using var image = GetViewport().GetTexture().GetImage(); image.SavePng(capture);
            bool passed = (bolts > 0) == expected;
            results.Add(new { grade, scroll, expected, bolts, passed, capture });
            File.WriteAllText(Path.Combine(directory, "audit.json"), JsonSerializer.Serialize(results));
            if (!passed) throw new InvalidOperationException("Summon lightning threshold failed.");
            for (int f = 0; f < 100; f++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        }
    }
}
