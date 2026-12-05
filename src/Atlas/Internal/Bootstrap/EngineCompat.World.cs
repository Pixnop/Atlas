using System.Reflection;
using Atlas.Api;
using Atlas.Internal.Rollback;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;

namespace Atlas.Internal.Bootstrap;

/// <summary>World touchpoints of <see cref="EngineCompat"/>: the worldgen seed, schematic
/// placement and <see cref="EntityPos"/> deserialization. Same rules as the main file, see ADR
/// 0003.</summary>
internal static partial class EngineCompat
{
    private const string SchematicPlacementDataTypeName = "Vintagestory.Datastructures.SchematicPlacementData";

    private static readonly Lazy<System.Func<IWorldManagerAPI, int>> LazyWorldgenSeed = new(() =>
    {
        // 1.23 splits the seed: World.Seed turns random per world and the configured one moves
        // to SeedWorldgen. Before that, WorldManager.Seed is the configured seed.
        Type type = typeof(IWorldManagerAPI);
        PropertyInfo property = type.GetProperty("SeedWorldgen", BindingFlags.Public | BindingFlags.Instance)
            ?? type.GetProperty("Seed", BindingFlags.Public | BindingFlags.Instance)
            ?? throw new AtlasSetupException(
                $"Engine member 'IWorldManagerAPI.Seed' was not found on game version {ShortGameVersion}: " +
                "Atlas cannot read the world generation seed on this engine.");
        return manager => (int)property.GetValue(manager)!;
    });

    private static readonly Lazy<System.Func<BlockSchematic, IBlockAccessor, IServerWorldAccessor, BlockPos, EnumReplaceMode, int>>
        LazyPlaceSchematic = new(ResolvePlaceSchematic);

    private static readonly Lazy<Action<EntityPos, BinaryReader>> LazyReadEntityPos = new(() =>
    {
        // Obsolete-as-error on 1.23 (it forwards to a span overload), present on every version.
        MethodInfo method = typeof(EntityPos).GetMethod("FromBytes", [typeof(BinaryReader)])
            ?? throw new RollbackUnsupportedException(
                $"Engine member 'EntityPos.FromBytes(BinaryReader)' was not found on game version " +
                $"{ShortGameVersion}: Atlas cannot restore a player's position on this engine.",
                RollbackDegradeReason.EngineDrift);
        return (Action<EntityPos, BinaryReader>)Delegate.CreateDelegate(
            typeof(Action<EntityPos, BinaryReader>), method);
    });

    /// <summary>Reads the world generation seed: the value <c>WorldOptions.Seed</c> configured.
    /// On 1.23 that is <c>SeedWorldgen</c> (<c>World.Seed</c> is random per world there), before
    /// 1.23 it is <c>WorldManager.Seed</c>.</summary>
    /// <param name="api">The server API of a booted world.</param>
    /// <returns>The world generation seed.</returns>
    public static int WorldgenSeedOf(ICoreServerAPI api) => LazyWorldgenSeed.Value(api.WorldManager);

    /// <summary>Places <paramref name="schematic"/>, blocks, block entities, stored entities and
    /// decors, whichever API shape the engine has: one <c>Place(SchematicPlacementData)</c> that
    /// places decors itself (1.23), or <c>Place</c> with five arguments plus a separate
    /// <c>PlaceDecors</c>. Not boot-validated: only schematic placement needs it.</summary>
    /// <param name="schematic">A loaded and initialised schematic.</param>
    /// <param name="accessor">The block accessor to place through.</param>
    /// <param name="world">The server world.</param>
    /// <param name="origin">Where the schematic's minimum corner goes.</param>
    /// <param name="mode">The replace mode.</param>
    /// <returns>The number of blocks placed.</returns>
    public static int PlaceSchematic(
        BlockSchematic schematic,
        IBlockAccessor accessor,
        IServerWorldAccessor world,
        BlockPos origin,
        EnumReplaceMode mode)
        => LazyPlaceSchematic.Value(schematic, accessor, world, origin, mode);

    /// <summary>Reads a serialized position into an existing <see cref="EntityPos"/>.</summary>
    /// <param name="pos">The position instance to overwrite.</param>
    /// <param name="bytes">The bytes <c>EntityPos.ToBytes</c> wrote.</param>
    public static void ReadEntityPos(EntityPos pos, byte[] bytes)
    {
        // On 1.23 FromBytes(BinaryReader) forwards to a span reader that calls GetBuffer() on a
        // MemoryStream base stream, which throws unless the buffer is publicly visible.
        using var reader = new BinaryReader(new MemoryStream(bytes, 0, bytes.Length, writable: false, publiclyVisible: true));
        LazyReadEntityPos.Value(pos, reader);
    }

    private static System.Func<BlockSchematic, IBlockAccessor, IServerWorldAccessor, BlockPos, EnumReplaceMode, int>
        ResolvePlaceSchematic()
    {
        Type schematicType = typeof(BlockSchematic);
        MethodInfo? single = schematicType.GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .FirstOrDefault(m => m.Name == "Place" && m.GetParameters() is [{ ParameterType.FullName: SchematicPlacementDataTypeName }]);
        if (single != null)
        {
            Type dataType = single.GetParameters()[0].ParameterType;
            ConstructorInfo ctor = dataType.GetConstructor([typeof(IBlockAccessor), typeof(IServerWorldAccessor)])
                ?? throw MissingPlacement(SchematicPlacementDataTypeName + " constructor");
            Action<object, object> setStartPos = ResolveSetter(dataType, "StartPos");
            Action<object, object> setMode = ResolveSetter(dataType, "ReplaceMode");

            return (schematic, accessor, world, origin, mode) =>
            {
                object data = ctor.Invoke([accessor, world]);
                setStartPos(data, origin);
                setMode(data, mode);
                return (int)single.Invoke(schematic, BindingFlags.DoNotWrapExceptions, null, [data], null)!;
            };
        }

        Type[] placeParameters =
            [typeof(IBlockAccessor), typeof(IWorldAccessor), typeof(BlockPos), typeof(EnumReplaceMode), typeof(bool)];
        MethodInfo place = schematicType.GetMethod("Place", placeParameters)
            ?? throw MissingPlacement("BlockSchematic.Place");
        MethodInfo placeDecors = schematicType.GetMethod("PlaceDecors", [typeof(IBlockAccessor), typeof(BlockPos)])
            ?? throw MissingPlacement("BlockSchematic.PlaceDecors");
        return (schematic, accessor, world, origin, mode) =>
        {
            int placed = (int)place.Invoke(schematic, BindingFlags.DoNotWrapExceptions, null, [accessor, world, origin, mode, true], null)!;
            placeDecors.Invoke(schematic, BindingFlags.DoNotWrapExceptions, null, [accessor, origin], null);
            return placed;
        };
    }

    private static Action<object, object> ResolveSetter(Type type, string name)
    {
        if (type.GetProperty(name) is { SetMethod: not null } property)
        {
            return (target, value) => property.SetValue(target, value);
        }

        FieldInfo field = type.GetField(name) ?? throw MissingPlacement($"{type.Name}.{name}");
        return field.SetValue;
    }

    private static AtlasSetupException MissingPlacement(string member)
        => new($"Engine member '{member}' was not found on game version {ShortGameVersion}: " +
               "Atlas cannot place schematics on this engine.");
}
