using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Native active-body state, kept separate from the actor's existing saved field layout.</summary>
internal sealed class CannonDriverControl : Entity, ICannonDriverProjectileOwner, IEntityUpdateOwner
{
    public Entity UpdateOwner => Body?.Target;
    internal EntityReference<CannonDriver> Body { get; private set; } = null!;
    internal CannonDriverBodyMotion Motion { get; private set; } = null!;
    internal CannonDriverDeathMotion? Death
    {
        get; private set;
    }
    internal SnesObjectSlot Slot
    {
        get; private set;
    }
    internal bool PreviouslyDrawn
    {
        get; set;
    }
    internal byte? CulledHealth
    {
        get; private set;
    }
    internal bool Initialize(CannonDriver body)
    {
        Body = Engine.Entities.GetReferenceTo(body);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        if (!dispatcher.AllocateLinkedEnemy(body, out var slot))
            return false;
        Slot = slot;
        body.Origin = slot.ApplyFractions(body.Origin.RoundToFloor());
        Motion = new(body.Origin, body.Direction, (byte) body.Subtype);
        return true;
    }
    internal void BeginDeath(bool culled = false)
    {
        if (Death != null)
            return;
        if (culled)
            CulledHealth = unchecked((byte) (int) Body.Target.Health);
        Death = new(Motion.Origin, 0, Motion.LightTimer, Motion.HeavyTimer, culled);
    }
    // Entity owners serialize as factory references. Passing Motion directly
    // would restore separate value copies for the body and each projectile.
    void ICannonDriverProjectileOwner.ReleaseProjectile(byte id)
    {
        Motion.ReleaseProjectile(id);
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
            Kill();
    }
    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }
}
