using XSharp.Engine;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2StormRainTests
{
    [Theory]
    [InlineData(944, 0, 175)]
    [InlineData(384, 0, 127)]
    [InlineData(0, 0, 255)]
    [InlineData(257, 31, 0)]
    public void RainOwnerAdvancesBothAxesOnlyDuringTheActualDisplay(int markerY, int delayed, int firstY)
    {
        var weather = new X2WeatherTransition();
        weather.SeedRain(unchecked((byte)markerY));
        for (int t = 0; t <= 187; t++)
        {
            if (t == 2) weather.Request(10);
            if (t == 127)
            {
                for (int i = 0; i < delayed; i++)
                    weather.OmitVisit((byte)(t + i));
            }
            weather.Advance(9, 8, (byte)(t < 127 ? t : t + delayed), () => true);
            if (t is 118 or 157 or 183)
            {
                using var stream = new MemoryStream();
                using var serializer = new BinarySerializer(stream) { MemberMetadata = true };
                serializer.WriteObject(weather);
                stream.Position = 0;
                weather = (X2WeatherTransition)serializer.ReadObject();
            }
            int elapsed = System.Math.Clamp(t - 105, 0, 81);
            Assert.Equal(elapsed, weather.RainX);
            Assert.Equal(unchecked((byte)(firstY + 1 - elapsed)), weather.RainY);
            if (t is >= 106 and <= 186)
            {
                Assert.Equal(8, weather.Action);
                int level = t < 157 ? System.Math.Min(15, (t - 106) / 2) : 15 - (t - 157) / 2;
                Assert.Equal(level, weather.RainPalette);
            }
        }
        Assert.Equal(0, weather.Action);
        Assert.Equal((byte)3, weather.AppliedWeather);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(48)]
    [InlineData(77)]
    public void RainAfterALowBandUsesTheClearedAccumulatorRegardlessOfQueuePromotion(int requestAt)
    {
        var weather = new X2WeatherTransition();
        weather.SeedRain(176);
        for (int t = 0; t <= 222; t++)
        {
            if (t == requestAt) weather.Request(8);
            weather.Advance(6, 2, (byte)t, () => true);
        }
        Assert.Equal(8, weather.Action);
        Assert.Equal(1, weather.RainX);
        Assert.Equal(255, weather.RainY);
    }

    [Fact]
    public void RainWrapsTheFourByFourMapOnBothAxesAndUsesVisibleScanlineOne()
    {
        var bank = new byte[896];
        bank[0] = 0xA0;
        bank[1] = 0x60;
        bank[254] = 1;
        var display = new X2StormRain(bank);
        var frame = new X2StormFrame(0, 255, 15, false, 0);
        var pixels = display.Build(frame).Span;
        Assert.Equal(0x3D8E, Bgr555(pixels[0]));
        Assert.Equal(0x354C, Bgr555(pixels[1]));
        Assert.Equal(0x312B, Bgr555(pixels[2]));
        Assert.Equal(0, pixels[3]);
        Assert.Equal(pixels[0], pixels[32]);
        Assert.Equal(pixels[0], pixels[32 * 256]);
        Assert.Equal(pixels[0], pixels[^1]);
        pixels = display.Build(frame with { X = 255, Y = 254 }).Span;
        Assert.Equal(0x3D8E, Bgr555(pixels[0]));
        Assert.Equal(0x3D8E, Bgr555(pixels[257]));
        Assert.Equal(0x354C, Bgr555(pixels[258]));
        Assert.Equal(0x312B, Bgr555(pixels[259]));
        Assert.Equal(0, pixels[260]);
        Assert.Equal(0, display.Build(frame with { Y = 0 }).Span[0]);
    }

    private static int Bgr555(int pixel) =>
        ((pixel >> 19) & 31) | ((pixel >> 6) & 0x3E0) | ((pixel << 7) & 0x7C00);

    [Theory]
    [InlineData(0, false, 0, 0, 0)]
    [InlineData(1, false, 0x421, 0x421, 0x421)]
    [InlineData(14, false, 0x398E, 0x354C, 0x312B)]
    [InlineData(15, false, 0x3D8E, 0x354C, 0x312B)]
    [InlineData(15, true, 0x3D8E, 0x354C, 0x312B)]
    [InlineData(14, true, 0x396D, 0x312B, 0x2D0A)]
    [InlineData(1, true, 0x400, 0, 0)]
    public void RainHasThreeIndependentChannelsPerColor(int level, bool leaving, int first, int second, int third)
    {
        var bank = new byte[896];
        bank[0] = 0xA0;
        bank[1] = 0x60;
        var display = new X2StormRain(bank);
        var colors = display.Build(new(0, 255, (byte)level, leaving, 0)).Span;
        Assert.Equal(first, Bgr555(colors[0]));
        Assert.Equal(second, Bgr555(colors[1]));
        Assert.Equal(third, Bgr555(colors[2]));
        Assert.True(colors[0] < 0 && colors[1] < 0 && colors[2] < 0);
        Assert.Equal(0, colors[3]);
    }

    [Theory]
    [InlineData(0, 963, 9, 15, 37)]
    [InlineData(1, 969, 9, 18, 28)]
    [InlineData(2, 973, 8, 20, 23)]
    [InlineData(3, 973, 7, 22, 22)]
    [InlineData(4, 970, 11, 24, 19)]
    public void RainTilesUseTheInitialPageAndOverlappingRequests(int page, int clear, int first, int second, int third)
    {
        using var input = typeof(X2StormRainTests).Assembly.GetManifestResourceStream("Objects/X2/StormRain.bin");
        Assert.NotNull(input);
        var bank = new byte[896];
        input.ReadExactly(bank);
        Assert.Equal(-1, input.ReadByte());
        var display = new X2StormRain(bank);
        var pixels = display.Build(new(0, 0, 15, false, (byte)page));
        var counts = pixels.ToArray().GroupBy(p => p == 0 ? -1 : Bgr555(p))
            .ToDictionary(g => g.Key, g => g.Count() / 56);
        Assert.Equal((clear, first, second, third), (counts[-1], counts[0x3D8E], counts[0x354C], counts[0x312B]));
    }

    [Theory]
    [InlineData(895)]
    [InlineData(897)]
    public void RainRejectsTruncatedAndExtraPages(int count)
    {
        Assert.Throws<InvalidDataException>(() => new X2StormRain(new byte[count]));
        var rain = new X2StormRain(new byte[896]);
        Assert.Throws<ArgumentOutOfRangeException>(() => rain.Build(new(0, 0, 15, false, 5)));
        Assert.Throws<ArgumentOutOfRangeException>(() => rain.Build(new(0, 0, 16, false, 0)));
    }
}
