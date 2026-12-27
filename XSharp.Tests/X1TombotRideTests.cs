using System.Buffers.Binary;
using System.IO.Compression;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1TombotRideTests
{
    [Fact]
    public void FirstTurnLoadsTheSelectorPairAndLaterRetargetUsesTheSavedDirection()
    {
        // Drive just the controller. Supply X's target and the native update
        // boundary from the trace. The continuous audit checks both independently.
        using var trace = new GZipStream(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs", "parity", "penguin-stage-ride-armor", "native", "scene.bin.gz")), CompressionMode.Decompress);
        const int slot = 0xF68;
        var ram = new byte[8192];
        var body = new X1TombotControl();
        int previous = -1, samples = 0, turns = 0;
        ushort Word(int p) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(p));
        FixedSingle Position(int p) => FixedSingle.FromSubpixels(Word(p + 1) * 256 + ram[p]);
        for (int frame = 0; frame <= 213; ++frame)
        {
            trace.ReadExactly(ram);
            if (frame < 98)
                continue;
            Assert.Equal(0x3A, ram[slot + 10]);
            var target = new Vector(Position(0xBAC), Position(0xBAF));
            var origin = new Vector(Position(slot + 4), Position(slot + 7));
            if (previous < 0)
                body.Initialize(origin, target);
            else if (ram[0xB9C] != previous)
                body.Advance(target, ram[0xB9C], slot >> 5, null!);
            previous = ram[0xB9C];
            if (body.TurnPending)
            {
                ++turns;
                Assert.Equal(4, body.Angle);
                Assert.Equal((204, -154), ((int)body.Horizontal, (int)body.Upward));
            }
            Assert.Equal((frame, origin), (frame, body.Origin));
            Assert.Equal((frame, unchecked((short)Word(slot + 26)), unchecked((short)Word(slot + 28))),
                (frame, body.Horizontal, body.Upward));
            Assert.Equal((ram[slot + 1], ram[slot + 2], ram[slot + 52], ram[slot + 53]),
                (body.Phase, body.Subphase, body.Counter, body.Interval));
            Assert.Equal((ram[slot + 54], ram[slot + 55] != 0, (ram[slot + 17] & 64) != 0),
                (body.Angle, body.TurnPending, body.Right));
            Assert.Equal((Word(slot + 20), ram[slot + 19], ram[slot + 23] & 127),
                (body.Animation.ScriptAddress, body.Animation.Remaining, (int)body.Animation.Frame));
            samples++;
        }
        Assert.Equal((116, 1), (samples, turns));
    }

    [Fact]
    public void LaterTurnRequestPreservesVelocityAndTheNewTargetAngle()
    {
        var body = new X1TombotControl();
        body.Initialize((100, 100), (300, 100), true, true);
        for (int i = 1; i <= 62; i++)
            body.Advance((300, 100), i, 3, null!);
        Assert.False(body.TurnPending);
        var prior = body.Velocity;
        for (int i = 63; i <= 95; i++)
            body.Advance((0, 100), i, 3, null!);
        Assert.True(body.TurnPending);
        Assert.InRange((int)body.Angle, 16, 31);
        Assert.Equal(prior, body.Velocity);
    }
}
