using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher : IX2MagneticTransferSource
{
    Entity IX2MagneticTransferSource.StartMagneticTransfer(Vector position)
    {
        PrepareEarlyPools();
        if (!enemySlots.UsesNativeSlots || !HasFreeEnemySlot ||
            !Engine.Entities.TryCreate<X2MagneticTransfer>(out var reference))
            return null;
        var transfer = reference.Target;
        if (!enemySlots.TryAllocate(transfer.Index, out var slot))
            throw new InvalidOperationException("Magnetic transfer allocation changed.");
        transfer.DeathEvent += ReleaseCameraEnemy;
        transfer.Reserve(slot, position);
        transfer.Spawn();
        return transfer;
    }
}

/// <summary>$01:ACB9 variant seven runs in the enemy pass and never submits an OBJ.</summary>
public sealed class X2MagneticTransfer : Entity
{
    internal enum TransferPhase { Pending, Cycling, Releasing }

    private ushort address;
    internal TransferPhase Phase { get; private set; }
    internal int Page { get; private set; }
    internal int Remaining { get; private set; }
    internal bool RequestPending { get; private set; }

    public override int ControllerPriority => address == 0 ? 0 : 100 + (address - 0xD18) / 64;
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    internal void Reserve(SnesObjectSlot slot, Vector origin)
    {
        address = slot.Address;
        Origin = slot.ApplyFractions(origin);
        Phase = TransferPhase.Pending;
        Page = Remaining = 0;
        RequestPending = false;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Phase == TransferPhase.Pending)
        {
            // $01:ACC4 excludes the current record and compares both
            // identity bytes. A volcano transfer uses a different subtype.
            if (Engine.Entities.OfType<X2MagneticTransfer>().Any(other => other != this &&
                (other.Alive || other.Spawning) && !other.MarkedToRemove))
            {
                Kill();
                return;
            }
            Phase = TransferPhase.Cycling;
            Remaining = 2;
            RequestPending = true;
            return;
        }
        if (Phase == TransferPhase.Releasing)
        {
            Kill();
            return;
        }

        // $06:BB31..34 contains [0, $1FFF). The enemy scan reads the
        // published scroll before the camera moves. $01:AD3C retires
        // on the next visit even if the camera has returned by then.
        if (unchecked((ushort)Engine.Camera.EventScroll.X.Floor()) >= 0x1FFF)
        {
            Phase = TransferPhase.Releasing;
            return;
        }

        // $2F:D6EC and $D6EF each last two visits. The first request
        // comes from setup. Later transfers follow the script advance.
        if (--Remaining == 0)
        {
            Remaining = 2;
            Page ^= 1;
            RequestPending = true;
        }
        if (RequestPending)
        {
            RequestPending = false;
            Engine.X2ObjectGraphicsTask?.RequestMagneticPage(Engine.CurrentStage, Page);
            Engine.UpdateX2MagneticTiles(Page);
        }
    }
}
