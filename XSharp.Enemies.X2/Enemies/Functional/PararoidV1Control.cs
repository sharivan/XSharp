using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Keeps the translated motion outside the older actor's saved field layout.</summary>
internal sealed class PararoidV1Control : Entity, IEntityUpdateOwner
{
    public Entity UpdateOwner => Body?.Target;
    internal EntityReference<PararoidV1> Body { get; private set; } = null!;
    internal PararoidV1Motion Motion { get; private set; } = null!;
    internal void Initialize(PararoidV1 body)
    {
        Body = Engine.Entities.GetReferenceTo(body);
        Motion = new(body.Origin, body.StartFacingRight);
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
        if (Body.Target is not { Alive: true, MarkedToRemove: false })
            Kill();
    }
    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }
}
