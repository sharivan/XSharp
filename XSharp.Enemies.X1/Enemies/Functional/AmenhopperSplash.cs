using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Silent native water-entry effect. World origin and signed draw offset
/// are independent; the optional original small pool retains coordinate fractions.</summary>
internal sealed class AmenhopperSplash : Sprite
{
    internal static EnemyDefinition Data { get; } = new(typeof(AmenhopperSplash), new(EnemyMotion.Stationary), nativeAnimation: true);
    internal AmenhopperSplashMotion Motion { get; private set; } = null!;
    internal byte WaterOffset
    {
        get; set;
    }
    private SnesObjectSlot slot;
    private bool reserved;
    private long initializedFrame;
    public override bool InitializeInCurrentUpdate => true;
    public override int ControllerPriority => 200 + (slot.Address == 0 ? 0 : (slot.Address - 0x1928) / 32);
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    internal static bool Emit(Vector origin, byte waterOffset = 0)
    {
        // Native WRAM ranges belong to the current original game. Cross-game
        // content must not collide with an X2/X3 pool at an overlapping address.
        var pool = Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1928, 32, 31).Pool : null;
        int? index = pool == null ? null : Engine.FindFreeX1SmallEffectSlot(31);
        if ((pool != null && !index.HasValue) || Engine.Entities.Count >= Consts.MAX_ENTITIES - 1)
            return false;
        var effect = Engine.Entities.Create<AmenhopperSplash>().Target;
        effect.slot = default;
        effect.reserved = false;
        if (pool != null)
        {
            if (!pool.TryAllocateAt(effect.Index, index!.Value, out effect.slot))
            {
                effect.Kill();
                return false;
            }
            effect.reserved = true;
        }
        effect.Origin = effect.slot.ApplyFractions(origin.RoundToFloor());
        effect.WaterOffset = waterOffset;
        effect.Spawn();
        return true;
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
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false;
        initializedFrame = Engine.FrameCounter;
        Motion = new(Origin);
        Advance();
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // Entity.Kill intentionally ignores entities before Alive is set by
        // PostSpawn. Complete an initializer's failed draw in this same frame.
        if (Motion.Finished)
            Kill();
        else
            Sync();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter)
            return;
        Advance();
    }
    private void Advance()
    {
        // $81:F16F reloads $1F2D into draw offset +$19 even after the parent leaves.
        Motion.Advance(Engine.X1WaterTideOffset ?? WaterOffset, InsideDrawWindow);
        if (Motion.Finished)
        {
            Kill();
            return;
        }
        Sync();
    }
    private void Sync()
    {
        SetCurrentAnimationByName("Original", Motion.Animation.Frame);
        Animating = false;
        CurrentAnimation.Offset = (0, unchecked((sbyte) Motion.Offset));
        Visible = Motion.RequestsDraw;
    }
    private bool InsideDrawWindow()
    {
        return unchecked((ushort) (Origin.X.Floor() - Engine.Camera.Left.Floor() + 32)) < 320 &&
        unchecked((ushort) (Origin.Y.Floor() - Engine.Camera.Top.Floor() + 16)) < 256;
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
        if (reserved)
        {
            var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1928, 32, 31).Pool;
            pool.WriteRetainedByte(Index, 0x19, Motion?.Offset ?? 0);
            pool.Release(Index, Origin);
            reserved = false;
        }
        base.OnDeath();
    }
}
