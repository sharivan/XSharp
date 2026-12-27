using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;

namespace XSharp.Engine.Demos;

internal static partial class MovieSceneActors
{
    private static object StrikeChain(X2StrikeChainWeapon hook)
    {
        var state = hook.Control.Snapshot;
        return new
        {
            slotAddress = hook.OriginalSlotAddress,
            pose = hook.OriginalLaunchPose,
            itemIndex = hook.CarriedItemIndex,
            facingRight = hook.Direction == Direction.RIGHT,
            controller = new
            {
                state.Alive, state.Charged, state.Right, state.Routine, state.Phase, state.SavedPhase,
                state.Timer, state.Contact, state.Material, state.ReferenceX, state.ReferenceY,
                state.Carrying, state.RopeActive, state.RopeGunX,
                animationScript = state.Script, animationRemaining = state.Remaining,
                animationFlags = hook.Control.AnimationFlags, animationFrame = hook.Control.Image
            }
        };
    }

    private static object StrikeChain(X2StrikeChainSegment link)
    {
        // Read this link's own script, even when the hook is gone. Reading
        // TargetIndex also avoids resolving a lazy EntityReference in a trace.
        var control = link.Control;
        return new
        {
            slotAddress = link.NativeSlot.Address,
            ownerIndex = link.ChainIndex,
            link.SegmentIndex,
            facingRight = link.Direction == Direction.RIGHT,
            controller = new
            {
                charged = control.Selector switch { 4 => false, 10 => true, _ => (bool?)null },
                animationScript = control.Script, animationRemaining = control.Remaining,
                animationFlags = control.Flags, animationFrame = control.Image
            }
        };
    }
}
