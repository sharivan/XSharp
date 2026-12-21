using XSharp.Engine;
using XSharp.Engine.Demos;
using Xunit;

namespace XSharp.Tests;

public sealed class X3MovieClockTests
{
    private const int Size = 8192;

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
        var clock = X3MovieClock.Read(Movie(), bytes.AsSpan(0, Size), stream);
        Assert.Equal(1, clock.HoldCount);
        Assert.False(clock.IsHeld(0));
        Assert.False(clock.IsHeld(1)); // READY
        Assert.True(clock.IsHeld(2)); // NMI samples Left and releases Dash
        Assert.False(clock.IsHeld(3)); // pending flag alone does not imply a hold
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
        Assert.Throws<InvalidDataException>(() => X3MovieClock.Read(Movie(), start, stream));
    }

    [Fact]
    public void RequiresPairedX3StateAndExactLength()
    {
        var bytes = Samples();
        using var stream = new MemoryStream(bytes);
        Assert.Throws<InvalidDataException>(() => X3MovieClock.Read(Movie(), stream));
        foreach (int delta in new[] { -1, 1 })
        {
            using var invalid = new MemoryStream(new byte[bytes.Length + delta]);
            Assert.Throws<InvalidDataException>(() => X3MovieClock.Read(Movie(), bytes[..Size], invalid));
        }
    }

    [Theory]
    [InlineData("Catfish Stage (begin)", 7)]
    [InlineData("Catfish Stage (climbing to body armor)", 8)]
    [InlineData("Catfish Stage (neons to heart tank)", 0)]
    [InlineData("Catfish Stage (heart tank)", 0)]
    [InlineData("Frost Shield", 21)]
    [InlineData("Tornado Fang", 0)]
    public void ReadsPairedCapture(string name, int holds)
    {
        string? root = Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES");
        if (string.IsNullOrWhiteSpace(root)) return;
        string folder = Path.Combine(root, name);
        var movie = Bk2MovieFile.Read(Path.Combine(folder, "source.bk2"));
        using var stream = File.OpenRead(Path.Combine(folder, "scene-memory.bin"));
        var clock = X3MovieClock.Read(movie, stream);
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
