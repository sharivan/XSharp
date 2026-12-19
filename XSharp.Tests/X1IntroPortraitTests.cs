using XSharp.Enemies.X1;
using Xunit;

namespace XSharp.Tests;

public sealed class X1IntroPortraitTests
{
    [Fact]
    public void WarningWaitsForTheCueAndKeepsItsPoseUntilPrintingStops()
    {
        var actor = new IntroPortraitControl(IntroSpeaker.Captor);
        Assert.True(actor.Advance(0, true, false));
        Assert.False(actor.Visible);
        for (int i = 0; i < 180; i++)
        {
            Assert.True(actor.Advance(1, i > 10, true));
            Assert.Equal((1, 4, 8, 0xD84D, 0x80), ((int)actor.Phase, (int)actor.Image,
                (int)actor.Remaining, actor.Cursor, actor.Flags));
        }
        Assert.False(actor.Advance(0, true, false));
    }

    [Fact]
    public void ReactionKeepsAnimatingWhileThePageIsHeldAndEndsOnTheNextSpeaker()
    {
        var actor = new IntroPortraitControl(IntroSpeaker.Player);
        Assert.True(actor.Advance(0, false, false));
        Assert.False(actor.Visible);
        for (int i = 0; i < 9; i++)
            Assert.True(actor.Advance(2, false, true));
        Assert.Equal(1, actor.Image);
        Assert.True(actor.Advance(2, true, true));
        Assert.Equal(0xD825, actor.Cursor);
        Assert.Equal(8, actor.Remaining);
        for (int i = 0; i < 53; i++)
        {
            Assert.True(actor.Advance(3, true, true));
            Assert.Equal(4, actor.Phase);
            Assert.Equal(i < 8 ? 0 : i < 12 ? 2 : 3, actor.Image);
            if (i >= 12)
            {
                Assert.Equal(0xD820, actor.Cursor);
                Assert.Equal(8 - (i - 12) % 8, actor.Remaining);
            }
        }
        Assert.False(actor.Advance(4, false, true));
    }

    [Fact]
    public void AllyBlinksOnLongLinesAndRestartsOnlyOnMouthHold()
    {
        var actor = new IntroPortraitControl(IntroSpeaker.Ally);
        foreach (byte cue in new byte[] { 0, 1, 2, 3, 5 })
        {
            Assert.True(actor.Advance(cue, false, true));
            Assert.False(actor.Visible);
        }
        for (int i = 0; i < 2 * 68; i++)
        {
            Assert.True(actor.Advance(i == 0 ? (byte)4 : (byte)5, false, true));
            int tick = i % 68;
            Assert.Equal(tick switch
            {
                < 42 => tick / 6 % 2 == 0 ? 5 : 8,
                < 45 => 6,
                < 50 => 7,
                < 56 => 8,
                < 62 => 5,
                _ => 8
            }, actor.Image);
        }
        for (int i = 0; i < 16; i++)
        {
            Assert.True(actor.Advance(5, true, true));
            Assert.Equal(0xD857, actor.Cursor);
            Assert.Equal(6, actor.Remaining);
        }
        Assert.False(actor.Advance(0, true, false));
    }
}
