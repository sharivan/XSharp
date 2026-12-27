using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2Cx4SpriteWorkTests
{
    [Theory]
    [InlineData(0, 0, 1628)]
    [InlineData(16, 0, 1452)]
    [InlineData(16, 64, 1453)]
    public void AHorizontalFlipAddsOneInstructionAndFrameBitSevenIsIgnored(int reserved, int flags, int cycles)
    {
        var work = X2Cx4SpriteWork.Measure(Image(1), 0, reserved, [new(0, 0x80, (byte) flags, 0)]);
        Assert.Equal(1, work.Examined);
        Assert.Equal(1, work.Accepted);
        Assert.Equal(127 - reserved, work.Unused);
        Assert.Equal(cycles, work.DeviceCycles);
    }

    [Theory]
    [InlineData(-16, 0, 0, false)]
    [InlineData(-15, 0, 0, true)]
    [InlineData(223, 0, 0, true)]
    [InlineData(224, 0, 0, false)]
    [InlineData(-7, 128, 0, true)]
    [InlineData(-7, 128, 32, false)]
    [InlineData(0, 128, 32, false)]
    [InlineData(1, 128, 32, true)]
    public void VerticalAcceptanceUsesSignedCoordinatesAndTheComponentSize(
        int y, int flags, int attribute, bool accepted)
    {
        var image = Image(1);
        image[Data + 1] = (byte) attribute;
        var work = X2Cx4SpriteWork.Measure(image, 0, 16, [new(0, 0, (byte) flags, unchecked((ushort) y))]);
        Assert.Equal(accepted ? 1 : 0, work.Accepted);
        Assert.Equal((accepted ? 1452 : 1411) + (flags == 0 ? 0 : 1), work.DeviceCycles);
    }

    [Fact]
    public void FullHighTableGroupsAndEarlyCapacityExitHaveDifferentTails()
    {
        var image = Image(4);
        var all = X2Cx4SpriteWork.Measure(image, 0, 16, [new(0, 0, 0, 0)]);
        Assert.Equal(1765, all.DeviceCycles);
        Assert.Equal(4, all.Accepted);
        var capped = X2Cx4SpriteWork.Measure(image, 0, 126, [new(0, 0, 0, 0)]);
        Assert.Equal(2, capped.Examined);
        Assert.Equal(2, capped.Accepted);
        Assert.Equal(0, capped.Unused);
        Assert.Equal(320, capped.DeviceCycles);
        var noRecords = X2Cx4SpriteWork.Measure([], 0, 16, []);
        Assert.Equal(112, noRecords.Unused);
        Assert.Equal(1255, noRecords.DeviceCycles);
    }

    [Fact]
    public void MetadataMustStayWithinTheReviewedLoRomAndOamBounds()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => X2Cx4SpriteWork.Measure([], 0, 128, []));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            X2Cx4SpriteWork.Measure([], 0, 0, new X2Cx4SpriteRecord[65]));
        Assert.Throws<InvalidDataException>(() => X2Cx4SpriteWork.Measure([], 0, 0, [new(0, 0, 0, 0)]));
        Assert.Throws<InvalidDataException>(() => X2Cx4SpriteWork.Measure(Image(0), 0, 0, [new(0, 0, 0, 0)]));
    }

    private const int Directory = 13 * 0x8000;
    private const int Data = Directory + 0x200;

    internal static byte[] Image(byte count)
    {
        byte[] image = new byte[14 * 0x8000];
        image[Directory + 1] = 0x81;
        image[Directory + 2] = 13;
        image[Directory + 0x101] = 0x82;
        image[Directory + 0x102] = 13;
        image[Data] = count;
        return image;
    }
}
