using System;
using System.Numerics;
using System.Runtime.InteropServices;

namespace XSharp.Graphics.Snes;

public enum SnesColorLayer
{
    Bg1, Bg2, Bg3, Bg4, ObjectLow, ObjectHigh, Backdrop
}

/// <summary>Native windows and color math for one main-screen pass.
/// With no secondary image the second operand uses the fixed color.</summary>
public sealed class SnesWindowColorFrame
{
    private readonly byte[] one = new byte[448], two = new byte[448];
    private int[] previousSourceRow = [];
    private ReadOnlyMemory<int> subscreen;

    /// <summary>Supply the already resolved 256 by 224 secondary pixels
    /// for this configuration. Transparent pixels fall back to COLDATA.
    /// The caller owns this memory until the last pass of the frame.</summary>
    public void SetSubscreen(ReadOnlyMemory<int> pixels)
    {
        if (pixels.Length != 256 * 224)
            throw new ArgumentException("A complete native secondary frame is required.", nameof(pixels));
        subscreen = pixels;
    }

    /// <summary>Optional precache for scaled nearest-neighbor targets. Repeated
    /// source rows can reuse their completed transform without per-frame allocation.</summary>
    public void Prepare(int width)
    {
        if (width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width));
        previousSourceRow = new int[width];
    }
    public byte MainScreen
    {
        get; private set;
    }
    public byte MainWindow
    {
        get; private set;
    }
    public byte Select12
    {
        get; private set;
    }
    public byte Select34
    {
        get; private set;
    }
    public byte SelectObject
    {
        get; private set;
    }
    public byte BackgroundLogic
    {
        get; private set;
    }
    public byte ObjectLogic
    {
        get; private set;
    }
    public byte MathSelect
    {
        get; private set;
    }
    public byte MathEnable
    {
        get; private set;
    }
    public byte Red
    {
        get; private set;
    }
    public byte Green
    {
        get; private set;
    }
    public byte Blue
    {
        get; private set;
    }

    public void Configure(byte mainScreen, byte mainWindow, byte select12, byte select34, byte selectObject,
        byte backgroundLogic, byte objectLogic, byte mathSelect, byte mathEnable, byte red, byte green, byte blue,
        ReadOnlySpan<byte> windowOne, ReadOnlySpan<byte> windowTwo)
    {
        if (windowOne.Length < 448 || windowTwo.Length < 448)
            throw new ArgumentException("Two complete native window rows are required.");
        windowOne[..448].CopyTo(one);
        windowTwo[..448].CopyTo(two);
        subscreen = default;
        MainScreen = mainScreen;
        MainWindow = mainWindow;
        Select12 = select12;
        Select34 = select34;
        SelectObject = selectObject;
        BackgroundLogic = backgroundLogic;
        ObjectLogic = objectLogic;
        MathSelect = mathSelect;
        MathEnable = mathEnable;
        Red = (byte) (red & 31);
        Green = (byte) (green & 31);
        Blue = (byte) (blue & 31);
    }

    public static bool TestWindow(int select, int logic, bool one, bool two)
    {
        bool first = one ^ ((select & 1) != 0), second = two ^ ((select & 4) != 0);
        if ((select & 2) == 0)
            return (select & 8) != 0 && second;
        if ((select & 8) == 0)
            return first;
        return (logic & 3) switch
        {
            0 => first || second,
            1 => first && second,
            2 => first != second,
            _ => first == second
        };
    }
    private static bool Region(int mode, bool inside)
    {
        return (mode & 3) switch
        {
            0 => true,
            1 => inside,
            2 => !inside,
            _ => false
        };
    }

    /// <summary>The uniform X3 addition at $07:EF10. No window, clipping,
    /// subscreen, half math or subtraction can affect any selected pixel.</summary>
    public byte? FixedWhiteAddition(SnesColorLayer layer) =>
        MainScreen == 0x13 && MainWindow == 0 && MathSelect == 0 && MathEnable == 0x37 &&
        Red == Green && Red == Blue &&
        layer is SnesColorLayer.Bg1 or SnesColorLayer.Bg2 or SnesColorLayer.ObjectHigh or SnesColorLayer.Backdrop
            ? Red : null;

    /// <summary>X2 $29:9A96 and $08:8118. The red alarm leaves the
    /// backdrop and objects in palettes 0..3 outside color math.</summary>
    public byte? FixedRedAddition(SnesColorLayer layer) =>
        MainScreen == 0x13 && MainWindow == 0 && MathSelect == 0 && MathEnable == 0x13 &&
        Green == 0 && Blue == 0 &&
        layer is SnesColorLayer.Bg1 or SnesColorLayer.Bg2 or SnesColorLayer.ObjectHigh
            ? Red : null;

    private void AddFixedColor(Span<int> pixels, bool premultiplied)
    {
        uint channels = (uint)(Red << 16 | Green << 8 | Blue);
        int i = 0;
        if (Vector.IsHardwareAccelerated)
        {
            var packed = MemoryMarshal.Cast<int, uint>(pixels);
            var add = Vector.AsVectorByte(new Vector<uint>(channels));
            var limit = new Vector<byte>(31);
            var alpha = new Vector<uint>(0xFF000000);
            var high = new Vector<uint>(0x00070707);
            for (; i <= packed.Length - Vector<uint>.Count; i += Vector<uint>.Count)
            {
                var color = new Vector<uint>(packed[i..]);
                var coverage = color & alpha;
                if (coverage == Vector<uint>.Zero) continue;
                var opaque = Vector.Equals(coverage, alpha);
                if (Vector.BitwiseAnd(opaque, alpha) != coverage)
                {
                    for (int j = i; j < i + Vector<uint>.Count; j++) AddPixel(ref pixels[j]);
                    continue;
                }
                // Five-bit sums cannot carry into the next byte. Clamp them
                // independently and restore the top three bits in the low positions.
                var five = Vector.AsVectorByte(color >> 3) & limit;
                var sum = Vector.AsVectorUInt32(Vector.Min(five + add, limit));
                var rgb = (sum << 3) | ((sum >> 2) & high);
                Vector.ConditionalSelect(opaque, rgb | alpha, color).CopyTo(packed[i..]);
            }
        }
        for (; i < pixels.Length; i++) AddPixel(ref pixels[i]);

        void AddPixel(ref int pixel)
        {
            uint color = unchecked((uint)pixel);
            int alpha = (int)(color >> 24);
            if (alpha == 0) return;
            int Channel(int shift)
            {
                int value = (int)(color >> shift & 255);
                if (premultiplied && alpha != 255)
                    value = System.Math.Min(255, (value * 255 + alpha / 2) / alpha);
                int sum = System.Math.Min(31, (value >> 3) + (int)(channels >> shift & 31));
                return sum << 3 | sum >> 2;
            }
            pixel = alpha << 24 | Channel(16) << 16 | Channel(8) << 8 | Channel(0);
        }
    }

    /// <summary>Transform a pass in place. Pixels read from an alpha render
    /// target are unpremultiplied before the next ordinary alpha-blended draw.</summary>
    public void Apply(Span<int> pixels, int width, int height, SnesColorLayer layer, bool premultiplied = true, int viewWidth = 0, int viewHeight = 0)
    {
        if (width <= 0 || height <= 0 || pixels.Length != checked(width * height))
            throw new ArgumentException("Invalid render pass extent.");
        if (viewWidth == 0)
            viewWidth = width;
        if (viewHeight == 0)
            viewHeight = height;
        if (viewWidth <= 0 || viewHeight <= 0)
            throw new ArgumentException("Invalid world viewport extent.");
        if (FixedWhiteAddition(layer).HasValue || FixedRedAddition(layer).HasValue)
        {
            AddFixedColor(pixels, premultiplied);
            return;
        }
        int source = layer switch
        {
            SnesColorLayer.ObjectLow or SnesColorLayer.ObjectHigh => 4,
            SnesColorLayer.Backdrop => 5,
            _ => (int) layer
        };
        int selection = source < 4 ? ((source < 2 ? Select12 : Select34) >> ((source & 1) * 4) & 15) : SelectObject & 15;
        int logic = source < 4 ? BackgroundLogic >> (source * 2) & 3 : ObjectLogic & 3;
        bool layerEnabled = source == 5 || (MainScreen & (1 << source)) != 0;
        bool windowEnabled = source != 5 && (MainWindow & (1 << source)) != 0;
        bool mathEnabled = (MathEnable & (1 << source)) != 0 && layer != SnesColorLayer.ObjectLow;
        bool subtract = (MathEnable & 128) != 0;
        int offsetX = (viewWidth - 256) / 2, offsetY = (viewHeight - 224) / 2;
        ReadOnlySpan<int> secondary = mathEnabled && (MathSelect & 2) != 0 ? subscreen.Span : default;
        int previousNativeRow = int.MinValue;
        for (int y = 0; y < height; y++)
        {
            int nativeY = (int) ((long) y * viewHeight / height) - offsetY;
            int row = System.Math.Clamp(nativeY, 0, 223) * 2;
            // Window bounds extend to the viewport margins. A secondary
            // image does not, including the cached rows above and below it.
            bool hasSecondary = !secondary.IsEmpty && (uint)nativeY < 224;
            if (previousSourceRow.Length == width)
            {
                var sourceRow = pixels.Slice(y * width, width);
                if (nativeY == previousNativeRow && sourceRow.SequenceEqual(previousSourceRow))
                {
                    pixels.Slice((y - 1) * width, width).CopyTo(sourceRow);
                    continue;
                }
                sourceRow.CopyTo(previousSourceRow);
                previousNativeRow = nativeY;
            }
            (int Left, int Right) Bounds(byte left, byte right)
            {
                if (left > right)
                    return (1, 0);
                int Scale(int at) => (int) System.Math.Ceiling((double) at * width / viewWidth);
                return (left == 0 && viewWidth != 256 ? 0 : Scale(left + offsetX), right == 255 && viewWidth != 256 ? width - 1 : Scale(right + offsetX + 1) - 1);
            }
            var firstBounds = Bounds(one[row], one[row + 1]);
            var secondBounds = Bounds(two[row], two[row + 1]);
            uint lastColor = 0, lastOperand = 0;
            int lastFlags = -1, lastResult = 0;
            for (int x = 0; x < width; x++)
            {
                int at = y * width + x;
                uint color = unchecked((uint) pixels[at]);
                int alpha = (int) (color >> 24);
                if (alpha == 0)
                    continue;
                bool first = x >= firstBounds.Left && x <= firstBounds.Right, second = x >= secondBounds.Left && x <= secondBounds.Right;
                if (!layerEnabled || windowEnabled && TestWindow(selection, logic, first, second))
                {
                    pixels[at] = 0;
                    continue;
                }
                bool insideColor = TestWindow(SelectObject >> 4, ObjectLogic >> 2, first, second);
                bool main = Region(MathSelect >> 6, insideColor);
                bool math = mathEnabled && Region(MathSelect >> 4, insideColor);
                int flags = (main ? 1 : 0) | (math ? 2 : 0);
                uint operand = 0;
                if (math && hasSecondary)
                {
                    int nativeX = (int) ((long) x * viewWidth / width) - offsetX;
                    if ((uint)nativeX < 256)
                        operand = unchecked((uint)secondary[nativeY * 256 + nativeX]);
                }
                if (color == lastColor && flags == lastFlags && operand == lastOperand)
                {
                    pixels[at] = lastResult;
                    continue;
                }
                // A transparent sub screen uses fixed color and suppresses half
                // math when CGWSEL selects the sub screen (bsnes screen.cpp).
                bool opaque = operand >> 24 != 0;
                bool half = main && (MathEnable & 64) != 0 && ((MathSelect & 2) == 0 || opaque);
                int Channel(int shift, int fixedColor)
                {
                    int value = (int) (color >> shift & 255);
                    if (premultiplied && alpha != 255)
                        value = System.Math.Min(255, (value * 255 + alpha / 2) / alpha);
                    if (!main)
                        value = 0;
                    if (!math)
                        return value;
                    if (opaque) fixedColor = (int) (operand >> (shift + 3) & 31);
                    int five = value >> 3;
                    int result = subtract ? System.Math.Max(0, five - fixedColor) : five + fixedColor;
                    result = half ? result >> 1 : System.Math.Min(31, result);
                    return result << 3 | result >> 2;
                }
                pixels[at] = unchecked((int) ((uint) (alpha << 24) | (uint) Channel(16, Red) << 16 | (uint) Channel(8, Green) << 8 | (uint) Channel(0, Blue)));
                lastOperand = operand;
                lastColor = color;
                lastFlags = flags;
                lastResult = pixels[at];
            }
        }
    }
}
