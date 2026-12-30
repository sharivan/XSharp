using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;

namespace XSharp.Engine.Players;

/// <summary>Connects X2 action $1E to the current player's medium, contacts and prepared poses.</summary>
public static class X2PlayerWaitAdapter
{
    public static PlayerControlFrame Advance(Player player, X2PlayerWaitControl wait)
    {
        static short Q8(FixedSingle value) => unchecked((short) (value.RawValue >> (FixedSingle.FIXED_BITS_COUNT - 8)));

        // $08:A76E checks the previous collision result before $08:C61A
        // moves with +$1E. Adjacency alone can precede the correcting sweep.
        bool floor = wait.Snapshot.Phase == X2PlayerWaitControl.Phase.Air ? player.Landed : player.HasFloorContact;
        var physics = player.Physics;
        // X2's profile limits ordinary displacement. $1E clamps +$1C
        // *after* integration, to +$5F ($0580 dry, $02C0 in water).
        var terminal = player.Underwater
            ? physics.WaterMaximumFallSpeed - physics.WaterGravity
            : physics.MaximumFallSpeed - physics.Gravity;
        var step = wait.Advance(new(floor, Q8(player.Velocity.X), Q8(player.Velocity.Y), Q8(terminal)),
            unchecked((byte) Q8(player.GetGravity())));
        if (step.ResetMovement)
            player.EndFiringPose();
        return new(new(FixedSingle.FromSubpixels(step.VelocityX), FixedSingle.FromSubpixels(step.VelocityY)),
            new(FixedSingle.FromSubpixels(step.MotionX), FixedSingle.FromSubpixels(step.MotionY)),
            step.GroundPose ? PlayerState.STAND : PlayerState.FALL, step.ResetMovement, step.ResetMovement ? 0 : -1)
        {
            ProbeFromSupport = wait.Snapshot.FellFromSupport
        };
    }

    public static void Precache(BaseEngine engine)
    {
        foreach (var game in new[] { OriginalGame.X1, OriginalGame.X2, OriginalGame.X3 })
        {
            string key = X3CapsulePresentation.WaitKeyFor(game);
            if (engine.GetSpriteSheetByName(key) == null && engine.AssetExistsForPrecache($"Capsules/{game}/CapsuleWait{game}.json"))
                CapsuleAtlasPresentation.Precache(engine, "CapsuleWait" + game, key, 0, 20, true, game.ToString());
        }
    }

    public static PlayerPoseOverlay? SelectPose(BaseEngine engine, X2PlayerWaitControl wait) =>
        wait.Waiting ? X3CapsulePresentation.SelectWaitPose(engine.PlayerArmorEquipment, wait.Image,
            engine.PlayerProfile.SourceGame ?? OriginalGame.X2, key => engine.GetSpriteSheetByName(key) != null) : null;
}
