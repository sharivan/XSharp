using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.HUD;

public abstract class HUD : Sprite
{
    public Vector Offset
    {
        get;
        set;
    }

    protected virtual Vector ScreenOrigin => Engine.HUDScreenOrigin(this);

    protected HUD()
    {
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        CheckTouchingEntities = false;
        CheckCollisionWithWorld = false;
        Static = true;
    }

    // Interface HUDs live in layout coordinates, not in the gameplay camera's
    // streaming area. Their layout controls visibility and lifetime explicitly.
    public override bool IsOffscreen(VectorKind kind) => !Engine.IsInterfaceEntity(this) && base.IsOffscreen(kind);
    public override bool IsOffscreen(BoxKind kind) => !Engine.IsInterfaceEntity(this) && base.IsOffscreen(kind);
    public override bool IsInLiveArea(VectorKind kind) => Engine.IsInterfaceEntity(this) || base.IsInLiveArea(kind);
    public override bool IsInLiveArea(BoxKind kind) => Engine.IsInterfaceEntity(this) || base.IsInLiveArea(kind);

    internal void RefreshScreenOrigin() => Origin = ScreenOrigin + Offset;

    protected override void OnPostThink()
    {
        base.OnPostThink();
        if (Engine.Paused && Engine.IsInterfaceEntity(this) && Alive && !MarkedToRemove) OnPostRender();

        RefreshScreenOrigin();
    }
}