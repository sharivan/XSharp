using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Linked native state keeps the old actor's saved field layout intact.</summary>
internal sealed class DiskBoyControl : Entity, IEntityUpdateOwner
{
    public Entity UpdateOwner => Body?.Target;
    internal EntityReference<DiskBoy08> Body { get; private set; } = null!;
    internal EntityReference<DiskBoyShield>? Shield
    {
        get; private set;
    }
    internal DiskBoyMotion Motion { get; private set; } = null!;
    internal SnesObjectSlot Slot
    {
        get; private set;
    }
    internal bool Initialize(DiskBoy08 body)
    {
        Body = Engine.Entities.GetReferenceTo(body);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        if (!dispatcher.AllocateLinkedEnemy(body, out var slot))
            return false;
        Slot = slot;
        body.Origin = slot.ApplyFractions(body.Origin);
        Motion = new(body.Origin, Engine.Player?.PixelOrigin.X.Floor() ?? body.Origin.X.Floor() - 1,
            dispatcher.ReadDiskBoyBand(body));
        var shield = dispatcher.SpawnDiskBoyShield(this);
        if (shield == null)
        {
            dispatcher.ReleaseEnemySlot(body);
            return false;
        }
        Shield = Engine.Entities.GetReferenceTo(shield);
        return true;
    }
    internal bool Retiring { get; set; }

    internal void RemoveShield()
    {
        Shield?.Target?.Kill();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (Body?.Target is not { Alive: true, MarkedToRemove: false })
        {
            RemoveShield();
            Kill();
        }
    }
    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }
}
