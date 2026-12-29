using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>Small effect $2B in the prison's five fragment poses.</summary>
public sealed class X1PrisonFragment : SpriteEffect, IX1GravityPoolEffect, IMovieActorState
{
    private long initialized;
    public int NativeSlot { get; set; }
    public byte StoredGravity => 64;
    public byte Variant { get; set; }
    public short Vx { get; set; }
    public short Vy { get; set; }
    public X1TerrainDebrisControl Control { get; } = new();
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + NativeSlot;
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override byte? OriginalObjectQueue => 0;
    public override byte? OriginalObjectPalette => 5;
    public override byte? OriginalObjectPriority => 2;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    [Precache]
    internal static void Precache() => Engine.PrecacheEntityAssets<X1VileCapsule>();

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = X1VileCapsule.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initialized = Engine.FrameCounter;
        HasGravity = KillOnOffscreen = CheckCollisionWithSolidSprites = Visible = Animating = false;
        Control.InitializeCapsuleWall(Variant, NativeSlot, Origin, Vx, Vy);
        SetCurrentAnimationByName("Original", Control.Image);
        Velocity = Control.Velocity;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || initialized == Engine.FrameCounter)
            return;
        Control.Advance(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        Origin = Control.Origin;
        Velocity = Control.Velocity;
        Visible = Control.Visible;
        if (!Control.Alive) Kill();
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        phase = 1, Variant, NativeSlot, Control.Tick, Control.Parity,
        Control.Image, Control.Flags, Control.Remaining, Control.Script
    };
}
