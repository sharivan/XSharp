using System.Buffers.Binary;
using System.Security.Cryptography;

using XSharp.Engine.Timing;
using XSharp.Serialization;

using Xunit;

namespace XSharp.Tests;

public sealed class X1HighwayColorTests
{
    [Fact]
    public void ImportFindsLiveControllerAfterVacantAndUnrelatedSlotsWithoutAdvancing()
    {
        var color = new X1HighwayColor();
        var slots = new byte[256];
        slots[10] = 0x11;
        slots[16] = 1;
        slots[26] = 0x15;
        Assert.False(color.RestoreFromSlots(slots));
        Assert.Equal(4, color.Parameter);
        Convert.FromHexString("01010000076F081E013C110700000000").CopyTo(slots, 240);
        Assert.True(color.RestoreFromSlots(slots));
        Assert.Equal((1, 7, 2159, 286, 60, 7),
            (color.Phase, color.Level, color.Left, color.Gap, color.Wait, color.Parameter));
        slots[244] = 8;
        Assert.Throws<ArgumentException>(() => color.RestoreFromSlots(slots));
        Assert.Throws<ArgumentException>(() => color.RestoreFromSlots(slots[..^1]));
        Assert.Equal(7, color.Level);
    }

    [Fact]
    public void ReadyReservesTheParameterUntilTheFirstDispatch()
    {
        var color = new X1HighwayColor();
        Assert.Equal((0, 0, 0, 4), (color.Level, color.Left, color.Gap, color.Parameter));
        color.Advance(0);
        Assert.Equal((0, 0, 367, 0), (color.Level, color.Left, color.Gap, color.Parameter));
    }

    [Theory]
    [InlineData(64, 0)]
    [InlineData(75, 0)]
    [InlineData(76, 1)]
    [InlineData(147, 6)]
    [InlineData(148, 7)]
    [InlineData(291, 1)]
    [InlineData(292, 0)]
    [InlineData(367, 0)]
    [InlineData(495, 5)]
    [InlineData(4527, 7)]
    [InlineData(5999, 0)]
    [InlineData(6000, 0)]
    public void NearestAnchorControlsTheQuantizedIntensity(int scroll, int expected)
    {
        var color = new X1HighwayColor();
        color.Advance(scroll);
        Assert.Equal(expected, color.Level);
        Assert.Equal(expected, color.Parameter);
    }

    [Fact]
    public void JammingerRampClearsOnlyTheLeftWordOnEachChange()
    {
        // WRAM $1D08 in Intro clip 3, samples 54..56, 63..65 and subsequent edges.
        var color = new X1HighwayColor();
        (int Scroll, int Level, int Left, int Gap)[] samples =
        [
            (5049, 0, 4975, 438), (5051, 1, 0, 436), (5052, 1, 4975, 435),
            (5062, 1, 4975, 425), (5064, 2, 0, 423), (5065, 2, 4975, 422),
            (5076, 3, 0, 411), (5087, 4, 0, 400), (5099, 5, 0, 388),
            (5111, 6, 0, 376), (5121, 6, 4975, 366), (5123, 7, 0, 364), (5124, 7, 4975, 363)
        ];
        foreach (var sample in samples)
        {
            color.Advance(sample.Scroll);
            Assert.Equal((sample.Level, sample.Left, sample.Gap), (color.Level, color.Left, color.Gap));
        }
    }

    [Fact]
    public void ExactAnchorAndEndOfTableRetainTheLastGap()
    {
        // TAScar samples 0..4 cross the anchor at 5487 exactly.
        var color = new X1HighwayColor();
        color.Advance(5482);
        color.Advance(5484);
        color.Advance(5485);
        color.Advance(5487);
        Assert.Equal((4975, 2), (color.Left, color.Gap));
        color.Advance(5488);
        Assert.Equal((5487, 255), (color.Left, color.Gap));
        color.Advance(6001);
        Assert.Equal((5999, 255), (color.Left, color.Gap));
        color.Advance(5485);
        Assert.Equal((4975, 2), (color.Left, color.Gap));
    }

    [Fact]
    public void CustomAnchorsSurviveSnapshotsAndEmptyTextRestoresTheDefaultTable()
    {
        var color = new X1HighwayColor();
        color.SetAnchors(" 100\t 500  ");
        color.Advance(300);
        Assert.Equal((7, 0, 200), (color.Level, color.Left, color.Gap));

        using var bytes = new MemoryStream();
        using var serializer = new BinarySerializer(bytes);
        serializer.WriteValue(typeof(X1HighwayColor), color);
        bytes.Position = 0;
        var copy = Assert.IsType<X1HighwayColor>(serializer.ReadValue(typeof(X1HighwayColor)));
        copy.Advance(300);
        Assert.Equal((7, 100, 200), (copy.Level, copy.Left, copy.Gap));
        copy.SetAnchors("");
        copy.Advance(300);
        Assert.Equal((0, 0, 67), (copy.Level, copy.Left, copy.Gap));

        color.SetAnchors("640");
        color.Advance(640);
        Assert.Equal(0, color.Level);
        color.Advance(639);
        Assert.Equal(1, color.Gap);
    }

    [Theory]
    [InlineData("300 100")]
    [InlineData("100 100")]
    [InlineData("100 -1")]
    [InlineData("100 65536")]
    [InlineData("100 200.0")]
    [InlineData("100 two")]
    public void InvalidAnchorInputLeavesThePreviousTableIntact(string invalid)
    {
        var color = new X1HighwayColor();
        color.SetAnchors("100 500");
        Assert.Throws<FormatException>(() => color.SetAnchors(invalid));
        color.Advance(300);
        Assert.Equal((7, 200), (color.Level, color.Gap));
    }

    [Fact]
    public void DeathStillScansOnceThenWaitsSixtyUpdatesAndUsesTheStageClock()
    {
        // Static branch $82:FD0A..FD35. The seven movies contain no death.
        var color = new X1HighwayColor();
        color.Advance(5604);
        color.Advance(5605, true, 190);
        Assert.Equal((1, 60, 4, 5487, 138), (color.Phase, color.Wait, color.Level, color.Left, color.Gap));
        for (int clock = 191; clock <= 250; clock++)
        {
            color.Advance(0, true, clock);
            Assert.Equal(250 - clock, color.Wait);
            Assert.Equal((4, 5487, 138), (color.Level, color.Left, color.Gap));
        }

        using var bytes = new MemoryStream();
        using var serializer = new BinarySerializer(bytes);
        serializer.WriteValue(typeof(X1HighwayColor), color);
        bytes.Position = 0;
        color = Assert.IsType<X1HighwayColor>(serializer.ReadValue(typeof(X1HighwayColor)));

        // Phase 1 remains latched even if HP recovers. Clock 251 is not a fade step.
        color.Advance(0, false, 251);
        Assert.Equal((4, 5487, 138), (color.Level, color.Left, color.Gap));
        for (int clock = 252; clock <= 272; clock++)
        {
            color.Advance(0, false, clock & 255);
            int expected = System.Math.Max(0, 3 - (clock - 252) / 4);
            Assert.Equal((1, 0, expected, expected, 0, 138),
                (color.Phase, color.Wait, color.Level, color.Parameter, color.Left, color.Gap));
        }
    }

    private const string CaptureVariable = "XSHARP_TEST_X1_INTRO_CAPTURES";

    private sealed class IntroCapturesFactAttribute : FactAttribute
    {
        public IntroCapturesFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(CaptureVariable)))
                Skip = $"Set {CaptureVariable} to the seven numbered X1 Intro captures.";
        }
    }

    [IntroCapturesFact]
    public void AllSevenCapturesPreserveTheCompleteControllerAcrossHoldsAndMovieBoundaries()
    {
        // scene_sha256 in docs/parity/x1-intro/{0..6}.json. No ROM needed.
        string[] hashes =
        [
            "08388FA9F09A5D6A8BB9003FA6067364FE365C0BB362E44A84296840C2DFD2E8",
            "937CF9BCE087C8D7FDCA41892E83345BC1A027424BE81B2FF899AC75FD457642",
            "84D948987F92AAE9C5573710FDFEE23137ADB7B11C0E9FC19C3088301E930242",
            "047F3ABAA79453C34B47CD2C1E09980D8D99CDC8E368FBE549C49A815028B1F3",
            "D63522F20FFC95D50FB3F56DF5A3223A59F6CF039E717976E5969784D2080EA1",
            "90C4E91FD20074D07F3623E8AA3F40490013E98F64B589A3F25E866BD8D2335C",
            "7C79004BA3A4BF712CAA5E0E7AA2AFF28DA40F618EACAE27368AA1E003D4DE7F"
        ];
        const int stride = 8192;
        string root = Environment.GetEnvironmentVariable(CaptureVariable)!;
        var color = new X1HighwayColor();
        int lastClock = -1, live = 0, updates = 0, changes = 0;
        Span<byte> expected = [1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0x11, 4, 0, 0, 0, 0];
        for (int clip = 0; clip < hashes.Length; clip++)
        {
            byte[] capture = File.ReadAllBytes(Path.Combine(root, clip.ToString(), "scene.bin"));
            Assert.Equal(hashes[clip], Convert.ToHexString(SHA256.HashData(capture)));
            for (int offset = 0; offset < capture.Length; offset += stride)
            {
                var frame = capture.AsSpan(offset, stride);
                int clock = frame[0xB9C];
                bool held = clock == lastClock;
                lastClock = clock;
                var record = frame.Slice(0x1D08, 16);
                if (record[0] == 0 || record[10] != 0x11)
                    continue;

                live++;
                if (!held)
                {
                    int before = color.Level;
                    color.Advance(BinaryPrimitives.ReadUInt16LittleEndian(frame[0x1E4D..]), (frame[0xBCF] & 127) == 0, clock);
                    updates++;
                    if (color.Level != before)
                        changes++;
                }

                expected[1] = (byte)color.Phase;
                expected[4] = (byte)color.Level;
                BinaryPrimitives.WriteUInt16LittleEndian(expected[5..], (ushort)color.Left);
                BinaryPrimitives.WriteUInt16LittleEndian(expected[7..], (ushort)color.Gap);
                expected[9] = (byte)color.Wait;
                expected[11] = (byte)color.Parameter;
                Assert.True(record.SequenceEqual(expected), $"Controller mismatch at Intro {clip}:{offset / stride}");
            }
        }
        Assert.Equal((9092, 8610, 184), (live, updates, changes));
    }
}
