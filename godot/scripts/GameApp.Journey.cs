using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0;

public partial class GameApp
{
    private void OpenJourney() { _accountTab = 1; ShowView(GameView.Services); }
    private string SummonerCaption()
    {
        int level = SummonerJourney.Level(_profile, _content);
        long xp = SummonerJourney.Experience(_profile, _content);
        return level == SummonerJourney.MaximumLevel ? $"SUMMONER LV {level} • MAX" :
            $"SUMMONER LV {level} • {xp - SummonerJourney.Threshold(level):N0}/{SummonerJourney.Threshold(level + 1) - SummonerJourney.Threshold(level):N0} XP";
    }
    private static string RewardCaption(AccountReward reward) => string.Join(" • ",
        (reward.Gold > 0 ? new[] { $"{reward.Gold:N0} gold" } : []).Concat(reward.Materials.Select(x => $"{x.Value} {SupplyPacks.MaterialName(x.Key)}")));
    private void JourneyHeading(VBoxContainer rows, string text)
    {
        var label = new Label { Text = text, CustomMinimumSize = new Vector2(1150, 38) };
        label.AddThemeFontSizeOverride("font_size", 20); label.AddThemeColorOverride("font_color", Gold); rows.AddChild(label);
    }
    private void JourneyRow(VBoxContainer rows, string title, string detail, bool disabled, Action action, string icon)
    {
        var button = new Button { Text = title + "\n" + detail, CustomMinimumSize = new Vector2(1150, 88),
            Alignment = HorizontalAlignment.Left, TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis,
            TooltipText = title + "\n" + detail, Disabled = disabled || _profile.ActiveEncounter is not null };
        _frameXmlUi?.Apply(button); button.AddThemeFontSizeOverride("font_size", 16);
        ItemIcon(button, icon); button.AddThemeConstantOverride("icon_max_width", 64); button.Pressed += action; rows.AddChild(button);
    }
    private void BuildJourneyRows(VBoxContainer rows)
    {
        JourneyHeading(rows, SummonerCaption() + " • Earn XP from battle victories");
        int level = SummonerJourney.Level(_profile, _content);
        foreach (int target in SummonerJourney.MilestoneLevels.OrderBy(x => _profile.Journey?.ClaimedLevels.Contains(x) == true))
        {
            bool claimed = _profile.Journey?.ClaimedLevels.Contains(target) == true;
            var reward = SummonerJourney.LevelReward(target);
            JourneyRow(rows, $"Summoner level {target} • {(claimed ? "CLAIMED" : level >= target ? "CLAIM REWARD" : $"Reach level {target}")}", RewardCaption(reward),
                claimed || level < target, () => ProfileAction(() => SummonerJourney.ClaimLevel(_profile, _content, target), $"Summoner level {target} rewards claimed. Gear packs are in Supply Packs."), "mystical-scroll");
        }
        JourneyHeading(rows, "SCENARIO COMPLETION • One reward for each zone and difficulty");
        var rewards = _content.Zones.Values.Where(x => x.Enabled).OrderBy(x => x.ProgressionTier).ThenBy(x => x.DisplayName)
            .SelectMany(z => Enum.GetValues<GameDifficulty>().Where(d => _content.Difficulty(d).Enabled).Select(d => (Zone: z, Difficulty: d)))
            .OrderBy(x => SummonerJourney.Claimed(_profile, x.Zone.Id, x.Difficulty) ? 2 : SummonerJourney.Complete(_profile, x.Zone, x.Difficulty) ? 0 : 1);
        foreach (var entry in rewards)
        {
            var zone = entry.Zone; var difficulty = entry.Difficulty;
            bool claimed = SummonerJourney.Claimed(_profile, zone.Id, difficulty), complete = SummonerJourney.Complete(_profile, zone, difficulty);
            int cleared = zone.Stages.Count(s => _profile.ClearedStages.Contains(new ClearedStage(zone.Id, difficulty, s.Number)));
            JourneyRow(rows, $"{zone.DisplayName} • {difficulty} • {(claimed ? "CLAIMED" : complete ? "CLAIM REWARD" : $"{cleared}/{zone.Stages.Count} stages")}",
                RewardCaption(SummonerJourney.ZoneReward(zone, difficulty)), claimed || !complete,
                () => ProfileAction(() => SummonerJourney.ClaimZone(_profile, _content, zone.Id, difficulty), "Scenario rewards claimed. Gear packs are in Supply Packs."), "mystical-scroll");
        }
        JourneyHeading(rows, "COLLECTION & ACTIVITY MILESTONES");
    }
    private void BuildScenarioReward(ZoneDefinition zone)
    {
        bool claimed = SummonerJourney.Claimed(_profile, zone.Id, _difficulty), complete = SummonerJourney.Complete(_profile, zone, _difficulty);
        int cleared = zone.Stages.Count(s => _profile.ClearedStages.Contains(new ClearedStage(zone.Id, _difficulty, s.Number)));
        var reward = SummonerJourney.ZoneReward(zone, _difficulty);
        var button = AddButton(claimed ? "ZONE REWARD CLAIMED" : complete ? "CLAIM ZONE REWARD" : $"ZONE REWARD • {cleared}/{zone.Stages.Count}",
            new Rect2(962, 541, 282, 42), () => ProfileAction(() => SummonerJourney.ClaimZone(_profile, _content, zone.Id, _difficulty), "Zone reward claimed. Open gear packs in the shop."), disabled: claimed || !complete);
        button.AddThemeFontSizeOverride("font_size", 14); button.TooltipText = RewardCaption(reward);
        AddLabel($"{reward.Materials["mystical-scroll"]} Mystical Scroll(s) + gear pack\n{reward.Gold:N0} gold + {reward.Materials["aether-shard"]} Aether Shards", new Rect2(962, 584, 282, 36), 12, Gold);
    }
    private void BuildSupplyCards(VBoxContainer rows)
    {
        JourneyHeading(rows, "UNLIMITED GOLD PACKS • Basic supplies; rotating offers give better value");
        var cards = new GridContainer { Columns = 3 };
        cards.AddThemeConstantOverride("h_separation", 14); cards.AddThemeConstantOverride("v_separation", 14); rows.AddChild(cards);
        foreach (var offer in SupplyPacks.Offers)
        {
            string contents = offer.Id == "worn-equipment" ? "3 gear • 1–2★ Common / Uncommon" : string.Join(" + ", offer.Materials.Select(x => $"{x.Value} {SupplyPacks.MaterialName(x.Key)}"));
            var card = new Button { Text = $"{offer.Name}\n{contents}\n{offer.Gold:N0} gold • UNLIMITED", TooltipText = contents,
                CustomMinimumSize = new Vector2(372, 148), Alignment = HorizontalAlignment.Left, TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis,
                Disabled = _profile.Gold < offer.Gold || _profile.ActiveEncounter is not null };
            _frameXmlUi?.Apply(card); card.AddThemeFontSizeOverride("font_size", 15);
            ItemIcon(card, offer.Id == "worn-equipment" ? "worn-gear-pack" : offer.Materials.Keys.First()); card.AddThemeConstantOverride("icon_max_width", 64);
            card.Pressed += () => ProfileAction(() => SupplyPacks.Buy(_profile, _content, offer.Id), $"Purchased {offer.Name}."); cards.AddChild(card);
        }
        JourneyHeading(rows, "YOUR GEAR PACKS • Rewards wait here until you have three free gear slots");
        foreach (var pack in SupplyPacks.Gear)
        {
            long owned = _profile.Materials.GetValueOrDefault(pack.Id);
            JourneyRow(rows, $"OPEN {pack.Name.ToUpperInvariant()} • Owned {owned}", $"{pack.Count} gear • {pack.MinStars}–{pack.MaxStars}★ • {pack.MinQuality}–{pack.MaxQuality} • Unlocked patterns only",
                owned == 0 || _profile.Inventory.Count > _content.AlphaRules.Limits.GearItems - pack.Count, () =>
                {
                    var before = _profile.Inventory.Select(x => x.Id).ToHashSet();
                    ProfileAction(() => SupplyPacks.Open(_profile, _content, pack.Id), $"Opened {pack.Name}.");
                    var added = _profile.Inventory.Where(x => !before.Contains(x.Id)).ToArray();
                    if (added.Length > 0) ShowOpenedGearPack(added);
                }, pack.Id);
        }
        JourneyRow(rows, "GOLD MERCHANT", "Buy individual materials and scrolls", false, BuildMaterialMerchant, "gold");
    }
    private void ShowOpenedGearPack(IReadOnlyList<ItemInstance> items)
    {
        ClearOverlay();
        AddPanel(new Rect2(80, 140, 1120, 460), new Color("#171c25f5"), Gold, 2, 12);
        AddLabel("GEAR PACK OPENED", new Rect2(110, 160, 1060, 42), 30, Gold, align: HorizontalAlignment.Center);
        for (int i = 0; i < items.Count; i++)
        {
            var item = items[i]; float x = 112 + i * 350;
            AddItemArtwork(item.DefinitionId, new Rect2(x + 105, 230, 112, 112));
            var detail = AddLabel($"{_content.Items[item.DefinitionId].DisplayName}\n{Stars(item.Stars)} • {item.Quality}\n{SupplyPacks.MaterialName(item.SetId ?? "")}", new Rect2(x, 366, 326, 94), 19, Parchment, align: HorizontalAlignment.Center);
            detail.SetMeta("item_icon", true); // The large artwork above already identifies this reward.
        }
        AddButton("CONTINUE", new Rect2(460, 510, 360, 50), () => ShowView(GameView.Services));
    }
}
