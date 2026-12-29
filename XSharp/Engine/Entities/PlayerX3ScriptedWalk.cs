using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // $04:A1BA, action $66. The room owns this walk, including in a
    // mixed-profile run. A saved floor bit is consumed one pass later.
    private enum ScriptedDrop : byte { None, Requested, Initialize, Falling, Supported, Resume }
    [XSharp.Serialization.NamedSnapshotOnly] private ScriptedDrop scriptedDrop;

    private bool X3WalkAcrossGap => ScriptedWalking &&
        (Engine.Boss?.SoundGame ?? Engine.PlayerProfile.SourceGame) == OriginalGame.X3;

    private bool HoldScriptedWalkFrame => X3WalkAcrossGap &&
        scriptedDrop is ScriptedDrop.Initialize or ScriptedDrop.Falling or ScriptedDrop.Supported or ScriptedDrop.Resume;

    private bool AdvanceScriptedDrop()
    {
        if (!X3WalkAcrossGap || Engine.Paused)
            return false;

        if (scriptedDrop == ScriptedDrop.Resume)
            scriptedDrop = ScriptedDrop.None;
        if (scriptedDrop == ScriptedDrop.None)
        {
            if (Landed) return false;
            // $04:A239 advances the outgoing image but not the position.
            if (Walking)
            {
                scriptedDrop = ScriptedDrop.Requested;
                return true;
            }
        }
        if (scriptedDrop is ScriptedDrop.None or ScriptedDrop.Requested && !Landed)
        {
            // $04:A1DA selects $57 before the first $04:A15C integration.
            armorAirDashControl?.Cancel();
            jumping = WallJumping = false;
            Velocity = Vector.NULL_VECTOR;
            SetState(PlayerState.FALL, 0);
            scriptedDrop = ScriptedDrop.Initialize;
        }
        else if (!Landed)
            scriptedDrop = ScriptedDrop.Falling;
        else if (scriptedDrop is ScriptedDrop.Initialize or ScriptedDrop.Falling)
            // $04:A157 changes only the substate. Do not run LAND here.
            scriptedDrop = ScriptedDrop.Supported;
        else
        {
            // Step 4 selects the walk before the first horizontal step.
            scriptedDrop = ScriptedDrop.Resume;
            baseHSpeed = FixedSingle.FromSubpixels(0x178);
            Velocity = (ScriptedWalkingLeft ? -baseHSpeed : baseHSpeed, Velocity.Y);
            SetState(PlayerState.WALK, ScriptedWalkingLeft ? Direction.LEFT : Direction.RIGHT, 0);
        }
        return true;
    }
}
