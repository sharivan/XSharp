using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using XSharp.Graphics.Snes;

namespace XSharp.Engine.Levels;

/// <summary>A half-open rectangle in the map render target.</summary>
public readonly record struct PowerPlantBand(int Left, int Top, int Right, int Bottom);

/// <summary>Small $3A owns the fixed color. Regular $37 can only exempt pixels
/// from that subtraction. Both native windows select inclusive horizontal spans.</summary>
public sealed class PowerPlantWindows
{
    public const byte WindowSelect = 0xA0; // $87:F62A, both color windows
    public const byte WindowLogic = 0;     // $87:F633, OR
    public const byte MathEnable = 0xAF;   // $87:F64A, subtract BG1..4 and backdrop
    public byte MathSelect { get; private set; }

    private readonly List<PowerPlantBand> bands = new(48);
    private int fixedColor, opacity;
    public ReadOnlySpan<PowerPlantBand> Bands => MathSelect == 0 ? default : CollectionsMarshal.AsSpan(bands);

    public void Begin(int subtraction)
    {
        fixedColor = subtraction;
        opacity = MathSelect = 0;
        bands.Clear();
    }

    public int SubtractionFor(SnesColorLayer layer)
    {
        int source = layer switch
        {
            SnesColorLayer.ObjectLow or SnesColorLayer.ObjectHigh => 4,
            SnesColorLayer.Backdrop => 5,
            _ => (int)layer
        };
        if ((MathEnable & (1 << source)) == 0) return 0;
        return MathSelect == 0 ? fixedColor : (fixedColor * opacity + 127) / 255;
    }

    // $86:D0E6 transfers 112 + 112 visible rows and a final boundary byte.
    // Adjacent equal rows use one quad. Overlapping strips copy identical
    // unmodified map texels, so both native directions share the same OR rule.
    public void Add(ReadOnlySpan<byte> left, ReadOnlySpan<byte> right, bool lightingActive, byte shadowOpacity,
        int viewWidth, int viewHeight, int targetWidth, int targetHeight)
    {
        // $87:A6C6 enables the edge pair one update before $87:A749 sets
        // CGWSEL. A second pair can already use an active first pair's gate.
        if (lightingActive) MathSelect = 0x20;
        opacity = System.Math.Max(opacity, shadowOpacity);
        int Scale(int at, int extent, int view) => (int)(((long)at * extent + view - 1) / view);
        int height = System.Math.Min(224, viewHeight);
        for (int y = 0; y < height;)
        {
            int start = y, l = left[y], r = right[y];
            do y++; while (y < height && left[y] == l && right[y] == r);
            if (l > r || l >= viewWidth) continue;
            int x0 = Scale(l, targetWidth, viewWidth);
            int x1 = r == 255 ? targetWidth : Scale(System.Math.Min(r + 1, viewWidth), targetWidth, viewWidth);
            int y0 = Scale(start, targetHeight, viewHeight), y1 = Scale(y, targetHeight, viewHeight);
            if (x0 < x1 && y0 < y1) bands.Add(new(x0, y0, x1, y1));
        }
    }
}
