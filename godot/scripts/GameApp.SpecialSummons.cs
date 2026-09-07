using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0;

public partial class GameApp
{
    private int _exclusiveAlternative;
    private void SpecialSummonAction(Func<PlayerProfile> action, string message)
    { ProfileAction(action, message); BuildSpecialSummons(); }

    private void BuildSpecialSummons()
    {
        ClearOverlay(); BuildTopNavigation();
        AddPanel(new Rect2(30, 98, 1220, 586), new Color("#171c25f5"), Gold, 1, 12);
        AddLabel("DIVINATION / EXCLUSIVE SUMMONS", new Rect2(55, 115, 970, 40), 26, Gold);
        AddButton("BACK", new Rect2(1090, 117, 135, 36), () => ShowView(GameView.Shrine));
        SelectionSummonRules rules = _content.SelectionSummoning;
        if (_profile.PendingSummonChoice is { } pending)
        {
            AddLabel("Choose one summon. Your revealed choices are saved; the others will be discarded.", new Rect2(55, 172, 1170, 42), 19, Parchment);
            for (int i = 0; i < pending.Members.Count; i++)
            {
                int index = i;
                var (family, member) = OwnedSummonRules.Definition(_content, pending.Members[i]);
                AddButton($"{member.DisplayName}\n{member.NaturalGrade ?? family.NaturalGrade}★ • {member.Element}\nAwakens as {member.AwakenedName}", new Rect2(55 + i % 2 * 593, 232 + i / 2 * 80, 575, 68),
                    () => RevealSummon(() => SelectionSummoning.Choose(_profile, _content, index),
                        () => SpecialSummonAction(() => SelectionSummoning.BeginChoice(_profile, _content), "Choose a revealed summon."),
                        () => RepeatBlock(rules.ChoiceGoldCost, rules.ChoiceMaterial, 1) is null,
                        $"Divination • {rules.ChoiceGoldCost:N0} gold + 1 scroll",
                        () => RepeatResources(rules.ChoiceGoldCost, rules.ChoiceMaterial, 1, "scrolls")), accent: true);
            }
            return;
        }
        SummonPool sourcePool = _content.SummoningRules.Pools.Single(x => x.Id == rules.SourcePool);
        string sourceOdds = string.Join(" / ", sourcePool.Grades.Select(x => $"{x.Grade}★ {100.0 * x.Weight / sourcePool.Grades.Sum(g => g.Weight):0.##}%"));
        AddLabel($"DIVINATION • {_profile.Materials.GetValueOrDefault(rules.ChoiceMaterial)} scrolls\nReveal {rules.ChoiceCount} draws and keep one. {sourceOdds} per draw.\nNo duplicate protection. Divination does not advance ordinary pity.", new Rect2(55, 173, 1170, 75), 17, Parchment);
        AddButton($"REVEAL CHOICES • {rules.ChoiceGoldCost:N0} GOLD + 1 SCROLL", new Rect2(55, 258, 1170, 40),
            () => SpecialSummonAction(() => SelectionSummoning.BeginChoice(_profile, _content), "Choose a revealed summon."), disabled: _profile.Gold < rules.ChoiceGoldCost || _profile.Materials.GetValueOrDefault(rules.ChoiceMaterial) < 1);
        DateTimeOffset now = DateTimeOffset.UtcNow;
        ExclusiveRotation rotation = SelectionSummoning.Rotation(_content, now, _exclusiveAlternative);
        AddLabel($"EXCLUSIVE • {rotation.Week} • {_profile.Materials.GetValueOrDefault(rules.ExclusiveMaterial)} stones\nUses ordinary 3–5★ odds and shares ordinary hard pity. Only the listed members can appear.", new Rect2(55, 323, 900, 54), 17, Parchment);
        var choice = GearOption(new Rect2(1030, 332, 195, 38), Enumerable.Range(1, rules.RotationAlternatives).Select(x => $"Roster {x}"), _exclusiveAlternative);
        choice.ItemSelected += i => { _exclusiveAlternative = (int)i; BuildSpecialSummons(); };
        var scroll = new DragScrollContainer { Position = new Vector2(55, 392), Size = new Vector2(1170, 173), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        var rows = new VBoxContainer(); scroll.AddChild(rows); AddOverlay(scroll);
        foreach (string id in rotation.Members)
        {
            var (family, member) = OwnedSummonRules.Definition(_content, id);
            rows.AddChild(new Label { Text = $"{member.NaturalGrade ?? family.NaturalGrade}★ • {member.Element} • {member.DisplayName} → {member.AwakenedName}" });
        }
        AddLabel(_profileMessage ?? "Review this week's roster before spending stones.", new Rect2(55, 574, 1170, 26), 14, Muted);
        AddButton($"EXCLUSIVE SUMMON • {rules.ExclusiveStoneCost} STONES + {rules.ExclusiveGoldCost:N0} GOLD", new Rect2(55, 615, 1170, 43),
            () => RevealExclusiveSummon(rotation.Week, _exclusiveAlternative), accent: true,
            disabled: _profile.Gold < rules.ExclusiveGoldCost || _profile.Materials.GetValueOrDefault(rules.ExclusiveMaterial) < rules.ExclusiveStoneCost);
    }
    private void RevealExclusiveSummon(string week, int alternative)
    {
        var rules = _content.SelectionSummoning;
        RevealSummon(() => SelectionSummoning.Exclusive(_profile, _content, week, alternative, DateTimeOffset.UtcNow).Profile,
            () => RevealExclusiveSummon(week, alternative),
            () => ActivityService.Week(DateTimeOffset.UtcNow) == week && RepeatBlock(rules.ExclusiveGoldCost, rules.ExclusiveMaterial, rules.ExclusiveStoneCost) is null,
            $"Exclusive • {rules.ExclusiveGoldCost:N0} gold + {rules.ExclusiveStoneCost} stones",
            () => ActivityService.Week(DateTimeOffset.UtcNow) != week ? "Weekly roster changed — review the new roster" : RepeatResources(rules.ExclusiveGoldCost, rules.ExclusiveMaterial, rules.ExclusiveStoneCost, "stones"));
    }

}
