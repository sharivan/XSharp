using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Small effect $23 with the high-bit variant selecting the Mole Borer sheet.</summary>
internal sealed class MoleBorerDebris : Sprite, IX1GravityPoolEffect
{
    private HighwayCollapseEffectMotion motion = null!;
    private byte variant;
    public int NativeSlot { get; private set; }
    public override int ControllerPriority => 200 + NativeSlot;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;
    byte IX1GravityPoolEffect.StoredGravity => motion.Gravity;

    internal static void Emit(Vector center)
    {
        MoleBorerTerrain.Burst(Engine.RNG.NextValue, variant =>
        {
            if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot ||
                !Engine.Entities.TryCreate<MoleBorerDebris>(out var reference))
                return false;
            var piece = reference.Target;
            piece.NativeSlot = slot;
            piece.variant = variant;
            piece.Origin = center;
            Engine.RetainX1SmallEffectPosition(piece, slot);
            piece.Spawn();
            return true;
        });
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = MoleBorer.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = Animating = false;
        motion = new(Origin, true, variant, 0x40);
        Advance();
    }

    protected override void OnThink()
    {
        base.OnThink();
        Advance();
    }

    private void Advance()
    {
        var view = Engine.WorldCameraLeftTop;
        int phase = Engine.Player?.X1LogicPhase ?? (int) Engine.FrameCounter;
        bool alive = motion.Advance((byte) phase, view.X.Floor(), view.Y.Floor());
        PlaceWithoutCollision(motion.Origin);
        Velocity = motion.Velocity;
        Visible = motion.Visible;
        SetCurrentAnimationByName("Original", motion.Image);
        Animating = false;
        if (!alive)
            Kill();
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}
