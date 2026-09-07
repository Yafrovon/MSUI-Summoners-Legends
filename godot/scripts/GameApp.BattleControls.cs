using Godot;
using System.Text.Json;
using ScrollsAndSlots.Game.Core;
using ScrollsAndSlots.M0.World;
namespace ScrollsAndSlots.M0;
public partial class GameApp
{
    private bool _leftHandedBattleControls;
    private bool _battleMenuOpen;
    private BattleCameraPreset _battleCamera;
    private sealed record BattlePreferences(bool LeftHanded = false, BattleCameraPreset Camera = BattleCameraPreset.SummonersWar);
    private void LoadBattlePreferences()
    {
        try
        {
            string path = _profilePath + ".ui.json";
            if (File.Exists(path))
            {
                var preferences = JsonSerializer.Deserialize<BattlePreferences>(File.ReadAllText(path)) ?? new();
                _leftHandedBattleControls = preferences.LeftHanded;
                _battleCamera = Enum.IsDefined(preferences.Camera) ? preferences.Camera : BattleCameraPreset.SummonersWar;
            }
        }
        catch (Exception e) when (e is IOException or JsonException) { GD.PrintErr("Battle preferences: " + e.Message); }
    }
    private void SaveBattlePreferences(bool leftHanded, BattleCameraPreset camera)
    {
        try
        {
            string path = _profilePath + ".ui.json";
            File.WriteAllText(path + ".tmp", JsonSerializer.Serialize(new BattlePreferences(leftHanded, camera)));
            File.Move(path + ".tmp", path, true);
            _leftHandedBattleControls = leftHanded;
            _battleCamera = camera;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { _profileMessage = e.Message; }
        ShowView(GameView.Battle);
    }
    private void BuildBattleControls(ActiveEncounter run)
    {
        float x = _leftHandedBattleControls ? 988 : 26;
        AddButton("MENU", new Rect2(x,644,78,50), () => { _battleMenuOpen = !_battleMenuOpen; ShowView(GameView.Battle); });
        AddButton(_encounterSpeed + "x", new Rect2(x+88,644,60,50), () => { _encounterSpeed = _encounterSpeed % 3 + 1; ShowView(GameView.Battle); });
        AddButton(_autoEncounter ? "PAUSE" : "AUTO", new Rect2(x+158,644,94,50), () => {
            _autoEncounter = !_autoEncounter; _armedBattleSkill = null;
            if (_autoEncounter && _repeatRemaining == 0 && run.Coop is null) _repeatRemaining = _repeatCount - 1;
            ShowView(GameView.Battle);
        }, accent:_autoEncounter);
        if (!_battleMenuOpen) return;
        AddButton("GRAPHICS", new Rect2(_leftHandedBattleControls ? 824 : 26, 252, 190, 40), OpenGraphicsOptions);
        AddButton("AUDIO", new Rect2(_leftHandedBattleControls ? 1024 : 226, 252, 190, 40), OpenAudioOptions);
        float panelX = _leftHandedBattleControls ? 824 : 26;
        AddPanel(new Rect2(panelX,304,430,320),new Color("#100e0df5"),Gold,1,8);
        AddLabel("BATTLE OPTIONS",new Rect2(panelX+20,322,340,32),22,Gold);
        AddButton("X",new Rect2(panelX+377,319,32,32),()=>{_battleMenuOpen=false;ShowView(GameView.Battle);});
        var handed = new CheckButton { Position=new Vector2(panelX+20,365),Size=new Vector2(390,40),Text="Left-handed controls",ButtonPressed=_leftHandedBattleControls };
        handed.Toggled += value => SaveBattlePreferences(value, _battleCamera); AddOverlay(handed);
        var camera = GearOption(new Rect2(panelX+20,414,390,38), ["Camera: SW angle", "Camera: Close", "Camera: Tactical"], (int)_battleCamera);
        camera.ItemSelected += index => SaveBattlePreferences(_leftHandedBattleControls, (BattleCameraPreset)index);
        int[] counts = [1,5,10,25];
        var repeat = GearOption(new Rect2(panelX+20,462,176,38), counts.Select(n=>"Repeat "+n),Math.Max(0,Array.IndexOf(counts,_repeatCount)));
        repeat.Disabled=run.Coop is not null; repeat.ItemSelected += i=>{_repeatCount=counts[(int)i];_repeatRemaining=_repeatCount-1;};
        var priority = GearOption(new Rect2(panelX+210,462,200,38),["Lowest HP","Focus boss","Clear supports"],(int)_autoPriority);
        priority.ItemSelected += i=>_autoPriority=(AutoTargetPriority)i;
        var stop = new CheckButton { Position=new Vector2(panelX+20,508),Size=new Vector2(390,38),Text="Stop on Legendary gear",ButtonPressed=_stopOnLegendary };
        stop.Toggled += v=>_stopOnLegendary=v;AddOverlay(stop);
        AddButton("ABANDON",new Rect2(panelX+20,566,184,42),()=>{_battleMenuOpen=false;EncounterCommand(null,abandon:true);});
        AddButton("RESUME",new Rect2(panelX+220,566,190,42),()=>{_battleMenuOpen=false;ShowView(GameView.Battle);});
    }
}
