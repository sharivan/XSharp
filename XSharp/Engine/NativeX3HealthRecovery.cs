using System;
using System.Linq;
using System.Reflection;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Logical;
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

    // $00:DA7F still copies the final player position on contact
    // with either a recovery item or the Heart Tank.
    internal bool X3PickupContact => UsesX3StageSlots && x3RecoveryStarted;

    // $00:DB34 admits negative small-object headers. During health
    // recovery, the $37 ice and $0B/01 spark have $88 and $81. The $81
    // palette programs already ran on contact in the normal logical pass.
    // An uninitialized $33 is still waiting for $02:FECA to set bit 7.
    private void AdvanceX3RecoveryEffects(bool contact)
    {
        if (!UsesX3StageSlots || paused || loadingLevel || Camera == null) return;
        bool Eligible(Entity entity) =>
            (entity is X3FrostFragment or X3GroundDashSpark or X3RecoilSpark ||
                !contact && entity is PaletteAnimation { UseControllerSlot: false, Remaining: >= 0,
                    CameraEventSlotAddress: >= 0x1818 and < 0x1D18 }) &&
            !entity.MarkedToRemove &&
            (!FreezingSprites || freezingSpriteExceptions.Contains(entity)) && CanUpdateGameplayEntity(entity);

        foreach (var effect in aliveEntities.Where(Eligible).ToArray())
        {
            // Contact already passed the ordinary pre-think loop.
            if (!contact) effect.PreThink();
            if (!effect.MarkedToRemove) effect.DoFrame();
        }
        InitializeLateSpawns(Eligible, afterCamera: true);
        foreach (var effect in aliveEntities.Where(Eligible).ToArray())
            CompleteEntityPostThink(effect);
    }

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
