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
                // $03:9EDD tests inhibition before the current marker and +$4F.
                // The script advances on every path, including the last recoil tick.
                if (recoil == 0)
                {
                    // Selector $0D has a single marker without bit 6 ($20).
                    if (ticks == 8) X3KangarooDrill.TryLaunch(this);
                    if (--dashRemaining == 0)
                    {
                        Enter(ChimeraState.DrillRecovery);
                        ShowPose(RidePose.DrillRecovery, 1);
                        return;
                    }
                }
                ShowPose(RidePose.DrillRelease, ticks + 1);
                return;

            case ChimeraState.DrillRecovery:
                // $03:9F02 samples the terminal marker before advancing.
                if (ticks < 17)
                    ShowPose(RidePose.DrillRecovery, ticks + 1);
                else
                {
                    Velocity = Vector.NULL_VECTOR;
                    Enter(ChimeraState.Idle);
                }
                return;
        }

        bool dashing = Phase == ChimeraState.DrillDash;
        // $03:9E59..9E6F runs only on the first dispatch, then falls through.
        // A dash exit re-enters step two and never repeats this allocation.
        if (!dashing && ticks == 1)
        {
            ReservePunch();
            ShowPose(RidePose.Drill);
        }
        if (!dashing && (Engine.FrameCounter & 15) == 0) PlayCue(0x35);
        if (held.HasUp() && pressed.HasJump())
        {
            Enter(ChimeraState.Dismounting);
            return;
        }
        // $03:9E86 freezes a flooded stationary script. Recoil takes
        // priority over water and still advances the pose. $03:9F1D skips
        // dash motion under either gate but still reaches the charge test.
        bool inhibited = recoil != 0 || Flooded;
        if (!dashing && inhibited)
        {
            if (recoil != 0) ShowPose(RidePose.Drill, ticks);
            return;
        }
        if (!dashing)
        {
            if (held.HasLeft()) Direction = Direction.LEFT;
            else if (held.HasRight()) Direction = Direction.RIGHT;
        }
        if (!inhibited && !Landed)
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
            ShowPose(RidePose.DrillDash);
            PlayCue(0x30);
            return;
        }
        if (dashing && !inhibited)
        {
            // $03:9F10 integrates once before testing direction and button release.
            Velocity = (speed, 0);
            move = horizontalOnly = true;
            if (!ContinueDash(sign) || --dashRemaining == 0)
            {
                Enter(ChimeraState.Drilling);
                ticks = 1; // selector 0B was already initialized on the dash exit
                ShowPose(RidePose.Drill, ticks);
            }
        }
        else if (!dashing) Velocity = Vector.NULL_VECTOR;

        if (drillCharge != 0) return;
        // $03:A78E reuses the dash timer for the release. $03:9ED8 and
        // $03:9F69 both advance selector $0D once on the setup visit.
        Velocity = (sign * 6, 0);
        dashRemaining = 48;
        Enter(ChimeraState.DrillRelease);
        ShowPose(RidePose.DrillRelease, 1);
        PlayCue(0x30);
    }
}
