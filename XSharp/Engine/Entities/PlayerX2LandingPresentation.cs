namespace XSharp.Engine.Entities;

public partial class Player
{
    private bool UsesX2LandingPresentation =>
        Physics is MegaManX2PhysicsProfile { UseOriginalLandingTiming: true, LandingDuration: 4 } &&
        Engine.PlayerProfile.UsesLegacyVisualProjection;

    private bool X2LandingIdleRequest =>
        Standing && x1RequestImage is 0x1D or 0x26 && UsesX2LandingPresentation;

    private bool UsesX3LandingPresentation =>
        UsesX3GroundPresentation && Physics.UseOriginalLandingTiming && Physics.LandingDuration == 4;

    private void HoldLandingPose()
    {
        if (!Standing) return;
        // X2 $08:99B0 and X3 $04:85F6 clear the action and substate,
        // returning before the final tick. X3's next dispatch installs
        // the idle row without advancing it ($04:82F4).
        if (UsesX2LandingPresentation)
            CurrentAnimation?.Stop();
        else if (UsesX3LandingPresentation)
            x3WalkIdlePending = true;
        else
            return;
        x1RequestImage = Shooting ? (byte)0x26 : (byte)0x1D;
    }

    internal X1AirPose? X2LandingPresentation => UsesX2LandingPresentation ? LandingCell : null;
    internal X1AirPose? X3LandingPresentation => UsesX3LandingPresentation ? LandingCell : null;

    private X1AirPose? LandingCell
    {
        get
        {
            if (IsCaptured || EncounterHeld || ScriptedWalking)
                return null;
            bool request = Standing && x1RequestImage is 0x1D or 0x26;
            int remaining = request ? 0 : Landing ? landingFramesRemaining : -1;
            if (remaining is < 0 or > 3)
                return null;
            // X2 $2F:A535/$A538 and X3 $3F:CFA8/$CFAB (firing).
            // Both keep three ticks on the last cell while requesting idle.
            bool last = remaining < 2;
            return new X1AirPose((byte)((Shooting ? 37 : 28) + (last ? 1 : 0)),
                (byte)(last ? 3 : remaining - 1), Shooting ? "ShootLanding" : "Landing", last ? 2 : 0);
        }
    }
}
