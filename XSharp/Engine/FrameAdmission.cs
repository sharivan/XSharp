using System;
using XSharp.Engine.Entities;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    [XSharp.Serialization.NotSerializable]
    private bool holdPlayerForCurrentUpdate;

    [XSharp.Serialization.NotSerializable]
    private bool holdPlayerWeaponsForCurrentUpdate;

    // $00:CE8C reads the previous boss turn's $1F24/$1F25 before dispatch.
    // Do not reread the latch during PostThink after the boss has changed it.
    private void AdmitRoomTimeEffect()
    {
        if (Boss is not { Alive: true, MarkedToRemove: false } or not ICrystalTimeSource { HoldNextPlayerPass: true })
            return;
        holdPlayerForCurrentUpdate = holdPlayerWeaponsForCurrentUpdate = true;
    }

    [XSharp.Serialization.NotSerializable]
    private bool x3RecoveryStarted;
    [XSharp.Serialization.NotSerializable]
    private bool x3RecoveryReleased;
    [XSharp.Serialization.NotSerializable]
    private bool x3LateWeaponPass;

    private bool IsRecoveryWeaponHeld(Entity entity) =>
        (x3LateWeaponPass ? x3RecoveryStarted : x3RecoveryReleased) && IsPlayerWeapon(entity);

    [XSharp.Serialization.NotSerializable]
    private Action<Player> pendingMotionEffects;

    /// <summary>For controllers whose player contact depends on the completed sweep.
    /// Effects are scoped to this update and run in registration order.</summary>
    public void AfterPlayerMotion(Action<Player> effect)
    {
        ArgumentNullException.ThrowIfNull(effect);
        var target = Player;
        if (target == null || IsPlayerUpdateHeld(target)) return;
        if (earlyPostThinkEntities.Contains(target))
            effect(target);
        else
            pendingMotionEffects += effect;
    }

    private void FinishPlayerMotion(Player target)
    {
        var effects = pendingMotionEffects;
        pendingMotionEffects = null;
        if (target.Alive && !target.MarkedToRemove && target == Player)
            effects?.Invoke(target);
    }

    // Start each video sample with an empty admission override. A suspended
    // controller pass restores its pending admission data on the return sample.
    internal void BeginEntityUpdateFrame()
    {
        holdPlayerForCurrentUpdate = holdPlayerWeaponsForCurrentUpdate = false;
        x3RecoveryStarted = x3RecoveryReleased = x3LateWeaponPass = false;
        earlyPostThinkEntities.Clear();
        pendingMotionEffects = null;
    }

    internal bool IsPlayerUpdateHeld(Entity entity) =>
        holdPlayerForCurrentUpdate && entity == Player ||
        holdPlayerWeaponsForCurrentUpdate && IsPlayerWeapon(entity);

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
