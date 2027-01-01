using System;

namespace XSharp.Engine.Parity;

internal readonly record struct X3ArcParent(
    byte Routine, byte Phase, byte Visible, int X, int Y, short Vx, short Vy, bool Carry);

internal readonly record struct X3ArcStep(byte Active, byte Routine, byte Timer,
    int CpuMasterCycles, int? X = null, int? Y = null);

/// <summary>
/// X3 USA $04:EC0A. The paired flight arcs retain the previous submission
/// for contact. Their tick, window checks and collision pair are charged
/// separately. A rotating arc can start or lose its owner without
/// reaching the drawing path.
/// </summary>
internal readonly record struct X3EarthArcClock(ushort Page, byte Routine, byte Timer, bool Submitted)
{
    private void CheckPage()
    {
        if (Page is < 0x1318 or >= 0x1518 || (Page - 0x1318) % 64 != 0)
            throw new ArgumentOutOfRangeException(nameof(Page));
    }

    // $04:CC0E returns as soon as a projectile gives a clearing
    // response. The caller bills the pair for each occupied slot.
    public int ShieldClear(int previousPairs)
    {
        CheckPage();
        int prior = (Page - 0x1318) / 64;
        if (previousPairs < 0 || previousPairs > prior) throw new ArgumentOutOfRangeException(nameof(previousPairs));
        return 676 + 202 * prior + 110 * previousPairs;
    }

    // $04:ECDA seeds the opposite facing and binds segment two.
    // Variant $81 sets the vertical flip in a second branch.
    public X3ArcStep StartRotation(bool flipped)
    {
        CheckPage();
        if (Routine != 0 || Submitted) throw new NotSupportedException();
        return new(1, 2, 5, flipped ? 4216 : 4146);
    }

    // $04:ED17 reloads six visits per segment. The fourth
    // segment wraps to zero without the additional branch.
    public X3ArcStep Rotate(bool turned, byte segment, short vx, short vy)
    {
        CheckPage();
        if (Routine != 2 || Timer is < 1 or > 6 || segment > 3) throw new NotSupportedException();
        int work = 2268 + (Submitted ? 246 : 0) + (turned ? 100 : 0) + Projection(vx, vy);
        if (Timer == 1) work += segment == 3 ? 1790 : 1820;
        return new(1, 2, Timer == 1 ? (byte)6 : (byte)(Timer - 1), work);
    }

    // $04:EC85 takes the routine-four exit before testing the
    // visibility byte, even when the body still owns its slot.
    public X3ArcStep RetiringOwner(bool turned, short vx, short vy)
    {
        var step = LostOwner(turned, vx, vy);
        return step with { CpuMasterCycles = step.CpuMasterCycles - 54 };
    }

    // $04:ECC3 updates the cached direction before the projection.
    // $04:EC85 sees the cleared owner only after both signed adds.
    public X3ArcStep LostOwner(bool turned, short vx, short vy)
    {
        CheckPage();
        if (Routine != 2 || Timer is < 2 or > 6) throw new NotSupportedException();
        int work = 1826 + (turned ? 100 : 0) + Projection(vx, vy);
        return new(1, 4, (byte)(Timer - 1), work);
    }

    private static int Projection(short vx, short vy) => (vx < 0 ? 8 : 0) + (vy < 0 ? 40 : 0);

    public X3ArcStep Advance(X3ArcParent? parent, bool? inRange, bool? hit, bool? visible)
    {
        CheckPage();
        bool noChecks = inRange == null && hit == null && visible == null;
        if (noChecks && Routine == 0)
            return new(1, 2, 7, 2176);
        if (noChecks && Routine == 4)
            return new(0, 0, Timer, 502);
        if (Routine != 2 || Timer is < 1 or > 7 || parent is not { } body)
            throw new NotSupportedException("Unmodeled arc dispatch.");

        // $ED03 and the final DEC can both request removal. $ED4F still
        // projects this tick. The initial carry affects only horizontal ADC.
        byte left = (byte)(Timer - 1);
        bool retire = left == 0 || body.Phase >= 4;
        int x = (body.X + body.Vx + (body.Carry ? 1 : 0)) & 0xFFFFFF;
        int y = (body.Y - body.Vy) & 0xFFFFFF;
        int extra = (body.Phase >= 4 ? 40 : 0) + (left == 0 ? 40 : 0)
            + Projection(body.Vx, body.Vy);

        if (body.Routine == 4 || body.Visible == 0)
        {
            if (!noChecks) throw new NotSupportedException("An absent owner skips the drawing path.");
            return new(1, 4, left, (body.Routine == 4 ? 1736 : 1790) + extra, x, y);
        }
        if (inRange == false && hit == null && visible == null)
            return new(1, 4, left, 1930 + extra, x, y);
        if (inRange != true || !visible.HasValue || hit == true || hit.HasValue != Submitted)
            throw new NotSupportedException("Unmodeled arc contact.");
        return new(1, (byte)(retire ? 4 : 2), left, (Submitted ? 2478 : 2232) + extra, x, y);
    }
}
