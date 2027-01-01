using System;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;

namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NamedSnapshotOnly] private X3ArmorFollowers x3ArmorFollowers;
    [XSharp.Serialization.NamedSnapshotOnly] private bool previousArmorBlink;
    internal X3ArmorFollowers X3Followers => x3ArmorFollowers;

    private bool UsesX3ArmorFollowers => Engine.UseOriginalObjectSlots && UsesX3GroundPresentation;

    private void SeedX3ArmorFollowers()
    {
        x3ArmorFollowers = null;
        previousArmorBlink = false;
        if (!UsesX3ArmorFollowers || Engine.CurrentGame != OriginalGame.X3) return;
        x3ArmorFollowers = new();
        x3ArmorFollowers.Seed(Engine.PlayerArmorEquipment);
    }

    internal void RestoreX3ArmorFollowers(ReadOnlySpan<byte> memory, ArmorLoadout equipment)
    {
        previousArmorBlink = false;
        // READY has not run $04:B5BB yet. The teleport entry owns that grant.
        x3ArmorFollowers = UsesX3ArmorFollowers && !memory.IsEmpty
            ? X3ArmorFollowers.Import(memory, equipment) : null;
    }

    internal void X3ArmorReward(ArmorParts part)
    {
        if (x3ArmorFollowers != null && Engine.PlayerArmorEquipment.Get(part)?.Game == OriginalGame.X3)
            x3ArmorFollowers.Reward(part);
    }

    // $04:89BA applies the slide cell's flip to the saved wall before
    // $04:B900 requests fall. Both the earlier charge pass ($01:856E)
    // and the late armor pass ($01:838C) still read this outgoing pose.
    internal Direction X3AttachmentFacing
    {
        get
        {
            if (!UsesX3WallSlideTiming) return Direction;
            var pose = WallSliding ? WallSlidePresentation : Falling ? MovementRequestPresentation : null;
            return pose is { Index: > 0 } cell && WallAtlasDirection(cell) is { } wall
                ? wall.Oposite() : Direction;
        }
    }

    internal bool X3IdleRestart(byte? ticks) =>
        PreWalking && x1RequestImage == 0 && ticks == StandCells(StandScript.Idle)[0];

    internal void AdvanceX3ArmorFollowers(bool reloadArrival = false)
    {
        if (x3ArmorFollowers == null || !Alive || MarkedToRemove || Engine.Paused ||
            (Engine.Freezing && !Engine.X3PickupContact) || !UsesX3ArmorFollowers)
            return;

        // $04:92B9 releases all three fixed components at the death burst.
        if (Dying && Engine.DyingEffectActive)
        {
            x3ArmorFollowers.Clear();
            return;
        }

        var (image, ticks, alternate) = X3FollowerCell();
        // Consecutive one-tick entries in $3F:D03E and $3F:D06E can
        // request the same image without an increase in its countdown.
        // $04:91F5 and $9211 reselect the arrival assembly and row.
        if (reloadArrival) x3ArmorFollowers.Select(false);
        bool rebind = reloadArrival || image is 55 or 58 && (DashingOnly && dashFrameCounter == 3 ||
            UsesX3HorizontalAirClock && ArmorAirDashState.Timer == 13);
        // The X3 arm scripts enter consecutive one-tick records
        // with the same image on emission. $04:B9AD requests the
        // new record even when $04:8090 skips the transfer.
        rebind |= nativeArmFiring?.EnteredX3Cell == true;
        // $04:86E4 also visits consecutive one-tick recoil cells.
        rebind |= X3RecoilPresentation is { Index: 5 };
        // $04:8376 -> $A61F can rebind the same idle cell before
        // pre-walk starts. The underflow leaves its entire duration
        // intact, whereas the normal $A627 path consumes one tick.
        rebind |= X3IdleRestart(ticks);
        // $04:B8F6 selects $3F:CF24 or $CFEC on the first fall visit.
        // A short rise can end with the same image and an equal or
        // longer countdown. $04:8090 then leaves the request pending.
        // The first slide request keeps this outgoing fall cell.
        // $04:86AE has already installed the neutral fall row on
        // airborne recovery. A retained arm timer just advances it.
        rebind |= !x3RecoilFallRow && x1FallGunAge == 1 && image is 0x19 or 0x22 &&
            (Falling || WallSliding && wallSlideFrameCounter == 0);
        bool right = X3AttachmentFacing == Direction.RIGHT;
        // $04:81EC samples +6B before $04:81F4 decrements it. The
        // recoil exit writes a fresh 60 after this gate has run.
        // OnPostRender ends Blinking one visit before the protected
        // interval expires. Include that final visit, without hiding
        // equipment for unrelated protection granted without a blink.
        int protection = RemainingInvincibilityFrames;
        bool blinking = Blinking || previousArmorBlink && protection == 1;
        previousArmorBlink = Blinking;
        bool visible = Visible && (!blinking || startedRecoilProtection || (protection & 1) == 0);
        bool drillRewrite = ticks == 6 && image is 40 or 41 && Shooting &&
            Engine.ActiveTornadoFangPose(this, sustainOnly: true).HasValue;
        x3ArmorFollowers.Advance(Origin, visible, right, image, ticks, alternate, rebind, drillRewrite);
    }

    private (byte? Image, byte? Ticks, bool Alternate) X3FollowerCell()
    {
        // Match the prepared player pose. Looking up a follower never runs
        // the selected animation, a renderer or a second player dispatcher.
        if (X2CapturePresentation is { } held) return (held.Image, held.Ticks, false);
        if (saberMotionPrepared) return (saberImage, null, true);
        if (TryGetNativeArmorPose(out var armor, out var ticks) && armor.Game == OriginalGame.X3)
            return (armor.Image, nativeArmFiring?.Active == true ? NativeArmFiringState.Remaining : ticks, armor.Upward);
        if (HorizontalDashPresentation is { } dash) return (dash.Image, dash.Ticks, false);
        if (X3RecoilPresentation is { } recoil) return (recoil.Image, recoil.Ticks, false);
        if (X3LandingPresentation is { } landing) return (landing.Image, landing.Ticks, false);
        if (MovementRequestPresentation is { } request) return (request.Image, X3MovementRequestTicks, false);
        if (WallSlidePresentation is { } wall) return (wall.Image, X3WallSlideTicks, false);
        if ((TiredStandPresentation ?? X3StandingShotPresentation) is { } shot) return (shot.Image, shot.Ticks, false);
        if (AirPresentation is { } air) return (air.Image, air.Ticks, false);
        if (WalkingPresentationTicks is byte walk)
            return ((byte)((Shooting ? 13 : 3) + x1WalkGunFrame), walk, false);
        if (X3PreWalkTicks is byte pre) return (0x51, pre, false);
        if (Standing && CurrentAnimation != null && IdleRequestCell(false) is { } idle)
            return (idle.Image, idle.Ticks, false);
        return default;
    }
}
