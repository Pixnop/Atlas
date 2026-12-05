using Atlas.Internal.Bootstrap;
using Vintagestory.API.Common.Entities;

namespace Atlas.Engine.Tests;

/// <summary>Round-trips an <see cref="EntityPos"/> through the engine's serializer and
/// <c>EngineCompat.ReadEntityPos</c>, without a booted world: on 1.23 the reader bridge throws
/// when its stream's buffer is not publicly visible.</summary>
[Trait("Category", "E2E")]
public class EntityPosReadTests
{
    [Fact]
    public void ReadEntityPos_Should_RestoreThePosition_When_GivenSerializedBytes()
    {
        var source = new EntityPos(10.5, 64, -3.25, 1.5f, 0.5f, 0.25f);
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, leaveOpen: true))
        {
            source.ToBytes(writer);
        }

        var target = new EntityPos();
        EngineCompat.ReadEntityPos(target, stream.ToArray());

        Assert.Equal(10.5, target.X);
        Assert.Equal(64, target.Y);
        Assert.Equal(-3.25, target.Z);
        Assert.Equal(1.5f, target.Yaw);
    }
}
