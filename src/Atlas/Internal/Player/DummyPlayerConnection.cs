using Vintagestory.Common;
using Vintagestory.Server;
using Vintagestory.Server.Network;

namespace Atlas.Internal.Player;

/// <summary>The dummy network endpoints backing one headless test player.</summary>
/// <param name="TcpNetwork">The dummy network behind this player's TCP connection: the client side
/// sends further packets into it and reads the server's packets out of it, through
/// <c>EngineCompat.SendToServer</c> and <c>EngineCompat.TryReadFromServer</c>.</param>
/// <param name="TcpServer">The dummy server-side TCP socket installed in the server's
/// <c>MainSockets</c>, so a slot release can verify the slot still holds this player's socket
/// before nulling it (the slot may have been reclaimed by a later join).</param>
/// <param name="UdpServer">The dummy UDP server shared by every test player on the embedded
/// server (the engine hard-casts <c>UdpSockets[0]</c> for every singleplayer-type client, so
/// there can only be one).</param>
/// <param name="TcpSlot">The index this player's TCP socket occupies in the server's
/// <c>MainSockets</c> array, so a failed join can release exactly that slot.</param>
internal readonly record struct DummyPlayerConnection(
    DummyNetwork TcpNetwork,
    DummyTcpNetServer TcpServer,
    DummyUdpNetServer UdpServer,
    int TcpSlot);
