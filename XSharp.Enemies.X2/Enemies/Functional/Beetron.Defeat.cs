using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public sealed partial class Beetron
{
    [NamedSnapshotOnly] private bool finalBurst;
    [NamedSnapshotOnly] private FixedSingle initialFallY;

    // $07:D1EE branches after action, terrain and weapon work. The wall
    // impact has already released both links. Its pending edit can still
    // be cancelled by a lethal hit, unlike a completed strip edit.
    protected override bool OnBreak()
    {
        if (Engine.CurrentGame != OriginalGame.X2 || WaitingForContact || Health != 0)
            return base.OnBreak();
        if (flightPhase is FlightPhase.FallStart or FlightPhase.Falling) return false;
        if (flightPhase is FlightPhase.Windup or FlightPhase.Charge or FlightPhase.Rebound or
            FlightPhase.Recover or FlightPhase.Retire)
            firstCompanion?.Target?.Request(0x0B);
        StartFall(flightPhase != FlightPhase.WallImpact);
        return false;
    }

    private void StartFall(bool burst)
    {
        finalBurst = burst;
        fallSpeed = Velocity.X;
        initialFallY = Velocity.Y;
        Velocity = Vector.NULL_VECTOR;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        flightPhase = FlightPhase.FallStart;
    }

    // $08:E10B uses the global counter. Sound and both position draws
    // precede the search, including when the small-object pool is full.
    private void FallingEffects()
    {
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        byte tick = dispatcher.CurrentLogicCounter;
        if ((tick & 15) == 0)
        {
            byte command = (byte)((Engine.RNG.NextValue() & 1) == 0 ? 0x23 : 0x26);
            PlayNativeSound(command, "Beetron falling explosion");
        }
        if ((tick & 7) != 0) return;
        int dx = (Engine.RNG.NextValue() & 28) - 8;
        int dy = (Engine.RNG.NextValue() & 12) - 2;
        dispatcher.SpawnSilentExplosion(PixelOrigin + (dx, dy));
    }

    // $07:D717. The selector sequence skips C9 and reverses the last pair.
    private void BodyPieces()
    {
        EmitPiece(0xC4, PixelOrigin + (-18, 5));
        EmitPiece(0xC5, PixelOrigin + (9, -7));
        EmitPiece(0xC6, PixelOrigin + (0, 8));
        EmitPiece(0xC7, PixelOrigin + (42, 0));
        EmitPiece(0xC8, PixelOrigin + (48, 0));
        EmitPiece(0xCB, PixelOrigin + (-8, -24));
        EmitPiece(0xCA, PixelOrigin + (-16, -8));
    }

    private bool EmitPiece(byte parameter, Vector at, bool scatter = false)
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        if (!pool.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES ||
            !Engine.Entities.TryCreate<X2EnemyDebris>(out var reference, new
            {
                FragmentSubtype = parameter,
                Direction
            })) return false;
        var piece = reference.Target;
        if (!pool.TryAllocate(piece.Index, out var slot))
            throw new InvalidOperationException("Lost a reserved Beetron fragment slot.");
        piece.AssignNativeSlot(slot);
        if (scatter) at += (Engine.RNG.NextValue() & 15, 0);
        piece.Origin = slot.ApplyFractions(at);
        // Velocity rolls belong to the later small-object pass. All
        // successful column X draws must precede the first such roll.
        piece.Spawn();
        return true;
    }
}
