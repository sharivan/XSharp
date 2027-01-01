using System.Buffers.Binary;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3CameraSequenceTests
{
    [Fact]
    public void AMeasuredSceneCannotPopulateUnpublishedInputsOrHideStaleSlots()
    {
        var (_, expected) = Setup();
        var boot = expected.ToArray();
        expected[0xD19] = 4;
        expected[0xA2] = 3;
        var inputs = new ActorInputs(expected, boot, 1);
        Assert.NotSame(expected, inputs.Memory);
        Assert.NotSame(boot, inputs.Memory);
        Assert.Equal((0, 0), (inputs.Memory[0xD19], inputs.Memory[0xA2]));
        Assert.True(inputs.Occupied(0xD18));
        inputs.Memory[0xA2] = 1;
        Assert.Equal(3, expected[0xA2]);
        Assert.Equal(0, boot[0xA2]);
    }

    // A fresh target per visit prevents a new dependency from silently
    // reading an observed actor byte that no producer has accounted for.
    private sealed class ActorInputs
    {
        internal byte[] Expected { get; }
        internal byte[] Memory { get; } = new byte[8192];

        // $02:D832 checks the entire word even for an inactive first byte.
        internal bool Occupied(int slot) => BinaryPrimitives.ReadUInt16LittleEndian(Expected.AsSpan(slot)) != 0;

        internal ActorInputs(byte[] expected, ReadOnlySpan<byte> boot, int sample)
        {
            Assert.Equal(Memory.Length, expected.Length);
            Expected = expected;
            // The saved stack base and stage persist. The active player
            // dispatcher returns to $00:998C, even on a suspended start.
            Memory[0x30] = 3;
            Memory[0x9CE] = 255;
            Memory[0xC3] = boot[0xC3];
            Memory[0x1FAE] = boot[0x1FAE];
            boot.Slice(0x36, 2).CopyTo(Memory.AsSpan(0x36));
            BinaryPrimitives.WriteUInt16LittleEndian(Memory.AsSpan(0x13C), 0x998B);
            // Other tasks and ports must be idle on the supported paths.
            ReadOnlySpan<int> guards = [0x30, 0x36, 0x37, 0x40, 0x50, 0x70, 0x80, 0x90, 0xA0, 0xC3, 0xF5,
                0x13C, 0x13D, 0x8DF, 0x8E6, 0x8ED, 0x8F4, 0x8FB, 0x9CE, 0x9D0, 0x9D1, 0x9D5, 0x1F36, 0x1F5D, 0x1F63, 0x1F66, 0x1F67, 0x1F69,
                0x1F6A, 0x1F6B, 0x1F6C, 0x1F75, 0x1FAE];
            foreach (int address in guards)
                if (Memory[address] != expected[address])
                    Assert.Fail($"Input {sample} at ${address:X4}, expected {expected[address]}, got {Memory[address]}.");
        }
    }
}
