using XSharp.Enemies.X1;
using XSharp.Engine.Graphics;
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
    public void OriginalSequenceUsesTheNineCenteredAssemblyImagesInHardwareOrder()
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
            (6, 236), (74, 236), (108, 236), (40, 236)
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

    [Theory]
    [InlineData(0, 3, "0040F0 181818 1858B0 203080 50A0F0 78D8F0 804020 808080 B86048 E0E0E0 F04010 F8B080")]
    [InlineData(4, 4, "282828 583880 686868 784830 A0A0A0 C050E8 C06830 D89050 F0D078 F0F0F0")]
    [InlineData(5, 8, "1858B0 382828 683010 68B0F0 787878 804020 A0A0A0 A83008 B86048 E8E8F8 F05008 F0C048 F8B080")]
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
