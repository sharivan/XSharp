using System;
using XSharp.Engine.Content;
using XSharp.Gameplay.X1;

namespace XSharp.Engine.Players;

/// <summary>Common-weapon charge effect: X2 $2A:C16B and X3 $01:84C1.
/// Sheet6F/70/71 share a 22-image, one-update loop. Presentation never advances
/// its clock from rendering; the effect's serialized simulation age owns it.</summary>
internal static class NativeChargeParticles
{
    internal const int Images = 22;
    internal static byte Image(long simulationAge)
    {
        return (byte) ((simulationAge % Images + 1) % Images);
    }

    /// <summary>X1 $81:A1D8..A1FD tests the post-player countdown:50 selects
    /// sheet70/palette2,01 with arms selects71/palette3. The image clock is retained.</summary>
    internal static int StageX1(int previous, X1BusterChargeControl.State charge, bool arms, bool originalTiming = true)
    {
        if (previous is < 0 or > 3)
            throw new ArgumentOutOfRangeException(nameof(previous));
        if (charge.Phase < 4)
            return 0;
        // $81:A1E1 tests armor bit02 before selecting sheet71. An ordinary
        // charge also reaches countdown01, but must retain yellow sheet70.
        // The relaxed profile moves the same readiness thresholds to64/27 hex.
        int desired = arms && charge.Countdown == (originalTiming ? 1 : 39) ? 3 :
            charge.Countdown == (originalTiming ? 0x50 : 100) ? 2 : 1;
        return System.Math.Max(previous, desired);
    }

    internal static int Stage(OriginalGame game, int previous, SnesBusterChargeControl.State charge)
    {
        if (game is not (OriginalGame.X2 or OriginalGame.X3))
            throw new ArgumentOutOfRangeException(nameof(game));
        if (previous is < 0 or > 3)
            throw new ArgumentOutOfRangeException(nameof(previous));
        if (charge.Phase < 4 || charge.Phase == 12)
            return 0; // A stored second shot blinks X, but has no particle actor.
        int desired = charge.Phase >= 8 ? 3 : charge.Phase >= 6 ? 2 : 1;
        // X3's unchanged common-weapon selection decrements the copied counter
        // before testing50/8C. Its sheet transition is one update later than X2.
        if (game == OriginalGame.X3 && (charge.Phase == 6 && charge.Counter == 80 || charge.Phase == 8 && charge.Counter == 140))
            desired--;
        // The sheet is retained when an unarmored charge counter wraps.
        return System.Math.Max(previous, desired);
    }
}
