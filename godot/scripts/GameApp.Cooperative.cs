using Godot;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using ScrollsAndSlots.Game.Core;
using ScrollsAndSlots.M0.Networking;

namespace ScrollsAndSlots.M0;

public partial class GameApp
{
    private PrivateRaidTransport? _coopTransport;
    private readonly Dictionary<int, CoopParty> _coopParties = [];
    private readonly HashSet<int> _coopDisconnected = [];
    private string _coopActivity = "onyxia-raid", _coopAddress = "", _coopCode = "", _coopName = "Summoner";
    private string _coopStatus = "Host a private LAN room or join a friend's address.";
    private int _coopPort = 28742, _coopFloor = 1, _coopJoinGeneration;
    private bool _coopConnecting, _coopPending;
    private double _coopClock;

    private void BuildCoopLobby()
    {
        AddPanel(new Rect2(90, 108, 1100, 558), new Color("#171c25f2"), Gold, 1, 12);
        AddLabel("PRIVATE RAID", new Rect2(120, 126, 1010, 40), 28, Gold);
        AddLabel($"{ActivityService.Definition(_content, _coopActivity).DisplayName} • Tier {_coopFloor}\nFirst two party slots are frontline. Empty seats use geared helpers; disconnected partners use AI.", new Rect2(120, 176, 1010, 63), 17, Parchment);
        if (_coopTransport is null)
        {
            CoopInput("Your name", _coopName, new Rect2(120, 258, 440, 40), value => _coopName = value);
            CoopInput("Port", _coopPort.ToString(), new Rect2(580, 258, 220, 40), value => { if (int.TryParse(value, out int port)) _coopPort = port; });
            CoopInput("Host address", _coopAddress, new Rect2(120, 334, 530, 40), value => _coopAddress = value);
            CoopInput("Room code", _coopCode, new Rect2(680, 334, 450, 40), value => _coopCode = value);
            AddButton(_coopConnecting ? "CONNECTING…" : "JOIN ROOM", new Rect2(120, 403, 490, 48), JoinPrivateRaid, disabled: _coopConnecting);
            AddButton("HOST ROOM", new Rect2(640, 403, 490, 48), HostPrivateRaid, accent: true, disabled: _coopConnecting);
        }
        else
        {
            string connection = _coopTransport.Hosting ? $"Room code: {_coopTransport.JoinCode} • Port {_coopPort}\nHost addresses: {LanAddresses()}" : $"Connected to {_coopAddress}:{_coopPort} • Party {_coopTransport.Seat + 1}";
            AddLabel(connection, new Rect2(120, 248, 1010, 60), 18, Gold);
            for (int seat = 0; seat < 3; seat++)
            {
                CoopParty? party = _coopParties.GetValueOrDefault(seat);
                AddLabel($"Party {seat + 1}: {party?.Name ?? "Expedition helpers"}\n" + (party is null ? $"Four awakened {ActivityService.Definition(_content, _coopActivity).HelperGrade}★ Lv{ActivityService.Definition(_content, _coopActivity).HelperLevel} summons; { _content.Raids.HelperGearStars}★ gear +{_content.Raids.HelperGearUpgrade}" : string.Join(", ", party.Profile.Summons.Select(x => $"{OwnedSummonRules.Definition(_content, x.MemberId).Member.DisplayName} {x.CurrentGrade}★ Lv{x.Level}"))),
                    new Rect2(120, 329 + seat * 64, 1010, 58), 15, Parchment);
            }
            AddButton("READY / UPDATE PARTY", new Rect2(120, 538, 490, 42), PreparePrivateParty);
            AddButton(_coopTransport.Hosting ? "BEGIN RAID" : "WAITING FOR HOST", new Rect2(640, 538, 490, 42), BeginPrivateRaid, accent: true, disabled: !_coopTransport.Hosting);
        }
        AddLabel(_coopStatus, new Rect2(120, 593, 790, 50), 14, Muted);
        AddButton("LEAVE ROOM", new Rect2(940, 601, 190, 38), () => { ClosePrivateRaid(); ShowView(GameView.Activities); });
    }

    private void CoopInput(string placeholder, string value, Rect2 rect, Action<string> changed)
    {
        AddLabel(placeholder, new Rect2(rect.Position.X, rect.Position.Y - 23, rect.Size.X, 22), 13, Muted);
        var input = new LineEdit { Text = value, Position = rect.Position, Size = rect.Size, MaxLength = placeholder == "Your name" ? 48 : 253 };
        input.TextChanged += changed.Invoke; AddOverlay(input);
    }
    private static string LanAddresses()
    {
        try { return string.Join(" • ", NetworkInterface.GetAllNetworkInterfaces().Where(x => x.OperationalStatus == OperationalStatus.Up)
            .SelectMany(x => x.GetIPProperties().UnicastAddresses).Where(x => x.Address.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(x.Address)).Select(x => x.Address.ToString())); }
        catch (NetworkInformationException) { return "Use this computer's LAN address"; }
    }
    private void HostPrivateRaid()
    {
        try
        {
            ClosePrivateRaid();
            _coopTransport = PrivateRaidTransport.Host(_coopPort); _coopStatus = "Share the address and room code with your partners.";
            PreparePrivateParty();
        }
        catch (Exception error) when (error is IOException or SocketException or InvalidOperationException or ArgumentException)
        { ClosePrivateRaid(); _coopStatus = error.Message; ShowView(GameView.Coop); }
    }
    private async void JoinPrivateRaid()
    {
        ClosePrivateRaid(); int generation = _coopJoinGeneration;
        _coopConnecting = true; _coopStatus = "Connecting to the private room…"; ShowView(GameView.Coop);
        try
        {
            PrivateRaidTransport joined = await PrivateRaidTransport.Join(_coopAddress, _coopPort, _coopCode);
            if (generation != _coopJoinGeneration || !GodotObject.IsInstanceValid(this)) { joined.Dispose(); return; }
            _coopTransport = joined; _coopStatus = "Connected. Receiving the host's raid selection.";
        }
        catch (Exception error) when (error is IOException or SocketException or InvalidOperationException or ArgumentException or OperationCanceledException)
        { if (generation == _coopJoinGeneration) _coopStatus = error.Message; }
        finally { if (generation == _coopJoinGeneration && GodotObject.IsInstanceValid(this)) { _coopConnecting = false; ShowView(GameView.Coop); } }
    }
    private void PreparePrivateParty()
    {
        try
        {
            if (_coopTransport is null) return;
            // Validate entry eligibility without changing the saved profile or consuming a seed yet.
            _ = EncounterActions.Begin(_profile, _content, _coopActivity, null, GameDifficulty.Normal, _coopFloor, DateTimeOffset.UtcNow);
            var party = new CoopParty(_coopTransport.Seat, string.IsNullOrWhiteSpace(_coopName) ? "Summoner" : _coopName.Trim(), CooperativeRaids.Snapshot(_profile, _content));
            if (_coopTransport.Hosting) { _coopParties[0] = party; BroadcastPrivateLobby(); }
            else _coopTransport.Submit(new CoopMessage { Kind = "party", ContentFingerprint = _content.Fingerprint, Party = party });
            _coopStatus = "Party ready. The roster and worn gear lock when the raid begins.";
        }
        catch (Exception error) when (error is IOException or InvalidDataException or InvalidOperationException or ArgumentException)
        { _coopStatus = error.Message; }
        ShowView(GameView.Coop);
    }
    private void BroadcastPrivateLobby()
    {
        if (_coopTransport?.Hosting != true || !_coopParties.ContainsKey(0)) return;
        CoopRun preview = CooperativeRaids.Room(_content, ActivityService.Definition(_content, _coopActivity), _coopTransport.RoomId, 0, _coopParties.Values.ToArray());
        _coopTransport.Broadcast(new CoopMessage { Kind = "lobby", ContentFingerprint = _content.Fingerprint, ActivityId = _coopActivity, Floor = _coopFloor, Run = preview });
    }
    private void BeginPrivateRaid()
    {
        if (_coopTransport?.Hosting != true) return;
        try
        {
            _coopParties[0] = new CoopParty(0, string.IsNullOrWhiteSpace(_coopName) ? "Summoner" : _coopName.Trim(), CooperativeRaids.Snapshot(_profile, _content));
            if (_coopTransport.ConnectedSeats.Any(x => !_coopParties.ContainsKey(x))) throw new InvalidOperationException("A connected partner has not readied yet.");
            CoopRun run = CooperativeRaids.Room(_content, ActivityService.Definition(_content, _coopActivity), _coopTransport.RoomId, _profile.NextSeed, _coopParties.Values.OrderBy(x => x.Seat).ToArray());
            PlayerProfile entered = CooperativeRaids.Begin(_profile, _content, _coopActivity, _coopFloor, run, DateTimeOffset.UtcNow);
            CommitProfile(entered); _coopTransport.LobbySealed = true; _repeatRemaining = 0; _autoEncounter = false; _chosenSkill = null;
            _coopTransport.Broadcast(new CoopMessage { Kind = "start", ContentFingerprint = _content.Fingerprint, ActivityId = _coopActivity, Floor = _coopFloor, Run = run });
            ShowView(GameView.Battle);
            if (EncounterActions.Replay(_profile, _content).Finished) AcceptPrivateAction(0, 0, new BattleCommand(true));
        }
        catch (Exception error) when (error is IOException or InvalidDataException or InvalidOperationException or ArgumentException)
        { _coopStatus = error.Message; ShowView(GameView.Coop); }
    }

    private void PollPrivateRaid()
    {
        for (int i = 0; i < 16 && _coopTransport is { } transport && transport.Poll(out PrivateRaidPacket? packet); i++)
        {
            if (packet is null) continue;
            CoopMessage message = packet.Message;
            try
            {
                if (message.Kind == "disconnected")
                {
                    _coopPending = false;
                    if (transport.Hosting && packet.RemoteSeat != 0)
                    {
                        _coopDisconnected.Add(packet.RemoteSeat);
                        if (_profile.ActiveEncounter is null) { _coopParties.Remove(packet.RemoteSeat); BroadcastPrivateLobby(); }
                        _coopStatus = $"Party {packet.RemoteSeat + 1} disconnected. Its locked team will use AI.";
                    }
                    else { transport.Dispose(); _coopTransport = null; _coopStatus = "The room connection ended. You can finish the saved raid with AI partners."; }
                    _profileMessage = _coopStatus;
                    if (_view == GameView.Battle) ShowView(GameView.Battle);
                }
                else if (transport.Hosting) HandleHostRaidPacket(packet.RemoteSeat, message);
                else HandleClientRaidPacket(message);
                if (_view == GameView.Coop) ShowView(GameView.Coop);
            }
            catch (Exception error) when (error is IOException or InvalidDataException or InvalidOperationException or ArgumentException or OverflowException)
            {
                _coopPending = false; _coopStatus = error.Message; _profileMessage = error.Message;
                if (transport.Hosting && packet.RemoteSeat != 0) transport.SendTo(packet.RemoteSeat, new CoopMessage { Kind = "error", Text = error.Message });
                if (_view is GameView.Coop or GameView.Battle) ShowView(_view);
            }
        }
    }
    private void HandleHostRaidPacket(int seat, CoopMessage message)
    {
        switch (message.Kind)
        {
            case "connected":
                _coopDisconnected.Remove(seat);
                _coopTransport!.SendTo(seat, new CoopMessage { Kind = "setup", ContentFingerprint = _content.Fingerprint, ActivityId = _coopActivity, Floor = _coopFloor }); break;
            case "party":
                if (_profile.ActiveEncounter is not null || seat == 0 || message.ContentFingerprint != _content.Fingerprint || message.Party is not { Helper: false } party)
                    throw new InvalidOperationException("Party content or room state does not match.");
                var proposed = _coopParties.Values.Where(x => x.Seat != seat).Append(party with { Seat = seat }).ToArray();
                _ = CooperativeRaids.Room(_content, ActivityService.Definition(_content, _coopActivity), _coopTransport!.RoomId, 0, proposed);
                _coopParties[seat] = party with { Seat = seat }; BroadcastPrivateLobby(); break;
            case "action":
                CooperativeRaids.ValidateRound(_profile, message.RoundId);
                AcceptPrivateAction(seat, message.Revision, message.Command ?? throw new InvalidDataException("Missing action.")); break;
            case "error": _coopStatus = message.Text ?? "A partner reported an error."; break;
            default: throw new InvalidDataException("Unexpected private-room message.");
        }
    }
    private void HandleClientRaidPacket(CoopMessage message)
    {
        if (message.Kind is "setup" or "lobby" or "start" && message.ContentFingerprint != _content.Fingerprint)
            throw new InvalidDataException("All partners need the same gameplay content revision.");
        switch (message.Kind)
        {
            case "setup": _coopActivity = message.ActivityId!; _coopFloor = message.Floor; PreparePrivateParty(); break;
            case "lobby":
                if (message.Run is null) throw new InvalidDataException("Missing lobby.");
                CooperativeRaids.Validate(message.Run with { LocalSeat = _coopTransport!.Seat }, _content, ActivityService.Definition(_content, _coopActivity));
                _coopParties.Clear(); foreach (CoopParty party in message.Run.Parties.Where(x => !x.Helper)) _coopParties[party.Seat] = party;
                break;
            case "start":
                if (message.Run is null || message.Run.RoomId != _coopTransport!.RoomId) throw new InvalidDataException("Wrong room start.");
                CommitProfile(CooperativeRaids.Begin(_profile, _content, message.ActivityId!, message.Floor, message.Run with { LocalSeat = _coopTransport.Seat }, DateTimeOffset.UtcNow));
                _repeatRemaining = 0; _autoEncounter = false; _chosenSkill = null; ShowView(GameView.Battle); break;
            case "accepted":
                if (_profile.ActiveEncounter?.Coop is null) return;
                CooperativeRaids.ValidateRound(_profile, message.RoundId);
                CommitPrivateAction(CooperativeRaids.Apply(_profile, _content, message.Seat, message.Revision, message.Command ?? throw new InvalidDataException("Missing accepted action.")));
                break;
            case "error": _coopPending = false; _coopStatus = message.Text ?? "The host rejected an action."; _profileMessage = _coopStatus; ShowView(_view); break;
            default: throw new InvalidDataException("Unexpected message from the room host.");
        }
    }
    private void AcceptPrivateAction(int seat, int revision, BattleCommand command)
    {
        string roundId = CooperativeRaids.RoundId(_profile.ActiveEncounter!.Coop!);
        PlayerProfile candidate = CooperativeRaids.Apply(_profile, _content, seat, revision, command);
        CommitPrivateAction(candidate);
        _coopTransport?.Broadcast(new CoopMessage { Kind = "accepted", RoundId = roundId, Seat = seat, Revision = revision, Command = command });
    }
    private void CommitPrivateAction(PlayerProfile candidate)
    {
        CommitProfile(candidate); _coopPending = false; _chosenSkill = null;
        if (candidate.ActiveEncounter is null && candidate.LastEncounter is { } result)
        {
            _world?.PresentFinal(result.Battle); _autoEncounter = false; _coopParties.Clear();
            if (_coopTransport?.Hosting == true)
            {
                _coopTransport.LobbySealed = false;
                _coopParties[0] = new CoopParty(0, string.IsNullOrWhiteSpace(_coopName) ? "Summoner" : _coopName.Trim(), CooperativeRaids.Snapshot(candidate, _content));
            }
        }
        ShowView(GameView.Battle);
    }
    private void SubmitPrivateAction(BattleCommand command)
    {
        if (_profile.ActiveEncounter is not { Coop: { } run } active || _coopPending) return;
        if (run.OfflinePartners)
        {
            BattleChoice actor = EncounterActions.Replay(_profile, _content).Choices()[0];
            CommitPrivateAction(CooperativeRaids.Apply(_profile, _content, CooperativeRaids.Seat(run, actor.ActorId), active.Commands.Count, command));
        }
        else if (_coopTransport is not null)
        {
            _coopPending = true; _coopTransport.Submit(new CoopMessage { Kind = "action", RoundId = CooperativeRaids.RoundId(run), Revision = active.Commands.Count, Command = command }); ShowView(GameView.Battle);
        }
    }
    private bool PrivateLocalTurn(string actorId) => _profile.ActiveEncounter?.Coop is not { } run || CooperativeRaids.Seat(run, actorId) == run.LocalSeat;

    private void BuildPrivateBattleNotice()
    {
        if (_profile.ActiveEncounter?.Coop is not { } run) return;
        if (_coopTransport is null && !run.OfflinePartners)
            AddButton("CONTINUE WITH AI PARTNERS", new Rect2(940, 111, 286, 35), () =>
            { CommitProfile(_profile with { ActiveEncounter = _profile.ActiveEncounter! with { Coop = run with { OfflinePartners = true } } }); ShowView(GameView.Battle); });
        else AddLabel($"PRIVATE RAID • PARTY {run.LocalSeat + 1}" + (_coopPending ? " • sending…" : ""), new Rect2(850, 145, 376, 24), 12, Gold, align: HorizontalAlignment.Right);
    }
    private bool TickPrivateBattle(double delta, bool busy)
    {
        if (_profile.ActiveEncounter?.Coop is not { } run) return false;
        if (busy || _coopPending || _chosenSkill is null || _coopTransport is null && !run.OfflinePartners) return true;
        _coopClock += delta; if (_coopClock < .65 / _encounterSpeed) return true; _coopClock = 0;
        int seat = CooperativeRaids.Seat(run, _chosenSkill.ActorId);
        if (run.OfflinePartners && seat != run.LocalSeat || _autoEncounter && seat == run.LocalSeat) SubmitPrivateAction(new BattleCommand(true, Priority: _autoPriority));
        else if (_coopTransport?.Hosting == true && _coopDisconnected.Contains(seat)) AcceptPrivateAction(seat, _profile.ActiveEncounter.Commands.Count, new BattleCommand(true));
        return true;
    }
    private void ClosePrivateRaid()
    {
        _coopJoinGeneration++; _coopConnecting = false; _coopPending = false;
        _coopTransport?.Dispose(); _coopTransport = null; _coopParties.Clear(); _coopDisconnected.Clear();
    }
    public override void _ExitTree() { if (_graphicsSaveTimer is not null && !_graphicsSaveTimer.IsStopped()) SaveGraphicsPreferences(); ClosePrivateRaid(); }
}
