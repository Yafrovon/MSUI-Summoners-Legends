using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0;

public partial class GameApp
{
    private void BuildAppearanceEditor(AppearanceReference? draft = null)
    {
        OwnedSummon owned = SelectedOwned;
        CombatUnitTemplate unit = ProfileActions.Unit(_profile, _content, owned.Id);
        PlayerAppearanceChoices? options = _content.PlayerAppearance.For(unit.Visual);
        if (options is null) return;
        draft ??= unit.Visual!.Appearance!;
        AppearanceReference choice = draft;
        ClearOverlay(); BuildTopNavigation();
        if (WorldActive)
        {
            _world!.SetRoster([unit with { Visual = unit.Visual! with { Appearance = choice } }]);
            _world.ShowMonster(0);
        }
        AddPanel(new Rect2(810, 104, 420, 545), new Color("#171c25ef"), new Color("#856a42"), 2, 12);
        AddLabel("APPEARANCE", new Rect2(836, 120, 360, 32), 23, Gold, bold: true);
        AddLabel($"{unit.DisplayName}\n{options.Race} • {options.Sex}", new Rect2(836, 160, 360, 52), 17, Parchment);
        void Picker(string name, int y, int[] values, int selected, Func<int, AppearanceReference> change)
        {
            AddLabel(name, new Rect2(836, y, 140, 30), 15, Muted);
            OptionButton picker = GearOption(new Rect2(990, y, 210, 32), values.Select((_, i) => $"{name} {i + 1}"), Array.IndexOf(values, selected));
            picker.ItemSelected += index => BuildAppearanceEditor(change(values[(int)index]));
        }
        Picker("Skin", 234, options.Skins.ToArray(), choice.SkinId!.Value, skin => choice with
        { SkinId = skin, FaceId = options.FacesBySkin[skin].Contains(choice.FaceId!.Value) ? choice.FaceId : options.FacesBySkin[skin][0] });
        Picker("Face", 282, options.FacesBySkin[choice.SkinId.Value], choice.FaceId!.Value, face => choice with { FaceId = face });
        Picker("Hair style", 330, options.ColorsByHairStyle.Keys.Order().ToArray(), choice.HairStyleId!.Value, hair => choice with
        { HairStyleId = hair, HairColorId = options.ColorsByHairStyle[hair].Contains(choice.HairColorId!.Value) ? choice.HairColorId : options.ColorsByHairStyle[hair][0] });
        Picker("Hair color", 378, options.ColorsByHairStyle[choice.HairStyleId.Value], choice.HairColorId!.Value, color => choice with { HairColorId = color });
        Picker("Facial details", 426, options.FacialHairStyles.ToArray(), choice.FacialHairId!.Value, facial => choice with { FacialHairId = facial });
        AddLabel("Preview changes freely. Apply to save.", new Rect2(836, 482, 360, 32), 14, Muted);
        AddButton("APPLY", new Rect2(836, 534, 174, 42), () => ProfileAction(() => PlayerAppearanceRules.Change(_profile, _content, owned.Id, choice), "Appearance saved."));
        AddButton("CANCEL", new Rect2(1024, 534, 176, 42), () => ShowView(GameView.Gear));
        AddButton("DEFAULT", new Rect2(836, 588, 364, 34), () => BuildAppearanceEditor(options.Default));
    }
}
