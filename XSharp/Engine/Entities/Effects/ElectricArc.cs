using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

// $87:BBBE. A shot survives the emitter leaving the camera band. Contact
// with X uses the previous visibility flag, before the next display check.
public sealed class ElectricArc : Sprite
{
    internal const string Sheet = "Electric discharge";
    internal ElectricArcControl Control { get; private set; } = new();
    public override bool InitializeInCurrentUpdate => true;
    protected override bool AutomaticallyRetireOffscreen => false;

    [Precache]
    internal static void Precache() => Engine.PrecacheElectricDischarge();

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false;
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        Sync();
    }

    protected override void OnThink()
    {
        base.OnThink();
        bool alive = Control.Advance();
        Sync();
        if (!alive) Kill();
    }

    private void Sync()
    {
        PlaceWithoutCollision(Control.Origin);
        Velocity = Control.Velocity;
        var camera = Engine.Camera;
        Visible = (uint)(Origin.X.Floor() - camera.Left.Floor() + 96) < camera.Width.Floor() + 192 &&
            (uint)(Origin.Y.Floor() - camera.Top.Floor() + 80) < camera.Height.Floor() + 160;
        SetCurrentAnimationByName("Original", Control.Image);
        Animating = false;
    }

    private void Contact(Entity entity)
    {
        if (Visible && entity is Player player)
            Hurt(player, 1);
    }

    protected override void OnStartTouch(Entity entity)
    {
        Contact(entity);
        base.OnStartTouch(entity);
    }

    protected override void OnTouching(Entity entity)
    {
        Contact(entity);
        base.OnTouching(entity);
    }

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        base.OnHurt(victim, damage);
        if (victim is Player && damage > 0) Kill();
    }

    protected override Box GetHitbox() => new(-11, -12, 22, 24);
    protected override void DoPhysics() { }
}
