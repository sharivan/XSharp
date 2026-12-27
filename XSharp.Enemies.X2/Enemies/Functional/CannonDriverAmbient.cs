using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Common $10/$14 smoke for Cannon Driver and falling Tubamail.</summary>
internal sealed class CannonDriverAmbient : Sprite
{
    internal static EnemyDefinition Data { get; } = new(typeof(CannonDriverAmbient), new(EnemyMotion.Stationary), nativeAnimation: true);
    internal CannonDriverAmbientMotion Motion { get; private set; } = null!;
    private SnesObjectSlot slot;
    private bool initialized;
    [XSharp.Serialization.NamedSnapshotOnly] private Direction? trailing;
    internal bool IsTubamailTrail => trailing.HasValue;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (slot.Address == 0 ? 0 : (slot.Address - 0x1818) / 32);
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    internal void Reserve(SnesObjectSlot allocated)
    {
        slot = allocated;
        initialized = false;
    }
    internal void Emit(Vector origin, Direction? flightDirection = null)
    {
        trailing = flightDirection;
        Origin = slot.ApplyFractions(origin.RoundToFloor());
        Spawn();
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Motion = new(Origin);
        initialized = true;
        Sync();
        Visible = false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
        Visible = false;
    }
    protected override void OnThink()
    {
        base.OnThink();
        Motion.Advance(Velocity);
        if (Motion.Finished)
        {
            Kill();
            return;
        }
        Sync();
        var camera = Engine.Camera.EventScroll;
        Visible = Motion.RequestsDraw && X2ActorCulling.IsInsideDrawWindow(
            Origin.X.Floor(), Origin.Y.Floor(), camera.X.Floor(), camera.Y.Floor());
    }
    private void Sync()
    {
        Origin = Motion.Origin;
        Direction = trailing ?? Direction.LEFT;
        Velocity = IsTubamailTrail ? (-Direction.GetHorizontalSignal(), -0.5) : (0, -1.5);
        SetCurrentAnimationByName("Original", Motion.Animation.Frame);
        Animating = false;
    }
    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    protected override void DoPhysics()
    {
    }
    protected override void OnDeath()
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        if (initialized && slot.Address != 0)
        {
            pool.WriteRetainedWord(Index, 0x1A, unchecked((ushort)(Velocity.X.RawValue >> 8)));
            pool.WriteRetainedWord(Index, 0x1C, unchecked((ushort)-(Velocity.Y.RawValue >> 8)));
        }
        pool.Release(Index, Origin);
        base.OnDeath();
    }
}
