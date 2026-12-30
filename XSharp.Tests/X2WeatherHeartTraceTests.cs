using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2WeatherHeartTraceTests
{
    [Fact]
    public void RestrictedVisitsPreserveTheLiveRowAndDoNotExcuseAClockGap()
    {
        var weather = X2WeatherTransitionTests.BeforeOutgoingWindow();
        var before = weather.TimingControls;
        Assert.NotNull(before);
        for (int i = 92; i < 181; i++)
        {
            weather.OmitVisit((byte)i);
            Assert.Equal(before, weather.TimingControls);
        }
        weather.Advance(3, 0, 181);
        Assert.Equal(new X2WeatherQueueInput(561, 1, 0), weather.TimingControls!.Value.Queue);
        weather.OmitVisit(183); // The missing visit was never accounted for.
        Assert.Null(weather.TimingControls);
    }

    [BizHawkCaptureTheory("XSHARP_TEST_X2_BASIC_SCENE")]
    [InlineData(false)]
    [InlineData(true)]
    public void BasicMovementsSamplesTheIncomingGateBeforeTheItemPass(bool saveDuringHold)
    {
        string path = Environment.GetEnvironmentVariable("XSHARP_TEST_X2_BASIC_SCENE")!;
        using var file = File.OpenRead(Directory.Exists(path) ? Path.Combine(path, "scene-memory.bin") : path);
        using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,
            "Fixtures", "X2", "basic-weather-source.json")));
        var source = manifest.RootElement.GetProperty("scene_memory");
        Assert.Equal(source.GetProperty("sha256").GetString(), Convert.ToHexString(SHA256.HashData(file)));
        file.Position = 0;
        int owner = manifest.RootElement.GetProperty("slot").GetInt32();
        byte[] previous = new byte[8192], current = new byte[8192];
        file.ReadExactly(previous);
        var weather = X2WeatherTransition.Restore(previous);
        int visits = 0, skipped = 0, repeats = 0;
        List<int> refreshes = [];
        for (int n = 1; n < source.GetProperty("frame_count").GetInt32(); n++)
        {
            file.ReadExactly(current);
            Assert.Equal(1, previous[owner]);
            Assert.Equal(0x19, previous[owner + 10]);
            if (previous[0x09CB] == current[0x09CB])
                repeats++;
            else if (previous[0x1F29] != 0)
            {
                weather.OmitVisit(current[0x09CC]);
                skipped++;
                if (saveDuringHold && skipped == 45)
                {
                    using var saved = new MemoryStream();
                    using var serializer = new BinarySerializer(saved) { MemberMetadata = true };
                    serializer.WriteObject(weather);
                    saved.Position = 0;
                    weather = (X2WeatherTransition)serializer.ReadObject();
                }
            }
            else
            {
                int x = BinaryPrimitives.ReadUInt16LittleEndian(current.AsSpan(0x9DD));
                int y = BinaryPrimitives.ReadUInt16LittleEndian(current.AsSpan(0x9E0));
                Assert.True(X2WeatherSelection.TrySelect(x, y, () => (ushort)(saveDuringHold ? 3 : 0),
                    out byte code, out byte region));
                Assert.Equal(current[owner + 16], region);
                weather.Advance(region, code, current[0x09CC]);
                visits++;
                if (weather.TimingControls?.Queue.Timer == 600)
                    refreshes.Add(n);
            }
            Assert.Equal(current[0x1F53], weather.AppliedWeather);
            Assert.Equal(current[owner + 2], weather.Action);
            Assert.Equal(current[owner + 3], weather.Phase);
            Assert.Equal(current[owner + 11], weather.Phase);
            Assert.Equal(current[owner + 15], weather.Toggle);
            Assert.Equal(BinaryPrimitives.ReadUInt16LittleEndian(current.AsSpan(owner + 20)), weather.RowTimer);
            Assert.Equal(current[owner + 30], weather.Transition);
            Assert.Equal(current[owner + 31], weather.Hold);

            // Upper WRAM is absent. The first actual band change establishes
            // the timer. Compare subsequent reloads to the CPU reconstruction.
            if (n < 1890)
                Assert.Null(weather.TimingControls);
            else
                Assert.NotNull(weather.TimingControls);
            if (n is >= 3705 and <= 3794)
                Assert.Equal(296, weather.TimingControls!.Value.Queue.Timer);
            if (n == 3795)
                Assert.Equal(295, weather.TimingControls!.Value.Queue.Timer);
            (previous, current) = (current, previous);
        }
        Assert.Equal((6746, 89, 7), (visits, skipped, repeats));
        Assert.Equal([1890, 1954, 2126, 2215, 2388, 2556, 2714, 2799, 3401, 4090, 4690, 5290, 5890, 6490], refreshes);
        Assert.Equal(248, weather.TimingControls!.Value.Queue.Timer);
    }
}
