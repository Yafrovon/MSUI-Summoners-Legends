using Godot;
using System.Text.Json;

namespace ScrollsAndSlots.M0;

public partial class GameApp
{
    // Explicit local QA only: a file-driven UI adapter for machines whose desktop
    // automation helper cannot initialize. Normal launches never create this timer.
    private string? _liveQaDirectory;
    private long _liveQaSequence;
    private bool _liveQaBusy;

    private static string[] LiveQaArguments(string[] arguments)
    {
        // Opt-in debug APK fixture. The marker is written with adb run-as, never by normal play.
        // Fixed paths cannot select or overwrite the player's profiles/main.json.
        if(!OS.HasFeature("android")||!OS.IsDebugBuild())return arguments;
        string root=ProjectSettings.GlobalizePath("user://live-qa");
        if(!File.Exists(Path.Combine(root,"enable")))return arguments;
        string profile=Path.Combine(root,"session.qa.json");
        if(!File.Exists(profile))throw new InvalidOperationException("The isolated Android QA profile is missing.");
        File.Delete(Path.Combine(root,"enable")); // One launch only; the next normal launch always returns to the player save.
        return [..arguments,"--profile",profile,"--live-qa",Path.Combine(root,"control"),"--world-hour","12"];
    }

    private void InitializeLiveQa(string[] arguments)
    {
        string? requested = ReadArgument(arguments, "--live-qa");
        if (requested is null) return;
        string allowed = Path.GetFullPath(Path.Combine(DefaultPacksRoot(), "..", "live-qa")) + Path.DirectorySeparatorChar;
        string directory = Path.GetFullPath(requested);
        if (!directory.StartsWith(allowed, StringComparison.OrdinalIgnoreCase) ||
            !Path.GetFullPath(_profilePath).StartsWith(allowed, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Live QA requires a separate profile and control directory under _work/live-qa.");
        Directory.CreateDirectory(directory);
        _liveQaDirectory = directory;
        var timer = new Godot.Timer { WaitTime = .15, Autostart = true };
        timer.Timeout += PollLiveQa;
        AddChild(timer);
        GD.Print("Live QA control ready: " + directory);
    }

    private async void PollLiveQa()
    {
        if (_liveQaBusy || _liveQaDirectory is null) return;
        string commandPath = Path.Combine(_liveQaDirectory, "command.json");
        if (!File.Exists(commandPath)) return;
        JsonDocument document;
        try { document = JsonDocument.Parse(File.ReadAllText(commandPath)); }
        catch (Exception error) when (error is IOException or JsonException) { return; }
        using (document)
        {
            var command = document.RootElement;
            long sequence = command.GetProperty("sequence").GetInt64();
            if (sequence <= _liveQaSequence) return;
            _liveQaSequence = sequence;
            _liveQaBusy = true;
            string? failure = null;
            string action = command.GetProperty("action").GetString() ?? "inspect";
            var timings = new List<double>();
            try
            {
                if (action == "quit") { GetTree().Quit(); return; }
                Control? target = command.TryGetProperty("path", out var path) ? GetNodeOrNull<Control>(path.GetString()!) : null;
                if (action == "pointer")
                {
                    Vector2 point = new(command.GetProperty("x").GetSingle(), command.GetProperty("y").GetSingle());
                    if (!GetViewportRect().HasPoint(point)) throw new InvalidOperationException("Pointer is outside the viewport.");
                    GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = true }, inLocalCoords: true);
                    await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                    GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = false }, inLocalCoords: true);
                }
                else if (action == "drag")
                {
                    Vector2 from = new(command.GetProperty("x").GetSingle(), command.GetProperty("y").GetSingle());
                    Vector2 to = new(command.GetProperty("toX").GetSingle(), command.GetProperty("toY").GetSingle());
                    GetViewport().PushInput(new InputEventMouseButton { Position = from, GlobalPosition = from, ButtonIndex = MouseButton.Left, Pressed = true }, true);
                    for (int step = 1; step <= 24; step++)
                    {
                        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                        Vector2 point = from.Lerp(to, step / 24f);
                        GetViewport().PushInput(new InputEventMouseMotion { Position = point, GlobalPosition = point, Relative = (to - from) / 24, ButtonMask = MouseButtonMask.Left }, true);
                    }
                    GetViewport().PushInput(new InputEventMouseButton { Position = to, GlobalPosition = to, ButtonIndex = MouseButton.Left, Pressed = false }, true);
                }
                else if (action == "click")
                {
                    if (target is not BaseButton button || !button.IsVisibleInTree() || button.Disabled)
                        throw new InvalidOperationException("QA click target must be a visible enabled button from the last observation.");
                    Vector2 point = button.GetGlobalRect().GetCenter();
                    GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = true }, inLocalCoords: true);
                    await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                    GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = false }, inLocalCoords: true);
                }
                else if (action == "select")
                {
                    if (target is not OptionButton option || !option.IsVisibleInTree() || option.Disabled)
                        throw new InvalidOperationException("QA selection target is not an enabled option control.");
                    int index = command.GetProperty("index").GetInt32();
                    if (index < 0 || index >= option.ItemCount || option.IsItemDisabled(index)) throw new InvalidOperationException("Invalid option.");
                    option.Select(index); option.EmitSignal(OptionButton.SignalName.ItemSelected, index);
                }
                else if (action == "fill")
                {
                    if (target is not LineEdit input || !input.IsVisibleInTree() || !input.Editable)
                        throw new InvalidOperationException("QA fill target is not an editable text control.");
                    input.GrabFocus(); input.Text = command.GetProperty("text").GetString() ?? "";
                    input.EmitSignal(LineEdit.SignalName.TextChanged, input.Text);
                    if (command.TryGetProperty("submit", out var submit) && submit.GetBoolean()) input.EmitSignal(LineEdit.SignalName.TextSubmitted, input.Text);
                }
                else if (action == "scroll")
                {
                    if (target is not ScrollContainer scroll) throw new InvalidOperationException("QA scroll target is not a scroll container.");
                    scroll.ScrollVertical = command.GetProperty("value").GetInt32();
                }
                else if (action == "activity-room")
                {
                    var activity = ScrollsAndSlots.Game.Core.ActivityService.Definition(_content, command.GetProperty("activity").GetString()!);
                    int wave = command.GetProperty("wave").GetInt32();
                    if (wave < 1 || wave > activity.Waves) throw new InvalidOperationException("Unknown room.");
                    ShowView(GameView.Hub);
                    while (_homeViewLoading) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                    foreach (Control overlay in _overlay) overlay.Visible = false;
                    var scene = activity.Scene!.AsZone(_content, activity);
                    if (!_world!.TravelTo(scene, DefaultPacksRoot())) throw new InvalidOperationException("Cannot load instance.");
                    var run = new ScrollsAndSlots.Game.Core.ActiveEncounter { Id = "qa-room", ContentFingerprint = _content.Fingerprint,
                        ProfileFingerprint = "qa", ActivityId = activity.Id, Floor = 1, Seed = 1 };
                    var session = ScrollsAndSlots.Game.Core.ActivityService.CreateSession(_profile, _content, run);
                    _world.PresentEncounter("qa-room-" + sequence, wave, session, _content, 1);
                    AddOverlay(new World.BattleUnitOverlay(_world, _content, id => _spellIcons?.Effect(id)));
                    AddLabel(activity.Scene.Rooms.ElementAtOrDefault(wave - 1)?.Name ?? activity.DisplayName,
                        new Rect2(24, 24, 900, 40), 24, Gold);
                }
                else if (action == "room-survey")
                {
                    int wave = command.GetProperty("wave").GetInt32();
                    var spots = _world!.SurveyRoom(wave);
                    File.WriteAllText(Path.Combine(_liveQaDirectory, "room-survey.json"), JsonSerializer.Serialize(spots));
                }
                else if (action == "menu-audit")
                {
                    var cases = new (string Name, Action Open)[] {
                        ("hub", () => ShowView(GameView.Hub)), ("campaign", () => ShowView(GameView.Campaign)),
                        ("collection", () => ShowView(GameView.Gear)), ("gear", BuildGearWorkshop),
                        ("summoning", () => ShowView(GameView.Shrine)), ("special-summons", BuildSpecialSummons),
                        ("power-up", BuildPowerUpOverlay), ("awakening", BuildTrainingOverlay), ("fusion", BuildFusionOverlay),
                        ("activities", () => ShowView(GameView.Activities)), ("services", () => ShowView(GameView.Services)),
                        ("co-op", () => ShowView(GameView.Coop)), ("teams", BuildTeamPresets),
                        ("merchant", BuildMaterialMerchant), ("craft", BuildCraftOverlay), ("buyback", BuildBuybackOverlay),
                        ("suggestions", () => BuildSuggestionOverlay(ScrollsAndSlots.Game.Core.GearSlot.MainHand)),
                        ("refinement", () => BuildRefinementOverlay(_profile.Inventory.First(x => x.Substats.Count > 0).Id)),
                        ("milestones", () => { _accountTab = 1; ShowView(GameView.Services); }),
                        ("vendors", () => { _accountTab = 2; ShowView(GameView.Services); }) };
                    string directory = Path.Combine(_liveQaDirectory, "menus-" + sequence); Directory.CreateDirectory(directory);
                    foreach (var item in cases)
                    {
                        item.Open();
                        while (_homeViewLoading) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                        for (int f = 0; f < 24; f++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                        using Image capture = GetViewport().GetTexture().GetImage(); capture.SavePng(Path.Combine(directory, item.Name + ".png"));
                    }
                }
                else if (action == "awakening-audit")
                {
                    ShowView(GameView.Hub);
                    while (_homeViewLoading) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                    foreach (Control overlay in _overlay) overlay.Visible = false;
                    string directory=Path.Combine(_liveQaDirectory,"awakening-"+sequence);Directory.CreateDirectory(directory);
                    await _world!.AuditAwakening(_content,directory);
                }
                else if (action == "gear-visibility-audit")
                {
                    ShowView(GameView.Hub);
                    while (_homeViewLoading) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                    foreach (Control overlay in _overlay) overlay.Visible=false;
                    string directory=Path.Combine(_liveQaDirectory,"gear-"+sequence);Directory.CreateDirectory(directory);
                    await _world!.AuditGearVisibility(_content,directory,command.TryGetProperty("quick",out var quick) && quick.GetBoolean(),command.TryGetProperty("filter",out var filter)?filter.GetString():null);
                }
                else if (action == "world-polish-audit")
                {
                    ShowView(GameView.Hub);
                    while (_homeViewLoading) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                    foreach (Control overlay in _overlay) overlay.Visible = false;
                    string directory=Path.Combine(_liveQaDirectory,"polish-"+sequence);Directory.CreateDirectory(directory);
                    await _world!.AuditWorldPolish(_content,directory);
                }
                else if (action == "audio-audit") { _audio!.AuditDecoding(Path.Combine(_liveQaDirectory, "audio-decode.json")); }
                else if (action == "audio-set")
                {
                    if (target is not HSlider slider || !slider.IsVisibleInTree() || !slider.Name.ToString().StartsWith("Audio_"))
                        throw new InvalidOperationException("Audio QA requires a visible audio slider.");
                    slider.Value = command.GetProperty("value").GetDouble();
                }
                else if (action == "graphics-options") { OpenGraphicsOptions(); }
                else if (action == "graphics-set")
                {
                    if(command.TryGetProperty("enabled",out var enabled)) _graphics.Enabled=enabled.GetBoolean();
                    if(command.TryGetProperty("values",out var values)) foreach(var value in values.EnumerateObject()) _graphics.Values[value.Name]=value.Value.GetSingle();
                    GraphicsChanged();SaveGraphicsPreferences();
                }
                else if (action == "buff-audit")
                {
                    ShowView(GameView.Hub);
                    while (_homeViewLoading) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                    foreach (Control overlay in _overlay) overlay.Visible = false;
                    string directory = Path.Combine(_liveQaDirectory, "buffs-" + sequence); Directory.CreateDirectory(directory);
                    await _world!.AuditBuffs(_content, directory, command.TryGetProperty("aspectOnly", out var only) && only.GetBoolean());
                }
                else if (action == "home-return-audit")
                {
                    ShowView(GameView.Gear);
                    while (_homeViewLoading) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                    for (int f = 0; f < 6; f++) await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
                    var preview = JsonSerializer.SerializeToElement(_world!.MonsterPreviewDiagnostics());
                    if (!preview.GetProperty("supported").GetBoolean() || preview.GetProperty("groundError").GetSingle() > .05f)
                        throw new InvalidOperationException("The returned gear preview has no terrain support.");
                }
                else if (action == "status-audit")
                {
                    ShowView(GameView.Hub);
                    while (_homeViewLoading) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                    foreach(Control overlay in _overlay)overlay.Visible=false;
                    _world!.ShowStatusStress(_content);var statusOverlay=new World.BattleUnitOverlay(_world,_content,id=>_spellIcons?.Effect(id));AddOverlay(statusOverlay);
                    for(int f=0;f<30;f++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                    var previous = statusOverlay.LayoutBounds.Select(x => x.Position).ToArray();
                    float maxIdleMotion = 0;
                    for (int f = 0; f < 120; f++)
                    {
                        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                        var current = statusOverlay.LayoutBounds;
                        for (int i = 0; i < Math.Min(previous.Length, current.Count); i++)
                            maxIdleMotion = Math.Max(maxIdleMotion, previous[i].DistanceTo(current[i].Position));
                        previous = current.Select(x => x.Position).ToArray();
                    }
                    var boxes=statusOverlay.LayoutBounds;
                    bool onScreen=boxes.All(box => new Rect2(Vector2.Zero, GetViewportRect().Size).Encloses(box));
                    bool overlaps=boxes.SelectMany((a,i)=>boxes.Skip(i+1).Select(b=>a.Intersects(b))).Any(x=>x);
                    File.WriteAllText(Path.Combine(_liveQaDirectory,"status-audit.json"),JsonSerializer.Serialize(new {units=boxes.Count,overlaps,onScreen,maxIdleMotion,boxes=boxes.Select(b=>new {x=b.Position.X,y=b.Position.Y,w=b.Size.X,h=b.Size.Y}),passed=boxes.Count==10&&!overlaps&&onScreen&&maxIdleMotion<.1f}));
                    if(boxes.Count!=10||overlaps||!onScreen||maxIdleMotion>=.1f)throw new InvalidOperationException("Crowded battle labels overlap or are missing.");
                }
                else if (action is "equipment-audit" or "framing-audit" or "source-gear-audit" or "lightning-audit")
                {
                    if (_world is null || !WorldActive) throw new InvalidOperationException("Open the world before auditing presentation.");
                    ShowView(GameView.Hub);
                    while (_homeViewLoading) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                    foreach (Control overlay in _overlay) overlay.Visible = false;
                    string auditDirectory=Path.Combine(_liveQaDirectory,action+"-"+sequence);Directory.CreateDirectory(auditDirectory);
                    if(action=="equipment-audit") await _world.AuditEquipment(_content,auditDirectory);
                    else if (action == "source-gear-audit") await _world.AuditSourceGear(_content,auditDirectory);
                    else if (action == "lightning-audit") await _world.AuditSummonLightning(_content,auditDirectory);
                    else await _world.AuditSummonFraming(_content,auditDirectory);
                }
                else if (action == "spell-audit")
                {
                    if (_world is null || !WorldActive) throw new InvalidOperationException("Open the world before auditing spells.");
                    ShowView(GameView.Hub); // Activate the world canvas even when QA starts on the title screen.
                    while (_homeViewLoading) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                    foreach (Control overlay in _overlay) overlay.Visible = false;
                    string? filter = command.TryGetProperty("skill", out var selectedSkill) ? selectedSkill.GetString() : null;
                    int auditSpeed = command.TryGetProperty("speed", out var requestedSpeed) ? Math.Clamp(requestedSpeed.GetInt32(), 1, 3) : 3;
                    var results = new List<object>();
                    string auditDirectory = Path.Combine(_liveQaDirectory, "spells-" + sequence); Directory.CreateDirectory(auditDirectory);
                    var recipes = _content.SpellPresentation.Variants.Where(x => filter is null || x.SkillId == filter);
                    if (command.TryGetProperty("starterWeapons", out var starterWeapons) && starterWeapons.GetBoolean())
                        recipes = recipes.GroupBy(x => x.FamilyId).Select(x => x.First());
                    foreach (var recipe in recipes)
                    {
                        results.Add(await _world.AuditPresentation(_content, recipe.SkillId, Path.Combine(auditDirectory, recipe.SkillId + ".png"), auditSpeed, command.TryGetProperty("weapon", out var qaWeapon) ? qaWeapon.GetString() : null));
                        File.WriteAllText(Path.Combine(auditDirectory, "audit.json"), JsonSerializer.Serialize(results));
                        GD.Print($"Spell audit {results.Count}: {recipe.SkillId}");
                    }
                    if (filter is null || filter == "bosses")
                    {
                        results.AddRange(await _world.AuditBossPresentations(_content, auditDirectory, auditSpeed));
                        File.WriteAllText(Path.Combine(auditDirectory, "audit.json"), JsonSerializer.Serialize(results));
                    }
                }
                else if (action != "inspect") throw new InvalidOperationException("Unknown live QA action.");
                int frames = command.TryGetProperty("frames", out var requestedFrames) ? Math.Clamp(requestedFrames.GetInt32(), 8, 600) : 12;
                ulong last = Time.GetTicksUsec();
                for (int i = 0; i < frames; i++)
                {
                    await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                    ulong now = Time.GetTicksUsec(); timings.Add((now - last) / 1000.0); last = now;
                }
            }
            catch (Exception error) { failure = error.ToString(); GD.PrintErr("Live QA action failed: " + failure); }
            try
            {
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                string capture = Path.Combine(_liveQaDirectory, $"{sequence:0000}.png");
                using var rendered = GetViewport().GetTexture().GetImage();
                if (rendered.SavePng(capture) != Error.Ok) throw new IOException("QA viewport capture failed.");
                var controls = QaControls(this).Where(x => x.IsVisibleInTree()).Select(x =>
                {
                    var rect = x.GetGlobalRect();
                    return new { path = x.GetPath().ToString(), type = x.GetClass(),
                        text = x switch { Button b => b.Text, RichTextLabel r => r.Text, Label l => l.Text, LineEdit l => l.Text, _ => "" },
                        value = x is Godot.Range range ? range.Value : (double?)null, pressed = x is BaseButton toggle && toggle.ButtonPressed,
                        disabled = x is BaseButton b2 && b2.Disabled, x = rect.Position.X, y = rect.Position.Y, width = rect.Size.X, height = rect.Size.Y,
                        options = x is OptionButton o ? Enumerable.Range(0, o.ItemCount).Select(o.GetItemText).ToArray() : null,
                        scroll = x is ScrollContainer sc ? sc.ScrollVertical : -1, selected = x is OptionButton o2 ? o2.Selected : -1 };
                }).ToArray();
                var ordered = timings.OrderBy(x => x).ToArray();
                var report = new { sequence, action, failure, capture, view = _view.ToString(), userDirectory = OS.GetUserDataDir(), fatalError = _fatalError,
                    audio = _audio?.Diagnostics(),
                    waveTravel = _world?.WaveTravelDiagnostics, worldReady = WorldActive, camera = _world?.BattleCameraName, hiddenScenery = _world?.HiddenBattleScenery, worldStatus = _world?.StatusText, message = _profileMessage,
                    profile = new { _profile.ProfileId, _profile.Gold, _profile.Materials, _profile.Journey, summonerLevel = ScrollsAndSlots.Game.Core.SummonerJourney.Level(_profile,_content), summonerXp = ScrollsAndSlots.Game.Core.SummonerJourney.Experience(_profile,_content), summons = _profile.Summons.Count, gear = _profile.Inventory.Count,
                        _profile.HomeZoneId, _profile.Team, selected = _profile.Summons.Count == 0 ? null : SelectedOwned,
                        encounter = _profile.ActiveEncounter, outcome = _profile.LastEncounter },
                    preview = _world?.MonsterPreviewDiagnostics(),
                    textureCache = new { World.PackTextureCache.Hits, World.PackTextureCache.Misses, World.PackTextureCache.ResidentBytes },
                    models = _world?.BattleModelDiagnostics(),
                    lighting = _world?.LightingSample, lightingHour = _world?.LightingHour, bloomGain = _world?.BloomGain,
                    worldUnits = _world?.BattleAnchors().Select(x => new { x.Id, x = x.Point.X, y = x.Point.Y, x.Targetable, x.Actor, x.Unit.Health, x.Unit.Side, x.Level }),
                    rendering = new { width = rendered.GetWidth(), height = rendered.GetHeight(), fps = Engine.GetFramesPerSecond(),
                        sampleFrames = ordered.Length, averageMs = ordered.Length == 0 ? 0 : ordered.Average(), worstMs = ordered.LastOrDefault(),
                        p95Ms = ordered.Length == 0 ? 0 : ordered[(int)Math.Floor((ordered.Length - 1) * .95)],
                        drawCalls = Performance.GetMonitor(Performance.Monitor.RenderTotalDrawCallsInFrame),
                        memoryBytes = Performance.GetMonitor(Performance.Monitor.MemoryStatic) }, controls };
                string resultPath = Path.Combine(_liveQaDirectory, "result.json");
                File.WriteAllText(resultPath + ".tmp", JsonSerializer.Serialize(report));
                // Readers may briefly hold the previous snapshot without delete sharing.
                for (int attempt = 0; ; attempt++)
                {
                    try { File.Move(resultPath + ".tmp", resultPath, overwrite: true); break; }
                    catch (Exception error) when (attempt < 10 && error is IOException or UnauthorizedAccessException)
                    { await Task.Delay(50); }
                }
                GD.Print($"Live QA {sequence} {action}: {(failure is null ? "captured" : "failed")}");
            }
            catch (Exception error) { GD.PrintErr("Live QA capture failed: " + error); }
            finally { _liveQaBusy = false; }
        }
    }

    private static IEnumerable<Control> QaControls(Node parent)
    {
        foreach (Node child in parent.GetChildren())
        {
            if (child is BaseButton or Label or RichTextLabel or LineEdit or ScrollContainer or Slider) yield return (Control)child;
            foreach (Control descendant in QaControls(child)) yield return descendant;
        }
    }
}
