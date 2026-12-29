using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Engine.Collision;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Small pool $0B48. The far follower reserves first. Wall
/// sparks inherit the old direction and never read the parent's history.</summary>
public sealed class X2SlicerEffect : SpriteEffect
{
    [Precache] internal new static void Precache() { }
    private EntityReference<X2SonicSlicerWeapon> owner;
    private SnesObjectSlot slot;
    private NativeWeaponAnimation animation;
    private byte selector;
    private long initializedFrame;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 100 + (slot.Address == 0 ? 0 : (slot.Address - 0xB48) / 32);

    internal static bool Emit(X2SonicSlicerWeapon blade, byte selector, Vector origin)
    {
        var pool = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0xB48, 32, 12) : null;
        if (pool?.Pool.HasFree == false || Engine.Entities.Count >= Consts.MAX_ENTITIES) return false;
        var effect = Engine.Entities.Create<X2SlicerEffect>().Target;
        if (pool != null && !pool.TryReserveUntilDeath(effect, out effect.slot))
        {
            effect.Kill();
            return false;
        }
        effect.owner = selector == 4 ? null : Engine.Entities.GetReferenceTo(blade);
        effect.selector = selector;
        effect.Layer = blade.Layer;
        effect.Direction = blade.Direction;
        effect.Origin = effect.slot.ApplyFractions(origin);
        effect.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.SonicSlicerSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initializedFrame = Engine.FrameCounter;
        DefaultDirection = Direction.LEFT;
        KillOnOffscreen = CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        animation.Set(Engine.SonicSlicerArt, 0x41, selector, true);
        Advance(true);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initializedFrame) Advance(false);
    }

    private void Advance(bool first)
    {
        if (selector != 4)
        {
            if (owner?.Target is not { MarkedToRemove: false } blade || !blade.Sample(selector == 3, out var point))
            {
                Kill();
                return;
            }
            Origin = slot.ApplyFractions(point);
            animation.Advance(Engine.SonicSlicerArt);
        }
        else if (!first)
        {
            if ((animation.Flags & 0x80) != 0)
            {
                Kill();
                return;
            }
            animation.Advance(Engine.SonicSlicerArt);
        }
        Visible = X2TerrainSweep.InView(Origin, Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        SetCurrentAnimationByName("Original", animation.Image);
        Animating = false;
    }

    protected override void DoPhysics() { }
}
