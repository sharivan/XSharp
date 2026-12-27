using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2RisingDustStageTests
{
    // Synthetic ordinary stage with one steady weather owner and a rising
    // effect whose preset has already been consumed by $03:EACB.
    private static byte[] Admission()
    {
        var memory = new byte[X2SceneMemory.BytesPerFrame];
        memory[0xD0] = 2;
        memory[0xD1] = memory[0xD2] = memory[0x1F23] = 4;
        memory[0x30] = memory[0x1E62] = 2;
        memory[0x31] = 1;
        const int p = X2SceneMemory.PlayerAddress;
        memory[p + 1] = 2;
        memory[p + 0x50] = memory[p + 16] = 255;
        memory[p + 0x6F] = 0x49;
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(p + 0x31), 0x9609);
        memory[p + 0x27] = memory[0x1FD1] = 16;

        const int owner = 0x1818;
        memory[owner] = 1;
        memory[owner + 1] = 2;
        memory[owner + 3] = memory[owner + 11] = 4;
        memory[owner + 10] = 0x19;
        memory[owner + 16] = 24;

        const int slot = 0x1838;
        memory[slot] = memory[slot + 1] = 1;
        memory[slot + 2] = memory[slot + 10] = 0x10;
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(slot + 5), 400);
        memory[slot + 7] = 128;
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(slot + 8), 900);
        memory[slot + 14] = 0x81;
        memory[slot + 17] = 0x34;
        memory[slot + 19] = 5;
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(slot + 20), 0xC69B);
        memory[slot + 22] = 0x17;
        memory[slot + 23] = 0x83;
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(slot + 28), 0x0100);
        return memory;
    }

    private static X2NormalStageTasks Import(byte[] memory) =>
        new(new(), memory, [0x40, 0x80, 0x20, 8, 4, 1], new(4, 0, 0, 0, 0, 0, 13, 13, 24, 171));

    [Fact]
    public void AResumedPriorityZeroParticleIsDistinctFromStationaryWallDust()
    {
        var tasks = Import(Admission());
        var particle = tasks.ReadEffect(1);
        Assert.NotNull(particle);
        Assert.Equal(400, particle.Value.X);
        Assert.Equal((900 << 8) | 128, particle.Value.YRaw);
        Assert.Equal(new X2WallDustOriginalState(5, 0, 0x83, 0xC69B), particle.Value.Animation);
        Assert.True(particle.Value.Visible);
    }

    [Theory]
    [InlineData(2, 0)]
    [InlineData(11, 0x14)]
    [InlineData(17, 0)]
    [InlineData(26, 1)]
    [InlineData(29, 2)]
    public void ALookalikeOutsideTheRisingProfileIsStillUnsupported(int field, byte value)
    {
        var memory = Admission();
        memory[0x1838 + field] = value;
        Assert.Throws<NotSupportedException>(() => Import(memory));
    }
}
