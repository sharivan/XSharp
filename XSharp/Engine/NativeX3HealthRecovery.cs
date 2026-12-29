using System;
using System.Reflection;
using XSharp.Engine.Content;
using XSharp.Serialization;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // Existing saves store a callback with its captured amount and the
    // four-visit timer. Mark the same methods without adding any save fields.
    [AttributeUsage(AttributeTargets.Method)]
    private sealed class X3HealthAwardAttribute(bool initial = false) : Attribute
    {
        public bool Initial { get; } = initial;
    }

    // Contact and each subsequent award start a timer at one. Only the
    // initial callback at one precedes the first held player update.
    internal bool DispatchingX3HealthRecovery
    {
        get
        {
            if (OnFreezeComplete == FinishX3Recovery) return Freezing || x3RecoveryReleased;
            return Freezing && OnFreezeComplete?.Method.GetCustomAttribute<X3HealthAwardAttribute>() is { } award &&
                (!award.Initial || FreezingFrameCounter > 1);
        }
    }

    [NotSerializable]
    private bool resumingX3Pickup;
    internal bool ResumingX3Pickup => resumingX3Pickup;

    private void AdvanceX3PickupClock()
    {
        resumingX3Pickup = false;
        if (OnFreezeComplete == null) return;
        bool heart = OnFreezeComplete == ReleaseX3HeartTank;
        bool releasingHealth = OnFreezeComplete == FinishX3Recovery;
        if (!Freezing)
        {
            // Both $01:D91C and $01:EA17 use $04:D130. The saved action
            // resumes on the player visit following release.
            if (!heart && !releasingHealth) return;
            OnFreezeComplete = null;
            if (PlayerProfile.SourceGame == OriginalGame.X3)
            {
                resumingX3Pickup = true;
                Player?.ResumeX3PickupMotion();
            }
            return;
        }

        if (!heart && !releasingHealth && !OnFreezeComplete.Method.IsDefined(typeof(X3HealthAwardAttribute), false))
            return;

        // $04:8207 -> $04:AB67 -> $04:AF13 still services the charge
        // palette during action $18, including the final held visit.
        Player?.AdvancePickupPalette(OriginalGame.X3);
        if (heart)
            AdvanceX3HeartTankClock();
        else if (!releasingHealth && (Player == null || Player.Health <= 0))
        {
            // $01:D8C7 tests HP before every DEC. $D8F7 selects release
            // for the following item visit, even if the award was due.
            OnFreezeComplete = FinishX3Recovery;
            FreezingFrames = FreezingFrameCounter + 1;
        }
    }
}
