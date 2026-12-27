using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine.Demos;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static byte[] SpongeOpening()
    {
        if (Environment.GetEnvironmentVariable("XSHARP_TEST_X2_MOVIES") is { Length: > 0 } folder)
            return Bk2MovieFile.Read(Path.Combine(folder, "Basic Movements.bk2")).BizHawk!.LowRam.ToArray();

        // The same initial READY cursor and live weather slot without a local BK2.
        var ram = new byte[8192];
        ram[0x1FAD] = 2;
        ram[0x9CC] = 33;
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0x9D6), 0xF664);
        Convert.FromHexString("02040201").CopyTo(ram, 0xD0);
        ram[0x1CF8] = ram[0x1CF9] = 1;
        ram[0x1D02] = 10;
        ram[0x1D04] = 11;
        Convert.FromHexString("02D1C71980").CopyTo(ram, 0x1D0B);
        ram[0x1F53] = 1;
        ram[0x1878] = 1;
        ram[0x1879] = 2;
        ram[0x187B] = ram[0x1883] = 4;
        ram[0x1882] = 0x19;
        ram[0x1888] = 3;
        return ram;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void BasicMovementsWeatherUsesTheSmallPoolDuringReadyAndBothTeleportDispatches(bool bounded)
    {
        var (weather, _) = PrepareWeatherSlots();
        engine.UseOriginalObjectSlots = bounded;
        engine.Player.Origin = (128, 768);
        var ram = SpongeOpening();
        int remaining = X2StageOpening.ReadRemaining(ram);
        Assert.Equal(142, remaining);
        engine.RestoreX2WeatherSlots(ram);
        engine.AlignX2LogicClock(ram[0x9CC]);
        weather.RestoreWeather(ram, ram[0x9CC]);
        Assert.Equal(bounded ? 0x1878 : 0, weather.CameraEventSlotAddress);
        Assert.False(weather.CandidateDefined);
        engine.RNG.UpdateSeed(BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0x9D6)));
        long initialFrame = engine.FrameCounter;
        using var projection = new MemoryStream();
        using var writer = new BinaryWriter(projection);
        writer.Write(engine.RNG.Value);
        while (--remaining >= -2)
        {
            if (remaining < 0)
            {
                engine.AdvanceX2OpeningClock();
                engine.RNG.NextValue(); // The ordinary stage draw begins on teleport.
            }
            engine.AdvanceX2OpeningEffects(remaining);
            writer.Write(engine.RNG.Value);
        }
        Assert.Equal(initialFrame, engine.FrameCounter);
        // $09D6..D7, frames 0..144 inclusive in basic-weather-source.json's capture.
        Assert.Equal("D8EEC85BD1FDF61AA1E72E2D0F8FFF753EB8EDFE5F890294B4001D020FDE68F1",
            Convert.ToHexString(SHA256.HashData(projection.ToArray())));
        Assert.True(weather.CandidateDefined);
        Assert.Equal(3, weather.Region);
        Assert.Equal(0, weather.Candidate);
        Assert.Equal((byte)1, weather.AppliedWeather);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public void SpongeOpeningWeatherOnlyDrawsForAnActiveOutdoorOwner(bool active, bool indoors)
    {
        var (weather, _) = PrepareWeatherSlots();
        var ram = SpongeOpening();
        if (!active) ram[0x1879] = 0;
        engine.Player.Origin = (128, indoors ? 1024 : 768);
        engine.RestoreX2WeatherSlots(ram);
        weather.RestoreWeather(ram, ram[0x9CC]);
        ushort previous = engine.RNG.Value;
        engine.AdvanceX2OpeningEffects(1);
        Assert.Equal(previous, engine.RNG.Value);
        Assert.Equal(active, weather.CandidateDefined);
    }
}
