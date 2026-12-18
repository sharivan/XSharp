using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.NPCs;

/// <summary>A non-player actor directed by a scene or entity inputs.
/// By default it can stand off screen, has no contact damage or solid body
/// and moves only when directed. Derived actors may opt into physics.</summary>
public abstract class NPC : Sprite
{
    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Invincible = true;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    [Input] public void FaceLeft() => Direction = Direction.LEFT;
    [Input] public void FaceRight() => Direction = Direction.RIGHT;

    [Input]
    public void FacePlayer()
    {
        if (Engine.Player is { Alive: true } player)
            Direction = GetHorizontalDirection(player);
    }
}
