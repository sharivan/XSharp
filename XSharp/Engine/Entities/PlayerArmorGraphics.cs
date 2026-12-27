using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // The two atlas rows repeat the same ten poses at identical offsets.
    // $AF:A39E and $AF:A424 give those poses different durations. Use
    // the clock shared with the gun and DMA calculations without changing
    // animation events, physical contact boxes or the input timing.
    private static System.ReadOnlySpan<byte> WalkAtlasFrames => [0, 1, 3, 6, 9, 12, 14, 16, 19, 22];

    internal byte? WalkingPresentationTicks => UsesOriginalWalkClock &&
        WalkingOnly && !initializeWalkingAfterTransition && x1WalkGunRemaining != 0
        ? x1WalkGunRemaining : null;

    internal int? WalkingPresentationIndex =>
        WalkingPresentationTicks.HasValue ? WalkAtlasFrames[x1WalkGunFrame] : null;

    public byte? X1WalkingPresentationTicks => Physics is StrictMegaManXPhysicsProfile ? WalkingPresentationTicks : null;

    public int? X1WalkingPresentationIndex => Physics is StrictMegaManXPhysicsProfile ? WalkingPresentationIndex : null;

    public override Palette Palette
    {
        get => Camouflaged ? Engine.GetPaletteByName(StingCloak.CloakPalette) :
            Engine?.GetPlayerPaletteEffect(this) is { } name ? Engine.GetPaletteByName(name) : base.Palette;
        set => base.Palette = value;
    }

    // Jump and stop requests exit before advancing the horizontal dash script.
    // The following controller initializes its own image on the next update.
    private byte? horizontalDashRequestPose;

    internal (OriginalGame Game, byte Image, string Sequence)? HorizontalDashPresentation
    {
        get
        {
            if (Physics is not (StrictMegaManXPhysicsProfile or MegaManX2PhysicsProfile or MegaManX3PhysicsProfile) ||
                !Engine.PlayerProfile.UsesLegacyVisualProjection || TakingDamage || Dying || CrossingBossDoor || NoClip || WallSliding || WallJumping)
                return null;
            var pose = horizontalDashRequestPose ?? ReadHorizontalDashPose();
            if (pose == null)
                return null;
            // X1 $AF:A4BB/A4D1, X2 $2F:A614/A62A and X3 $3F:D03E/D06E.
            var game = Physics switch
            {
                StrictMegaManXPhysicsProfile => OriginalGame.X1,
                MegaManX3PhysicsProfile => OriginalGame.X3,
                _ => OriginalGame.X2
            };
            int offset = pose switch { 40 or 42 => 1, 44 => 2, _ => 0 };
            string sequence = pose switch
            {
                46 => Shooting ? "ShootPostDashing" : "PostDashing",
                44 => Shooting ? "ShootDashing" : "Dashing",
                _ => Shooting ? "ShootPreDashing" : "PreDashing"
            };
            return (game, (byte)((Shooting ? 57 : 54) + offset), sequence);
        }
    }

    // The airborne controller keeps FALL for physics. Its own clock selects the
    // rendered row, including the tick which exits recovery. X3 $3F:D03E/D06E
    // and $3F:D066/D096. The shared atlas is only a fallback.
    internal string HorizontalDashSequence
    {
        get
        {
            if (HorizontalDashPresentation is { } pose)
                return pose.Sequence;
            if (armorAirDashControl == null || armorAirDashControl.Upward ||
                !(armorAirDashMotionPrepared || armorAirDashControl.Active))
                return null;
            if (!ArmorAirDashUsesDashPose)
                return Shooting ? "ShootPostDashing" : "PostDashing";
            if (ArmorAirDashState.Timer is 15 or 14 or 13)
                return Shooting ? "ShootPreDashing" : "PreDashing";
            return Shooting ? "ShootDashing" : "Dashing";
        }
    }

    internal bool TryGetNativeArmorPose(out NativeArmorPose pose)
    {
        if (nativeArmFiring?.Active == true)
        {
            pose = new(nativeArmFiring.Game, nativeArmFiring.Snapshot.UsesUpwardSheet, nativeArmFiring.Image);
            return true;
        }
        if (x1RequestImage is byte outgoing && HasNativeArmUpgrade &&
            (PreservingNativeArmFall || (WallSliding && wallSlideFrameCounter == 0 ||
                WallJumpAge == 1 && UsesX3ArmInterruptions) && RequestPose(outgoing) == null))
        {
            pose = new(NativeChargeGame, false, outgoing);
            return true;
        }
        if (armorAirDashControl is { Upward: true } vertical &&
            (vertical.Active || armorAirDashMotionPrepared && armorAirDashEntryUpward))
        {
            // $04:8BCA keeps the vertical sheet through recovery and the
            // $08/00 steering or expiry request. The gun reads the same cell.
            pose = new(OriginalGame.X3, true, vertical.UpwardGunImage);
            return true;
        }
        pose = default;
        return false;
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (Camouflaged && StingCloak.Hidden) return;
        if (Engine.RenderPlayerPoseEffect(this, animation, target)) return;
        if(saberMotionPrepared && Engine.RenderSaberPlayer(animation,target,saberImage))return;
        if (hadoukenMotionPrepared && Engine.RenderHadouken(this, animation, target, hadoukenImage))
            return;
        if(shoryukenMotionPrepared && Engine.RenderShoryuken(animation,target,shoryukenImage))return;
        // Presentation reads the accepted simulation pose. Render calls never
        // advance the native controller or replace the player's hitbox/animation.
        if (animation == CurrentAnimation && (TriadCastImage ?? RayCastImage) is byte image &&
            (image == 27 ? RenderX1Cell(animation, target, "Falling", 4) : Engine.RenderTriadCastPlayer(animation, target, image)))
            return;
        if (GigaCrushInvulnerable && Engine.RenderGigaCrushPlayer(animation, target, GigaCrush.Image))
            return;
        if (TryGetNativeArmorPose(out var pose) && Engine.RenderNativePlayerArmor(animation, target, pose))
            return;
        if (animation == CurrentAnimation)
        {
            if (HorizontalDashPresentation is { } horizontal && animation.SpriteSheet.GetFrameSequence(horizontal.Sequence) is { Count: > 0 } row)
            {
                Engine.RenderHorizontalDash(animation, target, horizontal.Game, horizontal.Image, row[0]);
                return;
            }
            if ((MovementRequestPresentation ?? WallSlidePresentation) is { } request &&
                RenderX1Cell(animation, target, request.Sequence, request.Index, WallAtlasDirection(request)))
                return;
            if (X1LandingPresentation is { } landing && RenderX1Cell(animation, target, landing.Sequence, landing.Index))
                return;
            if (X1StandPresentation is { } stand && RenderX1Cell(animation, target, stand.Sequence, stand.Index))
                return;
            if (HorizontalDashSequence is { } dash && RenderX1Cell(animation, target, dash, 0))
                return;
            if (AirPresentation is { } air && RenderX1Cell(animation, target, air.Sequence, air.Index))
                return;
        }
        int? poseFrame = animation == CurrentAnimation ? WalkingPresentationIndex : null;
        if (Engine.RenderPlayerArmor(animation, target, poseFrame ?? animation.CurrentFrame))
            return;
        if (poseFrame.HasValue)
            animation.RenderFrame(target, poseFrame.Value);
        else
            base.RenderAnimation(target, animation);
    }

    private bool RenderX1Cell(Animation animation, IRenderTarget target, string sequence, int index,
        Direction? presentationDirection = null)
    {
        if (animation.SpriteSheet.GetFrameSequence(sequence) is not { } row || index >= row.Count)
            return false;
        var frame = row[index];
        if (!Engine.RenderPlayerArmor(animation, target, frame, presentationDirection))
            animation.Render(target, frame, presentationDirection: presentationDirection);
        return true;
    }
}
