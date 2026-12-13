using System;
using XSharp.Engine.Entities;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    [XSharp.Serialization.NotSerializable]
    private bool holdPlayerForCurrentUpdate;

    [XSharp.Serialization.NotSerializable]
    private bool x3RecoveryStarted;
    [XSharp.Serialization.NotSerializable]
    private bool x3RecoveryReleased;
    [XSharp.Serialization.NotSerializable]
    private bool x3LateWeaponPass;

    private bool IsRecoveryWeaponHeld(Entity entity) =>
        (x3LateWeaponPass ? x3RecoveryStarted : x3RecoveryReleased) && IsPlayerWeapon(entity);

    // Current-update admission is ephemeral: snapshots are taken after completed
    // updates, and the next update starts with an empty admission override.
    internal void BeginEntityUpdateFrame()
    {
        holdPlayerForCurrentUpdate = false;
        x3RecoveryStarted = x3RecoveryReleased = x3LateWeaponPass = false;
        earlyPostThinkEntities.Clear();
    }

    internal bool IsPlayerUpdateHeld(Entity entity) => holdPlayerForCurrentUpdate && entity == Player;

    /// <summary>Retain the player's controller, pose clock and motion for the
    /// current gameplay update while allowing other controllers to continue.</summary>
    internal void HoldPlayerForCurrentUpdate() => holdPlayerForCurrentUpdate = true;

    /// <summary>Complete a freeze after exactly the specified number of following
    /// admitted gameplay updates. The legacy Freeze counter convention is unchanged.</summary>
    public void FreezeForUpdates(int updates, Action onComplete = null)
    {
        if (updates < 1) throw new ArgumentOutOfRangeException(nameof(updates));
        Freeze(updates, onComplete);
        FreezingFrameCounter = 1;
    }
}
