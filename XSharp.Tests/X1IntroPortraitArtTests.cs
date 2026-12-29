using XSharp.Enemies.X1;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using System.Security.Cryptography;
using XSharp.Math.Fixed.Geometry;

using Xunit;

namespace XSharp.Tests;

public sealed class X1IntroPortraitArtTests
{
    private sealed class MemorySheet : SpriteSheet
    {
        public override Frame AddFrame(Box box, Box hitbox)
        {
            var frame = CreateFrame(frames.Count, box, hitbox, null!, true);
            frames.Add(frame);
            return frame;
        }
    }

    [Fact]
    public void OriginalSequenceUsesTheTwelveCenteredAssemblyImagesInHardwareOrder()
    {
        using var sheet = new MemorySheet();
        var switches = new List<int>();
        IntroPortraitArt.AddFrames(sheet, switches.Add);
        Assert.Equal(new[] { 0, 4, 5 }, switches);
        var frames = sheet.GetFrameSequence("Original");
        (int X, int Y)[] rectangles =
        [
            (798, 2992), (832, 2992), (866, 2992), (900, 2992),
            (179, 80),
            (6, 236), (74, 236), (108, 236), (40, 236),
            (176, 236), (142, 236), (210, 236)
        ];
        Assert.Equal(rectangles.Length, frames.Count);
        for (int i = 0; i < rectangles.Length; i++)
        {
            var (x, y) = rectangles[i];
            var box = frames[i].SourceBox;
            Assert.Equal((x, y, 32, 32), ((int)box.Left, (int)box.Top, (int)box.Width, (int)box.Height));
            Assert.Equal(new Vector(x + 16, y + 16), box.Origin);
        }
    }

    [Fact]
    public void RescueBodyUsesTheKneelingAndCapturedCells()
    {
        using var sheet = new MemorySheet();
        IntroPortraitArt.AddPlayerFrames(sheet);
        var sequence = sheet.GetFrameSequence("Rescue");
        Assert.Equal(5, sequence.Count);
        int[] columns = [794, 885, 825, 854, 918];
        for (int i = 0; i < columns.Length; i++)
        {
            var box = sequence[i].SourceBox;
            Assert.Equal(columns[i], (int)box.Left);
            Assert.Equal(i == 4 ? new Vector(9, 18) : new Vector(11, 11), box.Origin - box.LeftTop);
        }
    }

    [Fact]
    public void CapturedRecoilKeepsTheOriginalPivotsAndJoinsTheFlashWithoutAGap()
    {
        using var sheet = new MemorySheet();
        IntroPortraitArt.AddPlayerFrames(sheet);
        var frames = sheet.GetFrameSequence("Recoil");
        Assert.Equal(4, frames.Count);
        Assert.Equal(IntroPortraitArt.RecoilStart, frames[0].Index);
        (int X, int Y, int Width, int Height)[] expected =
        [
            (-12, -18, 26, 36), (-16, -15, 29, 34),
            (-17, -25, 32, 35), (-17, 10, 32, 13)
        ];
        for (int i = 0; i < frames.Count; ++i)
        {
            var box = frames[i].SourceBox;
            var (x, y, width, height) = expected[i];
            Assert.Equal(new Vector(x, y), box.LeftTop - box.Origin);
            Assert.Equal(new Vector(width, height), box.RightBottom - box.LeftTop);
        }
    }

    [Fact]
    public void ZeroChargeUsesThreeImagesAtTheSameMuzzlePosition()
    {
        using var sheet = new MemorySheet();
        XSharp.Graphics.X1.ZeroX1Art.AddFrames(sheet);
        var orbs = sheet.GetFrameSequence("ChargeOrb");
        Assert.NotNull(orbs);
        Assert.Equal(3, orbs.Count);
        for (int i = 0; i < orbs.Count; i++)
        {
            var box = orbs[i].SourceBox;
            Assert.Equal(16 - 2 * i, (int)box.Width);
            Assert.Equal(new Vector(28, -2), box.Center - box.Origin);
        }
    }

    [Fact]
    public void ZeroBlastUsesAssemblyOffsetsInsteadOfCenteringTheProjectile()
    {
        using var sheet = new MemorySheet();
        XSharp.Graphics.X1.ZeroX1Art.AddFrames(sheet);
        var blast = sheet.GetFrameSequence("Blast");
        (int X, int Y, int W, int H, int OriginX, int OriginY)[] expected =
        [
            (66, 285, 16, 14, 4, 7), (88, 280, 24, 24, 4, 12),
            (118, 286, 28, 12, 4, 6), (152, 288, 32, 8, 4, 4),
            (193, 281, 40, 19, 4, 11), (239, 286, 38, 12, 4, 6),
            (283, 281, 36, 22, 3, 10)
        ];
        Assert.Equal(expected.Length, blast.Count);
        for (int i = 0; i < expected.Length; i++)
        {
            var box = blast[i].SourceBox;
            var anchor = box.Origin - box.LeftTop;
            Assert.Equal(expected[i], ((int)box.Left, (int)box.Top, (int)box.Width, (int)box.Height,
                (int)anchor.X, (int)anchor.Y));
        }
    }

    // RGB555 channels from the next displayed sample of the normal-speed
    // recording. Exclude only portrait rectangles, checked independently.
    [Theory]
    [InlineData(1079, 1212, 112, "88A8E9EA35F1E7331415342ECD162E2C7FA68AC9E650E8E3F50FFBA03B9D4AC7")]
    [InlineData(2290, 2602, 128, "6E3E54F5E1ABB209D00CAF1394318D3BD307B8858A6C28023FD7B5870C778E5C")]
    public void NativeGlyphsColorsAndScrollMatchEveryTextUpdate(int start, int end, int bottom, string expected)
    {
        static byte[] Asset(string name) => File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Fixtures/Capsules", name));
        var canvas = new X1CapsuleDialogueCanvas(Asset("ArmorCapsuleFontX1.bin"), Asset("ArmorCapsuleTextPaletteX1.bin"))
            { FirstScanline = 1 };
        bool farewell = bottom == 128;
        var text = new X1CapsuleDialogueTextControl(RoadAttackerCarrier.IntroMessages.Program(farewell));
        var pixels = new uint[256 * 224];
        var sample = new byte[(bottom - 32) * 177 * 3];
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        for (int tick = start; tick <= end; tick++)
        {
            bool held = farewell || tick is (>= 1169 and <= 1184) or (>= 1194 and <= 1250);
            canvas.Apply(text.Advance(new(StartHeld: held, Frame: (byte)tick)).Commands);
            canvas.RenderWindow(pixels, new(128, (byte)((bottom + 32) / 2), 88, (byte)((bottom - 32) / 2)));
            int offset = 0;
            for (int y = 32; y < bottom; y++)
                for (int x = 40; x <= 216; x++)
                {
                    bool portrait = y >= bottom - 40 && y < bottom - 8 &&
                        (x is >= 176 and < 208 || farewell && x is >= 48 and < 80);
                    uint rgb = portrait ? 0 : pixels[256 * y + x];
                    sample[offset++] = (byte)(rgb >> 19 & 31);
                    sample[offset++] = (byte)(rgb >> 11 & 31);
                    sample[offset++] = (byte)(rgb >> 3 & 31);
                }
            hash.AppendData(sample);
        }
        Assert.Equal(expected, Convert.ToHexString(hash.GetHashAndReset()));
    }

    [Theory]
    [InlineData(0, 3, "0040F0 181818 1858B0 203080 50A0F0 78D8F0 804020 808080 B86048 E0E0E0 F04010 F8B080")]
    [InlineData(4, 4, "282828 583880 686868 784830 A0A0A0 C050E8 C06830 D89050 F0D078 F0F0F0")]
    [InlineData(5, 11, "1858B0 382828 683010 68B0F0 787878 804020 A0A0A0 A83008 B86048 C09020 E8E8F8 F05008 F0C048 F8B080")]
    public void EveryOpaqueAtlasColorHasANonzeroIndex(int first, int last, string atlasRgb)
    {
        string name = IntroPortraitArt.PaletteFor(first);
        if (first != 0)
            Assert.NotEqual(IntroPortraitArt.PaletteFor(first - 1), name);
        for (int image = first; image <= last; image++)
        {
            Assert.Equal(name, IntroPortraitArt.PaletteFor(image));
            var opaque = IntroPortraitArt.ColorsFor(image).Skip(1).Select(c => unchecked((uint)c.ToBgra())).ToHashSet();
            foreach (string color in atlasRgb.Split(' '))
                Assert.Contains(0xFF000000u | Convert.ToUInt32(color, 16), opaque);
        }
    }
}
