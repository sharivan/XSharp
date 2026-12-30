using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>
/// X2 USA $02:C64A. The idle type-1 observer outlives its placement on
/// screen. Only its no-attachment lifetime is restored. Active gravity
/// writes require the independent $1F60 latch and are not emulated here.
/// </summary>
public sealed class X2RightodObserver : Entity, IX2CameraEffectPlacement
{
    internal static Entity PlaceNative(BaseEngine engine, Vector origin)
    {
        if (engine.UseOriginalObjectSlots) X2EnemyFactories.EnsureDispatcher(engine);
        var actor = engine.Entities.Create<X2RightodObserver>(new { Origin = origin }).Target;
        actor.Place(false);
        return actor;
    }

    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => CameraEventSlotAddress == 0 ? 200 : 200 + (CameraEventSlotAddress - 0x1818) / 32;
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        // BCS uses unsigned X, unlike the separate $19 weather controller.
        if (Engine.Player is { } player && unchecked((ushort)player.Origin.X.Floor()) >= 0x1780)
            Kill();
    }
}

/// <summary>X2 USA $02:C866. The non-drawing wait precedes targeting and strike movement.</summary>
public sealed class X2RightodLightning : Entity, ICameraEnemyMarker
{
    private ushort nativeSlot;
    [XSharp.Serialization.NamedSnapshotOnly] private bool pendingSetup;
    bool ICameraEnemyMarker.RequiresEnemySlot => true;
    bool ICameraEnemyMarker.HasPendingEnemySlot => nativeSlot != 0;
    internal byte Step { get; private set; }
    internal byte Remaining { get; private set; }
    internal bool Skipped { get; private set; }
    internal bool WaitKnown { get; private set; }

    internal static Entity PlaceNative(BaseEngine engine, Vector origin)
    {
        if (engine.UseOriginalObjectSlots) X2EnemyFactories.EnsureDispatcher(engine);
        var actor = engine.Entities.Create<X2RightodLightning>(new { Origin = origin }).Target;
        actor.pendingSetup = true;
        actor.Place(false);
        return actor;
    }

    internal void Reserve(SnesObjectSlot slot)
    {
        nativeSlot = slot.Address;
        Origin = slot.ApplyFractions(Origin);
        pendingSetup = true;
        WaitKnown = false;
    }

    internal void Restore(ushort slot, byte step, byte remaining, bool skipped)
    {
        nativeSlot = slot;
        pendingSetup = false;
        Step = step;
        Remaining = remaining;
        Skipped = skipped;
        WaitKnown = true;
    }

    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => nativeSlot == 0 ? 0 : (nativeSlot - 0xD18) / 64;

    protected override void OnDeath()
    {
        base.OnDeath();
        nativeSlot = 0;
    }

    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Player is not { } player) return;
        // $02:CAD4 retires the actor in this visit, even while skipped.
        ushort x = unchecked((ushort)player.Origin.X.Floor());
        if (x >= 0x1780)
        {
            Kill();
            return;
        }
        Skipped = x >= 0x1500;
        if (Skipped) return;
        if (pendingSetup)
        {
            // $02:C87F only selects the main handler. $C8BA owns the
            // following visit, even when a skipped column delayed setup.
            pendingSetup = false;
            Step = 0;
            WaitKnown = true;
            return;
        }
        if (!WaitKnown) return;

        if (Step == 0)
        {
            // $02:C8BA. Timer setup itself consumes a visit.
            Remaining = 120;
            Step = 2;
            return;
        }
        if (--Remaining != 0) return;
        // $02:C8CA consults the applied weather only on expiry. Value 3
        // needs the secondary gate and the unported targeting/strike path.
        // Keep tracking slot lifetime but leave the wait fields unavailable.
        if (IX2WeatherSource.Read(this) is null or 3)
            WaitKnown = false;
        else
            Step = 0;
    }
}
