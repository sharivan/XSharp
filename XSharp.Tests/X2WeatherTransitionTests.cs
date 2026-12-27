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

    private static X2WeatherTransition RoundTrip(X2WeatherTransition weather, bool named)
    {
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream) { MemberMetadata = named };
        serializer.WriteObject(weather);
        stream.Position = 0;
        return (X2WeatherTransition) serializer.ReadObject();
    }

    internal static X2WeatherTransition BeforeOutgoingWindow()
    {
        // Two deterministic crossings in basic-weather-source.json. The first
        // 64 wet visits and 39 dry visits all advance before any held sample.
        byte counter = 244;
        var ram = SteadyWeather(0x1878);
        ram[0x9CC] = counter;
        var history = X2WeatherTransition.Restore(ram);
        for (int i = 0; i < 64 + 39; i++)
        {
            int x = i < 64 ? 577 : 575;
            Assert.True(X2WeatherSelection.TrySelect(x, 0, () => 0, out byte code, out byte region));
            history.Advance(region, code, unchecked(++counter));
        }
        Assert.Equal(new X2WeatherControls(new(562, 1, 0), 2, 6, 8, 0, 0, 1), history.TimingControls);
        return history;
    }

    [Fact]
    public void OnlyARealQueueWriteResolvesAnImportedRefreshBudget()
    {
        var weather = X2WeatherTransition.Restore(SteadyWeather(0x1878));
        byte counter = 0;
        Assert.Null(weather.TimingControls);
        for (int i = 0; i < 650; i++)
            weather.Advance(3, 0, unchecked(++counter));
        Assert.Null(weather.TimingControls);

        // Different regions can select the same code. Even the rejected
        // duplicate goes through the common 600-tick reload at $FD9B.
        weather.Advance(0, 0, unchecked(++counter));
        Assert.Equal(new X2WeatherQueueInput(600, 0, 0), weather.TimingControls?.Queue);
        for (int i = 0; i < 599; i++)
            weather.Advance(0, 0, unchecked(++counter));
        Assert.Equal(new X2WeatherQueueInput(1, 0, 0), weather.TimingControls?.Queue);
        weather.Advance(0, 0, unchecked(++counter));
        Assert.Equal(new X2WeatherQueueInput(600, 0, 0), weather.TimingControls?.Queue);
        weather.Advance(0, 0, unchecked(++counter));
        Assert.Equal(new X2WeatherQueueInput(599, 0, 0), weather.TimingControls?.Queue);
        weather.Advance(3, 0, unchecked(++counter));
        Assert.Equal(new X2WeatherQueueInput(600, 0, 0), weather.TimingControls?.Queue);
    }

    [Fact]
    public void BusyAndHoldKeepTheSelectedHeadAcrossASecondReversal()
    {
        var weather = new X2WeatherTransition();
        Assert.Null(weather.TimingControls);
        weather.Advance(6, 2, 244);
        Assert.Equal(new X2WeatherQueueInput(600, 0, 0), weather.TimingControls?.Queue);
        Assert.Equal(19, weather.Hold);
        for (int i = 245; i <= 263; i++)
            weather.Advance(6, 2, unchecked((byte) i));
        Assert.Equal(0, weather.Hold);
        Assert.Equal(new X2WeatherQueueInput(581, 0, 0), weather.TimingControls?.Queue);
        weather.Advance(6, 2, 8);
        Assert.Equal(new X2WeatherQueueInput(580, 0, 2), weather.TimingControls?.Queue);
        weather.Advance(3, 0, 9);
        Assert.Equal(new X2WeatherControls(new(600, 2, 2), 2, 2, 12, 20, 1, 2), weather.TimingControls);
        weather.Advance(3, 0, 10);
        Assert.Equal(new X2WeatherControls(new(599, 2, 2), 2, 2, 12, 20, 0, 1), weather.TimingControls);
        weather.Advance(3, 0, 11);
        Assert.Equal(new X2WeatherControls(new(598, 2, 2), 2, 2, 12, 20, 1, 5), weather.TimingControls);

        var outgoing = BeforeOutgoingWindow();
        outgoing.Advance(6, 2, 92);
        Assert.Equal(new X2WeatherQueueInput(600, 1, 0), outgoing.TimingControls?.Queue);
        for (byte i = 93; i <= 104; i++)
            outgoing.Advance(6, 2, i);
        Assert.Equal(new X2WeatherControls(new(588, 1, 0), 2, 6, 12, 0, 1, 3), outgoing.TimingControls);
        outgoing.Advance(6, 2, 105);
        Assert.Equal(new X2WeatherControls(new(587, 0, 0), 0, 0, 12, 0, 1, 3), outgoing.TimingControls);
        outgoing.Advance(6, 2, 106);
        Assert.Equal(new X2WeatherControls(new(586, 0, 0), 0, 4, 12, 19, 0, 3), outgoing.TimingControls);
    }

    [Fact]
    public void MissingTimingHistoryDoesNotDisableTheAppliedWeather()
    {
        var weather = BeforeOutgoingWindow();
        Assert.Equal(weather.TimingControls, RoundTrip(weather, true).TimingControls);
        var legacy = RoundTrip(weather, false);
        Assert.Null(legacy.TimingControls);
        Assert.Equal(weather.AppliedWeather, legacy.AppliedWeather);
        legacy.Advance(6, 2, 92);
        Assert.Null(legacy.TimingControls);
        weather.Advance(3, 0, 93); // Missing an admitted counter.
        Assert.Null(weather.TimingControls);
        Assert.Equal((byte) 0, weather.AppliedWeather);
    }

    [Theory]
    [InlineData(1, 4, 0, true)]
    [InlineData(2, 4, 0, false)]
    [InlineData(1, 0, 0, false)]
    [InlineData(1, 6, 0, false)]
    [InlineData(1, 4, 1, false)]
    public void ASteadyWetImportKeepsItsRowPhaseOrDeclinesTiming(byte toggle, byte rows,
        byte transition, bool known)
    {
        const int slot = 0x1878;
        var ram = SteadyWeather(slot);
        ram[0x1F53] = 0;
        ram[slot + 2] = 2;
        ram[slot + 15] = toggle;
        ram[slot + 16] = 6;
        ram[slot + 20] = rows;
        ram[slot + 30] = transition;
        var weather = X2WeatherTransition.Restore(ram);
        Assert.Null(weather.TimingControls);
        weather.Advance(3, 0, 1);
        Assert.Equal((byte) 0, weather.AppliedWeather);
        if (known)
            Assert.Equal(new X2WeatherControls(new(600, 1, 0), 2, 6, 0, 0, 0, 3), weather.TimingControls);
        else
            Assert.Null(weather.TimingControls);
    }

    [Fact]
    public void TimingRefusesMissingStaleOrAmbiguousOwners()
    {
        const ushort owner = 0x1878;
        var weather = BeforeOutgoingWindow();
        var controls = weather.TimingControls.Value;
        var ram = X2WeatherHandlerTests.State(controls, 92);
        Assert.Equal(controls.Queue, weather.QueueForVisit(ram, owner));
        Assert.Throws<NotSupportedException>(() => weather.QueueForVisit(ram, 0));
        Assert.Throws<NotSupportedException>(() => weather.QueueForVisit(ram, owner + 32));
        Assert.Throws<NotSupportedException>(() => weather.QueueForVisit([], owner));
        var imported = X2WeatherTransition.Restore(SteadyWeather(owner));
        Assert.Throws<NotSupportedException>(() => imported.QueueForVisit(ram, owner));
        ram[0x9DA] = 0x58;
        Assert.Throws<NotSupportedException>(() => weather.QueueForVisit(ram, owner));
        ram[0x9DA] = 4;
        foreach (int offset in new[] { 0x9CC, 0x1F53, 0x1FAD, owner + 2, owner + 3, owner + 11,
            owner + 15, owner + 16, owner + 20, owner + 21, owner + 30, owner + 31 })
        {
            ram[offset] ^= 1;
            Assert.Throws<NotSupportedException>(() => weather.QueueForVisit(ram, owner));
            ram[offset] ^= 1;
        }
        Assert.Equal(controls, weather.TimingControls);
        ram.AsSpan(owner, 32).CopyTo(ram.AsSpan(owner + 32));
        Assert.Throws<NotSupportedException>(() => weather.QueueForVisit(ram, owner));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void BasicMovementsReplaysWeatherAcrossEveryCapturedRegionChange(bool restore, bool named)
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
        using var rows = new MemoryStream();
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
                var before = weather.TimingControls;
                weather = RoundTrip(weather, named);
                if (named) Assert.Equal(before, weather.TimingControls);
                else Assert.Null(weather.TimingControls);
            }
            foreach (var decision in decisions[frame])
                Assert.Equal(decision.GetProperty("weather").GetByte(), weather.AppliedWeather);
            projection.WriteByte(weather.AppliedWeather!.Value);
            projection.WriteByte(weather.Action);
            projection.WriteByte(weather.Phase);
            projection.WriteByte(region);
            projection.WriteByte(weather.Transition);
            projection.WriteByte(weather.Hold);
            rows.WriteByte(weather.Toggle);
            rows.WriteByte(unchecked((byte) weather.RowTimer));
            rows.WriteByte((byte) (weather.RowTimer >> 8));
        }
        Assert.Equal(root.GetProperty("projection_sha256").GetString(),
            Convert.ToHexString(SHA256.HashData(projection.ToArray())));
        if (!restore || named)
            Assert.Equal(root.GetProperty("row_projection_sha256").GetString(),
                Convert.ToHexString(SHA256.HashData(rows.ToArray())));
    }

    [Fact]
    public void UnknownQueueOrUnreviewedRegionDoesNotInventAnAppliedValue()
    {
        var ram = SteadyWeather(0x1818);
        var weather = X2WeatherTransition.Restore(ram);
        Assert.Equal((byte) 1, weather.AppliedWeather);
        weather.Advance(9, 8, 1);
        Assert.Null(weather.TimingControls);
        Assert.Null(weather.AppliedWeather);
        weather.Advance(3, 0, 2);
        Assert.Null(weather.AppliedWeather);
        ram[0x181B] = 6;
        Assert.Null(X2WeatherTransition.Restore(ram).AppliedWeather);
        Assert.Null(X2WeatherTransition.Restore(Array.Empty<byte>()).AppliedWeather);
    }
}
