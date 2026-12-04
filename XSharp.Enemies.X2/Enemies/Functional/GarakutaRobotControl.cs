using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Serializable linked body state, keeping the older enemy's save layout intact.</summary>
internal sealed class GarakutaRobotControl : Entity, IEntityUpdateOwner
{
    public Entity UpdateOwner => Body?.Target;
    internal EntityReference<GarakutaRobot> Body { get; private set; } = null!;
    internal GarakutaRobotMotion Motion { get; private set; } = null!;
    private EntityReference<GarakutaPiece>? first, second;
    internal void Initialize(GarakutaRobot body)
    {
        Body = Engine.Entities.GetReferenceTo(body);
        Motion = new(body.Origin);
    }
    internal void SetPiece(byte subtype, GarakutaPiece piece)
    {
        var reference = Engine.Entities.GetReferenceTo(piece);
        if ((subtype & 1) == 0)
            first = reference;
        else
            second = reference;
    }
    internal bool BothArrived()
    {
        return first?.Target is { Arrived: true } && second?.Target is { Arrived: true };
    }

    internal void RemovePieces()
    {
        first?.Target?.Kill();
        second?.Target?.Kill();
        first = second = null;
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
            RemovePieces();
            Kill();
        }
    }
    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }
}
