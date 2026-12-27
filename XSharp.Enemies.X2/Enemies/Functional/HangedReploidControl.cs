using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal enum HangedReploidDefeat : byte { None, Explode, Scatter, Finished, CameraRetirement }

/// <summary>Stores native controller state separately from the older actor's saved fields.</summary>
internal sealed class HangedReploidControl : Entity, IEntityUpdateOwner
{
    public Entity UpdateOwner => Body?.Target;
    internal EntityReference<HangedReploid> Body { get; private set; } = null!;
    internal HangedReploidMotion Motion { get; private set; } = null!;
    internal HangedReploidDefeat Defeat;
    internal void Initialize(HangedReploid body, bool released)
    {
        Body = Engine.Entities.GetReferenceTo(body);
        Motion = new(body.Origin);
        if (released)
            Motion.Release();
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
