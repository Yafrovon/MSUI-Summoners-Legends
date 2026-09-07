using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0;

public partial class GameApp
{
    private void RevealSummon(Func<PlayerProfile> action, Action? again = null, Func<bool>? canAgain = null, string? cost = null, Func<string>? repeatInfo = null, string repeatText = "SUMMON AGAIN", string? scrollMaterial = null)
    {
        try
        {
            var previous = _profile.Summons.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);
            PlayerProfile candidate = action();
            OwnedSummon received = candidate.Summons.Single(x => !previous.Contains(x.Id));
            CommitProfile(candidate); // Persist the draw before its presentation; closing cannot reroll it.
            _selectedSummon = _profile.Summons.ToList().FindIndex(x => x.Id == received.Id);
            ClearOverlay(); _view = GameView.Shrine; _canvas.WorldActive = WorldActive; _canvas.View = GameView.Shrine;
            CombatUnitTemplate unit = ProfileActions.Unit(_profile, _content, received.Id);
            if (WorldActive && _world!.TravelTo(_content.Zone(_profile.HomeZoneId), DefaultPacksRoot()))
            {
                _world.SetRoster([unit]); _world.ShowSummonReveal(0, DefaultPacksRoot());
                var definition = OwnedSummonRules.Definition(_content, received.MemberId);
                bool lightning = SummonCelebration.HasLightning(definition.Member.NaturalGrade ?? definition.Family.NaturalGrade, scrollMaterial);
                _world.PlaySummonRitual(_content.SpellPresentation.Variants.FirstOrDefault(x => x.MemberId == received.MemberId), lightning);
            }
            AddPanel(new Rect2(330, 100, 620, 105), new Color("#171c25d9"), Gold, 2, 12);
            AddLabel("THE RIFT ANSWERS", new Rect2(350, 112, 580, 42), 28, Gold, align: HorizontalAlignment.Center);
            AddLabel(Stars(received.CurrentGrade), new Rect2(350, 154, 580, 34), 25, GameCanvas.ElementColor(unit.Element), align: HorizontalAlignment.Center);
            AddPanel(new Rect2(220, 490, 840, 206), new Color("#171c25e8"), Gold, 2, 12);
            AddLabel(unit.DisplayName + " • " + unit.Element, new Rect2(260, 509, 760, 38), 27, Parchment, align: HorizontalAlignment.Center);
            FamilyMember member = OwnedSummonRules.Definition(_content, received.MemberId).Member;
            AddLabel($"Awakens as {member.AwakenedName}" + (received.Location == SummonLocation.Shrine ? " · Safe in shrine holding" : ""),
                new Rect2(260, 548, 760, 30), 17, Muted, align: HorizontalAlignment.Center);
            if (again is not null)
            {
                AddLabel((cost ?? "") + "\n" + (repeatInfo?.Invoke() ?? ""), new Rect2(240, 588, 800, 42), 14, Muted, align: HorizontalAlignment.Center);
                var repeat = AddButton(repeatText, new Rect2(240, 633, 310, 44), again, accent: true, disabled: true);
                EnableRepeatAfterRitual(repeat, canAgain);
                AddButton("INSPECT", new Rect2(565, 633, 215, 44), () => ShowView(GameView.Gear));
                AddButton("SHRINE", new Rect2(795, 633, 245, 44), () => ShowView(GameView.Shrine));
            }
            else
            {
                AddButton("INSPECT SUMMON", new Rect2(240, 633, 390, 44), () => ShowView(GameView.Gear), accent: true);
                AddButton("RETURN TO SHRINE", new Rect2(650, 633, 390, 44), () => ShowView(GameView.Shrine));
            }
        }
        catch (Exception error) when (error is IOException or InvalidDataException or InvalidOperationException or UnauthorizedAccessException or OverflowException)
        { _profileMessage = error.Message; ShowView(GameView.Shrine); }
    }
    private async void EnableRepeatAfterRitual(Button button, Func<bool>? canAgain)
    {
        await ToSignal(GetTree().CreateTimer(1.65), SceneTreeTimer.SignalName.Timeout);
        if (GodotObject.IsInstanceValid(button) && button.IsInsideTree())
            button.Disabled = canAgain?.Invoke() != true;
    }

    private void RevealPoolSummon(string poolId)
    {
        SummonPool pool = _content.SummoningRules.Pools.Single(x => x.Id == poolId);
        RevealSummon(() => SummoningActions.Summon(_profile, _content, pool.Id).Profile,
            () => RevealPoolSummon(poolId),
            () => pool.Enabled && RepeatBlock(pool.GoldCost, pool.MaterialId, 1) is null,
            $"{pool.DisplayName} • {pool.GoldCost:N0} gold + 1 scroll",
            () => RepeatResources(pool.GoldCost, pool.MaterialId, 1, "scrolls"), scrollMaterial: pool.MaterialId);
    }

    private string? RepeatBlock(long gold, string material, long count, bool needsWeapon = true)
    {
        if (_profile.Gold < gold) return "Not enough gold";
        if (_profile.Materials.GetValueOrDefault(material) < count) return "Not enough materials";
        if (needsWeapon && _profile.Inventory.Count >= _content.AlphaRules.Limits.GearItems &&
            _profile.Summons.Count(x => x.Location == SummonLocation.Active) < _content.AlphaRules.Limits.ActiveSummons)
            return "Free a gear slot for the next starting weapon";
        return null;
    }
    private string RepeatResources(long gold, string material, long count, string label, bool needsWeapon = true)
    {
        string remaining = $"Remaining: {_profile.Gold:N0} gold • {_profile.Materials.GetValueOrDefault(material):N0} {label}";
        return remaining + (RepeatBlock(gold, material, count, needsWeapon) is { } reason ? " — " + reason : "");
    }
    private void RevealPieceSummon(string memberId)
    {
        var (family, member) = OwnedSummonRules.Definition(_content, memberId);
        int cost = _content.Training.PiecesByNaturalGrade[(member.NaturalGrade ?? family.NaturalGrade) - 1];
        string material = "pieces-" + memberId;
        RevealSummon(() => SummonTraining.SummonPieces(_profile, _content, memberId), () => RevealPieceSummon(memberId),
            () => RepeatBlock(0, material, cost, family.StartingWeaponId is not null) is null,
            $"{member.DisplayName} • {cost} pieces", () => RepeatResources(0, material, cost, "pieces", family.StartingWeaponId is not null));
    }
    private string? FusionRepeatBlock(FusionRecipe recipe)
    {
        if (_profile.Gold < recipe.GoldCost) return "Not enough gold";
        if (_profile.Inventory.Count >= _content.AlphaRules.Limits.GearItems &&
            OwnedSummonRules.Definition(_content, recipe.ResultMemberId).Family.StartingWeaponId is not null)
            return "Free a gear slot for the next starting weapon";
        var used = new HashSet<string>();
        bool Match(int i)
        {
            if (i == recipe.Ingredients.Count) return true;
            var need = recipe.Ingredients[i];
            foreach (var owned in _profile.Summons.Where(x => !used.Contains(x.Id) && x.MemberId == need.MemberId && x.CurrentGrade >= need.Grade &&
                x.Level >= need.Level && (!need.Awakened || x.Awakened) && SummonTraining.Consumable(_profile, x, "")))
            { used.Add(owned.Id); if (Match(i + 1)) return true; used.Remove(owned.Id); }
            return false;
        }
        return Match(0) ? null : "Prepare another set of eligible ingredients";
    }

}
