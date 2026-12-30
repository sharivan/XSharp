using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using Phase = XSharp.Bosses.X3.VoltCatfishPhase;

namespace XSharp.Bosses.X3;

/// <summary>Small effect $0D in the $1818 pool. Does not consume a projectile slot.</summary>
public sealed class VoltCatfishCharge : Sprite
{
    private EntityReference<VoltCatfish> owner;
    private bool attached;
    private int age;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal static void Precache() { }

    internal static void Start(VoltCatfish body)
    {
        var pool = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (pool is { Pool.HasFree: false } || !Engine.Entities.TryCreate<VoltCatfishCharge>(out var reference)) return;
        var effect = reference.Target;
        effect.owner = Engine.Entities.GetReferenceTo(body);
        effect.Origin = (body.Origin.X.Floor(), Engine.Camera.LeftTop.Y.Floor() - 48);
        effect.Spawn();
        if (pool == null) return;
        if (!pool.TryReserveUntilDeath(effect, out var slot)) effect.Kill();
        else effect.Origin = slot.ApplyFractions(effect.Origin);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = VoltCatfishAtlas.Sheet;
        PaletteName = VoltCatfishAtlas.ShotPalette;
        SetAnimationNames("Shot");
        InitialAnimationName = "Shot";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        // $13:F216 copies bit 6 once. Both orbs share the same off-center
        // cell, so mirror the complete drawing around the landing X.
        Direction = owner.Target.Direction;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        Visible = Animating = false;
        attached = false;
        age = 0;
    }

    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, MarkedToRemove: false } body ||
            body.Control.Phase is Phase.StunStart or Phase.Stunned or Phase.Defeated)
        {
            Kill();
            return;
        }
        if (FrameCounter == 0) return;
        if (!attached)
        {
            if (body.Origin.Y.Floor() - Origin.Y.Floor() >= 48) Origin += (0, 8);
            else
            {
                Origin += (0, body.Origin.Y.Floor() - Origin.Y.Floor());
                attached = true;
                age = 0;
            }
        }
        else if (body.Control.Phase == Phase.DashStart) KillOnNextFrame();
        ReadOnlySpan<int> poses = attached ? [46, 50, 48, 49, 47, 51] : [0, 1];
        Visible = true;
        CurrentAnimation.CurrentFrame = poses[age++ / 2 % poses.Length];
    }
}
