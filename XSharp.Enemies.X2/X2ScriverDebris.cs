using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>A native fragment initialized by the late small-object dispatcher.</summary>
public sealed class X2ScriverDebris : Sprite
{
    private X2DebrisMotion motion = new();
    public override int ControllerPriority => 200;
    internal void InitializeNative(byte subtype) => motion.Initialize(Origin, subtype, Engine.RNG.NextValue);

    protected override void OnCreate()
    {
        base.OnCreate();
        // The producing Scriver has already precached this shared content sheet.
        SpriteSheetName = "Scriver"; PaletteName = "scriverPalette";
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = false; CheckCollisionWithSolidSprites = false; CheckTouchingEntities = false;
        KillOnOffscreen = false; DefaultDirection = Direction.LEFT;
        SyncMotion();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!motion.Step(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor())) { Kill(); return; }
        SyncMotion();
    }

    private void SyncMotion()
    {
        Origin = motion.Origin;
        Velocity = new Vector(FixedSingle.FromSubpixels(motion.VelocityX), FixedSingle.FromSubpixels(-motion.VelocityY));
        SetCurrentAnimationByName("Original", motion.Animation.Frame); Animating = false;
    }

    protected override void DoPhysics() { } // Motion belongs to the native controller, once per update.
}
