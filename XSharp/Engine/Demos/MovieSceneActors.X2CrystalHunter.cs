using XSharp.Engine.Entities.Weapons;

namespace XSharp.Engine.Demos;

internal static partial class MovieSceneActors
{
    private static object CrystalHunter(X2CrystalHunterWeapon shot)
    {
        var state = shot.OriginalState;
        var receiver = shot.CapturedEnemy;
        return new
        {
            pool = "weapon", dispatch = shot.NativeWeaponIndex, facingRight = shot.Direction == Direction.RIGHT,
            controller = new
            {
                phase = state.Phase.ToString(), shot.CaptureStarted, shot.ImpactPending, shot.ReceiverExcluded,
                receiverIndex = receiver?.Index, receiverType = receiver?.GetType().FullName,
                state.ReflectionCooldown, state.Contact, state.Expiry,
                animationFrame = state.Image, animationFlags = shot.OriginalAnimationFlags,
                animationRemaining = state.Remaining, animationScript = state.Script
            }
        };
    }
}
