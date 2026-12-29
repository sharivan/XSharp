using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>Variants $C4..$C7 are requested after the small effect
/// sweep. Their velocity draws wait until each fragment is visited.</summary>
public sealed class X1CaveDebris : SpriteEffect, IX1GravityPoolEffect, IMovieActorState
{
    private long initialized;
    public int NativeSlot { get; set; }
    public byte StoredGravity => 48;
    public byte Variant { get; set; }
    public X1TerrainDebrisControl Control { get; } = new();
    public override bool InitializeInCurrentUpdate => false;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + NativeSlot;
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override byte? OriginalObjectQueue => (byte)((Variant & 1) == 0 ? 2 : 0);
    public override byte? OriginalObjectPalette => 6;
    public override byte? OriginalObjectPriority => 2;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    object IMovieActorState.DescribeMovieActor() => new
    {
        phase = 1, Variant, NativeSlot, Control.Tick, Control.Parity,
        Control.Image, Control.Flags, Control.Remaining, Control.Script
    };

    [Precache]
    internal static void Precache() => Engine.PrecacheEntityAssets<X1CaveBlock>();

    internal static void Burst(Vector point)
    {
        for (int count = 0; count < 8; count++)
            if (X1OceanActors.CreateSmall<X1CaveDebris>(Engine, point,
                slot => new { NativeSlot = slot, Variant = (byte)(0xC4 + (Engine.RNG.NextValue() & 3)) }) is null)
                return;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false;
        SpriteSheetName = X1CaveBlock.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initialized = Engine.FrameCounter;
        HasGravity = KillOnOffscreen = CheckCollisionWithSolidSprites = Visible = Animating = false;
        Control.InitializeBarrier(Variant, NativeSlot, Origin, Engine.RNG.NextValue);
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
