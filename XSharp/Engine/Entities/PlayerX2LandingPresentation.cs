namespace XSharp.Engine.Entities;

public partial class Player
{
    private bool UsesX2LandingPresentation =>
        Physics is MegaManX2PhysicsProfile { UseOriginalLandingTiming: true, LandingDuration: 4 } &&
        Engine.PlayerProfile.UsesLegacyVisualProjection;

    private bool X2LandingIdleRequest =>
        Standing && x1RequestImage is 0x1D or 0x26 && UsesX2LandingPresentation;

    private void HoldX2LandingPose()
    {
        if (!Standing || !UsesX2LandingPresentation) return;
        // X2 $08:99AA -> $99B0 -> $B9B4 clears the action and substate,
        // returning before $B930. The idle script starts on the next dispatch.
        x1RequestImage = Shooting ? (byte)0x26 : (byte)0x1D;
        CurrentAnimation?.Stop();
    }

    internal X1AirPose? X2LandingPresentation
    {
        get
        {
            if (!UsesX2LandingPresentation || IsCaptured || EncounterHeld || ScriptedWalking)
                return null;
            int remaining = X2LandingIdleRequest ? 0 : Landing ? landingFramesRemaining : -1;
            if (remaining is < 0 or > 3)
                return null;
            // $2F:A535/$A538 and their firing equivalents. The last
            // cell keeps all three ticks while idle is requested.
            bool last = remaining < 2;
            return new X1AirPose((byte)((Shooting ? 37 : 28) + (last ? 1 : 0)),
                (byte)(last ? 3 : remaining - 1), Shooting ? "ShootLanding" : "Landing", last ? 2 : 0);
        }
    }
}
