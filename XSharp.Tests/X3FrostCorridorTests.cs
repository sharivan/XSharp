using System.Globalization;
using XSharp.Engine.Parity;
using Xunit;
using static XSharp.Tests.X3EventClockTests;

namespace XSharp.Tests;

public sealed class X3FrostCorridorTests
{
    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the reviewed X3 source.";
        }
    }

    private static int[][] Read(string name) =>
        File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", $"x3-frost-{name}.csv"))
            .Skip(1).Select(line => line.Split(',').Select(n => int.Parse(n, CultureInfo.InvariantCulture)).ToArray()).ToArray();

    private static readonly int[][] Tasks = Read("tasks");
    private static readonly ILookup<int, int[]> Records = Read("records").ToLookup(row => row[0]);

    // Rebuild only the inputs consumed from $9C54 on. No observed CPU
    // work, device counts or post-transfer lengths enter the scheduler.
    internal static byte[] SetupCrossing() => Setup(Tasks.Single(row => row[0] == 160));

    private static byte[] Setup(int[] row)
    {
        byte[] m = X3MeterClockTests.Setup([21, 22, 0, 14, 90, 2, 2]);
        Set(m, 0x13A, 0xCCCC);
        m[0x1FAE] = 5;
        m[0x1F64] = 1;
        Set(m, 0x1E58, 0x0201);
        Set(m, 0x1E98, 0x0E01);
        Set(m, 0x1E7A, row[1]);
        Set(m, 0x1E5D, row[2]);
        Set(m, 0x1E7C, 1024);
        Set(m, 0x1E60, 1024);
        Set(m, 0x1EBA, row[3]);
        Set(m, 0x1E9D, row[4]);
        Set(m, 0x1EBC, 256);
        Set(m, 0x1EA0, 256);
        for (int i = 0; i < 15; i++)
            m[0xD18 + i * 64] = (byte)((row[5] >> i) & 1);
        m[0xA2] = (byte)row[6];
        for (int i = 0; i < 3 && row[7 + i] != 0; i++)
        {
            Set(m, 0x503 + 8 * i, row[7 + i]);
            m[0xA4] += 8;
        }
        Set(m, 0xA6, row[10]);
        Set(m, 0xA8, 0x4100);
        Set(m, 0xAA, 0x4100);
        m[0x9D3] = (byte)row[11];
        m[0x9D4] = (byte)row[12];
        if (row[11] != row[12]) m[0x9A2 + row[12]] = (byte)row[13];
        m[0x9CB] = (byte)row[14];
        m[0x9CF] = (byte)row[15];

        int[][] records = Records[row[0]].ToArray();
        foreach (var actor in records)
        {
            int slot = actor[1];
            m[slot] = 1;
            m[slot + 10] = (byte)actor[2];
            m[slot + 14] = 0x81;
            m[slot + 22] = (byte)actor[3];
            m[slot + 23] = (byte)actor[4];
            m[slot + 17] = (byte)actor[5];
            Set(m, slot + 8, actor[6]);
        }
        int index = 0;
        for (int group = 0; group < 6; group++)
        {
            if (group == 3) index += 3; // Two upgrades and player, between the list banks.
            m[0xE8 + group] = (byte)row[16 + group];
            for (int n = 0; n < row[16 + group]; n++)
                Set(m, 0x700 + group * 64 + n * 2, records[index++][1]);
        }
        Assert.Equal(records.Length, index);
        return m;
    }

    private static X3SpriteTaskResume Run(SnesNtscCpuClock clock, int[] row, X3Cx4Program? program = null)
    {
        byte[] m = Setup(row);
        var strips = X3CameraStripClock.FromOrdinaryScan(m);
        Assert.Equal(row[10], strips.QueueBytes);
        var result = X3TaskReturnClock.ResumeFromCameraEvents(clock, m, Catfish, strips.Payloads,
            new(0x4100), new(0x4100), portReady: true, program: program);
        Assert.Equal(row[24], result.Meters.ReservedSprites);
        var sprites = result.Sprites;
        Assert.Equal(Records[row[0]].Select(r => (r[1], r[2])), sprites.Records.Select(r => (r.Slot, (int)r.Event)));
        Assert.Equal(row[29], sprites.Task.NormalHandler.DmaTransfers);
        Assert.Equal(row[30], sprites.Task.NormalHandler.PayloadBytes);
        return sprites;
    }

    [Fact]
    public void ImmediateReadyControlMatchesEverySubmissionAndNormalTransfer()
    {
        Assert.Equal(26, Tasks.Length);
        Assert.Equal(310, Records.Sum(group => group.Count()));
        foreach (var row in Tasks)
        {
            var sprites = Run(BeforeVBlank(56000), row);
            Assert.Equal(row[23], sprites.CpuToFinalPoll);
            Assert.Null(sprites.Command);
            Assert.Null(sprites.Task.DiscardedPost);
        }
    }

    [SourceFact]
    public void CommandWaitReflectsAllTheSubmittedComponents()
    {
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        foreach (var row in Tasks)
        {
            var sprites = Run(BeforeVBlank(56000), row, new X3Cx4Program(image));
            var cmd = sprites.Command!.Value;
            Assert.Equal(new Cx4SpriteWork(row[25], row[26], row[27], row[28]), cmd.Work);
            Assert.True(cmd.CommandReads > 1);
            Assert.Equal(row[23] + 78 * (cmd.PageReads + cmd.CommandReads - 2), sprites.CpuToFinalPoll);
        }
    }

    [SourceFact]
    public void ContinuousControlStillHasTimeAtTheTwoColumnCrossings()
    {
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        foreach (bool previous in new[] { true, false })
        foreach (bool current in new[] { true, false })
        {
            var source = new X3Cx4Program(image, previous, current);
            var clock = BeforeVBlank(56000);
            var neutral = Setup(Tasks[0]);
            neutral[0xA4] = 0;
            X3TaskReturnClock.ResumeFromYield(clock, neutral, 0x13D, [], new(0x4100));
            foreach (var row in Tasks)
            {
                // Only the independently measured $9987..9C54 prefix.
                // Carry the physical clock from the preceding post.
                Assert.Equal(0, clock.AdvanceCpuWork(row[22]).VBlankEdges);
                int available = (225 - clock.Scanline) * 1324 + 6 - clock.HorizontalMasterCycles
                    + (clock.HorizontalMasterCycles >= clock.RefreshPosition ? 40 : 0);
                var result = Run(clock, row, source);
                Assert.Null(result.Task.DiscardedPost);
                Assert.Equal(row[14] + 1, result.Task.TaskCounter);
                Assert.Equal(row[15] + 1, result.Task.NormalHandler.VideoCounter);
                int left = available - result.Task.Acknowledgement.CpuMasterCycles;
                if (row[0] == 149)
                    Assert.Equal(previous && current ? 37040 : previous || current ? 35734 : 34432, left);
                if (row[0] == 160)
                    Assert.Equal(previous && current ? 17200 : previous || current ? 15854 : 14548, left);
            }
        }
    }

    [SourceFact]
    public void MaskedCommandAndSchedulerInterruptsRemainDistinctAtAdjacentPhases()
    {
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        foreach (var (index, warm, edge) in new[] { (12, true, 42780), (12, false, 45428),
                                                  (23, true, 43922), (23, false, 46570) })
        {
            var source = new X3Cx4Program(image, warm, warm);
            var later = Run(BeforeVBlank(edge + 2), Tasks[index], source).Task;
            var earlier = Run(BeforeVBlank(edge), Tasks[index], source).Task;
            Assert.Equal(0x817F, later.Acknowledgement.Interrupt!.Value.ResumePc);
            Assert.NotNull(earlier.DiscardedPost);
            var hit = earlier.Acknowledgement.Interrupt!.Value;
            Assert.Equal((0x038DF0, 0x134), (hit.ResumePc, hit.StackPointer));
            Assert.Equal(earlier.NormalHandler, later.NormalHandler);
        }
    }
}
