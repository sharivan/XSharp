using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Linked $10/$25 effect, separate from the detached $10/$14 smoke.</summary>
internal sealed class TubamailLaunch : Sprite
{
    private EntityReference<Tubamail> owner = null!;
    private ushort address;
    internal X2AnimationCursor Pose { get; } = new JetAnimation();
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (address == 0 ? 0 : (address - 0x1818) / 32);

    [Precache]
    internal static void Precache() { } // Shares the parent's original sequence.

    internal static void Attach(Tubamail parent)
    {
        // $08:F9D3 continues the hold even when $03:A569 fails.
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<TubamailLaunch>(out var link)) return;
        var jet = link.Target;
        if (!pool.TryReserveUntilDeath(jet, out var slot))
            throw new InvalidOperationException("The checked Tubamail launch slot became unavailable.");
        jet.address = slot.Address;
        jet.owner = Engine.Entities.GetReferenceTo(parent);
        jet.Origin = slot.ApplyFractions(parent.PixelOrigin);
        jet.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = TubamailS.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Pose.Set(3);
        Direction = owner.Target.Direction;
        SetCurrentAnimationByName("Original", Pose.Frame);
        Visible = Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        // $03:EC25 tests the release byte before reading the parent.
        if (owner.Target is not { Alive: true, MarkedToRemove: false, JetActive: true } parent)
        {
            Kill();
            return;
        }
        Origin = parent.PixelOrigin + (Origin - PixelOrigin);
        Pose.Advance();
        SetCurrentAnimationByName("Original", Pose.Frame);
        Animating = false;
        var camera = Engine.Camera.EventScroll;
        Visible = X2ActorCulling.IsInsideDrawWindow(Origin.X.Floor(), Origin.Y.Floor(),
            camera.X.Floor(), camera.Y.Floor());
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    // Group $8A selector 3. The sheet contains all three jet frames,
    // while TubamailS.animations.json stops at the body selector.
    [XSharp.Serialization.Serializable]
    private sealed class JetAnimation : X2AnimationCursor
    {
        private static readonly X2AnimationScript Jet = new(0xF39D, [new(2, 0, 5), new(2, 0, 6), new(2, 128, 7)], 0);
        protected override X2AnimationScript Script(byte id) => Jet;
    }
}
