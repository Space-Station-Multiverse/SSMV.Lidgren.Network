using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;

namespace Lidgren.Network
{
    /// <summary>
    /// Browser (WebSocket) socket shim for Lidgren. WebAssembly has no UDP sockets, so a client
    /// NetPeer that runs in-browser tunnels its datagrams through the browser's WebSocket (see
    /// SSMV.WebClient). This is purely additive: when no shim is installed, Lidgren behaves exactly
    /// as before with real sockets.
    ///
    /// The shim speaks in Lidgren datagrams: the browser-side transport relays them to/from the
    /// real game server via a server-side WebSocket->UDP bridge, so the server sees a normal client.
    /// </summary>
    public interface INetSocketShim
    {
        /// <summary>The remote address all datagrams appear to come from (the game server address).</summary>
        IPEndPoint RemoteEndPoint { get; }

        /// <summary>Sends a datagram. Returns bytes accepted (>=0).</summary>
        int Send(byte[] data, int offset, int length);

        /// <summary>Non-blocking dequeue of an inbound datagram (copies into <paramref name="buffer"/>).
        /// Returns bytes copied, 0 if empty.</summary>
        int TryReceive(byte[] buffer, out IPEndPoint from);

        /// <summary>True while there is inbound data queued (used instead of Socket.Poll/Available).</summary>
        bool HasData { get; }
    }

    /// <summary>
    /// Static registration point the wire/NetManager plumbing uses. Keeping this static (like
    /// NetFastSocket) lets the shim be routed cheaply without threading a reference through every
    /// Lidgren call site. A single process has a single game connection (client), so one shim is
    /// sufficient.
    /// </summary>
    public static class NetSocketShimHub
    {
        /// <summary>The active browser socket shim, or null for real sockets.</summary>
        public static INetSocketShim? Active { get; set; }

        public static void Install(INetSocketShim shim) => Active = shim;

        public static void Uninstall() => Active = null;
    }
}
