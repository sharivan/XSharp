using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2GraphicsDispatchBoundaryTests
{
    [Theory]
    [InlineData(0, 0, 58, 32)]
    [InlineData(1, 2, 63, 0)]
    public void SameDecodeWorkReachesVBlankInDifferentCopies(int request, int span, int checkpoint, int remaining)
    {
        string directory = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2");
        using var timing = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "snes-ntsc-refresh-gap-source.json")));
        using var decode = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "x2-graphics-decode-cpu-source.json")));
        foreach (string field in new[] { "rom_sha1", "movie_sha256", "instruction_trace_sha256" })
            Assert.Equal(decode.RootElement.GetProperty(field).GetString(), timing.RootElement.GetProperty(field).GetString());

        string csv = File.ReadAllText(Path.Combine(directory, "graphics-decode-cpu-gap.csv")).Replace("\r\n", "\n");
        Assert.Equal(decode.RootElement.GetProperty("fixture_sha256").GetString(),
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(csv))));
        var rows = csv.Split('\n', StringSplitOptions.RemoveEmptyEntries).Skip(1)
            .Select(line => line.Split(',').Select(int.Parse).ToArray()).ToArray();
        // Both runs use the same uninterrupted CPU path. The other request's
        // shorter scheduler return and observed frame numbers are never inputs.
        var work = rows.Where(row => row[0] == 1).ToArray();
        var observed = rows.Where(row => row[0] == request).ToArray();
        Assert.Equal(work.Length, observed.Length);
        Assert.All(work, row => Assert.Equal(0, row[2]));

        // One measured CPU phase at $00:B25E. Propagate it continuously across
        // the ordinary decoder checkpoints until the first interrupt edge.
        var phase = timing.RootElement.GetProperty("continuous_spans")[span];
        long start = phase.GetProperty("start_cycle").GetInt64();
        // The fixture stores the offset from the absolute cycle count, not H itself.
        int horizontal = (int) ((start + phase.GetProperty("physical_origin").GetInt32()) % 1364);
        var clock = new SnesNtscCpuClock(start, horizontal, phase.GetProperty("start_scanline").GetInt32());
        var startup = clock.AdvanceCpuWork(X2GraphicsDecodeCpuTask.StartupMasterCycles);
        Assert.Equal(0, startup.VBlankEdges);
        Assert.Equal(decode.RootElement.GetProperty("startup")[request].GetProperty("elapsed_master_cycles").GetInt64(),
            startup.ElapsedMasterCycles);

        int edge = -1;
        for (int i = 0; i < work.Length; i++)
        {
            var step = clock.AdvanceCpuWork(work[i][5]);
            if (step.VBlankEdges != 0)
            {
                edge = i;
                break; // The real interrupt costs are outside the uninterrupted work clock.
            }
            Assert.Equal(observed[i][7], observed[i][8]);
            Assert.Equal((long) observed[i][6], step.ElapsedMasterCycles);
        }
        Assert.Equal(checkpoint, edge);
        Assert.Equal(observed[edge][7] + 1, observed[edge][8]);
        Assert.Equal(remaining, work[edge][3]);

        // $8184 can yield after a non-final copy. At completion $B342
        // instead returns straight to the pending-signal clear at $8125.
        if (remaining > 0)
            Assert.Equal(1, observed[edge + 1][2]);
        else
            Assert.Equal(observed.Length - 1, edge);
    }
}
