using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3StageOpeningTests
{
    [Fact]
    public void X3PreparesTheGroundImpulseUnlessAlreadyWalking()
    {
        var physics = Engine.PlayerPhysicsProfile.MegaManX3;
        Assert.False(physics.PauseOnAirTurn);
        Assert.True(physics.PrepareGroundJumpImpulse);
        Assert.True(physics.LaunchWalkingJumpImmediately);
        Assert.Equal(Math.Fixed.FixedSingle.FromSubpixels(0x553), physics.JumpSpeed);
        Assert.Equal(Math.Fixed.FixedSingle.FromSubpixels(0x40), physics.Gravity);
    }

    private static byte[] DecoderStart()
    {
        var ram = new byte[8192];
        ram[0xD1] = 4;
        ram[0xD3] = 1;
        ram[0x1FAE] = 5;
        ram[0x98] = 10;
        ram[0xF5] = 1;
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0xFB), 0x337);
        Convert.FromHexString("0201DA8132013F01").CopyTo(ram, 0x30);
        Convert.FromHexString("9DB4BEA23E9B8B996888").CopyTo(ram, 0x136);
        return ram;
    }

    [Fact]
    public void InterruptedResourceTaskRequiresTheCorrectCallChainAndDecodeState()
    {
        var ram = DecoderStart();
        Assert.Equal(239, X3StageOpening.ReadRemaining(ram));
        foreach (int offset in new[] { 0x1FAE, 0x1FB5, 0x1FB6, 0x1F18, 0x9D9, 0xD1, 0xD2,
            0xD3, 0x98, 0xF5, 0xFB, 0x30, 0x34, 0x136, 0x138, 0x13A })
        {
            ram[offset] ^= 1;
            Assert.Equal(0, X3StageOpening.ReadRemaining(ram));
            ram[offset] ^= 1;
        }
    }

    [Fact]
    public void NativeLimitsMatchAllFourCatfishTransitionTraces()
    {
        // Isolate the limit planner. Scroll and player coordinates here are
        // measured inputs. The separate level smoke computes them in-engine.
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "camera-limits.csv");
        var movies = File.ReadLines(path).Skip(1).Select(line => line.Split(',')).GroupBy(row => row[0]).ToArray();
        Assert.Equal(4, movies.Length);
        int samples = 0, sceneChanges = 0;
        foreach (var movie in movies)
        {
            var control = new NativeCameraBoundsControl();
            int previousFrame = -1;
            foreach (var row in movie)
            {
                int Read(int index) => int.Parse(row[index], System.Globalization.CultureInfo.InvariantCulture);
                var effective = new X2CameraLimits(Read(10), Read(11), Read(12), Read(13));
                var requested = new X2CameraLimits(Read(14), Read(15), Read(16), Read(17));
                int frame = Read(1);
                if (previousFrame < 0)
                    control.Initialize(effective, requested);
                else
                {
                    Assert.True(frame > previousFrame);
                    if (control.Requested != control.Effective)
                        Assert.Equal(previousFrame + 1, frame);
                    if (Read(3) != 0)
                    {
                        sceneChanges++;
                        control.Request(requested);
                    }
                    if (Read(2) != 0)
                        control.CompleteUpdate(Read(4), Read(5), Read(6), Read(7), Read(8), Read(9));
                    Assert.True(control.Effective == effective,
                        $"{movie.Key} at {frame}: {control.Effective}, expected {effective}.");
                    control.Request(requested);
                }
                previousFrame = frame;
                samples++;
            }
        }
        Assert.Equal(610, samples);
        Assert.Equal(2, sceneChanges);
    }

    [Fact]
    public void X3ReadyTaskMatchesAllCapturedClockStates()
    {
        byte[]? scene = null;
        if (Environment.GetEnvironmentVariable("XSHARP_TEST_X3_OPENING") is { Length: > 0 } folder)
        {
            scene = File.ReadAllBytes(Path.Combine(folder, "scene-memory.bin"));
            Assert.Equal("7BDFE0954EF5B120654354F0AF9C45D123D761742EFCE3FE94664966C0D194AB",
                Convert.ToHexString(SHA256.HashData(scene)));
        }
        var ready = new byte[8192];
        ready[0x1FAE] = 5;
        ready[0xD1] = 4;
        ready[0xD2] = 2;
        ready[0xD3] = 1;
        ready[0x1CF8] = 1;
        ready[0x1D02] = 10;
        for (int frame = 0; frame <= 239; frame++)
        {
            var task = new X3StageOpening(239 - frame);
            Assert.Equal(frame < 38 ? 0 : frame < 239 ? 2 : 4, task.Phase);
            Assert.Equal(frame is >= 29 and <= 37 ? (frame - 37) * 32 : 0, task.ScrollOffset);
            Assert.Equal(frame is >= 30 and <= 37 ? 32 : 0, task.CameraFillStep);
            Assert.Equal(frame < 37, task.AwaitingCameraFill);
            Assert.Equal(frame is >= 75 and < 239, task.HasReady);
            Assert.Equal(frame is >= 109 and < 239, task.Enabled);
            Assert.Equal(frame >= 76, task.DispatchEffects);
            // The graphics tail and all but the first music transfer visit
            // finish inside an existing pass of the task scanner.
            if (frame > 0)
                Assert.Equal(frame != 28 && (frame <= 38 || frame >= 75), task.StartsTask);
            if (task.HasReady)
            {
                if (frame > 75)
                {
                    ready[0x1CF9] = 1;
                    ready[0x1D04] = (byte)System.Math.Max(0, 108 - frame);
                    ready[0x1D0B] = (byte)task.Ticks;
                    BinaryPrimitives.WriteUInt16LittleEndian(ready.AsSpan(0x1D0C), (ushort)task.Script);
                    ready[0x1D0E] = 0x19;
                }
                Assert.Equal(239 - frame, X3StageOpening.ReadRemaining(ready));
            }
            if (scene == null) continue;
            var row = scene.AsSpan(frame * 8192, 8192);
            if (frame > 0)
            {
                byte previous = scene[(frame - 1) * 8192 + 0x9CB];
                Assert.Equal(unchecked((byte)(previous + (task.StartsTask ? 1 : 0))), row[0x9CB]);
                Assert.Equal(scene[0x9CC], row[0x9CC]);
            }
            Assert.Equal(row[0xD2], task.Phase);
            Assert.Equal(2560 + task.ScrollOffset, BinaryPrimitives.ReadUInt16LittleEndian(row[0x1E60..]));
            Assert.Equal(row[0xB4] & 15, task.Brightness);
            Assert.Equal(row[0x1CF8] != 0, task.HasReady);
            Assert.Equal(row[0x1D06] != 0, task.Enabled);
            if (frame < 3 || task.HasReady) Assert.Equal(239 - frame, X3StageOpening.ReadRemaining(row));
            if (frame is >= 76 and < 239)
            {
                Assert.Equal(task.Script, BinaryPrimitives.ReadUInt16LittleEndian(row[0x1D0C..]));
                Assert.Equal(task.Ticks, row[0x1D0B]);
                Assert.Equal(task.Image, row[0x1D0F] & 127);
            }
        }
    }
}
