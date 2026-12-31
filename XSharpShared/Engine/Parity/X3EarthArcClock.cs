using System;

namespace XSharp.Engine.Parity;

internal readonly record struct X3ArcParent(
    byte Routine, byte Phase, byte Visible, int X, int Y, short Vx, short Vy, bool Carry);

internal readonly record struct X3ArcStep(byte Active, byte Routine, byte Timer,
    int CpuMasterCycles, int? X = null, int? Y = null);

/// <summary>
/// X3 USA $04:EC0A. The paired flight arcs retain the previous submission
/// for contact. Their tick, window checks and collision pair are charged
/// separately. Rotating arcs and positive contacts need their own paths.
/// </summary>
internal readonly record struct X3EarthArcClock(ushort Page, byte Routine, byte Timer, bool Submitted)
{
    public X3ArcStep Advance(X3ArcParent? parent, bool? inRange, bool? hit, bool? visible)
    {
        if (Page is < 0x1318 or >= 0x1518 || (Page - 0x1318) % 64 != 0)
            throw new ArgumentOutOfRangeException(nameof(Page));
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
            + (body.Vx < 0 ? 8 : 0) + (body.Vy < 0 ? 40 : 0);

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
