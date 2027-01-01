using System;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // These are fixed components of this player, not entities in the general
    // $0B48 allocator. Keep old positional player snapshots compatible.
    [XSharp.Serialization.NamedSnapshotOnly] private X2ArmorFollowers x2ArmorFollowers;

    internal X2ArmorFollowers X2Followers => x2ArmorFollowers;

    // $00:CEAB runs the player weapon slots after player motion and
    // before the boss and projectile pools. Reusing a slot or removing
    // its last shot must not erase an earlier upload in the same pass.
    [XSharp.Serialization.NotSerializable] private long? x2BusterTransferFrame;
    internal void RecordX2BusterTransfer() => x2BusterTransferFrame = Engine.FrameCounter;
    public bool X2BusterTransferBusy => x2BusterTransferFrame == Engine.FrameCounter;

    // The base body issues pose uploads even when no armor followers are
    // equipped. Reading the current cell must not advance a presentation clock.
    public byte? X2TransferImage => Physics is MegaManX2PhysicsProfile &&
        Engine.PlayerProfile.UsesLegacyVisualProjection
            ? X2ScenePresentation?.Image ?? X2FollowerCell().Image : null;

    private bool UsesX2ArmorFollowers => Engine.UseOriginalObjectSlots &&
        Physics is MegaManX2PhysicsProfile && Engine.PlayerProfile.UsesLegacyVisualProjection;

    private void SeedX2ArmorFollowers()
    {
        x2ArmorFollowers = null;
        if (!UsesX2ArmorFollowers || Engine.CurrentGame != OriginalGame.X2) return;
        x2ArmorFollowers = new();
        x2ArmorFollowers.Seed(Engine.PlayerArmorEquipment);
    }

    internal void RestoreX2ArmorFollowers(ReadOnlySpan<byte> memory, ArmorLoadout equipment)
    {
        // An uninitialized start waits for the actual teleport controller.
        x2ArmorFollowers = UsesX2ArmorFollowers && !memory.IsEmpty
            ? X2ArmorFollowers.Import(memory, equipment) : null;
    }

    internal void X2ArmorReward(ArmorParts part)
    {
        if (x2ArmorFollowers != null && Engine.PlayerArmorEquipment.Get(part)?.Game == OriginalGame.X2)
            x2ArmorFollowers.Reward(part, Engine.CurrentStage);
    }

    // Run after the player and capsule dispatchers. Multiple inspections by
    // trace writers or renderers must not advance or rebind a follower.
    internal void AdvanceX2ArmorFollowers(bool reloadArrival = false)
    {
        if (x2ArmorFollowers == null || !Alive || MarkedToRemove || Engine.Paused ||
            Engine.Freezing || !UsesX2ArmorFollowers)
            return;

        if (Dying && Engine.DyingEffectActive)
        {
            x2ArmorFollowers.Clear();
            return;
        }

        var scene = X2ScenePresentation;
        var (image, ticks) = scene is { } pose ? ((byte?)pose.Image, (byte?)pose.Ticks) : X2FollowerCell();
        // Changing scripts can retain the same tile and countdown.
        // $2F:A51D -> A52A does this on the rise-to-slide path.
        // $08:B76F can also select the current shooting cell again,
        // preserving the countdown even on an ordinary Buster shot.
        // The second arrival visit selects the beam again. The dash stop
        // selects a fresh row even if the outgoing startup image survives.
        bool rebind = reloadArrival || scene?.Rebind == true ||
            image is 55 or 58 && (DashingOnly && dashFrameCounter == 3 ||
                UsesX2HorizontalAirClock && ArmorAirDashState.Timer == 13) ||
            horizontalDashRequestPose == 46 && x2PostDashAge == 0 ||
            Shooting && shotFrameCounter <= 1 && UsesX2ChainFiringTimer ||
            Falling && x1FallGunAge == 1;
        x2ArmorFollowers.Advance(Origin, Visible, Direction == Direction.RIGHT, image, ticks, rebind,
            X2BodyScript?.Address ?? NativeArmFiringState.Script);
    }

    private (byte? Image, byte? Ticks) X2FollowerCell()
    {
        // Match the player's existing presentation precedence without
        // advancing its clocks or looking up graphics on a render device.
        if ((X2CapturePresentation ?? NativeRecoilPresentation) is { } reaction)
            return (reaction.Image, reaction.Ticks);
        if (TryGetNativeArmorPose(out var armor, out var retained) && armor.Game == OriginalGame.X2)
            return (armor.Image, retained ?? nativeArmFiring?.Snapshot.Remaining);
        if (HorizontalDashPresentation is { } dash) return (dash.Image, dash.Ticks);
        if ((X2LandingPresentation ?? X2LadderRequestPresentation ?? X2GroundRequestPresentation) is { } held)
            return (held.Image, held.Ticks);
        if (MovementRequestPresentation is { } request) return (request.Image, X2MovementRequestTicks);
        if (WallSlidePresentation is { } wall) return (wall.Image, X2WallSlideTicks);
        if (X2StandingBusterPresentation is { } shot) return (shot.Image, shot.Ticks);
        if (AirPresentation is { } air) return (air.Image, air.Ticks);
        if (WalkingPresentationTicks is byte walk)
            return ((byte)((Shooting ? 13 : 3) + x1WalkGunFrame), walk);
        if (X2PreWalkTicks is byte pre) return (0x51, pre);
        if (Standing && CurrentAnimation != null && IdleRequestCell(false) is { } idle)
            return (idle.Image, idle.Ticks);
        return default;
    }
}
