using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>Small effect $2B. Variants four through seven share assembly
/// $4E with the falling body but have independent clocks and slot parity.</summary>
public sealed class X1CaveFragment : SpriteEffect, IX1GravityPoolEffect
{
    private long initialized;
    public int NativeSlot { get; set; }
    public byte StoredGravity => 64;
    public byte Variant { get; set; }
    public short SpeedX { get; set; }
    public short SpeedUp { get; set; }
    public X1TerrainDebrisControl Control { get; } = new();
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + NativeSlot;
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    [Precache]
    internal static void Precache() =>
        Engine.PrecacheX1ObjectGroup(typeof(X1CaveRock).Assembly, X1CaveRock.Sheet, "X1Cave.4E.bin");

    internal static void Burst(Vector point)
    {
        int row = Engine.RNG.NextValue() & 3;
        for (int column = 3; column >= 0; column--)
        {
            var emission = X1TerrainDebrisControl.CaveFragment(row, column, point);
            if (X1OceanActors.CreateSmall<X1CaveFragment>(Engine, emission.Origin,
                slot => new { NativeSlot = slot, emission.Variant, SpeedX = emission.Vx, SpeedUp = emission.Vy }) is null)
                break;
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false;
        SpriteSheetName = X1CaveRock.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initialized = Engine.FrameCounter;
        HasGravity = KillOnOffscreen = CheckCollisionWithSolidSprites = Visible = Animating = false;
        Control.InitializeCave(Variant, NativeSlot, Origin, SpeedX, SpeedUp);
        SetCurrentAnimationByName("Original", Control.Image);
        Velocity = Control.Velocity;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || initialized == Engine.FrameCounter) return;
        Control.Advance(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        Origin = Control.Origin;
        Velocity = Control.Velocity;
        Visible = Control.Visible;
        if (!Control.Alive) Kill();
    }
}
