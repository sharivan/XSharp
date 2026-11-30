using System;

namespace XSharp.Graphics.Snes;

public enum SnesColorLayer
{
    Bg1, Bg2, Bg3, Bg4, ObjectLow, ObjectHigh, Backdrop
}

/// <summary>Two native windows and fixed-color math, independently of devices.
/// Inputs are rendered main-screen pixels with a transparent sub screen, as
/// used by X2 Giga Crush. General opaque-subscreen blending is a separate path.</summary>
public sealed class SnesWindowColorFrame
{
    private readonly byte[] one = new byte[448], two = new byte[448];
    private int[] previousSourceRow = [];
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
        int previousNativeRow = -1;
        for (int y = 0; y < height; y++)
        {
            int row = System.Math.Clamp((int) ((long) y * viewHeight / height) - offsetY, 0, 223) * 2;
            if (previousSourceRow.Length == width)
            {
                var sourceRow = pixels.Slice(y * width, width);
                if (row == previousNativeRow && sourceRow.SequenceEqual(previousSourceRow))
                {
                    pixels.Slice((y - 1) * width, width).CopyTo(sourceRow);
                    continue;
                }
                sourceRow.CopyTo(previousSourceRow);
                previousNativeRow = row;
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
            uint lastColor = 0;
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
                if (color == lastColor && flags == lastFlags)
                {
                    pixels[at] = lastResult;
                    continue;
                }
                // A transparent sub screen uses fixed color and suppresses half
                // math when CGWSEL selects the sub screen (bsnes screen.cpp).
                bool half = main && (MathEnable & 64) != 0 && (MathSelect & 2) == 0;
                int Channel(int shift, int fixedColor)
                {
                    int value = (int) (color >> shift & 255);
                    if (premultiplied && alpha != 255)
                        value = System.Math.Min(255, (value * 255 + alpha / 2) / alpha);
                    if (!main)
                        value = 0;
                    if (!math)
                        return value;
                    int five = value >> 3;
                    int result = subtract ? System.Math.Max(0, five - fixedColor) : five + fixedColor;
                    result = half ? result >> 1 : System.Math.Min(31, result);
                    return result << 3 | result >> 2;
                }
                pixels[at] = unchecked((int) ((uint) (alpha << 24) | (uint) Channel(16, Red) << 16 | (uint) Channel(8, Green) << 8 | (uint) Channel(0, Blue)));
                lastColor = color;
                lastFlags = flags;
                lastResult = pixels[at];
            }
        }
    }
}
