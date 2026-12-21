using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

public sealed partial class ChimeraRideArmor
{
    private int drillCharge;
    private bool drillDashRequested;

    // $03:A74D..A78D. The first held tick loads 60. Only subsequent
    // dispatches count down. The state stays armed until the key is up.
    internal static int ChargeStep(int charge, bool held) => !held ? 0 : System.Math.Min(61, charge + 1);

    private void UpdateDrill()
    {
        switch (Phase)
        {
            case ChimeraState.DrillRelease:
                // $03:9EDD. Selector 0D loses flag 40 for exactly one tick.
                // $03:A78E stores speed 0600, but only substate 08 integrates X.
                if (ticks == 8 && Engine.Entities.TryCreate<X3KangarooDrill>(out var drill))
                    drill.Target.Launch(this);
                ShowPose(RidePose.DrillRelease, ticks);
                if (ticks == 48) Enter(ChimeraState.DrillRecovery);
                return;

            case ChimeraState.DrillRecovery:
                ShowPose(RidePose.DrillRecovery, ticks);
                if (ticks >= 17)
                {
                    Velocity = Vector.NULL_VECTOR;
                    Enter(ChimeraState.Idle);
                }
                return;
        }

        bool dashing = Phase == ChimeraState.DrillDash;
        if (!dashing && (Engine.FrameCounter & 15) == 0) PlayCue(0x35);
        if (held.HasUp() && pressed.HasJump())
        {
            Enter(ChimeraState.Dismounting);
            return;
        }
        if (!dashing)
        {
            if (held.HasLeft()) Direction = Direction.LEFT;
            else if (held.HasRight()) Direction = Direction.RIGHT;
        }
        if (!Landed)
        {
            Velocity = Vector.NULL_VECTOR;
            Enter(ChimeraState.Falling);
            return;
        }

        ShowPose(dashing ? RidePose.DrillDash : RidePose.Drill, ticks);
        int sign = Direction.GetHorizontalSignal();
        var speed = FixedSingle.FromSubpixels(sign * DashSpeed);
        if (drillDashRequested)
        {
            dashRemaining = 64;
            Velocity = (speed, 0);
            Enter(ChimeraState.DrillDash);
            PlayCue(0x30);
            return;
        }
        if (dashing)
        {
            // $03:9F10 integrates once before testing direction and button release.
            Velocity = (speed, 0);
            move = horizontalOnly = true;
            if (!ContinueDash(sign) || --dashRemaining == 0)
            {
                Enter(ChimeraState.Drilling);
                ticks = 1; // selector 0B was already initialized on the dash exit
            }
        }
        else Velocity = Vector.NULL_VECTOR;

        if (drillCharge != 0) return;
        Velocity = (sign * 6, 0);
        Enter(ChimeraState.DrillRelease);
        PlayCue(0x30);
    }
}
