using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

[XSharp.Serialization.Serializable]
public readonly record struct X3CorridorBeamState(Vector Floor, bool World, bool Sprites, bool Outside, bool Visible);

public partial class Player
{
    /// <summary>$04:D2D6 requests action $34. The final corridor owns the
    /// subsequent stage signal, including the wait after the player vanishes.</summary>
    public X3CorridorBeamState? BeginX3CorridorBeam(Entity owner)
    {
        if (Engine.CurrentGame != OriginalGame.X3 || Engine.CurrentStage != 13 ||
            owner == null || sceneInputOwner?.Target != owner || !Alive || Dying || Health <= 0) return null;
        var saved = new X3CorridorBeamState(Origin, CheckCollisionWithWorld,
            CheckCollisionWithSolidSprites, CanGoOutOfCameraBounds, Visible);
        CanGoOutOfCameraBounds = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        return saved;
    }

    public PlayerControlFrame AdvanceX3CorridorBeam(Entity owner, int visit, bool finalStep)
    {
        if (owner == null || sceneInputOwner?.Target != owner)
            throw new System.InvalidOperationException("Missing corridor input owner.");
        var zero = Vector.NULL_VECTOR;
        if (visit < 8)
            return new(zero, zero, PlayerState.PRE_TELEPORTING, visit == 0, visit == 0 ? 0 : -1);
        var beam = new Vector(0, FixedSingle.FromSubpixels(-0xAA6));
        if (visit > 8 && (Visible || finalStep))
        {
            PlaceWithoutCollision(Origin + beam);
            if (Origin.Y.Floor() < Engine.Camera.Top.Floor() - 64) Visible = false;
        }
        return new(beam, zero, PlayerState.TELEPORTING, AnimationStart: visit == 8 ? 0 : -1);
    }

    public void CancelX3CorridorBeam(Entity owner, X3CorridorBeamState saved)
    {
        if (owner == null || sceneInputOwner?.Target != owner) return;
        CanGoOutOfCameraBounds = saved.Outside;
        CheckCollisionWithSolidSprites = saved.Sprites;
        CheckCollisionWithWorld = saved.World;
        if (!Alive || Dying || Health <= 0) return;
        Visible = saved.Visible;
        PlaceWithoutCollision(saved.Floor);
        SetStandState();
    }
}
