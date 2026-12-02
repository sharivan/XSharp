using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.HUD;

public abstract class HUD : Sprite
{
    public Vector Offset
    {
        get;
        set;
    }

    protected virtual Vector ScreenOrigin => Engine.Camera?.LeftTop ?? Vector.NULL_VECTOR;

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

    protected override void OnPostThink()
    {
        base.OnPostThink();

        Origin = ScreenOrigin + Offset;
    }
}