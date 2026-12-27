using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2WeatherTransitionTests
{
    private static byte[] SteadyWeather(int slot)
    {
        var ram = new byte[8192];
        ram[0x1F53] = 1;
        ram[slot] = 1;
        ram[slot + 1] = 2;
        ram[slot + 10] = 0x19;
        ram[slot + 3] = ram[slot + 11] = 4;
        ram[slot + 16] = 3;
        return ram;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BasicMovementsReplaysWeatherAcrossEveryCapturedRegionChange(bool restore)
    {
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures", "X2", "basic-weather-source.json")));
        var root = source.RootElement;
        var initial = root.GetProperty("first_state");
        int slot = root.GetProperty("slot").GetInt32();
        var weather = X2WeatherTransition.Restore(SteadyWeather(slot));
        var holds = root.GetProperty("holds").EnumerateArray().Select(v => v.GetInt32()).ToHashSet();
        var changes = root.GetProperty("regions").EnumerateArray().ToDictionary(v => v.GetProperty("frame").GetInt32());
        var decisions = root.GetProperty("body_decisions").EnumerateArray().ToLookup(v => v.GetProperty("frame").GetInt32());
        byte counter = root.GetProperty("logic_counter").GetByte();
        byte region = initial.GetProperty("region").GetByte(), candidate = 0;
        using var projection = new MemoryStream();
        int first = root.GetProperty("first_logic_advance").GetInt32();
        int end = root.GetProperty("input_frames").GetInt32();
        for (int frame = 0; frame <= end; frame++)
        {
            if (changes.TryGetValue(frame, out var change))
            {
                // These two bands are deterministic for all four random draws.
                Assert.True(X2WeatherSelection.TrySelect(change.GetProperty("playerX").GetInt32(), 0,
                    () => (ushort) (restore ? 3 : 0), out candidate, out region));
                Assert.Equal(change.GetProperty("region").GetByte(), region);
            }
            if (frame >= first && !holds.Contains(frame))
                weather.Advance(region, candidate, unchecked(++counter));
            if (restore && (weather.Phase is 2 or 6) && weather.Transition == 6)
            {
                using var stream = new MemoryStream();
                using var serializer = new BinarySerializer(stream);
                serializer.WriteObject(weather);
                stream.Position = 0;
                weather = (X2WeatherTransition) serializer.ReadObject();
            }
            foreach (var decision in decisions[frame])
                Assert.Equal(decision.GetProperty("weather").GetByte(), weather.AppliedWeather);
            projection.WriteByte(weather.AppliedWeather!.Value);
            projection.WriteByte(weather.Action);
            projection.WriteByte(weather.Phase);
            projection.WriteByte(region);
            projection.WriteByte(weather.Transition);
            projection.WriteByte(weather.Hold);
        }
        Assert.Equal(root.GetProperty("projection_sha256").GetString(),
            Convert.ToHexString(SHA256.HashData(projection.ToArray())));
    }

    [Fact]
    public void UnknownQueueOrUnreviewedRegionDoesNotInventAnAppliedValue()
    {
        var ram = SteadyWeather(0x1818);
        var weather = X2WeatherTransition.Restore(ram);
        Assert.Equal((byte) 1, weather.AppliedWeather);
        weather.Advance(9, 8, 1);
        Assert.Null(weather.AppliedWeather);
        weather.Advance(3, 0, 2);
        Assert.Null(weather.AppliedWeather);
        ram[0x181B] = 6;
        Assert.Null(X2WeatherTransition.Restore(ram).AppliedWeather);
        Assert.Null(X2WeatherTransition.Restore(Array.Empty<byte>()).AppliedWeather);
    }
}
