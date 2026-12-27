using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>X2 small object $09/01. The source slot is free while this spark is visible.</summary>
public sealed class X2LemonImpact : SpriteEffect
{
    private NativeAnimation animation = new();
    private ushort slotAddress;
    public ushort SourceShot { get; private set; }
    public override int ControllerPriority => 200 + (slotAddress == 0 ? 0 : (slotAddress - 0x1818) / 32);
    internal NativeAnimation OriginalAnimation => animation;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    internal static void Emit(Vector point, ushort source)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        var effects = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (effects is { Pool.HasFree: false } || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        var spark = Engine.Entities.Create<X2LemonImpact>().Target;
        spark.Origin = point.RoundToFloor();
        spark.SourceShot = source;
        if (effects != null)
        {
            if (!effects.TryReserveUntilDeath(spark, out var slot))
                throw new System.InvalidOperationException("X2 impact allocation changed during creation.");
            // The weapon retains its own contact fractions. The spark takes
            // the residual X/Y of its newly allocated small object record.
            spark.slotAddress = slot.Address;
            spark.Origin = slot.ApplyFractions(spark.Origin);
            effects.Pool.WriteRetainedWord(spark.Index, 0x1A, source);
        }
        spark.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X Weapons";
        SetAnimationNames(BusterProfile.X2.Sequence("LemonShotExplode"));
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = DefaultDirection = Direction.LEFT;
        KillOnOffscreen = false;
        animation.Set(0x17, 1);
        // The original advances selector 01 on the allocation visit.
        animation.Advance();
        SetCurrentAnimationByName(BusterProfile.X2.Sequence("LemonShotExplode"), 0);
        Animating = false;
        SyncVisibility();
    }

    protected override void OnThink()
    {
        base.OnThink();
        animation.Advance();
        if (animation.Marker && animation.Remaining == 1)
        {
            Kill();
            return;
        }
        // The existing sequence expands the three images to 4/2/1 updates.
        CurrentAnimation.CurrentFrame = (int)FrameCounter + 1;
        SyncVisibility();
    }

    private void SyncVisibility()
    {
        Visible = unchecked((ushort)(Origin.X.Floor() - Engine.Camera.Left.Floor() + 32)) < 320 &&
            unchecked((ushort)(Origin.Y.Floor() - Engine.Camera.Top.Floor() + 16)) < 256;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
