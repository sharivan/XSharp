using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Engine.Parity;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class SnesNtscCpuClockTests
{
    [Fact]
    public void RefreshCharges40ClocksAtTheBoundaryWithoutConsumingCpuWork()
    {
        var clock = new SnesNtscCpuClock();
        Assert.Equal(538, clock.RefreshPosition);
        Assert.Equal(new SnesCpuClockAdvance(537, 0, 0, 0), clock.AdvanceCpuWork(537));
        Assert.Equal(new SnesCpuClockAdvance(41, 1, 0, 0), clock.AdvanceCpuWork(1));
        Assert.Equal(578, clock.MasterCycles);
        Assert.Equal(578, clock.HorizontalMasterCycles);
        Assert.Equal(new SnesCpuClockAdvance(0, 0, 0, 0), clock.AdvanceCpuWork(0));
        Assert.Equal(new SnesCpuClockAdvance(10, 0, 0, 0), clock.AdvanceCpuWork(10));
    }

    [Theory]
    [InlineData(1, 0, 530)]
    [InlineData(1, 4, 530)]
    [InlineData(2, 0, 538)]
    [InlineData(2, 4, 534)]
    public void CpuRevisionAndDividerPhaseDetermineTheRefreshPosition(byte revision, long origin, int expected)
    {
        var clock = new SnesNtscCpuClock(origin, cpuVersion: revision);
        Assert.Equal(expected, clock.RefreshPosition);
        Assert.Equal(new SnesCpuClockAdvance(expected + 40, 1, 0, 0), clock.AdvanceCpuWork(expected));
        Assert.Equal(expected + 40, clock.HorizontalMasterCycles);
    }

    [Fact]
    public void EachScanlineResetsRefreshAndRetainsTheMasterClockDivider()
    {
        var clock = new SnesNtscCpuClock();
        Assert.Equal(new SnesCpuClockAdvance(1364, 1, 0, 0), clock.AdvanceCpuWork(1324));
        Assert.Equal(1, clock.Scanline);
        Assert.Equal(0, clock.HorizontalMasterCycles);
        Assert.Equal(534, clock.RefreshPosition);
        Assert.Equal(new SnesCpuClockAdvance(574, 1, 0, 0), clock.AdvanceCpuWork(534));
        Assert.Equal(1938, clock.MasterCycles);
        Assert.Equal(574, clock.HorizontalMasterCycles);
    }

    [Theory]
    [InlineData(1292, 323)]
    [InlineData(1294, 323)]
    [InlineData(1296, 323)]
    [InlineData(1298, 324)]
    [InlineData(1310, 327)]
    [InlineData(1312, 327)]
    [InlineData(1314, 327)]
    [InlineData(1316, 328)]
    [InlineData(1362, 339)]
    public void LongDotsRetainTheirSixMasterClocks(int horizontal, int dot)
    {
        Assert.Equal(dot, new SnesNtscCpuClock(horizontal, horizontal).HorizontalDot);
    }

    [Theory]
    [InlineData(false, false, 1364)]
    [InlineData(true, false, 1360)]
    [InlineData(true, true, 1364)]
    public void ShortScanlineOnlyAppliesToOddNoninterlacedFields(bool odd, bool interlaced, int period)
    {
        var clock = new SnesNtscCpuClock(scanline: 240, oddField: odd, interlaced: interlaced);
        Assert.Equal(period, clock.MasterCyclesPerLine);
        Assert.Equal(new SnesCpuClockAdvance(period, 1, 0, 0), clock.AdvanceCpuWork(period - 40));
        Assert.Equal(241, clock.Scanline);
        Assert.Equal(0, clock.HorizontalMasterCycles);
    }

    [Fact]
    public void FieldLengthAndParityAreRetainedAtWraparound()
    {
        var clock = new SnesNtscCpuClock(scanline: 261);
        Assert.Equal(new SnesCpuClockAdvance(1364, 1, 0, 1), clock.AdvanceCpuWork(1324));
        Assert.True(clock.OddField);
        Assert.Equal(0, clock.Scanline);
        var interlaced = new SnesNtscCpuClock(scanline: 262, interlaced: true);
        Assert.Equal(263, interlaced.LinesPerField);
        Assert.Equal(new SnesCpuClockAdvance(1364, 1, 0, 1), interlaced.AdvanceCpuWork(1324));
        Assert.True(interlaced.OddField);
        Assert.Equal(262, interlaced.LinesPerField);
    }

    [Fact]
    public void VBlankReportsAnEdgeWithoutAddingAnInventedNmiCost()
    {
        var clock = new SnesNtscCpuClock(scanline: 224);
        Assert.Equal(new SnesCpuClockAdvance(1364, 1, 1, 0), clock.AdvanceCpuWork(1324));
        Assert.Equal(225, clock.Scanline);
        Assert.Equal(0, clock.HorizontalMasterCycles);
    }

    [Theory]
    [InlineData(false, 357368)]
    [InlineData(true, 357364)]
    public void CompleteDisplayPeriodContains262RefreshesAndTheExpectedShortLine(bool odd, int elapsed)
    {
        var clock = new SnesNtscCpuClock(scanline: 225, oddField: odd);
        Assert.Equal(new SnesCpuClockAdvance(elapsed, 262, 1, 1), clock.AdvanceCpuWork(elapsed - 262 * 40));
        Assert.Equal(225, clock.Scanline);
        Assert.Equal(0, clock.HorizontalMasterCycles);
        Assert.Equal(!odd, clock.OddField);
    }

    [Fact]
    public void NegativeWorkAndInvalidClockContextsFailExplicitly()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new SnesNtscCpuClock(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SnesNtscCpuClock(horizontalMasterCycles: -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SnesNtscCpuClock(horizontalMasterCycles: 1360, scanline: 240, oddField: true));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SnesNtscCpuClock(scanline: 262));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SnesNtscCpuClock(cpuVersion: 0));
        var clock = new SnesNtscCpuClock();
        Assert.Throws<ArgumentOutOfRangeException>(() => clock.AdvanceCpuWork(-1));
        Assert.Equal(0, clock.MasterCycles);
        Assert.Equal(0, clock.HorizontalMasterCycles);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(537)]
    [InlineData(538)]
    [InlineData(1324)]
    [InlineData(346884)]
    public void SnapshotsPreservePendingRefreshAndVideoCounters(int cpuWork)
    {
        var clock = new SnesNtscCpuClock(scanline: 225, oddField: true);
        clock.AdvanceCpuWork(cpuWork);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(clock);
        stream.Position = 0;
        var restored = (SnesNtscCpuClock) serializer.ReadObject();
        foreach (int work in new[] { 1, 14, 538, 1364, 10000 })
        {
            Assert.Equal(clock.AdvanceCpuWork(work), restored.AdvanceCpuWork(work));
            Assert.Equal((clock.MasterCycles, clock.HorizontalMasterCycles, clock.Scanline, clock.OddField),
                (restored.MasterCycles, restored.HorizontalMasterCycles, restored.Scanline, restored.OddField));
        }
    }

    [Fact]
    public void OriginalCpuInstructionIntervalsMatchAll11999ClockAndRefreshObservationsWithoutDevicesOrRom()
    {
        string directory = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2");
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "snes-ntsc-refresh-gap-source.json")));
        using var file = File.OpenRead(Path.Combine(directory, "snes-ntsc-refresh-gap.csv.gz"));
        using var gzip = new GZipStream(file, CompressionMode.Decompress);
        using var reader = new StreamReader(gzip);
        string fixture = reader.ReadToEnd().Replace("\r\n", "\n");
        Assert.Equal(source.RootElement.GetProperty("fixture_sha256").GetString(), Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(fixture))));
        int observations = 0, stalls = 0;
        foreach (string line in fixture.Split('\n', StringSplitOptions.RemoveEmptyEntries).Skip(1))
        {
            long[] row = line.Split(',').Select(long.Parse).ToArray();
            var clock = new SnesNtscCpuClock(row[0], (int) row[1], (int) row[2]);
            var elapsed = clock.AdvanceCpuWork(row[3]);
            Assert.Equal(row[4], elapsed.ElapsedMasterCycles);
            Assert.Equal(row[0] + row[4], clock.MasterCycles);
            Assert.Equal(row[5], clock.HorizontalMasterCycles);
            Assert.Equal(row[6], clock.Scanline);
            Assert.Equal(row[7], clock.HorizontalDot);
            observations++;
            stalls += (int) elapsed.RefreshStalls;
        }
        Assert.Equal(11999, observations);
        Assert.Equal(source.RootElement.GetProperty("refresh_stalls").GetInt32(), stalls);
    }
}
