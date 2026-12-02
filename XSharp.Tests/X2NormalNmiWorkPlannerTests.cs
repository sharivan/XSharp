using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2NormalNmiWorkPlannerTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OwnQueueDrivenPlannerMatches52NativeNmisAnd159Dmas(bool restoreInitialClock)
    {
        string directory = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2");
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "x2-nmi-work-source.json")));
        string fixture = File.ReadAllText(Path.Combine(directory, "x2-nmi-work-gap.json")).Replace("\r\n", "\n");
        Assert.Equal(source.RootElement.GetProperty("fixture_sha256").GetString(), Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(fixture))));
        using var cases = JsonDocument.Parse(fixture);
        int observed = 0, transfers = 0;
        foreach (var row in cases.RootElement.EnumerateArray())
        {
            var clock = new SnesNtscCpuClock(row.GetProperty("master_cycles").GetInt64(),
                row.GetProperty("horizontal_master_cycles").GetInt32(), row.GetProperty("scanline").GetInt32(), row.GetProperty("odd_field").GetBoolean());
            if (restoreInitialClock)
            {
                using var stream = new MemoryStream();
                using var serializer = new BinarySerializer(stream);
                serializer.WriteObject(clock);
                stream.Position = 0;
                clock = (SnesNtscCpuClock) serializer.ReadObject();
            }
            ushort[] general = row.GetProperty("general_sizes").EnumerateArray().Select(value => value.GetUInt16()).ToArray();
            byte[] tiles = row.GetProperty("tile_sizes").EnumerateArray().Select(value => value.GetByte()).ToArray();
            var audio = new X2NmiAudioState(row.GetProperty("audio_pending").GetBoolean(),
                row.GetProperty("audio_ready").GetBoolean(), row.GetProperty("audio_command").GetByte());
            var result = X2NormalNmiWorkPlanner.Run(clock, general, tiles, row.GetProperty("palette_pending").GetBoolean(), audio);
            Assert.Equal(row.GetProperty("cpu_master_cycles").GetInt64(), result.CpuMasterCycles);
            Assert.Equal(row.GetProperty("elapsed_master_cycles").GetInt64(), result.ElapsedMasterCycles);
            Assert.Equal(row.GetProperty("dma_transfers").GetInt32(), result.DmaTransfers);
            Assert.Equal(row.GetProperty("end_horizontal_master_cycles").GetInt32(), clock.HorizontalMasterCycles);
            Assert.Equal(row.GetProperty("end_scanline").GetInt32(), clock.Scanline);
            Assert.Equal(result.ElapsedMasterCycles, result.CpuMasterCycles + result.DmaMasterCycles + result.RefreshStalls * 40);
            Assert.Equal(0, result.VBlankEdges); // These supported handlers finish before the following display edge.
            transfers += result.DmaTransfers;
            observed++;
        }
        Assert.Equal(52, observed);
        Assert.Equal(159, transfers);
    }

    [Fact]
    public void InvalidQueuesAreRejectedBeforeAdvancingTheClock()
    {
        var clock = new SnesNtscCpuClock();
        Assert.Throws<ArgumentNullException>(() => X2NormalNmiWorkPlanner.Run(null!, [], []));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2NormalNmiWorkPlanner.Run(clock, new ushort[32], []));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2NormalNmiWorkPlanner.Run(clock, [0], []));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2NormalNmiWorkPlanner.Run(clock, [], [0]));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2NormalNmiWorkPlanner.Run(clock, [], Enumerable.Repeat((byte) 64, 31).ToArray()));
        Assert.Equal(0, clock.MasterCycles);
    }
}
