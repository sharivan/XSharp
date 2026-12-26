using System.Buffers.Binary;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public sealed class WallKickCaptureTests
{
    private const string X2 = "XSHARP_TEST_X2_CAPTURES";
    private const string X3 = "XSHARP_TEST_X3_CAPTURES";

    [BizHawkCaptureTheory(X2)]
    [InlineData("Moth Stage (begin with neons)", 4, 48)]
    [InlineData("Moth Stage (begin with burner)", 4, 42)]
    [InlineData("Moth Stage (capsule)", 6, 72)]
    [InlineData("Moth Stage (slope jumps)", 4, 48)]
    public void X2WallKickImagesAndTimers(string movie, int requests, int cells) =>
        CheckMovie(X2, movie, requests, cells);

    [BizHawkCaptureTheory(X3)]
    [InlineData("Tornado Fang", 1, 12)]
    [InlineData("Catfish Stage (begin)", 11, 132)]
    [InlineData("Catfish Stage (neons to heart tank)", 7, 80)]
    [InlineData("Catfish Stage (heart tank)", 2, 24)]
    [InlineData("Catfish Stage (climbing to body armor)", 14, 168)]
    public void X3WallKickImagesAndTimers(string movie, int requests, int cells) =>
        CheckMovie(X3, movie, requests, cells);

    private static void CheckMovie(string variable, string movie, int requests, int cells)
    {
        using var frames = File.OpenRead(Path.Combine(Environment.GetEnvironmentVariable(variable)!, movie, "scene-memory.bin"));
        byte[] sample = new byte[8192];
        int task = -1, age = 0, observedRequests = 0, observedCells = 0;
        bool shooting = false;
        while (frames.Position < frames.Length)
        {
            frames.ReadExactly(sample);
            if (task == sample[0x9CB])
                continue;
            task = sample[0x9CB];
            if (sample[0x9DA] != 0x10)
            {
                age = 0;
                continue;
            }
            if (sample[0x9DB] == 0)
            {
                // Including a second wall jump requested during the previous one.
                observedRequests++;
                age = 1;
                continue;
            }
            if (age == 0)
                continue;
            if (++age == 2)
            {
                int script = BinaryPrimitives.ReadUInt16LittleEndian(sample.AsSpan(0x9EC));
                shooting = script == (variable == X2 ? 0xA601 : 0xD02B);
                if (!shooting)
                    Assert.Equal(variable == X2 ? 0xA5EE : 0xD018, script);
            }
            Assert.InRange(age, 2, 13);
            Assert.Equal(age < 6 ? 2 : 4, sample[0x9DB]);
            var pose = Player.WallKickPose(age, shooting);
            Assert.Equal(sample[0x9EF] & 127, pose.Image);
            Assert.Equal(sample[0x9EB], pose.Ticks);
            observedCells++;
        }

        Assert.Equal(requests, observedRequests);
        Assert.Equal(cells, observedCells);
    }
}
