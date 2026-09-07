using Godot;

namespace ScrollsAndSlots.M0;

public partial class GameApp
{

    private bool _audioButtonsQueued;
    private void QueueAudioButtons()
    {
        if (_audioButtonsQueued) return;
        _audioButtonsQueued = true;
        Callable.From(() => { _audioButtonsQueued = false; Wire(this); }).CallDeferred();
        void Wire(Node node)
        {
            if (node is BaseButton button && !button.HasMeta("audio_wired"))
            {
                button.SetMeta("audio_wired", true);
                button.Pressed += () => _audio?.Cue("click");
            }
            foreach (Node child in node.GetChildren()) Wire(child);
        }
    }

    private GameAudio? _audio;
    private Control? _audioPanel;
    private GameView? _audioView;
    private bool _audioShop;
    private bool AudioOptionsOpen => GodotObject.IsInstanceValid(_audioPanel) && _audioPanel!.IsInsideTree() && !_audioPanel.IsQueuedForDeletion();

    private void UpdateAudioContext()
    {
        if (_audio is null || _profile is null || _fatalError is not null || _profileRecovery is not null) return;
        bool shop = _view == GameView.Services && _accountTab == 2;
        if (_audioView is not null)
        {
            if (shop != _audioShop) _audio.Cue(shop ? "shop-open" : "shop-close");
            else if (_audioView != _view) _audio.Cue(_view is GameView.Hub or GameView.Start ? "close" : "open");
        }
        _audioView = _view; _audioShop = shop;
        // Menus stay on the home soundtrack; battles and campaign use the selected zone.
        string zone = _view is GameView.Battle or GameView.Campaign ? _zone.Id : _profile.HomeZoneId;
        float hour = _world?.LightingHour ?? (float)DateTime.Now.TimeOfDay.TotalHours;
        _audio.SetContext(_view == GameView.Start, _content.Zone(zone).DisplayName, hour >= 5.5f && hour < 21);
    }

    private void OpenAudioOptions()
    {
        if (_audio is null || AudioOptionsOpen) return;
        _audio.Cue("open");
        var modal = new Control { Name = "AudioOptions", Size = new Vector2(1280, 720), MouseFilter = MouseFilterEnum.Stop };
        _audioPanel = modal; AddOverlay(modal);
        var panel = new Panel { Position = new Vector2(400, 150), Size = new Vector2(480, 430) };
        panel.AddThemeStyleboxOverride("panel", new StyleBoxFlat { BgColor = new Color("#151410f5"), BorderColor = Gold,
            BorderWidthLeft = 2, BorderWidthRight = 2, BorderWidthTop = 2, BorderWidthBottom = 2 });
        modal.AddChild(panel);
        panel.AddChild(new Label { Text = "AUDIO", Position = new Vector2(24, 18), Size = new Vector2(280, 32) });
        string[] buses = ["Master", GameAudio.MusicBus, GameAudio.CombatBus, GameAudio.UiBus];
        string[] labels = ["Master volume", "Music", "Combat effects", "Interface effects"];
        for (int i = 0; i < buses.Length; i++)
        {
            string bus = buses[i]; float y = 66 + i * 76;
            var label = new Label { Text = labels[i], Position = new Vector2(24, y), Size = new Vector2(310, 26) };
            var value = new Label { Text = $"{_audio.Level(bus):P0}", Position = new Vector2(362, y), Size = new Vector2(90, 26) };
            var slider = new HSlider { Name = "Audio_" + bus, Position = new Vector2(24, y + 30), Size = new Vector2(428, 26),
                MinValue = 0, MaxValue = 100, Step = 1, Value = _audio.Level(bus) * 100 };
            panel.AddChild(label); panel.AddChild(value); panel.AddChild(slider);
            slider.ValueChanged += v => { _audio.SetLevel(bus, (float)v / 100); value.Text = $"{v:0}%"; };
        }
        panel.AddChild(new Label { Text = "Zero mutes a channel. Saved for this profile.", Position = new Vector2(24, 378), Size = new Vector2(425, 30) });
        var close = new Button { Text = "CLOSE", Position = new Vector2(332, 14), Size = new Vector2(124, 40) };
        _frameXmlUi?.Apply(close); panel.AddChild(close);
        close.Pressed += () => { _audio.Cue("close"); _overlay.Remove(modal); modal.QueueFree(); _audioPanel = null; };
    }
}
