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

    private bool UsesX3StageSlots => UseOriginalObjectSlots && CurrentGame == XSharp.Engine.Content.OriginalGame.X3;

    private bool IsRecoveryPassHeld(Entity entity)
    {
        // X2 $01:D5EE already holds scrolling on pickup. $01:D65F
        // releases the camera one visit before X resumes movement.
        if (entity is XSharp.Engine.Entities.Camera && AcquiringX2Health) return true;
        if (entity == null || !x3RecoveryStarted && !x3RecoveryReleased) return false;
        if (IsPlayerWeapon(entity))
            return x3LateWeaponPass ? x3RecoveryStarted : x3RecoveryReleased;
        if (!UsesX3StageSlots) return false;

        // $00:D9B1 reads $1F26 before the stage-item pass. $00:D9CB and
        // $00:DA08 read $1F27 and $1F2B after the item changes the hold.
        if (entity is XSharp.Engine.Entities.Camera) return x3RecoveryStarted;
        return entity.CameraEventSlotAddress switch
        {
            >= 0x1318 and < 0x1518 => x3RecoveryReleased,
            >= 0x0D18 and < 0x10D8 => x3RecoveryStarted,
            _ => false
        };
    }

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
