using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SmallObjectWorkPlannerTests
{
    [Theory]
    [InlineData(-64, -64, 540, false)]
    [InlineData(319, 287, 540, false)]
    [InlineData(-65, 0, 688, true)]
    [InlineData(320, 0, 688, true)]
    [InlineData(0, -65, 836, true)]
    [InlineData(0, 288, 836, true)]
    public void TracerMarkerUsesTheOuterCameraWindowAndReleasesItsPlacement(int dx, int dy, int cost, bool retired)
    {
        // Crossing zero exercises the word-sized subtraction in $D813.
        foreach (bool linked in new[] { false, true })
        {
            int work = X2SmallObjectWorkPlanner.ItemTracerMarker(unchecked((ushort)dx), unchecked((ushort)dy),
                0, 0, linked, out bool released);
            Assert.Equal(retired, released);
            Assert.Equal(cost + (linked && retired ? 148 : 0), work);
        }
    }

    [Fact]
    public void ScanChargesLiveHandlersOnlyAndWeatherRefusesUnsupportedQueueChanges()
    {
        Assert.Equal(7910, X2SmallObjectWorkPlanner.ScanNormal([]));
        Assert.Equal(7910 + 278 + 274, X2SmallObjectWorkPlanner.ScanNormal([274]));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2SmallObjectWorkPlanner.ScanNormal(new int[41]));

        var state = new X2SteadyWeatherState(4, 0, 0, 0, 0, 0, 3, 3, 24, 2);
        var tick = X2SmallObjectWorkPlanner.Weather(state, 24, 0, 5200, 30, 0);
        Assert.Equal(new X2WeatherWork(4038, 1), tick);
        var reset = X2SmallObjectWorkPlanner.Weather(state with { Timer = 1 }, 24, 0, 5200, 30, 0);
        Assert.Equal(new X2WeatherWork(4680, 600), reset);
        Assert.Throws<NotSupportedException>(() =>
            X2SmallObjectWorkPlanner.Weather(state with { Tail = 4 }, 24, 0, 5200, 30, 0));
        Assert.Throws<NotSupportedException>(() => X2SmallObjectWorkPlanner.Weather(state, 21, 0, 4800, 30, 0));
        Assert.Throws<NotSupportedException>(() =>
            X2SmallObjectWorkPlanner.Weather(state with { Timer = 1 }, 24, 2, 5200, 30, 0));
    }

    [Fact]
    public void DustAnimationChangeAndVisibilityAreSeparateFromMotionAndDrawCapacity()
    {
        var prior = new X2WallDustOriginalState(2, 0, 0, 0x8100);
        int visible = X2SmallObjectWorkPlanner.DashDust(prior, 0, 0);
        Assert.Equal(2448, visible);
        Assert.Equal(visible, X2SmallObjectWorkPlanner.DashDust(prior, -32, -16));
        Assert.Equal(visible - 548, X2SmallObjectWorkPlanner.DashDust(prior, 288, 0));
        Assert.Equal(visible - 384, X2SmallObjectWorkPlanner.DashDust(prior, 0, 240));
        Assert.Equal(visible - 172, X2SmallObjectWorkPlanner.DashDust(prior, 0, 0, priorityFull: true));
        Assert.Equal(visible + 574, X2SmallObjectWorkPlanner.DashDust(prior with { AnimationRemaining = 1 }, 0, 0));
        Assert.Equal(424, X2SmallObjectWorkPlanner.DashSpark(prior, 0, 0, dashing: false));
    }

    [SourceFact]
    public void SmallPoolTimingMatchesOriginalVisitsFromLiveActorAndCameraInputs()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (rom.Length % 0x8000 == 512)
            rom = rom[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(rom)));
        using var stream = File.OpenRead(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_GAP_SCENE")!);
        Assert.Equal("3DFE1ABA99C90586329A32C0422C949CD2B7FD7D45F0442892B4042B6F0936A8",
            Convert.ToHexString(SHA256.HashData(stream)));
        stream.Position = 0;
        byte[] previous = new byte[X2SceneMemory.BytesPerFrame], current = new byte[previous.Length];
        stream.ReadExactly(previous);
        static ushort Word(byte[] input, int address) => BinaryPrimitives.ReadUInt16LittleEndian(input.AsSpan(address));
        ushort Read(int address) => Word(current, address);

        // $CF39..CF3C in gap-graphics-workload-phases.csv. The test imports
        // the call phase and checks the full interval, including refresh.
        var cases = new (int Index, long Start, int H, int V, bool Odd, long End)[]
        {
            (1829, 4640504264, 360, 78, true, 4640520964),
            (1830, 4640808026, 1318, 38, false, 4640828676),
            (1831, 4641182520, 712, 51, true, 4641201986),
            (1832, 4641502664, 320, 24, false, 4641524324),
            (1833, 4641922480, 24, 70, true, 4641943708),
            (1834, 4642223982, 86, 29, false, 4642247290),
            (1835, 4642565282, 386, 17, true, 4642589316),
            (2181, 4766253712, 624, 46, true, 4766270372),
            (2182, 4766613690, 510, 48, false, 4766632260),
            (2183, 4766946388, 392, 30, true, 4766963088),
            (2184, 4767354958, 1130, 67, false, 4767371618),
            (2186, 4768009536, 992, 23, false, 4768026196),
            (2187, 4768375098, 1002, 29, true, 4768391758)
        }.ToDictionary(c => c.Index);

        // Stationary weather queue in the pinned initial state. The region
        // and candidate remain unchanged throughout these admitted visits.
        ushort timer = 171;
        int checkedCalls = 0;
        string file = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "player-graphics-transfers-gap.csv");
        foreach (string row in File.ReadLines(file).Skip(1))
        {
            int index = int.Parse(row.Split(',')[0]);
            stream.Position = index * current.Length;
            stream.ReadExactly(current);
            ushort px = Read(0x9DD), py = Read(0x9E0);
            Assert.True(X2WeatherSelection.TrySelect(px, py, () => Read(0x9D6), out byte candidate, out byte region));
            var weatherState = new X2SteadyWeatherState(previous[0x1883], previous[0x187A], previous[0x1897],
                0, 0, 0, 13, 13, previous[0x1888], timer);
            var weather = X2SmallObjectWorkPlanner.Weather(weatherState, region, candidate, px, py, current[0x9DA]);
            timer = weather.NextTimer;
            if (cases.TryGetValue(index, out var observed))
            {
                var queue = new X2GraphicsTransferQueue();
                var work = new List<int>();
                for (int address = 0x1818; address < 0x1D18; address += 32)
                {
                    if (current[address] == 0) continue;
                    int x = Read(address + 5) - Read(0x1E5D), y = Read(address + 8) - Read(0x1E60);
                    var before = previous[address] == 0 ? default : new X2WallDustOriginalState(
                        previous[address + 0x13], previous[address + 15], previous[address + 23], Word(previous, address + 20));
                    int cost = current[address + 10] switch
                    {
                        0x33 => new X2PaletteUploadTask(previous[address + 11], Word(previous, address + 20),
                            previous[address + 19]).Visit(queue, rom.AsSpan(5 * 0x8000, 0x8000),
                                rom.AsSpan(6 * 0x8000, 0x8000), current[0x1FAD], px, py,
                                current[0x9FF], current[0x1F2C] != 0).IntrinsicMasterCycles,
                        0x21 => X2SmallObjectWorkPlanner.GravityControl(previous[address + 1], px, current[0x1F60] != 0),
                        0x19 => weather.IntrinsicMasterCycles,
                        0x31 => X2SmallObjectWorkPlanner.DashDust(before, x, y),
                        0x0B => X2SmallObjectWorkPlanner.DashSpark(before, x, y, current[0x9DA] == 0x14),
                        _ => throw new InvalidDataException("Unaccounted small-object handler.")
                    };
                    work.Add(cost);
                }
                var clock = new SnesNtscCpuClock(observed.Start, observed.H, observed.V, observed.Odd);
                clock.AdvanceCpuWork(X2SmallObjectWorkPlanner.ScanNormal(work.ToArray()));
                Assert.Equal(observed.End, clock.MasterCycles);
                if (++checkedCalls == cases.Count) break;
            }
            (previous, current) = (current, previous);
        }
        Assert.Equal(cases.Count, checkedCalls);
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")) ||
                string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_GAP_SCENE")))
                Skip = "Set XSHARP_TEST_ROM_X2 and XSHARP_TEST_X2_GAP_SCENE to check the small-object CPU work.";
        }
    }
}
