using System.Security.Cryptography;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2PublishedListTests
{
    [Theory]
    [InlineData(0, 0, 1628)]
    [InlineData(16, 0, 1452)]
    [InlineData(16, 64, 1453)]
    public void ThePublishedHudAndCurrentDrawFlagsFeedTheCommand(byte reserved, byte flags, int expected)
    {
        byte[] memory = new byte[8192];
        memory[0xE4] = reserved;
        memory[0x9E6] = 1;
        memory[0x9E9] = flags;
        byte[] image = X2Cx4SpriteWorkTests.Image(1);
        var work = X2SpriteCommandClock.MeasurePublishedLists(memory, image);
        Assert.Equal(expected, work.DeviceCycles);
        Assert.Equal(1, work.Accepted);

        // The same pose in an inactive draw slot must not leak into this list.
        memory[0x9E6] = 0;
        Assert.Equal(0, X2SpriteCommandClock.MeasurePublishedLists(memory, image).Examined);
        memory[0xE8] = 1;
        Assert.Throws<NotSupportedException>(() => X2SpriteCommandClock.MeasurePublishedLists(memory, image));
        Assert.Throws<ArgumentException>(() => X2SpriteCommandClock.MeasurePublishedLists(memory.AsSpan(0, 8191), image));
    }

    [SlopeCaptureFact]
    public void AllSlopeListsReachTheirObservedPageWriteCommandWriteAndReturn()
    {
        string root = Environment.GetEnvironmentVariable("XSHARP_TEST_X2_LISTS")!;
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (image.Length % 0x8000 == 512) image = image[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(image)));

        using var lists = File.OpenRead(Path.Combine(root, "lists.bin"));
        using var samples = ReadSites(Path.Combine(root, "tasks.csv")).GetEnumerator();
        byte[] memory = new byte[8192];
        for (int visit = 1; visit <= 568; visit++)
        {
            lists.ReadExactly(memory);
            var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(Next(0xD36D));
            var work = X2SpriteCommandClock.MeasurePublishedLists(memory, image);
            var prepared = X2SpriteCommandClock.PrepareLists(clock, memory, memory[0x9E6] != 0, memory.AsSpan(0xE8, 6));
            Assert.False(prepared.AwaitingSample);
            Assert.Equal(Next(0x7E2680), clock.MasterCycles);
            var command = X2SpriteCommandClock.Run(clock, work, previousResident: true, commandResident: true);
            Assert.Equal(After(Next(0x7E26B4), 40), command.PageSelected);
            Assert.Equal(After(Next(0x7E26C0), 54), command.CommandStarted);
            Assert.Equal(Next(0xD2AA), clock.MasterCycles);
            if (visit == 322)
                Assert.Equal((8889, 13, 118), (work.DeviceCycles, command.PageReads, command.CommandReads));
            if (visit is 351 or 352)
                Assert.Equal((10159, 135), (work.DeviceCycles, command.CommandReads));
        }

        Assert.False(samples.MoveNext());
        Assert.Equal(lists.Length, lists.Position);

        long Next(int expected)
        {
            Assert.True(samples.MoveNext());
            Assert.Equal(expected, samples.Current.Pc);
            return samples.Current.Tick;
        }

        static long After(long tick, int cycles)
        {
            var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(tick);
            clock.AdvanceCpuWork(cycles);
            return clock.MasterCycles;
        }
    }

    private static IEnumerable<(int Pc, long Tick)> ReadSites(string path)
    {
        foreach (string line in File.ReadLines(path).Skip(1))
        {
            string[] row = line.Split(',');
            int pc = int.Parse(row[1]);
            if (pc is 0xD36D or 0x7E2680 or 0x7E26B4 or 0x7E26C0 or 0xD2AA)
                yield return (pc, long.Parse(row[2]));
        }
    }

    private sealed class SlopeCaptureFactAttribute : FactAttribute
    {
        public SlopeCaptureFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_LISTS")) ||
                string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_X2_LISTS to the private Slope Jumps list capture and supply X2 USA.";
        }
    }
}
