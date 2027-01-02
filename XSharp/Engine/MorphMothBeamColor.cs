using System;
using XSharp.Engine.Parity;

namespace XSharp.Engine;

/// <summary>X2 fixed-color beam. The source is in world pixels and the
/// heading is the latched Cx4 command 1F result in screen coordinates.</summary>
public readonly record struct X2Beam(int X, int Y, int Heading, int RgbMask);

public interface IX2BeamSource
{
    X2Beam? ActiveBeam { get; }
}

public abstract partial class BaseEngine
{
    internal bool ConfigureX2WorldColor()
    {
        sunlight = null;
        if (Boss is IX2FlashSource { ActiveFlash: { } flash })
            return ConfigureX2Flash(flash);
        if (ConfigureOstrichLaunch() || ConfigureCrystalLight()) return true;
        if (Boss is not IX2BeamSource { ActiveBeam: { } beam })
            return ConfigureX2StormColor() || ConfigureCentipedeAlarm();

        // $29:8E9C passes two equal slopes and a 15-pixel bias to $22.
        // Both endpoints are inclusive. $29:8F19 swaps the two HDMA
        // tables together, never the individual colors within a row.
        Span<byte> edges = stackalloc byte[2 * Cx4Window.PageSize];
        var center = Camera.Center;
        int angle = (128 - beam.Heading) & 511;
        Cx4Window.Generate(edges, center.X.Floor() - 128, center.Y.Floor() - 112,
            beam.X, beam.Y, angle, angle, 0xF00);
        for (int y = 0; y < 224; y++)
        {
            snesWindowOne[y * 2] = edges[y];
            snesWindowOne[y * 2 + 1] = edges[Cx4Window.PageSize + y];
        }

        // $29:8F74 selects additive color math inside window one.
        byte Channel(int bit) => (byte)((beam.RgbMask & bit) == 0 ? 0 : 31);
        snesColor.Configure(0x17, 0x17, 0, 0, 0x20, 0, 0, 0x10, 0x17,
            Channel(4), Channel(2), Channel(1), snesWindowOne, snesWindowTwo);
        return true;
    }
}
