using System;

namespace XSharp.Engine.Timing;

/// <summary>Extra work of the X1 Penguin Jamminger pass in master clocks.
/// See docs/parity/penguin-stage-post-capsule/main-task.md for the Rev 1 paths.</summary>
public struct X1JammingerMainWork
{
    internal const int HiddenFlammingleClocks = 8000;
    private X1HighwayMainWork sprites;
    private int controllers, receivers, shots;

    public bool HasJamminger { readonly get; private set; }

    // $83:DD67 dispatches movement, animation, contact, the projectile
    // scan and the camera checks. $83:DDDF recomputes the aim each time.
    public void Jamminger(int phase, int image, int x, bool visible)
    {
        HasJamminger = true;
        controllers += 6800 + (phase switch { 2 => 3650, 6 => 100, _ => 1200 });
        if (!visible)
            return;
        receivers++;
        ReadOnlySpan<byte> counts = [16, 15, 14, 14, 15, 16, 15, 14, 14, 15]; // $59
        sprites.Submit((uint)image < counts.Length ? counts[image] : 16, x);
    }

    // The head and the fixed base both scan weapons at $81:C09A/C0B9.
    public void Flammingle(int image, int x, bool visible)
    {
        controllers += visible ? 10400 : HiddenFlammingleClocks;
        if (!visible)
            return;
        receivers += 2;
        ReadOnlySpan<byte> counts = [1, 1, 1, 14, 15, 15, 14, 15, 15, 14, 14, 14, 13, 13, 13, 13, 13, 13, 13, 13, 13, 14, 13];
        sprites.Submit((uint)image < counts.Length ? counts[image] : 14, x);
    }

    public void Shot(int parts, int x, bool visible)
    {
        shots++;
        if (visible)
            sprites.Shot(parts, x);
        else
            controllers += 4700;
    }

    public void DashDust(int image, int x, bool visible)
    {
        controllers += 2400; // $82:F935 integrates rising smoke before submission.
        if (visible)
            sprites.Submit(image == 31 ? 2 : 1, x);
    }

    public void SmallExplosion(long age, int x, bool visible)
    {
        controllers += 1400; // $81:EEB2
        if (visible)
            sprites.Submit(age switch { >= 6 and <= 8 => 5, 18 or 19 => 6, >= 20 => 2, _ => 4 }, x);
    }

    internal readonly int ExtraClocks(int priorTiles, int otherReceivers) =>
        controllers + sprites.Clocks(0, priorTiles) + 2000 * shots * (receivers + otherReceivers);

    public readonly bool Overruns(int columns, int playerParts, int priorTiles)
    {
        if (!HasJamminger)
            return false;
        // The decoder's quiet budget already includes X's normal dispatch.
        // $84:9B43 visits each active weapon for each enabled descriptor.
        var quiet = new X1HighwayWork(columns, playerParts, false, false, 0, 0, 0, 0);
        return ExtraClocks(priorTiles, 0) > quiet.Available;
    }
}
