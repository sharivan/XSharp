using XSharp.Engine;
using XSharp.Engine.Menus;
using XSharp.Serialization;

using Xunit;

namespace XSharp.Tests;

public sealed class X1PasswordScreenTests
{
    [Fact]
    public void IntroExitReproducesTheCapturedPasswordAndEveryRandomCallThroughMovieEnd()
    {
        var screen = new X1PasswordScreen();
        var rng = new RNG(0x2789);
        int draws = 0;
        ushort Roll()
        {
            draws++;
            return rng.NextValue();
        }

        // Vile clip, USA Rev 1. The caller cleared gameplay on sample 2922.
        for (int frame = 2923; frame <= 3107; frame++)
        {
            draws = 0;
            screen.Advance(false, Roll);
            Assert.Equal(frame - 2922, screen.Age);
            Assert.Equal(frame < 2926 ? 0 : frame < 2982 ? 2 : 4, screen.Phase);
            Assert.Equal(frame == 2926, screen.MusicRequested);
            Assert.Equal(frame >= 2951, screen.Ready);
            Assert.Equal(frame < 2952, screen.ForcedBlank);
            Assert.Equal(System.Math.Clamp((frame - 2950) / 2, 0, 15), screen.Brightness);
            Assert.Equal(frame >= 2982, screen.AcceptsInput);
            Assert.False(screen.Finished);
            int expected = frame switch
            {
                2926 => 1,
                2951 => 12,
                < 2982 => 0,
                3002 or 3015 or 3018 or 3050 or 3094 or 3096 => 13,
                _ => 12
            };
            Assert.Equal(expected, draws);
            if (frame == 2926)
                Assert.Equal(0x76FF, rng.Value);
            if (frame == 2951)
                Assert.Equal(0x3B1E, rng.Value);

            for (int i = 0; i < X1PasswordScreen.Count; i++)
            {
                Assert.Equal(frame < 2926 ? 0 : "767776777766"[i] - '0', screen.Choice(i));
                if (!screen.Ready)
                    continue;

                Assert.Equal("427175553545"[i] - '0', screen.Digit(i));
                Assert.Equal("101011110111"[i] - '0', screen.DigitPalette(i));
                Assert.Equal(0, screen.Figure(i));
                Assert.Equal("011111110001"[i] == '1', screen.Flipped(i));
                Assert.Equal((53 + 48 * (i % 4), 34 + 48 * (i / 4)), screen.DigitPosition(i));
                Assert.Equal((60 + 48 * (i % 4), 55 + 48 * (i / 4)), screen.FigurePosition(i));
            }
        }
        Assert.Equal(0xA663, rng.Value);
    }

    [Theory]
    [InlineData(0x00, "242220110400", "065747472773")]
    [InlineData(0x3F, "643234532600", "560760264273")]
    [InlineData(0x40, "242662311544", "065303776637")]
    [InlineData(0x60, "643676733744", "560375561537")]
    [InlineData(0x80, "366320154422", "321447410710")]
    [InlineData(0xA0, "767334576622", "427460255210")]
    [InlineData(0xC0, "366762355566", "321103717645")]
    [InlineData(0xFF, "767776777766", "427175553545")]
    public void TheIntroHasEightPossibleDisplays(int roll, string choices, string images)
    {
        var screen = new X1PasswordScreen();
        for (int tick = 0; tick < 29; tick++)
            screen.Advance(false, () => (ushort)roll);
        Assert.True(screen.Ready);

        for (int i = 0; i < X1PasswordScreen.Count; i++)
        {
            Assert.Equal(choices[i] - '0', screen.Choice(i));
            Assert.Equal(images[i] - '0', screen.Digit(i));
        }
    }

    [Fact]
    public void ConfirmationUsesTheCurrentLevelOnlyAfterFadeAndUpdatesTheFiguresOnceMore()
    {
        var screen = new X1PasswordScreen();
        for (int tick = 0; tick < 60; tick++)
            screen.Advance(true, () => 0);
        Assert.True(screen.AcceptsInput);
        screen.Advance(false, () => 0);
        Assert.True(screen.AcceptsInput);
        int calls = 0;
        screen.Advance(true, () => { calls++; return 0; });
        Assert.Equal(12, calls);
        Assert.False(screen.AcceptsInput);
        Assert.Equal(6, screen.Phase);
        for (int step = 0; step < 32; step++)
        {
            screen.Advance(true, () => throw new InvalidOperationException());
            Assert.False(screen.Finished);
            Assert.Equal(14 - System.Math.Min(step / 2, 14), screen.Brightness);
            Assert.Equal(step >= 30, screen.ForcedBlank);
        }

        screen.Advance(false, () => throw new InvalidOperationException());
        Assert.True(screen.Finished);
        Assert.False(screen.Ready);
        Assert.Equal(0, screen.Phase);
        int age = screen.Age;
        screen.Advance(true, () => throw new InvalidOperationException());
        Assert.Equal(age, screen.Age);
    }

    [Fact]
    public void ATriggeredFigureSkipsItsOwnRollUntilBothAnimationsEnd()
    {
        var screen = new X1PasswordScreen();
        for (int tick = 0; tick < 60; tick++)
            screen.Advance(false, () => 0);
        Assert.True(screen.AcceptsInput);
        int calls = 0;
        screen.Advance(false, () => (ushort)(calls++ == 0 ? 0x3A : 0));
        Assert.Equal(13, calls);

        const string images = "0000" + "111" + "222" + "333" + "222" + "333" + "22222222" + "22222" + "111" + "00" + "11";
        for (int step = 0; step < images.Length; step++)
        {
            Assert.Equal(images[step] - '0', screen.Figure(11));
            Assert.Equal(0, screen.Figure(0));
            calls = 0;
            screen.Advance(false, () => { calls++; return 0; });
            Assert.Equal(11, calls);
        }
        Assert.Equal(0, screen.Figure(11));
        calls = 0;
        screen.Advance(false, () => { calls++; return 0; });
        Assert.Equal(12, calls);
    }

    [Fact]
    public void SnapshotPreservesTheGeneratedGridAndAnimationWithoutKeepingTheRandomCallback()
    {
        var screen = new X1PasswordScreen();
        var rng = new RNG(0x2789);
        for (int tick = 0; tick < 60; tick++)
            screen.Advance(false, rng.NextValue);
        int calls = 0;
        screen.Advance(false, () => (ushort)(calls++ == 0 ? 0x3A : 0));
        for (int step = 0; step < 8; step++)
            screen.Advance(false, () => 0);

        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteValue(typeof(X1PasswordScreen), screen);
        stream.Position = 0;
        var copy = Assert.IsType<X1PasswordScreen>(serializer.ReadValue(typeof(X1PasswordScreen)));
        var restoredRng = new RNG(rng.Value);
        for (int step = 0; step < 40; step++)
        {
            Assert.Equal(screen.Age, copy.Age);
            Assert.Equal(screen.Phase, copy.Phase);
            Assert.Equal(screen.Brightness, copy.Brightness);
            for (int i = 0; i < X1PasswordScreen.Count; i++)
            {
                Assert.Equal(screen.Choice(i), copy.Choice(i));
                Assert.Equal(screen.Flipped(i), copy.Flipped(i));
                Assert.Equal(screen.Figure(i), copy.Figure(i));
            }
            screen.Advance(false, rng.NextValue);
            copy.Advance(false, restoredRng.NextValue);
            Assert.Equal(rng.Value, restoredRng.Value);
        }
    }
}
