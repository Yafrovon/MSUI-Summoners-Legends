using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0;

public partial class GameApp
{
    private readonly HashSet<string> _trainingFodder = new(StringComparer.Ordinal);
    private string _trainingQuery = "";
    private int _trainingPage;

    private void BuildPowerUpOverlay()
    {
        ClearOverlay(); BuildTopNavigation();
        OwnedSummon target = SelectedOwned;
        AddPanel(new Rect2(60, 100, 1160, 580), new Color("#171c25fa"), Gold, 2, 12);
        AddLabel($"TRAIN • {ProfileActions.Unit(_profile, _content, target.Id).DisplayName}", new Rect2(90, 122, 1080, 38), 24, Gold);
        AddLabel("Fodder grants EXP. Same-family duplicates also raise a random unfinished skill.\nProtected and team summons cannot be consumed. Their equipment returns to the backpack.", new Rect2(90, 174, 1080, 56), 16, Muted);
        _trainingFodder.RemoveWhere(id => !_profile.Summons.Any(x => x.Id == id && SummonTraining.Consumable(_profile, x, target.Id)));
        var search = new LineEdit { Position = new Vector2(90, 242), Size = new Vector2(550, 34), Text = _trainingQuery, PlaceholderText = "Search fodder + Enter" };
        AddOverlay(search); search.TextSubmitted += value => { _trainingQuery = value; _trainingPage = 0; BuildPowerUpOverlay(); };
        var candidates = _profile.Summons.Where(x => SummonTraining.Consumable(_profile, x, target.Id)).Select(x =>
        {
            var member = OwnedSummonRules.Definition(_content, x.MemberId).Member;
            return (Owned: x, Name: x.Awakened ? member.AwakenedName : member.DisplayName);
        }).Where(x => x.Name.Contains(_trainingQuery, StringComparison.OrdinalIgnoreCase)).ToArray();
        int pages = Math.Max(1, (candidates.Length + CollectionPageSize - 1) / CollectionPageSize);
        _trainingPage = Math.Clamp(_trainingPage, 0, pages - 1);
        AddButton("<", new Rect2(90, 569, 65, 30), () => { _trainingPage--; BuildPowerUpOverlay(); }, disabled: _trainingPage == 0);
        AddLabel($"Page {_trainingPage + 1}/{pages} • {candidates.Length} available", new Rect2(167, 569, 393, 30), 14, Muted);
        AddButton(">", new Rect2(575, 569, 65, 30), () => { _trainingPage++; BuildPowerUpOverlay(); }, disabled: _trainingPage + 1 >= pages);
        var scroll = new DragScrollContainer { Position = new Vector2(90, 284), Size = new Vector2(550, 275), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        var rows = new VBoxContainer { CustomMinimumSize = new Vector2(530, 0) }; scroll.AddChild(rows); AddOverlay(scroll);
        foreach (var candidate in candidates.Skip(_trainingPage * CollectionPageSize).Take(CollectionPageSize))
        {
            OwnedSummon fodder = candidate.Owned;
            var row = new CheckButton { Text = $"{candidate.Name} • {fodder.CurrentGrade}★ Lv {fodder.Level}", ButtonPressed = _trainingFodder.Contains(fodder.Id),
                CustomMinimumSize = new Vector2(530, 44), TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis };
            row.AddThemeFontSizeOverride("font_size", 17);
            row.Toggled += active => { if (active) _trainingFodder.Add(fodder.Id); else _trainingFodder.Remove(fodder.Id); }; rows.AddChild(row);
        }
        SkillKit kit = SummonTraining.Kit(_content, target);
        string Growth(SkillGrowthStep step) => string.Join(" • ", new[] {
            step.DamagePercent > 0 ? $"Damage +{step.DamagePercent}%" : null,
            step.RecoveryPercent > 0 ? $"Healing +{step.RecoveryPercent}%" : null,
            step.EffectChance > 0 ? $"Effect chance +{step.EffectChance}%" : null,
            step.CooldownReduction > 0 ? $"Cooldown -{step.CooldownReduction} turn" : null }.Where(x => x is not null));
        var skillScroll = new DragScrollContainer { Position = new Vector2(680,242), Size = new Vector2(470,282), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        var skillRows = new VBoxContainer { CustomMinimumSize = new Vector2(442,0) }; skillScroll.AddChild(skillRows); AddOverlay(skillScroll);
        foreach (SkillDefinition skill in kit.Skills)
        {
            var track = _content.Training.Skills[skill.Id]; int level = target.SkillLevels.GetValueOrDefault(skill.Id,1);
            var label = new Label { Text = $"{skill.DisplayName} • Lv {level}/{track.Count+1} • CD {skill.CooldownTurns}\n" +
                string.Join("\n", track.Select((step,i) => $"{(i+2<=level ? "✓" : "○")} Lv {i+2}: {Growth(step)}")), CustomMinimumSize = new Vector2(442,0) };
            label.AddThemeFontSizeOverride("font_size",15); skillRows.AddChild(label);
        }
        AddButton($"TRAINING TOME • {_profile.Materials.GetValueOrDefault("training-tome")} OWNED", new Rect2(680, 539, 470, 40), () => ProfileAction(() => SummonTraining.TrainWithTome(_profile, _content, target.Id), "Skill improved."), disabled: target.Location == SummonLocation.Shrine || _profile.Materials.GetValueOrDefault("training-tome") < 1);
        AddButton("FEED SELECTED", new Rect2(90, 613, 550, 42), () => ProfileAction(() => SummonTraining.Feed(_profile, _content, target.Id, _trainingFodder.ToArray()), "Power-up complete."), disabled: target.Location == SummonLocation.Shrine);
        AddButton("BACK TO SHRINE", new Rect2(680, 613, 470, 42), () => ShowView(GameView.Shrine));
    }

    private void BuildFusionOverlay()
    {
        ClearOverlay(); BuildTopNavigation();
        AddPanel(new Rect2(60, 100, 1160, 580), new Color("#171c25fa"), Gold, 2, 12);
        AddLabel("BINDING RITUALS & SUMMON PIECES", new Rect2(90, 122, 1080, 38), 24, Gold);
        int y = 182;
        foreach (FusionRecipe recipe in _content.Training.Fusions)
        {
            AddLabel($"{recipe.DisplayName} • {recipe.GoldCost} gold", new Rect2(90, y, 1040, 30), 20, Parchment);
            var selectors = new List<(OptionButton Control, OwnedSummon[] Candidates)>();
            int iy = y + 39;
            foreach (FusionIngredient ingredient in recipe.Ingredients)
            {
                string memberName = OwnedSummonRules.Definition(_content, ingredient.MemberId).Member.DisplayName;
                OwnedSummon[] candidates = _profile.Summons.Where(x => x.MemberId == ingredient.MemberId && x.CurrentGrade >= ingredient.Grade && x.Level >= ingredient.Level &&
                    (!ingredient.Awakened || x.Awakened) && SummonTraining.Consumable(_profile, x, "")).ToArray();
                AddLabel($"{memberName} • {ingredient.Grade}★ Lv {ingredient.Level}" + (ingredient.Awakened ? " awakened" : ""), new Rect2(90, iy, 540, 32), 14, Muted);
                OptionButton selector = GearOption(new Rect2(650, iy, 500, 32), new[] { "Choose owned ingredient" }.Concat(candidates.Select(x => $"Lv {x.Level} {Stars(x.CurrentGrade)} • {x.Id}")));
                selectors.Add((selector, candidates)); iy += 42;
            }
            AddButton("COMPLETE RITUAL", new Rect2(90, iy + 7, 1060, 38), () => RevealSummon(() =>
            {
                if (selectors.Any(x => x.Control.Selected == 0)) throw new InvalidOperationException("Choose every required ingredient.");
                return SummonTraining.Fuse(_profile, _content, recipe.Id, selectors.Select(x => x.Candidates[x.Control.Selected - 1].Id).ToArray());
            }, BuildFusionOverlay, () => FusionRepeatBlock(recipe) is null,
                $"{recipe.DisplayName} • {recipe.GoldCost:N0} gold",
                () => $"Remaining: {_profile.Gold:N0} gold — " + (FusionRepeatBlock(recipe) ?? "Choose your next ingredients"), "FUSE AGAIN"));
            y = iy + 66;
        }
        FamilyMember[] members = _content.Families.Values.SelectMany(x => x.Members).OrderBy(x => x.DisplayName).ToArray();
        var pieces = GearOption(new Rect2(90, 470, 750, 38), members.Select(member =>
        {
            var definition = OwnedSummonRules.Definition(_content, member.Id);
            int cost = _content.Training.PiecesByNaturalGrade[(member.NaturalGrade ?? definition.Family.NaturalGrade) - 1];
            return $"{member.DisplayName} • {_profile.Materials.GetValueOrDefault("pieces-" + member.Id)}/{cost} pieces";
        }));
        for (int i = 0; i < members.Length; i++) if (_spellIcons?.Item("pieces-" + members[i].Id) is { } icon) pieces.SetItemIcon(i, icon);
        AddButton("SUMMON PIECES", new Rect2(860, 470, 290, 38), () => RevealPieceSummon(members[pieces.Selected].Id));
        AddLabel("Rituals and pieces do not change random-summoning pity.\nConsumed units' equipment returns to the backpack.", new Rect2(90, 531, 1060, 55), 16, Muted);
        AddButton("BACK TO SHRINE", new Rect2(90, 613, 1060, 42), () => ShowView(GameView.Shrine));
    }
}
