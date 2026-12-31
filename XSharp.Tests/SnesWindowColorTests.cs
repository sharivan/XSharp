using XSharp.Graphics.Snes;
using Xunit;

namespace XSharp.Tests;

public sealed class SnesWindowColorTests
{
    [Fact]
    public void MinimumChannelsSurviveEachLevelAndOrdinaryFadesCanReuseTheSameControl()
    {
        var floor = new XSharp.Engine.FadingControl();
        for (int step = 31; step >= 0; step--)
        {
            byte threshold = (byte)((step << 3) | (step >> 2));
            floor.SetRgbMinimum(threshold);
            Assert.Equal(step == 0 ? 0f : -1f, floor.RenderLevel.W);
            for (int value = 0; value < 256; value++)
            {
                var color = new XSharp.Graphics.Color((byte)value, (byte)(255 - value), (byte)151, (byte)value);
                var result = XSharp.Engine.FadingControl.Apply(color, floor);
                Assert.Equal(System.Math.Max(value, threshold), result.R);
                Assert.Equal(System.Math.Max(255 - value, threshold), result.G);
                Assert.Equal(System.Math.Max(151, (int)threshold), result.B);
                Assert.Equal(color.A, result.A);
            }
        }

        floor.SetRgbMinimum(132);
        floor.Start(XSharp.Graphics.Color.White, 2, XSharp.Engine.FadingFlags.COLORS);
        floor.SeekToPosition(new XSharp.Math.Geometry.Vector4(.5f, .5f, .5f, 0));
        Assert.Equal(floor.FadingLevel, floor.RenderLevel);
        var faded = XSharp.Engine.FadingControl.Apply(new XSharp.Graphics.Color(85, 221, 33, 127), floor);
        Assert.Equal(new XSharp.Graphics.Color(170, 238, 144, 127), faded);
        floor.SetRgbMinimum(247);
        floor.Reset();
        Assert.Equal(XSharp.Math.Geometry.Vector4.Zero, floor.RenderLevel);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WhiteFlashMatchesTheWindowPathForEveryChannelAndAlpha(bool premultiplied) =>
        CheckUniformAdd(premultiplied, redOnly: false);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RedAlarmMatchesTheWindowPathForEveryChannelAndAlpha(bool premultiplied) =>
        CheckUniformAdd(premultiplied, redOnly: true);

    private static void CheckUniformAdd(bool premultiplied, bool redOnly)
    {
        // Include opaque runs, mixed transparency, partially covered edges and a tail
        // shorter than a vector. BG4 is absent, so its window forces the general path
        // without changing any of the selected sources.
        var fast = new SnesWindowColorFrame();
        var reference = new SnesWindowColorFrame();
        var window = new byte[448];
        var source = new int[256 * 259 + 3];
        for (int i = 0; i < source.Length; i++)
        {
            int alpha = i < 65536 ? i >> 8 : i < 65792 || (i & 1) == 0 ? 255 : 0;
            source[i] = alpha << 24 | (i & 255) << 16 | ((i * 7) & 255) << 8 | (255 - (i & 255));
        }
        int[] expected = new int[source.Length], actual = new int[source.Length];
        for (byte level = 0; level < 32; level++)
        {
            byte others = redOnly ? (byte)0 : level;
            byte math = redOnly ? (byte)0x13 : (byte)0x37;
            fast.Configure(0x13, 0, 0, 0, 0, 0, 0, 0, math, level, others, others, window, window);
            reference.Configure(0x13, 8, 0, 0, 0, 0, 0, 0, math, level, others, others, window, window);
            source.CopyTo(actual, 0);
            source.CopyTo(expected, 0);
            fast.Apply(actual, source.Length, 1, SnesColorLayer.ObjectHigh, premultiplied);
            reference.Apply(expected, source.Length, 1, SnesColorLayer.ObjectHigh, premultiplied);
            Assert.True(expected.AsSpan().SequenceEqual(actual), $"level {level}");
        }
    }

    [Fact]
    public void OnlyUniformUnmaskedAdditionCanBypassReadback()
    {
        var frame = new SnesWindowColorFrame();
        var window = new byte[448];
        byte? Filter(byte main = 0x13, byte mask = 0, byte select = 0, byte math = 0x37, byte green = 9)
        {
            frame.Configure(main, mask, 0, 0, 0, 0, 0, select, math, 9, green, 9, window, window);
            return frame.FixedWhiteAddition(SnesColorLayer.Bg1);
        }
        Assert.Equal((byte)9, Filter());
        foreach (var layer in new[] { SnesColorLayer.Bg2, SnesColorLayer.ObjectHigh, SnesColorLayer.Backdrop })
            Assert.Equal((byte)9, frame.FixedWhiteAddition(layer));
        foreach (var layer in new[] { SnesColorLayer.ObjectLow, SnesColorLayer.Bg3, SnesColorLayer.Bg4 })
            Assert.Null(frame.FixedWhiteAddition(layer));
        Assert.Null(Filter(main: 0x12));
        Assert.Null(Filter(mask: 1));
        Assert.Null(Filter(select: 2));
        Assert.Null(Filter(select: 0x40));
        Assert.Null(Filter(math: 0x77));
        Assert.Null(Filter(math: 0xB7));
        Assert.Null(Filter(green: 8));
    }

    [Fact]
    public void OnlyAlarmMapsAndUpperObjectsCanBypassReadbackForRed()
    {
        var frame = new SnesWindowColorFrame();
        var window = new byte[448];
        byte? Filter(byte main = 0x13, byte mask = 0, byte select = 0, byte math = 0x13,
            byte green = 0, byte blue = 0)
        {
            frame.Configure(main, mask, 0, 0, 0, 0, 0, select, math, 9, green, blue, window, window);
            return frame.FixedRedAddition(SnesColorLayer.Bg1);
        }
        Assert.Equal((byte)9, Filter());
        Assert.Null(frame.FixedWhiteAddition(SnesColorLayer.Bg1));
        foreach (var layer in new[] { SnesColorLayer.Bg2, SnesColorLayer.ObjectHigh })
            Assert.Equal((byte)9, frame.FixedRedAddition(layer));
        foreach (var layer in new[] { SnesColorLayer.Backdrop, SnesColorLayer.ObjectLow, SnesColorLayer.Bg3, SnesColorLayer.Bg4 })
            Assert.Null(frame.FixedRedAddition(layer));
        Assert.Null(Filter(main: 0x12));
        Assert.Null(Filter(mask: 1));
        Assert.Null(Filter(select: 2));
        Assert.Null(Filter(select: 0x40));
        Assert.Null(Filter(math: 0x33));
        Assert.Null(Filter(math: 0x53));
        Assert.Null(Filter(math: 0x93));
        Assert.Null(Filter(green: 1));
        Assert.Null(Filter(blue: 1));
    }

    [Fact]
    public void AllWindowSelectorsAndBooleanOperationsMatchTruthTable()
    {
        for (int select = 0; select < 16; select++)
            for (int logic = 0; logic < 4; logic++)
                foreach (bool one in new[] { false, true })
                    foreach (bool two in new[] { false, true })
                    {
                        bool a = one != ((select & 1) != 0), b = two != ((select & 4) != 0);
                        bool both = logic switch
                        {
                            0 => a || b,
                            1 => a && b,
                            2 => a != b,
                            _ => a == b
                        };
                        bool expected = (select & 2) != 0 ? ((select & 8) != 0 ? both : a) : (select & 8) != 0 && b;
                        Assert.Equal(expected, SnesWindowColorFrame.TestWindow(select, logic, one, two));
                    }
    }

    private static SnesWindowColorFrame Frame(byte select = 0x20, byte mathSelect = 0x12, byte mathEnable = 0x7F, byte backgrounds = 0)
    {
        byte[] a = new byte[448], b = new byte[448];
        for (int y = 0; y < 224; y++)
        {
            a[y * 2] = 10;
            a[y * 2 + 1] = 20;
            b[y * 2] = 15;
            b[y * 2 + 1] = 25;
        }
        var frame = new SnesWindowColorFrame();
        frame.Configure(0x13, 0x13, backgrounds, 0, select, 0, 8, mathSelect, mathEnable, 8, 16, 31, a, b);
        return frame;
    }
    private static int[] Pixels(int width = 256, int height = 224)
    {
        return Enumerable.Repeat(unchecked((int) 0xFF082110), width * height).ToArray();
    }

    [Fact]
    public void GigaColorRegionUsesInclusiveBoundsAndTransparentSubscreenSuppressesHalf()
    {
        var pixels = Pixels();
        Frame().Apply(pixels, 256, 224, SnesColorLayer.Bg1);
        Assert.Equal(unchecked((int) 0xFF4AA5FF), pixels[10]);
        Assert.Equal(pixels[10], pixels[20]);
        Assert.Equal(unchecked((int) 0xFF082110), pixels[9]);
        Assert.Equal(pixels[9], pixels[21]);
    }
    [Fact]
    public void ObjectLowPalettesBypassMathAndHighPalettesUseIt()
    {
        var low = Pixels();
        var high = Pixels();
        var frame = Frame();
        frame.Apply(low, 256, 224, SnesColorLayer.ObjectLow);
        frame.Apply(high, 256, 224, SnesColorLayer.ObjectHigh);
        Assert.Equal(unchecked((int) 0xFF082110), low[15]);
        Assert.Equal(unchecked((int) 0xFF4AA5FF), high[15]);
    }
    [Fact]
    public void RingMasksBackgroundInsideInnerOrOutsideOuterAndMathUsesXor()
    {
        var p = Pixels();
        Frame(0xA0, backgrounds: 0xBB).Apply(p, 256, 224, SnesColorLayer.Bg1);
        Assert.Equal(0, p[9]);
        Assert.NotEqual(0, p[10]);
        Assert.NotEqual(0, p[14]);
        Assert.Equal(0, p[15]);
        Assert.Equal(0, p[20]);
        Assert.Equal(0, p[21]);
        var backdrop = Pixels();
        Frame(0xA0).Apply(backdrop, 256, 224, SnesColorLayer.Backdrop);
        Assert.Equal(unchecked((int) 0xFF4AA5FF), backdrop[14]);
        Assert.Equal(unchecked((int) 0xFF082110), backdrop[15]);
        Assert.Equal(unchecked((int) 0xFF4AA5FF), backdrop[25]);
    }
    [Fact]
    public void WidescreenCentersNativeRegionWithoutStretchingAndLeavesTransparentPixelsAlone()
    {
        var p = Pixels(320, 240);
        p[8 * 320 + 42] = 0;
        Frame().Apply(p, 320, 240, SnesColorLayer.Bg1);
        Assert.Equal(0, p[8 * 320 + 42]);
        Assert.Equal(unchecked((int) 0xFF4AA5FF), p[8 * 320 + 52]);
        Assert.Equal(unchecked((int) 0xFF082110), p[8 * 320 + 53]);
    }
    [Theory]
    [InlineData(768, 672)]
    [InlineData(1000, 713)]
    public void RenderTargetScaleDoesNotChangeNativeWindowGeometry(int width, int height)
    {
        var native = Pixels();
        var scaled = Pixels(width, height);
        var frame = Frame();
        frame.Apply(native, 256, 224, SnesColorLayer.Bg1);
        frame.Prepare(width);
        frame.Apply(scaled, width, height, SnesColorLayer.Bg1, viewWidth: 256, viewHeight: 224);
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                Assert.Equal(native[y * 224 / height * 256 + x * 256 / width], scaled[y * width + x]);
    }
    [Fact]
    public void PreparedRowsStillProcessChangedSourcePixelsAndNewPasses()
    {
        var cached = Frame();
        cached.Prepare(768);
        var ordinary = Frame();
        foreach (var layer in new[] { SnesColorLayer.Bg1, SnesColorLayer.ObjectHigh, SnesColorLayer.ObjectLow })
        {
            var a = Pixels(768, 672);
            a[2 * 768 + 31] = unchecked((int) 0xFF224466);
            a[3 * 768 + 31] = 0;
            var b = (int[]) a.Clone();
            cached.Apply(a, 768, 672, layer, viewWidth: 256, viewHeight: 224);
            ordinary.Apply(b, 768, 672, layer, viewWidth: 256, viewHeight: 224);
            Assert.Equal(b, a);
        }
    }
    [Fact]
    public void SaveRestoreCopiesBuffersAndRejectsMalformedPacketsBeforeMutation()
    {
        var model = new XSharp.Gameplay.X2.X2GigaWindowControl();
        model.Initialize(new byte[13], 0, 0, new byte[65536], new byte[20], new byte[14]);
        var state = model.Snapshot;
        var bad = (byte[]) state.Channels.Clone();
        bad[0] = 1;
        bad[1] = 1;
        var packets = (byte[]) state.Tables.Clone();
        packets[0] = 0xFF;
        Assert.Throws<ArgumentException>(() => model.Restore(state with { Channels = bad, Tables = packets }));
        Assert.Equal(state, model.Snapshot with
        {
            Bank = state.Bank,
            Registers = state.Registers,
            SavedRegisters = state.SavedRegisters,
            Tables = state.Tables,
            Channels = state.Channels
        });
        model.Restore(state);
        state.Bank[0] = 33;
        Assert.Equal(0, model.Memory(0, 1)[0]);
    }

    [Fact]
    public void NativeIndirectAndDirectHdmaPacketsDecodeIntoVisibleRows()
    {
        var bank = new byte[65536];
        for (int y = 0; y < 224; y++)
        {
            bank[0xB800 + y * 2] = (byte) y;
            bank[0xB801 + y * 2] = (byte) (255 - y);
        }
        byte[] table = [0xF0, 0, 0xB8, 0xF0, 0xE0, 0xB8, 1, 0xC0, 0xB9, 0, 112, 10, 20, 112, 30, 40, 1, 0, 255, 0];
        byte[] channels = [1, 0x41, 0x26, 2, 9, 0, 0x7F, 1, 1, 0x28, 12, 9, 0, 0];
        var model = new XSharp.Gameplay.X2.X2GigaWindowControl();
        model.Initialize(new byte[13], 0, 0, bank, table, channels);
        byte[] first = new byte[448], second = new byte[448];
        model.CopyWindowRows(first, second);
        Assert.Equal(bank.AsSpan(0xB800, 448).ToArray(), first);
        for (int y = 0; y < 224; y++)
        {
            Assert.Equal(y < 112 ? 10 : 30, second[y * 2]);
            Assert.Equal(y < 112 ? 20 : 40, second[y * 2 + 1]);
        }
        var restored = new XSharp.Gameplay.X2.X2GigaWindowControl();
        restored.Restore(model.Snapshot);
        restored.CopyWindowRows(first, second);
        Assert.Equal(bank.AsSpan(0xB800, 448).ToArray(), first);
    }
}
