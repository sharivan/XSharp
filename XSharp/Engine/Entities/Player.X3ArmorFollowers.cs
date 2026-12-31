using System;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;

namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NamedSnapshotOnly] private X3ArmorFollowers x3ArmorFollowers;
    internal X3ArmorFollowers X3Followers => x3ArmorFollowers;

    private bool UsesX3ArmorFollowers => Engine.UseOriginalObjectSlots && UsesX3GroundPresentation;

    private void SeedX3ArmorFollowers()
    {
        x3ArmorFollowers = null;
        if (!UsesX3ArmorFollowers || Engine.CurrentGame != OriginalGame.X3) return;
        x3ArmorFollowers = new();
        x3ArmorFollowers.Seed(Engine.PlayerArmorEquipment);
    }

    internal void RestoreX3ArmorFollowers(ReadOnlySpan<byte> memory, ArmorLoadout equipment)
    {
        // READY has not run $04:B5BB yet. The teleport entry owns that grant.
        x3ArmorFollowers = UsesX3ArmorFollowers && !memory.IsEmpty
            ? X3ArmorFollowers.Import(memory, equipment) : null;
    }

    internal void X3ArmorReward(ArmorParts part)
    {
        if (x3ArmorFollowers != null && Engine.PlayerArmorEquipment.Get(part)?.Game == OriginalGame.X3)
            x3ArmorFollowers.Reward(part);
    }

    internal void AdvanceX3ArmorFollowers(bool reloadArrival = false)
    {
        if (x3ArmorFollowers == null || !Alive || MarkedToRemove || Engine.Paused ||
            (Engine.Freezing && !Engine.X3HealthPickupContact) || !UsesX3ArmorFollowers)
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
        x3ArmorFollowers.Advance(Origin, Visible, Direction == Direction.RIGHT, image, ticks, alternate, rebind);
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
