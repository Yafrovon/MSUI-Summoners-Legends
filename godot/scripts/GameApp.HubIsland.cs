using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0;

public partial class GameApp
{
    private void OpenHourlyMarket()
    {
        _accountTab = 2; _shopMode = 2; _shopScroll = 0; ShowView(GameView.Services);
    }

    private void BuildHubIsland()
    {
        AddButton("GRAPHICS", new Rect2(1090, 126, 166, 42), OpenGraphicsOptions);
        AddButton("AUDIO", new Rect2(1090, 178, 166, 42), OpenAudioOptions);
        if (WorldActive) _world!.ShowRefuge(_content, _profile, DefaultPacksRoot());
        AddPanel(new Rect2(22, 20, 288, 78), new Color("#171c25dc"), Gold, 1, 12);
        var journey = AddButton(SummonerCaption(), new Rect2(28, 26, 276, 36), OpenJourney);
        journey.AddThemeFontSizeOverride("font_size", 12); journey.TooltipText = "Summoner level, scenario rewards and milestones";
        AddLabel($"{_profile.Summons.Count} summons  •  {_profile.ClearedStages.Count} victories", new Rect2(38, 58, 250, 26), 16, Parchment);
        var homes = _content.Zones.Values.Where(x => x.Enabled && x.IsHome).ToArray();
        var home = GearOption(new Rect2(22, 108, 288, 38), homes.Select(x => x.DisplayName), Math.Max(0, Array.FindIndex(homes, x => x.Id == _profile.HomeZoneId)));
        home.ItemSelected += i => ProfileAction(() => HomeActions.Travel(_profile, _content, homes[(int)i].Id), "Arrived at your refuge.");
        AddPanel(new Rect2(1000, 20, 258, 92), new Color("#171c25d9"), Gold, 1, 12);
        AddResources(new Rect2(1014, 28, 230, 34), [("gold", $"{_profile.Gold:N0}")], 19);
        AddResources(new Rect2(1014, 69, 230, 34), [("aether-shard", $"{_profile.Materials.GetValueOrDefault("aether-shard"):N0}")], 19);
        CombatUnitTemplate summon = ProfileActions.Unit(_profile, _content, SelectedOwned.Id);
        AddPanel(new Rect2(22, 615, 285, 82), new Color("#171c25d9"), Gold, 1, 12);
        AddLabel(summon.DisplayName, new Rect2(38, 625, 255, 30), 19, Parchment, bold: true);
        AddLabel($"{Stars(SelectedOwned.CurrentGrade)}  {summon.Element}  •  Lv {SelectedOwned.Level}", new Rect2(38, 660, 255, 24), 15, GameCanvas.ElementColor(summon.Element));
        (string Name, string Icon, Action Open)[] dock = [
            ("BATTLE", "fire-scroll", () => ShowView(GameView.Campaign)),
            ("MONSTERS", "training-tome", () => ShowView(GameView.Gear)),
            ("SUMMON", "mystical-scroll", () => ShowView(GameView.Shrine)),
            ("ACTIVITIES", "light-dark-scroll", () => ShowView(GameView.Activities)),
            ("SHOP", "gold", OpenHourlyMarket)];
        for (int i = 0; i < dock.Length; i++)
        {
            var entry = dock[i];
            var button = AddButton(entry.Name, new Rect2(398 + i * 172, 618, 160, 76), entry.Open, accent: true);
            ItemIcon(button, entry.Icon); button.AddThemeConstantOverride("icon_max_width", 40);
        }
        AddLabel(WorldActive ? "Tap a building to use its service" : _world?.StatusText ?? "World unavailable", new Rect2(370, 24, 540, 28), 14, Parchment, align: HorizontalAlignment.Center);
    }

    private void BuildHourlyCards(VBoxContainer rows, ScrollContainer scroll, DateTimeOffset now)
    {
        var cards = new GridContainer { Columns = 3 };
        cards.AddThemeConstantOverride("h_separation", 14); cards.AddThemeConstantOverride("v_separation", 14); rows.AddChild(cards);
        foreach (var offer in HourlyMarket.Offers(_profile, _content, now))
        {
            bool sold = HourlyMarket.Sold(_profile, offer, now);
            bool unlocked = HourlyMarket.Unlocked(_profile, _content, offer);
            string grade = offer.Item is { } item ? $"{Stars(item.Stars)} {item.Quality}\n" : "";
            var button = new Button { Text = $"{offer.Name}\n{grade}{offer.GoldCost:N0} gold  •  {(sold ? "SOLD OUT" : unlocked ? "1 left" : "LOCKED")}",
                CustomMinimumSize = new Vector2(372, 142), Alignment = HorizontalAlignment.Left, TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis, TooltipText = offer.Name + (unlocked ? "" : " — unlock this pattern through campaign or dungeon progression"),
                Disabled = sold || !unlocked || _profile.Gold < offer.GoldCost || _profile.ActiveEncounter is not null };
            _frameXmlUi?.Apply(button); button.AddThemeFontSizeOverride("font_size", 16);
            ItemIcon(button, offer.Material ?? offer.Item!.DefinitionId); button.AddThemeConstantOverride("icon_max_width", 72);
            long period = HourlyMarket.Period(now);
            button.Pressed += () => { _shopScroll = scroll.ScrollVertical; ProfileAction(() => HourlyMarket.Buy(_profile, _content, offer.Id, period, DateTimeOffset.UtcNow), $"Purchased {offer.Name}."); };
            cards.AddChild(button);
        }
    }
}
