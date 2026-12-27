using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher
{
    internal byte ReadTrailCount(RefleczerBeam beam) => projectileSlots.ReadRetainedByte(beam.Index, 0x35);
    internal void AddTrail(RefleczerBeam beam) =>
        projectileSlots.WriteRetainedByte(beam.Index, 0x35, unchecked((byte) (ReadTrailCount(beam) + 1)));
    internal void ReleaseTrail(ushort address) => projectileSlots.DecrementRetainedCounter(address, 0x35);
}

/// <summary>$03:EC45 checks the previous script marker before advancing.
/// The effect stays where the beam requested it, including on a bounce.</summary>
internal sealed class RefleczerTrail : Sprite
{
    private NativeSpriteAnimation pose = new();
    private EntityReference<RefleczerBeam>? owner;
    private ushort parentAddress;
    private int priority;
    private Direction facing;
    private bool flipped;
    public override int ControllerPriority => priority;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    [Precache]
    internal static void Precache() { }

    internal void Initialize(RefleczerBeam beam, Vector position, SnesObjectSlot slot)
    {
        parentAddress = beam.Slot.Address;
        if (parentAddress == 0) owner = Engine.Entities.GetReferenceTo(beam);
        priority = 200 + (slot.Address == 0 ? 0 : (slot.Address - 0x1818) / 32);
        Origin = slot.ApplyFractions(position);
        facing = beam.Direction;
        flipped = beam.UpsideDown;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Refleczer.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false;
        Velocity = Vector.NULL_VECTOR;
        var data = Refleczer.Data.Art.OriginalAnimation;
        pose.Set(data.Table, 4, data.Read);
        Present();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Present();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if ((pose.Flags & 128) != 0)
        {
            if (parentAddress != 0) X2EnemyFactories.EnsureDispatcher(Engine).ReleaseTrail(parentAddress);
            else owner?.Target?.ReleaseLocalTrail();
            Kill();
            return;
        }
        var data = Refleczer.Data.Art.OriginalAnimation;
        pose.Advance(data.Table & 0xFF0000, data.Read);
        Present();
    }

    private void Present()
    {
        Direction = facing;
        UpsideDown = flipped;
        SetCurrentAnimationByName("Original", pose.Frame);
        Animating = false;
        Visible = X2ActorCulling.IsInsideDrawWindow(Origin.X.Floor(), Origin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}
