using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0.Networking;

public sealed record PrivateRaidPacket(int RemoteSeat, CoopMessage Message);

/// <summary>User-operated LAN transport. Godot interaction stays on the main thread through Poll().</summary>
public sealed class PrivateRaidTransport : IDisposable
{
    private sealed class Peer(TcpClient socket) : IDisposable
    {
        public TcpClient Socket { get; } = socket;
        public SemaphoreSlim Sending { get; } = new(1, 1);
        public async Task Send(CoopMessage message, CancellationToken cancellation)
        {
            await Sending.WaitAsync(cancellation).ConfigureAwait(false);
            try { await CoopFraming.Write(Socket.GetStream(), message, cancellation).ConfigureAwait(false); }
            finally { Sending.Release(); }
        }
        public void Dispose() => Socket.Dispose();
    }
    private readonly CancellationTokenSource _closed = new();
    private readonly ConcurrentDictionary<int, Peer> _peers = new();
    private readonly ConcurrentQueue<PrivateRaidPacket> _received = new();
    private readonly object _seatLock = new();
    private readonly HashSet<int> _reserved = [];
    private TcpListener? _listener;
    private Peer? _host;
    private bool _disposed;
    public bool Hosting { get; private init; }
    public int Seat { get; private set; }
    public string RoomId { get; private set; } = Guid.NewGuid().ToString("N");
    public string JoinCode { get; private init; } = "";
    private volatile bool _lobbySealed;
    public bool LobbySealed { get => _lobbySealed; set => _lobbySealed = value; }
    public IReadOnlyList<int> ConnectedSeats => _peers.Keys.Order().ToArray();

    public static PrivateRaidTransport Host(int port)
    {
        if (port is < 1024 or > 65535) throw new ArgumentOutOfRangeException(nameof(port));
        var transport = new PrivateRaidTransport { Hosting = true, Seat = 0, JoinCode = Convert.ToHexString(RandomNumberGenerator.GetBytes(4)) };
        transport._listener = new TcpListener(IPAddress.Any, port);
        try { transport._listener.Start(4); }
        catch { transport.Dispose(); throw; }
        _ = transport.AcceptLoop();
        return transport;
    }

    public static async Task<PrivateRaidTransport> Join(string address, int port, string code)
    {
        if (string.IsNullOrWhiteSpace(address) || address.Length > 253 || port is < 1024 or > 65535) throw new ArgumentException("Enter a host address and valid port.");
        var transport = new PrivateRaidTransport();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(12));
        var socket = new TcpClient { NoDelay = true };
        try
        {
            await socket.ConnectAsync(address.Trim(), port, timeout.Token).ConfigureAwait(false);
            var peer = new Peer(socket); transport._host = peer;
            CoopMessage challenge = await CoopFraming.Read(socket.GetStream(), timeout.Token).ConfigureAwait(false);
            if (challenge.Kind != "challenge" || challenge.Text is null) throw new InvalidDataException("The host did not offer a private raid handshake.");
            await peer.Send(new CoopMessage { Kind = "proof", Proof = CoopCodec.Proof(code, challenge.Text) }, timeout.Token).ConfigureAwait(false);
            CoopMessage welcome = await CoopFraming.Read(socket.GetStream(), timeout.Token).ConfigureAwait(false);
            if (welcome.Kind != "welcome" || welcome.Seat is < 1 or > 2 || welcome.Text is null) throw new InvalidDataException(welcome.Text ?? "Room entry rejected.");
            transport.Seat = welcome.Seat; transport.RoomId = welcome.Text;
            _ = transport.Receive(peer, 0);
            return transport;
        }
        catch { socket.Dispose(); transport.Dispose(); throw; }
    }

    public bool Poll(out PrivateRaidPacket? packet) => _received.TryDequeue(out packet);

    public void Submit(CoopMessage message)
    {
        if (Hosting) Queue(0, message);
        else if (_host is not null) _ = SendSafe(_host, 0, message);
        else Queue(0, new CoopMessage { Kind = "disconnected", Text = "No connection to the room." });
    }

    public void SendTo(int seat, CoopMessage message)
    {
        if (!Hosting) throw new InvalidOperationException("Only the host routes room messages.");
        if (_peers.TryGetValue(seat, out Peer? peer)) _ = SendSafe(peer, seat, message);
    }
    public void Broadcast(CoopMessage message)
    {
        if (!Hosting) throw new InvalidOperationException("Only the host broadcasts accepted actions.");
        foreach ((int seat, Peer peer) in _peers) _ = SendSafe(peer, seat, message);
    }

    private void Queue(int seat, CoopMessage message)
    {
        if (_disposed) return;
        if (_received.Count >= 128) { if (_peers.TryGetValue(seat, out Peer? peer)) peer.Dispose(); return; }
        _received.Enqueue(new PrivateRaidPacket(seat, message));
    }
    private async Task AcceptLoop()
    {
        try
        {
            while (!_closed.IsCancellationRequested)
            {
                TcpClient socket = await _listener!.AcceptTcpClientAsync(_closed.Token).ConfigureAwait(false);
                socket.NoDelay = true;
                int seat;
                lock (_seatLock)
                {
                    seat = LobbySealed ? 0 : Enumerable.Range(1, 2).FirstOrDefault(x => !_reserved.Contains(x));
                    if (seat != 0) _reserved.Add(seat);
                }
                if (seat == 0) { socket.Dispose(); continue; }
                _ = AcceptPeer(socket, seat);
            }
        }
        catch (Exception error) when (error is IOException or SocketException or OperationCanceledException or ObjectDisposedException)
        { if (!_disposed) Queue(0, new CoopMessage { Kind = "disconnected", Text = error.Message }); }
    }
    private async Task AcceptPeer(TcpClient socket, int seat)
    {
        var peer = new Peer(socket);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(_closed.Token); timeout.CancelAfter(TimeSpan.FromSeconds(8));
        bool accepted = false;
        try
        {
            string nonce = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            await peer.Send(new CoopMessage { Kind = "challenge", Text = nonce }, timeout.Token).ConfigureAwait(false);
            CoopMessage proof = await CoopFraming.Read(socket.GetStream(), timeout.Token).ConfigureAwait(false);
            if (proof.Kind != "proof" || !CoopCodec.Verify(JoinCode, nonce, proof.Proof)) throw new InvalidDataException("Room code rejected.");
            if (LobbySealed || !_peers.TryAdd(seat, peer)) throw new InvalidDataException("The room has started.");
            accepted = true;
            await peer.Send(new CoopMessage { Kind = "welcome", Seat = seat, Text = RoomId }, timeout.Token).ConfigureAwait(false);
            Queue(seat, new CoopMessage { Kind = "connected", Seat = seat });
            await Receive(peer, seat).ConfigureAwait(false);
        }
        catch (Exception error) when (error is IOException or SocketException or OperationCanceledException or ObjectDisposedException or InvalidDataException)
        { if (accepted && !_disposed) Queue(seat, new CoopMessage { Kind = "disconnected", Text = error.Message }); }
        finally
        {
            _peers.TryRemove(seat, out _); lock (_seatLock) _reserved.Remove(seat); peer.Dispose();
        }
    }
    private async Task Receive(Peer peer, int seat)
    {
        try
        {
            while (!_closed.IsCancellationRequested)
                Queue(seat, await CoopFraming.Read(peer.Socket.GetStream(), _closed.Token).ConfigureAwait(false));
        }
        catch (Exception error) when (error is IOException or SocketException or OperationCanceledException or ObjectDisposedException or InvalidDataException)
        { if (!_disposed) Queue(seat, new CoopMessage { Kind = "disconnected", Text = error.Message }); }
    }
    private async Task SendSafe(Peer peer, int seat, CoopMessage message)
    {
        try { await peer.Send(message, _closed.Token).ConfigureAwait(false); }
        catch (Exception error) when (error is IOException or SocketException or OperationCanceledException or ObjectDisposedException or InvalidDataException)
        { peer.Dispose(); if (!_disposed) Queue(seat, new CoopMessage { Kind = "disconnected", Text = error.Message }); }
    }
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true; _closed.Cancel(); _listener?.Stop(); _host?.Dispose();
        foreach (Peer peer in _peers.Values) peer.Dispose();
        _peers.Clear();
    }
}
