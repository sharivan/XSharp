using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Gameplay.X1;

namespace XSharp.Objects.X1;

/// <summary>Stationary X1 effect 09/00 at the leading side of the cart.</summary>
public sealed class MineCartDust : X1ExpandingSmoke
{
    public override bool InitializeInCurrentUpdate => true;
}

/// <summary>X1 small effect 2B, selectors 4 through 7 of the existing cart sheet.</summary>
public sealed class MineCartFragment : SpriteEffect, IX1GravityPoolEffect
{
    private long initializedFrame;
    public int NativeSlot { get; set; }
    public byte Variant { get; set; }
    public short InitialVx { get; set; }
    public short InitialVy { get; set; }
    public byte StoredGravity => 0x40;
    public X1TerrainDebrisControl Control { get; } = new();
    public override bool InitializeInCurrentUpdate => true;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = MineCart.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Animating = Visible = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        initializedFrame = Engine.FrameCounter;
        Control.InitializeMineCart(Variant, NativeSlot, Origin, InitialVx, InitialVy);
        Velocity = Control.Velocity;
        SetCurrentAnimationByName("Original", Control.Image);
        Animating = Visible = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.FrameCounter == initializedFrame) return;
        Control.Advance(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        Origin = Control.Origin;
        Velocity = Control.Velocity;
        Visible = Control.Visible;
        if (!Control.Alive) Kill();
    }

    protected override void DoPhysics() { }
}
