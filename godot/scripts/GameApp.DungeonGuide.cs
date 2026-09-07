using Godot;
using ScrollsAndSlots.Game.Core;
namespace ScrollsAndSlots.M0;
public partial class GameApp
{
    private void BuildDungeonGuide(ActivityDefinition activity, int floor)
    {
        ClearOverlay(); BuildTopNavigation();
        AddPanel(new Rect2(110,100,1060,585), new Color("#171c25fa"), Gold, 2, 12);
        AddLabel(activity.DisplayName + " · FLOOR " + floor, new Rect2(140,118,980,38),25,Gold);
        var guide = DungeonGuide.For(_content, activity, floor);
        string Names(IReadOnlyList<string> ids) => string.Join("\n", ids.Select((id,i) =>
        {
            var member = OwnedSummonRules.Definition(_content,id).Member;
            return $"{i+1}. {member.AwakenedName} — {member.DisplayName}" + (_profile.Summons.Any(s => s.MemberId == id) ? " (owned)" : " (recruit needed)");
        }));
        string text = "WHAT THE BOSS DOES\n" + guide.Mechanics + "\n\nHOW TO WIN\n" + guide.Strategy +
            "\n\nTEAM TO DEVELOP\n" + Names(guide.StarterMembers) +
            "\n\nThe opening trio is Aldric, Maelor and Senzo. Other members are recruits, not guaranteed opening grants. Names above are awakened names; unawakened units keep their race/class/element names." +
            "\n\nBUILD PRIORITIES\nHands / Feet / Chest / Head / Legs / Shoulders carry inscriptions. Use 4+2 or 2+2+2. Prioritize HP/DEF for survival, Speed on Feet for support, and appropriate accuracy before damage. Weapons and accessories share a small auxiliary stat budget." +
            "\n\nFarm a floor you clear repeatedly. Level 60 alone does not guarantee success: grade, awakening, skill levels, rolls, set bonuses and turn order all matter." +
            "\n\nINSCRIPTIONS AVAILABLE\n" + string.Join(", ", activity.GearSets.Select(id => _content.GearSystems.Sets.Single(s => s.Id == id).DisplayName));
        var scroll = new DragScrollContainer { Position=new Vector2(140,175), Size=new Vector2(990,425), HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled };
        var label = new Label { Text=text, CustomMinimumSize=new Vector2(960,0), AutowrapMode=TextServer.AutowrapMode.WordSmart };
        label.AddThemeFontSizeOverride("font_size",17); label.AddThemeColorOverride("font_color",Parchment);
        scroll.AddChild(label); AddOverlay(scroll);
        AddButton("BACK TO FLOOR",new Rect2(140,623,990,40),()=>ShowView(GameView.Activities));
    }
}
