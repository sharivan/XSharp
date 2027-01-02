using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>
/// Stage 04 lava and stage 07 whirlwind. $01:ACB9 uses an enemy slot for timed
/// transfers, with no enemy body, contact, damage or sprite requests.
/// </summary>
public sealed class X2VolcanoTransfer : X2VolcanoAnimation, ICameraEnemyMarker
{
    bool ICameraEnemyMarker.RequiresEnemySlot => true;
    bool ICameraEnemyMarker.HasPendingEnemySlot => nativeSlot != 0;
}

/// <summary>Transfers run in either slot policy. Only the bounded form owns an enemy-pool record.</summary>
public class X2VolcanoAnimation : Entity
{
    internal enum TransferPhase { Pending, Cycling, Releasing }

    private bool IsWind => Engine.CurrentStage == 7;
    private int Period => IsWind ? 3 : 8;

    protected ushort nativeSlot;
    internal TransferPhase Phase { get; private set; }
    internal int Page { get; private set; }
    internal int Remaining { get; private set; }
    internal bool RequestPending { get; private set; }

    /// <summary>Reports the selected page when $08:C9B8 consumes a request.</summary>
    [XSharp.Serialization.NotSerializable]
    public event Action<int>? TransferRequested;

    public override int ControllerPriority => nativeSlot == 0 ? 0 : 100 + (nativeSlot - 0x0D18) / 64;
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    internal static Entity PlaceNative(BaseEngine engine, Vector origin)
    {
        X2VolcanoAnimation actor;
        if (engine.UseOriginalObjectSlots)
        {
            X2EnemyFactories.EnsureDispatcher(engine);
            actor = engine.Entities.Create<X2VolcanoTransfer>(new { Origin = origin }).Target;
        }
        else
            actor = engine.Entities.Create<X2VolcanoAnimation>(new { Origin = origin }).Target;
        actor.Place(false);
        return actor;
    }

    internal void Reserve(SnesObjectSlot slot)
    {
        nativeSlot = slot.Address;
        Origin = slot.ApplyFractions(Origin);
        Phase = TransferPhase.Pending;
        Page = Remaining = 0;
        RequestPending = false;
    }

    internal void Restore(TransferPhase phase, int page, int remaining, bool pending)
    {
        Phase = phase;
        Page = page;
        Remaining = remaining;
        RequestPending = pending;
    }

    protected override void OnDeath()
    {
        base.OnDeath();
        nativeSlot = 0;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (nativeSlot == 0) Restore(TransferPhase.Pending, 0, 0, false);
    }

    protected override void OnThink()
    {
        base.OnThink();
        // $00:98B7 only dispatches the small effects. This tile transfer
        // belongs to the enemy pass at $00:98FF, even without slot limits.
        if (Engine.Player is { Alive: false, Dead: false, State: PlayerState.NONE })
            return;
        if (Phase == TransferPhase.Pending)
        {
            // $01:ACC4 compares the full identity, including pending and
            // releasing owners. Each stage admits only its own subtype.
            if (Engine.Entities.OfType<X2VolcanoAnimation>().Any(other => other != this &&
                (other.nativeSlot != 0 || other.Alive || other.Spawning) && !other.MarkedToRemove))
            {
                RetireForProximity();
                return;
            }
            Restore(TransferPhase.Cycling, 0, Period, true);
            return;
        }
        if (Phase == TransferPhase.Releasing)
        {
            RetireForProximity();
            return;
        }

        // $01:AD17 reads the published scroll during the enemy pass, before
        // the camera moves. Y and distance from the marker are irrelevant.
        ushort x = unchecked((ushort)Engine.Camera.EventScroll.X.Floor());
        if (IsWind ? x is < 3872 or >= 4256 : x is < 1072 or >= 2688)
        {
            Phase = TransferPhase.Releasing;
            return;
        }
        // $08:C673 advances the clock before consuming the pending request.
        // Setup queues page zero, so the first page lasts one visit less.
        if (--Remaining == 0)
        {
            Remaining = Period;
            Page = (Page + 1) % 3;
            RequestPending = true;
        }
        if (RequestPending)
        {
            RequestPending = false;
            if (IsWind) Engine.UpdateX2WindTiles(Page);
            else Engine.UpdateX2VolcanoTiles(Page, rising: false);
            TransferRequested?.Invoke(Page);
        }
    }
}
