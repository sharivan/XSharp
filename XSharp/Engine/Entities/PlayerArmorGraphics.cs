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

    public byte? X1WalkingPresentationTicks => Physics is StrictMegaManXPhysicsProfile &&
        WalkingOnly && !initializeWalkingAfterTransition && x1WalkGunRemaining != 0
        ? x1WalkGunRemaining : null;

    public int? X1WalkingPresentationIndex =>
        X1WalkingPresentationTicks.HasValue ? WalkAtlasFrames[x1WalkGunFrame] : null;

    public override Palette Palette
    {
        get => Camouflaged ? Engine.GetPaletteByName(StingCloak.CloakPalette) :
            Engine?.GetPlayerPaletteEffect(this) is { } name ? Engine.GetPaletteByName(name) : base.Palette;
        set => base.Palette = value;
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
            if (X1AirPresentation is { } air && RenderX1Cell(animation, target, air.Sequence, air.Index))
                return;
        }
        int? poseFrame = animation == CurrentAnimation ? X1WalkingPresentationIndex : null;
        if (animation == CurrentAnimation && X3JumpScript)
            poseFrame = JumpScriptAge < 4 ? 0 : 3;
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
