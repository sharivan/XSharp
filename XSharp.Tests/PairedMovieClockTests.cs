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

    [BizHawkCaptureTheory("XSHARP_TEST_X2_STAG_SCENE")]
    [InlineData(3487, new[] { 216, 254, 763, 768, 1276, 1323, 1328, 2041, 2616 })]
    public void StagPairedClockAcceptsTheHudAcknowledgementDuringTheHeldPass(int inputs, int[] holds)
    {
        string scene = Environment.GetEnvironmentVariable("XSHARP_TEST_X2_STAG_SCENE")!;
        if (Directory.Exists(scene))
            scene = Path.Combine(scene, "scene-memory.bin");
        var folder = Path.GetDirectoryName(Path.GetFullPath(scene))!;
        var movie = Bk2MovieFile.Read(Path.Combine(folder, "source.bk2"));
        Assert.Equal(inputs, movie.FrameCount);
        using var stream = File.OpenRead(scene);
        var clock = PairedMovieClock.Read(movie, stream);
        Assert.Equal(0, clock.ScriptedInputs);
        Assert.Equal(holds.Length, clock.HoldCount);
        Assert.Equal(holds, Enumerable.Range(1, inputs).Where(clock.IsHeld));
    }

    private static byte[] X2HudHold(byte mode = 0, byte life = 18)
    {
        // Stag 1275..1276. Slot zero returns from the HUD with a
        // one-pass delay. $09FF clears only its redraw request.
        var bytes = Samples();
        bytes[Size + 0x30] = 3;
        bytes[2 * Size + 0x30] = 2;
        bytes[2 * Size + 0x31] = 1;
        bytes[2 * Size + 0x9CE] = 0;
        bytes[Size + 0xE4] = 16;
        bytes[Size + 0xE6] = bytes[2 * Size + 0xE6] = 4;
        bytes[Size + 0x1F22] = bytes[2 * Size + 0x1F22] = mode;
        bytes[Size + 0x1FD1] = bytes[2 * Size + 0x1FD1] = 18;
        bytes[Size + 0x9FF] = (byte)(life | 0x80);
        bytes[2 * Size + 0x9FF] = life;
        return bytes;
    }

    [Theory]
    [InlineData(0, 18)]
    [InlineData(2, 7)]
    public void OnlyX2CanAcknowledgeAnUnchangedLifeCountWhileTheHudFinishes(byte mode, byte life)
    {
        var bytes = X2HudHold(mode, life);
        using var stream = new MemoryStream(bytes);
        var clock = PairedMovieClock.Read(Movie(), bytes[..Size], stream, OriginalGame.X2);
        Assert.Equal(1, clock.HoldCount);
        Assert.True(clock.IsHeld(2));
        stream.Position = 0;
        Assert.Throws<InvalidDataException>(() =>
            PairedMovieClock.Read(Movie(), bytes[..Size], stream, OriginalGame.X3));
    }

    [Theory]
    [InlineData(Size + 0x30, 2)]
    [InlineData(2 * Size + 0x31, 0)]
    [InlineData(Size + 0xA0, 16)]
    [InlineData(Size + 0xE4, 0)]
    [InlineData(2 * Size + 0xE4, 16)]
    [InlineData(Size + 0x9CE, 0)]
    [InlineData(2 * Size + 0x9CE, 255)]
    [InlineData(2 * Size + 0x9FF, 17)]
    [InlineData(2 * Size + 0x9DD, 1)]
    [InlineData(2 * Size + 0xD18, 1)]
    [InlineData(2 * Size + 0x1F22, 4)]
    [InlineData(2 * Size + 0x1FD1, 17)]
    public void X2HudAcknowledgementCannotHideAChangedActorOrAnUnfinishedPass(int offset, byte value)
    {
        var bytes = X2HudHold();
        bytes[offset] = value;
        using var stream = new MemoryStream(bytes);
        Assert.Throws<InvalidDataException>(() =>
            PairedMovieClock.Read(Movie(), bytes[..Size], stream, OriginalGame.X2));
    }

    [Fact]
    public void X2HudCannotSetANewMarkerDuringAHold()
    {
        var bytes = X2HudHold();
        bytes[Size + 0x9FF] = 18;
        bytes[2 * Size + 0x9FF] = 0x92;
        using var stream = new MemoryStream(bytes);
        Assert.Throws<InvalidDataException>(() =>
            PairedMovieClock.Read(Movie(), bytes[..Size], stream, OriginalGame.X2));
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

    [Theory]
    [InlineData(0xA6)]
    [InlineData(0xA7)]
    [InlineData(0x1E7A)]
    [InlineData(0x1E7D)]
    [InlineData(0x1E9D)]
    [InlineData(0x1EA1)]
    [InlineData(0x1EBA)]
    [InlineData(0x1EBD)]
    public void X3HeldTaskRejectsPartialCameraOrMapTransfer(int address)
    {
        var bytes = Samples();
        // A two-plane column crossing has already posted two $88-byte
        // strips. The interrupted pass retains them across the next NMI.
        foreach (int frame in new[] { 1, 2 })
        {
            bytes[frame * Size + 0xA6] = 0x10;
            bytes[frame * Size + 0xA7] = 1;
            bytes[frame * Size + 0x1E98] = 1;
        }
        bytes[2 * Size + address] ^= 1;
        using var stream = new MemoryStream(bytes);
        var error = Assert.Throws<InvalidDataException>(() =>
            PairedMovieClock.Read(Movie(), bytes[..Size], stream, OriginalGame.X3));
        Assert.Contains("sample 2", error.Message);
    }

    [Theory]
    [InlineData(OriginalGame.X2, 0, 0)]
    [InlineData(OriginalGame.X3, 4, 0)]
    [InlineData(OriginalGame.X3, 0, 1)]
    public void X3OrdinaryTransferGateDoesNotApplyToOtherDisplayPaths(OriginalGame game, byte mode, byte split)
    {
        var bytes = Samples();
        bytes[Size + 0x9D1] = mode;
        bytes[2 * Size + 0x9D1] = mode;
        bytes[Size + 0x9D5] = split;
        bytes[2 * Size + 0x9D5] = split;
        bytes[Size + 0xA6] = 0x88;
        using var stream = new MemoryStream(bytes);
        Assert.True(PairedMovieClock.Read(Movie(), bytes[..Size], stream, game).IsHeld(2));
    }

    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Catfish Stage (climbing to body armor)")]
    public void X3ClimbRepeatsTheSpriteTaskBeforeTheFirstCommandDash(string name)
    {
        string folder = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!, name);
        var movie = Bk2MovieFile.Read(Path.Combine(folder, "source.bk2"));
        using var stream = File.OpenRead(Path.Combine(folder, "scene-memory.bin"));
        var clock = PairedMovieClock.Read(movie, stream);
        Assert.Equal(new[] { 155, 161, 192, 237, 239, 242, 245, 249 },
            Enumerable.Range(1, movie.FrameCount).Where(clock.IsHeld));

        var ram = new byte[Size];
        int Word(int address) => System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address));
        int Coordinate(int address) => Word(address) | ram[address + 2] << 16;
        stream.Position = 154L * Size;
        for (int sample = 154; sample <= 156; sample++)
        {
            stream.ReadExactly(ram);
            Assert.Equal(Keys.LEFT | Keys.JUMP | Keys.DASH, movie[sample - 1]);
            Assert.Equal(0xCB + sample - 154, (int)ram[0x9CF]);
            Assert.Equal(sample == 156 ? 0x58 : 0x57, (int)ram[0x9CB]);
            Assert.Equal(sample == 156 ? 0x13 : 0x12, (int)ram[0x9CC]);
            Assert.Equal(sample == 156 ? 0 : 0x110, Word(0xA6));
            Assert.Equal(sample == 156 ? 240707 : 241592, Coordinate(0x9DC));
            Assert.Equal(sample == 156 ? 425143 : 425482, Coordinate(0x9DF));
            Assert.Equal(-885, (int)unchecked((short)Word(0x9F2)));
            Assert.Equal(sample == 156 ? 339 : 403, Word(0x9F4));
            if (sample == 154)
            {
                Assert.Equal(0xFF, ram[0x9CE]);
                Assert.Equal(3, ram[0x30]);
                Assert.Equal(0x8DEF, Word(0x132)); // $03:8DEF, inside the CX4 wrapper
                Assert.Equal(3, ram[0x134]);
                Assert.Equal(0xDD5C, Word(0x137));
                Assert.Equal(0x9C5C, Word(0x13A));
            }
            else
            {
                Assert.Equal(0, ram[0x9CE]);
                Assert.Equal(0x0102, Word(0x30));
                Assert.Equal(0x998E, Word(0x13C));
            }
        }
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
