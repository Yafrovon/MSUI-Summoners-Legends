using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0;

public partial class GameApp
{
    private int _accountTab;
    private int _shopMode;
    private int _shopScroll;
    private void BuildAccountServices()
    {
        AddPanel(new Rect2(28, 96, 1224, 585), new Color("#171c25ef"), Gold, 1, 12);
        AddLabel("REFUGE SERVICES", new Rect2(50, 112, 530, 40), 29, Gold);
        AddResources(new Rect2(580,120,650,28), [("gold", $"{_profile.Gold:N0} gold"), ("glory", $"{_profile.Materials.GetValueOrDefault("glory")} glory"), ("aether-shard", $"{_profile.Materials.GetValueOrDefault("aether-shard")} Aether Shards")],14);
        string[] tabs = ["REFUGE UPGRADES", "MILESTONES", "VENDORS"];
        for (int i = 0; i < tabs.Length; i++) { int index = i; AddButton(tabs[i], new Rect2(50 + i * 394, 171, 380, 42), () => { _accountTab = index; ShowView(GameView.Services); }, accent: i == _accountTab); }
        AddLabel(_profileMessage ?? (_accountTab == 0 ? "Permanent bonuses apply to all owned summons, including your private raid party." : _accountTab == 1 ? "Earn one-time rewards as your collection and campaign progress." : "Earn Aether Shards from victories across campaign, dungeons, arena and raids. Harder battles award more."), new Rect2(50, 225, 1180, 45), 15, Muted);
        var scroll = new DragScrollContainer { Position = new Vector2(50, 280), Size = new Vector2(1180, 365), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        var rows = new VBoxContainer { CustomMinimumSize = new Vector2(1150, 0) }; scroll.AddChild(rows); AddOverlay(scroll);
        if (_accountTab == 0)
        {
            foreach (AccountUpgrade upgrade in _content.AccountRules.Upgrades)
            {
                int level = _profile.Account.UpgradeLevels.GetValueOrDefault(upgrade.Id);
                bool max = level == upgrade.Costs.Count;
                string cost = max ? "Complete" : $"Next level: {upgrade.Costs[level]} {upgrade.Currency}";
                ServiceRow(rows, $"{upgrade.Name} • Lv {level}/{upgrade.Costs.Count} • +{level * upgrade.PercentPerLevel}% {System.Text.RegularExpressions.Regex.Replace(upgrade.Stat.ToString().Replace("Percent", ""), "([a-z])([A-Z])", "$1 $2")}\n{cost}",
                    max || AccountServices.Balance(_profile, upgrade.Currency) < upgrade.Costs[level],
                    () => ProfileAction(() => AccountServices.Upgrade(_profile, _content, upgrade.Id), $"{upgrade.Name} upgraded."));
            }
        }
        else if (_accountTab == 1)
        {
            BuildJourneyRows(rows);
            foreach (AccountMilestone milestone in _content.AccountRules.Milestones.OrderBy(x => _profile.Account.ClaimedMilestones.Contains(x.Id)))
            {
                long progress = AccountServices.Progress(_profile, milestone);
                bool claimed = _profile.Account.ClaimedMilestones.Contains(milestone.Id);
                ServiceRow(rows, $"{milestone.Name} • {(claimed ? "Claimed" : $"{Math.Min(progress, milestone.Target):N0}/{milestone.Target:N0}")}\n{milestone.Reward.Gold:N0} gold • " + string.Join(" • ", milestone.Reward.Materials.Select(x => $"{x.Value} {x.Key}")),
                    claimed || progress < milestone.Target, () => ProfileAction(() => AccountServices.Claim(_profile, _content, milestone.Id), "Milestone reward claimed."), milestone.Reward.Materials.Keys.FirstOrDefault() ?? "gold");
            }
        }
        else
        {
            DateTimeOffset now = DateTimeOffset.UtcNow;
            AddButton("HOURLY SHOP", new Rect2(50,277,170,42), () => { _shopMode = 2; _shopScroll = 0; ShowView(GameView.Services); }, accent: _shopMode == 2);
            AddButton("DAILY MARKET", new Rect2(230,277,170,42), () => { _shopMode = 0; _shopScroll = 0; ShowView(GameView.Services); }, accent: _shopMode == 0);
            AddButton("WEEKLY CURIOS", new Rect2(410,277,175,42), () => { _shopMode = 1; _shopScroll = 0; ShowView(GameView.Services); }, accent: _shopMode == 1);
            AddButton("SUPPLY PACKS", new Rect2(595,277,185,42), () => { _shopMode = 3; _shopScroll = 0; ShowView(GameView.Services); }, accent: _shopMode == 3);
            var reset = (_shopMode == 2 ? HourlyMarket.ResetsAt(now) : AccountServices.ResetsAt(_content, _shopMode == 1, now)) - now;
            AddLabel(_shopMode == 3 ? "Always available • Gold only" : $"Restocks in {(int)reset.TotalDays}d {reset.Hours}h {reset.Minutes}m", new Rect2(802,282,420,30), 15, Gold);
            scroll.Position = new Vector2(50, 332); scroll.Size = new Vector2(1180, 314);
            scroll.SetDeferred(ScrollContainer.PropertyName.ScrollVertical, _shopScroll);
            if (_shopMode == 3) { BuildSupplyCards(rows); return; }
            if (_shopMode == 2) { BuildHourlyCards(rows, scroll, now); return; }
            var cards = new GridContainer { Columns = 3 };
            cards.AddThemeConstantOverride("h_separation", 14); cards.AddThemeConstantOverride("v_separation", 14); rows.AddChild(cards);
            foreach (VendorOffer offer in AccountServices.Offers(_content, now).Where(x => x.Weekly == (_shopMode == 1)).OrderBy(x => x.Vendor))
            {
                long period = AccountServices.OfferPeriod(_content, offer, now);
                int remaining = AccountServices.Remaining(_profile, _content, offer, now);
                string currency = offer.Currency == "aether-shard" ? "Aether Shards" : offer.Currency.Replace('-', ' ');
                string availability = remaining == 0 ? "SOLD OUT" : $"{remaining}/{offer.Stock} left";
                var card = new Button { Text = $"{offer.Name} ×{offer.Quantity}\n{offer.Cost:N0} {currency}\n{availability}  •  Owned {_profile.Materials.GetValueOrDefault(offer.Material)}",
                    CustomMinimumSize = new Vector2(372, 132), Alignment = HorizontalAlignment.Left,
                    Disabled = remaining == 0 || AccountServices.Balance(_profile, offer.Currency) < offer.Cost || _profile.ActiveEncounter is not null };
                _frameXmlUi?.Apply(card); card.AddThemeFontSizeOverride("font_size", 16);
                ItemIcon(card, offer.Material); card.AddThemeConstantOverride("icon_max_width", 72);
                card.Pressed += () => { _shopScroll = scroll.ScrollVertical; ProfileAction(() => AccountServices.Buy(_profile, _content, offer.Id, period, DateTimeOffset.UtcNow), $"Purchased {offer.Quantity} × {offer.Name}."); };
                cards.AddChild(card);
            }
        }
    }

    private void ServiceRow(VBoxContainer rows, string text, bool disabled, Action action, string? itemId = null)
    {
        var button = new Button { Text = text, Disabled = disabled || _profile.ActiveEncounter is not null, CustomMinimumSize = new Vector2(1150, 68), Alignment = HorizontalAlignment.Left };
        if (itemId is not null) ItemIcon(button, itemId);
        _frameXmlUi?.Apply(button); button.AddThemeFontSizeOverride("font_size", 16); button.Pressed += action; rows.AddChild(button);
    }
}
