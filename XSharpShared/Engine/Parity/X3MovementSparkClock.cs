using System;

namespace XSharp.Engine.Parity;

internal readonly record struct X3SparkStep(bool Alive, bool Submit, bool SamplePlayer, int CpuMasterCycles);

/// <summary>X3 USA $01:F5BC, four player movement sparks. Submission is
/// priced before the tick by their respective shared service clocks.</summary>
internal readonly record struct X3MovementSparkClock(ushort Page, byte Routine, byte Kind, byte Flags)
{
    public X3SparkStep Advance(byte action)
    {
        if (Page is < 0x1818 or >= 0x1D18 || (Page - 0x1818) % 32 != 0 || Kind > 3 || Routine > 1)
            throw new NotSupportedException("Expected a short player movement spark.");

        // Only upward dash falls through from setup to the owner's
        // action check. The other scripts tail-jump into setup.
        if (Routine == 0 && Kind != 3) return new(true, false, true, 1904);

        // The recoil spark refreshes its anchor even on retirement.
        bool follow = Kind == 0;
        bool sample = Routine == 0 || follow;
        int work = Routine == 0 ? 1852 : follow ? 194 : 0;
        int expected = Kind switch { 0 => 0x0E, 1 => 0x14, 2 => 0x54, _ => 0x68 };
        if (action != expected) return new(false, false, sample, work + 424);
        if (Routine != 0 && (Flags & 0x80) != 0) return new(false, false, sample, work + 464);
        return new(true, true, sample, work + 330);
    }

    // $04:8AA8..8AB1: incremental cost over the no-marker branch.
    // The occupancy sample at $B497 follows the earlier dust request.
    public static int GroundRequest(int firstFree, int? dustSearch)
    {
        if (firstFree is < 0 or > 40 || (firstFree < 40 && firstFree <= dustSearch))
            throw new ArgumentException("The spark must take a free slot after dust.", nameof(firstFree));
        return firstFree == 40 ? 7364 : 730 + 174 * firstFree;
    }
}
