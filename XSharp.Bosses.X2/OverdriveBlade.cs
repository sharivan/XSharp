using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.Gameplay.X2;

namespace XSharp.Bosses.X2;

/// <summary>Each volley slot gets its own update, collision result and lifetime.</summary>
public sealed class OverdriveBlade : Sprite
{
    public OverdriveBladeControl Control { get; private set; } = new();
    private EntityReference<OverdriveOstrich> owner;

    internal void Launch(OverdriveOstrich body, OverdriveOstrichControl.Output shot, int index)
    {
        owner = Engine.Entities.GetReferenceTo(body);
        Control.Initialize(shot, index);
        Origin = Control.Origin;
        Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = OverdriveAtlas.Sheet;
        DefaultDirection = Direction.LEFT;
        SetAnimationNames("Blade");
        InitialAnimationName = "Blade";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CanGoOutOfMapBounds = true;
    }

    protected override Box GetHitbox() => Control?.Subtype == 0 ? new(-14, -5, 28, 12) : new(-6, -6, 12, 12);

    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        if (owner?.Target is not { Alive: true, Exploding: false } || Engine.Player is not { Alive: true } player)
        {
            Kill();
            return;
        }

        var camera = Engine.Camera.LeftTop;
        Control.Advance(player.Origin.X.Floor(), player.Origin.Y.Floor(), camera.X.Floor(), camera.Y.Floor(), TouchPlayer);
        if (!Control.Active)
        {
            Kill();
            return;
        }

        PlaceWithoutCollision(Control.Origin);
        Velocity = Control.Velocity;
        Direction = Control.Right ? Direction.RIGHT : Direction.LEFT;
        Visible = Control.Visible;
        CurrentAnimation.Flipped = Control.FlipY;
        CurrentAnimation.CurrentFrame = Control.Frame;
    }

    private bool TouchPlayer(OverdriveBladeControl.Contact contact)
    {
        var player = Engine.Player;
        var box = contact.Origin + new Box(-contact.HalfWidth, -contact.HalfHeight, contact.HalfWidth * 2, contact.HalfHeight * 2);
        if (!X2BusterControl.Intersects(box, player.Hitbox)) return false;
        var before = player.Health;
        Hurt(player, contact.Damage);
        return player.Health < before;
    }
}
