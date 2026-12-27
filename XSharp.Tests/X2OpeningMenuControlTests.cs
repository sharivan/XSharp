using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2OpeningMenuControlTests
{
    [Fact]
    public void OnlyEnabledPollsReplaceTheThreeInputWords()
    {
        var pad = new X2OpeningPad().Poll(Keys.START);
        Assert.Equal(new X2OpeningPad(Keys.START, Keys.NONE, Keys.START), pad);
        Assert.Equal(pad, pad.Poll(Keys.NONE, bypass: true));
        pad = pad.Poll(Keys.START | Keys.DOWN);
        Assert.Equal(new X2OpeningPad(Keys.START | Keys.DOWN, Keys.START, Keys.DOWN), pad);
        pad = pad.Poll(Keys.NONE);
        Assert.Equal(Keys.NONE, pad.Pressed);
        Assert.Equal(Keys.START, pad.Poll(Keys.START).Pressed);
    }

    [Theory]
    [InlineData(Keys.UP, 2)]
    [InlineData(Keys.DOWN, 1)]
    [InlineData(Keys.SELECT, 1)]
    [InlineData(Keys.DOWN | Keys.SELECT, 1)]
    [InlineData(Keys.UP | Keys.DOWN | Keys.SELECT, 2)]
    [InlineData(Keys.LEFT | Keys.RIGHT | Keys.JUMP | Keys.SHOT, 0)]
    public void DirectionsPrecedeConfirmationAndOnlyUnconfirmedVisitsDraw(Keys pressed, int firstChoice)
    {
        var menu = new X2OpeningMenuControl();
        var rng = new RNG();
        int draws = 0;
        rng.Advanced += (_, _) => draws++;
        for (int i = 1; i <= 3; i++)
        {
            menu.Advance(pressed, rng);
            Assert.Equal((firstChoice * i) % 3, menu.Choice);
            Assert.Equal(firstChoice == 0 ? 0xFF - i : 0xEF, menu.Countdown);
            Assert.Equal(i, draws);
        }
        menu.Advance(pressed | Keys.START, rng);
        Assert.Equal(firstChoice, menu.Choice);
        Assert.Equal(4, menu.Phase);
        Assert.Equal(60, menu.Countdown);
        Assert.Equal(3, draws);
    }

    [Fact]
    public void UnconfirmedLastVisitDrawsAndClearsTheSelectionOnTimeout()
    {
        var menu = new X2OpeningMenuControl();
        var rng = new RNG();
        int draws = 0;
        rng.Advanced += (_, _) => draws++;
        menu.Advance(Keys.UP, rng);
        for (int i = 1; i < 239; i++)
            menu.Advance(Keys.NONE, rng);
        Assert.Equal(1, menu.Countdown);
        Assert.Equal(2, menu.Choice);
        Assert.Equal(X2OpeningMenuExit.None, menu.Exit);
        menu.Advance(Keys.NONE, rng);
        Assert.Equal(240, draws);
        Assert.Equal(X2OpeningMenuExit.Timeout, menu.Exit);
        Assert.Equal(0, menu.Phase);
        Assert.Equal(0, menu.Choice);
        Assert.Throws<InvalidOperationException>(() => menu.Advance(Keys.START, rng));
    }

    [Fact]
    public void AnotherStartEdgeClearsTheCountdownAndReplacesTheRiseOnTheNextVisit()
    {
        var rng = new RNG();
        var menu = new X2OpeningMenuControl();
        var pad = new X2OpeningPad().Poll(Keys.START | Keys.DOWN);
        menu.Advance(pad.Pressed, rng);
        pad = pad.Poll(Keys.START);
        menu.Advance(pad.Pressed, rng);
        Assert.Equal(59, menu.Countdown);
        pad = pad.Poll(Keys.NONE).Poll(Keys.START | Keys.UP);
        menu.Advance(pad.Pressed, rng);
        Assert.Equal(1, menu.Choice);
        Assert.Equal(0, menu.Countdown);
        Assert.False(menu.TransitionPosted);
        byte brightness = menu.Brightness;
        Assert.True(menu.TransitionActive);
        menu.Advance(Keys.NONE, rng);
        Assert.True(menu.TransitionPosted);
        Assert.Equal(brightness - 1, menu.Brightness);
        Assert.Equal(2, menu.TransitionDelay);
        Assert.Equal(RNG.INITIAL_SEED, rng.Value);
    }

    [Fact]
    public void AFullCountdownWaitsForBothZeroAndForcedBlankBeforeTheRoute()
    {
        var menu = new X2OpeningMenuControl();
        var rng = new RNG();
        Assert.Equal(1, menu.Brightness);
        menu.Advance(Keys.START, rng);
        for (int i = 1; i <= 60; i++)
        {
            menu.Advance(Keys.DOWN, rng);
            Assert.Equal(60 - i, menu.Countdown);
            Assert.False(menu.TransitionPosted);
        }
        Assert.False(menu.TransitionActive);
        Assert.Equal(15, menu.Brightness);
        menu.Advance(Keys.NONE, rng);
        Assert.True(menu.TransitionPosted);
        Assert.Equal(14, menu.Brightness);
        for (int i = 1; i <= 29; i++)
        {
            menu.Advance(Keys.START, rng);
            Assert.Equal(14 - i / 2, menu.Brightness);
            Assert.Equal(X2OpeningMenuExit.None, menu.Exit);
        }
        menu.Advance(Keys.NONE, rng);
        Assert.Equal(0x80, menu.Brightness);
        Assert.True(menu.TransitionActive);
        menu.Advance(Keys.NONE, rng);
        Assert.False(menu.TransitionActive);
        Assert.Equal(X2OpeningMenuExit.None, menu.Exit);
        menu.Advance(Keys.NONE, rng);
        Assert.Equal(X2OpeningMenuExit.Selected, menu.Exit);
        Assert.Equal(0, menu.Choice);
        Assert.Throws<InvalidOperationException>(() => menu.Advance(Keys.NONE, rng));
    }

    private const string CaptureRoot = "XSHARP_TEST_X2_OPENING";

    // The source BK2 supplies all input. The first post-setup sample identifies
    // the comparison window. WRAM cannot set the control, RNG, pad or timing.
    [BizHawkCaptureTheory(CaptureRoot)]
    [InlineData("BSNESv115+", "637079014421563283CDED6AEAA0604597B2E33C")]
    public void CapturedMenuMatchesUntilDispatchWithoutCorrectingState(string core, string revision)
    {
        string directory = Environment.GetEnvironmentVariable(CaptureRoot)!;
        using var metadata = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(directory, "metadata.json")));
        var root = metadata.RootElement;
        var scene = root.GetProperty("scene_memory");
        using var source = File.OpenRead(Path.Combine(directory, "source.bk2"));
        using var capture = File.OpenRead(Path.Combine(directory, "scene-memory.bin"));
        Assert.Equal(Convert.FromHexString(root.GetProperty("movie_sha256").GetString()!), SHA256.HashData(source));
        Assert.Equal(Convert.FromHexString(scene.GetProperty("sha256").GetString()!), SHA256.HashData(capture));
        source.Position = capture.Position = 0;
        var movie = Bk2MovieFile.Read(source);
        Assert.Equal(DemoSource.BizHawk, movie.Source);
        Assert.Equal(DemoStart.PowerOn, movie.Start);
        Assert.Equal(core, movie.Core);
        Assert.Equal(revision, movie.Headers["SHA1"]);
        Assert.Equal("x2-usa-low-wram-v1", scene.GetProperty("layout").GetString());
        Assert.Equal(0, scene.GetProperty("first_frame").GetInt32());
        Assert.Equal(movie.FrameCount + 1, scene.GetProperty("frame_count").GetInt32());
        byte[] ram = new byte[8192];
        Assert.Equal(ram.Length, scene.GetProperty("bytes_per_frame").GetInt32());
        Assert.Equal((movie.FrameCount + 1L) * ram.Length, capture.Length);

        ushort Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address));
        static int MenuBits(Keys keys) => (keys.HasUp() ? 8 : 0) | (keys.HasDown() ? 4 : 0) |
            (keys.HasStart() ? 16 : 0) | (keys.HasSelect() ? 32 : 0);

        var rng = new RNG();
        var menu = new X2OpeningMenuControl();
        var pad = new X2OpeningPad();
        int previousPass = -1;
        for (int frame = 0; frame <= movie.FrameCount; frame++)
        {
            capture.ReadExactly(ram);
            if (frame > 0)
                pad = pad.Poll(movie[frame - 1]);
            if (previousPass == -1)
            {
                if (ram[0x38] != 2 || ram[0x39] != 2 || ram[0x3B] != 0xFF || Word(0x72) != 0x864D)
                    continue;
            }
            else
            {
                Assert.Equal((previousPass + 1) & 255, ram[0x9CB]);
                menu.Advance(pad.Pressed, rng);
            }
            previousPass = ram[0x9CB];
            Assert.Equal(0, ram[0x1F63]);
            Assert.Equal(MenuBits(pad.Held), ram[0xA9] & 0x3C);
            Assert.Equal(MenuBits(pad.Previous), ram[0xAB] & 0x3C);
            Assert.Equal(MenuBits(pad.Pressed), ram[0xAD] & 0x3C);
            Assert.Equal(menu.Phase, ram[0x39]);
            Assert.Equal(menu.TransitionPosted ? 1 : 0, ram[0x3A]);
            Assert.Equal(menu.Countdown, ram[0x3B]);
            Assert.Equal(menu.Choice, ram[0x3C]);
            Assert.Equal(menu.TransitionActive ? 2 : 0, ram[0x70]);
            Assert.Equal(menu.TransitionDelay, ram[0x71]);
            Assert.Equal(menu.TransitionPosted ? 0x865F : 0x864D, Word(0x72));
            Assert.Equal(menu.Brightness, ram[0xB4]);
            Assert.Equal(rng.Value, Word(0x9D6));
            if (menu.Exit != X2OpeningMenuExit.None)
                break;
        }
        Assert.Equal(X2OpeningMenuExit.Selected, menu.Exit);
        Assert.Equal(0, ram[0x9D9]); // $00:91F5 clears the player block before the branch.
    }
}
