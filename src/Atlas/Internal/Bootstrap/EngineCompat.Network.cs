using System.Reflection;
using System.Reflection.Emit;
using Vintagestory.API.Common;
using Vintagestory.Client.NoObf;
using Vintagestory.Common;

namespace Atlas.Internal.Bootstrap;

/// <summary>The dummy network and particle-decoding touchpoints of <see cref="EngineCompat"/>.</summary>
/// <remarks>1.23 changed what <c>DummyTcpNetClient</c> exposes (<c>ReadMessage</c> became
/// <c>TryReadMessage</c>, <c>Send</c> became <c>SendUncompressed</c>, and <c>NetIncomingMessage</c>
/// turned from a class into a struct), but the <c>DummyNetwork</c> queues, their locks and
/// <c>DummyNetworkPacket</c> it wraps are identical on every supported version. Atlas drives
/// those directly, so no client-surface member is named anywhere.</remarks>
internal static partial class EngineCompat
{
    private static readonly Lazy<FieldInfo> LazyServerReceiveBufferLockField = new(() =>
        ResolveNonPublicInstanceField(
            typeof(DummyNetwork),
            "ServerReceiveBufferLock",
            typeof(MonitorObject),
            ShortGameVersion,
            "Atlas cannot send packets from a test player to the server."));

    private static readonly Lazy<Action<IParticlePropertiesProvider, byte[], IWorldAccessor>> LazyParticleFromBytes = new(BindParticleFromBytes);

    /// <summary>Enqueues one serialized client packet into the server's receive buffer of
    /// <paramref name="network"/>, under the engine's own lock for it: what the dummy client's
    /// send does on every version.</summary>
    /// <param name="network">The dummy connection's network.</param>
    /// <param name="data">The serialized <c>Packet_Client</c>, sent uncompressed.</param>
    public static void SendToServer(DummyNetwork network, byte[] data)
    {
        object gate = LazyServerReceiveBufferLockField.Value.GetValue(network)!;
        var buffer = (Queue<object>)LazyServerReceiveBufferField.Value.GetValue(network)!;
        lock (gate)
        {
            buffer.Enqueue(new DummyNetworkPacket { Data = data, Length = data.Length });
        }
    }

    /// <summary>Dequeues the next packet the server sent to the client side of
    /// <paramref name="network"/>, under the engine's own lock for it.</summary>
    /// <param name="network">The dummy connection's network.</param>
    /// <param name="data">The packet's buffer (its valid part is <paramref name="length"/> bytes),
    /// or an empty array when nothing was queued.</param>
    /// <param name="length">The number of valid bytes in <paramref name="data"/>.</param>
    /// <returns><see langword="true"/> when a packet was dequeued.</returns>
    public static bool TryReadFromServer(DummyNetwork network, out byte[] data, out int length)
    {
        object gate = LazyClientReceiveBufferLockField.Value.GetValue(network)!;
        var buffer = (Queue<object>)LazyClientReceiveBufferField.Value.GetValue(network)!;
        lock (gate)
        {
            if (buffer.Count > 0)
            {
                var packet = (DummyNetworkPacket)buffer.Dequeue();
                data = packet.Data;
                length = packet.Length;
                return true;
            }
        }

        data = [];
        length = 0;
        return false;
    }

    /// <summary>Reads a particle provider's own bytes the way the loaded engine's client does:
    /// through the <c>BinarySpanReader</c> overload when the interface has one (1.23, where the
    /// <c>BinaryReader</c> overload is obsolete as an error and silently reads nothing for a
    /// provider that only overrides the span one), through the <c>BinaryReader</c> overload
    /// otherwise.</summary>
    /// <param name="provider">The freshly created provider.</param>
    /// <param name="data">The packet's particle bytes.</param>
    /// <param name="world">The world the provider resolves blocks and items against.</param>
    public static void ReadParticleProvider(IParticlePropertiesProvider provider, byte[] data, IWorldAccessor world)
        => LazyParticleFromBytes.Value(provider, data, world);

    private static Action<IParticlePropertiesProvider, byte[], IWorldAccessor> BindParticleFromBytes()
    {
        Type? readerType = typeof(IParticlePropertiesProvider).Assembly.GetType("Vintagestory.API.Datastructures.BinarySpanReader");
        MethodInfo? span = readerType == null
            ? null
            : typeof(IParticlePropertiesProvider).GetMethod("FromBytes", [readerType.MakeByRefType(), typeof(IWorldAccessor)]);
        if (span != null)
        {
            // A ref struct cannot be handled by plain reflection, so a small dynamic method builds
            // it over the byte array and makes the call.
            ConstructorInfo ctor = readerType!.GetConstructor([typeof(ReadOnlySpan<byte>)])
                ?? throw new Api.AtlasSetupException(
                    $"BinarySpanReader(ReadOnlySpan<byte>) is missing on game {ShortGameVersion}, so Atlas cannot decode the particles a test player receives.");
            MethodInfo implicitSpan = typeof(ReadOnlySpan<byte>).GetMethod("op_Implicit", [typeof(byte[])])
                ?? throw new Api.AtlasSetupException(
                    $"ReadOnlySpan<byte> has no implicit conversion from byte[] on this runtime (game {ShortGameVersion}), so Atlas cannot decode the particles a test player receives.");
            var method = new DynamicMethod(
                "AtlasParticleFromBytes",
                typeof(void),
                [typeof(IParticlePropertiesProvider), typeof(byte[]), typeof(IWorldAccessor)],
                typeof(EngineCompat).Module,
                skipVisibility: true);
            ILGenerator il = method.GetILGenerator();
            LocalBuilder local = il.DeclareLocal(readerType);
            il.Emit(OpCodes.Ldloca_S, local);
            il.Emit(OpCodes.Ldarg_1);
            il.Emit(OpCodes.Call, implicitSpan);
            il.Emit(OpCodes.Call, ctor);
            il.Emit(OpCodes.Ldarg_0);
            il.Emit(OpCodes.Ldloca_S, local);
            il.Emit(OpCodes.Ldarg_2);
            il.Emit(OpCodes.Callvirt, span);
            il.Emit(OpCodes.Ret);
            return (Action<IParticlePropertiesProvider, byte[], IWorldAccessor>)method.CreateDelegate(
                typeof(Action<IParticlePropertiesProvider, byte[], IWorldAccessor>));
        }

        MethodInfo legacy = typeof(IParticlePropertiesProvider).GetMethod("FromBytes", [typeof(BinaryReader), typeof(IWorldAccessor)])
            ?? throw new Api.AtlasSetupException(
                $"IParticlePropertiesProvider has neither FromBytes(BinarySpanReader, IWorldAccessor) nor " +
                $"FromBytes(BinaryReader, IWorldAccessor) on game {ShortGameVersion}, so Atlas cannot decode the particles a test player receives.");
        var read = (Action<IParticlePropertiesProvider, BinaryReader, IWorldAccessor>)Delegate.CreateDelegate(
            typeof(Action<IParticlePropertiesProvider, BinaryReader, IWorldAccessor>), legacy);
        return (provider, data, world) =>
        {
            using var reader = new BinaryReader(new MemoryStream(data));
            read(provider, reader, world);
        };
    }
}
