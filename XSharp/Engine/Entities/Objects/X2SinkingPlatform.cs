using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>
/// X2 stage four, type zero $12. The non-contact pass owns a stage record
/// and advances the shared generator. It does not install a solid or a sprite.
/// </summary>
internal sealed class X2SinkingPlatform : Entity
{
    internal enum PlatformPhase { Pending, Waiting, ContactUnresolved, Releasing }

    internal const int SetupOffset = 88;
    internal PlatformPhase Phase { get; private set; }
    internal int PeriodicTicks { get; private set; }
    internal Vector StoredVelocity { get; private set; }
    internal bool DrawRequested { get; private set; }

    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    [Precache] internal static void Precache() { }

    internal static void PlaceNative(BaseEngine engine, Vector origin)
    {
        if (!engine.UseOriginalObjectSlots || engine.CurrentGame != OriginalGame.X2)
            return;
        engine.Entities.Create<X2SinkingPlatform>(new { Origin = origin }).Target.Place();
    }

    protected override bool RestorePropertyOnSpawn(string name) =>
        !(name == nameof(Origin) && CameraEventSlotAddress != 0) && base.RestorePropertyOnSpawn(name);

    internal static SnesObjectPoolController StageObjects(BaseEngine engine) =>
        SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16);

    internal bool TryReserve(Vector position)
    {
        if (!Engine.UseOriginalObjectSlots || Engine.CurrentGame != OriginalGame.X2)
            return false;
        var objects = StageObjects(Engine);
        if (!objects.TryReserveUntilDeath(this, out var slot))
            return false;
        CameraEventSlotAddress = slot.Address;
        AdoptSlot(objects, slot.ApplyFractions(position), PlatformPhase.Pending, 0, false);
        return true;
    }

    internal void AdoptSlot(SnesObjectPoolController objects, Vector position, PlatformPhase phase,
        int periodicTicks, bool drawRequested)
    {
        Origin = position;
        StoredVelocity = objects.RetainedVelocity(this);
        Phase = phase;
        PeriodicTicks = periodicTicks;
        DrawRequested = drawRequested;
    }

    // $02:E0B4 samples the real shared sequence on setup and on expiry.
    private void ReloadPeriod() => PeriodicTicks = (Engine.RNG.NextValue() & 127) + 64;

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FreezingSprites)
        {
            // The restricted pass only retests previously submitted records.
            DrawRequested = DrawRequested && InSubmissionWindow();
            return;
        }
        DrawRequested = false;
        if (Phase == PlatformPhase.Releasing)
        {
            // $02:E05A clears the lifecycle words on a separate type-zero
            // pass. The last countdown is still present in the vacant slot.
            StageObjects(Engine).Pool.WriteRetainedByte(Index, 47, (byte)PeriodicTicks);
            RetireForProximity();
            return;
        }
        if (Phase == PlatformPhase.Pending)
        {
            // $02:DF80 preserves both fractions. These words survive release
            // and may be observed by a subsequent health item before setup.
            Origin += new Vector(0, SetupOffset);
            StoredVelocity = Vector.NULL_VECTOR;
            var pool = StageObjects(Engine).Pool;
            pool.WriteRetainedWord(Index, 26, 0);
            pool.WriteRetainedWord(Index, 28, 0);
            ReloadPeriod();
            Phase = PlatformPhase.Waiting;
            return;
        }

        if (Engine.Player is not { } player) return;
        int dx = player.Origin.X.Floor() - Origin.X.Floor();
        int dy = player.Origin.Y.Floor() - Origin.Y.Floor();
        // $02:E0C0 tests whole player deltas before the periodic decrement.
        if (System.Math.Abs(dx) >= 384 || System.Math.Abs(dy) >= 384)
        {
            Phase = PlatformPhase.Releasing;
            return;
        }
        if (Phase == PlatformPhase.ContactUnresolved) return;
        if (--PeriodicTicks == 0) ReloadPeriod();

        // $06:E6BA is centered six pixels above the anchor, with radii
        // (16,90). Stop claiming the waiting branch at possible overlap.
        // No player correction, rider carry or falling effects are supplied.
        if (System.Math.Abs(dx) <= 22 &&
            System.Math.Abs(dy + 6 + (player.Dashing ? 5 : -1)) <= 90 + (player.Dashing ? 8 : 14))
        {
            Phase = PlatformPhase.ContactUnresolved;
            return;
        }
        DrawRequested = InSubmissionWindow();
    }

    // $00:D834 queues the object using the camera before this update's
    // scroll. The request flag is independent of rendering and queue space.
    private bool InSubmissionWindow()
    {
        int dx = Origin.X.Floor() - Engine.Camera.Left.Floor();
        int dy = Origin.Y.Floor() - Engine.Camera.Top.Floor();
        return dx is >= -96 and < 352 && dy is >= -80 and < 304;
    }
}
