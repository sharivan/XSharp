using System;
using XSharp.Engine.Entities;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    [XSharp.Serialization.NotSerializable]
    private bool holdPlayerForCurrentUpdate;

    // Current-update admission is ephemeral: snapshots are taken after completed
    // updates, and the next update starts with an empty admission override.
    internal void BeginEntityUpdateFrame()
    {
        holdPlayerForCurrentUpdate = false;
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
