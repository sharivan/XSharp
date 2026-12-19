using System;

namespace XSharp.Engine.Timing;

/// <summary>Estimated extra work of an X1 highway Crusher encounter. This
/// models main-task dispatch pressure, independently of task $60 decoding.
/// See docs/parity/x1-intro/highway-graphics.md for scope and calibration.</summary>
public struct X1HighwayMainWork
{
    private int clocks, actors, shots, bodies;

    // The controllers, collision sweeps and OBJ list are run even without
    // a host renderer. Rates are incremental over an ordinary stage dispatch.
    public readonly int Clocks(int columns, int priorTiles) =>
        clocks + 20300 * columns + 256 * priorTiles + 1270 * shots * actors;

    public readonly bool Overruns(int columns, int priorTiles) =>
        bodies != 0 && Clocks(columns, priorTiles) > X1HighwayWork.DispatchBudget;

    // $80:D6A7..D76A still visits rejected parts. Approximate the fraction
    // of a multi-part assembly that makes it past the horizontal tests,
    // in 32nds. This estimate never changes the sprite or its hit box.
    public void Submit(int parts, int x)
    {
        int fraction = parts <= 4 ? (x is >= -16 and < 255 ? 32 : 0)
            : System.Math.Clamp(System.Math.Min((x + 32) * 32 / 24, 275 - x), 0, 32);
        clocks += 1800 + parts * 970 + parts * fraction * (1640 - 970) / 32;
    }

    public void Carrier(bool patrol)
    {
        bodies++;
        actors++;
        clocks += 10100;
        if (patrol)
            clocks += 18300; // $82:97A0 patrol, including terrain collision
    }

    public void Head(bool drilling)
    {
        actors++;
        clocks += 7100;
        if (drilling)
            clocks += 8100;
    }

    public void GunVolt(int image, int x)
    {
        actors++;
        clocks += 12700;
        ReadOnlySpan<byte> counts = [37, 37, 38, 38, 37, 37, 36, 36, 36, 34, 32, 34, 34];
        Submit((uint)image < counts.Length ? counts[image] : 37, x);
    }

    public void Shot(int parts, int x)
    {
        shots++;
        clocks += 4700;
        Submit(parts, x);
    }

    public void Link() => clocks += 1725;

    public void Debris(bool visible, int? allocatedSlot)
    {
        clocks += 1525;
        if (visible)
            clocks += 450;
        // $82:82D3 searches from slot zero for each individual reservation.
        if (allocatedSlot is int slot)
            clocks += 1600 + 140 * slot;
    }

    // $82:89B9..8B62. The center probes overlap the drill work above.
    // Rebuilding a broken neighbor takes three *additional* map lookups.
    public void BreakTerrain(int columns, int neighbors) => clocks += 7200 * columns + 9950 * neighbors;
}
