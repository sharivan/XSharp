using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Serializable detached controller without changing the older chassis save layout.</summary>
internal sealed class PararoidS38Free : Entity
{
    internal EntityReference<PararoidS38> Body { get; private set; } = null!;
    internal PararoidS38FreeMotion Motion { get; private set; } = null!;
    private long restartedFrame;

    internal void Initialize(PararoidS38 body)
    {
        Body = Engine.Entities.GetReferenceTo(body);
        Motion = new(body.Origin, body.Direction, body.Entrance == PararoidS38Entrance.Assembly ? 4 : 7);
        restartedFrame = Engine.FrameCounter;
    }

    internal void Restart(PararoidS38 body)
    {
        Motion.Restart(body.Origin, body.Direction);
        restartedFrame = Engine.FrameCounter;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
    }

    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    internal void Advance(PararoidS38 body)
    {
        if (Engine.FrameCounter == restartedFrame)
            return;
        Motion.Advance(Engine.Player?.PixelOrigin.X.Floor() ?? Motion.Origin.X.Floor(),
            Engine.Camera.LeftTop, Engine.RNG.NextValue, point =>
                Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE,
            X2EnemyFactories.EnsureDispatcher(Engine).SpawnPararoidDebris);
        body.Origin = Motion.Origin;
        body.Velocity = Motion.Velocity;
        body.Direction = Motion.Facing;
        body.SetCurrentAnimationByName("Original", Motion.Animation.Frame);
        if (Motion.Rebuild)
            body.RebuildArmor();
    }
}
