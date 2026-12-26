using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using Xunit;

namespace XSharp.Tests;

public sealed class PairedMovieClockTests
{
    private const int Size = 8192;

    [BizHawkCaptureTheory("XSHARP_TEST_X2_CAPTURES")]
    [InlineData("Moth Stage (begin with neons)", 2)]
    [InlineData("Moth Stage (begin with burner)", 0)]
    [InlineData("Moth Stage (slope jumps)", 0)]
    public void ReadsX2PairedCapture(string name, int holds)
    {
        string folder = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_CAPTURES")!, name);
        var movie = Bk2MovieFile.Read(Path.Combine(folder, "source.bk2"));
        using var stream = File.OpenRead(Path.Combine(folder, "scene-memory.bin"));
        var clock = PairedMovieClock.Read(movie, stream);
        Assert.Equal(holds, clock.HoldCount);
        if (holds != 0)
            Assert.Equal(new[] { 484, 491 }, Enumerable.Range(1, movie.FrameCount).Where(clock.IsHeld));
    }

    [BizHawkCaptureTheory("XSHARP_TEST_X2_CAPTURES")]
    [InlineData("Moth Stage (reaching the capsule)", 284, new[] { 105, 115, 282 })]
    [InlineData("Moth Stage (capsule)", 824, new[] { 737, 739 })]
    public void OnlyAnExplicitPrefixCanStopBeforeAnIncompleteActorUpdate(string name, int partialSample, int[] holds)
    {
        string folder = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_CAPTURES")!, name);
        var movie = Bk2MovieFile.Read(Path.Combine(folder, "source.bk2"));
        using var stream = File.OpenRead(Path.Combine(folder, "scene-memory.bin"));
        var error = Assert.Throws<InvalidDataException>(() => PairedMovieClock.Read(movie, stream));
        Assert.Contains($"sample {partialSample}", error.Message);
        stream.Position = 0;
        var clock = PairedMovieClock.Read(movie, stream, partialSample - 1);
        Assert.Equal(holds, Enumerable.Range(1, partialSample - 1).Where(clock.IsHeld));
        Assert.Equal(holds.Length, clock.HoldCount);
        Assert.Equal(partialSample == 824 ? 743 : 0, clock.ScriptedInputs);
        stream.Position = 0;
        Assert.Throws<InvalidDataException>(() => PairedMovieClock.Read(movie, stream, partialSample));
    }

    private static byte[] Samples()
    {
        var bytes = new byte[Size * 4];
        for (int i = 0; i <= 3; i++)
        {
            int offset = i * Size;
            bytes[offset + 0x9CB] = (byte)(i == 3 ? 0 : 255);
            bytes[offset + 0x9CF] = unchecked((byte)(254 + i));
            bytes[offset + 0x9CE] = 255;
            bytes[offset + 0x9D9] = (byte)(i == 0 ? 0 : 2);
        }
        bytes[Size + 0xA8] = 0x80;
        bytes[2 * Size + 0xA9] = 0x02;
        bytes[3 * Size + 0xA9] = 0x80;
        return bytes;
    }

    private static DemoMovie Movie() => new([Keys.DASH, Keys.LEFT, Keys.JUMP]);

    [Fact]
    public void OnlyRepeatedDispatchedTasksHoldEvenWhenButtonsChangeAndCountersWrap()
    {
        var bytes = Samples();
        using var stream = new MemoryStream(bytes);
        var clock = PairedMovieClock.Read(Movie(), bytes.AsSpan(0, Size), stream, OriginalGame.X3);
        Assert.Equal(1, clock.HoldCount);
        Assert.False(clock.IsHeld(0));
        Assert.False(clock.IsHeld(1)); // READY
        Assert.True(clock.IsHeld(2)); // NMI samples Left and releases Dash
        Assert.False(clock.IsHeld(3)); // pending flag alone does not imply a hold
    }

    [Theory]
    [InlineData(OriginalGame.X2, 0, true)]
    [InlineData(OriginalGame.X2, 255, true)]
    [InlineData(OriginalGame.X2, 1, false)]
    [InlineData(OriginalGame.X3, 0, false)]
    [InlineData(OriginalGame.X3, 255, true)]
    public void OnlyX2MayClearPendingBeforeARepeatedTask(OriginalGame game, byte pending, bool allowed)
    {
        var bytes = Samples();
        bytes[Size + 0x9CE] = pending;
        using var stream = new MemoryStream(bytes);
        PairedMovieClock Read() => PairedMovieClock.Read(Movie(), bytes[..Size], stream, game);
        if (allowed)
            Assert.True(Read().IsHeld(2));
        else
            Assert.Throws<InvalidDataException>(Read);
    }

    [Fact]
    public void ScriptedPadDoesNotReplacePhysicalButtonsOrExcuseMismatchedInputOnExit()
    {
        var bytes = Samples();
        bytes[Size + 0x1F63] = 0x14;
        bytes[Size + 0xA8] = 0;
        bytes[2 * Size + 0xA9] = 0;
        var movie = Movie();
        PairedMovieClock Read(OriginalGame game = OriginalGame.X2)
        {
            using var stream = new MemoryStream(bytes);
            return PairedMovieClock.Read(movie, bytes[..Size], stream, game);
        }
        Assert.Equal(2, Read().ScriptedInputs);
        Assert.Equal(Keys.DASH, movie[0]);
        Assert.Equal(Keys.LEFT, movie[1]);
        Assert.Throws<InvalidDataException>(() => Read(OriginalGame.X3));
        bytes[Size + 0xAC] = 0x80;
        Assert.Throws<InvalidDataException>(() => Read());
        bytes[Size + 0xAC] = 0;
        bytes[3 * Size + 0xA9] = 0;
        Assert.Throws<InvalidDataException>(() => Read());
    }

    [Fact]
    public void PrefixStillRequiresTheEntirePairedRecording()
    {
        var bytes = Samples();
        bytes[3 * Size + 0xA9] ^= 1;
        using var stream = new MemoryStream(bytes);
        Assert.Throws<InvalidDataException>(() =>
            PairedMovieClock.Read(Movie(), bytes[..Size], stream, OriginalGame.X2, 2));
        using var shortStream = new MemoryStream(bytes[..(3 * Size)]);
        Assert.Throws<InvalidDataException>(() =>
            PairedMovieClock.Read(Movie(), bytes[..Size], shortStream, OriginalGame.X2, 2));
    }

    [Theory]
    [InlineData(Size + 0x9CE)]
    [InlineData(2 * Size + 0x9CF)]
    [InlineData(2 * Size + 0x9CB)]
    [InlineData(2 * Size + 0x9CC)]
    [InlineData(2 * Size + 0x9DD)]
    [InlineData(2 * Size + 0xD18)]
    [InlineData(2 * Size + 0xA9)]
    [InlineData(3 * Size + 0x9CB)]
    [InlineData(0)]
    public void RejectsMismatchedCapture(int offset)
    {
        var bytes = Samples();
        byte[] start = bytes[..Size];
        bytes[offset] ^= 1;
        using var stream = new MemoryStream(bytes);
        Assert.Throws<InvalidDataException>(() => PairedMovieClock.Read(Movie(), start, stream, OriginalGame.X3));
    }

    [Fact]
    public void RequiresPairedStateAndExactLength()
    {
        var bytes = Samples();
        using var stream = new MemoryStream(bytes);
        Assert.Throws<InvalidDataException>(() => PairedMovieClock.Read(Movie(), stream));
        foreach (int delta in new[] { -1, 1 })
        {
            using var invalid = new MemoryStream(new byte[bytes.Length + delta]);
            Assert.Throws<InvalidDataException>(() => PairedMovieClock.Read(Movie(), bytes[..Size], invalid, OriginalGame.X3));
        }
    }

    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Catfish Stage (begin)", 7)]
    [InlineData("Catfish Stage (climbing to body armor)", 8)]
    [InlineData("Catfish Stage (neons to heart tank)", 0)]
    [InlineData("Catfish Stage (heart tank)", 0)]
    [InlineData("Frost Shield", 21)]
    [InlineData("Tornado Fang", 0)]
    public void ReadsPairedCapture(string name, int holds)
    {
        string root = Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!;
        string folder = Path.Combine(root, name);
        var movie = Bk2MovieFile.Read(Path.Combine(folder, "source.bk2"));
        using var stream = File.OpenRead(Path.Combine(folder, "scene-memory.bin"));
        var clock = PairedMovieClock.Read(movie, stream);
        Assert.Equal(holds, clock.HoldCount);
        if (name == "Catfish Stage (begin)")
        {
            Assert.Equal(new[] { 538, 878, 881, 884, 887, 891, 895 },
                Enumerable.Range(1, movie.FrameCount).Where(clock.IsHeld));
            Assert.False(clock.IsHeld(833));
        }
        if (name == "Frost Shield")
        {
            Assert.False(clock.IsHeld(828));
            foreach (int position in new[] { 796, 4012 })
            {
                Assert.True(clock.IsHeld(position));
                Assert.True(movie[position - 2].HasFlag(Keys.DASH));
                Assert.False(movie[position - 1].HasFlag(Keys.DASH));
            }
        }
    }
}
