using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Engine.Collision;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Small-pool handler $01:84E7. The emitter consumes two
/// random draws only after admission, then this effect draws its speed.</summary>
public sealed class X2SilkTrail : SpriteEffect
{
    [Precache] internal new static void Precache() { }
    private SnesObjectSlot slot;
    private NativeWeaponAnimation animation;
    private byte count;
    private long initializedFrame;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 100 + (slot.Address == 0 ? 0 : (slot.Address - 0xB48) / 32);

    internal static void Emit(X2SilkShotWeapon parent, Vector at)
    {
        var pool = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0xB48, 32, 12) : null;
        if (pool?.Pool.HasFree == false || Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var effect = Engine.Entities.Create<X2SilkTrail>().Target;
        if (pool != null && !pool.TryReserveUntilDeath(effect, out effect.slot))
        {
            effect.Kill();
            return;
        }
        var offset = new Vector(Engine.RNG.NextValue() & 7, Engine.RNG.NextValue() & 7);
        effect.Origin = effect.slot.ApplyFractions(at.RoundToFloor() + offset);
        effect.Layer = parent.Layer;
        effect.Direction = parent.Direction;
        effect.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.SilkShotSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        var facing = Direction;
        base.OnSpawn();
        DefaultDirection = Direction.LEFT;
        Direction = facing;
        initializedFrame = Engine.FrameCounter;
        KillOnOffscreen = CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Velocity = (0, FixedSingle.FromSubpixels(256 + (Engine.RNG.NextValue() & 255)));
        animation.Set(Engine.SilkShotArt, 0x48, 17, true);
        count = 60;
        MoveShard();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initializedFrame) MoveShard();
    }

    private void MoveShard()
    {
        if (--count == 0)
        {
            Kill();
            return;
        }
        animation.Advance(Engine.SilkShotArt);
        Origin += Velocity;
        Visible = (ILogicClockSource.GetTick(this) & 1) != 0 &&
            X2TerrainSweep.InView(Origin, Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        SetCurrentAnimationByName("Original", animation.Image);
        Animating = false;
    }

    protected override void DoPhysics() { }
}
