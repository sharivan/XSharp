using XSharp.Enemies.Common.Native;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.Minibosses.ThunderSlimer;

// $84:B604 requests small effect $10/$10 only while the plant has power.
// $86:DD61 selects the three-frame $65/0 sequence.
internal sealed class SlimerSpark : Sprite, IX1SmallPoolEffect
{
    public int NativeSlot { get; private set; }
    private NativeSpriteAnimation animation = new();
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;
    public override int ControllerPriority => 200 + NativeSlot;
    protected override bool ContactsEnabledByDefault => false;
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    [Precache]
    internal static void Precache() => Engine.PrecacheSlimer();

    internal static void Emit(Vector position)
    {
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot ||
            !Engine.Entities.TryCreate<SlimerSpark>(out var reference)) return;
        var spark = reference.Target;
        spark.NativeSlot = slot;
        spark.Origin = position.RoundToFloor();
        Engine.RetainX1SmallEffectPosition(spark, slot);
        spark.Spawn();
    }

    public override byte? OriginalObjectPriority => 3;
    public override byte? OriginalObjectPalette => 5;

    protected override void OnCreate()
    {
        base.OnCreate();
        Layer = 1;
        SpriteSheetName = BaseEngine.SlimerGooSheet;
        MirrorAnimationFromDirection = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = Animating = false;
        animation.Set(BaseEngine.GooAnimations, 0, Engine.ReadSlimerAnimation);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if ((animation.Flags & 128) != 0) { Kill(); return; }
        animation.Advance(0xAF0000, Engine.ReadSlimerAnimation);
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
    }
}
