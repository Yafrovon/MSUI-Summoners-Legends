using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0;

public partial class GameApp
{
    private void BuildTeamPresets()
    {
        ClearOverlay(); BuildTopNavigation();
        AddPanel(new Rect2(180, 105, 920, 570), new Color("#171c25fa"), Gold, 2, 12);
        AddLabel("SAVED TEAMS", new Rect2(210, 122, 850, 40), 27, Gold);
        AddLabel("The first member is the leader. Each summon keeps its equipment.", new Rect2(210, 171, 850, 34), 17, Parchment);
        string[] names = _profile.TeamPresets.Keys.Order(StringComparer.Ordinal).ToArray();
        var selected = GearOption(new Rect2(210, 222, 850, 40), names.Length > 0 ? names : ["No saved teams"]);
        var detail = AddLabel("", new Rect2(210, 281, 850, 160), 18, Parchment);
        void Detail()
        {
            if (names.Length == 0) { detail.Text = "Build a team in Collection, then save it here."; return; }
            detail.Text = string.Join("\n", _profile.TeamPresets[names[selected.Selected]].Select((id, i) =>
            {
                OwnedSummon? owned = _profile.Summons.FirstOrDefault(x => x.Id == id);
                return (i == 0 ? "Leader: " : "") + (owned is null ? "Missing summon" : ProfileActions.Unit(_profile, _content, id).DisplayName + " • " + owned.Location);
            }));
        }
        selected.ItemSelected += _ => Detail(); Detail();
        AddButton("LOAD TEAM", new Rect2(210, 446, 416, 42), () => ProfileAction(() => TeamPresets.Load(_profile, _content, names[selected.Selected]), "Team loaded."), disabled: names.Length == 0);
        AddButton("DELETE PRESET", new Rect2(644, 446, 416, 42), () => { ProfileAction(() => TeamPresets.Delete(_profile, _content, names[selected.Selected]), "Saved team removed."); BuildTeamPresets(); }, disabled: names.Length == 0);
        var name = new LineEdit { Position = new Vector2(210, 518), Size = new Vector2(530, 40), PlaceholderText = "Name for your current team", MaxLength = 40 };
        AddOverlay(name);
        AddButton("SAVE CURRENT TEAM", new Rect2(756, 518, 304, 40), () => { ProfileAction(() => TeamPresets.Save(_profile, _content, name.Text), "Current team saved."); BuildTeamPresets(); });
        AddLabel(_profileMessage ?? "", new Rect2(210, 568, 850, 24), 13, Muted);
        AddButton("BACK TO COLLECTION", new Rect2(210, 600, 850, 40), () => ShowView(GameView.Gear));
    }
}
