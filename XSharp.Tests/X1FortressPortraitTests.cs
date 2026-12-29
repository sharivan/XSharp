using XSharp.Enemies.X1;
using Xunit;

namespace XSharp.Tests;

public sealed class X1FortressPortraitTests
{
    [Theory]
    [InlineData(4, 3, 5)]
    [InlineData(5, 1, 2)]
    public void RepliesObserveSeparateOpeningAndClosingCues(byte variant, byte start, byte end)
    {
        var portrait = new IntroPortraitControl((IntroSpeaker)variant);
        Assert.True(portrait.Advance((byte)(start - 1), false, false));
        Assert.False(portrait.Visible);
        Assert.True(portrait.Advance(start, false, false));
        Assert.True(portrait.Visible);
        Assert.Equal((0xD857, 6, 5), (portrait.Cursor, (int)portrait.Remaining, (int)portrait.Image));
        for (int i = 0; i < 6; i++) Assert.True(portrait.Advance(0, false, false));
        Assert.Equal((0xD85A, 6, 8), (portrait.Cursor, (int)portrait.Remaining, (int)portrait.Image));
        Assert.True(portrait.Advance((byte)(end + 1), 2, false));
        Assert.Equal((0xD857, 6, 5), (portrait.Cursor, (int)portrait.Remaining, (int)portrait.Image));
        Assert.False(portrait.Advance(end, 1, true));
    }

    [Theory]
    [InlineData(0, 1, 0xD87D, 10)]
    [InlineData(2, 1, 0xD885, 11)]
    [InlineData(1, 0, 0xD885, 11)]
    [InlineData(1, 0x81, 0xD885, 11)]
    public void WoundedReplyChoosesFromTheEntirePreviousHoldByte(byte first, byte second, int cursor, byte nextImage)
    {
        var portrait = new IntroPortraitControl(IntroSpeaker.WoundedAlly);
        Assert.True(portrait.Advance(0, first, true));
        Assert.False(portrait.Visible);
        Assert.True(portrait.Advance(1, first, false));
        Assert.Equal((0xD885, 10, 9), (portrait.Cursor, (int)portrait.Remaining, (int)portrait.Image));
        Assert.True(portrait.Advance(1, second, false));
        Assert.Equal((cursor, 9, 9), (portrait.Cursor, (int)portrait.Remaining, (int)portrait.Image));
        for (int i = 0; i < 9; i++) Assert.True(portrait.Advance(1, second, false));
        Assert.Equal((cursor + 3, 10, (int)nextImage, 128),
            (portrait.Cursor, (int)portrait.Remaining, (int)portrait.Image, portrait.Flags));
        Assert.False(portrait.Advance(2, first, true));
    }

    [Fact]
    public void CaptorKeepsTheSameRecordAndCursorBetweenSpeeches()
    {
        var portrait = new IntroPortraitControl(IntroSpeaker.ArmorCaptor);
        Assert.True(portrait.Advance(0, false, true));
        Assert.False(portrait.Visible);
        (byte cue, byte phase, bool visible)[] steps =
        [
            (1, 2, true), (1, 2, true), (2, 4, true), (2, 4, false),
            (5, 4, false), (7, 4, false), (6, 6, true), (0, 6, true)
        ];
        foreach (var (cue, phase, visible) in steps)
        {
            Assert.True(portrait.Advance(cue, false, false));
            Assert.Equal((phase, visible), (portrait.Phase, portrait.Visible));
            Assert.Equal((0xD848, 8, 4), (portrait.Cursor, (int)portrait.Remaining, (int)portrait.Image));
        }
        Assert.False(portrait.Advance(7, true, true));
    }
}
