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

    // On a jump or stop request X2 exits before advancing the script.
    // The following controller initializes its own image on the next update.
    private byte? x2DashRequestPose;

    internal (byte Image, string Sequence)? X2DashPresentation
    {
        get
        {
            if (Physics is not MegaManX2PhysicsProfile || !Engine.PlayerProfile.UsesLegacyVisualProjection ||
                TakingDamage || Dying || CrossingBossDoor || NoClip || WallSliding || WallJumping)
                return null;
            var pose = x2DashRequestPose ?? ReadX2DashGunPose();
            if (pose == null)
                return null;
            // $2F:A614/A62A, plus the fixed recovery rows at A622/A638.
            int offset = pose switch { 40 or 42 => 1, 44 => 2, _ => 0 };
            string sequence = pose switch
            {
                46 => Shooting ? "ShootPostDashing" : "PostDashing",
                44 => Shooting ? "ShootDashing" : "Dashing",
                _ => Shooting ? "ShootPreDashing" : "PreDashing"
            };
            return ((byte)((Shooting ? 57 : 54) + offset), sequence);
        }
    }

    // The airborne controller keeps FALL for physics. Its own clock selects the
    // rendered row, including the tick which exits recovery. X3 $3F:D03E/D06E
    // and $3F:D066/D096. Both startup images share the atlas's pre-dash cell.
    internal string HorizontalDashSequence
    {
        get
        {
            if (X2DashPresentation is { } x2)
                return x2.Sequence;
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
            pose = new(nativeArmFiring.Game, false, nativeArmFiring.Image);
            return true;
        }
        if (armorAirDashControl?.UsesUpwardPose == true)
        {
            pose = new(OriginalGame.X3, true, armorAirDashControl.UpwardImage);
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
        if (GigaCrushInvulnerable && Engine.RenderGigaCrushPlayer(animation, target, GigaCrush.Image))
            return;
        if (TryGetNativeArmorPose(out var pose) && Engine.RenderNativePlayerArmor(animation, target, pose))
            return;
        if (animation == CurrentAnimation)
        {
            if (X1RequestPresentation is { } request && RenderX1Cell(animation, target, request.Sequence, request.Index))
                return;
            if (X1StandPresentation is { } stand && RenderX1Cell(animation, target, stand.Sequence, stand.Index))
                return;
            if (X2DashPresentation is { } x2 && animation.SpriteSheet.GetFrameSequence(x2.Sequence) is { Count: > 0 } row)
            {
                Engine.RenderX2Dash(animation, target, x2.Image, row[0]);
                return;
            }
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

    private bool RenderX1Cell(Animation animation, IRenderTarget target, string sequence, int index)
    {
        if (animation.SpriteSheet.GetFrameSequence(sequence) is not { } row || index >= row.Count)
            return false;
        var frame = row[index];
        if (!Engine.RenderPlayerArmor(animation, target, frame))
            animation.Render(target, frame);
        return true;
    }
}
